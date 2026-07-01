using System.Collections;
using UnityEngine;
using Peacock.Combat;
using Peacock.Systems;

namespace Peacock.Player
{
    /// <summary>
    /// Handles player melee combat, attack combos, slash VFX arcs, and hitbox coordination.
    /// Uses a modular approach so weapon graphics/VFX can be swapped without changing character sprites.
    /// Auto-generates a WeaponHitBox and glowing Slash VFX if none exist!
    /// </summary>
    [RequireComponent(typeof(PlayerController), typeof(PlayerInput))]
    public class PlayerCombat : MonoBehaviour
    {
        [Header("Attack Settings")]
        [Tooltip("Cooldown between attacks in seconds.")]
        [SerializeField] private float _attackCooldown = 0.35f;
        [Tooltip("Forward lunge impulse applied when attacking.")]
        [SerializeField] private float _attackLungeForce = 4f;
        [Tooltip("Duration the hitbox remains active during a slash.")]
        [SerializeField] private float _hitboxDuration = 0.15f;

        [Header("References")]
        [SerializeField] private HitBox _weaponHitBox;
        [SerializeField] private Transform _slashVFXRoot;

        [Header("Juice & Feedback")]
        [SerializeField] private float _cameraShakeDuration = 0.1f;
        [SerializeField] private float _cameraShakeMagnitude = 0.15f;

        public bool IsAttacking { get; private set; }

        private PlayerController _controller;
        private PlayerInput _input;
        private Animator _animator;
        private Rigidbody2D _rb;
        private float _lastAttackTime = -10f;
        private SpriteRenderer _slashRenderer;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _input = GetComponent<PlayerInput>();
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponentInChildren<Animator>();

            // Auto-create WeaponHitBox child if missing
            if (_weaponHitBox == null)
            {
                _weaponHitBox = GetComponentInChildren<HitBox>();
                if (_weaponHitBox == null)
                {
                    GameObject hitBoxObj = new GameObject("WeaponHitBox");
                    hitBoxObj.transform.SetParent(transform);
                    hitBoxObj.transform.localPosition = new Vector3(0.9f, 0f, 0f);
                    hitBoxObj.layer = gameObject.layer;

                    BoxCollider2D box = hitBoxObj.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;
                    box.size = new Vector2(1.6f, 2.0f);

                    _weaponHitBox = hitBoxObj.AddComponent<HitBox>();
                }
            }

            // Auto-create procedural glowing Slash VFX if missing
            if (_slashVFXRoot == null)
            {
                Transform existingVFX = transform.Find("SlashVFX");
                if (existingVFX != null)
                {
                    _slashVFXRoot = existingVFX;
                }
                else
                {
                    GameObject vfxObj = new GameObject("SlashVFX");
                    vfxObj.transform.SetParent(transform);
                    vfxObj.transform.localPosition = new Vector3(0.9f, 0f, 0f);
                    _slashVFXRoot = vfxObj.transform;

                    _slashRenderer = vfxObj.AddComponent<SpriteRenderer>();
                    // Create a procedural glowing crescent slash or use built-in sprite
                    _slashRenderer.color = new Color(0.3f, 0.9f, 1f, 0.9f);
                    _slashRenderer.sortingOrder = 15;
                    vfxObj.SetActive(false);
                }
            }
        }

        private void Update()
        {
            if (_controller.MovementLocked) return;

            if (_input.AttackPressed && Time.time >= _lastAttackTime + _attackCooldown)
            {
                StartCoroutine(PerformAttackRoutine());
            }
        }

        private IEnumerator PerformAttackRoutine()
        {
            IsAttacking = true;
            _lastAttackTime = Time.time;

            // 1. Lunge forward slightly in facing direction
            float direction = _controller.IsFacingRight ? 1f : -1f;
            _rb.linearVelocity = new Vector2(direction * _attackLungeForce, _rb.linearVelocity.y * 0.5f);

            // 2. Flip weapon/hitbox side based on player direction
            if (_weaponHitBox != null)
            {
                Vector3 pos = _weaponHitBox.transform.localPosition;
                pos.x = Mathf.Abs(pos.x) * direction;
                _weaponHitBox.transform.localPosition = pos;
            }
            if (_slashVFXRoot != null)
            {
                Vector3 pos = _slashVFXRoot.localPosition;
                pos.x = Mathf.Abs(pos.x) * direction;
                _slashVFXRoot.localPosition = pos;
                Vector3 scale = _slashVFXRoot.localScale;
                scale.x = Mathf.Abs(scale.x) * direction;
                _slashVFXRoot.localScale = scale;
            }

            // 3. Trigger animation if animator exists
            if (_animator != null)
            {
                _animator.SetTrigger("Attack");
            }

            // 4. Enable HitBox & VFX
            if (_weaponHitBox != null)
            {
                _weaponHitBox.EnableHitBox();
            }
            if (_slashVFXRoot != null)
            {
                _slashVFXRoot.gameObject.SetActive(true);
            }

            // 5. Trigger screen shake
            if (Camera.main != null)
            {
                CameraFollow camFollow = Camera.main.GetComponent<CameraFollow>();
                if (camFollow != null)
                {
                    camFollow.TriggerShake(_cameraShakeDuration, _cameraShakeMagnitude);
                }
            }

            // Wait for active damage frame
            yield return new WaitForSeconds(_hitboxDuration);

            // Disable HitBox & VFX
            if (_weaponHitBox != null)
            {
                _weaponHitBox.DisableHitBox();
            }
            if (_slashVFXRoot != null)
            {
                _slashVFXRoot.gameObject.SetActive(false);
            }

            // Recovery window
            yield return new WaitForSeconds(_attackCooldown - _hitboxDuration);
            IsAttacking = false;
        }
    }
}
