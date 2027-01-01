using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>Five players with their goals as towers of blocks. The mean is the height when they share equally, and the median is the one in the middle.</summary>
    public class FairShare : Grade8Activity
    {
        static readonly string[] Who = { "Ama", "Ben", "Cebo", "Dina", "Eli" }; static readonly string[] Views = { "as they are", "in order", "shared equally" }; readonly LabSlider[] v = new LabSlider[5]; LabChoice view; G8Towers towers; Shape line; readonly HashSet<int> kept = new HashSet<int>(); int at, mean, median, range, mode; double[] shown = new double[5];
        public override string Id => "g8-fair-share";
        public override string Title => "Sharing the goals";
        public override string Topic => Grade8Topic.Data;
        public override string Aim => "See what the mean, the median, the mode and the range say about five numbers.";
        public override string[] Method => new[] { "Each tower shows the goals of one player.", "Share equally: all towers get the same height. That height is the mean.", "Put the towers in order: the one in the middle is the median.", "Do the three tasks, record each one, and then answer the questions." };
        public override string Model => "Nobody scores half a goal. A mean can be a decimal, even when the numbers themselves can't.";
        public override string[] DataSheet => new[] { "Mean: the sum divided by how many numbers there are.", "Median: the middle number when they stand in order.", "Mode: the number that comes most often.", "Range: the largest number minus the smallest." };
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; towers = new G8Towers(Scene, 5, 1.5); line = Scene.Shape(Red, 1, true); mean = From(Random, 4, 7); median = From(Random, 3, 6); range = From(Random, 5, 8); mode = From(Random, 3, 7); int[] start; do start = Enumerable.Range(0, 5).Select(_ => From(Random, 1, 9)).ToArray(); while (start.Sum() == 5 * mean || start.Distinct().Count() < 5);
            view = Choice("view", "Show the towers", Views); for (int i = 0; i < 5; i++) { v[i] = Slider("v" + i, $"Goals of {Who[i]}", 0, 12, 1, start[i]); shown[i] = start[i]; } Button("next", "Next task", () => { at++; view.Set(0); Say(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("Mean", () => view.Index == 2 ? Exact.Num(Mean) : "?"); Read("Median", () => view.Index == 1 ? Exact.Num(Median) : "?"); Read("Range", () => view.Index == 1 ? Exact.Num(Range8) : "?"); Table.Columns = new[] { new Column("Goals"), new Column("Mean", "", 1), new Column("Median", "", 0), new Column("Range", "", 0) }; Table.Needed = 3; Say(); Ask();
        }
        double[] V => v.Select(s => s.Value).ToArray(); double[] Ordered => V.OrderBy(x => x).ToArray(); double Mean => V.Sum() / 5; double Median => Ordered[2]; double Range8 => Ordered[4] - Ordered[0];
        void Say() => Message = new[] { $"Task 1: change the numbers until the mean is {mean}. They may not all be the same.", $"Task 2: make the median {median}, but the mean larger than the median.", $"Task 3: make the range {range}, and the mode {mode}." }[at];
        bool Mode(out string help) { var g = V.GroupBy(x => x).OrderByDescending(q => q.Count()).ToArray(); help = g[0].Count() == 1 ? "Every number comes once, so there is no mode yet." : g.Length > 1 && g[1].Count() == g[0].Count() ? "Two numbers come equally often." : $"The mode is {g[0].Key} now."; return g[0].Count() > 1 && g[0].Key == mode && (g.Length == 1 || g[1].Count() < g[0].Count()); }
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this already."; return null; }
            if (at == 0 && (Mean != mean || V.Distinct().Count() == 1)) { double off = 5 * mean - V.Sum(); Message = off == 0 ? "The mean is right, but the numbers may not all be the same." : $"The mean is not {mean} yet. Together the five numbers must be 5 · {mean} = {5 * mean}. Now they are {V.Sum()}."; return null; }
            if (at == 1 && (Median != median || Mean <= Median)) { Message = Median != median ? $"The middle number is {Median} now. Put the towers in order to see it." : "The median is right. Now make the largest number even larger. Does the median change?"; return null; }
            if (at == 2) { bool ok = Mode(out string help); if (Range8 != range || !ok) { Message = Range8 != range ? $"The range is {Range8} now: {Ordered[4]} − {Ordered[0]}." : "The range is right. " + help; return null; } }
            kept.Add(at); Message = new[] { "The mean depends only on the sum. Many sets of numbers have the same mean. Go on.", "One very large number pulls the mean up, but not the median. Go on.", "Three sets are recorded. Answer the questions." }[at]; return new Cell[] { string.Join(", ", V), Mean, Median, Range8 };
        }
        protected override void Tick(double dt)
        {
            const double u = 0.4; var order = Enumerable.Range(0, 5).OrderBy(i => v[i].Value).ToArray(); for (int i = 0; i < 5; i++)
            {
                int who = view.Index == 1 ? order[i] : i; double want = view.Index == 2 ? Mean : v[who].Value; shown[i] = dt <= 0 ? want : Ease(shown[i], want, 7, dt); var t = towers[i]; t.Parts.Clear(); string ink = view.Index == 1 && i == 2 ? Green : view.Index == 2 ? Amber : Blue; double left = shown[i]; while (left > 0.02) { double one = Math.Min(1, left); t.Parts.Add((ink, one * u)); left -= one; } t.Under = Who[who]; t.Above = view.Index == 2 ? Exact.Num(Mean) : $"{v[who].Value}";
            }
            towers.Draw(); double y = Mean * u; line.Strips(view.Index == 2 ? new[] { (new V3(-3.9, y, -0.62), new V3(3.9, y, -0.62)) } : new (V3, V3)[0], 3 * Scene.Pixel, new V3(0, 0, -1)); PatternsParts.Frame(Scene, new V3(0, 2.3, 0), 8.2, 5.6, 0, 8); Scene.LowPitch = 2;
        }
        void Ask()
        {
            Action See(int i, string h) => () => { view.Set(i); Message = h; }; int n, m; int[] d; do { d = Enumerable.Range(0, 6).Select(_ => From(Random, 2, 15)).ToArray(); } while (d.Sum() % 6 != 0 || d.Distinct().Count() < 5); n = 6; m = d.Sum() / n; Questions.Add(Typed("Calculate the mean", 2, 1, $"Calculate the mean of `{Row(d)}`.", Num(m), new[] { $"`({string.Join(" + ", d)})/{n} = {d.Sum()}/{n}`", $"`= {m}`" }, See(2, "Add everything, and share it equally."), S("did-not-divide", d.Sum().ToString(), $"That is the sum. Divide it by {n}."), S("divided-by-5", Exact.Num(Math.Round(d.Sum() / 5.0, 2)), "Count again how many numbers there are.")));
            int[] e; do e = Enumerable.Range(0, 6).Select(_ => From(Random, 1, 20)).ToArray(); while (e.Distinct().Count() < 6 || (e.OrderBy(x => x).ElementAt(2) + e.OrderBy(x => x).ElementAt(3) == e[2] + e[3])); var o = e.OrderBy(x => x).ToArray(); double med = (o[2] + o[3]) / 2.0; Questions.Add(Typed("Median of an even number", 2, 2, $"Find the median of `{Row(e)}`.", Num(med), new[] { $"In order: `{Row(o)}`", $"Two numbers are in the middle: `({o[2]} + {o[3]})/2 = {Exact.Num(med)}`" }, See(1, "First put the numbers in order."), S("not-in-order", Exact.Num((e[2] + e[3]) / 2.0), "First put the numbers in order."), S("one-of-the-two", o[2].ToString(), "There are two numbers in the middle. Take the number halfway between them."), S("the-other-one", o[3].ToString(), "There are two numbers in the middle. Take the number halfway between them.")));
            int k = From(Random, 4, 5), goal = From(Random, 8, 15); int[] f; do f = Enumerable.Range(0, k - 1).Select(_ => From(Random, goal - 5, goal + 5)).ToArray(); while (k * goal - f.Sum() < 1 || k * goal - f.Sum() > goal + 9 || f.Sum() == (k - 1) * goal); int miss = k * goal - f.Sum(); Questions.Add(Typed("Missing number from the mean", 3, 3, $"The mean of {(k == 4 ? "four" : "five")} numbers is {goal}. {(k == 4 ? "Three" : "Four")} of them are `{Row(f)}`. Find the missing number.", Num(miss), new[] { $"Together they must be `{k} * {goal} = {k * goal}`", $"The others make {f.Sum()}", $"`{k * goal} - {f.Sum()} = {miss}`" }, See(2, "What must the numbers be together?"), S("the-mean", goal.ToString(), "Would the mean stay right with that number? Check it."), S("one-too-few", ((k - 1) * goal - f.Sum()).ToString(), $"There are {k} numbers, and not {k - 1}.")));
            int q = From(Random, 11, 15), lo = From(Random, 2, 8), hi = From(Random, 17, 29); var g = new[] { q, hi, lo, q, From(Random, 9, 10), 16 }; Questions.Add(Typed("Range", 1, 1, $"Calculate the range of `{Row(g)}`.", Num(hi - lo), new[] { $"`{hi} - {lo} = {hi - lo}`" }, See(1, "Which number is the largest, and which is the smallest?"), S("last-minus-first", Math.Abs(g[5] - g[0]).ToString(), "Use the largest and the smallest number, and not the first and the last."), S("largest", hi.ToString(), "Take the smallest number away.")));
            int w = From(Random, 2, 4); Questions.Add(Pick("Mean or median", 2, 3, $"Six workers earn {R(w * 1000 + 800)}, {R(w * 1000 + 900)}, {R(w * 1000 + 1000)}, {R(w * 1000 + 1000)}, {R(w * 1000 + 1200)} and {R(45000)} a month. Which number describes a usual wage best?", "One very high wage pulls the mean up. Five of the six workers earn much less than the mean.", See(1, "What does one very large number do to the mean?"), "The median, because one wage is very high", ("The mean, because it uses all the numbers", "Calculate it. Does anyone earn close to the mean?"), ("The range, because it shows the difference", "The range says how far the numbers are spread. It is not a usual wage.")));
        }
    }
}
