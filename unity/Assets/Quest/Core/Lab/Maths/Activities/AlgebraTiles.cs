using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A floor of tiles x by x, x by 1 and 1 by 1. The learner makes a rectangle that uses all of them, which gives the factors, and then
    /// makes the area of that rectangle 0. On the floor 1 unit is 30 cm. In the second part the sides lie on number lines and may be negative.
    /// </summary>
    public class AlgebraTiles : MathsActivity
    {
        /// <summary>The floor (Px + R)(x + S): P large tiles, B strips and C small tiles.</summary>
        class Floor { public int P = 1, R, S; public int B => P * S + R; public int C => R * S; public string Sum => Poly("x", P, B, C); public string Factors => Product(Bracket(P, R), Bracket(1, S)); public Fraction Zero1 => new Fraction(-R, P); public Fraction Zero2 => -S; }
        const string InkX = "FBBF24", First = "B45309", Second = "1D4ED8";
        Floor[] rounds; Floor now; int round; bool zero, guest; readonly HashSet<int> kept = new HashSet<int>(); readonly HashSet<double> found = new HashSet<double>();
        LabSlider r, s, size, x; Plane plane; Handle corner, side; Outline area; Name wide, deep, inside, stripsLeft, smallLeft; Spot tip; Shape holes, frame; Prop[] large, strips, small;

        public override string Id => "algebra-tiles";
        public override string Title => "Tiles for the stoep";
        public override string Topic => MathsTopic.Algebra;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Lay floor tiles in a rectangle to find the factors of `ax^2 + bx + c`. Then find out when a product is zero.";
        public override string[] Method => new[]
        {
            "There are three kinds of tiles: large ones of `x` by `x`, strips of `x` by 1, and small ones of 1 by 1.",
            "Drag the red corner until the rectangle uses every tile. Then its two sides are the factors.",
            "Press Make the area 0. Now drag the blue grip to change `x`, and find both values of `x` that make the area zero.",
            "Record each floor. Answer the questions after three floors."
        };
        public override string Model => "Real tiles need a small gap for cement. A real side can't be negative either. In the second part the sides `A` and `B` lie on number lines, so that a side can be negative or 0, as a factor can.";
        public override string[] DataSheet => new[] { "Area of a rectangle = length × breadth", "If `A * B = 0`, then `A = 0` or `B = 0`." };

        protected override void Build()
        {
            Scene.Room = "AlgebraStoep"; MakeRounds(); now = rounds[0];
            plane = new Plane(Scene, -2.4, 11, -0.8, 9, 1, 1, new V3(0, Thick, 0), true) { StepX = 1, StepY = 1, NameX = "`A`", NameY = "`B`" };
            int L = 2, B = 9, C = 15; large = Enumerable.Range(0, L).Select(_ => Scene.Add("AlgebraTileLarge")).ToArray(); strips = Enumerable.Range(0, B).Select(_ => Scene.Add("AlgebraTileStrip")).ToArray(); small = Enumerable.Range(0, C).Select(_ => Scene.Add("AlgebraTileSmall")).ToArray();
            holes = Scene.Shape("DC2626", 0.45, true); frame = Scene.Shape("10B981", 1, true);
            area = plane.Polygon("0F172A", "10B981", (0, 0), (1, 0), (1, 1), (0, 1)); area.Alpha = 0.45; tip = plane.Spot("0F172A", 0, 0);
            wide = plane.Name("", 0, 0, 270, First); deep = plane.Name("", 0, 0, 0, Second); inside = plane.Name("", 0, 0); inside.Middle = true; wide.Pixels = deep.Pixels = 17; inside.Pixels = 16;
            stripsLeft = plane.Name("", 0, 0, 270); smallLeft = plane.Name("", 0, 0, 270);

            r = Slider("r", "Strips on the right", 0, 6, 1, 1, "", Laid); s = Slider("s", "Rows of strips at the back", 0, 6, 1, 1, "", Laid); r.Visible = s.Visible = () => !zero;
            size = Slider("size", "Length of `x` in the scene", 2.3, 3.5, 0.1, 2.7); size.Visible = () => !zero;
            x = Slider("x", "Value of `x`", -6, 3, 0.5, 2, "", Moved); x.Visible = () => zero;
            Button("zero", "Make the area 0", () => Zero(true), true).Visible = () => !zero && !guest && Solved;
            Button("next", "Next floor", () => { round = Math.Min(2, round + 1); Lay(); }, true).Visible = () => !guest && round < 2 && kept.Contains(round);
            Button("back", "Back to the floor", () => Lay(), true).Visible = () => guest || zero;
            corner = plane.Grip("corner", "corner of the floor", 0, 0, (a, b) => { r.Set(Math.Round(a - now.P * size.Value)); s.Set(Math.Round(b - size.Value)); }, 0);
            side = plane.Grip("side", "corner that changes with x", 0, 0, (a, b) => x.Set((a - now.R + b - now.S) / (now.P + 1)), 0, "2563EB");

            Read("Area", () => $"`{now.Sum}`");
            Read("Now", () => zero ? $"`x = {Num(x.Value)}`, area `{Num(U * V)}`" : $"{Math.Min(Strips, now.B)} of {now.B} strips, {Math.Min(Small, now.C)} of {now.C} small");
            Formula = () => zero ? $"`{(now.Factors)} = ({Num(U)})({Num(V)}) = col({InkX} ; {Num(U * V)})`" : $"`{Product(Bracket(now.P, R), Bracket(1, S))} = {Poly("x", now.P, Strips, Small)}`";
            Table.Columns = new[] { new Column("Area"), new Column("Factors"), new Column("Area is 0 when") };
            Lay(); Ask();
        }

        void MakeRounds()
        {
            // Different floors, and in each one more than one way to share out the small tiles.
            (int, int) Pick(params (int, int)[] some) => some[Random.Next(some.Length)];
            var a = Pick((1, 4), (2, 3), (1, 5), (2, 4)); var b = Pick(new[] { (3, 4), (2, 5), (3, 5), (2, 4) }.Where(q => q != a).ToArray()); var c = Pick((1, 2), (1, 3), (3, 2), (1, 4), (3, 1));
            rounds = new[] { new Floor { R = a.Item1, S = a.Item2 }, new Floor { R = b.Item2, S = b.Item1 }, new Floor { P = 2, R = c.Item1, S = c.Item2 } };
        }

        int R => (int)r.Value; int S => (int)s.Value;
        int Strips => now.P * S + R; int Small => R * S;                       // what the rectangle needs
        bool Solved => Strips == now.B && Small == now.C;
        double U => now.P * x.Value + now.R; double V => x.Value + now.S;      // the two sides when x has a value
        int Zeros => now.Zero1 == now.Zero2 ? 1 : 2;

        void Lay(Floor floor = null)
        {
            zero = false; guest = floor != null; now = floor ?? rounds[round]; r.Set(floor == null && kept.Contains(round) ? now.R : 1); s.Set(floor == null && kept.Contains(round) ? now.S : 1); Place(true);
            Message = guest ? "" : kept.Contains(round) ? round == 2 ? "All three floors are done. Answer the questions, or play with the tiles." : "This floor is done. Press Next floor." : $"Floor {round + 1}. Use {Count(now.P, "large tile")}, {Count(now.B, "strip")} and {Count(now.C, "small tile")}. Drag the red corner.";
        }

        void Zero(bool start) { zero = true; if (start) { found.Clear(); x.Set(2); } Message = "Now `x` can be any number, and the sides are `A` and `B`. Drag the blue grip. When is the area exactly 0?"; }

        void Laid()
        {
            int a = Strips - now.B, b = Small - now.C;
            Message = Solved ? guest ? "Every tile is used. Read the two sides." : "Every tile is used, and there is no gap. The two sides are the factors." : a > 0 ? $"You need {Count(a, "strip")} more than you have." : a == 0 && b > 0 ? $"All the strips are used, but {Count(b, "small tile")} {(b == 1 ? "is" : "are")} missing in the corner." : a == 0 ? $"All the strips are used, but {Count(-b, "small tile")} {(b == -1 ? "is" : "are")} left over. Share the strips in another way." : $"{Count(-a, "strip")} left over.";
        }

        void Moved()
        {
            if (!zero) return; double area = U * V;
            if (Math.Abs(area) > 1e-9) { Message = area > 0 ? U > 0 ? "Both sides are positive, so the area is positive." : "Both sides are negative, so the product is positive again." : "One side is negative, so the product is negative."; return; }
            found.Add(x.Value); Message = $"The rectangle is flat, because the {(Math.Abs(U) < 1e-9 && Math.Abs(V) < 1e-9 ? "two sides are" : Math.Abs(U) < 1e-9 ? "side `A` is" : "side `B` is")} 0." + (guest ? "" : found.Count < Zeros ? " Find the other value of `x`." : " You have every value. Record them.");
        }

        // ---- the tiles fly to their places
        const double Thick = 0.18;
        V3[] stripAt, smallAt, stripTo, smallTo; double[] turnTo;
        void Place(bool jump)
        {
            double X = size.Value, w = now.P * X; int used = 0; stripTo = new V3[strips.Length]; turnTo = new double[strips.Length]; smallTo = new V3[small.Length]; var red = new List<(V3, V3)>();
            void Put(double cx, double cz, bool across)
            {
                if (used < now.B) { stripTo[used] = new V3(cx, 0, cz); turnTo[used] = across ? 90 : 0; } else { double a = across ? X / 2 : 0.5, b = across ? 0.5 : X / 2; red.Add((new V3(cx - a + 0.04, 0.01, cz - b + 0.04), new V3(cx + a - 0.04, 0.05, cz + b - 0.04))); }
                used++;
            }
            for (int i = 0; i < R; i++) Put(w + i + 0.5, X / 2, false);
            for (int j = 0; j < S; j++) for (int k = 0; k < now.P; k++) Put(k * X + X / 2, X + j + 0.5, true);
            for (int k = used, h = 0; k < strips.Length; k++, h++) { stripTo[k] = new V3(-1.4, h * Thick, X / 2); turnTo[k] = 0; }
            int n = 0; for (int j = 0; j < S; j++) for (int i = 0; i < R; i++, n++) if (n < now.C) smallTo[n] = new V3(w + i + 0.5, 0, X + j + 0.5); else red.Add((new V3(w + i + 0.04, 0.01, X + j + 0.04), new V3(w + i + 0.96, 0.05, X + j + 0.96)));
            for (int k = n, h = 0; k < small.Length; k++, h++) smallTo[k] = new V3(-1.4, h * Thick, X + 1.2);
            holes.Boxes(red); if (jump) { stripAt = stripTo.ToArray(); smallAt = smallTo.ToArray(); }
        }

        string placed = "";
        protected override void Tick(double dt)
        {
            string key = $"{R} {S} {size.Value} {round} {guest} {now.Sum}"; if (key != placed) { placed = key; Place(stripAt == null); }
            double X = size.Value, w = now.P * X;
            if (!zero)
            {
                plane.Window(-2.3, w + 6.3, -0.9, X + 6.3); plane.Axes = plane.Grid = false; plane.Board = null; plane.Fill(66, 58, 12); Scene.Pitch = 43; Scene.Distance *= 0.98; Scene.Target += new V3(0, 0, 0.35); Scene.LowPitch = 25;
            }
            else
            {
                // The two sides are the axes. The window holds every value of x that the slider has.
                double lowU = Math.Min(-1, now.P * -6 + now.R), highU = now.P * 3 + now.R + 0.6, lowV = Math.Min(-1, -6 + now.S), highV = 3 + now.S + 0.6;
                plane.Window(Math.Floor(lowU) - 0.5, highU, lowV - 0.5, highV); plane.Axes = plane.Grid = true; plane.Board = "D5E3F3"; plane.Fill(62, 60);
            }
            Vector(dt); foreach (var p in large.Concat(strips).Concat(small)) if (zero) p.Visible = false;
            holes.Visible = !zero; frame.Visible = !zero && Solved; area.Visible = tip.Visible = zero; corner.Visible = !zero; side.Visible = zero;
            if (frame.Visible) { double a = w + R, b = X + S, t = 0.12, h = 0.24; frame.Boxes(new[] { (new V3(-t, 0, -t), new V3(a + t, h, 0)), (new V3(-t, 0, b), new V3(a + t, h, b + t)), (new V3(-t, 0, 0), new V3(0, h, b)), (new V3(a, 0, 0), new V3(a + t, h, b)) }); }
            plane.Put(corner, w + R, X + S); plane.Put(side, U, V);
            wide.Visible = deep.Visible = true; inside.Visible = zero; int left = now.B - Strips, over = now.C - Small; stripsLeft.Visible = !zero && left > 0; smallLeft.Visible = !zero && over > 0;
            if (!zero)
            {
                wide.Text = $"`{Bracket(now.P, R).Trim('(', ')')}`"; wide.To((w + R) / 2, 0); wide.Side = 270; deep.Text = $"`{Bracket(1, S).Trim('(', ')')}`"; deep.To(w + R, (X + S) / 2); deep.Side = 0;
                stripsLeft.Text = left == 1 ? "1 left" : $"{left} left"; stripsLeft.To(-1.4, 0); smallLeft.Text = over == 1 ? "1 left" : $"{over} left"; smallLeft.To(-1.4, X + 1.7); smallLeft.Side = 90;
            }
            else
            {
                double value = U * V; area.Points = new[] { (0.0, 0.0), (U, 0.0), (U, V), (0.0, V) }; bool flat = Math.Abs(value) < 1e-9; area.Inside = flat ? null : value > 0 ? "10B981" : "F43F5E"; area.Colour = flat ? "D97706" : "0F172A"; area.Pixels = flat ? 7 : 3; tip.To(U, V);
                wide.Text = $"`{Bracket(now.P, now.R).Trim('(', ')')} = {Num(U)}`"; wide.To(U / 2, 0); wide.Side = V > 0 ? 270 : 90; deep.Text = $"`{Bracket(1, now.S).Trim('(', ')')} = {Num(V)}`"; deep.To(U, V / 2); deep.Side = U >= 0 ? 0 : 180;
                inside.Text = $"`{Num(value)}`"; inside.To(U / 2, V / 2); inside.Visible = !flat && Math.Abs(U) > 1.4 && Math.Abs(V) > 0.9;
            }
        }

        void Vector(double dt)
        {
            double k = 1 - Math.Exp(-9 * dt), X = size.Value;
            for (int i = 0; i < large.Length; i++) { var p = large[i]; p.Visible = i < now.P; p.At = new V3(i * X + X / 2, 0, X / 2); p["Tile"].Scale = new V3(X, 1, X); }
            void Fly(Prop p, ref V3 at, V3 to, bool seen) { double far = (to - at).Length; at = V3.Lerp(at, to, far < 0.01 ? 1 : k); p.Visible = seen; p.At = at + V3.Up * Math.Min(0.9, (to - at).Length * 0.25); }
            for (int i = 0; i < strips.Length; i++) { Fly(strips[i], ref stripAt[i], stripTo[i], i < now.B); strips[i]["Tile"].Scale = new V3(1, 1, X); double t = strips[i].Turn.Y; strips[i].Turn = new V3(0, t + (turnTo[i] - t) * k, 0); }
            for (int i = 0; i < small.Length; i++) Fly(small[i], ref smallAt[i], smallTo[i], i < now.C);
        }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to the floor first."; return null; }
            if (kept.Contains(round)) { Message = "This floor is recorded already."; return null; }
            if (!zero) { Message = Solved ? "The floor is right. Now press Make the area 0, and find the values of `x`." : "Use every tile first. Nothing may be left over or missing."; return null; }
            if (found.Count < Zeros) { Message = found.Count == 0 ? "Find a value of `x` that makes the area exactly 0." : "There is another value of `x` that makes the area 0."; return null; }
            kept.Add(round); Message = round < 2 ? "Recorded. Compare the factors with the values of `x`. Then press Next floor." : "All three floors are done. Go to the questions.";
            return new Cell[] { $"`{now.Sum}`", $"`{now.Factors}`", $"`{Roots(now.Zero1, now.Zero2)}`" };
        }

        // ---- the questions
        Action See(string say, Floor floor, double at) => () => { Lay(floor); zero = true; found.Clear(); x.Set(at); Message = say; };
        void Ask()
        {
            var pairs = new[] { (2, 6), (3, 5), (2, 5), (3, 4), (2, 4) }.Where(q => rounds.All(o => o.B != q.Item1 + q.Item2 || o.C != q.Item1 * q.Item2)).ToArray(); var (a, b) = pairs[Random.Next(pairs.Length)]; var f = new Floor { R = b, S = a };
            Questions.Add(new Question
            {
                Concept = "Factors from the tiles", Marks = 2, Level = 1, Uses = new[] { "r", "s" }, Ask = $"A rectangle uses 1 large tile, {f.B} strips and {f.C} small tiles. Write `{f.Sum}` as a product of two factors.",
                Reply = Reply.Expression(f.Factors, Form.Factors), Slips = { new Slip { Code = "wrong-pair", Typed = () => $"(x + 1)(x + {f.C})", Help = $"Those numbers have the product {f.C}, but what is their sum? You have {f.B} strips." }, new Slip { Code = "sum-not-product", Typed = () => $"(x + 1)(x + {f.B - 1})", Help = $"Those numbers add up to {f.B}, but do they fill the corner with {f.C} small tiles?" } },
                Working = () => new[] { $"Two numbers with the sum {f.B} and the product {f.C}: {a} and {b}", $"`{f.Sum} = {f.Factors}`" },
                Show = () => { Lay(f); Message = $"Here are the tiles. Share the {f.B} strips between the right side and the back."; }, Prove = () => { Lay(f); r.Set(f.R); s.Set(f.S); Message = "Every tile is used. Read the two sides."; }
            });
            Questions.Add(new Question
            {
                Concept = "The product that is zero", Marks = 1, Level = 1, Ask = "`A * B = 0`. What do you know for sure?",
                Options = new[] { "`A = 0` or `B = 0`, or both", "`A = 0` and `B = 0`", "`A = -B`", "`A` and `B` have different signs" }, Why = "A rectangle is flat as soon as one of its sides is 0. The other side can have any length.",
                Slips = { new Slip { Option = 1, Code = "both-zero", Help = "Must both sides be 0 before the rectangle is flat?" } },
                Show = See("Drag the blue grip. What do the sides do when the area is 0?", new Floor { R = 1, S = 4 }, 1), Prove = See("Here only side `A` is 0, and the area is 0.", new Floor { R = 1, S = 4 }, -1)
            });

            var (lo, hi) = new[] { (-6, 2), (-5, 3), (-4, 3), (-5, 2), (-4, 2), (-6, 3), (-2, 3) }[Random.Next(7)]; int sum = lo + hi, product = lo * hi;
            Questions.Add(new Question
            {
                Concept = "Solve by factors", Marks = 3, Level = 2, Ask = $"Solve for `x`: `{Poly("x", 1, -sum, product)} = 0`.",
                Reply = Reply.Values(Roots(lo, hi)), Slips = { new Slip { Code = "sign-of-roots", Typed = () => Roots(-lo, -hi), Help = "Your factors may be right. Which `x` makes each bracket exactly 0?" }, new Slip { Code = "only-one-root", Typed = () => $"x = {hi}", Help = "That value is right. The other factor can also be 0." } },
                Working = () => new[] { $"`{Factor("x", lo)}{Factor("x", hi)} = 0`", $"`{Shift("x", lo)} = 0` or `{Shift("x", hi)} = 0`", $"`{Roots(lo, hi)}`" },
                Prove = See("At this value of `x` the rectangle is flat. Drag the grip to the other value.", new Floor { R = -hi, S = -lo }, hi)
            });

            int k = 2 + Random.Next(4), times = 2 + Random.Next(3); if (k == times) k = 6; string lost = $"{times}x^2 = {times * k}x";
            Questions.Add(new Question
            {
                Concept = "Don't divide by x", Marks = 3, Level = 2, Ask = $"Lerato must solve `{lost}`. She divides both sides by `{times}x` and gets only one answer. Solve the equation correctly.",
                Reply = Reply.Values($"x = 0 or x = {k}"), Slips = { new Slip { Code = "divided-by-x", Typed = () => $"x = {k}", Help = "That is Lerato's answer. Dividing by `x` throws away the case where `x` is 0." }, new Slip { Code = "sign-of-root", Typed = () => $"x = 0 or x = -{k}", Help = "Take everything to one side, and look at the sign in the bracket." } },
                Working = () => new[] { $"`{times}x^2 - {times * k}x = 0`", $"`{times}x(x - {k}) = 0`", $"`x = 0` or `x = {k}`" }
            });

            // (x − u)(x + v) = w, where the wrong way sets each factor equal to w.
            var (u, v, w, r1, r2) = new[] { (1, 2, 10, -4, 3), (2, 1, 10, -3, 4), (3, 2, 14, -4, 5), (2, 3, 14, -5, 4), (3, 1, 12, -3, 5), (1, 3, 12, -5, 3), (4, 1, 14, -3, 6), (1, 4, 14, -6, 3) }[Random.Next(8)];
            Questions.Add(new Question
            {
                Concept = "Find the mistake", Marks = 2, Level = 3, IsSolution = true, Right = 1, Ask = $"Sipho solves `(x - {u})(x + {v}) = {w}`. Which line has the first mistake?",
                Options = new[] { $"`(x - {u})(x + {v}) = {w}`", $"`x - {u} = {w}` or `x + {v} = {w}`", $"`x = {w + u}` or `x = {w - v}`" }, Why = $"Many different sides give an area of {w}, so a side need not be {w}. Only 0 works in this way: a product is 0 only if a factor is 0.",
                Slips = { new Slip { Option = 2, Code = "mistake-later", Help = "This line follows from the one above it. Look earlier." }, new Slip { Option = 0, Code = "mistake-earlier", Help = "This is the question itself. Look at the next line." } },
                Show = See($"Drag the grip until the area is {w}. Is one of the sides equal to {w}?", new Floor { R = -u, S = v }, 0), Prove = See($"The area is {w}, but no side is equal to {w}.", new Floor { R = -u, S = v }, Math.Max(r1, r2) <= 3 ? r2 : r1)
            });
            Questions.Add(new Question
            {
                Concept = "Make one side zero first", Marks = 4, Level = 3, Ask = $"Now solve `(x - {u})(x + {v}) = {w}` correctly.",
                Reply = Reply.Values(Roots(r1, r2)), Slips = { new Slip { Code = "each-factor-w", Typed = () => $"x = {w + u} or x = {w - v}", Help = $"That is Sipho's answer. Multiply out, and subtract {w} on both sides." }, new Slip { Code = "ignored-right-side", Typed = () => $"x = {u} or x = -{v}", Help = $"Those values make the product 0, but it must be {w}." } },
                Working = () => new[] { $"`{Poly("x", 1, v - u, -u * v)} = {w}`", $"`{Poly("x", 1, v - u, -u * v - w)} = 0`", $"`{Factor("x", r1)}{Factor("x", r2)} = 0`", $"`{Roots(r1, r2)}`" }
            });
        }
    }
}
