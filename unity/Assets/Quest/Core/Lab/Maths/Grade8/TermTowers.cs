using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>An expression as three bars, one for each term, and a bar for their sum. Language, like terms, brackets, and a solution with a mistake.</summary>
    public class TermTowers : Grade8Problem
    {
        int a, b, c, asked = 99; LabSlider x; Plane plane; readonly Outline[] bars = new Outline[4]; readonly Name[] names = new Name[4];
        public override string Id => "exam-g8-term-towers"; public override string Title => "Terms, signs and brackets"; public override string Topic => Grade8Topic.Expressions;
        public override string Aim => "Name the parts of an expression, simplify expressions, and find a mistake.";
        public override string Model => "A bar below the line stands for a negative number.";
        public override string[] PastPapers => new[] { "Free State, Grade 8 November 2025 P1, question 5.1", "KwaZulu-Natal, Grade 8 November 2023 P1, question 5.2", "Ekurhuleni North, Grade 8 November 2017, question 4", "Gauteng, Grade 8 November 2020, question 5" };
        string E => Exact.Poly("x", a, b, c);
        public override string[] Problem => new[] { $"A teacher writes the expression `{E}` on the board. The bars show the value of each term and the value of the whole expression for one value of `x`." };
        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; a = From(Random, 2, 3); b = -From(Random, 2, 7); c = Of(Random, -1, 1) * From(Random, 2, 9); if (a == 2 && b == -2) b = -3; plane = new Plane(Scene, -0.9, 8.6, -30, 40, 0.8, 0.07, new V3(-3.4, 2.4, -0.2)) { StepX = 100, NameX = "", NameY = "", TextX = _ => "" }; string[] col = { "F59E0B", "3B82F6", "10B981", "7C3AED" }; for (int i = 0; i < 4; i++) { bars[i] = plane.Polygon(col[i], col[i], (0, 0), (1, 0), (1, 1), (0, 1)); bars[i].Alpha = 0.7; names[i] = plane.Name("", 0, 0, 90); }
            x = Slider("x", "Value of `x`", -3, 3, 1, 2); Message = "Change `x`, and watch the three terms and their sum."; Ask();
        }
        protected override void Pose(double dt)
        {
            plane.Fill(); double v = x.Value; bool hide = Questions.Count > 1 && !Questions[1].Closed && v == asked; double[] t = { a * v * v, b * v, c, a * v * v + b * v + c }; string[] s = { $"`{a}x^2`", $"`{Exact.Poly("x", b, 0)}`", $"`{c}`", "sum" };
            for (int i = 0; i < 4; i++) { double x0 = 0.6 + i * 2, h = Math.Abs(t[i]) < 0.01 ? 0.01 : t[i]; bars[i].To((x0, 0), (x0 + 1.3, 0), (x0 + 1.3, h), (x0, h)); names[i].Text = Sealed || hide ? s[i] : $"{s[i]}: `{Exact.Num(t[i])}`"; names[i].Side = t[i] >= 0 ? 90 : 270; names[i].To(x0 + 0.65, t[i]); }
        }
        Action See(double v, string h) => () => { x.Set(v); Message = h; };
        void Ask()
        {
            string[] o = new[] { b, c, a, -b, -c, 3 }.Distinct().Select(v => $"`{v}`").ToArray(); string[] With(int v) => new[] { $"`{v}`" }.Concat(o.Where(s => s != $"`{v}`").Take(3)).ToArray();
            Add("1.1", new Question { Concept = "Parts of an expression", Marks = 3, Level = 1, Ask = $"Complete the table for `{E}`.", Gaps = new Gaps { Heads = new[] { "Part", "Answer" }, Rows = new[] { "number of terms | [0]", "coefficient of `x` | [1]", "constant | [2]" }, All = new[] { new Gap("`3`", "`2`", "`4`") { Help = "Plus and minus signs separate the terms." }, new Gap(With(b)) { Help = "The sign in front belongs to the coefficient." }, new Gap(With(c)) { Help = "The constant is the term without a letter." } } }, Why = $"The terms are `{a}x^2`, `{Exact.Poly("x", b, 0)}` and `{c}`.", Show = See(2, "Each bar is one term.") });
            int v = asked = -From(Random, 1, 3), r = a * v * v + b * v + c; Add("1.2", Typed("Value of an expression", 3, 2, $"Calculate the value of `{E}` if `x = {v}`.", Num(r), new[] { $"`{a}({v})^2 {(b < 0 ? "-" : "+")} {Math.Abs(b)}({v}) {(c < 0 ? "-" : "+")} {Math.Abs(c)}`", $"`= {a * v * v} + {-b * -v} {(c < 0 ? "-" : "+")} {Math.Abs(c)}`", $"`= {r}`" }, () => Message = $"Write `({v})` in the place of each `x`.", S("square-of-negative", (-a * v * v + b * v + c).ToString(), $"`({v})^2 = {v * v}`, and that is positive."), S("sign-of-second-term", (a * v * v - b * v + c).ToString(), $"`{b} * ({v}) = {b * v}`: negative times negative is positive.")), See(v, "The last bar is the sum of the other three."));
            int p = From(Random, 3, 7), q = From(Random, 2, 5), s1 = From(Random, 2, 6), t1 = From(Random, 2, 8), u = From(Random, 1, 4);
            Add("1.3", Typed("Like terms", 2, 2, $"Simplify `{p}x^2 - {q}x + {s1}x^2 - {t1}x`.", In("x", Exact.Poly("x", p + s1, -q - t1, 0)), new[] { $"`{p}x^2 + {s1}x^2 = {p + s1}x^2`", $"`-{q}x - {t1}x = -{q + t1}x`, so `{Exact.Poly("x", p + s1, -q - t1, 0)}`" }, () => Message = "`x^2` and `x` are not like terms.", S("sign", Exact.Poly("x", p + s1, t1 - q, 0), $"`-{q}x - {t1}x` is `-{q + t1}x`."), S("joined-all", $"{p + s1 - q - t1}x^3", "`x^2` and `x` are not like terms. They can't be added.")));
            int k = From(Random, 2, 5), m = From(Random, 2, 5), n = From(Random, 2, 7), w = From(Random, 2, 9), z = From(Random, 2, 7); Add("1.4", Typed("A minus sign in front of a bracket", 3, 3, $"Multiply out and simplify: `{k * m + z}x - {k}({m}x - {n}) + {w}`.", In("x", Exact.Poly("x", z, k * n + w), Form.NoBrackets), new[] { $"`-{k} * {m}x = -{k * m}x`", $"`-{k} * (-{n}) = +{k * n}`", $"`{k * m + z}x - {k * m}x + {k * n} + {w} = {Exact.Poly("x", z, k * n + w)}`" }, () => Message = $"The `-{k}` multiplies both terms in the bracket.", S("sign-of-last-term", Exact.Poly("x", z, w - k * n), $"`-{k} * (-{n}) = +{k * n}`."), S("first-term-only", Exact.Poly("x", z, w - n), $"The `-{k}` also multiplies `-{n}`.")));
            int g = From(Random, 3, 6), h = From(Random, 2, 8), i2 = From(Random, 2, 5), j = From(Random, 2, 8); Add("1.5", new Question { Concept = "Find the mistake with brackets", Marks = 1, Level = 2, IsSolution = true, Ask = $"A learner simplifies `{g}(x + {h}) + {i2}(x - {j})`. In which line is the first mistake?", Options = new[] { $"`= {g}x + {g * h} + {i2}(x - {j})`", $"`= {g}x + {g * h} + {i2}x - {j}`", $"`= {g + i2}x + {g * h} - {j}`", $"`= {Exact.Poly("x", g + i2, g * h - j)}`" }, Right = 1, Why = $"`{i2}(x - {j}) = {i2}x - {i2 * j}`. The {i2} must multiply both terms. The later lines only carry the mistake on.", Show = () => Message = "Check each line with the line above it.", Slips = new List<Slip> { new Slip { Option = 0, Code = "right-line", Help = $"`{g} * {h} = {g * h}`, so this line is right." }, new Slip { Option = 2, Code = "later-line", Help = "This line follows from the line above it. The mistake is earlier." }, new Slip { Option = 3, Code = "later-line", Help = "This line follows from the line above it. The mistake is earlier." } } });
        }
    }
}
