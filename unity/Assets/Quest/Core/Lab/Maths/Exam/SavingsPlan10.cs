using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 1, finance and growth. A family plans its money: savings at simple and at compound interest, a laptop on hire
    /// purchase, inflation, a price in euros and a rate of simple interest. The board draws the savings year by year, the price
    /// split into deposit, balance and interest, or prices growing with inflation.
    /// </summary>
    public class SavingsPlan10 : MathsProblem, IGrade10
    {
        enum View { Growth, Laptop, Prices }
        int save, rate, years, laptop, hpRate, infl, later, food, euros, p7, r7, n7; double euro; View view;
        Plane plane; readonly List<Outline> barsA = new List<Outline>(), barsB = new List<Outline>(); readonly List<Name> ticks = new List<Name>(); Outline dep, bal, intr; Name nDep, nBal, nInt, key1, key2;
        LabSlider year; Question simple, compound;

        public override string Id => "exam-g10-finance-savings-plan";
        public override string Title => "The family money plan";
        public override string Topic => "Finance and growth";
        public override string Aim => "Plan a family's money: compare simple and compound interest, pay for a laptop on hire purchase, and see what inflation and the exchange rate do to prices.";
        double I => rate / 100.0; double Simple(int n) => save * (1 + I * n); double Comp(int n) => save * Math.Pow(1 + I, n);
        double Balance => laptop * 0.85; double Owed => Balance * (1 + hpRate / 100.0 * 2); double Monthly => Cents(Owed / 24); double Later => Cents(food * Math.Pow(1 + infl / 100.0, later));
        public override string[] Problem => new[]
        {
            $"The Mokoena family in Bloemfontein has R{save} to save for {years} years. One bank offers {rate}% per year simple interest, and another bank offers {rate}% per year compounded yearly.",
            $"They also want a laptop that costs R{laptop}. The shop sells it on hire purchase: a deposit of 15%, and the balance at {hpRate}% per year simple interest over 2 years, paid monthly.",
            $"Their monthly food costs R{food} now, and inflation is {infl}% per year. A holiday in Portugal costs €{euros}, and €1 = R{Fixed(euro, 2)}."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P1, question 6", "NW November 2024 Grade 10 P1 (hire purchase, simple interest and an exchange rate)", "EC November 2018 Grade 10 P1 (hire purchase and inflation)" };
        public override string Model => "Banks round to the cent each time they pay interest. Here the amounts are rounded only at the end.";
        public override string[] DataSheet => new[] { "`A = P(1 + in)`", "`A = P(1 + i)^n`" };

        protected override void Build()
        {
            save = 1000 * (4 + Random.Next(17)); rate = 6 + Random.Next(5); years = 3 + Random.Next(4);
            laptop = 100 * (60 + Random.Next(90)); hpRate = 12 + 2 * Random.Next(5); infl = 5 + Random.Next(3); later = 4 + Random.Next(5); food = 100 * (30 + Random.Next(40));
            euros = 50 * (20 + Random.Next(40)); euro = (1850 + 5 * Random.Next(40)) / 100.0;
            do { p7 = 500 * (4 + Random.Next(20)); r7 = 5 + Random.Next(8); n7 = 2 + Random.Next(5); } while (p7 * r7 * n7 % 100 != 0 || r7 == rate);
            Scene.Room = "FinanceStreet";
            plane = new Plane(Scene, -1, 11, -1.5, 10.5, 0.8, 0.8) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.97 };
            for (int i = 0; i < 10; i++)
            {
                var a = plane.Polygon("1E40AF", "60A5FA", (0, 0)); a.Pixels = 1.5; a.Alpha = 0.85; barsA.Add(a); var b = plane.Polygon("166534", "4ADE80", (0, 0)); b.Pixels = 1.5; b.Alpha = 0.85; barsB.Add(b);
                var t = plane.Name("", 0, 0, -90); t.Fixed = true; t.Pixels = 13; ticks.Add(t);
            }
            dep = plane.Polygon("334155", "94A3B8", (0, 0)); bal = plane.Polygon("1E40AF", "60A5FA", (0, 0)); intr = plane.Polygon("9A3412", "FB923C", (0, 0)); dep.Alpha = bal.Alpha = intr.Alpha = 0.85;
            Name N(string c) { var n = plane.Name("", 0, 0, 90, c); n.Fixed = true; n.Pixels = 14; return n; }
            nDep = N("334155"); nBal = N("1D4ED8"); nInt = N("C2410C"); key1 = N("1D4ED8"); key2 = N("15803D");
            year = Slider("year", "Year", 0, 8, 1, years); year.Visible = () => view != View.Laptop;
            Ask();
            Formula = () => view == View.Growth ? (simple.Closed && compound.Closed ? $"Year {year.Value}: R{Amount(Cents(Simple((int)year.Value)))} and R{Amount(Cents(Comp((int)year.Value)))}" : $"Year {year.Value}")
                : view == View.Laptop ? $"Laptop R{laptop}" : $"Year {year.Value}: food costs more each year";
            Message = "Move the years on. Which savings grow faster?";
        }

        protected override void Pose(double dt)
        {
            plane.Fill(64, 62); int n = (int)year.Value; bool g = view == View.Growth, l = view == View.Laptop, p = view == View.Prices;
            double top = g ? Comp(8) : Later * 1.05 * Math.Pow(1 + infl / 100.0, 8 - later), s = 9.0 / top;
            for (int i = 0; i < 10; i++)
            {
                bool show = !l && i <= 8; double x0 = 0.25 + i * 1.15; var a = barsA[i]; var b = barsB[i]; var t = ticks[i];
                a.Visible = show && i <= n; b.Visible = g && i <= n && i <= 8; t.Visible = show && i <= 8; t.Text = $"{i}"; t.To(x0 + 0.5, -0.1);
                double ha = g ? Simple(i) * s : food * Math.Pow(1 + infl / 100.0, i) * s, hb = Comp(i) * s;
                if (g) { a.To((x0, 0), (x0 + 0.5, 0), (x0 + 0.5, ha), (x0, ha)); b.To((x0 + 0.5, 0), (x0 + 1, 0), (x0 + 1, hb), (x0 + 0.5, hb)); }
                else a.To((x0, 0), (x0 + 1, 0), (x0 + 1, ha), (x0, ha));
                a.Closed = b.Closed = true;
            }
            key1.Visible = !l; key2.Visible = g; key1.To(2.5, 10); key2.To(7.5, 10); key1.Text = g ? "simple" : "food"; key2.Text = "compound";
            dep.Visible = bal.Visible = intr.Visible = nDep.Visible = nBal.Visible = nInt.Visible = l;
            if (l)
            {
                double w = 10.0 / (laptop + Owed - Balance), d = laptop * 0.15 * w, bl = Balance * w, it = (Owed - Balance) * w;
                dep.To((0, 3), (d, 3), (d, 6), (0, 6)); bal.To((d, 3), (d + bl, 3), (d + bl, 6), (d, 6)); intr.To((d + bl, 3), (d + bl + it, 3), (d + bl + it, 6), (d + bl, 6)); dep.Closed = bal.Closed = intr.Closed = true;
                nDep.To(d / 2, 6.6); nDep.Text = "deposit"; nBal.To(d + bl / 2, 2.2); nBal.Text = "balance"; nBal.Side = -90; nInt.To(d + bl + it / 2, 6.6); nInt.Text = "interest";
            }
        }

        Action Look(View to, string say, Action also = null) => () => { view = to; also?.Invoke(); Message = say; };
        static string M(double v) => "R" + Fixed(Cents(v), 2);

        void Ask()
        {
            Questions.Add(simple = new Question
            {
                Number = "1.1", Concept = "Simple interest", Marks = 2, Level = 1, Ask = $"How much will the family have after {years} years at simple interest?", Reply = Reply.Money(Cents(Simple(years))),
                Slips = { new Slip { Code = "interest-only", Typed = () => M(save * I * years), Help = "That is only the interest. Add the amount they put in." } },
                Working = () => new[] { $"`A = {save}(1 + {Num(I)} xx {years})`", $"`A = {M(Simple(years))}`" },
                Show = Look(View.Growth, "The blue bars grow by the same amount every year.", () => year.Value = years)
            });
            Questions.Add(compound = new Question
            {
                Number = "1.2", Concept = "Compound interest", Marks = 2, Level = 2, Ask = $"How much will the family have after {years} years at compound interest?", Reply = Reply.Money(Cents(Comp(years))),
                Slips = { new Slip { Code = "compound-interest-only", Typed = () => M(Comp(years) - save), Help = "That is only the interest. The formula `A = P(1 + i)^n` gives the whole amount." }, new Slip { Code = "one-year-more", Typed = () => M(Comp(years + 1)), Help = $"Count the years: `n = {years}`." } },
                Working = () => new[] { $"`A = {save}(1 + {Num(I)})^{years}`", $"`A = {M(Comp(years))}`" },
                Show = Look(View.Growth, "The green bars earn interest on last year's interest too.", () => year.Value = years)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Compare simple and compound growth", Marks = 2, Level = 2, Ask = $"How much more does the family have after {years} years with compound interest?", Reply = Reply.Money(Cents(Comp(years)) - Cents(Simple(years))),
                Slips = { new Slip { Code = "amount-not-difference", Typed = () => M(Comp(years)), Help = "Take the simple amount away from the compound amount." } },
                Working = () => new[] { $"`{M(Comp(years))} - {M(Simple(years))} = {M(Cents(Comp(years)) - Cents(Simple(years)))}`" },
                Show = Look(View.Growth, "Compare the two bars of the last year.", () => year.Value = years), Prove = Look(View.Growth, "Move on to year 8: the gap between the bars grows every year.", () => year.Value = 8)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "A hire purchase instalment", Marks = 4, Level = 3, Ask = "Calculate the monthly instalment for the laptop.", Reply = Reply.Money(Monthly),
                Slips = { new Slip { Code = "no-deposit", Typed = () => M(laptop * (1 + hpRate / 100.0 * 2) / 24), Help = "The family pays the deposit first. Interest is only on the balance." }, new Slip { Code = "one-year-interest", Typed = () => M(Balance * (1 + hpRate / 100.0) / 24), Help = "The interest is for 2 years, so `n = 2`." } },
                Working = () => new[] { $"Balance `= {laptop} - 0,15 xx {laptop} = {Num(Balance)}`", $"`A = {Num(Balance)}(1 + {Num(hpRate / 100.0)} xx 2) = {Num(Owed)}`", $"Instalment `= {Num(Owed)}/24 = {M(Monthly)}`" },
                Show = Look(View.Laptop, "The grey part is paid first. The family borrows only the blue part, and pays interest on it."), Prove = Look(View.Laptop, $"Blue and orange together are {M(Owed)}, paid in 24 equal parts.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Inflation", Marks = 2, Level = 2, Ask = $"What will the monthly food cost in {later} years' time?", Reply = Reply.Money(Later),
                Slips = { new Slip { Code = "simple-inflation", Typed = () => M(food * (1 + infl / 100.0 * later)), Help = "Inflation grows like compound interest: each year the prices of the year before go up." } },
                Working = () => new[] { $"`A = {food}(1 + {Num(infl / 100.0)})^{later}`", $"`A = {M(Later)}`" },
                Show = Look(View.Prices, "Each year the food costs more than the year before.", () => year.Value = later)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "An exchange rate", Marks = 2, Level = 1, Ask = "How much does the holiday cost in rand?", Reply = Reply.Money(Cents(euros * euro)),
                Slips = { new Slip { Code = "divided", Typed = () => M(euros / euro), Help = "One euro is more than one rand, so the price in rand is the larger number." } },
                Working = () => new[] { $"`{euros} xx {Fixed(euro, 2)} = {M(euros * euro)}`" }
            });
            double a7 = p7 * (1 + r7 / 100.0 * n7);
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Find the rate of simple interest", Marks = 3, Level = 4, Unit = "%", Ask = $"A friend invested R{p7} at simple interest, and after {n7} years it had grown to R{Num(a7)}. At what rate of interest, as a percentage per year?", Reply = Reply.Exact(r7.ToString()),
                Slips = { new Slip { Code = "years-left-out", Typed = () => Num(r7 * n7), Help = $"That is the rate for all {n7} years. Divide by the number of years." } },
                Working = () => new[] { $"`{Num(a7)} = {p7}(1 + {n7}i)`", $"`{n7}i = {Num(r7 * n7 / 100.0)}`", $"`i = {Num(r7 / 100.0)}`, so {r7}% per year" }
            });
        }
    }
}
