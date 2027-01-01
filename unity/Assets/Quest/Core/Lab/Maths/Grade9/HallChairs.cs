using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A school concert, in words that become equations: three rows of chairs with x, x + a and 2x chairs, a stage with a known area of which one side is longer
    /// than the other, and the tickets of adults and learners.
    /// </summary>
    public class HallChairs : MathsProblem
    {
        const double Gap = 0.62, Size = 0.66; int x, a, total, w, more, area, adults, tickets, big, small, money, about; LabSlider first; readonly Prop[] chairs = new Prop[66]; readonly Sign[] rows = new Sign[3]; Sign front, side; Shape stage; Question third, equation, solve, longest, width;

        public override string Id => "exam-equations-hall";
        public override string Title => "Chairs for the concert";
        public override string Topic => Grade9Maths.Equations;
        public override int SchoolGrade => 9;
        public override string Aim => "Turn sentences into equations, solve them, and test if the answer makes sense.";
        public override string[] Problem => new[]
        {
            "The learners of a school in Thohoyandou get the hall ready for a concert.",
            $"They put {total} chairs in three rows. There are `x` chairs in the first row. The second row has {a} more chairs than the first row, and the third row has twice as many chairs as the first row.",
            $"The stage is a rectangle with an area of {area} m². It is {more} m longer than it is wide.",
            $"They sell {tickets} tickets for R{money} altogether. A ticket for an adult costs R{big}, and a ticket for a learner costs R{small}."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P1, question 48", "GEC 2025 P1, question 63", "GEC 2024 P1, question 62" };
        public override string Model => "The chairs of a row almost touch each other. In a real hall there must be open paths, so that people can leave quickly.";
        public override string[] DataSheet => new[] { "Choose a letter for ONE number that you don't know. Write the other numbers with the same letter.", "Test your answer in the sentences, and not only in your equation." };
        string Free => "Change the number of chairs in the first row. The other rows follow the sentences.";

        protected override void Build()
        {
            int R(int m, int n) => Random.Next(m, n + 1); do { x = R(6, 11); a = R(2, 7); } while (a == x); total = 4 * x + a; do { w = R(3, 8); more = R(2, 6); } while (w == more || w + more == x); area = w * (w + more); do { big = 10 * R(4, 8); small = 10 * R(1, 3); tickets = 10 * R(8, 16); adults = R(15, 60); } while (adults * 2 > tickets || tickets - adults == adults); money = big * adults + small * (tickets - adults);
            Scene.Room = "ProbabilityHall"; for (int i = 0; i < chairs.Length; i++) { chairs[i] = Scene.Add("ProbabilityChair"); chairs[i].Scale = Size; } for (int i = 0; i < 3; i++) { rows[i] = Scene.Label("", 0, 0, 0, 0.3, "1D4ED8"); rows[i].Pixels = 16; } front = Scene.Label("", 0, 0, 0, 0.3, "B45309"); side = Scene.Label("", 0, 0, 0, 0.3, "B45309"); front.Pixels = side.Pixels = 16; stage = Scene.Shape("8B5A2B");
            first = Slider("first", "Chairs in the first row", 3, 14, 1, 5, "", () => { about = 0; Message = Free; }); first.Visible = () => about != 5; Ask();
            Read("First row", () => about == 5 ? "–" : Num(first.Value, 0)); ReadAfter(solve, "Chairs together", () => about == 5 ? "–" : Num(4 * first.Value + a, 0)); Formula = () => about == 5 ? $"`\"area\" = {area}` m²" : $"`x + (x + {a}) + {(third.Closed ? "2x" : "?")} = {total}`"; Message = Free;
        }

        protected override void Pose(double dt)
        {
            bool plan = about == 5; int n = (int)first.Value, k = 0; var many = new[] { n, n + a, 2 * n };
            for (int r = 0; r < 3; r++) { double z = -3.2 + r * 2.7, wide = many.Max() * Gap * Fit(many); for (int i = 0; i < many[r] && k < chairs.Length; i++) { var c = chairs[k++]; c.Visible = !plan; c.At = new V3((i - (many[r] - 1) / 2.0) * Gap * Fit(many), 0, z); c.Scale = Size * Fit(many); } rows[r].Visible = !plan; rows[r].Text = r == 0 ? "`x`" : r == 1 ? $"`x + {a}`" : third.Closed ? "`2x`" : "?"; rows[r].At = new V3(-wide / 2 - 0.9, 0.5, z); }
            for (; k < chairs.Length; k++) chairs[k].Visible = false; double one = 9.0 / (w + more); double l = (w + more) * one / 2, d = w * one / 2; stage.Visible = front.Visible = side.Visible = plan; stage.Boxes(new[] { (new V3(-l, 0, -d), new V3(l, 0.4, d)) }); front.Text = width.Closed ? $"{w + more} m" : $"`x + {more}`"; side.Text = width.Closed ? $"{w} m" : "`x`"; front.At = new V3(0, 0.5, -d - 0.6); side.At = new V3(l + 0.7, 0.5, 0);
            double half = many.Max() * Gap * Fit(many) / 2, sign = 1.7; ProbabilityStage.Fit(Scene, plan ? ProbabilityStage.Box(-l - 0.4, l + 1.5, 0, 0.8, -d - 1, d) : ProbabilityStage.Box(-half - sign, half + 0.4, 0, 1, -3.8, 2.8), 0, plan ? 55 : 32);
        }
        /// <summary>Long rows stand closer together, so that they fit into the hall.</summary>
        static double Fit(int[] many) => Math.Min(1, 20.0 / many.Max());
        Action Look(int question, string say, int chairs1 = 5) => () => { first.Value = chairs1; about = question; Message = say; };

        void Ask()
        {
            Questions.Add(third = new Question
            {
                Number = "1.1", Concept = "Write words with x", Marks = 1, Level = 1, Ask = "Write the number of chairs in the third row in terms of `x`.", Reply = Reply.Expression("2x"),
                Slips = { new Slip { Code = "more-for-times", Typed = () => "x + 2", Help = "That is two more chairs. Twice as many means two times." }, new Slip { Code = "square-for-double", Typed = () => "x^2", Help = "x² is x times x. Twice as many means two times." }, new Slip { Code = "wrong-row", Typed = () => $"2(x + {a})", Help = "Compare the third row with the FIRST row." } }, Working = () => new[] { "Twice as many as `x` is `2x`." }, Show = Look(1, "Look at the first row and at the last row.")
            });
            Questions.Add(equation = new Question
            {
                Number = "1.2", Concept = "Turn words into an equation", Marks = 2, Level = 3, Ask = $"Write an equation in `x` that says that there are {total} chairs altogether.", Reply = Reply.Equation($"x + (x + {a}) + 2x = {total}"),
                Slips = { new Slip { Code = "row-left-out", Typed = () => $"x + (x + {a}) = {total}", Help = "How many rows are there?" }, new Slip { Code = "first-row-left-out", Typed = () => $"(x + {a}) + 2x = {total}", Help = "The first row has chairs too." }, new Slip { Code = "extra-chairs-left-out", Typed = () => $"x + x + 2x = {total}", Help = $"Where are the {a} extra chairs of the second row?" } },
                Working = () => new[] { $"`x + (x + {a}) + 2x = {total}`" }, Show = Look(2, "The three rows together are all the chairs.")
            });
            Questions.Add(solve = new Question
            {
                Number = "1.3", Concept = "Solve a linear equation", Marks = 2, Level = 2, Ask = "How many chairs are in the first row?", Reply = Reply.Exact($"{x}"),
                Slips = { new Slip { Code = "added-not-subtracted", Typed = () => new Fraction(total + a, 4).ToString(), Help = $"Which step undoes + {a}?" }, new Slip { Code = "extra-chairs-left-out", Typed = () => new Fraction(total, 4).ToString(), Help = $"Take away the {a} extra chairs first." }, new Slip { Code = "three-not-four", Typed = () => new Fraction(total - a, 3).ToString(), Help = "How many times does x stand on the left side? 2x counts as two." } },
                Working = () => new[] { $"`4x + {a} = {total}`", $"`4x = {total - a}`, so `x = {x}`" }, Show = Look(3, "Add the three rows first. How many times do you see `x`?"), Prove = Look(3, $"{x} + {x + a} + {2 * x} = {total} chairs.", x)
            });
            Questions.Add(longest = new Question
            {
                Number = "1.4", Concept = "Answer the question that is asked", Marks = 1, Level = 2, Ask = "How many chairs are in the third row?", Reply = Reply.Exact($"{2 * x}"), Follow = () => { if (!solve.Missed) return null; double v = solve.TypedValue; return double.IsNaN(v) || v <= 0 || v == x ? null : Reply.Exact(Num(2 * v)); },
                Slips = { new Slip { Code = "second-row", Typed = () => $"{x + a}", Help = "That is the second row." }, new Slip { Code = "gave-x", Typed = () => $"{x}", Help = "That is the first row." } }, Working = () => new[] { $"`2x = 2({x}) = {2 * x}`" }, Show = Look(4, "`x` is the first row only. Put it into the words of the third row.")
            });
            Questions.Add(width = new Question
            {
                Number = "1.5", Concept = "An area that leads to a quadratic equation", Marks = 4, Level = 3, Unit = "m", Ask = $"The stage is `x` metres wide, and {more} m longer than it is wide. Its area is {area} m². Calculate how wide it is. Solve an equation.", Reply = Reply.Exact($"{w}"),
                Slips = { new Slip { Code = "negative-length", Typed = () => $"{-(w + more)}", Help = "That number solves the equation too. But can a stage have such a width?" }, new Slip { Code = "length-for-width", Typed = () => $"{w + more}", Help = "That is the length. How wide is the stage?" }, new Slip { Code = "perimeter-for-area", Typed = () => new Fraction(area - 2 * more, 4).ToString(), Help = "You added the sides. The area is length times width." } },
                Working = () => new[] { $"`x(x + {more}) = {area}`", $"`{Poly("x", 1, more, -area)} = 0`", $"`({Sum((1, "x"), (w + more, ""))})({Sum((1, "x"), (-w, ""))}) = 0`", $"`x = {-(w + more)}` or `x = {w}`. A width can't be negative, so the stage is {w} m wide." }, Show = Look(5, "Write the length with `x`. Then length times width gives the area."), Prove = Look(5, $"{w} m times {w + more} m is {area} m².")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "One letter for two unknown numbers", Marks = 4, Level = 4, Ask = $"How many tickets for adults did they sell? (There are {tickets} tickets for R{money} altogether. An adult pays R{big}, and a learner R{small}.)", Reply = Reply.Exact($"{adults}"),
                Slips = { new Slip { Code = "learners-for-adults", Typed = () => $"{tickets - adults}", Help = "Those are the learners. How many adults are there?" }, new Slip { Code = "same-number-of-each", Typed = () => new Fraction(money, big + small).ToString(), Help = $"You took the same number of adults and learners. If a of the {tickets} tickets are for adults, how many are for learners?" } },
                Working = () => new[] { $"Let there be `a` adults. Then there are `{tickets} - a` learners.", $"`{big}a + {small}({tickets} - a) = {money}`", $"`{big - small}a = {money - small * tickets}`", $"`a = {adults}`" }
            });
        }
    }
}
