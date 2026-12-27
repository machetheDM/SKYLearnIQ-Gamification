using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.PatternsParts;

namespace Quest.Lab
{
    /// <summary>
    /// A ball that rises to the same part r of its height after every bounce. The heights are a geometric sequence, and the whole path
    /// is a series with a sum to infinity. 1 unit is 1 m. The ball falls as a real one does, and drifts slowly to the right, so
    /// that the bounces lie next to each other. A second plane, 60 m to the right, shows the whole path as columns.
    /// </summary>
    public class BouncingBallSeries : MathsActivity
    {
        const double G = 9.8, Radius = 0.22, Away = 60; const int Landings = 12;
        class Round { public Fraction H, R; public string Task; public double Path => (H * (1 + R) / (1 - R)).Value; }
        Round[] rounds; int round; readonly HashSet<int> kept = new HashSet<int>();
        LabChoice view; LabSlider ratio, landings; readonly LabSlider[] aims = new LabSlider[3]; LabButton drop;
        Plane plane, sums; Curve path, level, goal; Prop ball; readonly Prop[] hoops = new Prop[3]; readonly Handle[] grips = new Handle[3]; readonly Name[] tops = new Name[4]; readonly Spot[] marks = new Spot[4]; Name start, line; Shape red, blue, sky; Name last;
        double h = 6, time = -1; bool free, open = true, aimed; double scale = 5; string built = ""; readonly bool?[] hit = new bool?[3]; double limit = double.NaN;

        public override string Id => "bouncing-ball-series";
        public override string Title => "The ball that never stops bouncing";
        public override string Topic => MathsTopic.Patterns;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Predict how high a ball bounces, and find out how a sum with endless terms can still have a limit. You use `T_n = ar^(n - 1)` and `S_oo = a/(1 - r)`.";
        public override string[] Method => new[]
        {
            "Round 1: work out the heights, drag the hoops there, and drop the ball.",
            "Round 2: find the ratio `r` from two heights. Then drop the ball to test it.",
            "Round 3: look at the whole path. Each column is the distance that the ball has moved when it lands again. Choose `r` so that the columns come closer and closer to the green line.",
            "Try `r = 1` and `r = 1,05` too. What happens to the columns?"
        };
        public override string Model => "A real ball stops after some bounces, because it also loses energy in other ways. The ball in the scene drifts to the right only so that you can see each bounce. No real ball has `r >= 1`.";
        public override string[] DataSheet => new[] { "`T_n = ar^(n - 1)`", "`S_oo = a/(1 - r)`, for `-1 < r < 1`", "`S_n = (a(r^n - 1))/(r - 1)`, for `r != 1`" };

        static readonly (int top, int low, int r, int s)[] First3 = { (8, 1, 1, 2), (32, 5, 3, 4), (25, 4, 4, 5), (25, 4, 3, 5) }, Two = { (32, 5, 3, 4), (25, 4, 4, 5), (15, 2, 3, 5), (8, 1, 1, 2), (15, 2, 4, 5) },
            Paths = { (5, 1, 1, 2), (5, 1, 3, 5), (4, 1, 3, 4), (4, 1, 4, 5), (6, 1, 3, 5), (3, 1, 3, 4), (8, 1, 3, 5) };

        double R => ratio.Value; string Part => Math.Abs(R * 3 - 2) < 1e-6 ? "2/3" : Num(R, 2);
        double Rise(int k) => h * Math.Pow(R, k);                       // the height after bounce k
        double Fall(double from) => Math.Sqrt(2 * from / G);
        double Lands(int k) { double t = Fall(h); for (int i = 1; i < k; i++) t += 2 * Fall(Rise(i)); return t; }
        double Drift => 11 / Lands(5);
        double Top(int k) => 0.4 + Drift * (Lands(k) + Fall(Rise(k)));      // where the ball is highest after bounce k
        double HeightAt(double t)
        {
            if (t < 0) return h; double at = Fall(h); if (t <= at) return h - G * t * t / 2;
            for (int k = 1; k < 40; k++) { double up = Fall(Rise(k)); if (t <= at + 2 * up) { double s = t - at - up; return Math.Max(0, Rise(k) - G * s * s / 2); } at += 2 * up; }
            return 0;
        }
        /// <summary>The distance that the ball has moved when it lands for the k-th time: h + 2hr + 2hr² + ...</summary>
        double Moved(int k) { double s = h; for (int i = 1; i < k; i++) s += 2 * Rise(i); return s; }
        bool Sum => view.Index == 1;

