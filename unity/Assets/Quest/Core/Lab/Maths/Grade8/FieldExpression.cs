using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A vegetable field with a shed in its corner. All the lengths are expressions in x: perimeter, area, subtraction, division and value.</summary>
    public class FieldExpression : Grade8Problem
    {
        int a, b, c, d, val; LabSlider x; G8Shape soil, rows, shed, fence; readonly Sign[] names = new Sign[4];
        public override string Id => "exam-g8-field-expression"; public override string Title => "A field with unknown sides"; public override string Topic => Grade8Topic.Expressions;
        public override string Aim => "Write the perimeter and the area of a field as expressions, simplify them, and find their value.";
        public override string Model => "The slider shows one value of `x` at a time. The expressions are right for every value.";
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2025 P1, question 8", "Gauteng, Grade 8 November 2018, question 6", "Gauteng, Grade 8 November 2017, question 2", "KwaZulu-Natal, Grade 8 November 2023 P1, question 5" };
        public override string[] Problem => new[] { $"A vegetable field is a rectangle. It is `{L}` metres long and `{a}x` metres wide.", $"A shed stands in one corner. The floor of the shed is a rectangle of `{Exact.Poly("x", c, 0)}` metres by {d} metres." };
        string L => Exact.Poly("x", b, d + 2);
        protected override void Build()
        {
            Scene.Room = "AlgebraExamGarden"; a = From(Random, 2, 4); b = From(Random, 2, 5); d = From(Random, 2, 5); c = From(Random, 1, a - 1); val = From(Random, 3, 6); soil = new G8Shape(Scene, "8B5A2B"); rows = new G8Shape(Scene, "4D9A3A"); shed = new G8Shape(Scene, "CBD5E1"); fence = new G8Shape(Scene, "FFFFFF"); for (int i = 0; i < 4; i++) { names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 16; }
            x = Slider("x", "Value of `x`", 1, 6, 0.5, 3, "m"); Message = "Change `x`, and see how the field changes."; Ask();
        }
        protected override void Pose(double dt)
        {
            double v = x.Value, l = b * v + d + 2, w = a * v, u = Math.Min(8.6 / l, 4.4 / w), x1 = l * u / 2, z1 = w * u / 2, sx = d * u, sz = c * v * u; string key = $"{v}";
            soil.Draw(key, m => m.Box(new V3(-x1, 0, -z1), new V3(x1, 0.05, z1))); rows.Draw(key, m => { int n = 9; for (int i = 0; i < n; i++) { double z = -z1 + (i + 0.5) * 2 * z1 / n, to = z > z1 - sz - 0.1 ? x1 - sx - 0.15 : x1 - 0.12; m.Box(new V3(-x1 + 0.12, 0.05, z - 0.07), new V3(to, 0.2, z + 0.07)); } return m; });
            shed.Draw(key, m => m.Box(new V3(x1 - sx, 0, z1 - sz), new V3(x1, 0.9, z1))); fence.Draw(key, m => { foreach (double z in new[] { -z1, z1 }) m.Box(new V3(-x1 - 0.05, 0.25, z - 0.03), new V3(x1 + 0.05, 0.33, z + 0.03)); foreach (double q in new[] { -x1, x1 }) m.Box(new V3(q - 0.03, 0.25, -z1), new V3(q + 0.03, 0.33, z1)); return m; });
            double px = Scene.Pixel; names[0].Text = $"`{L}`"; names[0].At = new V3(0, 0.1, -z1 - 18 * px); names[1].Text = $"`{a}x`"; names[1].At = new V3(-x1 - 20 * px, 0.1, 0); names[2].Text = $"{d}"; names[2].At = new V3(x1 - sx / 2, 0.9, z1 + 20 * px); names[3].Text = $"`{Exact.Poly("x", c, 0)}`"; names[3].At = new V3(x1 + 18 * px, 0.5, z1 - sz / 2); PatternsParts.Frame(Scene, new V3(0, 0.1, 0.2), 10, 6, 0, 48); Scene.LowPitch = 10; Scene.HighPitch = 90;
        }
        Action See(double v, string h) => () => { x.Set(v); Message = h; };
        void Ask()
        {
            int e = d + 2, p1 = 2 * (a + b), p0 = 2 * e;
            Add("1.1", Typed("Perimeter as an expression", 3, 2, "Write an expression for the perimeter of the whole field, in its simplest form.", In("x", Exact.Poly("x", p1, p0)), new[] { $"`2({L}) + 2({a}x)`", $"`= {Exact.Poly("x", 2 * b, p0)} + {2 * a}x`", $"`= {Exact.Poly("x", p1, p0)}`" }, See(3, "Walk around the field. Which four lengths do you add?"), S("two-sides", Exact.Poly("x", a + b, e), "You added only one length and one width. A rectangle has four sides."), S("first-term-only", Exact.Poly("x", p1, e), $"`2({L})`: the 2 multiplies both terms."), S("area", Exact.Poly("x", a * b, a * e, 0), "That is the area. The perimeter is the distance around.")));
            var area = Add("1.2", Typed("Area as an expression", 2, 2, "Write an expression for the area of the whole field. Multiply out the bracket.", In("x", Exact.Poly("x", a * b, a * e, 0), Form.NoBrackets), new[] { $"`{a}x({L})`", $"`= {Exact.Poly("x", a * b, a * e, 0)}`" }, See(4, "Area is length times width."), S("first-term-only", Exact.Poly("x", a * b, 0, e), $"`{a}x` multiplies both terms."), S("x-times-x", Exact.Poly("x", a * b + a * e, 0), "`x * x = x^2`, and not `x`.")));
            Add("1.3", Typed("Subtract expressions", 3, 3, "Vegetables grow on the whole field, except where the shed stands. Write an expression for this area, in its simplest form.", In("x", Exact.Poly("x", a * b, a * e - c * d, 0)), new[] { $"Shed: `{Exact.Poly("x", c, 0)} * {d} = {c * d}x`", $"`{Exact.Poly("x", a * b, a * e, 0)} - {c * d}x`", $"`= {Exact.Poly("x", a * b, a * e - c * d, 0)}`" }, See(3, "Take the floor of the shed away from the field."), S("added", Exact.Poly("x", a * b, a * e + c * d, 0), "The shed takes a part of the field away."), S("only-the-length", Exact.Poly("x", a * b, a * e - c, 0), "First find the area of the shed: length times width.")), See(3, "The grey part is the floor of the shed."));
            Questions[2].Follow = () => { if (!area.Missed) return null; try { var m = Expr.Read(area.Typed.Split('=').Last()); return In("x", $"{area.Typed.Split('=').Last()} - {c * d}x"); } catch (MathError) { return null; } };
            Add("1.4", Typed("Divide by a monomial", 2, 2, $"Another field has an area of `{Exact.Poly("x", a * b * 2, a * e * 2, 0)}` square metres. Simplify `({Exact.Poly("x", a * b * 2, a * e * 2, 0)})/({2 * a}x)` to find its length.", In("x", L), new[] { $"`({2 * a * b}x^2)/({2 * a}x) + ({2 * a * e}x)/({2 * a}x)`", $"`= {L}`" }, () => Message = "Divide each term above the line.", S("first-term-only", Exact.Poly("x", b, 2 * a * e, 0), "Divide both terms, and not only the first one."), S("x-stays", Exact.Poly("x", b, e, 0), "`x^2/x = x`, and `x/x = 1`.")));
            int v = a * val * (b * val + e) - c * val * d; Add("1.5", Typed("Value of an expression", 2, 2, $"Calculate the area where vegetables grow if `x = {val}`.", Num(v, "m²"), new[] { $"`{a * b}({val})^2 + {a * e - c * d}({val})`".Replace("+ -", "- "), $"`= {a * b * val * val} + {(a * e - c * d) * val} = {v}` m²".Replace("+ -", "- ") }, See(val, $"Here `x = {val}`."), S("squared-the-product", (a * b * a * b * val * val + (a * e - c * d) * val).ToString(), "Only `x` is squared.")), See(val, "This is the field for that value of `x`."));
            var sub = Questions[2]; Questions[4].Follow = () => { if (!sub.Missed) return null; try { double w = Expr.Read(sub.Typed.Split('=').Last()).At(_ => val); return Expr.Real(w) ? Num(w) : null; } catch (MathError) { return null; } };
            int far = From(Random, 7, 12), round = p1 * far + p0;
            Add("1.6", Typed("A length from the perimeter", 4, 4, $"On another farm `x` has a different value. The perimeter of the whole field there is {round} m. How long is that field?", Num(b * far + e, "m"), new[] { $"`{Exact.Poly("x", p1, p0)} = {round}`", $"`{p1}x = {round - p0}`, so `x = {far}`", $"Length: `{b}({far}) + {e} = {b * far + e}` m" }, See(6, "First find the value of `x`. Then find the length."), S("only-x", far.ToString(), $"That is `x`. The length is `{L}`."), S("the-width", (a * far).ToString(), "That is the width."), S("half-of-it", Exact.Num(round / 2.0), "That is one length and one width together.")));
        }
    }
}
