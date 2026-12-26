using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// The track of a roller coaster is a cubic graph. The x-axis is the height of the platform. The learner moves the x-intercepts and
    /// a, until the track fits the given points. For the questions the numbers on the y-axis can stand for more (Scale).
    /// </summary>
    public class CubicCoaster : MathsActivity
    {
        const double UX = 1.1, UY = 0.45, Floor = 0.35; const string InkA = "F87171", InkR = "7DB4FF", Red = "DC2626", Blue = "1D4ED8", Down = "E11D48", Up = "0E9F6E", Good = "059669";
        static readonly double[] Fronts = { -2, -1, -0.5, -0.25, 0.25, 0.5, 1, 2 };
        class Round { public double A; public double[] Roots; public (double x, double y, string name)[] Points; public string Task; }
        Round[] rounds; int round; readonly HashSet<int> kept = new HashSet<int>();
        double[] c = new double[4]; int scale = 1; bool free, hide, held; double ride, wait; string key = "";
        LabSlider a, p, q, r, level; LabChoice look; Plane plane; Curve path, down, up; Outline line; Spot max, min, bend; Name nameDown, nameUp; readonly Spot[] marks = new Spot[4]; readonly Handle[] grips = new Handle[3]; Shape rails, ties, posts; Prop cart;

        public override string Id => "cubic-coaster";
        public override string Title => "Build a cubic roller coaster";
        public override string Topic => MathsTopic.Calculus;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Bend a track through given points. Find the `x`-intercepts, the turning points and the point of inflection of a cubic graph.";
        public override string[] Method => new[]
        {
            "Drag the three blue grips to where the track must cross the platform line, `y = 0`.",
            "Change `a` until the track goes through the other point. You can also calculate `a`.",
            "Look for the turning points and for the concavity. What happens to the gradient there?",
            "Record each track, and then answer the questions."
        };
        public override string Model => "A real roller coaster never follows one simple formula, and its cart gets pushed over the first hill. Part of our track runs below the platform, but not below the ground.";
        public override string[] DataSheet => new[] { "`y = a(x - x_1)(x - x_2)(x - x_3)`", "Turning points: `f'(x) = 0`", "Point of inflection: `f''(x) = 0`, and the concavity changes there", "Concave up: `f''(x) > 0`. Concave down: `f''(x) < 0`" };

        double F(double x) => ((c[0] * x + c[1]) * x + c[2]) * x + c[3]; double D(double x) => (3 * c[0] * x + 2 * c[1]) * x + c[2];
        double Bend => -c[1] / (3 * c[0]);
        /// <summary>The x-values of the turning points, from left to right, or none.</summary>
        double[] Turns { get { double d = c[1] * c[1] - 3 * c[0] * c[2]; if (d < 1e-9) return new double[0]; double w = Math.Sqrt(d) / Math.Abs(3 * c[0]); return new[] { Bend - w, Bend + w }; } }
        static double[] Expand(double a, double[] s) => new[] { a, -a * (s[0] + s[1] + s[2]), a * (s[0] * s[1] + s[0] * s[2] + s[1] * s[2]), -a * s[0] * s[1] * s[2] };

        /// <summary>A polynomial with decimals, written as a person would.</summary>
        static string Write(double[] k)
        {
            string s = ""; for (int i = 0; i < 4; i++) { double v = Math.Round(k[i], 3); if (v == 0) continue; int e = 3 - i; string of = e == 0 ? "" : e == 1 ? "x" : $"x^{e}", n = Math.Abs(v) == 1 && e > 0 ? "" : Num(Math.Abs(v), 3); s += (s == "" ? (v < 0 ? "-" : "") : v < 0 ? " - " : " + ") + n + of; }
            return s == "" ? "0" : s;
        }
        static string Factors(double[] roots, bool ink = false) => string.Join("", roots.OrderBy(v => v).GroupBy(v => v).Select(g => { string n = ink ? $"col({InkR} ; {Num(Math.Abs(g.Key))})" : Num(Math.Abs(g.Key)), f = g.Key == 0 ? "x" : $"(x {(g.Key > 0 ? "-" : "+")} {n})"; return g.Count() > 1 ? $"{f}^{g.Count()}" : f; }));
        static string Front(double a, bool ink = false) => (a < 0 ? "-" : "") + (Math.Abs(a) == 1 ? "" : ink ? $"col({InkA} ; {Num(Math.Abs(a))})" : Num(Math.Abs(a)));

        protected override void Build()
        {
            Scene.Room = "CalculusFair"; posts = Scene.Shape("94A3B8"); ties = Scene.Shape("7C5A3A"); rails = Scene.Shape("475569");
            plane = new Plane(Scene, -5, 5, -9, 9, UX, UY, new V3(0, 9 * UY + Floor, 0)) { BoardAlpha = 0.72, StepX = 1, StepY = 2, TextY = v => Text.Num(v * scale) };
            path = plane.Curve("0F172A", x => F(x) / scale); path.Pixels = 4; down = plane.Curve(Down, path.F); up = plane.Curve(Up, path.F); down.Pixels = up.Pixels = 6;
            line = plane.Line("7C3AED"); line.Dashed = true; max = plane.Spot(Red, 0, 0, "max", 90); min = plane.Spot(Red, 0, 0, "min", -90); bend = plane.Spot("7C3AED", 0, 0, "bend", 0); nameDown = plane.Name("concave down", 0, 0, 90, Down); nameUp = plane.Name("concave up", 0, 0, -90, Up);
            for (int i = 0; i < 4; i++) { marks[i] = plane.Spot("F59E0B", 0, 0, "A", new[] { 130, 60, 40, 200 }[i]); marks[i].Pixels = 8; }
            cart = Scene.Add("CalculusCart"); cart.Scale = 0.95;

            Func<bool> mine = () => !free;
            a = Slider("a", "`a` stretches the track", 0, Fronts.Length - 1, 1, 4, "", Moved); a.Format = v => Text.Num(Fronts[(int)v]); a.Visible = mine;
            p = Slider("p", "First `x`-intercept", -4.5, 4.5, 0.5, -3, "", Moved); q = Slider("q", "Second `x`-intercept", -4.5, 4.5, 0.5, 0, "", Moved); r = Slider("r", "Third `x`-intercept", -4.5, 4.5, 0.5, 3, "", Moved); p.Visible = q.Visible = r.Visible = mine;
            level = Slider("k", "Height of the line `y = k`", -36, 36, 1, 0, "", () => line.Visible = true); level.Visible = () => free && line.Visible;
            look = Choice("look", "Show", new[] { "Track", "Turning points", "Concavity" }, () => { if (!free) Message = look.Index == 1 ? "At a turning point the track is level: f′(x) = 0." : look.Index == 2 ? "The track changes from concave down to concave up, or the other way, at the point of inflection." : rounds[round].Task; }); look.Visible = mine;
            Button("next", "Next track", () => { round++; Ready(); }, true).Visible = () => !free && round < 2 && kept.Contains(round);
            Button("back", "Back to my track", Ready, true).Visible = () => free;
            int n = 0; foreach (var s in new[] { p, q, r }) { var one = s; grips[n] = plane.Grip("g" + n, "an x-intercept of the track", 0, 0, (x, y) => one.Set(Math.Max(-4.5, Math.Min(4.5, x))), 0.5, Blue); n++; }

            Formula = () => hide ? "`y = ?`" : free ? $"`f(x) = {Write(c)}`" : $"`y = {Front(Fronts[(int)a.Value], true)}{Factors(Roots, true)}`";
            Read("Without brackets", () => hide ? "?" : $"`y = {Write(c)}`"); Read("Turning points", () => hide || !free && look.Index == 0 || free && Turns.Any(x => Math.Abs(F(x) - Math.Round(F(x))) > 1e-6) ? "?" : Turns.Length == 0 ? (Math.Abs(D(Bend)) < 1e-9 ? $"none, but level at `x = {Num(Bend, 2)}`" : "none") : string.Join(" and ", Turns.Select(x => $"`{Point(x, F(x))}`")));
            Table.Columns = new[] { new Column("Track", "", 0), new Column("`a`"), new Column("`x`-intercepts"), new Column("Turning points") };
            MakeRounds(); Ready(); Ask();
        }

        double[] Roots => new[] { p.Value, q.Value, r.Value }.OrderBy(v => v).ToArray();
        void Moved() { if (free) return; c = Expand(Fronts[(int)a.Value], Roots); }

        /// <summary>Both turning points of a(x − x₁)(x − x₂)(x − x₃) are inside the picture, and not too flat.</summary>
        static bool Fits(double a, double[] s, double most)
        { var k = Expand(a, s); double b = -k[1] / (3 * k[0]), d = Math.Sqrt(Math.Max(0, k[1] * k[1] - 3 * k[0] * k[2])) / Math.Abs(3 * k[0]); double Y(double x) => a * (x - s[0]) * (x - s[1]) * (x - s[2]); return new[] { b - d, b + d }.All(x => Math.Abs(Y(x)) <= most) && Math.Abs(Y(b - d) - Y(b + d)) > 3; }

        void MakeRounds()
        {
            double A() => Fronts[Random.Next(Fronts.Length)]; double y0; Round one, two, three; string P(double x, double y) => $"`{Point(x, y)}`";
            while (true) { var s = new double[] { Random.Next(-4, 5), Random.Next(-4, 5), Random.Next(-4, 5) }.OrderBy(v => v).ToArray(); double k = A(); y0 = -k * s[0] * s[1] * s[2]; if (s.Distinct().Count() < 3 || s.Contains(0) || !Fits(k, s, 7.5) || Math.Abs(y0) > 8) continue; one = new Round { A = k, Roots = s, Points = new[] { (s[0], 0.0, "A"), (s[1], 0, "B"), (s[2], 0, "C"), (0, y0, "D") } }; break; }
            one.Task = "Track 1 of 3. It crosses the platform line at A, B and C. First move the grips. Then use D to find a.";
            while (true) { double t = Random.Next(-3, 4), u = Random.Next(-4, 5), k = A(); y0 = -k * t * t * u; if (t == 0 || u == 0 || t == u || !Fits(k, new[] { t, t, u }, 7.5) || Math.Abs(y0) > 8 || y0 == 0) continue; two = new Round { A = k, Roots = new[] { t, t, u }, Points = new[] { (t, 0.0, "A"), (u, 0, "B"), (0, y0, "C") } }; break; }
            two.Task = "Track 2 of 3. It only TOUCHES the platform line at A, and it crosses the line at B. Where must the three grips stand?";
            while (true) { double t = Random.Next(-3, 4), way = Random.Next(2) * 2 - 1, wide = Random.Next(2) == 0 ? 3 : 6, k = (wide == 3 ? 1 : 0.25) * (Random.Next(2) * 2 - 1), u = t + way * wide, m = t + way * wide * 2 / 3; if (Math.Abs(u) > 4.5 || t == 0) continue; three = new Round { A = k, Roots = new[] { t, t, u }, Points = new[] { (t, 0.0, "A"), (m, k * (m - t) * (m - t) * (m - u), "B") } }; break; }
            three.Task = "Track 3 of 3. A and B are its two turning points. A lies on the platform line. Move one grip at a time, and look at the turning points.";
            rounds = new[] { one, two, three }; foreach (var x in rounds) for (int i = 0; i < x.Points.Length; i++) x.Points[i].name = $"{x.Points[i].name}{P(x.Points[i].x, x.Points[i].y)}";
        }

        void Ready()
        {
            free = hide = held = false; scale = 1; line.Visible = false; look.Index = 0; var g = rounds[round]; Marks(g.Points);
            if (!kept.Contains(round)) { a.Value = g.A == 0.25 ? 5 : 4; p.Value = -4; q.Value = 0; r.Value = 4; Message = g.Task; } else Message = "This track is recorded already."; Moved(); Start();
        }
        void Marks((double x, double y, string name)[] points) { for (int i = 0; i < 4; i++) { marks[i].Visible = i < points.Length; if (i < points.Length) { marks[i].To(points[i].x, points[i].y / scale); marks[i].Name.Text = points[i].name; } } }
        void Start() { ride = -5; wait = 0; }

        bool Solved => !free && Math.Abs(Fronts[(int)a.Value] - rounds[round].A) < 1e-9 && Roots.SequenceEqual(rounds[round].Roots.OrderBy(v => v));
        bool was;

        protected override void Tick(double dt)
        {
            plane.Scaled(2, scale); plane.Fill(78, 64); double Y(double x) => F(x) / scale; bool In(double y) => Math.Abs(y) <= 9.001;
            string now = string.Join(" ", c) + scale; if (now != key) { key = now; Track(Y); }
            bool curved = look.Index == 2 && !free || held; path.Visible = !curved; down.Visible = up.Visible = curved; double b = Bend; bool first = c[0] > 0; (first ? down : up).From = -5; (first ? down : up).To = b; (first ? up : down).From = b; (first ? up : down).To = 5;
            bend.Visible = curved && In(Y(b)); bend.To(b, Y(b)); bend.Name.Text = free ? "" : $"`{Point(b, F(b))}`"; var t = Turns; double left = t.Length > 0 ? t[0] : b - 1.5, right = t.Length > 0 ? t[1] : b + 1.5;
            nameDown.Visible = nameUp.Visible = curved && t.Length > 0; if (curved) { double dx = first ? left : right, ux = first ? right : left; nameDown.To(dx, Math.Min(8, Math.Max(-8, Y(dx)))); nameUp.To(ux, Math.Min(8, Math.Max(-8, Y(ux)))); }
            bool turning = look.Index == 1 && !free && t.Length > 0; max.Visible = min.Visible = turning; if (turning) { double hi = first ? left : right, lo = first ? right : left; max.To(hi, Y(hi)); min.To(lo, Y(lo)); max.Name.Text = $"max `{Point(hi, F(hi))}`"; min.Name.Text = $"min `{Point(lo, F(lo))}`"; }
            var sliders = new[] { p, q, r }; for (int i = 0; i < 3; i++) { grips[i].Visible = !free; plane.Put(grips[i], sliders[i].Value, 0); if (sliders.Take(i).Count(s => s.Value == sliders[i].Value) is int same && same > 0) grips[i].At += new V3(0, -20 * Scene.Pixel * same, 0); }
            if (!free) for (int i = 0; i < rounds[round].Points.Length; i++) { var (x, y, _) = rounds[round].Points[i]; bool on = Math.Abs(F(x) - y) < 1e-6 && (round == 0 || i != 0 || Math.Abs(D(x)) < 1e-6) && (round < 2 || Math.Abs(D(x)) < 1e-6); marks[i].Colour = on ? Good : "F59E0B"; }
            if (line.Visible) line.To((-5, level.Value / scale), (5, level.Value / scale));
            bool ok = Solved; if (ok && !was && !kept.Contains(round)) { Message = "The track fits. Record it, and look for the turning points."; Start(); } was = ok;
            // The cart rolls fast where the track is low, and it waits a moment before the next ride.
            if (wait > 0) { wait -= dt; if (wait <= 0) ride = -5; }
            else { double m = D(ride) / scale * UY / UX, v = 1.6 + Math.Sqrt(Math.Max(0, (9 - Y(ride)) * UY) * 1.4); ride += v * dt / Math.Sqrt(1 + m * m) / UX; if (ride > 5) wait = 0.8; }
            double at = Math.Min(5, ride), slope = D(at) / scale * UY / UX, turn = Math.Atan(slope); cart.Visible = wait <= 0 && In(Y(at)); var o = plane.At(at, Math.Max(-9, Math.Min(9, Y(at)))); cart.At = new V3(o.X, o.Y, 0.45); cart.Turn = new V3(0, 0, turn * 180 / Math.PI);
        }

        /// <summary>Rails, sleepers and posts for the part of the track that is inside the picture.</summary>
        void Track(Func<double, double> y)
        {
            var parts = new List<IList<V3>>(); var wood = new List<(V3, V3)>(); var steel = new List<(V3, V3)>(); List<V3> run = null;
            for (int i = 0; i <= 200; i++)
            {
                double x = -5 + i * 0.05, v = y(x); if (Math.Abs(v) > 9) { run = null; continue; }
                var o = plane.At(x, v); if (run == null) parts.Add(run = new List<V3>()); run.Add(new V3(o.X, o.Y - 0.05, 0));
                if (i % 4 == 0) wood.Add((new V3(o.X - 0.05, o.Y - 0.13, 0.12), new V3(o.X + 0.05, o.Y - 0.07, 0.78)));
                if (i % 20 == 0) foreach (double z in new[] { 0.2, 0.7 }) steel.Add((new V3(o.X - 0.045, 0, z - 0.045), new V3(o.X + 0.045, o.Y - 0.1, z + 0.045)));
            }
            rails.Tubes(parts.Where(l => l.Count > 1).SelectMany(l => new[] { 0.2, 0.7 }.Select(z => (IList<V3>)l.Select(v => new V3(v.X, v.Y, z)).ToList())), 0.05, 6); ties.Boxes(wood); posts.Boxes(steel);
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to your track first."; return null; }
            if (!Solved) { Message = round == 2 ? "The two turning points are not at A and B yet." : "The track does not fit all the points yet. An amber point is still missed."; return null; }
            if (!kept.Add(round)) { Message = "This track is recorded already."; return null; }
            Message = round < 2 ? "Recorded. Press Next track." : "All three tracks are done. Go to the questions.";
            return new Cell[] { round + 1, Fronts[(int)a.Value], string.Join(" ; ", Roots.Distinct().Select(v => Text.Num(v))), string.Join(" ", Turns.Select(x => $"`{Point(x, F(x))}`")) };
        }

        // ---- the questions
        Action Look(double[] k, int times, string say, bool blind = true, (double, double, string)[] points = null, bool colours = false, bool withLine = false) => () =>
        { free = true; hide = blind; held = colours; c = k; scale = times; line.Visible = withLine; if (withLine) { level.Min = -9 * times; level.Max = 9 * times; level.Value = Math.Round(c[3]); } Marks(points ?? new (double, double, string)[0]); Start(); Message = say; };

        void Ask()
        {
            // f′(x) = 3(x − s)(x − t), with whole numbers everywhere.
            int s, t, b, m, d; double[] f; double Y(int x) => x * x * x + b * x * x + m * x + d;
            do { s = Random.Next(-3, 3); t = s + 2 * (1 + Random.Next(2)); b = -3 * (s + t) / 2; m = 3 * s * t; d = Random.Next(-9, 10); } while (b == 0 || d == 0 || t > 4 || Math.Max(Math.Abs(Y(s)), Math.Abs(Y(t))) > 34);
            f = new double[] { 1, b, m, d }; int times = new[] { 1, 2, 4 }.First(k => Math.Max(Math.Abs(Y(s)), Math.Abs(Y(t))) <= 8.6 * k); string text = Poly("x", 1, b, m, d); int hi = (int)Y(s), lo = (int)Y(t); var middle = new Fraction(-b, 3); Question bendAt;
            Questions.Add(new Question
            {
                Concept = "Local minimum", Marks = 3, Level = 2, Ask = $"Given `f(x) = {text}`. Calculate the coordinates of the local MINIMUM turning point.",
                Reply = Reply.Point(t, lo),
                Slips = { new Slip { Code = "maximum-for-minimum", Typed = () => Point(s, hi), Help = "That is a turning point, but it is the local maximum. Calculate the other `y`-value too, and compare." }, new Slip { Code = "derivative-as-y", Typed = () => lo == 0 ? Point(t, 1) : Point(t, 0), Help = "Your `x` is right. Substitute it into `f(x)`, not into `f'(x)`, to find `y`." } },
                Working = () => new[] { $"`f'(x) = {Poly("x", 3, 2 * b, m)} = 0`", $"`{Factor("x", s)}{Factor("x", t)} = 0`, so `x = {s}` or `x = {t}`", $"`f({s}) = {hi}` and `f({t}) = {lo}`", $"The local minimum is `{Point(t, lo)}`" },
                Show = Look(f, times, "This is the shape of the graph. How steep is the track at a turning point?"), Prove = Look(f, times, "The ring stands on the local minimum.", false, new[] { ((double)t, (double)lo, $"`{Point(t, lo)}`") })
            });
            Questions.Add(bendAt = new Question
            {
                Concept = "Point of inflection", Marks = 2, Level = 2, Ask = "Calculate the `x`-coordinate of the point of inflection of the same `f`.",
                Reply = Reply.Exact(middle), Slips = { new Slip { Code = "sign-of-inflection", Typed = () => (-middle == middle ? middle + 1 : -middle).ToString(), Help = "Solve `f''(x) = 0` again, and watch the sign." }, new Slip { Code = "forgot-half", Typed = () => $"{(new Fraction(-2 * b, 3))}", Help = "The derivative of `3x^2` is `6x`." } },
                Working = () => new[] { $"`f''(x) = {Poly("x", 6, 2 * b)} = 0`", $"`x = {middle}`" },
                Show = Look(f, times, "Where does the track change from bending down to bending up?"), Prove = Look(f, times, "Here the colour changes. It is halfway between the two turning points.", false, new[] { (middle.Value, Expand0(f, middle.Value), $"`x = {middle}`") }, true)
            });
            Questions.Add(new Question
            {
                Concept = "Where a graph is concave up", Marks = 2, Level = 3, Ask = "For which values of `x` is this `f` concave up?",
                Reply = Reply.Interval($"x > {middle}"), Slips = { new Slip { Code = "concave-down", Typed = () => $"x < {middle}", Help = "Concave up means that `f''(x) > 0`: the graph holds water, like a cup." }, new Slip { Code = "increasing-for-concave", Typed = () => $"x < {s} or x > {t}", Help = "There `f` is increasing. Concavity is about `f''(x)` and not about `f'(x)`." } },
                Follow = () => bendAt.Closed && bendAt.Got == 0 && Expr.Real(bendAt.TypedValue) ? Reply.Interval($"x > {Num(bendAt.TypedValue, 6)}") : null,
                Working = () => new[] { $"`f''(x) > 0`", $"`{Poly("x", 6, 2 * b)} > 0`", $"`x > {middle}`" },
                Show = Look(f, times, "Which part of the track can hold water, like a cup?"), Prove = Look(f, times, "The green part is concave up.", false, null, true)
            });

            double k4; int[] g; do { k4 = new double[] { -2, -1, 1, 2, -0.5, 0.5 }[Random.Next(6)]; g = new[] { Random.Next(-4, 5), Random.Next(-4, 5), Random.Next(-4, 5) }.OrderBy(v => v).ToArray(); } while (g.Distinct().Count() < 3 || g.Contains(0) || !Fits(k4, g.Select(v => (double)v).ToArray(), 17) || rounds[0].Roots.SequenceEqual(g.Select(v => (double)v)) || (k4 * g[0] * g[1] * g[2]) % 1 != 0 || Math.Abs(k4 * g[0] * g[1] * g[2]) > 17);
            var roots4 = g.Select(v => (double)v).ToArray(); double cut = -k4 * g[0] * g[1] * g[2]; string right4 = $"y = {Front(k4)}{Factors(roots4)}";
            var points4 = roots4.Select((x, i) => (x, 0.0, $"{"ABC"[i]}`{Point(x, 0)}`")).Append((0.0, cut, $"D`{Point(0, cut)}`")).ToArray(); int times4 = Fits(k4, roots4, 8.6) && Math.Abs(cut) <= 8.6 ? 1 : 2;
            Questions.Add(new Question
            {
                Concept = "Equation of a cubic graph", Marks = 4, Level = 3, Ask = $"A cubic graph cuts the `x`-axis at `{Point(g[0], 0)}`, `{Point(g[1], 0)}` and `{Point(g[2], 0)}`, and the `y`-axis at `{Point(0, cut)}`. Determine its equation.",
                Reply = Reply.Equation(right4),
                Slips = { new Slip { Code = k4 == 1 ? "sign-of-a" : "forgot-a", Typed = () => $"y = {(k4 == 1 ? "-" : "")}{Factors(roots4)}", Help = "Your `x`-intercepts are right. Now substitute the `y`-intercept to find `a`." }, new Slip { Code = "signs-of-roots", Typed = () => $"y = {Front(k4)}{Factors(roots4.Select(v => -v).ToArray())}", Help = "Each bracket must be 0 at its own `x`-intercept." } },
                Working = () => new[] { $"`y = a{Factors(roots4)}`", $"Substitute `{Point(0, cut)}`: `{Num(cut)} = a({Num(-g[0])})({Num(-g[1])})({Num(-g[2])}) = {Num(-g[0] * g[1] * g[2])}a`", $"`a = {Num(k4)}`", $"`{right4}`" },
                Show = Look(Expand(k4, roots4), times4, "The four points are given. Which three points give the brackets?", true, points4), Prove = Look(Expand(k4, roots4), times4, "This is your equation without brackets.", false, points4)
            });
            Questions.Add(new Question
            {
                Concept = "Values of k for three roots", Marks = 2, Level = 3, Uses = new[] { "k" }, Ask = $"Use `f(x) = {text}` again. For which values of `k` does `f(x) = k` have three different real roots?",
                Reply = Reply.Interval($"{lo} < k < {hi}"), Slips = { new Slip { Code = "end-points-included", Typed = () => $"{lo} <= k <= {hi}", Help = "Your numbers are right. How many different roots are there when the line touches a turning point?" }, new Slip { Code = "used-x-values", Typed = () => $"{s} < k < {t}", Help = "Those are the `x`-values of the turning points. The line `y = k` is a height, so you need the `y`-values." } },
                Working = () => new[] { $"The roots are where the line `y = k` cuts the graph.", $"The turning points are `{Point(s, hi)}` and `{Point(t, lo)}`.", $"The line must lie between them: `{lo} < k < {hi}`" },
                Show = Look(f, times, "Move the line up and down with the slider. Count how often it cuts the graph.", true, null, false, true), Prove = Look(f, times, "Between the two turning points the line cuts the graph three times.", false, new[] { ((double)s, (double)hi, $"`{Point(s, hi)}`"), (t, lo, $"`{Point(t, lo)}`") }, false, true)
            });
            Level(); int u = 1 + Random.Next(4);
            Questions.Add(new Question
            {
                Concept = "A graph that touches the axis", Marks = 1, Level = 1, Ask = $"A cubic graph touches the `x`-axis at `x = {u}` and turns back. It cuts the axis at one other place. Which factor must its equation have?",
                Options = new[] { $"`(x - {u})^2`", $"`(x - {u})`, only once", $"`(x + {u})^2`", $"`(x - {u})^3`" }, Why = $"Two of the three `x`-intercepts are the same: `x = {u}` counts twice. So `{u}` is a root of `f'(x) = 0` too.",
                Slips = { new Slip { Option = 1, Code = "single-root", Help = "With this factor only once, the graph would cut the axis there." }, new Slip { Option = 3, Code = "triple-root", Help = "Then there would be no other `x`-intercept." } },
                Show = Look(Expand(0.5, new double[] { 2, 2, -2 }), 1, "This track also touches the line at one place. Think of track 2.")
            });
        }
        void Level()
        {
            int z = 1 + Random.Next(3), up = 1 + Random.Next(5); var k = Expand(1, new double[] { z, z, z }); k[3] += up; string of = $"(x - {z})^3 + {up}";
            Questions.Add(new Question
            {
                Concept = "A level point of inflection", Marks = 2, Level = 3, Ask = $"For `g(x) = {of}`, `g'(x) = 3(x - {z})^2` and `g''(x) = 6(x - {z})`. What does the graph have at `x = {z}`?",
                Options = new[] { "A point of inflection where the tangent is horizontal", "A local maximum, because the gradient is 0 there", "A local minimum, because the gradient is 0 there", "Nothing special, because the graph only goes up" },
                Why = $"`g'({z}) = 0`, so the tangent is horizontal. But `g'(x)` is positive on both sides, so the graph does not turn. `g''(x)` changes its sign at `x = {z}`, so it is a point of inflection.",
                Slips = { new Slip { Option = 1, Code = "stationary-is-turning", Help = $"A graph turns only if `g'(x)` changes its sign. Is `(x - {z})^2` ever negative?" }, new Slip { Option = 2, Code = "stationary-is-turning", Help = $"A graph turns only if `g'(x)` changes its sign. Is `(x - {z})^2` ever negative?" } },
                Show = Look(k, 1, "Follow the cart. Does the track turn back at the level place?"), Prove = Look(k, 1, "The track is level here, and the concavity changes. But it goes up on both sides.", false, new[] { ((double)z, (double)up, $"`{Point(z, up)}`") }, true)
            });
        }
        static double Expand0(double[] k, double x) => ((k[0] * x + k[1]) * x + k[2]) * x + k[3];
    }
}
