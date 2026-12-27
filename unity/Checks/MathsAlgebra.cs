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
                    b.Set("k", k); var f = AlgebraSides(b.Read("Equation").Trim('`')); var roots = AlgebraZeros(f, -12, 12, 480); double delta = NumbersIn(b.Read("`Delta = b^2 - 4ac`")).x;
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
            var b = new Bench("roots-and-water-level", 5); var s = b.E.Scene; var plane = s.Planes[0]; var eye = plane.At(0, 2) + new V3(0, 0, -20); s.Drag("pull", eye, plane.At(-5.4, 4.1, 8) - eye); b.Wait(0.2); Close(((LabSlider)b.E.Controls[0]).Value, 4, 1e-9, "the grip");
            var roots = AlgebraZeros(AlgebraSides(b.Read("Equation").Trim('`'))); var names = s.Signs.Where(x => x.Visible && x.Text.StartsWith("`x =")).Select(x => NumbersIn(x.Text).x).OrderBy(x => x).ToArray(); Is(names.Length == 2, "two shores"); for (int i = 0; i < 2; i++) Close(names[i], roots[i], 0.006, "shore");
        });
        yield return ("tunnel-inequality: a wrong colour stops the test at a place that proves it, and the right one passes", () =>
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var b = new Bench("tunnel-inequality", seed); var part = (LabChoice)b.E.Controls.First(c => c.Id == "part"); var ends = (LabChoice)b.E.Controls.First(c => c.Id == "ends");
                for (int round = 0; round < 3; round++)
                {
                    string text = b.Read("Where is this true?").Trim('`'), op = text.Contains("<=") ? "<=" : ">"; var sides = text.Split(new[] { op }, StringSplitOptions.None); var f = Expr.Read(sides[0]); double h = Expr.Read(sides[1]).Value;
                    bool True(double x) { double v = f.At(_ => x); return op == ">" ? v > h + 1e-9 : v <= h + 1e-9; }
                    var edges = new List<double>(); for (double x = -6.5; x <= 6.5; x += 0.5) if (Math.Abs(f.At(_ => x) - h) < 1e-9) edges.Add(x); Is(edges.Count == 2, $"seed {seed}: {text}"); bool between = True((edges[0] + edges[1]) / 2), full = True(edges[0]);
                    for (double x = -7; x <= 7; x += 0.25) if (True(x)) Is(f.At(_ => x) > 0.3, $"seed {seed}: the height is {f.At(_ => x)} at {x} in {text}");
                    b.E.Record(); Is(b.E.Table.Rows.Count == round, "not tested yet"); b.Set("p", edges[0]).Set("q", edges[1]);
                    if (seed <= 12) foreach (var (i, j) in new[] { (between ? 1 : 0, full ? 1 : 0), (between ? 0 : 1, full ? 0 : 1) })
                    {
                        b.Pick("part", part.Options[i]).Pick("ends", ends.Options[j]).Press("test").Wait(7); string say = b.E.Message; b.E.Record(); Is(b.E.Table.Rows.Count == round, "a wrong answer was recorded");
                        double x = NumbersIn(say.Split('`')[1]).x, v = f.At(_ => x); Is(NumbersList(say).Any(n => Math.Abs(n - v) < 0.001), $"seed {seed}: the height at {x} is {v}, but: {say}");
                        bool painted = Math.Abs(x - edges[0]) < 1e-9 || Math.Abs(x - edges[1]) < 1e-9 ? j == 1 : (x > edges[0] && x < edges[1]) == (i == 0); Is(painted != True(x), $"seed {seed}: {x} is not a reason: {say}");
                    }
                    b.Pick("part", part.Options[between ? 0 : 1]).Pick("ends", ends.Options[full ? 1 : 0]).Press("test"); for (int i = 0; i < 130; i++) b.E.Step(0.05); b.Record(); var line = NumberLine.Read(AlgebraIn(b.E.Table.Rows[round][1].Text).Aggregate((x, y) => x + " or " + y)); var set = NumberLine.Read("x ∈ " + b.E.Table.Rows[round][2].Text.Trim('`').Replace("oo", "∞").Replace("∪ ", "or x ∈ "));
                    for (double x = -9; x <= 9; x += 0.25) Is(line.Has(x) == True(x) && set.Has(x) == True(x), $"seed {seed}: the table at {x}"); if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("tunnel-inequality: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("tunnel-inequality", seed);
                foreach (var c in new[] { "On or under the x-axis", "A square on one side", "Don't divide an inequality by x", "A negative number in front", "Colour the number line" })
                {
                    var q = b.Q(c); string text = AlgebraIn(q.Ask).First(t => t.Contains('<') || t.Contains('>')), op = new[] { "<=", ">=", "<", ">" }.First(o => text.Contains(o)); var s = text.Split(new[] { op }, StringSplitOptions.None); Expr l = Expr.Read(s[0]), r = Expr.Read(s[1]); if (q.Check != null) q.Solve();
                    var set = NumberLine.Read(q.Reply?.Model ?? AlgebraIn(b.E.Formula()).Aggregate((x, y) => x + " or " + y));
                    for (int i = -40; i <= 40; i++) { double x = i / 4.0, d = l.At(_ => x) - r.At(_ => x); bool yes = op == "<=" ? d <= 0 : op == ">=" ? d >= 0 : op == "<" ? d < 0 : d > 0; Is(set.Has(x) == yes, $"seed {seed}: {text} at {x}"); }
                }
                var pick = b.Q("Interval notation"); var want = NumberLine.Read(AlgebraIn(pick.Ask).Aggregate((x, y) => x + " or " + y)); var got = NumberLine.Read("x ∈ " + pick.Options[pick.Right].Trim('`').Replace("oo", "∞").Replace("∪ ", "or x ∈ ")); for (int i = -20; i <= 20; i++) Is(want.Has(i / 2.0) == got.Has(i / 2.0), "interval notation");
            }
        });
        yield return ("power-blocks: the boxes in the scene are the powers in the formula, and every order has one answer", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("power-blocks", seed);
                var order = NumbersList(System.Text.RegularExpressions.Regex.Replace(b.E.Message.Substring(8), @"2\^", " ")); int n = (int)order[0], row = (int)order[1], layers = (int)order[2]; Is(n - row - layers >= 1 && n - row - layers <= 3, "a depth that the slider has"); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "too early");
                b.Set("a", row).Set("c", layers).Set("b", n - row - layers).Wait(0.1); Is(b.Read("Boxes") == Exact.Num(Math.Pow(2, n)), $"seed {seed}: {b.Read("Boxes")} boxes"); b.Record();
                for (int round = 1; round < 3; round++)
                {
                    b.Press("next").Wait(0.1); string eq = AlgebraIn(b.Read("Order"))[0]; string f = round == 1 ? eq : eq.Replace("k", "(2^x)"); var g = AlgebraSides(f); int right = -1;
                    for (int x = 0; x <= 4; x++) { b.Set("x", x).Wait(0.1); double less = g(x); if (Math.Abs(less) < 1e-9) { Is(right < 0, "two answers"); right = x; } else { b.E.Record(); Is(b.E.Table.Rows.Count == round, $"seed {seed}: x = {x} is wrong for {f}"); } }
                    Is(right > 0, $"seed {seed}: no answer for {f}"); b.Set("x", right).Wait(0.1).Record(); Is(b.E.Table.Rows[round][2].Text == $"`x = {right}`", "the table"); var how = AlgebraIn(b.E.Table.Rows[round][1].Text)[0]; if (round == 1) Close(AlgebraSides(how)(right), 0, 1e-9, how);
                    // Count the boxes that are drawn: 24 corners for one box.
                    if (seed <= 10) { var s = b.E.Scene.Shapes; int All(string c) => s.Where(q => q.Visible && q.Colour == c).Sum(q => q.Points.Length / 72); int seen = All("E9963A") + All("F4C04E"), sold = All("DC2626"); Is(seen == int.Parse(b.Read("Boxes")), $"{seen} boxes are drawn, not {b.Read("Boxes")}"); if (round == 2) Is(seen + sold == (int)Math.Pow(4, right), "the square"); }
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("power-blocks: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("power-blocks", seed);
                foreach (var c in new[] { "Laws of exponents", "Take out a common factor" }) { var e = Expr.Read(AlgebraIn(b.Q(c).Ask).Last()); double v = Expr.Read(b.Q(c).Reply.Model).Value; foreach (double n in new[] { 0, 1, 2.5, -1.3 }) Close(e.At(_ => n), v, 1e-9, $"seed {seed} {c}"); }
                foreach (var c in new[] { "Equation with a common factor", "The k-method" }) { string e = AlgebraIn(b.Q(c).Ask).Last(); double x = Expr.Read(b.Q(c).Reply.Model.Split('=')[1]).Value; var f = AlgebraSides(e); Close(f(x), 0, 1e-9, $"seed {seed}: {e}"); int turns = 0; for (double t = -9; t < 30; t += 0.1) if (f(t) > 0 != f(t + 0.1) > 0) turns++; Is(turns == 1, $"seed {seed}: {e} has {turns} roots"); }
                // Both sides worked out in full, as whole numbers with hundreds of digits.
                var large = b.Q("Compare powers with large exponents"); var power = System.Text.RegularExpressions.Regex.Match(large.Ask, @"n\^(\d+) < (\d+)\^(\d+)"); int Part(int i) => int.Parse(power.Groups[i].Value); var side = System.Numerics.BigInteger.Pow(Part(2), Part(3)); int most = 0; while (System.Numerics.BigInteger.Pow(most + 1, Part(1)) < side) most++;
                Is(large.Reply.Model == $"{most}", $"seed {seed}: {power.Value} gives {most}, not {large.Reply.Model}"); Is(side.ToString().Length > 20, $"seed {seed}: {power.Value} is small"); Is(!large.Slips.Any(s => s.Typed() == $"{most}") && large.Slips.Select(s => s.Typed()).Distinct().Count() == 3, "the slips are different"); Is(b.E.Total == 16, $"{b.E.Total} marks");
            }
        });
        yield return ("surd-squares: every cloth has one simplest cut, and the patches have the area in the text", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("surd-squares", seed);
                for (int round = 0; round < 3; round++)
                {
                    string at = $"seed {seed}, cloth {round + 1}"; b.E.Record(); Is(b.E.Table.Rows.Count == round, at + ": too early"); var first = AlgebraIn(b.E.Formula())[0]; double whole = Expr.Read(first.Split('=')[0]).Value; var good = new List<(int, int)>();
                    for (int n = 1; n <= 8; n++) for (int m = 1; m <= (round == 1 ? 8 : 1); m++)
                    {
                        b.Set("n", n); if (round == 1) b.Set("m", m); foreach (var side in AlgebraIn(b.E.Formula())[0].Split('=')) if (!side.Contains(',')) Close(Expr.Read(side.Replace("col(F87171 ; ", "(")).Value, whole, 1e-9, $"{at}: {b.E.Formula()}");
                        b.E.Record(); if (b.E.Table.Rows.Count > round) { good.Add((n, m)); break; }
                    }
                    Is(good.Count > 0, at + ": no cut can be recorded"); var form = Expr.Read(b.E.Table.Rows[round][2].Text.Trim('`')); Close(form.Value, whole, 1e-9, at); Is(form.IsSimplest(), at + ": " + b.E.Table.Rows[round][2].Text);
                    b.Wait(0.1); if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("surd-squares: the answers are right by another method", () =>
        {
            int cancels = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("surd-squares", seed); foreach (var c in new[] { "Simplest form of a surd", "Add and subtract surds", "Multiply surds" }) { var right = Expr.Read(b.Q(c).Reply.Model); Close(right.Value, Expr.Read(AlgebraIn(b.Q(c).Ask)[0]).Value, 1e-9, $"seed {seed} {c}"); Is(right.IsSimplest(), "simplest form"); }
                var line = AlgebraIn(b.Q("No surd under the line").Ask)[0].Split('='); double a = Expr.Read(b.Q("No surd under the line").Reply.Model).Value; Close(Expr.Read(line[0]).Value, Expr.Read(line[1]).At(_ => a), 1e-9, "a");
                var two = AlgebraIn(b.Q("Compare surds").Ask).Select(t => Expr.Read(t).Value).ToArray(); var big = b.Q("Compare surds"); Close(Expr.Read(AlgebraIn(big.Options[big.Right])[0]).Value, two.Max(), 1e-9, "the larger surd"); Is(two[0] != two[1], "different");
                var sum = b.Q("The root of a sum"); var s = AlgebraIn(sum.Ask)[0]; double both = Expr.Read(s).Value, one = Expr.Read(AlgebraIn(sum.Options[sum.Right])[0]).Value; Is(one < both && NumbersIn(sum.Options[sum.Right]).x == both, "root of a sum");
                // The long product, multiplied factor by factor.
                var product = b.Q("A long product with surds"); string text = AlgebraIn(product.Ask)[0]; double full = 1;
                if (text.Contains("...")) { var under = System.Text.RegularExpressions.Regex.Matches(text, @"1/(\d+)").Select(m => int.Parse(m.Groups[1].Value)).ToArray(); Is(under.Length == 4 && under[1] == under[0] + 1 && under[2] == under[0] + 2, text); for (int d = under[0]; d <= under[3]; d++) full *= Math.Sqrt(1 + 1.0 / d); cancels++; } else full = Expr.Read(text).Value;
                Close(Expr.Read(product.Reply.Model).Value, full, 1e-9, $"seed {seed}: {text}"); product.Prove(); b.Wait(0.02); var line7 = AlgebraIn(b.E.Formula())[0].Replace("col(F87171 ; ", "(").Split('=').Select(t => Expr.Read(t).Value).ToArray(); Is(line7.Length > 1 && line7.All(v => Math.Abs(v - line7[0]) < 1e-9), $"seed {seed}: {b.E.Formula()}"); Is(Math.Abs(full - Math.Round(full)) < 1e-9 && full > 1.5, "a whole number"); foreach (var s7 in product.Slips) Is(!product.Reply.Same(s7.Typed(), product.Reply.Model), $"seed {seed}: {s7.Code}");
            }
            Is(cancels > 50 && cancels < 150, $"both kinds of long product: {cancels}");
        });
        yield return ("squaring-trap: the balance finds the candidates, and only true solutions are recorded", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("squaring-trap", seed); var views = ((LabChoice)b.E.Controls.First(c => c.Id == "view")).Options; var keeps = ((LabChoice)b.E.Controls.First(c => c.Id == "keep")).Options; var kinds = new HashSet<int>();
                for (int round = 0; round < 3; round++)
                {
                    string text = b.Read("Equation").Trim('`'); var f = AlgebraSides(text); var s = text.Split('='); Expr l = Expr.Read(s[0]), r = Expr.Read(s[1]); var both = new List<double>(); var real = new List<double>();
                    for (double x = -6; x <= 6; x += 0.5) { double u = l.At(_ => x), v = r.At(_ => x); if (Expr.Real(u) && Math.Abs(u * u - v * v) < 1e-9) both.Add(x); if (Expr.Real(u) && Math.Abs(u - v) < 1e-9) real.Add(x); }
                    Is(both.Count == 2 && real.Count >= 1, $"seed {seed}: {text} has {both.Count} candidates"); AlgebraSameRoots(text, real, string.Join(" or ", AlgebraZeros(f, -12, 12, 9600).Select(z => $"x = {Exact.Num(z, 6)}"))); int right = real.Count == 2 ? 2 : real[0] == both[0] ? 0 : 1; kinds.Add(right);
                    b.E.Record(); Is(b.E.Table.Rows.Count == round, "too early"); b.Pick("view", views[1]); foreach (double x in both) { b.Set("x", x == 0 ? 1 : 0).Set("x", x).Wait(1.2); Is(Math.Abs(b.E.Scene.Props[0]["Beam"].Turn.Z) < 0.2, "level after squaring"); }
                    b.E.Record(); Is(b.E.Table.Rows.Count == round, "not tested"); b.Pick("view", views[0]); foreach (double x in both) { b.Set("x", x == 0 ? 1 : 0).Set("x", x).Wait(1.2); Is(Math.Abs(b.E.Scene.Props[0]["Beam"].Turn.Z) < 0.2 == real.Contains(x), $"seed {seed}: level at {x} in {text}"); }
                    b.Pick("keep", keeps[(right + 1) % 3]); b.E.Record(); Is(b.E.Table.Rows.Count == round, "a wrong choice was recorded"); b.Pick("keep", keeps[right]).Record(); AlgebraSameRoots("the table", real, string.Join(" or ", AlgebraIn(b.E.Table.Rows[round][2].Text))); if (round < 2) b.Press("next").Wait(0.1);
                }
                Is(kinds.Count == 3, "the three equations end in three ways"); b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("squaring-trap: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("squaring-trap", seed); foreach (var c in new[] { "Equation with a surd", "A hidden quadratic equation" }) { string e = AlgebraIn(b.Q(c).Ask).Last(); AlgebraSameRoots($"seed {seed} {e}", AlgebraZeros(AlgebraSides(e), -12, 40, 20800), b.Q(c).Reply.Model); }
                // Every line of the solution holds at the solution, and the wrong line of Thandi does not.
                var q = b.Q("The steps in order"); double x = Expr.Read(AlgebraIn(q.Steps.Lines[5])[0].Split('=')[1]).Value; foreach (var line in q.Steps.Lines.Take(4)) Close(AlgebraSides(AlgebraIn(line)[0])(x), 0, 1e-9, $"seed {seed}: {line} at {x}"); AlgebraSameRoots("two values", AlgebraZeros(AlgebraSides(AlgebraIn(q.Steps.Lines[2])[0])), string.Join(" or ", AlgebraIn(q.Steps.Lines[4]))); Close(AlgebraSides(AlgebraIn(q.Ask)[0])(x), 0, 1e-9, "the solution"); double no = Expr.Read(AlgebraIn(q.Steps.Extra[0])[0].Split('=')[1]).Value; Is(Math.Abs(AlgebraSides(AlgebraIn(q.Ask)[0])(no)) > 0.5, "the other value fails");
                var bad = b.Q("Square a bracket"); Is(Math.Abs(AlgebraSides(AlgebraIn(bad.Options[1])[0])(x)) > 0.5, "the wrong line is wrong");
                var none = AlgebraIn(b.Q("A root is never negative").Ask)[0]; Is(AlgebraZeros(AlgebraSides(none)).Count == 0, none);
            }
        });
        yield return ("paths-that-meet: flags only stand where both equations are true", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("paths-that-meet", seed);
                for (int round = 0; round < 3; round++)
                {
                    string road = b.Read("Road").Trim('`'), curve = b.Read("Curve").Trim('`'); var line = Expr.Read(road.Split('=')[1]); var c = curve.Split('='); Expr l = Expr.Read(c[0]), r = Expr.Read(c[1]); double Gap(double x) { double y = line.At(_ => x); double V(string n) => n == "x" ? x : y; return l.At(V) - r.At(V); }
                    var put = new List<double>(); for (double x = -8; x <= 8; x += 0.5) { b.Set("x", x); if (Math.Abs(Gap(x)) < 1e-9) put.Add(x); if (!b.E.Controls.First(k => k.Id == "flag").Visible()) continue; b.Press("flag"); }
                    b.Wait(0.1); Is(put.Count == 2 && AlgebraZeros(Gap, -12, 12, 9600).Count == 2, $"seed {seed}: {road} and {curve} meet {put.Count} times"); Is(b.E.Scene.Props.Count(p => p.Visible && p.Model.Name == "AlgebraFlag") == 2, "two flags"); b.Record(); var row = b.E.Table.Rows[round]; AlgebraSameRoots(row[1].Text, put, string.Join(" or ", AlgebraZeros(AlgebraSides(row[1].Text.Trim('`')), -12, 12, 9600).Select(z => $"x = {Exact.Num(z, 6)}")));
                    var at = AlgebraIn(row[2].Text).Select(NumbersIn).ToArray(); for (int i = 0; i < 2; i++) { Close(at[i].x, put[i], 1e-9, "x"); Close(at[i].y, line.At(_ => put[i]), 1e-9, "y"); Is(Math.Abs(at[i].x) <= 6.5 && at[i].y > -6 && at[i].y < 7, "on the map"); } if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("paths-that-meet: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("paths-that-meet", seed); string at = "seed " + seed; var m = AlgebraIn(b.Q("Substitute").Ask); Expr path = Expr.Read(m[0].Split('=')[1]), road = Expr.Read(m[1].Split('=')[1]); var meet = AlgebraZeros(x => path.At(_ => x) - road.At(_ => x));
                AlgebraSameRoots(at, meet, b.Q("Values of x").Reply.Model); AlgebraSameRoots(at, meet, string.Join(" or ", AlgebraZeros(AlgebraSides(b.Q("Substitute").Reply.Model)).Select(z => $"x = {Exact.Num(z, 6)}"))); var p = NumbersIn(b.Q("Both coordinates").Reply.Model); Close(p.x, meet[1], 1e-6, at); Close(p.y, path.At(_ => meet[1]), 1e-5, at);
                var two = AlgebraIn(b.Q("A river xy = k").Ask); var q = NumbersIn(b.Q("A river xy = k").Reply.Model); foreach (var e in two.Take(2)) { var s = e.Split('='); Close(Expr.Read(s[0]).At(n => n == "x" ? q.x : q.y), Expr.Read(s[1]).Value, 1e-9, $"{at}: {e}"); } Is(q.x < 0, "negative x");
                var touch = AlgebraIn(b.Q("A road that only touches").Ask); double k = Expr.Read(b.Q("A road that only touches").Reply.Model.Split('=')[1]).Value; Expr line = Expr.Read(touch[1].Split('=')[1]), bend = Expr.Read(touch[2].Split('=')[1]); double least = double.MaxValue; for (int i = -8000; i <= 8000; i++) least = Math.Min(least, bend.At(_ => i / 1000.0) - line.At(n => n == "k" ? k : i / 1000.0)); Close(least, 0, 1e-6, at + ": it touches");
                var wrong = b.Q("Find the mistake"); var first = AlgebraZeros(AlgebraSides(AlgebraIn(wrong.Options[1])[0])); var third = AlgebraSides(AlgebraIn(wrong.Options[2])[0]); Is(first.Count == 2 && first.Any(x => Math.Abs(third(x)) > 0.1), at + ": the wrong line");
            }
        });
        yield return ("roots-and-water-level: the roots read from the graph", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("roots-and-water-level", seed); var q = b.Q("Nature of roots from a graph"); var top = NumbersIn(AlgebraIn(q.Ask)[1]); for (int i = 0; i < 3; i++) { double k = Expr.Read(AlgebraIn(q.Gaps.Rows[i])[0].Split('=')[1]).Value; int n = AlgebraZeros(x => (x - top.x) * (x - top.x) + top.y - k, -9, 9, 3600).Count; string say = q.Gaps.All[i].Options[q.Gaps.All[i].Right]; Is(say == (n == 0 ? "not real" : n == 1 ? "real and equal" : "real and unequal"), $"seed {seed}: {n} roots at {k}, but {say}"); }
            }
        });
        yield return ("cube-powers: every answer is found on the ground or under it, and the number of answers is right", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("cube-powers", seed); var counts = ((LabChoice)b.E.Controls.First(c => c.Id == "count")).Options;
                for (int round = 0; round < 3; round++)
                {
                    var f = AlgebraSides(b.Read("Solve").Trim('`')); var right = Enumerable.Range(-130, 261).Select(i => (double)i).Where(v => Math.Abs(f(v)) < 1e-9).ToList(); Is(right.Count == (round == 1 ? 2 : 1), $"seed {seed}: {b.Read("Solve")} has {right.Count} answers"); b.E.Record(); Is(b.E.Table.Rows.Count == round, "too early");
                    for (int s = -5; s <= 5; s++) b.Set("side", s).Press("keep"); b.Pick("count", counts[right.Count % 2 + 1]); b.E.Record(); Is(b.E.Table.Rows.Count == round, "a wrong number of answers was recorded"); b.Pick("count", counts[right.Count]).Record(); AlgebraSameRoots("the table", right, string.Join(" or ", AlgebraIn(b.E.Table.Rows[round][1].Text))); b.Wait(0.1); if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
                foreach (var c in new[] { "An even number above the line", "An even root", "A negative exponent", "The k-method with a cube root" }) { string e = AlgebraIn(b.Q(c).Ask)[1]; var f = AlgebraSides(e); var right = Enumerable.Range(-130, 261).Select(i => (double)i).Where(v => v != 0 && Math.Abs(f(v)) < 1e-9).ToList(); AlgebraSameRoots($"seed {seed} {e}", right, b.Q(c).Reply.Model); int turns = 0; for (double t = -200; t < 200; t += 0.25) { double u = f(t + 0.111), v = f(t + 0.361); if (Expr.Real(u) && Expr.Real(v) && u > 0 != v > 0) turns++; } Is(turns == right.Count, $"seed {seed}: {e} changes its sign {turns} times"); }
            }
        });
        yield return ("cube-powers: the block and the pit in the scene have the size in the text", () =>
        {
            var b = new Bench("cube-powers"); foreach (int s in new[] { -4, 3 }) { b.Set("side", s).Wait(3); var tiles = b.E.Scene.Shapes.Where(q => q.Colour == "F2B632" || q.Colour == "F9D071").SelectMany(q => Enumerable.Range(0, q.Points.Length / 3).Select(i => (x: q.Points[3 * i], y: q.Points[3 * i + 1]))).ToArray(); Is(b.E.Scene.Shapes.Where(q => q.Colour == "F2B632" || q.Colour == "F9D071").Sum(q => q.Points.Length / 72) == s * s, "tiles on the face"); Close(tiles.Max(t => t.x), Math.Abs(s) / 2.0, 0.03, "half of the side"); Close(tiles.Min(t => t.y), s, 0.01, "height"); }
        });
        yield return ("share-the-bus: the saving, the values that are not allowed and both solutions", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("share-the-bus", seed);
                for (int round = 0; round < 2; round++)
                {
                    var f = AlgebraSides(b.Read("Equation").Trim('`')); var bad = new List<double>(); var right = new List<double>(); b.E.Record(); Is(b.E.Table.Rows.Count == round, "too early");
                    for (int x = -24; x <= 20; x++) { double v = f(x); if (!Expr.Real(v)) bad.Add(x); else if (Math.Abs(v) < 1e-9) right.Add(x); b.Set("x", x); } Is(bad.Count == 2 && right.Count == 2 && right[0] < 0 && right[1] > 0, $"seed {seed}: {b.Read("Equation")}"); b.Record(); var row = b.E.Table.Rows[round]; AlgebraSameRoots("solutions", right, string.Join(" or ", AlgebraIn(row[2].Text))); AlgebraSameRoots("not allowed", bad, string.Join(" or ", AlgebraIn(row[1].Text).Reverse())); Close(row[3].Number, right[1], 0, "learners"); b.Wait(0.1); if (round < 1) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
                var where = AlgebraSides(AlgebraIn(b.Q("Values that are not allowed").Ask)[1]); AlgebraSameRoots("not defined", Enumerable.Range(-20, 41).Select(i => (double)i).Where(v => !Expr.Real(where(v))).ToList(), b.Q("Values that are not allowed").Reply.Model);
                foreach (var c in new[] { "Multiply by the LCD", "A solution that must go" }) { string e = AlgebraIn(b.Q(c).Ask)[1]; var g = AlgebraSides(e); AlgebraSameRoots($"seed {seed} {e}", Enumerable.Range(-160, 321).Select(i => i / 8.0).Where(v => Expr.Real(g(v)) && Math.Abs(g(v)) < 1e-9).ToList(), b.Q(c).Reply.Model); }
                var words = NumbersList(b.Q("From words to an equation").Ask.Replace("R", " ")); double group = Expr.Read(b.Q("From words to an equation").Reply.Model.Split('=')[1]).Value; Close(words[0] / group - words[0] / (group + words[1]), words[2], 1e-9, $"seed {seed}: the saving"); Close(words[0] / group, Math.Round(words[0] / group), 1e-9, "whole rands");
                var line = b.Q("Every term"); var first = AlgebraZeros(AlgebraSides(AlgebraIn(line.Options[0])[0]), 0.5, 12, 4600); Is(first.Count == 1 && Math.Abs(AlgebraSides(AlgebraIn(line.Options[1])[0])(first[0])) > 0.5, "Ayanda's line is wrong");
            }
        });
    }
}
