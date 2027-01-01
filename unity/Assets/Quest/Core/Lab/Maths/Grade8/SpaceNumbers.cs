using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>Scientific notation and the laws of exponents, with two planets around their star.</summary>
    public class SpaceNumbers : Grade8Problem
    {
        double near; int n, times; LabSlider day; Shape star, one, two, ringOne, ringTwo; readonly Sign[] names = new Sign[3];
        public override string Id => "exam-g8-space-numbers"; public override string Title => "Numbers in space"; public override string Topic => Grade8Topic.Exponents;
        public override string Aim => "Use scientific notation and the laws of exponents.";
        public override string Model => "The star and the planets are drawn much too large. At the true scale you would not see them.";
        public override string[] DataSheet => new[] { "`a^m * a^n = a^(m+n)`", "`a^m/a^n = a^(m-n)`", "`(a^m)^n = a^(m*n)`", "`a^0 = 1`" };
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2025 P1, question 6", "KwaZulu-Natal, Grade 8 November 2023 P1, question 3.2", "Gauteng, Grade 8 November 2020, question 4", "Gauteng, Grade 8 November 2018, question 3.1 and 6.2" };
        public override string[] Problem => new[] { $"In a story, planet Ada moves around a star at a distance of {Quest.Text.Num(near * Math.Pow(10, n), 0)} km. Planet Bheki is {times} times as far from the star as planet Ada." };
        protected override void Build()
        {
            Scene.Room = ""; near = Of(Random, 1.2, 1.5, 2.1, 2.4, 3.1); n = From(Random, 7, 8); times = Of(Random, 2, 3); star = Scene.Shape("FDB813", 1, true).Ball(0.55, 24); one = Scene.Shape("3B82F6").Ball(0.2, 18); two = Scene.Shape("DC6B3F").Ball(0.27, 18); ringOne = Scene.Shape("94A3B8", 0.8, true).Ring(1.48, 1.52, 60); ringTwo = Scene.Shape("94A3B8", 0.8, true).Ring(1.5 * times - 0.02, 1.5 * times + 0.02, 70); string[] t = { "star", "Ada", "Bheki" }; for (int i = 0; i < 3; i++) { names[i] = Scene.Label(t[i], 0, 0, 0); names[i].Pixels = 14; }
            day = Slider("day", "Time", 0, 100, 1, 10); Message = "Move the slider, and the planets move around the star."; Ask();
        }
        protected override void Pose(double dt)
        {
            double a = day.Value / 100 * Math.PI * 4, b = 0.8 + day.Value / 100 * Math.PI * 1.4, r = 1.5 * times; one.At = new V3(1.5 * Math.Cos(a), 0, 1.5 * Math.Sin(a)); two.At = new V3(r * Math.Cos(b), 0, r * Math.Sin(b)); star.At = V3.Zero; double u = Scene.Pixel; names[0].At = new V3(0, 0.55 + 12 * u, 0); names[1].At = one.At + V3.Up * (0.2 + 12 * u); names[2].At = two.At + V3.Up * (0.27 + 12 * u); PatternsParts.Frame(Scene, V3.Zero, r * 2 + 1, r * 1.3 + 1, 0, 38); Scene.LowPitch = 5;
        }
        Action See(double v, string say) => () => { day.Set(v); Message = say; };
        void Ask()
        {
            string v = Of(Random, "x", "a", "m");
            Add("1.1", Typed("Write in scientific notation", 2, 1, "Write the distance of planet Ada in scientific notation.", new ScienceReply(near, n), new[] { $"The comma moves {n} places", $"`{Exact.Num(near)} * 10^{n}` km" }, See(20, "The first number must be 1 or more, and less than 10."), S("counted-zeros", $"{Exact.Num(near)} * 10^{n - 1}", "Count the places that the comma moves, and not only the zeros.")));
            double far = Math.Round(near * times, 2); Add("1.2", Typed("Scientific notation in a story", 2, 2, "How far is planet Bheki from the star? Write your answer in scientific notation.", new ScienceReply(far, n), new[] { $"`{times} * {Exact.Num(near)} = {Exact.Num(far)}`", $"`{Exact.Num(far)} * 10^{n}` km" }, See(50, $"Bheki is {times} times as far away as Ada."), S("power-times", $"{Exact.Num(near)} * 10^{n * times}", "Multiply only the first number. The power of 10 stays.")), See(70, "Compare the two distances."));
            int a = From(Random, 2, 5), b = From(Random, 3, 6), c = From(Random, 2, a + b - 2);
            Add("1.3", Typed("Multiply and divide powers", 3, 2, $"Simplify `({v}^{a} * {v}^{b})/{v}^{c}`.", In(v, a + b - c == 1 ? v : $"{v}^{a + b - c}"), new[] { $"`{v}^({a} + {b}) = {v}^{a + b}`", $"`{v}^({a + b} - {c})`", $"`= {(a + b - c == 1 ? v : $"{v}^{a + b - c}")}`" }, () => Message = "First the line above, and then divide.", S("multiplied-exponents", $"{v}^{Math.Max(2, a * b - c)}", "Add the exponents when you multiply powers."), S("did-not-divide", $"{v}^{a + b}", $"You still have to divide by `{v}^{c}`.")));
            int k = From(Random, 2, 3), p = From(Random, 2, 4), q = From(Random, 2, 3); string w = v == "a" ? "b" : "y"; int kp = (int)Math.Pow(k, q); var two = In(v, $"{kp}{v}^{p * q}{w}^{q}"); two.Keys = new[] { v, w, "^" }; two.Hint = "an expression";
            Add("1.4", Typed("Power of a product", 3, 2, $"Simplify `({k}{v}^{p} {w})^{q}`.", two, new[] { $"`{k}^{q} = {kp}`", $"`({v}^{p})^{q} = {v}^{p * q}` and `{w}^{q}`", $"`{kp}{v}^{p * q}{w}^{q}`".Replace($"{v}^{p * q}{w}", $"{v}^{p * q} {w}") }, () => Message = $"The whole bracket stands there {q} times.", S("number-forgotten", $"{k}{v}^{p * q}{w}^{q}", $"The {k} also gets the exponent {q}."), S("added-exponents", $"{kp}{v}^{p + q}{w}^{q}", "Multiply the exponents here."), S("letter-forgotten", $"{kp}{v}^{p * q}{w}", $"The `{w}` is inside the bracket too.")));
            int e = From(Random, 2, 4), f = From(Random, 5, 12), g = From(Random, 2, 9); Add("1.5", Typed("The exponent 0", 2, 2, $"Calculate `{e}^3 - {g} * {f}^0`.", Num(e * e * e - g), new[] { $"`{f}^0 = 1`", $"`{e * e * e} - {g} = {e * e * e - g}`" }, () => Message = "Any number except 0 to the power 0 has the same value.", S("zero", (e * e * e).ToString(), $"`{f}^0` is 1, and not 0."), S("power-as-times", (e * 3 - g).ToString(), $"`{e}^3 = {e} * {e} * {e}`.")));
            int i3 = From(Random, 2, 4), i2 = From(Random, 2, 5), cc = Of(Random, 2, 3);
            Add("1.6", Typed("Powers with different bases", 3, 4, $"`{cc * cc * cc}^{i3} * {cc * cc}^{i2} = {cc}^n`. Determine `n`.", Num(3 * i3 + 2 * i2, "n = …"), new[] { $"`{cc * cc * cc} = {cc}^3` and `{cc * cc} = {cc}^2`", $"`({cc}^3)^{i3} * ({cc}^2)^{i2} = {cc}^{3 * i3} * {cc}^{2 * i2}`", $"`n = {3 * i3} + {2 * i2} = {3 * i3 + 2 * i2}`" }, () => Message = $"Write both bases as powers of {cc}.", S("added-exponents", (i3 + i2).ToString(), "You may add exponents only when the bases are the same."), S("multiplied-all", (6 * i3 * i2).ToString(), $"Add `{3 * i3}` and `{2 * i2}`, because the two powers are multiplied."), S("added-inside", (3 + i3 + 2 + i2).ToString(), $"`({cc}^3)^{i3} = {cc}^(3 * {i3})`.")));
        }
    }
}
