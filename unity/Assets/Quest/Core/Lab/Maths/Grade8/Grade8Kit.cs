using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Quest.Lab
{
    /// <summary>What the Grade 8 items share: colours, short ways to write questions, and small surfaces.</summary>
    static class G8
    {
        public const string Red = "DC2626", Blue = "2563EB", Green = "059669", Amber = "F59E0B", Purple = "7C3AED", Grey = "94A3B8", Dark = "0F172A";
        // Lighter, for the dark strip of the formula.
        public const string InkRed = "F87171", InkBlue = "7DB4FF", InkGreen = "4ADE9C", InkAmber = "FBBF24";
        public static string Ink(string colour, object text) => $"col({colour} ; {text})";

        /// <summary>A wrong answer that shows a known mistake.</summary>
        public static Slip S(string code, string typed, string help) => new Slip { Code = code, Typed = () => typed, Help = help };
        /// <summary>A question with a typed answer.</summary>
        public static Question Typed(string concept, int marks, int level, string ask, Reply reply, string[] working, Action show, params Slip[] slips)
        {
            // Two mistakes can give the same number, or by chance the right one: keep only slips that are wrong and different.
            var keep = new List<Slip>(); foreach (var s in slips) if (reply.Judge(s.Typed()).Is == Judged.Wrong && keep.All(k => !reply.Same(s.Typed(), k.Typed()))) keep.Add(s);
            return new Question { Concept = concept, Marks = marks, Level = level, Ask = ask, Reply = reply, Working = () => working, Show = show, Slips = keep };
        }
        /// <summary>A question with one right option, which comes first here. Help[i] belongs to the wrong option i.</summary>
        public static Question Pick(string concept, int marks, int level, string ask, string why, Action show, string right, params (string option, string help)[] wrong) => new Question
        {
            Concept = concept, Marks = marks, Level = level, Ask = ask, Why = why, Show = show, Options = new[] { right }.Concat(wrong.Select(w => w.option)).ToArray(), Right = 0,
            Slips = wrong.Select((w, i) => new Slip { Option = i + 1, Code = "choice-" + (i + 1), Help = w.help }).ToList()
        };
        /// <summary>A gap in a solution. The right option comes first, and an option that is there already is left out.</summary>
        public static Gap Fill(string help, params string[] options) => new Gap(options.Distinct().ToArray()) { Help = help };
        /// <summary>A whole number, an integer or an exact decimal or fraction.</summary>
        public static Reply Num(double v, string hint = "a number") { var r = Reply.Exact(Exact.Num(v)); r.Hint = hint; r.Keys = new[] { ",", "/", "−" }; return r; }
        /// <summary>Some numbers in any order, such as the next two terms.</summary>
        public static Reply Nums(params double[] v) { var r = Reply.Values(string.Join(" ; ", v.Select(x => Exact.Num(x)))); r.Hint = "… ; …"; r.Keys = new[] { ";", ",", "−" }; return r; }
        /// <summary>An expression in one letter, such as 3n + 1.</summary>
        public static Reply In(string letter, string right, Form form = Form.Any) { var r = Reply.Expression(right, form); r.Hint = $"in terms of {letter}"; r.Keys = new[] { letter, "+", "−", "^", "/", "(", ")" }; return r; }
        /// <summary>A list as printed in the papers: 5 ; 8 ; 11.</summary>
        public static string Row(IEnumerable<double> v) => string.Join(" ; ", v.Select(x => Exact.Num(x)));
        public static string Row(params int[] v) => Row(v.Select(x => (double)x));
        public static Reply Frac(Fraction v, bool simplest = true) => Reply.Exact(v, simplest);
        /// <summary>A ratio such as 2 : 3, in its simplest form.</summary>
        public static Reply Ratio(params long[] parts) => new RatioReply(parts);
        public static string Simplest(params long[] parts) { long g = parts.Aggregate(0L, (a, b) => b == 0 ? a : Exact.Gcd(a, b)); return string.Join(" : ", parts.Select(p => p / g)); }

        /// <summary>A ratio inside a sentence, which stays on one line.</summary>
        public static string Rat(params object[] parts) => string.Join("\u00a0:\u00a0", parts);

        /// <summary>A value from a list.</summary>
        public static T Of<T>(Random r, params T[] all) => all[r.Next(all.Length)];
        /// <summary>A whole number from a to b, both included.</summary>
        public static int From(Random r, int a, int b) => r.Next(a, b + 1);
        /// <summary>Whole rands without cents: R1 250.</summary>
        public static string R(double v) => Math.Abs(v - Math.Round(v)) < 1e-9 ? "R" + Quest.Text.Num(v, 0) : Exact.Rand(v);
    }

    /// <summary>A ratio of two or more whole numbers in its simplest form.</summary>
    class RatioReply : Reply
    {
        public RatioReply(long[] parts) { string s = G8.Simplest(parts); right = () => s; Hint = parts.Length == 2 ? "… : …" : "… : … : …"; Keys = new[] { ":" }; }
        static double[] Read(string s)
        {
            var p = Regex.Split(s, @"\s*(?::|\bto\b)\s*"); if (p.Length < 2) throw new MathError("Write a ratio with the sign :, such as 2 : 5.");
            return p.Select(Value).ToArray();
        }
        protected override Verdict Compare(string typed, string right)
        {
            double[] a = Read(typed), b = Read(right); if (a.Length != b.Length) throw new MathError($"Write a ratio with {b.Length} numbers.");
            if (a.Any(x => x <= 0)) return Verdict.Wrong();
            bool Fits(double[] x, double[] y) => Enumerable.Range(1, x.Length - 1).All(i => Math.Abs(x[i] * y[0] - x[0] * y[i]) < 1e-9 * Math.Max(1, Math.Abs(x[0] * y[i])));
            if (Fits(a, b)) return Enumerable.Range(0, a.Length).All(i => Math.Abs(a[i] - b[i]) < 1e-9) ? Verdict.Right() : Verdict.Again("The ratio is right. Now write it in its simplest form, with whole numbers.");
            return Fits(a, b.Reverse().ToArray()) ? Verdict.Wrong("reversed", "You turned the ratio round. Keep the order of the words.", 0.5) : Verdict.Wrong();
        }
    }

    /// <summary>A number times π, worked out with 3,14, with 22/7 or with the π of a calculator, and rounded to two decimals.</summary>
    class PiReply : Reply
    {
        readonly double times, plus; public PiReply(double times, string hint, double plus = 0) { this.times = times; this.plus = plus; right = () => Quest.Lab.Exact.Num(Math.Round(times * 3.14 + plus, 2)); Hint = hint; Keys = new[] { ",", "/", "−" }; }
        protected override Verdict Compare(string typed, string right)
        {
            double v = Value(typed); if (right != Model) return Math.Abs(v - Value(right)) < 0.006 ? Verdict.Right() : Verdict.Wrong(); foreach (double pi in new[] { 3.14, Math.PI, 22 / 7.0 }) if (Math.Abs(v - times * pi - plus) <= 0.0051) return Verdict.Right();
            return Math.Abs(v - times * 3.14 - plus) <= 0.06 ? Verdict.Wrong("rounded-early", "You are very close. Round off only the last answer, to two decimals.", 0.5) : Verdict.Wrong();
        }
    }

    /// <summary>The equation of a story in any equal form. The solution alone, such as x = 9, is not the equation.</summary>
    class StoryReply : Reply
    {
        readonly Reply any; public StoryReply(string equation) { right = () => equation; any = Equation(equation); Hint = "an equation with ="; Keys = new[] { "x", "+", "−", "=", "(", ")" }; }
        protected override Verdict Compare(string typed, string right)
        {
            var v = any.Judge(typed); if (v.Is != Judged.Right) return v; var side = typed.Split('='); var (a, b) = (Expr.Read(side[0]), Expr.Read(side[1]));
            return a.Op == "var" && b.Vars().Count == 0 || b.Op == "var" && a.Vars().Count == 0 ? Verdict.Again("That is the solution. First write the equation that tells the story.") : v;
        }
    }

    /// <summary>A number in scientific notation: 3,84 * 10^5. An equal number in another form must be written again.</summary>
    class ScienceReply : Reply
    {
        public ScienceReply(double a, int n) { right = () => $"{Quest.Lab.Exact.Num(a)} * 10^{n}"; Hint = "… · 10^…"; Keys = new[] { ",", "·", "10", "^" }; }
        protected override Verdict Compare(string typed, string right)
        {
            var (a, n, ok) = Parts8(typed); var (b, m, _) = Parts8(right); double want = b * Math.Pow(10, m);
            if (!ok) { double v = Value(typed); return Expr.Near(v, want) ? Verdict.Again("The value is right. Now write it as a number times a power of 10.") : Verdict.Wrong(); }
            if (Expr.Near(a * Math.Pow(10, n), want)) return a >= 1 && a < 10 ? Verdict.Right() : Verdict.Again("The value is right, but the first number must be 1 or more, and less than 10.");
            return Math.Abs(a - b) < 1e-9 ? Verdict.Wrong("power-of-ten", "The first number is right. Count again how many places the comma moves.", 0.5) : Verdict.Wrong();
        }
        static (double a, int n, bool ok) Parts8(string s) { var m = Regex.Match(s, @"^\s*([\d\s.,]+?)\s*[*·×xX]\s*10\s*\^?\s*\(?\s*(\d+)\s*\)?\s*[a-z/]*\s*$"); return m.Success ? (Value(m.Groups[1].Value), int.Parse(m.Groups[2].Value), true) : (0, 0, false); }
    }

    /// <summary>Many round or square pieces in one surface.</summary>
    class G8Mesh
    {
        readonly List<V3> points = new List<V3>(); readonly List<int> tri = new List<int>();
        /// <summary>An outline of (radius, height) that is turned around an upright line.</summary>
        public G8Mesh Round(V3 at, int sides, params (double r, double y)[] outline)
        {
            int n = points.Count; foreach (var (r, y) in outline) for (int k = 0; k < sides; k++) { double a = 2 * Math.PI * k / sides; points.Add(at + new V3(r * Math.Cos(a), y, r * Math.Sin(a))); }
            for (int i = 1; i < outline.Length; i++) for (int k = 0; k < sides; k++) { int u = n + (i - 1) * sides + k, v = n + (i - 1) * sides + (k + 1) % sides; tri.AddRange(new[] { u, u + sides, v, v, u + sides, v + sides }); }
            return this;
        }
        /// <summary>A cup that is filled to the brim.</summary>
        public G8Mesh Cup(V3 at, double high) => Round(at, 12, (0, 0), (high * 0.3, 0), (high * 0.42, high), (high * 0.36, high), (high * 0.35, high * 0.86), (0, high * 0.86));
        /// <summary>A block from a low corner to a high corner.</summary>
        public G8Mesh Box(V3 l, V3 h)
        {
            void Face(V3 a, V3 b, V3 c, V3 d) { int n = points.Count; points.AddRange(new[] { a, b, c, d }); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); }
            V3 P(int x, int y, int z) => new V3(x == 0 ? l.X : h.X, y == 0 ? l.Y : h.Y, z == 0 ? l.Z : h.Z);
            Face(P(0, 0, 0), P(0, 1, 0), P(1, 1, 0), P(1, 0, 0)); Face(P(1, 0, 1), P(1, 1, 1), P(0, 1, 1), P(0, 0, 1)); Face(P(0, 1, 0), P(0, 1, 1), P(1, 1, 1), P(1, 1, 0));
            Face(P(0, 0, 1), P(0, 0, 0), P(1, 0, 0), P(1, 0, 1)); Face(P(0, 0, 1), P(0, 1, 1), P(0, 1, 0), P(0, 0, 0)); Face(P(1, 0, 0), P(1, 1, 0), P(1, 1, 1), P(1, 0, 1)); return this;
        }
        /// <summary>A flat piece with its corners in order, which is seen from both sides.</summary>
        public G8Mesh Flat(params V3[] c) { foreach (bool back in new[] { false, true }) { int n = points.Count; points.AddRange(c); for (int i = 2; i < c.Length; i++) tri.AddRange(back ? new[] { n, n + i, n + i - 1 } : new[] { n, n + i - 1, n + i }); } return this; }
        public Shape Into(Shape s) => s.Set(points, tri);
    }

    /// <summary>A surface that is only made again when its key changes.</summary>
    class G8Shape
    {
        public readonly Shape Shape; string key;
        public G8Shape(Scene scene, string colour, double alpha = 1, bool bright = false) { Shape = scene.Shape(colour, alpha, bright); }
        public void Draw(string now, Func<G8Mesh, G8Mesh> make) { if (now == key) return; key = now; make(new G8Mesh()).Into(Shape); }
    }

    /// <summary>Upright towers of blocks with a name under and above each one. Heights are in the scene's units.</summary>
    class G8Towers
    {
        public class Tower { public double X, Wide = 1.1; public readonly List<(string colour, double size)> Parts = new List<(string, double)>(); public string Under = "", Above = ""; public double High => Parts.Sum(p => p.size); internal Sign Low, Top; }
        public readonly List<Tower> All = new List<Tower>(); readonly Scene scene; readonly Dictionary<string, G8Shape> shapes = new Dictionary<string, G8Shape>();
        public readonly double Z;
        public G8Towers(Scene scene, int count, double step, double z = 0) { this.scene = scene; Z = z; for (int i = 0; i < count; i++) { var t = new Tower { X = (i - (count - 1) / 2.0) * step, Low = scene.Label("", 0, 0, 0), Top = scene.Label("", 0, 0, 0) }; t.Low.Pixels = t.Top.Pixels = 14; All.Add(t); } }
        public Tower this[int i] => All[i];
        /// <summary>Call this in Tick after the parts are set.</summary>
        public void Draw(string colourless = "")
        {
            var boxes = new Dictionary<string, List<(V3, V3)>>(); foreach (var c in shapes.Keys) boxes[c] = new List<(V3, V3)>();
            foreach (var t in All)
            {
                double y = 0; foreach (var (colour, size) in t.Parts) { if (size < 1e-4) continue; if (!boxes.ContainsKey(colour)) boxes[colour] = new List<(V3, V3)>(); double gap = Math.Min(0.025, size * 0.2); boxes[colour].Add((new V3(t.X - t.Wide / 2, y, Z - t.Wide / 2), new V3(t.X + t.Wide / 2, y + size - gap, Z + t.Wide / 2))); y += size; }
                t.Low.Text = t.Under; t.Low.Visible = t.Under != ""; t.Low.At = new V3(t.X, -12 * scene.Pixel, Z - t.Wide / 2 - 0.05); t.Top.Text = t.Above; t.Top.Visible = t.Above != ""; t.Top.At = new V3(t.X, y + 14 * scene.Pixel, Z - t.Wide / 2);
            }
            foreach (var kv in boxes)
            {
                if (!shapes.TryGetValue(kv.Key, out var s)) shapes[kv.Key] = s = new G8Shape(scene, kv.Key); s.Shape.Visible = kv.Value.Count > 0;
                s.Draw(string.Join("|", kv.Value.Select(b => $"{b.Item1.X:0.###},{b.Item1.Y:0.###},{b.Item2.Y:0.###}")), m => { foreach (var (l, h) in kv.Value) m.Box(l, h); return m; });
            }
        }
    }

    /// <summary>A straight road with a post for every so many kilometres, and a vehicle on it.</summary>
    class G8Road
    {
        const double Long = 11; readonly Scene scene; readonly G8Shape posts; readonly Sign[] signs = new Sign[7]; public readonly Prop Car; double top = 100;
        public G8Road(Scene scene, string car = "AnalyticalTaxi", double scale = 0.42)
        {
            this.scene = scene; scene.Shape("475569").Boxes(new[] { (new V3(-Long / 2 - 1.5, 0, -0.7), new V3(Long / 2 + 1.5, 0.03, 0.7)) }); scene.Shape("F8FAFC", 1, true).Boxes(Enumerable.Range(0, 24).Select(i => (new V3(-Long / 2 - 1.3 + i * 0.58, 0.03, -0.03), new V3(-Long / 2 - 1.0 + i * 0.58, 0.04, 0.03))));
            Car = scene.Add(car); Car.Scale = scale; posts = new G8Shape(scene, "F8FAFC"); for (int i = 0; i < signs.Length; i++) { signs[i] = scene.Label("", 0, 0, 0); signs[i].Pixels = 12; }
        }
        public double X(double km) => -Long / 2 + km / top * Long;
        /// <summary>A flag with the name of a place beside the road.</summary>
        public (Shape flag, Sign name) Flag(string colour) { var n = scene.Label("", 0, 0, 0); n.Pixels = 15; n.Colour = colour; return (scene.Shape(colour, 1, true), n); }
        public void Put((Shape flag, Sign name) f, double km, string name, double high = 2.0)
        { f.flag.Boxes(new[] { (new V3(X(km) - 0.04, 0, 0.9), new V3(X(km) + 0.04, high, 0.98)), (new V3(X(km), high - 0.5, 0.92), new V3(X(km) + 0.7, high, 0.96)) }); f.name.Text = name; f.name.At = new V3(X(km), high + 12 * scene.Pixel, 0.94); }
        public void Draw(double top, double car)
        {
            this.top = top; Car.At = new V3(X(car), 0.03, 0); int step = (int)Math.Max(25, Math.Ceiling(top / 6 / 50) * 50);
            posts.Draw($"{top}{step}", m => { for (int i = 0; i * step <= top && i < signs.Length; i++) m.Box(new V3(X(i * step) - 0.04, 0, -1.0), new V3(X(i * step) + 0.04, 0.45, -0.92)); return m; });
            for (int i = 0; i < signs.Length; i++) { signs[i].Visible = i * step <= top; signs[i].Text = i == 0 ? "start" : $"{i * step}"; signs[i].At = new V3(X(i * step), 0.45 + 9 * scene.Pixel, -0.96); }
            PatternsParts.Frame(scene, new V3(0, 0.9, 0), Long + 1.8, 3.4, 0, 16); scene.LowPitch = 4;
        }
    }
}
