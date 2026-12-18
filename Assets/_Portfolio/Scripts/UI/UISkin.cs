using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Portfolio
{
    /// <summary>
    /// The "Workshop Letters" look: every sprite from UI_Workshop.psd (by layer name) plus the color tokens.
    /// Filled by Portfolio → UI → Import Workshop PSD. Lives in Resources so the panels pick it up without scene edits;
    /// with no skin asset the UI keeps its old flat look.
    /// </summary>
    [CreateAssetMenu(menuName = "Portfolio/UI Skin", fileName = "UISkin")]
    public class UISkin : ScriptableObject
    {
        public List<Sprite> sprites = new();

        /// <summary>The intro-screen logo (cream ink, yellow drop). Not in RequiredSprites: only VisitorSelect uses it.</summary>
        public const string LogoSprite = "Babilanur_Logo";

        /// <summary>The sprite names the scripts ask for by layer name. The restyle builder must supply every one.</summary>
        public static readonly string[] RequiredSprites =
        {
            "BG_Paper", "BG_Card", "Btn_Close_Normal", "Btn_Close_Hover", "Logo_Stroke", "Underline_Stroke", "Stamp_Normal",
            "Stamp_Inked", "Ticket_Shadow", "Ticket_Play_Normal", "Ticket_Play_Pressed", "Perforation", "Art_Area",
        };

        // The restyle: the field names are the old ones, the meaning is new. paper/card are the dark surfaces,
        // ink is the light (cream) text color, accent is the yellow from the Babilanur logo, brass the thin lines.
        [Header("Tokens (Docs/superpowers/specs/2026-12-17-portfolio-restyle-design.md)")]
        public Color paper = new Color32(0x0D, 0x08, 0x05, 255);
        public Color paperEdge = new Color32(0x24, 0x18, 0x12, 255);
        public Color card = new Color32(0x17, 0x10, 0x0B, 255);
        public Color ink = new Color32(0xEF, 0xE9, 0xDC, 255);
        public Color inkSoft = new Color32(0xB9, 0xAD, 0x98, 255);
        public Color accent = new Color32(0xF8, 0xD2, 0x3B, 255);
        public Color brass = new Color32(0xC4, 0xA1, 0x65, 255);

        [Header("Buttons")]
        [Range(0f, 1f), Tooltip("Opacity of every button's black background (main buttons, project and game cards, PLAY pills). 1 = solid black, 0.6 is the current look.")]
        public float buttonOpacity = 0.6f; // 0.6 is the value Zion chose by hand

        /// <summary>White with the button opacity as alpha: the tint every button background image gets.</summary>
        public Color ButtonTint => new Color(1f, 1f, 1f, Mathf.Clamp01(buttonOpacity));

        [Header("Type (filled by Portfolio → UI → Set Up Restyle Fonts)")]
        [Tooltip("Amatic SC: station titles, sub headlines, ticket titles, chips.")]
        public TMP_FontAsset title;
        [Tooltip("Work Sans: body text and small labels, buttons, menus.")]
        public TMP_FontAsset body;
        [Tooltip("Old fonts, no longer used by the restyle.")]
        public TMP_FontAsset typewriter;
        public TMP_FontAsset label;

        static UISkin cached;
        Dictionary<string, Sprite> byName;
        readonly Dictionary<string, Sprite> slicedCache = new();

        /// <summary>The skin in Resources/UISkin, or null if it hasn't been built yet.</summary>
        public static UISkin Default
        {
            get
            {
                if (!cached) cached = Resources.Load<UISkin>("UISkin");
                return cached;
            }
        }

        public bool IsReady => sprites.Count > 0;

        /// <summary>
        /// The sub headline look: the accent yellow at the top fading to a deeper yellow at the bottom (never transparent,
        /// so it can't be mistaken for a control). Uses <paramref name="skin"/>, or the Resources skin when null.
        /// </summary>
        public static void ApplySubheadGradient(TMP_Text t, UISkin skin = null)
        {
            skin = skin ? skin : Default;
            Color top = skin ? skin.accent : (Color)new Color32(0xF8, 0xD2, 0x3B, 255);
            var bottom = new Color(top.r * 0.55f, top.g * 0.55f, top.b * 0.55f, 1f);
            t.enableVertexGradient = true;
            t.colorGradient = new VertexGradient(top, top, bottom, bottom);
        }

        public void SetSprites(List<Sprite> list)
        {
            sprites = list;
            byName = null;
            slicedCache.Clear();
        }

        public Sprite Get(string layerName)
        {
            if (byName == null)
            {
                byName = new Dictionary<string, Sprite>();
                foreach (var s in sprites)
                    if (s) byName[s.name] = s;
            }
            byName.TryGetValue(layerName, out var sprite);
            return sprite;
        }

        /// <summary>
        /// The layer's sprite with a 9-slice border (in PSD pixels, left/bottom/right/top), made at runtime so the PSD
        /// import needs no Sprite Editor work.
        /// </summary>
        public Sprite Sliced(string layerName, Vector4 border)
        {
            var key = layerName + border;
            if (slicedCache.TryGetValue(key, out var s) && s) return s;
            var src = Get(layerName);
            if (!src) return null;
            s = Sprite.Create(src.texture, src.rect, new Vector2(0.5f, 0.5f), src.pixelsPerUnit, 0, SpriteMeshType.FullRect, border);
            s.name = layerName + "_Sliced";
            slicedCache[key] = s;
            return s;
        }

        public Sprite Sliced(string layerName, float border) => Sliced(layerName, Vector4.one * border);

        /// <summary>Sets <paramref name="t"/> to the body face (Work Sans). The restyle has no italics: that style flag is dropped.</summary>
        public void Type(TMP_Text t, FontStyles style = FontStyles.Normal)
        {
            if (!t) return;
            if (body) t.font = body;
            t.fontStyle = style & ~FontStyles.Italic;
        }

        /// <summary>Sets <paramref name="t"/> to the title face (Amatic SC): station titles, sub headlines, ticket titles.</summary>
        public void Title(TMP_Text t)
        {
            if (!t) return;
            if (title) t.font = title;
            t.fontStyle = FontStyles.Normal; // Amatic SC Bold is already the weight we want
        }

        /// <summary>Sets <paramref name="t"/> to the small-label face (Work Sans) with letter spacing.</summary>
        public void Label(TMP_Text t, float spacing = 0f)
        {
            if (!t) return;
            if (body) t.font = body;
            t.characterSpacing = spacing;
        }

        /// <summary>Drop shadows under panels are black; the ink token is now the light text color.</summary>
        public Color ShadowColor(float alpha) => new Color(0f, 0f, 0f, alpha);

        /// <summary>A drop shadow that fades with the buttons: a see-through button must not show a blurry shadow behind it.</summary>
        public Color ButtonShadow(float alpha) => ShadowColor(alpha * Mathf.Clamp01(buttonOpacity));

        void OnValidate() => byName = null;
    }
}
