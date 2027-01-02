using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, statistics. The class tells how many minutes each learner takes to get to school. The learner sorts the times into
    /// classes of 10 minutes and builds the histogram bar by bar. Then come the questions on grouped data (estimated mean, modal class,
    /// the class of the median), on a stem-and-leaf diagram and on the five-number summary, with the quartiles as medians of each half.
    /// </summary>
    public class SchoolTripTimes : MathsActivity, IGrade10
    {
        const int K = 5, N = 20; const double Width = 10;
        static readonly string[] Inks = { "2563EB", "16A34A", "D97706", "DB2777", "7C3AED" };
        class Set { public int[] F = new int[K]; public int[] Times = new int[N]; }
        Set[] sets; int round; bool asked; int lit = -1; int[] shown = new int[K];
        Plane plane; readonly Outline[] bars = new Outline[K]; readonly Handle[] grips = new Handle[K]; readonly Name[] counts = new Name[K]; readonly Name[] times = new Name[N]; Name listHead;
        readonly LabSlider[] f = new LabSlider[K];

        public override string Id => "school-trip-times";
        public override string Title => "Times to school";
        public override string Topic => "Statistics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Sort the times that learners take to get to school into classes, build the histogram, and estimate the mean, the modal class and the class of the median from it.";
        public override string[] Method => new[]
        {
            "Twenty learners wrote down how many minutes they take to get to school. Their times are on the right.",
            "Count the times in each class, such as `10 <= t < 20`. Drag the top of each bar, or use the sliders, until the bar is as high as the count.",
            "The times in a class light up when you move its bar. Record when all five bars are right.",
            "Three classes of learners make the survey. Then answer the questions."
        };
        public override string Model => "In a table of classes you no longer see each time. So a mean from the table is an estimate: each time is taken to be the middle of its class.";
        public override string[] DataSheet => new[] { "Estimated mean: `bar(x) = (sum (f * x))/n`, where `x` is the midpoint of each class", "The modal class has the largest frequency.", "Quartiles: `Q_1` is the median of the lower half, `Q_3` the median of the upper half." };

        static string Class(int i) => $"{Width * i} <= t < {Width * (i + 1)}";
        /// <summary>Frequencies for n values with one class that is clearly the largest.</summary>
        int[] Spread(int n)
        {
            while (true)
            {
                var c = new int[K]; for (int i = 0; i < n; i++) c[Random.Next(K)]++; int max = c.Max();
                if (c.All(v => v >= 1) && c.Count(v => v == max) == 1) return c;
            }
        }
        Set Make()
        {
            var s = new Set { F = Spread(N) }; int k = 0;
            for (int i = 0; i < K; i++) for (int j = 0; j < s.F[i]; j++) s.Times[k++] = (int)(Width * i) + Random.Next(10);
            s.Times = s.Times.OrderBy(_ => Random.Next()).ToArray(); return s;
        }

        protected override void Build()
        {
            Scene.Room = "StatisticsCourt"; sets = new[] { Make(), Make(), Make() };
            // The plane is wider than the histogram, because the list of times stands beside it. So it draws its own axes, only under the bars.
            plane = new Plane(Scene, -5, 82, -2.6, 12.6, 0.16, 0.7) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.98 };
            for (int k = 1; k <= 6; k++) { var g = plane.Line("CBD5E1", (0, 2 * k), (52, 2 * k)); g.Pixels = 1.5; var n = plane.Name($"{2 * k}", -2.2, 2 * k, 0, "475569"); n.Fixed = true; n.Pixels = 13; }
            for (int k = 0; k <= 5; k++) { var n = plane.Name($"{10 * k}", 10 * k, -0.9, 0, "475569"); n.Fixed = true; n.Pixels = 13; }
            var ax = plane.Line("0F172A", (0, 0), (53, 0)); ax.Pixels = 3; ax.Arrow = true; var ay = plane.Line("0F172A", (0, 0), (0, 12.6)); ay.Pixels = 3; ay.Arrow = true;
            var ny = plane.Name("learners", 10, 12.4, 0); ny.Fixed = true;
            for (int i = 0; i < K; i++)
            {
                int c = i; bars[i] = plane.Polygon(Inks[i], Inks[i]); bars[i].Alpha = 0.45; bars[i].Pixels = 2; counts[i] = plane.Name("", Width * i + 5, 0, 90, Inks[i]);
                f[i] = Slider("f" + i, $"`{Class(i)}`", 0, 12, 1, 0, "", () => { lit = c; Moved(); });
                grips[i] = plane.Grip("g" + i, "top of the bar " + Class(i), Width * i + 5, 0, (x, y) => f[c].Set(y), 1, Inks[i]); grips[i].Enabled = () => !asked;
                f[i].Visible = () => !asked;
            }
            listHead = plane.Name("Times (min)", 69, 11.6, 90); listHead.Fixed = true;
            for (int j = 0; j < N; j++) { times[j] = plane.Name("", 57.5 + 7.5 * (j % 4), 10.2 - 2 * (j / 4), 90); times[j].Fixed = true; times[j].Pixels = 14; }
            Button("back", "Back to the survey", () => { asked = false; Clue(); }, true).Visible = () => asked;
            Formula = () => asked ? "Each bar shows the frequency of its class" : $"`n = {f.Sum(s => (int)s.Value)}` of {N} times sorted";
            Read("Modal class", () => { var h = Heights(); int max = h.Max(); return max == 0 || h.Count(v => v == max) > 1 ? "?" : $"`{Class(Array.IndexOf(h, max))}`"; });
            Table.Columns = new[] { new Column("Survey", "", 0) }.Concat(Enumerable.Range(0, K).Select(i => new Column($"`{Class(i)}`", "", 0))).Concat(new[] { new Column("Modal class") }).ToArray(); Table.Needed = 3; Table.MaxRows = 3;
            Clue(); Ask();
        }

        Set Now => sets[Math.Min(round, 2)];
        int[] Heights() => asked ? shown : f.Select(s => (int)s.Value).ToArray();
        void Moved() { if (!asked && round <= 2) Clue(); }
        void Clue() => Message = round > 2 ? "All three surveys are recorded. Then answer the questions." : $"Survey {round + 1} of 3: count the times in each class, and make each bar as high as its count. Then record it.";

        protected override Cell[] Measure()
        {
            if (asked) { Message = "Go back to the survey first."; return null; }
            if (round > 2) { Clue(); return null; }
            var h = Heights();
            for (int i = 0; i < K; i++) if (h[i] != Now.F[i]) { lit = i; Message = $"Count the times in the class `{Class(i)}` again. They light up now. The bar has {(h[i] > Now.F[i] ? "too many" : "too few")}."; return null; }
            int mode = Array.IndexOf(Now.F, Now.F.Max()); var row = new Cell[] { round + 1 }.Concat(Now.F.Select(v => (Cell)(double)v)).Concat(new Cell[] { Class(mode).Replace("<=", "≤") }).ToArray();
            round++; foreach (var s in f) s.Value = 0; lit = -1; Clue(); Message = "Recorded. " + Message; return row;
        }

        protected override void Tick(double dt)
        {
            plane.Fill(66, 64); var h = Heights();
            for (int i = 0; i < K; i++)
            {
                double x0 = Width * i, x1 = x0 + Width; bars[i].To((x0, 0), (x1, 0), (x1, h[i]), (x0, h[i])); bars[i].Closed = true; counts[i].To(x0 + 5, h[i] + 0.55); counts[i].Text = h[i] == 0 ? "" : h[i].ToString();
                plane.Put(grips[i], x0 + 5, h[i]);
            }
            bool list = !asked && round <= 2; listHead.Visible = list;
            for (int j = 0; j < N; j++)
            {
                int t = Now.Times[j], c = (int)(t / Width); times[j].Visible = list; times[j].Text = t.ToString();
                times[j].Colour = lit == c ? Inks[c] : "334155"; times[j].Pixels = lit == c ? 15 : 14;
            }
        }

        // ---- the questions
        Action Look(string say, int[] freq) => () => { asked = true; shown = freq.ToArray(); Message = say; };
        static string Table10(int[] freq) => string.Join(", ", freq.Select((v, i) => $"`{Class(i)}`: {v}"));
        static string Stems(int[] sorted) => string.Join(", ", sorted.GroupBy(v => v / 10).Select(g => $"`{g.Key} | {string.Join(" ", g.Select(v => v % 10))}`"));

        void Ask()
        {
            // 1. the estimated mean of grouped data
            int[] f1; int n1; double mean, ends;
            do { f1 = Spread(30 + Random.Next(11)); n1 = f1.Sum(); mean = f1.Select((v, i) => v * (Width * i + 5)).Sum() / n1; ends = f1.Select((v, i) => v * Width * i).Sum() / n1; } while (Fixed(mean, 1) == Fixed(n1 / (double)K, 1));
            string given = $"The times of {n1} learners are grouped: {Table10(f1)}.";
            Questions.Add(new Question
            {
                Concept = "The estimated mean of grouped data", Marks = 3, Level = 2, Unit = "min", Ask = given + " Calculate the estimated mean time. Give ONE decimal.", Reply = Reply.Rounded(mean, 1),
                Slips = { new Slip { Code = "start-of-class", Typed = () => Fixed(ends, 1), Help = "You used the start of each class. Use the midpoint, such as 15 for `10 <= t < 20`." }, new Slip { Code = "mean-of-frequencies", Typed = () => Fixed(n1 / (double)K, 1), Help = "That is the mean of the frequencies. Multiply each frequency by the midpoint of its class first." } },
                Working = () => new[] { $"Midpoints: 5, 15, 25, 35, 45", $"`sum (f * x) = {Num(mean * n1)}`", $"`bar(x) = {Num(mean * n1)}/{n1} = {Fixed(mean, 1)}` min" },
                Show = Look("These are the bars of the question. The middle of each bar is the midpoint of its class.", f1)
            });

            // 2. the modal class
            int mode = Array.IndexOf(f1, f1.Max()); var others = Enumerable.Range(0, K).Where(i => i != mode).OrderBy(_ => Random.Next()).Take(3).ToList();
            Questions.Add(new Question
            {
                Concept = "The modal class", Marks = 1, Level = 1, Ask = "Write down the modal class of the times in question 1.",
                Options = new[] { $"`{Class(mode)}`" }.Concat(others.Select(i => $"`{Class(i)}`")).ToArray(),
                Slips = { new Slip { Option = 1, Code = "not-the-largest", Help = "The modal class is the class with the largest frequency." } },
                Why = $"The class `{Class(mode)}` has the largest frequency, {f1[mode]}.", Show = Look("Which bar is the highest?", f1)
            });

            // 3. the class of the median
            int[] f3; int n3, at3;
            do { f3 = Spread(25 + Random.Next(14)); n3 = f3.Sum(); at3 = ClassOf(f3, (n3 + 1) / 2.0); } while (ClassOf(f3, n3 / 2.0) != ClassOf(f3, n3 / 2.0 + 1) || at3 == Array.IndexOf(f3, f3.Max()));
            var others3 = Enumerable.Range(0, K).Where(i => i != at3).OrderBy(i => i == Array.IndexOf(f3, f3.Max()) ? 0 : 1).ThenBy(_ => Random.Next()).Take(3).ToList();
            Questions.Add(new Question
            {
                Concept = "The class of the median", Marks = 2, Level = 2, Ask = $"The times of {n3} other learners are grouped: {Table10(f3)}. In which class does the median lie?",
                Options = new[] { $"`{Class(at3)}`" }.Concat(others3.Select(i => $"`{Class(i)}`")).ToArray(),
                Slips = { new Slip { Option = 1, Code = "modal-class", Help = "That is the modal class. The median is the middle time when all the times are in order." } },
                Why = $"The median is time number {Num((n3 + 1) / 2.0)}. Add the frequencies from the first class: {string.Join(", ", Enumerable.Range(1, K).Select(k => f3.Take(k).Sum()))}. So it lies in `{Class(at3)}`.",
                Show = Look("Count the learners from the left, bar by bar, until you reach the middle one.", f3)
            });

            // 4 and 5. a stem-and-leaf diagram
            int n4 = 15 + Random.Next(2); int[] marks; double med4, mean4;
            do { marks = Enumerable.Range(0, n4).Select(_ => 31 + Random.Next(65)).OrderBy(v => v).ToArray(); med4 = StatisticsTool.Median(marks.Select(v => (double)v)); mean4 = Math.Round(marks.Average(), 1); }
            while (marks.Last() % 10 == marks.First() % 10 || mean4 == med4 || marks.Last() / 10 == marks.First() / 10);
            string leaf = $"The marks of {n4} learners in a test are in this stem-and-leaf diagram: {Stems(marks)}, where `{marks[0] / 10} | {marks[0] % 10}` means {marks[0]}.";
            Questions.Add(new Question
            {
                Concept = "The median from a stem-and-leaf diagram", Marks = 2, Level = 1, Ask = leaf + " Determine the median mark.", Reply = Reply.Exact(Num(med4)).With(","),
                Slips = { new Slip { Code = "mean-instead", Typed = () => Num(mean4), Help = $"That is the mean. The median is the mark in the middle: count the leaves to position {Num((n4 + 1) / 2.0)}." } },
                Working = () => new[] { $"`n = {n4}`, so the median is in position `({n4} + 1)/2 = {Num((n4 + 1) / 2.0)}`", $"Median `= {Num(med4)}`" }
            });
            Questions.Add(new Question
            {
                Concept = "The range from a stem-and-leaf diagram", Marks = 1, Level = 1, Ask = "Calculate the range of the marks in question 4.", Reply = Reply.Exact((marks.Last() - marks.First()).ToString()),
                Slips = { new Slip { Code = "range-of-stems", Typed = () => (10 * (marks.Last() / 10 - marks.First() / 10)).ToString(), Help = $"Use the whole marks: the largest is {marks.Last()} and the smallest is {marks.First()}." } },
                Working = () => new[] { $"Range `= {marks.Last()} - {marks.First()} = {marks.Last() - marks.First()}`" }
            });

            // 6. the interquartile range
            int n6 = 11 + Random.Next(2); var x6 = Enumerable.Range(0, n6).Select(_ => (double)(2 + Random.Next(29))).ToArray(); var five = StatisticsTool.Five(x6); while (five[3] - five[1] == five[4] - five[0]) { x6 = Enumerable.Range(0, n6).Select(_ => (double)(2 + Random.Next(29))).ToArray(); five = StatisticsTool.Five(x6); }
            Questions.Add(new Question
            {
                Concept = "The interquartile range", Marks = 3, Level = 2, Ask = $"The number of books that {n6} learners read in a year: {StatisticsTool.List(x6)}. Calculate the interquartile range.", Reply = Reply.Exact(Num(five[3] - five[1])).With(","),
                Slips = { new Slip { Code = "range-instead", Typed = () => Num(five[4] - five[0]), Help = "That is the range. The interquartile range is `Q_3 - Q_1`." } },
                Working = () => new[] { $"In order: {StatisticsTool.List(x6.OrderBy(v => v))}", $"`Q_1 = {Num(five[1])}` and `Q_3 = {Num(five[3])}`", $"IQR `= {Num(five[3])} - {Num(five[1])} = {Num(five[3] - five[1])}`" }
            });

            // 7. a missing value from the mean
            int n7 = 5 + Random.Next(3); var x7 = Enumerable.Range(0, n7 - 1).Select(_ => 20 + Random.Next(40)).ToList(); int miss = 20 + Random.Next(40); double m7 = (x7.Sum() + miss) / (double)n7;
            while (m7 != Math.Round(m7, 1)) { miss++; m7 = (x7.Sum() + miss) / (double)n7; }
            Questions.Add(new Question
            {
                Concept = "A missing value from the mean", Marks = 3, Level = 2, Ask = $"The mean of the {n7} numbers {string.Join("; ", x7)} and `x` is {Num(m7)}. Calculate `x`.", Reply = Reply.Exact(miss.ToString()),
                Slips = { new Slip { Code = "divided-by-one-less", Typed = () => Num(m7 * (n7 - 1) - x7.Sum()), Help = $"There are {n7} numbers, with `x`. Their sum is `{n7} * {Num(m7)}`." } },
                Working = () => new[] { $"`({string.Join(" + ", x7)} + x)/{n7} = {Num(m7)}`", $"`{x7.Sum()} + x = {Num(m7 * n7)}`", $"`x = {miss}`" }
            });
        }

        /// <summary>The class of the value in a position, counted from 1.</summary>
        static int ClassOf(int[] freq, double position) { int sum = 0; for (int i = 0; i < freq.Length; i++) { sum += freq[i]; if (position <= sum) return i; } return freq.Length - 1; }
    }
}
