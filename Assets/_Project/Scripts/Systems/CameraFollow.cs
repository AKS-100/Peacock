using UnityEngine;

namespace Peacock.Systems
{
    /// <summary>
    /// Smooth 2D camera controller with velocity-based look-ahead, position damping, 
    /// optional level boundary clamping, and built-in screen shake capabilities.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target & Offset")]
        [Tooltip("Target transform to follow. If null, automatically searches for tag 'Player'.")]
        [SerializeField] private Transform _target;
        [Tooltip("Offset relative to target position.")]
        [SerializeField] private Vector3 _offset = new Vector3(0f, 1.5f, -10f);

        [Header("Smoothness & Damping")]
        [Tooltip("Approximate time it takes the camera to reach the target. Smaller = tighter follow.")]
        [Range(0.01f, 1f)]
        [SerializeField] private float _smoothTime = 0.15f;
        [Tooltip("Maximum camera follow speed.")]
        [SerializeField] private float _maxSpeed = 50f;

        [Header("Look Ahead")]
        [Tooltip("Horizontal look-ahead distance based on player movement direction.")]
        [SerializeField] private float _lookAheadDistance = 2f;
        [Tooltip("Speed at which the look-ahead offset shifts when turning.")]
        [SerializeField] private float _lookAheadSpeed = 3f;

        [Header("Boundary Clamping")]
        [Tooltip("Enable to prevent the camera from leaving level boundaries.")]
        [SerializeField] private bool _useBounds = false;
        [SerializeField] private Vector2 _minBounds = new Vector2(-50f, -10f);
        [SerializeField] private Vector2 _maxBounds = new Vector2(50f, 20f);

        // Internal state
        private Vector3 _currentVelocity;
        private float _currentLookAheadX;
        private float _targetLookAheadX;
        private Vector3 _lastTargetPosition;

        // Screen Shake state
        private float _shakeDuration = 0f;
        private float _shakeMagnitude = 0f;
        private float _shakeTimer = 0f;

        private void Start()
        {
            if (_target == null)
            {
                GameObject playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null)
                {
                    _target = playerObj.transform;
                }
            }

            if (_target != null)
            {
                _lastTargetPosition = _target.position;
                // Snap camera immediately to start position
                transform.position = CalculateTargetPosition() + new Vector3(0, 0, _offset.z);
            }
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            // 1. Calculate look-ahead based on target movement direction
            float moveDeltaX = _target.position.x - _lastTargetPosition.x;
            if (Mathf.Abs(moveDeltaX) > 0.01f)
            {
                _targetLookAheadX = Mathf.Sign(moveDeltaX) * _lookAheadDistance;
            }
            _currentLookAheadX = Mathf.Lerp(_currentLookAheadX, _targetLookAheadX, Time.deltaTime * _lookAheadSpeed);
            _lastTargetPosition = _target.position;

            // 2. Compute desired position
            Vector3 desiredPosition = CalculateTargetPosition();

            // 3. SmoothDamp towards desired position
            Vector3 smoothedPosition = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref _currentVelocity,
                _smoothTime,
                _maxSpeed,
                Time.deltaTime
            );

            // 4. Apply boundary clamping if enabled
            if (_useBounds)
            {
                smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, _minBounds.x, _maxBounds.x);
                smoothedPosition.y = Mathf.Clamp(smoothedPosition.y, _minBounds.y, _maxBounds.y);
            }

            // 5. Ensure Z remains constant
            smoothedPosition.z = _offset.z;

            // 6. Apply screen shake if active
            Vector3 shakeOffset = Vector3.zero;
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                float damping = _shakeTimer / _shakeDuration;
                shakeOffset = Random.insideUnitSphere * (_shakeMagnitude * damping);
                shakeOffset.z = 0f; // Keep shake 2D
            }

            transform.position = smoothedPosition + shakeOffset;
        }

        private Vector3 CalculateTargetPosition()
        {
            return new Vector3(
                _target.position.x + _offset.x + _currentLookAheadX,
                _target.position.y + _offset.y,
                _offset.z
            );
        }

        /// <summary>
        /// Trigger a screen shake effect.
        /// </summary>
        /// <param name="duration">Duration in seconds.</param>
        /// <param name="magnitude">Intensity of the shake.</param>
        public void TriggerShake(float duration, float magnitude)
        {
            _shakeDuration = duration;
            _shakeTimer = duration;
            _shakeMagnitude = magnitude;
        }

        private void OnDrawGizmosSelected()
        {
            if (_useBounds)
            {
                Gizmos.color = Color.cyan;
                Vector3 center = new Vector3((_minBounds.x + _maxBounds.x) * 0.5f, (_minBounds.y + _maxBounds.y) * 0.5f, 0f);
                Vector3 size = new Vector3(_maxBounds.x - _minBounds.x, _maxBounds.y - _minBounds.y, 1f);
                Gizmos.DrawWireCube(center, size);
            }
        }
    }
}
