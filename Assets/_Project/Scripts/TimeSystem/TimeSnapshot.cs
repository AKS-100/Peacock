using System.Collections.Generic;
using UnityEngine;

namespace Peacock.TimeSystem
{
    /// <summary>
    /// Immutable snapshot of all time-affected objects at one physics frame.
    /// Stored in a ring buffer inside TimeRewind. Pre-allocated to avoid GC.
    /// </summary>
    [System.Serializable]
    public struct TimeSnapshot
    {
        public float Timestamp;

        // ── Player ─────────────────────────────────────────────────────────────
        public Vector2 PlayerPosition;
        public Vector2 PlayerVelocity;
        public int     PlayerHealth;
        public bool    PlayerFacingRight;
        public int     PlayerAnimatorStateHash; // Animator.GetCurrentAnimatorStateInfo(0).fullPathHash

        // ── Enemies ────────────────────────────────────────────────────────────
        public EnemySnapshot[]      Enemies;

        // ── Projectiles ────────────────────────────────────────────────────────
        public ProjectileSnapshot[] Projectiles;
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  Per-Entity Snapshot Types
    // ─────────────────────────────────────────────────────────────────────────

    [System.Serializable]
    public struct EnemySnapshot
    {
        public int     InstanceID;    // GameObject.GetInstanceID()
        public Vector2 Position;
        public Vector2 Velocity;
        public int     Health;
        public bool    IsAlive;
        public bool    IsFacingRight;
        // Add animation state hash here if needed later
    }

    [System.Serializable]
    public struct ProjectileSnapshot
    {
        public int     InstanceID;
        public Vector2 Position;
        public Vector2 Velocity;
        public bool    IsActive;
    }
}
