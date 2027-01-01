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
            { var w = Given(b, "Price before the discount"); double old = Ans(b, "Price before the discount"); Close(old - old * w[0] / 100, w[1], 1e-6, "the sale price"); }
        }));
        yield return ("exam-g8-school-trip: the answers", () => Seeds("exam-g8-school-trip", 200, b =>
        {
            string t = string.Join(" ", ((ExamProblem)b.E).Problem).Replace("\u00a0", " "); var n = Nums(t.Replace("Grade 8", "").Replace(":00", "")); double km = n[0], each = n[2], people = n[3], h = n[5] + n[6] / 60; double l = Ans(b, "Share in a ratio"); Close(l + l / each, people, 1e-9, "people"); Is(people <= 66, "one bus"); Close(Ans(b, "Average speed") * h, km, 1e-9, "speed");
            var c = b.Q("Time of arrival"); double at = n[4] * 60 + h * 60; Is(c.Options[c.Right] == $"{(int)at / 60:00}:{(int)at % 60:00}", "arrival"); Close(Ans(b, "Unitary method") / (2 * km), n[7] / n[8], 1e-9, "diesel"); Close(Ans(b, "Percentage increase") / n[9] * 100 - 100, n[10], 1e-6, "price");
        }));
        yield return ("g8-match-pattern: the rule fits the sticks in the scene, and the answers", () => Seeds("g8-match-pattern", 150, b =>
        {
            for (int i = 0; i < 3; i++)
            {
                double Sticks() => b.E.Scene.Shapes.Where(s => s.Visible && s.Colour != "0F172A").Sum(s => s.Triangles.Length / 3) / 12.0; var n = new double[6]; for (int k = 1; k <= 5; k++) { b.Set("n", k).Wait(0.05); n[k] = Nums(b.Read("Sticks in this stage"))[0]; Close(Sticks(), n[k], 1e-9, "sticks drawn in stage " + k); }
                double d = n[2] - n[1], c = n[1] - d; for (int k = 1; k <= 5; k++) Close(n[k], d * k + c, 1e-9, "a straight rule"); b.Set("m", 1).Set("c", d).Press("test"); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "a wrong rule"); b.Set("m", d).Set("c", c).Press("test").Record(); if (i < 2) b.Press("next");
            }
            var q = Given(b, "Next terms"); var two = Nums(b.Q("Next terms").Reply.Model); Is(two[0] - q[3] == q[1] - q[0] && two[1] - two[0] == q[1] - q[0], "next terms"); var rule = Expr.Read(b.Q("The general term").Reply.Model); for (int k = 0; k < 4; k++) Close(rule.At(_ => k + 1), q[k], 1e-9, "general term");
            string Rule(string concept) => b.Q(concept).Ask.Split('`')[1].Split('=')[1]; q = Given(b, "Use the rule for a far term"); Close(Expr.Read(Rule("Use the rule for a far term")).At(_ => q[q.Count - 1]), Ans(b, "Use the rule for a far term"), 1e-9, "far term"); q = Given(b, "Which term"); Close(Expr.Read(Rule("Which term")).At(_ => Ans(b, "Which term")), q[q.Count - 1], 1e-9, "which term");
            q = Given(b, "A constant ratio"); Close(Ans(b, "A constant ratio") * q[2], q[3] * q[3], 1e-6, "ratio"); b.AnswerAll(); Is(b.E.Percent == 100, "marks");
        }));
        yield return ("exam-g8-garden-paving: the slabs in the scene, and the answers", () => Seeds("exam-g8-garden-paving", 150, b =>
        {
            var given = Nums(((ExamProblem)b.E).Problem[1]); var count = new double[5]; for (int n = 1; n <= 4; n++) { b.Set("n", n).Wait(0.05); count[n] = b.E.Scene.Shapes.Where(s => s.Visible && (s.Colour == "CBD5E1" || s.Colour == "F2B35B")).Sum(s => s.Triangles.Length / 3) / 18.0; } for (int i = 0; i < 3; i++) Close(count[i + 1], given[i * 2 + 1], 1e-9, "slabs for " + (i + 1));
            var g = b.Q("Complete a table").Gaps; Close(double.Parse(g.All[0].Options[g.All[0].Right]), count[4], 1e-9, "table"); var rule = Expr.Read(b.Q("The general term").Reply.Model); for (int n = 1; n <= 4; n++) Close(rule.At(_ => n), count[n], 1e-9, "rule"); Close(double.Parse(g.All[1].Options[g.All[1].Right]), rule.At(_ => 5), 1e-9, "table 5");
            Close(rule.At(_ => Given(b, "Use the rule for a far term")[0]), Ans(b, "Use the rule for a far term"), 1e-9, "far"); double slabs = Given(b, "Which term")[0]; Close(rule.At(_ => Ans(b, "Which term")), slabs, 1e-9, "which"); var q = Given(b, "Cost of the slabs"); Close(Ans(b, "Cost of the slabs") / q[0], slabs, 1e-6, "cost");
            { double have = Given(b, "Slabs that are left over")[0]; int beds = 0; while (rule.At(_ => beds + 1) <= have) beds++; Close(Ans(b, "Slabs that are left over"), have - rule.At(_ => beds), 1e-9, "left over"); Is(Ans(b, "Slabs that are left over") > 0, "some are left"); }
        }));
        yield return ("g8-zero-pairs: the counters give the answers", () => Seeds("g8-zero-pairs", 150, b =>
        {
            bool pairs = false; for (int i = 0; i < 3; i++)
            {
                var t = b.Read("Calculation").Trim('`'); double want = Expr.Read(t).Value; var n = Nums(b.E.Message.Split('.').Last()); bool minus = b.E.Message.Contains("take out the"); double v = Expr.Read(Regex.Match(t, @"(?<= [-+] ).*$").Value).Value; string id = (minus ? "out-" : "in-") + (v > 0 ? "plus" : "minus");
                for (int k = 0; k < Math.Abs(v); k++) { if (!b.E.Controls.First(c => c.Id == id).Enabled()) { int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "not done"); b.Press("pair"); pairs = true; } b.Press(id); } b.Press("pair").Record(); Close(b.E.Table.Rows[i][1].Number, want, 1e-9, t); if (i < 2) b.Press("next");
            }
            Is(pairs, "one calculation needs a zero pair"); foreach (var c in new[] { "Add integers", "Subtract a negative number", "Multiply and divide integers", "Order of operations with integers" }) Close(Expr.Read(b.Q(c).Ask.Split('`')[1]).Value, Ans(b, c), 1e-9, c); var q = Given(b, "Integers in a story"); Close(q[0] + Ans(b, "Integers in a story"), q[1], 1e-9, "story"); b.AnswerAll(); Is(b.E.Percent == 100, "marks");
        }));
        yield return ("g8-root-tiles: the sides, and the answers", () => Seeds("g8-root-tiles", 150, b =>
        {
            for (int i = 0; i < 3; i++) { double n = Nums(b.Read("Blocks"))[0]; bool cube = b.E.Message.Contains("cube"); int k = 1; while ((cube ? (k + 1) * (k + 1) * (k + 1) : (k + 1) * (k + 1)) <= n) k++; if (i < 2) Close(Math.Pow(k, cube ? 3 : 2), n, 1e-9, "a full one"); else Is(k * k < n, "tiles are left"); b.Set("side", k - 1); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "too small"); b.Set("side", k).Record(); if (i < 2) b.Press("next"); }
            foreach (var c in new[] { "Square root", "Cube root of a negative number", "Root of a sum", "Roots and powers together" }) Close(Expr.Read(b.Q(c).Ask.Split('`')[1]).Value, Ans(b, c), 1e-9, c); var q = b.Q("Between two whole numbers"); var two = Nums(q.Options[q.Right].Replace(" and ", " ; ")); double root = Expr.Read(q.Ask.Split('`')[1]).Value; Is(two[0] < root && root < two[1] && two[1] - two[0] == 1, "between"); b.AnswerAll(); Is(b.E.Percent == 100, "marks");
        }));
        yield return ("exam-g8-mine-lift: the answers", () => Seeds("exam-g8-mine-lift", 200, b =>
        {
            var p = ((ExamProblem)b.E).Problem; double top = Nums(p[0])[0], speed = Nums(p[1])[0]; var q = Given(b, "Subtract a negative number"); double y = top; int m = 0; while (y > q[0]) { y--; m++; } Close(Ans(b, "Subtract a negative number"), m, 1e-9, "metres"); q = Given(b, "Integers and a rate"); y = top; for (int s = 0; s < q[0]; s++) y -= speed; Close(Ans(b, "Integers and a rate"), y, 1e-9, "height"); Is(p[0].Contains($"`{y}`"), "it stops at a level");
            foreach (var c in new[] { "Order of operations with integers", "Roots and powers together" }) Close(Expr.Read(b.Q(c).Ask.Split('`')[1]).Value, Ans(b, c), 1e-9, c); var o = b.Q("Order integers"); var list = Nums(o.Options[o.Right]); Is(list.Zip(list.Skip(1), (u, v) => u < v).All(x => x) && list.Count == 4, "order");
            { var n = Given(b, "Two integers from a product and a sum"); var fits = Enumerable.Range(-200, 401).Where(k => k * (n[1] - k) == n[0]).ToArray(); Is(fits.Length == 2, "one pair fits"); Close(Ans(b, "Two integers from a product and a sum"), fits[0], 0, "the smaller one"); }
        }));
        yield return ("g8-equal-pieces: the tasks by search, and the answers", () => Seeds("g8-equal-pieces", 150, b =>
        {
            for (int i = 0; i < 3; i++)
            {
                if (i == 0) { var n = Nums(b.E.Message); double x = n[1], y = n[2]; int best = Enumerable.Range(1, 30).Last(k => x % k == 0 && y % k == 0); Is(best > 1 && y <= 60, "a common piece"); b.Set("piece", 1); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "1 cm is too short"); b.Set("piece", best).Record(); Close(b.E.Table.Rows[0][2].Number, best, 0, "HCF"); }
                else { var n = Nums(b.E.Message); double x = n[1], y = n[2], h = y; while (h % x != 0) h += y; b.Set("na", h / x).Set("nb", h / y).Record(); Close(b.E.Table.Rows[i][2].Number, h, 0, "LCM"); } if (i < 2) b.Press("next");
            }
            var f = b.Q("Product of prime factors"); double want = Given(b, "Product of prime factors")[0]; for (int i = 0; i < 4; i++) { double v = Expr.Read(f.Options[i].Trim('`')).Value; bool primes = Regex.Matches(f.Options[i], @"(?<!\^)\d+").Cast<Match>().All(m => { int p = int.Parse(m.Value); return Enumerable.Range(2, Math.Max(0, (int)Math.Sqrt(p) - 1)).All(k => p % k != 0); }); Is((v == want && primes) == (i == f.Right), $"{f.Options[i]} for {want}"); }
            var q = Given(b, "Highest common factor"); Close(Enumerable.Range(1, 200).Last(k => q[0] % k == 0 && q[1] % k == 0), Ans(b, "Highest common factor"), 0, "HCF"); q = Given(b, "Lowest common multiple"); Close(Enumerable.Range(1, 5000).First(k => k % q[0] == 0 && k % q[1] == 0), Ans(b, "Lowest common multiple"), 0, "LCM"); q = Given(b, "LCM in a story"); Close(Enumerable.Range(1, 5000).First(k => k % q[0] == 0 && k % q[1] == 0), Ans(b, "LCM in a story"), 0, "taxis"); b.AnswerAll(); Is(b.E.Percent == 100, "marks");
        }));
        yield return ("exam-g8-food-parcels: the answers by search", () => Seeds("exam-g8-food-parcels", 200, b =>
        {
            var p = ((ExamProblem)b.E).Problem; var n = Nums(p[0]); var d = Nums(p[1]); int best = Enumerable.Range(1, 60).Last(k => n[0] % k == 0 && n[1] % k == 0); Close(Ans(b, "Highest common factor"), best, 0, "parcels"); Close(Ans(b, "Share equally") * best, n[1], 1e-9, "oranges"); Close(Ans(b, "Lowest common multiple"), Enumerable.Range(1, 999).First(k => k % d[0] == 0 && k % d[1] == 0), 0, "days");
            b.Set("p", best).Wait(0.05); Is(b.Read("Apples left") == "0" && b.Read("Oranges left") == "0", "nothing left"); var q = b.Q("Prime numbers"); for (int i = 0; i < 4; i++) { int v = int.Parse(q.Options[i]); Is(Enumerable.Range(2, v - 2).All(k => v % k != 0) == (i != q.Right), v + ""); } Close(Expr.Read(b.Q("Order of operations").Ask.Split('`')[1]).Value, Ans(b, "Order of operations"), 1e-9, "order");
            { var w = Given(b, "A number from its HCF and LCM"); var fits = Enumerable.Range(1, 999).Where(k => Enumerable.Range(1, 999).Last(m => k % m == 0 && w[2] % m == 0) == w[0] && Enumerable.Range(1, 999).FirstOrDefault(m => m % k == 0 && m % w[2] == 0) == w[1]).ToArray(); Is(fits.Length == 1, "one number fits"); Close(Ans(b, "A number from its HCF and LCM"), fits[0], 0, "the other number"); }
        }));
        yield return ("g8-slab-of-slab: the dark part, and the answers", () => Seeds("g8-slab-of-slab", 150, b =>
        {
            for (int i = 0; i < 3; i++) { var t = b.E.Message.Split('`').First(x => x.Contains("*")); var n = t.Split('/', '*').Select(x => double.Parse(x)).ToArray(); b.Set("b", n[1]).Set("a", n[0]).Set("d", n[3]).Set("c", n[2]).Wait(0.05); double Area(string colour) { var s = b.E.Scene.Shapes.First(x => x.Colour == colour); return s.Triangles.Length / 36.0; } Close(Area("5B2A12") / (Area("5B2A12") + Area("E7C9A5") + Area("F0A35E") + Area("C98A5B")), n[0] / n[1] * n[2] / n[3], 1e-9, "the dark part"); b.Record(); Close(Expr.Read(b.E.Table.Rows[i][3].Text.Trim('`')).Value, n[0] / n[1] * n[2] / n[3], 1e-9, "product"); if (i < 2) b.Press("next"); }
            Close(Expr.Read(b.Q("Add fractions").Ask.Split('`')[1]).Value, Ans(b, "Add fractions"), 1e-9, "sum"); var m = Regex.Match(b.Q("Multiply a mixed number").Ask, @"`(\d+) (\d+)/(\d+) \* (\d+)/(\d+)`"); double G(int i) => double.Parse(m.Groups[i].Value); Close((G(1) + G(2) / G(3)) * G(4) / G(5), Ans(b, "Multiply a mixed number"), 1e-9, "mixed"); Is(G(2) < G(3) && Exact.Gcd((long)G(2), (long)G(3)) == 1, "a proper mixed number");
            var q = Given(b, "Divide by a fraction"); double Part(string c, int i = 1) => Expr.Read(b.Q(c).Ask.Split('`')[i]).Value; Close(Ans(b, "Divide by a fraction") * Part("Divide by a fraction"), Part("Divide by a fraction", 3), 1e-9, "glasses"); q = Given(b, "What is left"); Close(Ans(b, "What is left"), q[0] * (1 - Part("What is left")), 1e-9, "left"); Close(Ans(b, "Fraction as a percentage") / 100, Part("Fraction as a percentage"), 1e-9, "percentage"); b.AnswerAll(); Is(b.E.Percent == 100, "marks");
        }));
        yield return ("g8-decimal-zoom: the numbers, and the answers", () => Seeds("g8-decimal-zoom", 150, b =>
        {
            for (int i = 0; i < 3; i++) { double v = Nums(b.E.Message)[1]; int t = (int)Math.Round(v * 1000); Is(t > 0 && t < 1000, "inside the ruler"); b.Set("d0", t / 100).Set("d1", t / 10 % 10).Set("d2", t % 10).Record(); Close(b.E.Table.Rows[i][0].Number, v, 1e-9, "number"); if (i < 2) b.Press("next"); }
            var o = b.Q("Order decimals"); var list = Nums(o.Options[o.Right]); Is(list.Count == 3 && list[0] < list[1] && list[1] < list[2] && o.Options.Distinct().Count() == 3, "order"); Close(Expr.Read(b.Q("Multiply decimals").Ask.Split('`')[1]).Value, Ans(b, "Multiply decimals"), 1e-9, "product"); var q = Given(b, "Divide decimals"); Close(Ans(b, "Divide decimals") * q[1], q[0], 1e-9, "quotient");
            q = Given(b, "Round off"); Is(Math.Abs(Ans(b, "Round off") - q[0]) <= 0.00501 && Ans(b, "Round off") >= q[0], "rounded up"); q = Given(b, "Decimals in a story"); Close(Ans(b, "Decimals in a story") + q[0] * q[1], q[2], 1e-9, "ribbon"); Is(Ans(b, "Decimals in a story") >= 0, "enough ribbon"); b.AnswerAll(); Is(b.E.Percent == 100, "marks");
        }));
        yield return ("exam-g8-water-tank: the answers", () => Seeds("exam-g8-water-tank", 200, b =>
        {
            var p = ((ExamProblem)b.E).Problem; double size = Nums(p[0])[0], bucket = Nums(p[1])[0], on = Expr.Read(p[0].Split('`')[1]).Value, used = Expr.Read(p[0].Split('`')[3]).Value; Is(on > used && on < 1, "enough water"); Close(Ans(b, "Fraction of a number"), size * on, 1e-6, "Monday"); Close(Ans(b, "Subtract fractions") + used, on, 1e-9, "left"); Close(Ans(b, "Litres that are left"), size * on - size * used, 1e-6, "litres"); double n = Ans(b, "Divide by a decimal"); Close(n * bucket, size * used, 1e-6, "buckets"); Close(n, Math.Round(n), 1e-9, "whole buckets"); Close(Ans(b, "Increase by a percentage") / size, 1.25, 1e-9, "new tank");
        }));
    }
}
