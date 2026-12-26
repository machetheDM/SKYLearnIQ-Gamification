using System;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// A loan whose first payment comes late, and that later misses some payments. The columns are what the farmer owes at the end of every
    /// month: they grow in the months without a payment. The loan can still end on time with a larger payment, or later with the old one.
    /// </summary>
    public class PumpLoan : MathsProblem
    {
        const string InkX = "4ADE9C", InkI = "FBBF24", InkP = "7DB4FF", InkN = "F87171", Blue = "2563EB", PaleBlue = "A9C4F2", Orange = "EA7A17", PaleOrange = "F8D3AE", Green = "16A34A"; const double LastX = 10.2; const int Every = 6;
        int start, years, k, missed, full; double loan, rate, pays;                       // start: the month of the first payment; k: the last month before the hail; full: the full payments after it
        double I => rate / 12; int Term => 12 * years; int N => Term - start + 1; int Back => k + missed; double Late => Compound(loan, I, start - 1); double Least => Instalment(Late, I, N);
        double Owes => Balance(Late, I, pays, k - start + 1); double Grown => Compound(Owes, I, missed); double Fresh => Instalment(Grown, I, Term - Back); double Lasts => Payments(Grown, I, pays); double Final => Balance(Grown, I, pays, full) * (1 + I);
        FinanceGraph graph; FinanceStacks owed, later, wait, waitLater, green; Prop pump; LabChoice view; LabSlider month; Handle grip; Name nameLoan, nameFirst, nameMissed, nameEnd, tag; Question count, least, owes, grown, fresh, final;

        public override string Id => "exam-finance-late-start";
        public override string Title => "The loan that starts late";
        public override string Topic => MathsTopic.Finance;
        public override string Aim => "A farmer makes the first payment on a loan some months late, and later misses more payments. Find the payments, what is still owed, and the last payment.";
        public override string[] Problem => new[]
        {
            $"Ms Adams grows grapes near Upington. She borrows {R(loan)} to buy solar pumps. The interest is {Percent(rate)} p.a., compounded monthly.",
            $"She has no money before the harvest. So the bank agrees that she makes the first payment {start} months after she gets the loan. But the bank adds interest from the first month.",
            $"After the first payment, she makes the same payment every month. The loan must be paid off {years} years after she gets it, with the last payment on that day."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P1, question 7", "NSC November 2022 P1, question 6" };
        public override string Model => "The interest rate stays the same here. In real life, a bank asks a fee for missed payments, and you must agree with the bank before you miss one.";
        public override string[] DataSheet => new[] { "`A = P(1 + i)^n`", "`F = (x((1 + i)^n - 1))/i`", "`P = (x(1 - (1 + i)^(-n)))/i`" };

        static double Part(double v) => v - Math.Floor(v);

        /// <summary>The rounded amounts of the working also give the rounded answer.</summary>
        static bool Tidy(double a, double b) => Math.Abs(Cents(a) - Cents(b) - Cents(a - b)) < 0.001;

        protected override void Build()
        {
            do
            {
                loan = 5000 * Random.Next(48, 91); rate = Math.Round((9.6 + 0.3 * Random.Next(0, 12)) / 100, 4); start = Random.Next(5, 10); years = Random.Next(6, 9); k = 12 * Random.Next(3, years - 2); missed = Random.Next(3, 6);
                pays = 100 * (Math.Ceiling(Least / 100) + Random.Next(1, 4)); full = (int)Math.Floor(Lasts);
            }
            while (Part(Lasts) < 0.15 || Part(Lasts) > 0.85 || Back + full + 1 <= Term || (Back + full + 1) % Every == 0 || Fresh < pays * 1.02 || !Tidy(Compound(loan, I, k), FinanceSums.Future(pays, I, k - start + 1)));

            graph = new FinanceGraph(Scene); graph.LastUnit = "years"; graph.Time(years + 1, 1, 0, "", (years + 1) * (14 / LastX - 1)); graph.Money(Late * 1.22);
            later = Stacks(PaleBlue); owed = Stacks(Blue); waitLater = Stacks(PaleOrange); wait = Stacks(Orange); green = Stacks(Green); pump = Scene.Add("FinancePump", 5.5, 0, -1.1); pump.Scale = 0.95;
            nameLoan = Name("1D4ED8", $"the loan {R(loan)}"); nameFirst = Name("166534", "first payment"); nameMissed = Name("9A3412", $"{missed} payments missed"); nameEnd = Name("334155", "end of the plan"); tag = Name("1E3A8A");
            view = Choice("view", "Look at", new[] { "The bank's plan", $"She pays {R(pays)}", "Hail: a new payment", $"Hail: {R(pays)} again" });
            month = Slider("month", "Months after the loan", 0, 12 * (years + 1), 1, 0, ""); month.Format = v => Num(v);
            grip = graph.Plane.Grip("month", "month", 1, 0, (u, y) => month.Set(Math.Round(12 * graph.Time(u))), 0, "047857"); Ask();
            Read("She owes", () => Known ? Rand(Owed(M)) : "?"); Read("Payment this month", () => M < start || Missing(M) ? "none" : !Known && (view.Index == 0 || view.Index > 1 && M > Back) ? "?" : Rand(Paid(M)));
            Formula = () =>
            {
                string i = Ink(InkI, Rate(rate) + "/12"); if (!Known || M == 0) return "`\"owed\" = \"before\" + \"interest\" - \"payment\"`"; if (Owed(M) < 0.005) return "Nothing is owed any more";
                if (M < start) return $"`{Ink(InkP, Num(loan))}(1 + {i})^{Ink(InkN, $"{M}")}`"; if (Hail && M > k && M <= Back) return $"`{Ink(InkP, Fixed(Owes, 2))}(1 + {i})^{Ink(InkN, $"{M - k}")}`";
                return Hail && M > Back ? Two(Grown, M - Back, Pay(M), M - Back, i) : Two(loan, M, Pay(M), M - start + 1, i);
            };
            Message = "The columns show what she owes at the end of every month. In the orange months she pays nothing. Move the slider. What happens to the loan before the first payment?";
        }
        static string Two(double p, int all, double x, int n, string i) => $"`{Ink(InkP, Amount(p))}(1 + {i})^{Ink(InkN, $"{all}")} - ({Ink(InkX, Amount(x))}((1 + {i})^{Ink(InkN, $"{n}")} - 1))/({i})`";
        FinanceStacks Stacks(string colour) => new FinanceStacks(Scene, colour);
        Name Name(string colour, string text = "") { var s = graph.Plane.Name(text, 0, 0, 60, colour); s.Pixels = 14; return s; }

        int M => (int)Math.Round(month.Value); bool Hail => view.Index > 1; bool Missing(int m) => Hail && m > k && m <= Back;
        /// <summary>The payment of the plan in the view, in month m.</summary>
        double Pay(int m) => view.Index == 0 ? Least : view.Index == 2 && m > Back ? Fresh : pays;
        /// <summary>What she owes at the end of month m, after the payment.</summary>
        double Owed(int m)
        {
            double b = m < start ? Compound(loan, I, m) : !Hail || m <= k ? Balance(Late, I, Pay(m), m - start + 1) : m <= Back ? Compound(Owes, I, m - k) : Balance(Grown, I, Pay(m), m - Back); return b < 0.005 ? 0 : b;
        }
        double Paid(int m) => m < start || Missing(m) ? 0 : Math.Min(Pay(m), Owed(m - 1) * (1 + I));
        /// <summary>An amount shows only when the question that asks for it is closed.</summary>
        bool Known => M == 0 || (view.Index == 0 || M < start ? least.Closed : !Hail || M <= k ? owes.Closed : M <= Back ? grown.Closed : view.Index == 2 ? fresh.Closed : final.Closed);
        /// <summary>The scene shows only some columns at the end of the longest plan, until the learner has the last payment.</summary>
        int Jump => view.Index == 3 && !final.Closed ? Every : 1;

        protected override void Pose(double dt)
        {
            graph.Look(-9, 8, 70, 100); foreach (var s in new[] { owed, later, wait, waitLater, green }) s.Clear(); int last = 12 * (years + 1), jump = Jump; if (M > Back && M % jump != 0) month.Value = Math.Round(month.Value / jump) * jump;
            double wide = LastX / last;
            for (int m = 0; m <= last; m++)
            {
                if (m > Back && m % jump != 0) continue; double u = m * wide - 7, w = wide * (m > Back && jump > 1 ? 1.5 : 0.42), h = graph.Y(Owed(m)); bool done = m <= M, none = m > 0 && m < start || Missing(m);
                (none ? done ? wait : waitLater : done ? owed : later).Block(u - w, u + w, 0, h, -0.65, -0.3); if (done && m >= start && !none) green.Block(u - w, u + w, h, h + graph.Y(Paid(m)), -0.65, -0.3);
            }
            foreach (var s in new[] { owed, later, wait, waitLater, green }) s.Draw(); graph.Front(grip, M / 12.0, 1.0); pump["Grapes"].Visible = M >= start && !Missing(M); pump["Water"].Visible = M > 0;
            nameLoan.To(0.1, graph.Y(loan)); nameLoan.Side = 80; nameLoan.Visible = M < start; nameFirst.To(start * wide, graph.Y(Late)); nameFirst.Side = 60; nameMissed.Visible = Hail; nameMissed.To((k + missed * 0.5) * wide, graph.Y(Owed(Back))); nameMissed.Side = 70; nameEnd.To(Term * wide, graph.Y(view.Index == 3 ? Owed(Term) : 0) + 0.3); nameEnd.Side = 80;
            tag.Visible = M >= start && Known; tag.Text = Owed(M) < 0.005 ? "paid off" : R(Owed(M)); tag.To(M * wide, graph.Y(Owed(M) + Paid(M))); tag.Side = 50;
        }

        Action Look(string say, int which, int at = 0) => () => { view.Index = which; month.Value = at; Message = say; };
        static bool Wrong(Question q) => q.Missed && !double.IsNaN(q.TypedValue) && q.TypedValue > 0;
        /// <summary>What she owes when she can pay again, as the learner found it.</summary>
        double Own => Wrong(grown) ? grown.TypedValue : Wrong(owes) ? Compound(owes.TypedValue, I, missed) : double.NaN;

        void Ask()
        {
            string i = $"{Rate(rate)}/12"; int paid = k - start + 1, rest = Term - Back; double before = Balance(Grown, I, pays, full), lasts = Lasts, inside = 1 - Grown * I / pays;
            Questions.Add(count = new Question
            {
                Number = "1.1", Concept = "The number of payments", Marks = 2, Level = 1, Unit = "payments", Ask = $"How many payments does the bank's plan have, from the first payment to the last one?", Reply = Reply.Exact($"{N}"),
                Slips = { new Slip { Code = "one-too-few", Typed = () => $"{N - 1}", Help = $"She pays in month {start} and in month {Term}, and in every month between them. Count the first one too." }, new Slip { Code = "all-the-months", Typed = () => $"{Term}", Help = $"In the first months, she pays nothing. In which month is the first payment?" }, new Slip { Code = "one-too-many", Typed = () => $"{N + 1}", Help = $"In how many months does she pay nothing? The first payment is in month {start}." } },
                Working = () => new[] { $"The payments are in months {start} to {Term}. There is no payment in the first {start - 1} months.", $"`{Term} - {start - 1} = {N}` payments" },
                Show = Look("In the orange months, there is no payment. Move the slider to the first payment. Which month is that?", 0), Prove = Look($"After payment {N}, in month {Term}, the loan is paid off.", 0, Term)
            });
            Questions.Add(least = new Question
            {
                Number = "1.2", Concept = "A loan with a late first payment", Marks = 5, Level = 3, Ask = "Calculate the monthly payment in the bank's plan.", Reply = Reply.Money(Least),
                Follow = () => Wrong(count) && count.TypedValue < 999 ? Reply.Money(Instalment(Late, I, Math.Round(count.TypedValue))) : null,
                Slips =
                {
                    new Slip { Code = "loan-did-not-grow", Typed = () => Rand(Instalment(loan, I, N)), Help = "What does she owe one month before the first payment? The bank adds interest from the first month." },
                    new Slip { Code = "one-month-too-many", Typed = () => Rand(Instalment(Compound(loan, I, start), I, N)), Help = "The formula for `P` gives the loan one month before the first payment. For how many months does the loan grow until that date?" },
                    new Slip { Code = "no-late-start", Typed = () => Rand(Instalment(loan, I, Term)), Help = $"That is the payment if she begins after one month. She makes the first payment only after {start} months." }
                },
                Working = () => new[] { $"One month before the first payment, she owes `{Num(loan)}(1 + {i})^{start - 1}`", $"`= {Rand(Late)}`", $"`{Num(loan)}(1 + {i})^{start - 1} = (x(1 - (1 + {i})^(-{N})))/({i})`", $"`x = {Rand(Least)}`" },
                Show = Look("The formula for `P` works from one month before the first payment. Find that date in the scene. How much bigger is the loan then?", 0, start), Prove = Look($"With this payment, the loan is paid off after exactly {years} years.", 0, Term)
            });
            Questions.Add(owes = new Question
            {
                Number = "1.3", Concept = "The balance of a loan that started late", Marks = 4, Level = 3, Ask = $"Ms Adams decides to pay a little more than the bank asks: {R(pays)} every month, from the first payment on. How much does she still owe {k / 12} years after she got the loan, right after the payment of that day?", Reply = Reply.Money(Owes),
                Slips =
                {
                    new Slip { Code = "payments-from-the-start", Typed = () => Rand(Balance(loan, I, pays, k)), Help = $"That is right if she paid in every month. How many payments did she make in the {k} months?" },
                    new Slip { Code = "one-payment-too-few", Typed = () => Rand(Compound(loan, I, k) - FinanceSums.Future(pays, I, paid - 1)), Help = $"She paid in month {start} and in month {k}, and in every month between them. Count the first one too." },
                    new Slip { Code = "loan-did-not-grow", Typed = () => Rand(Balance(loan, I, pays, paid)), Help = $"The loan grows for all {k} months, and not only from the first payment." }
                },
                Working = () => new[] { $"She made `{k} - {start - 1} = {paid}` payments.", $"The loan after {k} months, without payments: `{Num(loan)}(1 + {i})^{k}`", $"The payments after {k} months: `({Num(pays)}((1 + {i})^{paid} - 1))/({i})`", $"She owes `{Rand(Compound(loan, I, k))} - {Rand(FinanceSums.Future(pays, I, paid))} = {Rand(Owes)}`" },
                Show = Look($"This is month {k}. The green tops are the payments. Carry the loan and all the payments to this date.", 1, k), Prove = Look("Read what she still owes.", 1, k)
            });
            Questions.Add(grown = new Question
            {
                Number = "1.4", Concept = "Missed payments", Marks = 2, Level = 2, Ask = $"After that payment, hail damages the vines, and she can't make the next {missed} payments. How much does she owe at the end of the last month without a payment?", Reply = Reply.Money(Grown),
                Follow = () => Wrong(owes) ? Reply.Money(Compound(owes.TypedValue, I, missed)) : null,
                Slips = { new Slip { Code = "added-the-payments", Typed = () => Rand(Owes + missed * pays), Help = "She doesn't pay, so the payments are not taken off. But they are not added either. What does the bank add?" }, new Slip { Code = "simple-interest", Typed = () => Rand(Simple(Owes, I, missed)), Help = "The interest is compounded every month." }, new Slip { Code = "one-month-too-many", Typed = () => Rand(Compound(Owes, I, missed + 1)), Help = $"Count the months from the last payment to the end of the last month without a payment." } },
                Working = () => new[] { $"`{Fixed(Owes, 2)}(1 + {i})^{missed}`", $"`= {Rand(Grown)}`" },
                Show = Look("The columns are orange again. What does the bank add in each of these months?", 2, k), Prove = Look("Without payments, the loan grows with interest.", 2, Back)
            });
            Questions.Add(fresh = new Question
            {
                Number = "1.5", Concept = "A new payment, to end on time", Marks = 3, Level = 3, Ask = $"She wants to have the loan paid off on the same date as in the bank's plan. What must the new payment be, from the next month on?", Reply = Reply.Money(Fresh),
                Follow = () => Own > 0 ? Reply.Money(Instalment(Own, I, rest)) : null,
                Slips = { new Slip { Code = "forgot-the-missed-months", Typed = () => Rand(Instalment(Grown, I, Term - k)), Help = $"She missed {missed} payments. How many payments are left until the end of the plan?" }, new Slip { Code = "balance-before-the-hail", Typed = () => Rand(Instalment(Owes, I, rest)), Help = "She now owes more than before the hail. Use your answer to 1.4." }, new Slip { Code = "used-future-value", Typed = () => Rand(Grown * I / (Math.Pow(1 + I, rest) - 1)), Help = "The amount is owed at the start of these payments. Use the formula for `P`." } },
                Working = () => new[] { $"`{Term} - {Back} = {rest}` payments are left.", $"`{Fixed(Grown, 2)} = (x(1 - (1 + {i})^(-{rest})))/({i})`", $"`x = {Rand(Fresh)}`" },
                Show = Look($"The next payment is one month after the last orange column. How many months are there from now to the end of the {years} years?", 2, Back), Prove = Look("With the new payment, the loan ends on the date of the bank's plan.", 2, Term)
            });
            Questions.Add(final = new Question
            {
                Number = "1.6", Concept = "The last payment", Marks = 4, Level = 4, Ask = $"The new payment is too much for her. The bank allows her to go on with {R(pays)} every month after the {missed} months, until the loan is paid off. The last payment is smaller than the others. How much is the last payment?", Reply = Reply.Money(Final),
                Follow = () => { if (!(Own > 0)) return null; double n = Math.Floor(Payments(Own, I, pays)); return n >= 0 && n < 999 ? Reply.Money(Balance(Own, I, pays, n) * (1 + I)) : null; },
                Slips =
                {
                    new Slip { Code = "forgot-the-last-interest", Typed = () => Rand(before), Help = "That is what she owes right after the last full payment. It gets interest for one more month." }, new Slip { Code = "part-of-a-payment", Typed = () => Rand(Part(lasts) * pays), Help = "The decimal part of `n` is not the part of a payment that is left. Find the balance after the last full payment." },
                    new Slip { Code = "gave-the-missing-part", Typed = () => Rand(pays - Final), Help = $"That is how much less than {R(pays)} the last payment is." }
                },
                Working = () => new[] { $"`{Fixed(Grown, 2)} = ({Num(pays)}(1 - (1 + {i})^(-n)))/({i})`", $"`n = -(log {Num(inside, 5)}...)/(log(1 + {i})) = {Num(lasts, 2)}`, so there are {full} full payments.", $"After them: `{Fixed(Grown, 2)}(1 + {i})^{full} - ({Num(pays)}((1 + {i})^{full} - 1))/({i}) = {Rand(before)}`", $"One month later: `{Fixed(before, 2)}(1 + {i}) = {Rand(Final)}`" },
                Show = Look($"With the old payment, the loan goes on after {years} years. Here you see a column for every {Every} months. How many full payments can she make?", 3, Back), Prove = Look("The last payment pays off all that is left.", 3, Back + full + 1)
            });
        }
    }
}
