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
        const string InkDir = Dir + "/Ink";
        const string PsdPath = "Assets/_Portfolio/Art/UI/UI_Workshop.psd";
        static readonly string[] InkNames =
        {
            "Art_Project_Stroke", "Art_ChatBaker_Stroke", "Art_KaasJourney_Stroke", "Art_Maskadu_Stroke", "Art_ShellBound_Stroke",
            "Art_WhereIsMyMind_Stroke", "Icon_About_Normal", "Icon_Career_Normal", "Icon_Contact_Normal", "Icon_Games_Normal",
            "Icon_Projects_Normal", "Icon_About_Active", "Icon_Career_Active", "Icon_Contact_Active", "Icon_Games_Active",
            "Icon_Projects_Active", "Btn_Prev_Normal", "Btn_Prev_Hover", "Btn_Next_Normal", "Btn_Next_Hover",
            "Player_Play_Normal", "Player_Play_Hover",
        };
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
                ["BG_Paper"] = Panel(1024, skin.paper, skin.paperEdge, 0.07f, 1),
                ["BG_Card"] = Panel(512, skin.card, skin.paperEdge, 0.07f, 2),
                ["Art_Area"] = Panel(128, new Color32(0x09, 0x05, 0x03, 255), new Color32(0x09, 0x05, 0x03, 255), 0.05f, 3),
                ["Underline_Stroke"] = FadingLine(512, 4, Brass),
                ["Stamp_Normal"] = BlackButton(256, 96, skin.paper, skin.paperEdge, 0),
                ["Stamp_Inked"] = BlackButton(256, 96, skin.paper, skin.paperEdge, 3),
                ["Ticket_Play_Normal"] = Pill(128, 48, skin.paper, skin.paperEdge, 1.2f),
                ["Ticket_Play_Pressed"] = Pill(128, 48, skin.paper, Yellow, 2.5f),
                ["Btn_Close_Normal"] = CloseX(64, Cream),
                ["Btn_Close_Hover"] = CloseX(64, Yellow),
                ["Ticket_Shadow"] = SoftShadow(128),
                ["Logo_Stroke"] = Clear(4),
                ["Signature_Stroke"] = Clear(4),   // the hand-drawn signature is gone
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
                imp.spritePixelsPerUnit = 200;   // the paper PSD sprites were 200 px per unit; same scale keeps every layout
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

            var inkSprites = new List<Sprite>();
            if (Directory.Exists(InkDir))
                foreach (var file in Directory.GetFiles(InkDir, "*.png"))
                {
                    var ip = file.Replace('\\', '/');
                    var ii = (TextureImporter)AssetImporter.GetAtPath(ip);
                    if (ii) { ii.textureType = TextureImporterType.Sprite; ii.spriteImportMode = SpriteImportMode.Single; ii.spritePixelsPerUnit = 200; ii.alphaIsTransparency = true; ii.mipmapEnabled = false; ii.textureCompression = TextureImporterCompression.Uncompressed; ii.SaveAndReimport(); }
                    var sp = AssetDatabase.LoadAssetAtPath<Sprite>(ip);
                    if (sp) inkSprites.Add(sp);
                }
            var inkNames = new HashSet<string>(inkSprites.Select(x => x.name));
            var kept = skin.sprites.Where(s => s && !made.ContainsKey(s.name) && s.name != UISkin.LogoSprite && !inkNames.Contains(s.name)).ToList();
            kept.AddRange(inkSprites);
            if (logo) kept.Add(logo);
            kept.AddRange(sprites);
            skin.SetSprites(kept);
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();

            var missing = UISkin.RequiredSprites.Where(n => !skin.Get(n)).ToList();
            foreach (var n in missing) Debug.LogWarning("[Portfolio] Restyle skin: missing sprite " + n);
            Debug.Log($"[Portfolio] Restyle skin: {UISkin.RequiredSprites.Length - missing.Count}/{UISkin.RequiredSprites.Length} sprites");
        }

        /// <summary>
        /// Makes cream/yellow copies of the sprites the paper skin drew in dark ink and orange (ticket pictograms, nav icons,
        /// viewer buttons) into Art/UI/Restyle/Ink, then rebuilds the skin so it uses them. Reads the PSD sprites through a
        /// render texture, so it needs a graphics device: run it WITHOUT -nographics. Safe to run again.
        /// </summary>
        [MenuItem("Portfolio/UI/Build Restyle Ink Sprites (needs GPU)")]
        public static void BuildInkSprites()
        {
            Directory.CreateDirectory(InkDir);
            // The originals come straight from the PSD (the skin may already point at recolored copies).
            var psd = AssetDatabase.LoadAllAssetsAtPath(PsdPath).OfType<Sprite>().GroupBy(x => x.name).ToDictionary(g => g.Key, g => g.First());
            foreach (var name in InkNames)
            {
                if (!psd.TryGetValue(name, out var s)) { Debug.LogWarning("[Portfolio] Ink sprite not in the PSD: " + name); continue; }
                var path = $"{InkDir}/{name}.png";
                var r = s.rect; var rt = RenderTexture.GetTemporary(s.texture.width, s.texture.height, 0);
                Graphics.Blit(s.texture, rt);
                var prev = RenderTexture.active; RenderTexture.active = rt;
                var tex = new Texture2D((int)r.width, (int)r.height, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(r.x, r.y, r.width, r.height), 0, 0);
                RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
                var px = tex.GetPixels();
                for (int i = 0; i < px.Length; i++)
                {
                    var p = px[i]; if (p.a <= 0f) continue;
                    Color.RGBToHSV(p, out var h, out var sat, out var v);
                    if (h > 0.02f && h < 0.11f && sat > 0.45f && v > 0.45f) { var y = Color.HSVToRGB(0.131f, Mathf.Min(1f, sat * 0.85f), Mathf.Min(1f, v * 1.02f)); px[i] = new Color(y.r, y.g, y.b, p.a); }
                    else if (v < 0.4f) px[i] = new Color(Cream.r, Cream.g, Cream.b, p.a);
                }
                tex.SetPixels(px); tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
            }
            AssetDatabase.Refresh();
            Build();
        }

        /// <summary>
        /// Debug helper: writes every sprite of the skin (and the slot art) to a folder as PNG, with the share of orange pixels in
        /// the name, so baked-in orange icons can be found. Needs a graphics device (run without -nographics).
        /// Usage: ... -executeMethod Portfolio.EditorTools.RestyleSkinBuilder.ExportSkinSprites -outDir &lt;folder&gt;
        /// </summary>
        public static void ExportSkinSprites()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-outDir");
            var outDir = i >= 0 && i + 1 < args.Length ? args[i + 1] : "Temp/SkinSprites";
            Directory.CreateDirectory(outDir);
            var skin = AssetDatabase.LoadAssetAtPath<UISkin>(SkinPath);
            var all = skin.sprites.Where(s => s).ToList();
            foreach (var guid in AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/_Portfolio/Art/UI/Slot" }))
                all.Add(AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guid)));
            foreach (var s in all.Where(s => s))
            {
                var r = s.rect; var rt = RenderTexture.GetTemporary(s.texture.width, s.texture.height, 0);
                Graphics.Blit(s.texture, rt);
                var prev = RenderTexture.active; RenderTexture.active = rt;
                var tex = new Texture2D((int)r.width, (int)r.height, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(r.x, r.y, r.width, r.height), 0, 0); tex.Apply();
                RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
                int orange = 0, solid = 0;
                foreach (var p in tex.GetPixels())
                {
                    if (p.a < 0.5f) continue; solid++;
                    Color.RGBToHSV(p, out var h, out var sat, out var v);
                    if (h > 0.02f && h < 0.11f && sat > 0.55f && v > 0.5f) orange++;
                }
                var pct = solid > 0 ? 100 * orange / solid : 0;
                File.WriteAllBytes(Path.Combine(outDir, $"{s.name}__orange{pct}.png"), tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
            }
            Debug.Log($"[Portfolio] Exported {all.Count} sprites to {outDir}");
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

        /// <summary>
        /// A button is a black grainy body with text on it. Hover/press (<paramref name="yellowLine"/> px) adds a yellow line
        /// along the bottom edge; the normal button has none.
        /// </summary>
        static Texture2D BlackButton(int w, int h, Color body, Color edge, int yellowLine)
        {
            // Wide on purpose: the 9-slice centre is stretched, and a narrow sprite would smear its grain into streaks.
            var t = New(w, h); var px = new Color[w * h]; var rng = new System.Random(77);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float n = ((float)rng.NextDouble() - 0.5f) * 0.07f;
                    bool onEdge = x == 0 || y == 0 || x == w - 1 || y == h - 1;
                    var c = y < yellowLine ? Yellow : onEdge ? edge : body;
                    px[y * w + x] = y < yellowLine ? c : new Color(Mathf.Clamp01(c.r + n), Mathf.Clamp01(c.g + n), Mathf.Clamp01(c.b + n), 1f);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        /// <summary>A black grainy pill with a thin ring (the ticket's PLAY button; its word is live text).</summary>
        static Texture2D Pill(int w, int h, Color body, Color ring, float ringWidth)
        {
            var t = New(w, h); var px = new Color[w * h]; float r = h / 2f; var rng = new System.Random(88);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, r, w - r), cy = h / 2f;
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    float inside = Mathf.Clamp01(r - d);                       // soft 1 px outer edge
                    float onRing = Mathf.Clamp01(d - (r - ringWidth) + 0.5f);  // 0 in the body, 1 on the ring
                    float n = ((float)rng.NextDouble() - 0.5f) * 0.07f;
                    var bodyN = new Color(Mathf.Clamp01(body.r + n), Mathf.Clamp01(body.g + n), Mathf.Clamp01(body.b + n), 1f);
                    var c = Color.Lerp(bodyN, ring, onRing);
                    px[y * w + x] = new Color(c.r, c.g, c.b, inside);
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
