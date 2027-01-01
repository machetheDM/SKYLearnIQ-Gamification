using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>Apples and oranges are packed in equal parcels: HCF, LCM, primes and order of operations.</summary>
    public class FoodParcels : Grade8Problem
    {
        int apples, oranges, tins, g, perA, perO, bus1, bus2; LabSlider parcels; G8Shape red, orange, trays; Sign note;
        public override string Id => "exam-g8-food-parcels"; public override string Title => "Parcels for the food drive"; public override string Topic => Grade8Topic.Whole;
        public override string Aim => "Decide when to use the HCF and when to use the LCM.";
        public override string Model => "Every parcel gets the same fruit. In the scene each row of trays is one group of parcels.";
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2025 P1, question 2.1", "Gauteng, Grade 8 November 2019, question 2.1", "Gauteng, Grade 8 November 2018, question 1.1", "Western Cape, Grade 8 November 2014 P1, question 1.1" };
        public override string[] Problem => new[] { $"A school collects {apples} apples and {oranges} oranges. The learners want to pack them in parcels that are all the same, with no fruit left over.", $"The parcels are fetched by two bakkies. The red bakkie comes every {bus1} days, and the white bakkie comes every {bus2} days. Today both came." };
        protected override void Build()
        {
            Scene.Room = "PatternsCourtyard"; g = Of(Random, 6, 8, 9, 10, 12); (perA, perO) = Of(Random, (2, 3), (3, 4), (3, 5), (4, 5), (2, 5), (5, 3), (4, 3)); apples = g * perA; oranges = g * perO; (bus1, bus2) = Of(Random, (4, 6), (6, 8), (6, 9), (8, 12), (10, 15), (9, 12)); tins = From(Random, 3, 6);
            trays = new G8Shape(Scene, "D6B98C"); red = new G8Shape(Scene, "DC2626"); orange = new G8Shape(Scene, "F97316"); note = Scene.Label("", 0, 0, 0); note.Pixels = 15; parcels = Slider("p", "Number of parcels", 1, 15, 1, 4); parcels.Visible = () => !Sealed;
            Message = "Choose a number of parcels. Is fruit left over?"; Read("Apples left", () => Sealed ? "?" : $"{apples % P}"); Read("Oranges left", () => Sealed ? "?" : $"{oranges % P}"); Ask();
        }
        int P => (int)parcels.Value;
        protected override void Pose(double dt)
        {
            int p = P, a = apples / p, o = oranges / p, cols = 5; string key = p.ToString(); double w = 1.5, d = 1.15; int rows = (p + cols - 1) / cols; V3 C(int i) => new V3((i % cols - 2) * w, 0, (i / cols - (rows - 1) / 2.0) * d);
            trays.Draw(key, m => { for (int i = 0; i < p; i++) m.Box(C(i) - new V3(0.68, 0, 0.5), C(i) + new V3(0.68, 0.06, 0.5)); return m; });
            (double, double)[] ball = { (0, 0), (0.07, 0.01), (0.1, 0.09), (0.07, 0.17), (0, 0.18) }; V3 Seat(int i, int k) => C(i) + new V3(-0.55 + k % 7 * 0.18, 0.06 + k / 35 * 0.15, 0.35 - k / 7 % 5 * 0.18);
            red.Draw(key, m => { for (int i = 0; i < p; i++) for (int k = 0; k < Math.Min(a, 70); k++) m.Round(Seat(i, k), 7, ball); return m; }); orange.Draw(key, m => { for (int i = 0; i < p; i++) for (int k = 0; k < Math.Min(o, 70 - Math.Min(a, 70)); k++) m.Round(Seat(i, a + k), 7, ball); return m; });
            bool fits = apples % p == 0 && oranges % p == 0; note.Text = Sealed ? "" : fits ? $"{a} apples and {o} oranges in each parcel" : "some fruit is left over"; note.Visible = note.Text != ""; note.Colour = fits ? Green : Red; note.At = new V3(0, 0, -(rows - 1) / 2.0 * d - 0.6 - 14 * Scene.Pixel); PatternsParts.Frame(Scene, new V3(0, 0, -0.2), 8, 4.4, 0, 55); Scene.LowPitch = 12; Scene.HighPitch = 90;
        }
        Action See(int p, string say) => () => { parcels.Set(p); Message = say; };
        void Ask()
        {
            var h = Add("1.1", Typed("Highest common factor", 3, 3, "What is the largest number of parcels that they can make?", Num(g, "parcels"), new[] { "The number of parcels must divide both numbers", $"Factors of both {apples} and {oranges}: `{Row(Enumerable.Range(1, g).Where(k => g % k == 0).Select(k => (double)k))}`", $"HCF `= {g}`" }, See(2, "With 2 parcels you can see what is in each one. Try other numbers."), S("lcm", (g * perA * perO).ToString(), "That is the LCM. There can't be more parcels than apples."), S("common-factor", Enumerable.Range(1, g - 1).Last(k => g % k == 0).ToString(), "Nothing is left over, but more parcels are possible.")), See(g, $"{g} parcels, and nothing is left over."));
            Add("1.2", Typed("Share equally", 1, 1, "How many oranges are in each of these parcels?", Num(perO, "oranges"), new[] { $"`{oranges}/{g} = {perO}`" }, null, S("apples", perA.ToString(), "That is the number of apples.")), See(g, $"Each parcel has {perA} apples and {perO} oranges."));
            Questions.Last().Follow = () => h.Missed && h.TypedValue > 0 && oranges % h.TypedValue == 0 ? Num(oranges / h.TypedValue) : null;
            int l = bus1 * bus2 / (int)Exact.Gcd(bus1, bus2);
            Add("1.3", Typed("Lowest common multiple", 3, 3, "After how many days do both bakkies come on the same day again?", Num(l, "days"), new[] { $"Red: `{Row(Enumerable.Range(1, l / bus1).Select(k => (double)k * bus1))}`", $"White: `{Row(Enumerable.Range(1, l / bus2).Select(k => (double)k * bus2))}`", $"LCM `= {l}` days" }, () => Message = "Write down the days on which each bakkie comes.", S("product", (bus1 * bus2).ToString(), "On that day both come, but they also met earlier."), S("hcf", Exact.Gcd(bus1, bus2).ToString(), "On that day no bakkie has come yet. You found the HCF."), S("added", (bus1 + bus2).ToString(), "Does each bakkie come on that day?")));
            var odd = new[] { 51, 57, 87, 91 }; int not = Of(Random, odd); var primes = new[] { 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89 }.OrderBy(_ => Random.Next()).Take(3).ToArray(); int f = Enumerable.Range(2, 50).First(k => not % k == 0);
            Add("1.4", Pick("Prime numbers", 1, 1, "Which of these numbers is not a prime number?", $"`{not} = {f} * {not / f}`, so it has more than two factors.", () => Message = "A prime number has exactly two factors. Try 3 and 7.", $"{not}", ($"{primes[0]}", "Only 1 and the number itself divide it."), ($"{primes[1]}", "Only 1 and the number itself divide it."), ($"{primes[2]}", "Only 1 and the number itself divide it.")));
            int a = 10 * From(Random, 6, 12), b = From(Random, 3, 7), c = From(Random, 2, 6), d = From(Random, 2, 5); int v = a - b * (c + d);
            Add("1.5", Typed("Order of operations", 2, 2, $"Calculate `{a} - {b}({c} + {d})`.", Num(v), new[] { $"`= {a} - {b} * {c + d}`", $"`= {a} - {b * (c + d)} = {v}`" }, () => Message = "Brackets first, then multiply, then subtract.", S("left-to-right", ((a - b) * (c + d)).ToString(), "Multiply before you subtract."), S("first-term-only", (a - b * c - d * -1).ToString(), $"The {b} multiplies both numbers in the bracket.")));
            int h1 = From(Random, 3, 9); var (r, s) = Of(Random, (2, 3), (3, 4), (2, 5), (3, 5), (4, 5), (5, 6)); int one = h1 * r, two = h1 * s, all = h1 * r * s;
            Add("1.6", Typed("A number from its HCF and LCM", 3, 4, $"Two numbers have an HCF of {h1} and an LCM of {all}. One of the numbers is {one}. What is the other number?", Num(two), new[] { $"`{one} = {h1} * {r}` and `{all} = {h1} * {r} * {s}`", $"The other number must bring the {s}, and it has the HCF {h1} in it", $"`{h1} * {s} = {two}`" }, () => Message = $"Write {one} and {all} as {h1} times something.", S("lcm-divided", s.ToString(), $"The other number must also have {h1} as a factor."), S("lcm-over-hcf", (all / h1).ToString(), $"The HCF of {all / h1} and {one} is not {h1}."), S("the-lcm", all.ToString(), $"The HCF of {all} and {one} is {one}, and not {h1}.")));
        }
    }
}
