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
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("function-scanner", seed); var q = b.Q("y-values for one x-value"); var side = Expr.Read(Notation.Split(q.Ask)[1].Split('=')[1]); double at = NumbersIn(q.Ask.Split(new[] { "stands at" }, StringSplitOptions.None)[1]).x;
                var ys = NumbersList(q.Reply.Model); Is(ys.Count == 2 && ys[0] == -ys[1] && ys[0] != 0 && Math.Abs(ys[0]) <= 4 && at <= 6, "two values"); foreach (double y in ys) Close(side.At(_ => y), at, 1e-9, "y");
                q = b.Q("x-values for one y-value"); var f = Expr.Read(Notation.Split(q.Ask)[1].Split('=')[1]); double level = NumbersIn(q.Ask.Split(new[] { "laser is at" }, StringSplitOptions.None)[1]).x; var xs = NumbersList(q.Reply.Model); Is(xs.Count == 2 && xs[0] < xs[1], "two values"); foreach (double x in xs) Close(f.At(_ => x), level, 1e-9, "x");
                double k = NumbersIn(b.Q("Restrict the domain").Reply.Model).x; for (double x = k; x < k + 6; x += 0.05) Is(f.At(_ => x + 0.05) > f.At(_ => x), "one-to-one from k"); Is(f.At(_ => k - 0.01) > f.At(_ => k), "k is the smallest");
                foreach (var o in b.Q("Which equations are functions").Options.Select((t, i) => (t, i)))
                {   // y is a function of x when no x in a fine list gives two y-values
                    var s = Notation.Split(o.t)[1].Split('='); Expr l = Expr.Read(s[0]), r = Expr.Read(s[1]); int most = 0;
                    for (double x = -8.03; x < 9; x += 0.1) { int n = 0; double last = double.NaN; for (double y = -9.0013; y < 9; y += 0.02) { double d = l.At(v => v == "x" ? x : y) - r.At(v => v == "x" ? x : y); if (last * d < 0) n++; last = d; } most = Math.Max(most, n); }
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
            for (int seed = 1; seed <= 60; seed++)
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
                var g = F(Notation.Split(b.Q("Asymptote").Ask)[1]); double q = NumbersIn(b.Q("Asymptote").Reply.Model).x; Close(g(-40), q, 1e-6, "asymptote"); Close(g(0), NumbersIn(b.Q("y-intercept").Reply.Model).y, 1e-9, "y-intercept");
                var range = NumberLine.Read(b.Q("Range").Reply.Model); for (double x = -3; x < 3; x += 0.4) Is(range.Has(g(x)) && !range.Has(2 * q - g(x)), "range"); Is(!range.Has(q), "not the asymptote");
                var many = b.Q("Which graphs decrease"); for (int i = 0; i < many.Options.Length; i++) { var f = F(Notation.Split(many.Options[i])[1]); bool falls = Enumerable.Range(-20, 40).All(k => f(k / 4.0 + 0.25) < f(k / 4.0)); Is(falls == many.Rights.Contains(i), many.Options[i]); }
                var parts = Notation.Split(b.Q("Find the equation").Ask); var h = F(b.Q("Find the equation").Reply.Model); double hq = NumbersIn(parts[3]).x; foreach (var pt in new[] { NumbersIn(parts[5]), NumbersIn(parts[7]) }) Close(h(pt.x), pt.y, 1e-9, "h goes through the point"); Close(Math.Min(Math.Abs(h(60) - hq), Math.Abs(h(-60) - hq)), 0, 1e-6, "h has the asymptote");
                var k0 = F(Notation.Split(b.Q("x-intercept").Ask)[3]); Close(k0(NumbersIn(b.Q("x-intercept").Reply.Model).x), 0, 1e-9, "root"); var w = b.Q("Doubling backwards"); double full = NumbersIn(w.Ask).x; Close(Math.Pow(2, NumbersIn(w.Reply.Model).x) / Math.Pow(2, full), 0.25, 1e-9, "a quarter");
            }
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
