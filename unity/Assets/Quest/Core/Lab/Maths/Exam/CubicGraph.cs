using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A coast seen from the side: the ground is a cubic and the x-axis is the sea level. Fog hides the ground until the learner has drawn the graph.
    /// The intercepts are r, r + 3, r + 8 or r, r + 5, r + 8: then both turning points have simple x-coordinates, and one of them is a whole number.
    /// Later the sea rises by k, so that the shorelines are the roots of f(x) = k.
    /// </summary>
    public class CubicGraph : MathsProblem
    {
        const string Ink = "0F172A", Mine = "B45309", Up = "047857", Down = "BE123C", Water = "0369A1"; const double Wide = 14.5, High = 10.2; static readonly string[] Letters = { "A", "B", "C", "D", "E" };
        int s; readonly int[] r = new int[3]; bool near;                                                    // near: B lies nearer to A
        int Sum1 => r[0] + r[1] + r[2]; int Sum2 => r[0] * r[1] + r[0] * r[2] + r[1] * r[2]; int Cut => -s * r[0] * r[1] * r[2];
        Fraction W => near ? r[0] + 6 : r[0] + 2; Fraction V => new Fraction(near ? 3 * r[0] + 4 : 3 * r[0] + 20, 3); Fraction Bend => new Fraction(Sum1, 3);       // the turning points, one with a whole x
        Fraction F(Fraction x) => s * (x - r[0]) * (x - r[1]) * (x - r[2]); double F(double x) => s * (x - r[0]) * (x - r[1]) * (x - r[2]); double D1(double x) => s * ((3 * x - 2 * Sum1) * x + Sum2);
        Fraction[] Turns => near ? new[] { V, W } : new[] { W, V };
        string TextF => Poly("x", s, -s * Sum1, s * Sum2, Cut); string TextD => Poly("x", 3 * s, -2 * s * Sum1, s * Sum2); string TextDD => Poly("x", 6 * s, -2 * s * Sum1); string Minus => s < 0 ? "-" : "";
        double Least => Turns.Min(x => F(x).Value); double Most => Turns.Max(x => F(x).Value);
        bool rise, top; int side;                                                                          // concave up or down; k above or below f(0); the part of the graph where x = 0 is

        Plane plane; Shape front, upper, water, sea, fog; Curve graph, sketch, bowl, dome; Outline level, touch; readonly Outline[] bars = new Outline[2]; Region over; readonly Spot[] marks = new Spot[5], shores = new Spot[3]; Spot cut, bend, walker; Name nameF, nameUp, nameDown; readonly Handle[] grips = new Handle[5]; readonly double[] gx = new double[5], gy = new double[5];
        Prop ship; readonly List<Prop> land = new List<Prop>(); LabChoice mode, point; LabSlider px, py, x, k; Question roots, turns, draw, shape, product, count; double x0, x1, y0, y1, ux, uy; bool colours, moving; string built = "";

        public override string Id => "exam-calculus-cubic-graph";
        public override string Title => "The coast in the fog";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Find the intercepts and the turning points of a cubic, and draw its graph. Then use the graph for concavity and for the number of roots of an equation.";
        public override string[] Problem => new[]
        {
            "Fog hides the coast near Arniston in the Western Cape. Ameera's class has only an equation for the height of the ground, also of the ground under the sea.",
            $"The height is `f(x) = {TextF}` metres. The `x`-axis is the normal sea level: where `f(x)` is negative, the ground is under water. On the `x`-axis 1 unit is 100 m.",
            "The graph cuts the `x`-axis at A, B and C, from left to right. D and E are its turning points, and D is on the left of E."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 9", "NSC May/June 2025 P1, question 9", "NSC November 2024 P1, question 9", "NSC May/June 2024 P1, question 9", "NSC November 2023 P1, question 8", "NSC November 2022 P1, question 8" };
        public override string Model => "No real coast follows one simple formula. The heights are drawn many times larger than the distances, so the slopes look much too steep. The ship, the houses and the trees are far too large.";
        public override string[] DataSheet => new[] { "Turning points: `f'(x) = 0`", "Concave up: `f''(x) > 0`. Concave down: `f''(x) < 0`" };

        void Choose()
        {
            do { s = Random.Next(2) * 2 - 1; near = Random.Next(2) == 0; r[0] = -1 - Random.Next(7); r[1] = r[0] + (near ? 3 : 5); r[2] = r[0] + 8; } while (r[1] == 0 || W == 0 || Sum2 == 0 || r[0] == -1 && near && s > 0 || r[0] == -7 && !near && s < 0);     // a paper has the last two, one of them as its mirror image
            side = Turns.Count(t => t.Value < 0); rise = Random.Next(2) == 0; top = Random.Next(2) == 0;
            x0 = r[0] - 1.4; x1 = r[2] + 1.4; y0 = Least - 9; y1 = Most + 10; ux = Wide / (x1 - x0); uy = High / (y1 - y0);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusExamCoast"; sea = Scene.Shape("2C83AB"); upper = Scene.Shape("8DAE62"); front = Scene.Shape("C9A877", 1, true); water = Scene.Shape("3FA3C4", 0.93, true); sea.Boxes(new[] { (new V3(-150, -0.4, 0.5), new V3(150, 0, 7)) }); fog = Scene.Shape("DCE5EA", 1, true); fog.Boxes(new[] { (new V3(-90, -60, 9), new V3(90, 60, 9.1)) });
            plane = new Plane(Scene, x0, x1, y0, y1, ux, uy, new V3(-(x0 + x1) / 2 * ux, 0, 0)) { StepX = 1, StepY = 10 };
            graph = plane.Curve(Ink, F); graph.Pixels = 4.5; sketch = plane.Curve(Mine, Sketch); sketch.Pixels = 4; bowl = plane.Curve(Up, F); dome = plane.Curve(Down, F); bowl.Pixels = dome.Pixels = 5.5; (s > 0 ? bowl : dome).From = (s > 0 ? dome : bowl).To = Bend.Value; level = plane.Line(Water); level.Pixels = 3.5; touch = plane.Line("7C3AED"); touch.Pixels = 3.5; for (int i = 0; i < 2; i++) { bars[i] = plane.Line("F59E0B"); bars[i].Pixels = 10; }
            over = plane.Region("FACC15", _ => top ? Most : Cut, x0, x1, 0.4); over.Under = _ => top ? Cut : Least;
            for (int i = 0; i < 3; i++) { marks[i] = plane.Spot(Ink, r[i], 0, Letters[i], 60); shores[i] = plane.Spot(Water, 0, 0); shores[i].Pixels = 6; }
            for (int i = 3; i < 5; i++) { var t = Turns[i - 3]; marks[i] = plane.Spot(Ink, t.Value, F(t).Value, $"`{Letters[i]}({t} ; {(F(t).IsWhole ? F(t).ToString() : Fixed(F(t).Value, 2))})`", F(t).Value > 0 ? 90 : -90); }
            cut = plane.Spot(Mine, 0, Cut, $"`(0 ; {Cut})`", 0); bend = plane.Spot("7C3AED", Bend.Value, F(Bend).Value, $"`x = {Bend}`", 0); walker = plane.Spot("7C3AED", 0, 0); walker.Pixels = 7; nameF = plane.Name("`f`", 0, 0, 0); nameUp = plane.Name("concave up", 0, 0, 0, Up); nameDown = plane.Name("concave down", 0, 0, 0, Down);
            ship = Scene.Add("AnalyticalShip"); Country();

            mode = Choice("mode", "What do you want to do?", new[] { "Draw the graph", "Walk along the graph", "Change the sea level" }, () => { Clear(); if (!Seen && mode.Index > 0) Message = "The fog is still there. Answer questions 1.1, 1.3 and 1.4 first."; });
            point = Choice("point", "Which point do you move?", Letters, Pick); point.Visible = () => Drawing;
            px = Slider("px", "`x`", Math.Ceiling(x0 * 4) / 4, Math.Floor(x1 * 4) / 4, 0.25, 0, "", () => Put(point.Index, px.Value, gy[point.Index])); py = Slider("py", "`y`", Math.Ceiling(y0), Math.Floor(y1), 1, 0, "", () => Put(point.Index, gx[point.Index], py.Value)); px.Visible = () => Drawing; py.Visible = () => Drawing && point.Index > 2;
            x = Slider("x", "Your place, at `x`", Math.Ceiling(x0 * 4) / 4, Math.Floor(x1 * 4) / 4, 0.25, r[1]); x.Visible = () => mode.Index == 1 && Seen; k = Slider("k", "The sea level, `k`", Math.Ceiling(y0), Math.Floor(y1), 1, 0, "m"); k.Visible = () => mode.Index == 2 && Seen; k.Format = v => count.Closed ? $"{Text.Num(v)} m" : "?";
            for (int i = 0; i < 5; i++) { int n = i; grips[i] = plane.Grip(Letters[i], "point " + Letters[i], 0, 0, (u, v) => { point.Index = n; Put(n, u, n > 2 ? Math.Round(v) : 0); }, 0.25, i < 3 ? "1D4ED8" : "DC2626"); }
            foreach (var (u, v, i) in new[] { (r[0] + 1, 0, 0), (r[0] + 4, 0, 1), (r[0] + 7, 0, 2), (r[0] + 2.5, -8 * s, 3), (r[0] + 5.5, 8 * s, 4) }) { gx[i] = u; gy[i] = v; }
            Pick(); Ask(); Clear();
            Formula = () => mode.Index == 2 && Seen ? $"`f(x) = {(count.Closed ? $"col(7DB4FF ; {Num(k.Value)})" : "col(7DB4FF ; k)")}`" : $"`f(x) = {TextF}`";
            Read("The point", () => mode.Index == 0 ? (Drawing ? $"`{Letters[point.Index]}({Num(gx[point.Index])} ; {Num(gy[point.Index])})`" : "–") : !Seen ? "?" : mode.Index == 1 ? $"`({Num(x.Value)} ; {Num(F(x.Value), 2)})`" : "–");
            Read("Shorelines", () => mode.Index == 2 && Seen ? Shores(k.Value) : "–");
            Message = "This is your drawing paper in the fog. Do questions 1.1 and 1.3 first. Then drag the points A to E to the right places.";
        }

        /// <summary>The fog goes away when the drawing and the work before it are done. Until then the ground would give the answers.</summary>
        bool Seen => roots.Closed && turns.Closed && draw.Closed; bool Drawing => mode.Index == 0 && !Seen;
        void Clear() { colours = false; over.Visible = bend.Visible = cut.Visible = bars[0].Visible = bars[1].Visible = false; }
        void Pick() { moving = true; px.Value = gx[point.Index]; py.Value = gy[point.Index]; moving = false; }
        void Put(int i, double u, double v) { if (moving) return; gx[i] = Math.Max(px.Min, Math.Min(px.Max, u)); gy[i] = i < 3 ? 0 : Math.Max(py.Min, Math.Min(py.Max, v)); Pick(); }

        /// <summary>The places where the sea meets the ground, from left to right.</summary>
        List<double> Meet(double at) => Zeros(u => F(u) - at - 1e-7 * Math.Sign(at)).Where(u => u > x0 && u < x1).ToList();
        string Shores(double at)
        {
            var all = Zeros(u => F(u) - at - 1e-7); int left = all.Count(u => u < 0); string Say(int n, string where) => n == 0 ? "" : $"{n} {where} of 0"; return string.Join(", ", new[] { Say(left, "left"), Say(all.Count - left, "right") }.Where(t => t != ""));
        }

        /// <summary>A smooth line through the five points of the learner: a parabola with its top at D on the left, one with its top at E on the right, and two bows between them.</summary>
        double Sketch(double u)
        {
            double a = gx[0], b = gx[1], c = gx[2], d = gx[3], e = gx[4], h = gy[3], l = gy[4]; if (!(a < d && d < b && b < e && e < c)) return double.NaN;
            if (u <= d) return h - h * (u - d) * (u - d) / ((a - d) * (a - d)); if (u >= e) return l - l * (u - e) * (u - e) / ((c - e) * (c - e));
            double m1 = -h / (b - d), m2 = l / (e - b), m = m1 * m2 > 0 ? Math.Sign(m1) * 1.4 * Math.Min(Math.Abs(m1), Math.Abs(m2)) : 0;
            double Bow(double p, double y, double g, double q, double z, double n) { double w = q - p, t = (u - p) / w; return y * (1 + 2 * t) * (1 - t) * (1 - t) + g * w * t * (1 - t) * (1 - t) + z * t * t * (3 - 2 * t) + n * w * t * t * (t - 1); }
            return u <= b ? Bow(d, h, 0, b, 0, m) : Bow(b, 0, m, e, l, 0);
        }

        void Country()
        {
            string[] walls = { "F1E4C8", "9ED0C6", "F2B8A0", "F6F1E4" }; double last = -99; int n = 0;
            for (double u = x0 - 3; u < x1 + 3; u += 0.1)
            {
                double h = Math.Min(F(u), y1); if (h < 5 || u - last < 0.75 / ux * 1.4) continue; last = u; bool house = n++ % 3 == 1; var p = Scene.Add(house ? "CalculusExamRondavel" : "CalculusExamTree"); if (house) p["Wall"].Colour = walls[n % 4];
                var at = plane.At(u, Math.Min(h, Math.Min(F(u - 0.12), F(u + 0.12)))); p.At = new V3(at.X, at.Y, n % 2 == 0 ? 0.9 : 1.6); p.Scale = house ? 1.5 : 1.7; land.Add(p);
            }
        }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 66); int m = mode.Index; bool seen = Seen; double tide = seen && m == 2 ? k.Value : 0, deep = plane.At(0, tide).Y; plane.BoardAlpha = seen ? 0.42 : 0.93; plane.Board = seen ? "FEFEFE" : "FFFFFF";
            var o = plane.At((x0 + x1) / 2, 0); if (built == "") { built = "ground"; double low = plane.At(0, y0).Y - 5, high = plane.At(0, y1).Y; double H(double u) => plane.At(0, F(plane.Of(new V3(u, 0, 0)).x)).Y; front.Front(H, o.X - 24, o.X + 24, low, high, 0.02, 420); upper.Top(H, o.X - 24, o.X + 24, low, high, 0.02, 2.2, 420); water.Boxes(new[] { (new V3(-60, -40, 0.3), new V3(60, 0, 0.32)) }); }
            fog.Visible = !seen; front.Visible = upper.Visible = water.Visible = sea.Visible = seen; foreach (var p in land) p.Visible = seen; water.At = new V3(0, deep, 0); sea.At = new V3(0, deep, 0);
            // The ship sails where the water is deep, behind the ground.
            double best = Enumerable.Range(0, 81).Select(i => x0 + (x1 - x0) * i / 80).OrderBy(F).First(); ship.At = new V3(Math.Max(-Wide / 2 + 1.2, Math.Min(Wide / 2 - 1.2, plane.At(best, 0).X)), deep, 0.7); ship.Scale = 1.7; ship.Visible = seen && tide - F(best) > 4;
            graph.Visible = seen && !colours; bowl.Visible = dome.Visible = seen && colours; sketch.Visible = !seen; nameF.Visible = seen; double end = s > 0 ? x1 : x0; while (F(end) > y1 * 0.8) end -= s * 0.02; nameF.To(end, F(end)); nameF.Side = s > 0 ? 180 : 0;
            for (int i = 0; i < 5; i++) { grips[i].Visible = !seen && !draw.Closed && m == 0; plane.Put(grips[i], gx[i], gy[i]); marks[i].Visible = seen ? m != 2 : true; if (!seen) marks[i].To(gx[i], gy[i]); else if (i < 3) marks[i].To(r[i], 0); else marks[i].To(Turns[i - 3].Value, F(Turns[i - 3]).Value); marks[i].Name.Text = seen && i > 2 ? $"`{Letters[i]}({Turns[i - 3]} ; {(F(Turns[i - 3]).IsWhole ? F(Turns[i - 3]).ToString() : Fixed(F(Turns[i - 3]).Value, 2))})`" : Letters[i]; marks[i].Colour = seen ? Ink : Mine; }
            level.Visible = seen && m == 2; level.To((x0, tide), (x1, tide)); var meet = level.Visible ? Meet(tide) : new List<double>(); for (int i = 0; i < 3; i++) { shores[i].Visible = i < meet.Count; if (i < meet.Count) shores[i].To(meet[i], tide); }
            double p1 = Math.Min(Bend.Value, r[1]), p2 = Math.Max(Bend.Value, r[1]); bars[0].To((r[0], 0), (p1, 0)); bars[1].To((p2, 0), (r[2], 0));
            if (!seen) over.Visible = cut.Visible = bend.Visible = bars[0].Visible = bars[1].Visible = false;
            walker.Visible = touch.Visible = seen && m == 1 && !colours && !bars[0].Visible && plane.Inside(x.Value, F(x.Value)); if (walker.Visible) { double u = x.Value, h = F(u), g = D1(u), reach = 1.5 / Math.Sqrt(1 + Math.Pow(g * uy / ux, 2)); walker.To(u, h); touch.To((u - reach, h - g * reach), (u + reach, h + g * reach)); }
            nameUp.Visible = nameDown.Visible = seen && colours; double b = Bend.Value, right = Math.Min(b + 1.6, x1), left = Math.Max(b - 1.6, x0); nameUp.To(s > 0 ? right : left, F(s > 0 ? right : left)); nameDown.To(s > 0 ? left : right, F(s > 0 ? left : right)); nameUp.Side = s > 0 ? 0 : 180; nameDown.Side = s > 0 ? 180 : 0;
        }

        Action Look(int which, string say, Action also = null) => () => { mode.Index = which; Clear(); also?.Invoke(); Message = say + (Seen || which == 0 ? "" : " The fog is still there: draw the graph first, and then use your own drawing."); };
        string Y(Fraction x) => F(x).IsWhole ? $"{F(x)}" : Fixed(F(x).Value, 2);

        void Ask()
        {
            int small = r.OrderBy(Math.Abs).First(); int[] two = r.Where(v => v != small).ToArray(); string wide = $"x = {Turns[0]} or x = {Turns[1]}", bow = rise ? "up" : "down"; bool right = s > 0 == rise;
            Questions.Add(roots = new Question
            {
                Number = "1.1", Concept = "The x-intercepts of a cubic", Marks = 4, Level = 2, Ask = "Calculate the `x`-coordinates of A, B and C.",
                Reply = Reply.Values($"x = {r[0]} or x = {r[1]} or x = {r[2]}"),
                Slips = { new Slip { Code = "signs-of-roots", Typed = () => $"x = {-r[0]} or x = {-r[1]} or x = {-r[2]}", Help = $"Look at the signs. Which `x` makes a factor such as `{Factor("x", small)}` equal to 0?" } },
                Working = () => new[]
                {
                    $"`f({small}) = 0`, so `{Factor("x", small)}` is a factor of `f(x)`", $"`f(x) = {Minus}{Factor("x", small)}({Poly("x", 1, -two[0] - two[1], two[0] * two[1])})`", $"`{Minus}{Factor("x", r[0])}{Factor("x", r[1])}{Factor("x", r[2])} = 0`", $"`x = {r[0]}` at A, `x = {r[1]}` at B and `x = {r[2]}` at C"
                },
                Show = Look(0, "At A, B and C the height of the ground is 0. Test small whole numbers such as 1, −1, 2 and −2 in the equation, until one of them gives 0. Then you have a factor."), Prove = Look(0, "Drag A, B and C to these places on the x-axis. They are the shorelines in the fog.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Derivative of a cubic", Marks = 2, Level = 1, Ask = "Determine `f'(x)`.", Reply = Reply.Expression($"f'(x) = {TextD}"),
                Slips = { new Slip { Code = "constant-stays", Typed = () => Poly("x", 3 * s, -2 * s * Sum1, s * Sum2 + Cut), Help = $"The derivative of a constant such as `{Cut}` is 0." }, new Slip { Code = "power-not-lower", Typed = () => Poly("x", 3 * s, -2 * s * Sum1, s * Sum2, 0), Help = "Multiply by the power, and then make the power 1 less." } },
                Working = () => new[] { $"`f'(x) = {TextD}`. Multiply each term by its power, and make the power 1 less. The constant falls away." },
                Show = Look(0, "The derivative gives the gradient of the ground at every `x`. You will need it for the turning points."), Prove = Look(0, "Where `f'(x) = 0`, the ground is level: at the turning points.")
            });
            Questions.Add(turns = new Question
            {
                Number = "1.3", Concept = "The x-coordinates of the turning points", Marks = 3, Level = 2, Ask = "Calculate the `x`-coordinates of the turning points D and E.",
                Reply = Reply.Values(wide, rounded: 2),
                Slips =
                {
                    new Slip { Code = "signs-of-roots", Typed = () => $"x = {-Turns[0]} or x = {-Turns[1]}", Help = "Look at the signs. Which `x` makes each factor of `f'(x)` equal to 0?" },
                    new Slip { Code = "second-derivative-zero", Typed = () => $"x = {Bend}", Help = "There `f''(x) = 0`: that is the point of inflection. At a turning point `f'(x) = 0`." }
                },
                Working = () => new[] { $"`f'(x) = {TextD} = 0`", $"`{Minus}{Factor("x", W)}{Factor("x", V)} = 0`", $"`{wide}`" },
                Show = Look(0, "At D and E the ground is level, so the gradient there is 0. Which function gives the gradient?"), Prove = Look(0, "Drag D and E until they are above or below these places on the x-axis. You still need their heights.")
            });
            Questions.Add(draw = new Question
            {
                Number = "1.4", Concept = "Draw the graph of a cubic", Marks = 4, Level = 3, Uses = new[] { "point", "px", "py" },
                Ask = $"Draw the graph of `f`. Drag A, B, C, D and E to the right places in the scene, or use the sliders. Given: where the `x`-coordinate of a turning point is not a whole number, its `y`-coordinate is `{Y(V)}`, correct to two decimal places. Put each point as near as you can.",
                Check = Drawn, Solve = () => { mode.Index = 0; for (int i = 0; i < 3; i++) { gx[i] = r[i]; gy[i] = 0; } for (int i = 0; i < 2; i++) { gx[3 + i] = Math.Round(Turns[i].Value * 4) / 4; gy[3 + i] = Math.Round(F(Turns[i]).Value); } Pick(); },
                Why = $"The intercepts are {r[0]}, {r[1]} and {r[2]}. `f({W}) = {Y(W)}`, so the turning points are `D({Turns[0]} ; {Y(Turns[0])})` and `E({Turns[1]} ; {Y(Turns[1])})`.".Replace("are -", "are −").Replace(", -", ", −").Replace("and -", "and −"),
                Show = Look(0, "Put A, B and C on the x-axis, and then D and E at their heights. You must still calculate the height of one turning point."), Prove = Look(1, "The fog is gone. This is the real ground: compare it with your drawing.")
            });
            Questions.Add(shape = new Question
            {
                Number = "1.5", Concept = "Where a cubic is concave up or down", Marks = 3, Level = 2, Uses = new[] { "x" }, Ask = $"For which values of `x` is `f` concave {bow}?",
                Reply = Reply.Interval($"x {(right ? ">" : "<")} {Bend}", rounded: 2),
                Slips =
                {
                    new Slip { Code = "other-concavity", Typed = () => $"x {(right ? "<" : ">")} {Bend}", Help = $"Your number is right. But concave {bow} means that `f''(x)` is {(rise ? "positive" : "negative")}." },
                    new Slip { Code = "slope-for-concavity", Typed = () => $"{Turns[0]} < x < {Turns[1]}", Help = "Between the turning points the sign of `f'(x)` stays the same. For the concavity you need the sign of `f''(x)`." }
                },
                Working = () => new[] { $"`f''(x) = {TextDD}`", $"Concave {bow}: `{TextDD} {(rise ? ">" : "<")} 0`", $"`x {(right ? ">" : "<")} {Bend}`" },
                Show = Look(1, $"Walk along the graph. Where does the graph lie {(rise ? "above" : "below")} its purple tangent? There it is concave {bow}.", () => x.Value = r[0] + 1), Prove = Look(1, "The concavity changes at the purple point, the point of inflection.", () => { colours = true; bend.Visible = true; })
            });
            string Product() => Signs(r.Select(v => (double)v).ToArray(), Bend.Value, 1);
            Questions.Add(product = new Question
            {
                Number = "1.6", Concept = "Where f and its second derivative have opposite signs", Marks = 3, Level = 3, Uses = new[] { "x" }, Ask = "Use your graph to determine the values of `x` for which `f(x) * f''(x) < 0`.",
                Reply = Reply.Interval(Product(), rounded: 2), Follow = FollowProduct,
                Slips =
                {
                    new Slip { Code = "same-signs", Typed = () => $"x < {r[0]} or {Fraction1(true)} < x < {Fraction1(false)} or x > {r[2]}", Help = "There the two signs are the SAME, so the product is positive." },
                    new Slip { Code = "only-f", Typed = () => s > 0 ? $"x < {r[0]} or {r[1]} < x < {r[2]}" : $"{r[0]} < x < {r[1]} or x > {r[2]}", Help = "There `f(x) < 0`. But the sign of `f''(x)` counts too: where is the graph concave up?" }
                },
                Working = () => new[]
                {
                    "`f(x)` and `f''(x)` must have opposite signs.", $"The graph lies above the `x`-axis and is concave down, or it lies below the `x`-axis and is concave up.", $"The signs change at `{r[0]}`, `{r[1]}` and `{r[2]}` (intercepts) and at `{Bend}` (point of inflection).", $"`{r[0]} < x < {Fraction1(true)}` or `{Fraction1(false)} < x < {r[2]}`"
                },
                Show = Look(1, "f(x) is positive above the x-axis, and f″(x) is positive where the graph is concave up. Walk along the graph and look at BOTH signs.", () => x.Value = r[0] + 1),
                Prove = Look(1, "On the orange parts of the `x`-axis one sign is positive and the other one is negative.", () => { colours = true; bend.Visible = bars[0].Visible = bars[1].Visible = true; })
            });
            int rises = (side == 1 ? -s : s) > 0 == top ? 1 : 0, plus = 2 - side + rises; string kinds = plus == 3 ? "THREE different positive roots" : plus == 0 ? "THREE different negative roots" : plus == 2 ? "TWO different positive roots and ONE negative root" : "TWO different negative roots and ONE positive root";
            string lowest = $"{F(Turns.OrderBy(t => F(t).Value).First())}", highest = $"{F(Turns.OrderBy(t => F(t).Value).Last())}", LowY = Y(Turns.OrderBy(t => F(t).Value).First()), HighY = Y(Turns.OrderBy(t => F(t).Value).Last());
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "The number of roots of f(x) = k at a turning point", Marks = 2, Level = 2, Uses = new[] { "k" },
                Ask = "Long ago the sea level was more than 100 m lower than now. Suppose that the sea level changes to `y = k`. Then the shorelines are where `f(x) = k`. The sea level is at the height of the LOWER turning point. How many different real roots does `f(x) = k` have then?",
                Options = new[] { "Two: the line touches the graph at the turning point and cuts it at one other place", "One: the line only touches the graph at the turning point", "Three: a horizontal line always cuts a cubic three times", "None: a turning point is not a root" }, Right = 0,
                Slips =
                {
                    new Slip { Option = 1, Code = "touch-only", Help = "Follow the graph past the HIGHER turning point. Does it come back to the height of the lower one?" },
                    new Slip { Option = 2, Code = "always-three", Help = "A horizontal line cuts a cubic three times only when it lies BETWEEN the two turning points. Move the sea level and count." },
                    new Slip { Option = 3, Code = "turning-point-not-root", Help = "A root of `f(x) = k` is any `x` where the graph has the height `k`. The turning point itself has that height." }
                },
                Why = "The line `y = k` touches the graph at the lower turning point, which is one root. Beyond the higher turning point the graph passes this height once more, so the line cuts it there. That gives two different real roots.",
                Show = Look(2, "Move the sea level up and down, and count the shorelines. What happens when the sea just reaches the lower turning point?", () => k.Value = 0)
            });
            Questions.Add(count = new Question
            {
                Number = "1.8", Concept = "Number and signs of the roots of f(x) = k", Marks = 3, Level = 4, Uses = new[] { "k" }, Ask = $"Use the shorelines of 1.7 again. For which values of `k` does `f(x) = k` have {kinds}?",
                Reply = Reply.Interval(top ? $"{Cut} < k < {highest}" : $"{lowest} < k < {Cut}", rounded: 2),
                Slips =
                {
                    new Slip { Code = "ignores-signs", Typed = () => $"{lowest} < k < {highest}", Help = "For these values there are three different roots. But look at their signs: on which side of the `y`-axis do the shorelines lie?" },
                    new Slip { Code = "other-side-of-intercept", Typed = () => top ? $"{lowest} < k < {Cut}" : $"{Cut} < k < {highest}", Help = "Test one of your values of `k` on the graph. How many of its roots are positive, and how many are negative?" },
                    new Slip { Code = "x-axis-for-intercept", Typed = () => top ? $"0 < k < {highest}" : $"{lowest} < k < 0", Help = "A root changes its sign when it passes `x = 0`. How high is the ground there?" }
                },
                Working = () => new[] { $"There are three different roots when `{LowY} < k < {HighY}`, between the two turning points.", $"`f(0) = {Cut}`: when `k = {Cut}`, one of the roots is 0. There a root changes its sign.", $"`{(top ? $"{Cut} < k < {HighY}" : $"{LowY} < k < {Cut}")}`" },
                Show = Look(2, "Move the sea level up and down. Count the shorelines, and see on which side of the y-axis they lie. When does one of them pass the y-axis?", () => k.Value = 0),
                Prove = Look(2, "With the sea level in the yellow strip, the roots have the right signs. One edge of the strip is a turning point, and the other edge is where the graph cuts the y-axis.", () => { k.Value = Math.Round(((top ? Most : Least) + Cut) / 2); over.Visible = cut.Visible = true; })
            });
        }
        /// <summary>B or the point of inflection, whichever is further left (true) or right.</summary>
        string Fraction1(bool first) => $"{(Bend.Value < r[1] == first ? Bend : r[1])}";

        /// <summary>Where f(x)·f″(x) is negative, for these intercepts and this point of inflection. Turn is −1 when the learner exchanged concave up and concave down.</summary>
        static string Signs(double[] at, double bend, int turn)
        {
            var ends = at.Append(bend).OrderBy(v => v).ToArray(); var parts = new List<string>();
            for (int i = 0; i <= 4; i++) { double low = i == 0 ? ends[0] - 2 : ends[i - 1], high = i == 4 ? ends[3] + 2 : ends[i], u = (low + high) / 2; if (high - low < 1e-9 || turn * at.Aggregate(u - bend, (p, v) => p * (u - v)) >= 0) continue; parts.Add(i == 0 ? $"x < {Neat(high)}" : i == 4 ? $"x > {Neat(low)}" : $"{Neat(low)} < x < {Neat(high)}"); }
            return string.Join(" or ", parts);
        }

        // ---- marks for answers that follow from the learner's own wrong answers
        /// <summary>The learner's own values, from left to right, or the right ones. Null when they can't be used.</summary>
        static double[] Own(Question q, IEnumerable<double> real)
        {
            if (!q.Missed) return real.ToArray(); var all = System.Text.RegularExpressions.Regex.Split(q.Typed, @"\bor\b|\band\b|;|,\s+").Select(t => Learners(t)).ToArray();
            return all.Any(e => e == null || !Expr.Real(e.Value)) ? null : all.Select(e => e.Value).Distinct().OrderBy(v => v).ToArray();
        }
        Reply FollowProduct()
        {
            if (!roots.Missed && !shape.Missed) return null; var at = Own(roots, r.Select(v => (double)v)); if (at == null || at.Length != 3) return null; double b = Bend.Value; int turn = 1;
            if (shape.Missed) try { var own = NumberLine.Read(shape.Typed).Pieces; if (own.Count != 1 || double.IsInfinity(own[0].Low) == double.IsInfinity(own[0].High)) return null; bool more = double.IsInfinity(own[0].High); b = more ? own[0].Low : own[0].High; turn = more == rise == s > 0 ? 1 : -1; } catch (MathError) { return null; }
            return Reply.Interval(Signs(at, b, turn), rounded: 2);
        }
        Verdict Drawn()
        {
            if (mode.Index != 0) return Verdict.Unread("Choose \"Draw the graph\" first.");
            bool Cuts(double[] at) => at != null && at.Length == 3 && Enumerable.Range(0, 3).All(i => Math.Abs(gx[i] - at[i]) < 0.13); bool Turn(int i, double[] at) => at != null && at.Length == 2 && Math.Abs(gx[3 + i] - at[i]) < 0.3 && Math.Abs(gy[3 + i] - F(at[i])) < 2.1;
            double[] zeros = r.Select(v => (double)v).ToArray(), tops = Turns.Select(t => t.Value).ToArray(), myZeros = Own(roots, zeros), myTops = Own(turns, tops); bool a = Cuts(zeros) || Cuts(myZeros), d = Turn(0, tops) || Turn(0, myTops), e = Turn(1, tops) || Turn(1, myTops);
            if (a && d && e) return Verdict.Right(Cuts(zeros) && Turn(0, tops) && Turn(1, tops) ? "" : "This is the graph for your own answers to 1.1 and 1.3."); double part = (a ? 0.5 : 0) + (d ? 0.25 : 0) + (e ? 0.25 : 0);
            if (gy[3] * s < 0 && gy[4] * s > 0) return Verdict.Wrong("upside-down", $"Your graph is upside down. The number in front of `x^3` is {(s > 0 ? "positive" : "negative")}. So does the graph go up or down on the far right?", part);
            return !a ? Verdict.Wrong("intercepts", "Look at A, B and C again. They must stand at your answers to question 1.1.", part) : Verdict.Wrong("turning-points", $"A, B and C are right. Look at {(d ? "E" : e ? "D" : "D and E")} again: both the `x`-coordinate and the height count.", part);
        }
    }
}
