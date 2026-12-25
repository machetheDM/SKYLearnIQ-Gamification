// Tests of the Mathematics activities of the topic Functions. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsFunctions()
    {
        yield return ("water-jet-parabola: every round can be solved, and the table keeps the right numbers", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("water-jet-parabola", seed); var plane = b.E.Scene.Planes[0];
                for (int round = 0; round < 3; round++)
                {
                    var at = b.E.Scene.Signs.Where(s => s.Visible && s.Text.Length > 1 && "ABC".Contains(s.Text[0])).Select(s => NumbersIn(s.Text)).ToArray(); Is(at.Length == 3, "three points");
                    int before = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == before, "the starting jet must not solve the round");
                    var (a, k, c) = Through(at[0], at[1], at[2]); double p = -k / (2 * a), q = c - k * k / (4 * a);
                    b.Set("a", a).Set("p", p).Set("q", q).Wait(0.1); Is(Math.Abs(b.E.Controls.OfType<LabSlider>().First().Value - a) < 1e-6 && Math.Abs(q) < 8.1, $"seed {seed} round {round}: {a} {p} {q}, {string.Join(" ", at)}"); b.Record(); var row = b.E.Table.Rows[round];
                    Close(row[1].Number, a, 1e-6, "a"); Close(row[2].Number, p, 1e-6, "p"); Close(row[3].Number, q, 1e-6, "q"); Is(a >= -2 && Math.Abs(p) <= 6 && q <= 8, "inside the sliders");
                    if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("water-jet-parabola: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("water-jet-parabola", seed); Question Q(string c) => b.Q(c);
                var given = NumbersList(Q("Equation from three points").Ask); var (a, k, c) = Through((given[0], given[1]), (given[2], given[3]), (given[4], given[5]));
                var typed = Expr.Read(Q("Equation from three points").Reply.Model.Split('=')[1]); foreach (double x in new[] { -3.3, 0.4, 2.9 }) Close(typed.At(_ => x), a * x * x + k * x + c, 1e-9, "the equation");
                var f = Expr.Read(Notation.Split(Q("Where the graph is higher").Ask)[1].Split('=')[1]); double level = NumbersIn(Q("Where the graph is higher").Ask.Split(new[] { "higher than" }, StringSplitOptions.None)[1]).x; var line = NumberLine.Read(Q("Where the graph is higher").Reply.Model);
                for (double x = -7; x <= 7; x += 0.13) Is(line.Has(x) == f.At(_ => x) > level, $"higher at {x}");
                var t = Expr.Read(Notation.Split(Q("Turning point from the equation").Ask)[1].Split('=')[1]); var top = NumbersIn(Q("Turning point from the equation").Reply.Model); Close(t.At(_ => top.x), top.y, 1e-9, "turning point"); Is(t.At(_ => top.x + 0.01) < top.y && t.At(_ => top.x - 0.01) < top.y, "it is the highest point");
                var range = NumberLine.Read(Q("Range").Reply.Model); var g = Expr.Read(Notation.Split(Q("Range").Ask)[1].Split('=')[1]); double most = Enumerable.Range(-700, 1401).Max(i => g.At(_ => i / 100.0)); Is(range.Has(most) && !range.Has(most + 0.02), "range");
            }
        });
        yield return ("water-jet-parabola: the grips and the sliders move the same jet", () =>
        {
            var b = new Bench("water-jet-parabola"); var s = b.E.Scene; var plane = s.Planes[0]; var eye = plane.At(0, 4) + new V3(0, 0, -20); void Drag(string id, double x, double y) { s.Drag(id, eye, plane.At(x, y, 8) - eye); b.Wait(0.1); }
            Drag("top", 2.1, 3.9); Is(b.Read("Turning point") == "`(2 ; 4)`", b.Read("Turning point")); Drag("lands", 6, 0); var a = (LabSlider)b.E.Controls[0]; Close(a.Value, -0.25, 1e-9, "a from the place where the water lands"); Is(b.E.Formula() == "`y = -col(F87171 ; 0,25)(x - col(7DB4FF ; 2))^2 + col(4ADE9C ; 4)`", b.E.Formula());
        });
    }

    // ---- helpers for all the Mathematics tests
    /// <summary>All the numbers in a text, in order. −3 and 2,5 are read as learners see them; fractions become one number.</summary>
    static List<double> NumbersList(string text)
    { return System.Text.RegularExpressions.Regex.Matches(text.Replace('−', '-').Replace("\u00a0", ""), @"(?<![\w)])-?\s?\d+(,\d+)?(/\d+)?|\d+(,\d+)?(/\d+)?").Cast<System.Text.RegularExpressions.Match>().Select(m => Expr.Read(m.Value).Value).ToList(); }
    static (double x, double y) NumbersIn(string text) { var n = NumbersList(text); return (n[0], n.Count > 1 ? n[1] : double.NaN); }
    /// <summary>The parabola ax² + bx + c through three points.</summary>
    static (double a, double b, double c) Through((double x, double y) p, (double x, double y) q, (double x, double y) r)
    {
        double d = (p.x - q.x) * (p.x - r.x) * (q.x - r.x), a = (r.x * (q.y - p.y) + q.x * (p.y - r.y) + p.x * (r.y - q.y)) / d;
        return (a, (r.x * r.x * (p.y - q.y) + q.x * q.x * (r.y - p.y) + p.x * p.x * (q.y - r.y)) / d, (q.x * r.x * (q.x - r.x) * p.y + r.x * p.x * (r.x - p.x) * q.y + p.x * q.x * (p.x - q.x) * r.y) / d);
    }
}
