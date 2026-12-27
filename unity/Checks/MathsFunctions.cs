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
        // ---- function-scanner
        yield return FunctionsScenes("function-scanner");
        yield return ("function-scanner: a careful learner can sort all six graphs, and the counts are the counts of the drawn graphs", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("function-scanner", seed); var plane = b.E.Scene.Planes[0]; var kinds = new List<string>();
                for (int k = 0; k < 6; k++)
                {
                    // Count by the equation that the learner sees: put the numbers in, and look where the two sides change over.
                    string text = Notation.Split(b.E.Formula())[1]; var side = text.Split('='); Expr l = Expr.Read(side[0]), r = Expr.Read(side[1]);
                    int Meets(bool up, double at) { int n = 0; double last = double.NaN, limit = up ? 4 : 6; for (double v = -limit - 0.00137; v <= limit + 0.01; v += 0.01) { double X = up ? at : v, Y = up ? v : at, d = l.At(q => q == "x" ? X : Y) - r.At(q => q == "x" ? X : Y); if (!double.IsNaN(last) && !double.IsNaN(d) && d * last < 0 && Math.Abs(d - last) < 3) n++; last = d; } return n; }
                    int up = Enumerable.Range(-23, 47).Max(i => Meets(true, i * 0.25 + 0.003)), flat = Enumerable.Range(-15, 31).Max(i => Meets(false, i * 0.25 + 0.003));
                    bool level = !text.Contains('x'); string want = up > 1 ? "not a function" : flat > 1 || level ? "many-to-one" : "one-to-one";
                    int rows = b.E.Table.Rows.Count; b.Press("sweep").Wait(3.6); b.Pick("laser", "Flat").Press("sweep").Wait(3.6);
                    foreach (var wrong in new[] { "A one-to-one function", "A many-to-one function", "Not a function" }.Where(v => !v.Contains(want.Replace("not a", "Not a")))) { b.Pick("verdict", wrong); b.E.Record(); Is(b.E.Table.Rows.Count == rows, $"seed {seed}: {text} is not {wrong}"); }
                    b.Pick("verdict", want == "not a function" ? "Not a function" : $"A {want} function").Record(); var row = b.E.Table.Rows[rows]; Is(row[3].Text == want && (int)row[1].Number == up && (level || (int)row[2].Number == flat), $"seed {seed}: {text}: {row[1].Number} {row[2].Number}, not {up} {flat}"); kinds.Add(want); b.Wait(0.1);
                }
                Is(kinds.GroupBy(k => k).All(g => g.Count() == 2), "two of each kind"); b.Wait(1); b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("function-scanner: the answers fit the equations in the questions", () =>
        {
            var counted = new Dictionary<string, int>();   // each equation is counted once
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("function-scanner", seed); var q = b.Q("y-values for one x-value"); var side = Expr.Read(Notation.Split(q.Ask)[1].Split('=')[1]); double at = NumbersIn(q.Ask.Split(new[] { "stands at" }, StringSplitOptions.None)[1]).x;
                var ys = NumbersList(q.Reply.Model); Is(ys.Count == 2 && ys[0] == -ys[1] && ys[0] != 0 && Math.Abs(ys[0]) <= 4 && at <= 6, "two values"); foreach (double y in ys) Close(side.At(_ => y), at, 1e-9, "y");
                q = b.Q("x-values for one y-value"); var f = Expr.Read(Notation.Split(q.Ask)[1].Split('=')[1]); double level = NumbersIn(q.Ask.Split(new[] { "laser is at" }, StringSplitOptions.None)[1]).x; var xs = NumbersList(q.Reply.Model); Is(xs.Count == 2 && xs[0] < xs[1], "two values"); foreach (double x in xs) Close(f.At(_ => x), level, 1e-9, "x");
                double k = NumbersIn(b.Q("Restrict the domain").Reply.Model).x; for (double x = k; x < k + 6; x += 0.05) Is(f.At(_ => x + 0.05) > f.At(_ => x), "one-to-one from k"); Is(f.At(_ => k - 0.01) > f.At(_ => k), "k is the smallest");
                foreach (var o in b.Q("Which equations are functions").Options.Select((t, i) => (t, i)))
                {   // y is a function of x when no x in a fine list gives two y-values
                    var s = Notation.Split(o.t)[1].Split('='); Expr l = Expr.Read(s[0]), r = Expr.Read(s[1]); if (!counted.TryGetValue(o.t, out int most))
                    {
                        for (double x = -8.03; x < 9; x += 0.1) { int n = 0; double last = double.NaN; for (double y = -9.0013; y < 9; y += 0.02) { double d = l.At(v => v == "x" ? x : y) - r.At(v => v == "x" ? x : y); if (last * d < 0) n++; last = d; } most = Math.Max(most, n); }
                        counted[o.t] = most;
                    }
                    Is((most == 1) == b.Q("Which equations are functions").Rights.Contains(o.i), $"{o.t}: {most}");
                }
            }
        });
        // ---- hyperbola-share
        yield return FunctionsScenes("hyperbola-share");
        yield return ("hyperbola-share: the money adds up, and the learner's dots lie on one hyperbola", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("hyperbola-share", seed); double hire = NumbersIn(b.Read("Hire of the taxi").Replace("R", "")).x; var who = (LabSlider)b.E.Controls.First(c => c.Id == "people");
                for (double n = who.Min; n <= who.Max; n += 2) b.Set("people", n).Record(); b.Wait(0.1);
                foreach (var r in b.E.Table.Rows) { double food = r[3].Number - r[2].Number; Close(r[1].Number * r[2].Number, hire, 1e-6, "all the shares are the hire"); Is(r[1].Number < r[0].Number && food > 99.9 && food < 200.1, "someone rides free, and food is extra"); }
                b.Pick("view", "The whole graph"); double p = b.E.Table.Rows[0][0].Number - b.E.Table.Rows[0][1].Number, q = (b.E.Table.Rows[0][3].Number - b.E.Table.Rows[0][2].Number) / 100;
                Is(!b.E.Message.StartsWith("Your graph"), "not at the start"); b.Set("a", hire / 100).Set("p", p).Set("q", q).Wait(0.1); Is(b.E.Message.StartsWith("Your graph goes through"), "the graph fits: " + b.E.Message);
            }
        });
        yield return ("hyperbola-share: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("hyperbola-share", seed); var g = Expr.Read(Notation.Split(b.Q("Vertical asymptote").Ask)[1].Split('=')[1]); double G(double x) => g.At(_ => x);
                double p = NumbersIn(b.Q("Vertical asymptote").Reply.Model).x, q = NumbersIn(b.Q("Range").Reply.Model).x, zero = NumbersIn(b.Q("x-intercept").Reply.Model).x; Is(Math.Abs(G(p + 1e-7)) > 1e6, "asymptote x = " + p); Close(G(1e8), q, 1e-6, "asymptote y"); Close(G(zero), 0, 1e-9, "x-intercept");
                var axis = Expr.Read(b.Q("Axis of symmetry").Reply.Model.Split('=')[1]); double c = axis.At(_ => 0); Close(axis.At(_ => 1) - c, 1, 1e-9, "gradient 1");
                foreach (double x in new[] { p + 0.7, p - 1.9, p + 3.1 }) Close(G(G(x) - c), x + c, 1e-6, "the reflection of a point in y = x + c lies on the graph");
                var ask = b.Q("How many people are needed").Ask; var price = Expr.Read(Notation.Split(ask)[1].Split('=')[1]); double limit = NumbersIn(ask.Split('R').Last()).x; int n = 1; while (!(price.At(_ => n) <= limit && price.At(_ => n) > 0)) n++; Close(NumbersIn(b.Q("How many people are needed").Reply.Model).x, n, 1e-9, "people"); Is(n <= 18, "a small bus: " + n);
            }
        });
        // ---- exponential-pond
        yield return FunctionsScenes("exponential-pond");
        yield return ("exponential-pond: the dots give the rule, and a learner who uses it predicts every dam", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exponential-pond", seed); var plane = b.E.Scene.Planes[0];
                for (int dam = 0; dam < 3; dam++)
                {
                    // Read the three dots from the scene: take the part that does not change away, and find the number that multiplies.
                    b.Wait(0.1); var y = new List<double>(); foreach (var s in b.E.Scene.Shapes.Where(s => s.Visible && s.Colour == "0F172A" && s.Points.Length == 14 * 8 * 3)) { var (px, py) = plane.Of(s.At); if (py > 0.1 && Math.Abs(px - Math.Round(px)) < 0.02) y.Add(py); }
                    Is(y.Count == 3, $"seed {seed} dam {dam}: three dots, not {string.Join(" ", y)}"); double r = (y[2] - y[1]) / (y[1] - y[0]), stays = y[1] - (y[1] - y[0]) * r / (r - 1); int week = (int)NumbersList(b.E.Message.Split(new[] { "in week" }, StringSplitOptions.None)[1])[0]; double will = stays + (y[0] - stays) * Math.Pow(r, week);
                    if (dam < 2) Close(stays, 0, 0.03, "no part that stays"); else Is(stays > 2.9 && stays < 5.1, "a part that stays: " + stays);
                    int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "predict first"); b.Set("flag", will).Press("run").Wait(8); Is(b.E.Message.StartsWith("Very good"), $"seed {seed} dam {dam}: {b.E.Message}"); b.Record(); Close(b.E.Table.Rows[dam][3].Number, will, 0.05, "the area"); if (dam < 2) b.Press("next");
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("exponential-pond: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exponential-pond", seed); Func<double, double> F(string text) { var e = Expr.Read(text.Split('=')[1]); return x => e.At(_ => x); }
                var g = F(Notation.Split(b.Q("Asymptote").Ask)[1]); double q = NumbersIn(b.Q("Asymptote").Reply.Model).x; Close(g(-40), q, 1e-6, "asymptote"); g = F(Notation.Split(b.Q("y-intercept").Ask)[3]); Close(g(0), NumbersIn(b.Q("y-intercept").Reply.Model).y, 1e-9, "y-intercept");
                g = F(Notation.Split(b.Q("Range").Ask)[1]); q = g(-40); var range = NumberLine.Read(b.Q("Range").Reply.Model); for (double x = -3; x < 3; x += 0.4) Is(range.Has(g(x)) && !range.Has(2 * q - g(x)), "range"); Is(!range.Has(Math.Round(q)), "not the asymptote");
                var many = b.Q("Which graphs decrease"); for (int i = 0; i < many.Options.Length; i++) { var f = F(Notation.Split(many.Options[i])[1]); bool falls = Enumerable.Range(-20, 40).All(k => f(k / 4.0 + 0.25) < f(k / 4.0)); Is(falls == many.Rights.Contains(i), many.Options[i]); }
                var parts = Notation.Split(b.Q("Find the equation").Ask); var h = F(b.Q("Find the equation").Reply.Model); double hq = NumbersIn(parts[3]).x; foreach (var pt in new[] { NumbersIn(parts[5]), NumbersIn(parts[7]) }) Close(h(pt.x), pt.y, 1e-9, "h goes through the point"); Close(Math.Min(Math.Abs(h(60) - hq), Math.Abs(h(-60) - hq)), 0, 1e-6, "h has the asymptote");
                var k0 = F(Notation.Split(b.Q("x-intercept").Ask)[3]); Close(k0(NumbersIn(b.Q("x-intercept").Reply.Model).x), 0, 1e-9, "root"); var w = b.Q("Doubling backwards"); double full = NumbersIn(w.Ask).x; Close(Math.Pow(2, NumbersIn(w.Reply.Model).x) / Math.Pow(2, full), 0.25, 1e-9, "a quarter");
            }
        });
        // ---- graph-shifter
        yield return FunctionsScenes("graph-shifter");
        yield return ("graph-shifter: every part can be done in the fewest moves, and never in fewer", () =>
        {
            string[] moves = { "1 up", "1 down", "1 left", "1 right", "Flip over the x-axis", "Flip over the y-axis", "Twice as high" };
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("graph-shifter", seed); var plane = b.E.Scene.Planes[0]; var shapes = b.E.Scene.Shapes;
                for (int part = 0; part < 5; part++)
                {
                    // The goal is read from the chalk line that is drawn: x and y of its dashes. Then we search with our own numbers.
                    b.Wait(0.1); var line = shapes.First(s => s.Colour == "F59E0B" && s.Visible); var dots = Enumerable.Range(0, line.Points.Length / 12).Select(i => plane.Of(new V3((line.Points[i * 12] + line.Points[i * 12 + 6]) / 2, (line.Points[i * 12 + 1] + line.Points[i * 12 + 7]) / 2, 0))).Where((_, i) => i % 3 == 0).ToArray(); Is(dots.Length > 6, "a chalk line");
                    var f = Expr.Read(Notation.Split(b.E.Message)[1].Split('=')[1]); double F(double x) => f.At(_ => x); int best = (int)NumbersList(b.E.Message.Split(':').Last())[0];
                    bool Fits(Func<double, double> g) => dots.All(d => { double u = g(d.x), v = Math.Min(Math.Abs(u - d.y), Math.Min(Math.Abs(g(d.x - 0.03) - d.y), Math.Abs(g(d.x + 0.03) - d.y))); return v < 0.25 + 0.0 * u; });
                    List<int> found = null; var edge = new List<(List<int> way, Func<double, double> g)> { (new List<int>(), F) }; int tried = 0;
                    for (int n = 0; n <= best && found == null; n++)
                    {
                        foreach (var (way, g) in edge) if (Fits(g)) { found = way; break; }
                        if (found != null || n == best) break; var next = new List<(List<int>, Func<double, double>)>();
                        foreach (var (way, g) in edge) for (int m = 0; m < 7; m++)
                        {
                            if (way.Count > 0 && (m ^ 1) == way.Last() && m < 4 || way.Count > 0 && m >= 4 && m < 6 && way.Last() == m || way.Count(k => k == m) > 4) continue; if (tried++ > 60000) break;
                            Func<double, double> h = m == 0 ? x => g(x) + 1 : m == 1 ? x => g(x) - 1 : m == 2 ? x => g(x + 1) : m == 3 ? x => g(x - 1) : m == 4 ? x => -g(x) : m == 5 ? x => g(-x) : (Func<double, double>)(x => 2 * g(x)); next.Add((way.Append(m).ToList(), h));
                        }
                        edge = next;
                    }
                    Is(found != null && found.Count == best, $"seed {seed} part {part + 1}: best {best}, found {found?.Count}"); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "not at the start");
                    foreach (int m in found) b.Pick("move", moves[m]).Wait(0.2); b.Wait(0.6); Is(b.E.Message.Contains("covers the chalk line"), b.E.Message); b.Record(); Close(b.E.Table.Rows[rows][3].Number, best, 0, "moves");
                    var said = Notation.Split(b.E.Table.Rows[rows][2].Text)[1]; if (part < 4) b.Press("next");
                }
                if (seed <= 5) { b.AnswerAll(); Is(b.E.Percent == 100, "100%"); }
            }
        });
        yield return ("graph-shifter: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("graph-shifter", seed); var ask = Notation.Split(b.Q("Flip and move up").Ask); var f = Expr.Read(ask[1].Split('=')[1]); double up = NumbersIn(ask[4].Substring(ask[4].IndexOf("moved"))).x; var g = Expr.Read(b.Q("Flip and move up").Reply.Model.Split('=')[1]); foreach (double x in new[] { -1.4, 0, 2.2 }) Close(g.At(_ => x), -f.At(_ => x) + up, 1e-9, "flip, then up");
                // A line through the given point stands for f. The image must lie on g, and f must be used at the given point.
                ask = Notation.Split(b.Q("Image of a point").Ask); var p = NumbersIn(ask[1]); var img = NumbersIn(b.Q("Image of a point").Reply.Model); string rule = ask[5].Split('=')[1]; int open = rule.IndexOf('('), close = rule.IndexOf(')'); double inside = Expr.Read(rule.Substring(open + 1, close - open - 1)).At(_ => img.x); Close(inside, p.x, 1e-9, "x of the image"); Close(Expr.Read("y" + rule.Substring(close + 1)).At(_ => -p.y), img.y, 1e-9, "y of the image");
                ask = Notation.Split(b.Q("Reflection in the y-axis").Ask); f = Expr.Read(ask[1].Split('=')[1]); double low = Enumerable.Range(-800, 1601).Select(i => i / 100.0).OrderBy(x => f.At(_ => -x)).First(); var top = NumbersIn(b.Q("Reflection in the y-axis").Reply.Model); Close(low, top.x, 1e-9, "turning point"); Close(f.At(_ => -low), top.y, 1e-9, "turning point");
                ask = Notation.Split(b.Q("Range after a flip").Ask); var had = NumberLine.Read(ask[3]); var has = NumberLine.Read(b.Q("Range after a flip").Reply.Model); double add = Expr.Read(ask[5].Split('=')[1].Replace("-f(x)", "0")).Value; for (double y = -15.5; y < 16; y++) Is(had.Has(y) == has.Has(-y + add), "range");
                var o = b.Q("Inside the bracket"); double move = -Expr.Read(Notation.Split(o.Ask)[1].Split('(', ')')[3].Replace("x", "0")).Value; Is(o.Options[o.Right] == $"Move it {Math.Abs(move)} units {(move > 0 ? "to the right" : "to the left")}", o.Options[o.Right]);
            }
        });
        // ---- mirror-inverse
        yield return FunctionsScenes("mirror-inverse");
        yield return ("mirror-inverse: images are found by geometry, and the inverse in the table undoes the function", () =>
        {
            for (int seed = 1; seed <= 36; seed++)
            {
                var b = new Bench("mirror-inverse", seed); var plane = b.E.Scene.Planes[0];
                for (int round = 0; round < 3; round++)
                {
                    b.Wait(0.05); var f = Expr.Read(Notation.Split(b.E.Message).First(t => t.StartsWith("f(x)")).Split('=')[1]);
                    foreach (var n in new[] { "P", "Q", "R" })
                    {   // the foot of the perpendicular on the mirror is the middle of the point and its image
                        var p = NumbersIn(b.E.Scene.Signs.First(s => s.Visible && s.Text.StartsWith("`" + n + "(")).Text.Replace(n, "")); Close(f.At(_ => p.x), p.y, 1e-9, n + " lies on f"); double foot = (p.x + p.y) / 2, ix = 2 * foot - p.x, iy = 2 * foot - p.y; Is(Math.Abs(ix) <= 7 && Math.Abs(iy) <= 5, "the image is on the wall");
                        b.E.Record(); Is(b.E.Table.Rows.Count == round, "not yet"); b.Pick("pick", n).Set("ix", ix); if (b.E.Readings[1].Value() != "3 of 3") b.Set("iy", iy); b.Wait(0.05);
                    }
                    Is(b.Read("Images in place") == "3 of 3", $"seed {seed} round {round}: {b.Read("Images in place")}"); b.Press("turn").Wait(3); int half = 0;
                    if (round == 1) { b.E.Record(); Is(b.E.Table.Rows.Count == 1, "the whole parabola is refused"); half = seed % 2 == 0 ? 1 : -1; b.Pick("keep", half > 0 ? "The part with x ≥ 0" : "The part with x ≤ 0"); }
                    b.Wait(0.1).Record(); var g = Expr.Read(Notation.Split(b.E.Table.Rows[round][1].Text)[1]); var domain = NumberLine.Read(Notation.Split(b.E.Table.Rows[round][2].Text)[1]); var invDomain = NumberLine.Read(Notation.Split(b.E.Table.Rows[round][3].Text)[1]); var invRange = NumberLine.Read(Notation.Split(b.E.Table.Rows[round][3].Text)[3].Replace("y", "x"));
                    foreach (double x in new[] { -2.3, -1.1, 0.6, 1.9 }) { Is(domain.Has(x) == invRange.Has(x), "domain of f is the range of the inverse"); if (!domain.Has(x)) continue; double y = f.At(_ => x); Is(invDomain.Has(y), "range of f is the domain of the inverse"); Close(g.At(_ => y), x, 1e-9, $"the inverse undoes f: {b.E.Table.Rows[round][1].Text}"); }
                    if (round < 2) b.Press("next");
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("mirror-inverse: the answers undo the functions in the questions", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("mirror-inverse", seed); Func<double, double> F(string text) { var e = Expr.Read(text.Split('=')[1]); return x => e.At(_ => x); }
                var f = F(Notation.Split(b.Q("Inverse of a line").Ask)[1]); var g = F(b.Q("Inverse of a line").Reply.Model); foreach (double x in new[] { -3.0, 0.5, 4 }) Close(g(f(x)), x, 1e-9, "line");
                var q = b.Q("The meaning of f⁻¹"); f = F(Notation.Split(q.Ask)[1]); string call = Notation.Split(q.Ask)[3]; Close(f(NumbersIn(q.Reply.Model).x), Expr.Read(call.Substring(call.LastIndexOf('('))).Value, 1e-9, "f⁻¹ of a number");
                var r = b.Q("f⁻¹ is not 1/f"); double one = Expr.Read(call.Substring(call.LastIndexOf('('))).Value; Close(Expr.Read(r.Reply.Model).Value * f(one), 1, 1e-9, "1/f"); Is(!r.Reply.Same(r.Reply.Model, q.Reply.Model), "the two are different numbers");
                q = b.Q("Inverse of a parabola"); f = F(Notation.Split(q.Ask)[1]); var part = NumberLine.Read(Notation.Split(q.Ask)[3]); g = F(q.Reply.Model); foreach (double x in new[] { -2.5, -1, 1, 2.5 }) if (part.Has(x)) Close(g(f(x)), x, 1e-9, "parabola"); else Close(g(f(x)), -x, 1e-9, "the other half gives another root");
                q = b.Q("Where they meet"); f = F(Notation.Split(q.Ask)[1]); var m = NumbersIn(q.Reply.Model); Close(f(m.x), m.y, 1e-9, "on f"); Close(f(m.y), m.x, 1e-9, "and on its inverse");
            }
        });
        // ---- log-ladder
        yield return FunctionsScenes("log-ladder");
        yield return ("log-ladder: a learner who multiplies and divides finds every rung, and the graph goes through the plates", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("log-ladder", seed); var plane = b.E.Scene.Planes[0];
                for (int round = 0; round < 3; round++)
                {
                    double of = NumbersIn(b.Read("Base")).x; int plates = 0;
                    while (b.E.Controls.OfType<LabButton>().First(c => c.Id == "hang").Visible())
                    {
                        string said = b.E.Message.Contains("Next plate") ? b.E.Message.Split(new[] { "Next plate:" }, StringSplitOptions.None)[1] : b.E.Message.Split(new[] { "Your plate is" }, StringSplitOptions.None)[1]; double plate = NumbersIn(said).x; int rung = 0; double v = 1;
                        while (Math.Abs(v - plate) > 1e-12 && rung < 9) { v *= of; rung++; } if (rung == 9) { rung = 0; v = 1; while (Math.Abs(v - plate) > 1e-12 && rung > -9) { v /= of; rung--; } }
                        Is(rung >= -4 && rung <= 5, $"seed {seed}: plate {plate} with base {of}"); b.Set("rung", rung == 0 ? 2 : -rung).Press("hang"); Is(b.E.Message.Contains("Go ") || b.E.Message.Contains("direction"), "a wrong rung is refused: " + b.E.Message); Is(rung > (rung == 0 ? 2 : -rung) == !b.E.Message.Contains("Go lower") || b.E.Message.Contains("direction"), "the hint points the right way");
                        b.E.Record(); Is(b.E.Table.Rows.Count == round, "not yet"); b.Set("rung", rung).Press("hang"); Is(b.E.Message.StartsWith("Right"), b.E.Message); plates++;
                    }
                    Is(plates >= 3, "plates"); b.Wait(3); var row = round; bool rises = of > 1; b.Pick("slope", rises ? "falls" : "rises"); b.E.Record(); Is(b.E.Table.Rows.Count == round, "a wrong slope is refused"); b.Pick("slope", rises ? "rises" : "falls").Record(); Is(b.E.Table.Rows[row][1].Text == (rises ? "rises" : "falls"), "slope"); Close(NumbersIn(b.E.Table.Rows[row][3].Text).x, of, 1e-9, "rung 1 has the base");
                    if (round < 2) b.Press("next").Wait(0.1);
                }
                // The learner's own ladder: the reading of the lit part agrees with the powers.
                b.Pick("mode", "Use the ladder myself");
                foreach (var (name, of) in new[] { ("2", 2.0), ("3", 3), ("10", 10), ("1/2", 0.5), ("1/3", 1 / 3.0) }) foreach (int k in new[] { -3, 0, 2 }) foreach (bool above in new[] { false, true })
                {
                    b.Pick("base", $"`{name}`").Set("rung", k).Pick("light", above ? "Above the lamp" : "At the lamp and below").Wait(0.05); var part = NumberLine.Read(Notation.Split(b.Read("The lit part of `x`"))[1]);
                    for (int i = -8; i <= 8; i++) { double y = i / 2.0, x = Math.Pow(of, y); if (y == k) x = Math.Pow(of, k); Is(part.Has(x) == (above ? y > k : y <= k), $"base {name}, lamp {k}, y = {y}"); } Is(!part.Has(0) && !part.Has(-1), "only positive numbers");
                }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("log-ladder: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("log-ladder", seed); Func<double, double> F(string text) { var e = Expr.Read(text); return x => e.At(_ => x); } string Ask(string c, int part) => Notation.Split(b.Q(c).Ask)[part];
                var q = b.Q("Definition of a logarithm"); double want = NumbersList(Ask("Definition of a logarithm", 1).Split('=')[1])[0]; var log = F(Ask("Definition of a logarithm", 1).Split('=')[0]);
                for (int i = 0; i < q.Options.Length; i++) { var side = Notation.Split(q.Options[i])[1].Split('='); double x = side[0].Trim() == "x" ? Expr.Read(side[1]).Value : Math.Pow(Expr.Read(side[0]).Value, 1 / want); Is(Math.Abs(log(x) - want) < 1e-9 == (i == q.Right), $"seed {seed}: {q.Options[i]}"); }
                Close(Expr.Read(Ask("Value of a logarithm", 1)).Value, Expr.Read(b.Q("Value of a logarithm").Reply.Model).Value, 1e-9, "value");
                var at = NumbersIn(Ask("The base from a point", 1)); Close(Math.Log(at.x) / Math.Log(Expr.Read(b.Q("The base from a point").Reply.Model).Value), at.y, 1e-9, "base");
                foreach (var name in new[] { "Logarithm inequality", "Exponential inequality", "Logarithm inequality with a base between 0 and 1" })
                {
                    string text = Notation.Split(b.Q(name).Ask).Last(t => t.Contains("<=") || t.Contains(">")); string sign = text.Contains("<=") ? "<=" : ">"; var side = text.Split(new[] { sign }, StringSplitOptions.None); var f = F(side[0]); double level = Expr.Read(side[1]).Value; var line = NumberLine.Read(b.Q(name).Reply.Model);
                    for (double x = -9.03; x < 40; x += 0.0997) { double v = f(x); Is(line.Has(x) == (!double.IsNaN(v) && !double.IsInfinity(v) && (sign == ">" ? v > level : v <= level)), $"seed {seed}: {text} at {x}"); }
                }
                var m = NumbersList(b.Q("A logarithmic scale").Ask.Split(new[] { "magnitude of" }, StringSplitOptions.None)[2]); double shake = 1; for (int i = 0; i < m[1] - m[0]; i++) shake *= 10; Close(Expr.Read(b.Q("A logarithmic scale").Reply.Model).Value, shake, 1e-9, "shaking");
            }
        });
        // ---- compare-graphs
        yield return FunctionsScenes("compare-graphs");
        yield return ("compare-graphs: a learner finds the flags, the longest rope, the level and the images by looking at the heights", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("compare-graphs", seed);
                var xs = Enumerable.Range(-14, 29).Select(i => i / 2.0).ToArray(); 
                // the readings stop at the edge of the picture, so the graphs come from the places that a learner can read
                Dictionary<double, double> Readable(string name) { string At(double x) { b.Set("x", x); return b.Read(name); } var seen = xs.Where(x => !At(x).Contains("under") && !At(x).Contains("over")).Select(x => (x, y: NumbersIn(At(x)).x)).ToArray(); Is(seen.Length >= 4, name + " can be read"); var (a, m, c) = Through(seen[0], seen[seen.Length / 2], seen[seen.Length - 1]); foreach (var s in seen) Close(a * s.x * s.x + m * s.x + c, s.y, 0.002, name); return xs.ToDictionary(x => x, x => Math.Round(a * x * x + m * x + c, 6)); }
                var f = Readable("Dolphin `f(x)`"); var g = Readable("Gannet `g(x)`");
                for (int task = 0; task < 2; task++)
                {
                    bool True(double x) => task == 0 ? f[x] >= g[x] : f[x] * g[x] < 0; double Sign(double x) => task == 0 ? f[x] - g[x] : f[x] * g[x]; var turn = xs.Where(x => Math.Abs(Sign(x)) < 1e-9).ToArray(); Is(turn.Length == 2 + task, $"seed {seed} task {task}: {turn.Length} places where it changes");
                    b.E.Record(); Is(b.E.Table.Rows.Count == task, "nothing is marked"); b.Press("part1"); b.E.Record(); Is(b.E.Table.Rows.Count == task && b.E.Message.Contains("Look at"), "wrong flags are refused: " + b.E.Message);
                    double look = NumbersIn(b.E.Message).x; Is(!b.E.Message.Contains("marked this place") || !True(look), b.E.Message); Is(!b.E.Message.Contains("did not mark") || True(look), b.E.Message); b.Press("part1");
                    for (int again = 0; again < 2; again++) for (int i = 0; i < turn.Length; i++) b.Set("flag" + (i + 1), turn[i]);
                    for (int i = 0; i <= turn.Length; i++) { double inside = i == 0 ? turn[0] - 0.5 : i == turn.Length ? turn[i - 1] + 0.5 : turn[i - 1] + 0.5; if (True(inside)) b.Press("part" + (i + 1)); }
                    b.Pick("ends", task == 0 ? "Open: they do not belong" : "Full: they belong").Wait(0.05); b.E.Record(); Is(b.E.Table.Rows.Count == task && b.E.Message.Contains("end points"), "wrong end points are refused: " + b.E.Message);
                    b.Pick("ends", task == 1 ? "Open: they do not belong" : "Full: they belong").Wait(0.05).Record(); var line = NumberLine.Read(b.E.Table.Rows[task][1].Text.Trim('`').Replace("\"", "")); foreach (double x in xs) Is(line.Has(x) == True(x), $"seed {seed} task {task}: {b.E.Table.Rows[task][1].Text} at {x}"); b.Press("next").Wait(0.05);
                }
                // the longest rope, by comparing all the places between A and B
                var meet = xs.Where(x => Math.Abs(f[x] - g[x]) < 1e-9).ToArray(); double best = xs.Where(x => x > meet[0] && x < meet[1]).OrderByDescending(x => f[x] - g[x]).First(); b.Set("x", meet[0] + 0.5); if (meet[0] + 0.5 != best) { b.E.Record(); Is(b.E.Table.Rows.Count == 2, "not the longest"); }
                b.Set("x", best).Wait(0.05); Close(NumbersIn(b.Read("PQ")).x, f[best] - g[best], 0.011, "PQ"); var d = Expr.Read(Notation.Split(b.E.Formula()).First(t => t.StartsWith("PQ")).Split('=').Last()); foreach (double x in xs) Close(d.At(_ => x), f[x] - g[x], 0.011, "formula of PQ"); b.Record().Press("next");
                // the level that the dolphin reaches once is its highest point
                double high = f.Values.Max(); b.Set("k", high - 1); Is(b.E.Formula().Contains("two"), b.E.Formula()); b.E.Record(); Is(b.E.Table.Rows.Count == 3, "two roots are refused"); b.Set("k", high).Wait(0.05); Is(b.E.Formula().Contains("one"), $"seed {seed}: {b.E.Formula()} {high}"); b.Record().Press("next").Wait(0.05);
                // the images, from the numbers in the names of the new graphs
                double tx = xs.OrderByDescending(x => f[x]).First(); var move = b.E.Controls.OfType<LabChoice>().First(c => c.Id == "move"); double H(string of, double x) { var inner = Expr.Read(of.Substring(of.IndexOf('(') + 1, of.IndexOf(')') - of.IndexOf('(') - 1)); double at = inner.At(_ => x); var tail = of.Substring(of.IndexOf(')') + 1).Replace(" ", ""); double v = f.TryGetValue(at, out double y) ? y : -99; return (of.Contains("-f") ? -v : v) + (tail == "" ? 0 : double.Parse(tail)); }
                foreach (var name in move.Options.ToArray())
                {
                    string of = Notation.Split(name)[1].Substring(4); b.Pick("move", name); double turned = of.Contains("-f") ? xs.Where(x => H(of, x) < 90).OrderBy(x => H(of, x)).First() : xs.OrderByDescending(x => H(of, x)).First();
                    b.E.Record(); Is(b.E.Table.Rows.Count == 4, "not yet"); if (b.E.Controls.First(c => c.Id == "tx").Visible()) b.Set("tx", turned); if (b.E.Controls.First(c => c.Id == "ty").Visible()) b.Set("ty", H(of, turned)); b.Wait(0.05); Is(b.E.Message.StartsWith("Right"), $"seed {seed} {name}: {b.E.Message}");
                }
                b.Record(); b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("compare-graphs: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("compare-graphs", seed); Func<double, double> F(string text) { var e = Expr.Read(text.Substring(text.IndexOf('=') + 1)); return x => e.At(_ => x); }
                var ask = Notation.Split(b.Q("Where f(x) ≥ g(x)").Ask); var f = F(ask[1]); var g = F(ask[3]); var A = NumbersIn(ask[5]); var B = NumbersIn(ask[7]); Close(f(A.x), A.y, 1e-9, "A on f"); Close(g(A.x), A.y, 1e-9, "A on g"); Close(f(B.x), B.y, 1e-9, "B on f"); Close(g(B.x), B.y, 1e-9, "B on g");
                var above = NumberLine.Read(b.Q("Where f(x) ≥ g(x)").Reply.Model); var signs = NumberLine.Read(b.Q("Where f(x)·g(x) < 0").Reply.Model); for (int i = -90; i <= 90; i++) { double x = i / 10.0; if (Math.Abs(f(x) - g(x)) > 1e-9) Is(above.Has(x) == f(x) > g(x), "above"); else Is(above.Has(x), "equal belongs"); Is(signs.Has(x) == f(x) * g(x) < -1e-9, $"seed {seed}: signs at {x}"); }
                var q = b.Q("Formula for the distance PQ"); var d = F(q.Reply.Model); double most = 0; for (int i = 0; i <= 400; i++) { double x = A.x + (B.x - A.x) * i / 400; Close(d(x), Math.Abs(f(x) - g(x)), 1e-9, "PQ"); most = Math.Max(most, Math.Abs(f(x) - g(x))); } Close(Expr.Read(b.Q("The longest PQ").Reply.Model).Value, most, 1e-5, "longest PQ");
                // count the changes of sign of f(x) − k for many levels
                f = F(Notation.Split(b.Q("Two roots for f(x) = k").Ask)[1]); var two = NumberLine.Read(b.Q("Two roots for f(x) = k").Reply.Model); var positive = NumberLine.Read(b.Q("Two positive roots for f(x) = k").Reply.Model);
                var many = Enumerable.Range(-300, 601).Select(j => (x: j / 50.0 + 0.003, y: f(j / 50.0 + 0.003))).ToArray(); for (int i = -40; i <= 40; i++) { double k = i / 4.0 + 0.1; int all = 0, plus = 0; for (int j = 1; j < many.Length; j++) if (many[j].y > k != many[j - 1].y > k) { all++; if (many[j - 1].x > 0) plus++; } Is(two.Has(k) == (all == 2), $"seed {seed}: {all} roots at {k}"); Is(positive.Has(k) == (plus == 2), $"seed {seed}: {plus} positive roots at {k}"); }
                // build a parabola with the given turning point, change it as the question says, and look for its turning point
                var t = Notation.Split(b.Q("New turning point").Ask); var T = NumbersIn(t.First(s => s.StartsWith("T("))); string change = t.Last(s => s.StartsWith("y =")); var inside = Expr.Read(change.Substring(change.IndexOf('(') + 1, change.IndexOf(')') - change.IndexOf('(') - 1)); double add = double.Parse(change.Substring(change.IndexOf(')') + 1).Replace(" ", ""));
                double N(double x) { double w = inside.At(_ => x); return 2 * (w - T.x) * (w - T.x) + T.y + add; } var (a2, b2, c2) = Through((-1, N(-1)), (0, N(0)), (2, N(2))); var got = NumbersIn(b.Q("New turning point").Reply.Model); Close(got.x, -b2 / (2 * a2), 1e-9, "x of T'"); Close(got.y, N(got.x), 1e-9, "y of T'");
            }
            // consistent accuracy: a wrong formula with a highest point gives its own longest PQ
            var c = new Bench("compare-graphs", 3); c.Q("Formula for the distance PQ").Type("-x^2 + 6x"); c.Q("Formula for the distance PQ").Type("-x^2 + 6x"); c.Q("The longest PQ").Type("9"); Is(c.Q("The longest PQ").Got == 2, "9 follows from the learner's own formula");
        });
        // ---- average-gradient-road
        yield return FunctionsScenes("average-gradient-road");
        yield return ("average-gradient-road: a learner finds all six cables from the heights of the stations", () =>
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var b = new Bench("average-gradient-road", seed); LabSlider S(string id) => (LabSlider)b.E.Controls.First(c => c.Id == id); double[] Places(LabSlider s) { var all = new List<double>(); for (double x = s.Min; x <= s.Max + 1e-9; x += 0.5) all.Add(Math.Round(x, 6)); return all.ToArray(); }
                double Gradient() { var p = NumbersIn(b.Read("A")); var q = NumbersIn(b.Read("B")); return (q.y - p.y) / (q.x - p.x); }
                double Goal(int i) => NumbersList(b.E.Message)[i];
                void Go(double x, double y) { for (int i = 0; i < 2; i++) { b.Set("a", x); b.Set("b", y); } Close(NumbersIn(b.Read("A")).x, x, 1e-9, "A"); Close(NumbersIn(b.Read("B")).x, y, 1e-9, "B"); b.Wait(0.02); Close(NumbersIn(b.Read("Average gradient")).x, Gradient(), 0.0011, $"seed {seed}: the reading"); }
                void Refused(string word) { int n = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == n && b.E.Message.Contains(word), $"seed {seed}: refused with '{word}': {b.E.Message}"); }
                // the heights, from the readings only
                var f = new Dictionary<double, double>(); var xs = Places(S("a")); b.Set("a", xs[0]); f[xs[0]] = NumbersIn(b.Read("A")).y; foreach (double x in xs.Skip(1)) { b.Set("b", x); f[x] = NumbersIn(b.Read("B")).y; }
                (double x, double y)[] With(double goal) => xs.SelectMany(x => xs.Where(y => y >= x + 1 && Math.Abs((f[y] - f[x]) / (y - x) - goal) < 0.002).Select(y => (x, y))).ToArray();
                Go(xs[0], xs[xs.Length - 2]); Refused("level"); Go(xs[4], xs[5]); Refused("too short"); var level = With(0); Is(level.Length >= 3, "level cables"); Go(level[1].x, level[1].y); b.Press("play").Wait(5); Is(b.E.Message.StartsWith("Both go"), b.E.Message); b.Record().Press("next");
                double goal = Goal(2); Is(goal < 0, "the second goal goes down: " + b.E.Message); Refused("not"); var down = With(goal); Is(down.Length >= 2, $"seed {seed}: {down.Length} cables with {goal}"); Go(down[0].x, down[0].y); b.Record().Press("next");
                Close(Goal(2), goal, 1e-9, "the same goal"); Refused("Move both"); Go(down[1].x, down[1].y); Close(down[0].x + down[0].y, down[1].x + down[1].y, 1e-9, "the same middle"); b.Record().Press("next").Wait(0.02);
                // B from the heights: the scene does not say the gradient, and exactly one place is right
                Is(b.Read("Average gradient") == "?" && b.E.Formula().Contains("?"), "the learner calculates"); goal = Goal(3); Close(NumbersIn(b.Read("A")).x, Goal(2), 1e-9, "a"); Refused("not"); Is(!S("a").Visible(), "A stays"); var right = Places(S("b")).Where(x => { b.Set("b", x); return Math.Abs(Gradient() - goal) < 0.002; }).Distinct().ToArray(); Is(right.Length == 1, $"seed {seed}: {right.Length} places for B"); b.Set("b", right[0]).Record().Press("next");
                // the cable that is 1 unit wide: each step is two times as steep
                goal = Goal(3); double old = double.NaN; var hits = new List<double>(); foreach (double x in Places(S("a")).Where(x => x % 1 == 0 && x < S("a").Max)) { b.Set("a", x); Close(NumbersIn(b.Read("B")).x - NumbersIn(b.Read("A")).x, 1, 1e-9, "1 unit"); double m = Gradient(); if (!double.IsNaN(old)) Close(Math.Abs(Math.Log2(m / old)), 1, 0.02, "two times"); old = m; if (Math.Abs(m - goal) < 0.002) hits.Add(x); }
                Is(hits.Count == 1, $"seed {seed}: {hits.Count} places for {goal}"); b.Set("a", hits[0] == S("a").Min ? hits[0] + 1 : hits[0] - 1); Refused("compare"); b.Set("a", hits[0]).Record().Press("next");
                // B comes closer to A. The last gradient is nearest to the number.
                Refused("far"); b.Set("gap", 3); double near = Gradient(); Refused("come close"); b.Set("gap", 4).Wait(0.02); double nearer = NumbersIn(b.Read("Average gradient")).x; Is(Math.Abs(near - nearer) < 0.06, "it settles"); b.Set("guess", Math.Round(nearer * 2) / 2); Close(S("guess").Value, nearer, 0.0051, "the number"); b.Record();
                // a row that is taken away can be made again
                if (seed == 1) { b.E.Table.Rows.RemoveAt(3); b.Press("next"); Is(b.E.Message.StartsWith("Task 4"), b.E.Message); b.Set("b", right[0]).Record(); Is(b.E.Message.Contains("All six"), b.E.Message); }
                b.AnswerAll(); Is(b.E.Percent == 100, "100%");
            }
        });
        yield return ("average-gradient-road: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("average-gradient-road", seed); Func<double, double> F(string text) { var e = Expr.Read(text.Substring(text.IndexOf('=') + 1)); return x => e.At(_ => x); } double End(string t) => NumbersList(t).Last();
                foreach (var name in new[] { "Average gradient of a parabola", "Average gradient of a hyperbola", "Average gradient of an exponential graph" })
                {   // the average of the gradients in many small steps is the average gradient
                    var q = b.Q(name); var t = Notation.Split(q.Ask); var f = F(t[1]); double x0 = End(t[3]), x1 = End(t[5]), sum = 0; Is(x1 > x0, "the order"); const int n = 40; double h = (x1 - x0) / n; for (int i = 0; i < n; i++) sum += (f(x0 + (i + 1) * h) - f(x0 + i * h)) / h; Is(Expr.Real(sum), "no asymptote in the interval"); Close(Expr.Read(q.Reply.Model).Value, sum / n, 1e-6, $"seed {seed}: {name}");
                    foreach (var s in q.Slips) Is(!Expr.Near(Expr.Read(s.Typed()).Value, sum / n), $"seed {seed}: the mistake {s.Code} gives the right answer"); Close(NumbersIn(q.Working().Last()).x, sum / n, 1e-6, "working");
                }
                {   // walk to the right until the average gradient is the given number
                    var q = b.Q("Find an end of the interval"); var t = Notation.Split(q.Ask); var f = F(t[1]); double x0 = End(t[3]), m = End(t[7]), found = double.NaN; int many = 0; for (int i = 1; i < 2000; i++) { double x = x0 + i / 100.0; if (Math.Abs((f(x) - f(x0)) / (x - x0) - m) < 1e-6) { found = x; many++; } } Is(many == 1, $"seed {seed}: {many} values of k"); Close(Expr.Read(q.Reply.Model).Value, found, 1e-6, "k");
                    var both = q.Working()[1].Trim('`').Split('='); var left = Expr.Read(both[0]); var right = Expr.Read(both[1]); foreach (double k in new[] { x0, found }) Close(left.At(_ => k), right.At(_ => k), 1e-6, "the equation in the working"); var zero = Notation.Split(q.Working()[2]); Close(Expr.Read(zero[1].Split('=')[0]).At(_ => found) + Expr.Read(zero[3].Split('=')[0]).At(_ => x0), 0, 1e-6, "the quadratic equation"); Close(Expr.Read(zero[1].Split('=')[0]).At(_ => 7.3), Expr.Read(zero[3].Split('=')[0]).At(_ => 7.3), 1e-6, "the factors");
                }
                {
                    var q = b.Q("Average gradient with letters"); var f = F(Notation.Split(q.Ask)[1]); var e = Expr.Read(q.Reply.Model); foreach (var (s, t) in new[] { (-3.2, 1.1), (0.4, 5.0), (2.0, -1.7) }) { double V(string n) => n == "s" ? s : t; Close(e.At(V), (f(t) - f(s)) / (t - s), 1e-9, "with letters"); foreach (var line in q.Working()) { var w = line.Trim('`').Split('='); Close(Expr.Read(w[w.Length - 1]).At(V), e.At(V), 1e-9, "line " + line); } }
                    var last = b.Q("The two ends come together"); double at = End(Notation.Split(last.Ask)[1]); Close(Expr.Read(last.Reply.Model).Value, (f(at + 1e-6) - f(at - 1e-6)) / 2e-6, 1e-6, "the ends together"); foreach (var s in last.Slips) Is(!Expr.Near(Expr.Read(s.Typed()).Value, Expr.Read(last.Reply.Model).Value), "the mistake " + s.Code);
                }
            }
            // consistent accuracy: a wrong formula gives its own number
            var c = new Bench("average-gradient-road", 3); var before = c.Q("Average gradient with letters"); before.Type("s + t + 20"); before.Type("s + t + 20"); var after = c.Q("The two ends come together"); double a = NumbersList(Notation.Split(after.Ask)[1]).Last(); after.Type(Exact.Num(2 * a + 20)); Is(before.Got == 0 && after.Got == 1, "the number follows from the learner's own formula");
        });
    }

    /// <summary>Every Show and Prove leaves a whole scene with readable names, and Show does not give the answer away.</summary>
    static (string, Action) FunctionsScenes(string id) => (id + ": every Show and Prove leaves a clear scene, and Show keeps the answer secret", () =>
    {
        for (int seed = 1; seed <= 12; seed++)
        {
            var b = new Bench(id, seed); var e = b.E; Is(e.Total >= 8 && e.Total <= 16 && e.Questions.Count >= 4 && e.Questions.Count <= 8, $"{e.Questions.Count} questions for {e.Total} marks");
            Is(e.Questions.Where(q => q.Reply != null || q.Check != null || q.Steps != null || q.Gaps != null).Sum(q => q.Marks) * 2 >= e.Total, "at least half of the marks for typed answers and drawings");
            foreach (var q in e.Questions)
            {
                string at = $"{id} seed {seed}, '{q.Concept}'"; q.Show?.Invoke(); for (int i = 0; i < 60; i++) e.Step(0.05); Whole(e, "after Show for " + q.Concept); NamesApart(e, "after Show for " + q.Concept);
                if (q.Show != null && q.Reply != null)
                {
                    string Flat(string t) => System.Text.RegularExpressions.Regex.Replace(t.Replace('−', '-').Replace("`", ""), @"col\(\w+ ; ([^()]*)\)|\s", "$1"); string key = Flat(q.Reply.Model), ask = Flat(q.Ask);
                    var seen = e.Scene.Signs.Where(s => s.Visible && s.Card).Select(s => s.Text).Concat(e.Readings.Select(r => r.Value())).Append(e.Message).Append(e.Formula?.Invoke() ?? "").ToArray();
                    if (key.Length >= 4 && !ask.Contains(key)) foreach (var t in seen) Is(!Flat(t).Contains(key), $"{at}: Show gives the answer {q.Reply.Model} in '{t}'");
                }
                Bench.Answer(q); Is(q.Got == q.Marks, at + ": full marks"); q.Prove?.Invoke(); for (int i = 0; i < 60; i++) e.Step(0.05); Whole(e, "after Prove for " + q.Concept); NamesApart(e, "after Prove for " + q.Concept);
            }
        }
    });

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
