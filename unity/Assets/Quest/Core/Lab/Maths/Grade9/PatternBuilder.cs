using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A pattern of tiles: a blue column that stays the same, and yellow columns of which every figure has one more than the figure before. So the learner sees
    /// both numbers of T(n) = dn + c. In the last round the yellow tiles are a square.
    /// </summary>
    public class PatternBuilder : MathsActivity
    {
        const double Side = 1, Gap = 0.07; const int Most = 8; readonly int[] d = new int[3], c = new int[3]; int round, drawn = -1; readonly HashSet<int> kept = new HashSet<int>(); readonly HashSet<int> seen = new HashSet<int>(); bool guest; LabSlider number, times, plus; LabChoice kind; Shape fix, grow, last; Sign title, blue, yellow;
        int a1, d1, a2, d2, far, target, k5, m6, c6, x6, out6, g7;

        public override string Id => "pattern-builder";
        public override string Title => "The next figure";
        public override string Topic => Grade9Maths.Patterns;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See how a pattern of tiles grows, and write a rule `T_n` that gives the number of tiles of every figure.";
        public override string[] Method => new[]
        {
            "Look at figure 1, figure 2 and figure 3. Which tiles stay the same, and which tiles are new?",
            "The blue tiles are in every figure. The orange tiles are the ones that were added last.",
            "Set the two numbers of your rule. Your rule must give the right number of tiles for every figure.",
            "Test at least four figures, and then record. In round 3, the pattern grows in another way."
        };
        public override string Model => "A real path of tiles stops somewhere. The rule goes on for ever.";
        public override string[] DataSheet => new[] { "`n` is the number of the figure, and `T_n` is how many tiles it has.", "Constant difference `d`: `T_n = dn + c`. Find `c` from the first figure: `c = T_1 - d`.", "Constant ratio: every term is the one before, times the same number.", "`1 ; 4 ; 9 ; 16 ; ...` are the square numbers: `T_n = n^2`" };

        int Yellow(int n) => round == 2 ? n * n : d[round] * n; int Tiles(int n) => Yellow(n) + c[round]; bool Square => kind.Index == 1; int Rule(int n) => (Square ? n * n : (int)times.Value * n) + (int)plus.Value; bool Play => !guest; bool Done => kept.Contains(round); int N => (int)number.Value;
        string Mine(string n) => Square ? Add($"{n}^2") : Add($"{((int)times.Value == 1 ? "" : $"{times.Value:0}")}{n}"); string Add(string s) => plus.Value == 0 ? s : $"{s} {(plus.Value < 0 ? "-" : "+")} {Num(Math.Abs(plus.Value))}";
        protected override void Build()
        {
            Choose(); Scene.Room = "PatternsCourtyard"; fix = Scene.Shape("2563EB"); grow = Scene.Shape("FACC15"); last = Scene.Shape("D97706"); title = Scene.Label("", 0, 0, 0); blue = Scene.Label("", 0, 0, 0, 0.3, "1D4ED8"); yellow = Scene.Label("", 0, 0, 0, 0.3, "B45309"); title.Pixels = 16; blue.Pixels = yellow.Pixels = 16;
            number = Slider("number", "Figure", 1, Most, 1, 1, "", Look); kind = Choice("kind", "Your rule", new[] { "a number times `n`", "`n^2`" }, Look); times = Slider("times", "Number in front of `n`", 1, 8, 1, 1, "", Look); plus = Slider("plus", "Number that you add", -4, 8, 1, 0, "", Look); kind.Visible = plus.Visible = () => Play && !Done; times.Visible = () => Play && !Done && !Square;
            Button("next", "Next round", () => { round = Math.Min(2, round + 1); Lay(); }, true).Visible = () => Play && round < 2 && Done; Button("back", "Back to my round", Lay, true).Visible = () => guest;
            Read("Tiles", () => $"{Tiles(N)}"); Read("Your rule gives", () => guest ? "?" : $"{Rule(N)}"); Formula = () => guest ? round == 2 ? "`T_n = n^2 + c`" : "`T_n = dn + c`" : $"`T_n = {Mine("n")}`"; Table.Columns = new[] { new Column("Round", "", 0), new Column("`T_1`, `T_2`, `T_3`, `T_4`"), new Column("Rule") }; Lay(); Ask();
        }
        void Choose()
        {
            int R(int lo, int hi) => Random.Next(lo, hi + 1); d[0] = R(3, 4); c[0] = R(1, 2); do { d[1] = R(2, 5); c[1] = R(2, 5); } while (d[1] == d[0] || c[1] == d[1] || c[1] == c[0]); d[2] = 0; do c[2] = R(1, 4); while (c[2] == c[1]);
            do { d1 = R(3, 9); a1 = R(2, 12); } while (a1 == d1); do { d2 = R(3, 8); a2 = R(2, 14); } while (a2 == d2 || a2 - d2 == 0 || d2 == d1 || a2 - d2 == d2 || Math.Abs(a2 - d2) < 2); far = 5 * R(4, 10); int at; do at = R(12, 30); while (at == far); target = d2 * at + a2 - d2; k5 = R(1, 6); do { m6 = -R(2, 5); c6 = R(1, 9); x6 = -R(2, 6); out6 = m6 * x6 + c6; } while (c6 + m6 * -x6 == out6 || c6 == -m6); g7 = R(2, 5);
        }
        void Lay() { guest = false; number.Value = 1; seen.Clear(); seen.Add(1); if (Done) { kind.Index = round == 2 ? 1 : 0; if (round < 2) times.Value = d[round]; plus.Value = c[round]; } else { kind.Index = 0; times.Value = 1; plus.Value = 0; } Look(); }
        void Look()
        {
            if (guest) return; seen.Add(N); if (Done) { Message = round < 2 ? "This round is recorded. Press Next round." : "All three rounds are done. Go to the questions."; return; }
            Message = seen.Count < 4 ? "Go to figures 2, 3 and 4. Which tiles stay the same, and how many new tiles come each time?" : Rule(N) == Tiles(N) ? "Your rule is right for this figure. Is it right for the other figures too?" : $"Figure {N} has {Tiles(N)} tiles, but your rule gives {Num(Rule(N))}.";
        }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your round first."; return null; } if (Done) { Look(); return null; } if (seen.Count < 4) { Message = "Look at four figures first."; return null; }
            int wrong = Enumerable.Range(1, Most).FirstOrDefault(n => Rule(n) != Tiles(n)); if (wrong > 0) { int right = Enumerable.Range(1, Most).FirstOrDefault(n => Rule(n) == Tiles(n)); Message = right > 0 ? $"Your rule works for figure {right}, but not for figure {wrong}. How many tiles are added EACH time?" : round == 2 && !Square ? "The number of new tiles is not the same each time. Look at the shape of the yellow and orange tiles together." : !Square && times.Value == d[round] ? "The number in front of `n` is right. Now count the tiles that stay the same." : "How many new tiles come with each figure? That number belongs in front of `n`."; return null; }
            kept.Add(round); Look(); return new Cell[] { round + 1, string.Join("\u00a0; ", Enumerable.Range(1, 4).Select(Tiles)), $"`T_n = {Mine("n")}`" };
        }

        protected override void Tick(double dt)
        {
            int n = N, high = round == 2 ? n : d[round], most = round == 2 ? Most : Math.Max(high, c[round]); double left = -(Most + 1.6) / 2; int key = round * 100 + n;
            if (key != drawn)
            {
                drawn = key; (V3, V3) Tile(double x, double z) => (new V3(x + Gap, 0, z + Gap), new V3(x + Side - Gap, 0.24, z + Side - Gap)); fix.Boxes(Enumerable.Range(0, c[round]).Select(j => Tile(left, j - most / 2.0)));
                var all = from i in Enumerable.Range(0, n) from j in Enumerable.Range(0, high) select (i, j); bool New((int i, int j) t) => t.i == n - 1 || round == 2 && t.j == n - 1; grow.Boxes(all.Where(t => !New(t)).Select(t => Tile(left + 1.6 + t.i, t.j - most / 2.0))); last.Boxes(all.Where(New).Select(t => Tile(left + 1.6 + t.i, t.j - most / 2.0)));
            }
            double z0 = -most / 2.0; ProbabilityStage.Fit(Scene, ProbabilityStage.Box(left - 0.3, left + 1.6 + Most, 0, 0.3, z0 - 1.3, z0 + most + 1.1), 0, 60); title.Text = $"Figure {n}"; title.At = new V3(left + 1.6 + n / 2.0, 0.2, z0 + high + 0.7); blue.Text = $"{c[round]}"; blue.At = new V3(left + 0.5, 0.2, z0 - 0.7); yellow.Text = Done || guest ? round == 2 ? $"`{n}^2 = {n * n}`" : $"`{d[round]} * {n} = {d[round] * n}`" : ""; yellow.At = new V3(left + 1.6 + Math.Max(1.4, n / 2.0), 0.2, z0 - 0.7);
        }

        // ---- the questions
        Action See(string say, int pattern, int n) => () => { guest = true; round = pattern; number.Value = n; Message = say; };
        void Ask()
        {
            string Terms(Func<int, int> f, int many) => $"`{string.Join(" ; ", Enumerable.Range(1, many).Select(f))} ; ...`"; int b2 = a2 - d2, at = (target - b2) / d2; string rule2 = Sum((d2, "n"), (b2, ""));
            Questions.Add(new Question
            {
                Concept = "The next term", Marks = 1, Level = 1, Ask = $"Write down the next term of the pattern {Terms(n => a1 + (n - 1) * d1, 4)}.", Reply = Reply.Exact($"{a1 + 4 * d1}"), Slips = { new Slip { Code = "difference-for-term", Typed = () => $"{d1}", Help = "That is the constant difference. Add it to the last term." }, new Slip { Code = "one-term-too-far", Typed = () => $"{a1 + 5 * d1}", Help = "That is the term after the next one." } },
                Working = () => new[] { $"The constant difference is {d1}.", $"`{a1 + 3 * d1} + {d1} = {a1 + 4 * d1}`" }, Show = See("Every figure has the same number of new tiles. How many are new each time?", 0, 4)
            });
            Questions.Add(new Question
            {
                Concept = "The rule of a pattern with a constant difference", Marks = 2, Level = 2, Ask = $"Determine the general term `T_n` of the pattern {Terms(n => a2 + (n - 1) * d2, 4)}.", Reply = Reply.Expression(rule2),
                Slips = { new Slip { Code = "first-term-for-constant", Typed = () => Sum((d2, "n"), (a2, "")), Help = $"Test your rule with `n = 1`. It gives {d2 + a2}, but the first term is {a2}." }, new Slip { Code = "difference-and-constant-exchanged", Typed = () => Sum((b2, "n"), (d2, "")), Help = "The constant difference belongs in front of `n`." }, new Slip { Code = "rule-for-next-term", Typed = () => $"n + {d2}", Help = $"Adding {d2} takes you from one term to the next term. The rule must start from the NUMBER of the term." } },
                Working = () => new[] { $"The constant difference is {d2}, so `T_n = {d2}n + c`.", $"`T_1 = {a2}`: `{d2}(1) + c = {a2}`, so `c = {b2}`", $"`T_n = {rule2}`" }, Show = See("The yellow and orange tiles together are a number times `n`. The blue tiles are the number that you add.", 1, 3)
            });
            Questions.Add(new Question
            {
                Concept = "A term far away", Marks = 2, Level = 2, Ask = $"Calculate term {far} of the pattern in question 2: {Terms(n => a2 + (n - 1) * d2, 4)}.", Reply = Reply.Exact($"{d2 * far + b2}"),
                Slips = { new Slip { Code = "first-term-for-constant", Typed = () => $"{d2 * far + a2}", Help = $"You went {far} steps from the first term. But from term 1 to term {far} there are only {far - 1} steps." }, new Slip { Code = "constant-left-out", Typed = () => $"{d2 * far}", Help = "Your rule has two parts. Which part did you leave out?" } }, Working = () => new[] { $"`T_({far}) = {d2}({far}) {(b2 < 0 ? "-" : "+")} {Math.Abs(b2)}`", $"`= {d2 * far + b2}`" }, Show = See($"You need not write down all the terms. Put {far} into your rule.", 1, 8)
            });
            Questions.Add(new Question
            {
                Concept = "Which term has this value?", Marks = 3, Level = 3, Ask = $"Which term of the pattern in question 2 is equal to {target}?", Reply = Reply.Exact($"{at}"),
                Slips = { new Slip { Code = "value-for-number", Typed = () => $"{d2 * target + b2}", Help = $"You calculated term {target}. But {target} is the value of a term, and you must find its number." }, new Slip { Code = "first-term-for-constant", Typed = () => new Fraction(target - a2, d2).ToString(), Help = "You counted the steps after the first term. The number of the term is one more." }, new Slip { Code = "sign-across", Typed = () => new Fraction(target + b2, d2).ToString(), Help = "Check the sign when you move the number to the other side." } }, Working = () => new[] { $"`{rule2} = {target}`", $"`{d2}n = {target - b2}`", $"`n = {at}`: it is term {at}." }, Show = See("Now you know `T_n`, and you must find `n`.", 1, 5)
            });
            Questions.Add(new Question
            {
                Concept = "A pattern with square numbers", Marks = 2, Level = 3, Ask = $"Determine the general term `T_n` of the pattern {Terms(n => n * n + k5, 4)}.", Reply = Reply.Expression($"n^2 + {k5}"),
                Slips = { new Slip { Code = "not-a-constant-difference", Typed = () => Sum((3, "n"), (k5 - 2, "")), Help = $"Test your rule with the third term. Is the difference between the terms always the same?" }, new Slip { Code = "double-for-square", Typed = () => $"2n + {k5}", Help = "`n^2` is `n * n`, and not `2n`." } }, Working = () => new[] { "The differences are 3, 5 and 7, so they are not constant. Compare with the square numbers 1, 4, 9 and 16.", $"Every term is {k5} more than a square number: `T_n = n^2 + {k5}`" }, Show = See("Here the yellow and orange tiles make a square. How many are there in figure 3?", 2, 3)
            });
            Questions.Add(new Question
            {
                Concept = "Input and output", Marks = 2, Level = 2, Ask = $"A flow diagram has the rule `y = {Sum((m6, "x"), (c6, ""))}`. Calculate the output `y` when the input is `x = {x6}`.", Reply = Reply.Exact($"{out6}"),
                Slips = { new Slip { Code = "sign-of-product", Typed = () => $"{m6 * -x6 + c6}", Help = "Negative times negative is positive." }, new Slip { Code = "add-before-multiply", Typed = () => $"{m6 * (x6 + c6)}", Help = "Multiply first, and then add." } }, Working = () => new[] { $"`y = {m6}({x6}) + {c6}`", $"`= {m6 * x6} + {c6} = {out6}`" }
            });
            Questions.Add(new Question
            {
                Concept = "Constant difference or constant ratio", Marks = 1, Level = 2, Ask = $"How does the pattern {Terms(n => g7 * (1 << (n - 1)), 4)} go on?", Options = new[] { "Every term is the one before, times 2", $"Every term is the one before, plus {g7}", "Every term is the square of the one before", $"Every term is {g7} times its number" }, Why = $"`{g7} * 2 = {2 * g7}`, `{2 * g7} * 2 = {4 * g7}` and `{4 * g7} * 2 = {8 * g7}`. The pattern has the constant ratio 2.",
                Slips = { new Slip { Option = 1, Code = "ratio-for-difference", Help = $"That works for the first step only. Test it with {4 * g7} and {8 * g7}." }, new Slip { Option = 2, Code = "double-for-square", Help = $"`{g7}^2 = {g7 * g7}`. Is that the second term?" }, new Slip { Option = 3, Code = "ratio-for-difference", Help = $"Then the third term would be {3 * g7}." } }
            });
        }
    }
}
