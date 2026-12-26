using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>What the exam problems of the topic Trigonometry share.</summary>
    static class TrigonometryExam
    {
        /// <summary>An expression in x that must be written with only one sin, cos or tan.</summary>
        public static Reply OneRatio(string right) => new OneRatioReply(right);

        class OneRatioReply : ExpressionReply
        {
            public OneRatioReply(string model) { right = () => model; Hint = "one ratio"; Keys = new[] { "sin", "cos", "tan", "x", "/", "^", "(", ")", "−" }; }
            protected override Verdict Compare(string typed, string right)
            {
                var v = base.Compare(typed, right); if (v.Is != Judged.Right) return v;
                int n = 0, powers = 0; Expr.Read(typed.Substring(typed.LastIndexOf('=') + 1)).Walk(e => { if (e.Op == "sin" || e.Op == "cos" || e.Op == "tan") n++; if (e.Op == "^") powers++; });
                return n > 1 || powers > 0 ? Verdict.Unread("That is equal to the right answer. Now write it with only one sin, cos or tan.") : v;
            }
        }

        /// <summary>
        /// The part of the interval from 0° to 360° where a function of the angle is not negative, as an inequality in x. It is null when an end is not a
        /// whole number of degrees. At a hole the function has no value.
        /// </summary>
        public static string NotNegative(Func<double, double> f, ICollection<int> holes)
        {
            bool Hole(int t) => t < 0 || t > 360 ? false : holes.Contains(t) || !Expr.Real(f(t)); bool Ok(int t) => t >= 0 && t <= 360 && !Hole(t) && f(t) > -1e-9;
            var parts = new List<string>();
            for (int i = 0; i <= 360; i++)
            {
                if (!Ok(i)) continue; int j = i; while (Ok(j + 1)) j++;
                bool openLow = Hole(i - 1), openHigh = Hole(j + 1); if (i == j || !openLow && i > 0 && Math.Abs(f(i)) > 1e-9 || !openHigh && j < 360 && Math.Abs(f(j)) > 1e-9) return null;
                parts.Add($"{(openLow ? i - 1 : i)}° {(openLow ? "<" : "<=")} x {(openHigh ? "<" : "<=")} {(openHigh ? j + 1 : j)}°"); i = j;
            }
            return parts.Count == 0 ? null : string.Join(" or ", parts);
        }
    }

    /// <summary>A white board with the graph of a function of x from 0°, up to 360° or a smaller angle, which takes the place of the scene when a question is about a graph.</summary>
    class TrigonometryGraph
    {
        public readonly Plane Plane; public readonly Curve Curve; public readonly List<Spot> Spots = new List<Spot>(); readonly Name name; readonly List<Outline> marks = new List<Outline>(); readonly List<Curve> curves = new List<Curve>(); readonly List<Name> names = new List<Name>();

        /// <summary>The board is 7 wide and 4.4 high, with its middle at a place in the scene.</summary>
        public TrigonometryGraph(Scene scene, V3 middle, string text, Func<double, double> f, double low, double high, double stepX = 90, double end = 360)
        {
            low = Math.Min(low, 0); high = Math.Max(high, 0); double tall = high - low; low -= 0.18 * tall; high += 0.26 * tall; double ux = 7 / (end * 380 / 360), uy = 4.4 / (high - low);
            Plane = new Plane(scene, -end / 36, end * 37 / 36, low, high, ux, uy, middle + new V3(-end / 2 * ux, -(low + high) / 2 * uy, 0)) { StepX = stepX, TextX = v => $"{v}°", BoardAlpha = 1 };
            Curve = Plane.Curve(Red, f); Curve.From = 0; Curve.To = end; curves.Add(Curve); name = Plane.Name(text, 0, 0, 90, Red); names.Add(name);
        }
        /// <summary>Puts the name of the graph next to a point of the graph.</summary>
        public TrigonometryGraph Named(double x, double side) { name.To(x, Curve.F(x)); name.Side = side; return this; }
        public Spot Spot(double x, string text, double side, bool open = false) { var s = Plane.Spot(open ? Red : "7C3AED", x, Curve.F(x), text, side); s.Open = open; Spots.Add(s); return s; }
        /// <summary>A second graph on the same board.</summary>
        public Curve Also(string colour, string text, Func<double, double> f, double at, double side) { var c = Plane.Curve(colour, f); c.From = 0; c.To = Curve.To; curves.Add(c); names.Add(Plane.Name(text, at, f(at), side, colour)); return c; }
        /// <summary>A thick line on the x-axis.</summary>
        public Outline Mark(double from, double to, string colour) { var l = Plane.Line(colour, (from, 0), (to, 0)); l.Pixels = 6; marks.Add(l); return l; }
        public void See(bool on)
        {
            Plane.Show(on); foreach (var c in curves) c.Visible = on; foreach (var n in names) n.Visible = on; foreach (var l in marks) l.Visible = on; foreach (var s in Spots) { s.Visible = on; if (s.Name != null) s.Name.Visible = on; }
            if (on) Plane.Fill(66, 62, 20);
        }
    }
}
