// Tests of the Mathematics exam problems of the topic Analytical. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsExamAnalytical()
    {
        yield return ("exam-mast-and-road: the answers agree with the map, measured another way", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-mast-and-road", seed); var e = (ExamProblem)b.E; Question Q(string c) => b.Q(c); string at = $"seed {seed}: ";
                var (a, c) = NumbersIn(Q("Centre of a circle").Reply.Model); var p = NumbersIn(Notation.Split(e.Problem[1])[1]); var far = NumbersList(e.Problem[2]); var circle = Notation.Split(e.Problem[0])[1].Split('=')[0];
                var left = Expr.Read(circle); double Circle(double x, double y) => left.At(n => n == "x" ? x : y);
                // The circle in the problem has this centre and the radius 5, and P lies on it.
                for (int t = 0; t < 360; t += 30) Close(Circle(a + 5 * Math.Cos(t * Math.PI / 180), c + 5 * Math.Sin(t * Math.PI / 180)), 0, 1e-9, at + "the circle"); Close(Circle(p.x, p.y), 0, 1e-9, at + "P is on the circle");
                var mast = b.E.Scene.Props.First(x => x.Model.Name == "AnalyticalMast"); Is(mast.At.X == a && mast.At.Z == c, at + "the mast stands at M");
                // The road passes through P and has no other point in common with the circle.
                var road = Expr.Read(Q("Equation of a tangent").Reply.Model.Split('=')[1]); double Y(double x) => road.At(_ => x); Close(Y(p.x), p.y, 1e-9, at + "the road passes through P");
                foreach (double d in new[] { -4, -1, -0.01, 0.01, 1, 4 }) Is(Circle(p.x + d, Y(p.x + d)) > 0, at + "the road stays outside");
                double angle = Expr.Read(Q("Inclination of a line").Reply.Model).Value; Close(Math.Tan(angle * Math.PI / 180), Y(1) - Y(0), 0.01, at + "inclination"); Is(angle > 0 && angle < 180, at + "inclination");
                // The tangent from Q: try every point of the circle, and take the one where the line from Q only touches.
                double qx = far[0], qy = far[1], best = double.MaxValue, length = 0; for (int t = 0; t < 1440; t++) { double u = t * Math.PI / 720, x = a + 5 * Math.Cos(u), y = c + 5 * Math.Sin(u), dot = Math.Abs((x - a) * (qx - x) + (y - c) * (qy - y)); if (dot < best) { best = dot; length = Math.Sqrt((x - qx) * (x - qx) + (y - qy) * (y - qy)); } }
                Close(Expr.Read(Q("Length of a tangent").Reply.Model).Value, length, 0.05, at + "length of the tangent");
                // Two circles: look for a point that lies in both.
                double nx = far[2], ny = far[3], r = far[4]; bool both = false; for (int t = 0; t < 720; t++) { double u = t * Math.PI / 360; if (Circle(nx + r * Math.Cos(u), ny + r * Math.Sin(u)) < 0) both = true; }
                var two = Q("Position of two circles"); Is(two.Options[two.Right].StartsWith(both ? "Yes" : "No"), at + "two circles");
                // Lines that cut: walk along the line, and look for its deepest point in the circle.
                var k = NumberLine.Read(Q("Lines that cut a circle").Reply.Model); double m = Y(1) - Y(0);
                for (double v = -30; v <= 30; v += 0.97) { double least = Enumerable.Range(-70, 141).Min(i => Circle(a + i / 10.0, m * (a + i / 10.0) + v)); if (Math.Abs(least) > 0.1) Is(k.Has(v) == least < 0, $"{at}k = {v}"); }
            }
        });
        yield return ("exam-mast-and-road: a wrong road still earns the marks for its angle", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-mast-and-road", seed); var road = b.Q("Equation of a tangent"); var angle = b.Q("Inclination of a line"); road.Type("y = 2x + 1"); road.Type("y = 2x + 1"); Is(road.Closed && road.Got == 0, "the road is wrong");
                angle.Type("63,4"); Is(angle.Got == 2 && angle.Codes[0] == "follow-through", "63,4° follows from a gradient of 2");
            }
        });
        yield return ("exam-analytical-moved-circle: the answers agree with the drawing, measured another way", () =>
        {
            var seen = new HashSet<string>(); var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                const string id = "exam-analytical-moved-circle"; var b = new Bench(id, seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); double V(string c) => Expr.Read(Q(c).Reply.Model).Value; foreach (var q in e.Questions.Where(q => q.Reply != null)) foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, $"{at}{q.Number}: the slip {s.Code} ({s.Typed()}) is right");
                var given = AlgebraIn(e.Problem[1]); Func<double, double, double> Circle(string text) { var p = text.Split('='); Expr l = Expr.Read(p[0]), r = Expr.Read(p[1]); return (x, y) => l.At(n => n == "x" ? x : y) - r.Value; } (double x, double y) P(string text, string name) => NumbersIn(text.Substring(name.Length));
                var first = Circle(given[0]); var A = P(given[1], "A"); var B = P(given[2], "B"); var S = P(given[3], "S"); var C = P(AlgebraIn(e.Problem[2])[0], "C"); var D = P(AlgebraIn(e.Problem[2])[1], "D"); double Far((double x, double y) p, (double x, double y) q) => Math.Sqrt((p.x - q.x) * (p.x - q.x) + (p.y - q.y) * (p.y - q.y));
                // The centre is the lowest place of the left side of the equation. The radius goes from there to A, B and S.
                (double x, double y) M = (0, 0); double low = double.MaxValue; for (int i = -9; i <= 9; i++) for (int j = -9; j <= 9; j++) if (first(i, j) < low) { low = first(i, j); M = (i, j); } double r = V("Radius from the centre form"); foreach (var o in new[] { A, B, S }) { Close(Far(M, o), r, 1e-9, at + "a point on the circle"); Close(first(o.x, o.y), 0, 1e-9, at + "the equation"); }
                // Reflect points of the first circle: each image is on the new circle, and the line is in the middle.
                double k = Expr.Read(AlgebraIn(Q("The centre of a reflected circle").Ask)[0].Split('=')[1]).Value; var N = NumbersIn(Q("The centre of a reflected circle").Reply.Model); var second = Circle(Q("The equation of a reflected circle").Reply.Model); foreach (var o in new[] { A, B, S }) Close(second(o.x, 2 * k - o.y), 0, 1e-9, at + "the image of a point"); Close((M.y + N.y) / 2, k, 1e-9, at + "Q"); Close(M.x, N.x, 1e-9, at + "Q");
                // ABCD: one pair of sides is parallel, and the corners go around in order. The gaps have the slopes that a step along the side gives.
                double Cross((double x, double y) p, (double x, double y) q, (double x, double y) o) => (q.x - p.x) * (o.y - p.y) - (q.y - p.y) * (o.x - p.x); Close((B.x - A.x) * (C.y - D.y) - (B.y - A.y) * (C.x - D.x), 0, 1e-9, at + "AB || DC"); Is(Math.Abs((D.x - A.x) * (C.y - B.y) - (D.y - A.y) * (C.x - B.x)) > 1e-9, at + "AD is not parallel to BC"); Is(new[] { Cross(A, B, C), Cross(B, C, D), Cross(C, D, A), Cross(D, A, B) }.Select(Math.Sign).Distinct().Count() == 1, at + "the corners go around");
                var gaps = Q("Prove that a quadrilateral is a trapezium").Gaps; for (int i = 0; i < 2; i++) { var g = gaps.All[i]; double m = Expr.Read(g.Options[g.Right].Trim('`')).Value; Close(A.y + m * (B.x - A.x), B.y, 1e-9, at + "the gradient"); Is(g.Options.Distinct().Count() == 3, at + "three options"); }
                double Shoelace(params (double x, double y)[] p) => Math.Abs(Enumerable.Range(0, p.Length).Sum(i => p[i].x * p[(i + 1) % p.Length].y - p[(i + 1) % p.Length].x * p[i].y)) / 2; Close(V("Area of a triangle with a reflected point"), Shoelace(D, C, (-C.x, C.y)), 1e-9, at + "the area"); Is(D.x == 0, at + "D is on the y-axis");
                double c = Far(A, B), angle = Math.Acos((2 * r * r - c * c) / (2 * r * r)) * 180 / Math.PI; Close(V("Angle at the centre from an angle at the circle"), angle, 0.0501, at + "the angle with the cosine rule"); Is(Math.Sign(Cross(A, B, S)) == Math.Sign(Cross(A, B, M)), at + "S is on the major arc");
                // The moved circle: walk around both circles, and take the shortest distance. Then try every move until they touch.
                var words = Q("Distance between two circles after a shift").Ask; double by = NumbersList(words).First(), way = words.Contains("to the right") ? 1 : -1; double Shortest(double d) { double best = double.MaxValue; for (int i = 0; i < 1440; i++) { double t = i * Math.PI / 720; best = Math.Min(best, Math.Abs(Far(M, (N.x + way * d + r * Math.Cos(t), N.y + r * Math.Sin(t))) - r)); } return best; }
                Close(V("Distance between two circles after a shift"), Shortest(by), 0.0055, at + "the shortest distance"); double near = V("Shift a circle until it touches"); Is(near < by && near > 0, at + "the move"); Close(Far(M, (N.x + way * near, N.y)), 2 * r, 1e-9, at + "they touch");
                seen.Add(e.Problem[1] + e.Problem[2] + words); kinds.Add($"{way}{M.y > k}{r:0.0}{near}"); if (seed > 40) continue;
                // The scene: the copy reaches the image, but only when Q is known. The readings agree.
                var plane = e.Scene.Planes[0]; b.Set("turn", 180).Wait(0.04); Is(b.Read("The copy") == "turned 90°", at + "the copy stops half way"); foreach (var q in e.Questions) Bench.Answer(q); b.Set("turn", 180).Wait(0.04); var lines = e.Scene.Shapes.Where(s => s.Visible && s.Colour == "BE185D" && s.Points.Length > 600).ToArray(); Is(lines.Length == 2, at + "the copy and the image"); foreach (var red in lines) for (int i = 0; i + 2 < red.Points.Length; i += 30) { var (x, y) = plane.Of(new V3(red.Points[i], red.Points[i + 1], red.Points[i + 2])); Is(Math.Abs(Far((x, y), N) - r) < 0.15, at + "the copy lies on the image"); }
                b.Set("slide", near).Wait(0.04); Is(b.Read("Between the circles") == "they touch", at + b.Read("Between the circles")); b.Set("slide", by).Wait(0.04); Is(b.Read("Between the circles") == Quest.Text.Num(Shortest(by), 2) + " units" || Math.Abs(NumbersList(b.Read("Between the circles"))[0] - Shortest(by)) < 0.011, at + "the reading");
                void In(string c, params (double x, double y)[] all) { foreach (var act in new[] { Q(c).Show, Q(c).Prove }) { act(); b.Wait(0.04); foreach (var o in all) Is(plane.Inside(o.x, o.y), $"{at}a point is outside the paper in {c}"); } }
                In("The centre of a reflected circle", M, N, (M.x + r, M.y), (N.x - r, N.y)); In("Prove that a quadrilateral is a trapezium", A, B, C, D); In("Area of a triangle with a reflected point", C, D, (-C.x, C.y)); In("Angle at the centre from an angle at the circle", A, B, S, M); In("Distance between two circles after a shift", M, N, (N.x + way * by + way * r, N.y));
            }
            Is(seen.Count > 150 && kinds.Count >= 14, $"only {seen.Count} different problems and {kinds.Count} kinds");
        });
        yield return ("exam-analytical-moved-circle: a wrong centre or radius still earns the later marks", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                const string id = "exam-analytical-moved-circle", centre = "The centre of a reflected circle", gap = "Distance between two circles after a shift", touch = "Shift a circle until it touches"; AlgebraFollows(id, seed, centre, "(11 ; 12)", "The equation of a reflected circle", _ => "(x - 11)^2 + (y - 12)^2 = " + b0(seed));
                string b0(int s) => AlgebraIn(((ExamProblem)new Bench(id, s).E).Problem[1])[0].Split('=')[1];
                AlgebraFollows(id, seed, centre, "(31 ; 12)", gap, b => { var e = (ExamProblem)b.E; string r2 = b0(seed); var P = NumbersIn(b.Q(centre).Reply.Model); double k = Expr.Read(AlgebraIn(b.Q(centre).Ask)[0].Split('=')[1]).Value, by = NumbersList(b.Q(gap).Ask).First() * (b.Q(gap).Ask.Contains("to the right") ? 1 : -1); return Exact.Num(Math.Sqrt(Math.Pow(31 + by - P.x, 2) + Math.Pow(12 - (2 * k - P.y), 2)) - 2 * Math.Sqrt(Expr.Read(r2).Value), 2); });
                AlgebraFollows(id, seed, "Radius from the centre form", "5", touch, b => { var P = NumbersIn(b.Q(centre).Reply.Model); double k = Expr.Read(AlgebraIn(b.Q(centre).Ask)[0].Split('=')[1]).Value; return Exact.Num(Math.Sqrt(100 - 4 * (P.y - k) * (P.y - k)), 2); });
            }
        });
        yield return ("exam-analytical-triangle-farm: the answers agree with the map, measured another way", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-analytical-triangle-farm", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double V(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                var n = NumbersList(string.Join(" ", Notation.Split(e.Problem[0]).Where((_, i) => i % 2 == 1))); var A = (x: n[0], y: n[1]); var B = (x: n[2], y: n[3]); var C = (x: n[4], y: n[5]); seen.Add(e.Problem[0]);
                foreach (var p in new[] { A, B, C }) Is(e.Scene.Props.Any(q => q.Model.Name == "AnalyticalPost" && q.At.X == p.x && q.At.Z == p.y), at + "a post stands at each corner");
                double Far((double x, double y) p, (double x, double y) q) => Math.Sqrt((p.x - q.x) * (p.x - q.x) + (p.y - q.y) * (p.y - q.y)); double Heron(double p, double q, double r) { double s = (p + q + r) / 2; return Math.Sqrt(s * (s - p) * (s - q) * (s - r)); }
                double c = Far(A, B), a = Far(B, C), d = Far(A, C); Close(V("Length of a side"), c, 1e-9, at + "AB");
                // The gate stands on the fence: the two parts together are as long as BC, and it is where the scene has it.
                var G = (x: V("Point on a line"), y: NumbersList(Notation.Split(e.Problem[1])[1])[0]); Close(Far(B, G) + Far(G, C), a, 1e-9, at + "G is between B and C"); var gate = e.Scene.Props.First(q => q.Model.Name == "AnalyticalGate"); Is(Math.Abs(gate.At.X - G.x) < 1e-9 && Math.Abs(gate.At.Z - G.y) < 1e-9, at + "the gate in the scene");
                // Inclination: turning the x-axis by it gives the direction of BC.
                double t = V("Inclination of a side") * Math.PI / 180, off = (Math.Cos(t) * (C.y - B.y) - Math.Sin(t) * (C.x - B.x)) / a; Is(Math.Abs(off) < 0.0009 && t > 0 && t < Math.PI, at + "inclination");
                // The pipe goes through the middles of AC and of AB.
                var line = Expr.Read(b.Q("Parallel line through a midpoint").Reply.Model.Split('=')[1]); Close(line.At(_ => (A.x + C.x) / 2), (A.y + C.y) / 2, 1e-9, at + "the pipe at M"); Close(line.At(_ => (A.x + B.x) / 2), (A.y + B.y) / 2, 1e-9, at + "the pipe at N");
                Close(V("Angle of a triangle"), Math.Acos((a * a + c * c - d * d) / (2 * a * c)) * 180 / Math.PI, 0.0501, at + "the angle with the cosine rule");
                Close(V("Ratio of areas"), Heron(c, Far(B, G), Far(A, G)) / Heron(a, c, d), 1e-7, at + "areas with Heron's formula");
                var W = NumbersIn(b.Q("Equally far from three points").Reply.Model); Close(Far(W, A), Far(W, B), 1e-9, at + "WA = WB"); Close(Far(W, C), Far(W, B), 1e-9, at + "WC = WB");
                // The equations in the solution of 1.7 are true at W.
                foreach (int i in new[] { 1, 2, 3 }) { var side = Notation.Split(b.Q("Equally far from three points").Working()[i]).Last(s => s.Contains("=") && !s.Contains("WA") && !s.Contains("WC")).Split('='); double At(string s) => Expr.Read(s).At(v => v == "x" ? W.x : W.y); Close(At(side[0]), At(side[1]), 1e-9, at + "an equation for W"); }
            }
            Is(seen.Count > 120, $"{seen.Count} different farms");
        });
        yield return ("exam-analytical-triangle-farm: marks that follow from an earlier mistake", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-analytical-triangle-farm", seed); var n = NumbersList(string.Join(" ", Notation.Split(((ExamProblem)b.E).Problem[0]).Where((_, i) => i % 2 == 1)));
                // An inclination that is 10° too large or too small changes the angle at B by 10°.
                var q = b.Q("Inclination of a side"); double t = Expr.Read(q.Reply.Model).Value, wrong = t > 90 ? t - 10 : t + 10, other = Math.Atan2(n[1] - n[3], n[0] - n[2]) * 180 / Math.PI; if (other < 0) other += 180;
                q.Type(Exact.Num(wrong, 1)); q.Type(Exact.Num(wrong, 1)); Is(q.Closed && q.Got == 0, $"seed {seed}: the inclination is wrong");
                double right = Expr.Read(b.Q("Angle of a triangle").Reply.Model).Value, turn = Math.Abs(t - other), mine = Math.Abs(wrong - other); if (Math.Abs(turn - right) > 0.2) mine = 180 - mine;
                b.Q("Angle of a triangle").Type(Exact.Num(mine, 1)); Is(b.Q("Angle of a triangle").Got == 4, $"seed {seed}: {mine} follows from {wrong}, but {b.Q("Angle of a triangle").Feedback}");
                // Another k between B and C gives another share of the farm.
                var k = b.Q("Point on a line"); double low = Math.Min(n[2], n[4]), high = Math.Max(n[2], n[4]); int bad = Enumerable.Range((int)low + 1, (int)(high - low) - 1).First(v => v != Expr.Read(k.Reply.Model).Value); k.Type($"{bad}"); k.Type($"{bad}");
                b.Q("Ratio of areas").Type(new Fraction((long)(bad - n[2]), (long)(n[4] - n[2])).ToString()); Is(b.Q("Ratio of areas").Got == 3, $"seed {seed}: the ratio follows from k = {bad}");
            }
        });
        yield return ("exam-analytical-parallelogram-roof: the answers agree with the plan, measured another way", () =>
        {
            var seen = new HashSet<string>(); int yes = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-analytical-parallelogram-roof", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; var part = Notation.Split(e.Problem[1]).Where((_, i) => i % 2 == 1).ToArray(); (double x, double y) At(string c) => NumbersIn(b.Q(c).Reply.Model); seen.Add(e.Problem[1]);
                var A = NumbersIn(part[0]); var B = NumbersIn(part[1]); var side = part[2].Split('=').Select(Expr.Read).ToArray(); double On((double x, double y) p) => side[0].At(v => v == "x" ? p.x : p.y) - side[1].At(_ => 0); double Far((double x, double y) p, (double x, double y) q) => Math.Sqrt((p.x - q.x) * (p.x - q.x) + (p.y - q.y) * (p.y - q.y));
                var C = At("Intercept of a line"); var D = At("Fourth corner of a parallelogram"); var K = At("Diagonals of a parallelogram"); var E = At("Where two lines meet"); var R = At("From parallelogram to rectangle"); var p4 = new[] { A, B, C, D };
                Is(C.x == 0, at + "C is on the y-axis"); Close(On(C), 0, 1e-9, at + "C is on BC"); Close(On(B), 0, 1e-9, at + "B is on BC");
                // Both pairs of opposite sides are equal, the corners go round without crossing, and the poles stand there.
                Close(Far(A, B), Far(C, D), 1e-9, at + "AB = DC"); Close(Far(A, D), Far(B, C), 1e-9, at + "AD = BC"); double Turn(int i) { var p = p4[i]; var q = p4[(i + 1) % 4]; var r = p4[(i + 2) % 4]; return (q.x - p.x) * (r.y - q.y) - (q.y - p.y) * (r.x - q.x); } Is(Enumerable.Range(0, 4).All(i => Math.Sign(Turn(i)) == Math.Sign(Turn(0))), at + "ABCD in this order");
                var poles = e.Scene.Props.Where(q => q.Model.Name == "AnalyticalPole").ToArray(); foreach (var p in p4) Is(poles.Any(q => q.At.X == p.x && q.At.Z == p.y), at + "a pole at each corner");
                foreach (var (p, q) in new[] { (A, C), (B, D) }) { Close(Far(p, K), Far(K, q), 1e-9, at + "K is in the middle"); Close(Far(p, K) + Far(K, q), Far(p, q), 1e-9, at + "K is on the diagonal"); }
                var gaps = b.Q("Is it a rhombus?").Gaps.All; string Chosen(int i) => gaps[i].Options[gaps[i].Right]; Close(Expr.Read(Chosen(0).Trim('`')).Value, (A.y - C.y) / (A.x - C.x), 1e-9, at + "gradient of AC"); Close(Expr.Read(Chosen(1).Trim('`')).Value, (B.y - D.y) / (B.x - D.x), 1e-9, at + "gradient of BD");
                bool same = Math.Abs(Far(A, B) - Far(B, C)) < 1e-9; if (same) yes++; Is(Chosen(2).EndsWith("is a rhombus") == same, at + "a rhombus has four equal sides"); Is(gaps[2].Options.Distinct().Count() == 3, at + "options");
                // E is the point of BC that is nearest to A, found by walking along BC; the beam goes through A and E.
                double best = 9e9, near = 0; for (int i = 0; i <= 2000; i++) { double s = i / 2000.0, far = Far(A, (B.x + s * (C.x - B.x), B.y + s * (C.y - B.y))); if (far < best) { best = far; near = s; } } Close(Far(E, (B.x + near * (C.x - B.x), B.y + near * (C.y - B.y))), 0, 0.01, at + "E is nearest to A");
                var beam = Expr.Read(b.Q("Equation of a perpendicular line").Reply.Model.Split('=')[1]); Close(beam.At(_ => A.x), A.y, 1e-9, at + "the beam at A"); Close(beam.At(_ => E.x), E.y, 1e-9, at + "the beam at E");
                double shoelace = Math.Abs(Enumerable.Range(0, 4).Sum(i => p4[i].x * p4[(i + 1) % 4].y - p4[(i + 1) % 4].x * p4[i].y)) / 2; Close(Expr.Read(b.Q("Area of a parallelogram").Reply.Model).Value, shoelace, 1e-9, at + "area with the coordinates");
                // The new A: Pythagoras in triangle ABC, and A stays on the line AD.
                Close(Far(R, C) * Far(R, C), Far(R, B) * Far(R, B) + Far(B, C) * Far(B, C), 1e-9, at + "90° at B"); Close((R.x - A.x) * (D.y - A.y) - (R.y - A.y) * (D.x - A.x), 0, 1e-9, at + "the new A is on AD");
            }
            Is(seen.Count > 60, $"{seen.Count} different roofs"); Is(yes < 60, $"{yes} of 200 roofs are rhombuses");
        });
        yield return ("exam-analytical-parallelogram-roof: a wrong corner still earns the marks that follow, and the roof slides into a rectangle", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-analytical-parallelogram-roof", seed); var part = Notation.Split(((ExamProblem)b.E).Problem[1]); var A = NumbersIn(part[1]); var B = NumbersIn(part[3]); string P(double x, double y) => $"({Exact.Num(x)} ; {Exact.Num(y)})"; void Wrong(Question q, string t) { q.Type(t); q.Type(t); Is(q.Closed && q.Got == 0, $"seed {seed}: {t} is wrong"); }
                Wrong(b.Q("Intercept of a line"), "(20 ; 30)"); b.Q("Fourth corner of a parallelogram").Type(P(A.x + 20 - B.x, A.y + 30 - B.y)); Is(b.Q("Fourth corner of a parallelogram").Got == 2, $"seed {seed}: D follows from C"); b.Q("Diagonals of a parallelogram").Type(P((A.x + 20) / 2, (A.y + 30) / 2)); Is(b.Q("Diagonals of a parallelogram").Got == 2, $"seed {seed}: K follows from C");
                Wrong(b.Q("Where two lines meet"), "(20 ; 30)"); b.Q("From parallelogram to rectangle").Type(P(B.x + A.x - 20, B.y + A.y - 30)); Is(b.Q("From parallelogram to rectangle").Got == 3, $"seed {seed}: the new A follows from E");
                var last = b.Q("From parallelogram to rectangle"); last.Prove(); b.Wait(3); var R = NumbersIn(last.Reply.Model); Is(b.E.Scene.Props.Any(q => q.Model.Name == "AnalyticalPole" && Math.Abs(q.At.X - R.x) < 1e-9 && Math.Abs(q.At.Z - R.y) < 1e-9), $"seed {seed}: the pole ends at the new A");
            }
        });
        yield return ("exam-analytical-circle-expanded: the answers agree with the map, measured another way", () =>
        {
            var seen = new HashSet<string>(); int between = 0, inside = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-analytical-circle-expanded", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double V(string c) => Expr.Read(b.Q(c).Reply.Model).Value; double Far((double x, double y) p, (double x, double y) q) => Math.Sqrt((p.x - q.x) * (p.x - q.x) + (p.y - q.y) * (p.y - q.y));
                string given = Notation.Split(e.Problem[0]).First(s => s.Contains("x^2")); seen.Add(e.Problem[0] + e.Problem[1] + e.Problem[2]); var left = Expr.Read(given.Split('=')[0]); double Circle(double x, double y) => left.At(n => n == "x" ? x : y);
                var H = NumbersIn(Notation.Split(e.Problem[1]).First(s => s.StartsWith("H("))); var E = NumbersIn(Notation.Split(e.Problem[2]).First(s => s.StartsWith("E("))); var W = NumbersIn(Notation.Split(e.Problem[2]).First(s => s.StartsWith("W(")));
                // The centre and the radius give points on the circle of the problem, all the way round, and the tower stands there.
                var M = NumbersIn(b.Q("Centre from the expanded form").Reply.Model); double r = V("Radius from the expanded form"); for (int t = 0; t < 360; t += 30) Close(Circle(M.x + r * Math.Cos(t * Math.PI / 180), M.y + r * Math.Sin(t * Math.PI / 180)), 0, 1e-9, at + "the circle");
                var tower = e.Scene.Props.First(p => p.Model.Name == "AnalyticalExamTower"); Is(tower.At.X == M.x && tower.At.Z == M.y, at + "the tower stands at M");
                // Walk along the road: the sign changes at A and at B, and nowhere else.
                var roots = new List<double>(); for (int x = -20; x <= 20; x++) if (Math.Abs(Circle(x, 0)) < 1e-9) roots.Add(x); var road = NumbersList(b.Q("Where a circle cuts the x-axis").Reply.Model); Is(roots.Count == 2 && road.Count == 2 && roots.Contains(road[0]) && roots.Contains(road[1]) && road[0] < road[1], at + "A and B");
                Close(V("Distance from the centre"), Far(H, M), 1e-9, at + "HM"); var club = b.Q("Point inside or outside a circle"); bool isIn = Circle(H.x, H.y) < 0; if (isIn) inside++; Is(club.Options[club.Right].StartsWith(isIn ? "No" : "Yes"), at + "the club"); Is(club.Options.Distinct().Count() == 3, at + "options");
                // The chord: from E the circle is equally far along the line on both sides.
                var chord = Expr.Read(b.Q("Equation of a chord with a known midpoint").Reply.Model.Split('=')[1]); double Y(double x) => chord.At(_ => x); Close(Y(E.x), E.y, 1e-9, at + "E is on the chord");
                double Edge(int s) { double low = 0, high = 40; for (int i = 0; i < 60; i++) { double mid = (low + high) / 2; if (Circle(E.x + s * mid, Y(E.x + s * mid)) < 0) low = mid; else high = mid; } return low; } Close(Edge(1), Edge(-1), 1e-6, at + "E is in the middle of the chord");
                // The lines through W: the shortest distance from M to the line, against the radius.
                var miss = b.Q("Lines that miss a circle"); var t2 = NumberLine.Read(miss.Reply.Model); if (miss.Reply.Model.Contains("< t <")) between++; Is(miss.Ask.Contains($"tx {(W.y < 0 ? "-" : "+")} {Math.Abs(W.y)}"), at + "the line passes through W");
                var small = Expr.Read(Notation.Split(miss.Working()[3])[1].Split('<', '>')[0]); bool less = miss.Working()[3].Contains("<"); var product = Expr.Read(Notation.Split(miss.Working()[4])[1].Split('<', '>')[0]);
                for (double g = -6; g <= 6; g += 0.0371) { double far = Math.Abs(g * M.x - M.y + W.y) / Math.Sqrt(1 + g * g); if (Math.Abs(far - r) < 1e-6) continue; Is(t2.Has(g) == far > r, $"{at}t = {g}"); double v = small.At(_ => g); Is(less == v < 0 == far > r, at + "the inequality in the solution"); Close(product.At(_ => g), v, 1e-9, at + "the factors in the solution"); }
                foreach (double end in System.Text.RegularExpressions.Regex.Matches(miss.Reply.Model, @"-?\d+(/\d+)?").Select(m => Expr.Read(m.Value).Value)) Close(Math.Abs(end * M.x - M.y + W.y) / Math.Sqrt(1 + end * end), r, 1e-6, at + "the end values touch the circle");
            }
            Is(seen.Count > 120, $"{seen.Count} different problems"); Is(between > 30 && between < 190, $"{between} of 200 between"); Is(inside > 40 && inside < 160, $"{inside} of 200 inside");
        });
        yield return ("exam-analytical-circle-expanded: marks that follow from a wrong centre", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-analytical-circle-expanded", seed); var e = (ExamProblem)b.E; var M = NumbersIn(b.Q("Centre from the expanded form").Reply.Model); var H = NumbersIn(Notation.Split(e.Problem[1]).First(s => s.StartsWith("H("))); var E = NumbersIn(Notation.Split(e.Problem[2]).First(s => s.StartsWith("E(")));
                var q = b.Q("Centre from the expanded form"); string wrong = Exact.Point(-M.x, -M.y); q.Type(wrong); q.Type(wrong); Is(q.Closed && q.Missed, $"seed {seed}: {wrong} is wrong");
                var road = NumbersList(b.Q("Where a circle cuts the x-axis").Reply.Model); b.Q("Where a circle cuts the x-axis").Type($"x = {-road[0]} or x = {-road[1]}"); Is(b.Q("Where a circle cuts the x-axis").Got == 3, $"seed {seed}: the road follows from the centre");
                long far = (long)((H.x + M.x) * (H.x + M.x) + (H.y + M.y) * (H.y + M.y)); if (far > 0) { b.Q("Distance from the centre").Type(Exact.Root(far)); Is(b.Q("Distance from the centre").Got == 2, $"seed {seed}: HM follows from the centre"); }
                if (E.y == -M.y || E.x == -M.x) continue; var chord = b.Q("Equation of a chord with a known midpoint"); chord.Type($"y = ({-(E.x + M.x)})/({E.y + M.y}) * (x - ({E.x})) + ({E.y})".Replace("−", "-")); Is(chord.Got == 4, $"seed {seed}: the chord follows from the centre, but {chord.Feedback}");
            }
        });
        yield return ("exam-analytical-circle-expanded: the aircraft flies along the chord from C to D", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-analytical-circle-expanded", seed); var chord = b.Q("Equation of a chord with a known midpoint"); var line = Expr.Read(chord.Reply.Model.Split('=')[1]); chord.Prove(); var craft = b.E.Scene.Props.First(p => p.Model.Name == "AnalyticalExamAircraft");
                for (int i = 0; i < 8; i++) { b.Wait(0.5); Close(line.At(_ => craft.At.X), craft.At.Z, 1e-9, $"seed {seed}: on the line"); }
            }
        });
        yield return ("exam-analytical-circle-triangle: the answers agree with the picture, measured another way", () =>
        {
            var seen = new HashSet<string>(); var angles = new HashSet<string>(); int left = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-analytical-circle-triangle", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double V(string c) => Expr.Read(b.Q(c).Reply.Model).Value; double Far((double x, double y) p, (double x, double y) q) => Math.Sqrt((p.x - q.x) * (p.x - q.x) + (p.y - q.y) * (p.y - q.y));
                var pipe = Notation.Split(e.Problem[0]).First(s => s.Contains("^2")).Split('='); var left1 = Expr.Read(pipe[0]); double r2 = Expr.Read(pipe[1]).Value, r = Math.Sqrt(r2); double Circle((double x, double y) p) => left1.At(n => n == "x" ? p.x : p.y) - r2; seen.Add(pipe[0] + e.Problem[1]);
                // The centre is where the circle's expression is smallest: halfway between points at equal height.
                (double x, double y) M = ((left1.At(n => n == "x" ? -1 : 0) - left1.At(n => n == "x" ? 1 : 0)) / 4, (left1.At(n => n == "x" ? 0 : -1) - left1.At(n => n == "x" ? 0 : 1)) / 4); Close(Circle(M), -r2, 1e-9, at + "M");
                var P = NumbersIn(Notation.Split(e.Problem[1]).First(s => s.StartsWith("P("))); Close(Circle(P), 0, 1e-9, at + "P is on the pipe"); Is(M.y > r && M.y < 1.5 * r, at + "the pipe lies above the ground");
                // The beam passes through P and has no other point in common with the pipe. It meets the ground at D.
                var beam = Expr.Read(b.Q("Equation of a tangent").Reply.Model.Split('=')[1]); double Y(double x) => beam.At(_ => x); Close(Y(P.x), P.y, 1e-9, at + "the beam at P"); foreach (double g in new[] { -5, -1, -0.01, 0.01, 1, 5 }) Is(Circle((P.x + g, Y(P.x + g))) > 0, at + "the beam stays outside the pipe");
                var D = Places(b.Q("Where a line cuts the x-axis").Reply.Model); Close(D.y, 0, 0, at + "D is on the ground"); Close(Y(D.x), 0, 1e-9, at + "D is on the beam"); if (D.x < M.x) left++;
                Close(V("Length of a side"), Far(P, D), 1e-9, at + "PD"); Close(V("Area of a right-angled triangle"), Math.Abs((P.x - M.x) * (D.y - M.y) - (D.x - M.x) * (P.y - M.y)) / 2, 1e-9, at + "area with the coordinates");
                // T is on MD, one radius from M. The angle comes from the cosine rule in triangle PTM.
                double md = Far(M, D); (double x, double y) T = (M.x + (D.x - M.x) * r / md, M.y + (D.y - M.y) * r / md); Close(Circle(T), 0, 1e-9, at + "T"); double pt = Far(P, T); Close(V("Angle in a triangle with two radii"), Math.Acos((pt * pt + r2 - r2) / (2 * pt * r)) * 180 / Math.PI, 0.0501, at + "the angle at T"); angles.Add(b.Q("Angle in a triangle with two radii").Reply.Model);
                var round = b.Q("Circle through the corners of a triangle").Reply.Model.Split('=').Select(Expr.Read).ToArray(); foreach (var c in new[] { M, P, D }) Close(round[0].At(n => n == "x" ? c.x : c.y), round[1].Value, 1e-9, at + "the circle through M, P and D");
                // The foot of the steel beam and the pipe in the scene, measured in the plane: 1 unit is 0.5 of the scene.
                var ring = e.Scene.Props.First(p => p.Model.Name == "AnalyticalExamPipe"); var steel = e.Scene.Props.First(p => p.Model.Name == "AnalyticalExamBeam"); Close(ring.Scale, r / 2, 1e-9, at + "size of the pipe"); double turn = steel.Turn.Z * Math.PI / 180;
                double off = (ring.At.X - steel.At.X) * -Math.Sin(turn) + (ring.At.Y - steel.At.Y) * Math.Cos(turn); Close(Math.Abs(off), r / 2, 1e-9, at + "the steel beam touches the pipe in the scene");
            }
            Is(seen.Count > 100, $"{seen.Count} different pipes"); Is(angles.Count >= 4, $"{angles.Count} different angles"); Is(left > 50 && left < 150, $"{left} beams of 200 go down to the left");
        });
        yield return ("exam-analytical-circle-triangle: marks that follow from an earlier mistake", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-analytical-circle-triangle", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; void Wrong(string c, string t) { var q = b.Q(c); q.Type(t); q.Type(t); Is(q.Missed, $"{at}{t} is wrong"); } void Full(string c, string t) { b.Q(c).Type(t); Is(b.Q(c).Got == b.Q(c).Marks, $"{at}{t} follows, but {b.Q(c).Feedback}"); }
                Wrong("Equation of a tangent", "y = 3x - 20"); Full("Where a line cuts the x-axis", "(20/3 ; 0)");
                b = new Bench("exam-analytical-circle-triangle", seed); var circle = Notation.Split(e.Problem[0]).First(s => s.Contains("^2")).Split('='); var expr = Expr.Read(circle[0]); double mx = (expr.At(n => n == "x" ? -1 : 0) - expr.At(n => n == "x" ? 1 : 0)) / 4, my = (expr.At(n => n == "x" ? 0 : -1) - expr.At(n => n == "x" ? 0 : 1)) / 4, r = Math.Sqrt(Expr.Read(circle[1]).Value);
                var P = NumbersIn(Notation.Split(e.Problem[1]).First(s => s.StartsWith("P("))); double x = P.x + 30; Wrong("Where a line cuts the x-axis", $"({Exact.Num(x)} ; 0)"); Full("Length of a side", Exact.Root((long)(900 + P.y * P.y)));
                Full("Circle through the corners of a triangle", $"(x - ({Exact.Num((mx + x) / 2)}))^2 + (y - {Exact.Num(my / 2)})^2 = {Exact.Num(((x - mx) * (x - mx) + my * my) / 4)}");
                b = new Bench("exam-analytical-circle-triangle", seed); Wrong("Length of a side", "50"); Full("Area of a right-angled triangle", Exact.Num(25 * r, 2)); Full("Angle in a triangle with two radii", Exact.Num((180 - Math.Atan(50 / r) * 180 / Math.PI) / 2, 1));
            }
        });
        yield return ("exam-analytical-semicircle: the answers agree with the plan, measured another way", () =>
        {
            var seen = new HashSet<string>(); var angles = new HashSet<string>(); int less = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-analytical-semicircle", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double Far((double x, double y) k, (double x, double y) l) => Math.Sqrt((k.x - l.x) * (k.x - l.x) + (k.y - l.y) * (k.y - l.y)); (double x, double y) Point1(string c) => NumbersIn(b.Q(c).Reply.Model);
                var given = Notation.Split(e.Problem[0]).First(s => s.Contains("^2")).Split('='); var left = Expr.Read(given[0]); double r2 = Expr.Read(given[1]).Value, r = Math.Sqrt(r2); double Circle((double x, double y) k) => left.At(n => n == "x" ? k.x : k.y) - r2; seen.Add(string.Join("", e.Problem));
                var P = NumbersIn(Notation.Split(e.Problem[0]).First(s => s.StartsWith("P("))); Close(Circle(P), 0, 1e-9, at + "P is on the circle");
                // L: of all the points of the circle it is the one that is farthest from P.
                var L = Point1("The other end of a diameter"); Close(Circle(L), 0, 1e-9, at + "L is on the circle"); Close(Far(P, L), 2 * r, 1e-9, at + "PL is a diameter"); (double x, double y) M = ((P.x + L.x) / 2, (P.y + L.y) / 2); Close(Circle(M), -r2, 1e-9, at + "M");
                double d = Expr.Read(b.Q("An unknown coordinate on a circle").Reply.Model).Value; var R = (x: d, y: NumbersList(Notation.Split(e.Problem[1]).First(s => s.StartsWith("R(")).Replace("d", "0"))[1]); Close(Circle(R), 0, 1e-9, at + "R is on the circle");
                bool more = e.Problem[1].Contains("`d > 0`"); Is(more == d > 0 && (more || e.Problem[1].Contains("`d < 0`")), at + "the sign of d"); int same = 0; for (int x = -40; x <= 40; x++) if (Math.Abs(Circle((x, R.y))) < 1e-9 && x > 0 == more) same++; Is(same == 1, at + "only one value of d"); if (!more) less++;
                // The angle at L with the cosine rule, and with the solution's own numbers.
                double lp = Far(L, P), lr = Far(L, R), pr = Far(P, R), angle = Expr.Read(b.Q("Angle between two chords").Reply.Model).Value; Close(angle, Math.Acos((lp * lp + lr * lr - pr * pr) / (2 * lp * lr)) * 180 / Math.PI, 0.0501, at + "the angle at L"); Close(lr * lr + pr * pr, lp * lp, 1e-6, at + "90° at R"); angles.Add(b.Q("Angle between two chords").Reply.Model);
                foreach (var (row, end) in new[] { (1, P), (3, R) }) { double t = double.Parse(System.Text.RegularExpressions.Regex.Match(b.Q("Angle between two chords").Working()[row], @"([\d,.]+)°`$").Groups[1].Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture) * Math.PI / 180; Close(Math.Sin(t) * (end.x - L.x) - Math.Cos(t) * (end.y - L.y), 0, 0.003, at + "an inclination in the solution"); }
                // V: walk along the drain, and look for the places where it crosses the edge.
                var line = Expr.Read(Notation.Split(e.Problem[2]).First(s => s.StartsWith("y =")).Split('=')[1]); double Y(double x) => line.At(_ => x); Close(Y(P.x), P.y, 1e-9, at + "the drain goes through P"); var V = Point1("Where a line cuts a circle again"); var cuts = new List<double>();
                for (int i = -400; i < 400; i++) { double x0 = i * 0.05 + 0.013, x1 = x0 + 0.05; if (Circle((x0, Y(x0))) > 0 == Circle((x1, Y(x1))) > 0) continue; bool sign = Circle((x0, Y(x0))) > 0; for (int j = 0; j < 45; j++) { double half = (x0 + x1) / 2; if (Circle((half, Y(half))) > 0 == sign) x0 = half; else x1 = half; } cuts.Add(x0); }
                Is(cuts.Count == 2, at + "the drain crosses the edge twice"); double other = cuts.OrderBy(x => Math.Abs(x - P.x)).Last(); Close(other, V.x, 1e-6, at + "V"); Close(Y(other), V.y, 1e-6, at + "V");
                var quadratic = Expr.Read(Notation.Split(b.Q("Where a line cuts a circle again").Working()[1])[1].Split('=')[0]); foreach (double x in cuts) Close(quadratic.At(_ => x), 0, 1e-4, at + "the quadratic equation"); var first = Notation.Split(b.Q("Where a line cuts a circle again").Working()[0])[1].Split('='); foreach (double x in new[] { 0.0, 1, -3 }) Close(Expr.Read(first[0]).At(_ => x) - r2, Circle((x, Y(x))), 1e-6, at + "the substitution");
                // The walls: each has one point in common with the circle, all its other points are outside, and they meet at 90°.
                var wall = Expr.Read(b.Q("Tangent at the second point").Reply.Model.Split('=')[1]); double W(double x) => wall.At(_ => x); Close(W(V.x), V.y, 1e-9, at + "the wall at V"); foreach (double k in new[] { -6, -1, -0.01, 0.01, 1, 6 }) Is(Circle((V.x + k, W(V.x + k))) > 0, at + "the wall stays outside");
                var proof = b.Q("Two tangents that are perpendicular").Gaps; double Pick(int i) => Expr.Read(proof.All[i].Options[proof.All[i].Right].Trim('`')).Value; double wp = Pick(1); foreach (double k in new[] { -6, -0.01, 0.01, 6 }) Is(Circle((P.x + k, P.y + wp * k)) > 0, at + "the wall at P stays outside"); Close(Pick(0), (P.y - M.y) / (P.x - M.x), 1e-9, at + "the gradient of MP"); Close(1 + wp * (W(1) - W(0)), 0, 1e-9, at + "the walls are perpendicular"); Is(Pick(2) == -1, at + "the product"); foreach (var gap in proof.All) Is(gap.Options.Distinct().Count() == gap.Options.Length && gap.Options.Length >= 3, at + "options of a gap");
                foreach (var a in e.Questions) Is(a.Working().Length >= Math.Min(2, a.Marks) || a.Gaps != null, at + a.Concept);
            }
            Is(seen.Count > 100, $"{seen.Count} different problems"); Is(angles.Count >= 4, $"{angles.Count} different angles"); Is(less > 40 && less < 160, $"{less} of 200 with d < 0");
        });
        yield return ("exam-analytical-semicircle: the arms of the square always go through P and L", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("exam-analytical-semicircle", seed); var push = (LabSlider)b.E.Controls.First(c => c.Id == "push"); var P = NumbersIn(Notation.Split(((ExamProblem)b.E).Problem[0]).First(s => s.StartsWith("P("))); var L = NumbersIn(b.Q("The other end of a diameter").Reply.Model); double cx = (P.x + L.x) / 2, cy = (P.y + L.y) / 2; var square = b.E.Scene.Props.First(p => p.Model.Name == "AnalyticalExamBuildersSquare"); var ring = b.E.Scene.Props.First(p => p.Model.Name == "AnalyticalExamRing");
                Is(push.Min <= -4 && push.Max >= 4, $"seed {seed}: the square can move both ways"); double radius = Math.Sqrt((P.x - cx) * (P.x - cx) + (P.y - cy) * (P.y - cy));
                foreach (double v in new[] { push.Min, 0, push.Max })
                {
                    b.Set("push", v).Wait(0.1); double x = square.At.X - ring.At.X + cx, y = square.At.Z - ring.At.Z + cy; Close(Math.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)), radius, 1e-9, $"seed {seed}: the corner stays on the edge"); if (v == 0) Close(x, Expr.Read(b.Q("An unknown coordinate on a circle").Reply.Model).Value, 1e-9, $"seed {seed}: the corner starts at R");
                    // One arm lies along x of the model, and the other one a quarter turn from it. Each points to one end of the diameter.
                    bool Hits(V3 arm, (double x, double y) k) { var to = square.Place(arm) - square.At; double tx = k.x - x, ty = k.y - y; return Math.Abs(to.X * ty - to.Z * tx) < 1e-6 && to.X * tx + to.Z * ty > 0; } var one = new V3(1, 0, 0); var two = new V3(0, 0, 1); Is(Hits(one, P) && Hits(two, L) || Hits(one, L) && Hits(two, P), $"seed {seed}: the arms at {v}");
                }
            }
        });
        yield return ("exam-analytical-semicircle: marks that follow from an earlier mistake", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-analytical-semicircle", seed); string at = $"seed {seed}: "; void Wrong(string c, string t) { var q = b.Q(c); q.Type(t); q.Type(t); Is(q.Missed, $"{at}{t} is wrong"); } void Full(string c, string t) { b.Q(c).Type(t); Is(b.Q(c).Got == b.Q(c).Marks, $"{at}{t} follows, but {b.Q(c).Feedback}"); }
                var P = NumbersIn(Notation.Split(((ExamProblem)b.E).Problem[0]).First(s => s.StartsWith("P("))); var L = NumbersIn(b.Q("The other end of a diameter").Reply.Model); double ry = NumbersList(Notation.Split(((ExamProblem)b.E).Problem[1]).First(s => s.StartsWith("R(")).Replace("d", "0"))[1], d = Expr.Read(b.Q("An unknown coordinate on a circle").Reply.Model).Value;
                double Way(double x, double y) => Math.Atan2(y, x) * 180 / Math.PI; double Between(double k, double l) { double t = Math.Abs(k - l) % 360; return t > 180 ? 360 - t : t; }
                double d2 = d + (d > 0 ? 1 : -1); Wrong("An unknown coordinate on a circle", Exact.Num(d2)); Full("Angle between two chords", Exact.Num(Between(Way(P.x - L.x, P.y - L.y), Way(d2 - L.x, ry - L.y)), 1));
                // A wrong V: the tangent there is perpendicular to the line from M.
                var V = NumbersIn(b.Q("Where a line cuts a circle again").Reply.Model); double mx = (P.x + L.x) / 2, my = (P.y + L.y) / 2, vx = V.x + (V.x > mx ? 1 : -1); Wrong("Where a line cuts a circle again", $"({Exact.Num(vx)} ; {Exact.Num(V.y)})"); double m = -(vx - mx) / (V.y - my); Full("Tangent at the second point", $"y = ({Exact.Num(-(vx - mx))})/({Exact.Num(V.y - my)})(x - ({Exact.Num(vx)})) + ({Exact.Num(V.y)})");
            }
        });
        yield return ("exam-analytical-two-circles: the answers agree with the stage, measured another way", () =>
        {
            var seen = new HashSet<string>(); int left = 0, across = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-analytical-two-circles", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double Far((double x, double y) u, (double x, double y) v) => Math.Sqrt((u.x - v.x) * (u.x - v.x) + (u.y - v.y) * (u.y - v.y));
                var small = Notation.Split(e.Problem[0]).First(s => s.Contains("^2")).Split('='); var left1 = Expr.Read(small[0]); double r2 = Expr.Read(small[1]).Value, r = Math.Sqrt(r2); double Circle((double x, double y) u) => left1.At(n => n == "x" ? u.x : u.y) - r2; seen.Add(string.Join("", e.Problem));
                (double x, double y) M = ((left1.At(n => n == "x" ? -1 : 0) - left1.At(n => n == "x" ? 1 : 0)) / 4, (left1.At(n => n == "x" ? 0 : -1) - left1.At(n => n == "x" ? 0 : 1)) / 4); Close(Circle(M), -r2, 1e-9, at + "M");
                var P = NumbersIn(Notation.Split(e.Problem[1]).First(s => s.StartsWith("P("))); var E = NumbersIn(Notation.Split(e.Problem[1]).First(s => s.StartsWith("E("))); Close(Circle(P), 0, 1e-9, at + "P is on the circle"); Close((P.x - M.x) * (E.x - P.x) + (P.y - M.y) * (E.y - P.y), 0, 1e-9, at + "the tape is a tangent at P");
                var Q = NumbersIn(b.Q("The other end from the midpoint").Reply.Model); Close(Far(P, E), Far(E, Q), 1e-9, at + "E is in the middle"); Close(Far(P, Q), 2 * Far(P, E), 1e-9, at + "P, E and Q lie on one line");
                // N is the place on the line through M where the line through P and Q is as far away as Q is: search for it.
                double t = Expr.Read(b.Q("The centre from a common tangent").Reply.Model).Value; (double x, double y) N = (t, M.y); double R = Far(N, Q), pq = Far(P, Q); double Off((double x, double y) u) => Math.Abs((Q.x - P.x) * (u.y - P.y) - (Q.y - P.y) * (u.x - P.x)) / pq; Close(Off(N), R, 1e-9, at + "N is one radius from the tape"); Is(e.Problem[0].Contains($"N(t ; {M.y})"), at + "N in the problem");
                if (t < M.x) left++; if (((Q.x - P.x) * (N.y - P.y) - (Q.y - P.y) * (N.x - P.x)) * ((Q.x - P.x) * (M.y - P.y) - (Q.y - P.y) * (M.x - P.x)) < 0) across++;
                // The gap: the shortest way between points of the two circles.
                double gap = Expr.Read(b.Q("The gap between two circles").Reply.Model).Value, best = 1e9; for (int i = 0; i < 360; i++) { double u = i * Math.PI / 180; best = Math.Min(best, Math.Abs(Far((M.x + r * Math.Cos(u), M.y + r * Math.Sin(u)), N) - R)); } Close(gap, best, 1e-6, at + "the gap");
                // Slid by k, the small circle has one point on the large circle and all the others inside it.
                var ks = Roots(b.Q("One circle touches another from inside").Reply.Model); Is(ks.Length == 2 && ks[0] < ks[1], at + "two values of k"); foreach (double k in ks) { double most = 0; for (int i = 0; i < 360; i++) { double u = i * Math.PI / 180; most = Math.Max(most, Far((M.x + k + r * Math.Cos(u), M.y + r * Math.Sin(u)), N)); } Close(most, R, 1e-6, $"{at}k = {k}"); }
                // The third circle has every point from which AB is seen at a right angle. Search along the small circle for these points.
                var q = b.Q("Line through the points where two circles cut"); var A = NumbersIn(Notation.Split(q.Ask).First(s => s.StartsWith("A("))); var B = NumbersIn(Notation.Split(q.Ask).First(s => s.StartsWith("B("))); double Third((double x, double y) u) => (u.x - A.x) * (u.x - B.x) + (u.y - A.y) * (u.y - B.y); (double x, double y) On(double u) => (M.x + r * Math.Cos(u), M.y + r * Math.Sin(u));
                var line = Expr.Read(q.Reply.Model.Split('=')[0]); int cuts = 0; for (int i = 0; i < 360; i++) { double u = i * Math.PI / 180 + 0.001, v = u + Math.PI / 180; bool sign = Third(On(u)) > 0; if (sign == Third(On(v)) > 0) continue; for (int j = 0; j < 45; j++) { double mid = (u + v) / 2; if (Third(On(mid)) > 0 == sign) u = mid; else v = mid; } cuts++; Close(line.At(n => n == "x" ? On(u).x : On(u).y), 0, 1e-6, at + "the line goes through a point of both circles"); } Is(cuts == 2, $"{at}{cuts} points");
                // The equations in the solution are those of the two circles.
                foreach (int row in new[] { 2, 3 }) { var eq = Expr.Read(Notation.Split(q.Working()[row]).Last(s => s.EndsWith("= 0")).Split('=')[0]); foreach (var u in new[] { (0.0, 0.0), (1.5, -2.0), (3, 7) }) Close(eq.At(n => n == "x" ? u.Item1 : u.Item2), row == 2 ? Third(u) : Circle(u), 1e-6, at + "expanded equation"); }
                foreach (var a in e.Questions) Is(a.Working().Length >= Math.Min(2, a.Marks) || a.Options.Length > 0, at + a.Concept);
            }
            Is(seen.Count > 100, $"{seen.Count} different problems"); Is(left > 50 && left < 150, $"{left} of 200 to the left"); Is(across > 60 && across < 190, $"{across} of 200 tapes pass between the centres");
        });
        yield return ("exam-analytical-two-circles: marks that follow from an earlier mistake", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-analytical-two-circles", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; void Wrong(string c, string t) { var q = b.Q(c); q.Type(t); q.Type(t); Is(q.Missed, $"{at}{t} is wrong"); } void Full(string c, string t) { b.Q(c).Type(t); Is(b.Q(c).Got == b.Q(c).Marks, $"{at}{t} follows, but {b.Q(c).Feedback}"); }
                var small = Notation.Split(e.Problem[0]).First(s => s.Contains("^2")).Split('='); double r = Math.Sqrt(Expr.Read(small[1]).Value); var N = Notation.Split(e.Problem[0]).First(s => s.StartsWith("N(")); double y = Expr.Read(N.Trim(')').Split(';')[1]).Value; var P = NumbersIn(Notation.Split(e.Problem[1]).First(s => s.StartsWith("P("))); var E = NumbersIn(Notation.Split(e.Problem[1]).First(s => s.StartsWith("E("))); var Q = NumbersIn(b.Q("The other end from the midpoint").Reply.Model);
                var left1 = Expr.Read(small[0]); double mx = (left1.At(n => n == "x" ? -1 : 0) - left1.At(n => n == "x" ? 1 : 0)) / 4, t = Expr.Read(b.Q("The centre from a common tangent").Reply.Model).Value;
                // A wrong Q: t is where the line through it, perpendicular to the tape, meets the line of the centres.
                double x1 = Q.x + 1; Wrong("The other end from the midpoint", $"({Exact.Num(x1)} ; {Exact.Num(Q.y)})"); Full("The centre from a common tangent", Exact.Num(t + 1)); 
                // A wrong t: the gap and the slide use it.
                b = new Bench("exam-analytical-two-circles", seed); double t2 = t + (t > mx ? 3 : -3), R = Math.Sqrt((t2 - Q.x) * (t2 - Q.x) + (y - Q.y) * (y - Q.y)); Wrong("The centre from a common tangent", Exact.Num(t2)); double gap = Math.Abs(t2 - mx) - r - R; if (gap > 0.02) Full("The gap between two circles", Exact.Num(gap, 2)); if (R > r + 0.02) Full("One circle touches another from inside", $"k = {Exact.Num(t2 - mx - R + r, 2)} or k = {Exact.Num(t2 - mx + R - r, 2)}");
            }
        });
        yield return ("exam-analytical-two-circles: the small light slides until its circle touches from inside", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-analytical-two-circles", seed); var lights = b.E.Scene.Props.Where(p => p.Model.Name == "AnalyticalExamSpotlight").ToArray(); double start = lights[0].At.X; var ks = Roots(b.Q("One circle touches another from inside").Reply.Model); b.Q("One circle touches another from inside").Prove(); var stops = new List<double>();
                for (int i = 0; i < 45; i++) { b.Wait(0.1); if (Math.Abs(Math.Abs(lights[0].At.X - lights[1].At.X) - (lights[1]["Light"].Scale.X - lights[0]["Light"].Scale.X)) < 1e-9) stops.Add(lights[0].At.X - start); }
                foreach (double k in ks) Is(stops.Any(s => Math.Abs(s - k) < 1e-6), $"seed {seed}: the light stops after {k}");
                b.Q("A constant added to the equation of a circle").Prove(); double size = lights[0]["Light"].Scale.X; b.Wait(3); Is(lights[0]["Light"].Scale.X < 0.6 * size && Math.Abs(lights[0].At.X - start) < 1e-9, $"seed {seed}: the circle is smaller, with the same centre");
            }
        });
        yield return ("exam-analytical-kite: the answers agree with the garden, measured another way", () =>
        {
            var seen = new HashSet<string>(); int inside = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-analytical-kite", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double Far((double x, double y) k, (double x, double y) l) => Math.Sqrt((k.x - l.x) * (k.x - l.x) + (k.y - l.y) * (k.y - l.y)); (double x, double y) At(string c) => NumbersIn(b.Q(c).Reply.Model); seen.Add(string.Join("", e.Problem));
                var B = NumbersIn(Notation.Split(e.Problem[0]).First(s => s.StartsWith("B("))); var D = NumbersIn(Notation.Split(e.Problem[0]).First(s => s.StartsWith("D("))); double bc = Expr.Read(Notation.Split(e.Problem[3])[1]).Value;
                var E = At("Where the diagonals of a kite cross"); Close(Far(B, E), Far(D, E), 1e-9, at + "E"); Close(Far(B, E) + Far(E, D), Far(B, D), 1e-9, at + "E is on BD");
                // Every point of the path AC is as far from B as from D.
                var line = Expr.Read(b.Q("Perpendicular bisector of a chord").Reply.Model.Split('=')[1]); double Y(double x) => line.At(_ => x); foreach (double x in new[] { -9, -1.5, 0, 4, 11 }) Close(Far((x, Y(x)), B), Far((x, Y(x)), D), 1e-9, at + "the path AC"); Close(Y(E.x), E.y, 1e-9, at + "E is on AC");
                var A = (x: NumbersList(Notation.Split(e.Problem[2]).First(s => s.StartsWith("A(")).Replace("p", "0"))[0], y: Expr.Read(b.Q("Centre of a circle from a chord").Reply.Model).Value); Close(Far(A, B), Far(A, D), 1e-9, at + "the water just reaches B and D");
                // C: walk along the path from E, away from A, until the distance to B is that of the problem.
                double ux = (E.x - A.x) / Far(A, E), uy = (E.y - A.y) / Far(A, E), low = 0, high = 40; for (int i = 0; i < 60; i++) { double half = (low + high) / 2; if (Far((E.x + ux * half, E.y + uy * half), B) < bc) low = half; else high = half; } var C = At("A point on a line at a given distance"); Close(C.x, E.x + ux * low, 1e-6, at + "C"); Close(C.y, E.y + uy * low, 1e-6, at + "C"); Is(Far(E, C) > Far(E, A), at + "not a rhombus");
                var steps = b.Q("A point on a line at a given distance").Working(); double other = 2 * E.x - C.x; var standard = Expr.Read(Notation.Split(steps[2])[1].Split('=')[0]); Close(standard.At(_ => C.x), 0, 1e-6, at + "the quadratic equation"); Close(standard.At(_ => other), 0, 1e-6, at + "the other root"); var put = Expr.Read(Notation.Split(steps[1])[3].Split('=')[0]); foreach (double x in new[] { 0.0, 3, -5 }) Close(put.At(_ => x), Math.Pow(Far((x, Y(x)), B), 2), 1e-6, at + "the substitution");
                // The area with the coordinates of the corners.
                var c = new[] { A, B, C, D }; double area = 0; for (int i = 0; i < 4; i++) { var v = c[(i + 1) % 4]; area += c[i].x * v.y - v.x * c[i].y; } Close(Expr.Read(b.Q("Area of a kite").Reply.Model).Value, Math.Abs(area) / 2, 1e-6, at + "the area");
                // In a parallelogram the diagonals AC and BS have the same midpoint.
                var S = At("The fourth corner of a parallelogram"); Close(S.x + B.x, A.x + C.x, 1e-9, at + "S"); Close(S.y + B.y, A.y + C.y, 1e-9, at + "S"); var tree = e.Scene.Props.First(p => p.Model.Name == "AnalyticalExamLemonTree"); var sprinkler = e.Scene.Props.First(p => p.Model.Name == "AnalyticalExamSprinkler"); Close(tree.At.X - sprinkler.At.X, S.x - A.x, 1e-9, at + "the tree"); Close(tree.At.Z - sprinkler.At.Z, S.y - A.y, 1e-9, at + "the tree");
                var q = b.Q("Inside or outside the larger circle"); double more = double.Parse(System.Text.RegularExpressions.Regex.Match(q.Ask, @"becomes (\d+) m longer").Groups[1].Value), reach = Far(A, B) + more; string Right(int i) => q.Gaps.All[i].Options[q.Gaps.All[i].Right]; double Last(string s) => Expr.Read(Notation.Split(s)[1].Split('~', '=').Last(t => t.Trim() != "")).Value; Close(Last(Right(0)), reach, 0.00501, at + "the new radius"); Close(Last(Right(1)), Far(A, S), 0.00501, at + "AS"); bool wet = Far(A, S) < reach; Is(Right(2).StartsWith(wet ? "inside" : "outside"), at + "the tree"); if (wet) inside++;
                foreach (var gap in q.Gaps.All) Is(gap.Options.Length >= 3 && gap.Options.Distinct().Count() == gap.Options.Length, at + "options of a gap"); foreach (var a in e.Questions) Is(a.Working().Length >= Math.Min(2, a.Marks) || a.Gaps != null, at + a.Concept);
                if (seed > 40) continue; q.Prove(); b.Wait(3); var jet = e.Scene.Props.First(p => p.Model.Name == "AnalyticalExamJet"); Close(jet["Jet"].Scale.X, reach, 1e-9, at + "the water reaches farther");
            }
            Is(seen.Count > 100, $"{seen.Count} different problems"); Is(inside > 60 && inside < 140, $"{inside} of 200 trees get water");
        });
        yield return ("exam-analytical-kite: marks that follow from an earlier mistake", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-analytical-kite", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; void Wrong(string c, string t) { var q = b.Q(c); q.Type(t); q.Type(t); Is(q.Missed, $"{at}{t} is wrong"); } void Full(string c, string t) { b.Q(c).Type(t); Is(b.Q(c).Got == b.Q(c).Marks, $"{at}{t} follows, but {b.Q(c).Feedback}"); } string N(double v) => $"({Exact.Num(v)})";
                var B = NumbersIn(Notation.Split(e.Problem[0]).First(s => s.StartsWith("B("))); var D = NumbersIn(Notation.Split(e.Problem[0]).First(s => s.StartsWith("D("))); double ax = NumbersList(Notation.Split(e.Problem[2]).First(s => s.StartsWith("A(")).Replace("p", "0"))[0], p = Expr.Read(b.Q("Centre of a circle from a chord").Reply.Model).Value; var C = NumbersIn(b.Q("A point on a line at a given distance").Reply.Model);
                // E one unit too high: the path and p are one unit too high too. Then S follows from the wrong p.
                double ex = (B.x + D.x) / 2, ey = (B.y + D.y) / 2 + 1; Wrong("Where the diagonals of a kite cross", $"({Exact.Num(ex)} ; {Exact.Num(ey)})"); Full("Perpendicular bisector of a chord", $"y = ({N(B.x - D.x)}/{N(D.y - B.y)})*(x - {N(ex)}) + {N(ey)}"); Full("Centre of a circle from a chord", Exact.Num(p + 1)); Full("The fourth corner of a parallelogram", $"({Exact.Num(ax + C.x - B.x)} ; {Exact.Num(p + 1 + C.y - B.y)})");
                // A wrong C: the area and S use it.
                b = new Bench("exam-analytical-kite", seed); double cx = C.x + 1; Wrong("A point on a line at a given distance", $"({Exact.Num(cx)} ; {Exact.Num(C.y)})"); double ac = Math.Sqrt((ax - cx) * (ax - cx) + (p - C.y) * (p - C.y)), bd = Math.Sqrt((B.x - D.x) * (B.x - D.x) + (B.y - D.y) * (B.y - D.y)); Full("Area of a kite", Exact.Num(ac * bd / 2, 2)); Full("The fourth corner of a parallelogram", $"({Exact.Num(ax + cx - B.x)} ; {Exact.Num(p + C.y - B.y)})");
            }
        });
        yield return ("exam-analytical-tangent-length: the answers agree with the picture, measured another way", () =>
        {
            var seen = new HashSet<string>(); int left = 0, away = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-analytical-tangent-length", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double V(string c) => Expr.Read(b.Q(c).Reply.Model).Value; double Far((double x, double y) u, (double x, double y) v) => Math.Sqrt((u.x - v.x) * (u.x - v.x) + (u.y - v.y) * (u.y - v.y));
                var given = Notation.Split(e.Problem[0]).First(s => s.Contains("^2")).Split('='); var left1 = Expr.Read(given[0]); double r2 = Expr.Read(given[1]).Value, r = Math.Sqrt(r2); double Circle(double x, double y) => left1.At(n => n == "x" ? x : y) - r2; seen.Add(string.Join("", e.Problem));
                var M = NumbersIn(b.Q("Centre from the equation").Reply.Model); Close(Circle(M.x, M.y), -r2, 1e-9, at + "M"); foreach (var (x, y) in new[] { (1.0, 0.0), (0, 1), (-1, 0), (0, -1) }) Close(Circle(M.x + r * x, M.y + r * y), 0, 1e-9, at + "the circle");
                var S = NumbersIn(Notation.Split(e.Problem[1]).First(s => s.StartsWith("S("))); Close(Circle(S.x, S.y), 0, 1e-9, at + "S is on the bale");
                // Both lines have one point in common with the circle, and all their other points are outside it.
                double g = Expr.Read(b.Q("Equation of a horizontal tangent").Reply.Model.Split('=')[1]).Value; var ray = Expr.Read(b.Q("Equation of a sloping tangent").Reply.Model.Split('=')[1]); double Y(double x) => ray.At(_ => x); Close(Y(S.x), S.y, 1e-9, at + "the ray at S"); Is(g < M.y, at + "the ground is below M");
                foreach (double d in new[] { -7, -1, -0.01, 0.01, 1, 7 }) { Is(Circle(S.x + d, Y(S.x + d)) > 0, at + "the ray stays outside"); Is(Circle(M.x + d, g) > 0, at + "the ground stays outside"); }
                // P: search along the ray for the height of the ground.
                double low = -200, high = 200; for (int i = 0; i < 80; i++) { double half = (low + high) / 2; if (Y(half) > g == Y(low) > g) low = half; else high = half; } (double x, double y) P = (low, g), R = (M.x, g); if (P.x < M.x) left++;
                Close(V("Perimeter of a kite with two tangents"), Far(P, S) + Far(S, M) + Far(M, R) + Far(R, P), 1e-6, at + "the perimeter");
                double ns = Expr.Read(Notation.Split(e.Problem[2]).First(s => s.StartsWith("NS")).Split('=')[1]).Value; (double x, double y) N = (S.x + (S.x - M.x) * ns / r, S.y + (S.y - M.y) * ns / r); double Area(params (double x, double y)[] c) { double t = 0; for (int i = 0; i < c.Length; i++) { var v = c[(i + 1) % c.Length]; t += c[i].x * v.y - v.x * c[i].y; } return Math.Abs(t) / 2; }
                Close(V("Ratio of two areas"), Area(N, P, S) / Area(P, S, M, R), 1e-6, at + "the ratio, with the coordinates of the corners");
                double ps = Far(P, S), pr = Far(P, R), sr = Far(S, R); Close(V("Angle between two tangents"), Math.Acos((ps * ps + pr * pr - sr * sr) / (2 * ps * pr)) * 180 / Math.PI, 0.00501, at + "the angle with the cosine rule");
                var q = b.Q("Distance from a circle to an axis"); double by = double.Parse(System.Text.RegularExpressions.Regex.Match(q.Ask, @"bale (\d+) units").Groups[1].Value) * (q.Ask.Contains("to the right") ? 1 : -1), best = 1e9; for (int i = 0; i < 360; i++) best = Math.Min(best, Math.Abs(M.x + by + r * Math.Cos(i * Math.PI / 180))); Close(V("Distance from a circle to an axis"), best, 1e-6, at + "the shortest way to the y-axis"); if (by > 0) away++;
                // The bale of the scene stands on the ground, and rolls as far as its edge turns.
                var bale = e.Scene.Props.First(p => p.Model.Name == "AnalyticalExamBale"); Close(bale.At.Y, bale.Scale, 1e-9, at + "the bale stands on the ground"); if (seed > 30) continue; double start = bale.At.X; q.Prove(); b.Wait(3); Close(bale.At.X - start, by / r * bale.Scale, 1e-9, at + "the bale rolls"); Close(-bale.Turn.Z * Math.PI / 180 * bale.Scale, bale.At.X - start, 1e-9, at + "the bale turns without slipping");
            }
            Is(seen.Count > 150, $"{seen.Count} different problems"); Is(left > 50 && left < 150, $"{left} of 200 shadows to the left"); Is(away > 50 && away < 150, $"{away} of 200 roll to the right");
        });
        yield return ("exam-analytical-tangent-length: marks that follow from an earlier mistake", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("exam-analytical-tangent-length", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; void Wrong(string c, string t) { var q = b.Q(c); q.Type(t); q.Type(t); Is(q.Missed, $"{at}{t} is wrong"); } void Full(string c, string t) { b.Q(c).Type(t); Is(b.Q(c).Got == b.Q(c).Marks, $"{at}{t} follows, but {b.Q(c).Feedback}"); }
                var M = NumbersIn(b.Q("Centre from the equation").Reply.Model); double r = Math.Sqrt(Expr.Read(Notation.Split(e.Problem[0]).First(s => s.Contains("^2")).Split('=')[1]).Value), g = M.y - r;
                Wrong("Centre from the equation", Exact.Point((long)-M.x, (long)-M.y)); Full("Equation of a horizontal tangent", $"y = {Exact.Num(-M.y - r)}");
                b = new Bench("exam-analytical-tangent-length", seed); Wrong("Equation of a sloping tangent", "y = 2x + 100"); Full("Perimeter of a kite with two tangents", Exact.Num(2 * Math.Abs((g - 100) / 2 - M.x) + 2 * r)); Full("Angle between two tangents", "63,43");
            }
        });
        yield return ("exam-analytical-inclination: the answers agree with the picture, measured another way", () =>
        {
            var seen = new HashSet<string>(); int low = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-analytical-inclination", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}: "; double V(string c) => Expr.Read(b.Q(c).Reply.Model).Value; double Far((double x, double y) u, (double x, double y) v) => Math.Sqrt((u.x - v.x) * (u.x - v.x) + (u.y - v.y) * (u.y - v.y)); seen.Add(string.Join("", e.Problem));
                double Turn((double x, double y) o, (double x, double y) u, (double x, double y) v) => Math.Acos(((u.x - o.x) * (v.x - o.x) + (u.y - o.y) * (v.y - o.y)) / Far(o, u) / Far(o, v)) * 180 / Math.PI;
                string All(int i, string start) => Notation.Split(e.Problem[i]).First(s => s.StartsWith(start)); var C = NumbersIn(All(1, "C(")); double given = NumbersList(Notation.Split(e.Problem[1]).Last(s => s.EndsWith("°")))[0], f = NumbersList(System.Text.RegularExpressions.Regex.Match(e.Problem[2], @"produced, \d+").Value)[0];
                (double x, double y) A = (V("An unknown coordinate from a gradient"), V("A midpoint on the x-axis")), B = ((A.x + C.x) / 2, (A.y + C.y) / 2); Close(B.y, 0, 1e-9, at + "B is on the ground"); Close(Turn(B, C, (B.x + 1, 0)), given, 0.00501, at + "the inclination in the problem"); Close(V("Gradient from an inclination"), Math.Tan(given * Math.PI / 180), 0.0051, at + "the gradient");
                // The line of the hole goes through A, and E is where it reaches the ground.
                var line = Expr.Read(All(2, "y =").Split('=')[1]); double k = V("An unknown gradient from a point"); double Y(double x) => line.At(n => n == "x" ? x : k); Close(Y(A.x), A.y, 1e-9, at + "A is on the line"); double l = -60, h = A.x; for (int i = 0; i < 70; i++) { double half = (l + h) / 2; if (Y(half) > 0) l = half; else h = half; } (double x, double y) E = (l, 0), F = (E.x + (E.x - A.x) * f / -A.y, f); Close(Y(F.x), f, 1e-6, at + "F is on the line"); Is(E.x < B.x - 2, at + "E is to the left of B");
                Close(V("An obtuse inclination"), Turn(E, F, (E.x + 1, 0)), 0.0501, at + "alpha"); Close(V("Angle between two lines at an x-intercept"), Turn(A, E, C), 0.0501, at + "the alternate angle at A"); Close(V("Angle between two lines at an x-intercept"), Turn(E, A, (E.x + A.x - C.x, A.y - C.y)), 0.0501, at + "the angle at E");
                // R: walk to the right from A at the height of R until the ratio of the squares is right.
                var q = b.Q("An unknown coordinate from squared lengths"); var n = System.Text.RegularExpressions.Regex.Match(q.Ask, @"`(\d*)AR\^2 = (\d*)AC\^2`"); Is(n.Success, at + q.Ask); double N(int i) => n.Groups[i].Value == "" ? 1 : double.Parse(n.Groups[i].Value); double s = NumbersList(All(3, "R(").Replace("d", "0"))[1]; l = A.x; h = A.x + 60; for (int i = 0; i < 70; i++) { double half = (l + h) / 2; if (N(1) * Math.Pow(Far((half, s), A), 2) < N(2) * Math.Pow(Far(A, C), 2)) l = half; else h = half; } Close(V("An unknown coordinate from squared lengths"), l, 1e-6, at + "d");
                double Area(params (double x, double y)[] c) { double t = 0; for (int i = 0; i < c.Length; i++) { var v = c[(i + 1) % c.Length]; t += c[i].x * v.y - v.x * c[i].y; } return Math.Abs(t) / 2; } Close(V("Ratio of areas with a shared angle"), Area(A, B, E) / Area(A, C, F), 1e-6, at + "the ratio, with the coordinates of the corners");
                // The scene: the drill stands at E, the wheel at C and the chamber at R.
                Prop Of(string name) => e.Scene.Props.First(p => p.Model.Name == "AnalyticalExam" + name); var gear = Of("Headgear"); Close(Of("Drill").At.X - gear.At.X, E.x - C.x, 1e-6, at + "the drill"); Close(Of("Refuge").At.X - gear.At.X, l - C.x, 1e-6, at + "the chamber"); if (l < C.x) low++;
                if (seed > 40) continue; b.Set("pull", 50); b.Wait(0.1); Close(Of("Skip").At.X - gear.At.X, B.x - C.x, 1e-6, at + "halfway up the track the skip is at B"); Close(Of("Skip").At.Y, 0, 1e-6, at + "halfway up the track the skip is on the ground"); double first = Of("Drill")["Mast"].Turn.Z; b.Pick("drill", "Parallel to the track"); b.Wait(3); Close(first - Of("Drill")["Mast"].Turn.Z, V("Angle between two lines at an x-intercept"), 0.0501, at + "the drill turns through this angle");
            }
            Is(seen.Count > 150, $"{seen.Count} different problems"); Is(low > 20 && low < 180, $"{low} of 200 chambers under the track");
        });
        yield return ("exam-analytical-inclination: marks that follow from an earlier mistake", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                Bench b = null; string at = $"seed {seed}: "; void Open() => b = new Bench("exam-analytical-inclination", seed); void Wrong(string c, string t) { var q = b.Q(c); q.Type(t); q.Type(t); Is(q.Missed, $"{at}{t} is wrong"); } void Full(string c, string t) { b.Q(c).Type(t); Is(b.Q(c).Got == b.Q(c).Marks, $"{at}{t} follows for {c}, but {b.Q(c).Feedback}"); }
                Open(); var e = (ExamProblem)b.E; double t0 = Expr.Read(b.Q("A midpoint on the x-axis").Reply.Model).Value, p = Expr.Read(b.Q("An unknown coordinate from a gradient").Reply.Model).Value; double given = NumbersList(Notation.Split(e.Problem[1]).Last(s => s.EndsWith("°")))[0]; string line = Notation.Split(e.Problem[2]).First(s => s.StartsWith("y =")).Split('=')[1]; double q0 = Expr.Read(line).At(_ => 0); var C = NumbersIn(Notation.Split(e.Problem[1]).First(s => s.StartsWith("C(")));
                // A wrong gradient gives another p, and that gives another k.
                Wrong("Gradient from an inclination", "1"); double mine = C.x - (C.y - t0); if (mine != p && mine != 0) { b.Q("An unknown coordinate from a gradient").Type(Exact.Num(mine)); Is(b.Q("An unknown coordinate from a gradient").Got == 2, at + "p follows"); Full("An unknown gradient from a point", Exact.Num((t0 - q0) / mine, 2)); }
                // A wrong k gives another alpha, and that gives another angle between the holes.
                Open(); Wrong("An unknown gradient from a point", "-7"); Full("An obtuse inclination", "98,1"); Full("Angle between two lines at an x-intercept", Exact.Fixed(Math.Abs(98.1 - given), 1));
                // A wrong t: the ratio of the areas uses it.
                Open(); Wrong("A midpoint on the x-axis", "-20"); double f = NumbersList(System.Text.RegularExpressions.Regex.Match(e.Problem[2], @"produced, \d+").Value)[0]; Full("Ratio of areas with a shared angle", new Fraction(20, 2 * (20 + (long)f)).ToString());
            }
        });
    }

    /// <summary>The numbers in an answer such as k = 2 - sqrt(5) or k = 2 + sqrt(5).</summary>
    static double[] Roots(string text) => text.Split(new[] { " or " }, StringSplitOptions.None).Select(s => Expr.Read(s.Split('=')[1]).Value).ToArray();

    /// <summary>A point in a text whose coordinates may be fractions.</summary>
    static (double x, double y) Places(string text) { var part = text.Trim('(', ')', ' ').Split(';'); return (Expr.Read(part[0]).Value, Expr.Read(part[1]).Value); }
}
