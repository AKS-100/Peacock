using System;
using System.Collections;
using UnityEngine;
using Peacock.Core;
using Peacock.Utilities;

namespace Peacock.World
{
    /// <summary>
    /// Rest/save point for the player. One per area.
    /// When the player enters the trigger, broadcasts CheckpointActivatedEvent.
    /// Each checkpoint has a stable GUID so the save file can reference it.
    /// </summary>
    public class Checkpoint : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private string _guid;

        [Header("Spawn")]
        [Tooltip("Where the player appears when respawning from this checkpoint. Defaults to this transform.")]
        [SerializeField] private Transform _spawnPoint;

        [Header("Visuals")]
        [SerializeField] private Animator _animator;
        [SerializeField] private ParticleSystem _activateVFX;

        public bool IsActivated { get; private set; }

        private static readonly int ActivatedHash = Animator.StringToHash("Activated");

        private void Awake()
        {
            if (string.IsNullOrEmpty(_guid))
                _guid = Guid.NewGuid().ToString();

            if (_spawnPoint == null)
                _spawnPoint = transform;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsActivated || !other.CompareTag("Player")) return;
            Activate();
        }

        private void Activate()
        {
            IsActivated = true;

            _animator?.SetTrigger(ActivatedHash);
            _activateVFX?.Play();

            EventBus.Publish(new CheckpointActivatedEvent
            {
                CheckpointGUID = _guid,
                Position       = _spawnPoint.position
            });

            // TODO: Trigger save via SaveSystem
            Debug.Log($"[Checkpoint] Activated: {_guid}");
        }

        // ── Public ─────────────────────────────────────────────────────────────

        public string GUID        => _guid;
        public Vector2 SpawnPoint => _spawnPoint.position;

        /// <summary>Called by SaveSystem to restore checkpoint state on load.</summary>
        public void SetActivatedSilently()
        {
            IsActivated = true;
            _animator?.SetTrigger(ActivatedHash);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (string.IsNullOrEmpty(_guid))
                _guid = Guid.NewGuid().ToString();
        }

        private void OnDrawGizmosSelected()
        {
            var spawnPos = _spawnPoint != null ? _spawnPoint.position : transform.position;
            Gizmos.color = IsActivated ? Color.green : new Color(1f, 0.85f, 0f);
            Gizmos.DrawWireSphere(spawnPos, 0.3f);
            Gizmos.DrawLine(transform.position, spawnPos);
        }
#endif
    }
}
