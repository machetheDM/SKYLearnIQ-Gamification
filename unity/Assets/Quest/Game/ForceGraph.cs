using System;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>Net force against time. The area of the block is the impulse.</summary>
    public class ForceGraph : VisualElement
    {
        readonly VisualElement plot = Part("plot"), before = Part("bar-before"), now = Part("bar-now"), limit = Part("limit");
        readonly Label span = new Label(), area = new Label(), limitText = new Label("Safe limit");

        public ForceGraph()
        {
            AddToClassList("graph");
            pickingMode = PickingMode.Ignore;
            Add(new Label("Net force on taxi"));
            limitText.AddToClassList("limit-text");
            limit.Add(limitText);
            plot.Add(before); plot.Add(now); plot.Add(limit);
            Add(plot);
            var axis = Part("axis-text"); axis.Add(new Label("0")); axis.Add(span); Add(axis);
            area.AddToClassList("area");
            Add(area);
        }

        static VisualElement Part(string name)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(name);
            return e;
        }

        /// <summary>Set showArea to false when the size of the impulse is what the learner must work out.</summary>
        public void Draw(Crash crash, Crash previous, double clock, bool showArea = true)
        {
            double force = Math.Abs(crash.Force), old = previous == null ? 0 : Math.Abs(previous.Force);
            double width = crash.SafeLimit > 0 ? 0.3 : 0.2, top = Math.Max(Math.Max(force, old), crash.SafeLimit) * 1.2;
            double upto = Math.Max(0, Math.Min(clock, crash.ContactTime));
            Size(now, upto / width, force / top);
            Size(before, previous == null ? 0 : previous.ContactTime / width, old / top);
            limit.style.display = crash.SafeLimit > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            limit.style.bottom = Percent(crash.SafeLimit / top);
            limitText.EnableInClassList("below", crash.SafeLimit / top > 0.75);
            span.text = Text.Num(width) + " s";
            area.text = showArea && upto >= crash.ContactTime
                ? $"{Text.Num(force, 0)} N × {Text.Num(crash.ContactTime)} s = {Text.Num(force * crash.ContactTime, 0)} N·s"
                : "Force × time = impulse";
        }

        static void Size(VisualElement bar, double width, double height)
        {
            bar.style.width = Percent(Math.Min(1, width));
            bar.style.height = Percent(height);
            bar.style.display = width > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        static Length Percent(double part) => new Length((float)(part * 100), LengthUnit.Percent);
    }
}
