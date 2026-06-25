using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Peacock.TimeSystem
{
    /// <summary>
    /// Implements the TimeFreeze ability. Halts all ITimeAffected objects while
    /// the player remains active (using unscaled time).
    ///
    /// Does NOT use Time.timeScale = 0 because that would freeze animations.
    /// Instead, we kinematically freeze Rigidbody2Ds and pause AI via ITimeAffected.
    ///
    /// Boss immunity: checked via EnemyStatData.IsTimeFreezeImmune (handled in EnemyBase).
    /// </summary>
    public class TimeFreeze : MonoBehaviour
    {
        private List<ITimeAffected> _frozenObjects = new List<ITimeAffected>();
        private Coroutine           _freezeRoutine;

        public bool IsFreezing { get; private set; }

        // ── Object Registration ────────────────────────────────────────────────

        public void Register(ITimeAffected obj)
        {
            if (!_frozenObjects.Contains(obj))
                _frozenObjects.Add(obj);
        }

        public void Unregister(ITimeAffected obj) => _frozenObjects.Remove(obj);

        // ── Freeze ─────────────────────────────────────────────────────────────

        public void StartFreeze(float duration, Action onComplete = null)
        {
            if (IsFreezing) return;

            if (_freezeRoutine != null)
                StopCoroutine(_freezeRoutine);

            _freezeRoutine = StartCoroutine(FreezeRoutine(duration, onComplete));
        }

        public void EndFreeze()
        {
            if (_freezeRoutine != null)
            {
                StopCoroutine(_freezeRoutine);
                _freezeRoutine = null;
            }
            DeactivateFreeze();
        }

        private IEnumerator FreezeRoutine(float duration, Action onComplete)
        {
            ActivateFreeze();
            yield return new WaitForSecondsRealtime(duration); // Unscaled — player still moves
            DeactivateFreeze();
            onComplete?.Invoke();
        }

        private void ActivateFreeze()
        {
            IsFreezing = true;
            foreach (var obj in _frozenObjects)
                obj.OnFreezeStart();
        }

        private void DeactivateFreeze()
        {
            IsFreezing = false;
            foreach (var obj in _frozenObjects)
                obj.OnFreezeEnd();
        }
    }
}
