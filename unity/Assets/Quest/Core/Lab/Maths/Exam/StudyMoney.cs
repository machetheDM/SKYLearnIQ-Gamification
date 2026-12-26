using System;
using static Quest.Lab.Exact;
using static Quest.Lab.FinanceSums;

namespace Quest.Lab
{
    /// <summary>
    /// How long? A gift grows until it reaches a goal, and then a student takes the same amount out every month. One view shows the years in
    /// which the gift grows, and the other one the months of the studies. Both numbers of periods need logarithms.
    /// </summary>
    public class StudyMoney : MathsProblem
    {
        const string InkX = "FBA94C", InkI = "FBBF24", InkN = "4ADE9C", InkP = "7DB4FF", Blue = "2563EB", PaleBlue = "A9C4F2", Orange = "EA7A17", PaleOrange = "F8D3AE", Teal = "0D9488", PaleTeal = "A7D8D2", Red = "DC2626"; const double LastX = 10.2; const int Course = 48;
        int n, full; double gift, goal, quarterly, monthly, x;                             // n: the quarters until the goal; full: the full withdrawals
        double J => quarterly / 4; double I => monthly / 12; double Reached => Compound(gift, J, n); double Over => Reached - goal; double Rest => Balance(goal, I, x, full) * (1 + I); double Fair => Instalment(goal, I, Course); double Ever => goal * I;
        FinanceGraph graph; FinanceStacks own, ownLater, grown, grownLater, left, leftLater, outs; Curve line; Prop student; LabChoice view, plan; LabSlider quarter, month; Handle grip; Name nameGift, nameGoal, tag, nameOut; Question first, over, many, last, fair, ever;

