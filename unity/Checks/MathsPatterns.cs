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
                var s = NumbersList(b.Q("Sum of a series").Ask); double sum = 0; for (int k = 0; k < s[0]; k++) sum += s[2] + k * s[3]; Is(Model("Sum of a series") == sum, at + "sum");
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
