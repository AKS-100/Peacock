using System.Collections;
using UnityEngine;
using Peacock.Utilities;

namespace Peacock.Player
{
    /// <summary>
    /// Physics-based 2D player controller.
    ///
    /// Features:
    ///   - Smooth acceleration / deceleration (not instant velocity set)
    ///   - Coyote time  — can still jump briefly after walking off a ledge
    ///   - Jump buffer  — jump input is buffered so it fires on landing
    ///   - Variable jump height — release jump early for a shorter arc
    ///   - Better gravity — faster fall, tighter short-hop feel
    ///   - Dash          — quick horizontal burst with cooldown
    ///
    /// Reads from PlayerInput. Does NOT read Input directly.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerController : MonoBehaviour
    {
        // ── Movement ───────────────────────────────────────────────────────────
        [Header("Movement")]
        [SerializeField] private float _moveSpeed      = 8f;
        [SerializeField] private float _acceleration   = 80f;   // Force per frame
        [SerializeField] private float _deceleration   = 120f;
        [SerializeField] [Range(0f, 1f)]
        private float _airControl = 0.65f;

        // ── Jump ───────────────────────────────────────────────────────────────
        [Header("Jump")]
        [SerializeField] private float _jumpForce          = 18f;
        [SerializeField] private float _gravityScale        = 4f;
        [SerializeField] private float _fallGravityMult     = 1.8f;  // Extra fall gravity
        [SerializeField] private float _lowJumpGravityMult  = 3f;    // Short-hop gravity

        // ── Coyote Time & Jump Buffer ──────────────────────────────────────────
        [Header("Coyote & Buffer")]
        [SerializeField] private float _coyoteTime    = 0.12f;  // ~7 frames
        [SerializeField] private float _jumpBufferTime = 0.12f; // ~7 frames

        // ── Dash ───────────────────────────────────────────────────────────────
        [Header("Dash")]
        [SerializeField] private float _dashSpeed    = 22f;
        [SerializeField] private float _dashDuration = 0.14f;
        [SerializeField] private float _dashCooldown = 0.65f;

        // ── Ground Detection ───────────────────────────────────────────────────
        [Header("Ground Check")]
        [SerializeField] private Transform _groundCheck;
        [SerializeField] private float     _groundRadius = 0.15f;
        [SerializeField] private LayerMask _groundLayer;

        // ── Public State ───────────────────────────────────────────────────────
        public bool    IsGrounded    { get; private set; }
        public bool    IsDashing     { get; private set; }
        public bool    IsFacingRight { get; private set; } = true;
        public Vector2 Velocity      => _rb.linearVelocity;
        public bool    IsMoving      => Mathf.Abs(_rb.linearVelocity.x) > 0.1f;

        /// <summary>Set true from external systems (combat, cutscene) to lock movement.</summary>
        public bool MovementLocked { get; set; } = false;

        // ── Private ────────────────────────────────────────────────────────────
        private Rigidbody2D _rb;
        private PlayerInput _input;

        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private float _dashCooldownTimer;
        private bool  _isJumping;

        // ── Lifecycle ──────────────────────────────────────────────────────────

        private void Awake()
        {
            _rb    = GetComponent<Rigidbody2D>();
            _input = GetComponent<PlayerInput>();

            _rb.gravityScale  = _gravityScale;
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        private void Update()
        {
            if (MovementLocked) return;

            CheckGround();
            TickCoyoteTime();
            TickJumpBuffer();
            HandleJump();
            HandleDashInput();
            HandleFacing();
        }

        private void FixedUpdate()
        {
            if (MovementLocked || IsDashing) return;

            ApplyHorizontalMovement();
            ApplyGravityModifiers();
        }

        // ── Ground ─────────────────────────────────────────────────────────────

        private void CheckGround()
        {
            IsGrounded = Physics2D.OverlapCircle(_groundCheck.position, _groundRadius, _groundLayer);
        }

        // ── Coyote Time ────────────────────────────────────────────────────────

        private void TickCoyoteTime()
        {
            if (IsGrounded)
                _coyoteTimer = _coyoteTime;
            else
                _coyoteTimer -= Time.deltaTime;
        }

        // ── Jump Buffer ────────────────────────────────────────────────────────

        private void TickJumpBuffer()
        {
            if (_input.JumpPressed)
                _jumpBufferTimer = _jumpBufferTime;
            else
                _jumpBufferTimer -= Time.deltaTime;
        }

        // ── Jump ───────────────────────────────────────────────────────────────

        private void HandleJump()
        {
            bool canJump      = _coyoteTimer > 0f;
            bool bufferActive = _jumpBufferTimer > 0f;

            if (bufferActive && canJump)
            {
                _rb.linearVelocity     = _rb.linearVelocity.WithY(_jumpForce);
                _jumpBufferTimer = 0f;
                _coyoteTimer     = 0f;
                _isJumping       = true;
            }

            // Variable height: cut upward velocity if jump released early
            if (_isJumping && _input.JumpReleased && _rb.linearVelocity.y > 0f)
            {
                _rb.linearVelocity = _rb.linearVelocity.WithY(_rb.linearVelocity.y * 0.45f);
                _isJumping   = false;
            }

            if (IsGrounded) _isJumping = false;
        }

        // ── Horizontal Movement ────────────────────────────────────────────────

        private void ApplyHorizontalMovement()
        {
            float targetSpeed = _input.MoveInput.x * _moveSpeed;
            float speedDiff   = targetSpeed - _rb.linearVelocity.x;

            float accelRate = Mathf.Abs(targetSpeed) > 0.01f ? _acceleration : _deceleration;
            if (!IsGrounded) accelRate *= _airControl;

            // Power-curve for smooth acceleration feel
            float force = Mathf.Pow(Mathf.Abs(speedDiff) * accelRate, 0.9f) * Mathf.Sign(speedDiff);
            _rb.AddForce(force * Vector2.right);
        }

        // ── Better Gravity ─────────────────────────────────────────────────────

        private void ApplyGravityModifiers()
        {
            if (_rb.linearVelocity.y < -0.01f)
                _rb.gravityScale = _gravityScale * _fallGravityMult;
            else if (_rb.linearVelocity.y > 0.01f && !_input.JumpHeld)
                _rb.gravityScale = _gravityScale * _lowJumpGravityMult;
            else
                _rb.gravityScale = _gravityScale;
        }

        // ── Dash ───────────────────────────────────────────────────────────────

        private void HandleDashInput()
        {
            _dashCooldownTimer -= Time.deltaTime;
            if (_input.DashPressed && _dashCooldownTimer <= 0f && !IsDashing)
                StartCoroutine(DashRoutine());
        }

        private IEnumerator DashRoutine()
        {
            IsDashing          = true;
            _dashCooldownTimer = _dashCooldown;

            float dir  = IsFacingRight ? 1f : -1f;
            _rb.gravityScale = 0f;
            _rb.linearVelocity     = new Vector2(dir * _dashSpeed, 0f);

            yield return new WaitForSeconds(_dashDuration);

            _rb.linearVelocity     = _rb.linearVelocity.WithX(_rb.linearVelocity.x * 0.15f);
            _rb.gravityScale = _gravityScale;
            IsDashing        = false;
        }

        // ── Facing ─────────────────────────────────────────────────────────────

        private void HandleFacing()
        {
            if (_input.MoveInput.x > 0.05f && !IsFacingRight)  Flip();
            if (_input.MoveInput.x < -0.05f && IsFacingRight) Flip();
        }

        private void Flip()
        {
            IsFacingRight      = !IsFacingRight;
            var s              = transform.localScale;
            s.x               *= -1f;
            transform.localScale = s;
        }

        // ── Public API ─────────────────────────────────────────────────────────

        /// <summary>Snap player position (used by respawn / time-rewind restore).</summary>
        public void SetPosition(Vector2 pos) => _rb.position = pos;

        /// <summary>Set velocity directly (used by time-rewind restore).</summary>
        public void SetVelocity(Vector2 vel) => _rb.linearVelocity = vel;

        public void ZeroVelocity() => _rb.linearVelocity = Vector2.zero;

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (_groundCheck == null) return;
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(_groundCheck.position, _groundRadius);
        }
#endif
    }
}
