using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// A balance that weighs two offers in rands. Every payment on a loan lands in a pan: blue coins pay the loan back, and red
    /// coins are interest. The short loan is heavier at first, and the long loan is heavier at the end.
    /// </summary>
    public class LoanOffers : MathsActivity
    {
        const string InkA = "C4B5FD", InkB = "FBBF24", Purple = "6D28D9", Brown = "92400E", Blue = "2563EB", Red = "DC2626", Green = "15803D"; const double Size = 1.45, Pivot = 3.3 * Size, Arm = 2.6 * Size, Floor = 1.86 * Size, Jump = 0.5;
        static readonly int[] Times = { 1, 2, 4, 12 }; static readonly string[] Words = { "annually", "half-yearly", "quarterly", "monthly" };
        static string Often(int m) => Words[Array.IndexOf(Times, m)];

        enum Way { Loan, Grow, Fixed }
        /// <summary>One offer. A loan is paid back with N equal payments, an amount can grow for N months, or everything is known at once.</summary>
        class Offer
        {
            public string Name = "", Line1 = "", Line2 = "", Word = "Interest"; public Way Way; public double P, Rate, Extra; public int N, M = 12; public bool Saves, Secret;
            public double Pay => Cents(Instalment(P, Rate / 12, N));
            /// <summary>The part of the loan that is paid back after t months, or the money that was put in.</summary>
            public double Own(int t) => Way != Way.Loan || t >= N ? P : P - Balance(P, Rate / 12, Instalment(P, Rate / 12, N), t);
            public double Interest(int t) => Way == Way.Fixed ? Extra : Way == Way.Grow ? Compound(P, Rate / M, Math.Min(t, N) * M / 12) - P : t >= N ? N * Pay - P : t * Pay - Own(t);
            public double All(int t) => Own(t) + Interest(t);
            public string First => Way == Way.Loan ? $"{Percent(Rate)} p.a., {N} months" : Way == Way.Grow ? $"{Percent(Rate)} p.a." : Line1;
            public string Second => Way == Way.Loan ? (Secret ? "? a month" : $"{Rand(Pay)} a month") : Way == Way.Grow ? "compounded " + Often(M) : Line2;
            public string Sum(string ink) => Way == Way.Loan ? $"`{Ink(ink, N + " * " + Fixed(Pay, 2))} - {Num(P)} = {Fixed(Interest(N), 2)}`" : Way == Way.Grow ? $"`{Num(P)}(1 + {Ink(ink, FinanceSums.Rate(Rate) + "/" + M)})^{Ink(ink, (N * M / 12).ToString())} = {Fixed(All(N), 2)}`" : Rand(All(N));
        }

        readonly Offer[][] rounds = new Offer[3][]; Offer a, b; int round, shorter; bool weighed, playing, free, hide; double shown, tilt; readonly bool[] kept = new bool[3];
        Prop balance; FinanceStacks[] own, more; Sign[] name, first, second, sum; LabChoice guess; LabSlider rate, month; Reading readA, readB;

        public override string Id => "loan-offers";
        public override string Title => "Weigh the offers";
        public override string Topic => MathsTopic.Finance;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Compare two offers of a loan or an investment, and choose the better one. Find the total interest, and see why the smallest monthly payment is not always the cheapest loan.";
        public override string[] Method => new[]
        {
            "Sibongile owns a bakery, and needs money for a new oven. Two lenders make an offer. Read both offers, and choose the one that you think is better.",
            "Press Weigh the offers. Every payment falls into a pan. Blue coins pay the loan back, and red coins are interest.",
            "Move the months back and forward. Which pan is heavier in the first years, and which one at the end? Record the result.",
            "In round 2, the short loan has the higher rate. How high can that rate be before the short loan costs more?",
            "In round 3, Sibongile invests money. Now the green coins are interest that Sibongile earns."
        };
        public override string Model => "The scale only counts rands. It does not show that a rand today can buy more than a rand in five years. Real loans also have fees and insurance, and a lender may change the rate.";
        public override string[] DataSheet => new[] { "`P = (x(1 - (1 + i)^(-n)))/i`", "`A = P(1 + i)^n`", "`1 + i_(\"eff\") = (1 + i_(\"nom\")/m)^m`" };

        double Pick(double from, double step, int count) => from + step * Random.Next(count);

        protected override void Build()
        {
            Scene.Room = "FinanceStreet"; balance = Scene.Add("TrigonometryBalance", 0, Pivot, 0); balance.Scale = Size;
            own = new[] { new FinanceStacks(Scene, Blue), new FinanceStacks(Scene, Blue) }; more = new[] { new FinanceStacks(Scene, Red), new FinanceStacks(Scene, Red) };
            Sign[] Two(double y, double px, string c = null) => new[] { -1, 1 }.Select(s => { var t = Scene.Label("", s * Arm, y, -1.9, 0.2, c ?? (s < 0 ? Purple : Brown)); t.Pixels = px; return t; }).ToArray();
            name = Two(1.08, 16); first = Two(0.56, 14, "0F172A"); second = Two(0.08, 14, "0F172A"); sum = Two(0, 14.5, "0F172A");
            MakeRounds();
            guess = Choice("guess", "Which offer is better for Sibongile?", new[] { "Offer A", "Offer B" }, Say); guess.Index = -1; guess.Visible = () => !free; guess.Enabled = () => !weighed && !playing;
            Button("weigh", "Weigh the offers", () => { playing = true; shown = 0; Message = round < 2 ? "Watch the pans, month by month. Which one is heavier in the first years?" : "Watch the interest grow in both pans."; }, true).Visible = () => !free && guess.Index >= 0 && !weighed && !playing;
            rate = Slider("rate", "Interest rate of the short loan", 5, 36, Jump, 15, "% p.a.", () => { if (round == 1 && !free) { Short.Rate = rate.Value / 100; playing = false; shown = Longest; month.Value = shown; Say(); } }); rate.Format = v => $"{Num(v)}% p.a."; rate.Visible = () => !free && round == 1 && weighed && !kept[1];
            month = Slider("month", "Look at the scale after", 0, 84, 1, 0, "", () => shown = Math.Min(month.Value, Longest)); month.Format = v => $"{Num(Math.Min(v, Longest))} months"; month.Visible = () => !free && weighed;
            Button("next", "Next round", () => { round++; Begin(); }, true).Visible = () => !free && kept[round] && round < 2;
            Button("back", "Back to Sibongile", Task, true).Visible = () => free;
            Read("", () => Known ? Rand(a.Interest(T)) : "?"); Read("", () => Known ? Rand(b.Interest(T)) : "?"); readA = Readings[0]; readB = Readings[1];
            Formula = () => Known && T >= Longest ? $"{Joined(a, InkA)} | {Joined(b, InkB)}" : a.Way == Way.Loan || b.Way == Way.Loan ? "`P = (x(1 - (1 + i)^(-n)))/i`" : a.Way == Way.Grow ? "`A = P(1 + i)^n`" : "Which one costs less?";
            Table.Columns = new[] { new Column("Offer A"), new Column("Offer B"), new Column("Interest, A", "R"), new Column("Interest, B", "R") };
            Begin(); Ask();
        }

        /// <summary>A short name and its sum in one formula, so that they stay on one line.</summary>
        static string Joined(Offer o, string ink) => o.Way == Way.Fixed ? $"{o.Name}: {o.Sum(ink)}" : $"`\"{o.Name.Substring(o.Name.Length - 1)}: \" " + o.Sum(ink).Substring(1);
        int Longest => Math.Max(a.N, b.N); int T => (int)Math.Floor(shown + 1e-9); bool Known => !hide && (free || weighed || playing);
        Offer Short => rounds[1][shorter]; Offer Long => rounds[1][1 - shorter];

        void MakeRounds()
        {
            double p = 1000 * Random.Next(50, 131), r = Pick(0.11, 0.005, 9); var (n, s) = new[] { (72, 36), (60, 36), (60, 24), (72, 48), (84, 48) }[Random.Next(5)]; int left = Random.Next(2);
            Offer Loan(int i, double yearly, int months) => new Offer { Name = "Offer " + "AB"[i], Way = Way.Loan, P = p, Rate = yearly, N = months };
            rounds[0] = Enumerable.Range(0, 2).Select(i => Loan(i, r, i == left ? n : s)).ToArray();
            double r2 = Pick(0.09, 0.005, 8); var (n2, s2) = new[] { (60, 36), (72, 48), (72, 36), (84, 48) }[Random.Next(4)]; shorter = Random.Next(2);
            do rounds[1] = Enumerable.Range(0, 2).Select(i => i == shorter ? Loan(i, r2 + Pick(0.01, 0.005, 6), s2) : Loan(i, r2, n2)).ToArray(); while (!Cheaper(Short.Rate + 0.02));
            double q = 1000 * Random.Next(15, 61), u, v, eu, ev; int m, k; do { m = 12; k = new[] { 1, 2, 4 }[Random.Next(3)]; u = Pick(0.07, 0.0025, 17); v = u + Pick(0.0005, 0.0005, 14); eu = Compound(1, u / m, m); ev = Compound(1, v / k, k); } while (Math.Abs(eu - ev) < 0.0008 || Math.Abs(eu - ev) > 0.004);
            bool monthly = Random.Next(2) == 0; Offer Saving(int i, bool often) => new Offer { Name = "Offer " + "AB"[i], Way = Way.Grow, Saves = true, P = q, Rate = often ? u : v, M = often ? m : k, N = 60 };
            rounds[2] = new[] { Saving(0, monthly), Saving(1, !monthly) };
        }

        void Begin() { weighed = playing = false; guess.Index = -1; Task(); }
        void Task() { free = hide = playing = false; a = rounds[round][0]; b = rounds[round][1]; if (round == 1) rate.Value = Math.Round(Short.Rate * 100, 6); shown = month.Value = weighed ? Longest : 0; Say(); }

        /// <summary>The offer that is better for Sibongile: the loan that costs less, or the investment that earns more.</summary>
        Offer Better => a.All(Longest) > b.All(Longest) == a.Saves ? a : b;
        static double Cost(Offer o, double yearly) => o.N * Cents(Instalment(o.P, yearly / 12, o.N));
        bool Cheaper(double yearly) => Cost(Short, yearly) < Cost(Long, Long.Rate); bool AtLimit => Cheaper(Short.Rate) && !Cheaper(Short.Rate + Jump / 100);

        void Say()
        {
            if (free) return; string gap = R(Math.Abs(a.All(Longest) - b.All(Longest)));
            if (kept[round]) { Message = round < 2 ? "Recorded. Press Next round." : "All three rounds are done. Compare them in your table, and answer the questions."; return; }
            if (!weighed)
            {
                Message = (round == 0 ? $"Round 1. Sibongile borrows {R(a.P)} for an oven. Both lenders ask the same rate." : round == 1 ? $"Round 2. Two other lenders offer the same {R(a.P)}. {Long.Name} has the lower rate." : $"Round 3. Now Sibongile invests {R(a.P)} for 5 years.")
                    + (guess.Index < 0 ? " Which offer is better in the end? Choose one." : " Now weigh the offers."); return;
            }
            if (round == 1)
            {
                Message = AtLimit ? $"At {Percent(Short.Rate)}, the short loan still costs less, but not with {Num(Jump)}% more. Record it." : Cheaper(Short.Rate) ? $"The short loan costs {gap} less. Raise its rate in steps of {Num(Jump)}%. What is the highest rate at which it still costs less?" : $"Now the short loan costs {gap} more. That rate is too high."; return;
            }
            Message = (Better == (guess.Index == 0 ? a : b) ? "You chose well. " : "Look again. ") + (round == 0 ? $"{Better.Name} costs {gap} less, although its monthly payment is higher. Move the months, then record it." : $"{Better.Name} earns {gap} more. In an investment, the heavier pan is the better one. Record it.");
        }

        protected override void Tick(double dt)
        {
            // Look straight at the balance, a little from above, and step back just far enough to see all of it.
            bool phone = Scene.ScreenWide < 500; double w = Scene.ScreenWide, h = Scene.ScreenHigh, unit = Math.Max(11.5 / Math.Max(60, w - 16), 6.0 / Math.Max(60, h - 150)); Scene.Look(0, 2.62 - (phone ? 13 : 8) * unit, 0, unit * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), 0, 6);
            if (playing) { shown = Math.Min(Longest, shown + dt * 13); month.Value = Math.Floor(shown); if (shown >= Longest) { playing = false; weighed = true; Say(); } }
            readA.Name = $"{a.Word}: {a.Name}"; readB.Name = $"{b.Word}: {b.Name}";
            bool still = !Known; double wa = still ? 1 : a.All(T), wb = still ? 1 : b.All(T), part = (wa - wb) / Math.Max(1, Math.Max(wa, wb)), goal = Math.Abs(wa - wb) < 0.005 ? 0 : Math.Sign(part) * (2.2 + 7.3 * (1 - Math.Exp(-9 * Math.Abs(part))));
            tilt = dt > 0 ? tilt + (goal - tilt) * (1 - Math.Exp(-5 * dt)) : goal; if (Math.Abs(tilt - goal) < 0.004) tilt = goal; double turn = tilt * Math.PI / 180, dy = -2.6 * Math.Sin(turn), dx = 2.6 * (1 - Math.Cos(turn));
            balance["Beam"].Turn = new V3(0, 0, tilt); balance["PanLeft"].Move = new V3(dx, dy, 0); balance["PanRight"].Move = new V3(-dx, -dy, 0); double tall = 1.3 / Math.Max(a.P, b.P);
            for (int s = 0; s < 2; s++)
            {
                var o = s == 0 ? a : b; double side = s == 0 ? -1 : 1, x = side * (Arm - dx * Size), y = Pivot - Floor - side * dy * Size + 0.03; bool ready = o.Way != Way.Loan && !still, asked = hide;
                double blue = still && !asked && o.Way == Way.Loan ? 0 : asked ? o.P : o.Own(T), red = still ? 0 : o.Interest(T); if (hide && o.Way == Way.Fixed && o.Extra == 0) red = 0;
                own[s].At = more[s].At = new V3(x, y, 0); own[s].Clear(); more[s].Clear(); own[s].Coins(-0.6, 0, 0.55, 0, blue * tall, 0.11); more[s].Coins(0.6, 0, 0.55, 0, Math.Min(1.8, red * tall), 0.11); more[s].Colour = o.Saves ? Green : Red; own[s].Draw(); more[s].Draw();
                // The lines of an offer stand below the pan, and never leave a narrow screen. There, a long formula needs room: the name and the rate share a line.
                bool one = phone && o.Way == Way.Grow; name[s].Text = one ? $"{o.Name}: {o.First}" : o.Name; first[s].Text = o.First; second[s].Text = o.Second; first[s].Visible = o.First != "" && !one; second[s].Visible = o.Second != "";
                double line = 20.5 * unit, put = side * Math.Min(Arm, (w / 2 - 84) * unit), top = phone ? 1.12 : 1.04; name[s].At = new V3(put, top, -1.9); first[s].At = new V3(put, top - line, -1.9); second[s].At = new V3(put, top - (one ? 1 : 2) * line, -1.9); name[s].Pixels = one ? 14 : 16; first[s].Pixels = second[s].Pixels = phone ? 13 : 14;
                sum[s].At = new V3(x, y + 1.98, -0.9); sum[s].Visible = asked || !still || o.Way == Way.Grow; sum[s].Text = asked ? (o.Way == Way.Fixed && o.Extra == 0 ? R(o.P) : $"{R(o.P)} + ?") : still ? R(o.P) : o.Way == Way.Loan && !free ? $"{R(o.All(T))} paid" : R(o.All(T));
            }
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to Sibongile first."; return null; }
            if (kept[round]) { Message = "You recorded this round already."; return null; }
            if (!weighed) { Message = "Choose an offer, and weigh them first."; return null; }
            if (round == 1 && !AtLimit) { Message = $"First find the highest rate, in steps of {Num(Jump)}%, at which the short loan still costs less."; return null; }
            kept[round] = true; Say(); Cell Terms(Offer o) => o.Way == Way.Loan ? $"{Percent(o.Rate)}, {o.N} months, {Rand(o.Pay)} each" : $"{Percent(o.Rate)}, {Often(o.M)}";
            return new[] { Terms(a), Terms(b), Cents(a.Interest(Longest)), Cents(b.Interest(Longest)) };
        }

        // ---- the questions
        Action Look(string say, Offer left, Offer right, bool hidden = true) => () => { free = true; playing = false; hide = hidden; a = left; b = right; shown = Longest; Message = say; };

        void Ask()
        {
            // The instalment times the number of payments is the same with a rounded and an unrounded instalment, so both are right.
            Offer Loan(string called, double p, double yearly, int n, bool secret = false) => new Offer { Name = called, Way = Way.Loan, P = p, Rate = yearly, N = n, Secret = secret };
            bool Even(Offer o) => Math.Abs(o.Pay - Instalment(o.P, o.Rate / 12, o.N)) * o.N < 0.004;
            string who = new[] { "Thabo", "Mrs Naidoo", "Lwazi", "Mr Botha", "Karabo" }[Random.Next(5)]; Offer one, two; do { double p = 1000 * Random.Next(40, 160), r = Pick(0.105, 0.0025, 17); one = Loan("Offer A", p, r, new[] { 60, 72, 84 }[Random.Next(3)]); two = Loan("Offer B", p, r + Pick(0.005, 0.0025, 7), new[] { 24, 36, 48 }[Random.Next(3)]); } while (!Even(two) || two.Interest(99) > 0.8 * one.Interest(99));
            var hidden = Loan(two.Name, two.P, two.Rate, two.N, true); double p1 = one.P, x1 = one.Pay, x2 = two.Pay, i2 = two.Rate / 12, saved = one.N * x1 - two.N * x2; int n1 = one.N, n2 = two.N; Question pay;
            Questions.Add(new Question
            {
                Concept = "The total interest on a loan", Marks = 2, Level = 2, Ask = $"{who} borrows {R(p1)} to repair a bakkie. Offer A asks {Rand(x1)} at the end of every month for {n1 / 12} years. How much interest does {who} pay in all with Offer A?",
                Reply = Reply.Money(n1 * x1 - p1),
                Slips = { new Slip { Code = "total-of-payments", Typed = () => Rand(n1 * x1), Help = $"That is everything that {who} pays. A part of it pays back the loan itself." }, new Slip { Code = "interest-of-one-year", Typed = () => Rand(12 * x1), Help = $"That is what {who} pays in one year. Count all the payments." } },
                Working = () => new[] { $"All the payments: `{n1} * {Rand(x1)} = {Rand(n1 * x1)}`", $"Interest: `{Rand(n1 * x1)} - {Rand(p1)} = {Rand(n1 * x1 - p1)}`" },
                Show = Look("The left pan holds all the payments, and the right pan holds the money that was borrowed. The blue coins are the same.", one, new Offer { Name = "The loan", Way = Way.Fixed, P = p1, Line1 = "the money received" }), Prove = Look("The payments are heavier than the loan. The difference is the interest: the red coins.", one, new Offer { Name = "The loan", Way = Way.Fixed, P = p1, Line1 = "the money received" }, false)
            });
            Questions.Add(pay = new Question
            {
                Concept = "The payment of the other offer", Marks = 3, Level = 2, Ask = $"Offer B is for the same loan of {R(p1)}, at {Percent(two.Rate)} p.a., compounded monthly. It is paid back in {n2 / 12} years, with equal payments at the end of every month. Calculate the monthly payment.",
                Reply = Reply.Money(x2),
                Slips = { new Slip { Code = "used-future-value", Typed = () => Rand(p1 * i2 / (Math.Pow(1 + i2, n2) - 1)), Help = "That is a deposit for savings. The loan is received at the start, so use the present value formula." }, new Slip { Code = "n-in-years", Typed = () => Rand(Instalment(p1, i2, n2 / 12)), Help = "Count the monthly payments, not the years." }, new Slip { Code = "no-interest", Typed = () => Rand(p1 / n2), Help = "That is without interest." } },
                Working = () => new[] { "`P = (x(1 - (1 + i)^(-n)))/i`", $"`{Num(p1)} = (x(1 - (1 + {Rate(two.Rate)}/12)^(-{n2})))/({Rate(two.Rate)}/12)`", $"`x = {Rand(x2)}`" },
                Show = Look("Offer B has fewer payments. Its monthly payment is what you must find.", one, hidden), Prove = Look($"{n2} of these payments pay back the loan and the interest.", one, two)
            });
            Questions.Add(new Question
            {
                Concept = "What the better offer saves", Marks = 2, Level = 3, Ask = $"How much less does {who} pay in all with Offer B than with Offer A?",
                Reply = Reply.Money(saved), Follow = () => pay.Closed && pay.Got == 0 && pay.TypedValue is double v && !double.IsNaN(v) && v > 0 && n1 * x1 - n2 * v > 0 ? Reply.Money(n1 * x1 - n2 * v) : null,
                Slips = { new Slip { Code = "compared-one-month", Typed = () => Rand(x2 - x1), Help = "That compares one month only. The two loans don't have the same number of payments." }, new Slip { Code = "interest-of-one-offer", Typed = () => Rand(n2 * x2 - p1), Help = "That is the interest on Offer B. Compare it with the interest on Offer A." } },
                Working = () => new[] { $"Offer B: `{n2} * {Rand(x2)} = {Rand(n2 * x2)}`", $"`{Rand(n1 * x1)} - {Rand(n2 * x2)} = {Rand(saved)}`" },
                Show = Look("The blue coins are the same in both pans. How many red coins does each offer add?", one, hidden), Prove = Look("Offer B is lighter, although its rate and its monthly payment are higher.", one, two, false)
            });
            Questions.Add(new Question
            {
                Concept = "A small payment can cost more", Marks = 1, Level = 2, Ask = "In round 1, both loans had the same rate, but the one with the smaller monthly payment cost more in all. Why?",
                Options = new[] { "The loan falls slowly, so there is interest to pay for more months, on a larger balance", "A lender always asks a higher rate for a longer loan", "A smaller payment has no interest in it, so the interest is added at the end", "The money that was borrowed is more" },
                Why = "Interest is worked out on what is still owed. With small payments, much is still owed for a long time.",
                Slips = { new Slip { Option = 1, Code = "rate-not-term", Help = "Look at the two rates in round 1. Were they different?" }, new Slip { Option = 2, Code = "interest-at-the-end", Help = "Move the months. Red coins fall into both pans from the first month." }, new Slip { Option = 3, Code = "loan-is-more", Help = "Compare the blue coins at the end." } },
                Show = Look("This is round 1. Compare the blue coins, and then the red coins.", rounds[0][0], rounds[0][1], false)
            });

            Offer u, v; double eu, ev; do { double r = Pick(0.14, 0.0025, 33); int k = Random.Next(2) == 0 ? 2 : 4; u = new Offer { Name = "Lender P", Way = Way.Grow, P = 1000, N = 12, Rate = r, M = 12 }; v = new Offer { Name = "Lender Q", Way = Way.Grow, P = 1000, N = 12, Rate = r + Pick(0.001, 0.001, 24), M = k }; eu = 100 * Compound(1, u.Rate / u.M, u.M) - 100; ev = 100 * Compound(1, v.Rate / v.M, v.M) - 100; } while (Math.Abs(eu - ev) < 0.15);
            var low = eu < ev ? u : v; double el = Math.Min(eu, ev), eh = Math.Max(eu, ev); string Eff(Offer o, double e) => $"{o.Name}: `(1 + {Rate(o.Rate)}/{o.M})^{o.M} - 1 = {Num(e / 100, 4)}...`, so {Fixed(e, 2)}%";
            Questions.Add(new Question
            {
                Concept = "Loans with different compounding", Marks = 3, Level = 3, Unit = "%", Ask = $"Lender P asks {Percent(u.Rate)} p.a., compounded monthly. Lender Q asks {Percent(v.Rate)} p.a., compounded {Often(v.M)}. You want to borrow at the lower effective rate. Calculate that effective annual rate, as a percentage rounded to TWO decimals.",
                Reply = Reply.Rounded(el, 2),
                Slips = { new Slip { Code = "higher-effective-rate", Typed = () => Fixed(eh, 2), Help = "That is one of the two effective rates. Is it the better one for somebody who borrows?" }, new Slip { Code = "rate-of-one-period", Typed = () => Fixed(100 * u.Rate / 12, 2), Help = "That is the rate for one month. How much interest is there after 12 months?" }, new Slip { Code = "nominal-again", Typed = () => Fixed(100 * Math.Min(u.Rate, v.Rate), 2), Help = "That is a nominal rate. Work out the effective rate of both lenders." } },
                Working = () => new[] { "`1 + i_(\"eff\") = (1 + i_(\"nom\")/m)^m`", Eff(u, eu), Eff(v, ev), $"{low.Name} is better: {Fixed(el, 2)}%" },
                Show = Look("Each pan starts with R1 000 that is owed. How much interest is added in one year?", u, v), Prove = Look("This is one year of interest on R1 000. For a loan, the lighter pan is the better one.", u, v, false)
            });

            double cash = 100 * Random.Next(60, 200) - 1, deposit = Math.Round(cash / 1000) * 100, fee = 57 + 3 * Random.Next(0, 5); int n6 = new[] { 18, 24, 30, 36 }[Random.Next(4)]; double x6 = Math.Ceiling(Instalment(cash - deposit, Pick(0.18, 0.01, 7) / 12, n6)), all = deposit + n6 * (x6 + fee);
            var (thing, town) = new[] { ("a fridge", "Polokwane"), ("a washing machine", "Gqeberha"), ("a lounge suite", "Mbombela"), ("a laptop", "Kimberley") }[Random.Next(4)]; Offer Shop() => new Offer { Name = "Month by month", Way = Way.Fixed, Word = "Extra", P = cash, Extra = all - cash, Line1 = $"{R(deposit)} deposit", Line2 = $"{n6} payments and fees" }; var buy = new Offer { Name = "Cash", Way = Way.Fixed, Word = "Extra", P = cash, Line1 = "one payment" };
            Questions.Add(new Question
            {
                Concept = "The real cost of an advert", Marks = 3, Level = 2, Ask = $"A shop in {town} sells {thing} for {R(cash)} cash. The advert says: \"Only {R(x6)} a month!\" Then you pay a deposit of {R(deposit)}, and {n6} monthly payments of {R(x6)}. In the small print, a service fee of {R(fee)} is added to every payment. How much more than the cash price do you pay in all?",
                Reply = Reply.Money(all - cash),
                Slips = { new Slip { Code = "forgot-the-fee", Typed = () => Rand(all - n6 * fee - cash), Help = "Read the small print. What is added to every payment?" }, new Slip { Code = "forgot-the-deposit", Typed = () => Rand(all - deposit - cash), Help = "The deposit is also money that you pay." }, new Slip { Code = "one-fee-only", Typed = () => Rand(all - (n6 - 1) * fee - cash), Help = "The service fee is there every month, not only once." }, new Slip { Code = "total-of-payments", Typed = () => Rand(all), Help = "That is everything that you pay. Compare it with the cash price." } },
                Working = () => new[] { $"Every month: `{R(x6)} + {R(fee)} = {R(x6 + fee)}`", $"In all: `{R(deposit)} + {n6} * {R(x6 + fee)} = {R(all)}`", $"`{R(all)} - {R(cash)} = {R(all - cash)}`" },
                Show = Look("On the left is the cash price. What must you add up for the right pan?", buy, Shop()), Prove = Look("The red coins are the interest and the fees.", buy, Shop(), false)
            });

            double p7 = 1000 * Random.Next(50, 121), r7 = Pick(0.115, 0.005, 8); Offer A = Loan("Offer A", p7, r7, 72), B = Loan("Offer B", p7, r7 + 0.005, 48), C = Loan("Offer C", p7, r7 + 0.01, 30); double most = Math.Round((0.55 * B.Pay + 0.45 * C.Pay) / 50) * 50; string buyer = new[] { "Nomsa", "Mr Dlamini", "Chantel", "Ayanda" }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "The best offer that you can afford", Marks = 2, Level = 3, Ask = $"{buyer} needs a loan of {R(p7)}, and can pay at most {R(most)} a month. Offer A is 72 payments of {Rand(A.Pay)}. Offer B is 48 payments of {Rand(B.Pay)}. Offer C is 30 payments of {Rand(C.Pay)}. {buyer} chooses the offer with the least interest that is not too much for a month. Calculate the total interest on that offer.",
                Reply = Reply.Money(48 * B.Pay - p7),
                Slips = { new Slip { Code = "smallest-payment", Typed = () => Rand(72 * A.Pay - p7), Help = $"{buyer} can pay this offer, but is there a cheaper one that is not too much for a month?" }, new Slip { Code = "cannot-afford-it", Typed = () => Rand(30 * C.Pay - p7), Help = $"This offer has the least interest. But compare its monthly payment with what {buyer} can pay." }, new Slip { Code = "total-of-payments", Typed = () => Rand(48 * B.Pay), Help = "That is the total of the payments. How much of it is interest?" } },
                Working = () => new[] { $"Offer C is too much for a month: {Rand(C.Pay)} is more than {R(most)}.", $"Offer A: `72 * {Rand(A.Pay)} - {R(p7)} = {Rand(72 * A.Pay - p7)}`", $"Offer B: `48 * {Rand(B.Pay)} - {R(p7)} = {Rand(48 * B.Pay - p7)}`, which is less" },
                Show = Look($"Offers A and C are on the scale, and Offer B is not. Which of the three payments are not more than {R(most)}?", A, C), Prove = Look($"Offer B costs less than Offer A. Offer C has less interest still, but {buyer} can't pay it every month.", A, B, false)
            });
        }
    }
}
