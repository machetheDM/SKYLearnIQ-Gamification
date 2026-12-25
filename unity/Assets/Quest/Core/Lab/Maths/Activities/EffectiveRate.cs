using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// One year as a staircase: every step is a day on which interest is added. The learner finds nominal rates that give the
    /// same effective rate when interest is added twice, four times and twelve times a year.
    /// </summary>
    public class EffectiveRate : MathsActivity
    {
        const string InkI = "FBBF24", InkM = "4ADE9C", Gold = "F0A818", Red = "DC2626", Purple = "7C3AED"; const double Saved = 1000;
        static readonly int[] Times = { 1, 2, 4, 12 }; static readonly string[] Often = { "Yearly", "Half-yearly", "Quarterly", "Monthly" }, Words = { "annually", "half-yearly", "quarterly", "monthly" }, One = { "year", "half-year", "quarter", "month" };
        double goal, line, month = 12, exact = -1; bool climbing, hide, free; readonly HashSet<int> kept = new HashSet<int>();
        FinanceGraph graph; LabChoice often; LabSlider rate; FinanceStacks simple, extra; Prop person; Curve target; Name nameTarget, nameRed;

        public override string Id => "effective-rate";
        public override string Title => "The staircase of one year";
        public override string Topic => MathsTopic.Finance;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See why 12% a year is more than 12% when interest is added every month. Change between nominal and effective interest rates.";
        public override string[] Method => new[]
        {
            "Palesa saves R1 000 for one year. Each step of the staircase is a day on which interest is added. The height is all the interest so far.",
            "Choose how often interest is added, and look at the red part. It is interest on interest.",
            "The dashed line is what an account with interest once a year pays. Choose Half-yearly, and move the nominal rate until the top step reaches the line. Record it.",
            "Do the same for Quarterly and Monthly. Then answer the questions."
        };
        public override string Model => "Every month counts as one twelfth of a year here. A real bank counts days, and it may ask for costs.";
        public override string[] DataSheet => new[] { "`1 + i_(\"eff\") = (1 + i_(\"nom\")/m)^m`", "`m` is how many times a year interest is added.", "`A = P(1 + i)^n`" };
        const string Eff = "i_(\"eff\")", Nom = "i_(\"nom\")";

        protected override void Build()
        {
            graph = new FinanceGraph(Scene); graph.Time(12, 1, 1, "months", 2.2);
            target = graph.Plane.Curve(Purple, u => line > 0 ? graph.Y(line * Saved) : double.NaN); target.Dashed = true; target.Pixels = 4;
            simple = new FinanceStacks(Scene, Gold); extra = new FinanceStacks(Scene, Red); person = Scene.Add("FinancePerson"); person.Scale = 0.85;
            nameTarget = graph.Plane.Name("", 0, 0, 90, "5B21B6"); nameRed = graph.Plane.Name("interest on interest", 0, 0, 160, "B91C1C"); nameTarget.Pixels = nameRed.Pixels = 14;
            often = Choice("often", "Interest is added", Often, () => { month = 12; climbing = false; Hint(); });
            rate = Slider("rate", "Nominal interest rate a year", 5, 30, 0.05, 12, "%", () => { exact = -1; Hint(); }); rate.Format = _ => Percent(I);
            Button("climb", "Climb the stairs", () => { month = 0; climbing = true; });
            Button("back", "Back to the task", Task, true).Visible = () => free;
            Read("Effective rate", () => hide ? "?" : Fixed(E * 100, 2) + "%"); Read("R1 000 grows to", () => hide ? "?" : Rand(Saved * (1 + E)));
            Formula = () => hide ? $"`1 + {Eff} = ?`" : $"`1 + {Eff} = (1 + {Ink(InkI, Rate(I))}/{Ink(InkM, M.ToString())})^{Ink(InkM, M.ToString())} = {Num(1 + E, 4)}`";
            Table.Columns = new[] { new Column("Interest is added"), new Column("`m`", "", 0), new Column("Nominal rate", "%"), new Column("Effective rate", "%") };
            goal = (10 + 0.5 * Random.Next(0, 21)) / 100; Task(); Ask();
        }

        int M => Times[often.Index]; double I => (exact > 0 ? exact : rate.Value) / 100; double E => Effective(I, M);
        static double Effective(double nominal, int m) => Math.Pow(1 + nominal / m, m) - 1;
        static double Nominal(double effective, int m) => m * (Math.Pow(1 + effective, 1.0 / m) - 1);
        bool Reached => Math.Abs(E - goal) < 0.00035;

        void Task()
        {
            free = hide = false; line = goal; month = 12; climbing = false; rate.Set(8); exact = -1; often.Set(1); graph.Money(Top(goal));
            Message = kept.Count == 3 ? "All three are done. Answer the questions, or play with the rates." : $"An account with interest once a year pays {Percent(goal)}. Which nominal rate reaches the same line when interest is added half-yearly, quarterly or monthly?";
        }
        static double Top(double e) => Math.Ceiling(e * 1.3 * Saved / 50) * 50;
        void Hint()
        {
            if (free) return; if (kept.Count == 3) return;
            Message = M == 1 ? "Once a year, there is only one step, and no interest on interest." : kept.Contains(M) ? $"You recorded {Words[often.Index]} already. Choose another one." : Reached ? "The top step reaches the line. Record it." : E > goal ? "The staircase is too high. Is a lower nominal rate enough?" : "The staircase is too low.";
        }

        protected override void Tick(double dt)
        {
            graph.Look(-14, 10); graph.Money(Top(Math.Max(E, line))); if (climbing) { month = Math.Min(12, month + dt * 2.6); if (month >= 12) climbing = false; }
            simple.Clear(); extra.Clear(); double half = graph.Step, wide = 12.0 / M;
            for (int k = 1; k <= M; k++)
            {
                double x0 = graph.X(k * wide) - 7, x1 = k == M ? x0 + 1.9 * half : graph.X((k + 1) * wide) - 7, flat = graph.Y(Saved * I / M * k), all = graph.Y(Saved * (Math.Pow(1 + I / M, k) - 1)), gap = Math.Min(0.03, half * 0.05);
                simple.Block(x0 + gap, x1 - gap, 0, flat, -1.5, -0.2); extra.Block(x0 + gap, x1 - gap, flat, all, -1.5, -0.2);
            }
            simple.Draw(); extra.Draw();
            int done = (int)Math.Floor(month / wide + 1e-9); double up = graph.Y(Saved * (Math.Pow(1 + I / M, done) - 1)), foot = graph.X(month) - 7 + (month >= 12 ? half : 0.3), into = month / wide - done;
            person.At = new V3(foot, up, -0.85); double swing = climbing ? 26 * Math.Sin(month * 7) : 0; person["LegA"].Turn = new V3(0, 0, swing); person["LegB"].Turn = new V3(0, 0, -swing);
            nameTarget.Visible = target.Visible = line > 0; if (line > 0) { nameTarget.Text = $"{Percent(line)} once a year"; nameTarget.To(graph.X(3), graph.Y(line * Saved)); }
            nameRed.Visible = M > 1; nameRed.To(graph.X(M == 2 ? 6.5 : 9), graph.Y(Saved * (Math.Pow(1 + I / M, Math.Floor(9 / wide + 1e-9)) - 1)));
        }

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the task first."; return null; }
            if (M == 1) { Message = "Choose Half-yearly, Quarterly or Monthly."; return null; }
            if (kept.Contains(M)) { Message = "You recorded this one already. Choose another one."; return null; }
            if (!Reached) { Message = "The top step must reach the dashed line first."; return null; }
            kept.Add(M); Message = kept.Count < 3 ? "Recorded. Now choose how often again. Will the nominal rate be higher or lower?" : "All three are done. Compare the nominal rates in the table, and answer the questions.";
            return new Cell[] { Often[often.Index], (double)M, I * 100, E * 100 };
        }

        // ---- the questions
        Action Look(string say, double nominal, int m, bool hidden = true, double mark = -1) => () =>
        { free = true; hide = hidden; rate.Set(nominal); often.Set(Array.IndexOf(Times, m)); exact = Math.Abs(rate.Value - nominal) > 1e-9 ? nominal : -1; line = mark; month = 12; climbing = false; Message = say; };

        void Ask()
        {
            string Often2(int m) => Words[Array.IndexOf(Times, m)]; string Period(int m) => One[Array.IndexOf(Times, m)];
            int m1 = new[] { 2, 4, 12 }[Random.Next(3)], years = Random.Next(3, 7); double r1 = m1 == 12 ? new[] { 6, 7.8, 9, 10.2, 11.4, 15 }[Random.Next(6)] : new[] { 7, 9, 10, 11, 13, 15 }[Random.Next(6)];
            Questions.Add(new Question
            {
                Concept = "Rate and number of periods", Marks = 2, Level = 1, Ask = $"Money is invested at {Num(r1)}% p.a., compounded {Often2(m1)}, for {years} years. Fill in the rate for one {Period(m1)} and the number of times that interest is added.",
                Gaps = new Gaps
                {
                    Heads = new[] { "What we need", "Value" }, Rows = new[] { $"Rate for one {Period(m1)} | [0]", "Number of periods `n` | [1]" },
                    All = new[]
                    {
                        new Gap($"`{Rate(r1 / 100)}/{m1}`", $"`{Rate(r1 / 100)}`", $"`{Rate(r1 / 100)} * {m1}`", $"`{Rate(r1 / 100)}/{years}`") { Help = $"How many times a year is interest added? Each time gives that part of {Num(r1)}%." },
                        new Gap($"`{years * m1}`", $"`{years}`", $"`{m1}`", $"`{years + m1}`") { Help = $"Count every {Period(m1)} in {years} years." }
                    }
                },
                Why = $"Interest is added {m1} times a year. So the rate is divided by {m1}, and {years} years have `{years} * {m1} = {years * m1}` periods.",
                Show = Look("Count the steps of one year.", r1, m1)
            });

            int m2 = new[] { 4, 12, 2 }[Random.Next(3)]; double r2 = 7 + 0.5 * Random.Next(0, 27), e2 = Effective(r2 / 100, m2) * 100;
            Questions.Add(new Question
            {
                Concept = "From nominal to effective", Marks = 3, Level = 2, Unit = "%", Ask = $"An account pays {Num(r2)}% p.a., compounded {Often2(m2)}. Calculate the effective annual interest rate, as a percentage rounded to TWO decimals.",
                Reply = Reply.Rounded(e2, 2),
                Slips = { new Slip { Code = "nominal-again", Typed = () => Fixed(r2, 2), Help = "That is the nominal rate. The effective rate also counts interest on interest." }, new Slip { Code = "forgot-to-divide", Typed = () => Fixed((Math.Pow(1 + r2 / 100, m2) - 1) * 100, 2), Help = $"Divide the nominal rate by {m2} first." }, new Slip { Code = "forgot-minus-one", Typed = () => Fixed(e2 + 100, 2), Help = $"The power gives `1 + {Eff}`. Take the 1 away." }, new Slip { Code = "found-nominal", Typed = () => Fixed(Nominal(r2 / 100, m2) * 100, 2), Help = $"You worked the other way round. {Num(r2)}% is the nominal rate here." } },
                Working = () => new[] { $"`1 + {Eff} = (1 + {Nom}/m)^m`", $"`1 + {Eff} = (1 + {Rate(r2 / 100)}/{m2})^{m2}`", $"`{Eff} = {Num(e2 / 100, 4)}...`", $"The effective rate is {Fixed(e2, 2)}% p.a." },
                Show = Look("The top step shows the interest of a whole year. The effective rate is that part of R1 000.", r2, m2), Prove = Look("Read the effective rate.", r2, m2, false)
            });

            int m3 = m2 == 12 ? 4 : 12; double e3 = 8 + 0.25 * Random.Next(0, 49), n3 = Nominal(e3 / 100, m3) * 100;
            Questions.Add(new Question
            {
                Concept = "From effective to nominal", Marks = 3, Level = 2, Unit = "%", Uses = new[] { "rate" }, Ask = $"The effective interest rate is {Num(e3)}% p.a. Interest is compounded {Often2(m3)}. Calculate the nominal annual rate, as a percentage rounded to TWO decimals.",
                Reply = Reply.Rounded(n3, 2),
                Slips = { new Slip { Code = "found-effective", Typed = () => Fixed(Effective(e3 / 100, m3) * 100, 2), Help = $"You worked the other way round. {Num(e3)}% is the effective rate here, so the nominal rate must be lower." }, new Slip { Code = "rate-of-one-period", Typed = () => Fixed(n3 / m3, 2), Help = $"That is the rate for one {Period(m3)}. How many of them make a year?" } },
                Working = () => new[] { $"`1 + {Rate(e3 / 100)} = (1 + {Nom}/{m3})^{m3}`", $"`{Nom}/{m3} = root({m3} ; {Num(1 + e3 / 100, 4)}) - 1`", $"`{Nom} = {m3}(root({m3} ; {Num(1 + e3 / 100, 4)}) - 1) = {Num(n3 / 100, 4)}...`", $"The nominal rate is {Fixed(n3, 2)}% p.a." },
                Show = Look("Move the nominal rate until the top step is at the dashed line. That checks your calculation.", 5, m3, true, e3 / 100), Prove = Look("With this nominal rate, the top step reaches the dashed line.", n3, m3, false, e3 / 100)
            });

            double a4, b4, ea, eb; do { a4 = 8 + 0.25 * Random.Next(0, 25); b4 = a4 + 0.05 * Random.Next(1, 14); ea = Effective(a4 / 100, 12) * 100; eb = Effective(b4 / 100, 2) * 100; } while (Math.Abs(ea - eb) < 0.06); bool first = ea > eb;
            Questions.Add(new Question
            {
                Concept = "The better investment", Marks = 3, Level = 3, Ask = $"Bank X pays {Num(a4)}% p.a., compounded monthly. Bank Y pays {Num(b4)}% p.a., compounded half-yearly. Which bank is better for a saver, and why?",
                Options = new[]
                {
                    $"Bank {(first ? "X" : "Y")}, because its effective rate is {Fixed(first ? ea : eb, 2)}% and that of the other is {Fixed(first ? eb : ea, 2)}%",
                    $"Bank {(first ? "Y" : "X")}, because {(first ? "its nominal rate is higher" : "it adds interest more often")}",
                    $"Bank {(first ? "Y" : "X")}, because its effective rate is {Fixed(first ? ea : eb, 2)}% and that of the other is {Fixed(first ? eb : ea, 2)}%",
                    "They are equal, because both rates are for one year"
                },
                Why = $"X: `(1 + {Rate(a4 / 100)}/12)^12 - 1 = {Num(ea / 100, 4)}`. Y: `(1 + {Rate(b4 / 100)}/2)^2 - 1 = {Num(eb / 100, 4)}`. Compare the effective rates.",
                Slips = { new Slip { Option = 1, Code = first ? "compared-nominal" : "compared-how-often", Help = "Both the rate and how often it is added count. Work out both effective rates." }, new Slip { Option = 2, Code = "mixed-up-banks", Help = "Calculate again: which effective rate belongs to which bank?" }, new Slip { Option = 3, Code = "nominal-is-enough", Help = "What does the red part of the staircase tell you?" } },
                Show = Look("This is Bank X. Choose Half-yearly and its own rate to see Bank Y. Calculate both effective rates.", a4, 12), Prove = Look("This is the better bank. The dashed line is the effective rate of the other one.", first ? a4 : b4, first ? 12 : 2, false, (first ? eb : ea) / 100)
            });

            Questions.Add(new Question
            {
                Concept = "More steps in a year", Marks = 1, Level = 2, Ask = "Look at your table. The effective rate stays the same, but interest is added more often. What happens to the nominal rate?",
                Options = new[] { "It becomes a little lower each time", "It becomes a little higher each time", "It stays the same", "It is divided by the number of steps" },
                Why = "More steps give more interest on interest. So a lower nominal rate is enough to reach the same effective rate.",
                Slips = { new Slip { Option = 1, Code = "nominal-direction", Help = "Read the column of the nominal rate from half-yearly to monthly." }, new Slip { Option = 3, Code = "rate-of-one-period", Help = "Only the rate for one step is divided. Read the nominal rates in your table." } },
                Show = () => { Task(); Message = "Compare the three nominal rates in your table."; }
            });

            int m6 = m1 == 4 ? 12 : 4, y6 = Random.Next(2, 6); double p6 = 500 * Random.Next(8, 50), r6 = 6 + 0.25 * Random.Next(2, 26), a6 = Compound(p6, r6 / 100 / m6, y6 * m6);
            Questions.Add(new Question
            {
                Concept = "Amount with more periods in a year", Marks = 3, Level = 2, Ask = $"{R(p6)} is invested at {Num(r6)}% p.a., compounded {Often2(m6)}. How much is in the account after {y6} years?",
                Reply = Reply.Money(a6),
                Slips = { new Slip { Code = "compounded-yearly", Typed = () => Rand(Compound(p6, r6 / 100, y6)), Help = $"That is right if interest is added once a year. Here it is added every {Period(m6)}." }, new Slip { Code = "periods-not-changed", Typed = () => Rand(Compound(p6, r6 / 100 / m6, y6)), Help = $"The rate for one {Period(m6)} is right. Now count all the {Period(m6)}s for `n`." }, new Slip { Code = "rate-not-divided", Typed = () => Rand(Compound(p6, r6 / 100, y6 * m6)), Help = $"The number of periods is right. What is the rate for one {Period(m6)}?" } },
                Working = () => new[] { "`A = P(1 + i)^n`", $"`= {Num(p6)}(1 + {Rate(r6 / 100)}/{m6})^({y6} * {m6})`", $"`= {Rand(a6)}`" },
                Show = Look($"One year has {m6} steps. How many steps are there in {y6} years?", r6, m6)
            });
        }
    }
}
