using System;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11. The jump of a dolphin is the parabola f(x) = A(x − p)² + q, with its turning point D and its y-intercept B given. The surface of the sea is the
    /// x-axis, so the graph goes on under the water. A straight fishing line g goes into the sea at the x-intercept A and meets the path of the dolphin again at E. The learner finds the equation of f, an average gradient, E, where g(x)/f(x) has a sign
    /// (A is left out: g and f are both 0 there), k for roots of f(x) = k with opposite signs, c for a tangent line, and the line through D perpendicular to g.
    /// The dolphin moves along its path with x, and arrows from the surface show f(x) and g(x).
    /// </summary>
    public class DolphinLine : MathsProblem, IMathsGrade
    {
        public int Grade => 11;
        const string Water = "1D4ED8", Rail = "B45309", Sea = "0E7490", Touch = "7C3AED", Across = "0F766E", Good = "10B981", InkF = "7DB4FF", InkG = "FBBF24"; const double Wide = 14.5, High = 10.2;
        Fraction A; int r, p, s, n; bool less, roots;   // roots: the problem gives A, N and B in place of D and B;          // f has the roots p ± r, E is at x = p + s, the tangent has the gradient n; less: the question asks g(x)/f(x) < 0
        Fraction Q => -A * (r * r); Fraction B => A * (p * p) + Q; int Xa => p - r; int Xn => p + r; int Xe => p + s; Fraction Ye => A * (s * s - r * r); Fraction M => A * (s - r); Fraction K => -M * Xa;
        Fraction C => Q - n * p - new Fraction(n * n) / (4 * A); Fraction Xt => p + new Fraction(n) / (2 * A); Fraction Steep => -1 / M; Fraction Cut => Q - Steep * p;
        double F(double x) => A.Value * (x - p) * (x - p) + Q.Value; double G(double x) => M.Value * x + K.Value; double T(double x) => n * x + C.Value; double L(double x) => Steep.Value * x + Cut.Value;
        string TextF => Poly("x", A, -2 * p * A, B); string TextG => Sum((M, "x"), (K, "")); string Set(bool negative) => (Math.Sign(M.Top) * Math.Sign(A.Top) > 0) == negative ? $"x < {Xa} or {Xa} < x < {Xn}" : $"x > {Xn}";

        Plane plane; Curve f, g, tangent, across; Outline upF, upG; readonly Outline[] bars = new Outline[2]; Spot sA, sN, sD, sB, sE, sT, buoy; Name nameF, nameG; Prop dolphin; LabSlider x;
        double x0, x1, y0, y1; Question equation, meet, quotient; bool touch, right;

        public override string Id => "exam-functions-g11-dolphin-line";
        public override string Title => "The dolphin and the fishing line";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "The path of a jumping dolphin is a parabola, and a fishing line is a straight line. Find the equation of the parabola from its turning point, where the line meets it again, a quotient inequality, a tangent and a perpendicular line.";
        public override string[] Problem => new[]
        {
            roots ? $"Off the coast at Plettenberg Bay a dolphin jumps out of the sea. Its path is the graph of the parabola `f`, which cuts the `x`-axis at `A({Xa} ; 0)` and `N({Xn} ; 0)`, and the `y`-axis at `B{Point(0, B)}`. D is the turning point. On both axes 1 unit is 1 m."
                : $"Off the coast at Plettenberg Bay a dolphin jumps out of the sea. Its path is the graph of the parabola `f`. The turning point is `D{Point(p, Q)}`, and the graph cuts the `y`-axis at `B{Point(0, B)}`. On both axes 1 unit is 1 m.",
            roots ? "The surface of the sea is the `x`-axis, so A and N are where the dolphin leaves the water and goes back in." : "The surface of the sea is the `x`-axis. The dolphin leaves the water at A and goes back in at N, or the other way round, with A to the left of N.",
            $"A straight fishing line from a boat is the graph of `g(x) = {TextG}`. It goes into the sea at A and meets the path of the dolphin again at E.",
            "Under the water the dolphin still follows the graph of `f`."
        };
        public override string[] PastPapers => new[] { "Eastern Cape Grade 11 November 2023 P1, question 7", "Eastern Cape Grade 11 November 2024 P1, question 6", "Gauteng Grade 11 November 2023 P1, question 8", "Gauteng Grade 11 November 2022 P1, question 7", "DBE Grade 11 November 2019 P1, question 6" };
        public override string Model => "A real dolphin does not follow one parabola under the water, and a fishing line sags a little. Here both are exact graphs. The dolphin is drawn larger than a real one would be.";
        public override string[] DataSheet => new[] { "`y = a(x - p)^2 + q` has the turning point `(p ; q)`", "`\"average gradient\" = (f(x_2) - f(x_1))/(x_2 - x_1)`", "`Delta = b^2 - 4ac`", "`m_1 * m_2 = -1` for perpendicular lines" };

        void Choose()
        {
            do
            {
                var pick = new[] { (new Fraction(-1), 2), (new Fraction(-1), 3), (new Fraction(-2), 1), (new Fraction(-2), 2), (new Fraction(-3), 1), (new Fraction(-1, 2), 4) }[Random.Next(6)]; A = pick.Item1; r = pick.Item2;
                p = Random.Next(-4, 5); s = Random.Next(-r + 1, r + 4); n = Random.Next(1, 4) * (Random.Next(2) * 2 - 1); less = Random.Next(2) == 0; roots = Random.Next(2) == 0;
            } while (p == 0 || p == r || p == -r || s == 0 || s == r || Xe == 0 || Math.Abs(Ye.Value) > 12 || n == M || M.Top == 0 || Xt == Xa || Xt == Xn || Cut.Top == 0 || K == B || C == Q || C == Xt || Cut == B || -A * (new Fraction(Xe - Xa) / 2) * (new Fraction(Xe - Xa) / 2) == Xa + new Fraction(Xe - Xa) / 2 || Ye == Xe || Math.Abs(C.Value) > 14 || Math.Abs(Cut.Value) > 14 || B.Value < -8 || Ye.Value < -8);
            double lo = new[] { Xa, Xe, 0, Xt.Value }.Min(), hi = new[] { Xn, Xe, 0, Xt.Value }.Max(); x0 = Math.Floor(lo - 1.5); x1 = Math.Ceiling(hi + 1.5);
            double bottom = new[] { 0, Ye.Value, B.Value, -3 }.Min(), top = new[] { Q.Value, B.Value, 0 }.Max(); y0 = Math.Floor(bottom - 1.2); y1 = Math.Ceiling(top + 2.2);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsSea"; double ux = Wide / (x1 - x0), uy = High / (y1 - y0);
            plane = new Plane(Scene, x0, x1, y0, y1, ux, uy, new V3(-(x0 + x1) / 2 * ux, 0, 0)) { StepX = 1, StepY = (y1 - y0) > 16 ? 2 : 1, BoardAlpha = 0.6 };
            for (int i = 0; i < 2; i++) { bars[i] = plane.Line(Good); bars[i].Pixels = 9; }
            f = plane.Curve(Water, F); f.Pixels = 5; g = plane.Curve(Rail, G); g.Pixels = 4.5; tangent = plane.Curve(Touch, T); tangent.Pixels = 3.5; tangent.Dashed = true; across = plane.Curve(Across, L); across.Pixels = 3.5; across.Dashed = true;
            upF = plane.Line(Water); upG = plane.Line(Rail); upF.Arrow = upG.Arrow = true; upF.Pixels = upG.Pixels = 4.5;
            sA = plane.Spot("0F172A", Xa, 0, roots ? $"`A({Xa} ; 0)`" : "A", -135); sN = plane.Spot("0F172A", Xn, 0, roots ? $"`N({Xn} ; 0)`" : "N", -45); sD = plane.Spot("0F172A", p, Q.Value, roots ? "D" : $"`D{Point(p, Q)}`", p > 0 ? 30 : 150); sB = plane.Spot("0F172A", 0, B.Value, $"`B{Point(0, B)}`", p > 0 ? 180 : 0);
            sE = plane.Spot(Rail, Xe, Ye.Value, "E", M.Top > 0 ? -45 : 45); sT = plane.Spot(Touch, Xt.Value, F(Xt.Value), "", 90);
            double a = p + r * 0.55, b = x1 - 0.9; nameF = plane.Name("`f`", a, F(a), 45, Water); nameG = plane.Name("`g`", b, G(b), M.Top > 0 ? 135 : -135, Rail);
            dolphin = Scene.Add("FunctionsDolphin"); dolphin.Scale = 0.6; buoy = plane.Spot(Sea, 0, 0, "", 90);
            x = Slider("x", "The dolphin, at `x`", Math.Ceiling(x0 * 4 + 1) / 4, Math.Floor(x1 * 4 - 1) / 4, 0.25, p - 0.5); Ask(); x.Format = v => equation.Closed ? Text.Num(v) : "?";
            Formula = () => equation.Closed ? $"`f(x) = col({InkF} ; {TextF})` and `g(x) = col({InkG} ; {TextG})`" : $"`f(x) = col({InkF} ; a(x - p)^2 + q)` and `g(x) = col({InkG} ; {TextG})`";
            Read("The dolphin", () => equation.Closed ? $"`f(x) = {Text.Num(F(x.Value), 2)}`" : "`f(x) = ?`"); Read("The fishing line", () => $"`g(x) = {Text.Num(G(x.Value), 2)}`");
            ReadAfter(quotient, "`g(x)/f(x)`", () => Math.Abs(F(x.Value)) < 1e-9 ? "no value" : Text.Num(G(x.Value) / F(x.Value), 2));
            Clear(); Message = "Move the dolphin along its path. The blue arrow from the surface is f(x) and the orange arrow is g(x). Where do they point up, and where down?";
        }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 62); plane.Numbers = plane.Grid = equation.Closed; double v = x.Value, off = 3.5 * plane.Pixel / plane.UnitX; double In(double z) => Math.Max(y0, Math.Min(y1, z));
            dolphin.Visible = plane.Inside(v, F(v)); dolphin.At = plane.At(v, F(v)) + plane.Face * 0.3; dolphin.Turn = new V3(0, 0, Math.Atan(2 * A.Value * (v - p) * plane.UnitY / plane.UnitX) * 180 / Math.PI); buoy.To(v, 0);
            upF.To((v - off, 0), (v - off, In(F(v)))); upG.To((v + off, 0), (v + off, In(G(v)))); upF.Visible = Math.Abs(F(v)) > (y1 - y0) * 0.012; upG.Visible = Math.Abs(G(v)) > (y1 - y0) * 0.012;
            sE.Visible = sE.Name.Visible = meet.Closed; tangent.Visible = sT.Visible = touch; across.Visible = right;
        }
        void Clear() { touch = right = false; foreach (var o in bars) o.Visible = false; }
        Action Walk(string say, double at, Action also = null) => () => { Clear(); x.Value = Math.Max(x.Min, Math.Min(x.Max, Math.Round(at * 4) / 4)); also?.Invoke(); Message = say; };
        void Bars(string set)
        {
            var parts = set.Split(new[] { " or " }, StringSplitOptions.None).Select(NumberLine.Read).ToArray();
            for (int i = 0; i < parts.Length && i < bars.Length; i++) { var piece = parts[i].Pieces[0]; bars[i].To((Math.Max(x0, piece.Low), 0), (Math.Min(x1, piece.High), 0)); bars[i].Visible = true; }
        }

        void Ask()
        {
            string form = $"y = {(A == -1 ? "-" : $"{A}")}({Shift("x", p)})^2 + {Q}";
            Questions.Add(equation = new Question
            {
                Number = "1.1", Concept = "Equation of a parabola from its turning point or its roots, and a point", Marks = 3, Level = 2, Ask = "Determine the equation of `f` in the form `y = ax^2 + bx + c`.", Reply = Reply.Equation($"y = {TextF}", "y"),
                Slips =
                {
                    new Slip { Code = roots ? "sign-of-roots" : "sign-of-p", Typed = () => $"y = {Poly("x", A, 2 * p * A, B)}", Help = roots ? $"The graph cuts the `x`-axis at `x = {Xa}`, so one factor is `{Factor("x", Xa)}`. Check the sign in each factor." : $"The turning point has `x = {p}`. Which sign does `{p}` have inside the bracket `(x - p)`?" },
                    roots ? new Slip { Code = "forgot-a", Typed = () => $"y = {Poly("x", 1, -2 * p, p * p - r * r)}", Help = "`y = (x - x_1)(x - x_2)` is only one of many parabolas through A and N. Use B to find `a` in `y = a(x - x_1)(x - x_2)`." }
                        : new Slip { Code = "constant-is-q", Typed = () => $"y = {Poly("x", A, -2 * p * A, Q)}", Help = $"`{Q}` is the height of D, not the `y`-intercept. Multiply out the square." },
                    new Slip { Code = "sign-of-a", Typed = () => $"y = {Poly("x", -A, 2 * p * A, Q - A * (p * p))}", Help = "The path opens downwards. Which sign must `a` have? Check your equation at B." }
                },
                Working = () => roots
                    ? new[] { $"`y = a{Factor("x", Xa)}{Factor("x", Xn)}`", $"`B{Point(0, B)}`: `{B} = a({-Xa})({-Xn})`, so {(Xa * Xn == 1 ? $"`a = {A}`" : $"`{Xa * Xn}a = {B}` and `a = {A}`")}", $"`y = {(A == -1 ? "-" : $"{A}")}({Poly("x", 1, -2 * p, p * p - r * r)})`", $"`y = {TextF}`" }
                    : new[] { $"`y = a({Shift("x", p)})^2 + {Q}`", $"`B{Point(0, B)}`: `{B} = a({-p})^2 + {Q}`, so {(p * p == 1 ? $"`a = {A}`" : $"`{p * p}a = {B - Q}` and `a = {A}`")}", $"`{form}`", $"`y = {TextF}`" },
                Show = Walk(roots ? "You know where the path cuts the surface, so you know the two factors. Which other point of the path is given?" : "You know the turning point D, so you know p and q. Which other point of the path is given?", 0), Prove = Walk($"Put x = 0 into your equation: you get {Say(B.Value)}, the height of B.", 0)
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Average gradient of a parabola between two points", Marks = 2, Level = 2, Ask = roots ? "Calculate the average gradient of `f` between A and D, the turning point." : "Calculate the average gradient of `f` between A and D.", Reply = Reply.Exact(Q / r),
                Follow = () => After(equation, own => { var fo = FunctionsReadLine(own); double ya = fo(Xa), yd = fo(p); return Reply.Exact(Num((yd - ya) / (p - Xa), 6)); }),
                Slips = { new Slip { Code = "run-over-rise", Typed = () => $"{new Fraction(r) / Q}", Help = "The average gradient is the change in `y` divided by the change in `x`." }, new Slip { Code = "sign-of-gradient", Typed = () => $"{-Q / r}", Help = "From A to D the path goes up. Is the gradient positive or negative?" } },
                Working = () => new[] { roots ? $"`x_D = ({Xa} + {Sub(Xn)})/2 = {p}` and `y_D = f({p}) = {Q}`, so `D{Point(p, Q)}`" : $"`A({Xa} ; 0)` and `D{Point(p, Q)}`", $"`\"average gradient\" = ({Q} - 0)/({p} - {Sub(Xa)}) = {Q / r}`" },
                Show = Walk("Move the dolphin from A to D. How much higher does it get, and how far does it move along the surface?", Xa), Prove = Walk($"From A to D the dolphin rises {Say(Q.Value)} m over {r} m along the surface.", p)
            });
            Questions.Add(meet = new Question
            {
                Number = "1.3", Concept = "Where a line meets a parabola again", Marks = 4, Level = 2, Ask = "Calculate the coordinates of E.", Reply = Reply.Point(Xe, Ye),
                Follow = () => After(equation, own => { var (aa, bb, cc) = Quad(own); bb -= M.Value; cc -= K.Value; double d = bb * bb - 4 * aa * cc; if (Math.Abs(aa) < 1e-9 || d < 0) return null; var us = new[] { (-bb - Math.Sqrt(d)) / (2 * aa), (-bb + Math.Sqrt(d)) / (2 * aa) }.Where(u => Math.Abs(u - Xa) > 1e-6).ToArray(); return us.Length != 1 ? null : Reply.Point($"({Num(us[0], 6)} ; {Num(G(us[0]), 6)})", 2); }),
                Slips = { new Slip { Code = "gave-A", Typed = () => Point(Xa, 0), Help = "A is also a place where the fishing line meets the path. E is the other one." }, new Slip { Code = "gave-N", Typed = () => Point(Xn, 0), Help = "N is where the path meets the surface. E is on the fishing line." }, new Slip { Code = "swapped-coordinates", Typed = () => Point(Ye, new Fraction(Xe)), Help = "Write the `x`-coordinate first, then the `y`-coordinate." } },
                Working = () => new[] { $"`{TextF} = {TextG}`", $"`{Poly("x", A, -2 * p * A - M, B - K)} = 0`", $"`{(A == 1 ? "" : A == -1 ? "-" : $"{A}")}{Factor("x", Xa)}{Factor("x", Xe)} = 0`, so `x = {Xa}` or `x = {Xe}`", $"`y = g({Xe}) = {Ye}`, so `E{Point(Xe, Ye)}`" },
                Show = Walk("The fishing line meets the path at A and once more. At E the two arrows are the same. Where?", Xe + (Xe > Xa ? 0.75 : -0.75)), Prove = Walk($"The dolphin is at E: f(x) = g(x) = {Say(Ye.Value)} here.", Xe)
            });
            string own1 = Set(less), other = Set(!less);
            Questions.Add(quotient = new Question
            {
                Number = "1.4", Concept = "Where a quotient of two graphs is positive or negative", Marks = 3, Level = 4, Uses = new[] { "x" }, Ask = $"For which values of `x` is `g(x)/f(x) {(less ? "<" : ">")} 0`?", Reply = Reply.Interval(own1),
                Slips =
                {
                    new Slip { Code = "wrong-side", Typed = () => other, Help = $"There `g(x)/f(x)` is {(less ? "positive" : "negative")}. The arrows point the same way when the quotient is positive." },
                    new Slip { Code = "forgot-the-hole", Typed = () => own1.Contains(" or ") ? $"x < {Xn}" : $"x >= {Xn}", Help = $"At A both `f(x)` and `g(x)` are 0. A fraction with 0 below has no value. At N, `f(x) = 0`." },
                    new Slip { Code = "used-f-only", Typed = () => (A.Top < 0) == less ? $"x < {Xa} or x > {Xn}" : $"{Xa} < x < {Xn}", Help = "That is where `f(x)` has this sign. The sign of `g(x)` counts too." }
                },
                Working = () => new[] { $"`f(x) = 0` at A and at N, so the quotient has no value at `x = {Xa}` and `x = {Xn}`.", $"The arrows point {(less ? "different ways" : "the same way")} for {Each(own1)}." },
                Show = Walk("Move the dolphin along its whole path. Where do the blue and the orange arrows point the same way, and where different ways? What happens at A?", x0 + 1), Prove = Walk($"On the green parts of the surface g(x)/f(x) is {(less ? "negative" : "positive")}. At A it has no value.", Xa, () => Bars(own1))
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Values of k for roots with opposite signs", Marks = 2, Level = 3, Ask = "For which values of `k` does `f(x) = k` have two real roots of opposite signs?", Reply = Reply.Interval($"k < {B}"),
                Slips = { new Slip { Code = "only-two-roots", Typed = () => $"k < {Q}", Help = "That gives two roots. Must they have opposite signs? Look at where the line `y = k` cuts the path." }, new Slip { Code = "equal-included", Typed = () => $"k <= {B}", Help = $"When `k = {B}` one root is `x = 0`, which is neither positive nor negative." }, new Slip { Code = "sign-reversed", Typed = () => $"k > {B}", Help = "Draw the line `y = k` across the path. Where must it be to cut the path on both sides of the `y`-axis?" } },
                Working = () => new[] { "The line `y = k` must cut the path once left of the `y`-axis and once right of it.", $"That happens below B: `k < {B}`" },
                Show = Walk("Think of a horizontal line y = k across the path. Move it down from D. When do its two cuts lie on different sides of the y-axis?", 0), Prove = Walk($"Below B, at y = {Say(B.Value)}, a horizontal line cuts the path once left and once right of the y-axis.", 0)
            });
            Fraction b2 = -2 * p * A - n, c2 = B; string under = $"({b2})^2 - 4({A})({c2} - c)";
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "A line that touches a parabola", Marks = 4, Level = 3, Ask = $"A second fishing line, `y = {n}x + c`, touches the path of the dolphin at one point. Calculate the value of `c`.", Reply = Reply.Exact(C),
                Follow = () => After(equation, own => { var (aa, bb, cc) = Quad(own); bb -= n; return Math.Abs(aa) < 1e-9 ? null : Reply.Exact(Num(cc - bb * bb / (4 * aa), 6)); }),
                Slips = { new Slip { Code = "gave-x-of-touch", Typed = () => $"{Xt}", Help = "That is where the line touches. The question asks for `c`." }, new Slip { Code = "forgot-n", Typed = () => $"{Q}", Help = $"The line has the gradient `{n}`: take `{n}x` to the other side before you use the discriminant." } },
                Working = () => new[] { $"`{TextF} = {n}x + c`, so `{Poly("x", A, b2, c2)} - c = 0`", "One point: `Delta = 0`", $"`{under} = 0`", $"`c = {C}`" },
                Show = Walk("A line that only touches the path meets it in one point. What does that say about the discriminant of the equation f(x) = nx + c?", Xt.Value, () => touch = false), Prove = Walk($"The dashed purple line touches the path at x = {Say(Xt.Value)} and nowhere else.", Xt.Value, () => touch = true)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Line through a point, perpendicular to another line", Marks = 3, Level = 2, Ask = "Determine the equation of the straight line through D that is perpendicular to the fishing line `g`. Write it in the form `y = mx + c`.", Reply = Reply.Equation($"y = {Sum((Steep, "x"), (Cut, ""))}", "y"),
                Slips = { new Slip { Code = "same-gradient", Typed = () => $"y = {Sum((M, "x"), (Q - M * p, ""))}", Help = "That line is parallel to `g`. A perpendicular line has `m_1 * m_2 = -1`." }, new Slip { Code = "through-B", Typed = () => $"y = {Sum((Steep, "x"), (B, ""))}", Help = "The gradient is right, but the line must go through D. Substitute the coordinates of D to find `c`." } },
                Working = () => new[] { $"`m_g = {M}`, so {(M.IsWhole && Math.Abs(M.Top) == 1 ? $"`m = {Steep}`" : $"`m = -1/{Sub(M)} = {Steep}`")}", $"`{Q} = {Steep}({p}) + c`, so `c = {Cut}`", $"`y = {Sum((Steep, "x"), (Cut, ""))}`" },
                Show = Walk("The line must go through D, and make a right angle with the fishing line. What is the product of the two gradients?", p), Prove = Walk("The dashed green line goes through D, and the product of the two gradients is −1. The units on the two axes are not the same length here, so the right angle does not look square.", p, () => right = true)
            });
            Fraction half = new Fraction(Xe - Xa) / 2, middle = Xa + half, most = -A * half * half;
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Greatest vertical distance between a parabola and a line", Marks = 3, Level = 3, Ask = $"Between A and E the path of the dolphin is above the fishing line. Calculate the greatest vertical distance between the path of the dolphin and the fishing line there.", Reply = Reply.Exact(most),
                Follow = () => After(equation, own => { var (aa, bb, cc) = Quad(own); bb -= M.Value; cc -= K.Value; return aa >= -1e-9 ? null : Reply.Exact(Num(cc - bb * bb / (4 * aa), 6)); }),
                Slips = { new Slip { Code = "gave-the-x", Typed = () => $"{middle}", Help = $"That is where the distance is greatest. Put it into `f(x) - g(x)` to find the distance." }, new Slip { Code = "height-not-distance", Typed = () => $"{A * (middle - p) * (middle - p) + Q}", Help = "That is the height of the dolphin there. The distance is `f(x) - g(x)`." } },
                Working = () => new[] { $"`f(x) - g(x) = {Poly("x", A, -2 * p * A - M, B - K)}`", $"The greatest value is at `x = ({Xa} + {Sub(Xe)})/2 = {middle}`", $"`f({middle}) - g({middle}) = {most}`" },
                Show = Walk("Move the dolphin between A and E. The gap between the two arrows is f(x) − g(x). Where is it longest?", (double)middle.Value + 0.75), Prove = Walk($"Halfway between A and E the gap is {Say(most.Value)} m, the greatest it gets.", middle.Value)
            });
        }
        /// <summary>A function from an equation "y = ..." that the learner typed.</summary>
        static Func<double, double> FunctionsReadLine(string typed) { var e = Expr.Read(typed.Substring(typed.IndexOf('=') + 1)); return v => e.At(_ => v); }
        /// <summary>a, b and c of a quadratic that the learner typed as "y = ...".</summary>
        static (double a, double b, double c) Quad(string typed) { var fo = FunctionsReadLine(typed); return ((fo(1) + fo(-1) - 2 * fo(0)) / 2, (fo(1) - fo(-1)) / 2, fo(0)); }
    }
}
