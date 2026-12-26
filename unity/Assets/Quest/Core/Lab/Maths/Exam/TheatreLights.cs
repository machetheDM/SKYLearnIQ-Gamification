using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// Two tubes of light on the wall of a theatre: the parabola f(x) = A(x − p)² + q, and g(x) = a/(x − p) + q, whose asymptotes cross at the turning point
    /// of f. The x-axis is a walkway. The learner moves a technician along it, who shows f(x) and g(x), or a post that carries a triangular banner.
    /// </summary>
    public class TheatreLights : MathsProblem
    {
        const string LightF = "1D4ED8", LightG = "7C3AED", Edge = "475569", Wire = "B45309", Post = "DC2626", Good = "10B981", InkF = "7DB4FF", InkG = "C4A5FD", InkH = "FBBF24"; const double Wide = 14.5, High = 10.2;
        int p, h, d, s, w; Fraction A, m; bool under;               // the x-intercepts of f are p ± h, D is at p + s·d, and the line through M has the gradient m; E is w units from M
        Fraction Q => -A * (h * h); int Bottom => (int)(A * (d * d * d)).Top * s; Fraction Yd => Q + A * (d * d); int Xd => p + s * d; Fraction Past => new Fraction(d * d * d, h * h);
        int M => p - s * h; int N => p + s * h; Fraction T => p + s * Past; Fraction Long => h + Past; Fraction C => -m * M; Fraction Size => (m.Top < 0 ? -m : m) * new Fraction(w * w, 2);
        double F(double x) => A.Value * (x - p) * (x - p) + Q.Value; double G(double x) => (double)Bottom / (x - p) + Q.Value; double H(double x) => m.Value * (x - M);
        string TextF => Poly("x", A, -2 * p * A, A * (p * p) + Q); string TextG => $"{(Bottom < 0 ? "-" : "")}{Math.Abs(Bottom)}/({Shift("x", p)}) {(Q.Top < 0 ? "-" : "+")} {(Q.Top < 0 ? -Q : Q)}"; string TextH => Sum((m, "x"), (C, ""));
        string Side => s > 0 ? "left" : "right"; string Peak => A.Top < 0 ? "highest" : "lowest";

        Plane plane; Curve f, g; Outline edgeX, edgeY, wire, post, upF, upG, length; Outline banner; readonly Outline[] bars = new Outline[3]; Spot sP, sD, sM, sT, sN, sE, sF; Name nameF, nameG, nameH; Prop person; Handle grip; LabChoice mode; LabSlider x, k;
        double x0, x1, y0, y1; Question domain, range, below, equation, zero, distance, product, area;

        public override string Id => "exam-functions-parabola-hyperbola";
        public override string Title => "The lights on the theatre wall";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "Two tubes of light on a wall are a parabola and a hyperbola. Find the equation of the parabola, the distance between two intercepts, and where the product of the two functions is negative.";
        public override string[] Problem => new[]
        {
            $"A youth theatre in Gqeberha has two tubes of light on its wall. The blue tube is the graph of the parabola `f`. The purple tube is the graph of `g(x) = {TextG}`. On both axes 1 unit is 1 m.",
            $"P is the turning point of `f`. The asymptotes of `g` also cross at P. The two graphs cut each other at `D({Xd} ; {Yd})`.",
            $"The `x`-axis is a walkway along the wall. The graph of `f` cuts it at M, to the {Side} of P. The graph of `g` cuts it at T.",
            "A technician walks along the walkway and checks the lights."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 5", "NSC November 2025 P1, question 5", "NSC November 2023 P1, question 5" };
        public override string Model => "Real tubes have a thickness and must end somewhere, but the graphs go on without end. The picture does not have the same scale on both axes, and the technician is drawn larger than a person would be.";
        public override string[] DataSheet => new[] { "`y = a(x - p)^2 + q` has the turning point `(p ; q)`", "`y = a/(x - p) + q` has the asymptotes `x = p` and `y = q`", "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`", "`\"Area of a triangle\" = 1/2 * \"base\" * \"height\"`" };

        void Choose()
        {
            Fraction half = new Fraction(1, 2); var all = new List<(int, int, int, Fraction)>();
            foreach (var (h, d, A) in new[] { (4, 2, new Fraction(1, 4)), (4, 2, half), (4, 2, new Fraction(3, 4)), (2, 1, 1), (2, 1, 2), (2, 1, 3), (1, 2, 1), (1, 2, 2), (8, 4, new Fraction(1, 8)), (6, 3, new Fraction(1, 3)) })
                for (int p = -4; p <= 4; p++) if (p != 0 && p != h && p != -h && p != d && p != -d && (A * (2 * p)).Low <= 2 && (A * (p * p)).Low <= 2 && !(h == 4 && A == half && p == 3)) all.Add((h, d, p, A));       // a paper has the last one
            var fit = new List<(Fraction, int)>();
            do
            {
                fit.Clear(); (h, d, p, A) = all[Random.Next(all.Count)]; s = Random.Next(2) * 2 - 1; if (Random.Next(2) == 0) A = -A; if (T.Top == 0 || T == -p || Q == p || Q == -p) continue; under = Random.Next(2) == 0;
                double low = Math.Min(0, Math.Min(Yd.Value, Q.Value)), high = Math.Max(0, Math.Max(Yd.Value, Q.Value)), more = (high - low) * 0.42 + 0.4; y0 = low - more; y1 = high + more;
                double near = h + 2.2, far = Math.Max(h, Past.Value) + 2.2; x0 = p - (s > 0 ? near : far); x1 = p + (s > 0 ? far : near);
                // The banner must have about the size of the picture, and k must not be 0 or the other x-intercept.
                double tall = (y1 - y0) / 2, broad = (x1 - x0) / 2;
                foreach (var g in new[] { half, 1, new Fraction(3, 2), 2, 3 }) for (int w = 2; w <= 10; w++)
                    if ((g * new Fraction(w * w, 2)).IsWhole && g.Value * w >= tall * 0.4 && g.Value * w <= tall * 1.1 && w >= broad * 0.35 && w <= broad + 2 && w != h && w != 2 * h && Math.Abs(M) != w && !(g == half && M == -8)) fit.Add((g, w));
            } while (fit.Count == 0);
            (m, w) = fit[Random.Next(fit.Count)]; if (Random.Next(2) == 0) m = -m;
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsExamTheatre"; double ux = Wide / (x1 - x0), uy = High / (y1 - y0);
            plane = new Plane(Scene, x0, x1, y0, y1, ux, uy, new V3(-(x0 + x1) / 2 * ux, -(y0 + y1) / 2 * uy, 0)) { StepX = 1, BoardAlpha = 0.6 };
            edgeX = plane.Line(Edge, (p, y0), (p, y1)); edgeY = plane.Line(Edge, (x0, Q.Value), (x1, Q.Value)); edgeX.Dashed = edgeY.Dashed = true; edgeX.Pixels = edgeY.Pixels = 2.5;
            for (int i = 0; i < 3; i++) { bars[i] = plane.Line(Good); bars[i].Pixels = 9; } length = plane.Line(Post); length.Pixels = 6;
            f = plane.Curve(LightF, F); f.Pixels = 5; g = plane.Curve(LightG, G); g.Pixels = 5; wire = plane.Line(Wire); wire.Pixels = 4; banner = plane.Polygon(Wire, "FBBF24"); banner.Alpha = 0.55; banner.Pixels = 3; post = plane.Line(Post); post.Pixels = 6;
            upF = plane.Line(LightF); upG = plane.Line(LightG); upF.Arrow = upG.Arrow = true; upF.Pixels = upG.Pixels = 4.5; int v = A.Top < 0 ? 1 : -1;
            sP = plane.Spot("0F172A", p, Q.Value, "P", s > 0 ? v * 45 : 180 - v * 45); sD = plane.Spot("0F172A", Xd, Yd.Value, $"`D({Xd} ; {Yd})`", s > 0 ? v * 20 : 180 - v * 20); sM = plane.Spot("0F172A", M, 0, "M", s > 0 ? 180 - v * 40 : v * 40); sT = plane.Spot("0F172A", T.Value, 0, "T", s > 0 ? v * -40 : 180 + v * 40); sN = plane.Spot(LightF, N, 0);
            sE = plane.Spot(Post, 0, 0, "E", -90); sF = plane.Spot(Wire, 0, 0, "F", 90); double a = p - s * h * 0.62, b = s > 0 ? x0 + 0.7 : x1 - 0.7; nameF = plane.Name("`f`", a, F(a), s > 0 ? 180 : 0, LightF); nameG = plane.Name("`g`", b, G(b), v * 90, LightG); nameH = plane.Name("`h`", 0, 0, 90, Wire);
            Works(); person = Scene.Add("FunctionsPerson"); person["Shirt"].Colour = "FACC15";

            mode = Choice("mode", "What do you want to move?", new[] { "The technician", "The post of the banner" });
            x = Slider("x", "The technician, at `x`", Math.Ceiling(x0 * 4 + 1) / 4, Math.Floor(x1 * 4 - 1) / 4, 0.25, p - s * 1.0); x.Visible = () => mode.Index == 0;
            k = Slider("k", "The post, at `k`", M - w - 1, M + w + 1, 0.25, M + 1.5); k.Visible = () => mode.Index == 1; grip = plane.Grip("walk", "the technician or the post", 0, 0, (u, _) => (mode.Index == 0 ? x : k).Set(u), 0.25, Post); Ask();
            x.Format = u => distance.Closed ? Text.Num(u) : "?"; k.Format = u => distance.Closed ? Text.Num(u) : "?";
            Formula = () => mode.Index == 1 ? $"`h(x) = col({InkH} ; {(product.Closed ? TextH : "?")})`" : $"`f(x) = col({InkF} ; {(equation.Closed ? TextF : "ax^2 + bx + c")})` and `g(x) = col({InkG} ; {TextG})`";
            ReadAfter(product, "`f(x) * g(x)`", () => mode.Index == 1 || x.Value == p ? "–" : Text.Num(F(x.Value) * G(x.Value), 2)); ReadAfter(area, "Area of the banner", () => mode.Index == 1 ? $"{Text.Num(Math.Abs(H(k.Value) * (k.Value - M)) / 2, 2)} m²" : "–");
            Clear(); Message = "Let the technician walk along the wall. The blue arrow is `f(x)` and the purple arrow is `g(x)`. When do they point up, and when do they point down?";
        }
        /// <summary>The glass tubes, and the walkway with its brackets, behind the plane.</summary>
        void Works()
        {
            foreach (var (c, colour) in new[] { (f, "93C5FD"), (g, "D8B4FE") })
            {
                var tubes = new List<IList<V3>>(); List<V3> path = null; bool Fits(double y) => y > y0 && y < y1;
                for (int i = 0; i <= 480; i++)
                {
                    double u = x0 + (x1 - x0) * i / 480, y = c.F(u); if (!Expr.Real(y) || !Fits(y)) { path = null; continue; } if (path == null) tubes.Add(path = new List<V3>());
                    var at = plane.At(u, y) + new V3(0, 0, 0.5); if (path.Count == 0 || (at - path[path.Count - 1]).Length > 0.3) path.Add(at);
                }
                Scene.Shape(colour, 1, true).Tubes(tubes.Where(t => t.Count > 1), 0.13);
            }
            double left = plane.At(x0, 0).X - 6, right = plane.At(x1, 0).X + 6, deck = plane.At(0, 0).Y; var steel = new List<(V3, V3)> { (new V3(left, deck - 0.16, 0.35), new V3(right, deck - 0.02, 1.2)) };
            for (double u = left + 0.6; u < right; u += 2.4) steel.Add((new V3(u - 0.06, deck - 0.6, 0.95), new V3(u + 0.06, deck - 0.16, 1.2))); Scene.Shape("7C8CA1").Boxes(steel);
        }

        protected override void Pose(double dt)
        {
            bool walk = mode.Index == 0; double tall = Math.Abs(m.Value) * w * 1.3; if (walk) plane.Window(x0, x1, y0, y1); else plane.Window(M - w - 1.6, M + w + 1.6, -tall, tall); plane.Fill(66, 62); plane.Numbers = plane.Grid = distance.Closed;
            double v = x.Value, u = k.Value, y = H(u), off = 3.5 * plane.Pixel / plane.UnitX; double In(double z) => Math.Max(y0, Math.Min(y1, z)); person.Visible = upF.Visible = walk; person.At = plane.At(v, 0) + new V3(0, 0, 0.75); person.Scale = 1.05;
            upF.To((v - off, 0), (v - off, In(F(v)))); upG.To((v + off, 0), (v + off, v == p ? 0 : In(G(v)))); upF.Visible = walk && Math.Abs(F(v)) > (y1 - y0) * 0.012; upG.Visible = walk && v != p && Math.Abs(G(v)) > (y1 - y0) * 0.012;
            wire.Visible = banner.Visible = post.Visible = sE.Visible = sF.Visible = nameH.Visible = !walk; if (!walk) { double Edge(int side) => M + side * Math.Min(w + 1.6, tall / Math.Abs(m.Value)); wire.To((Edge(-1), H(Edge(-1))), (Edge(1), H(Edge(1)))); banner.To((M, 0), (u, 0), (u, y)); post.To((u, 0), (u, y)); sE.To(u, 0); sF.To(u, y); sE.Name.Side = y > 0 ? -90 : 90; sF.Name.Side = y > 0 ? 90 : -90; double e = M + (u > M ? -1 : 1) * w * 0.8; nameH.To(e, H(e)); nameH.Side = m.Top > 0 ? 120 : 60; }
            sE.Name.Visible = sF.Name.Visible = !walk && Math.Abs(u - M) > 0.6; f.Visible = g.Visible = edgeX.Visible = edgeY.Visible = walk; nameF.Visible = nameG.Visible = sP.Visible = sD.Visible = sT.Visible = walk; sP.Name.Visible = sD.Name.Visible = sT.Name.Visible = walk; sN.Visible = walk && zero.Closed;
            plane.Put(grip, walk ? v : u, 0); grip.Colour = walk ? "CA8A04" : Post;
            foreach (var b in bars) b.Visible &= walk; length.Visible &= walk;
        }
        void Clear() { foreach (var b in bars) b.Visible = false; length.Visible = false; }
        Action Walk(string say, double at, Action also = null) => () => { Clear(); mode.Index = 0; x.Value = Math.Max(x.Min, Math.Min(x.Max, Math.Round(at * 4) / 4)); also?.Invoke(); Message = say; };
        Action Carry(string say, double at) => () => { Clear(); mode.Index = 1; k.Value = at; Message = say; };
        /// <summary>Green bars on the x-axis for an answer.</summary>
        void Bars(string set)
        {
            var parts = set.Split(new[] { " or " }, StringSplitOptions.None).Select(NumberLine.Read).ToArray();
            for (int i = 0; i < parts.Length; i++) { var piece = parts[i].Pieces[0]; bars[i].To((Math.Max(x0, piece.Low), 0), (Math.Min(x1, piece.High), 0)); bars[i].Visible = true; }
        }

        void Ask()
        {
            string q = $"{Q}", sign = A.Top < 0 ? "<=" : ">=", more = under ? "<=" : ">="; bool between = under == A.Top < 0;
            Questions.Add(domain = new Question
            {
                Number = "1.1", Concept = "Domain of the hyperbola", Marks = 1, Level = 1, Ask = "Write down the domain of `g`.", Reply = Hinted(Reply.Interval($"x != {p}"), "such as x ≠ 7"),
                Slips = { new Slip { Code = "sign-of-p", Typed = () => $"x != {-p}", Help = "Which value of `x` makes the bottom of the fraction 0?" }, new Slip { Code = "gave-the-range", Typed = () => $"y != {q}", Help = "That is the range of `g`. The domain is about `x`." } },
                Working = () => new[] { $"`x elem RR`, `x != {p}`" },
                Show = Walk("Walk along the wall. At one place there is no purple light above you or below you. Why?", p - s * 2.0), Prove = Walk($"The technician stands at `x = {p}`. There is no purple arrow, because you would divide by 0.", p)
            });
            Questions.Add(range = new Question
            {
                Number = "1.2", Concept = "Range of the parabola", Marks = 1, Level = 1, Ask = "Write down the range of `f`.", Reply = Hinted(Reply.Interval($"y {sign} {q}"), "such as y > 3"),
                Slips = { new Slip { Code = "range-upside-down", Typed = () => $"y {(A.Top < 0 ? ">=" : "<=")} {q}", Help = $"P is the {Peak} point of `f`. On which side of P are all the other points?" }, new Slip { Code = "used-x-of-turning-point", Typed = () => $"y {sign} {p}", Help = "The range is about `y`. Which coordinate of P do you need?" }, new Slip { Code = "equal-left-out", Typed = () => $"y {sign[0]} {q}", Help = "P itself is a point of the graph." } },
                Working = () => new[] { $"P is on the asymptote `y = {q}`, so the {Peak} value of `f` is `{q}`.", $"`y {sign} {q}`" },
                Show = Walk($"P is the {Peak} point of the blue tube. The dashed line through P is an asymptote of `g`. How high is it?", p - s * 1.0), Prove = Walk($"The technician stands at `x = {p}`, and the blue arrow ends at `y = {q}`. No blue light is {(A.Top < 0 ? "higher" : "lower")} than this.", p)
            });
            string own = between ? s > 0 ? $"{p} < x <= {Xd}" : $"{Xd} <= x < {p}" : s > 0 ? $"x < {p} or x >= {Xd}" : $"x <= {Xd} or x > {p}", other = between ? s > 0 ? $"x < {p} or x >= {Xd}" : $"x <= {Xd} or x > {p}" : s > 0 ? $"{p} < x <= {Xd}" : $"{Xd} <= x < {p}";
            Questions.Add(below = new Question
            {
                Number = "1.3", Concept = "Where one graph is below the other", Marks = 2, Level = 2, Uses = new[] { "x" }, Ask = $"For which values of `x` is `g(x) {more} f(x)`?", Reply = Reply.Interval(own),
                Slips =
                {
                    new Slip { Code = "wrong-side", Typed = () => other, Help = $"There the purple tube is {(under ? "above" : "below")} the blue one." }, new Slip { Code = "asymptote-included", Typed = () => Closed(own), Help = $"Does `g({p})` exist?" },
                    new Slip { Code = "forgot-the-asymptote", Typed = () => (s > 0) == between ? $"x <= {Xd}" : $"x >= {Xd}", Help = "You have the right end at D. But the graph of `g` has two parts. Look at both of them." }, new Slip { Code = "equal-left-out", Typed = () => own.Replace("=", ""), Help = "At D the two graphs are equally high. Does the sign in the question allow this?" }
                },
                Working = () => new[] { $"The graphs cut each other only at D, where `x = {Xd}`. The graph of `g` jumps at its asymptote `x = {p}`.", $"The graph of `g` is {(under ? "below" : "above")} the graph of `f`, or meets it, for {Each(own)}." },
                Show = Walk($"Walk along the whole wall and look at the ends of the two arrows. Where does the purple arrow end {(under ? "lower" : "higher")} than the blue one?", p - s * (h * 0.5 + 0.5)), Prove = Walk($"On the green part of the walkway, `g` is {(under ? "below" : "above")} `f`, or meets it.", Xd, () => Bars(own))
            });
            Fraction b1 = -2 * p * A, c1 = A * (p * p) + Q, wrong = (Yd - Q) / d * s; string form = $"({Shift("x", p)})^2 {(Q.Top < 0 ? "-" : "+")} {(Q.Top < 0 ? -Q : Q)}";
            Questions.Add(equation = new Question
            {
                Number = "1.4", Concept = "Equation of a parabola from its turning point", Marks = 3, Level = 2, Ask = "Determine the equation of `f`. Write it in the form `y = ax^2 + bx + c`.", Reply = Reply.Equation($"y = {TextF}", "y"),
                Slips =
                {
                    new Slip { Code = "sign-of-p", Typed = () => $"y = {Poly("x", A, -b1, c1)}", Help = $"The turning point has `x = {p}`. Which sign does it have inside the bracket?" },
                    new Slip { Code = "constant-is-q", Typed = () => $"y = {Poly("x", A, b1, Q)}", Help = $"`{q}` is the height of P. It is not the `y`-intercept. Multiply out the square." }
                },
                Working = () => new[] { $"`P{Point(p, Q)}` is the turning point, so `y = a{form}`.", $"`D({Xd} ; {Yd})`: `{Yd} = a({Xd} - {Sub(p)})^2 {(Q.Top < 0 ? "-" : "+")} {(Q.Top < 0 ? -Q : Q)}`, so `{(d == 1 ? "" : $"{d * d}")}a = {Yd - Q}`" + (d == 1 ? "" : $" and `a = {A}`"), $"`y = {(A == 1 ? "" : A == -1 ? "-" : A.IsWhole ? $"{A}" : $"{A} ")}{form}`", $"`y = {TextF}`" },
                Show = Walk("You know the turning point P, and you know one more point of `f`. The technician stands at this point's `x`.", Xd), Prove = Walk($"Put `x = {Xd}` into your equation: you get `{Yd}`, the height of D.", Xd)
            });
            if (wrong != A) equation.Slips.Add(new Slip { Code = "forgot-the-square", Typed = () => $"y = {Poly("x", wrong, -2 * p * wrong, wrong * (p * p) + Q)}", Help = $"To find `a`, you must square `{Xd} - {Sub(p)}`." });
            Questions.Add(zero = new Question
            {
                Number = "1.5", Concept = "The x-intercept M of the parabola", Marks = 3, Level = 2, Ask = "Calculate the coordinates of M.", Reply = Reply.Point(M, 0), Follow = () => After(equation, OwnM),
                Slips = { new Slip { Code = "other-intercept", Typed = () => Point(N, 0), Help = $"That is also an `x`-intercept of `f`. But M is to the {Side} of P." }, new Slip { Code = "sign-of-roots", Typed = () => Point(-M, 0), Help = "Which `x` makes the bracket 0?" }, new Slip { Code = "gave-y-intercept", Typed = () => Point(0, c1), Help = "That is where `f` cuts the `y`-axis. On the walkway, `y = 0`." } },
                Working = () => new[] { $"`{TextF} = 0`, so `{Poly("x", 1, -2 * p, p * p - h * h)} = 0`", $"`{Factor("x", Math.Min(M, N))}{Factor("x", Math.Max(M, N))} = 0`, so `x = {Math.Min(M, N)}` or `x = {Math.Max(M, N)}`", $"M is to the {Side} of P, so `M({M} ; 0)`." },
                Show = Walk($"Where the blue tube crosses the walkway, the blue arrow has no length. There are two such places. Which one is M?", p - s * h * 0.5), Prove = Walk($"The technician stands at M, where `f(x) = 0`. The other `x`-intercept is just as far from the dashed line, on the other side.", M)
            });
            Questions.Add(distance = new Question
            {
                Number = "1.6", Concept = "The length between two x-intercepts", Marks = 3, Level = 3, Ask = "Calculate the length of MT.", Reply = Reply.Exact(Long, rounded: 2), Follow = () => After(zero, t => { double own = Math.Abs(Pair(t).x - T.Value); return own < 1e-6 ? null : Reply.Exact(Num(own, 6), rounded: 2); }),
                Slips = { new Slip { Code = "wrong-side-of-the-asymptote", Typed = () => $"{(h > Past.Value ? h - Past : Past - h)}", Help = "Check the sign in your equation for T, and check that you start at M." }, new Slip { Code = "gave-x-of-T", Typed = () => $"{T}", Help = "That is the `x`-coordinate of T. How far is it from M?" }, new Slip { Code = "gave-MN", Typed = () => $"{2 * h}", Help = "That is the distance between the two `x`-intercepts of `f`. T is on the graph of `g`." } },
                Working = () => new[] { $"At T: `{TextG} = 0`", $"`{Bottom} = {(Q == 1 ? "-" : Q == -1 ? "" : $"{-Q}")}({Shift("x", p)})`, so `x = {T}` and `T({T} ; 0)`", $"`MT = {(s > 0 ? $"{T} - {Sub(M)}" : $"{M} - {Sub(T)}")} = {Long}` m" },
                Show = Walk("The red line on the walkway is MT. You know M. At T the purple tube crosses the walkway. What is `g(x)` there?", p + s * Math.Max(1, Past.Value * 0.6), () => { length.To((M, 0), (T.Value, 0)); length.Visible = true; }), Prove = Walk($"MT is `{Long}` m long: `{h}` m from M to the asymptote, and `{Past}` m from the asymptote to T.", T.Value, () => { length.To((M, 0), (T.Value, 0)); length.Visible = true; })
            });
            string set = Negative(M, N, T);
            Questions.Add(product = new Question
            {
                Number = "1.7", Concept = "Where the product of two functions is not positive", Marks = 3, Level = 3, Uses = new[] { "x" }, Ask = "For which values of `x` is `f(x) * g(x) <= 0`?", Reply = Reply.Interval(set),
                Follow = () => After(zero, t => { double own = Pair(t).x; if (s * (p - own) < 0.01 || Math.Abs(own) > 1e4) return null; var u = new Fraction((long)Math.Round(own * 1000), 1000); return Reply.Interval(Negative(u, 2 * p - u, T)); }),
                Slips =
                {
                    new Slip { Code = "wrong-side", Typed = () => Where(-1, (M, false), (N, false), (T, false), (p, true)), Help = "There the arrows point in the same direction. What is the sign of the product then?" }, new Slip { Code = "asymptote-included", Typed = () => Closed(set), Help = $"Does `g({p})` exist?" },
                    new Slip { Code = "used-only-f", Typed = () => A.Top < 0 ? $"x <= {Math.Min(M, N)} or x >= {Math.Max(M, N)}" : $"{Math.Min(M, N)} <= x <= {Math.Max(M, N)}", Help = "That is where `f(x) <= 0`. The sign of `g(x)` counts too." }, new Slip { Code = "equal-left-out", Typed = () => set.Replace("=", ""), Help = "What is the product at M and at T? Does the sign in the question allow this?" }
                },
                Working = () => new[] { "The product is negative where one graph is above the `x`-axis and the other one is below it. It is 0 at the `x`-intercepts.", $"The signs change at the `x`-intercepts `{M}`, `{N}` and `{T}`, and at the asymptote `x = {p}`.", string.Join(" or ", set.Split(new[] { " or " }, StringSplitOptions.None).Select(t => $"`{t}`")) },
                Show = Walk("One arrow up and one arrow down: which sign does the product have? Walk along the whole wall, and stop where an arrow changes its direction.", p - s * h * 0.5), Prove = Walk("On the green parts of the walkway, one arrow points up and the other one points down. Each green part ends where an arrow has no length, or at the asymptote.", p - s * (h + 1), () => Bars(set))
            });
            string Two(int a, int b) => $"k = {Math.Min(a, b)} or k = {Math.Max(a, b)}"; Fraction size = m.Top < 0 ? -m : m; string of = size == 1 ? "" : size.IsWhole ? $"{size}" : $"{size} ";
            Questions.Add(area = new Question
            {
                Number = "1.8", Concept = "A right-angled triangle on a line", Marks = 4, Level = 4, Uses = new[] { "k" }, Ask = $"A cable goes through M. It is the straight line `h(x) = {TextH}`. A banner in the form of a triangle hangs between the cable and the walkway. Its corners are M, `E(k ; 0)` and F, where F is on the cable and `M hat(E) F = 90°`. Calculate the values of `k` for which the area of the banner is {Size} m².", Reply = Hinted(Reply.Values(Two(M - w, M + w)), "k = … or k = …"),
                Slips =
                {
                    new Slip { Code = "measured-from-the-origin", Typed = () => Two(-w, w), Help = "You have the length of ME. But `k` is measured from the origin, and M is not at the origin." }, new Slip { Code = "sign-of-M", Typed = () => Two(-M - w, -M + w), Help = $"The base is `k - {Sub(M)}`. Look at the sign." },
                    new Slip { Code = "forgot-the-half", Typed = () => $"k = {M} - {w}/sqrt(2) or k = {M} + {w}/sqrt(2)", Help = "The area of a triangle is half of base times height." }
                },
                Working = () => new[] { $"The base is `ME = k - {Sub(M)}`".Replace($"k - {Sub(M)}", Shift("k", M)) + $", and the height is `EF = {Sum((m, "k"), (C, ""))}`.", $"`1/2 ({Shift("k", M)})({Sum((size, "k"), (-size * M, ""))}) = {Size}`" + (m.Top < 0 ? ", because an area is positive" : ""), $"`({Shift("k", M)})^2 = {w * w}`, so `{Shift("k", M)} = +-{w}`", $"`k = {Math.Min(M - w, M + w)}` or `k = {Math.Max(M - w, M + w)}`" },
                Show = Carry("Move the red post. The base of the banner is on the walkway, and the post is its height. Write both of them with `k`. The post can stand on both sides of M.", M + 1.5), Prove = Carry($"The post stands {w} m from M. The area is {Say(Size.Value)} m². Move the post to the other side, just as far from M: the area is the same.", M + w)
            });
        }
        /// <summary>Where f(x)·g(x) ≤ 0. On the far right one graph is above the x-axis and the other one is below it.</summary>
        string Negative(Fraction m, Fraction n, Fraction t) => Where(1, (m, false), (n, false), (t, false), (p, true));
        /// <summary>The same answer, but with the asymptote as a part of it.</summary>
        string Closed(string set) => set.Replace($"< {p} ", $"<= {p} ").Replace($"> {p} ", $">= {p} ").Replace($"{p} < x", $"{p} <= x").Replace($"x < {p}", $"x <= {p}").Replace($"x > {p}", $"x >= {p}");
        /// <summary>The x-intercept, on the side of M, of the parabola that the learner found.</summary>
        Reply OwnM(string typed)
        {
            var e = Expr.Read(typed.Substring(typed.IndexOf('=') + 1)); double Y(double v) => e.At(_ => v); double c = Y(0), a = (Y(1) + Y(-1)) / 2 - c, b = (Y(1) - Y(-1)) / 2; if (!Expr.Real(c) || !Expr.Real(a) || Math.Abs(a) < 1e-9 || Math.Abs(Y(2) - 4 * a - 2 * b - c) > 1e-6 || b * b - 4 * a * c < 1e-9) return null;
            return Reply.Point($"({Num(-b / (2 * a) - s * Math.Sqrt(b * b - 4 * a * c) / Math.Abs(2 * a), 6)} ; 0)", 2);
        }
    }
}
