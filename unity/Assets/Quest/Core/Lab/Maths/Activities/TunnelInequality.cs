using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Three places where a parabola must be higher or lower than something: a hill and a railway, a cable and a giraffe, a rope with flags and a girl's hand.
    /// The learner colours the x-axis where it is true, and a walker tests every place. Heights are drawn at 0,6 of their size.
    /// </summary>
    public class TunnelInequality : MathsActivity
    {
        /// <summary>f(x) = a(x − r)(x − s) + h, compared with h. What is 0 for the train, 1 for the giraffe, 2 for the girl and 3 for a sketch.</summary>
        class Job
        {
            public double A = 1, H; public int R, S, What = 3; public string Op = ">"; public double F(double x) => A * (x - R) * (x - S) + H;
            public bool True(double x) { double v = F(x) - H; if (Math.Abs(v) < 1e-9) return Op == "<=" || Op == ">="; return Op[0] == '>' ? v > 0 : v < 0; }
            public bool Between => A > 0 == (Op[0] == '<'); public bool Closed => Op.Length == 2;
            public string Text => $"{Quadratic(A, -A * (R + S), A * R * S + H)} {Op} {Num(H)}";
        }
        const string Good = "10B981", Bad = "DC2626"; const double Tall = 0.6, End = 7, Front = -0.85;
        Job[] jobs; Job now; int round; bool guest, blind, painting = true, running, passed; double at = -End; readonly HashSet<int> kept = new HashSet<int>();
        LabSlider p, q; LabChoice part, ends; Plane plane; Curve graph; Outline line, one, two, stemP, stemQ; Spot spotP, spotQ; Handle gripP, gripQ; Name height, verdict; Prop train, giraffe, girl; Shape hill, skin, rail, bore, flagsA, flagsB; double step;

        public override string Id => "tunnel-inequality";
        public override string Title => "The tunnel and the giraffe";
        public override string Topic => MathsTopic.Algebra;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Colour the places on the `x`-axis where a quadratic inequality is true, and test your answer with a train, a giraffe and a girl.";
        public override string[] Method => new[]
        {
            "Read what must be true. First find the two values of `x` where both sides are equal. Work on paper.",
            "Drag the two grips under the `x`-axis to those values.",
            "Choose what is coloured: between the points, or outside them. Choose if the end points belong.",
            "Press Test it. If your answer is wrong, the test stops at a place that shows why.",
            "Record each answer. Answer the questions after three places."
        };
        public override string Model => "The heights are drawn a little smaller than the distances. A real hill is not an exact parabola, and a real cable hangs in a slightly different curve.";
        public override string[] DataSheet => new[] { "`(-1 ; 4]` means `-1 < x <= 4`.", "A round bracket or an open point: the end does not belong. A square bracket or a full point: the end belongs." };

        protected override void Build()
        {
            MakeJobs(); now = jobs[0]; Scene.Room = "AlgebraVeld";
            hill = Scene.Shape("A98253"); skin = Scene.Shape("8FA04B"); rail = Scene.Shape("8B949E"); bore = Scene.Shape("1F2937", 1, true); flagsA = Scene.Shape("DC2626", 1, true); flagsB = Scene.Shape("F5B81C", 1, true);
            train = Scene.Add("AlgebraTrain"); giraffe = Scene.Add("AlgebraGiraffe"); girl = Scene.Add("AlgebraGirl"); giraffe.Scale = 5 * Tall; girl.Scale = 2 * Tall;
            plane = new Plane(Scene, -End, End, -2.5, 9, 1, Tall, new V3(0, 0, -1.2)) { StepX = 1, StepY = 1 };
            graph = plane.Curve("7C2D12", x => now.F(x)); graph.Pixels = 5; line = plane.Line("1D4ED8", (-End, 0), (End, 0)); line.Dashed = true; one = plane.Line(Good); two = plane.Line(Good); one.Pixels = two.Pixels = 10;
            stemP = plane.Line("334155"); stemQ = plane.Line("334155"); stemP.Pixels = stemQ.Pixels = 2; spotP = plane.Spot("047857", 0, 0); spotQ = plane.Spot("047857", 0, 0); spotP.Pixels = spotQ.Pixels = 7.5; height = plane.Name("", 0, 0, 90, "1D4ED8"); verdict = plane.Name("", 0, 0, 90);

            p = Slider("p", "Left point", -6, 5.5, 0.5, -2, "", Changed); q = Slider("q", "Right point", -5.5, 6, 0.5, 1, "", Changed);
            part = Choice("part", "Colour", new[] { "Between the points", "Outside the points" }, Changed); ends = Choice("ends", "The two end points", new[] { "Open: they don't belong", "Full: they belong" }, Changed);
            foreach (var c in new LabControl[] { p, q, part, ends }) c.Visible = () => painting;
            Button("test", "Test it", Test, true).Visible = () => !guest && !passed; Button("next", "Next place", () => { round = Math.Min(2, round + 1); Go(); }, true).Visible = () => !guest && round < 2 && kept.Contains(round); Button("back", "Back to the test", () => Go(), true).Visible = () => guest;
            gripP = plane.Grip("gripP", "left point", 0, 0, (x, y) => p.Set(x), 0.5, "047857"); gripQ = plane.Grip("gripQ", "right point", 0, 0, (x, y) => q.Set(x), 0.5, "047857");
            Formula = () => painting || !blind ? Words(p.Value, q.Value, part.Index == 0, ends.Index == 1) : "`x` ?";
            Read("Where is this true?", () => $"`{shown ?? now.Text}`"); Read("Interval", () => painting || !blind ? Bracketed(p.Value, q.Value, part.Index == 0, ends.Index == 1) : "?");
            Table.Columns = new[] { new Column("Inequality"), new Column("True for"), new Column("Interval") }; Go(); Ask();
        }
        string shown;

        void MakeJobs()
        {
            var (w, h) = new[] { (4, 3), (5, 2), (4, 2) }[Random.Next(3)]; int r; do r = -Random.Next(1, 5); while (2 * r + w == 0 || r + w > 5); var dig = new Job { A = -1, H = h, R = r, S = r + w, What = 0 };
            int u, v; do { u = new[] { 3, 4, 5, 6 }[Random.Next(4)]; v = -Random.Next(0, 7); } while (2 * v + u == 0 || Math.Abs(2 * v + u) > 4 || v * (v + u) % 2 != 0); var safe = new Job { A = 0.5, H = 5, R = v, S = v + u, What = 1 };
            int k = 2 + Random.Next(2), m; do m = -Random.Next(0, 5); while (2 * m + k == 0 || m == v || m * (m + k) % 2 != 0); var reach = new Job { A = 0.5, H = 2, R = m, S = m + k, What = 2, Op = "<=" };
            jobs = new[] { dig, safe, reach };
        }

        /// <summary>The coloured part as an inequality, and as intervals.</summary>
        static string Words(double p, double q, bool between, bool full) { string s = full ? "<=" : "<"; return between ? $"`{Num(p)} {s} x {s} {Num(q)}`" : $"`x {s} {Num(p)}` or `x {(full ? ">=" : ">")} {Num(q)}`"; }
        static string Bracketed(double p, double q, bool between, bool full) => between ? $"`{(full ? "[" : "(")}{Num(p)} ; {Num(q)}{(full ? "]" : ")")}`" : $"`(-oo ; {Num(p)}{(full ? "]" : ")")} ∪ {(full ? "[" : "(")}{Num(q)} ; oo)`";
        static string Answer(Job j) => Words(j.R, j.S, j.Between, j.Closed).Replace("`", "");
        bool Painted(double x) { bool end = Math.Abs(x - p.Value) < 1e-9 || Math.Abs(x - q.Value) < 1e-9; return end ? ends.Index == 1 : (x > p.Value && x < q.Value) == (part.Index == 0); }

        void Go()
        {
            guest = blind = running = false; painting = true; shown = null; now = jobs[round]; at = -End; passed = kept.Contains(round);
            if (passed) Paint(now); else { p.Value = -2; q.Value = 1; part.Index = ends.Index = 0; if (now.R == -2 && now.S == 1) q.Value = 2; }
            Message = passed ? round == 2 ? "All three places are done. Go to the questions." : "This place is done. Press Next place." : now.What == 0 ? $"A straight railway must go through the hill at the height {Num(now.H)}. Colour the places where the hill is higher than the railway. There we must dig a tunnel." : now.What == 1 ? "A giraffe of 5 m walks under a cable. Colour the places where the cable is higher than 5 m. There it is safe. Tip: multiply both sides by 2 before you solve." : "Zanele wants to take down the flags. She can reach 2 m. Colour the places where the rope is at most 2 m high.";
        }
        void Paint(Job j) { p.Value = j.R; q.Value = j.S; part.Index = j.Between ? 0 : 1; ends.Index = j.Closed ? 1 : 0; }

        void Changed() { if (p.Value >= q.Value) { if (p.Value + 0.5 <= q.Max) q.Value = p.Value + 0.5; else p.Value = q.Value - 0.5; } if (guest) return; running = false; passed = false; at = -End; if (!kept.Contains(round)) Message = "Test your answer when you are ready."; }
        void Test() { running = true; passed = false; at = -End; Message = "Testing every place from left to right…"; }

        /// <summary>What goes wrong at a place where the colour and the truth differ.</summary>
        string Wrong(double x)
        {
            string h = Num(now.F(x), 3), where = $"`x = {Num(x)}`", limit = Num(now.H); bool same = Math.Abs(now.F(x) - now.H) < 1e-9, painted = Painted(x);
            if (same) return now.Closed ? $"At {where} the height is exactly {h}, and `{h} <= {limit}` is true. So this end point belongs." : $"At {where} the height is exactly {h}, and `{h} > {limit}` is not true. So this end point does not belong.";
            if (now.What == 0) return painted ? $"At {where} the hill is only {h} high, lower than the railway. There is no rock here to dig in." : $"The train hits rock at {where}! The hill is {h} high there, and `{h} > {limit}`. It needs a tunnel here.";
            if (now.What == 1) return painted ? $"Stop! At {where} the cable is only {h} m high, and `{h} > 5` is not true. It is not safe there." : $"At {where} the cable is {h} m high, so the giraffe is safe. Colour this place too.";
            return painted ? $"At {where} the rope is {h} m high. Zanele can't reach it, because `{h} <= 2` is not true." : $"At {where} the rope is {h} m high, and she can reach it. Colour this place too.";
        }

        protected override void Tick(double dt)
        {
            if (running)
            {
                double next = Math.Min(End, at + dt * 2.6); step += dt;
                for (int k = (int)Math.Ceiling(at * 4 - 1e-9); k <= next * 4 + 1e-9 && running; k++) if (Math.Abs(k) < End * 4 && Painted(k / 4.0) != now.True(k / 4.0) && (Painted(k / 4.0) || now.F(k / 4.0) < 9.5))        // not at a place high above the picture
                        { next = k / 4.0; running = false; Message = Wrong(next); }
                at = next; if (running && at >= End) { running = false; passed = true; Message = "Every place is right. Record your answer."; }
            }
            Draw();
        }

        string drawn = "";
        void Draw()
        {
            bool sketch = now.What == 3; plane.Numbers = !blind; plane.TextY = sketch ? (Func<double, string>)(_ => "") : v => Num(v).Replace("-", "−"); plane.BoardAlpha = sketch ? 0.93 : 0.22; plane.Window(-End, End, sketch ? -4.5 : -2.5, sketch ? 7 : 9); plane.Fill(62, 60); Scene.Pitch = sketch ? 0 : 6;
            graph.F = sketch ? (x => (now.F(x) - now.H) * 4 / Math.Pow((now.S - now.R) / 2.0, 2) / Math.Abs(now.A)) : (Func<double, double>)now.F; graph.Visible = !onlyLine; graph.Pixels = now.What == 0 || sketch ? 4 : 6; graph.Colour = now.What == 0 ? "5B3A1A" : now.What == 1 ? "0F172A" : "7C2D12";
            line.Visible = height.Visible = !sketch; line.Points = new[] { (-End, now.H), (End, now.H) }; height.Text = now.What == 0 ? $"railway: {Num(now.H)}" : now.What == 1 ? "giraffe: 5 m" : "her hand: 2 m"; height.To(5.6, now.H);
            bool see = painting || !blind; double y = -1.6; one.Visible = see; two.Visible = see && part.Index == 1; spotP.Visible = spotQ.Visible = see; stemP.Visible = stemQ.Visible = gripP.Visible = gripQ.Visible = painting && see;
            one.Points = part.Index == 0 ? new[] { (p.Value, 0.0), (q.Value, 0.0) } : new[] { (-End, 0.0), (p.Value, 0.0) }; two.Points = new[] { (q.Value, 0.0), (End, 0.0) };
            spotP.To(p.Value, 0); spotQ.To(q.Value, 0); spotP.Open = spotQ.Open = ends.Index == 0; stemP.Points = new[] { (p.Value, 0.0), (p.Value, y) }; stemQ.Points = new[] { (q.Value, 0.0), (q.Value, y) }; plane.Put(gripP, p.Value, y); plane.Put(gripQ, q.Value, y);

            // ---- the place itself
            hill.Visible = skin.Visible = rail.Visible = train.Visible = now.What == 0; bore.Visible = now.What == 0 && part.Index == 0; giraffe.Visible = now.What == 1; girl.Visible = flagsA.Visible = flagsB.Visible = now.What == 2;
            string key = $"{now.What}{now.R}{now.S}{now.H}{p.Value}{q.Value}{part.Index}"; if (key != drawn) { drawn = key; Make(); }
            double sway = running ? Math.Sin(step * 9) * 16 : 0, level = now.H * Tall;
            train.At = new V3(at, level, Front + 0.12); giraffe.At = new V3(at, 0, Front + 0.12); girl.At = new V3(at, 0, Front + 0.12); foreach (var g in new[] { giraffe, girl }) { g["LegA"].Turn = new V3(0, 0, sway); g["LegB"].Turn = new V3(0, 0, -sway); }
            double tested = Math.Round(at * 4) / 4, value = now.F(tested); verdict.Visible = !sketch && !passed && at > -End + 0.6; bool ok = now.True(tested);
            verdict.Text = $"`{Num(value, 3)} {now.Op} {Num(now.H)}` {(ok ? "true" : "false")}"; verdict.Colour = ok ? "047857" : Bad; verdict.To(tested, Math.Max(now.H, Math.Min(7.5, value))); verdict.Side = now.What == 0 ? 100 : 70;
        }
        bool onlyLine;

        void Make()
        {
            if (now.What == 0)
            {
                double half = Math.Sqrt((now.S - now.R) * (now.S - now.R) / 4.0 + now.H), mid = (now.R + now.S) / 2.0; var xs = Places(mid - half, mid + half, 48); Func<double, double> top = x => Math.Max(0, now.F(x)) * Tall; hill.Between(_ => -0.02, top, 0, 0, Front + 0.03, 5, xs); skin.Skin(x => top(x) + 0.012, Front + 0.02, 5, xs);
                double level = now.H * Tall; var parts = new List<(V3, V3)> { (new V3(-30, level - 0.12, Front - 0.05), new V3(now.R, level, Front + 0.5)), (new V3(now.S, level - 0.12, Front - 0.05), new V3(30, level, Front + 0.5)) };
                if (part.Index == 0) parts.Add((new V3(p.Value, level - 0.1, Front - 0.04), new V3(q.Value, level, Front + 0.04)));
                for (double x = -19; x < 20; x += 2) { double under = now.F(x + 0.5) > 0 ? now.F(x + 0.5) * Tall : 0; if (under < level - 0.3) parts.Add((new V3(x + 0.4, 0, Front + 0.05), new V3(x + 0.6, level - 0.12, Front + 0.4))); }
                rail.Boxes(parts); bore.Set(new[] { new V3(p.Value, level, Front + 0.015), new V3(p.Value, level + 0.95, Front + 0.015), new V3(q.Value, level + 0.95, Front + 0.015), new V3(q.Value, level, Front + 0.015) }, new[] { 0, 1, 2, 0, 2, 3 });
            }
            else if (now.What == 2)
            {
                var red = new List<V3>(); var gold = new List<V3>(); int n = 0;
                for (double x = -End; x < End; x += 0.42, n++) { double a = now.F(x) * Tall, b = now.F(x + 0.36) * Tall; if (Math.Max(a, b) > 9 * Tall) continue; (n % 2 == 0 ? red : gold).AddRange(new[] { new V3(x, a, Front), new V3(x + 0.36, b, Front), new V3(x + 0.18, (a + b) / 2 - 0.36, Front) }); }
                flagsA.Set(red, Enumerable.Range(0, red.Count)); flagsB.Set(gold, Enumerable.Range(0, gold.Count));
            }
        }

        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to the test first."; return null; }
            if (kept.Contains(round)) { Message = "This place is recorded already."; return null; }
            if (!passed) { Message = "Press Test it first. Your answer must be right at every place."; return null; }
            kept.Add(round); Message = round < 2 ? "Recorded. Press Next place." : "All three places are done. Go to the questions.";
            return new Cell[] { $"`{now.Text}`", Words(p.Value, q.Value, part.Index == 0, ends.Index == 1), Bracketed(p.Value, q.Value, part.Index == 0, ends.Index == 1) };
        }

        // ---- the questions. Show draws a sketch without numbers, and Prove colours the answer.
        Action Sketch(string say, Job j, string text) => () => { Guest(j, text); blind = true; painting = onlyLine = false; Message = say; };
        Action Colour(string say, Job j, string text) => () => { Guest(j, text); painting = false; Paint(j); Message = say; };
        void Guest(Job j, string text) { guest = true; running = blind = onlyLine = false; now = j; shown = text; at = -End; }

        void Ask()
        {
            int a = 1 + Random.Next(5), b; do b = 1 + Random.Next(5); while (b == a); var j1 = new Job { R = -b, S = a, Op = "<=" }; string t1 = $"(x - {a})(x + {b}) <= 0";
            Questions.Add(new Question
            {
                Concept = "On or under the x-axis", Marks = 3, Level = 2, Ask = $"Solve for `x`: `{t1}`.", Reply = Reply.Interval(Answer(j1)),
                Slips = { new Slip { Code = "outside", Typed = () => $"x <= -{b} or x >= {a}", Help = "Your two numbers are right. Test `x = 0`. Is the product negative there?" }, new Slip { Code = "each-factor", Typed = () => $"x <= {a} or x <= -{b}", Help = "You can't solve each bracket on its own. Find where the product is 0, and then test the parts of the number line." } },
                Working = () => new[] { $"The product is 0 at `x = -{b}` and `x = {a}`.", "The parabola opens upwards. It is under the `x`-axis between these points.", $"`{Answer(j1)}`" },
                Show = Sketch("This is a sketch. Where is the graph on or under the x-axis?", j1, t1), Prove = Colour("The graph is on or under the x-axis at the green places.", j1, t1)
            });
            int k = 2 + Random.Next(5); var j2 = new Job { R = -k, S = k, Op = ">=" }; string t2 = $"x^2 >= {k * k}";
            Questions.Add(new Question
            {
                Concept = "A square on one side", Marks = 3, Level = 2, Ask = $"Solve for `x`: `{t2}`.", Reply = Reply.Interval(Answer(j2)),
                Slips = { new Slip { Code = "root-only", Typed = () => $"x >= {k}", Help = $"Those values are right, but there are more. What is the square of `-{k + 1}`?" }, new Slip { Code = "between", Typed = () => $"-{k} <= x <= {k}", Help = "Test `x = 0`. Is its square large enough?" } },
                Working = () => new[] { $"`x^2 - {k * k} >= 0`", $"`(x - {k})(x + {k}) >= 0`", $"`x <= -{k}` or `x >= {k}`" },
                Show = Sketch($"This sketch shows `y = x^2 - {k * k}`. Where is it on or above the x-axis?", j2, t2), Prove = Colour("The squares are large enough on both sides.", j2, t2)
            });
            int m = 2 + Random.Next(5), n; do n = 2 + Random.Next(4); while (n == k); if (m == k) m++; int hi = Math.Min(m, 6); var j3 = new Job { R = 0, S = hi, Op = "<" }; string t3 = $"x^2 < {hi}x";
            Questions.Add(new Question
            {
                Concept = "Don't divide an inequality by x", Marks = 3, Level = 3, Ask = $"Solve for `x`: `{t3}`.", Reply = Reply.Interval(Answer(j3)),
                Slips = { new Slip { Code = "divided-by-x", Typed = () => $"x < {hi}", Help = $"You divided by `x`, but `x` can be negative or 0. Test `x = -1`: is `1 < -{hi}`?" }, new Slip { Code = "outside", Typed = () => $"x < 0 or x > {hi}", Help = "Your two numbers are right. Test `x = 1`." } },
                Working = () => new[] { $"`x^2 - {hi}x < 0`", $"`x(x - {hi}) < 0`", $"`0 < x < {hi}`" },
                Show = Sketch($"This sketch shows `y = x^2 - {hi}x`. Where is it under the x-axis?", j3, t3), Prove = Colour("A negative `x` does not work: its square is positive.", j3, t3)
            });
            int c = 1 + Random.Next(3), d; do d = 2 + Random.Next(4); while (d == c || c == b && d == a); if (Random.Next(2) == 0) (c, d) = (d, c); var j4 = new Job { A = -1, R = -c, S = d, Op = ">" }; string t4 = $"{Poly("x", -1, d - c, c * d)} > 0";
            Questions.Add(new Question
            {
                Concept = "A negative number in front", Marks = 4, Level = 3, Ask = $"Solve for `x`: `{t4}`.", Reply = Reply.Interval(Answer(j4)),
                Slips = { new Slip { Code = "sign-not-turned", Typed = () => $"x < -{c} or x > {d}", Help = "Your two numbers are right. When you multiply by `-1`, the sign of the inequality turns around." }, new Slip { Code = "signs-of-roots", Typed = () => $"-{d} < x < {c}", Help = "Check the factors. Which `x` makes each bracket 0?" } },
                Working = () => new[] { $"`{Poly("x", 1, c - d, -c * d)} < 0`", $"`(x + {c})(x - {d}) < 0`", $"The product is 0 at `x = -{c}` and `x = {d}`.", $"`-{c} < x < {d}`" },
                Show = Sketch("This parabola opens downwards. Where is it above the x-axis?", j4, t4), Prove = Colour("The graph is above the x-axis at the green places.", j4, t4)
            });
            int e = 1 + Random.Next(4), f = 1 + Random.Next(5);
            Questions.Add(new Question
            {
                Concept = "Interval notation", Marks = 1, Level = 1, Ask = $"Which one means `x <= -{e}` or `x > {f}`?", Options = new[] { $"`(-oo ; -{e}] ∪ ({f} ; oo)`", $"`(-oo ; -{e}) ∪ [{f} ; oo)`", $"`[-{e} ; {f})`", $"`[-oo ; -{e}] ∪ ({f} ; oo]`" },
                Why = "A square bracket says that the end belongs. `oo` is not a number that `x` can be, so it always gets a round bracket.",
                Slips = { new Slip { Option = 1, Code = "brackets-swapped", Help = "Which bracket goes with `<=`?" }, new Slip { Option = 3, Code = "infinity-closed", Help = "Can `x` be equal to `oo`?" } }
            });
            int u = 1 + Random.Next(4), v; do v = 1 + Random.Next(5); while (v == u || u == b && v == a); var j6 = new Job { R = -u, S = v, Op = ">=" }; string t6 = $"{Poly("x", 1, u - v, -u * v)} >= 0";
            Questions.Add(new Question
            {
                Concept = "Colour the number line", Marks = 2, Level = 2, Uses = new[] { "p", "q", "part", "ends" }, Ask = $"Colour the solution of `{t6}` on the number line in the scene. Press Show me first.",
                Check = () => { bool points = p.Value == -u && q.Value == v, side = part.Index == 1, full = ends.Index == 1; return points && side && full ? Verdict.Right() : points && side ? Verdict.Wrong("end-points", "The coloured part is right. Look again at the end points: is it `>` or `>=`?", 0.5) : points ? Verdict.Wrong("wrong-side", "Your two points are right. Test `x = 0`. Is the inequality true there?", 0.5) : Verdict.Wrong("points", "First find the two values of `x` that make the left side 0."); },
                Solve = () => Paint(j6), Why = $"`(x + {u})(x - {v}) >= 0`, so `{Answer(j6).Replace(" or ", "` or `")}`.",
                Show = () => { Guest(j6, t6); onlyLine = true; painting = true; p.Value = -2; q.Value = 1; part.Index = ends.Index = 0; Message = "Drag the two grips, and choose what is coloured."; }, Prove = Colour("The graph is on or above the x-axis at the green places.", j6, t6)
            });
        }
    }
}
