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
        /// <summary>The same, and no angle may be added inside the brackets: -sin 2x, and not cos(2x + 90°).</summary>
        public static Reply SimplestWave(string right) => new OneRatioReply(right) { Plain = true, Keys = new[] { "h(x) =", "sin", "cos", "x", "°", "(", ")", "+", "−" } };

        /// <summary>
        /// A rounded number that is calculated from earlier answers. As in the marking guidelines, it is also right when the learner went on with the earlier
        /// answers rounded as they were asked: others are the values that this gives.
        /// </summary>
        public static Reply Chained(double right, int places, IEnumerable<double> others) { var r = (RoundedReply)Reply.Rounded(right, places); return new ChainedReply { From = right, Others = others.ToArray(), Target = r.Target, Places = places, Hint = r.Hint, Keys = r.Keys }; }

        class ChainedReply : RoundedReply
        {
            public double[] Others; public double From { set { right = () => Lab.Exact.Fixed(value, Places); } }
            protected override Verdict Compare(string typed, string right)
            {
                var v = base.Compare(typed, right); if (v.Is != Judged.Wrong || right != Model) return v;
                return Expr.TryValue(typed.Substring(typed.LastIndexOf('=') + 1), out double t) && Others.Any(o => Math.Abs(t - o) <= 0.5 * Math.Pow(10, -Places) * (1 + 1e-6)) ? Verdict.Right() : v;
            }
        }

        class OneRatioReply : ExpressionReply
        {
            public bool Plain;
            public OneRatioReply(string model) { right = () => model; Hint = "one ratio"; Keys = new[] { "sin", "cos", "tan", "x", "/", "^", "(", ")", "−" }; }
            protected override Verdict Compare(string typed, string right)
            {
                var v = base.Compare(typed, right); if (v.Is != Judged.Right) return v;
                int n = 0, powers = 0; Expr.Read(typed.Substring(typed.LastIndexOf('=') + 1)).Walk(e => { if (e.Op == "sin" || e.Op == "cos" || e.Op == "tan") n++; if (e.Op == "^") powers++; });
                bool added = false; if (Plain && right == Model) Expr.Read(typed.Substring(typed.LastIndexOf('=') + 1)).Walk(e => { if (e.Op == "sin" || e.Op == "cos" || e.Op == "tan") e.Walk(u => { if (u.Op == "+") added = true; }); });
                if (added) return Verdict.Unread("That is equal to the right answer. Now simplify it, so that no angle is added to x.");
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

        /// <summary>
        /// The part of an interval where a function of the angle is positive, or not negative, as an inequality in x. It is null when there is none, when an end is
        /// not a whole number of degrees, or when a single angle stands alone. Where the function has no value, it is not positive.
        /// </summary>
        public static string Where(Func<double, double> f, int low, int high, bool orZero = false)
        {
            bool Up(int t) => t >= low && t < high && f(t + 0.5) > 0; bool Zero(int t) => Math.Abs(f(t)) < 1e-9; bool Has(int t) => Expr.Real(f(t)) && (Zero(t) ? orZero : f(t) > 0); var parts = new List<string>();
            for (int t = low; t <= high; t++)
            {
                if (t > low && t < high && Up(t - 1) != Up(t) && Expr.Real(f(t)) && !Zero(t)) return null; if (!Up(t)) { if (Has(t) && (t == low || !Up(t - 1))) return null; continue; }
                int end = t + 1; while (end < high && Has(end) && Up(end)) end++; parts.Add($"{t}° {(Has(t) ? "<=" : "<")} x {(Has(end) ? "<=" : "<")} {end}°"); t = end - 1; if (end == high) break;
            }
            return parts.Count == 0 ? null : string.Join(" or ", parts);
        }

        /// <summary>A sine, cosine or tangent as a person writes it: -2cos 3x, or tan(x - 30°).</summary>
        public static string Wave(Fraction a, string f, int k, int add = 0)
        {
            var size = a.Top < 0 ? -a : a; string x = k == 1 ? "x" : $"{k}x"; return (a.Top < 0 ? "-" : "") + (size == 1 ? "" : size.IsWhole ? $"{size}" : $"{size} ") + f + (add == 0 ? $" {x}" : $"({x} {(add > 0 ? "+" : "-")} {Math.Abs(add)}°)");
        }
        /// <summary>A sine or cosine of kx + add, where add is a multiple of 90°, without the angle that was added: (-1, "sin") for cos(2x + 90°).</summary>
        public static (int sign, string f) Simpler(string f, int add)
        {
            foreach (var g in new[] { "sin", "cos" }) foreach (int s in new[] { 1, -1 }) if (Math.Abs(Value(f, add) - s * Value(g, 0)) < 1e-9 && Math.Abs(Value(f, 90 + add) - s * Value(g, 90)) < 1e-9) return (s, g);
            throw new ArgumentException($"{add}° is not a multiple of 90°");
        }
        /// <summary>A fraction times a root: 3sqrt(3)/2.</summary>
        public static string Times(Fraction c, int root) { if (root == 1) return c.ToString(); long top = Math.Abs(c.Top); return $"{(c.Top < 0 ? "-" : "")}{(top == 1 ? "" : $"{top}")}sqrt({root}){(c.Low == 1 ? "" : $"/{c.Low}")}"; }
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
