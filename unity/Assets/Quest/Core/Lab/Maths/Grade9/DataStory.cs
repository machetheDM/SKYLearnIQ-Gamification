using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Nine values as equal balls on a beam from 0 to 20. The learner takes balls away in pairs to find the median, moves the pivot to the mean, and then pulls
    /// one ball far away: the mean goes with it and the median stays. 1 unit is 1 minute, and the 10 of the beam is at x = 0.
    /// </summary>
    public class DataStory : MathsActivity
    {
        const string MeanInk = "DC2626", MedianInk = "1D4ED8", Held = "9333EA", Plain = "FDE047", Gone = "CBD5E1"; const double Apex = 2.46, Deep = 1.02, Ball = 0.45, Far = 20;
        double[] data, v; int round, pairs, held = -1; readonly HashSet<int> kept = new HashSet<int>(); bool guest, both, turn, steady; double angle, speed; LabSlider pivot, value; readonly Prop[] balls = new Prop[10]; Prop beam, stand; Handle foot, grip; readonly Sign[] marks = new Sign[11]; Sign meanName, medianName; Shape arrow;
        double[] walk, tests, cold; double mean, median, goal; int[] homes;

        public override string Id => "data-story";
        public override string Title => "How long do you walk?";
        public override string Topic => Grade9Maths.Data;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the median and the mean of nine values with your hands, and see what one very large value does to them.";
        public override string[] Method => new[]
        {
            "Nine learners say how many minutes they walk to school. Each ball is one learner.",
            "Round 1: take away one ball at each end, again and again. The last ball shows the median.",
            "Round 2: drag the red grip until the beam is level. Then the pivot stands at the mean.",
            "Round 3: one learner moves to a house far away. Guess first: does the mean change, or the median? Then drag the purple ball to 20."
        };
        public override string Model => "All the balls have the same mass, and the beam itself weighs nothing. Real learners walk a different time every day.";
        public override string[] DataSheet => new[] { "Mean: add all the values, and divide by how many there are.", "Median: the middle value when the data is IN ORDER. With two middle values, take the number halfway between them.", "Mode: the value that appears most often. Range: the largest value minus the smallest value.", "Outlier: a value that lies far away from all the others." };

        double Mean => v.Average(); double Median => StatisticsTool.Median(v); bool Level => Math.Abs(Mean - pivot.Value) < 1e-6; bool Play => !guest; bool Done => kept.Contains(round);
        protected override void Build()
        {
            Choose(); Scene.Room = "StatisticsCourt"; stand = Scene.Add("StatisticsPivot"); beam = Scene.Add("StatisticsBeam"); for (int i = 0; i < 11; i++) { marks[i] = Scene.Label($"{i * 2}", 0, 0, 0, 0.5, "334155"); marks[i].Card = false; }
            meanName = Scene.Label("", 0, 0, 0, 0.5, MeanInk); medianName = Scene.Label("", 0, 0, 0, 0.5, MedianInk); arrow = Scene.Shape(MedianInk); for (int i = 0; i < balls.Length; i++) { balls[i] = Scene.Add("StatisticsNetball"); balls[i].Turn = new V3(20 + i * 37, i * 53, i * 71); }
            Button("take", "Take away one ball at each end", () => { pairs++; Tell(); }, true).Visible = () => Play && round == 0 && !Done && pairs < 4; Button("putback", "Put all the balls back", () => { pairs = 0; Tell(); }).Visible = () => Play && round == 0 && !Done && pairs > 0;
            pivot = Slider("pivot", "Place of the pivot", 0, 20, 0.5, 10); pivot.Visible = () => Play && round == 1 && !Done; value = Slider("value", "Minutes at the purple ball", 0, Far, 1, 10, " min", () => { if (held >= 0) { v[held] = value.Value; Tell(); } }); value.Visible = () => Play && round == 2;
            foot = Scene.Handle("pivot", "place of the pivot", V3.Zero, p => pivot.Set(p.X + 10), MeanInk); grip = Scene.Handle("ball", "minutes at the purple ball", V3.Zero, p => value.Set(p.X + 10)); foot.Enabled = () => Play && round == 1 && !Done; grip.Enabled = () => Play && round == 2; grip.Pixels = 0.01;
            Button("next", "Next round", () => { round = Math.Min(2, round + 1); Lay(); }, true).Visible = () => Play && round < 2 && Done; Button("back", "Back to the round", Lay, true).Visible = () => guest;
            Read("Minutes", () => StatisticsTool.List(guest ? v : v.OrderBy(x => x).ToArray())); Read("Mean", () => both ? Text(Mean) : "?"); Read("Median", () => both || Play && round > 0 || pairs == 4 ? Text(Median) : "?");
            Formula = () => $"`\"mean\" = ({string.Join(" + ", v.Select((x, i) => i == held ? $"col(D8B4FE ; {Num(x)})" : Num(x)))})/{v.Length}{(both ? $" = {Num(Mean, 2)}" : "")}`"; Table.Columns = new[] { new Column("Round", "", 0), new Column("Mean", "", 1), new Column("Median", "", 0), new Column("Range", "", 0) }; Lay(); Ask();
        }
        static string Text(double x) => Num(x, 1);

        // ---- the data
        double[] Values(int n, int least, int most, Func<double[], bool> fits) { for (; ; ) { var x = Enumerable.Range(0, n).Select(_ => (double)Random.Next(least, most + 1)).OrderBy(y => y).ToArray(); if (x.GroupBy(y => y).All(g => g.Count() < 3) && fits(x)) return x; } }
        static bool Whole(double x) => Math.Abs(x - Math.Round(x)) < 1e-9; static double Spread(double[] x) => x.Max() - x.Min(); static double Middle(double[] x) => (x[x.Length / 2 - 1] + x[x.Length / 2]) / 2;
        void Choose()
        {
            data = Values(9, 1, 11, x => Whole(x.Average() * 2) && Math.Abs(x.Average() - x[4]) > 0.4 && Whole((x.Sum() - x[8] + Far) / 9 * 2) && x[8] > x[7]);
            walk = Values(8, 1, 19, x => Whole(x.Average() * 2) && x.Average() != Middle(x) && Spread(x) != x.Average() && Spread(x) != 8 && x[0] != x[1]); mean = walk.Average(); median = Middle(walk); do walk = walk.OrderBy(_ => Random.Next()).ToArray(); while (Middle(walk) == median || Middle(walk) == mean);
            for (; ; ) { tests = Enumerable.Range(0, 5).Select(_ => (double)Random.Next(40, 86)).ToArray(); goal = tests.Average(); var four = tests.Take(4).ToArray(); if (Whole(goal) && Math.Abs(tests[4] - goal) > 3 && four.Average() != tests[4] && four.Distinct().Count() == 4) break; }
            for (; ; ) { cold = Enumerable.Range(0, 5).Select(_ => (double)Random.Next(-8, 6)).ToArray(); double m = cold.Average(); if (Whole(m) && m < 0 && cold.Count(x => x > 0) >= 1 && cold.Count(x => x > 0) <= 2 && cold.Distinct().Count() == 5 && cold.All(x => x != 0)) break; }
            for (; ; ) { homes = new[] { Random.Next(2, 6), Random.Next(4, 9), Random.Next(3, 9), 0 }; homes[3] = 20 - homes.Sum(); double m = (homes[1] + 2 * homes[2] + 3 * homes[3]) / 20.0; if (homes[3] >= 1 && homes[3] <= 6 && m != 1.5 && homes.Distinct().Count() == 4) break; }
        }

        // ---- the rounds
        void Lay() { guest = steady = false; v = data.ToArray(); held = -1; pairs = 0; both = Done; turn = round == 1; if (round == 0) { pivot.Value = data.Average(); pairs = Done ? 4 : 0; } else if (round == 1) pivot.Value = Done ? data.Average() : data.Average() > 9 ? 4 : 14; else { held = 8; both = true; value.Value = Done ? Far : data[8]; v[8] = value.Value; pivot.Value = Mean; } Tell(); was = Done; }
        bool was;
        void Tell()
        {
            if (guest) return; if (Done && round < 2) { Message = "This round is recorded. Press Next round."; return; }
            Message = round == 0 ? pairs == 0 ? "The balls lie in order. Take away one ball at each end, until one ball is left." : pairs < 4 ? $"{9 - 2 * pairs} balls are left. Go on." : $"One ball is left: the median is {Text(Median)}. Four learners stand on each side of it. Record it."
                : round == 1 ? "Where must the pivot stand, so that the beam is level? Drag the red grip."
                : value.Value < Far ? $"The learner at {Num(data[8])} moves far away. Guess first: does the mean change, or the median? Then drag the purple ball to 20." : Done ? "All three rounds are done. Go to the questions." : $"The mean went from {Text(data.Average())} to {Text(Mean)}. The median is still {Text(Median)}. Record it.";
        }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to the round first."; return null; } if (Done) { Message = round < 2 ? "This round is recorded already." : "All three rounds are done. Go to the questions."; return null; }
            if (round == 0 && pairs < 4) { Message = "More than one ball is left. Go on until you see the middle one."; return null; } if (round == 1 && !Level) { Message = "The beam is not level yet. Move the pivot to the side that is too heavy."; return null; } if (round == 2 && value.Value < Far) { Message = "Drag the purple ball to 20 first."; return null; }
            kept.Add(round); both = true; Tell(); return new Cell[] { round + 1, Mean, Median, Spread(v) };
        }

        // ---- the scene
        V3 At(double x, double h, double z = 0) => new V3(pivot.Value - 10, Apex, 0) + new V3(x - pivot.Value, h + Deep, 0).Turned(new V3(0, 0, angle)) + new V3(0, 0, z);
        protected override void Tick(double dt)
        {
            if (!guest && round == 2) pivot.Value = Mean; if (v.Length == 0) return; double off = Level || steady || !guest && round == 0 ? 0 : Mean - pivot.Value, to = off == 0 ? 0 : -Math.Sign(off) * (1.4 + 5.2 * (1 - Math.Exp(-Math.Abs(off) / 1.5))); speed += (45 * (to - angle) - 6 * speed) * dt; angle += speed * dt; if (dt == 0 || Math.Abs(to - angle) + Math.Abs(speed) < 1e-3) { angle = to; speed = 0; }
            StatisticsTool.Frame(Scene, -10.9, 10.9, -1.3, 7.4, 0, 92, 62, 12, 5); stand.At = new V3(pivot.Value - 10, Apex, 0); stand["Cap"].Colour = off == 0 ? "10B981" : MeanInk; beam.At = At(10, 0); beam.Turn = new V3(0, 0, angle); double letters = Math.Max(11, Math.Min(17, 0.62 / Scene.Pixel)); for (int i = 0; i < 11; i++) { marks[i].Pixels = letters; marks[i].At = At(i * 2, -0.66, -0.7); }
            var order = Enumerable.Range(0, v.Length).OrderBy(i => v[i]).ToArray(); var stack = new Dictionary<double, int>(); bool see = both || !guest && (round > 0 || pairs == 4); double mid = Median, tall = 0;
            for (int i = 0; i < balls.Length; i++)
            {
                balls[i].Visible = i < v.Length; if (i >= v.Length) continue; stack.TryGetValue(v[i], out int below); stack[v[i]] = below + 1; double h = Ball + below * 2 * Ball; int at = Array.IndexOf(order, i); bool taken = !guest && round == 0 && (at < pairs || at >= v.Length - pairs); if (Math.Abs(v[i] - mid) < 1.6) tall = Math.Max(tall, h + Ball);
                balls[i].At = At(v[i], h); balls[i]["Skin"].Colour = i == held ? Held : taken ? Gone : Plain; if (i == held) grip.At = At(v[i], h, -0.5);
            }
            grip.Visible = held >= 0; foot.Visible = !guest && round == 1 && !Done; foot.At = new V3(pivot.Value - 10, 0.75, -1.1); meanName.Visible = !steady && (guest || round > 0 || both); meanName.Text = both && off == 0 ? $"mean {Num(Mean, 2)}" : $"pivot at {Text(pivot.Value)}"; meanName.Pixels = 15; meanName.At = new V3(pivot.Value - 10, -0.75, -1.2);
            arrow.Visible = medianName.Visible = see; if (see) { V3 a = At(mid, tall + 1.3), b = At(mid, tall + 0.15); arrow.At = b; arrow.Arrow(a - b, V3.Zero, 0.09); medianName.Text = $"median {Text(mid)}"; medianName.Pixels = 15; medianName.At = At(mid, tall + 1.3 + 13 * Scene.Pixel); }
            bool now = !guest && round == 1 && Level; if (now && !was && !Done) Message = $"Level! The pivot stands at the mean, {Text(Mean)}. Is that the same place as the median? Record it."; was = now;
        }

        // ---- the questions
        Action See(double[] x, double at, string say, bool all = false, bool still = false) => () => { guest = true; steady = still; held = -1; v = x.ToArray(); pivot.Value = at; both = all; Message = say; };
        void Ask()
        {
            var sorted = walk.OrderBy(x => x).ToArray(); string list = StatisticsTool.List(walk); double wrongEnd = mean > 10 ? 6 : 14;
            Questions.Add(new Question
            {
                Concept = "Mean", Marks = 2, Level = 1, Ask = $"Eight learners say how many minutes they walk to school: {list}. Calculate the mean.", Reply = Reply.Exact(Num(mean)),
                Slips = { new Slip { Code = "median-for-mean", Typed = () => Num(median), Help = "That is the median. For the mean, add all the values first." }, new Slip { Code = "not-divided", Typed = () => Num(walk.Sum()), Help = "That is the sum. Divide it by the number of learners." } }, Working = () => new[] { $"`({string.Join(" + ", walk.Select(x => Num(x)))})/8 = {Num(walk.Sum())}/8`", $"`= {Num(mean)}`" },
                Show = See(walk, wrongEnd, $"The pivot stands at {Num(wrongEnd)}. Must it go to the left or to the right?"), Prove = See(walk, mean, $"At {Num(mean)} the beam is level.", true)
            });
            Questions.Add(new Question
            {
                Concept = "Median", Marks = 2, Level = 2, Ask = $"Determine the median of the same eight values: {list}.", Reply = Reply.Exact(Num(median)),
                Slips = { new Slip { Code = "not-in-order", Typed = () => Num(Middle(walk)), Help = "First write the values in order, from the smallest to the largest." }, new Slip { Code = "mean-for-median", Typed = () => Num(mean), Help = "That is the mean. The median is the middle of the ordered list." } }, Working = () => new[] { $"In order: {StatisticsTool.List(sorted)}", $"The two middle values are {Num(sorted[3])} and {Num(sorted[4])}.", $"`({Num(sorted[3])} + {Num(sorted[4])})/2 = {Num(median)}`" },
                Show = See(walk, 10, "On the beam, the balls lie in order. Count four balls from each end.", still: true), Prove = See(walk, mean, "Four balls lie on each side of the blue arrow.", true)
            });
            Questions.Add(new Question
            {
                Concept = "Range", Marks = 1, Level = 1, Ask = "What is the range of the same eight values?", Reply = Reply.Exact(Num(Spread(walk))), Slips = { new Slip { Code = "largest-for-range", Typed = () => Num(walk.Max()), Help = "That is only the largest value. The range is one number: largest minus smallest." }, new Slip { Code = "count-for-range", Typed = () => "8", Help = "That is how many values there are. The range is largest minus smallest." } },
                Working = () => new[] { $"`{Num(walk.Max())} - {Num(walk.Min())} = {Num(Spread(walk))}`" }, Show = See(walk, 10, "How far is it from the first ball to the last ball?", still: true)
            });
            Questions.Add(new Question
            {
                Concept = "Mean with negative numbers", Marks = 2, Level = 2, Unit = "°C", Ask = $"In Sutherland, the temperatures at 6 o'clock on five mornings were (in °C): {StatisticsTool.List(cold)}. Calculate the mean.", Reply = Reply.Exact(Num(cold.Average())),
                Slips = { new Slip { Code = "minus-left-out", Typed = () => new Fraction((int)cold.Sum(x => Math.Abs(x)), 5).ToString(), Help = "You left out the minus signs. Some of these values are below zero." } }, Working = () => new[] { $"The sum is `{string.Join(" + ", cold.Select(x => x < 0 ? $"({Num(x)})" : Num(x)))} = {Num(cold.Sum())}`.", $"`{Num(cold.Sum())}/5 = {Num(cold.Average())}`" }
            });
            Questions.Add(new Question
            {
                Concept = "Find a value from the mean", Marks = 3, Level = 3, Ask = $"Lerato's mean for five tests is {Num(goal)}%. Four of the marks are {StatisticsTool.List(tests.Take(4))}. Calculate the fifth mark.", Unit = "%", Reply = Reply.Exact(Num(tests[4])),
                Slips = { new Slip { Code = "mean-of-four", Typed = () => new Fraction((int)tests.Take(4).Sum(), 4).ToString(), Help = "That is the mean of four tests. What must the sum of all five marks be?" }, new Slip { Code = "sum-of-four-times-mean", Typed = () => Num(Math.Abs(4 * goal - tests.Take(4).Sum())), Help = "There are FIVE tests, so the sum is 5 times the mean." } }, Working = () => new[] { $"The sum of five marks is `5 * {Num(goal)} = {Num(5 * goal)}`.", $"The sum of the four marks is {Num(tests.Take(4).Sum())}.", $"`{Num(5 * goal)} - {Num(tests.Take(4).Sum())} = {Num(tests[4])}`" }
            });
            int total = homes[1] + 2 * homes[2] + 3 * homes[3];
            Questions.Add(new Question
            {
                Concept = "Mean from a frequency table", Marks = 3, Level = 3, Ask = $"20 learners say how many brothers and sisters they have. {homes[0]} learners have 0, {homes[1]} learners have 1, {homes[2]} learners have 2 and {homes[3]} {(homes[3] == 1 ? "learner has" : "learners have")} 3. Calculate the mean.", Reply = Reply.Exact(Num(total / 20.0)),
                Slips = { new Slip { Code = "frequencies-forgotten", Typed = () => "1.5", Help = "You used 0, 1, 2 and 3 only once each. How many learners have each number?" }, new Slip { Code = "divided-by-groups", Typed = () => Num(total / 4.0), Help = "Divide by the number of learners, and not by the number of groups." } }, Working = () => new[] { $"`{homes[0]} * 0 + {homes[1]} * 1 + {homes[2]} * 2 + {homes[3]} * 3 = {total}`", $"`{total}/20 = {Num(total / 20.0)}`" }
            });
            Questions.Add(new Question
            {
                Concept = "An outlier and the best average", Marks = 1, Level = 2, Ask = "In a shop, nine workers earn about R6 000 a month each, and the owner earns R90 000. Which value tells best what a usual worker there earns?", Options = new[] { "The median", "The mean", "The range", "The largest value" }, Why = "The R90 000 is an outlier. It pulls the mean up to more than R14 000, but the median stays near R6 000.",
                Slips = { new Slip { Option = 1, Code = "mean-with-outlier", Help = "One very large value pulls the mean to its side. Think of the purple ball." }, new Slip { Option = 2, Code = "range-for-average", Help = "The range tells how far the values are spread, and not what is usual." }, new Slip { Option = 3, Code = "largest-for-average", Help = "Only the owner earns that." } }, Show = See(new double[] { 1, 1, 2, 2, 2, 3, 3, 3, 4, 19 }, 2, "Nine balls lie close together, and one lies far away. Can the beam be level here?")
            });
        }
    }
}
