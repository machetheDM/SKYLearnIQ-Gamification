using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A balance that weighs the two sides of √(ax + b) = ±x + c. A positive number is that many weights, and a negative one is that many
    /// balloons that pull up. When both sides are squared, the balance can't see a minus sign any more: it is level at a value of x that is no solution.
    /// </summary>
    public class SquaringTrap : MathsActivity
    {
        /// <summary>√(Ax + B) = Sx + C, with the two candidates after squaring, the smaller one first.</summary>
        class Pair
        {
            public int A, B, S, C, X1, X2; public Pair(int a, int b, int s, int c, int x1, int x2) { A = a; B = b; S = s; C = c; X1 = x1; X2 = x2; }
            public string In => A < 0 ? Sum((B, ""), (A, "x")) : Poly("x", A, B); public string Right => S == 1 ? Poly("x", 1, C) : $"{C} - x"; public string Text => $"sqrt({In}) = {Right}";
            public double L(double x) => Math.Sqrt(A * x + B); public double R(double x) => S * x + C; public bool True(double x) => A * x + B >= 0 && Math.Abs(L(x) - R(x)) < 1e-9;
            public int Keep => True(X1) ? True(X2) ? 2 : 0 : 1; public string Answer => Keep == 2 ? $"x = {X1} or x = {X2}" : $"x = {(Keep == 0 ? X1 : X2)}";
            public string Standard => Poly("x", 1, 2 * S * C - A, C * C - B);
        }
        static readonly Pair[] Smaller = { new Pair(1, 6, 1, 0, -2, 3), new Pair(1, 5, 1, -1, -1, 4), new Pair(2, 3, 1, 0, -1, 3), new Pair(-1, 3, 1, 3, -6, -1), new Pair(-3, 1, 1, 1, -5, 0), new Pair(1, 3, 1, -3, 1, 6), new Pair(1, 7, 1, 1, -3, 2) };
        static readonly Pair[] Larger = { new Pair(1, 3, -1, 3, 1, 6), new Pair(1, 5, -1, 1, -1, 4), new Pair(2, 1, -1, 1, 0, 4) }, Both = { new Pair(3, -2, 1, 0, 1, 2), new Pair(4, -3, 1, 0, 1, 3), new Pair(5, -4, 1, 0, 1, 4), new Pair(3, 1, 1, 1, 0, 1), new Pair(4, 1, 1, 1, 0, 2) };
        const string Left = "047857", Rite = "1D4ED8", InkL = "4ADE9C", InkR = "7DB4FF"; const double Unit = 0.7, Block = 0.46;
        Pair[] pairs; Pair now; int round; bool guest, secret; readonly HashSet<int> kept = new HashSet<int>(); readonly HashSet<double> squared = new HashSet<double>(), plain = new HashSet<double>();
        LabSlider x; LabChoice view, keep; Prop balance, panL, panR; readonly Prop[] balloons = new Prop[9]; Shape stackL, stackR, rail; Sign signL, signR, big; readonly Sign[] marks = new Sign[13]; Handle slide, dot; Plane plane; Curve root, mirror, line; Outline here; Spot atL, atR; double tilt; string drawn = "";

        public override string Id => "squaring-trap";
        public override string Title => "Weights and balloons";
        public override string Topic => MathsTopic.Algebra;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Solve equations with a surd on a balance. Find out why squaring both sides can give an answer that is wrong.";
        public override string[] Method => new[]
        {
            "The left pan holds the value of the left side of the equation, and the right pan the right side. A weight is `+1` and a balloon is `-1`.",
            "Choose Both sides squared. Slide `x` and find the two values where the balance is level.",
            "Go back to Both sides, and test these two values. Is the balance still level?",
            "Say which values you keep, and record. The graphs show the same story in another way."
        };
        public override string Model => "On this balance one balloon lifts exactly as much as one weight pulls down. Part of a weight stands for a fraction.";
        public override string[] DataSheet => new[] { "`sqrt(a)` is never negative.", "`(x + c)^2 = x^2 + 2cx + c^2`", "Always test your answers in the first equation." };

        protected override void Build()
        {
            var later = new[] { Larger[Random.Next(Larger.Length)], Both[Random.Next(Both.Length)] }.OrderBy(_ => Random.Next()).ToArray(); pairs = new[] { Smaller[Random.Next(Smaller.Length)], later[0], later[1] }; now = pairs[0];
            Scene.Room = "AlgebraHall"; balance = Scene.Add("AlgebraBalance"); panL = Scene.Add("AlgebraPan", -3, 2.2, 0); panR = Scene.Add("AlgebraPan", 3, 2.2, 0); for (int i = 0; i < balloons.Length; i++) balloons[i] = Scene.Add("AlgebraBalloon");
            stackL = Scene.Shape("10A06B"); stackR = Scene.Shape("3B73E0"); rail = Scene.Shape("475569"); rail.Boxes(new[] { (new V3(-6.3 * Unit, 0.02, -2.55), new V3(6.3 * Unit, 0.12, -2.45)) }.Concat(Enumerable.Range(-6, 13).Select(i => (new V3(i * Unit - 0.025, 0.12, -2.55), new V3(i * Unit + 0.025, 0.26, -2.45)))));
            signL = Scene.Label("", 0, 0, 0, 0.2, Left); signR = Scene.Label("", 0, 0, 0, 0.2, Rite); big = Scene.Label("", 0, 0, 0); signL.Pixels = signR.Pixels = 16; big.Pixels = 17; for (int i = 0; i < 13; i++) { marks[i] = Scene.Label(Num(i - 6).Replace("-", "−"), (i - 6) * Unit, -0.32, -2.5); marks[i].Card = false; marks[i].Pixels = 13; }
            slide = Scene.Handle("slide", "value of x", new V3(0, 0.3, -2.5), at => x.Set(at.X / Unit), "D97706");

            plane = new Plane(Scene, -6.5, 7, -4.5, 6, 1, 1, new V3(0, 5, 0)) { StepX = 1, StepY = 1 }; mirror = plane.Curve("94A3B8", v => -now.L(v)); mirror.Dashed = true; root = plane.Curve(Left, v => now.L(v)); line = plane.Curve(Rite, v => now.R(v)); root.Pixels = line.Pixels = 4; here = plane.Line("D97706"); here.Dashed = true; atL = plane.Spot(Left, 0, 0, "", 45); atR = plane.Spot(Rite, 0, 0, "", 45);
            dot = plane.Grip("dot", "value of x", 0, 0, (a, b) => x.Set(a), 0.5, "D97706");

            view = Choice("view", "Weigh", new[] { "Both sides", "Both sides squared", "Show the graphs" }, Moved); x = Slider("x", "Value of `x`", -6, 6, 0.5, 0, "", Moved); keep = Choice("keep", "Which values are solutions?", new[] { "Only the smaller one", "Only the larger one", "Both of them" }); keep.Visible = () => !guest;
            Button("next", "Next equation", () => { round = Math.Min(2, round + 1); Go(); }, true).Visible = () => !guest && round < 2 && kept.Contains(round); Button("back", "Back to the balance", () => Go(), true).Visible = () => guest;
            Formula = Line; Read("Equation", () => $"`{now.Text}`"); Read("Level after squaring", () => guest ? "–" : squared.Count == 0 ? "`x = ?`" : "`x = " + string.Join("` and `", squared.OrderBy(v => v).Select(v => Num(v))) + "`" + (squared.Count < 2 ? " and ?" : ""));
            Table.Columns = new[] { new Column("Equation"), new Column("After squaring"), new Column("Solution") }; Go(); Ask();
        }

        double X => x.Value; bool Real => now.A * X + now.B >= 0; bool Sq => view.Index == 1; double Lv => Sq ? now.A * X + now.B : now.L(X); double Rv => Sq ? now.R(X) * now.R(X) : now.R(X); bool Level => Real && Math.Abs(Lv - Rv) < 1e-9;
        static string N(double v) => Num(v, 2);

        string Line()
        {
            if (secret) return $"`{now.Text}`"; string inside = N(now.A * X + now.B); if (!Real) return $"`sqrt({inside})` is not real";
            return Sq ? $"`col({InkL} ; {N(Lv)}) {(Level ? "=" : "!=")} (col({InkR} ; {N(now.R(X))}))^2 = {N(Rv)}`" : $"`sqrt({inside}) = col({InkL} ; {N(Lv)}) {(Level ? "=" : "!=")} col({InkR} ; {N(Rv)})`";
        }

        void Go()
        {
            guest = secret = false; now = pairs[round]; bool done = kept.Contains(round); squared.Clear(); plain.Clear(); if (done) { squared.Add(now.X1); squared.Add(now.X2); } view.Index = done ? 0 : 1; keep.Index = done ? now.Keep : now.Keep == 1 ? 2 : 1; x.Value = done ? now.Keep == 1 ? now.X2 : now.X1 : now.X1 < 1 && now.X2 > 1 ? 1 : 2; if (x.Value == now.X1 || x.Value == now.X2) x.Value += 0.5;
            if (done && x.Value % 1 != 0) x.Value = now.Keep == 1 ? now.X2 : now.X1; Message = done ? round == 2 ? "All three equations are done. Go to the questions." : "This equation is done. Press Next equation." : $"Solve `{now.Text}`. Both sides are squared now. Slide `x`, and find the two places where the balance is level.";
        }

        void Moved()
        {
            if (guest) return; if (view.Index == 2) { Message = "The equation is true where the green and the blue graph meet. The dashed graph is `y = -sqrt(…)`. Squaring adds the points where the line meets it."; return; }
            if (!Real) { Message = $"At `x = {N(X)}` the number under the root is negative. The left side is not real."; return; }
            bool candidate = Math.Abs(now.A * X + now.B - now.R(X) * now.R(X)) < 1e-9;
            if (Sq) { if (candidate) { squared.Add(X); Message = squared.Count < 2 ? $"Level at `x = {N(X)}`. There is one more place." : "Level. You have both values. Now choose Both sides, and test each of them."; } else Message = "Not level yet. Keep on sliding `x`."; return; }
            if (!candidate) { Message = Lv > Rv ? "The left side is larger." : "The right side is larger."; return; }
            plain.Add(X); Message = Level ? $"Level at `x = {N(X)}` without squares too. This is a real solution." : $"Not level at `x = {N(X)}`! The left side is {N(Lv)} and the right side is {N(Rv)}. Their squares are equal, but they are not.";
        }

        protected override void Tick(double dt)
        {
            bool graph = view.Index == 2; foreach (var p in new[] { balance, panL, panR }) p.Visible = !graph; stackL.Visible = stackR.Visible = rail.Visible = signL.Visible = signR.Visible = big.Visible = slide.Visible = !graph; foreach (var m in marks) m.Visible = !graph;
            plane.Axes = plane.Grid = graph; plane.Numbers = !secret; plane.Board = graph ? "FFFFFF" : null; root.Visible = line.Visible = mirror.Visible = graph; here.Visible = atL.Visible = atR.Visible = dot.Visible = graph && !secret; if (atL.Name != null) atL.Name.Visible = false;
            double want = Real ? 13 * Math.Tanh((Lv - Rv) * 0.7) : -13; tilt += (want - tilt) * (dt == 0 ? 1 : 1 - Math.Exp(-7 * dt)); balance["Beam"].Turn = new V3(0, 0, tilt); double c = Math.Cos(tilt * Math.PI / 180) * 3, s = Math.Sin(tilt * Math.PI / 180) * 3; panL.At = new V3(-c, 2.2 - s, 0); panR.At = new V3(c, 2.2 + s, 0);
            if (graph) { plane.Fill(62, 58); here.Points = new[] { (X, plane.Y0), (X, plane.Y1) }; plane.Put(dot, X, 0); atL.Visible &= Real; atL.To(X, Real ? now.L(X) : 0); atR.To(X, now.R(X)); foreach (var b in balloons) b.Visible = false; return; }
            Scene.Look(0, 2.2, 0, 16.6, 0, 9); Scene.LowPitch = 2; slide.At = new V3(X * Unit, 0.32, -2.5);
            string key = $"{(Real ? Lv : 0):0.###} {Rv:0.###}"; if (key != drawn) { drawn = key; stackL.Boxes(Pile(Real ? Lv : 0)); stackR.Boxes(Pile(Math.Max(0, Rv))); }
            stackL.At = panL.At + new V3(0, 0.62, 0); stackR.At = panR.At + new V3(0, 0.62, 0);
            double up = Math.Max(0, -Rv); int n = (int)Math.Ceiling(up - 1e-9); for (int i = 0; i < balloons.Length; i++)
            {
                var b = balloons[i]; b.Visible = i < n; if (!b.Visible) continue; b.Scale = 0.8; double size = Math.Min(1, up - i), side = i - (n - 1) / 2.0; b.At = panR.At + new V3(side * 0.28, 0.6, 0.1 * (i % 2)); b.Turn = new V3(0, 0, -side * (n > 4 ? 11 : 15)); b["Balloon"].Scale = V3.One * Math.Pow(size, 1 / 3.0);
            }
            signL.Text = Real ? secret ? "?" : $"`{N(Lv)}`" : "not real"; signR.Text = secret ? "?" : $"`{N(Rv)}`"; signL.At = panL.At + new V3(0, -0.45, -1.2); signR.At = panR.At + new V3(0, -0.45, -1.2);
            big.Text = Level && !secret ? "level" : ""; big.Colour = "047857"; big.Visible = big.Text != ""; big.At = new V3(0, 3.0, -0.4);
        }

        /// <summary>So many blocks on a pan, in layers of 9 at most. The last block is a part when the number is not whole.</summary>
        static IEnumerable<(V3, V3)> Pile(double v)
        {
            int n = (int)Math.Ceiling(v - 1e-9), across = n > 8 ? 3 : 2, layer = across * across;
            for (int i = 0; i < n; i++) { double x0 = (i % across - across / 2.0) * Block, z0 = (i % layer / across - across / 2.0) * Block, y0 = i / layer * Block, high = Block * Math.Min(1, v - i); yield return (new V3(x0 + 0.02, y0, z0 + 0.02), new V3(x0 + Block - 0.02, y0 + high - 0.02 * Math.Min(1, v - i), z0 + Block - 0.02)); }
        }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to the balance first."; return null; }
            if (kept.Contains(round)) { Message = "This equation is recorded already."; return null; }
            if (squared.Count < 2) { Message = "First choose Both sides squared, and find the two places where the balance is level."; return null; }
            if (plain.Count < 2) { Message = $"Now choose Both sides, and test `x = {now.X1}` and `x = {now.X2}`."; return null; }
            if (keep.Index != now.Keep) { Message = "Think about your two tests again. A solution must balance the sides without squares."; return null; }
            kept.Add(round); Message = round < 2 ? "Recorded. Press Next equation." : "All three equations are done. Go to the questions."; return new Cell[] { $"`{now.Text}`", $"`x = {now.X1}` or `x = {now.X2}`", $"`{now.Answer}`".Replace(" or ", "` or `") };
        }

        // ---- the questions
        Action See(string say, Pair p, int how, double at, bool hide) => () => { guest = true; secret = hide; now = p; view.Index = how; x.Value = Math.Max(-6, Math.Min(6, at)); Message = say; };

        void Ask()
        {
            var some = Smaller.Concat(Larger).Where(p => !pairs.Contains(p) && p.C != 0).OrderBy(_ => Random.Next()).ToArray(); Pair one = some[0], two = some.First(p => p != one && p.S == 1 && p.A == 1); int bad = one.Keep == 0 ? one.X2 : one.X1, good = one.Keep == 0 ? one.X1 : one.X2;
            string Factors(Pair p) => p.X1 == 0 ? $"x{Factor("x", p.X2)}" : p.X2 == 0 ? $"x{Factor("x", p.X1)}" : Factor("x", p.X1) + Factor("x", p.X2);
            // The same equation, but the root does not stand alone yet.
            string mixed = one.S == 1 ? $"sqrt({one.In}) - x = {one.C}" : $"sqrt({one.In}) + x = {one.C}";
            Questions.Add(new Question
            {
                Concept = "Equation with a surd", Marks = 4, Level = 3, Ask = $"Solve for `x`: `{mixed}`.", Reply = Reply.Values(one.Answer),
                Slips = { new Slip { Code = "kept-both", Typed = () => $"x = {one.X1} or x = {one.X2}", Help = "You did the algebra well. Now test both values in the first equation." }, new Slip { Code = "kept-the-wrong-one", Typed = () => $"x = {bad}", Help = "Test this value. Which side becomes negative?" } },
                Working = () => new[] { $"`{one.Text}`", $"`{one.In} = ({one.Right})^2`", $"`{one.Standard} = 0`", $"`{Factors(one)} = 0`, so `x = {one.X1}` or `x = {one.X2}`", $"Test: at `x = {bad}` the left side is {N(one.L(bad))}, but `{one.Right}` is `{N(one.R(bad))}`. So only `x = {good}`." },
                Show = See("This is a sketch of the two sides of the equation, with the root alone on one side. How many times do the two full graphs meet?", one, 2, 0, true), Prove = See("The full graphs meet once. The other value lies on the dashed graph, so it is no solution.", one, 2, good, false)
            });
            Questions.Add(new Question
            {
                Concept = "Why we test", Marks = 1, Level = 1, Ask = "Why must you test your answers after you have squared both sides?", Options = new[] { "Two numbers with different signs can have the same square", "Squaring makes both sides larger", "A calculator rounds the square root", "The square root of `x` is always irrational" },
                Why = "`3^2 = (-3)^2`. So after squaring, the equation is also true where the two sides are `3` and `-3`.",
                Show = See("The sides are squared here, and the balance is level. Now choose Both sides. What do you see?", pairs[0], 1, pairs[0].X1, false)
            });
            int c = Math.Abs(two.C); string wrong = $"x^2 {(two.C < 0 ? "-" : "+")} {c * c}"; if (two.C < 0 && Random.Next(2) == 0) wrong = $"x^2 + {c * c}";
            Questions.Add(new Question
            {
                Concept = "Square a bracket", Marks = 2, Level = 2, IsSolution = true, Right = 1, Ask = $"Thandi solves `{two.Text}`. Which line has the first mistake?", Options = new[] { $"`{two.Text}`", $"`{two.In} = {wrong}`", $"`{two.In} - ({wrong}) = 0`" },
                Why = $"The whole right side must be squared: `({two.Right})^2 = {Poly("x", 1, 2 * two.C, c * c)}`. The middle term is missing.", Slips = { new Slip { Option = 2, Code = "mistake-later", Help = "This line follows from the one above it. Look earlier." }, new Slip { Option = 0, Code = "mistake-earlier", Help = "This is the question itself. Look at the next line." } }
            });
            int gx = two.Keep == 0 ? two.X1 : two.X2, bx = two.Keep == 0 ? two.X2 : two.X1;
            Questions.Add(new Question
            {
                Concept = "The steps in order", Marks = 3, Level = 2, Ask = $"Solve `{two.Text}` correctly. Put the lines in the right order, and leave out a line that is wrong.",
                Steps = new Steps { Lines = new[] { $"`{two.In} = ({two.Right})^2`", $"`{two.In} = {Poly("x", 1, 2 * two.C, c * c)}`", $"`{two.Standard} = 0`", $"`{Factors(two)} = 0`", $"`x = {two.X1}` or `x = {two.X2}`", $"Test both: only `x = {gx}` is a solution." }, Extra = new[] { $"Test both: only `x = {bx}` is a solution." } },
                Why = $"At `x = {bx}` the left side is {N(two.L(bx))} and the right side is `{N(two.R(bx))}`.", Show = See("Weigh both sides. Slide `x` to the values that you find.", two, 0, 0.5, true), Prove = See($"Level at `x = {gx}`.", two, 0, gx, false)
            });
            var (p1, p2) = new[] { (1, 3), (2, 3), (1, 4), (2, 5), (1, 5), (3, 5), (2, 4) }[Random.Next(7)];
            Questions.Add(new Question
            {
                Concept = "A hidden quadratic equation", Marks = 3, Level = 3, Ask = $"Solve for `x`: `x - {p1 + p2}sqrt(x) + {p1 * p2} = 0`.", Reply = Reply.Values($"x = {p1 * p1} or x = {p2 * p2}"),
                Slips = { new Slip { Code = "stopped-at-k", Typed = () => $"x = {p1} or x = {p2}", Help = "Those are the values of `sqrt(x)`. What is `x`?" } },
                Working = () => new[] { "Let `k = sqrt(x)`. Then `x = k^2`.", $"`k^2 - {p1 + p2}k + {p1 * p2} = 0`", $"`(k - {p1})(k - {p2}) = 0`", $"`sqrt(x) = {p1}` or `sqrt(x) = {p2}`", $"`x = {p1 * p1}` or `x = {p2 * p2}`. Both are true when you test them." }
            });
            int b0 = 2 + Random.Next(6), k0 = 2 + Random.Next(3);
            Questions.Add(new Question
            {
                Concept = "A root is never negative", Marks = 1, Level = 2, Ask = $"How many solutions does `sqrt(x + {b0}) = -{k0}` have?", Options = new[] { "None", "One", "Two" }, KeepOrder = true, Why = $"A square root is never negative, so it can't be `-{k0}`. Squaring gives `x = {k0 * k0 - b0}`, but that value fails the test.",
                Slips = { new Slip { Option = 1, Code = "did-not-test", Help = "You found that value after squaring. Did you test it?" } }
            });
        }
    }
}
