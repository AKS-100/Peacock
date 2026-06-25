using System;
using UnityEngine;

namespace Peacock.Combat
{
    /// <summary>
    /// Receives damage from HitBox and forwards it via event.
    /// Deliberately decoupled from Health — just a relay.
    /// Attach as a child of the entity, with its own trigger Collider2D.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class HurtBox : MonoBehaviour
    {
        /// <summary>Fired when a valid HitBox strikes this HurtBox.</summary>
        public event Action<DamageInfo> OnDamageReceived;

        /// <summary>The root GameObject owning this HurtBox (used to prevent self-hits).</summary>
        public GameObject Owner { get; private set; }

        [Tooltip("When true, all incoming damage is ignored.")]
        [SerializeField] private bool _isInvulnerable = false;

        private void Awake()
        {
            Owner = transform.root.gameObject;
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        /// <summary>Called by HitBox when it detects this HurtBox.</summary>
        public void ReceiveDamage(DamageInfo info)
        {
            if (_isInvulnerable) return;
            OnDamageReceived?.Invoke(info);
        }

        /// <summary>Toggle invulnerability (i-frames, death animation, etc.).</summary>
        public void SetInvulnerable(bool state) => _isInvulnerable = state;

        public bool IsInvulnerable => _isInvulnerable;

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (TryGetComponent(out Collider2D col))
            {
                Gizmos.color = _isInvulnerable
                    ? new Color(0f, 0f, 1f, 0.2f)
                    : new Color(0f, 1f, 0f, 0.25f);
                Gizmos.DrawCube(col.bounds.center, col.bounds.size);
            }
        }
#endif
    }
}
