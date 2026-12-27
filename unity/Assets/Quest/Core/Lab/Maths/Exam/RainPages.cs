using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Rain washed some numbers off the pages of a school that measures the rain. Nine rain gauges: one value is found from the mean, and then the standard deviation. A rain tank: two means and the difference of two totals.
    /// A frequency table: two missing frequencies from the total and the estimated mean, and then k more days that are split over two classes.
    /// </summary>
    public class RainPages : MathsProblem
    {
        const int Few = 9, K = 6; const double Base = 1.5, Left = -5.2, Gap = 1.15, UY = 0.11, Tall = 48, UX = 0.158; const string InkM = "7C3AED", InkS = "B45309", Water = "2F86C9", Far = "E4572E", Lost = "D97706", New = "0F766E";
        int[] rain; int gone, mean, all, percent, days, into, used; double sd; int[] f; int n, i1, i2, u, v, k; double middle, later;                                     // gone: the place of x. all: the number of rainy days in the whole summer. i1 and i2: the classes with a and b. u and v: the classes of the k new days
        static int Mid(int i) => 10 * i + 5; static string Class(int i) => $"{10 * i} < r <= {10 * i + 10}"; double Part => mean * percent / 100.0; double More => Part * all - Few * mean; int Rest => f[i1] + f[i2]; int Known => Enumerable.Range(0, K).Where(i => i != i1 && i != i2).Sum(i => f[i] * Mid(i));
        double Low => mean - sd; double High => mean + sd; int Outside(double s, IEnumerable<double> x) => x.Count(r => r < mean - s || r > mean + s); IEnumerable<double> Given => rain.Where((_, i) => i != gone).Select(r => (double)r);

        LabChoice view; LabSlider day, first, more; Question lost, spread, outside, largest, tank, pair, extra; Plane one, two; Outline line, under, band, mark; Name nameR, nameLine, nameUnder, nameMark, nameA, nameB; readonly Outline[] ways = new Outline[Few]; readonly Sign[] values = new Sign[Few]; readonly Shape[] glass = new Shape[Few], water = new Shape[Few], tiles = new Shape[K];
        Shape jar, store, pipes, start, gain, fresh; Sign nameIn, nameOut, nameStart, nameGain; bool share, far, limits, less; double level; string built = "";

        public override string Id => "exam-statistics-missing-values";
        public override string Title => "Rain on the rain pages";
        public override string Topic => MathsTopic.Statistics;
        public override string Aim => "Use a mean to find values and frequencies that are missing, and use the standard deviation to find the values that lie far from the mean.";
        public override string[] Problem => new[]
        {
            "Learners at a school near Thohoyandou in Limpopo measure the rain, in millimetres, on every rainy day. One afternoon the rain washed some numbers off their pages.",
            $"PAGE 1 is about {Few} rainy days: {string.Join("; ", rain.Select((r, i) => i == gone ? "`x`" : $"{r}"))}. One number is missing, and we call it `x`. The learners still know that the mean of the {Few} days is {mean} mm.",
            $"PAGE 2 is about the rain tank of the school. In {days} days, an average of {into} litres a day ran into the tank, and the school used an average of {used} litres a day.",
            $"PAGE 3 is a frequency table of the rain `r` on {n} rainy days: {string.Join(", ", Enumerable.Range(0, K).Select(i => $"{(i == i1 ? "`a`" : i == i2 ? "`b`" : $"{f[i]}")} days in the class `{Class(i)}`"))}. Two numbers are missing: `a` and `b`. The estimated mean of the {n} days is {Num(middle)} mm."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 2", "NSC November 2023 P2, question 2", "NSC November 2021 P2, question 1", "NSC May/June 2021 P2, question 1", "NSC November 2019 P2, question 2" };
        public override string Model => "A real rain gauge is smaller, and the water in the tank does not rise by the same amount every day. The table does not tell us the exact rain on each day, and so its mean is an estimate.";
        public override string[] DataSheet => new[] { "`bar(x) = (sum x)/n`", "Estimated mean: `bar(r) = (sum (f * r))/n`, where `r` is the middle of a class", "`sigma`: the standard deviation, from the STAT mode of a calculator" };

        void Choose()
        {
            while (true)
            {
                rain = Enumerable.Range(0, Few).Select(_ => 2 + Random.Next(43)).ToArray(); gone = 2 + Random.Next(5); mean = 14 + Random.Next(11); int x = Few * mean - (rain.Sum() - rain[gone]); if (x < 4 || x > 44 || x == mean || Math.Abs(x - mean) < 3) continue; rain[gone] = x; if (rain.Distinct().Count() < Few) continue;
                sd = StatisticsTool.Sd(rain.Select(r => (double)r).ToArray()); if (sd < 6 || rain.Any(r => Math.Abs(Math.Abs(r - mean) - sd) < 0.4) || rain.Count(r => r < Low) < 1 || rain.Count(r => r > High) < 1 || rain.Count(r => r < Low || r > High) > 4) continue;
                all = 15 + Random.Next(16); percent = 100 - 5 * (2 + Random.Next(5)); if (Math.Abs(More - Math.Round(More)) > 1e-9 || More < 60) continue; break;
            }
            days = 5 * Random.Next(8, 15); into = 5 * Random.Next(50, 91); used = into - Random.Next(12, 41);
            while (true)
            {
                n = Random.Next(2) == 0 ? 40 : 50; int[] low = { 5, 8, 6, 3, 2, 1 }, high = { 13, 18, 14, 10, 7, 5 }; f = Enumerable.Range(0, K).Select(i => Random.Next(low[i], high[i] + 1)).ToArray(); if (f.Sum() != n) continue; i1 = Random.Next(K - 1); i2 = i1 + 1 + Random.Next(K - 1 - i1); if (f[i1] == f[i2] || f[i1] < 3 || f[i2] < 3) continue;
                double sum = Enumerable.Range(0, K).Sum(i => f[i] * Mid(i)); middle = sum / n; if (Math.Abs(middle * 10 - Math.Round(middle * 10)) > 1e-9) continue; u = Random.Next(K - 1); v = u + 1 + Random.Next(K - 1 - u); k = 2 * Random.Next(3, 13); later = (sum + k / 2 * (Mid(u) + Mid(v))) / (n + k); if (Math.Abs(later * 100 - Math.Round(later * 100)) > 1e-7 || Math.Abs(later - middle) < 0.8) continue; break;
            }
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "StatisticsCourt"; V3 P(double x, double y, double z) => new V3(x, y, z); Scene.Shape("A7794F").Boxes(new[] { (P(-6.4, Base - 0.22, -0.9), P(6.4, Base, 1.3)), (P(-6, 0, -0.4), P(-5.6, Base - 0.2, 1)), (P(5.6, 0, -0.4), P(6, Base - 0.2, 1)) }); Scene.Shape("E8C79F").Boxes(new[] { (P(-6.42, Base - 0.9, -0.92), P(6.42, Base + 0.01, -0.86)) }); Scene.Shape("F8FAFC").Boxes(new[] { (P(-6.3, Base, 1.1), P(6.3, Base + 6.1, 1.25)) });
            one = new Plane(Scene, 0, Few, 0, Tall, Gap, UY, P(Left, Base, -0.5)) { Board = null, Grid = false, StepX = 1000, StepY = 10, NameX = "", NameY = "mm" }; band = one.Polygon(InkS, "FDBA74", (0, Low), (Few, Low), (Few, High), (0, High)); band.Alpha = 0.35; band.Pixels = 1.5;
            for (int i = 0; i < Few; i++)
            {
                double x = Left + (i + 0.5) * Gap; glass[i] = Scene.Shape("94A3B8", 0.28); glass[i].Spin(new[] { (0.0, 0.0), (0.4, 0.0), (0.4, Tall * UY) }, 20); glass[i].At = P(x, Base, 0); water[i] = Scene.Shape(Water, 0.88); water[i].Spin(new[] { (0.0, 0.0), (0.36, 0.0), (0.36, 1.0), (0.0, 1.0) }, 20); water[i].At = P(x, Base + 0.01, 0);
                ways[i] = one.Line(InkS, (i + 0.5, mean), (i + 0.5, rain[i])); ways[i].Pixels = 4; values[i] = Scene.Label(i == gone ? "`x`" : $"{rain[i]}", x, Base - 0.42, -1, 0.2, "0F172A"); values[i].Pixels = 15;
            }
            line = one.Line(InkM, (0, mean), (Few, mean)); under = one.Line(New, (0, Part), (Few, Part)); under.Dashed = true; nameLine = one.Name($"mean {mean}", Few, mean, 90, InkM); nameUnder = one.Name("new mean", Few, Part, 270, New);

            jar = Scene.Shape("3F8F6B", 0.3); jar.Spin(new[] { (0.0, 0.0), (1.7, 0.0), (1.7, 4.2), (1.5, 4.5), (0.5, 4.7) }, 36); store = Scene.Shape(Water, 0.85); store.Spin(new[] { (0.0, 0.0), (1.62, 0.0), (1.62, 1.0), (0.0, 1.0) }, 36); gain = Scene.Shape("7CC4F2", 0.9); gain.Spin(new[] { (0.0, 0.0), (1.62, 0.0), (1.62, 1.0), (0.0, 1.0) }, 36); foreach (var s in new[] { jar, store, gain }) s.At = P(0, Base, 0);
            pipes = Scene.Shape("64748B"); pipes.Tubes(new[] { (IList<V3>)new[] { P(-4.4, Base + 5.3, 0), P(-0.2, Base + 5.1, 0), P(0, Base + 4.9, 0), P(0, Base + 4.5, 0) }, new[] { P(1.6, Base + 0.35, 0), P(2.7, Base + 0.35, 0), P(2.8, Base + 0.25, 0), P(2.8, Base + 0.05, 0) } }, 0.11, 10); start = Scene.Shape(InkS, 1, true); start.Tube(Enumerable.Range(0, 41).Select(i => P(1.72 * Math.Cos(i * Math.PI / 20), Base + 1.2, 1.72 * Math.Sin(i * Math.PI / 20))).ToList(), 0.03);
            nameIn = Scene.Label($"in: {into} litres a day", -3.4, Base + 4.75, -0.1, 0.2, "1D4ED8"); nameOut = Scene.Label($"out: {used} litres a day", 4, Base + 0.75, -0.1, 0.2, "0F172A"); nameStart = Scene.Label("level on day 0", -3.1, Base + 1.2, -0.1, 0.2, InkS); nameGain = Scene.Label("", 3.1, Base + 2.4, -0.1, 0.2, New); foreach (var s in new[] { nameIn, nameOut, nameStart, nameGain }) s.Pixels = 14;

            two = new Plane(Scene, 0, 67, 0, 1, UX, 1, P(Left, Base, -0.3)) { Board = null, Grid = false, StepX = 10, StepY = 1000, NameX = "", NameY = "" }; nameR = two.Name("`r` (mm)", 64, 0.12, 90); for (int i = 0; i < K; i++) tiles[i] = Scene.Shape(i == i1 || i == i2 ? Lost : Water); fresh = Scene.Shape(New); mark = two.Line(InkM); mark.Pixels = 4; nameMark = two.Name("", 0, 0, 90, InkM); nameA = two.Name("`a`", Mid(i1), 0, 90, Lost); nameB = two.Name("`b`", Mid(i2), 0, 90, Lost);

            view = Choice("view", "Which page?", new[] { "1: nine days", "2: the tank", "3: the table" }, () => { Clear(); Message = view.Index == 0 ? "The rain of nine days in nine gauges. The gauge of `x` is empty, because we don't know its rain." : view.Index == 1 ? "Let the days pass. Water runs in, and the school uses water too." : "Each block is one rainy day. The orange blocks are the two missing numbers. Which numbers fit?"; });
            Button("share", "", () => { bool on = !share; Clear(); share = on; }, true).Text = () => share ? "Put the water back" : "Share the water equally"; Controls.Last().Visible = () => view.Index == 0 && lost.Closed; day = Slider("day", "Days", 0, days, 1, 0, "days"); day.Visible = () => view.Index == 1;
            first = Slider("a", "Your value for `a`", 0, Rest, 1, Rest / 2 == f[i1] ? Rest / 2 + 1 : Rest / 2, "days"); more = Slider("k", "More days, `k`", 0, 30, 2, 0, "days"); first.Visible = more.Visible = () => view.Index == 2; Ask();
            Formula = () => view.Index == 0 ? outside.Closed ? $"`(bar(x) - sigma ; bar(x) + sigma) = ({Fixed(Low, 2)} ; {Fixed(High, 2)})`" : "`bar(x) = (sum x)/n`" : view.Index == 1 ? "total = mean `*` number of days" : "`bar(r) = (sum (f * r))/n`";
            Read("Mean", () => view.Index == 0 ? $"{mean} mm" : view.Index == 1 ? "–" : Shown ? $"{Text.Num(Mean(first.Value, more.Value), 2)} mm" : "?"); Read("`sigma`", () => view.Index != 0 ? "–" : spread.Closed ? $"{Text.Num(sd, 2)} mm" : "?"); Read("Days", () => view.Index == 0 ? $"{Few}" : view.Index == 1 ? $"{Text.Num(day.Value)}" : $"{n + more.Value}"); Read("Gained", () => view.Index != 1 ? "–" : tank.Closed ? $"{Text.Num(day.Value * (into - used))} litres" : "?");
            Message = "The rain of nine days stands in nine gauges. The gauge of `x` is empty, because we don't know its rain.";
        }
        /// <summary>The mean of the table may be read when it answers no question any more.</summary>
        bool Shown => pair.Closed && (extra.Closed || more.Value == 0);
        double Mean(double a, double add) => (Known + a * Mid(i1) + (Rest - a) * Mid(i2) + add / 2 * (Mid(u) + Mid(v))) / (n + add);
        void Clear() => share = far = limits = less = false;

        protected override void Pose(double dt)
        {
            bool gauges = view.Index == 0, big = view.Index == 1, table = view.Index == 2; level = dt == 0 ? share ? 1 : 0 : level + ((share ? 1 : 0) - level) * Math.Min(1, dt * 3); if (Math.Abs(level - (share ? 1 : 0)) < 0.004) level = share ? 1 : 0;
            one.Axes = one.Numbers = gauges; line.Visible = nameLine.Visible = gauges; under.Visible = nameUnder.Visible = gauges && less; band.Visible = gauges && limits;
            for (int i = 0; i < Few; i++)
            {
                bool known = i != gone || lost.Closed; double h = rain[i] + (mean - rain[i]) * level; glass[i].Visible = gauges; glass[i].Colour = i == gone ? Lost : "94A3B8"; water[i].Visible = gauges && known; water[i].Scale = new V3(1, h * UY, 1); water[i].Colour = limits && (rain[i] < Low || rain[i] > High) ? Far : Water; ways[i].Visible = gauges && far && known; values[i].Visible = gauges; values[i].Colour = i == gone ? Lost : "0F172A"; if (i == gone && lost.Closed) values[i].Text = $"{rain[i]}";
            }
            foreach (var s in new[] { jar, store, gain, pipes, start }) s.Visible = big; nameIn.Visible = nameOut.Visible = nameStart.Visible = big; double risen = 2.6 * day.Value / days; store.Scale = new V3(1, 1.2, 1); gain.At = new V3(0, Base + 1.2, 0); gain.Visible = big && risen > 0.01; gain.Scale = new V3(1, Math.Max(0.01, risen), 1); nameGain.Visible = big && risen > 0.2; nameGain.Text = tank.Closed ? $"+{Text.Num(day.Value * (into - used))} litres" : "+ ?"; nameGain.At = new V3(3, Base + 1.2 + risen / 2, -0.1);
            two.Axes = two.Numbers = table; foreach (var s in tiles) s.Visible = table; fresh.Visible = table && more.Value > 0; nameA.Visible = nameB.Visible = nameR.Visible = table; mark.Visible = nameMark.Visible = table && Shown;
            if (table)
            {
                int a = (int)Math.Round(first.Value), add = (int)Math.Round(more.Value) / 2; int Count(int i) => i == i1 ? a : i == i2 ? Rest - a : f[i]; int Add(int i) => i == u || i == v ? add : 0; int top = Enumerable.Range(0, K).Max(i => Count(i) + Add(i)); double high = Math.Min(0.3, 5.2 / Math.Max(top, 1)); string now = $"{a} {add}";
                (V3, V3) Tile(int i, int j) => (new V3(Left + (10 * i + 0.8) * UX, Base + j * high + 0.012, -0.2), new V3(Left + (10 * i + 9.2) * UX, Base + (j + 0.86) * high, 0.5));
                if (now != built) { built = now; for (int i = 0; i < K; i++) tiles[i].Boxes(Enumerable.Range(0, Count(i)).Select(j => Tile(i, j))); fresh.Boxes(new[] { u, v }.SelectMany(i => Enumerable.Range(Count(i), add).Select(j => Tile(i, j)))); }
                nameA.Text = $"`a = {a}`"; nameB.Text = $"`b = {Rest - a}`"; nameA.To(Mid(i1), (Count(i1) + Add(i1)) * high); nameB.To(Mid(i2), (Count(i2) + Add(i2)) * high); double m = Mean(a, more.Value); mark.To((m, 0), (m, 5.7)); nameMark.Text = $"mean {Text.Num(m, 2)}"; nameMark.To(m, 5.7); two.Window(0, 67, 0, 5.7);
            }
            StatisticsTool.Frame(Scene, -6.4, 6.5, 0.75, Base + 5.95, 0, 64, 58, 6, 5);
        }

        Action Look(int which, string say, Action also = null) => () => { view.Index = which; Clear(); if (which == 2) { first.Value = pair.Closed ? f[i1] : Rest / 2 == f[i1] ? Rest / 2 + 1 : Rest / 2; more.Value = 0; } also?.Invoke(); Message = say; };

        void Ask()
        {
            int x = rain[gone], sum = Few * mean - x, both = Outside(sd, rain.Select(r => (double)r)); string plus = string.Join(" + ", rain.Select((r, i) => i == gone ? "x" : $"{r}")), a = $"{f[i1]}", b = $"{f[i2]}"; double total = middle * n;
            Questions.Add(lost = new Question
            {
                Number = "1.1.1", Concept = "A missing value from the mean", Marks = 2, Level = 2, Unit = "mm", Ask = "Calculate the missing number `x` on page 1.", Reply = Reply.Exact(x),
                Slips =
                {
                    new Slip { Code = "too-few-days", Typed = () => $"{(Few - 1) * mean - sum}", Help = $"The mean {mean} belongs to all {Few} days, and not only to the days that you can read." }, new Slip { Code = "mean-for-value", Typed = () => $"{mean}", Help = $"That is the mean. What is the sum of all {Few} values?" },
                    new Slip { Code = "sum-of-known", Typed = () => $"{sum}", Help = "That is the sum of the values that you can read. Compare it with the sum of ALL the values." }
                },
                Working = () => new[] { $"`({plus})/{Few} = {mean}`", $"`{sum} + x = {Few * mean}`, so `x = {x}`" },
                Show = Look(0, $"The purple line is the mean. If all the water is shared equally, every gauge is full up to this line. How much water is there in all {Few} gauges together?"), Prove = Look(0, $"With {x} mm in the empty gauge, the water that stands above the line fills the gaps below it exactly.", () => share = true)
            });
            Questions.Add(spread = new Question
            {
                Number = "1.1.2", Concept = "The standard deviation with a value that was missing", Marks = 1, Level = 1, Unit = "mm", Ask = $"Write down the standard deviation of the rain on the {Few} days. Round to TWO decimal places.", Reply = Reply.Rounded(sd, 2), Follow = () => Own(out double s) ? Reply.Rounded(s, 2) : null,
                Slips = { new Slip { Code = "sample-deviation", Typed = () => Fixed(StatisticsTool.SampleSd(rain.Select(r => (double)r).ToArray()), 2), Help = "Your calculator shows two kinds. Use `sigma` (σx or xσn), and not s." }, new Slip { Code = "variance", Typed = () => Fixed(sd * sd, 2), Help = "That is the variance. Take its square root." } },
                Working = () => new[] { $"Type all {Few} values in the STAT mode, with `x = {x}`: `sigma = {Fixed(sd, 2)}` mm" },
                Show = Look(0, "The brown lines are the distances between the values and the mean. The standard deviation is a kind of average of these distances.", () => far = true), Prove = Look(0, $"Some of the brown lines are shorter than {Text.Num(sd, 2)} mm, and some are longer.", () => far = true)
            });
            Questions.Add(outside = new Question
            {
                Number = "1.1.3", Concept = "Values outside one standard deviation", Marks = 2, Level = 2, Unit = "days", Ask = "On how many of these days does the rain lie OUTSIDE one standard deviation of the mean?", Reply = Reply.Exact(both), Follow = () => { double s = spread.Missed ? spread.TypedValue : Own(out double own) ? own : 0; return s > 0 && (spread.Missed || lost.Missed) ? Reply.Exact(Outside(s, Given.Append(lost.Missed ? lost.TypedValue : x))) : null; },
                Slips =
                {
                    new Slip { Code = "inside-for-outside", Typed = () => $"{Few - both}", Help = "These days lie WITHIN one standard deviation of the mean. The question asks for the others." }, new Slip { Code = "one-side-only", Typed = () => $"{rain.Count(r => r > High)}", Help = "Days with very little rain can also be far from the mean." }
                },
                Working = () => { string Out(IEnumerable<int> r) => string.Join(", ", r.OrderBy(q => q)); return new[] { $"`(bar(x) - sigma ; bar(x) + sigma) = ({mean} - {Fixed(sd, 2)} ; {mean} + {Fixed(sd, 2)}) = ({Fixed(Low, 2)} ; {Fixed(High, 2)})`", $"Less than {Text.Num(Low, 2)}: {Out(rain.Where(r => r < Low))}. More than {Text.Num(High, 2)}: {Out(rain.Where(r => r > High))}. So {both} days." }; },
                Show = Look(0, "Which brown lines are longer than the standard deviation? Look at the lines above and below the mean.", () => far = true), Prove = Look(0, "The orange strip is one standard deviation wide on each side of the mean. The red gauges end outside it.", () => limits = true)
            });
            Questions.Add(largest = new Question
            {
                Number = "1.1.4", Concept = "The largest total for a given mean", Marks = 3, Level = 3, Unit = "mm", Ask = $"There are {all} rainy days in the whole summer. These {Few} days are the first ones. The mean of ALL {all} days is not more than {percent}% of the mean of the first {Few} days. Calculate the largest possible TOTAL rain on the other {all - Few} days.", Reply = Reply.Exact(Num(More)),
                Slips =
                {
                    new Slip { Code = "first-days-forgotten", Typed = () => Num(Part * all), Help = $"That is the total of all {all} days. How much of it fell on the first {Few} days?" }, new Slip { Code = "wrong-number-of-days", Typed = () => Num(Part * (all - Few)), Help = $"The new mean belongs to all {all} days together, and not only to the other {all - Few} days." },
                    new Slip { Code = "percentage-forgotten", Typed = () => $"{mean * (all - Few)}", Help = $"The new mean is only {percent}% of {mean} mm." }
                },
                Working = () => new[] { $"New mean: `{percent}/100 * {mean} = {Num(Part)}` mm", $"`({Few * mean} + T)/{all} = {Num(Part)}`", $"`T = {Num(Part * all)} - {Few * mean} = {Num(More)}` mm" },
                Show = Look(0, $"The green line is {percent}% of the mean. What is the total rain when the mean of all {all} days is on the green line? And how much rain has already fallen?", () => less = true), Prove = Look(0, $"The green line is at {Text.Num(Part)} mm. {all} days with this mean have {Text.Num(Part * all)} mm of rain. The first {Few} days had {Few * mean} mm of it.", () => less = true)
            });
            Questions.Add(tank = new Question
            {
                Number = "1.2", Concept = "Totals from two means", Marks = 2, Level = 2, Unit = "litres", Uses = new[] { "day" }, Ask = $"How many litres MORE water are there in the tank after the {days} days than at the beginning?", Reply = Reply.Exact(days * (into - used)),
                Slips = { new Slip { Code = "one-day-only", Typed = () => $"{into - used}", Help = $"That is the difference for ONE day. There are {days} days." }, new Slip { Code = "used-forgotten", Typed = () => $"{days * into}", Help = "That is all the water that ran in. The school also used water." } },
                Working = () => new[] { $"In: `{days} * {into} = {Num(days * into)}` litres. Out: `{days} * {used} = {Num(days * used)}` litres", $"`{Num(days * into)} - {Num(days * used)} = {Num(days * (into - used))}` litres" },
                Show = Look(1, "The light blue water is the water that was gained. Move the days. How much is gained in one day?", () => day.Value = Math.Round(days / 3.0)), Prove = Look(1, $"Each day the tank gains {into - used} litres. This is the level after {days} days.", () => day.Value = days)
            });
            Questions.Add(pair = new Question
            {
                Number = "1.3.1", Concept = "Two missing frequencies", Marks = 5, Level = 3, Uses = new[] { "a" }, Ask = $"Calculate the missing numbers `a` and `b` on page 3. Write your answer as `(a ; b)`.", Reply = Reply.Point(f[i1], f[i2]),
                Slips = { new Slip { Code = "exchanged", Typed = () => $"({b} ; {a})", Help = $"`a` belongs to the class `{Class(i1)}`. Did you put your two answers in the right order?" }, new Slip { Code = "sum-only", Typed = () => $"({Rest} ; 0)", Help = $"The two numbers have the right sum. But is the estimated mean {Num(middle)} mm?" } },
                Working = () => new[]
                {
                    $"The number of days: `a + b = {n} - {n - Rest} = {Rest}`", $"The middles of the classes are 5, 15, 25, 35, 45 and 55. `({Num(Known)} + {Mid(i1)}a + {Mid(i2)}b)/{n} = {Num(middle)}`", $"`{Mid(i1)}a + {Mid(i2)}b = {Num(total)} - {Num(Known)} = {Num(total - Known)}`",
                    $"`{Mid(i1)}({Rest} - b) + {Mid(i2)}b = {Num(total - Known)}`, so `{Mid(i2) - Mid(i1)}b = {Num(total - Known - Mid(i1) * Rest)}`", $"`b = {b}` and `a = {a}`"
                },
                Show = Look(2, $"There must always be {n} blocks. So when `a` gets larger, `b` gets smaller. This gives one equation. The mean gives the other one."), Prove = Look(2, $"With `a = {a}` and `b = {b}` there are {n} blocks, and the mean is {Num(middle)} mm. Move `a`: every other value gives another mean.")
            });
            Questions.Add(extra = new Question
            {
                Number = "1.3.2", Concept = "New values in two classes", Marks = 4, Level = 3, Uses = new[] { "k" }, Ask = $"The learners add `k` more rainy days to the table. HALF of them are in the class `{Class(u)}`, and the other half are in the class `{Class(v)}`. Now the estimated mean is {Num(later, 2)} mm. Calculate `k`.", Reply = Reply.Exact(k), Follow = FollowExtra,
                Slips = { new Slip { Code = "half-of-k", Typed = () => $"{k / 2}", Help = "That is the number of new days in ONE of the two classes." }, new Slip { Code = "old-number-of-days", Typed = () => Num((later * n - total) / ((Mid(u) + Mid(v)) / 2.0), 4), Help = $"There are more than {n} days now. Which number must be under the line?" } },
                Working = () => new[]
                {
                    $"The old sum is `{n} * {Num(middle)} = {Num(total)}`. The new days add `{Mid(u)}(k/2) + {Mid(v)}(k/2) = {(Mid(u) + Mid(v)) / 2}k`", $"`({Num(total)} + {(Mid(u) + Mid(v)) / 2}k)/({n} + k) = {Num(later, 2)}`", $"`{Num(total)} + {(Mid(u) + Mid(v)) / 2}k = {Num(later * n, 2)} + {Num(later, 2)}k`", $"`k = {k}`"
                },
                Show = Look(2, "The green blocks are the new days. They change the sum of the values, and they also change the number of days.", () => more.Value = 4), Prove = Look(2, $"With {k} new days, {k / 2} in each of the two classes, the mean is {Num(later, 2)} mm.", () => more.Value = k)
            });
        }

        // ---- marks for answers that follow from the learner's own wrong answers
        /// <summary>The standard deviation with the learner's own wrong x.</summary>
        bool Own(out double s) { s = 0; if (!lost.Missed || double.IsNaN(lost.TypedValue)) return false; s = StatisticsTool.Sd(Given.Append(lost.TypedValue).ToArray()); return s > 0; }
        Reply FollowExtra()
        {
            if (!pair.Missed) return null; var own = NumbersOf(pair.Typed); if (own == null || own.Length != 2 || own.Any(d => d < 0)) return null;
            double count = n - Rest + own[0] + own[1], sum = Known + own[0] * Mid(i1) + own[1] * Mid(i2), half = (Mid(u) + Mid(v)) / 2.0, mine = (later * count - sum) / (half - later); return mine > 0 && mine < 1000 ? Reply.Exact(CalculusExamParts.Neat(mine), rounded: 2) : null;
        }
        static double[] NumbersOf(string typed) { try { return typed.Trim().Trim('(', ')').Split(';').Select(t => Expr.Read(t).Value).ToArray(); } catch (MathError) { return null; } }
    }
}
