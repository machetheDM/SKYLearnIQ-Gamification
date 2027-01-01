using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>How 40 learners come to school, and how long it takes: a bar graph, percentages, a probability, and a histogram that the learner draws.</summary>
    public class TravelSurvey : Grade8Problem
    {
        static readonly string[] Ways = { "walk", "taxi", "bus", "car" }; static readonly string[] Classes = { "0 to 9", "10 to 19", "20 to 29", "30 to 39" }; int[] n, t, freq; LabChoice show; readonly LabSlider[] bar = new LabSlider[4]; G8Towers towers;
        public IReadOnlyList<int> Learners => n; public IReadOnlyList<int> Minutes => t;
        public override string Id => "exam-g8-travel-survey"; public override string Title => "The way to school"; public override string Topic => Grade8Topic.Data;
        public override string Aim => "Read a bar graph, use percentages and probability, and draw a histogram from a list.";
        public override string Model => "The survey asked only 40 learners. Another 40 would give slightly different numbers.";
        public override string[] PastPapers => new[] { "Gauteng, Grade 8 November 2017, question 6.1 and 6.2", "Gauteng, Grade 8 November 2019, question 10.1 and 10.3", "Western Cape, Grade 8 November 2014 P2, question 1", "Gauteng, Grade 8 November 2020, question 2.4" };
        public override string[] Problem => new[] { "Zanele asks 40 learners how they come to school. The bar graph shows the result.", "She also writes down how many minutes 16 learners need:", $"`{Row(t.Take(8).ToArray())}`", $"`{Row(t.Skip(8).ToArray())}`" };
        protected override void Build()
        {
            do { n = new[] { From(Random, 3, 9) * 2, From(Random, 4, 9) * 2, From(Random, 2, 6) * 2, 0 }; n[3] = 40 - n.Sum(); } while (n[3] < 4 || n[3] > 12 || n.Distinct().Count() < 4 || n[1] < n.Max()); do { t = Enumerable.Range(0, 16).Select(_ => From(Random, 3, 39)).ToArray(); freq = Enumerable.Range(0, 4).Select(k => t.Count(x => x / 10 == k)).ToArray(); } while (freq.Min() < 2 || freq.Max() > 7 || freq.Distinct().Count() < 3 || !t.Any(x => x % 10 == 0));
            Scene.Room = "PatternsMarket"; towers = new G8Towers(Scene, 4, 1.7); show = Choice("show", "Graph", new[] { "how they travel", "the minutes" }); for (int i = 0; i < 4; i++) { bar[i] = Slider("bar" + i, $"{Classes[i]} minutes", 0, 9, 1, 0, "learners"); bar[i].Visible = () => show.Index == 1; } Message = "Read the height of each bar."; Ask();
        }
        protected override void Pose(double dt)
        {
            bool one = show.Index == 0; for (int i = 0; i < 4; i++) { var w = towers[i]; w.Wide = one ? 1.1 : 1.66; w.Parts.Clear(); double h = one ? n[i] * 0.16 : bar[i].Value * 0.34; w.Parts.Add((one ? Blue : Green, h)); w.Under = one ? Ways[i] : Classes[i]; w.Above = one ? $"{n[i]}" : $"{bar[i].Value}"; } towers.Draw(); PatternsParts.Frame(Scene, new V3(0, 1.6, 0), 8, 4.2, 0, 8); Scene.LowPitch = 2;
        }
        Verdict Drawn() { int good = Enumerable.Range(0, 4).Count(i => bar[i].Value == freq[i]); if (good == 4) return Verdict.Right(); int bad = Enumerable.Range(0, 4).First(i => bar[i].Value != freq[i]); return Verdict.Wrong("bars", $"{good} of 4 bars are right. Count again how many learners need {Classes[bad]} minutes." + (bar.Sum(b => b.Value) != 16 ? " Together the bars must show 16 learners." : ""), good / 4.0); } Action See(int i, string h) => () => { show.Set(i); Message = h; };
        void Ask()
        {
            Add("1.1", Typed("Read a bar graph", 1, 1, "How many more learners come by taxi than by bus?", Num(n[1] - n[2], "learners"), new[] { $"`{n[1]} - {n[2]} = {n[1] - n[2]}`" }, See(0, "Compare two bars."), S("only-the-taxi", n[1].ToString(), "That is how many come by taxi. How many *more* is that?".Replace("*", ""))));
            double pc = n[0] * 100 / 40.0; Add("1.2", Typed("Percentage of a survey", 2, 2, "What percentage of the 40 learners walk to school?", Num(pc, "%"), new[] { $"`{n[0]}/40 * 100`", $"`= {Exact.Num(pc)}`%" }, See(0, "Which part of the 40 learners is this?"), S("the-number", n[0].ToString(), "That is the number of learners. What part of 100 is it?"), S("upside-down", Exact.Num(Math.Round(4000.0 / n[0], 1)), "Divide the learners who walk by all 40.")));
            Add("1.3", Typed("Probability from a survey", 2, 2, "Zanele chooses one of the 40 learners without looking. What is the probability that this learner comes by car? Write a fraction in simplest form.", Frac(new Fraction(n[3], 40)), new[] { $"`{n[3]}/40`", $"`= {new Fraction(n[3], 40)}`" }, See(0, "How many learners come by car, and how many are there in all?"), S("compared-with-the-others", new Fraction(n[3], 40 - n[3]).ToString(), "Divide by all 40 learners."), S("four-ways", "1/4", "The four ways are not equally likely. Use the numbers of learners.")));
            int school = 40 * From(Random, 12, 25); Add("1.4", Typed("Use a survey to predict", 2, 3, $"The school has {school} learners. About how many of them would you expect to come by bus?", Num(school / 40 * n[2], "learners"), new[] { $"`{school}/40 = {school / 40}`", $"`{school / 40} * {n[2]} = {school / 40 * n[2]}`" }, See(0, "How many groups of 40 are there in the school?"), S("the-survey", n[2].ToString(), "That is the number in the survey only.")));
            Add("1.5", new Question { Concept = "Draw a histogram", Marks = 4, Level = 2, Ask = "Draw the histogram of the 16 times. Set the height of each bar in the scene.", Uses = bar.Select(b => b.Id).Prepend(show.Id).ToArray(), Check = Drawn, Solve = () => { show.Index = 1; for (int i = 0; i < 4; i++) bar[i].Value = freq[i]; }, Why = $"The heights are {freq[0]}, {freq[1]}, {freq[2]} and {freq[3]}. Together that is 16.", Show = See(1, "Go through the list once, and make a mark for each time.") }, () => { for (int i = 0; i < 4; i++) bar[i].Value = freq[i]; show.Set(1); Message = "Each of the 16 learners stands in exactly one bar."; });
            Add("1.6", Pick("Histogram or bar graph", 1, 2, "Why do the bars of the histogram touch, while the bars of the first graph don't?", "Times go on without a gap from one class to the next. Walk, taxi, bus and car are separate words.", See(1, "What stands under the bars in each graph?"), "The times go on from one class to the next", ("There are more learners in the histogram", "There are 40 learners in the first graph, and 16 in the second."), ("The bars have different heights", "The bars of both graphs have different heights.")));
        }
    }
}
