using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// A tree diagram made of threads on a table. A tray at every fork shows the beads that are in the bag at that moment, so the learner sees
    /// where the numbers of the next branches come from. Bag B has an unknown number of blue beads.
    /// </summary>
    public class BeadTree : MathsProblem
    {
        const string Red = "DC2626", Blue = "2563EB", Lit = "FACC15"; const int Seats = 20;
        static readonly V3[] Trays = { new V3(-5.6, 0, 0), new V3(0, 0, 2.9), new V3(0, 0, -2.9) }, Ends = { new V3(5.75, 0, 4.35), new V3(5.75, 0, 1.45), new V3(5.75, 0, -1.45), new V3(5.75, 0, -4.35) };
        /// <summary>The threads: the two after the first tray, then two after each of the other trays. Red comes first.</summary>
        static readonly (V3 from, V3 to)[] Threads = Enumerable.Range(0, 6).Select(i => i < 2 ? (Trays[0] + new V3(1.4, 0, 0), Trays[1 + i] - new V3(1.4, 0, 0)) : (Trays[i / 2] + new V3(1.4, 0, 0), Ends[i - 2] - new V3(0.95, 0, 0))).ToArray();

        int red, blue, red2, x; Fraction both;                   // bag A, and bag B with the probability that both beads are red
        LabChoice bag, rule; LabSlider guess; readonly bool[] lit = new bool[4]; string formula;
        readonly Prop[,] beads = new Prop[3, Seats]; readonly Shape[] gone = new Shape[2], pads = new Shape[4]; readonly Sign[] branch = new Sign[6], ends = new Sign[4]; Sign count;
        Question tree, mixed, atLeast, inX, solve, order;

        public override string Id => "exam-probability-bag-tree";
        public override string Title => "Two beads from a bag";
        public override string Topic => MathsTopic.Probability;
        public override string Aim => "Use a tree diagram for two beads, with and without putting the first one back, and find an unknown number of beads.";
        public override string[] Problem => new[]
        {
            "Nomvula makes necklaces at a craft market in Durban. She takes beads from a bag without looking: first one bead, and then a second bead.",
            $"Bag A has {red} red beads and {blue} blue beads.",
            $"Bag B has {red2} red beads and `x` blue beads. She takes two beads from it and does not put the first bead back. The probability that both beads are red is `{both}`.",
            "On the table, a tray shows the beads that are in the bag each time, just before she takes a bead."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P1, question 10.2", "NSC May/June 2023 P1, question 10.1", "NSC May/June 2022 P1, question 10.3" };
        public override string Model => "Every bead in the bag has the same chance to be taken. Real beads must have the same size and feel the same for this to be true.";
        public override string[] DataSheet => new[] { "`P(A) = (n(A))/(n(S))`", "All the branches that leave one fork add up to 1." };

        protected override void Build()
        {
            int N(int a, int b) => Random.Next(a, b + 1);
            do { red = N(3, 7); blue = N(3, 7); } while (red == blue || red + blue < 8 || red + blue > 12);
            do { red2 = N(4, 9); x = N(3, 11); both = new Fraction(red2 * (red2 - 1), (red2 + x) * (red2 + x - 1)); } while (red2 + x > 18 || red2 == red || x == red2 || both.Low > 50 || both.Low * 3 > (red2 + x) * (red2 + x - 1));

            Scene.Room = "ProbabilityExamCraftTable"; bag = Choice("bag", "Bag", new[] { "Bag A", "Bag B" }, () => { Clear(); Message = Say(); }); rule = Choice("rule", "The first bead", new[] { "Stays out", "Goes back" }, () => { Clear(); Message = Say(); }); rule.Visible = () => bag.Index == 0;
            guess = Slider("x", "Your guess for `x`", 1, Seats - red2, 1, x > 6 ? 2 : 10); guess.Visible = () => bag.Index == 1;
            foreach (var t in Trays) Scene.Add("ProbabilityExamTray", t.X, 0, t.Z);
            for (int i = 0; i < 6; i++)
            {
                string ink = i % 2 == 0 ? Red : Blue; var (a, b) = Threads[i]; Scene.Shape(ink).Tube(new[] { a + V3.Up * 0.07, b + V3.Up * 0.07 }, 0.05, 6); var m = V3.Lerp(a, b, 0.5); branch[i] = Scene.Label("", m.X, 0.1, m.Z + (i % 2 == 0 ? 0.35 : -0.35)); branch[i].Pixels = 15; branch[i].Colour = i % 2 == 0 ? "B91C1C" : "1D4ED8";
                if (i < 2) { var p = V3.Lerp(a, b, 0.86); Bead(p.X, p.Z, ink).Scale = 1.5; }
            }
            for (int i = 0; i < 4; i++)
            {
                int me = i; var p = Ends[i]; pads[i] = Scene.Shape("FFFFFF", 0.1, true); pads[i].Tap = "end" + i; pads[i].Fill(new[] { p + new V3(-0.9, 0.02, -1.75), p + new V3(1.15, 0.02, -1.75), p + new V3(1.15, 0.02, 0.6), p + new V3(-0.9, 0.02, 0.6) }, V3.Up); Button("end" + i, "An end of the tree", () => lit[me] = !lit[me]).InScene = true;
                Bead(p.X - 0.35, p.Z, i < 2 ? Red : Blue).Scale = 1.5; Bead(p.X + 0.45, p.Z, i % 2 == 0 ? Red : Blue).Scale = 1.5; ends[i] = Scene.Label("", p.X + 0.1, 0.1, p.Z - 1.1); ends[i].Pixels = 15;
            }
            for (int t = 0; t < 3; t++) for (int i = 0; i < Seats; i++) { var p = Seat(t, i); beads[t, i] = Bead(p.X, p.Z, Red); }
            for (int i = 0; i < 2; i++) gone[i] = Scene.Shape(i == 0 ? Red : Blue);
            count = Scene.Label("", Trays[0].X - 0.3, 0.1, -2.4); count.Pixels = 14.5; Scene.Label("First bead", -3.9, 0.1, 3.5).Pixels = 14.5; Scene.Label("Second bead", 2.8, 0.1, 5.75).Pixels = 14.5;
            Ask(); Read("Bag", () => bag.Index == 0 ? "A" : "B"); Read("First bead", () => Back ? "goes back" : "stays out");
            Formula = () => formula ?? (bag.Index == 0 ? $"`col(F87171 ; {red})` red, `col(7DB4FF ; {blue})` blue" : $"`P(\"red, red\") = {both}`"); Message = Say();
        }
        Prop Bead(double u, double w, string ink) { var b = Scene.Add("ProbabilityExamBead", u, 0.06, w); b["Bead"].Colour = ink; return b; }
        static V3 Seat(int tray, int i) => Trays[tray] + new V3(-0.96 + i % 5 * 0.48, 0, 0.72 - i / 5 * 0.48);
        string Say() => bag.Index == 1 ? "The slider is your guess for `x`. Look at the tray on the left, and then at the other two trays." : Back ? "The first bead goes back into the bag. Compare the three trays." : "The first bead stays out. Compare the tray on the left with the other two trays: what is different?";

        // ---- the tree
        bool Back => bag.Index == 0 && rule.Index == 1;
        int Reds => bag.Index == 0 ? red : red2;
        int Blues => bag.Index == 0 ? blue : (int)guess.Value;
        /// <summary>The numbers of red and blue beads in a tray: 0 before the first bead, 1 after a red bead and 2 after a blue bead.</summary>
        (int red, int blue) In(int tray) => (Reds - (tray == 1 && !Back ? 1 : 0), Blues - (tray == 2 && !Back ? 1 : 0));
        /// <summary>The probability on a branch, not simplified: only what the learner knows by now.</summary>
        string OnBranch(int i)
        {
            int fork = i / 2; var (r, b) = In(fork);
            if (bag.Index == 0 ? tree.Closed : solve.Closed) return $"`{(i % 2 == 0 ? r : b)}/{r + b}`"; if (bag.Index == 0 || !inX.Closed) return "?";
            return $"`{(i % 2 == 0 ? $"{r}" : fork == 2 ? "(x - 1)" : "x")}/({Plus(fork == 0 ? red2 : red2 - 1)})`";
        }
        string AtEnd(int i) { if (!(bag.Index == 1 ? order.Closed : Back ? atLeast.Closed : mixed.Closed)) return ""; var (r, b) = In(0); var (r2, b2) = In(1 + i / 2); return $"`{(i < 2 ? r : b) * (i % 2 == 0 ? r2 : b2)}/{(r + b) * (r2 + b2)}`"; }
        static string Plus(int k) => Sum((1, "x"), (k, ""));

        string drawn = "";
        protected override void Pose(double dt)
        {
            Fit(Scene, Box(-7.2, 7, 0, 0, -6.1, 6), 0, 68, 60, 54, 4); count.Text = bag.Index == 0 ? $"{red} red, {blue} blue" : solve.Closed ? $"{red2} red, {Blues} blue" : $"{red2} red, `x` blue";
            for (int i = 0; i < 6; i++) branch[i].Text = OnBranch(i);
            for (int i = 0; i < 4; i++) { string t = AtEnd(i); ends[i].Text = t; ends[i].Visible = t != ""; pads[i].Colour = lit[i] ? Lit : "FFFFFF"; pads[i].Alpha = lit[i] ? 0.8 : 0.35; }
            string key = $"{Reds} {Blues} {Back}"; if (key == drawn) return; drawn = key; int all = Reds + Blues;
            for (int t = 0; t < 3; t++) for (int i = 0; i < Seats; i++) { beads[t, i].Visible = i < all && (Back || t == 0 || i != Taken(t)); beads[t, i]["Bead"].Colour = i < Reds ? Red : Blue; }
            for (int t = 1; t < 3; t++) { gone[t - 1].Visible = !Back; var p = Seat(t, Taken(t)); gone[t - 1].Tube(Enumerable.Range(0, 17).Select(k => p + new V3(0.16 * Math.Cos(k * Math.PI / 8), 0.08, 0.16 * Math.Sin(k * Math.PI / 8))).ToArray(), 0.018, 5); }
        }
        /// <summary>The seat that is empty when the first bead stays out: the last red one, or the last blue one.</summary>
        int Taken(int tray) => tray == 1 ? Reds - 1 : Reds + Blues - 1;

        void Clear() { for (int i = 0; i < 4; i++) lit[i] = false; formula = null; }
        Action Look(int which, bool back, string say, Func<int, bool> shade = null, string form = null, bool right = false) => () => { bag.Index = which; if (which == 0) rule.Index = back ? 1 : 0; Clear(); for (int i = 0; i < 4; i++) lit[i] = shade != null && shade(i); formula = form; if (right) guess.Value = x; Message = say; };

        // ---- the questions
        void Ask()
        {
            int n = red + blue, m = n * (n - 1); string Part(int a, int of) => $"{a}/{of}{(new Fraction(a, of).Low < of ? $" = {new Fraction(a, of)}" : "")}";
            Gap Pair(string help, params (int r, int b, int of)[] all) => new Gap(all.Select(p => $"`{p.r}/{p.of}` and `{p.b}/{p.of}`").ToArray()) { Help = help };
            Questions.Add(tree = new Question
            {
                Number = "1.1", Concept = "Complete a tree diagram", Marks = 3, Level = 2, Ask = "Nomvula takes two beads from bag A. She does not put the first bead back. Complete the tree diagram.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Fork of the tree", "`P(\"red\")` and `P(\"blue\")`" }, Rows = new[] { "First bead | [0]", "Second bead, after a red bead | [1]", "Second bead, after a blue bead | [2]" },
                    All = new[] { Pair("How many of all the beads are red?", (red, blue, n), (blue, red, n), (red, blue, n - 1), (red - 1, blue, n)), Pair("One red bead is out of the bag. Count what is left.", (red - 1, blue, n - 1), (red, blue, n), (red - 1, blue, n), (red, blue - 1, n - 1)), Pair("One blue bead is out of the bag. Count what is left.", (red, blue - 1, n - 1), (red, blue, n), (red, blue - 1, n), (red - 1, blue, n - 1)) }
                },
                Why = $"After the first bead there are only {n - 1} beads in the bag. If a red bead came out, {red - 1} red beads are left. If a blue bead came out, {blue - 1} blue beads are left. The two branches at each fork add up to 1.",
                Show = Look(0, false, "The three trays are the three forks of the tree. Count the beads in each tray."), Prove = Look(0, false, "The empty ring in a tray is the bead that she took. It changes the numbers on the next two branches.")
            });
            Questions.Add(mixed = new Question
            {
                Number = "1.2", Concept = "One of each, without putting back", Marks = 3, Level = 2, Ask = "Calculate the probability that Nomvula takes one red bead and one blue bead from bag A, if she does not put the first bead back.", Reply = Reply.Exact(new Fraction(2 * red * blue, m), rounded: 2),
                Slips = { new Slip { Code = "one-order-only", Typed = () => new Fraction(red * blue, m).ToString(), Help = "Which colour comes first? There is more than one way." }, new Slip { Code = "put-back", Typed = () => new Fraction(2 * red * blue, n * n).ToString(), Help = "The first bead stays out. How many beads are in the bag for the second one?" } },
                Working = () => new[] { $"Red, then blue: `{red}/{n} * {blue}/{n - 1}`", $"Blue, then red: `{blue}/{n} * {red}/{n - 1}`", $"`P = {red * blue}/{m} + {blue * red}/{m} = {Part(2 * red * blue, m)}`" },
                Show = Look(0, false, "Tap the ends of the tree with one red and one blue bead. How do you get the probability of one end?"), Prove = Look(0, false, "Multiply along the branches to each yellow end. Then add the two ends.", i => i == 1 || i == 2, $"`{red * blue}/{m} + {red * blue}/{m} = {Part(2 * red * blue, m)}`")
            });
            Questions.Add(atLeast = new Question
            {
                Number = "1.3", Concept = "At least one, with putting back", Marks = 3, Level = 3, Uses = new[] { "rule" }, Ask = "Now Nomvula puts the first bead back into bag A before she takes the second bead. Calculate the probability that at least one of the two beads is blue.", Reply = Reply.Exact(new Fraction(n * n - red * red, n * n), rounded: 2),
                Slips = { new Slip { Code = "not-put-back", Typed = () => new Fraction(m - red * (red - 1), m).ToString(), Help = "The first bead goes back now. How many beads are in the bag for the second one?" }, new Slip { Code = "exactly-one", Typed = () => new Fraction(2 * red * blue, n * n).ToString(), Help = "\"At least one\" means one or two." }, new Slip { Code = "both-only", Typed = () => new Fraction(blue * blue, n * n).ToString(), Help = "That is the probability that both beads are blue." }, new Slip { Code = "complement-forgotten", Typed = () => new Fraction(red * red, n * n).ToString(), Help = "That is the probability of no blue bead." } },
                Working = () => new[] { $"`P(\"at least one blue\") = 1 - P(\"red, red\")`", $"`= 1 - {red}/{n} * {red}/{n}`", $"`= {Part(n * n - red * red, n * n)}`" },
                Show = Look(0, true, "The first bead goes back now. Compare the three trays. Which ends of the tree have a blue bead, and which end has none?"), Prove = Look(0, true, "Three ends have a blue bead. It is quicker to take the other end away from 1.", i => i > 0, $"`1 - {red * red}/{n * n} = {Part(n * n - red * red, n * n)}`")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "When two draws are independent", Marks = 1, Level = 1, Uses = new[] { "rule" }, Ask = "`A` is the event that the first bead is red, and `B` is the event that the second bead is red. When are `A` and `B` independent?",
                Options = new[] { "Only if the first bead goes back.", "Only if the first bead stays out.", "In both cases, because she does not look.", "Never, because both beads come from the same bag." },
                Why = $"If the first bead goes back, the probability that the second bead is red is `{red}/{n}`, whatever the first bead was. If it stays out, this probability depends on the first bead.",
                Slips = { new Slip { Option = 1, Code = "independent-reversed", Help = "Then the first bead changes what is left in the bag." }, new Slip { Option = 2, Code = "random-is-independent", Help = "Random is not the same as independent." }, new Slip { Option = 3, Code = "same-bag", Help = "What matters is if the first bead changes the probability of the second one." } },
                Show = Look(0, false, "Change the rule for the first bead. Does the first colour change the numbers in the next tray?"), Prove = Look(0, true, "Now all three trays are the same. The second bead does not depend on the first one.")
            });
            int k = red2, w = k * (k - 1), all = k + x, under = all * (all - 1); string first = Plus(k), next = Plus(k - 1);
            Questions.Add(inX = new Question
            {
                Number = "1.5.1", Concept = "A probability in terms of x", Marks = 2, Level = 3, Ask = "Nomvula takes two beads from bag B and does not put the first bead back. Write down the probability that both beads are red, in terms of `x`.", Reply = Reply.Expression($"{w}/(({first})({next}))"),
                Slips = { new Slip { Code = "put-back", Typed = () => $"{k * k}/({first})^2", Help = "The first bead stays out of the bag." }, new Slip { Code = "total-not-changed", Typed = () => $"{w}/({first})^2", Help = "How many beads are left in the bag for the second one?" }, new Slip { Code = "red-not-changed", Typed = () => $"{k * k}/(({first})({next}))", Help = "How many red beads are left after the first red one?" } },
                Working = () => new[] { $"First bead red: `{k}/({first})`. Second bead red: `{k - 1}/({next})`", $"`P(\"red, red\") = {k}/({first}) * {k - 1}/({next})`" },
                Show = Look(1, false, "How many beads are in the tray on the left, in terms of `x`? And in the tray after a red bead?", i => i == 0), Prove = Look(1, false, "The branches of bag B have their probabilities now, in terms of `x`.", i => i == 0, $"`P(\"red, red\") = {k}/({first}) * {k - 1}/({next})`")
            });
            Questions.Add(solve = new Question
            {
                Number = "1.5.2", Concept = "Find the unknown number of beads", Marks = 4, Level = 4, Uses = new[] { "x" }, Ask = "Calculate the value of `x`, the number of blue beads in bag B.", Reply = Reply.Exact($"{x}"),
                Slips = { new Slip { Code = "total-for-blue", Typed = () => $"{all}", Help = "That is the number of all the beads in bag B." }, new Slip { Code = "negative-root", Typed = () => $"-{all + k - 1}", Help = "Can there be a negative number of beads?" } },
                Working = () => new[] { $"`{w}/(({first})({next})) = {both}`", $"`({first})({next}) = {under}`, so `{Poly("x", 1, 2 * k - 1, w - under)} = 0`", $"`(x - {x})(x + {all + k - 1}) = 0`", $"`x = {x}`, because `x` can't be negative" },
                Show = Look(1, false, $"The end with two red beads has the probability `{both}`. Write an equation with your answer to 1.5.1.", i => i == 0), Prove = Look(1, false, $"With {x} blue beads there are {all} beads in the bag, and then {all - 1}.", i => i == 0, $"`{k}/{all} * {k - 1}/{all - 1} = {w}/{under} = {both}`", true)
            });
            Questions.Add(order = new Question
            {
                Number = "1.5.3", Concept = "First blue, then red", Marks = 2, Level = 2, Ask = "Calculate the probability that the first bead from bag B is blue and the second bead is red.", Reply = Reply.Exact(new Fraction(x * k, under), rounded: 2),
                Slips = { new Slip { Code = "both-orders", Typed = () => new Fraction(2 * x * k, under).ToString(), Help = "The question gives the order: first blue, then red." }, new Slip { Code = "put-back", Typed = () => new Fraction(x * k, all * all).ToString(), Help = "The first bead stays out of the bag." }, new Slip { Code = "red-not-kept", Typed = () => new Fraction(x * (k - 1), under).ToString(), Help = "The first bead was blue. How many red beads are still in the bag?" } },
                Follow = () => solve.Missed && solve.TypedValue is double v && v == Math.Floor(v) && v > 0 && v < 1000 ? Reply.Exact(new Fraction((long)v * k, ((long)v + k) * ((long)v + k - 1)), rounded: 2) : null,
                Working = () => new[] { $"`P(\"blue, red\") = {x}/{all} * {k}/{all - 1}`", $"`= {Part(x * k, under)}`" },
                Show = Look(1, false, "Follow the blue thread first, and then the red one. All the red beads are still in the tray there."), Prove = Look(1, false, "Multiply along the two branches to the yellow end.", i => i == 2, $"`{x}/{all} * {k}/{all - 1} = {Part(x * k, under)}`", true)
            });
        }
    }
}
