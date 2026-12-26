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
        yield return ("exam-statistics-ogive: the answers are right when the trays are counted", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-statistics-ogive", seed); string at = $"seed {seed}"; Question Q(string c) => b.Q(c); bool Good(string c, string typed) => Q(c).Reply.Judge(typed).Is == Judged.Right; string N(double v) => Quest.Text.Num(v, 2); b.Wait(0.05); var plane = b.E.Scene.Planes[0];
                // The points of the curve, and the height of every stack, from the scene.
                var dots = b.E.Scene.Shapes.Where(q => q.Visible && q.Colour == "BE123C" && q.At.Length > 0.01).Select(q => plane.Of(q.At)).Select(q => (x: Math.Round(q.x, 4), y: Math.Round(q.y, 4))).OrderBy(q => q.x).ToList(); Is(dots.Count == 7 && dots[0].y == 0, at + ": seven points");
                int Boxes(string colour) => b.E.Scene.Shapes.Where(q => q.Visible && q.Colour == colour).Sum(q => q.Triangles.Length / 36); Is(Boxes("C8B48A") * 5 == dots.Sum(q => q.y), $"{at}: {Boxes("C8B48A")} trays for {dots.Sum(q => q.y)}");
                var f = dots.Skip(1).Zip(dots, (u, v) => (int)(u.y - v.y)).ToArray(); var all = f.SelectMany((n, i) => Enumerable.Repeat(180.0 + 40 * i, n)).ToList(); Is(all.Count == 80 && Good("Total from an ogive", $"{all.Count}"), at + ": total");
                var gaps = Q("Frequencies from an ogive").Gaps; for (int i = 0; i < 4; i++) Is(gaps.All[i].Options[gaps.All[i].Right] == $"{f[i + 1]}" && gaps.All[i].Options.Distinct().Count() == 4, at + ": the table"); Is(gaps.Rows[0].EndsWith($"| {f[0]}") && gaps.Rows[5].EndsWith($"| {f[5]}"), at + ": the rows that are given");
                var modal = NumberLine.Read(Q("Modal class").Reply.Model); foreach (var g in all.GroupBy(v => v)) Is(modal.Has(g.Key) == (g.Count() == f.Max()), at + ": modal class");
                // Somebody who draws straight lines between the points gets full marks too.
                double Mass(double n) { int i = 1; while (dots[i].y < n) i++; return dots[i - 1].x + 40 * (n - dots[i - 1].y) / (dots[i].y - dots[i - 1].y); } double Under(double x) { int i = 1; while (dots[i].x < x) i++; return dots[i - 1].y + (dots[i].y - dots[i - 1].y) * (x - dots[i - 1].x) / 40; }
                Is(Good("Median from an ogive", N(Mass(40))), $"{at}: median {Mass(40)} and {Q("Median from an ogive").Reply.Model}"); Is(Good("Interquartile range from an ogive", N(Mass(60) - Mass(20))), at + ": IQR"); var limits = NumbersList(Q("Percentage between two values").Ask); Is(Good("Percentage between two values", N((Under(limits[1]) - Under(limits[0])) / 0.8)), $"{at}: {(Under(limits[1]) - Under(limits[0])) / 0.8} % and {Q("Percentage between two values").Reply.Model}");
                double mean = all.Average(), third = all.Sum(v => Math.Pow(v - mean, 3)); Is(Math.Abs(mean - Mass(40)) > 1 && mean > Mass(40) == third > 0, at + ": skewness is not clear"); var skew = Q("Skewness from an ogive"); Is(skew.Options[skew.Right].StartsWith(third > 0 ? "Skewed to the right" : "Skewed to the left"), at + ": skewness");
                // Add the avocados one by one until the mean is right.
                var k = Q("Unknown frequency from an estimated mean"); var said = Notation.Split(k.Ask).SelectMany(t => NumbersList(t)).ToList(); double x0 = said[0], x1 = said[1], goal = said[2]; Is(x1 == x0 + 40, at + ": the class"); var more = all.ToList(); int add = 0; while (Math.Abs(more.Average() - goal) > 1e-7 && add < 200) { more.Add(x0 + 20); add++; } Is(Good(k.Concept, $"{add}"), $"{at}: k is {add}, not {k.Reply.Model}");
                foreach (var q in b.E.Questions.Where(q => q.Reply != null)) foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is != Judged.Right, $"{at}: the slip {s.Code} is marked right");
                b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Total == 18, at + ": 100%"); Q("Frequencies from an ogive").Prove(); b.Wait(0.05); Is(Boxes("65A30D") == 16, at + ": the green trays are the 80 avocados"); Q("Modal class").Prove(); b.Wait(0.05); Is(Boxes("65A30D") + Boxes("4D7C0F") == 16 && Boxes("4D7C0F") * 5 == f.Max() && Boxes("C8B48A") == 0, at + ": the stacks of the classes alone");
            }
        });
        yield return ("exam-statistics-ogive: the lines of the ruler can be dragged, and meet on the curve", () =>
        {
            var b = new Bench("exam-statistics-ogive", 5); b.Wait(0.05); var s = b.E.Scene; var plane = s.Planes[0]; double Value(string id) => b.E.Controls.OfType<LabSlider>().First(c => c.Id == id).Value; var eye = plane.At(200, 40) + new V3(0, 0, -30); s.Drag("gripCount", eye, plane.At(120, 40, 8) - eye); Is(Value("count") == 40, "orange"); b.Set("mass", 200); b.Q("Percentage between two values").Show(); b.Wait(0.05); s.Drag("gripMass", eye, plane.At(300, 0, 8) - eye); Is(Value("mass") == 300, "blue");
            // The orange line comes down at the mass from which the blue line reaches the same number, and that is the median and the quartiles.
            b.AnswerAll(); b.Q("Total from an ogive").Show(); double Edge(string colour, int axis) { b.Wait(0.05); return s.Shapes.Where(q => q.Visible && q.Colour == colour && q.At.Length < 0.01 && q.Points.Length > 0).SelectMany(q => q.Points.Where((_, i) => i % 3 == axis)).Max(); }
            var said = NumbersList(b.Read("Quartiles")).Prepend(NumbersList(b.Read("Median"))[0]).ToArray(); foreach (var (n, g) in new[] { (40, said[0]), (20, said[1]), (60, said[2]) }) { b.Q("Median from an ogive").Show(); b.Set("count", n); double x = plane.Of(new V3(Edge("B45309", 0), 0, 0)).x; Close(x, g, 1.5, $"the orange line from {n}"); b.Q("Percentage between two values").Show(); b.Set("mass", x); double y = plane.Of(new V3(0, Edge("1D4ED8", 1), 0)).y; Close(y, n, 1.8, "the blue line"); }
        });
    }
}
