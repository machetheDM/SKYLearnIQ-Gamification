// Tests of the Grade 8 measurement of Term 4: Pythagoras, area, solids and transformations. Each answer is worked out from the words again.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    static double Pi8(double v) => Math.Round(v, 2);
    static (double x, double y) Point8(string s) { var v = s.Trim('`').Trim().TrimStart('A', 'B', 'C', 'P', 'Q', 'R', '′').Trim('(', ')').Split(';').Select(q => Expr.Read(q).Value).ToArray(); return (v[0], v[1]); }
    static IEnumerable<(double x, double y)> Points8(string text) => Regex.Matches(text, @"\((-?\d+) ; (-?\d+)\)").Cast<Match>().Select(m => (double.Parse(m.Groups[1].Value), double.Parse(m.Groups[2].Value)));

    public static IEnumerable<(string, Action)> Grade8Measure()
    {
        yield return ("g8-squares-on-sides: equal only with a right angle, and the answers", () => Seeds("g8-squares-on-sides", 120, b =>
        {
            b.Set("p", 3).Set("q", 4).Set("turn", 90).Record(); b.E.Record(); Is(b.E.Table.Rows.Count == 1, "another triangle"); b.Set("p", 4).Set("q", 3); b.E.Record(); Is(b.E.Table.Rows.Count == 1, "turned round is the same one"); b.Set("p", 5).Set("q", 2).Record().Set("turn", 60).Record().Set("turn", 120).Record(); var r = b.E.Table.Rows; Is(r[0][1].Number == r[0][2].Number && r[1][1].Number == r[1][2].Number && r[2][1].Number > r[2][2].Number && r[3][1].Number < r[3][2].Number, "compared"); Close(r[2][2].Number, 25 + 4 - 10, 0.051, "60°");
            var g = Given(b, "Hypotenuse"); double c = Ans(b, "Hypotenuse"); Close(c * c, g[0] * g[0] + g[1] * g[1], 1e-9, "hypotenuse"); g = Given(b, "A short side"); double a = Ans(b, "A short side"); Close(a * a + g[1] * g[1], g[0] * g[0], 1e-9, "short side"); g = Given(b, "Leave the answer as a root"); double s = Ans(b, "Leave the answer as a root"); Close(s * s, g[0] * g[0] + g[1] * g[1], 1e-9, "root"); var q = b.Q("Is it a right angle"); g = Given(b, "Is it a right angle"); Is(q.Options[q.Right].StartsWith(g[0] * g[0] + g[1] * g[1] == g[2] * g[2] ? "Yes" : "No"), "test"); Is(g[0] + g[1] > g[2], "a real triangle"); Done8(b);
        }));
        yield return ("exam-g8-mast-cables: the answers", () => Seeds("exam-g8-mast-cables", 60, b =>
        {
            string p = Problem8(b); double V(string n) => double.Parse(Regex.Match(p, n + @" = (\d+)").Groups[1].Value); double h = Ans(b, "A short side"); Close(h * h + V("BD") * V("BD"), V("AB") * V("AB"), 1e-9, "AD"); double dc = Ans(b, "Two triangles with one side") - V("BD"); Close(dc * dc + h * h, V("AC") * V("AC"), 1e-9, "DC"); double bc = dc + V("BD"); bool right = Math.Abs(V("AB") * V("AB") + V("AC") * V("AC") - bc * bc) < 1e-9; Is(b.Q("Is it a right angle").Ask.Contains(right ? "A is 90°" : "is not 90°"), "right angle"); double e = Nums(b.Q("Leave the answer as a root").Ask)[0], l = Ans(b, "Leave the answer as a root"); Close(l * l, e * e + V("BD") * V("BD"), 1e-9, "third cable"); Is(e < h, "on the mast"); Done8(b);
        }));
        yield return ("g8-cut-and-slide: three figures, and the answers", () => Seeds("g8-cut-and-slide", 120, b =>
        {
            for (int i = 0; i < 3; i++) { var n = Nums(b.E.Message); bool tri = b.E.Message.Contains("triangle"); int rows = b.E.Table.Rows.Count; b.E.Record(); Is(b.E.Table.Rows.Count == rows, "predict first"); b.Set("mine", n[1] * n[2]).Press("cut").Wait(2).Record(); Close(b.E.Table.Rows[i][3].Number, n[1] * n[2] * (tri ? 0.5 : 1), 1e-9, "area"); if (i < 2) b.Press("next"); }
            var g = Given(b, "Area of a parallelogram"); Close(Ans(b, "Area of a parallelogram"), g[0] * g[1], 1e-9, "parallelogram"); Is(g[2] > g[1], "the sloping side is longer"); g = Given(b, "Area of a triangle"); Close(Ans(b, "Area of a triangle") * 2, g[0] * g[1], 1e-9, "triangle"); g = Given(b, "Height from the area"); Close(Ans(b, "Height from the area") * g[1] / 2, g[0], 1e-9, "height"); Close(Ans(b, "Units of area") / Given(b, "Units of area")[0], 1e4, 1e-6, "units"); var q = b.Q("Longer sides, larger area"); double k = Given(b, "Longer sides, larger area")[0]; Is(q.Options[q.Right].Contains($" {k * k} times"), "k²"); Done8(b);
        }));
        yield return ("g8-circle-slices: more slices come closer, and the answers with any π", () => Seeds("g8-circle-slices", 120, b =>
        {
            b.E.Record(); Is(b.E.Table.Rows.Count == 0, "lay them first"); foreach (int n in new[] { 8, 20, 40 }) b.Set("slices", n).Press("lay").Wait(2.2).Record().Press("back"); var r = b.E.Table.Rows; double Off(int i) => Math.Abs(r[i][2].Number - r[i][3].Number); Is(Off(0) > Off(1) && Off(1) > Off(2) && Off(2) < 0.05, "closer"); Close(r[2][4].Number, Math.PI * 16, 0.25, "area");
            double Given1(string c) => Given(b, c)[0]; void Pi(string c, double times) { var q = b.Q(c).Reply; foreach (double pi in new[] { 3.14, Math.PI, 22 / 7.0 }) Is(q.Judge(Quest.Lab.Exact.Num(Pi8(times * pi))).Is == Judged.Right, $"{c} with π = {pi}"); Close(Ans(b, c), times * 3.14, 0.0051, c); Is(q.Judge(Quest.Lab.Exact.Num(Pi8(times * 3.14 * 1.01 + 0.2))).Is == Judged.Wrong, c + ": too large"); }
            Pi("Circumference of a circle", 2 * Given1("Circumference of a circle")); double d = Given1("Area of a circle"); Pi("Area of a circle", d * d / 4); double h = Given1("Area of half a circle"); Pi("Area of half a circle", h * h / 2); Close(Ans(b, "Radius from the circumference") * 6.28, Given1("Radius from the circumference"), 0.0051, "radius"); Done8(b);
        }));
        yield return ("exam-g8-round-pond: the answers", () => Seeds("exam-g8-round-pond", 120, b =>
        {
            double side = Nums(((ExamProblem)b.E).Problem[0])[0], r = side / 2; Close(Ans(b, "Radius of the circle"), r, 1e-9, "radius"); Close(Ans(b, "Area of a circle"), 3.14 * r * r, 0.0051, "pond"); Close(Ans(b, "Area of a circle") + Ans(b, "The area that is left"), side * side, 0.0101, "the two parts are the square"); double price = double.Parse(Regex.Match(b.Q("Cost of a fence").Ask, @"R(\d+)").Groups[1].Value); Close(Ans(b, "Cost of a fence"), 3.14 * side * price, 0.0051, "fence"); Is(b.Q("Cost of a fence").Reply.Judge(Quest.Lab.Exact.Num(Pi8(Math.PI * side * price))).Is == Judged.Right, "with the π of a calculator"); Done8(b);
        }));
        yield return ("exam-g8-wall-to-paint: the answers", () => Seeds("exam-g8-wall-to-paint", 150, b =>
        {
            var p = Nums(Problem8(b)); double w = p[0], h = p[1], s = p[2], dw = p[3], dh = p[4], top = Ans(b, "Height with Pythagoras"); Close(top * top + w * w / 4, s * s, 1e-9, "height"); double all = w * h + w * top / 2 - dw * dh; Close(Ans(b, "Area of a figure in parts"), all, 1e-9, "area"); double tin = Nums(Regex.Match(b.Q("Round up in a story").Ask, @"covers \d+").Value)[0], tins = Ans(b, "Round up in a story"); Is(tins * tin >= all && (tins - 1) * tin < all, "tins"); Close(Ans(b, "Perimeter of a figure in parts"), w + h + h + s + s, 1e-9, "perimeter"); Close(Ans(b, "Units of area"), dw * 100 * dh * 100, 1e-6, "cm²"); Done8(b);
        }));
        yield return ("g8-unfold-box: the right sum is the area of the net, and the answers", () => Seeds("g8-unfold-box", 100, b =>
        {
            for (int i = 0; i < 3; i++)
            {
                var n = Nums(b.E.Message); bool tri = b.E.Message.Contains("triangular"); double area = tri ? n[2] * n[3] + n[1] * n[2] + 2 * n[1] * n[4] : 2 * (n[1] * n[2] + n[1] * n[3] + n[2] * n[3]); if (tri) { Close(n[3] * n[3] + n[2] * n[2] / 4, n[4] * n[4], 1e-9, "a real triangle"); }
                var c = (LabChoice)b.E.Controls.First(k => k.Id == "sum"); int good = c.Options.Count(o => Math.Abs(Expr.Read(o.Trim('`')).Value - area) < 1e-9); Is(good == 1, "one sum is right"); foreach (string o in c.Options.OrderBy(o => Math.Abs(Expr.Read(o.Trim('`')).Value - area) < 1e-9 ? 1 : 0).ToArray()) b.Pick("sum", o).Press("check"); b.Wait(0.1).Record(); Close(b.E.Table.Rows[i][2].Number, area, 1e-9, "area"); if (i < 2) b.Press("next");
            }
            var g = Given(b, "Surface area of a box"); Close(Ans(b, "Surface area of a box") / 2, g[0] * g[1] + g[0] * g[2] + g[1] * g[2], 1e-9, "box"); g = Given(b, "Surface area of a cube"); Close(Ans(b, "Surface area of a cube") / 6, g[0] * g[0], 1e-9, "cube"); g = Given(b, "Surface area of a triangular prism"); Close(Ans(b, "Surface area of a triangular prism"), g[0] * g[1] + g[3] * (g[0] + 2 * g[2]), 1e-9, "prism"); Close(g[0] * g[0] / 4 + g[1] * g[1], g[2] * g[2], 1e-9, "a real triangle"); Done8(b); b.Wait(0.1);
        }));
        yield return ("g8-fill-the-box: doubling, and the answers", () => Seeds("g8-fill-the-box", 80, b =>
        {
            var n = Nums(b.E.Message).Skip(1).Take(3).ToArray(); void Put(double k, double m) => b.Set("l", n[0] * k).Set("b", n[1] * k).Set("h", n[2] * m).Set("layers", 6); b.Set("l", n[0]).Set("b", n[1]).Set("h", n[2]).Set("layers", 0); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "fill it"); Put(1, 1); b.Record().Press("next"); Put(1, 2); b.Record().Press("next"); Put(2, 2); b.Record(); double v = n[0] * n[1] * n[2]; var r = b.E.Table.Rows; Is(r[0][3].Number == v && r[1][3].Number == 2 * v && r[2][3].Number == 8 * v, "volumes");
            var g = Given(b, "Volume of a box"); Close(Ans(b, "Volume of a box"), g[0] * g[1] * g[2], 1e-9, "box"); g = Given(b, "Volume of a triangular prism"); Close(Ans(b, "Volume of a triangular prism") * 2, g[0] * g[1] * g[2], 1e-9, "prism"); g = Given(b, "Capacity in litres"); Close(Ans(b, "Capacity in litres"), g[0] / 10 * g[1] / 10 * g[2] / 10, 1e-9, "litres"); g = Given(b, "Height from the volume"); Close(Ans(b, "Height from the volume") * g[1], g[0], 1e-9, "height"); var q = b.Q("All lengths larger"); double k2 = Given(b, "All lengths larger")[0]; Is(q.Options[q.Right].Contains($" {k2 * k2 * k2} times"), "k³"); Done8(b); b.Wait(0.1);
        }));
        yield return ("exam-g8-school-tent: the answers", () => Seeds("exam-g8-school-tent", 120, b =>
        {
            var p = Nums(Problem8(b)); double len = p[0], w = p[1], h = p[2]; double s = Ans(b, "Sloping side with Pythagoras"); Close(s * s, w * w / 4 + h * h, 1e-9, "side"); Close(Ans(b, "Volume of a triangular prism"), w * h / 2 * len, 1e-9, "volume"); Close(Ans(b, "Cloth for a tent"), w * h + 2 * s * len, 1e-9, "cloth"); Close(Ans(b, "Capacity in litres") / 1000, p[3] * p[4] * p[5], 1e-9, "litres"); Is(Gap8(b, "Faces, edges and vertices", 0) == "5" && Gap8(b, "Faces, edges and vertices", 1) == "9" && Gap8(b, "Faces, edges and vertices", 2) == "6", "parts"); Done8(b); b.Wait(0.1);
        }));
        yield return ("g8-move-the-shape: each triangle has one move that fits, and the answers", () => Seeds("g8-move-the-shape", 120, b =>
        {
            b.E.Record(); Is(b.E.Table.Rows.Count == 0, "no move yet"); for (int i = 0; i < 4; i++)
            {
                int rows = b.E.Table.Rows.Count, fits = 0; void Try() { if (b.E.Table.Rows.Count > rows) return; b.E.Record(); if (b.E.Table.Rows.Count > rows) fits++; } b.Pick("move", "Reflect"); foreach (string a in new[] { "in the `x`-axis", "in the `y`-axis" }) { b.Pick("axis", a); Try(); } b.Pick("move", "Rotate"); foreach (string a in new[] { "90° clockwise", "180°", "90° anticlockwise" }) { b.Pick("turn", a); Try(); }
                b.Pick("move", "Translate"); for (int u = -7; u <= 7 && fits == 0; u++) for (int v = -7; v <= 7 && fits == 0; v++) { b.Set("dx", u).Set("dy", v); Try(); } Is(fits == 1, "a move fits");
                var row = b.E.Table.Rows[i]; var A = Point8(row[1].Text); var B = Point8(row[2].Text); string how = row[0].Text; if (how.Contains("`x`-axis")) Is(B == (A.x, -A.y), how); else if (how.Contains("`y`-axis")) Is(B == (-A.x, A.y), how); else if (how.Contains("180")) Is(B == (-A.x, -A.y), how); else if (how.Contains("90")) { Is(A.x * B.x + A.y * B.y == 0 && A.x * A.x + A.y * A.y == B.x * B.x + B.y * B.y, how); Is((A.x * B.y - A.y * B.x > 0) == how.Contains("anticlockwise"), "direction"); } if (i < 3) b.Press("next");
            }
            string ask = b.Q("Translate a point").Ask; var t = Points8(ask).First(); var n = Nums(ask.Substring(ask.IndexOf("translated"))); var z = Point8(b.Q("Translate a point").Reply.Model); Is(z == (t.x + (ask.Contains("right") ? n[0] : -n[0]), t.y + (ask.Contains("up") ? n[1] : -n[1])), "translate"); ask = b.Q("Reflect a point").Ask; t = Points8(ask).First(); z = Point8(b.Q("Reflect a point").Reply.Model); Is(z == (ask.Contains("`x`-axis") ? (t.x, -t.y) : (-t.x, t.y)), "reflect"); t = Points8(b.Q("Rotate a point").Ask).First(); z = Point8(b.Q("Rotate a point").Reply.Model); Is(z == (-t.x, -t.y), "rotate"); var g = Given(b, "Enlarge a figure"); Close(Ans(b, "Enlarge a figure"), g[1] * g[2] * g[2], 1e-9, "area"); Done8(b);
        }));
        yield return ("exam-g8-flag-moves: the drawing and the answers", () => Seeds("exam-g8-flag-moves", 120, b =>
        {
            b.Wait(0.1); var q = b.Q("Draw a translation"); Is(q.Check().Is != Judged.Right, "not yet"); var im = Points8(b.Q("Describe a move").Ask).Select(c => (x: -c.x, y: -c.y)).ToArray(); var n = Given(b, "Draw a translation"); string[] s = { "px", "py", "qx", "qy", "rx", "ry" }; for (int i = 0; i < 3; i++) b.Set(s[2 * i], im[i].x - n[0]).Set(s[2 * i + 1], im[i].y - n[1]); Is(q.Check().Is == Judged.Right, "drawn"); Is(Point8(b.Q("Read coordinates").Reply.Model) == im[1], "Q"); Is(Point8(b.Q("Reflect a point").Reply.Model) == (im[2].x, -im[2].y), "R"); double area = (im[1].x - im[0].x) * (im[2].y - im[0].y) / 2; Close(Ans(b, "Area of a triangle on squared paper"), area, 1e-9, "area"); double k = Given(b, "Enlarge a figure")[0]; Close(Ans(b, "Enlarge a figure"), area * k * k, 1e-9, "enlarged"); Done8(b); b.Wait(0.1);
        }));
    }
}
