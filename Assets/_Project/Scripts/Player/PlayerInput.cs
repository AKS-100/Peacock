using UnityEngine;

namespace Peacock.Player
{
    /// <summary>
    /// Input abstraction layer. All input reading lives here — no other script
    /// should touch Input directly. Swap this for the New Input System later
    /// without touching PlayerController or PlayerCombat.
    ///
    /// Default Keybindings:
    ///   Move        — Arrow Keys / A & D
    ///   Jump        — Space
    ///   Attack      — Z
    ///   Parry       — X
    ///   Dash        — Left Shift
    ///   Time Rewind — Q  (hold to continue rewind)
    ///   Time Freeze — E
    ///   Pause       — Escape
    /// </summary>
    public class PlayerInput : MonoBehaviour
    {
        // ── Continuous ─────────────────────────────────────────────────────────
        public Vector2 MoveInput      { get; private set; }
        public bool    JumpHeld       { get; private set; }
        public bool    TimeRewindHeld { get; private set; }

        // ── Single-Frame ───────────────────────────────────────────────────────
        public bool JumpPressed       { get; private set; }
        public bool JumpReleased      { get; private set; }
        public bool AttackPressed     { get; private set; }
        public bool ParryPressed      { get; private set; }
        public bool DashPressed       { get; private set; }
        public bool TimeRewindPressed { get; private set; }
        public bool TimeFreezePressed { get; private set; }
        public bool PausePressed      { get; private set; }

        [Header("Key Bindings")]
        [SerializeField] private KeyCode _jumpKey       = KeyCode.Space;
        [SerializeField] private KeyCode _attackKey     = KeyCode.Z;
        [SerializeField] private KeyCode _parryKey      = KeyCode.X;
        [SerializeField] private KeyCode _dashKey       = KeyCode.LeftShift;
        [SerializeField] private KeyCode _timeRewindKey = KeyCode.Q;
        [SerializeField] private KeyCode _timeFreezeKey = KeyCode.E;
        [SerializeField] private KeyCode _pauseKey      = KeyCode.Escape;

        private void Update()
        {
            // ── Read Movement ──────────────────────────────────────────────────
            MoveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

            // ── Held Buttons ───────────────────────────────────────────────────
            JumpHeld       = Input.GetKey(_jumpKey);
            TimeRewindHeld = Input.GetKey(_timeRewindKey);

            // ── Pressed This Frame ─────────────────────────────────────────────
            JumpPressed       = Input.GetKeyDown(_jumpKey);
            JumpReleased      = Input.GetKeyUp(_jumpKey);
            AttackPressed     = Input.GetKeyDown(_attackKey);
            ParryPressed      = Input.GetKeyDown(_parryKey);
            DashPressed       = Input.GetKeyDown(_dashKey);
            TimeRewindPressed = Input.GetKeyDown(_timeRewindKey);
            TimeFreezePressed = Input.GetKeyDown(_timeFreezeKey);
            PausePressed      = Input.GetKeyDown(_pauseKey);
        }
    }
}
