using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A dolphin jumps along a parabola f and a gannet dives along a line g. The surface of the sea is the x-axis, so that a sign
    /// is above or under the water. The learner reads f(x) ≥ g(x), f(x)·g(x) &lt; 0, the longest PQ, the roots of f(x) = k and the
    /// images of f from the picture. 1 unit is 1 m.
    /// </summary>
    public class CompareGraphs : FunctionsActivity
    {
        const string Rope = "7C3AED"; const double Reach = 7, Front = 0.45;

        /// <summary>f(x) = a(x − r)(x − s) and the line g through A and B on f. For a scene without a gannet, Line is false.</summary>
        class Pair
        {
            public Fraction A, B, C, M, K; public double R, S, X1, X2; public bool Line = true; public double Wide = 7.5, High = 5.5;
            public double F(double x) => A.Value * x * x + B.Value * x + C.Value; public double G(double x) => M.Value * x + K.Value;
            public string TextF => Poly("x", A, B, C); public string TextG => Sum((M, "x"), (K, ""));
            public double P => -B.Value / 2 / A.Value; public double Q => F(P); public double Zero => -K.Value / M.Value; public double Middle => (X1 + X2) / 2;
        }

        Pair own, asked, now; int task; readonly bool[] done = new bool[5]; readonly double[] flag = new double[3]; readonly HashSet<int> marked = new HashSet<int>();
        // What the scene shows: 0 and 1 mark parts of the x-axis, 2 has the rope PQ, 3 the level k and 4 the images. −1 shows only the graphs.
        int view; bool secret, playing; int shift, lift; readonly (double x, double y)[] put = new (double, double)[4]; string said;
        Plane plane; Curve f, g, image; Prop dolphin, gannet, twin; readonly Shape[] bands = new Shape[4]; readonly Outline[] bars = new Outline[4], posts = new Outline[3]; readonly Spot[] ends = new Spot[3], meet = new Spot[2], roots = new Spot[2]; readonly Handle[] flags = new Handle[3]; Handle gripX, gripK, gripT; Outline rope, level; Spot top, topImage, spotP, spotQ; Name nameF, nameG, long_; LabSlider x, k, tx, ty; readonly LabSlider[] at = new LabSlider[3]; LabChoice belong, move;

        public override string Id => "compare-graphs";
        public override string Title => "The dolphin and the gannet";
        public override string Aim => "Read answers from two graphs on the same axes: where one is higher, where the signs differ, how far apart they are, and how many roots `f(x) = k` has.";
        public override string[] Method => new[]
        {
            "The dolphin follows the graph of `f` and the gannet follows the line `g`. The surface of the sea is the `x`-axis. Move `x` to see both animals at the same `x`.",
            "Tasks 1 and 2: drag the flags to the places where the answer changes. Then tap the parts of the picture where the statement is true, and choose if the end points belong.",
            "Task 3: move `x` until the rope PQ between the two animals is as long as possible.",
            "Task 4: move the level `k` until `f(x) = k` has exactly one root.",
            "Task 5: say where the turning point T goes for each new graph. Then you see the new graph.",
            "Record every task. Then answer the questions."
        };
        public override string Model => "A dolphin in the air follows a parabola. Under the water a real dolphin swims as it likes, and a real gannet dives more steeply. The two animals do not have to be at the same `x` at the same time.";
        public override string[] DataSheet => new[] { "On a graph, `f(x)` is the height at `x`. Above the `x`-axis it is positive, and under the `x`-axis it is negative.", "The vertical distance between two graphs is the upper `y` minus the lower `y`." };

        static readonly string[] Tasks = { "`f(x) >= g(x)`", "`f(x) * g(x) < 0`", "Longest PQ from A to B", "Roots of `f(x) = k`", "New turning points of `f`" };
        int Flags => view == 0 ? 2 : view == 1 ? 3 : 0;
        bool Working(int t) => !Looking && task == t && !done[t];

        protected override void Build()
        {
            Scene.Room = "FunctionsSea"; dolphin = Scene.Add("FunctionsDolphin"); twin = Scene.Add("FunctionsDolphin"); gannet = Scene.Add("FunctionsGannet"); gannet.Scale = 1.05; dolphin.Scale = twin.Scale = 0.85;
            plane = new Plane(Scene, -7.5, 7.5, -5.5, 5.5) { StepX = 1, StepY = 1, BoardAlpha = 0.42, NameX = "`x` (m)", NameY = "`y` (m)" };
            for (int i = 0; i < 4; i++) { bands[i] = Scene.Shape(Slate, 0.1, true); bars[i] = plane.Line(Good); bars[i].Pixels = 9; }
            f = plane.Curve(LineP, v => now.F(v)); f.Pixels = 4.5; g = plane.Curve(LineB, v => now.G(v)); g.Pixels = 4.5; image = plane.Curve(LineA, v => New(move.Index, v)); image.Pixels = 4; image.Dashed = true;
            rope = plane.Line(Rope); rope.Pixels = 5; level = plane.Line(LineQ); level.Pixels = 3; level.Dashed = true;
            for (int i = 0; i < 3; i++) { posts[i] = plane.Line("334155"); posts[i].Pixels = 2; posts[i].Dashed = true; ends[i] = plane.Spot("047857", 1000, 0); ends[i].Pixels = 7; }
            for (int i = 0; i < 2; i++) { meet[i] = plane.Spot(Night, 1000, 0, "AB"[i].ToString(), i == 0 ? 160 : 20); roots[i] = plane.Spot(LineQ, 1000, 0); roots[i].Pixels = 7; }
            top = plane.Spot(LineP, 1000, 0, "T", 90); topImage = plane.Spot(LineA, 1000, 0, "T'", 90); spotP = plane.Spot(LineP, 1000, 0, "P", 180); spotQ = plane.Spot(LineB, 1000, 0, "Q", 180);
            nameF = plane.Name("`f`", 0, 0, 20, LineP); nameG = plane.Name("`g`", 0, 0, 90, LineB); long_ = plane.Name("", 0, 0, 0, Rope);

            for (int i = 0; i < 3; i++) { int me = i; at[i] = Slider("flag" + (i + 1), $"Flag {i + 1}", -6.5, 6.5, 0.5, 0, "", () => Flag(me, at[me].Value)); at[i].Visible = () => me < Flags && Working(view); }
            belong = Choice("ends", "The end points", new[] { "Open: they do not belong", "Full: they belong" }); belong.Visible = () => Flags > 0 && Working(view);
            for (int i = 0; i < 4; i++) { int me = i; var b = Button("part" + (i + 1), "Part " + (i + 1), () => { if (!Working(view)) return; if (!marked.Remove(me)) marked.Add(me); }); b.InScene = true; b.Visible = () => me <= Flags && Flags > 0 && Working(view); bands[i].Tap = "part" + (i + 1); }
            k = Slider("k", "The level `k`", -5, 5, 0.25, 0); k.Visible = () => Working(3);
            move = Choice("move", "New graph", new[] { "`y = f(-x)`", "`y = -f(x)`", "", "" }, () => { Follow(); if (Working(4)) Message = Placed(move.Index) ? What(move.Index) : $"Where is the turning point of {move.Picked}? Drag T' there."; }); move.Visible = () => view == 4 && !secret;
            tx = Slider("tx", "`x` of T'", -Reach, Reach, 0.5, 0, "", () => Put(tx.Value, put[move.Index].y)); ty = Slider("ty", "`y` of T'", -5, 5, 0.25, 0, "", () => Put(put[move.Index].x, ty.Value)); tx.Visible = ty.Visible = () => Working(4) && !Placed(move.Index);
            x = Slider("x", "`x` of both animals", -Reach, Reach, 0.5, -Reach, "", () => playing = false); x.Visible = () => view != 3;
            Button("play", "", () => { if (!playing && (x.Value >= now.S + 1 || x.Value < now.R - 1)) x.Value = now.R - 1; playing = !playing; }).Text = () => playing ? "Stop" : "Let them move"; Controls[Controls.Count - 1].Visible = () => view != 3;
            Button("next", "Next task", () => { task++; Resume(); }, true).Visible = () => !Looking && done[task] && task < 4;
            BackButton("Back to my tasks");
            for (int i = 0; i < 3; i++) { int me = i; flags[i] = plane.Grip("grip" + (i + 1), "flag " + (i + 1), 0, 0, (a, b) => at[me].Set(a), 0.5, "047857"); }
            gripX = plane.Grip("gripX", "`x` of both animals", 0, 0, (a, b) => x.Set(a), 0.5, Rope); gripK = plane.Grip("gripK", "the level `k`", 0, 0, (a, b) => k.Set(b), 0.25, LineQ); gripT = plane.Grip("gripT", "the new turning point", 0, 0, (a, b) => Put(Math.Round(a * 2, MidpointRounding.AwayFromZero) / 2, b), 0.25, LineA);

            Formula = Strip; Read("Dolphin `f(x)`", () => view == 3 ? "–" : Metres(now.F(x.Value))); Read("Gannet `g(x)`", () => view > 2 || !now.Line ? "–" : Metres(now.G(x.Value))); Read("PQ", () => view != 2 || x.Value < now.X1 || x.Value > now.X2 ? "–" : secret ? "?" : Metres(Math.Abs(now.F(x.Value) - now.G(x.Value))));
            Table.Columns = new[] { new Column("Task"), new Column("Answer"), new Column("What you see") }; Table.Needed = 5; Table.MaxRows = 5;
            Deal(); now = own; Ask(); Resume();
        }

        /// <summary>A height as the readings and the messages show it. Outside the picture an exact number would mean nothing.</summary>
        string Metres(double v) => v < -now.High ? $"under −{Math.Floor(now.High)} m" : v > now.High ? $"over {Math.Floor(now.High)} m" : $"{Quest.Text.Num(v, 3)} m";

        // ---- the two paths
        static Pair Make(Fraction a, int r, int s, int x1, int x2)
        {
            var p = new Pair { A = a, B = -a * (r + s), C = a * (r * s), R = r, S = s, X1 = x1, X2 = x2 }; p.M = a * (x1 + x2 - r - s); p.K = -a * (x1 * x2 - r * s); return p;
        }
        /// <summary>All the pairs with whole numbers at A, B and the x-intercepts of f, and room between all the places that a learner needs.</summary>
        static Pair[] Pairs(bool jump)
        {
            var all = new List<Pair>(); double limit = jump ? 5 : 6, room = jump ? 1 : 0.5;
            for (int r = -6; r <= 3; r++) for (int s = r + 3; s <= Math.Min(6, r + 5); s++) for (int x1 = -6; x1 <= 3; x1++) for (int x2 = x1 + 3; x2 <= Math.Min(6, x1 + 4); x2++)
            {
                if (r + s == 0 || x1 + x2 == 0 || x1 == r || x1 == s || x2 == r || x2 == s || x1 + x2 == r + s) continue;
                var p = Make(jump ? -1 : 1, r, s, x1, x2); double zero = p.Zero, most = Math.Abs(p.F(p.Middle) - p.G(p.Middle)); if (p.K.Top == 0 || Math.Abs(p.F(x1)) > limit || Math.Abs(p.F(x2)) > limit || zero * 2 % 1 != 0 || Math.Abs(zero - r) < room || Math.Abs(zero - s) < room || Math.Abs(p.M.Value) > 3) continue;
                if (jump ? Math.Abs(p.Q) > 5 || r < -5 || s > 5 || x1 < -5 || x2 > 5 : most == Math.Abs(p.Q) || most == p.Middle) continue;        // in the questions the usual mistakes must give other numbers
                if (!jump) { p.Wide = 8.5; p.High = 6.7; } all.Add(p);
            }
            return all.ToArray();
        }
        void Deal()
        {
            own = One(Pairs(true)); asked = One(Pairs(false));
            do shift = One(-3, -2, 2, 3); while (Math.Abs(own.P - shift) > 6 || Math.Abs(own.P - 2 * shift) < 0.1 || Math.Abs(own.P + shift) > 6.5);
            do lift = One(-3, -2, 2, 3); while (Math.Abs(own.Q + lift) > 4.6 || own.Q + lift == 0); move.Options[2] = $"`y = f(x {Signed(shift)})`"; move.Options[3] = $"`y = f(x) {Signed(lift)}`";
        }
        static string Signed(int n) => $"{(n < 0 ? "-" : "+")} {Math.Abs(n)}";

        // ---- the new graphs of task 5
        double New(int i, double v) => i == 0 ? now.F(-v) : i == 1 ? -now.F(v) : i == 2 ? now.F(v + shift) : now.F(v) + lift;
        /// <summary>Where a point of f goes to.</summary>
        (double x, double y) Goes(int i, double a, double b) => i == 0 ? (-a, b) : i == 1 ? (a, -b) : i == 2 ? (a - shift, b) : (a, b + lift);
        bool Placed(int i) { var t = Goes(i, own.P, own.Q); return Math.Abs(put[i].x - t.x) < 1e-6 && Math.Abs(put[i].y - t.y) < 1e-6; }
        string What(int i) => i == 0 ? "Right. In `f(-x)` every `x` changes its sign: the graph is reflected in the `y`-axis." : i == 1 ? "Right. In `-f(x)` every height changes its sign: the graph is reflected in the `x`-axis, like a picture in the water."
            : i == 2 ? $"Right. The graph moves {Math.Abs(shift)} units to the {(shift > 0 ? "left" : "right")}. The new graph has the same height as `f` when `x` is {Math.Abs(shift)} {(shift > 0 ? "smaller" : "larger")}." : $"Right. Every height becomes {Math.Abs(lift)} {(lift > 0 ? "more" : "less")}: the graph moves {Math.Abs(lift)} units {(lift > 0 ? "up" : "down")}.";
        void Follow() { tx.Value = put[move.Index].x; ty.Value = put[move.Index].y; }
        void Put(double a, double b)
        {
            int i = move.Index; if (!Working(4) || Placed(i)) return; put[i] = (a, b); Follow(); var t = Goes(i, own.P, own.Q);
            if (Placed(i)) { Message = What(i) + (Enumerable.Range(0, 4).All(Placed) ? " All four are right. Record them." : " Now choose another new graph."); return; }
            Message = i == 0 ? "Compare `x` and `-x`. Which mirror changes the sign of `x`, but not the height?" : i == 1 ? "The minus sign is in front of `f(x)`. So the height changes its sign, and `x` stays the same."
                : i == 2 ? (Math.Abs(a - (own.P + shift)) < 1e-6 ? $"Careful. T is at `x = {Num(own.P)}`. Which `x` makes `x {Signed(shift)}` equal to {Num(own.P)}?" : $"Find the `x` that makes `x {Signed(shift)}` equal to {Num(own.P)}. The height does not change.") : "Here the number is added after `f(x)`. So only the height changes.";
        }

        // ---- the parts of the x-axis in tasks 1 and 2
        void Flag(int i, double v)
        {
            int n = Flags; if (n == 0) return; v = Math.Min(i < n - 1 ? flag[i + 1] - 0.5 : 6.5, Math.Max(i > 0 ? flag[i - 1] + 0.5 : -6.5, v)); flag[i] = v; at[i].Value = v;
        }
        bool True(double v) { double a = now.F(v), b = now.G(v); return view == 0 ? a >= b - 1e-9 : a * b < -1e-9; }
        bool Border(double v) => view == 0 ? Math.Abs(now.F(v) - now.G(v)) < 1e-9 : Math.Abs(now.F(v) * now.G(v)) < 1e-9;
        NumberLine Marked
        {
            get
            {
                var line = new NumberLine(); int n = Flags; bool full = belong.Index == 1;
                foreach (int i in marked) if (i <= n) line = line.Or(new NumberLine(i == 0 ? double.NegativeInfinity : flag[i - 1], full, i == n ? double.PositiveInfinity : flag[i], full));
                return line;
            }
        }
        /// <summary>The parts as a person writes them: x ≤ −1 or 2 ≤ x ≤ 3.</summary>
        static string Write(NumberLine line) => string.Join(" \"or\" ", line.Pieces.Select(p => double.IsInfinity(p.Low) && double.IsInfinity(p.High) ? "x elem RR" : double.IsInfinity(p.Low) ? $"x {(p.WithHigh ? "<=" : "<")} {Num(p.High)}" : double.IsInfinity(p.High) ? $"x {(p.WithLow ? ">=" : ">")} {Num(p.Low)}" : $"{Num(p.Low)} {(p.WithLow ? "<=" : "<")} x {(p.WithHigh ? "<=" : "<")} {Num(p.High)}"));
        /// <summary>Puts the flags and the parts in the right places.</summary>
        void Solve(int which)
        {
            view = which; var all = which == 0 ? new[] { now.X1, now.X2 } : new[] { now.R, now.S, now.Zero }.OrderBy(v => v).ToArray(); marked.Clear(); belong.Index = which == 0 ? 1 : 0;
            for (int i = 0; i < all.Length; i++) { flag[i] = all[i]; at[i].Value = all[i]; }
            for (int i = 0; i <= all.Length; i++) if (True(i == 0 ? all[0] - 1 : i == all.Length ? all[i - 1] + 1 : (all[i - 1] + all[i]) / 2)) marked.Add(i);
        }
        /// <summary>The first place where the learner's parts and the truth differ. Places in the picture come first, and end points last.</summary>
        bool Differs(out double v)
        {
            var line = Marked; foreach (double c in Enumerable.Range(-27, 55).Select(i => i / 4.0).OrderBy(c => Border(c) || flag.Take(Flags).Any(e => Math.Abs(e - c) < 1e-9) ? 4 : (Math.Max(Math.Abs(now.F(c)), Math.Abs(now.G(c))) > now.High ? 2 : 0) + (c * 2 % 1 == 0 ? 0 : 1))) if (line.Has(c) != True(c)) { v = c; return true; }
            v = 0; return false;
        }
        string Mistake(double v)
        {
            string a = Num(now.F(v), 2), b = Num(now.G(v), 2), here = $"Look at `x = {Num(v)}`. "; bool yes = True(v);
            if (view == 0) return here + (Border(v) ? $"Both animals are at {Metres(now.F(v))}. `f(x) >= g(x)` is also true when the heights are equal, so the end points belong." : $"The dolphin is at {Metres(now.F(v))} and the gannet at {Metres(now.G(v))}. " + (yes ? "Here `f(x) >= g(x)` is true, but you did not mark this place." : "Here `f(x) >= g(x)` is not true, but you marked this place."));
            return here + (Border(v) ? "One of the animals is exactly at the surface, so the product is 0. `0 < 0` is not true, so the end points do not belong." : $"`f(x) * g(x) = {a} * {(now.G(v) < 0 ? $"({b})" : b)}`. " + (yes ? "This is negative, but you did not mark this place." : "This is positive, but you marked this place."));
        }

        // ---- the learner's work
        protected override void Clear() { view = -1; secret = playing = false; said = null; marked.Clear(); }
        protected override void Resume()
        {
            now = own; view = task; secret = playing = false; said = null; marked.Clear(); bool ready = done[task]; x.Value = task == 2 ? own.X1 : task == 4 ? own.P - 1 : own.P; k.Value = 0;
            if (task < 2 && ready) Solve(task); else if (task < 2) { double[] start = task == 0 ? new[] { -6.5, 6.5 } : new[] { -6.5, 0, 6.5 }; for (int i = 0; i < start.Length; i++) { flag[i] = start[i]; at[i].Value = start[i]; } belong.Index = 0; }
            if (task == 2 && ready) x.Value = own.Middle; if (task == 3 && ready) k.Value = own.Q; if (task == 4 && !ready) { for (int i = 0; i < 4; i++) if (!Placed(i)) put[i] = (0, -4.5); }
            Follow(); Message = ready ? task == 4 ? "All five tasks are recorded. Answer the questions." : "This task is recorded. Go to the next task." : $"Task {task + 1} of 5. " + new[]
            {
                "Where is `f(x) >= g(x)`? There the dolphin is as high as the gannet, or higher. Drag the two flags to the places where this changes. Then tap the parts where it is true.",
                "Where is `f(x) * g(x) < 0`? There one animal is above the water and the other one is under it. Drag the three flags to the places where this changes. Then tap the parts where it is true.",
                "A rope PQ hangs straight down between the two graphs. Move `x` between A and B. Where is the rope longest?",
                "The green line is the level `k`. The dolphin is at this level where `f(x) = k`. Move the line until there is exactly one such place.",
                "T is the turning point of `f`. Where does it go in each new graph? Drag T' to the right place, for all four."
            }[task];
        }

        string Strip()
        {
            if (said != null) return said;
            if (Flags > 0) return marked.Count == 0 ? $"{Tasks[view]} for which `x`?" : $"`{Write(Marked)}`";
            if (view == 2) return $"`PQ = f(x) - g(x) = {Poly("x", now.A, now.B - now.M, now.C - now.K)}`";
            if (view == 3) { int n = Count; return $"`f(x) = {Num(k.Value)}` has {(n == 0 ? "no real roots" : n == 1 ? "one root" : "two roots")}"; }
            return view == 4 ? move.Picked : now.Line ? $"`f(x) = {now.TextF}` and `g(x) = {now.TextG}`" : $"`f(x) = {now.TextF}`";
        }
        double Under => (k.Value - now.Q) / now.A.Value;                       // the square of the distance from the axis of symmetry to a root
        int Count => Math.Abs(Under) < 1e-9 ? 1 : Under < 0 ? 0 : 2;

        protected override void Tick(double dt)
        {
            double Wide = now.Wide, High = now.High; plane.Window(-Wide, Wide, -High, High); plane.Fill(70, 64); bool roomy = Scene.ScreenHigh > 450; int n = Flags;
            if (playing) { double to = x.Value + dt * 2.4; if (to >= now.S + 1) { to = now.S + 1; playing = false; } x.Value = to; }
            double v = x.Value, a = now.F(v), b = now.G(v); bool both = now.Line && view < 3;
            Swim(dolphin, view != 3, v, a, 2 * now.A.Value * v + now.B.Value); Swim(gannet, both, v, b, now.M.Value); g.Visible = both;
            // one place on each graph for its letter, far from the other graph
            nameF.To(now.P, now.Q); double far = -1; for (double c = -6; c <= 6; c += 0.5) if (Math.Abs(now.F(c)) < 4 && Math.Abs(c - now.P) > 1.4) { double d = both ? Math.Abs(now.F(c) - now.G(c)) : c; if (d > far) { far = d; nameF.To(c, now.F(c)); nameF.Side = c > now.P ? 20 : 160; } }
            far = -1; nameG.Visible = both; for (double c = -6; c <= 6; c += 0.5) if (Math.Abs(now.G(c)) < 4) { double d = Math.Min(5, Math.Abs(now.F(c) - now.G(c))) + Math.Abs(c) * 0.1; if (d > far) { far = d; nameG.To(c, now.G(c)); } }
            for (int i = 0; i < 2; i++) { double c = i == 0 ? now.X1 : now.X2; if (both && view != 1) meet[i].To(c, now.F(c)); else Away(meet[i]); meet[i].Name.Visible = both && view != 1; }

            for (int i = 0; i < 4; i++)
            {
                bool on = n > 0 && i <= n, yes = on && marked.Contains(i); double low = i == 0 ? -Wide : flag[i - 1], high = i >= n ? Wide : flag[i]; bands[i].Visible = on; bars[i].Visible = yes; if (!on) continue;
                bands[i].Set(new[] { plane.At(low, -High, 1), plane.At(low, High, 1), plane.At(high, High, 1), plane.At(high, -High, 1) }, new[] { 0, 1, 2, 0, 2, 3 }); bands[i].Colour = yes ? Good : Slate; bands[i].Alpha = yes ? 0.32 : i % 2 == 0 ? 0.06 : 0.14; if (yes) bars[i].To((low, 0), (high, 0));
            }
            for (int i = 0; i < 3; i++)
            {
                bool on = i < n; posts[i].Visible = on; if (on) posts[i].To((flag[i], -High), (flag[i], High)); bool end = on && marked.Contains(i) != marked.Contains(i + 1); if (end || on && marked.Contains(i)) ends[i].To(flag[i], 0); else Away(ends[i]); ends[i].Open = belong.Index == 0;
                flags[i].Visible = on && Working(view); if (on) plane.Put(flags[i], flag[i], -High + 0.5);
            }
            bool between = view == 2 && Math.Abs(a - b) > 1e-6; rope.Visible = between; if (between) rope.To((v, Math.Max(-High, Math.Min(High, b))), (v, Math.Max(-High, Math.Min(High, a))));
            bool p = between && plane.Inside(v, a), q = between && plane.Inside(v, b); if (p) spotP.To(v, a); else Away(spotP); if (q) spotQ.To(v, b); else Away(spotQ); spotP.Name.Visible = p; spotQ.Name.Visible = q;
            long_.Visible = between && p && q && !secret && roomy; long_.Text = Metres(Math.Abs(a - b)); long_.To(v, (a + b) / 2); gripX.Visible = Working(2); plane.Put(gripX, v, 0);

            level.Visible = view == 3; level.To((-Wide, k.Value), (Wide, k.Value)); gripK.Visible = Working(3); plane.Put(gripK, -Wide + 0.6, k.Value); double half = Math.Sqrt(Math.Max(0, Under));
            for (int i = 0; i < 2; i++) { double c = now.P + (i == 0 ? -half : half); if (view == 3 && !secret && Count > i && Math.Abs(c) <= 7.5) roots[i].To(c, k.Value); else Away(roots[i]); }

            bool moved = view == 4, seen = moved && (Looking ? !secret : Placed(move.Index)); if (moved) top.To(now.P, now.Q); else Away(top); top.Name.Visible = moved; top.Name.Side = now.A.Value < 0 ? 90 : -90;
            image.Visible = seen; var t = Goes(move.Index, now.P, now.Q); if (seen) topImage.To(t.x, t.y); else Away(topImage); topImage.Name.Visible = seen; topImage.Name.Side = (now.A.Value < 0) != (move.Index == 1) ? 90 : -90;
            var to2 = Goes(move.Index, v, a); double slope = 2 * now.A.Value * v + now.B.Value; Swim(twin, seen, to2.x, to2.y, move.Index < 2 ? -slope : slope); gripT.Visible = Working(4) && !Placed(move.Index); plane.Put(gripT, put[move.Index].x, put[move.Index].y);
        }
        /// <summary>The animals are in front of the plane, a little nearer to its middle, so that they still cover their own point of the graph.</summary>
        void Swim(Prop animal, bool on, double at, double up, double slope)
        {
            animal.Visible = on && plane.Inside(at, up); if (!animal.Visible) return; double near = 1 - Front / Math.Max(4, Scene.Distance);
            animal.At = plane.At(at * near, up * near) + plane.Face * Front; animal.Turn = new V3(0, 0, Math.Atan(slope) * 180 / Math.PI);
        }

        protected override Cell[] Measure()
        {
            if (Looking) { Message = "Go back to your tasks first."; return null; }
            if (done[task]) { Message = "This task is recorded already."; return null; }
            playing = false; string next = " Go to the next task.", answer, see;
            if (task < 2)
            {
                if (marked.Count == 0) { Message = "First tap the parts of the picture where it is true."; return null; }
                if (Differs(out double v)) { Message = Mistake(v); x.Value = v; return null; }
                Solve(task); answer = $"`{Write(Marked)}`"; see = task == 0 ? "The graph of `f` is above `g`, or they meet" : "One graph is above the `x`-axis and the other one is under it";
                Message = (task == 0 ? "Recorded. The ends are the `x`-values of A and B, where `f(x) = g(x)`." : "Recorded. The ends are the `x`-intercepts of `f` and `g`. There a sign changes.") + next;
            }
            else if (task == 2)
            {
                double v = x.Value, d = now.F(v) - now.G(v); if (v <= now.X1 || v >= now.X2) { Message = "Keep `x` between A and B."; return null; }
                if (Math.Abs(v - now.Middle) > 1e-9) { x.Set(v); Message = $"Here PQ is {Metres(Math.Abs(d))}. There is a place between A and B where it is longer. Try both sides."; return null; }
                answer = $"`PQ = {Num(d, 3)}` at `x = {Num(v)}`"; see = $"`PQ = {Poly("x", now.A, now.B - now.M, now.C - now.K)}`"; Message = $"Recorded. The formula of PQ is a parabola too. Its turning point is at `x = {Num(v)}`, and that gives the longest PQ." + next;
            }
            else if (task == 3)
            {
                if (Count != 1) { Message = Count == 0 ? $"The dolphin never comes to the level {Metres(k.Value)}, so there are no real roots. Which level does it touch only once?" : $"The dolphin is at the level {Metres(k.Value)} twice, so there are two roots. Which level does it touch only once?"; return null; }
                string q = Num(now.Q); answer = $"One: `k = {q}`. Two: `k < {q}`. None: `k > {q}`"; see = "The line `y = k` meets `f` once at the turning point"; Message = $"Recorded. The highest point of `f` is `{q}`. Lower levels give two roots, and higher levels give none." + next;
            }
            else
            {
                int left = Enumerable.Range(0, 4).Count(i => !Placed(i)); if (left > 0) { Message = $"There {(left == 1 ? "is" : "are")} still {left} new graph{(left == 1 ? "" : "s")} to do. Choose one, and drag T' to its place."; return null; }
                answer = string.Join(", ", Enumerable.Range(0, 4).Select(i => { var t = Goes(i, now.P, now.Q); return $"`{Point(t.x, t.y)}`"; })); see = $"{string.Join(", ", move.Options.Select(o => o.Replace("y = ", "")))}, with `T{Point(now.P, now.Q)}`"; Message = "All five tasks are recorded. Answer the questions.";
            }
            done[task] = true; return new Cell[] { Tasks[task], answer, see };
        }

        // ---- the questions
        Action Pose(Pair p, int what, bool answer, string say, string strip = null, double place = double.NaN, double height = 0) => Look(say, () =>
        { now = p; view = what; secret = !answer; said = strip; x.Value = double.IsNaN(place) ? p.P + (what == 4 ? -1 : 0) : place; k.Value = height; if (what == 0 || what == 1) Solve(what); });

        void Ask()
        {
            var p = asked; string F = p.TextF, G = p.TextG, both = $"`f(x) = {F}` and `g(x) = {G}`"; string A = $"`A{Point(p.X1, p.F(p.X1))}`", B = $"`B{Point(p.X2, p.F(p.X2))}`"; string a1 = Num(p.X1), b1 = Num(p.X2);
            Questions.Add(new Question
            {
                Concept = "Where f(x) ≥ g(x)", Marks = 2, Level = 2, Ask = $"The graphs of {both} meet at {A} and {B}. For which values of `x` is `f(x) >= g(x)`?",
                Reply = Reply.Interval($"x <= {a1} or x >= {b1}"), Slips = { new Slip { Code = "other-part", Typed = () => $"{a1} <= x <= {b1}", Help = "This parabola opens upwards. Between A and B, which graph is higher?" }, new Slip { Code = "used-y-values", Typed = () => $"{Num(Math.Min(p.F(p.X1), p.F(p.X2)))} <= x <= {Num(Math.Max(p.F(p.X1), p.F(p.X2)))}", Help = "You used the `y`-values of A and B. The question asks for values of `x`." } },
                Working = () => new[] { "`f` is above `g` to the left of A and to the right of B. At A and B they are equal.", $"`x <= {a1}` or `x >= {b1}`" },
                Show = Pose(p, -1, false, "Now the dolphin dives, and its path opens upwards. Move `x` and compare the two heights.", both), Prove = Pose(p, 0, true, "In the green parts the dolphin is as high as the gannet, or higher.")
            });
            var cut = new[] { p.R, p.S, p.Zero }.OrderBy(v => v).ToArray(); bool first = p.F(cut[0] - 1) * p.G(cut[0] - 1) < 0; string c0 = Num(cut[0]), c1 = Num(cut[1]), c2 = Num(cut[2]);
            string right = first ? $"x < {c0} or {c1} < x < {c2}" : $"{c0} < x < {c1} or x > {c2}", wrong = first ? $"{c0} < x < {c1} or x > {c2}" : $"x < {c0} or {c1} < x < {c2}";
            Questions.Add(new Question
            {
                Concept = "Where f(x)·g(x) < 0", Marks = 3, Level = 3, Ask = $"Again {both}. For which values of `x` is `f(x) * g(x) < 0`?",
                Reply = Reply.Interval(right), Slips = { new Slip { Code = "same-signs", Typed = () => wrong, Help = "There the two graphs are on the same side of the `x`-axis, so the product is positive." }, new Slip { Code = "only-f", Typed = () => $"{Num(p.R)} < x < {Num(p.S)}", Help = "There `f(x) < 0`. But where is `g(x)` negative? The product is negative only when the signs differ." } },
                Working = () => new[] { $"`f(x) = 0`: `{Factor("x", (int)p.R)}{Factor("x", (int)p.S)} = 0`, so `x = {Num(p.R)}` or `x = {Num(p.S)}`", $"`g(x) = 0`: `x = {Num(p.Zero)}`", $"One graph is above the `x`-axis and the other one under it for `{right.Replace(" or ", "` or `")}`" },
                Show = Pose(p, -1, false, "Where is one animal above the water and the other one under it? Find the three places where an animal goes through the surface.", both), Prove = Pose(p, 1, true, "In the green parts one animal is above the water and the other one is under it.")
            });
            string far = Poly("x", -p.A, p.M - p.B, p.K - p.C); double mid = p.Middle, most = p.G(mid) - p.F(mid);
            var distance = new Question
            {
                Concept = "Formula for the distance PQ", Marks = 2, Level = 2, Ask = $"Again {both}, which meet at {A} and {B}. P lies on `f` and Q lies on `g`, with the same `x`, between A and B. Write the length of PQ in terms of `x`, in the simplest form.",
                Reply = Reply.Expression(far, Form.NoBrackets), Slips = { new Slip { Code = "lower-minus-upper", Typed = () => Poly("x", p.A, p.B - p.M, p.C - p.K), Help = "That is negative between A and B, and a length can't be negative. Which graph is higher there?" }, new Slip { Code = "brackets", Typed = () => Poly("x", -p.A, p.M + p.B, p.K + p.C), Help = "You subtract all of `f(x)`. Put it in brackets, and then change the sign of every term." } },
                Working = () => new[] { $"Between A and B, `g` is higher: `PQ = g(x) - f(x) = {G} - ({F})`", $"`PQ = {far}`" },
                Show = Pose(p, 2, false, "The rope PQ goes from the lower graph to the upper graph. Which one is higher between A and B?", both, Math.Floor(p.Middle)), Prove = Pose(p, 2, true, "Move `x`, and compare the reading PQ with your formula.", $"`PQ = {far}`", mid)
            };
            Questions.Add(distance);
            Questions.Add(new Question
            {
                Concept = "The longest PQ", Marks = 2, Level = 3, Ask = "Calculate the longest length of PQ between A and B, for the same `f` and `g`.",
                Reply = Reply.Exact(Num(most)), Follow = () => FromOwn(distance), Slips = { new Slip { Code = "gave-x", Typed = () => Num(mid), Help = "That is the `x` where PQ is longest. Now find the length there." }, new Slip { Code = "used-f", Typed = () => Num(Math.Abs(p.Q)), Help = "That belongs to the turning point of `f`. Use the turning point of your formula for PQ." } },
                Working = () => new[] { $"`PQ = {far}` has its turning point at `x = -({Num((p.M - p.B).Value)})/(2(-1)) = {Num(mid)}`", $"`PQ = {Num(most)}`" },
                Show = Pose(p, 2, false, "The formula for PQ is a parabola that opens downwards. Where is its highest point?", both, p.X1 + 0.5), Prove = Pose(p, 2, true, "The rope is longest here, exactly in the middle between A and B.", $"`PQ = {far}`", mid)
            });

            int ha = Side(), hp = One(1, 2), hq = -ha * One(1, 2, 3, 4), h0 = hq + ha * hp * hp; string H = Parabola(ha, hp, hq), side = ha > 0 ? ">" : "<", back = ha > 0 ? "<" : ">"; var h = new Pair { A = ha, B = -2 * ha * hp, C = h0, M = 0, K = 0, Line = false };
            Reply Level(string s) { var r = Reply.Interval(s); r.Hint = "such as −1 < k ≤ 4"; r.Keys = new[] { "k", "<", "≤", ">", "≥", "or", "−" }; return r; }
            Questions.Add(new Question
            {
                Concept = "Two roots for f(x) = k", Marks = 1, Level = 2, Ask = $"Now `f(x) = {H}`. For which values of `k` does `f(x) = k` have two different real roots?",
                Reply = Level($"k {side} {hq}"), Slips = { new Slip { Code = "no-roots", Typed = () => $"k {back} {hq}", Help = "A line `y = k` on that side of the turning point does not meet the graph at all." }, new Slip { Code = "equal-roots", Typed = () => $"k {side}= {hq}", Help = $"At `k = {hq}` the line touches the turning point, so there is only one root." } },
                Working = () => new[] { $"The turning point is `{Point(hp, hq)}`, and the graph opens {(ha > 0 ? "upwards" : "downwards")}. The line `y = k` must be {(ha > 0 ? "above" : "under")} it: `k {side} {hq}`" },
                Show = Pose(h, 3, false, "The green line is `y = k` for one value of `k`. Imagine that it moves up and down. How many times does it meet the graph?", $"`f(x) = {H}`", 0, ha * 4.5), Prove = Pose(h, 3, true, "This level meets the graph twice.", $"`f(x) = {H}`", 0, hq + 2 * ha)
            });
            Questions.Add(new Question
            {
                Concept = "Two positive roots for f(x) = k", Marks = 2, Level = 4, Ask = $"Again `f(x) = {H}`. For which values of `k` does `f(x) = k` have two different positive roots?",
                Reply = Level($"{Math.Min(hq, h0)} < k < {Math.Max(hq, h0)}"), Slips = { new Slip { Code = "all-roots", Typed = () => $"k {side} {hq}", Help = "Those values give two roots, but one of them can be negative. Where does the graph cut the `y`-axis?" } },
                Working = () => new[] { $"Two roots: `k {side} {hq}`. The `y`-intercept of `f` is `{h0}`.", $"Both roots are to the right of the `y`-axis for `{Math.Min(hq, h0)} < k < {Math.Max(hq, h0)}`" },
                Show = Pose(h, 3, false, "A root is positive when it is to the right of the `y`-axis. This level has one positive root and one negative root.", $"`f(x) = {H}`", 0, ha * 4.5), Prove = Pose(h, 3, true, "Both roots are to the right of the `y`-axis.", $"`f(x) = {H}`", 0, hq + ha * hp * hp * 0.5)
            });
            int m = One(2, 3, 4, 5), u = One(2, 3, 4, 5); while (u == m) u = One(2, 3, 4, 5); bool leftwards = Side() > 0, up = Side() > 0; string sx = leftwards ? "+" : "-", sy = up ? "+" : "-";
            string mirrorY = "reflection in the `y`-axis", mirrorX = "reflection in the `x`-axis", go = leftwards ? "left" : "right", not = leftwards ? "right" : "left", rise = up ? "up" : "down", fall = up ? "down" : "up";
            Questions.Add(new Question
            {
                Concept = "What a change in f(x) does", Marks = 2, Level = 1, Ask = "You have the graph of a function `f`. What must you do with it to get each new graph?",
                Gaps = new Gaps
                {
                    Heads = new[] { "New graph", "What happens to the graph of `f`" }, Rows = new[] { "`y = f(-x)` | [0]", "`y = -f(x)` | [1]", $"`y = f(x {sx} {m})` | [2]", $"`y = f(x) {sy} {u}` | [3]" },
                    All = new[] { new Gap(mirrorY, mirrorX, "reflection in the line `y = x`") { Help = "`f(-x)` changes the sign of `x`, and not the height." }, new Gap(mirrorX, mirrorY, "reflection in the line `y = x`") { Help = "`-f(x)` changes the sign of the height." }, new Gap($"{m} units to the {go}", $"{m} units to the {not}", $"{m} units {rise}") { Help = $"Which `x` makes `x {sx} {m}` equal to 0? The point at `x = 0` goes there." }, new Gap($"{u} units {rise}", $"{u} units {fall}", $"{u} units to the {go}") { Help = "The number is outside the brackets, so it changes the height." } }
                },
                Why = $"A change inside the brackets works on `x`: `f(-x)` is a reflection in the `y`-axis, and `f(x {sx} {m})` moves the graph to the {go}. A change outside works on `y`: `-f(x)` is a reflection in the `x`-axis, and the number `{sy} {u}` moves the graph {rise}.",
                Show = Pose(own, 4, false, "Is the change inside the brackets, at `x`, or outside, at the height? Inside moves points left or right. Outside moves them up or down.", "`y = f(x)`"), Prove = Pose(own, 4, true, "The red graph is a new graph of the dolphin's jump. Choose the others too. The two dolphins show where a point goes.")
            });
            int tp = One(1, 2, 3, 4) * Side(), tq = One(2, 3, 4, 5) * Side(), px = leftwards ? tp - m : tp + m, qy = up ? tq + u : tq - u; string fresh = $"`y = f(x {sx} {m}) {sy} {u}`";
            Questions.Add(new Question
            {
                Concept = "New turning point", Marks = 2, Level = 2, Ask = $"The turning point of a parabola `f` is `T{Point(tp, tq)}`. Write down the turning point of {fresh}.",
                Reply = Reply.Point($"({px} ; {qy})"), Slips = { new Slip { Code = "wrong-direction", Typed = () => $"({(leftwards ? tp + m : tp - m)} ; {qy})", Help = $"Your `y` is right. Which `x` makes `x {sx} {m}` equal to {tp}?" }, new Slip { Code = "changed-places", Typed = () => $"({(up ? tp + u : tp - u)} ; {(leftwards ? tq + m : tq - m)})", Help = "The number inside the brackets changes `x`, and the number outside changes `y`." } },
                Working = () => new[] { $"{m} units to the {go}: `x = {tp} {(leftwards ? "-" : "+")} {m} = {px}`", $"{u} units {rise}: `y = {tq} {sy} {u} = {qy}`, so the point is `({px} ; {qy})`" },
                Show = Pose(own, 4, false, "T is the turning point of the dolphin's own jump. In your question, which number moves T left or right, and which number moves it up or down?", "`y = f(x)`")
            });
        }

        /// <summary>The longest PQ from the learner's own formula, if that formula has a highest value.</summary>
        static Reply FromOwn(Question q)
        {
            if (!q.Closed || q.Got > 0) return null;
            try
            {
                var e = Expr.Read(q.Typed.Substring(q.Typed.IndexOf('=') + 1)); double C = e.At(_ => 0), up = e.At(_ => 1), down = e.At(_ => -1), a = (up + down) / 2 - C, b = (up - down) / 2;
                if (!Expr.Real(a) || !Expr.Real(b) || a > -1e-9 || Math.Abs(e.At(_ => 3) - (9 * a + 3 * b + C)) > 1e-6) return null; double most = C - b * b / (4 * a); return most > 0 ? Reply.Exact(Num(most, 6), rounded: 2) : null;
            }
            catch (MathError) { return null; }
        }
    }
}
