using Peacock.TimeSystem;

namespace Peacock.TimeSystem
{
    /// <summary>
    /// Implement on any object that should respond to PeaCock's time manipulation system.
    ///
    /// Who implements this:
    ///   - PlayerController / PlayerHealth  (player state restored on rewind)
    ///   - EnemyBase                        (enemies frozen/rewound)
    ///   - Projectile                       (projectiles rewound / frozen mid-flight)
    ///   - Environmental hazards (optional)
    ///
    /// The TimeRewind system calls RecordSnapshot every FixedUpdate.
    /// On rewind, it calls RestoreSnapshot in reverse order.
    /// </summary>
    public interface ITimeAffected
    {
        /// <summary>
        /// Called every physics frame during normal play.
        /// Record the object's current state into the TimeRewind ring buffer.
        /// </summary>
        void RecordSnapshot();

        /// <summary>
        /// Called each frame during active rewind.
        /// Restore the object to the given past snapshot.
        /// </summary>
        void RestoreSnapshot(TimeSnapshot snapshot);

        /// <summary>Called once at the moment rewind begins.</summary>
        void OnRewindStart();

        /// <summary>Called once when rewind finishes and time resumes normally.</summary>
        void OnRewindEnd();

        /// <summary>Called once when TimeFreeze activates.</summary>
        void OnFreezeStart();

        /// <summary>Called once when TimeFreeze deactivates.</summary>
        void OnFreezeEnd();
    }
}
