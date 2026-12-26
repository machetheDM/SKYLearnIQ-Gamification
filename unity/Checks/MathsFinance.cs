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
            for (int seed = 1; seed <= 40; seed++)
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
        yield return ("money-timeline: the largest withdrawals, and the balance month by month", () =>
        {
            // The account as a bank keeps it: interest every month up to the change, and every quarter after it.
            double Bank(double p, double d, double w, int at, int o, double r1, double r2, int change) { double a = p; for (int m = 1; m <= 60; m++) { if (m <= 12 * change) a *= 1 + r1 / 12; else if (m % 3 == 0) a *= 1 + r2 / 4; if (m == 12 * at) a += d; if (m == 12 * o) a -= w; } return a; }
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("money-timeline", seed); bool play = seed <= 40;   // playing the scene is slow: 40 seeds. The answers: all of them
                b.E.Record(); Is(b.E.Table.Rows.Count == 0, "nothing to record yet"); if (play) foreach (var k in new[] { "carry0", "carry1", "carry2" }) b.Press(k).Wait(4.2);
                double goal = play ? NumbersList(b.E.Message)[0] : 0, last = 0; var w = (LabSlider)b.E.Controls.First(c => c.Id == "w");
                if (play) foreach (int year in new[] { 1, 2, 4 })
                {
                    b.Set("year", year).Set("w", 0); double End() { b.Wait(0.03); return NumbersList(b.Read("Balance at the end"))[0]; } int low = 0, high = (int)w.Max / 100; b.Set("w", w.Max); Is(End() < goal, "the slider is long enough"); while (high - low > 1) { int mid = (low + high) / 2; b.Set("w", 100 * mid); if (End() >= goal) low = mid; else high = mid; }
                    b.Set("w", 100 * low).Wait(0.03).Record();
                    Is(w.Value > last, $"seed {seed}: a later withdrawal may be larger"); last = w.Value;
                }
                var q = NumbersList(b.Q("Periods on the timeline").Ask); double p = q[0], d = q[1], o = q[3], r1 = q[5] / 100, r2 = q[7] / 100; int at = (int)q[2], y = (int)q[4], change = (int)q[6]; Is(q[8] == 5 && at < change && change < y && y < 5, "the order on the timeline " + string.Join(" ", q));
                Cents(b.Q("One deposit through a change of rate"), Bank(p, 0, 0, at, y, r1, r2, change), "first deposit"); Cents(b.Q("What the withdrawal costs at the end"), Bank(p, d, 0, at, y, r1, r2, change) - Bank(p, d, o, at, y, r1, r2, change), "withdrawal"); Cents(b.Q("The balance at the end"), Bank(p, d, o, at, y, r1, r2, change), "balance");
                var Q = b.Q("The largest withdrawal"); q = NumbersList(Q.Ask); Cents(Q, Seek(v => -Bank(p, d, v, at, (int)q[1], r1, r2, change), -q[2], 0, 60000), "largest withdrawal"); Is(Typed(Q) > 1000 && Typed(Q) < p, "a normal amount");
                var g = b.Q("Periods on the timeline").Gaps; string G(int k) => g.All[k].Options[g.All[k].Right]; Is(G(0) == $"`{12 * change}`" && G(1) == $"`{4 * (5 - change)}`" && G(2) == $"`{12 * (change - at)}`" && G(3) == G(1), "gaps");
                if (!play) continue;
                b.AnswerAll(); Is(b.E.Percent == 100, "100%"); foreach (var x in b.E.Questions.Where(x => x.Prove != null)) { x.Show(); b.Wait(0.05); Is(b.Read("Balance at the end") == "?" && b.Read("This amount at the end") == "?", "hidden"); }
                b.Q("The balance at the end").Prove(); b.Wait(0.05); Is(b.Read("Balance at the end") == b.Q("The balance at the end").Reply.Model, "scene"); Q.Prove(); b.Wait(0.05); Close(NumbersList(b.Read("Balance at the end"))[0], q[2], 0.01, "the balance ends at what is needed");
            }
        });
        yield return ("savings-jar: the smallest deposits, found by saving year by year", () =>
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var b = new Bench("savings-jar", seed); var said = NumbersList(b.E.Message); double goal = said[0], rate = said[2] / 100; b.E.Record(); Is(b.E.Table.Rows.Count == 0, "too early"); b.Press("run").Wait(5.5).Press("pour").Wait(3);
                foreach (int n in new[] { 10, 7, 4 })
                {
                    double x = 1000; while (Periods(0, rate, n, x) < goal) x += 100; b.Set("n", n).Set("x", x - 100).Wait(0.03); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "not enough yet"); b.Set("x", x).Wait(0.03).Record(); var row = b.E.Table.Rows[rows];
                    Close(row[2].Number + row[3].Number, Periods(0, rate, n, x), 0.005, "the jar"); Close(NumbersList(b.Read("With interest"))[0], Periods(0, rate, n, x), 0.0051, "reading");
                    for (int k = 1; k <= n; k += 3) { b.Set("pick", k).Wait(0.03); double one = NumbersList(b.E.Scene.Signs.First(t => t.Visible && t.Text.Contains("of interest")).Text)[0]; Close(one, Periods(x, rate, n - k), 0.51, "one deposit"); }
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("savings-jar: the answers are right month by month", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("savings-jar", seed); var Q = b.Q("Future value of monthly deposits"); var q = NumbersList(Q.Ask); double f = Periods(0, q[2] / 1200, (int)q[1] * 12, q[0]); Cents(Q, f, "future value"); Cents(b.Q("Interest in the jar"), f - q[0] * q[1] * 12, "interest");
                Q.Show(); b.Wait(0.03); Is(b.Read("With interest") == "?", "hidden"); Q.Prove(); b.Wait(0.03); Is(b.Read("With interest") == Q.Reply.Model, "scene");
                Q = b.Q("The deposit for a sinking fund"); q = NumbersList(Q.Ask); Is(q[1] == q[2], "the same years"); Cents(Q, Seek(x => Periods(0, q[3] / 1200, (int)q[1] * 12, x), q[0], 0, q[0]), "deposit");
                Q = b.Q("Deposits at the start of each period"); q = NumbersList(Q.Ask); double a = 0; for (int k = 0; k < 4 * q[1]; k++) a = (a + q[0]) * (1 + q[3] / 400); Cents(Q, a, "deposits at the start"); Q.Prove(); b.Wait(0.03); Is(b.Read("With interest") == Q.Reply.Model, "scene");
                // A wrong total still earns the marks for the interest that follows from it.
                Q = b.Q("Future value of monthly deposits"); q = NumbersList(Q.Ask); Q.Type("R900000"); Q.Type("R900000"); var I = b.Q("Interest in the jar"); I.Type(Exact.Rand(900000 - q[0] * q[1] * 12)); Is(I.Got == I.Marks, "follow-through");
            }
        });
        yield return ("house-loan: the payments for 20, 15 and 10 years, paid month by month", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("house-loan", seed); var said = NumbersList(b.E.Message); double loan = said[0], i = said[1] / 1200; var x = (LabSlider)b.E.Controls.First(c => c.Id == "x");
                foreach (int years in new[] { 10, 20, 15 })
                {
                    double pay = x.Min; while (Periods(loan, i, 12 * years, -pay) > 0) pay += 50; Is(pay + 50 <= x.Max, $"seed {seed}: the slider is long enough"); int rows = b.E.Table.Rows.Count; b.Set("x", pay - 50).Wait(0.03); b.E.Record(); Is(b.E.Table.Rows.Count == rows, "one step less is too little");
                    b.Set("x", pay).Wait(0.03).Record(); var row = b.E.Table.Rows[rows]; decimal owed = (decimal)loan, paid = 0; int n = 0; while (owed > 0) { decimal due = owed * (1 + (decimal)i), give = Math.Min(due, (decimal)pay); owed = due - give; paid += give; n++; if (n % 50 == 1) { b.Set("k", n).Wait(0.03); Close(NumbersList(b.Read("Still owed"))[0], (double)owed, 0.0051, "owed"); Close(NumbersList(b.Read("Paid so far"))[0], (double)paid, 0.0051, "paid"); } }
                    Close(row[2].Number, n, 0, "number of payments"); Close(row[3].Number, (double)paid - loan, 0.01, "interest"); Is(row[0].Number == years, "years");
                }
                b.Set("x", x.Min).Wait(0.03); Is(b.E.Message.Contains("grows"), "a payment that is too small"); b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("house-loan: the answers are right month by month", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("house-loan", seed); var Q = b.Q("The monthly instalment"); var q = NumbersList(Q.Ask); double i = q[1] / 1200; Cents(Q, Seek(x => -Periods(q[0], i, (int)q[2] * 12, -x), 0, 0, q[0]), "instalment"); Cents(b.Q("Interest in the first payment"), q[0] * i, "interest");
                b.Q("Interest in the first payment").Prove(); b.Wait(0.03); Is(b.Read("Interest in the next payment") == b.Q("Interest in the first payment").Reply.Model, "scene");
                Q = b.Q("The balance that is still owed"); q = NumbersList(Q.Ask); i = q[1] / 1200; Is(q[3] * 12 == q[4], "the years and the payment number"); Cents(Q, Periods(q[0], i, (int)q[4], -q[2]), "balance"); Q.Show(); b.Wait(0.03); Is(b.Read("Still owed") == "?", "hidden"); Q.Prove(); b.Wait(0.03); Is(b.Read("Still owed") == Q.Reply.Model, "scene");
                double left = q[0]; int n = 0; while (left * (1 + i) > q[2]) { left = left * (1 + i) - q[2]; n++; } Close(Typed(b.Q("The number of payments")), n + 1, 0, "payments"); Cents(b.Q("The last payment"), left * (1 + i), "last payment");
                Q = b.Q("The number of payments"); Q.Type("100"); Q.Type("100"); var F = b.Q("The last payment"); F.Type(Exact.Rand(Periods(q[0], i, 99, -q[2]) * (1 + i))); Is(F.Got == F.Marks, "follow-through");
                q = NumbersList(b.Q("A payment that is too small").Ask); Is(q[1] < q[0] - 1, "too small");
            }
        });
        yield return ("payment-dates: the tower is worth all the payments, on every date", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("payment-dates", seed);
                for (int round = 0; round < 3; round++)
                {
                    b.E.Record(); Is(b.E.Table.Rows.Count == round && b.Read("Value of the tower") == "?", "guess first"); b.Press("drop").Wait(0.03); int land = (int)NumbersList(b.Read("Where it stands"))[0]; var f = Shown(b.E); double x = f.First(v => v >= 1000), i = f.First(v => v > 0 && v < 1);
                    b.Set("move", round == 0 ? 0 : 12).Wait(0.03); if (round == 2) b.Set("move", land + 1).Wait(0.03); b.Record(); var row = b.E.Table.Rows[round]; int first = (int)row[0].Number, last = (int)row[1].Number, at = (int)row[4].Number;
                    Is(row[3].Number == land && row[5].Number == at - land && (round == 0 ? land == first - 1 : land == last), "the landing place");
                    foreach (int t in new[] { at, 0, 5, 12 }) { double sum = 0; for (int y = first; y <= last; y++) sum += t >= y ? Periods(x, i, t - y) : Seek(v => Periods(v, i, y - t), x, 0, 2 * x); b.Set("move", t).Wait(0.03); Close(NumbersList(b.Read("Value of the tower"))[0], sum, 0.0051, $"seed {seed}, round {round}: the value in year {t}"); }
                    if (round < 2) b.Press("next");
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("payment-dates: the answers are right month by month", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("payment-dates", seed); var Q = b.Q("A loan with a late first payment"); var q = NumbersList(Q.Ask); double After(double x) { double a = q[0]; for (int m = 1; m < q[3] + q[2]; m++) { a *= 1 + q[1] / 1200; if (m >= q[3]) a -= x; } return a; } Cents(Q, Seek(x => -After(x), 0, 0, q[0]), "late payment"); Close(Typed(b.Q("The landing place")), q[3] - 1, 0, "landing");
                Q.Prove(); b.Wait(0.03); Close(NumbersList(b.Read("Value of the tower"))[0], Periods(q[0], q[1] / 1200, (int)q[3] - 1), 0.0051, "scene");
                Q = b.Q("Savings that stop early"); q = NumbersList(Q.Ask); Cents(Q, Periods(Periods(0, q[3] / 1200, 12 * (int)q[1], q[0]), q[3] / 1200, 12 * (int)q[2]), "stop early"); Q.Prove(); b.Wait(0.03); Is(b.Read("Value of the tower") == Q.Reply.Model, "scene");
                Q = b.Q("The number of deposits"); q = NumbersList(Q.Ask); int n = 0; for (double a = 0; a < q[2]; n++) a = a * (1 + q[1] / 1200) + q[0]; Close(Typed(Q), n, 0, "deposits");
            }
        });
    }
}
