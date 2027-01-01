using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Tables for a wedding with the same number of chairs at each long side, and one chair at each end. Pushed together into one long table, the chairs give a
    /// pattern with a constant difference; apart, they give a multiple.
    /// </summary>
    public class WeddingTables : MathsProblem
    {
        const int Most = 6; const double Deep = 1.7, Each = 0.82, Apart = 1.7; int s, far, guests, more; readonly Prop[] chairs = new Prop[Most * 8]; Shape wood, cloth; Sign count; LabSlider number; LabChoice way; Question rule, apart;

        public override string Id => "exam-patterns-tables";
        public override string Title => "Tables for a wedding";
        public override string Topic => Grade9Maths.Patterns;
        public override int SchoolGrade => 9;
        public override string Aim => "Find the rule of a pattern, use it forwards and backwards, and compare two patterns.";
        public override string[] Problem => new[]
        {
            "The family of Ayanda gets a hall ready for a wedding in Umlazi. All the tables are the same.", $"At one table, {s} people sit at each long side, and 1 person sits at each end.",
            "First they push the tables together into one long table. Nobody can sit where two tables touch, so only the two ends of the long table have a chair."
        };
        public override string[] PastPapers => new[] { "GEC 2024 P1, question 64", "Gauteng November 2022 P1, question 5.1", "Eastern Cape November 2017, question 3.1" };
        public override string Model => "In a real hall, people also need space to walk between the tables.";
        public override string[] DataSheet => new[] { "`T_n = dn + c`: `d` is the constant difference.", "Test your rule with the first two figures." };
        int Long(int n) => 2 * s * n + 2; int Alone(int n) => (2 * s + 2) * n; int N => (int)number.Value; bool One => way.Index == 0;
        protected override void Build()
        {
            s = Random.Next(2, 4); far = Random.Next(12, 26); more = Random.Next(8, 16); do guests = Random.Next(70, 131); while ((guests - 2) % (2 * s) == 0 || guests % 2 == 1 || (guests - 2) / (2 * s) == far); Scene.Room = "ProbabilityHall"; for (int i = 0; i < chairs.Length; i++) { chairs[i] = Scene.Add("ProbabilityChair"); chairs[i].Scale = 0.62; } wood = Scene.Shape("8B5A2B"); cloth = Scene.Shape("FDF2F8"); count = Scene.Label("", 0, 0, 0); count.Pixels = 16;
            number = Slider("number", "Number of tables", 1, Most, 1, 1, "", () => Message = Free); way = Choice("way", "The tables stand", new[] { "together", "apart" }, () => Message = Free); Ask(); Read("Tables", () => $"{N}"); Read("Chairs", () => N > 3 && !rule.Closed ? "?" : $"{(One ? Long(N) : Alone(N))}"); Formula = () => One ? rule.Closed ? $"`T_n = {Sum((2 * s, "n"), (2, ""))}`" : "`T_n = ?`" : apart.Closed ? $"`S_n = {2 * s + 2}n`" : "`S_n = ?`"; Message = Free;
        }
        string Free => "Add one table after the other. How many chairs come with each new table?";
        protected override void Pose(double dt)
        {
            double size = s * Each + 0.5, step = One ? size : size + Apart, all = step * (N - 1) + size, x0 = -all / 2; int k = 0; void Chair(double x, double z, double turn) { var c = chairs[k++]; c.Visible = true; c.At = new V3(x, 0, z); c.Turn = new V3(0, turn, 0); }
            for (int i = 0; i < N; i++) { double l = x0 + i * step; for (int j = 0; j < s; j++) { double x = l + size / 2 + (j - (s - 1) / 2.0) * Each; Chair(x, Deep / 2 + 0.35, 0); Chair(x, -Deep / 2 - 0.35, 180); } if (!One || i == 0) Chair(l - 0.35, 0, -90); if (!One || i == N - 1) Chair(l + size + 0.35, 0, 90); } for (; k < chairs.Length; k++) chairs[k].Visible = false;
            wood.Boxes(Enumerable.Range(0, N).SelectMany(i => { double l = x0 + i * step; return new[] { (new V3(l + 0.1, 0, -Deep / 2 + 0.1), new V3(l + 0.25, 0.9, -Deep / 2 + 0.25)), (new V3(l + size - 0.25, 0, -Deep / 2 + 0.1), new V3(l + size - 0.1, 0.9, -Deep / 2 + 0.25)), (new V3(l + 0.1, 0, Deep / 2 - 0.25), new V3(l + 0.25, 0.9, Deep / 2 - 0.1)), (new V3(l + size - 0.25, 0, Deep / 2 - 0.25), new V3(l + size - 0.1, 0.9, Deep / 2 - 0.1)) }; }));
            cloth.Boxes(Enumerable.Range(0, N).Select(i => (new V3(x0 + i * step + 0.03, 0.9, -Deep / 2), new V3(x0 + i * step + size - 0.03, 1, Deep / 2)))); double half = Math.Max(all / 2 + 0.9, 4.4); ProbabilityStage.Fit(Scene, ProbabilityStage.Box(-half, half, 0, 1.6, -Deep / 2 - 1, Deep / 2 + 1), 0, 42); count.Text = N > 3 && !rule.Closed ? "" : $"{(One ? Long(N) : Alone(N))} chairs"; count.At = new V3(0, 0.1, -Deep / 2 - 1.6);
        }
        Action See(string say, int n, int how = 0) => () => { number.Value = n; way.Index = how; Message = say; };

        void Ask()
        {
            int d = 2 * s; string r = Sum((d, "n"), (2, "")); int need = (guests - 2 + d - 1) / d;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "The next figure", Marks = 1, Level = 1, Ask = "How many people can sit at a long table made of 4 tables?", Reply = Reply.Exact($"{Long(4)}"),
                Slips = { new Slip { Code = "ends-counted-again", Typed = () => $"{Alone(4)}", Help = "You counted the ends of every table. But where two tables touch, nobody can sit." }, new Slip { Code = "ends-left-out", Typed = () => $"{4 * d}", Help = "Don't forget the two people at the ends." } }, Working = () => new[] { $"1, 2 and 3 tables have {Long(1)}, {Long(2)} and {Long(3)} chairs. Every new table adds {d}.", $"`{Long(3)} + {d} = {Long(4)}`" }, Show = See("Count the chairs of 1, 2 and 3 tables. What is the difference each time?", 3)
            });
            Questions.Add(rule = new Question
            {
                Number = "1.2", Concept = "The rule of a pattern with a constant difference", Marks = 2, Level = 2, Ask = "Write down the general term `T_n` for the number of people at a long table made of `n` tables.", Reply = Reply.Expression(r),
                Slips = { new Slip { Code = "first-term-for-constant", Typed = () => Sum((d, "n"), (Long(1), "")), Help = $"Test your rule with `n = 1`. Do you get {Long(1)}?" }, new Slip { Code = "ends-counted-again", Typed = () => $"{d + 2}n", Help = "That counts the ends of every table. Test your rule with `n = 2`." }, new Slip { Code = "difference-and-constant-exchanged", Typed = () => Sum((2, "n"), (d, "")), Help = "The chairs that come with EVERY table belong in front of `n`." } }, Working = () => new[] { $"Every table has `2 * {s} = {d}` chairs at its long sides, and the whole table has 2 chairs at the ends.", $"`T_n = {r}`" }, Show = See("Which chairs come with every new table? Which chairs are there only once?", 2), Prove = See($"{d} chairs for each table, and 2 chairs at the ends.", 5)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "A term far away", Marks = 1, Level = 2, Ask = $"How many people can sit at a long table made of {far} tables?", Reply = Reply.Exact($"{Long(far)}"), Slips = { new Slip { Code = "ends-left-out", Typed = () => $"{d * far}", Help = "Don't forget the two people at the ends." }, new Slip { Code = "ends-counted-again", Typed = () => $"{Alone(far)}", Help = "You counted the ends of every table." } }, Working = () => new[] { $"`T_({far}) = {d}({far}) + 2 = {Long(far)}`" }, Show = See("Put the number of tables into your rule.", 6)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Use the rule backwards", Marks = 3, Level = 3, Ask = $"{guests} guests will come. At least how many tables must they push together, so that everybody has a chair?", Reply = Reply.Exact($"{need}"),
                Slips = { new Slip { Code = "rounded-down", Typed = () => $"{need - 1}", Help = $"With {need - 1} tables there are only {Long(need - 1)} chairs. Some guests have to stand." }, new Slip { Code = "not-a-whole-number", Typed = () => new Fraction(guests - 2, d).ToString(), Help = "Your equation is right. But they can't use a part of a table." }, new Slip { Code = "value-for-number", Typed = () => $"{Long(guests)}", Help = $"That is the number of chairs at {guests} tables. Here {guests} is the number of people." } }, Working = () => new[] { $"`{r} = {guests}`, so `{d}n = {guests - 2}`", $"`n = {guests - 2}/{d} = {Num((guests - 2.0) / d, 2)}`", $"They need {need} tables. Then there are {Long(need)} chairs." }, Show = See("Now you know how many chairs you need, and you must find `n`.", 6)
            });
            Questions.Add(apart = new Question
            {
                Number = "1.5", Concept = "Compare two patterns", Marks = 1, Level = 2, Ask = "Ayanda's aunt wants every table to stand alone, with a chair at both of its ends. Write down the general term `S_n` for the number of people at `n` tables.", Reply = Reply.Expression($"{d + 2}n"),
                Slips = { new Slip { Code = "ends-only-once", Typed = () => r, Help = "Now EVERY table has two ends with a chair." } }, Working = () => new[] { $"Every table has `{d} + 2 = {d + 2}` chairs: `S_n = {d + 2}n`" }, Show = See("How many chairs does each table have now?", 3, 1)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "The difference between two rules", Marks = 2, Level = 3, Ask = $"They have {more} tables. How many more people can sit when the tables stand apart than when they stand together?", Reply = Reply.Exact($"{2 * more - 2}"), Slips = { new Slip { Code = "one-table-too-many", Typed = () => $"{2 * more}", Help = "The long table also has two chairs at its ends." } }, Working = () => new[] { $"Apart: `{d + 2}({more}) = {Alone(more)}`. Together: `{d}({more}) + 2 = {Long(more)}`", $"`{Alone(more)} - {Long(more)} = {2 * more - 2}`" }, Show = See("Use both rules for the same number of tables.", 4, 1)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "A pattern as a graph", Marks = 1, Level = 3, Ask = "Ayanda draws a graph of the long table: the number of tables on the `x`-axis and the number of people on the `y`-axis. What does it look like?", Options = new[] { $"Single points on a straight line with gradient {d}", "A horizontal line", $"Single points on a straight line with gradient 2", "A curve that becomes steeper" }, Why = $"Every step of 1 table to the right goes {d} people up. There are only single points, because there is no half table.",
                Slips = { new Slip { Option = 1, Code = "horizontal-vertical", Help = "Then the number of people would always be the same." }, new Slip { Option = 2, Code = "m-and-c-exchanged", Help = "How many people come with one more table? That is the gradient." }, new Slip { Option = 3, Code = "not-a-constant-difference", Help = "Is the difference between the terms always the same?" } }, Show = See("How many people come with each new table?", 2)
            });
        }
    }
}
