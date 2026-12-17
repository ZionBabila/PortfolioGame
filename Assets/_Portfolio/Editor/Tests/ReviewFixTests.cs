using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Portfolio.EditorTools.Tests
{
    /// <summary>Findings of the whole-branch review: kept-from-paper art, pill scale, streaked grain, leftover accents.</summary>
    public class ReviewFixTests
    {
        const string SkinPath = "Assets/_Portfolio/Resources/UISkin.asset";
        const string Restyle = "Assets/_Portfolio/Art/UI/Restyle/";
        const string Scripts = "Assets/_Portfolio/Scripts";

        static readonly string[] InkNames =
        {
            "Art_Project_Stroke", "Art_ChatBaker_Stroke", "Art_KaasJourney_Stroke", "Art_Maskadu_Stroke", "Art_ShellBound_Stroke",
            "Art_WhereIsMyMind_Stroke", "Icon_About_Normal", "Icon_Career_Normal", "Icon_Contact_Normal", "Icon_Games_Normal",
            "Icon_Projects_Normal", "Icon_About_Active", "Icon_Career_Active", "Icon_Contact_Active", "Icon_Games_Active",
            "Icon_Projects_Active", "Btn_Prev_Normal", "Btn_Prev_Hover", "Btn_Next_Normal", "Btn_Next_Hover",
            "Player_Play_Normal", "Player_Play_Hover",
        };

        static Color[] SolidPixels(string path)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            Assert.IsTrue(t.LoadImage(File.ReadAllBytes(path)), path);
            var px = t.GetPixels().Where(p => p.a > 0.9f).ToArray();
            Object.DestroyImmediate(t);
            return px;
        }

        [Test]
        public void InkSprites_ExistAsRecoloredCopies_WithNoDarkInkOrOrange()
        {
            foreach (var n in InkNames)
            {
                var path = Restyle + "Ink/" + n + ".png";
                Assert.IsTrue(File.Exists(path), "missing recolored copy: " + n);
                var px = SolidPixels(path);
                Assert.Greater(px.Length, 10, n + " has no visible pixels");
                Assert.AreEqual(0, px.Count(p => p.grayscale < 0.3f), n + " still has dark ink");
                int orange = px.Count(p => { Color.RGBToHSV(p, out var h, out var s, out var v); return h > 0.02f && h < 0.11f && s > 0.55f && v > 0.5f; });
                Assert.AreEqual(0, orange, n + " still has orange");
            }
        }

        [Test]
        public void Skin_UsesTheRecoloredInkSprites_AndKeepsTheirSize()
        {
            var skin = AssetDatabase.LoadAssetAtPath<UISkin>(SkinPath);
            foreach (var n in InkNames)
            {
                var s = skin.Get(n);
                Assert.IsNotNull(s, n);
                StringAssert.Contains("/Restyle/Ink/", AssetDatabase.GetAssetPath(s), n + " still comes from the paper PSD");
                Assert.AreEqual(200f, s.pixelsPerUnit, n);
            }
        }

        [Test]
        public void GeneratedSprites_ShareThePsdScale()
        {
            var skin = AssetDatabase.LoadAssetAtPath<UISkin>(SkinPath);
            foreach (var n in new[] { "BG_Paper", "BG_Card", "Ticket_Play_Normal", "Ticket_Play_Pressed", "Stamp_Normal", "Btn_Close_Normal" })
                Assert.AreEqual(200f, skin.Get(n).pixelsPerUnit, n + ": the PSD sprites were 200 px per unit; 100 makes the PLAY pill twice as big");
            Assert.AreEqual(100f, skin.Get(UISkin.LogoSprite).pixelsPerUnit);
        }

        [Test]
        public void SignatureScribble_IsGone()
        {
            Assert.IsTrue(SolidPixels(Restyle + "Logo_Stroke.png").Length == 0);
            var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(Restyle + "Signature_Stroke.png"));
            Assert.IsFalse(t.GetPixels().Any(p => p.a > 0.001f), "the hand-drawn signature must be transparent");
            Object.DestroyImmediate(t);
        }

        [Test]
        public void StampSprite_IsWide_SoStretchingDoesNotSmearTheGrain()
        {
            var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(Restyle + "Stamp_Normal.png"));
            Assert.GreaterOrEqual(t.width, 256);
            Object.DestroyImmediate(t);
        }

        [Test]
        public void YouTag_IsLight_AndProjectPagesUseTheSkinAccent()
        {
            StringAssert.DoesNotContain("youTag.color = skin ? skin.paper", File.ReadAllText(Scripts + "/Slot/VisitorSelect.cs"));
            StringAssert.Contains("accent = Skin ? Skin.brass : project.accent", File.ReadAllText(Scripts + "/UI/ProjectViewer.cs"));
        }
    }
}
