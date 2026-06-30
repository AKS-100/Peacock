using System;
using UnityEngine;
using Peacock.Combat;
using Peacock.TimeSystem;
using Peacock.Enemies.AI;

namespace Peacock.Enemies
{
    /// <summary>
    /// Abstract base for all enemies.
    /// Provides: stats, health, death, state machine, player detection, flip, time-system integration.
    /// Extend this for specific enemy types (GroundEnemy, FlyingEnemy, BossEnemy).
    ///
    /// Subclasses must implement InitializeStateMachine().
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class EnemyBase : MonoBehaviour, ITimeAffected
    {
        [Header("Data")]
        [SerializeField] protected EnemyStatData _stats;

        [Header("Detection")]
        [SerializeField] protected LayerMask _playerLayer;

        // ── Public State ───────────────────────────────────────────────────────
        public int  CurrentHealth  { get; protected set; }
        public bool IsAlive        => CurrentHealth > 0;
        public bool IsFacingRight  { get; protected set; } = true;
        public EnemyStatData Stats => _stats;

        // ── Events ─────────────────────────────────────────────────────────────
        public event Action<EnemyBase> OnDeath;

        // ── Protected ──────────────────────────────────────────────────────────
        protected Rigidbody2D _rb;
        protected Animator    _animator;
        protected HurtBox     _hurtBox;
        protected StateMachine _stateMachine;
        protected Transform   _player;

        // ── Lifecycle ──────────────────────────────────────────────────────────

        protected virtual void Awake()
        {
            _rb        = GetComponent<Rigidbody2D>();
            _animator  = GetComponentInChildren<Animator>();
            _hurtBox   = GetComponentInChildren<HurtBox>();
            _rb.freezeRotation = true;

            CurrentHealth = _stats != null ? _stats.MaxHealth : 50;

            if (_hurtBox != null)
                _hurtBox.OnDamageReceived += TakeDamage;

            _stateMachine = new StateMachine();
        }

        protected virtual void Start()
        {
            // Cache player — avoid FindObjectOfType in Update
            var playerGO = GameObject.FindGameObjectWithTag("Player");
            if (playerGO != null) _player = playerGO.transform;

            InitializeStateMachine();
        }

        protected virtual void Update()   => _stateMachine?.Tick(Time.deltaTime);
        protected virtual void FixedUpdate() => _stateMachine?.FixedTick(Time.fixedDeltaTime);

        protected virtual void OnDestroy()
        {
            if (_hurtBox != null)
                _hurtBox.OnDamageReceived -= TakeDamage;
        }

        // ── Abstract ───────────────────────────────────────────────────────────

        /// <summary>Set up and initialize the state machine with the starting state.</summary>
        protected abstract void InitializeStateMachine();

        // ── Combat ─────────────────────────────────────────────────────────────

        public virtual void TakeDamage(DamageInfo info)
        {
            if (!IsAlive) return;

            CurrentHealth -= info.Amount;

            if (CurrentHealth <= 0)
                Die();
            else
                OnHit(info);
        }

        protected virtual void OnHit(DamageInfo info)
        {
            // Knockback impulse
            _rb.AddForce(info.KnockbackDirection * info.KnockbackForce, ForceMode2D.Impulse);
        }

        protected virtual void Die()
        {
            CurrentHealth = 0;
            _hurtBox?.SetInvulnerable(true);
            OnDeath?.Invoke(this);
            // State machine transitions to DeathState which handles animation + Destroy
        }

        // ── Utility ────────────────────────────────────────────────────────────

        protected bool IsPlayerInRange(float range)
            => _player != null && Vector2.Distance(transform.position, _player.position) <= range;

        protected bool IsPlayerInAttackRange()   => IsPlayerInRange(_stats.AttackRange);
        protected bool IsPlayerInDetectRange()   => IsPlayerInRange(_stats.DetectionRange);
        protected bool IsPlayerOutsideAggroRange()
            => _player == null || Vector2.Distance(transform.position, _player.position) > _stats.LoseAggroRange;

        protected void Flip()
        {
            IsFacingRight      = !IsFacingRight;
            var s              = transform.localScale;
            s.x               *= -1f;
            transform.localScale = s;
        }

        protected void FacePlayer()
        {
            if (_player == null) return;
            bool shouldFaceRight = _player.position.x > transform.position.x;
            if (shouldFaceRight != IsFacingRight) Flip();
        }

        // ── ITimeAffected ──────────────────────────────────────────────────────

        public virtual void RecordSnapshot() { }
        public virtual void RestoreSnapshot(TimeSnapshot snapshot) { }

        public virtual void OnRewindStart()
        {
            _rb.linearVelocity = Vector2.zero;
            _rb.bodyType = RigidbodyType2D.Kinematic;
        }

        public virtual void OnRewindEnd()
        {
            _rb.bodyType = RigidbodyType2D.Dynamic;
        }

        public virtual void OnFreezeStart()
        {
            if (_stats != null && _stats.IsTimeFreezeImmune) return;
            _rb.linearVelocity = Vector2.zero;
            _rb.bodyType = RigidbodyType2D.Kinematic;
        }

        public virtual void OnFreezeEnd()
        {
            if (_stats != null && _stats.IsTimeFreezeImmune) return;
            _rb.bodyType = RigidbodyType2D.Dynamic;
        }

#if UNITY_EDITOR
        protected virtual void OnDrawGizmosSelected()
        {
            if (_stats == null) return;
            Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, _stats.DetectionRange);
            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, _stats.AttackRange);
        }
#endif
    }
}
