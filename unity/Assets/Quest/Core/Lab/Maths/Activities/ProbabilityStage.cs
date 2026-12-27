using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>What the activities of the topic Probability share: a camera that fits, people who walk, and lists of arrangements.</summary>
    static class ProbabilityStage
    {
        /// <summary>
        /// Places the camera, for this direction, so near that all the points just fit on the screen. The space at the top is for the
        /// readings and at the bottom for the formula, in points of the screen. Call it in Tick, so that it still fits when the phone turns.
        /// </summary>
        public static void Fit(Scene s, IEnumerable<V3> see, double yaw, double pitch, double top = 60, double bottom = 56, double side = 10)
        {
            double y = yaw * Math.PI / 180, p = pitch * Math.PI / 180, w = s.ScreenWide, h = s.ScreenHigh, t = Math.Tan(16 * Math.PI / 180), aspect = w / h;
            var fwd = new V3(-Math.Sin(y) * Math.Cos(p), -Math.Sin(p), Math.Cos(y) * Math.Cos(p)); var right = new V3(Math.Cos(y), 0, Math.Sin(y)); var up = new V3(-Math.Sin(y) * Math.Sin(p), Math.Cos(p), Math.Cos(y) * Math.Sin(p));
            double r = t * aspect * (1 - 2 * side / w), a = t * (1 - 2 * top / h), b = t * (1 - 2 * bottom / h), m1 = -1e9, m2 = -1e9, m3 = -1e9, m4 = -1e9, near = 1e9, far = -1e9;
            foreach (var q in see)
            {
                double x = V3.Dot(q, right), v = V3.Dot(q, up), f = V3.Dot(q, fwd);
                m1 = Math.Max(m1, x - r * f); m2 = Math.Max(m2, -x - r * f); m3 = Math.Max(m3, v - a * f); m4 = Math.Max(m4, -v - b * f); near = Math.Min(near, f); far = Math.Max(far, f);
            }
            double e = Math.Min(-(m1 + m2) / (2 * r), -(m3 + m4) / (a + b)), away = (near + far) / 2 - e;
            var eye = right * ((m1 + r * e - m2 - r * e) / 2) + up * ((m3 + a * e - m4 - b * e) / 2) + fwd * e;
            var at = eye + fwd * away; s.Look(at.X, at.Y, at.Z, away / Math.Max(1, 1.25 * h / w), yaw, pitch); s.LowPitch = 5; s.HighPitch = 89;
        }

        /// <summary>The corners of a box, for Fit.</summary>
        public static IEnumerable<V3> Box(double x0, double x1, double y0, double y1, double z0, double z1)
        { foreach (double x in new[] { x0, x1 }) foreach (double y in new[] { y0, y1 }) foreach (double z in new[] { z0, z1 }) yield return new V3(x, y, z); }

        /// <summary>In which rings of a Venn diagram a place is: 1 for the first ring, 2 for the second and 4 for the third, added together.</summary>
        public static int InRings((double x, double z, double r)[] rings, double x, double z) { int m = 0; for (int i = 0; i < rings.Length; i++) { var (a, b, r) = rings[i]; if ((x - a) * (x - a) + (z - b) * (z - b) < r * r) m |= 1 << i; } return m; }
        /// <summary>The flat surface of one part of a Venn diagram: thin strips from left to right, cut where the rings are.</summary>
        public static void Area(Shape shape, (double x, double z, double r)[] rings, int part, double x0, double x1, double z0, double z1)
        {
            var cuts = new SortedSet<double> { z0, z1 };
            for (int i = 0; i < rings.Length; i++) { var (x, z, r) = rings[i]; for (int k = 0; k <= 30; k++) cuts.Add(z - r * Math.Cos(k * Math.PI / 30)); for (int j = 0; j < i; j++) { var (u, v, s) = rings[j]; double d2 = (u - x) * (u - x) + (v - z) * (v - z), d = Math.Sqrt(d2); if (d < 2 * r) { double h = Math.Sqrt(r * r - d2 / 4); foreach (int e in new[] { -1, 1 }) cuts.Add((z + v) / 2 + e * h * (u - x) / d); } } }
            var at = new List<V3>(); var tri = new List<int>(); var levels = cuts.Where(c => c >= z0 && c <= z1).ToArray();
            for (int i = 1; i < levels.Length; i++)
            {
                double a = levels[i - 1], b = levels[i], mid = (a + b) / 2; if (b - a < 1e-6) continue;
                var edges = new List<Func<double, double>> { _ => x0, _ => x1 };
                foreach (var (x, z, r) in rings) if (Math.Abs(mid - z) < r) foreach (int s in new[] { -1, 1 }) edges.Add(q => x + s * Math.Sqrt(Math.Max(0, r * r - (q - z) * (q - z))));
                var from = edges.OrderBy(e => e(mid)).ToArray();
                for (int k = 1; k < from.Length; k++) if (InRings(rings, (from[k - 1](mid) + from[k](mid)) / 2, mid) == part) { int n = at.Count; at.AddRange(new[] { new V3(from[k - 1](a), 0.03, a), new V3(from[k](a), 0.03, a), new V3(from[k](b), 0.03, b), new V3(from[k - 1](b), 0.03, b) }); tri.AddRange(new[] { n, n + 3, n + 2, n, n + 2, n + 1 }); }
            }
            shape.Set(at, tri);
        }

        public static readonly string[] Skins = { "5B3A26", "7A4B2E", "8D5A3A", "A56B45", "C68B62", "E0AE88" };
        public static long Factorial(int n) { long f = 1; for (int i = 2; i <= n; i++) f *= i; return f; }
        /// <summary>5! as it is multiplied out: 5 * 4 * 3 * 2 * 1.</summary>
        public static string Product(int n) => string.Join(" * ", Enumerable.Range(1, n).Reverse());
        /// <summary>Every order of these places, as a list of places.</summary>
        public static IEnumerable<int[]> Orders(int n) => Next(new int[0], n);
        static IEnumerable<int[]> Next(int[] so, int n)
        {
            if (so.Length == n) { yield return so; yield break; }
            for (int i = 0; i < n; i++) if (Array.IndexOf(so, i) < 0) foreach (var o in Next(so.Append(i).ToArray(), n)) yield return o;
        }
        public static T Any<T>(Random random, IList<T> all) => all[random.Next(all.Count)];
        public static T[] Mixed<T>(Random random, IEnumerable<T> all) => all.OrderBy(_ => random.Next()).ToArray();
    }

    /// <summary>One person in the scene. Give a place to walk to, or a path. Step moves them.</summary>
    class ProbabilityPerson
    {
        public readonly Prop Prop; readonly List<V3> path = new List<V3>(); readonly double beat;
        /// <summary>Units per second, and how high they jump for joy (0 for standing still).</summary>
        public double Speed = 7, Jump;
        double time;
        public ProbabilityPerson(Scene scene, int number, double scale = 1.15)
        { Prop = scene.Add("ProbabilityLearner"); Prop.Scale = scale; Prop["Skin"].Colour = ProbabilityStage.Skins[(number * 5 + 2) % 6]; beat = number * 0.37 % 1; }
        public string Shirt { set => Prop["Shirt"].Colour = value; }
        public V3 Ground { get; private set; }
        public bool Walking => path.Count > 0;
        public V3 Goal => path.Count > 0 ? path[path.Count - 1] : Ground;
        public void Stand(V3 at) { path.Clear(); Ground = at; Show(); }
        public void Go(params V3[] by) { path.Clear(); path.AddRange(by); }
        void Show() { double up = Walking ? 0.09 * Math.Abs(Math.Sin((time * 2.2 + beat) * Math.PI)) : Jump * Math.Abs(Math.Sin((time * 1.3 + beat) * Math.PI)); Prop.At = Ground + V3.Up * up; }
        public void Step(double dt)
        {
            time += dt; double left = Speed * dt; V3 way = V3.Zero;
            while (path.Count > 0 && left > 0) { var d = path[0] - Ground; if (d.Length <= left + 1e-9) { left -= d.Length; Ground = path[0]; path.RemoveAt(0); if (d.Length > 1e-6) way = d; } else { Ground = Ground + d.Unit * left; way = d; left = 0; } }
            double to = Walking && way.Length > 1e-9 ? Math.Atan2(-way.X, -way.Z) * 180 / Math.PI : 0, now = Prop.Turn.Y, off = ((to - now) % 360 + 540) % 360 - 180;
            Prop.Turn = new V3(0, (now + off * (1 - Math.Exp(-12 * dt))) % 360, 0); Show();
        }
    }
}
