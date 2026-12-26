using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A drone dips over a net with a straight cable. The path is a parabola, so the number of places where it meets the cable is the number of real roots of a quadratic
    /// equation. On Monday the cable y = ±x + k goes up and down. On Friday the cable y = mx + K turns about the top of a pole.
    /// </summary>
    public class DroneNet : MathsProblem
    {
        const string InkP = "1D4ED8", InkC = "B45309", Hit = "DC2626", LightP = "7DB4FF", LightC = "FBBF24"; const double UnitX = 1.75, Deep = 5, Top = 16;
        /// <summary>The path of Friday: a of ax² + bx + c, and c less the height of the pole. Then 4a(c - K) is the square of r.</summary>
        static readonly (Fraction a, int above, int r)[] Fridays = { (new Fraction(1, 2), 2, 2), (1, 1, 2), (1, 4, 4), (2, 2, 4) };
        int m, b, c, k1, whole, square, a2above, r, b2, c2, pole; Fraction a2; bool odd; double touch, clock;
        LabChoice day; LabSlider k, turn; Plane plane; Curve path, under; Outline cable; readonly Spot[] meets = new Spot[2]; Name nameP, nameC; Shape net, mesh, posts; Prop drone; readonly Prop[] trees = new Prop[4]; Question first, third, rational, fifth;

        public override string Id => "exam-algebra-drone-net";
        public override string Title => "The drone over the cherry net";
        public override string Topic => MathsTopic.Algebra;
        public override string Aim => "Use the discriminant to find out if a drone touches a net, without solving the equation.";
        public override string[] Problem => new[]
        {
            "A cherry farmer near Ficksburg uses nets to keep birds away from the trees. The front edge of a net is a straight steel cable. A drone with a camera dips down over the net and goes up again.",
            $"We measure `x` along the ground and `y` upwards, in metres. On Monday the path of the drone is `y = {Path(1, b, c)}`. The cable is `y = {Line("k")}`, where `k` is the height of the cable at `x = 0`. The farmer can move the whole cable up and down.",
            $"On Friday another drone flies along `y = {Path(a2, b2, c2)}`. A new cable goes over the top of one pole at `x = 0` and can be turned there. Its equation is `y = mx + {pole}`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 5.2", "NSC November 2024 P1, question 6.4", "NSC May/June 2024 P1, question 6.6", "NSC November 2023 P1, question 5.6", "NSC November 2021 P1, question 1.3" };
        public override string Model => "A real cable hangs down a little between its poles. The drone is drawn larger than it is, and a real one stays much further away from a net.";
        public override string[] DataSheet => new[] { "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`", "`Delta = b^2 - 4ac`" };

        static string Path(Fraction a, int b, int c) => a == new Fraction(1, 2) ? $"1/2 x^2 {Rest(b, c)}" : Poly("x", a, b, c);
        static string Rest(int b, int c) { string t = Sum((1, "z"), (b, "x"), (c, "")); return t.Substring(2); }
        string Line(string height) => m > 0 ? $"x + {height}" : $"-x + {height}";
        bool Friday => day.Index == 1; Question Own => Friday ? fifth : rational;
        double P(double x) => Friday ? a2.Value * x * x + b2 * x + c2 : x * x + b * x + c; double L(double x) => Friday ? turn.Value * x + pole : m * x + k.Value;
        double Delta => Friday ? (b2 - turn.Value) * (b2 - turn.Value) - 4 * a2.Value * (c2 - pole) : 4 * (k.Value - touch);

        protected override void Build()
        {
            m = Random.Next(2) == 0 ? 1 : -1; int mid; do mid = -Random.Next(6, 10); while (m < 0 && mid == -9); b = mid + m; odd = mid % 2 != 0; whole = (m > 0 ? 3 : 10) + Random.Next(2); c = whole + mid * mid / 4; touch = c - mid * mid / 4.0;
            bool nice = Random.Next(2) == 0; k1 = whole + (odd ? nice ? 2 : new[] { 1, 3 }[Random.Next(2)] : nice ? 1 : new[] { 2, 3 }[Random.Next(2)]); square = 4 * (k1 - c) + mid * mid;
            (a2, a2above, r) = Fridays[Random.Next(Fridays.Length)]; do b2 = Random.Next(-2, 3); while (b2 == 0); pole = Random.Next(4, 7); c2 = pole + a2above;
            Scene.Room = "AnalyticalExamField"; plane = new Plane(Scene, -0.7, 8.7, -0.6, Top, UnitX, 1, V3.Zero) { StepX = 1, StepY = 2, BoardAlpha = 0.45 };
            for (int i = 0; i < 4; i++) trees[i] = Scene.Add("CalculusExamTree"); net = Scene.Shape("FFFFFF", 0.55, true); mesh = Scene.Shape("94A3B8", 0.9, true); posts = Scene.Shape("7A5230");
            path = plane.Curve(InkP, P); path.Dashed = true; under = plane.Curve(Hit, x => P(x) <= L(x) ? P(x) : double.NaN); path.Pixels = 3.5; under.Pixels = 6; cable = plane.Line(InkC); cable.Pixels = 5; for (int i = 0; i < 2; i++) { meets[i] = plane.Spot(Hit, 0, 0); meets[i].Pixels = 7; }
            nameP = plane.Name("path", 0, 0, 0, InkP); nameC = plane.Name("cable", 0, 0, 90, InkC); drone = Scene.Add("CalculusDrone"); drone.Scale = 1.35;
            day = Choice("day", "Which day?", new[] { "Monday", "Friday" }, () => Message = Friday ? "Turn the cable about the top of the pole. For which gradients does the drone miss it?" : Begin);
            k = Slider("k", "Height of the cable at `x = 0`, `k`", touch - 1.5, touch + 4, 0.25, touch - 1, "m"); k.Visible = () => !Friday; turn = Slider("m", "Gradient of the cable, `m`", b2 - r - 1, b2 + r + 1, 0.25, b2); turn.Visible = () => Friday; Ask();
            k.Format = v => third.Closed ? $"{Num(v)} m" : "?"; turn.Format = v => fifth.Closed ? Num(v) : "?";
            Read("Path meets cable", () => { double d = Delta; return Math.Abs(d) < 1e-9 ? "once" : d < 0 ? "never" : "twice"; }); Read("`Delta`", () => Own.Closed ? Num(Delta) : "?");
            Read("Roots", () => !Own.Closed ? "?" : Delta < -1e-9 ? "not real" : string.Join(" and ", Roots().Select(v => Num(v, 2)).Distinct()));
            Formula = () => Friday ? $"`col({LightP} ; y = {Path(a2, b2, c2)})` and `col({LightC} ; y = {(fifth.Closed ? Sum((new Fraction((long)Math.Round(turn.Value * 4), 4), "x"), (pole, "")) : $"mx + {pole}")})`" : $"`col({LightP} ; y = {Path(1, b, c)})` and `col({LightC} ; y = {Line(third.Closed ? Num(k.Value) : "k")})`";
            Message = Begin;
        }
        const string Begin = "Move the cable up and down. When does the drone touch it?";
        double[] Roots() { double a = Friday ? a2.Value : 1, u = Friday ? b2 - turn.Value : b - m, q = Math.Sqrt(Math.Max(0, Delta)); return new[] { (-u - q) / (2 * a), (-u + q) / (2 * a) }; }

        protected override void Pose(double dt)
        {
            clock += dt; bool open = Friday ? fifth.Closed : third.Closed; if (Friday) plane.Window(-4.7, 4.7, -0.6, Top); else plane.Window(-0.7, 8.7, -0.6, Top); plane.Numbers = open; plane.Fill(60, 58, 8); Scene.Pitch = 5; Scene.Distance *= 1.03;
            // The cable ends at the ground, at the top of the picture or at its last pole.
            double low = Friday ? -4.5 : 0, high = Friday ? 4.5 : 8, slope = Friday ? turn.Value : m, start = Friday ? pole : k.Value; if (Friday && Math.Abs(slope) > 0.01) { double u = -start / slope, v = (Top - 0.6 - start) / slope; low = Math.Max(low, Math.Min(u, v)); high = Math.Min(high, Math.Max(u, v)); }
            cable.To((low, L(low)), (high, L(high))); var back = new V3(0, 0, Deep); V3 C(double at, double deep) => plane.At(at, L(at)) + back * deep; net.Set(new[] { C(low, 0), C(high, 0), C(high, 1), C(low, 1) }, new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 });
            mesh.Tubes(Enumerable.Range((int)Math.Ceiling(low * 2), (int)Math.Floor(high * 2) - (int)Math.Ceiling(low * 2) + 1).Select(i => (IList<V3>)new[] { C(i / 2.0, 0), C(i / 2.0, 1) }).Concat(new[] { 0.25, 0.5, 0.75, 1 }.Select(d => (IList<V3>)new[] { C(low, d), C(high, d) })), 0.018, 4);
            posts.Boxes((Friday ? new[] { 0.0 } : new[] { 0.0, 8 }).SelectMany(at => new[] { 0, 1 }.Select(d => (new V3(at * UnitX - 0.09, 0, d * Deep - 0.06), new V3(at * UnitX + 0.09, L(at), d * Deep + 0.12)))));
            double lead = Friday ? a2.Value : 1, middle = -(Friday ? b2 : b) / (2 * lead), least = P(middle), half = Math.Min(3.7, Math.Sqrt((Top - 1.6 - least) / lead)), fly = middle + half * Math.Sin(clock * 0.9); fly = Math.Max(plane.X0 + 0.5, Math.Min(plane.X1 - 0.5, fly)); drone.At = plane.At(fly, P(fly)) + new V3(0, 0.05, -0.35);
            for (int i = 1; i <= 4; i++) drone["Rotor" + i].Turn = new V3(0, (drone["Rotor" + i].Turn.Y + dt * 900 + i * 0.01) % 360, 0);
            var roots = Roots(); for (int i = 0; i < 2; i++) { meets[i].To(roots[i], P(roots[i])); meets[i].Visible = Delta > -1e-9 && plane.Inside(roots[i], P(roots[i])) && roots[i] >= low - 1e-9 && roots[i] <= high + 1e-9 && (i == 0 || Delta > 1e-9); }
            double side = middle + Math.Sqrt((Top - 3 - least) / lead); nameP.To(side, Top - 3); double tag = Friday ? (low + high) / 2 + (high - low) * 0.32 : m > 0 ? 1.2 : 7; nameC.To(tag, L(tag)); nameC.Side = 270;
            for (int i = 0; i < 4; i++) { double at = Friday ? new[] { -3.6, -1.7, 1.6, 3.4 }[i] : new[] { 1.2, 3.1, 5, 6.7 }[i]; trees[i].Scale = Friday ? 4.4 : Math.Min(4.6, 1.5 * (m * at + touch - 1.5)); trees[i].At = new V3(at * UnitX, 0, Friday ? Deep + 1.5 + i % 2 : 1.6 + 1.6 * (i % 2)); trees[i].Turn = new V3(0, i * 80, 0); }
        }
        Action See(string say, int which, double value) => () => { day.Index = which; (which == 0 ? k : turn).Value = value; Message = say; };

        void Ask()
        {
            int mid = b - m, off = 4 * c - mid * mid, lo = b2 - r, hi = b2 + r; string quad = Poly("x", 1, mid, c - k1), bracket = $"{c} - k", equation = $"{Rest0(mid)} + ({bracket}) = 0"; var edge = new Fraction(off, 4); int last = whole + 10;
            var good = Enumerable.Range(whole, 11).Where(v => 4 * v - off > 0 && IsSquare(4 * v - off)).ToArray(); string All(IEnumerable<int> v) => string.Join(" or ", v.Select(u => $"k = {u}")); bool nice = IsSquare(square);
            Questions.Add(first = new Question
            {
                Number = "1.1", Concept = "The discriminant where two graphs meet", Marks = 3, Level = 2, Ask = $"On Monday morning, `k = {k1}`. Make one quadratic equation for the `x`-values where the path meets the cable, with 0 on one side. Then calculate `Delta` for this equation.", Reply = Reply.Exact($"{square}"),
                Slips = { new Slip { Code = "x-term-not-moved", Typed = () => $"{b * b - 4 * (c - k1)}", Help = "The cable also has a term with `x`. What is `b` after you move all the terms to one side?" }, new Slip { Code = "cable-left-out", Typed = () => $"{mid * mid - 4 * c}", Help = "The height of the cable is part of the constant term `c`. Did you subtract it?" }, new Slip { Code = "sign-of-4ac", Typed = () => $"{mid * mid + 4 * (c - k1)}", Help = "Look at the sign between `b^2` and `4ac`." }, new Slip { Code = "root-taken", Typed = () => Root(square), Help = "`Delta` is only the part under the root sign: `b^2 - 4ac`." } },
                Working = () => new[] { $"`{Path(1, b, c)} = {Line(k1 + "")}`", $"`{quad} = 0`", $"`Delta = b^2 - 4ac = ({mid})^2 - 4(1)({c - k1}) = {square}`" },
                Show = See("At a red point the path and the cable have the same `x` and the same `y`. So make the two expressions for `y` equal.", 0, touch + 1.5)
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Real, rational and equal roots", Marks = 2, Level = 1, Ask = "Look at your value of `Delta` in 1.1, and don't solve the equation. Choose every word that describes its roots.", Options = new[] { "real", "unequal", nice ? "rational" : "irrational", nice ? "irrational" : "rational", "equal", "not real" }, Rights = new[] { 0, 1, 2 },
                Slips = { new Slip { Option = 3, Code = "rational-or-not", Help = nice ? $"What is `sqrt({square})`? Is a root sign left in the answer?" : $"Is {square} a perfect square?" }, new Slip { Option = 4, Code = "equal-roots", Help = "The two roots are equal only when `Delta = 0`." }, new Slip { Option = 5, Code = "not-real", Help = "The roots are not real when `Delta` is negative." } },
                Why = $"`Delta = {square}` is positive, so the roots are real and unequal. {square} is {(nice ? "a perfect square, so the roots are rational" : "not a perfect square, so the roots are irrational")}.",
                Show = See("Here the path does not meet the cable. What does this say about the roots, and about the sign of `Delta`?", 0, touch - 1), Prove = See($"This is the cable at `k = {k1}`. The path meets it at two places, because `Delta = {square}` is positive.", 0, k1)
            });
            Questions.Add(third = new Question
            {
                Number = "1.3", Concept = "Values of k for roots that are not real", Marks = 3, Level = 3, Ask = "Now the farmer moves the cable. For which values of `k` will the path of the drone not meet the cable?", Reply = Reply.Interval($"k < {edge}"),
                Slips = { new Slip { Code = "touching-counted", Typed = () => $"k <= {edge}", Help = "What is `Delta` at the largest value in your answer? Does the drone touch the cable there?" }, new Slip { Code = "sign-turned", Typed = () => $"k > {edge}", Help = "The drone flies above the net. Must the cable be lower or higher to be safe?" }, new Slip { Code = "bracket-lost", Typed = () => $"k > {-edge}", Help = $"The constant term is `{bracket}`. What is `-4({bracket})` without brackets?" } },
                Working = () => new[] { $"`{equation}`", $"No real roots: `Delta < 0`, so `({mid})^2 - 4({bracket}) < 0`", $"`4k < {off}`, so `k < {edge}`" },
                Show = See("The cable is in a safe place now. Move it up until the path meets it once. What is `Delta` there?", 0, touch - 1), Prove = See($"At `k = {Num(touch)}` the path touches the cable once, and `Delta = 0`. Below this height it never meets the cable.", 0, touch)
            });
            Questions.Add(rational = new Question
            {
                Number = "1.4", Concept = "Values of k for rational roots", Marks = 3, Level = 3, Ask = $"The cable is moved again. Now `k` is a whole number from {whole - 2} to {last}. For which values of `k` are the two roots rational and unequal?", Reply = Reply.Values(All(good)),
                Slips = { new Slip { Code = "equal-roots-counted", Typed = () => All(new[] { whole }.Concat(good)), Help = "One of your values gives `Delta = 0`. Are the roots unequal then?" }, new Slip { Code = "gave-the-discriminant", Typed = () => All(good.Select(v => 4 * v - off)), Help = "These are values of `Delta`. Which values of `k` give them?" }, new Slip { Code = "one-missing", Typed = () => All(good.Take(2)), Help = "These are right, but there is one more." }, new Slip { Code = "one-only", Typed = () => All(good.Take(1)), Help = "This is right, but there are more perfect squares." } },
                Working = () => new[] { $"`Delta = 4k - {off}`", "The roots are rational and unequal when `Delta` is a perfect square and not 0.", string.Join(", ", good.Select(v => $"`k = {v}`: `Delta = {4 * v - off}`")) },
                Show = See("The formula for the roots has `sqrt(Delta)` in it. For which values of `Delta` does the root sign go away?", 0, touch + 2), Prove = See($"At `k = {good[0]}`, `Delta = {4 * good[0] - off}`, and the roots have no root sign. Move the cable to other whole numbers and compare.", 0, good[0])
            });
            if (odd) rational.Slips.RemoveAll(z => z.Code == "equal-roots-counted");       // then no whole number gives equal roots
            string a1 = $"{a2}", x2 = Sum((b2, ""), (-1, "m")), poly = Poly("m", 1, -2 * b2, b2 * b2 - r * r);
            Questions.Add(fifth = new Question
            {
                Number = "1.5", Concept = "Values of m for roots that are not real", Marks = 5, Level = 3, Ask = $"On Friday the cable `y = mx + {pole}` turns about the top of its pole. The path is `y = {Path(a2, b2, c2)}`. For which values of `m` will the path not meet the cable?", Reply = Reply.Interval($"{lo} < m < {hi}"),
                Slips = { new Slip { Code = "touching-counted", Typed = () => $"{lo} <= m <= {hi}", Help = "At the ends of your interval `Delta = 0`. Does the path meet the cable there?" }, new Slip { Code = "outside-the-values", Typed = () => $"m < {lo} or m > {hi}", Help = $"Test a number between `{lo}` and `{hi}` in `Delta`. Is it positive or negative?" }, new Slip { Code = "one-side-only", Typed = () => $"m < {hi}", Help = "Try a cable that goes down very steeply. When you take a square root, there are two values." }, new Slip { Code = "critical-values-only", Typed = () => $"m > {lo}", Help = "Try a cable that goes up very steeply. `Delta < 0` is a quadratic inequality in `m`." } },
                Working = () => new[] { $"`{Path(a2, b2, c2)} = mx + {pole}`, so `{(a2 == 1 ? "" : a1 + (a2.IsWhole ? "" : " "))}x^2 + ({x2})x + {a2above} = 0`", $"`Delta = ({x2})^2 - 4({a1})({a2above}) < 0`", $"`{poly} < 0`", $"`{Factor("m", Math.Min(lo, hi))}{Factor("m", hi)} < 0`, so the critical values are `{lo}` and `{hi}`", $"`{lo} < m < {hi}`" },
                Show = See("Turn the cable. It must miss the path when it goes up, and also when it goes down.", 1, b2), Prove = See($"At `m = {hi}` the cable touches the path once. Turn it to `m = {lo}`: it touches the path again. Between these gradients they never meet.", 1, hi)
            });
            var (step, name, small) = new[] { (1, "whole numbers", 2), (2, "even numbers", 4), (2, "odd numbers", 3) }[Random.Next(3)]; int sq = step * step, best = 4 * sq - 3 * small * small;
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Prove that roots are never real", Marks = 4, Level = 4, Ask = $"This is about another equation. The numbers `a`, `b` and `c` are three positive {name} that follow each other, in this order. Prove that the roots of `ax^2 + bx + c = 0` are not real. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps { Lines = new[] { $"Let `b = n`. Then `a = n - {step}` and `c = n + {step}`, with `n >= {small}`", $"`Delta = n^2 - 4(n - {step})(n + {step})`", $"`= n^2 - 4n^2 + {4 * sq} = {4 * sq} - 3n^2`", $"But `n^2 >= {small * small}`, so `Delta <= {best}`", "So `Delta < 0`, and the roots are not real" }, Extra = new[] { $"`= n^2 - 4n^2 - {4 * sq} = -3n^2 - {4 * sq}`" } },
                Why = $"With `n` in the middle, the product `ac` is a difference of two squares: `n^2 - {sq}`. For the smallest numbers, {small - step}, {small} and {small + step}, `Delta = {best}`. For larger numbers it is even smaller."
            });
        }
        static string Rest0(int mid) => Sum((1, "x^2"), (mid, "x"));
    }
}
