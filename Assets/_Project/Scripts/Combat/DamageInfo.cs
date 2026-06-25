using UnityEngine;

namespace Peacock.Combat
{
    /// <summary>
    /// Immutable data container passed from HitBox → HurtBox → Health system.
    /// Contains everything needed to process a single damage event.
    /// </summary>
    public struct DamageInfo
    {
        /// <summary>Raw health points removed.</summary>
        public int Amount;

        /// <summary>Force applied to the receiver's Rigidbody2D on hit.</summary>
        public float KnockbackForce;

        /// <summary>Direction of the knockback impulse (normalized).</summary>
        public Vector2 KnockbackDirection;

        /// <summary>Frames to freeze Time.timeScale on impact (game-feel hit-stop).</summary>
        public float HitStopFrames;

        /// <summary>Amount added to the receiver's posture bar.</summary>
        public float PostureDamage;

        /// <summary>Whether this attack can be parried by the player.</summary>
        public bool IsParriable;

        /// <summary>The GameObject that owns the HitBox that dealt this damage.</summary>
        public GameObject Source;

        public static DamageInfo Default => new DamageInfo
        {
            Amount           = 10,
            KnockbackForce   = 5f,
            KnockbackDirection = Vector2.right,
            HitStopFrames    = 5f,
            PostureDamage    = 15f,
            IsParriable      = true,
            Source           = null
        };
    }
}
