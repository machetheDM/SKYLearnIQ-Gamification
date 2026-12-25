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
