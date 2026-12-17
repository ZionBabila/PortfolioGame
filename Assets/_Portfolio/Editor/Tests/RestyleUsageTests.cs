using System.IO;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Portfolio.EditorTools.Tests
{
    /// <summary>The scripts use the restyle fonts through UISkin and keep nothing of the paper-era look.</summary>
    public class RestyleUsageTests
    {
        const string Scripts = "Assets/_Portfolio/Scripts";

        static string[] Sources(params string[] skipFiles) =>
            Directory.GetFiles(Scripts, "*.cs", SearchOption.AllDirectories)
                .Where(p => !skipFiles.Any(s => p.Replace('\\', '/').EndsWith(s)))
                .ToArray();

        static UISkin SkinWithFonts()
        {
            var skin = ScriptableObject.CreateInstance<UISkin>();
            skin.title = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Portfolio/Art/Fonts/AmaticSC-Bold SDF.asset");
            skin.body = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Portfolio/Art/Fonts/WorkSans SDF.asset");
            return skin;
        }

        static TextMeshProUGUI NewText()
        {
            var go = new GameObject("t", typeof(RectTransform));
            return go.AddComponent<TextMeshProUGUI>();
        }

        [Test]
        public void Title_UsesTheTitleFont()
        {
            var skin = SkinWithFonts(); var t = NewText();
            skin.Title(t);
            Assert.AreSame(skin.title, t.font);
            Object.DestroyImmediate(t.gameObject);
        }

        [Test]
        public void Type_UsesTheBodyFont_AndNeverItalic()
        {
            var skin = SkinWithFonts(); var t = NewText();
            skin.Type(t, FontStyles.Italic);
            Assert.AreSame(skin.body, t.font);
            Assert.IsFalse((t.fontStyle & FontStyles.Italic) != 0, "the restyle has no italics");
            Object.DestroyImmediate(t.gameObject);
        }

        [Test]
        public void Label_UsesTheBodyFont()
        {
            var skin = SkinWithFonts(); var t = NewText();
            skin.Label(t, 2f);
            Assert.AreSame(skin.body, t.font);
            Object.DestroyImmediate(t.gameObject);
        }

        [Test]
        public void Shadow_IsBlack_NotTheCreamInk()
        {
            var skin = SkinWithFonts();
            var c = skin.ShadowColor(0.4f);
            Assert.AreEqual(0f, c.r + c.g + c.b, 0.001f);
            Assert.AreEqual(0.4f, c.a, 0.001f);
        }

        [Test]
        public void NoScript_UsesTheOldTypewriterOrLabelFonts()
        {
            foreach (var p in Sources("UI/UISkin.cs"))
            {
                var s = File.ReadAllText(p);
                Assert.IsFalse(s.Contains(".typewriter"), p + " still reads skin.typewriter");
                Assert.IsFalse(s.Contains("skin.label"), p + " still reads skin.label");
            }
        }

        [Test]
        public void NoScript_CastsCreamShadows()
        {
            foreach (var p in Sources("UI/UISkin.cs"))
                StringAssert.DoesNotContain("effectColor = new Color(skin.ink", File.ReadAllText(p), p);
        }

        [Test]
        public void NoUiScript_UsesItalicsOrAdmitOneTickets()
        {
            // SlotMachineUI is rebuilt in the fortune-machine plan.
            foreach (var p in Sources("Slot/SlotMachineUI.cs", "UI/UISkin.cs"))
            {
                var s = File.ReadAllText(p);
                Assert.IsFalse(s.Contains("FontStyles.Italic"), p + " uses italics");
                Assert.IsFalse(s.Contains("ADMIT ONE"), p + " still prints ADMIT ONE");
            }
        }

        [Test]
        public void TicketCard_PlayPillCarriesItsOwnLabel()
        {
            // The new pill sprite has no baked-in text.
            StringAssert.Contains("\"PLAY\"", File.ReadAllText(Scripts + "/UI/TicketCard.cs"));
        }

        [Test]
        public void TicketCard_PressedPillKeepsALightLabel()
        {
            // The pill stays black when pressed, so its text must not turn dark.
            StringAssert.DoesNotContain("0x1A, 0x13, 0x05", File.ReadAllText(Scripts + "/UI/TicketCard.cs"));
        }

        [Test]
        public void StampButton_IsStraightStill_AndLabelsAreCreamUntilHovered()
        {
            var src = File.ReadAllText(Scripts + "/UI/StampButton.cs");
            StringAssert.DoesNotContain("index % 2 == 0 ? -1f : 1f", src);   // no crooked resting angle
            StringAssert.DoesNotContain("0.86f", src);                        // no press thump
            StringAssert.DoesNotContain("1.06f", src);                        // no hover growth
            StringAssert.DoesNotContain("0.92f", src);                        // no press squash
            StringAssert.Contains("label.color = lit ? accent : ink", src);   // cream text, yellow when hovered
        }

        [Test]
        public void RoleCards_KeepTheTitleFontOnTheirNames()
        {
            // StampButton restyles the first label it finds; the card name must get its title font back afterwards.
            var src = File.ReadAllText(Scripts + "/Slot/VisitorSelect.cs");
            int apply = src.IndexOf("StampButton.Apply(go, skin, index, paperBacking: true)");
            Assert.Greater(apply, 0);
            StringAssert.Contains("skin.Title(name)", src.Substring(apply));
        }

        [Test]
        public void BodyTextIsWorkSans_AndOnlyTitlesAreAmatic()
        {
            // Long paragraphs in Amatic SC are hard to read: the font handed to the viewers is the body font.
            StringAssert.Contains("Skinned && skin.body ? skin.body", File.ReadAllText(Scripts + "/UI/StationPanel.cs"));
            StringAssert.Contains("Skin.title", File.ReadAllText(Scripts + "/UI/ProjectViewer.cs"));      // project page heading
            StringAssert.Contains("skin.title ? skin.title : font", File.ReadAllText(Scripts + "/UI/TicketCard.cs")); // ticket titles
        }

        [Test]
        public void NoFullScreenGrainLayer()
        {
            Assert.IsFalse(File.Exists(Scripts + "/UI/GrainOverlay.cs"), "grain belongs on the black surfaces, not over the screen");
        }

        [Test]
        public void StationPanel_KeepsTheKindLabelBrass()
        {
            StringAssert.Contains("!Skinned) kindLabel.color = data.accent", File.ReadAllText(Scripts + "/UI/StationPanel.cs"));
        }

        [Test]
        public void StationPanel_AppliesTheSubheadGradient()
        {
            StringAssert.Contains("ApplySubheadGradient(subtitle", File.ReadAllText(Scripts + "/UI/StationPanel.cs"));
        }
    }
}
