// Tests of the Grade 10 Functions activities. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Functions()
    {
        yield return ("laser-show-graphs: only the right controller records each pattern", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                var b = new Bench("laser-show-graphs", seed); string at = $"seed {seed}: "; var choice = b.E.Controls.OfType<LabChoice>().First();
                var kinds = new List<string>();
                for (int round = 0; round < 3; round++)
                {
                    int found = 0;
                    for (int i = 0; i < 5 && found == 0; i++) for (double a = -4; a <= 4 && found == 0; a += 0.5) for (double q = -5; q <= 5 && found == 0; q += 0.5)
                    {
                        if (a == 0) continue; b.Pick("f", choice.Options[i]); b.Set("a", a); b.Set("q", q); int n = b.E.Table.Rows.Count; b.E.Record();
                        if (b.E.Table.Rows.Count > n) { found++; kinds.Add(b.E.Table.Rows[n][1].Text); Is(i >= 1, at + "never a straight line"); Is(b.E.Table.Rows[n][4].Text == (i == 1 ? $"y {(a > 0 ? "≥" : "≤")} {Quest.Text.Num(q).Replace("-", "−")}" : i == 2 ? $"y ≠ {Quest.Text.Num(q).Replace("-", "−")}" : $"y {(a > 0 ? ">" : "<")} {Quest.Text.Num(q).Replace("-", "−")}"), at + "range " + b.E.Table.Rows[n][4].Text); }
                    }
                    Is(found == 1, at + "pattern " + (round + 1));
                }
                Is(kinds.Distinct().Count() == 3, at + "a parabola, a hyperbola and an exponential graph");
            }
        });
        yield return ("laser-show-graphs: the answers agree with the graphs, sampled point by point", () =>
        {
            var xs = Enumerable.Range(0, 2001).Select(k => -10 + k * 0.01 + 0.0005).ToArray();
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("laser-show-graphs", seed); string at = $"seed {seed}: ";
                Expr Given(Question q, int which = 0) => Expr.Read(Notation.Split(q.Ask).Where((t, i) => i % 2 == 1 && t.Contains("=")).ElementAt(which).Split('=').Last());
                Expr Model(Question q) => Expr.Read(q.Reply.Model.Split('=').Last());
                foreach (var q in b.E.Questions.Where(q => q.Reply != null))
                {
                    Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Concept + ": the model answer is right");
                    foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Concept + ": slip " + s.Code + " is marked wrong");
                }
                { // the parabola passes through both points and turns at the first
                    var q = b.Q("A parabola from two points"); var f = Model(q); var p = NumbersList(q.Ask.Replace("x^2", ""));
                    Close(f.At(_ => 0), p[p.Count - 3], 1e-9, at + "turning point"); Close(f.At(_ => p[p.Count - 2]), p[p.Count - 1], 1e-9, at + "the point");
                    Is(f.At(_ => 0.3) == f.At(_ => -0.3), at + "symmetric about the y-axis");
                }
                { var q = b.Q("The x-intercepts of a parabola"); var f = Given(q); foreach (var x in NumbersList(q.Reply.Model)) Close(f.At(_ => x), 0, 1e-9, at + "x-intercept " + x); Is(NumbersList(q.Reply.Model).Count == 2, at + "two"); }
                foreach (var c in new[] { "The range of a parabola", "The range of an exponential graph" })
                {
                    var q = b.Q(c); var f = Given(q); var line = NumberLine.Read(q.Reply.Model); var ys = xs.Select(x => f.At(_ => x)).Where(y => !double.IsNaN(y)).ToArray();
                    Is(ys.All(line.Has), at + c + ": every value is in the range"); double end = NumbersList(q.Reply.Model)[0];
                    Is(line.Has(end) == (c == "The range of a parabola"), at + c + ": the end belongs only if the graph reaches it"); if (c == "The range of a parabola") Close(f.At(_ => 0), end, 1e-9, at + "the turning point is the end");
                }
                { var q = b.Q("A hyperbola through a point"); var p = NumbersList(q.Ask); double a = NumbersList(q.Reply.Model)[0]; Close(a / p[1] + p[0], p[2], 1e-9, at + "the point is on the hyperbola"); }
                { var q = b.Q("The asymptote of a hyperbola"); var f = Given(q); double level = NumbersList(q.Reply.Model)[0]; Close(f.At(_ => 1e7), level, 1e-5, at + "far right"); Close(f.At(_ => -1e7), level, 1e-5, at + "far left"); }
                { var q = b.Q("The y-intercept of an exponential graph"); var f = Given(q); var p = NumbersList(q.Reply.Model); Close(p[0], 0, 0, at + "on the y-axis"); Close(f.At(_ => 0), p[1], 1e-9, at + "y-intercept"); }
                { // the parabola is on top exactly where the answer says
                    var q = b.Q("Where one graph is above another"); var f = Given(q, 0); var g = Given(q, 1); var line = NumberLine.Read(q.Reply.Model);
                    foreach (var x in xs.Where((_, i) => i % 13 == 0)) Is(line.Has(x) == (f.At(_ => x) >= g.At(_ => x)), at + "above at " + x);
                }
                { var q = b.Q("Reflect in the x-axis"); var f = Given(q); var h = Model(q); foreach (var x in new[] { -2.3, -0.7, 0.4, 1.9 }) Close(h.At(_ => x), -f.At(_ => x), 1e-9, at + "h = -f"); }
            }
        });
    }
}
