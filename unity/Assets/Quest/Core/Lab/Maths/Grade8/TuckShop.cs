using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A school tuck shop shares its profit and buys a freezer: ratio, percentage and hire purchase.</summary>
    public class TuckShop : Grade8Problem
    {
        int pies, juices, a, b, c, part, cash, off, pd, n, pay; G8Towers towers; Action scene;
        int Deposit => cash * pd / 100; int Whole => Deposit + n * pay; int Sale => cash * (100 - off) / 100;
        public override string Id => "exam-g8-tuck-shop"; public override string Title => "The tuck shop buys a freezer"; public override string Topic => Grade8Topic.Money;
        public override string Aim => "Work with ratio, percentage and hire purchase in one story.";
        public override string Model => "A real contract can also have a service fee and insurance.";
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2025 P1, question 2.3", "Gauteng, Grade 8 November 2019, question 2", "Gauteng, Grade 8 November 2018, question 3.2 and 4.2", "Ekurhuleni North, Grade 8 November 2017, question 2.4" };
        public override string[] Problem => new[]
        {
            $"Learners run the school's tuck shop. On Friday they sold {pies} pies and {juices} juices, and made a profit of {R(part * (a + b + c))}.",
            $"They share the profit between the Grade 8, Grade 9 and Grade 10 classes in the ratio {Rat(a, b, c)}.",
            $"The tuck shop needs a freezer. Its price is {R(cash)}. If they pay cash, they get {off}% discount. On hire purchase they pay a deposit of {pd}% of {R(cash)}, and then {n} monthly payments of {R(pay)}."
        };
        protected override void Build()
        {
            Scene.Room = "PatternsMarket"; var (p, q) = Of(Random, (2, 3), (3, 4), (3, 5), (4, 5), (2, 5)); int k = From(Random, 5, 12); pies = p * k; juices = q * k; (a, b, c) = Of(Random, (2, 3, 4), (3, 2, 5), (1, 3, 4), (4, 3, 5), (2, 1, 3)); part = 10 * From(Random, 5, 14);
            cash = 1000 * From(Random, 3, 8); off = Of(Random, 5, 10, 15); pd = Of(Random, 10, 20); n = Of(Random, 12, 18, 24); pay = (int)Math.Ceiling(cash * (1.2 + 0.05 * Random.Next(5) - pd / 100.0) / n / 10) * 10;
            towers = new G8Towers(Scene, 3, 2.3, -0.4); scene = () => Shares(false); Message = "The blocks show one part of the profit each."; Ask();
        }
        void Shares(bool known) { int[] s = { a, b, c }; for (int i = 0; i < 3; i++) { for (int j = 0; j < s[i]; j++) towers[i].Parts.Add((new[] { Blue, Amber, "10B981" }[i], 0.5)); towers[i].Under = "Grade " + (8 + i); towers[i].Above = known ? R(part * s[i]) : $"{s[i]} {(s[i] == 1 ? "part" : "parts")}"; } }
        void Freezer(bool known)
        {
            double u = 2.9 / Math.Max(cash, Whole); towers[0].Parts.Add((Blue, cash * u)); towers[1].Parts.Add((Blue, Sale * u)); towers[1].Parts.Add(("FCA5A5", (cash - Sale) * u)); towers[2].Parts.Add((Amber, Deposit * u)); for (int i = 0; i < n; i++) towers[2].Parts.Add(("10B981", pay * u));
            towers[0].Under = "price"; towers[1].Under = $"{off}% off"; towers[2].Under = "hire purchase"; towers[0].Above = R(cash); towers[1].Above = known ? R(Sale) : "?"; towers[2].Above = known ? R(Whole) : "?";
        }
        protected override void Pose(double dt) { foreach (var t in towers.All) t.Parts.Clear(); scene(); towers.Draw(); PatternsParts.Frame(Scene, new V3(0, 1.5, -0.4), 7.4, 4.2, 0, 10); Scene.LowPitch = 2; }
        Action See(Action what, string say) => () => { scene = what; Message = say; };
        void Ask()
        {
            Action shares = () => Shares(false), shared = () => Shares(true), plain = () => Freezer(false), known = () => Freezer(true); long g = Exact.Gcd(pies, juices);
            Add("1.1", Typed("Simplify a ratio", 1, 1, "Write the ratio of pies to juices in its simplest form.", Ratio(pies, juices), new[] { $"{Rat(pies, juices)} = {Rat(pies / g, juices / g)}" }, null));
            Add("1.2", Typed("Share in a ratio", 3, 2, "How much money does the Grade 10 class get?", Reply.Money(part * c), new[] { $"Parts: `{a} + {b} + {c} = {a + b + c}`", $"One part: `{part * (a + b + c)}/{a + b + c} = {part}`", $"Grade 10: `{c} * {part} = {part * c}`, so {R(part * c)}" }, See(shares, "Every block is worth the same. How much is one block worth?"),
                S("one-part", part.ToString(), "That is one part. How many parts does Grade 10 get?"), S("divided-by-own-part", Exact.Num(Math.Round(part * (a + b + c) / (double)c, 2)), "Divide the profit by all the parts, and not only by the parts of Grade 10."), S("equal", Exact.Num(Math.Round(part * (a + b + c) / 3.0, 2)), "The classes don't get equal amounts.")), See(shared, "The three amounts add up to the whole profit."));
            Add("1.3", Typed("Price after a discount", 2, 2, "What is the price of the freezer if they pay cash?", Reply.Money(Sale), new[] { $"Discount: `{off}/100 * {cash} = {cash - Sale}`", $"`{cash} - {cash - Sale} = {Sale}`, so {R(Sale)}" }, See(plain, "The red part is the discount."), S("only-the-discount", (cash - Sale).ToString(), "That is the discount. What is left to pay?"), S("took-off-rands", (cash - off).ToString(), $"{off}% is not {R(off)}.")), See(known, "These are the three amounts."));
            var hp = Add("1.4", Typed("Hire purchase price", 3, 2, "How much do they pay altogether if they buy the freezer on hire purchase?", Reply.Money(Whole), new[] { $"Deposit: `{pd}/100 * {cash} = {Deposit}`", $"Payments: `{n} * {pay} = {n * pay}`", $"`{Deposit} + {n * pay} = {Whole}`, so {R(Whole)}" }, See(plain, "Each green block is one monthly payment. What is the yellow block?"),
                S("no-deposit", (n * pay).ToString(), "You forgot the deposit."), S("deposit-of-rands", (pd + n * pay).ToString(), $"The deposit is {pd}% of the price, and not {R(pd)}."), S("added-the-price", (cash + n * pay).ToString(), "The payments replace the price. Add only the deposit.")), See(known, "These are the three amounts."));
            double more = (Whole - cash) * 100.0 / cash;
            Add("1.5", Typed("Percentage increase", 3, 3, $"By what percentage is the hire purchase price more than the price of {R(cash)}? Round your answer to one decimal.", Reply.Rounded(more, 1), new[] { $"`{Whole} - {cash} = {Whole - cash}`", $"`{Whole - cash}/{cash} * 100`", $"`= {Exact.Fixed(more, 1)}`%" }, See(plain, "How much higher is the last tower than the first one? Compare that with the first tower."),
                S("of-the-new-price", Exact.Fixed((Whole - cash) * 100.0 / Whole, 1), "Compare the extra amount with the first price, and not with the larger one."), S("whole-percentage", Exact.Fixed(Whole * 100.0 / cash, 1), "That is the whole hire purchase price as a percentage. How much more than 100% is it?")), See(known, "These are the three amounts."));
            var last = Questions[4]; last.Follow = () => hp.Missed && hp.TypedValue > cash ? Reply.Rounded((hp.TypedValue - cash) * 100.0 / cash, 1) : null;
            int cut = Of(Random, 10, 20, 25, 30, 40), old = 100 * From(Random, 12, 60), sale = old * (100 - cut) / 100;
            Add("1.6", Typed("Price before the discount", 3, 4, $"Another shop takes {cut}% off the price of a fridge. The fridge now costs {R(sale)}. What did it cost before?", Reply.Money(old), new[] { $"`100 - {cut} = {100 - cut}`, so {R(sale)} is {100 - cut}% of the old price", $"1% is `{sale}/{100 - cut} = {Exact.Num((double)sale / (100 - cut))}`", $"100% is {R(old)}" }, () => Message = "What percentage of the old price is left after the discount?", S("added-to-the-sale-price", Exact.Num(sale * (100 + cut) / 100.0), $"The {cut}% was taken from the old price, and not from {R(sale)}."), S("took-it-off-again", Exact.Num(sale * (100 - cut) / 100.0), "The price before the discount was higher, and not lower.")));
        }
    }
}
