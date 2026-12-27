using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// A timeline of five years with two deposits, a withdrawal and a change of the interest rate. The learner carries every
    /// amount to the end of the timeline, where they can be added, and then finds the largest withdrawal that leaves enough.
    /// </summary>
    public class MoneyTimeline : MathsActivity
    {
        const string InkN = "4ADE9C", InkI = "FBBF24", Blue = "2563EB", Green = "059669", Red = "DC2626";
        static readonly string[] Colours = { Blue, Green, Red }, Inks = { "7DB4FF", "6EE7B7", "F87171" }, Names = { "First deposit", "Second deposit", "Withdrawal" };
        /// <summary>Interest is compounded monthly until year C, and quarterly after it.</summary>
        class Case
        {
            public double P, D, W, R1, R2; public int At, Out, C, T = 5;
            public double Grow(double from, double to) => Math.Pow(1 + R1 / 12, 12 * (Math.Min(to, C) - Math.Min(from, C))) * Math.Pow(1 + R2 / 4, 4 * (Math.Max(to, C) - Math.Max(from, C)));
            public double Size(int k) => k == 0 ? P : k == 1 ? D : W;
            public double When(int k) => k == 0 ? 0 : k == 1 ? At : Out;
            public double End(int k) => Size(k) * Grow(When(k), T);
            public double Balance(double t) => P * Grow(0, t) + (t >= At - 1e-9 ? D * Grow(At, t) : 0) - (t >= Out - 1e-9 ? W * Grow(Out, t) : 0);
            public double Total => End(0) + End(1) - End(2);
            public Case With(double w, int o) { var c = (Case)MemberwiseClone(); c.W = w; c.Out = o; return c; }
        }
        Case home, asked, now; double goal, exactW = -1; readonly double[] place = { -1, -1, -1 }; bool free, hide; readonly HashSet<int> kept = new HashSet<int>(); int moving = -1;
        FinanceGraph graph; readonly FinanceStacks[] coins = new FinanceStacks[3]; FinanceStacks zone1, zone2; readonly Prop[] bags = new Prop[3]; readonly Name[] names = new Name[3]; Name rate1, rate2, nameGoal; Curve balance, need; Region under; LabSlider w, year; LabChoice which;

        public override string Id => "money-timeline";
        public override string Title => "Carry the money along the timeline";
        public override string Topic => MathsTopic.Finance;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Work with deposits, a withdrawal and a change of the interest rate on one timeline. Carry every amount to the same date before you add.";
        public override string[] Method => new[]
        {
            "Nomsa saves for her studies. She makes two deposits and one withdrawal. The interest rate changes on the way.",
            "Tap each money bag, or press its button. The amount moves to the end and earns interest at the rate of the road under it.",
            "At the end, add the deposits and take away the withdrawal. The withdrawal must be carried too: that money no longer earns interest.",
            "Nomsa needs the amount at the dashed line. Find the largest withdrawal that she can afford, for three different years. Record each one."
        };
        public override string Model => "Here an amount grows smoothly. A real account adds the interest in small jumps, every month or every quarter. The amounts on the marked years are exact.";
        public override string[] DataSheet => new[] { "`A = P(1 + i)^n`", "Compounded monthly: divide the rate by 12 and count months.", "Compounded quarterly: divide the rate by 4 and count quarters." };

        protected override void Build()
        {
            home = Make(); asked = Make(); while (asked.P == home.P || asked.C == home.C && asked.At == home.At) asked = Make(); now = home;
            graph = new FinanceGraph(Scene); graph.Time(5, 1, 1, "years", 1.3);
            zone1 = new FinanceStacks(Scene, "8DB8F0"); zone2 = new FinanceStacks(Scene, "F4C95D");
            under = graph.Plane.Region("60A5FA", u => Value(u), 0, graph.Wide, 0.25); balance = graph.Plane.Curve("1E3A8A", Value); balance.Pixels = 3;
            need = graph.Plane.Curve("7C3AED", u => goal > 0 ? graph.Y(goal) : double.NaN); need.Dashed = true; nameGoal = graph.Plane.Name("", 0, 0, 90, "5B21B6"); nameGoal.Pixels = 14;
            for (int k = 0; k < 3; k++) { int j = k; coins[k] = new FinanceStacks(Scene, Colours[k]); bags[k] = Scene.Add("FinanceBag"); bags[k]["Bag"].Colour = Colours[k]; bags[k].Scale = 0.62; bags[k].Tap = "carry" + k; names[k] = graph.Plane.Name("", 0, 0, 90, k == 0 ? "1D4ED8" : k == 1 ? "047857" : "B91C1C"); names[k].Pixels = 14; }
            rate1 = graph.Plane.Name("", 0, 0, 0, "1E3A8A"); rate2 = graph.Plane.Name("", 0, 0, 0, "92400E"); rate1.Middle = rate2.Middle = true; rate1.Pixels = rate2.Pixels = 13;

            for (int k = 0; k < 3; k++) { int j = k; var b = Button("carry" + k, "Carry the " + Names[k].ToLower(), () => Carry(j), true); b.Visible = () => place[j] < 0 && !free; }
            year = Slider("year", "Year of the withdrawal", 1, 4, 1, 3, "", () => { Changed(); }); w = Slider("w", "Amount of the withdrawal", 0, 20000, 100, 5000, "", () => { exactW = -1; Changed(); }); w.Format = _ => R(now.W);
            year.Visible = w.Visible = () => All || free;
            which = Choice("which", "Show the calculation of the", Names);
            Button("back", "Back to Nomsa's plan", Plan, true).Visible = () => free;

            Read("This amount at the end", () => hide || place[which.Index] < now.T ? "?" : (which.Index == 2 ? "−" : "") + Rand(now.End(which.Index))); Read("Balance at the end", () => hide || !All ? "?" : Rand(now.Total));
            Formula = () => hide ? "`A = P(1 + i)^n`" : Sum(now, which.Index, true);
            Table.Columns = new[] { new Column("Year of the withdrawal", "", 0), new Column("Largest withdrawal", "R", 0), new Column("Balance at the end", "R") };
            goal = Math.Floor(0.76 * (home.End(0) + home.End(1)) / 1000) * 1000; w.Max = Math.Floor((home.P + home.D) * 0.45 / 1000) * 1000; Plan(); Ask();
        }

        bool All => place.All(x => x >= now.T);
        Case Make()
        {
            var c = new Case { P = 1000 * Random.Next(16, 31), R1 = (6 + 0.6 * Random.Next(1, 8)) / 100, R2 = (8 + 0.5 * Random.Next(0, 9)) / 100, C = 2 + Random.Next(2) }; c.R1 = Math.Round(c.R1, 4);
            c.D = 500 * Random.Next(12, (int)(c.P / 1000)); c.At = 1 + Random.Next(c.C - 1); c.Out = c.C + 1 + Random.Next(4 - c.C); c.W = 500 * Random.Next(8, 16); return c;
        }
        /// <summary>One amount carried to the end, as a calculation. A factor that is not needed is left out.</summary>
        static string Sum(Case c, int k, bool ink = false)
        {
            string I(string colour, string t) => ink ? Ink(colour, t) : t; int months = (int)Math.Round(12 * (c.C - Math.Min(c.When(k), c.C))), quarters = (int)Math.Round(4 * (c.T - Math.Max(c.When(k), c.C)));
            return $"`{I(Inks[k], Amount(c.Size(k)))}{(months > 0 ? $"(1 + {I(InkI, Rate(c.R1))}/12)^{I(InkN, months.ToString())}" : "")}(1 + {I(InkI, Rate(c.R2))}/4)^{I(InkN, quarters.ToString())}`";
        }
        double Value(double u) { double t = graph.Time(u); return t < -0.001 || t > now.T + 0.001 || !All || free && hide ? double.NaN : graph.Y(now.Balance(t)); }

        void Plan()
        {
            free = hide = false; now = home.With(home.W, home.Out); exactW = -1; w.Set(5000); year.Set(3); now.W = w.Value; now.Out = (int)year.Value; bool done = kept.Count > 0; for (int k = 0; k < 3; k++) place[k] = done ? now.T : -1; moving = -1; goalShown = goal; Fit();
            Message = done ? "Change the year and the amount of the withdrawal." : "Tap the blue bag first. Watch how the stack grows on each part of the road.";
        }
        double goalShown;
        void Fit() { double top = Math.Max(now.End(0) + now.End(1), goalShown); graph.Money(Math.Ceiling(top * 1.22 / 5000) * 5000); }
        void Carry(int k) { if (place[k] >= 0) return; for (int j = 0; j < 3; j++) if (place[j] >= 0) place[j] = now.T; place[k] = now.When(k); moving = k; which.Index = k; Message = k == 2 ? "Without the withdrawal, this money would have earned interest until the end. So we take the whole red stack away." : "The stack earns interest while it moves. At the change of colour, it gets the new rate."; }
        void Changed()
        {
            now.W = exactW >= 0 ? exactW : w.Value; now.Out = (int)year.Value; which.Index = 2; if (free) return;
            if (!All) return; double more = now.With(now.W + 100, now.Out).Total;
            Message = now.Total < goal ? "Nomsa does not have enough at the end. Withdraw less, or withdraw later." : more >= goal ? "She has enough, but she could withdraw more." : kept.Contains(now.Out) ? "You recorded this year already. Choose another year." : "One step more would be too much. This is the largest withdrawal. Record it.";
        }

        protected override void Tick(double dt)
        {
            graph.Look(-9, 9); double T = now.T;
            if (moving >= 0) { place[moving] = Math.Min(T, place[moving] + dt * 1.3); if (place[moving] >= T) { moving = -1; if (All && !free) { Message = $"All three are at the end. Nomsa needs {R(goal)} there. What is the largest amount that she can withdraw in year {now.Out}?"; } else if (!free) Message = "Now carry the next amount."; } }
            zone1.Clear(); zone2.Clear(); double y0 = 0.0, y1 = 0.05; zone1.Block(graph.X(0) - 7, graph.X(now.C) - 7, y0, y1, -1.5, -0.05); zone2.Block(graph.X(now.C) - 7, graph.X(T) - 7, y0, y1, -1.5, -0.05); zone1.Draw(); zone2.Draw();
            double thick = graph.Coin(out _), r = 0.36, pile = 0, left = place[2] >= T ? graph.Y(now.Total) : 1e9;       // the withdrawal takes the top of the pile away
            for (int k = 0; k < 3; k++)
            {
                bool waits = place[k] < 0, there = place[k] >= T; double t = waits ? now.When(k) : place[k], size = now.Size(k) * now.Grow(now.When(k), Math.Max(t, now.When(k))), high = graph.Y(size), x = graph.X(t) - 7, z = -0.55 - (k == moving ? 0.35 : 0); coins[k].Clear();
                if (!there) coins[k].Coins(x, z, r, 0, high, thick); else if (k < 2) { coins[k].Coins(x, z, r, pile, Math.Min(left, pile + high), thick); pile += high; } else coins[k].Coins(x, z, r, Math.Max(0, pile - high), pile, thick);
                coins[k].Draw(size > 0); bags[k].At = new V3(x, high, z); bags[k].Visible = !there && size > 0; coins[k].Tap = bags[k].Tap = waits && !free ? "carry" + k : "";
                names[k].Text = (k == 2 ? "−" : "") + (hide && there ? "?" : there ? R(size) : R(size)); names[k].Visible = size > 0;
                if (!there) names[k].To(graph.X(t), high + 0.55); else names[k].To(graph.X(T) + 0.35, k == 0 ? high / 2 : k == 1 ? pile - high * 0.8 : pile - high / 2); names[k].Side = there ? (k == 2 ? 30 : 0) : 90;
            }
            rate1.Text = $"{Percent(now.R1)} monthly"; rate2.Text = $"{Percent(now.R2)} quarterly"; rate1.To(graph.X(now.C / 2.0), graph.High - 1.45); rate2.To(graph.X((now.C + T) / 2.0), graph.High - 1.45);
            balance.Visible = under.Visible = All && !hide; need.Visible = nameGoal.Visible = goalShown > 0 && (All || free); need.F = u => goalShown > 0 ? graph.Y(goalShown) : double.NaN; nameGoal.Text = "needs " + R(goalShown); nameGoal.To(graph.X(0.9), graph.Y(goalShown));
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to Nomsa's plan first."; return null; }
            if (!All) { Message = "Carry all three amounts to the end first."; return null; }
            if (now.Total < goal) { Message = $"She needs {R(goal)} at the end. Withdraw less."; return null; }
            if (now.With(now.W + 100, now.Out).Total >= goal) { Message = "She could withdraw more and still have enough. Find the largest amount."; return null; }
            if (!kept.Add(now.Out)) { Message = "You recorded this year already. Choose another year."; return null; }
            Message = kept.Count < 3 ? "Recorded. Now choose another year for the withdrawal." : "Three years are done. Compare the largest withdrawals, and answer the questions.";
            return new Cell[] { (double)now.Out, now.W, now.Total };
        }

        // ---- the questions. They are all about another account.
        Action Look(string say, Func<Case> scene, int amount, bool carried, bool hidden = true, double mark = 0) => () =>
        {
            var c = scene(); free = true; hide = hidden; moving = -1; now = c.With(c.W, c.Out); year.Value = c.Out; w.Value = Math.Min(w.Max, Math.Round(c.W / 100) * 100); exactW = c.W; for (int k = 0; k < 3; k++) place[k] = carried ? c.T : -1; which.Index = amount; goalShown = mark; Fit(); Message = say;
        };

        void Ask()
        {
            var c = asked; string who = new[] { "Themba", "Priya", "Karabo", "Liam", "Zinhle" }[Random.Next(5)]; int m0 = 12 * c.C, q0 = 4 * (c.T - c.C), m1 = 12 * (c.C - c.At); string story = $"{who} deposits {R(c.P)} now and {R(c.D)} after {c.At} {(c.At == 1 ? "year" : "years")}. {who} withdraws {R(c.W)} after {c.Out} years. Interest is {Percent(c.R1)} p.a., compounded monthly, for the first {c.C} years, and then {Percent(c.R2)} p.a., compounded quarterly.";
            Questions.Add(new Question
            {
                Concept = "Periods on the timeline", Marks = 2, Level = 1, Ask = $"{story} We need the balance after {c.T} years. For how many months and quarters does each deposit earn interest?",
                Gaps = new Gaps
                {
                    Heads = new[] { "Amount", "Months", "Quarters" }, Rows = new[] { $"{R(c.P)} | [0] | [1]", $"{R(c.D)} | [2] | [3]" },
                    All = new[] { Count(m0, c.C, 12 * c.T), Count(q0, c.T - c.C, 12 * (c.T - c.C)), Count(m1, c.C - c.At == 1 ? 1 : c.C - c.At, m0 == m1 ? m1 + 1 : 12 * (c.T - c.At)), Count(q0, 4 * (c.T - c.At), c.T - c.C) }
                },
                Why = $"The first deposit waits {c.C} years at the monthly rate: `12 * {c.C} = {m0}`. The second one starts at year {c.At}: `12({c.C} - {c.At}) = {m1}`. Both get the quarterly rate for {c.T - c.C} years: `4 * {c.T - c.C} = {q0}`.",
                Show = Look("Count from each stack to the change of colour, and from there to the end.", () => asked, 0, false)
            });
            double end0 = c.End(0);
            Questions.Add(new Question
            {
                Concept = "One deposit through a change of rate", Marks = 3, Level = 2, Ask = $"Look at the account of question 1. How much is the first deposit of {R(c.P)} worth after {c.T} years?",
                Reply = Reply.Money(end0),
                Slips = { new Slip { Code = "ignored-change", Typed = () => Rand(c.P * Math.Pow(1 + c.R1 / 12, 12 * c.T)), Help = $"The rate changes after {c.C} years. Use a second bracket for the time after that." }, new Slip { Code = "stopped-at-change", Typed = () => Rand(c.P * Math.Pow(1 + c.R1 / 12, m0)), Help = $"That is the value after {c.C} years. Carry it on to year {c.T}." }, new Slip { Code = "months-for-quarters", Typed = () => Rand(c.P * Math.Pow(1 + c.R1 / 12, m0) * Math.Pow(1 + c.R2 / 12, 12 * (c.T - c.C))), Help = "The second rate is compounded quarterly. How many quarters are in a year?" } },
                Working = () => new[] { $"After {c.C} years: `{Num(c.P)}(1 + {Rate(c.R1)}/12)^{m0}`", $"After {c.T} years: {Sum(c, 0)}", $"`= {Rand(end0)}`" },
                Show = Look("Follow the blue stack: first the monthly rate, and then the quarterly rate.", () => asked, 0, false), Prove = Look("Read the amount at the end.", () => asked, 0, true, false)
            });
            double end2 = c.End(2);
            Questions.Add(new Question
            {
                Concept = "What the withdrawal costs at the end", Marks = 2, Level = 2, Ask = $"Look at the account of question 1. How much smaller is the balance after {c.T} years, because of the withdrawal of {R(c.W)}?",
                Reply = Reply.Money(end2),
                Slips = { new Slip { Code = "withdrawal-not-carried", Typed = () => Rand(c.W), Help = "That money would also have earned interest until the end." }, new Slip { Code = "years-for-quarters", Typed = () => Rand(c.W * Math.Pow(1 + c.R2 / 4, c.T - c.Out)), Help = "Count the quarters, not the years." } },
                Working = () => new[] { $"From year {c.Out} to year {c.T} there are {4 * (c.T - c.Out)} quarters.", $"{Sum(c, 2)}", $"`= {Rand(end2)}`" },
                Show = Look("The red stack leaves the account. How long would it still have earned interest?", () => asked, 2, false), Prove = Look("Read the red amount at the end.", () => asked, 2, true, false)
            });
            Questions.Add(new Question
            {
                Concept = "The balance at the end", Marks = 4, Level = 3, Ask = $"Calculate the balance of the account of question 1 after {c.T} years.",
                Reply = Reply.Money(c.Total),
                Slips = { new Slip { Code = "forgot-interest-on-withdrawal", Typed = () => Rand(c.End(0) + c.End(1) - c.W), Help = "Carry the withdrawal to the end too, before you take it away." }, new Slip { Code = "second-deposit-from-start", Typed = () => Rand((c.P + c.D) * c.Grow(0, c.T) - end2), Help = $"The second deposit only starts at year {c.At}." }, new Slip { Code = "added-withdrawal", Typed = () => Rand(c.End(0) + c.End(1) + end2), Help = "A withdrawal takes money out of the account." } },
                Working = () => new[] { $"First deposit: {Sum(c, 0)} `= {Rand(c.End(0))}`", $"Second deposit: {Sum(c, 1)} `= {Rand(c.End(1))}`", $"Withdrawal: {Sum(c, 2)} `= {Rand(end2)}`", $"Balance: `{Rand(c.End(0))} + {Rand(c.End(1))} - {Rand(end2)} = {Rand(c.Total)}`" },
                Show = Look("Carry all three to the end. Then add the deposits, and take away the withdrawal.", () => asked, 1, false), Prove = Look("The dark blue line is the balance on every day. It ends at the same amount.", () => asked, 1, true, false)
            });
            Questions.Add(new Question
            {
                Concept = "A later withdrawal", Marks = 1, Level = 2, Uses = new[] { "year" }, Ask = $"{who} withdraws the same amount one year later. What happens to the balance after {c.T} years?",
                Options = new[] { "It is larger, because the money earns interest for one more year", "It is smaller, because the withdrawal grows for one more year", "It is the same, because the same amount is withdrawn", "It is larger by exactly one withdrawal" },
                Why = "The money stays in the account for one more year, and earns interest in that year.",
                Slips = { new Slip { Option = 1, Code = "later-is-smaller", Help = "Where is the money in the extra year: in the account, or outside it?" }, new Slip { Option = 2, Code = "date-does-not-matter", Help = "Compare the largest withdrawals in your table for different years." } },
                Show = Look("Move the year of the withdrawal, and watch the red stack at the end.", () => asked.With(asked.W, 1), 2, true)
            });
            double wish = Math.Round((c.End(0) + c.End(1)) * (0.7 + 0.1 * Random.NextDouble()) / 1000) * 1000; int year6 = c.Out == 4 ? c.C : c.Out + 1; double most = (c.End(0) + c.End(1) - wish) / c.Grow(year6, c.T);
            Questions.Add(new Question
            {
                Concept = "The largest withdrawal", Marks = 4, Level = 4, Ask = $"Now {who} changes the plan of question 1. The two deposits stay the same, and the only withdrawal is made after {year6} years. {who} needs {R(wish)} after {c.T} years. How much can {who} withdraw at most?",
                Reply = Reply.Money(most),
                Slips = { new Slip { Code = "difference-at-end", Typed = () => Rand(c.End(0) + c.End(1) - wish), Help = $"That is what is too much at year {c.T}. What is it worth at year {year6}?" }, new Slip { Code = "carried-forward", Typed = () => Rand((c.End(0) + c.End(1) - wish) * c.Grow(year6, c.T)), Help = $"Go back in time from year {c.T} to year {year6}: divide, don't multiply." } },
                Working = () => new[] { $"The deposits at the end: `{Rand(c.End(0))} + {Rand(c.End(1))} = {Rand(c.End(0) + c.End(1))}`", $"Too much at the end: `{Rand(c.End(0) + c.End(1))} - {Rand(wish)} = {Rand(c.End(0) + c.End(1) - wish)}`", $"`x(1 + {Rate(c.R2)}/4)^{4 * (c.T - year6)} = {Rand(c.End(0) + c.End(1) - wish)}`", $"`x = {Rand(most)}`" },
                Show = Look("The part of the two stacks above the dashed line may be taken away. But that is its value at the end.", () => asked.With(0, year6), 1, true, true, wish), Prove = Look("With this withdrawal, the balance ends on the dashed line.", () => asked.With(most, year6), 2, true, false, wish)
            });
        }
        static Gap Count(int right, params int[] wrong) => new Gap(new[] { right }.Concat(wrong).Distinct().Select(k => $"`{k}`").ToArray()) { Help = "Count 12 months or 4 quarters for each year on that part of the road." };
    }
}
