using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Portfolio.EditorTools.Tests
{
    /// <summary>The generated skin: every name the scripts ask for exists, and the key sprites look like the spec.</summary>
    public class RestyleSkinBuilderTests
    {
        const string SkinPath = "Assets/_Portfolio/Resources/UISkin.asset";
        const string Dir = "Assets/_Portfolio/Art/UI/Restyle/";

        static Texture2D Load(string name)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            Assert.IsTrue(t.LoadImage(File.ReadAllBytes(Dir + name + ".png")), name + ".png should load");
            return t;
        }

        [Test]
        public void Skin_HasEverySpriteTheScriptsAskFor()
        {
            var skin = AssetDatabase.LoadAssetAtPath<UISkin>(SkinPath);
            foreach (var name in UISkin.RequiredSprites)
                Assert.IsNotNull(skin.Get(name), "missing sprite: " + name);
        }

        [Test]
        public void Underline_IsBrassAndFadesToNothingAtBothEnds()
        {
            var t = Load("Underline_Stroke");
            int mid = t.height / 2;
            Assert.AreEqual(0f, t.GetPixel(0, mid).a, 0.02f, "left end");
            Assert.AreEqual(0f, t.GetPixel(t.width - 1, mid).a, 0.02f, "right end");
            var center = t.GetPixel((int)(t.width * 0.4f), mid);
            Assert.AreEqual(1f, center.a, 0.02f);
            Assert.AreEqual(0xC4 / 255f, center.r, 0.02f); // brass #C4A165
            Assert.AreEqual(0xA1 / 255f, center.g, 0.02f);
        }

        [Test]
        public void Stamp_IsAYellowOutlinedGhost_AndInkedAddsAYellowFill()
        {
            // Labels on stamps are cream, so the stamp body must stay dark; the yellow is the outline.
            var nt = Load("Stamp_Normal"); var it = Load("Stamp_Inked");
            var edge = nt.GetPixel(0, 32);
            Assert.AreEqual(0xF8 / 255f, edge.r, 0.02f);
            Assert.AreEqual(0xD2 / 255f, edge.g, 0.02f);
            Assert.AreEqual(1f, edge.a, 0.02f);
            var n = nt.GetPixel(32, 32); var i = it.GetPixel(32, 32);
            Assert.Less(n.grayscale, 0.15f, "normal body is dark");
            Assert.Less(i.grayscale, 0.45f, "inked body stays dark enough for cream text");
            Assert.Greater(i.r - n.r, 0.05f, "inked adds a yellow fill");
        }

        [Test]
        public void SquiggleAndPerforation_AreFullyTransparent()
        {
            foreach (var name in new[] { "Logo_Stroke", "Perforation" })
            {
                var px = Load(name).GetPixels();
                foreach (var p in px) Assert.AreEqual(0f, p.a, 0.001f, name);
            }
        }

        [Test]
        public void Panel_IsDarkWalnutWithQuietGrain()
        {
            var t = Load("BG_Paper");
            float min = 1, max = 0;
            // The 1 px edge line is meant to be a little lighter; judge the body of the panel.
            for (int y = 1; y < t.height - 1; y++)
                for (int x = 1; x < t.width - 1; x++)
                {
                    float g = t.GetPixel(x, y).grayscale;
                    min = Mathf.Min(min, g); max = Mathf.Max(max, g);
                }
            Assert.Less(max, 0.12f, "panel must stay near black");
            Assert.Greater(max - min, 0.004f, "panel must carry some grain");
            Assert.GreaterOrEqual(t.width, 128, "needs room for the 48 px 9-slice border");
        }
    }
}
