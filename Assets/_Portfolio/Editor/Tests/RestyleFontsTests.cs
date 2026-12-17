using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Portfolio.EditorTools.Tests
{
    /// <summary>The saved UISkin asset after Portfolio → UI → Set Up Restyle Fonts has run.</summary>
    public class RestyleFontsTests
    {
        const string SkinPath = "Assets/_Portfolio/Resources/UISkin.asset";
        UISkin Skin => AssetDatabase.LoadAssetAtPath<UISkin>(SkinPath);

        [Test]
        public void Skin_TitleFontIsAmaticSC()
        {
            Assert.IsNotNull(Skin.title);
            StringAssert.StartsWith("AmaticSC", Skin.title.name);
        }

        [Test]
        public void Skin_BodyFontIsWorkSans()
        {
            Assert.IsNotNull(Skin.body);
            StringAssert.StartsWith("WorkSans", Skin.body.name);
        }

        [Test]
        public void Amatic_FallsBackToWorkSansBeforeAnythingElse()
        {
            // Amatic lacks arrows, middle dots and some punctuation; Work Sans must be tried first.
            Assert.IsNotNull(Skin.title);
            Assert.Greater(Skin.title.fallbackFontAssetTable.Count, 0);
            StringAssert.StartsWith("WorkSans", Skin.title.fallbackFontAssetTable[0].name);
        }

        [Test]
        public void SkinAsset_HasTheNewTokens()
        {
            Assert.AreEqual((Color)new Color32(0xEF, 0xE9, 0xDC, 255), Skin.ink);
            Assert.AreEqual((Color)new Color32(0xF8, 0xD2, 0x3B, 255), Skin.accent);
            Assert.AreEqual((Color)new Color32(0xC4, 0xA1, 0x65, 255), Skin.brass);
            Assert.AreEqual((Color)new Color32(0x0D, 0x08, 0x05, 255), Skin.paper);
        }
    }
}
