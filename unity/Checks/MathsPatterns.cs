// Tests of the Mathematics activities of the topic Patterns. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsPatterns()
    {
        yield return ("stadium-rows: every round can be solved from its task, by trying all the blocks", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("stadium-rows", seed); double V(string id) => ((LabSlider)b.E.Controls.First(c => c.Id == id)).Value;
                for (int round = 0; round < 3; round++)
                {
                    var t = NumbersList(b.E.Message); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, $"seed {seed}: round {round} is solved before the learner starts"); int found = 0, fa = 0, fd = 0, fn = 0;
                    for (int a = 1; a <= 10; a++) for (int d = 1; d <= 4; d++) for (int n = 1; n <= 10; n++)
                    {
                        var block = Enumerable.Range(0, n).Select(k => a + k * d).ToArray();
                        bool ok = round == 0 ? n == V("n") && block.Length >= t[3] && block[(int)t[1] - 1] == t[2] && block[(int)t[3] - 1] == t[4] : a == t[2] && d == t[3] && (round == 1 ? block.Last() == t[4] : block.Sum() == t[4]);
                        if (ok) { found++; fa = a; fd = d; fn = n; }
                    }
                    Is(found == 1, $"seed {seed} round {round}: {found} blocks fit '{string.Join(" ", t)}'");
                    if (round == 0) b.Set("a", fa).Set("d", fd); else b.Set("n", fn);
                    b.Wait(0.1).Record(); var row = b.E.Table.Rows[round]; Is(row[1].Number == fa && row[2].Number == fd && row[3].Number == fn && row[4].Number == fa + (fn - 1) * fd && row[5].Number == Enumerable.Range(0, fn).Sum(k => fa + k * fd), "the table");
                    if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("stadium-rows: the answers are right by counting seats row by row", () =>
        {
            for (int seed = 1; seed <= 250; seed++)
            {
                var b = new Bench("stadium-rows", seed); string at = $"seed {seed}: "; SlipsAreWrong(b.E, at); double Model(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                var g = NumbersList(b.Q("General term").Ask).Take(3).ToArray(); var tn = Expr.Read(b.Q("General term").Reply.Model.Split('=')[1]); for (int i = 1; i <= 3; i++) Close(tn.At(_ => i), g[i - 1], 1e-9, at + "T_n");
                var w = NumbersList(b.Q("Which term").Ask); double seats = w[0]; int row = 1; while (seats < w[3]) { seats += w[1] - w[0]; row++; } Is(seats == w[3] && Model("Which term") == row, at + "which row");
                var f = NumbersList(b.Q("First term from two terms").Ask); int fits = 0; for (int a = 1; a < 30; a++) for (int d = 1; d < 9; d++) if (a + (f[0] - 1) * d == f[1] && a + (f[2] - 1) * d == f[3]) { fits++; Is(Model("First term from two terms") == a, at + "row 1"); } Is(fits == 1, at + "one block has these two rows");
                var s = NumbersList(b.Q("Sum of a series").Ask); double sum = 0; for (int k = 0; k < s[0]; k++) sum += s[2] + k * (s[3] - s[2]) / (s[0] - 1); Is((s[3] - s[2]) % (s[0] - 1) == 0, at + "whole steps"); Is(Math.Abs(Model("Sum of a series") - sum) < 1e-6, at + "sum");
                var m = NumbersList(b.Q("Number of terms from the sum").Ask); double left = m[3], next = m[1]; int count = 0; while (left > 0) { left -= next; next += m[2]; count++; } Is(left == 0 && Model("Number of terms from the sum") == count, at + "number of rows");
            }
        });
        yield return ("stadium-rows: the scene has as many seats as the formula says, and the two blocks fill a rectangle", () =>
        {
            foreach (var (a, d, n) in new[] { (5, 1, 1), (3, 4, 7), (10, 4, 10), (1, 1, 10) })
            {
                var b = new Bench("stadium-rows"); b.E.Questions[0].Show(); b.Set("a", a).Set("d", d).Set("n", n).Wait(0.1); var block = b.E.Scene.Shapes.Take(4).ToArray(); const int faces = 2 * 5 * 2; int sum = Enumerable.Range(0, n).Sum(k => a + k * d);
                Is((block[0].Triangles.Length + block[1].Triangles.Length) / 3 == sum * faces && block[0].Triangles.Length / 3 == a * n * faces, "seats"); Is(!block[2].Visible, "one block");
                b.Press("turn").Wait(2); var used = new HashSet<(int, int)>(); int all = 2 * a + (n - 1) * d;
                foreach (var s in block) for (int i = 0; i < s.Points.Length; i += 3 * 40)            // each seat is two boxes with five faces of four corners. The middle of the first box says where it is.
                {
                    var mid = V3.Zero; for (int k = 0; k < 20; k++) mid += new V3(s.Points[i + k * 3], s.Points[i + k * 3 + 1], s.Points[i + k * 3 + 2]) * 0.05; mid = mid.Turned(s.Turn) + s.At;
                    double lean = Math.Atan(0.5), up = mid.Y * Math.Sin(lean) + mid.Z * Math.Cos(lean); int column = (int)Math.Floor(mid.X / 0.5), row = (int)Math.Round((up - 0.65) / Math.Sqrt(1.25)); Is(used.Add((column, row)), $"two seats in one place: {column}, {row}"); Is(column >= 0 && column < all && row >= 0 && row < n, $"a seat outside the rectangle: {column}, {row}");
                }
                Is(used.Count == all * n && used.Count == 2 * sum, $"{used.Count} seats fill {n} rows of {all}");
            }
        });
        yield return ("stadium-rows: the grips and the sliders move the same block", () =>
        {
            var b = new Bench("stadium-rows"); b.E.Questions[0].Show(); b.Set("a", 4).Set("d", 2).Set("n", 6).Wait(0.1); var s = b.E.Scene; double V(string id) => ((LabSlider)b.E.Controls.First(c => c.Id == id)).Value;
            void Drag(string id, V3 by) { var h = s.Handles.First(x => x.Id == id); var eye = h.At + new V3(0, 6, -20); s.Drag(id, eye, h.At + by - eye); b.Wait(0.1); }
            b.E.Questions[0].Prove(); b.Wait(0.1); double a = V("a"), n = V("n"), d = V("d"); if (a > 8) { b.Set("a", 5); b.Wait(0.1); a = 5; }
            Drag("gripA", new V3(1, 0, 0)); Is(V("a") == a + 2, $"one metre is two seats: {a} became {V("a")}"); b.Set("d", 2).Wait(0.1); Drag("gripD", new V3((n - 1) * 0.5, 0, 0)); Is(V("d") == 3, "one more seat in each row"); Drag("gripN", new V3(0, -1, -2)); Is(V("n") == n - 2, "two rows less");
        });
        yield return ("tile-pattern: the investigation can be done, and the answers follow from the tiles in the scene", () =>
        {
            var shapes = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("tile-pattern", seed); string at = $"seed {seed}: "; var counted = new List<int>(); SlipsAreWrong(b.E, at); double Model(string c) => Expr.Read(b.Q(c).Reply.Model.Split('=').Last()).Value;
                for (int n = 1; n <= 5; n++)
                {
                    if (n == 5) b.Set("guess", 44); if (n > 1) b.Press("next").Wait(1.4);
                    var tiles = TilesIn(b.E.Scene); counted.Add(tiles.Count); Is(tiles.Select(t => (Math.Round(t.X * 2), Math.Round(t.Z * 2))).Distinct().Count() == tiles.Count, at + "two tiles in one place");
                    foreach (var t in tiles) Is(tiles.Count == 1 || tiles.Any(u => Math.Abs(Math.Abs(u.X - t.X) + Math.Abs(u.Z - t.Z) - 1) < 1e-6), at + "every tile touches another one");
                    b.Record(); Is(b.E.Table.Rows[n - 1][1].Number == tiles.Count && (n == 1 || b.E.Table.Rows[n - 1][2].Number == counted[n - 1] - counted[n - 2]), at + "the table");
                }
                // Go on from the counted stages with equal second differences only.
                int second = counted[2] - 2 * counted[1] + counted[0]; for (int n = 3; n < 5; n++) Is(counted[n] - 2 * counted[n - 1] + counted[n - 2] == second, at + "second difference"); while (counted.Count < 80) counted.Add(2 * counted[counted.Count - 1] - counted[counted.Count - 2] + second);
                var rule = Expr.Read(b.Q("Conjecture: the general term").Reply.Model.Split('=')[1]); for (int n = 1; n <= 80; n++) Close(rule.At(_ => n), counted[n - 1], 1e-9, at + "T_n"); shapes.Add(b.Q("Conjecture: the general term").Reply.Model);
                var gaps = b.Q("First and second differences").Gaps.All.Select(g => (int)Expr.Read(g.Options[g.Right].Trim('`')).Value).ToArray(); Is(gaps.SequenceEqual(new[] { counted[1] - counted[0], counted[2] - counted[1], counted[3] - counted[2], second }), at + "differences");
                var parts = b.Q("Proof from the picture").Gaps.All; for (int n = 1; n < 9; n++) Close(parts.Take(3).Sum(g => Expr.Read(g.Options[g.Right].Trim('`')).At(_ => n)), counted[n - 1], 1e-9, at + "the parts together");
                int have = (int)NumbersList(b.Q("Which stage").Ask)[0]; Is(counted[(int)Model("Which stage") - 1] == have, at + "which stage");
                var step = NumbersList(b.Q("First differences are arithmetic").Ask); Is(Model("First differences are arithmetic") == counted[(int)step[1] - 1] - counted[(int)step[0] - 1], at + "new tiles");
                var store = Expr.Read(Notation.Split(b.Q("Smallest term").Ask)[3].Split('=')[1]); Is(Model("Smallest term") == Enumerable.Range(1, 60).Min(n => store.At(_ => n)), at + "smallest term");
                b.AnswerAll(); Is(b.E.Percent == 100, "100%"); int whole = counted[4]; b.Press("cut").Wait(2); Is(TilesIn(b.E.Scene).Count == whole && TilesIn(b.E.Scene).Select(t => (Math.Round(t.X * 4), Math.Round(t.Z * 4))).Distinct().Count() == whole, at + "cutting keeps every tile");
            }
            Is(shapes.Count == 7, "all the patterns are used: " + string.Join(", ", shapes));
        });
        yield return ("tile-pattern: a wrong conjecture still earns the marks for what follows from it", () =>
        {
            var b = new Bench("tile-pattern"); var q = b.Q("Conjecture: the general term"); q.Type("n^2 + 40n + 1"); q.Type("n^2 + 40n + 1"); Is(q.Closed && q.Got == 0, "wrong"); var next = b.Q("First differences are arithmetic"); double from = NumbersList(next.Ask)[0]; next.Type((2 * from + 41).ToString()); Is(next.Got == 2 && next.Codes[0] == "follow-through", next.Feedback);
        });
        yield return ("bouncing-ball-series: every round can be solved, and only the right answer is accepted", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("bouncing-ball-series", seed); string at = $"seed {seed}: "; var t = NumbersList(b.E.Message.Replace("`", "")); double h = t[1], r = t[2];
                void Refused() { int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, at + "recorded too early"); }
                Refused(); b.Press("drop").Wait(12); Refused(); b.Press("drop"); double y = h; for (int i = 1; i <= 3; i++) b.Set("hoop" + i, y *= r); Refused(); b.Press("drop").Wait(12).Record(); Close(b.E.Table.Rows[0][4].Number, h * r * r * r, 1e-6, at + "T3");
                b.Press("next").Wait(0.1); t = NumbersList(b.E.Message); double low = t[2], third = t[4]; var fit = Enumerable.Range(6, 17).Select(i => i * 0.05).Where(x => Math.Abs(low * x * x - third) < 1e-6).ToArray(); Is(fit.Length == 1, at + "one r"); Refused(); b.Press("drop").Wait(12); Refused(); b.Set("r", fit[0]).Press("drop").Wait(12).Record();
                b.Press("next").Wait(0.1); t = NumbersList(b.E.Message); double from = t[1], all = t[2]; double Path(double x) { double sum = from, up = from; for (int i = 0; i < 3000; i++) { up *= x; sum += 2 * up; if (sum > 1e6) break; } return sum; }
                fit = Enumerable.Range(6, 17).Select(i => i * 0.05).Where(x => Math.Abs(Path(x) - all) < 1e-6).ToArray(); Is(fit.Length == 1, $"{at}{fit.Length} values of r give a path of {all}"); Refused(); b.Set("r", 1).Wait(0.1); Refused(); b.Set("r", fit[0]).Wait(0.1).Record(); b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("bouncing-ball-series: the ball in the scene moves as the numbers say", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("bouncing-ball-series", seed); b.Press("drop"); var ball = b.E.Scene.Props.First(p => p.Model.Name == "PatternsBall"); double last = ball.At.Y, start = last - 0.22, moved = 0, high = 0, r = NumbersList(b.E.Controls.OfType<LabSlider>().First().Text)[0]; var tops = new List<double>(); bool up = false;
                for (int i = 0; i < 12000 && ball.At.X < 11.399; i++) { b.E.Step(0.002); double y = ball.At.Y; moved += Math.Abs(y - last); if (y > last) { up = true; high = y; } else if (up && y < last) { tops.Add(high - 0.22); up = false; } last = y; if (tops.Count == 4 && y < 0.24) break; }
                Is(tops.Count == 4, $"seed {seed}: {tops.Count} bounces are seen"); double want = start; foreach (double top in tops) { want *= r; Close(top, want, 0.01, "height of a bounce"); } Close(moved, start + 2 * tops.Sum(), 0.12, "the path of the ball"); Close(NumbersList(b.Read("Path so far"))[0], moved, 0.12, "the reading of the path");
            }
        });
        yield return ("bouncing-ball-series: the answers are right by adding and trying", () =>
        {
            for (int seed = 1; seed <= 250; seed++)
            {
                var b = new Bench("bouncing-ball-series", seed); string at = $"seed {seed}: "; SlipsAreWrong(b.E, at); double Model(string c) => Expr.Read(b.Q(c).Reply.Model).Value; double y;
                var g = NumbersList(b.Q("General term").Ask.Replace("`", "")); var tn = Expr.Read(b.Q("General term").Reply.Model.Split('=')[1]); y = g[0]; for (int n = 1; n < 7; n++) Close(tn.At(_ => n), y *= g[1], 1e-9, at + "T_n");
                var u = Expr.Read(Notation.Split(b.Q("First term under a value").Ask)[1].Split('=')[1]); int first = 1; while (u.At(_ => first) >= 0.5) first++; Is(Model("First term under a value") == first, at + "first bounce under 0,5 m");
                var c = b.Q("Convergent or not"); for (int i = 0; i < c.Options.Length; i++) { var t = c.Options[i].Trim('`').Replace(" + ...", "").Replace(" - ", " + -").Split(new[] { " + " }, StringSplitOptions.None).Select(x => Expr.Read(x.Replace("...", "0")).Value).Take(4).ToArray(); double q = t[1] / t[0]; Close(t[2] / t[1], q, 1e-9, at + "geometric"); Close(t[3] / t[2], q, 1e-9, at + "geometric"); double term = t[0], sum = 0, half = 0; for (int k = 0; k < 4000; k++) { sum += term; term *= q; if (k == 1999) half = sum; } Is(c.Rights.Contains(i) == (Math.Abs(sum - half) < 1e-6), at + c.Options[i]); }
                var x3 = Expr.Read(Notation.Split(b.Q("Values of x for convergence").Ask)[3].Split(new[] { " + " }, StringSplitOptions.None)[1]); var line = NumberLine.Read(b.Q("Values of x for convergence").Reply.Model); double k0 = NumbersList(Notation.Split(b.Q("Values of x for convergence").Ask)[3])[0]; for (double x = -3.01; x < 12; x += 0.07) Is(line.Has(x) == Math.Pow(Math.Abs(x3.At(_ => x) / k0), 100000) < 0.5, $"{at}x = {x}");
                var p = NumbersList(b.Q("The whole path").Ask.Replace("`", "")); double path = p[0]; y = p[0]; for (int k = 0; k < 500; k++) { y *= p[1]; path += y + y; } Close(Model("The whole path"), path, 1e-9, at + "whole path");
                string d = Notation.Split(b.Q("Recurring decimal").Ask)[1].Substring(2, 2); Close(Model("Recurring decimal"), double.Parse("0." + string.Concat(Enumerable.Repeat(d, 8)), System.Globalization.CultureInfo.InvariantCulture), 1e-14, at + "recurring decimal");
            }
        });
        yield return ("sigma-conveyor: every order can be packed, and the crates hold what the formula says", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("sigma-conveyor", seed); string at = $"seed {seed}: ";
                for (int round = 0; round < 3; round++)
                {
                    var want = NumbersList(Notation.Split(b.E.Message)[1]); int start = (int)((LabSlider)b.E.Controls.First(c => c.Id == "low")).Value; double step = want[1] - want[0], ratio = want[1] / want[0]; bool powers = want[2] - want[1] != step; int before = b.E.Table.Rows.Count;
                    b.Press("run").Wait(12); b.E.Record(); Is(b.E.Table.Rows.Count == before, at + "the starting program must not fit");
                    if (powers) b.Pick("kind", "`a * r^(k - 1)`").Set("a", want[0]).Set("r", ratio); else b.Set("p", step).Set("q", want[0] - step * start);
                    b.Set("top", start + want.Count - 1); b.E.Record(); Is(b.E.Table.Rows.Count == before, at + "the machine must run first"); b.Press("run").Wait(12).Record(); var row = b.E.Table.Rows[round]; Is(row[2].Number == want.Count && row[3].Number == want.Sum(), at + "the table");
                    var crates = b.E.Scene.Props.Where(x => x.Model.Name == "PatternsCrate" && x.Visible).ToArray(); Is(crates.Length == want.Count && crates.Zip(crates.Skip(1), (u, v) => v.At.X - u.At.X).All(x => x > 1.3), at + "the crates stand next to each other");
                    var shown = b.E.Scene.Signs.Where(x => x.Visible && Math.Abs(x.At.Y - 2.25) < 1e-9).OrderBy(x => x.At.X).Select(x => NumbersList(x.Text)[0]).ToArray(); Is(shown.SequenceEqual(want), at + "the numbers on the crates"); Close(SigmaSum(row[1].Text), want.Sum(), 1e-9, at + "the sigma notation in the table");
                    if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("sigma-conveyor: the answers are right by adding term by term", () =>
        {
            for (int seed = 1; seed <= 250; seed++)
            {
                var b = new Bench("sigma-conveyor", seed); string at = $"seed {seed}: "; SlipsAreWrong(b.E, at); double Model(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                Close(Model("Number of terms"), SigmaSum(b.Q("Number of terms").Ask, true), 1e-9, at + "number of terms"); foreach (var c in new[] { "Sum in sigma notation", "Geometric series in sigma notation" }) Close(Model(c), SigmaSum(b.Q(c).Ask), 1e-9, at + c);
                var w = b.Q("Write a series in sigma notation"); var t = NumbersList(Notation.Split(w.Ask)[1].Replace("+", ";")); double sum = 0, x = t[0]; int n = 0; while (x <= t[3]) { sum += x; x += t[1] - t[0]; n++; } Is(x - (t[1] - t[0]) == t[3], at + "the last term belongs to the series"); Close(SigmaSum(Notation.Split(w.Why).Last(y => y.Contains("sum"))), sum, 1e-9, at + "the series"); Is(w.Gaps.All[2].Options[w.Gaps.All[2].Right] == n.ToString() && w.Gaps.All[0].Options[w.Gaps.All[0].Right] == (t[1] - t[0]).ToString(), at + "gaps");
                Is(w.Why.Contains(w.Gaps.All[1].Options[w.Gaps.All[1].Right].Trim('`')), at + "the formula gap");
                var h = b.Q("The same series with another start"); var same = Notation.Split(h.Ask); Close(SigmaSum(same[3].Replace("T_k", "(" + h.Reply.Model.Split('=')[1] + ")")), SigmaSum(same[1]), 1e-9, at + "the same series"); Close(SigmaSum(same[3].Replace("T_k", "k^0")), SigmaSum(same[1], true), 1e-9, at + "as many terms");
                var u = b.Q("A term from the sum"); var su = Expr.Read(Notation.Split(u.Ask)[3].Split('=')[1]); int crate = (int)NumbersList(u.Ask.Split(new[] { "crate " }, StringSplitOptions.None)[1])[0]; var one = su.At(_ => 1); double grow = su.At(_ => 2) - 2 * one, crateSum = 0, term = one; for (int k = 1; k <= crate; k++) { crateSum += term; Close(crateSum, su.At(_ => k), 1e-9, at + "an arithmetic series with this sum"); if (k < crate) term += grow; } Close(Model("A term from the sum"), term, 1e-9, at + "a term from the sum"); if (seed <= 20) { u.Show(); b.Wait(9); Is(NumbersList(b.Read("Oranges"))[0] != su.At(_ => 4), at + "Show must not use the order of the question"); }
                var e = b.Q("Find the mistake"); double right = SigmaSum(e.Ask); var lines = e.Options.Select(o => NumbersList(o.Trim('`').Split('=').Last())[0]).ToArray(); var bounds = NumbersList(Notation.Split(e.Ask)[1].Replace("sum_(k=", "").Replace(")^(", " ; ")); Is(lines[4] != right && e.Right == 2 && lines[2] == bounds[1] - bounds[0] && lines[4] == lines[2] / 2 * (2 * lines[0] + (lines[2] - 1) * lines[1]), at + "only the third line is wrong");
            }
        });
        yield return ("geometric-strips: every round can be solved, and only with the equal pairs rolled up", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("geometric-strips", seed); string at = $"seed {seed}: ";
                for (int round = 0; round < 3; round++)
                {
                    void Refused(string why) { int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, $"{at}round {round}: recorded {why}"); }
                    string task = b.E.Message; int n = (int)((LabSlider)b.E.Controls.First(c => c.Id == "n")).Value;
                    if (round > 0)
                    {
                        // Hang one strip after another, until the task is satisfied.
                        var cm = System.Text.RegularExpressions.Regex.Matches(task, @"(\d+(,\d+)?) cm").Cast<System.Text.RegularExpressions.Match>().Select(m => Expr.Read(m.Groups[1].Value).Value).ToArray();
                        double a = cm[0], r = round == 1 ? 0.5 : 1.5, strip = a, sum = a, want = cm.Last(); Is(round == 2 || cm[1] == a, at + "the first strip is left"); int fit = 0;
                        for (int k = 1; k <= 6; k++) { if (Math.Abs((round == 1 ? strip * r : sum) - want) < 1e-6) { Is(fit == 0, at + "one answer"); fit = k; } strip *= r; sum += strip; }
                        Is(fit > 0 && fit != n, $"{at}round {round}: {fit} strips fit"); b.Set("slide", 1).Press("roll"); Refused("with too few strips"); Is(b.Read("All the strips of `S_n`") == "?", at + "the sum is hidden"); b.Set("n", fit).Set("slide", 0); n = fit;
                    }
                    Refused("before sliding"); b.Press("roll").Wait(0.1); Refused("without a pair"); b.Set("slide", 2).Press("roll"); Refused("after sliding too far"); b.Set("slide", 1); Refused("before rolling up"); b.Press("roll").Record();
                    Is(b.E.Table.Rows.Count == round + 1, $"{at}round {round}: {b.E.Message}"); var row = b.E.Table.Rows[round]; double term = row[1].Number, all = 0; for (int k = 0; k < n; k++) { all += term; term *= row[2].Number; } Close(row[4].Number, term, 1e-9, at + "ar^n"); Close(row[5].Number, all, 1e-9, at + "S_n");
                    if (round < 2) b.Press("next").Wait(0.1);
                }
                if (seed <= 40) b.AnswerAll(); Is(seed > 40 || b.E.Percent == 100, "100%");
            }
        });
        yield return ("geometric-strips: equal strips hang next to each other after one place, and two strips are left", () =>
        {
            var b = new Bench("geometric-strips");
            for (int round = 0; round < 3; round++)
            {
                for (int k = 2; k <= 6 && b.E.Table.Rows.Count == round; k++) { if (round > 0) b.Set("n", k); b.Set("slide", 1).Press("roll").E.Record(); }
                if (round < 2) b.Press("next");
            }
            var other = (LabChoice)b.E.Controls.First(x => x.Id == "other"); var shapes = b.E.Scene.Shapes.Take(3).ToArray();
            for (int set = 1; set < other.Options.Length; set++) foreach (int n in new[] { 2, 4, 6 })
            {
                b.Pick("other", other.Options[0]).Pick("other", other.Options[set]).Set("n", n).Wait(0.1); var first = NumbersList(other.Options[set].Replace("`", "")); double a = first[0], r = first[1] / a, scale = 5.9 / Math.Max(a, a * Math.Pow(r, n));
                var s = HungStrips(shapes, 0, 1); var y = HungStrips(shapes, 2, 2); Is(s.Count == n && y.Count == n, "strips in each row"); for (int k = 0; k < n; k++) { Close(s[k].length, a * Math.Pow(r, k) * scale, 1e-6, "strip of S"); Close(y[k].length, s[k].length * r, 1e-6, "strip of rS"); Close(y[k].x - s[k].x, 0.62, 1e-6, "start"); }
                b.Set("slide", 1).Wait(0.1); y = HungStrips(shapes, 2, 2); for (int k = 1; k < n; k++) { Close(y[k - 1].length, s[k].length, 1e-6, "partners are equal"); Close(y[k - 1].x - s[k].x, 0.62, 1e-6, "partners hang next to each other"); }
                b.Press("roll").Wait(2); s = HungStrips(shapes, 0, 1); y = HungStrips(shapes, 2, 2); Is(s.Count == 1 && y.Count == 1, $"{s.Count} and {y.Count} strips are left"); Close(s[0].length, a * scale, 1e-6, "a is left"); Close(y[0].length, a * Math.Pow(r, n) * scale, 1e-6, "ar^n is left"); Is(b.E.Scene.Signs.Count(x => x.Visible) == 4, "two numbers and two names");
                b.Press("roll").Wait(2); Is(HungStrips(shapes, 2, 2).Count == n, "down again"); if (r != 1) { b.Set("slide", 2).Press("roll").Wait(2); Is(HungStrips(shapes, 2, 2).Count == n, "unequal strips stay"); }
            }
        });
        yield return ("geometric-strips: the yellow row follows the grip, and clicks into place", () =>
        {
            var b = new Bench("geometric-strips"); b.Wait(0.1); var s = b.E.Scene; var h = s.Handles.First(x => x.Id == "grip"); var slide = (LabSlider)b.E.Controls.First(c => c.Id == "slide");
            void Drag(double by) { var eye = h.At + new V3(0, 3, -20); s.Drag("grip", eye, h.At + new V3(by, 0, 0) - eye); b.Wait(0.1); }
            double x = h.At.X; Drag(0.75); Close(slide.Value, 0.5, 1e-9, "half a place"); Close(h.At.X - x, 0.75, 1e-9, "the grip"); Drag(0.65); Close(slide.Value, 1, 1e-9, "in place"); Drag(-1.5); Is(slide.Value == 0, "back");
        });
        yield return ("geometric-strips: the answers are right by adding term by term", () =>
        {
            for (int seed = 1; seed <= 250; seed++)
            {
                var b = new Bench("geometric-strips", seed); string at = $"seed {seed}: "; SlipsAreWrong(b.E, at); double Model(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                double Add(double a, double r, int n) { double sum = 0; for (int k = 0; k < n; k++) { sum += a; a *= r; } return sum; }
                List<double> Terms(string c) => NumbersList(Notation.Split(b.Q(c).Ask).First(x => x.Contains("...")).Replace(" - ", " + -").Replace("+", ";"));
                var l = NumbersList(b.Q("The terms that are left").Ask.Replace("`", "")); Is(l[1] == 3, at + "r"); Close(Model("The terms that are left"), Add(3 * l[0], 3, (int)l[2]) - Add(l[0], 3, (int)l[2]), 1e-9, at + "left over");
                var t = Terms("Sum of a geometric series"); int n = (int)NumbersList(b.Q("Sum of a geometric series").Ask)[0]; double q = t[1] / t[0]; Is(q < -1 && t[2] == t[1] * q && t[3] == t[2] * q, at + "geometric"); Close(Model("Sum of a geometric series"), Add(t[0], q, n), 1e-9, at + "sum");
                var f = Terms("Number of terms from the sum"); double goal = NumbersList(b.Q("Number of terms from the sum").Ask.Split(new[] { "terms is" }, StringSplitOptions.None)[1])[0]; Is(f[2] / f[1] == f[1] / f[0], at + "geometric"); Close(Add(f[0], f[1] / f[0], (int)Model("Number of terms from the sum")), goal, 1e-9, at + "number of terms");
                var c = NumbersList(b.Q("A sum in a real situation").Ask); double roll = c[0] * 100, strip = c[2]; int cut = 0; while (strip <= roll) { roll -= strip; strip *= 1 + c[3] / 100; cut++; } Is(c[1] == 1 && Model("A sum in a real situation") == cut, $"{at}{cut} strips from the roll, and the answer is {Model("A sum in a real situation")}");
                // With n = 4 the right lines of the proof are true for numbers, and the lines with a mistake are not.
                if (seed > 20) continue; var proof = b.Q("Proof of the sum of a geometric series").Steps; double a1 = 1 + seed % 5, r1 = seed % 2 == 0 ? 2.5 : -0.5;
                double Side(string e) => Expr.Read(e.Replace("rS_n", "r*s").Replace("S_n (", "s*(").Replace("S_n", "s").Replace("ar", "a*r").Replace("a(", "a*(")).At(v => v.ToString() == "a" ? a1 : v.ToString() == "r" ? r1 : v.ToString() == "n" ? 4 : Add(a1, r1, 4));
                bool True(string line) { var sides = line.Trim('`').Replace("... + ar^(n - 1) + ar^n", "ar^3 + ar^4").Replace("... + ar^(n - 1)", "ar^3").Replace("... + ar^n", "ar^3 + ar^4").Split('='); return Math.Abs(Side(sides[0]) - Side(sides[1])) < 1e-9; }
                foreach (var x in proof.Lines) Is(True(x), at + x); foreach (var x in proof.Extra) Is(!True(x), at + x + " must be wrong");
            }
        });
    }

    /// <summary>The strips of cloth in some shapes, from left to right. Each one is a block with 24 corners that hangs down from y = 7; a rolled-up strip lies at the rail and is left out.</summary>
    static List<(double x, double length)> HungStrips(Shape[] shapes, int from, int to)
    {
        var all = new List<(double x, double length)>();
        for (int i = from; i <= to; i++) { var p = shapes[i].Points; for (int k = 0; k < p.Length; k += 72) { var xs = Enumerable.Range(0, 24).Select(j => p[k + j * 3]).ToArray(); var ys = Enumerable.Range(0, 24).Select(j => p[k + j * 3 + 1]).ToArray(); if (Math.Abs(ys.Max() - 7) < 1e-9) all.Add(((xs.Min() + xs.Max()) / 2, 7 - ys.Min())); } }
        return all.OrderBy(x => x.x).ToList();
    }

    /// <summary>Adds up the first sigma in a text term by term, or counts its terms.</summary>
    static double SigmaSum(string text, bool count = false)
    {
        var m = System.Text.RegularExpressions.Regex.Match(text, @"sum_\(k=(\d+)\)\^\((\d+)\) ([^`]+)"); var of = Expr.Read(m.Groups[3].Value); double sum = 0;
        for (int k = int.Parse(m.Groups[1].Value); k <= int.Parse(m.Groups[2].Value); k++) sum += count ? 1 : of.At(_ => k); return sum;
    }

    /// <summary>The middle of every tile that is shown, on the ground. A tile has nine faces of four corners, and its top comes first.</summary>
    static List<V3> TilesIn(Scene scene)
    {
        var all = new List<V3>(); foreach (var s in scene.Shapes) { if (!s.Visible || s.Points.Length % 108 != 0) continue; for (int i = 0; i < s.Points.Length; i += 108) { var mid = V3.Zero; for (int k = 0; k < 4; k++) mid += new V3(s.Points[i + k * 3], s.Points[i + k * 3 + 1], s.Points[i + k * 3 + 2]) * 0.25; all.Add(mid.Turned(s.Turn) + s.At); } }
        return all;
    }

    /// <summary>For many seeds: every slip is a wrong answer that can be read, and no slip is also right.</summary>
    static void SlipsAreWrong(Experiment e, string at)
    {
        foreach (var q in e.Questions)
        {
            if (q.Reply != null) { Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, $"{at}{q.Concept}: {q.Reply.Model}"); foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, $"{at}{q.Concept}: the slip {s.Code}, {s.Typed()}, for {q.Reply.Model}"); }
            Is(q.Options.Distinct().Count() == q.Options.Length, $"{at}{q.Concept}: two options are the same"); if (q.Gaps != null) foreach (var g in q.Gaps.All) Is(g.Options.Distinct().Count() == g.Options.Length, $"{at}{q.Concept}: {string.Join(", ", g.Options)}");
        }
    }
}
