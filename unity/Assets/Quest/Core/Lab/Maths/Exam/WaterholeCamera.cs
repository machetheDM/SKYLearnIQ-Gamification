using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// A camera on a rail at a waterhole. It moves too far to the right, then too far back, and so on: its moves are a geometric series with a
    /// negative ratio, and the place where it comes to rest is the sum to infinity. Each move is an arrow on the ground, one row for each move, in
    /// the same scale as the rail. The metre marks, the place of rest and the later moves appear when the questions about them are closed.
    /// </summary>
    public class WaterholeCamera : MathsProblem
    {
        const string ToRight = "1D4ED8", ToLeft = "C2410C", Rest = "047857"; const double Left = -6.9, Long = 13.8, Off = 20; const int Rows = 8;
        static readonly (int a, int top, int low)[] Plans = { (12, -1, 2), (8, -1, 2), (16, -1, 2), (9, -1, 3), (18, -1, 3), (9, -2, 3), (18, -2, 3), (16, -3, 4), (16, -1, 4) };
        static readonly (int k, int u)[] Settings = { (2, 1), (3, 1), (3, 2), (4, 2), (5, 1), (6, 2) };
        int a, t, p, q, s, k, u, c; Fraction r;                 // the first move is a = t + p, then t + q and t + s; in 1.5 and 1.6 the moves are k(x - c) and (x - c)^2, and x = c + u in 1.6
        LabSlider n, x; readonly Shape[] arrows = new Shape[Rows]; Shape links, stop, first, second; Prop cart, giraffe; readonly Sign[] tags = new Sign[4], marks = new Sign[8]; Sign goal; Question letter, sum, path, settings, last;
        double part; bool moving; int mode; string line;        // mode: 0 the moves, 1 the moves in one line, 2 the moves for x, 3 only the place of rest in 1.6

        public override string Id => "exam-patterns-converge-x";
        public override string Title => "The camera at the waterhole";
        public override string Topic => MathsTopic.Patterns;
        public override string Aim => "A camera on a rail moves to the right and to the left, and each move is smaller than the one before. Find out whether a geometric series converges, and use its sum to infinity.";
        public override string[] Problem => new[]
        {
            "At a waterhole in the Pilanesberg, Kagiso puts a camera on a straight rail. When an animal comes to drink, the camera moves along the rail until the animal is in the middle of the picture.",
            "The camera starts at the point O. First it moves too far to the right. Then it moves back to the left, but again too far, and so on. A move to the right is positive, and a move to the left is negative.",
            $"The moves, in metres, form an infinite geometric series: `{Given}`"
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 2.1", "NSC May/June 2024 P1, question 2.1", "NSC May/June 2023 P1, question 2.1", "NSC May/June 2022 P1, question 3.2" };
        public override string Model => "A real camera stops when the next move is too small for its motor. The moves of a real camera are only more or less a geometric series.";
        public override string[] DataSheet => new[] { "`T_n = ar^(n - 1)`", "`S_n = (a(r^n - 1))/(r - 1)`, `r != 1`", "`S_oo = a/(1 - r)`, `-1 < r < 1`" };

        string Plus(int v) => Poly("t", 1, v); string Given => $"({Plus(p)}) + ({Plus(q)}) + ({Plus(s)}) + ...";
        Fraction T(int i) { Fraction v = a; while (--i > 0) v *= r; return v; } Fraction Size => r.Top < 0 ? -r : r; Fraction Halt => a / (1 - r); Fraction Way => a / (1 - Size); Fraction Goal => new Fraction(k * k * u, k - u);
        double Move(int i) => mode < 2 ? T(i).Value : k * (x.Value - c) * Math.Pow((x.Value - c) / k, i - 1);
        double Place(int i) { double v = 0; for (int j = 1; j <= i; j++) v += Move(j); return v; }
        bool Ends => mode < 2 || Math.Abs(x.Value - c) < k; double Limit => mode < 2 ? Halt.Value : mode == 3 ? Goal.Value : k * (x.Value - c) / (1 - (x.Value - c) / k);
        /// <summary>How many moves the learner may see now.</summary>
        int Seen => mode > 1 ? Rows : !letter.Closed ? 3 : !sum.Closed ? 4 : Rows;

        protected override void Build()
        {
            int top, low; (a, top, low) = Plans[Random.Next(Plans.Length)]; r = new Fraction(top, low); do { t = Random.Next(-8, 10); p = a - t; q = (int)T(2).Value - t; s = (int)T(3).Value - t; } while (t == 0 || p == 0 || q == 0 || s == 0 || p + s == 0 || new Fraction(q * q - p * s, p + s) == t);
            (k, u) = Settings[Random.Next(Settings.Length)]; do c = Random.Next(-5, 6); while (c == 0 || c + u == 0 || Math.Abs(c) == k);

            Scene.Room = "PatternsExamWaterhole"; cart = Scene.Add("PatternsExamCamera"); cart.Scale = 1.15; giraffe = Scene.Add("AlgebraGiraffe"); giraffe.Scale = 3.4; Scene.Add("AlgebraHippo", -2.6, 0.03, 8.6).Scale = 1.2;
            for (int i = 0; i < Rows; i++) arrows[i] = Scene.Shape(ToRight); links = Scene.Shape("475569"); stop = Scene.Shape(Rest); first = Scene.Shape(ToRight); second = Scene.Shape(ToLeft);
            for (int i = 0; i < 4; i++) { tags[i] = Scene.Label("", 0, 0, 0); tags[i].Pixels = 14; } for (int i = 0; i < 8; i++) { marks[i] = Scene.Label("", 0, 0, 0, 0.2, "334155"); marks[i].Pixels = 12; } goal = Scene.Label("", 0, 0, 0, 0.2, Rest); goal.Pixels = 14;
            n = Slider("n", "Moves of the camera, `n`", 0, 3, 1, 0, "", () => { moving = false; if (mode == 1 || mode == 3) { mode = 0; line = null; } });
            x = Slider("x", "The setting `x` in question 1.5", c - k - 2, c + k + 2, 0.5, c - 1, "", () => { moving = false; mode = 2; line = null; n.Max = n.Value = Rows; }); x.Visible = () => last.Closed;
            Button("move", "Next move", () => { if (mode == 1 || mode == 3) { mode = 0; line = null; } moving = true; part = 0; }, true).Enabled = () => !moving && n.Value < Seen;
            Button("back", "Back to the moves of question 1.1", () => { mode = 0; line = null; moving = false; n.Value = Math.Min(n.Value, Seen); }).Visible = () => mode > 1; Ask();
            Read("Moves", () => mode == 1 || mode == 3 ? "–" : $"{n.Value}"); Read("Last move", () => mode == 1 || mode == 3 || n.Value < 1 ? "–" : mode == 0 && !letter.Closed ? "?" : Metres(Move((int)n.Value))); Read("Place, from O", () => mode == 1 || mode == 3 ? "–" : mode == 0 && !letter.Closed && n.Value > 0 ? "?" : Math.Abs(Place((int)n.Value)) > Off ? "off the rail" : Metres(Place((int)n.Value)));
            Formula = () => line ?? (mode == 2 ? $"`T_1 = {Num(Move(1), 2)}` and `T_2 = {Num(Move(2), 2)}`" : !letter.Closed ? $"`{Given}`" : $"`{Series(Enumerable.Range(1, Math.Max(3, Math.Min(4, (int)n.Value))).Select(T))}`");
            Message = "Let the camera make its first moves. Each arrow on the ground is one move: blue to the right, and orange to the left.";
        }
        static string Metres(double v) => $"{Quest.Text.Num(v, 2)} m";

        protected override void Pose(double dt)
        {
            int seen = Seen; n.Max = seen; if (n.Value > seen) n.Value = seen; int done = (int)n.Value;
            if (moving) { part += dt / (0.5 + 1.1 * Math.Min(1, Math.Abs(Move(done + 1) / Move(1)))); if (part >= 1) { moving = false; part = 0; n.Value = ++done; if (done == seen && mode == 0) Message = sum.Closed ? "The next moves are too small to see. The camera is almost at rest." : $"These are only the first {seen} moves. The camera goes on."; } }
            bool known = letter.Closed || mode > 1, rows = mode == 0 || mode == 2, ends = mode == 0 ? sum.Closed : mode == 1 ? path.Closed : mode == 3 || Ends && done >= 3;

            // The scale: everything that is shown fits on the rail, from its left end to its right end.
            double low = 0, high = mode == 1 ? path.Closed ? Way.Value : Place3 : mode == 0 ? a : 0; if (mode > 1) { foreach (double v in rows ? Enumerable.Range(1, Rows).Select(Place).Append(Ends ? Limit : 0) : new[] { Limit }) { low = Math.Min(low, Math.Max(-Off, v)); high = Math.Max(high, Math.Min(Off, v)); } if (last.Closed) high = Math.Max(high, Goal.Value); double spare = 0.1 * (high - low); if (high > 0 && high < Off) high += spare; if (low < 0 && low > -Off) low -= spare; }
            double m = Long / (high - low), px = Scene.Pixel; double X(double v) => Left + (Math.Max(low, Math.Min(high, v)) - low) * m; bool phone = Scene.ScreenWide < 480; double Line(double i) => (phone ? -1.9 : -1.5) - (phone ? 1.05 : 0.8) * (Math.Min(4, i) - 1) - 0.48 * Math.Max(0, i - 4);       // where the arrow of move i lies

            double from = Place(done), at = rows && moving ? from + Move(done + 1) * Smooth(part) : mode == 0 || mode == 2 ? from : mode == 1 ? path.Closed ? Halt.Value : 0 : Limit;
            cart.At = new V3(X(at), 0.3, 0); giraffe.Visible = ends; giraffe.At = new V3(X(mode == 1 ? Halt.Value : Limit), 0, 3.4); 
            for (int i = 1; i <= Rows; i++)
            {
                var arrow = arrows[i - 1]; bool on = rows && (i <= done || i == done + 1 && moving); double x0 = X(Place(i - 1)), x1 = i <= done ? X(Place(i)) : X(at), z = Line(i); arrow.Visible = on && Math.Abs(x1 - x0) > 0.1; if (!arrow.Visible) continue;
                arrow.Colour = Move(i) > 0 ? ToRight : ToLeft; arrow.Arrow(new V3(x0, 0.08, z), new V3(x1, 0.08, z), 0.055);
            }
            var down = new List<(V3, V3)>(); if (rows) for (int i = 1; i < Math.Min(Rows, done + (moving ? 1 : 0)); i++) if (Math.Abs(Place(i)) <= Off) down.Add((new V3(X(Place(i)), 0.04, Line(i)), new V3(X(Place(i)), 0.04, Line(i + 1)))); if (rows) down.Add((new V3(X(0), 0.04, 0), new V3(X(0), 0.04, Line(1)))); links.Strips(down, 0.05, V3.Up);
            stop.Visible = ends; if (ends) { double g = X(mode == 1 ? Halt.Value : Limit); stop.Boxes(new[] { (new V3(g - 0.035, 0, mode == 1 ? -1.9 : Line(Rows + 0.6)), new V3(g + 0.035, 0.03, 3)) }); }

            // All the moves in one line: how far the camera goes in all.
            first.Visible = second.Visible = mode == 1; if (mode == 1) { var one = new List<(V3, V3)>(); var two = new List<(V3, V3)>(); double v = 0; for (int i = 1; i <= (path.Closed ? 40 : 3); i++) { double w = a * Math.Pow(Size.Value, i - 1); (i % 2 == 1 ? one : two).Add((new V3(X(v), 0, -3.2), new V3(X(v + w), 0.14, -2.6))); v += w; } first.Boxes(one); second.Boxes(two); }

            void Say(Sign tag, bool on, string text, double sx, double sz, string colour) { tag.Visible = on; if (!on) return; tag.Text = text; tag.Colour = colour; double half = tag.Wide / 2, edge = Scene.SeenWide * (1 + sz * 0.05) - 8 * px; tag.At = new V3(Math.Max(-edge + half, Math.Min(edge - half, sx)), 0.25, sz); }
            double run = 0; for (int i = 1; i <= 4; i++)
            {
                bool on = mode != 3 && (rows ? i <= done && Math.Abs(Place(i)) <= Off && (i < 4 || mode == 0) : i <= 3); string text = !on ? "" : mode == 1 ? $"{(i > 1 ? "+ " : "")}{Num(Math.Abs(T(i).Value), 2)}" : known ? Metres(Move(i)) : $"`{Plus(i == 1 ? p : i == 2 ? q : s)}`"; double size = Math.Abs(on ? Move(i) : 0);
                if (rows) { double x0 = X(Place(i - 1)), x1 = X(Place(i)); tags[i - 1].Text = text; bool inside = Math.Abs(x1 - x0) > tags[i - 1].Wide + 30 * px; Say(tags[i - 1], on, text, inside ? (x0 + x1) / 2 : Math.Max(x0, x1) + tags[i - 1].Wide / 2 + 10 * px, Line(i), Move(i) > 0 ? ToRight : ToLeft); }
                else Say(tags[i - 1], on && size * m > 34 * px, text, X(run + size / 2), -3.75, i % 2 == 1 ? ToRight : ToLeft); run += size;
            }
            Say(goal, ends, mode == 1 ? $"{Shown(Way)} m in all" : $"{Shown(mode == 0 ? Halt : mode == 3 ? Goal : new Fraction((long)Math.Round(Limit * 1000), 1000))} m".Replace("-", "−"), mode == 1 ? 0 : phone ? X(Limit) + (X(Limit) > 0 ? -1.3 : 1.3) : X(Limit), mode == 1 ? phone ? -5.4 : -4.6 : phone ? 1.5 : Line(Rows + 1.3), Rest);

            // Metre marks on the rail, when the learner knows how long the moves are.
            double wide = high - low, step = new[] { 1.0, 2, 4, 5, 10, 20 }.First(v => wide / v <= (phone ? 5 : 7)); int start = (int)Math.Ceiling(low / step - 1e-9);
            for (int i = 0; i < 8; i++) { double v = (start + i) * step; marks[i].Visible = v <= high + 1e-9 && (known || v == 0) && !(mode == 1 && !path.Closed && v > 0); marks[i].Text = v == 0 ? "O" : Metres(v); marks[i].At = new V3(X(v), 0.1, -0.62); }
            Frame(Scene, new V3(0, 0.6, -1.6), 15.8, 8.2, 0, phone ? 54 : 42, 74, 62); Scene.LowPitch = 8; Scene.HighPitch = 88;
        }
        double Place3 => T(1).Value - T(2).Value + T(3).Value;
        static string Shown(Fraction v) => Num(v.Value, 2);

        Action Look(string say, int view, int moves, string formula = null, double setting = double.NaN) => () => { moving = false; mode = view; if (!double.IsNaN(setting)) x.Value = setting; n.Max = Seen; n.Value = Math.Min(moves, Seen); line = formula; Message = say; };

        void Ask()
        {
            Fraction second = T(2), wrong = new Fraction(q * q - p * s, p + s); string Sq(int v) => Poly("t", 1, 2 * v, v * v);
            Questions.Add(letter = new Question
            {
                Number = "1.1", Concept = "An unknown in three terms", Marks = 3, Level = 2, Ask = "Calculate the value of `t`.", Reply = Whole(t, "t = …"),
                Slips = { new Slip { Code = "sign-of-t", Typed = () => (-t).ToString(), Help = "Look at the signs in your last step." }, new Slip { Code = "square-without-middle-term", Typed = () => wrong.ToString(), Help = $"`({Plus(q)})^2` has three terms. Did you leave out the middle one?" } },
                Working = () => new[] { $"The ratio is constant: `({Plus(q)})/({Plus(p)}) = ({Plus(s)})/({Plus(q)})`", $"`({Plus(q)})^2 = ({Plus(p)})({Plus(s)})`", $"`{Sq(q)} = {Poly("t", 1, p + s, p * s)}`", $"`{Sum((2 * q - p - s, "t"))} = {p * s - q * q}`, so `t = {t}`", $"Test: the moves are `{Series(new Fraction[] { a, second, T(3) })}`" },
                Show = Look("These are the first three moves. In a geometric series, `T_2/T_1` and `T_3/T_2` are equal. Write this as an equation in `t`.", 0, 3), Prove = Look($"With `t = {t}`, the moves are {a} m to the right, {Num(-second.Value)} m to the left and {Num(T(3).Value)} m to the right. Every move is {Part()} of the move before it, in the other direction.", 0, 3)
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Convergent or not", Marks = 2, Level = 2, Ask = "Does the series converge? Calculate `r`, and choose the answer with the right reason.",
                Options = new[] { "Yes, because `-1 < r < 1`.", "Yes, because `r < 1`.", "Yes, because the series has endless terms.", "No, because `r` is negative.", "No, because the terms change their sign all the time." }, Right = 0,
                Slips = { new Slip { Option = 1, Code = "half-the-condition", Help = "That is not enough: `r = -3` is also less than 1, but such a series diverges." }, new Slip { Option = 2, Code = "endless-terms", Help = "Every infinite series has endless terms, but many of them diverge." }, new Slip { Option = 3, Code = "negative-ratio", Help = "A negative ratio is allowed. How large may `r` be?" }, new Slip { Option = 4, Code = "changing-signs", Help = "The camera goes to the right and to the left. But does it come closer and closer to one place?" } },
                Why = $"`r = {second}/{a} = {r}`, and `-1 < {r} < 1`. So the terms come closer and closer to 0, and the sum comes closer and closer to one number.",
                Show = Look("Compare the lengths of the arrows. Do they get longer or shorter? What does this say about `r`?", 0, 3)
            });
            Func<Func<Fraction, Fraction, Fraction>, Func<Reply>> mine = find => () => AlgebraExamParts.After(letter, typed => { double v = Expr.Read(typed.Split('=').Last()).Value; if (!Expr.Real(v) || v != Math.Round(v) || Math.Abs(v) > 999 || (long)v + p == 0) return null; Fraction one = (long)v + p, ratio = new Fraction((long)v + q) / one; return Math.Abs(ratio.Value) < 1 && ratio.Top != 0 ? Reply.Exact(find(one, ratio), rounded: 2) : null; });
            Reply Length(Fraction v) { var y = Reply.Exact(v, rounded: 2); y.Hint = "a distance"; y.Keys = new[] { "/", "(", ")", "−" }; return y; }
            Questions.Add(sum = new Question
            {
                Number = "1.3", Concept = "The sum to infinity", Marks = 2, Level = 1, Unit = "m", Ask = "Calculate how far from O the camera comes to rest.", Reply = Length(Halt), Follow = mine((one, ratio) => one / (1 - ratio)),
                Slips = { new Slip { Code = "lost-the-minus", Typed = () => Way.ToString(), Help = "`r` is negative. What is `1 - r` then?" }, new Slip { Code = "some-terms-only", Typed = () => (a + second + T(3)).ToString(), Help = "That is where the camera is after three moves. It goes on moving." } },
                Working = () => new[] { $"`S_oo = a/(1 - r) = {a}/(1 - ({r}))`", $"`S_oo = {Halt}`{(Halt.IsWhole ? "" : $", which is {(Terminates(Halt) ? "" : "about ")}{Shown(Halt)}")}. The camera comes to rest {Shown(Halt)} m to the right of O." },
                Show = Look("The camera always stops between the ends of its last two moves. Every next move makes this space smaller. Which formula gives the place where it comes to rest?", 0, 4), Prove = Look("Now you see more moves. The green line is the place of rest, and there the giraffe drinks. The camera comes closer and closer to it.", 0, Rows, $"`S_oo = {a}/(1 - ({r})) = {Ink(InkCount, Halt)}`")
            });
            Questions.Add(path = new Question
            {
                Number = "1.4", Concept = "The whole distance", Marks = 3, Level = 4, Unit = "m", Ask = "The wheels of the camera roll on the rail in every move, to the right and to the left. Calculate the total distance that the camera moves before it comes to rest.", Reply = Length(Way), Follow = mine((one, ratio) => (one.Top < 0 ? -one : one) / (1 - (ratio.Top < 0 ? -ratio : ratio))),
                Slips = { new Slip { Code = "used-displacement", Typed = () => Halt.ToString(), Help = "That is how far the camera is from O in the end. But it also rolled back and forth." }, new Slip { Code = "three-moves-only", Typed = () => (a - second + T(3)).ToString(), Help = "That is the distance of the first three moves only. The camera goes on moving." } },
                Working = () => new[] { $"All the distances are positive: `{Series(new Fraction[] { a, -second, T(3) })}`", $"This series has `a = {a}` and `r = {Size}`.", $"`S_oo = {a}/(1 - {Size}) = {Way}`, so the camera moves {Shown(Way)} m." },
                Show = Look("Here the first three moves lie in one line, one after the other. Every move makes the way longer, to the left too. What are the signs of the terms now?", 1, 0, "`T_1`, `T_2`, `T_3`: only the lengths"), Prove = Look($"All the moves in one line are {Shown(Way)} m long. But the camera comes to rest only {Shown(Halt)} m from O, at the green line.", 1, 0, $"`S_oo = {a}/(1 - {Size}) = {Ink(InkCount, Way)}`")
            });
            string one1 = Poly("x", k, -k * c), two2 = Poly("x", 1, -2 * c, c * c), shift = Shift("x", c); int lo = c - k, hi = c + k, trial = u == 1 ? c - 1 : c + 1;     // the example isn't the answer of 1.6
            var interval = new PatternsInterval($"{lo} < x < {hi}", c);
            Questions.Add(settings = new Question
            {
                Number = "1.5", Concept = "Values of x for convergence", Marks = 4, Level = 3, Ask = $"Kagiso can change the setting `x` of the camera. Then its first move is `{one1}` metres and its second move is `{two2}` metres, with `x != {c}`. The moves still form a geometric series. Determine the values of `x` for which the camera comes to rest.", Reply = interval,
                Slips = { new Slip { Code = "interval-for-r", Typed = () => "-1 < x < 1", Help = "That is the interval for `r`. Which values of `x` give such an `r`?" }, new Slip { Code = "forgot-to-move", Typed = () => $"{-k} < x < {k}", Help = $"That is the interval for `{shift}`. What must you still do to get `x`?" }, new Slip { Code = "one-side-only", Typed = () => $"x < {hi}", Help = "`r` must be less than 1, and what else?" } },
                Working = () => new[] { $"`r = ({two2})/({one1}) = ({shift})^2/({k}({shift}))`", $"`r = ({shift})/{k}`", $"The series converges for `-1 < ({shift})/{k} < 1`", $"`{-k} < {shift} < {k}`, so `{lo} < x < {hi}`" },
                Show = Look($"This is only one example, with `x = {trial}`. Which condition must `r` meet, so that the camera comes to rest? First write `r` in terms of `x`: factorise both moves.", 2, Rows, null, trial), Prove = Look($"With `x = {hi + 1}`, the moves get longer and longer, and the camera runs off the rail. With any `x` between `{lo}` and `{hi}`, the moves get shorter and shorter.", 2, Rows, null, hi + 1)
            });
            Questions.Add(last = new Question
            {
                Number = "1.6", Concept = "The value of x from the sum to infinity", Marks = 3, Level = 3, Ask = $"With one setting `x` in question 1.5, the camera comes to rest {Shown(Goal)} m to the right of O. Calculate this value of `x`.", Reply = Whole(c + u, "x = …"),
                Slips = { new Slip { Code = "gave-the-bracket", Typed = () => u.ToString(), Help = $"That is the value of `{shift}`. What is `x`?" } },
                Working = () => new[] { $"`S_oo = ({k}({shift}))/(1 - ({shift})/{k}) = {Goal}`", $"`{k * k}({shift}) = {Goal} * ({k} - ({shift}))`", $"`({shift})({new Fraction(k * k) + Goal}) = {Goal * k}`, so `{shift} = {u}` and `x = {c + u}`", $"`{lo} < {c + u} < {hi}`, so the series converges." },
                Show = Look("The green line is the place where the camera comes to rest. Use the first move and `r` from question 1.5 in the formula for `S_oo`.", 3, 0, $"`S_oo = {Goal}`"), Prove = Look($"With `x = {c + u}`, the first moves are {k * u} m and {u * u} m, and the camera comes to rest at the green line. Now you can change `x` with the slider.", 2, Rows, $"`S_oo = {k * u}/(1 - {new Fraction(u, k)}) = {Ink(InkCount, Goal)}`", c + u)
            });
        }
        string Part() => $"`{Size}`";
        static bool Terminates(Fraction v) => Math.Abs(v.Value * 100 - Math.Round(v.Value * 100)) < 1e-9;
    }

    /// <summary>An interval from which one number may be left out, because the terms are 0 there. Both ways to write the answer are right.</summary>
    class PatternsInterval : Reply
    {
        readonly Reply inner; readonly int hole;
        public PatternsInterval(string model, int hole) { right = () => model; inner = Interval(model); this.hole = hole; Hint = inner.Hint; Keys = inner.Keys; }
        protected override Verdict Compare(string typed, string right)
        {
            var end = System.Text.RegularExpressions.Regex.Match(typed, @"^(.*\S)\s*(,|;|\band\b|\bwith\b|\bbut\b)\s*x\s*(≠|!=)\s*([−-]?\s*\d+)\s*$");
            if (end.Success && end.Groups[4].Value.Replace(" ", "").Replace('−', '-') == hole.ToString()) typed = end.Groups[1].Value;
            // A Slip's own answer is compared here too, and it may have one end only.
            var ends = right.Split('<'); if (ends.Length == 3 && inner.Same(typed, $"{ends[0]} < x < {hole} or {hole} < x < {ends[2]}")) return Verdict.Right();
            return inner.Same(typed, right) ? Verdict.Right() : Reply.Interval(right).Judge(typed);
        }
    }
}
