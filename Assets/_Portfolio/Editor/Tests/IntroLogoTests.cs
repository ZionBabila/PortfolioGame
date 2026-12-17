using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Portfolio.EditorTools.Tests
{
    /// <summary>The Babilanur logo: cream ink with the yellow drop, in the skin, shown only on the intro screen.</summary>
    public class IntroLogoTests
    {
        const string LogoPath = "Assets/_Portfolio/Art/UI/Restyle/Babilanur_Logo.png";

        [Test]
        public void LogoPng_IsCreamInkWithTheYellowDrop()
        {
            Assert.IsTrue(File.Exists(LogoPath), "logo png is missing");
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            Assert.IsTrue(t.LoadImage(File.ReadAllBytes(LogoPath)));
            var solid = t.GetPixels().Where(p => p.a > 0.95f).ToArray();
            Assert.Greater(solid.Length, 500);
            Assert.IsFalse(solid.Any(p => p.grayscale < 0.35f && p.r < 0.2f), "no black ink left");
            Assert.IsTrue(solid.Any(p => p.r > 0.9f && p.g > 0.78f && p.b < 0.35f), "the yellow drop is kept");
            Assert.IsTrue(solid.Any(p => Mathf.Abs(p.r - 0xEF / 255f) < 0.03f && Mathf.Abs(p.g - 0xE9 / 255f) < 0.03f), "cream ink");
            Assert.Greater(t.width, 600);
            Object.DestroyImmediate(t);
        }

        [Test]
        public void Skin_HasTheLogoSprite()
        {
            var skin = AssetDatabase.LoadAssetAtPath<UISkin>("Assets/_Portfolio/Resources/UISkin.asset");
            Assert.IsNotNull(skin.Get(UISkin.LogoSprite));
        }

        [Test]
        public void OnlyTheIntroScreenShowsTheLogo()
        {
            foreach (var p in Directory.GetFiles("Assets/_Portfolio/Scripts", "*.cs", SearchOption.AllDirectories))
            {
                var name = Path.GetFileName(p);
                if (name == "UISkin.cs" || name == "VisitorSelect.cs") continue;
                var s = File.ReadAllText(p);
                Assert.IsFalse(s.Contains("LogoSprite") || s.Contains("Babilanur_Logo"), name + " must not show the logo");
            }
            StringAssert.Contains("UISkin.LogoSprite", File.ReadAllText("Assets/_Portfolio/Scripts/Slot/VisitorSelect.cs"));
        }
    }
}
