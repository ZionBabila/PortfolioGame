using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Portfolio.EditorTools
{
    /// <summary>
    /// Generates the restyle sprites (dark grain panels, the brass fading line, yellow buttons, a straight close X) as PNGs in
    /// Art/UI/Restyle and puts them in the UISkin asset by layer name. Sprites the restyle doesn't generate (pictograms, nav
    /// icons) stay as they were. Safe to run again.
    /// </summary>
    public static class RestyleSkinBuilder
    {
        const string Dir = "Assets/_Portfolio/Art/UI/Restyle";
        const string SkinPath = "Assets/_Portfolio/Resources/UISkin.asset";
        static readonly Color Yellow = new Color32(0xF8, 0xD2, 0x3B, 255);
        static readonly Color Brass = new Color32(0xC4, 0xA1, 0x65, 255);
        static readonly Color Cream = new Color32(0xEF, 0xE9, 0xDC, 255);

        [MenuItem("Portfolio/UI/Build Restyle Skin")]
        public static void Build()
        {
            Directory.CreateDirectory(Dir);
            var skin = AssetDatabase.LoadAssetAtPath<UISkin>(SkinPath);
            if (!skin) { Debug.LogError("[Portfolio] Restyle skin: " + SkinPath + " is missing."); return; }

            var made = new Dictionary<string, Texture2D>
            {
                ["BG_Paper"] = Panel(256, skin.paper, skin.paperEdge, 0.03f, 1),
                ["BG_Card"] = Panel(256, skin.card, skin.paperEdge, 0.03f, 2),
                ["Art_Area"] = Panel(128, new Color32(0x09, 0x05, 0x03, 255), new Color32(0x09, 0x05, 0x03, 255), 0.02f, 3),
                ["Underline_Stroke"] = FadingLine(512, 4, Brass),
                ["Stamp_Normal"] = GhostStamp(64, new Color(0.05f, 0.03f, 0.02f, 0.92f)),
                ["Stamp_Inked"] = GhostStamp(64, Color.Lerp(new Color(0.05f, 0.03f, 0.02f, 1f), Yellow, 0.22f)),
                ["Ticket_Play_Normal"] = Pill(128, 48, Yellow, false),
                ["Ticket_Play_Pressed"] = Pill(128, 48, Yellow, true),
                ["Btn_Close_Normal"] = CloseX(64, Cream),
                ["Btn_Close_Hover"] = CloseX(64, Yellow),
                ["Ticket_Shadow"] = SoftShadow(128),
                ["Logo_Stroke"] = Clear(4),
                ["Perforation"] = Clear(4),
            };

            var sprites = new List<Sprite>();
            foreach (var kv in made)
            {
                var path = $"{Dir}/{kv.Key}.png";
                File.WriteAllBytes(path, kv.Value.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(kv.Value);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = 100;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.filterMode = FilterMode.Bilinear;
                imp.wrapMode = TextureWrapMode.Clamp;
                imp.SaveAndReimport();
                sprites.Add(AssetDatabase.LoadAssetAtPath<Sprite>(path));
            }

            // The logo is made by Tools/restyle/make_logo.py (it needs the brand folder), so it is only imported here.
            var logoPath = $"{Dir}/{UISkin.LogoSprite}.png";
            Sprite logo = null;
            if (File.Exists(logoPath))
            {
                AssetDatabase.ImportAsset(logoPath, ImportAssetOptions.ForceUpdate);
                var li = (TextureImporter)AssetImporter.GetAtPath(logoPath);
                li.textureType = TextureImporterType.Sprite; li.spriteImportMode = SpriteImportMode.Single;
                li.alphaIsTransparency = true; li.mipmapEnabled = false; li.textureCompression = TextureImporterCompression.Uncompressed;
                li.filterMode = FilterMode.Bilinear; li.maxTextureSize = 2048;
                li.SaveAndReimport();
                logo = AssetDatabase.LoadAssetAtPath<Sprite>(logoPath);
            }
            else Debug.LogWarning("[Portfolio] Restyle skin: " + logoPath + " is missing (run Tools/restyle/make_logo.py).");

            var kept = skin.sprites.Where(s => s && !made.ContainsKey(s.name) && s.name != UISkin.LogoSprite).ToList();
            if (logo) kept.Add(logo);
            kept.AddRange(sprites);
            skin.SetSprites(kept);
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();

            var missing = UISkin.RequiredSprites.Where(n => !skin.Get(n)).ToList();
            foreach (var n in missing) Debug.LogWarning("[Portfolio] Restyle skin: missing sprite " + n);
            Debug.Log($"[Portfolio] Restyle skin: {UISkin.RequiredSprites.Length - missing.Count}/{UISkin.RequiredSprites.Length} sprites");
        }

        static Texture2D New(int w, int h) => new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };

        static Texture2D Panel(int size, Color body, Color edge, float grain, int seed)
        {
            var t = New(size, size); var rng = new System.Random(seed); var px = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    bool onEdge = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                    float n = ((float)rng.NextDouble() - 0.5f) * grain;
                    var c = onEdge ? edge : body;
                    px[y * size + x] = new Color(Mathf.Clamp01(c.r + n), Mathf.Clamp01(c.g + n), Mathf.Clamp01(c.b + n), 1f);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D FadingLine(int w, int h, Color c)
        {
            var t = New(w, h); var px = new Color[w * h];
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float a = u < 0.18f ? u / 0.18f : u < 0.55f ? 1f : Mathf.Clamp01((1f - u) / 0.45f);
                for (int y = 0; y < h; y++) px[y * w + x] = new Color(c.r, c.g, c.b, a);
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        /// <summary>A stamp is a yellow outline around a dark body, so the cream label on it always reads.</summary>
        static Texture2D GhostStamp(int size, Color body)
        {
            var t = New(size, size); var px = new Color[size * size]; const int line = 2;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    bool onLine = x < line || y < line || x >= size - line || y >= size - line;
                    px[y * size + x] = onLine ? Yellow : body;
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D Pill(int w, int h, Color c, bool filled)
        {
            var t = New(w, h); var px = new Color[w * h]; float r = h / 2f;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, r, w - r), cy = h / 2f;
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    float inside = Mathf.Clamp01(r - d);                  // 1 inside, soft 1 px edge
                    float ring = Mathf.Clamp01(r - d) * Mathf.Clamp01(d - (r - 2.5f) + 1f);
                    px[y * w + x] = new Color(c.r, c.g, c.b, filled ? inside : ring);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D CloseX(int size, Color c)
        {
            var t = New(size, size); var px = new Color[size * size]; float m = size * 0.28f, half = 1.6f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float px_ = x + 0.5f, py = y + 0.5f;
                    bool inBox = px_ > m && px_ < size - m && py > m && py < size - m;
                    float d1 = Mathf.Abs(px_ - py) / Mathf.Sqrt(2f), d2 = Mathf.Abs(px_ + py - size) / Mathf.Sqrt(2f);
                    float a = inBox ? Mathf.Clamp01(half + 0.5f - Mathf.Min(d1, d2)) : 0f;
                    px[y * size + x] = new Color(c.r, c.g, c.b, a);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D SoftShadow(int size)
        {
            var t = New(size, size); var px = new Color[size * size]; float r = size / 2f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) / r;
                    px[y * size + x] = new Color(0, 0, 0, 0.5f * Mathf.Pow(Mathf.Clamp01(1f - d), 2f));
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D Clear(int size)
        {
            var t = New(size, size); t.SetPixels(Enumerable.Repeat(new Color(0, 0, 0, 0), size * size).ToArray()); t.Apply(); return t;
        }
    }
}
