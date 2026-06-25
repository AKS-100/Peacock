using System.Collections;
using UnityEngine;
using Peacock.Core;
using Peacock.Utilities;

namespace Peacock.TimeSystem
{
    /// <summary>
    /// Orchestrates all time abilities: Rewind and Freeze.
    /// Time Travel is handled narratively by the SceneManager.
    ///
    /// Architecture:
    ///   TimeManager (this) ← orchestrates
    ///   TimeRewind          ← ring buffer, snapshot/restore logic
    ///   TimeFreeze          ← timestep pause logic
    ///
    /// Resource: Time Feathers
    ///   - Max 3 at start, upgradeable
    ///   - Consumed on Rewind
    ///   - Regenerate over time OR on parry (to reward skill)
    /// </summary>
    public class TimeManager : Singleton<TimeManager>
    {
        [Header("Time Feathers")]
        [SerializeField] private int   _maxTimeFeathers   = 3;
        [SerializeField] private float _featherRechargeTime = 8f;   // Seconds per feather
        [SerializeField] private bool  _feathersRechargeOnParry = true;

        [Header("Rewind Settings")]
        [SerializeField] private float _rewindDuration      = 3f;   // Seconds of history stored
        [SerializeField] private float _rewindPlaybackSpeed = 2f;   // How fast rewind replays

        [Header("Freeze Settings")]
        [SerializeField] private float _freezeDuration = 3f;

        // ── State ──────────────────────────────────────────────────────────────
        public int  CurrentTimeFeathers { get; private set; }
        public bool IsRewinding         { get; private set; }
        public bool IsFrozen            { get; private set; }
        public bool CanRewind  => CurrentTimeFeathers > 0 && !IsRewinding && !IsFrozen;
        public bool CanFreeze  => !IsRewinding && !IsFrozen; // Artifact gating: TBD

        private TimeRewind _timeRewind;
        private TimeFreeze _timeFreeze;
        private float      _rechargeTimer;

        // ── Lifecycle ──────────────────────────────────────────────────────────

        protected override void Awake()
        {
            base.Awake();
            _timeRewind = GetComponent<TimeRewind>();
            _timeFreeze = GetComponent<TimeFreeze>();
            CurrentTimeFeathers = _maxTimeFeathers;
        }

        private void Update()
        {
            TickFeatherRecharge();
        }

        // ── Time Feathers ──────────────────────────────────────────────────────

        private void TickFeatherRecharge()
        {
            if (CurrentTimeFeathers >= _maxTimeFeathers) return;

            _rechargeTimer -= Time.deltaTime;
            if (_rechargeTimer <= 0f)
            {
                AddFeathers(1);
                _rechargeTimer = _featherRechargeTime;
            }
        }

        private void ConsumeFeather()
        {
            CurrentTimeFeathers = Mathf.Max(0, CurrentTimeFeathers - 1);
            _rechargeTimer      = _featherRechargeTime; // Reset recharge on use
        }

        public void AddFeathers(int amount)
        {
            CurrentTimeFeathers = Mathf.Min(_maxTimeFeathers, CurrentTimeFeathers + amount);
        }

        public void RestoreAllFeathers()
        {
            CurrentTimeFeathers = _maxTimeFeathers;
            _rechargeTimer      = 0f;
        }

        /// <summary>Called by ParrySystem when player lands a perfect parry.</summary>
        public void OnPerfectParry()
        {
            if (_feathersRechargeOnParry && CurrentTimeFeathers < _maxTimeFeathers)
                AddFeathers(1);
        }

        // ── Rewind ─────────────────────────────────────────────────────────────

        public void TriggerRewind()
        {
            if (!CanRewind) return;

            ConsumeFeather();
            IsRewinding = true;

            _timeRewind?.StartRewind(_rewindDuration, _rewindPlaybackSpeed);
            EventBus.Publish(new TimeRewindStartedEvent());
        }

        public void EndRewind()
        {
            if (!IsRewinding) return;

            IsRewinding = false;
            _timeRewind?.EndRewind();
            EventBus.Publish(new TimeRewindEndedEvent());
        }

        // ── Freeze ─────────────────────────────────────────────────────────────

        public void TriggerFreeze()
        {
            if (!CanFreeze) return;

            IsFrozen = true;
            _timeFreeze?.StartFreeze(_freezeDuration, OnFreezeComplete);
            EventBus.Publish(new TimeFreezeStartedEvent { Duration = _freezeDuration });
        }

        private void OnFreezeComplete()
        {
            IsFrozen = false;
            EventBus.Publish(new TimeFreezeEndedEvent());
        }

        // ── Upgrade API ────────────────────────────────────────────────────────

        public void UpgradeMaxFeathers(int newMax) => _maxTimeFeathers = newMax;
        public void UpgradeRewindDuration(float newDuration) => _rewindDuration = newDuration;
    }
}
