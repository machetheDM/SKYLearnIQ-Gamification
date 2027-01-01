using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A large number on tiles, with a comma that the learner moves. Each place to the left is one more power of ten.</summary>
    public class BigNumbers : Grade8Activity
    {
        static readonly (string what, long n, string unit)[] Facts = { ("The distance from the Earth to the Moon", 384000, "km"), ("The distance from the Earth to the Sun", 150000000, "km"), ("The distance around the Earth", 40000, "km"), ("The distance from Mars to the Sun", 228000000, "km"), ("The speed of light", 300000, "km/s"), ("The area of South Africa", 1220000, "km²") };
        (string what, long n, string unit)[] tasks; int at; readonly HashSet<int> kept = new HashSet<int>(); LabSlider place, power; Shape tiles, lit; Shape comma; readonly Sign[] digits = new Sign[10]; Handle grip; double shown;
        public override string Id => "g8-big-numbers";
        public override string Title => "The comma that moves";
        public override string Topic => Grade8Topic.Exponents;
        public override string Aim => "Write large numbers in scientific notation: a number from 1 to 10, times a power of 10.";
        public override string[] Method => new[] { "The tiles show a large number. The comma stands at its end.", "Drag the comma until the number in front is 1 or more, and less than 10.", "How many places did it move? Choose that power of 10.", "Record three numbers, and then answer the questions." };
        public override string Model => "The facts are rounded off. The distance to the Moon, for example, changes a little every day.";
        public override string[] DataSheet => new[] { "Scientific notation: `a * 10^n`, where `1 <= a < 10`", "`10^3 = 1000`, and `10^6` is one million" };
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; tasks = Facts.OrderBy(_ => Random.Next()).Take(3).ToArray(); tiles = Scene.Shape("FFFFFF"); lit = Scene.Shape("FDE68A"); comma = Scene.Shape(Red, 1, true); for (int i = 0; i < 10; i++) { digits[i] = Scene.Label("", 0, 0, 0); digits[i].Card = false; digits[i].Pixels = 24; }
            place = Slider("place", "Digits in front of the comma", 1, 9, 1, 9); power = Slider("power", "Power of 10", 0, 9, 1, 0); grip = Scene.Handle("comma", "the comma", V3.Zero, p => place.Set(Math.Round((p.X + Len * W / 2) / W))); grip.Face = V3.Up;
            Button("next", "Next number", () => { at++; Fresh(); }, true).Visible = () => kept.Contains(at) && at < 2; Read("The number", () => Quest.Text.Num(tasks[at].n, 0)); Read("Your number", () => Mine == tasks[at].n ? "equal" : Mine > tasks[at].n ? "too large" : "too small");
            Formula = () => $"`{Ink(InkAmber, Exact.Num(Front, 9))} * 10^{Ink(InkBlue, power.Value)}`"; Table.Columns = new[] { new Column("Number"), new Column("Places moved", "", 0), new Column("Scientific notation") }; Table.Needed = 3; Fresh(); Ask();
        }
        const double W = 0.82; string Digits => tasks[at].n.ToString(); int Len => Digits.Length; double Front => double.Parse(Digits.Substring(0, (int)Math.Min(Len, place.Value))) + (place.Value < Len ? double.Parse("0." + Digits.Substring((int)place.Value), System.Globalization.CultureInfo.InvariantCulture) : 0);
        double Mine => Math.Round(Front * Math.Pow(10, power.Value)); bool Right => place.Value == 1 && power.Value == Len - 1;
        void Fresh() { place.Max = Len; place.Value = Len; power.Value = 0; shown = Len; Message = $"Number {at + 1}. {tasks[at].what} is about {Quest.Text.Num(tasks[at].n, 0)} {tasks[at].unit}. Write it in scientific notation."; }
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this already."; return null; } if (!Right) { Message = place.Value != 1 ? $"{Exact.Num(Front, 9)} is not less than 10. Move the comma further." : Mine > tasks[at].n ? "The power of 10 is too large. Count the places that the comma moved." : "The power of 10 is too small. Count the places that the comma moved."; return null; }
            kept.Add(at); Message = $"The comma moved {Len - 1} places, so the power is `10^{Len - 1}`. " + (at < 2 ? "Go to the next number." : "Answer the questions."); return new Cell[] { Quest.Text.Num(tasks[at].n, 0), Len - 1, $"`{Exact.Num(Front, 9)} * 10^{Len - 1}`" };
        }
        protected override void Tick(double dt)
        {
            double L = Len * W; shown = dt <= 0 ? place.Value : Ease(shown, place.Value, 12, dt); V3 C(int i) => new V3(-L / 2 + (i + 0.5) * W, 0, 0); (V3, V3) B(int i) => (C(i) - new V3(W / 2 - 0.03, 0, 0.55), C(i) + new V3(W / 2 - 0.03, 0.12, 0.55));
            lit.Boxes(Enumerable.Range(0, (int)Math.Min(Len, place.Value)).Select(B)); tiles.Boxes(Enumerable.Range((int)Math.Min(Len, place.Value), Len - (int)Math.Min(Len, place.Value)).Select(B)); for (int i = 0; i < 10; i++) { digits[i].Visible = i < Len; if (i < Len) { digits[i].Text = Digits[i].ToString(); digits[i].At = C(i) + V3.Up * 0.14; } }
            double x = -L / 2 + shown * W; comma.Boxes(new[] { (new V3(x - 0.06, 0.12, -0.62), new V3(x + 0.06, 0.2, -0.38)) }); grip.At = new V3(x, 0.2, -0.95); PatternsParts.Frame(Scene, new V3(0, 0, -0.2), 7.9, 3, 0, 62); Scene.LowPitch = 12; Scene.HighPitch = 90;
        }
        void Ask()
        {
            Action hint(string h) => () => Message = h; int lead = From(Random, 2, 9), d2 = From(Random, 1, 9), d3 = From(Random, 1, 9), n = From(Random, 5, 8); double a = lead + d2 / 10.0 + d3 / 100.0; long big = (long)Math.Round(a * Math.Pow(10, n));
            Questions.Add(Typed("Write in scientific notation", 2, 2, $"Write {Quest.Text.Num(big, 0)} in scientific notation.", new ScienceReply(a, n), new[] { $"The first number must be from 1 to 10: `{Exact.Num(a)}`", $"The comma moves {n} places, so `{Exact.Num(a)} * 10^{n}`" }, hint("Where must the comma stand, so that the number in front is less than 10?"), S("counted-zeros", $"{Exact.Num(a)} * 10^{n - 2}", "Count the places that the comma moves, and not only the zeros.")));
            int m = From(Random, 4, 7); double b = From(Random, 2, 9) + From(Random, 1, 9) / 10.0; long back = (long)Math.Round(b * Math.Pow(10, m));
            Questions.Add(Typed("From scientific notation", 1, 1, $"Write `{Exact.Num(b)} * 10^{m}` as an ordinary number.", Num(back), new[] { $"The comma moves {m} places to the right: {Quest.Text.Num(back, 0)}" }, hint("In which direction does the comma move when you multiply by 10?"), S("added-zeros", (b * 10).ToString("0") + new string('0', m), $"The comma moves {m} places, and the first of them is over the digit after the comma.")));
            int p = From(Random, 5, 8); Questions.Add(Pick("Compare powers of ten", 1, 2, $"Which number is larger: `{Exact.Num(8.9)} * 10^{p}` or `{Exact.Num(1.2)} * 10^{p + 1}`?", $"`1,2 * 10^{p + 1} = 12 * 10^{p}`, and 12 is more than 8,9.", hint("Compare the powers of 10 first."), $"`1,2 * 10^{p + 1}`", ($"`8,9 * 10^{p}`", "One more power of 10 makes the number ten times as large."), ("They are equal", "Write both numbers with the same power of 10.")));
            int u = From(Random, 2, 4), v = 2, r = From(Random, 3, 6), s = From(Random, 2, 5); if (u == 4) u = 3;
            Questions.Add(Typed("Multiply in scientific notation", 3, 3, $"Calculate `({u} * 10^{r})({v} * 10^{s})`. Write your answer in scientific notation.", new ScienceReply(u * v, r + s), new[] { $"`{u} * {v} = {u * v}`", $"`10^{r} * 10^{s} = 10^{r + s}`", $"`{u * v} * 10^{r + s}`" }, hint("Multiply the numbers, and use the law for powers of 10."), S("multiplied-exponents", $"{u * v} * 10^{r * s}", "When you multiply powers, you add the exponents."), S("added-numbers", $"{u + v} * 10^{r + s}", $"Multiply {u} and {v}.")));
            long t = Of(Random, 300L, 500, 600); int mins = Of(Random, 2, 5, 10); Questions.Add(Typed("Scientific notation in a story", 2, 3, $"A satellite sends {t} 000 signals in one minute. How many signals does it send in {mins} minutes? Write your answer in scientific notation.", Sci(t * 1000 * mins), new[] { $"`{t * 1000} * {mins} = {t * 1000 * mins}`", $"`= {Sci(t * 1000 * mins).Model}`" }, hint("Calculate first, and then write the answer with a power of 10.")));
        }
        static Reply Sci(long v) { int n = v.ToString().Length - 1; return new ScienceReply(v / Math.Pow(10, n), n); }
    }
}
