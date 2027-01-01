using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A recipe of syrup and water, and a larger mix beside it. The taste is the ratio: it stays the same when both are multiplied, and not when the same is added.</summary>
    public class JuiceRatio : Grade8Activity
    {
        const string Syrup = "EA580C", Water = "38BDF8"; static readonly (int s, int w)[] Recipes = { (2, 3), (1, 3), (3, 4), (2, 5), (3, 5), (1, 4) };
        int a, b, round; (int s, int w, string task)[] rounds; readonly HashSet<int> kept = new HashSet<int>(); LabSlider s, w; bool tasted; double mixed;
        G8Shape cupsS, cupsW, glass; readonly Shape[] juice = new Shape[2]; readonly Sign[] names = new Sign[2];

        public override string Id => "g8-juice-ratio";
        public override string Title => "The same taste";
        public override string Topic => Grade8Topic.Money;
        public override string Aim => "Make a larger mix with the same taste as a recipe, and find out what keeps a ratio the same.";
        public override string[] Method => new[] { "The jug on the left is the recipe: cups of syrup and cups of water.", "Read the task. Set the cups of syrup and water for your own jug.", "Press Taste it. The colour shows the taste too.", "When the taste is the same, record it. Do three mixes, and then answer the questions." };
        public override string Model => "Real syrup also changes with the brand and with ice. Here the taste depends only on the cups of syrup for each cup of water.";
        public override string[] DataSheet => new[] { "A ratio compares amounts of the same kind, in the same unit.", "Equivalent ratios: `a : b = ka : kb`", "To share in the ratio `a : b`, first find the total of the parts, `a + b`." };

        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; (a, b) = Of(Random, Recipes); int k1 = From(Random, 2, 3), k2 = k1 + From(Random, 1, 2), k3 = 24 / b >= 6 && 15 / a >= 6 ? 6 : Math.Min(24 / b, 15 / a); if (k3 == k2 || k3 == k1) k3 = k2 == 4 ? 2 : 4; if (k3 * b > 24 || k3 * a > 15) k3 = 1 + (k1 == 2 ? 2 : 1); if (k3 == k2) k2 = 1;
            if (k2 == 1) k2 = Enumerable.Range(2, 4).First(k => k != k1 && k != k3);
            rounds = new[] { (a * k1, b * k1, $"Use {a * k1} cups of syrup. How much water do you need?"), (a * k2, b * k2, $"You have {b * k2} cups of water. How much syrup do you need?"), (a * k3, b * k3, $"Make {(a + b) * k3} cups of juice altogether.") };
            cupsS = new G8Shape(Scene, Syrup); cupsW = new G8Shape(Scene, Water); for (int i = 0; i < 2; i++) { juice[i] = Scene.Shape("FFFFFF"); names[i] = Scene.Label("", 0, 0, 0); names[i].Pixels = 15; }
            glass = new G8Shape(Scene, "E0F2FE", 0.28);
            s = Slider("s", "Cups of syrup", 1, 15, 1, 1, "", () => tasted = false); w = Slider("w", "Cups of water", 1, 24, 1, 1, "", () => tasted = false);
            Button("taste", "Taste it", Taste, true).Visible = () => !tasted; Button("next", "Next mix", () => { round++; tasted = false; Say(); }, true).Visible = () => kept.Contains(round) && round < 2;
            Read("Recipe", () => $"{a} : {b}"); Read("Your mix", () => $"{s.Value} : {w.Value}"); Read("Cups altogether", () => $"{s.Value + w.Value}");
            Formula = () => $"syrup : water `= {Ink(InkAmber, s.Value)} : {Ink(InkBlue, w.Value)}`";
            Table.Columns = new[] { new Column("Syrup", "cups", 0), new Column("Water", "cups", 0), new Column("Altogether", "cups", 0), new Column("Times the recipe", "", 0) }; Table.Needed = 3; Say(); Ask();
        }
        void Say() => Message = $"Mix {round + 1}. The recipe is {a} {(a == 1 ? "cup" : "cups")} of syrup to {b} cups of water. {rounds[round].task}";
        bool Same => (int)s.Value * b == (int)w.Value * a;
        bool Fits => round == 0 ? s.Value == rounds[0].s : round == 1 ? w.Value == rounds[1].w : s.Value + w.Value == rounds[2].s + rounds[2].w;

        void Taste()
        {
            tasted = true; int p = (int)s.Value, q = (int)w.Value;
            if (Same && Fits) { Message = $"The same taste. Your mix is {p / a} times the recipe. Record it."; return; }
            string why = p - a == q - b && p != a ? $" You added {p - a} to both numbers. That changes the ratio." : "";
            Message = Same ? "It has the same taste, but read the task again: " + rounds[round].task : (p * b > q * a ? "Too strong: there is too much syrup for this water." : "Too weak: there is too much water for this syrup.") + why;
        }
        protected override Cell[] Measure()
        {
            if (kept.Contains(round)) { Message = "You recorded this mix. Go to the next one."; return null; }
            if (!Same || !Fits) { Message = "Record a mix that has the same taste and fits the task."; return null; }
            kept.Add(round); Message = round < 2 ? "Recorded. Go to the next mix." : "Three mixes are done. By what did you multiply each time? Answer the questions.";
            return new Cell[] { s.Value, w.Value, s.Value + w.Value, s.Value / a };
        }

        static string Colour(double part) => Mix("DDF3FF", "F2640C", Math.Pow(part, 0.7));
        protected override void Tick(double dt)
        {
            double[] x = { -2.35, 2.35 }; (int s, int w)[] now = { (a, b), ((int)s.Value, (int)w.Value) };
            string key = $"{now[1]}"; IEnumerable<V3> Cups(int side, bool syrup) { var (p, q) = now[side]; int from = syrup ? 0 : (p + 5) / 6 * 6, n = syrup ? p : q; for (int i = 0; i < n; i++) { int k = from + i; yield return new V3(x[side] + (k % 6 - 2.5) * 0.52, 0, -0.15 - k / 6 * 0.52); } }
            cupsS.Draw(key, m => { foreach (int i in new[] { 0, 1 }) foreach (var at in Cups(i, true)) m.Cup(at, 0.5); return m; }); cupsW.Draw(key, m => { foreach (int i in new[] { 0, 1 }) foreach (var at in Cups(i, false)) m.Cup(at, 0.5); return m; });
            glass.Draw("one", m => { foreach (double c in x) m.Round(new V3(c, 0, 1.5), 28, (0, 0.02), (1.05, 0.02), (1.1, 2.9), (1.04, 2.9), (1.0, 0.1), (0, 0.1)); return m; });
            mixed = dt <= 0 ? now[1].s + now[1].w : Ease(mixed, now[1].s + now[1].w, 6, dt);
            for (int i = 0; i < 2; i++)
            {
                double high = Math.Max(0.2, (i == 0 ? a + b : mixed) / 39.0 * 2.7); juice[i].Spin(new[] { (0.0, 0.1), (0.99, 0.1), (0.99 + 0.035 * high / 2.9, 0.1 + high), (0, 0.1 + high) }, 26); juice[i].At = new V3(x[i], 0, 1.5); juice[i].Colour = Colour((double)now[i].s / (now[i].s + now[i].w));
                names[i].Text = i == 0 ? "recipe" : tasted ? Same ? "same taste" : (int)s.Value * b > (int)w.Value * a ? "too strong" : "too weak" : "your mix"; names[i].Colour = i == 1 && tasted ? Same ? Green : Red : Dark; names[i].At = new V3(x[i], 2.9 + 14 * Scene.Pixel, 1.5);
            }
            PatternsParts.Frame(Scene, new V3(0, 0.9, 0), 8.4, 5.2, 0, 24); Scene.LowPitch = 8;
        }

        Action See(string say, int p, int q) => () => { s.Set(p); w.Set(q); tasted = false; Message = say; };
        void Ask()
        {
            var (ml, litres) = Of(Random, (250, 2), (200, 1), (400, 1), (750, 2), (500, 3), (300, 2), (150, 1)); long g = Exact.Gcd(ml, litres * 1000);
            Questions.Add(Typed("Simplify a ratio with units", 2, 2, $"Write the ratio {ml} ml of syrup to {litres} {(litres == 1 ? "litre" : "litres")} of water in its simplest form.", Ratio(ml, litres * 1000), new[] { $"{litres} {(litres == 1 ? "litre" : "litres")} `= {litres * 1000}` ml", $"`{ml} : {litres * 1000} = {ml / g} : {litres * 1000 / g}`" }, () => Message = "Both amounts must have the same unit before you compare them. How many millilitres are in a litre?",
                S("units", Simplest(ml, litres), "The units are different. Change litres to millilitres first.")));
            int c = Of(Random, 8, 9, 7, 10, 11); while (c * a > 40 || c * b > 60) c--; int water = c * b;
            Questions.Add(Typed("Find the missing amount", 2, 2, $"For a party you use {water} cups of water with the recipe {a} : {b}. How many cups of syrup do you need?", Num(c * a, "cups"), new[] { $"`{water} / {b} = {c}`, so the mix is {c} times the recipe".Replace($"{water} / {b}", $"{water}/{b}"), $"`{a} * {c} = {c * a}` cups" }, See("The recipe is multiplied by the same number for syrup and for water.", a * 2, b * 2),
                S("added", (water - b + a).ToString(), "You added the same number to both. A ratio stays the same only when you multiply both."), S("other-way", (water * 2).ToString(), "Which amount is larger in the recipe, the syrup or the water?")));
            var (p, q, t) = Of(Random, (2, 3, 4), (1, 3, 5), (2, 3, 7), (1, 2, 5), (3, 4, 5)); int part = 10 * From(Random, 4, 15), all = part * (p + q + t);
            Questions.Add(Typed("Share in a ratio", 3, 2, $"Anele, Ben and Chris sell juice. They share {R(all)} in the ratio {p} : {q} : {t}. How much does Chris get?", Reply.Money(part * t), new[] { $"Parts: `{p} + {q} + {t} = {p + q + t}`", $"One part: `{all}/{p + q + t} = {part}`", $"Chris: `{t} * {part} = {part * t}`, so {R(part * t)}" }, () => Message = "How many equal parts are there altogether? What is one part worth?",
                S("one-part", (part).ToString(), "That is one part. How many parts does Chris get?"), S("divided-by-own-part", Exact.Num(Math.Round((double)all / t, 2)), $"You divided by {t}. Divide by the total of the parts first."), S("equal", Exact.Num(Math.Round(all / 3.0, 2)), "You shared equally. The ratio says that the shares are different.")));
            var (up, down) = Of(Random, (5, 3), (7, 4), (4, 3), (5, 2), (8, 5), (7, 5)); int old = down * From(Random, 4, 12);
            Questions.Add(Typed("Increase in a ratio", 2, 2, $"The stall sold {old} cups yesterday. Today it sold more, in the ratio today : yesterday = {up} : {down}. How many cups did it sell today?", Num(old / down * up, "cups"), new[] { $"`{old} * {up}/{down}`", $"`= {old / down * up}` cups" }, () => Message = $"Yesterday is {down} parts. What is one part?",
                S("upside-down", Exact.Num(Math.Round((double)old * down / up, 2)), "Today must be more than yesterday. Which number of the ratio belongs to today?"), S("added", (old + up - down).ToString(), "You added the difference. Find one part, and multiply.")));
            int n = From(Random, 2, 5);
            Questions.Add(Pick("Adding changes a ratio", 1, 3, $"Zanele adds {n} cups of syrup and {n} cups of water to the recipe {a} : {b}. How does it taste now?", $"The new ratio is `{a + n} : {b + n}`, and not `{a} : {b}`. The same number of cups is a bigger change for the smaller number, so there is more syrup for each cup of water.", See("Look at the colour of this mix, and then at the recipe.", a + n, b + n),
                "It is stronger", ("It is the same", "Work out the new ratio. Is it equivalent to the recipe?"), ("It is weaker", "Compare how much syrup there is for one cup of water.")));
        }
    }
}
