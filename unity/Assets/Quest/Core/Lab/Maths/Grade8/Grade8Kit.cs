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
        /// <summary>A whole number, an integer or an exact decimal or fraction.</summary>
        public static Reply Num(double v, string hint = "a number") { var r = Reply.Exact(Exact.Num(v)); r.Hint = hint; return r; }
        public static Reply Frac(Fraction v, bool simplest = true) => Reply.Exact(v, simplest);
        /// <summary>A ratio such as 2 : 3, in its simplest form.</summary>
        public static Reply Ratio(params long[] parts) => new RatioReply(parts);
        public static string Simplest(params long[] parts) { long g = parts.Aggregate(0L, (a, b) => b == 0 ? a : Exact.Gcd(a, b)); return string.Join(" : ", parts.Select(p => p / g)); }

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
}