        protected override void Build()
        {
            Scene.Room = "PatternsCourt"; ball = Scene.Add("PatternsBall");
            plane = new Plane(Scene, 0, 12, 0, 9) { StepX = 1, StepY = 1, BoardAlpha = 0.62, NameX = "", NameY = "height (m)", TextX = _ => "" };
            sums = new Plane(Scene, 0, 12.8, 0, 9, origin: new V3(Away, 0, 0)) { StepX = 1, StepY = 1, BoardAlpha = 0.72, NameX = "`n`", NameY = "path after `n` landings (m)" };
            level = plane.Curve(Good, _ => 0.5); level.Dashed = true; level.Visible = false; path = plane.Curve("C2410C", x => HeightAt((x - 0.4) / Drift)); path.Pixels = 3.5; goal = sums.Curve(Count, _ => limit / scale); goal.Pixels = 3; goal.Dashed = true;
            for (int i = 0; i < 4; i++) { marks[i] = plane.Spot(Change, 0, 0, "T", 90); marks[i].Pixels = 4; tops[i] = marks[i].Name; }
            start = plane.Name("", 0.4, 6, 20); line = sums.Name("", 2, 1, 90, Count); last = sums.Name("", 1, 1, 90, Change);
            for (int i = 0; i < 3; i++) hoops[i] = Scene.Add("FunctionsHoop");
            red = Scene.Shape("E05A4E"); blue = Scene.Shape("3B82F6"); sky = Scene.Shape("93C5FD");

            view = Choice("view", "Look at", new[] { "The bounces", "The whole path" }, () => { if (!free && view.Index == 0) Reset(); });
            ratio = Slider("r", "`r`: the part of its height that the ball keeps", 0.3, 1.1, 0.05, 0.5, "", () => { Reset(); if (Sum && R >= 1 && open) Message = "With this `r` every piece is as long as the one before it, or longer. The columns grow without end: the series diverges."; }); ratio.Format = v => Num(v, 2); ratio.Enabled = () => free || round > 0;
            for (int i = 0; i < 3; i++) { int k = i; aims[i] = Slider("hoop" + (i + 1), $"Hoop {i + 1}", 0, 8, 0.05, 1, "m", Reset); aims[i].Visible = () => !free && round == 0 && !Sum; grips[i] = plane.Grip("grip" + (i + 1), $"hoop {i + 1}", 1, 1, (x, y) => aims[k].Set(y), 0.05, Change); grips[i].Enabled = aims[i].Visible; grips[i].Pixels = 6; }
            landings = Slider("n", "Landings to show", 1, Landings, 1, 6); landings.Visible = () => Sum;
            drop = Button("drop", "", () => { if (time >= 0) Reset(); else { time = 0; Message = "Watch how high it rises after each bounce."; } }, true); drop.Text = () => time >= 0 ? "Hold the ball at the top again" : "Drop the ball"; drop.Visible = () => !Sum;
            Button("next", "Next round", () => { round = Math.Min(2, round + 1); Task(); }, true).Visible = () => !free && round < 2 && kept.Contains(round);
            Button("back", "Back to the round", Task, true).Visible = () => free;

            Formula = () => !open ? Sum ? "whole path = ?" : "`T_n = ?`" : Sum ? R < 1 ? $"whole path `= {Ink(InkFirst, Num(h))} + (2 * {Num(Rise(1), 3)})/(1 - {Ink(InkChange, Part)}) {(Whole2(h * (1 + R) / (1 - R)) ? "=" : "≈")} {Num(h * (1 + R) / (1 - R), 2)}`" : "no limit: the sum grows without end" : aimed ? $"`T_n = {Ink(InkFirst, Num(Rise(1), 2))} * ({Ink(InkChange, Part)})^(n - 1)`" : "`T_n = ar^(n - 1)`";
            Read("The ball falls from", () => $"{Num(h)} m"); Read("Path so far", () => !open || Sum && !free && round == 2 && !kept.Contains(2) ? "?" : Sum ? $"{Num(Moved((int)landings.Value), 2)} m" : $"{Num(Walked, 2)} m");
            Table.Columns = new[] { new Column("Round", "", 0), new Column("Fall", "m"), new Column("`r`"), new Column("`T_1`", "m"), new Column("`T_3`", "m"), new Column("Whole path", "m") };
            MakeRounds(); Task(); Ask();
        }
        static bool Whole2(double v) => Math.Abs(v * 100 - Math.Round(v * 100)) < 1e-6;

