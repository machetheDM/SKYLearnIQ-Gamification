using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>Three rulers, each one a tenth of the one above it, stretched. The learner finds a decimal number by its tenths, hundredths and thousandths.</summary>
    public class DecimalZoom : Grade8Activity
    {
        int[] goal; int at; readonly HashSet<int> kept = new HashSet<int>(); readonly LabSlider[] digit = new LabSlider[3]; readonly Shape[] bars = new Shape[3], chosen = new Shape[3], rays = new Shape[2]; Shape ticks; readonly Sign[] marks = new Sign[33]; Sign flag;
        public override string Id => "g8-decimal-zoom";
        public override string Title => "Zoom into the number line";
        public override string Topic => Grade8Topic.Fractions;
        public override string Aim => "See the value of each place after the decimal comma, and compare decimals with different numbers of digits.";
        public override string[] Method => new[] { "The top ruler goes from 0 to 1. Choose a tenth, and the second ruler shows it ten times as large.", "Choose a hundredth, and then a thousandth.", "Find the three numbers, and record them.", "Answer the questions." };
        public override string Model => "A number line has no thickness and no end to its zoom. Here we stop at thousandths.";
        public override string[] DataSheet => new[] { "`0,3 = 3/10`, `0,03 = 3/100`, `0,003 = 3/1000`", "`0,4 = 0,40 = 0,400`", "Multiply by 10: each digit moves one place to the left. Divide by 10: one place to the right." };
        static string D(int thousandths) => Exact.Num(thousandths / 1000.0, 3);
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; goal = new[] { 100 * From(Random, 2, 8) + 10 * From(Random, 1, 9), 10 * From(Random, 2, 9), 100 * From(Random, 3, 8) + From(Random, 2, 8) };
            string[] names = { "Tenths", "Hundredths", "Thousandths" }; for (int i = 0; i < 3; i++) { digit[i] = Slider("d" + i, names[i], 0, 9, 1, 0); bars[i] = Scene.Shape("FEF3C7"); bars[i].Boxes(new[] { (new V3(-4, 0, Z(i) - 0.28), new V3(4, 0.08, Z(i) + 0.28)) }); chosen[i] = Scene.Shape(new[] { "F59E0B", "3B82F6", "10B981" }[i]); if (i < 2) rays[i] = Scene.Shape(new[] { "F59E0B", "3B82F6" }[i], 0.35, true); }
            ticks = Scene.Shape("0F172A", 1, true); ticks.Strips(Enumerable.Range(0, 3).SelectMany(i => Enumerable.Range(0, 11).Select(k => (new V3(-4 + k * 0.8, 0.1, Z(i) - 0.28), new V3(-4 + k * 0.8, 0.1, Z(i) + (k % 5 == 0 ? 0.28 : 0.05))))), 0.03, V3.Up); for (int i = 0; i < 33; i++) { marks[i] = Scene.Label("", 0, 0, 0); marks[i].Pixels = 12; } flag = Scene.Label("", 0, 0, 0); flag.Pixels = 17; flag.Colour = Green;
            Button("next", "Next number", () => { at++; foreach (var d in digit) d.Set(0); Say(); }, true).Visible = () => kept.Contains(at) && at < 2; Read("Your number", () => D(Now)); Read("In thousandths", () => $"{Now}");
            Formula = () => $"`{Ink(InkAmber, digit[0].Value)}/10 + {Ink(InkBlue, digit[1].Value)}/100 + {Ink(InkGreen, digit[2].Value)}/1000 = {D(Now)}`"; Table.Columns = new[] { new Column("Number", "", 3), new Column("Tenths", "", 0), new Column("Hundredths", "", 0), new Column("Thousandths", "", 0) }; Table.Needed = 3; Say(); Ask();
        }
        static double Z(int i) => 1.9 - i * 1.75; int Now => (int)(digit[0].Value * 100 + digit[1].Value * 10 + digit[2].Value); void Say() => Message = $"Number {at + 1}. Find {D(goal[at])} on the rulers.";
        protected override Cell[] Measure() { if (kept.Contains(at)) { Message = "You recorded this already."; return null; } if (Now != goal[at]) { Message = $"This is {D(Now)}, and not {D(goal[at])}. {(Now < goal[at] ? "Go to the right." : "Go to the left.")}"; return null; } kept.Add(at); Message = $"{D(Now)} is {Now} thousandths. " + (at < 2 ? "Go to the next number." : "Answer the questions."); return new Cell[] { Now / 1000.0, digit[0].Value, digit[1].Value, digit[2].Value }; }
        protected override void Tick(double dt)
        {
            bool tight = Scene.ScreenWide < 480; double start = 0, size = 1; for (int i = 0; i < 3; i++)
            {
                int k = (int)digit[i].Value; double x = -4 + k * 0.8, z = Z(i); if (i < 2) { chosen[i].Boxes(new[] { (new V3(x, 0.08, z - 0.28), new V3(x + 0.8, 0.12, z + 0.28)) }); rays[i].Set(new[] { new V3(x, 0.02, z - 0.28), new V3(x + 0.8, 0.02, z - 0.28), new V3(4, 0.02, Z(i + 1) + 0.28), new V3(-4, 0.02, Z(i + 1) + 0.28) }, new[] { 0, 1, 2, 0, 2, 3 }); }
                else { chosen[i].Boxes(new[] { (new V3(x - 0.05, 0.08, z - 0.4), new V3(x + 0.05, 0.16, z + 0.4)) }); flag.Text = D(Now); flag.At = new V3(x, 0.1, z - 0.4 - 30 * Scene.Pixel); }
                for (int j = 0; j < 11; j++) { var s = marks[i * 11 + j]; s.Text = D((int)Math.Round((start + j * size / 10) * 1000)); s.At = new V3(-4 + j * 0.8, 0.1, z + 0.28 + 9 * Scene.Pixel); s.Visible = tight ? j % 5 == 0 : i == 0 || j % 2 == 0; } start += k * size / 10; size /= 10;
            }
            PatternsParts.Frame(Scene, new V3(0, 0, 0), 9, 5, 0, 70); Scene.LowPitch = 12; Scene.HighPitch = 90;
        }
        void Ask()
        {
            Action hint(string t) => () => Message = t; int t1 = From(Random, 4, 8); double a = t1 / 10.0, b = ((t1 - 1) * 10 + From(Random, 5, 9)) / 100.0, c = ((t1 - 1) * 100 + From(Random, 10, 49)) / 1000.0; string N(double v) => Exact.Num(v, 3);
            Questions.Add(Pick("Order decimals", 2, 2, "Arrange these numbers from the smallest to the largest: " + string.Join(" ; ", new[] { b, a, c }.Select(N)), $"Write them all with three digits after the comma: {Exact.Fixed(c, 3)} ; {Exact.Fixed(b, 3)} ; {Exact.Fixed(a, 3)}.", hint("Give each number the same number of digits after the comma. 0,4 is 0,400."), string.Join(" ; ", new[] { c, b, a }.Select(N)), (string.Join(" ; ", new[] { a, b, c }.Select(N)), "More digits after the comma don't make a number larger. Compare the tenths first."), (string.Join(" ; ", new[] { b, c, a }.Select(N)), "Compare the tenths, then the hundredths.")));
            double p = From(Random, 3, 9) / 10.0, q = From(Random, 2, 9) / 10.0; Questions.Add(Typed("Multiply decimals", 2, 2, $"Calculate `{N(p)} * {N(q)}`.", Num(Math.Round(p * q, 2)), new[] { $"`{p * 10:0} * {q * 10:0} = {p * q * 100:0}`", $"Tenths times tenths are hundredths, so the answer is `{N(Math.Round(p * q, 2))}`" }, hint("Tenths times tenths are hundredths."), S("one-place", Exact.Num(Math.Round(p * q * 10, 2)), "Count the digits after the comma in both numbers together.")));
            double r = Of(Random, 0.2, 0.3, 0.4, 0.5, 0.6), s = From(Random, 4, 12); double top = Math.Round(r * s, 2); Questions.Add(Typed("Divide decimals", 2, 2, $"Calculate `{N(top)}` divided by `{N(r)}`.", Num(s), new[] { $"Multiply both by 10: `({N(top * 10)})/{r * 10:0}`", $"`= {s}`" }, hint("How many times does the smaller number fit into the larger one?"), S("place", Exact.Num(s / 10), $"Check: `{N(s / 10)} * {N(r)} = {N(s * r / 10)}`.")));
            double m = Math.Round(From(Random, 12, 98) + From(Random, 101, 898) / 1000.0, 3); while ((int)(m * 1000 + 0.5) % 10 < 5) m = Math.Round(m + 0.001, 3); double round = Math.Round(m + 1e-9, 2, MidpointRounding.AwayFromZero);
            Questions.Add(Typed("Round off", 1, 1, $"Round {Exact.Fixed(m, 3)} to two digits after the comma.", Num(round), new[] { "The third digit is 5 or more, so the second digit goes up by 1", $"`{Exact.Fixed(round, 2)}`" }, hint("Look at the third digit after the comma."), S("cut-off", Exact.Num(Math.Floor(m * 100 + 1e-6) / 100), "You only left out the last digit. It is 5 or more, so the digit before it goes up.")));
            double w = From(Random, 11, 29) / 100.0, tot = 12; int n = From(Random, 3, 8); Questions.Add(Typed("Decimals in a story", 3, 2, $"Lwazi buys {n} ribbons of {Exact.Fixed(w + 1, 2)} m each from a roll of {tot} m. How much ribbon is left on the roll?", Num(Math.Round(tot - n * (w + 1), 2), "m"), new[] { $"`{n} * {Exact.Fixed(w + 1, 2)} = {N(n * (w + 1))}`", $"`{tot} - {N(n * (w + 1))}`", $"`= {N(Math.Round(tot - n * (w + 1), 2))}` m" }, hint("How much does he buy altogether?"), S("sold", Exact.Num(Math.Round(n * (w + 1), 2)), "That is what he buys. How much is left?")));
        }
    }
}
