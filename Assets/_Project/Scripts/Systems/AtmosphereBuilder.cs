using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Peacock.Systems
{
    /// <summary>
    /// Automatically constructs a Hollow Knight styled multi-layered atmospheric background
    /// with rich dusk gradient tints, floating clouds, and parallax depth.
    /// Runs automatically in Editor to build the scene hierarchy if not present.
    /// </summary>
    [ExecuteAlways]
    public class AtmosphereBuilder : MonoBehaviour
    {
        private void Start()
        {
            BuildAtmosphere();
        }

        [ContextMenu("Rebuild Atmosphere")]
        public void BuildAtmosphere()
        {
#if UNITY_EDITOR
            // Check if atmosphere already exists
            GameObject existingRoot = GameObject.Find("HollowAtmosphere_Root");
            if (existingRoot != null) return;

            Debug.Log("[AtmosphereBuilder] Building Hollow Knight atmospheric background...");

            GameObject root = new GameObject("HollowAtmosphere_Root");
            root.transform.position = Vector3.zero;

            // Set camera background color to warm dusk twilight
            if (Camera.main != null)
            {
                Camera.main.backgroundColor = new Color(0.18f, 0.10f, 0.15f);
            }

            // 1. Sky Layer (Deep Warm Dusk Golden Glow)
            CreateAtmosphereLayer(root, "1_Sky", 
                "Assets/2D Adventure Background Pack/Backgrounds/Desert/sky.png", 
                new Vector3(0f, 3f, 25f), new Vector3(3.5f, 3.5f, 1f), 
                new Color(1.0f, 0.90f, 0.76f, 1f), -20, 0.02f, 0.01f, 0f);

            // 2. Distant Mountains (Warm Twilight Mauve / Violet Haze)
            CreateAtmosphereLayer(root, "2_Mountains", 
                "Assets/2D Adventure Background Pack/Backgrounds/Desert/mountains.png", 
                new Vector3(0f, 1.5f, 20f), new Vector3(3f, 3f, 1f), 
                new Color(0.88f, 0.68f, 0.74f, 1f), -15, 0.15f, 0.03f, 0f);

            // 3. Floating Sunlit Clouds (Continuous Atmospheric Drift)
            CreateAtmosphereLayer(root, "3_Clouds", 
                "Assets/2D Adventure Background Pack/Backgrounds/Desert/clouds.png", 
                new Vector3(0f, 3.5f, 15f), new Vector3(2.5f, 2.5f, 1f), 
                new Color(1.0f, 0.88f, 0.68f, 0.85f), -12, 0.35f, 0.05f, -0.4f);

            // 4. Middle Ground Pillars / Dunes (Rich Warm Terracotta Silhouette)
            CreateAtmosphereLayer(root, "4_MiddleGround", 
                "Assets/2D Adventure Background Pack/Backgrounds/Desert/middle_ground.png", 
                new Vector3(0f, -0.5f, 12f), new Vector3(2.2f, 2.2f, 1f), 
                new Color(1.0f, 0.82f, 0.66f, 1f), -10, 0.60f, 0.08f, 0f);

            // Mark scene as modified
            if (!Application.isPlaying)
            {
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                    UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
            }
#endif
        }

#if UNITY_EDITOR
        private void CreateAtmosphereLayer(GameObject parent, string layerName, string assetPath, 
            Vector3 localPos, Vector3 scale, Color tint, int sortingOrder, float parallaxX, float parallaxY, float autoScrollX)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sprite == null)
            {
                Debug.LogWarning($"[AtmosphereBuilder] Could not find sprite at {assetPath}");
                return;
            }

            GameObject layerObj = new GameObject(layerName);
            layerObj.transform.SetParent(parent.transform);
            layerObj.transform.position = localPos;
            layerObj.transform.localScale = scale;

            SpriteRenderer sr = layerObj.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = tint;
            sr.sortingOrder = sortingOrder;

            ParallaxLayer parallax = layerObj.AddComponent<ParallaxLayer>();
            // Use serialized fields setup via reflection or SerializedObject if needed, or set fields
            SerializedObject so = new SerializedObject(parallax);
            so.FindProperty("_parallaxFactorX").floatValue = parallaxX;
            so.FindProperty("_parallaxFactorY").floatValue = parallaxY;
            so.FindProperty("_autoScrollSpeedX").floatValue = autoScrollX;
            so.FindProperty("_infiniteLoopX").boolValue = true;
            so.ApplyModifiedProperties();
        }
#endif
    }
}
