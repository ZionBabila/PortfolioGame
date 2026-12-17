using System;
using System.Collections;
using UnityEngine;

namespace Portfolio
{
    /// <summary>
    /// The restyle's only motion for one-off reveals: alpha fades on unscaled time. Both end on exactly 1 / 0, so a paused
    /// game (time scale 0) still finishes. <paramref name="clock"/> is the per-step time source (tests pass their own).
    /// </summary>
    public static class UIFade
    {
        public static IEnumerator In(CanvasGroup g, float seconds = 0.35f, Func<float> clock = null)
        {
            clock ??= () => Time.unscaledDeltaTime;
            if (!g) yield break;
            g.alpha = 0f;
            for (float t = 0f; t < seconds; t += clock())
            {
                g.alpha = UIEase.OutCubic(t / seconds);
                yield return null;
            }
            g.alpha = 1f;
        }

        public static IEnumerator Out(CanvasGroup g, float seconds = 0.25f, Func<float> clock = null)
        {
            clock ??= () => Time.unscaledDeltaTime;
            if (!g) yield break;
            float from = g.alpha;
            for (float t = 0f; t < seconds; t += clock())
            {
                g.alpha = from * (1f - UIEase.OutCubic(t / seconds));
                yield return null;
            }
            g.alpha = 0f;
        }
    }
}
