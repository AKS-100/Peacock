using System;

namespace Peacock.Utilities
{
    /// <summary>
    /// Reusable countdown timer. NOT a MonoBehaviour — tick it manually in Update or FixedUpdate.
    /// Usage: var t = new Timer(2f); t.Start(); // in Update: if (t.Tick(Time.deltaTime)) { ... }
    /// </summary>
    public class Timer
    {
        public float Duration { get; private set; }
        public float TimeRemaining { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsFinished => TimeRemaining <= 0f;
        public float Progress => Duration > 0f ? 1f - (TimeRemaining / Duration) : 1f;

        /// <summary>Fires once when the timer reaches zero.</summary>
        public event Action OnTimerEnd;

        public Timer(float duration)
        {
            Duration = duration;
            TimeRemaining = duration;
        }

        public void Start()
        {
            TimeRemaining = Duration;
            IsRunning = true;
        }

        public void Stop() => IsRunning = false;

        public void Reset()
        {
            TimeRemaining = Duration;
            IsRunning = false;
        }

        /// <summary>
        /// Tick the timer. Call in Update(). Returns true the frame the timer finishes.
        /// </summary>
        public bool Tick(float deltaTime)
        {
            if (!IsRunning || IsFinished) return false;

            TimeRemaining -= deltaTime;
            if (TimeRemaining <= 0f)
            {
                TimeRemaining = 0f;
                IsRunning = false;
                OnTimerEnd?.Invoke();
                return true;
            }
            return false;
        }
    }
}
