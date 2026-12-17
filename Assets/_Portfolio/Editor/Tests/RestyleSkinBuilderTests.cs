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
        public void Stamp_IsABlackButton_AndInkedAddsAYellowLine()
        {
            // Buttons are a black body with text on it. Hover/press shows a yellow line along the bottom.
            var nt = Load("Stamp_Normal"); var it = Load("Stamp_Inked");
            int cx = nt.width / 2, cy = nt.height / 2;
            Assert.Less(nt.GetPixel(cx, cy).grayscale, 0.15f, "normal body is black");
            Assert.Less(nt.GetPixel(0, cy).r, 0.3f, "no yellow outline on the normal button");
            Assert.Less(nt.GetPixel(cx, 1).r, 0.3f, "no yellow line on the normal button");
            Assert.Less(it.GetPixel(cx, cy).grayscale, 0.15f, "inked body stays black");
            var line = it.GetPixel(cx, 1);
            Assert.AreEqual(0xF8 / 255f, line.r, 0.03f);
            Assert.AreEqual(0xD2 / 255f, line.g, 0.03f);
        }

        [Test]
        public void PlayPill_IsBlack_AndPressedGetsAYellowRing()
        {
            var n = Load("Ticket_Play_Normal"); var p = Load("Ticket_Play_Pressed");
            Assert.AreEqual(1f, n.GetPixel(n.width / 2, n.height / 2).a, 0.02f);
            Assert.Less(n.GetPixel(n.width / 2, n.height / 2).grayscale, 0.15f);
            Assert.Less(n.GetPixel(n.width / 2, n.height - 2).r, 0.3f, "no yellow ring when idle");
            Assert.Greater(p.GetPixel(p.width / 2, p.height - 2).r, 0.8f, "yellow ring when pressed");
            Assert.Less(p.GetPixel(p.width / 2, p.height / 2).grayscale, 0.15f);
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
        public void Panel_IsBlackWithVisibleFilmGrain()
        {
            // The grain lives in the black surfaces themselves (not in a layer over the screen).
            foreach (var name in new[] { "BG_Paper", "BG_Card" })
            {
                var t = Load(name);
                float min = 1, max = 0;
                // The 1 px edge line is meant to be a little lighter; judge the body of the panel.
                for (int y = 1; y < t.height - 1; y++)
                    for (int x = 1; x < t.width - 1; x++)
                    {
                        float g = t.GetPixel(x, y).grayscale;
                        min = Mathf.Min(min, g); max = Mathf.Max(max, g);
                    }
                Assert.Less(max, 0.2f, name + " must stay near black");
                Assert.Greater(max - min, 0.03f, name + " must carry visible grain");
                Assert.GreaterOrEqual(t.width, 512, name + ": big enough that stretching does not blur the grain");
            }
            Assert.GreaterOrEqual(Load("BG_Paper").width, 1024);
        }
    }
}
