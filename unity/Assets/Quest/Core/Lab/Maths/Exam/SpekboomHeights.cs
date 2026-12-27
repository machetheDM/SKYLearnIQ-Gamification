using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Twelve spekboom plants in pots, each as high as the vertical axis says. The learner moves a blue line to the mean and a green band to one or two
    /// standard deviations, and sees which plants end inside the band. 1 cm is 0,2 units, and the pots are 1,6 units apart.
    /// </summary>
    public class SpekboomHeights : MathsProblem
    {
        const int N = 12, More = 8, Most = N + More, Whorls = 7; const double UX = 1.6, UY = 0.2, Wide = 13, Top = 50; const string LineInk = "1D4ED8", BandInk = "047857", Inside = "059669", Outside = "DC2626", Dark = "0F172A";
        double[] list = new double[0], extra = new double[0]; double mean, sd, mean20, meanMore, meanNew; int growth, edge, percent, unknown;
        double[] shown = new double[0]; bool marked;              // the heights in the scene (not a number is an empty pot), and whether the tops are coloured
        Plane plane; readonly Prop[] plants = new Prop[Most]; readonly Spot[] tops = new Spot[Most]; Outline line, band; LabSlider at, reach; Handle grip; Question average, deviation, count;

        public override string Id => "exam-statistics-deviation";
        public override string Title => "Spekboom in a nursery";
        public override string Topic => MathsTopic.Statistics;
        public override string Aim => "Work with the mean and the standard deviation of twelve plants, and see what happens to them when the plants grow or when plants are added.";
        public override string[] Problem => new[]
        {
            "Learners in Graaff-Reinet grow spekboom plants in pots. They measure the height of each plant.",
            $"The heights of the {N} plants, in cm, are: {StatisticsTool.List(list)}.",
            "In the scene, each plant is as high as the vertical axis says. You can move the blue line up and down, and make the green band around it wider."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 1", "NSC November 2021 P2, question 1", "NSC May/June 2021 P2, question 1" };
        public override string Model => "The plants have the right heights, but their leaves are all alike. Real plants don't all grow by the same percentage. The numbers on the pots are only their places in the list.";
        public override string[] DataSheet => new[] { "`bar(x) = (sum x)/n`", "`sigma^2 = (sum (x - bar(x))^2)/n`" };

        static bool Whole(double v) => Math.Abs(v - Math.Round(v)) < 1e-9; static int Near(double[] x, double m, double d) => x.Count(v => Math.Abs(v - m) < d);
        protected override void Build()
        {
            for (; ; )
            {
                list = Enumerable.Range(0, N).Select(_ => 12.0 + Random.Next(25)).ToArray(); mean = list.Average(); sd = StatisticsTool.Sd(list); int one = Near(list, mean, sd), two = Near(list, mean, 2 * sd);
                if (!Whole(mean * 2) || sd < 4.5 || sd > 7.2 || one < 7 || one > 9 || two != N - 1 || list.Any(v => Math.Abs(Math.Abs(v - mean) - sd) < 0.3 || Math.Abs(Math.Abs(v - mean) - 2 * sd) < 0.3) || list.GroupBy(v => v).Any(g => g.Count() > 2) || mean == StatisticsTool.Median(list) || Near(list, mean, StatisticsTool.SampleSd(list)) != one) continue;
                growth = new[] { 10, 20, 25 }[Random.Next(3)];
                // Two groups of plants grow by different percentages, and the new mean has at most two decimals.
                edge = 20 + Random.Next(6); double low = list.Where(v => v < edge).Sum(), high = list.Sum() - low; int few = list.Count(v => v < edge); if (few < 4 || few > 7) continue;
                var fits = (from p in new[] { 30, 35, 40, 45 } from k in Enumerable.Range(8, 18) let sum = low * (100 + p) + high * (100 + k) where sum % N == 0 && k % 5 != 0 select (p, k, sum / 100 / N)).ToArray(); if (fits.Length == 0) continue; (percent, unknown, meanNew) = fits[Random.Next(fits.Length)];
                // Eight plants more, with another mean.
                extra = Enumerable.Range(0, More).Select(_ => 12.0 + Random.Next(28)).ToArray(); meanMore = extra.Average(); mean20 = (list.Sum() + extra.Sum()) / Most; if (!Whole(meanMore * 2) || Math.Abs(meanMore - mean) < 3 || Whole(mean20 * 2)) continue; break;
            }
            shown = list; Scene.Room = "StatisticsExamNursery"; plane = new Plane(Scene, 0, Wide, 0, Top, UX, UY, new V3(-Wide / 2 * UX, 8.6, 0)) { StepX = 1, StepY = 10, BoardAlpha = 0, NameX = "", NameY = "height (cm)" };
            band = plane.Polygon(BandInk, "34D399"); band.Pixels = 2; band.Alpha = 0.28; line = plane.Line(LineInk); line.Pixels = 4;
            for (int i = 0; i < Most; i++) { plants[i] = Scene.Add("StatisticsExamSpekboom"); tops[i] = plane.Spot(Dark, 0, 0); tops[i].Pixels = 4.5; }
            at = Slider("line", "Height of the blue line", 0, Top, 0.1, 10, "cm"); at.Format = v => $"{Num(v, 2)} cm"; reach = Slider("band", "The band reaches this far to each side", 0, 20, 0.1, 0, "cm"); reach.Format = v => $"{Num(v, 2)} cm";
            grip = plane.Grip("grip", "height of the blue line", Wide, 10, (_, y) => at.Set(Math.Round(y * 10) / 10), 0, LineInk);
            Ask(); Read("Blue line", () => $"{Num(at.Value, 2)}{(reach.Value < 0.05 ? "" : $" ± {Num(reach.Value, 2)}")} cm"); ReadAfter(average, "Mean", () => $"{Num(mean)} cm"); ReadAfter(deviation, "`sigma`", () => $"{Fixed(sd, 2)} cm");
            Formula = () => count.Closed ? $"`(bar(x) - sigma ; bar(x) + sigma) = ({Fixed(mean - sd, 2)} ; {Fixed(mean + sd, 2)})`" : "`bar(x) = (sum x)/n`"; Message = "Each black dot is the top of a plant. Drag the blue line up and down. Where is it in the middle of the dots?";
        }

        protected override void Pose(double dt)
        {
            StatisticsTool.Frame(Scene, -11.7, 10.8, 7, 8.6 + Top * UY + 0.3, 0, 64, 58, 4, 4);
            // More than twelve pots stand closer together, and then their numbers go away.
            int n = shown.Length; plane.StepX = n > N ? 100 : 1; double gap = n > N ? Wide / (n + 1) : 1; double low = at.Value - reach.Value, high = at.Value + reach.Value;
            for (int i = 0; i < Most; i++)
            {
                bool pot = i < n, plant = pot && !double.IsNaN(shown[i]); var p = plants[i]; p.Visible = pot; tops[i].Visible = dt == 0 || plant; if (!pot) continue; double x = gap * (i + 1), h = plant ? shown[i] * UY : 0; var o = plane.At(x, 0); p.At = new V3(o.X, o.Y, 0.75); p.Scale = 1;
                p["Stem"].Visible = plant; p["Stem"].Scale = new V3(1, Math.Max(0.01, h - 0.1), 1); for (int k = 0; k < Whorls; k++) { double y = h - k * 0.95 - (k > 0 ? 0.1 : 0); p["Leaves" + k].Visible = plant && y > 0.3; p["Leaves" + k].Move = new V3(0, y, 0); }
                if (plant) { tops[i].To(x, shown[i]); tops[i].Colour = !marked || reach.Value < 0.05 ? Dark : shown[i] > low && shown[i] < high ? Inside : Outside; }
            }
            line.To((0, at.Value), (Wide, at.Value)); plane.Put(grip, Wide, at.Value); band.Visible = dt == 0 || reach.Value >= 0.05; double u = Math.Max(0, low), v = Math.Min(Top, high); band.To((0, u), (Wide, u), (Wide, v), (0, v));
        }

        /// <summary>Puts plants in the scene. The line and the band stay where the learner left them, unless they are given.</summary>
        Action Look(string say, Func<double[]> plants = null, double level = -1, double far = -1, bool colours = false) => () => { shown = plants?.Invoke() ?? list; if (level >= 0) at.Value = level; if (far >= 0) reach.Value = far; marked = colours; Message = say; };

        double MyMean => average.Missed && !double.IsNaN(average.TypedValue) ? average.TypedValue : mean; double MySd => deviation.Missed && !double.IsNaN(deviation.TypedValue) ? deviation.TypedValue : sd; bool Own => average.Missed || deviation.Missed;

        void Ask()
        {
            int one = Near(list, mean, sd), two = Near(list, mean, 2 * sd); double sum = list.Sum(), share = 100.0 * two / N, low = list.Where(v => v < edge).Sum(), high = sum - low, grown = 1 + growth / 100.0; string M = Num(mean), S = Fixed(sd, 2);
            double[] Fed() => list.Select(v => v * (1 + (v < edge ? percent : unknown) / 100.0)).ToArray();
            Reply Bigger(double s) => StatisticsTool.About(s * grown, 0.011, 2, "You are close. Round only at the end.", "a number");
            Questions.Add(average = new Question
            {
                Number = "1.1", Concept = "Mean of a list", Marks = 2, Level = 1, Unit = "cm", Ask = "Calculate the mean height of the plants.", Reply = Reply.Exact(M),
                Slips = { new Slip { Code = "median-for-mean", Typed = () => Num(StatisticsTool.Median(list)), Help = "That is the median. For the mean, add all the heights and divide by how many there are." }, new Slip { Code = "gave-the-sum", Typed = () => Num(sum), Help = $"That is the sum of the heights. Now divide it by {N}." } },
                Working = () => new[] { $"`bar(x) = {Num(sum)}/{N}`", $"`bar(x) = {M}` cm" },
                Show = Look("The blue line is at the mean when the dots above it and below it balance: their distances to the line add up to the same."), Prove = Look($"The blue line is at the mean, {M} cm.", level: mean, far: 0)
            });
            Questions.Add(deviation = new Question
            {
                Number = "1.2", Concept = "Standard deviation of a list", Marks = 1, Level = 1, Unit = "cm", Ask = "Write down the standard deviation of the heights. Round to TWO decimal places.", Reply = Reply.Rounded(sd, 2),
                Slips = { new Slip { Code = "sample-sd", Typed = () => Fixed(StatisticsTool.SampleSd(list), 2), Help = "You read `s`, which divides by `n - 1`. In the exam, use `sigma`." }, new Slip { Code = "variance", Typed = () => Fixed(sd * sd, 2), Help = "That is the variance `sigma^2`. Take its square root." } },
                Working = () => new[] { $"Statistics mode for one variable: type the {N} heights. `sigma = {S}` cm" },
                Prove = Look("The green band reaches one standard deviation above the mean and one below it.", level: mean, far: sd)
            });
            Questions.Add(count = new Question
            {
                Number = "1.3", Concept = "Within one standard deviation", Marks = 2, Level = 2, Uses = new[] { "line", "band" }, Unit = "plants", Ask = "How many plants have a height within ONE standard deviation of the mean?", Reply = Reply.Exact($"{one}"),
                Slips = { new Slip { Code = "counted-outside", Typed = () => $"{N - one}", Help = "You counted the plants outside. Count the heights between `bar(x) - sigma` and `bar(x) + sigma`." } },
                Follow = () => Own ? Reply.Exact($"{Near(list, MyMean, MySd)}") : null,
                Working = () => new[] { $"`(bar(x) - sigma ; bar(x) + sigma) = ({M} - {S} ; {M} + {S}) = ({Fixed(mean - sd, 2)} ; {Fixed(mean + sd, 2)})`", $"Between them lie {StatisticsTool.List(list.Where(v => Math.Abs(v - mean) < sd).OrderBy(v => v))}: {one} plants." },
                Show = Look("Move the blue line to your mean, and make the band as wide as your standard deviation. Which dots are inside it?"), Prove = Look($"The {one} green dots are inside the band, and the red ones are outside.", level: mean, far: sd, colours: true)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Percentage within two standard deviations", Marks = 3, Level = 2, Uses = new[] { "line", "band" }, Unit = "%", Ask = "What percentage of the plants have a height within TWO standard deviations of the mean? Give ONE decimal place.", Reply = Reply.Rounded(share, 1),
                Slips = { new Slip { Code = "within-one", Typed = () => Fixed(100.0 * one / N, 1), Help = "That is the percentage within ONE standard deviation. Go `2 sigma` to each side." }, new Slip { Code = "number-for-percentage", Typed = () => $"{two}", Help = $"That is the number of plants. Write it as a percentage of {N}." }, new Slip { Code = "percentage-outside", Typed = () => Fixed(100 - share, 1), Help = "That is the percentage outside." } },
                Follow = () => Own ? Reply.Rounded(100.0 * Near(list, MyMean, 2 * MySd) / N, 1) : null,
                Working = () => new[] { $"`(bar(x) - 2 sigma ; bar(x) + 2 sigma) = ({M} - 2({S}) ; {M} + 2({S})) = ({Fixed(mean - 2 * sd, 2)} ; {Fixed(mean + 2 * sd, 2)})`", $"Only {Num(list.Single(v => Math.Abs(v - mean) > 2 * sd))} cm is outside, so {two} plants are inside.", $"`{two}/{N} * 100 = {Fixed(share, 1)}`%" },
                Show = Look("Now the band must reach two standard deviations to each side. How far is that?"), Prove = Look($"The band is twice as wide now. {two} of the {N} dots are inside it.", level: mean, far: 2 * sd, colours: true)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Every value is multiplied", Marks = 2, Level = 3, Unit = "cm", Ask = $"Later, EVERY plant is {growth}% taller than the height in the list. Calculate the new standard deviation, to TWO decimal places.", Reply = Bigger(sd),
                Slips = { new Slip { Code = "sd-stays", Typed = () => S, Help = $"The standard deviation stays the same when every plant grows by the same number of CENTIMETRES. Do a small and a tall plant grow equally much when both grow by {growth}%?" }, new Slip { Code = "added-the-percentage", Typed = () => Fixed(sd + growth, 2), Help = $"{growth} is a percentage. By which number do you multiply every height?" }, new Slip { Code = "only-the-increase", Typed = () => Fixed(sd * growth / 100, 2), Help = "That is how much larger it becomes. What is the new standard deviation?" }, new Slip { Code = "multiplied-twice", Typed = () => Fixed(sd * grown * grown, 2), Help = $"The variance is multiplied by `({Num(grown)})^2`. The standard deviation is its root." } },
                Follow = () => deviation.Missed && !double.IsNaN(deviation.TypedValue) ? Bigger(deviation.TypedValue) : null,
                Working = () => new[] { $"Every height is multiplied by {Num(grown)}. So the mean, and every distance to the mean, are multiplied by {Num(grown)} too.", $"New standard deviation: `{Num(grown)} * {Fixed(sd, 4)} = {Fixed(sd * grown, 2)}` cm", $"With the rounded `sigma = {S}` your answer can be 0,01 different. That is right too." },
                Show = Look("These are the first heights. The taller a plant is, the more centimetres it grows. Do the tops come closer together, or move apart?"), Prove = Look($"All the plants are {growth}% taller. The mean is {Num(mean * grown, 2)} cm now, and the band reaches {Fixed(sd * grown, 2)} cm to each side.", () => list.Select(v => v * grown).ToArray(), mean * grown, sd * grown)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Unknown percentage from a new mean", Marks = 4, Level = 4, Ask = $"Go back to the heights in the list. Suppose that the plants that are shorter than {edge} cm become {percent}% taller, and all the other plants become `k`% taller. The new mean height is {Num(meanNew, 2)} cm. Calculate `k`.", Reply = Reply.Exact($"{unknown}"),
                Slips = { new Slip { Code = "factor-for-percentage", Typed = () => $"{100 + unknown}", Help = "That is the new height as a percentage of the old one. By how many percent did the plants GROW?" }, new Slip { Code = "decimal-for-percentage", Typed = () => Num(unknown / 100.0, 2), Help = "Write it as a percentage." }, new Slip { Code = "growth-of-the-mean", Typed = () => Num((meanNew / mean - 1) * 100, 2), Help = "That is how much the MEAN grew. The two groups of plants grew by different percentages, so work with the sum of each group." } },
                Working = () => new[] { $"The {list.Count(v => v < edge)} short plants: `{Num(low)} * {Num(1 + percent / 100.0)} = {Num(low * (1 + percent / 100.0), 2)}`", $"`({Num(low * (1 + percent / 100.0), 2)} + {Num(high)}(1 + k/100))/{N} = {Num(meanNew, 2)}`", $"`{Num(high)}(1 + k/100) = {Num(N * meanNew, 2)} - {Num(low * (1 + percent / 100.0), 2)} = {Num(N * meanNew - low * (1 + percent / 100.0), 2)}`", $"`1 + k/100 = {Num(1 + unknown / 100.0, 2)}`, so `k = {unknown}`" },
                Show = Look($"The blue line is at {edge} cm. Add the heights of the plants that end below it, and of the others. What must the new heights add up to?", level: edge, far: 0), Prove = Look($"The plants grew by {percent}% and by {unknown}%. The blue line is at the new mean, {Num(meanNew, 2)} cm.", Fed, meanNew, 0)
            });
            double all = Most * mean20;
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Mean of the values that are added", Marks = 3, Level = 3, Unit = "cm", Ask = $"Go back to the heights in the list. The learners put {More} more plants next to the {N} plants. The mean height of all {Most} plants is {Num(mean20, 2)} cm. Calculate the mean height of the {More} new plants.", Reply = Reply.Exact(Num(meanMore)),
                Slips = { new Slip { Code = "mean-of-means", Typed = () => Num(2 * mean20 - mean, 2), Help = $"The two groups don't have equally many plants. Work with the sums: what do all {Most} heights add up to?" }, new Slip { Code = "gave-the-sum", Typed = () => Num(More * meanMore), Help = $"That is the sum of the new heights. Now divide it by {More}." }, new Slip { Code = "divided-by-all", Typed = () => Num(More * meanMore / Most, 2), Help = $"You divided by {Most}. How many NEW plants are there?" } },
                Follow = () => average.Missed && Math.Abs(average.TypedValue) < 1e6 ? Reply.Exact(Num((all - N * average.TypedValue) / More, 4), rounded: 2) : null,
                Working = () => new[] { $"All {Most} plants together: `{Most} * {Num(mean20, 2)} = {Num(all)}` cm", $"The {More} new plants: `{Num(all)} - {Num(sum)} = {Num(all - sum)}` cm", $"`{Num(all - sum)}/{More} = {Num(meanMore)}` cm" },
                Show = Look($"The {More} new pots stand on the right. The blue line is at the mean of all {Most} plants. Are the new plants taller or shorter than the first {N}, on average?", () => list.Concat(Enumerable.Repeat(double.NaN, More)).ToArray(), mean20, 0),
                Prove = Look($"The {More} new plants could look like this. Their mean is {Num(meanMore)} cm, and the line is at the mean of all {Most}, {Num(mean20, 2)} cm.", () => list.Concat(extra).ToArray(), mean20, 0)
            });
            double sd14 = Math.Sqrt(N * sd * sd / (N + 2));
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Values at the mean are added", Marks = 1, Level = 3, Ask = $"Suppose that the learners put only TWO plants next to the {N} plants in the list, and both are exactly {M} cm high. What happens to the standard deviation?",
                Options = new[] { "It becomes smaller: the squares of the distances add up to the same, but we divide by a larger number", "It stays the same, because the mean stays the same", "It becomes larger, because there are more plants", "It stays the same, because the distances of the new plants to the mean are 0" },
                Slips = { new Slip { Option = 1, Code = "same-mean-same-sd", Help = "The mean does stay the same. But two more plants lie close to the mean now." }, new Slip { Option = 2, Code = "more-is-larger", Help = "The standard deviation tells how far the values are spread out, not how many there are." }, new Slip { Option = 3, Code = "zero-changes-nothing", Help = "The distances are 0, so the sum of the squares stays the same. By which number do you divide it now?" } },
                Why = $"The sum of the squares of the distances stays {Num(N * sd * sd, 1)}. Now we divide by {N + 2} and not by {N}. The standard deviation goes from {S} cm to {Fixed(sd14, 2)} cm.",
                Show = Look("Think of two more dots exactly on the blue line. Are the dots closer to the mean now, on average?", level: mean, far: 0), Prove = Look($"The two new plants end on the blue line. The band reaches {Fixed(sd14, 2)} cm to each side now, not {S} cm.", () => list.Concat(new[] { mean, mean }).ToArray(), mean, sd14)
            });
        }
    }
}
