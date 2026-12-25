// Tests of the Mathematics activities of the topic Finance. Test names start with the id.
// Every amount is worked out again period by period, as a bank does it, from the numbers in the text that the learner reads.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The amount after so many periods, one period at a time. Pay is what goes in (or out, when negative) at the end of each period.</summary>
    static double Periods(double amount, double rate, int n, double pay = 0) { decimal a = (decimal)amount, i = (decimal)rate, x = (decimal)pay; for (int k = 0; k < n; k++) a += a * i + x; return (double)a; }
    /// <summary>The numbers in the live formula.</summary>
    static List<double> Shown(Experiment e) => NumbersList(System.Text.RegularExpressions.Regex.Replace(e.Formula(), @"col\(\w+ ; ([^()]*)\)", "$1"));
    static double Typed(Question q) => Expr.Read(q.Reply.Model.Replace("R", "")).Value;
    /// <summary>A number that makes a rising function reach a target, found by halving.</summary>
    static double Seek(Func<double, double> f, double target, double low, double high) { bool up = f(high) > f(low); for (int k = 0; k < 80; k++) { double m = (low + high) / 2; if (f(m) < target == up) low = m; else high = m; } return (low + high) / 2; }
    static void Cents(Question q, double other, string what) => Is(Math.Abs(Typed(q) - other) < 0.0051, $"{what}: the answer is {q.Reply.Model}, and the other way gives {other:0.0000} ({q.Ask})");

    public static IEnumerable<(string, Action)> MathsFinance()
    {
        yield return ("simple-or-compound: the rounds, the guess and the table", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("simple-or-compound", seed);
                for (int round = 0; round < 3; round++)
                {
                    var said = NumbersList(b.E.Message); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows && b.Read("Account B") == "?", "nothing is shown before the guess");
                    double s = said[1] / 100, c = said[2] / 100, A = 1, B = 1; int year = 0; while (B <= A + 1e-12 || year == 0) { year++; A += s; B *= 1 + c; Is(year < 40, "B passes A"); }
                    b.Set("guess", 5).Press("go").Wait(7.5).Record(); var row = b.E.Table.Rows[round]; Close(row[2].Number, year, 0, $"seed {seed}: the year in which B passes A"); Close(row[0].Number, said[1], 1e-9, "rate A");
                    b.Set("n", year).Wait(0.1); Is(NumbersList(b.Read("Account B"))[0] > NumbersList(b.Read("Account A"))[0], "more in that year"); b.Set("n", year - 1).Wait(0.1); Is(NumbersList(b.Read("Account B"))[0] <= NumbersList(b.Read("Account A"))[0], "not yet a year earlier");
                    if (round < 2) b.Press("next");
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("simple-or-compound: the answers are right year by year", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("simple-or-compound", seed); List<double> N(string c) => NumbersList(b.Q(c).Ask);
                var q = N("Amount with simple interest"); double a = q[0]; for (int k = 0; k < q[2]; k++) a += q[0] * q[1] / 100; Cents(b.Q("Amount with simple interest"), a, "simple");
                q = N("Amount with compound interest"); Cents(b.Q("Amount with compound interest"), Periods(q[0], q[1] / 100, (int)q[2]), "compound");
                q = N("Inflation: the price some years ago"); Close(Periods(Typed(b.Q("Inflation: the price some years ago")), q[1] / 100, (int)q[2]), q[0], 0.01, "the old price grows to the new one"); Is(q[2] == q[3], "the same years");
                q = N("Finding the rate"); Close(Typed(b.Q("Finding the rate")), Math.Round(100 * Seek(i => Periods(q[0], i, (int)q[2]), q[1], 0, 0.5), 2), 0.0051, "rate");
                q = N("When compound interest passes simple interest"); double A = 100, B = 100; int n = 0; do { n++; A += q[0]; B += B * q[1] / 100; } while (B <= A); Close(Typed(b.Q("When compound interest passes simple interest")), n, 0, "year");
                foreach (var x in b.E.Questions.Where(x => x.Prove != null)) { x.Show(); b.Wait(0.05); Is(b.Read(b.E.Readings.Last().Name) == "?", "Show hides the amounts"); x.Prove(); b.Wait(0.05); }
                b.Q("Amount with compound interest").Prove(); b.Wait(0.05); Is(b.Read("Amount") == b.Q("Amount with compound interest").Reply.Model, "the scene shows the answer: " + b.Read("Amount"));
                b.Q("Amount with simple interest").Prove(); b.Wait(0.05); Is(b.Read("Account A") == b.Q("Amount with simple interest").Reply.Model, "the scene shows the answer");
            }
        });
        yield return ("taxi-loses-value: the rounds, and the times in the table", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("taxi-loses-value", seed);
                for (int round = 0; round < 3; round++)
                {
                    int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows && b.Read("Straight line") == "?", "nothing is shown before the guess");
                    b.Press("drive").Wait(7.5).Record(); var row = b.E.Table.Rows[round]; double rate = row[0].Number / 100; Is(b.E.Table.Rows.Take(round).All(r => r[0].Number != row[0].Number), "another rate");
                    // The times are right when the value there is half: walk through whole years, and then a part of a year.
                    double v = 1; int year = 0; while (v * (1 - rate) > 0.5) { v *= 1 - rate; year++; } Is(row[2].Number > year - 1e-9 && row[2].Number <= year + 1 + 1e-9, "half in this year"); Close(Math.Pow(1 - rate, row[2].Number), 0.5, 1e-9, "half"); Close(1 - rate * row[1].Number, 0.5, 1e-9, "half on the straight line"); Close(row[3].Number, 2 * row[1].Number, 1e-9, "zero"); Is(row[1].Number < row[2].Number, "the straight line is first");
                    b.Set("n", 3).Wait(0.1); double p = Shown(b.E).First(x => x > 1000), a = p; for (int k = 0; k < 3; k++) a -= p * rate; Close(NumbersList(b.Read("Straight line"))[0], a, 0.006, "straight line"); Close(NumbersList(b.Read("Reducing balance"))[0], Periods(p, -rate, 3), 0.006, "reducing balance");
                    if (round < 2) b.Press("next");
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("taxi-loses-value: the answers are right year by year", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("taxi-loses-value", seed); List<double> N(string c) => NumbersList(b.Q(c).Ask); Question Q;
                Q = b.Q("Value on a straight line"); var q = N(Q.Concept); double v = q[0]; for (int k = 0; k < q[2]; k++) v -= q[0] * q[1] / 100; Cents(Q, v, "straight line"); Q.Prove(); b.Wait(0.05); Is(b.Read("Straight line") == Q.Reply.Model, "scene");
                Q = b.Q("Value on a reducing balance"); q = N(Q.Concept); Cents(Q, Periods(q[0], -q[1] / 100, (int)q[2]), "reducing balance"); Q.Prove(); b.Wait(0.05); Is(b.Read("Reducing balance") == Q.Reply.Model, "scene");
                Q = b.Q("Rate on a straight line"); q = N(Q.Concept); double left = Q.Ask.Contains("half") ? 0.5 : Q.Ask.Contains("third") ? 1 / 3.0 : Q.Ask.Contains("quarter") ? 0.25 : 0.4; v = 1; for (int k = 0; k < q[0]; k++) v -= Typed(Q) / 100; Close(v, left, 1e-9, "what is left");
                Q = b.Q("Finding n with logarithms"); q = N(Q.Concept); Close(Typed(Q), Seek(n => q[0] * Math.Pow(1 - q[1] / 100, n), q[2], 0, 60), 0.0051, "n"); Is(Periods(q[0], -q[1] / 100, (int)Math.Floor(Typed(Q))) >= q[2] && Periods(q[0], -q[1] / 100, (int)Math.Floor(Typed(Q)) + 1) < q[2], "between these years"); Is(Typed(Q) > 2 && Typed(Q) < 11, "a normal time");
                Q = b.Q("Rate on a reducing balance"); q = N(Q.Concept); Close(Typed(Q), 100 * Seek(i => Periods(q[0], -i, (int)q[1]), q[2], 0, 0.9), 0.0051, "rate");
                foreach (var x in b.E.Questions.Where(x => x.Prove != null)) { x.Show(); b.Wait(0.05); Is(b.Read("Straight line") == "?" && b.Read("Reducing balance") == "?", "Show hides the values"); }
            }
        });
        yield return ("effective-rate: the task can be done, and the table shows a pattern", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("effective-rate", seed); double goal = NumbersList(b.E.Message)[0] / 100; double before = goal * 100;
                foreach (var (name, m) in new[] { ("Half-yearly", 2), ("Quarterly", 4), ("Monthly", 12) })
                {
                    b.Pick("often", name); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "8% must not reach the line"); double r = 100 * Seek(i => Periods(1, i / m, m) - 1, goal, 0, 0.5);
                    b.Set("rate", r).Wait(0.1).Record(); var row = b.E.Table.Rows[rows]; Close(row[3].Number, 100 * (Periods(1, row[2].Number / 100 / m, m) - 1), 1e-6, "effective"); Is(row[2].Number < before - 0.01, $"seed {seed}: the nominal rate falls"); before = row[2].Number; b.Set("rate", 8);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("effective-rate: the answers are right step by step", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("effective-rate", seed); int M(string t) => t.Contains("monthly") ? 12 : t.Contains("quarterly") ? 4 : t.Contains("half-yearly") ? 2 : throw new Exception(t); Question Q;
                Q = b.Q("From nominal to effective"); var q = NumbersList(Q.Ask); int m = M(Q.Ask); Close(Typed(Q), 100 * (Periods(1, q[0] / 100 / m, m) - 1), 0.0051, "effective"); Q.Prove(); b.Wait(0.05); Is(b.Read("Effective rate") == Q.Reply.Model + "%", "scene");
                Q = b.Q("From effective to nominal"); q = NumbersList(Q.Ask); m = M(Q.Ask); Close(Typed(Q), 100 * Seek(i => Periods(1, i / m, m) - 1, q[0] / 100, 0, 0.9), 0.0051, "nominal"); Q.Show(); b.Wait(0.05); Is(b.Read("Effective rate") == "?", "hidden");
                Q = b.Q("The better investment"); q = NumbersList(Q.Ask); double x = 100 * Periods(1, q[0] / 1200, 12) - 100, y = 100 * Periods(1, q[1] / 200, 2) - 100; string right = Q.Options[Q.Right]; var rates = NumbersList(right); Is(right.StartsWith(x > y ? "Bank X" : "Bank Y"), "the better bank"); Close(rates[0], Math.Max(x, y), 0.0051, "its rate"); Close(rates[1], Math.Min(x, y), 0.0051, "the other rate");
                Q = b.Q("Rate and number of periods"); q = NumbersList(Q.Ask); m = M(Q.Ask); Is(Q.Gaps.All[0].Options[Q.Gaps.All[0].Right] == $"`{Exact.Num(q[0] / 100)}/{m}`" && Q.Gaps.All[1].Options[Q.Gaps.All[1].Right] == $"`{q[1] * m}`", "gaps");
                Q = b.Q("Amount with more periods in a year"); q = NumbersList(Q.Ask); m = M(Q.Ask); Cents(Q, Periods(q[0], q[1] / 100 / m, (int)q[2] * m), "amount");
            }
        });
    }
}
