// Tests of the Mathematics exam problems of the topic Probability. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsExamProbability()
    {
        yield return ("exam-probability-venn-sports: the answers agree with counting the bottles", () =>
        {
            int independent = 0, seeds = 200;
            for (int seed = 1; seed <= seeds; seed++)
            {
                var b = new Bench("exam-probability-venn-sports", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; int[] Whole(string t) => NumbersList(t).Select(v => (int)v).ToArray(); double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                int all = Whole(e.Problem[0])[0]; var one = Whole(e.Problem[1]); var two = Whole(e.Problem[2]);
                // Every number in the middle that leaves no part with less than nobody, and gives the right total.
                var fits = new List<int>(); for (int k = 0; k <= 60; k++) { int[] p = { one[0] - two[0] - two[1] + k, one[1] - two[0] - two[2] + k, one[2] - two[1] - two[2] + k, two[0] - k, two[1] - k, two[2] - k, k }; if (p.Min() >= 0 && p.Sum() + one[3] == all) fits.Add(k); }
                Is(fits.Count == 1 && fits[0] == A("Find x from the total"), $"{at}x is {string.Join(", ", fits)}"); int x = fits[0];
                var gaps = b.Q("Fill in a Venn diagram with x").Gaps; b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 19, at + "all the marks"); b.Set("x", x).Wait(3);
                // Now the members are the bottles. Measure from the rings in which rings each one stands.
                var rings = b.E.Scene.Shapes.Where(s => s.Tap == "").Select(s => { var p = Enumerable.Range(0, s.Points.Length / 3).Select(i => (x: s.Points[3 * i], z: s.Points[3 * i + 2])).ToArray(); return (u: (p.Min(q => q.x) + p.Max(q => q.x)) / 2, v: (p.Min(q => q.z) + p.Max(q => q.z)) / 2, r: (p.Max(q => q.x) - p.Min(q => q.x)) / 2 - 0.085); }).ToArray(); Is(rings.Length == 3, "three rings");
                var club = b.E.Scene.Props.Where(p => p.Visible).Select(p => rings.Select(c => Math.Sqrt(Math.Pow(p.At.X - c.u, 2) + Math.Pow(p.At.Z - c.v, 2)) < c.r).ToArray()).ToArray(); Is(club.Length == all, $"{at}{club.Length} bottles for {all} members");
                int N(Func<bool, bool, bool, bool> f) => club.Count(m => f(m[0], m[1], m[2])); double P(Func<bool, bool, bool, bool> f) => (double)N(f) / all;
                Is(N((s, c, r) => s) == one[0] && N((s, c, r) => c) == one[1] && N((s, c, r) => r) == one[2] && N((s, c, r) => s && c) == two[0] && N((s, c, r) => s && r) == two[1] && N((s, c, r) => c && r) == two[2] && N((s, c, r) => !s && !c && !r) == one[3], at + "the picture is not the problem");
                double At(string t) => Expr.Read(t.Trim('`')).At(_ => x); Close(At(b.Q("Two rings but not the third").Reply.Model), N((s, c, r) => s && c && !r), 1e-9, at + "1.1");
                Func<bool, bool, bool, bool>[] only = { (s, c, r) => s && !c && !r, (s, c, r) => c && !s && !r, (s, c, r) => r && !s && !c }; for (int i = 0; i < 3; i++) { Close(At(gaps.All[i].Options[gaps.All[i].Right]), N(only[i]), 1e-9, at + "only " + i); Is(gaps.All[i].Options.Distinct().Count() == 4, at + "options"); }
                Close(A("At least two of three"), P((s, c, r) => (s ? 1 : 0) + (c ? 1 : 0) + (r ? 1 : 0) >= 2), 1e-9, at + "at least two"); Close(A("One or the other, but not the third"), P((s, c, r) => (s || c) && !r), 1e-9, at + "or");
                Close(A("The product of two probabilities"), P((s, c, r) => s) * P((s, c, r) => r), 1e-9, at + "product"); var test = b.Q("Test for independent events"); bool free = Math.Abs(P((s, c, r) => s) * P((s, c, r) => r) - P((s, c, r) => s && r)) < 1e-9; if (free) independent++;
                Is(test.Options[test.Right].StartsWith(free ? "Yes" : "No") && test.Options[test.Right].Contains("!=") == !free, at + test.Options[test.Right]); if (!free) Is(Math.Abs(A("The product of two probabilities") - P((s, c, r) => s && r)) > 0.02, at + "too close to see");
                // New members who only run: the test for independence is true for one number of them.
                var k2 = Enumerable.Range(0, 200).Where(k => Math.Abs((double)one[0] / (all + k) * one[1] / (all + k) - (double)two[0] / (all + k)) < 1e-9).ToArray(); Is(k2.Length == 1 && k2[0] == A("Use independence to find a number"), at + "new members " + string.Join(", ", k2));
                foreach (var q in b.E.Questions.Where(q => q.Reply != null)) foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is != Judged.Right, $"{at}the slip {s.Code} is marked right");
            }
            Is(independent > seeds / 4 && independent < seeds * 3 / 4, $"{independent} of {seeds} are independent");
        });
        yield return ("exam-probability-venn-sports: the slider keeps the given numbers, and a wrong x is followed through", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-probability-venn-sports", seed); var e = (ExamProblem)b.E; var two = NumbersList(e.Problem[2]); int all = (int)NumbersList(e.Problem[0])[0]; var slider = (LabSlider)b.E.Controls.First(c => c.Id == "x"); string[] Signs() => b.E.Scene.Signs.Select(s => s.Text).ToArray();
                Is(!Signs().Any(t => t == b.Q("Two rings but not the third").Reply.Model), "the diagram gives an answer away"); Is(b.Read("Bottles in the picture") == "?", "the reading gives x away");
                // The parts in the ring for swimming always hold the same number of bottles.
                double first = NumbersList(e.Problem[1])[0]; for (double v = slider.Min; v <= slider.Max; v++) { b.Set("x", v).Wait(3); Is(b.E.Scene.Props.Count(p => p.Visible && Math.Pow(p.At.X + 2.35, 2) + Math.Pow(p.At.Z - 1.75, 2) < 16) == first, $"seed {seed}: {first} swam, but not with x = {v}"); var on = b.E.Scene.Props.Where(p => p.Visible).ToArray(); foreach (var p in on) foreach (var q in on) if (p != q) Is((p.At - q.At).Length > 0.34, $"seed {seed}: two bottles in one place"); }
                var s3 = b.Q("Find x from the total"); int right = int.Parse(s3.Reply.Model), mine = right - 1; s3.Type($"{mine}"); s3.Type($"{mine}"); var next = b.Q("At least two of three"); next.Type($"{two.Take(3).Sum() - 2 * mine}/{all}"); Is(next.Got == 2 && next.Codes[0] == "follow-through", $"seed {seed}: {next.Feedback}");
            }
        });
        yield return ("exam-probability-pin-codes: the answers agree with writing down every code", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-probability-pin-codes", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; var q3 = b.Q("Fill the places with rules first"); var q7 = b.Q("Two cases for one code");
                int L = (int)NumbersList(e.Problem[1])[0]; char end = e.Problem[1].Split(new[] { "A to " }, StringSplitOptions.None)[1][0]; Is(end - 'A' + 1 == L, at + "the letters"); int more = (int)NumbersList(b.Q("Percentage increase of a count").Ask).First(v => v > 1.7); int one = (int)NumbersList(b.Q("Exactly one of a digit").Ask).Last();
                int Letters(int n, bool strict) => Enumerable.Range(0, n).Count(k => !strict || !"AEI".Contains((char)('A' + k)));
                foreach (char v in "AEI") Is(q3.Ask.Split('(')[1].Split(')')[0].Contains(v) == (v - 'A' < L), at + "the vowels in the question");
                string first = q3.Ask.Split(new[] { "The first digit may not be " }, StringSplitOptions.None)[1].Split('.')[0]; var ban = first.Split(new[] { " or " }, StringSplitOptions.None).Select(int.Parse).ToArray(); int last = q3.Ask.Contains("must be odd") ? 1 : 0;
                string clue = q7.Ask.Split(new[] { "third digit is " }, StringSplitOptions.None)[1]; int third = clue[0] - '0', end7 = clue.Contains("last digit is odd") ? 1 : 0; int over = int.Parse(new string(q7.Ask.Split(new[] { "greater than " }, StringSplitOptions.None)[1].TakeWhile(c => c != '.').Where(char.IsDigit).ToArray()));
                int free = 0, strict = 0, single = 0, fits = 0;
                for (int n = 0; n < 10000; n++)
                {
                    int d1 = n / 1000, d2 = n / 100 % 10, d3 = n / 10 % 10, d4 = n % 10; bool differ = d1 != d2 && d1 != d3 && d1 != d4 && d2 != d3 && d2 != d4 && d3 != d4;
                    if (differ) { free++; if (!ban.Contains(d1) && d4 % 2 == last) strict++; if (n > over && d3 == third && d4 % 2 == end7) fits++; }
                    if ((d1 == one ? 1 : 0) + (d2 == one ? 1 : 0) + (d3 == one ? 1 : 0) + (d4 == one ? 1 : 0) == 1) single++;
                }
                double s = strict * Letters(L, true); Close(A("Count codes with repeats"), L * 10000, 0, at + "1.1"); Close(A("Count codes without repeats"), L * free, 0, at + "1.2"); Close(A("Fill the places with rules first"), s, 0, at + "1.3"); Close(A("Probability from two counts"), s / (L * free), 1e-12, at + "1.4"); Close(A("Exactly one of a digit"), L * single, 0, at + "1.5");
                double grown = strict * Letters(more, true); Is(grown > s, at + "more letters"); Close(A("Percentage increase of a count"), (grown / s - 1) * 100, 1e-9, at + "1.6"); Close(A("Two cases for one code"), 1.0 / fits, 1e-12, at + "1.7");
                foreach (var q in b.E.Questions) foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is != Judged.Right, $"{at}the slip {slip.Code} of {q.Number} is marked right");
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 20, at + $"{b.E.Got} of {b.E.Total}");
            }
        });
        yield return ("exam-probability-pin-codes: the keys that stand out are the choices, and wrong counts are followed through", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-probability-pin-codes", seed); var s = b.E.Scene; string at = $"seed {seed}: "; int L = (int)NumbersList(((ExamProblem)b.E).Problem[1])[0];
                int Out(int row) { b.Wait(2); return s.Props.Count(p => p.Visible && p.Tap.StartsWith("key" + row) && p.At.Z < 0.3); }
                bool Counts() => s.Signs.Any(t => t.Visible && t.Text == "?"); Is(Counts(), at + "the counts are given away");
                b.Press("key13").Press("key23"); Is(b.Read("Code") == "– 3 3 – –" && Out(3) == 10, at + b.Read("Code"));
                // Without repeats: fill the rows from the top, and multiply the keys that stand out.
                b.Pick("rule", "No digit twice"); double product = Out(0); b.Press("key01"); foreach (int r in new[] { 1, 2, 3, 4 }) { product *= Out(r); b.Press($"key{r}{(r * 3 + seed) % 10}"); } Close(product, Expr.Read(b.Q("Count codes without repeats").Reply.Model).Value, 0, at + "no repeats");
                b.Press($"key1{(6 + seed) % 10}"); Is(b.E.Message.Contains("already"), at + b.E.Message);
                // The scene that proves 1.3: the last digit is chosen, and the other rows are filled from the top.
                var q = b.Q("Fill the places with rules first"); q.Type("77"); q.Type("77"); Is(q.Closed && q.Got == 0, "77 is wrong"); q.Prove(); product = Out(0); int had = Enumerable.Range(0, 10).First(k => b.Read("Code").EndsWith($"{k}")); b.Press($"key4{had}"); product *= Out(4); b.Press($"key4{had}");
                foreach (int r in new[] { 1, 2, 3 }) { product *= Out(r); int k = Enumerable.Range(0, 10).First(i => s.Props.Any(p => p.Tap == $"key{r}{i}" && p.At.Z < 0.1)); b.Press($"key{r}{k}"); } Close(product, Expr.Read(q.Reply.Model).Value, 0, at + "the rules of 1.3");
                var next = b.Q("Probability from two counts"); next.Type($"77/{L * 5040}"); Is(next.Got == 2 && next.Codes[0] == "follow-through", at + next.Feedback);
            }
        });
        yield return ("exam-probability-table: the answers agree with counting the crates in the cells", () =>
        {
            int independent = 0, seeds = 200;
            for (int seed = 1; seed <= seeds; seed++)
            {
                var b = new Bench("exam-probability-table", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double[] In(int day) => NumbersList(e.Problem[day]).ToArray(); double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                // Monday: one number of oranges for export fits the probability. Then try every total for export.
                var mon = In(1); double n = mon[0], o = mon[1]; int a = Enumerable.Range(0, 200).Single(k => Math.Abs(k / n - mon[2]) < 1e-9); int c = Enumerable.Range(a, (int)(n - o) + 1).Single(k => Math.Abs(a / n - k / n * o / n) < 1e-9);
                Close(A("A number from a probability"), a, 0, at + "a"); Close(A("Find a total from independence"), c, 0, at + "c");
                // Tuesday: try every number of oranges for export.
                var tue = In(2); double n2 = tue[0], o2 = tue[1], e2 = tue[2]; int both = Enumerable.Range(0, 200).Single(k => n2 - (o2 + e2 - k) == tue[3]); Close(A("Find a cell from the totals"), both, 0, at + "both"); Close(A("The product of two probabilities"), e2 / n2 * o2 / n2, 1e-9, at + "product");
                bool free = Math.Abs(both / n2 - e2 / n2 * o2 / n2) < 1e-9; if (free) independent++; var test = b.Q("Test for independent events"); Is(test.Options[test.Right].StartsWith(free ? "Yes" : "No") && test.Options[test.Right].Contains("!=") == !free, at + test.Options[test.Right]);
                // Wednesday: try every x. The shares of oranges in the two rows are equal for only one.
                var wed = In(3); double more = Expr.Read(e.Problem[3].Split('`').First(t => t.StartsWith("x + "))).At(_ => 0); int x = Enumerable.Range(1, 300).Single(k => Math.Abs(k / (k + wed[0]) - wed[1] / (wed[1] + k + more)) < 1e-9); Close(A("An equation from independence"), x, 0, at + "x");
                foreach (var q in b.E.Questions.Where(q => q.Reply != null)) foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is != Judged.Right, $"{at}the slip {s.Code} of {q.Number} is marked right");
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 21, $"{at}{b.E.Got} of {b.E.Total}");
                // Count the crates that stand in the scene, as the learner can.
                int Boxes(double u, double w) => b.E.Scene.Shapes.Where(s => s.Tap.StartsWith("cell") && s.Points.Length > 24 && s.Alpha == 1 && Math.Abs(s.Points[0] - u) < 2 && Math.Abs(s.Points[2] - w) < 2).Sum(s => s.Points.Length / 72) / 2; int[] All() => new[] { Boxes(-2.75, 1.9), Boxes(1.05, 1.9), Boxes(-2.75, -2.3), Boxes(1.05, -2.3) };
                b.Pick("day", "Tuesday"); b.Pick("day", "Monday").Set("c", c).Wait(0.1); var k1 = All(); Is(k1.Sum() == n && k1[0] + k1[2] == o && k1[0] + k1[1] == c && k1[0] == a, at + "Monday's crates " + string.Join(" ", k1)); Close(A("Probability of one cell"), k1[3] / n, 1e-9, at + "lemons for shops"); Close(A("One event or the other"), (k1[0] + k1[1] + k1[2]) / n, 1e-9, at + "or");
                b.Pick("day", "Tuesday").Wait(0.1); var k2 = All(); Is(k2.Sum() == n2 && k2[0] + k2[2] == o2 && k2[0] + k2[1] == e2 && k2[3] == tue[3], at + "Tuesday's crates " + string.Join(" ", k2));
                b.Pick("day", "Wednesday").Set("x", x).Wait(0.1); var k3 = All(); Is(k3[0] == x && k3[1] == wed[0] && k3[2] == wed[1] && k3[3] == x + more, at + "Wednesday's crates " + string.Join(" ", k3)); var share = NumbersList(b.Read("Share of oranges")); Is(share[0] == share[1], at + "the shares");
            }
            Is(independent > seeds / 4 && independent < seeds * 3 / 4, $"{independent} of {seeds} are independent");
        });
        yield return ("exam-probability-table: a crate chosen only from the lemons is counted in the lemons column, and each slip is wrong", () =>
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var b = new Bench("exam-probability-table", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var tue = NumbersList(e.Problem[2]); double n = tue[0], oranges = tue[1], shops = tue[3];
                var q = b.Q("A probability inside one group"); Close(Expr.Read(q.Reply.Model).Value, shops / (n - oranges), 1e-9, at + "shops out of lemons");
                foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is != Judged.Right, at + slip.Code + " is wrong");
                Bench.Answer(q); Is(q.Got == q.Marks, at + "full marks"); q.Prove(); b.Wait(0.1);
            }
        });
        yield return ("exam-probability-table: the table hides the answers, and wrong numbers are followed through", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-probability-table", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var mon = NumbersList(e.Problem[1]); double n = mon[0], o = mon[1]; string[] Signs() { b.Wait(0.1); return b.E.Scene.Signs.Where(s => s.Visible).Select(s => s.Text).ToArray(); }
                Is(new[] { "a", "b", "c", "d", "e", "f", "g" }.All(l => Signs().Contains($"`{l}`")), at + string.Join(" ", Signs())); Is(b.Read("Share of oranges") == "?", at + "the shares are given away");
                foreach (string d in new[] { "Tuesday", "Wednesday" }) { b.Pick("day", d); Is(Signs().Count(t => t == "?") == 5, at + d + " " + string.Join(" ", Signs())); }
                // The slider for c moves lemons only: every total that is given stays the same.
                b.Pick("day", "Monday"); var q1 = b.Q("A number from a probability"); int a = int.Parse(q1.Reply.Model), mine = a + (int)(o / Exact.Gcd((long)n, (long)o)) ; if (mine >= o) mine = a - (int)(o / Exact.Gcd((long)n, (long)o));
                if (mine <= 0) continue; q1.Type($"{mine}"); q1.Type($"{mine}"); double c = mine * n / o; var q2 = b.Q("Find a total from independence"); q2.Type($"{c}"); Is(q2.Got == 3 && q2.Codes[0] == "follow-through", at + q2.Feedback);
                double left = n - o - (c - mine); if (left < 0) continue; var q3 = b.Q("Probability of one cell"); q3.Type($"{left}/{n}"); Is(q3.Got == 3 && q3.Codes[0] == "follow-through", at + q3.Feedback); var q4 = b.Q("One event or the other"); q4.Type($"{n - left}/{n}"); Is(q4.Got == 2 && q4.Codes[0] == "follow-through", at + q4.Feedback);
            }
        });
        yield return ("exam-probability-bag-tree: the answers agree with taking every pair of beads", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-probability-bag-tree", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                var bagA = NumbersList(e.Problem[1]); int red = (int)bagA[0], blue = (int)bagA[1], red2 = (int)NumbersList(e.Problem[2])[0]; double both = Expr.Read(e.Problem[2].Split('`').Last(t => t.Any(char.IsDigit))).Value;
                // The part of all the pairs of beads for which it is true. Beads with a number below r are red.
                double P(int r, int n, bool back, Func<bool, bool, bool> f) { int yes = 0, all = 0; for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) if (back || i != j) { all++; if (f(i < r, j < r)) yes++; } return (double)yes / all; }
                int nA = red + blue, x = Enumerable.Range(1, 100).Single(k => Math.Abs(P(red2, red2 + k, false, (i, j) => i && j) - both) < 1e-9);
                Close(A("One of each, without putting back"), P(red, nA, false, (i, j) => i != j), 1e-9, at + "1.2"); Close(A("At least one, with putting back"), P(red, nA, true, (i, j) => !i || !j), 1e-9, at + "1.3"); Close(A("Find the unknown number of beads"), x, 0, at + "x"); Close(A("First blue, then red"), P(red2, red2 + x, false, (i, j) => !i && j), 1e-9, at + "1.5.3");
                var inX = Expr.Read(b.Q("A probability in terms of x").Reply.Model); foreach (int k in new[] { 1, 4, 9, 13 }) Close(inX.At(_ => k), P(red2, red2 + k, false, (i, j) => i && j), 1e-9, at + "1.5.1");
                var g = b.Q("Complete a tree diagram").Gaps.All; for (int f = 0; f < 3; f++)
                {
                    int fork = f; double Next(bool want) => fork == 0 ? P(red, nA, false, (i, j) => i == want) : P(red, nA, false, (i, j) => i == (fork == 1) && j == want) / P(red, nA, false, (i, j) => i == (fork == 1));
                    var pair = g[f].Options[g[f].Right].Split('`'); Close(Expr.Read(pair[1]).Value, Next(true), 1e-9, at + "red at fork " + f); Close(Expr.Read(pair[3]).Value, Next(false), 1e-9, at + "blue at fork " + f); Is(g[f].Options.Distinct().Count() == 4, at + "options");
                }
                foreach (var q in b.E.Questions.Where(q => q.Reply != null)) foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is != Judged.Right, $"{at}the slip {s.Code} of {q.Number} is marked right");
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 18, $"{at}{b.E.Got} of {b.E.Total}");
                // The beads that lie in the three trays give the same numbers as the labels on the branches.
                void Trays(string say)
                {
                    b.Wait(0.1); var labels = b.E.Scene.Signs.Where(s => s.Visible && s.Text.Contains("/") && s.At.X < 4).ToArray(); Is(labels.Length == 6, at + say + labels.Length + " branches");
                    foreach (var (u, w) in new[] { (-5.6, 0.0), (0.0, 2.9), (0.0, -2.9) })
                    {
                        var here = b.E.Scene.Props.Where(p => p.Visible && p.Model.Name == "ProbabilityExamBead" && p.Scale == 1 && Math.Abs(p.At.X - u) < 1.2 && Math.Abs(p.At.Z - w) < 1.1).ToArray(); int r = here.Count(p => p["Bead"].Colour == "DC2626");
                        var two = labels.Where(l => l.At.X > u && l.At.X < u + 5 && (w == 0 || Math.Sign(l.At.Z) == Math.Sign(w)) && (w != 0 || l.At.X < 0)).OrderByDescending(l => l.At.Z).Select(l => l.Text.Trim('`')).ToArray(); Is(two.Length == 2 && two[0] == $"{r}/{here.Length}" && two[1] == $"{here.Length - r}/{here.Length}", $"{at}{say}{string.Join(" ", two)} but {r} of {here.Length} beads are red");
                    }
                    double sum = b.E.Scene.Signs.Where(s => s.Visible && s.Text.Contains("/") && s.At.X > 4).Sum(s => Expr.Read(s.Text.Trim('`')).Value); Close(sum, 1, 1e-9, at + say + "the four ends");
                }
                b.Pick("bag", "Bag B").Pick("bag", "Bag A"); foreach (string r in new[] { "Goes back", "Stays out" }) { b.Pick("rule", r); Trays(r + ": "); } b.Pick("bag", "Bag B").Set("x", x == 5 ? 4 : 5); Trays("a guess: "); b.Set("x", x); Trays("bag B: ");
            }
        });
        yield return ("exam-probability-bag-tree: the tree hides the answers, and a wrong x is followed through", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-probability-bag-tree", seed); string at = $"seed {seed}: "; int Hidden() { b.Wait(0.1); return b.E.Scene.Signs.Count(s => s.Visible && s.Text == "?"); }
                Is(Hidden() == 6, at + "bag A gives the branches away"); b.Pick("bag", "Bag B"); Is(Hidden() == 6, at + "bag B gives the branches away"); b.Q("A probability in terms of x").Type(b.Q("A probability in terms of x").Reply.Model); Is(Hidden() == 0 && b.E.Scene.Signs.Count(s => s.Visible && s.Text.Contains("x")) == 7, at + "the branches in terms of x");
                var six = b.E.Scene.Signs.Where(s => s.Visible && s.Text.Contains("/")).Select(s => Expr.Read(s.Text.Trim('`')).At(_ => 5)).ToArray(); for (int i = 0; i < 6; i += 2) Close(six[i] + six[i + 1], 1, 1e-9, at + "the branches of fork " + i / 2);
                int k = (int)NumbersList(((ExamProblem)b.E).Problem[2])[0]; var q = b.Q("Find the unknown number of beads"); int mine = int.Parse(q.Reply.Model) + 1; q.Type($"{mine}"); q.Type($"{mine}"); var next = b.Q("First blue, then red"); next.Type($"{mine}/{mine + k} * {k}/{mine + k - 1}"); Is(next.Got == 2, at + next.Feedback);
            }
        });
        yield return ("exam-probability-events: the answers agree with a search through the numbers, and with counting the photos", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-probability-events", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; double[] In(string t) => NumbersList(t.Substring(t.IndexOf("`P(") >= 0 ? t.IndexOf("`P(") : 0)).ToArray();
                // Camera 1 and 2: try every number of nights for the second event, and build all the nights.
                var one = In(e.Problem[1]); var two = In(e.Problem[2]); var z = Enumerable.Range(0, 101).Where(k => Math.Abs(one[0] * 100 + k - one[1] * 100) < 1e-6).ToArray(); Is(z.Length == 1 && z[0] >= 21, at + "zebras"); Close(A("P(B) for mutually exclusive events"), z[0] / 100.0, 1e-9, at + "P(Z)");
                (double or, double orNot, double notBoth) Count(int h) { int a = 0, c = 0, d = 0, el = (int)Math.Round(two[0] * 10); for (int i = 0; i < 100; i++) { bool E = i / 10 < el, H = i % 10 < h; if (E || H) a++; if (E || !H) c++; if (!E || !H) d++; } return (a / 100.0, c / 100.0, d / 100.0); }
                var hs = Enumerable.Range(0, 11).Where(k => Math.Abs(Count(k).or - two[1]) < 1e-9).ToArray(); Is(hs.Length == 1, at + "hyenas"); Close(A("P(B) for independent events"), hs[0] / 10.0, 1e-9, at + "P(H)"); Close(A("P(A or not B)"), Count(hs[0]).orNot, 1e-9, at + "or not"); Close(A("P(not A or not B)"), Count(hs[0]).notBoth, 1e-9, at + "not or not");
                // Camera 3: go through every number of nights with only rhinos and with only kudus, and test the two last clues.
                string p3 = e.Problem[3].Replace("/", " of "); var c3 = NumbersList(p3.Substring(p3.IndexOf("Camera 3") + 8)).ToArray(); int n = (int)c3[0], t = (int)c3[1], G = (int)c3[3], gk = (int)c3[4], s = (int)c3[5], v = (int)c3[6]; Is(c3[2] == n, at + p3); int times = (int)NumbersList(e.Problem[4].Substring(e.Problem[4].IndexOf('=')))[0]; int onlyG = G - gk - s; var fits = new List<(int r, int k)>();
                for (int r = 0; r <= n; r++) for (int k = 0; k <= n; k++) { int none = n - G - v - r - k; if (none < 1) continue; int R = r + v + s + t; if ((s + t) * n == R * G && k + none == times * none) fits.Add((r, k)); }
                Is(fits.Count == 1 && onlyG >= 1 && fits[0].r >= 1 && fits[0].k >= 1, $"{at}{fits.Count} answers"); Close(A("Use independence to find a number"), fits[0].r + v + s + t, 0, at + "rhinos"); Close(A("Only the third event"), fits[0].k, 0, at + "kudus");
                var gaps = b.Q("Fill in a Venn diagram with three events").Gaps; int[] want = { gk - t, onlyG, fits[0].r }; for (int i = 0; i < 3; i++) { var g = gaps.All[i]; Is(g.Options[g.Right] == $"`{want[i]}`" && g.Options.Distinct().Count() == 4, at + "gap " + i); }
                foreach (var q in b.E.Questions.Where(q => q.Reply != null)) foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is != Judged.Right, $"{at}the slip {slip.Code} is marked right");
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 20, at + "all the marks");
                // Now the photos themselves, with the right values on the sliders.
                int Photos(Func<bool, bool, bool, bool> f) => b.E.Scene.Props.Count(p => { if (!p.Visible) return false; string back = p["Photo"].Colour; return f(p["One"].Colour != back, p["Two"].Colour != back, p["Three"].Colour != back); });
                b.Pick("camera", "1").Set("z", z[0]).Wait(0.1); Is(Photos((x, y, w) => x && y) == 0 && Photos((x, y, w) => x || y) == Math.Round(one[1] * 100) && Photos((x, y, w) => x) == Math.Round(one[0] * 100), at + "the photos of camera 1");
                b.Pick("camera", "2").Set("h", hs[0] / 10.0).Wait(0.1); Close(Photos((x, y, w) => x || !y) / 100.0, A("P(A or not B)"), 1e-9, at + "photos: or not"); Close(Photos((x, y, w) => !x || !y) / 100.0, A("P(not A or not B)"), 1e-9, at + "photos: not or not");
                b.Pick("camera", "3").Set("k", fits[0].k).Wait(0.1); Is(Photos((x, y, w) => true) == n && Photos((x, y, w) => x && y && w) == t && Photos((x, y, w) => y) == G && Photos((x, y, w) => x && y && !w) == s && Photos((x, y, w) => y && w) == gk && Photos((x, y, w) => x && w && !y) == v, at + "the photos of camera 3");
                Is(Photos((x, y, w) => x) == A("Use independence to find a number") && Photos((x, y, w) => !x && !y && w) == fits[0].k && Photos((x, y, w) => !x && !y) == times * Photos((x, y, w) => !x && !y && !w), at + "rhinos and kudus in the photos");
            }
        });
        yield return ("exam-probability-events: nothing is given away, and wrong answers are followed through", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("exam-probability-events", seed); string at = $"seed {seed}: "; int Paws(string part) => b.E.Scene.Props.Count(p => p.Visible && p[part].Colour != p["Photo"].Colour); double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                b.Wait(0.1); Is(Paws("Two") != 100 * A("P(B) for mutually exclusive events"), at + "zebras"); b.Pick("camera", "2").Wait(0.1); Is(Paws("Two") != 100 * A("P(B) for independent events"), at + "hyenas"); b.Pick("camera", "3").Wait(0.1); Is(Paws("One") != A("Use independence to find a number") && Paws("Three") == 0, at + "rhinos and kudus");
                Is(!b.E.Scene.Signs.Any(s => s.Visible && (s.Text == "`K`: kudus" || s.Text.Length > 0 && s.Text.All(char.IsDigit))), at + "a number is given away");
                double pe = NumbersList(((ExamProblem)b.E).Problem[2].Split(new[] { "`P(E)" }, StringSplitOptions.None)[1])[0]; var h = b.Q("P(B) for independent events"); h.Type("0.45"); h.Type("0.45"); var next = b.Q("P(A or not B)"); next.Type(Exact.Num(1 - (1 - pe) * 0.45, 6)); Is(next.Got == 2, at + next.Feedback); next = b.Q("P(not A or not B)"); next.Type(Exact.Num(1 - pe * 0.45, 6)); Is(next.Got == 2, at + next.Feedback);
                var r = b.Q("Use independence to find a number"); int times = (int)NumbersList(((ExamProblem)b.E).Problem[4].Split('=')[1])[0], more = times, k = (int)A("Only the third event"); int mine = (int)A("Use independence to find a number") - more; r.Type($"{mine}"); r.Type($"{mine}"); Bench.Answer(b.Q("Fill in a Venn diagram with three events")); b.Wait(0.1); Is(Paws("Three") > 0, at + "no kudus yet"); var last = b.Q("Only the third event"); last.Type($"{k + times - 1}"); Is(last.Got == 3, at + last.Feedback);
            }
        });
        yield return ("exam-probability-rain-traffic: the answers agree with counting mornings, people and tickets", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-probability-rain-traffic", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double A(string c) => Expr.Read(b.Q(c).Reply.Model.Replace("R", "").Replace("\u00a0", "")).Value;
                // 400 mornings in blocks: 20 rows for the weather, and 20 places in each row.
                var one = NumbersList(e.Problem[0]); int wet = (int)one[0] / 5, w = (int)one[1] / 5, d = (int)one[2] / 5, good = 0, both = 0; for (int row = 0; row < 20; row++) for (int k = 0; k < 20; k++) { bool rain = row < wet, late = k < (rain ? w : d); if (!late) good++; if (rain && late) both++; }
                Close(A("P(not) over two routes of a tree"), good / 400.0, 1e-9, at + "not late"); var gaps = b.Q("A tree diagram from percentages").Gaps; double[] first = { wet / 20.0, w / 20.0, d / 20.0 };
                for (int i = 0; i < 3; i++) { var g = gaps.All[i]; Is(g.Options.Distinct().Count() == 4, at + "options " + i); for (int k = 0; k < 4; k++) { var n = NumbersList(g.Options[k].Replace("0.", "0,")); Is((Math.Abs(n[0] - first[i]) < 1e-9 && Math.Abs(n[1] - 1 + first[i]) < 1e-9) == (k == g.Right), $"{at}gap {i}: {g.Options[k]}"); } }
                // Tea: try every number of cups on a dry morning, and sell the drinks of 20 mornings.
                var two = NumbersList(e.Problem[1]); int people = (int)two[0], often = e.Problem[1].Contains(" twice ") ? 2 : e.Problem[1].Contains("three times") ? 3 : 4; var fits = Enumerable.Range(1, people).Where(c => often * c <= people && Math.Abs(wet * often * c + (20 - wet) * c - two[1] * 20 * people) < 1e-6).ToArray(); Is(fits.Length == 1 && fits[0] == A("An unknown x on the branches"), $"{at}cups: {string.Join(", ", fits)}");
                // Traffic lights: 1 000 journeys, one for each number from 000 to 999. A digit below the limit is a red light.
                double q = NumbersList(e.Problem[2])[0]; int stop = (int)Math.Round(q * 10); Close(A("At least two out of three"), Enumerable.Range(0, 1000).Count(n => (n / 100 < stop ? 1 : 0) + (n / 10 % 10 < stop ? 1 : 0) + (n % 10 < stop ? 1 : 0) >= 2) / 1000.0, 1e-9, at + "red lights"); Close(A("Three independent events together"), Enumerable.Range(0, 1000).Count(n => n / 100 < stop && n / 10 % 10 < stop && n % 10 < stop) / 1000.0, 1e-9, at + "three red lights");
                // Tickets: after all the pay-outs, Nosipho has the part of the money that was planned.
                var four = NumbersList(e.Problem[3]); double paid = A("Expected number from a probability"), left = four[1] * four[0] - paid * A("Pay-out for a planned profit"); Close(paid, four[1] * both / 400.0, 1e-9, at + "tickets that pay out"); Close(left / (four[1] * four[0]), four[2] / 100, 1e-9, at + "the part that she keeps"); Is(paid >= 10, at + "enough tickets pay out");
                foreach (var ask in b.E.Questions.Where(k => k.Reply != null)) foreach (var slip in ask.Slips) Is(ask.Reply.Judge(slip.Typed()).Is == Judged.Wrong, $"{at}the slip {slip.Code} ({slip.Typed()}) is not wrong");
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 21, at + "all the marks");
            }
        });
        yield return ("exam-probability-rain-traffic: the widths of the roads are the probabilities", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("exam-probability-rain-traffic", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; b.Wait(0.1); Is(b.E.Scene.Signs.Count(s => s.Visible && s.Text == "?") == 6 && !b.E.Scene.Signs.Any(s => s.Visible && s.Text.Any(char.IsDigit)), at + "the tree gives numbers away");
                // The width of a road at its two ends, from its corner points.
                (double start, double end, double z)[] Roads() { b.Wait(0.1); return Enumerable.Range(0, 8).Select(i => b.E.Scene.Shapes.FirstOrDefault(s => s.Visible && s.Tap == "road" + i && s.Points.Length > 60)).Where(s => s != null).Select(s => { int n = s.Points.Length; return ((double)s.Points[2] - s.Points[5], (double)s.Points[n - 4] - s.Points[n - 1], (double)s.Points[n - 4]); }).ToArray(); }
                var one = Roads(); Is(one.Length == 4 && one.All(r => Math.Abs(r.start - r.end) < 1e-4), at + "four roads"); double all = one.Sum(r => r.end); Close((one[1].end + one[3].end) / all, A("P(not) over two routes of a tree"), 1e-4, at + "the roads to On time"); Close(one[0].z - one[0].end, one[2].z, 1e-4, at + "the two roads to Late lie next to each other"); Close(one[0].end / all * NumbersList(e.Problem[3])[1], A("Expected number from a probability"), 0.05, at + "tickets");
                b.Pick("picture", "Tea stall"); var two = NumbersList(e.Problem[1]); double x = A("An unknown x on the branches") / two[0]; double Teas() { var r = Roads(); return (r[0].end + r[2].end) / r.Sum(k => k.end); } Is(Math.Abs(Teas() - two[1]) > 0.01, at + "the first guess is right"); b.Set("x", x); Close(Teas(), two[1], 1e-4, at + "the roads to the tea");
                b.Pick("picture", "Traffic lights"); var three = Roads(); Is(three.Length == 8, at + "eight ways"); double red = 0, sum = three.Sum(r => r.end); var lamps = b.E.Scene.Props.Where(p => p.Visible && p.Model.Name == "ProbabilityExamLamp").ToArray(); for (int i = 0; i < 8; i++) if (lamps.Count(p => p.Tap == "road" + i && p["Lamp"].Colour == "EF4444") >= 2) red += three[i].end; Close(red / sum, A("At least two out of three"), 1e-4, at + "the ways with two or three red lamps");
                // The taxis stay on the roads.
                b.Pick("picture", "Taxi"); for (int k = 0; k < 40; k++) { b.Wait(0.3); foreach (var t in b.E.Scene.Props.Where(p => p.Visible && p.Model.Name == "ProbabilityExamTaxi")) Is(Math.Abs(t.At.Z) < 3.7 && t.At.X > -6.5 && t.At.X < 4.7, $"{at}a taxi at {t.At.X}, {t.At.Z}"); }
                var w = b.Q("Expected number from a probability"); int mine = (int)A("Expected number from a probability") + 5; w.Type($"{mine}"); w.Type($"{mine}"); var last = b.Q("Pay-out for a planned profit"); var four = NumbersList(e.Problem[3]); last.Type(Exact.Fixed(four[0] * four[1] * (100 - four[2]) / 100 / mine, 2)); Is(last.Got == 3, at + last.Feedback);
            }
        });
        yield return ("exam-probability-seating: the answers agree with counting all the orders", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-probability-seating", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; var g = NumbersList(e.Problem[1]).Select(v => (int)v).ToArray(); int n = g[0], r = g[1], u = g[3], y = g[5]; Is(n == NumbersList(e.Problem[0])[0] && r + u + y == n && g[2] == 12 && g[4] == 11 && g[6] == 10, at + e.Problem[1]);
                // All the orders: the number of ways to fill the rest, for every set of learners who sit already.
                var ways = new double[1 << n]; ways[(1 << n) - 1] = 1; for (int set = (1 << n) - 2; set >= 0; set--) for (int i = 0; i < n; i++) if ((set >> i & 1) == 0) ways[set] += ways[set | 1 << i]; double all = ways[0]; Close(A("All in a row"), all, 0, at + "1.1");
                // Every pattern of jackets has the same chance. Write them all down, seat by seat.
                int patterns = 0, reds = 0, ends = 0; var row = new char[n]; bool Together(char k) { int i = Array.IndexOf(row, k), j = Array.LastIndexOf(row, k); return j - i + 1 == row.Count(x => x == k); }
                void Fill(int i, int p, int q, int s) { if (i == n) { patterns++; if (Together('r')) reds++; if (row[0] == 'r' && row[n - 1] == 'b' && Together('y')) ends++; return; } if (p > 0) { row[i] = 'r'; Fill(i + 1, p - 1, q, s); } if (q > 0) { row[i] = 'b'; Fill(i + 1, p, q - 1, s); } if (s > 0) { row[i] = 'y'; Fill(i + 1, p, q, s - 1); } }
                if (seed <= 60) { Fill(0, r, u, y); Close(A("One block"), all * reds / patterns, 0.01, at + "1.2"); Close(A("Rules for the ends, and a block"), (double)ends / patterns, 1e-12, at + "1.3"); }
                // Every pair of seats for the two learners has the same chance.
                var q5 = b.Q("Exactly so many between two"); var q7 = b.Q("At least so many between two, in this order"); int between = (int)NumbersList(q5.Ask)[0], least = q7.Ask.Contains("TWO OR") ? 2 : q7.Ask.Contains("THREE OR") ? 3 : 4;
                double Part(Func<int, int, bool> f) { int yes = 0; for (int i = 0; i < n; i++) for (int k = 0; k < n; k++) if (i != k && f(i, k)) yes++; return (double)yes / (n * (n - 1)); }
                Close(A("Not next to each other"), Part((i, k) => i - k != 1 && k - i != 1), 1e-12, at + "1.4"); Close(A("Exactly so many between two"), Part((i, k) => Enumerable.Range(0, n).Count(m => m > Math.Min(i, k) && m < Math.Max(i, k)) == between), 1e-12, at + "1.5"); Close(A("One directly after the other"), all * Part((i, k) => k == i + 1), 0.01, at + "1.6"); Close(A(q7.Concept), Part((i, k) => k > i && Enumerable.Range(0, n).Count(m => m > i && m < k) >= least), 1e-12, at + "1.7");
                foreach (var q in b.E.Questions) foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is == Judged.Wrong, $"{at}the slip {slip.Code} of {q.Number} ({slip.Typed()}) is not wrong"); b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 21, at + "all the marks");
            }
        });
        yield return ("exam-probability-seating: the squares on the board are the seats in the boat, and a wrong total is followed through", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-probability-seating", seed); var s = b.E.Scene; string at = $"seed {seed}: "; int n = (int)NumbersList(((ExamProblem)b.E).Problem[0])[0]; double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; var crew = s.Props.Where(p => p.Model.Name == "ProbabilityLearner").ToArray(); int r = crew.Count(p => p["Shirt"].Colour == "DC2626"); Is(crew.Length == n, at + "the crew");
                var x = Enumerable.Range(0, n).Select(i => (i - (n - 1) / 2.0) * 1.2).ToArray(); int Seat(Prop p) => Math.Abs(p.At.Z) < 0.01 ? Array.FindIndex(x, v => Math.Abs(v - p.At.X) < 0.01) : -1; int Squares(string colour) => s.Shapes.Count(c => c.Tap.StartsWith("pair") && c.Colour == colour);
                string between = b.E.Readings[0].Name; b.Press("draw").Wait(4); Is(crew.Select(Seat).OrderBy(v => v).SequenceEqual(Enumerable.Range(0, n)), at + "everyone has a seat");
                // Tap every pair that has one learner between them. The learners must sit there, and the marks are counted.
                int marks = 0; for (int i = 0; i + 2 < n; i++) foreach (var (p, q) in new[] { (i, i + 2), (i + 2, i) }) { b.Press($"pair{p}-{q}").Wait(4); marks++; Is(Seat(crew[0]) == p && Seat(crew[r]) == q && crew.Select(Seat).Distinct().Count() == n && b.Read(between) == "1", $"{at}square {p}, {q}: seats {Seat(crew[0])}, {Seat(crew[r])}, {b.Read(between)} between"); }
                Is(b.Read("Marked squares") == $"{marks}" && Squares("FACC15") == marks, at + "marks"); b.Press("clear").Set("first", 2).Set("second", n).Wait(4); Is(Seat(crew[0]) == 1 && Seat(crew[r]) == n - 1 && Squares("FACC15") == 0, at + "the sliders");
                // Before an answer, the board shows nothing. After it, the green squares are the probability.
                foreach (var q in b.E.Questions) { q.Show(); b.Wait(4); Is(Squares("22C55E") == 0 && Squares("FACC15") == 0, at + q.Number + " gives the pattern away"); var here = crew.Select(Seat).Where(v => v >= 0).ToArray(); Is(here.Distinct().Count() == here.Length, at + q.Number); }
                foreach (string c in new[] { "Not next to each other", "Exactly so many between two", "At least so many between two, in this order" }) { b.Q(c).Prove(); b.Wait(0.1); Close(Squares("22C55E") / (double)(n * (n - 1)), A(c), 1e-9, at + c); } b.Q("One directly after the other").Prove(); b.Wait(0.1); Is(Squares("22C55E") == n - 1, at + "directly after");
                b.Q("One block").Prove(); b.Wait(4); var red = crew.Take(r).Select(Seat).ToArray(); Is(red.Min() >= 0 && red.Max() - red.Min() == r - 1, at + "the block"); b.Q("Rules for the ends, and a block").Prove(); b.Wait(4); Is(crew.Single(p => Seat(p) == 0)["Shirt"].Colour == "DC2626" && crew.Single(p => Seat(p) == n - 1)["Shirt"].Colour == "2563EB", at + "the ends"); var yellow = crew.Where(p => p["Shirt"].Colour == "F5B81C").Select(Seat).ToArray(); Is(yellow.Max() - yellow.Min() == yellow.Length - 1, at + "the yellow block");
                var one = b.Q("All in a row"); double wrong = Math.Pow(n, n); one.Type($"{wrong}"); one.Type($"{wrong}"); double all = Enumerable.Range(1, n).Aggregate(1.0, (p, q) => p * q);
                foreach (string c in new[] { "Rules for the ends, and a block", "Exactly so many between two", "At least so many between two, in this order" }) { var q = b.Q(c); q.Type($"{Math.Round(A(c) * all)}/{wrong}"); Is(q.Got == q.Marks && q.Codes[0] == "follow-through", at + c + " " + q.Feedback); } var not = b.Q("Not next to each other"); not.Type($"1 - {Math.Round((1 - A(not.Concept)) * all)}/{wrong}"); Is(not.Got == 3, at + not.Feedback);
            }
        });
        yield return ("exam-probability-word-letters: the answers agree with writing everything down", () =>
        {
            int fits = 0, apart = 0; var words = new Dictionary<string, int>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-probability-word-letters", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                // Words: put the next letter into every place, and keep only the different words.
                string word = b.Q("Equal letters are the same").Ask.Split(new[] { "letters of " }, StringSplitOptions.None)[1].Split(' ')[0]; if (!words.ContainsKey(word)) { var set = new HashSet<string> { "" }; foreach (char l in word) set = new HashSet<string>(set.SelectMany(w => Enumerable.Range(0, w.Length + 1).Select(i => w.Insert(i, $"{l}")))); words[word] = set.Count; } Close(A("Equal letters are the same"), words[word], 0, at + word);
                var o = NumbersList(e.Problem[1]).Select(v => (int)v).ToArray(); int outfits = 0; for (int cap = 0; cap < o[0] + o[1]; cap++) for (int shirt = 0; shirt < o[2] + o[3] + o[4]; shirt++) for (int k = 0; k < o[5]; k++) if (cap >= o[0] || shirt >= o[2]) outfits++; Close(A("Two colours that don't go together"), outfits, 0, at + "outfits");
                string[] Names(string start) => e.Problem[2].Split(new[] { start }, StringSplitOptions.None)[1].Split('.')[0].Split(new[] { ", ", " or " }, StringSplitOptions.None); var bags = Names("The bag is "); var stars = Names("The star on the bag is "); int sizes = (int)NumbersList(e.Problem[2])[0], kinds = 0; Is(bags.Distinct().Count() == bags.Length && stars.Distinct().Count() == stars.Length && bags.Length >= 4, at + e.Problem[2]); for (int size = 0; size < sizes; size++) foreach (string x in bags) foreach (string y in stars) if (x != y) kinds++; Close(A("The same colour twice is not allowed"), kinds, 0, at + "bags");
                double each = NumbersList(b.Q("Space for all of them").Ask)[0], need = kinds * each / 100, rail = NumbersList(b.Q("Is there enough space?").Ask)[0]; Close(A("Space for all of them"), need, 1e-9, at + "rail"); Is(Math.Abs(need - rail) > 0.005 && b.Q("Is there enough space?").Right == (need <= rail ? 0 : 1), $"{at}{need} m on {rail} m"); if (need < rail) fits++;
                var t = NumbersList(e.Problem[3]).Select(v => (int)v).ToArray(); char digit = b.Q("Not exactly one of a digit").Ask.Split(new[] { "exactly one " }, StringSplitOptions.None)[1][0]; var tickets = Enumerable.Range(t[0], t[1] - t[0] + 1).ToArray(); Close(A("Not exactly one of a digit"), tickets.Count(v => $"{v}".Count(d => d == digit) != 1) / (double)tickets.Length, 1e-12, at + "tickets");
                // Buyers: 100 people. The first buy a cap. Try how many of these also buy a bag.
                var five = b.Q("Test for mutually exclusive events"); var given = NumbersList(five.Ask); int c = (int)Math.Round(given[0] * 100), g = (int)Math.Round(given[1] * 100), or = (int)Math.Round(given[2] * 100); int both = Enumerable.Range(0, Math.Min(c, g) + 1).Single(k => c + (g - k) == or); if (both == 0) apart++; string say = five.Options[five.Right]; Is(say.StartsWith(both == 0 ? "Yes" : "No") && Math.Abs(NumbersList(say)[3] - both / 100.0) < 1e-9 && five.Options.Distinct().Count() == 4, at + say);
                double hit = NumbersList(e.Problem[4])[0], still = 1, first = 0; for (int i = 0; i < 400; i++) { if (i % 2 == 0) first += still * hit; still *= 1 - hit; } Close(A("Taking turns until the first hit"), first, 1e-9, at + "the game");
                foreach (var q in b.E.Questions.Where(q => q.Reply != null)) foreach (var slip in q.Slips) Is(q.Reply.Judge(slip.Typed()).Is == Judged.Wrong, $"{at}the slip {slip.Code} of {q.Number} ({slip.Typed()}) is not wrong"); b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 20, at + $"{b.E.Got} of {b.E.Total}");
            }
            Is(fits > 50 && fits < 150 && apart > 50 && apart < 150, $"the rail is long enough {fits} times, and the events exclude each other {apart} times"); Is(words.Count == 6, "all the words");
        });
        yield return ("exam-probability-word-letters: the things on the wall are those of the problem, and a wrong number of bags is followed through", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("exam-probability-word-letters", seed); var e = (ExamProblem)b.E; var s = b.E.Scene; string at = $"seed {seed}: "; double A(string c) => Expr.Read(b.Q(c).Reply.Model).Value; Prop[] Seen(string model) { b.Wait(0.1); return s.Props.Where(p => p.Visible && p.Model.Name == model).ToArray(); }
                // Two shirts with the same letter change places, and the word stays the same.
                string word = b.Read("On the wall"); int i1 = Enumerable.Range(0, word.Length).First(i => word.LastIndexOf(word[i]) > i), i2 = word.LastIndexOf(word[i1]); Is(Seen("ProbabilityShirt").Length == word.Length, at + "shirts"); b.Press("letter" + i1).Press("letter" + i2); Is(b.Read("On the wall") == word && b.E.Message.Contains("same word"), at + b.E.Message); int i3 = Enumerable.Range(0, word.Length).First(i => word[i] != word[i1]); b.Press("letter" + i1).Press("letter" + i3); Is(b.Read("On the wall") != word, at + "a new word");
                // Try every cap with every shirt. The stand refuses orange with purple only.
                b.Pick("view", "Outfits"); var o = NumbersList(e.Problem[1]).Select(v => (int)v).ToArray(); var caps = Seen("ProbabilityExamCap"); var shirts = Seen("ProbabilityShirt"); var shorts = Seen("ProbabilityExamShorts"); int ok = 0; Is(caps.Count(p => p["Cap"].Colour == "F97316") == o[0] && shirts.Count(p => p["Shirt"].Colour == "7C3AED") == o[2] && caps.Length == o[0] + o[1] && shirts.Length == o[2] + o[3] + o[4], at + "the clothes");
                for (int i = 0; i < caps.Length; i++) { b.Press("wear0-" + i); for (int k = 0; k < shirts.Length; k++) { b.Press("wear1-" + k); if (b.Read("On the wall").StartsWith("2")) { ok++; b.Press("wear1-" + k); } } b.Press("wear0-" + i); } Close(ok * shorts.Length, A("Two colours that don't go together"), 0, at + "outfits");
                b.Pick("view", "Bags"); var bags = Seen("ProbabilityExamBag"); int sizes = (int)NumbersList(e.Problem[2])[0]; int good = bags.Count(p => p["Bag"].Colour != p["Print"].Colour); Is(good < bags.Length, at + "the wall gives the bags away"); Close(good * sizes, A("The same colour twice is not allowed"), 0, at + "bags"); b.Q("The same colour twice is not allowed").Prove(); Is(Seen("ProbabilityExamBag").Length == good, at + "the bags that are left");
                // Tickets: colours only after a choice, and after the answer the green squares of all the hundreds.
                int Squares(string colour) { b.Wait(0.1); return s.Shapes.Where(x => x.Visible && x.Colour == colour).Sum(x => x.Points.Length / 72); } b.Pick("view", "Tickets"); Is(Squares("E2E8F0") == 100, at + "no colours yet"); b.Pick("light", "Both"); Is(Squares("7DB4FF") == 18 && Squares("1D4ED8") == 1, at + "both digits"); var t = NumbersList(e.Problem[3]); b.Q("Not exactly one of a digit").Prove(); int green = 0; for (int h = (int)t[0] / 100; h <= t[1] / 100; h++) { b.Set("hundred", h); green += Squares("22C55E"); } Close(1 - green / (t[1] - t[0] + 1), A("Not exactly one of a digit"), 1e-9, at + "green tickets");
                // Bars: how far they reach.
                (double low, double high) Reach(string colour, double y) { b.Wait(0.1); var x = s.Shapes.Where(k => k.Visible && k.Colour == colour).SelectMany(k => Enumerable.Range(0, k.Points.Length / 3).Where(i => Math.Abs(k.Points[3 * i + 1] - y) < 1).Select(i => k.Points[3 * i])).ToArray(); return (x.Min(), x.Max()); }
                b.Pick("view", "Buyers"); double or = Reach("94A3B8", 1.8).high; b.Q("Test for mutually exclusive events").Prove(); double two = Reach("2563EB", 5.4).high; var five = b.Q("Test for mutually exclusive events"); Is(Math.Abs(two - or) < 1e-6 == five.Options[five.Right].StartsWith("Yes"), at + "the bars of the buyers");
                b.Q("Taking turns until the first hit").Prove(); var won = Reach("F97316", 3.2); Close((won.high - won.low) / 12, A("Taking turns until the first hit"), 0.002, at + "the parts of the first player");
                var q = b.Q("The same colour twice is not allowed"); q.Type("77"); q.Type("77"); var next = b.Q("Space for all of them"); next.Type(Exact.Num(77 * NumbersList(next.Ask)[0] / 100, 2)); Is(next.Got == 1, at + next.Feedback);
            }
        });
        yield return ("exam-probability-only-one: a search through the numbers finds every answer, and the blocks of the bar are the probabilities", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-probability-only-one", seed); var e = (ExamProblem)b.E; var s = b.E.Scene; string at = $"seed {seed}: "; Expr Model(string c) => Expr.Read(b.Q(c).Reply.Model); double A(string c) => Model(c).Value;
                double[] Given(int n) => Notation.Split(e.Problem[n]).Where((t, i) => i % 2 == 1 && t.Contains("=") && !t.Contains("*")).Select(t => Expr.Read(t.Split('=')[1]).Value).ToArray(); double Last(int n) => NumbersList(e.Problem[n]).Last(); Is(e.Questions.Sum(q => q.Marks) == 19 && e.Questions.Where(q => q.Level == 1).Sum(q => q.Marks) == 5, at + "marks");
                foreach (var q in e.Questions.Where(q => q.Reply != null)) foreach (var w in q.Slips) Is(q.Reply.Judge(w.Typed()).Is == Judged.Wrong, $"{at}{q.Number} {w.Code}: {w.Typed()}");
                // The numbers that stand in the picture, with the rings in which they stand. A ring is a round tube.
                (int m, string text)[] Seen()
                {
                    b.Wait(0.1); var inks = new[] { "2563EB", "DC2626", "047857" }; var rings = s.Shapes.Where(x => x.Visible && x.Tap == "" && x.Points.Length > 600).Select(x => { var p = Enumerable.Range(0, x.Points.Length / 3).Select(i => (x: x.Points[3 * i], z: x.Points[3 * i + 2])).ToArray(); return (k: Array.IndexOf(inks, x.Colour), u: (p.Min(q => q.x) + p.Max(q => q.x)) / 2, v: (p.Min(q => q.z) + p.Max(q => q.z)) / 2, r: (p.Max(q => q.x) - p.Min(q => q.x)) / 2 - 0.085); }).ToArray();
                    return s.Signs.Skip(0).Where(x => x.Visible && x.Id != "" && Math.Abs(x.At.Z) < 6.4 && !new[] { "`A`", "`B`", "`C`" }.Contains(x.Text)).Select(x => (rings.Where(c => Math.Sqrt(Math.Pow(x.At.X - c.u, 2) + Math.Pow(x.At.Z - c.v, 2)) < c.r).Sum(c => 1 << c.k), x.Text.Trim('`'))).OrderBy(x => x.Item1).ToArray();
                }
                // Works 1, from the picture.
                var one = Seen(); Is(one.Length == 8 && one.Select(x => x.m).SequenceEqual(Enumerable.Range(0, 8)) && one[0].text == "y" && one[7].text == "x", at + "the diagram: " + string.Join(" ", one)); var p1 = one.Select(x => x.text.Length == 1 ? 0 : Expr.Read(x.text).Value).ToArray(); double least = NumbersList(e.Problem[1]).Last();
                var y = Enumerable.Range(0, 101).Where(k => Math.Abs(k / 100.0 + least - 1) < 1e-9).ToArray(); var x7 = Enumerable.Range(0, 101).Where(k => Math.Abs(k / 100.0 + y[0] / 100.0 + p1.Sum() - 1) < 1e-9).ToArray(); Is(y.Length == 1 && x7.Length == 1 && x7[0] > 0, at + "x and y"); Close(A("P(none) from P(at least one)"), y[0] / 100.0, 1e-9, at + "y"); Close(A("An unknown part of a Venn diagram with probabilities"), x7[0] / 100.0, 1e-9, at + "x");
                Close(A("The probability of a whole event from its parts"), x7[0] / 100.0 + p1.Where((_, m) => (m & 1) == 1).Sum(), 1e-9, at + "P(A)");
                // Works 2: every possible P(only A) in hundredths.
                var two = Given(2); var only = Enumerable.Range(0, 101).Where(k => k / 100.0 + two[0] + two[1] <= 1 + 1e-9 && Math.Abs((k / 100.0 + two[0]) * (two[0] + two[1]) - two[0]) < 1e-9).ToArray(); Is(only.Length == 1, at + "works 2"); Close(A("P(only A) for independent events"), only[0] / 100.0, 1e-9, at + "only A");
                // Works 3: all the ways to share 120 equal days.
                var three = Given(3); int share = (int)NumbersList(Notation.Split(e.Problem[3]).First(t => t.Contains("*")).Split('=')[1])[0]; var ways = new HashSet<int>(); const int N = 120; int I(double v) { Close(v * N, Math.Round(v * N), 1e-6, at + "a part of 120"); return (int)Math.Round(v * N); }
                int pa = I(three[0]), pb = I(three[1]), or = I(three[2]), ac = I(three[3]); for (int bc = 0; bc <= N; bc++) for (int c = 0; c <= N; c++) if (ac == share * bc && bc < pb && ac < pa && pa + c + bc == or && pa + pb + c < N) ways.Add(c); Is(ways.Count == 1, at + "works 3"); Close(A("P(only C) from P(A or C)"), ways.First() / (double)N, 1e-9, at + "only C");
                // Works 4: every possible middle, from the sum of the eight parts.
                var g = Given(4); var mid = Enumerable.Range(0, 101).Where(k => { double t = k / 100.0; double[] v = { g[0] - g[3] - g[4] + t, g[1] - g[3] - g[5] + t, g[2] - g[4] - g[5] + t, g[3] - t, g[4] - t, g[5] - t, t, Last(4) }; return v.Min() > 1e-9 && Math.Abs(v.Sum() - 1) < 1e-9; }).ToArray(); Is(mid.Length == 1, $"{at}works 4 has {mid.Length}"); Close(A("Use the formula for P(A or B or C)"), mid[0] / 100.0, 1e-9, at + "all three");
                // The gaps: count for a day of each kind.
                var gaps = b.Q("Derive the formula for P(A or B or C)").Gaps; string[] often = { "not at all", "once", "twice", "three times" }; int Singles(int m) => new[] { 1, 2, 4 }.Count(k => (m & k) == k); int Pairs(int m) => new[] { 3, 5, 6 }.Count(k => (m & k) == k); string Right(int i) => gaps.All[i].Options[gaps.All[i].Right];
                Is(Right(0) == often[Singles(3)] && Right(1) == often[Singles(3) - Pairs(3)] && Right(2) == often[Singles(7)] && Right(3) == often[Singles(7) - Pairs(7)] && Right(4).StartsWith("add `P("), at + "the gaps");
                if (seed > 40) continue;
                // Nothing in the picture gives an answer away, and the unknown days are one grey block.
                for (int w = 2; w <= 4; w++) { b.Pick("works", $"{w}"); string want = new[] { Model("P(only A) for independent events"), Model("P(only C) from P(A or C)"), Model("Use the formula for P(A or B or C)") }[w - 2].Value.ToString("0.####"); Is(Seen().Count(x => x.text == "?") >= 2 && !Seen().Any(x => x.m == new[] { 1, 4, 7 }[w - 2] && x.text != "?"), at + "works " + w); }
                b.AnswerAll(); Is(b.E.Percent == 100, at + "all the marks");
                for (int w = 1; w <= 4; w++)
                {
                    b.Pick("works", $"{w}"); var seen = Seen(); Close(seen.Sum(x => Expr.Read(x.text).Value), 1, 1e-9, $"{at}works {w} adds up to 1"); double Long(Shape k) { var v = Enumerable.Range(0, k.Points.Length / 3).Select(i => k.Points[3 * i]).ToArray(); return v.Max() - v.Min() + 0.06; }
                    var bar = s.Shapes.Where(k => k.Visible && k.Points.Length == 18 && Enumerable.Range(0, 6).All(i => k.Points[3 * i + 2] < -6.6)).ToArray(); Is(bar.Length == seen.Length && bar.All(k => k.Tap != ""), $"{at}works {w} has {bar.Length} blocks"); foreach (var (m, text) in seen) Close(Long(bar.First(k => k.Tap == "part" + m)) / 14, Expr.Read(text).Value, 1e-9, $"{at}works {w}, part {m}"); Close(bar.Sum(Long), 14, 1e-9, at + "the bar is 1 long");
                }
            }
        });
        yield return ("exam-probability-only-one: other forms are right, a wrong x is followed through, and the lamps show the alarms of a part", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-probability-only-one", seed); string at = $"seed {seed}: "; var x = b.Q("An unknown part of a Venn diagram with probabilities"); var whole = b.Q("The probability of a whole event from its parts"); double right = Expr.Read(x.Reply.Model).Value, a = Expr.Read(whole.Reply.Model).Value; var only = b.Q("P(only C) from P(A or C)").Reply; var third = Expr.Read(only.Model).Value;
                Is(only.Judge(Quest.Text.Num(third, 2)).Is == Judged.Right && x.Reply.Judge($"{Math.Round(right * 100)}/100").Is == Judged.Right, $"{at}other forms of {only.Model} and {x.Reply.Model}");
                x.Type("0,5"); x.Type("0,5"); Is(x.Closed && x.Got == 0, at + "x is wrong"); whole.Type(Exact.Num(a - right + 0.5)); Is(whole.Got == 2 && whole.Codes[0] == "follow-through", at + whole.Feedback);
                b.Pick("works", "4"); for (int m = 0; m < 8; m++) { b.Press("part" + m); b.Wait(0.1); var lamps = b.E.Scene.Props.Where(p => p.Model.Name == "ProbabilityExamAlarm").Select(p => p["Dome"].Glow > 0).ToArray(); Is(Enumerable.Range(0, 3).All(i => lamps[i] == ((m >> i & 1) == 1)), at + "lamps of part " + m); b.Press("part" + m); }
            }
        });
    }
}
