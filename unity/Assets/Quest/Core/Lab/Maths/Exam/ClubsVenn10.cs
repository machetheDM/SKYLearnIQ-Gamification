using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 1, probability. A class's soccer players and choir singers go in a Venn diagram: the learner finds the number
    /// in both, then probabilities from the diagram, the addition rule, mutually exclusive and complementary events, and the relative
    /// frequency of a spinner. The board shows the Venn diagram, with its counts shown as the learner answers, or the spinner's results.
    /// </summary>
    public class ClubsVenn10 : MathsProblem, IGrade10
    {
        enum View { Venn, Spinner }
        int sOnly, cOnly, both, neither, all, g10, h100, spins, red; View view; int lit = -1;
        Plane plane; Outline box, ringS, ringC, barRed, barOther; readonly Name[] counts = new Name[4]; Name nameS, nameC, nameU, nRed, nOther;
        Question bothQ;

        public override string Id => "exam-g10-probability-clubs-venn";
        public override string Title => "Soccer and choir";
        public override string Topic => "Probability";
        public override string Aim => "Put a class's soccer players and singers in a Venn diagram, and read probabilities from it. Then use the rules for events and a spinner's results.";
        int S => sOnly + both; int C => cOnly + both; double G => g10 / 10.0; double H => h100 / 100.0;
        public override string[] Problem => new[]
        {
            $"A Grade 10 class in Mthatha has {all} learners. {S} of them play soccer (S), {C} sing in the choir (C), and {neither} do neither.",
            $"In another experiment, events G and H have P(G) = {Fixed(G, 1)}, P(H) = {Fixed(H, 2)} and P(G or H) = {Fixed(G + H, 2)}.",
            $"A learner spins a spinner {spins} times, and it lands on red {red} times."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P1, question 7", "NW November 2024 Grade 10 P1 (a diagram of two events, and the rules of probability)", "Johan Jurgens HS November 2025 Grade 10 P1 (complementary and mutually exclusive events)" };
        public override string Model => "Every learner is either in the class list once or not at all: nobody is counted twice.";
        public override string[] DataSheet => new[] { "P(A or B) = P(A) + P(B) − P(A and B)", "P(not A) = 1 − P(A)" };

        protected override void Build()
        {
            do { sOnly = 5 + Random.Next(8); cOnly = 5 + Random.Next(8); both = 3 + Random.Next(6); neither = 2 + Random.Next(5); } while (sOnly == cOnly || both == neither);
            all = sOnly + cOnly + both + neither; g10 = 2 + Random.Next(4); do h100 = 5 * (3 + Random.Next(8)); while (g10 * 10 + h100 >= 95 || h100 == g10 * 10 || h100 == 50); spins = 50; red = 12 + Random.Next(14);
            Scene.Room = "ProbabilityStore";
            plane = new Plane(Scene, -7, 7, -4.5, 4.5, 0.9, 0.9, new V3(0, 4.6, 0)) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.97 };
            box = plane.Polygon("0F172A", null, (-6.6, -4.1), (6.6, -4.1), (6.6, 4.1), (-6.6, 4.1)); box.Pixels = 3;
            ringS = plane.Circle("15803D", -1.6, 0, 3, "BBF7D0"); ringS.Alpha = 0.35; ringS.Pixels = 4; ringC = plane.Circle("7E22CE", 1.6, 0, 3, "E9D5FF"); ringC.Alpha = 0.35; ringC.Pixels = 4;
            var at = new[] { (-3, 0.0), (0, 0.0), (3, 0.0), (5.3, -3.3) }; for (int i = 0; i < 4; i++) { counts[i] = plane.Name("", at[i].Item1, at[i].Item2, 0); counts[i].Fixed = true; counts[i].Middle = true; counts[i].Pixels = 22; }
            nameS = plane.Name("S", -3.6, 3.3, 0, "15803D"); nameC = plane.Name("C", 3.6, 3.3, 0, "7E22CE"); nameU = plane.Name("class", -5.5, -3.5, 0); foreach (var n in new[] { nameS, nameC, nameU }) { n.Fixed = true; n.Pixels = 20; }
            barRed = plane.Polygon("B91C1C", "F87171", (0, 0)); barRed.Alpha = 0.85; barOther = plane.Polygon("334155", "CBD5E1", (0, 0)); barOther.Alpha = 0.85;
            nRed = plane.Name("", 0, 0, 90, "B91C1C"); nOther = plane.Name("", 0, 0, 90, "334155"); nRed.Fixed = nOther.Fixed = true; nRed.Pixels = nOther.Pixels = 16;
            Ask();
            Formula = () => view == View.Venn ? $"{all} learners" : $"{spins} spins";
            Message = "The class is the rectangle. Where do the learners who do both go?";
        }

        protected override void Pose(double dt)
        {
            plane.Fill(64, 62); bool v = view == View.Venn;
            box.Visible = ringS.Visible = ringC.Visible = nameS.Visible = nameC.Visible = nameU.Visible = v; foreach (var n in counts) n.Visible = v;
            barRed.Visible = barOther.Visible = nRed.Visible = nOther.Visible = !v;
            int[] n4 = { sOnly, both, cOnly, neither }; bool known = bothQ.Closed;
            for (int i = 0; i < 4; i++) { counts[i].Text = known ? n4[i].ToString() : i == 1 ? "`x`" : i == 0 ? $"`{S} - x`" : i == 2 ? $"`{C} - x`" : $"{neither}"; counts[i].Colour = lit == i || lit == 9 && i < 3 ? "DC2626" : "0F172A"; counts[i].Pixels = lit == i || lit == 9 && i < 3 ? 26 : 22; }
            if (!v)
            {
                double w = 12.0 / spins, r = red * w; barRed.To((-6, -1), (-6 + r, -1), (-6 + r, 1.5), (-6, 1.5)); barOther.To((-6 + r, -1), (6, -1), (6, 1.5), (-6 + r, 1.5)); barRed.Closed = barOther.Closed = true;
                nRed.To(-6 + r / 2, 2.1); nRed.Text = $"red {red}"; nOther.To(-6 + r + (12 - r) / 2, 2.1); nOther.Text = $"not red {spins - red}";
            }
        }

        Action Look(View to, string say, int light = -1) => () => { view = to; lit = light; Message = say; };

        void Ask()
        {
            Questions.Add(bothQ = new Question
            {
                Number = "1.1", Concept = "The number in both sets", Marks = 3, Level = 2, Ask = "Let `x` be the number of learners who play soccer and sing in the choir. Calculate `x`.", Reply = Reply.Exact(both.ToString()),
                Slips = { new Slip { Code = "neither-left-out", Typed = () => (S + C - all).ToString(), Help = $"The {neither} learners who do neither are also in the class." } },
                Working = () => new[] { $"`({S} - x) + x + ({C} - x) + {neither} = {all}`", $"`{S + C + neither} - x = {all}`", $"`x = {both}`" },
                Show = Look(View.Venn, "The learners in the middle are in both circles. Add up the four parts of the rectangle.", 1), Prove = Look(View.Venn, $"The four parts add up to {all}.", 9)
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "A probability from a Venn diagram", Marks = 2, Level = 1, Ask = "A learner is chosen at random. What is the probability that the learner plays soccer but does not sing in the choir?", Reply = Reply.Exact(new Fraction(sOnly, all).ToString()),
                Slips = { new Slip { Code = "all-of-S", Typed = () => $"{S}/{all}", Help = "That counts the choir singers who play soccer too. Use only the part of S outside C." } },
                Working = () => new[] { $"P(S and not C) = `{sOnly}/{all}`" },
                Show = Look(View.Venn, "Which part of the diagram is in S but not in C?", 0)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "The addition rule", Marks = 2, Level = 2, Ask = "What is the probability that the learner plays soccer or sings in the choir?", Reply = Reply.Exact(new Fraction(S + C - both, all).ToString()),
                Slips = { new Slip { Code = "both-counted-twice", Typed = () => $"{S + C}/{all}", Help = "The learners in the middle are in both circles. Count them once." } },
                Working = () => new[] { $"P(S or C) = `{S}/{all} + {C}/{all} - {both}/{all}`", $"`= {S + C - both}/{all}`" },
                Show = Look(View.Venn, "Everyone inside a circle plays soccer or sings, or both.", 9)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "The complement of an event", Marks = 2, Level = 2, Ask = "What is the probability that the learner does neither?", Reply = Reply.Exact(new Fraction(neither, all).ToString()),
                Slips = { new Slip { Code = "both-instead", Typed = () => $"{both}/{all}", Help = "Neither means outside both circles." } },
                Working = () => new[] { $"P(neither) = 1 − P(S or C) = `{neither}/{all}`" },
                Show = Look(View.Venn, "Where are the learners who do neither?", 3)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Mutually exclusive events", Marks = 2, Level = 3, Ask = "Calculate P(G and H). What does your answer tell you about G and H?", Reply = Reply.Exact("0"),
                Slips = { new Slip { Code = "multiplied", Typed = () => Fixed(G * H, 3), Help = "Use the addition rule: P(G and H) = P(G) + P(H) − P(G or H)." } },
                Working = () => new[] { $"P(G and H) = `{Fixed(G, 1)} + {Fixed(H, 2)} - {Fixed(G + H, 2)} = 0`", "G and H are mutually exclusive: they cannot happen together." }
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Complementary events", Marks = 1, Level = 1, Ask = "Write down P(not H).", Reply = Reply.Exact(Fixed(1 - H, 2)),
                Slips = { new Slip { Code = "same", Typed = () => Fixed(H, 2), Help = "P(not H) = 1 − P(H)." } },
                Working = () => new[] { $"P(not H) = `1 - {Fixed(H, 2)} = {Fixed(1 - H, 2)}`" }
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Relative frequency", Marks = 1, Level = 1, Ask = "Write down the relative frequency of red, as a decimal.", Reply = Reply.Exact(Fixed(red / (double)spins, 2)),
                Slips = { new Slip { Code = "upside-down", Typed = () => Fixed(spins / (double)red, 2), Help = "Relative frequency is the number of reds out of the number of spins." } },
                Working = () => new[] { $"`{red}/{spins} = {Fixed(red / (double)spins, 2)}`" },
                Show = Look(View.Spinner, "The red part of the bar is the reds, out of all the spins.")
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Predict with relative frequency", Marks = 2, Level = 2, Ask = "About how many times should the spinner land on red in 300 spins?", Reply = Reply.Exact((red * 6).ToString()),
                Slips = { new Slip { Code = "added", Typed = () => (red + 250).ToString(), Help = "Use the relative frequency: multiply it by 300." } },
                Working = () => new[] { $"`{Fixed(red / (double)spins, 2)} xx 300 = {red * 6}`" }
            });
        }
    }
}