        double Walked { get { if (time < 0) return 0; double t = Math.Min(time, Lands(5)), s = 0, at = Fall(h); if (t <= at) return h - HeightAt(t); s = h; for (int k = 1; k < 5; k++) { double up = Fall(Rise(k)); if (t <= at + 2 * up) return s + (t <= at + up ? HeightAt(t) : 2 * Rise(k) - HeightAt(t)); s += 2 * Rise(k); at += 2 * up; } return s; } }

        void MakeRounds()
        {
            Round Make((int top, int low, int r, int s) x) => new Round { H = new Fraction(x.top, x.low), R = new Fraction(x.r, x.s) };
            Round one = Make(First3[Random.Next(First3.Length)]), two, three; do two = Make(Two[Random.Next(Two.Length)]); while (two.R == one.R); do three = Make(Paths[Random.Next(Paths.Length)]); while (three.R == two.R);
            one.Task = $"Round 1. The ball falls from {Num(one.H.Value)} m. After each bounce it rises to `{one.R}` of the height before. Drag the three hoops to the heights after bounces 1, 2 and 3. Then drop the ball.";
            two.Task = $"Round 2. After bounce 1 the ball rises to {Num((two.H * two.R).Value)} m, and after bounce 3 to {Num((two.H * two.R * two.R * two.R).Value)} m. Work out `r`, set it, and drop the ball.";
            three.Task = $"Round 3. A ball falls from {Num(three.H.Value)} m. Its whole path, up and down, must come closer and closer to {Num(three.Path)} m. Which `r` does it need? Work it out, set it, and record.";
            rounds = new[] { one, two, three };
        }

        void Reset() { time = -1; for (int i = 0; i < 3; i++) hit[i] = null; }
        void Task()
        {
            var r = rounds[round]; bool done = kept.Contains(round); free = false; open = true; level.Visible = false; h = r.H.Value; ratio.Value = round == 0 || done ? r.R.Value : r.R.Value > 0.55 ? 0.4 : 0.8; view.Index = round == 2 ? 1 : 0; landings.Set(6); limit = round == 2 ? r.Path : double.NaN; aimed = done; Reset();
            if (round == 0) for (int i = 0; i < 3; i++) aims[i].Set(done ? h * Math.Pow(R, i + 1) : h - 1 - i); Reset();
            Message = done && round == 2 ? "All three rounds are done. Answer the questions, or try another `r`." : r.Task;
        }

        double Target(int i) => round == 0 ? aims[i].Value : (rounds[1].H * Pow(rounds[1].R, i + 1)).Value;
        static Fraction Pow(Fraction r, int n) { Fraction p = 1; for (int i = 0; i < n; i++) p *= r; return p; }
        bool Hooped(int i) => !free && !Sum && (round == 0 || round == 1 && i != 1);

        protected override void Tick(double dt)
        {
            if (Sum) sums.Fill(74, 66, 22); else plane.Fill(74, 66, 22); plane.Window(0, 12, 0, Math.Ceiling(Math.Max(h, 4)) + 1);
            if (time >= 0) time = Math.Min(time + dt, Lands(5) + 1);
            double t = Math.Max(0, time), x = 0.4 + Drift * t; ball.Visible = !Sum && x < 11.6; ball.At = new V3(x, HeightAt(time) + Radius, 0); ball.Turn = new V3(0, 0, -x * 90);
            path.Visible = time > 0.02 && !Sum; path.From = 0.4; path.To = Math.Min(x, 11.4);
            start.Visible = !Sum && time < 0; start.Text = $"{Num(h)} m"; start.To(0.4, h);
            for (int k = 1; k <= 4; k++) { bool seen = !Sum && open && time > 0 && x >= Top(k) && plane.Inside(Top(k), Rise(k)); marks[k - 1].Visible = seen; if (seen) { marks[k - 1].To(Top(k), Rise(k)); tops[k - 1].Text = $"`T_{k} = {Num(Rise(k), 2)}`"; } }
            for (int i = 0; i < 3; i++)
            {
                bool on = Hooped(i); double y = on ? Target(i) : 0, at = Top(i + 1); hoops[i].Visible = on; grips[i].Visible = on && round == 0; if (!on) continue;
                if (time > 0 && x >= at && hit[i] == null) { hit[i] = Math.Abs(y - Rise(i + 1)) < 0.024; if (i == 2) Judge(); }
                // The hoop stands higher by the radius of the ball, because heights are measured to the bottom of the ball.
                hoops[i].At = new V3(at, y + Radius, 0.02); hoops[i].Scale = 1.05; hoops[i]["Ring"].Turn = new V3(0, 40, 0); hoops[i]["Ring"].Colour = hit[i] == null ? Amber : hit[i] == true ? Good : First; hoops[i]["Pole"].Scale = new V3(1, (y + Radius) / 1.05, 1); hoops[i]["Foot"].Move = new V3(0, -(y + Radius) / 1.05, 0); plane.Put(grips[i], at, y);
            }
            Columns();
        }

