using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// Equal deposits on a timeline. Each one stands as its own stack and earns interest for its own time, so that the stacks are
    /// a geometric series. All of them go into one glass jar, which must reach the price of a new oven.
    /// </summary>
    public class SavingsJar : MathsActivity
    {
        const string InkX = "7DB4FF", InkI = "FBBF24", InkN = "4ADE9C", Blue = "2563EB", Gold = "F0A818", Purple = "7C3AED"; const double JarHigh = 6.6, JarAt = 12.95;
        double goal, homeI, rate, today, poured, exactX = -1; int count, perYear = 1; bool running, pouring, full, free, hide, early; readonly HashSet<int> kept = new HashSet<int>();
        FinanceGraph graph; FinanceStacks deposits, interest, jarBlue, jarGold; Prop jar; Shape ring; Name nameRing, nameJar, namePick; LabSlider x, n, pick; LabChoice when, which;

        public override string Id => "savings-jar";
        public override string Title => "The savings jar";
        public override string Topic => MathsTopic.Finance;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Save equal amounts for a new oven. See why each deposit earns interest for its own time, and why the total is a geometric series: `F = (x((1 + i)^n - 1))/i`.";
        public override string[] Method => new[]
        {
            "Mrs Dlamini has a bakery. At the end of every year she saves the same amount for a new oven. Let the years pass, and watch each stack grow.",
            "Move the slider for the deposit number. How many years did that deposit earn interest?",
            "Put all the stacks in the jar. Then find the smallest yearly deposit that reaches the price of the oven.",
            "Do this for three different numbers of years, and record each one."
        };
        public override string Model => "The rate stays the same for all the years, and there are no bank costs. The jar has its own scale, because all the stacks together are much higher than one.";
        public override string[] DataSheet => new[] { "`F = (x((1 + i)^n - 1))/i`", "It holds when the last deposit is made on the last day.", "`S_n = (a(r^n - 1))/(r - 1)`" };

        protected override void Build()
        {
            goal = 10000 * Random.Next(12, 19); homeI = (8 + 0.5 * Random.Next(0, 7)) / 100; rate = homeI;
            graph = new FinanceGraph(Scene); deposits = new FinanceStacks(Scene, Blue); interest = new FinanceStacks(Scene, Gold); jarBlue = new FinanceStacks(Scene, Blue); jarGold = new FinanceStacks(Scene, Gold);
            jar = Scene.Add("FinanceJar", JarAt - 7, 0, -0.6); jar.Scale = 1.3; jar["Glass"].Scale = new V3(1, JarHigh / 1.3, 1); jar["Rim"].Move = new V3(0, JarHigh / 1.3, 0);
            ring = Scene.Shape(Purple, 1, true).Tube(Enumerable.Range(0, 33).Select(k => new V3(0.77 * Math.Cos(k * Math.PI / 16), 0, 0.77 * Math.Sin(k * Math.PI / 16))).ToList(), 0.035, 6);
            nameRing = graph.Plane.Name("", 0, 0, 180, "5B21B6"); nameJar = graph.Plane.Name("", 0, 0, 90); namePick = graph.Plane.Name("", 0, 0, 90, "92400E"); nameRing.Pixels = nameJar.Pixels = namePick.Pixels = 14;
            x = Slider("x", "`x`, the deposit each year", 1000, 60000, 100, 6000, "", () => { exactX = -1; Hint(); }); x.Format = _ => R(X); n = Slider("n", "`n`, the number of years", 4, 10, 1, 10, "", () => { if (free) return; count = (int)n.Value; pick.Max = count; pick.Value = Math.Min(pick.Value, count); if (!full) { today = running ? today : 0; } else today = count; Fit(); Hint(); }); n.Visible = x.Visible = () => !free;
            pick = Slider("pick", "Look at deposit number", 1, 10, 1, 1); pick.Visible = () => today >= count;
            Button("run", "Let the years pass", () => { running = true; today = 0; Message = "Every deposit starts to earn interest on the day that it is made."; }, true).Visible = () => !running && !full && !free && today < count;
            Button("pour", "Put everything in the jar", () => { pouring = true; Message = "The blue coins are what she paid in. The gold coins are interest."; }, true).Visible = () => !free && !full && !pouring && !running && today >= count;
            which = Choice("which", "Show the formula of", new[] { "One deposit", "All together" }); which.Visible = () => today >= count;
            when = Choice("when", "The deposits are made at", new[] { "The end of each year", "The start of each year" }, () => { early = when.Index == 1; Hint(); }); when.Visible = () => free ? false : kept.Count >= 3;
            Button("back", "Back to the oven", Plan, true).Visible = () => free;
            Read("Paid in", () => hide ? "?" : Rand(X * Made(today))); Read("With interest", () => hide ? "?" : Rand(Sum(today)));
            Formula = () => hide ? "`F = ?`" : which.Index == 0 || today < count ? $"`{Ink(InkX, Amount(X))}(1 + {I(true)})^{Ink(InkN, Waits((int)pick.Value).ToString())}`" : $"`F = ({Ink(InkX, Amount(X))}((1 + {I(true)})^{Ink(InkN, count.ToString())} - 1))/({I(true)}){(early ? $" (1 + {I(true)})" : "")}`";
            Table.Columns = new[] { new Column("Years", "", 0), new Column("Smallest deposit", "R", 0), new Column("Paid in", "R", 0), new Column("Interest", "R") };
            Plan(); Ask();
        }

        string Unit => perYear == 12 ? "months" : perYear == 4 ? "quarters" : "years";
        double X => exactX > 0 ? exactX : x.Value; double Per => rate / perYear;
        string I(bool ink) => ink ? Ink(InkI, Rate(rate) + (perYear > 1 ? "/" + perYear : "")) : Rate(rate) + (perYear > 1 ? "/" + perYear : "");
        /// <summary>For how many periods deposit k earns interest before the end.</summary>
        int Waits(int k) => count - k + (early ? 1 : 0);
        double Day(int k) => early ? k - 1 : k;
        int Made(double t) => Enumerable.Range(1, count).Count(k => Day(k) <= t + 1e-9);
        double Sum(double t) => Enumerable.Range(1, count).Where(k => Day(k) <= t + 1e-9).Sum(k => X * Math.Pow(1 + Per, Math.Floor(t + 1e-9) - Day(k)));

        void Fit()
        {
            int every = count > 14 ? 12 : 1; double steps = (double)count / every + 1; graph.Time(count, every, 1, Unit, steps * (14 / 11.4 - 1)); graph.Money(Nice(X * Math.Pow(1 + Per, count) * 1.3));
        }
        static double Nice(double v) { double size = Math.Pow(10, Math.Floor(Math.Log10(v))) / 2; return Math.Ceiling(v / size) * size; }

        void Plan()
        {
            free = hide = early = false; when.Index = 0; rate = homeI; perYear = 1; exactX = -1; count = (int)n.Value; pick.Max = count; pick.Value = 1; running = pouring = false; full = kept.Count > 0; today = full ? count : 0; poured = full ? 1 : 0; which.Index = full ? 1 : 0; target = jarFull = goal; Fit();
            if (full) Hint(); else Message = $"The oven will cost {R(goal)} in {count} years. The account pays {Percent(homeI)} a year. Let the years pass first.";
        }
        double target, jarFull;

        void Hint()
        {
            Fit(); if (free) return; if (!full) { if (!running && !pouring) Message = $"She saves {R(X)} at the end of each year for {count} years."; return; }
            if (early) { Message = $"Now each deposit earns interest for one more year. The jar holds {Rand(Sum(count))}."; return; }
            double now = Sum(count), less = FinanceSums.Future(X - 100, Per, count);
            Message = now < goal ? "The jar does not reach the purple ring yet. Save more each year." : less >= goal ? "This is enough. But is a smaller deposit enough too?" : kept.Contains(count) ? "You recorded this number of years already. Change n." : "This is the smallest deposit, in steps of R100, that reaches the ring. Record it.";
        }

        protected override void Tick(double dt)
        {
            graph.Look(-9, 9, 70, !hide && which.Index == 1 && today >= count ? perYear > 1 ? 104 : 80 : 66);   // room for a tall formula
            if (running) { today = Math.Min(count, today + dt * 2.2); if (today >= count) { running = false; if (!free) Message = "Move the slider for the deposit number and compare the stacks. Then put everything in the jar."; } }
            if (pouring) { poured = Math.Min(1, poured + dt / 2.5); if (poured >= 1) { pouring = false; full = true; which.Index = 1; Hint(); } }
            double t = Math.Floor(today + 1e-9), thick = graph.Coin(out _), r = Math.Min(0.36, graph.Step * 0.34), jarScale = JarHigh * 0.8 / jarFull; bool thin = count > 14; deposits.Clear(); interest.Clear(); jarBlue.Clear(); jarGold.Clear(); double each = graph.X(1) - graph.X(0);
            for (int k = 1; k <= count; k++)
            {
                if (Day(k) > t) continue; double u = graph.X(Day(k)) - 7, b = graph.Y(X), top = graph.Y(X * Math.Pow(1 + Per, t - Day(k)));
                if (thin) { deposits.Block(u - each * 0.36, u + each * 0.36, 0, b, -0.7, -0.3); interest.Block(u - each * 0.36, u + each * 0.36, b, top, -0.7, -0.3); }
                else { double z = pick.Value == k && today >= count ? -0.9 : -0.5; deposits.Coins(u, z, r, 0, b, thick); interest.Coins(u, z, r, b, top, thick); }
            }
            deposits.Draw(); interest.Draw(); double paid = X * count * poured * jarScale, all = Sum(count) * poured * jarScale, most = JarHigh * 1.08; jarBlue.Coins(JarAt - 7, -0.6, 0.58, 0.05, Math.Min(paid, most), 0.16); jarGold.Coins(JarAt - 7, -0.6, 0.58, Math.Min(paid, most), Math.Min(all, most), 0.16); jarBlue.Draw(); jarGold.Draw();
            ring.Visible = nameRing.Visible = target > 0; ring.At = new V3(JarAt - 7, target * jarScale, -0.6); nameRing.Text = R(target); nameRing.To(JarAt - 0.75, target * jarScale); nameJar.Visible = poured >= 1 && !hide; nameJar.Text = R(Sum(count)); nameJar.To(JarAt, Math.Min(all, most) < target * jarScale + 0.2 ? Math.Min(all, most) - 0.9 : target > 0 ? JarHigh + 0.1 : all);
            int p = (int)pick.Value; namePick.Visible = today >= count && !hide; if (namePick.Visible) { double v = X * Math.Pow(1 + Per, Waits(p)); namePick.Text = $"{R(v)}: {Waits(p)} {(Waits(p) == 1 ? Unit.TrimEnd('s') : Unit)} of interest"; namePick.To(graph.X(Day(p)), graph.Y(v)); namePick.Side = p < count / 2 ? 50 : 100; }
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the oven first."; return null; }
            if (!full) { Message = "Let the years pass, and put everything in the jar first."; return null; }
            if (early) { Message = "Choose deposits at the end of each year again."; return null; }
            if (Sum(count) < goal) { Message = "The jar must reach the purple ring first."; return null; }
            if (FinanceSums.Future(X - 100, Per, count) >= goal) { Message = "A smaller deposit is enough. Find the smallest one."; return null; }
            if (!kept.Add(count)) { Message = "You recorded this number of years already. Change n."; return null; }
            Message = kept.Count < 3 ? "Recorded. Now choose another number of years." : "Three are done. Compare what she pays in, and answer the questions."; double f = Sum(count);
            return new Cell[] { (double)count, X, X * count, f - X * count };
        }

        // ---- the questions
        Action Look(string say, double deposit, double yearly, int each, int periods, bool start, bool inJar, bool hidden = true, double ringAt = 0, int formula = 1, int look = 1) => () =>
        {
            free = true; hide = hidden; rate = yearly; perYear = each; count = periods; early = start; exactX = deposit; pick.Max = periods; pick.Value = look; running = pouring = full = false; today = periods; poured = inJar ? 1 : 0; which.Index = formula; target = ringAt; jarFull = ringAt > 0 ? ringAt : Sum(periods); Fit(); Message = say;
        };

        void Ask()
        {
            int y1 = Random.Next(6, 11);
            Questions.Add(new Question
            {
                Concept = "How long the first deposit waits", Marks = 1, Level = 1, Unit = "years", Ask = $"Someone makes {y1} deposits: one at the end of each year, for {y1} years. For how many years does the FIRST deposit earn interest, by the day of the last deposit?",
                Reply = Reply.Exact($"{y1 - 1}"), Slips = { new Slip { Code = "all-periods", Typed = () => $"{y1}", Help = "The first deposit is made at the end of year 1, not at the start." } },
                Working = () => new[] { $"From the end of year 1 to the end of year {y1}: `{y1} - 1 = {y1 - 1}` years" },
                Show = Look("Count the spaces between the first stack and the last stack.", 5000, 0.1, 1, y1, false, false)
            });
            string sum = "x + x(1 + i) + x(1 + i)^2 + ... + x(1 + i)";
            Questions.Add(new Question
            {
                Concept = "Where the formula comes from", Marks = 3, Level = 3, Ask = "Put the lines in the right order to show where the formula for `F` comes from. Leave out the lines that are wrong.",
                Steps = new Steps
                {
                    Lines = new[] { $"`F = {sum}^(n-1)`", "`\"Geometric series with\" a = x \"and\" r = 1 + i`", "`F = (x((1 + i)^n - 1))/((1 + i) - 1)`", "`F = (x((1 + i)^n - 1))/i`" },
                    Extra = new[] { $"`F = {sum}^n`", "`\"Arithmetic series with\" a = x \"and\" d = i`" }
                },
                Why = "The last deposit earns no interest, and the first one earns interest for `n - 1` periods. Each stack is `1 + i` times as high as the next one.",
                Show = Look("Start with the last stack on the right: it is x. By which factor does each stack before it grow?", 5000, 0.15, 1, 8, false, false)
            });

            double x3 = 50 * Random.Next(8, 31), r3 = (6 + 0.3 * Random.Next(1, 14)) / 100; r3 = Math.Round(r3, 4); int y3 = Random.Next(3, 9), n3 = 12 * y3; double f3 = FinanceSums.Future(x3, r3 / 12, n3); string who = new[] { "Ayanda", "Riaan", "Lerato", "Imraan", "Busisiwe" }[Random.Next(5)]; Question total;
            Questions.Add(total = new Question
            {
                Concept = "Future value of monthly deposits", Marks = 3, Level = 2, Ask = $"{who} saves {R(x3)} at the end of every month for {y3} years. The account pays {Percent(r3)} p.a., compounded monthly. How much is in the account right after the last deposit?",
                Reply = Reply.Money(f3),
                Slips = { new Slip { Code = "n-in-years", Typed = () => Rand(FinanceSums.Future(x3, r3 / 12, y3)), Help = $"The rate for one month is right. How many monthly deposits are there in {y3} years?" }, new Slip { Code = "rate-not-divided", Typed = () => Rand(FinanceSums.Future(x3, r3, y3) * 12), Help = "Interest is added every month. Divide the rate by 12." }, new Slip { Code = "used-present-value", Typed = () => Rand(FinanceSums.Present(x3, r3 / 12, n3)), Help = "That is the present value formula, for loans. Here the money is counted at the end." }, new Slip { Code = "no-interest", Typed = () => Rand(x3 * n3), Help = "That is only what was paid in." } },
                Working = () => new[] { "`F = (x((1 + i)^n - 1))/i`", $"`i = {Rate(r3)}/12` and `n = {y3} * 12 = {n3}`", $"`F = ({Num(x3)}((1 + {Rate(r3)}/12)^{n3} - 1))/({Rate(r3)}/12)`", $"`F = {Rand(f3)}`" },
                Show = Look($"Every thin block is one deposit. There are {y3} years of them.", x3, r3, 12, n3, false, false), Prove = Look("All the deposits and their interest are in the jar.", x3, r3, 12, n3, false, true, false)
            });
            Questions.Add(new Question
            {
                Concept = "Interest in the jar", Marks = 2, Level = 2, Ask = $"How much of the money of question 3 is interest?",
                Reply = Reply.Money(f3 - x3 * n3), Follow = () => total.Closed && total.Got == 0 && FromTotal(total.Typed) is double v && v > x3 * n3 ? Reply.Money(v - x3 * n3) : null,
                Slips = { new Slip { Code = "paid-in", Typed = () => Rand(x3 * n3), Help = "That is what was paid in: the blue coins. The gold coins are the interest." } },
                Working = () => new[] { $"Paid in: `{n3} * {Rand(x3)} = {Rand(x3 * n3)}`", $"Interest: `{Rand(f3)} - {Rand(x3 * n3)} = {Rand(f3 - x3 * n3)}`" },
                Show = Look("Gold is interest, and blue is what was paid in.", x3, r3, 12, n3, false, true), Prove = Look("Take the amount that was paid in away from the total.", x3, r3, 12, n3, false, true, false)
            });

            double price = 1000 * Random.Next(45, 260), r5 = Math.Round((6.5 + 0.25 * Random.Next(0, 15)) / 100, 4); int y5 = Random.Next(3, 7), n5 = 12 * y5; double x5 = price * (r5 / 12) / (Math.Pow(1 + r5 / 12, n5) - 1); var (owner, thing) = new[] { ("A school", "a new photocopier"), ("A clinic", "a new generator"), ("A farmer", "a new pump"), ("A hair salon", "new chairs and dryers") }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "The deposit for a sinking fund", Marks = 4, Level = 3, Ask = $"{owner} needs {R(price)} for {thing} in {y5} years. It starts a sinking fund and deposits an equal amount at the end of every month, for {y5} years. The fund earns {Percent(r5)} p.a., compounded monthly. Calculate the monthly deposit.",
                Reply = Reply.Money(x5),
                Slips = { new Slip { Code = "no-interest", Typed = () => Rand(price / n5), Help = "That is without interest. The fund earns interest, so a smaller deposit is enough." }, new Slip { Code = "used-present-value", Typed = () => Rand(Instalment(price, r5 / 12, n5)), Help = "That is the instalment of a loan. Here the money is needed at the end, so use the future value formula." } },
                Working = () => new[] { "`F = (x((1 + i)^n - 1))/i`", $"`{Num(price)} = (x((1 + {Rate(r5)}/12)^{n5} - 1))/({Rate(r5)}/12)`", $"`x = ({Num(price)} * {Rate(r5)}/12)/((1 + {Rate(r5)}/12)^{n5} - 1)`", $"`x = {Rand(x5)}`" },
                Show = Look("The deposits and their interest must reach the ring together.", x5, r5, 12, n5, false, false, true, price), Prove = Look("With this deposit, the jar is filled to the ring.", x5, r5, 12, n5, false, true, false, price)
            });

            double x6 = 100 * Random.Next(15, 60), r6 = Math.Round((6 + 0.4 * Random.Next(1, 11)) / 100, 4); int y6 = Random.Next(3, 7), n6 = 4 * y6; double f6 = FinanceSums.Future(x6, r6 / 4, n6) * (1 + r6 / 4);
            Questions.Add(new Question
            {
                Concept = "Deposits at the start of each period", Marks = 3, Level = 3, Ask = $"A family saves {R(x6)} at the START of every quarter for {y6} years. The first deposit is made today, and the last one is made 3 months before the end. The account pays {Percent(r6)} p.a., compounded quarterly. How much is in the account at the end of the {y6} years?",
                Reply = Reply.Money(f6),
                Slips = { new Slip { Code = "deposits-at-end", Typed = () => Rand(FinanceSums.Future(x6, r6 / 4, n6)), Help = "That is the amount on the day of the last deposit. How long does the money stay after that day?" }, new Slip { Code = "one-extra-deposit", Typed = () => Rand(FinanceSums.Future(x6, r6 / 4, n6 + 1)), Help = "You counted a deposit on the last day. There is none." } },
                Working = () => new[] { $"There are `{y6} * 4 = {n6}` deposits.", $"On the day of the last deposit: `({Num(x6)}((1 + {Rate(r6)}/4)^{n6} - 1))/({Rate(r6)}/4)`", "All of it earns interest for one more quarter.", $"`F = ({Num(x6)}((1 + {Rate(r6)}/4)^{n6} - 1))/({Rate(r6)}/4) (1 + {Rate(r6)}/4)`", $"`F = {Rand(f6)}`" },
                Show = Look("Look at the right end: the last stack stands one quarter before the end.", x6, r6, 4, n6, true, false), Prove = Look("Every deposit earned interest for one quarter more than with deposits at the end.", x6, r6, 4, n6, true, true, false)
            });
        }
        static double? FromTotal(string typed) { try { return Expr.Read(typed.Replace("R", "").Replace("F", "").Replace("=", "")).Value; } catch (MathError) { return null; } }
    }
}
