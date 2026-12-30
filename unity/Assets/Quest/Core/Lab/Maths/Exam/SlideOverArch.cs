using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// A water slide seen from the side is g(x) = a·bˣ + q on a domain with one closed and one open end. It stands on a steel arch, the parabola f, and
    /// the asymptote of g goes through the top D of the arch. The learner moves a child on the slide, or a rope y = k.
    /// </summary>
    public class SlideOverArch : MathsProblem
    {
        const string Arch = "1D4ED8", Slide = "C2410C", Rope = "0F766E", Pillar = "DC2626", Good = "10B981", InkF = "7DB4FF", InkG = "FBBF24"; const double Wide = 14.5, High = 10.2;
        int P, h, a, from, to; Fraction A, b;                       // f(x) = −A(x − P)² + Q, with x-intercepts P ± h; g(x) = a·bˣ + Q for from ≤ x < to
        Fraction Q => A * (h * h); Fraction C0 => Q - A * (P * P); Fraction Power(int n) { Fraction v = 1; for (int i = 0; i < Math.Abs(n); i++) v = n > 0 ? v * b : v / b; return v; }
        Fraction Long => a * Power(P); Fraction Top => a * Power(from) + Q; Fraction Low => a * Power(to) + Q;       // the pillar DT, and the heights of the two ends
        double F(double x) => Q.Value - A.Value * (x - P) * (x - P); double G(double x) => a * Math.Pow(b.Value, x) + Q.Value;
        string TextF => Poly("x", -A, 2 * P * A, C0); string TextG => Of(a.ToString(), Q.ToString()); string Of(string a, string q) => $"{a} * ({b})^x + {q}";

        Plane plane; Curve arch, slide, rest; Outline rope, floor, pillar, level, axis, bar, range; readonly Outline[] falls = new Outline[2]; readonly Spot[] feet = new Spot[2]; Spot sD, sT, sF, sStart, sEnd, sY; Name nameF, nameG, nameK, nameL; Prop child; LabChoice mode, view; LabSlider x, k;
        Question turn, rising, two, below, function, equation, heights, always;

        public override string Id => "exam-functions-exponential-parabola";
        public override string Title => "The water slide over the arch";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "A water slide becomes flat at the height of the top of an arch. Find the turning point of the arch, the equation and the range of the slide, and the values of `k` for which a horizontal line meets the graphs.";
        public override string[] Problem => new[]
        {
            $"A water park in Durban builds a slide over a steel arch. Seen from the side, the arch is the graph of `f(x) = {TextF}`. The `x`-axis is the ground, and 1 unit is 1 m. D is the turning point of `f`.",
            $"The slide is the graph of `g(x) = {Of("a", "q")}` for `{from} <= x < {to}`. It starts at the top of a tower. At `x = {to}` the pool begins, and this point does not belong to the slide.",
            $"The asymptote of `g` goes through D. A pillar DT carries the slide: T is the point on `g` straight above D, and `DT = {Long}` m."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 4", "NSC November 2023 P1, question 4", "NSC November 2022 P1, question 4.2", "NSC May/June 2022 P1, question 4" };
        public override string Model => "A real slide has more pillars, side walls and bends, and engineers choose its shape so that nobody goes too fast. The picture is flat, and heights and widths do not have the same scale. The child is drawn larger than a child would be.";
        public override string[] DataSheet => new[] { "`x = -b/(2a)` (axis of symmetry)", "`y = a * b^x + q` has the asymptote `y = q`" };

        void Choose()
        {
            var all = new List<(Fraction, int, int, int, Fraction, int, int)>(); Fraction half = new Fraction(1, 2), quarter = new Fraction(1, 4), third = new Fraction(1, 3);
            foreach (var (A, h, P) in new[] { ((Fraction)1, 3, 1), (half, 3, 1), (half, 3, 2), (half, 4, 1), (half, 4, 2), (quarter, 4, 2), (quarter, 4, 3), (quarter, 6, 2), (quarter, 6, 3), (quarter, 6, 4), (quarter, 6, 5) })
                foreach (var b in new[] { half, third, new Fraction(2, 3) }) for (int a = 2; a <= 8; a++) for (int from = -3; from <= -1; from++) for (int to = P + 2; to <= P + 5; to++)
                {
                    this.b = b; var top = a * Power(from); var pillar = a * Power(P); var end = a * Power(to);
                    if (top.Value >= 4 && top.Value <= 10 && pillar.Value >= 0.7 && pillar.Value <= 4 && pillar.Low <= 4 && end.Low <= 16 && (A * ((to - P) * (to - P))).Value >= 1.2) all.Add((A, h, P, a, b, from, to));
                }
            // First the arch, then the slide, so that every arch comes up equally often.
            var arches = all.Select(o => (o.Item1, o.Item2, o.Item3)).Distinct().ToArray(); var one = arches[Random.Next(arches.Length)]; var fit = all.Where(o => (o.Item1, o.Item2, o.Item3).Equals(one)).ToArray(); (A, h, P, a, b, from, to) = fit[Random.Next(fit.Length)];
        }

        double X(double v) => plane.At(v, 0).X; double Y(double v) => plane.At(0, v).Y;
        protected override void Build()
        {
            Choose(); double y0 = -1.7, y1 = Top.Value + 1.6, x0 = Math.Min(P - h, from - 1) - 1, x1 = Math.Max(P + h, to + 2) + 1, ux = Wide / (x1 - x0), uy = High / (y1 - y0);
            Scene.Room = "FunctionsBeach"; plane = new Plane(Scene, x0, x1, y0, y1, ux, uy, new V3(-(x0 + x1) / 2 * ux, 0, 0)) { StepX = 1, BoardAlpha = 0.45 }; Works();
            axis = plane.Line(Arch); axis.Dashed = true; axis.Pixels = 2.5; axis.To((P, y0), (P, y1)); floor = plane.Line("475569", (x0, Q.Value), (x1, Q.Value)); floor.Dashed = true; floor.Pixels = 2.5;
            arch = plane.Curve(Arch, F); arch.Pixels = 4.5; rest = plane.Curve(Slide, G); rest.Dashed = true; slide = plane.Curve(Slide, G); slide.Pixels = 5; slide.From = from; slide.To = to;
            pillar = plane.Line(Pillar, (P, Q.Value), (P, G(P))); pillar.Pixels = 5; level = plane.Line(Slide); level.Dashed = true; level.Pixels = 2.5; rope = plane.Line(Rope); rope.Pixels = 4.5; bar = plane.Line(Good); bar.Pixels = 9; range = plane.Line(Good, (0, Low.Value), (0, Top.Value)); range.Pixels = 9;
            for (int i = 0; i < 2; i++) { falls[i] = plane.Line(Rope); falls[i].Dashed = true; falls[i].Pixels = 2.5; feet[i] = plane.Spot(Rope, 0, 0); }
            sD = plane.Spot("0F172A", P, Q.Value, "D", -90); sT = plane.Spot("0F172A", P, G(P), "T", 60); sF = plane.Spot(Arch, 0, 0); sY = plane.Spot(Slide, 0, 0); sStart = plane.Spot(Slide, from, Top.Value); sEnd = plane.Spot(Slide, to, Low.Value); sEnd.Open = true; sStart.Pixels = sEnd.Pixels = 6.5;
            nameL = plane.Name($"`{Long}` m", P, (Q.Value + G(P)) / 2, 0, Pillar); nameF = plane.Name("`f`", P + h * 0.8, F(P + h * 0.8), 20, Arch); double near = from + 0.3; nameG = plane.Name("`g`", near, G(near), 20, Slide); nameK = plane.Name("`y = k`", x0 + 0.6, 0, 90, Rope);
            child = Scene.Add("FunctionsExamTube"); child["Shirt"].Colour = "FACC15";

            mode = Choice("mode", "What do you want to move?", new[] { "The child on the slide", "A rope at the height `k`" }); view = Choice("view", "Look from", new[] { "The front", "The side" });
            x = Slider("x", "The child, at `x`", from, to, 0.25, from + 1); x.Visible = () => mode.Index == 0; k = Slider("k", "`k`, the height of the rope", -1, Q.Value + 2, 0.25, 0.5); k.Visible = () => mode.Index == 1; Ask();
            k.Format = v => two.Closed && below.Closed ? Text.Num(v) : "?"; Formula = () => $"`f(x) = col({InkF} ; {TextF})` and `g(x) = col({InkG} ; {(equation.Closed ? TextG : Of("a", "q"))})`";
            ReadAfter(equation, "The child", () => mode.Index == 0 ? $"`{Point(x.Value, G(x.Value))}`" : "–"); Read("Rope meets `f`", () => mode.Index == 1 ? Meets(k.Value).ToString() : "–");
            Clear(); Message = "Let the child slide down. Then choose the rope, and move it up and down over the arch.";
        }
        /// <summary>The steel arch, the slide, the tower and the pool, behind the plane.</summary>
        void Works()
        {
            var steel = new List<IList<V3>>(); foreach (double z in new[] { 0.55, 1.25 }) steel.Add(Enumerable.Range(0, 49).Select(i => { double v = P - h + i * h / 24.0; return new V3(X(v), Y(F(v)), z); }).ToList());
            for (int i = 1; i < 16; i++) { double v = P - h + i * h / 8.0; steel.Add(new[] { new V3(X(v), Y(F(v)), 0.55), new V3(X(v), Y(F(v)), 1.25) }); }
            Scene.Shape("8296B0").Tubes(steel, 0.075);
            Scene.Shape("FDA45B").Sheet(80, 10, (c, r) => { double v = from + c * (to - from); return new V3(X(v), Y(G(v)) + 0.34 * (1 - Math.Sin(Math.PI * r)), 0.9 - 0.45 * Math.Cos(Math.PI * r)); });
            var red = new List<(V3, V3)>(); void Box(double u0, double u1, double v0, double v1, double z0, double z1) => red.Add((new V3(u0, v0, z0), new V3(u1, v1, z1)));
            double left = X(from), up = Y(Top.Value), end = X(to), pool = Y(Q.Value), far = X(to + 2); foreach (double z in new[] { 0.1, 1.62 }) { foreach (double u in new[] { left - 0.85, left - 0.13 }) Box(u, u + 0.12, 0, up + (u < left - 0.5 ? 0.7 : 0), z, z + 0.12); Box(left - 0.85, left, up + 0.62, up + 0.7, z, z + 0.08); }
            Box(left - 0.85, left, up - 0.1, up, 0.1, 1.74); for (double v = 0.4; v < up - 0.2; v += 0.4) Box(left - 0.85, left, v, v + 0.06, 1.66, 1.72); foreach (double u in new[] { end + 0.1, far - 0.22 }) foreach (double z in new[] { 0.2, 1.5 }) Box(u, u + 0.12, 0, pool - 0.4, z, z + 0.12); Scene.Shape("0E7490").Boxes(red);
            Scene.Shape("9FB3C8").Boxes(new[] { (new V3(end, pool - 0.45, 0.15), new V3(far, pool - 0.02, 1.7)) }); Scene.Shape("38BDF8").Boxes(new[] { (new V3(end + 0.06, pool - 0.03, 0.22), new V3(far - 0.06, pool + 0.01, 1.63)) });
            Scene.Shape("DC2626").Boxes(new[] { (new V3(X(P) - 0.07, Y(Q.Value), 0.5), new V3(X(P) + 0.07, Y(G(P)), 1.3)) });
        }
        /// <summary>How often the rope meets the graph of the arch.</summary>
        int Meets(double at) => Math.Abs(at - Q.Value) < 1e-9 ? 1 : at < Q.Value ? 2 : 0;

        protected override void Pose(double dt)
        {
            plane.Fill(66, 62); if (view.Index == 1) { Scene.Yaw = -34; Scene.Pitch = 14; Scene.Distance *= 1.06; }
            bool ride = mode.Index == 0; double v = x.Value, y = G(v), at = k.Value; plane.Numbers = plane.Grid = turn.Closed;
            child.Visible = sF.Visible = ride; double lean = Math.Atan(a * Math.Log(b.Value) * Math.Pow(b.Value, v) * plane.UnitY / plane.UnitX); child.At = plane.At(v, y) + new V3(0, 0.02, 0.9); child.Turn = new V3(0, 0, lean * 180 / Math.PI); child.Scale = 1.05; sF.To(v, F(v));
            level.Visible &= ride; sY.Visible = level.Visible; level.To((v, y), (0, y)); sY.To(0, y); rope.Visible = nameK.Visible = !ride; rope.To((plane.X0, at), (plane.X1, at)); nameK.To(plane.X0 + 0.6, at);
            double w = at < Q.Value ? Math.Sqrt((Q.Value - at) / A.Value) : -1; for (int i = 0; i < 2; i++) { double u = P + (i == 0 ? -w : w); bool on = !ride && w > 0 && u > plane.X0 && u < plane.X1 && fall; falls[i].Visible = feet[i].Visible = on; falls[i].To((u, at), (u, 0)); feet[i].To(u, 0); }
            nameL.Visible = pillar.Visible;
        }
        bool fall;

        void Clear() { fall = false; foreach (var o in new Drawn[] { axis, floor, level, bar, range, rest }) o.Visible = false; }
        Action Ride(string say, double at, Action also = null) => () => { Clear(); mode.Index = 0; view.Index = 0; x.Value = Math.Max(from, Math.Min(to, Math.Round(at * 4) / 4)); also?.Invoke(); Message = say; };
        Action Hang(string say, double at, Action also = null) => () => { Clear(); mode.Index = 1; view.Index = 0; fall = true; k.Value = Math.Round(at * 4) / 4; also?.Invoke(); Message = say; };

        void Ask()
        {
            string q = $"{Q}", sorted = $"{Low} < y <= {Top}"; 
            Questions.Add(turn = new Question
            {
                Number = "1.1", Concept = "Turning point of the arch", Marks = 3, Level = 2, Ask = "Calculate the coordinates of D.", Reply = Reply.Point(P, Q),
                Slips = { new Slip { Code = "sign-of-axis", Typed = () => Point(-P, Q - 4 * P * P * A), Help = "The axis of symmetry is `x = -b/(2a)`. Look at the signs of `a` and `b`." }, new Slip { Code = "used-y-intercept", Typed = () => Point(P, C0), Help = "That is the height at `x = 0`. Put your own `x` into `f`." } },
                Working = () => new[] { $"`x = -b/(2a) = {-(2 * P * A)}/(2({-A})) = {P}`", $"`y = f({P}) = {Sum((-A, $"({P})^2"), (2 * P * A, $"({P})"), (C0, ""))} = {Q}`", $"`D{Point(P, Q)}`" },
                Show = Ride("The dashed line is the axis of symmetry of the arch. Which formula gives its `x`-value?", from + 1, () => axis.Visible = true), Prove = Ride($"D lies on the axis of symmetry `x = {P}`. It is the highest point of the arch, {Say(Q.Value)} m above the ground.", P, () => axis.Visible = true)
            });
            Questions.Add(rising = new Question
            {
                Number = "1.2", Concept = "Where the arch increases", Marks = 1, Level = 1, Uses = new[] { "x" }, Ask = "Write down the values of `x` for which `f` is increasing. The graph of `f` also goes on under the ground.", Reply = Hinted(Reply.Increasing($"x < {P}"), "such as x > 7"), Follow = () => After(turn, s => Reply.Increasing($"x < {Num(Pair(s).x)}")),
                Slips = { new Slip { Code = "where-it-decreases", Typed = () => $"x > {P}", Help = "There the arch goes down when you move to the right." }, new Slip { Code = "used-y", Typed = () => $"y < {Q}", Help = "The question asks for values of `x`." } },
                Working = () => new[] { $"The arch goes up from left to right until D, so `x < {P}`." },
                Show = Ride("The blue dot on the arch is straight below or above the child. Move the child from left to right. Where does the blue dot go up?", from), Prove = Ride("On the green part of the `x`-axis the arch goes up from left to right.", P, () => { bar.To((plane.X0, 0), (P, 0)); bar.Visible = true; })
            });
            Questions.Add(two = new Question
            {
                Number = "1.3", Concept = "f(x) = k with two positive roots", Marks = 2, Level = 3, Uses = new[] { "k" }, Ask = "Determine the values of `k` for which `f(x) = k` has two different positive roots.", Reply = Hinted(Reply.Interval($"{C0} < k < {Q}"), "such as −1 < k < 4"), Follow = () => After(turn, s => Pair(s).y > C0.Value ? Reply.Interval($"{C0} < k < {Num(Pair(s).y)}") : null),
                Slips = { new Slip { Code = "roots-of-any-sign", Typed = () => $"k < {Q}", Help = "Then there are two roots, but are they both positive? Watch the left one." }, new Slip { Code = "started-at-the-ground", Typed = () => $"0 < k < {Q}", Help = "`k` is positive there. But the question is about the roots, and they are values of `x`." }, new Slip { Code = "ends-included", Typed = () => $"{C0} <= k <= {Q}", Help = $"For `k = {C0}` one root is 0, and for `k = {Q}` the two roots are equal." } },
                Working = () => new[] { $"The roots are the `x`-values where the line `y = k` meets `f`. There are two of them if `k < {Q}`.", $"The left one is positive if the line is above the `y`-intercept of `f`, which is {Maths(C0)}. So `{C0} < k < {Q}`." },
                Show = Hang("The two green dots on the `x`-axis are the roots of `f(x) = k`. Move the rope up. When is the left one also on the positive side?", 0.5), Prove = Hang($"The rope hangs between `{C0}`, where the arch cuts the `y`-axis, and `{Q}`, the top of the arch. Both roots are positive.", (C0.Value + Q.Value) / 2)
            });
            Questions.Add(below = new Question
            {
                Number = "1.4", Concept = "f(x) − k is always negative", Marks = 2, Level = 3, Uses = new[] { "k" }, Ask = "Determine the values of `k` for which `f(x) - k` is negative for every value of `x`.", Reply = Hinted(Reply.Interval($"k > {Q}"), "such as k < 7"), Follow = () => After(turn, s => Reply.Interval($"k > {Num(Pair(s).y)}")),
                Slips = { new Slip { Code = "wrong-side", Typed = () => $"k < {Q}", Help = "Then the rope hangs below D. Is `f(x) - k` negative at D?" }, new Slip { Code = "end-included", Typed = () => $"k >= {Q}", Help = $"What is `f({P}) - k` if `k = {Q}`?" }, new Slip { Code = "used-x-of-turning-point", Typed = () => $"k > {P}", Help = "`k` is a height. Which coordinate of D is a height?" } },
                Working = () => new[] { "`f(x) - k < 0` means `f(x) < k`: the whole arch is below the line `y = k`.", $"The maximum value of `f` is {Maths(Q)}, so `k > {Q}`." },
                Show = Hang("`f(x) - k` is the height of the arch above the rope. It is negative where the arch is below the rope. How high must the rope be?", 1), Prove = Hang($"The rope is higher than {Say(Q.Value)} m, so no point of the arch reaches it.", Q.Value + 1)
            });
            Fraction m = 2 * A, y0 = Q - A;
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "The point on a parabola with a given gradient", Marks = 3, Level = 2,
                Ask = $"A straight support beam touches the arch at one point, as a tangent. The gradient of the beam is `{m}`. Calculate the coordinates of the point where the beam touches the arch.",
                Reply = Reply.Point(P - 1, y0),
                Slips =
                {
                    new Slip { Code = "height-for-gradient", Typed = () => Point(P - 1, m), Help = $"`{m}` is the gradient, and not the height. Put your `x` into `f` to find `y`." },
                    new Slip { Code = "sign-of-x", Typed = () => Point(P + 1, y0), Help = "Where the arch goes up from left to right, its gradient is positive. Is your point on that side of D? Check the signs when you solve `f'(x) = " + $"{m}" + "`." }
                },
                Working = () => new[] { $"`f'(x) = {Sum((-2 * A, "x"), (2 * P * A, ""))}`", $"`{Sum((-2 * A, "x"), (2 * P * A, ""))} = {m}`, so `x = {P - 1}`", $"`y = f({P - 1}) = {y0}`", $"The point is `{Point(P - 1, y0)}`." },
                Show = Ride("The arch is level at D and steeper further away. Where does it go UP from left to right? Only there is the gradient positive.", from + 1)
            });
            Questions.Add(function = new Question
            {
                Number = "1.6", Concept = "Why the arch is a function", Marks = 1, Level = 1, Ask = "Why is `f` a function?", Options = new[] { "For every value of `x` there is only one value of `y`.", "For every value of `y` there is only one value of `x`.", "The graph has no gaps.", "The graph has an axis of symmetry." },
                Why = "A vertical line never cuts the graph more than once. This is the vertical line test.", Slips = { new Slip { Option = 1, Code = "mixed-up-x-and-y", Help = "That is true for a one-to-one function. The arch has two points at the same height." } },
                Show = Ride("Think of a vertical line through the child. At how many places does it cut the arch? Try other places.", from + 2)
            });
            Questions.Add(equation = new Question
            {
                Number = "1.7", Concept = "Equation of an exponential graph from its asymptote", Marks = 4, Level = 3, Ask = "Calculate the values of `a` and `q`. Then write down the equation of `g` in the form `y = ...`", Reply = Hinted(Reply.Equation($"y = {TextG}", "y"), "y = …"),
                Follow = () => After(turn, s => { var d = Pair(s); double own = Long.Value / Math.Pow(b.Value, d.x); return Math.Abs(own) > 1e6 ? null : Reply.Equation($"y = {Num(own, 8)} * ({b})^x + ({Num(d.y, 8)})", "y"); }),
                Slips = { new Slip { Code = "a-is-the-pillar", Typed = () => $"y = {Of(Long.IsWhole ? $"{Long}" : $"({Long})", q)}", Help = $"The value of `q` is right. But the pillar stands at `x = {P}`, and there `({b})^x` is not 1." }, new Slip { Code = "asymptote-through-T", Typed = () => $"y = {Of(a.ToString(), $"{Q + Long}")}", Help = "The asymptote goes through D, and not through T." }, new Slip { Code = "forgot-q", Typed = () => $"y = {a} * ({b})^x", Help = "Where is the asymptote of your graph?" }, new Slip { Code = "sign-of-a", Typed = () => $"y = {Of($"-{a}", q)}", Help = "Is the slide above or below its asymptote?" } },
                Working = () => new[] { $"The asymptote goes through D, so `q = {Q}`.", $"`T({P} ; {Q} + {Long}) = T{Point(P, Q + Long)}`", $"`{Q + Long} = a({b})^{P} + {Q}`, so `a * {Power(P)} = {Long}` and `a = {a}`", $"`y = {TextG}`" },
                Show = Ride("The dashed line is the asymptote of the slide. How high is it? The pillar gives you one point on the slide.", P + 1, () => floor.Visible = true), Prove = Ride($"The child is at T, {Say((Q + Long).Value)} m above the ground: {Say(Q.Value)} m up to the asymptote, and {Say(Long.Value)} m of the pillar.", P, () => floor.Visible = true)
            });
            Questions.Add(heights = new Question
            {
                Number = "1.8", Concept = "Range when the domain has ends", Marks = 2, Level = 2, Uses = new[] { "x" }, Ask = $"Write down the range of `g` for `{from} <= x < {to}`.", Reply = Hinted(Reply.Interval(sorted, 2), "such as −1 < y ≤ 4"),
                Follow = () => After(equation, s => { var e = Expr.Read(s.Substring(s.IndexOf('=') + 1)); double u = e.At(_ => from), v = e.At(_ => to); return !Expr.Real(u) || !Expr.Real(v) || Math.Abs(u - v) < 0.01 ? null : Reply.Interval(u > v ? $"{Num(v, 6)} < y <= {Num(u, 6)}" : $"{Num(u, 6)} <= y < {Num(v, 6)}", 2); }),
                Slips = { new Slip { Code = "wrong-end-open", Typed = () => $"{Low} <= y < {Top}", Help = $"Which end belongs to the slide: `x = {from}` or `x = {to}`?" }, new Slip { Code = "range-for-all-x", Typed = () => $"y > {Q}", Help = "That is the range if the slide had no ends. How high are its two ends?" }, new Slip { Code = "gave-the-domain", Typed = () => $"{from} <= y < {to}", Help = "Those are values of `x`. Put them into `g`." }, new Slip { Code = "ends-included", Typed = () => $"{Low} <= y <= {Top}", Help = "Look at the open circle. Does this point belong to the slide?" } },
                Working = () => new[] { $"`g({from}) = {a} * {Power(from)} + {Q} = {Top}`, and this point belongs to the graph.", $"`g({to}) = {a} * {Power(to)} + {Q} = {Low}`, but this point does not belong to it.", $"`{sorted}`" },
                Show = Ride("The dashed line shows the height of the child on the `y`-axis. Let the child slide from the full dot to the open one. Which heights does the slide have?", from + 1, () => level.Visible = true), Prove = Ride($"The green part of the `y`-axis is the range. The height at the full dot belongs to it, and the height at the open dot does not.", from, () => level.Visible = range.Visible = true)
            });
            Fraction start = a + Q;
            Questions.Add(new Question
            {
                Number = "1.9", Concept = "An exponential inequality read from the graph", Marks = 2, Level = 2, Uses = new[] { "x" },
                Ask = $"For which values of `x` on the slide is `g(x) >= {start}`? Remember where the slide begins and ends.", Reply = Hinted(Reply.Interval($"{from} <= x <= 0"), "such as 1 < x <= 5"),
                Slips =
                {
                    new Slip { Code = "forgot-the-start", Typed = () => "x <= 0", Help = $"The slide begins at `x = {from}`. There is no slide further to the left." },
                    new Slip { Code = "wrong-side", Typed = () => $"0 <= x < {to}", Help = "The slide goes DOWN from left to right. Where is it higher than at `x = 0`?" },
                    new Slip { Code = "end-left-out", Typed = () => $"{from} <= x < 0", Help = $"`g(0) = {start}`. Does `x = 0` belong to the answer?" }
                },
                Working = () => new[] { $"`g(0) = {a} * ({b})^0 + {Q} = {start}`", "The slide goes down from left to right, so it is higher to the left of `x = 0`.", $"The slide begins at `x = {from}`: `{from} <= x <= 0`" },
                Show = Ride($"Move the child along the slide. Where is the slide exactly {Say(start.Value)} m high? Is it higher to the left or to the right of that place?", from),
                Prove = Ride($"At `x = 0` the slide is {Say(start.Value)} m high. To the left of it, up to the tower, it is higher.", 0)
            });
            Questions.Add(always = new Question
            {
                Number = "1.10", Concept = "g(x) − k is always positive", Marks = 2, Level = 4, Uses = new[] { "k" }, Ask = "On paper, the engineer draws the graph of `g` for ALL real values of `x`. For which values of `k` is `g(x) - k > 0` for every value of `x`?", Reply = Hinted(Reply.Interval($"k <= {Q}"), "such as k > 7"), Follow = () => After(equation, s => { var e = Expr.Read(s.Substring(s.IndexOf('=') + 1)); double end = Math.Round(e.At(_ => 60), 6); return !Expr.Real(end) || Math.Abs(end) > 1e4 || e.At(_ => 0) <= end ? null : Reply.Interval($"k <= {Num(end, 6)}"); }),
                Slips = { new Slip { Code = "asymptote-left-out", Typed = () => $"k < {Q}", Help = $"Try `k = {Q}`. Does the graph of `g` ever reach this height?" }, new Slip { Code = "used-the-end-of-the-slide", Typed = () => $"k <= {Low}", Help = "Now the graph does not stop there. It goes on, and it still goes down." }, new Slip { Code = "used-the-open-end", Typed = () => $"k < {Low}", Help = "Now the graph does not stop there. It goes on, and it still goes down." }, new Slip { Code = "wrong-side", Typed = () => $"k >= {Q}", Help = "The rope must be below the whole graph of `g`." } },
                Working = () => new[] { $"The range of `g` is now `y > {Q}`: the graph comes as close to the asymptote as you like, but it never reaches it.", $"`g(x) > k` for every `x` if `k` is not above the asymptote, so `k <= {Q}`." },
                Show = Hang("The dashed orange line shows how the graph goes on past the pool. The rope must stay below all of it. How high can the rope be?", Q.Value / 2, () => { rest.Visible = true; fall = false; }), Prove = Hang($"The rope is now at the asymptote, `k = {Q}`. The graph of `g` comes closer and closer to it, but it is always a little higher. So `k = {Q}` belongs to the answer.", Q.Value, () => { rest.Visible = floor.Visible = true; fall = false; })
            });
        }
        static string Maths(Fraction v) => $"`{v}`";
    }
}
