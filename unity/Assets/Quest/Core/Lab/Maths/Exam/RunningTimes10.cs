using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 2, statistics. Fifteen learners' marks in a test, as a list to sort: the mean, median, quartiles, interquartile
    /// range and range, and the mark of a sixteenth learner from the new mean. Then the times of a fun run in a grouped frequency table:
    /// an estimate of the mean, the modal class and the class of the median. The board draws a dot plot with a box and whiskers, or a
    /// histogram.
    /// </summary>
    public class RunningTimes10 : MathsProblem, IGrade10
    {
        enum View { Marks, Times }
        int[] marks = new int[15], sorted; int late, newSum; int[] freq = new int[5]; View view;
        Plane plane; readonly List<Spot> dots = new List<Spot>(); readonly List<Outline> bars = new List<Outline>(); Outline line, box, whiskL, whiskR, mid; Name axisName, yName; readonly List<Name> ticks = new List<Name>();
        Question quart;

        public override string Id => "exam-g10-statistics-running-times";
        public override string Title => "Test marks and a fun run";
        public override string Topic => "Statistics";
        public override string Aim => "Summarise a class's test marks with the mean, median and quartiles, and the times of a fun run from a frequency table.";
        int N => freq.Sum(); double Mean => marks.Average(); int Q(int k) => sorted[k - 1];
        public override string[] Problem => new[]
        {
            $"The marks out of 100 of 15 learners in a Grade 10 class in Kimberley are: {string.Join("; ", marks)}.",
            $"A 16th learner writes the test later. With that mark, the mean of the 16 marks is {Fixed(newSum / 16.0, 2)}.",
            $"In the school's fun run, the times `t` in minutes of {N} runners are: {string.Join(", ", Enumerable.Range(0, 5).Select(i => $"{10 * i} ≤ t < {10 * i + 10}: {freq[i]}"))}."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P2 (measures of central tendency and a grouped frequency table)", "EC November 2019 Grade 10 P2 (the median and quartiles)", "NW November 2024 Grade 10 P2 (a box and whisker plot and a histogram)" };
        public override string Model => "The estimate of the mean treats every runner in a class as if they ran the time in the middle of the class.";
        public override string[] DataSheet => new[] { "`bar x = (sum x)/n`", "Estimated mean `= (sum f xx \"midpoint\")/n`" };

        protected override void Build()
        {
            do
            {
                for (int i = 0; i < 15; i++) marks[i] = 25 + Random.Next(73); sorted = marks.OrderBy(v => v).ToArray();
            } while (marks[7] == sorted[7] || sorted.Distinct().Count() < 12 || Math.Abs(Mean - sorted[7]) < 0.01 || sorted[11] - sorted[3] == sorted[14] - sorted[0]);
            int sum = marks.Sum(); do late = 30 + Random.Next(70); while ((sum + late) % 4 != 0 || 16 * late == sum + late); newSum = sum + late;
            do { for (int i = 0; i < 5; i++) freq[i] = 2 + Random.Next(11); }
            while (N % 2 == 0 || freq.Count(f => f == freq.Max()) > 1 || freq.Max() == freq[4] || MedianClass == 2 && ModalClass == 2 || Cum(MedianClass) == (N + 1) / 2 || MedianClass == ModalClass);
            Scene.Room = "StatisticsCourt";
            plane = new Plane(Scene, -8, 108, -4, 16, 0.12, 0.6, new V3(0, 4.2, 0)) { StepX = 10, StepY = 2, BoardAlpha = 0.97 };
            for (int i = 0; i < 15; i++) dots.Add(plane.Spot("2563EB", 0, 0)); for (int i = 0; i < 5; i++) { var b = plane.Polygon("1E40AF", "93C5FD", (0, 0)); b.Alpha = 0.85; bars.Add(b); }
            line = plane.Line("0F172A", (0, 0), (100, 0)); line.Pixels = 3; box = plane.Polygon("B45309", "FDE68A", (0, 0)); box.Alpha = 0.5; whiskL = plane.Line("B45309"); whiskR = plane.Line("B45309"); mid = plane.Line("B45309"); foreach (var o in new[] { whiskL, whiskR, mid }) o.Pixels = 4;
            axisName = plane.Name("mark", 100, -2.4, -90); axisName.Fixed = true; yName = plane.Name("runners", 2, 15.2, 0); yName.Fixed = true; plane.NameX = "`t`"; plane.NameY = "";
            for (int v = 0; v <= 100; v += 10) { var t = plane.Name($"{v}", v, -0.3, -90); t.Fixed = true; t.Pixels = 13; ticks.Add(t); }
            Ask();
            Formula = () => view == View.Marks ? (quart.Closed ? $"Min {Q(1)}, Q1 {Q(4)}, median {Q(8)}, Q3 {Q(12)}, max {Q(15)}" : "15 marks out of 100") : $"{N} runners";
            Message = "Put the marks in order first. The dots show where each mark lies.";
        }

        int ModalClass => Array.IndexOf(freq, freq.Max());
        int Cum(int c) => freq.Take(c + 1).Sum();
        int MedianClass { get { int at = (N + 1) / 2; for (int c = 0; c < 5; c++) if (Cum(c) >= at) return c; return 4; } }
        static string Class(int c) => $"{10 * c} <= t < {10 * c + 10}";

        protected override void Pose(double dt)
        {
            plane.Fill(64, 62); bool m = view == View.Marks; plane.Axes = plane.Numbers = plane.Grid = !m; line.Visible = m; axisName.Visible = false; yName.Visible = !m; foreach (var t in ticks) t.Visible = m;
            var seen = new Dictionary<int, int>();
            for (int i = 0; i < 15; i++) { int v = sorted[i]; seen[v] = seen.TryGetValue(v, out int k) ? k + 1 : 1; dots[i].X = v; dots[i].Y = 1.2 * seen[v]; dots[i].Visible = m; }
            bool bw = m && quart.Closed; box.Visible = whiskL.Visible = whiskR.Visible = mid.Visible = bw;
            if (bw) { double y0 = 5.5, y1 = 8.5; box.To((Q(4), y0), (Q(12), y0), (Q(12), y1), (Q(4), y1)); box.Closed = true; whiskL.To((Q(1), 7), (Q(4), 7)); whiskR.To((Q(12), 7), (Q(15), 7)); mid.To((Q(8), y0), (Q(8), y1)); }
            for (int c = 0; c < 5; c++) { bars[c].Visible = !m; bars[c].To((10 * c, 0), (10 * c + 10, 0), (10 * c + 10, freq[c]), (10 * c, freq[c])); bars[c].Closed = true; }
            plane.Window(m ? -5 : -8, m ? 105 : 58, m ? -3 : -1.2, m ? 11 : 16);
        }

        Action Look(View to, string say) => () => { view = to; Message = say; };

        void Ask()
        {
            double est = Enumerable.Range(0, 5).Sum(c => freq[c] * (10 * c + 5)) / (double)N, low = Enumerable.Range(0, 5).Sum(c => freq[c] * 10 * c) / (double)N;
            int slipClass = ModalClass == 4 ? 3 : 4, slipMedian = MedianClass != 2 ? 2 : MedianClass == 0 ? 1 : 0; if (slipMedian == MedianClass) slipMedian = (MedianClass + 1) % 5;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "The mean", Marks = 2, Level = 1, Ask = "Calculate the mean mark. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Mean, 2),
                Slips = { new Slip { Code = "divided-by-14", Typed = () => Fixed(marks.Sum() / 14.0, 2), Help = "There are 15 marks, so divide the total by 15." } },
                Working = () => new[] { $"`bar x = {marks.Sum()}/15 = {Fixed(Mean, 2)}`" }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "The median", Marks = 1, Level = 1, Ask = "Write down the median mark.", Reply = Reply.Exact(Q(8).ToString()),
                Slips = { new Slip { Code = "not-sorted", Typed = () => marks[7].ToString(), Help = "Put the marks in order first. The median is the middle mark of the ordered list." } },
                Working = () => new[] { $"In order: {string.Join("; ", sorted)}", $"The 8th mark is {Q(8)}" },
                Show = Look(View.Marks, "The dots are the marks in order. Which one is in the middle?")
            });
            Questions.Add(quart = new Question
            {
                Number = "1.3", Concept = "The interquartile range", Marks = 3, Level = 3, Ask = "Determine the interquartile range of the marks.", Reply = Reply.Exact((Q(12) - Q(4)).ToString()),
                Slips = { new Slip { Code = "range-instead", Typed = () => (Q(15) - Q(1)).ToString(), Help = "That is the range. The interquartile range is `Q_3 - Q_1`." } },
                Working = () => new[] { $"`Q_1` is the 4th mark: {Q(4)}", $"`Q_3` is the 12th mark: {Q(12)}", $"IQR `= {Q(12)} - {Q(4)} = {Q(12) - Q(4)}`" },
                Show = Look(View.Marks, "Seven marks are below the median and seven above. Find the middle of each half."), Prove = Look(View.Marks, "The box goes from `Q_1` to `Q_3`: the middle half of the marks.")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "The range", Marks = 1, Level = 1, Ask = "Write down the range of the marks.", Reply = Reply.Exact((Q(15) - Q(1)).ToString()),
                Slips = { new Slip { Code = "highest-only", Typed = () => Q(15).ToString(), Help = "The range is the highest mark minus the lowest mark." } },
                Working = () => new[] { $"Range `= {Q(15)} - {Q(1)} = {Q(15) - Q(1)}`" }, Show = Look(View.Marks, "The whiskers go from the lowest to the highest mark.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "A missing value from the mean", Marks = 3, Level = 4, Ask = "Calculate the mark of the 16th learner.", Reply = Reply.Exact(late.ToString()),
                Slips = { new Slip { Code = "new-mean", Typed = () => Fixed(newSum / 16.0, 2), Help = "That is the new mean. Work out the new total, and take away the total of the 15 marks." } },
                Working = () => new[] { $"New total `= 16 xx {Fixed(newSum / 16.0, 2)} = {newSum}`", $"Mark `= {newSum} - {marks.Sum()} = {late}`" }
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "An estimate of the mean from grouped data", Marks = 3, Level = 3, Ask = "Estimate the mean time of the runners. Round your answer to TWO decimal places.", Reply = Reply.Rounded(est, 2),
                Slips = { new Slip { Code = "lower-bounds", Typed = () => Fixed(low, 2), Help = "Use the midpoint of each class: 5, 15, 25, 35 and 45." } },
                Working = () => new[] { $"`(sum f xx \"midpoint\") = {Enumerable.Range(0, 5).Sum(c => freq[c] * (10 * c + 5))}`", $"Estimate `= {Enumerable.Range(0, 5).Sum(c => freq[c] * (10 * c + 5))}/{N} = {Fixed(est, 2)}` minutes" },
                Show = Look(View.Times, "Each bar is a class. The middle of each bar stands for every runner in it.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "The modal class", Marks = 1, Level = 1, Ask = "Write down the modal class.", Reply = Reply.Interval(Class(ModalClass)).With("t"),
                Slips = { new Slip { Code = "last-class", Typed = () => Class(slipClass), Help = "The modal class has the most runners: the tallest bar." } },
                Working = () => new[] { $"`{Class(ModalClass)}`, with {freq.Max()} runners" }, Show = Look(View.Times, "Which bar is the tallest?")
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "The class of the median", Marks = 2, Level = 2, Ask = "In which class is the median time?", Reply = Reply.Interval(Class(MedianClass)).With("t"),
                Slips = { new Slip { Code = "middle-class", Typed = () => Class(slipMedian), Help = $"The median is the time of runner number {(N + 1) / 2}. Add up the frequencies until you reach that runner." } },
                Working = () => new[] { $"The median is runner number `({N} + 1)/2 = {(N + 1) / 2}`", $"Running totals: {string.Join(", ", Enumerable.Range(0, 5).Select(Cum))}", $"So the median is in `{Class(MedianClass)}`" }
            });
        }
    }
}
