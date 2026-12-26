using System;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// A sinking fund for a new taxi. The value of the old taxi falls, the price of a new one rises, and the fund must fill the gap on
    /// the day of the purchase. The first deposit is made at once, and the last one some months before the end.
    /// </summary>
    public class SinkingFund : MathsProblem
    {
        const string InkX = "7DB4FF", InkI = "FBBF24", InkN = "4ADE9C", InkG = "C4B5FD", Teal = "0D9488", Light = "A7D8D2", Wait = "7C6BD6", PaleWait = "D3CCF3", Orange = "EA7A17", Red = "DC2626"; const double LastX = 9.6;
        int years, gap; double cost, sale, inflation, rate, service;                       // gap: the months from the last deposit to the end
        double I => rate / 12; int Months => 12 * years; int Last => Months - gap; int N => Last + 1; double Price => Compound(cost, inflation, years); double Need => Price - sale;
        double Falls => 1 - Math.Pow(sale / cost, 1.0 / years); double Carried => Enumerable.Range(1, years - 1).Sum(j => Compound(service, I, 12 * j)); double Grown => FinanceSums.Future(1, I, N) * Math.Pow(1 + I, gap);
        double X => Need / Grown; double X2 => (Need + Carried) / Grown;
        FinanceGraph graph; FinanceStacks saved, later, waits, waitsLater, sold, filled, outs; Prop taxi; LabSlider month; LabChoice view; Name nameOld, nameNew, nameFund, nameSale, nameFirst, nameLast; Question falls, dear, deposit, more; bool marks;

        public override string Id => "exam-finance-sinking-fund";
        public override string Title => "The fund for a new taxi";
        public override string Topic => MathsTopic.Finance;
        public override string Aim => "An old taxi loses value while the price of a new one rises. Find the monthly deposit for a sinking fund that pays the difference.";
        public override string[] Problem => new[]
        {
            $"Mr Mokoena from Welkom buys a minibus taxi for {R(cost)}. After {years} years he will sell it for {R(sale)}, and buy a new one of the same kind.",
            $"The price of this kind of taxi goes up by {Percent(inflation)} p.a.",
            $"He starts a sinking fund on the day that he buys the first taxi, and makes the first deposit on that day. After that he makes the same deposit every month. The last deposit is made {gap} months before he buys the new taxi. The fund earns interest at {Percent(rate)} p.a., compounded monthly.",
            "The money in the fund and the money from the sale of the old taxi pay for the new taxi."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P1, question 6", "NSC May/June 2023 P1, question 6", "NSC May/June 2022 P1, question 7" };
        public override string Model => "The two curves are smooth, but real prices change in jumps. The rates stay the same here. In real life nobody knows them years before, so owners check their fund every year.";
        public override string[] DataSheet => new[] { "`A = P(1 + i)^n`", "`A = P(1 - i)^n`", "`F = (x((1 + i)^n - 1))/i`", "`P = (x(1 - (1 + i)^(-n)))/i`" };

        protected override void Build()
        {
            do
            {
                years = Random.Next(4, 7); gap = Random.Next(2, 5); cost = 5000 * Random.Next(84, 125); sale = 1000 * Math.Round(cost * (0.3 + 0.18 * Random.NextDouble()) / 1000); inflation = Math.Round((4.8 + 0.3 * Random.Next(0, 10)) / 100, 4);
                rate = Math.Round((7.2 + 0.3 * Random.Next(0, 12)) / 100, 4); service = 500 * Random.Next(16, 31);
            }
            while (X < 4000 || inflation == rate);
            graph = new FinanceGraph(Scene); graph.LastUnit = "years"; graph.Time(years, 1, 0, "", years * (14 / LastX - 1)); graph.Money(Math.Ceiling(Price * 1.16 / 50000) * 50000);
            later = Stacks(Light); saved = Stacks(Teal); waitsLater = Stacks(PaleWait); waits = Stacks(Wait); sold = Stacks(Orange); filled = Stacks(Teal); outs = Stacks(Red); taxi = Scene.Add("FinanceTaxi", 5.35, 0, -0.9); taxi.Scale = 0.62;
            graph.Plane.Curve("7C2D12", u => In(u) ? graph.Y(Compound(cost, inflation, graph.Time(u))) : double.NaN); var old = graph.Plane.Curve("C2410C", u => In(u) ? graph.Y(Compound(cost, -Falls, graph.Time(u))) : double.NaN); old.Dashed = true;
            nameNew = Name("7C2D12", "a new taxi"); nameOld = Name("C2410C", "the old taxi"); nameFund = Name("0F766E"); nameSale = Name("9A3412"); nameFirst = Name("0F766E", "first deposit"); nameLast = Name("5B4BB5", "last deposit");
            nameNew.To(graph.X(years * 0.45), graph.Y(Compound(cost, inflation, years * 0.45))); nameNew.Side = 110; nameOld.To(graph.X(years * 0.3), graph.Y(Compound(cost, -Falls, years * 0.3))); nameOld.Side = 60;
            month = Slider("month", "Months after the first deposit", 0, Months, 1, 0, ""); month.Format = v => Num(v);
            view = Choice("view", "Look at", new[] { "The two taxis", "The fund", "The fund with the service" }, () => marks = false);
            var grip = graph.Plane.Grip("month", "month", 1, 0, (u, y) => month.Set(Math.Round(12 * graph.Time(u))), 0, "047857"); this.grip = grip; Ask();
            Read("New taxi", () => dear.Closed ? Rand(Compound(cost, inflation, M / 12.0)) : "?"); Read("Old taxi", () => falls.Closed || M == 0 ? Rand(Compound(cost, -Falls, M / 12.0)) : "?"); Read("In the fund", () => Known ? Rand(Fund(M)) : "?");
            Formula = () =>
            {
                string i = Ink(InkI, Rate(rate) + "/12"); if (Out && more.Closed) return $"`{Ink(InkX, Fixed(X2, 2))} * (((1 + {i})^{Ink(InkN, $"{N}")} - 1))/({i}) (1 + {i})^{Ink(InkG, $"{gap}")} = {Num(Need + Carried, 0)}`";
                return Out ? "`\"fund\" = \"deposits\" - \"withdrawals\"`" : deposit.Closed && view.Index == 1 ? $"`({Ink(InkX, Fixed(X, 2))}((1 + {i})^{Ink(InkN, $"{N}")} - 1))/({i}) (1 + {i})^{Ink(InkG, $"{gap}")} = {Num(Need, 0)}`" : "`\"new taxi\" = \"old taxi\" + \"fund\"`";
            };
            Message = "The price of a new taxi goes up, and the old taxi loses value. Move the month to the end. What must the fund pay for? Choose The fund to see the deposits.";
        }
        Handle grip;
        FinanceStacks Stacks(string colour) => new FinanceStacks(Scene, colour);
        Name Name(string colour, string text = "") { var s = graph.Plane.Name(text, 0, 0, 60, colour); s.Pixels = 14; return s; }
        bool In(double u) { double t = graph.Time(u); return t >= -1e-6 && t <= years + 1e-6; }

        int M => (int)Math.Round(month.Value); bool Out => view.Index == 2; bool Known => Out ? more.Closed : deposit.Closed;
        /// <summary>The money in the fund right after everything that happens in month m.</summary>
        double Fund(int m)
        {
            double f = FinanceSums.Future(Out ? X2 : X, I, Math.Min(m, Last) + 1) * Math.Pow(1 + I, Math.Max(0, m - Last));
            if (Out) for (int j = 1; j < years && 12 * j <= m; j++) f -= Compound(service, I, m - 12 * j); return f;
        }

        protected override void Pose(double dt)
        {
            graph.Look(-9, 8, 70, 100); foreach (var s in new[] { saved, later, waits, waitsLater, sold, filled, outs }) s.Clear();
            double w = (graph.X(1) - graph.X(0)) / 12 * 0.42; bool end = M == Months;
            for (int m = 0; m <= Months; m++)
            {
                double u = graph.X(m / 12.0) - 7, h = graph.Y(Fund(m)); if (m == Months && end || view.Index == 0) continue;
                (m > Last ? m <= M ? waits : waitsLater : m <= M ? saved : later).Block(u - w, u + w, 0, h, -0.65, -0.3); if (Out && m > 0 && m < Months && m % 12 == 0) outs.Block(u - w, u + w, h, h + Math.Max(0.16, graph.Y(service)), -0.75, -0.2);
            }
            double a = LastX - 7 + 0.05, b = a + 0.75, s0 = graph.Y(sale), s1 = graph.Y(Price); if (end) { sold.Block(a, b, 0, s0, -0.65, -0.2); filled.Block(a, b, s0, s1, -0.65, -0.2); }
            foreach (var s in new[] { saved, later, waits, waitsLater, sold, filled, outs }) s.Draw(); graph.Front(grip, M / 12.0, 1.0);
            taxi["Paint"].Colour = end ? "F8FAFC" : "E9DFC4"; double age = M / 12.0 / years; for (int i = 1; i <= 3; i++) taxi["Rust" + i].Visible = !end && age >= 0.25 * i;
            nameFund.Visible = nameSale.Visible = end; nameFund.Text = dear.Closed ? $"fund {R(Need)}" : "the fund: ?"; nameFund.To(LastX + 0.8, s0 + (s1 - s0) * 0.6); nameFund.Side = 0; nameSale.Text = $"sale {R(sale)}"; nameSale.To(LastX + 0.8, s0); nameSale.Side = 20;
            nameFirst.Visible = nameLast.Visible = marks; nameFirst.To(graph.X(0.05), graph.Y(Fund(0))); nameFirst.Side = 60; nameLast.To(graph.X(Last / 12.0), graph.Y(Fund(Last))); nameLast.Side = 120;
        }

        Action Look(string say, int at, int which = 0, bool dates = false) => () => { month.Value = at; view.Index = which; marks = dates; Message = say; };

        void Ask()
        {
            string i = $"{Rate(rate)}/12"; double fallen = Math.Pow(sale / cost, 1.0 / years), simple = (1 - sale / cost) / years; string grow = $"(((1 + {i})^{N} - 1))/({i}) (1 + {i})^{gap}";
            Questions.Add(falls = new Question
            {
                Number = "1.1", Concept = "The rate of depreciation", Marks = 4, Level = 2, Unit = "% p.a.", Ask = $"Calculate the yearly rate of depreciation of the old taxi over the {years} years, on the reducing balance. Give your answer as a percentage, correct to TWO decimal places.",
                Reply = Reply.Rounded(100 * Falls, 2),
                Slips = { new Slip { Code = "straight-line", Typed = () => Fixed(100 * simple, 2), Help = "That is the straight-line method. On the reducing balance, each year's loss is a percentage of the value at the start of that year." }, new Slip { Code = "part-that-is-left", Typed = () => Fixed(100 * fallen, 2), Help = "That is the part of the value that is left after one year. How much is lost?" }, new Slip { Code = "used-growth", Typed = () => Fixed(100 * (1 / fallen - 1), 2), Help = "You worked backwards from the sale price. Depreciation is a percentage of the higher value: use `A = P(1 - i)^n`." } },
                Working = () => new[] { "`A = P(1 - i)^n`", $"`{Num(sale)} = {Num(cost)}(1 - i)^{years}`", $"`1 - i = root({years} ; {Num(sale)}/{Num(cost)}) = {Num(fallen, 5)}...`", $"`i = {Num(Falls, 5)}...`, so the rate is {Fixed(100 * Falls, 2)}% p.a." },
                Show = Look("Follow the dashed curve. In which year does the old taxi lose the most rands?", 0), Prove = Look($"With this rate, the taxi is worth {R(sale)} after {years} years.", Months)
            });
            Questions.Add(dear = new Question
            {
                Number = "1.2", Concept = "The price of the new taxi", Marks = 2, Level = 1, Ask = $"What will the new taxi cost at the end of the {years} years?", Reply = Reply.Money(Price),
                Slips = { new Slip { Code = "simple-increase", Typed = () => Rand(Simple(cost, inflation, years)), Help = "Each year, the price goes up by a percentage of the new price, and not of the first price." }, new Slip { Code = "price-falls", Typed = () => Rand(Compound(cost, -inflation, years)), Help = "Does the price go up or down?" }, new Slip { Code = "used-the-sale-price", Typed = () => Rand(Compound(sale, inflation, years)), Help = "Start with the price of a new taxi, and not with the sale of the old one." } },
                Working = () => new[] { $"`A = {Num(cost)}(1 + {Rate(inflation)})^{years}`", $"`A = {Rand(Price)}`" },
                Show = Look("Follow the solid curve from today to the end.", Months), Prove = Look("Read the price at the end of the solid curve.", Months)
            });
            Questions.Add(deposit = new Question
            {
                Number = "1.3", Concept = "Deposits that start at once and stop early", Marks = 5, Level = 3, Uses = new[] { "month" }, Ask = "Calculate the monthly deposit into the sinking fund.", Reply = Reply.Money(X),
                Follow = () => Wrong(dear) && dear.TypedValue > sale ? Reply.Money((dear.TypedValue - sale) / Grown) : null,
                Slips =
                {
                    new Slip { Code = "forgot-the-waiting-time", Typed = () => Rand(Need / FinanceSums.Future(1, I, N)), Help = "The formula for `F` gives the amount on the day of the last deposit. What happens to the money after that day?" },
                    new Slip { Code = "one-deposit-too-few", Typed = () => Rand(Need / (FinanceSums.Future(1, I, N - 1) * Math.Pow(1 + I, gap))), Help = $"There is a deposit in month 0, in month 1, and so on up to month {Last}. How many deposits is that?" },
                    new Slip { Code = "deposits-to-the-end", Typed = () => Rand(Need / FinanceSums.Future(1, I, Months)), Help = "The first deposit is made at once, and the last one is made some months before the end. Draw a timeline." },
                    new Slip { Code = "forgot-the-sale", Typed = () => Rand(Price / Grown), Help = "The old taxi is sold. Does the fund have to pay the whole price?" }
                },
                Working = () => new[] { $"The fund must hold `{Rand(Price)} - {Num(sale)} = {Rand(Need)}`.", $"The deposits are made in months 0 to {Last}, so `n = {N}`.", $"After the last deposit, the money earns interest for {gap} more months.", $"`(x((1 + {i})^{N} - 1))/({i}) (1 + {i})^{gap} = {Fixed(Need, 2)}`", $"`x = {Rand(X)}`" },
                Show = Look("Find the first deposit and the last deposit on the graph. In the last columns, the money only earns interest. Move the month to see when each one is.", 0, 1, true), Prove = Look($"After {Months} months the fund holds exactly what is needed.", Months, 1)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "The interest that the fund earns", Marks = 2, Level = 2, Ask = "How much of the money in the fund is interest, on the day that he buys the new taxi? Use the deposit of 1.3, rounded to the nearest cent.", Reply = Reply.Money(Need - N * Cents(X)),
                Follow = After,
                Slips = { new Slip { Code = "gave-the-deposits", Typed = () => Rand(N * Cents(X)), Help = "That is what he paid in. The rest of the money in the fund is interest." }, new Slip { Code = "wrong-number-of-deposits", Typed = () => Rand(Need - Months * Cents(X)), Help = "How many deposits did he make? The last one was some months before the end." } },
                Working = () => new[] { $"He pays in `{N} * {Rand(X)} = {Rand(N * Cents(X))}`.", $"Interest `= {Rand(Need)} - {Rand(N * Cents(X))} = {Rand(Need - N * Cents(X))}`" },
                Show = Look("The teal block is the money in the fund. Which part of it did he pay in himself?", Months, 1)
            });
            string terms = string.Join(" + ", Enumerable.Range(1, years - 1).Reverse().Select(j => $"(1 + {i})^{12 * j}"));
            Questions.Add(more = new Question
            {
                Number = "1.5", Concept = "A fund with yearly withdrawals", Marks = 5, Level = 4, Uses = new[] { "view" },
                Ask = $"Mr Mokoena now decides that the fund must also pay for the service of the taxi. He will take {R(service)} out of the fund at the end of every year, but not at the end of the last year. At the end, the fund must still have enough money for the new taxi. Calculate the new monthly deposit.",
                Reply = Reply.Money(X2), Follow = () => Wrong(dear) && dear.TypedValue > sale ? Reply.Money((dear.TypedValue - sale + Carried) / Grown) : null,
                Slips =
                {
                    new Slip { Code = "withdrawals-without-interest", Typed = () => Rand((Need + (years - 1) * service) / Grown), Help = "The money that he takes out no longer earns interest. Carry each withdrawal to the end." },
                    new Slip { Code = "one-withdrawal-too-many", Typed = () => Rand((Need + Carried + service) / Grown), Help = "He takes nothing out at the end of the last year. Count the withdrawals." },
                    new Slip { Code = "divided-by-twelve", Typed = () => Rand(X + service / 12), Help = $"You added a part of the {R(service)} to each deposit. But the deposits and the withdrawals are on different dates, so interest changes the amounts." }
                },
                Working = () => new[] { $"There are {years - 1} withdrawals, at the end of years 1 to {years - 1}. Carry them to the end:", $"`{Num(service)}({terms})`", $"`= {Rand(Carried)}`", $"`(x((1 + {i})^{N} - 1))/({i}) (1 + {i})^{gap} = {Fixed(Need, 2)} + {Fixed(Carried, 2)}`", $"`x = {Rand(X2)}`" },
                Show = Look("Each red block is a withdrawal. How many months are there from each one to the end?", 0, 2), Prove = Look("With this deposit, the fund pays for every service and still has enough at the end.", Months, 2)
            });
        }

        static bool Wrong(Question q) => q.Closed && q.Got == 0 && !double.IsNaN(q.TypedValue) && q.TypedValue > 0;
        /// <summary>The interest, with the learner's own price and deposit.</summary>
        Reply After()
        {
            double need = Wrong(dear) ? dear.TypedValue - sale : Need, x = deposit.Closed && !double.IsNaN(deposit.TypedValue) ? deposit.TypedValue : Cents(need / Grown), left = need - N * x;
            bool own = Wrong(dear) || Wrong(deposit) || deposit.Closed && Math.Abs(x - Cents(X)) > 0.001; return own && need > 0 && x > 0 && left > 0 ? Reply.Money(left) : null;
        }
    }
}
