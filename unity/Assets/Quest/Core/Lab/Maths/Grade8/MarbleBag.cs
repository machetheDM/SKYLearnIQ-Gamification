using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A bag of marbles. One marble is drawn and put back, again and again, and the share of each colour comes close to its probability.</summary>
    public class MarbleBag : Grade8Activity
    {
        static readonly string[] Name3 = { "red", "blue", "yellow" }, Ink3 = { Red, Blue, Amber }; int[] bag; readonly int[] count = new int[3]; G8Towers towers; G8Shape[] balls; Shape marks; int last = -1; readonly HashSet<int> kept = new HashSet<int>(); readonly double[] shown = new double[3]; static readonly int[] Steps8 = { 10, 100, 1000 };
        public override string Id => "g8-marble-bag";
        public override string Title => "A marble from the bag";
        public override string Topic => Grade8Topic.Data;
        public override string Aim => "Compare what really happens in many tries with the probability that you calculate.";
        public override string[] Method => new[] { "Count the marbles in the bag. What is the probability of a red one?", "Draw one marble, look at it, and put it back. Do this 10 times, and record the result.", "Go on to 100 tries and to 1 000 tries, and record each time.", "How close do the towers come to the dark marks? Answer the questions." };
        public override string Model => "A computer chooses the marbles here. Each marble has the same chance, as in a well-mixed bag.";
        public override string[] DataSheet => new[] { "Probability `= \"favourable outcomes\"/\"all possible outcomes\"`", "Relative frequency `= \"how often it happened\"/\"number of tries\"`", "A probability is a number from 0 to 1." };
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; do bag = new[] { From(Random, 1, 6), From(Random, 2, 6), From(Random, 1, 5) }; while (!new[] { 8, 10, 12 }.Contains(bag.Sum()) || bag.Distinct().Count() < 3); towers = new G8Towers(Scene, 3, 1.9, -0.2); foreach (var t in towers.All) t.X += 1.5; balls = Ink3.Select(c => new G8Shape(Scene, c)).ToArray(); marks = Scene.Shape(Dark, 1, true);
            void Draw(int n, string id, string label) => Button(id, label, () => { for (int i = 0; i < n; i++) { int p = Random.Next(bag.Sum()); last = p < bag[0] ? 0 : p < bag[0] + bag[1] ? 1 : 2; count[last]++; } Message = n == 1 ? $"A {Name3[last]} marble. Put it back, and draw again." : $"{Tries} tries so far: {count[0]} red, {count[1]} blue and {count[2]} yellow."; }, n == 10).Enabled = () => Tries + n <= 2000;
            Draw(1, "one", "Draw 1 marble"); Draw(10, "ten", "Draw 10 times"); Draw(100, "hundred", "Draw 100 times"); Button("empty", "Start again with 0 tries", () => { Array.Clear(count, 0, 3); last = -1; Message = "Start again. Draw some marbles."; });
            Read("Tries", () => Quest.Text.Num(Tries, 0)); Read("Red", () => $"{count[0]}"); Read("Share of red", () => Tries == 0 ? "–" : Exact.Num(Math.Round(Share(0), 3)) ); Table.Columns = new[] { new Column("Tries", "", 0), new Column("Red", "", 0), new Column("Share of red", "", 3), new Column("Probability of red") }; Table.Needed = 3; Message = $"The bag holds {bag[0]} red, {bag[1]} blue and {bag[2]} yellow marbles. Draw 10 times."; Ask();
        }
        int Tries => count.Sum(); double Share(int i) => Tries == 0 ? 0 : count[i] / (double)Tries;
        protected override Cell[] Measure() { int k = Tries >= 1000 ? 2 : Tries >= 100 ? 1 : Tries >= 10 ? 0 : -1; if (k < 0) { Message = "Draw at least 10 times first."; return null; } if (kept.Contains(k)) { int want = Enumerable.Range(0, 3).FirstOrDefault(i => !kept.Contains(i)); Message = kept.Count == 3 ? "You have all three rows. Answer the questions." : $"You have a row like this. Now make {(want == 0 ? "only 10" : "at least " + Quest.Text.Num(Steps8[want], 0))} tries."; return null; } kept.Add(k); Message = k == 2 ? "With many tries, the share of red comes close to the probability." : "Recorded. What happens with more tries?"; return new Cell[] { Tries, count[0], Share(0), $"`{new Fraction(bag[0], bag.Sum())}`" }; }
        protected override void Tick(double dt)
        {
            const double h = 5.5; for (int i = 0; i < 3; i++) { shown[i] = dt <= 0 ? Share(i) : Ease(shown[i], Share(i), 8, dt); towers[i].Parts.Clear(); towers[i].Parts.Add((Ink3[i], shown[i] * h)); towers[i].Under = Name3[i]; towers[i].Above = Tries == 0 ? "" : Exact.Num(Math.Round(Share(i), 2)); } towers.Draw(); marks.Strips(Enumerable.Range(0, 3).Select(i => (new V3(towers[i].X - 0.75, bag[i] * h / bag.Sum(), -0.85), new V3(towers[i].X + 0.75, bag[i] * h / bag.Sum(), -0.85))), 4 * Scene.Pixel, new V3(0, 0, -1));
            int k = 0; for (int c = 0; c < 3; c++) { var at = Enumerable.Range(k, bag[c]).Select(j => new V3(-3.7 + j % 3 * 0.62, j / 3 * 0.62, -0.2)).ToList(); k += bag[c]; int ink = c; balls[c].Draw("bag", m => { foreach (var q in at) m.Round(q, 14, Enumerable.Range(0, 9).Select(j => (0.28 * Math.Sin(j * Math.PI / 8), 0.28 - 0.28 * Math.Cos(j * Math.PI / 8))).ToArray()); return m; }); } PatternsParts.Frame(Scene, new V3(0, 1.9, 0), 8.6, 4.8, 0, 8); Scene.LowPitch = 2;
        }
        void Ask()
        {
            Action hint(string h) => () => Message = h; int r = From(Random, 2, 6), g = From(Random, 2, 6), w = From(Random, 2, 4), all = r + g + w; Questions.Add(Typed("Probability as a fraction", 2, 1, $"A bag holds {r} red, {g} green and {w} white marbles. You draw one marble. What is the probability that it is red? Write a fraction in simplest form.", Frac(new Fraction(r, all)), new[] { $"All marbles: `{r} + {g} + {w} = {all}`", $"`{r}/{all}`" + (Exact.Gcd(r, all) > 1 ? $"`= {new Fraction(r, all)}`" : "") }, hint("How many marbles are there in all? How many of them are red?"), S("compared-with-the-others", new Fraction(r, g + w).ToString(), "Divide by all the marbles, and count the red ones too.")));
            Questions.Add(Typed("Probability of not", 2, 2, "You draw one marble from the same bag as in question 1. What is the probability that it is not red?", Frac(new Fraction(g + w, all)), new[] { $"`{g} + {w} = {g + w}` marbles are not red", $"`{g + w}/{all}`" + (Exact.Gcd(g + w, all) > 1 ? $"`= {new Fraction(g + w, all)}`" : "") }, hint("Which marbles are not red?"), S("the-red-ones", new Fraction(r, all).ToString(), "That is the probability of red."), S("one-colour", new Fraction(g, all).ToString(), "The white marbles are not red either.")));
            int face = From(Random, 1, 3); string[] ev = { "an even number", "a number larger than 4", "a prime number" }; int[] fav = { 3, 2, 3 }; string[] what = { "2, 4 and 6", "5 and 6", "2, 3 and 5" }; Questions.Add(Typed("Probability with a die", 2, 2, $"You throw a fair die. What is the probability of {ev[face - 1]}?", Frac(new Fraction(fav[face - 1], 6)), new[] { $"These faces fit: {what[face - 1]}", $"`{fav[face - 1]}/6 = {new Fraction(fav[face - 1], 6)}`" }, hint("Which of the six faces fit?"), S("one-face", "1/6", "More than one face fits."), S("one-too-many", new Fraction(fav[face - 1] + 1, 6).ToString(), $"Only these faces fit: {what[face - 1]}.")));
            int q = From(Random, 2, 5), k = From(Random, 1, q - 1), t = q * 10 * From(Random, 4, 12); Questions.Add(Typed("How many do you expect", 2, 2, $"The probability that a spinner stops on blue is `{new Fraction(k, q)}`. You spin it {t} times. How many times do you expect blue?", Num(t * k / q), new[] { $"`{new Fraction(k, q)} * {t}`", $"`= {t * k / q}`" }, hint("What is this fraction of all the spins?"), S("the-others", (t - t * k / q).ToString(), "That is how often you expect another colour."), S("only-divided", new Fraction(t * k, q * q).ToString(), "Take the fraction of the number of spins once.")));
            Questions.Add(Pick("What tries tell you", 1, 2, "A coin showed heads 7 times in 10 tries. Is the coin unfair?", "In only 10 tries, 7 heads happens quite often with a fair coin. After 1 000 tries you could say more.", hint("Look at the row with 10 tries in your table. Was the share close to the probability?"), "You can't say that after only 10 tries", ("Yes, because a fair coin gives exactly 5 heads", "A fair coin gives about half heads in the long run, and not in every 10 tries."), ("No, a coin is always fair", "A coin can be unfair. How could you find out?")));
        }
    }
}
