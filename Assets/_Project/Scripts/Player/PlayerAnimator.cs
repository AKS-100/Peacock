using UnityEngine;

namespace Peacock.Player
{
    /// <summary>
    /// Controls the Animator based on PlayerController/PlayerHealth state.
    /// The Animator is a "slave" — this script drives it, not the other way around.
    /// All transitions are set explicitly in code; avoid AnyState transitions in the Animator.
    ///
    /// Animator Parameters expected:
    ///   Float  : Speed      (horizontal speed magnitude)
    ///   Float  : VelocityY  (vertical velocity)
    ///   Bool   : IsGrounded
    ///   Bool   : IsDashing
    ///   Trigger: Attack
    ///   Trigger: Parry
    ///   Trigger: Hurt
    ///   Trigger: Death
    ///   Trigger: TimeRewind
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {
        // ── Animator Parameter Hashes (cached for performance) ─────────────────
        private static readonly int SpeedHash      = Animator.StringToHash("Speed");
        private static readonly int VelocityYHash  = Animator.StringToHash("VelocityY");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int IsDashingHash  = Animator.StringToHash("IsDashing");
        private static readonly int AttackHash     = Animator.StringToHash("Attack");
        private static readonly int ParryHash      = Animator.StringToHash("Parry");
        private static readonly int HurtHash       = Animator.StringToHash("Hurt");
        private static readonly int DeathHash      = Animator.StringToHash("Death");
        private static readonly int TimeRewindHash = Animator.StringToHash("TimeRewind");

        private Animator         _animator;
        private PlayerController _controller;
        private PlayerHealth     _health;

        private void Awake()
        {
            _animator   = GetComponent<Animator>();
            _controller = GetComponentInParent<PlayerController>();
            _health     = GetComponentInParent<PlayerHealth>();
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.OnDamageTaken += _ => TriggerHurt();
                _health.OnDeath       += TriggerDeath;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.OnDamageTaken -= _ => TriggerHurt();
                _health.OnDeath       -= TriggerDeath;
            }
        }

        private void Update()
        {
            if (_controller == null) return;

            _animator.SetFloat(SpeedHash,      Mathf.Abs(_controller.Velocity.x));
            _animator.SetFloat(VelocityYHash,  _controller.Velocity.y);
            _animator.SetBool(IsGroundedHash,  _controller.IsGrounded);
            _animator.SetBool(IsDashingHash,   _controller.IsDashing);
        }

        // ── Trigger Wrappers (called by PlayerCombat, TimeManager, etc.) ───────

        public void TriggerAttack()    => _animator.SetTrigger(AttackHash);
        public void TriggerParry()     => _animator.SetTrigger(ParryHash);
        public void TriggerHurt()      => _animator.SetTrigger(HurtHash);
        public void TriggerDeath()     => _animator.SetTrigger(DeathHash);
        public void TriggerTimeRewind()=> _animator.SetTrigger(TimeRewindHash);
    }
}
