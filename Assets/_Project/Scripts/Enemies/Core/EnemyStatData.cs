using UnityEngine;

namespace Peacock.Enemies
{
    /// <summary>
    /// ScriptableObject data container for all enemy stats.
    /// Create via: Assets > Create > Peacock > Enemy > Stat Data
    ///
    /// Benefits of keeping stats here instead of hardcoded:
    ///   - Tune values in Inspector without recompiling
    ///   - Share the same stats across multiple enemy variants
    ///   - Override per-instance in Inspector on the Prefab
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyStatData_New", menuName = "Peacock/Enemy/Stat Data")]
    public class EnemyStatData : ScriptableObject
    {
        [Header("Health")]
        public int MaxHealth = 50;

        [Header("Movement")]
        public float MoveSpeed      = 3f;
        public float PatrolWaitTime = 1.5f;  // Pause at patrol endpoints

        [Header("Detection")]
        public float DetectionRange = 5.5f;
        public float AttackRange    = 1.5f;
        public float LoseAggroRange = 8f;    // Stops chasing beyond this

        [Header("Combat")]
        public int   AttackDamage    = 10;
        public float AttackCooldown  = 1.5f;
        public float AttackWindupTime = 0.4f; // Telegraph duration before hitbox is live
        public float KnockbackForce  = 4f;
        public float PostureDamage   = 20f;   // Applied to player per hit

        [Header("Posture (for bosses)")]
        public float MaxPosture          = 100f;
        public float PostureRecoveryRate = 8f;  // Per second when not being hit

        [Header("Rewards")]
        public int CoinReward = 5;

        [Header("Time System")]
        [Tooltip("Bosses with this true are immune to TimeFreeze artifact.")]
        public bool IsTimeFreezeImmune = false;
    }
}
