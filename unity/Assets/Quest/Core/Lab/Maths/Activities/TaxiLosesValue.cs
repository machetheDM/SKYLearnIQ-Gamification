using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// A taxi rolls down a road, and its height is its value. The blue road is straight-line depreciation: it reaches the ground.
    /// The red road is depreciation on a reducing balance: it gets flatter and never reaches the ground.
    /// </summary>
    public class TaxiLosesValue : MathsActivity
    {
        const string InkP = "7DB4FF", InkI = "FBBF24", InkN = "4ADE9C", Blue = "2563EB", Red = "DC2626", Grey = "64748B";
        const int Years = 12;
        double[] rates; double home, price = 480000, shownN, goal = -1, exactI = -1, exactN = -1; int round; readonly HashSet<int> kept = new HashSet<int>(); bool ran, free, hide, said; int show;   // show: 0 both, 1 only the straight road, 2 only the reducing one
        FinanceGraph graph; LabSlider flagA, flagB, n, i; LabChoice method; Shape roadA, roadB; FinanceStacks postsA, postsB, lost; Prop taxiA, taxiB, clothA, clothB; Handle gripA, gripB; Curve half; Name nameA, nameB, nameGoal; string roadKey = "";

        public override string Id => "taxi-loses-value";
        public override string Title => "The taxi that loses value";
        public override string Topic => MathsTopic.Finance;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Compare the two ways to work out depreciation: `A = P(1 - in)` on a straight line, and `A = P(1 - i)^n` on a reducing balance. Find out when the taxi is worth half.";
        public override string[] Method => new[]
        {
            "Mr Mokoena buys a new minibus taxi. The height of a taxi in the scene is its value.",
            "He wants to sell it when it is worth half of its price. Drag the blue flag to the year in which you think the straight-line value is half. Drag the red flag to your guess for the reducing balance.",
            "Press Drive, and look at how much value each taxi loses in a year.",
            "Do three rounds with different rates, and record each one. Then answer the questions."
        };
        public override string Model => "A real taxi loses value in jumps, for example after an accident, and buyers decide its price. The two methods are rules for bookkeeping.";
        public override string[] DataSheet => new[] { "`A = P(1 - in)`", "`A = P(1 - i)^n`", "`log_a x = (log x)/(log a)`" };

        protected override void Build()
        {
            graph = new FinanceGraph(Scene); graph.Time(Years, 1, 1, "years", 1.2);
            half = graph.Plane.Curve(Grey, u => goal > 0 && u > graph.X(0) - 1e-9 && u < graph.X(Years) + 1e-9 ? graph.Y(goal) : double.NaN); half.Dashed = true; nameGoal = graph.Plane.Name("half of the price", 0, 0, 60, "334155"); nameGoal.Pixels = 13.5;
            roadA = Scene.Shape("5B7DB8"); roadB = Scene.Shape("C0645C"); postsA = new FinanceStacks(Scene, "9DB4DC"); postsB = new FinanceStacks(Scene, "E2A7A1"); lost = new FinanceStacks(Scene, "F59E0B");
            taxiA = Scene.Add("FinanceTaxi"); taxiB = Scene.Add("FinanceTaxi"); taxiA.Scale = taxiB.Scale = 0.4; taxiA["Paint"].Colour = "BFD3F7"; taxiB["Paint"].Colour = "F9C9C4";
            clothA = Scene.Add("FinanceFlag"); clothB = Scene.Add("FinanceFlag"); clothA["Cloth"].Colour = Blue; clothB["Cloth"].Colour = Red; clothA.Scale = clothB.Scale = 1.5;
            nameA = graph.Plane.Name("straight line", 0, 0, 205, "1D4ED8"); nameB = graph.Plane.Name("reducing balance", 0, 0, 60, "B91C1C"); nameA.Pixels = nameB.Pixels = 13.5;

            flagA = Slider("flagA", "Blue flag: half on the straight line", 0.5, Years, 0.5, 1.5); flagB = Slider("flagB", "Red flag: half on the reducing balance", 0.5, Years, 0.5, 11);
            flagA.Format = v => "year " + Num(v); flagB.Format = v => "year " + Num(v); flagA.Visible = flagB.Visible = () => !ran && !free;
            Button("drive", "Drive", () => { ran = true; shownN = 0; n.Set(Years); Message = "Watch how far each taxi drops in a year."; }, true).Visible = () => !ran && !free;
            n = Slider("n", "`n`, the age in years", 0, Years, 0.25, 0, "", () => exactN = -1); n.Format = _ => Num(N, 2); n.Visible = () => ran || free;
            i = Slider("i", "Rate of depreciation a year", 5, 25, 0.5, 15, "%", () => exactI = -1); i.Visible = () => free; i.Format = _ => Percent(I);
            method = Choice("method", "Show the losses and the formula of", new[] { "Straight line", "Reducing balance" }); method.Visible = () => (ran || free) && show == 0;
            Button("next", "Next round", () => { round++; NewRound(); }, true).Visible = () => ran && !free && kept.Contains(round) && round < 2;
            Button("back", "Back to the rounds", () => { round = Math.Min(2, kept.Count); NewRound(); }, true).Visible = () => free;
            gripA = graph.Plane.Grip("flagAGrip", "blue flag", 1, 4, (x, y) => flagA.Set(graph.Time(x)), 0, Blue); gripB = graph.Plane.Grip("flagBGrip", "red flag", 11, 4, (x, y) => flagB.Set(graph.Time(x)), 0, Red);

            Read("Straight line", () => hide || Waiting ? "?" : Rand(Straight(N))); Read("Reducing balance", () => hide || Waiting ? "?" : Rand(Reducing(N)));
            Formula = () => hide || Waiting ? "`A = ?`" : Which == 1 ? $"`A = P(1 - in) = {Ink(InkP, Amount(price))}(1 - {Ink(InkI, Rate(I))} * {Ink(InkN, Num(N, 2))})`{(I * N > 1 + 1e-9 ? " is below 0, so R0" : "")}" : $"`A = P(1 - i)^n = {Ink(InkP, Amount(price))}(1 - {Ink(InkI, Rate(I))})^{Ink(InkN, Num(N, 2))}`";
            Table.Columns = new[] { new Column("Rate", "%", 1), new Column("Half on a straight line", "years", 1), new Column("Half on a reducing balance", "years", 1), new Column("Straight line reaches R0", "years", 1) };
            home = 10000 * Random.Next(42, 62); rates = new[] { 8.0, 10, 12, 15, 18, 20, 25 }.OrderBy(_ => Random.Next()).Take(3).ToArray(); NewRound(); Ask();
        }

        double I => (exactI > 0 ? exactI : i.Value) / 100; double N => exactN >= 0 ? exactN : n.Value; bool Waiting => !ran && !free; int Which => show != 0 ? show : method.Index + 1;
        double Straight(double t) => Math.Max(0, price * (1 - I * t)); double Reducing(double t) => price * Math.Pow(1 - I, t);
        static double HalfLife(double i) => Math.Log(0.5) / Math.Log(1 - i);

        void NewRound()
        {
            free = hide = false; show = 0; ran = kept.Contains(round); i.Set(rates[round]); exactI = -1; n.Set(ran ? Years : 0); exactN = -1; shownN = n.Value; price = home; goal = price / 2; nameGoal.Text = "half of the price"; graph.Money(Math.Ceiling(price / 1e5 + 0.7) * 1e5);
            Message = ran ? "You recorded this round. Move n to see each year." : $"Round {round + 1}. The taxi costs {R(price)} and loses {Num(rates[round])}% a year. After how many years is it worth half, with each method?";
        }

        protected override void Tick(double dt)
        {
            graph.Look(-10, 9); shownN = shownN < N ? Math.Min(N, shownN + dt * 1.8) : N; double end = Math.Min(Years, 1 / I), t = Waiting ? 0 : shownN;
            bool a = show != 2, b = show != 1; string key = $"{price}|{I}|{Waiting}|{show}|{graph.Top}|{graph.Step}";
            if (key != roadKey) { roadKey = key; Road(roadA, Straight, end, 0.35); Road(roadB, Reducing, Years, 1.25); }
            roadA.Visible = a && !Waiting; roadB.Visible = b && !Waiting; postsA.Clear(); postsB.Clear(); lost.Clear(); double w = graph.Step;
            for (int k = 0; k <= Years && !Waiting; k++)
            {
                double x = graph.X(k) - 7; if (k <= end + 1e-9) postsA.Block(x - 0.05, x + 0.05, 0, graph.Y(Straight(k)) - 0.06, -0.75, -0.45); postsB.Block(x - 0.05, x + 0.05, 0, graph.Y(Reducing(k)) - 0.06, -1.65, -1.35);
                if (k == 0 || k > shownN + 1e-9) continue; double before = Which == 1 ? Straight(k - 1) : Reducing(k - 1), after = Which == 1 ? Straight(k) : Reducing(k), z = Which == 1 ? -0.3 : -1.15;
                lost.Block(x - w * 0.3, x + w * 0.3, graph.Y(after) + 0.03, graph.Y(before), z - 0.16, z);   // what this year took away
            }
            postsA.Draw(a); postsB.Draw(b); lost.Draw();
            Put(taxiA, Straight, Math.Min(t, end), 0.65, t >= end); Put(taxiB, Reducing, t, 1.55, false); taxiA.Visible = a; taxiB.Visible = b;
            foreach (var taxi in new[] { taxiA, taxiB }) { taxi["Rust1"].Visible = t >= 3; taxi["Rust2"].Visible = t >= 6; taxi["Rust3"].Visible = t >= 9; }
            clothA.At = graph.At(flagA.Value, goal, 0.25); clothB.At = graph.At(flagB.Value, goal, 0.25); clothA.Visible = clothB.Visible = !free; half.Visible = goal > 0; nameGoal.Visible = goal > 0; if (goal > 0) nameGoal.To(graph.X(Years), graph.Y(goal)); nameGoal.Side = Waiting ? 110 : 60;
            graph.Plane.Put(gripA, graph.X(flagA.Value), graph.Y(goal)); graph.Plane.Put(gripB, graph.X(flagB.Value), graph.Y(goal)); gripA.Visible = gripB.Visible = Waiting;
            nameA.Visible = a && !Waiting; nameB.Visible = b && !Waiting; nameA.To(graph.X(end * 0.62), graph.Y(Straight(end * 0.62))); nameB.To(graph.X(8), graph.Y(Reducing(8)));
            if (ran && !free && !kept.Contains(round) && shownN == N && N == Years && !said) { said = true; Message = $"Half of the price: after {Num(0.5 / I, 1)} years on the straight line, and after {Num(HalfLife(I), 1)} years on the reducing balance. Your flags stood at {Num(flagA.Value)} and {Num(flagB.Value)}. Record it."; }
            if (Waiting) said = false;
        }

        /// <summary>A strip of road whose height is the value.</summary>
        void Road(Shape s, Func<double, double> value, double end, double near) => s.Sheet(40, 4, (u, v) =>
        {
            int side = (int)Math.Round(v * 4) % 4; double t = -0.6 + (end + 0.6) * u;               // the four edges of the strip
            return graph.Plane.At(graph.X(t), graph.Y(value(Math.Max(0, t)))) + new V3(0, side >= 2 ? -0.12 : 0, -near - (side == 1 || side == 2 ? 0 : 0.6));
        });
        void Put(Prop taxi, Func<double, double> value, double t, double forward, bool flat)
        { taxi.At = graph.At(t, value(t), forward); double d = 0.2, slope = flat || t == 0 ? 0 : (graph.Y(value(Math.Min(Years, t + d))) - graph.Y(value(Math.Max(0, t - d)))) / (graph.X(Math.Min(Years, t + d)) - graph.X(Math.Max(0, t - d))); taxi.Turn = new V3(0, 0, Math.Atan(slope) * 180 / Math.PI); }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the rounds first."; return null; }
            if (!ran) { Message = "Put the flags where you think they belong, and then press Drive."; return null; }
            if (shownN < N) { Message = "Wait until the taxis stop."; return null; }
            if (!kept.Add(round)) { Message = "You recorded this round already."; return null; }
            Message = round < 2 ? "Recorded. Go to the next round." : "Three rounds are done. Look for a pattern in the table, and answer the questions.";
            return new Cell[] { rates[round], 0.5 / I, HalfLife(I), 1 / I };
        }

        // ---- the questions
        Action Look(string say, double cost, double rate, double years, int road, bool hidden = true, double line = -1, string name = "") => () =>
        {
            free = true; hide = hidden; show = road; price = cost; i.Set(rate); exactI = Math.Abs(i.Value - rate) > 1e-9 ? rate : -1; n.Set(years); exactN = Math.Abs(n.Value - years) > 1e-9 ? years : -1; shownN = N; goal = line; nameGoal.Text = name == "" ? R(line) : name; Message = say;
            double top = cost * 1.18, size = Math.Pow(10, Math.Floor(Math.Log10(top))) / 2; graph.Money(Math.Ceiling(top / size) * size);
        };

        void Ask()
        {
            string[] owners = { "Zanele", "Mr Naidoo", "Bongani", "Mrs Botha", "Fatima" }; int o = Random.Next(5); string Who(int k) => owners[(o + k) % 5];
            Questions.Add(new Question
            {
                Concept = "The loss in each year", Marks = 1, Level = 1, Ask = "On the reducing balance, how much value does the taxi lose each year? Look at the orange blocks.",
                Options = new[] { "Less than in the year before", "The same amount every year", "More than in the year before", "Nothing after the first year" },
                Why = "The rate stays the same, but it is a percentage of a smaller value each year.",
                Slips = { new Slip { Option = 1, Code = "straight-line-loss", Help = "That is the straight line. Compare the heights of the orange blocks on the red road." }, new Slip { Option = 2, Code = "loss-grows", Help = "Is the red road steeper at the start or at the end?" } },
                Show = () => { Look("Each orange block is the value that was lost in that year.", home, rates[0], 8, 0, false)(); method.Index = 1; }
            });

            double p1 = 1000 * Random.Next(60, 260), r1 = new[] { 8, 9, 11, 12, 12.5, 13, 14 }[Random.Next(7)]; int n1 = Random.Next(3, 7);
            Questions.Add(new Question
            {
                Concept = "Value on a straight line", Marks = 2, Level = 1, Ask = $"{Who(0)} buys a bakery oven for {R(p1)}. It depreciates at {Num(r1)}% p.a. on the straight-line method. Calculate its value after {n1} years.",
                Reply = Reply.Money(p1 * (1 - r1 / 100 * n1)),
                Slips = { new Slip { Code = "used-reducing", Typed = () => Rand(p1 * Math.Pow(1 - r1 / 100, n1)), Help = "That is the reducing balance. On a straight line, each year takes away the same amount." }, new Slip { Code = "loss-only", Typed = () => Rand(p1 * r1 / 100 * n1), Help = "That is the value that was lost. How much is left?" }, new Slip { Code = "grew", Typed = () => Rand(p1 * (1 + r1 / 100 * n1)), Help = "The oven loses value. Which sign must be in the bracket?" } },
                Working = () => new[] { "`A = P(1 - in)`", $"`= {Num(p1)}(1 - {Rate(r1 / 100)} * {n1})`", $"`= {Rand(p1 * (1 - r1 / 100 * n1))}`" },
                Show = Look("On the straight road, the value drops by the same amount every year.", p1, r1, n1, 1), Prove = Look("Read the value on the straight line.", p1, r1, n1, 1, false)
            });

            double p2 = 1000 * Random.Next(150, 420), r2 = new[] { 11, 12.5, 14, 15, 16, 17.5, 18 }[Random.Next(7)]; int n2 = Random.Next(3, 8);
            Questions.Add(new Question
            {
                Concept = "Value on a reducing balance", Marks = 2, Level = 1, Ask = $"{Who(1)} buys a bakkie for {R(p2)}. It depreciates at {Num(r2)}% p.a. on the reducing-balance method. Calculate its value after {n2} years.",
                Reply = Reply.Money(p2 * Math.Pow(1 - r2 / 100, n2)),
                Slips = { new Slip { Code = "used-straight-line", Typed = () => Rand(Math.Max(0, p2 * (1 - r2 / 100 * n2))), Help = "That is the straight line. Here the rate is a percentage of what is left each year." }, new Slip { Code = "grew", Typed = () => Rand(p2 * Math.Pow(1 + r2 / 100, n2)), Help = "The bakkie loses value. Which sign must be in the bracket?" } },
                Working = () => new[] { "`A = P(1 - i)^n`", $"`= {Num(p2)}(1 - {Rate(r2 / 100)})^{n2}`", $"`= {Rand(p2 * Math.Pow(1 - r2 / 100, n2))}`" },
                Show = Look("On this road, each year starts from the value that is left.", p2, r2, n2, 2), Prove = Look("Read the value on the reducing balance.", p2, r2, n2, 2, false)
            });

            int n3 = Random.Next(4, 9), k3 = Random.Next(0, 4); double left = new[] { 1 / 2.0, 1 / 3.0, 1 / 4.0, 2 / 5.0 }[k3], r3 = (1 - left) / n3 * 100, p3 = 60000 * Random.Next(2, 9); string part = new[] { "half", "a third", "a quarter", "two fifths" }[k3], frac = new[] { "1/2", "1/3", "1/4", "2/5" }[k3];
            Questions.Add(new Question
            {
                Concept = "Rate on a straight line", Marks = 2, Level = 2, Unit = "%", Ask = $"After {n3} years, a machine is worth {part} of its price. It depreciated on the straight-line method. Determine the annual rate, as a percentage. Round to TWO decimals if you need to.",
                Reply = Reply.Exact($"{new Fraction(10000, 100) * (1 - Part(k3)) / n3}", rounded: 2),
                Slips = { new Slip { Code = "used-reducing", Typed = () => Fixed((1 - Math.Pow(left, 1.0 / n3)) * 100, 2), Help = "That is the rate for a reducing balance. Use `A = P(1 - in)`." }, new Slip { Code = "whole-loss", Typed = () => Fixed((1 - left) * 100, 2), Help = $"That percentage was lost in all {n3} years together." } },
                Working = () => new[] { "Take the price as `P`.", $"`{frac} P = P(1 - i * {n3})`", $"`{n3}i = 1 - {frac} = {1 - Part(k3)}`", $"`i = {(1 - Part(k3)) / n3}`, so the rate is {Num(r3)}% p.a." },
                Show = Look($"The dashed line is {part} of the price. The road must cross it in year {n3}. How much is lost in each year?", p3, 5, 0, 1, true, p3 * left, part + " of the price"),
                Prove = Look($"With this rate, the taxi reaches the dashed line in year {n3}.", p3, r3, n3, 1, false, p3 * left, part + " of the price")
            });

            double p4 = 1000 * Random.Next(180, 420), r4 = new[] { 11, 12, 13, 14, 15, 16, 18 }[Random.Next(7)], a4; do a4 = 5000 * Math.Round(p4 * (0.25 + 0.35 * Random.NextDouble()) / 5000); while (Math.Log(a4 / p4) / Math.Log(1 - r4 / 100) > 10); double n4 = Math.Log(a4 / p4) / Math.Log(1 - r4 / 100);
            Questions.Add(new Question
            {
                Concept = "Finding n with logarithms", Marks = 4, Level = 3, Unit = "years", Uses = new[] { "n" }, Ask = $"{Who(2)} has a taxi that cost {R(p4)}. It depreciates at {Num(r4)}% p.a. on the reducing balance. After how many years is it worth {R(a4)}? Round your answer to TWO decimals.",
                Reply = Reply.Rounded(n4, 2),
                Slips = { new Slip { Code = "used-straight-line", Typed = () => Fixed((1 - a4 / p4) / (r4 / 100), 2), Help = "That is the straight line. Use `A = P(1 - i)^n`, and then logarithms." }, new Slip { Code = "wrong-base", Typed = () => Fixed(-Math.Log(a4 / p4) / Math.Log(1 + r4 / 100), 2), Help = "The base of the power is `1 - i`, because the value goes down." } },
                Working = () => new[] { $"`{Num(a4)} = {Num(p4)}(1 - {Rate(r4 / 100)})^n`", $"`{Num(1 - r4 / 100)}^n = {Num(a4)}/{Num(p4)}`", $"`n = log({Num(a4)}/{Num(p4)})/(log {Num(1 - r4 / 100)})`", $"`n = {Fixed(n4, 2)}` years" },
                Show = Look("Move n until the taxi stands on the dashed line. Use that to check your calculation.", p4, r4, 0, 2, true, a4), Prove = Look("The red road crosses the dashed line at this time.", p4, r4, n4, 2, false, a4)
            });

            double p5 = 1000 * Random.Next(9, 24), r5 = 12 + 0.5 * Random.Next(0, 17); int n5 = Random.Next(3, 7); double a5 = Math.Round(p5 * Math.Pow(1 - r5 / 100, n5)); if (r5 % 1 == 0) a5 = Math.Round(a5 / 10) * 10 + 4; double i5 = (1 - Math.Pow(a5 / p5, 1.0 / n5)) * 100;
            Questions.Add(new Question
            {
                Concept = "Rate on a reducing balance", Marks = 3, Level = 2, Unit = "%", Ask = $"A laptop cost {R(p5)}. After {n5} years its value on the reducing-balance method is {R(a5)}. Calculate the annual rate of depreciation, as a percentage rounded to TWO decimals.",
                Reply = Reply.Rounded(i5, 2),
                Slips = { new Slip { Code = "used-straight-line", Typed = () => Fixed((1 - a5 / p5) / n5 * 100, 2), Help = "That is the straight line. Use `A = P(1 - i)^n`." }, new Slip { Code = "what-is-left", Typed = () => Fixed(100 - i5, 2), Help = "The root gives `1 - i`: the part that is left. Which part is lost?" } },
                Working = () => new[] { $"`{Num(a5)} = {Num(p5)}(1 - i)^{n5}`", $"`1 - i = root({n5} ; {Num(a5)}/{Num(p5)})`", $"`i = 1 - {Num(1 - i5 / 100, 4)}... = {Num(i5 / 100, 4)}...`", $"The rate is {Fixed(i5, 2)}% p.a." },
                Show = Look($"The dashed line is {R(a5)}. The road must reach it in year {n5}.", p5, 8, 0, 2, true, a5), Prove = Look($"With this rate, the value reaches the dashed line in year {n5}.", p5, i5, n5, 2, false, a5)
            });

            Questions.Add(new Question
            {
                Concept = "Worth nothing", Marks = 1, Level = 2, Ask = "With which method is the taxi worth R0 one day?",
                Options = new[] { "Only on the straight line", "Only on the reducing balance", "With both methods", "With neither method" },
                Why = "On the straight line, `1 - in = 0` when `n = 1/i`. On the reducing balance, a part of the value is always left, because `(1 - i)^n` is never 0.",
                Slips = { new Slip { Option = 2, Code = "power-becomes-zero", Help = "Can you multiply by `0,8` again and again and reach 0?" } },
                Show = () => { Look("Follow both roads to year 12. Which one touches the ground?", home, 20, 12, 0, false)(); }
            });
        }
        static Fraction Part(int k) => new[] { new Fraction(1, 2), new Fraction(1, 3), new Fraction(1, 4), new Fraction(2, 5) }[k];
    }
}
