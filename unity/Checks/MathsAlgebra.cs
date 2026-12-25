// Tests of the Mathematics activities of the topic Algebra. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The pieces of mathematics in a text.</summary>
    static string[] AlgebraIn(string text) => Notation.Split(text).Where((_, i) => i % 2 == 1).ToArray();
    /// <summary>Left side minus right side of an equation, as a function of one letter.</summary>
    static Func<double, double> AlgebraSides(string equation, string letter = "x")
    {
        var p = equation.Split('='); Is(p.Length == 2, "one = sign in " + equation); Expr a = Expr.Read(p[0]), b = Expr.Read(p[1]);
        double At(string n, double x) => n == letter ? x : throw new Exception($"{n} in {equation}"); return x => a.At(n => At(n, x)) - b.At(n => At(n, x));
    }
    /// <summary>Every place in the range where the function is 0 or changes its sign, by trying many numbers. Nothing here knows algebra.</summary>
    static List<double> AlgebraZeros(Func<double, double> f, double from = -40, double to = 40, int steps = 16000)
    {
        var all = new List<double>(); double lx = from, ly = f(from), h = (to - from) / steps;
        for (int i = 1; i <= steps + 1; i++)
        {
            double x = from + h * i, y = f(x); if (Math.Abs(ly) < 1e-9) all.Add(lx);
            else if (Expr.Real(y) && Expr.Real(ly) && Math.Abs(y) >= 1e-9 && y > 0 != ly > 0 && Math.Abs(y - ly) < 100) { double a = lx, b = x; for (int k = 0; k < 60; k++) { double m = (a + b) / 2; if (f(m) > 0 == ly > 0) a = m; else b = m; } all.Add((a + b) / 2); }
            lx = x; ly = y;
        }
        return all;
    }
    static void AlgebraSameRoots(string at, List<double> found, string model, double off = 1e-6)
    { var m = Notation.Split(model)[0].Split(new[] { " or " }, StringSplitOptions.None).Select(p => Expr.Read(p.Substring(p.IndexOf('=') + 1)).Value).OrderBy(v => v).ToArray(); Is(m.Length == found.Count && m.Zip(found, (a, b) => Math.Abs(a - b) < off).All(ok => ok), $"{at}: {model}, but a search finds {string.Join(" ; ", found)}"); }

    public static IEnumerable<(string, Action)> MathsAlgebra()
    {
        yield return ("algebra-tiles: every floor can be laid in one shape only, and its zeros are right", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("algebra-tiles", seed); var shapes = new HashSet<string>();
                for (int round = 0; round < 3; round++)
                {
                    var tiles = NumbersList(b.E.Message.Split('.')[1]); int large = (int)tiles[0], strips = (int)tiles[1], small = (int)tiles[2]; var ways = new List<(int, int)>();
                    for (int r = 0; r <= 6; r++) for (int s = 0; s <= 6; s++) if (large * s + r == strips && r * s == small) ways.Add((r, s));
                    Is(ways.Count == 1 && large == 2 || ways.Count == 2 && ways[0].Item1 == ways[1].Item2 && large == 1, $"seed {seed} floor {round}: {ways.Count} ways"); Is(shapes.Add($"{large} {strips} {small}"), "the floors differ");
                    b.E.Record(); Is(b.E.Table.Rows.Count == round, "a floor with tiles left over must not be recorded"); Is(!b.E.Controls.First(c => c.Id == "zero").Visible(), "the second part opens too early");
                    b.Set("r", ways[^1].Item1).Set("s", ways[^1].Item2).Wait(0.1); Is(b.E.Message.StartsWith("Every tile"), b.E.Message);
                    if (seed <= 10) { b.Wait(2); Is(b.E.Scene.Props.Count(p => p.Visible) == large + strips + small, "all the tiles lie there"); double x = 2.7, area = 0; foreach (var p in b.E.Scene.Props.Where(p => p.Visible)) { var k = p["Tile"].Scale; area += k.X * k.Z; Is(p.At.Y < 0.01, "a tile is still in the air"); } Close(area, large * x * x + strips * x + small, 1e-6, "area"); Close(area, (large * x + ways[^1].Item1) * (x + ways[^1].Item2), 1e-6, "sides"); }
                    b.Press("zero"); var zeros = new List<double>(); for (double x = -6; x <= 3; x += 0.5) if (Math.Abs(large * x * x + strips * x + small) < 1e-9) zeros.Add(x);
                    b.Set("x", zeros[0]).Wait(0.1); if (zeros.Count == 2) { b.E.Record(); Is(b.E.Table.Rows.Count == round, "one zero is not enough"); b.Set("x", zeros[1]).Wait(0.1); }
                    b.Record(); var row = b.E.Table.Rows[round]; AlgebraSameRoots("table", zeros, row[2].Text.Trim('`')); Is(Expr.Same(Expr.Read(row[0].Text.Trim('`')), Expr.Read(row[1].Text.Trim('`'))), "factors");
                    if (round < 2) b.Press("next").Wait(0.1);
                }
            }
        });
        yield return ("algebra-tiles: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("algebra-tiles", seed); var ask = AlgebraIn(b.Q("Factors from the tiles").Ask); Is(Expr.Same(Expr.Read(ask[0]), Expr.Read(b.Q("Factors from the tiles").Reply.Model)), "factors");
                foreach (var c in new[] { "Solve by factors", "Don't divide by x", "Make one side zero first" }) { string e = AlgebraIn(b.Q(c).Ask).First(t => t.Contains('=')); AlgebraSameRoots($"seed {seed} {c}", AlgebraZeros(AlgebraSides(e)), b.Q(c).Reply.Model); }
                var wrong = b.Q("Find the mistake"); var last = AlgebraIn(wrong.Options[2]).Select(t => Expr.Read(t.Split('=')[1]).Value); var f = AlgebraSides(AlgebraIn(wrong.Options[0])[0]); Is(last.All(v => Math.Abs(f(v)) > 0.5), "Sipho's answers must both be wrong");
            }
        });
        yield return ("algebra-tiles: the grips do what the sliders do", () =>
        {
            var b = new Bench("algebra-tiles"); var s = b.E.Scene; var plane = s.Planes[0]; void Drag(string id, double x, double y) { var eye = plane.At(x, y) + new V3(0, 20, -6); s.Drag(id, eye, plane.At(x, y, 8) - eye); b.Wait(0.1); }
            Drag("corner", 2.7 + 4.2, 2.7 + 2.9); Is(((LabSlider)b.E.Controls[0]).Value == 4 && ((LabSlider)b.E.Controls[1]).Value == 3, "corner");
        });
        yield return ("roots-and-water-level: all four kinds can be found, and only the right name is recorded", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("roots-and-water-level", seed); var kinds = ((LabChoice)b.E.Controls.First(c => c.Id == "say")).Options; var seen = new HashSet<int>(); b.E.Record(); Is(b.E.Table.Rows.Count == 0, $"seed {seed}: the start must not be right already");
                for (double k = -6; k <= 9; k += 0.25)
                {
                    b.Set("k", k); var f = AlgebraSides(b.Read("Equation").Trim('`')); var roots = AlgebraZeros(f, -12, 12, 2400); double delta = NumbersIn(b.Read("`Delta = b^2 - 4ac`")).x;
                    // The kind of roots from the roots themselves: with a = 1 and quarters in c, a rational root is a whole number of quarters.
                    bool Neat(double x) => Math.Abs(x * 4 - Math.Round(x * 4)) < 1e-5; int kind = roots.Count == 0 ? 3 : roots.Count == 1 ? 2 : Neat(roots[0]) && Neat(roots[1]) ? 0 : 1;
                    Is(kind == 3 ? delta < 0 : kind == 2 ? delta == 0 : delta > 0, $"seed {seed}, k = {k}: Delta is {delta} with {roots.Count} roots"); if (roots.Count == 2) Close(roots[1] - roots[0], Math.Sqrt(delta), 1e-5, "distance between the shores");
                    if (seen.Contains(kind)) continue; int rows = b.E.Table.Rows.Count; b.Pick("say", kinds[(kind + 1) % 4]); b.E.Record(); Is(b.E.Table.Rows.Count == rows, "a wrong name was recorded"); b.Pick("say", kinds[kind]); b.Record(); seen.Add(kind);
                }
                Is(seen.Count == 4, $"seed {seed}: {seen.Count} kinds"); b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("roots-and-water-level: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("roots-and-water-level", seed); string at = "seed " + seed;
                var one = AlgebraIn(b.Q("Calculate the discriminant").Ask); var f = AlgebraSides(one[1]); double a = (f(1) + f(-1)) / 2 - f(0), half = (f(1) - f(-1)) / 2, delta = Expr.Read(b.Q("Calculate the discriminant").Reply.Model).Value; var zeros = AlgebraZeros(f);
                Close(Math.Pow((zeros[1] - zeros[0]) * a, 2), delta, 1e-4, at + ": Delta from the roots"); Is(b.Q("Nature from the discriminant").Options[b.Q("Nature from the discriminant").Right].EndsWith("irrational") && Math.Abs(Math.Sqrt(delta) - Math.Round(Math.Sqrt(delta))) > 1e-6, at + ": nature"); Close(half, -(zeros[0] + zeros[1]) * a, 1e-5, "b");
                AlgebraSameRoots(at, AlgebraZeros(AlgebraSides(AlgebraIn(b.Q("The quadratic formula").Ask)[1])), b.Q("The quadratic formula").Reply.Model, 0.00501);
                var under = Expr.Read(AlgebraIn(b.Q("Roots that are not real").Ask)[0].Split('=')[1].Replace("+-", "+")); var not = NumberLine.Read(b.Q("Roots that are not real").Reply.Model); for (double k = -3.03; k < 14; k += 0.1) Is(not.Has(k) == !Expr.Real(under.At(_ => k)), $"{at}: not real at {k}");
                string two = AlgebraIn(b.Q("Values of k for two real roots").Ask)[1]; var g = Expr.Read(two.Split('=')[0]); var many = NumberLine.Read(b.Q("Values of k for two real roots").Reply.Model); for (int k = -9; k < 9; k++) Is(many.Has(k) == (AlgebraZeros(x => g.At(_ => x) - k, -12, 12, 2400).Count == 2), $"{at}: two roots at k = {k}");
                string same = AlgebraIn(b.Q("Values of k for equal roots").Ask)[1]; var h = Expr.Read(same.Split('=')[0]); foreach (var part in b.Q("Values of k for equal roots").Reply.Model.Split(new[] { " or " }, StringSplitOptions.None)) { double k = Expr.Read(part.Split('=')[1]).Value; double least = Enumerable.Range(-4000, 8001).Min(i => h.At(n => n == "k" ? k : i / 100.0)); Close(least, 0, 1e-9, at + ": the graph touches the axis"); }
            }
        });
        yield return ("roots-and-water-level: the water stands in the scene where the numbers say", () =>
        {
            var b = new Bench("roots-and-water-level", 5); var s = b.E.Scene; var plane = s.Planes[0]; var eye = plane.At(0, 2) + new V3(0, 0, -20); s.Drag("pull", eye, plane.At(5.4, 4.1, 8) - eye); b.Wait(0.2); Close(((LabSlider)b.E.Controls[0]).Value, 4, 1e-9, "the grip");
            var roots = AlgebraZeros(AlgebraSides(b.Read("Equation").Trim('`'))); var names = s.Signs.Where(x => x.Visible && x.Text.StartsWith("`x =")).Select(x => NumbersIn(x.Text).x).OrderBy(x => x).ToArray(); Is(names.Length == 2, "two shores"); for (int i = 0; i < 2; i++) Close(names[i], roots[i], 0.006, "shore");
        });
    }
}
