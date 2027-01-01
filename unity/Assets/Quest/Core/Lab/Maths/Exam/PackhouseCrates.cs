using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// Crates of oranges and lemons stand in the four cells of a two-way table on the floor of a packhouse, for three days with different
    /// numbers. A cell has a number: 0 and 1 are the oranges and lemons for export, 2 and 3 those for the shops.
    /// </summary>
    public class PackhouseCrates : MathsProblem
    {
        const string Lit = "FACC15"; static readonly string[] Days = { "Monday", "Tuesday", "Wednesday" };
        static readonly double[] Across = { -2.75, 1.05, 4.7 }, Along = { 1.9, -2.3, -5.35 };    // the columns and rows, with their totals last

        int n1, oranges1, export1, both1;                        // Monday: all the crates, oranges, export, and oranges for export
        int n2, oranges2, export2, both2, shops2;                // Tuesday, and the lemons for the shops
        int x, more, lemons3, shops3;                            // Wednesday: x, and x + more; lemons for export; oranges for the shops
        LabChoice day; LabSlider c, guess; readonly bool[] lit = new bool[4]; string formula, drawn = "";
        readonly Shape[] pads = new Shape[4], crates = new Shape[4], fruit = new Shape[4]; readonly Sign[] signs = new Sign[9];
        Question findBoth, findExport, lemonShops, either, cell, test, solve;

        public override string Id => "exam-probability-table";
        public override string Title => "Crates in the packhouse";
        public override string Topic => MathsTopic.Probability;
        public override string Aim => "Use a two-way table and the rule for independent events to find numbers that are missing, and test if two events are independent.";
        public override string[] Problem => new[]
        {
            "A packhouse in Citrusdal packs oranges and lemons. Every crate is for export or for shops in South Africa. A crate is chosen at random. `E` is the event that it is for export, and `O` is the event that it has oranges in it.",
            $"Monday: there are {n1} crates, and {oranges1} of them have oranges. The events `E` and `O` are independent, and `P(E \"and\" O) = {Num((double)both1 / n1)}`.",
            $"Tuesday: there are {n2} crates. {oranges2} of them have oranges, and {export2} of them are for export. {shops2} crates of lemons are for the shops.",
            $"Wednesday: {lemons3} crates of lemons are for export and {shops3} crates of oranges are for the shops. `x` crates of oranges are for export, and `{Sum((1, "x"), (more, ""))}` crates of lemons are for the shops. The events `E` and `O` are independent again."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 11.1", "NSC November 2024 P1, question 11.3" };
        public override string Model => "Every crate has the same chance to be chosen. In real data two events are almost never exactly independent.";
        public override string[] DataSheet => new[] { "`P(A) = (n(A))/(n(S))`", "`P(A \"or\" B) = P(A) + P(B) - P(A \"and\" B)`" };

        protected override void Build()
        {
            int N(int a, int b) => Random.Next(a, b + 1); bool Good(params int[] cells) => cells.All(k => k >= 8 && k <= 95) && cells.Distinct().Count() == 4;
            do { n1 = Any(Random, new[] { 120, 140, 150, 160, 180, 200 }); oranges1 = N(4, 7) * n1 / 10; export1 = N(4, 7) * n1 / 20 * 2; both1 = oranges1 * export1 / n1; }
            while (oranges1 * export1 % n1 != 0 || both1 * 1000 % n1 != 0 || oranges1 == export1 || oranges1 * 2 == n1 || export1 * 2 == n1 || oranges1 + export1 == n1 || !Good(both1, export1 - both1, oranges1 - both1, n1 - oranges1 - export1 + both1));
            bool free = Random.Next(2) == 0;
            do { n2 = Any(Random, new[] { 80, 100, 120, 125, 150, 160 }); oranges2 = N(35, 70) * n2 / 100; export2 = N(35, 70) * n2 / 100; both2 = free ? oranges2 * export2 / n2 : N(10, 70); shops2 = n2 - oranges2 - export2 + both2; }
            while (n2 == n1 || oranges2 == export2 || !Good(both2, export2 - both2, oranges2 - both2, shops2) || (free ? both2 * n2 != oranges2 * export2 : Math.Abs((double)oranges2 * export2 / n2 / n2 - (double)both2 / n2) < 0.03));
            do { x = N(9, 45); more = N(5, 40); lemons3 = N(12, 70); shops3 = x * (x + more) / lemons3; }
            while (lemons3 * shops3 != x * (x + more) || !Good(x, x + more, lemons3, shops3) || 2 * x + more + lemons3 + shops3 > 200 || lemons3 == more || shops3 == more);

            Scene.Room = "ProbabilityExamPackhouse"; day = Choice("day", "Day", Days, () => { Clear(); Message = Say(); });
            int low = Math.Max(both1 + 2, export1 - N(14, 30)), high = Math.Min(both1 + n1 - oranges1 - 2, export1 + N(14, 30)); c = Slider("c", "Your guess for `c`", low, high, 1, export1 - low > high - export1 ? low + 1 : high - 1); c.Visible = () => day.Index == 0;
            guess = Slider("x", "Your guess for `x`", 2, Math.Min(94 - more, 60), 1, x > 25 ? 8 : 40); guess.Visible = () => day.Index == 2;
            var lines = Scene.Shape("F8FAFC"); lines.Strips(new[] { (new V3(-4.85, 0.012, 4.1), new V3(-4.85, 0.012, -5.9)), (new V3(3.15, 0.012, 4.1), new V3(3.15, 0.012, -5.9)), (new V3(-7.6, 0.012, 4.1), new V3(6, 0.012, 4.1)), (new V3(-7.6, 0.012, -4.55), new V3(6, 0.012, -4.55)) }, 0.09, V3.Up);
            var thin = Scene.Shape("E2E8F0"); thin.Strips(new[] { (new V3(-0.85, 0.011, 4.1), new V3(-0.85, 0.011, -5.9)), (new V3(-7.6, 0.011, -0.3), new V3(6, 0.011, -0.3)) }, 0.05, V3.Up);
            for (int i = 0; i < 4; i++)
            {
                int me = i; double u = Across[i % 2], w = Along[i / 2]; pads[i] = Scene.Shape("FFFFFF", 0.1, true); pads[i].Tap = "cell" + i; pads[i].Fill(new[] { new V3(u - 1.75, 0.02, w - 1.95), new V3(u + 1.75, 0.02, w - 1.95), new V3(u + 1.75, 0.02, w + 1.95), new V3(u - 1.75, 0.02, w + 1.95) }, V3.Up);
                Button("cell" + i, "A cell of the table", () => lit[me] = !lit[me]).InScene = true;
                crates[i] = Scene.Shape(i % 2 == 0 ? "D9681D" : "C99A06"); fruit[i] = Scene.Shape(i % 2 == 0 ? "FFAE57" : "FFEE70"); crates[i].Tap = fruit[i].Tap = "cell" + i;
            }
            for (int i = 0; i < 9; i++) { signs[i] = Scene.Label("", Across[i % 3], 0.05, Along[i / 3] - (i < 6 && i % 3 < 2 ? 1.45 : i < 6 ? 0.2 : 0)); signs[i].Pixels = 16; }
            for (int i = 0; i < 2; i++) { var crate = Scene.Add("ProbabilityExamFruitCrate", Across[i], 0, 5.9); crate["Fruit"].Colour = i == 0 ? "F28C28" : "F7DC3B"; Head(i == 0 ? "`O`: oranges" : "Lemons", Across[i], 4.75); }
            Head("Total", Across[2], 4.75); Scene.Add("ProbabilityExamContainer", -6.35, 0, 2.5); Head("`E`: export", -6.3, 0.95); Scene.Add("FinanceBakkie", -6.4, 0, -1.7).Scale = 0.5; Head("Shops", -6.3, -3.05); Head("Total", -6.3, Along[2]);
            Ask(); Read("Day", () => Days[day.Index]);
            Read("Share of oranges", () => { var k = Cells; return Known ? $"export {Num((double)k[0] / (k[0] + k[1]), 3)}; shops {Num((double)k[2] / (k[2] + k[3]), 3)}" : "?"; });
            Formula = () => formula ?? (day.Index == 0 ? $"`P(E \"and\" O) = {Num((double)both1 / n1)}`" : day.Index == 1 ? $"`n(O) = {oranges2}`,  `n(E) = {export2}`,  `n = {n2}`" : "`P(E \"and\" O) = P(E) * P(O)`"); Message = Say();
        }
        void Head(string text, double u, double w) { var s = Scene.Label(text, u, 0.05, w); s.Pixels = 14.5; }
        string Say() => day.Index == 0 ? "The crates stand in the cells of the table. The slider is your guess for `c`, all the crates for export. Which crates change places?" : day.Index == 1 ? "This is Tuesday's table. Two of its cells are not known yet." : "The slider is your guess for `x`. Two cells change together.";

        // ---- the table
        /// <summary>The numbers of crates in the four cells, for the day and the sliders.</summary>
        int[] Cells
        {
            get
            {
                if (day.Index == 1) return new[] { both2, export2 - both2, oranges2 - both2, shops2 }; int v = (int)(day.Index == 0 ? c : guess).Value;
                return day.Index == 0 ? new[] { both1, v - both1, oranges1 - both1, n1 - oranges1 - v + both1 } : new[] { v, lemons3, shops3, v + more };
            }
        }
        /// <summary>True when the learner has finished with the numbers of this day.</summary>
        bool Known => day.Index == 0 ? either.Closed : day.Index == 1 ? test.Closed : solve.Closed;
        /// <summary>What the table shows for one of its nine numbers: only what the learner knows by now.</summary>
        string Label(int row, int column)
        {
            var k = Cells; int number = Enumerable.Range(0, 4).Where(i => (row == 2 || i / 2 == row) && (column == 2 || i % 2 == column)).Sum(i => k[i]); int at = row * 3 + column; bool all = Known;
            if (day.Index == 0) { all |= at == 2 && findExport.Closed || at == 0 && findBoth.Closed || at == 6 || at == 8 || at == 4 && lemonShops.Closed; return all ? $"{number}" : $"`{"abcdef g "[at]}`"; }
            if (day.Index == 1) return all || cell.Closed || at == 2 || at == 4 || at == 6 || at == 8 ? $"{number}" : "?";
            return all || at == 1 || at == 3 ? $"{number}" : at == 0 ? "`x`" : at == 4 ? $"`{Sum((1, "x"), (more, ""))}`" : "?";
        }

        protected override void Pose(double dt)
        {
            Fit(Scene, Box(-7.8, 6.1, 0, 0, -6, 4.2).Concat(new[] { new V3(-4.2, 0.8, 6.5), new V3(2.6, 0.8, 6.5) }), 0, 60, 58, 54, 4); var k = Cells; string key = string.Join(" ", k);
            for (int i = 0; i < 4; i++) { pads[i].Colour = lit[i] ? Lit : "FFFFFF"; pads[i].Alpha = lit[i] ? 0.75 : 0.12; }
            for (int i = 0; i < 9; i++) signs[i].Text = Label(i / 3, i % 3);
            if (key == drawn) return; drawn = key; for (int i = 0; i < 4; i++) { crates[i].Boxes(Stack(i, k[i], false)); fruit[i].Boxes(Stack(i, k[i], true)); }
        }
        /// <summary>The crates of a cell, twenty in a layer: the back row of a layer first.</summary>
        static IEnumerable<(V3, V3)> Stack(int cell, int many, bool top)
        {
            const double S = 0.52, H = 0.4; double u = Across[cell % 2] - 2.5 * S, w = Along[cell / 2] + 1.55;
            for (int i = 0; i < many; i++)
            {
                int k = i % 20; var p = new V3(u + k % 5 * S, i / 20 * H + 0.03, w - (k / 5 + 1) * S);
                yield return top ? (p + new V3(0.07, H - 0.1, 0.07), p + new V3(S - 0.1, H - 0.02, S - 0.1)) : (p + new V3(0.02, 0, 0.02), p + new V3(S - 0.03, H - 0.06, S - 0.03));
            }
        }

        void Clear() { for (int i = 0; i < 4; i++) lit[i] = false; formula = null; }
        Action Look(int on, string say, Func<int, bool> shade = null, string form = null, bool right = false) => () => { day.Index = on; Clear(); for (int i = 0; i < 4; i++) lit[i] = shade != null && shade(i); formula = form; if (right) { if (on == 0) c.Value = export1; if (on == 2) guess.Value = x; } Message = say; };

        // ---- the questions
        void Ask()
        {
            string Part(int n, int of) => $"{n}/{of}{(new Fraction(n, of).Low < of ? $" = {new Fraction(n, of)}" : "")}"; string Dec(double v) => Num(v, 3); string Near(double v) => Math.Abs(v * 1000 - Math.Round(v * 1000)) < 1e-9 ? "=" : "≈";
            int lemons = n1 - oranges1, b1 = export1 - both1, q = lemons - b1, or = export1 + oranges1 - both1; string both = Num((double)both1 / n1); var share = new Fraction(oranges1, n1);
            Questions.Add(findBoth = new Question
            {
                Number = "1.1", Concept = "A number from a probability", Marks = 1, Level = 1, Ask = $"Look at Monday's table. `a` crates of oranges are for export. Calculate the value of `a`.", Reply = Reply.Exact($"{both1}"),
                Slips = { new Slip { Code = "used-row-total", Typed = () => new Fraction(both1 * oranges1, n1).ToString(), Help = "The crate is chosen from all the crates, not only from the oranges." } },
                Working = () => new[] { $"`a = {both} * {n1} = {both1}`" }, Show = Look(0, "The yellow cell is the event `E \"and\" O`. Its share of all the crates is given.", i => i == 0), Prove = Look(0, $"{both1} of the {n1} crates are in this cell.", i => i == 0, $"`{both1}/{n1} = {both}`")
            });
            // The learner's own numbers, when they were wrong but could be numbers of crates.
            int Mine(Question asked, int right, int most) => asked.Missed && asked.TypedValue is double w && w == Math.Floor(w) && w > 0 && w <= most ? (int)w : right;
            Questions.Add(findExport = new Question
            {
                Number = "1.2", Concept = "Find a total from independence", Marks = 3, Level = 2, Uses = new[] { "c" }, Ask = "`c` crates are for export on Monday. Use the fact that `E` and `O` are independent to calculate the value of `c`.", Reply = Reply.Exact($"{export1}"),
                Slips = { new Slip { Code = "half-of-total", Typed = () => $"{n1 / 2}", Help = "Independent does not mean that the crates are shared equally. Which rule do independent events follow?" }, new Slip { Code = "exclusive-for-independent", Typed = () => $"{lemons}", Help = "That is the number of lemons. Use the rule for independent events." }, new Slip { Code = "probability-for-number", Typed = () => new Fraction(export1, n1).ToString(), Help = "That is `P(E)`. How many crates is it?" } },
                Follow = () => { int w = Mine(findBoth, both1, oranges1); return w == both1 ? null : Reply.Exact(new Fraction((long)w * n1, oranges1), rounded: 2); },
                Working = () => new[] { "`P(E \"and\" O) = P(E) * P(O)`", $"`{both1}/{n1} = c/{n1} * {oranges1}/{n1}`", $"`c = ({both1} * {n1})/{oranges1} = {export1}`" },
                Show = Look(0, "The two yellow cells together are `c`. Write down the rule for independent events, and put in the numbers that you know.", i => i < 2), Prove = Look(0, $"`{share}` of the crates for export have oranges, and `{share}` of all the crates have oranges. So `E` changes nothing for `O`: the events are independent.", i => i % 2 == 0, $"`{both1}/{export1} = {oranges1}/{n1} = {share}`", true)
            });
            Questions.Add(lemonShops = new Question
            {
                Number = "1.3", Concept = "Probability of one cell", Marks = 3, Level = 2, Uses = new[] { "c" }, Ask = "Calculate the probability that the crate that is chosen on Monday has lemons and is for the shops.", Reply = Reply.Exact(new Fraction(q, n1), rounded: 2),
                Slips = { new Slip { Code = "other-cell", Typed = () => $"{b1}/{n1}", Help = "Those lemons are for export." }, new Slip { Code = "row-for-total", Typed = () => $"{q}/{lemons}", Help = "The crate is chosen from all the crates, not only from the lemons." }, new Slip { Code = "whole-column", Typed = () => $"{lemons}/{n1}", Help = "Some of these lemons are for export." } },
                Follow = () => { int a = Mine(findBoth, both1, oranges1), e = Mine(findExport, export1, n1), left = lemons - (e - a); return (a != both1 || e != export1) && e >= a && left >= 0 ? Reply.Exact(new Fraction(left, n1), rounded: 2) : null; },
                Working = () => new[] { $"Lemons: `{n1} - {oranges1} = {lemons}`", $"Lemons for export: `{export1} - {both1} = {b1}`", $"`P = ({lemons} - {b1})/{n1} = {Part(q, n1)}`" },
                Show = Look(0, "First find the total of the column with lemons. Then find the cell above the yellow one.", i => i == 3), Prove = Look(0, $"{q} of the {n1} crates are in this cell.", i => i == 3, $"`P = {Part(q, n1)}`", true)
            });
            Questions.Add(either = new Question
            {
                Number = "1.4", Concept = "One event or the other", Marks = 2, Level = 1, Ask = "Calculate `P(E \"or\" O)` for Monday.", Reply = Reply.Exact(new Fraction(or, n1), rounded: 2),
                Slips = { new Slip { Code = "both-counted-twice", Typed = () => new Fraction(export1 + oranges1, n1).ToString(), Help = "You counted the oranges for export twice." }, new Slip { Code = "or-without-both", Typed = () => $"{or - both1}/{n1}", Help = "In Mathematics, \"or\" also means both." }, new Slip { Code = "and-for-or", Typed = () => $"{both1}/{n1}", Help = "That is `P(E \"and\" O)`." } },
                Follow = () => { int a = Mine(findBoth, both1, oranges1), e = Mine(findExport, export1, n1), sum = e + oranges1 - a; return (a != both1 || e != export1) && sum >= 0 && sum <= n1 ? Reply.Exact(new Fraction(sum, n1), rounded: 2) : null; },
                Working = () => new[] { $"`P(E \"or\" O) = {export1}/{n1} + {oranges1}/{n1} - {both1}/{n1}`", $"`= {Part(or, n1)}`" },
                Show = Look(0, "Tap every cell that is in the row for `E`, in the column for `O`, or in both."), Prove = Look(0, $"{or} of the {n1} crates are in the yellow cells. Only the lemons for the shops are left out.", i => i < 3, $"`P(E \"or\" O) = {Part(or, n1)}`", true)
            });
            int lemons2 = n2 - oranges2; bool free = both2 * n2 == oranges2 * export2; var times = new Fraction(oranges2 * export2, n2 * n2); double product = times.Value, seen = (double)both2 / n2;
            Questions.Add(cell = new Question
            {
                Number = "1.5.1", Concept = "Find a cell from the totals", Marks = 1, Level = 2, Ask = "Look at Tuesday's table. How many crates of oranges are for export on Tuesday?", Reply = Reply.Exact($"{both2}"),
                Slips = { new Slip { Code = "other-cell", Typed = () => $"{export2 - both2}", Help = "That is the number of crates of lemons for export." }, new Slip { Code = "other-cell", Typed = () => $"{oranges2 - both2}", Help = "Those oranges are for the shops." } },
                Working = () => new[] { $"Lemons for export: `{n2} - {oranges2} - {shops2} = {lemons2 - shops2}`. Oranges for export: `{export2} - {lemons2 - shops2} = {both2}`" },
                Show = Look(1, "Start in the column with lemons: its total and one of its cells can be found.", i => i % 2 == 1), Prove = Look(1, $"All the totals fit: {both2} + {export2 - both2} = {export2} crates are for export.", i => i == 0, $"`{both2} + {oranges2 - both2} = {oranges2}`")
            });
            Questions.Add(new Question
            {
                Number = "1.5.2", Concept = "The product of two probabilities", Marks = 2, Level = 2, Ask = "Calculate `P(E) * P(O)` for Tuesday. Give a fraction, or a decimal correct to THREE decimal places.", Reply = Reply.Exact(times, rounded: 3),
                Slips = { new Slip { Code = "added", Typed = () => new Fraction(oranges2 + export2, n2).ToString(), Help = "Multiply the two probabilities." }, new Slip { Code = "divided-once", Typed = () => new Fraction(oranges2 * export2, n2).ToString(), Help = "A probability is never more than 1. Each of the two probabilities is a number over all the crates." } },
                Working = () => new[] { $"`P(E) = {Part(export2, n2)}` and `P(O) = {Part(oranges2, n2)}`", $"`P(E) * P(O) = {times} {Near(product)} {Dec(product)}`" },
                Show = Look(1, "The yellow row is the event `E`. Which column is the event `O`?", i => i < 2), Prove = Look(1, $"{export2} crates are for export, and {oranges2} crates have oranges.", null, $"`P(E) * P(O) = {export2}/{n2} * {oranges2}/{n2}`")
            });
            const string Is = "`P(E \"and\" O) = P(E) * P(O)`", Not = "`P(E \"and\" O) != P(E) * P(O)`"; string yes = $"Yes, because {Is}.", no = $"No, because {Not}.";
            Questions.Add(test = new Question
            {
                Number = "1.5.3", Concept = "Test for independent events", Marks = 2, Level = 3, Ask = "Are the events `E` and `O` independent on Tuesday? First calculate `P(E \"and\" O)`.", Options = new[] { free ? yes : no, free ? no : yes, "No, because some crates of oranges are for export.", "Yes, because a crate for export can have oranges or lemons in it." },
                Why = $"`P(E \"and\" O) = {Part(both2, n2)}`, which is {(Near(seen) == "=" ? "" : "about ")}{Dec(seen)} as a decimal, and `P(E) * P(O)` is {(Near(product) == "=" ? "" : "about ")}{Dec(product)}. They are {(free ? "equal, so the events are independent" : "not equal, so the events are not independent")}.",
                Slips = { new Slip { Option = 1, Code = "independence-not-tested", Help = "Compare the two numbers again: your answer to 1.5.1 over all the crates, and your answer to 1.5.2." }, new Slip { Option = 2, Code = "independent-as-exclusive", Help = "That shows only that `E` and `O` are not mutually exclusive." }, new Slip { Option = 3, Code = "independence-from-words", Help = "Independent events have a test with numbers. Use it." } },
                Show = Look(1, "The yellow cell is the event `E \"and\" O`. Compare its probability with your answer to 1.5.2.", i => i == 0), Prove = Look(1, $"{both2} of the {export2} crates for export have oranges, and {oranges2} of all the {n2} crates. These shares are {(free ? "" : "not ")}equal.", i => i == 0, $"`{both2}/{export2} {(free ? "=" : "!=")} {oranges2}/{n2}`")
            });
            int s = more + lemons3 + shops3, less = x + more; string All = $"({Sum((2, "x"), (s, ""))})", E3 = $"x + {lemons3}", O3 = $"x + {shops3}";
            var inside = new Question
            {
                Number = "1.5.4", Concept = "A probability inside one group", Marks = 2, Level = 2,
                Ask = "On Tuesday the manager chooses a crate at random, but only from the crates of LEMONS. Calculate the probability that this crate is for the shops.", Reply = Reply.Exact(new Fraction(shops2, lemons2), rounded: 3),
                Slips = { new Slip { Code = "whole-table", Typed = () => new Fraction(shops2, n2).ToString(), Help = "The crate is chosen only from the lemons. How many crates of lemons are there?" }, new Slip { Code = "other-cell", Typed = () => new Fraction(lemons2 - shops2, lemons2).ToString(), Help = "That is the chance that it is for EXPORT." } },
                Working = () => new[] { $"Crates of lemons: `{n2} - {oranges2} = {lemons2}`", $"{shops2} of them are for the shops.", $"`P = {Part(shops2, lemons2)}`" },
                Show = Look(1, "Only the lemons column counts now. Tap its cells: how many crates are there, and how many of them are for the shops?"), Prove = Look(1, $"{shops2} of the {lemons2} crates of lemons are for the shops.", i => i % 2 == 1, $"`P = {Part(shops2, lemons2)}`", true)
            };
            if (n2 - export2 != lemons2) inside.Slips.Add(new Slip { Code = "all-shop-crates", Typed = () => new Fraction(shops2, n2 - export2).ToString(), Help = "That is a crate chosen from all the crates for the shops. Here it is chosen from the lemons." });
            Questions.Add(inside);
            Questions.Add(solve = new Question
            {
                Number = "1.6", Concept = "An equation from independence", Marks = 5, Level = 4, Uses = new[] { "x" }, Ask = "Calculate the value of `x` for Wednesday.", Reply = Reply.Exact($"{x}"),
                Slips = { new Slip { Code = "negative-root", Typed = () => $"-{less}", Help = "Can there be a negative number of crates?" }, new Slip { Code = "other-root", Typed = () => $"{less}", Help = "Look at the signs in your factors again. Which root is positive?" } },
                Working = () => new[] { "`P(E \"and\" O) = P(E) * P(O)`", $"`x/{All} = ({E3})/{All} * ({O3})/{All}`", $"`x({Sum((2, "x"), (s, ""))}) = ({E3})({O3})`", $"`{Poly("x", 1, more, -lemons3 * shops3)} = 0`, so `(x - {x})(x + {less}) = 0`", $"`x = {x}`, because `x` can't be negative" },
                Show = Look(2, "Write each total in terms of `x`: the row for `E`, the column for `O`, and all the crates. Then use the rule for independent events."), Prove = Look(2, $"With `x = {x}` there are {2 * x + s} crates. The oranges have the same share of the export crates and of all the crates.", i => i == 0, $"`{x}/{x + lemons3} = {x + shops3}/{2 * x + s} = {new Fraction(x, x + lemons3)}`", true)
            });
        }
    }
}
