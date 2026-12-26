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
        yield return ("compound-angle-ladder: the ladder can be climbed, and only the right hands count", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("compound-angle-ladder", seed); var random = new Random(seed); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "turn the hands first"); b.Press("turn").Wait(2);
                for (int n = 0; n < 4; n++)
                {
                    int a = 10 + 5 * random.Next(33), c = 10 + 5 * random.Next(15); if (a == c) a += 5; b.Set("alpha", a).Set("beta", c);
                    var pairs = n == 0 ? new[] { (0, 0) } : new[] { (0, 0), (0, 1), (1, 0), (1, 1) }; int good = 0;
                    foreach (var (i, j) in pairs) if (b.E.Table.Rows.Count == n) { if (n > 0) { ((LabChoice)b.E.Controls.First(x => x.Id == "first")).Set(i); ((LabChoice)b.E.Controls.First(x => x.Id == "second")).Set(j); } b.Wait(0.05); b.E.Record(); if (b.E.Table.Rows.Count > n) good++; }
                    Is(good == 1, "one pair of hands"); var row = b.E.Table.Rows[n]; double v = Expr.Read(row[0].Text.Trim('`').Replace("alpha", "x").Replace("beta", "y")).At(l => l == "x" ? a : c); Close(row[1].Number, v, 1e-9, row[0].Text); Close(row[2].Number, v, 1e-9, "with the rule");
                    // The hands in the scene stand as far apart as the angle in the cosine.
                    var hands = b.E.Scene.Props.Where(x => x.Model.Name == "TrigonometryHand").ToArray(); b.Wait(2); Close(Math.Cos((hands[0].Turn.Z - hands[1].Turn.Z) * D), v, 1e-9, "the hands");
                }
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total <= 16, $"{b.E.Total} marks");
            }
        });
        yield return ("compound-angle-ladder: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("compound-angle-ladder", seed); string at = $"seed {seed}: "; Expr In(string t) => Expr.Read(t.Replace("alpha", "x").Replace("beta", "y"));
                foreach (var c in new[] { "Exact value of a new angle", "Read the formula backwards" }) { var q = b.Q(c); Close(Expr.Read(q.Reply.Model).Value, Expr.Read(Notation.Split(q.Ask)[1]).Value, 1e-9, at + q.Ask); foreach (var l in q.Working()) Close(Expr.Read(l.Trim('`').Split('=').Last()).Value, Expr.Read(q.Reply.Model).Value, 1e-9, at + l); }
                // The last line of the derivation is equal to the first, for some angles; the line to leave out is not.
                var d = b.Q("Derive another formula").Steps; var left = In(d.Lines[0].Trim('`').Split('=')[0]); foreach (var l in d.Lines) Is(Expr.Same(left, In(l.Trim('`').Split('=').Last())), at + l); Is(!Expr.Same(left, In(d.Extra[0].Trim('`').TrimStart('='))), "the wrong line");
                // Search for the two angles, and work out the ratio with them.
                var two = b.Q("Two angles from two ratios"); var m = Notation.Split(two.Ask); double Find(double sin, string range) { var line = NumberLine.Read(range); double low = 0, best = 9; for (double t = 0.005; t < 360; t += 0.01) if (line.Has(t) && Math.Abs(Math.Sin(t * D) - sin) < best) { best = Math.Abs(Math.Sin(t * D) - sin); low = t; } return low; }
                double a = Find(NumbersIn(m[1].Split('=')[1]).x, m[3]), e = Find(NumbersIn(m[5].Split('=')[1]).x, m[7]); Close(In(m[9]).At(l => l == "x" ? a : e), Expr.Read(two.Reply.Model).Value, 3e-4, at + two.Ask);
                Close(Expr.Read(two.Working().Last().Trim('`').Split('=')[1]).Value, Expr.Read(two.Reply.Model).Value, 1e-9, at + two.Working().Last());
            }
        });
        yield return ("identity-balance: right cards keep it level, wrong cards tip it, and it is undefined where the graph has a gap", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("identity-balance", seed); var beam = b.E.Scene.Props.First(p => p.Model.Name == "TrigonometryBalance")["Beam"];
                for (int round = 0; round < 3; round++)
                {
                    // The beam needs time to swing, so its swing is watched once for each identity. Everything else is checked every time.
                    var sides = b.E.Formula().Trim('`').Split('='); Expr left = Expr.Read(sides[0]), right = Expr.Read(sides[1]); bool watch = seen.Add(sides[0]);
                    while (b.E.Controls.OfType<LabChoice>().FirstOrDefault(c => c.Visible()) is LabChoice card)
                    {
                        // Try each card. It moves the proof on exactly when it is equal to the right side for every x, but tried with the wrong cards first.
                        var order = card.Options.Select((o, i) => (o, i)).OrderBy(o => Expr.Same(Expr.Read(o.o.Trim('`')), right)).ToArray(); Is(order.Count(o => Expr.Same(Expr.Read(o.o.Trim('`')), right)) == 1, $"one right card in {string.Join(" ", card.Options)}");
                        for (int n = 0; n < 3; n++)
                        {
                            card.Set(order[n].i); bool tips = false; if (watch) foreach (double x in new[] { 20, 65, 100, 160, 200, 250, 310 }) { b.Set("x", x).Wait(2.5); if (Math.Abs(beam.Turn.Z) > 0.5) tips = true; } else b.Wait(0.1);
                            Is((!watch || tips == n < 2) && card.Visible() == n < 2, $"{order[n].o} for {sides[0]} = {sides[1]}");
                        }
                    }
                    // The denominators in the identity: undefined is where one of them is 0. It is found here by the values beside x, which jump or are the same limit, and by 0 in a denominator.
                    var under = new List<Expr>(); void Walk(Expr e) => e.Walk(q => { if (q.Op == "/") under.Add(q.Of[1]); if (q.Op == "tan") under.Add(Expr.Read("cos x")); }); Walk(left); Walk(right); int found = 0;
                    for (int x = 0; x <= 360; x += 5) { b.Set("x", x).Wait(0.03); bool zero = under.Any(u => Math.Abs(u.At(_ => x)) < 1e-9); Is((b.Read("Left pan") == "undefined") == zero, $"{sides[0]} = {sides[1]} at {x}°"); if (zero && found++ == 0) b.Record(); }
                    Is(found > 0 && b.E.Table.Rows.Count == round + 1, "recorded"); if (round < 2) b.Press("next");
                }
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total <= 16, $"{b.E.Total} marks");
            }
            Is(seen.Count == 7, $"{seen.Count} of 7 identities");
        });
        yield return ("identity-balance: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("identity-balance", seed); string at = $"seed {seed}: "; var forms = b.Q("The three forms of cos 2x"); for (int i = 0; i < 5; i++) Is(forms.Rights.Contains(i) == Expr.Same(Expr.Read("cos 2x"), Expr.Read(forms.Options[i].Trim('`'))), forms.Options[i]);
                foreach (var c in new[] { "Derive a double angle", "Prove an identity" })
                {
                    var q = b.Q(c); string Clean(string l) => l.Trim('`').Replace("\"LHS\"", "").Replace("= \"RHS\"", "").Trim(); var first = Expr.Read(Clean(q.Steps.Lines[0]).Split('=').Last());
                    foreach (var l in q.Steps.Lines) foreach (var part in Clean(l).Split('=').Where(p => p.Trim() != "")) Is(Expr.Same(first, Expr.Read(part)), at + l); Is(!Expr.Same(first, Expr.Read(Clean(q.Steps.Extra[0]).TrimStart('='))), at + "the wrong line " + q.Steps.Extra[0]);
                }
                var two = b.Q("Double angle from one ratio"); var m = Notation.Split(two.Ask); var line = NumberLine.Read(m[3]); double s = NumbersIn(m[1].Split('=')[1]).x, best = 9, angle = 0; foreach (double step in new[] { 0.05, 0.0005 }) { double low = step == 0.05 ? 90.0005 : angle - 0.05, high = step == 0.05 ? 270 : angle + 0.05; for (double t = low; t < high; t += step) if (line.Has(t) && Math.Abs(Math.Sin(t * D) - s) < best) { best = Math.Abs(Math.Sin(t * D) - s); angle = t; } }
                Close(Expr.Read(m[5].Replace("theta", "x")).At(_ => angle), Expr.Read(two.Reply.Model).Value, 1e-3, at + two.Ask);
                var none = b.Q("Where an expression is undefined"); var under = ((Func<Expr>)(() => { Expr d = null; Expr.Read(Notation.Split(none.Ask)[5]).Walk(e => { if (e.Op == "/") d = e.Of[1]; }); return d; }))(); string all = string.Join(" or ", Enumerable.Range(1, 179).Where(t => Math.Abs(under.At(_ => t)) < 1e-9).Select(t => $"x = {t}°")); Is(none.Reply.Judge(all).Is == Judged.Right, $"{at}{none.Ask}: {all}");
                var value = b.Q("Read a double angle backwards"); Close(Expr.Read(Notation.Split(value.Ask)[1]).Value, Expr.Read(value.Reply.Model).Value, 1e-9, at + value.Ask); Close(Expr.Read(value.Working()[0].Trim('`').TrimStart('=')).Value, Expr.Read(value.Reply.Model).Value, 1e-9, at + value.Working()[0]);
            }
        });
        yield return ("general-solution-coil: only the general solution can be recorded", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                var b = new Bench("general-solution-coil", seed); var random = new Random(seed);
                for (int n = 0; n < 3; n++)
                {
                    var eq = Notation.Split(b.Read("The equation"))[1].Split('='); var f = Expr.Read(eq[0].Replace("theta", "x")); double m = Expr.Read(eq[1]).Value; bool On(double t) => Math.Abs(f.At(_ => t) - m) < 1e-9; var turn = Enumerable.Range(0, 72).Select(i => i * 5.0).Where(On).ToArray(); Is(turn.Length == 2, b.Read("The equation"));
                    b.Pick("period", n == 2 ? "360°" : "180°"); b.Set("first", turn[0]); if (n < 2) b.Set("second", turn[1]); b.Wait(0.1); b.E.Record(); Is(b.E.Table.Rows.Count == n, "the wrong period must not count");
                    b.Pick("period", n == 2 ? "180°" : "360°"); if (n < 2) { b.Set("second", turn[0]).Wait(0.1); b.E.Record(); Is(b.E.Table.Rows.Count == n, "one family is not enough"); b.Set("second", turn[1] - 360 * random.Next(2)); }
                    foreach (var view in new[] { "a circle", "a graph", "a coil" }) b.Pick("look", view).Wait(1.2); b.Record(); Is(b.E.Table.Rows.Count == n + 1, "recorded");
                }
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total <= 16, $"{b.E.Total} marks");
            }
        });
        yield return ("general-solution-coil: the answers solve the equations, and no solution is missing", () =>
        {
            for (int seed = 1; seed <= 250; seed++)
            {
                var b = new Bench("general-solution-coil", seed);
                foreach (var c in new[] { "General solution with sin or cos", "General solution with tan", "General solution of a double angle", "An equation with sin and cos" })
                {
                    // Walk along two turns and collect every place where left − right changes sign, and compare with the families.
                    var q = b.Q(c); var sides = Notation.Split(q.Ask)[1].Split('='); Expr l = Expr.Read(sides[0]), r = Expr.Read(sides[1]); double G(double t) => l.At(_ => t) - r.At(_ => t); var found = new List<double>();
                    for (double t = -179.77; t < 540; t += 1.01) { double u = t + 1.01, p = G(t), s = G(u); if (p * s < 0 && Math.Abs(p) < 0.5 && Math.Abs(s) < 0.5) { for (int i = 0; i < 40; i++) { double h = (t + u) / 2; if (G(h) * p > 0) t = h; else u = h; } found.Add(t); t = u; } }
                    var mine = new List<double>(); foreach (var part in q.Reply.Model.Replace("x =", "").Split(new[] { " or " }, StringSplitOptions.None)) { var e = Expr.Read(part); for (int k = -20; k <= 20; k++) { double v = e.At(_ => k); if (v > -179.77 && v < 540) mine.Add(v); } }
                    mine = mine.Select(v => Math.Round(v, 2)).Distinct().OrderBy(v => v).ToList(); Is(mine.Count == found.Count, $"seed {seed}: {q.Ask}: {mine.Count} and {found.Count}"); for (int i = 0; i < mine.Count; i++) Close(mine[i], found[i], 0.02, $"seed {seed}: {q.Ask}");
                }
                var inside = b.Q("An equation that factorises"); var eq = Expr.Read(Notation.Split(inside.Ask)[3].Split('=')[0]); string all = string.Join(" or ", Enumerable.Range(-180, 361).Where(t => Math.Abs(eq.At(_ => t)) < 1e-9)); Is(inside.Reply.Judge(all).Is == Judged.Right, $"seed {seed}: {inside.Ask} {all}");
            }
        });
        yield return ("wave-printer: each order can be read from its marked points, and only the right print counts", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("wave-printer", seed);
                for (int n = 0; n < 3; n++)
                {
                    b.Wait(0.05); b.E.Record(); Is(b.E.Table.Rows.Count == n, "the starting print must not count");
                    var at = b.E.Scene.Signs.Where(s => s.Visible && s.Text.StartsWith("`(")).Select(s => NumbersList(s.Text)).ToArray(); double hi = at.Max(p => p[1]), lo = at.Min(p => p[1]);
                    // The highest and the lowest point give a and q; the distance between them gives k; the place of the highest point gives p.
                    if (n == 0) { double x = at.First(p => p[1] == hi)[0]; b.Set("a", (hi - lo) / 2 * (x > 0 ? 1 : -1)).Set("q", (hi + lo) / 2); }
                    else if (n == 1) { double x = at.First(p => p[1] == hi)[0], half = at.Min(p => p[1] == lo ? Math.Abs(p[0] - x) : 999), k = 180 / half; b.Set("a", (hi - lo) / 2).Set("k", k); double shift = -x; while (shift > 90) shift -= 360 / k; while (shift < -90) shift += 360 / k; b.Set("p", shift); }
                    else { var up = at.First(p => p[0] != 0); b.Set("k", 45 / up[0]).Set("q", at.First(p => p[0] == 0)[1]); }
                    b.Wait(0.1); b.Record(); var row = b.E.Table.Rows[n]; Close(row[5].Number, (n == 2 ? 180 : 360) / row[2].Number, 1e-9, "period"); if (n < 2) b.Press("next");
                }
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total <= 16, $"{b.E.Total} marks");
            }
        });
        yield return ("wave-printer: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("wave-printer", seed); string at = $"seed {seed}: "; Expr Right(string t) => Expr.Read(t.Split('=')[1]);
                var range = b.Q("Range"); var f = Right(Notation.Split(range.Ask)[1]); var all = Enumerable.Range(-360, 721).Select(x => f.At(_ => x)).ToArray(); var line = NumberLine.Read(range.Reply.Model); Is(line.Has(all.Max()) && line.Has(all.Min()) && !line.Has(all.Max() + 0.01) && !line.Has(all.Min() - 0.01), at + range.Ask);
                var period = b.Q("Period"); var g = Right(Notation.Split(period.Ask)[1]); double T = Expr.Read(period.Reply.Model).Value; bool Repeats(double d) => Enumerable.Range(0, 30).All(i => { double x = 1.3 + i * 11.7, u = g.At(_ => x), v = g.At(_ => x + d); return Math.Abs(u - v) < 1e-6 * Math.Max(1, u * u); }); Is(Repeats(T) && !Repeats(T / 2) && !Repeats(T / 3), at + period.Ask + T);
                var from = b.Q("Equation from a graph"); var h = Right(from.Reply.Model); var pts = Notation.Split(from.Ask).Where((t, i) => i % 2 == 1 && t.StartsWith("(")).Select(NumbersList).ToArray(); Is(pts.Length == 3, from.Ask); var values = Enumerable.Range(-720, 1441).Select(x => h.At(_ => x / 4.0)).ToArray();
                foreach (var p in pts) Close(h.At(_ => p[0]), p[1], 1e-9, at + from.Ask); Close(values.Max(), pts[0][1], 1e-9, at + "highest"); Close(values.Min(), pts[2][1], 1e-9, at + "lowest"); double a0 = Math.Min(pts[0][0], pts[1][0]), a1 = Math.Max(pts[0][0], pts[1][0]); for (double x = a0 + 2; x < a1 - 1; x += 1) Is(h.At(_ => x) < pts[0][1] - 1e-9, "next to each other"); Is(pts.All(p => Math.Abs(p[0]) <= 180), "on the cloth");
                var shift = b.Q("Shift a graph"); var n = NumbersList(shift.Ask); double by = n[0] * (shift.Ask.Contains("left") ? 1 : -1), up = n[1] * (shift.Ask.Contains("up") ? 1 : -1); var s0 = Right(Notation.Split(shift.Ask)[1]); var s1 = Right(shift.Reply.Model); foreach (double x in new[] { -77.0, 5, 131 }) Close(s1.At(_ => x - by), s0.At(_ => x) + up, 1e-9, at + shift.Ask);
                var above = b.Q("Where one graph is above the other"); var m = Notation.Split(above.Ask); Expr u1 = Right(m[1]), u2 = Right(m[3]); var where = NumberLine.Read(above.Reply.Model); var inside = NumberLine.Read(m[9]); for (double x = -180; x <= 180; x += 0.5) if (inside.Has(x) && Math.Abs(u1.At(_ => x) - u2.At(_ => x)) > 1e-9) Is(where.Has(x) == u1.At(_ => x) > u2.At(_ => x), $"{at}{above.Ask} at {x}"); else if (!inside.Has(x) || Math.Abs(u1.At(_ => x) - u2.At(_ => x)) <= 1e-9) Is(!where.Has(x), $"{at} the end {x}");
                var none = b.Q("When an equation has no solution"); var w = Expr.Read(Notation.Split(none.Ask)[3].Split('=')[0]); var no = NumberLine.Read(none.Reply.Model); var ws = Enumerable.Range(0, 361).Select(x => w.At(_ => x)).ToArray(); for (double t = -6; t <= 6; t += 0.25) Is(no.Has(t) == (t > ws.Max() + 1e-9 || t < ws.Min() - 1e-9), $"{at}{none.Ask} {t}");
            }
        });
        yield return ("triangle-rules: each camp needs the right parts and the right rule, and the results agree with the poles", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("triangle-rules", seed); string at = $"seed {seed}: "; double Far(V3 p, V3 q) => (p - q).Length * 10; double F(double y, double z, double x) => Math.Acos((y * y + z * z - x * x) / (2 * y * z)) / D;
                var pole = b.E.Scene.Props.Where(p => p.Model.Name == "TrigonometryPole").ToArray();
                for (int n = 0; n < 3; n++)
                {
                    b.Wait(0.05); double c = Far(pole[0].At, pole[1].At), a = Far(pole[1].At, pole[2].At), h = Far(pole[0].At, pole[2].At); string want = b.Read("The farmer asks for"); bool area = want.Contains("area"), angle = want.Contains("angle");
                    // Every set of three parts, with every rule: what the scene accepts must be exactly what is possible.
                    string shut = n == 0 ? "aBC" : n == 1 ? "ac" : area ? "c" : "ABC", parts = "abcABC"; int good = 0;
                    void Press(char p) => b.Press("m" + (parts.IndexOf(p) + 1));
                    foreach (char p in shut) { Press(p); Is(b.E.Message.Contains("can't measure"), at + "a shut part"); }
                    var free = parts.Where(p => !shut.Contains(p)).ToArray();
                    for (int i = 0; i < free.Length; i++) for (int j = i + 1; j < free.Length; j++) for (int k = j + 1; k < free.Length; k++) foreach (var rule in new[] { "sine rule", "cosine rule", "area rule" })
                    {
                        char x = free[i], y = free[j], z = free[k]; string set = $"{x}{y}{z}"; int sides = set.Count(char.IsLower); bool pair = set.Any(p => char.IsLower(p) && set.Contains(char.ToUpper(p)));
                        bool can = rule == "area rule" ? area && sides == 2 && !pair : rule == "cosine rule" ? !area && (angle ? sides == 3 : set == "bcA") : want.Contains("`a`") && sides == 1;
                        if (can) { good++; continue; } foreach (char p in set) Press(p); b.Pick("rule", rule); b.E.Record(); Is(b.E.Table.Rows.Count == n, $"{at}camp {n + 1}: {set} with the {rule} must not count"); foreach (char p in set) Press(p);
                    }
                    Is(good > 0, at + "the camp can be done"); string best = n == 0 ? "bcA" : n == 1 ? "bBC" : area ? "abC" : "abc"; foreach (char p in best) Press(p); b.Pick("rule", n == 1 ? "sine rule" : area ? "area rule" : "cosine rule"); b.Wait(0.05); b.Record();
                    string text = b.E.Table.Rows[n][3].Text; double got = NumbersList(text.Replace("`", ""))[0], s = (a + h + c) / 2; if (area) Close(got, Math.Sqrt(s * (s - a) * (s - h) * (s - c)), 0.6, at + "area by Heron"); else Close(got, angle ? F(a, h, c) : a, 0.06, at + text); b.Press("next");
                }
                // The last camp: count the triangles by walking along the line from A.
                double A = 0; bool two = false;
                for (double len = 30; len <= 130; len += 10)
                {
                    b.Set("swing", len).Wait(0.05); var sign = NumbersList(b.E.Formula()); A = sign[0]; double side = sign[1]; int fits = 0; double last = 0; for (double x = 0.5; x < 260; x += 0.25) { double d = side * side + x * x - 2 * side * x * Math.Cos(A * D) - len * len; if (x > 0.5 && d * last < 0) fits++; last = d; }
                    Is(b.Read("Triangles that fit") == fits.ToString(), $"{at}a = {len}: {fits} triangles"); foreach (var p in pole.Where(p => p.Visible)) Is(Math.Abs(p.At.X - b.E.Scene.Target.X) < b.E.Scene.SeenWide, $"{at}a = {len}: a corner is off the screen"); if (fits == 2 && !two) { two = true; b.Record(); var v = NumbersList(b.E.Table.Rows[3][3].Text.Replace("`", "")); Close(v[0] + v[1], 180, 0.11, "two angles"); Close(Math.Sin(v[0] * D) * len, side * Math.Sin(A * D), 0.3, "sine rule"); }
                }
                Is(two, at + "two triangles are possible"); b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 16, $"{b.E.Total} marks");
            }
        });
        yield return ("triangle-rules: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 250; seed++)
            {
                var b = new Bench("triangle-rules", seed); string at = $"seed {seed}: "; var q = b.Q("The ambiguous case"); var n = NumbersList(q.Ask.Replace("`", " ")); double A = n[0], side = n[1], a = n[2];
                // Build both triangles: B lies on the line from A where the distance to C is a. The angle at B comes from the coordinates.
                double cx = side * Math.Cos(A * D), cy = side * Math.Sin(A * D), half = Math.Sqrt(a * a - cy * cy); var all = new[] { cx + half, cx - half }.Select(x => { Is(x > 0.3, "a real triangle"); double back = Math.Atan2(0, -x), to = Math.Atan2(cy, cx - x); return Math.Abs(back - to) / D; }).ToArray(); var mine = Expr.Read(q.Reply.Model.Split('o')[0]).Value;
                Close(all.Min(), mine, 0.06, at + q.Ask); Is(q.Reply.Judge($"{Exact.Fixed(all[0], 1)}° or {Exact.Fixed(all[1], 1)}°").Is == Judged.Right, at + q.Ask);
                var three = b.Q("An angle from three sides"); n = NumbersList(three.Ask.Replace("`", " ")); double pr = n[0], qr = n[1], pq = n[2], best = 9, angle = 0; for (double t = 1; t < 179; t += 0.005) { double d = Math.Abs(new V3(pr * Math.Cos(t * D) - qr, pr * Math.Sin(t * D), 0).Length - pq); if (d < best) { best = d; angle = t; } } Close(Expr.Read(three.Reply.Model).Value, angle, 0.011, at + three.Ask);
            }
        });
    }
}
