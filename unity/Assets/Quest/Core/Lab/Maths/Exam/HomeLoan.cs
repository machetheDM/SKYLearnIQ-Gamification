using System;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// A deposit and a home loan. One view shows the price as a deposit and a loan, with the instalments of the plan. The other one
    /// shows the loan that is taken, year by year, with an extra payment that ends it earlier.
    /// </summary>
    public class HomeLoan : MathsProblem
    {
        const string InkX = "7DB4FF", InkI = "FBBF24", InkN = "4ADE9C", Blue = "2563EB", Pale = "A9C4F2", Gone = "D9DEE6", Orange = "EA7A17", Green = "16A34A"; const int Years = 25, Every = 5; const double LastX = 10.1, HouseAt = 12.15;
        int part, term, n1, n, k, left; double rate, x1, most, price, deposit, x, extra;            // part: the deposit in % of the price; most: the largest loan
        double I => rate / 12; double Loan => price - deposit; double TopPrice => most / (1 - part / 100.0); double Least => TopPrice * part / 100; int Earlier => n - k - left;
        FinanceGraph graph; FinanceStacks first, owed, now, gone, paid, green; Curve without; Prop house; LabChoice view, more; LabSlider year, when; Handle grip; Name nameDeposit, nameLoan, namePay, tag, nameExtra; Question largest, count, balance, months; int at = -1;

        public override string Id => "exam-finance-home-loan";
        public override string Title => "The deposit and the home loan";
        public override string Topic => MathsTopic.Finance;
        public override string Aim => "A buyer pays a deposit and borrows the rest of the price. Find the deposit, the number of payments and the balance, and see what one extra payment does.";
        public override string[] Problem => new[]
        {
            $"Ms Dlamini wants to buy a house in Polokwane. The bank asks for a deposit of at least {part}% of the price, and lends her the rest.",
            $"The interest on the loan is {Percent(rate)} p.a., compounded monthly. She pays the loan off with equal instalments at the end of every month. The first instalment is paid one month after she gets the loan.",
            $"First she makes a plan. She can pay {R(x1)} a month for {term} years."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 6", "NSC November 2025 P1, question 7", "NSC November 2024 P1, question 7" };
        public override string Model => "The interest rate stays the same here. On a real home loan it changes, and the buyer also pays for the transfer of the house and for insurance.";
        public override string[] DataSheet => new[] { "`A = P(1 + i)^n`", "`F = (x((1 + i)^n - 1))/i`", "`P = (x(1 - (1 + i)^(-n)))/i`" };

        /// <summary>The number of payments, with the smaller last one.</summary>
        static int Count(double exact) => double.IsNaN(exact) || exact > 9999 ? 9999 : (int)Math.Ceiling(exact - 1e-7);
        static double Part(double v) => v - Math.Floor(v);

        protected override void Build()
        {
            double a, b;
            do
            {
                part = new[] { 5, 8, 12, 15, 20 }[Random.Next(5)]; term = Random.Next(2) == 0 ? 20 : 25; n1 = 12 * term; rate = Math.Round((9.75 + 0.25 * Random.Next(0, 11)) / 100, 4); x1 = 100 * Random.Next(75, 131); most = Present(x1, I, n1);
                price = Math.Round(TopPrice * (0.8 + 0.12 * Random.NextDouble()) / 10000) * 10000; deposit = Math.Ceiling(price * part / 100 / 5000 + 1 + Random.Next(6)) * 5000; x = x1 + 100 * Random.Next(1, 8); extra = 10000 * Random.Next(5, 13); k = 12 * Random.Next(4, 8);
                a = Payments(Loan, I, x); n = Count(a); b = n < 9999 ? Payments(Balance(Loan, I, x, k) - extra, I, x) : 0; left = Count(b);
            }
            while (n < 140 || n > 228 || left < 40 || Part(a) < 0.15 || Part(a) > 0.85 || Part(b) < 0.15 || Part(b) > 0.85 || Math.Abs(Part(a) - Part(b)) > 0.35 || Earlier < 10 || Earlier == left);

            graph = new FinanceGraph(Scene); graph.LastUnit = "years"; graph.Time(Years, Every, 1, "", 14 / (LastX / (Years / Every + 1)) - Years / Every - 1); graph.Money(Math.Ceiling(TopPrice * 1.2 / 100000) * 100000);
            first = new FinanceStacks(Scene, Orange); owed = new FinanceStacks(Scene, Pale); now = new FinanceStacks(Scene, Blue); gone = new FinanceStacks(Scene, Gone, 0.5); paid = new FinanceStacks(Scene, "7FA6EE"); green = new FinanceStacks(Scene, Green);
            house = Scene.Add("FinanceHouse", HouseAt - 7, 0, -0.9); house.Scale = 0.62;
            without = graph.Plane.Curve("1E3A8A", u => { double m = 12 * graph.Time(u); return m >= 0 && m <= Payments(Loan, I, x) ? graph.Y(Math.Max(0, Balance(Loan, I, x, m))) : double.NaN; }); without.Dashed = true;
            nameDeposit = Name("9A3412"); nameLoan = Name("1D4ED8"); namePay = Name("1E3A8A"); tag = Name("1D4ED8"); nameExtra = Name("166534");
            view = Choice("view", "Look at", new[] { "Her plan", "The loan she takes" }); year = Slider("year", "Years after the loan", 0, 20, 1, 0, "", () => at = -1); year.Format = v => Num(v);
            more = Choice("more", "Extra payment", new[] { "No", R(extra) }); when = Slider("when", "Years before the extra payment", 1, 11, 1, k / 12, ""); year.Visible = more.Visible = () => Taken; when.Visible = () => Taken && more.Index == 1;
            grip = graph.Plane.Grip("month", "month", 1, 0, (u, y) => year.Set(Math.Round(graph.Time(u))), 0, "047857"); Ask();
            Read("Still owed", () => (Taken ? Known : largest.Closed) ? Rand(Taken ? Owed(K) : most) : "?"); Read("Number of payments", () => !Taken ? $"{n1}" : (more.Index == 1 ? months : count).Closed ? $"{Last}" : "?");
            Formula = () =>
            {
                string i = Ink(InkI, Rate(rate) + "/12"); if (!Taken) return largest.Closed ? $"`{Amount(most)} = ({Ink(InkX, Num(x1))}(1 - (1 + {i})^(-{Ink(InkN, $"{n1}")})))/({i})`" : "`P = (x(1 - (1 + i)^(-n)))/i`";
                if (K >= Last && (more.Index == 1 ? months : count).Closed) return "Nothing is owed any more"; if (!Known || K == 0 || more.Index == 1 && K >= Moment) return "`\"loan\" = \"price\" - \"deposit\"`";
                return $"`{Num(Loan)}(1 + {i})^{Ink(InkN, $"{K}")} - ({Ink(InkX, Num(x))}((1 + {i})^{Ink(InkN, $"{K}")} - 1))/({i})`";
            };
            Message = "The orange part of the price is the deposit, and the bank lends the blue part. Each small block is the instalments of one year. Choose The loan she takes when you get to 1.3.";
        }
        Name Name(string colour) { var s = graph.Plane.Name("", 0, 0, 60, colour); s.Pixels = 14; return s; }

        bool Taken => view.Index == 1; int Moment => 12 * (int)when.Value; int K => at >= 0 ? at : 12 * (int)year.Value;
        double Plain(int m) => m >= n ? 0 : Balance(Loan, I, x, m);
        double After => Math.Max(0, Plain(Moment) - extra); int Last => more.Index == 1 ? Moment + Count(Payments(After, I, x)) : n;
        /// <summary>With the extra payment, the balance is a step of question 1.5.</summary>
        bool Known => more.Index == 1 && K >= Moment ? months.Closed : balance.Closed;
        double Owed(int m) => m >= Last ? 0 : more.Index == 1 && m >= Moment ? Balance(After, I, x, m - Moment) : Plain(m);

        protected override void Pose(double dt)
        {
            graph.Look(-9, 8, 70, 100); foreach (var s in new[] { first, owed, now, gone, paid, green }) s.Clear();
            double l = graph.X(-4) - 7, r = graph.X(-1) - 7, d = graph.Y(Taken ? deposit : Least), all = graph.Y(TopPrice), half = (graph.X(-4) + graph.X(-1)) / 2; bool closed = largest.Closed;
            first.Block(l, r, 0, d, -0.65, -0.2); if (!Taken) now.Block(l, r, d, all, -0.65, -0.2);
            for (int y = 0; y < Years; y++)
            {
                double a = graph.X(y) - 7 + 0.03, b = graph.X(y + 1) - 7 - 0.03; int m = 12 * y; if (!Taken) { if (y < term) paid.Block(a, b, 0, graph.Y(12 * x1), -0.65, -0.2); continue; }
                if (m >= Last) continue; bool here = K < Last && y == K / 12; (here ? now : m < K ? gone : owed).Block(a, b, 0, graph.Y(Owed(here ? K : m)), -0.65, -0.2); if (more.Index == 1 && m == Moment) green.Block(a, b, graph.Y(Owed(m)), graph.Y(Owed(m) + extra), -0.65, -0.2);
            }
            first.Draw(); owed.Draw(); now.Draw(); gone.Draw(); paid.Draw(); green.Draw(); without.Visible = Taken && more.Index == 1; grip.Visible = Taken; graph.Front(grip, Math.Min(Years, K / 12.0), 1.0);
            double mine = Taken ? (price - Owed(K)) / price : part / 100.0; for (int i = 1; i <= 8; i++) house["Row" + i].Colour = mine * 9 >= i - 0.5 ? null : "D3D8DF"; house["Roof"].Colour = mine >= 1 - 1e-9 ? null : "BFC6CF"; house["Openings"].Colour = mine * 9 >= 6 ? null : "E6EAEF";
            nameDeposit.Text = Taken ? $"deposit {R(deposit)}" : closed ? $"deposit {R(Least)}" : $"deposit: {part}%"; nameDeposit.To(Taken ? half : graph.X(-1), d); nameDeposit.Side = Taken ? 90 : 20;
            nameLoan.Visible = namePay.Visible = !Taken; nameLoan.Text = closed ? $"loan {R(most)}" : "loan: ?"; nameLoan.To(graph.X(-1), d + (all - d) * 0.7); nameLoan.Side = 0; namePay.Text = $"{R(x1)} a month"; namePay.To(graph.X(term * 0.65), graph.Y(12 * x1)); namePay.Side = 90;
            tag.Visible = Taken && (Known || K == 0); tag.Text = K == 0 ? "the loan" : K >= Last ? "paid off" : R(Owed(K)); tag.To(graph.X(Math.Min(Years, K / 12.0 + 0.5)), graph.Y(Owed(K)));
            nameExtra.Visible = without.Visible; nameExtra.Text = $"extra {R(extra)}"; nameExtra.To(graph.X(when.Value + 1), graph.Y(Owed(Moment) + extra)); nameExtra.Side = 50;
        }

        Action Look(string say, int which, int month = 0, bool paidMore = false, int years = -1) => () => { view.Index = which; at = month; year.Value = Math.Min(year.Max, month / 12); more.Index = paidMore ? 1 : 0; when.Value = years < 0 ? k / 12 : years; Message = say; };

        void Ask()
        {
            string i = $"{Rate(rate)}/12"; double b = Balance(Loan, I, x, k), exact = Payments(Loan, I, x), rest = b - extra, exactLeft = Payments(rest, I, x); string keep = Rate(1 - part / 100.0);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "The interest rate for one month", Marks = 1, Level = 1, Ask = $"The rate is {Percent(rate)} p.a., compounded monthly. Write down the value of `i` that you use in the formula for one month, as a fraction or a decimal.", Reply = Reply.Exact(Num(Math.Round(I, 10), 10)),
                Slips = { new Slip { Code = "yearly-rate", Typed = () => Num(Math.Round(rate, 10), 10), Help = "That is the rate for a whole year. Interest is added every month." }, new Slip { Code = "percent-not-decimal", Typed = () => Num(Math.Round(rate * 100 / 12, 10), 10), Help = "Write the rate as a decimal: divide the percentage by 100 as well." } },
                Working = () => new[] { $"`i = ({Num(Math.Round(rate * 100, 6), 6)})/(100 * 12) = {Num(Math.Round(I, 10), 10)}`. The rate is divided by 12, because interest is added 12 times a year." },
                Show = Look("The bank adds interest to what she still owes at the end of every month.", 0)
            });
            Questions.Add(largest = new Question
            {
                Number = "1.2", Concept = "The deposit is a part of the price", Marks = 5, Level = 3, Ask = $"Calculate the deposit of {part}% on the most expensive house that she can buy with this plan.",
                Reply = Reply.Money(Least),
                Slips =
                {
                    new Slip { Code = "percentage-of-the-loan", Typed = () => Rand(most * part / 100), Help = $"You took {part}% of the loan. The deposit is {part}% of the price. What percentage of the price is the loan?" },
                    new Slip { Code = "used-future-value", Typed = () => Rand(FinanceSums.Future(x1, I, n1) * part / (100 - part)), Help = "She gets the loan before the first payment. Which formula gives the value at the start?" },
                    new Slip { Code = "gave-the-price", Typed = () => Rand(TopPrice), Help = "That is the price of the house. How much of it is the deposit?" }, new Slip { Code = "gave-the-loan", Typed = () => Rand(most), Help = "That is the largest loan. The deposit is the other part of the price." }
                },
                Working = () => new[] { $"`P = ({Num(x1)}(1 - (1 + {i})^(-{n1})))/({i})`", $"The loan is `{Rand(most)}`.", $"The loan is `100% - {part}% = {100 - part}%` of the price.", $"Price `= {Rand(most)}/{keep} = {Rand(TopPrice)}`", $"Deposit `= {Rand(TopPrice)} - {Rand(most)} = {Rand(Least)}`" },
                Show = Look($"All the instalments together pay for the blue part only. The orange part is {part}% of the whole column.", 0), Prove = Look($"The deposit and the loan together are the price of {R(TopPrice)}.", 0)
            });
            Questions.Add(count = new Question
            {
                Number = "1.3", Concept = "How many payments a loan needs", Marks = 5, Level = 2, Unit = "payments",
                Ask = $"She finds a cheaper house for {R(price)}. She pays a deposit of {R(deposit)}, and borrows the rest at the same interest rate. Her instalment is now {R(x)} a month. How many payments does she make until the loan is paid off? The last payment is smaller than the others. Count it too.",
                Reply = Reply.Rounded(n, 0),
                Slips = { new Slip { Code = "rounded-down", Typed = () => $"{n - 1}", Help = "After that many payments, she still owes a small amount. She needs one more payment." }, new Slip { Code = "no-interest", Typed = () => $"{Math.Ceiling(Loan / x)}", Help = "That is without interest. A part of each payment is interest." }, new Slip { Code = "forgot-the-deposit", Typed = () => $"{Count(Payments(price, I, x))}", Help = "She doesn't borrow the whole price. Take the deposit away first." }, new Slip { Code = "used-future-value", Typed = () => $"{Count(Math.Log(1 + Loan * I / x) / Math.Log(1 + I))}", Help = "She gets the loan at the start, so use the formula for `P`." } },
                Working = () => new[] { $"The loan is `{Num(price)} - {Num(deposit)} = {Num(Loan)}`.", $"`{Num(Loan)} = ({Num(x)}(1 - (1 + {i})^(-n)))/({i})`", $"`(1 + {i})^(-n) = 1 - ({Num(Loan)} * {i})/{Num(x)} = {Num(1 - Loan * I / x, 4)}...`", $"`-n = (log {Num(1 - Loan * I / x, 4)}...)/(log(1 + {i}))`, so `n = {Num(exact, 2)}`", $"She makes {n} payments: {n - 1} full ones and a smaller one." },
                Show = Look("Each column is the loan at the start of a year. When is nothing owed any more?", 1), Prove = Look($"After {n} payments the house is hers.", 1, n)
            });
            Questions.Add(balance = new Question
            {
                Number = "1.4", Concept = "The balance after some years", Marks = 3, Level = 2, Ask = $"Look at the loan of 1.3 again. How much does she still owe after {k / 12} years, right after payment {k}?",
                Reply = Reply.Money(b),
                Slips = { new Slip { Code = "only-took-payments-off", Typed = () => Rand(Math.Abs(Loan - x * k)), Help = "The bank also adds interest every month." }, new Slip { Code = "loan-without-interest", Typed = () => Rand(Math.Abs(Loan - FinanceSums.Future(x, I, k))), Help = $"The loan also grows with interest for {k} months." }, new Slip { Code = "part-that-is-paid", Typed = () => Rand(Loan - b), Help = "That is the part of the loan that is paid off. How much is still owed?" } },
                Working = () => new[] { $"The loan after {k} months, without payments: `{Num(Loan)}(1 + {i})^{k}`", $"The payments after {k} months: `({Num(x)}((1 + {i})^{k} - 1))/({i})`", $"Balance `= {Rand(Compound(Loan, I, k))} - {Rand(FinanceSums.Future(x, I, k))} = {Rand(b)}`" },
                Show = Look($"The dark column is the loan after {k} payments. Carry the loan and all the payments to this month.", 1, k), Prove = Look("Read what is still owed.", 1, k)
            });
            Questions.Add(months = new Question
            {
                Number = "1.5", Concept = "An extra payment ends the loan earlier", Marks = 4, Level = 4, Unit = "months", Ask = $"Right after payment {k}, she also pays an extra {R(extra)} into the loan. After that she goes on with {R(x)} a month. How many months earlier is the loan paid off now?",
                Reply = Reply.Rounded(Earlier, 0), Follow = () => Follow(rest),
                Slips = { new Slip { Code = "forgot-the-first-payments", Typed = () => $"{n - left}", Help = $"You found how many payments are left. She already made {k} payments before that." }, new Slip { Code = "gave-payments-left", Typed = () => $"{left}", Help = "That is the number of payments that are left. How many months does she save?" }, new Slip { Code = "extra-without-interest", Typed = () => $"{Math.Round(extra / x)}", Help = "The extra amount also saves the interest on it, in every month that is left." } },
                Working = () => new[] { $"She now owes `{Rand(b)} - {Num(extra)} = {Rand(rest)}`.", $"`{Amount(rest)} = ({Num(x)}(1 - (1 + {i})^(-n)))/({i})`", $"`n = -(log(1 - ({Amount(rest)} * {i})/{Num(x)}))/(log(1 + {i})) = {Num(exactLeft, 2)}`, so {left} payments are left.", $"The loan ends after `{k} + {left} = {k + left}` payments. That is `{n} - {k + left} = {Earlier}` months earlier." },
                Show = Look("The extra payment takes the green part away. The dashed line shows the loan without it.", 1, k, true), Prove = Look($"With the extra payment, the loan ends after {k + left} payments. Without it, there are {n}.", 1, k + left, true)
            });
            int later = k / 12 + 4;
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Why an early extra payment helps more", Marks = 2, Level = 2, Ask = $"Suppose she pays the extra {R(extra)} four years later, after {later} years, and not after {k / 12} years. What will be different?",
                Options = new[] { "The loan ends later, and she pays more interest in all.", "The loan ends on the same day, because the extra amount is the same.", "The loan ends earlier, because she owes less by then.", "The loan ends later, but she pays the same interest in all." },
                Why = $"For four more years, the bank charges interest on the {R(extra)} that is still owed. So more of her instalments go to interest, and she needs more payments.",
                Slips = { new Slip { Option = 1, Code = "time-does-not-matter", Help = "The amount is the same, but the time is not. What does the bank charge on money that is still owed?" }, new Slip { Option = 2, Code = "smaller-balance-ends-sooner", Help = "Compare the two plans in the years between the two dates. In which plan does she owe more?" }, new Slip { Option = 3, Code = "same-interest", Help = "She pays the same loan in more instalments. What is the rest of the money?" } },
                Show = Look("The green part is taken off the loan. What is the interest calculated on from that month?", 1, k, true), Prove = () => { Look("", 1, 0, true, later)(); Message = $"With the extra payment after {later} years, she needs {Last} payments. After {k / 12} years, she needed only {k + left}."; }
            });
        }

        /// <summary>The months saved, with the learner's own wrong balance or number of payments.</summary>
        Reply Follow(double rest)
        {
            bool Wrong(Question q) => q.Missed && !double.IsNaN(q.TypedValue) && q.TypedValue > 0; if (!Wrong(count) && !Wrong(balance)) return null;
            double all = Wrong(count) ? Math.Ceiling(count.TypedValue - 1e-7) : n, now = Wrong(balance) ? balance.TypedValue - extra : rest; if (now <= 0 || now * I >= x) return null;
            double saved = all - k - Count(Payments(now, I, x)); return saved > 0 && saved < 999 ? Reply.Rounded(saved, 0) : null;
        }
    }
}
