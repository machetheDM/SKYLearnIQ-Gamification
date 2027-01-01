using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A fraction of a fraction as a part of a chocolate slab: cut one way for the first fraction and the other way for the second. The piece with both colours is the product.</summary>
    public class SlabOfSlab : Grade8Activity
    {
        (int a, int b, int c, int d)[] tasks; int at; readonly HashSet<int> kept = new HashSet<int>(); LabSlider cols, left, rows, low; G8Shape plain, up, side, both; readonly Sign[] names = new Sign[2];
        public override string Id => "g8-slab-of-slab";
        public override string Title => "A part of a part";
        public override string Topic => Grade8Topic.Fractions;
        public override string Aim => "See why you multiply the tops and the bottoms when you multiply fractions, and why a fraction of a fraction is smaller.";
        public override string[] Method => new[] { "Cut the slab into columns, and choose how many columns are left. That is the first fraction.", "Cut it into rows, and choose how many rows you take. That is the second fraction.", "The dark pieces belong to both. Count them, and count all the pieces.", "Record three products, and then answer the questions." };
        public override string Model => "All the pieces are exactly equal. A real slab never breaks so neatly.";
        public override string[] DataSheet => new[] { "`a/b * c/d = (ac)/(bd)`", "To divide by `c/d`, multiply by its reciprocal `d/c`.", "Add or subtract only when the pieces are equally large: use the same number below the line." };
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; var all = new List<(int, int, int, int)>(); while (all.Count < 3) { int b = From(Random, 2, 6), a = From(Random, 1, b - 1), d = From(Random, 2, 5), c = From(Random, 1, d - 1); if (Exact.Gcd(a, b) == 1 && Exact.Gcd(c, d) == 1 && (b, d) != (2, 2) && !all.Contains((a, b, c, d)) && (all.Count < 2 || Exact.Gcd(a * c, b * d) > 1)) all.Add((a, b, c, d)); } tasks = all.ToArray();
            plain = new G8Shape(Scene, "E7C9A5"); up = new G8Shape(Scene, "F0A35E"); side = new G8Shape(Scene, "C98A5B"); both = new G8Shape(Scene, "5B2A12"); for (int i = 0; i < 2; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 16; }
            cols = Slider("b", "Cut into columns", 1, 6, 1, 1, "", () => left.Max = cols.Value); left = Slider("a", "Columns that are left", 1, 6, 1, 1); rows = Slider("d", "Cut into rows", 1, 5, 1, 1, "", () => low.Max = rows.Value); low = Slider("c", "Rows that you take", 1, 5, 1, 1);
            Button("next", "Next product", () => { at++; cols.Set(1); rows.Set(1); left.Set(1); low.Set(1); Say(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("Dark pieces", () => $"{A * C}"); Read("All pieces", () => $"{cols.Value * rows.Value}");
            Formula = () => $"`{Ink(InkAmber, A)}/{cols.Value} * {Ink(InkRed, C)}/{rows.Value} = {A * C}/{cols.Value * rows.Value}`"; Table.Columns = new[] { new Column("Product"), new Column("Dark pieces", "", 0), new Column("All pieces", "", 0), new Column("Simplest form") }; Table.Needed = 3; Say(); Ask();
        }
        int A => (int)Math.Min(left.Value, cols.Value); int C => (int)Math.Min(low.Value, rows.Value); (int a, int b, int c, int d) Now => tasks[at]; bool Right => A == Now.a && cols.Value == Now.b && C == Now.c && rows.Value == Now.d;
        void Say() => Message = $"Product {at + 1}. `{Now.a}/{Now.b}` of the slab is left. You eat `{Now.c}/{Now.d}` of that part. Show `{Now.a}/{Now.b} * {Now.c}/{Now.d}` with columns and rows.";
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this already."; return null; } if (!Right) { Message = cols.Value != Now.b || A != Now.a ? $"The columns must show `{Now.a}/{Now.b}`." : $"The rows must show `{Now.c}/{Now.d}`."; return null; } kept.Add(at); var f = new Fraction(A * C, Now.b * Now.d);
            Message = $"`{A * C}` of `{Now.b * Now.d}` pieces are dark, so you eat `{f}` of the whole slab. " + (at < 2 ? "Go to the next product." : "Answer the questions."); return new Cell[] { $"`{Now.a}/{Now.b} * {Now.c}/{Now.d}`", A * C, Now.b * Now.d, $"`{f}`" };
        }
        protected override void Tick(double dt)
        {
            int b = (int)cols.Value, d = (int)rows.Value; double W = 5.4, H = 3.2; string key = $"{A} {b} {C} {d}"; G8Mesh Part(G8Mesh m, bool inA, bool inC) { for (int i = 0; i < b; i++) for (int j = 0; j < d; j++) if (i < A == inA && j < C == inC) m.Box(new V3(-W / 2 + i * W / b + 0.03, 0, -H / 2 + j * H / d + 0.03), new V3(-W / 2 + (i + 1) * W / b - 0.03, 0.22, -H / 2 + (j + 1) * H / d - 0.03)); return m; }
            plain.Draw(key, m => Part(m, false, false)); up.Draw(key, m => Part(m, true, false)); side.Draw(key, m => Part(m, false, true)); both.Draw(key, m => Part(m, true, true));
            names[0].Text = $"`{A}/{b}`"; names[0].At = new V3(-W / 2 + W * A / b / 2, 0, -H / 2 - 24 * Scene.Pixel); names[1].Text = $"`{C}/{d}`"; names[1].At = new V3(-W / 2 - 20 * Scene.Pixel, 0, -H / 2 + H * C / d / 2); PatternsParts.Frame(Scene, new V3(0, 0, -0.15), 6.8, 4, 0, 62); Scene.LowPitch = 12; Scene.HighPitch = 90;
        }
        static string Mixed(Fraction f) => f.Low == 1 || f.Top < f.Low ? f.ToString() : $"{f.Top / f.Low} {f.Top % f.Low}/{f.Low}";
        void Ask()
        {
            Action hint(string t) => () => Message = t; var (a, b, c, d) = Of(Random, (1, 3, 2, 5), (3, 4, 1, 6), (1, 2, 2, 7), (2, 3, 1, 5), (3, 8, 1, 3)); var sum = new Fraction(a, b) + new Fraction(c, d); int l = b * d / (int)Exact.Gcd(b, d);
            Questions.Add(Typed("Add fractions", 3, 2, $"Calculate `{a}/{b} + {c}/{d}`. Give your answer in its simplest form.", Frac(sum), new[] { $"`= {a * l / b}/{l} + {c * l / d}/{l}`", $"`= {a * l / b + c * l / d}/{l}`" + (new Fraction(a * l / b + c * l / d, l).Low != l ? $", and `{sum}` in its simplest form" : "") }, hint("Cut both fractions into equally large pieces first."), S("tops-and-bottoms", $"{a + c}/{b + d}", "You added the tops and the bottoms. The pieces are not equally large, so first find the same number for below the line.")));
            int m = From(Random, 1, 3), e = Of(Random, 2, 3, 4), f = From(Random, 1, e - 1), g = Of(Random, 3, 5, 7), h = From(Random, 1, g - 1); var mixed = new Fraction(m * e + f, e); var prod = mixed * new Fraction(h, g); int f0 = (int)(mixed.Top - m * mixed.Low);
            Questions.Add(Typed("Multiply a mixed number", 3, 2, $"Calculate `{m} {f0}/{mixed.Low} * {h}/{g}`. Give your answer in its simplest form.", Frac(prod), new[] { $"`{m} {f0}/{mixed.Low} = {mixed}`", $"`{mixed} * {h}/{g} = {mixed.Top * h}/{mixed.Low * g}`", $"`= {prod}`" }, hint("Write the mixed number as one fraction first."), S("only-the-fraction", (new Fraction(f0, mixed.Low) * new Fraction(h, g) + m).ToString(), $"The {m} must also be multiplied. Write the mixed number as one fraction first.")));
            int q = Of(Random, 3, 4, 5, 6), p = From(Random, 2, q - 1); while (Exact.Gcd(p, q) > 1) p--; int n = p * From(Random, 2, 5); if (p == 1) { p = q - 1; n = p * 3; } var quot = new Fraction(n * q, p);
            Questions.Add(Typed("Divide by a fraction", 2, 2, $"How many glasses of `{p}/{q}` litre can you fill from {n} litres of juice? Calculate `{n}` divided by `{p}/{q}`.", Frac(quot), new[] { $"`{n} * {q}/{p}`", $"`= {n * q}/{p} = {quot}`" }, hint("The answer is larger than the number of litres, because a glass is smaller than one litre."), S("multiplied", (new Fraction(n * p, q)).ToString(), "You multiplied. Dividing by a fraction is multiplying by its reciprocal.")));
            int den = Of(Random, 3, 4, 5, 8), num = From(Random, 2, den - 1); while (Exact.Gcd(num, den) > 1) num--; if (num == 1) num = den - 1; int whole = den * From(Random, 8, 20), rest = whole - whole / den * num;
            Questions.Add(Typed("What is left", 2, 2, $"There are {whole} learners at a camp, and `{num}/{den}` of them can swim. How many can't swim?", G8.Num(rest, "learners"), new[] { $"`{num}/{den} * {whole} = {whole / den * num}` can swim", $"`{whole} - {whole / den * num} = {rest}` can't" }, hint("Which fraction of the learners can't swim?"), S("the-other-part", (whole / den * num).ToString(), "That many can swim. The question asks who can't.")));
            var (x, y, pct) = Of(Random, (3, 5, 60.0), (3, 8, 37.5), (7, 20, 35.0), (1, 8, 12.5), (9, 25, 36.0), (11, 20, 55.0));
            Questions.Add(Typed("Fraction as a percentage", 1, 1, $"Write `{x}/{y}` as a percentage.", G8.Num(pct, "… %"), new[] { $"`{x}/{y} * 100 = {Exact.Num(pct)}`" }, hint("Percent means out of 100."), S("decimal", Exact.Num(pct / 100), "That is the fraction as a decimal. How many hundredths is it?")));
        }
    }
}
