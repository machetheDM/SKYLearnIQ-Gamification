using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// Where the annuity formulae put the money. The P formula lands one period before the first payment, and the F formula lands
    /// on the last payment. The learner guesses the landing place, and then drags the tower to the date on which the money is needed.
    /// This solves late starts, payments that start now, and payments that stop early.
    /// </summary>
    public class PaymentDates : MathsActivity
    {
        const string InkX = "7DB4FF", InkI = "FBBF24", InkN = "4ADE9C", InkK = "C4B5FD", Blue = "2563EB", Teal = "0D9488", Orange = "F97316", Purple = "7C3AED"; const int Long = 12;
        class Plan { public double X, I; public int First, N, End, Per = 1, Every = 1; public double Need; public bool P; public string Story = ""; public double Land => P ? First - 1 : First + N - 1; public double Value => P ? Present(X, I / Per, N) : FinanceSums.Future(X, I / Per, N); public double At(double t) => Value * Math.Pow(1 + I / Per, t - Land); }
        Plan[] rounds; Plan now; int round; bool dropped, free, hide, unknown; double tower; readonly HashSet<int> kept = new HashSet<int>();
        FinanceGraph graph; FinanceStacks pays, high; Prop flag, person; Name nameTower, nameNeed, nameLand; LabSlider guess, move, first, count; LabChoice kind; Handle gripFlag, gripTower;

        public override string Id => "payment-dates";
        public override string Title => "Where does the formula put the money?";
        public override string Topic => MathsTopic.Finance;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "The annuity formulae work only for certain dates. Find the date on which each formula gives its answer, and then carry the money to the date that you need.";
        public override string[] Method => new[]
        {
            "The small stacks are equal payments. One of the two formulae turns all of them into one tower.",
            "Guess the year in which the tower lands, and put the orange flag there. Then press Use the formula.",
            "Drag the tower to the person, who needs the money on another date. The bracket at the end of the formula shows how far you carried it.",
            "Do all three rounds and record them: a loan with a late first payment, savings that stop early, and savings that start today."
        };
        public override string Model => "The rounds use yearly payments and one fixed rate, so that you can see each step. Loans and savings in the questions have monthly payments, as in real life.";
        public override string[] DataSheet => new[] { "`P = (x(1 - (1 + i)^(-n)))/i`: one period before the first payment", "`F = (x((1 + i)^n - 1))/i`: on the day of the last payment", "Carry an amount `k` periods on: multiply by `(1 + i)^k`. Carry it back: `(1 + i)^(-k)`" };

        protected override void Build()
        {
            double x = 1000 * Random.Next(6, 13), i = (9 + Random.Next(0, 5)) / 100.0; int late = 3 + Random.Next(3), n1 = 5 + Random.Next(3), n2 = 5 + Random.Next(3), stop = 1 + Random.Next(2), n3 = 7 + Random.Next(4);
            rounds = new[]
            {
                new Plan { X = x, I = i, First = late, N = n1, End = Long, Need = 0, P = true, Story = $"Round 1: a loan. Kabelo gets the money today, in year 0, but he makes the first of {n1} yearly payments in year {late}. In which year does the `P` formula put the tower?" },
                new Plan { X = x, I = i, First = stop, N = n2, End = Long, Need = Long, P = false, Story = $"Round 2: savings that stop early. Kabelo saves {n2} times and then stops. He needs the money in year {Long}. In which year does the `F` formula put the tower?" },
                new Plan { X = x, I = i, First = 0, N = n3, End = Long, Need = n3, P = false, Story = $"Round 3: savings that start today. The first of {n3} deposits is made in year 0. He needs the money in year {n3}. In which year does the `F` formula put the tower?" }
            };
            graph = new FinanceGraph(Scene); pays = new FinanceStacks(Scene, Blue); high = new FinanceStacks(Scene, Teal); flag = Scene.Add("FinanceFlag"); flag["Cloth"].Colour = Orange; person = Scene.Add("FinancePerson"); person.Scale = 1.15;
            nameTower = graph.Plane.Name("", 0, 0, 90, "0F766E"); nameNeed = graph.Plane.Name("", 0, 0, 90, "5B21B6"); nameLand = graph.Plane.Name("", 0, 0, 90, "9A3412"); nameTower.Pixels = nameNeed.Pixels = nameLand.Pixels = 14;
            guess = Slider("guess", "My flag: the tower lands in year", -1, Long, 1, 6); guess.Visible = () => !dropped && !free;
            Button("drop", "Use the formula", Drop, true).Visible = () => !dropped && !free;
            move = Slider("move", "Carry the tower to year", -1, Long, 1, 0, "", () => { tower = move.Value; Hint(); }); move.Visible = () => dropped && now.Per == 1 && !hide;
            first = Slider("first", "Year of the first payment", 0, 6, 1, 1, "", Play); count = Slider("count", "`n`, the number of payments", 2, 7, 1, 6, "", Play); kind = Choice("kind", "Use the formula for", new[] { "`P`", "`F`" }, Play); first.Visible = count.Visible = kind.Visible = () => playing;
            Button("next", "Next round", () => { round++; Begin(); }, true).Visible = () => !free && round < 2 && kept.Contains(round);
            Button("play", "Try your own dates", () => { free = playing = true; Play(); }).Visible = () => !free && kept.Count == 3;
            Button("back", "Back to the rounds", () => { round = Math.Min(2, kept.Count); Begin(); }, true).Visible = () => free;
            gripFlag = graph.Plane.Grip("flag", "flag", 1, 0, (u, y) => guess.Set(Math.Round(graph.Time(u))), 0, Orange); gripTower = graph.Plane.Grip("tower", "tower", 1, 0, (u, y) => move.Set(Math.Round(graph.Time(u))), 0, Teal);
            Read("Value of the tower", () => hide || !dropped ? "?" : Rand(now.At(tower))); Read("Where it stands", () => hide || !dropped ? "?" : $"{Word} {Num(tower)}");
            Formula = () =>
            {
                string n = now.N.ToString(), i1 = now.Per == 1 ? Rate(now.I) : $"{Rate(now.I)}/{now.Per}"; if (hide || !dropped) return now.P ? "`P = (x(1 - (1 + i)^(-n)))/i`" : "`F = (x((1 + i)^n - 1))/i`";
                string body = now.P ? $"({Ink(InkX, Amount(now.X))}(1 - (1 + {Ink(InkI, i1)})^(-{Ink(InkN, n)})))/({Ink(InkI, i1)})" : $"({Ink(InkX, Amount(now.X))}((1 + {Ink(InkI, i1)})^{Ink(InkN, n)} - 1))/({Ink(InkI, i1)})"; double k = Math.Round(tower - now.Land);
                return $"`{body}{(k == 0 ? "" : $" (1 + {Ink(InkI, i1)})^({Ink(InkK, Num(k))})")}`";
            };
            Table.Columns = new[] { new Column("First payment", "year", 0), new Column("Last payment", "year", 0), new Column("Formula"), new Column("It lands in", "year", 0), new Column("Money needed in", "year", 0), new Column("Carried by", "years", 0) };
            Begin(); Ask();
        }

        bool playing; string Word => now.Per == 1 ? "year" : "month";
        void Fit() { graph.Time(now.End, now.Every, 1, now.Per == 1 ? "years" : "months", 1.4); double v = Math.Max(now.At(Math.Max(now.Need, now.Land)), now.X * 1.5) * 1.3, size = Math.Pow(10, Math.Floor(Math.Log10(v))) / 2; graph.Money(Math.Ceiling(v / size) * size); }
        void Begin() { free = playing = hide = unknown = false; now = rounds[round]; dropped = kept.Contains(round); tower = dropped ? now.Need : now.Land; move.Value = tower; Fit(); Message = dropped ? "You recorded this round. Drag the tower and watch the bracket." : now.Story; }
        void Drop()
        {
            dropped = true; tower = move.Value = now.Land; bool right = guess.Value == now.Land;
            Message = (right ? "Your flag is right. " : $"Your flag stood at year {Num(guess.Value)}. ") + (now.P ? $"The `P` formula lands in year {now.Land}: one year BEFORE the first payment. Now drag the tower to the person." : $"The `F` formula lands in year {now.Land}: on the day of the LAST payment. Now drag the tower to the person.");
        }
        void Hint() { if (free || !dropped) return; double k = tower - now.Land; if (tower == now.Need) Message = kept.Contains(round) ? "You recorded this round already." : $"The tower stands on the right date. You carried it {Num(Math.Abs(k))} {(Math.Abs(k) == 1 ? "year" : "years")} {(k < 0 ? "back" : "on")}. Record it."; }
        void Play()
        {
            if (!playing) return; hide = false; dropped = true; now = new Plan { X = rounds[0].X, I = rounds[0].I, First = (int)first.Value, N = (int)Math.Min(count.Value, Long - first.Value + 1), End = Long, P = kind.Index == 0 }; now.Need = now.P ? 0 : Long; tower = move.Value = now.Land; Fit();
            Message = now.P ? $"The first payment is in year {now.First}, so the `P` formula lands in year {now.Land}." : $"The last payment is in year {now.Land}, so the `F` formula lands there.";
        }

        protected override void Tick(double dt)
        {
            graph.Look(-9, 9, 70, now.Per > 1 && !hide && dropped ? 104 : 84); pays.Clear(); high.Clear(); double each = graph.X(1) - graph.X(0), thick = graph.Coin(out _), b = graph.Y(now.X);
            for (int k = 0; k < now.N; k++) { double u = graph.X(now.First + k) - 7; if (now.Per > 1) pays.Block(u - each * 0.32, u + each * 0.32, 0, Math.Max(0.35, b), -1.5, -1.15); else pays.Coins(u, -1.35, 0.27, 0, b, Math.Min(thick, b / 3)); }
            if (dropped && !unknown) high.Coins(graph.X(tower) - 7, -0.5, 0.4, 0, graph.Y(now.At(tower)), thick); pays.Draw(); high.Draw(); double top = graph.Y(now.At(tower));
            nameTower.Visible = dropped && !unknown; nameTower.Text = hide ? "?" : R(now.At(tower)); nameTower.To(graph.X(tower), top); person.At = graph.At(now.Need, 0, 2.0) + new V3(-0.1, 0, 0); person.Turn = new V3(0, now.Need > now.Land ? 180 : 0, 0);
            nameNeed.Text = now.P ? "loan: today" : "money needed"; nameNeed.To(Math.Min(12.4, Math.Max(1.7, graph.X(now.Need))), 2.05); bool flying = !dropped && !free; flag.Visible = !free; flag.At = graph.At(guess.Value, 0, flying ? 0.6 : 0.9); flag.Scale = flying ? 3.2 : 1.6;
            nameLand.Visible = flying; nameLand.Text = "my flag"; nameLand.To(graph.X(guess.Value) + 0.3, 3.3);
            graph.Front(gripFlag, guess.Value, 0.7); graph.Front(gripTower, tower, 1.0); gripFlag.Visible = flying; gripTower.Visible = move.Visible();
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the rounds first."; return null; }
            if (!dropped) { Message = "Put your flag down, and press Use the formula."; return null; }
            if (tower != now.Need) { Message = "Drag the tower to the person first."; return null; }
            if (!kept.Add(round)) { Message = "You recorded this round already."; return null; }
            Message = round < 2 ? "Recorded. Go to the next round." : "Three rounds are done. Answer the questions, or try your own dates.";
            return new Cell[] { (double)now.First, (double)(now.First + now.N - 1), now.P ? "`P`" : "`F`", now.Land, now.Need, now.Need - now.Land };
        }

        // ---- the questions
        Action Look(string say, Plan plan, double at, bool hidden = true, bool noTower = false) => () => { free = true; playing = false; now = plan; hide = hidden; unknown = noTower; dropped = true; tower = at; Fit(); Message = say; };

        void Ask()
        {
            string w = "(1 + i)"; var some = new Plan { X = 9000, I = 0.1, First = 1, N = 8, End = Long, Need = 0, P = true };
            Questions.Add(new Question
            {
                Concept = "Where the P formula comes from", Marks = 3, Level = 3, Ask = "Each payment is carried back to the day of the loan. Put the lines in the right order to show where the formula for `P` comes from. Leave out the lines that are wrong.",
                Steps = new Steps
                {
                    Lines = new[] { $"`P = x{w}^(-1) + x{w}^(-2) + ... + x{w}^(-n)`", $"`\"Geometric series with\" a = x{w}^(-1) \"and\" r = {w}^(-1)`", $"`P = (x{w}^(-1)(1 - {w}^(-n)))/(1 - {w}^(-1))`", $"`P = (x(1 - {w}^(-n)))/({w} - 1)`", $"`P = (x(1 - {w}^(-n)))/i`" },
                    Extra = new[] { $"`P = x + x{w}^(-1) + ... + x{w}^(-n)`", $"`\"Geometric series with\" a = x \"and\" r = {w}`" }
                },
                Why = $"The first payment is made one period after the loan, so it is carried back one period. In the fourth line, the top and the bottom are multiplied by `{w}`.",
                Show = Look("The first payment stands one year after the loan. How far must each payment go back?", some, 0)
            });

            int g = Random.Next(4, 8), years = Random.Next(3, 7), n = 12 * years; double loan = 5000 * Random.Next(16, 60), rate = Math.Round((10 + 0.5 * Random.Next(0, 13)) / 100, 4), i = rate / 12, later = loan * Math.Pow(1 + i, g - 1), pay = Instalment(later, i, n); string who = new[] { "Naledi", "Mr Smit", "Thandeka", "Yusuf", "Mpho" }[Random.Next(5)];
            var late = new Plan { X = pay, I = rate, First = g, N = n, End = 12 * (years + 1), Per = 12, Every = 12, Need = 0, P = true };
            Questions.Add(new Question
            {
                Concept = "The landing place", Marks = 1, Level = 2, Ask = $"{who} gets a loan. The first monthly payment is made exactly {g} months after the loan. For which month does the `P` formula give the amount that is owed?",
                Reply = Reply.Exact($"{g - 1}"), Slips = { new Slip { Code = "first-payment", Typed = () => $"{g}", Help = "The formula lands one period before the first payment." }, new Slip { Code = "day-of-loan", Typed = () => "0", Help = "That is true only if the first payment is made after one month." } },
                Working = () => new[] { $"One month before the first payment: `{g} - 1 = {g - 1}`" },
                Show = Look("Remember round 1. Where did the tower land?", late, g - 1, true, true)
            });
            Questions.Add(new Question
            {
                Concept = "A loan with a late first payment", Marks = 4, Level = 3, Ask = $"{who} borrows {R(loan)} at {Percent(rate)} p.a., compounded monthly. The loan is paid off with {n} equal monthly payments. The first one is made {g} months after the loan. Calculate the monthly payment.",
                Reply = Reply.Money(pay),
                Slips = { new Slip { Code = "ignored-late-start", Typed = () => Rand(Instalment(loan, i, n)), Help = "The loan earns interest for the bank before the payments start." }, new Slip { Code = "one-month-too-many", Typed = () => Rand(Instalment(loan * Math.Pow(1 + i, g), i, n)), Help = $"You carried the loan to month {g}. The formula lands one month before the first payment." } },
                Working = () => new[] { $"The formula lands in month {g - 1}. The loan has grown to `{Num(loan)}(1 + {Rate(rate)}/12)^{g - 1} = {Rand(later)}`", $"`{Rand(later)} = (x(1 - (1 + {Rate(rate)}/12)^(-{n})))/({Rate(rate)}/12)`", $"`x = {Rand(pay)}`" },
                Show = Look($"The first payment is in month {g}. Carry the loan to the month where the formula lands.", late, 0), Prove = Look($"In month {g - 1}, the loan has grown to this tower. It is the value of all the payments.", late, g - 1, false)
            });

            int a = Random.Next(2, 6), wait = Random.Next(2, 6); double x4 = 100 * Random.Next(6, 25), r4 = Math.Round((7 + 0.3 * Random.Next(0, 13)) / 100, 4), f = FinanceSums.Future(x4, r4 / 12, 12 * a), end = f * Math.Pow(1 + r4 / 12, 12 * wait);
            var early = new Plan { X = x4, I = r4, First = 1, N = 12 * a, End = 12 * (a + wait), Per = 12, Every = a + wait > 7 ? 24 : 12, Need = 12 * (a + wait), P = false }; if (early.Every == 24 && early.End % 24 != 0) early.Every = 12;
            Questions.Add(new Question
            {
                Concept = "Savings that stop early", Marks = 4, Level = 3, Ask = $"Lwazi saves {R(x4)} at the end of every month for {a} years. Then Lwazi stops, but leaves the money in the account for {wait} more years. The account pays {Percent(r4)} p.a., compounded monthly. How much is in the account at the end of all the years?",
                Reply = Reply.Money(end),
                Slips = { new Slip { Code = "forgot-waiting-time", Typed = () => Rand(f), Help = $"That is the amount on the day of the last deposit. It then earns interest for {wait} more years." }, new Slip { Code = "never-stopped", Typed = () => Rand(FinanceSums.Future(x4, r4 / 12, 12 * (a + wait))), Help = $"There are deposits for only {a} years." }, new Slip { Code = "years-for-months", Typed = () => Rand(f * Math.Pow(1 + r4 / 12, wait)), Help = "Count the waiting time in months." } },
                Working = () => new[] { $"After {12 * a} deposits: `({Num(x4)}((1 + {Rate(r4)}/12)^{12 * a} - 1))/({Rate(r4)}/12) = {Rand(f)}`", $"It waits for `12 * {wait} = {12 * wait}` months:", $"`{Rand(f)}(1 + {Rate(r4)}/12)^{12 * wait}`", $"`= {Rand(end)}`" },
                Show = Look("The formula lands on the last deposit. How far away is the person?", early, 12 * a), Prove = Look("The tower was carried to the end.", early, 12 * (a + wait), false)
            });

            double x5, r5, need; int n5; do { x5 = 50 * Random.Next(16, 60); r5 = Math.Round((6 + 0.3 * Random.Next(0, 16)) / 100, 4); need = 5000 * Random.Next(8, 41); n5 = (int)Math.Ceiling(Exactly(x5, r5, need)); } while (n5 < 26 || n5 > 80 || n5 - Exactly(x5, r5, need) < 0.12 || n5 - Exactly(x5, r5, need) > 0.88);
            var deposits = new Plan { X = x5, I = r5, First = 1, N = n5, End = 12 * (int)Math.Ceiling(n5 / 12.0 + 0.2), Per = 12, Every = 12, P = false }; deposits.Need = n5;
            Questions.Add(new Question
            {
                Concept = "The number of deposits", Marks = 4, Level = 3, Unit = "deposits", Ask = $"Zodwa deposits {R(x5)} at the end of every month. The account pays {Percent(r5)} p.a., compounded monthly. How many deposits are needed to have at least {R(need)}?",
                Reply = Reply.Rounded(n5, 0),
                Slips = { new Slip { Code = "rounded-down", Typed = () => $"{n5 - 1}", Help = "With that many deposits there is a little less than is needed." }, new Slip { Code = "no-interest", Typed = () => $"{Math.Ceiling(need / x5)}", Help = "That is without interest." }, new Slip { Code = "used-present-value", Typed = () => $"{Math.Max(1, Math.Ceiling(need * r5 / 12 / x5 < 1 ? Payments(need, r5 / 12, x5) : 999))}", Help = "The money is needed at the end, so use the `F` formula." } },
                Working = () => new[] { $"`{Num(need)} = ({Num(x5)}((1 + {Rate(r5)}/12)^n - 1))/({Rate(r5)}/12)`", $"`(1 + {Rate(r5)}/12)^n = ({Num(need)} * {Rate(r5)}/12)/{Num(x5)} + 1 = {Num(1 + need * r5 / 12 / x5, 4)}...`", $"`n = (log {Num(1 + need * r5 / 12 / x5, 4)}...)/(log(1 + {Rate(r5)}/12)) = {Num(Exactly(x5, r5, need), 2)}`", $"So {n5} deposits." },
                Show = Look($"Every deposit is {R(x5)}. The number of blocks in the scene is not the answer.", new Plan { X = x5, I = r5, First = 1, N = 12, End = 84, Per = 12, Every = 12, Need = 84, P = false }, 12, true, true), Prove = Look($"After {n5} deposits there is enough for the first time.", deposits, n5, false)
            });
        }
        static double Exactly(double x, double yearly, double f) => Math.Log(f * yearly / 12 / x + 1) / Math.Log(1 + yearly / 12);
    }
}
