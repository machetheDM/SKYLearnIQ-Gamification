using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// Two people with a sewing business share a profit in the ratio of what they put in, and compare ways to pay for a machine. The stacks of coins show the amounts that
    /// the learner has calculated already: a stack appears when its question is closed.
    /// </summary>
    public class SewingMoney : MathsProblem
    {
        int za, an, unit, one, cash, percent, months, each, save, rate, dollars, rand, shirts, per; LabChoice view; Plane plane; FinanceStacks blue, gold; readonly Name[] names = new Name[3], sums = new Name[3]; Question ratio, share, terms, saved, abroad;

        public override string Id => "exam-money-sewing";
        public override string Title => "Money for a sewing machine";
        public override string Topic => Grade9Maths.Numbers;
        public override int SchoolGrade => 9;
        public override string Aim => "Share a profit in a ratio, and compare prices: cash, on hire purchase, with savings and in another currency.";
        public override string[] Problem => new[]
        {
            $"Zodwa and Anna start a sewing business in Umlazi. Zodwa puts in {R(za * unit)} and Anna puts in {R(an * unit)}. They share every profit in the same ratio. Their first profit is {R((za + an) * one)}.", "They need a new sewing machine:",
            $"HERE: the cash price is {R(cash)}. On hire purchase, you pay a deposit of {percent}% of the cash price, and then {months} payments of {R(each)}, one each month.", $"ABROAD: the same machine costs ${dollars}, with the transport. One US dollar costs R{rand}.", $"SAVE FIRST: they can invest {R(save)} for 2 years at {rate}% a year, compound interest."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P1, question 50", "GEC 2023 P1, question 6", "Gauteng November 2023 P1, question 2" };
        public override string Model => "The exchange rate and the prices stay the same while they decide.";
        public override string[] DataSheet => new[] { "`\"SI\" = P * n * i`", "`A = P(1 + i)^n`" };
        int Deposit => cash * percent / 100; int Terms => Deposit + months * each; double Saved => Cents(Compound(save, rate / 100.0, 2)); const string Free = "A stack of coins appears when you have calculated its amount.";

        protected override void Build()
        {
            int N(int lo, int hi) => Random.Next(lo, hi + 1); do { za = N(2, 5); an = N(2, 7); } while (za == an || Enumerable.Range(2, 4).Any(k => za % k == 0 && an % k == 0)); unit = 100 * N(4, 9); one = 20 * N(8, 20); cash = 500 * N(9, 16); percent = new[] { 10, 20 }[N(0, 1)]; months = new[] { 12, 18, 24 }[N(0, 2)]; each = (int)Math.Ceiling((cash - Deposit) * (1 + 0.15 * months / 12) / months / 10) * 10; rate = N(6, 10); save = (int)Math.Round(cash * (Random.Next(2) == 0 ? 0.8 : 0.96) / 100) * 100;
            rand = new[] { 16, 17, 18, 19 }[N(0, 3)]; do dollars = (int)Math.Round(cash * (0.85 + 0.25 * Random.NextDouble()) / rand / 5) * 5; while (Math.Abs(dollars * rand - cash) < 100); do { shirts = N(2, 5); per = 5 * N(5, 11); } while (per * 24 % 60 != 0 || per == 60);
            Scene.Room = "FinanceStreet"; plane = new Plane(Scene, 0, 12, 0, 8, 1, 1, new V3(-6, 0, 0)) { Axes = false, Grid = false, Numbers = false, NameX = "", NameY = "", BoardAlpha = 0.85 }; blue = new FinanceStacks(Scene, "2563EB"); gold = new FinanceStacks(Scene, "F0A818"); for (int i = 0; i < 3; i++) { names[i] = plane.Name("", 2 + 4 * i, 0.55, 0); names[i].Middle = true; sums[i] = plane.Name("?", 2 + 4 * i, 1.2, 90); }
            view = Choice("view", "Look at", new[] { "The profit", "The machine" }, () => Message = Free); Ask(); ReadAfter(share, "Anna's share", () => R(an * one)); ReadAfter(terms, "On hire purchase", () => R(Terms)); Formula = () => view.Index == 0 ? $"Profit: {R((za + an) * one)}" : $"Cash price: {R(cash)}"; Message = Free;
        }
        protected override void Pose(double dt)
        {
            plane.Fill(70, 60, 30); Scene.Yaw = -7; Scene.Pitch = 6; blue.Clear(); gold.Clear(); bool first = view.Index == 0; string[] call = first ? new[] { "Zodwa", "Anna", "" } : new[] { "cash", "hire purchase", "abroad" }; double[] of = first ? new double[] { za * one, an * one, 0 } : new double[] { cash, Terms, dollars * rand }; bool[] open = first ? new[] { share.Closed, share.Closed, false } : new[] { true, terms.Closed, abroad.Closed }; double top = of.Max(), k = 5.2 / top, thick = 0.19;
            for (int i = 0; i < 3; i++)
            {
                double x = (first ? 3.5 + 5 * i : 2 + 4 * i), high = of[i] * k; names[i].Text = call[i]; names[i].Visible = sums[i].Visible = call[i] != ""; names[i].X = x; sums[i].X = x; sums[i].Text = open[i] ? R(of[i]) : "?"; sums[i].To(x, open[i] ? 1.1 + high : 1.3); if (!open[i] || call[i] == "") continue; double split = !first && i == 1 ? Deposit * k : high; blue.Coins(x - 6, -0.7, 0.85, 1, 1 + split, thick); if (split < high) gold.Coins(x - 6, -0.7, 0.85, 1 + split, 1 + high, thick);
            }
            blue.Draw(); gold.Draw();
        }
        Action See(string say, int at) => () => { view.Index = at; Message = say; };

        void Ask()
        {
            Questions.Add(ratio = new Question
            {
                Number = "1.1", Concept = "Simplify a ratio", Marks = 1, Level = 1, Ask = "Write the ratio of Zodwa's money to Anna's money in its simplest form.", Options = new[] { $"{za}\u00a0:\u00a0{an}", $"{an}\u00a0:\u00a0{za}", $"{za}\u00a0:\u00a0{za + an}", $"{za * 2}\u00a0:\u00a0{an * 2}" }, Why = $"`{za * unit}/{unit} = {za}` and `{an * unit}/{unit} = {an}`. Keep the order of the names.", Slips = { new Slip { Option = 1, Code = "ratio-other-way-round", Help = "Zodwa comes first." }, new Slip { Option = 2, Code = "part-to-whole", Help = "That compares Zodwa's money with ALL the money." }, new Slip { Option = 3, Code = "not-simplified", Help = "Both numbers can still be divided by 2." } }
            });
            int profit = (za + an) * one; Questions.Add(share = new Question
            {
                Number = "1.2", Concept = "Share in a ratio", Marks = 2, Level = 2, Ask = "How much of the first profit does Anna get?", Reply = Reply.Money(an * one), Slips = { new Slip { Code = "ratio-other-way-round", Typed = () => $"{za * one}", Help = "That is Zodwa's share." }, new Slip { Code = "half-each", Typed = () => Amount(profit / 2.0), Help = "They don't share equally." } }, Working = () => new[] { $"`{za} + {an} = {za + an}` parts", $"One part: `{Amount(profit)}/{za + an} = {one}`", $"Anna: `{an} * {one} = {Amount(an * one)}`" }, Show = See("How many equal parts are there altogether?", 0), Prove = See("The two stacks together are the whole profit.", 0)
            });
            Questions.Add(terms = new Question
            {
                Number = "1.3", Concept = "Buying on terms", Marks = 3, Level = 2, Ask = "How much does the machine cost altogether on hire purchase?", Reply = Reply.Money(Terms), Slips = { new Slip { Code = "deposit-left-out", Typed = () => $"{months * each}", Help = "Add the deposit." }, new Slip { Code = "deposit-as-rands", Typed = () => $"{months * each + percent}", Help = $"The deposit is {percent}% OF the cash price." }, new Slip { Code = "cash-price-added", Typed = () => $"{months * each + cash}", Help = "You pay the deposit and the payments INSTEAD of the cash price." } }, Working = () => new[] { $"Deposit: `{percent}/100 * {Amount(cash)} = {Amount(Deposit)}`", $"Payments: `{months} * {Amount(each)} = {Amount(months * each)}`", $"`{Amount(Deposit)} + {Amount(months * each)} = {Amount(Terms)}`" }, Show = See("There are two parts: the deposit, and the monthly payments.", 1), Prove = See("Blue is the deposit, and gold are the payments.", 1)
            });
            Questions.Add(abroad = new Question
            {
                Number = "1.4", Concept = "Exchange rate", Marks = 2, Level = 2, Ask = "What does the machine from abroad cost in rands?", Reply = Reply.Money(dollars * rand), Slips = { new Slip { Code = "divided-for-multiplied", Typed = () => Amount(Cents((double)dollars / rand)), Help = $"ONE dollar costs R{rand}. So what do {dollars} dollars cost?" } }, Working = () => new[] { $"`{Amount(dollars)} * {rand} = {Amount(dollars * rand)}`" }, Show = See($"One dollar costs R{rand}. What do two dollars cost?", 1)
            });
            Questions.Add(saved = new Question
            {
                Number = "1.5", Concept = "Amount with compound interest", Marks = 3, Level = 2, Ask = "How much money do they have after 2 years if they save first? Round to the nearest cent.", Reply = Reply.Money(Saved), Slips = { new Slip { Code = "simple-for-compound", Typed = () => Amount(Simple(save, rate / 100.0, 2)), Help = "You used simple interest. In the second year, the interest of the first year also earns interest." }, new Slip { Code = "one-year-only", Typed = () => Amount(save * (1 + rate / 100.0)), Help = "That is the amount after one year." } }, Working = () => new[] { "`A = P(1 + i)^n`", $"`= {Amount(save)}(1 + {Rate(rate / 100.0)})^2`", $"`= {Amount(Saved)}`" }
            });
            bool enough = Saved >= cash; string less = R(Math.Abs(Saved - cash)); Questions.Add(new Question
            {
                Number = "1.6", Concept = "Use your answer to decide", Marks = 1, Level = 2, Ask = $"After 2 years the cash price is still {R(cash)}. Can they pay for the machine with their savings?", Options = new[] { enough ? "Yes, they have enough money." : "No, they still need more money.", enough ? "No, they still need more money." : "Yes, they have enough money." }, Why = enough ? $"Their savings are about {less} more than the price." : $"They still need about {less}.", Show = See("Compare your answer to 1.5 with the cash price.", 1)
            });
            int want = 24 * shirts; double hours = 24.0 * per / 60; Questions.Add(new Question
            {
                Number = "1.7", Concept = "Work with a rate", Marks = 2, Level = 3, Unit = "hours", Ask = $"With the new machine, Anna sews {shirts} shirts in {per} minutes. How many HOURS does Anna need for {want} shirts at this speed?", Reply = Reply.Exact(Num(hours)), Slips = { new Slip { Code = "minutes-for-hours", Typed = () => $"{24 * per}", Help = "That is the time in minutes." } }, Working = () => new[] { $"`{want}/{shirts} = 24`, so Anna needs `24 * {per} = {Amount(24 * per)}` minutes.", $"`{Amount(24 * per)}/60 = {Num(hours)}` hours" }
            });
        }
    }
}
