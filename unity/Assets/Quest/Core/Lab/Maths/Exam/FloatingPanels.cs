using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A map of a dam. The shore is f(x) = k − ax², with the dam wall on the x-axis. A rectangle of solar panels floats on the water, a footpath g leaves the shore at S and comes back
    /// at T, and a pipe runs from the shore to a pump house B. The path is f + m(x − u)²(v − x), or its mirror image, with v − u = 3. B is chosen so that the nearest point of the shore has x = p.
    /// </summary>
    public class FloatingPanels : MathsProblem
    {
        const string Shore = "1D4ED8", Path = "B45309", Pipe = "7C3AED", Panel = "DC2626", InkF = "7DB4FF", InkG = "FBBF24";
        Fraction a, g3, g2, g1, g0; int k, p, b, c, s, t, peak, sign; double A, half;                         // the path runs from x = s to x = t. peak: where it is furthest from the shore
        double F(double x) => k - A * x * x; double Gap(double x) => ((g3.Value * x + g2.Value) * x + g1.Value) * x + g0.Value; double G(double x) => F(x) + Gap(x); double Area(double x) => 2 * x * F(x); double Far(double x) => Math.Sqrt((x - b) * (x - b) + (F(x) - c) * (F(x) - c));
        double Best => Math.Sqrt(k / (3 * A)); int D => k - c; Fraction Y => k - a * p * p; Fraction Rise => Y - c; Fraction Square => (Fraction)((p - b) * (p - b)) + Rise * Rise; Fraction Most => ((g3 * peak + g2) * peak + g1) * peak + g0;
        string TextF => Poly("x", -a, 0, k); string TextG => Poly("x", g3, g2 - a, g1, g0 + k); string TextA => Poly("x", -2 * a, 0, 2 * k, 0); string TextGap => Poly("x", g3, g2, g1, g0); string TextB => Poly("x", a * a, 0, 1 - 2 * a * D, -2 * b, b * b + D * D); string Short => Root(Square.Top);

        Plane plane; Shape water, panels; Curve shore, path; Outline frame, across, pipe, circle, touch; Spot sC, sD, sS, sT, sB, sP, walker, foot; Name nameF, nameG, nameR; Handle grip; LabChoice mode, view; LabSlider x, w, q; Question area, largest, gap, square, nearest; double x0, x1, y0, y1; string key = ""; bool proved;

        public override string Id => "exam-calculus-rectangle-under-curve";
        public override string Title => "Solar panels on a dam";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Find the largest rectangle under a parabola, the largest vertical distance between two graphs, and the shortest distance from a point to a graph.";
        public override string[] Problem => new[]
        {
            $"The picture is a map of a dam on a fruit farm near Grabouw in the Western Cape. On both axes 1 unit is 100 m. The dam wall lies on the `x`-axis. The shore is the graph of `f(x) = {TextF}`, for `y >= 0`.",
            "Zanele, the farmer, wants to float solar panels on the water. They form a rectangle with one side against the dam wall. The corners C and D lie on the shore, and C is the point `(x ; f(x))`, where `x > 0`.",
            $"A footpath is a part of the graph of `g(x) = {TextG}`. It leaves the shore at S, where `x = {s}`, and comes back to the shore at T, where `x = {t}`.",
            $"A pump house stands at `B({b} ; {c})`. A straight pipe must join it to a point P on the shore."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 9.5", "NSC May/June 2024 P1, question 10", "NSC November 2022 P1, question 9", "NSC May/June 2022 P1, question 9.4" };
        public override string Model => "No real shore follows one simple formula, and the water level of a dam changes. The panels, the trees and the pump house are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`" };

        void Choose()
        {
            int Pick(params int[] of) => of[Random.Next(of.Length)]; int kind = Random.Next(7), down, u; bool left; Fraction m;
            if (kind < 3) { a = m = new Fraction(1, 2); p = 2; down = Pick(1, 0, -1); k = Pick(5, 7, 8, 9); (u, left) = new[] { (-3, true), (-3, false), (-2, false) }[Random.Next(3)]; }
            else if (kind < 6) { a = m = new Fraction(1, 3); p = 3; down = Pick(1, 2); k = Pick(6, 7, 8, 10); (u, left) = new[] { (-3, true), (-3, false), (-2, false), (-4, true), (-4, false) }[Random.Next(5)]; }
            else { a = 1; m = new Fraction(1, 2); p = 2; down = 3; k = Pick(7, 8); (u, left) = (-2, false); }
            // The derivative of BP² is 0 at p when b = p + 2ap(ap² − d). A paper has the parabola x² with a point that is 2 below, which is not here.
            var far = p + 2 * a * p * (a * p * p - down); b = (int)far.Top; c = k - down; int v = u + 3; sign = Random.Next(2) * 2 - 1; peak = sign * (left ? u + 2 : u + 1);
            if (left) { g3 = -m * sign; g2 = m * (v + 2 * u); g1 = -m * (u * u + 2 * u * v) * sign; g0 = m * u * u * v; } else { g3 = m * sign; g2 = -m * (2 * v + u); g1 = m * (v * v + 2 * u * v) * sign; g0 = -m * u * v * v; }
            b *= sign; p *= sign; s = Math.Min(sign * u, sign * v); t = s + 3; A = a.Value; half = Math.Sqrt(k / A);
            x0 = Math.Min(-half, b) - 1.1; x1 = Math.Max(half, b) + 1.1; y0 = -0.9; y1 = Math.Max(Math.Max(k, c), Enumerable.Range(0, 31).Max(i => G(s + i / 10.0))) + 1.1;
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusExamHills"; water = Scene.Shape("5BB4DE"); panels = Scene.Shape("1E3A6E"); var bank = Scene.Shape("D9C08A"); var wall = Scene.Shape("9AA3AD"); var way = Scene.Shape("C08A52"); double mx = (x0 + x1) / 2, my = (y0 + y1) / 2;
            plane = new Plane(Scene, x0, x1, y0, y1, 1, 1, new V3(-mx, 0.06, -my), true) { StepX = 1, StepY = 1 }; V3 On(double u, double v, double up) { var o = plane.At(u, v); return new V3(o.X, up, o.Z); }
            water.Sheet(60, 1, (u, v) => { double at = -half + 2 * half * u; return On(at, v * F(at), 0.035); }); bank.Sheet(60, 1, (u, v) => { double wide = half + 0.3, at = -wide + 2 * wide * u; return On(at, v * (k + 0.35) * (1 - at * at / wide / wide), 0.02); });
            var low = On(-half - 0.5, -0.32, 0); var high = On(half + 0.5, -0.04, 0.22); wall.Boxes(new[] { (low, high) });
            way.Sheet(60, 1, (u, v) => { double at = s + 3 * u, m = CalculusShapes.Slope(G, at), n = Math.Sqrt(1 + m * m), side = (v - 0.5) * 0.24; return On(at - m / n * side, G(at) + side / n, 0.045); });
            Country(); var hut = Scene.Add("CalculusExamRondavel", 0, 0, 0); hut.At = On(b, c, 0); hut["Wall"].Colour = "F1E4C8";
            shore = plane.Curve(Shore, F); shore.From = -half; shore.To = half; path = plane.Curve(Path, G); path.From = s; path.To = t; shore.Pixels = path.Pixels = 3;
            frame = plane.Polygon(Panel, null); frame.Pixels = 3; across = plane.Line(Panel); across.Pixels = 4; pipe = plane.Line(Pipe); pipe.Pixels = 5; circle = plane.Line(Pipe); circle.Dashed = true; touch = plane.Line("0F172A"); touch.Pixels = 3; touch.Dashed = true;
            sC = plane.Spot(Panel, 0, 0, "C", 45); sD = plane.Spot(Panel, 0, 0, "D", 135); sS = plane.Spot(Path, s, F(s), "S", 200); sT = plane.Spot(Path, t, F(t), "T", -20); sS.Name.Side = s < 0 && t <= 1 ? 160 : -90; sT.Name.Side = s < 0 && t <= 1 ? -90 : 20;
            sB = plane.Spot(Pipe, b, c, $"`B({b} ; {c})`", 90); sP = plane.Spot(Pipe, 0, 0, "P", sign > 0 ? 200 : -20); walker = plane.Spot(Panel, 0, 0); foot = plane.Spot(Panel, 0, 0); nameF = plane.Name("`f`", sign * half * 0.93, F(half * 0.93), sign > 0 ? 0 : 180, Shore); nameG = plane.Name("`g`", peak, G(peak), 90, Path); nameR = plane.Name("", 0, 0, 0, Panel);

            mode = Choice("mode", "What do you want to move?", new[] { "The solar panels", "A walker on the path", "The pipe" }, () => proved = false); view = Choice("view", "Look from", new[] { "A hill", "Straight above" });
            x = Slider("x", "`x` at the corner C", 0.2, Math.Floor(half * 20 - 1) / 20, 0.05, 1, "", () => proved = false); w = Slider("w", "The walker", s, t, 0.05, sign > 0 ? s : t, "", () => proved = false); double edge = Math.Floor(half * 20) / 20; q = Slider("p", "`x` at the point P", -edge, edge, 0.05, 0, "", () => proved = false);
            x.Visible = () => mode.Index == 0; w.Visible = () => mode.Index == 1; q.Visible = () => mode.Index == 2; w.Format = v => gap.Closed ? Text.Num(v) : "?"; q.Format = v => nearest.Closed ? Text.Num(v) : "?";
            grip = plane.Grip("point", "the red or purple point", 0, 0, (u, _) => { var by = mode.Index == 0 ? x : mode.Index == 1 ? w : q; by.Set(u); }, 0.05, Panel); Ask();
            Formula = () => mode.Index == 1 && Scene.ScreenWide < 480 ? $"`g(x) = col({InkG} ; {TextG})`" : mode.Index == 1 ? $"`f(x) = col({InkF} ; {TextF})` and `g(x) = col({InkG} ; {TextG})`" : mode.Index == 2 ? $"`f(x) = col({InkF} ; {TextF})`" : area.Closed ? $"`A(x) = {TextA}`" : $"`f(x) = col({InkF} ; {TextF})`";
            Read("Area", () => mode.Index != 0 ? "–" : largest.Closed ? Text.Num(Area(x.Value), 2) : "?"); Read("Path to shore", () => mode.Index != 1 ? "–" : gap.Closed ? Text.Num(Gap(w.Value), 2) : "?"); Read("Pipe", () => mode.Index != 2 ? "–" : nearest.Closed ? Text.Num(Far(q.Value), 2) : "?");
            Message = "Drag C along the shore. A wide rectangle is low, and a high rectangle is narrow. Where is the area largest?";
        }

        /// <summary>Trees on the land around the dam. None of them stands on the path, near the pump house or where the pipe can go.</summary>
        void Country()
        {
            var taken = new List<(double x, double y)>();
            for (int i = 0; i < 600 && taken.Count < 14; i++)
            {
                double u = x0 + 0.4 + Random.NextDouble() * (x1 - x0 - 0.8), v = Random.NextDouble() * (y1 - 0.4); bool path = u > s - 0.8 && u < t + 0.8 && v < G(Math.Max(s, Math.Min(t, u))) + 0.9;
                if (v < F(u) + 1.1 || path || u * sign > 0 && v > 0.5 * c || Math.Abs(u) < 0.5 || taken.Any(o => Math.Abs(o.x - u) + Math.Abs(o.y - v) < 1.1)) continue;
                var at = plane.At(u, v); Scene.Add("CalculusExamTree", at.X, 0, at.Z); taken.Add((u, v));
            }
        }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 66, view.Index == 0 ? 0.08 * Scene.ScreenWide : 26); if (view.Index == 0) { Scene.Pitch = 60; Scene.Yaw = 0; Scene.Distance *= 0.97; Scene.Target += new V3(0, 0, -0.2); }
            int now = mode.Index; bool one = now == 0, two = now == 1, three = now == 2; panels.Visible = frame.Visible = sC.Visible = sD.Visible = one; grip.Colour = Panel; across.Visible = walker.Visible = foot.Visible = two; pipe.Visible = sP.Visible = three; circle.Visible = touch.Visible = three && proved; grip.Visible = !circle.Visible; nameR.Visible = false;
            path.Visible = nameG.Visible = sS.Visible = sT.Visible = !three || !proved;
            if (one)
            {
                double u = x.Value, h = F(u); frame.To((-u, 0), (u, 0), (u, h), (-u, h)); sC.To(u, h); sD.To(-u, h); plane.Put(grip, u, h); string id = $"{u}"; if (id == key) return; key = id;
                int across_ = Math.Max(1, (int)Math.Round(2 * u / 0.62)), up = Math.Max(1, (int)Math.Round(h / 0.5)); double wide = 2 * u / across_, tall = h / up; var all = new List<(V3, V3)>();
                for (int i = 0; i < across_; i++) for (int j = 0; j < up; j++) { var low = plane.At(-u + i * wide + 0.05, j * tall + 0.05); var high = plane.At(-u + (i + 1) * wide - 0.05, (j + 1) * tall - 0.05); all.Add((new V3(low.X, 0.04, low.Z), new V3(high.X, 0.1, high.Z))); }
                panels.Boxes(all); return;
            }
            if (two)
            {
                double u = w.Value, f = F(u), g = G(u); across.To((u, f), (u, g)); walker.To(u, g); foot.To(u, f); plane.Put(grip, u, g); nameR.Visible = proved; nameR.To(u, (f + g) / 2); nameR.Side = 0; nameR.Text = $"`{Num(Gap(u), 2)}`"; return;
            }
            double at = q.Value, y = F(at); pipe.To((at, y), (b, c)); sP.To(at, y); plane.Put(grip, at, y); grip.Colour = Pipe; if (proved) { circle.To(Arc(Far(at))); double m = -2 * A * at, n = 2.6 / Math.Sqrt(1 + m * m); touch.To((at - n, y - m * n), (at + n, y + m * n)); }
        }
        /// <summary>The part of the circle around B that looks at the dam.</summary>
        (double x, double y)[] Arc(double r) { double to = Math.Atan2(F(q.Value) - c, q.Value - b) * 180 / Math.PI; return Plane.Round(b, c, r, to - 60, to + 60).Where(o => plane.Inside(o.x, o.y)).ToArray(); }

        Action Look(int which, double at, string say, bool sure = false) => () => { mode.Index = which; view.Index = sure ? 1 : 0; (which == 0 ? x : which == 1 ? w : q).Value = at; proved = sure; Message = say; };
        string Metres(double units) => Text.Num(Math.Round(units * 100)) + " m";

        void Ask()
        {
            string bs = b < 0 ? "+" : "-"; int bb = Math.Abs(b);
            Questions.Add(area = new Question
            {
                Number = "1.1", Concept = "The area of a rectangle under a graph", Marks = 3, Level = 2, Uses = new[] { "x" }, Ask = "Determine the area `A(x)` of the rectangle of solar panels in terms of `x`. Write your answer without brackets.", Reply = Reply.Expression($"A(x) = {TextA}", Form.NoBrackets),
                Slips =
                {
                    new Slip { Code = "half-of-the-width", Typed = () => Poly("x", -a, 0, k, 0), Help = "`x` is the distance from the `y`-axis to C. How far is it from D to C?" }, new Slip { Code = "only-first-term", Typed = () => Poly("x", -a, 2 * k, 0), Help = "Multiply BOTH terms of `f(x)` by `2x`." },
                    new Slip { Code = "perimeter", Typed = () => Poly("x", -2 * a, 4, 2 * k), Help = "That is the perimeter. The area is length times width." }
                },
                Working = () => new[] { "The graph of `f` is symmetrical about the `y`-axis, so `DC = 2x`.", $"The height is `f(x) = {TextF}`.", $"`A(x) = 2x({TextF}) = {TextA}`" },
                Show = Look(0, 1, "C and D lie at the same distance from the `y`-axis. How long is the side DC, and how high is C above the wall?"), Prove = Look(0, Math.Round(half * 0.4, 1), "The rectangle is `2x` wide and `f(x)` high.", true)
            });
            Questions.Add(largest = new Question
            {
                Number = "1.2", Concept = "The largest rectangle under a parabola", Marks = 4, Level = 3, Uses = new[] { "x" }, Ask = "Calculate the largest possible area of the rectangle, in square units. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Area(Best), 2), Follow = FollowLargest,
                Slips =
                {
                    new Slip { Code = "x-for-area", Typed = () => Fixed(Best, 2), Help = "That is the value of `x`. Substitute it into `A(x)`." }, new Slip { Code = "height-for-area", Typed = () => Fixed(F(Best), 2), Help = "That is the height `f(x)` of the rectangle. The question asks for the area." },
                    new Slip { Code = "half-of-the-area", Typed = () => Fixed(Area(Best) / 2, 2), Help = "Did you use the full width, `2x`?" }
                },
                Working = () => new[] { $"`A'(x) = {Poly("x", -6 * a, 0, 2 * k)}`", $"`A'(x) = 0`: `x^2 = {(Fraction)k / (3 * a)}`", $"`x = {Fixed(Best, 3)}` (only `x > 0` is possible)", $"`A({Fixed(Best, 3)}) = {Fixed(Area(Best), 2)}` square units" },
                Show = Look(0, x.Min, "Move C along the shore. This rectangle has almost no area, and one that is very wide has almost no area too. What is `A'(x)` where the area is largest?"),
                Prove = Look(0, Math.Round(Best, 4), $"This is the largest rectangle. 1 square unit is 100 m by 100 m, which is 1 hectare. Move C to the left or to the right: the area gets smaller.", true)
            });
            var other = peak == s + 1 ? t : s; Fraction d2 = 3 * g3;
            Questions.Add(gap = new Question
            {
                Number = "1.3", Concept = "The largest vertical distance between two graphs", Marks = 5, Level = 3, Uses = new[] { "w" }, Ask = $"Calculate the MAXIMUM vertical distance between the graphs of `f` and `g` for `{s} < x < {t}`.", Reply = Reply.Exact(Most, rounded: 2),
                Slips =
                {
                    new Slip { Code = "x-for-distance", Typed = () => $"{peak}", Help = "That is the value of `x`. How far apart are the two graphs there?" }, new Slip { Code = "height-of-path", Typed = () => $"{k - a * peak * peak + Most}", Help = "That is the `y`-coordinate on the path. The distance is `g(x) - f(x)`." },
                    new Slip { Code = "height-of-shore", Typed = () => $"{k - a * peak * peak}", Help = "That is the `y`-coordinate on the shore. The distance is `g(x) - f(x)`." }, new Slip { Code = "other-solution", Typed = () => "0", Help = "There the path meets the shore. The derivative is 0 at another place too." }
                },
                Working = () => new[] { $"Distance: `g(x) - f(x) = ({TextG}) - ({TextF})`", $"`= {TextGap}`", $"Derivative: `{Poly("x", 3 * g3, 2 * g2, g1)} = 0`", $"`{Factor("x", peak)}{Factor("x", other)} = 0`, so `x = {peak}`. At `x = {other}` the distance is 0.", $"At `x = {peak}` the distance is `{Most}`" + (Most.IsWhole ? "" : $" `= {Fixed(Most.Value, 2)}`") },
                Show = Look(1, s + 1.5, "The red line runs from the path straight down to the shore. Move the walker. Which function gives the length of this line?"), Prove = Look(1, peak, $"Here the path is {Metres(Most.Value)} from the shore, measured from north to south. The two graphs have the same gradient at this `x`.", true)
            });
            Questions.Add(square = new Question
            {
                Number = "1.4", Concept = "The square of a distance in terms of x", Marks = 3, Level = 3, Uses = new[] { "p" }, Ask = $"P is any point on the shore, and B is the point `({b} ; {c})`. Determine `BP^2` in terms of `x`. Simplify your answer.", Reply = Reply.Expression(TextB, Form.NoBrackets),
                Slips =
                {
                    new Slip { Code = "sign-of-b", Typed = () => Poly("x", a * a, 0, 1 - 2 * a * D, 2 * b, b * b + D * D), Help = $"Look at the square `(x {bs} {bb})^2` again." }, new Slip { Code = "y-of-b-left-out", Typed = () => Poly("x", a * a, 0, 1 - 2 * a * k, -2 * b, b * b + k * k), Help = $"The difference of the `y`-coordinates is `f(x) - {c}`." },
                    new Slip { Code = "square-of-a-difference", Typed = () => Poly("x", a * a, 0, 1, 0, b * b + D * D), Help = "Each square of two terms has a middle term: `(p - q)^2 = p^2 - 2pq + q^2`." }
                },
                Working = () => new[] { $"P is the point `(x ; {TextF})`.", $"`BP^2 = (x {bs} {bb})^2 + ({TextF} - {c})^2 = (x {bs} {bb})^2 + ({Poly("x", -a, 0, D)})^2`", $"`BP^2 = {TextB}`" },
                Show = Look(2, 0, "P lies on the shore, so its `y`-coordinate is `f(x)`. Use the distance formula for B and P."), Prove = Look(2, 0, $"Test it at `x = 0`: P is the point `(0 ; {k})`, and `BP^2 = {b * b + D * D}`.")
            });
            Questions.Add(nearest = new Question
            {
                Number = "1.5", Concept = "The shortest distance from a point to a graph", Marks = 5, Level = 4, Uses = new[] { "p" }, Ask = "Calculate the length of the SHORTEST pipe from the pump house B to the shore. Give a surd, or round your answer to TWO decimal places.", Reply = Reply.Exact(Short, rounded: 2), Follow = FollowNearest,
                Slips =
                {
                    new Slip { Code = "square-of-distance", Typed = () => $"{Square}", Help = "That is `BP^2`. One step is left." }, new Slip { Code = "x-for-distance", Typed = () => $"{p}", Help = "That is the `x`-coordinate of P. Substitute it to find the distance." },
                    new Slip { Code = "vertical-distance", Typed = () => $"{c - (k - a * b * b)}", Help = "That is the distance straight down from B to the parabola. Another point is closer." }, new Slip { Code = "distance-to-top", Typed = () => Root(b * b + D * D), Help = "That is the distance to the turning point of `f`. Another point is closer." }
                },
                Working = () => new[] { $"`BP` is shortest where `BP^2` is smallest. So let the derivative of `BP^2` be 0.", $"`{Poly("x", 4 * a * a, 0, 2 - 4 * a * D, -2 * b)} = 0`" + (Whole == 1 ? "" : $", so `{Poly("x", Whole * 4 * a * a, 0, Whole * (2 - 4 * a * D), -Whole * 2 * b)} = 0`"), $"`{Factor("x", p)}({Rest}) = 0`. The second factor is never 0, so `x = {p}`", $"`BP^2 = {Square}`, so `BP = {Short}" + (IsSquare(Square.Top) ? "" : $" = {Fixed(Math.Sqrt(Square.Value), 2)}") + "` units" },
                Show = Look(2, -sign * 2, "Move P along the shore. The pipe gets shorter and then longer again. `BP` is shortest at the same place where `BP^2` is smallest."),
                Prove = Look(2, p, $"The circle around B with radius BP only touches the shore, so no point of the shore is closer. The pipe is {Metres(Math.Sqrt(Square.Value))} long. It is perpendicular to the tangent at P.", true)
            });
        }
        /// <summary>The number that makes the cubic equation of 1.5 simple.</summary>
        Fraction Whole => a == 1 ? new Fraction(1, 2) : a.Low == 2 ? 1 : new Fraction(9, 2);
        string Rest { get { Fraction top = Whole * 4 * a * a, last = Whole * (2 - 4 * a * D) + top * p * p; return Poly("x", top, top * p, last); } }

        // ---- marks for answers that follow from the learner's own wrong answers
        Reply FollowLargest()
        {
            if (!area.Missed || !(Learners(area.Typed, "x") is Expr own)) return null; double Own(double u) => own.At(_ => u); var all = Zeros(u => CalculusShapes.Slope(Own, u)).Where(u => u > 0.01 && u < half && Own(u) > Own(u - 0.01) && Own(u) > Own(u + 0.01)).ToList();
            return all.Count == 1 && Own(all[0]) > 0 ? Reply.Rounded(Own(all[0]), 2) : null;
        }
        Reply FollowNearest()
        {
            if (!square.Missed || !(Learners(square.Typed, "x") is Expr own)) return null; double Own(double u) => own.At(_ => u); var all = Zeros(u => CalculusShapes.Slope(Own, u)).Where(u => Own(u) < Own(u - 0.01) && Own(u) < Own(u + 0.01)).OrderBy(Own).ToList();
            return all.Count > 0 && Own(all[0]) > 0 ? Reply.Rounded(Math.Sqrt(Own(all[0])), 2) : null;
        }
    }
}
