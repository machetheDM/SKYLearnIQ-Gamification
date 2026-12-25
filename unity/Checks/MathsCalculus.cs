// Tests of the Mathematics activities of the topic Calculus. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsCalculus()
    {
        yield return ("secant-to-tangent: the gradients in the table lead to the right laser line on every ramp", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("secant-to-tangent", seed); b.Set("guess", 1).Press("test"); Is(b.E.Message.StartsWith("First"), "a guess without a reading is not tested");
                for (int ramp = 0; ramp < 3; ramp++)
                {
                    b.Set("h", 3).Record().Set("h", 5).Record(); double right = b.E.Table.Rows.Last()[3].Number; b.Pick("side", "the left").Record(); double left = b.E.Table.Rows.Last()[3].Number, limit = Math.Round((left + right) / 2 * 4) / 4;
                    Close((left + right) / 2, limit, 0.002, "the two sides close in on a number that the slider has"); b.Set("guess", limit + 0.5).Press("test"); Is(b.E.Message.StartsWith("Not yet"), b.E.Message); b.Set("guess", limit).Press("test"); Is(b.E.Message.StartsWith("Yes"), $"seed {seed} ramp {ramp}: {b.E.Message}"); b.Wait(0.2);
                    if (ramp < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("secant-to-tangent: the answers agree with a very small h", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("secant-to-tangent", seed); Question Q(string c) => b.Q(c); const double h = 1e-6;
                var ask = Notation.Split(Q("Average gradient").Ask); var f = Side(ask[1]); double x0 = NumbersIn(ask[5].Substring(3)).x, x1 = NumbersIn(ask[7].Substring(3)).x; Close(Expr.Read(Q("Average gradient").Reply.Model).Value, (f.At(_ => x1) - f.At(_ => x0)) / (x1 - x0), 1e-9, "average gradient");
                var quad = Q("First principles for a quadratic"); f = Side(Notation.Split(quad.Ask).Last(t => t.StartsWith("f(x)")));
                // Every line of the solution must have the same value for a tiny h, and the wrong substitution a different one.
                foreach (double x in new[] { -1.7, 0.4, 2.3 })
                {
                    double slope = (f.At(_ => x + h) - f.At(_ => x - h)) / (2 * h);
                    for (int i = 1; i < quad.Steps.Lines.Length; i++) Close(Limit(quad.Steps.Lines[i], x), slope, 1e-3, $"seed {seed}, line {i + 1}"); Is(Math.Abs(Limit(quad.Steps.Extra[0], x) - slope) > 0.5, "the extra line is wrong"); Is(!quad.Steps.Extra[1].Contains("lim") && quad.Steps.Extra[1].Contains("h"), "lim is missing in the other one");
                }
                var note = Q("Notation that loses a mark"); for (int i = 0; i < note.Options.Length; i++) { string t = note.Options[i]; bool bad = i == 0 ? !t.Contains("f'(x) =") : t.Contains("h") && !t.Contains("lim"); Is(bad == (i == note.Right), $"seed {seed}: line {i + 1} of the notation question"); }
                var hyper = Q("First principles for a hyperbola"); f = Side(Notation.Split(hyper.Ask)[1]); var g = hyper.Gaps.All; string Right(int i) => g[i].Options[g[i].Right];
                foreach (double x in new[] { 0.6, 1.9, -2.4 }) { double slope = (f.At(_ => x + h) - f.At(_ => x - h)) / (2 * h); for (int i = 0; i < 4; i++) { var o = Enumerable.Range(0, g[3].Options.Length).Select(k => Math.Abs(Limit(g[3].Options[k], x) - slope) < 1e-3).ToArray(); if (x == 0.6) Is(o[g[3].Right], "the derivative"); } Close(Limit(Right(2), x), slope, 1e-3, "after dividing by h"); Close(At(Right(1), x, 0.01) / At(Right(0), x, 0.01) / 0.01, slope, 0.06 * Math.Abs(slope), "numerator over the denominator"); }
                var cube = Q("First principles for a cubic"); f = Side(Notation.Split(cube.Ask)[1]); for (int i = 0; i < 4; i++) Is(Math.Abs(At(cube.Options[i], 1.3, 0.2) - (f.At(_ => 1.5) - f.At(_ => 1.3)) / 0.2) < 1e-9 == (i == cube.Right), $"seed {seed}: option {i} for the cubic");
            }
        });
        yield return ("secant-to-tangent: zooming in keeps P and Q in sight, and the ramp becomes straight", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("secant-to-tangent", seed); var plane = b.E.Scene.Planes[0]; b.Set("h", 5).Set("zoom", 6).Wait(3); Close(plane.X1 - plane.X0, 0.1, 1e-3, "100 times"); var q = b.E.Scene.Handles[0]; Is(q.Visible, "Q is in sight"); var (x, y) = plane.Of(q.At); Is(Math.Abs(x - plane.X0) > 0.02 && Math.Abs(plane.X1 - x) > 0.02, "Q is not at the edge");
                b.Set("h", 0).Set("zoom", 0).Wait(3); var eye = plane.At(0, 4) + new V3(0, 0, -20); b.E.Scene.Drag("q", eye, plane.At(plane.Of(q.At).x - 1, 3, 8) - eye); b.Wait(0.1); Is(((LabSlider)b.E.Controls[0]).Value == 1, "dragging Q 1 m back makes h = 1");
            }
        });

        yield return ("growing-square: the pieces fill the whole growth, and the table shows the rule", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("growing-square", seed); double[] rule = { 2, 3 };
                for (int k = 0; k < 2; k++) foreach (double x in new[] { 1.5, 4 })
                {
                    b.Pick("shape", k == 0 ? "Lawn: a square" : "Hedge: a cube").Set("x", x).Set("h", 3).Record(); Close(b.E.Table.Rows.Last()[3].Number, rule[k] * Math.Pow(x, k + 1), 0.13, "2x and 3x²");
                    // Measure the pieces in the scene: their boxes together are the growth, and they don't change when they are pulled apart.
                    b.Set("h", 1).Wait(0.1); double sum = Pieces(b).Skip(1).Sum(v => k == 0 ? v.X * v.Z : v.X * v.Y * v.Z); Close(sum, Math.Pow(x + 0.5, k + 2) - Math.Pow(x, k + 2), 1e-6, "the pieces");
                    b.Press("apart").Wait(2); Close(Pieces(b).Skip(1).Sum(v => k == 0 ? v.X * v.Z : v.X * v.Y * v.Z), sum, 1e-6, "pulled apart"); b.Press("apart").Wait(2);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("growing-square: tapping pieces is marked, and the derivatives are right by numbers", () =>
        {
            var c = new Bench("growing-square"); var q = c.E.Questions[0]; q.Show(); c.Wait(0.1); foreach (string id in new[] { "piece1", "piece3" }) { Is(c.E.Scene.Shapes.Any(s => s.Tap == id), id + " can be tapped"); c.Press(id); }
            q.CheckDrawing(); Is(q.Codes[0] == "keeps-h", "a bar is wrong"); c.Press("piece3").Press("piece2").Press("piece4"); q.CheckDrawing(); Is(q.Got == 1, "right the second time");
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("growing-square", seed); const double h = 1e-5; double Slope(Expr f, double x) => (f.At(_ => x + h) - f.At(_ => x - h)) / (2 * h);
                var root = b.Q("Derivative of a root and a fraction"); string t = Notation.Split(root.Ask)[1]; var f = Expr.Read(t.Substring(4, t.Length - 5)); var g = Expr.Read(root.Reply.Model); foreach (double x in new[] { 0.7, 2.2, 5 }) Close(g.At(_ => x), Slope(f, x), 1e-4 * Math.Max(1, Math.Abs(Slope(f, x))), "root and fraction");
                var part = b.Q("Divide before you differentiate"); f = Side(Notation.Split(part.Ask)[3]); g = Expr.Read(part.Reply.Model); foreach (double x in new[] { 0.7, -2.2, 5 }) Close(g.At(_ => x), Slope(f, x), 1e-4 * Math.Max(1, Math.Abs(Slope(f, x))), "one fraction");
                var pow = b.Q("Write as powers first"); for (int i = 0; i < 3; i++) { var left = Expr.Read(Notation.Split(pow.Gaps.Rows[i])[1]); for (int o = 0; o < pow.Gaps.All[i].Options.Length; o++) Is(Expr.Same(left, Expr.Read(pow.Gaps.All[i].Options[o].Replace("`", ""))) == (o == pow.Gaps.All[i].Right), $"seed {seed}: {pow.Gaps.Rows[i]} {pow.Gaps.All[i].Options[o]}"); }
                var small = b.Q("Using the derivative for a small change"); var n = NumbersList(small.Ask.Replace("`(dA)/(dx) = 2x`", "")); double exact = (n[0] + n[1]) * (n[0] + n[1]) - n[0] * n[0]; Close(Expr.Read(small.Reply.Model).Value, exact, n[1] * n[1] + 1e-9, "close to the exact growth"); Is(small.Reply.Judge(Exact.Num(exact, 6)).Is == Judged.Wrong, "the exact growth is not the estimate");
                var cube = b.Q("The rule for a cube"); double s = NumbersIn(cube.Ask).x; Close(Expr.Read(cube.Reply.Model).Value, (Math.Pow(s + h, 3) - Math.Pow(s, 3)) / h, 0.01, "cube");
            }
        });

        yield return ("headlight-tangent: every round can be solved, and the beam in the scene is the tangent", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("headlight-tangent", seed); var e = b.E; var slider = (LabSlider)e.Controls[0]; var road = Side(Notation.Split(b.Read("The road"))[1]); var plane = e.Scene.Planes[0];
                for (int round = 0; round < 3; round++)
                {
                    int n = e.Table.Rows.Count; e.Record(); Is(e.Table.Rows.Count == n, $"seed {seed}: round {round + 1} must not start solved"); bool found = false;
                    for (double x = slider.Min; x <= slider.Max + 0.001 && !found; x += 0.05) { b.Set("x", x).Wait(0.02); e.Record(); found = e.Table.Rows.Count == n + 1; }
                    Is(found, $"seed {seed}: round {round + 1} has no solution"); var row = e.Table.Rows[n]; double a = row[1].Number, slope = (road.At(_ => a + 1e-5) - road.At(_ => a - 1e-5)) / 2e-5; Close(row[3].Number, slope, 1e-4, "gradient"); if (round == 0) Close(slope, 0, 0.35, "the beam is level, or nearly");
                    var line = Expr.Read(System.Text.RegularExpressions.Regex.Replace(row[4].Text.Replace("`y = ", "").Replace("`", ""), @"col\([0-9A-F]+ ; ([^)]*)\)", "$1")); Close(line.At(_ => a), row[2].Number, 0.02, "the line in the table touches the road");
                    // The car points along the tangent, and its lamps are on it.
                    var car = e.Scene.Props.First(p => p.Model.Name == "FamilyCar"); var lamp = car.Place(new V3(1.94, 0.68, 0)); double px = lamp.X / plane.UnitX, py = lamp.Y / plane.UnitY; Close(py, row[2].Number + slope * (px - a), 1e-3, "the lamps are on the tangent");
                    if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(e.Percent == 100, "100%");
            }
        });
        yield return ("headlight-tangent: tangents touch their graphs", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("headlight-tangent", seed); const double h = 1e-4; string at = $"seed {seed}: "; double Slope(Expr f, double x) => (f.At(_ => x + h) - f.At(_ => x - h)) / (2 * h);
                var q = b.Q("Equation of a tangent"); var t = Notation.Split(q.Ask); var f1 = Side(t[1]); double a = NumbersIn(t[3].Substring(3)).x; var line = Side(q.Reply.Model); double Off(double x) => f1.At(_ => x) - line.At(_ => x);
                Close(Off(a), 0, 1e-9, at + "touches"); Close((Off(a + h) - Off(a - h)) / (2 * h), 0, 1e-6, at + "same gradient");
                q = b.Q("Where the tangent is horizontal"); var f2 = Side(Notation.Split(q.Ask)[1]); var roots = NumbersList(q.Reply.Model.Replace("x = ", "")); Is(roots.Count == 2 && roots[0] != roots[1], at + "two places");
                for (int x = -12; x <= 12; x++) Is(Math.Abs(Slope(f2, x)) < 1e-5 == roots.Contains(x), $"{at}level at {x}");
                q = b.Q("Tangent with a given gradient"); t = Notation.Split(q.Ask); var g = Side(t[1]); double m = Slope(Side(t[3]), 0); var p = NumbersIn(q.Reply.Model); Close(g.At(_ => p.x), p.y, 1e-9, at + "on the graph"); Close(Slope(g, p.x), m, 1e-5, at + "parallel");
                double bb = Expr.Read(b.Q("Find b from a tangent").Reply.Model).Value, cc = Expr.Read(b.Q("Find c from a tangent").Reply.Model).Value; t = Notation.Split(b.Q("Find b from a tangent").Ask); var tan = Side(t[1]); var quad = Side(t[3]);
                double Gap(double x) => quad.At(n => n == "b" ? bb : n == "c" ? cc : x) - tan.At(_ => x); Close(Gap(1), 0, 1e-9, at + "h touches the line"); Is(Gap(0.99) > 0 && Gap(1.01) > 0, at + "and stays above it");
                var bend = b.Q("Tangent above or below the graph"); var road = Side(Notation.Split(b.Read("The road"))[1]); var cond = NumberLine.Read(Notation.Split(bend.Options[bend.Right])[1]); double mid = cond.Pieces.SelectMany(r => new[] { r.Low, r.High }).First(v => !double.IsInfinity(v));
                foreach (double x in new[] { mid - 1, mid + 1 }) Is(cond.Has(x) == Slope(road, x + 0.1) < Slope(road, x - 0.1), at + "concave down");
            }
            var w = new Bench("headlight-tangent", 5); var qb = w.Q("Find b from a tangent"); var qc = w.Q("Find c from a tangent"); double c0 = Expr.Read(qc.Reply.Model).Value, b0 = Expr.Read(qb.Reply.Model).Value; for (int i = 0; i < 2; i++) qb.Type(Exact.Num(b0 + 20)); qc.Type(Exact.Num(c0 - 20)); Is(qc.Got == 2, "c follows from a wrong b");
        });

        yield return ("factor-theorem-box: the blocks left over are the remainder, and the box can be packed", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("factor-theorem-box", seed); var e = b.E;
                for (int crate = 0; crate < 3; crate++)
                {
                    var f = Side(Notation.Split(b.Read("The blocks"))[1]); int good = 0;
                    for (int k = 5; k >= 1; k--)
                    {
                        b.Set("k", k).Wait(0.05); double left = f.At(_ => -k); if (crate < 2 || k > 2) { b.Record(); var row = e.Table.Rows.Last(); Close(row[2].Number, left, 1e-9, "f(−k)"); Close(row[3].Number, left, 1e-9, "blocks left over"); }
                        // The volume of all the blocks in the scene is f(x), for this size of x.
                        double x = 3, volume = e.Scene.Shapes.Take(4).Sum(s => Volume(s, 0.5, 0.035)); Close(volume, f.At(_ => x), 0.01, $"seed {seed}, x + {k}: the blocks add up to f(x)");
                        if (left != 0) { Is(!((LabSlider)e.Controls[1]).Visible(), "no strips to move yet"); continue; }
                        good++; if (good > 1) continue; var strips = (LabSlider)e.Controls[1]; for (int a = 1; a < strips.Max && !e.Message.StartsWith("The box is full"); a++) b.Set("a", a).Wait(0.05); Is(e.Message.StartsWith("The box is full"), $"seed {seed}: {e.Message}");
                        var p = NumbersList(e.Message.Split('=')[1].Split('.')[0].Replace("x + ", "")); foreach (double v in new[] { 0.3, 2, 5 }) Close((v + p[0]) * (v + p[1]) * (v + p[2]), f.At(_ => v), 1e-9, "the factors");
                    }
                    Is(good > 0, "one height fits"); if (crate < 2) b.Press("next").Wait(0.05);
                }
                b.AnswerAll(); Is(e.Percent == 100, "100%");
            }
        });
        yield return ("factor-theorem-box: remainders and factors are right by long division and by numbers", () =>
        {
            // Divides by a·x + b, one term at a time, as on paper.
            static double Rest(double[] p, double a, double c) { var q = p.ToArray(); for (int i = 0; i + 1 < q.Length; i++) q[i + 1] -= q[i] / a * c; return q[q.Length - 1]; }
            static double[] Terms(Expr f) { double A(double x) => f.At(_ => x); double d = A(0), s = (A(1) + A(-1)) / 2 - d, odd = (A(1) - A(-1)) / 2, two = (A(2) - A(-2)) / 2; double c3 = (two - 2 * odd) / 6; return new[] { c3, s, odd - c3, d }; }
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("factor-theorem-box", seed); string at = $"seed {seed}: ";
                var q = b.Q("Remainder theorem"); var t = Notation.Split(q.Ask); var by = Expr.Read(t[3]); Close(Expr.Read(q.Reply.Model).Value, Rest(Terms(Side(t[1])), 1, by.At(_ => 0)), 1e-9, at + "remainder");
                q = b.Q("Remainder for a divisor such as 2x − 1"); Close(Expr.Read(q.Reply.Model).Value, Rest(Terms(Side(Notation.Split(q.Ask)[1])), 2, -1), 1e-9, at + "remainder for 2x − 1");
                q = b.Q("The quadratic factor"); t = Notation.Split(q.Ask); var h = Side(t[3]); var one = Expr.Read(t[1]); var two = Expr.Read(q.Reply.Model); foreach (double x in new[] { -3.3, 0.7, 4.1 }) Close(one.At(_ => x) * two.At(_ => x), h.At(_ => x), 1e-9, at + "the factors");
                var roots = NumbersList(b.Q("Solve a cubic equation").Reply.Model.Replace("x = ", "")); Is(roots.Distinct().Count() == 3, at + "three roots"); for (int x = -9; x <= 9; x++) Is(Math.Abs(h.At(_ => x)) < 1e-9 == roots.Contains(x), $"{at}h({x})");
                q = b.Q("Find a coefficient"); t = Notation.Split(q.Ask); double k = Expr.Read(q.Reply.Model).Value, zero = -Expr.Read(t[1]).At(_ => 0); Close(Side(t[3]).At(n => n == "k" ? k : zero), 0, 1e-9, at + "k makes the remainder 0");
                q = b.Q("The sides of a box"); t = Notation.Split(q.Ask); var v = Side(t[1]); double side = Expr.Read(q.Reply.Model).At(_ => 0), height = Expr.Read(t[3]).At(_ => 0), other = v.At(_ => 0) / side / height; Is(side > other, at + "the longest side"); foreach (double x in new[] { 1.5, 6 }) Close((x + side) * (x + height) * (x + other), v.At(_ => x), 1e-9, at + "volume of the crate");
            }
        });
    }

    /// <summary>The volume of a set of boxes in block units, with the seams between them closed again.</summary>
    static double Volume(Shape s, double unit, double seam)
    { double sum = 0; for (int i = 0; i < s.Points.Length; i += 72) { double Span(int k) { double low = double.MaxValue, high = double.MinValue; for (int j = i + k; j < i + 72; j += 3) { low = Math.Min(low, s.Points[j]); high = Math.Max(high, s.Points[j]); } return (high - low) / unit + 2 * seam; } sum += Span(0) * Span(1) * Span(2); } return sum; }

    static List<V3> Pieces(Bench b) => b.E.Scene.Shapes.Take(16).Where((s, i) => i % 2 == 0 && s.Visible).Select(s => { double Span(int k) { var v = s.Points.Where((_, i) => i % 3 == k).ToArray(); return v.Max() - v.Min(); } return new V3(Span(0), Span(1), Span(2)); }).ToList();

    // ---- helpers for calculus
    /// <summary>The right side of an equation such as f(x) = 2x^2 + 1, without its ` signs.</summary>
    static Expr Side(string text) { string t = text.Replace("`", ""); int i = t.LastIndexOf('='); return Expr.Read(i < 0 ? t : t.Substring(i + 1)); }
    /// <summary>What stands after lim, and in col( ; …).</summary>
    static Expr Inside(string text)
    { string t = text.Replace("`", ""); int e = t.LastIndexOf('='); if (e >= 0) t = t.Substring(e + 1); t = t.Replace("lim_(h->0)", "").Trim(); if (t.StartsWith("col( ;")) t = t.Substring(6, t.Length - 7); return Expr.Read(t); }
    static double At(string text, double x, double h) => Inside(text).At(n => n == "h" ? h : x);
    static double Limit(string text, double x) => At(text, x, 1e-5);
}
