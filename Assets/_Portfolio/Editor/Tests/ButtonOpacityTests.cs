using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace Portfolio.EditorTools.Tests
{
    /// <summary>One Opacity slider on the UISkin controls every button's black background.</summary>
    public class ButtonOpacityTests
    {
        const string Scripts = "Assets/_Portfolio/Scripts";

        [Test]
        public void ButtonOpacity_DefaultsToTheValueZionChose_AndFeedsTheTint()
        {
            var skin = ScriptableObject.CreateInstance<UISkin>();
            Assert.AreEqual(0.6f, skin.buttonOpacity);
            skin.buttonOpacity = 0.4f;
            Assert.AreEqual(new Color(1f, 1f, 1f, 0.4f), skin.ButtonTint);
        }

        [Test]
        public void ButtonOpacity_IsClampedToZeroToOne()
        {
            var skin = ScriptableObject.CreateInstance<UISkin>();
            skin.buttonOpacity = 3f;  Assert.AreEqual(1f, skin.ButtonTint.a);
            skin.buttonOpacity = -1f; Assert.AreEqual(0f, skin.ButtonTint.a);
        }

        [Test]
        public void EveryButtonKind_UsesTheSkinTint()
        {
            var stamp = File.ReadAllText(Scripts + "/UI/StampButton.cs");
            StringAssert.Contains("own.color = skin.ButtonTint", stamp);        // backing plate
            StringAssert.Contains("s.frame.color = skin.ButtonTint", stamp);    // button face
            var ticket = File.ReadAllText(Scripts + "/UI/TicketCard.cs");
            StringAssert.Contains("BG_Card", ticket);
            StringAssert.Contains("skin.ButtonTint", ticket);                   // project / game cards and the PLAY pill
        }

        [Test]
        public void ButtonShadow_FadesWithTheButtons()
        {
            var skin = ScriptableObject.CreateInstance<UISkin>();
            skin.buttonOpacity = 0.5f;
            Assert.AreEqual(0.25f, skin.ButtonShadow(0.5f).a, 0.0001f);
            skin.buttonOpacity = 0f;
            Assert.AreEqual(0f, skin.ButtonShadow(0.5f).a);
            var stamp = File.ReadAllText(Scripts + "/UI/StampButton.cs");
            StringAssert.Contains("skin.ButtonShadow(", stamp);
            StringAssert.Contains("skin.ButtonShadow(", File.ReadAllText(Scripts + "/World/PaperTag.cs"));
            StringAssert.Contains("shadowOpacity", File.ReadAllText(Scripts + "/UI/TicketCard.cs"));
        }
    }
}
