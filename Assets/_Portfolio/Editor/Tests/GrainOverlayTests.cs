using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Portfolio.EditorTools.Tests
{
    public class GrainOverlayTests
    {
        [TearDown]
        public void Cleanup()
        {
            foreach (var o in Object.FindObjectsByType<GrainOverlay>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                Object.DestroyImmediate(o.gameObject);
        }

        [Test]
        public void Overlay_IsOnTopAndDoesNotBlockClicks()
        {
            var o = GrainOverlay.GetOrCreate();
            var canvas = o.GetComponent<Canvas>();
            Assert.AreEqual(RenderMode.ScreenSpaceOverlay, canvas.renderMode);
            Assert.AreEqual(short.MaxValue, canvas.sortingOrder);
            var img = o.GetComponentInChildren<RawImage>();
            Assert.IsFalse(img.raycastTarget, "grain must never swallow clicks");
            Assert.IsNull(o.GetComponent<GraphicRaycaster>());
        }

        [Test]
        public void GetOrCreate_NeverMakesASecondOverlay()
        {
            var a = GrainOverlay.GetOrCreate();
            var b = GrainOverlay.GetOrCreate();
            Assert.AreSame(a, b);
            Assert.AreEqual(1, Object.FindObjectsByType<GrainOverlay>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length);
        }

        [Test]
        public void Texture_IsBalancedFilmGrain_NotAGrayVeil()
        {
            var tex = GrainOverlay.MakeGrainTexture(64, 7);
            var px = tex.GetPixels();
            Assert.IsTrue(px.Any(p => p.r > 0.9f && p.a > 0f), "has light grains");
            Assert.IsTrue(px.Any(p => p.r < 0.1f && p.a > 0f), "has dark grains");
            Assert.LessOrEqual(px.Max(p => p.a), 0.16f, "grain stays faint");
            Object.DestroyImmediate(tex);
        }

        [Test]
        public void Tick_MovesTheGrainTwelveTimesASecond()
        {
            var o = GrainOverlay.GetOrCreate();
            var img = o.GetComponentInChildren<RawImage>();
            var before = img.uvRect.position;
            o.Tick(0.05f);                       // under 1/12 s: no jump yet
            Assert.AreEqual(before, img.uvRect.position);
            o.Tick(0.05f);                       // past 1/12 s: new offset
            Assert.AreNotEqual(before, img.uvRect.position);
        }
    }
}
