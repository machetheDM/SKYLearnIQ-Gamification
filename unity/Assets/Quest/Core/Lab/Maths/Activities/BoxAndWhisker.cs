using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Eleven taxis at a rank, each with its waiting time. The learner parks them in order, taps the median and the quartiles, and a
    /// box and whisker diagram grows on the wall below them. The bays are 2 units apart, and 3 minutes on the wall are 1 unit.
    /// </summary>
    public class BoxAndWhisker : MathsActivity
    {
        const string Mid = "1D4ED8", Low = "B45309", High = "7C3AED", End = "334155", Limit = "DC2626"; const double Top = 5.2; const int N = 11;
        enum Stage { Order, Median, Lower, Upper, Outlier, Last, Done }
        double[] time = new double[N]; readonly List<int> row = new List<int>(); readonly double[] place = new double[N];     // the time of each taxi, the taxis from left to right, and where each is now
        Stage step; bool playing = true, blank; int round, pointed = -1; readonly HashSet<int> kept = new HashSet<int>(); double[] rankA, rankB;
        LabSlider spot, last; readonly Prop[] taxis = new Prop[N]; readonly Sign[] times = new Sign[N]; readonly Handle[] grips = new Handle[N]; readonly Sign[] bays = new Sign[N], axis = new Sign[7], names = new Sign[5]; Sign axisName, limitName, headA, headB;
        readonly Shape[] links = new Shape[5]; readonly Picture[] boxes = new Picture[2]; Shape ruler, fence; string rulerKey = ""; bool showFence, showLimit, two;

        /// <summary>One box and whisker diagram on the wall.</summary>
        class Picture { public Shape Left, Right, Line; public double[] Five; public double Y; public bool On; public string Key = ""; }

        public override string Id => "box-and-whisker";
        public override string Title => "Taxis in order";
        public override string Topic => MathsTopic.Statistics;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Park eleven taxis in the order of their waiting times. Find the five numbers that make a box and whisker diagram, and test which time is an outlier.";
        public override string[] Method => new[]
        {
            "Each sign shows how many minutes a taxi waited at the rank.",
            "Drag the taxis until the times are in order, with the shortest on the left.",
            "Tap the median, and then the two quartiles. Count the taxis on each side to find them.",
            "Look how the box and whisker diagram on the wall uses the five numbers.",
            "Record each round, and answer the questions after three rounds."
        };
        public override string Model => "Real taxis leave when they are full, so they don't wait to be put in order. The whiskers here reach to the smallest and the largest value. Some books stop them earlier and draw an outlier as a separate point.";
        public override string[] DataSheet => new[] { "Interquartile range: `IQR = Q_3 - Q_1`", "A value smaller than `Q_1 - 1.5 * IQR` or larger than `Q_3 + 1.5 * IQR` is an outlier.", "For 11 values in order: `Q_1` is value 3, the median M is value 6 and `Q_3` is value 9." };

        static double X(double minutes) => minutes / 3 - 10; static double Bay(double i) => i * 2 - 10;
        double Time(int i) => time[row[i]]; bool Sorted => Enumerable.Range(1, N - 1).All(i => Time(i - 1) <= Time(i));
        double[] Five => StatisticsTool.Five(time); static double Upper(double[] f) => f[3] + 1.5 * (f[3] - f[1]);
        static string Text(double v) => Quest.Text.Num(v);

        protected override void Build()
        {
            Scene.Room = "StatisticsRank";
            for (int i = 0; i < N; i++)
            {
                int k = i; taxis[i] = Scene.Add("StatisticsTaxi", 0, Top, 0.45); times[i] = Scene.Label("", 0, 0, 0); bays[i] = Scene.Label($"{i + 1}", Bay(i), Top - 0.62, -0.3, 0.2, "7C4A34"); bays[i].Card = false;
                grips[i] = Scene.Handle("taxi" + (i + 1), "this taxi", V3.Zero, p => Park(k, (int)Math.Round((p.X + 10) / 2))); grips[i].Pixels = 0.01; grips[i].Enabled = () => step == Stage.Order;
                var tap = Button("tap" + (i + 1), "This taxi", () => { if (Choosing) Tap(row.IndexOf(k)); }); tap.InScene = true; taxis[i].Tap = tap.Id;
            }
            for (int i = 0; i < 7; i++) { axis[i] = Scene.Label($"{i * 10}", X(i * 10), 0.62, -0.2, 0.2, "334155"); axis[i].Card = false; }
            axisName = Scene.Label("minutes", 0, 0.1, -0.2, 0.2, "334155"); axisName.Card = false; limitName = Scene.Label("", 0, 0, -0.3, 0.2, Limit); headA = Scene.Label("Rank A", 0, 0, -0.3); headB = Scene.Label("Rank B", 0, 0, -0.3);
            string[] ink = { End, Low, Mid, High, End }; for (int i = 0; i < 5; i++) { names[i] = Scene.Label("", 0, 0, -0.3, 0.2, ink[i]); links[i] = Scene.Shape(ink[i], 1, true); }
            ruler = Scene.Shape("334155", 1, true); fence = Scene.Shape(Limit, 1, true); for (int i = 0; i < 2; i++) boxes[i] = new Picture { Left = Scene.Shape("F59E0B", 0.55, true), Right = Scene.Shape("8B5CF6", 0.5, true), Line = Scene.Shape("1E293B", 1, true) };

            Button("one", "Park one taxi for me", ParkOne).Visible = () => step == Stage.Order;
            spot = Slider("spot", "Bay number", 1, N, 1, 1, "", () => { pointed = (int)spot.Value - 1; }); spot.Visible = () => Choosing;
            Button("choose", "Choose the taxi in this bay", () => { if (Choosing) Tap((int)spot.Value - 1); }).Visible = () => Choosing;
            last = Slider("last", "Time of the last taxi", 20, 60, 1, 40, "min", () => { if (step == Stage.Last) time[row[N - 1]] = last.Value; }); last.Visible = () => step == Stage.Last;
            Button("next", "Next round", () => { round = Math.Min(round + 1, 2); Task(); }, true).Visible = () => playing && round < 2 && kept.Contains(round);
            Button("back", "Back to the round", Task, true).Visible = () => !playing;
            Read("`Q_1`", () => Seen(1)); Read("Median", () => Seen(2)); Read("`Q_3`", () => Seen(3)); Read("`IQR`", () => boxes[0].On && !two ? Text(Five[3] - Five[1]) : "?");
            Formula = () => !boxes[0].On || two || blank ? "" : showFence ? $"`Q_3 + 1.5 * IQR = {Text(Five[3])} + 1.5 * {Text(Five[3] - Five[1])} = {(showLimit ? $"col(F87171 ; {Text(Upper(Five))})" : "?")}`" : $"`IQR = Q_3 - Q_1 = col(C4B5FD ; {Text(Five[3])}) - col(FBBF24 ; {Text(Five[1])}) = {Text(Five[3] - Five[1])}`";
            Table.Columns = new[] { new Column("Round", "", 0), new Column("Five-number summary"), new Column("`IQR`", "", 0), new Column("Outlier") };
            Make(); Task(); Ask(); for (int i = 0; i < N; i++) place[row[i]] = Bay(i);
        }
        bool Choosing => step == Stage.Median || step == Stage.Lower || step == Stage.Upper || step == Stage.Outlier;
        string Seen(int k) => two ? "?" : boxes[0].On || found >= (k == 2 ? 1 : k == 1 ? 2 : 3) ? Text(Five[k]) : "?";
        int found;                                                   // how many of the median, Q1 and Q3 the learner has found

        // ---- the data
        /// <summary>Eleven different times in order. The five numbers stand far enough apart to read them on the wall.</summary>
        double[] Data(int least, int most, Func<double[], bool> fits)
        {
            for (; ; )
            {
                var x = Enumerable.Range(least, most - least + 1).OrderBy(_ => Random.Next()).Take(N).OrderBy(v => v).Select(v => (double)v).ToArray(); var f = StatisticsTool.Five(x);
                if (Enumerable.Range(1, 4).All(i => f[i] - f[i - 1] >= 5) && fits(x)) return x;
            }
        }
        static double[] Outliers(double[] x) { var f = StatisticsTool.Five(x); double q = 1.5 * (f[3] - f[1]); return x.Where(v => v < f[1] - q || v > f[3] + q).ToArray(); }

        void Make()
        {
            rankA = Data(4, 40, x => { var f = StatisticsTool.Five(x); double u = Upper(f); return Outliers(x).Length == 0 && u <= 56 && u >= f[4] + 4 && x[9] < f[4]; });
            rankB = Data(3, 58, x => { var o = Outliers(x); return o.Length == 1 && o[0] == x[N - 1] && x[N - 1] > Upper(StatisticsTool.Five(x)) + 1 && x[N - 2] <= 45 && !x.SequenceEqual(rankA); });
        }

        /// <summary>Parks the taxis with so many of them in a wrong place.</summary>
        void Fill(double[] x, int wrong, Random random)
        {
            time = x.ToArray(); row.Clear(); row.AddRange(Enumerable.Range(0, N)); if (wrong == 0) return;
            do { row.Clear(); row.AddRange(Enumerable.Range(0, N)); for (int i = 0; i < wrong; i++) { int from = random.Next(N), to = random.Next(N); int t = row[from]; row.RemoveAt(from); row.Insert(to, t); } } while (Longest() > N - wrong || Time(N / 2) == x[N / 2]);
        }
        /// <summary>The most taxis that are already in order, so that only the others must move.</summary>
        int Longest() { var best = new int[N]; for (int i = 0; i < N; i++) { best[i] = 1; for (int j = 0; j < i; j++) if (Time(j) < Time(i)) best[i] = Math.Max(best[i], best[j] + 1); } return best.Max(); }

        void Clear() { two = blank = showFence = showLimit = false; found = 0; pointed = -1; boxes[0].On = boxes[1].On = false; }

        void Task()
        {
            playing = true; Clear(); bool done = kept.Contains(round); var x = round == 1 ? rankB : rankA;
            if (done) { Fill(x, 0, null); Show(); step = Stage.Done; showFence = showLimit = round > 0; Message = round == 2 ? "All three rounds are done. Answer the questions." : "This round is recorded. Press Next round."; if (round == 2) time[row[N - 1]] = Math.Floor(Upper(Five)) + 1; return; }
            if (round < 2) { Fill(x, round == 0 ? 4 : 2, Random); step = Stage.Order; Message = round == 0 ? "Round 1, Rank A. Drag the taxis until the times are in order, with the shortest time on the left." : "Round 2, Rank B. Put the taxis in order again."; return; }
            Fill(x, 0, null); Show(); step = Stage.Last; last.Min = last.Value = x[N - 1]; showFence = true;
            Message = "Round 3, Rank A again. The last taxi waits longer and longer. Which is the FIRST whole number of minutes that is an outlier? Calculate the limit, and then set the time with the slider.";
        }
        void Show() { boxes[0].On = true; found = 3; }

        void Park(int taxi, int bay)
        {
            if (step != Stage.Order) return; bay = Math.Max(0, Math.Min(N - 1, bay)); int now = row.IndexOf(taxi); if (now == bay) return;
            row.RemoveAt(now); row.Insert(bay, taxi); if (Sorted) Ordered();
        }
        /// <summary>One right move for a learner who can't drag, or who wants help.</summary>
        void ParkOne()
        {
            if (step != Stage.Order) return; int before = Longest();
            for (int from = 0; from < N; from++) for (int to = 0; to < N; to++) { int t = row[from]; row.RemoveAt(from); row.Insert(to, t); if (Longest() > before) { if (Sorted) Ordered(); return; } row.RemoveAt(to); row.Insert(from, t); }
        }
        void Ordered() { if (!playing) { step = Stage.Done; Message = "In order. Now count: which taxi has five taxis on each side?"; return; } step = Stage.Median; Message = "In order! Now tap the taxi with the MEDIAN time. It has the same number of taxis on both sides."; }

        void Tap(int at)
        {
            if (at < 0 || !Choosing) return; pointed = at; spot.Value = at + 1; int left = at, right = N - 1 - at; string Count(int n) => n == 0 ? "no taxi" : n == 1 ? "1 taxi" : n + " taxis";
            if (step == Stage.Median) { if (at != 5) { Message = $"This taxi has {Count(left)} on its left and {Count(right)} on its right. The median has equally many on both sides."; return; } found = 1; step = Stage.Lower; Message = "Right: 5 on each side. Now look only at the five taxis on the LEFT of the median. Tap the middle one. It is the lower quartile."; }
            else if (step == Stage.Lower) { if (at != 2) { Message = at >= 5 ? "The lower quartile lies to the left of the median." : $"Of the five taxis on the left, {Count(at)} {(at == 1 ? "stands" : "stand")} before this one and {Count(4 - at)} after it. The middle one has two on each side."; return; } found = 2; step = Stage.Upper; Message = "Right. Do the same with the five taxis on the RIGHT of the median. Tap the upper quartile."; }
            else if (step == Stage.Upper) { if (at != 8) { Message = at <= 5 ? "The upper quartile lies to the right of the median." : $"Of the five taxis on the right, {Count(at - 6)} {(at == 7 ? "stands" : "stand")} before this one and {Count(N - 1 - at)} after it. The middle one has two on each side."; return; }
                Show(); if (round == 0) { step = Stage.Done; Message = "The box reaches from the lower to the upper quartile, and the whiskers reach to the shortest and the longest time. Half of the taxis are inside the box. Record it."; } else { step = Stage.Outlier; showFence = true; Message = "One time at this rank is an outlier. Calculate the limit under the scene, and tap the taxi that lies beyond it."; } }
            else if (step == Stage.Outlier) { if (at != N - 1) { Message = $"{Text(Time(at))} minutes is not larger than the limit. Work it out: `{Text(Five[3])} + 1.5 * {Text(Five[3] - Five[1])}`."; return; } step = Stage.Done; showLimit = true; Message = $"Right: {Text(Time(at))} is larger than {Text(Upper(Five))}. The red line on the wall is the limit. Record it."; }
        }

        protected override Cell[] Measure()
        {
            if (!playing) { Message = "Go back to the round first."; return null; }
            if (kept.Contains(round)) { Message = "This round is recorded already."; return null; }
            if (step != Stage.Done && step != Stage.Last) { Message = step == Stage.Order ? "First put all the taxis in order." : step == Stage.Outlier ? "First tap the taxi with the outlier." : "First tap the median and both quartiles."; return null; }
            string far = "none";
            if (round == 2)
            {
                double u = Upper(Five), t = time[row[N - 1]]; if (t <= u) { Message = $"{Text(t)} minutes is not an outlier yet. An outlier is larger than `Q_3 + 1.5 * IQR`."; return null; }
                if (t - 1 > u) { Message = $"{Text(t)} minutes is an outlier, but a shorter time is an outlier too. Find the first one."; return null; }
                step = Stage.Done; showLimit = true;
            }
            if (round > 0) far = Text(time[row[N - 1]]); kept.Add(round); var f = Five;
            Message = round == 0 ? "Recorded. Press Next round." : round == 1 ? "Recorded. The red line shows the limit. Press Next round." : "Recorded. The last time changed a lot, but the box did not move at all. All three rounds are done. Go to the questions.";
            return new Cell[] { round + 1, StatisticsTool.List(f), f[3] - f[1], far };
        }

        // ---- the scene
        protected override void Tick(double dt)
        {
            StatisticsTool.Frame(Scene, -11.2, 11.2, -0.3, 8.5, 0, 62, 54, 10, 5); double px = Scene.Pixel; var f = Five; bool wall = boxes[0].On || step >= Stage.Median && found > 0;
            for (int i = 0; i < N; i++)
            {
                int k = row[i]; place[k] = dt == 0 ? Bay(i) : Ease(place[k], Bay(i), 9, dt); double off = Math.Min(1, Math.Abs(place[k] - Bay(i)));
                taxis[k].At = new V3(place[k], Top + 0.02, 0.45 - 1.1 * off); bool is5 = !two && !blank && (i == 5 && found >= 1 || i == 2 && found >= 2 || i == 8 && found >= 3), beyond = showLimit && !two && !blank && time[k] > Upper(f);
                taxis[k]["Stripe"].Colour = beyond ? Limit : is5 ? (i == 5 ? "3B82F6" : i == 2 ? "D97706" : "8B5CF6") : i == pointed && Choosing ? "10B981" : null;
                times[k].Text = blank || two ? "" : Text(time[k]); times[k].Pixels = Math.Max(12.5, Math.Min(18, 0.62 / px)); times[k].At = new V3(place[k], Top + 2.42 + 10 * px, -0.6 * off); times[k].Colour = beyond ? Limit : "0F172A"; grips[k].At = new V3(place[k], Top + 1.2, -0.2); bays[i].Pixels = Math.Max(10, Math.Min(13, 0.45 / px));
            }
            foreach (var a in axis) a.Pixels = 12.5; axisName.Pixels = 12.5; for (int i = 0; i < 7; i++) axis[i].At = new V3(X(i * 10), 1 - 11 * px, -0.2); axisName.At = new V3(X(60) - axisName.Wide / 2 + 8 * px, 1 - 26 * px, -0.2);
            string key = $"{px:0.####}{wall || two}"; if (key != rulerKey) { rulerKey = key; ruler.Strips(Enumerable.Range(0, 13).Select(i => (new V3(X(i * 5), 1, -0.08), new V3(X(i * 5), i % 2 == 0 ? 1.28 : 1.16, -0.08))).Concat(new[] { (new V3(-10.3, 1, -0.08), new V3(10.3, 1, -0.08)) }), 1.8 * px, new V3(0, 0, -1)); }
            if (two) { boxes[0].Y = 3.5; boxes[1].Y = 1.85; } else { boxes[0].Y = 2.6; boxes[0].Five = f; }
            foreach (var b in boxes) Draw(b, px); headA.Visible = headB.Visible = two; headA.Pixels = headB.Pixels = 13; if (two) { headA.At = new V3(-9.9 + headA.Wide / 2, boxes[0].Y + 0.86, -0.3); headB.At = new V3(-9.9 + headB.Wide / 2, boxes[1].Y + 0.86, -0.3); }
            string[] words = { "min", "`Q_1`", boxes[0].On ? "M" : "median", "`Q_3`", "max" };
            for (int i = 0; i < 5; i++)
            {
                bool on = !two && (boxes[0].On || (i == 2 && found >= 1) || (i == 1 && found >= 2)); links[i].Visible = names[i].Visible = on; if (!on) continue;
                int bay = i == 0 ? 0 : i == 4 ? N - 1 : i * 3 - 1; double x = X(f[i]), low = boxes[0].Y + (i == 0 || i == 4 ? 0.3 : 0.62); links[i].Visible = !blank;
                links[i].Strips(new[] { (new V3(Bay(bay), Top - 0.95, -0.1), new V3(x, low + 0.35, -0.1)), (new V3(x, low + 0.35, -0.1), new V3(x, low, -0.1)) }, 1.6 * px, new V3(0, 0, -1));
                if (!boxes[0].On) links[i].Strips(new[] { (new V3(Bay(bay), Top - 0.95, -0.1), new V3(x, 2.1, -0.1)), (new V3(x, 2.1, -0.1), new V3(x, 1, -0.1)) }, 1.6 * px, new V3(0, 0, -1));
                names[i].Text = words[i]; names[i].Pixels = 12.5; names[i].At = new V3(x, i % 2 == 0 && i != 2 ? boxes[0].Y - 0.35 - 11 * px : boxes[0].Y - 0.62 - 11 * px, -0.3); if (!boxes[0].On) names[i].At = new V3(x + 30 * px, 1.7, -0.3);
            }
            bool line = showFence && showLimit && !two; fence.Visible = limitName.Visible = line;
            if (line) { double x = X(Upper(f)); fence.Strips(Enumerable.Range(0, 9).Select(i => (new V3(x, 1 + i * 0.42, -0.12), new V3(x, 1.26 + i * 0.42, -0.12))), 2.4 * px, new V3(0, 0, -1)); limitName.Text = $"limit {Text(Upper(f))}"; limitName.Pixels = 13; limitName.At = new V3(Math.Min(x, 10.6 - limitName.Wide / 2), Top - 0.95, -0.35); }
        }

        void Draw(Picture b, double px)
        {
            b.Left.Visible = b.Right.Visible = b.Line.Visible = b.On; if (!b.On || b.Five == null) return;
            string key = string.Join(" ", b.Five) + $"{b.Y} {px:0.#####}"; if (key == b.Key) return; b.Key = key; double t = two ? 0.5 : 0.62; V3 P(double v, double y, double z = -0.14) => new V3(X(v), b.Y + y, z); var f = b.Five;
            void Fill(Shape s, double u, double v) => s.Set(new[] { P(u, -t, -0.1), P(u, t, -0.1), P(v, t, -0.1), P(v, -t, -0.1) }, new[] { 0, 1, 2, 0, 2, 3 }); Fill(b.Left, f[1], f[2]); Fill(b.Right, f[2], f[3]);
            b.Line.Tubes(new[] { new[] { P(f[1], -t), P(f[1], t), P(f[3], t), P(f[3], -t), P(f[1], -t) }, new[] { P(f[2], -t), P(f[2], t) }, new[] { P(f[0], 0), P(f[1], 0) }, new[] { P(f[3], 0), P(f[4], 0) }, new[] { P(f[0], -0.28), P(f[0], 0.28) }, new[] { P(f[4], -0.28), P(f[4], 0.28) } }.Select(p => (IList<V3>)p), 1.25 * px);
        }

        // ---- the questions
        Action Look(string say, Action set) => () => { playing = false; Clear(); step = Stage.Done; set(); Message = say; };

        void Ask()
        {
            var data = Data(3, 58, x => { var o = Outliers(x); return o.Length == 1 && o[0] == x[N - 1] && Upper(StatisticsTool.Five(x)) <= 56; }); var f = StatisticsTool.Five(data); var order = new Random(Random.Next()); var mixed = data.OrderBy(_ => order.Next()).ToArray(); while (mixed[5] == f[2]) mixed = mixed.OrderBy(_ => order.Next()).ToArray();
            void Mixed() { time = mixed.ToArray(); row.Clear(); row.AddRange(Enumerable.Range(0, N)); } void Line() { time = data.ToArray(); row.Clear(); row.AddRange(Enumerable.Range(0, N)); } Question median, range; string times = StatisticsTool.List(mixed);
            Questions.Add(median = new Question
            {
                Concept = "Median of a list", Marks = 2, Level = 1, Ask = $"Eleven taxis at another rank waited these times, in minutes: {times}. Determine the median.",
                Reply = Reply.Exact(Text(f[2])), Slips = { new Slip { Code = "not-in-order", Typed = () => Text(mixed[5]), Help = "That is the middle of the list as it was written down. Put the values in order first." }, new Slip { Code = "gave-the-position", Typed = () => f[2] == 6 ? "5" : "6", Help = "6 is the position of the median in the ordered list. Which value stands there?" } },
                Working = () => new[] { $"In order: {StatisticsTool.List(data)}", $"The middle value is number 6 of 11, so the median is {Text(f[2])}." },
                Show = Look("Drag the taxis into order. Then count from both ends.", () => { Mixed(); step = Stage.Order; }), Prove = Look("Five taxis stand on each side of the blue one.", () => { Line(); found = 1; })
            });
            Questions.Add(range = new Question
            {
                Concept = "Interquartile range", Marks = 3, Level = 2, Unit = "min", Ask = "Calculate the interquartile range of the times in question 1.",
                Reply = Reply.Exact(Text(f[3] - f[1])), Slips = { new Slip { Code = "range-for-iqr", Typed = () => Text(f[4] - f[0]), Help = "That is the range, from the smallest to the largest value. The interquartile range uses the two quartiles." }, new Slip { Code = "positions", Typed = () => f[3] - f[1] == 6 ? "9" : "6", Help = "Subtract the VALUES of the quartiles, not their positions." } },
                Working = () => new[] { $"`Q_1` is the middle of {StatisticsTool.List(data.Take(5))}: `Q_1 = {Text(f[1])}`", $"`Q_3` is the middle of {StatisticsTool.List(data.Skip(6))}: `Q_3 = {Text(f[3])}`", $"`IQR = {Text(f[3])} - {Text(f[1])} = {Text(f[3] - f[1])}`" },
                Show = () => { if (median.Closed) Look("In order. Look at the five taxis on each side of the blue median. Which is the middle one of each five?", () => { Line(); found = 1; })(); else Look("Put the taxis in order first, and find the median.", () => { Mixed(); step = Stage.Order; })(); },
                Prove = Look("The length of the box is the interquartile range.", () => { Line(); Show(); })
            });
            Questions.Add(new Question
            {
                Concept = "Limit for outliers", Marks = 2, Level = 2, Unit = "min", Ask = "In question 1, a time is an outlier if it is larger than `Q_3 + 1.5 * IQR`. Calculate this limit.",
                Reply = Reply.Exact(Text(Upper(f))), Slips = { new Slip { Code = "limit-from-the-median", Typed = () => Text(f[2] + 1.5 * (f[3] - f[1])), Help = "You started from the median. Start from the upper quartile." }, new Slip { Code = "limit-without-q3", Typed = () => Text(1.5 * (f[3] - f[1])), Help = "That is `1.5 * IQR`. Now add it to the upper quartile." } },
                Follow = () => { if (!range.Closed || range.Got > 0 || double.IsNaN(range.TypedValue)) return null; return Reply.Exact(Num(f[3] + 1.5 * range.TypedValue)); },
                Working = () => new[] { $"`Q_3 + 1.5 * IQR = {Text(f[3])} + 1.5 * {Text(f[3] - f[1])}`", $"`= {Text(Upper(f))}`", $"So {Text(data[N - 1])} is an outlier." },
                Show = () => { if (range.Closed) Look("Think of one and a half box lengths, starting at the right end of the box. Where do they end on the scale?", () => { Line(); Show(); })(); else Look("Find the quartiles in question 2 first.", () => { Mixed(); step = Stage.Order; })(); },
                Prove = Look($"The time {Text(data[N - 1])} lies to the right of the red limit, so it is an outlier.", () => { Line(); Show(); showFence = showLimit = true; })
            });

            int kind = Random.Next(3); bool toRight = kind == 0, even = kind == 2; double c = 5 + Random.Next(5), narrow = 5 + Random.Next(2), wide = 13 + Random.Next(5); var s = new[] { c, 0, 0, 0, 0 }; double[] gaps = { narrow, narrow, wide, wide + 2 }; if (!toRight) Array.Reverse(gaps); if (even) gaps = new[] { wide - 2, narrow + 1, narrow + 1, wide - 2 }; for (int i = 0; i < 4; i++) s[i + 1] = s[i] + gaps[i];
            Questions.Add(new Question
            {
                Concept = "Skewness from a box", Marks = 2, Level = 2, Ask = $"The five-number summary of another set of times is ({StatisticsTool.List(s)}). Describe the distribution of the data.",
                Options = even ? new[] { "Symmetrical: both halves of the data are spread out equally", "Skewed to the right (positively skewed): the values above the median are spread out more", "Skewed to the left (negatively skewed): the values below the median are spread out more" } : toRight ? new[] { "Skewed to the right (positively skewed): the values above the median are spread out more", "Skewed to the left (negatively skewed): the values above the median are spread out more", "Skewed to the left (negatively skewed): most of the values are small", "Symmetrical: there are equally many values on both sides of the median" }
                    : new[] { "Skewed to the left (negatively skewed): the values below the median are spread out more", "Skewed to the right (positively skewed): the values below the median are spread out more", "Skewed to the right (positively skewed): most of the values are large", "Symmetrical: there are equally many values on both sides of the median" },
                Slips = even ? new List<Slip> { new Slip { Option = 1, Code = "skew-in-symmetric", Help = "Subtract: how far is it from the median to `Q_3`, and from `Q_1` to the median?" }, new Slip { Option = 2, Code = "skew-in-symmetric", Help = "Subtract: how far is it from the median to `Q_3`, and from `Q_1` to the median?" } } : new List<Slip> { new Slip { Option = 1, Code = "skew-direction", Help = "The reason is right. The skewness has the name of the side with the long tail." }, new Slip { Option = 2, Code = "skew-direction", Help = "The skewness has the name of the side with the long tail, not of the side with most of the values." }, new Slip { Option = 3, Code = "equal-numbers", Help = "There are always equally many values on both sides of the median. Compare how far they are spread." } },
                Why = $"From the median to `Q_3` is {Text(s[3] - s[2])}, and from `Q_1` to the median is {Text(s[2] - s[1])}. " + (even ? "The two whiskers are equally long too, so the diagram looks the same on both sides." : $"The longer part and the longer whisker are on the {(toRight ? "right" : "left")}, so that is the side of the tail."),
                Show = Look("This is the diagram. On which side of the median is the box longer?", () => Only(s)), Prove = Look(even ? "Fold the diagram at the median: the two sides fit on each other." : $"The tail points to the {(toRight ? "right" : "left")}.", () => Only(s))
            });

            int tail = Random.Next(3) - 1, centre = 24 + Random.Next(10); double average = centre + tail * (6 + Random.Next(4)) + (tail == 0 ? 0.2 : 0);
            string[] shapes = { "Skewed to the right: a few very long times pull the mean above the median", "Symmetrical: the mean and the median are almost equal", "Skewed to the left: a few very short times pull the mean below the median" };
            Questions.Add(new Question
            {
                Concept = "Skewness from the mean and the median", Marks = 2, Level = 2, Ask = $"At a third rank the median time is {centre} minutes and the mean time is {Text(average)} minutes. What does this tell you about the distribution of the times?",
                Options = tail > 0 ? shapes : tail == 0 ? new[] { shapes[1], shapes[0], shapes[2] } : new[] { shapes[2], shapes[1], shapes[0] },
                Slips = { new Slip { Option = tail > 0 ? 2 : 1, Code = "mean-median-order", Help = "Which is larger, the mean or the median?" }, new Slip { Option = tail > 0 ? 1 : 2, Code = "mean-median-order", Help = "Far values pull the mean towards them, but not the median. To which side was the mean pulled?" } },
                Why = tail == 0 ? "The mean and the median lie close together, so neither side has a long tail." : $"The mean is {(tail > 0 ? "larger" : "smaller")} than the median. Far values pull the mean towards the tail, so the tail is on the {(tail > 0 ? "right" : "left")}."
            });

            double[] a, b; do { a = Five5(); b = Five5(); } while (!(b[2] >= a[2] + 5 && b[3] - b[1] >= a[3] - a[1] + 5 && b[1] < a[3] && b[4] <= 58 && Math.Abs(b[2] - a[3]) >= 2));
            Questions.Add(new Question
            {
                Concept = "Comparing two boxes", Marks = 3, Level = 3, Ask = $"The five-number summary of the times at Rank A is ({StatisticsTool.List(a)}) and at Rank B it is ({StatisticsTool.List(b)}). Choose every statement that is true.",
                Options = new[] { "The median time at Rank B is longer than at Rank A", "The middle half of the times is spread out more at Rank B", $"About a quarter of the taxis at Rank A waited longer than {Text(a[3])} minutes", "There were more taxis at Rank B, because its box is longer", $"The mean time at Rank B is {Text(b[2])} minutes" },
                Rights = new[] { 0, 1, 2 }, Slips = { new Slip { Option = 3, Code = "length-is-number", Help = "Each part of a diagram holds a quarter of the data. A longer box means that the values are more spread out, not that there are more of them." }, new Slip { Option = 4, Code = "median-is-mean", Help = "The line inside the box is the median. The diagram doesn't show the mean." } },
                Why = $"The medians are {Text(a[2])} and {Text(b[2])}, and the interquartile ranges are {Text(a[3] - a[1])} and {Text(b[3] - b[1])}. A quarter of the data lies above `Q_3`. A box and whisker diagram shows neither the mean nor how many values there are.",
                Show = Look("Compare the lines inside the boxes, and then the lengths of the boxes.", () => { Only(a); two = true; boxes[0].Five = a; boxes[1].Five = b; boxes[1].On = true; }), Prove = Look("The box of Rank B is longer, and its median lies further to the right.", () => { Only(a); two = true; boxes[0].Five = a; boxes[1].Five = b; boxes[1].On = true; })
            });
            int many = 40 + 20 * Random.Next(5); bool above = Random.Next(2) == 0;
            Questions.Add(new Question
            {
                Concept = "Quarters of the data", Marks = 2, Level = 2, Ask = $"On another day, {many} taxis had the five-number summary ({StatisticsTool.List(a)}). About how many taxis waited {(above ? $"longer than {Text(a[1])}" : $"less than {Text(a[3])}")} minutes?",
                Reply = Reply.Exact(many * 3 / 4), Slips = { new Slip { Code = "one-quarter", Typed = () => $"{many / 4}", Help = $"That is one quarter. How many quarters of the data lie {(above ? "above the lower" : "below the upper")} quartile?" }, new Slip { Code = "half", Typed = () => $"{many / 2}", Help = "Half of the data lies on one side of the MEDIAN. Which of the five numbers is this one?" } },
                Working = () => new[] { $"{Text(above ? a[1] : a[3])} is the {(above ? "lower" : "upper")} quartile, so 75% of the data lies {(above ? "above" : "below")} it.", $"`75/100 * {many} = {many * 3 / 4}`" },
                Show = Look("The five numbers cut the data into four parts with equally many taxis. Which parts are asked?", () => Only(a)), Prove = Look("Three of the four parts lie on that side.", () => Only(a))
            });
        }
        /// <summary>A five-number summary for the wall, with room between the numbers.</summary>
        double[] Five5() { var v = new double[5]; v[0] = 2 + Random.Next(8); for (int i = 1; i < 5; i++) v[i] = v[i - 1] + 5 + Random.Next(11); return v; }
        /// <summary>Shows only a box. The taxis have no times then.</summary>
        void Only(double[] five) { time = new[] { five[0], five[0], five[1], five[1], five[2], five[2], five[2], five[3], five[3], five[4], five[4] }; row.Clear(); row.AddRange(Enumerable.Range(0, N)); blank = true; Show(); }
    }
}
