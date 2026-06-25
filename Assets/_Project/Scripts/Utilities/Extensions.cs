using UnityEngine;

namespace Peacock.Utilities
{
    /// <summary>
    /// Quality-of-life extension methods used throughout the project.
    /// </summary>
    public static class Extensions
    {
        // ── Vector2 ────────────────────────────────────────────────────────────
        public static Vector2 WithX(this Vector2 v, float x) => new Vector2(x, v.y);
        public static Vector2 WithY(this Vector2 v, float y) => new Vector2(v.x, y);

        // ── Vector3 ────────────────────────────────────────────────────────────
        public static Vector3 WithX(this Vector3 v, float x) => new Vector3(x, v.y, v.z);
        public static Vector3 WithY(this Vector3 v, float y) => new Vector3(v.x, y, v.z);
        public static Vector3 WithZ(this Vector3 v, float z) => new Vector3(v.x, v.y, z);

        // ── Float ──────────────────────────────────────────────────────────────
        /// <summary>Remaps a value from one range to another.</summary>
        public static float Remap(this float value, float from1, float to1, float from2, float to2)
            => (value - from1) / (to1 - from1) * (to2 - from2) + from2;

        public static float Clamp01(this float value) => Mathf.Clamp01(value);

        // ── Bool ───────────────────────────────────────────────────────────────
        public static int ToInt(this bool b) => b ? 1 : 0;

        // ── LayerMask ──────────────────────────────────────────────────────────
        /// <summary>Returns true if the given layer is included in this mask.</summary>
        public static bool Contains(this LayerMask mask, int layer)
            => (mask.value & (1 << layer)) != 0;

        // ── GameObject ────────────────────────────────────────────────────────
        /// <summary>Gets or adds a component — never null.</summary>
        public static T GetOrAdd<T>(this GameObject go) where T : Component
            => go.TryGetComponent(out T t) ? t : go.AddComponent<T>();
    }
}
