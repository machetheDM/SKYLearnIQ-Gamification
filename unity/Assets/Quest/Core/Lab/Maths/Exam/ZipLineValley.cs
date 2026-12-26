using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A valley seen from the side is the parabola f(x) = a(x − A)(x − B), and the cable of a zip line is the straight line g from A to C on the parabola.
    /// The learner moves the rider (PQ), lowers the cable (y = g(x) − n) or shifts both graphs (f(x + c) and g(x + c)).
    /// </summary>
    public class ZipLineValley : MathsProblem
    {
        const string Ground = "1D4ED8", Cable = "7C3AED", Drop = "DC2626", Lower = "0F766E", InkF = "7DB4FF", InkG = "C4A5FD"; const double Wide = 14.5, High = 10.5;
        int a2, A, B, C;                                     // twice a, the x-coordinates of A and B on the x-axis, and of C
        Fraction a => new Fraction(a2, 2); Fraction M => a * (C - B); Fraction K => -M * A; Fraction Yc => M * (C - A);     // g(x) = Mx + K
        Fraction P => new Fraction(A + B, 2); Fraction Q => -a * new Fraction((A - B) * (A - B), 4);                    // the turning point D(P ; Q)
        Fraction Mid => new Fraction(A + C, 2); Fraction Most => a * new Fraction((C - A) * (C - A), 4);                // the longest PQ, and its place
        int Low => Math.Min(A, C); int Up => Math.Max(A, C);
        double F(double x) => a.Value * (x - A) * (x - B); double G(double x) => M.Value * (x - A);
        string TextF => Poly("x", a, -a * (A + B), a * (A * B)); string TextG => Sum((M, "x"), (K, ""));

        Plane plane; Shape front, top; Curve f; Outline cable, line, lowered, drop, axis, floor; readonly Outline[] posts = new Outline[2], bars = new Outline[2]; Spot sA, sB, sC, sD, sP, sQ; Name nameF, nameG; Prop rider; Handle grip; LabChoice mode; LabSlider x, n, c;
        Question roots, turn, equation, where, longest, tangent, shifted; double x0, x1, y0, y1, ux, uy; string built = "";

        public override string Id => "exam-functions-line-parabola";
        public override string Title => "The zip line over the valley";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "A straight cable crosses a valley that has the shape of a parabola. Find intercepts, the turning point and the equation of the line, and read answers from the two graphs.";
        public override string[] Problem => new[]
        {
            $"A camp near Winterton, in the Drakensberg, has a zip line over a valley. The picture shows the valley from the side. The ground is the graph of `f(x) = {TextF}`.",
            $"The graph of `f` cuts the `x`-axis at A and B, and D is its turning point. The cable is the straight line `g`. It is fixed to the ground at A and at `C({C} ; {Yc})`.",
            "P is a point on the cable between A and C. Q is the point on the ground straight below P, so PQ is parallel to the `y`-axis.",
            "On the `x`-axis 1 unit is 50 m, and on the `y`-axis 1 unit is 10 m. Give your answers in the units of the axes."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 6", "NSC May/June 2024 P1, question 6", "NSC May/June 2023 P1, question 5" };
        public override string Model => "No real valley is a perfect parabola. A real cable hangs down a little, is less steep, and starts from a tower, so that the rider does not touch the ground near A and C. The rider is drawn much larger than a person would be.";
        public override string[] DataSheet => new[] { "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`", "`x = -b/(2a)` (axis of symmetry)", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`y - y_1 = m(x - x_1)`" };

        /// <summary>Whole numbers at A, B and C, with the y-axis between A and B, but not in the middle of anything.</summary>
        void Choose()
        {
            var all = new List<(int, int, int, int)>();
            foreach (var (k, gap, past) in new[] { (1, 6, 2), (1, 8, 2), (2, 4, 1), (2, 4, 2), (2, 5, 1), (2, 5, 2), (2, 6, 1), (4, 3, 1), (4, 4, 1) }) for (int low = 1 - gap; low < 0; low++) foreach (bool left in new[] { true, false })
            {
                int p = left ? low : low + gap, q = left ? low + gap : low, r = left ? q + past : q - past;
                if (k == 2 && low == -1 && (gap == 4 || gap == 6)) continue;               // two papers have these parabolas
                if (p + q != 0 && p + r != 0 && r != 0 && k * p * q % 2 == 0 ) all.Add((k, p, q, r));
            }
            (a2, A, B, C) = all[Random.Next(all.Count)];
        }

        protected override void Build()
        {
            Choose(); double tall = (Yc - Q).Value / 0.76; y0 = Q.Value - 0.124 * tall; y1 = y0 + tall; x0 = Math.Min(Low, B) - 2; x1 = Math.Max(Up, B) + 2; ux = Wide / (x1 - x0); uy = High / tall;
            Scene.Room = "FunctionsPass"; top = Scene.Shape("6E8F4E"); front = Scene.Shape("C9A877", 1, true);
            plane = new Plane(Scene, x0, x1, y0, y1, ux, uy, new V3(-(x0 + x1) / 2 * ux, -1 - y0 * uy, 0)) { StepX = 1, BoardAlpha = 0.42 };
            f = plane.Curve(Ground, v => F(v + Shift)); f.Pixels = 5; floor = plane.Line(Ground); floor.Pixels = 2.5; floor.Dashed = true; axis = plane.Line(Ground); axis.Pixels = 2.5; axis.Dashed = true;
            line = plane.Line(Cable); line.Pixels = 2.5; line.Dashed = true; cable = plane.Line(Cable); cable.Pixels = 4.5; lowered = plane.Line(Lower); lowered.Pixels = 4; drop = plane.Line(Drop); drop.Pixels = 4;
            for (int i = 0; i < 2; i++) { posts[i] = plane.Line("334155"); posts[i].Pixels = 2.5; posts[i].Dashed = true; bars[i] = plane.Line("10B981"); bars[i].Pixels = 9; }
            sA = plane.Spot("0F172A", A, 0, "A", A < B ? 200 : -20); sB = plane.Spot("0F172A", B, 0, "B", A < B ? -20 : 200); sC = plane.Spot("0F172A", C, Yc.Value, $"`C({C} ; {Yc})`", A < C ? 160 : 20); sD = plane.Spot("0F172A", P.Value, Q.Value, "D", -90);
            sP = plane.Spot(Cable, 0, 0, "P", A < C ? 120 : 60); sQ = plane.Spot(Ground, 0, 0, "Q", -90); nameF = plane.Name("`f`", 0, 0, A < C ? 200 : -20, Ground); nameG = plane.Name("`g`", 0, 0, 90, Cable);
            rider = Scene.Add("FunctionsExamRider");

            mode = Choice("mode", "What do you want to move?", new[] { "The rider", "The cable, straight down", "Both graphs, sideways" });
            x = Slider("x", "The rider, at `x`", x0 + 0.5, x1 - 0.5, 0.25, (A + Mid.Value) / 2); x.Visible = () => mode.Index == 0;
            n = Slider("n", "Down by `n`", 0, 15, 0.25, 0); n.Visible = () => mode.Index == 1; c = Slider("c", "`c`", Low - 1.5, Up + 1.5, 0.5, 0); c.Visible = () => mode.Index == 2;
            grip = plane.Grip("rider", "the rider", 0, 0, (u, v) => x.Set(u), 0.25, Cable); Ask();
            x.Format = v => roots.Closed ? Text.Num(v) : "?"; n.Format = v => longest.Closed ? Text.Num(v) : "?";

            Formula = () => mode.Index == 2 ? $"`f(x + c) = g(x + c)` with `c = {Num(c.Value)}`" : mode.Index == 1 ? $"`y = {(equation.Closed ? $"col({InkG} ; {TextG})" : "g(x)")} - n`" : $"`f(x) = col({InkF} ; {TextF})`" + (equation.Closed ? $" and `g(x) = col({InkG} ; {TextG})`" : "");
            ReadAfter(longest, "PQ", () => mode.Index == 0 && Over ? Text.Num(G(x.Value) - F(x.Value), 3) : "–"); Read("Places where the line meets `f`", () => mode.Index == 1 ? Meets(n.Value).ToString() : "2");
            Message = "Drag the purple circle, and the rider goes from A to C. Watch how far the ground is below the cable.";
        }

        double Shift => mode == null || mode.Index != 2 ? 0 : c.Value;
        bool Over => x.Value >= Low && x.Value <= Up;
        /// <summary>How often the lowered line meets the ground.</summary>
        int Meets(double down) => Math.Abs(down - Most.Value) < 1e-9 ? 1 : down < Most.Value ? 2 : 0;

        protected override void Pose(double dt)
        {
            int m = mode.Index; double s = Shift, half = Up - Low + 2.2; if (m == 2) plane.Window(-half, half, y0, y1); else plane.Window(x0, x1, y0, y1); plane.Fill(66, 62);
            plane.Numbers = plane.Grid = roots.Closed && turn.Closed; var middle = plane.At((plane.X0 + plane.X1) / 2, 0); string key = $"{s} {m == 2}";
            if (key != built) { built = key; double from = middle.X - 24, to = middle.X + 24, end = plane.At(0, y1).Y; double H(double u) => plane.At(0, F(plane.Of(new V3(u, 0, 0)).x + s)).Y; front.Front(H, from, to, -0.4, end, 0, 420); top.Top(H, from, to, -0.4, end, 0, 2.2, 420); }
            cable.To((A - s, 0), (C - s, Yc.Value)); line.To(Ends(v => G(v + s))); lowered.Visible = m == 1; if (m == 1) { lowered.To(Ends(v => G(v) - n.Value)); lowered.Colour = Meets(n.Value) == 1 ? "059669" : Lower; }
            sA.To(A - s, 0); sB.To(B - s, 0); sC.To(C - s, Yc.Value); sD.To(P.Value - s, Q.Value); sB.Visible = sD.Visible = m != 2; sB.Name.Visible = sD.Name.Visible = m != 2; sA.Name.Text = m == 2 ? "" : "A"; sC.Name.Text = m == 2 ? "" : $"`C({C} ; {Yc})`";
            for (int i = 0; i < 2; i++) { posts[i].Visible = m == 2; double u = (i == 0 ? A : C) - s; posts[i].To((u, i == 0 ? y0 + (y1 - y0) * 0.05 : 0), (u, i == 0 ? 0 : Yc.Value)); }
            bool ride = m == 0; double v = x.Value, p = G(v), q = F(v); sP.Visible = sQ.Visible = drop.Visible = ride && plane.Inside(v, q); sP.To(v, p); sQ.To(v, q); drop.To((v, p), (v, q)); bool apart = Math.Abs(p - q) * uy / plane.Pixel > 34; sP.Name.Visible = sQ.Name.Visible = sP.Visible && apart; sQ.Name.Side = p > q ? -90 : 90;
            grip.Visible = ride; plane.Put(grip, v, 0); double want = Math.Max(0.95, 29 * plane.Pixel), fits = Math.Abs(p - q) * uy / 2; rider.Scale = Math.Min(want, Math.Max(fits, 0.1)); rider.Visible = ride && Over && fits > want * 0.45; double near = 1 - 0.5 / Math.Max(4, Scene.Distance); var at = plane.At(v, p); rider.At = new V3(Scene.Target.X + (at.X - Scene.Target.X) * near, Scene.Target.Y + (at.Y - Scene.Target.Y) * near, -0.5); rider["Wheels"].Turn = new V3(0, 0, Math.Atan(M.Value * uy / ux) * 180 / Math.PI);
            // The letters f and g stand at the sides: f on the slope above B, or on the slope above A, and g on the cable near C.
            double far = A < C ? x0 : x1; while (F(far) > y1 * 0.72) far += A < C ? 0.05 : -0.05; nameF.To(far - s, F(far)); nameG.To(C + (A - C) * 0.24 - s, G(C + (A - C) * 0.24)); nameF.Text = m == 2 ? "`f(x + c)`" : "`f`"; nameG.Text = m == 2 ? "`g(x + c)`" : "`g`"; nameG.Side = A < C ? 135 : 45;
        }
        /// <summary>The part of a straight line inside the window.</summary>
        (double, double)[] Ends(Func<double, double> g)
        {
            double m = g(1) - g(0), k = g(0); double u = (plane.Y0 - k) / m, v = (plane.Y1 - k) / m, low = Math.Max(plane.X0, Math.Min(u, v)), high = Math.Min(plane.X1, Math.Max(u, v));
            return high > low ? new[] { (low, g(low)), (high, g(high)) } : new[] { (plane.X0, plane.Y0), (plane.X0, plane.Y0) };
        }

        void Clear() { axis.Visible = floor.Visible = bars[0].Visible = bars[1].Visible = false; }
        Action Look(int what, string say, Action also = null) => () => { Clear(); mode.Index = what; also?.Invoke(); Message = say; };
        Action Ride(double at, string say, Action also = null) => Look(0, say, () => { x.Value = Math.Round(at * 4) / 4; also?.Invoke(); });
        void Axis() { axis.To((P.Value, y0), (P.Value, y1)); axis.Visible = true; }
        void Floor() { floor.To((x0, Q.Value), (x1, Q.Value)); floor.Visible = true; }

        void Ask()
        {
            Fraction b = -a * (A + B), k = a * (A * B); string small = Poly("x", 1, -(A + B), A * B), both = Roots(A, B); int t = C > A ? 1 : -1; double early = A + 0.25 * (C - A);
            Questions.Add(roots = new Question
            {
                Number = "1.1", Concept = "x-intercepts of a parabola", Marks = 3, Level = 1, Ask = "Calculate the `x`-coordinates of A and B.", Reply = Reply.Values(both),
                Slips = { new Slip { Code = "sign-of-roots", Typed = () => Roots(-A, -B), Help = "Which `x` makes each bracket 0?" } },
                Working = () => new[] { a2 == 2 ? $"`{TextF} = 0`" : $"`{TextF} = 0`, so `{small} = 0`", $"`{Factor("x", Math.Min(A, B))}{Factor("x", Math.Max(A, B))} = 0`", $"`{both}`" },
                Show = Ride(A, "At A and at B the ground is exactly on the x-axis. How large is f(x) there?"), Prove = Ride(B, $"The rider is straight above B, at x = {Say(B)}. Put this number into f(x): you get 0.")
            });
            Questions.Add(turn = new Question
            {
                Number = "1.2", Concept = "Turning point of a parabola", Marks = 2, Level = 2, Ask = "Calculate the coordinates of D.", Reply = Reply.Point(P, Q),
                Slips = { new Slip { Code = "sign-of-axis", Typed = () => Point(-P, a * ((-P - A) * (-P - B))), Help = "The axis of symmetry is `x = -b/(2a)`. Look at the sign of `b`." }, new Slip { Code = "used-y-intercept", Typed = () => Point(P, k), Help = "That is the height at `x = 0`. Put your own `x` into `f`." } },
                Working = () => new[] { $"`x = -b/(2a) = {-b}/(2({a}))`, or half-way between A and B: `x = ({A} + {Sub(B)})/2`", $"`x = {P}` and `y = f({P}) = {Q}`, so `D{Point(P, Q)}`" },
                Show = Ride(early, "The dashed line is the axis of symmetry. How does it divide the distance from A to B?", Axis), Prove = Ride(P.Value, "D lies on the axis of symmetry, and it is the lowest point of the valley.", Axis)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Range of a parabola", Marks = 1, Level = 1, Ask = "Write down the range of `f`.", Reply = Hinted(Reply.Interval($"y >= {Q}"), "such as y > 3"), Follow = () => After(turn, s => Reply.Interval($"y >= {Num(Expr.Read(s.Substring(s.IndexOf(';') + 1).TrimEnd(' ', ')')).Value)}")),
                Slips = { new Slip { Code = "range-upside-down", Typed = () => $"y <= {Q}", Help = "Does the ground go up or down when you leave D?" }, new Slip { Code = "used-x-of-turning-point", Typed = () => $"y >= {P}", Help = "The range is about `y`. Which coordinate of D do you need?" }, new Slip { Code = "equal-left-out", Typed = () => $"y > {Q}", Help = "D itself is a point of the graph." } },
                Working = () => new[] { $"D is the lowest point, so `y >= {Q}`. In interval notation: `y elem [{Q} ; oo)`." },
                Show = Ride(early, "The dashed line goes through D. Is there ground below this line? Is there ground above it?", Floor), Prove = Ride(P.Value, $"No point of f is lower than {Say(Q.Value)}. Every larger y is on the graph.", Floor)
            });
            Questions.Add(equation = new Question
            {
                Number = "1.4", Concept = "Equation of a line through two points", Marks = 3, Level = 2, Ask = "Determine the equation of `g` in the form `y = mx + c`.", Reply = Reply.Equation($"y = {TextG}", "y"),
                Follow = () => After(roots, s => { var v = Values(s); double r = v.Length < 2 ? C : C > A ? v.Min() : v.Max(); return Math.Abs(r - Math.Round(r)) > 1e-9 || r == C ? null : Reply.Equation($"y = {Sum((Yc / (C - (int)Math.Round(r)), "x"), (-Yc / (C - (int)Math.Round(r)) * (int)Math.Round(r), ""))}", "y"); }),
                Slips = { new Slip { Code = "sign-of-c", Typed = () => $"y = {Sum((M, "x"), (-K, ""))}", Help = "The gradient is right. Substitute A again to find `c`." }, new Slip { Code = "sign-of-gradient", Typed = () => $"y = {Sum((-M, "x"), (M * A, ""))}", Help = "Does the cable go up or down from left to right?" }, new Slip { Code = "used-the-other-intercept", Typed = () => $"y = {Sum((Yc / (C - B), "x"), (-Yc / (C - B) * B, ""))}", Help = "That line goes through B and C. At which end is the cable fixed?" } },
                Working = () => new[] { $"`A({A} ; 0)` and `C({C} ; {Yc})`", $"`m = ({Yc} - 0)/({C} - {Sub(A)}) = {M}`", $"`0 = {(M == 1 ? "" : M == -1 ? "-" : $"{M}")}({A}) + c`, so `c = {K}`", $"`y = {TextG}`" },
                Show = Ride(A, "The cable is fixed at A and at C. You know both points now."), Prove = Ride(0, $"The rider is at x = 0. Here the line has its y-intercept: {Say(K.Value)}.")
            });
            Questions.Add(where = new Question
            {
                Number = "1.5", Concept = "f(x) − g(x) > 0 from the graphs", Marks = 2, Level = 2, Uses = new[] { "x" }, Ask = "For which values of `x` is `f(x) - g(x) > 0`? The line `g` also goes on past A and C.", Reply = Reply.Interval($"x < {Low} or x > {Up}"),
                Slips = { new Slip { Code = "between-the-graphs", Typed = () => $"{Low} < x < {Up}", Help = "There the cable is above the ground. Which graph must be higher if `f(x) - g(x)` is positive?" }, new Slip { Code = "ends-included", Typed = () => $"x <= {Low} or x >= {Up}", Help = "What is `f(x) - g(x)` at A and at C?" }, new Slip { Code = "used-x-intercepts", Typed = () => $"x < {Math.Min(A, B)} or x > {Math.Max(A, B)}", Help = "That is where `f(x) > 0`. Where does the graph of `f` cut the graph of `g`?" } },
                Working = () => new[] { "`f(x) - g(x) > 0` means `f(x) > g(x)`: the graph of `f` is above the graph of `g`.", $"The graphs meet at A and C, so `x < {Low}` or `x > {Up}`." },
                Show = Ride(early, "Here f(x) − g(x) is negative, because the ground is lower than the cable. Move the rider past A and past C. The dashed line is also part of g."), Prove = Look(0, "On the green parts of the x-axis the ground is higher than the line g.", () => { x.Value = Up + 0.75; bars[0].To((x0, 0), (Low, 0)); bars[1].To((Up, 0), (x1, 0)); bars[0].Visible = bars[1].Visible = true; })
            });
            Fraction pb = M - b, pc = K - k;
            Questions.Add(longest = new Question
            {
                Number = "1.6", Concept = "The longest vertical distance", Marks = 4, Level = 3, Uses = new[] { "x" }, Ask = "Calculate the maximum length of PQ.", Reply = Reply.Exact(Most, rounded: 2), Follow = () => After(equation, OwnLongest),
                Slips = { new Slip { Code = "used-turning-point", Typed = () => $"{(Fraction)(M * (P - A) - Q)}", Help = "That is PQ above D. But PQ is not longest above the lowest point of the valley. Write PQ in terms of `x` first." }, new Slip { Code = "gave-x", Typed = () => $"{Mid}", Help = "That is the `x` where PQ is longest. Now calculate PQ there." } },
                Working = () => new[] { $"`PQ = g(x) - f(x) = {TextG} - ({TextF})`", $"`PQ = {Poly("x", -a, pb, pc)}`", $"`x = -b/(2a) = {-pb}/(2({-a})) = {Mid}`", $"`PQ = {Most}` at `x = {Mid}`" },
                Show = Ride(early, "The red line is PQ. Move the rider. PQ grows, and then it shrinks again. Which height do you subtract from which?"), Prove = Ride(Mid.Value, $"The rider is at x = {Say(Mid.Value)}, half-way between A and C. PQ = {Say(Most.Value)}. Move a little to both sides: PQ gets shorter.")
            });
            Questions.Add(tangent = new Question
            {
                Number = "1.7", Concept = "A line that is moved until it is a tangent", Marks = 2, Level = 3, Uses = new[] { "n" }, Ask = "The camp lowers the whole cable by `n` units, straight down. Hence, or otherwise, determine the value of `n` if the line `y = g(x) - n` is a tangent to `f`.", Reply = Reply.Exact(Most, rounded: 2),
                Follow = () => After(longest, s => { double v = Expr.Read(s.Substring(s.IndexOf('=') + 1)).Value; return v > 0 ? Reply.Exact(Num(v, 6), rounded: 2) : null; }),
                Slips = { new Slip { Code = "sign-of-n", Typed = () => $"{-Most}", Help = "The equation already has a minus sign in front of `n`." }, new Slip { Code = "gave-the-intercept", Typed = () => $"{K - Most}", Help = "That is where the tangent cuts the `y`-axis. How far did the line move?" }, new Slip { Code = "used-depth-of-valley", Typed = () => $"{-Q}", Help = "The line does not touch the ground at D, because it is not level there." } },
                Working = () => new[] { "The line must move down until no part of it is above the ground, but it still touches the ground at one point.", $"This is where PQ is longest, so `n = {Most}`.", $"Or: `{TextF} = {TextG} - n` has equal roots, so `Delta = 0` and `n = {Most}`." },
                Show = Look(1, "The green line is the lowered cable. Lower it until it touches the ground in only one place. Where is this place?", () => n.Value = 1), Prove = Look(1, $"The line has moved {Say(Most.Value)} units down. It touches the ground at x = {Say(Mid.Value)}, where PQ was longest.", () => n.Value = Most.Value)
            });
            Questions.Add(shifted = new Question
            {
                Number = "1.8", Concept = "Roots when both graphs are shifted", Marks = 2, Level = 4, Uses = new[] { "c" }, Ask = "For which values of `c` does the equation `f(x + c) = g(x + c)` have ONE positive root and ONE negative root?", Reply = Hinted(Reply.Interval($"{Low} < c < {Up}"), "such as −1 < c < 4"),
                Slips = { new Slip { Code = "shift-direction", Typed = () => $"{-Up} < c < {-Low}", Help = "If `c` is positive, `f(x + c)` lies to the left of `f`. Test your answer with one number." }, new Slip { Code = "ends-included", Typed = () => $"{Low} <= c <= {Up}", Help = "At the ends one of the roots is 0. Is 0 positive or negative?" } },
                Working = () => new[] { $"`f(x) = g(x)` has the roots {Say(Low)} and {Say(Up)}. Both graphs move `c` units to the left, so the new roots are `{Low} - c` and `{Up} - c`.", $"`{Low} - c < 0` and `{Up} - c > 0`, so `{Low} < c < {Up}`." },
                Show = Look(2, "Both graphs have moved sideways by the same distance. The dashed lines show the two roots on the x-axis. On which side of the y-axis is each root?", () => c.Value = Math.Abs(Low) > Up ? Low - 1 : Up + 1), Prove = Look(2, $"With c = {Say(Math.Floor(Mid.Value))} there is one root on each side of the y-axis. Move c to {Say(Low)} and to {Say(Up)}: then one root is 0.", () => c.Value = Math.Floor(Mid.Value))
            });
        }
        static string Say(double v) => Quest.Text.Num(v, 3);
        static string Roots(int p, int q) => $"x = {Math.Min(p, q)} or x = {Math.Max(p, q)}";
        static Reply Hinted(Reply r, string hint) { r.Hint = hint; return r; }

        /// <summary>The longest PQ for the line that the learner found, if that line is above the ground somewhere.</summary>
        Reply OwnLongest(string typed)
        {
            var g = Expr.Read(typed.Substring(typed.IndexOf('=') + 1)); double k = g.At(_ => 0), m = g.At(_ => 1) - k; if (!Expr.Real(k) || !Expr.Real(m) || Math.Abs(g.At(_ => 3) - 3 * m - k) > 1e-9) return null;
            double b = m + a.Value * (A + B), most = k - (a * (A * B)).Value + b * b / (4 * a.Value); return most > 0 ? Reply.Exact(Num(most, 6), rounded: 2) : null;
        }
    }
}
