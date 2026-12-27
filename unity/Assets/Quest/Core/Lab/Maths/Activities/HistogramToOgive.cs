using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A fun run. The bars of the histogram say how many runners finished in every 5 minutes, and the ogive how many have finished
    /// by a certain time. The learner plots the ogive while the runners cross the line. On the board 1 unit is 1 minute, and the
    /// results board stands 8 units above the road.
    /// </summary>
    public class HistogramToOgive : MathsActivity
    {
        const string Bar = "2563EB", Heap = "7DB4FF", Ogive = "BE123C", Poly = "047857", Reader = "B45309"; const int K = 5; const double First = 15, Width = 5, UnitY = 0.36, Finish = 5;
        static readonly string[] Shirts = { "2563EB", "F59E0B", "10B981", "DB2777", "8B5CF6" };
        int[] f = new int[K]; int total, built; StatisticsOgive curve = new StatisticsOgive(First, Width, new int[K]);                  // the frequency of each class, all runners, and how many points of the ogive are plotted
        int[] mine; double[] finish; double clock, toClock; bool playing = true, grounded, reading, stacked, polygon, bars = true, counts = true; int target; readonly HashSet<int> kept = new HashSet<int>();
        Plane plane; readonly Outline[] bar = new Outline[K], heap = new Outline[K]; readonly Name[] count = new Name[K]; readonly Spot[] dots = new Spot[K + 1]; Outline poly, reader; Curve ogive; Handle point; Name pointName, readName; Sign finishSign;
        // The frequency polygon that the learner draws in a question: seven corners, from A to G, in any order.
        static readonly string[] Letters = { "A", "B", "C", "D", "E", "F", "G" }; readonly double[] cx = new double[K + 2], cy = new double[K + 2]; readonly Handle[] corners = new Handle[K + 2]; readonly Name[] letters = new Name[K + 2]; bool drawing, moving; int[] asked = new int[K]; Question draw;
        LabSlider atTime, atCount, runner, left, high; LabChoice view, corner; readonly Prop[] runners = new Prop[60];

        public override string Id => "histogram-to-ogive";
        public override string Title => "The fun run";
        public override string Topic => MathsTopic.Statistics;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Sixty people run 5 km. Build the cumulative frequency curve (ogive) while they cross the finish line, and read the median and the quartiles from it.";
        public override string[] Method => new[]
        {
            "Each bar of the histogram shows how many runners finished in those 5 minutes.",
            "The ogive shows how many have finished SO FAR. Add the bars, one after the other.",
            "Drag the red grip to the next point of the ogive, and press Plot this point. The sliders do the same.",
            "Read the curve: choose a runner on the vertical axis, go across to the curve, and then down to the time.",
            "Record the lower quartile, the median and the upper quartile, and answer the questions."
        };
        public override string Model => "In a table of classes we don't know the exact time of each runner. The scene gives every runner a time that fits the curve. So the median and the quartiles from an ogive are estimates.";
        public override string[] DataSheet => new[] { "Estimated mean: `bar(x) = (sum (f * x))/n`, where `x` is the middle of a class", "Plot an ogive at the END of each class. It starts on the horizontal axis, at the beginning of the first class.", "Plot a frequency polygon at the MIDDLE of each class." };

        static double Edge(int i) => First + Width * i; int Sum(int classes) => f.Take(classes).Sum(); static string Text(double v, int places = 1) => Quest.Text.Num(v, places);
        static string Class(int i) => $"{Edge(i)} <= t < {Edge(i + 1)}";

        void Data(int[] x) { f = x.ToArray(); total = f.Sum(); curve = new StatisticsOgive(First, Width, f); finish = Enumerable.Range(0, total).Select(i => When(i + 0.5)).ToArray(); }
        double InBy(double t) => curve.InBy(t); double When(double n) => curve.When(n);

        protected override void Build()
        {
            Scene.Room = "StatisticsRun";
            plane = new Plane(Scene, 10, 45, 0, 66, 1, UnitY, new V3(-27.5, 8, 0)) { StepX = 5, StepY = 10, BoardAlpha = 0, NameX = "`t` (min)", NameY = "runners" };
            for (int i = 0; i < K; i++) { heap[i] = plane.Polygon("3B82F6", Heap); heap[i].Alpha = 0.35; heap[i].Pixels = 1.5; bar[i] = plane.Polygon("1D4ED8", Bar); bar[i].Alpha = 0.55; bar[i].Pixels = 1.5; count[i] = plane.Name("", 0, 0, 90, "1D4ED8"); count[i].Pixels = 14; }
            poly = plane.Line(Poly); poly.Pixels = 3.5; reader = plane.Line(Reader); reader.Dashed = true; reader.Pixels = 3; ogive = plane.Curve(Ogive, InBy); ogive.From = First; ogive.To = Edge(K); ogive.Pixels = 4;
            for (int i = 0; i <= K; i++) dots[i] = plane.Spot(Ogive, Edge(i), 0); pointName = plane.Name("", 0, 0, 135, Ogive); readName = plane.Name("", 0, 0, 20, Reader);
            finishSign = Scene.Label("FINISH", 5, 6.3, -0.2, 0.5, "B91C1C");
            for (int i = 0; i < runners.Length; i++) runners[i] = Scene.Add("StatisticsRunner");

            atTime = Slider("time", "`t` of the point", 10, 45, 2.5, 20, "min"); atCount = Slider("count", "Number who have finished", 0, 60, 2, 30); atTime.Visible = atCount.Visible = () => Plotting;
            Button("plot", "Plot this point", Plot, true).Visible = () => Plotting;
            runner = Slider("runner", "Runner on the vertical axis", 0, 60, 1, 10, "", () => { if (reading) toClock = When(runner.Value); }); runner.Visible = () => reading;
            view = Choice("view", "Show", new[] { "Ogive", "Histogram", "Frequency polygon" }, () => { polygon = view.Index == 2; }); view.Visible = () => playing && grounded;
            Button("back", "Back to the fun run", Resume, true).Visible = () => !playing;
            point = plane.Grip("point", "next point of the ogive", 20, 10, (x, y) => { if (!Plotting) { runner.Set(Math.Min(60, y)); return; } atTime.Set(Math.Round(x / 2.5) * 2.5); atCount.Set(Math.Round(y / 2) * 2); }, 0, Ogive); point.Enabled = () => Plotting || playing && reading && view.Index == 0;
            corner = Choice("corner", "Which point do you move?", Letters, Pick); left = Slider("left", "`t` of this point", 10, 45, 2.5, 10, "min", () => Put(corner.Index, left.Value, cy[corner.Index])); high = Slider("high", "Height of this point", 0, 50, 1, 25, "runners", () => Put(corner.Index, cx[corner.Index], high.Value));
            corner.Visible = left.Visible = high.Visible = () => Drawing; for (int i = 0; i < K + 2; i++) { int k = i; cx[i] = 10 + Width * i; cy[i] = 25; corners[i] = plane.Grip("corner" + i, "point " + Letters[i], cx[i], cy[i], (x, y) => { if (!Drawing) return; corner.Index = k; Put(k, Math.Round(x / 2.5) * 2.5, Math.Round(y)); }, 0, Poly); corners[i].Enabled = () => Drawing; letters[i] = plane.Name($"`{Letters[i]}`", 0, 0, 90, Poly); }
            Read("On the clock", () => Text(clock) + " min"); Read("Finished", () => !playing ? "?" : $"{finish.Count(t => t <= clock)} of {total}");
            Formula = () => Drawing ? $"`{Letters[corner.Index]}({Num(cx[corner.Index])} ; {Num(cy[corner.Index])})`" : !playing || !Plotting ? "" : grounded || built < K ? $"Finished before `t = {Edge(built)}`: `{(built == 1 ? "" : string.Join(" + ", f.Take(built)) + " = ")}{Sum(built)}`" : "";
            Table.Columns = new[] { new Column("What"), new Column("Runner", "", 0), new Column("Time", "min", 1) };

            do { var some = new[] { 6, 8, 10, 12, 14, 16, 18, 20 }.OrderBy(_ => Random.Next()).Take(K).ToArray(); mine = some.OrderBy(v => v).ToArray(); mine = Random.Next(2) == 0 ? new[] { mine[1], mine[4], mine[3], mine[2], mine[0] } : new[] { mine[0], mine[3], mine[4], mine[2], mine[1] }; } while (mine.Sum() != 60);
            Data(mine); built = 1; clock = toClock = Edge(1); Tell(); Ask();
        }
        bool Plotting => playing && !grounded;
        bool Drawing => drawing && !playing && !draw.Closed;
        void Pick() { moving = true; left.Value = cx[corner.Index]; high.Value = cy[corner.Index]; moving = false; }
        void Put(int i, double x, double y) { if (moving) return; cx[i] = Math.Max(left.Min, Math.Min(left.Max, x)); cy[i] = Math.Max(high.Min, Math.Min(high.Max, y)); Pick(); }

        Verdict Drawn()
        {
            bool Has(double x, double y) => Enumerable.Range(0, K + 2).Any(i => cx[i] == x && cy[i] == y); int At(double shift) => Enumerable.Range(0, K).Count(i => Has(Edge(i) + shift, asked[i]));
            int good = At(Width / 2); bool start = Has(First - Width / 2, 0), end = Has(Edge(K) + Width / 2, 0); double part = good >= 3 ? 0.5 : 0; if (good == K && start && end) return Verdict.Right();
            if (good == K) return Verdict.Wrong("polygon-in-the-air", "The five points of the classes are right. A frequency polygon also starts and ends ON the horizontal axis. Think of one empty class before the first class, and one after the last. Where are their middles?", part);
            if (At(Width) >= 3) return Verdict.Wrong("polygon-at-end", "Your heights are right, but your points stand at the END of each class. That is for an ogive. Where does a frequency polygon have its points?");
            if (At(0) >= 3) return Verdict.Wrong("polygon-at-start", "Your heights are right, but your points stand at the beginning of each class. Where does a frequency polygon have its points?");
            if (Enumerable.Range(0, K).Count(i => Has(Edge(i) + Width / 2, asked.Take(i + 1).Sum())) >= 3) return Verdict.Wrong("polygon-cumulative", "The times are right. A frequency polygon uses the frequency, not the cumulative frequency.");
            return Verdict.Wrong("points-of-polygon", $"{(good == 0 ? "None" : $"{good}")} of the 5 points of the classes {(good == 1 ? "is" : "are")} right. Each class needs one point: above the middle of the class, and as high as its bar.", part);
        }

        void Tell() => Message = built == 1 ? $"In the first 5 minutes of finishing, {f[0]} runners came in. So the first point is `({Edge(1)} ; {f[0]})`. Drag the red grip to the next point: how many have finished before `t = {Edge(2)}`?"
            : built < K ? $"Next point. Another {f[built]} runners finished before `t = {Edge(built + 1)}`. How many have finished now, all together?" : "All 60 have finished. One point is still missing: where does the curve START? Think of the time at which nobody had finished yet.";

        void Plot()
        {
            if (!Plotting) return; double t = atTime.Value, n = atCount.Value; bool ground = built == K; double wantT = ground ? First : Edge(built + 1), wantN = ground ? 0 : Sum(built + 1);
            if (t == wantT && n == wantN)
            {
                if (!ground) { built++; toClock = Edge(built); Tell(); }
                else { grounded = reading = stacked = true; target = 0; toClock = When(runner.Value); Next(); }
                return;
            }
            Message = ground ? (n != 0 ? "At the start of the curve nobody has finished yet. What is the cumulative frequency then?" : $"No runner finished before the first class began. At which time does the class `{Class(0)}` begin?")
                : t == wantT - Width / 2 ? "That is the middle of the class. There, some runners of the class are still on the road. Use the END of the class." : t != wantT ? $"This class ends at `t = {Edge(built + 1)}`. Only then have all its runners finished."
                : n == f[built] ? $"{f[built]} is the bar alone. An ogive counts everybody who has finished so far: add the earlier runners too." : $"The time is right. Add all the bars up to this time: `{string.Join(" + ", f.Take(built + 1))}`.";
        }

        static readonly string[] Names = { "Lower quartile", "Median", "Upper quartile" };
        void Next() => Message = target > 2 ? "All three times are recorded. Look at the histogram and the frequency polygon too, or go to the questions."
            : (target == 0 ? "The ogive is ready. " : "Recorded. ") + $"Now find the {Names[target].ToLower()}. Which of the 60 runners is it? Drag the grip on the vertical axis, or use the slider, and record the time.";
        void Resume() { playing = true; Data(mine); reading = grounded; stacked = true; drawing = curveOn = false; bars = counts = true; polygon = view.Index == 2; toClock = grounded ? When(runner.Value) : Edge(built); if (grounded) Next(); else Tell(); }

        protected override Cell[] Measure()
        {
            if (!playing) { Message = "Go back to the fun run first."; return null; }
            if (!grounded) { Message = "First plot all the points of the ogive."; return null; }
            if (target > 2) { Message = "All three times are recorded already."; return null; }
            if (runner.Value != 15 * (target + 1)) { Message = target == 1 ? "The median cuts the 60 runners into two halves. Which runner is that?" : $"A quarter of the runners {(target == 0 ? "finished before the lower" : "finished after the upper")} quartile. A quarter of 60 is 15. Which runner is it?"; return null; }
            var row = new Cell[] { Names[target], runner.Value, When(runner.Value) }; target++; Next(); return row;
        }

        // ---- the scene
        protected override void Tick(double dt)
        {
            StatisticsTool.Frame(Scene, -21.2, 18.6, -0.4, 32.2, 0, 76, Plotting || Drawing ? 48 : 14, 6, 4);
            clock = dt == 0 ? toClock : clock + Math.Max(-9 * dt, Math.Min(9 * dt, toClock - clock));
            for (int i = 0; i < K; i++)
            {
                double low = Sum(i), l = Edge(i), e = Edge(i + 1); void Set(Outline o, double a, double b) => o.To((l, a), (e, a), (e, b), (l, b));
                bar[i].Visible = playing ? !grounded || view.Index > 0 : bars; Set(bar[i], 0, f[i]); bar[i].Inside = Shirts[i]; bar[i].Alpha = clock >= Edge(i + 1) - 0.01 || !playing || grounded ? 0.55 : 0.18;
                heap[i].Visible = playing ? !grounded ? i < built && i > 0 : view.Index == 0 : stacked; Set(heap[i], low, low + f[i]); heap[i].Inside = Shirts[i]; heap[i].Alpha = 0.22;
                count[i].Visible = counts && bar[i].Visible; count[i].Text = $"{f[i]}"; count[i].To(Edge(i) + Width / 2, f[i]);
            }
            // A Spot gets its shape only when it is seen in the first step, so show them all then.
            for (int i = 0; i <= K; i++) { dots[i].Visible = dt == 0 || (playing ? !grounded ? i > 0 && i <= built : view.Index == 0 : curveOn); dots[i].To(Edge(i), Sum(i)); }
            ogive.Visible = playing ? grounded && view.Index == 0 : curveOn;
            poly.Visible = polygon; if (polygon) poly.To(new[] { (First - Width / 2, 0.0) }.Concat(Enumerable.Range(0, K).Select(i => (Edge(i) + Width / 2, (double)f[i]))).Concat(new[] { (Edge(K) + Width / 2, 0.0) }).ToArray());
            poly.Visible |= Drawing; if (Drawing) poly.To(Enumerable.Range(0, K + 2).OrderBy(i => cx[i]).Select(i => (cx[i], cy[i])).ToArray());
            for (int i = 0; i < K + 2; i++) { corners[i].Visible = letters[i].Visible = Drawing; plane.Put(corners[i], cx[i], cy[i]); letters[i].To(cx[i], cy[i]); }
            point.Visible = Plotting || reading && ogive.Visible && playing; pointName.Visible = Plotting; pointName.Text = $"`({Num(atTime.Value)} ; {Num(atCount.Value)})`"; pointName.To(atTime.Value, atCount.Value);
            if (Plotting) plane.Put(point, atTime.Value, atCount.Value); else plane.Put(point, 10, runner.Value);
            reader.Visible = reading && ogive.Visible; readName.Visible = reader.Visible && playing; if (reader.Visible) { double n = readAt ?? runner.Value, t = When(n); reader.To((10, n), (t, n), (t, 0)); readName.Text = $"{Text(t)} min"; readName.To(t, 0.5 * n); }
            Runners();
        }
        bool curveOn; double? readAt;

        /// <summary>A runner is as far from the line as the time that is left: 2 units for a minute. So the crowd on the road is as dense as the bars are high.</summary>
        void Runners()
        {
            finishSign.Pixels = 12.5; finishSign.At = new V3(Finish, 4.4, -0.7);
            for (int i = 0; i < runners.Length; i++)
            {
                var r = runners[i]; r.Visible = i < total; if (i >= total) continue; double x = Finish + 2.2 * (clock - finish[i]); r.Visible = x > -26 && x < 24; if (!r.Visible) continue;
                r.At = new V3(x, 0.02, -1.3 - i * 3 % 5 * 1.45); r.Scale = 0.95; r["Shirt"].Colour = Shirts[Math.Min(K - 1, (int)((finish[i] - First) / Width))];
                bool still = Math.Abs(clock - toClock) < 1e-6; double swing = Math.Sin(still ? i * 1.7 : x * 1.9 + i) * (still ? 14 : 42); r["LegA"].Turn = new V3(0, 0, swing); r["LegB"].Turn = new V3(0, 0, -swing);
            }
        }

        // ---- the questions
        Action Look(string say, Action set) => () => { playing = drawing = false; reading = polygon = stacked = curveOn = bars = counts = false; readAt = null; set(); Message = say; };

        void Ask()
        {
            int[] q; int top; do { q = Enumerable.Range(0, K).Select(_ => 3 + Random.Next(16)).ToArray(); top = Array.IndexOf(q, q.Max()); } while (q.Sum() != 50 || q.Count(v => v == q.Max()) > 1 || q.Distinct().Count() < K || top == 0 || top == K - 1 || q[2] == q[0] + q[1] || !Enumerable.Range(1, K - 1).All(i => q[i] != q.Take(i).Sum()));
            int[] c = Enumerable.Range(1, K).Select(i => q.Take(i).Sum()).ToArray(); Data(q); double q1 = When(12.5), m = When(25), q3 = When(37.5), mean = Enumerable.Range(0, K).Sum(i => q[i] * (Edge(i) + 2.5)) / 50, ends = mean + 2.5; Data(mine); asked = q;
            void Run(double at) { Data(q); toClock = at; }
            Gap Total(int i) { var wrong = new[] { q[i], c[i] + 2, c[i] - 1, c[i] + 1, c[i] - 2 }.Where(v => v != c[i] && v > 0).Distinct().Take(3).Select(v => $"{v}"); return new Gap(new[] { $"{c[i]}" }.Concat(wrong).ToArray()) { Help = $"Add {q[i]} to the cumulative frequency of the row above." }; }
            Questions.Add(new Question
            {
                Concept = "Cumulative frequency", Marks = 2, Level = 1, Ask = "The table shows the times `t`, in minutes, of 50 runners in another fun run. Complete the cumulative frequency.",
                Gaps = new Gaps { Heads = new[] { "Time (min)", "Frequency", "Cumulative frequency" }, Rows = Enumerable.Range(0, K).Select(i => $"`{Class(i)}` | {q[i]} | {(i == 1 ? "[0]" : i == 2 ? "[1]" : i == 3 ? "[2]" : c[i].ToString())}").ToArray(), All = new[] { Total(1), Total(2), Total(3) } },
                Why = $"Each number is the sum of all the frequencies up to that row: {string.Join(" ; ", c)}. The last one is 50, the number of runners.",
                Show = Look("This is the histogram of the run. Add the bars from the left to the right.", () => { Run(Edge(K)); bars = counts = true; }), Prove = Look("The bars now stand on top of each other. Read the height at the end of each class.", () => { Run(Edge(K)); stacked = curveOn = true; })
            });
            Questions.Add(new Question
            {
                Concept = "Modal class", Marks = 1, Level = 1, Ask = "Write down the modal class of the times in question 1.",
                Reply = Reply.Interval(Class(top)), Slips = { new Slip { Code = "last-class", Typed = () => Class(K - 1), Help = "The cumulative frequency is largest there. Look for the class with the largest FREQUENCY." } },
                Working = () => new[] { $"The largest frequency is {q[top]}.", $"Modal class: `{Class(top)}`" }, Show = Look("Which bar is the highest?", () => { Run(Edge(K)); bars = counts = true; })
            });
            int k = 1 + Random.Next(3);
            Questions.Add(new Question
            {
                Concept = "Point on the ogive", Marks = 1, Level = 2, Ask = $"An ogive is drawn for the times in question 1. Write down the coordinates of the point that belongs to the class `{Class(k)}`.",
                Reply = Reply.Point(new Fraction((long)Edge(k + 1)), c[k]),
                Slips = { new Slip { Code = "ogive-at-midpoint", Typed = () => Point(Edge(k) + 2.5, c[k]), Help = "The middle of a class is for a frequency polygon. When have ALL the runners of this class finished?" }, new Slip { Code = "ogive-at-start", Typed = () => Point(Edge(k), c[k]), Help = "At the beginning of the class its runners are still on the road. Use the end of the class." }, new Slip { Code = "frequency-for-cumulative", Typed = () => Point(Edge(k + 1), q[k]), Help = "The time is right. Now use the CUMULATIVE frequency." } },
                Working = () => new[] { $"The class ends at `t = {Edge(k + 1)}`, and then {c[k]} runners have finished.", $"`{Point(Edge(k + 1), c[k])}`" },
                Show = Look("Watch the runners of this class cross the line. At which time have all of them finished?", () => { Run(Edge(k)); clock = Edge(k); toClock = Edge(k + 1); bars = counts = true; }), Prove = Look("The point lies above the end of the class.", () => { Run(Edge(k + 1)); curveOn = stacked = true; })
            });
            Questions.Add(new Question
            {
                Concept = "Median from an ogive", Marks = 2, Level = 2, Unit = "min", Ask = "Press Show me. Use the ogive of the 50 runners to estimate the median time.",
                Reply = StatisticsTool.About(m, 1.2), Slips = new List<Slip> { new Slip { Code = "read-the-runner", Typed = () => "25", Help = "25 is the runner in the middle. Go from 25 on the vertical axis across to the curve, and then down to the time." } }.Where(s => Math.Abs(25 - m) > 2.4).ToList(),
                Working = () => new[] { "Half of 50 is 25.", $"From 25 on the vertical axis, across to the curve and down: about {Text(m)} minutes. Answers from {Text(m - 1.2)} to {Text(m + 1.2)} are accepted." },
                Show = Look("This is the ogive of the 50 runners. Where do you start on the vertical axis?", () => { Run(Edge(K)); curveOn = true; }), Prove = Look("The orange line shows how to read the median.", () => { Run(m); curveOn = reading = true; readAt = 25; })
            });
            Questions.Add(new Question
            {
                Concept = "Interquartile range from an ogive", Marks = 3, Level = 2, Unit = "min", Ask = "Use the same ogive to estimate the interquartile range of the times.",
                Reply = StatisticsTool.About(q3 - q1, 1.8), Slips = { new Slip { Code = "subtracted-runners", Typed = () => "25", Help = "You subtracted the runners. Read the TIME of each quartile first, and then subtract the times." } },
                Working = () => new[] { "A quarter of 50 is 12,5 and three quarters is 37,5.", $"`Q_1` is about {Text(q1)} and `Q_3` is about {Text(q3)}.", $"`IQR = {Num(q3, 1)} - {Num(q1, 1)} = {Num(Math.Round(q3, 1) - Math.Round(q1, 1), 1)}` minutes. Answers up to 1,8 away are accepted." },
                Show = Look("Which two runners do you need for the quartiles?", () => { Run(Edge(K)); curveOn = true; }), Prove = Look("Here is the lower quartile. The upper one is read in the same way, from 37,5.", () => { Run(q1); curveOn = reading = true; readAt = 12.5; })
            });
            Questions.Add(new Question
            {
                Concept = "Estimated mean", Marks = 3, Level = 2, Unit = "min", Ask = "Calculate the estimated mean of the times in question 1. Round to TWO decimal places if necessary.",
                Reply = Reply.Rounded(mean, 2), Slips = { new Slip { Code = "ends-for-midpoints", Typed = () => Fixed(ends, 2), Help = "You used the end of each class. The best guess for a runner in a class is the MIDDLE of the class." }, new Slip { Code = "divided-by-classes", Typed = () => Fixed(mean * 10, 2), Help = "Divide by the number of runners, not by the number of classes." } },
                Working = () => new[] { "The middles of the classes are 17,5 ; 22,5 ; 27,5 ; 32,5 ; 37,5.", $"`sum (f * x) = {string.Join(" + ", Enumerable.Range(0, K).Select(i => $"{q[i]} * {Num(Edge(i) + 2.5)}"))}`", $"`bar(x) = {Num(mean * 50)}/50 = {Num(mean, 2)}`" },
                Show = Look("Think that all the runners of a class came in at the middle of the class.", () => { Run(Edge(K)); bars = counts = true; })
            });
            Questions.Add(draw = new Question
            {
                Concept = "Draw a frequency polygon", Marks = 2, Level = 2, Uses = new[] { "corner", "left", "high" }, Ask = "Draw the frequency polygon for the times in question 1. Press Show me first. Then move the points A to G to the right places. The line follows them.",
                Check = () => drawing && !playing ? Drawn() : Verdict.Unread("Press Show me first, to see the points."), Solve = () => { Ready(); for (int i = 0; i < K + 2; i++) { cx[i] = First - Width / 2 + Width * i; cy[i] = i == 0 || i > K ? 0 : q[i - 1]; } Pick(); },
                Why = $"One point for each class, above its MIDDLE and at its frequency: {string.Join(", ", Enumerable.Range(0, K).Select(i => $"`{Point(Edge(i) + 2.5, q[i])}`"))}. On the axis, in the middle of an empty class on each side: `{Point(First - 2.5, 0)}` and `{Point(Edge(K) + 2.5, 0)}`.",
                Show = Ready, Prove = Look("The green line is the frequency polygon. It has a point at the middle of the top of each bar, and it starts and ends on the axis.", () => { Run(Edge(K)); bars = counts = polygon = true; })
            });
            void Ready() { Look("The bars belong to the runners of question 1. Drag the green points, or use the sliders. There are two points more than there are bars. Where must they be?", () => { Run(Edge(K)); bars = true; })(); drawing = true; }
            int cut = 2 + Random.Next(2);
            Questions.Add(new Question
            {
                Concept = "Percentage above a value", Marks = 2, Level = 2, Unit = "%", Ask = $"What percentage of the 50 runners took {Edge(cut)} minutes or longer?",
                Reply = Reply.Exact(2 * (50 - c[cut - 1])), Slips = new List<Slip> { new Slip { Code = "percentage-below", Typed = () => $"{2 * c[cut - 1]}", Help = "That is the percentage who had finished before then." }, new Slip { Code = "number-for-percentage", Typed = () => $"{50 - c[cut - 1]}", Help = "That is the number of runners. Write it as a percentage of 50." } }.Where(s => s.Code != "percentage-below" || c[cut - 1] != 25).ToList(),
                Working = () => new[] { $"Before `t = {Edge(cut)}`, {c[cut - 1]} runners had finished. So `50 - {c[cut - 1]} = {50 - c[cut - 1]}` took longer.", $"`{50 - c[cut - 1]}/50 * 100 = {2 * (50 - c[cut - 1])}`%" },
                Show = Look($"The clock stands at {Edge(cut)} minutes. Who is still on the road?", () => { Run(Edge(cut)); curveOn = true; })
            });
        }
    }
}
