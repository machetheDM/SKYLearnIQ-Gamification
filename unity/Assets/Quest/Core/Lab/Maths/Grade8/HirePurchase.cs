using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>The cash price of a thing beside its hire purchase price: a deposit and then a block for each month.</summary>
    public class HirePurchase : Grade8Activity
    {
        class Offer { public string What; public int Cash, Deposit, Months, Pay; public int Total => Deposit + Months * Pay; }
        Offer[] offers; int at; readonly HashSet<int> kept = new HashSet<int>(); LabSlider month; G8Towers towers; double shown;

        public override string Id => "g8-hire-purchase";
        public override string Title => "Cash or hire purchase";
        public override string Topic => Grade8Topic.Money;
        public override string Aim => "Find out what something really costs when you pay a deposit and then the same amount every month, and calculate simple interest.";
        public override string[] Method => new[] { "The blue tower is the cash price. The other tower grows when you pay the deposit and the monthly payments.", "Move the slider to the last month. Estimate first how high the tower will be.", "Record each of the three offers. Which one adds the most to the price?", "Answer the questions." };
        public override string Model => "A real contract also has insurance and service fees, and the law limits the interest. Here you see only the deposit and the payments.";
        public override string[] DataSheet => new[] { "Hire purchase price `=` deposit `+` number of payments `*` one payment", "Simple interest: `SI = (P * n * i)/100`", "`P` is the amount, `n` is the number of years, and `i` is the rate per year in %." };

        protected override void Build()
        {
            Scene.Room = "FinanceStreet"; var what = new[] { "fridge", "laptop", "bed", "stove", "bicycle", "washing machine" }.OrderBy(_ => Random.Next()).Take(3).ToArray();
            offers = what.Select((w, i) => { int cash = 1000 * From(Random, 3, 9), dep = cash / 10 * Of(Random, 1, 2), months = Of(Random, 12, 18, 24, 36), extra = Of(Random, 15, 22, 30, 38, 46); int pay = (int)Math.Ceiling((cash * (100 + extra) / 100.0 - dep) / months / 5) * 5; return new Offer { What = w, Cash = cash, Deposit = dep, Months = months, Pay = pay }; }).ToArray();
            towers = new G8Towers(Scene, 2, 2.6, -0.6);
            month = Slider("month", "Months that you have paid", 0, offers[0].Months, 1, 0); month.Format = v => v == 0 ? "only the deposit" : v == 1 ? "1 month" : $"{v} months";
            Button("next", "Next offer", () => { at++; month.Value = 0; month.Max = Now.Months; Say(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("Cash price", () => R(Now.Cash)); Read("Paid so far", () => R(Paid)); Read("Still to pay", () => $"{Now.Months - month.Value} months");
            Formula = () => $"`{Ink(InkAmber, Now.Deposit)} + {Ink(InkGreen, month.Value)} * {Ink(InkGreen, Now.Pay)} = {Ink(InkRed, Exact.Num(Paid))}`";
            Table.Columns = new[] { new Column("Cash price", "R", 0), new Column("Hire purchase price", "R", 0), new Column("Extra", "R", 0) }; Table.Needed = 3; Say(); Ask();
        }
        Offer Now => offers[at]; double Paid => Now.Deposit + month.Value * Now.Pay;
        void Say() => Message = $"Offer {at + 1}: a {Now.What} for {R(Now.Cash)} cash, or a deposit of {R(Now.Deposit)} and {Now.Months} payments of {R(Now.Pay)}. Move the slider to the last month.";
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this offer already."; return null; } if (month.Value < Now.Months) { Message = "Pay all the months first."; return null; }
            kept.Add(at); int extra = Now.Total - Now.Cash; Message = $"On hire purchase you pay {R(extra)} more than the cash price. " + (at < 2 ? "Go to the next offer." : "Answer the questions."); return new Cell[] { Now.Cash, Now.Total, extra };
        }
        protected override void Tick(double dt)
        {
            shown = dt <= 0 ? Paid : Ease(shown, Paid, 9, dt); double top = Math.Max(Now.Cash, Now.Total), unit = 3.4 / top; foreach (var t in towers.All) t.Parts.Clear();
            for (int i = 0; i < Now.Cash / 1000; i++) towers[0].Parts.Add((Blue, 1000 * unit)); towers[1].Parts.Add((Amber, Now.Deposit * unit)); double left = shown - Now.Deposit; for (; left > 1; left -= Now.Pay) towers[1].Parts.Add((left > Now.Pay * 0.999 ? "10B981" : "6EE7B7", Math.Min(left, Now.Pay) * unit));
            towers[0].Under = "cash"; towers[0].Above = R(Now.Cash); towers[1].Under = "deposit and payments"; towers[1].Above = R(Paid); towers.Draw(); PatternsParts.Frame(Scene, new V3(0, 1.75, -0.6), 6.4, 4.6, 0, 8); Scene.LowPitch = 2;
        }
        void Ask()
        {
            string[] things = { "television", "table", "drill", "couch" }; int cash = 500 * From(Random, 6, 16), pd = Of(Random, 10, 15, 20), dep = cash * pd / 100, n = Of(Random, 12, 24), pay = (int)Math.Ceiling(cash * (1.15 + Random.Next(4) * 0.07) / n / 10) * 10, total = dep + n * pay; string t = Of(Random, things);
            Questions.Add(Typed("Deposit as a percentage", 2, 2, $"A {t} costs {R(cash)}. You can also buy it on hire purchase with a deposit of {pd}%. How much is the deposit?", Reply.Money(dep), new[] { $"`{pd}/100 * {cash}`", $"`= {dep}`, so {R(dep)}" }, () => Message = "The deposit is a percentage of the cash price.", S("divided", Exact.Num(Math.Round((double)cash / pd, 2)), $"{pd}% means {pd} hundredths: multiply by {pd}/100.")));
            Questions.Add(Typed("Hire purchase price", 3, 2, $"The deposit on the {t} is {R(dep)}. After that you pay {R(pay)} a month for {(n == 12 ? "1 year" : "2 years")}. What is the hire purchase price?", Reply.Money(total), new[] { $"Number of payments: {n}", $"`{n} * {pay} = {n * pay}`", $"`{dep} + {n * pay} = {total}`, so {R(total)}" }, () => { month.Set(Now.Months); Message = "The tower is the deposit and all the payments. How many months are there?"; },
                S("years-as-months", (dep + n / 12 * pay).ToString(), "You pay every month. How many months is that?"), S("no-deposit", (n * pay).ToString(), "You forgot the deposit.")));
            Questions.Add(Typed("Extra cost of hire purchase", 1, 1, $"How much more than the cash price of {R(cash)} do you pay for the {t} on hire purchase? Use the price from question 2.", Reply.Money(total - cash), new[] { $"`{total} - {cash} = {total - cash}`, so {R(total - cash)}" }, null));
            var earlier = Questions[1]; Questions[2].Follow = () => earlier.Missed && earlier.TypedValue > cash ? Reply.Money(earlier.TypedValue - cash) : null;
            int P = 500 * From(Random, 2, 16), y = From(Random, 2, 5), i = From(Random, 4, 12); double si = P * y * i / 100.0;
            Questions.Add(Typed("Simple interest", 3, 2, $"Naledi puts {R(P)} in a savings account at {i}% simple interest per year. How much interest does she get after {y} years?", Reply.Money(si), new[] { "`SI = (P * n * i)/100`", $"`= ({P} * {y} * {i})/100`", $"`= {Exact.Num(si)}`, so {R(si)}" }, () => Message = "With simple interest the interest is the same every year.",
                S("one-year", Exact.Num(si / y), $"That is the interest for one year. She leaves the money for {y} years."), S("final-amount", Exact.Num(P + si), "That is all the money in the account. The question asks only for the interest.")));
            var (money, rate) = Of(Random, ("US dollars", 18.5), ("euros", 20.4), ("British pounds", 23.5), ("pula", 1.4)); int k = 10 * From(Random, 3, 20); double rand = k * rate;
            Questions.Add(Typed("Exchange rate", 2, 2, $"A game costs {k} {money}. One {money switch { "US dollars" => "US dollar", "euros" => "euro", "British pounds" => "British pound", _ => "pula" }} costs {R(rate)}. What does the game cost in rand?", Reply.Money(rand), new[] { $"`{k} * {Exact.Num(rate)}`", $"`= {Exact.Num(rand)}`, so {R(rand)}" }, () => Message = "Each unit of the other money costs the same number of rands.", S("divided", Exact.Num(Math.Round(k / rate, 2)), "You divided. One unit costs more than R1, so the price in rand is the larger number.")));
        }
    }
}
