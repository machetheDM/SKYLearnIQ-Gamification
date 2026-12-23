using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>A large touch slider with less and more buttons for exact steps.</summary>
    public class Dial : VisualElement
    {
        public event Action<double> Changed;
        readonly Button less, more;
        readonly VisualElement track = new VisualElement(), fill = new VisualElement(), thumb = new VisualElement();
        Control control = new Control { Max = 1, Step = 1 };
        double value;

        public Dial()
        {
            AddToClassList("dial");
            less = new Button(() => Changed?.Invoke(value - control.Step)) { text = "−" };
            more = new Button(() => Changed?.Invoke(value + control.Step)) { text = "+" };
            less.AddToClassList("step"); more.AddToClassList("step");
            track.AddToClassList("dial-track"); fill.AddToClassList("dial-fill"); thumb.AddToClassList("dial-thumb");
            var bar = new VisualElement();
            bar.AddToClassList("dial-bar");
            bar.pickingMode = fill.pickingMode = thumb.pickingMode = PickingMode.Ignore;
            bar.Add(fill); bar.Add(thumb); track.Add(bar);
            Add(less); Add(track); Add(more);

            track.RegisterCallback<PointerDownEvent>(e => { track.CapturePointer(e.pointerId); Pick(e.localPosition.x); e.StopPropagation(); });
            track.RegisterCallback<PointerMoveEvent>(e => { if (track.HasPointerCapture(e.pointerId)) Pick(e.localPosition.x); });
            track.RegisterCallback<PointerUpEvent>(e => { if (track.HasPointerCapture(e.pointerId)) track.ReleasePointer(e.pointerId); });
        }

        void Pick(float x)
        {
            const float margin = 16;    // half the thumb, so its centre follows the finger
            float part = Mathf.Clamp01((x - margin) / Mathf.Max(1, track.layout.width - 2 * margin));
            Changed?.Invoke(control.Min + part * (control.Max - control.Min));
        }

        public void Show(Control c, double v)
        {
            control = c; value = v;
            var part = new Length((float)((v - c.Min) / (c.Max - c.Min)) * 100, LengthUnit.Percent);
            fill.style.width = part;
            thumb.style.left = part;
            less.SetEnabled(v > c.Min + 1e-9);
            more.SetEnabled(v < c.Max - 1e-9);
        }
    }
}
