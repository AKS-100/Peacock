using System.Collections.Generic;
using UnityEngine;

namespace Peacock.TimeSystem
{
    /// <summary>
    /// Core rewind system using a fixed-size ring buffer.
    /// Records world snapshots every FixedUpdate. On rewind, replays them in reverse.
    ///
    /// Ring Buffer Design:
    ///   - Pre-allocated array — no GC during gameplay
    ///   - Size = rewindDuration * Time.fixedDeltaTime (e.g. 3s * 50hz = 150 slots)
    ///   - Circular write pointer, linear reverse read during rewind
    ///
    /// Must be on the same GameObject as TimeManager.
    /// </summary>
    public class TimeRewind : MonoBehaviour
    {
        // ── Ring Buffer ────────────────────────────────────────────────────────
        private TimeSnapshot[] _buffer;
        private int  _writeIndex   = 0;
        private int  _snapshotCount = 0;
        private int  _readIndex    = 0;

        // ── State ──────────────────────────────────────────────────────────────
        private bool  _recording = false;
        private bool  _rewinding = false;
        private float _playbackSpeed;

        // ── References ─────────────────────────────────────────────────────────
        private List<ITimeAffected> _trackedObjects = new List<ITimeAffected>();

        // ── Setup ──────────────────────────────────────────────────────────────

        public void Initialize(float rewindDuration)
        {
            int bufferSize = Mathf.CeilToInt(rewindDuration / Time.fixedDeltaTime) + 10;
            _buffer = new TimeSnapshot[bufferSize];
            _recording = true;
            Debug.Log($"[TimeRewind] Buffer initialized: {bufferSize} slots ({rewindDuration}s)");
        }

        // ── Object Registration ────────────────────────────────────────────────

        /// <summary>
        /// Register any ITimeAffected object to be snapshotted each frame.
        /// Call this in Awake/Start on player, enemies, and projectiles.
        /// </summary>
        public void Register(ITimeAffected obj)
        {
            if (!_trackedObjects.Contains(obj))
                _trackedObjects.Add(obj);
        }

        public void Unregister(ITimeAffected obj)
        {
            _trackedObjects.Remove(obj);
        }

        // ── Recording ──────────────────────────────────────────────────────────

        private void FixedUpdate()
        {
            if (_rewinding || !_recording || _buffer == null) return;

            // Build snapshot — each tracked object writes its own piece
            var snapshot = new TimeSnapshot
            {
                Timestamp   = Time.time,
                // Note: Player/enemy-specific data is populated by their RecordSnapshot()
                // For now we tick them; richer snapshot data added in Phase 3
            };

            foreach (var obj in _trackedObjects)
                obj.RecordSnapshot();

            _buffer[_writeIndex] = snapshot;
            _writeIndex = (_writeIndex + 1) % _buffer.Length;
            _snapshotCount = Mathf.Min(_snapshotCount + 1, _buffer.Length);
        }

        // ── Rewind ─────────────────────────────────────────────────────────────

        public void StartRewind(float duration, float playbackSpeed)
        {
            if (_snapshotCount == 0) return;

            _rewinding     = true;
            _playbackSpeed = playbackSpeed;

            // Start reading from the most recent snapshot backwards
            _readIndex = (_writeIndex - 1 + _buffer.Length) % _buffer.Length;

            foreach (var obj in _trackedObjects)
                obj.OnRewindStart();
        }

        public void EndRewind()
        {
            _rewinding = false;
            _recording = true;

            foreach (var obj in _trackedObjects)
                obj.OnRewindEnd();
        }

        private void Update()
        {
            if (!_rewinding || _buffer == null) return;
            if (_snapshotCount == 0) { EndRewind(); return; }

            // Step backwards through the buffer
            var snapshot = _buffer[_readIndex];

            foreach (var obj in _trackedObjects)
                obj.RestoreSnapshot(snapshot);

            _readIndex = (_readIndex - 1 + _buffer.Length) % _buffer.Length;
            _snapshotCount--;

            if (_snapshotCount == 0)
                GetComponent<TimeManager>()?.EndRewind();
        }
    }
}
