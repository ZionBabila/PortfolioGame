using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Portfolio.EditorTools.Tests
{
    /// <summary>The baked-color icons (fortune machine bolt and reel icons) use the new palette: cream ink, yellow accents, no orange.</summary>
    public class IconColorTests
    {
        const string Dir = "Assets/_Portfolio/Art/UI/Slot/";
        static readonly string[] Icons =
            { "Slot_Energy", "Slot_Lever", "Icon_Camera", "Icon_Chip", "Icon_Controller", "Icon_Frame", "Icon_Lamp", "Icon_Wrench" };

        // The old machine body and window are big art, not icons: only their orange has to go (their dark parts are the cabinet).
        static readonly string[] MachineArt = { "Slot_Body", "Slot_Window" };

        static Color[] Solid(string name)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            Assert.IsTrue(t.LoadImage(File.ReadAllBytes(Dir + name + ".png")), name);
            var px = t.GetPixels().Where(p => p.a > 0.9f).ToArray();
            Object.DestroyImmediate(t);
            return px;
        }

        [Test]
        public void NoIcon_HasOrangePixels()
        {
            foreach (var n in Icons.Concat(MachineArt))
            {
                var px = Solid(n);
                int orange = px.Count(p => { Color.RGBToHSV(p, out var h, out var s, out var v); return h > 0.02f && h < 0.11f && s > 0.55f && v > 0.5f; });
                Assert.AreEqual(0, orange, n + " still has orange pixels");
            }
        }

        [Test]
        public void NoIcon_HasDarkInkThatWouldVanishOnBlack()
        {
            foreach (var n in Icons)
            {
                var px = Solid(n);
                int dark = px.Count(p => p.grayscale < 0.25f);
                Assert.Less(dark / (float)px.Length, 0.02f, n + " has dark ink strokes meant for paper");
            }
        }
    }
}
