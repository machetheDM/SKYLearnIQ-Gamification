using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// The masses of 80 avocados as an ogive. Behind each class stands a stack of trays with all the avocados that are lighter than the end of the
    /// class, on the scale of the vertical axis, so the curve passes over the right corner of each stack. The platform is the line where the frequency is 0.
    /// </summary>
    public class AvocadoOgive : MathsProblem
    {
        const int K = 6, First = 160, Width = 40, N = 80, Tray = 5; const double UX = 0.07, UY = 0.175; const string CurveInk = "BE123C", CountInk = "B45309", MassInk = "1D4ED8", Plain = "C8B48A", Own = "65A30D";
        int[] f, c; StatisticsOgive curve; double q1, m, q3, mean; int top, lowMass, highMass, extra, more; double newMean; bool right;           // extra is the class of the k = more extra avocados
        Plane plane; Curve graph; readonly Spot[] dots = new Spot[K + 1]; readonly Shape[] stacks = new Shape[K], owns = new Shape[K]; Outline across, up, box; Name nameAcross; Handle gripCount, gripMass; LabSlider count, mass; bool own, alone, showCount = true, showMass; double? to;
        Question total, table, median, range;

        public override string Id => "exam-statistics-ogive";
        public override string Title => "Avocados in trays";
        public override string Topic => MathsTopic.Statistics;
        public override string Aim => "Read an ogive: get the frequency table back from it, estimate the median, the quartiles and a percentage, and work with the estimated mean.";
        public override string[] Problem => new[]
        {
            "A packhouse near Tzaneen weighs all the avocados from one tree. The mass of an avocado is `x` grams.",
            $"The cumulative frequency graph (ogive) shows the results. The classes are `{Class(0)}`, `{Class(1)}`, and so on. The last class ends at {Edge(K)} g.",
            $"In the scene, a stack of trays stands behind each class. It holds ALL the avocados that are lighter than the end of the class. There are {Tray} avocados on each tray."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 2", "NSC November 2024 P2, question 2", "NSC November 2023 P2, question 2" };
        public override string Model => "Each stack shows the trays of the stacks before it once more, so there are more trays in the scene than in the packhouse. The graph doesn't tell us the exact mass of each avocado. So the median, the quartiles and the mean are estimates.";
        public override string[] DataSheet => new[] { "Estimated mean: `bar(x) = (sum (f * x))/n`, where `x` is the middle of a class" };

        static int Edge(int i) => First + Width * i; static int Middle(int i) => Edge(i) + Width / 2; static string Class(int i) => $"{Edge(i)} <= x < {Edge(i + 1)}";
        static double Even(double[] x, double n) { int i = 0; while (i < K - 1 && x[i] < n) n -= x[i++]; return Edge(i) + Width * n / x[i]; }

        protected override void Build()
        {
            for (; ; )
            {
                f = Enumerable.Range(0, K).Select(_ => Tray * Random.Next(1, 6)).ToArray(); if (f.Sum() != N) continue; top = Array.IndexOf(f, f.Max()); if (f.Count(v => v == f.Max()) > 1 || top == 0 || top == K - 1) continue;
                if (Enumerable.Range(1, K - 1).Any(i => i <= top ? f[i] < f[i - 1] : f[i] > f[i - 1])) continue;                                            // one hill
                c = Enumerable.Range(1, K).Select(i => f.Take(i).Sum()).ToArray(); curve = new StatisticsOgive(First, Width, f); q1 = curve.When(20); m = curve.When(40); q3 = curve.When(60); mean = Enumerable.Range(0, K).Sum(i => f[i] * Middle(i)) / (double)N;
                right = mean > m; double side = right ? 1 : -1; if (side * (mean - m) < 5 || side * (q3 - m - (m - q1)) < 8 || right != top <= 2 || side * Enumerable.Range(0, K).Sum(i => f[i] * Math.Pow((Middle(i) - mean) / Width, 3)) < 0.1 * N) continue;                 // clearly skewed, by every sign that learners use
                var x = f.Select(v => (double)v).ToArray(); if (new[] { (20.0, q1), (40.0, m), (60.0, q3) }.Any(q => Math.Abs(Even(x, q.Item1) - q.Item2) > 5) || Math.Abs(Even(x, 60) - Even(x, 20) - q3 + q1) > 8 || c.Contains(40)) continue; break;
            }
            int lowClass = 1, highClass = 3 + Random.Next(2); lowMass = Middle(lowClass); highMass = Middle(highClass);
            var open = (from i in Enumerable.Range(0, K) from k in Enumerable.Range(6, 45) let g = (N * mean + k * Middle(i)) / (N + k) where Math.Abs(Middle(i) - mean) > 35 && Math.Abs(g * 10 - Math.Round(g * 10)) < 1e-9 select (i, k, g)).ToArray(); (extra, more, newMean) = open[Random.Next(open.Length)];

            Scene.Room = "StatisticsExamPackhouse"; plane = new Plane(Scene, 120, 420, 0, 85, UX, UY, new V3(-270 * UX, 6, 0)) { StepX = 20, StepY = 10, BoardAlpha = 0, NameX = "`x` (g)", NameY = "number" };
            for (int i = 0; i < K; i++) { stacks[i] = Scene.Shape(Plain); owns[i] = Scene.Shape(Plain); }
            box = plane.Polygon(CountInk, "FBBF24"); box.Visible = false; graph = plane.Curve(CurveInk, curve.InBy); graph.From = First; graph.To = Edge(K); graph.Pixels = 4; for (int i = 0; i <= K; i++) dots[i] = plane.Spot(CurveInk, Edge(i), curve.Sum(i));
            across = plane.Line(CountInk); up = plane.Line(MassInk); across.Dashed = up.Dashed = true; across.Pixels = up.Pixels = 3; nameAcross = plane.Name("", 0, 0, 20, CountInk);
            count = Slider("count", "Orange line: start at the number", 0, N, 1, 10, "", () => { showCount = true; to = null; }); mass = Slider("mass", "Blue line: start at the mass", First, Edge(K), 5, First + Width, "g", () => { showMass = true; to = null; });
            gripCount = plane.Grip("gripCount", "start of the orange line", 120, 10, (_, y) => count.Set(Math.Round(y)), 0, CountInk); gripMass = plane.Grip("gripMass", "start of the blue line", First + Width, 0, (x, _) => mass.Set(Math.Round(x / 5) * 5), 0, MassInk);
            Ask(); ReadAfter(total, "Avocados", () => $"{N}"); ReadAfter(median, "Median", () => $"about {Num(m, 0)} g"); ReadAfter(range, "Quartiles", () => $"about {Num(q1, 0)} g and {Num(q3, 0)} g");
            Message = "Drag the orange grip up the axis. Its line goes across to the curve, and then down to a mass. The blue line goes the other way.";
        }

        protected override void Pose(double dt)
        {
            plane.StepX = Scene.ScreenHigh < 400 ? 40 : 20; StatisticsTool.Frame(Scene, -13, 11.4, 4.7, 6 + 85 * UY + 0.9, 0, 66, 16, 4, 4);
            bool alike = !(own && table.Closed), hill = alone && table.Closed;
            for (int i = 0; i < K; i++)
            {
                IEnumerable<(V3, V3)> Trays(int from, int until) { for (int n = from; n < until; n += Tray) yield return (new V3(plane.At(Edge(i), 0).X + 0.05, 6 + n * UY + 0.07, 0.4), new V3(plane.At(Edge(i + 1), 0).X - 0.05, 6 + (n + Tray) * UY - 0.05, 2.6)); }
                stacks[i].Visible = !hill && i > 0; if (stacks[i].Visible) stacks[i].Boxes(Trays(0, c[i] - f[i])); owns[i].Colour = alike ? Plain : i == top && hill ? "4D7C0F" : Own; owns[i].Boxes(hill ? Trays(0, f[i]) : Trays(c[i] - f[i], c[i]));
            }
            for (int i = 0; i <= K; i++) dots[i].Visible = dt == 0 || !hill; graph.Visible = !hill;
            across.Visible = gripCount.Visible = showCount && !hill; up.Visible = gripMass.Visible = showMass && !hill; double at = curve.When(count.Value), high = curve.InBy(mass.Value);
            across.To((120, count.Value), (at, count.Value), (at, 0)); up.To((mass.Value, 0), (mass.Value, high), (120, high)); plane.Put(gripCount, 120, count.Value); plane.Put(gripMass, mass.Value, 0);
            nameAcross.Visible = across.Visible && median.Closed && range.Closed; nameAcross.Text = $"{Num(at, 0)} g"; nameAcross.To(at, count.Value * 0.35);
            box.Visible = to is double && !hill; if (to is double end) box.To((lowMass, 0), (lowMass, curve.InBy(lowMass)), (120, curve.InBy(lowMass)), (120, curve.InBy(end)), (end, curve.InBy(end)), (end, 0));
        }

        Action Look(string say, double n = -1, double g = -1, bool colours = false, bool hill = false, double? until = null) => () => { showCount = n >= 0; if (showCount) count.Value = n; showMass = g >= 0; if (showMass) mass.Value = g; own = colours; alone = hill; to = until; Message = say; };

        void Ask()
        {
            string G(double v) => Num(v, 0); double percent = 100.0 * Between / N;
            Questions.Add(total = new Question
            {
                Number = "1.1", Concept = "Total from an ogive", Marks = 1, Level = 1, Ask = "How many avocados were weighed?", Reply = Reply.Exact($"{N}"), Slips = { new Slip { Code = "largest-mass", Typed = () => $"{Edge(K)}", Help = "That is a mass. The number of avocados is on the vertical axis." } },
                Working = () => new[] { $"The curve ends at a cumulative frequency of {N}." }, Show = Look("The last stack holds every avocado. How high does the curve go?")
            });
            Gap Of(int i) { var wrong = new[] { c[i], f[i] + Tray, f[i] - Tray, f[i] + 2 * Tray, c[i] - Tray, f[i] + 3 * Tray }.Where(v => v > 0 && v != f[i]).Distinct().Take(3).Select(v => $"{v}"); return new Gap(new[] { $"{f[i]}" }.Concat(wrong).ToArray()) { Help = $"How many are lighter than {Edge(i + 1)} g? And how many of them are lighter than {Edge(i)} g?" }; }
            Questions.Add(table = new Question
            {
                Number = "1.2", Concept = "Frequencies from an ogive", Marks = 3, Level = 2, Ask = "Use the ogive to complete the frequency table.",
                Gaps = new Gaps { Heads = new[] { "Mass (g)", "Number of avocados" }, Rows = Enumerable.Range(0, K).Select(i => $"`{Class(i)}` | {(i == 0 || i == K - 1 ? f[i].ToString() : $"[{i - 1}]")}").ToArray(), All = Enumerable.Range(1, K - 2).Select(Of).ToArray() },
                Why = $"The cumulative frequencies are {string.Join(" ; ", c)}. Subtract the one before from each: {string.Join(" ; ", Enumerable.Range(1, K - 1).Select(i => $"`{c[i]} - {c[i - 1]} = {f[i]}`"))}.",
                Show = Look("Compare a stack with the stack on its left. How many trays are new?"), Prove = Look("The new trays of each class are green. The other trays were in the stack before.", colours: true)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Modal class", Marks = 1, Level = 1, Ask = "Write down the modal class.", Reply = Reply.Interval(Class(top)),
                Slips = { new Slip { Code = "last-class", Typed = () => Class(K - 1), Help = "The CUMULATIVE frequency is largest there. In which class are the most avocados?" } }, Working = () => new[] { $"The largest frequency is {f[top]}.", $"Modal class: `{Class(top)}`" },
                Show = Look("In which class does the curve rise the most?"), Prove = Look("Now each stack has only the avocados of its own class. The highest stack is the modal class.", colours: true, hill: true)
            });
            Questions.Add(median = new Question
            {
                Number = "1.4", Concept = "Median from an ogive", Marks = 2, Level = 2, Unit = "g", Uses = new[] { "count" }, Ask = "Use the ogive to estimate the median mass.", Reply = StatisticsTool.About(m, 8, 0),
                Slips = new List<Slip> { new Slip { Code = "read-the-number", Typed = () => $"{N / 2}", Help = $"{N / 2} is the place of the median on the vertical axis. Go across to the curve, and then down to the mass." }, new Slip { Code = "middle-of-axis", Typed = () => $"{(First + Edge(K)) / 2}", Help = "That is the middle of the horizontal axis. The median has half of the AVOCADOS below it." } }.Where(s => s.Code != "middle-of-axis" || Math.Abs(280 - m) > 17).ToList(),
                Working = () => new[] { $"Half of {N} is {N / 2}.", $"From {N / 2} on the vertical axis, across to the curve and down: about {G(m)} g. Answers from {G(Math.Ceiling(m - 8))} to {G(Math.Floor(m + 8))} are accepted." },
                Show = Look("The median has half of the avocados below it. At which number must the orange line start?", 10), Prove = Look($"Start at {N / 2}. The line comes down at about {G(m)} g.", N / 2.0)
            });
            Questions.Add(range = new Question
            {
                Number = "1.5", Concept = "Interquartile range from an ogive", Marks = 3, Level = 2, Unit = "g", Uses = new[] { "count" }, Ask = "Use the ogive to estimate the interquartile range of the masses.", Reply = StatisticsTool.About(q3 - q1, 12, 0),
                Slips = new List<Slip> { new Slip { Code = "subtracted-numbers", Typed = () => $"{N / 2}", Help = "You subtracted numbers of avocados. First read the MASS at each quartile, and then subtract the masses." }, new Slip { Code = "half-of-range", Typed = () => $"{(Edge(K) - First) / 2}", Help = "Half of the avocados don't take up half of the axis. Read both quartiles from the curve." } }.Where(s => s.Code != "half-of-range" || Math.Abs(120 - q3 + q1) > 25).ToList(),
                Working = () => new[] { $"`1/4 * {N} = {N / 4}` and `3/4 * {N} = {3 * N / 4}`", $"`Q_1` is about {G(q1)} g and `Q_3` is about {G(q3)} g.", $"`IQR = {G(q3)} - {G(q1)} = {G(Math.Round(q3) - Math.Round(q1))}` g. Answers up to 12 g away are accepted." },
                Show = Look("Which part of the avocados lies below each quartile? You need the orange line twice.", 10), Prove = Look($"This is the lower quartile. Move the orange line to {3 * N / 4} for the upper one.", N / 4.0)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Percentage between two values", Marks = 3, Level = 3, Unit = "%", Uses = new[] { "mass" }, Ask = $"A supermarket buys only the avocados with a mass from {lowMass} g to {highMass} g. Use the ogive to estimate what percentage of the avocados this is.", Reply = StatisticsTool.About(percent, 4, 1, "You are close. Read both numbers again, more carefully."),
                Slips = { new Slip { Code = "number-for-percentage", Typed = () => $"{Between}", Help = $"That is about the number of avocados. Write it as a percentage of {N}." }, new Slip { Code = "only-below", Typed = () => G(curve.InBy(highMass) * 100 / N), Help = $"This also counts the avocados that are lighter than {lowMass} g." } },
                Working = () => new[] { $"About {G(curve.InBy(highMass))} avocados are lighter than {highMass} g, and about {G(curve.InBy(lowMass))} are lighter than {lowMass} g.", $"`{G(curve.InBy(highMass))} - {G(curve.InBy(lowMass))} = {G(Between)}`", $"`{G(Between)}/{N} * 100 = {Num(100.0 * Between / N, 1)}`%. Answers up to 4 away from this are accepted." },
                Show = Look("The blue line shows how many avocados are lighter than a mass. Which two masses do you need?", g: First + Width), Prove = Look($"The yellow band on the vertical axis shows the avocados from {lowMass} g to {highMass} g.", g: lowMass, until: highMass)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Skewness from an ogive", Marks = 1, Level = 2, Ask = "Which words describe the distribution of the masses?", Options = right ? new[] { Right1, Left1, Both1, None1 } : new[] { Left1, Right1, Both1, None1 },
                Slips = { new Slip { Option = 1, Code = "skew-direction", Help = "Data is skewed to the side of the longer tail." }, new Slip { Option = 2, Code = "skew-symmetrical", Help = "Compare the distances from the median to the two quartiles." }, new Slip { Option = 3, Code = "ogive-always-rises", Help = "Every ogive rises. Look where it rises steeply, and where it rises slowly." } },
                Why = $"The distances from the median, {G(m)} g, to the quartiles are about {G(Math.Round(m) - Math.Round(q1))} g on the left and {G(Math.Round(q3) - Math.Round(m))} g on the right. The {(right ? "right" : "left")} side is longer.",
                Show = () => Look(table.Closed ? "Each stack now has only the avocados of its own class. Which side has the longer tail?" : "Answer question 1.2 first. Then look at the frequencies: on which side of the highest one is the longer tail?", colours: true, hill: true)()
            });
            string sum = string.Join(" + ", Enumerable.Range(0, K).Select(i => $"{f[i]}({Middle(i)})")); double S = N * mean, x = Middle(extra), wrongEnd = (Enumerable.Range(0, K).Sum(i => f[i] * Edge(i + 1)) - N * newMean) / (newMean - Edge(extra + 1));
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Unknown frequency from an estimated mean", Marks = 4, Level = 4, Ask = $"The packhouse finds another `k` avocados from this tree. All of them are in the class `{Class(extra)}`. With these avocados, the estimated mean mass is {Num(newMean, 1)} g. Calculate `k`.", Reply = Reply.Exact($"{more}"),
                Slips = { new Slip { Code = "ends-for-midpoints", Typed = () => Num(wrongEnd, 2), Help = "You used the end of each class. Use the MIDDLE of each class." }, new Slip { Code = "total-not-changed", Typed = () => Num((N * newMean - S) / x, 2), Help = $"There are more than {N} avocados now. By which number must you divide?" }, new Slip { Code = "answered-new-total", Typed = () => $"{N + more}", Help = "That is the number of all the avocados. How many were added?" } },
                Working = () => new[] { $"`sum (f * x) = {sum} = {Num(S)}`", $"`({Num(S)} + {Num(x)}k)/({N} + k) = {Num(newMean, 1)}`", $"`{Num(S)} + {Num(x)}k = {Num(N * newMean, 1)} + {Num(newMean, 1)}k`", $"`{Num(x - newMean, 1)}k = {Num(N * newMean - S, 1)}`, so `k = {more}`" },
                Show = Look($"Each avocado counts as the middle of its class. The `k` new ones make {(extra == K - 1 ? "only the last stack" : "this stack and all the stacks after it")} higher. What is the total number of avocados now?")
            });
        }
        int Between => (int)(Math.Round(curve.InBy(highMass)) - Math.Round(curve.InBy(lowMass)));
        const string Right1 = "Skewed to the right: the tail on the side of the heavy avocados is longer", Left1 = "Skewed to the left: the tail on the side of the light avocados is longer", Both1 = "Symmetrical: both tails have the same length", None1 = "You can't say: every ogive goes up to the right, so it doesn't show the skewness";
    }
}
