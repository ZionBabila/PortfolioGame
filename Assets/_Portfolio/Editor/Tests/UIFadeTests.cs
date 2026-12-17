using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Portfolio.EditorTools.Tests
{
    /// <summary>The restyle motion is fades only: a helper that finishes exactly, and no bounce or shake left in the UI code.</summary>
    public class UIFadeTests
    {
        static CanvasGroup NewGroup(float alpha)
        {
            var go = new GameObject("g", typeof(RectTransform), typeof(CanvasGroup));
            var g = go.GetComponent<CanvasGroup>(); g.alpha = alpha; return g;
        }

        static float Run(IEnumerator e, CanvasGroup g, out float[] seen)
        {
            var list = new System.Collections.Generic.List<float>();
            int guard = 0;
            while (e.MoveNext() && guard++ < 1000) list.Add(g.alpha);
            seen = list.ToArray();
            return g.alpha;
        }

        [Test]
        public void In_EndsExactlyAtOne_AndNeverGoesBackwards_WithTimeScaleZero()
        {
            var old = Time.timeScale; Time.timeScale = 0f;
            try
            {
                var g = NewGroup(0f);
                var end = Run(UIFade.In(g, 0.4f, () => 0.15f), g, out var seen);
                Assert.AreEqual(1f, end);
                Assert.Greater(seen.Length, 1);
                for (int i = 1; i < seen.Length; i++) Assert.GreaterOrEqual(seen[i], seen[i - 1]);
                UnityEngine.Object.DestroyImmediate(g.gameObject);
            }
            finally { Time.timeScale = old; }
        }

        [Test]
        public void Out_EndsExactlyAtZero()
        {
            var g = NewGroup(1f);
            Assert.AreEqual(0f, Run(UIFade.Out(g, 0.25f, () => 0.1f), g, out _));
            UnityEngine.Object.DestroyImmediate(g.gameObject);
        }

        [Test]
        public void In_StartsFromZero_EvenWhenTheGroupWasVisible()
        {
            var g = NewGroup(1f);
            var e = UIFade.In(g, 0.4f, () => 0.1f);
            e.MoveNext();
            Assert.Less(g.alpha, 0.6f);
            UnityEngine.Object.DestroyImmediate(g.gameObject);
        }

        [Test]
        public void UiCode_HasNoBounceShakeOrTicketTilt()
        {
            var files = Directory.GetFiles("Assets/_Portfolio/Scripts", "*.cs", SearchOption.AllDirectories)
                .Where(p => !p.Replace('\\', '/').EndsWith("Slot/SlotMachineUI.cs") && !p.Replace('\\', '/').EndsWith("UI/UIEase.cs"));
            foreach (var p in files)
            {
                var s = File.ReadAllText(p);
                Assert.IsFalse(s.Contains("OutBack("), p + " still bounces (OutBack)");
                Assert.IsFalse(s.Contains("Shake("), p + " still shakes");
                Assert.IsFalse(s.Contains("IEnumerator Pop("), p + " still pops");
            }
            StringAssert.DoesNotContain("(index * 7 + 3) % 5", File.ReadAllText("Assets/_Portfolio/Scripts/UI/TicketCard.cs"));
        }
    }
}
