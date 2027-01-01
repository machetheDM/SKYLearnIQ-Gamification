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
                    var e = make(); e.Start(seed); Fits(e, "at the start"); Apart(e, "at the start");
                    foreach (var q in e.Questions)
                    {
                        if (q.Gaps != null && q.Gaps.Heads.Last() == "Reason")
                        {
                            foreach (var g in q.Gaps.All.Where((g, i) => q.Gaps.Rows.Any(row => Gaps.Columns(row).Last() == $"[{i}]"))) foreach (var o in g.Options) Is(Grade9Reason.Accepted(o), $"{e.Id}: '{o}' isn't a reason of Grade 9");
                            foreach (var row in q.Gaps.Rows) { string r = Gaps.Columns(row).Last(); Is(r == "" || r.StartsWith("[") || Grade9Reason.Accepted(r), $"{e.Id}: '{r}' isn't a reason of Grade 9"); }
                        }
                        q.Show?.Invoke(); for (int i = 0; i < 60; i++) e.Step(0.05); Whole(e, "after Show"); Apart(e, "after Show for " + q.Concept); Fits(e, "after Show for " + q.Concept);
                        Bench.Answer(q); q.Prove?.Invoke(); for (int i = 0; i < 60; i++) e.Step(0.05); Whole(e, "after Prove"); Apart(e, "after Prove for " + q.Concept); Fits(e, "after Prove for " + q.Concept);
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
    }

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
