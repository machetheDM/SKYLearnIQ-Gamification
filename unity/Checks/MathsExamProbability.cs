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
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 19, at + $"{b.E.Got} of {b.E.Total}");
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
    }
}
