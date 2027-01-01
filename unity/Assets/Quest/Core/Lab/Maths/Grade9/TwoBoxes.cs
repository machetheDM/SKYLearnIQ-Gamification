using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// A game with one bead from each of two boxes. All the pairs lie on a table: a row for every bead of box A, and a column for every bead of box B. So the
    /// learner sees why the probabilities on the branches of a tree are multiplied.
    /// </summary>
    public class TwoBoxes : MathsProblem
    {
        const string Red = "DC2626", Blue = "2563EB"; const double W = 1.75, H = 1.15; int ra, ba, rb, bb, tries, hits; int many; Random luck;
        readonly Shape[,] cells = new Shape[6, 5]; readonly bool[,] lit = new bool[6, 5]; LabSlider row, col; Shape frame; int draws, wins; Question both, mixed, tree;

        public override string Id => "exam-chance-two-boxes";
        public override string Title => "One bead from each box";
        public override string Topic => Grade9Maths.Chance;
        public override int SchoolGrade => 9;
        public override string Aim => "Find the probability of two events together with a two-way table and a tree diagram, and compare it with what really happens.";
        public override string[] Problem => new[]
        {
            "At the school market in Kuruman, Thandeka has a game with two boxes of beads. A player takes one bead from box A and one bead from box B, without looking. Then the beads go back.",
            $"Box A has {ra} red {Beads(ra)} and {ba} blue {Beads(ba)}. Box B has {rb} red {Beads(rb)} and {bb} blue {Beads(bb)}.", "A player who takes two red beads wins a prize.",
            "On the table, each row is one bead of box A and each column is one bead of box B. So every pair that a player can take lies in one cell."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P2, question 39 and 40", "Eastern Cape November 2019, question 10", "Eastern Cape November 2018, question 9.1" };
        public override string Model => "Every bead has the same chance to be taken. In a real game, all the beads must have the same size and feel the same.";
        public override string[] DataSheet => new[] { "`P(\"event\") = \"ways that it can happen\"/\"all the ways\"`", "Along the branches of a tree: multiply. For different ends of the tree: add.", "`\"relative frequency\" = \"times that it happened\"/\"number of tries\"`" };
        static string Beads(int n) => n == 1 ? "bead" : "beads"; int A => ra + ba; int B => rb + bb; int All => A * B; bool RedA(int i) => i < ra; bool RedB(int j) => j < rb;
        string Free => "Tap a cell to mark it, or use the sliders. Then draw some pairs: how often do you win?";

        protected override void Build()
        {
            int R(int m, int n) => Random.Next(m, n + 1); do { ra = R(2, 4); ba = R(1, 4); rb = R(1, 3); bb = R(1, 4); } while (A < 4 || A > 6 || B < 3 || B > 5 || A == B || ra == ba || rb == bb || ra * rb == ba * bb || ra * rb * 2 == All || rb == 1 && ra == 1); many = All * R(5, 12); tries = All; do hits = ra * rb + R(-3, 4); while (hits < 1 || hits == ra * rb || hits == ba * bb || Math.Abs(hits - ra * rb) < 2);
            luck = new Random(Seed * 17 + 3); Scene.Room = "ProbabilityExamCraftTable"; frame = Scene.Shape("0F172A");
            for (int i = 0; i < A; i++) for (int j = 0; j < B; j++)
            {
                int r = i, c = j; var m = At(i, j); cells[i, j] = Scene.Shape("FFFFFF", 1, true); cells[i, j].Tap = $"cell{i}{j}"; cells[i, j].Fill(Rect(m, W / 2 - 0.05, H / 2 - 0.05, 0.02), V3.Up); Button($"cell{i}{j}", "A pair of beads", () => { row.Value = r + 1; col.Value = c + 1; Mark(); }).InScene = true; Bead(m.X - 0.34, m.Z, RedA(i), 1.5); Bead(m.X + 0.34, m.Z, RedB(j), 1.5);
            }
            for (int i = 0; i < A; i++) Bead(At(i, -1).X + 0.35, At(i, 0).Z, RedA(i), 2); for (int j = 0; j < B; j++) Bead(At(0, j).X, At(-1, j).Z - 0.1, RedB(j), 2);
            var a = Scene.Label("Box A", At(0, -1).X - 1.25, 0.1, 0); var b = Scene.Label("Box B", 0.9, 0.1, At(-1, 0).Z + 1.25); a.Pixels = b.Pixels = 16;
            row = Slider("row", "Row: a bead of box A", 1, A, 1, 1); col = Slider("col", "Column: a bead of box B", 1, B, 1, 1); Button("mark", "Mark this pair", Mark); Button("clear", "Clear the marks", () => Clear()).Visible = () => Marks > 0; Button("draw", "Draw one pair", () => Draw(1), true); Button("draw20", "Draw 20 pairs", () => Draw(20));
            Ask(); Read("Marked pairs", () => $"{Marks}"); Read("Two red, draws", () => $"{wins} of {draws}"); Formula = () => draws == 0 ? "`\"relative frequency\" = ?`" : $"`\"relative frequency\" = {wins}/{draws}{(wins > 0 && wins < draws ? $" {(Math.Abs(Math.Round((double)wins / draws, 2) * draws - wins) < 1e-9 ? "=" : "~=")} {Num((double)wins / draws, 2)}" : "")}`"; Message = Free;
        }
        V3 At(int i, int j) => new V3((j - (B - 1) / 2.0) * W + 0.9, 0, ((A - 1) / 2.0 - i) * H - 0.3);
        static V3[] Rect(V3 m, double u, double v, double y) => new[] { m + new V3(-u, y, -v), m + new V3(u, y, -v), m + new V3(u, y, v), m + new V3(-u, y, v) };
        void Bead(double x, double z, bool red, double size) { var b = Scene.Add("ProbabilityExamBead", x, 0.06, z); b.Scale = size; b["Bead"].Colour = red ? Red : Blue; }
        int Marks => lit.Cast<bool>().Count(v => v); void Clear() => Array.Clear(lit, 0, lit.Length);
        void Mark() { int i = (int)row.Value - 1, j = (int)col.Value - 1; lit[i, j] = !lit[i, j]; Message = $"{(Marks == 1 ? "1 pair is" : $"{Marks} pairs are")} marked."; }
        void Draw(int n)
        {
            if (draws + n > 2000) { Message = "That is enough. Start the problem again for new draws."; return; } for (int k = 0; k < n; k++) { int i = luck.Next(A), j = luck.Next(B); row.Value = i + 1; col.Value = j + 1; draws++; if (RedA(i) && RedB(j)) wins++; }
            string Said(bool red) => red ? "red" : "blue"; bool p = RedA((int)row.Value - 1), q = RedB((int)col.Value - 1); Message = n == 1 ? $"A {Said(p)} bead and a {Said(q)} bead. {(p && q ? "You win!" : "No prize.")}" : $"{draws} draws, and {wins} of them are two red beads.";
        }
        protected override void Pose(double dt)
        {
            double w = B * W / 2, h = A * H / 2; Fit(Scene, Box(0.9 - w - 3, 0.9 + w + 0.1, 0, 0.3, -0.3 - h, -0.3 + h + 2.5), 0, 62); for (int i = 0; i < A; i++) for (int j = 0; j < B; j++) cells[i, j].Colour = lit[i, j] ? "FDE047" : "F1F5F9";
            var m = At((int)row.Value - 1, (int)col.Value - 1); var at = Rect(m, W / 2, H / 2, 0.06); frame.Tube(at.Append(at[0]).ToArray(), 0.035, 6);
        }
        Action See(string say, Func<int, int, bool> mark = null) => () => { Clear(); if (mark != null) for (int i = 0; i < A; i++) for (int j = 0; j < B; j++) lit[i, j] = mark(i, j); Message = say; };

        void Ask()
        {
            Fraction pa = new Fraction(ra, A), pb = new Fraction(rb, B), two = new Fraction(ra * rb, All), one = new Fraction(ra * bb + ba * rb, All); string F(int a, int b) => $"`{a}/{b}`";
            string[] Four(string right, params string[] others) { var all = new List<string> { right }; foreach (var o in others) if (!all.Contains(o)) all.Add(o); return all.Take(4).ToArray(); }
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Probability of one event", Marks = 1, Level = 1, Ask = "What is the probability that the bead from box A is red?", Reply = Reply.Exact($"{ra}/{A}"),
                Slips = { new Slip { Code = "part-to-part", Typed = () => $"{ra}/{ba}", Help = "You compared red with blue. Compare red with ALL the beads in the box." } }, Working = () => new[] { $"{ra} of the {A} beads are red: `{ra}/{A}`." }, Show = See("Look at the beads on the left. They are the beads of box A.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Count all the outcomes", Marks = 1, Level = 1, Ask = "How many different pairs can a player take, if every bead counts as a different bead?", Reply = Reply.Exact($"{All}"),
                Slips = { new Slip { Code = "added-not-multiplied", Typed = () => $"{A + B}", Help = "Each bead of box A can go with EVERY bead of box B. Count the cells." } }, Working = () => new[] { $"`{A} * {B} = {All}`" }, Show = See("How many rows are there, and how many cells are in each row?")
            });
            Questions.Add(tree = new Question
            {
                Number = "1.3", Concept = "Probabilities on a tree diagram", Marks = 4, Level = 2, Ask = "Thandeka draws a tree diagram: first box A, and then box B. Complete the probabilities on the branches.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Branch", "Probability" }, Rows = new[] { "Box A: blue | [0]", "Box B after a red bead from A: red | [1]", "Box B after a blue bead from A: red | [2]", "Box B after a blue bead from A: blue | [3]" },
                    All = new[] { new Gap { Options = Four(F(ba, A), F(ra, A), F(1, 2), F(ba, All), F(1, ba + 1)) }, new Gap { Options = Four(F(rb, B), F(bb, B), F(rb, All), F(1, 2), F(rb, A + B)) }, new Gap { Options = Four(F(rb, B), F(bb, B), F(rb, All), F(1, 2), F(rb, A + B)) }, new Gap { Options = Four(F(bb, B), F(rb, B), F(bb, All), F(1, 2), F(bb, A + B)) } }
                },
                Why = "The bead from box A changes nothing in box B. So the branches of box B are the same each time. The branches that start at one place add up to 1.", Show = See("Look at the beads at the top. Does box B change when you take a bead from box A?")
            });
            Questions.Add(both = new Question
            {
                Number = "1.4", Concept = "Two events together", Marks = 2, Level = 2, Ask = "Calculate the probability that a player wins, so that both beads are red.", Reply = Reply.Exact($"{two}"),
                Slips = { new Slip { Code = "added-not-multiplied", Typed = () => new Fraction(ra * B + rb * A, All).ToString(), Help = "Along the branches of a tree you multiply." }, new Slip { Code = "beads-put-together", Typed = () => new Fraction(ra + rb, A + B).ToString(), Help = "You put all the beads into one box. But the player takes one bead from each box." } },
                Working = () => new[] { $"`P(\"red, red\") = {ra}/{A} * {rb}/{B}`", $"`= {ra * rb}/{All}{(two.Low != All ? $" = {two}" : "")}`" }, Show = See("Mark the cells with two red beads. How many of all the cells are they?"), Prove = See($"{ra * rb} of the {All} cells have two red beads.", (i, j) => RedA(i) && RedB(j))
            });
            Questions.Add(mixed = new Question
            {
                Number = "1.5", Concept = "Add the ends of the tree", Marks = 3, Level = 3, Ask = "Calculate the probability that the two beads have DIFFERENT colours.", Reply = Reply.Exact($"{one}"),
                Slips = { new Slip { Code = "one-way-only", Typed = () => new Fraction(ra * bb, All).ToString(), Help = "That is red from box A and blue from box B. There is another way." }, new Slip { Code = "one-way-only", Typed = () => new Fraction(ba * rb, All).ToString(), Help = "That is blue from box A and red from box B. There is another way." }, new Slip { Code = "opposite-event", Typed = () => new Fraction(ra * rb + ba * bb, All).ToString(), Help = "That is the probability of the SAME colour." } },
                Working = () => new[] { $"`P(\"red, blue\") = {ra}/{A} * {bb}/{B} = {ra * bb}/{All}`", $"`P(\"blue, red\") = {ba}/{A} * {rb}/{B} = {ba * rb}/{All}`", $"`{ra * bb}/{All} + {ba * rb}/{All} = {ra * bb + ba * rb}/{All}{(one.Low != All ? $" = {one}" : "")}`" }, Show = See("Mark the cells with one red and one blue bead. They lie in two different parts of the table."), Prove = See($"{ra * bb + ba * rb} of the {All} cells have two colours.", (i, j) => RedA(i) != RedB(j))
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "How often to expect it", Marks = 2, Level = 2, Ask = $"On one day, {many} players take part. About how many prizes must Thandeka expect to give?", Reply = Reply.Exact($"{many / All * ra * rb}"), Follow = () => { double v = both.TypedValue; if (!both.Missed || double.IsNaN(v) || v <= 0 || v >= 1 || Math.Abs(v - two.Value) < 1e-9) return null; double own = many * v; return Math.Abs(own - Math.Round(own)) < 1e-9 ? Reply.Exact(Num(own)) : null; },
                Slips = { new Slip { Code = "only-box-a", Typed = () => new Fraction(many * ra, A).ToString(), Help = "That many players take a red bead from box A. But both beads must be red." } }, Working = () => new[] { $"`{many} * {two} = {many / All * ra * rb}`" }, Show = See("Which part of all the players wins? Use your answer to question 1.4.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Relative frequency", Marks = 1, Level = 1, Ask = $"Before the market, Thandeka tests the game {tries} times and gets two red beads {(hits == 1 ? "once" : $"{hits} times")}. Write down the relative frequency of two red beads.", Reply = Reply.Exact($"{new Fraction(hits, tries)}"),
                Slips = { new Slip { Code = "probability-for-frequency", Typed = () => two.ToString(), Help = "That is the probability. The relative frequency uses what really happened in the test." } }, Working = () => new[] { $"`{hits}/{tries}{(new Fraction(hits, tries).Low != tries ? $" = {new Fraction(hits, tries)}" : "")}`" }, Show = See("Draw 20 pairs, and look at the relative frequency at the bottom.")
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Relative frequency and probability", Marks = 1, Level = 3, Ask = $"The relative frequency in Thandeka's test is not the same as the probability. What does that mean?", Options = new[] { "It can happen by chance. With many more tries, the two numbers come closer", "The boxes are not fair, because the two numbers must be equal", "The probability was calculated wrongly", "After more tries, a red bead gets a larger chance" }, Why = $"{tries} tries are few. Draw 20 pairs again and again, and see how the relative frequency settles near `{two}`.",
                Slips = { new Slip { Option = 1, Code = "few-tries", Help = "Draw 20 pairs twice. Do you win the same number of times?" }, new Slip { Option = 2, Code = "few-tries", Help = "The probability comes from counting the beads. A short test can still come out differently." }, new Slip { Option = 3, Code = "chance-has-memory", Help = "The beads go back each time. Does a box know what happened before?" } }, Show = See("Draw 20 pairs several times, and watch the relative frequency.")
            });
        }
    }
}
