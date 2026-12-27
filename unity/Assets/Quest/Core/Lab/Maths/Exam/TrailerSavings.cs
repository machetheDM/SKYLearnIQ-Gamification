using System;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// Savings in which the rate, the compounding period and the deposits change on the same day. Thin columns are months and wide columns are
    /// quarters. Each column has three colours: the first amount, the deposits and the interest.
    /// </summary>
    public class TrailerSavings : MathsProblem
    {
        const string InkX = "4ADE9C", InkI = "FBBF24", InkP = "7DB4FF", InkN = "F87171", Blue = "2563EB", PaleBlue = "A9C4F2", Green = "16A34A", PaleGreen = "A6DDB9", Orange = "EA7A17", PaleOrange = "F8D3AE"; const double LastX = 10.2; const int After = 5;
        int years, more, quarters; double first, x, monthly, quarterly, price;             // years: before the change; more: the years until she buys; quarters: the answer of 1.7
        double I => monthly / 12; double J => quarterly / 4; int Change => 12 * years; int Span => 12 * (years + After); int N => 4 * more;
        double Grown => Compound(first, I, Change); double Saved => FinanceSums.Future(x, I, Change); double Then => Grown + Saved; double Put => first + x * Change;
        double Left => Compound(Then, J, N); double Y => (price - Left) * J / (Math.Pow(1 + J, N) - 1); double Earned => Cents(Compound(Then, J, quarters)) - Put; double Effective => 100 * (Math.Pow(1 + I, 12) - 1);
        /// <summary>The nominal rate in % that gives an effective rate in %, with interest `often` times a year.</summary>
        static double Nominal(double effective, int often) => 100 * often * (Math.Pow(1 + effective / 100, 1.0 / often) - 1);
        FinanceGraph graph; FinanceStacks one, oneLater, two, twoLater, three, threeLater, road1, road2; Curve line; Prop trailer; LabChoice view; LabSlider month; Handle grip; Name rate1, rate2, goal, tag; double offer; Question effective, nominal, then, interest, left, deposit, wait;

        public override string Id => "exam-finance-changing-rate";
        public override string Title => "The rate changes on the way";
        public override string Topic => MathsTopic.Finance;
        public override string Aim => "Someone saves for a food trailer. On one day, the interest rate, the compounding period and the deposits all change. Work with each part of the time on its own.";
        public override string[] Problem => new[]
        {
            $"Ms Mokoena from Kimberley wants to buy a food trailer. She opens a savings account with {R(first)}. She also deposits {R(x)} at the end of every month. The first of these deposits is one month after she opens the account.",
            $"For the first {years} years, the interest is {Percent(monthly)} p.a., compounded monthly.",
            $"On the last day of the {years} years, she makes her last monthly deposit. From that day, the interest is {Percent(quarterly)} p.a., compounded quarterly."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 7", "NSC May/June 2021 P1, question 7", "NSC November 2023 P1, question 6", "NSC November 2024 P1, question 7" };
        public override string Model => "Here the rate changes only once. In real life, a savings rate can change many times, and the price of a trailer also goes up.";
        public override string[] DataSheet => new[] { "`A = P(1 + i)^n`", "`F = (x((1 + i)^n - 1))/i`", "`P = (x(1 - (1 + i)^(-n)))/i`" };

        /// <summary>The rounded amounts of the working also give the rounded answer.</summary>
        static bool Tidy(double a, double b) => Math.Abs(Cents(a) + Cents(b) - Cents(a + b)) < 0.001;

        protected override void Build()
        {
            do
            {
                first = 1000 * Random.Next(8, 21); x = 50 * Random.Next(16, 37); years = Random.Next(3, 6); more = Random.Next(2, 4); monthly = Math.Round((6.3 + 0.3 * Random.Next(0, 9)) / 100, 4); quarterly = Math.Round((6.4 + 0.4 * Random.Next(0, 9)) / 100, 4);
                quarters = N + Random.Next(2, 7); price = 1000 * Math.Ceiling((Left + FinanceSums.Future(500 * Random.Next(5, 11), J, N)) / 1000);
            }
            while (Math.Abs(monthly - quarterly) < 0.0075 || !Tidy(Grown, Saved) || !Tidy(price - Left, Left));

            graph = new FinanceGraph(Scene); graph.LastUnit = "years"; int all = years + After; graph.Time(all, 1, 0, "", all * (14 / LastX - 1)); graph.Money(Math.Max(price, Compound(Then, J, 4 * After)) * 1.5);
            road1 = Stacks("8DB8F0"); road2 = Stacks("F4C95D"); oneLater = Stacks(PaleBlue); one = Stacks(Blue); twoLater = Stacks(PaleGreen); two = Stacks(Green); threeLater = Stacks(PaleOrange); three = Stacks(Orange);
            trailer = Scene.Add("FinanceTrailer", 5.35, 0, -1.2); trailer.Scale = 0.95; line = graph.Plane.Curve("5B21B6", u => u >= 0 && u <= LastX + 0.3 ? graph.Y(price) : double.NaN); line.Dashed = true;
            rate1 = Name("1E3A8A", $"{Percent(monthly)} monthly"); rate2 = Name("92400E", $"{Percent(quarterly)} quarterly"); rate1.Middle = rate2.Middle = true; goal = Name("5B21B6", $"trailer {R(price)}"); tag = Name("334155");
            view = Choice("view", "After the change", new[] { "No more deposits", "Deposits every quarter" });
            month = Slider("month", "Months after she opens the account", 0, Span, 1, 0, ""); month.Format = v => Num(v);
            grip = graph.Plane.Grip("month", "month", 1, 0, (u, y) => month.Set(Math.Round(12 * graph.Time(u))), 0, "047857"); Ask();
            Read("In the account", () => Known ? Rand(At(M).all) : "?"); Read("Interest so far", () => M == 0 ? "R0,00" : Known && interest.Closed ? Rand(At(M).all - At(M).own - first) : "?");
            Formula = () =>
            {
                if (!Known || M == 0) return "`\"account\" = \"before\" + \"interest\" + \"deposit\"`"; bool early = M <= Change; string i = early ? Ink(InkI, Rate(monthly) + "/12") : Ink(InkI, Rate(quarterly) + "/4"), n = Ink(InkN, $"{(early ? M : (M - Change) / 3)}");
                return $"`{Ink(InkP, Amount(early ? first : Then))}(1 + {i})^{n}{(early || Quarterly ? $" + ({Ink(InkX, Amount(early ? x : Y))}((1 + {i})^{n} - 1))/({i})" : "")}`";
            };
            Message = "Blue is the first amount, green is the deposits and orange is the interest. A thin column is one month, and a wide column is one quarter. Move the slider.";
        }
        FinanceStacks Stacks(string colour) => new FinanceStacks(Scene, colour);
        Name Name(string colour, string text = "") { var s = graph.Plane.Name(text, 0, 0, 60, colour); s.Pixels = 14; return s; }

        int M => (int)Math.Round(month.Value); bool Quarterly => view.Index == 1; int Buys => Change + 3 * N;
        /// <summary>The account at the end of month m: everything in it, and the deposits that she made after the first amount.</summary>
        (double all, double own) At(int m)
        {
            if (m <= Change) return (Compound(first, I, m) + FinanceSums.Future(x, I, m), x * m);
            int q = (m - Change) / 3; return (Compound(Then, J, q) + (Quarterly ? FinanceSums.Future(Y, J, q) : 0), x * Change + (Quarterly ? Y * q : 0));
        }
        /// <summary>An amount shows only when the question that asks for it is closed.</summary>
        bool Known => M == 0 || (M <= Change ? then.Closed : Quarterly ? deposit.Closed : M <= Buys ? left.Closed : wait.Closed);

        protected override void Pose(double dt)
        {
            graph.Look(-9, 8, 70, 100); foreach (var s in new[] { one, oneLater, two, twoLater, three, threeLater, road1, road2 }) s.Clear();
            int last = Quarterly ? Buys : Span; if (M > last) month.Value = last; if (M > Change && (M - Change) % 3 != 0) month.Value = Change + 3 * Math.Round((M - Change) / 3.0);
            double wide = LastX / Span;
            for (int m = 0; m <= last; m += m < Change ? 1 : 3)
            {
                var (all, own) = At(m); double w = wide * (m <= Change ? 0.42 : 1.2), u = m * wide - 7, a = u - w, b = u + w, h1 = graph.Y(first), h2 = graph.Y(first + own), h3 = graph.Y(all); bool done = m <= M;
                (done ? one : oneLater).Block(a, b, 0, h1, -0.65, -0.3); (done ? two : twoLater).Block(a, b, h1, h2, -0.65, -0.3); (done ? three : threeLater).Block(a, b, h2, h3, -0.65, -0.3);
            }
            road1.Block(-7, Change * wide - 7, 0, 0.05, -1.5, -0.05); road2.Block(Change * wide - 7, LastX - 6.8, 0, 0.05, -1.5, -0.05);
            foreach (var s in new[] { one, oneLater, two, twoLater, three, threeLater, road1, road2 }) s.Draw(); graph.Front(grip, M / 12.0, 1.0);
            rate1.To(Change * wide / 2, graph.High - 1.25); rate2.To((Change * wide + LastX) / 2 + 0.3, graph.High - 1.25); line.Visible = goal.Visible = Quarterly; goal.To(graph.X(1.4), graph.Y(price)); goal.Side = 90;
            trailer["Hatch"].Visible = trailer["Food"].Visible = Quarterly && M == Buys; trailer["Shut"].Visible = !(Quarterly && M == Buys);
            tag.Visible = Known && M > 0 && !(Quarterly && M == Buys); tag.Text = R(At(M).all); tag.To(M * wide, graph.Y(At(M).all)); tag.Side = 100;
        }

        Action Look(string say, int which, int at = 0) => () => { view.Index = which; month.Value = at; Message = say; };
        static bool Wrong(Question q) => q.Missed && !double.IsNaN(q.TypedValue) && q.TypedValue > 0 && q.TypedValue < 1e9;

        void Ask()
        {
            string i = $"{Rate(monthly)}/12", j = $"{Rate(quarterly)}/4"; double end = Put + Earned, grow = Math.Pow(1 + J, N) - 1; double Log(double v) => Math.Log(v) / Math.Log(1 + J);
            Questions.Add(effective = new Question
            {
                Number = "1.1", Concept = "The effective rate before the change", Marks = 2, Level = 1, Unit = "%", Ask = "Calculate the effective annual interest rate in the time before the change. Give your answer as a percentage, rounded to TWO decimals.", Reply = Reply.Rounded(Effective),
                Slips =
                {
                    new Slip { Code = "used-quarters", Typed = () => Num(100 * (Math.Pow(1 + monthly / 4, 4) - 1), 2), Help = "Before the change, the interest is compounded monthly. How many months are there in a year?" },
                    new Slip { Code = "other-rate", Typed = () => Num(100 * (Math.Pow(1 + J, 4) - 1), 2), Help = "That is the effective rate after the change. Use the rate before the change." },
                    new Slip { Code = "gave-the-nominal-rate", Typed = () => Num(100 * monthly, 2), Help = "That is the nominal rate. With interest on interest, the effective rate is a little higher." },
                    new Slip { Code = "forgot-minus-one", Typed = () => Num(100 + Effective, 2), Help = "That is the money after one year as a percentage of the money at the start. How much of it is interest?" }
                },
                Working = () => new[] { $"`1 + i = (1 + {i})^12`", $"`i = {Digits(Effective / 100, 6)}`, so the effective rate is {Fixed(Effective, 2)}% p.a." },
                Show = Look("Think of one rand in this account. The bank adds interest 12 times in a year. How much is the rand worth after the 12 months?", 0, 12), Prove = Look($"After 12 months, every rand has become `(1 + {i})^12` rand.", 0, 12)
            });
            do offer = 6.5 + 0.05 * Random.Next(0, 61); while (Math.Abs(Nominal(offer, 12) - 100 * monthly) < 0.15); string whole = Num(1 + offer / 100, 4);
            Questions.Add(nominal = new Question
            {
                Number = "1.2", Concept = "The nominal rate from an effective rate", Marks = 3, Level = 2, Unit = "%", Ask = $"On the day when she opens the account, another bank offers an effective interest rate of {Num(offer)}% p.a. That bank also compounds the interest monthly. Calculate its nominal annual interest rate. Give your answer as a percentage, rounded to TWO decimals.", Reply = Reply.Rounded(Nominal(offer, 12)),
                Slips =
                {
                    new Slip { Code = "found-effective", Typed = () => Num(100 * (Math.Pow(1 + offer / 1200, 12) - 1), 2), Help = $"You worked the other way round. {Num(offer)}% is already the effective rate. So the nominal rate must be a little lower." },
                    new Slip { Code = "rate-of-one-month", Typed = () => Num(Nominal(offer, 12) / 12, 2), Help = "That is the rate for one month. The nominal rate is for a year." }, new Slip { Code = "used-quarters", Typed = () => Num(Nominal(offer, 4), 2), Help = "This bank also compounds the interest monthly. How many months are there in a year?" },
                    new Slip { Code = "gave-the-effective-rate", Typed = () => Num(offer, 2), Help = "That is the effective rate. It already has the interest on interest in it." }
                },
                Working = () => new[] { $"`{whole} = (1 + i/12)^12`", $"`i/12 = root(12 ; {whole}) - 1 = {Digits(Nominal(offer, 12) / 1200, 8)}`", $"`i = {Digits(Nominal(offer, 12) / 100, 6)}`, so the nominal rate is {Fixed(Nominal(offer, 12), 2)}% p.a., compounded monthly." },
                Show = Look("Now you know what one rand becomes in a year. It grew 12 times, once a month, and each time with the same rate. Which calculation undoes a power of 12?", 0, 12), Prove = Look("Work back to check: one twelfth of your rate, 12 times with interest on interest, gives the effective rate of the other bank.", 0, 12)
            });
            Questions.Add(then = new Question
            {
                Number = "1.3", Concept = "One amount and monthly deposits", Marks = 4, Level = 2, Ask = $"How much is in Ms Mokoena's own account right after the last monthly deposit?", Reply = Reply.Money(Then),
                Slips =
                {
                    new Slip { Code = "forgot-the-first-amount", Typed = () => Rand(Saved), Help = $"That is only the monthly deposits. What happens to the {R(first)} in the same time?" }, new Slip { Code = "forgot-the-deposits", Typed = () => Rand(Grown), Help = "That is only the first amount. Now add the future value of the monthly deposits." },
                    new Slip { Code = "first-amount-did-not-grow", Typed = () => Rand(first + Saved), Help = $"The {R(first)} also earns interest for the {years} years." }, new Slip { Code = "used-present-value", Typed = () => Rand(Grown + Present(x, I, Change)), Help = "We want the value of the deposits at the end, after the last one. Which formula gives that?" },
                    new Slip { Code = "rate-not-divided", Typed = () => Rand(Compound(first, monthly, years) + FinanceSums.Future(x, monthly, Change)), Help = "The interest is compounded monthly. What is the rate for one month?" }
                },
                Working = () => new[] { $"There are `12 * {years} = {Change}` months and {Change} deposits. For one month, `i = {i}`.", $"The first amount: `{Num(first)}(1 + {i})^{Change} = {Rand(Grown)}`", $"The deposits: `({Num(x)}((1 + {i})^{Change} - 1))/({i}) = {Rand(Saved)}`", $"Together: {Rand(Then)}" },
                Show = Look("Take the first amount and the monthly deposits apart. Carry each of them to the day of the change. Where is that day in the scene?", 0, 12), Prove = Look("On the day of the change, the account has the first amount, all the deposits and the interest.", 0, Change)
            });
            Questions.Add(interest = new Question
            {
                Number = "1.4", Concept = "Interest is not her own money", Marks = 2, Level = 1, Ask = $"How much of the amount in 1.3 is interest?", Reply = Reply.Money(Then - Put),
                Follow = () => Wrong(then) && then.TypedValue > Put ? Reply.Money(then.TypedValue - Put) : null,
                Slips =
                {
                    new Slip { Code = "forgot-the-first-amount", Typed = () => Rand(Then - x * Change), Help = $"The {R(first)} is also her own money, and not interest." }, new Slip { Code = "forgot-the-deposits", Typed = () => Rand(Then - first), Help = "The monthly deposits are also her own money, and not interest." },
                    new Slip { Code = "gave-her-own-money", Typed = () => Rand(Put), Help = "That is all the money that she put in. The interest is what the bank added to it." }
                },
                Working = () => new[] { $"She put in `{Num(first)} + {Change} * {Num(x)} = {Num(Put)}` rand.", $"Interest: `{Fixed(Then, 2)} - {Num(Put)} = {Fixed(Then - Put, 2)}`, so {Rand(Then - Put)}." },
                Show = Look("The interest is the orange part. The blue and the green parts are her own money. How much did she put in?", 0, 12), Prove = Look("Take the blue and the green parts away. The orange part is the interest.", 0, Change)
            });
            Questions.Add(left = new Question
            {
                Number = "1.5", Concept = "After the change of rate", Marks = 3, Level = 2, Ask = $"Suppose she makes no more deposits after the change, and leaves all the money in the account. How much is in the account {more} years after the change?", Reply = Reply.Money(Left),
                Follow = () => Wrong(then) ? Reply.Money(Compound(then.TypedValue, J, N)) : null,
                Slips =
                {
                    new Slip { Code = "kept-the-old-rate", Typed = () => Rand(Compound(Then, I, 12 * more)), Help = "That is with the old rate. Which rate and which compounding period does the account have now?" },
                    new Slip { Code = "used-months", Typed = () => Rand(Compound(Then, quarterly / 12, 12 * more)), Help = "After the change, the interest is compounded quarterly. How many quarters are there in a year?" },
                    new Slip { Code = "years-for-quarters", Typed = () => Rand(Compound(Then, J, more)), Help = $"`n` counts the quarters. How many quarters are there in {more} years?" }, new Slip { Code = "rate-not-divided", Typed = () => Rand(Compound(Then, quarterly, N)), Help = "What is the rate for one quarter? Divide the yearly rate by 4." }
                },
                Working = () => new[] { $"For one quarter, `i = {j}`, and `n = 4 * {more} = {N}`.", $"`A = {Fixed(Then, 2)}(1 + {j})^{N}`", $"`= {Rand(Left)}`" },
                Show = Look("The day of the change is a new start. The amount of 1.3 is now one amount that grows with the new rate. How many wide columns are in one year?", 0, Change), Prove = Look("Without deposits, only the orange part grows.", 0, Buys)
            });
            Questions.Add(deposit = new Question
            {
                Number = "1.6", Concept = "New deposits with the new rate", Marks = 4, Level = 3, Ask = $"The food trailer costs {R(price)}. She wants to have exactly this amount {more} years after the change. So she goes on saving: at the end of every quarter after the change, she deposits an equal amount. The last deposit is on the day when she buys the trailer. How much is each deposit?", Reply = Reply.Money(Y),
                Follow = () => { double own = Wrong(left) ? left.TypedValue : Wrong(then) ? Compound(then.TypedValue, J, N) : double.NaN; return own < price ? Reply.Money((price - own) * J / grow) : null; },
                Slips =
                {
                    new Slip { Code = "forgot-the-money-in-the-account", Typed = () => Rand(price * J / grow), Help = "There is already money in the account on the day of the change. How much of the price does that money pay?" },
                    new Slip { Code = "money-did-not-grow", Typed = () => Rand((price - Then) * J / grow), Help = $"The money of 1.3 also grows until the day when she buys the trailer. Use your answer to 1.5." },
                    new Slip { Code = "used-months", Typed = () => Rand((price - Left) * quarterly / 12 / (Math.Pow(1 + quarterly / 12, 12 * more) - 1)), Help = "She now saves at the end of every quarter. Count quarters, and use the rate for one quarter." },
                    new Slip { Code = "used-present-value", Typed = () => Rand(Instalment(price - Left, J, N)), Help = "She needs the money at the end of the deposits. Which formula gives the value at the end?" }
                },
                Working = () => new[] { $"The money that is there already grows to {Rand(Left)} (see 1.5).", $"The new deposits must give `{Num(price)} - {Fixed(Left, 2)} = {Fixed(price - Left, 2)}`.", $"`{Fixed(price - Left, 2)} = (x((1 + {j})^{N} - 1))/({j})`", $"`x = {Rand(Y)}`" },
                Show = Look("The dashed line is the price. The money of 1.3 grows, but it doesn't reach the line on its own. How much must the new deposits give?", 1, Change), Prove = Look("With these deposits, she can buy the trailer on the right day.", 1, Buys)
            });
            Questions.Add(wait = new Question
            {
                Number = "1.7", Concept = "How long, from the total interest", Marks = 5, Level = 4, Unit = "quarters", Reply = Reply.Exact($"{quarters}"),
                Ask = $"Suppose again that she makes no deposits after the change. She leaves the money in the account for longer than {more} years, and then takes it all out. From the day when she opened the account until that day, it earned {Rand(Earned)} interest in total. How many quarters after the change does she take the money out?",
                Follow = () => { double n = Wrong(then) ? Math.Round(Log(end / then.TypedValue)) : 0; return n > 0 && n < 200 ? Reply.Exact($"{n}") : null; },
                Slips =
                {
                    new Slip { Code = "interest-only-after-the-change", Typed = () => $"{Math.Round(Log(1 + Earned / Then))}", Help = "The total interest starts on the day when she opened the account. Some of it was already in the amount of 1.3." },
                    new Slip { Code = "forgot-the-first-amount", Typed = () => $"{Math.Round(Log((end - first) / Then))}", Help = $"The {R(first)} is also her own money. The amount that she takes out is all her own money and all the interest." },
                    new Slip { Code = "gave-years", Typed = () => Num(quarters / 4.0), Help = "That is the number of years. How many quarters is that?" },
                    new Slip { Code = "counted-from-the-start", Typed = () => $"{quarters + 4 * years}", Help = "Count only the quarters after the change of the rate." }
                },
                Working = () => new[] { $"She takes out her own money and the interest: `{Num(Put)} + {Fixed(Earned, 2)} = {Fixed(end, 2)}`", $"`{Fixed(end, 2)} = {Fixed(Then, 2)}(1 + {j})^n`", $"`(1 + {j})^n = {Digits(end / Then, 5)}`", $"`n = (log {Digits(end / Then, 5)})/(log(1 + {j})) = {quarters}`", $"She takes the money out {quarters} quarters after the change." },
                Show = Look("All the orange is interest, also the part from before the change. Her own money stays the same after the change. How much money does she take out?", 0, Change), Prove = Look($"After {quarters} quarters, the orange part is {Rand(Earned)}.", 0, Change + 3 * quarters)
            });
        }
    }
}
