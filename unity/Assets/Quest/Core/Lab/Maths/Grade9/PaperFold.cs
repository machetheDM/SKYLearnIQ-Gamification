using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A sheet of paper that is folded in half again and again: every fold doubles the layers and halves the area on top. The stack has its real proportions until
    /// it is too thin to see; a ruler in millimetres stands beside it.
    /// </summary>
    public class PaperFold : MathsProblem
    {
        const int Most = 7; int thin, far, goal, n7, d7; LabSlider folds; Shape sheet, edges, ruler; readonly Sign[] marks = new Sign[4]; Sign count; Question layers, rule;

        public override string Id => "exam-exponents-paper";
        public override string Title => "Fold the paper again";
        public override string Topic => Grade9Maths.Exponents;
        public override int SchoolGrade => 9;
        public override string Aim => "Use powers of 2, the laws of exponents and scientific notation for a sheet of paper that is folded many times.";
        public override string[] Problem => new[]
        {
            $"Sizwe folds a large, thin sheet of paper in half. Then Sizwe folds it in half again, and again. The paper is 0,0{thin} mm thick.", "After every fold there are twice as many layers on top of each other, and the piece of paper is half as large.", "In the scene, the folded paper lies beside a ruler. One step on the ruler is one millimetre."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P1, question 46", "Gauteng November 2023 P1, question 4.2 and 4.3", "Eastern Cape November 2018, question 2.2.1" };
        public override string Model => "You can fold a real sheet about seven times only. After that, the paper is too thick for its size. Here we calculate as if Sizwe could go on. The stack is drawn much thicker than it is, compared with its width.";
        public override string[] DataSheet => new[] { "`a^m * a^n = a^(m + n)` and `a^m/a^n = a^(m - n)`", "`a^0 = 1` and `a^(-n) = 1/a^n`", "Scientific notation: a number from 1 up to (but not including) 10, times a power of 10.", "1 m = 1 000 mm" };
        static int P(int b, int e) => (int)Math.Round(Math.Pow(b, e)); int N => (int)folds.Value; string Thin => $"0,0{thin}"; static string Free => "Fold the paper step by step. What happens to the layers, and what happens to the area?";

        protected override void Build()
        {
            thin = Random.Next(5, 10); far = Random.Next(9, 12); goal = Random.Next(8, 11); while (goal == far) goal = Random.Next(7, 11); d7 = Random.Next(2, 5); n7 = d7 + Random.Next(3, 6); Scene.Room = "ProbabilityExamCraftTable"; sheet = Scene.Shape("F8FAFC"); edges = Scene.Shape("64748B"); ruler = Scene.Shape("FDE68A"); for (int i = 0; i < marks.Length; i++) { marks[i] = Scene.Label("", 0, 0, 0); marks[i].Pixels = 13; } count = Scene.Label("", 0, 0, 0); count.Pixels = 16;
            folds = Slider("folds", "Number of folds", 0, Most, 1, 0, "", () => Message = Free); Ask(); Read("Folds", () => $"{N}"); Read("Layers", () => N > 3 && !layers.Closed ? "?" : $"{P(2, N)}"); Read("Area", () => N == 0 ? "1" : rule.Closed ? $"`1/{P(2, N)}`" : "?"); Formula = () => rule.Closed ? $"`\"layers\" = 2^{N} = {P(2, N)}`" : "`\"layers\" = ?`"; Message = Free;
        }
        protected override void Pose(double dt)
        {
            const double Mm = 2.2; double w = 7.2 / Math.Pow(2, (N + 1) / 2), d = 5 / Math.Pow(2, N / 2), layer = thin / 100.0 * Mm, high = layer * P(2, N); sheet.Boxes(Enumerable.Range(0, P(2, N)).Select(i => (new V3(-w / 2, 0.02 + i * layer, -d / 2), new V3(w / 2, 0.02 + (i + 0.82) * layer, d / 2)))); edges.Boxes(new[] { (new V3(-w / 2 + 0.04, 0.02, -d / 2 + 0.04), new V3(w / 2 - 0.04, Math.Max(0.03, 0.02 + high - 0.2 * layer), d / 2 - 0.04)) });
            double x = 4.6; ruler.Boxes(Enumerable.Range(0, 13).Select(i => (new V3(x, i * Mm + 0.03, -0.1), new V3(x + 0.55, (i + 1) * Mm - 0.03, 0.1)))); double see = Math.Max(3.2, high + 1.4); ProbabilityStage.Fit(Scene, ProbabilityStage.Box(-4, 7.1, 0, see, -3.3, 2.6), 10, 24); Scene.LowPitch = 4;
            int step = see > 14 ? 3 : see > 6 ? 2 : 1; for (int i = 0; i < marks.Length; i++) { int v = (i + 1) * step; marks[i].Visible = v * Mm < see - 0.1 && v <= 13; marks[i].Text = $"{v} mm"; marks[i].At = new V3(x + 1.25, v * Mm, 0); } count.Text = N > 3 && !layers.Closed ? "" : P(2, N) == 1 ? "1 layer" : $"{P(2, N)} layers"; count.At = new V3(0, 0.1, -3.2);
        }
        Action See(string say, int n) => () => { folds.Value = n; Message = say; };

        void Ask()
        {
            int big = P(2, far); double mm = big * thin / 100.0; Questions.Add(layers = new Question
            {
                Number = "1.1", Concept = "Powers of 2", Marks = 1, Level = 1, Ask = "How many layers are there after 5 folds?", Reply = Reply.Exact("32"), Slips = { new Slip { Code = "base-times-exponent", Typed = () => "10", Help = "The layers don't grow by 2 each time. They double." }, new Slip { Code = "one-step-too-few", Typed = () => "16", Help = "That is after 4 folds. After 0 folds there is already 1 layer." } }, Working = () => new[] { "`2 * 2 * 2 * 2 * 2 = 2^5 = 32`" }, Show = See("1 layer, 2 layers, 4 layers, 8 layers. Go on.", 3), Prove = See("Count: every fold doubled the layers.", 5)
            });
            Questions.Add(rule = new Question
            {
                Number = "1.2", Concept = "A rule with an exponent", Marks = 1, Level = 2, Ask = "Write down a formula for the number of layers after `n` folds.", Reply = Reply.Expression("2^n"), Slips = { new Slip { Code = "base-times-exponent", Typed = () => "2n", Help = "Test it with 3 folds. Your formula gives 6, but there are 8 layers." }, new Slip { Code = "base-and-exponent-exchanged", Typed = () => "n^2", Help = "Test it with 3 folds. Your formula gives 9, but there are 8 layers." } }, Working = () => new[] { "Every fold multiplies the number of layers by 2, and it starts with 1 layer: `2^n`." }, Show = See("How many factors 2 are there after 3 folds?", 3)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Write a number as a power", Marks = 2, Level = 2, Ask = $"After how many folds are there {P(2, goal)} layers?", Reply = Reply.Exact($"{goal}"), Slips = { new Slip { Code = "halved-once", Typed = () => $"{P(2, goal - 1)}", Help = $"You divided {P(2, goal)} by 2 only once. How many times can you halve it until 1 is left?" } }, Working = () => new[] { $"`2^n = {P(2, goal)} = 2^{(goal > 9 ? $"({goal})" : $"{goal}")}`", $"`n = {goal}`" }, Show = See("Halve the number again and again until you get 1. Count how often.", 7)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Powers in a calculation", Marks = 2, Level = 2, Unit = "mm", Ask = $"How thick would the folded paper be after {far} folds? The paper is {Thin} mm thick.", Reply = Reply.Exact(Num(mm)), Slips = { new Slip { Code = "base-times-exponent", Typed = () => Num(2 * far * thin / 100.0), Help = $"There are `2^{(far > 9 ? $"({far})" : $"{far}")}` layers, and not {2 * far}." }, new Slip { Code = "comma-moved", Typed = () => Num(mm * 10), Help = $"Check the place of the comma in {Thin}." } }, Working = () => new[] { $"`2^{(far > 9 ? $"({far})" : $"{far}")} = {big}` layers", $"`{big} * {Thin} = {Num(mm)}` mm" }, Show = See("First find the number of layers. Every layer has the same thickness.", 7)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Scientific notation", Marks = 1, Level = 1, Ask = $"Write the thickness of the paper, {Thin} mm, in METRES and in scientific notation.", Options = new[] { $"`{thin} xx 10^(-5)` m", $"`{thin} xx 10^5` m", $"`{thin} xx 10^(-2)` m", $"`0,{thin} xx 10^(-4)` m" }, Why = $"`{Thin} = {thin} xx 10^(-2)`. To change mm to m, divide by `1 000 = 10^3`: `{thin} xx 10^(-2)/10^3 = {thin} xx 10^(-5)`.",
                Slips = { new Slip { Option = 1, Code = "sign-of-power-of-ten", Help = "That is a very large number. The paper is thin." }, new Slip { Option = 2, Code = "units-not-changed", Help = "That is the thickness in millimetres. How many millimetres are in one metre?" }, new Slip { Option = 3, Code = "not-from-one-to-ten", Help = "The value is right. But the first number must be at least 1." } }
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Negative exponents", Marks = 1, Level = 2, Ask = "The area on top is halved with every fold. Which power gives the part of the area that is left after 3 folds?", Options = new[] { "`2^(-3)`", "`-2^3`", "`2^3`", "`(-2)^3`" }, Why = "`1/2 * 1/2 * 1/2 = 1/2^3 = 2^(-3)`, and that is `1/8`.",
                Slips = { new Slip { Option = 1, Code = "negative-exponent-negative-number", Help = "That is −8. An area can't be negative." }, new Slip { Option = 2, Code = "layers-for-area", Help = "That is the number of layers. The area becomes smaller." }, new Slip { Option = 3, Code = "negative-exponent-negative-number", Help = "That is −8. An area can't be negative." } }, Show = See("Halve the area three times. Which fraction is that?", 3)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Divide powers", Marks = 2, Level = 3, Ask = $"Lerato folds the same kind of paper {d7} times, and Sizwe folds it {n7} times. How many times as thick is Sizwe's folded paper as Lerato's?", Reply = Reply.Exact($"{P(2, n7 - d7)}"), Slips = { new Slip { Code = "exponents-for-powers", Typed = () => new Fraction(n7, d7).ToString(), Help = "You compared the numbers of folds. Compare the numbers of LAYERS." }, new Slip { Code = "difference-for-ratio", Typed = () => $"{P(2, n7) - P(2, d7)}", Help = "That is how many more layers there are. How many TIMES as many are there?" }, new Slip { Code = "exponent-for-power", Typed = () => $"{n7 - d7}", Help = $"Sizwe folds {n7 - d7} times more. Every one of these folds doubles the thickness." } }, Working = () => new[] { $"`2^{n7}/2^{d7} = 2^({n7} - {d7}) = 2^{n7 - d7}`", $"`= {P(2, n7 - d7)}`" }, Show = See("Both start with the same paper. How many folds does Sizwe do more?", d7)
            });
        }
    }
}
