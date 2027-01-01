using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A floor of k rows, each a strips of length x and b small tiles. Covering the whole floor shows that the number outside a bracket multiplies both terms.</summary>
    public class ExpressionTiles : Grade8Activity
    {
        (int k, int a, int b)[] tasks; int at; readonly HashSet<int> kept = new HashSet<int>(); LabSlider strips, small, x; G8Shape floor, longs, ones; readonly Sign[] names = new Sign[3];
        public override string Id => "g8-expression-tiles";
        public override string Title => "Cover the whole floor";
        public override string Topic => Grade8Topic.Expressions;
        public override string Aim => "See why `3(2x + 4) = 6x + 12`, and work with like terms.";
        public override string[] Method => new[] { "A floor has equal rows. Each row has some strips of length `x`, and some small tiles of length 1.", "Choose how many strips and how many small tiles you need for the whole floor.", "Change `x`. Does your answer still cover the floor?", "Record three floors, and then answer the questions." };
        public override string Model => "`x` stands for a length that we don't know. The slider shows what the floor looks like for different lengths.";
        public override string[] DataSheet => new[] { "`a(b + c) = ab + ac`", "Like terms have the same letters with the same exponents: `3x` and `5x`, but not `3x` and `5x^2`.", "In `7x^2 - 3x + 5` the coefficient of `x` is `-3`, and the constant is 5." };
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; tasks = new[] { (3, 2, 4), (2, 3, 5), (4, 1, 3), (3, 1, 5), (4, 2, 3), (2, 2, 3), (3, 2, 2) }.OrderBy(_ => Random.Next()).Take(3).ToArray(); floor = new G8Shape(Scene, "F1F5F9"); longs = new G8Shape(Scene, "2563EB"); ones = new G8Shape(Scene, "F59E0B"); for (int i = 0; i < 3; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 16; }
            strips = Slider("strips", "Strips of length `x`", 0, 12, 1, 1); small = Slider("small", "Small tiles", 0, 18, 1, 1); x = Slider("x", "Length of `x` in the scene", 1.6, 3.2, 0.1, 2.4);
            Button("next", "Next floor", () => { at++; strips.Set(1); small.Set(1); Say(); }, true).Visible = () => kept.Contains(at) && at < 2; Read("Floor", () => $"`{Text}`"); Read("Covered", () => Right ? "all of it" : "not yet");
            Formula = () => $"`{Text} {(Right ? "=" : "!=")} {Exact.Sum(((int)strips.Value, Ink(InkBlue, "x")), ((int)small.Value, ""))}`"; Table.Columns = new[] { new Column("Floor"), new Column("Strips", "", 0), new Column("Small tiles", "", 0), new Column("Without brackets") }; Table.Needed = 3; Say(); Ask();
        }
        (int k, int a, int b) Now => tasks[at]; string Text => $"{Now.k}({Exact.Poly("x", Now.a, Now.b)})"; bool Right => strips.Value == Now.k * Now.a && small.Value == Now.k * Now.b;
        void Say() => Message = $"Floor {at + 1} has {Now.k} equal rows. Each row is `{Exact.Poly("x", Now.a, Now.b)}` long, so the area is `{Text}`. How many strips and small tiles cover it?";
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this floor already."; return null; } if (!Right) { Message = strips.Value == Now.k * Now.a && small.Value == Now.b ? $"Only one row has its small tiles. The {Now.k} stands in front of the whole bracket, so every row needs {Now.b}." : strips.Value > Now.k * Now.a || small.Value > Now.k * Now.b ? "You have tiles left over." : "A part of the floor is still open."; return null; }
            kept.Add(at); Message = $"`{Text} = {Exact.Poly("x", Now.k * Now.a, Now.k * Now.b)}`, whatever `x` is. " + (at < 2 ? "Go to the next floor." : "Answer the questions."); return new Cell[] { $"`{Text}`", strips.Value, small.Value, $"`{Exact.Poly("x", Now.k * Now.a, Now.k * Now.b)}`" };
        }
        protected override void Tick(double dt)
        {
            var (k, a, b) = Now; double u = 0.72, X = x.Value * u, L = a * X + b * u, x0 = -L / 2, z0 = k * u / 2; string key = $"{at} {strips.Value} {small.Value} {x.Value}"; const double g = 0.03;
            floor.Draw(key, m => m.Box(new V3(x0 - 0.06, 0, -z0 - 0.06), new V3(-x0 + 0.06, 0.04, z0 + 0.06))); double Z(int row) => z0 - (row + 1) * u;
            longs.Draw(key, m => { for (int i = 0; i < strips.Value; i++) { bool over = i >= k * a; int r = over ? 0 : i / a, c = over ? 0 : i % a; double px = over ? x0 - 1.2 : x0 + c * X, pz = over ? -z0 - 1.1 - (i - k * a) * 0.2 : Z(r); m.Box(new V3(px + g, 0.04, pz + g), new V3(px + X - g, 0.16, pz + (over ? 0.17 : u) - g)); } return m; });
            ones.Draw(key, m => { for (int i = 0; i < small.Value; i++) { bool over = i >= k * b; int r = over ? 0 : i / b, c = over ? 0 : i % b; double px = over ? 0.6 + (i - k * b) % 9 * 0.4 : x0 + a * X + c * u, pz = over ? -z0 - 1.1 - (i - k * b) / 9 * 0.4 : Z(r), w = over ? 0.36 : u; m.Box(new V3(px + g, 0.04, pz + g), new V3(px + w - g, 0.16, pz + w - g)); } return m; });
            names[0].Text = $"`{Exact.Poly("x", a, 0)}`"; names[0].At = new V3(x0 + a * X / 2, 0, z0 + 15 * Scene.Pixel); names[1].Text = $"`{b}`"; names[1].At = new V3(x0 + a * X + b * u / 2, 0, z0 + 15 * Scene.Pixel); names[2].Text = $"`{k}`"; names[2].At = new V3(x0 - 15 * Scene.Pixel, 0, 0); PatternsParts.Frame(Scene, new V3(0, 0, -0.3), 9.6, 4.8, 0, 62); Scene.LowPitch = 12; Scene.HighPitch = 90;
        }
        Action See(string h) => () => Message = h;
        void Ask()
        {
            int a = -From(Random, 2, 9), b = From(Random, 2, 9), c = -From(Random, 2, 12); while (-a == b) a--; string e = Exact.Poly("x", b, a, c); string[] o = new[] { a, b, c, -a, -c, 2 }.Distinct().Select(v => $"`{v}`").ToArray(); string[] With(int v) => new[] { $"`{v}`" }.Concat(o.Where(s => s != $"`{v}`").Take(3)).ToArray();
            Questions.Add(new Question { Concept = "Parts of an expression", Marks = 3, Level = 1, Ask = $"Look at the expression `{e}`. Complete the table.", Gaps = new Gaps { Heads = new[] { "Part", "Value" }, Rows = new[] { "the coefficient of `x` | [0]", "the constant | [1]", "the exponent of `x` in the first term | [2]" }, All = new[] { new Gap(With(a)) { Help = "The coefficient is the number in front of the letter, with its sign." }, new Gap(With(c)) { Help = "The constant has no letter. Its sign belongs to it." }, new Gap("`2`", "`1`", "`3`") { Help = "The exponent is the small number above the letter." } } }, Why = $"In `{e}` the sign in front of a term belongs to that term.", Show = See("Each term takes the sign in front of it with it.") });
            int p = From(Random, 3, 9), q = From(Random, 2, 8), r = From(Random, 2, 7), s = From(Random, 2, 9); if (q == p) q++;
            Questions.Add(Typed("Like terms", 2, 2, $"Simplify `{p}x + {r} - {q}x + {s}`.", In("x", Exact.Poly("x", p - q, r + s)), new[] { $"`= {p}x - {q}x + {r} + {s}`", $"`= {Exact.Poly("x", p - q, r + s)}`" }, See("Put the strips together, and the small tiles together."), S("sign", Exact.Poly("x", p + q, r + s), $"The minus sign belongs to `{q}x`."), S("joined-all", Exact.Poly("x", p - q + r + s, 0), "Strips and small tiles are not like terms. They can't be added.")));
            int k = From(Random, 3, 7), m = From(Random, 2, 5), n = From(Random, 2, 9);
            Questions.Add(Typed("Multiply out a bracket", 2, 2, $"Multiply out: `{k}({m}x + {n})`.", In("x", Exact.Poly("x", k * m, k * n), Form.NoBrackets), new[] { $"`{k} * {m}x = {k * m}x` and `{k} * {n} = {k * n}`", $"`{Exact.Poly("x", k * m, k * n)}`" }, See("Every row needs its own small tiles."), S("first-term-only", Exact.Poly("x", k * m, n), $"The {k} multiplies both terms. You left out `{k} * {n}`."), S("joined-all", $"{k * m + k * n}x", "`x` terms and numbers are not like terms.")));
            int f = From(Random, 2, 5), g = From(Random, 2, 4), h = From(Random, 2, 7), i2 = From(Random, 2, 6), j = From(Random, 2, 8);
            Questions.Add(Typed("A minus sign in front of a bracket", 3, 3, $"Multiply out and simplify: `{i2}(x + {j}) - {f}({g}x - {h})`.", In("x", Exact.Poly("x", i2 - f * g, i2 * j + f * h), Form.NoBrackets), new[] { $"`= {Exact.Poly("x", i2, i2 * j)} - {f * g}x + {f * h}`", $"`{i2}x - {f * g}x = {Exact.Poly("x", i2 - f * g, 0)}` and `{i2 * j} + {f * h} = {i2 * j + f * h}`", $"`{Exact.Poly("x", i2 - f * g, i2 * j + f * h)}`" }, See($"The `-{f}` multiplies both terms of the second bracket."), S("sign-of-last-term", Exact.Poly("x", i2 - f * g, i2 * j - f * h), $"`-{f} * (-{h}) = +{f * h}`."), S("first-term-only", Exact.Poly("x", i2 - f * g, j - h), "Each number outside multiplies both terms of its bracket.")));
            int u = From(Random, 2, 6), v = -From(Random, 2, 5), w = From(Random, 2, 9);
            Questions.Add(Typed("Value of an expression", 2, 2, $"Calculate the value of `{u}x^2 - {w}` if `x = {v}`.", Num(u * v * v - w), new[] { $"`= {u}({v})^2 - {w}`", $"`= {u} * {v * v} - {w} = {u * v * v - w}`" }, See($"Write `({v})` in the place of `x`, with its bracket."), S("square-of-negative", (-u * v * v - w).ToString(), $"`({v})^2 = ({v})({v}) = {v * v}`, and that is positive."), S("number-squared-too", (u * u * v * v - w).ToString(), $"Only `x` is squared, and not the {u}.")));
        }
    }
}
