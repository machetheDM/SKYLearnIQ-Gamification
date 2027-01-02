using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 1, functions. A sports club draws its logo with two graphs: the exponential g(x) = bˣ + c and the hyperbola
    /// f(x) = k/x + c, which share the asymptote y = c. With c = −bᵐ and k = m·bᵐ both graphs cut the x-axis at (m ; 0), so f is
    /// above g only for 0 &lt; x &lt; m. The learner reads intercepts, asymptotes and the range, finds k, compares the graphs and names
    /// an axis of symmetry.
    /// </summary>
    public class ClubLogo10 : MathsProblem, IGrade10
    {
        int b, m, c, k; Plane plane; Curve curveF, curveG, axisLine; Outline asym, cut; Spot sD, sP, sF, sG; Name nameF, nameG;
        LabSlider x; Question kQ, above, axisQ; bool showCut, showAxis;

        public override string Id => "exam-g10-functions-club-logo";
        public override string Title => "The club logo";
        public override string Topic => "Functions";
        public override string Aim => "Two graphs make a logo: an exponential graph and a hyperbola with the same asymptote. Read them, find k, and see where one is above the other.";
        double G(double v) => Math.Pow(b, v) + c; double F(double v) => k / v + c;
        public override string[] Problem => new[]
        {
            "A netball club in Soweto draws its new logo on a grid with two graphs.",
            $"The blue graph is `g(x) = {b}^x {(c < 0 ? "-" : "+")} {Math.Abs(c)}`. The red graph is the hyperbola `f(x) = k/x {(c < 0 ? "-" : "+")} {Math.Abs(c)}`, and it passes through D(−{m} ; {2 * c}).",
            "The two graphs have the same horizontal asymptote."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P1, question 4", "Hudson Park HS November 2019 Grade 10 P1 (a hyperbola and an exponential graph)", "Johan Jurgens HS November 2025 Grade 10 P1 (a hyperbola)" };
        public override string Model => "The logo uses only the part of the grid on the board. The graphs go on beyond it.";
        public override string[] DataSheet => new[] { "`y = a/x + q` has the asymptotes `x = 0` and `y = q`.", "`y = ab^x + q` has the asymptote `y = q`." };

        protected override void Build()
        {
            var pick = new[] { (2, 1), (2, 2), (3, 1) }[Random.Next(3)]; (b, m) = pick; c = -(int)Math.Pow(b, m); k = m * -c;
            Scene.Room = "FunctionsStudio";
            double low = 2 * c - 2, top = 6, uy = 0.62 * 10 / (top - low);
            plane = new Plane(Scene, -5, 5, low, top, 0.62, uy, new V3(0, -low * uy + 0.4, 0)) { StepX = 1, StepY = top - low > 14 ? 2 : 1 };
            curveG = plane.Curve("2563EB", G); curveG.Pixels = 5; curveF = plane.Curve("DC2626", F); curveF.Pixels = 5;
            asym = plane.Line("64748B", (-5, c), (5, c)); asym.Dashed = true; asym.Pixels = 3; axisLine = plane.Curve("9333EA", v => v + c); axisLine.Dashed = true; axisLine.Pixels = 3;
            cut = plane.Line("16A34A"); cut.Pixels = 6; sF = plane.Spot("DC2626", 0, 0); sG = plane.Spot("2563EB", 0, 0);
            sD = plane.Spot("0F172A", -m, 2 * c, "D", 180); sP = plane.Spot("0F172A", m, 0, "P", 60);
            nameG = plane.Name("`g`", -3.5, G(-3.5), 90, "1D4ED8"); nameF = plane.Name("`f`", 3.6, F(3.6), 90, "B91C1C");
            x = Slider("x", "The line `x = t`", -4, 4, 0.25, m / 2.0); x.Visible = () => showCut;
            Ask();
            Formula = () => $"`g(x) = {b}^x - {-c}` and `f(x) = {(kQ.Closed ? k.ToString() : "k")}/x - {-c}`";
            Read("f(t) and g(t)", () => kQ.Closed && Math.Abs(x.Value) > 1e-9 ? $"{Num(Math.Round(F(x.Value), 2))} ; {Num(Math.Round(G(x.Value), 2))}" : "?");
            Message = "Look at the two graphs. Which line do both of them come close to?";
        }

        protected override void Pose(double dt)
        {
            plane.Fill(64, 62); double v = x.Value; bool on = showCut && Math.Abs(v) > 1e-9;
            cut.Visible = sF.Visible = sG.Visible = on; if (on) { cut.To((v, F(v)), (v, G(v))); sF.X = v; sF.Y = F(v); sG.X = v; sG.Y = G(v); }
            curveF.Visible = nameF.Visible = true; axisLine.Visible = showAxis; sP.Name.Text = above.Closed || kQ.Closed ? "P" : "?";
        }

        void Clear() { showCut = showAxis = false; }
        Action Look(string say, Action also = null) => () => { Clear(); also?.Invoke(); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "The y-intercept of an exponential graph", Marks = 1, Level = 1, Ask = "Write down the coordinates of the `y`-intercept of `g`.", Reply = Reply.Point($"(0 ; {1 + c})"),
                Slips = { new Slip { Code = "power-zero-is-zero", Typed = () => $"(0 ; {c})", Help = $"`{b}^0 = 1`, not 0." } },
                Working = () => new[] { $"`g(0) = {b}^0 - {-c} = {1 + c}`" }, Show = Look("Where does the blue graph cross the `y`-axis?")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "The asymptote of an exponential graph", Marks = 1, Level = 1, Ask = "Write down the equation of the horizontal asymptote of `g`.", Reply = Reply.Equation($"y = {c}", "y"),
                Slips = { new Slip { Code = "x-axis", Typed = () => "y = 0", Help = $"The graph `{b}^x` is moved down {-c}, and so is its asymptote." } },
                Working = () => new[] { $"`y = {c}`" }, Show = Look("The grey dashed line is the asymptote. The blue graph comes close to it, but never reaches it.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "The range of an exponential graph", Marks = 2, Level = 2, Ask = "Write down the range of `g`.", Reply = Reply.Interval($"y > {c}"),
                Slips = { new Slip { Code = "asymptote-included", Typed = () => $"y >= {c}", Help = "The graph never reaches its asymptote." }, new Slip { Code = "below", Typed = () => $"y < {c}", Help = "The blue graph is above its asymptote." } },
                Working = () => new[] { $"`y > {c}`, or `y in ({c} ; oo)`" }
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "The x-intercept of an exponential graph", Marks = 2, Level = 2, Ask = "Calculate the coordinates of P, the `x`-intercept of `g`.", Reply = Reply.Point($"({m} ; 0)"),
                Slips = { new Slip { Code = "swapped", Typed = () => $"(0 ; {m})", Help = "On the `x`-axis, `y = 0`." } },
                Working = () => new[] { $"`0 = {b}^x - {-c}`", $"`{b}^x = {-c} = {b}^{m}`", $"`x = {m}`, so P({m} ; 0)" },
                Show = Look("P is where the blue graph crosses the `x`-axis. There `g(x) = 0`.")
            });
            Questions.Add(kQ = new Question
            {
                Number = "1.5", Concept = "A point on a hyperbola gives k", Marks = 2, Level = 2, Ask = "Use D to calculate the value of `k`.", Reply = Reply.Exact(k.ToString()),
                Slips = { new Slip { Code = "asymptote-left-out", Typed = () => (-2 * c * m).ToString(), Help = $"Keep the `{c}` in the equation: `{2 * c} = k/(-{m}) - {-c}`." } },
                Working = () => new[] { $"`{2 * c} = k/(-{m}) - {-c}`", $"`{c} = k/(-{m})`", $"`k = {k}`" }, Show = Look("D is on the red graph, so its coordinates make the equation of `f` true.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "The x-intercept of a hyperbola", Marks = 2, Level = 2, Ask = "Show that the graph of `f` also passes through P. Write down the coordinates of the `x`-intercept of `f`.", Reply = Reply.Point($"({m} ; 0)"),
                Slips = { new Slip { Code = "sign-of-k", Typed = () => $"(-{m} ; 0)", Help = $"Solve `0 = {k}/x - {-c}`: then `x = {k}/{-c}`." } },
                Working = () => new[] { $"`0 = {k}/x - {-c}`", $"`{-c}x = {k}`", $"`x = {m}`, the same point P" }
            });
            Questions.Add(above = new Question
            {
                Number = "1.7", Concept = "Where one graph is above the other", Marks = 3, Level = 3, Ask = "For which values of `x` is `f(x) > g(x)`?", Reply = Reply.Interval($"0 < x < {m}"),
                Slips = { new Slip { Code = "left-branch", Typed = () => $"x < {m}", Help = "For negative `x` the red graph is below its asymptote, and the blue graph is above it." }, new Slip { Code = "past-P", Typed = () => $"x > {m}", Help = "Past P the blue graph is the higher one." } },
                Working = () => new[] { "For `x < 0`: `f(x) < " + c + " < g(x)`", $"The graphs meet at P, where `x = {m}`", $"`0 < x < {m}`" },
                Show = Look("Move the line `x = t`. Where is the red point above the blue one?", () => showCut = true), Prove = Look("To the left of the `y`-axis the red graph is below the asymptote and the blue graph is above it.", () => { showCut = true; x.Value = -2; })
            });
            Questions.Add(axisQ = new Question
            {
                Number = "1.8", Concept = "An axis of symmetry of a hyperbola", Marks = 2, Level = 3, Ask = "One axis of symmetry of `f` has a positive gradient. Write down its equation.", Reply = Reply.Equation($"y = x {(c < 0 ? "-" : "+")} {Math.Abs(c)}", "y"),
                Slips = { new Slip { Code = "negative-gradient", Typed = () => $"y = -x - {-c}", Help = "That axis has gradient `-1`. The question asks for the one with gradient 1." }, new Slip { Code = "through-origin", Typed = () => "y = x", Help = $"The axes of symmetry go through the point where the asymptotes cross, (0 ; {c})." } },
                Working = () => new[] { $"The asymptotes cross at (0 ; {c})", $"`y = x - {-c}`" },
                Show = Look("The two halves of the red graph fold onto each other along a line through the point where the asymptotes cross."), Prove = Look("Fold along the purple line: the red graph falls onto itself.", () => showAxis = true)
            });
            Clear();
        }
    }
}