        void Judge()
        {
            bool all = Enumerable.Range(0, 3).All(i => !Hooped(i) || hit[i] == true); if (all) { aimed = true; Message = kept.Contains(round) ? "The ball goes through every hoop." : "The ball goes through every hoop. Record it."; }
            else Message = round == 0 ? "The ball missed a hoop. Multiply each height by the same number to get the next one. Then try again." : "The ball missed. How many times do you multiply by `r` from bounce 1 to bounce 3? Then try again.";
        }

        void Columns()
        {
            int n = (int)landings.Value; red.Visible = blue.Visible = sky.Visible = Sum; bool ends = !double.IsNaN(limit); goal.Visible = Sum && ends; line.Visible = Sum && ends; last.Visible = Sum && open && (free || round != 2 || kept.Contains(2)); if (!Sum) return;
            double most = ends ? limit : R < 1 ? h * (1 + R) / (1 - R) : 40; scale = new[] { 2.0, 4, 5, 10, 15, 25, 50 }.First(s => most / s <= 7.6 || s == 50); sums.TextY = v => Num(v * scale); sums.Window(0, 12.8, 0, 9 + scale * 1e-7);
            if (ends) { line.Text = open ? $"{Num(limit)} m" : "?"; line.To(1.2, limit / scale); } double now = Moved(n); last.Text = $"{Num(now, 2)} m"; last.To(n, Math.Min(8.6, now / scale)); if (now / scale > 9) last.Text = "higher and higher";
            string key = $"{n} {R} {h} {scale}"; if (key == built) return; built = key; PatternsMesh a = new PatternsMesh(), b = new PatternsMesh(), c = new PatternsMesh();
            for (int k = 1; k <= n; k++)
            {
                double low = 0; for (int i = 0; i < k && low < 9; i++) { double high = Math.Min(9, low + (i == 0 ? h : 2 * Rise(i)) / scale); if (high - low > 0.004) (i == 0 ? a : i % 2 == 1 ? b : c).Box(new V3(Away + k, (low + high) / 2, -0.2), new V3(0.66, high - low, 0.36)); low = high; }
            }
            a.Into(red); b.Into(blue); c.Into(sky);
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the round first."; return null; }
            var r = rounds[round]; bool ok = round == 2 ? Math.Abs(R - r.R.Value) < 1e-6 : Math.Abs(R - r.R.Value) < 1e-6 && Enumerable.Range(0, 3).All(i => round == 1 && i == 1 || hit[i] == true);
            if (!ok) { double to = h * (1 + R) / (1 - R); Message = round == 2 ? R >= 1 ? "The columns grow without end. The ball must lose height at every bounce." : to < r.Path ? "The path stays too short. Even after endless bounces it does not come near the green line." : "The path goes past the green line. Show more landings to see it." : "Drop the ball first. It must go through every hoop."; return null; }
            if (!kept.Add(round)) { Message = "This round is recorded already."; return null; }
            aimed = true; Message = round < 2 ? "Recorded. Press Next round." : "All three rounds are done. Go to the questions.";
            return new Cell[] { round + 1, h, R, Rise(1), Rise(3), h * (1 + R) / (1 - R) };
        }

        // ---- the questions
        Action Look(string say, double from, double r, bool sum = false, bool known = true, bool go = false, double end = double.NaN, double under = 0, int show = 6) => () =>
        { free = true; h = from; ratio.Value = r; view.Index = sum ? 1 : 0; open = aimed = known; limit = end; landings.Set(show); level.Visible = under > 0; level.F = _ => under; Reset(); if (go) time = 0; Message = say; };

