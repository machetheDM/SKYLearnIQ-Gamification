// Tests of the Grade 8 algebra of Term 2. Expressions are compared by value, and solutions are put back into the equation that the learner reads.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static double ValueAt(string text, double x) => Expr.Read(text).At(n => x * (1 + (n[0] % 7) * 0.13));
    static string Inside(Bench b, string concept, int i = 0) => b.Q(concept).Ask.Split('`')[2 * i + 1];
    /// <summary>The answer has the same value as the expression in the question, for two values of the letters.</summary>
    static void Equal(Bench b, params string[] concepts) { foreach (string c in concepts) foreach (double x in new[] { 1.3, -0.7 }) Close(ValueAt(Inside(b, c), x), ValueAt(b.Q(c).Reply.Model, x), 1e-7 * Math.Max(1, Math.Abs(ValueAt(Inside(b, c), x))), $"{c}: {Inside(b, c)}"); }
    /// <summary>The solution makes both sides of the equation in the question equal.</summary>
    static void Solves(Bench b, params string[] concepts) { foreach (string c in concepts) { var side = Inside(b, c, 1).Split('='); double x = Ans(b, c); Close(Expr.Read(side[0]).At(_ => x), Expr.Read(side[1]).At(_ => x), 1e-9, $"{c}: {Inside(b, c, 1)} for {x}"); } }
    static double Science(string s) => Expr.Read(s).Value;
    static void Done8(Bench b) { b.AnswerAll(); Is(b.E.Percent == 100, "marks"); }

    public static IEnumerable<(string, Action)> Grade8Algebra()
    {
        yield return ("g8-power-chain: four chains, and the answers", () => Seeds("g8-power-chain", 200, b =>
        {
            for (int i = 0; i < 4; i++) { string text = b.Read("Calculation").Trim('`'); Is(b.Read("Factors left") == "?", "hidden"); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "predict first"); b.Set("mine", 3).Press("open").Wait(1.5).Record(); double e = b.E.Table.Rows[i][1].Number; Close(Math.Pow(2, e), Expr.Read(text).At(_ => 2), 1e-9, text); if (i < 3) b.Press("next"); }
            Is(b.E.Table.Rows[3][1].Number == 0, "the last one cancels"); Equal(b, "Multiply powers", "Multiply powers with numbers", "Divide powers", "Power of a product"); Close(ValueAt(Inside(b, "The exponent 0"), 1.9), Ans(b, "The exponent 0"), 1e-9, "zero"); Done8(b);
        }));
        yield return ("g8-big-numbers: three numbers, and the answers", () => Seeds("g8-big-numbers", 200, b =>
        {
            for (int i = 0; i < 3; i++) { double v = Nums(b.Read("The number"))[0]; int p = (int)Math.Floor(Math.Log10(v) + 1e-9); b.Set("place", 1); Is(b.Read("Your number") == "too small", "moved only"); b.Set("power", p).Record(); Close(Science(b.E.Table.Rows[i][2].Text.Trim('`')), v, 1e-3, "number"); if (i < 2) b.Press("next"); }
            foreach (string c in new[] { "Write in scientific notation", "Multiply in scientific notation", "Scientific notation in a story" }) { double a = Science(b.Q(c).Reply.Model.Split('*')[0]); Is(a >= 1 && a < 10, c); }
            Close(Science(b.Q("Write in scientific notation").Reply.Model), Given(b, "Write in scientific notation")[0], 1e-3, "write"); Close(Expr.Read(Inside(b, "From scientific notation")).Value, Ans(b, "From scientific notation"), 1e-3, "back"); Close(Expr.Read(Inside(b, "Multiply in scientific notation")).Value, Science(b.Q("Multiply in scientific notation").Reply.Model), 1e-3, "product"); var q = Given(b, "Scientific notation in a story"); Close(Science(b.Q("Scientific notation in a story").Reply.Model), q[0] * q[1], 1e-3, "signals");
            var o = b.Q("Compare powers of ten"); double x = Expr.Read(Inside(b, "Compare powers of ten")).Value, y = Expr.Read(Inside(b, "Compare powers of ten", 1)).Value; Close(Expr.Read(o.Options[o.Right].Trim('`')).Value, Math.Max(x, y), 1e-3, "larger"); Done8(b);
        }));
        yield return ("exam-g8-space-numbers: the answers", () => Seeds("exam-g8-space-numbers", 200, b =>
        {
            var p = Nums(((ExamProblem)b.E).Problem[0]); Close(Science(b.Q("Write in scientific notation").Reply.Model), p[0], 1e-3, "Ada"); Close(Science(b.Q("Scientific notation in a story").Reply.Model), p[0] * p[1], 1e-3, "Bheki"); Is(Science(b.Q("Scientific notation in a story").Reply.Model.Split('*')[0]) < 10, "form"); Equal(b, "Multiply and divide powers", "Power of a product"); Close(Expr.Read(Inside(b, "The exponent 0")).Value, Ans(b, "The exponent 0"), 1e-9, "zero"); Done8(b);
            { var side = Inside(b, "Powers with different bases").Split('='); double n = Ans(b, "Powers with different bases"); Close(Expr.Read(side[0]).Value, Math.Pow(Expr.Read(side[1].Split('^')[0]).Value, n), 1e-6, "powers"); }
        }));
        yield return ("g8-expression-tiles: three floors, and the answers", () => Seeds("g8-expression-tiles", 200, b =>
        {
            for (int i = 0; i < 3; i++) { string f = b.Read("Floor").Trim('`'); double none = Expr.Read(f).At(_ => 0), one = Expr.Read(f).At(_ => 1); b.Set("strips", one - none).Set("small", none - 1); Is(b.Read("Covered") == "not yet", "open"); b.Set("small", none); Is(b.Read("Covered") == "all of it", f); b.Record(); if (i < 2) b.Press("next"); }
            Equal(b, "Like terms", "Multiply out a bracket", "A minus sign in front of a bracket"); double x = Expr.Read(Inside(b, "Value of an expression", 1).Split('=')[1]).Value; Close(Expr.Read(Inside(b, "Value of an expression")).At(_ => x), Ans(b, "Value of an expression"), 1e-9, "value"); Done8(b);
        }));
        yield return ("exam-g8-field-expression: the answers", () => Seeds("exam-g8-field-expression", 200, b =>
        {
            var t = string.Join(" ", ((ExamProblem)b.E).Problem).Split('`'); Func<string, double, double> v = (s, x) => Expr.Read(s).At(_ => x); double shed = Nums(t[6])[0];
            foreach (double x in new[] { 2.0, 3.5 }) { double l = v(t[1], x), w = v(t[3], x), s = v(t[5], x) * shed; Is(v(t[5], x) < w && shed < l, "the shed fits"); Close(v(b.Q("Perimeter as an expression").Reply.Model, x), l + w + l + w, 1e-9, "perimeter"); Close(v(b.Q("Area as an expression").Reply.Model, x), l * w, 1e-9, "area"); Close(v(b.Q("Subtract expressions").Reply.Model, x), l * w - s, 1e-9, "without the shed"); }
            Close(ValueAt(Inside(b, "Divide by a monomial", 1), 1.7), ValueAt(b.Q("Divide by a monomial").Reply.Model, 1.7), 1e-9, "length"); double x0 = Given(b, "Value of an expression").Last(); Close(Ans(b, "Value of an expression"), v(t[1], x0) * v(t[3], x0) - v(t[5], x0) * shed, 1e-9, "value"); Done8(b);
            { double round = Given(b, "A length from the perimeter").Last(), x1 = 0; while (2 * (v(t[1], x1) + v(t[3], x1)) < round) x1++; Close(2 * (v(t[1], x1) + v(t[3], x1)), round, 1e-9, "a whole x"); Close(Ans(b, "A length from the perimeter"), v(t[1], x1), 1e-9, "the length"); }
        }));
        yield return ("exam-g8-term-towers: the answers", () => Seeds("exam-g8-term-towers", 200, b =>
        {
            double x = Expr.Read(Inside(b, "Value of an expression", 1).Split('=')[1]).Value; Close(Expr.Read(Inside(b, "Value of an expression")).At(_ => x), Ans(b, "Value of an expression"), 1e-9, "value"); Equal(b, "Like terms", "A minus sign in front of a bracket"); var q = b.Q("Find the mistake with brackets"); string start = Inside(b, "Find the mistake with brackets"); var ok = q.Options.Select(o => Math.Abs(ValueAt(o.Trim('`', '=', ' '), 1.3) - ValueAt(start, 1.3)) < 1e-9).ToArray(); Is(Array.IndexOf(ok, false) == q.Right, "the first wrong line"); Done8(b);
        }));
        yield return ("g8-balance-steps: every equation is solved step by step, and the answers", () => Seeds("g8-balance-steps", 200, b =>
        {
            double L() => Expr.Read(b.Read("Left side").Trim('`')).At(_ => 0); double Lx() => Expr.Read(b.Read("Left side").Trim('`')).At(_ => 1) - L(); double R() => Expr.Read(b.Read("Right side").Trim('`')).At(_ => 0); double Rx() => Expr.Read(b.Read("Right side").Trim('`')).At(_ => 1) - R();
            for (int i = 0; i < 3; i++)
            {
                double x = (R() - L()) / (Lx() - Rx()); Is(x == Math.Round(x) && x > 0, "a whole box"); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "not solved yet"); b.Press("left-one"); Is(b.E.Formula().Contains("!="), "it tips"); b.Press("right-one"); Is(!b.E.Formula().Contains("!="), "level");
                while (Rx() > 0) b.Press("left-box").Press("right-box"); while (L() > 0) b.Press("left-one").Press("right-one"); if (Lx() > 1) b.Press("share"); b.Wait(1).Record(); Is(b.E.Table.Rows[i][1].Text == $"`x = {x}`", "solution"); if (i < 2) b.Press("next");
            }
            Solves(b, "Solve by inspection", "Letters on both sides", "Equation with brackets", "Equation with a fraction", "The letter as an exponent"); Done8(b);
        }));
        yield return ("g8-story-bars: three stories, and the answers", () => Seeds("g8-story-bars", 200, b =>
        {
            for (int i = 0; i < 3; i++)
            {
                var c = (LabChoice)b.E.Controls.First(k => k.Id == "pick"); double must = Nums(b.Read("It must be"))[0]; int right = 0; string eq = ""; foreach (string o in c.Options) { int rows = b.E.Table.Rows.Count; if (c.Visible()) { b.Pick("pick", o).Press("check"); if (!c.Visible()) { right++; eq = o; } else { b.E.Record(); Is(b.E.Table.Rows.Count == rows, "wrong equation"); } } } Is(right == 1, "one equation is right");
                var s = eq.Trim('`').Split('='); double x = Enumerable.Range(1, 60).Single(v => Math.Abs(Expr.Read(s[0]).At(_ => v) - must) < 1e-9); Close(Expr.Read(s[1]).Value, must, 1e-9, "total"); b.Set("x", x - 1); int n = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == n, "too little"); b.Set("x", x).Record(); if (i < 2) b.Press("next");
            }
            var q = Given(b, "Words to an equation"); double a = Ans(b, "Solve the equation of a story"); Close(a * q[1] + q[0], q[2], 1e-9, "number"); double top = Ans(b, "Consecutive numbers"); Close(top + top - 1 + top - 2, Given(b, "Consecutive numbers")[0], 1e-9, "consecutive"); q = Given(b, "Ages"); double kid = Ans(b, "Ages"); Close(kid * q[0] - kid, q[1], 1e-9, "ages"); Done8(b);
        }));
        yield return ("exam-g8-fence-equation: the answers", () => Seeds("exam-g8-fence-equation", 200, b =>
        {
            var p = Nums(((ExamProblem)b.E).Problem[0]); double w = Ans(b, "Solve the equation of a story"); Close(w + w + (w + p[0]) + (w + p[0]), p[1], 1e-9, "fence"); var r = b.Q("Words to an equation").Reply; Is(r.Judge($"{p[1]} = 4x + {2 * p[0]}").Is == Judged.Right, "another form"); Is(r.Judge($"x = {w}").Is != Judged.Right, "only the solution isn't the equation"); Solves(b, "Letters on both sides", "Equation with a fraction", "The letter as an exponent"); Done8(b);
            { var n = Given(b, "An equation from ages"); double son = Ans(b, "An equation from ages"); Close(n[0] * son + n[1], n[2] * (son + n[1]), 1e-9, "ages"); Is(son * n[0] >= son + 15 && son * n[0] <= 60, $"a mother of {n[0] * son} and a son of {son}"); }
        }));
        yield return ("g8-number-machine: three rules, and the answers", () => Seeds("g8-number-machine", 200, b =>
        {
            for (int i = 0; i < 3; i++) { var n = Nums(b.E.Message.Substring(b.E.Message.IndexOf(". ") + 2)); double a = (n[7] - n[5]) / (n[6] - n[4]), c = n[5] - a * n[4]; Close(a * n[0] + c, n[1], 1e-9, "the first point"); b.Set("a", a).Set("b", c + (c > 0 ? -1 : 1)); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "not on the points"); b.Set("b", c).Set("x", 3); Close(Nums(b.Read("Output"))[0], n[7], 1e-9, "output"); b.Record(); if (i < 2) b.Press("next"); }
            string rule = Inside(b, "Output from a rule").Split('=')[1]; double x = Expr.Read(Inside(b, "Output from a rule", 1)).Value; Close(Expr.Read(rule).At(_ => x), Ans(b, "Output from a rule"), 1e-9, "output"); double inp = Ans(b, "Input from an output"); Close(Expr.Read(rule).At(_ => inp), Expr.Read(Inside(b, "Input from an output")).Value, 1e-9, "input");
            var t = Inside(b, "The rule of a table").Split(';').Select(s => Expr.Read(s).Value).ToArray(); string r2 = b.Q("The rule of a table").Reply.Model.Split('=')[1]; for (int k = 0; k < 4; k++) Close(Expr.Read(r2).At(_ => k), t[k], 1e-9, "table"); Is(b.Q("What the two numbers do").Options[b.Q("What the two numbers do").Right].Contains(t[1] > t[0] ? "up" : "down"), "direction"); Done8(b);
        }));
        yield return ("g8-journey-graph: three walks, and the answers", () => Seeds("g8-journey-graph", 150, b =>
        {
            for (int i = 0; i < 3; i++)
            {
                var n = Nums(b.E.Message.Substring(8)).Where(v => v >= 100).ToArray(); double[] d = b.E.Message.Contains("shop") ? new[] { n[0], n[0], 0 } : b.E.Message.Contains("slowly") ? new[] { n[0], n[1], n[1] } : new[] { n[0], n[0] - n[1], n[0] - n[1] }; Is(d.All(v => v >= 0 && v <= 1000), "on the graph"); b.Set("d0", d[0]).Set("d1", d[1]); int rows = b.E.Table.Rows.Count; if (d[2] != 0) { b.E.Record(); Is(b.E.Table.Rows.Count == rows, "not finished"); } b.Set("d2", d[2]).Press("play").Wait(6).Record(); Is(b.Read("Time") == "30 min", b.Read("Time")); Close(Nums(b.Read("From home"))[0], d[2], 1e-9, "end"); if (i < 2) b.Press("next");
            }
            var q = Given(b, "Speed from a graph"); Close(Ans(b, "Speed from a graph") * (q[2] - q[0]), q[3] - q[1], 1e-9, "speed"); q = Given(b, "When does the walk end"); Close((Ans(b, "When does the walk end") - q[2]) * q[3], q[1], 1e-9, "walk home"); q = Given(b, "Which part is fastest"); Is(q[7] - q[5] > q[3] - q[1] && q[7] - q[5] > q[11] - q[9], "B is fastest"); Done8(b);
        }));
        yield return ("exam-g8-bakkie-journey: the answers, read from the line", () => Seeds("exam-g8-bakkie-journey", 300, b =>
        {
            var e = (ShopJourney)b.E; var p = e.Line; Close(Ans(b, "Read a value from a graph"), p.Max(q => q.y), 1e-9, "market"); Close(Ans(b, "Read a time from a graph"), p[4].x - p[3].x, 1e-9, "stop"); Is(p[3].y == p[4].y && p[1].y == p[2].y && p[5].y == 0, "flat parts"); Close(Ans(b, "Speed from a graph"), (p[3].y - p[2].y) / (p[3].x - p[2].x), 1e-9, "speed");
            double v(int i) => Math.Abs(p[i + 1].y - p[i].y) / (p[i + 1].x - p[i].x); var best = b.Q("Which part is fastest"); int k = "ACE".IndexOf(best.Options[best.Right].Last()) * 2; Is(new[] { 0, 2, 4 }.All(i => i == k || v(i) < v(k)), "fastest"); Is(Enumerable.Range(0, 5).All(i => v(i) <= 110), "a safe speed"); Done8(b);
        }));
        yield return ("exam-g8-plot-rule: the table, the points and the answers", () => Seeds("exam-g8-plot-rule", 200, b =>
        {
            string rule = ((ExamProblem)b.E).Problem[0].Split('`')[1].Split('=')[1]; double f(double x) => Expr.Read(rule).At(_ => x); var q = b.Q("Plot points"); Is(q.Check().Is != Judged.Right, "not yet"); for (int i = 0; i < 5; i++) b.Set("y" + i, f(i - 2)); Is(q.Check().Is == Judged.Right, "plotted"); b.Set("y4", f(2) + 1); Is(q.Check().Help.Contains("4 of 5"), q.Check().Help);
            var gaps = b.Q("Complete a table").Gaps.All; for (int i = 0; i < 3; i++) Close(Expr.Read(gaps[i].Options[gaps[i].Right].Trim('`')).Value, f(2 * i - 2), 1e-9, "table"); Close(f(Ans(b, "Input from an output")), Expr.Read(Inside(b, "Input from an output", 1).Split('=')[1]).Value, 1e-9, "input"); var on = b.Q("Is the point on the graph"); var pt = Inside(b, "Is the point on the graph").Trim('(', ')').Split(';').Select(s => Expr.Read(s).Value).ToArray(); Is(on.Options[on.Right] == (f(pt[0]) == pt[1] ? "Yes" : "No"), "on the graph"); Done8(b);
            { var r2 = Expr.Read(b.Q("A rule from two points").Reply.Model); for (int i = 0; i < 2; i++) { var xy = Nums(Inside(b, "A rule from two points", i)); Close(r2.At(_ => xy[0]), xy[1], 1e-9, "on the line"); } }
        }));
    }
}
