using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, finance and growth. A furniture shop sells on hire purchase: a deposit now, then equal monthly instalments for a loan
    /// with simple interest on the whole loan for the whole time. The learner sets the monthly instalment until the instalments pay back
    /// exactly what is owed. Two bars compare the two amounts. The questions add inflation, population growth and exchange rates.
    /// </summary>
    public class HirePurchaseShop : MathsActivity, IGrade10
    {
        const string Owed = "DC2626", Paid = "2563EB", Cash = "16A34A";
        static readonly string[] Things = { "fridge", "television", "bed", "washing machine", "lounge suite", "laptop" };
        class Deal { public string Thing; public int Price, Deposit, Rate, Years; public double Loan => Price * (1 - Deposit / 100.0); public double Owe => Loan * (1 + Rate / 100.0 * Years); public int Months => 12 * Years; public double Each => Owe / Months; }
        Deal[] deals; int round; bool asked; Deal shown;
        Plane plane; Outline owe, pay, price; readonly Outline[] blocks = new Outline[36]; Name oweName, payName, priceName;
        LabSlider each;

        public override string Id => "hire-purchase-shop";
        public override string Title => "Pay it off month by month";
        public override string Topic => "Finance and growth";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Work out the monthly instalment of a hire purchase deal, and see how much more it costs than paying cash.";
        public override string[] Method => new[]
        {
            "You pay a deposit now. The rest of the price is a loan, with simple interest on the whole loan for the whole time.",
            "The green bar is the cash price. The red bar is the loan with its interest: what you owe. The blue bar is all your monthly instalments together.",
            "Set the monthly instalment until the blue bar is exactly as high as the red bar. Then record it.",
            "Three deals make the round. Then answer the questions."
        };
        public override string Model => "Real hire purchase also adds insurance and fees each month. Here there is only the interest.";
        public override string[] DataSheet => new[] { "Simple interest: `A = P(1 + in)`", "Compound growth: `A = P(1 + i)^n`", "Monthly instalment `= A/(\"number of months\")`" };

        Deal Make()
        {
            while (true)
            {
                var d = new Deal { Thing = Things[Random.Next(Things.Length)], Price = 100 * (40 + Random.Next(160)), Deposit = new[] { 10, 15, 20, 25 }[Random.Next(4)], Rate = new[] { 12, 15, 18, 20, 24 }[Random.Next(5)], Years = 1 + Random.Next(3) };
                if (Math.Abs(d.Each - Math.Round(d.Each)) < 1e-9 && d.Each <= 1500) return d;
            }
        }

        protected override void Build()
        {
            Scene.Room = "FinanceStreet"; deals = new[] { Make(), Make(), Make() };
            plane = new Plane(Scene, -1, 11, -1.2, 11, 0.8, 0.8) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.97 };
            price = plane.Polygon(Cash, Cash, (0, 0)); price.Alpha = 0.5; owe = plane.Polygon(Owed, Owed, (0, 0)); owe.Alpha = 0.5; pay = plane.Polygon(Paid, null, (0, 0)); pay.Pixels = 3;
            for (int i = 0; i < blocks.Length; i++) { blocks[i] = plane.Polygon("1D4ED8", Paid, (0, 0)); blocks[i].Alpha = 0.35; blocks[i].Pixels = 1; }
            priceName = plane.Name("", 1.5, 0, 90, "15803D"); oweName = plane.Name("", 5, 0, 90, "B91C1C"); payName = plane.Name("", 8.5, 0, 90, "1D4ED8");
            foreach (var n in new[] { priceName, oweName, payName }) { n.Fixed = true; n.Pixels = 14; }
            var baseLine = plane.Line("0F172A", (-0.5, 0), (10.5, 0)); baseLine.Pixels = 3;
            each = Slider("each", "Monthly instalment", 0, 1500, 1, 100, "R"); each.Format = v => "R" + Num(v); each.Visible = () => !asked;
            Button("back", "Back to the shop", () => { asked = false; shown = null; Clue(); }, true).Visible = () => asked;
            Formula = () => $"{Now.Thing}: {R(Now.Price)}, {Now.Deposit}% deposit, {Now.Rate}% p.a. simple interest, {Now.Years} {(Now.Years == 1 ? "year" : "years")}";
            Read("Deposit", () => R(Now.Price * Now.Deposit / 100.0)); Read("Loan", () => R(Now.Loan)); Read("Instalments", () => $"{Now.Months}");
            Table.Columns = new[] { new Column("Item"), new Column("Price", "R", 0), new Column("Loan", "R", 0), new Column("Owed", "R", 0), new Column("Instalment", "R", 0), new Column("Extra cost", "R", 0) }; Table.Needed = 3; Table.MaxRows = 3;
            Clue(); Ask();
        }

        Deal Now => asked && shown != null ? shown : deals[Math.Min(round, 2)];
        double Instalment => asked && shown != null ? shown.Each : each.Value;
        void Clue() => Message = round > 2 ? "All three deals are recorded. Compare the extra cost with the price. Then answer the questions." : $"Deal {round + 1} of 3: set the monthly instalment so that the {Now.Months} instalments pay back exactly what is owed. Then record it.";

        protected override Cell[] Measure()
        {
            if (asked) { Message = "Go back to the shop first."; return null; }
            if (round > 2) { Clue(); return null; }
            var d = deals[round]; double paid = each.Value * d.Months;
            if (Math.Abs(paid - d.Owe) > 0.5) { Message = paid > d.Owe ? $"{d.Months} × {R(each.Value)} = {R(paid)}. That is more than you owe." : $"{d.Months} × {R(each.Value)} = {R(paid)}. That is not enough. First work out the interest: `I = Pin`."; return null; }
            double deposit = d.Price * d.Deposit / 100.0; var row = new Cell[] { d.Thing, d.Price, d.Loan, d.Owe, each.Value, deposit + paid - d.Price }; round++; each.Value = 100; Clue(); Message = "Recorded. " + Message; return row;
        }

        protected override void Tick(double dt)
        {
            plane.Fill(64, 62); var d = Now; double top = Math.Max(d.Price, d.Owe) * 1.3, k = 10 / top, x = Instalment, paid = x * d.Months;
            (double, double)[] Bar(double x0, double h) => new[] { (x0, 0.0), (x0 + 2.4, 0.0), (x0 + 2.4, h), (x0, h) };
            price.To(Bar(0.3, d.Price * k)); price.Closed = true; owe.To(Bar(3.8, d.Owe * k)); owe.Closed = true; pay.To(Bar(7.3, Math.Min(paid, top * 1.05) * k)); pay.Closed = true;
            for (int i = 0; i < blocks.Length; i++)
            {
                bool on = i < d.Months; blocks[i].Visible = on; if (!on) continue;
                double y0 = i * x * k, y1 = (i + 1) * x * k; if (y0 > 10.5) { blocks[i].Visible = false; continue; } blocks[i].To(Bar(7.3, 0).Select((p, j) => (p.Item1, j < 2 ? y0 : Math.Min(y1, 10.5))).ToArray()); blocks[i].Closed = true;
            }
            bool narrow = Scene.ScreenWide < 520; priceName.To(1.5, d.Price * k + 0.6); priceName.Text = narrow ? R(d.Price) : $"price {R(d.Price)}";
            oweName.To(5, d.Owe * k + 0.6); oweName.Text = asked ? (narrow ? R(d.Owe) : $"owed {R(d.Owe)}") : narrow ? "?" : "owed";
            payName.To(8.5, Math.Min(paid * k, 10.5) + 0.6); payName.Text = narrow ? R(paid) : $"paid {R(paid)}";
        }

        // ---- the questions
        Action Look(string say, Deal d) => () => { asked = true; shown = d; Message = say; };

        void Ask()
        {
            // 1. the monthly instalment
            var d1 = Make(); double dep1 = d1.Price * d1.Deposit / 100.0;
            Questions.Add(new Question
            {
                Concept = "The monthly instalment", Marks = 4, Level = 2, Unit = "R", Ask = $"A {d1.Thing} costs {R(d1.Price)}. On hire purchase you pay a {d1.Deposit}% deposit, and the rest over {d1.Years} {(d1.Years == 1 ? "year" : "years")} at {d1.Rate}% p.a. simple interest. Calculate the monthly instalment.", Reply = Reply.Rounded(d1.Each, 2),
                Slips = { new Slip { Code = "interest-on-price", Typed = () => Fixed(d1.Price * (1 + d1.Rate / 100.0 * d1.Years) / d1.Months - dep1 / d1.Months, 2), Help = "The interest is only on the loan, the price after the deposit." }, new Slip { Code = "no-interest", Typed = () => Fixed(d1.Loan / d1.Months, 2), Help = "The loan grows with the interest before you divide it into instalments." } },
                Working = () => new[] { $"Loan `= {Amount(d1.Price)} - {Amount(dep1)} = {Amount(d1.Loan)}`", $"`A = {Amount(d1.Loan)}(1 + {Rate(d1.Rate / 100.0)} * {d1.Years}) = {Amount(d1.Owe)}`", $"Instalment `= {Amount(d1.Owe)}/{d1.Months} = R{Fixed(d1.Each, 2)}`" },
                Show = Look("The red bar is what is owed: the loan with its interest.", d1), Prove = Look("The instalments pay back exactly what is owed.", d1)
            });

            // 2. how much more than cash
            var d2 = Make(); double extra = d2.Price * d2.Deposit / 100.0 + d2.Owe - d2.Price;
            Questions.Add(new Question
            {
                Concept = "How much more than cash", Marks = 2, Level = 2, Unit = "R", Ask = $"A {d2.Thing} costs {R(d2.Price)} cash. On hire purchase, the deposit is {R(d2.Price * d2.Deposit / 100.0)} and then {d2.Months} instalments of {R(d2.Each)}. How much more do you pay on hire purchase?", Reply = Reply.Rounded(extra, 2),
                Slips = { new Slip { Code = "forgot-deposit", Typed = () => Fixed(d2.Owe - d2.Price, 2), Help = "The deposit is part of what you pay too." } },
                Working = () => new[] { $"Paid `= {Amount(d2.Price * d2.Deposit / 100.0)} + {d2.Months} * {Amount(d2.Each)} = {Amount(d2.Price * d2.Deposit / 100.0 + d2.Owe)}`", $"Extra `= {Amount(d2.Price * d2.Deposit / 100.0 + d2.Owe)} - {Amount(d2.Price)} = R{Fixed(extra, 2)}`" },
                Show = Look("Compare what you pay in the end, the deposit and the instalments, with the green price.", d2)
            });

            // 3. the rate of a hire purchase deal
            var d3 = Make();
            Questions.Add(new Question
            {
                Concept = "The rate of a hire purchase deal", Marks = 3, Level = 3, Unit = "%", Ask = $"After the deposit, the loan on a {d3.Thing} is {R(d3.Loan)}. The buyer pays {d3.Months} instalments of {R(d3.Each)}. Calculate the rate of simple interest per year.", Reply = Reply.Rounded(d3.Rate, 0),
                Slips = { new Slip { Code = "forgot-years", Typed = () => Fixed(d3.Rate * d3.Years, 0), Help = $"The interest is for {d3.Years} years. Use `A = P(1 + in)` with `n = {d3.Years}`." } },
                Working = () => new[] { $"`A = {d3.Months} * {Amount(d3.Each)} = {Amount(d3.Owe)}`", $"`{Amount(d3.Owe)} = {Amount(d3.Loan)}(1 + i * {d3.Years})`", $"`i = {Rate(d3.Rate / 100.0)}`, so {d3.Rate}% p.a." }
            });
            if (d3.Years == 1) Questions.Last().Slips.Clear();

            // 4. inflation into the future
            int now4 = 20 * (20 + Random.Next(80)), y4 = 3 + Random.Next(6); double inf4 = new[] { 4.5, 5, 5.5, 6, 6.5, 7 }[Random.Next(6)], later = Compound(now4, inf4 / 100, y4);
            Questions.Add(new Question
            {
                Concept = "Inflation into the future", Marks = 2, Level = 1, Unit = "R", Ask = $"A school uniform costs {R(now4)} now. What will it cost in {y4} years if inflation is {Num(inf4)}% p.a.?", Reply = Reply.Rounded(later, 2),
                Slips = { new Slip { Code = "simple-instead", Typed = () => Fixed(Simple(now4, inf4 / 100, y4), 2), Help = "Inflation is compound growth: each year the new price grows again." } },
                Working = () => new[] { $"`A = {now4}(1 + {Rate(inf4 / 100)})^{y4} = R{Fixed(later, 2)}`" }
            });

            // 5. population growth
            int pop = 1000 * (12 + Random.Next(80)), y5 = 4 + Random.Next(8); double g5 = new[] { 1.2, 1.5, 1.8, 2.1, 2.5, 3 }[Random.Next(6)]; double grown = Compound(pop, g5 / 100, y5);
            Questions.Add(new Question
            {
                Concept = "Population growth", Marks = 2, Level = 2, Ask = $"A town has {Num(pop)} people, and the population grows by {Num(g5)}% p.a. How many people will live there after {y5} years? Give a whole number.", Reply = Reply.Rounded(grown, 0),
                Slips = { new Slip { Code = "simple-instead", Typed = () => Fixed(Simple(pop, g5 / 100, y5), 0), Help = "Each year the population grows from the new, larger number. That is compound growth." } },
                Working = () => new[] { $"`A = {pop}(1 + {Rate(g5 / 100)})^{y5} = {Fixed(grown, 0)}`" }
            });

            // 6. exchange rates
            double usd = 17 + Random.Next(30) / 10.0 + 0.05 * Random.Next(2); int rand6 = 500 * (2 + Random.Next(20)); double dollars = rand6 / usd;
            Questions.Add(new Question
            {
                Concept = "Rand to dollars", Marks = 2, Level = 1, Ask = $"The exchange rate is $1 = R{Fixed(usd, 2)}. How many US dollars do you get for {R(rand6)}? Give TWO decimals.", Reply = Reply.Rounded(dollars, 2),
                Slips = { new Slip { Code = "multiplied", Typed = () => Fixed(rand6 * usd, 2), Help = "One dollar costs more than one rand, so you get fewer dollars than rands. Divide." } },
                Working = () => new[] { $"`{rand6} ÷ {Fixed(usd, 2)} = {Fixed(dollars, 2)}` dollars" }
            });

            // 7. cheaper here or there
            double gbp = 22 + Random.Next(30) / 10.0; int pounds = 20 * (3 + Random.Next(20)); int here = (int)(Math.Round(pounds * gbp / 10) * 10) + (Random.Next(2) == 0 ? -1 : 1) * 10 * (2 + Random.Next(15)); double there = pounds * gbp; double diff = Math.Abs(there - here);
            Questions.Add(new Question
            {
                Concept = "Cheaper here or there", Marks = 2, Level = 2, Unit = "R", Ask = $"A pair of running shoes costs £{pounds} in London and {R(here)} in Johannesburg. The exchange rate is £1 = R{Fixed(gbp, 2)}. How much cheaper, in rand, are the shoes in the cheaper city?", Reply = Reply.Rounded(diff, 2),
                Slips = { new Slip { Code = "pounds-not-converted", Typed = () => Fixed(Math.Abs(here - pounds), 2), Help = "Change the pounds into rand first, so that both prices are in rand." } },
                Working = () => new[] { $"`{pounds} * {Fixed(gbp, 2)} = R{Fixed(there, 2)}` in London", $"Difference `= R{Fixed(diff, 2)}`, cheaper in {(there < here ? "London" : "Johannesburg")}" }
            });
        }

    }
}
