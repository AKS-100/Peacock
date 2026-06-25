using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Peacock.Core
{
    /// <summary>
    /// Generic GameObject object pool. Prevents runtime Instantiate/Destroy calls in hot paths
    /// (projectiles, VFX, hit sparks, coin shades, etc.).
    ///
    /// Usage:
    ///   Attach to a manager GameObject. Assign prefab in Inspector.
    ///   var obj = pool.Get(position, rotation);
    ///   pool.Return(obj); // call instead of Destroy
    /// </summary>
    public class ObjectPool : MonoBehaviour
    {
        [Header("Pool Configuration")]
        [SerializeField] private GameObject _prefab;
        [SerializeField] private int _initialSize = 10;
        [SerializeField] private bool _autoExpand = true;
        [SerializeField] private int _maxSize = 50;

        private readonly Queue<GameObject> _pool = new Queue<GameObject>();
        private Transform _poolContainer;
        private int _totalCreated;

        private void Awake()
        {
            _poolContainer = new GameObject($"[Pool] {_prefab.name}").transform;
            _poolContainer.SetParent(transform);
            PreWarm(_initialSize);
        }

        private void PreWarm(int count)
        {
            for (int i = 0; i < count; i++)
                CreateAndEnqueue();
        }

        private void CreateAndEnqueue()
        {
            var obj = Instantiate(_prefab, _poolContainer);
            obj.SetActive(false);
            _pool.Enqueue(obj);
            _totalCreated++;
        }

        /// <summary>Get a pooled object, positioned and activated.</summary>
        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            if (_pool.Count == 0)
            {
                if (_autoExpand && _totalCreated < _maxSize)
                {
                    CreateAndEnqueue();
                }
                else
                {
                    Debug.LogWarning($"[ObjectPool] Pool '{_prefab.name}' exhausted. Consider increasing max size.");
                    return null;
                }
            }

            var obj = _pool.Dequeue();
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.transform.SetParent(null);
            obj.SetActive(true);
            return obj;
        }

        /// <summary>Return a pooled object. Call instead of Destroy().</summary>
        public void Return(GameObject obj)
        {
            obj.SetActive(false);
            obj.transform.SetParent(_poolContainer);
            _pool.Enqueue(obj);
        }

        /// <summary>Return after a delay (for VFX that need time to finish).</summary>
        public void ReturnDelayed(GameObject obj, float delay)
        {
            StartCoroutine(ReturnAfterDelay(obj, delay));
        }

        private IEnumerator ReturnAfterDelay(GameObject obj, float delay)
        {
            yield return new WaitForSeconds(delay);
            Return(obj);
        }
    }
}
