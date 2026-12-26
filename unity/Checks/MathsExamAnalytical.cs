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
    }
}
