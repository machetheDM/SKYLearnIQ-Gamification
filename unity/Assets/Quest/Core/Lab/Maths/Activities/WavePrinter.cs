using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A machine that prints waves on cloth: y = a sin k(x + p) + q, and the same with cos and tan. The learner sets it so that its pen
    /// follows the pattern that a customer ordered. x is the angle through which the wheel of the machine has turned, and y is in centimetres.
    /// </summary>
    public class WavePrinter : MathsActivity
    {
        const string InkA = "F87171", InkK = "FBBF24", InkP = "7DB4FF", InkQ = "4ADE9C", Thread = "B91C1C", Other = "1D4ED8", Card = "94A3B8"; const double Mid = 3.98, Unit = 14 / 360.0;
        class Wave
        {
            public string F = "sin"; public double A = 1, K = 1, P, Q;
            public double At(double x) => A * Value(F, K * (x + P)) + Q;
            /// <summary>As a person writes it, with a colour for each number when asked: 2cos 2(x + 30°) - 1.</summary>
            public string Text(bool ink = false)
            {
                string I(string c, string v) => ink ? $"col({c} ; {v})" : v; double a = Math.Abs(A), q = Math.Abs(Q); string k = K == 1 ? "" : K == 0.5 ? I(InkK, "1/2") + " " : I(InkK, Num(K)), x = P == 0 ? (K == 1 ? " x" : $" {k}x") : $"{(K == 1 ? "" : " " + k)}(x {(P > 0 ? "+" : "-")} {I(InkP, Num(Math.Abs(P)) + "°")})";
                return (A < 0 ? "-" : "") + (a == 1 ? "" : I(InkA, Num(a))) + F + x + (Q == 0 ? "" : $" {(Q > 0 ? "+" : "-")} {I(InkQ, Num(q))}");
            }
            public double Period => (F == "tan" ? 180 : 360) / K;
        }
        Wave[] orders; int round; bool asking, done, waveHidden; Wave shown = new Wave(), second; double pen = -180;
        Plane cloth; Curve print, card; readonly Outline[] gaps = new Outline[13]; readonly Spot[] marks = new Spot[4]; Name nameF, nameG; LabSlider a, k, p, q; Prop machine;

        public override string Id => "wave-printer";
        public override string Title => "The pattern printer";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Set a machine that prints waves on cloth, and find out what `a`, `k`, `p` and `q` do in `y = a sin k(x + p) + q`.";
        public override string[] Method => new[]
        {
            "A workshop in Makhanda prints wave patterns on cloth. The grey dashed line is the pattern that a customer ordered.",
            "Read the marked points first. How high and how low does the pattern go? After how many degrees does it repeat?",
            "Set the sliders so that the red print covers the dashed pattern. Then record the order.",
            "Compare the rows of your table: how does the period follow from `k`?"
        };
        public override string Model => "The pen moves at a steady speed from left to right. A real machine can't print the graph of `tan` near its asymptotes, because the pen would have to go up without end. Here the thread stops at the edge of the cloth.";
        public override string[] DataSheet => new[] { "`y = a sin k(x + p) + q` and `y = a cos k(x + p) + q`: the amplitude is the size of `a`, and the period is `(360°)/k`", "`y = a tan k(x + p) + q`: the period is `(180°)/k`, and there is no amplitude" };

        protected override void Build()
        {
            Scene.Room = "TrigonometryWorkshop"; machine = Scene.Add("TrigonometryPrinter");
            cloth = new Plane(Scene, -180, 180, -4.2, 4.2, Unit, 1, new V3(0, Mid, 0)) { StepX = 30, StepY = 1, TextX = v => $"{Num(v)}°", Board = "FEFAF0", BoardAlpha = 1 };
            for (int i = 0; i < gaps.Length; i++) { gaps[i] = cloth.Line(Grey); gaps[i].Dashed = true; gaps[i].Pixels = 2; }
            print = cloth.Curve(Thread, x => shown.At(x)); print.Pixels = 4.5; card = cloth.Curve(Card, x => second.At(x)); card.Pixels = 4;
            for (int i = 0; i < 4; i++) { marks[i] = cloth.Spot(Ink, 0, 0, "A"); marks[i].Pixels = 4.5; }
            nameF = cloth.Name("`f`", 0, 0, 60, Thread); nameG = cloth.Name("`g`", 0, 0, 60, Other);

            a = Slider("a", "`a`: how tall the wave is", -3, 3, 0.5, 1); k = Slider("k", "`k`: how many waves fit in one turn", 0.5, 3, 0.5, 1); p = Slider("p", "`p`: moves the wave left or right", -90, 90, 15, 0, "°"); q = Slider("q", "`q`: moves the wave up or down", -2, 2, 0.5, 0);
            a.Changed = () => { if (a.Value == 0) a.Value = a.Step; };                 // with a = 0 there is no wave
            a.Visible = () => asking || Free || round < 2; k.Visible = () => asking || Free || round > 0; p.Visible = () => asking || Free || round == 1; q.Visible = () => asking || Free || round != 1;
            Button("next", "Next order", () => { round++; Begin(); }, true).Visible = () => !asking && Table.Rows.Count > round && round < 2;
            Button("back", "Back to the orders", () => { asking = false; Begin(); }, true).Visible = () => asking;
            Formula = () => waveHidden ? "`y = ?`" : $"`{(asking && second != null ? "f(x)" : "y")} = {shown.Text(true)}`";
            Read("Period", () => waveHidden || asking ? "?" : $"{Num(shown.Period)}°"); Read("From lowest to highest", () => waveHidden || asking ? "?" : shown.F == "tan" ? "no limit" : $"`{Num(shown.Q - Math.Abs(shown.A))}` to `{Num(shown.Q + Math.Abs(shown.A))}`");
            Table.Columns = new[] { new Column("Order"), new Column("`a`", "", 1), new Column("`k`", "", 1), new Column("`p`", "°", 0), new Column("`q`", "", 1), new Column("Period", "°", 0) }; Table.MaxRows = 3;
            double Sign() => Random.Next(2) == 0 ? -1 : 1; int Of(params int[] v) => v[Random.Next(v.Length)];
            orders = new[]
            {
                new Wave { F = "sin", A = Sign() * Of(3, 4, 5) / 2.0, Q = Sign() * Of(1, 2, 3) / 2.0 },
                new Wave { F = "cos", A = Of(4, 5, 6) / 2.0, K = Of(2, 3), P = Sign() * Of(15, 30) },
                new Wave { F = "tan", K = Of(1, 4) / 2.0, Q = Sign() * Of(2, 4) / 2.0 }
            };
            Begin(); Ask();
        }

        bool Free => Table.Rows.Count > 2 && !asking;
        void Set(double av, double kv, double pv, double qv) { a.Value = av; k.Value = kv; p.Value = pv; q.Value = qv; }
        void Begin()
        {
            waveHidden = false; second = orders[round]; shown.F = second.F; Set(1, 1, 0, 0); foreach (var m in marks) m.Visible = false; var o = second;
            // The points that a learner needs: highest, lowest, and where the next wave begins; for tan, two points and the asymptotes.
            if (o.F == "tan") { Mark(0, 0, o.Q); Mark(1, 45 / o.K, o.Q + 1); } else { double top = o.F == "sin" ? (o.A > 0 ? 90 : -90) : 0, first = top / o.K - o.P; Mark(0, first, o.Q + Math.Abs(o.A)); double next = first + 180 / o.K; Mark(1, next > 180 ? first - 180 / o.K : next, o.Q - Math.Abs(o.A)); double again = first + 360 / o.K; if (o.K > 1) Mark(2, again > 180 ? first - 360 / o.K : again, o.Q + Math.Abs(o.A)); }
            Message = Table.Rows.Count > 2 ? "All three orders are printed. Answer the questions, or play with the machine." : round == 0 ? "Order 1: a sine wave. Its highest and lowest points are marked. Find `a` and `q`." : round == 1 ? "Order 2: a cosine wave. How far is it from one highest point to the next? How far has the wave moved from `x = 0`?" : "Order 3: a graph of `tan`. The dashed lines are its asymptotes. How far are they from each other?";
        }
        void Mark(int i, double x, double y) { marks[i].To(x, y); marks[i].Visible = true; marks[i].Name.Text = $"`({Num(x)}° ; {Num(y)})`"; marks[i].Name.Side = y > 0 ? 90 : 270; }

        bool Same(Wave u, Wave v) => Enumerable.Range(0, 40).All(i => { double x = -177.3 + i * 9.1, d = u.At(x) - v.At(x); return double.IsNaN(d) || Math.Abs(d) < 1e-6 * Math.Max(1, Math.Abs(u.At(x))); });

        protected override void Tick(double dt)
        {
            See(Scene, -8.0, 8.0, -0.65, 8.7, 58, 56, 4);
            if (!waveHidden) { shown.A = a.Value; shown.K = k.Value; shown.P = p.Value; shown.Q = q.Value; }
            print.Visible = !waveHidden; card.Visible = second != null; card.Dashed = !asking; card.Colour = asking ? Other : Card; nameF.Visible = nameG.Visible = asking && second != null && !waveHidden;
            if (nameF.Visible) { nameF.To(-150, Math.Max(-4, Math.Min(4, shown.At(-150)))); nameG.To(150, Math.Max(-4, Math.Min(4, second.At(150)))); }
            var t = asking || second == null ? shown : second; bool tan = t.F == "tan" && !(waveHidden && asking); for (int i = 0; i < gaps.Length; i++) { double x = (90 + 180 * (i - 6)) / t.K - t.P; gaps[i].Visible = tan && Math.Abs(x) <= 180; gaps[i].To((x, -4.2), (x, 4.2)); }
            pen += dt * 70; if (pen > 180) pen = -180; double y = shown.At(pen); bool on = !waveHidden && !double.IsNaN(y) && Math.Abs(y) < 4.2;
            machine["Arm"].Move = new V3(pen * Unit, 0, 0); machine["Pen"].Move = new V3(pen * Unit, Mid + (on ? y : Math.Sign(double.IsNaN(y) || waveHidden ? 1 : y) * 4.2), 0);
            Scene.Dots.Clear(); if (on) Scene.Dots.Add(new Dot { At = cloth.At(pen, y, 9), Size = 6 * Scene.Pixel, Alpha = 1, Colour = "F59E0B", Bright = true });
            bool now = !asking && second != null && Table.Rows.Count == round && Same(shown, second); if (now && !done) Message = "The print covers the pattern. Record the order."; done = now;
        }

        protected override Cell[] Measure()
        {
            if (asking) { Message = "Go back to the orders first."; return null; }
            if (Table.Rows.Count > round) { Message = round < 2 ? "This order is recorded. Press Next order." : "All three orders are recorded."; return null; }
            if (!Same(shown, second))
            {
                Message = "The print does not cover the pattern yet. " + (second.F != "tan" && Math.Abs(shown.A) != Math.Abs(second.A) ? "`a`: take half of the distance between the highest and the lowest points." : shown.K != second.K ? $"`k`: the pattern repeats after {Num(second.Period)}°, and your print after {Num(shown.Period)}°." : shown.Q != second.Q ? "`q`: which height is in the middle of the pattern?" : "The shape is right, but it must move left or right, or turn upside down."); return null;
            }
            var row = new Cell[] { $"`{second.F}`", a.Value, k.Value, p.Value, q.Value, shown.Period }; Message = round < 2 ? "Printed and recorded. Press Next order." : "All three orders are printed. Answer the questions."; return row;
        }

        // ---- the questions
        Action Look(string say, Wave f, Wave g = null, bool hide = false, params (double x, double y)[] points) => () => { asking = true; waveHidden = hide; second = g; shown.F = f.F; Set(f.A, f.K, f.P, f.Q); shown.A = f.A; shown.K = f.K; shown.P = f.P; shown.Q = f.Q; foreach (var m in marks) m.Visible = false; for (int i = 0; i < points.Length; i++) Mark(i, points[i].x, points[i].y); Message = say; };

        void Ask()
        {
            int Of(params int[] v) => v[Random.Next(v.Length)]; int Sign() => Random.Next(2) * 2 - 1;
            int k0 = Of(1, 2), k1 = k0 == 1 ? Of(2, 3) : 1; string fewer = k1 > k0 ? (k1 == 2 ? "half as long" : "a third as long") : "twice as long";
            Questions.Add(new Question
            {
                Concept = "What k does", Marks = 1, Level = 1, Uses = new[] { "k" }, Ask = $"In `y = 2sin kx`, `k` changes from {k0} to {k1}. What happens to the graph?",
                Options = new[] { $"One wave becomes {fewer}", k1 > k0 ? $"One wave becomes {(k1 == 2 ? "twice" : "three times")} as long" : "One wave becomes half as long", k1 > k0 ? $"The wave becomes {(k1 == 2 ? "twice" : "three times")} as tall" : "The wave becomes half as tall", "The wave moves to the left" }, Why = $"The period is `(360°)/k`. It changes from {360 / k0}° to {360 / k1}°.",
                Slips = { new Slip { Option = 1, Code = "period-direction", Help = "Count the waves between 0° and 360° before and after." }, new Slip { Option = 2, Code = "k-for-a", Help = "Which number makes the wave taller?" } }, Show = Look("Move the slider k. Count the waves.", new Wave { A = 2, K = k0 }), Prove = Look($"Now k = {k1}.", new Wave { A = 2, K = k1 })
            });
            var w2 = new Wave { F = Of(0, 1) == 0 ? "sin" : "cos", A = Sign() * Of(2, 3), Q = Sign() * Of(1, 2) }; if (Math.Abs(w2.A) + Math.Abs(w2.Q) > 4) w2.Q = Math.Sign(w2.Q); double lo = w2.Q - Math.Abs(w2.A), hi = w2.Q + Math.Abs(w2.A);
            Questions.Add(new Question
            {
                Concept = "Range", Marks = 2, Level = 2, Ask = $"Write down the range of `y = {w2.Text()}`.", Reply = Reply.Interval($"{Num(lo)} <= y <= {Num(hi)}").With("y", "≤", "<", "≥", "∈", "[", ";", "]", "−"),
                Slips = { new Slip { Code = "forgot-q", Typed = () => $"{Num(-Math.Abs(w2.A))} <= y <= {Num(Math.Abs(w2.A))}", Help = "That is the range before the graph moves up or down." } }, Working = () => new[] { $"`{Num(-Math.Abs(w2.A))} <= {(w2.A < 0 ? "-" : "")}{Num(Math.Abs(w2.A))}{w2.F} x <= {Num(Math.Abs(w2.A))}`", $"{(w2.Q > 0 ? "Add" : "Subtract")} {Num(Math.Abs(w2.Q))}: `{Num(lo)} <= y <= {Num(hi)}`" },
                Show = Look("Think of the highest and the lowest value of the sine or cosine first.", w2, null, true), Prove = Look("Read the highest and the lowest points.", w2, null, false, w2.F == "cos" ? new[] { (0.0, w2.At(0)), (180.0, w2.At(180)) } : new[] { (90.0, w2.At(90)), (-90.0, w2.At(-90)) })
            });
            var (pf, pk) = new[] { ("sin", 3.0), ("cos", 0.5), ("tan", 2.0), ("tan", 0.5), ("cos", 4.0), ("tan", 3.0), ("sin", 1.5) }[Random.Next(7)]; double per = (pf == "tan" ? 180 : 360) / pk; string pt = pk == 0.5 ? $"{pf} x/2" : pk == 1.5 ? $"{pf}((3x)/2)" : $"{pf} {Num(pk)}x";
            Questions.Add(new Question
            {
                Concept = "Period", Marks = 1, Level = 1, Unit = "°", Ask = $"Write down the period of `y = {pt}`, in degrees.", Reply = Reply.Exact(Num(per)).With("°", "/"),
                Slips = { new Slip { Code = pf == "tan" ? "period-of-sin" : "period-of-tan", Typed = () => Num(pf == "tan" ? per * 2 : per / 2), Help = pf == "tan" ? "The graph of `y = tan x` repeats after 180°, not 360°." : "The graphs of `sin` and `cos` repeat after 360°." }, new Slip { Code = "times-k", Typed = () => Num((pf == "tan" ? 180 : 360) * pk), Help = "A larger `k` makes the waves shorter. Divide by `k`." } },
                Working = () => new[] { $"`({(pf == "tan" ? 180 : 360)}°)/k = {Num(per)}°`" }
            });
            var w4 = new Wave { F = Of(0, 1) == 0 ? "sin" : "cos", A = Sign() * Of(1, 2, 3), K = Of(2, 3), Q = Sign() * 1 }; bool cos = w4.F == "cos"; double q4 = 90 / w4.K; var (h1, l1) = cos ? (w4.A > 0 ? 0 : 2 * q4, w4.A > 0 ? 2 * q4 : 0) : (w4.A > 0 ? q4 : -q4, w4.A > 0 ? -q4 : q4); double h2 = h1 + 4 * q4 > 180 ? h1 - 4 * q4 : h1 + 4 * q4, top = w4.Q + Math.Abs(w4.A), bottom = w4.Q - Math.Abs(w4.A);
            Questions.Add(new Question
            {
                Concept = "Equation from a graph", Marks = 4, Level = 3, Ask = $"The graph of `y = a {w4.F} kx + q`, with `k > 0`, has highest points at `({Num(h1)}° ; {Num(top)})` and `({Num(h2)}° ; {Num(top)})`, next to each other. One of its lowest points is `({Num(l1)}° ; {Num(bottom)})`. Determine the equation.", Reply = Reply.Equation($"y = {w4.Text()}", "y").With("y", "=", "sin", "cos", "x", "+", "−"),
                Slips =
                {
                    new Slip { Code = "sign-of-a", Typed = () => $"y = {new Wave { F = w4.F, A = -w4.A, K = w4.K, Q = w4.Q }.Text()}", Help = cos ? "Look at `x = 0°`. Is it a highest or a lowest point there?" : "Just to the right of `x = 0°`, does the graph go up or down?" },
                    new Slip { Code = "k-is-one", Typed = () => $"y = {new Wave { F = w4.F, A = w4.A, Q = w4.Q }.Text()}", Help = "How far is it from one highest point to the next? That is the period." },
                    new Slip { Code = "forgot-q", Typed = () => $"y = {new Wave { F = w4.F, A = w4.A, K = w4.K }.Text()}", Help = "Is the middle of the wave on the `x`-axis?" }
                },
                Working = () => new[] { $"Amplitude: `({Num(top)} - {Sub((int)bottom)})/2 = {Num(Math.Abs(w4.A))}`", $"`q = ({Num(top)} + {Sub((int)bottom)})/2 = {Num(w4.Q)}`", $"Period: `{Num(Math.Abs(h2 - h1))}°`, so `k = (360°)/({Num(Math.Abs(h2 - h1))}°) = {Num(w4.K)}`", $"`y = {w4.Text()}`{(w4.A < 0 ? ". `a` is negative, because the graph is upside down." : "")}" },
                Show = Look("These are the three points. Sketch the wave on paper.", w4, null, true, (h1, top), (h2, top), (l1, bottom)), Prove = Look("The graph passes through the three points.", w4, null, false, (h1, top), (h2, top), (l1, bottom))
            });
            string f5 = Of(0, 1) == 0 ? "sin" : "cos"; int s5 = Of(20, 30, 45, 60), up5 = Of(1, 2) * Sign(); bool leftwards = Of(0, 1) == 0; var g5 = new Wave { F = f5, P = leftwards ? s5 : -s5, Q = up5 };
            Questions.Add(new Question
            {
                Concept = "Shift a graph", Marks = 2, Level = 2, Ask = $"The graph of `f(x) = {f5} x` moves {s5}° to the {(leftwards ? "left" : "right")} and {Math.Abs(up5)} {(Math.Abs(up5) == 1 ? "unit" : "units")} {(up5 > 0 ? "up" : "down")}. It becomes the graph of `g`. Write down the equation of `g`.", Reply = Reply.Equation($"y = {g5.Text()}").With("g(x) =", "sin", "cos", "x", "°", "(", ")", "+", "−"),
                Slips = { new Slip { Code = "p-direction", Typed = () => $"y = {new Wave { F = f5, P = -g5.P, Q = up5 }.Text()}", Help = $"Test it at one point: `f` has the value of `x = 0°` at 0°. Where does `g` have it?" }, new Slip { Code = "p-outside", Typed = () => $"y = {f5} x {(leftwards ? "+" : "-")} {s5} {(up5 > 0 ? "+" : "-")} {Math.Abs(up5)}", Help = "The shift to the left or right changes `x`, inside the bracket." } },
                Working = () => new[] { $"{(leftwards ? "Left" : "Right")}: replace `x` by `x {(leftwards ? "+" : "-")} {s5}°`", $"{(up5 > 0 ? "Up: add" : "Down: subtract")} {Math.Abs(up5)}", $"`g(x) = {g5.Text()}`" },
                Show = Look("This is f. Where will its highest point be after the move?", new Wave { F = f5 }), Prove = Look("The blue graph is g. Compare two points that belong together.", new Wave { F = f5 }, g5)
            });
            int six = Random.Next(3); var (fw, gw, range, answer, slip, eq) = six == 0 ? (new Wave { F = "cos" }, new Wave { F = "sin" }, "x elem [-180° ; 180°]", "-135° < x < 45°", "-180° < x < -135° or 45° < x < 180°", "`cos x = sin x`, so `tan x = 1`: `x = 45°` or `x = -135°`") : six == 1 ? (new Wave { F = "sin" }, new Wave { F = "cos", K = 2 }, "x elem [0° ; 180°]", "30° < x < 150°", "0° <= x < 30° or 150° < x <= 180°", "`sin x = 1 - 2sin^2 x`, so `(2sin x - 1)(sin x + 1) = 0`: `x = 30°` or `x = 150°`") : (new Wave { F = "sin" }, new Wave { F = "sin", K = 2 }, "x elem (0° ; 180°)", "60° < x < 180°", "0° < x < 60°", "`sin x = 2sin x cos x`, so `cos x = 1/2`: `x = 60°`");
            Questions.Add(new Question
            {
                Concept = "Where one graph is above the other", Marks = 3, Level = 3, Ask = $"`f(x) = {fw.Text()}` and `g(x) = {gw.Text()}`. For which values of `x` is `f(x) > g(x)`, if `{range}`?", Reply = Reply.Interval(answer).With("x", "<", "≤", "°", "or", "−"),
                Slips = { new Slip { Code = "g-above-f", Typed = () => slip, Help = "Your points are right, but there the graph of `g` is on top." } }, Working = () => new[] { "The graphs cross where " + eq, $"Between or beside these points `f` is above `g`: `{answer}`" },
                Show = Look("The red graph is f, and the blue graph is g. Where is the red one on top? Calculate where they cross.", fw, gw), Prove = Look("Read the crossing points.", fw, gw, false, six == 0 ? new[] { (-135.0, fw.At(-135)), (45.0, fw.At(45)) } : six == 1 ? new[] { (30.0, 0.5), (150.0, 0.5) } : new[] { (60.0, fw.At(60)) })
            });
            var w7 = new Wave { F = Of(0, 1) == 0 ? "sin" : "cos", A = Of(2, 3), Q = Sign() }; double lo7 = w7.Q - w7.A, hi7 = w7.Q + w7.A;
            Questions.Add(new Question
            {
                Concept = "When an equation has no solution", Marks = 3, Level = 4, Ask = $"For which values of `t` does the equation `{w7.Text()} = t` have no solution?", Reply = Reply.Interval($"t < {Num(lo7)} or t > {Num(hi7)}").With("t", "<", ">", "≤", "≥", "or", "−"),
                Slips = { new Slip { Code = "has-solutions", Typed = () => $"{Num(lo7)} <= t <= {Num(hi7)}", Help = "For these values there are solutions. Where does a level line miss the graph?" } }, Working = () => new[] { $"The range of `y = {w7.Text()}` is `{Num(lo7)} <= y <= {Num(hi7)}`.", "The line `y = t` misses the graph above and below this range.", $"`t < {Num(lo7)}` or `t > {Num(hi7)}`" },
                Show = Look("Think of a level line y = t. When does it meet this graph?", w7), Prove = Look("A level line above the highest points or below the lowest points misses the graph.", w7, null, false, w7.F == "cos" ? new[] { (0.0, hi7), (180.0, lo7) } : new[] { (90.0, hi7), (-90.0, lo7) })
            });
        }
    }
}
