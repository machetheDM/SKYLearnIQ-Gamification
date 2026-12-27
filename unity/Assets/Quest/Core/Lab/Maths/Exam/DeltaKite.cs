using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FunctionsExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// A kite whose spine lies on y = x. One edge is the line g(x) = mx + c from A to B on the y-axis, and the other edge is the inverse of g, from A to C on
    /// the x-axis. The learner folds one wing over the spine onto the other one, and moves a point P on g with its image on the inverse.
    /// </summary>
    public class DeltaKite : MathsProblem
    {
        const string InkOfG = "C2410C", InkOfI = "0369A1", Spine = "475569", Red = "DC2626", Good = "10B981", LightG = "FDBA74", LightI = "7DD3FC"; const double High = 10.4;
        int t, e, r; Fraction m; bool above;                       // A(t ; t); E is on g at x = e, and H(g(r) ; r) is on the inverse; above: the question asks where g(x) >= the inverse
        Fraction C => t * (1 - m); int c => (int)C.Top; Fraction G(int x) => m * x + C; double Gx(double x) => m.Value * x + c; double Ix(double x) => (x - c) / m.Value;
        string TextG => Sum((m, "x"), (c, "")); string TextI => Sum((1 / m, "x"), (-C / m, "")); Fraction Half => new Fraction(2 * t - c, 2); Fraction Size => new Fraction(Math.Abs(c) * Math.Abs(2 * t - c), 2);

        Plane plane; Outline lineG, lineI, fold, legX, legY, base1, height, drop, corner, bar; Spot sA, sB, sC, sE, sH, sP, sQ, sK, sImage; Name nameG, nameI, nameS; readonly Shape[] left = new Shape[3], right = new Shape[3]; Shape rods, wing, bead; Handle grip; LabSlider x, turn;
        double lo, hi, unit; bool compare; double bare = double.NaN;             // bare: P is hidden while x has this value, for the questions about lengths
        Question equation, inverse, onAxis, meet, higher, edge, across, area; string built = "";

        public override string Id => "exam-functions-inverse-line";
        public override string Title => "The kite that folds in half";
        public override string Topic => MathsTopic.Functions;
        public override string Aim => "The two front edges of a kite are a straight line and its inverse. Find both equations, the point where the edges meet, the length of an edge and the area of the kite.";
        public override string[] Problem => new[]
        {
            "Aviwe builds a kite for the kite festival in Muizenberg. On the plan, the spine of the kite lies on the line `y = x`. For the journey the kite is folded along the spine, and then one wing lies exactly on the other one.",
            $"One edge of the kite lies on the straight line `g`, and the other edge lies on `g^-1`, the inverse of `g`. The knot `E({e} ; {G(e)})` is on `g`. The knot `H({G(r)} ; {r})` is on `g^-1`.",
            "The two edges meet at A. B is the `y`-intercept of `g`, and C is the `x`-intercept of `g^-1`. The triangle ABC is the cloth of the kite.",
            "1 unit on the axes is 20 cm. Give your answers in the units of the axes."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 6", "NSC November 2022 P1, question 5" };
        public override string Model => "The cloth of a real kite is not flat when it flies, because the wind makes it round. The rods have a thickness, and a line in Mathematics has none. A real kite also ends at B and C, but the lines go on without end.";
        public override string[] DataSheet => new[] { "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`\"Area of a triangle\" = 1/2 * \"base\" * \"height\"`" };

        void Choose()
        {
            var all = new List<(Fraction, int, int, int)>();
            foreach (var (top, under, sizes) in new[] { (2, 1, new[] { 4, 5, 6, 7 }), (1, 2, new[] { 6, 8 }), (3, 1, new[] { 3, 4 }), (1, 3, new[] { 9 }), (2, 3, new[] { 9 }), (3, 2, new[] { 6, 8 }), (4, 3, new[] { 9 }) })
                foreach (int size in sizes) foreach (int side in new[] { -1, 1 })
                {
                    m = new Fraction(top, under); t = size * side; if (top == 2 && under == 1 && t == -6) continue;                             // a paper has this line
                    for (int i = 1; i < size; i++) for (int j = 1; j < size; j++) { int u = i * side, v = j * side; var gu = G(u); var gv = G(v); if (i != j && gu.IsWhole && gv.IsWhole && gu.Top != 0 && gv.Top != 0 && gv != u && gu != u && gv != v) all.Add((m, t, u, v)); }
                }
            var lines = all.Select(o => (o.Item1, o.Item2)).Distinct().ToArray(); var one = lines[Random.Next(lines.Length)]; var fit = all.Where(o => (o.Item1, o.Item2).Equals(one)).ToArray(); (m, t, e, r) = fit[Random.Next(fit.Length)]; above = Random.Next(2) == 0;
        }

        protected override void Build()
        {
            Choose(); double low = Math.Min(0, Math.Min(c, t)), high = Math.Max(0, Math.Max(c, t)), pad = (high - low) * 0.13 + 0.7, mid = (low + high) / 2; lo = low - pad; hi = high + pad; unit = High / (hi - lo); double half = (hi - lo) * 0.7;
            Scene.Room = "FunctionsBeach"; plane = new Plane(Scene, mid - half, mid + half, lo, hi, unit, unit, new V3(-mid * unit, 0.7 - lo * unit, 0)) { StepX = 1, StepY = 1, BoardAlpha = 0.72 };
            var cloth = new[] { "F43F5E", "FBBF24", "22B8A6" }; for (int i = 0; i < 3; i++) { left[i] = Scene.Shape(cloth[i], 0.62, true); right[i] = Scene.Shape(cloth[i], 0.62, true); } rods = Scene.Shape("334155"); wing = Scene.Shape("334155"); bead = Scene.Shape(Red, 1, true).Ball(1, 14);
            fold = plane.Line(Spine, Ends(1, 0)); fold.Dashed = true; fold.Pixels = 2.5; lineG = plane.Line(InkOfG, Ends(m.Value, c)); lineI = plane.Line(InkOfI, Ends(1 / m.Value, -c / m.Value)); lineG.Pixels = lineI.Pixels = 3.5;
            bar = plane.Line(Good); bar.Pixels = 9; legX = plane.Line(Red, (0, c), (t, c)); legY = plane.Line(Red, (t, c), (t, t)); legX.Dashed = legY.Dashed = true; base1 = plane.Line(Red, (0, c), (c, 0)); base1.Pixels = 5; double k = c / 2.0; height = plane.Line(Red, (t, t), (k, k)); height.Pixels = 5; drop = plane.Line(Red); drop.Pixels = 3.5; drop.Dashed = true;
            double q = 11 / 26.0 * (hi - lo) / 20, sx = t > k ? 1 : -1, sb = c > 0 ? 1 : -1; corner = plane.Line(Red, (k + q * sx, k + q * sx), (k + q * sx - q * sb, k + q * sx + q * sb), (k - q * sb, k + q * sb)); corner.Pixels = 2.5;
            sA = plane.Spot("0F172A", t, t, "A", t > 0 ? 45 : 225); sB = plane.Spot("0F172A", 0, c, "B", m.Value > 1 == t > 0 ? 200 : 20); sC = plane.Spot("0F172A", c, 0, "C", m.Value > 1 == t > 0 ? 110 : -70);
            sE = plane.Spot(InkOfG, e, G(e).Value, $"`E({e} ; {G(e)})`", m.Value > 1 ? -20 : 160); sH = plane.Spot(InkOfI, G(r).Value, r, $"`H({G(r)} ; {r})`", m.Value > 1 ? 130 : -40); sImage = plane.Spot(Red, r, G(r).Value, $"`({r} ; {G(r)})`", m.Value > 1 ? -20 : 160);
            sP = plane.Spot(InkOfG, 0, 0, "P", m.Value > 1 ? 0 : 180); sQ = plane.Spot(InkOfI, 0, 0, "`P'`", m.Value > 1 ? 90 : -90); sK = plane.Spot(Red, k, k, "K", t > 0 ? 225 : 45);
            // Each letter stands near the end of its line that is far from A.
            nameG = plane.Name("`g`", 0, 0, 0, InkOfG); nameI = plane.Name("`g^-1`", 0, 0, 90, InkOfI); nameS = plane.Name("`y = x`", 0, 0, 135, Spine); Letter(nameG, lineG); Letter(nameI, lineI); Letter(nameS, fold); Fixed();
            foreach (var (u, v, w, s) in new[] { (-10.5, 9.5, 9.0, 1.3), (11.5, 10.5, 12.0, 1.1), (-13.5, 5.5, 14.0, 1.0) }) { var other = Scene.Add("FunctionsExamKite", u, v, w); other.Scale = s; }

            double from = plane.Y0, to = plane.Y1, g0 = (plane.Y0 - c) / m.Value, g1 = (plane.Y1 - c) / m.Value; from = Math.Ceiling(Math.Max(from, g0) * 4) / 4; to = Math.Floor(Math.Min(to, g1) * 4) / 4;
            x = Slider("x", "The point P on `g`, at `x`", from, to, 0.25, Math.Round(t * 0.5 * 4) / 4); turn = Slider("fold", "Fold the kite along its spine", 0, 180, 5, 0, "°"); grip = plane.Grip("p", "the point P", 0, 0, (u, _) => x.Set(u), 0.25, InkOfG); Ask(); x.Format = u => meet.Closed ? Text.Num(u) : "?";
            Formula = () => $"`g(x) = col({LightG} ; {(equation.Closed ? TextG : "mx + c")})`" + (inverse.Closed ? $" and `g^-1(x) = col({LightI} ; {TextI})`" : ""); ReadAfter(meet, "P on `g`", () => $"`{Point(x.Value, Gx(x.Value))}`"); ReadAfter(meet, "`P'` on `g^-1`", () => $"`{Point(Gx(x.Value), x.Value)}`");
            Clear(); Message = "Fold the kite along its spine. Then drag P along its edge. `P'` is the point that P touches when the kite is folded.";
        }
        void Letter(Name n, Outline line) { var end = line.Points.OrderByDescending(o => Math.Abs(o.x + o.y - 2 * t)).First(); var other = line.Points.First(o => !o.Equals(end)); n.To(end.x + (other.x - end.x) * 0.06, end.y + (other.y - end.y) * 0.06); }
        /// <summary>The part of y = ax + b inside the picture.</summary>
        (double, double)[] Ends(double a, double b)
        { double u = (plane.Y0 - b) / a, v = (plane.Y1 - b) / a, from = Math.Max(plane.X0, Math.Min(u, v)), to = Math.Min(plane.X1, Math.Max(u, v)); return new[] { (from, a * from + b), (to, a * to + b) }; }

        /// <summary>Where a point of the wing with C is when the kite is folded by an angle, in degrees. The spine stays in its place.</summary>
        V3 Turned(double u, double v, double angle, double lift = 0)
        { double s = (u + v) / 2, w = (u - v) / 2, a = angle * Math.PI / 180; return plane.At(s + w * Math.Cos(a), s - w * Math.Cos(a), 0.4 + lift + 2.4 * angle / 180) + plane.Face * (Math.Abs(w) * Math.Sqrt(2) * unit * Math.Sin(a)); }
        /// <summary>Three strips of cloth from the spine to one edge, the same on both sides of the cloth.</summary>
        void Cloth(Shape[] parts, double u, double v, double angle)
        {
            var steps = new[] { 0, 0.38, 0.72, 1 }; double k = c / 2.0; V3 P(double f, bool tip) => Turned(t + ((tip ? u : k) - t) * f, t + ((tip ? v : k) - t) * f, angle);
            for (int i = 0; i < 3; i++) parts[i].Set(new[] { P(steps[i], false), P(steps[i + 1], false), P(steps[i + 1], true), P(steps[i], true) }, new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 });
        }
        /// <summary>The wing with B, the spine and the tail. They don't move.</summary>
        void Fixed()
        {
            double k = c / 2.0, s = k > t ? 1 : -1, size = (hi - lo) * 0.02; Cloth(left, 0, c, 0); var tail = new List<V3>(); double room = s > 0 ? hi - k : k - lo; for (int i = 0; i <= 40; i++) { double d = i / 40.0 * room * 0.8, w = size * Math.Sin(i * 0.5) * Math.Min(1, i / 8.0); tail.Add(plane.At(k + s * d + w, k + s * d - w, 0.3)); }
            rods.Tubes(new[] { (IList<V3>)new[] { plane.At(t, t, 0.6), plane.At(k, k, 0.6) }, new[] { plane.At(t, t, 0.6), plane.At(0, c, 0.6) } }, 0.05); Scene.Shape("F43F5E", 0.8, true).Tubes(new[] { (IList<V3>)tail }, 0.045);
        }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 62); plane.Numbers = plane.Grid = meet.Closed; double v = x.Value, y = Gx(v), a = turn.Value; bool folded = a > 0;
            if (built != $"{a}") { built = $"{a}"; Cloth(right, c, 0, a); wing.Tubes(new[] { (IList<V3>)new[] { Turned(t, t, a, 0.2), Turned(c, 0, a, 0.2) } }, 0.05); }
            bead.Visible = folded; bead.At = Turned(G(r).Value, r, a, 4); bead.Scale = V3.One * (5.5 * plane.Pixel);
            sP.To(v, y); sQ.To(y, v); bool seen = bare != v; grip.Visible = sP.Visible = sP.Name.Visible = seen; sQ.Visible = sQ.Name.Visible = seen && !compare; drop.Visible = compare; if (compare) { drop.To((v, y), (v, Ix(v))); drop.Visible = Math.Abs(y - Ix(v)) > 0.05; } plane.Put(grip, v, y);
        }
        void Clear() { compare = false; bare = double.NaN; foreach (var o in new Drawn[] { bar, legX, legY, base1, height, corner, sK, sImage }) o.Visible = false; nameS.Visible = true; }
        Action Look(string say, double at = double.NaN, double angle = 0, Action also = null) => () => { Clear(); if (!double.IsNaN(at)) x.Value = Math.Max(x.Min, Math.Min(x.Max, Math.Round(at * 4) / 4)); turn.Value = angle; also?.Invoke(); Message = say; };

        /// <summary>The gradient and the y-intercept of the line that the learner typed.</summary>
        static (double m, double c) Line(string typed)
        {
            var g = Expr.Read(typed.Substring(typed.IndexOf('=') + 1)); double c = g.At(_ => 0), m = g.At(_ => 1) - c; if (!Expr.Real(c) || !Expr.Real(m) || Math.Abs(g.At(_ => 3) - 3 * m - c) > 1e-9) throw new MathError("This is not a straight line."); return (m, c);
        }
        static string Tidy(double v) => Num(v, 8);

        void Ask()
        {
            Fraction u = G(r), through = u == e ? 0 : (r - G(e)) / (u - e); string more = above ? ">=" : "<="; bool toRight = above == m.Value > 1; double k = c / 2.0;
            Questions.Add(equation = new Question
            {
                Number = "1.1", Concept = "Equation of a line from a point on its inverse", Marks = 4, Level = 3, Uses = new[] { "fold" }, Ask = "Determine the equation of `g` in the form `y = mx + c`.", Reply = Reply.Equation($"y = {TextG}", "y"),
                Slips = { new Slip { Code = "gave-the-inverse", Typed = () => $"y = {TextI}", Help = "That is the line through H. The question asks for the line through E." } },
                Working = () => new[] { $"`H({u} ; {r})` is on `g^-1`, so `({r} ; {u})` is on `g`.", $"`m = ({G(e)} - {Sub(u)})/({e} - {Sub(r)}) = {m}`", $"`E({e} ; {G(e)})`: `{G(e)} = {(m.IsWhole ? $"{m}" : $"{m} ")}({e}) + c`, so `c = {c}`", $"`y = {TextG}`" },
                Show = Look("You know only one point on `g`. H is on the other wing. Fold the kite, and watch the red bead: it is H. On which line does it land? Which coordinates does it have there?", angle: 120), Prove = Look($"The bead H has landed on the line `g`, at `({r} ; {u})`. Folding along `y = x` changes the places of `x` and `y`.", angle: 180, also: () => sImage.Visible = true)
            });
            if (u != e && through.Low < 20) equation.Slips.Add(new Slip { Code = "used-H-as-a-point-of-g", Typed = () => $"y = {Sum((through, "x"), (G(e) - through * e, ""))}", Help = "This line goes through E and H. But H is not on `g`. It is on the inverse of `g`." });
            Questions.Add(inverse = new Question
            {
                Number = "1.2", Concept = "Equation of the inverse of a line", Marks = 2, Level = 2, Ask = "Write down the equation of `g^-1` in the form `y = ...`", Reply = Hinted(Reply.Equation($"y = {TextI}", "y"), "y = …"), Follow = () => After(equation, s => { var (a, b) = Line(s); return Math.Abs(a) < 1e-9 ? null : Reply.Equation($"y = (x - ({Tidy(b)}))/({Tidy(a)})", "y"); }),
                Slips = { new Slip { Code = "constant-not-divided", Typed = () => $"y = {Sum((1 / m, "x"), (-c, ""))}", Help = $"After you change the places of `x` and `y`, divide every term by `{m}`." }, new Slip { Code = "sign-of-constant", Typed = () => $"y = {Sum((1 / m, "x"), (C / m, ""))}", Help = "The gradient is right. What happens to the sign of the constant when you take it to the other side?" }, new Slip { Code = "changed-the-signs", Typed = () => $"y = {Sum((-m, "x"), (-c, ""))}", Help = "The inverse is not `-g(x)`. Change the places of `x` and `y`, and then solve for `y`." } },
                Working = () => new[] { $"`x = {Sum((m, "y"), (c, ""))}`", $"`y = {TextI}`" },
                Show = Look("Drag P along its edge. `P'` is its image on the other edge. How do you get the coordinates of `P'` from those of P?", t * 0.25), Prove = Look("For every point `(x ; y)` on `g` there is a point `(y ; x)` on `g^-1`. The two lines are mirror images of each other in the line `y = x`.", t * 0.75)
            });
            Questions.Add(onAxis = new Question
            {
                Number = "1.3", Concept = "The x-intercept of the inverse", Marks = 1, Level = 1, Uses = new[] { "fold" }, Ask = "Write down the coordinates of C.", Reply = Reply.Point(c, 0), Follow = () => After(equation, s => Reply.Point($"({Tidy(Line(s).c)} ; 0)", 2)),
                Slips = { new Slip { Code = "gave-B", Typed = () => Point(0, c), Help = "That is B. C is on the `x`-axis." }, new Slip { Code = "intercept-of-g", Typed = () => Point(-C / m, 0), Help = "That is where `g` cuts the `x`-axis. C is on the graph of `g^-1`." }, new Slip { Code = "sign-of-c", Typed = () => Point(-c, 0), Help = "Find the coordinates of B first. What happens to them when you fold the kite?" } },
                Working = () => new[] { $"`B(0 ; {c})` is on `g`, so `C({c} ; 0)` is on `g^-1`." },
                Show = Look("B and C are the two tips of the wings. Fold the kite. On which point does C land?", angle: 90), Prove = Look($"C has landed on B. `B(0 ; {c})` and `C({c} ; 0)` are images of each other.", angle: 180)
            });
            Questions.Add(meet = new Question
            {
                Number = "1.4", Concept = "Where a line meets its inverse", Marks = 3, Level = 2, Ask = "Calculate the coordinates of A.", Reply = Reply.Point(t, t), Follow = () => After(equation, s => { var (a, b) = Line(s); if (Math.Abs(a - 1) < 1e-9) return null; string at = Num(b / (1 - a), 6); return Reply.Point($"({at} ; {at})", 2); }),
                Slips = { new Slip { Code = "sign-of-A", Typed = () => Point(-t, -t), Help = "Look at your signs when you take the terms with `x` to one side. In which quadrant is A?" }, new Slip { Code = "intercept-of-g", Typed = () => Point(-C / m, 0), Help = "That is where `g` cuts the `x`-axis. At A the two edges meet." } },
                Working = () => new[] { "A line and its inverse meet on the line `y = x`.", $"`{TextG} = x`, so " + (m - 1 == 1 ? "" : $"`{Sum((m - 1, "x"))} = {-c}` and ") + $"`x = {t}`", $"`y = {t}`, so `A({t} ; {t})`. Or: `{TextG} = {TextI}`." },
                Show = Look("A is on the spine, so it does not move when you fold the kite. The spine is a part of the line `y = x`. What does this say about the two coordinates of A?", angle: 45), Prove = Look($"P has reached A, and `P'` is at the same place. For `x = {t}` you get `g({t}) = {t}`.", t)
            });
            string set = $"x {(toRight ? ">=" : "<=")} {t}";
            Questions.Add(higher = new Question
            {
                Number = "1.5", Concept = "Where a line is above its inverse", Marks = 2, Level = 2, Uses = new[] { "x" }, Ask = $"For which values of `x` is `g(x) {more} g^-1(x)`?", Reply = Reply.Interval(set), Follow = () => After(meet, s => Reply.Interval($"x {(toRight ? ">=" : "<=")} {Num(Pair(s).x, 6)}", 2)),
                Slips = { new Slip { Code = "wrong-side", Typed = () => $"x {(toRight ? "<=" : ">=")} {t}", Help = $"There the graph of `g` is {(above ? "below" : "above")} the graph of `g^-1`." }, new Slip { Code = "equal-left-out", Typed = () => set.Replace("=", ""), Help = "At A the two lines are equally high. Does the sign in the question allow this?" }, new Slip { Code = "compared-with-zero", Typed = () => $"x {(above ? ">=" : "<=")} {-C / m}", Help = $"That is where `g(x) {more} 0`. Here you compare two graphs." } },
                Working = () => new[] { $"The two graphs meet at A, where `x = {t}`.", $"The graph of `g` is {(above ? "above" : "below")} the graph of `g^-1`, or meets it, for `{set}`." },
                Show = Look("The red dashed line goes straight from P on `g` to the graph of `g^-1`. Move P past A. Which line is higher?", t * 0.5, also: () => compare = true), Prove = Look($"On the green part of the `x`-axis, `g` is {(above ? "higher than" : "lower than")} `g^-1`, or meets it.", toRight ? t + 0.75 : t - 0.75, also: () => { compare = true; bar.To((toRight ? t : plane.X0, 0), (toRight ? plane.X1 : t, 0)); bar.Visible = true; })
            });
            int rise = t - c; long square = (long)t * t + (long)rise * rise; Func<double, double, double> far = (px, py) => Math.Sqrt(px * px + (py - c) * (py - c));
            Questions.Add(edge = new Question
            {
                Number = "1.6", Concept = "The length of an edge on g", Marks = 2, Level = 1, Ask = "Calculate the length of AB.", Reply = Reply.Exact(Root(square), rounded: 2), Follow = () => After(meet, s => { var a = Pair(s); return Reply.Exact(Num(far(a.x, a.y), 6), rounded: 2); }),
                Slips = { new Slip { Code = "sign-of-B", Typed = () => $"sqrt({(long)t * t + (long)(t + c) * (t + c)})", Help = $"Subtract the `y`-coordinates: `{t} - {Sub(c)}`." }, new Slip { Code = "forgot-the-root", Typed = () => $"{square}", Help = "That is `AB^2`. You still have to take the square root." }, new Slip { Code = "added-the-sides", Typed = () => $"{Math.Abs(t) + Math.Abs(rise)}", Help = "You added the two short sides. Use the distance formula." } },
                Working = () => new[] { $"`AB = sqrt(({t} - 0)^2 + ({t} - {Sub(c)})^2)`", $"`AB = {(IsSquare(square) ? "" : Root(square) == $"sqrt({square})" ? "" : $"sqrt({square}) = ")}{Root(square)}`" + (IsSquare(square) ? "" : $", which is about {Exact.Fixed(Math.Sqrt(square), 2)}") },
                Show = Look("The two red dashed lines and the edge AB make a right-angled triangle. How long are the red lines?", also: () => { bare = x.Value; legX.Visible = legY.Visible = true; }), Prove = Look($"The red lines are {Math.Abs(t)} and {Math.Abs(rise)} units long. The theorem of Pythagoras gives AB.", also: () => { bare = x.Value; legX.Visible = legY.Visible = true; })
            });
            string bc = Root(2L * c * c);
            Questions.Add(across = new Question
            {
                Number = "1.7.1", Concept = "The length between the two intercepts", Marks = 1, Level = 1, Ask = "Calculate the length of BC.", Reply = Reply.Exact(bc, rounded: 2), Follow = () => After(onAxis, s => { var a = Pair(s); double d = far(a.x, a.y); return d < 1e-6 ? null : Reply.Exact(Num(d, 6), rounded: 2); }),
                Slips = { new Slip { Code = "added-the-sides", Typed = () => $"{2 * Math.Abs(c)}", Help = "That is OB + OC. BC is shorter, because it is a straight line." }, new Slip { Code = "forgot-the-root", Typed = () => $"{2 * c * c}", Help = "That is `BC^2`. You still have to take the square root." } },
                Working = () => new[] { $"`BC = sqrt(({c})^2 + ({c})^2) = {bc}`, which is about {Exact.Fixed(Math.Sqrt(2.0 * c * c), 2)}" },
                Show = Look("The red line is BC. Which triangle do B, C and the origin make?", also: () => { bare = x.Value; base1.Visible = true; }), Prove = Look($"The origin, B and C make a right-angled triangle. Its two short sides are {Math.Abs(c)} units long.", also: () => { bare = x.Value; base1.Visible = true; })
            });
            Fraction squared = 2 * Half * Half; string ak = squared.IsWhole ? Root(squared.Top) : $"sqrt({squared})", kk = $"{new Fraction(c, 2)}";
            Questions.Add(area = new Question
            {
                Number = "1.7.2", Concept = "The area of a triangle between a line and its inverse", Marks = 4, Level = 4, Uses = new[] { "fold" }, Ask = "Calculate the area of triangle ABC.", Reply = Reply.Exact(Size, rounded: 2), Follow = () => After(meet, s => { var a = Pair(s); double own = Math.Abs(c * (a.x + a.y - c)) / 2; return own < 1e-6 ? null : Reply.Exact(Num(own, 6), rounded: 2); }),
                Slips =
                {
                    new Slip { Code = "forgot-the-half", Typed = () => $"{Size * 2}", Help = "The area of a triangle is half of base times height." }, new Slip { Code = "edge-as-height", Typed = () => $"1/2 * {bc} * {Root(square)}", Help = "AB is not perpendicular to BC, so it is not the height. Which line from A is perpendicular to BC?" },
                    new Slip { Code = "used-two-edges", Typed = () => $"{new Fraction(square, 2)}", Help = "You used AB and AC as base and height. But the angle at A is not 90°." }
                },
                Working = () => new[] { $"`AB = AC`, because `g` and `g^-1` are mirror images. So the height goes from A to K, the midpoint of BC: `K({kk} ; {kk})`.", $"`AK = sqrt(({t} - {Sub(new Fraction(c, 2))})^2 + ({t} - {Sub(new Fraction(c, 2))})^2) = {ak}`", $"`\"Area\" = 1/2 * BC * AK = 1/2 * {bc} * {ak}`", $"`\"Area\" = {Size}` square units" },
                Show = Look("BC is the base. Fold the kite: the two wings are the same. So where does the height from A meet BC?", also: () => { bare = x.Value; base1.Visible = true; }), Prove = Look("The height AK lies on the spine. It cuts BC at 90° in its middle.", also: () => { bare = x.Value; base1.Visible = height.Visible = corner.Visible = sK.Visible = true; })
            });
        }
    }
}
