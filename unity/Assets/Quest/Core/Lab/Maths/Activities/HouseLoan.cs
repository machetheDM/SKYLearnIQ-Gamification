using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// A house loan that is paid off month by month. Every payment splits into interest (red) and a part that makes the loan
    /// smaller (blue). The coloured part of the house is the part that is paid for.
    /// </summary>
    public class HouseLoan : MathsActivity
    {
        const string InkX = "7DB4FF", InkI = "FBBF24", InkN = "4ADE9C", Blue = "2563EB", Pale = "A9C4F2", Red = "DC2626", Green = "047857"; const int Years = 25, Most = 12 * Years; const double End = 10.1, HouseAt = 12.15;
        static readonly int[] Goals = { 20, 15, 10 };
        double home, homeRate, loan, rate, exactX = -1; bool free, hide, playing; double shown; readonly HashSet<int> kept = new HashSet<int>();
        FinanceGraph graph; FinanceStacks owed, paidOff, now, interest, off; Prop house; LabSlider x, k; LabChoice view; Handle month; Name tag, split; Curve pays; Reading first, second;

        public override string Id => "house-loan";
        public override string Title => "Paying off a house";
        public override string Topic => MathsTopic.Finance;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See how every payment on a loan splits into interest and a part that makes the loan smaller. Find the instalment, the balance that is still owed, and the number of payments.";
        public override string[] Method => new[]
        {
            "The Khumalo family borrows money for a house, and pays the same amount at the end of every month. The coloured rows of bricks are paid for. The grey part is still owed.",
            "Press Pay every month, and watch the loan and the house.",
            "Look at Each payment. How much of the first payment is interest?",
            "Find the smallest monthly payment that ends the loan within 20 years, within 15 years, and within 10 years. Record each one."
        };
        public override string Model => "The interest rate stays the same here. On a real home loan it changes with the repo rate, and there are costs for registration and insurance.";
        public override string[] DataSheet => new[] { "`P = (x(1 - (1 + i)^(-n)))/i`", "It holds when the first payment is one period after the loan.", "Balance after `k` payments: `P(1 + i)^k - (x((1 + i)^k - 1))/i`" };

        protected override void Build()
        {
            home = 50000 * Random.Next(14, 25); homeRate = (10 + 0.25 * Random.Next(0, 9)) / 100; loan = home; rate = homeRate;
            graph = new FinanceGraph(Scene); graph.LastUnit = "years"; graph.Time(Years, 5, 0, "", 5 * (14 / End - 1));
            owed = new FinanceStacks(Scene, Pale); paidOff = new FinanceStacks(Scene, "D9DEE6", 0.5); now = new FinanceStacks(Scene, Blue); off = new FinanceStacks(Scene, Blue); interest = new FinanceStacks(Scene, Red);
            house = Scene.Add("FinanceHouse", HouseAt - 7, 0, -0.9); house.Scale = 0.62;
            pays = graph.Plane.Curve("1E3A8A", u => u > graph.X(0) + 1e-9 && u < graph.X(Years) ? graph.Y(X) : double.NaN); pays.Dashed = true;
            tag = graph.Plane.Name("", 0, 0, 60, "1D4ED8"); split = graph.Plane.Name("", 0, 0, 60, "B91C1C"); tag.Pixels = split.Pixels = 14;
            double low = Math.Floor(home * homeRate / 12 * 0.93 / 100) * 100;
            x = Slider("x", "`x`, the payment every month", low, Math.Ceiling(home * 0.0152 / 100) * 100, 50, Math.Ceiling(Instalment(home, homeRate / 12, 264) / 100) * 100, "", () => { exactX = -1; Fit(); Hint(); }); x.Format = _ => R(X); x.Visible = () => !free;
            k = Slider("k", "Payments made", 0, Most, 1, 0, "", () => { playing = false; shown = k.Value; }); k.Format = v => $"{Num(Math.Min(v, Last))} ({Num(Math.Min(v, Last) / 12, 1)} years)";
            view = Choice("view", "Look at", new[] { "The loan", "Each payment" }, Fit);
            Button("play", "Pay every month", () => { playing = true; shown = 0; }).Visible = () => !free;
            Button("back", "Back to the Khumalo family", Task, true).Visible = () => free;
            month = graph.Plane.Grip("month", "month", 1, 0, (u, y) => k.Set(Math.Round(graph.Time(u) * 12)), 0, Green);
            Read("", () => hide ? "?" : view.Index == 0 ? Rand(Owed(K)) : Rand(Interest(Next))); Read("", () => hide ? "?" : view.Index == 0 ? Rand(Paid(K)) : Rand(Pay(Next) - Interest(Next))); first = Readings[0]; second = Readings[1]; Name2();
            Formula = () => hide ? "`P = (x(1 - (1 + i)^(-n)))/i`" : view.Index == 1 ? $"interest `= {Ink(InkI, Rate(rate))}/12 * {Num(Owed(Next - 1), 0)} = {R(Interest(Next))}`"
                : double.IsInfinity(Exactly) ? "The loan is never paid off" : $"`{Num(loan)} = ({Ink(InkX, Amount(X))}(1 - (1 + {Ink(InkI, Rate(rate) + "/12")})^(-{Ink(InkN, Num(Exactly, 2))})))/({Ink(InkI, Rate(rate) + "/12")})`";
            Table.Columns = new[] { new Column("Paid off within", "years", 0), new Column("Payment each month", "R", 0), new Column("Number of payments", "", 0), new Column("Interest in all", "R", 0) };
            Task(); Ask();
        }

        double X => exactX > 0 ? exactX : x.Value; double Per => rate / 12;
        /// <summary>How many payments the loan needs: 233,4 means 233 full ones and a smaller last one.</summary>
        double Exactly => Payments(loan, Per, X); int Last => Count(loan, Per, X); int K => (int)Math.Floor(Math.Min(shown, Last) + 1e-9); int Next => Math.Max(1, Math.Min(Last, K + 1));
        static int Count(double p, double i, double pay) { double n = Payments(p, i, pay); return n > 9999 ? 9999 : (int)Math.Ceiling(n - 1e-7); }
        double Owed(int k) => k >= Last ? 0 : Math.Max(0, Balance(loan, Per, X, k)); double Interest(int k) => Owed(k - 1) * Per; double Pay(int k) => k == Last ? Owed(k - 1) * (1 + Per) : k > Last ? 0 : X; double Paid(int k) => k < Last ? k * X : (Last - 1) * X + Pay(Last);

        void Name2() { first.Name = view.Index == 0 ? "Still owed" : "Interest in the next payment"; second.Name = view.Index == 0 ? "Paid so far" : "Off the loan"; }
        void Fit() { double v = view.Index == 0 ? loan * 1.22 : X * 1.3, size = Math.Pow(10, Math.Floor(Math.Log10(v))) / 2; graph.Money(Math.Ceiling(v / size) * size); Name2(); }
        void Task() { free = hide = false; loan = home; rate = homeRate; exactX = -1; view.Index = 0; shown = k.Value = 0; playing = false; Fit(); Hint(); if (kept.Count == 0) Message = $"The loan is {R(home)} at {Percent(homeRate)} p.a., compounded monthly. Press Pay every month, and see how long {R(X)} a month takes."; }

        void Hint()
        {
            if (free) return; int g = Goals.FirstOrDefault(y => Last <= 12 * y && Count(loan, Per, X - 50) > 12 * y);
            Message = double.IsInfinity(Exactly) ? $"The interest of the first month is {R(loan * Per)}. This payment is smaller, so the loan grows!" : g > 0 && !kept.Contains(g) ? $"This is the smallest payment, in steps of R50, that ends the loan within {g} years. Record it."
                : $"{R(X)} a month ends the loan after {Num(Math.Floor(Last / 12.0))} years and {Last % 12} months." + (kept.Count < 3 ? $" Find the smallest payment for {string.Join(", ", Goals.Where(y => !kept.Contains(y)))} years." : "");
        }

        protected override void Tick(double dt)
        {
            graph.Look(-9, 8, 70, hide || view.Index == 0 && !double.IsInfinity(Exactly) && !hide ? 100 : 66); if (playing) { shown = Math.Min(Math.Min(Last, Most), shown + dt * 42); k.Value = Math.Floor(shown); if (shown >= Math.Min(Last, Most)) { playing = false; if (!free) Hint(); } }
            bool one = view.Index == 1; owed.Clear(); paidOff.Clear(); now.Clear(); interest.Clear(); off.Clear(); int here = Math.Min(K, Most - 1) / 12;
            for (int y = 0; y < Years; y++)
            {
                double a = graph.X(y) - 7 + 0.03, b = graph.X(y + 1) - 7 - 0.03; int m = 12 * y; if (m >= Last) continue;
                if (one) { double i = graph.Y(Interest(m + 1)), all = graph.Y(Pay(m + 1)), z = y == here ? -0.85 : -0.65; off.Block(a, b, 0, Math.Max(0, all - i), z, -0.2); interest.Block(a, b, Math.Max(0, all - i), Math.Min(all, graph.High), z, -0.2); }
                else { double v = Math.Min(graph.High, graph.Y(Owed(m))); (y == here && K < Last ? now : m < K ? paidOff : owed).Block(a, b, 0, y == here ? Math.Min(graph.High, graph.Y(Owed(K))) : v, -0.65, -0.2); }
            }
            owed.Draw(); paidOff.Draw(); now.Draw(); off.Draw(); interest.Draw(); pays.Visible = one;
            double part = 1 - Owed(K) / loan; for (int r = 1; r <= 8; r++) house["Row" + r].Colour = part * 9 >= r - 1e-6 ? null : "D3D8DF"; house["Roof"].Colour = part >= 1 - 1e-9 ? null : "BFC6CF"; house["Openings"].Colour = part * 9 >= 6 ? null : "E6EAEF";
            graph.Front(month, Math.Min(K, Most) / 12.0, 1.0); month.Visible = !playing;
            double at = Math.Min(Years, K / 12.0); tag.Visible = !hide; if (!one) { tag.Text = K >= Last ? "paid off" : R(Owed(K)); tag.To(graph.X(at), Math.Min(graph.High - 0.4, graph.Y(Owed(K)))); split.Visible = false; }
            else { double i = graph.Y(Interest(Next)), all = graph.Y(Pay(Next)); split.Visible = !hide; split.Text = $"{R(Interest(Next))} interest"; split.To(graph.X(here + 0.5), all); split.Side = 80; tag.Text = $"{R(Pay(Next) - Interest(Next))} off the loan"; tag.To(graph.X(Math.Min(20, Math.Max(5, here + 0.5))), Math.Max(0.4, (all - i) / 2)); }
            tag.Middle = one;
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the Khumalo family first."; return null; }
            foreach (int y in Goals) if (Last <= 12 * y && Count(loan, Per, X - 50) > 12 * y)
                {
                    if (!kept.Add(y)) { Message = $"You recorded {y} years already."; return null; }
                    Message = kept.Count < 3 ? "Recorded. Now find the payment for another time." : "Three are done. Compare the interest in all, and answer the questions."; return new Cell[] { (double)y, X, (double)Last, Paid(Last) - loan };
                }
            Message = Last > 240 ? "This takes more than 20 years. Pay more every month." : "Find the smallest payment that is enough for 20, 15 or 10 years. Try R50 less."; return null;
        }

        // ---- the questions
        Action Look(string say, double amount, double yearly, double pay, int made, int show, bool hidden = true) => () =>
        { free = true; hide = hidden; loan = amount; rate = yearly; exactX = pay; view.Index = show; shown = k.Value = Math.Min(made, Most); playing = false; Fit(); Message = say; };

        void Ask()
        {
            string who = new[] { "Refilwe", "Mr Pillay", "Anele", "Mrs Jacobs", "Tumelo" }[Random.Next(5)];
            double p1 = 10000 * Random.Next(55, 160), r1 = Math.Round((9.5 + 0.25 * Random.Next(0, 13)) / 100, 4); int y1 = new[] { 15, 18, 20, 24, 25 }[Random.Next(5)], n1 = 12 * y1; double x1 = Instalment(p1, r1 / 12, n1);
            Questions.Add(new Question
            {
                Concept = "The monthly instalment", Marks = 3, Level = 2, Ask = $"{who} gets a home loan of {R(p1)} at {Percent(r1)} p.a., compounded monthly. It must be paid off in {y1} years with equal monthly instalments. The first one is paid one month after the loan. Calculate the instalment.",
                Reply = Reply.Money(x1),
                Slips = { new Slip { Code = "used-future-value", Typed = () => Rand(p1 * r1 / 12 / (Math.Pow(1 + r1 / 12, n1) - 1)), Help = "That is a deposit for savings. The loan is received at the start, so use the present value formula." }, new Slip { Code = "n-in-years", Typed = () => Rand(Instalment(p1, r1 / 12, y1)), Help = "Count the monthly payments, not the years." }, new Slip { Code = "no-interest", Typed = () => Rand(p1 / n1), Help = "That is without interest." } },
                Working = () => new[] { "`P = (x(1 - (1 + i)^(-n)))/i`", $"`{Num(p1)} = (x(1 - (1 + {Rate(r1)}/12)^(-{n1})))/({Rate(r1)}/12)`", $"`x = ({Num(p1)} * {Rate(r1)}/12)/(1 - (1 + {Rate(r1)}/12)^(-{n1}))`", $"`x = {Rand(x1)}`" },
                Show = Look($"The loan must be R0 after {n1} equal payments.", p1, r1, x1, 0, 0), Prove = Look($"With this instalment, nothing is owed after {n1} payments.", p1, r1, x1, n1, 0, false)
            });
            Questions.Add(new Question
            {
                Concept = "Interest in the first payment", Marks = 2, Level = 2, Ask = $"Look at the loan of question 1. How much of the first instalment is interest?",
                Reply = Reply.Money(p1 * r1 / 12),
                Slips = { new Slip { Code = "interest-of-a-year", Typed = () => Rand(p1 * r1), Help = "That is the interest of a whole year. How much is it for one month?" }, new Slip { Code = "part-off-loan", Typed = () => Rand(x1 - p1 * r1 / 12), Help = "That is the part that makes the loan smaller." } },
                Working = () => new[] { "In the first month the whole loan is owed.", $"`{Rand(p1)} * {Rate(r1)}/12 = {Rand(p1 * r1 / 12)}`" },
                Show = Look("Look at the first column. The red part is interest on everything that is owed.", p1, r1, x1, 0, 1), Prove = Look("Read the interest in the next payment.", p1, r1, x1, 0, 1, false)
            });

            double p2, r2, x2, last; int n2; do { p2 = 10000 * Random.Next(45, 130); r2 = Math.Round((9 + 0.3 * Random.Next(1, 14)) / 100, 4); x2 = Math.Ceiling(Instalment(p2, r2 / 12, Random.Next(130, 270)) / 500) * 500; n2 = Count(p2, r2 / 12, x2); last = Balance(p2, r2 / 12, x2, n2 - 1) * (1 + r2 / 12); }
            while (n2 < 110 || n2 > 285 || last < 0.12 * x2 || last > 0.88 * x2); double exact2 = Payments(p2, r2 / 12, x2); int k2 = 12 * Random.Next(3, 8); double b2 = Balance(p2, r2 / 12, x2, k2); string other = who == "Anele" ? "Tumelo" : "Anele"; Question count;
            Questions.Add(new Question
            {
                Concept = "The balance that is still owed", Marks = 3, Level = 3, Ask = $"{other} borrows {R(p2)} at {Percent(r2)} p.a., compounded monthly, and pays {R(x2)} at the end of every month. How much does {other} still owe after {k2 / 12} years, right after payment {k2}?",
                Reply = Reply.Money(b2),
                Slips = { new Slip { Code = "only-took-payments-off", Typed = () => Rand(p2 - x2 * k2 > 0 ? p2 - x2 * k2 : x2 * k2), Help = "A large part of each payment is interest, so the loan falls more slowly." }, new Slip { Code = "loan-without-interest", Typed = () => Rand(Math.Abs(p2 - FinanceSums.Future(x2, r2 / 12, k2))), Help = $"The loan also grows with interest for {k2} months: use `P(1 + i)^k`." }, new Slip { Code = "loan-paid-part", Typed = () => Rand(p2 - b2), Help = "That is the part of the loan that is paid off. How much is still owed?" } },
                Working = () => new[] { "Balance `= P(1 + i)^k - (x((1 + i)^k - 1))/i`", $"`= {Num(p2)}(1 + {Rate(r2)}/12)^{k2} - ({Num(x2)}((1 + {Rate(r2)}/12)^{k2} - 1))/({Rate(r2)}/12)`", $"`= {Rand(b2)}`" },
                Show = Look($"The dark column is the loan after {k2} payments.", p2, r2, x2, k2, 0), Prove = Look("Read what is still owed.", p2, r2, x2, k2, 0, false)
            });
            Questions.Add(count = new Question
            {
                Concept = "The number of payments", Marks = 4, Level = 3, Unit = "payments", Ask = $"Look at the loan of question 3. How many payments does {other} make until the loan is paid off? The last payment is smaller than the others. Count it too.",
                Reply = Reply.Rounded(n2, 0),
                Slips = { new Slip { Code = "rounded-down", Typed = () => $"{n2 - 1}", Help = "After that many payments, a small part is still owed. One more payment is needed." }, new Slip { Code = "no-interest", Typed = () => $"{Math.Ceiling(p2 / x2)}", Help = "That is without interest." } },
                Working = () => new[] { $"`{Num(p2)} = ({Num(x2)}(1 - (1 + {Rate(r2)}/12)^(-n)))/({Rate(r2)}/12)`", $"`(1 + {Rate(r2)}/12)^(-n) = 1 - ({Num(p2)} * {Rate(r2)}/12)/{Num(x2)} = {Num(1 - p2 * r2 / 12 / x2, 4)}...`", $"`-n = (log {Num(1 - p2 * r2 / 12 / x2, 4)}...)/(log(1 + {Rate(r2)}/12))`", $"`n = {Num(exact2, 2)}`", $"So {n2} payments: {n2 - 1} full ones and a smaller one." },
                Show = Look("The columns end where the loan is paid off. Between which years is that?", p2, r2, x2, 0, 0), Prove = Look($"After {n2} payments, all of the house is paid for.", p2, r2, x2, n2, 0, false)
            });
            double Final(int n) => Balance(p2, r2 / 12, x2, n - 1) * (1 + r2 / 12);
            Questions.Add(new Question
            {
                Concept = "The last payment", Marks = 3, Level = 4, Ask = $"Calculate the value of the last payment on the loan of question 3.",
                Reply = Reply.Money(last), Follow = () => count.Closed && count.Got == 0 && !double.IsNaN(count.TypedValue) && count.TypedValue > 1 && count.TypedValue < 600 && Final((int)Math.Round(count.TypedValue)) > 0 ? Reply.Money(Final((int)Math.Round(count.TypedValue))) : null,
                Slips = { new Slip { Code = "forgot-last-month", Typed = () => Rand(last / (1 + r2 / 12)), Help = "That is what is owed one month before. It still earns interest for the last month." }, new Slip { Code = "part-of-a-payment", Typed = () => Rand((exact2 - (n2 - 1)) * x2), Help = $"The decimal part of `n` does not give the last payment. Find the balance after {n2 - 1} payments first." } },
                Working = () => new[] { $"After {n2 - 1} payments: `{Num(p2)}(1 + {Rate(r2)}/12)^{n2 - 1} - ({Num(x2)}((1 + {Rate(r2)}/12)^{n2 - 1} - 1))/({Rate(r2)}/12) = {Rand(last / (1 + r2 / 12))}`", $"One month later: `{Rand(last / (1 + r2 / 12))}(1 + {Rate(r2)}/12)`", $"`= {Rand(last)}`" },
                Show = Look("One payment is left. What is owed now, and what is it worth a month later?", p2, r2, x2, n2 - 1, 0), Prove = Look("This is owed one month before the end. With one month of interest, it is the last payment.", p2, r2, x2, n2 - 1, 0, false)
            });
            double small = Math.Floor(home * homeRate / 12 * 0.94 / 100) * 100;
            Questions.Add(new Question
            {
                Concept = "A payment that is too small", Marks = 1, Level = 2, Ask = $"The Khumalo family's interest is {R(home * homeRate / 12)} for the first month. What happens if they pay only {R(small)} a month?",
                Options = new[] { "The loan grows every month", "The loan ends, but it takes very long", "The loan stays the same", "The bank lowers the interest" },
                Why = "The payment does not cover the interest. The part that is not paid is added to the loan, and it gets interest too.",
                Slips = { new Slip { Option = 1, Code = "every-payment-helps", Help = "What is left for the loan after the interest is paid?" } },
                Show = Look("Compare the interest of the first month with the payment.", home, homeRate, Instalment(home, homeRate / 12, 300), 0, 1, false), Prove = Look("With this payment, the columns get higher.", home, homeRate, small, 120, 0, false)
            });
        }
    }
}
