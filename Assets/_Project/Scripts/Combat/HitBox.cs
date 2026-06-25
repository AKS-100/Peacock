using UnityEngine;
using Peacock.Utilities;

namespace Peacock.Combat
{
    /// <summary>
    /// Represents an active attack hitbox. Enable/disable is driven by Animation Events
    /// to ensure frame-perfect hit detection in sync with the animation.
    ///
    /// Animation Events to call:
    ///   EnableHitBox()  — at the start of the damage frame
    ///   DisableHitBox() — at the end of the damage frame
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class HitBox : MonoBehaviour
    {
        [Header("Damage Values")]
        [SerializeField] private int _damage = 10;
        [SerializeField] private float _knockbackForce = 5f;
        [SerializeField] private float _hitStopFrames = 5f;
        [SerializeField] private float _postureDamage = 15f;
        [SerializeField] private bool _isParriable = true;

        [Header("Layers")]
        [SerializeField] private LayerMask _targetLayers;

        private Collider2D _col;
        private GameObject _owner;

        private void Awake()
        {
            _col = GetComponent<Collider2D>();
            _col.isTrigger = true;
            _owner = transform.root.gameObject;
            DisableHitBox(); // Always start disabled
        }

        // ── Animation Event Callbacks ──────────────────────────────────────────

        /// <summary>Called by Animation Event — opens the damage window.</summary>
        public void EnableHitBox()  => _col.enabled = true;

        /// <summary>Called by Animation Event — closes the damage window.</summary>
        public void DisableHitBox() => _col.enabled = false;

        // ── Collision ──────────────────────────────────────────────────────────

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_targetLayers.Contains(other.gameObject.layer)) return;

            var hurtBox = other.GetComponent<HurtBox>();
            if (hurtBox == null || hurtBox.Owner == _owner) return; // Don't hit self

            var info = new DamageInfo
            {
                Amount             = _damage,
                KnockbackForce     = _knockbackForce,
                KnockbackDirection = ((Vector2)(other.transform.position - transform.position)).normalized,
                HitStopFrames      = _hitStopFrames,
                PostureDamage      = _postureDamage,
                IsParriable        = _isParriable,
                Source             = _owner
            };

            hurtBox.ReceiveDamage(info);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (TryGetComponent(out Collider2D col))
            {
                Gizmos.color = col.enabled ? new Color(1f, 0f, 0f, 0.4f) : new Color(1f, 0.5f, 0f, 0.2f);
                Gizmos.DrawCube(col.bounds.center, col.bounds.size);
            }
        }
#endif
    }
}
