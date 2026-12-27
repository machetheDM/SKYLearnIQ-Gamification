using System;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// The value of a tractor in every year, by three people: the bookkeeper (blue) uses a straight line, the dealer (red) and the insurance
    /// company (purple) a reducing balance. One view compares what the tractor loses in each year, and the last one shows the loan.
    /// </summary>
    public class TractorValue : MathsProblem
    {
        const string InkP = "7DB4FF", InkI = "FBBF24", InkN = "4ADE9C", Blue = "2563EB", PaleBlue = "A9C4F2", Red = "DC2626", PaleRed = "F4B8B4", Purple = "7C3AED", PalePurple = "D3C2F7", Orange = "EA7A17", PaleOrange = "F8D3AE";
        const double LastX = 10.2; const int Axis = 12;
        int k, m, years, below, sooner, paid; double price, line, scrap, insurer, limit, loan, rate, x;     // years: until the scrap value; below, sooner: the answers of 1.5 and 1.6; paid: the years of 1.7
        double Dealer => 1 - Math.Pow(scrap / price, 1.0 / years); double Rounded => Math.Round(Dealer, 4); double BelowN => Math.Log(limit / price) / Math.Log(1 - insurer); double SoonerN => 1 + Math.Log(line / insurer) / Math.Log(1 - insurer);
        double I => rate / 12; double Owed => Balance(loan, I, x, 12 * paid); double Grown => Compound(loan, I, 12 * paid); double Taken => FinanceSums.Future(x, I, 12 * paid); double Interest => 12 * paid * x - (loan - Owed); int LoanYears => (int)Math.Floor(Payments(loan, I, x) / 12);
        FinanceGraph graph; FinanceStacks[] all; FinanceStacks a, aLater, b, bLater, c, cLater, d, dLater; Curve dash; Prop tractor; LabChoice view; LabSlider year; Handle grip; Name nameLine, tagA, tagB; Question value, end, rateOf, gap, under, loss, interest;

        public override string Id => "exam-finance-tractor";
        public override string Title => "What is the tractor worth?";
        public override string Topic => MathsTopic.Finance;
        public override string Aim => "A bookkeeper, a dealer and an insurance company write down the value of the same tractor in different ways. Compare straight-line and reducing-balance depreciation, and find rates and times.";
        public override string[] Problem => new[]
        {
            $"Ms Khoza grows maize near Bothaville. She buys a new tractor for {R(price)}. Three people work out its book value at the end of every year.",
            $"Her bookkeeper uses straight-line depreciation at {Percent(line)} p.a. When the book value is {R(scrap)}, Ms Khoza will sell the tractor for that amount as scrap.",
            "The dealer who sold the tractor uses the reducing-balance method.",
            $"The insurance company also uses the reducing-balance method, at {Percent(insurer)} p.a."
        };
        public override string[] PastPapers => new[] { "NSC November 2020 P1, question 6", "NSC November 2021 P1, question 8", "NSC May/June 2023 P1, question 6", "NSC November 2023 P1, question 6", "NSC May/June 2024 P1, question 7" };
        public override string Model => "A book value is a number for the books. What a buyer really pays also depends on the hours that the tractor worked, and on how well it was looked after.";
        public override string[] DataSheet => new[] { "`A = P(1 - in)`", "`A = P(1 - i)^n`", "`P = (x(1 - (1 + i)^(-n)))/i`", "`F = (x((1 + i)^n - 1))/i`", "`log_a x = (log x)/(log a)`" };
        static bool Clear(double n) => n - Math.Floor(n) > 0.12 && n - Math.Floor(n) < 0.88;

        protected override void Build()
        {
            do
            {
                price = 10000 * Random.Next(56, 95); line = Math.Round((7.5 + 0.5 * Random.Next(0, 6)) / 100, 4); years = Random.Next(8, 12); scrap = Math.Round(price * (1 - line * years)); k = Random.Next(3, 6); m = Random.Next(3, 7);
                insurer = Math.Round((11 + 0.5 * Random.Next(0, 13)) / 100, 4); limit = 10000 * Math.Round(price * (0.3 + 0.3 * Random.NextDouble()) / 10000); below = (int)Math.Ceiling(BelowN); sooner = (int)Math.Ceiling(SoonerN);
                loan = 10000 * Math.Round(price * (0.6 + 0.2 * Random.NextDouble()) / 10000); rate = Math.Round((10.2 + 0.3 * Random.Next(0, 10)) / 100, 4); x = 100 * Math.Ceiling(Instalment(loan, rate / 12, 12 * Random.Next(4, 7) + Random.Next(3, 9)) / 100); paid = Random.Next(2, 4);
            }
            while (scrap < 0.1 * price || scrap > 0.33 * price || Math.Abs(Dealer - insurer) < 0.01 || Math.Abs(Dealer - line) < 0.03 || m == k || m > years - 3 || !Clear(BelowN) || below < 4 || below > 9 || Math.Ceiling((1 - limit / price) / insurer) >= below - 1 || Math.Abs(Cents(Grown) - Cents(Taken) - Cents(Owed)) > 0.001 || !Clear(SoonerN) || sooner < 3 || sooner > 7 || LoanYears < paid + 1);

            graph = new FinanceGraph(Scene); graph.LastUnit = "years"; aLater = Stacks(PaleBlue); a = Stacks(Blue); bLater = Stacks(PaleRed); b = Stacks(Red); cLater = Stacks(PalePurple); c = Stacks(Purple); dLater = Stacks(PaleOrange); d = Stacks(Orange); all = new[] { a, aLater, b, bLater, c, cLater, d, dLater };
            tractor = Scene.Add("FinanceTractor", 5.1, 0, -1.7); tractor.Scale = 0.85; dash = graph.Plane.Curve("475569", u => Dashed > 0 && u >= 0 && u <= LastX + 0.3 ? graph.Y(Dashed) : double.NaN); dash.Dashed = true; nameLine = Name("334155"); tagA = Name("1E3A8A"); tagB = Name("991B1B");
            view = Choice("view", "Look at", new[] { "The bookkeeper", "The bookkeeper and the dealer", "The insurance company", "The loss in each year", "The loan" });
            year = Slider("year", "Year", 0, k, 1, 0, ""); year.Format = v => V == 3 ? $"in year {Num(v)}" : v < 0.5 ? "new" : $"after {Num(v)} {(v > 1.5 ? "years" : "year")}";
            grip = graph.Plane.Grip("time", "time", 0, 0, (u, y) => year.Set(Math.Round(graph.Time(u))), 0, "047857"); Ask();
            Read("", () => First()); Read("", () => Second());
            Formula = () =>
            {
                string P = Ink(InkP, Num(price)), n = Ink(InkN, $"{T}"), i = Ink(InkI, Rate(insurer));
                if (V == 0) return T > 0 && value.Closed ? $"`{P}(1 - {Ink(InkI, Rate(line))} * {n})`" : "`\"same loss every year\"`";
                if (V == 1) return $"`{P}(1 - {Ink(InkI, rateOf.Closed ? Rate(Rounded) : "i")})^{(gap.Closed || T == years && rateOf.Closed ? n : Ink(InkN, "n"))}`";
                if (V == 2) return $"`{P}(1 - {i})^{(under.Closed ? n : Ink(InkN, "n"))}`";
                return V == 3 ? $"`\"loss\" = {Ink(InkI, Rate(insurer))} * \"value at the start of the year\"`" : "`\"payments\" = \"loan paid back\" + \"interest\"`";
            };
            Message = "The height of a column is the book value of the tractor. Move the slider. How much value does the tractor lose in each year?";
        }
        FinanceStacks Stacks(string colour) => new FinanceStacks(Scene, colour);
        Name Name(string colour, string text = "") { var s = graph.Plane.Name(text, 0, 0, 60, colour); s.Pixels = 14; return s; }

        int V => view.Index; int T => (int)Math.Round(year.Value); double Dashed => V < 2 ? scrap : V == 2 ? limit : 0;
        /// <summary>The last year with columns. The scene may not show the end of a "how many years" question before it is answered.</summary>
        int Last => V < 2 ? end.Closed ? years : k : V == 2 ? under.Closed ? below : 2 : V == 3 ? loss.Closed ? years : 2 : LoanYears;
        double A(int t) => price * (1 - line * t);
        /// <summary>The value of the dealer, with the rate that the learner uses in 1.4. In the last year it is the scrap value.</summary>
        double B(int t) => t == years ? scrap : Compound(price, -Rounded, t);
        double C(int t) => Compound(price, -insurer, t); double PaidUp(int t) => 12 * t * x; double Back(int t) => loan - Balance(loan, I, x, 12 * t);
        string First() => V == 0 ? T == 0 || value.Closed ? Rand(A(T)) : "?" : V == 1 ? T == 0 || T == years || gap.Closed ? Rand(A(T)) : "?" : V == 2 ? T == 0 || under.Closed ? Rand(C(T)) : "?" : V == 3 ? loss.Closed ? Rand(price * line) : "?" : T == 0 || interest.Closed ? Rand(PaidUp(T)) : "?";
        string Second() => V == 0 ? T == 0 ? "none" : value.Closed ? Rand(price * line) : "?" : V == 1 ? T == 0 || T == years || gap.Closed ? Rand(B(T)) : "?" : V == 2 ? T == 0 ? "none" : loss.Closed ? Rand(C(T - 1) - C(T)) : "?" : V == 3 ? loss.Closed ? Rand(C(T - 1) - C(T)) : "?" : T == 0 || interest.Closed ? Rand(PaidUp(T) - Back(T)) : "?";

        protected override void Pose(double dt)
        {
            graph.Look(-9, 8, 70, 100); foreach (var s in all) s.Clear(); int from = V == 3 ? 1 : 0, axis = V == 4 ? LoanYears : Axis; year.Min = from; year.Max = Last; if (T < from) year.Value = from; if (T > Last) year.Value = Last;
            graph.Time(axis, 1, 0, "", axis * (14 / LastX - 1)); graph.Money(1.4 * (V < 3 ? price : V == 3 ? price * insurer : PaidUp(LoanYears)));
            Readings[0].Name = V < 2 ? "Bookkeeper" : V == 2 ? "Insurance company" : V == 3 ? "Bookkeeper: loss" : "Paid so far"; Readings[1].Name = V == 0 || V == 2 ? "Loss in this year" : V == 1 ? "Dealer" : V == 3 ? "Insurance: loss" : "Interest so far";
            double wide = graph.Step, w = Math.Min(0.4, wide * 0.42); bool two = V == 1 || V == 3;
            for (int t = from; t <= Last; t++)
            {
                double u = graph.X(t) - 7; bool done = t <= T; void Bar(FinanceStacks now, FinanceStacks later, double x0, double x1, double y0, double y1) => (done ? now : later).Block(x0, x1, y0, y1, -0.65, -0.3); double right = two ? u - 0.02 : u + w;
                if (V < 2) Bar(a, aLater, u - w, right, 0, graph.Y(A(t))); if (V == 1 && (t == 0 || t == years || gap.Closed)) Bar(b, bLater, u + 0.02, u + w, 0, graph.Y(B(t)));
                if (V == 2) Bar(c, cLater, u - w, right, 0, graph.Y(C(t))); if (V == 3) { Bar(a, aLater, u - w, right, 0, graph.Y(price * line)); Bar(c, cLater, u + 0.02, u + w, 0, graph.Y(C(t - 1) - C(t))); }
                if (V == 0 && t > 0) Bar(d, dLater, u - w, right, graph.Y(A(t)) + 0.03, graph.Y(A(t - 1))); if (V == 2 && t > 0) Bar(d, dLater, u - w, right, graph.Y(C(t)) + 0.03, graph.Y(C(t - 1)));
                if (V == 4) { Bar(a, aLater, u - w, right, 0, graph.Y(Back(t))); Bar(d, dLater, u - w, right, graph.Y(Back(t)), graph.Y(PaidUp(t))); }
            }
            foreach (var s in all) s.Draw(); graph.Front(grip, T, 1.15); double old = V == 4 || V == 3 ? T * 0.6 : T; tractor["Rust1"].Visible = old >= 3; tractor["Rust2"].Visible = old >= 6; tractor["Rust3"].Visible = old >= 8;
            nameLine.Visible = Dashed > 0; nameLine.Text = V < 2 ? $"scrap {R(scrap)}" : R(limit); nameLine.To(LastX + 0.3, graph.Y(Dashed)); nameLine.Side = 60;
            double x0 = graph.X(T); bool open = First() != "?"; tagA.Visible = V != 1 || T != 0; tagB.Visible = two && (V == 3 || T == 0 || T == years || gap.Closed); tagA.Text = V == 1 || V == 3 ? "bookkeeper" : V == 4 ? T == 0 ? $"loan {R(loan)}" : "payments" : T == 0 ? $"new {R(price)}" : open ? R(V == 0 ? A(T) : C(T)) : "value"; tagB.Text = V == 1 ? T == 0 ? $"new {R(price)}" : "dealer" : "insurance";
            tagA.To(two ? x0 - w / 2 : x0, graph.Y(V < 2 ? A(T) : V == 2 ? C(T) : V == 3 ? price * line : PaidUp(T))); tagB.To(x0 + w / 2, graph.Y(V == 1 ? B(T) : C(Math.Max(0, T - 1)) * insurer)); tagA.Colour = V == 2 ? "5B21B6" : "1E3A8A"; tagB.Colour = V == 3 ? "5B21B6" : T == 0 ? "334155" : "991B1B"; tagA.Side = two ? 110 : 70; tagB.Side = V == 1 && T > 0 ? 20 : 50;
        }

        Action Look(string say, int which, int at = 0) => () => { view.Index = which; year.Min = 0; year.Max = Axis; year.Value = at; Message = say; };
        static bool Wrong(Question q) => q.Missed && !double.IsNaN(q.TypedValue) && q.TypedValue > 0 && q.TypedValue < 1e9;
        double MyYears => Wrong(end) && end.TypedValue < 100 ? end.TypedValue : double.NaN;

        void Ask()
        {
            string P = Num(price), i = Rate(insurer), j = $"{Rate(rate)}/12"; string Percents(double v) => Num(v * 100, 2); double bm = Compound(price, -Rounded, m), left = Math.Pow(scrap / price, 1.0 / years); int n = 12 * paid;
            Questions.Add(value = new Question
            {
                Number = "1.1", Concept = "Straight-line depreciation", Marks = 2, Level = 1, Ask = $"Calculate the bookkeeper's book value of the tractor after {k} years.", Reply = Reply.Money(A(k)),
                Slips =
                {
                    new Slip { Code = "used-reducing-balance", Typed = () => Rand(Compound(price, -line, k)), Help = "That is the reducing balance. On a straight line, the tractor loses the same amount every year." }, new Slip { Code = "gave-the-loss", Typed = () => Rand(price - A(k)), Help = "That is the value that is lost. How much value is left?" },
                    new Slip { Code = "value-went-up", Typed = () => Rand(price * (1 + line * k)), Help = "The tractor loses value. Which sign must be in the bracket?" }
                },
                Working = () => new[] { "`A = P(1 - in)`", $"`= {P}(1 - {Rate(line)} * {k}) = {Fixed(A(k), 2)}`, so {Rand(A(k))}." },
                Show = Look("Orange is the value that is lost in one year. On a straight line, every orange block has the same height. How many of them are there?", 0, 1), Prove = Look("The same amount is taken away in every year. Blue is what is left.", 0, k)
            });
            Questions.Add(end = new Question
            {
                Number = "1.2", Concept = "The time until the scrap value", Marks = 2, Level = 2, Unit = "years", Ask = "After how many years does Ms Khoza sell the tractor as scrap?", Reply = Reply.Exact($"{years}"),
                Slips =
                {
                    new Slip { Code = "used-reducing-balance", Typed = () => Fixed(Math.Log(scrap / price) / Math.Log(1 - line), 2), Help = "That is with the reducing balance. The bookkeeper uses a straight line." }, new Slip { Code = "until-nothing-is-left", Typed = () => Fixed(1 / line, 2), Help = $"Then the book value is R0. But she sells the tractor when it is {R(scrap)}." },
                    new Slip { Code = "scrap-as-the-loss", Typed = () => Fixed(scrap / price / line, 2), Help = $"The {R(scrap)} is what is left, and not what is lost." }
                },
                Working = () => new[] { $"`{Num(scrap)} = {P}(1 - {Rate(line)}n)`", $"`{Rate(line)}n = 1 - {Num(scrap)}/{P} = {Num(line * years, 4)}`", $"`n = {years}`, so after {years} years." },
                Show = Look("The dashed line is the scrap value. The blue columns get shorter by the same amount every year. When do they reach the dashed line?", 0, k), Prove = Look("In this year, the bookkeeper's column is as high as the dashed line.", 0, years)
            });
            Questions.Add(rateOf = new Question
            {
                Number = "1.3", Concept = "The rate on a reducing balance", Marks = 3, Level = 2, Unit = "% p.a.", Ask = $"After the same number of years as in 1.2, the dealer's book value is also {R(scrap)}. Calculate the dealer's yearly rate of depreciation. Give your answer as a percentage, rounded to TWO decimals.", Reply = Reply.Rounded(100 * Dealer),
                Follow = () => MyYears > 0 ? Reply.Rounded(100 * (1 - Math.Pow(scrap / price, 1 / MyYears))) : null,
                Slips =
                {
                    new Slip { Code = "used-straight-line", Typed = () => Percents(line), Help = "That is the rate of the bookkeeper. On the reducing balance, the rate is a percentage of the value that is left." }, new Slip { Code = "gave-what-is-left", Typed = () => Percents(left), Help = "That is the part that is left after each year. Which part is lost?" },
                    new Slip { Code = "used-growth", Typed = () => Percents(Math.Pow(price / scrap, 1.0 / years) - 1), Help = "The value goes down. Use `A = P(1 - i)^n`, and start with the price of the new tractor." }, new Slip { Code = "whole-loss", Typed = () => Percents(1 - scrap / price), Help = "That is the loss over all the years together. The question asks for the rate per year." }
                },
                Working = () => new[] { $"`{Num(scrap)} = {P}(1 - i)^{years}`", $"`1 - i = root({years} ; {Num(scrap)}/{P}) = {Digits(left, 6)}`", $"`i = {Digits(1 - left, 6)}`, so the rate is {Fixed(100 * Dealer, 2)}% p.a." },
                Show = Look("Both start with the same price, and both end at the dashed line. On the way, the dealer multiplies by the same number every year. How many times?", 1, 0), Prove = Look("In this year, the red column and the blue column are both as high as the dashed line.", 1, years)
            });
            Questions.Add(gap = new Question
            {
                Number = "1.4", Concept = "Two methods compared", Marks = 3, Level = 3, Ask = $"The two methods give the same value at the start and at the end. But how much lower is the dealer's book value than the bookkeeper's after {m} years? Use your rate of 1.3, rounded to TWO decimals.", Reply = Reply.Money(A(m) - bm),
                Follow = () => Wrong(rateOf) && rateOf.TypedValue < 100 && Compound(price, -rateOf.TypedValue / 100, m) < A(m) ? Reply.Money(A(m) - Compound(price, -rateOf.TypedValue / 100, m)) : null,
                Slips =
                {
                    new Slip { Code = "gave-the-dealer's-value", Typed = () => Rand(bm), Help = "That is the dealer's book value. How much lower is it than the bookkeeper's?" }, new Slip { Code = "gave-the-bookkeeper's-value", Typed = () => Rand(A(m)), Help = "That is the bookkeeper's book value. Now work out the dealer's value, too." },
                    new Slip { Code = "same-rate-for-both", Typed = () => Rand(Math.Abs(A(m) - Compound(price, -line, m))), Help = "The dealer has another rate than the bookkeeper. Use the rate of 1.3." }
                },
                Working = () => new[] { $"Bookkeeper: `{P}(1 - {Rate(line)} * {m}) = {Fixed(A(m), 2)}`", $"Dealer: `{P}(1 - {Rate(Rounded)})^{m} = {Fixed(bm, 2)}`", $"`{Fixed(A(m), 2)} - {Fixed(bm, 2)} = {Fixed(A(m) - bm, 2)}`, so {Rand(A(m) - bm)} lower." },
                Show = Look("On the reducing balance, the tractor loses the most value in the first years. So where is the dealer's value between the start and the end?", 1, 0), Prove = Look("Between the start and the end, the red column is always lower than the blue one.", 1, m)
            });
            Questions.Add(under = new Question
            {
                Number = "1.5", Concept = "When the book value reaches an amount", Marks = 3, Level = 2, Unit = "years", Ask = $"The insurance company stops the insurance at the end of the first year in which its book value is less than {R(limit)}. After how many years is that? Give a whole number.", Reply = Reply.Exact($"{below}"),
                Slips =
                {
                    new Slip { Code = "rounded-down", Typed = () => $"{below - 1}", Help = $"At that time, the book value is still more than {R(limit)}." }, new Slip { Code = "used-straight-line", Typed = () => $"{Math.Ceiling((1 - limit / price) / insurer)}", Help = "That is with a straight line. Which method does the insurance company use?" },
                    new Slip { Code = "not-a-whole-number", Typed = () => Fixed(BelowN, 2), Help = "The book value is worked out at the end of each year. At the end of which year is it less for the first time?" }
                },
                Working = () => new[] { $"`{Num(limit)} = {P}(1 - {i})^n`", $"`n = log({Num(limit)}/{P})/(log {Num(1 - insurer, 4)}) = {Digits(BelowN, 2)}`", $"The book value is less than {R(limit)} for the first time after {below} years." },
                Show = Look($"The dashed line is {R(limit)}. Orange is the value that is lost in one year. Is the orange block the same in every year?", 2, 1), Prove = Look($"After {below} years, the purple column is below the dashed line for the first time.", 2, below)
            });
            Questions.Add(loss = new Question
            {
                Number = "1.6", Concept = "The loss in one year", Marks = 3, Level = 4, Ask = "Now compare how much value the tractor loses in each single year. In the first year, the loss is bigger for the insurance company than for the bookkeeper. In which year is it smaller for the first time? The first year is year 1. Give only the number of the year.", Reply = Reply.Exact($"{sooner}"),
                Slips =
                {
                    new Slip { Code = "counted-from-0", Typed = () => $"{sooner - 1}", Help = "Be careful with the count. In year 2, the value has already gone down once, so the power is 1." }, new Slip { Code = "not-a-whole-number", Typed = () => Fixed(SoonerN, 2), Help = "The number of a year is a whole number. In which year is the loss smaller for the first time?" }
                },
                Working = () => new[] { $"Bookkeeper: every year `{Rate(line)} * {P} = {Num(price * line)}`. Insurance company: in year `n`, `{i} * {P}(1 - {i})^(n - 1)`.", $"`{i}(1 - {i})^(n - 1) < {Rate(line)}` when `n - 1 > log({Rate(line)}/{i})/(log {Num(1 - insurer, 4)}) = {Digits(SoonerN - 1, 2)}`", $"`n > {Digits(SoonerN, 2)}`, so for the first time in year {sooner}." },
                Show = Look("Each column is now the value that is lost in one year. The blue ones stay the same. Why do the purple ones get shorter?", 3, 1), Prove = Look($"In year {sooner}, the purple column is shorter than the blue one for the first time.", 3, sooner)
            });
            Questions.Add(interest = new Question
            {
                Number = "1.7", Concept = "The interest in the first years of a loan", Marks = 4, Level = 3,
                Ask = $"Ms Khoza paid a part of the price herself. She borrowed the other {R(loan)} at {Percent(rate)} p.a., compounded monthly. She pays back {R(x)} at the end of every month, and the first payment is one month after she got the loan. How much interest does she pay in total in the first {paid} years?", Reply = Reply.Money(Interest),
                Slips =
                {
                    new Slip { Code = "payments-minus-the-whole-loan", Typed = () => Rand(Math.Abs(n * x - loan)), Help = $"After {paid} years, she has not paid back the whole loan. How much does she still owe?" }, new Slip { Code = "gave-the-payments", Typed = () => Rand(n * x), Help = "That is all that she paid. A part of it paid back the loan, and only the rest is interest." },
                    new Slip { Code = "gave-the-balance", Typed = () => Rand(Owed), Help = "That is what she still owes. So how much of the loan did she pay back?" }, new Slip { Code = "gave-what-was-paid-back", Typed = () => Rand(loan - Owed), Help = "That is the part of the loan that she paid back. The interest is the rest of her payments." },
                    new Slip { Code = "simple-interest", Typed = () => Rand(loan * rate * paid), Help = "Every payment makes the loan smaller, so the interest gets smaller, too." }
                },
                Working = () => new[] { $"The loan grows to `{Num(loan)}(1 + {j})^{n} = {Fixed(Grown, 2)}`.", $"The payments grow to `({Num(x)}((1 + {j})^{n} - 1))/({j}) = {Fixed(Taken, 2)}`.", $"She still owes `{Fixed(Grown, 2)} - {Fixed(Taken, 2)} = {Fixed(Owed, 2)}`.", $"She paid back `{Num(loan)} - {Fixed(Owed, 2)} = {Fixed(loan - Owed, 2)}` of the loan.", $"All the payments: `{n} * {Num(x)} = {Num(n * x)}`. Interest: `{Num(n * x)} - {Fixed(loan - Owed, 2)} = {Fixed(Interest, 2)}`, so {Rand(Interest)}." },
                Show = Look("Each column is all that she has paid so far. Blue pays back the loan, and orange is interest. How can you find out how much of the loan she has paid back?", 4, 1), Prove = Look($"After {paid} years, the orange part is the interest.", 4, paid)
            });
        }
    }
}
