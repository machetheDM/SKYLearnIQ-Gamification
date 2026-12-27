using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// Two wheels with a belt in a shop window. The small wheel turns twice as far as the big one, and each wheel has a lamp. The lamps have the same
    /// height again and again: the general solution of an equation with x and 2x. The graphs of the two heights show it after a question is answered.
    /// </summary>
    public class BeltWheels : MathsProblem
    {
        const double Wheel = 2.2, Mid = 3.1, Far = 4, High = 24, Wide = 7.6 / 1080; const string A1 = "DC2626", B1 = "1D4ED8"; static readonly string[] Families = { "7C3AED", "047857", "B45309" };
        /// <summary>Where the lamps are. The height of A is D sin(x + Beta), and the height of B is C + Q sin(2x + Gamma).</summary>
        class Place { public double D, Beta, C, Q, Gamma; public string TextA, TextB, Asked; public (double start, double step)[] All; public Question Of; public double Unit => Wheel / 1.08 / Math.Max(D, 2 * Q); public double HighA(double x) => D * Sin(x + Beta); public double HighB(double x) => C + Q * Sin(2 * x + Gamma); }
        readonly Place[] places = new Place[3]; Place Design => places[set.Index];

        Plane plane, graph; Prop big, small; Outline belt, level, armA, armB, startA, startB, arcA, arcB, legA, legB, acrossA, acrossB; Spot lampA, lampB, dotA, dotB; Name nameO, nameM, nameX, name2, nameA, nameB, graphA, graphB; Curve waveA, waveB; readonly Spot[] same = new Spot[16];
        LabSlider turn; LabChoice set, view; double shown; Question general;

        public override string Id => "exam-trig-general-solution";
        public override string Title => "Two lamps in the shop window";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "Two lamps turn on two wheels, and one wheel turns twice as fast. Find all the angles at which the lamps have the same height.";
        public override string[] Problem => new[]
        {
            "A toy maker in Soweto builds a moving display for a shop window. A belt goes around a big wheel with middle O and a small wheel with middle M. The big wheel is twice as wide as the small one. So when the big wheel turns through an angle `x`, the small wheel turns through `2x`, in the same direction.",
            "Lamp A is on the big wheel, and lamp B is on the small wheel. A height is measured in decimetres from the level of O, and it is negative below that level.",
            "`x` can be any angle: more than one full turn, or negative when the wheels turn clockwise.",
            "The toy maker tries three designs, with the lamps and the middle M in other places. Questions 1.1, 1.2 and 1.3 are each about one design.",
            "Round angles to TWO decimal places where necessary."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 6.2", "NSC May/June 2025 P2, question 6.2", "NSC November 2024 P2, question 6.2", "NSC November 2023 P2, question 5.3", "NSC November 2022 P2, question 5.3", "NSC May/June 2022 P2, question 5.2" };
        public override string Model => "A real belt can slip a little, and then the small wheel doesn't turn exactly twice as far. Here it never slips. The drawing of each design has its own scale.";
        public override string[] DataSheet => new[] { "`sin 2x = 2sin x * cos x`", "`cos 2x = 1 - 2sin^2 x = 2cos^2 x - 1`", "`sin(A + B) = sin A * cos B + cos A * sin B`", "`sin(A - B) = sin A * cos B - cos A * sin B`", "`cos(A + B) = cos A * cos B - sin A * sin B`", "`cos(A - B) = cos A * cos B + sin A * sin B`" };

        protected override void Build()
        {
            Scene.Room = "TrigonometryShopWindow"; big = Scene.Add("TrigonometryBeltWheel", 0, Mid, 0.35); small = Scene.Add("TrigonometryBeltWheelSmall", Far, Mid, 0.35);
            plane = new Plane(Scene, -2.45, 5.85, -2.45, 2.65, 1, 1, new V3(0, Mid, 0)) { Board = null, Grid = false, Axes = false };
            belt = plane.Polygon("475569", null); belt.Pixels = 5; level = plane.Line(Grey, (-2.45, 0), (5.85, 0)); level.Pixels = 1.5;
            startA = plane.Line(Grey); startB = plane.Line(Grey); startA.Dashed = startB.Dashed = true; startA.Pixels = startB.Pixels = 2; arcA = plane.Line(Ink); arcB = plane.Line(Ink); arcA.Pixels = arcB.Pixels = 2.5;
            acrossA = plane.Line(A1); acrossB = plane.Line(B1); acrossA.Dashed = acrossB.Dashed = true; acrossA.Pixels = acrossB.Pixels = 2; legA = plane.Line(A1); legB = plane.Line(B1); legA.Pixels = legB.Pixels = 5; armA = plane.Line(Grey); armB = plane.Line(Grey); armA.Pixels = armB.Pixels = 3;
            lampA = plane.Spot(A1, 0, 0, "A"); lampB = plane.Spot(B1, 0, 0, "B"); lampA.Pixels = lampB.Pixels = 9; nameO = plane.Name("O", 0, 0, 250); nameM = plane.Name("M", Far, 0, 290); nameX = plane.Name("`x`", 0, 0); name2 = plane.Name("`2x`", 0, 0);
            nameA = plane.Name("", 0, 0, 180, A1); nameB = plane.Name("", 0, 0, 0, B1);

            // The graphs hang far above the wheels, where the camera goes only when a question is done.
            graph = new Plane(Scene, -360, 720, -2.3, 2.5, Wide, 1, new V3(0, High, 0)) { StepX = 90, StepY = 1, TextX = v => $"{Num(v)}°", NameY = "" };
            waveA = graph.Curve(A1, v => Design.HighA(v) * Design.Unit); waveB = graph.Curve(B1, v => Design.HighB(v) * Design.Unit); for (int i = 0; i < 16; i++) { same[i] = graph.Spot(Grey, 0, 0, i < 4 ? "`x`" : "", 90); same[i].Pixels = 6; }
            dotA = graph.Spot(A1, 0, 0); dotB = graph.Spot(B1, 0, 0); dotA.Pixels = dotB.Pixels = 5; graphA = graph.Name("", 0, 0, 90, A1); graphB = graph.Name("", 0, 0, 270, B1);

            Fall(); Shift(); Split();
            set = Choice("set", "The lamps are as in question", new[] { "1.1", "1.2", "1.3" }, () => { if (!Design.Of.Closed) view.Index = 0; }); view = Choice("view", "Look at", new[] { "The wheels", "The graphs of the heights" }); view.Visible = () => Design.Of.Closed;
            turn = Slider("turn", "Turn the big wheel: `x`", -360, 720, 10, Open(Design), "°"); shown = turn.Value;
            string Told(double v) => Design.Of.Closed ? Num(v, 2) : "?"; Read("`x`", () => $"`{Num(turn.Value, 2)}°`"); Read("Height of A", () => Told(Design.HighA(turn.Value))); Read("Height of B", () => Told(Design.HighB(turn.Value)));
            Formula = () => $"`col(F87171 ; {(Design.Of.Closed ? Design.TextA : Design.Asked ?? Design.TextA)}) = col(7DB4FF ; {Design.TextB})`"; Message = "Read the problem. Turn the wheels, and watch the dashed lines: they show the heights of the lamps.";
        }

        /// <summary>An angle, in tens, at which the two heights are far apart, so that Show doesn't give an answer away.</summary>
        static double Open(Place p) => new[] { 20.0, 30, 40, 50, 60, 70 }.OrderByDescending(t => Math.Min(0.5 * p.D, Math.Abs(p.HighA(t) - p.HighB(t)))).First();
        Action Look(string say, int design, double at, bool graphs = false) => () => { set.Index = design; view.Index = graphs ? 1 : 0; turn.Value = double.IsNaN(at) ? Open(Design) : at; if (graphs) shown = at; Message = say; };

        protected override void Pose(double dt)
        {
            var p = Design; double z = p.Unit; shown += (turn.Value - shown) * Math.Min(1, dt * 5); if (Math.Abs(shown - turn.Value) < 0.2) shown = turn.Value; double x = shown, m = p.C * z;
            if (view.Index == 1 && p.Of.Closed) graph.Fill(74, 66, 20); else plane.Fill(66, 62, 8);
            big["Wheel"].Turn = new V3(0, 0, x + p.Beta); small["Wheel"].Turn = new V3(0, 0, 2 * x + p.Gamma); small.At = new V3(Far, Mid + m, 0.35); belt.Points = Belt(m);
            double ax = p.D * z * Cos(x + p.Beta), ay = p.HighA(x) * z, bx = Far + p.Q * z * Cos(2 * x + p.Gamma), by = p.HighB(x) * z; lampA.To(ax, ay); lampB.To(bx, by); lampA.Name.Side = x + p.Beta; lampB.Name.Side = 2 * x + p.Gamma;
            armA.To((0, 0), (ax, ay)); armB.To((Far, m), (bx, by)); legA.To((ax, 0), (ax, ay)); legB.To((bx, 0), (bx, by)); acrossA.To((-2.45, ay), (5.85, ay)); acrossB.To((-2.45, by), (5.85, by)); bool level = Math.Abs(ay - by) < 1e-4; acrossA.Colour = level ? "047857" : A1; acrossB.Visible = !level;
            startA.To((0, 0), (1.9 * Cos(p.Beta), 1.9 * Sin(p.Beta))); startB.To((Far, m), (Far + 0.95 * Cos(p.Gamma), m + 0.95 * Sin(p.Gamma)));
            void Arc(Outline arc, Name name, double cx, double cy, double r, double from, double by1) { double to = Math.Max(-360, Math.Min(360, by1)); arc.Points = Plane.Round(cx, cy, r, from, from + (to == 0 ? 0.01 : to)); arc.Visible = name.Visible = Math.Abs(by1) > 4; double mid = from + to / 2; name.To(cx + r * Cos(mid), cy + r * Sin(mid)); name.Side = mid; }
            Arc(arcA, nameX, 0, 0, 0.62, p.Beta, x); Arc(arcB, name2, Far, m, 0.42, p.Gamma, 2 * x); nameM.To(Far, m);
            nameA.Text = $"`{p.TextA}`"; nameA.To(ax, ay / 2); nameA.Side = ax > 0 ? 0 : 180; nameA.Visible = Math.Abs(ay) > 0.2 && (p.Of.Closed || p.Asked == null); nameB.Text = $"`{p.TextB}`"; nameB.To(bx, by / 2); nameB.Side = bx > Far ? 0 : 180; nameB.Visible = Math.Abs(by) > 0.2;
            dotA.To(x, ay); dotB.To(x, by); graphA.Text = nameA.Text; graphB.Text = nameB.Text; Tell(graphA, p.HighA, 1); Tell(graphB, p.HighB, -1); graph.StepY = p.Unit * (p.D > 6 ? 5 : 1); graph.TextY = v => Num(v / p.Unit, 1);
            var spots = Spots(p).OrderBy(s => s.k == 0 ? 0 : 1).ToArray(); for (int i = 0; i < 16; i++) { var s = same[i]; s.Visible = i < spots.Length; if (!s.Visible) { if (s.Name != null) s.Name.Visible = false; continue; } s.To(spots[i].at, p.HighA(spots[i].at) * z); s.Colour = Families[spots[i].family]; if (s.Name != null) { s.Name.Visible = spots[i].k == 0; s.Name.Text = $"`{Num(spots[i].at, 2)}°`"; s.Name.Colour = s.Colour; s.Name.Side = s.Y > 0 ? 90 : 270; } }
            void Tell(Name n, Func<double, double> f, int sign) { double best = 360; for (double t = 370; t < 700; t += 10) if (sign * (p.HighA(t) - p.HighB(t)) > sign * (p.HighA(best) - p.HighB(best))) best = t; n.To(best, f(best) * z); n.Side = sign * 90; }
        }

        /// <summary>Every place on the graphs where the lamps have the same height. k is 0 for the first angle of each family.</summary>
        static IEnumerable<(double at, int family, int k)> Spots(Place p)
        { for (int f = 0; f < p.All.Length; f++) for (int k = -12; k <= 12; k++) { double at = p.All[f].start + k * p.All[f].step; if (at >= -360 && at <= 720) yield return (at, f, k); } }

        static (double x, double y)[] Belt(double m)
        {
            double r1 = Wheel + 0.03, r2 = Wheel / 2 + 0.03, d = Math.Sqrt(Far * Far + m * m), tilt = Math.Atan2(m, Far) * 180 / Math.PI, open = Math.Acos((r1 - r2) / d) * 180 / Math.PI;
            return Plane.Round(0, 0, r1, tilt + open, tilt + 360 - open).Concat(Plane.Round(Far, m, r2, tilt - open, tilt + open)).ToArray();
        }

        static readonly string[] Keys = { "x", "=", "°", "k", "·", "or", "−", "±", "∈", "ℤ" };
        static string Deg(double v) => Math.Abs(v - Math.Round(v)) < 1e-9 ? $"{Math.Round(v)}°" : $"{Fixed(v, 2)}°";
        static string Family(double start, int step) => $"x = {Deg(start)} + k*{step}°";
        static string Family(int start, string step) => $"x = {start}° + k*{step}°";
        static string Lines(string model) => string.Join(" or ", model.Split(new[] { " or " }, StringSplitOptions.None).Select(s => $"`{s}`")) + ", `k elem ZZ`";
        static double Arc(double v, bool sine) { double t = (sine ? Math.Asin(v) : Math.Acos(v)) * 180 / Math.PI; return Math.Abs(t - Math.Round(t)) < 1e-9 ? Math.Round(t) : t; }

        // ---- 1.1: a quadratic in sin x or cos x, of which one factor has no solution
        void Fall()
        {
            var (d, c, q, p, a, r, t) = new[] { (3, 1, 1, 2, 1, 1, 2), (8, 5, 3, 3, 2, 1, 2), (10, 1, 3, 3, 1, 1, 2), (4, 1, 2, 2, 1, 2, 3) }[Random.Next(4)]; bool sine = Random.Next(2) == 0;     // (p sin x - a)(r sin x + t) = 0, or with cos (p cos x + a)(r cos x - t) = 0
            string f = sine ? "sin" : "cos", many = q == 1 ? "" : $"{q}", minus = sine ? "-" : "+", plus = sine ? "+" : "-", one = r == 1 ? "" : $"{r}"; Fraction root = new Fraction(sine ? a : -a, p), none = new Fraction(sine ? -t : t, r);
            string textA = $"{d}{f} x", textB = sine ? $"{c} + {many}cos 2x" : $"{many}cos 2x - {c}", factors = $"({p}{f} x {minus} {a})({one}{f} x {plus} {t})", form = sine ? "1 - 2sin^2 x" : "2cos^2 x - 1", bad = sine ? "2sin^2 x - 1" : "1 - 2cos^2 x";
            string Second(string of) => $"{textA} = {(sine ? $"{c} + " : "")}{(q == 1 ? of : $"{q}({of})")}{(sine ? "" : $" - {c}")}"; int mid = p * t - a * r; string quad = $"{p * r}{f}^2 x {plus} {mid}{f} x - {a * t} = 0", wrong = $"{p * r}{f}^2 x {minus} {mid}{f} x - {a * t} = 0";
            double s1 = Arc(root.Value, sine), s2 = sine ? 180 - s1 : -s1, near = Arc((double)a / p, sine); string model = $"{Family(s1, 360)} or {Family(s2, 360)}"; places[0] = new Place { D = d, Beta = sine ? 0 : 90, C = sine ? c : -c, Q = q, Gamma = 90, TextA = textA, TextB = textB, All = new[] { (s1, 360.0), (s2, 360.0) } };
            Questions.Add(new Question
            {
                Number = "1.1.1", Concept = "Write the equation with one ratio", Marks = 3, Level = 2, Ask = $"In the first design, the height of A is `{textA}` and the height of B is `{textB}`. The lamps have the same height when `{textA} = {textB}`. Show that this equation can be written as `{factors} = 0`. Put the lines in order, and leave out the two wrong lines.",
                Steps = new Steps { Lines = new[] { $"`{textA} = {textB}`", $"`{Second(form)}`", $"`{quad}`", $"`{factors} = 0`" }, Extra = new[] { $"`{Second(bad)}`", $"`{wrong}`" } },
                Why = $"Choose the form of `cos 2x` that has only `{f} x` in it. Then you have a quadratic equation in `{f} x`.{(q == 3 ? " Divide every term by 2." : "")}", Show = Look("The red and the blue dashed lines show the heights. The lamps have the same height when the two lines come together.", 0, double.NaN)
            });
            Questions.Add(general = new Question
            {
                Number = "1.1.2", Concept = "General solution of a quadratic equation", Marks = 4, Level = 2, Ask = $"Hence, determine the general solution of `{textA} = {textB}`.", Reply = Reply.General(model).With(Keys),
                Slips =
                {
                    new Slip { Code = "sign-lost", Typed = () => sine ? $"{Family(-s1, 360)} or {Family(180 + s1, 360)}" : $"{Family(near, 360)} or {Family(-near, 360)}", Help = $"Is `{f} x` positive or negative? In which quadrants does it have that sign?" },
                    new Slip { Code = "wrong-quadrant", Typed = () => sine ? $"{Family(s1, 360)} or {Family(-s1, 360)}" : $"{Family(s1, 360)} or {Family(180 - s1, 360)}", Help = $"The first angle is right. In which other quadrant does `{f} x` have the same sign?" }
                },
                Working = () => new[] { $"`{f} x = {root}` or `{f} x = {none}`", $"`{f} x = {none}` has no solution, because `-1 <= {f} x <= 1`", $"`{f} x = {root}`: the reference angle is {Deg(near)}", Lines(model) },
                Show = Look($"Lamp A comes back to the same height twice in every full turn. Which factor can be 0? Remember that `{f} x` is never more than 1 or less than `-1`.", 0, double.NaN),
                Prove = Look("Each colour is one part of the general solution. The dots of one colour are 360° apart, for every whole number `k`, also a negative one.", 0, s1, true)
            }); places[0].Of = general;
        }

        // ---- 1.2: a compound angle and a co-function
        void Shift()
        {
            int[] sizes = { 12, 15, 18, 21, 24, 27, 33, 36, 39, 42, 51, 54, 57 }; bool sine, add; int al, lo, hi; List<int> inside; double b, g; int first, second;
            do
            {
                al = sizes[Random.Next(sizes.Length)]; sine = Random.Next(2) == 0; add = Random.Next(2) == 0; (lo, hi) = new[] { (-90, 180), (-180, 90), (0, 270), (-90, 270) }[Random.Next(4)]; b = (sine ? 0 : 90) + (add ? al : -al); g = sine ? 90 : 0;
                first = (int)Math.Round((180 - b - g) / 3); second = (int)Math.Round(b - g); if (sine) second = -((int)(90 - b)); inside = Enumerable.Range(-6, 13).SelectMany(k => new[] { first + 120 * k, second + 360 * k }).Where(v => v >= lo && v <= hi).Distinct().OrderBy(v => v).ToList();
            } while (inside.Count != 3 || inside.Any(v => Math.Min(v - lo, hi - v) < 4) || (first - second) % 120 == 0);
            string s = add ? "+" : "-", f = sine ? "sin" : "cos", inner = $"x {s} {al}°", textA = sine ? $"sin x cos {al}° {s} cos x sin {al}°" : $"cos x cos {al}° {(add ? "-" : "+")} sin x sin {al}°", textB = sine ? "cos 2x" : "sin 2x", model = $"{Family(first, "120")} or {Family(second, "360")}";
            int w = sine ? 90 - (int)b : 3 * first; string away = sine ? $"{w}° - x" : "90° - 2x", list = string.Join(" or ", inside.Select(v => $"x = {v}°")); Question whole;
            places[1] = new Place { D = 1, Beta = b, C = 0, Q = 1, Gamma = g, TextA = $"{f}({inner})", Asked = textA, TextB = textB, All = new[] { ((double)first, 120.0), ((double)second, 360.0) } };
            Questions.Add(whole = new Question
            {
                Number = "1.2.1", Concept = "General solution with a co-function", Marks = 5, Level = 3, Ask = $"In the second design, the height of A is `{textA}` and the height of B is `{textB}`. Determine the general solution of `{textA} = {textB}`.", Reply = Reply.General(model).With(Keys),
                Slips =
                {
                    new Slip { Code = "period-not-divided", Typed = () => $"{Family(first, "360")} or {Family(second, "360")}", Help = "The angles are right. But when you divide by 3, you must also divide `k * 360°` by 3." },
                    new Slip { Code = "second-case-lost", Typed = () => Family(first, "120"), Help = $"That is one part. `cos` has the same value for an angle and for its negative. Work out the second part too." },
                    new Slip { Code = "first-case-lost", Typed = () => Family(second, "360"), Help = "That is one part. The other part has `3x` in it." }
                },
                Working = () => sine
                    ? new[] { $"`sin({inner}) = cos 2x`", $"`cos({away}) = cos 2x`, because `sin A = cos(90° - A)`", $"`2x = {away} + k*360°` or `2x = -({away}) + k*360°`", $"`3x = {w}° + k*360°` or `x = {-w}° + k*360°`", Lines(model) }
                    : new[] { $"`cos({inner}) = sin 2x`", $"`cos({inner}) = cos({away})`, because `sin A = cos(90° - A)`", $"`{inner} = {away} + k*360°` or `{inner} = -({away}) + k*360°`", $"`3x = {w}° + k*360°` or `-x = {-second}° + k*360°`", Lines(model) },
                Show = Look("The height of A is one `sin` or `cos` of a compound angle. Which formula on the data sheet has this form? Then write `sin` as `cos` of the co-angle.", 1, double.NaN), Prove = Look("The purple dots are 120° apart, because `3x` turns three times as fast as `x`. The green dots are 360° apart.", 1, first, true)
            }); places[1].Of = whole;
            Questions.Add(new Question
            {
                Number = "1.2.2", Concept = "Solutions in an interval", Marks = 3, Level = 3, Ask = $"Hence, write down all the values of `x` in the interval `x elem [{lo}° ; {hi}°]` for which the lamps of the second design have the same height.", Reply = Reply.Values(list, 2).With("x", "=", "°", "or", "−"),
                Follow = () => { if (!whole.Missed) return null; var own = Within(whole.Typed, lo, hi); return own.Count == 0 || own.Count > 8 ? null : Reply.Values(string.Join(" or ", own.Select(v => $"x = {Num(v, 2)}")), 2); },
                Slips = { new Slip { Code = "only-k-zero", Typed = () => string.Join(" or ", new[] { first, second }.Where(v => v >= lo && v <= hi).Select(v => $"x = {v}°")), Help = "You used only `k = 0`. Try `k = 1`, `k = -1` and more, in both parts." } },
                Working = () => new[] { Kept(first, 120, lo, hi), Kept(second, 360, lo, hi), $"`{list.Replace(" or ", "` or `")}`" },
                Show = Look("Put `k = 0`, `k = 1`, `k = -1` and so on into each part of your general solution. Keep the angles that lie in the interval.", 1, double.NaN), Prove = Look($"Count the dots from {(lo < 0 ? $"−{-lo}" : $"{lo}")}° to {hi}°: there are three.", 1, inside[1], true)
            });
        }
        static string Kept(int start, int step, int lo, int hi)
        { var ks = Enumerable.Range(-6, 13).Where(k => start + k * step >= lo && start + k * step <= hi).ToArray(); return $"From `x = {start}° + k*{step}°`: " + (ks.Length == 0 ? "no value in the interval" : string.Join(", ", ks.Select(k => $"`{start + k * step}°` (`k = {k}`)"))); }

        /// <summary>The angles of a typed general solution in an interval, or none if it can't be read.</summary>
        static List<double> Within(string typed, double lo, double hi)
        {
            var all = new List<double>();
            try
            {
                string s = Regex.Replace(typed, @"[,;]?\s*\(?\s*k\s*(∈|elem)\s*(ℤ|ZZ|Z)\s*\)?\.?", "").Replace("+-", "±");
                foreach (var part in Regex.Split(s, @"\bor\b|;|,\s+").Where(q => q.Trim() != "")) foreach (var sign in part.IndexOf('±') >= 0 ? new[] { "+", "-" } : new[] { "+" })
                { var e = Expr.Read(part.Substring(part.IndexOf('=') + 1).Replace("±", sign)); double a = e.At(_ => 0), step = Math.Abs(e.At(_ => 1) - a); if (step < 5) { if (a >= lo && a <= hi) all.Add(a); continue; } for (double v = a - Math.Floor((a - lo) / step + 1e-9) * step; v <= hi + 1e-9; v += step) all.Add(v); }
            }
            catch (MathError) { return new List<double>(); }
            return all.Select(v => Math.Round(v, 2)).Distinct().OrderBy(v => v).ToList();
        }

        // ---- 1.3: a common factor that you may not divide by
        void Split()
        {
            var (d, q) = new[] { (1, 1), (2, 3), (4, 3), (1, 2), (3, 2) }[Random.Next(5)]; bool cosine = Random.Next(2) == 0; string f = cosine ? "cos" : "sin", g = cosine ? "sin" : "cos", size = d == 1 ? "" : $"{d}", many = q == 1 ? "" : $"{q}", textA = $"{size}{f} x", textB = $"{many}sin 2x";
            var root = new Fraction(d, 2 * q); double s1 = Arc(root.Value, cosine), s2 = cosine ? 180 - s1 : -s1; string zero = Family(cosine ? 90 : 0, "180"), others = $"{Family(s1, 360)} or {Family(s2, 360)}", model = $"{zero} or {others}"; Question last;
            places[2] = new Place { D = d, Beta = cosine ? 90 : 0, C = 0, Q = q, Gamma = 0, TextA = textA, TextB = textB, All = new[] { (cosine ? 90.0 : 0, 180.0), (s1, 360.0), (s2, 360.0) } };
            Questions.Add(last = new Question
            {
                Number = "1.3", Concept = "General solution with a common factor", Marks = 5, Level = 3, Ask = $"In the third design, the height of A is `{textA}` and the height of B is `{textB}`. Determine the general solution of `{textA} = {textB}`.", Reply = Reply.General(model).With(Keys),
                Slips =
                {
                    new Slip { Code = "divided-by-ratio", Typed = () => others, Help = $"Did you divide by `{f} x`? It can be 0, and then you lose solutions. Take out a common factor instead." },
                    new Slip { Code = "only-zero-factor", Typed = () => zero, Help = $"That is where `{f} x = 0`. The other factor can be 0 too." }
                },
                Working = () => new[] { $"`{textA} = {(q == 1 ? "" : $"{q} * ")}2sin x cos x`", $"`{f} x({d} - {2 * q}{g} x) = 0`", $"`{f} x = 0` or `{g} x = {root}`", $"`{f} x = 0`: {Lines(zero)}", $"`{g} x = {root}`: {Lines(others)}" },
                Show = Look($"Write `sin 2x` with `sin x` and `cos x`. Bring everything to one side before you do anything else. Can `{f} x` be 0?", 2, double.NaN), Prove = Look($"The purple dots are where `{f} x = 0`: both lamps are then at the level of O. If you divide by `{f} x`, you lose all of them.", 2, cosine ? 90 : 0, true)
            }); places[2].Of = last;
        }
    }
}