        void Ask()
        {
            var balls = new[] { (10, new Fraction(4, 5)), (9, new Fraction(2, 3)), (8, new Fraction(3, 4)), (6, new Fraction(2, 3)), (10, new Fraction(3, 5)), (4, new Fraction(3, 4)) }.OrderBy(_ => Random.Next()).ToArray();
            var (gh, gr) = balls[0]; Fraction g1 = gh * gr;
            Questions.Add(new Question
            {
                Concept = "General term", Marks = 2, Level = 2, Ask = $"A ball falls from {gh} m. After each bounce it rises to `{gr}` of the height before. Determine a formula for `T_n`, its height in metres after bounce `n`.",
                Reply = InN($"T_n = {g1}({gr})^(n - 1)"),
                Slips = { new Slip { Code = "first-term-is-the-fall", Typed = () => $"{gh}({gr})^(n - 1)", Help = "Test it with `n = 1`. How high is the ball after its first bounce?" }, new Slip { Code = "arithmetic", Typed = () => $"{g1} + (n - 1)({gr})", Help = "Do you add the same number each time, or multiply by the same number?" } },
                Working = () => new[] { $"`a = T_1 = {gh} * {gr} = {g1}` and `r = {gr}`", $"`T_n = {g1}({gr})^(n - 1)`" },
                Show = Look($"The ball falls from {gh} m. What is its height after the first bounce?", gh, gr.Value, known: false, go: true), Prove = Look("Put `n = 1`, `2` and `3` in your formula, and compare.", gh, gr.Value, go: true)
            });

            int fh; Fraction fr, f1; double real; do { var pick = balls[1 + Random.Next(balls.Length - 1)]; fh = pick.Item1; fr = pick.Item2; f1 = fh * fr; real = Math.Log(0.5 / f1.Value) / Math.Log(fr.Value); } while (real - Math.Floor(real) < 0.12 || real - Math.Floor(real) > 0.88);
            int fn = (int)Math.Floor(real) + 2;
            Questions.Add(new Question
            {
                Concept = "First term under a value", Marks = 3, Level = 3, Ask = $"Another ball has `T_n = {f1}({fr})^(n - 1)`. After which bounce does it rise less than 0,5 m for the first time?",
                Reply = Whole(fn, "the number of the bounce"), Slips = { new Slip { Code = "rounded-down", Typed = () => (fn - 1).ToString(), Help = "Test your answer. Is that height already less than 0,5 m?" } },
                Working = () => new[] { $"`{f1}({fr})^(n - 1) < 0,5`", $"`({fr})^(n - 1) < {new Fraction(1, 2) / f1}`", $"`n - 1 > log_({fr}) ({new Fraction(1, 2) / f1})`. The sign turns, because `{fr} < 1`.", $"`n - 1 > {Num(real, 2)}`, so `n > {Num(real + 1, 2)}`", $"`n = {fn}`" },
                Show = Look("The green line is 0,5 m high. These are only the first bounces.", fh, fr.Value, go: true, under: 0.5)
            });

            Fraction ca = 2 + Random.Next(4), cb = 8 * (1 + Random.Next(3)), cc = 9 * (1 + Random.Next(2)); IEnumerable<Fraction> Terms(Fraction a, Fraction r) => Enumerable.Range(0, 4).Select(i => a * Pow(r, i)); string S(Fraction a, Fraction r) => $"`{Series(Terms(a, r))}`";
            Questions.Add(new Question
            {
                Concept = "Convergent or not", Marks = 2, Level = 2, Uses = new[] { "r" }, Ask = "Choose every geometric series that converges.",
                Options = new[] { S(cb, new Fraction(1, 2)), S(cc * 3, new Fraction(-2, 3)), S(ca, new Fraction(3, 2)), S(ca, -2), S(ca, 1) }, Rights = new[] { 0, 1 },
                Why = "Divide a term by the one before it. A geometric series converges only when `-1 < r < 1`. Here `r = 1/2` and `r = -2/3` do. A negative `r` is allowed.",
                Slips = { new Slip { Option = 2, Code = "ratio-larger-than-1", Help = "Calculate `r` for each series. Which terms become larger and larger?" }, new Slip { Option = 3, Code = "ratio-under-minus-1", Help = "`r = -2` is less than 1, but is it between `-1` and `1`?" }, new Slip { Option = 4, Code = "ratio-1", Help = "If every term is the same, does the sum stop growing?" } },
                Show = Look("Move the slider `r`. For which values do the columns stay under some line?", 5, 0.6, true, false, show: 12)
            });

            int k0 = 3 + Random.Next(6), c0 = 3 + 2 * Random.Next(4); Fraction low = new Fraction(c0 - 1, 2), top = new Fraction(c0 + 1, 2);
            Questions.Add(new Question
            {
                Concept = "Values of x for convergence", Marks = 3, Level = 3, Ask = $"For which values of `x` does the series `{k0} + {k0}(2x - {c0}) + {k0}(2x - {c0})^2 + ...` converge?",
                Reply = Reply.Interval($"{low} < x < {top}"), Slips = { new Slip { Code = "ends-included", Typed = () => $"{low} <= x <= {top}", Help = "Your numbers are right. Test an end value: what are the terms then?" }, new Slip { Code = "only-one-side", Typed = () => $"x < {top}", Help = "`r` must also be larger than `-1`." } },
                Working = () => new[] { $"`r = 2x - {c0}`", $"`-1 < 2x - {c0} < 1`", $"`{c0 - 1} < 2x < {c0 + 1}`", $"`{low} < x < {top}`" }
            });

            var (ph, pr) = balls[0].Item1 == balls[3].Item1 ? balls[4] : balls[3]; Fraction p1 = ph * pr, whole = ph * (1 + pr) / (1 - pr);
            Questions.Add(new Question
            {
                Concept = "The whole path", Marks = 4, Level = 4, Unit = "m", Ask = $"A ball falls from {ph} m. After each bounce it rises to `{pr}` of the height before. Suppose that it never stops bouncing. Calculate the total distance that it moves, up and down.",
                Reply = Reply.Exact(whole.ToString()),
                Slips =
                {
                    new Slip { Code = "up-or-down-only", Typed = () => (ph / (1 - pr)).ToString(), Help = "You counted each height once. After a bounce the ball goes up and comes down again." }, new Slip { Code = "forgot-first-fall", Typed = () => (2 * p1 / (1 - pr)).ToString(), Help = "Don't forget the first fall." },
                    new Slip { Code = "first-fall-twice", Typed = () => (2 * ph / (1 - pr)).ToString(), Help = "The ball falls the first distance only once. Before that it did not go up." }
                },
                Working = () => new[] { $"After the first bounce: `a = {ph} * {pr} = {p1}` and `r = {pr}`", $"`S_oo = a/(1 - r) = {p1}/(1 - {pr}) = {p1 / (1 - pr)}`", $"Up and down: `2 * {p1 / (1 - pr)} = {2 * p1 / (1 - pr)}`", $"With the first fall: `{ph} + {2 * p1 / (1 - pr)} = {whole}` m" },
                Show = Look("Follow the ball. Which parts of the path does it move only once, and which twice?", ph, pr.Value, known: false, go: true), Prove = Look($"The columns come as close to {Num(whole.Value)} m as you want, but they never pass it.", ph, pr.Value, true, end: whole.Value, show: 12)
            });

            int two; do two = 12 + Random.Next(80); while (two % 11 == 0 || Gcd(two, 99) == 1); var part = new Fraction(two, 99); string digits = two.ToString();
            Questions.Add(new Question
            {
                Concept = "Recurring decimal", Marks = 2, Level = 2, Ask = $"`0,{digits}{digits}{digits}... = 0,{digits} + 0,00{digits} + 0,0000{digits} + ...` Write this number as a fraction in its simplest form.",
                Reply = Reply.Exact(part.ToString(), simplest: true), Slips = { new Slip { Code = "over-100", Typed = () => new Fraction(two, 100).ToString(), Help = $"That is exactly 0,{digits}. The other terms are missing. Use `S_oo`." }, new Slip { Code = "ratio-1-over-10", Typed = () => (new Fraction(two, 100) / new Fraction(9, 10)).ToString(), Help = "Divide the second term by the first one. How many places does the comma move?" } },
                Working = () => new[] { $"`a = {digits}/100` and `r = 1/100`", $"`S_oo = ({digits}/100)/(1 - 1/100) = {digits}/99`".Replace($"{digits}/99`", $"{digits}/99{(part.Low == 99 ? "" : $" = {part}")}`") }
            });
        }
    }
}
