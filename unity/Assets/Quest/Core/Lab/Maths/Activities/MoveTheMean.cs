using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Data as equal balls on a balance beam. The beam is level when its pivot stands at the mean, because the distances on
    /// the two sides are then equal. 1 unit is 1 goal, and the 10 of the beam is at x = 0.
    /// </summary>
    public class MoveTheMean : MathsActivity
    {
        // The mean is red, the median blue and the standard deviation green, in the scene, the readings and the formula.
        const string MeanInk = "DC2626", MedianInk = "1D4ED8", SdInk = "047857", Held = "9333EA", Plain = "FDE047"; const double Apex = 2.46, Deep = 1.02, Ball = 0.45;
        double[] v = new double[0]; int held = -1;                  // the goals of each match, and the ball that the learner moves
        bool follow, move, turn, median, band, numbers, playing = true; string task = "", lost = "";      // the pivot follows the mean; balls move; the pivot moves; what is shown
        int round; readonly HashSet<int> kept = new HashSet<int>(); double[] first, second, third; double mean2, limit;
        double angle, speed; LabSlider pivot, which, value, add; double[] plainValues; readonly Prop[] balls = new Prop[10]; readonly Handle[] grips = new Handle[10]; Prop beam, stand; Handle foot;
        readonly Sign[] marks = new Sign[11]; Sign pivotName, medianName, low, high; Shape arrow, bracket; string arrowKey = "", bandKey = "";

        public override string Id => "move-the-mean";
        public override string Title => "Balance the goals";
        public override string Topic => MathsTopic.Statistics;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Every match is a ball on a long beam. Find the place where the beam is level, and see what the mean, the median and the standard deviation tell you.";
        public override string[] Method => new[]
        {
            "Each ball is one match. It lies at the number of goals of that match.",
            "Drag the red grip, or a ball, until the beam is level. The sliders do the same.",
            "Calculate the mean on paper first when you can. Then test it on the beam.",
            "Record each round, and answer the questions after three rounds.",
            "On a calculator: choose the statistics mode for one variable, type every value, and then recall `bar(x)` and `sigma`. Use `sigma`, not `s`."
        };
        public override string Model => "All the balls have the same mass, and the beam itself is so light that it doesn't count. A real beam would tip over faster. The beam is much longer than a real one.";
        public override string[] DataSheet => new[] { "`bar(x) = (sum x)/n`", "`sigma^2 = (sum (x - bar(x))^2)/n`", "The variance is `sigma^2`, and the standard deviation is its root `sigma`.", "The median is the middle value when the data is in order." };

        double Mean => v.Average(); double Off => v.Length == 0 ? 0 : Math.Round(Mean - pivot.Value, 6); bool Level => Math.Abs(Off) < 1e-6;
        double Sd => StatisticsTool.Sd(v);

        protected override void Build()
        {
            Scene.Room = "StatisticsCourt"; stand = Scene.Add("StatisticsPivot"); beam = Scene.Add("StatisticsBeam");
            for (int i = 0; i < 11; i++) { marks[i] = Scene.Label($"{i * 2}", 0, 0, 0, 0.5, "334155"); marks[i].Card = false; }
            pivotName = Scene.Label("", 0, 0, 0, 0.5, MeanInk); medianName = Scene.Label("", 0, 0, 0, 0.5, MedianInk); low = Scene.Label("", 0, 0, 0, 0.5, SdInk); high = Scene.Label("", 0, 0, 0, 0.5, SdInk);
            arrow = Scene.Shape(MedianInk); bracket = Scene.Shape(SdInk, 1, true);
            pivot = Slider("pivot", "Place of the pivot", 0, 20, 0.5, 10); pivot.Visible = () => turn;
            which = Slider("which", "Choose a match", 1, 7, 1, 7, "", () => Hold(Math.Min(v.Length, (int)which.Value) - 1)); which.Visible = () => move && playing && round == 2;
            value = Slider("value", "Goals at the purple ball", 0, 20, 1, 10, "", () => { if (held >= 0 && held < v.Length) v[held] = value.Value; }); value.Visible = () => move && held >= 0;
            add = Slider("add", "Add to every value", 0, 4, 1, 0, "", () => { if (plainValues != null) v = plainValues.Select(x => x + add.Value).ToArray(); }); add.Visible = () => plainValues != null;
            Button("next", "Next round", () => { round = Math.Min(round + 1, 2); Task(); }, true).Visible = () => playing && round < 2 && kept.Contains(round);
            Button("back", "Back to the round", Task, true).Visible = () => !playing;
            foot = Scene.Handle("pivot", "place of the pivot", V3.Zero, p => pivot.Set(p.X + 10), MeanInk); foot.Enabled = () => turn;
            for (int i = 0; i < balls.Length; i++)
            {
                int k = i; balls[i] = Scene.Add("StatisticsNetball"); balls[i].Turn = new V3(20 + i * 37, i * 53, i * 71);
                grips[i] = Scene.Handle("ball" + (i + 1), $"goals of match {i + 1}", V3.Zero, p => { if (k >= v.Length || !May(k)) return; Hold(k); value.Set(pivot.Value + (p.X + 10 - pivot.Value) / Math.Cos(angle * Math.PI / 180)); }); grips[i].Pixels = 0.01; grips[i].Enabled = () => May(k);
            }
            Formula = () => v.Length == 0 || v.Length > 8 ? "" : $"`bar(x) = ({string.Join(" + ", v.Select((x, i) => i == held && move ? $"col(D8B4FE ; {Num(x)})" : Num(x)))}{(lost != "" ? " + col(D8B4FE ; x)" : "")})/{v.Length + (lost != "" ? 1 : 0)} = {(lost != "" ? $"col(F87171 ; {lost})" : numbers ? $"col(F87171 ; {Num(Mean, 2)})" : "?")}`";
            Read("Goals", () => StatisticsTool.List(v)); Read("Distances: left, right", () => $"{Text(v.Where(x => x < pivot.Value).Sum(x => pivot.Value - x))} , {Text(v.Where(x => x > pivot.Value).Sum(x => x - pivot.Value))}".Replace(" , ", " and "));
            Read("Median", () => median ? Text(StatisticsTool.Median(v)) : "?"); Read("`sigma`", () => band ? Text(Sd) : "?");
            Table.Columns = new[] { new Column("Round", "", 0), new Column("Mean", "", 1), new Column("Median", "", 1), new Column("`sigma`") };
            MakeRounds(); Task(); Ask();
        }
        static string Text(double x) => Quest.Text.Num(x);
        bool May(int k) => move && k < v.Length && (!playing || round == 2 || k == held) && (playing || k == held);
        void Hold(int k) { held = k; which.Value = k + 1; value.Value = v[k]; }

        // ---- the rounds
        double[] Data(int n, int least, int most, Func<double[], bool> fits)
        { for (; ; ) { var x = Enumerable.Range(0, n).Select(_ => (double)Random.Next(least, most + 1)).OrderBy(y => y).ToArray(); if (x.GroupBy(y => y).All(g => g.Count() <= 2) && fits(x)) return x; } }
        static bool Whole(double x) => Math.Abs(x - Math.Round(x)) < 1e-9;

        void MakeRounds()
        {
            first = Data(7, 1, 19, x => Whole(x.Average()) && x.Average() >= 6 && x.Average() <= 14 && x.Average() != StatisticsTool.Median(x) && StatisticsTool.Sd(x) > 3 && StatisticsTool.Sd(x) < 6);
            double miss = 0; second = Data(7, 1, 19, x => { miss = x[Random.Next(7)]; return Whole(x.Average()) && x.Average() >= 6 && x.Average() <= 14 && Math.Abs(miss - 10) >= 4 && x.Average() != first.Average(); });
            mean2 = second.Average(); var six = second.ToList(); six.Remove(miss); second = six.OrderBy(_ => Random.Next()).Concat(new[] { 10.0 }).ToArray();
            third = Data(7, 1, 19, x => Whole(x.Average()) && x.Average() >= 8 && x.Average() <= 12 && StatisticsTool.Sd(x) > 5); limit = 2.5;
        }

        void Put(double[] x, double at, bool turns = false, bool moves = false, bool follows = false, int hold = -1, bool shown = true, bool spread = false, bool mid = false)
        { plainValues = null; lost = ""; v = x.ToArray(); turn = turns; move = moves; follow = follows; held = -1; numbers = shown; band = spread; median = mid; pivot.Value = at; if (hold >= 0) Hold(hold); }

        void Task()
        {
            playing = true; bool done = kept.Contains(round);
            if (round == 0) { Put(first, done ? first.Average() : first.Average() > 10 ? 6 : 14, turns: true, shown: done, spread: done, mid: done); task = "Round 1. Where must the pivot stand to make the beam level? Drag the red grip."; }
            else if (round == 1) { Put(second, mean2, moves: true, hold: 6); task = $"Round 2. The mean of 7 matches is {Num(mean2)}, but the goals of the last match are lost. Drag the purple ball until the beam is level."; }
            else { Put(third, third.Average(), moves: true, hold: 6, spread: true, mid: true); task = $"Round 3. Another team has the same mean, {Num(third.Average())}, but plays about the same in every match. Move the balls until the beam is level and `sigma` is less than {Num(limit)}."; }
            Message = done ? round == 2 ? "All three rounds are done. Answer the questions, or play with the balls." : "This round is recorded. Press Next round." : task; was = Solved;
        }

        bool Solved => playing && Level && (round < 2 || Sd < limit); bool was;

        // ---- the scene
        V3 At(double x, double h, double z = 0) => new V3(pivot.Value - 10, Apex, 0) + new V3(x - pivot.Value, h + Deep, 0).Turned(new V3(0, 0, angle)) + new V3(0, 0, z);

        protected override void Tick(double dt)
        {
            if (follow && v.Length > 0) pivot.Value = Mean;
            StatisticsTool.Frame(Scene, -10.9, 10.9, -1.3, v.Length > 8 ? 10.2 : 9, 0, 92, 52, 12, 5);
            // The beam swings like a real one: it speeds up towards its new angle and comes to rest there. Even a small difference can be seen.
            double to = Level ? 0 : -Math.Sign(Off) * (1.4 + 5.2 * (1 - Math.Exp(-Math.Abs(Off) / 1.5))); speed += (45 * (to - angle) - 6 * speed) * dt; angle += speed * dt; if (dt == 0) angle = to;
            stand.At = new V3(pivot.Value - 10, Apex, 0); stand["Cap"].Colour = Level ? "10B981" : MeanInk; beam.At = At(10, 0); beam.Turn = new V3(0, 0, angle);
            double unit = 1 / Scene.Pixel, letters = Math.Max(11, Math.Min(17, unit * 0.62)); for (int i = 0; i < 11; i++) { marks[i].Pixels = letters; marks[i].At = At(i * 2, -0.66, -0.7); }
            var stack = new Dictionary<double, int>(); double m = v.Length == 0 ? 0 : Mean, s = v.Length == 0 ? 0 : Sd, mid = v.Length == 0 ? 0 : StatisticsTool.Median(v), tall = 0;
            for (int i = 0; i < balls.Length; i++)
            {
                bool on = i < v.Length; balls[i].Visible = grips[i].Visible = on; if (!on) continue;
                stack.TryGetValue(v[i], out int below); stack[v[i]] = below + 1; double h = Ball + below * 2 * Ball; if (Math.Abs(v[i] - mid) < 1.6) tall = Math.Max(tall, h + Ball);
                balls[i].At = At(v[i], h); grips[i].At = At(v[i], h, -0.5); balls[i]["Skin"].Colour = i == held && move ? Held : band ? Math.Abs(v[i] - m) < s ? "34D399" : "FDA4AF" : Plain;
            }
            foot.At = new V3(pivot.Value - 10, 0.75, -1.1); foot.Visible = turn;
            Tag(pivotName, numbers && Level ? $"`bar(x) = {Num(m, 2)}`" : $"pivot at {Text(pivot.Value)}", new V3(pivot.Value - 10, -0.75, -1.2));
            bool see = median && v.Length > 0; arrow.Visible = medianName.Visible = see; if (see) { V3 a = At(mid, tall + 1.3), b = At(mid, tall + 0.15); arrow.At = b; string key = $"{(a - b).X:0.###}"; if (key != arrowKey) { arrowKey = key; arrow.Arrow(a - b, V3.Zero, 0.09); } medianName.Text = $"median {Text(mid)}"; medianName.Pixels = 14; medianName.At = At(mid, tall + 1.3 + 13 * Scene.Pixel); }
            see = band && v.Length > 0 && s > 0.05; bracket.Visible = low.Visible = high.Visible = see;
            if (see)
            {
                string key = $"{m:0.##}{s:0.###}{angle:0.#}{pivot.Value:0.##}{Scene.Pixel:0.####}"; double r = 1.8 * Scene.Pixel;
                if (key != bandKey) { bandKey = key; bracket.Tubes(new[] { (IList<V3>)new[] { At(m - s, -1.05, -0.8), At(m - s, -1.5, -0.8), At(m + s, -1.5, -0.8), At(m + s, -1.05, -0.8) } }, r); }
                low.Text = Text(m - s); high.Text = Text(m + s); low.Pixels = high.Pixels = 13; double drop = 1.55 + 11 * Scene.Pixel; low.At = At(m - s, -drop, -0.8); high.At = At(m + s, -drop, -0.8);
            }
            bool now = Solved; if (now && !was && playing && !kept.Contains(round)) Message = round == 0 ? $"Level! The pivot stands at the mean, {Num(Mean)}. The distances on the two sides are equal. Record it." : round == 1 ? "Level! The last match has the right number of goals. Record it." : $"Level, and the values lie close together: `sigma` is only {Text(Sd)}. Record it."; was = now;
        }
        void Tag(Sign s, string text, V3 at) { s.Text = text; s.Pixels = 15; s.Visible = v.Length > 0; s.At = at; }

        protected override Cell[] Measure()
        {
            if (!playing) { Message = "Go back to the round first."; return null; }
            if (kept.Contains(round)) { Message = "This round is recorded already."; return null; }
            if (!Level) { Message = "The beam is not level yet. Which side is too heavy?"; return null; }
            if (!Solved) { Message = $"The beam is level, but `sigma` is still {Text(Sd)}. Bring the balls closer to the mean, on both sides."; return null; }
            kept.Add(round); numbers = band = median = true; Message = round == 0 ? "Recorded. Now you also see the median, and the green bracket from `bar(x) - sigma` to `bar(x) + sigma`. Press Next round." : round == 1 ? "Recorded. Press Next round." : "All three rounds are done. Go to the questions.";
            return new Cell[] { round + 1, Mean, StatisticsTool.Median(v), Sd };
        }

        // ---- the questions
        Action Look(string say, Action set) => () => { playing = false; set(); Message = say; };

        void Ask()
        {
            var data = Data(8, 2, 18, x => { double a = x.Average(), d = StatisticsTool.Sd(x); int inside = x.Count(y => Math.Abs(y - a) < d); return Whole(a * 2) && a != StatisticsTool.Median(x) && d > 2.5 && inside >= 4 && inside <= 6 && inside != 8 - inside && x.All(y => Math.Abs(Math.Abs(y - a) - d) > 0.35); });
            var mixed = data.OrderBy(_ => Random.Next()).ToArray(); double mean = data.Average(), sd = StatisticsTool.Sd(data); int within = data.Count(x => Math.Abs(x - mean) < sd); Question q1, q2;
            Questions.Add(q1 = new Question
            {
                Concept = "Mean of a list", Marks = 2, Level = 1, Ask = $"A netball team scored these goals in eight matches: {StatisticsTool.List(mixed)}. Calculate the mean.",
                Reply = Reply.Exact(Num(mean)), Slips = { new Slip { Code = "median-for-mean", Typed = () => Num(StatisticsTool.Median(data)), Help = "That is the median. For the mean, add all the values and divide by how many there are." } },
                Working = () => new[] { $"`bar(x) = ({string.Join(" + ", mixed.Select(x => Num(x)))})/8`", $"`bar(x) = {Num(data.Sum())}/8 = {Num(mean)}`" },
                Show = Look("These are the eight matches. Is the pivot too far to the left or too far to the right?", () => Put(data, mean > 10 ? 8 : 12, shown: false)), Prove = Look($"At {Num(mean)} the beam is level.", () => Put(data, mean))
            });
            Questions.Add(q2 = new Question
            {
                Concept = "Standard deviation with a calculator", Marks = 1, Level = 1, Ask = "Use your calculator to write down the standard deviation of the goals in question 1. Round to TWO decimal places.",
                Reply = Reply.Rounded(sd, 2), Slips = { new Slip { Code = "sample-sd", Typed = () => Fixed(StatisticsTool.SampleSd(data), 2), Help = "You read `s`, which divides by `n - 1`. In the exam, use `sigma`." }, new Slip { Code = "variance", Typed = () => Fixed(sd * sd, 2), Help = "That is the variance `sigma^2`. Take its square root." } },
                Working = () => new[] { "Statistics mode for one variable: type the eight values.", $"`sigma = {Fixed(sd, 2)}`" },
                Prove = Look("The green bracket reaches one standard deviation to each side of the mean.", () => Put(data, mean, spread: true))
            });
            Questions.Add(new Question
            {
                Concept = "Variance", Marks = 1, Level = 1, Ask = "Calculate the variance of the goals in question 1. Give TWO decimal places.",
                Reply = StatisticsTool.About(sd * sd, 0.0051 * 2 * sd + 0.005, 2, "You are close. Square the standard deviation that your calculator shows, before you round it.", "two decimals"),
                Slips = { new Slip { Code = "sd-for-variance", Typed = () => Fixed(sd, 2), Help = "That is the standard deviation. The variance is `sigma^2`." }, new Slip { Code = "root-for-square", Typed = () => Fixed(Math.Sqrt(sd), 2), Help = "Square the standard deviation. Don't take a root." } },
                Working = () => new[] { "The variance is the mean of the SQUARES of the distances to the mean.", $"`sigma^2 = (sum (x - bar(x))^2)/n = {Num(data.Sum(x => (x - mean) * (x - mean)))}/8 = {Fixed(sd * sd, 2)}`", $"Or square the standard deviation: `sigma^2 = ({Fixed(sd, 2)}...)^2`".Replace("...", "") }
            });
            double Mine(Question q, double right) => q.Closed && q.Got == 0 && !double.IsNaN(q.TypedValue) ? q.TypedValue : right;
            Questions.Add(new Question
            {
                Concept = "Within one standard deviation", Marks = 2, Level = 2, Ask = "In how many of the eight matches did the goals lie within ONE standard deviation of the mean?",
                Reply = Reply.Exact(within), Slips = { new Slip { Code = "counted-outside", Typed = () => $"{8 - within}", Help = "You counted the matches outside. Count the values between `bar(x) - sigma` and `bar(x) + sigma`." } },
                Follow = () => { if (!q1.Closed || !q2.Closed || q1.Got > 0 && q2.Got > 0) return null; double a = Mine(q1, mean), d = Mine(q2, sd); return Reply.Exact(data.Count(x => x > a - d && x < a + d)); },
                Working = () => new[] { $"`bar(x) - sigma = {Num(mean)} - {Fixed(sd, 2)} = {Fixed(mean - sd, 2)}`", $"`bar(x) + sigma = {Num(mean)} + {Fixed(sd, 2)} = {Fixed(mean + sd, 2)}`", $"Between them lie {StatisticsTool.List(data.Where(x => Math.Abs(x - mean) < sd))}: {within} matches." },
                Show = Look("The pivot stands at the mean. Go one standard deviation to the left and to the right of it. Which balls do you pass?", () => Put(data, mean, shown: true)), Prove = Look("The balls inside the green bracket are green.", () => Put(data, mean, spread: true))
            });

            var small = Data(7, 1, 15, x => Whole(x.Average()) && StatisticsTool.Sd(x) > 2.5 && x.Average() != StatisticsTool.Median(x)); int more = 2 + Random.Next(3);
            Questions.Add(new Question
            {
                Concept = "Adding the same number to every value", Marks = 2, Level = 2, Uses = new[] { "add" }, Ask = $"The scorer forgot {more} goals in EVERY match. Each value becomes {more} larger. What happens to the mean and to the standard deviation?",
                Options = new[] { $"The mean becomes {more} larger, and the standard deviation stays the same", $"Both become {more} larger", "Both stay the same", $"The mean stays the same, and the standard deviation becomes {more} larger" },
                Slips = { new Slip { Option = 1, Code = "sd-moves-too", Help = "The standard deviation tells how far the values lie from the mean. Does that distance change?" }, new Slip { Option = 2, Code = "mean-does-not-move", Help = "All the balls move to the right. Can the pivot stay where it is?" } },
                Why = $"All the values and the mean move {more} to the right together. The distances to the mean do not change, so the standard deviation does not change.",
                Show = Look("The pivot follows the mean. Move the slider, and watch the balls and the pivot.", () => { Put(small, small.Average(), follows: true, shown: false); plainValues = small.ToArray(); add.Value = 0; }),
                Prove = Look("Every ball and the pivot moved together. The green bracket kept its length.", () => { Put(small, small.Average(), follows: true, spread: true); plainValues = small.ToArray(); add.Value = 0; add.Set(more); })
            });

            double miss = 0; var seven = Data(7, 1, 19, x => { miss = x[Random.Next(7)]; return Whole(x.Average()) && x.Average() >= 6 && x.Average() <= 15 && Math.Abs(miss - x.Average()) >= 2 && !Whole((x.Sum() - miss) / 6 - miss); }); double m7 = seven.Average(); var known = seven.ToList(); known.Remove(miss); known = known.OrderBy(_ => Random.Next()).ToList();
            Questions.Add(new Question
            {
                Concept = "Missing value from a given mean", Marks = 3, Level = 2, Ask = $"After SEVEN matches the mean is {Num(m7)} goals. In six of them the team scored {StatisticsTool.List(known)}. Calculate the goals in the other match.",
                Reply = Reply.Exact(Num(miss)), Slips = { new Slip { Code = "gave-the-mean", Typed = () => Num(m7), Help = "That is the mean itself. What must all seven values add up to?" }, new Slip { Code = "six-times-the-mean", Typed = () => Num(Math.Abs(6 * m7 - known.Sum()) == miss ? miss + 1 : 6 * m7 - known.Sum()), Help = "The mean is for seven matches, so multiply it by 7." } },
                Working = () => new[] { $"All seven together: `7 * {Num(m7)} = {Num(7 * m7)}`", $"The six known values: `{string.Join(" + ", known.Select(x => Num(x)))} = {Num(known.Sum())}`", $"`x = {Num(7 * m7)} - {Num(known.Sum())} = {Num(miss)}`" },
                Show = Look("One ball is missing, and the pivot stands at the mean of all seven. On which side of the pivot must the ball lie?", () => { Put(known.ToArray(), m7, shown: false); this.lost = Num(m7); }), Prove = Look($"With the last ball at {Num(miss)}, the beam is level.", () => Put(known.Concat(new[] { miss }).ToArray(), m7, hold: 6, moves: true))
            });

            var far = Data(7, 1, 13, x => Whole(x.Average()) && x[6] > x[5] && x[6] >= 10 && StatisticsTool.Sd(x) > 2 && x[5] > x[3]);
            Questions.Add(new Question
            {
                Concept = "One far value and the mean", Marks = 2, Level = 3, Uses = new[] { "value" }, Ask = $"In seven matches a team scored {StatisticsTool.List(far)} goals. The largest value was typed wrongly: it must be {Num(far[6] + 7)}, not {Num(far[6])}. What happens to the mean and to the median?",
                Options = new[] { "The mean becomes 1 larger, and the median stays the same", "The mean and the median both become 1 larger", "The mean becomes 7 larger, and the median stays the same", "The mean stays the same, and the median becomes larger" },
                Slips = { new Slip { Option = 1, Code = "median-moves-too", Help = "Put the new list in order. Which value stands in the middle?" }, new Slip { Option = 2, Code = "forgot-to-divide", Help = "The sum becomes 7 larger. What do you divide it by?" }, new Slip { Option = 3, Code = "mean-and-median-swapped", Help = "Which of the two uses all the values?" } },
                Why = "The sum becomes 7 larger, and `7/7 = 1`. The middle value of the ordered list is still the same. A value that lies far away pulls the mean, but not the median.",
                Show = Look("Move the purple ball to the right with the slider. Watch the pivot at the mean, and the blue arrow at the median.", () => Put(far, far.Average(), moves: true, follows: true, hold: 6, shown: false, mid: true)),
                Prove = Look("The pivot moved 1 to the right. The blue arrow did not move.", () => { Put(far, far.Average(), moves: true, follows: true, hold: 6, mid: true); value.Set(far[6] + 7); })
            });

            int left, right, na, nb; do { left = 2 + Random.Next(17); right = 2 + Random.Next(17); na = Random.Next(2) == 0 ? 4 : 6; nb = 10 - na; } while (Math.Abs(left - right) < 5 || (na * left + nb * right) % 10 == 0); double all = (na * left + nb * right) / 10.0;
            Questions.Add(new Question
            {
                Concept = "Mean of two groups together", Marks = 3, Level = 3, Ask = $"In the first {na} matches of a season the mean was {left} goals. In the next {nb} matches the mean was {right} goals. Calculate the mean of all 10 matches.",
                Reply = Reply.Exact(Num(all)), Slips = { new Slip { Code = "mean-of-means", Typed = () => Num((left + right) / 2.0), Help = $"That is the middle between {left} and {right}. But there were more matches in one group than in the other." } },
                Working = () => new[] { $"First group: `{na} * {left} = {na * left}` goals", $"Second group: `{nb} * {right} = {nb * right}` goals", $"`bar(x) = ({na * left} + {nb * right})/10 = {Num(all)}`" },
                Show = Look($"{na} balls lie at {left} and {nb} balls at {right}. The pivot stands exactly between them. Which side is heavier?", () => Put(Enumerable.Repeat((double)left, na).Concat(Enumerable.Repeat((double)right, nb)).ToArray(), (left + right) / 2.0, shown: false)),
                Prove = Look($"The beam is level at {Num(all)}, closer to the larger group.", () => Put(Enumerable.Repeat((double)left, na).Concat(Enumerable.Repeat((double)right, nb)).ToArray(), all))
            });
        }
    }
}
