using System;
using UnityEngine;
using Peacock.Combat;
using Peacock.Core;

namespace Peacock.Player
{
    /// <summary>
    /// Manages player hit points, invincibility frames, damage intake, and death.
    /// Does NOT handle respawning — fires events and lets RespawnManager respond.
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField] private int   _maxHealth           = 100;
        [SerializeField] private float _invincibilityTime   = 0.8f;  // i-frames after taking damage

        // ── Public State ───────────────────────────────────────────────────────
        public int  MaxHealth      => _maxHealth;
        public int  CurrentHealth  { get; private set; }
        public bool IsAlive        => CurrentHealth > 0;
        public bool IsInvincible   { get; private set; }

        // ── Events ─────────────────────────────────────────────────────────────
        /// <summary>(currentHealth, maxHealth)</summary>
        public event Action<int, int> OnHealthChanged;
        public event Action<DamageInfo> OnDamageTaken;
        public event Action OnDeath;

        // ── Private ────────────────────────────────────────────────────────────
        private HurtBox _hurtBox;
        private float   _iFrameTimer;

        // ── Lifecycle ──────────────────────────────────────────────────────────

        private void Awake()
        {
            CurrentHealth = _maxHealth;

            _hurtBox = GetComponentInChildren<HurtBox>();
            if (_hurtBox != null)
                _hurtBox.OnDamageReceived += HandleIncomingDamage;
        }

        private void Update()
        {
            if (!IsInvincible) return;

            _iFrameTimer -= Time.deltaTime;
            if (_iFrameTimer <= 0f)
                EndInvincibility();
        }

        private void OnDestroy()
        {
            if (_hurtBox != null)
                _hurtBox.OnDamageReceived -= HandleIncomingDamage;
        }

        // ── Damage Pipeline ────────────────────────────────────────────────────

        private void HandleIncomingDamage(DamageInfo info)
        {
            if (!IsAlive || IsInvincible) return;

            CurrentHealth = Mathf.Max(0, CurrentHealth - info.Amount);

            OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
            OnDamageTaken?.Invoke(info);
            EventBus.Publish(new PlayerDamagedEvent
            {
                DamageTaken   = info.Amount,
                CurrentHealth = CurrentHealth
            });

            if (CurrentHealth <= 0)
                TriggerDeath();
            else
                BeginInvincibility();
        }

        private void TriggerDeath()
        {
            BeginInvincibility(); // Prevent double-death hits
            OnDeath?.Invoke();
            EventBus.Publish(new PlayerDiedEvent
            {
                DeathPosition = transform.position,
                CoinsLost     = 0  // Filled in by CoinManager
            });
        }

        // ── I-Frames ───────────────────────────────────────────────────────────

        private void BeginInvincibility()
        {
            IsInvincible = true;
            _iFrameTimer = _invincibilityTime;
            _hurtBox?.SetInvulnerable(true);
        }

        private void EndInvincibility()
        {
            IsInvincible = false;
            _hurtBox?.SetInvulnerable(false);
        }

        // ── Public API ─────────────────────────────────────────────────────────

        public void Heal(int amount)
        {
            if (!IsAlive) return;
            CurrentHealth = Mathf.Min(_maxHealth, CurrentHealth + amount);
            OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
        }

        /// <summary>Called by RespawnManager after player respawns.</summary>
        public void RestoreFullHealth()
        {
            CurrentHealth = _maxHealth;
            EndInvincibility();
            OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
        }

        /// <summary>Restore health to a specific value (time-rewind restore).</summary>
        public void SetHealth(int value)
        {
            CurrentHealth = Mathf.Clamp(value, 0, _maxHealth);
            OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
        }

        /// <summary>Temporarily make player immune (cutscene, parry flash, etc.).</summary>
        public void SetInvincible(bool state)
        {
            if (state) BeginInvincibility();
            else       EndInvincibility();
        }
    }
}
