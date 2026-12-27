using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// x learners share the cost C of a minibus. If N more come along, each one pays D rand less: C/x − C/(x + N) = D. The equation has two values that are
    /// not allowed and two solutions, and only one solution can be a number of learners.
    /// </summary>
    public class ShareTheBus : MathsActivity
    {
        class Trip { public int C, N, D, X; public int Other => -(X + N); public double F(double x) => (double)C / x - (double)C / (x + N); public string Text => $"{C}/x - {C}/(x+{N}) = {D}"; }
        const string First = "1D4ED8", More = "047857", InkA = "7DB4FF", InkB = "4ADE9C"; const int Most = 25;
        static readonly (int x, int n, int d)[] Sets = { (10, 2, 10), (8, 2, 15), (12, 3, 20), (15, 5, 20), (10, 5, 30), (12, 4, 25), (6, 2, 25), (9, 3, 25) };
        Trip[] trips; Trip now; int round; bool guest, secret; readonly HashSet<int> kept = new HashSet<int>(); readonly HashSet<int> true_ = new HashSet<int>(), never = new HashSet<int>();
        LabSlider x; LabChoice view; readonly Prop[] people = new Prop[Most]; Prop bus; Shape ground, barA, barB, saved; readonly Sign[] signs = new Sign[4]; Plane plane; Curve graph; Outline zero, minus, level, here; Spot spot; Name nameZero, nameMinus; Handle grip;

        public override string Id => "share-the-bus";
        public override string Title => "Share the cost of the bus";
        public override string Topic => MathsTopic.Algebra;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Solve an equation with `x` under the line, and find the values of `x` that are not allowed.";
        public override string[] Method => new[]
        {
            "A group of `x` learners shares the cost of a minibus. When more learners join, everybody pays less.",
            "Change `x` until the saving is right. Then the equation is true.",
            "Choose The graph. The equation has a second solution, and two values of `x` that are not allowed. Find all of them.",
            "Record. Do the same for the second trip, and answer the questions."
        };
        public override string Model => "In real life the price for each learner is rounded to cents, and a minibus has a fixed number of seats. Some of the groups here need more than one trip.";
        public override string[] DataSheet => new[] { "You may never divide by 0. First write down which values of `x` make a denominator 0.", "Multiply every term by the lowest common denominator (LCD)." };

        protected override void Build()
        {
            var two = Sets.OrderBy(_ => Random.Next()).Take(2).Select(s => new Trip { X = s.x, N = s.n, D = s.d, C = s.d * s.x * (s.x + s.n) / s.n }).ToArray(); trips = two; now = trips[0]; Scene.Room = "AlgebraYard";
            ground = Scene.Shape("9DB86A"); ground.Boxes(new[] { (new V3(-60, -0.4, -30), new V3(60, 0, 8)) }); bus = Scene.Add("AlgebraTaxi", 0, 0, 5.4); bus.Scale = 5; for (int i = 0; i < Most; i++) people[i] = Scene.Add("AlgebraPupil");
            barA = Scene.Shape("3B73E0"); barB = Scene.Shape("10A06B"); saved = Scene.Shape("F59E0B", 0.55, true); for (int i = 0; i < 4; i++) { signs[i] = Scene.Label("", 0, 0, 0); signs[i].Pixels = 15.5; }
            plane = new Plane(Scene, -24, 21, -90, 130, 1, 0.14, new V3(0, 13, 0)) { StepX = 4, StepY = 20, NameY = "saving (R)" };
            level = plane.Line("D97706", (-24, 0), (21, 0)); level.Dashed = true; zero = plane.Line("DC2626"); minus = plane.Line("DC2626"); zero.Dashed = minus.Dashed = true; graph = plane.Curve(First, v => now.F(v)); graph.Pixels = 4; here = plane.Line("64748B"); here.Pixels = 1.5; spot = plane.Spot("0F172A", 0, 0, " ", 40); nameZero = plane.Name("`x != 0`", 0, 105, 0, "DC2626"); nameMinus = plane.Name("", 0, 105, 180, "DC2626");
            x = Slider("x", "Number of learners, `x`", -24, 20, 1, 5, "", Moved); view = Choice("view", "Look at", new[] { "The learners", "The graph" }, Moved); grip = plane.Grip("grip", "value of x", 0, 0, (a, b) => x.Set(a), 1, "7C3AED");
            Button("next", "Next trip", () => { round = 1; Go(); }, true).Visible = () => !guest && round == 0 && kept.Contains(0); Button("back", "Back to the trip", () => Go(), true).Visible = () => guest;
            Formula = Line; Read("Equation", () => $"`{now.Text}`"); Read("Not allowed", () => guest ? "–" : never.Count == 0 ? "?" : string.Join(" and ", never.OrderByDescending(v => v).Select(v => $"`{v}`")) + (never.Count < 2 ? " and ?" : "")); Read("True at", () => guest ? "–" : true_.Count == 0 ? "?" : string.Join(" and ", true_.OrderByDescending(v => v).Select(v => $"`{v}`")) + (true_.Count < 2 ? " and ?" : ""));
            Table.Columns = new[] { new Column("Equation"), new Column("Not allowed"), new Column("Solutions"), new Column("Learners", "", 0) }; Table.Needed = 2; Table.MaxRows = 2; Go(); Ask();
        }

        int X => (int)x.Value; bool Bad => X == 0 || X == -now.N; static string Rnd(double v) => Num(v, 2);

        string Line()
        {
            if (secret) return $"`{now.Text}`"; if (Bad) return X == 0 ? $"`{now.C}/0`: you can't divide by 0" : $"`{now.C}/({X}+{now.N}) = {now.C}/0`: not allowed";
            double a = (double)now.C / X, b = (double)now.C / (X + now.N); return $"`col({InkA} ; {Rnd(a)}) - {(b < 0 ? "(" : "")}col({InkB} ; {Rnd(b)}){(b < 0 ? ")" : "")} = {Rnd(a - b)}`";
        }

        void Go()
        {
            guest = secret = false; now = trips[round]; true_.Clear(); never.Clear(); if (kept.Contains(round)) { true_.Add(now.X); true_.Add(now.Other); never.Add(0); never.Add(-now.N); } x.Value = now.X == 5 ? 4 : 5; view.Index = 0;
            Message = kept.Contains(round) ? round == 1 ? "Both trips are done. Go to the questions." : "This trip is done. Press Next trip." : $"Trip {round + 1}. A minibus costs R{Num(now.C)}. If {now.N} more learners join the group of `x`, each one pays R{now.D} less. How many learners are in the group?";
        }

        void Moved()
        {
            if (guest) return;
            if (Bad) { never.Add(X); Message = X == 0 ? $"`x = 0` makes the first denominator 0. Nobody can share R{Num(now.C)} among 0 learners. This value is not allowed." : $"`x = {X}` makes `x + {now.N} = 0`. This value is not allowed either."; return; }
            if (X == now.X) { true_.Add(X); Message = $"The saving is R{now.D}. With {X} learners the equation is true." + (true_.Count + never.Count < 4 ? " Now look at the graph for the other special values." : " Record it."); return; }
            if (X == now.Other) { true_.Add(X); Message = $"The equation is true at `x = {X}` too. But a group can't have `{X}` learners." + (true_.Count + never.Count < 4 ? "" : " Record it."); return; }
            Message = X < 0 ? view.Index == 0 ? "There is no group with a negative number of learners. Choose The graph for negative values of `x`." : "Slide to where the graph crosses the orange line, and to the red dashed lines." : $"Each learner saves R{Rnd(now.F(X))}. It must be R{now.D}.";
        }

        protected override void Tick(double dt)
        {
            bool g = view.Index == 1; plane.Axes = plane.Grid = g; plane.Board = g ? "FFFFFF" : null; plane.Numbers = !secret; foreach (var d in new Drawn[] { graph, zero, minus, level }) d.Visible = g; here.Visible = spot.Visible = grip.Visible = g && !secret; nameZero.Visible = nameMinus.Visible = g && !secret; bus.Visible = ground.Visible = !g;
            int many = !g && X > 0 ? X + now.N : 0; for (int i = 0; i < Most; i++)
            {
                var p = people[i]; p.Visible = i < many; if (!p.Visible) continue; bool extra = i >= X; int k = extra ? i - X : i; p.At = extra ? new V3(2.7 + k % 3 * 0.7, 0, 1.3 - k / 3 * 0.75) : new V3(-4.1 + k % 7 * 0.72, 0, 1.7 - k / 7 * 0.8); p["Coat"].Colour = extra ? "10A06B" : "2563EB"; p.Scale = 1.1;
            }
            if (g)
            {
                plane.Fill(84, 60); level.Points = new[] { (-24.0, (double)now.D), (21.0, (double)now.D) }; zero.Points = new[] { (0.0, -90.0), (0.0, 130.0) }; minus.Points = new[] { (-(double)now.N, -90.0), (-(double)now.N, 130.0) }; nameMinus.Text = $"`x != -{now.N}`"; nameMinus.To(-now.N, 105);
                double y = Bad ? 0 : now.F(X); here.Points = Bad ? new (double, double)[0] : new[] { ((double)X, 0.0), (X, Math.Max(-90, Math.Min(130, y))) }; spot.Visible &= !Bad && y > -90 && y < 130; spot.To(X, y); spot.Name.Text = Bad ? " " : $"`({X} ; {Rnd(y)})`"; plane.Put(grip, X, 0); foreach (var s in signs) s.Visible = false; barA.Visible = barB.Visible = saved.Visible = false; return;
            }
            // Two columns of money, as high as one learner's share. The orange part is the saving.
            bool ok = X > 0 && !secret; double top = Math.Max(1, (double)now.C / Math.Max(1, X)), high = 4.3 * Math.Min(1, top / 160), low = high * X / (X + now.N); barA.Visible = barB.Visible = saved.Visible = ok;
            if (ok) { barA.Boxes(new[] { (new V3(-5.5, 0, 2.6), new V3(-4.5, high, 3.6)) }); barB.Boxes(new[] { (new V3(4.6, 0, 2.6), new V3(5.6, low, 3.6)) }); saved.Boxes(new[] { (new V3(4.6, low + 0.03, 2.6), new V3(5.6, high, 3.6)) }); }
            void Put(int i, string t, double px, double py, string c) { signs[i].Text = t; signs[i].At = new V3(px, py, 0.4); signs[i].Colour = c; signs[i].Visible = t != ""; }
            Put(0, ok ? $"R{Rnd(top)} each" : "", -4.8, high + 0.45, First); Put(1, ok ? $"R{Rnd((double)now.C / (X + now.N))} each" : "", 4.9, high + 0.45, More); Put(2, ok ? $"{X}" : X <= 0 && !secret ? $"`{X}` learners?" : "", ok ? -1.9 : 0, ok ? -0.55 : 1.4, First); Put(3, ok ? $"+ {now.N}" : "", 3.4, -0.55, More);
            Scene.Look(0, 2.1, 1, 19.5, 0, 15);
        }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to the trip first."; return null; }
            if (kept.Contains(round)) { Message = "This trip is recorded already."; return null; }
            if (!true_.Contains(now.X)) { Message = $"First find the number of learners for which the saving is R{now.D}."; return null; }
            if (never.Count < 2 || true_.Count < 2) { Message = never.Count < 2 ? "Find the two values of `x` that are not allowed. On the graph there are red dashed lines." : "The equation has another solution. Look on the left side of the graph."; return null; }
            kept.Add(round); Message = round == 0 ? "Recorded. Press Next trip." : "Both trips are done. Go to the questions."; return new Cell[] { $"`{now.Text}`", $"`x = 0` and `x = -{now.N}`", $"`x = {now.X}` or `x = {now.Other}`", now.X };
        }

        // ---- the questions
        Action See(string say, Trip t, int how, int at, bool hide) => () => { guest = true; secret = hide; now = t; view.Index = how; x.Value = at; Message = say; };

        void Ask()
        {
            int a = 1 + Random.Next(5), b; do b = 1 + Random.Next(6); while (b == a); int m1 = 2 + Random.Next(4), m2 = 2 + Random.Next(5);
            Questions.Add(new Question
            {
                Concept = "Values that are not allowed", Marks = 2, Level = 1, Ask = $"For which values of `x` is `{m1}/(x-{a}) + {m2}/(x+{b}) = 1` not defined?", Reply = Reply.Values($"x = -{b} or x = {a}"),
                Slips = { new Slip { Code = "signs", Typed = () => $"x = {b} or x = -{a}", Help = "Which `x` makes each denominator exactly 0?" }, new Slip { Code = "zero-only", Typed = () => "x = 0", Help = $"At `x = 0` the denominators are `-{a}` and {b}. Are they 0?" } },
                Working = () => new[] { $"`x - {a} = 0` gives `x = {a}`", $"`x + {b} = 0` gives `x = -{b}`" }, Show = See("The red dashed lines stand where a denominator is 0. The graph has no point there.", trips[0], 1, 5, false)
            });
            var (r, s) = new[] { (3, 4), (2, 5), (2, 6), (3, 5), (1, 6), (4, 5), (3, 8) }[Random.Next(7)];
            Questions.Add(new Question
            {
                Concept = "Multiply by the LCD", Marks = 3, Level = 2, Ask = $"Solve for `x`: `x + {r * s}/x = {r + s}`.", Reply = Reply.Values($"x = {r} or x = {s}"), Slips = { new Slip { Code = "sign-of-roots", Typed = () => $"x = -{r} or x = -{s}", Help = "Which `x` makes each bracket 0?" } },
                Working = () => new[] { "`x != 0`. Multiply every term by `x`:", $"`x^2 + {r * s} = {r + s}x`", $"`x^2 - {r + s}x + {r * s} = 0`", $"`(x - {r})(x - {s}) = 0`, so `x = {r}` or `x = {s}`" }
            });
            int e = 2 + Random.Next(5);
            Questions.Add(new Question
            {
                Concept = "A solution that must go", Marks = 3, Level = 3, Ask = $"Solve for `x`: `x^2/(x-{e}) = {e * e}/(x-{e})`.", Reply = Reply.Values($"x = -{e}"),
                Slips = { new Slip { Code = "kept-not-allowed", Typed = () => $"x = -{e} or x = {e}", Help = $"Put `x = {e}` into the denominator. What do you get?" }, new Slip { Code = "kept-wrong-one", Typed = () => $"x = {e}", Help = $"At `x = {e}` you divide by 0." } },
                Working = () => new[] { $"`x != {e}`", $"`x^2 = {e * e}`", $"`x = {e}` or `x = -{e}`", $"`x = {e}` is not allowed, so only `x = -{e}`." }
            });
            int c = new[] { 2, 6, 12, 20 }[Random.Next(4)]; int big = (int)Math.Round((1 + Math.Sqrt(1 + 4 * c)) / 2);
            Questions.Add(new Question
            {
                Concept = "Every term", Marks = 2, Level = 2, IsSolution = true, Right = 1, Ask = $"Ayanda solves `{c}/x + 1 = x`. Which line has the first mistake?", Options = new[] { $"`{c}/x + 1 = x`", $"`{c} + 1 = x^2`", $"`x = +-sqrt({c + 1})`" }, Why = $"Every term must be multiplied by `x`, the 1 too: `{c} + x = x^2`. Then `x = {big}` or `x = {1 - big}`.",
                Slips = { new Slip { Option = 2, Code = "mistake-later", Help = "This line follows from the one above it. Look earlier." }, new Slip { Option = 0, Code = "mistake-earlier", Help = "This is the question itself. Look at the next line." } }
            });
            var left = Sets.Where(t => trips.All(o => o.X != t.x || o.N != t.n)).ToArray(); var q = left[Random.Next(left.Length)]; var j = new Trip { X = q.x, N = q.n, D = q.d, C = q.d * q.x * (q.x + q.n) / q.n };
            Questions.Add(new Question
            {
                Concept = "From words to an equation", Marks = 5, Level = 4, Ask = $"A trip costs R{Num(j.C)}. A group shares the cost equally. If {j.N} more learners join, each one pays R{j.D} less. How many learners are in the group now?", Reply = Reply.Values($"x = {j.X}"),
                Slips = { new Slip { Code = "kept-negative", Typed = () => $"x = {j.X} or x = {j.Other}", Help = "Both make the equation true. But can a group have a negative number of learners?" }, new Slip { Code = "larger-group", Typed = () => $"x = {j.X + j.N}", Help = "That is the group after the others joined." } },
                Working = () => new[] { $"`{j.Text}`, with `x > 0`", $"Multiply by `x(x+{j.N})`: `{j.C}(x+{j.N}) - {j.C}x = {j.D}x(x+{j.N})`", $"`{j.C * j.N} = {j.D}x^2 + {j.D * j.N}x`", $"`x^2 + {j.N}x - {j.C * j.N / j.D} = 0`, so `(x - {j.X})(x + {j.X + j.N}) = 0`", $"`x = {j.X}`. The other root, `{j.Other}`, is not a number of learners." },
                Show = See("The blue group is `x`, and the green learners join. What does one learner pay before and after?", j, 0, 4, true), Prove = See($"With {j.X} learners each one saves R{j.D}.", j, 0, j.X, false)
            });
        }
    }
}
