using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A car on a hilly road at night. The graph is the path of its headlights, a little above the road, and the beam is the tangent. The road
    /// is y = ±((x − p)³ − 3(x − p)) + v, so its turning points and gradients are easy numbers. It is drawn narrower than it is high: see UnitX.
    /// </summary>
    public class HeadlightTangent : MathsActivity
    {
        const string InkM = "4ADE9C", InkA = "7DB4FF", Beam = "FDE68A", Track = "7DB4FF"; const double UX = 2.2, UY = 0.8, Small = 0.42, Lamp = 0.68 * Small, Nose = 1.94 * Small;
        class Road
        {
            public int S, P, V;                          // the sign, the middle and the height of the middle
            public double F(double x) { double u = x - P; return S * (u * u * u - 3 * u) + V; }
            public double D(double x) { double u = x - P; return S * 3 * (u * u - 1); }
            public Fraction[] K => new Fraction[] { S, -3 * S * P, S * (3 * P * P - 3), S * (3 * P - P * P * P) + V };
            public string Text => Poly("x", K);
            public string Slope => Poly("x", 3 * S, -6 * S * P, S * (3 * P * P - 3));
            public double Hill => P - S;
        }
        Road mine, road; int round; bool free, hide, hit; readonly HashSet<int> kept = new HashSet<int>();
        Plane plane; Curve path; Outline tangent, beam, cable; Spot at; Name cableName; Shape front, top; Prop car, disc; Name mark; Handle grip; LabSlider place; double tx, ty; string key = "";

        public override string Id => "headlight-tangent";
        public override string Title => "Headlights are tangents";
        public override string Topic => MathsTopic.Calculus;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Park a car so that its headlights shine on a reflector. The beam is the tangent to the road, and `f'(x)` is its gradient.";
        public override string[] Method => new[]
        {
            "Drag the car along the road, or use the slider. The beam points where the car points.",
            "Read the gradient and the equation of the beam. Where is the beam level?",
            "Light each reflector, or make the beam parallel to the power line. Work out `x` with `f'(x)` when you can.",
            "Record each round, and then answer the questions."
        };
        public override string Model => "The road is drawn steeper than a real one, and a real beam spreads and points slightly down. We follow the path of the headlights, a little above the road.";
        public override string[] DataSheet => new[] { "The gradient of the tangent at `x = a` is `f'(a)`.", "`y - y_1 = m(x - x_1)`", "Parallel lines have equal gradients." };

        protected override void Build()
        {
            mine = road = new Road { S = Random.Next(2) * 2 - 1, P = Random.Next(3), V = 3 }; Scene.Room = "CalculusNight"; top = Scene.Shape("3B4A6B", 1, true); front = Scene.Shape("0B1226", 1, true);
            int first = Scene.Shapes.Count; plane = new Plane(Scene, road.P - 2.2, road.P + 2.2, 0, 7.5, UX, UY) { Board = "1E2B52", BoardAlpha = 0.25, StepX = 1, StepY = 1 };
            Scene.Shapes[first + 1].Colour = "5B6B99"; Scene.Shapes[first + 1].Alpha = 0.35; Scene.Shapes[first + 2].Colour = "E2E8F0";      // the grid and the axes, for the dark
            beam = plane.Polygon(Beam, Beam); beam.Pixels = 0; beam.Alpha = 0.42; path = plane.Curve(Track, x => road.F(x)); path.Pixels = 2.5; tangent = plane.Line("FBBF24"); tangent.Dashed = true; tangent.Pixels = 2.5; cable = plane.Line("F87171"); cable.Pixels = 4;
            cableName = plane.Name("", 0, 0, 60, "B91C1C"); at = plane.Spot("FFFFFF", 0, 0, "P", 110); at.Pixels = 4; mark = plane.Name("", 0, 0, 60);
            disc = Scene.Add("CalculusReflector"); disc.Scale = 0.62; car = Scene.Add("FamilyCar"); car.Scale = Small; car["Body"].Colour = "F97316";

            place = Slider("x", "Place of the car, `x`", road.P - 2, road.P + 2, 0.05, road.P); place.Format = v => Text.Num(v);
            Button("next", "Next round", () => { round++; Ready(); }, true).Visible = () => !free && round < 2 && kept.Contains(round);
            Button("back", "Back to the round", Ready, true).Visible = () => free;
            grip = plane.Grip("car", "the car", 0, 0, (x, y) => place.Set(x), 0.05, "7DB4FF");

            Formula = () => hide ? "`y - f(a) = f'(a)(x - a)`" : $"`y = {Line(place.Value)}`";
            Read("Gradient", () => hide ? "?" : $"`f'({Num(place.Value)}) = {Num(road.D(place.Value))}`"); Read("Road", () => $"`f(x) = {road.Text}`");
            Table.Columns = new[] { new Column("Round", "", 0), new Column("`x`"), new Column("`f(x)`"), new Column("`f'(x)`"), new Column("Beam") };
            Ready(); Ask();
        }

        /// <summary>The right side of the equation of the tangent at a, with the gradient and the constant in their colours.</summary>
        string Line(double a)
        {
            double m = Math.Round(road.D(a), 4), c = Math.Round(road.F(a) - road.D(a) * a, 2); m = Math.Round(m, 2); string C(double v) => Num(Math.Abs(v));
            string mx = m == 0 ? "" : (m < 0 ? "-" : "") + $"col({InkM} ; {(Math.Abs(m) == 1 ? "" : C(m))}x)"; return mx == "" ? $"col({InkA} ; {Num(c)})" : c == 0 ? mx : $"{mx} {(c < 0 ? "-" : "+")} col({InkA} ; {C(c)})";
        }

        double Cable => -2.25 * mine.S;
        void Ready()
        {
            free = hide = false; road = mine; place.Min = mine.P - 2; place.Max = mine.P + 2; int s = mine.S, p = mine.P; disc.Visible = mark.Visible = round != 1; cable.Visible = cableName.Visible = round == 1; double a = 0;
            if (round == 0) { a = mine.Hill; tx = Math.Min(a + 1.8, p + 2.05); }
            if (round == 2) { a = s > 0 ? p - 1.5 : p + 0.25; tx = a + (s > 0 ? 0.75 : 1.1); }
            ty = mine.F(a) + mine.D(a) * (tx - a); if (kept.Contains(round)) Message = "This round is done."; else { place.Set(p); Message = Say; }
        }
        string Say => round == 0 ? "Round 1 of 3. The reflector is exactly as high as the top of the hill. Where must the car stand?"
            : round == 1 ? $"Round 2 of 3. Make the beam parallel to the red power line, which has a gradient of {Text.Num(Cable)}. There are two places. Find one." : "Round 3 of 3. Shine on the reflector. Can the car do it from the valley?";

        /// <summary>The road under the path of the headlights: the car sinks by the height of its lamps, at a right angle to the road.</summary>
        double Ground(double x) { double m = road.D(x) * UY / UX; return road.F(x) - Lamp * Math.Sqrt(1 + m * m) / UY; }

        protected override void Tick(double dt)
        {
            foreach (var n in Scene.Signs) n.Card = true;          // the numbers on the axes need a card in the dark
            plane.Window(road.P - 2.2, road.P + 2.2, 0, 7.5); plane.Fill(78, 66); double x = place.Value, y = road.F(x), m = road.D(x), tilt = Math.Atan(m * UY / UX);
            string k = road.Text; if (k != key) { key = k; double a = road.P - 2.2, b = road.P + 2.2; Func<double, double> g = v => Ground(v / UX) * UY; front.Front(g, a * UX, b * UX, -0.3, 6, 0, 120); top.Top(g, a * UX, b * UX, -0.3, 6, 0, 1.6, 120); }
            at.To(x, y); at.Name.Text = hide ? "P" : $"P`{Point(x, y)}`"; // The grip lies in the ground under the car, so that it doesn't hide the car.
            plane.Put(grip, Math.Min(road.P + 2.15, Math.Max(road.P - 2.15, x)), Math.Max(0.35, Ground(x) - 0.75));
            double c = Math.Cos(tilt), s = Math.Sin(tilt); car.At = new V3(x * UX + Lamp * s, y * UY - Lamp * c, 0.62); car.Turn = new V3(0, 0, tilt * 180 / Math.PI);
            // The beam starts at the lamps and goes on until it meets the ground or leaves the picture.
            double lx = x + Nose * c / UX, far = lx, step = 0.02; double Y(double v) => y + m * (v - x); while (far < plane.X1 && Y(far) < plane.Y1 && Y(far) > Ground(far)) far += step; far = Math.Min(far, plane.X1);
            double long_ = Math.Max(0.05, (far - lx) * UX / c), half = Math.Min(0.34, long_ * 0.07); var from = (lx, Y(lx)); (double, double) Edge(int q) => (far - q * half * s / UX, Y(far) + q * half * c / UY); beam.Points = new[] { from, Edge(-1), Edge(1) }; beam.Visible = far > lx + 0.03;
            tangent.To(Ends(x, y, m)); if (cable.Visible) { var e = Ends(mine.P, mine.V + 2.7, Cable); cable.To(e); var mid = ((e[0].Item1 + e[1].Item1) / 2, (e[0].Item2 + e[1].Item2) / 2); cableName.Text = $"power line, `m = {Num(Cable)}`"; cableName.To(mid.Item1, mid.Item2); }
            hit = !free && (round == 1 ? Math.Abs(m - Cable) < 0.01 : far > tx - 0.03 && lx < tx && Math.Abs(Y(tx) - ty) * UY < 0.12);
            if (disc.Visible) { disc.At = new V3(tx * UX, ty * UY, 0.02); disc["Pole"].Scale = new V3(1, Math.Max(0.1, (ty - Ground(tx)) * UY / disc.Scale), 1); disc["Disc"].Colour = hit ? "4ADE9C" : "DC2626"; disc["Disc"].Glow = hit ? 1 : 0; mark.To(tx, ty); mark.Text = $"R`{Point(tx, ty)}`"; }
            cable.Colour = hit && round == 1 ? "4ADE9C" : "F87171";
            if (hit && !was && !kept.Contains(round)) Message = round == 1 ? "The beam is parallel to the power line: the gradients are equal. Record it." : "The reflector shines. Record it."; was = hit;
        }
        bool was;

        (double, double)[] Ends(double x, double y, double m)
        {
            double a = plane.X0, b = plane.X1; if (Math.Abs(m) > 1e-9) { double u = x + (plane.Y0 - y) / m, v = x + (plane.Y1 - y) / m; a = Math.Max(a, Math.Min(u, v)); b = Math.Min(b, Math.Max(u, v)); }
            return new[] { (a, y + m * (a - x)), (b, y + m * (b - x)) };
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the round first."; return null; }
            if (!hit) { Message = round == 1 ? "The beam is not parallel to the power line yet. Compare the two gradients." : "The beam does not shine on the reflector yet."; return null; }
            if (!kept.Add(round)) { Message = "This round is recorded already."; return null; }
            Message = round < 2 ? "Recorded. Press Next round." : "All three rounds are done. Go to the questions."; double x = place.Value;
            return new Cell[] { round + 1, x, road.F(x), road.D(x), $"`y = {Line(x)}`".Replace(InkM, "047857").Replace(InkA, "1D4ED8") };
        }

        Action Look(Road r, double x, string say, bool blind = false) => () => { free = true; hide = blind; road = r; disc.Visible = mark.Visible = cable.Visible = cableName.Visible = false; place.Min = r.P - 2; place.Max = r.P + 2; place.Value = x; Message = say; };

        void Ask()
        {
            // At the middle of the road the gradient is ±3, and 2 further on it is ±9.
            var r = new Road { S = -mine.S, P = 1 + Random.Next(2), V = 3 + Random.Next(2) }; int a = r.P + 2 * Random.Next(2);
            Fraction m = (long)Math.Round(r.D(a)), y = (long)Math.Round(r.F(a)), c = y - m * a;
            Questions.Add(new Question
            {
                Concept = "Equation of a tangent", Marks = 3, Level = 2, Ask = $"Determine the equation of the tangent to `f(x) = {r.Text}` at the point where `x = {a}`.",
                Reply = Reply.Equation($"y = {Sum((m, "x"), (c, ""))}", "y"),
                Slips =
                {
                    new Slip { Code = "height-as-gradient", Typed = () => $"y = {Sum((y == m ? y + 1 : y, "x"), (y - (y == m ? y + 1 : y) * a, ""))}", Help = $"`f({a})` is the height of the point. The gradient is `f'({a})`." },
                    new Slip { Code = "sign-of-gradient", Typed = () => $"y = {Sum((-m, "x"), (y + m * a, ""))}", Help = "Check the sign of the gradient." },
                    new Slip { Code = "height-as-c", Typed = () => $"y = {Sum((m, "x"), (y, ""))}", Help = "The gradient is right. `c` is the `y`-value where `x = 0`, and that is not the point of contact." }
                },
                Working = () => new[] { $"`f'(x) = {r.Slope}`", $"`m = f'({a}) = {m}`", $"`f({a}) = {y}`, so the point is `{Point(a, y)}`", $"`y - {Sub(y)} = {m}(x - {a})`", $"`y = {Sum((m, "x"), (c, ""))}`" },
                Show = Look(r, a, $"The car stands at x = {a} on this road. You need two things for the line: a point and a gradient.", true), Prove = Look(r, a, "The equation of the beam stands at the foot of the scene.")
            });

            int ga = 2 + Random.Next(3), gm = -2 - Random.Next(3), gf = 1 + Random.Next(4); if (gf == ga) gf = 6; int gc = gf - gm * ga;
            Questions.Add(new Question
            {
                Concept = "f(a) and f′(a) from a tangent", Marks = 2, Level = 1, Ask = $"The beam of another car is the line `y = {Sum((gm, "x"), (gc, ""))}`. It is the tangent to the road `y = f(x)` at the point where `x = {ga}`. Complete the table.",
                Gaps = new Gaps
                {
                    Heads = new[] { "What we need", "Its value" }, Rows = new[] { $"The height of the road at this point, `f({ga})` | [0]", $"The gradient of the road at this point, `f'({ga})` | [1]" },
                    All = new[] { new Gap($"`{gf}`", $"`{gm}`", $"`{gc}`", $"`{ga}`") { Help = "The point lies on the line too. Which `y` does the line give for this `x`?" }, new Gap($"`{gm}`", $"`{gf}`", $"`{gc}`", $"`{gm * ga}`") { Help = "The road and its tangent have the same gradient at this point." } }
                },
                Why = $"`f({ga}) = {gm}({ga}) + {gc} = {gf}` is a height. `f'({ga}) = {gm}` is a gradient. They are two different things.",
                Show = Look(mine, mine.P - mine.S * 0.5, "At each point the road has a height and a gradient. The beam shows the gradient.", true), Prove = Look(mine, mine.P - mine.S * 0.5, "On your own road: the label at P gives the height, and the reading Gradient gives the gradient.")
            });

            int p1 = -1 - Random.Next(3), q1 = p1 + 2 * (1 + Random.Next(3)), d1 = 1 + Random.Next(9); Fraction b1 = -3 * (p1 + q1) / 2, c1 = 3 * p1 * q1; if (q1 == 0) { q1 = 2; if ((q1 - p1) % 2 != 0) q1 = 1; b1 = new Fraction(-3 * (p1 + q1), 2); c1 = 3 * p1 * q1; }
            Questions.Add(new Question
            {
                Concept = "Where the tangent is horizontal", Marks = 3, Level = 2, Ask = $"A road has the equation `f(x) = {Poly("x", 1, b1, c1, d1)}`. Calculate the values of `x` where the headlights are level.",
                Reply = Reply.Values($"x = {p1} or x = {q1}"),
                Slips = { new Slip { Code = "signs-of-roots", Typed = () => $"x = {-p1} or x = {(q1 == -p1 ? -q1 - 1 : -q1)}", Help = "Each factor must be 0. What is `x` if `x + 2 = 0`, for example?" } },
                Working = () => new[] { $"Level: `f'(x) = 0`", $"`{Poly("x", 3, 2 * b1, c1)} = 0`", $"`{Poly("x", 1, 2 * b1 / 3, c1 / 3)} = 0`", $"`{Factor("x", p1)}{Factor("x", q1)} = 0`", $"`x = {p1}` or `x = {q1}`" },
                Show = Look(mine, mine.P - mine.S, "On your own road the headlights are level here. What is the gradient at such a place?", true)
            });

            int a3 = 1 + Random.Next(3), x3 = 1 + Random.Next(4), g3 = (Random.Next(2) * 2 - 1) * (1 + Random.Next(5)), b3 = g3 - 2 * a3 * x3, c3 = 1 + Random.Next(6); long y3 = a3 * x3 * x3 + b3 * x3 + c3;
            if (b3 == 0) { b3 = 2 * a3; g3 = b3 + 2 * a3 * x3; y3 = a3 * x3 * x3 + b3 * x3 + c3; }
            Questions.Add(new Question
            {
                Concept = "Tangent with a given gradient", Marks = 3, Level = 3, Ask = $"A tangent to `g(x) = {Poly("x", a3, b3, c3)}` is parallel to the line `y = {Sum((g3, "x"), (7, ""))}`. Calculate the coordinates of the point of contact.",
                Reply = Reply.Point(x3, y3),
                Slips = { new Slip { Code = "horizontal-instead", Typed = () => { var v = new Fraction(-b3, 2 * a3); return Point(v, v * v * a3 + v * b3 + c3); }, Help = $"You used `g'(x) = 0`. Parallel to this line means `g'(x) = {g3}`." }, new Slip { Code = "derivative-as-y", Typed = () => Point(x3, g3 == y3 ? 7 : g3), Help = $"Your `x` is right. For `y`, substitute it into `g(x)` and not into `g'(x)`." } },
                Working = () => new[] { "Parallel lines have equal gradients.", $"`g'(x) = {Sum((2 * a3, "x"), (b3, ""))} = {g3}`", $"`x = {x3}`", $"`g({x3}) = {y3}`, so the point is `{Point(x3, y3)}`" }
            });

            int a4 = 2 + Random.Next(3), x4 = 1, m4 = 2 + Random.Next(6), k4 = -1 - Random.Next(8), b4 = m4 - 2 * a4 * x4, c4 = m4 + k4 - a4 - b4; if (b4 == 0) { m4++; b4 = 1; c4 = m4 + k4 - a4 - b4; }
            Question findB; string line4 = Sum((m4, "x"), (k4, ""));
            Questions.Add(findB = new Question
            {
                Concept = "Find b from a tangent", Marks = 2, Level = 3, Ask = $"The line `y = {line4}` is a tangent to `h(x) = {a4}x^2 + bx + c` at `x = 1`. Calculate the value of `b`.",
                Reply = Reply.Exact(b4), Slips = { new Slip { Code = "forgot-derivative", Typed = () => $"{(m4 - a4 == b4 ? m4 : m4 - a4)}", Help = "Use `h'(x)`, not `h(x)`, for the gradient." } },
                Working = () => new[] { $"`h'(x) = {2 * a4}x + b`", $"`h'(1) = {2 * a4} + b = {m4}`", $"`b = {b4}`" }
            });
            Questions.Add(new Question
            {
                Concept = "Find c from a tangent", Marks = 2, Level = 3, Ask = "Now calculate the value of `c`. The point of contact lies on the line AND on the graph.",
                Reply = Reply.Exact(c4), Follow = () => findB.Closed && findB.Got == 0 && Expr.Real(findB.TypedValue) ? Reply.Exact(Num(m4 + k4 - a4 - findB.TypedValue, 6)) : null,
                Slips = { new Slip { Code = "c-of-the-line", Typed = () => $"{(k4 == c4 ? k4 - 1 : k4)}", Help = "That number belongs to the line. First find `y` at `x = 1` on the line." } },
                Working = () => new[] { $"On the line: `y = {m4}(1) {(k4 < 0 ? "-" : "+")} {Math.Abs(k4)} = {m4 + k4}`", $"On the graph: `h(1) = {a4} + {Sub(b4)} + c = {m4 + k4}`", $"`c = {c4}`" }
            });
            string left = $"`x < {mine.P}`", right = $"`x > {mine.P}`"; bool before = mine.S > 0;
            Questions.Add(new Question
            {
                Concept = "Tangent above or below the graph", Marks = 1, Level = 2, Uses = new[] { "x" }, Ask = "Move the car over your road. On one part the beam shines over the road, and on the other part it shines into the road just in front of the car. Where does it shine OVER the road?",
                Options = new[] { $"Where {(before ? left : right)}. There the gradient decreases all the time: the road is concave down", $"Where {(before ? right : left)}. There the gradient decreases all the time: the road is concave down", $"Where {(before ? left : right)}, because the gradient is positive there", "Everywhere, because a tangent never cuts the graph" },
                Why = "If the gradient decreases, the road bends down, away from the tangent. We call that concave down. Later you will find the place where it changes with `f''(x) = 0`.",
                Slips = { new Slip { Option = 2, Code = "concave-for-increasing", Help = "The beam also shines over the road when the car goes down from the top of the hill." }, new Slip { Option = 3, Code = "tangent-never-cuts", Help = "Put the car in the valley and look in front of it." } },
                Show = Look(mine, mine.P, "Move the car and watch the light just in front of it."), Prove = Look(mine, mine.P - 0.5 * mine.S, "Here the road bends down, away from the beam.")
            });
        }
    }
}
