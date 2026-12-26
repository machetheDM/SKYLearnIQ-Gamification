// Tests of the Mathematics exam problems of the topic Statistics. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsExamStatistics()
    {
        yield return ("exam-statistics-regression: the answers are right by another method", () =>
        {
            string D(double v, int n) => v.ToString("F" + n, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-statistics-regression", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; var data = e.Problem[2].Split('(').Skip(2).Select(q => NumbersIn(q.Split(')')[0])).ToList(); Is(data.Count == 8 && data.Select(q => q.x).Distinct().Count() == 8, at + ": eight candles");
                var (a, g, r) = StatisticsNormal(data); double lo = data.Min(q => q.x), hi = data.Max(q => q.x); bool Good(string c, string typed) => b.Q(c).Reply.Judge(typed).Is == Judged.Right; double Two(double v) => (double)Math.Round((decimal)v, 2, MidpointRounding.AwayFromZero); Is(g < 0, "down");
                // The scene: each candle is as high as its point, on the scale of the axis.
                var plane = b.E.Scene.Planes[0]; var wax = b.E.Scene.Props.Where(p => p.Visible).Select(p => (Math.Round(plane.Of(p.At).x, 6), Math.Round(plane.Of(p.At + new V3(0, p["Wax"].Scale.Y, 0)).y, 6))).OrderBy(q => q.Item1).ToList(); Is(wax.SequenceEqual(data.OrderBy(q => q.x)), at + ": the candles are not the data");
                Is(Good("Equation of the least squares line", $"y = {D(Two(a), 2)} - {D(-Two(g), 2)}x") && Good("Equation of the least squares line", $"y = {D(g, 4)}x + {D(a, 4)}") && !Good("Equation of the least squares line", $"y = {D(a, 2)} + {D(-g, 2)}x"), at + ": the line"); Close(Expr.Read(b.Q("Correlation coefficient").Reply.Model).Value, r, 0.005 + 1e-9, at + ": r"); Is(r < -0.945, "very strong");
                double t = NumbersList(b.Q("Predict with the line").Ask)[0], p6 = NumbersList(b.Q("Percentage of the height that is left").Ask)[0]; Is(t > lo && t < hi && p6 > lo && p6 < hi && data.All(q => q.x != t && q.x != p6), at + ": interpolation");
                foreach (var (u, v) in new[] { (a, g), (Two(a), Two(g)) }) { Is(Good("Predict with the line", D(u + v * t, 2)) && Good("Predict with the line", D(u + v * t, 0)), at + ": prediction"); Is(Good("Percentage of the height that is left", D(100 + 100 * v * p6 / u, 1)), at + ": percentage"); }
                // The strange height, and the line of the corrected heights, from the eight corrected points.
                var far = NumbersList(b.Q("Outside the data").Ask.Replace('−', '-')); Is(far[0] > hi + 2, "far outside"); Close(far[1], a + g * far[0], 0.65, at + ": the strange height"); Is(far[1] < -5, at + ": under the table");
                double k = NumbersList(b.Q("Every value changes by the same amount").Ask)[1]; var (a2, g2, r2) = StatisticsNormal(data.Select(q => (q.x, q.y - k))); Is(Good("Every value changes by the same amount", $"y = {D(a2, 2)} - {D(-g2, 2)}x"), at + ": corrected"); Close(r2, r, 1e-9, "r stays");
                foreach (var q in b.E.Questions.Where(q => q.Reply != null)) foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is != Judged.Right, $"{at}: the slip {s.Code} is marked right");
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 16, at + ": 100%"); b.Set("hours", t).Wait(0.1); Close(NumbersList(b.Read("Height on the line"))[0], a + g * t, 0.11, at + ": the reading"); var red = b.E.Scene.Props.Single(p => p.Visible && p["Flame"].Visible); Close(plane.Of(red.At + new V3(0, red["Wax"].Scale.Y, 0)).y, a + g * t, 0.11, at + ": the red candle");
            }
        });
        yield return ("exam-statistics-regression: the line can be dragged, and a wrong equation is followed through", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-statistics-regression", seed); var s = b.E.Scene; b.Wait(0.1); var plane = s.Planes[0]; var data = ((ExamProblem)b.E).Problem[2].Split('(').Skip(2).Select(q => NumbersIn(q.Split(')')[0])).ToList(); var (a, g, _) = StatisticsNormal(data);
                void Drag(string grip, double x, double y) { var eye = s.Handles.First(h => h.Id == grip).At + new V3(0, 0, -30); s.Drag(grip, eye, plane.At(x, y, 8) - eye); }
                var q = b.Q("Draw the least squares line"); Drag("gripL", 0, a + 25); Drag("gripR", 9, a + 9 * g + 25); q.CheckDrawing(); Is(!q.Closed, "a line that is too high"); Drag("gripL", 0, a); Drag("gripR", 9, a + 9 * g); q.CheckDrawing(); Is(q.Closed && q.Got > 0, $"seed {seed}: {q.Feedback}");
                b = new Bench("exam-statistics-regression", seed); q = b.Q("Equation of the least squares line"); q.Type("y = 200 - 10x"); q.Type("y = 200 - 10x"); Is(q.Closed && q.Got == 0, "a wrong line"); b.Set("left", 200).Set("right", 110); q = b.Q("Draw the least squares line"); q.CheckDrawing(); Is(q.Got == 2, "its own drawing");
                q = b.Q("Predict with the line"); q.Type(Exact.Num(200 - 10 * NumbersList(q.Ask)[0], 2)); Is(q.Got == 2, "its prediction"); q = b.Q("Percentage of the height that is left"); q.Type(Exact.Num(100 - 5 * NumbersList(q.Ask)[0], 1)); Is(q.Got == 3, "its percentage"); q = b.Q("Every value changes by the same amount"); q.Type($"y = {200 - NumbersList(q.Ask)[1]} - 10x"); Is(q.Got == 2, "its corrected line");
            }
        });
    }
}
