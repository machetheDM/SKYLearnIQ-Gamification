using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, the functions y = ax + q, y = ax² + q, y = a/x + q and y = a·bˣ + q. A laser draws a graph on the wall of the school hall
    /// for the matric dance. The learner sets the controller (the function, a and q) until the laser covers the designer's pattern, and
    /// sees what a and q do: a stretches the graph and turns it upside down, q moves it up or down, and with it the asymptote and the range.
    /// Grade 10 has no p, so every hyperbola has the y-axis as an asymptote, and every parabola has its turning point on the y-axis.
    /// </summary>
    public class LaserShowGraphs : MathsActivity, IGrade10
    {
        const string Beam = "DB2777", Grey = "64748B", Green = "16A34A", Blue = "2563EB";
        static readonly string[] Kinds = { "straight line", "parabola", "hyperbola", "exponential graph", "exponential graph" };
        class Round { public int F; public double A, Q; }
        Round[] rounds; int round; bool asked;
        Plane plane; Curve laser, ghost, other; Outline upright, level; Spot turning, mark; (double x, double y)? markAt;
        LabChoice f; LabSlider a, q;

        public override string Id => "laser-show-graphs";
        public override string Title => "The laser show";
        public override string Topic => "Functions";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Set a laser to draw the designer's graphs on the wall of the hall, and find out what `a` and `q` do to `y = ax^2 + q`, `y = a/x + q` and `y = a * b^x + q`.";
        public override string[] Method => new[]
        {
            "The grey dashed line is the designer's pattern. The pink line is the laser.",
            "Choose the kind of graph, and set `a` and `q` until the laser covers the pattern. Then record it.",
            "Watch the dashed asymptotes, the turning point and the range. Which of them does `q` move? What does a negative `a` do?",
            "Three patterns make the show. Then answer the questions."
        };
        public override string Model => "A real laser draws its line a little wide, and the wall is not endless. Here the graph is a thin line that goes on past the edge of the wall.";
        public override string[] DataSheet => new[] { "`y = ax^2 + q`: turning point `(0 ; q)`", "`y = a/x + q`: asymptotes `x = 0` and `y = q`", "`y = a * b^x + q` with `b > 0` and `b != 1`: asymptote `y = q`, `y`-intercept `(0 ; a + q)`" };

        /// <summary>The value of the function, with NaN where it is undefined.</summary>
        public static double Of(int fn, double a, double q, double x) => fn == 0 ? a * x + q : fn == 1 ? a * x * x + q : fn == 2 ? (x == 0 ? double.NaN : a / x + q) : a * Math.Pow(fn == 3 ? 2 : 0.5, x) + q;
        double Y(double x) => Of(f.Index, a.Value, q.Value, x);
        static string A(double a, string after) => (a == 1 ? "" : a == -1 ? "-" : Num(a)) + after;
        static string Plus(double q) => q == 0 ? "" : $" {(q > 0 ? "+" : "-")} {Num(Math.Abs(q))}";
        /// <summary>The function as a person writes it, such as 2x^2 - 3, -4/x + 1 or 3 * 2^x - 1.</summary>
        public static string Text(int fn, double a, double q) => fn switch
        {
            0 => A(a, "x") + Plus(q),
            1 => A(a, "x^2") + Plus(q),
            2 => (a < 0 ? "-" : "") + Num(Math.Abs(a)) + "/x" + Plus(q),
            _ => (a == 1 ? "" : a == -1 ? "-" : Num(a) + " * ") + (fn == 3 ? "2" : "(1/2)") + "^x" + Plus(q),
        };
        /// <summary>The range as the learner writes it.</summary>
        public static string Range(int fn, double a, double q) => fn == 0 ? "y elem RR" : fn == 1 ? $"y {(a > 0 ? ">=" : "<=")} {Num(q)}" : fn == 2 ? $"y != {Num(q)}" : $"y {(a > 0 ? ">" : "<")} {Num(q)}";

        static string Words(string range) => range == "y elem RR" ? "all real numbers" : range.Replace(">=", "≥").Replace("<=", "≤").Replace("!=", "≠").Replace("-", "−");

        protected override void Build()
        {
            Scene.Room = "FunctionsStudio";
            plane = new Plane(Scene, -5, 5, -8, 8, 1.3, 0.6) { StepX = 1, StepY = 2, BoardAlpha = 0.95, NameX = "`x`", NameY = "`y`" };
            ghost = plane.Curve(Grey, x => rounds == null || round > 2 || asked ? double.NaN : Of(rounds[round].F, rounds[round].A, rounds[round].Q, x)); ghost.Dashed = true; ghost.Pixels = 4;
            other = plane.Curve(Blue, x => double.NaN); other.Pixels = 4;
            laser = plane.Curve(Beam, Y); laser.Pixels = 6;
            upright = plane.Line(Green); upright.Dashed = true; upright.Pixels = 2; level = plane.Line(Green); level.Dashed = true; level.Pixels = 2;
            turning = plane.Spot(Beam, 0, 0, "turning point", 20); mark = plane.Spot(Blue, 0, 0, "", 45); mark.Name = plane.Name("", 0, 0, 45, Blue);

            f = Choice("f", "The laser draws", new[] { "`y = ax + q`", "`y = ax^2 + q`", "`y = a/x + q`", "`y = a * 2^x + q`", "`y = a * (1/2)^x + q`" });
            a = Slider("a", "`a`", -4, 4, 0.5, 1); a.Format = v => Num(v);
            q = Slider("q", "`q`", -5, 5, 0.5, 0); q.Format = v => Num(v);
            Button("back", "Back to the patterns", () => { asked = false; markAt = null; other.F = x => double.NaN; Clue(); }, true).Visible = () => asked;

            Formula = () => $"`y = {Text(f.Index, a.Value, q.Value)}`";
            Read("Range", () => $"`{Range(f.Index, a.Value, q.Value)}`");
            Read("Asymptotes", () => f.Index == 2 ? $"`x = 0` and `y = {Num(q.Value)}`" : f.Index >= 3 ? $"`y = {Num(q.Value)}`" : "none");
            Read("`y`-intercept", () => f.Index == 2 ? "none" : $"`(0 ; {Num(Y(0))})`");
            Table.Columns = new[] { new Column("Pattern", "", 0), new Column("Graph"), new Column("`a`", "", 1), new Column("`q`", "", 1), new Column("Range") }; Table.Needed = 3; Table.MaxRows = 3;

            rounds = new Round[3]; var kinds = new List<int> { 1, 2, 3 + Random.Next(2) }.OrderBy(_ => Random.Next()).ToList();
            for (int i = 0; i < 3; i++)
            {
                var r = new Round { F = kinds[i] };
                if (r.F == 1) { r.A = Pick(-2, -1, -0.5, 0.5, 1, 2); r.Q = r.A > 0 ? -Pick(1, 2, 3, 4) : Pick(1, 2, 3, 4); }
                else if (r.F == 2) { r.A = Pick(-4, -3, -2, -1, 1, 2, 3, 4); r.Q = Pick(-3, -2, -1, 1, 2, 3); }
                else { r.A = Pick(-2, -1, -0.5, 0.5, 1, 2); r.Q = Pick(-3, -2, -1, 1, 2, 3); }
                rounds[i] = r;
            }
            Clue(); Ask();
        }

        double Pick(params double[] v) => v[Random.Next(v.Length)];
        void Clue() { asked = false; Message = round > 2 ? "All three patterns are recorded. Compare `a` and `q` with the range in the table. Then answer the questions." : $"Pattern {round + 1} of 3: make the laser cover the grey dashed pattern. Then record it."; }

        protected override void Tick(double dt)
        {
            plane.Fill(66, 64); if (a.Value == 0) a.Value = 0.5;
            upright.Visible = f.Index == 2; upright.To((0, -8), (0, 8));
            level.Visible = f.Index >= 2; level.To((-5, q.Value), (5, q.Value));
            turning.Visible = turning.Name.Visible = f.Index == 1; turning.To(0, q.Value); turning.Name.Text = Scene.ScreenWide < 520 ? "TP" : "turning point";
            mark.Visible = mark.Name.Visible = asked && markAt != null; if (markAt is (double mx, double my)) { mark.To(mx, my); mark.Name.Text = $"`({Num(mx)} ; {Num(my)})`"; }
        }

        protected override Cell[] Measure()
        {
            if (asked) { Message = "Go back to the patterns first."; return null; }
            if (round > 2) { Message = "All three patterns are recorded."; return null; }
            var r = rounds[round];
            if (f.Index != r.F)
            {
                Message = r.F == 2 ? "This pattern comes in two pieces, with the `y`-axis between them. Which graph does that?"
                    : r.F == 1 ? "This pattern bends, and turns around on the `y`-axis. Which graph does that?"
                    : f.Index >= 3 ? "The pattern is an exponential graph, but it grows the other way. Try the other base."
                    : "This pattern flattens out on one side and grows fast on the other. Which graph does that?";
                return null;
            }
            if (q.Value != r.Q) { Message = r.F == 1 ? "The turning point of the laser is not where the pattern turns. Change `q`." : "The asymptote of the laser (the green dashed line) is not where the pattern flattens out. Change `q`."; return null; }
            if (a.Value != r.A) { Message = Math.Abs(a.Value) != Math.Abs(r.A) ? (r.F == 1 ? "The laser is too wide or too narrow. Compare the values at `x = 1`: there `y = a + q`." : r.F == 2 ? "Compare the values at `x = 1`: there `y = a + q`." : "Compare the values at `x = 0`: there `y = a + q`.") : "The laser is upside down against the pattern. What does a negative `a` do?"; return null; }
            var row = new Cell[] { round + 1, Kinds[r.F], r.A, r.Q, Words(Range(r.F, r.A, r.Q)) }; round++; Clue(); Message = "Recorded. " + Message; return row;
        }

        // ---- the questions
        Action Look(string say, int fn, double toA, double toQ, Func<double, double> also = null, (double, double)? point = null) => () => { asked = true; markAt = point; f.Index = fn; a.Value = toA; q.Value = toQ; other.F = also ?? (x => double.NaN); Message = say; };

        void Ask()
        {
            // 1. a parabola from its turning point and one point
            double a1 = Pick(-2, -1, 1, 2), q1 = Pick(-4, -3, -2, -1, 1, 2, 3, 4); int k1 = Random.Next(2) + 2; double r1 = a1 * k1 * k1 + q1;
            Questions.Add(new Question
            {
                Concept = "A parabola from two points", Marks = 3, Level = 2, Ask = $"The graph of `f(x) = ax^2 + q` has its turning point at `(0 ; {Num(q1)})` and passes through `({k1} ; {Num(r1)})`. Determine the equation of `f`.",
                Reply = Reply.Equation($"y = {Text(1, a1, q1)}", "y").With("f(x) =", "x", "^", "−"),
                Slips = { new Slip { Code = "forgot-q", Typed = () => $"y = {Text(1, r1 / (k1 * k1), q1)}", Help = $"`q = {Num(q1)}` is in the equation too: `{Num(r1)} = a({k1})^2 {Plus(q1).Trim()}`." }, new Slip { Code = "forgot-square", Typed = () => $"y = {Text(1, (r1 - q1) / k1, q1)}", Help = $"Substitute `x = {k1}` into `x^2`: that is {k1 * k1}, not {k1}." } },
                Working = () => new[] { $"`q = {Num(q1)}`", $"`{Num(r1)} = a({k1})^2 {Plus(q1).Trim()}`, so `{k1 * k1}a = {Num(r1 - q1)}` and `a = {Num(a1)}`", $"`f(x) = {Text(1, a1, q1)}`" },
                Show = Look("The turning point gives q. Then the other point gives a.", 1, 1, q1), Prove = Look("This graph turns at that point and passes through the other one.", 1, a1, q1, null, (k1, r1))
            });

            // 2. the x-intercepts of a parabola
            double a2 = Pick(-2, -1, 1, 2); int m2 = Random.Next(2) + 2; double q2 = -a2 * m2 * m2;
            Questions.Add(new Question
            {
                Concept = "The x-intercepts of a parabola", Marks = 2, Level = 2, Ask = $"Calculate the `x`-intercepts of `f(x) = {Text(1, a2, q2)}`.", Reply = Reply.Values($"x = {m2} or x = -{m2}"),
                Slips = { new Slip { Code = "one-root", Typed = () => $"x = {m2}", Help = "A square root has two values: a positive one and a negative one." }, new Slip { Code = "no-root-taken", Typed = () => $"x = {m2 * m2} or x = -{m2 * m2}", Help = $"`x^2 = {m2 * m2}`, so take the square root." } },
                Working = () => new[] { $"`{Text(1, a2, q2)} = 0`", $"`x^2 = {m2 * m2}`", $"`x = {m2}` or `x = -{m2}`" },
                Show = Look("The x-intercepts are where y = 0.", 1, a2, 0), Prove = Look("This graph cuts the x-axis twice.", 1, a2, q2)
            });

            // 3. the range of a parabola
            double a3 = Pick(-2, -1, -0.5, 0.5, 1, 2), q3 = Pick(-4, -3, -2, 2, 3, 4);
            Questions.Add(new Question
            {
                Concept = "The range of a parabola", Marks = 1, Level = 1, Ask = $"Write down the range of `g(x) = {Text(1, a3, q3)}`.", Reply = Reply.Interval(Range(1, a3, q3)).With("y", "≥", "≤", "−", ","),
                Slips = { new Slip { Code = "range-wrong-way", Typed = () => Range(1, -a3, q3), Help = $"Is `a = {Num(a3)}` positive or negative? Does the graph open up or down?" } },
                Working = () => new[] { $"The turning point is `(0 ; {Num(q3)})`, and the graph opens {(a3 > 0 ? "up" : "down")}", $"`{Range(1, a3, q3)}`" },
                Show = Look("Follow the laser from the turning point. Which y-values does it reach?", 1, a3, q3), Prove = Look("The graph never goes past the turning point.", 1, a3, q3)
            });

            // 4. a hyperbola through a point
            double a4 = Pick(-6, -4, -3, -2, 2, 3, 4, 6), q4 = Pick(-3, -2, -1, 1, 2, 3); int p4 = new[] { 1, 2, -1, -2 }[Random.Next(4)]; while (a4 % p4 != 0) p4 = 1; double r4 = a4 / p4 + q4;
            Questions.Add(new Question
            {
                Concept = "A hyperbola through a point", Marks = 2, Level = 2, Ask = $"The graph of `h(x) = a/x + q` has the asymptote `y = {Num(q4)}` and passes through `({p4} ; {Num(r4)})`. Determine `a`.", Reply = Reply.Exact(Num(a4)).With("−"),
                Slips = { new Slip { Code = "forgot-q", Typed = () => Num(r4 * p4), Help = $"The asymptote gives `q = {Num(q4)}`. Use it: `{Num(r4)} = a/{(p4 < 0 ? $"({p4})" : $"{p4}")} {Plus(q4).Trim()}`." } },
                Working = () => new[] { $"`q = {Num(q4)}`", $"`{Num(r4)} = a/{(p4 < 0 ? $"({p4})" : $"{p4}")} {Plus(q4).Trim()}`", $"`a = {Num(a4)}`" },
                Show = Look("The asymptote y = q is the green dashed line. The point is blue.", 2, 1, q4, null, (p4, r4)), Prove = Look("This hyperbola passes through the point.", 2, a4, q4, null, (p4, r4))
            });

            // 5. the asymptote of a hyperbola
            double a5 = Pick(-4, -3, -2, 2, 3, 4), q5 = Pick(-3, -2, -1, 1, 2, 3); while (q5 == a5) q5 = -q5;
            Questions.Add(new Question
            {
                Concept = "The asymptote of a hyperbola", Marks = 1, Level = 1, Ask = $"Write down the equation of the horizontal asymptote of `k(x) = {Text(2, a5, q5)}`.", Reply = Reply.Equation($"y = {Num(q5)}", "y").With("y", "=", "−"),
                Slips = { new Slip { Code = "asymptote-is-a", Typed = () => $"y = {Num(a5)}", Help = "`a` stretches the graph. The graph flattens out at the number that is added: `q`." }, new Slip { Code = "asymptote-upright", Typed = () => $"x = {Num(q5)}", Help = "A horizontal line has the form `y = …`" } },
                Working = () => new[] { $"`y = {Num(q5)}`" },
                Show = Look("Where does the laser flatten out, far to the left and far to the right?", 2, a5, q5), Prove = Look("The green dashed line is the asymptote.", 2, a5, q5)
            });

            // 6. the y-intercept of an exponential graph
            int f6 = 3 + Random.Next(2); double a6 = Pick(-3, -2, -1, 1, 2, 3), q6 = Pick(-3, -2, -1, 1, 2, 3); while (a6 + q6 == 0) q6 = Pick(-3, -2, -1, 1, 2, 3);
            Questions.Add(new Question
            {
                Concept = "The y-intercept of an exponential graph", Marks = 1, Level = 1, Ask = $"Write down the coordinates of the `y`-intercept of `p(x) = {Text(f6, a6, q6)}`.", Reply = Reply.Point($"(0 ; {Num(a6 + q6)})"),
                Slips = { new Slip { Code = "forgot-q", Typed = () => $"(0 ; {Num(a6)})", Help = $"`{(f6 == 3 ? "2" : "(1/2)")}^0 = 1`, so `p(0) = a + q`." }, new Slip { Code = "intercept-is-q", Typed = () => $"(0 ; {Num(q6)})", Help = "That is where the asymptote is. The graph itself crosses the `y`-axis at `p(0)`." } },
                Working = () => new[] { $"`p(0) = {Num(a6)} * 1 {Plus(q6).Trim()} = {Num(a6 + q6)}`", $"`(0 ; {Num(a6 + q6)})`" },
                Show = Look("Follow the laser to the y-axis.", f6, a6, q6), Prove = Look("The laser crosses the y-axis at a + q.", f6, a6, q6)
            });

            // 7. the range of an exponential graph
            int f7 = 3 + Random.Next(2); double a7 = Pick(-3, -2, -1, 1, 2, 3), q7 = Pick(-3, -2, -1, 1, 2, 3);
            Questions.Add(new Question
            {
                Concept = "The range of an exponential graph", Marks = 1, Level = 2, Ask = $"Write down the range of `t(x) = {Text(f7, a7, q7)}`.", Reply = Reply.Interval(Range(f7, a7, q7)).With("y", ">", "<", "≥", "−"),
                Slips = { new Slip { Code = "range-wrong-way", Typed = () => Range(f7, -a7, q7), Help = $"`a = {Num(a7)}` is {(a7 > 0 ? "positive, so every value is above" : "negative, so every value is under")} the asymptote." }, new Slip { Code = "asymptote-in-range", Typed = () => $"y {(a7 > 0 ? ">=" : "<=")} {Num(q7)}", Help = "The graph comes close to the asymptote, but never reaches it." } },
                Working = () => new[] { $"The asymptote is `y = {Num(q7)}`, and the graph lies {(a7 > 0 ? "above" : "under")} it", $"`{Range(f7, a7, q7)}`" },
                Show = Look("Which side of the asymptote is the laser on?", f7, a7, q7), Prove = Look("The graph never reaches the asymptote.", f7, a7, q7)
            });

            // 8. where the parabola is above a line
            int lo8 = -(Random.Next(3) + 1), hi8 = Random.Next(3) + 1; double q8 = Pick(4, 5, 6, 8); double m8 = -(lo8 + hi8), c8 = q8 + lo8 * hi8;      // -x^2 + q = mx + c at lo and hi
            string line8 = m8 == 0 ? Num(c8) : Text(0, m8, c8);
            Questions.Add(new Question
            {
                Concept = "Where one graph is above another", Marks = 2, Level = 3, Ask = $"`f(x) = {Text(1, -1, q8)}` and `g(x) = {line8}` meet where `x = {lo8}` and where `x = {hi8}`. For which values of `x` is `f(x) >= g(x)`?",
                Reply = Reply.Interval($"{lo8} <= x <= {hi8}").With("x", "≤", "<", "or", "−"),
                Slips = { new Slip { Code = "outside", Typed = () => $"x <= {lo8} or x >= {hi8}", Help = "Look at the graphs between the two points where they meet. Which one is on top there?" } },
                Working = () => new[] { "`f(x) >= g(x)` where the parabola is on or above the line", $"`{lo8} <= x <= {hi8}`" },
                Show = Look("The pink line is f and the blue line is g. Where is f on top?", 1, -1, q8, x => m8 * x + c8), Prove = Look("Between the two meeting points the parabola is above the line.", 1, -1, q8, x => m8 * x + c8)
            });

            // 9. reflect in the x-axis
            int f9 = new[] { 2, 3, 4 }[Random.Next(3)]; double a9 = f9 == 2 ? Pick(-4, -2, 2, 3) : Pick(-2, -1, 1, 3), q9 = Pick(-3, -2, 1, 2);
            Questions.Add(new Question
            {
                Concept = "Reflect in the x-axis", Marks = 2, Level = 2, Ask = $"The graph of `f(x) = {Text(f9, a9, q9)}` is reflected in the `x`-axis. This gives the graph of `h`. Write down the equation of `h`.",
                Reply = Reply.Equation($"y = {Text(f9, -a9, -q9)}", "y").With("h(x) =", "x", "^", "/", "−"),
                Slips = { new Slip { Code = "reflect-only-a", Typed = () => $"y = {Text(f9, -a9, q9)}", Help = "The reflection in the `x`-axis changes the sign of the WHOLE of `f(x)`, also of `q`: `h(x) = -f(x)`." } },
                Working = () => new[] { $"`h(x) = -f(x) = -({Text(f9, a9, q9)})`", $"`h(x) = {Text(f9, -a9, -q9)}`" },
                Show = Look("This is f. Picture it upside down, with the x-axis as a mirror.", f9, a9, q9), Prove = Look("This is h.", f9, -a9, -q9)
            });

            // 10. set the laser to a graph
            int f10 = 1 + Random.Next(4); double a10 = f10 == 2 ? Pick(-3, -1, 2, 4) : Pick(-2, -0.5, 1.5, 2), q10 = Pick(-3, -1.5, 1, 2.5);
            Questions.Add(new Question
            {
                Concept = "Draw the graph", Marks = 2, Level = 2, Uses = new[] { "f", "a", "q" }, Ask = $"Set the laser in the scene to draw `y = {Text(f10, a10, q10)}`. Then check your drawing.",
                Check = () => f.Index == f10 && a.Value == a10 && q.Value == q10 ? Verdict.Right()
                    : f.Index != f10 ? Verdict.Wrong("function", "Check the kind of graph first.", 0) : a.Value == -a10 && q.Value == q10 ? Verdict.Wrong("sign-of-a", "The laser is upside down. Check the sign of `a`.", 0.5) : Verdict.Wrong("a-or-q", "Compare `a` and `q` with the equation.", 0.5),
                Solve = Look("", f10, a10, q10), Why = $"`a = {Num(a10)}` and `q = {Num(q10)}`.",
                Show = Look("Choose the kind of graph first, then a and q.", 0, 1, 0), Prove = Look("This is the graph.", f10, a10, q10)
            });
        }
    }
}
