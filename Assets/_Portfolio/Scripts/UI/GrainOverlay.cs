using UnityEngine;
using UnityEngine.UI;

namespace Portfolio
{
    /// <summary>
    /// A fine film grain over everything (the 3D room and all UI): one full-screen overlay canvas on top, a tiled noise
    /// texture that jumps to a new offset twelve times a second. It never takes clicks and is created once at start-up,
    /// so no scene needs changing.
    /// </summary>
    public class GrainOverlay : MonoBehaviour
    {
        const int TileSize = 256;
        const float MaxAlpha = 0.14f;   // mean grain strength ends up around 0.07
        const float Step = 1f / 12f;

        RawImage image;
        float clock;
        int tick;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create() => GetOrCreate();

        public static GrainOverlay GetOrCreate()
        {
            var existing = FindFirstObjectByType<GrainOverlay>(FindObjectsInactive.Include);
            if (existing) return existing;

            var go = new GameObject("Film Grain", typeof(RectTransform), typeof(Canvas));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;               // no GraphicRaycaster: nothing can hit it
            var overlay = go.AddComponent<GrainOverlay>();

            var child = new GameObject("Grain", typeof(RectTransform), typeof(RawImage));
            child.transform.SetParent(go.transform, false);
            var rt = (RectTransform)child.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            overlay.image = child.GetComponent<RawImage>();
            overlay.image.raycastTarget = false;
            overlay.image.texture = MakeGrainTexture(TileSize, 12345);
            overlay.image.color = Color.white;
            overlay.ApplyUv(0f, 0f);
            if (Application.isPlaying) DontDestroyOnLoad(go);
            return overlay;
        }

        /// <summary>
        /// Balanced grain: each pixel is white or black with a random alpha, so the overlay lightens and darkens equally
        /// and does not turn the picture gray.
        /// </summary>
        public static Texture2D MakeGrainTexture(int size, int seed)
        {
            var rng = new System.Random(seed);
            var px = new Color[size * size];
            for (int i = 0; i < px.Length; i++)
            {
                float v = (float)rng.NextDouble();
                px[i] = v >= 0.5f ? new Color(1, 1, 1, (v - 0.5f) * 2f * MaxAlpha) : new Color(0, 0, 0, (0.5f - v) * 2f * MaxAlpha);
            }
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point, hideFlags = HideFlags.DontSave };
            t.SetPixels(px); t.Apply();
            return t;
        }

        void Update() => Tick(Time.unscaledDeltaTime);

        /// <summary>Advances the grain clock; every 1/12 s the texture jumps to a new random offset.</summary>
        public void Tick(float dt)
        {
            clock += dt;
            if (clock < Step) return;
            clock -= Step;
            tick++;
            // A cheap, deterministic scatter (golden-ratio steps) instead of per-frame Random.
            ApplyUv(Frac(tick * 0.61803f), Frac(tick * 0.38197f + 0.3f));
        }

        void ApplyUv(float ox, float oy)
        {
            if (!image) return;
            float w = Mathf.Max(1, Screen.width) / (float)TileSize, h = Mathf.Max(1, Screen.height) / (float)TileSize;
            image.uvRect = new Rect(ox, oy, w, h);
        }

        static float Frac(float v) => v - Mathf.Floor(v);
    }
}
