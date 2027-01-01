using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, probability with two events. The tuck shop asks a group of learners whether they bought chips (C) and juice (J) at
    /// break. The learner fills a Venn diagram from the survey, and reads the probabilities from it: the addition rule, mutually exclusive
    /// events and complementary events. Grade 10 has two events and no independence.
    /// </summary>
    public class TuckShopVenn : MathsActivity, IGrade10
    {
        const string InkC = "D97706", InkJ = "2563EB", Ink = "0F172A";
        class Survey { public int C, J, Both, All; public string Ask; public int OnlyC => C - Both; public int OnlyJ => J - Both; public int Neither => All - C - J + Both; }
        Survey[] rounds; int round; bool asked; Survey shown;
        Plane plane; Outline box, ringC, ringJ; readonly Name[] counts = new Name[4]; Name nameC, nameJ, nameS;
        LabSlider onlyC, both, onlyJ, neither;

        public override string Id => "tuck-shop-venn";
        public override string Title => "The tuck shop survey";
        public override string Topic => "Probability";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Fill a Venn diagram from a survey at the tuck shop, and use it to find out why `P(C \"or\" J) = P(C) + P(J) - P(C \"and\" J)`.";
        public override string[] Method => new[]
        {
            "The tuck shop asked learners what they bought at break: C is chips and J is juice.",
            "Put the right number of learners in each part of the Venn diagram with the sliders. Start in the middle, with the learners who bought both.",
            "Record when the diagram fits the survey. Three surveys make the round.",
            "Then answer the questions. One learner from the survey is chosen at random."
        };
        public override string Model => "Each learner in the survey has the same chance to be chosen. The size of a ring means nothing: only the numbers count.";
        public override string[] DataSheet => new[] { "`P(A) = (n(A))/(n(S))`", "`P(A \"or\" B) = P(A) + P(B) - P(A \"and\" B)`", "Mutually exclusive: `P(A \"and\" B) = 0`. Complementary: `P(\"not\" A) = 1 - P(A)`." };

        Survey Make(int kind)
        {
            while (true)
            {
                var s = new Survey { All = new[] { 30, 32, 36, 40 }[Random.Next(4)] }; s.Both = kind == 1 ? 0 : 3 + Random.Next(6); s.C = s.Both + 4 + Random.Next(9); s.J = s.Both + 4 + Random.Next(9);
                if (s.Neither < 2 || s.C == s.J) continue;
                s.Ask = kind == 0 ? $"{s.All} learners: {s.C} bought chips, {s.J} bought juice and {s.Both} bought both."
                    : kind == 1 ? $"{s.All} learners: {s.C} bought chips and {s.J} bought juice. Nobody bought both, because the two queues were in different places."
                    : $"{s.All} learners: {s.OnlyC} bought only chips, {s.OnlyJ} bought only juice, and {s.Neither} bought neither.";
                if (kind == 2) s.Ask += " The rest bought both.";
                return s;
            }
        }

        protected override void Build()
        {
            Scene.Room = "ProbabilityStore"; rounds = new[] { Make(0), Make(1), Make(2) };
            plane = new Plane(Scene, -7, 7, -4.5, 4.5, 0.9, 0.9, new V3(0, 4.6, 0)) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.97 };
            box = plane.Polygon(Ink, null, (-6.6, -4.1), (6.6, -4.1), (6.6, 4.1), (-6.6, 4.1)); box.Pixels = 3;
            ringC = plane.Circle(InkC, -1.6, 0, 3, "FDE68A"); ringC.Alpha = 0.35; ringC.Pixels = 4; ringJ = plane.Circle(InkJ, 1.6, 0, 3, "BFDBFE"); ringJ.Alpha = 0.35; ringJ.Pixels = 4;
            var at = new[] { (-3, 0.0), (0, 0.0), (3, 0.0), (5.3, -3.3) }; for (int i = 0; i < 4; i++) { counts[i] = plane.Name("", at[i].Item1, at[i].Item2, 0); counts[i].Fixed = true; counts[i].Middle = true; counts[i].Pixels = 22; }
            nameC = plane.Name("C", -3.6, 3.3, 0, InkC); nameJ = plane.Name("J", 3.6, 3.3, 0, InkJ); nameS = plane.Name("S", -6.1, 3.6, 0); foreach (var n in new[] { nameC, nameJ, nameS }) { n.Fixed = true; n.Pixels = 20; }
            onlyC = Slider("onlyc", "Only chips", 0, 40, 1, 0); both = Slider("both", "Chips and juice", 0, 20, 1, 0); onlyJ = Slider("onlyj", "Only juice", 0, 40, 1, 0); neither = Slider("neither", "Neither", 0, 40, 1, 0);
            foreach (var s in new[] { onlyC, both, onlyJ, neither }) s.Visible = () => !asked;
            Button("back", "Back to the survey", () => { asked = false; shown = null; Clue(); }, true).Visible = () => asked;
            Formula = () => asked ? "One learner is chosen at random" : $"`n(S) = {Parts().Sum()}` learners in the diagram";
            Read("`P(C)`", () => Chance(p => p[0] + p[1])); Read("`P(J)`", () => Chance(p => p[1] + p[2])); Read("`P(C \"or\" J)`", () => Chance(p => p[0] + p[1] + p[2]));
            Table.Columns = new[] { new Column("Survey", "", 0), new Column("Only C", "", 0), new Column("Both", "", 0), new Column("Only J", "", 0), new Column("Neither", "", 0), new Column("`P(C \"or\" J)`") }; Table.Needed = 3; Table.MaxRows = 3;
            Clue(); Ask();
        }

        Survey Now => asked && shown != null ? shown : rounds[Math.Min(round, 2)];
        int[] Parts() => asked && shown != null ? new[] { shown.OnlyC, shown.Both, shown.OnlyJ, shown.Neither } : new[] { (int)onlyC.Value, (int)both.Value, (int)onlyJ.Value, (int)neither.Value };
        string Chance(Func<int[], int> part) { var p = Parts(); int all = p.Sum(); return all == 0 ? "?" : $"`{part(p)}/{all}`"; }
        void Clue() => Message = round > 2 ? "All three surveys are recorded. Then answer the questions." : $"Survey {round + 1} of 3: {rounds[round].Ask} Fill the Venn diagram, and record it.";

        protected override Cell[] Measure()
        {
            if (asked) { Message = "Go back to the survey first."; return null; }
            if (round > 2) { Clue(); return null; }
            var s = rounds[round]; var p = Parts(); var want = new[] { s.OnlyC, s.Both, s.OnlyJ, s.Neither };
            string[] words = { "only chips", "both", "only juice", "neither" };
            if (p[1] != want[1]) { Message = round == 1 ? "Nobody bought both. What goes in the middle?" : round == 2 ? $"The survey has {s.All} learners. How many are left for the middle, after the other three parts?" : $"The middle is for the {s.Both} learners who bought both."; return null; }
            for (int i = 0; i < 4; i++) if (p[i] != want[i]) { Message = i == 0 && round == 0 ? $"The {s.C} learners with chips include the {s.Both} who bought both. How many bought only chips?" : i == 2 && round == 0 ? $"The {s.J} learners with juice include the {s.Both} who bought both. How many bought only juice?" : $"Check the part for {words[i]}. All the parts must add up to {s.All}."; return null; }
            var row = new Cell[] { round + 1, p[0], p[1], p[2], p[3], $"{p[0] + p[1] + p[2]}/{s.All}" }; round++; foreach (var sl in new[] { onlyC, both, onlyJ, neither }) sl.Value = 0; Clue(); Message = "Recorded. " + Message; return row;
        }

        protected override void Tick(double dt)
        {
            plane.Fill(64, 62); var p = Parts(); for (int i = 0; i < 4; i++) counts[i].Text = p[i].ToString();
        }

        // ---- the questions
        Action Look(string say, Survey s) => () => { asked = true; shown = s; Message = say; };
        static string Dec(int part, int all) => Num((double)part / all);

        void Ask()
        {
            // 1. the addition rule with probabilities
            int a1 = 4 + Random.Next(8), b1 = 3 + Random.Next(8), ab1 = 1 + Random.Next(Math.Min(a1, b1) - 1);
            Questions.Add(new Question
            {
                Concept = "The addition rule", Marks = 2, Level = 2, Ask = $"For two events, `P(A) = {Dec(a1, 20)}`, `P(B) = {Dec(b1, 20)}` and `P(A \"and\" B) = {Dec(ab1, 20)}`. Calculate `P(A \"or\" B)`.", Reply = Reply.Exact(Dec(a1 + b1 - ab1, 20)).With(",", "/"),
                Slips = { new Slip { Code = "added-only", Typed = () => Dec(a1 + b1, 20), Help = "`P(A)` and `P(B)` both count the outcomes in A and B. Take them away once." } },
                Working = () => new[] { $"`P(A \"or\" B) = {Dec(a1, 20)} + {Dec(b1, 20)} - {Dec(ab1, 20)} = {Dec(a1 + b1 - ab1, 20)}`" }
            });

            // 2. a complement
            int c2 = 3 + Random.Next(15); if (c2 == 10) c2 = 11;
            Questions.Add(new Question
            {
                Concept = "The complement of an event", Marks = 1, Level = 1, Ask = $"The probability that it rains on a school day is {Dec(c2, 20)}. What is the probability that it does not rain on that day?", Reply = Reply.Exact(Dec(20 - c2, 20)).With(",", "/"),
                Slips = { new Slip { Code = "same-probability", Typed = () => Dec(c2, 20), Help = "Rain and no rain are complementary: together their probabilities make 1." } },
                Working = () => new[] { $"`P(\"not\" R) = 1 - {Dec(c2, 20)} = {Dec(20 - c2, 20)}`" }
            });

            // 3. mutually exclusive: a missing probability
            int a3 = 2 + Random.Next(7), u3 = a3 + 3 + Random.Next(8);
            Questions.Add(new Question
            {
                Concept = "Mutually exclusive: a missing probability", Marks = 2, Level = 2, Ask = $"`A` and `B` are mutually exclusive, `P(A) = {Dec(a3, 20)}` and `P(A \"or\" B) = {Dec(u3, 20)}`. Calculate `P(B)`.", Reply = Reply.Exact(Dec(u3 - a3, 20)).With(",", "/"),
                Slips = { new Slip { Code = "added-instead", Typed = () => Dec(u3 + a3, 20), Help = "`P(A \"or\" B) = P(A) + P(B)` here. Take `P(A)` away." } },
                Working = () => new[] { $"`P(A \"and\" B) = 0`, so `P(A \"or\" B) = P(A) + P(B)`", $"`P(B) = {Dec(u3, 20)} - {Dec(a3, 20)} = {Dec(u3 - a3, 20)}`" }
            });

            // 4. are the events mutually exclusive?
            var s4 = Make(Random.Next(2) == 0 ? 0 : 1); bool apart = s4.Both == 0;
            Questions.Add(new Question
            {
                Concept = "Are the events mutually exclusive?", Marks = 2, Level = 1, Ask = $"At another break, {s4.Ask.Replace(" Nobody bought both, because the two queues were in different places.", $" {s4.OnlyC + s4.OnlyJ + s4.Neither} learners bought only one of them or neither.")} Are C and J mutually exclusive?",
                Options = new[] { apart ? $"Yes: `n(C \"and\" J) = 0`" : $"No: `n(C \"and\" J) = {s4.Both}`, not 0", apart ? $"No: `n(C \"and\" J) = {s4.C + s4.J}`" : "Yes: C and J are two different things", "Yes, because `P(C) + P(J) < 1`", "No, because `P(C) != P(J)`" },
                Slips = { new Slip { Option = 2, Code = "sum-below-one", Help = "Events are mutually exclusive when they can't happen together, so nobody is in both." } },
                Why = apart ? "Nobody is in both events, so they can't happen together." : $"{s4.Both} learners bought both, so the events can happen together.", Show = Look("Look at the middle of the diagram.", s4)
            });

            // 5. a Venn diagram with an unknown
            var s5 = Make(0); int x5 = s5.Both;
            Questions.Add(new Question
            {
                Concept = "A Venn diagram with an unknown", Marks = 3, Level = 3, Ask = $"In a survey of {s5.All} learners, {s5.C} bought chips, {s5.J} bought juice and {s5.Neither} bought neither. `x` learners bought both. Calculate `x`.", Reply = Reply.Exact(x5.ToString()),
                Slips = { new Slip { Code = "forgot-neither", Typed = () => (s5.C + s5.J - s5.All).ToString(), Help = $"The {s5.Neither} learners who bought neither are in the survey too, outside the rings." } },
                Working = () => new[] { $"`({s5.C} - x) + x + ({s5.J} - x) + {s5.Neither} = {s5.All}`", $"`{s5.C + s5.J + s5.Neither} - x = {s5.All}`", $"`x = {x5}`" },
                Show = Look("Only chips is C − x, both is x, and only juice is J − x.", s5)
            });

            // 6. a probability from the diagram
            var s6 = Make(0); while (s6.Neither == s6.OnlyC + s6.OnlyJ) s6 = Make(0); var f6 = new Fraction(s6.Neither, s6.All); var f6b = new Fraction(s6.OnlyC + s6.OnlyJ, s6.All);
            Questions.Add(new Question
            {
                Concept = "A probability from a Venn diagram", Marks = 2, Level = 2, Ask = $"In a survey, {s6.Ask.Substring(s6.Ask.IndexOf(':') + 2)} One of the {s6.All} learners is chosen at random. What is the probability that the learner bought exactly one of the two? Give a fraction.", Reply = Reply.Exact(f6b.ToString(), true).With("/"),
                Slips = { new Slip { Code = "counted-both-twice", Typed = () => new Fraction(s6.C + s6.J, s6.All).ToString(), Help = "That counts the learners who bought both. Exactly one means only chips or only juice." }, new Slip { Code = "neither", Typed = () => f6.ToString(), Help = "That is neither. Exactly one means only chips or only juice." } },
                Working = () => new[] { $"Only chips: {s6.OnlyC}, only juice: {s6.OnlyJ}", $"`P = ({s6.OnlyC} + {s6.OnlyJ})/{s6.All} = {f6b}`" },
                Show = Look("Which parts of the diagram hold learners who bought exactly one?", s6), Prove = Look("Only chips and only juice, together.", s6)
            });

            // 7. the addition rule on number cards
            int n7 = new[] { 20, 30, 40 }[Random.Next(3)], p7 = new[] { 2, 3, 4 }[Random.Next(3)], q7 = p7 == 2 ? 5 : 5 + 2 * Random.Next(2); int lcm = p7 * q7 / Gcd(p7, q7); while (n7 / lcm == 0) { q7 = 5; lcm = p7 * q7 / Gcd(p7, q7); }
            int np = n7 / p7, nq = n7 / q7, nb = n7 / lcm; var f7 = new Fraction(np + nq - nb, n7);
            Questions.Add(new Question
            {
                Concept = "The addition rule on cards", Marks = 3, Level = 2, Ask = $"Cards are numbered from 1 to {n7}, and one card is drawn at random. Calculate the probability that its number is a multiple of {p7} or a multiple of {q7}. Give a fraction.", Reply = Reply.Exact(f7.ToString(), true).With("/"),
                Slips = { new Slip { Code = "counted-twice", Typed = () => new Fraction(np + nq, n7).ToString(), Help = $"The multiples of {lcm} are multiples of both, and you counted them twice." } },
                Working = () => new[] { $"Multiples of {p7}: {np}. Multiples of {q7}: {nq}. Of both (multiples of {lcm}): {nb}", $"`P = {np}/{n7} + {nq}/{n7} - {nb}/{n7} = {f7}`" }
            });
        }

        static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);
    }
}
