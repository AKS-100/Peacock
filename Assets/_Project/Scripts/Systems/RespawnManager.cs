using System.Collections;
using UnityEngine;
using Peacock.Core;
using Peacock.Player;
using Peacock.Utilities;

namespace Peacock.Systems
{
    /// <summary>
    /// Single source of truth for where the player respawns.
    /// Listens to CheckpointActivatedEvent → stores position.
    /// Listens to PlayerDiedEvent → runs the respawn sequence.
    /// </summary>
    public class RespawnManager : Singleton<RespawnManager>
    {
        [Header("Settings")]
        [SerializeField] private float _respawnDelay = 1.5f;  // Time before player reappears

        private Vector2    _respawnPosition;
        private string     _activeCheckpointGUID;
        private GameObject _playerObject;

        // ── Lifecycle ──────────────────────────────────────────────────────────

        protected override void Awake()
        {
            base.Awake();
            _respawnPosition = Vector2.zero; // Default before first checkpoint
        }

        private void OnEnable()
        {
            EventBus.Subscribe<PlayerDiedEvent>(OnPlayerDied);
            EventBus.Subscribe<CheckpointActivatedEvent>(OnCheckpointActivated);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<PlayerDiedEvent>(OnPlayerDied);
            EventBus.Unsubscribe<CheckpointActivatedEvent>(OnCheckpointActivated);
        }

        // ── Registration ───────────────────────────────────────────────────────

        /// <summary>Player prefab registers itself on Awake.</summary>
        public void RegisterPlayer(GameObject player) => _playerObject = player;

        // ── Event Handlers ─────────────────────────────────────────────────────

        private void OnCheckpointActivated(CheckpointActivatedEvent e)
        {
            _respawnPosition     = e.Position;
            _activeCheckpointGUID = e.CheckpointGUID;
        }

        private void OnPlayerDied(PlayerDiedEvent e)
        {
            if (_playerObject != null)
                StartCoroutine(RespawnSequence());
        }

        // ── Respawn ────────────────────────────────────────────────────────────

        private IEnumerator RespawnSequence()
        {
            // TODO: Trigger screen fade to black here

            _playerObject.SetActive(false);
            yield return new WaitForSecondsRealtime(_respawnDelay);

            _playerObject.transform.position = _respawnPosition;
            _playerObject.SetActive(true);

            // Restore health
            _playerObject.GetComponent<PlayerHealth>()?.RestoreFullHealth();

            // Reset velocity
            _playerObject.GetComponent<PlayerController>()?.ZeroVelocity();

            // TODO: Trigger screen fade in here

            EventBus.Publish(new PlayerRespawnedEvent { SpawnPosition = _respawnPosition });
        }

        // ── Save / Load Support ────────────────────────────────────────────────

        public void SetRespawnData(Vector2 position, string checkpointGUID)
        {
            _respawnPosition     = position;
            _activeCheckpointGUID = checkpointGUID;
        }

        public string ActiveCheckpointGUID => _activeCheckpointGUID;
        public Vector2 RespawnPosition     => _respawnPosition;
    }
}
