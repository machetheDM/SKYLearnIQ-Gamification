using System;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// The price of a set of marimbas goes up every year. Each price column is the price of the first year in grey, with the rise on top in
    /// orange. Beside it stands the money of the band: its own money in blue, the interest in green and a bonus in yellow.
    /// </summary>
    public class MarimbaPrice : MathsProblem
    {
        const string InkP = "7DB4FF", InkI = "FBBF24", InkN = "4ADE9C", Grey = "64748B", PaleGrey = "C9D0DA", Orange = "EA7A17", PaleOrange = "F8D3AE", Blue = "2563EB", PaleBlue = "A9C4F2", Green = "16A34A", PaleGreen = "A6DDB9", Gold = "EAB308", PaleGold = "F7E3A1";
        const double LastX = 10.2; const int DoubleAxis = 15, RaceAxis = 12;
        int ago, years, twice, race; double past, now, rise, have, simple, bonus, bank;      // rise: the expected rate; bonus: a part of all the money; twice, race: the answers of 1.5 and 1.6
        double Before => Math.Pow(now / past, 1.0 / ago) - 1; double Price => Compound(now, rise, years); double Club => Simple(have, simple, years) * (1 + bonus); double Rates => 2 * (Math.Pow(Price / have, 1.0 / (2 * years)) - 1);
        double DoubleN => Math.Log(2) / Math.Log(1 + rise); double RaceN => Math.Log(now / have) / Math.Log((1 + bank) / (1 + rise));
        FinanceGraph graph; FinanceStacks[] all; FinanceStacks first, firstLater, more, moreLater, own, ownLater, interest, interestLater, extra, extraLater; Curve line; Prop marimba; LabChoice view; LabSlider year; Handle grip; Name nameLine, tagPrice, tagMoney, tagPast; Question before, cost, club, match, doubles, wait;

        public override string Id => "exam-finance-price-rise";
        public override string Title => "The price keeps rising";
        public override string Topic => MathsTopic.Finance;
        public override string Aim => "A school band saves for a set of marimbas, but the price goes up every year. Find rates, amounts and times when a price and savings grow together.";
        public override string[] Problem => new[]
        {
            $"The marimba band of a school in Thohoyandou wants its own set of marimbas. The set costs {R(now)} now. {Words(ago)} years ago, the same set cost {R(past)}.",
            $"The band expects that inflation will push the price up by {Percent(rise)} p.a. from now on.",
            $"The band has {R(have)} now. This is not enough, so the band wants to invest the money and buy the set after {years} years.",
            $"The music shop has a savings club. It pays {Percent(simple)} p.a. simple interest. At the end of the {years} years, it also adds a bonus of {Percent(bonus)} of all the money that is in the account then."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 7", "NSC November 2022 P1, question 6", "NSC May/June 2022 P1, question 7", "NSC November 2019 P1, question 6" };
        public override string Model => "Nobody knows how prices will rise in the years ahead: the rate is only a guess. Real prices also don't go up by the same percentage every year.";
        public override string[] DataSheet => new[] { "`A = P(1 + in)`", "`A = P(1 + i)^n`", "`log_a x = (log x)/(log a)`" };
        static string Words(int n) => new[] { "", "One", "Two", "Three", "Four", "Five", "Six" }[n];
        static bool Clear(double n) => n - Math.Floor(n) > 0.12 && n - Math.Floor(n) < 0.88;

        protected override void Build()
        {
            double ignored, still;
            do
            {
                ago = Random.Next(3, 6); years = Random.Next(4, 7); now = 200 * Random.Next(140, 291); past = 100 * Math.Round(now / Math.Pow(1.035 + 0.05 * Random.NextDouble(), ago) / 100); rise = Math.Round((5.1 + 0.1 * Random.Next(0, 25)) / 100, 4);
                have = 500 * Math.Round(now * (0.8 + 0.1 * Random.NextDouble()) / 500); simple = Math.Round((6.4 + 0.2 * Random.Next(0, 13)) / 100, 4); bonus = Random.Next(3, 7) / 100.0; bank = Math.Round(rise + 0.001 * Random.Next(18, 36), 4);
                twice = (int)Math.Ceiling(DoubleN); race = (int)Math.Ceiling(RaceN); ignored = Math.Ceiling(Math.Log(now / have) / Math.Log(1 + bank)); still = Math.Ceiling(Math.Log(Price / have) / Math.Log(1 + bank));
            }
            while (ago == years || Math.Abs(Before - rise) < 0.004 || Club < now || Club > Price * 0.985 || Club < Price * 0.9 || Math.Abs(Cents(Price) - Cents(Club) - Cents(Price - Club)) > 0.001 || Rates < 0.07 || Rates > 0.12 || !Clear(DoubleN) || !Clear(RaceN) || Math.Ceiling(1 / rise) == twice || race <= years || race >= RaceAxis || still >= race - 1 || ignored >= race - 1);

            graph = new FinanceGraph(Scene); graph.LastUnit = "years";
            firstLater = Stacks(PaleGrey); first = Stacks(Grey); moreLater = Stacks(PaleOrange); more = Stacks(Orange); ownLater = Stacks(PaleBlue); own = Stacks(Blue); interestLater = Stacks(PaleGreen); interest = Stacks(Green); extraLater = Stacks(PaleGold); extra = Stacks(Gold);
            all = new[] { first, firstLater, more, moreLater, own, ownLater, interest, interestLater, extra, extraLater }; marimba = Scene.Add("FinanceMarimba", 5.25, 0, -1.5); marimba.Scale = 1.4;
            line = graph.Plane.Curve("5B21B6", u => u >= 0 && u <= LastX + 0.3 ? graph.Y(V == 3 ? 2 * now : Goal) : double.NaN); line.Dashed = true; nameLine = Name("5B21B6"); tagPrice = Name("9A3412"); tagMoney = Name("166534"); tagPast = Name("334155", $"{ago} years ago");
            view = Choice("view", "Look at", new[] { "The price", "The savings club", "A bank that pays enough", "The price doubles", "Money against price" });
            year = Slider("year", "Year", -ago, years, 1, 0, ""); year.Format = v => v < -0.5 ? $"{Num(-v)} {(v < -1.5 ? "years" : "year")} ago" : v < 0.5 ? "now" : $"after {Num(v)} {(v > 1.5 ? "years" : "year")}";
            grip = graph.Plane.Grip("time", "time", 0, 0, (u, y) => year.Set(Math.Round(graph.Time(u))), 0, "047857"); Ask();
            Read("The price", () => KnowsPrice ? Rand(P(T)) : "?"); Read("", () => V == 0 ? T == -ago ? "none" : (T > 0 ? cost : before).Closed ? Rand(P(T) - P(T - 1)) : "?" : V == 3 ? KnowsPrice ? Fixed(P(T) / now, 2) + " times" : "?" : KnowsMoney ? Rand(Money(T)) : "?");
            Formula = () =>
            {
                string r = Ink(InkI, Rate(rise)), n = Ink(InkN, $"{T}");
                if (V == 0) return T < 0 || !cost.Closed ? "`\"new price\" = \"old price\" * (1 + \"rate\")`" : $"`{Ink(InkP, Num(now))}(1 + {r})^{n}`";
                if (V == 1) return club.Closed && T > 0 ? $"`{Ink(InkP, Num(have))}(1 + {Ink(InkI, Rate(simple))} * {n}){(T == years ? $" * {Num(1 + bonus)}" : "")}`" : "`\"own money\" + \"interest\" + \"bonus\"`";
                if (V == 2) return $"`{Ink(InkP, Num(have))}(1 + {Ink(InkI, match.Closed ? Rate(Math.Round(Rates, 4)) : "r")}/2)^{Ink(InkN, $"{2 * years}")} = \"price\"`";
                return V == 3 ? $"`(1 + {r})^{(doubles.Closed ? n : Ink(InkN, "n"))}`" : $"`{Ink(InkP, Num(have))}(1 + {Ink(InkI, Rate(bank))})^{(wait.Closed ? n : Ink(InkN, "n"))}  \"and\"  {Ink(InkP, Num(now))}(1 + {r})^{(wait.Closed ? n : Ink(InkN, "n"))}`";
            };
            Message = $"Grey is the price of {ago} years ago, and orange is how much the price has gone up since then. Move the slider to see one year after the other.";
        }
        FinanceStacks Stacks(string colour) => new FinanceStacks(Scene, colour);
        Name Name(string colour, string text = "") { var s = graph.Plane.Name(text, 0, 0, 60, colour); s.Pixels = 14; return s; }

        int V => view.Index; int T => (int)Math.Round(year.Value); bool Both => V == 1 || V == 2 || V == 4;
        /// <summary>The last year with columns. The scene may not show the end of a "how many years" question before it is answered.</summary>
        int Last => V < 3 ? years : V == 3 ? doubles.Closed ? twice : years : wait.Closed ? race : 2;
        double Goal => Price;
        double P(int t) => t < 0 ? Compound(past, Before, t + ago) : Compound(now, rise, t);
        double Bonus(int t) => V == 1 && t == years ? Simple(have, simple, t) * bonus : 0;
        double Money(int t) => V == 1 ? Simple(have, simple, t) + Bonus(t) : V == 2 ? Compound(have, Rates / 2, 2 * t) : Compound(have, bank, t);
        bool KnowsPrice => T == 0 || T == -ago || (T < 0 ? before.Closed : T <= years ? cost.Closed : V == 3 ? doubles.Closed : wait.Closed);
        bool KnowsMoney => Both && (T == 0 || (V == 1 ? club : V == 2 ? match : wait).Closed);

        protected override void Pose(double dt)
        {
            graph.Look(-9, 8, 70, 100); foreach (var s in all) s.Clear(); int from = V == 0 ? ago : 0, axis = V < 3 ? years : V == 3 ? DoubleAxis : RaceAxis;
            year.Min = -from; year.Max = Last; if (T < year.Min) year.Value = year.Min; if (T > Last) year.Value = Last;
            graph.Time(axis, 1, from, "", (axis + from) * (14 / LastX - 1)); graph.Money(1.45 * P(axis)); Readings[1].Name = V == 0 ? "Rise in this year" : V == 3 ? "Compared with now" : "The band's money";
            double wide = graph.Step, w = Math.Min(0.4, wide * 0.42), floor = graph.Y(V == 0 ? past : now);
            for (int t = -from; t <= Last; t++)
            {
                double u = graph.X(t) - 7, a = u - w, b = Both ? u - 0.02 : u + w, high = graph.Y(P(t)); bool done = t <= T;
                (done ? first : firstLater).Block(a, b, 0, Math.Min(high, floor), -0.65, -0.3); (done ? more : moreLater).Block(a, b, floor, high, -0.65, -0.3);
                if (!Both) continue; double h1 = graph.Y(have), h3 = graph.Y(Money(t)), h2 = h3 - graph.Y(Bonus(t));
                (done ? own : ownLater).Block(u + 0.02, u + w, 0, h1, -0.65, -0.3); (done ? interest : interestLater).Block(u + 0.02, u + w, h1, h2, -0.65, -0.3); (done ? extra : extraLater).Block(u + 0.02, u + w, h2, h3, -0.65, -0.3);
            }
            foreach (var s in all) s.Draw(); graph.Front(grip, T, 1.15);
            line.Visible = nameLine.Visible = V > 0 && V < 4; nameLine.Text = V == 3 ? "2 times the price of now" : $"price after {years} years"; nameLine.To(V == 3 ? graph.X(3) : LastX + 0.3, graph.Y(V == 3 ? 2 * now : Goal)); nameLine.Side = V == 3 ? 90 : 0;
            double x = graph.X(T); tagPast.Visible = V == 0 && T != -ago; tagPast.To(0, graph.Y(past)); tagPast.Side = 60;
            tagPrice.Visible = true; tagPrice.Text = T == -ago ? $"{ago} years ago {R(past)}" : T == 0 ? $"now {R(now)}" : KnowsPrice && !Both ? R(P(T)) : "price"; tagPrice.To(Both ? x - w / 2 : x, graph.Y(P(T))); tagPrice.Side = Both && T > 0 ? 120 : 80;
            tagMoney.Visible = Both; tagMoney.Text = T == 0 ? R(have) : "money"; tagMoney.To(x + w / 2, graph.Y(T == 0 ? have : have * 0.6)); tagMoney.Side = T == 0 ? 50 : 0;
            marimba["Notes"].Visible = Both && KnowsMoney && KnowsPrice && Money(T) > P(T) - 0.006;
        }

        Action Look(string say, int which, int at = 0) => () => { view.Index = which; year.Min = -ago; year.Max = DoubleAxis; year.Value = at; Message = say; };
        static bool Wrong(Question q) => q.Missed && !double.IsNaN(q.TypedValue) && q.TypedValue > 0 && q.TypedValue < 1e9;
        double MyPrice => Wrong(cost) ? cost.TypedValue : double.NaN;

        void Ask()
        {
            string Percents(double v) => Num(v * 100, 2); double left = Price - Club, grown = Simple(have, simple, years), ratio = Price / have; int half = 2 * years;
            Questions.Add(before = new Question
            {
                Number = "1.1", Concept = "The rate of the past rise", Marks = 3, Level = 2, Unit = "% p.a.", Ask = $"By what percentage per year did the price rise over the last {ago} years, if it rose at the same rate every year? Round your answer to TWO decimals.", Reply = Reply.Rounded(100 * Before),
                Slips =
                {
                    new Slip { Code = "shared-out-the-rise", Typed = () => Percents((now / past - 1) / ago), Help = "That shares out the whole rise equally. But each year, the price rises by a percentage of the price of the year before. Which formula has this?" },
                    new Slip { Code = "whole-rise", Typed = () => Percents(now / past - 1), Help = $"That is the rise over all {ago} years together. The question asks for the rate per year." },
                    new Slip { Code = "went-backwards", Typed = () => Percents(1 - Math.Pow(past / now, 1.0 / ago)), Help = $"The price went up, so start with the old price: `P = {Num(past)}` and `A = {Num(now)}`." }
                },
                Working = () => new[] { $"`{Num(now)} = {Num(past)}(1 + i)^{ago}`", $"`1 + i = root({ago} ; {Num(now)}/{Num(past)}) = {Digits(1 + Before, 6)}`", $"The price rose by {Fixed(100 * Before, 2)}% p.a." },
                Show = Look($"The first column is the price of {ago} years ago. In each year, the price is multiplied by the same number. How many times does this happen until now?", 0, -ago), Prove = Look("With this rate, the old price becomes the price of now. Every orange step is a little bigger than the one before it.", 0, 0)
            });
            Questions.Add(cost = new Question
            {
                Number = "1.2", Concept = "The price after some years", Marks = 2, Level = 1, Ask = $"What will the set of marimbas cost after {years} years?", Reply = Reply.Money(Price),
                Slips =
                {
                    new Slip { Code = "simple-interest", Typed = () => Rand(Simple(now, rise, years)), Help = "That adds the same amount every year. With inflation, each rise is a percentage of the price of the year before." },
                    new Slip { Code = "rate-of-the-past", Typed = () => Rand(Compound(now, Math.Round(Before, 4), years)), Help = "That uses the rate of the past years. Which rate does the band expect from now on?" },
                    new Slip { Code = "started-in-the-past", Typed = () => Rand(Compound(past, rise, years)), Help = "Start with the price of now, and not with the old price." },
                    new Slip { Code = "one-year", Typed = () => Rand(now * (1 + rise)), Help = $"That is the price after one year. The band buys the set after {years} years." }
                },
                Working = () => new[] { $"`A = {Num(now)}(1 + {Rate(rise)})^{years}`", $"`= {Rand(Price)}`" },
                Show = Look("Start at the price of now. What must you multiply by for each year?", 0, 0), Prove = Look("The price has gone up in every year.", 0, years)
            });
            Questions.Add(club = new Question
            {
                Number = "1.3", Concept = "Simple interest with a bonus", Marks = 4, Level = 3, Ask = $"The band puts its {R(have)} in the savings club for {years} years. How much money does the band still need on the day when it buys the set? Use your price of 1.2, rounded to the nearest cent.", Reply = Reply.Money(left),
                Follow = () => MyPrice > Club ? Reply.Money(MyPrice - Club) : null,
                Slips =
                {
                    new Slip { Code = "forgot-the-bonus", Typed = () => Rand(Price - grown), Help = "The club also adds a bonus on the last day." }, new Slip { Code = "bonus-on-own-money", Typed = () => Rand(Price - grown - bonus * have), Help = "The bonus is a percentage of all the money in the account, with the interest. It is not only on the money of now." },
                    new Slip { Code = "compound-interest", Typed = () => Rand(Math.Abs(Price - Compound(have, simple, years) * (1 + bonus))), Help = "What kind of interest does the savings club pay?" }, new Slip { Code = "gave-the-savings", Typed = () => Rand(Club), Help = "That is all the money of the band after the bonus. How much more does the set cost?" }
                },
                Working = () => new[] { $"With the interest: `{Num(have)}(1 + {Rate(simple)} * {years}) = {Fixed(grown, 2)}`", $"With the bonus: `{Fixed(grown, 2)} * {Num(1 + bonus)} = {Fixed(Club, 2)}`", $"`{Fixed(Price, 2)} - {Fixed(Club, 2)} = {Fixed(left, 2)}`", $"The band still needs {Rand(left)}." },
                Show = Look("Blue is the money of the band, green is interest, and the yellow part comes on the last day. The dashed line is the price that the band must reach. The yellow part is a percentage of what?", 1, 0), Prove = Look("Even with the yellow bonus, the money does not reach the dashed line.", 1, years)
            });
            Questions.Add(match = new Question
            {
                Number = "1.4", Concept = "The rate that the savings need", Marks = 4, Level = 2, Unit = "% p.a.", Ask = $"A bank pays interest that is compounded half-yearly. What must the interest rate per year be, so that the {R(have)} grows to exactly the price of 1.2 in {years} years? Give your answer as a percentage, rounded to TWO decimals.", Reply = Reply.Rounded(100 * Rates),
                Follow = () => MyPrice > have ? Reply.Rounded(200 * (Math.Pow(MyPrice / have, 1.0 / half) - 1)) : null,
                Slips =
                {
                    new Slip { Code = "rate-for-half-a-year", Typed = () => Percents(Rates / 2), Help = "That is the rate for half a year. The question asks for the rate per year." }, new Slip { Code = "compounded-yearly", Typed = () => Percents(Math.Pow(ratio, 1.0 / years) - 1), Help = $"That is with interest once a year. How many times does this bank add interest in {years} years?" },
                    new Slip { Code = "years-for-half-years", Typed = () => Percents(2 * (Math.Pow(ratio, 1.0 / years) - 1)), Help = $"`n` counts the half-years. How many half-years are there in {years} years?" }, new Slip { Code = "simple-interest", Typed = () => Percents((ratio - 1) / years), Help = "That is simple interest. This bank also pays interest on the interest." }
                },
                Working = () => new[] { $"`{Fixed(Price, 2)} = {Num(have)}(1 + r/2)^{half}`", $"`1 + r/2 = root({half} ; {Fixed(Price, 2)}/{Num(have)}) = {Digits(1 + Rates / 2, 6)}`", $"`r = 2 * {Digits(Rates / 2, 6)} = {Digits(Rates, 5)}`", $"The rate must be {Fixed(100 * Rates, 2)}% p.a., compounded half-yearly." },
                Show = Look($"The money must reach the dashed line after exactly {years} years. The bank adds interest twice in every year. How many times is that?", 2, 0), Prove = Look("With this rate, the money is as high as the price on the right day. The band can buy the marimbas.", 2, years)
            });
            Questions.Add(doubles = new Question
            {
                Number = "1.5", Concept = "How long until a price doubles", Marks = 3, Level = 3, Unit = "years", Ask = $"Suppose the price goes on rising by {Percent(rise)} every year. After how many years is the price, for the first time, more than double the price of now? Give a whole number.", Reply = Reply.Exact($"{twice}"),
                Slips =
                {
                    new Slip { Code = "rounded-down", Typed = () => $"{twice - 1}", Help = "In that year, the price is still a little less than double." }, new Slip { Code = "simple-interest", Typed = () => $"{Math.Ceiling(1 / rise)}", Help = "That is without a rise on the rise. Each year, the percentage is of a higher price, so it goes faster." },
                    new Slip { Code = "not-a-whole-number", Typed = () => Fixed(DoubleN, 2), Help = "The price changes once a year. In which whole year is it more than double for the first time?" }
                },
                Working = () => new[] { $"`{Num(2 * now)} = {Num(now)}(1 + {Rate(rise)})^n`, so `2 = {Num(1 + rise)}^n`", $"`n = (log 2)/(log {Num(1 + rise)}) = {Digits(DoubleN, 2)}`", $"The price is more than double for the first time after {twice} years." },
                Show = Look("The dashed line is two times the price of now. Do you need to know the price to find the time? What must the power be equal to?", 3, 0), Prove = Look($"After {twice - 1} years, the price is still below the line. After {twice} years, it is above the line.", 3, twice)
            });
            Questions.Add(wait = new Question
            {
                Number = "1.6", Concept = "Money that grows faster than the price", Marks = 4, Level = 4, Unit = "years", Reply = Reply.Exact($"{race}"),
                Ask = $"The band does not want to ask anyone for money. It invests the {R(have)} at another bank that pays {Percent(bank)} p.a., compounded yearly, and waits until the money is enough. The price still goes up by {Percent(rise)} p.a. The bank adds interest on the same day of the year on which the price goes up. After how many years can the band buy the set for the first time? Give a whole number.",
                Slips =
                {
                    new Slip { Code = "rounded-down", Typed = () => $"{race - 1}", Help = "In that year, the money is still a little less than the price." }, new Slip { Code = "price-stands-still", Typed = () => $"{Math.Ceiling(Math.Log(now / have) / Math.Log(1 + bank))}", Help = "The price also goes up while the band waits. Write the price after `n` years, too." },
                    new Slip { Code = "price-of-one-day", Typed = () => $"{Math.Ceiling(Math.Log(ratio) / Math.Log(1 + bank))}", Help = $"The price of 1.2 is the price after {years} years. The price after `n` years is something else." }
                },
                Working = () => new[] { $"The money must be as much as the price: `{Num(have)}(1 + {Rate(bank)})^n = {Num(now)}(1 + {Rate(rise)})^n`", $"`({Num(1 + bank)}/{Num(1 + rise)})^n = {Num(now)}/{Num(have)}`", $"`n = log({Num(now)}/{Num(have)})/(log({Num(1 + bank)}/{Num(1 + rise)})) = {Digits(RaceN, 2)}`", $"The band can buy the set after {race} years." },
                Show = Look("The price and the money both grow, but the money grows faster. In the year that you look for, they are equal. Write down both amounts after `n` years.", 4, 0), Prove = Look($"After {race} years, the money is higher than the price for the first time. Now the band can play.", 4, race)
            });
        }
    }
}
