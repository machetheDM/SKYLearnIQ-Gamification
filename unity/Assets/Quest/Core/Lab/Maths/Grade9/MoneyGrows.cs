using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// The same amount in two accounts at the same rate. Account A pays simple interest and account B compound interest. The learner works out the interest of each year
    /// and pays it in. Blue coins are the start amount, gold coins are interest on it, and red coins are interest on interest.
    /// </summary>
    public class MoneyGrows : MathsActivity
    {
        int p, rate, year; bool guest; double shown; FinanceGraph graph; FinanceStacks start, interest, more; LabSlider payA, payB; Name nameA, nameB;
        int p1, r1, n1, p2, r2, half, p3, r3, n3, p4, r4, n4, cash, dep, months, each;

        public override string Id => "money-grows";
        public override string Title => "Interest on interest";
        public override string Topic => Grade9Maths.Numbers;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Work out simple and compound interest year by year, and see why compound interest grows faster.";
        public override string[] Method => new[]
        {
            "Two accounts start with the same amount and the same rate. Account A pays SIMPLE interest: every year a part of the START amount. Account B pays COMPOUND interest: every year a part of everything that is in the account.", "Work out the interest of this year for A and for B, on paper or on a calculator. Set both sliders, and record.",
            "Do this for three years. Watch the red coins: they are interest on interest."
        };
        public override string Model => "A savings account never pays 20% a year. The rate is so high here to make the red coins easy to see.";
        public override string[] DataSheet => new[] { "Simple interest: `\"SI\" = P * n * i`", "Compound interest: `A = P(1 + i)^n`", "`P` is the start amount, `n` the number of YEARS, and `i` the rate as a decimal: 8% is `0,08`.", "`A` is the final amount: the start amount and the interest together." };
        double I => rate / 100.0; double AmountB(int k) => p * Math.Pow(1 + I, k); double InterestB(int k) => AmountB(k - 1) * I; double InterestA => p * I;

        protected override void Build()
        {
            Choose(); graph = new FinanceGraph(Scene); graph.Time(3, 1, 0, "years", 1.1); graph.Money(NiceTop(AmountB(3))); start = new FinanceStacks(Scene, "2563EB"); interest = new FinanceStacks(Scene, "F0A818"); more = new FinanceStacks(Scene, "DC2626"); nameA = graph.Plane.Name("A", 0, 0, 90); nameB = graph.Plane.Name("B", 0, 0, 90); nameA.Pixels = nameB.Pixels = 17;
            double step = p * rate / 10000.0; payA = Slider("payA", "Interest for A this year", 0, step * 160, step, 0, "", Changed); payB = Slider("payB", "Interest for B this year", 0, step * 160, step, 0, "", Changed); payA.Format = payB.Format = v => R(v); payA.Visible = payB.Visible = () => !guest && year < 3; Button("back", "Back to my accounts", () => { guest = false; Tell(); }, true).Visible = () => guest;
            Read("Account A", () => guest ? "?" : R(p + year * InterestA)); Read("Account B", () => guest ? "?" : R(AmountB(year))); Formula = () => guest ? "`A = P(1 + i)^n`" : $"Start: {R(p)}, rate: {rate}% a year"; Table.Columns = new[] { new Column("Year", "", 0), new Column("Interest A"), new Column("Interest B"), new Column("Amount A"), new Column("Amount B") }; Tell(); Ask();
        }
        static double NiceTop(double v) { double size = Math.Pow(10, Math.Floor(Math.Log10(v))) / 2; return Math.Ceiling(v * 1.12 / size) * size; }
        void Choose()
        {
            int R9(int lo, int hi) => Random.Next(lo, hi + 1); rate = 20; p = 1000 * R9(2, 8); p1 = 500 * R9(3, 15); r1 = R9(5, 12); n1 = R9(3, 6); do { p2 = 1000 * R9(2, 9); r2 = R9(3, 7) * 2; half = R9(1, 3); } while (p2 == p1); p3 = 1000 * R9(3, 12); r3 = R9(5, 12); n3 = 3; do { p4 = 1000 * R9(2, 8); r4 = R9(5, 12); n4 = R9(3, 6); } while (r4 == n4); do { cash = 500 * R9(8, 24); dep = cash / 10; months = R9(1, 2) * 12; each = (int)Math.Ceiling((cash - dep) * (1 + 0.12 * months / 12) / months / 10) * 10; } while (dep + months * each <= cash || dep == each);
        }

        // ---- the years
        void Changed() { if (!guest) Tell(); }
        void Tell() { Message = year == 3 ? $"After three years, account B has {R(AmountB(3) - p - 3 * InterestA)} more than account A. The red coins are interest on interest. Go to the questions." : $"Year {year + 1}. Account A has {R(p + year * InterestA)} and account B has {R(AmountB(year))}. Set the interest for this year: {rate}% of the right amount."; }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your accounts first."; return null; } if (year == 3) { Tell(); return null; } bool Same(double a, double b) => Math.Abs(a - b) < 0.005; double wantB = InterestB(year + 1);
            if (!Same(payA.Value, InterestA)) { Message = year > 0 && Same(payA.Value, wantB) ? "Account A pays SIMPLE interest. Calculate it on the start amount, in every year." : $"Look at account A again. What is {rate}% of {R(p)}?"; return null; }
            if (!Same(payB.Value, wantB)) { Message = year > 0 && Same(payB.Value, InterestA) ? "That is interest on the START amount only. Account B pays interest on everything that is in it now." : $"Look at account B again. What is {rate}% of {R(AmountB(year))}?"; return null; }
            year++; var row = new Cell[] { year, R(InterestA), R(wantB), R(p + year * InterestA), R(AmountB(year)) }; payA.Value = payB.Value = 0; Tell(); return row;
        }

        protected override void Tick(double dt)
        {
            graph.Look(); int upTo = guest ? 3 : year; shown = dt == 0 || shown > upTo ? upTo : Math.Min(upTo, shown + dt * 1.5); double thick = graph.Coin(out _), wide = graph.Step, r = wide * 0.13; start.Clear(); interest.Clear(); more.Clear();
            for (int k = 0; k <= Math.Floor(shown + 1e-9); k++)
            {
                double x = graph.X(k) + graph.At(0, 0).X - graph.X(0), a = x + (k == 0 ? 0.17 : -0.15) * wide, b = x + (k == 0 ? 0.46 : 0.15) * wide, one = k * InterestA; foreach (double at in new[] { a, b }) { start.Coins(at, -0.9, r, 0, graph.Y(p), thick); interest.Coins(at, -0.9, r, graph.Y(p), graph.Y(p + one), thick); } more.Coins(b, -0.9, r, graph.Y(p + one), graph.Y(AmountB(k)), thick);
            }
            start.Draw(); interest.Draw(); more.Draw(); int last = (int)Math.Floor(shown + 1e-9); nameA.To(graph.X(last) + (last == 0 ? 0.17 : -0.15) * wide, graph.Y(p + last * InterestA) + 0.2); nameB.To(graph.X(last) + (last == 0 ? 0.46 : 0.15) * wide, graph.Y(AmountB(last)) + 0.2);
        }

        // ---- the questions
        Action See(string say) => () => { guest = true; Message = say; };
        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Simple or compound", Marks = 1, Level = 1, Ask = "Both accounts have the same rate. Why does account B have more money after three years?", Options = new[] { "B also pays interest on the interest of earlier years.", "B started with more money.", "The rate of B becomes higher every year.", "A pays interest only in the first year." }, Why = "In the first year both accounts get the same interest. After that, B pays interest on a larger amount.", Show = See("Compare the red coins in the last two years.")
            });
            double si = p1 * n1 * r1 / 100.0; Questions.Add(new Question
            {
                Concept = "Amount with simple interest", Marks = 2, Level = 1, Ask = $"Sizwe invests {R(p1)} for {n1} years at {r1}% a year, simple interest. Calculate the final amount.", Reply = Reply.Money(p1 + si), Slips = { new Slip { Code = "interest-only", Typed = () => Amount(si), Help = "That is only the interest. Add the start amount." }, new Slip { Code = "one-year-only", Typed = () => Amount(p1 + si / n1), Help = $"That is the interest of ONE year. There are {n1} years." } }, Working = () => new[] { $"`\"SI\" = {Amount(p1)} * {n1} * {Rate(r1 / 100.0)} = {Amount(si)}`", $"`A = {Amount(p1)} + {Amount(si)} = {Amount(p1 + si)}`" }
            });
            double time = half + 0.5, si2 = p2 * time * r2 / 100; Questions.Add(new Question
            {
                Concept = "Months are not years", Marks = 2, Level = 2, Ask = $"Calculate the simple interest on {R(p2)} at {r2}% a year for {(int)(time * 12)} months.", Reply = Reply.Money(si2), Slips = { new Slip { Code = "months-for-years", Typed = () => Amount(p2 * time * 12 * r2 / 100), Help = $"The rate is for one YEAR. How many years are {(int)(time * 12)} months?" } }, Working = () => new[] { $"`n = {(int)(time * 12)}/12 = {half},5` years", $"`\"SI\" = {Amount(p2)} * {half},5 * {Rate(r2 / 100.0)} = {Amount(si2)}`" }
            });
            double ci = Cents(Compound(p3, r3 / 100.0, n3)); Questions.Add(new Question
            {
                Concept = "Amount with compound interest", Marks = 3, Level = 2, Ask = $"Lerato invests {R(p3)} at {r3}% a year, compound interest. Calculate the final amount after {n3} years, to the nearest cent.", Reply = Reply.Money(ci), Slips = { new Slip { Code = "simple-for-compound", Typed = () => Amount(Simple(p3, r3 / 100.0, n3)), Help = "You used simple interest. Here the interest also earns interest." }, new Slip { Code = "interest-only", Typed = () => Amount(Cents(ci - p3)), Help = "That is only the interest. The question asks for the whole amount." } }, Working = () => new[] { "`A = P(1 + i)^n`", $"`= {Amount(p3)}(1 + {Rate(r3 / 100.0)})^{n3}`", $"`= {Amount(ci)}`" }, Show = See("Every year the amount is multiplied by the same number, `1 + i`.")
            });
            int earn = p4 * r4 * n4 / 100; Questions.Add(new Question
            {
                Concept = "Find the rate", Marks = 2, Level = 3, Unit = "%", Ask = $"{R(p4)} earns {R(earn)} simple interest in {n4} years. Calculate the rate per year.", Reply = Reply.Exact($"{r4}"), Slips = { new Slip { Code = "years-left-out", Typed = () => $"{r4 * n4}", Help = $"That is the percentage for all {n4} years together." } }, Working = () => new[] { $"`{Amount(earn)} = {Amount(p4)} * {n4} * i`", $"`i = {Amount(earn)}/{Amount(p4 * n4)} = {Rate(r4 / 100.0)}`", $"The rate is {r4}%." }
            });
            int total = dep + months * each; Question whole; Questions.Add(whole = new Question
            {
                Concept = "Buying on terms", Marks = 2, Level = 2, Ask = $"A fridge costs {R(cash)} cash. On hire purchase you pay a deposit of 10%, and then {months} payments of {R(each)}, one each month. How much do you pay altogether?", Reply = Reply.Money(total), Slips = { new Slip { Code = "deposit-left-out", Typed = () => $"{months * each}", Help = "Add the deposit." }, new Slip { Code = "deposit-as-rands", Typed = () => $"{months * each + 10}", Help = "The deposit is 10% OF the cash price, and not R10." } }, Working = () => new[] { $"Deposit: `0,1 * {Amount(cash)} = {Amount(dep)}`", $"`{Amount(dep)} + {months} * {Amount(each)} = {Amount(total)}`" }
            });
            Questions.Add(new Question
            {
                Concept = "The price of waiting", Marks = 1, Level = 2, Ask = "How much more is this than the cash price?", Reply = Reply.Money(total - cash), Follow = () => { double v = whole.TypedValue; return !whole.Missed || double.IsNaN(v) || v <= cash || v == total ? null : Reply.Money(v - cash); }, Working = () => new[] { $"`{Amount(total)} - {Amount(cash)} = {Amount(total - cash)}`" }
            });
        }
    }
}
