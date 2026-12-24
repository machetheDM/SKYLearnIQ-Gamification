using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>What the organic chemistry experiments share: names, colours and questions with mixed options.</summary>
    public abstract class OrganicExperiment : Experiment
    {
        public override string Topic => "Organic molecules";
        public override string Subject => "Chemistry";

        protected const string Clear = "E4EFF4", Bromine = "D9701A";

        /// <summary>A question with options in a different order for each attempt. A wrong option may have an empty code.</summary>
        protected Question Ask(string concept, int marks, string ask, string why, string right, params (string text, string code, string help)[] wrong)
        {
            var all = wrong.Select(w => w.text).Concat(new[] { right }).OrderBy(_ => Random.Next()).ToArray();
            var q = new Question { Concept = concept, Marks = marks, Ask = ask, Why = why, Options = all, Right = Array.IndexOf(all, right) };
            foreach (var w in wrong) if (w.code != "") q.Slips.Add(new Slip { Option = Array.IndexOf(all, w.text), Code = w.code, Help = w.help });
            Questions.Add(q);
            return q;
        }

        /// <summary>A bottle with a name on its label.</summary>
        protected Prop Bottle(string name, double x, double z, double size = 0.15, string tap = "")
        {
            var b = Scene.Add("Bottle", x, 0, z); b.Tap = tap;
            Scene.Display(b, "Label", size).Text = name;
            return b;
        }

        /// <summary>An upright column of liquid that code stretches with Scale.Y. Its lower end is at At.</summary>
        protected Shape Column(double radius, string colour, double alpha)
        { var s = Scene.Shape(colour, alpha); s.Spin(new[] { (0.0, 0.0), (radius, 0.0), (radius, 1.0), (0.0, 1.0) }, 20); return s; }

        protected static double Clamp(double v, double low = 0, double high = 1) => Math.Min(high, Math.Max(low, v));
        protected static double Smooth(double t) { t = Clamp(t); return t * t * (3 - 2 * t); }
        /// <summary>Time as a clock shows it.</summary>
        protected static string Clock(double seconds) { int s = (int)Math.Floor(seconds + 1e-6); return s < 60 ? s + " s" : s % 60 == 0 ? s / 60 + " min" : $"{s / 60} min {s % 60} s"; }
    }
}
