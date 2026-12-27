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
                var b = new Bench("headlight-tangent", seed); var e = b.E; var slider = (LabSlider)e.Controls[0]; var road = Side(Notation.Split(b.Read("Road"))[1]); var plane = e.Scene.Planes[0];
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
                q = b.Q("f(a) and f′(a) from a tangent"); t = Notation.Split(q.Ask); var ray = Side(t[1]); double spot = Side(t[5]).Value; string Got(int i) => q.Gaps.All[i].Options[q.Gaps.All[i].Right].Replace("`", ""); Close(Expr.Read(Got(0)).Value, ray.At(_ => spot), 1e-9, at + "f(a)"); Close(Expr.Read(Got(1)).Value, ray.At(_ => 1) - ray.At(_ => 0), 1e-9, at + "f′(a)");
                q = b.Q("Where the tangent is horizontal"); var f2 = Side(Notation.Split(q.Ask)[1]); var roots = NumbersList(q.Reply.Model.Replace("x = ", "")); Is(roots.Count == 2 && roots[0] != roots[1], at + "two places");
                for (int x = -12; x <= 12; x++) Is(Math.Abs(Slope(f2, x)) < 1e-5 == roots.Contains(x), $"{at}level at {x}");
                q = b.Q("Tangent with a given gradient"); t = Notation.Split(q.Ask); var g = Side(t[1]); double m = Slope(Side(t[3]), 0); var p = NumbersIn(q.Reply.Model); Close(g.At(_ => p.x), p.y, 1e-9, at + "on the graph"); Close(Slope(g, p.x), m, 1e-5, at + "parallel");
                double bb = Expr.Read(b.Q("Find b from a tangent").Reply.Model).Value, cc = Expr.Read(b.Q("Find c from a tangent").Reply.Model).Value; t = Notation.Split(b.Q("Find b from a tangent").Ask); var tan = Side(t[1]); var quad = Side(t[3]);
                double Gap(double x) => quad.At(n => n == "b" ? bb : n == "c" ? cc : x) - tan.At(_ => x); Close(Gap(1), 0, 1e-9, at + "h touches the line"); Is(Gap(0.99) > 0 && Gap(1.01) > 0, at + "and stays above it");
                var bend = b.Q("Tangent above or below the graph"); var road = Side(Notation.Split(b.Read("Road"))[1]); var cond = NumberLine.Read(Notation.Split(bend.Options[bend.Right])[1]); double mid = cond.Pieces.SelectMany(r => new[] { r.Low, r.High }).First(v => !double.IsInfinity(v));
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
                    var f = Side(Notation.Split(b.Read("Blocks"))[1]); int good = 0;
                    for (int k = (int)((LabSlider)e.Controls[0]).Max; k >= 1; k--)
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
        foreach (var more in new[] { MathsCalculusCoaster(), MathsCalculusDrone(), MathsCalculusBoxAndCone() }) foreach (var x in more) yield return x;
    }

    // ---- cubic-coaster
    static IEnumerable<(string, Action)> MathsCalculusCoaster()
    {
        yield return ("cubic-coaster: each track can be built from its points alone", () =>
        {
            double[] fronts = { -2, -1, -0.5, -0.25, 0.25, 0.5, 1, 2 };
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("cubic-coaster", seed); var e = b.E;
                for (int round = 0; round < 3; round++)
                {
                    var at = e.Scene.Signs.Where(s => s.Visible && s.Text.Length > 2 && "ABCD".Contains(s.Text[0]) && s.Text[1] == '`').OrderBy(s => s.Text[0]).Select(s => NumbersIn(s.Text)).ToArray(); int n = e.Table.Rows.Count; e.Record(); Is(e.Table.Rows.Count == n, "not solved at the start");
                    // Only the points that the learner sees are used here.
                    double[] roots; double y, x;
                    if (round == 0) { Is(at.Length == 4, "four points"); roots = at.Take(3).Select(p => p.x).ToArray(); (x, y) = at[3]; }
                    else if (round == 1) { Is(at.Length == 3, "three points"); roots = new[] { at[0].x, at[0].x, at[1].x }; (x, y) = at[2]; }
                    else { Is(at.Length == 2, "two points"); (x, y) = at[1]; roots = new[] { at[0].x, at[0].x, at[0].x + 1.5 * (x - at[0].x) }; }
                    double a = y / roots.Aggregate(1.0, (v, r) => v * (x - r)); int i = Array.FindIndex(fronts, v => Math.Abs(v - a) < 1e-9); Is(i >= 0, $"seed {seed} track {round + 1}: a = {a}");
                    b.Set("a", i).Set("p", roots[0]).Set("q", roots[1]).Set("r", roots[2]).Wait(0.1).Record(); double F(double v) => a * roots.Aggregate(1.0, (w, r) => w * (v - r));
                    var turns = NumbersList(e.Table.Rows[round][3].Text); Is(turns.Count == 4, "two turning points"); for (int k = 0; k < 4; k += 2) { Close(F(turns[k]), turns[k + 1], 0.06, "on the graph"); Close((F(turns[k] + 0.01) - F(turns[k] - 0.01)) / 0.02, 0, 0.1, "level"); if (round == 2) Is(at.Any(p => Math.Abs(p.x - turns[k]) < 0.01), "a given turning point"); }
                    if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(e.Percent == 100, "100%");
            }
        });
        yield return ("cubic-coaster: turning points, inflection and roots are right by searching", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("cubic-coaster", seed); string at = $"seed {seed}: "; var f = Side(Notation.Split(b.Q("Local minimum").Ask)[1]); double F(double x) => f.At(_ => x); var low = NumbersIn(b.Q("Local minimum").Reply.Model);
                Close(F(low.x), low.y, 1e-9, at + "on the graph"); Is(F(low.x - 0.01) > low.y && F(low.x + 0.01) > low.y, at + "a minimum");
                double mid = Expr.Read(b.Q("Point of inflection").Reply.Model).Value; double Bow(double x) => F(x + 0.1) + F(x - 0.1) - 2 * F(x); Close(Bow(mid), 0, 1e-9, at + "inflection"); var cup = NumberLine.Read(b.Q("Where a graph is concave up").Reply.Model); for (double x = -7.03; x < 7; x += 0.31) Is(cup.Has(x) == Bow(x) > 0, $"{at}concave up at {x}");
                // Count the roots of f(x) = k by the changes of sign.
                var three = NumberLine.Read(b.Q("Values of k for three roots").Reply.Model); for (int k = -40; k <= 40; k++) { int cuts = 0; for (double x = -12.013; x < 12; x += 0.05) if (F(x) - k > 0 != F(x + 0.05) - k > 0) cuts++; bool end = three.Pieces.Any(p => p.Low == k || p.High == k); if (end) Is(!three.Has(k), at + "end points"); else Is(three.Has(k) == (cuts == 3), $"{at}k = {k} gives {cuts}"); }
                var level = b.Q("A level point of inflection"); var g3 = Side(Notation.Split(level.Ask)[1]); double z = Side(Notation.Split(level.Ask)[7]).Value; double L(double x) => g3.At(_ => x); Close((L(z + 0.001) - L(z - 0.001)) / 0.002, 0, 1e-5, at + "level"); Is(L(z + 0.1) > L(z) && L(z - 0.1) < L(z), at + "it does not turn"); Is(level.Options[level.Right].StartsWith("A point of inflection"), "the option");
                var q = b.Q("Equation of a cubic graph"); var g = Side(q.Reply.Model); var points = NumbersList(q.Ask); for (int i = 0; i < 8; i += 2) Close(g.At(_ => points[i]), points[i + 1], 1e-9, at + "the graph goes through the points");
            }
            var c = new Bench("cubic-coaster", 4); var one = c.Q("Point of inflection"); var two = c.Q("Where a graph is concave up"); one.Type("7"); one.Type("7"); two.Type("x > 7"); Is(two.Got == 2, "concavity follows from a wrong point of inflection");
        });
    }

    // ---- three-graphs
    static IEnumerable<(string, Action)> MathsCalculusDrone()
    {
        yield return ("three-graphs: the graph of the gradients makes the drone follow the plan", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("three-graphs", seed); var e = b.E; double Slope(double t) { b.Set("t", t).Wait(0.02); return NumbersIn(b.Read("Gradient of the tangent")).x; } double Plan(double t) { b.Set("t", t).Wait(0.02); return NumbersIn(b.Read("Planned height")).x; }
                for (int flight = 0; flight < 3; flight++)
                {
                    // Read the gradients with the slider, as a learner does.
                    var zeros = Enumerable.Range(0, 9).Select(i => i / 2.0).Where(t => Math.Abs(Slope(t)) < 1e-9).ToArray(); Is(zeros.Length == 2, $"seed {seed}: {zeros.Length} times with velocity 0"); double mid = (zeros[0] + zeros[1]) / 2, most = Slope(mid);
                    foreach (double t in new[] { 0.5, 1.5, 3.5 }) Close((Plan(t + 0.05) - Plan(t - 0.05)) / 0.1, Slope(t), 0.12, "the gradient is that of the height graph");
                    int n = e.Table.Rows.Count; e.Record(); Is(e.Table.Rows.Count == n, "not solved at the start"); b.Set("t1", zeros[0]).Set("t2", zeros[1]).Set("peak", most).Press("play").Wait(2.4); var drone = e.Scene.Props.First(p => p.Model.Name == "CalculusDrone"); double height = drone.At.Y / e.Scene.Planes[0].UnitY, time = NumbersIn(b.Read("Time")).x; Close(height, Plan(time), 0.15, $"seed {seed}: the drone is on the plan");
                    b.Record(); if (flight < 2) b.Press("next").Wait(0.05);
                }
                b.AnswerAll(); Is(e.Percent == 100, "100%");
            }
        });
        yield return ("three-graphs: velocity, acceleration and the graph of f′ are right by numbers", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("three-graphs", seed); string at = $"seed {seed}: "; var q = b.Q("Velocity at one time"); var parts = Notation.Split(q.Ask); var s = Side(parts[1]); double S(double t) => s.At(_ => t); const double h = 1e-3; double V(double t) => (S(t + h) - S(t - h)) / (2 * h); double A(double t) => (S(t + h) + S(t - h) - 2 * S(t)) / h / h;
                double when = Side(parts[7]).Value; Close(Expr.Read(q.Reply.Model).Value, V(when), 1e-4, at + "velocity"); Close(Expr.Read(b.Q("Acceleration at one time").Reply.Model).Value, A(when), 1e-4, at + "acceleration"); for (double t = 0; t <= 4; t += 0.1) Is(S(t) > 0, at + "the drone stays above the ground");
                var down = NumberLine.Read(b.Q("When does the drone go down").Reply.Model); for (double t = 0.035; t < 4; t += 0.11) Is(down.Has(t) == S(t + 0.01) < S(t - 0.01), $"{at}down at {t}"); double least = Enumerable.Range(0, 401).OrderBy(i => V(i / 100.0)).First() / 100.0; Close(Expr.Read(b.Q("When is the velocity least").Reply.Model).Value, least, 0.011, at + "least velocity");
                // Add up the graph of f′ that is in the scene to find f, and look for its maximum.
                q = b.Q("Read a turning point from the graph of f′"); q.Show(); b.Wait(0.1); var low = b.E.Scene.Planes[1]; Is(low.TextX(1) == "2", at + "1 on the plane is 2 on the axis"); var shown = low.Seen(); double curve(double x) => shown(x / 2); double F(double x) { double sum = 0; for (int i = 0; i < 400; i++) sum += curve(x * (i + 0.5) / 400) * x / 400; return sum; }
                double top = Expr.Read(q.Reply.Model).Value; Is(F(top) > F(top - 0.1) && F(top) > F(top + 0.1), at + "a local maximum"); var other = b.Q("Where f increases or decreases"); bool up = other.Ask.Contains("INCREASE"); var where = NumberLine.Read(other.Reply.Model); foreach (double z in new[] { where.Pieces[0].Low, where.Pieces[0].High }) Is(z >= 1 && z <= 7 && curve(z - 0.5) * curve(z + 0.5) < 0, at + "the sign changes inside the window"); for (double x = -0.95; x < 8; x += 0.3) Is(where.Has(x) == (up ? F(x + 0.01) > F(x - 0.01) : F(x + 0.01) < F(x - 0.01)), $"{at}f at {x}");
            }
            var c = new Bench("three-graphs", 3); var draw = c.E.Questions[0]; draw.CheckDrawing(); Is(!draw.Closed && draw.Codes.Count == 0, "no try is lost before Show me"); draw.Show(); c.Wait(0.1).Set("t1", 1).Set("t2", 3); draw.CheckDrawing(); Is(draw.Codes.Count == 1 && draw.Codes[0].EndsWith("velocity"), "a wrong turning point is marked");
        });
    }
    /// <summary>The graph that the plane shows now.</summary>
    static Func<double, double> Seen(this Plane p) { var d = (List<Drawn>)typeof(Plane).GetField("things", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(p); return d.OfType<Curve>().Single(c => c.Visible).F; }

    // ---- fold-a-box and filling-cone
    static IEnumerable<(string, Action)> MathsCalculusBoxAndCone()
    {
        yield return ("fold-a-box: the table shows the best cut, and the box in the scene has the volume that it gives", () =>
        {
            foreach (int side in new[] { 12, 18, 24, 30 })
            {
                var b = new Bench("fold-a-box", side); var e = b.E; b.Pick("sheet", side + " cm").Wait(0.1); e.Record(); Is(e.Table.Rows.Count == 0, "a flat sheet can't be measured"); for (double x = side / 6.0 - 1; x <= side / 6.0 + 1; x += 0.5) b.Set("x", x).Press("fold").Wait(0.1).Record();
                var best = e.Table.Rows.OrderByDescending(r => r[3].Number).First(); Close(best[1].Number, side / 6.0, 1e-9, "the best cut"); Is(e.Graph() != null, "the graph");
                // Fold it, and measure the metal: as wide as the floor with its walls, and as high as the cut.
                b.Set("x", side / 6.0).Press("fold").Wait(3); var metal = e.Scene.Shapes[0]; double Span(int k) { var v = metal.Points.Where((_, i) => i % 3 == k).ToArray(); return (v.Max() - v.Min()) / 0.2; } Close(Span(0), side * 2 / 3.0, 0.02, "width"); Close(Span(1), side / 6.0, 0.02, "height");
                b.Press("fold").Wait(3); Close(Span(0), side, 0.02, "the flat sheet"); b.Set("x", 0.5).Press("fold").Wait(0.1).Record(); b.AnswerAll(); Is(e.Percent == 100, "100%");
            }
        });
        yield return ("fold-a-box: the answers are right by trying all cuts", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("fold-a-box", seed); string at = $"seed {seed}: "; double Best(double l, double w) => Enumerable.Range(1, (int)(w * 50) - 1).Select(i => i / 100.0).OrderByDescending(x => x * (l - 2 * x) * (w - 2 * x)).First();
                var rule = Expr.Read(b.Q("Conjecture for the best cut").Reply.Model); foreach (double s in new[] { 12.0, 21, 30 }) Close(rule.At(_ => s), Best(s, s), 0.011, at + "the rule");
                var q = b.Q("Volume in terms of x"); double side = NumbersIn(q.Ask).x; var v = Expr.Read(q.Reply.Model); foreach (double x in new[] { 1, 4.5 }) Close(v.At(_ => x), x * Math.Pow(side - x - x, 2), 1e-9, at + "volume");
                q = b.Q("The best cut for a rectangle"); var n = NumbersList(q.Ask); double cut = Expr.Read(q.Reply.Model).Value; Close(cut, Best(n[0], n[1]), 0.011, at + "the best cut"); Close(Expr.Read(b.Q("The largest volume").Reply.Model).Value, cut * (n[0] - 2 * cut) * (n[1] - 2 * cut), 1e-9, at + "the largest volume"); var given = Side(Notation.Split(q.Ask)[1]); Close(given.At(_ => 1.3), 1.3 * (n[0] - 2.6) * (n[1] - 2.6), 1e-6, at + "the formula in the question");
                var proof = b.Q("Prove the conjecture").Steps; double V(int line, double x, double s) => Side(proof.Lines[line]).At(m => m == "s" ? s : x); foreach (var (x, s) in new[] { (1.2, 9.0), (3, 17) }) { double V0(double k) => k * (s - 2 * k) * (s - 2 * k); Close(V(1, x, s), V0(x), 1e-9, "V"); Close(V(2, x, s), (V0(x + 1e-4) - V0(x - 1e-4)) / 2e-4, 1e-4, "V′"); Is(Math.Abs(Side(proof.Extra[0]).At(m => m == "s" ? s : x) - V(2, x, s)) > 0.1 && Math.Abs(Side(proof.Extra[1]).At(m => m == "s" ? s : x) - V0(x)) > 0.1, "the extra lines are wrong"); Close((6 * x - s) * (2 * x - s), V(2, x, s), 1e-9, "factors"); }
            }
            var w = new Bench("fold-a-box", 7); var one = w.Q("The best cut for a rectangle"); var two = w.Q("The largest volume"); var size = NumbersList(one.Ask); one.Type("1"); one.Type("1"); two.Type(Exact.Num((size[0] - 2) * (size[1] - 2))); Is(one.Got == 0 && two.Got == 2, "the volume follows from a wrong cut");
        });
        yield return ("least-metal-can: the best cans are as high as they are wide, and the unrolled metal has the area that the table gives", () =>
        {
            foreach (int volume in new[] { 200, 340, 500 })
            {
                var b = new Bench("least-metal-can", volume); var e = b.E; b.Pick("can", volume + " cm³"); for (double r = 2.6; r <= 5.05; r += 0.1) { if (e.Table.Rows.Count == 20) e.DeleteRow(0); b.Set("r", r).Record(); }
                var best = e.Table.Rows.OrderBy(r => r[3].Number).First(); Close(best[2].Number / best[1].Number, 2, 0.12, "h = 2r"); Close(Math.PI * best[1].Number * best[1].Number * best[2].Number, volume, 1e-6, "the volume stays the same");
                b.Set("r", best[1].Number).Press("roll").Wait(4); double Area(Shape s) { double sum = 0; V3 P(int i) => new V3(s.Points[i * 3], s.Points[i * 3 + 1], s.Points[i * 3 + 2]); for (int i = 0; i < s.Triangles.Length; i += 3) sum += V3.Cross(P(s.Triangles[i + 1]) - P(s.Triangles[i]), P(s.Triangles[i + 2]) - P(s.Triangles[i])).Length / 2; return sum / 0.36 / 0.36; }
                Close(Area(e.Scene.Shapes[0]) + Area(e.Scene.Shapes[1]), best[3].Number, 2, "the metal in the scene"); b.Press("roll").Wait(4); Close(Area(e.Scene.Shapes[0]) + Area(e.Scene.Shapes[1]), best[3].Number, 2, "and rolled up"); b.Pick("view", "The graph").Wait(0.1); b.AnswerAll(); Is(e.Percent == 100, "100%");
            }
        });
        yield return ("least-metal-can: the answers are right by trying all sizes", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("least-metal-can", seed); string at = $"seed {seed}: "; double v = NumbersIn(b.Q("Height in terms of r").Ask).x; var h = Expr.Read(b.Q("Height in terms of r").Reply.Model); var s = Expr.Read(b.Q("Surface area in terms of r").Reply.Model);
                foreach (double r in new[] { 2.2, 5 }) { double high = h.At(_ => r); Close(Math.PI * r * r * high, v, 1e-6, at + "volume"); Close(s.At(_ => r), 2 * Math.PI * r * r + 2 * Math.PI * r * high, 1e-6, at + "area"); }
                double least = Enumerable.Range(100, 1000).Select(i => i / 100.0).OrderBy(r => s.At(_ => r)).First(); Close(Expr.Read(b.Q("The radius with the least metal").Reply.Model).Value, least, 0.011, at + "the best radius");
                double hold = NumbersIn(b.Q("An open tank with a square floor").Ask).x; double Metal(double x) => x * x + 4 * x * (hold / x / x); double wide = Enumerable.Range(50, 1000).Select(i => i / 100.0).OrderBy(Metal).First(); Close(Expr.Read(b.Q("An open tank with a square floor").Reply.Model).Value, wide, 0.011, at + "the open tank");
                var cost = b.Q("The cost of the metal"); Close(NumbersIn(cost.Reply.Model.Replace("R", "")).x, Metal(wide) * NumbersIn(cost.Ask.Split('R')[1]).x, 0.5, at + "cost");
            }
        });
        yield return ("filling-cone: a learner can stop the tap at the marks, and the gradient is the area of the surface", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("filling-cone", seed); var e = b.E; b.Press("tap").Wait(0.1).Press("tap"); Is(e.Message.StartsWith("Too early"), e.Message);
                for (int i = 0; i < 3; i++)
                {
                    double mark = NumbersIn(e.Scene.Signs.First(s => s.Visible && s.Text.StartsWith("stop at")).Text).x; b.Press("tap").Until(() => NumbersIn(b.Read("Depth")).x >= mark, 60).Wait(0.12).Press("tap"); Is(e.Message.StartsWith("Well stopped"), $"seed {seed}: {e.Message}"); b.Wait(1).Record(); var row = e.Table.Rows.Last(); double h = row[0].Number, v = row[1].Number; Close(h, mark, 1e-9, "the depth");
                    // The water in the scene is a cone: its surface has this area, and V = 1/3 of area times depth.
                    var water = e.Scene.Shapes.First(s => s.Colour == "3B9BD9"); double r = water.Points.Where((_, k) => k % 3 == 0).Max() / 0.995 / 0.85; Close(Math.PI * r * r, row[2].Number, 0.05, "the area of the surface"); Close(v, Math.PI * r * r * h / 3, 0.05, "the volume"); b.Set("h", h < 5.5 ? h + 0.5 : h - 0.5); double more = NumbersIn(b.Read("Volume")).x; Is(more != v, "the slider changes the depth"); Close(row[3].Number, 3 * v / h, 0.05, "dV/dh of a cone is 3V/h");
                    if (i < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(e.Percent == 100, "100%");
            }
        });
        yield return ("filling-cone: the rates are right by numbers", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("filling-cone", seed); string at = $"seed {seed}: "; var q = b.Q("The radius in terms of the depth"); var n = NumbersList(q.Ask); var r = Expr.Read(q.Reply.Model); Close(r.At(_ => n[0]), n[1], 1e-9, at + "a full tank"); Close(r.At(_ => 0), 0, 1e-9, at + "an empty tank");
                var v = Expr.Read(b.Q("The volume in terms of the depth").Reply.Model); foreach (double h in new[] { 1.5, 4 }) { double sum = 0; for (int i = 0; i < 2000; i++) { double x = r.At(_ => h * (i + 0.5) / 2000); sum += Math.PI * x * x * h / 2000; } Close(v.At(_ => h), sum, 1e-4, at + "the volume as thin layers"); }
                q = b.Q("Rate of change of the volume"); double deep = NumbersIn(q.Ask.Split(new[] { "water is" }, StringSplitOptions.None)[1]).x, rate = Expr.Read(q.Reply.Model).Value; Close(rate, (v.At(_ => deep + 0.001) - v.At(_ => deep - 0.001)) / 0.002, 1e-4, at + "dV/dh"); Is(q.Reply.Judge(Exact.Num(rate, 3)).Is == Judged.Wrong, "a decimal number is not in terms of π");
                q = b.Q("Average rate"); var dam = Side(Notation.Split(q.Ask)[1]); double D(double t) => dam.At(_ => t); Close(Expr.Read(q.Reply.Model).Value, (D(2) - D(0)) / 2, 1e-9, at + "average"); q = b.Q("Rate at one moment"); double when = Side(Notation.Split(q.Ask)[1]).Value; Close(Expr.Read(q.Reply.Model).Value, (D(when + 0.01) - D(when - 0.01)) / 0.02, 1e-6, at + "rate at one moment");
                double most = Enumerable.Range(0, 601).OrderByDescending(i => D(i / 100.0)).First() / 100.0; Close(Expr.Read(b.Q("When is the dam fullest").Reply.Model).Value, most, 1e-9, at + "fullest"); var sign = b.Q("A negative rate"); Close(NumbersList(sign.Ask.Replace("V'(6)", "")).First(), (D(6) - D(5.999)) / 0.001, 0.01, at + "V′(6)");
            }
            var c = new Bench("filling-cone", 2); var own = c.Q("The volume in terms of the depth"); var next = c.Q("Rate of change of the volume"); own.Type("5h^3"); own.Type("5h^3"); double d = NumbersIn(next.Ask.Split(new[] { "water is" }, StringSplitOptions.None)[1]).x; next.Type(Exact.Num(15 * d * d)); Is(next.Got == 3, "the rate follows from a wrong formula");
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
