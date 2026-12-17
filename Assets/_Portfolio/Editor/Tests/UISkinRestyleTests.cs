using NUnit.Framework;
using UnityEngine;

namespace Portfolio.EditorTools.Tests
{
    /// <summary>The restyle contract: which sprites the skin must supply and the color tokens the new look uses.</summary>
    public class UISkinRestyleTests
    {
        static readonly string[] Expected =
        {
            "BG_Paper", "BG_Card", "Btn_Close_Normal", "Btn_Close_Hover", "Logo_Stroke", "Underline_Stroke", "Stamp_Normal",
            "Stamp_Inked", "Ticket_Shadow", "Ticket_Play_Normal", "Ticket_Play_Pressed", "Perforation", "Art_Area",
        };

        [Test]
        public void RequiredSprites_ListsTheThirteenNamesTheScriptsAskFor()
        {
            CollectionAssert.AreEquivalent(Expected, UISkin.RequiredSprites);
        }

        [Test]
        public void Tokens_AreTheNewPalette()
        {
            var skin = ScriptableObject.CreateInstance<UISkin>();
            Assert.AreEqual((Color)new Color32(0x0D, 0x08, 0x05, 255), skin.paper);
            Assert.AreEqual((Color)new Color32(0x17, 0x10, 0x0B, 255), skin.card);
            Assert.AreEqual((Color)new Color32(0xEF, 0xE9, 0xDC, 255), skin.ink);
            Assert.AreEqual((Color)new Color32(0xB9, 0xAD, 0x98, 255), skin.inkSoft);
            Assert.AreEqual((Color)new Color32(0xF8, 0xD2, 0x3B, 255), skin.accent);
            Assert.AreEqual((Color)new Color32(0xC4, 0xA1, 0x65, 255), skin.brass);
        }

        [Test]
        public void SubheadGradient_IsOpaqueYellowToDeeperYellow()
        {
            var skin = ScriptableObject.CreateInstance<UISkin>();
            var go = new GameObject("t", typeof(RectTransform));
            var text = go.AddComponent<TMPro.TextMeshProUGUI>();
            UISkin.ApplySubheadGradient(text, skin);
            Assert.IsTrue(text.enableVertexGradient);
            Assert.AreEqual(skin.accent, text.colorGradient.topLeft);
            Assert.AreEqual(1f, text.colorGradient.bottomLeft.a);
            Assert.Less(text.colorGradient.bottomLeft.g, skin.accent.g);
            Object.DestroyImmediate(go);
        }
    }
}
