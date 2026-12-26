using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Mural painters move a stencil in the shape of a graph until it covers the chalk line on the wall. Each move is a
    /// transformation: up, down, left, right, a flip over an axis, or twice as high. 1 unit is 1 on the axes.
    /// </summary>
    public class GraphShifter : FunctionsActivity
    {
        /// <summary>The stencil now: g(x) = K f(T x + C) + D. T is 1 or −1.</summary>
        struct Spec
        {
            public int K, T, C, D;
            public static readonly Spec Same = new Spec { K = 1, T = 1 };
            public Spec Up(int n) { var s = this; s.D += n; return s; }
            public Spec Right(int n) { var s = this; s.C -= s.T * n; return s; }
            public Spec OverX() { var s = this; s.K = -s.K; s.D = -s.D; return s; }
            public Spec OverY() { var s = this; s.T = -s.T; return s; }
            public Spec Double() { var s = this; s.K *= 2; s.D *= 2; return s; }
            public Spec Do(int move) => move switch { 1 => Up(1), 2 => Up(-1), 3 => Right(-1), 4 => Right(1), 5 => OverX(), 6 => OverY(), _ => Double() };
            public bool Small => Math.Abs(K) <= 4 && Math.Abs(C) <= 8 && Math.Abs(D) <= 9;
            public override string ToString() => $"{(K < 0 ? "-" : "")}{(Math.Abs(K) == 1 ? "" : Num(Math.Abs(K)))}f({(T < 0 ? "-x" : "x")}{Plus(C)}){Plus(D)}";
        }
        class Panel { public string Name; public Func<double, double> F; public double Px, Py; public Spec Goal; public int Best; public double[] Test = { -5.3, -4.1, -3.2, -2.4, -1.6, -0.7, 0.3, 1.2, 2.1, 3.3, 4.4, 5.2 }; }

        static readonly string[] Moves = { "Choose a move", "1 up", "1 down", "1 left", "1 right", "Flip over the x-axis", "Flip over the y-axis", "Twice as high" };
        static readonly string[] Said = { "", "`g(x) + 1`: the whole graph moved 1 up.", "`g(x) - 1`: the whole graph moved 1 down.", "`g(x + 1)`: the graph moved 1 to the left. Plus inside the bracket means left.", "`g(x - 1)`: the graph moved 1 to the right. Minus inside the bracket means right.", "`-g(x)`: every `y`-value changed its sign.", "`g(-x)`: every `x`-value changed its sign.", "`2g(x)`: every `y`-value is now twice as large." };
        Panel[] panels; Panel now, draw; Spec at, was; int turn, count, kind; double part = 1; readonly bool[] kept = new bool[5]; bool goal = true, hidden; readonly Stack<(Spec, int)> past = new Stack<(Spec, int)>();
        Plane plane; Curve given, chalk, stencil; Spot point; LabChoice moves; Prop mural, tins; Handle grip; readonly Queue<int> demo = new Queue<int>(); double rest;

        public override string Id => "graph-shifter";
        public override string Title => "The mural stencil";
        public override string Aim => "Move, flip and stretch a graph until it covers another one, and learn how each move changes the equation.";
        public override string[] Method => new[]
        {
            "The grey graph is `f`. The blue stencil starts on top of it. The dashed chalk line shows where the stencil must go.",
            "Choose moves, or drag the red grip, until the stencil covers the chalk line. Read the formula after each move.",
            "Try to use as few moves as you can. Then record, and paint the next part of the mural.",
            "Answer the questions after three parts."
        };
        public override string Model => "A real stencil cannot stretch. The graphs go on outside the wall.";
        public override string[] DataSheet => new[] { "`f(x) + q` moves `q` up, and `f(x - p)` moves `p` to the right.", "`-f(x)` is a reflection in the `x`-axis, and `f(-x)` is a reflection in the `y`-axis." };

        static double G(Panel p, Spec s, double x) => s.K * p.F(s.T * x + s.C) + s.D;
        static bool Match(Panel p, Spec a, Spec b) => p.Test.All(x => { double u = G(p, a, x), v = G(p, b, x); return double.IsNaN(u) || double.IsNaN(v) ? double.IsNaN(u) == double.IsNaN(v) : Math.Abs(u - v) < 1e-7; });
        bool Done => goal && Match(now, at, now.Goal);

        /// <summary>The smallest number of moves from f to the goal.</summary>
        static int Fewest(Panel p)
        {
            var seen = new HashSet<(int, int, int, int)> { (1, 1, 0, 0) }; var edge = new List<Spec> { Spec.Same };
            for (int n = 0; n < 9; n++)
            {
                if (edge.Any(s => Match(p, s, p.Goal))) return n; var next = new List<Spec>();
                foreach (var s in edge) for (int m = 1; m <= 7; m++) { var t = s.Do(m); if (t.Small && seen.Add((t.K, t.T, t.C, t.D))) next.Add(t); }
                edge = next;
            }
            return 9;
        }

        protected override void Build()
        {
            Scene.Room = "FunctionsWall"; mural = Scene.Add("FunctionsMural", 0, 0, 0.9); tins = Scene.Add("FunctionsPaint", -4.6, -6, -1.2); tins.Scale = 1.1;
            plane = new Plane(Scene, -7, 7, -5, 5) { StepX = 1, StepY = 1, BoardAlpha = 0.5 };
            given = plane.Curve("94A3B8", x => now.F(x)); given.Pixels = 3; chalk = plane.Curve(Wait, x => G(now, now.Goal, x)); chalk.Dashed = true; chalk.Pixels = 6;
            stencil = plane.Curve(LineP, Drawn); stencil.Pixels = 4.5; point = plane.Spot(LineA, 0, 0, "K", 45);
            grip = plane.Grip("grip", "point K of the stencil", 0, 0, (x, y) => Drag(x, y), 1, LineA);

            moves = Choice("move", "Move the stencil", Moves); moves.Changed = () => { int m = moves.Index; moves.Index = 0; Do(m); }; moves.Visible = () => !hidden;
            var undo = Button("undo", "Undo the last move", () => { if (past.Count > 0) { (at, count) = past.Pop(); part = 1; Message = "The last move is undone."; } }); undo.Visible = () => !hidden; undo.Enabled = () => past.Count > 0;
            Button("next", "Next part of the mural", () => { turn++; Resume(); }, true).Visible = () => !Looking && kept[turn] && turn < 4;
            BackButton("Back to my mural");

            Formula = () => hidden ? "`g(x) = ?`" : $"`g(x) = {at}`";
            Read("Your moves", () => hidden || !goal ? "–" : Num(count)); Read("Fewest moves", () => goal ? Num(now.Best) : "–");
            Table.Columns = new[] { new Column("Part", "", 0), new Column("`f(x)`"), new Column("Stencil `g(x)`"), new Column("Your moves", "", 0), new Column("Fewest", "", 0) }; Table.Needed = 3; Table.MaxRows = 5;
            Deal(); Ask(); Resume();
        }

        static Panel New(string name, Func<double, double> f, double px, double py, params (int move, int times)[] way)
        { var p = new Panel { Name = name, F = f, Px = px, Py = py, Goal = Spec.Same }; foreach (var (m, n) in way) for (int i = 0; i < n; i++) p.Goal = p.Goal.Do(m); return p; }
        void Deal()
        {
            int s = Side(), t = Side(); int R(int a, int b) => Random.Next(a, b + 1);
            panels = new[]
            {
                New("`x^2 - 2`", x => x * x - 2, 0, -2, (s > 0 ? 4 : 3, R(2, 4)), (t > 0 ? 1 : 2, R(1, 2))),
                New("`2^x`", x => Math.Pow(2, x), 0, 1, (5, 1), (1, R(1, 3))),
                New($"`(x {(s > 0 ? "-" : "+")} 3)^2 - 1`", x => (x - 3 * s) * (x - 3 * s) - 1, 3 * s, -1, (6, 1), (t > 0 ? 1 : 2, R(1, 3))),
                New($"`2/(x - 1)`", x => Math.Abs(x - 1) < 1e-9 ? double.NaN : 2 / (x - 1), 2, 2, (5, 1), (3, R(2, 3))),
                New("`2^x - 3`", x => Math.Pow(2, x) - 3, 1, -1, (6, 1), (7, 1), (t > 0 ? 3 : 4, R(1, 2)), (1, 2))
            };
            foreach (var p in panels) p.Best = Fewest(p);
        }

        void Do(int m)
        {
            if (m == 0 || hidden) return; var to = at.Do(m); if (!to.Small) { Message = "That move takes the stencil off the wall. Try another one."; return; }
            past.Push((at, count)); was = at; at = to; kind = m; part = 0; count++; Message = Done && !Looking ? "The stencil covers the chalk line. Record it." : Said[m];
        }
        void Drag(double x, double y)
        {
            demo.Clear(); var (kx, ky) = Place(at); int dx = (int)Math.Round(x - kx), dy = (int)Math.Round(y - ky); if (dx == 0 && dy == 0) return; var to = at.Right(dx).Up(dy); if (!to.Small) return;
            past.Push((at, count)); at = to; part = 1; count += Math.Abs(dx) + Math.Abs(dy); Message = Done && !Looking ? "The stencil covers the chalk line. Record it." : "Look at the formula. The number in the bracket belongs to left and right, and the last number to up and down.";
        }
        (double x, double y) Place(Spec s) => ((now.Px - s.C) / (double)s.T, s.K * now.Py + s.D);

        /// <summary>The stencil while it moves from one place to the next.</summary>
        double Drawn(double x)
        {
            if (part >= 1) return G(now, at, x); double c = Math.Cos(Math.PI * part);
            switch (kind)
            {
                case 1: return G(now, was, x) + part; case 2: return G(now, was, x) - part; case 3: return G(now, was, x + part); case 4: return G(now, was, x - part);
                case 5: return G(now, was, x) * c; case 6: return Math.Abs(c) < 0.02 ? double.NaN : G(now, was, x / c); default: return G(now, was, x) * (1 + part);
            }
        }

        /// <summary>A question shows some moves, one after the other.</summary>
        void Demo(Panel p, params int[] some) { Put(p, false); foreach (int m in some) demo.Enqueue(m); rest = 1; }
        void Put(Panel p, bool target) { demo.Clear(); now = p; goal = target; at = Spec.Same; past.Clear(); count = 0; part = 1; }
        protected override void Clear() { hidden = false; }
        protected override void Resume()
        {
            Put(panels[turn], true); bool all = kept.All(k => k); if (kept[turn]) at = now.Goal;
            Message = all ? "The mural is finished. Answer the questions." : kept[turn] ? "This part is painted. Go to the next one." : $"Part {turn + 1} of 5. `f(x) = {now.Name.Trim('`')}`. Move the stencil onto the chalk line. The fewest moves: {now.Best}.";
        }

        protected override void Tick(double dt)
        {
            plane.Fill(70, 64); if (part < 1) part = Math.Min(1, part + dt / 0.55); else if (demo.Count > 0 && (rest -= dt) <= 0) { string say = Message; Do(demo.Dequeue()); Message = say; rest = 0.9; }
            var names = new[] { "Dawn", "Sun", "Hills", "River", "Homes" }; for (int i = 0; i < 5; i++) mural[names[i]].Visible = kept[i]; mural["Birds"].Visible = kept[4]; tins.Visible = Scene.ScreenHigh > 450;
            chalk.Visible = goal; stencil.Visible = !hidden; stencil.Colour = Done ? Good : LineP; var (kx, ky) = Place(at); bool seen = !hidden && part >= 1 && plane.Inside(kx, ky);
            if (seen) point.To(kx, ky); else Away(point); point.Name.Text = $"K`({Num(kx)} ; {Num(ky)})`"; point.Name.Visible = seen; plane.Put(grip, kx, ky); grip.Visible = seen;
        }

        protected override Cell[] Measure()
        {
            if (Looking) { Message = "Go back to your mural first."; return null; }
            if (kept[turn]) { Message = turn < 4 ? "This part is painted already. Go to the next one." : "The mural is finished."; return null; }
            if (!Done) { Message = "The stencil does not cover the chalk line yet."; return null; }
            kept[turn] = true; Message = (count <= now.Best ? "Perfect: nobody can do it with fewer moves. " : "Done. ") + (turn < 4 ? "This part of the mural is painted. Go to the next one." : "The mural is finished! Go to the questions.");
            return new Cell[] { turn + 1, now.Name, $"`{at}`", count, now.Best };
        }

        // ---- the questions
        void Ask()
        {
            int n = One(2, 3, 4), s = Side(); string Way(int d) => d > 0 ? "to the right" : "to the left"; var plain = New("`x^2 - 2`", x => x * x - 2, 0, -2);
            Questions.Add(new Question
            {
                Concept = "Inside the bracket", Marks = 1, Level = 1, Ask = $"`h(x) = f(x {(s > 0 ? "-" : "+")} {n})`. How do you get the graph of `h` from the graph of `f`?",
                Options = new[] { $"Move it {n} units {Way(s)}", $"Move it {n} units {Way(-s)}", $"Move it {n} units {(s > 0 ? "down" : "up")}", $"Move it {n} units {(s > 0 ? "up" : "down")}" },
                Why = $"At `x = {s * n}` the bracket is 0. So what `f` does at 0, `h` does at `{s * n}`.",
                Slips = { new Slip { Option = 1, Code = "p-direction", Help = "Which `x` makes the bracket 0? That is where the middle of the graph goes." }, new Slip { Option = 2, Code = "p-for-q", Help = "A number inside the bracket changes `x`, not `y`." } },
                Show = Look("Drag the red grip to the left and to the right, and read the bracket in the formula.", () => Put(plain, false))
            });
            int b = One(2, 3, 4), up = One(1, 2, 3, 4, 5);
            Questions.Add(new Question
            {
                Concept = "Flip and move up", Marks = 2, Level = 2, Ask = $"The graph of `f(x) = {b}^x` is reflected in the `x`-axis. Then it is moved {up} {(up == 1 ? "unit" : "units")} up. Write down the equation of the new graph.",
                Reply = Reply.Equation($"y = -{b}^x + {up}"), Slips = { new Slip { Code = "wrong-axis", Typed = () => $"y = {b}^(-x) + {up}", Help = "That is a reflection in the `y`-axis. Which values change their sign in a reflection in the `x`-axis?" }, new Slip { Code = "order", Typed = () => $"y = -{b}^x - {up}", Help = "The graph moves up after the flip. So the number is added at the end." } },
                Working = () => new[] { $"Reflection in the `x`-axis: `y = -{b}^x`", $"{up} up: `y = -{b}^x + {up}`" },
                Show = Look("This other graph makes the same two moves, but it goes 1 up. Read the formula after each move.", () => Demo(plain, 5, 1))
            });
            int px = One(1, 2, 3, 4) * Side(), py = One(2, 3, 4, 5) * Side(), mx = One(1, 2, 3) * Side(), mq = One(1, 2, 4) * Side(); while (-py + mq == 0 || px + mx == 0) { mq = One(1, 2, 4) * Side(); px = One(1, 2, 3, 4) * Side(); }
            Questions.Add(new Question
            {
                Concept = "Image of a point", Marks = 2, Level = 2, Ask = $"`({px} ; {py})` is a point on the graph of `f`. Write down the image of this point on the graph of `g(x) = -f({Moved(mx)}){Plus(mq)}`.",
                Reply = Reply.Point($"({px + mx} ; {-py + mq})"), Slips = { new Slip { Code = "p-direction", Typed = () => $"({px - mx} ; {-py + mq})", Help = "The `y`-value is right. Which `x` gives the old value inside the bracket?" }, new Slip { Code = "sign-after-move", Typed = () => $"({px + mx} ; {-(py + mq)})", Help = $"First change the sign of `{py}`. Then add or take away the last number." } },
                Working = () => new[] { $"`{Moved(mx)} = {px}`, so `x = {px + mx}`", $"`y = -({py}){Plus(mq)} = {-py + mq}`", $"`({px + mx} ; {-py + mq})`" },
                Show = Look("Follow the point K. The stencil flips over the `x`-axis, and then it moves. What happens to the two numbers of K?", () => Demo(New("", x => (x - 2) * (x - 2) - 3.5, 2, -3.5), 5, 4, 1))
            });
            int tp = One(1, 2, 3, 4) * Side(), tq = One(1, 2, 3, 5) * Side(); string t = Parabola(1, tp, tq);
            Questions.Add(new Question
            {
                Concept = "Reflection in the y-axis", Marks = 2, Level = 2, Ask = $"`f(x) = {t}` and `g(x) = f(-x)`. Write down the coordinates of the turning point of `g`.",
                Reply = Reply.Point($"({-tp} ; {tq})"), Slips = { new Slip { Code = "no-change", Typed = () => $"({tp} ; {tq})", Help = "That is the turning point of `f`. Now reflect it in the `y`-axis." }, new Slip { Code = "wrong-axis", Typed = () => $"({tp} ; {-tq})", Help = "That is a reflection in the `x`-axis. Which axis belongs to `f(-x)`?" } },
                Working = () => new[] { $"Turning point of `f`: `({tp} ; {tq})`", $"`f(-x)` is a reflection in the `y`-axis: `x` changes its sign", $"`({-tp} ; {tq})`" },
                Show = Look("This other graph flips over the `y`-axis. Which number of K changes?", () => Demo(New("", x => (x - 2) * (x - 2) - 4, 2, -4), 6))
            });
            int gl = One(2, 3) * Side(), gu = One(1, 2, 3) * Side(); var goalSpec = Spec.Same.OverX().Right(gl).Up(gu); draw = New("`2^x`", x => Math.Pow(2, x), 0, 1);
            Questions.Add(new Question
            {
                Concept = "Draw the graph", Marks = 3, Level = 3, Uses = new[] { "move", "undo" }, Ask = $"`f(x) = 2^x`. Press Show me first. Then move the stencil until it is the graph of `g(x) = {goalSpec}`.",
                Check = () => now != draw ? Verdict.Unread("Press Show me first, to put the graph of `f` on the wall.") : Match(now, at, goalSpec) ? Verdict.Right() : at.K != -1 || at.T != 1 ? Verdict.Wrong("flip", "What does the minus sign in front of `f` do to the graph?") : Match(now, at, Spec.Same.OverX().Right(-gl).Up(gu)) ? Verdict.Wrong("p-direction", "The flip and the height are right. Check left and right.", 0.6) : Verdict.Wrong("place", "The flip is right. Now read the number in the bracket and the last number again.", 0.4),
                Solve = () => { Put(draw, false); at = goalSpec; }, Why = $"Flip over the `x`-axis, then {Math.Abs(gl)} {Way(gl)}, and then {Math.Abs(gu)} {(gu > 0 ? "up" : "down")}.",
                Show = Look("This is `f`. Use the moves, or drag the red grip after a flip.", () => { Put(draw, false); hidden = false; }), Prove = Look("This is the graph of `g`. The grey graph is `f`.", () => { Put(draw, false); at = goalSpec; })
            });
            int first = One(2, 3, 4);
            Questions.Add(new Question
            {
                Concept = "The order matters", Marks = 2, Level = 3, Ask = $"First the graph of `f` moves {first} up. After that, the new graph is reflected in the `x`-axis. Which equation is right for the last graph?",
                Options = new[] { $"`y = -f(x) - {first}`", $"`y = -f(x) + {first}`", $"`y = f(-x) + {first}`", $"`y = f(-x) - {first}`" },
                Why = $"After the first move, `y = f(x) + {first}`. The reflection changes the sign of all of it: `y = -(f(x) + {first}) = -f(x) - {first}`.",
                Slips = { new Slip { Option = 1, Code = "sign-of-part", Help = "The reflection changes the sign of every `y`-value, also of the part that you added." }, new Slip { Option = 2, Code = "wrong-axis", Help = "`f(-x)` is a reflection in the `y`-axis." }, new Slip { Option = 3, Code = "wrong-axis", Help = "`f(-x)` is a reflection in the `y`-axis." } },
                Show = Look("This stencil moves 1 up, and then it flips over the `x`-axis. What happens to the last number in the formula?", () => Demo(plain, 1, 5))
            });
            int rq = One(2, 3, 5, 6) * Side(), radd = One(1, 4, 7) * Side(); bool low = Random.Next(2) == 0; string sign = low ? ">=" : "<=", other = low ? "<=" : ">=";
            Questions.Add(new Question
            {
                Concept = "Range after a flip", Marks = 2, Level = 3, Ask = $"The range of `f` is `y {sign} {rq}`. Write down the range of `g(x) = -f(x){Plus(radd)}`.",
                Reply = Hinted(Reply.Interval($"y {other} {-rq + radd}"), "such as y ≥ 9"), Slips = { new Slip { Code = "sign-not-turned", Typed = () => $"y {sign} {-rq + radd}", Help = "Your number is right. After the flip, is it the lowest or the highest value?" }, new Slip { Code = "forgot-flip", Typed = () => $"y {sign} {rq + radd}", Help = "First change the sign of all the `y`-values of `f`." } },
                Working = () => new[] { $"`f(x) {sign} {rq}`, so `-f(x) {other} {-rq}`", $"`-f(x){Plus(radd)} {other} {-rq}{Plus(radd)}`", $"`y {other} {-rq + radd}`" },
                Show = Look("This other graph has a lowest point. It flips over the `x`-axis. What does it have now?", () => Demo(plain, 5))
            });
        }
    }
}
