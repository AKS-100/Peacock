using UnityEngine;
using Peacock.Core;

namespace Peacock.World
{
    /// <summary>
    /// HK-style coin shade. Spawned at the player's death position carrying their lost coins.
    /// The player must reach and touch this to recover the coins.
    /// If the player dies again before reaching it, the shade (and coins) are destroyed.
    ///
    /// Integrates with EventBus:
    ///   - Spawned in response to PlayerDiedEvent (by CoinManager, TBD)
    ///   - Listens for PlayerDiedEvent while active — destroys self if player dies again
    ///   - Fires CoinShadeCollectedEvent when touched
    /// </summary>
    public class CoinShade : MonoBehaviour
    {
        [Header("Contents")]
        [SerializeField] private int _coinAmount;

        [Header("Visuals")]
        [SerializeField] private Animator  _animator;
        [SerializeField] private ParticleSystem _collectVFX;
        [SerializeField] private ParticleSystem _destroyVFX;

        private bool _collected = false;

        private static readonly int IdleHash    = Animator.StringToHash("Idle");
        private static readonly int CollectHash = Animator.StringToHash("Collect");

        // ── Setup ──────────────────────────────────────────────────────────────

        public void Initialize(int coins)
        {
            _coinAmount = coins;
            _animator?.SetTrigger(IdleHash);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<PlayerDiedEvent>(OnPlayerDiedAgain);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<PlayerDiedEvent>(OnPlayerDiedAgain);
        }

        // ── Collection ─────────────────────────────────────────────────────────

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_collected || !other.CompareTag("Player")) return;
            Collect();
        }

        private void Collect()
        {
            _collected = true;
            _animator?.SetTrigger(CollectHash);
            _collectVFX?.Play();

            EventBus.Publish(new CoinShadeCollectedEvent { CoinsRecovered = _coinAmount });

            Destroy(gameObject, 0.5f); // Brief delay for VFX
        }

        // ── Second Death ───────────────────────────────────────────────────────

        private void OnPlayerDiedAgain(PlayerDiedEvent e)
        {
            if (_collected) return;

            _destroyVFX?.Play();
            _destroyVFX?.transform.SetParent(null); // Detach VFX before destroy
            Destroy(gameObject);
        }

        // ── Properties ─────────────────────────────────────────────────────────

        public int CoinAmount => _coinAmount;

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, 0.4f);
        }
#endif
    }
}
