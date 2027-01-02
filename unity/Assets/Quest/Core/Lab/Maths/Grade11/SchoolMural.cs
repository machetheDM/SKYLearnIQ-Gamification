using System;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11. A mural on a school wall shows the exponential graph f(x) = a·b^(x + p) + q, with b unknown, and the straight line g through its
    /// x-intercept A and its y-intercept B. The learner reads the asymptote, finds b from a point C, B, A and the range, the equation of g, where
    /// f(x) ≤ g(x) or f(x) ≥ g(x) (the two graphs meet only at A and B), and the equation of h after a reflection in the y-axis and a shift down.
    /// A painter's marks P on f and Q on g move with x, and the reading is f(x) − g(x).
    /// </summary>
    public class SchoolMural : MathsProblem, IMathsGrade
    {
        public int Grade => 11;
        const string Curve1 = "1D4ED8", Straight = "B45309", Edge = "475569", Copy = "BE185D", Good = "10B981", Gap = "7C3AED", InkF = "7DB4FF", InkG = "FBBF24"; const double Wide = 14.5, High = 9.6;
        Fraction b; int a, p, k, e, t; bool below;        // f(x) = a·b^(x + p) + q; A is where x + p = k, C where x + p = e; h(x) = f(−x) − t; below: the question asks f(x) <= g(x)
        Fraction Pow(int n) { var r = new Fraction(1); for (int i = 0; i < Math.Abs(n); i++) r *= b; return n < 0 ? 1 / r : r; }
        Fraction Q => -a * Pow(k); int Xa => k - p; Fraction Yb => a * Pow(p) + Q; int Xc => e - p; Fraction Yc => a * Pow(e) + Q; Fraction M => -Yb / Xa;
        double F(double x) => a * Math.Pow(b.Value, x + p) + Q.Value; double G(double x) => M.Value * x + Yb.Value; double H(double x) => F(-x) - t;
        string Base => b.IsWhole && Math.Abs(a) == 1 ? $"{b}" : $"({b})"; static string Lead(int v) => v == 1 ? "" : v == -1 ? "-" : $"{v}"; static string Term(Fraction v) => v.Top < 0 ? $"- {-v}" : $"+ {v}";
        string TextF(string of) => $"{Lead(a)}{of}^({Shift("x", -p)}) {Term(Q)}"; string TextG => Sum((M, "x"), (Yb, "")); string TextH => $"{Lead(a)}{Base}^({(p == 0 ? "-x" : $"-x {Term(p)}")}) {Term(Q - t)}";
        (int lo, int hi) Ends => (Math.Min(Xa, 0), Math.Max(Xa, 0));
        string Set(bool under) => (a > 0) == under ? $"{Ends.lo} <= x <= {Ends.hi}" : $"x <= {Ends.lo} or x >= {Ends.hi}";

        Plane plane; Curve f, g, h; Outline asymptote, gap; readonly Outline[] bars = new Outline[2]; Spot sA, sB, sC, sP, sQ; Name nameF, nameG, nameH; LabSlider x;
        double x0, x1, y0, y1; bool mirrored; Question edge, baseB, yint, line, below1;

        public override string Id => "exam-functions-g11-school-mural";
        public override string Title => "The mural on the hall wall";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "A mural shows an exponential graph and a straight line through its intercepts. Find the base from a point, the intercepts and the range, the equation of the line, where one graph is below the other, and a reflected graph.";
        public override string[] Problem => new[]
        {
            $"Learners in Bloemfontein paint a mural of two graphs on the wall of the school hall. The curve is the graph of `f(x) = {TextF("b")}`, where `b > 0`. It goes through `C{Point(Xc, Yc)}`.",
            "The graph of `f` cuts the `x`-axis at A and the `y`-axis at B.",
            "The straight line `g` goes through A and B.",
            "A painter moves along the wall and marks the point P on `f` and the point Q on `g`, both at the same `x`."
        };
        public override string[] PastPapers => new[] { "Eastern Cape Grade 11 November 2023 P1, question 7", "Gauteng Grade 11 November 2023 P1, question 6", "Eastern Cape Grade 11 November 2024 P1, question 7", "Gauteng Grade 11 November 2022 P1, question 7", "DBE Grade 11 November 2019 P1, question 7" };
        public override string Model => "Paint on a wall must end somewhere, but the graph of f goes on without end, and comes closer and closer to its asymptote without touching it.";
        public override string[] DataSheet => new[] { "`y = a * b^(x + p) + q` has the asymptote `y = q`", "`y = mx + c`, with `m = (y_2 - y_1)/(x_2 - x_1)`" };

        void Choose()
        {
            do
            {
                b = new[] { new Fraction(2), new Fraction(3), new Fraction(1, 2), new Fraction(1, 3) }[Random.Next(4)]; a = new[] { 1, 2, -1, -2 }[Random.Next(4)];
                bool up = b.Value > 1; k = up ? Random.Next(0, b.Top == 2 ? 4 : 3) : -Random.Next(0, b.Low == 2 ? 4 : 3);
                p = new[] { -2, -1, 1, 2 }[Random.Next(4)]; e = new[] { -1, 1, 2 }[Random.Next(3)]; t = Random.Next(1, 5); below = Random.Next(2) == 0;
            } while (Xa == 0 || Math.Abs(Xa) > 5 || e == k || e == p || Xc == 0 || Xc == Xa || Math.Abs(Xc) > 5 || Math.Abs(Q.Value) > 9 || Math.Abs(Yb.Value) > 12 || Math.Abs(Yc.Value) > 12
                || Yc.Top == 0 || Math.Abs(Yb.Value) == Math.Abs(Xa) || Yb.Low > 4 || Yc.Low > 4 || M.Low > 4 || Q - t == 0);
            double lo = new[] { Xa, Xc, 0, -1 }.Min(), hi = new[] { Xa, Xc, 0, 1 }.Max(); if (hi - lo < 9) { double grow = (9 - (hi - lo)) / 2; lo -= grow; hi += grow; } x0 = Math.Floor(lo - 1.2); x1 = Math.Ceiling(hi + 1.2);
            double bottom = new[] { 0, Q.Value, Yb.Value, Yc.Value, -1 }.Min(), top = new[] { 0, Q.Value, Yb.Value, Yc.Value, 1 }.Max(); y0 = Math.Floor(bottom - 1.5); y1 = Math.Ceiling(top + 1.5);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsWall"; double ux = Wide / (x1 - x0), uy = High / (y1 - y0);
            plane = new Plane(Scene, x0, x1, y0, y1, ux, uy, new V3(-(x0 + x1) / 2 * ux, -(y0 + y1) / 2 * uy + 0.35, 0)) { StepX = 1, StepY = (y1 - y0) > 16 ? 2 : 1, BoardAlpha = 0.6 };
            asymptote = plane.Line(Edge, (x0, Q.Value), (x1, Q.Value)); asymptote.Dashed = true; asymptote.Pixels = 2.5;
            for (int i = 0; i < 2; i++) { bars[i] = plane.Line(Good); bars[i].Pixels = 9; }
            f = plane.Curve(Curve1, F); f.Pixels = 5; g = plane.Curve(Straight, G); g.Pixels = 4.5; h = plane.Curve(Copy, H); h.Dashed = true; h.Pixels = 4;
            gap = plane.Line(Gap); gap.Pixels = 4;
            sA = plane.Spot("0F172A", Xa, 0, "A", Xa < 0 ? -135 : -45); sB = plane.Spot("0F172A", 0, Yb.Value, "B", Xa < 0 ? -30 : 210); sC = plane.Spot("0F172A", Xc, Yc.Value, $"`C{Point(Xc, Yc)}`", Yc.Value > 0 ? 90 : -90);
            sP = plane.Spot(Curve1, 0, 0, "P", 180); sQ = plane.Spot(Straight, 0, 0, "Q", 0);
            double far = F(x1 - 0.8) > y1 || F(x1 - 0.8) < y0 ? x0 + 1.2 : x1 - 0.8; nameF = plane.Name("`f`", far, F(far), F(far) > Q.Value ? 90 : -90, Curve1);
            double end = Math.Abs(G(x1 - 0.8) - (y0 + y1) / 2) < Math.Abs(G(x0 + 0.8) - (y0 + y1) / 2) ? x1 - 0.8 : x0 + 0.8; nameG = plane.Name("`g`", end, G(end), 90, Straight); nameH = plane.Name("`h`", -far, H(-far), H(-far) > Q.Value - t ? 90 : -90, Copy);
            x = Slider("x", "The painter, at `x`", Math.Ceiling(x0 * 4 + 1) / 4, Math.Floor(x1 * 4 - 1) / 4, 0.25, Xc + 0.5); Ask();
            Formula = () => baseB.Closed ? $"`f(x) = col({InkF} ; {TextF(Base)})`" + (line.Closed ? $" and `g(x) = col({InkG} ; {TextG})`" : "") : $"`f(x) = col({InkF} ; {TextF("b")})`";
            Read("At P", () => baseB.Closed ? $"`f(x) = {Text.Num(F(x.Value), 2)}`" : "`f(x) = ?`"); Read("At Q", () => line.Closed ? $"`g(x) = {Text.Num(G(x.Value), 2)}`" : "`g(x) = ?`");
            ReadAfter(below1, "`f(x) - g(x)`", () => Text.Num(F(x.Value) - G(x.Value), 2));
            Clear(); Message = "Move the painter along the wall. P is on the curve f and Q is on the line g, at the same x. Where is P below Q, and where above?";
        }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 62); plane.Numbers = plane.Grid = true; asymptote.Visible = edge.Closed; double v = x.Value; double In(double z) => Math.Max(y0, Math.Min(y1, z));
            sP.To(v, In(F(v))); sQ.To(v, In(G(v))); sP.Visible = sP.Name.Visible = F(v) >= y0 && F(v) <= y1; sQ.Visible = sQ.Name.Visible = G(v) >= y0 && G(v) <= y1;
            gap.To((v, In(F(v))), (v, In(G(v)))); gap.Visible = Math.Abs(F(v) - G(v)) > (y1 - y0) * 0.01;
            sA.Name.Text = yint.Closed ? $"`A({Xa} ; 0)`" : "A"; sB.Name.Text = yint.Closed ? $"`B{Point(0, Yb)}`" : "B";
            h.Visible = nameH.Visible = mirrored;
        }
        void Clear() { mirrored = false; foreach (var o in bars) o.Visible = false; }
        Action Walk(string say, double at, Action also = null) => () => { Clear(); x.Value = Math.Max(x.Min, Math.Min(x.Max, Math.Round(at * 4) / 4)); also?.Invoke(); Message = say; };
        void Bars(string set)
        {
            var parts = set.Split(new[] { " or " }, StringSplitOptions.None).Select(NumberLine.Read).ToArray();
            for (int i = 0; i < parts.Length && i < bars.Length; i++) { var piece = parts[i].Pieces[0]; bars[i].To((Math.Max(x0, piece.Low), 0), (Math.Min(x1, piece.High), 0)); bars[i].Visible = true; }
        }

        void Ask()
        {
            Questions.Add(edge = new Question
            {
                Number = "1.1", Concept = "Asymptote of an exponential graph", Marks = 1, Level = 1, Ask = "Write down the equation of the asymptote of `f`.", Reply = Hinted(Reply.Equation($"y = {Q}"), "such as y = 3"),
                Slips = { new Slip { Code = "vertical-asymptote", Typed = () => $"x = {-p}", Help = "An exponential graph has no vertical asymptote. Which height does the curve come near to?" }, new Slip { Code = "sign-of-q", Typed = () => $"y = {-Q}", Help = $"`{Term(Q)}` moves every point of `{Lead(a)}b^x` up or down. Where does the line `y = 0` go?" } },
                Working = () => new[] { $"`b^({Shift("x", -p)})` comes near to 0, so `f(x)` comes near to `{Q}`: `y = {Q}`" },
                Show = Walk(b.Value > 1 ? "Move the painter far to the left. Which height does the curve come near to?" : "Move the painter far to the right. Which height does the curve come near to?", b.Value > 1 ? x0 + 1 : x1 - 1),
                Prove = Walk($"The dashed line is y = {Say(Q.Value)}. The curve comes closer and closer to it, but never touches it.", b.Value > 1 ? x0 + 1 : x1 - 1)
            });
            Fraction lift = Yc - Q, over = lift / a; string powered = e == 1 ? "b" : $"b^({e})";
            Questions.Add(baseB = new Question
            {
                Number = "1.2", Concept = "Base of an exponential graph from a point", Marks = 3, Level = 2, Ask = "Calculate the value of `b`.", Reply = Reply.Exact(b),
                Working = () => new[] { $"`{Yc} = {Lead(a)}b^({Xc} {Term(p)}) {Term(Q)}`", a == 1 ? $"`{powered} = {over}`" : $"`{Lead(a)}{powered} = {lift}`, so `{powered} = {over}`", e == 2 ? $"`b = sqrt({over}) = {b}`, because `b > 0`" : e == -1 ? $"`1/b = {over}`, so `b = {b}`" : "" }.Where(w => w != "").ToArray(),
                Show = Walk("C is on the curve. Put its coordinates into the equation of f. Which letter is left?", Xc), Prove = Walk($"With b = {b}, the curve goes through C.", Xc)
            });
            if (e == 2) baseB.Slips.Add(new Slip { Code = "negative-base", Typed = () => $"{-b}", Help = "The base of an exponential graph must be positive. Which root of the equation do you keep?" });
            if (e == -1) baseB.Slips.Add(new Slip { Code = "gave-one-over-b", Typed = () => $"{1 / b}", Help = "That is `b^(-1)`, which is `1/b`. What is `b` itself?" });
            if (e == 1 && a != 1) baseB.Slips.Add(new Slip { Code = "forgot-a", Typed = () => $"{lift}", Help = $"`b` is multiplied by `{a}`. Divide by `{a}` too." });
            Questions.Add(yint = new Question
            {
                Number = "1.3", Concept = "y-intercept of an exponential graph", Marks = 2, Level = 1, Ask = "Calculate the coordinates of B.", Reply = Reply.Point(0, Yb),
                Follow = () => After(baseB, own => { double v = Expr.Read(own).Value; return v <= 0 ? null : Reply.Point($"(0 ; {Num(a * Math.Pow(v, p) + Q.Value, 6)})"); }),
                Slips = { new Slip { Code = "power-of-zero", Typed = () => Point(new Fraction(0), a + Q), Help = $"At B, `x = 0`, so the power is `b^({p})`, and not `b^0`." }, new Slip { Code = "forgot-q", Typed = () => Point(new Fraction(0), a * Pow(p)), Help = $"Do not forget `{Term(Q)}` at the end of the equation." } },
                Working = () => new[] { $"`f(0) = {Lead(a)}{Base}^({p}) {Term(Q)} = {Yb}`", $"`B{Point(0, Yb)}`" },
                Show = Walk("At B the painter is on the y-axis. What is x there?", 0), Prove = Walk($"At x = 0 the curve is at the height {Say(Yb.Value)}.", 0)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "x-intercept of an exponential graph", Marks = 3, Level = 2, Ask = "Calculate the coordinates of A.", Reply = Reply.Point(Xa, 0),
                Slips = { new Slip { Code = "sign-of-p", Typed = () => Point(new Fraction(k + p), new Fraction(0)), Help = $"The power is `x {Term(p)}`. Solve `x {Term(p)} = {k}` for `x`." }, new Slip { Code = "gave-B", Typed = () => Point(new Fraction(0), Yb), Help = "That is B, on the `y`-axis. At A, `y = 0`." } },
                Working = () => new[] { $"`{TextF(Base)} = 0`", $"`{Lead(a)}{Base}^({Shift("x", -p)}) = {-Q}`, so `{Base}^({Shift("x", -p)}) = {Pow(k)} = {Base}^({k})`", $"`{Shift("x", -p)} = {k}`, so `x = {Xa}` and `A({Xa} ; 0)`" },
                Show = Walk("At A the curve meets the x-axis. Write the number on the other side as a power of b.", Xa + 1), Prove = Walk("The painter is at A. There f(x) = 0.", Xa)
            });
            string range = a > 0 ? $"y > {Q}" : $"y < {Q}", wrong = a > 0 ? $"y < {Q}" : $"y > {Q}";
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Range of an exponential graph", Marks = 1, Level = 1, Ask = "Write down the range of `f`.", Reply = Hinted(Reply.Interval(range), "such as y > 3"),
                Slips = { new Slip { Code = "wrong-side", Typed = () => wrong, Help = $"Is the curve above or below its asymptote `y = {Q}`?" }, new Slip { Code = "forgot-q", Typed = () => a > 0 ? "y > 0" : "y < 0", Help = "That is the range of `b^x`. The graph of `f` has moved up or down." } },
                Working = () => new[] { $"The curve lies {(a > 0 ? "above" : "below")} its asymptote `y = {Q}`: `{range}`" },
                Show = Walk("Move the painter along the whole wall. Which heights does P reach?", Xc), Prove = Walk($"P is always {(a > 0 ? "above" : "below")} the dashed line.", Xc)
            });
            Questions.Add(line = new Question
            {
                Number = "1.6", Concept = "Equation of a line through two intercepts", Marks = 3, Level = 2, Ask = "Determine the equation of `g`, in the form `y = mx + c`.", Reply = Reply.Equation($"y = {TextG}", "y"),
                Follow = () => After(yint, own => { var s = Pair(own); if (Math.Abs(s.x) > 1e-9) return null; return Reply.Equation($"y = {Num(-s.y / Xa, 6)}x + {Num(s.y, 6)}", "y"); }),
                Slips = { new Slip { Code = "gradient-upside-down", Typed = () => $"y = {Sum((-new Fraction(Xa) / Yb, "x"), (Yb, ""))}", Help = "The gradient is the change in `y` divided by the change in `x`." }, new Slip { Code = "c-from-A", Typed = () => $"y = {Sum((M, "x"), (new Fraction(Xa), ""))}", Help = "`c` is where the line cuts the `y`-axis, at B." } },
                Working = () => new[] { $"`m = ({Yb} - 0)/(0 - {Sub(Xa)}) = {M}`", $"`c = {Yb}`, the `y`-coordinate of B", $"`y = {TextG}`" },
                Show = Walk("The line goes through A and B. How much does it rise from A to B, and how far is it across?", 0), Prove = Walk("The orange line goes through A and B.", Xa)
            });
            string own1 = Set(below), other = Set(!below);
            Questions.Add(below1 = new Question
            {
                Number = "1.7", Concept = "Where an exponential graph is below or above a line", Marks = 3, Level = 3, Uses = new[] { "x" }, Ask = $"For which values of `x` is `f(x) {(below ? "<=" : ">=")} g(x)`?", Reply = Reply.Interval(own1),
                Slips =
                {
                    new Slip { Code = "wrong-side", Typed = () => other, Help = $"There P is {(below ? "above" : "below")} Q. Move the painter and watch the purple gap." },
                    new Slip { Code = "ends-left-out", Typed = () => own1.Replace("<=", "<").Replace(">=", ">"), Help = "At A and B the two graphs meet, so `f(x) = g(x)` there. Does the question include that?" }
                },
                Working = () => new[] { $"The graphs meet only at A and B, where `x = {Xa}` and `x = 0`.", $"P is {(below ? "on or below" : "on or above")} Q for {Each(own1)}." },
                Show = Walk("Move the painter along the whole wall. Where is P below Q, and where above? Where do they meet?", x0 + 1), Prove = Walk($"On the green parts of the x-axis, f(x) {(below ? "≤" : "≥")} g(x).", (Ends.lo + Ends.hi) / 2.0, () => Bars(own1))
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Equation after a reflection in the y-axis and a shift", Marks = 2, Level = 3, Ask = $"The graph of `f` is reflected in the `y`-axis, and then moved {t} {(t == 1 ? "unit" : "units")} down, to give the graph of `h`. Determine the equation of `h` in the form `y = ...`", Reply = Reply.Equation($"y = {TextH}", "y"),
                Slips =
                {
                    new Slip { Code = "reflected-in-x-axis", Typed = () => $"y = {Lead(-a)}{Base}^({Shift("x", -p)}) {Term(-Q - t)}", Help = "That is a reflection in the `x`-axis. In the `y`-axis, `x` becomes `-x`." },
                    new Slip { Code = "shift-up", Typed = () => $"y = {Lead(a)}{Base}^({(p == 0 ? "-x" : $"-x {Term(p)}")}) {Term(Q + t)}", Help = "Down means that every height becomes smaller." }
                },
                Working = () => new[] { $"A reflection in the `y`-axis: `f(-x) = {Lead(a)}{Base}^({(p == 0 ? "-x" : $"-x {Term(p)}")}) {Term(Q)}`", $"{t} down: `h(x) = f(-x) - {t}`", $"`y = {TextH}`" },
                Show = Walk("Think of a mirror on the y-axis first. Then every point goes down by the same amount.", 0), Prove = Walk($"The pink dashed graph is h. Its asymptote is y = {Say((Q - t).Value)}.", 0, () => mirrored = true)
            });
        }
    }
}
