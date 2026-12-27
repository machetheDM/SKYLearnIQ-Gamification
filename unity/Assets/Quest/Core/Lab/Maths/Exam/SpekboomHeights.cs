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
        double[] list = new double[0], extra = new double[0]; double mean, sd, spread, sdAll, meanNew; int growth, edge, percent, unknown;
        double[] shown = new double[0]; bool marked;              // the heights in the scene (not a number is an empty pot), and whether the tops are coloured
        Plane plane; readonly Prop[] plants = new Prop[Most]; readonly Spot[] tops = new Spot[Most]; Outline line, band; LabSlider at, reach; Handle grip; Question average, deviation, count;

        public override string Id => "exam-statistics-deviation";
        public override string Title => "Spekboom in a nursery";
        public override string Topic => MathsTopic.Statistics;
        public override string Aim => "Work with the mean and the standard deviation of twelve plants, and see what they tell you when the plants grow, and when you compare them with another group.";
        public override string[] Problem => new[]
        {
            "Learners in Graaff-Reinet grow spekboom plants in pots. They measure the height of each plant.",
            $"The heights of the {N} plants, in cm, are: {StatisticsTool.List(list)}.",
            "In the scene, each plant is as high as the vertical axis says. You can move the blue line up and down, and make the green band around it wider.",
            $"Another group of learners, in Aberdeen, has {More} spekboom plants. Their mean height is the SAME as the mean height in Graaff-Reinet. The variance of their heights is {Num(spread * spread, 2)} `\"cm\"^2`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 1", "NSC November 2021 P2, question 1", "NSC May/June 2021 P2, question 1", "NSC November 2020 P2, question 2" };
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
                // Eight plants of another group, with the same mean and another spread.
                bool less = Random.Next(2) == 0, found = false; int far = less ? 5 : 15;
                for (int tries = 0; tries < 400 && !found; tries++)
                {
                    extra = Enumerable.Range(0, More).Select(_ => Math.Floor(mean) - far + Random.Next(2 * far + 1)).ToArray(); extra[More - 1] = More * mean - extra.Take(More - 1).Sum(); spread = StatisticsTool.Sd(extra); sdAll = StatisticsTool.Sd(list.Concat(extra).ToArray());
                    found = extra.All(v => v >= 5 && v <= 46) && Whole(spread * spread * 100) && (less ? spread > 1.6 && spread < 0.6 * sd && spread * spread > sd + 0.3 : spread > 1.4 * sd) && Math.Abs(sdAll - (sd + spread) / 2) > 0.06 && Math.Abs(sdAll - Math.Sqrt((sd * sd + spread * spread) / 2)) > 0.06;
                }
                if (found) break;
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
            int one = Near(list, mean, sd), two = Near(list, mean, 2 * sd); double sum = list.Sum(), share = 100.0 * two / N, low = list.Where(v => v < edge).Sum(), high = sum - low, grown = 1 + growth / 100.0; string M = Num(mean), S = Fixed(sd, 2), V = Num(spread * spread, 2);
            double[] Fed() => list.Select(v => v * (1 + (v < edge ? percent : unknown) / 100.0)).ToArray();
            // Marks for a learner who squares a standard deviation that is already rounded, too.
            Reply Bigger(double s) => StatisticsTool.About(s * s * grown * grown, 2 * s * grown * (0.005 * grown + 0.005) + 0.06, 1, "You are close. Round only at the end.", "a number");
            double Both(double s) => Math.Sqrt((N * s * s + More * spread * spread) / Most); Reply Mixed(double s) => StatisticsTool.About(Both(s), 0.011, 2, "You are close. Round only at the end.", "two decimals");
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
                Number = "1.5", Concept = "Variance when every value is multiplied", Marks = 3, Level = 3, Unit = "cm²", Ask = $"Later, EVERY plant in Graaff-Reinet is {growth}% taller than the height in the list. Calculate the VARIANCE of the new heights. Give ONE decimal place.", Reply = Bigger(sd),
                Slips =
                {
                    new Slip { Code = "sd-for-variance", Typed = () => Fixed(sd * grown, 1), Help = "That is the new standard deviation. The variance is `sigma^2`." }, new Slip { Code = "variance-stays", Typed = () => Fixed(sd * sd, 1), Help = $"That is the variance of the first heights. Do a small and a tall plant grow equally many centimetres when both grow by {growth}%?" },
                    new Slip { Code = "variance-times-factor", Typed = () => Fixed(sd * sd * grown, 1), Help = $"The standard deviation is multiplied by {Num(grown)}. What happens to its SQUARE?" }
                },
                Follow = () => deviation.Missed && !double.IsNaN(deviation.TypedValue) ? Bigger(deviation.TypedValue) : null,
                Working = () => new[] { $"Every height is multiplied by {Num(grown)}. So the mean, and every distance to the mean, are multiplied by {Num(grown)} too.", $"New standard deviation: `{Num(grown)} * {Fixed(sd, 4)} = {Fixed(sd * grown, 4)}` cm", $"New variance: `sigma^2 = ({Fixed(sd * grown, 4)})^2 = {Fixed(sd * sd * grown * grown, 1)}`. With a rounded `sigma` your answer can be a little different. That is right too." },
                Show = Look("These are the first heights. The taller a plant is, the more centimetres it grows. Do the tops come closer together, or move apart?"), Prove = Look($"All the plants are {growth}% taller. The mean is {Num(mean * grown, 2)} cm now, and the band reaches one new standard deviation, {Fixed(sd * grown, 2)} cm, to each side.", () => list.Select(v => v * grown).ToArray(), mean * grown, sd * grown)
            });
            bool tidy = spread < sd; string[] group = { "The group in Graaff-Reinet", "The group in Aberdeen" };
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Compare the spread of two groups", Marks = 2, Level = 3, Ask = "In which group are the heights of the plants more alike? Choose the answer with the right reason.",
                Options = new[] { $"{group[tidy ? 1 : 0]}: its standard deviation is smaller, so its heights lie closer to the mean", $"{group[tidy ? 0 : 1]}: its standard deviation is smaller, so its heights lie closer to the mean", "Both groups are equally alike, because their means are the same", $"{group[tidy ? 0 : 1]}: its standard deviation is larger, so more of its heights lie close to the mean" },
                Slips =
                {
                    new Slip { Option = 1, Code = "variance-for-sd", Help = $"The number {V} is a VARIANCE. Take its square root before you compare it with your standard deviation." }, new Slip { Option = 2, Code = "same-mean-same-spread", Help = "The mean tells where the middle is. It doesn't tell how far the heights lie from the middle." },
                    new Slip { Option = 3, Code = "larger-is-closer", Help = "A larger standard deviation means that the heights lie FURTHER from the mean." }
                },
                Why = $"In Aberdeen `sigma = sqrt({V}) = {Fixed(spread, 2)}` cm, and in Graaff-Reinet `sigma = {S}` cm. The means are the same, so the smaller standard deviation belongs to the heights that are more alike.",
                Show = Look("These are the plants in Graaff-Reinet. The band reaches one standard deviation to each side. How far would the band of the other group reach? You know its variance.", level: mean, far: sd), Prove = Look($"The {More} plants in Aberdeen could look like this. The band reaches {Fixed(spread, 2)} cm to each side. With the first group it was {S} cm.", () => extra, mean, spread)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Standard deviation of two groups together", Marks = 4, Level = 4, Unit = "cm", Ask = $"The two groups put all their plants together: the {N} plants in the list and the {More} plants from Aberdeen. Calculate the standard deviation of all {Most} heights. Give TWO decimal places.", Reply = Mixed(sd),
                Slips =
                {
                    new Slip { Code = "mean-of-sds", Typed = () => Fixed((sd + spread) / 2, 2), Help = "You can't take the mean of two standard deviations. Start with the formula of `sigma^2`: what do the squares of the distances add up to in each group?" }, new Slip { Code = "groups-not-equal", Typed = () => Fixed(Math.Sqrt((sd * sd + spread * spread) / 2), 2), Help = $"The two groups don't have equally many plants. Give each variance the weight of its group: {N} and {More}." },
                    new Slip { Code = "gave-the-variance", Typed = () => Fixed(sdAll * sdAll, 2), Help = "That is the variance of all the heights. Take its square root." }
                },
                Follow = () => deviation.Missed && !double.IsNaN(deviation.TypedValue) && deviation.TypedValue > 0 ? Mixed(deviation.TypedValue) : null,
                Working = () => new[] { "The groups have the same mean, so that is the mean of all the plants too, and no distance to the mean changes.", $"Graaff-Reinet: `sum (x - bar(x))^2 = n * sigma^2 = {N} * ({Fixed(sd, 4)})^2 = {Num(N * sd * sd, 1)}`", $"Aberdeen: `sum (x - bar(x))^2 = {More} * {V} = {Num(More * spread * spread, 1)}`", $"All {Most}: `sigma^2 = ({Num(N * sd * sd, 1)} + {Num(More * spread * spread, 1)})/{Most} = {Fixed(sdAll * sdAll, 2)}`", $"`sigma = sqrt({Fixed(sdAll * sdAll, 2)}) = {Fixed(sdAll, 2)}` cm" },
                Show = Look($"The {More} new pots stand on the right. The line is at the mean of both groups. What does the formula of `sigma^2` add up, and by which number does it divide?", () => list.Concat(Enumerable.Repeat(double.NaN, More)).ToArray(), mean, 0),
                Prove = Look($"All {Most} plants together. The band reaches {Fixed(sdAll, 2)} cm to each side of the mean. That is between {Fixed(Math.Min(sd, spread), 2)} cm and {Fixed(Math.Max(sd, spread), 2)} cm.", () => list.Concat(extra).ToArray(), mean, sdAll)
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Unknown percentage from a new mean", Marks = 4, Level = 4, Ask = $"Go back to the heights in the list. Suppose that the plants that are shorter than {edge} cm become {percent}% taller, and all the other plants become `k`% taller. The new mean height is {Num(meanNew, 2)} cm. Calculate `k`.", Reply = Reply.Exact($"{unknown}"),
                Slips = { new Slip { Code = "factor-for-percentage", Typed = () => $"{100 + unknown}", Help = "That is the new height as a percentage of the old one. By how many percent did the plants GROW?" }, new Slip { Code = "decimal-for-percentage", Typed = () => Num(unknown / 100.0, 2), Help = "Write it as a percentage." }, new Slip { Code = "growth-of-the-mean", Typed = () => Num((meanNew / mean - 1) * 100, 2), Help = "That is how much the MEAN grew. The two groups of plants grew by different percentages, so work with the sum of each group." } },
                Working = () => new[] { $"The {list.Count(v => v < edge)} short plants: `{Num(low)} * {Num(1 + percent / 100.0)} = {Num(low * (1 + percent / 100.0), 2)}`", $"`({Num(low * (1 + percent / 100.0), 2)} + {Num(high)}(1 + k/100))/{N} = {Num(meanNew, 2)}`", $"`{Num(high)}(1 + k/100) = {Num(N * meanNew, 2)} - {Num(low * (1 + percent / 100.0), 2)} = {Num(N * meanNew - low * (1 + percent / 100.0), 2)}`", $"`1 + k/100 = {Num(1 + unknown / 100.0, 2)}`, so `k = {unknown}`" },
                Show = Look($"The blue line is at {edge} cm. Add the heights of the plants that end below it, and of the others. What must the new heights add up to?", level: edge, far: 0), Prove = Look($"The plants grew by {percent}% and by {unknown}%. The blue line is at the new mean, {Num(meanNew, 2)} cm.", Fed, meanNew, 0)
            });
        }
    }
}
