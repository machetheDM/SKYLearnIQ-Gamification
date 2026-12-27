using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A stencil is a clear sheet with a curve cut into it, the cubic f. The learner slides it along the wall, f(x - p), or turns it over, -f(x). A second
    /// stencil, g, doesn't exist yet: there is only a list of facts, and the learner draws its curve by placing three points. The turning points of f are 4
    /// apart and differ by 32 in height, so the gradient one unit outside them is 15 and one unit inside them is 9. While an image point is still asked,
    /// the numbers and the squares of the plane are hidden when the stencil is moved.
    /// </summary>
    public class StencilWall : MathsProblem
    {
        const string Ink = "0F172A", Main = "1D4ED8", Pale = "94A3B8", Water = "0369A1", Touch = "7C3AED", Cross = "C2410C", Mine = "B45309", Good = "047857"; const double Half = 8;
        // f: a = 1 or -1, turning points at u and u + 4, y-intercept d. The slide is move. P is at xp, and the tangent of 1.6 touches at xt. g touches at b, cuts at c, and turns again at t.
        int a, u, d, move, xp, xt, b, c, t, sense, tall; bool positive;
        int V => u + 4; int F(int x) => a * (x * x * x - 3 * (u + 2) * x * x + 3 * u * V * x) + d; double F(double x) => a * ((x - 3 * (u + 2)) * x + 3 * u * V) * x + d; int D1(int x) => 3 * a * (x - u) * (x - V);
        string TextF => Poly("x", a, -3 * a * (u + 2), 3 * a * u * V, d); string TextD => Poly("x", 3 * a, -6 * a * (u + 2), 3 * a * u * V); int Cuts => F(-move); int Low => Math.Min(F(u), F(V)); int Top => Math.Max(F(u), F(V)); string Moved => $"f({Poly("x", 1, -move)})";
        double G(double x) => 24.0 * (x - b) * (x - b) * (x - c) / ((t - b) * (t - b) * (t - c)) * Side; int Side => -sense * Math.Sign(c - b);      // sense: the sign of x³ in g. Side: 1 when the other turning point is above the axis

        Plane plane; Shape sheet, rim; Curve graph, old, sketch; Outline level, line, normal; readonly Spot[] ends = new Spot[2], roots = new Spot[3], marks = new Spot[3]; Spot point, cut; Region over; Name name; readonly Handle[] grips = new Handle[3]; readonly double[] gx = new double[3], gy = new double[3];
        LabChoice mode, which; LabSlider slide, k, px, py; Question flip, shift, count, draw; bool turned, moving; double turn; int look; static readonly string[] Letters = { "A", "B", "C" };                                         // look: 0 nothing, 1 the tangent at P, 2 and the line perpendicular to it, 3 a line with the angle, 4 the tangent with the angle, 5 the values of k

        public override string Id => "exam-calculus-shifted-cubic";
        public override string Title => "The stencil on the wall";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Slide a cubic graph and turn it over, find lines that touch it, and draw another cubic from a list of facts, without its equation.";
        public override string[] Problem => new[]
        {
            "Lesedi paints curves on the wall of a crèche in Mangaung. She uses a stencil: a clear plastic sheet with a curve cut into it. She can slide the stencil along the wall, or turn it over.",
            $"In its first position, the curve is the graph of `f(x) = {TextF}`.",
            $"The turning points of `f` are `D({u} ; {F(u)})` and `E({V} ; {F(V)})`.",
            "For the last question, Lesedi needs a second stencil, `g`. She has only some facts about its curve."
        };
        public override string[] PastPapers => new[] { "NSC November 2021 P1, question 10", "NSC May/June 2021 P1, question 10.1", "NSC May/June 2026 P1, question 8", "NSC November 2019 P1, question 7.4" };
        public override string Model => "The heights are drawn much smaller than the distances on the x-axis. So the angles in the scene are not the real angles: two perpendicular lines don't look perpendicular here.";
        public override string[] DataSheet => new[] { "`m = tan theta`", "Perpendicular lines: `m_1 * m_2 = -1`", "`y - y_1 = m(x - x_1)`" };

        void Choose()
        {
            a = Random.Next(2) * 2 - 1; do { u = -5 + Random.Next(7); move = (1 + Random.Next(3)) * (Random.Next(2) * 2 - 1); d = 0; int top = 6 + Random.Next(23); d = top - Top; } while (u == 0 || V == 0 || u + move >= 0 || V + move <= 0 || d == 0 || Low == 0 || d == F(-move) || Math.Abs(d) > 40);
            var outer = new[] { u - 1, V + 1 }; var all = new[] { u - 1, u + 1, u + 2, V - 1, V + 1 }; var fit = a > 0 ? outer : all.Where(x => x != u + 2).ToArray(); xt = fit[Random.Next(fit.Length)]; if (F(xt) == D1(xt)) { Choose(); return; } do xp = all[Random.Next(5)]; while (xp == xt || xp == 0 || D1(xp) == D1(xt)); positive = Random.Next(2) == 0;
            do { int way = (Random.Next(2) * 2 - 1) * (1 + Random.Next(2)); b = -5 + Random.Next(11); c = b + 3 * way; t = b + 2 * way; } while (Math.Abs(c) > 6 || b == 0 || c == 0 || t == 0); sense = Random.Next(2) * 2 - 1;
            tall = 10 * (int)Math.Ceiling((Math.Max(Top, -Low) + 7) / 10.0);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusWorkshop"; plane = new Plane(Scene, -Half, Half, -tall, tall, 14.4 / 16, 10.0 / (2 * tall), new V3(0, 5.4, 0)) { StepX = 1, StepY = 10, Board = "FFFDF6" };
            sheet = Scene.Shape("7DB4FF", 0.2, true); rim = Scene.Shape("3B82F6", 1, true); old = plane.Curve(Pale, F); old.Dashed = true; graph = plane.Curve(Main, Curved); graph.Pixels = 4.5; sketch = plane.Curve(Mine, x => draw.Closed ? G(x) : Sketch(x)); sketch.Pixels = 4.5;
            level = plane.Line(Water); level.Pixels = 3.5; line = plane.Line(Touch); line.Pixels = 3.5; normal = plane.Line(Cross); normal.Pixels = 3.5; over = plane.Region("FACC15", _ => HighK, -Half, Half, 0.4); over.Under = _ => LowK;
            for (int i = 0; i < 2; i++) ends[i] = plane.Spot(Main, 0, 0, i == 0 ? "D" : "E", 90); for (int i = 0; i < 3; i++) { roots[i] = plane.Spot(Water, 0, 0); marks[i] = plane.Spot(Mine, 0, 0, Letters[i], 60); } point = plane.Spot(Touch, 0, 0, " ", 0); cut = plane.Spot(Cross, 0, 0, " ", 0); name = plane.Name("`f`", 0, 0, 0, Main);

            mode = Choice("mode", "What do you want to do?", new[] { "Move the stencil", "Put a line across it", "Draw stencil g" }, () => { look = 0; Message = mode.Index == 0 ? "Slide the stencil, or turn it over. The dashed curve is its first position." : mode.Index == 1 ? "Move the blue line up and down. Where does it meet the curve?" : "Drag A to the place where `g` cuts the `x`-axis. Drag B and C to the turning points."; });
            slide = Slider("slide", "Slide the stencil", -3, 3, 1, 0, "", () => look = 0); slide.Visible = () => mode.Index < 2; k = Slider("k", "The line `y = k`", -tall + 2, tall - 2, 1, 0, "", () => look = 0); k.Visible = () => mode.Index == 1; k.Format = v => count.Closed ? Text.Num(v) : "?";
            var over1 = Button("turn", "", () => { look = 0; turned = !turned; }, true); over1.Text = () => turned ? "Turn the stencil back" : "Turn the stencil over"; over1.Visible = () => mode.Index == 0;
            which = Choice("point", "Which point do you move?", Letters, Pick); which.Visible = () => Drawing; px = Slider("px", "`x`", -7, 7, 0.5, 0, "", () => Put(which.Index, px.Value, gy[which.Index])); py = Slider("py", "Height", -tall + 6, tall - 6, 2, 0, "", () => Put(which.Index, gx[which.Index], py.Value)); px.Visible = () => Drawing; py.Visible = () => Drawing && which.Index > 0;
            for (int i = 0; i < 3; i++) { int n = i; grips[i] = plane.Grip(Letters[i], "point " + Letters[i], 0, 0, (x, y) => { which.Index = n; Put(n, x, 2 * Math.Round(y / 2)); }, 0.5, i == 0 ? "1D4ED8" : "DC2626"); } gx[0] = 6.5; gx[1] = -6.5; gy[1] = 12; gx[2] = 3.5; gy[2] = -12;
            Pick(); Ask(); Read("The curve", () => mode.Index == 2 ? "`y = g(x)`" : turned ? $"`y = -{Slid}`" : $"`y = {Slid}`"); Read("Points", () => Drawing ? $"`{Letters[which.Index]}`, `x = {Num(gx[which.Index])}`" : mode.Index == 1 && !turned ? Signs() : "–");
            Formula = () => mode.Index == 2 ? "`g(x) = ?`" : look == 4 ? $"`y = {Tangent}`" : look == 2 ? $"`y = {Normal}`" : mode.Index == 1 && !turned ? $"`{Slid} = {(count.Closed ? $"col(7DB4FF ; {Num(k.Value)})" : "col(7DB4FF ; k)")}`" : $"`f(x) = {TextF}`";
            Message = "Slide the stencil, or turn it over. The dashed curve is its first position. The numbers on the axes are hidden while you still have to find the new points.";
        }
        string Slid => slide.Value == 0 ? "f(x)" : $"f({Poly("x", 1, -(int)slide.Value)})"; double Curved(double x) => F(x - slide.Value) * Math.Cos(Math.PI * turn); bool Drawing => mode.Index == 2 && !draw.Closed;
        int LowK => a > 0 == positive ? Low : Cuts; int HighK => a > 0 == positive ? Cuts : Top;                // positive: one negative root and two positive ones
        string Tangent => Poly("x", D1(xt), F(xt) - D1(xt) * xt); Fraction Up => new Fraction(-1, D1(xp)); string Normal => Poly("x", Up, F(xp) - Up * xp);
        string Signs() { var all = Zeros(x => F(x - slide.Value) - k.Value - 1e-7); int left = all.Count(x => x < 0); return string.Join(", ", new[] { left == 0 ? "" : $"{left} left of 0", all.Count == left ? "" : $"{all.Count - left} right of 0" }.Where(s => s != "")); }
        void Pick() { moving = true; px.Value = gx[which.Index]; py.Value = gy[which.Index]; moving = false; }
        void Put(int i, double x, double y) { if (moving) return; gx[i] = Math.Max(px.Min, Math.Min(px.Max, x)); gy[i] = i == 0 ? 0 : Math.Max(py.Min, Math.Min(py.Max, y)); Pick(); }

        /// <summary>The curve through the learner's points: a cubic between and beyond the two turning points, but on the side of A it bends to go through A.</summary>
        double Sketch(double x)
        {
            int l = gx[1] <= gx[2] ? 1 : 2, r = 3 - l; double t1 = gx[l], t2 = gx[r], h1 = gy[l], h2 = gy[r], cutAt = gx[0]; if (t2 - t1 < 0.4) return double.NaN;
            double End(double at, double h, double other) => h * (h - other) > 0 ? h * (1 - Math.Pow((x - at) / (cutAt - at), 2)) : double.NaN; double own = double.NaN;
            if (x < t1 && cutAt < t1) own = End(t1, h1, h2); if (x > t2 && cutAt > t2) own = End(t2, h2, h1); if (!double.IsNaN(own)) return own;
            double s = (x - t1) / (t2 - t1); return h1 + (h2 - h1) * s * s * (3 - 2 * s);
        }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 66); double goal = turned ? 1 : 0; turn = dt <= 0 ? goal : turn + Math.Max(-dt / 1.2, Math.Min(dt / 1.2, goal - turn)); bool f = mode.Index < 2, still = slide.Value == 0 && !turned; double p = slide.Value, face = Math.Cos(Math.PI * turn), side = Math.Sin(Math.PI * turn);
            plane.Numbers = plane.Grid = !f || still && turn == 0 || (!turned || flip.Closed) && (p == 0 || shift.Closed);
            graph.Visible = name.Visible = f; old.Visible = f && (!still || turn > 0); graph.From = Math.Max(-Half, u - 2.4 + p); graph.To = Math.Min(Half, V + 2.4 + p); old.From = Math.Max(-Half, u - 2.4); old.To = Math.Min(Half, V + 2.4); sheet.Visible = rim.Visible = f;
            if (f) { V3 At(double x, double y) => plane.At(x, y * face, 2) + new V3(0, 0, -Math.Abs(y * side * plane.UnitY)); double l = graph.From, r = graph.To, h = tall - 1; sheet.Fill(new[] { At(l, -h), At(l, h), At(r, h), At(r, -h) }, new V3(0, 0, -1)); double w = 2 * plane.Pixel; rim.Strips(new[] { (At(l, -h), At(l, h)), (At(l, h), At(r, h)), (At(r, h), At(r, -h)), (At(r, -h), At(l, -h)) }, w, new V3(0, 0, -1)); }
            for (int i = 0; i < 2; i++) { int x = i == 0 ? u : V; bool known = still || turned && p == 0 && flip.Closed || !turned && p != 0 && shift.Closed; double y = F(x) * face; ends[i].Visible = f && look is 0 or 5; ends[i].To(x + p, y); ends[i].Name.Side = y > 0 != (F(x) == Top == (face > 0)) ? -90 : F(x) == Top == (face > 0) ? 90 : -90; ends[i].Name.Text = (i == 0 ? "D" : "E") + (still ? "" : "′") + (known ? $" `({x + p} ; {Num(F(x) * (turned ? -1 : 1))})`" : ""); }
            double place = a > 0 ? graph.To : graph.From; while (Math.Abs(Curved(place)) > tall * 0.86) place -= a * 0.02; name.To(place, Curved(place)); name.Side = a > 0 ? 0 : 180; name.Text = turned ? $"`-{Slid}`" : $"`{Slid}`";
            level.Visible = mode.Index == 1; level.To((-Half, k.Value), (Half, k.Value)); var meet = level.Visible ? Zeros(x => Curved(x) - k.Value - 1e-7).Where(x => x > graph.From && x < graph.To).ToList() : new List<double>(); for (int i = 0; i < 3; i++) { roots[i].Visible = i < meet.Count; if (i < meet.Count) roots[i].To(meet[i], k.Value); } over.Visible = look == 5;
            line.Visible = f && look >= 1 && look <= 4; normal.Visible = f && look == 2; point.Visible = f && look is 1 or 2 or 4; cut.Visible = false; if (look is 1 or 2) { line.To(plane.Ends(xp, F(xp), D1(xp))); normal.To(plane.Ends(xp, F(xp), Up.Value)); point.To(xp, F(xp)); point.Name.Text = $"`P({xp} ; {F(xp)})`"; point.Name.Side = xp > 0 ? 180 : 0; }
            if (look == 3) { double Place(int x) => x - F(x) / (double)D1(x); double far = Enumerable.Range(-6, 13).Select(x => (double)x).OrderByDescending(x => Math.Min(3, Math.Min(Math.Abs(x - Place(xt)), Math.Abs(x - Place(2 * (u + 2) - xt))))).ThenBy(x => Math.Abs(x - xt)).First(); line.To(plane.Ends(far, 0, D1(xt))); } if (look == 4) { line.To(plane.Ends(xt, F(xt), D1(xt))); point.To(xt, F(xt)); point.Name.Text = $"`({xt} ; {F(xt)})`"; point.Name.Side = xt > 0 ? 180 : 0; }
            sketch.Visible = mode.Index == 2; for (int i = 0; i < 3; i++) { marks[i].Visible = mode.Index == 2; grips[i].Visible = Drawing; plane.Put(grips[i], gx[i], gy[i]); int real = i == 0 ? c : i == 1 == b < t ? b : t; if (draw.Closed) { marks[i].To(real, G(real)); marks[i].Name.Text = Scene.ScreenWide < 480 ? Letters[i] : $"{Letters[i]}, `x = {real}`"; } else marks[i].To(gx[i], gy[i]); marks[i].Name.Side = marks[i].Y < 0 ? -90 : 90; }
        }

        Action See(string say, int which = 0, int how = 0, int by = 0, bool flat = true, double at = double.NaN) => () => { mode.Index = which; turned = !flat; slide.Value = by; look = how; if (!double.IsNaN(at)) k.Value = Math.Round(at); Message = say; };

        void Ask()
        {
            string y0 = $"(0 ; {d})", slides = move > 0 ? $"{move} to the right" : $"{-move} to the left"; double angle = Math.Atan(D1(xt)) * 180 / Math.PI; if (angle < 0) angle += 180; int g = D1(xt), other = 2 * (u + 2) - xt; string where = xt < u ? "to the left of D" : xt > V ? "to the right of E" : xt < u + 2 ? $"where `x < {u + 2}`" : $"where `x > {u + 2}`"; Question derived;
            Questions.Add(derived = new Question
            {
                Number = "1.1", Concept = "Derivative of a cubic", Marks = 2, Level = 1, Ask = "Write down `f'(x)`.", Reply = Reply.Expression($"f'(x) = {TextD}"),
                Slips = { new Slip { Code = "constant-stays", Typed = () => Poly("x", 3 * a, -6 * a * (u + 2), 3 * a * u * V + d), Help = $"The derivative of a constant such as {Minus(d)} is 0." }, new Slip { Code = "power-not-lower", Typed = () => Poly("x", 3 * a, -6 * a * (u + 2), 3 * a * u * V, 0), Help = "You multiplied by each power, but each power must also become 1 less." } },
                Working = () => new[] { $"`f'(x) = {TextD}`. Multiply by the power, and then make the power 1 less." },
                Show = See("This is the curve of `f`. The derivative gives its gradient at every point. At D and E the gradient is 0: use that to test your answer."), Prove = See($"Test it at D: `f'({u}) = 0`. And at E: `f'({V}) = 0`.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "The y-intercept of a cubic", Marks = 1, Level = 1, Ask = "Write down the coordinates of the `y`-intercept of `f`.", Reply = Reply.Point(y0),
                Slips = { new Slip { Code = "coordinates-exchanged", Typed = () => $"({d} ; 0)", Help = "That point is on the `x`-axis. On the `y`-axis, `x = 0`." } },
                Working = () => new[] { $"`f(0) = {d}`, so the `y`-intercept is `{y0}`" }, Show = See("Where does the curve cut the `y`-axis? Put `x = 0` into the equation.")
            });
            Questions.Add(flip = new Question
            {
                Number = "1.3", Concept = "A turning point of −f(x)", Marks = 1, Level = 1, Ask = "Lesedi turns the stencil over, so that the curve is now `y = -f(x)`. Write down the coordinates of the image of the turning point D.", Reply = Reply.Point(u, -F(u)),
                Slips = { new Slip { Code = "reflected-in-y-axis", Typed = () => $"({-u} ; {F(u)})", Help = "That is the image on `y = f(-x)`, a reflection in the `y`-axis. The minus sign stands in front of `f(x)`, so it changes the height." }, new Slip { Code = "both-signs", Typed = () => $"({-u} ; {-F(u)})", Help = "Only one coordinate changes its sign. Which one does the minus sign in front of `f(x)` change?" } },
                Working = () => new[] { $"`y = -f(x)` is a reflection in the `x`-axis: `x` stays the same, and `y` changes its sign. `D({u} ; {F(u)}) -> D'({u} ; {-F(u)})`" },
                Show = See("The stencil turns over around the `x`-axis. What happens to the height of each point, and what happens to its `x`-coordinate?", flat: false), Prove = See($"The image is as far from the `x`-axis as D, but on the other side: `({u} ; {-F(u)})`.", flat: false)
            });
            Questions.Add(shift = new Question
            {
                Number = "1.4", Concept = "A turning point of f(x − p)", Marks = 1, Level = 1, Ask = $"She puts the stencil back in its first position. Then she slides it, so that the curve is `y = {Moved}`. Write down the coordinates of the image of the turning point E.", Reply = Reply.Point(V + move, F(V)),
                Slips = { new Slip { Code = "wrong-way", Typed = () => $"({V - move} ; {F(V)})", Help = $"You moved the point the other way. For which `x` is the number in the bracket equal to {Minus(V)}?" }, new Slip { Code = "moved-up-or-down", Typed = () => $"({V} ; {F(V) + move})", Help = "The number stands inside the bracket, with `x`. So the curve moves left or right, and not up or down." } },
                Working = () => new[] { $"`y = {Moved}` is a shift of {slides}: `E({V} ; {F(V)}) -> E'({V + move} ; {F(V)})`" },
                Show = See($"This is only an example: the curve is `y = f({Poly("x", 1, -Example)})` now. Look which way the stencil has moved. Then do the same for `y = {Moved}`.", by: Example), Prove = See($"The stencil has moved {slides}. The heights stay the same.", by: move)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "The line perpendicular to a tangent", Marks = 3, Level = 2, Ask = $"The stencil is back in its first position. `P({xp} ; {F(xp)})` is a point on the graph of `f`. Determine the equation of the line through P that is perpendicular to the tangent to `f` at P.", Reply = Reply.Equation($"y = {Normal}", "y"),
                Follow = () => { if (!derived.Missed) return null; var e = Learners(derived.Typed, "x"); if (e == null) return null; double m = e.At(_ => xp); if (!Expr.Real(m) || Math.Abs(m) < 1e-9 || Math.Abs(m - Math.Round(m)) > 1e-9) return null; var w = new Fraction(-1, (long)Math.Round(m)); return Reply.Equation($"y = {Poly("x", w, F(xp) - w * xp)}", "y"); },
                Slips = { new Slip { Code = "the-tangent-itself", Typed = () => $"y = {Poly("x", D1(xp), F(xp) - D1(xp) * xp)}", Help = "That is the tangent. For a perpendicular line, the product of the two gradients is −1." }, new Slip { Code = "sign-not-changed", Typed = () => $"y = {Poly("x", -Up, F(xp) + Up * xp)}", Help = "You turned the fraction over, but its sign must change too: `m_1 * m_2 = -1`." } },
                Working = () => new[] { $"`f'({xp}) = {D1(xp)}`, the gradient of the tangent", $"The gradient of the perpendicular line is `{Up}`", $"`y - {Bracket(F(xp))} = {Up}(x - {Bracket(xp)})`, so `y = {Normal}`" },
                Show = See("The purple line is the tangent at P. First find its gradient. What is then the gradient of a line that is perpendicular to it?", 0, 1), Prove = See("The orange line is your line. It doesn't look perpendicular, because the heights in the scene are drawn much smaller. The gradients prove it: their product is −1.", 0, 2)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Tangent with a given angle of inclination", Marks = 5, Level = 3, Ask = $"A tangent to `f` has an angle of inclination of {Fixed(angle, 2)}°. It touches the graph {where}. Determine the equation of this tangent. Round its gradient to a whole number.", Reply = Reply.Equation($"y = {Tangent}", "y"),
                Follow = () =>
                {
                    if (!derived.Missed) return null; var e = Learners(derived.Typed, "x"); if (e == null) return null; double low = xt < u ? -20 : xt < u + 2 ? -20 : xt > V ? V : u + 2, high = xt < u ? u : xt < u + 2 ? u + 2 : 20;
                    var at = Zeros(x => e.At(_ => x) - g - 1e-9).Where(x => x > low && x < high).ToArray(); if (at.Length != 1 || Math.Abs(at[0] - Math.Round(at[0])) > 1e-6) return null; int own = (int)Math.Round(at[0]); return Reply.Equation($"y = {Poly("x", g, F(own) - g * own)}", "y");
                },
                Slips = { new Slip { Code = "other-tangent", Typed = () => $"y = {Poly("x", g, F(other) - g * other)}", Help = $"This tangent has the right gradient, but it touches the graph at `x = {other}`. Read again where the tangent must touch." }, new Slip { Code = "derivative-for-y", Typed = () => $"y = {Poly("x", g, g - g * xt)}", Help = "Put `x` into `f(x)`, and not into `f'(x)`, to find the `y`-coordinate of the point." } },
                Working = () => new[] { $"`m = tan {Fixed(angle, 2)}° = {g}`", $"`f'(x) = {g}`, so `{TextD} = {g}`", $"`{Poly("x", 3 * a, -6 * a * (u + 2), 3 * a * u * V - g)} = 0`, so `{(a < 0 ? "-3" : "3")}{Factor("x", xt)}{Factor("x", other)} = 0`", $"`x = {xt}` or `x = {other}`. The tangent touches {where}, so `x = {xt}` and `y = f({xt}) = {F(xt)}`", $"`y - {Bracket(F(xt))} = {g}(x - {Bracket(xt)})`, so `y = {Tangent}`" },
                Show = See($"The purple line has this angle of inclination, but it is in the wrong place. Use the angle to find its gradient. Where does the graph of `f` have the same gradient? Two places are possible, so read the question again.", 0, 3), Prove = See($"The tangent touches the graph at `({xt} ; {F(xt)})`.", 0, 4)
            });
            string kinds = positive ? "ONE negative root and TWO different positive roots" : "TWO different negative roots and ONE positive root"; int fromF = d; bool lowSide = a > 0 == positive; double middle = (LowK + HighK) / 2.0;
            Questions.Add(count = new Question
            {
                Number = "1.7", Concept = "Signs of the roots of a shifted cubic", Marks = 3, Level = 4, Uses = new[] { "slide", "k" }, Ask = $"For which values of `k` does the equation `{Moved} = k` have {kinds}?", Reply = Reply.Interval($"{LowK} < k < {HighK}"),
                Slips = { new Slip { Code = "ignores-signs", Typed = () => $"{Low} < k < {Top}", Help = "For these values there are three different roots. But look at their signs: how many are on each side of the `y`-axis?" }, new Slip { Code = "other-side-of-intercept", Typed = () => lowSide ? $"{Cuts} < k < {Top}" : $"{Low} < k < {Cuts}", Help = "Test one of your values of `k`. How many of its roots are positive, and how many are negative?" } },
                Working = () => new[] { $"`y = {Moved}` is the graph of `f`, shifted {slides}. Three different roots: `{Low} < k < {Top}`", $"A root changes its sign at `x = 0`. The new `y`-intercept is `{Of("f", -move)} = {Cuts}`", $"`{LowK} < k < {HighK}`" },
                Show = See($"Slide the stencil to `y = {Moved}`. Then move the blue line up and down. On which side of the `y`-axis does it meet the curve? When does a meeting point pass the `y`-axis?", 1), Prove = See("With the line in the yellow strip, the roots have the right signs. One edge of the strip is a turning point. The other edge is where the shifted graph cuts the `y`-axis.", 1, 5, move, true, middle)
            });
            if (fromF > Low && fromF < Top) count.Slips.Add(new Slip { Code = "intercept-of-f", Typed = () => lowSide ? $"{Low} < k < {fromF}" : $"{fromF} < k < {Top}", Help = $"{Minus(fromF)} is the `y`-intercept of `f`. Where does the shifted graph cut the `y`-axis?" });
            int one = Math.Min(b, t), two = Math.Max(b, t); bool rises = Side > 0 == b < t;
            Questions.Add(draw = new Question
            {
                Number = "1.8", Concept = "Draw a cubic from facts about f and f′", Marks = 4, Level = 3, Uses = new[] { "point", "px", "py" },
                Ask = $"The curve of the second stencil is a cubic graph, `g`. These are the facts: `g({c}) = 0`; `g({b}) = 0`; `g'({b}) = 0`; `g'({t}) = 0`; and `g'(x) {(rises ? ">" : "<")} 0` only for `{one} < x < {two}`. Draw the graph of `g` without its equation. Drag A to the place where `g` cuts the `x`-axis, and B and C to the two turning points. One height is not known: choose any height for it, but decide if the point is above or below the `x`-axis.",
                Check = Drawn, Solve = () => { mode.Index = 2; gx[0] = c; gx[1] = one; gx[2] = two; gy[1] = one == b ? 0 : 24 * Side; gy[2] = two == b ? 0 : 24 * Side; gy[0] = 0; for (int i = 1; i < 3; i++) gy[i] = Math.Max(py.Min, Math.Min(py.Max, gy[i])); Pick(); },
                Why = $"`g({b}) = 0` and `g'({b}) = 0`, so the graph touches the `x`-axis at `x = {b}`: that is a turning point. `g({c}) = 0`, so the graph also cuts the `x`-axis at `x = {c}`. `g'({t}) = 0`, so the other turning point is at `x = {t}`. The graph {(rises ? "goes up" : "goes down")} only between `x = {one}` and `x = {two}`, so the turning point at `x = {t}` is {(Side > 0 ? "above" : "below")} the `x`-axis.",
                Show = See("Begin with the facts about `g(x) = 0`. They tell you where the graph meets the `x`-axis. Then use `g'(x) = 0` for the turning points, and the sign of `g'(x)` for up and down.", 2), Prove = See("This is the graph of `g`. Check every fact on it: the two places on the `x`-axis, the two turning points, and where the graph goes up or down.", 2)
            });
        }
        int Example => move > 0 ? move == 1 ? 2 : move - 1 : move == -1 ? -2 : move + 1;
        static string Minus(int v) => v < 0 ? $"−{-v}" : $"{v}"; static string Bracket(int v) => v < 0 ? $"({v})" : $"{v}"; static string Of(string f, int x) => $"{f}({x})";

        /// <summary>One mark each, as in the marking guidelines: the x-intercept, the turning point on the axis, the x of the other one, and the shape.</summary>
        Verdict Drawn()
        {
            if (mode.Index != 2) return Verdict.Unread("Choose \"Draw stencil g\" first.");
            bool cutRight = Math.Abs(gx[0] - c) < 0.1; int on = new[] { 1, 2 }.OrderByDescending(i => (Math.Abs(gx[i] - b) < 0.1 ? 1 : 0) + (Math.Abs(gx[3 - i] - t) < 0.1 ? 1 : 0)).First(), off = 3 - on; bool touches = Math.Abs(gx[on] - b) < 0.1 && Math.Abs(gy[on]) < 0.1, turns = Math.Abs(gx[off] - t) < 0.1, shape = touches && turns && gy[off] * Side > 0;
            if (cutRight && shape) return Verdict.Right(); double part = (cutRight ? 0.25 : 0) + (touches ? 0.25 : 0) + (turns ? 0.25 : 0) + (shape ? 0.25 : 0);
            if (!cutRight) return Verdict.Wrong("intercept", $"Look at A again. Two facts say that `g(x) = 0`. At one of those places the gradient is 0 too, so the graph only touches the axis there. At the other one it cuts the axis.", part);
            if (!touches) return Verdict.Wrong("touching-point", "A is right. Curved find the `x` where `g(x) = 0` AND `g'(x) = 0`. There a turning point lies on the `x`-axis.", part);
            if (!turns) return Verdict.Wrong("turning-point", "A and the turning point on the `x`-axis are right. Which other fact tells you where the gradient is 0?", part);
            return Verdict.Wrong("upside-down", $"The `x`-coordinates are right. But your graph {(gy[off] == 0 ? "stays on the axis" : risesNow() ? "goes up" : "goes down")} between the turning points. What do the facts say about the sign of `g'(x)` there?", part);
            bool risesNow() => gx[1] < gx[2] == gy[2] > gy[1];
        }
    }
}
