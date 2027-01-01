using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.AlgebraParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A power as a row of equal factors, above and below a fraction bar. The learner writes the factors next to each other, cancels pairs, and reads the exponent
    /// from what is left. When more factors stand under the bar, the exponent is negative.
    /// </summary>
    public class ExponentStacks : MathsActivity
    {
        class Sum4 { public int M, N; public char Kind; public int Answer => Kind == '*' ? M + N : Kind == '/' ? M - N : M * N; public string Text => Kind == '*' ? $"a^{M} * a^{N}" : Kind == '/' ? $"a^{M}/a^{N}" : $"(a^{M})^{N}"; }
        readonly Sum4[] rounds = new Sum4[4]; int round, cancelled; bool guest; Sum4 shown; readonly HashSet<int> kept = new HashSet<int>(); LabSlider answer; Shape top, low, gone, bar; readonly Sign[] letters = new Sign[24]; string drawn = ""; Plane plane;
        int b1, m1, n1, k1, c2, e2, am, bm, an, bn, aq, bq, p4, q4, d5, e5, b6, x6, s6;

        public override string Id => "exponent-stacks";
        public override string Title => "Count the factors";
        public override string Topic => Grade9Maths.Exponents;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See where the laws of exponents come from, and what a negative exponent means.";
        public override string[] Method => new[]
        {
            "Every block is one factor `a`. So `a^3` is three blocks: `a * a * a`.", "In a fraction, one block above the bar and one block under the bar cancel, because `a/a = 1`.", "Count the blocks that are left, and set the exponent of your answer.", "Do four rounds. In one of them, blocks are left UNDER the bar. What exponent is that?"
        };
        public override string Model => "Every block stands for the same number, and that number is not 0. You can't see from a block how large the number is.";
        public override string[] DataSheet => new[] { "`a^m * a^n = a^(m + n)` and `a^m/a^n = a^(m - n)`", "`(a^m)^n = a^(m * n)` and `(a * b)^n = a^n * b^n`", "`a^0 = 1` and `a^(-n) = 1/a^n`", "Scientific notation: a number from 1 up to (but not including) 10, times a power of 10." };

        Sum4 Now => guest ? shown : rounds[round]; bool Done => kept.Contains(round); int Pairs => Now.Kind == '/' ? Math.Min(Now.M, Now.N) : 0;
        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsWall"; plane = new Plane(Scene, -4.7, 4.7, -2.4, 2.4, 1, 1, new V3(0, 0, 0)) { Axes = false, Grid = false, Numbers = false, NameX = "", NameY = "", BoardAlpha = 0.95 }; top = Scene.Shape("93C5FD"); low = Scene.Shape("FDBA74"); gone = Scene.Shape("CBD5E1"); bar = Scene.Shape("0F172A", 1, true); for (int i = 0; i < letters.Length; i++) { letters[i] = Scene.Label("`a`", 0, 0, 0, 0.3, "0F172A"); letters[i].Card = false; letters[i].Pixels = 17; }
            answer = Slider("answer", "Exponent of your answer", -8, 16, 1, 1, "", Tell); answer.Visible = () => !guest && !Done; Button("cancel", "Cancel one pair", () => { cancelled++; Tell(); }, true).Visible = () => !guest && !Done && cancelled < Pairs; Button("again", "Put the blocks back", () => { cancelled = 0; Tell(); }).Visible = () => !guest && !Done && cancelled > 0;
            Button("next", "Next round", () => { round = Math.Min(3, round + 1); Lay(); }, true).Visible = () => !guest && round < 3 && Done; Button("back", "Back to my round", Lay, true).Visible = () => guest; Read("Above the bar", () => $"{(Now.Kind == '*' ? Now.M + Now.N : Now.Kind == '/' ? Now.M - cancelled : Now.M * Now.N)}"); Read("Under the bar", () => $"{(Now.Kind == '/' ? Now.N - cancelled : 0)}");
            Formula = () => $"`{Now.Text} = {(guest ? "?" : $"a^{(answer.Value < 0 ? $"({answer.Value:0})" : $"{answer.Value:0}")}")}`"; Table.Columns = new[] { new Column("Powers"), new Column("One power") }; Lay(); Ask();
        }
        void Choose()
        {
            int R(int lo, int hi) => Random.Next(lo, hi + 1); int m, n; do { m = R(2, 5); n = R(2, 5); } while (m == n || m + n > 9 || m * n > 16); rounds[0] = new Sum4 { M = m, N = n, Kind = '*' }; do { m = R(5, 8); n = R(2, 5); } while (m - n < 2 || m % n == 0); rounds[1] = new Sum4 { M = m, N = n, Kind = '/' }; do { m = R(2, 4); n = R(4, 8); } while (n - m < 2); rounds[2] = new Sum4 { M = m, N = n, Kind = '/' }; do { m = R(2, 4); n = R(2, 4); } while (m == n || m * n == m + n); rounds[3] = new Sum4 { M = m, N = n, Kind = '^' };
            b1 = R(2, 3); do { m1 = R(4, 8); n1 = R(3, 7); k1 = m1 + n1 - (b1 == 2 ? R(3, 5) : R(2, 3)); } while (m1 == n1 || k1 == m1 || k1 == n1 || k1 < 4 || k1 > 12); c2 = R(3, 6); e2 = R(3, 6); do { am = R(2, 5); an = R(2, 5); aq = R(2, 6); bm = R(4, 8); bq = R(2, 5); } while (am + an - aq < 2 || bm - bq < 2 || am * an - aq == am + an - aq || am + an - aq == bm - bq); do { p4 = R(2, 5); q4 = R(2, 3); } while (p4 == q4 || Math.Pow(p4, q4) > 30); bn = R(3, 9); d5 = 10 * R(1, 9) + R(1, 9); e5 = R(3, 6); b6 = R(2, 3); do { x6 = R(2, 5); s6 = R(1, 3); } while (x6 + s6 > (b6 == 2 ? 7 : 4) || x6 == s6);
        }

        // ---- the rounds
        void Lay() { guest = false; cancelled = Done ? Pairs : 0; answer.Value = Done ? rounds[round].Answer : 1; Tell(); }
        void Tell()
        {
            if (guest) return; var s = rounds[round]; if (Done) { Message = round < 3 ? "This round is recorded. Press Next round." : "All four rounds are done. Go to the questions."; return; }
            Message = $"Round {round + 1}. Write `{s.Text}` as ONE power of `a`. " + (s.Kind == '/' ? cancelled < Pairs ? "Cancel the pairs first." : "No more pairs. Where are the blocks that are left?" : s.Kind == '*' ? "Count all the blocks." : $"There are {s.N} equal groups.");
        }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your round first."; return null; } if (Done) { Tell(); return null; } var s = rounds[round]; int v = (int)answer.Value; if (cancelled < Pairs) { Message = "Cancel all the pairs first."; return null; }
            if (v != s.Answer) { Message = s.Kind == '*' && v == s.M * s.N ? "You multiplied the exponents. But how many blocks are there altogether?" : s.Kind == '^' && v == s.M + s.N ? "You added the exponents. But how many blocks are there altogether?" : s.Kind == '/' && v == -s.Answer ? s.Answer < 0 ? "The number is right. But the blocks are left UNDER the bar. Which sign shows that?" : "The blocks are left above the bar, so the exponent is positive." : "Count the blocks that are left."; return null; }
            kept.Add(round); Tell(); return new Cell[] { $"`{s.Text}`", $"`a^{(v < 0 ? $"({v})" : $"{v}")}{(v < 0 ? $" = 1/a^{-v}" : "")}`" };
        }

        // ---- the scene
        protected override void Tick(double dt)
        {
            plane.Fill(66, 62, 12); var s = Now; string key = $"{s.Text}{cancelled}"; if (key == drawn) return; drawn = key; int used = 0; const double size = 0.8;
            (V3, V3) Cube(double x, double y) { var m = letters[used++]; m.Visible = true; m.At = new V3(x + size / 2, y + size / 2, -0.62); return (new V3(x + 0.03, y + 0.03, -0.6), new V3(x + size - 0.03, y + size - 0.03, -0.05)); }
            var above = new List<(V3, V3)>(); var below = new List<(V3, V3)>(); var off = new List<(V3, V3)>(); bool frac = s.Kind == '/';
            if (frac) { double x0 = -Math.Max(s.M, s.N) * size / 2; for (int i = 0; i < s.M; i++) (i < cancelled ? off : above).Add(Cube(x0 + i * size, 0.45)); for (int i = 0; i < s.N; i++) (i < cancelled ? off : below).Add(Cube(x0 + i * size, -1.25)); bar.Boxes(new[] { (new V3(x0 - 0.3, -0.06, -0.1), new V3(-x0 + 0.3, 0.06, -0.04)) }); }
            else if (s.Kind == '*') { double x0 = -((s.M + s.N) * size + 0.5) / 2; for (int i = 0; i < s.M + s.N; i++) above.Add(Cube(x0 + i * size + (i < s.M ? 0 : 0.5), -0.4)); }
            else for (int g = 0; g < s.N; g++) for (int i = 0; i < s.M; i++) above.Add(Cube(-s.M * size / 2 + i * size, (s.N - 1) * 0.55 - g * 1.1 - size / 2));
            bar.Visible = frac; top.Boxes(above); low.Boxes(below); gone.Boxes(off); for (; used < letters.Length; used++) letters[used].Visible = false;
        }

        // ---- the questions
        Action See(string say, char kind, int m, int n, bool cancel = false) => () => { guest = true; shown = new Sum4 { Kind = kind, M = m, N = n }; cancelled = cancel ? Math.Min(m, n) : 0; Message = say; };
        void Ask()
        {
            int P(int b, int e) => (int)Math.Round(Math.Pow(b, e)); int left = m1 + n1 - k1; Questions.Add(new Question
            {
                Concept = "Multiply and divide powers", Marks = 2, Level = 1, Ask = $"Calculate without a calculator: `({b1}^{m1} * {b1}^{n1})/{b1}^{(k1 > 9 ? $"({k1})" : $"{k1}")}`", Reply = Reply.Exact($"{P(b1, left)}"), Slips = { new Slip { Code = "base-times-exponent", Typed = () => $"{b1 * left}", Help = $"`{b1}^{left}` means `{string.Join(" * ", Enumerable.Repeat(b1, left))}`." } }, Working = () => new[] { $"`{b1}^({m1} + {n1} - {k1}) = {b1}^{left}`", $"`= {P(b1, left)}`" }, Show = See("Put the factors above the bar next to each other. Then cancel.", '/', 6, 4)
            });
            Questions.Add(new Question
            {
                Concept = "A power of a product", Marks = 2, Level = 2, Ask = $"Simplify: `({c2}x^{e2})^2`", Reply = Reply.Expression($"{c2 * c2}x^{(2 * e2 > 9 ? $"({2 * e2})" : $"{2 * e2}")}", Form.Simplest),
                Slips = { new Slip { Code = "number-not-raised", Typed = () => $"{c2}x^({2 * e2})", Help = $"The {c2} is also in the bracket, so it is squared too." }, new Slip { Code = "base-times-exponent", Typed = () => $"{2 * c2}x^({2 * e2})", Help = $"`{c2}^2` is `{c2} * {c2}`, and not `{c2} * 2`." }, new Slip { Code = "exponents-added", Typed = () => $"{c2 * c2}x^({e2 + 2})", Help = "There are two equal groups. So multiply the exponents." }, new Slip { Code = "exponent-squared", Typed = () => $"{c2 * c2}x^({e2 * e2})", Help = $"Two groups of {e2} factors: how many factors is that?" } }, Working = () => new[] { $"`({c2}x^{e2})^2 = {c2}^2 * (x^{e2})^2`", $"`= {c2 * c2}x^({2 * e2})`" }, Show = See("A square means two equal groups.", '^', 3, 2)
            });
            int ea = am + an - aq, eb = bm - bq; Questions.Add(new Question
            {
                Concept = "Simplify a fraction with powers", Marks = 3, Level = 2, Ask = $"Simplify: `({bn}a^{am}b^{bm} * 2a^{an})/({bn}a^{aq}b^{bq})`", Reply = Reply.Expression($"2a^{ea}b^{eb}", Form.Simplest),
                Slips = { new Slip { Code = "exponents-multiplied", Typed = () => $"2a^({am * an - aq})b^{eb}", Help = $"`a^{am} * a^{an}`: count the factors. You must add the exponents." }, new Slip { Code = "numbers-added", Typed = () => $"{new Fraction(bn + 2, bn)} a^{ea}b^{eb}", Help = "The numbers are multiplied too, and not added." } }, Working = () => new[] { $"`= ({2 * bn}a^{am + an}b^{bm})/({bn}a^{aq}b^{bq})`", $"`= 2a^({am + an} - {aq})b^({bm} - {bq})`", $"`= 2a^{ea}b^{eb}`" }
            });
            Questions.Add(new Question
            {
                Concept = "What a negative exponent means", Marks = 1, Level = 2, Ask = "Which one is equal to `a^(-3)`?", Options = new[] { "`1/a^3`", "`-a^3`", "`-3a`", "`a/3`" }, Why = "A negative exponent shows that the factors stand under the bar: `a^(-3) = 1/a^3`. It does not make the number negative.",
                Slips = { new Slip { Option = 1, Code = "negative-exponent-negative-number", Help = "Look at `a^2/a^5` with `a = 2`: that is `4/32`. Is it negative?" }, new Slip { Option = 2, Code = "base-times-exponent", Help = "An exponent counts factors. It is not a factor itself." }, new Slip { Option = 3, Code = "base-times-exponent", Help = "Three factors stand under the bar, and not the number 3." } }, Show = See("All the pairs are cancelled. Where are the three blocks that are left?", '/', 2, 5, true)
            });
            int pq = P(p4, q4); Questions.Add(new Question
            {
                Concept = "Negative and zero exponents", Marks = 2, Level = 2, Ask = $"Calculate: `{p4}^(-{q4}) + {bn}^0`. Write your answer as a fraction.", Reply = Reply.Exact($"{pq + 1}/{pq}"),
                Slips = { new Slip { Code = "negative-exponent-negative-number", Typed = () => $"{-pq + 1}", Help = $"`{p4}^(-{q4})` is `1/{p4}^{q4}`. That is a small positive number." }, new Slip { Code = "zero-exponent-is-zero", Typed = () => $"1/{pq}", Help = $"`{bn}^0` is 1, and not 0. Think of `{bn}^2/{bn}^2`." }, new Slip { Code = "zero-exponent-keeps-base", Typed = () => $"{bn * pq + 1}/{pq}", Help = $"`{bn}^0` is 1, and not {bn}." } }, Working = () => new[] { $"`{p4}^(-{q4}) = 1/{p4}^{q4} = 1/{pq}` and `{bn}^0 = 1`", $"`1/{pq} + 1 = {pq + 1}/{pq}`" }, Show = See("Blocks that are left under the bar give a negative exponent.", '/', 2, 4, true)
            });
            string small = "0," + new string('0', e5 - 1) + d5, lead = $"{d5 / 10},{d5 % 10}"; Questions.Add(new Question
            {
                Concept = "Scientific notation", Marks = 1, Level = 1, Ask = $"Write {small} in scientific notation.", Options = new[] { $"`{lead} xx 10^(-{e5})`", $"`{lead} xx 10^{e5}`", $"`{d5} xx 10^(-{e5 + 1})`", $"`{lead} xx 10^(-{e5 - 1})`" }, Why = $"The comma moves {e5} places to the right, to stand after the first digit. The number is small, so the exponent is negative.",
                Slips = { new Slip { Option = 1, Code = "sign-of-power-of-ten", Help = "That is a large number. Is the number in the question large or small?" }, new Slip { Option = 2, Code = "not-from-one-to-ten", Help = $"The value is right. But {d5} is not smaller than 10." }, new Slip { Option = 3, Code = "counted-zeros", Help = "Count how many places the comma moves, and not only the zeros after it." } }
            });
            int rhs = P(b6, x6 + s6); Questions.Add(new Question
            {
                Concept = "An equation with an unknown exponent", Marks = 2, Level = 3, Ask = $"Solve for `x`: `{b6}^(x + {s6}) = {rhs}`", Reply = Reply.Exact($"{x6}"), Slips = { new Slip { Code = "step-left-out", Typed = () => $"{x6 + s6}", Help = $"That is the whole exponent `x + {s6}`. What is `x`?" }, new Slip { Code = "divided-by-base", Typed = () => new Fraction(rhs - b6 * s6, b6).ToString(), Help = $"Write {rhs} as a power of {b6}. Then compare the exponents." } }, Working = () => new[] { $"`{rhs} = {b6}^{x6 + s6}`, so `{b6}^(x + {s6}) = {b6}^{x6 + s6}`", $"`x + {s6} = {x6 + s6}`", $"`x = {x6}`" }
            });
        }
    }
}
