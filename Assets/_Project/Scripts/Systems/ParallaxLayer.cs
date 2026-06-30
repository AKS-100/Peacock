using UnityEngine;

namespace Peacock.Systems
{
    /// <summary>
    /// Handles infinite horizontal parallax scrolling for background layers.
    /// Creates atmospheric depth by scrolling relative to the camera at customizable ratios.
    /// Automatically spawns seamless edge clones for infinite level width.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class ParallaxLayer : MonoBehaviour
    {
        [Header("Parallax Settings")]
        [Tooltip("Horizontal movement relative to camera (0 = still in distant sky, 0.5 = midground, 1 = moves with foreground world).")]
        [Range(0f, 1f)]
        [SerializeField] private float _parallaxFactorX = 0.5f;

        [Tooltip("Vertical movement relative to camera.")]
        [Range(0f, 1f)]
        [SerializeField] private float _parallaxFactorY = 0.1f;

        [Tooltip("Enable automatic horizontal tiling/looping.")]
        [SerializeField] private bool _infiniteLoopX = true;

        [Header("Atmospheric Drift (Optional)")]
        [Tooltip("Continuous slow drift speed (great for floating clouds or wind particles).")]
        [SerializeField] private float _autoScrollSpeedX = 0f;

        private Transform _cameraTransform;
        private float _spriteWidth;
        private float _startPosX;
        private float _startPosY;

        private void Start()
        {
            if (Camera.main != null)
            {
                _cameraTransform = Camera.main.transform;
            }

            _startPosX = transform.position.x;
            _startPosY = transform.position.y;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr.sprite != null)
            {
                // Account for scale when calculating width
                _spriteWidth = sr.bounds.size.x;
            }

            // Create seamless loop clones on left and right
            if (_infiniteLoopX && _spriteWidth > 0f)
            {
                CreateLoopClone(-_spriteWidth);
                CreateLoopClone(_spriteWidth);
            }
        }

        private void CreateLoopClone(float offsetX)
        {
            GameObject clone = new GameObject($"{gameObject.name}_Clone_{offsetX}");
            clone.transform.SetParent(transform.parent != null ? transform.parent : null);
            clone.transform.position = transform.position + new Vector3(offsetX, 0f, 0f);
            clone.transform.localScale = transform.localScale;
            clone.transform.rotation = transform.rotation;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            SpriteRenderer cloneSr = clone.AddComponent<SpriteRenderer>();
            cloneSr.sprite = sr.sprite;
            cloneSr.color = sr.color;
            cloneSr.sortingLayerID = sr.sortingLayerID;
            cloneSr.sortingLayerName = sr.sortingLayerName;
            cloneSr.sortingOrder = sr.sortingOrder;
            cloneSr.material = sr.material;

            ParallaxChild child = clone.AddComponent<ParallaxChild>();
            child.Init(this, offsetX);
        }

        private void LateUpdate()
        {
            if (_cameraTransform == null)
            {
                if (Camera.main != null) _cameraTransform = Camera.main.transform;
                else return;
            }

            // Continuous drift
            if (Mathf.Abs(_autoScrollSpeedX) > 0.0001f)
            {
                _startPosX += _autoScrollSpeedX * Time.deltaTime;
            }

            float distFromStart = _cameraTransform.position.x * (1f - _parallaxFactorX);
            float moveX = _cameraTransform.position.x * _parallaxFactorX;
            float moveY = _cameraTransform.position.y * _parallaxFactorY;

            transform.position = new Vector3(_startPosX + moveX, _startPosY + moveY, transform.position.z);

            // Infinite horizontal leapfrog
            if (_infiniteLoopX && _spriteWidth > 0f)
            {
                if (distFromStart > _startPosX + _spriteWidth)
                {
                    _startPosX += _spriteWidth;
                }
                else if (distFromStart < _startPosX - _spriteWidth)
                {
                    _startPosX -= _spriteWidth;
                }
            }
        }
    }

    /// <summary>
    /// Follows parent parallax layer at a fixed offset.
    /// </summary>
    public class ParallaxChild : MonoBehaviour
    {
        private ParallaxLayer _parentLayer;
        private float _offsetX;

        public void Init(ParallaxLayer parentLayer, float offsetX)
        {
            _parentLayer = parentLayer;
            _offsetX = offsetX;
        }

        private void LateUpdate()
        {
            if (_parentLayer != null)
            {
                transform.position = _parentLayer.transform.position + new Vector3(_offsetX, 0f, 0f);
            }
        }
    }
}
