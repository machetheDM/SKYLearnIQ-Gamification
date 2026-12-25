// Tests of the Mathematics activities of the topic Trigonometry. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsTrigonometry()
    {
        const double D = Math.PI / 180;
        yield return ("unit-circle-wheel: every clue has its own quadrant, and the photos can be taken", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("unit-circle-wheel", seed);
                for (int n = 0; n < 4; n++)
                {
                    var clue = Notation.Split(b.E.Message).Where((_, i) => i % 2 == 1).Take(2).Select(c => (ratio: c.Split(' ')[0], up: c.Contains(">"))).ToArray(); int found = 0;
                    for (int t = 15; t < 360 && b.E.Table.Rows.Count == n; t += 30)
                    {
                        double V(string f) => f == "sin" ? Math.Sin(t * D) : f == "cos" ? Math.Cos(t * D) : Math.Tan(t * D); bool fits = clue.All(c => V(c.ratio) > 0 == c.up); b.Set("theta", t).Wait(0.05); b.E.Record();
                        Is(b.E.Table.Rows.Count == (fits ? n + 1 : n), $"seed {seed}: {t}° for {clue[0]} {clue[1]}: {b.E.Message}"); if (fits) { found = t; var row = b.E.Table.Rows[n]; Close(row[2].Number, Math.Sin(t * D), 1e-9, "sin"); Close(row[3].Number, Math.Cos(t * D), 1e-9, "cos"); Close(row[4].Number, Math.Tan(t * D), 1e-9, "tan"); }
                    }
                    Is(found > 0, "there is a place for this photo");
                }
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total <= 16, $"{b.E.Total} marks");
            }
        });
        yield return ("unit-circle-wheel: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("unit-circle-wheel", seed); string at = $"seed {seed}: "; Question Q(string c) => b.Q(c);
                // Try every angle for the two signs, with the coordinates of the arm.
                var signs = Q("Signs in the quadrants"); var two = Notation.Split(signs.Ask).Where((t, i) => i % 2 == 1 && (t.Contains(">") || t.Contains("<"))).ToArray(); var line = NumberLine.Read(signs.Reply.Model); Is(two.Length == 2, at + signs.Ask);
                for (int t = 1; t < 360; t += 2) if (t % 90 != 0) Is(line.Has(t) == two.All(c => (Expr.Read(c.Split('<', '>')[0].Replace("theta", "x")).At(_ => t) > 0) == c.Contains(">")), $"{at}{t}°");
                // A point: walk along the arm to the circle with radius 1, and read x or y there.
                var point = Q("Ratio from a point"); var (px, py) = NumbersIn(Notation.Split(point.Ask)[1]); double k = 1; while (Math.Sqrt(px * px + py * py) * k > 1) k -= 1e-5; Close(Expr.Read(point.Reply.Model).Value, (point.Ask.Contains("cos") ? px : py) * k, 1e-3, at + "ratio");
                var other = Q("One ratio from another"); double s = NumbersIn(Notation.Split(other.Ask)[1]).x, tan = Expr.Read(other.Reply.Model).Value, angle = 90; while (angle < 270 && Math.Abs(Math.Sin(angle * D) - s) > 2e-5) angle += 0.001; Close(Math.Tan(angle * D), tan, 2e-3 * Math.Max(1, tan * tan), at + "tan");
                // The height in the scene: the axle and the red cabin, at 4 m for one unit.
                var high = Q("Height of the cabin"); high.Show(); b.Wait(0.1); double axle = b.E.Scene.Props.First(p => p.Model.Name == "TrigonometryWheel").At.Y, cabin = b.E.Scene.Props.First(p => p.Model.Name == "TrigonometryCabin").At.Y; Close(axle * 4, 22, 1e-9, "axle"); Close(cabin * 4, Expr.Read(high.Reply.Model).Value, 1e-9, at + "height");
                var from = Q("Angle from a point"); var (u, v) = NumbersIn(Notation.Split(from.Ask)[1]); double size = Expr.Read(from.Reply.Model).Value, r = Math.Sqrt(u * u + v * v); Close(r * Math.Cos(size * D), u, 0.02, at + "x of the angle"); Close(r * Math.Sin(size * D), v, 0.02, at + "y of the angle");
                // The drawing: only one place on the wheel is right.
                var turn = Q("Turn the wheel to a ratio"); turn.Show(); var need = Notation.Split(turn.Ask).Where((_, i) => i % 2 == 1).ToArray(); int right = 0;
                bool Holds(string c, double t) => c.Contains("=") ? Math.Abs(Expr.Read(c.Split('=')[0].Replace("theta", "x")).At(_ => t) - Expr.Read(c.Split('=')[1]).Value) < 1e-9 : Expr.Read(c.Split('<', '>')[0].Replace("theta", "x")).At(_ => t) > 0 == c.Contains(">");
                for (int t = 5; t < 360; t += 5) { b.Set("theta", t); bool ok = turn.Check().Is == Judged.Right; if (ok) right++; if (t % 90 != 0) Is(ok == need.All(c => Holds(c, t)), $"{at}{t}° for {turn.Ask}"); }
                Is(right == 1, at + "one place");
            }
        });
        yield return ("reduction-mirrors: the flips give the same ratios as the table", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("reduction-mirrors", seed); var to = b.E.Controls.OfType<LabChoice>().First(); var random = new Random(seed);
                for (int i = 0; i < 6; i++)
                {
                    b.Pick("to", to.Options[i]); b.E.Record(); Is(b.E.Table.Rows.Count == i, "no record before the flip"); b.E.Controls.OfType<LabChoice>().Skip(1).ToList().ForEach(c => c.Set(random.Next(4))); b.Wait(0.1); b.Press("flip"); b.Wait(3); int t = 5 + random.Next(81); b.Set("theta", t).Wait(0.1); b.Record();
                    double angle = Expr.Read(to.Options[i].Trim('`').Replace("theta", "x")).At(_ => t); var row = b.E.Table.Rows[i]; var end = b.E.Scene.Shapes.Last(s => s.Visible && s.Alpha < 1 && s.Triangles.Length == 3 && s.Points.Length == 9);
                    double V(string text) => Expr.Read(text.Trim('`').Replace("theta", "x")).At(_ => t); Close(V(row[1].Text), Math.Sin(angle * D), 1e-9, row[0].Text + " sin"); Close(V(row[2].Text), Math.Cos(angle * D), 1e-9, row[0].Text + " cos"); Close(V(row[3].Text), Math.Tan(angle * D), 1e-9, row[0].Text + " tan");
                    // The corner of the flipped triangle stands at the new angle on the dial.
                    Close(end.Points[6] / 3, Math.Cos(angle * D), 1e-6, row[0].Text + " x in the scene"); Close((end.Points[7] - 4.25) / 3, Math.Sin(angle * D), 1e-6, row[0].Text + " y in the scene");
                }
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total <= 16, $"{b.E.Total} marks");
            }
        });
        yield return ("reduction-mirrors: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("reduction-mirrors", seed); string at = $"seed {seed}: ";
                foreach (var c in new[] { "Special angle in another quadrant", "More than one turn, or a negative angle" }) { var q = b.Q(c); var parts = Notation.Split(q.Ask); string f = parts[1].Trim().Substring(0, 3); double angle = NumbersIn(parts[1].Substring(3).Trim('(', ')', ' ')).x * D, v = f == "sin" ? Math.Sin(angle) : f == "cos" ? Math.Cos(angle) : Math.Sin(angle) / Math.Cos(angle); Close(Expr.Read(q.Reply.Model).Value, v, 1e-9, at + parts[1]); }
                foreach (var c in new[] { "Co-functions in terms of k", "The missing side in terms of k" }) { var q = b.Q(c); var parts = Notation.Split(q.Ask).Where((_, i) => i % 2 == 1).ToArray(); double k = Expr.Read(parts[0].Split('=')[0]).Value; Close(Expr.Read(q.Reply.Model).At(_ => k), Expr.Read(parts[1]).Value, 1e-9, at + parts[1]); }
                var one = b.Q("Simplify to one ratio"); var given = Expr.Read(Notation.Split(one.Ask)[3]); var answer = Expr.Read(one.Reply.Model); foreach (double x in new[] { 11.0, 77, 128, 201, 299, -40 }) Close(given.At(_ => x), answer.At(_ => x), 1e-9, $"{at}{Notation.Split(one.Ask)[3]} at {x}");
                Is(Expr.Same(given, answer) && one.Working().Length == 3, "the same expression");
                // The first line that has another value than the question is the line with the mistake.
                var bad = b.Q("Find the line with the mistake"); double want = Expr.Read(Notation.Split(bad.Ask)[1]).Value; int first = Array.FindIndex(bad.Options, l => Math.Abs(Expr.Read(l.Trim('`').TrimStart('=')).Value - want) > 1e-9); Is(first == bad.Right, $"{at}line {first}"); Close(want, -1, 1e-9, "the right answer in Why");
            }
        });
    }
}
