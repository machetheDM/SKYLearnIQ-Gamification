using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>The scores of a netball team in eleven games, as towers: stem-and-leaf, mode, range, median and mean.</summary>
    public class GoalScores : Grade8Problem
    {
        int[] d, o; int mode, next; LabChoice show; G8Towers towers; readonly double[] shown = new double[11]; Question half;
        public IReadOnlyList<int> Scores => d;
        public override string Id => "exam-g8-goal-scores"; public override string Title => "Eleven netball games"; public override string Topic => Grade8Topic.Data;
        public override string Aim => "Order data in a stem-and-leaf display, and find the mode, the range, the median and the mean.";
        public override string Model => "Each tower is one game, and the number on it is the score.";
        public override string[] PastPapers => new[] { "Gauteng, Grade 8 November 2018, question 10.1", "Gauteng, Grade 8 November 2019, question 9", "Gauteng, Grade 8 November 2017, question 9" };
        public override string[] Problem => new[] { "A school's netball team played eleven games. These are its scores:", $"`{Row(d.Take(6).ToArray())}`", $"`{Row(d.Skip(6).ToArray())}`" };
        protected override void Build()
        {
            do { var l = Enumerable.Range(0, 9).Select(_ => From(Random, 12, 43)).ToList(); mode = From(Random, 20, 38); l.Add(mode); l.Add(mode); d = l.OrderBy(_ => Random.Next()).ToArray(); o = d.OrderBy(x => x).ToArray(); } while (d.Sum() % 11 != 0 || d.Distinct().Count() != 10 || o[0] > 19 || o[10] < 40 || d[5] == o[5] || o[5] == mode || Stem(1).Length < 2 || Stem(2).Length < 2 || Stem(3).Length < 2 || Stem(4).Length < 1 || d.Sum() / 11 == o[5]); int m = d.Sum() / 11; next = m + 12 * Of(Random, 1, -1);
            Scene.Room = "PatternsCourtyard"; towers = new G8Towers(Scene, 11, 0.84); foreach (var t in towers.All) t.Wide = 0.62; show = Choice("show", "Show", new[] { "as they were played", "in order" }); show.Visible = () => !Sealed; Message = "Each tower is a game. How far apart are the scores?"; Ask();
        }
        int[] Stem(int k) => o.Where(x => x / 10 == k).Select(x => x % 10).ToArray();
        protected override void Pose(double dt)
        {
            bool line = show.Index == 1 && !Sealed; for (int i = 0; i < 11; i++) { int v = line ? o[i] : d[i]; double want = v * 0.085; shown[i] = dt <= 0 ? want : Ease(shown[i], want, 7, dt); var t = towers[i]; t.Parts.Clear(); t.Parts.Add((line && i == 5 && half != null && half.Closed ? Green : Blue, shown[i])); t.Above = $"{v}"; t.Under = line ? "" : $"{i + 1}"; } towers.Draw(); PatternsParts.Frame(Scene, new V3(0, 1.7, 0), 9.8, 4.6, 0, 8); Scene.LowPitch = 2;
        }
        Action See(int i, string h) => () => { show.Set(i); Message = h; };
        void Ask()
        {
            string L(IEnumerable<int> v) => string.Join("  ", v); string[] Opt(int k) { var s = Stem(k); var wrong = new List<string> { L(s) }; var raw = d.Where(x => x / 10 == k).Select(x => x % 10).ToArray(); wrong.Add(L(raw)); wrong.Add(L(s.Distinct().Take(Math.Max(1, s.Distinct().Count() - 1)))); wrong.Add(L(s.Select(x => x + 10 * k))); wrong.Add(L(s.Append(s.Last() == 9 ? 9 : s.Last() + 1))); return wrong.Distinct().Take(4).ToArray(); }
            Add("1.1", new Question { Concept = "Stem-and-leaf display", Marks = 3, Level = 2, Ask = "Complete the stem-and-leaf display. The stem is the number of tens, and the leaves stand in order.", Gaps = new Gaps { Heads = new[] { "Stem", "Leaves" }, Rows = new[] { $"1 | {L(Stem(1))}", "2 | [0]", "3 | [1]", "4 | [2]" }, All = new[] { Fill("Write every score from 20 to 29, in order. A score that comes twice gets two leaves.", Opt(2)), Fill("Write every score from 30 to 39, in order.", Opt(3)), Fill("Write only the units of the scores from 40.", Opt(4)) } }, Why = $"In order the scores are `{Row(o)}`.", Show = See(1, "Read the scores from left to right.") });
            Add("1.2", Typed("Mode", 1, 1, "What is the mode of the scores?", Num(mode), new[] { $"{mode} comes twice, and every other score comes once" }, See(1, "Which two towers are equally high?"), S("how-often", "2", "That is how often it comes. The mode is the score itself."), S("largest", o[10].ToString(), "That is the highest score. The mode is the score that comes most often.")));
            Add("1.3", Typed("Range", 1, 1, "Calculate the range of the scores.", Num(o[10] - o[0]), new[] { $"`{o[10]} - {o[0]} = {o[10] - o[0]}`" }, See(1, "Compare the first tower and the last one."), S("largest", o[10].ToString(), "Take the lowest score away."), S("last-minus-first", Math.Abs(d[10] - d[0]).ToString(), "Use the highest and the lowest score, and not the first and the last of the list.")));
            half = Add("1.4", Typed("Median", 2, 2, "Find the median of the scores.", Num(o[5]), new[] { "There are 11 scores, so the 6th one in order is in the middle", $"Median: `{o[5]}`" }, See(1, "How many games lie on each side of the middle one?"), S("not-in-order", d[5].ToString(), "That is the middle of the list as it was written. First put the scores in order."), S("beside", o[4].ToString(), "Count again. There must be 5 scores on each side.")), See(1, "The green tower has five games on each side."));
            int m = d.Sum() / 11; Add("1.5", Typed("Calculate the mean", 3, 2, "Calculate the mean score.", Num(m), new[] { $"Sum of the scores: `{d.Sum()}`", $"`{d.Sum()}/11`", $"`= {m}`" }, See(0, "Add all eleven scores. Then divide."), S("divided-by-10", Exact.Num(d.Sum() / 10.0), "There are 11 scores. A score that comes twice counts twice."), S("sum", d.Sum().ToString(), "That is the sum. Divide it by the number of games.")));
            int nm = (d.Sum() + next) / 12; Add("1.6", Typed("A new number in the mean", 3, 3, $"In the 12th game the team scores {next} goals. What is the mean of all twelve games?", Num(nm), new[] { $"New sum: `{d.Sum()} + {next} = {d.Sum() + next}`", $"`{d.Sum() + next}/12 = {nm}`" }, See(0, "What is the sum now, and how many games are there?"), S("mean-of-two", Exact.Num((m + next) / 2.0), "The old mean stands for 11 games, and the new score for only one."), S("still-11", Exact.Num(Math.Round((d.Sum() + next) / 11.0, 2)), "There are 12 games now.")));
        }
    }
}
