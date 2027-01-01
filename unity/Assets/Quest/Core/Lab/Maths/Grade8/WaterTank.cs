using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A school's water tank: fractions of a tank, fractions of an amount, decimals and a percentage.</summary>
    public class WaterTank : Grade8Problem
    {
        int size, a, b, c, d; double bucket; LabSlider level; Shape water; G8Shape wall, band; readonly Sign[] marks = new Sign[5]; double shown;
        Fraction Monday => new Fraction(a, b); Fraction Used => new Fraction(c, d); Fraction Left => Monday - Used;
        public override string Id => "exam-g8-water-tank"; public override string Title => "Water for the vegetable garden"; public override string Topic => Grade8Topic.Fractions;
        public override string Aim => "Calculate with fractions and decimals in one story.";
        public override string Model => "The tank is the same width all the way up, so half the height is half the water.";
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2025 P1, question 4 and 5", "Gauteng, Grade 8 November 2018, question 2.1.2", "Gauteng, Grade 8 November 2019, question 2.1.2", "Ekurhuleni North, Grade 8 November 2017, question 2.1" };
        public override string[] Problem => new[] { $"A school has a tank that holds {Quest.Text.Num(size, 0)} litres of water when it is full. On Monday morning it is `{Monday}` full. During the week the gardeners use water that fills `{Used}` of the whole tank.", $"They carry the water in buckets. One bucket holds {Exact.Num(bucket)} litres." };
        protected override void Build()
        {
            Scene.Room = "AlgebraExamGarden"; (a, b, c, d) = Of(Random, (3, 4, 2, 5), (5, 6, 3, 8), (4, 5, 1, 4), (7, 8, 1, 3), (5, 6, 1, 4), (9, 10, 1, 4)); size = b * d * Of(Random, 40, 60, 80, 100); bucket = Of(Random, 7.5, 12.5, 2.5); while (size * c / d / bucket % 1 > 1e-9) bucket = 2.5;
            wall = new G8Shape(Scene, "94A3B8", 0.25); band = new G8Shape(Scene, "475569"); wall.Draw("one", m => m.Round(V3.Zero, 30, (0, 0), (1.5, 0), (1.5, 4), (1.44, 4), (1.44, 0.05), (0, 0.05))); band.Draw("one", m => { foreach (double y in new[] { 0.0, 1, 2, 3, 3.94 }) m.Round(new V3(0, y, 0), 30, (1.5, 0), (1.54, 0), (1.54, 0.06), (1.5, 0.06)); return m; }); water = Scene.Shape("38BDF8", 0.85);
            string[] t = { "0", "`1/4`", "`1/2`", "`3/4`", "1" }; for (int i = 0; i < 5; i++) { marks[i] = Scene.Label(t[i], 1.5, i, -0.6); marks[i].Pixels = 14; } level = Slider("level", "Water in the tank", 0, 100, 1, Math.Round(Monday.Value * 100), "%"); level.Visible = () => !Sealed; shown = Monday.Value; Message = "Move the slider to change the water."; exact = Monday.Value; level.Changed = () => exact = level.Value / 100; Ask();
        }
        double exact;
        protected override void Pose(double dt) { shown = dt <= 0 ? exact : Ease(shown, exact, 4, dt); double h = 0.05 + Math.Max(0.001, shown) * 3.95; water.Spin(new[] { (0.0, 0.05), (1.42, 0.05), (1.42, h), (0, h) }, 30); PatternsParts.Frame(Scene, new V3(0.2, 2, 0), 6, 4.7, 0, 10); for (int i = 0; i < 5; i++) marks[i].At = new V3(1.56 + 16 * Scene.Pixel, i * 0.985 + 0.05, -0.3); Scene.LowPitch = 4; }
        Action See(Func<double> v, string say) => () => { exact = v(); Message = say; };
        void Ask()
        {
            int l = b * d / (int)Exact.Gcd(b, d); Action full = See(() => Monday.Value, "This is the water on Monday morning.");
            Add("1.1", Typed("Fraction of a number", 2, 1, "How many litres of water are in the tank on Monday morning?", Num(size / b * a, "litres"), new[] { $"`{a}/{b} * {size}`", $"`= {size / b * a}` litres" }, full, S("one-part", (size / b).ToString(), $"That is `1/{b}` of the tank.")));
            var left = Add("1.2", Typed("Subtract fractions", 3, 2, "What fraction of the tank is still full at the end of the week? Give your answer in its simplest form.", Frac(Left), new[] { $"`{Monday} - {Used}`", $"`= {a * l / b}/{l} - {c * l / d}/{l}`", $"`= {Left}`" }, full, S("tops-and-bottoms", b == d ? "1" : new Fraction(a - c, b - d).ToString(), "You subtracted the tops and the bottoms. First write both fractions with the same number below the line.")), See(() => Left.Value, $"`{Left}` of the tank is still full."));
            Add("1.3", Typed("Litres that are left", 2, 2, "How many litres is that?", Num(size * Left.Top / Left.Low, "litres"), new[] { $"`{Left} * {size}`", $"`= {size * Left.Top / Left.Low}` litres" }, null, S("what-was-used", (size / d * c).ToString(), "That is the water that they used.")), See(() => Left.Value, "This is the water that is left."));
            Questions.Last().Follow = () => left.Missed && left.TypedValue > 0 && left.TypedValue < 1 ? Num(Math.Round(size * left.TypedValue, 4)) : null;
            double used = (double)size * c / d;
            Add("1.4", Typed("Divide by a decimal", 3, 2, "How many buckets of water did the gardeners use during the week?", Num(used / bucket, "buckets"), new[] { $"`{c}/{d} * {size} = {Exact.Num(used)}` litres", $"`({Exact.Num(used)})/({Exact.Num(bucket)})`", $"`= {Exact.Num(used / bucket)}` buckets" }, See(() => Used.Value, "This much water was used. How many buckets fit into it?"), S("multiplied", Exact.Num(used * bucket), "You multiplied. How many times does a bucket fit into the water?"), S("whole-tank", Exact.Num(Math.Round(size / bucket, 2)), "That is a full tank. How much did they use?")));
            double next = size * 1.25;
            Add("1.5", Typed("Increase by a percentage", 2, 2, $"The school buys a new tank that holds 25% more than {Quest.Text.Num(size, 0)} litres. How much does it hold?", Num(next, "litres"), new[] { $"`25/100 * {size} = {size / 4.0:0.##}`".Replace('.', ','), $"`{size} + {Exact.Num(size / 4.0)} = {Exact.Num(next)}` litres" }, See(() => 1, "The full tank is 100%."), S("only-the-increase", Exact.Num(size / 4.0), "That is how much more it holds."), S("added-25", (size + 25).ToString(), "25% is not 25 litres.")));
        }
    }
}
