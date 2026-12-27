using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>The formulae of Finance, growth and decay. i is always the rate for one period, as a decimal, and n counts periods.</summary>
    static class FinanceSums
    {
        public static double Simple(double p, double i, double n) => p * (1 + i * n);
        public static double Compound(double p, double i, double n) => p * Math.Pow(1 + i, n);
        /// <summary>n equal payments of x, the last one just made.</summary>
        public static double Future(double x, double i, double n) => x * (Math.Pow(1 + i, n) - 1) / i;
        /// <summary>The loan that n equal payments of x pay off, the first one a period from now.</summary>
        public static double Present(double x, double i, double n) => x * (1 - Math.Pow(1 + i, -n)) / i;
        public static double Instalment(double loan, double i, double n) => loan * i / (1 - Math.Pow(1 + i, -n));
        /// <summary>How many payments of x a loan needs, not rounded up. Infinity when the payment never beats the interest.</summary>
        public static double Payments(double loan, double i, double x) => x <= loan * i * (1 + 1e-12) ? double.PositiveInfinity : -Math.Log(1 - loan * i / x) / Math.Log(1 + i);
        public static double Balance(double loan, double i, double x, double k) => Compound(loan, i, k) - Future(x, i, k);

        public static double Cents(double v) => (double)Math.Round((decimal)v, 2, MidpointRounding.AwayFromZero);
        /// <summary>Whole rands: R12 500.</summary>
        public static string R(double v) => (v < -0.5 ? "−" : "") + "R" + Quest.Text.Num(Math.Abs(v), 0);
        /// <summary>An amount inside a formula: 12 500 or 492,50.</summary>
        public static string Amount(double v) => Math.Abs(v - Math.Round(v)) < 0.005 ? Exact.Num(v, 0) : Exact.Fixed(v, 2);
        /// <summary>A rate as people say it: 9,5%.</summary>
        public static string Percent(double i, int places = 2) => Quest.Text.Num(i * 100, places) + "%";
        /// <summary>A rate as it goes into a formula: 0,095.</summary>
        public static string Rate(double i) => Exact.Num(i, 4);
        /// <summary>The first decimals of a small number that goes on, for a line of the working: 1,007202... Num shows at most four.</summary>
        public static string Digits(double v, int places) => (Math.Truncate((decimal)v * (decimal)Math.Pow(10, places)) / (decimal)Math.Pow(10, places)).ToString("0." + new string('0', places), System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + "...";
        /// <summary>A part of a formula on the dark strip, in the colour of its slider.</summary>
        public static string Ink(string colour, string text) => $"col({colour} ; {text})";
    }

    /// <summary>Stacks of coins and blocks in one colour, drawn as one surface so that a cheap phone can show hundreds of them.</summary>
    class FinanceStacks
    {
        readonly Shape shape; readonly List<(int kind, double a, double b, double c, double d, double e, double f)> now = new List<(int, double, double, double, double, double, double)>(); double key = double.NaN;
        public string Colour { get => shape.Colour; set => shape.Colour = value; }
        public double Alpha { get => shape.Alpha; set => shape.Alpha = value; }
        public V3 At { get => shape.At; set => shape.At = value; }
        public string Tap { get => shape.Tap; set => shape.Tap = value; }
        public FinanceStacks(Scene scene, string colour, double alpha = 1) { shape = scene.Shape(colour, alpha); shape.Visible = false; }

        public void Clear() => now.Clear();
        /// <summary>Coins from one height to another. A last coin that is not full is thinner.</summary>
        public void Coins(double x, double z, double radius, double from, double to, double thick) { if (to - from > 1e-4) now.Add((0, x, z, radius, from, to, thick)); }
        public void Block(double x0, double x1, double y0, double y1, double z0, double z1) { if (y1 - y0 > 1e-4 && x1 - x0 > 1e-4) now.Add((1, x0, x1, y0, y1, z0, z1)); }

        /// <summary>Draws what was added since Clear. It does nothing when that is the same as before.</summary>
        public void Draw(bool visible = true)
        {
            shape.Visible = visible && now.Count > 0; if (!shape.Visible) return;
            double k = now.Count; foreach (var q in now) k = k * 1.000123 + q.kind + q.a * 3.1 + q.b * 7.3 + q.c * 1.7 + q.d * 5.9 + q.e * 2.3 + q.f * 9.7; if (k == key) return; key = k;
            var points = new List<V3>(); var tri = new List<int>(); int sides = now.Count > 14 ? 10 : 16;
            foreach (var q in now)
            {
                if (q.kind == 1) { Box(points, tri, q.a, q.b, q.c, q.d, q.e, q.f); continue; }
                double thick = Math.Max(q.f, (q.e - q.d) / 60); int coin = 0;
                for (double y = q.d; y < q.e - 1e-6; y += thick, coin++)
                {
                    double top = Math.Min(q.e, y + thick), sway = 0.05 * q.c * Math.Sin(coin * 2.4 + q.a * 5 + q.d * 3), edge = Math.Min(0.22 * thick, (top - y) * 0.4), x = q.a + sway, z = q.b + 0.05 * q.c * Math.Cos(coin * 1.7 + q.a * 3); int n = points.Count;
                    foreach (var (r, h) in new[] { (q.c * 0.9, y), (q.c, y + edge), (q.c, top - edge), (q.c * 0.9, top) }) for (int s = 0; s < sides; s++) { double a = 2 * Math.PI * s / sides; points.Add(new V3(x + r * Math.Cos(a), h, z + r * Math.Sin(a))); }
                    for (int ring = 0; ring < 3; ring++) for (int s = 0; s < sides; s++) { int u = n + ring * sides + s, v = n + ring * sides + (s + 1) % sides; tri.AddRange(new[] { u, u + sides, v, v, u + sides, v + sides }); }
                    if (top < q.e - 1e-6) continue;                     // only the last coin shows its face
                    int m = points.Count; for (int s = 0; s < sides; s++) points.Add(points[n + 3 * sides + s]); for (int s = 1; s + 1 < sides; s++) tri.AddRange(new[] { m, m + s + 1, m + s });
                }
            }
            shape.Set(points, tri);
        }

        static void Box(List<V3> points, List<int> tri, double x0, double x1, double y0, double y1, double z0, double z1)
        {
            void Side(V3 a, V3 b, V3 c, V3 d) { int n = points.Count; points.AddRange(new[] { a, b, c, d }); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); }
            V3 P(int x, int y, int z) => new V3(x == 0 ? x0 : x1, y == 0 ? y0 : y1, z == 0 ? z0 : z1);
            Side(P(0, 0, 0), P(0, 1, 0), P(1, 1, 0), P(1, 0, 0)); Side(P(1, 0, 1), P(1, 1, 1), P(0, 1, 1), P(0, 0, 1)); Side(P(0, 1, 0), P(0, 1, 1), P(1, 1, 1), P(1, 1, 0));
            Side(P(0, 0, 1), P(0, 1, 1), P(0, 1, 0), P(0, 0, 0)); Side(P(1, 0, 0), P(1, 1, 0), P(1, 1, 1), P(1, 0, 1));
        }
    }

    /// <summary>
    /// A plane for time and money that stands on the pavement of the street. It is always 14 wide, and its scales can change
    /// while the learner works. X and Y turn a time and an amount of rands into a place on the plane.
    /// </summary>
    class FinanceGraph
    {
        public readonly Plane Plane; public readonly double Wide, High; readonly Scene scene;
        double rand = 1, step = 1, each = 1, last; int offset, change; string words = "";
        public double Top { get; private set; }
        public FinanceGraph(Scene scene, double wide = 14, double high = 8, double left = -7)
        { this.scene = scene; Wide = wide; High = high; scene.Room = "FinanceStreet"; Plane = new Plane(scene, 0, wide, 0, high, 1, 1, new V3(left, 0, 0)) { BoardAlpha = 0.8, TextX = TimeText, TextY = MoneyText }; }

        /// <summary>Times from 0 to the end, with a number at every step. Offset leaves room for so many steps before time 0.</summary>
        public void Time(double end, double every, int before, string name, double after = 1)
        { if (last == end && each == every && offset == before && Plane.NameX == name) return; last = end; each = every; offset = before; step = Wide / (end / every + before + after); Plane.StepX = step; Plane.NameX = name; Again(); }
        /// <summary>Amounts from R0 to the top.</summary>
        public void Money(double top)
        {
            if (top == Top) return; Top = top; rand = top / High; double least = top / 6, size = Math.Pow(10, Math.Floor(Math.Log10(least))), k = least / size;
            Plane.StepY = (k <= 1 ? 1 : k <= 2 ? 2 : k <= 5 ? 5 : 10) * size / rand; words = top >= 9999 ? "thousand rand" : "rand"; Plane.NameY = words; Again();
        }
        void Again() { change = (change + 1) % 50; Plane.Window(0, Wide + change * 1e-7, 0, High); }   // the axes only look at the window to see if they must be drawn again
        string TimeText(double u) { double j = Math.Round(u / step) - offset; return j < 0 || j * each > last + 1e-9 || Math.Abs(u / step - Math.Round(u / step)) > 1e-3 || LastUnit != "" && step < 52 * Plane.Pixel && Math.Abs((j + 1) * each - last) < 1e-9 ? "" : Quest.Text.Num(j * each) + (LastUnit != "" && Math.Abs(j * each - last) < 1e-9 ? " " + LastUnit : ""); }
        /// <summary>Written after the last number, in place of a name at the end of the axis. On a phone, the number before it makes room.</summary>
        public string LastUnit = "";
        string MoneyText(double v) => Quest.Text.Num(v * rand / (Top >= 9999 ? 1000 : 1), 1);

        public double X(double time) => (time / each + offset) * step;
        public double Y(double rands) => rands / rand;
        public double Time(double u) => (u / step - offset) * each;
        public double Rands(double y) => y * rand;
        /// <summary>The width of one step of time on the plane.</summary>
        public double Step => step;
        /// <summary>A place in the scene, in front of the plane.</summary>
        public V3 At(double time, double rands, double forward = 0.5) => Plane.At(X(time), Y(rands)) + new V3(0, 0, -forward);

        /// <summary>Looks at the plane a little from the side, so that the stacks are solid.</summary>
        public void Look(double yaw = -9, double pitch = 7, double top = 70, double bottom = 62) { Plane.Fill(top, bottom, 34 + Math.Abs(yaw) * 0.9); scene.Yaw = yaw; scene.Pitch = pitch; scene.Distance *= 1.02; scene.Target += new V3(yaw * 0.04, 0, 0); }
        /// <summary>Puts a grip on the ground in front of the stacks, at this time.</summary>
        public void Front(Handle grip, double time, double forward = 1.15) => grip.At = At(time, 0, forward) + new V3(0, 0.12, 0);

        /// <summary>A round thickness for one coin, so that a stack of this many rands has coins that you can see.</summary>
        public double Coin(out double worth)
        {
            double least = 0.17 * rand, size = Math.Pow(10, Math.Floor(Math.Log10(least))), k = least / size;
            worth = (k <= 1 ? 1 : k <= 2 ? 2 : k <= 5 ? 5 : 10) * size; return worth / rand;
        }
    }
}
