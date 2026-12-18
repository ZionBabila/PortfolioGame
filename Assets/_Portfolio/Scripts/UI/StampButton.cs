using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Portfolio
{
    /// <summary>
    /// A rubber-stamp CTA (motion table: Stamp). Rests slightly crooked; on hover it straightens, grows to 1.06 and
    /// swaps to Stamp_Inked; on press it squashes to 0.92, and on release it thumps down and settles.
    /// </summary>
    public class StampButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        Image frame;
        TMP_Text label;
        Sprite normal, inked;
        Color accent, ink;
        float restTilt, tilt, scale = 1f;
        bool tiltSized;
        bool over, down;
        // Hover hysteresis: straightening and growing moves the stamp's edge under the cursor, which used to fire
        // exit/enter in a loop at the border. An exit within this margin keeps the hover until the cursor really leaves.
        const float ExitMargin = 14f;
        bool lingering;
        Camera eventCam;

        /// <summary>
        /// Turns an existing button (e.g. a LinkButton) into a stamp. <paramref name="paperBacking"/> puts the stamp on a
        /// scrap of paper, for buttons that float over the 3D map where a bare outline would be hard to read.
        /// </summary>
        public static StampButton Apply(GameObject target, UISkin skin, int index, bool paperBacking = false)
        {
            var s = target.GetComponent<StampButton>();
            if (!s) s = target.AddComponent<StampButton>();
            s.label = target.GetComponentInChildren<TMP_Text>(true);
            skin.Label(s.label, 2f);
            if (s.label) s.label.fontStyle = FontStyles.Bold;
            var own = target.GetComponent<Image>();
            foreach (var o in target.GetComponents<Outline>()) o.enabled = false;
            if (paperBacking && own)
            {
                own.sprite = skin.Sliced("BG_Paper", 48);
                own.type = Image.Type.Sliced;
                own.color = skin.ButtonTint;
                if (!target.GetComponent<Shadow>())
                {
                    var drop = target.AddComponent<Shadow>();
                    drop.effectColor = skin.ButtonShadow(0.25f);
                    drop.effectDistance = new Vector2(3, -5);
                }
                var frameGo = new GameObject("Stamp", typeof(RectTransform), typeof(Image));
                frameGo.layer = target.layer;
                var fr = (RectTransform)frameGo.transform;
                fr.SetParent(target.transform, false);
                fr.SetAsFirstSibling(); // under the label
                fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one;
                fr.offsetMin = new Vector2(7, 7); fr.offsetMax = new Vector2(-7, -7);
                s.frame = frameGo.GetComponent<Image>();
                frameGo.AddComponent<LayoutElement>().ignoreLayout = true;
                s.frame.raycastTarget = false;
            }
            else s.frame = own;
            s.normal = skin.Sliced("Stamp_Normal", 24);
            s.inked = skin.Sliced("Stamp_Inked", 24);
            s.accent = skin.accent;
            s.ink = skin.ink;
            s.restTilt = 0f; // straight: the restyle has no crooked stamps
            s.tiltSized = false;
            s.tilt = s.restTilt;
            if (s.frame)
            {
                s.frame.type = Image.Type.Sliced;
                s.frame.color = skin.ButtonTint;
            }
            if (target.TryGetComponent<Button>(out var b)) b.transition = Selectable.Transition.None;
            s.Refresh();
            return s;
        }

        public void OnPointerEnter(PointerEventData e) { over = true; lingering = false; Refresh(); }
        public void OnPointerExit(PointerEventData e)
        {
            down = false;
            eventCam = e.enterEventCamera;
            bool touch = e is UnityEngine.InputSystem.UI.ExtendedPointerEventData x ? x.pointerType == UnityEngine.InputSystem.UI.UIPointerType.Touch : Pointer.current is Touchscreen;
            lingering = !touch && Near(e.position); // never on touch: a lifted finger is gone
            if (!lingering) over = false;
            Refresh();
        }

        bool Near(Vector2 screen)
        {
            var rt = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, screen, eventCam, out var local)) return false;
            var r = rt.rect;
            r.xMin -= ExitMargin; r.yMin -= ExitMargin; r.xMax += ExitMargin; r.yMax += ExitMargin;
            return r.Contains(local);
        }
        public void OnPointerDown(PointerEventData e) { down = true; Refresh(); }
        public void OnPointerUp(PointerEventData e)
        {
            down = false;
            Refresh();
        }

        void OnDisable()
        {
            over = down = lingering = false;
            tilt = restTilt;
            scale = 1f;
            transform.localRotation = Quaternion.Euler(0, 0, restTilt);
            transform.localScale = Vector3.one;
            Refresh();
        }

        void Refresh()
        {
            bool lit = over || down;
            if (frame && normal) frame.sprite = lit && inked ? inked : normal;
            if (label) label.color = lit ? accent : ink; // cream text, yellow while hovered or pressed
        }

        void Update()
        {
            // A long stamp (an HR answer, a full-width link) looks sloppy at the same angle; once the layout has
            // given it a width, shrink the tilt so its far edge drifts only a few pixels.
            if (!tiltSized)
            {
                float width = ((RectTransform)transform).rect.width;
                if (width > 1f)
                {
                    restTilt *= Mathf.Clamp01(340f / width);
                    if (!over && !down) tilt = restTilt;
                    tiltSized = true;
                }
            }

            if (lingering)
            {
                var p = Pointer.current;
                if (p == null || !Near(p.position.ReadValue())) { lingering = false; over = false; Refresh(); }
            }

            // No grow, squash or tilt: hover and press only swap the sprite and the label color (see Refresh).
            transform.localScale = Vector3.one;
            transform.localRotation = Quaternion.identity;
        }
    }
}
