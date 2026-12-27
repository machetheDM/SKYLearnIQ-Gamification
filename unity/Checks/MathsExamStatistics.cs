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
        yield return ("exam-statistics-box-plots: the answers are right when the flags are counted", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-statistics-box-plots", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; bool Good(string c, double v) => b.Q(c).Reply.Judge(Quest.Text.Num(v, 3)).Is == Judged.Right; b.Wait(0.05); var plane = e.Scene.Planes[0];
                var list = NumbersList(e.Problem[1].Split(':')[1]); var flags = e.Scene.Props.Where(p => p.Model.Name == "StatisticsExamFlag" && p.Visible).Select(p => Math.Round(plane.Of(p.At).x, 4)).OrderBy(v => v).ToList(); Is(list.Count == 14 && flags.SequenceEqual(list.OrderBy(v => v)), at + ": the flags are the jumps");
                // A quartile found by counting: the middle of the values with equally many smaller and larger ones on its side of the median.
                double Centre(List<double> x) { double lo = x.Where(v => x.Count(w => w < v) <= x.Count / 2.0 && x.Count(w => w <= v) >= x.Count / 2.0).Min(), hi = x.Where(v => x.Count(w => w < v) <= x.Count / 2.0 && x.Count(w => w <= v) >= x.Count / 2.0).Max(); return (lo + hi) / 2; }
                double m = Centre(list.ToList()), q1 = Centre(list.Where(v => v < m).ToList()), q3 = Centre(list.Where(v => v > m).ToList()); Is(list.Count(v => v < m) == 7, at + ": seven on each side"); Is(Good("Median of an even number of values", m) && Good("Interquartile range", q3 - q1), at + ": median and IQR");
                double limit = q1 - (q3 - q1) - (q3 - q1) / 2; Is(Good("Limit for a small outlier", limit), at + ": limit"); Is(list.Count(v => v < limit) == 1 && list.All(v => v <= q3 + 1.5 * (q3 - q1)), at + ": one outlier"); Is(NumbersList(b.Q("Limit for a small outlier").Ask).Contains(list.Min()), "it is named");
                // 12B from the numbers at its diagram. 32 made-up learners fit it: 8 in each part, and nobody at a quartile.
                double[] Purple(string ink) => e.Scene.Signs.Where(s => s.Visible && s.Colour == ink && NumbersList(s.Text).Count == 1 && !s.Text.StartsWith("12")).OrderBy(s => s.At.X).Select(s => NumbersList(s.Text)[0]).ToArray();
                var five = Purple("6D28D9"); Is(five.Length == 5 && five.SequenceEqual(five.OrderBy(v => v)), at + ": five numbers"); var them = Enumerable.Range(0, 4).SelectMany(k => Enumerable.Range(1, 8).Select(j => five[k] + (five[k + 1] - five[k]) * j / 9.0)).ToList();
                foreach (var s in e.Scene.Signs.Where(s => s.Visible && s.Colour == "6D28D9" && !s.Text.StartsWith("12"))) Close(plane.Of(s.At).x, NumbersList(s.Text)[0], 0.01, at + ": the numbers stand at their places");
                var far = b.Q("Numbers of values from a quartile"); double line = NumbersList(far.Ask.Replace("12B", ""))[0]; Is(!list.Contains(line), "nobody at the line"); Is(Good(far.Concept, list.Concat(them).Count(v => v > line)), at + ": team");
                double right = five[4] - five[2], left = five[2] - five[0]; var skew = b.Q("Skewness from a box and whisker diagram"); Is(Math.Abs(right - left) >= 40 && (five[3] - five[2] > five[2] - five[1]) == right > left, at + ": clearly skewed"); Is(skew.Options[skew.Right].StartsWith(right > left ? "Skewed to the right: the box" : "Skewed to the left: the box"), at + ": skewness");
                // Each statement again, from the two sets of data.
                var said = b.Q("Compare two box and whisker diagrams"); for (int i = 0; i < 5; i++)
                {
                    string o = said.Options[i]; bool so = o.StartsWith("The median") ? (five[2] > m) == o.StartsWith("The median jump of 12B") && NumbersList(o).Contains(Math.Abs(five[2] - m)) : o.StartsWith("The middle") ? q3 - q1 < five[3] - five[1] : o.StartsWith("The range") ? list.Max() - list.Min() > five[4] - five[0] : false;
                    if (o.StartsWith("In 12B")) { var n = NumbersList(o).Where(v => v > 100).ToList(); Is(them.Count(v => v > n[0] && v < n[1]) == them.Count(v => v > n[2] && v < n[3]) && n[1] - n[0] > n[3] - n[2], at + ": the wrong statement is wrong"); }
                    Is(so == said.Rights.Contains(i), $"{at}: {o}");
                }
                // The unknown: try every whole x.
                var c = b.Q("A diagram with an unknown"); var parts = c.Ask.Split('`').Where((_, i) => i % 2 == 1).Take(5).Select(Expr.Read).ToList(); double iqr = NumbersList(c.Ask.Split(new[] { "range is" }, StringSplitOptions.None)[1])[0]; var fits = Enumerable.Range(1, 400).Where(x => Math.Abs(parts[3].At(_ => x) - parts[1].At(_ => x) - iqr) < 1e-9).ToList(); Is(fits.Count == 1, at + ": one x");
                var values = parts.Select(p => p.At(_ => fits[0])).ToArray(); Is(values.SequenceEqual(values.OrderBy(v => v)) && values[0] > 150 && values[4] < 470 && values.All(v => v == Math.Round(v)), at + ": sensible"); Is(Good(c.Concept, values[2]), at + ": median of 12C");
                foreach (var q in e.Questions.Where(q => q.Reply != null)) foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is != Judged.Right, $"{at}: the slip {s.Code} is marked right");
                b.AnswerAll(); Is(e.Percent == 100 && e.Total == 19, at + ": 100%"); c.Prove(); b.Wait(0.05); Is(Purple("0F766E").SequenceEqual(values), at + ": 12C to scale"); far.Prove(); b.Wait(0.05); Is(e.Scene.Props.Count(p => p.Model.Name == "StatisticsExamFlag" && p["Cloth"].Colour == "16A34A") == list.Count(v => v > line), at + ": green flags"); Is(Purple("C2410C").SequenceEqual(new[] { list.Min(), q1, m, q3, list.Max() }), at + ": the diagram of 12A");
            }
        });
        yield return ("exam-statistics-box-plots: the diagram can be dragged, and a wrong range is followed through", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-statistics-box-plots", seed); var s = b.E.Scene; b.Wait(0.1); var plane = s.Planes[0]; var x = NumbersList(((ExamProblem)b.E).Problem[1].Split(':')[1]).OrderBy(v => v).ToList(); double[] five = { x[0], x[3], (x[6] + x[7]) / 2, x[10], x[13] }; string at = $"seed {seed}";
                void Drag(int k, double to) { b.Wait(0.05); var eye = s.Handles.First(h => h.Id == "grip" + k).At + new V3(0, 20, -15); s.Drag("grip" + k, eye, plane.At(to, 2, 8) - eye); }
                var q = b.Q("Draw a box and whisker diagram"); q.CheckDrawing(); Is(!q.Closed, "not right at first"); foreach (int k in new[] { 4, 3, 2, 1, 0 }) Drag(k, five[k]); q.CheckDrawing(); Is(q.Closed && q.Got == 1, $"{at}: {q.Feedback}");
                // Any order of dragging ends in the same diagram when a learner sets each number again.
                b = new Bench("exam-statistics-box-plots", seed); s = b.E.Scene; plane = s.Planes[0]; q = b.Q("Draw a box and whisker diagram"); for (int turn = 0; turn < 2; turn++) foreach (int k in new[] { 2, 0, 4, 1, 3 }) Drag(k, five[k]); q.CheckDrawing(); Is(q.Got == 2, $"{at}: full marks");
                b = new Bench("exam-statistics-box-plots", seed); q = b.Q("Interquartile range"); q.Type("44"); q.Type("44"); Is(q.Closed && q.Got == 0, "a wrong range"); q = b.Q("Limit for a small outlier"); q.Type(Quest.Text.Num(five[1] - 66, 2)); Is(q.Got == 2, at + ": its limit");
            }
        });
        yield return ("exam-statistics-deviation: the answers are right by another method", () =>
        {
            var kinds = new HashSet<bool>(); for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-statistics-deviation", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; bool Good(string c, double v, int places = 4) => b.Q(c).Reply.Judge(Quest.Text.Num(v, places)).Is == Judged.Right; b.Wait(0.05); var plane = e.Scene.Planes[0];
                var x = NumbersList(e.Problem[1].Split(':')[1]).ToList(); Is(x.Count == 12, at + ": twelve plants");
                // The top of each plant in the scene, from its stem and from its highest leaves.
                List<double> Tops() { b.Wait(0.05); return e.Scene.Props.Where(p => p.Visible && p["Stem"].Visible).OrderBy(p => p.At.X).Select(p => { Close(p["Stem"].Scale.Y + 0.1, p["Leaves0"].Move.Y, 1e-9, "stem and leaves"); return Math.Round(plane.Of(p.At + p["Leaves0"].Move).y, 6); }).ToList(); } Is(Tops().SequenceEqual(x), at + ": the plants are the list");
                // Sigma from the differences of all pairs. It does not need the mean.
                double Spread(List<double> d) { double pairs = 0; for (int i = 0; i < d.Count; i++) for (int j = 0; j < i; j++) pairs += (d[i] - d[j]) * (d[i] - d[j]); return Math.Sqrt(pairs) / d.Count; }
                double m = Enumerable.Range(0, 101).Select(i => i / 2.0).OrderBy(c => Math.Abs(x.Sum(v => v - c))).First(), sd = Spread(x); Close(x.Sum(v => v - m), 0, 1e-9, "balance"); Is(Good("Mean of a list", m) && Good("Standard deviation of a list", sd, 2), at + ": mean and sigma");
                // A learner who works with the rounded sigma finds the same numbers.
                foreach (double s in new[] { sd, Math.Round(sd, 2), Math.Round(sd, 1) }) { Is(Good("Within one standard deviation", x.Count(v => v > m - s && v < m + s)), at + ": within one"); Is(Good("Percentage within two standard deviations", x.Count(v => v > m - 2 * s && v < m + 2 * s) / 0.12, 1), at + ": within two"); }
                double g = NumbersList(b.Q("Variance when every value is multiplied").Ask)[0]; var taller = x.Select(v => v + v * g / 100).ToList(); foreach (double s in new[] { Spread(taller), Math.Round(sd, 2) * (1 + g / 100), Math.Round(Math.Round(sd, 2) * (1 + g / 100), 2) }) Is(Good("Variance when every value is multiplied", s * s, 1), at + ": the new variance");
                var k = b.Q("Unknown percentage from a new mean"); var said = NumbersList(k.Ask.Replace("`k`", "")); double limit = said[0], p = said[1], goal = said[2]; var fits = Enumerable.Range(0, 200).Where(q => Math.Abs(x.Select(v => v * (100 + (v < limit ? p : q)) / 100).Average() - goal) < 1e-9).ToList(); Is(fits.Count == 1 && Good(k.Concept, fits[0]), at + ": k");
                double v2 = NumbersList(e.Problem[3]).ElementAt(1); var two = b.Q("Standard deviation of two groups together"); var alike = b.Q("Compare the spread of two groups"); Is(NumbersList(e.Problem[3])[0] == 8 && Math.Abs(Math.Sqrt(v2) - sd) > 0.5, at + ": the other group"); foreach (var q in e.Questions.Where(q => q.Reply != null)) foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is != Judged.Right, $"{at}: the slip {s.Code} is marked right");
                b.AnswerAll(); Is(e.Percent == 100 && e.Total == 21, at + ": 100%");
                two.Prove(); var twenty = Tops(); Is(twenty.Count == 20 && twenty.Take(12).SequenceEqual(x), at + ": twenty plants"); Close(twenty.Average(), m, 1e-6, at + ": the same mean"); Close(Math.Pow(Spread(twenty.Skip(12).ToList()), 2), v2, 1e-5, at + ": the variance in the problem"); foreach (double s in new[] { Spread(twenty), Math.Sqrt((12 * Math.Pow(Math.Round(sd, 2), 2) + 8 * v2) / 20) }) Is(Good(two.Concept, s, 2), at + ": both groups"); Close(NumbersList(b.Read("Blue line"))[0], m, 1e-6, "the line");
                b.Q("Variance when every value is multiplied").Prove(); Is(Tops().Zip(taller, (u, v) => Math.Abs(u - v) < 1e-5).All(q => q), at + ": taller plants"); k.Prove(); Close(Tops().Average(), goal, 1e-5, at + ": the new mean in the scene"); Is(Tops().Max() < 50, "inside the plane");
                alike.Prove(); var eight = Tops(); Is(eight.Count == 8 && alike.Options[alike.Right].StartsWith(Spread(eight) < sd ? "The group in Aberdeen: its standard deviation is smaller" : "The group in Graaff-Reinet: its standard deviation is smaller"), at + ": more alike"); kinds.Add(Spread(eight) < sd);
                b.Q("Within one standard deviation").Prove(); b.Wait(0.05); Is(e.Scene.Shapes.Count(q => q.Visible && q.Colour == "059669") == x.Count(v => Math.Abs(v - m) < sd), at + ": green dots");
            }
            Is(kinds.Count == 2, "either group can be more alike");
        });
        yield return ("exam-statistics-deviation: the line can be dragged, and wrong answers are followed through", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("exam-statistics-deviation", seed); b.Wait(0.05); var s = b.E.Scene; var plane = s.Planes[0]; var x = NumbersList(((ExamProblem)b.E).Problem[1].Split(':')[1]).ToList(); string at = $"seed {seed}"; string N(double v, int n = 2) => Quest.Text.Num(v, n);
                var eye = s.Handles[0].At + new V3(0, 0, -30); s.Drag("grip", eye, plane.At(0, 23, 8) - eye); b.Wait(0.05); Close(NumbersList(b.Read("Blue line"))[0], 23, 0.051, "dragged");
                double m = x.Average() + 2, d = 5.5, v2 = NumbersList(((ExamProblem)b.E).Problem[3]).ElementAt(1), g = NumbersList(b.Q("Variance when every value is multiplied").Ask)[0]; void Say(string c, string typed, int got, bool again = false) { var q = b.Q(c); q.Type(typed); if (again) q.Type(typed); Is(q.Closed && q.Got == got, $"{at}: {c} got {q.Got}: {q.Feedback}"); }
                Say("Mean of a list", N(m), 0, true); Say("Standard deviation of a list", N(d), 0, true); Say("Within one standard deviation", $"{x.Count(v => Math.Abs(v - m) < d)}", 2); Say("Percentage within two standard deviations", N(x.Count(v => Math.Abs(v - m) < 2 * d) / 0.12, 1), 3); Say("Variance when every value is multiplied", N(Math.Pow(d * (1 + g / 100), 2), 1), 3); Say("Standard deviation of two groups together", N(Math.Sqrt((12 * d * d + 8 * v2) / 20)), 4);
            }
        });
        yield return ("exam-statistics-histogram: the answers are right when the flats are counted one by one", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-statistics-histogram", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; bool Good(string c, double v) => b.Q(c).Reply.Judge(Quest.Text.Num(v, 3)).Is == Judged.Right; b.Wait(0.05);
                List<double> Said(string t) => Notation.Split(t).SelectMany(p => NumbersList(p)).ToList();
                // One number for each flat, as a learner reads it from the problem: the middle of its class.
                var july = new List<double>(); foreach (var part in e.Problem[1].Substring(5).Split(',')) { var n = Said(part); Is(n.Count == 3 && n[2] == n[1] + 100, at + ": " + part); july.AddRange(Enumerable.Repeat((n[1] + n[2]) / 2, (int)n[0])); } Is(july.Count == 50, at + ": 50 flats in July");
                var december = new List<double>(); foreach (var part in e.Problem[2].Split(':')[1].Split('.')[0].Split(',')) { var n = Said(part); while (december.Count < n[0]) december.Add(n[1] - 50); } Is(december.Count == 50 && !december.SequenceEqual(july), at + ": 50 flats in December");
                var gaps = b.Q("Cumulative frequency table").Gaps; for (int i = 0; i < 4; i++) Is(gaps.All[i].Options[gaps.All[i].Right] == $"{july.Count(v => v < 300 + 100 * i)}" && gaps.All[i].Options.Distinct().Count() == 4, at + ": the table"); Is(gaps.Rows[0].EndsWith($"| {july.Count(v => v < 200)}"), at + ": the first row");
                double mean = july.Average(); Is(Good("Estimated mean", mean), at + ": mean"); var rule = b.Q("Compare the mean with a rule"); var given = Said(rule.Ask); double cable = given[0], share = given[1]; Is(Math.Abs(mean / cable * 100 - share) > 1, at + ": too close to the limit");
                string says = rule.Options[rule.Right]; Is(says.StartsWith(mean / cable * 100 <= share ? "Yes" : "No") && Said(says)[0] == cable / 100 * share && says.Contains(mean < cable / 100 * share ? "is less" : "is more"), at + ": the rule");
                double middle = december.Average(), third = december.Sum(v => Math.Pow(v - middle, 3)); var skew = b.Q("Skewness from a histogram"); Is(skew.Options[skew.Right].StartsWith(third > 0 ? "Skewed to the right" : "Skewed to the left"), at + ": skewness"); double Half() { for (double x = 100; ; x += 0.5) if (december.Sum(v => Math.Min(1, Math.Max(0, (x - v + 50) / 100))) >= 25) return x; } Is(Half() < middle == third > 0, at + ": the median says the same");
                // Take the flats one by one, and let each use less.
                var move = b.Q("Values that move to another class"); var m = Said(move.Ask); var after = december.ToList(); for (int i = 0; i < m[0]; i++) { int k = after.IndexOf((m[1] + m[2]) / 2); Is(k >= 0, at + ": enough flats"); after[k] = -(after[k] - m[3]); } Is(Good(move.Concept, after.Average(Math.Abs)), at + ": new mean"); Is(after.All(v => Math.Abs(v) > 100), at + ": the class is there");
                foreach (var q in e.Questions.Where(q => q.Reply != null)) { Is(q.Slips.Select(s => s.Typed()).Distinct().Count() == q.Slips.Count, $"{at}: two slips are the same"); foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is != Judged.Right, $"{at}: the slip {s.Code} is marked right"); }
                // The scene: how many windows have each colour, and how high the bars are.
                b.AnswerAll(); Is(e.Percent == 100 && e.Total == 19, at + ": 100%"); string[] colours = { "5AA9FF", "3CCB8B", "FFD23F", "FF9640", "F27BB5" }; int[] Windows() { b.Wait(0.05); return colours.Select(c => e.Scene.Shapes.Where(q => q.Visible && q.Bright && q.Colour == c).Sum(q => q.Triangles.Length / 36)).ToArray(); } int[] Count(List<double> x) => Enumerable.Range(0, 5).Select(i => x.Count(v => Math.Abs(v) == 150 + 100 * i)).ToArray();
                b.Q("Cumulative frequency table").Prove(); Is(Windows().SequenceEqual(Count(july)), at + ": windows of July"); b.Q("Draw a histogram").Prove(); Is(Windows().SequenceEqual(Count(december)), at + ": windows of December"); move.Prove(); Is(Windows().SequenceEqual(Count(after)), at + ": windows with solar geysers");
            }
        });
        yield return ("exam-statistics-histogram: the ogive and the histogram can be drawn, and mistakes get their own help", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                string at = $"seed {seed}"; Bench b = null; Scene s = null; Plane plane = null; int[] f = null, c = null, h = null; void New() { b = new Bench("exam-statistics-histogram", seed); s = b.E.Scene; plane = s.Planes[0]; b.Wait(0.05); var p = ((ExamProblem)b.E).Problem; f = p[1].Substring(5).Split(',').Select(t => (int)NumbersList(t)[0]).ToArray(); c = f.Select((_, i) => f.Take(i + 1).Sum()).ToArray(); h = p[2].Split(':')[1].Split('.')[0].Split(',').Select(t => (int)NumbersList(t)[0]).ToArray(); }
                void Drag(string id, double x, double y) { b.Wait(0.05); var eye = plane.At(x, y) + new V3(0, 0, -30); s.Drag(id, eye, plane.At(x, y, 8) - eye); }
                Question Ogive(Func<int, double> x, Func<int, double> y, double x0, double y0) { New(); var q = b.Q("Draw an ogive"); for (int i = 0; i < 5; i++) Drag("p" + i, x(i), y(i)); Drag("p5", x0, y0); q.CheckDrawing(); return q; }
                var o = Ogive(i => 200 + 100 * i, i => c[i], 100, 0); Is(o.Closed && o.Got == 3, $"{at}: {o.Feedback}"); Is(Ogive(i => 600 - 100 * i, i => c[4 - i] - i % 2, 100, 0).Got == 3, at + ": the letters may stand in any order");
                void Wrong(string code, Question q) { Is(!q.Closed && q.Codes.Last() == code, $"{at}: {q.Codes.Last()}, not {code}"); }
                Wrong("not-grounded", Ogive(i => 200 + 100 * i, i => c[i], 0, 0)); o = b.Q("Draw an ogive"); Drag("p5", 100, 0); o.CheckDrawing(); Is(o.Closed && o.Got == 2, at + ": the second time"); Wrong("ogive-at-midpoints", Ogive(i => 150 + 100 * i, i => c[i], 100, 0)); Wrong("ogive-at-lower-limits", Ogive(i => 100 + 100 * i, i => c[i], 0, 0)); Wrong("frequency-for-cumulative", Ogive(i => 200 + 100 * i, i => f[i], 100, 0));
                Question Bars(Func<int, double> y, int width) { New(); b.Q("Draw a histogram").Show(); for (int i = 0; i < 5; i++) Drag("bar" + i, 150 + 100 * i, y(i)); b.Set("wide", width); var q = b.Q("Draw a histogram"); q.CheckDrawing(); return q; }
                double Own(int i) => i == 0 ? h[0] : h[i] - h[i - 1]; o = Bars(Own, 100); Is(o.Closed && o.Got == 3, $"{at}: {o.Feedback}"); Wrong("gaps-in-histogram", Bars(Own, 80)); Wrong("cumulative-bars", Bars(i => h[i], 100)); Wrong("heights-of-bars", Bars(i => i == 2 ? Own(i) + 5 : Own(i), 100)); b.Q("Draw a histogram").CheckDrawing(); Is(b.Q("Draw a histogram").Got == 1, at + ": part of the marks");
                // The curve of the learner goes through the points, and never down.
                New(); b.AnswerAll(); b.Q("Draw an ogive").Show(); double last = -1; for (int x = 100; x <= 600; x += 10) { b.Set("use", x); b.Wait(0.05); double y = NumbersList(b.Read("Flats with light"))[0]; Is(y >= last && (x % 100 != 0 || y == (x == 100 ? 0 : c[x / 100 - 2])), $"{at}: {y} flats at {x}"); last = y; }
            }
        });
        yield return ("exam-statistics-outlier-line: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-statistics-outlier-line", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; bool Good(string c, double v, int places = 2) => b.Q(c).Reply.Judge(Quest.Text.Num(v, places)).Is == Judged.Right; b.Wait(0.05); var plane = e.Scene.Planes[0];
                var n = NumbersList(e.Problem[2].Split(':')[1]); var p = Enumerable.Range(0, 10).Select(i => (x: n[2 * i], y: n[2 * i + 1])).ToList(); Is(n.Count == 20 && p.All(q => q.y * 2 == Math.Round(q.y * 2)), at + ": ten pairs");
                // The melons lie in the order of the pairs, all on one scale. Six points are there at the start, and four are asked.
                var melons = e.Scene.Props.Where(q => q.Model.Name == "StatisticsExamMelon").OrderBy(q => q.At.X).ToList(); for (int i = 0; i < 10; i++) Close(melons[i].Scale / melons[0].Scale, p[i].x / p[0].x, 1e-9, at + ": the melons"); for (int i = 1; i < 10; i++) Is(melons[i].At.X - melons[i - 1].At.X > (melons[i].Scale + melons[i - 1].Scale) / 2, at + ": the melons don't touch");
                List<(double, double)> Points() { b.Wait(0.05); return e.Scene.Shapes.Where(q => q.Visible && (q.Colour == "0F172A" || q.Colour == "BE123C" || q.Colour == "B45309" || q.Colour == "0F766E") && q.At.Length > 0.01).Select(q => plane.Of(q.At)).Where(q => q.y > 0.1).Select(q => (Math.Round(q.x, 3), Math.Round(q.y, 3))).OrderBy(q => q).ToList(); }
                Is(p.Take(6).All(q => Points().Contains(q)) && !p.Skip(6).Any(q => Points().Contains(q)), at + ": six points"); var asked = NumbersList(b.Q("Draw a scatter plot").Ask.Split("are ")[1].Split('.')[0]); Is(asked.SequenceEqual(p.Skip(6).SelectMany(q => new[] { q.x, q.y })), at + ": the last four pairs");
                // The least squares line by a search: turn it about the mean point until the sum of the squares is smallest.
                double mx = p.Sum(q => q.x) / 10, my = p.Sum(q => q.y) / 10; double Squares(List<(double x, double y)> d, double g) { double u = d.Average(q => q.x), v = d.Average(q => q.y); return d.Sum(q => Math.Pow(q.y - v - g * (q.x - u), 2)); } double Best(List<(double x, double y)> d) { double lo = -3, hi = 3; for (int i = 0; i < 80; i++) { double u = lo + (hi - lo) / 3, v = hi - (hi - lo) / 3; if (Squares(d, u) < Squares(d, v)) hi = v; else lo = u; } return (lo + hi) / 2; }
                double g0 = Best(p), a0 = my - g0 * mx; string typed = $"y = {Quest.Text.Num(a0, 2)} + {Quest.Text.Num(g0, 2)}x"; Is(b.Q("Equation of the least squares line").Reply.Judge(typed).Is == Judged.Right, $"{at}: {typed}, not {b.Q("Equation of the least squares line").Reply.Model}"); Is(a0 < -1, at + ": the intercept is negative");
                double wider = NumbersList(b.Q("Meaning of the gradient").Ask)[0]; Is(Good("Meaning of the gradient", wider * g0) && Good("Meaning of the gradient", wider * Math.Round(g0, 2)), at + ": wider");
                // Sigma from the differences of all pairs.
                double sum = 0; for (int i = 0; i < 10; i++) for (int j = 0; j < i; j++) sum += Math.Pow(p[i].y - p[j].y, 2); double sd = Math.Sqrt(sum) / 10; var many = b.Q("More than one standard deviation from the mean"); bool above = many.Ask.Contains("above"); Is(above != many.Ask.Contains("below"), "one side"); var past = p.Where(q => above ? q.y - my > sd : my - q.y > sd).ToList(); Is(past.Count > 0 && Good(many.Concept, past.Count), $"{at}: {past.Count}, not {many.Reply.Model}");
                Is(p.Count(q => above ? q.y - my > sd * Math.Sqrt(10 / 9.0) : my - q.y > sd * Math.Sqrt(10 / 9.0)) <= past.Count, "the other sigma can't give more");
                // The outlier is the point furthest from the line, and other melons of its width are heavier.
                var far = b.Q("Distance of a point below the line"); var said = NumbersList(far.Ask); var odd = p.OrderByDescending(q => Math.Abs(a0 + g0 * q.x - q.y)).First(); Is(said[0] == odd.x && said[1] == odd.y && p.IndexOf(odd) >= 6, at + ": the outlier"); Is(Good(far.Concept, a0 + g0 * odd.x - odd.y) && Good(far.Concept, Math.Round(a0, 2) + Math.Round(g0, 2) * odd.x - odd.y), at + ": how far below");
                Is(p.Any(q => q.y < odd.y) && p.Any(q => q.x > odd.x) && p.Count(q => q != odd && Math.Abs(q.x - odd.x) <= 2 && q.y > odd.y + 2) >= 2, at + ": why it does not fit"); foreach (var o in b.Q("Why a point does not fit the trend").Options) Is(o.Length > 20, "options");
                // r^2 is the part of the spread that the line explains. It grows with the right mass.
                double R(List<(double x, double y)> d) => Math.Sqrt(1 - Squares(d, Best(d)) / Squares(d, 0)); var last = b.Q("Correlation after a correction"); var mended = p.ToList(); mended[p.IndexOf(odd)] = (odd.x, NumbersList(last.Ask)[1]); Is(NumbersList(last.Ask)[0] == p.IndexOf(odd) + 1 && NumbersList(last.Ask)[2] == odd.y, at + ": the watermelon"); double r0 = R(p), r1 = R(mended); Is(r1 > r0 + 0.05 && r1 > 0.95, at + ": stronger"); var two = NumbersList(last.Why.Split("from")[1]); Close(two[0], r0, 0.0051, "r before"); Close(two[1], r1, 0.0051, "r after");
                foreach (var q in e.Questions.Where(q => q.Reply != null)) { Is(q.Slips.Select(s => s.Typed()).Distinct().Count() == q.Slips.Count, $"{at}: two slips are the same"); foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is != Judged.Right, $"{at}: the slip {s.Code} is marked right"); }
                b.AnswerAll(); Is(e.Percent == 100 && e.Total == 17, at + ": 100%"); many.Prove(); Is(p.All(q => Points().Contains(q)), at + ": all ten points"); Is(e.Scene.Shapes.Count(q => q.Visible && q.Colour == "B45309" && q.At.Length > 0.01) == past.Count, at + ": the orange points"); last.Prove(); Is(mended.All(q => Points().Contains(q)), at + ": the right mass"); Close(NumbersList(b.Read("Correlation, `r`"))[0], r1, 0.0051, at + ": r on the screen");
            }
        });
        yield return ("exam-statistics-outlier-line: points can be drawn in any order, and a wrong line is followed through", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                string at = $"seed {seed}"; Bench b = null; Scene s = null; Plane plane = null; List<double> n = null; void New() { b = new Bench("exam-statistics-outlier-line", seed); s = b.E.Scene; plane = s.Planes[0]; b.Wait(0.05); n = NumbersList(((ExamProblem)b.E).Problem[2].Split(':')[1]); }
                void Drag(int k, double x, double y) { b.Wait(0.05); var eye = plane.At(x, y) + new V3(0, 0, -30); s.Drag("p" + k, eye, plane.At(x, y, 8) - eye); }
                New(); var q = b.Q("Draw a scatter plot"); q.CheckDrawing(); Is(!q.Closed && q.Got == 0, "not right at first"); New(); q = b.Q("Draw a scatter plot"); for (int k = 0; k < 4; k++) Drag(k, n[18 - 2 * k], n[19 - 2 * k]); q.CheckDrawing(); Is(q.Closed && q.Got == 3, $"{at}: {q.Feedback}");
                New(); q = b.Q("Draw a scatter plot"); for (int k = 0; k < 4; k++) Drag(k, n[12 + 2 * k], n[13 + 2 * k] + (k == 1 ? 2 : 0)); q.CheckDrawing(); Is(!q.Closed && q.Feedback.Contains("3 of your four points") && q.Feedback.Contains("widths are right"), $"{at}: {q.Feedback}"); q.CheckDrawing(); Is(q.Closed && q.Got == 1, at + ": part of the marks");
                void Say(string c, double v, int got) { var w = b.Q(c); w.Type(Quest.Text.Num(v, 2)); Is(w.Closed && w.Got == got, $"{at}: {c} got {w.Got}: {w.Feedback}"); } q = b.Q("Equation of the least squares line"); q.Type("y = -20 + 1,2x"); q.Type("y = -20 + 1,2x"); Is(q.Closed && q.Got == 0, "a wrong line");
                Say("Meaning of the gradient", 1.2 * NumbersList(b.Q("Meaning of the gradient").Ask)[0], 2); var odd = NumbersList(b.Q("Distance of a point below the line").Ask); Say("Distance of a point below the line", -20 + 1.2 * odd[0] - odd[1], 2);
            }
        });
        yield return ("exam-statistics-missing-values: the answers are right when every number is tried and every day is counted", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-statistics-missing-values", seed); var e = (ExamProblem)b.E; string at = $"seed {seed}"; bool Good(string c, string typed) => b.Q(c).Reply.Judge(typed).Is == Judged.Right; string N(double v) => Quest.Text.Num(v, 6);
                // Page 1: only one whole number in the empty gauge gives this mean.
                string page = e.Problem[1]; var known = page.Split(':')[1].Split('.')[0].Split(';').Where(t => !t.Contains("x")).Select(double.Parse).ToList(); double goal = NumbersList(page).Last(); var fits = Enumerable.Range(0, 100).Where(v => Math.Abs(known.Append(v).Average() - goal) < 1e-9).ToList(); Is(known.Count == 8 && fits.Count == 1 && Good("A missing value from the mean", $"{fits[0]}"), at + ": x");
                var rain = known.Append(fits[0]).ToList(); Is(rain.Distinct().Count() == 9 && rain.All(r => r > 0 && r < 46), at + ": rain"); double pairs = rain.Sum(r => rain.Sum(q => (r - q) * (r - q))), sd = Math.Sqrt(pairs / 162); Is(Good("The standard deviation with a value that was missing", Exact.Fixed(sd, 2)), at + ": sigma");
                double two = Math.Round(sd, 2); int far = rain.Count(r => Math.Abs(r - goal) > two); Is(far == rain.Count(r => Math.Abs(r - goal) > sd) && far >= 2 && Good("Values outside one standard deviation", $"{far}"), at + ": outside");
                // Let more and more rain fall on the other days, until the mean is too large.
                var ask = b.Q("The largest total for a given mean"); var said = NumbersList(ask.Ask); double all = said[0], percent = NumbersList(ask.Ask.Split('%')[0]).Last(); int most = 0; while ((rain.Sum() + most + 1) / all <= percent / 100 * rain.Average() + 1e-9) most++; Is(Good(ask.Concept, $"{most}") && said.Last() == all - 9 && most > 50, $"{at}: the largest total is {most}, not {ask.Reply.Model}");
                // Page 2, day by day.
                var tank = NumbersList(e.Problem[2].Substring(7)); double level = 0; for (int i = 0; i < tank[0]; i++) level += tank[1] - tank[2]; Is(tank[1] > tank[2] && Good("Totals from two means", N(level)), at + ": the tank");
                // Page 3: try every pair with the right number of days.
                var rows = e.Problem[3].Split(':')[1].Split('.')[0].Split(new[] { "days in the class" }, StringSplitOptions.None); var f = Enumerable.Range(0, 6).Select(i => rows[i].Split('`').Length > 1 && rows[i].Contains("`a`") ? -1 : rows[i].Contains("`b`") ? -2 : (int)NumbersList(rows[i]).Last()).ToArray(); int n = (int)NumbersList(e.Problem[3].Split(':')[0])[1]; double given = NumbersList(e.Problem[3]).Last();
                int A = Array.IndexOf(f, -1), B = Array.IndexOf(f, -2); Is(A >= 0 && B > A && rows.Length == 7, $"{at}: the table {string.Join(" ", f)}"); var found = new List<(int, int)>(); double Sum(int a, int c) => Enumerable.Range(0, 6).Sum(i => (i == A ? a : i == B ? c : f[i]) * (10 * i + 5.0)); int rest = n - f.Where(v => v > 0).Sum(); for (int a = 0; a <= rest; a++) if (Math.Abs(Sum(a, rest - a) / n - given) < 1e-9) found.Add((a, rest - a)); Is(found.Count == 1 && Good("Two missing frequencies", $"({found[0].Item1} ; {found[0].Item2})"), at + ": a and b");
                var extra = b.Q("New values in two classes"); var classes = Notation.Split(extra.Ask).Where(t => t.Contains("< r <=")).Select(t => NumbersList(t)).ToList(); double end = NumbersList(extra.Ask).Last(), sum = Sum(found[0].Item1, found[0].Item2); int k = 0; while (k < 200 && Math.Abs((sum + k / 2 * (classes[0].Average() + classes[1].Average())) / (n + k) - end) > 1e-7) k += 2; Is(k > 0 && Good(extra.Concept, $"{k}"), $"{at}: k is {k}, not {extra.Reply.Model}");
                Is(b.AnswerAll() == 19, at + ": 19 marks"); seen.Add(string.Join(" ", e.Problem));
            }
            Is(seen.Count == 200, $"only {seen.Count} different problems");
        });
        yield return ("exam-statistics-missing-values: the scene hides what is asked, and shows the right days after that", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                var b = new Bench("exam-statistics-missing-values", seed); string at = $"seed {seed}"; var s = b.E.Scene; double Of(string c) => Expr.Read(b.Q(c).Reply.Model).Value; int Blocks(params string[] inks) => s.Shapes.Where(q => q.Visible && inks.Contains(q.Colour) && q.Triangles.Length % 36 == 0 && q.At.Length < 0.01 && q.Points.Length > 0).Where(q => q.Points.Where((_, i) => i % 3 == 2).Min() == -0.2).Sum(q => q.Triangles.Length / 36);
                foreach (var q in b.E.Questions) { q.Show(); b.Wait(0.05); Is(b.Read("`sigma`") is "?" or "–" && b.Read("Gained") is "?" or "–", at + ": hidden"); if (q.Number.StartsWith("1.3")) Is(b.Read("Mean") == "?", at + ": the mean is hidden"); }
                b.Q("Two missing frequencies").Show(); b.Wait(0.05); string right = b.Q("Two missing frequencies").Reply.Model; double start = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "a").Value; Is(!right.StartsWith($"({start} "), at + ": the blocks don't show the answer"); int n = (int)NumbersList(((ExamProblem)b.E).Problem[3])[1]; Is(Blocks("2F86C9", "D97706") == n, $"{at}: {Blocks("2F86C9", "D97706")} blocks for {n} days");
                b.AnswerAll(); b.Q("Two missing frequencies").Prove(); b.Wait(0.05); Is(right.StartsWith($"({b.E.Controls.OfType<LabSlider>().First(c => c.Id == "a").Value} "), at + ": a"); Close(NumbersList(b.Read("Mean"))[0], NumbersList(((ExamProblem)b.E).Problem[3]).Last(), 1e-9, at + ": mean of the table"); b.Q("New values in two classes").Prove(); b.Wait(0.05); Is(Blocks("0F766E") == Of("New values in two classes"), at + ": the green blocks"); Close(NumbersList(b.Read("Mean"))[0], NumbersList(b.Q("New values in two classes").Ask).Last(), 1e-9, at + ": the new mean");
                b.Q("Totals from two means").Prove(); b.Wait(0.05); Close(NumbersList(b.Read("Gained"))[0], Of("Totals from two means"), 1e-9, at + ": the tank"); b.Q("Values outside one standard deviation").Prove(); b.Wait(0.05); Is(s.Shapes.Count(q => q.Visible && q.Colour == "E4572E") == Of("Values outside one standard deviation"), at + ": the red gauges");
                // The water of the nine gauges fills all of them up to the mean when it is shared.
                var gauges = s.Shapes.Where(q => q.Visible && (q.Colour == "2F86C9" || q.Colour == "E4572E") && q.Scale.Y > 0 && q.At.Length > 1).ToList(); double before = gauges.Sum(q => q.Scale.Y); b.Q("A missing value from the mean").Prove(); b.Wait(4); Is(gauges.Count == 9 && gauges.Max(q => q.Scale.Y) - gauges.Min(q => q.Scale.Y) < 1e-9, at + ": shared"); Close(gauges.Sum(q => q.Scale.Y), before, 1e-9, at + ": no water is lost");
            }
        });
        yield return ("exam-statistics-missing-values: wrong answers earn the marks that follow from them", () =>
        {
            for (int seed = 1; seed <= 30; seed++)
            {
                void Twice(Question q, string t) { q.Type(t); if (!q.Closed) q.Type(t); Is(q.Closed && q.Got < q.Marks, $"seed {seed}: {q.Concept} is closed: {t} got {q.Got}"); } void Follows(Question q, string t) { q.Type(t); Is(q.Got == q.Marks && q.Codes.Contains("follow-through"), $"seed {seed}: {q.Concept}: {t} follows: {q.Feedback}"); }
                var b = new Bench("exam-statistics-missing-values", seed); string page = ((ExamProblem)b.E).Problem[1]; var rain = page.Split(':')[1].Split('.')[0].Split(';').Where(t => !t.Contains("x")).Select(double.Parse).Append(NumbersList(page).Last()).ToList(); Twice(b.Q("A missing value from the mean"), $"{rain[8]}"); double sd = Math.Sqrt(rain.Sum(r => rain.Sum(q => (r - q) * (r - q))) / 162), right = double.Parse(b.Q("The standard deviation with a value that was missing").Reply.Model.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); if (Math.Abs(sd - right) < 0.02) continue;
                Follows(b.Q("The standard deviation with a value that was missing"), Exact.Fixed(sd, 2)); int far = rain.Count(r => Math.Abs(r - rain[8]) > sd); if (Expr.Read(b.Q("Values outside one standard deviation").Reply.Model).Value != far) Follows(b.Q("Values outside one standard deviation"), $"{far}");
                var pair = b.Q("Two missing frequencies"); string swapped = pair.Slips.First(q => q.Code == "exchanged").Typed(); Twice(pair, swapped); var own = NumbersList(swapped); var table = ((ExamProblem)b.E).Problem[3].Split(':')[1].Split('.')[0].Split(new[] { "days in the class" }, StringSplitOptions.None); double sum = 0, n = 0; for (int i = 0; i < 6; i++) { double f = table[i].Contains("`a`") ? own[0] : table[i].Contains("`b`") ? own[1] : NumbersList(table[i]).Last(); n += f; sum += f * (10 * i + 5); }
                var extra = b.Q("New values in two classes"); var classes = Notation.Split(extra.Ask).Where(t => t.Contains("< r <=")).Select(t => NumbersList(t).Average()).ToList(); double end = NumbersList(extra.Ask).Last(), k = (end * n - sum) / (classes.Average() - end); if (k > 0 && k < 1000 && Math.Abs(k - Expr.Read(extra.Reply.Model).Value) > 0.02) Follows(extra, Exact.Fixed(k, 2));
            }
        });
    }
}
