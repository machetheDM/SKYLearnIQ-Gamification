using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A straight line with a staircase under it: every step goes the same way to the right and the same way up or down. The learner sets the y-intercept and the
    /// step, and so draws a line from its equation, or finds the equation of a line through two rings.
    /// </summary>
    public class LineGraphs : MathsActivity
    {
        const string LineInk = "7C3AED", Rise = "DC2626", Run = "1D4ED8", Ring = "B45309", Mark = "0F172A"; const double XE = 7, YE = 6;
        class Goal { public Fraction M, C; public bool Words; public (Fraction x, Fraction y) P, Q; public double At(double x) => M.Value * x + C.Value; }
        readonly Goal[] goals = new Goal[4]; int round; bool guest; string asked = ""; readonly HashSet<int> kept = new HashSet<int>(); LabSlider c, rise, run; Plane plane; Outline line; readonly Outline[] ups = new Outline[16], alongs = new Outline[16]; Spot cut, p, q; Handle gripC, gripM; Name nameUp, nameRun;
        Fraction m1, gm, em, ec; int c1, a2, b2, px, py, qx, qy, ex1, ey1, ex2, ey2, hx, hy, la, lb, lc, kx, ky; int am, ac;

        public override string Id => "line-graphs";
        public override string Title => "Steps under a line";
        public override string Topic => Grade9Maths.Graphs;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Draw straight lines with steps that are all the same, and find the equation `y = mx + c` of a line.";
        public override string[] Method => new[]
        {
            "The line starts at the purple point on the `y`-axis. Its `y`-value is `c`, the `y`-intercept.",
            "From there, every step goes to the right (blue) and then up or down (red). The gradient is `m = \"red\"/\"blue\"`.",
            "Change `c` and the step with the sliders, or drag the two grips.",
            "In two rounds you draw a line from its equation. In the other two, the line must go through both rings. Record each round."
        };
        public override string Model => "The steps are only a help: the line itself is straight. It goes on for ever at both ends, outside this wall.";
        public override string[] DataSheet => new[] { "`y = mx + c`: `m` is the gradient, and `c` is the `y`-intercept.", "`m = (\"change in \" y)/(\"change in \" x) = (y_2 - y_1)/(x_2 - x_1)`", "On the `x`-axis, `y = 0`. On the `y`-axis, `x = 0`.", "`y = 3` is a horizontal line, and `x = 3` is a vertical line." };

        Fraction M => new Fraction((int)rise.Value, (int)run.Value); Fraction C => new Fraction((int)c.Value); bool Play => !guest; bool Done => kept.Contains(round); double On(double x) => M.Value * x + C.Value;
        /// <summary>mx + c as it is written: -x/2 + 3, 2x - 1 or 4.</summary>
        static string Right(Fraction m, Fraction k) { if (m.Top == 0) return k.ToString(); string mx = m.IsWhole ? Sum((m, "x")) : $"{(m.Top < 0 ? "-" : "")}{(Math.Abs(m.Top) == 1 ? "" : $"{Math.Abs(m.Top)}")}x/{m.Low}"; return k.Top == 0 ? mx : $"{mx} {(k.Top < 0 ? "-" : "+")} {Num(Math.Abs(k.Value))}"; }
        static string Point(Fraction x, Fraction y) => $"({x} ; {y})";

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsWall"; plane = new Plane(Scene, -XE, XE, -YE, YE) { StepX = 1, StepY = 1, BoardAlpha = 0.9 }; for (int i = 0; i < ups.Length; i++) { alongs[i] = plane.Line(Run); ups[i] = plane.Line(Rise); alongs[i].Pixels = ups[i].Pixels = 3; } line = plane.Line(LineInk); line.Pixels = 5; cut = plane.Spot(LineInk, 0, 0); cut.Pixels = 7; p = plane.Spot(Ring, 0, 0, "P", 135); q = plane.Spot(Ring, 0, 0, "Q", 135); p.Pixels = q.Pixels = 8; p.Open = q.Open = true; nameUp = plane.Name("", 0, 0, 0, Rise); nameRun = plane.Name("", 0, 0, -90, Run);
            c = Slider("c", "`c`: where the line cuts the `y`-axis", -5, 5, 1, 0); rise = Slider("rise", "Red: up or down", -6, 6, 1, 1); run = Slider("run", "Blue: to the right", 1, 5, 1, 1); c.Visible = rise.Visible = run.Visible = () => Play && !Done;
            gripC = plane.Grip("gripC", "the y-intercept", 0, 0, (_, y) => c.Set(Math.Round(y)), 1, LineInk); gripM = plane.Grip("gripM", "the end of the first step", 1, 1, (x, y) => { run.Set(Math.Round(x)); rise.Set(Math.Round(y - c.Value)); }, 1, Rise); gripC.Enabled = gripM.Enabled = () => Play && !Done;
            Button("next", "Next round", () => { round = Math.Min(3, round + 1); Lay(); }, true).Visible = () => Play && round < 3 && Done; Button("back", "Back to my round", Lay, true).Visible = () => guest;
            Read("Gradient", () => guest ? "?" : $"`{M}`"); Read("`y`-intercept", () => guest ? "?" : $"{Num(c.Value)}");
            Formula = () => guest ? asked == "" ? "`y = mx + c`" : $"`{asked}`" : goals[round].Words && !Done ? $"`\"draw: \" y = {Right(goals[round].M, goals[round].C)}`" : $"`y = {Right(M, C)}`"; Table.Columns = new[] { new Column("Gradient"), new Column("`y`-intercept", "", 0), new Column("Equation") }; Lay(); Ask();
        }

        void Choose()
        {
            int R(int lo, int hi) => Random.Next(lo, hi + 1); int N(int lo, int hi) { int v; do v = R(lo, hi); while (v == 0); return v; }
            // a whole gradient in words, a fraction through two rings, a falling fraction in words, and two rings that are not on the y-axis
            Goal G(int a, int b, int k, bool words) => new Goal { M = new Fraction(a, b), C = k, Words = words }; goals[0] = G(R(2, 3), 1, N(-4, 2), true); int t, u, w; do { t = R(1, 3); u = R(2, 4); w = N(-4, 3); } while (Gcd(t, u) > 1 || t == u || w + t > 5); goals[1] = G(t, u, w, false); goals[1].P = (0, w); goals[1].Q = (u, w + t);
            do { t = R(1, 4); u = R(2, 3); w = R(-1, 5); } while (Gcd(t, u) > 1 || t == goals[1].M.Top && u == goals[1].M.Low || w - t < -5); goals[2] = G(-t, u, w, true); do { t = N(-3, 3); w = N(-4, 4); } while (Math.Abs(t) < 2 && t > 0 || t == goals[0].M.Top || Math.Abs(t + w) > 5 || Math.Abs(w - t) > 5 || Math.Abs(t) == Math.Abs(w)); goals[3] = G(t, 1, w, false); goals[3].P = (-1, w - t); goals[3].Q = (1, w + t);
            do { am = N(-7, 7); ac = N(-9, 9); } while (Math.Abs(am) < 2 || am == ac || am == -ac); do { a2 = R(2, 5); b2 = R(2, 12); } while (b2 % a2 != 0 || b2 / a2 == b2 || b2 / a2 == a2 || b2 / a2 > 6); int dx, dy; do { px = N(-5, 4); py = N(-5, 4); dx = R(2, 6); dy = N(-6, 6); qx = px + dx; qy = py + dy; } while (Math.Abs(dx) == Math.Abs(dy) || qx == 0 || qy == 0 || qx > 6 || Math.Abs(qy) > 5 || px == py || qx == qy); gm = new Fraction(dy, dx);
            int s; do { em = N(-3, 3); ec = N(-4, 5); ex1 = N(-3, 2); s = R(2, 3); ex2 = ex1 + s; ey1 = (int)(em.Value * ex1 + ec.Value); ey2 = (int)(em.Value * ex2 + ec.Value); } while (Math.Abs(em.Top) < 2 || ex2 == 0 || Math.Abs(ey1) > 6 || Math.Abs(ey2) > 6 || ey1 == 0 || ey2 == 0 || em == ec); do { hx = N(-4, 5); hy = N(-4, 5); } while (Math.Abs(hx) == Math.Abs(hy));
            do { la = R(2, 5); lb = R(2, 5); lc = la * lb * R(1, 2); } while (la == lb || lc / la > 6 || lc / lb > 6 || Gcd(la, lb) > 1); do { int a = N(-3, 4); c1 = N(-5, 5); kx = N(-4, 5); m1 = a; ky = a * kx + c1; } while (Math.Abs(m1.Top) < 2 || Math.Abs(ky) > 12 || ky == 0 || ky == kx || Math.Abs(kx) == 1);
        }
        static int Gcd(int a, int b) => b == 0 ? Math.Abs(a) : Gcd(b, a % b);

        // ---- the rounds
        void Lay() { guest = false; shown = null; asked = ""; var g = goals[round]; if (Done) { c.Value = g.C.Value; rise.Value = g.M.Top; run.Value = g.M.Low; } else { c.Value = 0; rise.Value = run.Value = 1; } Tell(); }
        void Tell()
        {
            var g = goals[round]; if (Done) { Message = round < 3 ? "This round is recorded. Press Next round." : "All four rounds are done. Go to the questions."; return; }
            Message = g.Words ? $"Round {round + 1}. Draw the line `y = {Right(g.M, g.C)}`. First set `c`, and then the step." : $"Round {round + 1}. The line must go through both rings, P and Q.{(round == 3 ? " Neither ring lies on the `y`-axis." : " One of them lies on the `y`-axis.")}";
        }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your round first."; return null; } if (Done) { Tell(); return null; } var g = goals[round];
            if (M == g.M && C == g.C) { kept.Add(round); Tell(); return new Cell[] { $"`{M}`", (int)c.Value, $"`y = {Right(M, C)}`" }; }
            Message = !g.Words ? Math.Abs(On(g.P.x.Value) - g.P.y.Value) < 1e-9 || Math.Abs(On(g.Q.x.Value) - g.Q.y.Value) < 1e-9 ? "The line goes through one ring only. Keep that ring, and change the step." : "The line misses both rings. How do you get from P to Q: how many to the right, and how many up or down?" : C != g.C ? "Look at the number without `x`. That is where the line must cut the `y`-axis." : M == new Fraction(-g.M.Top, g.M.Low) ? "The line goes the wrong way. What does the sign of the gradient tell you?" : g.M.Top != 0 && M == new Fraction(g.M.Low, Math.Abs(g.M.Top)) ? "You exchanged red and blue. The number at the top is the red one: up or down." : $"The `y`-intercept is right. Now the gradient must be `{g.M}`.";
            return null;
        }

        protected override void Tick(double dt)
        {
            plane.Fill(66, 60, 14); bool small = Scene.ScreenHigh < 400; plane.StepX = plane.StepY = small ? 2 : 1; bool own = Play; double m = own ? M.Value : shown?.m ?? 0, k = own ? C.Value : shown?.c ?? 0; line.Visible = cut.Visible = own || shown != null; gripC.Visible = gripM.Visible = own && !Done; int used = 0;
            if (line.Visible)
            {
                double A(double y) => (y - k) / m; double l = -XE, r = XE; if (m != 0) { double u = A(-YE), v = A(YE); l = Math.Max(l, Math.Min(u, v)); r = Math.Min(r, Math.Max(u, v)); } line.To((l, m * l + k), (r, m * r + k)); cut.To(0, k);
            }
            if (own)
            {
                double w = run.Value, h = rise.Value;
                for (double x = 0; x < XE && used < ups.Length / 2; x += w) used = Step(used, x, w, h); for (double x = -w; x > -XE - w && used < ups.Length; x -= w) used = Step(used, x, w, h); plane.Put(gripC, 0, k); plane.Put(gripM, w, k + h);
                nameRun.Text = $"{Num(w)}"; nameRun.Side = h < 0 ? 90 : -90; nameRun.To(w / 2, k); nameUp.Text = h > 0 ? $"+{Num(h)}" : Num(h); nameUp.To(w, k + h / 2);
            }
            for (; used < ups.Length; used++) ups[used].Visible = alongs[used].Visible = false; nameRun.Visible = own; nameUp.Visible = own && rise.Value != 0; var g = goals[round]; bool rings = guest ? seeP : !g.Words; p.Visible = q.Visible = rings; if (rings) { var a = guest ? from : (g.P.x.Value, g.P.y.Value); var b = guest ? to : (g.Q.x.Value, g.Q.y.Value); p.To(a.Item1, a.Item2); q.To(b.Item1, b.Item2); }
        }
        int Step(int i, double x, double w, double h)
        {
            double a = On(x), b = a + h; if (x + w < -XE || x > XE || Math.Abs(a) > YE && Math.Abs(b) > YE) return i; double l = Math.Max(x, -XE), r = Math.Min(x + w, XE), low = Math.Max(-YE, Math.Min(YE, a)), high = Math.Max(-YE, Math.Min(YE, b));
            alongs[i].Visible = Math.Abs(a) <= YE; alongs[i].To((l, a), (r, a)); ups[i].Visible = x + w <= XE; ups[i].To((x + w, low), (x + w, high)); return i + 1;
        }
        bool seeP; (double, double) from, to; (double m, double c)? shown;

        // ---- the questions
        Action See(string say, string formula = "", (double, double)? a = null, (double, double)? b = null, (double, double)? drawn = null) => () => { guest = true; shown = drawn; asked = formula; seeP = a != null; if (a != null) { from = a.Value; to = b.Value; } Message = say; };
        void Ask()
        {
            string front = $"y = {Num(ac)} {(am < 0 ? "-" : "+")} {(Math.Abs(am) == 1 ? "" : $"{Math.Abs(am)}")}x";
            Questions.Add(new Question
            {
                Concept = "Gradient from an equation", Marks = 1, Level = 1, Ask = $"Write down the gradient of the line `{front}`.", Reply = Reply.Exact($"{am}"),
                Slips = { new Slip { Code = "intercept-for-gradient", Typed = () => $"{ac}", Help = "That is the `y`-intercept. The gradient is the number in front of `x`." } }, Working = () => new[] { $"`y = {Right(am, ac)}`", $"The number in front of `x` is {Num(am)}." }, Show = See("The order of the terms changes nothing. Which number belongs to `x`?", front)
            });
            string l2 = $"y = {a2}x - {b2}";
            Questions.Add(new Question
            {
                Concept = "x-intercept", Marks = 2, Level = 2, Ask = $"Where does the line `{l2}` cut the `x`-axis? Write down the coordinates of the point.", Reply = Reply.Point($"({b2 / a2} ; 0)"),
                Slips = { new Slip { Code = "y-intercept-for-x-intercept", Typed = () => $"(0 ; {-b2})", Help = "That point lies on the `y`-axis. On the `x`-axis, `y` is 0." }, new Slip { Code = "coordinates-exchanged", Typed = () => $"(0 ; {b2 / a2})", Help = "The number is right. But the `x`-value comes first." }, new Slip { Code = "sign-across", Typed = () => $"({-b2 / a2} ; 0)", Help = $"Solve `0 = {a2}x - {b2}` again. Which step undoes − {b2}?" } }, Working = () => new[] { "On the `x`-axis, `y = 0`.", $"`0 = {a2}x - {b2}`, so `{a2}x = {b2}`", $"`x = {b2 / a2}`: the point is `({b2 / a2} ; 0)`." }, Show = See("Which of the two coordinates is 0 for every point on the `x`-axis?", l2), Prove = See($"The line cuts the `x`-axis at {b2 / a2}.", l2, null, null, (a2, -b2))
            });
            string PQ = $"`\"P\"({px} ; {py})` and `\"Q\"({qx} ; {qy})`";
            Questions.Add(new Question
            {
                Concept = "Gradient through two points", Marks = 2, Level = 2, Ask = $"Calculate the gradient of the line through {PQ}.", Reply = Reply.Exact($"{gm}"),
                Slips = { new Slip { Code = "gradient-upside-down", Typed = () => new Fraction(gm.Low * Math.Sign(gm.Top), Math.Abs(gm.Top)).ToString(), Help = "You divided the change in `x` by the change in `y`. It must be the other way round." } }, Working = () => new[] { $"`m = ({qy} - {(py < 0 ? $"({py})" : $"{py}")})/({qx} - {(px < 0 ? $"({px})" : $"{px}")}) = {qy - py}/{qx - px}`{(gm.Low != qx - px ? $"`= {gm}`" : "")}" }, Show = See("Go from P to Q: how far to the right, and how far up or down?", "", (px, py), (qx, qy)), Prove = See($"{qx - px} to the right and {Num(qy - py)} up or down.".Replace($"{Num(qy - py)} up or down", qy > py ? $"{qy - py} up" : $"{py - qy} down"), $"m = {gm}", (px, py), (qx, qy), (gm.Value, py - gm.Value * px))
            });
            Questions.Add(new Question
            {
                Concept = "Equation of a line through two points", Marks = 4, Level = 3, Ask = $"Determine the equation of the line through `\"P\"({ex1} ; {ey1})` and `\"Q\"({ex2} ; {ey2})`.", Reply = Reply.Equation($"y = {Right(em, ec)}"),
                Slips = { new Slip { Code = "m-and-c-exchanged", Typed = () => $"y = {Right(ec, em)}", Help = "You have the right two numbers, but in the wrong places. The gradient belongs to `x`." }, new Slip { Code = "first-y-for-c", Typed = () => $"y = {Right(em, ey1)}", Help = $"The gradient is right. But P does not lie on the `y`-axis, so {Num(ey1)} is not `c`. Put P into `y = {Right(em, 0)} + c`." }, new Slip { Code = "sign-of-c", Typed = () => $"y = {Right(em, new Fraction(-ec.Top))}", Help = "The gradient is right. Check the sign of `c`: test your equation with P." } },
                Working = () => new[] { $"`m = ({ey2 - ey1})/({ex2 - ex1}) = {em}`", $"`y = {Right(em, 0)} + c`, and P lies on the line:", $"`{ey1} = {em}({ex1}) + c`", $"`c = {ec}`, so `y = {Right(em, ec)}`" }, Show = See("First find the step from P to Q. Then go on with the same steps until you reach the `y`-axis.", "", (ex1, ey1), (ex2, ey2)), Prove = See($"The line goes through P and Q, and it cuts the `y`-axis at {ec}.", $"y = {Right(em, ec)}", (ex1, ey1), (ex2, ey2), (em.Value, ec.Value))
            });
            Questions.Add(new Question
            {
                Concept = "Horizontal and vertical lines", Marks = 1, Level = 2, Ask = $"Which equation belongs to the horizontal line through the point `({hx} ; {hy})`?", Options = new[] { $"`y = {hy}`", $"`x = {hx}`", $"`y = {hx}`", $"`y = {hy}x`" }, Why = $"Every point of a horizontal line is equally high. Here `y` is always {Num(hy)}.",
                Slips = { new Slip { Option = 1, Code = "horizontal-vertical", Help = $"All points with `x = {hx}` lie above each other. So that line is vertical." }, new Slip { Option = 2, Code = "coordinates-exchanged", Help = $"Does the point `({hx} ; {hy})` lie at the height {Num(hx)}?" }, new Slip { Option = 3, Code = "gradient-of-horizontal", Help = "That line has a gradient that is not 0, so it goes up or down." } }, Show = See("A horizontal line stays at the same height. Which coordinate tells the height?")
            });
            string l6 = $"{la}x + {lb}y = {lc}"; string l7 = $"y = {Right(m1, c1)}";
            Questions.Add(new Question
            {
                Concept = "Intercept of a line in another form", Marks = 2, Level = 3, Ask = $"The line `{l6}` cuts the `y`-axis at A. Write down the coordinates of A.", Reply = Reply.Point($"(0 ; {lc / lb})"),
                Slips = { new Slip { Code = "x-intercept-for-y-intercept", Typed = () => $"({lc / la} ; 0)", Help = "That point lies on the `x`-axis. On the `y`-axis, `x` is 0." }, new Slip { Code = "constant-for-intercept", Typed = () => $"(0 ; {lc})", Help = $"The equation is not in the form `y = mx + c` yet: there is a {lb} in front of `y`." }, new Slip { Code = "coordinates-exchanged", Typed = () => $"({lc / lb} ; 0)", Help = "The number is right. But the `x`-value comes first." } }, Working = () => new[] { "On the `y`-axis, `x = 0`.", $"`{la}(0) + {lb}y = {lc}`", $"`y = {lc / lb}`: A is the point `(0 ; {lc / lb})`." }, Show = See("Put 0 in the place of `x`. What is left?", l6), Prove = See($"The line cuts the `y`-axis at {lc / lb}.", l6, null, null, (-(double)la / lb, (double)lc / lb))
            });
            Questions.Add(new Question
            {
                Concept = "A point on a line", Marks = 2, Level = 3, Ask = $"The point `(k ; {ky})` lies on the line `{l7}`. Calculate `k`.", Reply = Reply.Exact($"{kx}"),
                Slips = { new Slip { Code = "put-in-for-x", Typed = () => $"{m1.Top * ky + c1}", Help = $"{Num(ky)} is the second number, so it is the `y`-value." } }, Working = () => new[] { $"`{ky} = {Right(m1, c1).Replace("x", "k")}`", $"`{Sum((m1, "k"))} = {ky - c1}`", $"`k = {kx}`" }, Show = See($"Which letter in the equation stands for {Num(ky)}?", l7)
            });
        }
    }
}
