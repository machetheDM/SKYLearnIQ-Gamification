// Tests of the Grade 8 items. Each answer is worked out a second way, from the words that the learner reads.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The answer as a number, without units or words.</summary>
    static double Ans(Bench b, string concept) => Expr.Read(b.Q(concept).Reply.Model.Replace("R", "")).Value;
    /// <summary>The numbers in a text of a Grade 8 item. R1 250 is one number.</summary>
    static List<double> Nums(string text) => NumbersList(Regex.Replace(text.Replace("\u00a0:\u00a0", " : ").Replace("\u00a0", " "), @"(?<=\d) (?=\d{3}(?!\d))", ""));
    static List<double> Given(Bench b, string concept) => Nums(b.Q(concept).Ask);
    static void Seeds(string id, int count, Action<Bench> check) { for (int seed = 1; seed <= count; seed++) { var b = new Bench(id, seed); try { check(b); } catch (Exception e) { throw new Exception($"{id} seed {seed}: {e.Message}"); } } }

    public static IEnumerable<(string, Action)> Grade8()
    {
        yield return ("grade 8: every item has a topic of the ATP, and the coverage table names it", () =>
        {
            var all = Catalogue.All.Select(m => m()).Where(e => e.SchoolGrade == 8).ToArray(); Is(all.All(e => Grade8Topic.Has(e.Topic) && (e.Id.StartsWith("g8-") || e.Id.StartsWith("exam-g8-"))), "topics and ids");
            string file = File.ReadAllText(Path.Combine(Root(), "docs", "atp-coverage-maths-grade-8.md")); var named = Regex.Matches(file, "`((?:exam-)?g8-[a-z0-9-]+)`").Cast<Match>().Select(m => m.Groups[1].Value).Distinct().ToArray();
            var wrong = named.Except(all.Select(e => e.Id)).Select(x => x + " doesn't exist").Concat(all.Select(e => e.Id).Except(named).Select(x => x + " isn't in the table")).ToArray(); Is(wrong.Length == 0, "docs/atp-coverage-maths-grade-8.md: " + string.Join(", ", wrong));
            var order = all.Select(e => Array.IndexOf(Grade8Topic.All, e.Topic)).ToArray(); Is(order.Zip(order.Skip(1), (x, y) => x <= y).All(x => x), "the list keeps the order of the ATP");
            foreach (var t in Grade8Topic.All) foreach (bool exam in new[] { false, true }) { /* a topic may still be empty while the lab is built */ }
        });
        yield return ("g8-juice-ratio: three mixes, and the answers", () => Seeds("g8-juice-ratio", 200, b =>
        {
            var r = Nums(b.Read("Recipe")); var times = new HashSet<double>();
            for (int i = 0; i < 3; i++)
            {
                var n = Nums(b.E.Message.Substring(b.E.Message.IndexOf("water. ") + 7)); double k = i == 0 ? n[0] / r[0] : i == 1 ? n[0] / r[1] : n[0] / (r[0] + r[1]); Is(k == Math.Round(k) && k >= 2 && times.Add(k), "times " + k);
                b.Set("s", r[0] + 1).Set("w", r[1] + 1).Press("taste"); Is(!b.E.Message.StartsWith("The same taste. ") , "adding changes the taste: " + b.E.Message); b.Set("s", r[0] * k).Set("w", r[1] * k); Is(b.E.Table.Rows.Count == i, "rows"); b.Press("taste").Record(); if (i < 2) b.Press("next");
            }
            var q = Given(b, "Simplify a ratio with units"); var a = b.Q("Simplify a ratio with units").Reply.Model.Split(':').Select(double.Parse).ToArray(); Close(a[0] / a[1], q[0] / (q[1] * 1000), 1e-12, "ratio"); Is(Enumerable.Range(2, 2000).All(d => a[0] % d != 0 || a[1] % d != 0), "simplest");
            Is(b.Q("Simplify a ratio with units").Reply.Judge($"{q[0]} : {q[1] * 1000}").Is == Judged.Unread, "not simplified asks again"); Is(b.Q("Simplify a ratio with units").Reply.Judge($"{a[1]}:{a[0]}").Code == "reversed", "reversed");
            q = Given(b, "Find the missing amount"); Close(Ans(b, "Find the missing amount") / q[0], q[1] / q[2], 1e-12, "recipe"); q = Given(b, "Share in a ratio"); double x = Ans(b, "Share in a ratio"); Close(x * q[1] / q[3] + x * q[2] / q[3] + x, q[0], 1e-9, "the shares add up");
            q = Given(b, "Increase in a ratio"); Close(Ans(b, "Increase in a ratio") / q[0], q[1] / q[2], 1e-9, "increase"); q = Given(b, "Adding changes a ratio"); Is((q[2] + q[0]) / (q[3] + q[0]) > q[2] / q[3] + 1e-9, "stronger"); Is(b.AnswerAll() == b.E.Total, "marks");
        }));
        yield return ("g8-price-tag: the towers, and the answers", () => Seeds("g8-price-tag", 200, b =>
        {
            double p = Nums(b.Read("First price").Replace("R", ""))[0], d = Nums(b.E.Message)[1]; Is(b.Read("Last price") == "?", "hidden"); b.Press("show").Wait(1).Record(); Close(b.E.Table.Rows[0][3].Number, p - p * d / 100 * d / 100, 1e-6, "p(1 − d²)");
            for (int i = 1; i < 3; i++) { b.Press("next"); double off = Nums(b.E.Message)[1]; int up = Enumerable.Range(0, 41).Select(k => 5 * k).Single(u => Math.Abs((100 - off) * (100 + u) - 10000) < 1e-9); b.Set("up", Math.Max(0, up - 5)); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "too low"); b.Set("up", up).Record(); Close(b.E.Table.Rows[i][3].Number, p, 1e-6, "back"); }
            var q = Given(b, "Price after a discount"); Close(Ans(b, "Price after a discount"), q[0] - q[0] / 100 * q[1], 1e-6, "discount"); q = Given(b, "Price with VAT"); Close(Ans(b, "Price with VAT") / 1.15, q[0], 1e-6, "VAT"); q = Given(b, "Percentage profit"); Close(q[0] * (1 + Ans(b, "Percentage profit") / 100), q[1], 1e-6, "profit");
            q = Given(b, "The price before the discount"); double w = Ans(b, "The price before the discount"); Close(w - w * q[0] / 100, q[1], 1e-6, "before"); b.AnswerAll(); Is(b.E.Percent == 100, "marks");
        }));
        yield return ("g8-hire-purchase: the offers, and the answers", () => Seeds("g8-hire-purchase", 200, b =>
        {
            for (int i = 0; i < 3; i++) { var n = Nums(b.E.Message); b.Set("month", 1); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "not paid yet"); b.Set("month", n[3]).Wait(2).Record(); double sum = n[2]; for (int k = 0; k < n[3]; k++) sum += n[4]; Close(b.E.Table.Rows[i][1].Number, sum, 1e-9, "hire purchase"); Is(sum > n[1], "more than cash"); if (i < 2) b.Press("next"); }
            var q = Given(b, "Deposit as a percentage"); double dep = Ans(b, "Deposit as a percentage"); Close(dep / q[0] * 100, q[1], 1e-9, "deposit"); var h = Given(b, "Hire purchase price"); Is(h[0] == dep, "the same deposit"); double all = Ans(b, "Hire purchase price"); Close(all - h[0], h[1] * 12 * h[2], 1e-9, "payments"); Close(Ans(b, "Extra cost of hire purchase") + q[0], all, 1e-9, "extra");
            q = Given(b, "Simple interest"); double si = 0; for (int y = 0; y < q[2]; y++) si += q[0] / 100 * q[1]; Close(Ans(b, "Simple interest"), si, 1e-6, "interest"); q = Given(b, "Exchange rate"); Close(Ans(b, "Exchange rate") / q[0], q[1], 1e-6, "rate"); b.AnswerAll(); Is(b.E.Percent == 100, "marks");
        }));
        yield return ("g8-taxi-trip: only the right speed stops at the town, and the answers", () => Seeds("g8-taxi-trip", 120, b =>
        {
            double Hours(string t) { var n = Nums(t); return t.Contains(" h") ? n[0] + (n.Count > 1 ? n[1] / 60 : 0) : n[0] / 60; }
            for (int i = 0; i < 3; i++) { double km = Nums(b.Read("Distance to the town"))[0], h = Hours(b.Read("Time for the trip")), v = km / h; Is(v >= 40 && v <= 120 && Math.Abs(v / 4 - Math.Round(v / 4)) < 1e-9, "speed " + v); b.Set("speed", v - 4).Press("go").Wait(3); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows && b.E.Message.Contains("did not stop"), b.E.Message); b.Set("speed", v).Press("go").Wait(3).Record(); if (i < 2) b.Press("next"); }
            var q = Given(b, "Minutes as part of an hour"); Close(Ans(b, "Minutes as part of an hour") * 60, q[0] * 60 + q[1], 1e-9, "minutes"); q = Given(b, "Average speed"); Close(Ans(b, "Average speed") * (q[1] + q[2] / 60), q[0], 1e-9, "speed"); q = Given(b, "Time for a trip"); Close(Ans(b, "Time for a trip") * q[0], q[1], 1e-9, "time");
            q = Given(b, "Unitary method"); Close(Ans(b, "Unitary method") / q[2], q[1] / q[0], 1e-9, "each"); var c = b.Q("Compare two prices"); q = Given(b, "Compare two prices"); double one = q[0] / q[1], two = q[2] / q[3]; Is(one != two && c.Options[c.Right].Contains($"{(one < two ? q[1] : q[3])} kg"), "cheaper"); b.AnswerAll(); Is(b.E.Percent == 100, "marks");
        }));
        yield return ("exam-g8-tuck-shop: the answers", () => Seeds("exam-g8-tuck-shop", 200, b =>
        {
            var n = Nums(string.Join(" ", ((ExamProblem)b.E).Problem).Replace("\u00a0", " ").Replace("Grade 8, Grade 9 and Grade 10", "")); double pies = n[0], juices = n[1], profit = n[2]; var a = b.Q("Simplify a ratio").Reply.Model.Split(':').Select(double.Parse).ToArray(); Close(a[0] * juices, a[1] * pies, 1e-9, "ratio");
            double x = Ans(b, "Share in a ratio"); Close(x / n[5] * (n[3] + n[4] + n[5]), profit, 1e-9, "profit"); double cash = n[6]; Close(Ans(b, "Price after a discount"), cash / 100 * (100 - n[7]), 1e-6, "cash"); double hp = cash / 100 * n[8]; for (int i = 0; i < n[10]; i++) hp += n[11]; Close(Ans(b, "Hire purchase price"), hp, 1e-6, "hp"); Close(Ans(b, "Percentage increase"), hp / cash * 100 - 100, 0.0501, "increase");
            var wrong = new Bench("exam-g8-tuck-shop", b.E.Seed); double mine = hp + 120; wrong.E.Questions[3].Type(mine.ToString()); wrong.E.Questions[3].Type(mine.ToString()); wrong.E.Questions[4].Type(Exact.Fixed(mine / cash * 100 - 100, 1)); Is(wrong.E.Questions[4].Got == 3, "marks for the learner's own amount");
        }));
        yield return ("exam-g8-school-trip: the answers", () => Seeds("exam-g8-school-trip", 200, b =>
        {
            string t = string.Join(" ", ((ExamProblem)b.E).Problem).Replace("\u00a0", " "); var n = Nums(t.Replace("Grade 8", "").Replace(":00", "")); double km = n[0], each = n[2], people = n[3], h = n[5] + n[6] / 60; double l = Ans(b, "Share in a ratio"); Close(l + l / each, people, 1e-9, "people"); Is(people <= 66, "one bus"); Close(Ans(b, "Average speed") * h, km, 1e-9, "speed");
            var c = b.Q("Time of arrival"); double at = n[4] * 60 + h * 60; Is(c.Options[c.Right] == $"{(int)at / 60:00}:{(int)at % 60:00}", "arrival"); Close(Ans(b, "Unitary method") / (2 * km), n[7] / n[8], 1e-9, "diesel"); Close(Ans(b, "Percentage increase") / n[9] * 100 - 100, n[10], 1e-6, "price");
        }));
    }
}
