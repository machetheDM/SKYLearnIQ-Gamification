using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// Two savings accounts grow side by side as stacks of coins. Account A pays simple interest at a higher rate, and account B
    /// pays compound interest at a lower rate. The red coins are interest on interest: they are why B wins in the end.
    /// </summary>
    public class SimpleOrCompound : MathsActivity
    {
        const string InkP = "7DB4FF", InkI = "FBBF24", InkN = "4ADE9C", Blue = "2563EB", Gold = "F0A818", Red = "DC2626", Green = "047857", Purple = "7C3AED";
        const int Years = 10;
        (double s, double c, int year)[] rounds; int round; readonly HashSet<int> kept = new HashSet<int>();
        double p = 10000, shownN; bool ran, free, hide, only; Func<double, double> price;
        FinanceGraph graph; FinanceStacks start, interest, more; LabSlider guess, n, s, c; LabChoice formula; Handle year; Prop flag; Name nameA, nameB; Curve line;

        public override string Id => "simple-or-compound";
        public override string Title => "The race of two savings accounts";
        public override string Topic => MathsTopic.Finance;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See why compound interest at a low rate can beat simple interest at a higher rate, and work with `A = P(1 + in)` and `A = P(1 + i)^n`.";
        public override string[] Method => new[]
        {
            "Lindiwe puts the same amount in two accounts. Account A pays simple interest. Account B pays compound interest, but at a lower rate.",
            "Guess the first year in which B has more than A. Put the flag there.",
            "Let the years pass, and look at the red coins. They are interest on interest.",
            "Do three rounds, and record each one. Then answer the questions."
        };
        public override string Model => "Real accounts also have bank costs and tax, and the rate can change. Here the rate stays the same, and interest is added once a year.";
        public override string[] DataSheet => new[] { "`A = P(1 + in)`", "`A = P(1 + i)^n`", "`i` is the rate as a decimal: 8% is `0,08`." };

        static int Cross(double s, double c) { for (int k = 1; k <= 40; k++) if (Compound(1, c, k) > Simple(1, s, k) + 1e-9) return k; return 99; }
        /// <summary>The two amounts are never so close that a learner could doubt which one is more.</summary>
        static bool Clear(double s, double c, int k) => k >= 3 && k <= 9 && Compound(1, c, k) - Simple(1, s, k) > 0.004 && Simple(1, s, k - 1) - Compound(1, c, k - 1) > 0.004;

        protected override void Build()
        {
            graph = new FinanceGraph(Scene); graph.Time(Years, 1, 1, "years", 1.5);
            line = graph.Plane.Curve(Purple, u => price == null || graph.Time(u) < -0.01 || graph.Time(u) > Years ? double.NaN : graph.Y(price(graph.Time(u)))); line.Dashed = true;
            start = new FinanceStacks(Scene, Blue); interest = new FinanceStacks(Scene, Gold); more = new FinanceStacks(Scene, Red);
            flag = Scene.Add("FinanceFlag"); flag.Scale = 2.2;
            nameA = graph.Plane.Name("A", 0, 0, 100); nameB = graph.Plane.Name("B", 0, 0, 80);

            guess = Slider("guess", "My guess: the first year in which B has more", 1, Years, 1, 1); guess.Visible = () => !ran && !free;
            Button("go", "Let the years pass", () => { ran = true; shownN = 0; n.Set(Years); Message = "Watch the red coins in account B."; }, true).Visible = () => !ran && !free;
            n = Slider("n", "`n`, the number of years", 0, Years, 1, 0); n.Visible = () => ran || free;
            s = Slider("s", "Account A: simple interest", 4, 16, 0.5, 10, "%"); c = Slider("c", "Account B: compound interest", 4, 14, 0.25, 8, "%", () => exactC = -1); c.Format = _ => Percent(C); s.Visible = () => free && !only; c.Visible = () => free;
            formula = Choice("formula", "Show the formula of", new[] { "Account A", "Account B" });
            Button("next", "Next round", () => { round++; NewRound(); }, true).Visible = () => ran && !free && kept.Contains(round) && round < 2;
            Button("play", "Change the rates yourself", () => { free = true; Message = "Change the two rates. When does B pass A now?"; }).Visible = () => ran && !free && kept.Count == 3;
            Button("back", "Back to the rounds", () => { round = Math.Min(2, kept.Count); NewRound(); }, true).Visible = () => free;
            year = graph.Plane.Grip("year", "year", 1, 0, (x, y) => { if (n.Visible()) n.Set(Math.Round(graph.Time(x))); }, 0, Green);

            Read("Account A", () => hide || Waiting ? "?" : Rand(Simple(p, S, N)));
            Read("Account B", () => hide || Waiting ? "?" : Rand(Compound(p, C, N)));
            Formula = () => hide || Waiting ? "`A = ?`" : formula.Index == 0 && !only
                ? $"`A = P(1 + in) = {Ink(InkP, Amount(p))}(1 + {Ink(InkI, Rate(S))} * {Ink(InkN, Num(N, 2))})`" : $"`A = P(1 + i)^n = {Ink(InkP, Amount(p))}(1 + {Ink(InkI, Rate(C))})^{Ink(InkN, Num(N, 2))}`";
            Table.Columns = new[] { new Column("Rate of A", "%", 1), new Column("Rate of B", "%", 1), new Column("First year that B has more", "", 0), new Column("My guess", "", 0) };
            MakeRounds(); NewRound(); Ask();
        }

        double exactC = -1;                                    // a rate that the slider has no step for
        double S => s.Value / 100; double C => (exactC > 0 ? exactC : c.Value) / 100; double N => n.Value; bool Waiting => !ran && !free;

        void MakeRounds()
        {
            p = 1000 * Random.Next(8, 16); var all = new List<(double, double, int)>();
            while (all.Count < 3) { double c = 6 + 0.5 * Random.Next(13), s = c + 0.5 * Random.Next(1, 9); int k = Cross(s / 100, c / 100); if (Clear(s / 100, c / 100, k) && all.All(x => x.Item3 != k)) all.Add((s, c, k)); }
            rounds = all.ToArray();
        }

        void NewRound()
        {
            var r = rounds[round]; free = hide = only = false; price = null; ran = kept.Contains(round); s.Set(r.s); c.Set(r.c); exactC = -1; n.Set(ran ? Years : 0); shownN = n.Value; graph.Money(NiceTop(Math.Max(Simple(p, S, Years), Compound(p, C, Years))));
            Message = ran ? "You recorded this round. Drag the green grip to see each year." : $"Round {round + 1}. A pays {Num(r.s)}% simple interest and B pays {Num(r.c)}% compound interest a year. When will B have more?";
        }
        /// <summary>Room above the highest stack for its name.</summary>
        static double NiceTop(double v) { double size = Math.Pow(10, Math.Floor(Math.Log10(v))) / 2; return Math.Ceiling(v * 1.08 / size) * size; }

        protected override void Tick(double dt)
        {
            graph.Look(); shownN = shownN < N ? Math.Min(N, shownN + dt * 1.6) : N; int upTo = Waiting ? 0 : (int)Math.Floor(shownN + 1e-9);
            flag.Visible = !free && (Waiting || kept.Contains(round) || ran); flag.At = graph.At(guess.Value, 0, Waiting ? 0.5 : 1.0); flag.Scale = Waiting ? 2.2 : 1.1;
            double thick = graph.Coin(out _), wide = graph.Step, r = wide * 0.19; start.Clear(); interest.Clear(); more.Clear();
            for (int k = 0; k <= upTo; k++)
            {
                double xa = graph.At(k, 0).X - wide * 0.21, xb = graph.At(k, 0).X + (only ? 0 : wide * 0.21), z = -0.5, one = graph.Y(p), a = graph.Y(Simple(p, S, k)), flat = graph.Y(Simple(p, C, k)), b = graph.Y(Compound(p, C, k)), size = only ? r * 1.4 : r;
                if (!only) { start.Coins(xa, z, r, 0, one, thick); interest.Coins(xa, z, r, one, a, thick); }
                start.Coins(xb, z, size, 0, one, thick); interest.Coins(xb, z, size, one, flat, thick); more.Coins(xb, z, size, flat, b, thick);
            }
            start.Draw(); interest.Draw(); more.Draw();
            nameA.To(graph.X(upTo) - wide * 0.21, graph.Y(Simple(p, S, upTo))); nameB.To(graph.X(upTo) + (only ? 0 : wide * 0.21), graph.Y(Compound(p, C, upTo))); nameA.Visible = nameB.Visible = !only; if (only != Readings.Count < 2) { if (only) { amountA = Readings[0]; Readings.RemoveAt(0); } else Readings.Insert(0, amountA); Readings[Readings.Count - 1].Name = only ? "Amount" : "Account B"; } line.Visible = price != null;
            graph.Front(year, N); year.Visible = !Waiting && shownN == N;
            if (ran && !free && !kept.Contains(round) && shownN == N && N == Years && !said) { said = true; int k = rounds[round].year; Message = guess.Value == k ? $"Your guess was right: B passed A in year {k}. Record it." : $"B passed A in year {k}, and you guessed year {Num(guess.Value)}. Record it."; }
            if (Waiting) said = false;
        }
        bool said; Reading amountA;

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the rounds first."; return null; }
            if (!ran) { Message = "Guess first, and then let the years pass."; return null; }
            if (shownN < N) { Message = "Wait until the years have passed."; return null; }
            if (!kept.Add(round)) { Message = "You recorded this round already."; return null; }
            Message = round < 2 ? "Recorded. Go to the next round." : "Three rounds are done. Answer the questions, or change the rates yourself.";
            return new Cell[] { rounds[round].s, rounds[round].c, (double)rounds[round].year, guess.Value };
        }

        // ---- the questions
        Action Look(string say, double amount, double rateA, double rateB, int years, double top, bool hidden = true, bool one = false, Func<double, double> dashed = null) => () =>
        {
            free = true; hide = hidden; only = one; price = dashed; p = amount; s.Set(rateA); c.Set(rateB); exactC = Math.Abs(c.Value - rateB) > 1e-9 ? rateB : -1; n.Set(years); shownN = years; graph.Money(NiceTop(top)); formula.Index = one ? 1 : formula.Index; Message = say;
        };

        void Ask()
        {
            double own = p; string who = new[] { "Thabo", "Ayesha", "Sipho", "Naledi", "Johan" }[Random.Next(5)];
            Questions.Add(new Question
            {
                Concept = "Interest on interest", Marks = 1, Level = 1, Ask = "What do the red coins in account B show?",
                Options = new[] { "Interest that is earned on earlier interest", "Interest that is earned on the first amount", "The amount that Lindiwe put in", "The rate of account B, which is higher" },
                Why = "Compound interest is worked out on the whole amount in the account, and that includes the interest of earlier years.",
                Slips = { new Slip { Option = 1, Code = "interest-on-start", Help = "Account A gets interest on the first amount too, but it has no red coins." }, new Slip { Option = 3, Code = "rate-higher", Help = "Read the rates again. Which account has the higher rate?" } },
                Show = Look("Compare the two stacks of each year. Which coins does only B have?", own, 10, 10, 8, own * 2.3, false)
            });

            double pa = 500 * Random.Next(12, 40), ra = 6 + 0.5 * Random.Next(1, 14); int ya = Random.Next(4, 9);
            Questions.Add(new Question
            {
                Concept = "Amount with simple interest", Marks = 2, Level = 1, Ask = $"{who} invests {R(pa)} at {Num(ra)}% p.a. simple interest. How much is in the account after {ya} years?",
                Reply = Reply.Money(Simple(pa, ra / 100, ya)),
                Slips = { new Slip { Code = "used-compound", Typed = () => Rand(Compound(pa, ra / 100, ya)), Help = "That is compound interest. With simple interest, each year gives the same interest." }, new Slip { Code = "interest-only", Typed = () => Rand(pa * ra / 100 * ya), Help = "That is the interest only. The first amount is in the account too." } },
                Working = () => new[] { "`A = P(1 + in)`", $"`= {Num(pa)}(1 + {Rate(ra / 100)} * {ya})`", $"`= {Rand(Simple(pa, ra / 100, ya))}`" },
                Show = Look("Look at account A. By how much does its stack grow each year?", pa, ra, ra, ya, Compound(pa, ra / 100, ya)), Prove = Look("Read account A.", pa, ra, ra, ya, Compound(pa, ra / 100, ya), false)
            });

            double pb = 500 * Random.Next(12, 40), rb = 6 + 0.5 * Random.Next(1, 12); int yb = Random.Next(5, 10); if (yb == ya) yb = ya == 9 ? 8 : ya + 1;
            Questions.Add(new Question
            {
                Concept = "Amount with compound interest", Marks = 2, Level = 1, Ask = $"{R(pb)} is invested at {Num(rb)}% p.a., compounded annually. Calculate the amount after {yb} years.",
                Reply = Reply.Money(Compound(pb, rb / 100, yb)),
                Slips = { new Slip { Code = "used-simple", Typed = () => Rand(Simple(pb, rb / 100, yb)), Help = "That is simple interest. Here the interest earns interest too." }, new Slip { Code = "interest-only", Typed = () => Rand(Compound(pb, rb / 100, yb) - pb), Help = "That is the interest only. The question asks for the whole amount." } },
                Working = () => new[] { "`A = P(1 + i)^n`", $"`= {Num(pb)}(1 + {Rate(rb / 100)})^{yb}`", $"`= {Rand(Compound(pb, rb / 100, yb))}`" },
                Show = Look("Look at the blue, gold and red coins. The question asks for the whole stack.", pb, rb, rb, yb, Compound(pb, rb / 100, yb), true, true), Prove = Look("Read account B.", pb, rb, rb, yb, Compound(pb, rb / 100, yb), false, true)
            });

            var (thing, low, high) = new[] { ("school blazer", 80, 140), ("bicycle", 280, 460), ("cellphone", 240, 520), ("school bag", 45, 80) }[Random.Next(4)];
            double cost = 10 * Random.Next(low, high), inflation = 4 + 0.1 * Random.Next(1, 25); int ago = Random.Next(4, 9); inflation = Math.Round(inflation, 1);
            double then = cost / Math.Pow(1 + inflation / 100, ago);
            Questions.Add(new Question
            {
                Concept = "Inflation: the price some years ago", Marks = 3, Level = 2, Ask = $"A {thing} costs {R(cost)} now. The rate of inflation was {Num(inflation)}% p.a. for the last {ago} years. What did the same {thing} cost {ago} years ago?",
                Reply = Reply.Money(then),
                Slips = { new Slip { Code = "went-forward", Typed = () => Rand(Compound(cost, inflation / 100, ago)), Help = $"That is the price {ago} years from now. Was the old price higher or lower than {R(cost)}?" }, new Slip { Code = "reduced-by-rate", Typed = () => Rand(Compound(cost, -inflation / 100, ago)), Help = "The old price went up by the rate each year. Taking the rate off the new price does not undo that. Which letter is the new price: `A` or `P`?" }, new Slip { Code = "used-simple", Typed = () => Rand(cost / (1 + inflation / 100 * ago)), Help = "Inflation works like compound interest: each year starts from the new price." } },
                Working = () => new[] { "`A = P(1 + i)^n`", $"`{Num(cost)} = P(1 + {Rate(inflation / 100)})^{ago}`", $"`P = {Num(cost)}/((1 + {Rate(inflation / 100)})^{ago})`", $"`P = {Rand(then)}`" },
                Show = Look($"The dashed line is the price. Today is year {ago}, where it is {R(cost)}. The question asks for the price at year 0.", then, 4, inflation, 0, Compound(then, inflation / 100, Years), true, true, t => Compound(then, inflation / 100, t)),
                Prove = Look("The stacks start at the old price, and reach the price of today.", then, 4, inflation, ago, Compound(then, inflation / 100, Years), false, true, t => Compound(then, inflation / 100, t))
            });

            double pr = 1000 * Random.Next(8, 31), rr; int yr = Random.Next(4, 9); do rr = Math.Round(5 + 7 * Random.NextDouble(), 2); while (Math.Abs(rr * 4 - Math.Round(rr * 4)) < 0.09); double ar = Math.Round(Compound(pr, rr / 100, yr)); double rate = (Math.Pow(ar / pr, 1.0 / yr) - 1) * 100;
            Questions.Add(new Question
            {
                Concept = "Finding the rate", Marks = 3, Level = 2, Unit = "%", Uses = new[] { "c" }, Ask = $"{R(pr)} grew to {R(ar)} in {yr} years. The interest was compounded annually. Calculate the annual interest rate, as a percentage rounded to TWO decimals.",
                Reply = Reply.Rounded(rate, 2),
                Slips = { new Slip { Code = "used-simple", Typed = () => Fixed((ar / pr - 1) / yr * 100, 2), Help = "That is the simple interest rate. Use `A = P(1 + i)^n`." }, new Slip { Code = "decimal-not-percent", Typed = () => Fixed(rate / 100, 2), Help = "Give a percentage: multiply `i` by 100." }, new Slip { Code = "forgot-minus-one", Typed = () => Fixed(rate + 100, 2), Help = "The root gives `1 + i`. Take the 1 away." } },
                Working = () => new[] { $"`{Num(ar)} = {Num(pr)}(1 + i)^{yr}`", $"`(1 + i)^{yr} = {Num(ar)}/{Num(pr)}`", $"`i = root({yr} ; {Num(ar)}/{Num(pr)}) - 1 = {Num(rate / 100, 4)}...`", $"The rate is {Fixed(rate, 2)}% p.a." },
                Show = Look($"Move the rate of B until the stack of year {yr} reaches the dashed line. This tells you roughly what to expect.", pr, 4, 4, yr, ar * 1.25, true, true, t => ar),
                Prove = Look($"With this rate, the stack of year {yr} reaches the dashed line.", pr, 4, rate, yr, ar * 1.25, false, true, t => ar)
            });

            double sq, cq; int kq; do { cq = 6 + 0.5 * Random.Next(13); sq = cq + 0.5 * Random.Next(1, 9); kq = Cross(sq / 100, cq / 100); } while (!Clear(sq / 100, cq / 100, kq) || kq < 4 || rounds.Any(r => r.s == sq && r.c == cq)); double pq = 1000 * Random.Next(5, 20);
            Questions.Add(new Question
            {
                Concept = "When compound interest passes simple interest", Marks = 3, Level = 3, Ask = $"Account A pays {Num(sq)}% p.a. simple interest. Account B pays {Num(cq)}% p.a., compounded annually. The same amount is put in each. After how many whole years does B have more than A for the first time?",
                Reply = Reply.Rounded(kq, 0),
                Slips = { new Slip { Code = "one-too-early", Typed = () => Num(kq - 1), Help = "Work out both amounts for that year. Which one is more?" }, new Slip { Code = "one-too-late", Typed = () => Num(kq + 1), Help = "B has more in that year. Was it already so one year earlier?" } },
                Working = () => new[] { "The amount does not matter, so take `P = 1`.", $"`n = {kq - 1}`: A has `1 + {Rate(sq / 100)} * {kq - 1} = {Num(Simple(1, sq / 100, kq - 1), 4)}` and B has `{Num(1 + cq / 100, 4)}^{kq - 1} = {Num(Compound(1, cq / 100, kq - 1), 4)}`", $"`n = {kq}`: A has `{Num(Simple(1, sq / 100, kq), 4)}` and B has `{Num(Compound(1, cq / 100, kq), 4)}`", $"B has more for the first time after {kq} years." },
                Show = Look("Work out both amounts for a few values of n, and look for the change.", pq, sq, cq, 1, Math.Max(Simple(pq, sq / 100, Years), Compound(pq, cq / 100, Years))),
                Prove = Look($"Drag the green grip between year {kq - 1} and year {kq}, and read both accounts.", pq, sq, cq, kq, Math.Max(Simple(pq, sq / 100, Years), Compound(pq, cq / 100, Years)), false)
            });
        }
    }
}
