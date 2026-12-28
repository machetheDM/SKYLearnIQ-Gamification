using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A map on the ground. The old road is the cubic f(x) = s(x − p)²(x − q) + mx + c, so the new road y = mx + c is its tangent at P (x = p) and
    /// meets it again at Q (x = q). q − p is 3 or −3: then the other tangent with gradient m, at R, has whole numbers too. Both axes have the same unit.
    /// </summary>
    public class TangentRoad : MathsProblem
    {
        const string Old = "1D4ED8", New = "DC2626", Third = "7C3AED", InkF = "7DB4FF", InkG = "F87171"; const double Width = 0.36;
        int s, p, q, m, c;
        int B2 => -s * (2 * p + q); int B1 => s * (p * p + 2 * p * q) + m; int B0 => c - s * p * p * q;
        int R => p + 2 * (q - p) / 3; int C2 => c - 4 * s * Math.Sign(q - p); int Low => Math.Min(c, C2); int Up => Math.Max(c, C2);      // the third road touches the old one at R when k = C2
        double F(double x) => ((s * x + B2) * x + B1) * x + B0; double D(double x) => (3 * s * x + 2 * B2) * x + B1; double G(double x) => m * x + c; double Angle => (Math.Atan(m) * 180 / Math.PI + 180) % 180;
        string TextF => Poly("x", s, B2, B1, B0); string TextD => Poly("x", 3 * s, 2 * B2, B1); string TextG => Poly("x", m, c); string Of(int k) => k < 0 ? $"({k})" : $"{k}";

        Plane plane; Curve f; Outline g, way, third, touch, flat, arc, step; Region band; Spot sP, sQ, sR; Name nameF, nameG, nameT, nameA, one, up; Prop taxi; Handle grip; LabChoice mode, view; LabSlider car, k;
        Question line, where, angle, other, values; double x0, x1, y0, y1, goal = double.NaN; bool open;

        public override string Id => "exam-calculus-tangent-road";
        public override string Title => "A straight road past the bends";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Find the equation of a tangent to a cubic graph and the point where it meets the graph again. Work with the inclination of the tangent and with lines parallel to it.";
        public override string[] Problem => new[]
        {
            $"The picture is a map of the hills near Tsolo in the Eastern Cape. On both axes 1 unit is 1 km. The old road is the graph of `f(x) = {TextF}`.",
            $"Nomvula plans a new road that is straight. It leaves the old road at P, where `x = {p}`, along the tangent to `f` at P. So a driver goes straight on and does not turn the wheel.",
            "The new road, `g`, meets the old road again at Q."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 8.4", "NSC November 2025 P1, question 9.4", "NSC November 2024 P1, question 8.2", "NSC November 2023 P1, question 8.4" };
        public override string Model => "No real road follows one simple formula, and a real map also shows heights. The taxi, the houses and the trees are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "`y - y_1 = m(x - x_1)`", "`m = tan theta`" };

        void Choose()
        {
            do
            {
                s = Random.Next(2) * 2 - 1; p = Random.Next(-4, 5); q = p + 3 * (Random.Next(2) * 2 - 1); m = Random.Next(2, 4) * (Random.Next(2) * 2 - 1); c = Random.Next(-14, 15); var all = Turns().Where(x => Math.Abs(x - p) < 5).Concat(new double[] { p, q, R }).ToArray();
                y0 = Math.Min(0, all.Min(F)) - 1.3; y1 = Math.Max(0, all.Max(F)) + 1.3; x0 = Math.Min(-1, all.Min() - 2); x1 = Math.Max(1, all.Max() + 2);
            } while (p == 0 || q == 0 || R == 0 || c == 0 || C2 == 0 || B2 == 0 || B1 == 0 || B0 == 0 || F(p) == 0 || F(q) == 0 || F(R) == 0 || F(p) == m || F(R) == m || Math.Abs(B1) > 22 || Math.Abs(B0) > 20 || y1 - y0 > 11.7 || x1 - x0 > 11);
            double more = Math.Max(0, 1.25 * (y1 - y0) - (x1 - x0)) / 2; x0 -= more; x1 += more;
        }
        /// <summary>The x-values where the old road has gradient 0.</summary>
        double[] Turns() { double d = 4.0 * B2 * B2 - 12.0 * s * B1; return d <= 0 ? new double[0] : new[] { (-2 * B2 - Math.Sqrt(d)) / (6 * s), (-2 * B2 + Math.Sqrt(d)) / (6 * s) }; }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusExamHills"; var old = Scene.Shape("8A8F98"); var fresh = Scene.Shape("4B5563"); double mx = (x0 + x1) / 2, my = (y0 + y1) / 2;
            plane = new Plane(Scene, x0, x1, y0, y1, 1, 1, new V3(-mx, 0.05, -my), true) { StepX = 1, StepY = 1 };
            var bends = Walk(p, -1).AsEnumerable().Reverse().Concat(Walk(p, 1).Skip(1)).ToList(); Ribbon(old, bends, 0.02); Ribbon(fresh, new List<(double, double)> { (p, G(p)), (q, G(q)) }, 0.035); Country(bends);
            band = plane.Region("F59E0B", x => m * x + Up, x0, x1, 0.4); band.Under = x => m * x + Low;
            f = plane.Curve(Old, F); f.Pixels = 2.5; g = plane.Line(New, plane.Ends(p, F(p), m)); g.Pixels = 3; way = plane.Line(Old); way.Pixels = 2.5; way.Dashed = true; third = plane.Line(Third); third.Pixels = 4; touch = plane.Line(Third, plane.Ends(R, F(R), m)); touch.Pixels = 3; touch.Dashed = true;
            flat = plane.Line("0F172A", (p, F(p)), (p + 1.9, F(p))); flat.Pixels = 2.5; flat.Dashed = true; arc = plane.Line("0F172A", Plane.Round(p, F(p), 1.1, 0, Angle)); arc.Pixels = 3; step = plane.Line("0F172A", (p, F(p)), (p + 1, F(p)), (p + 1, F(p) + m)); step.Pixels = 3.5;
            sP = plane.Spot("0F172A", p, F(p), "P", m > 0 ? 160 : 20); sQ = plane.Spot("0F172A", q, F(q), "Q", m > 0 ? -20 : 200); sR = plane.Spot(Third, R, F(R), $"`R{Point(R, (int)F(R))}`", C2 > c == m > 0 ? 160 : 20);
            nameF = plane.Name("`f`", 0, 0, 0, Old); nameG = plane.Name("`g`", 0, 0, 0, New); nameT = plane.Name("", 0, 0, 0, Third); nameA = plane.Name("`theta`", p + 1.1 * Math.Cos(Angle * Math.PI / 360), F(p) + 1.1 * Math.Sin(Angle * Math.PI / 360), Angle / 2); one = plane.Name("1", p + 0.5, F(p), m > 0 ? -90 : 90); up = plane.Name($"`{m}`", p + 1, F(p) + m / 2.0, 0);
            taxi = Scene.Add("AnalyticalTaxi");

            mode = Choice("mode", "What do you want to move?", new[] { "A taxi on the old road", "A taxi on the new road", "A third road, parallel to the new one" }, () => { Clear(); goal = double.NaN; });
            view = Choice("view", "Look from", new[] { "A hill", "Straight above" });
            double a = Math.Max(x0, bends.First(o => o.y >= y0 && o.y <= y1).x), z = Math.Min(x1, bends.Last(o => o.y >= y0 && o.y <= y1).x);
            car = Slider("x", "The taxi", Math.Ceiling(a * 20) / 20, Math.Floor(z * 20) / 20, 0.05, p, "", () => { goal = double.NaN; step.Visible = one.Visible = up.Visible = false; }); car.Visible = () => mode.Index < 2; car.Format = v => Seen ? $"x = {Text.Num(v)}" : "?";
            k = Slider("k", "`k`", Low - 3, Up + 3, 0.5, Up + 2); k.Visible = () => mode.Index == 2; k.Format = v => values.Closed ? Text.Num(v) : "?";
            grip = plane.Grip("taxi", "the taxi", p, F(p), (x, y) => car.Set(Math.Max(car.Min, Math.Min(car.Max, x - Beside))), 0.05, Old); Ask(); Clear();
            Formula = () => mode.Index == 2 ? $"`y = {(line.Closed ? $"{m}x" : "mx")} + k`" : $"`f(x) = col({InkF} ; {TextF})`" + (line.Closed ? $" and `g(x) = col({InkG} ; {TextG})`" : "");
            Read("Gradient under the taxi", () => mode.Index == 2 ? "–" : line.Closed && other.Closed ? Text.Num(mode.Index == 0 ? D(car.Value) : m) : "?"); Read("Meeting points with the old road", () => mode.Index == 2 ? $"{Meets(k.Value)}" : "–");
            Message = "Drive the taxi along the old road. The dashed line shows where it would go if the driver did not turn the wheel.";
        }

        /// <summary>The numbers on the axes would give the answers away, so they wait until Q and R are found.</summary>
        bool Seen => where.Closed && other.Closed;
        /// <summary>The grip is to the right of the taxi, so that it does not cover it.</summary>
        double Beside => 27 * plane.Pixel;
        /// <summary>How often the line y = mx + k meets the old road.</summary>
        int Meets(double at) => Math.Abs(at - c) < 1e-9 || Math.Abs(at - C2) < 1e-9 ? 2 : at > Low && at < Up ? 3 : 1;

        /// <summary>Points on the old road in small equal steps, until it is far outside the map.</summary>
        List<(double x, double y)> Walk(double x, int to)
        {
            var all = new List<(double, double)>(); double my = (y0 + y1) / 2, mx = (x0 + x1) / 2; while (Math.Abs(F(x) - my) < 13 && Math.Abs(x - mx) < 15) { all.Add((x, F(x))); x += to * 0.12 / Math.Sqrt(1 + D(x) * D(x)); }
            return all;
        }
        void Ribbon(Shape shape, List<(double x, double y)> at, double height) => shape.Sheet(at.Count - 1, 1, (u, v) =>
        {
            int i = (int)Math.Round(u * (at.Count - 1)), n = Math.Max(0, i - 1), o = Math.Min(at.Count - 1, i + 1); double dx = at[o].x - at[n].x, dy = at[o].y - at[n].y, far = Math.Sqrt(dx * dx + dy * dy), side = (v - 0.5) * Width;
            var spot = plane.At(at[i].x - dy / far * side, at[i].y + dx / far * side); return new V3(spot.X, height, spot.Z);
        });
        /// <summary>Houses along the bends, and trees. None of them stands on a road, on an axis or on another one.</summary>
        void Country(List<(double x, double y)> bends)
        {
            var taken = new List<(double x, double y)>(); string[] walls = { "F1E4C8", "9ED0C6", "F2B8A0", "F6F1E4", "A8C5E2" };
            for (int i = 0; i < 700 && taken.Count < 24; i++)
            {
                bool house = taken.Count < 11; double x = x0 + 0.4 + Random.NextDouble() * (x1 - x0 - 0.8), y = y0 + 0.4 + Random.NextDouble() * (y1 - y0 - 0.8), road = bends.Min(o => Math.Sqrt((o.x - x) * (o.x - x) + (o.y - y) * (o.y - y)));
                if (road < 0.62 || house && road > 1.4 || Math.Abs(G(x) - y) / Math.Sqrt(1 + m * m) < 0.62 || Math.Abs(x) < 0.6 || Math.Abs(y) < 0.6 || taken.Any(o => Math.Abs(o.x - x) + Math.Abs(o.y - y) < 1)) continue;
                var at = plane.At(x, y); if (house) Scene.Add("CalculusExamRondavel", at.X, 0, at.Z)["Wall"].Colour = walls[taken.Count % 5]; else Scene.Add("CalculusExamTree", at.X, 0, at.Z); taken.Add((x, y));
            }
        }

        void Clear() { open = false; band.Visible = touch.Visible = sR.Visible = flat.Visible = arc.Visible = nameA.Visible = step.Visible = one.Visible = up.Visible = false; }

        protected override void Pose(double dt)
        {
            plane.Fill(66, 66); if (view.Index == 0) { Scene.Pitch = 58; Scene.Yaw = 0; Scene.Distance *= 0.93; Scene.Target += new V3(0, 0, -0.2); }
            plane.Numbers = plane.Grid = Seen || open; int now = mode.Index; double x = car.Value;
            if (!double.IsNaN(goal)) { x += Math.Sign(goal - x) * Math.Min(Math.Abs(goal - x), dt * 1.1); car.Value = x; if (x == goal) goal = double.NaN; }
            if (now == 1) x = Math.Max(Math.Min(p, q), Math.Min(Math.Max(p, q), x)); double y = now == 1 ? G(x) : F(x), slope = now == 1 ? m : D(x);
            taxi.Visible = now < 2; grip.Visible = now < 2 && !step.Visible; var at = plane.At(x, y); taxi.At = new V3(at.X, 0.04, at.Z); taxi.Turn = new V3(0, -Math.Atan(slope) * 180 / Math.PI, 0); taxi.Scale = Math.Max(0.17, 27 * plane.Pixel / 4.2); plane.Put(grip, x + Beside, y); grip.Colour = now == 1 ? New : Old;
            way.Visible = now == 0; if (now == 0) { double far = 2.6 / Math.Sqrt(1 + slope * slope); way.To((x - far, y - far * slope), (x + far, y + far * slope)); }
            third.Visible = nameT.Visible = now == 2; if (now == 2) { third.Points = plane.Ends(0, k.Value, m); third.Colour = Meets(k.Value) == 3 ? "047857" : Third; nameT.Colour = third.Colour; nameT.Text = values.Closed ? $"`k = {Num(k.Value)}`" : ""; if (third.Points.Length > 1) { var t = third.Points[0]; var u = third.Points[1]; nameT.To(t.x + (u.x - t.x) * 0.2, t.y + (u.y - t.y) * 0.2); } nameT.Side = m > 0 ? 135 : 45; }
            if (now != 2 && touch.Visible) { nameT.Visible = true; nameT.Colour = Third; nameT.Text = other.Closed ? "`y = g(x)`".Replace("g(x)", Poly("x", m, C2)) : ""; var t = touch.Points[C2 > c == m > 0 ? 1 : 0]; nameT.To(t.x + (R - t.x) * 0.2, t.y + (F(R) - t.y) * 0.2); nameT.Side = C2 > c ? 90 : -90; }
            var end = g.Points[p < q ? 0 : 1]; nameG.To(end.x + (p - end.x) * 0.3, end.y + (F(p) - end.y) * 0.3); nameG.Text = line.Closed ? $"`y = {TextG}`" : "`g`"; nameG.Side = m > 0 ? 145 : 35; double tip = p < q ? car.Max : car.Min; nameF.To(tip + (q - tip) * 0.15, F(tip + (q - tip) * 0.15)); nameF.Side = p < q ? 0 : 180;
        }

        Action Look(int which, double x, string say, Action also = null) => () => { mode.Index = which; view.Index = 0; Clear(); goal = double.NaN; car.Value = Math.Max(car.Min, Math.Min(car.Max, x)); also?.Invoke(); Message = say; };
        void Turned() { view.Index = 1; flat.Visible = arc.Visible = nameA.Visible = true; }

        void Ask()
        {
            string side = R > p ? "to the right of" : "to the left of";
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Derivative of a cubic", Marks = 2, Level = 1, Ask = $"Determine `f'(x)` for the old road, `f(x) = {TextF}`.", Reply = Reply.Expression($"f'(x) = {TextD}"),
                Slips = { new Slip { Code = "constant-stays", Typed = () => Poly("x", 3 * s, 2 * B2, B1 + B0), Help = $"The derivative of a constant such as `{B0}` is 0." }, new Slip { Code = "power-not-lower", Typed = () => Poly("x", 3 * s, 2 * B2, B1, 0), Help = "Multiply by the power, and then make the power 1 less." } },
                Working = () => new[] { $"`f'(x) = {TextD}`. Multiply each term by its power, and make the power 1 less. The constant falls away." },
                Show = Look(0, p, "Drive the taxi along the old road. The derivative gives the gradient of the road under the taxi, at every `x`."), Prove = Look(0, p, "The derivative is the gradient of the old road at every `x`. At P you will need its value for the new road.")
            });
            Questions.Add(line = new Question
            {
                Number = "1.2", Concept = "Equation of a tangent to a cubic", Marks = 3, Level = 2, Ask = $"Determine the equation of the new road, which is the tangent to `f(x) = {TextF}` at P, where `x = {p}`. Give it in the form `y = mx + c`.",
                Reply = Reply.Equation($"y = {TextG}", "y"),
                Slips =
                {
                    new Slip { Code = "height-as-gradient", Typed = () => $"y = {Poly("x", (int)F(p), (int)F(p) * (1 - p))}", Help = $"`f({p})` is the `y`-coordinate of P. The gradient is `f'({p})`." },
                    new Slip { Code = "y-as-c", Typed = () => $"y = {Poly("x", m, (int)F(p))}", Help = "The gradient is right. But `c` is the value of `y` where `x = 0`, and P is not on the `y`-axis." },
                    new Slip { Code = "sign-of-c", Typed = () => $"y = {Poly("x", m, -c)}", Help = "The gradient is right. Substitute the coordinates of P again to find `c`." }
                },
                Working = () => new[] { $"`f'(x) = {TextD}`, so `m = f'({p}) = {m}`", $"`f({p}) = {F(p)}`, so P is the point `{Point(p, (int)F(p))}`", $"`y - {Of((int)F(p))} = {m}(x - {Of(p)})`, so `y = {TextG}`" },
                Show = Look(0, p, "The taxi is at P. The dashed line has the same direction as the road at that point. You need the point and the gradient there."),
                Prove = Look(1, p, $"For every 1 km to the right, the new road goes {Math.Abs(m)} km {(m > 0 ? "up" : "down")} on the map. At P the old road has the same direction.", () => { view.Index = 1; step.Visible = one.Visible = up.Visible = true; })
            });
            Questions.Add(where = new Question
            {
                Number = "1.3", Concept = "Where the tangent meets the curve again", Marks = 5, Level = 3, Ask = "Calculate the coordinates of Q, where the new road meets the old road again.",
                Reply = Reply.Point(q, (int)G(q)), Follow = FollowWhere,
                Slips =
                {
                    new Slip { Code = "point-of-contact", Typed = () => Point(p, (int)F(p)), Help = "That is P. The equation `f(x) = g(x)` has another solution too." },
                    new Slip { Code = "sign-of-root", Typed = () => Point(-q, -m * q + c), Help = $"Look at your last factor. For which `x` is `{Factor("x", q)}` equal to 0?" },
                    new Slip { Code = "y-is-zero", Typed = () => Point(q, 0), Help = "The `x`-coordinate is right. But Q does not lie on the `x`-axis: substitute `x` into `g`." }
                },
                Working = () => new[]
                {
                    $"At P and Q: `{TextF} = {TextG}`", $"`{Poly("x", s, B2, B1 - m, B0 - c)} = 0`", $"The road touches at P, so `{Factor("x", p)}^2` is a factor: `{(s < 0 ? "-" : "")}{Factor("x", p)}^2 {Factor("x", q)} = 0`",
                    $"`x = {q}` at Q", $"`y = {m}({q}) {(c < 0 ? "-" : "+")} {Math.Abs(c)} = {G(q)}`, so Q is the point `{Point(q, (int)G(q))}`"
                },
                Show = Look(1, (p + q) / 2.0, "The two roads meet at P and at Q. At both points `f(x) = g(x)`. You know one of the solutions of this equation already."),
                Prove = Look(1, p, "The taxi drives straight from P to Q. Read the coordinates of Q on the axes.", () => { open = true; goal = q; })
            });
            Questions.Add(angle = new Question
            {
                Number = "1.4", Concept = "Angle of inclination of the tangent", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate `theta`, the angle of inclination of the new road. Round your answer to TWO decimal places.",
                Reply = Reply.Rounded(Angle, 2), Follow = () => line.Missed && Own(out double u, out _) && u != 0 ? Reply.Rounded((Math.Atan(u) * 180 / Math.PI + 180) % 180, 2) : null,
                Slips =
                {
                    new Slip { Code = "inclination-quadrant", Typed = () => Fixed(m < 0 ? Angle - 180 : 180 - Angle, 2), Help = "The angle starts at the positive `x`-axis and turns to the left, from 0° to 180°. Does the road go up or down from left to right?" },
                    new Slip { Code = "reference-angle", Typed = () => Fixed(180 - Angle, 2), Help = "That is the reference angle. The gradient is negative, so `theta` is larger than 90°." }
                },
                Working = () => m > 0 ? new[] { $"`tan theta = {m}`", $"`theta = {Fixed(Angle, 2)}°`" } : new[] { $"`tan theta = {m}`, so the reference angle is {Fixed(180 - Angle, 2)}°", $"`theta = 180° - {Fixed(180 - Angle, 2)}° = {Fixed(Angle, 2)}°`" },
                Show = Look(1, q, "`theta` starts at a line to the right, parallel to the x-axis, and turns to the left until it reaches the new road. Is it smaller or larger than 90°?", Turned), Prove = Look(1, q, $"The angle is {Fixed(Angle, 2)}°. Both axes have the same unit, so the angle on the map is the real angle.", Turned)
            });
            Questions.Add(other = new Question
            {
                Number = "1.5", Concept = "Another tangent with the same gradient", Marks = 4, Level = 3, Uses = new[] { "x" }, Ask = $"There is one other point, R, where the tangent to the old road is parallel to PQ. Calculate the coordinates of R.",
                Reply = Reply.Point(R, (int)F(R)), Follow = FollowOther,
                Slips =
                {
                    new Slip { Code = "point-of-contact", Typed = () => Point(p, (int)F(p)), Help = "That is P. The equation has a second solution." },
                    new Slip { Code = "y-on-tangent", Typed = () => Point(R, (int)G(R)), Help = "The `x`-coordinate is right. But R lies on the OLD road: substitute `x` into `f`, and not into `g`." },
                    new Slip { Code = "y-from-derivative", Typed = () => Point(R, m), Help = "The `x`-coordinate is right. `f'(x)` gives the gradient. The `y`-coordinate comes from `f(x)`." }
                },
                Working = () => new[] { $"Parallel lines have equal gradients: `f'(x) = {m}`", $"`{Poly("x", 3 * s, 2 * B2, B1 - m)} = 0`, so `{(s < 0 ? "-" : "")}3{Factor("x", p)}{Factor("x", R)} = 0`", $"`x = {p}` at P, so `x = {R}` at R", $"`f({R}) = {F(R)}`, so R is the point `{Point(R, (int)F(R))}`" },
                Show = Look(0, p, $"Drive the taxi along the old road. Where does the dashed line lie parallel to the new road again? Look {side} P."), Prove = Look(0, R, "At R the direction of the old road is the same as the direction of the new road.", () => { open = true; touch.Visible = sR.Visible = true; })
            });
            Questions.Add(values = new Question
            {
                Number = "1.6", Concept = "Lines that cut a cubic three times", Marks = 3, Level = 4, Uses = new[] { "k" }, Ask = "A third road, `y = mx + k`, is also straight and parallel to PQ. For which values of `k` does it meet the old road at THREE different points?",
                Reply = Reply.Interval($"{Low} < k < {Up}"), Follow = FollowValues,
                Slips =
                {
                    new Slip { Code = "y-values", Typed = () => $"{Math.Min(F(p), F(R))} < k < {Math.Max(F(p), F(R))}", Help = "Those are the `y`-coordinates of P and R. But `k` is the value of `y` where `x = 0`." },
                    new Slip { Code = "one-side", Typed = () => $"k > {Low}", Help = "Move the road further. Does it still meet the old road three times?" }, new Slip { Code = "one-side", Typed = () => $"k < {Up}", Help = "Move the road further. Does it still meet the old road three times?" }
                },
                Working = () => new[] { $"The tangent at P has `k = {c}`.", $"The tangent at R: `{F(R)} = {m}({R}) + k`, so `k = {C2}`", $"A line between these two tangents cuts the old road three times: `{Low} < k < {Up}`" },
                Show = Look(2, p, "Move the third road. When does the number of meeting points change? What kind of line is it at that moment?", () => k.Value = Up + 2),
                Prove = Look(2, p, "Inside the orange strip the third road meets the old road three times. On the two edges of the strip it touches the old road, at P or at R.", () => { k.Value = (Low + Up) / 2.0; open = true; band.Visible = touch.Visible = sR.Visible = true; })
            });
        }

        // ---- marks for answers that follow from the learner's own wrong answers
        bool Own(out double u, out double v) { u = m; v = c; var own = Learners(line.Typed, "x"); return own != null && IsLine(own, out u, out v); }
        static Reply Fits(string typed, IEnumerable<Reply> all) => all.FirstOrDefault(r => r.Judge(typed).Is == Judged.Right);
        Reply FollowWhere()
        {
            if (!line.Missed || !Own(out double u, out double v)) return null;
            return Fits(where.Typed, Zeros(x => F(x) - u * x - v).Where(x => Math.Abs(x - p) > 1e-6).Select(x => Reply.Point($"({Neat(x)} ; {Neat(u * x + v)})", rounded: 2)));
        }
        Reply FollowOther()
        {
            if (!line.Missed || !Own(out double u, out _)) return null;
            return Fits(other.Typed, Zeros(x => D(x) - u).Where(x => Math.Abs(x - p) > 1e-6).Select(x => Reply.Point($"({Neat(x)} ; {Neat(F(x))})", rounded: 2)));
        }
        Reply FollowValues()
        {
            if (!line.Missed && !other.Missed) return null; double u = m, v = c, x = R, y = F(R); if (line.Missed && !Own(out u, out v)) return null;
            if (other.Missed) { var at = After(other.Typed).Trim('R', ' ', '(', ')').Split(';'); if (at.Length != 2 || Learners(at[0]) is not Expr a || Learners(at[1]) is not Expr b) return null; x = a.Value; y = b.Value; }
            double w = y - u * x; return Expr.Real(w) && Math.Abs(w - v) > 1e-6 ? Reply.Interval($"{Neat(Math.Min(v, w))} < k < {Neat(Math.Max(v, w))}", rounded: 2) : null;
        }
    }
}
