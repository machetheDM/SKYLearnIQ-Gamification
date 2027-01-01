// Tests of the Grade 9 Mathematics items. Test names start with the id. The shelf itself is tested in MathsGrades.cs.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsGrade9()
    {
        foreach (var make in Grade9Maths.Shelf.Items)
            yield return (make().Id + ": grade 9: every picture fits, and the reasons are those of Grade 9", () =>
            {
                for (int seed = 1; seed <= 12; seed++)
                {
                    var e = make(); e.Start(seed); Fits(e, "at the start"); Clear9(e, "at the start");
                    foreach (var q in e.Questions)
                    {
                        if (q.Gaps != null && q.Gaps.Heads.Last() == "Reason")
                        {
                            foreach (var g in q.Gaps.All.Where((g, i) => q.Gaps.Rows.Any(row => Gaps.Columns(row).Last() == $"[{i}]"))) foreach (var o in g.Options) Is(Grade9Reason.Accepted(o), $"{e.Id}: '{o}' isn't a reason of Grade 9");
                            foreach (var row in q.Gaps.Rows) { string r = Gaps.Columns(row).Last(); Is(r == "" || r.StartsWith("[") || Grade9Reason.Accepted(r), $"{e.Id}: '{r}' isn't a reason of Grade 9"); }
                        }
                        q.Show?.Invoke(); for (int i = 0; i < 60; i++) e.Step(0.05); Whole(e, "after Show"); Clear9(e, "after Show for " + q.Concept); Fits(e, "after Show for " + q.Concept);
                        Bench.Answer(q); q.Prove?.Invoke(); for (int i = 0; i < 60; i++) e.Step(0.05); Whole(e, "after Prove"); Clear9(e, "after Prove for " + q.Concept); Fits(e, "after Prove for " + q.Concept);
                    }
                    if (e is MathsActivity) Is(e.Total >= 8 && e.Total <= 16 && e.Questions.Count >= 4 && e.Questions.Count <= 8, $"{e.Id}: {e.Questions.Count} questions for {e.Total} marks");
                }
            });
        yield return ("angle-detective: the five pairs, measured on the map, are equal or 180° as the learner must say", () =>
        {
            string[] pairs = { "Vertically opposite", "On a straight line", "Corresponding", "Alternate", "Co-interior" };
            for (int seed = 1; seed <= 150; seed++)
            {
                var b = new Bench("angle-detective", seed); var random = new Random(seed); (double x, double y) P(string n) { var z = Pins(b)[n]; return (z.x, z.y); }
                double Read(string n) => Exact9(b.E.Readings.First(r => r.Name == n).Value());
                foreach (int i in Enumerable.Range(0, 5).OrderBy(_ => random.Next()))
                {
                    b.Pick("pair", pairs[i]); b.Wait(0.04); Is(b.E.Readings[1].Value() == "?", "the second angle is hidden until the learner says what it is"); b.E.Record(); int rows = b.E.Table.Rows.Count;
                    bool same = i != 1 && i != 4; b.Press(same ? "sum" : "equal"); Is(b.E.Readings[1].Value() == "?" && b.E.Message.StartsWith("Look again"), "a wrong guess gives help"); MathsText("hint", b.E.Message); b.Press(same ? "equal" : "sum");
                    for (int k = 0; k < 4; k++)
                    {
                        b.Set("turn", 45 + random.Next(91)); b.Wait(0.04); double one = Read("First angle"), two = Read("Second angle"); Close(same ? one : 180 - one, two, 1e-9, pairs[i]);
                        // the formula names the two angles, and the map has their sizes at those places
                        var names = Regex.Matches(b.E.Formula(), @"hat\(([GH])\)_(\d)").Cast<Match>().Select(m => (m.Groups[1].Value, int.Parse(m.Groups[2].Value))).ToArray(); var seen = names.Select(n => Measured(b, n.Item1, n.Item2)).ToArray(); Close(seen[0], one, 1e-7, "first angle on the map"); Close(seen[1], two, 1e-7, "second angle on the map");
                        // and they lie as their name says
                        var (s1, s2) = (Side9(b, names[0]), Side9(b, names[1])); bool at = names[0].Item1 == names[1].Item1, inside = Inside(names[0].Item1, s1.up) && Inside(names[1].Item1, s2.up);
                        string what = at ? s1.left != s2.left && s1.up != s2.up ? pairs[0] : pairs[1] : s1 == s2 ? pairs[2] : inside && s1.left != s2.left ? pairs[3] : inside ? pairs[4] : "?"; Is(what == pairs[i], $"seed {seed}: {pairs[i]} lies as {what}");
                    }
                    b.E.Record(); Is(b.E.Table.Rows.Count == rows + 1, b.E.Message); var row = b.E.Table.Rows[rows]; Is(row[3].Text == (same ? "equal" : "together 180°") && (same ? row[1].Number == row[2].Number : row[1].Number + row[2].Number == 180), "the row"); b.E.Record(); Is(b.E.Table.Rows.Count == rows + 1, "a pair counts once");
                }
                Is(b.E.QuestionsOpen, "five pairs open the questions");
                // a street that is not parallel breaks exactly the three pairs of question 5
                b.Set("bend", 8).Set("turn", 70); var q5 = b.Q("Pairs that need parallel lines"); var right = q5.Rights.Select(r => q5.Options[r]).ToArray();
                for (int i = 0; i < 5; i++) { b.Pick("pair", pairs[i]); b.Wait(0.04); double one = Read("First angle"), two = Read("Second angle"); bool holds = i == 1 || i == 4 ? one + two == 180 : one == two; Is(holds == right.Any(o => o.StartsWith(pairs[i]) || i == 1 && o.EndsWith("straight line")), pairs[i] + " with a street that turns"); }
                // the two equations: x from every whole number, and the angles on the map have the sizes that x gives
                foreach (var (concept, up, equal) in new[] { ("Find x from alternate angles", ("A", "G", "H"), true), ("Find x from co-interior angles", ("B", "G", "H"), false) })
                {
                    var q = b.Q(concept); var e = Regex.Matches(q.Ask, @"= (\d?)x ([+-]) (\d+)°").Cast<Match>().Select(m => (k: m.Groups[1].Value == "" ? 1 : int.Parse(m.Groups[1].Value), c: (m.Groups[2].Value == "-" ? -1 : 1) * int.Parse(m.Groups[3].Value))).ToArray(); Is(e.Length == 2, q.Ask);
                    var fits = Enumerable.Range(1, 179).Where(x => { int u = e[0].k * x + e[0].c, v = e[1].k * x + e[1].c; return u > 0 && v > 0 && u < 180 && v < 180 && (equal ? u == v : u + v == 180); }).ToArray(); Is(fits.Length == 1 && Expr.Read(q.Reply.Model).Value == fits[0], $"{q.Ask}: {string.Join(",", fits)} and {q.Reply.Model}");
                    q.Show(); b.Wait(0.04); Close(EuclidBoard.Angle(P(up.Item1), P(up.Item2), P(up.Item3)), e[0].k * fits[0] + e[0].c, 1e-7, concept + ": the first angle on the map"); Close(EuclidBoard.Angle(P("G"), P("H"), P("D")), e[1].k * fits[0] + e[1].c, 1e-7, concept + ": the second angle on the map");
                }
                var last = b.Q("Parallel and perpendicular lines together"); last.Show(); b.Wait(0.04); Close(EuclidBoard.Angle(P("K"), P("H"), P("D")), 90, 1e-7, "HK is perpendicular to CD"); Close(EuclidBoard.Angle(P("G"), P("H"), P("K")), Expr.Read(last.Reply.Model).Value, 1e-7, "GHK"); Close(EuclidBoard.Angle(P("E"), P("G"), P("B")), NumbersList(last.Ask)[0], 1e-7, "EGB");
                // the steps with reasons: both sizes, from the map
                var chain = b.Q("Steps with reasons on parallel lines"); chain.Show(); b.Wait(0.04); for (int r = 0; r < 4; r++)
                {
                    string text = Gaps.Columns(chain.Gaps.Rows[r])[0]; var n = Regex.Match(text, @"hat\(([GH])\)_(\d)"); var gap = Regex.Match(text, @"\[(\d)\]"); string size = gap.Success ? chain.Gaps.All[int.Parse(gap.Groups[1].Value)].Options[chain.Gaps.All[int.Parse(gap.Groups[1].Value)].Right] : Regex.Match(text, @"(\d+)°").Value;
                    Close(Measured(b, n.Groups[1].Value, int.Parse(n.Groups[2].Value)), Exact9(size), 1e-7, text);
                }
            }
        });
        yield return ("triangle-corners: the four orders, measured on the paper, and the corners that fill the line", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("triangle-corners", seed); var random = new Random(seed); (double x, double y) P(string n) { var z = Pins(b)[n]; return (z.x, z.y); }
                double Side(string p, string q) => EuclidBoard.Length(P(p), P(q)); double At(string p, string v, string q) => EuclidBoard.Angle(P(p), P(v), P(q)); bool Same(double u, double v) => Math.Abs(u - v) < 1e-7;
                for (int order = 0; order < 4; order++)
                {
                    int tries = 0; foreach (var (x, y) in new[] { (55, 65), (100, 40), (70, 70), (45, 45), (60, 60), (35, 110), (60, 55) }.OrderBy(_ => random.Next()))
                    {
                        b.Set("b", 30).Set("c", 30).Set("b", x).Set("c", y); b.Wait(0.04); Close(At("A", "B", "C"), x, 1e-7, "B"); Close(At("A", "C", "B"), y, 1e-7, "C"); Close(At("B", "C", "D"), 180, 1e-4, "BCD is straight");
                        bool want = order == 0 || order == 1 && At("A", "B", "C") > 90 + 1e-6 || order == 2 && Same(Side("A", "B"), Side("A", "C")) && !Same(Side("A", "B"), Side("B", "C")) || order == 3 && Same(Side("A", "B"), Side("A", "C")) && Same(Side("A", "B"), Side("B", "C"));
                        b.E.Record(); Is(b.E.Table.Rows.Count == order, "not before the corners are at C: " + b.E.Message); b.Press("slide"); b.Wait(3); b.E.Record(); Is(b.E.Table.Rows.Count == order + (want ? 1 : 0), $"order {order + 1} with {x} and {y}: {b.E.Message}"); MathsText("hint", b.E.Message);
                        if (!want) continue; var r = b.E.Table.Rows[order]; Close(r[1].Number, At("B", "A", "C"), 1e-7, "A"); Close(r[1].Number + r[2].Number, r[5].Number, 1e-9, "the exterior angle"); Close(r[5].Number, At("A", "C", "D"), 1e-7, "ACD"); Is(r[4].Number == 180, "the sum"); tries++; break;
                    }
                    Is(tries == 1, "one of them fits order " + (order + 1));
                }
                Is(b.E.QuestionsOpen, "four orders open the questions");
                var q = b.Q("Sum of the angles of a triangle"); var n = NumbersList(q.Ask); Close(n[0] + n[1] + Expr.Read(q.Reply.Model).Value, 180, 1e-9, q.Ask); q.Show(); b.Wait(0.04); Close(At("B", "A", "C"), n[0], 1e-7, "A"); Close(At("A", "C", "B"), Expr.Read(q.Reply.Model).Value, 1e-7, "C");
                q = b.Q("Use the exterior angle"); q.Show(); b.Wait(0.04); n = NumbersList(q.Ask); Close(At("A", "C", "D"), n[0], 1e-7, "ACD"); Close(At("B", "A", "C"), n[1], 1e-7, "A"); Close(At("A", "B", "C"), Expr.Read(q.Reply.Model).Value, 1e-7, "B");
                q = b.Q("Isosceles triangle, with reasons"); q.Show(); b.Wait(0.04); Close(Side("A", "B"), Side("A", "C"), 1e-9, "AB = AC"); string Got(int i) => q.Gaps.All[i].Options[q.Gaps.All[i].Right]; Close(At("A", "C", "B"), Exact9(Got(2)), 1e-7, "ACB"); Close(At("A", "C", "D"), Exact9(Got(3)), 1e-7, "ACD"); Close(At("B", "A", "C"), NumbersList(q.Ask)[0], 1e-7, "A");
                q = b.Q("Find x from the angles of a triangle"); var parts = Regex.Matches(q.Ask, @"= (\d?)x(?: ([+-]) (\d+))?°").Cast<Match>().Select(m => (k: m.Groups[1].Value == "" ? 1 : int.Parse(m.Groups[1].Value), c: m.Groups[3].Value == "" ? 0 : (m.Groups[2].Value == "-" ? -1 : 1) * int.Parse(m.Groups[3].Value))).ToArray(); Is(parts.Length == 3, q.Ask);
                int found = Enumerable.Range(1, 179).Single(x => parts.Sum(p => p.k * x + p.c) == 180 && parts.All(p => p.k * x + p.c > 0)); Close(Expr.Read(q.Reply.Model).Value, found, 0, q.Ask); q.Show(); b.Wait(0.04); Close(At("B", "A", "C"), parts[0].k * found + parts[0].c, 1e-7, "A with x"); Close(At("A", "B", "C"), parts[1].k * found + parts[1].c, 1e-7, "B with x");
                q = b.Q("Why the angles of a triangle add up to 180°"); q.Show(); b.Wait(0.04); Close(At("A", "C", "E"), At("B", "A", "C"), 1e-7, "alternate"); Close(At("E", "C", "D"), At("A", "B", "C"), 1e-7, "corresponding");
            }
        });
        yield return ("exam-angles-footbridge: the answers agree with the bars, measured in the scene", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("exam-angles-footbridge", seed); b.Wait(0.04); double At(string p, string v, string q) { var z = Pins(b); return EuclidBoard.Angle((z[p].x, z[p].y), (z[v].x, z[v].y), (z[q].x, z[q].y)); } double Long(string p, string q) { var z = Pins(b); return EuclidBoard.Length((z[p].x, z[p].y), (z[q].x, z[q].y)); }
                double Model(string c) => Expr.Read(b.Q(c).Reply.Model).Value; var text = ((ExamProblem)b.E).Problem[2]; var n = Regex.Matches(text, @"= (\d?)x? ?([+-]?) ?(\d+)°").Cast<Match>().ToArray(); Is(n.Length == 3, text); int slope = int.Parse(n[0].Groups[1].Value + n[0].Groups[3].Value), a = int.Parse(n[1].Groups[3].Value), c = int.Parse(n[2].Groups[3].Value);
                Close(At("B", "Q", "R"), slope, 1e-7, "BQR"); Close(Long("Q", "P"), Long("Q", "R"), 1e-9, "QP = QR"); int x = Enumerable.Range(1, 179).Single(v => v + a == 2 * v - c); Close(Model("Find x from alternate angles"), x, 0, "x"); Close(At("Q", "S", "R"), x + a, 1e-7, "QSR"); Close(At("S", "R", "D"), 2 * x - c, 1e-7, "SRD");
                var g = b.Q("Angles of an isosceles triangle between parallel lines").Gaps.All; double Got(int i) => Exact9(g[i].Options[g[i].Right]); Close(At("Q", "R", "P"), Got(0), 1e-7, "QRP"); Close(At("Q", "P", "R"), Got(2), 1e-7, "QPR"); Close(At("P", "Q", "R"), Got(4), 1e-7, "PQR");
                Close(At("Q", "R", "D"), Model("Angles on a straight line"), 1e-7, "QRD"); Close(At("Q", "R", "S"), Model("Angle between two bars"), 1e-7, "QRS");
                var equal = Enumerable.Range(45, 31).Where(v => { b.Set("lean", v); b.Wait(0.04); return Math.Abs(Long("P", "R") - Long("Q", "R")) < 1e-9; }).ToArray(); Is(equal.Length == 1 && equal[0] == Model("Make a triangle equilateral"), "only one slope makes the sides equal");
            }
        });
        yield return ("exam-angles-footbridge: a wrong x carries on to the next answer", () =>
        {
            var b = new Bench("exam-angles-footbridge", 5); var q = b.Q("Find x from alternate angles"); double right = Expr.Read(q.Reply.Model).Value, angle = Expr.Read(b.Q("Angle between two bars").Reply.Model).Value; q.Type($"{right + 1}"); q.Type($"{right + 1}"); Is(q.Closed && q.Got == 0, "x is wrong"); var next = b.Q("Angle between two bars"); next.Type($"{angle - 2}"); Is(next.Closed && next.Got == next.Marks, "but the next step is right: " + next.Feedback);
        });
        yield return ("garden-beds: only the right two numbers are recorded, and the areas on the ground agree with the expression", () =>
        {
            for (int seed = 1; seed <= 120; seed++)
            {
                var b = new Bench("garden-beds", seed); var random = new Random(seed);
                for (int round = 0; round < 3; round++)
                {
                    var n = Regex.Match(b.E.Message, @"sides `(2?)x \+ (\d+)` and `x \+ (\d+)`"); Is(n.Success, b.E.Message); int p = n.Groups[1].Value == "" ? 1 : 2, u = int.Parse(n.Groups[2].Value), v = int.Parse(n.Groups[3].Value), mid = p * v + u, end = u * v;
                    foreach (var (m, c) in new[] { (0, end), (u + v, end + 1), (mid, u + v), (mid + 1, end), (mid, 0), (Math.Max(0, mid - 3), Math.Min(36, end + 3)) }.Where(t => t != (mid, end)))
                    {   // a wrong expression may fit for one value of x, and is never recorded
                        b.Set("mid", m).Set("end", c); foreach (double x in new[] { 1, 3, 1, 5.5 }) { b.Set("x", x); b.Wait(0.02); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, $"{m} and {c} are wrong"); MathsText("hint", b.E.Message); bool equal = Math.Abs((p * x + u) * (x + v) - p * x * x - m * x - c) < 1e-9; Is(b.E.Formula().Contains("!=") != equal, b.E.Formula()); }
                    }
                    b.Set("x", 2).Set("mid", mid).Set("end", end); b.E.Record(); Is(b.E.Table.Rows.Count == round, "one value of x is not enough"); foreach (double x in new[] { 1, 4.5, 8 }) { b.Set("x", x); b.Wait(0.02); var r = b.E.Readings.Select(q => q.Value()).ToArray(); Is(r[0] == r[1] && !b.E.Formula().Contains("!="), $"equal for {x}: {r[0]} and {r[1]}"); }
                    b.E.Record(); Is(b.E.Table.Rows.Count == round + 1, b.E.Message); if (round < 2) b.Press("next");
                }
                Is(b.E.QuestionsOpen, "three gardens open the questions");
                // every typed answer has the value of the expression in the question, for ten values of x
                foreach (var q in b.E.Questions.Where(q => q.Reply != null && q.Concept != "Coefficient of a term")) { var e = Expr.Read(Regex.Match(q.Ask, "`(.+)`").Groups[1].Value); var r = Expr.Read(q.Reply.Model); for (int i = 0; i < 10; i++) { double x = random.Next(-9, 10) + 0.5; Close(e.At(_ => x), r.At(_ => x), 1e-7, q.Ask); } }
            }
        });
        yield return ("cut-the-square: no cloth is lost, the pieces make a rectangle, and only its real sides are recorded", () =>
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var b = new Bench("cut-the-square", seed); var things = (List<Drawn>)typeof(Plane).GetField("things", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(b.E.Scene.Planes[0]);
                double Size((double x, double y)[] p) => Math.Abs(Enumerable.Range(0, p.Length).Sum(i => p[i].x * p[(i + 1) % p.Length].y - p[(i + 1) % p.Length].x * p[i].y)) / 2; Outline[] Cloth(string strip) => things.OfType<Outline>().Where(o => o.Visible && (o.Inside == "2F55B8" || o.Inside == strip)).ToArray();
                for (int round = 0; round < 3; round++)
                {
                    var n = Regex.Match(b.E.Message, @"corner of (\d) by"); int c = int.Parse(n.Groups[1].Value), k = b.E.Message.Contains("Two equal") ? 2 : 1; double x = 7 + seed % 7 * 0.5; b.Set("x", x); b.E.Record(); Is(b.E.Table.Rows.Count == round, "not before the cuts"); b.Press("corner").Wait(2).Press("strip").Wait(2);
                    var all = Cloth("C2410C"); Is(all.Length == 2, "two pieces"); Close(all.Sum(o => Size(o.Points)), x * x - c * c, 1e-7, "the area"); var at = all.SelectMany(o => o.Points).ToArray(); double wide = at.Max(q => q.x) - at.Min(q => q.x), high = at.Max(q => q.y) - at.Min(q => q.y); Close(wide, x + c, 1e-7, "the long side"); Close(high, x - c, 1e-7, "the short side"); Close(wide * high, x * x - c * c, 1e-7, "the pieces fill the rectangle");
                    foreach (var (u, v) in new[] { (c, 0), (c + 1, c), (c, c - 1), (c * 2 > 9 ? 9 : c * 2, c) }) { b.Set("plus", u).Set("minus", v); b.E.Record(); Is(b.E.Table.Rows.Count == round, b.E.Message); MathsText("hint", b.E.Message); }
                    b.Set("plus", c).Set("minus", c); if (k == 2) { b.E.Record(); Is(b.E.Table.Rows.Count == round && b.E.Message.Contains("How many"), "the number in front is missing"); b.Set("front", 2); } b.E.Record(); Is(b.E.Table.Rows.Count == round + 1, b.E.Message); if (round < 2) b.Press("next");
                }
                Is(b.E.QuestionsOpen, "three cloths open the questions");
                foreach (var q in b.E.Questions.Where(q => q.Reply != null)) { var e = Expr.Read(Regex.Match(q.Ask, "`(.+?)`").Groups[1].Value); var r = Expr.Read(q.Reply.Model); foreach (double x in new[] { 0.5, 1.5, -2.5, 12.5, -20.5 }) Close(e.At(_ => x), r.At(_ => x), 1e-7, q.Ask); }
            }
        });
        yield return ("exam-algebra-kraal: every answer agrees with the kraal, measured for several values of x", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-algebra-kraal", seed); var text = ((ExamProblem)b.E).Problem[1]; var n = Regex.Matches(text, @"x \+ (\d+)").Cast<Match>().Select(m => int.Parse(m.Groups[1].Value)).ToArray(); double At(string c, double x) => Expr.Read(b.Q(c).Reply.Model).At(_ => x);
                foreach (double x in new[] { 2, 3.5, 7 }) { double l = 2 * x + n[0], w = x + n[1]; Close(At("Perimeter with x", x), l + w + l + w, 1e-9, "perimeter"); Close(At("Multiply two brackets", x), l * w, 1e-9, "area"); Close(At("Subtract an area", x), l * w - x * x, 1e-9, "left"); }
                double v = double.Parse(Regex.Match(b.Q("Substitute a value for x").Ask, @"x = (\d+)").Groups[1].Value); Close(At("Substitute a value for x", 0), At("Subtract an area", v), 1e-9, "value");
                foreach (var c in new[] { "Factorise to find a side", "Factorise, and then divide" }) { var m = Regex.Match(b.Q(c).Ask, @"area of `(.+?)`.*?side is `(.+?)`"); Is(m.Success, c); foreach (double x in new[] { 1.5, 4, 9 }) Close(Expr.Read(m.Groups[2].Value).At(_ => x) * At(c, x), Expr.Read(m.Groups[1].Value).At(_ => x), 1e-7, c); }
            }
            var f = new Bench("exam-algebra-kraal", 3); var q = f.Q("Multiply two brackets"); var good = f.Q("Subtract an area"); string wrong = q.Slips[0].Typed(); q.Type(wrong); q.Type(wrong); var e = Expr.Read(wrong); good.Type($"x^2 + {e.At(_ => 0)}"); Is(good.Got == good.Marks, "the next step follows from a wrong area: " + good.Feedback);
        });
        yield return ("equation-balance: each step keeps the solution, a step on one side tips the balance, and only x alone is recorded", () =>
        {
            // the solution of a linear equation, by looking where both sides are equal
            double Root(string text) { var t = text.Split('='); var l = Expr.Read(t[0]); var r = Expr.Read(t[1]); double F(double x) => l.At(_ => x) - r.At(_ => x); double at0 = F(0), at1 = F(1); return at0 / (at0 - at1); }
            for (int seed = 1; seed <= 120; seed++)
            {
                var b = new Bench("equation-balance", seed); var random = new Random(seed); string Now() => Regex.Replace(b.E.Formula(), @"col\(\w+ ; ([^`]*?)\)(?= [=!]|`)", "$1").Trim('`').Replace("!=", "=");
                void Step(string op, string what, int n, bool both = true) { b.Pick("op", op); if (op == "Add" || op == "Subtract") b.Pick("what", what); b.Set("size", n).Press(both ? "both" : "one"); b.Wait(0.05); }
                for (int round = 0; round < 3; round++)
                {
                    string first = b.E.Readings[0].Value().Trim('`'); double x = Math.Round(Root(first)); Close(Root(first), x, 1e-9, first); Is(x > 0, first); b.E.Record(); Is(b.E.Table.Rows.Count == round, "not before x is alone");
                    Step("Add", "a number", 2, false); Is(b.E.Formula().Contains("!="), "one side only"); Is(!b.E.Controls.First(c => c.Id == "both").Visible(), "nothing more before Undo"); b.Press("undo"); Is(Now() == first, $"{Now()} and {first}");
                    for (int k = 0; k < 15; k++) { Step(new[] { "Add", "Subtract", "Multiply by", "Divide by" }[random.Next(4)], random.Next(2) == 0 ? "`x`" : "a number", 1 + random.Next(4)); Is(!b.E.Formula().Contains("!="), "the same on both sides keeps the balance"); if (!b.E.Controls.First(c => c.Id == "both").Visible()) break; if (Math.Abs(Expr.Read(Now().Split('=')[0]).At(_ => 3) - Expr.Read(Now().Split('=')[0]).At(_ => 4)) + Math.Abs(Expr.Read(Now().Split('=')[1]).At(_ => 3) - Expr.Read(Now().Split('=')[1]).At(_ => 4)) > 1e-9) Close(Root(Now()), x, 1e-7, $"{first} became {Now()}"); MathsText("hint", b.E.Message); }
                    if (b.E.Controls.First(c => c.Id == "again").Visible()) b.Press("again");
                    // the way of the memo: x to one side, numbers to the other, and then the coefficient
                    double L(double v) => Expr.Read(Now().Split('=')[0]).At(_ => v); double R(double v) => Expr.Read(Now().Split('=')[1]).At(_ => v); int c = (int)Math.Round(R(1) - R(0)); if (c > 0) Step("Subtract", "`x`", c); int d = (int)Math.Round(L(0)); if (d != 0) Step(d > 0 ? "Subtract" : "Add", "a number", Math.Abs(d)); double a = L(1) - L(0); if (a > 1.001) Step("Divide by", "", (int)Math.Round(a)); if (a < 0.999) Step("Multiply by", "", (int)Math.Round(1 / a));
                    Is(b.E.Message.Contains($"`x = {x}`"), b.E.Message); b.E.Record(); Is(b.E.Table.Rows.Count == round + 1 && b.E.Table.Rows[round][2].Number == x, b.E.Message); if (round < 2) b.Press("next");
                }
                Is(b.E.QuestionsOpen, "three equations open the questions");
                foreach (var q in b.E.Questions.Where(q => q.Reply != null))
                {   // a search finds the same solutions, and no other whole number fits
                    var t = Regex.Match(q.Ask, "Solve for `x`: `(.+?)`").Groups[1].Value.Split('='); var l = Expr.Read(t[0]); var r = Expr.Read(t[1]); var all = Enumerable.Range(-400, 801).Where(x => Math.Abs(l.At(_ => x) - r.At(_ => x)) < 1e-9).ToArray(); var said = Regex.Matches(q.Reply.Model, @"-?\d+").Cast<Match>().Select(m => int.Parse(m.Value)).OrderBy(v => v).ToArray(); Is(all.SequenceEqual(said), $"{q.Ask}: {string.Join(",", all)} and {q.Reply.Model}");
                }
            }
        });
        yield return ("exam-equations-hall: a search through the sentences finds the same answers", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("exam-equations-hall", seed); var p = ((ExamProblem)b.E).Problem; double Model(string c) => Expr.Read(b.Q(c).Reply.Model).Value; var n1 = NumbersList(p[1]); var n2 = NumbersList(p[2]); var n3 = NumbersList(p[3]);
                int x = Enumerable.Range(1, 200).Single(v => v + v + n1[1] + 2 * v == n1[0]); Close(Model("Solve a linear equation"), x, 0, "x"); Close(Model("Answer the question that is asked"), 2 * x, 0, "third row"); int w = Enumerable.Range(1, 60).Single(v => v * (v + n2[1]) == n2[0]); Close(Model("An area that leads to a quadratic equation"), w, 0, "width");
                int adults = Enumerable.Range(0, (int)n3[0] + 1).Single(v => v * n3[2] + (n3[0] - v) * n3[3] == n3[1]); Close(Model("One letter for two unknown numbers"), adults, 0, "adults"); var q = b.Q("Turn words into an equation"); foreach (var ok in new[] { $"4x + {n1[1]} = {n1[0]}", $"{n1[0]} = x + x + {n1[1]} + 2x", $"4x = {n1[0] - n1[1]}" }) Is(q.Reply.Judge(ok).Is == Judged.Right, ok);
                b.Set("first", x); b.Wait(0.05); Is(b.E.Scene.Props.Count(c => c.Visible && c.Model.Name == "ProbabilityChair") == n1[0], "the chairs in the scene are all the chairs");
            }
        });
        yield return ("data-story: the last ball is the median, the level beam shows the mean, and a far ball moves only the mean", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("data-story", seed); var x = NumbersList(b.E.Readings[0].Value().Replace("\u00a0", " ")).OrderBy(v => v).ToArray(); Is(x.Length == 9, "nine values"); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "not before one ball is left");
                for (int i = 0; i < 4; i++) b.Press("take"); Is(!b.E.Controls.First(c => c.Id == "take").Visible(), "the last ball stays"); b.E.Record(); Close(b.E.Table.Rows[0][2].Number, x[4], 0, "median");
                b.Press("next"); b.E.Record(); Is(b.E.Table.Rows.Count == 1, "not before the beam is level"); double at = x.Average(); b.Set("pivot", at); b.Wait(3); b.E.Record(); Close(b.E.Table.Rows[1][1].Number, at, 1e-9, "mean");
                b.Press("next"); b.E.Record(); Is(b.E.Table.Rows.Count == 2, "not before the ball is far"); b.Set("value", 20); b.Wait(1); b.E.Record(); Close(b.E.Table.Rows[2][1].Number, at + (20 - x[8]) / 9, 1e-9, "the mean moves"); Close(b.E.Table.Rows[2][2].Number, x[4], 0, "the median stays"); Is(b.E.QuestionsOpen, "open");
                double Model(string c) => Expr.Read(b.Q(c).Reply.Model.Replace(",", ".")).Value; double[] After(string c, string from) { var q = b.Q(c).Ask.Replace("\u00a0", " "); return NumbersList(q.Substring(q.IndexOf(from) + from.Length)).ToArray(); }
                var w = After("Mean", "school"); Is(w.Length == 8, "eight values"); Array.Sort(w); Close(Model("Mean"), w.Sum() / 8, 1e-9, "mean"); Close(Model("Median"), (w[3] + w[4]) / 2, 1e-9, "median"); Close(Model("Range"), w[7] - w[0], 1e-9, "range");
                var t = Regex.Matches(b.Q("Mean with negative numbers").Ask.Split("were")[1].Replace('\u2212', '-'), @"-?\d+").Cast<Match>().Select(m => double.Parse(m.Value)).ToArray(); Close(Model("Mean with negative numbers"), t.Average(), 1e-9, "temperatures");
                var m5 = After("Find a value from the mean", "tests is"); Close((m5.Skip(1).Take(4).Sum() + Model("Find a value from the mean")) / 5, m5[0], 1e-9, "fifth mark");
                var f = After("Mean from a frequency table", "have."); Is(f[0] + f[2] + f[4] + f[6] == 20, "20 learners"); Close(Model("Mean from a frequency table"), (f[2] * f[3] + f[4] * f[5] + f[6] * f[7]) / 20, 1e-9, "frequency table");
            }
        });
        yield return ("exam-data-mealies: the plants stand where the words say, and a count of the data gives the answers", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-data-mealies", seed); var p = ((ExamProblem)b.E).Problem; double Model(string c) => Expr.Read(b.Q(c).Reply.Model.Replace(",", ".")).Value; var y = NumbersList(p[1].Replace("\u00a0", " ").Split("are:")[1]).ToArray(); var lone = NumbersList(p[3].Split("This plant")[1]); Is(y.Length == 10, "ten plants");
                var x = new double[10]; for (int i = 0; i < 10; i++) { b.Set("look", i + 1); var r = b.E.Readings[0].Value(); if (r.StartsWith("no")) { x[i] = lone[0]; Close(y[i], lone[1], 0, "the last plant"); } else { var v = NumbersList(r); x[i] = v[0]; Close(v[1], y[i], 0, "height"); } }
                Is(x.Zip(x.Skip(1), (u, v) => v > u).All(t => t), "from the least to the most water"); var q = b.Q("Draw a point of a scatter plot"); b.Set("px", lone[1] / 10).Set("py", lone[0] * 10); Is(q.Check().Is != Judged.Right, "the numbers the other way round"); b.Set("px", lone[0]).Set("py", lone[1]); Is(q.Check().Is == Judged.Right, "the point");
                // the outlier is the plant whose removal makes the correlation strongest
                double R(int without) => StatisticsTool.Line(Enumerable.Range(0, 10).Where(i => i != without).Select(i => (x[i], y[i])).ToArray()).r; int odd = Enumerable.Range(0, 10).OrderByDescending(R).First(); Close(Model("Find the outlier"), x[odd], 0, "outlier"); var s = y.OrderBy(v => v).ToArray(); Close(Model("Median"), (s[4] + s[5]) / 2, 0, "median");
                Close(NumbersList(b.Q("Mean without the outlier").Ask.Split("is ")[1])[0], y.Average(), 1e-9, "the mean in the question"); Close(Model("Mean without the outlier"), Enumerable.Range(0, 10).Where(i => i != odd).Average(i => y[i]), 1e-9, "mean without"); double at = NumbersList(b.Q("Estimate from a scatter plot").Ask)[0]; Is(!x.Contains(at) && at > x[0] && at < x[9], "inside the data");
                double near = y[Array.FindLastIndex(x, v => v < at)], next = y[Array.FindIndex(x, v => v > at)]; if (near > 60 && next > 60) Is(b.Q("Estimate from a scatter plot").Reply.Judge($"{Math.Round((near + next) / 2)}").Is == Judged.Right, $"halfway between the neighbours {near} and {next}");
            }
        });
        yield return ("exam-chance-two-boxes: counting the cells of the table gives every answer, and many draws come close to it", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-chance-two-boxes", seed); var p = ((ExamProblem)b.E).Problem; double Model(string c) => Expr.Read(b.Q(c).Reply.Model.Replace(",", ".")).Value; var n = NumbersList(p[1]).Select(v => (int)v).ToArray(); var pairs = (from i in Enumerable.Range(0, n[0] + n[1]) from j in Enumerable.Range(0, n[2] + n[3]) select (a: i < n[0], b: j < n[2])).ToArray(); double Share(Func<(bool a, bool b), bool> f) => pairs.Count(f) / (double)pairs.Length;
                Close(Model("Probability of one event"), Share(q => q.a), 1e-9, "one"); Close(Model("Count all the outcomes"), pairs.Length, 0, "pairs"); Close(Model("Two events together"), Share(q => q.a && q.b), 1e-9, "both"); Close(Model("Add the ends of the tree"), Share(q => q.a != q.b), 1e-9, "different"); double day = NumbersList(b.Q("How often to expect it").Ask.Split(',')[1])[0]; Close(Model("How often to expect it"), day * Share(q => q.a && q.b), 1e-9, "prizes");
                var t = b.Q("Probabilities on a tree diagram").Gaps; double Right(int k) { var x = Regex.Matches(t.All[k].Options[t.All[k].Right], @"\d+"); return double.Parse(x[0].Value) / double.Parse(x[1].Value); } Close(Right(0), Share(q => !q.a), 1e-9, "blue A"); Close(Right(1), Share(q => q.b), 1e-9, "red B"); Close(Right(2), Right(1), 1e-9, "box B stays the same"); Close(Right(3), 1 - Right(2), 1e-9, "blue B");
                foreach (var c in new[] { "Two events together", "Add the ends of the tree" }) { var q = b.Q(c); Bench.Answer(q); q.Prove(); b.Wait(0.05); Close(NumbersList(b.E.Readings[0].Value())[0] / pairs.Length, Model(c), 1e-9, "the marked cells"); }
                if (seed < 20) { for (int k = 0; k < 100; k++) b.Press("draw20"); var w = NumbersList(b.E.Readings[1].Value()); Close(w[1], 2000, 0, "draws"); Close(w[0] / 2000, Share(q => q.a && q.b), 0.05, "many draws"); }
            }
        });
        yield return ("line-graphs: only the line that was asked is recorded, and putting the points into the equations gives the answers", () =>
        {
            for (int seed = 1; seed <= 150; seed++)
            {
                var b = new Bench("line-graphs", seed); var e = b.E; (double m, double c) Line(string t) { var r = Expr.Read(t.Substring(t.IndexOf('=') + 1)); double c0 = r.At(_ => 0); return (r.At(_ => 1) - c0, c0); }
                for (int round = 0; round < 4; round++)
                {
                    b.Wait(0.05); var rings = e.Scene.Planes[0]; double m, c; if (e.Message.Contains("rings")) { var at = e.Scene.Signs.Where(s => s.Visible && (s.Text == "P" || s.Text == "Q")).ToArray(); Is(at.Length == 2, "two rings"); m = c = double.NaN; } else (m, c) = Line(Regex.Match(e.Message, "`(y = .+?)`").Groups[1].Value);
                    // the learner tries the lines one after the other: exactly one of them is accepted
                    int good = 0; for (int k = -5; k <= 5 && good == 0; k++) for (int w = 1; w <= 5 && good == 0; w++) for (int h = -6; h <= 6; h++)
                    {
                        b.Set("c", k).Set("run", w).Set("rise", h); int before = e.Table.Rows.Count; e.Record(); MathsText("hint", e.Message); if (e.Table.Rows.Count == before) { if (!double.IsNaN(m)) Is(Math.Abs((double)h / w - m) + Math.Abs(k - c) > 1e-9, "the right line was refused"); continue; }
                        good++; if (!double.IsNaN(m)) { Close((double)h / w, m, 1e-9, "gradient"); Close(k, c, 1e-9, "intercept"); } var said = Line(e.Table.Rows[round][2].Text.Trim('`')); Close(said.m, (double)h / w, 1e-9, "table"); Close(said.c, k, 1e-9, "table"); break;
                    }
                    Is(good == 1, $"round {round + 1} can be done"); if (round < 3) b.Press("next");
                }
                Is(e.QuestionsOpen, "open"); double[] In(string concept) => NumbersSigned(b.Q(concept).Ask); string Eq(string concept) => Regex.Match(b.Q(concept).Ask, @"`([^`]*y = [^`]+|[^`]*y = \d+)`").Groups[1].Value; double Model(string concept) => Expr.Read(b.Q(concept).Reply.Model).Value; double[] P(string concept) => NumbersSigned(b.Q(concept).Reply.Model);
                Close(Model("Gradient from an equation"), Line(Eq("Gradient from an equation")).m, 1e-9, "gradient"); var l = Line(Eq("x-intercept")); var at2 = P("x-intercept"); Close(l.m * at2[0] + l.c, at2[1], 1e-9, "on the line"); Close(at2[1], 0, 0, "on the axis");
                var t = In("Gradient through two points"); Close(Model("Gradient through two points"), (t[3] - t[1]) / (t[2] - t[0]), 1e-9, "two points"); t = In("Equation of a line through two points"); l = Line(b.Q("Equation of a line through two points").Reply.Model); Close(l.m * t[0] + l.c, t[1], 1e-9, "through P"); Close(l.m * t[2] + l.c, t[3], 1e-9, "through Q");
                var a = NumbersSigned(Eq("Intercept of a line in another form")); var y = P("Intercept of a line in another form"); Close(a[0] * y[0] + a[1] * y[1], a[2], 1e-9, "on the line"); Close(y[0], 0, 0, "on the axis"); l = Line(Regex.Matches(b.Q("A point on a line").Ask, "`([^`]+)`")[1].Groups[1].Value); Close(l.m * Model("A point on a line") + l.c, NumbersSigned(b.Q("A point on a line").Ask)[0], 1e-9, "k");
            }
        });
        yield return ("exam-graphs-two-tanks: the tanks, minute by minute, give the answers", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-graphs-two-tanks", seed); double Model(string c) => Expr.Read(b.Q(c).Reply.Model.Replace(",", ".")).Value; double start = Model("Read the y-intercept"), rate = Model("Gradient from a graph"); var n = NumbersList(((ExamProblem)b.E).Problem[2]);
                double a = start, c = n[0]; int meet = -1, empty = -1; for (int m = 0; m <= 20; m++) { if (a == c) meet = m; if (a == 0 && empty < 0) { empty = m; break; } a = Math.Max(0, a + rate); c += n[1]; } Close(Model("Where two graphs meet"), meet, 0, "the same"); Close(Model("Read the x-intercept"), empty, 0, "empty"); Close(Model("Use the equation"), n[0] + n[1] * meet, 0, "litres");
                var l = Expr.Read(b.Q("Equation of a line from a story").Reply.Model.Split('=')[1]); Close(l.At(_ => 0), n[0], 0, "start"); Close(l.At(_ => 1) - l.At(_ => 0), n[1], 0, "pump"); foreach (var q in b.E.Questions) Bench.Answer(q); b.Set("time", meet); b.Wait(0.1); var v = NumbersList(b.E.Readings[1].Value()); Close(v[0], v[1], 0, "the two readings");
            }
        });
        yield return ("pattern-builder: only the rule that fits every figure is recorded, and the rules give the printed terms", () =>
        {
            for (int seed = 1; seed <= 120; seed++)
            {
                var b = new Bench("pattern-builder", seed); var e = b.E; int Blocks() => e.Scene.Shapes.Take(3).Sum(x => x.Visible ? x.Triangles.Length / 36 : 0);
                for (int round = 0; round < 3; round++)
                {
                    var t = new int[9]; for (int n = 1; n <= 8; n++) { b.Set("number", n); b.Wait(0.05); t[n] = (int)NumbersList(e.Readings[0].Value())[0]; if (Blocks() > 0) Is(Blocks() == t[n], $"{Blocks()} tiles in the scene, {t[n]} said"); }
                    int good = 0; for (int k = 0; k < 2; k++) for (int a = 1; a <= (k == 0 ? 8 : 1); a++) for (int c = -4; c <= 8; c++)
                    {
                        if (good > 0) continue; b.Pick("kind", k == 0 ? "a number times `n`" : "`n^2`"); if (k == 0) b.Set("times", a); b.Set("plus", c); int before = e.Table.Rows.Count; e.Record(); MathsText("hint", e.Message); bool fits = Enumerable.Range(1, 8).All(n => (k == 0 ? a * n : n * n) + c == t[n]); Is(fits == (e.Table.Rows.Count > before), $"round {round + 1}: {a}n + {c}"); if (fits) good++;
                    }
                    Is(good == 1, "one rule fits"); if (round < 2) b.Press("next");
                }
                Is(e.QuestionsOpen, "open"); int[] T(string c) => NumbersList(Regex.Match(b.Q(c).Ask, @"`(\d+(?: ; \d+)+) ; \.\.\.`").Groups[1].Value).Select(v => (int)v).ToArray(); double Model(string c) => Expr.Read(b.Q(c).Reply.Model).Value; var x = T("The next term"); Close(Model("The next term"), 2 * x[3] - x[2], 0, "next");
                x = T("The rule of a pattern with a constant difference"); var rule = Expr.Read(b.Q("The rule of a pattern with a constant difference").Reply.Model); for (int n = 1; n <= 4; n++) Close(rule.At(_ => n), x[n - 1], 1e-9, "term"); int far = int.Parse(Regex.Match(b.Q("A term far away").Ask, @"term (\d+)").Groups[1].Value), v0 = x[0]; for (int n = 1; n < far; n++) v0 += x[1] - x[0]; Close(Model("A term far away"), v0, 0, "far"); int goal = int.Parse(Regex.Match(b.Q("Which term has this value?").Ask, @"equal to (\d+)").Groups[1].Value), at = 1; for (v0 = x[0]; v0 < goal; v0 += x[1] - x[0]) at++; Is(v0 == goal, "a term"); Close(Model("Which term has this value?"), at, 0, "number");
                x = T("A pattern with square numbers"); rule = Expr.Read(b.Q("A pattern with square numbers").Reply.Model); for (int n = 1; n <= 4; n++) Close(rule.At(_ => n), x[n - 1], 1e-9, "square"); var q = b.Q("Input and output").Ask; var f = Expr.Read(Regex.Match(q, "y = ([^`]+)`").Groups[1].Value); Close(Model("Input and output"), f.At(_ => double.Parse(Regex.Match(q, @"`x = (-\d+)`").Groups[1].Value)), 1e-9, "output");
            }
        });
        yield return ("exam-patterns-tables: the chairs in the hall, counted, give the rules and the answers", () =>
        {
            for (int seed = 1; seed <= 120; seed++)
            {
                var b = new Bench("exam-patterns-tables", seed); double Model(string c) => Expr.Read(b.Q(c).Reply.Model).Value; int Count(int n, string way) { b.Pick("way", way); b.Set("number", n); b.Wait(0.05); return b.E.Scene.Props.Count(p => p.Visible && p.Model.Name == "ProbabilityChair"); }
                var t = Enumerable.Range(1, 6).Select(n => Count(n, "together")).ToArray(); var a = Enumerable.Range(1, 6).Select(n => Count(n, "apart")).ToArray(); var rt = Expr.Read(b.Q("The rule of a pattern with a constant difference").Reply.Model); var ra = Expr.Read(b.Q("Compare two patterns").Reply.Model); for (int n = 1; n <= 6; n++) { Close(rt.At(_ => n), t[n - 1], 0, "together"); Close(ra.At(_ => n), a[n - 1], 0, "apart"); }
                Close(Model("The next figure"), t[3], 0, "4 tables"); Close(Model("A term far away"), rt.At(_ => NumbersList(b.Q("A term far away").Ask)[0]), 0, "far"); double people = NumbersList(b.Q("Use the rule backwards").Ask)[0]; int need = Enumerable.Range(1, 200).First(n => rt.At(_ => n) >= people); Close(Model("Use the rule backwards"), need, 0, "enough"); double k = NumbersList(b.Q("The difference between two rules").Ask)[0]; Close(Model("The difference between two rules"), ra.At(_ => k) - rt.At(_ => k), 0, "more");
            }
        });
        yield return ("integer-steps: the counters left over are the number on the line, and only the step that was asked is recorded", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("integer-steps", seed); var e = b.E;
                for (int round = 0; round < 4; round++)
                {
                    int from = (int)NumbersSigned(e.Readings[0].Value())[0], to = (int)NumbersSigned(e.Readings[1].Value())[0]; bool take = e.Message.Contains("TAKE AWAY"), many = e.Message.Contains("two or more"), add = e.Message.Contains("only ADD"); int good = 0; (string, string, int, int) right = default;
                    foreach (var act in new[] { "Add", "Take away" }) foreach (var what in new[] { "yellow (+1)", "red (−1)" }) for (int g = 1; g <= 4; g++) for (int k = 1; k <= 12; k++)
                    {
                        b.Pick("act", act); b.Pick("what", what); b.Set("groups", g).Set("each", k); b.Press("do"); if (!e.Controls.First(c => c.Id == "undo").Visible()) { Is(g * k > 12, $"{g} times {k}"); continue; } b.Wait(0.02);
                        int after = from + (act == "Add" ? 1 : -1) * (what[0] == 'y' ? 1 : -1) * g * k; var left = e.Scene.Signs.Where(x => x.Visible && (x.Text.EndsWith(" yellow") || x.Text.EndsWith(" red"))).ToDictionary(x => x.Text.Split(' ')[1], x => int.Parse(x.Text.Split(' ')[0])); Is(left["yellow"] - left["red"] == after, $"{act} {g} x {k} {what} from {from}: {left["yellow"]} and {left["red"]}");
                        var f = e.Formula().Trim('`').Split('='); Close(Expr.Read(f[0]).Value, after, 1e-9, e.Formula()); Close(Expr.Read(f[1]).Value, after, 1e-9, e.Formula()); bool fits = after == to && (!take || act == "Take away") && (!add || act == "Add") && (!many || g > 1); if (fits) { good++; right = (act, what, g, k); } else { e.Record(); Is(e.Table.Rows.Count == round, "not this step"); MathsText("hint", e.Message); } b.Press("undo");
                    }
                    Is(good > 0, "the round can be done"); b.Pick("act", right.Item1); b.Pick("what", right.Item2); b.Set("groups", right.Item3).Set("each", right.Item4); b.Press("do"); e.Record(); Is(e.Table.Rows.Count == round + 1, e.Message); if (round < 3) b.Press("next");
                }
                Is(e.QuestionsOpen, "open"); foreach (var q in e.Questions.Where(q => q.Ask.Contains("Calculate"))) { string text = Regex.Match(q.Ask, "`([^`]+)`").Groups[1].Value; Close(Expr.Read(q.Reply.Model).Value, Expr.Read(text).Value, 1e-9, q.Ask); }
                var w = NumbersSigned(b.Q("Negative numbers in a story").Ask); double temperature = w[0]; for (int i = 0; i < w[3 - 1 + (w.Length > 4 ? 1 : 0)]; i++) temperature -= w[w.Length - 1]; Close(Expr.Read(b.Q("Negative numbers in a story").Reply.Model).Value, temperature, 1e-9, b.Q("Negative numbers in a story").Ask + string.Join(",", w));
            }
        });
        yield return ("exponent-stacks: the one power is equal to the powers of the round, for more than one number", () =>
        {
            for (int seed = 1; seed <= 120; seed++)
            {
                var b = new Bench("exponent-stacks", seed); var e = b.E; double V(string t, double a) => Expr.Read(t).At(_ => a);
                for (int round = 0; round < 4; round++)
                {
                    string start = Regex.Match(e.Message, "`([^`]+)`").Groups[1].Value; if (e.Message.Contains("Cancel")) { e.Record(); Is(e.Table.Rows.Count == round, "not before the pairs are cancelled"); while (e.Controls.First(c => c.Id == "cancel").Visible()) b.Press("cancel"); var n = NumbersList(e.Readings[0].Value() + " " + e.Readings[1].Value()); Is(n.Count(v => v == 0) == 1, "pairs are left"); Close(Math.Pow(1.7, n[0] - n[1]), V(start, 1.7), 1e-9, "the blocks that are left"); }
                    int good = 0; for (int k = -8; k <= 16 && good == 0; k++) { b.Set("answer", k); bool same = Math.Abs(Math.Pow(1.7, k) / V(start, 1.7) - 1) < 1e-9 && Math.Abs(Math.Pow(0.6, k) / V(start, 0.6) - 1) < 1e-9; e.Record(); MathsText("hint", e.Message); Is(same == (e.Table.Rows.Count == round + 1), $"{start} and {k}"); if (same) good++; } Is(good == 1, "one exponent"); if (round < 3) b.Press("next");
                }
                Is(e.QuestionsOpen, "open"); foreach (var c in new[] { "Multiply and divide powers", "Negative and zero exponents" }) { var q = b.Q(c); Close(V(q.Reply.Model, 0), V(Regex.Match(q.Ask, "`([^`]+)`").Groups[1].Value, 0), 1e-9, q.Ask); } foreach (var c in new[] { "A power of a product", "Simplify a fraction with powers" }) { var q = b.Q(c); double At(string t) => Expr.Read(t).At(n => n == "a" ? 1.3 : n == "b" ? 0.7 : 1.9); Close(At(q.Reply.Model) / At(Regex.Match(q.Ask, "`([^`]+)`").Groups[1].Value), 1, 1e-9, q.Ask); }
                var eq = Regex.Match(b.Q("An equation with an unknown exponent").Ask, "`([^`]+=[^`]+)`").Groups[1].Value.Split('='); double x = V(b.Q("An equation with an unknown exponent").Reply.Model, 0); Close(V(eq[0], x), V(eq[1], x), 1e-9, "exponent"); var sc = b.Q("Scientific notation"); double number = double.Parse(Regex.Match(sc.Ask, @"0,\d+").Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); Close(V(sc.Options[sc.Right].Trim('`'), 0) / number, 1, 1e-9, "scientific");
            }
        });
        yield return ("exam-exponents-paper: folding step by step gives the same numbers", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-exponents-paper", seed); double Model(string c) => Expr.Read(b.Q(c).Reply.Model.Replace(" ", "")).Value; long Fold(int n) { long v = 1; for (int i = 0; i < n; i++) v += v; return v; } double paper = double.Parse(Regex.Match(((ExamProblem)b.E).Problem[0], @"0,0\d").Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                Close(Model("Powers of 2"), Fold(5), 0, "5 folds"); var rule = Expr.Read(b.Q("A rule with an exponent").Reply.Model); for (int n = 0; n < 9; n++) Close(rule.At(_ => n), Fold(n), 1e-9, "rule"); Close(Fold((int)Model("Write a number as a power")), NumbersList(b.Q("Write a number as a power").Ask)[0], 0, "how many folds"); Close(Model("Powers in a calculation"), Fold((int)NumbersList(b.Q("Powers in a calculation").Ask)[0]) * paper, 1e-9, "thick"); var w = NumbersList(b.Q("Divide powers").Ask); Close(Model("Divide powers"), (double)Fold((int)w[1]) / Fold((int)w[0]), 1e-9, "times as thick");
                var s = b.Q("Scientific notation"); Close(Expr.Read(Regex.Match(s.Options[s.Right], "`([^`]+)`").Groups[1].Value).Value / (paper / 1000), 1, 1e-9, "metres"); var a = b.Q("Negative exponents"); Close(Expr.Read(a.Options[a.Right].Trim('`')).Value, 0.125, 1e-12, "area");
            }
        });
        yield return ("measure-shapes: the triangle on the wall, measured, agrees with every record and answer", () =>
        {
            for (int seed = 1; seed <= 120; seed++)
            {
                var b = new Bench("measure-shapes", seed); var e = b.E; double Model(string c) => double.Parse(b.Q(c).Reply.Model.Replace(" ", "").Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); double[] In(string c) => NumbersList(b.Q(c).Ask).ToArray();
                for (int round = 0; round < 4; round++)
                {
                    var n = NumbersList(e.Message.Substring(8)); if (round < 2)
                    {   // the learner tries every whole side
                        int good = 0; for (int s = 1; s <= 16 && good == 0; s++) { b.Set("side", s); b.Wait(0.02); double[] t = round == 0 ? new[] { n[0], n[1], s } : new[] { n[1], (double)s, n[0] }; bool right = Math.Abs(t[0] * t[0] + t[1] * t[1] - t[2] * t[2]) < 1e-9; e.Record(); Is(right == (e.Table.Rows.Count == round + 1), e.Message); if (right) good++; } Is(good == 1, "one side fits");
                    }
                    else { double angle = Math.Acos((n[0] * n[0] + n[1] * n[1] - n[2] * n[2]) / (2 * n[0] * n[1])) * 180 / Math.PI; bool yes = Math.Abs(angle - 90) < 1e-6; b.Pick("kind", yes ? "no right angle" : "a right angle"); e.Record(); Is(e.Table.Rows.Count == round, "the wrong choice"); MathsText("hint", e.Message); b.Pick("kind", yes ? "a right angle" : "no right angle"); e.Record(); Is(e.Table.Rows.Count == round + 1, e.Message); }
                    if (round < 3) b.Press("next");
                }
                Is(e.QuestionsOpen, "open"); var q = In("Find the hypotenuse"); Close(Model("Find the hypotenuse"), Math.Sqrt(q[0] * q[0] + q[1] * q[1]), 1e-9, "hypotenuse"); q = In("Find a short side"); double x = Model("Find a short side"); Close(q[1] * q[1] + x * x, q[0] * q[0], 1e-9, "short side"); q = In("Round a length"); Close(Model("Round a length"), Math.Sqrt(q[0] * q[0] + q[1] * q[1]), 0.00501, "diagonal");
                q = In("Pythagoras in a story"); Close(Model("Pythagoras in a story"), Math.Sqrt(q[2] * q[2] - q[0] * q[0]) - q[1], 0.00501, "ladder"); q = In("Height and area of an isosceles triangle"); double p = (2 * q[0] + q[1]) / 2; Close(Model("Height and area of an isosceles triangle"), Math.Sqrt(p * (p - q[0]) * (p - q[0]) * (p - q[1])), 1e-9, "Heron"); q = In("Test for a right angle"); var o = b.Q("Test for a right angle"); Is(q[0] * q[0] + q[1] * q[1] != q[2] * q[2] && o.Options[o.Right].StartsWith("No, because") && o.Options[o.Right].Contains($"{q[2] * q[2]}"), "no right angle");
            }
        });
        yield return ("circle-slices: the slices keep their area, and the answers agree with the formulas", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("circle-slices", seed); var e = b.E; for (int i = 0; i < 3; i++) { e.Record(); Is(e.Table.Rows.Count == i, "not before one full turn"); b.Set("turn", 100); b.Wait(0.05); e.Record(); var row = e.Table.Rows[i]; Close(row[2].Number / row[1].Number, Math.PI, 1e-9, "the same number each time"); b.Press("next"); }
                double R() => NumbersList(e.Readings[0].Value())[0]; double Area() { double sum = 0; foreach (var s in e.Scene.Shapes.Where(x => x.Colour == "FB923C" || x.Colour == "60A5FA")) for (int k = 0; k < s.Triangles.Length; k += 3) { (double X, double Y) P(int i) => (s.Points[3 * s.Triangles[i]], s.Points[3 * s.Triangles[i] + 1]); var (p, q, t) = (P(k), P(k + 1), P(k + 2)); sum += Math.Abs((q.X - p.X) * (t.Y - p.Y) - (t.X - p.X) * (q.Y - p.Y)) / 2; } return sum; }
                foreach (int o in new[] { 0, 50, 100 }) { b.Set("slices", 24).Set("open", o); b.Wait(0.05); double a = Area(); Close(a / (Math.PI * R() * R()), 1, 0.01, "the area of the slices"); } e.Record(); Is(e.Table.Rows.Count == 4 && e.QuestionsOpen, e.Message);
                double Model(string c) => double.Parse(b.Q(c).Reply.Model.Replace(" ", "").Replace("\u00a0", "").Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); double[] In(string c) => NumbersList(b.Q(c).Ask.Replace("\u00a0", "")).ToArray(); double d = In("Circumference")[0]; Close(Model("Circumference") / d, 3.14, 1e-9, "wheel"); double r = In("Area of a circle")[0]; Close(Model("Area of a circle"), 3.14 * r * r, 1e-9, "area"); Close(2 * 3.14 * Model("Radius from the circumference"), In("Radius from the circumference")[0], 1e-9, "table"); d = In("Perimeter of a half circle")[0]; Close(Model("Perimeter of a half circle"), d * 2.57, 1e-9, "window"); d = In("Area of a shape with a hole")[0]; Close(Model("Area of a shape with a hole"), d * d * 0.215, 1e-9, "left over");
            }
        });
        yield return ("nets-and-solids: folding keeps the area of the cardboard, the closed net has the right size, and the records agree with it", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("nets-and-solids", seed); var e = b.E; var ink = new HashSet<string> { "D6B98C", "60A5FA", "FB923C", "4ADE80", "F472B6", "FACC15", "A78BFA" };
                V3[] Corners() => e.Scene.Shapes.Where(s => s.Visible && ink.Contains(s.Colour)).SelectMany(s => Enumerable.Range(0, s.Points.Length / 3).Select(i => new V3(s.Points[3 * i], s.Points[3 * i + 1], s.Points[3 * i + 2]))).ToArray();
                double Area() { double sum = 0; foreach (var s in e.Scene.Shapes.Where(s => s.Visible && ink.Contains(s.Colour))) { V3 P(int i) => new V3(s.Points[3 * i], s.Points[3 * i + 1], s.Points[3 * i + 2]); for (int k = 0; k < s.Triangles.Length; k += 3) sum += V3.Cross(P(s.Triangles[k + 1]) - P(s.Triangles[k]), P(s.Triangles[k + 2]) - P(s.Triangles[k])).Length / 4; } return sum; }
                for (int round = 0; round < 3; round++)
                {
                    e.Record(); Is(e.Table.Rows.Count == round, "not before painting"); var areas = new List<double>(); foreach (int t in new[] { 0, 30, 70, 100 }) { b.Set("fold", t); b.Wait(0.05); areas.Add(Area()); } Close(areas.Max() / areas.Min(), 1, 0.005, $"the cardboard doesn't stretch: {string.Join(", ", areas)}");
                    var c = Corners(); double w = c.Max(p => p.X) - c.Min(p => p.X), d = c.Max(p => p.Z) - c.Min(p => p.Z), h = c.Max(p => p.Y) - c.Min(p => p.Y); while (e.Controls.First(k => k.Id == "paint").Visible()) b.Press("paint"); e.Record(); Is(e.Table.Rows.Count == round, "not before filling"); b.Set("layers", 8); b.Wait(0.05); e.Record(); Is(e.Table.Rows.Count == round + 1, e.Message);
                    var row = e.Table.Rows[round]; Close(row[1].Number / areas[0], 1, 0.005, "surface area"); double v = round == 0 ? w * d * h : round == 1 ? w * d * h / 2 : Math.PI * w * w / 4 * h; Close(row[2].Number / v, 1, 0.01, $"volume of {row[0].Text}: {w} by {d} by {h}"); if (round < 2) b.Press("next");
                }
                Is(e.QuestionsOpen, "open"); double Model(string q) => double.Parse(b.Q(q).Reply.Model.Replace(" ", "").Replace("\u00a0", "").Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); double[] In(string q) => NumbersList(b.Q(q).Ask).ToArray();
                var n = In("Surface area of a rectangular prism"); Close(Model("Surface area of a rectangular prism"), 2 * (n[0] * n[1] + n[1] * n[2] + n[0] * n[2]), 0, "box"); n = In("Volume of a cylinder"); Close(Model("Volume of a cylinder"), 3.14 * n[0] * n[0] * n[1], 1e-6, "tin"); n = In("Surface area of a triangular prism"); double half = (n[0] + n[1] + n[2]) / 2; Close(Model("Surface area of a triangular prism"), 2 * Math.Sqrt(half * (half - n[0]) * (half - n[1]) * (half - n[2])) + 2 * half * n[3], 1e-6, "prism"); n = In("Capacity in litres"); Close(Model("Capacity in litres"), n[0] / 10 * n[1] / 10 * n[2] / 10, 1e-9, "litres are cubic decimetres");
            }
        });
        yield return ("exam-measurement-playground: the plan on the ground, measured with small steps, gives the answers", () =>
        {
            for (int seed = 1; seed <= 120; seed++)
            {
                var b = new Bench("exam-measurement-playground", seed); var p = ((ExamProblem)b.E).Problem; double Model(string q) => double.Parse(b.Q(q).Reply.Model.Replace(" ", "").Replace("\u00a0", "").Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); double l = NumbersList(p[1])[0], w = NumbersList(p[1])[1], k = NumbersList(p[2])[0];
                // the height of the playground above every small piece of the ground line, and the length of its edge
                double area = 0, pit = 0, edge = 0; int n = 20000; double Top(double x) => x < 0 ? w * (x + k) / k : x <= l ? w : w / 2 + Math.Sqrt(Math.Max(0, w * w / 4 - (x - l) * (x - l))); double Low(double x) => x <= l ? 0 : w - Top(x); double x0 = -k, x1 = l + w / 2, step = (x1 - x0) / n; for (int i = 0; i < n; i++) { double a = x0 + i * step, m = a + step / 2, piece = (Top(m) - Low(m)) * step; if (m <= l) area += piece; else pit += piece; edge += Math.Sqrt(step * step + Math.Pow(Top(a + step) - Top(a), 2)) + Math.Sqrt(step * step + Math.Pow(Low(a + step) - Low(a), 2)); }
                Close(Model("Area of a composite shape") / area, 1, 0.001, "area"); Close(Model("Area of a half circle") / pit, 1, 0.002, "pit"); Close(Model("Perimeter of a composite shape") / edge, 1, 0.005, "fence"); Close(Model("Find the hypotenuse"), Math.Sqrt(w * w + k * k), 1e-9, "sloping side"); double deep = double.Parse(Regex.Match(b.Q("Volume from an area").Ask, @"0,\d").Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); Close(Model("Volume from an area"), Model("Area of a half circle") * deep, 1e-3, "sand"); double cover = NumbersList(b.Q("Round up in a story").Ask)[0], bags = Model("Round up in a story"); Is(bags * cover >= k * w / 2 && (bags - 1) * cover < k * w / 2, "bags");
            }
        });
        yield return ("move-the-shape: exactly one kind of move takes the flag to the dashed flag, and its rule is true for every corner", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("move-the-shape", seed); var e = b.E; string[] kinds = { "Translation", "Reflection in the `x`-axis", "Reflection in the `y`-axis", "Reflection in `y = x`", "Enlargement from the origin", "Half turn about the origin" };
                for (int round = 0; round < 5; round++)
                {
                    b.Wait(0.05); var a = NumbersSigned(e.Readings[0].Value()); int good = 0;
                    IEnumerable<(string, string, double)[]> Tries() { for (int x = -10; x <= 10; x++) for (int y = -10; y <= 10; y++) yield return new[] { ("right", "", (double)x), ("up", "", y) }; foreach (int k in new[] { 1, 2, 3, 5 }) yield return new[] { ("kind", kinds[k], 0.0) }; for (int k = 1; k <= 4; k++) yield return new[] { ("kind", kinds[4], 0.0), ("factor", "", k) }; }
                    foreach (var go in Tries()) { if (good > 0) break; if (go[0].Item1 != "kind") b.Pick("kind", kinds[0]); foreach (var (id, text, v) in go) if (id == "kind") b.Pick("kind", text); else b.Set(id, v); b.Press("move"); if (!e.Message.Contains("exactly")) continue; var after = NumbersSigned(e.Readings[1].Value()); var rule = Regex.Match(e.Formula(), @"-> \((.+) ; (.+)\)`").Groups; Close(Expr.Read(rule[1].Value).At(n => n == "x" ? a[0] : a[1]), after[0], 1e-9, e.Formula()); Close(Expr.Read(rule[2].Value).At(n => n == "x" ? a[0] : a[1]), after[1], 1e-9, e.Formula()); e.Record(); Is(e.Table.Rows.Count == round + 1, e.Message); good++; }
                    Is(good == 1, $"round {round + 1} can be done"); if (round < 4) b.Press("next");
                }
                Is(e.QuestionsOpen, "open"); double[] In(string c) => NumbersSigned(b.Q(c).Ask); double[] P(string c) => NumbersSigned(b.Q(c).Reply.Model); var q = In("Reflection in the x-axis"); var r = P("Reflection in the x-axis"); Is(q[0] == r[0] && q[1] == -r[1], "x-axis"); q = In("Half turn about the origin"); r = P("Half turn about the origin"); Is(q[0] == -r[0] && q[1] == -r[1], "half turn"); q = In("Reflection in y = x"); r = P("Reflection in y = x"); Is(q[0] == r[1] && q[1] == r[0], "y = x"); q = In("The same translation"); r = P("The same translation"); Is(r[0] - q[4] == q[2] - q[0] && r[1] - q[5] == q[3] - q[1], "equal steps"); q = In("Two moves, one after the other"); r = P("Two moves, one after the other"); Is(r[0] == q[0] && r[1] == -q[1] - q[2], "two moves"); q = In("Area of an enlargement"); Close(P("Area of an enlargement")[0], q[0] * q[1] * q[1], 0, "area"); q = In("Find the scale factor"); double f = P("Find the scale factor")[0]; Is(q[0] * f == q[2] && q[1] * f == q[3], "factor");
            }
        });
        yield return ("exam-transformations-wall: the picture, the reply and the size of the triangle agree", () =>
        {
            for (int seed = 1; seed <= 150; seed++)
            {
                var b = new Bench("exam-transformations-wall", seed); var p = ((ExamProblem)b.E).Problem; b.Wait(0.05); double[] At(string n) => NumbersSigned(b.Q(n).Reply.Model); var c = At("Read a point"); var mirror = At("Reflection in the x-axis"); var moved = At("Translate a point"); var way = NumbersList(p[3]); double left = way[1], up = way[2], k = NumbersList(p[4])[0];
                double ax = mirror[0], ay = -mirror[1], bx = moved[0] + left, by = moved[1] - up; Is(bx == ax && by == c[1] && c[0] > bx && ay > by, "right angle at B"); double area = Math.Abs(ax * (by - c[1]) + bx * (c[1] - ay) + c[0] * (ay - by)) / 2; Close(At("Area on a grid")[0], area, 0, "area"); Close(At("Area of an enlargement")[0], Math.Abs(k * ax * (k * by - k * c[1]) + k * bx * (k * c[1] - k * ay) + k * c[0] * (k * ay - k * by)) / 2, 1e-9, "enlarged"); Is(b.Q("Write a rule for a translation").Options[b.Q("Write a rule for a translation").Right].Contains($"x - {left} ; y + {up}"), "rule");
            }
        });
        yield return ("twin-triangles: the slider finds every triangle with the three facts, and the sides and angles that are drawn obey them", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("twin-triangles", seed); var e = b.E; var seen = new HashSet<string>();
                for (int round = 0; round < 6; round++)
                {
                    var slider = e.Controls.OfType<LabSlider>().Single(s => s.Visible == null || s.Visible()); string facts = e.Formula(); double Fact(string n) { var m = Regex.Match(facts.Replace(',', '.'), n + @"\)? = (\d+(\.\d+)?)"); return m.Success ? double.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) : double.NaN; }
                    var good = new List<double>(); for (double v = slider.Min; v <= slider.Max + 1e-9; v += slider.Step)
                    {
                        b.Set(slider.Id, v); b.Wait(0.02); if (e.Readings[0].Value() != "3 of 3") continue; if (good.Count > 0 && v - good[good.Count - 1] < 1.5 * slider.Step && slider.Id != "ab") continue; good.Add(v);
                        var pins = Pins(b); double Side(string p, string q) => EuclidBoard.Length((pins[p].x, pins[p].y), (pins[q].x, pins[q].y)); double Turn(string p, string q, string s) => EuclidBoard.Angle((pins[p].x, pins[p].y), (pins[q].x, pins[q].y), (pins[s].x, pins[s].y));
                        foreach (var (n, p, q, s) in new[] { ("A", "B", "A", "C"), ("B", "A", "B", "C"), ("C", "A", "C", "B") }) if (!double.IsNaN(Fact(@"hat\(" + n))) Close(Turn(p, q, s), Fact(@"hat\(" + n), 1e-6, facts); var known = new[] { "AB", "AC", "BC" }.Where(n => !double.IsNaN(Fact(n))).ToArray(); for (int i = 1; i < known.Length; i++) Close(Side(known[i].Substring(0, 1), known[i].Substring(1)) / Side(known[0].Substring(0, 1), known[0].Substring(1)), Fact(known[i]) / Fact(known[0]), 1e-6, facts);
                    }
                    Is(good.Count >= 1, facts); foreach (double v in good.Take(2)) { b.Set(slider.Id, v); b.Press("keep"); } b.Pick("count", good.Count == 1 ? "more than one triangle" : "one triangle only"); e.Record(); Is(e.Table.Rows.Count == round, "a wrong answer isn't recorded"); b.Pick("count", good.Count == 1 ? "one triangle only" : "more than one triangle"); e.Record(); Is(e.Table.Rows.Count == round + 1, e.Message); seen.Add($"{good.Count > 1}"); if (round < 5) b.Press("next");
                }
                Is(seen.Count == 2 && e.QuestionsOpen, "both kinds"); var n1 = NumbersList(b.Q("An angle of a congruent triangle").Ask); Is(double.Parse(b.Q("An angle of a congruent triangle").Reply.Model.TrimEnd('°')) == 180 - n1[0] - n1[1], "angle F");
            }
        });
        yield return ("scaled-triangles: only one pair of sides gives the same angles, and the ratios in the questions are true", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("scaled-triangles", seed); var e = b.E;
                for (int round = 0; round < 3; round++)
                {
                    b.Wait(0.02); string small = e.Readings[0].Value(); int good = 0; for (int x = 1; x <= 20 && good == 0; x++) for (int y = 1; y <= 20; y++) { b.Set("pr", x); b.Set("qr", y); b.Wait(0.02); if (e.Readings[1].Value() != small) continue; good++; break; }
                    Is(good == 1, "a badge fits"); var pins = Pins(b); double Side(string p, string q) => EuclidBoard.Length((pins[p].x, pins[p].y), (pins[q].x, pins[q].y)); e.Record(); Is(e.Table.Rows.Count == round + 1, e.Message); double k = Side("P", "Q") / Side("A", "B"); Close(Side("P", "R") / Side("A", "C"), k, 1e-9, "PR"); Close(Side("Q", "R") / Side("B", "C"), k, 1e-9, "QR"); Close(double.Parse(e.Table.Rows[round][2].Text.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture), k, 1e-9, "the ratio in the table"); if (round < 2) b.Press("next");
                }
                var q1 = NumbersList(b.Q("Calculate a side with a ratio").Ask); Close(double.Parse(b.Q("Calculate a side with a ratio").Reply.Model), q1[2] * q1[1] / q1[0], 1e-9, "QR"); var q2 = NumbersList(b.Q("Use the whole side").Ask); Close(double.Parse(b.Q("Use the whole side").Reply.Model), q2[2] * (q2[0] + q2[1]) / q2[0], 1e-9, "AB");
                var q3 = b.Q("Are the sides in proportion?"); var first = NumbersList(q3.Ask); for (int i = 0; i < 4; i++) { var t = NumbersList(q3.Options[i]); bool same = t[0] / first[0] == t[1] / first[1] && t[1] / first[1] == t[2] / first[2]; Is(same == (i == q3.Right), q3.Options[i]); Is(t[0] + t[1] > t[2], "a triangle"); } Is(q3.Options.Distinct().Count() == 4, "four options");
            }
        });
        yield return ("crossed-sticks: the sides and corners that are drawn are those of the shape that is recorded", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                var b = new Bench("crossed-sticks", seed); var e = b.E; var c = e.Controls.OfType<LabChoice>().ToDictionary(q => q.Id);
                for (int round = 0; round < 5; round++)
                {
                    int good = 0; var tries = from x in Enumerable.Range(0, 3) from y in Enumerable.Range(0, 2) from z in Enumerable.Range(0, 2) select (x, y, z);
                    foreach (var (x, y, z) in tries)
                    {
                        b.Pick("cut", c["cut"].Options[x]); b.Pick("size", c["size"].Options[y]); b.Pick("turn", c["turn"].Options[z]); b.Wait(2); var p = Pins(b); (double, double) P(string n) => (p[n].x, p[n].y); double S(string u, string v) => EuclidBoard.Length(P(u), P(v)); bool Same(double u, double v) => Math.Abs(u - v) < 1e-6; double ab = S("A", "B"), bc = S("B", "C"), cd = S("C", "D"), da = S("D", "A"); bool right = new[] { ("D", "A", "B"), ("A", "B", "C"), ("B", "C", "D"), ("C", "D", "A") }.All(t => Same(EuclidBoard.Angle(P(t.Item1), P(t.Item2), P(t.Item3)), 90));
                        string name = Same(ab, cd) && Same(bc, da) ? Same(ab, bc) ? right ? "Square" : "Rhombus" : right ? "Rectangle" : "Parallelogram" : Same(ab, da) && Same(cd, bc) ? "Kite" : ""; e.Record(); if (e.Table.Rows.Count == round) { Is(!e.Message.Contains("what the customer wants"), name); continue; } good++; Is(e.Table.Rows[round][0].Text == name, $"{e.Table.Rows[round][0].Text} is a {name}"); break;
                    }
                    Is(good == 1, $"order {round + 1} can be made"); if (round < 4) b.Press("next");
                }
                Is(e.QuestionsOpen && e.Table.Rows.Select(t => t[0].Text).Distinct().Count() == 5, "five shapes"); var q3 = b.Q("Angles of a parallelogram"); var n = Regex.Matches(q3.Ask, @"\((\d*)x \+ (\d+)\)").Cast<Match>().Select(m => (m.Groups[1].Value == "" ? 1 : int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value))).ToArray(); int v = int.Parse(q3.Reply.Model); Is(n.Length == 2 && n.Sum(t => t.Item1 * v + t.Item2) == 180, q3.Ask);
            }
        });
        yield return ("exam-triangles-river: the answers follow from the story, and the scene is drawn to scale", () =>
        {
            for (int seed = 1; seed <= 80; seed++)
            {
                var b = new Bench("exam-triangles-river", seed); var p = ((ExamProblem)b.E).Problem; var one = NumbersList(p[2]); var two = NumbersList(p[3]); double M(string n) => double.Parse(b.Q(n).Reply.Model); double w1 = M("Use congruent triangles"), w2 = M("Calculate a side with a ratio"); Is(one.Count == 3 && two.Count == 4, p[2] + p[3]); Is(w1 == one[2], "place 1"); Close(w2 / two[3], two[1] / two[2], 1e-12, "place 2"); Close(M("Pythagoras in a story"), Math.Sqrt(w2 * w2 + two[1] * two[1]), 1e-9, "rope"); Close(M("An angle in a right-angled triangle"), Math.Atan2(one[1], w1) * 180 / Math.PI, 0.5, "angle D");
                foreach (var (place, ab, bc, wide) in new[] { ("Place 1", one[1], one[1], w1), ("Place 2", two[1], two[2], w2) }) { b.Pick("place", place); b.Wait(0.05); var at = Pins(b); double S(string u, string v) => EuclidBoard.Length((at[u].x, at[u].y), (at[v].x, at[v].y)); double k = S("A", "B") / ab; Close(S("T", "A"), wide * k, 1e-6, "TA"); Close(S("B", "C"), bc * k, 1e-6, "BC"); Close(EuclidBoard.Angle((at["T"].x, at["T"].y), (at["B"].x, at["B"].y), (at["D"].x, at["D"].y)), 180, 1e-5, "one line"); }
            }
        });
        yield return ("tile-rows: the shortest row, the longest tile and the numbers in the questions, found by trying", () =>
        {
            int Hcf(double a, double b) => Enumerable.Range(1, (int)Math.Min(a, b)).Last(k => a % k == 0 && b % k == 0); int Lcm(double a, double b) => Enumerable.Range(1, (int)b).Select(k => (int)a * k).First(v => v % b == 0);
            for (int seed = 1; seed <= 100; seed++)
            {
                var b = new Bench("tile-rows", seed); var e = b.E;
                for (int round = 0; round < 4; round++)
                {
                    var n = NumbersList(e.Formula()); int want = round < 2 ? Lcm(n[0], n[1]) : Hcf(n[0], n[1]); if (round < 2) { if (2 * want / n[1] <= 15 && 2 * want / n[0] <= 15) { b.Set("up", 2 * want / n[0]); b.Set("low", 2 * want / n[1]); e.Record(); Is(e.Table.Rows.Count == round, "not the lowest"); } b.Set("up", want / n[0]); b.Set("low", want / n[1]); } else { b.Set("tile", 1); e.Record(); Is(e.Table.Rows.Count == round, "not the highest"); b.Set("tile", want); }
                    b.Wait(0.05); e.Record(); Is(e.Table.Rows.Count == round + 1 && e.Table.Rows[round][2].Number == want, e.Message); if (round < 3) b.Press("next");
                }
                double M(string q) => double.Parse(b.Q(q).Reply.Model.Replace(" ", "")); var f = Regex.Matches(b.Q("HCF from prime factors").Ask.Split('.')[0], @"(\d+) = ([^`]+)").Cast<Match>().Select(m => (int.Parse(m.Groups[1].Value), Expr.Read(m.Groups[2].Value).Value)).ToArray(); Is(f.Length == 2 && f.All(t => t.Item1 == t.Item2), "prime factors"); Is(M("HCF from prime factors") == Hcf(f[0].Item1, f[1].Item1) && M("LCM from prime factors") == Lcm(f[0].Item1, f[1].Item1), "HCF and LCM");
                var s1 = NumbersList(b.Q("A story that needs the LCM").Ask); Is(M("A story that needs the LCM") == Lcm(s1[0], s1[1]), "taxis"); var s2 = NumbersList(b.Q("A story that needs the HCF").Ask); Is(M("A story that needs the HCF") == Hcf(s2[0], s2[1]), "packs"); var s3 = NumbersList(b.Q("HCF and LCM together").Ask); double o = M("HCF and LCM together"); Is(Hcf(s3[2], o) == s3[0] && Lcm(s3[2], o) == s3[1], "both");
            }
        });
        yield return ("share-and-rate: the shares and rates, calculated again from the words", () =>
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var b = new Bench("share-and-rate", seed); var e = b.E; string Flat(string s) => s.Replace("\u00a0", "").Replace("\u2009", "").Replace("\u202f", ""); double[] In(string s) => Regex.Matches(Regex.Replace(Flat(s), @"(?<=\d) (?=\d{3})", ""), @"\d+").Cast<Match>().Select(m => double.Parse(m.Value)).ToArray();
                for (int round = 0; round < 4; round++)
                {
                    var n = In(e.Message); if (round < 2) { b.Set("parts", n[2]); e.Record(); Is(n[2] == n[2] + n[3] || e.Table.Rows.Count == round, "the sum of the parts"); b.Set("parts", n[2] + n[3]); } else b.Set("much", n[1] / n[2] * n[3]); if (round == 3) b.Set("much", n[2] / n[1] * n[3]); b.Wait(0.05); e.Record(); Is(e.Table.Rows.Count == round + 1, e.Message);
                    var answer = In(e.Table.Rows[round][2].Text); if (round < 2) Is(answer[0] + answer[1] == n[1] && answer[0] * n[3] == answer[1] * n[2], "shares"); if (round < 3) b.Press("next");
                }
                double M(string q) => double.Parse(b.Q(q).Reply.Model.Replace(" ", "")); double[] A(string q) => In(b.Q(q).Ask); var s = A("Share in a ratio"); Close(M("Share in a ratio"), s[0] * s[2] / (s[1] + s[2]), 1e-9, "Aisha"); s = A("The whole amount from one share"); Close(M("The whole amount from one share"), s[2] * (s[0] + s[1]) / s[1], 1e-9, "altogether"); s = A("Time from distance and speed"); Close(M("Time from distance and speed"), s[0] / s[1] * 60, 1e-9, "minutes"); s = A("More workers, less time"); Close(M("More workers, less time"), s[0] * s[1] / s[2], 1e-9, "days"); s = A("Exchange rate"); Close(M("Exchange rate") * s[0], s[1], 1e-9, "dollars");
            }
        });
        yield return ("money-grows: the interest of each year, paid in year by year, and the questions worked out again", () =>
        {
            string Flat(string s) => Regex.Replace(s.Replace("\u00a0", "").Replace("\u2009", "").Replace("\u202f", ""), @"(?<=\d) (?=\d{3})", "").Replace(',', '.'); double[] In(string s) => Regex.Matches(Flat(s), @"\d+(\.\d+)?").Cast<Match>().Select(m => double.Parse(m.Value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            for (int seed = 1; seed <= 80; seed++)
            {
                var b = new Bench("money-grows", seed); var e = b.E; var f = In(e.Formula()); double p = f[0], i = f[1] / 100, a = p, c = p;
                for (int k = 1; k <= 3; k++) { b.Set("payA", p * i); b.Set("payB", k == 1 ? 0 : p * i); e.Record(); Is(e.Table.Rows.Count == k - 1, "a wrong interest is not paid in"); b.Set("payB", c * i); e.Record(); Is(e.Table.Rows.Count == k, e.Message); a += p * i; c += c * i; b.Wait(3); Close(In(e.Readings[0].Value())[0], a, 0.5, "A"); Close(In(e.Readings[1].Value())[0], c, 0.5, "B"); }
                double M(string q) => In(b.Q(q).Reply.Model)[0]; double[] A(string q) => In(b.Q(q).Ask); var n = A("Amount with simple interest"); double sum = n[0]; for (int k = 0; k < n[1]; k++) sum += n[0] * n[2] / 100; Close(M("Amount with simple interest"), sum, 0.005, "simple"); n = A("Months are not years"); Close(M("Months are not years"), n[0] * n[1] / 1200 * n[2], 0.005, "months"); n = A("Amount with compound interest"); sum = n[0]; for (int k = 0; k < n[2]; k++) sum += sum * n[1] / 100; Close(M("Amount with compound interest"), sum, 0.0051, "compound"); n = A("Find the rate"); Close(M("Find the rate"), 100 * n[1] / n[0] / n[2], 1e-9, "rate"); n = A("Buying on terms"); double all = n[0] * n[1] / 100 + n[2] * n[3]; Close(M("Buying on terms"), all, 1e-9, "terms"); Close(M("The price of waiting"), all - n[0], 1e-9, "more"); Is(all > n[0], "terms cost more");
            }
        });
        yield return ("exam-money-sewing: every answer, worked out again from the words of the problem", () =>
        {
            string Flat(string s) => Regex.Replace(s.Replace("\u00a0", "").Replace("\u2009", "").Replace("\u202f", ""), @"(?<=\d) (?=\d{3})", "").Replace(',', '.'); double[] In(string s) => Regex.Matches(Flat(s), @"\d+(\.\d+)?").Cast<Match>().Select(m => double.Parse(m.Value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            for (int seed = 1; seed <= 150; seed++)
            {
                var b = new Bench("exam-money-sewing", seed); var p = ((ExamProblem)b.E).Problem; double M(string q) => In(b.Q(q).Reply.Model)[0]; var a = In(p[0]); var h = In(p[2]); var d = In(p[3]); var s = In(p[4]); Close(M("Share in a ratio"), a[2] * a[1] / (a[0] + a[1]), 1e-9, "Anna"); var r = b.Q("Simplify a ratio"); var two = In(r.Options[r.Right]); Is(two[0] * a[1] == two[1] * a[0] && Enumerable.Range(2, 9).All(k => two[0] % k != 0 || two[1] % k != 0), "the simplest ratio"); double terms = h[0] * h[1] / 100 + h[2] * h[3]; Close(M("Buying on terms"), terms, 1e-9, "terms"); Is(terms > h[0], "terms cost more"); Close(M("Exchange rate"), d[0] * d[1], 1e-9, "abroad"); double saved = s[0] * (1 + s[2] / 100) * (1 + s[2] / 100); Close(M("Amount with compound interest"), saved, 0.0051, "saved"); var yes = b.Q("Use your answer to decide"); Is(yes.Options[yes.Right].StartsWith("Yes") == saved >= h[0] && Math.Abs(saved - h[0]) > 1, "enough?"); var w = In(b.Q("Work with a rate").Ask); Close(M("Work with a rate"), w[2] / w[0] * w[1] / 60, 1e-9, "hours");
            }
        });
        yield return ("exam-integers-mine, exam-functions-trip, exam-objects-tank: the answers, worked out again from the words", () =>
        {
            string Flat(string s) => Regex.Replace(s.Replace("\u00a0", "").Replace("\u2009", "").Replace("\u202f", ""), @"(?<=\d) (?=\d{3})", "").Replace(',', '.'); double[] In(string s) => NumbersSigned(Regex.Replace(Flat(s).Replace("`", ""), @"R(?=\d)", "")); double M(Bench b, string q) => In(b.Q(q).Reply.Model)[0];
            for (int seed = 1; seed <= 150; seed++)
            {
                var b = new Bench("exam-integers-mine", seed); var p = ((ExamProblem)b.E).Problem; var n = In(b.Q("Add and subtract integers").Ask); int at = (int)n[0]; for (int i = 0; i < n[1]; i++) at++; for (int i = 0; i < n[2]; i++) at--; Is(M(b, "Add and subtract integers") == at && at < 0, "level"); double deep = In(p[1])[0]; n = In(b.Q("The difference of a positive and a negative number").Ask); Is(M(b, "The difference of a positive and a negative number") == (Math.Abs(n[0]) + Math.Abs(n[1])) * deep, "metres");
                n = Regex.Matches(b.Q("Order of operations").Ask, @"\d+").Cast<Match>().Select(m => double.Parse(m.Value)).ToArray(); Close(M(b, "Order of operations"), 0 - n[0] * n[0] + n[2] * n[3] + Math.Sqrt(n[4]), 1e-9, "order"); var who = Regex.Matches(Flat(p[2]), @"\d+").Cast<Match>().Select(m => double.Parse(m.Value)).ToArray(); Close(M(b, "A fraction of the rest"), who[0] * (1 - who[1] / who[2]) * (1 - who[3] / who[4]), 1e-9, "miners"); n = Regex.Matches(b.Q("Divide by a fraction").Ask, @"\d+").Cast<Match>().Select(m => double.Parse(m.Value)).ToArray(); Close(M(b, "Divide by a fraction") * n[0] / n[1], n[2], 1e-9, "trips");
                b = new Bench("exam-functions-trip", seed); p = ((ExamProblem)b.E).Problem; var a = In(p[1]); double A(double x) => a[0] * x + a[1]; Close(M(b, "Input to output"), A(In(b.Q("Input to output").Ask)[0]), 1e-9, "A"); Close(A(M(b, "Output back to input")), In(b.Q("Output back to input").Ask)[0], 1e-9, "back"); var t = Regex.Matches(Flat(p[2]), @"(\d+) km cost R(\d+)").Cast<Match>().Select(m => (x: double.Parse(m.Groups[1].Value), y: double.Parse(m.Groups[2].Value))).ToArray(); var rule = Expr.Read(b.Q("A rule from a table").Reply.Model.Split('=')[1]); double B(double x) => rule.At(v => x); Is(t.Length == 4 && t.All(q => Math.Abs(B(q.x) - q.y) < 1e-9), "the table of B"); double same = M(b, "Where two rules give the same value"); Close(A(same), B(same), 1e-9, "equal"); double far = In(b.Q("Use your answer to decide").Ask)[0]; var pick = b.Q("Use your answer to decide"); Is(pick.Options[pick.Right] == (A(far) < B(far) ? "Service A" : "Service B"), "which one");
                b = new Bench("exam-objects-tank", seed); p = ((ExamProblem)b.E).Problem; var c = In(p[1]); var box = In(p[2]); double tank = 3.14 * c[0] * c[0] * c[1], trough = box[0] * box[1] * box[2]; Close(M(b, "Volume of a rectangular prism"), trough, 1e-9, "trough"); Close(M(b, "Cubic metres to litres"), trough * 1000, 1e-6, "litres"); Close(M(b, "Volume of a cylinder"), tank, 1e-6, "tank"); double times = M(b, "How often does it fit?"); Is(times * trough <= tank && (times + 1) * trough > tank, "times"); double round = 0; for (int i = 0; i < 1000; i++) round += 2 * 3.14 * c[0] / 1000 * c[1]; Close(M(b, "Surface area of a cylinder without its base"), round + 3.14 * c[0] * c[0], 1e-4, "paint");
            }
        });
    }

    static double[] NumbersSigned(string text) => Regex.Matches(text.Replace('\u2212', '-'), @"(?<![\w)])-?\d+(\.\d+)?").Cast<Match>().Select(m => double.Parse(m.Value, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
    static void Clear9(Experiment e, string when) { if (e.Scene.Pitch > 15 && e.Scene.Pitch < 80) Seen(e, $"{e.Id} seed {e.Seed} {when}: "); else Apart(e, when); }
    static double Exact9(string degrees) => double.Parse(degrees.TrimEnd('°'));
    static bool Inside(string at, bool up) => at == "G" ? !up : up;
    /// <summary>Where the number of an angle stands on the map, from its sign in the scene: left or right of the road, and above or below the street.</summary>
    static (bool left, bool up) Side9(Bench b, (string at, int number) angle)
    {
        var all = Pins(b); var v = all[angle.at]; var signs = b.E.Scene.Signs.Where(s => s.Visible && s.Text == $"{angle.number}").ToArray(); Is(signs.Length == 2, $"the number {angle.number} stands once at G and once at H");
        var plane = b.E.Scene.Planes[0]; (double x, double y) At(Sign s) => (s.At.X / plane.UnitX, s.At.Z / plane.UnitY); var p = signs.Select(At).OrderBy(q => Math.Abs(q.y - v.y)).First();
        var (e, f) = (all["E"], all["F"]); double side = (e.x - f.x) * (p.y - f.y) - (e.y - f.y) * (p.x - f.x); var (c, d) = angle.at == "G" ? (all["A"], all["B"]) : (all["C"], all["D"]); double over = (d.x - c.x) * (p.y - c.y) - (d.y - c.y) * (p.x - c.x); return (side > 0, over > 0);
    }
    static double Measured(Bench b, string at, int number)
    {
        var (left, up) = Side9(b, (at, number)); var all = Pins(b); (double, double) P(string n) => (all[n].x, all[n].y); return EuclidBoard.Angle(P(at == "G" ? left ? "A" : "B" : left ? "C" : "D"), P(at), P(up ? "E" : "F"));
    }
}
