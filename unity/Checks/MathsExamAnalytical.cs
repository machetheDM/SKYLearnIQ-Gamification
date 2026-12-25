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
    }
}
