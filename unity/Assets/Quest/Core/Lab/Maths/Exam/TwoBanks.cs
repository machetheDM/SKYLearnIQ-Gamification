using System;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// Two banks side by side. A mother compares two investments, and her son compares two loans. Bank A is purple and Bank B is teal. The last
    /// view is one loan with larger payments: the green part is the extra money that he may take out again.
    /// </summary>
    public class TwoBanks : MathsProblem
    {
        const string InkA = "C4B5FD", InkB = "5EEAD4", InkI = "FBBF24", InkX = "4ADE9C", Purple = "6D28D9", PalePurple = "C9BCF0", Teal = "0F766E", PaleTeal = "A5D3CD", Grey = "64748B", PaleGrey = "C9D0DA", Blue = "2563EB", PaleBlue = "A9C4F2", Green = "16A34A", PaleGreen = "A6DDB9"; const double LastX = 10.2;
        int years, na, nb, k; double money, simple, half, loan, rate, payB, pays;          // na, nb: the payments at the two banks; pays: what he really pays; k: the month in which he takes the extra out
        double AtA => Simple(money, simple, years); double AtB => Compound(money, half / 2, 2 * years); double Same => 12 * (Math.Pow(1 + half / 2, 1 / 6.0) - 1);
        double I => rate / 12; double X => Cents(Instalment(loan, I, na)); double Less => nb * payB - na * X; double Extra => FinanceSums.Future(pays - X, I, k);
        FinanceGraph graph; FinanceStacks[] all; FinanceStacks own, ownLater, a, aLater, b, bLater, owed, owedLater, extra, extraLater; Curve line; Prop bakkie, bag; LabChoice view; LabSlider year, month; Handle grip; Name tagA, tagB, nameLine; Question atA, better, match, pay, cost, take;

        public override string Id => "exam-finance-two-banks";
        public override string Title => "Two banks, two offers";
        public override string Topic => MathsTopic.Finance;
        public override string Aim => "Compare two investments and two loans. Find an interest rate that is not given, and find out how much extra money someone paid into a loan.";
        public override string[] Problem => new[]
        {
            $"Mrs Naidoo from KwaDukuza gets {R(money)} when she retires, and invests it for {years} years. She does not add money or take any out. Bank A pays {Percent(simple)} p.a. simple interest. Bank B pays {Percent(half)} p.a., compounded half-yearly.",
            $"Her son Kiran wants to borrow {R(loan)} for a second-hand bakkie. He would make equal payments at the end of every month. The first payment is one month after he gets the loan.",
            $"Bank A asks {Percent(rate)} p.a., compounded monthly, and the loan is paid off in {na / 12} years. Bank B asks {nb} payments of {Rand(payB)}."
        };
        public override string[] PastPapers => new[] { "NSC November 2019 P1, question 6", "NSC May/June 2021 P1, question 7", "NSC May/June 2024 P1, question 7", "NSC November 2024 P1, question 7" };
        public override string Model => "Real loans also have fees and insurance. Not every bank lets you take extra payments out of a loan again: ask before you sign.";
        public override string[] DataSheet => new[] { "`A = P(1 + in)`", "`A = P(1 + i)^n`", "`F = (x((1 + i)^n - 1))/i`", "`P = (x(1 - (1 + i)^(-n)))/i`" };

        protected override void Build()
        {
            do
            {
                money = 1000 * Random.Next(32, 76); years = Random.Next(6, 10); half = Math.Round((7 + 0.2 * Random.Next(0, 11)) / 100, 4); simple = Math.Round((8 + 0.1 * Random.Next(0, 35)) / 100, 4);
                loan = 5000 * Random.Next(24, 45); rate = Math.Round((11.1 + 0.3 * Random.Next(0, 10)) / 100, 4); na = 12 * Random.Next(4, 6); nb = na + 24; payB = Cents(Instalment(loan, (rate - 0.003 * Random.Next(1, 5)) / 12, nb));
                pays = 100 * Math.Ceiling((X + 100 * Random.Next(4, 11)) / 100); k = 12 * Random.Next(2, na / 12 - 1);
            }
            while (simple < half + 0.006 || AtB < AtA * 1.012 || AtB > AtA * 1.12 || Less < 0.03 * loan || Balance(loan, I, pays, k) < 0.15 * loan);

            graph = new FinanceGraph(Scene); graph.LastUnit = "years";
            ownLater = Stacks(PaleGrey); own = Stacks(Grey); aLater = Stacks(PalePurple); a = Stacks(Purple); bLater = Stacks(PaleTeal); b = Stacks(Teal); owedLater = Stacks(PaleBlue); owed = Stacks(Blue); extraLater = Stacks(PaleGreen); extra = Stacks(Green);
            all = new[] { own, ownLater, a, aLater, b, bLater, owed, owedLater, extra, extraLater }; bakkie = Scene.Add("FinanceBakkie", 5.2, 0, -1.5); bakkie.Scale = 0.62; bag = Scene.Add("FinanceBag", 5.3, 0, -1.0); bag.Scale = 1.1;
            line = graph.Plane.Curve("475569", u => u >= 0 && u <= LastX + 0.3 ? graph.Y(Base) : double.NaN); line.Dashed = true; nameLine = Name("334155"); tagA = Name("5B21B6"); tagB = Name("115E59");
            view = Choice("view", "Look at", new[] { "The two investments", "Bank A's new offer", "The two loans", "Kiran pays more" });
            year = Slider("year", "Years of the investment", 0, years, 1, 0, ""); month = Slider("month", "Months of the loan", 0, nb, 1, 0, ""); year.Format = month.Format = v => Num(v); year.Visible = () => !Loans; month.Visible = () => Loans;
            grip = graph.Plane.Grip("time", "time", 1, 0, (u, y) => { double t = graph.Time(u); if (Loans) month.Set(Math.Round(12 * t)); else year.Set(Math.Round(t)); }, 0, "047857"); Ask();
            Read("", () => KnowsA ? Rand(V == 3 ? Plan(M) : A(T)) : "?"); Read("", () => KnowsB ? Rand(V == 3 ? More(M) : B(T)) : "?");
            Formula = () =>
            {
                string i = Ink(InkI, Rate(rate) + "/12"), xb = $"(1 + {Ink(InkI, Rate(half) + "/2")})^({2 * years})";
                if (V == 0) return T > 0 && atA.Closed ? better.Closed ? $"`{Num(money)}(1 + {Ink(InkI, Rate(half) + "/2")})^{Ink(InkB, $"{2 * T}")}`" : $"`{Num(money)}(1 + {Ink(InkI, Rate(simple))} * {Ink(InkA, $"{T}")})`" : "`\"worth\" = \"money invested\" + \"interest\"`";
                if (V == 1) return $"`(1 + {Ink(InkA, (match.Closed ? Rate(Math.Round(Same, 4)) : "r") + "/12")})^({12 * years}) = {xb}`";
                if (V == 2) return "`\"all the payments\" = \"loan\" + \"interest\"`"; return take.Closed && M > 0 && More(M) > 0 ? $"`({Ink(InkX, Amount(pays - X))}((1 + {i})^{Ink(InkB, $"{M}")} - 1))/({i})`" : "`\"extra\" = \"owed with the plan\" - \"owed now\"`";
            };
            Message = "Grey is the money that Mrs Naidoo invests. Purple is the interest of Bank A, and teal is the interest of Bank B. Move the slider. Which bank is ahead in the first years?";
        }
        FinanceStacks Stacks(string colour) => new FinanceStacks(Scene, colour);
        Name Name(string colour, string text = "") { var s = graph.Plane.Name(text, 0, 0, 60, colour); s.Pixels = 14; return s; }

        int V => view.Index; bool Loans => V > 1; int T => (int)Math.Round(year.Value); int M => (int)Math.Round(month.Value); double Base => V == 2 ? loan : money;
        double A(int t) => V == 0 ? Simple(money, simple, t) : V == 1 ? Compound(money, Same / 12, 12 * t) : Math.Min(M, na) * X; double B(int t) => V < 2 ? Compound(money, half / 2, 2 * t) : Math.Min(M, nb) * payB;
        /// <summary>What Kiran owes at Bank A after month m, with the instalment of the plan and with the larger payments.</summary>
        double Plan(int m) => m >= na ? 0 : Math.Max(0, Balance(loan, I, X, m)); double More(int m) => Math.Max(0, Balance(loan, I, pays, m));
        bool KnowsA => (Loans ? M : T) == 0 || (V == 0 ? atA.Closed : V == 1 ? match.Closed : V == 2 ? pay.Closed : take.Closed); bool KnowsB => (Loans ? M : T) == 0 || (V == 0 ? better.Closed : V == 1 ? match.Closed : V == 2 ? cost.Closed : take.Closed);

        protected override void Pose(double dt)
        {
            graph.Look(-9, 8, 70, 100); foreach (var s in all) s.Clear(); int end = V < 2 ? years : V == 2 ? nb / 12 : na / 12; graph.Time(end, 1, 0, "", end * (14 / LastX - 1)); graph.Money(1.45 * (V < 2 ? AtB : V == 2 ? nb * payB : loan));
            if (V == 2 && M % 6 != 0) month.Value = Math.Round(month.Value / 6) * 6; if (V == 3 && M > na) month.Value = na; month.Max = V == 3 ? na : nb;
            Readings[0].Name = V < 2 ? "Bank A: worth" : V == 2 ? "Paid to Bank A" : "The plan: he owes"; Readings[1].Name = V < 2 ? "Bank B: worth" : V == 2 ? "Paid to Bank B" : "Kiran owes";
            if (V == 3) for (int m = 0; m <= na; m++) { double wide = LastX / na, u = m * wide - 7, w = wide * 0.42, low = graph.Y(More(m)), high = graph.Y(Plan(m)); (m <= M ? owed : owedLater).Block(u - w, u + w, 0, low, -0.65, -0.3); (m <= M ? extra : extraLater).Block(u - w, u + w, low, Math.Max(low, high), -0.65, -0.3); }
            else
            {
                int many = V == 2 ? nb / 6 : years; double wide = LastX / many, w = Math.Min(0.36, wide * 0.4), floor = graph.Y(Base);
                for (int t = 0; t <= many; t++)
                {
                    double u = t * wide - 7, va = V == 2 ? Math.Min(6 * t, na) * X : A(t), vb = V == 2 ? 6 * t * payB : B(t); bool done = t <= (V == 2 ? M / 6 : T);
                    void Bar(double from, double to, double v, FinanceStacks now, FinanceStacks later) { double h = graph.Y(v); (done ? own : ownLater).Block(from, to, 0, Math.Min(h, floor), -0.65, -0.3); (done ? now : later).Block(from, to, floor, Math.Max(floor, h), -0.65, -0.3); (done ? now : later).Block(from, to, 0.001, 0.12, -0.78, -0.66); }
                    Bar(u - w, u - 0.02, va, a, aLater); Bar(u + 0.02, u + w, vb, b, bLater);
                }
            }
            foreach (var s in all) s.Draw(); graph.Front(grip, Loans ? M / 12.0 : T, 1.15); bakkie.Visible = Loans; bag.Visible = !Loans;
            line.Visible = nameLine.Visible = V != 3; nameLine.Text = V == 2 ? $"the loan {R(loan)}" : $"invested {R(money)}"; nameLine.To(LastX + 0.3, graph.Y(Base)); nameLine.Side = 0;
            double x = graph.X(Loans ? M / 12.0 : T); bool zero = (Loans ? M : T) == 0; tagA.Visible = V < 3 || zero || KnowsA && Plan(M) - More(M) > 0.05 * loan; tagB.Visible = V < 3 && !zero;
            if (V == 3) { tagA.Text = zero ? $"the loan {R(loan)}" : $"extra {R(Plan(M) - More(M))}"; tagA.To(x, graph.Y(Plan(M))); tagA.Side = 50; return; }
            tagA.Text = zero ? "A and B" : "A"; tagB.Text = "B"; tagA.To(Math.Max(0, x - 0.18), graph.Y(A(T))); tagB.To(x + 0.18, graph.Y(B(T))); tagA.Side = zero ? 60 : 110; tagB.Side = 70;
        }

        Action Look(string say, int which, int at = 0) => () => { view.Index = which; month.Max = nb; (which < 2 ? year : month).Value = at; Message = say; };
        static bool Wrong(Question q) => q.Missed && !double.IsNaN(q.TypedValue) && q.TypedValue > 0 && q.TypedValue < 1e9;
        double MyX => Wrong(pay) ? pay.TypedValue : double.NaN;

        void Ask()
        {
            string i = $"{Rate(rate)}/12", h = $"{Rate(half)}/2"; double gap = pays - X;
            Questions.Add(atA = new Question
            {
                Number = "1.1", Concept = "Simple interest", Marks = 2, Level = 1, Ask = $"How much is Mrs Naidoo's investment worth at Bank A after {years} years?", Reply = Reply.Money(AtA),
                Slips =
                {
                    new Slip { Code = "compound-interest", Typed = () => Rand(Compound(money, simple, years)), Help = "That is with compound interest. What kind of interest does Bank A pay?" }, new Slip { Code = "gave-the-interest", Typed = () => Rand(AtA - money), Help = "That is only the interest. The investment is also the money that she put in." },
                    new Slip { Code = "one-year", Typed = () => Rand(money * (1 + simple)), Help = $"That is after one year. The money stays there for {years} years." }
                },
                Working = () => new[] { "`A = P(1 + in)`", $"`= {Num(money)}(1 + {Rate(simple)} * {years}) = {Fixed(AtA, 2)}`, so {Rand(AtA)}." },
                Show = Look("Look at the purple parts. With simple interest, the same amount is added every year. How much is that?", 0, 1), Prove = Look("Every year adds the same purple step.", 0, years)
            });
            Questions.Add(better = new Question
            {
                Number = "1.2", Concept = "Two investments", Marks = 3, Level = 2, Ask = $"Bank B has the lower rate, but it pays more after {years} years. How much more is the investment worth at Bank B than at Bank A?", Reply = Reply.Money(AtB - AtA),
                Follow = () => Wrong(atA) && atA.TypedValue < AtB ? Reply.Money(AtB - atA.TypedValue) : null,
                Slips =
                {
                    new Slip { Code = "gave-the-amount", Typed = () => Rand(AtB), Help = "That is what the investment is worth at Bank B. How much more is that than at Bank A?" }, new Slip { Code = "compounded-yearly", Typed = () => Rand(Math.Abs(Compound(money, half, years) - AtA)), Help = "Half-yearly means twice a year. What is the rate for half a year, and how many half-years are there?" },
                    new Slip { Code = "years-for-half-years", Typed = () => Rand(Math.Abs(Compound(money, half / 2, years) - AtA)), Help = $"`n` counts the half-years. How many half-years are there in {years} years?" }, new Slip { Code = "quarters", Typed = () => Rand(Math.Abs(Compound(money, half / 4, 4 * years) - AtA)), Help = "Half-yearly means twice a year, and not four times." }
                },
                Working = () => new[] { $"For half a year, `i = {h}`, and `n = 2 * {years} = {2 * years}`.", $"Bank B: `A = {Num(money)}(1 + {h})^{2 * years} = {Fixed(AtB, 2)}`", $"`{Fixed(AtB, 2)} - {Fixed(AtA, 2)} = {Fixed(Cents(AtB) - Cents(AtA), 2)}`, so {Rand(AtB - AtA)} more." },
                Show = Look("In the first years, Bank A is ahead. But at Bank B, the interest also earns interest. How many times in a year does Bank B add interest?", 0, 1), Prove = Look("Every teal step is bigger than the one before it. At the end, Bank B is ahead.", 0, years)
            });
            Questions.Add(match = new Question
            {
                Number = "1.3", Concept = "Finding the rate", Marks = 4, Level = 3, Unit = "% p.a.", Ask = $"Bank A wants to make a better offer: compound interest, compounded monthly. What must the interest rate per year be, so that the investment is worth the same as at Bank B after the {years} years? Give your answer as a percentage, rounded to TWO decimals.", Reply = Reply.Rounded(100 * Same),
                Follow = () => { double worth = Wrong(better) ? better.TypedValue + (Wrong(atA) ? atA.TypedValue : AtA) : 0; return worth > money ? Reply.Rounded(1200 * (Math.Pow(worth / money, 1.0 / (12 * years)) - 1)) : null; },
                Slips =
                {
                    new Slip { Code = "gave-the-rate-for-a-month", Typed = () => Num(100 * Same / 12, 2), Help = "That is the rate for one month. The question asks for the rate per year." }, new Slip { Code = "gave-the-effective-rate", Typed = () => Num(100 * (Math.Pow(1 + half / 2, 2) - 1), 2), Help = "That is the effective rate. Bank A adds interest every month, so its nominal rate is lower." },
                    new Slip { Code = "same-rate", Typed = () => Num(100 * half, 2), Help = "With the same rate, Bank A would pay more than Bank B, because it adds interest more often." },
                    new Slip { Code = "matched-the-simple-interest", Typed = () => Num(1200 * (Math.Pow(AtA / money, 1.0 / (12 * years)) - 1), 2), Help = "That gives the old amount of Bank A. The investment must be worth as much as at Bank B." }
                },
                Working = () => new[] { $"`{Num(money)}(1 + r/12)^{12 * years} = {Fixed(AtB, 2)}`", $"`1 + r/12 = root({12 * years} ; {Fixed(AtB, 2)}/{Num(money)}) = {Digits(1 + Same / 12, 7)}`", $"`r = 12 * {Digits(Same / 12, 7)} = {Digits(Same, 6)}`", $"The rate is {Fixed(100 * Same, 2)}% p.a., compounded monthly." },
                Show = Look("Now Bank A adds interest every month. The two columns must be equal at the end. What must every rand become at both banks?", 1, 0), Prove = Look("With this rate, the two banks pay the same.", 1, years)
            });
            Questions.Add(pay = new Question
            {
                Number = "1.4", Concept = "The payment of a loan", Marks = 3, Level = 2, Ask = "Calculate Kiran's monthly payment if he takes the loan of Bank A.", Reply = Reply.Money(X),
                Slips =
                {
                    new Slip { Code = "used-future-value", Typed = () => Rand(loan * I / (Math.Pow(1 + I, na) - 1)), Help = "He gets the loan at the start, before the first payment. Which formula gives the value at the start?" }, new Slip { Code = "years-for-months", Typed = () => Rand(Instalment(loan, I, na / 12)), Help = "He pays every month. How many payments are there in the whole time?" },
                    new Slip { Code = "rate-not-divided", Typed = () => Rand(Instalment(loan, rate, na)), Help = "The interest is compounded monthly. What is the rate for one month?" }, new Slip { Code = "no-interest", Typed = () => Rand(loan / na), Help = "That is without interest. The bank adds interest every month." }
                },
                Working = () => new[] { $"`{Num(loan)} = (x(1 - (1 + {i})^(-{na})))/({i})`", $"`x = ({Num(loan)} * {i})/(1 - (1 + {i})^(-{na}))`", $"`x = {Rand(X)}`" },
                Show = Look("The columns are the payments so far. At Bank A, they stop when the loan is paid off. How many payments are there?", 2, 6), Prove = Look("After the last payment, the grey part has paid back the loan, and the purple part is interest.", 2, na)
            });
            Questions.Add(cost = new Question
            {
                Number = "1.5", Concept = "Two loans", Marks = 2, Level = 1, Ask = "The payments of Bank B are smaller. But how much more does Kiran pay in total at Bank B than at Bank A? Use your payment of 1.4, rounded to the nearest cent.", Reply = Reply.Money(Less),
                Follow = () => MyX * na < nb * payB ? Reply.Money(nb * payB - na * MyX) : null,
                Slips =
                {
                    new Slip { Code = "difference-of-one-month", Typed = () => Rand(X - payB), Help = "That is the difference between two payments. How many payments does he make at each bank?" }, new Slip { Code = "same-number-of-payments", Typed = () => Rand(na * (X - payB)), Help = $"Bank B asks {nb} payments, and Bank A asks {na}." },
                    new Slip { Code = "gave-the-interest", Typed = () => Rand(nb * payB - loan), Help = "That is the interest at Bank B. Compare it with the interest at Bank A." }
                },
                Working = () => new[] { $"Bank A: `{na} * {Fixed(X, 2)} = {Fixed(na * X, 2)}`. Bank B: `{nb} * {Fixed(payB, 2)} = {Fixed(nb * payB, 2)}`.", $"`{Fixed(nb * payB, 2)} - {Fixed(na * X, 2)} = {Fixed(Less, 2)}`, so {Rand(Less)} more." },
                Show = Look("The dashed line is the loan. All that he pays above the line is interest. For how many months does he pay at each bank?", 2, 6), Prove = Look("Bank B gets smaller payments, but for two years longer. The teal part is bigger than the purple part.", 2, nb)
            });
            Questions.Add(take = new Question
            {
                Number = "1.6", Concept = "Extra money in a loan", Marks = 4, Level = 4,
                Ask = $"Kiran takes the loan of Bank A, but from the first month he pays {R(pays)} every month. After {k / 12} years, right after a payment, he needs money for a new engine. The bank says that he may take out all the extra that he has paid, with the interest that it saved him. Then he owes the same as someone who always made the payment of 1.4. How much may he take out? Use your payment of 1.4, rounded to the nearest cent.", Reply = Reply.Money(Extra),
                Follow = () => MyX < pays ? Reply.Money(FinanceSums.Future(pays - MyX, I, k)) : null,
                Slips =
                {
                    new Slip { Code = "no-interest", Typed = () => Rand(k * gap), Help = "That is the extra money without interest. Every extra amount also saved him interest from the day when he paid it." }, new Slip { Code = "gave-what-he-owes", Typed = () => Rand(Balance(loan, I, pays, k)), Help = "That is what he owes now. What would he owe with the payment of 1.4?" },
                    new Slip { Code = "gave-what-the-plan-owes", Typed = () => Rand(Balance(loan, I, X, k)), Help = "That is what he would owe with the payment of 1.4. How much less does he owe now?" }, new Slip { Code = "used-present-value", Typed = () => Rand(Present(gap, I, k)), Help = $"We want the value of the extra money after the {k} months. Which formula gives the value at the end?" },
                    new Slip { Code = "all-the-payments", Typed = () => Rand(FinanceSums.Future(pays, I, k)), Help = "Only a part of each payment is extra. How much more than the payment of 1.4 does he pay every month?" }
                },
                Working = () => new[] { $"Every month he pays `{Num(pays)} - {Fixed(X, 2)} = {Fixed(gap, 2)}` extra.", $"These are {k} equal amounts, with `i = {i}`.", $"`F = ({Fixed(gap, 2)}((1 + {i})^{k} - 1))/({i})`", $"`= {Rand(Extra)}`" },
                Show = Look("Blue is what Kiran owes. Blue and green together are what he would owe with the payment of 1.4. The extra money that he pays every month makes the green part grow. What else makes it grow?", 3, 6), Prove = Look("The green part is what he may take out. After that, he owes the same as with the payment of 1.4.", 3, k)
            });
        }
    }
}