        public override string Id => "exam-finance-how-long";
        public override string Title => "How long does the study money last?";
        public override string Topic => MathsTopic.Finance;
        public override string Aim => "A gift grows until there is enough money to study, and then the student takes money out every month. Use logarithms to find how long each part takes.";
        public override string[] Problem => new[]
        {
            $"Mrs Sithole from Mthatha invests {R(gift)} for the studies of her granddaughter Anathi. The interest is {Percent(quarterly)} p.a., compounded quarterly. Nobody puts more money in or takes any out.",
            $"Anathi will begin to study at the end of the first quarter in which the investment is worth {R(goal)} or more. A quarter is 3 months.",
            $"On that day, she puts exactly {R(goal)} into a study account that earns {Percent(monthly)} p.a., compounded monthly. She uses the money that is left over to buy books.",
            $"She plans to take {R(x)} out of the study account at the end of every month. The first withdrawal is one month after she opens the account. Her course takes {Course / 12} years."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P1, question 6", "NSC May/June 2025 P1, question 7", "NSC November 2021 P1, question 8" };
        public override string Model => "The interest rates stay the same here. In real life they change, prices go up every year, and a student also has costs that are not the same each month.";
        public override string[] DataSheet => new[] { "`A = P(1 + i)^n`", "`F = (x((1 + i)^n - 1))/i`", "`P = (x(1 - (1 + i)^(-n)))/i`" };

        static double Part(double v) => v - Math.Floor(v);
        /// <summary>The rounded amounts of the working also give the rounded answer.</summary>
        static bool Tidy(double a, double b) => Math.Abs(Cents(a) - Cents(b) - Cents(a - b)) < 0.001;
        double Grows => Math.Log(goal / gift) / Math.Log(1 + J); double Lasts => Payments(goal, I, x);

        protected override void Build()
        {
            do
            {
                goal = 5000 * Random.Next(32, 45); gift = 1000 * Math.Round(goal * (0.5 + 0.13 * Random.NextDouble()) / 1000); quarterly = Math.Round((7.6 + 0.2 * Random.Next(0, 13)) / 100, 4); monthly = Math.Round((6.3 + 0.3 * Random.Next(0, 10)) / 100, 4); x = 100 * Random.Next(46, 72);
                n = (int)Math.Ceiling(Grows); full = (int)Math.Floor(Lasts);
            }
            while (n < 22 || n > 35 || full < 29 || full > 43 || full % 6 == 0 || Part(Grows) < 0.15 || Part(Grows) > 0.85 || Part(Lasts) < 0.15 || Part(Lasts) > 0.85 || quarterly == monthly || Math.Ceiling(goal / x) == full || !Tidy(Compound(goal, I, full), FinanceSums.Future(x, I, full)));

            graph = new FinanceGraph(Scene); graph.Money(Math.Max(goal * 1.22, Compound(gift, J, 36) * 1.08));
            ownLater = Stacks(PaleBlue); own = Stacks(Blue); grownLater = Stacks(PaleOrange); grown = Stacks(Orange); leftLater = Stacks(PaleTeal); left = Stacks(Teal); outs = Stacks(Red); student = Scene.Add("FinanceStudent", 5.1, 0, -1.1); student.Scale = 1.9;
            line = graph.Plane.Curve("7C2D12", u => u >= 0 && u <= LastX + 0.3 ? graph.Y(goal) : double.NaN); line.Dashed = true;
            nameGift = Name("1D4ED8", $"the gift {R(gift)}"); nameGoal = Name("7C2D12", $"goal {R(goal)}"); tag = Name("334155"); nameOut = Name("B91C1C");
            view = Choice("view", "Look at", new[] { "The gift grows", "The study years" }); plan = Choice("plan", "Money that she takes out", new[] { $"{R(x)} a month", $"{Course} equal amounts", "The account stays the same" });
            quarter = Slider("quarter", "Quarters after the gift", 0, 36, 1, 0, ""); month = Slider("month", "Months of study", 0, Course, 1, 0, ""); quarter.Format = month.Format = v => Num(v); quarter.Visible = () => !Study; month.Visible = plan.Visible = () => Study;
            grip = graph.Plane.Grip("time", "time", 1, 0, (u, y) => { double t = graph.Time(u); if (Study) month.Set(Math.Round(t)); else quarter.Set(Math.Round(4 * t)); }, 0, "047857"); Ask();
            Read("In the account", () => Known ? Rand(Study ? After(K) : Compound(gift, J, K)) : "?"); Read("Withdrawal each month", () => !Study ? "none" : plan.Index == 0 ? R(x) : Answered ? Rand(Out) : "?");
            Formula = () =>
            {
                if (!Study) return Known && K > 0 ? $"`{Ink(InkP, Num(gift))}(1 + {Ink(InkI, Rate(quarterly) + "/4")})^{Ink(InkN, $"{K}")} = {Fixed(Compound(gift, J, K), 2)}`" : $"`\"{R(gift)} grows to {R(goal)} or more\"`";
                string i = Ink(InkI, Rate(monthly) + "/12"); if (!Answered || K == 0) return "`\"account\" = \"before\" + \"interest\" - \"withdrawal\"`"; if (plan.Index == 2) return $"`{Num(goal)} * {i} = {Ink(InkX, Fixed(Ever, 2))}`";
                return plan.Index == 0 && K > full ? "The account is empty" : $"`{Num(goal)}(1 + {i})^{Ink(InkN, $"{K}")} - ({Ink(InkX, Amount(Out))}((1 + {i})^{Ink(InkN, $"{K}")} - 1))/({i})`";
            };
            Message = "The blue part is the gift, and the orange part is the interest. Move the slider and watch the interest grow. Choose The study years when you get to 1.3.";
        }
        FinanceStacks Stacks(string colour) => new FinanceStacks(Scene, colour);
        Name Name(string colour, string text = "") { var s = graph.Plane.Name(text, 0, 0, 60, colour); s.Pixels = 14; return s; }

        bool Study => view.Index == 1; int K => (int)Math.Round(Study ? month.Value : quarter.Value);
        double Out => plan.Index == 0 ? x : plan.Index == 1 ? Fair : Ever;
        /// <summary>Until the learner has the number of periods, the scene shows only some of the columns, so that nobody can count them.</summary>
        int Jump => !Study ? first.Closed ? 1 : 4 : plan.Index == 0 && !many.Closed ? 6 : 1;
        bool Answered => plan.Index == 0 ? last.Closed : plan.Index == 1 ? fair.Closed : ever.Closed;
        bool Known => K == 0 || (Study ? Answered : over.Closed);
        /// <summary>The study account right after the withdrawal of month k.</summary>
        double After(int k) => plan.Index == 2 ? goal : plan.Index == 0 && k > full ? 0 : Math.Max(0, Balance(goal, I, Out, k));
        double Taken(int k) => k == 0 ? 0 : plan.Index != 0 || k <= full ? Out : k == full + 1 ? Rest : 0;

        protected override void Pose(double dt)
        {
            graph.Look(-9, 8, 70, 100); foreach (var s in new[] { own, ownLater, grown, grownLater, left, leftLater, outs }) s.Clear(); graph.LastUnit = Study ? "months" : "years"; int end = Study ? Course : 9;
            graph.Time(end, Study ? 6 : 1, 0, "", (14 / LastX - 1) * end / (Study ? 6 : 1)); int jump = Jump; var now = Study ? month : quarter; if (K % jump != 0) now.Value = Math.Round(now.Value / jump) * jump;
            double wide = LastX / (Study ? Course : 36), w = wide * (jump == 1 ? 0.42 : 1.1);
            for (int k = 0; k <= (Study ? Course : 36); k += jump)
            {
                double u = k * wide - 7, a = u - w, b = u + w; bool done = k <= K;
                if (Study) { double h = graph.Y(After(k)); (done ? left : leftLater).Block(a, b, 0, h, -0.65, -0.3); if (done) outs.Block(a, b, h, h + graph.Y(Taken(k)), -0.65, -0.3); continue; }
                double g = graph.Y(gift); (done ? own : ownLater).Block(a, b, 0, g, -0.65, -0.3); (done ? grown : grownLater).Block(a, b, g, graph.Y(Compound(gift, J, k)), -0.65, -0.3);
            }
            foreach (var s in new[] { own, ownLater, grown, grownLater, left, leftLater, outs }) s.Draw(); graph.Front(grip, Study ? K : K / 4.0, 1.0);
            student.Scale = Study ? 1.9 : 1.2 + 0.7 * K / 36; student["Gown"].Visible = student["Cap"].Visible = Study && K == Course && plan.Index > 0;
            line.Visible = !Study || plan.Index == 2; nameGoal.Visible = !Study; nameGift.Visible = !Study; nameGoal.To(graph.X(1.6), graph.Y(goal)); nameGoal.Side = 90; nameGift.To(graph.X(0.4), graph.Y(gift)); nameGift.Side = 80;
            bool empty = Study && plan.Index == 0 && K > full; double top = Study ? After(K) + Taken(K) : Compound(gift, J, K); tag.Visible = Known && (Study || K > 0); tag.Text = empty && K > full + 1 ? "empty" : R(Study ? After(K) : top); tag.To(K * wide, graph.Y(top)); tag.Side = Study ? 60 : 110;
            nameOut.Visible = Study && K > 0 && !tag.Visible; nameOut.Text = plan.Index == 0 ? $"takes out {R(x)}" : "takes out: ?"; nameOut.To(K * wide, graph.Y(top)); nameOut.Side = 50;
        }

        Action Look(string say, int which, int at = 0, int how = 0) => () => { view.Index = which; plan.Index = how; (which == 0 ? quarter : month).Value = at; Message = say; };

        void Ask()
        {
            string j = $"{Rate(quarterly)}/4", i = $"{Rate(monthly)}/12"; double grows = Grows, lasts = Lasts, owed = Balance(goal, I, x, full), inside = 1 - goal * I / x;
            Questions.Add(first = new Question
            {
                Number = "1.1", Concept = "How long an amount needs to grow", Marks = 4, Level = 2, Unit = "quarters", Ask = $"After how many quarters is the investment worth {R(goal)} or more for the first time? Give a whole number.", Reply = Reply.Exact($"{n}"),
                Slips =
                {
                    new Slip { Code = "rounded-down", Typed = () => $"{n - 1}", Help = $"At the end of that quarter, the investment is still a little less than {R(goal)}. Interest is added only at the end of a quarter." },
                    new Slip { Code = "not-a-whole-number", Typed = () => Num(grows, 2), Help = "Interest is added only at the end of a quarter. Which whole number do you need?" },
                    new Slip { Code = "simple-interest", Typed = () => $"{Math.Ceiling((goal / gift - 1) / J)}", Help = "That is with simple interest. Compound interest also earns interest." },
                    new Slip { Code = "rate-not-divided", Typed = () => $"{Math.Ceiling(Math.Log(goal / gift) / Math.Log(1 + quarterly))}", Help = "The interest is compounded quarterly. What is the rate for one quarter?" },
                    new Slip { Code = "used-months", Typed = () => $"{Math.Ceiling(Math.Log(goal / gift) / Math.Log(1 + quarterly / 12))}", Help = "There are 4 quarters in a year, and not 12." }
                },
                Working = () => new[] { "`A = P(1 + i)^n`", $"`{Num(goal)} = {Num(gift)}(1 + {j})^n`", $"`n = log_(1 + {j}) ({Num(goal)}/{Num(gift)}) = {Num(grows, 2)}`", $"Interest is added only at the end of a quarter, so it takes {n} quarters." },
                Show = Look("The dashed line is the goal. Here you see one column for each year. In which year does the investment pass the line?", 0), Prove = Look($"After {n} quarters, the investment is above the line for the first time.", 0, n)
            });
            Questions.Add(over = new Question
            {
                Number = "1.2", Concept = "The value on that day", Marks = 2, Level = 1, Ask = "How much money is left over for books on the day that she opens the study account?", Reply = Reply.Money(Over),
                Follow = () => { double v = Compound(gift, J, Math.Round(first.TypedValue)) - goal; return first.Missed && v > 0 && v < goal ? Reply.Money(v) : null; },
                Slips = { new Slip { Code = "gave-the-whole-value", Typed = () => Rand(Reached), Help = $"That is the whole investment on that day. How much of it does she put into the study account?" }, new Slip { Code = "gave-the-interest", Typed = () => Rand(Reached - gift), Help = $"That is the interest. She uses only the part above {R(goal)} for books." } },
                Working = () => new[] { $"`A = {Num(gift)}(1 + {j})^{n} = {Fixed(Reached, 2)}`", $"Left over: `{Fixed(Reached, 2)} - {Num(goal)} = {Fixed(Over, 2)}`, so {Rand(Over)}." },
                Show = Look("The interest is added at the end of a quarter, so the investment is a little above the line on the day when she begins. How far above?", 0), Prove = Look("Read the value of the investment on this day, and take the goal away.", 0, n)
            });
            Questions.Add(many = new Question
            {
                Number = "1.3", Concept = "How many withdrawals an account can pay", Marks = 5, Level = 3, Unit = "withdrawals", Ask = $"How many full withdrawals of {R(x)} can Anathi make from the study account?", Reply = Reply.Exact($"{full}"),
                Slips =
                {
                    new Slip { Code = "not-a-whole-number", Typed = () => Num(lasts, 2), Help = "She can't make a part of a full withdrawal. Which whole number do you need?" },
                    new Slip { Code = "rounded-up", Typed = () => $"{full + 1}", Help = $"There isn't enough money for the last one of these. A full withdrawal is {R(x)}." }, new Slip { Code = "no-interest", Typed = () => $"{Math.Floor(goal / x)}", Help = "That is without interest. The money that is still in the account earns interest every month." },
                    new Slip { Code = "used-future-value", Typed = () => $"{Math.Floor(Math.Log(1 + goal * I / x) / Math.Log(1 + I))}", Help = $"The {R(goal)} is there at the start, before the first withdrawal. Use the formula for `P`." }
                },
                Working = () => new[] { "`P = (x(1 - (1 + i)^(-n)))/i`", $"`{Num(goal)} = ({Num(x)}(1 - (1 + {i})^(-n)))/({i})`", $"`(1 + {i})^(-n) = 1 - ({Num(goal)} * {i})/{Num(x)} = {Num(inside, 5)}...`", $"`-n = (log {Num(inside, 5)}...)/(log(1 + {i}))`, so `n = {Num(lasts, 2)}`", $"She can make {full} full withdrawals." },
                Show = Look($"Here you see a column for every 6 months. The account earns interest, but she takes out more than that. Is there still money after {Course} months?", 1), Prove = Look($"After {full} withdrawals, there is less than {R(x)} in the account.", 1, full)
            });
            Questions.Add(last = new Question
            {
                Number = "1.4", Concept = "The last, smaller withdrawal", Marks = 4, Level = 3, Ask = "One month after the last full withdrawal, she takes out all the money that is still in the study account. How much is that?", Reply = Reply.Money(Rest),
                Follow = () => { double k = Math.Round(many.TypedValue), v = many.Missed && k > 0 && k < 200 ? Balance(goal, I, x, k) * (1 + I) : 0; return v > 0 ? Reply.Money(v) : null; },
                Slips =
                {
                    new Slip { Code = "forgot-the-last-interest", Typed = () => Rand(owed), Help = "That is the money right after the last full withdrawal. It earns interest for one more month." }, new Slip { Code = "part-of-a-withdrawal", Typed = () => Rand(Part(lasts) * x), Help = "The decimal part of `n` is not the part of a withdrawal that is left. Find the balance after the last full withdrawal." },
                    new Slip { Code = "gave-the-missing-part", Typed = () => Rand(x - Rest), Help = $"That is how much is missing for a full withdrawal of {R(x)}." }
                },
                Working = () => new[] { $"Right after withdrawal {full}: `{Num(goal)}(1 + {i})^{full} - ({Num(x)}((1 + {i})^{full} - 1))/({i})`", $"`= {Rand(Compound(goal, I, full))} - {Rand(FinanceSums.Future(x, I, full))} = {Rand(owed)}`", $"One month later: `{Fixed(owed, 2)}(1 + {i})`", $"`= {Rand(Rest)}`" },
                Show = Look("Carry the money and all the full withdrawals to the date of the last full withdrawal. What happens in the month after that?", 1), Prove = Look("She takes out the last, smaller amount. After that the account is empty.", 1, full + 1)
            });
            Questions.Add(fair = new Question
            {
                Number = "1.5", Concept = "Withdrawals that last long enough", Marks = 3, Level = 2, Ask = $"The money must last for the whole course. How much can she take out every month, if she makes {Course} equal withdrawals and nothing is left after the last one?", Reply = Reply.Money(Fair),
                Slips = { new Slip { Code = "no-interest", Typed = () => Rand(goal / Course), Help = "That is without interest. The money that is still in the account earns interest." }, new Slip { Code = "used-future-value", Typed = () => Rand(goal * I / (Math.Pow(1 + I, Course) - 1)), Help = $"The {R(goal)} is there at the start, before the first withdrawal. Use the formula for `P`." }, new Slip { Code = "years-for-months", Typed = () => Rand(Instalment(goal, I, Course / 12)), Help = "She takes money out every month. How many withdrawals are there in the whole course?" } },
                Working = () => new[] { $"`{Num(goal)} = (x(1 - (1 + {i})^(-{Course})))/({i})`", $"`x = ({Num(goal)} * {i})/(1 - (1 + {i})^(-{Course}))`", $"`x = {Rand(Fair)}`" },
                Show = Look($"With smaller withdrawals, the money lasts longer. Here it is finished exactly after {Course} months.", 1, 0, 1), Prove = Look("The last withdrawal empties the account on the day when she finishes.", 1, Course, 1)
            });
            Questions.Add(ever = new Question
            {
                Number = "1.6", Concept = "Withdrawals that never end", Marks = 2, Level = 4, Ask = $"Suppose Anathi wants to keep the {R(goal)} for her own children one day. What is the largest amount that she can take out at the end of every month, so that there is still {R(goal)} in the account after every withdrawal?", Reply = Reply.Money(Ever),
                Slips = { new Slip { Code = "interest-of-a-year", Typed = () => Rand(goal * monthly), Help = "That is the simple interest of a whole year. She takes money out every month." }, new Slip { Code = "interest-of-a-quarter", Typed = () => Rand(goal * monthly / 4), Help = "The study account is compounded monthly, and not quarterly." }, new Slip { Code = "other-account", Typed = () => Rand(goal * quarterly / 12), Help = "That is the interest rate of Mrs Sithole's investment. Use the rate of the study account." } },
                Working = () => new[] { $"She may take out only the interest of one month: `{Num(goal)} * {i}`", $"`= {Rand(Ever)}`" },
                Show = Look("The account goes back to the dashed line after every withdrawal. What is added to it in one month?", 1, 12, 2), Prove = Look("She takes out only the interest, so the account never gets smaller.", 1, Course, 2)
            });
        }
    }
}
