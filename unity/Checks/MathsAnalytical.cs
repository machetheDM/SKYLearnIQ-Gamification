// Tests of the Mathematics activities of the topic Analytical. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MathsAnalytical()
    {
        yield return ("town-map: Show and Prove keep every name readable, and don't give the answer", () => ShowsAndProves("town-map", 40));
        yield return ("town-map: each job is right only where a measurement on the map says so", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("town-map", seed); var s = b.E.Scene; string at = $"seed {seed}: ";
                (double x, double y) P(string name) => NumbersIn(s.Signs.First(q => q.Visible && q.Text.StartsWith($"`{name}(")).Text.Substring(2));
                double D((double x, double y) p, (double x, double y) q) => Math.Sqrt((p.x - q.x) * (p.x - q.x) + (p.y - q.y) * (p.y - q.y));
                for (int job = 0; job < 4; job++)
                {
                    b.E.Record(); Is(b.E.Table.Rows.Count == job, at + "the start must not solve a job"); b.Wait(0.1);
                    // Try every place that the grip can have, and measure in the scene which ones are right.
                    var good = new List<(double x, double y)>(); bool free = b.E.Controls.First(c => c.Id == "gx").Visible();
                    var road = Array.Empty<double>(); if (job >= 2) { var m = NumbersList(b.Read("Main Road").Split('=')[1]); road = new[] { m[0] }; }
                    for (double x = free ? -7.5 : 0; x <= (free ? 7.5 : 0); x += 0.5) for (double y = -4.5; y <= 5.5; y += 0.5)
                    {
                        bool ok; double X = x;
                        if (job == 0) { var (S, C) = (P("S"), P("C")); ok = Math.Abs(D(S, (x, y)) - D(C, (x, y))) < 1e-9 && Math.Abs(D(S, (x, y)) + D((x, y), C) - D(S, C)) < 1e-9; }
                        else if (job == 1) { var (Pump, S) = (P("P"), P("S")); X = P("T").x; ok = Math.Abs(D(Pump, S) + D(S, (X, y)) - D(Pump, (X, y))) < 1e-9; }
                        else { var from = P(job == 2 ? "M" : "C"); if (from == (x, y)) continue; double turn = Math.Atan2(y - from.y, x - from.x) - Math.Atan(road[0]); ok = Math.Abs(job == 2 ? Math.Sin(turn) : Math.Cos(turn)) < 1e-9; }
                        if (ok) good.Add((X, y));
                    }
                    Is(job < 2 ? good.Count == 1 : good.Count >= 1, $"{at}job {job + 1} has {good.Count} places");
                    foreach (var (x, y) in good.Take(3)) { if (free) b.Set("gx", x); b.Set("gy", y).Wait(0.05); Is(b.E.Message.Contains("Record it"), $"{at}job {job + 1} at ({x} ; {y}): {b.E.Message}"); }
                    b.Set("gy", good[0].y - 0.5); if (!good.Contains((good[0].x, good[0].y - 0.5)) && good.Count == 1) { b.E.Record(); Is(b.E.Table.Rows.Count == job, at + "a place just beside it is wrong"); }
                    if (free) b.Set("gx", good[0].x); b.Set("gy", good[0].y).Record().Wait(0.05);
                    if (job < 3) b.Press("next").Wait(0.05);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, at + "100%");
            }
        });
        yield return ("town-map: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("town-map", seed); string at = $"seed {seed}: "; Question Q(string c) => b.Q(c); double D(double x, double y, double u, double v) => Math.Sqrt((x - u) * (x - u) + (y - v) * (y - v));
                var n = NumbersList(Q("Distance between two points").Ask); Close(Expr.Read(Q("Distance between two points").Reply.Model).Value, D(n[0], n[1], n[2], n[3]), 1e-9, at + "distance");
                n = NumbersList(Q("Midpoint").Ask); var c = NumbersIn(Q("Midpoint").Reply.Model); Close(D(n[0], n[1], n[2], n[3]), D(n[0], n[1], c.x, c.y), 1e-9, at + "RS = RC"); Close(2 * D(n[0], n[1], n[2], n[3]), D(n[2], n[3], c.x, c.y), 1e-9, at + "R is between them");
                n = NumbersList(Q("Collinear points").Ask); double k = Expr.Read(Q("Collinear points").Reply.Model).Value; Close((n[2] - n[0]) * (n[4] - n[1]) - (k - n[0]) * (n[3] - n[1]), 0, 1e-9, at + "the triangle PST has no area");
                // The new street keeps the same distance to Main Road everywhere, and M lies on it.
                var parts = Notation.Split(Q("Equation of a parallel line").Ask); var given = Expr.Read(parts[1].Split('=')[0]); double Left(double x, double y) => given.At(v => v == "x" ? x : y); var market = NumbersIn(parts[3].Substring(1));
                var street = Expr.Read(Q("Equation of a parallel line").Reply.Model.Split('=')[1]); Close(street.At(_ => market.x), market.y, 1e-9, at + "M is on the street"); Close(Left(3, street.At(_ => 3)), Left(-5, street.At(_ => -5)), 1e-9, at + "parallel"); Is(Math.Abs(Left(0, street.At(_ => 0))) > 0.5, at + "not Main Road itself");
                parts = Notation.Split(Q("Equation of a perpendicular line").Ask); var main = Expr.Read(parts[1].Split('=')[1]); var clinic = NumbersIn(parts[3].Substring(1)); var foot = Expr.Read(Q("Equation of a perpendicular line").Reply.Model.Split('=')[1]); var f = NumbersIn(Q("Where two lines meet").Reply.Model);
                Close(foot.At(_ => clinic.x), clinic.y, 1e-9, at + "C is on the footpath"); Close(foot.At(_ => f.x), f.y, 1e-9, at + "F is on the footpath"); Close(main.At(_ => f.x), f.y, 1e-9, at + "F is on the road");
                double best = Enumerable.Range(-900, 1801).Select(i => i / 100.0).OrderBy(x => D(x, main.At(_ => x), clinic.x, clinic.y)).First(); Close(best, f.x, 0.011, at + "F is the place on the road that is nearest to C");
                // The last street: walk along it in the scene, and measure the way to S and to C.
                var q = Q("The street of equal distances"); q.Show(); b.Wait(0.1); Is(q.Check().Is != Judged.Right, at + "not right at the start"); q.Solve(); b.Wait(0.1); Is(q.Check().Is == Judged.Right, at + "solved"); var ends = NumbersList(q.Ask);
                var plane = b.E.Scene.Planes[0]; var grip = plane.Of(b.E.Scene.Handles[0].At); double rx = (ends[0] + ends[2]) / 2, ry = (ends[1] + ends[3]) / 2; foreach (double t in new[] { -1.7, 0.4, 1, 2.3 }) { double x = rx + t * (grip.x - rx), y = ry + t * (grip.y - ry); Close(D(x, y, ends[0], ends[1]), D(x, y, ends[2], ends[3]), 1e-6, at + "equal distances"); }
            }
        });
        yield return ("town-map: a wrong footpath still earns the marks for where it meets the road", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("town-map", seed); var path = b.Q("Equation of a perpendicular line"); var foot = b.Q("Where two lines meet"); var main = Expr.Read(Notation.Split(path.Ask)[1].Split('=')[1]);
                path.Type("y = 7x + 1"); path.Type("y = 7x + 1"); Is(path.Closed && path.Got == 0, "the path is wrong"); double c = main.At(_ => 0), m = main.At(_ => 1) - c, x = (1 - c) / (m - 7);
                foot.Type($"({Exact.Num(x, 2)} ; {Exact.Num(7 * x + 1, 2)})"); Is(foot.Got == 2 && foot.Codes[0] == "follow-through", $"seed {seed}: {foot.Feedback}");
            }
        });
        yield return ("inclination-boom: Show and Prove keep every name readable, and don't give the answer", () => ShowsAndProves("inclination-boom", 40));
        yield return ("inclination-boom: the basket reaches a lamp only at the right angle", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("inclination-boom", seed); var s = b.E.Scene; string at = $"seed {seed}: "; Prop basket = s.Props.First(p => p.Model.Name == "AnalyticalBasket");
                for (int round = 0; round < 3; round++)
                {
                    var lamp = NumbersIn(s.Signs.First(q => q.Visible && q.Text.StartsWith($"`{"ABC"[round]}(")).Text.Substring(2)); double want = Math.Atan2(lamp.y, lamp.x) * 180 / Math.PI;
                    b.E.Record(); Is(b.E.Table.Rows.Count == round, at + "not before the lamp works"); Is((b.Read("Gradient `m = tan theta`") == "?") == (round == 2), at + "the gauge is broken only for C");
                    b.Set("theta", Math.Round(want) + (seed % 2 == 0 ? 4 : -4)).Press("reach").Until(() => b.E.Message.Contains("stops"), 6); Is(b.E.Message.Contains(seed % 2 == 0 ? "too large" : "too small"), at + b.E.Message); b.Wait(4);
                    b.Set("theta", want).Press("reach").Until(() => b.E.Message.Contains("reaches the lamp"), 6); Close(Math.Sqrt(Math.Pow(basket.At.X - lamp.x, 2) + Math.Pow(basket.At.Y - lamp.y, 2)), 0, 0.09, at + "the basket is at the lamp");
                    b.Record(); Is(lamp.x > 0 == !b.E.Table.Rows[round][2].Text.StartsWith("−"), at + "the calculator's sign"); if (round < 2) b.Press("next").Wait(0.1);
                }
                b.AnswerAll(); Is(b.E.Percent == 100, at + "100%");
            }
        });
        yield return ("inclination-boom: the answers are right by another method", () =>
        {
            // The angle between two directions from their dot product, without tan.
            double Between(double ux, double uy, double vx, double vy) => Math.Acos((ux * vx + uy * vy) / Math.Sqrt((ux * ux + uy * uy) * (vx * vx + vy * vy))) * 180 / Math.PI;
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("inclination-boom", seed); string at = $"seed {seed}: "; double Value(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                var n = NumbersList(b.Q("Angle from a gradient").Ask); Close(Value("Angle from a gradient"), Between(1, 0, n[0], n[1]), 0.0501, at + "angle");
                n = NumbersList(b.Q("Angle when the gradient is negative").Ask); double up = n[1] > n[3] ? 1 : -1; Close(Value("Angle when the gradient is negative"), Between(1, 0, up * (n[0] - n[2]), up * (n[1] - n[3])), 0.0501, at + "obtuse angle"); Is(Value("Angle when the gradient is negative") > 90, at + "obtuse");
                double deg = NumbersList(b.Q("Gradient from a special angle").Ask)[0]; Close(Value("Gradient from a special angle"), Math.Sin(deg * Math.PI / 180) / Math.Cos(deg * Math.PI / 180), 1e-9, at + "special angle");
                n = NumbersList(b.Q("Angle between two lines").Ask); Close(Value("Angle between two lines"), Between(n[2] - n[0], n[3] - n[1], n[4] - n[0], n[5] - n[1]), 0.0501, at + "angle between two lines");
                var q = b.Q("A line at a right angle"); var line = Expr.Read(Notation.Split(q.Ask)[1].Split('=')[1]); q.Show(); b.Wait(0.1); int good = 0; double sum = 0; for (int d = 0; d <= 180; d++) { b.Set("theta", d); if (q.Check().Is == Judged.Right) { good++; sum += d; } } Is(good >= 1 && good <= 2, at + $"{good} angles");
                Close(Between(1, line.At(_ => 1) - line.At(_ => 0), Math.Cos(sum / good * Math.PI / 180), Math.Sin(sum / good * Math.PI / 180)), 90, 0.6, at + "perpendicular");
            }
        });
        yield return ("shape-prover: Show and Prove keep every name readable, and don't give the answer", () => ShowsAndProves("shape-prover", 40));
        yield return ("shape-prover: a camp counts only when it has the shape and the measurement proves it", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("shape-prover", seed); var s = b.E.Scene; string at = $"seed {seed}: "; (double x, double y) P(char name) => NumbersIn(s.Signs.First(q => q.Visible && q.Text.StartsWith($"`{name}(")).Text.Substring(2));
                double D((double x, double y) p, (double x, double y) q) => Math.Sqrt((p.x - q.x) * (p.x - q.x) + (p.y - q.y) * (p.y - q.y)); double Angle((double x, double y) p, (double x, double y) q, (double x, double y) r) => Math.Acos((Math.Pow(D(q, p), 2) + Math.Pow(D(q, r), 2) - Math.Pow(D(p, r), 2)) / (2 * D(q, p) * D(q, r))) * 180 / Math.PI;
                var enough = new[] { "Sides Gradients Diagonals", "Gradients Diagonals", "Sides Diagonals", "Diagonals" };
                for (int round = 0; round < 4; round++)
                {
                    b.Wait(0.05); b.E.Record(); Is(b.E.Table.Rows.Count == round, at + "the start must not count"); var (A, B) = (P('A'), P('B')); (double x, double y) found = default, c = P('C'); bool any = false;
                    for (int dx = -7; dx <= 7 && !any; dx++) for (int dy = -4; dy <= 5 && !any; dy++)
                    {   // measure angles and lengths, as with a tape and a protractor
                        (double x, double y) d = (dx, dy); if (round > 0) c = (B.x + dx - A.x, B.y + dy - A.y); if (Math.Abs(c.x) > 7 || c.y < -4 || c.y > 5 || (B.x - A.x) * (d.y - A.y) - (B.y - A.y) * (d.x - A.x) < 8) continue;
                        bool para = Math.Abs(D(A, B) - D(d, c)) < 1e-9 && Math.Abs(D(A, d) - D(B, c)) < 1e-9 && Math.Abs(Angle(A, B, c) + Angle(B, c, d) - 180) < 1e-4, right = Math.Abs(Angle(A, B, c) - 90) < 1e-6, same = Math.Abs(D(A, B) - D(B, c)) < 1e-9;
                        if (para && (round == 0 || round == 1 && right || round == 2 && same && !right || round == 3 && same && right)) { any = true; found = d; }
                    }
                    Is(any, $"{at}camp {round + 1} has a solution"); if (round > 0) { if (round == 1 || round == 3) c = (B.x + found.x - A.x, B.y + found.y - A.y); else c = (B.x + found.x - A.x, B.y + found.y - A.y); b.Set("cx", c.x).Set("cy", c.y); }
                    b.Set("dx", found.x).Set("dy", found.y).Wait(0.05);
                    foreach (var tool in new[] { "Sides", "Gradients", "Diagonals" }) { b.Pick("tool", tool).Wait(0.05); NamesApart(b.E, at + tool); if (enough[round].Contains(tool)) continue; b.E.Record(); Is(b.E.Table.Rows.Count == round, $"{at}{tool} does not prove camp {round + 1}"); }
                    b.Pick("tool", enough[round].Split(' ')[seed % enough[round].Split(' ').Length]).Record().Wait(0.05); if (round < 3) b.Press("next");
                }
                b.AnswerAll(); Is(b.E.Percent == 100, at + "100%");
            }
        });
        yield return ("shape-prover: the answers are right by another method", () =>
        {
            double D(double x, double y, double u, double v) => Math.Sqrt((x - u) * (x - u) + (y - v) * (y - v));
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("shape-prover", seed); string at = $"seed {seed}: ";
                var n = NumbersList(b.Q("Fourth corner of a parallelogram").Ask); var S = NumbersIn(b.Q("Fourth corner of a parallelogram").Reply.Model); Close(D(n[0], n[1], n[2], n[3]), D(n[4], n[5], S.x, S.y), 1e-9, at + "PQ = SR"); Close(D(n[2], n[3], n[4], n[5]), D(n[0], n[1], S.x, S.y), 1e-9, at + "QR = PS"); Close((n[2] - n[0]) * (n[5] - S.y) - (n[3] - n[1]) * (n[4] - S.x), 0, 1e-9, at + "PQ and SR are parallel"); Is((n[2] - n[0]) * (n[4] - S.x) + (n[3] - n[1]) * (n[5] - S.y) > 0, at + "in that order");
                n = NumbersList(b.Q("Prove that a camp is a rectangle").Ask); Close(Math.Pow(D(n[0], n[1], n[2], n[3]), 2) + Math.Pow(D(n[2], n[3], n[4], n[5]), 2), Math.Pow(D(n[0], n[1], n[4], n[5]), 2), 1e-9, at + "Pythagoras at L"); var gap = b.Q("Prove that a camp is a rectangle").Gaps.All[0]; Close(Expr.Read(gap.Options[gap.Right].Trim('`')).Value, (n[3] - n[1]) / (n[2] - n[0]), 1e-9, at + "gradient of KL");
                n = NumbersList(b.Q("A right angle gives an unknown").Ask); double k = Expr.Read(b.Q("A right angle gives an unknown").Reply.Model).Value; Close(Math.Pow(D(n[0], n[1], n[2], n[3]), 2) + Math.Pow(D(n[2], n[3], k, n[4]), 2), Math.Pow(D(n[0], n[1], k, n[4]), 2), 1e-9, at + "Pythagoras at B");
                n = NumbersList(b.Q("Area of a rectangle").Ask); double twice = Math.Abs(n[0] * (n[3] - n[5]) + n[2] * (n[5] - n[1]) + n[4] * (n[1] - n[3])); Close(Expr.Read(b.Q("Area of a rectangle").Reply.Model).Value, twice, 1e-9, at + "twice the triangle, from the coordinates"); Close(Math.Pow(D(n[0], n[1], n[2], n[3]), 2) + Math.Pow(D(n[2], n[3], n[4], n[5]), 2), Math.Pow(D(n[0], n[1], n[4], n[5]), 2), 1e-9, at + "it is a rectangle");
                var q = b.Q("Build a kite"); n = NumbersList(q.Ask); q.Show(); b.Wait(0.05); int good = 0; for (int x = -7; x <= 7; x++) for (int y = -4; y <= 5; y++) { b.Set("dx", x).Set("dy", y); bool kite = Math.Abs(D(n[0], n[1], x, y) - D(n[0], n[1], n[2], n[3])) < 1e-9 && Math.Abs(D(n[4], n[5], x, y) - D(n[4], n[5], n[2], n[3])) < 1e-9 && (x, y) != (n[2], n[3]); Is(kite == (q.Check().Is == Judged.Right), $"{at}kite at ({x} ; {y})"); if (kite) good++; } Is(good == 1, at + "one kite");
            }
        });
        yield return ("circle-equation: Show and Prove keep every name readable, and don't give the answer", () => ShowsAndProves("circle-equation", 40));
        yield return ("circle-equation: the task, the field in the scene and both equations agree", () =>
        {
            for (int seed = 1; seed <= 60; seed++)
            {
                var b = new Bench("circle-equation", seed); var s = b.E.Scene; string at = $"seed {seed}: "; (double x, double y) P(string name) => NumbersIn(s.Signs.First(q => q.Visible && q.Text.StartsWith($"`{name}(")).Text.Substring(2));
                Func<double, double, double> Left(string equation) { var e = equation.Split('='); Expr l = Expr.Read(e[0]), r = Expr.Read(e[1]); return (x, y) => l.At(n => n == "x" ? x : y) - r.At(_ => 0); }
                for (int round = 0; round < 4; round++)
                {
                    b.Wait(0.05); b.E.Record(); Is(b.E.Table.Rows.Count == round, at + "the start must not count"); Func<int, int, int, bool> ok;
                    var twin = new Bench("circle-equation", seed); for (int i = 0; i < round; i++) { Solve(twin, b.E.Table.Rows[i]); twin.Record().Press("next"); } string task = twin.E.Message;
                    if (round == 0 || round == 3) { var f = Left(Notation.Split(task)[1]); ok = (x, y, k) => Enumerable.Range(0, 7).All(i => Math.Abs(f(x + Math.Sqrt(k) * Math.Cos(i), y + Math.Sqrt(k) * Math.Sin(i))) < 1e-9); }
                    else if (round == 1) { var c = NumbersIn(Notation.Split(task)[1].Substring(1)); var T = P("T"); ok = (x, y, k) => (x, y) == c && Math.Abs((T.x - x) * (T.x - x) + (T.y - y) * (T.y - y) - k) < 1e-9; }
                    else { var (p, q) = (P("P"), P("Q")); double wide = Math.Pow(p.x - q.x, 2) + Math.Pow(p.y - q.y, 2); ok = (x, y, k) => Math.Abs(4 * k - wide) < 1e-9 && Math.Abs(Math.Pow(p.x - x, 2) + Math.Pow(p.y - y, 2) - k) < 1e-9 && Math.Abs(Math.Pow(q.x - x, 2) + Math.Pow(q.y - y, 2) - k) < 1e-9; }
                    var good = new List<(int x, int y, int k)>(); for (int x = -6; x <= 6; x++) for (int y = -4; y <= 5; y++) for (int k = 1; k <= 36; k++) if (ok(x, y, k)) good.Add((x, y, k)); Is(good.Count == 1, $"{at}field {round + 1} has {good.Count} answers"); var (gx, gy, gk) = good[0];
                    b.Set("a", gx).Set("b", gy).Set("r2", gk == 36 ? 35 : gk + 1); b.E.Record(); Is(b.E.Table.Rows.Count == round, at + "a wrong radius"); if (round == 3) Is(b.E.Formula().Contains("?"), at + "the last equation is hidden");
                    b.Set("r2", gk).Record().Wait(0.05); if (round < 3) { foreach (var form in new[] { "Centre form", "Expanded form" }) { b.Pick("form", form); var f = Left(System.Text.RegularExpressions.Regex.Replace(b.E.Formula().Trim('`'), @"col\(\w+ ; (\d+)\)", "$1")); for (int i = 0; i < 6; i++) Close(f(gx + Math.Sqrt(gk) * Math.Cos(i), gy + Math.Sqrt(gk) * Math.Sin(i)), 0, 1e-9, at + form); } b.Press("next"); }
                }
                b.AnswerAll(); Is(b.E.Percent == 100, at + "100%");
            }
            void Solve(Bench b, Cell[] row) { var c = NumbersIn(row[1].Text); double r = Expr.Read(row[2].Text.Trim('`')).Value; b.Set("a", c.x).Set("b", c.y).Set("r2", Math.Round(r * r)); }
        });
        yield return ("circle-equation: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("circle-equation", seed); string at = $"seed {seed}: ";
                // The highest and lowest x and y of points with left - right = 0 give the centre and the radius: look along rows and columns.
                (double x, double y, double r) Measure(string equation) { var e = equation.Split('='); Expr l = Expr.Read(e[0]), r = Expr.Read(e[1]); double F(double x, double y) => l.At(n => n == "x" ? x : y) - r.At(n => n == "x" ? x : y); double cx = -(F(1, 0) - F(-1, 0)) / 4, cy = -(F(0, 1) - F(0, -1)) / 4; return (cx, cy, Math.Sqrt(-F(cx, cy))); }
                var c = Measure(Notation.Split(b.Q("Centre from the equation").Ask)[1]); var m = NumbersIn(b.Q("Centre from the equation").Reply.Model); Close(c.x, m.x, 1e-9, at + "a"); Close(c.y, m.y, 1e-9, at + "b"); Close(Expr.Read(b.Q("Radius from the equation").Reply.Model).Value, c.r, 1e-9, at + "r");
                var q = b.Q("Equation from the centre and a point"); var n = NumbersList(q.Ask.Substring(0, q.Ask.IndexOf("Determine"))); c = Measure(q.Reply.Model); Close(c.x, n[0], 1e-9, at + "centre x"); Close(c.y, n[1], 1e-9, at + "centre y"); Close(c.r, Math.Sqrt(Math.Pow(n[2] - n[0], 2) + Math.Pow(n[3] - n[1], 2)), 1e-9, at + "through T");
                c = Measure(Notation.Split(b.Q("Radius from the expanded form").Ask)[1]); Close(Expr.Read(b.Q("Radius from the expanded form").Reply.Model).Value, c.r, 1e-9, at + "radius from the expanded form");
                // Find the mistake: the first line that is not true for the points of the circle.
                q = b.Q("Find the mistake"); c = Measure(Notation.Split(q.Ask)[1]); int first = -1; for (int i = 0; i < 3 && first < 0; i++) { var line = Measure(q.Options[i].Trim('`')); if (Math.Abs(line.x - c.x) + Math.Abs(line.y - c.y) + Math.Abs(line.r - c.r) > 1e-6) first = i; } Is(q.Right == (first < 0 ? 3 : first), at + "the first mistake"); if (first < 0) { var last = NumbersIn(Notation.Split(q.Options[3])[1]); Is(last.x == -c.x && last.y == -c.y, at + "the last line is wrong"); }
                q = b.Q("Inside or outside a circle"); c = Measure(Notation.Split(q.Ask)[1]); var farm = NumbersIn(Notation.Split(q.Ask)[3].Substring(1)); bool inside = Math.Sqrt(Math.Pow(farm.x - c.x, 2) + Math.Pow(farm.y - c.y, 2)) < c.r; Is(q.Options[q.Right].StartsWith(inside ? "Yes" : "No"), at + "inside or outside");
                q = b.Q("Angle in a semicircle"); q.Show(); b.Wait(0.05); { (double x, double y) At(string name) { var spot = b.E.Scene.Signs.First(z => z.Visible && z.Text.StartsWith($"`{name}(")); return NumbersIn(spot.Text.Substring(2)); } var (P, Q) = (At("P"), At("Q")); var tap = b.E.Scene.Props.First(z => z.Model.Name == "AnalyticalTap").At; Close(Expr.Read(Notation.Split(q.Ask)[1]).Value, (tap.Z - P.y) / (tap.X - P.x), 1e-9, at + "PR"); Close(Expr.Read(q.Reply.Model).Value, (tap.Z - Q.y) / (tap.X - Q.x), 1e-9, at + "QR"); }
                q = b.Q("A circle that touches both axes"); q.Show(); b.Wait(0.05); int good = 0; double size = NumbersList(q.Ask)[0]; for (int x = -6; x <= 6; x++) for (int y = -4; y <= 5; y++) for (int k = 1; k <= 36; k += 1) { b.Set("a", x).Set("b", y).Set("r2", k); if (q.Check().Is == Judged.Right) { good++; Is(Math.Abs(x) == size && Math.Abs(y) == size && k == size * size && (x > 0) == q.Ask.Contains("x >") && (y > 0) == q.Ask.Contains("y >"), at + "touches both axes"); } } Is(good == 1, at + "one circle");
            }
        });
        yield return ("tangent-course: Show and Prove keep every name readable, and don't give the answer", () => ShowsAndProves("tangent-course", 40));
        yield return ("tangent-course: only the two tangents are accepted, and the table is right", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("tangent-course", seed); var s = b.E.Scene; string at = $"seed {seed}: "; (double x, double y) P(string name) => NumbersIn(s.Signs.First(q => q.Visible && q.Text.StartsWith($"`{name}(")).Text.Substring(2));
                b.Press("sail").Until(() => b.E.Message.Contains("cuts the circle"), 20); b.E.Record(); Is(b.E.Table.Rows.Count == 0, at + "the course to M is not safe");
                var M = P("M"); var ship = P("P"); double r = NumbersIn(b.Read("Radius `r`")).x, far = Math.Sqrt(Math.Pow(M.x - ship.x, 2) + Math.Pow(M.y - ship.y, 2));
                foreach (int side in new[] { 1, -1 })
                {
                    double best = Math.Asin(r / far) * 180 / Math.PI; b.Set("turn", side * (best + 5)).Press("sail").Until(() => b.E.Message.Contains("not the shortest"), 20);
                    int good = 0; double set = 0; for (double v = 0; v <= 80; v += 0.5) { b.Set("turn", side * v).Wait(0.02); if (b.Read("The course") == "touches the circle") { good++; set = v; } } Is(good == 1 && Math.Abs(set - best) < 0.4, at + $"{good} tangents on one side");
                    b.Set("turn", side * set).Press("sail").Until(() => b.E.Message.Contains("Record"), 20).Record(); var row = b.E.Table.Rows[b.E.Table.Rows.Count - 1]; var T = NumbersIn(row[1].Text);
                    Close(Math.Pow(T.x - M.x, 2) + Math.Pow(T.y - M.y, 2), r * r, 0.05, at + "T is on the circle"); double pt = Expr.Read(row[5].Text.Trim('`')).Value; Close(pt * pt, Math.Pow(T.x - ship.x, 2) + Math.Pow(T.y - ship.y, 2), 1e-6, at + "PT"); Close(pt * pt + r * r, far * far, 0.05, at + "Pythagoras");
                    Close(Expr.Read(row[2].Text.Trim('`')).Value, (T.y - M.y) / (T.x - M.x), 1e-6, at + "gradient of the radius"); Close(Expr.Read(row[3].Text.Trim('`')).Value, (T.y - ship.y) / (T.x - ship.x), 1e-6, at + "gradient of the course"); Close(Expr.Read(row[4].Text.Trim('`')).Value, -1, 1e-9, at + "product"); b.Press("next").Wait(0.05);
                }
                M = P("M"); var t = P("T"); b.Press("sail").Until(() => b.E.Message.Contains("Stop"), 20); int up = (int)Math.Round(-(t.x - M.x) * Math.Sign(t.y - M.y)), across = (int)Math.Abs(t.y - M.y); b.Set("up", up).Set("across", across).Press("sail").Until(() => b.E.Message.Contains("Record"), 20).Record();
                Is(b.E.Table.Rows[0][5].Text == b.E.Table.Rows[1][5].Text, at + "both tangents are equally long"); b.AnswerAll(); Is(b.E.Percent == 100, at + "100%");
            }
        });
        yield return ("tangent-course: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("tangent-course", seed); string at = $"seed {seed}: "; double Value(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                var parts = Notation.Split(b.Q("Equation of a tangent").Ask); var e = parts[1].Split('='); var left = Expr.Read(e[0]); double k = Expr.Read(e[1]).Value; double F(double x, double y) => left.At(n => n == "x" ? x : y) - k; var T = NumbersIn(parts[3].Substring(1)); var line = Expr.Read(b.Q("Equation of a tangent").Reply.Model.Split('=')[1]);
                Close(F(T.x, T.y), 0, 1e-9, at + "T is on the circle"); Close(line.At(_ => T.x), T.y, 1e-9, at + "the course goes through T"); foreach (double d in new[] { -3, -0.01, 0.01, 2 }) Is(F(T.x + d, line.At(_ => T.x + d)) > 0, at + "the course stays outside");
                parts = Notation.Split(b.Q("Length of a tangent").Ask); var P = NumbersIn(parts[1].Substring(1)); e = parts[3].Split('='); left = Expr.Read(e[0]); k = Expr.Read(e[1]).Value; double cx = -(F(1, 0) - F(-1, 0)) / 4, cy = -(F(0, 1) - F(0, -1)) / 4, r = Math.Sqrt(k), best = 9e9, length = 0;
                for (int i = 0; i < 7200; i++) { double w = i * Math.PI / 3600, x = cx + r * Math.Cos(w), y = cy + r * Math.Sin(w), dot = Math.Abs((x - cx) * (P.x - x) + (y - cy) * (P.y - y)); if (dot < best) { best = dot; length = Math.Sqrt((x - P.x) * (x - P.x) + (y - P.y) * (y - P.y)); } }
                Close(Value("Length of a tangent"), length, 0.01, at + "length of the tangent"); Close(Value("Two tangents from one point"), length, 0.01, at + "the other tangent"); Close(Value("Area of a kite"), length * r, 0.05, at + "area");
            }
        });
        yield return ("tangent-course: a wrong length still earns the marks that follow from it", () =>
        {
            var b = new Bench("tangent-course", 5); var q = b.Q("Length of a tangent"); q.Type("7"); q.Type("7"); Is(q.Closed && q.Got == 0, "wrong"); var ps = b.Q("Two tangents from one point"); ps.Type("7"); Is(ps.Got == 1 && ps.Codes[0] == "follow-through", ps.Feedback);
        });
        yield return ("two-circles: Show and Prove keep every name readable, and don't give the answer", () => ShowsAndProves("two-circles", 40));
        yield return ("two-circles: the blue wheel turns only when the circles have one common point", () =>
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("two-circles", seed); string at = $"seed {seed}: "; var wheels = b.E.Scene.Props.Where(p => p.Model.Name == "AnalyticalWheel").ToArray(); var (red, blue) = (wheels[0], wheels[1]);
                for (int round = 0; round < 3; round++)
                {
                    b.Wait(0.05); b.E.Record(); Is(b.E.Table.Rows.Count == round, at + "the start must not count"); string id = round < 2 ? "radius" : "place"; var good = new List<double>();
                    for (double v = round < 2 ? 0.5 : -7; v <= 7; v += 0.5)
                    {   // walk around the blue circle: how far is each point from M, compared with R?
                        b.Set(id, v).Wait(0.02); double least = 99, most = -99; for (int i = 0; i < 720; i++) { double w = i * Math.PI / 360, x = blue.At.X + blue.Scale * Math.Cos(w) - red.At.X, y = blue.At.Y + blue.Scale * Math.Sin(w) - red.At.Y, off = Math.Sqrt(x * x + y * y) - red.Scale; least = Math.Min(least, off); most = Math.Max(most, off); }
                        bool touches = round == 1 ? Math.Abs(most) < 1e-3 && least < 0 : Math.Abs(least) < 1e-3 && most > 0 && Math.Sqrt(Math.Pow(blue.At.X - red.At.X, 2) + Math.Pow(blue.At.Y - red.At.Y, 2)) > blue.Scale; double before = blue.Turn.Z; b.Press("start").Wait(0.5); bool turns = Math.Abs(blue.Turn.Z - before) > 3; Is(touches == turns, $"{at}task {round + 1}, {id} {v}: {b.E.Message}");
                        if (turns) good.Add(v); else Is(b.E.Message.Contains((round == 1 ? most > 0 : least < 0 || Math.Sqrt(Math.Pow(blue.At.X - red.At.X, 2) + Math.Pow(blue.At.Y - red.At.Y, 2)) < blue.Scale) ? "jam" : "gap"), $"{at}{b.E.Message}"); b.Press("start");
                    }
                    Is(good.Count >= 1 && good.Count <= 2, $"{at}task {round + 1} has {good.Count} answers"); b.Set(id, good[0]).Press("start").Wait(0.1).Record(); if (round < 2) b.Press("next");
                }
                b.AnswerAll(); Is(b.E.Percent == 100, at + "100%");
            }
        });
        yield return ("two-circles: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("two-circles", seed); string at = $"seed {seed}: "; double Value(string c) => Expr.Read(b.Q(c).Reply.Model).Value;
                (double x, double y, double r) Measure(string equation) { var e = equation.Split('='); Expr l = Expr.Read(e[0]), r = Expr.Read(e[1]); double F(double x, double y) => l.At(n => n == "x" ? x : y) - r.At(_ => 0); double cx = -(F(1, 0) - F(-1, 0)) / 4, cy = -(F(0, 1) - F(0, -1)) / 4; return (cx, cy, Math.Sqrt(-F(cx, cy))); }
                // How far the points of the second circle lie outside the first one.
                (double least, double most) Walk((double x, double y, double r) a, (double x, double y, double r) c) { double least = 99, most = -99; for (int i = 0; i < 3600; i++) { double w = i * Math.PI / 1800, off = Math.Sqrt(Math.Pow(c.x + c.r * Math.Cos(w) - a.x, 2) + Math.Pow(c.y + c.r * Math.Sin(w) - a.y, 2)) - a.r; least = Math.Min(least, off); most = Math.Max(most, off); } return (least, most); }
                var parts = Notation.Split(b.Q("Distance between the centres").Ask); var (A, B) = (Measure(parts[1]), Measure(parts[3])); Close(Value("Distance between the centres"), Math.Sqrt(Math.Pow(A.x - B.x, 2) + Math.Pow(A.y - B.y, 2)), 1e-9, at + "MN");
                var (least, most) = Walk(A, B); int kind = Math.Abs(least) < 1e-3 ? 0 : Math.Abs(most) < 1e-3 ? 1 : least < 0 && most > 0 ? 2 : 3; Is(b.Q("Position of two circles").Right == kind, $"{at}{least} {most}");
                var q = b.Q("Radius of a circle that touches"); parts = Notation.Split(q.Ask); A = Measure(parts[1]); var N = NumbersIn(parts[3].Substring(1)); (least, most) = Walk(A, (N.x, N.y, Value(q.Concept))); Close(q.Ask.Contains("INSIDE") ? most : least, 0, 1e-3, at + "touches"); Is(q.Ask.Contains("INSIDE") ? least < 0 : most > 0, at + "from the right side");
                q = b.Q("Values of r for which circles cut"); var n = NumbersList(q.Ask); var line = NumberLine.Read(q.Reply.Model); for (double r = 0.13; r < 11; r += 0.31) { (least, most) = Walk((n[0], n[1], n[2]), (n[3], n[4], r)); Is(line.Has(r) == (least < 0 && most > 0), $"{at}r = {r}"); }
                q = b.Q("Where a line cuts a circle"); parts = Notation.Split(q.Ask); var belt = Expr.Read(parts[1].Split('=')[1]); A = Measure(parts[3]); var xs = NumbersList(q.Reply.Model); Is(Math.Abs(xs[0] - xs[1]) > 0.5, at + "two points"); foreach (double x in xs) Close(Math.Pow(x - A.x, 2) + Math.Pow(belt.At(_ => x) - A.y, 2), A.r * A.r, 1e-9, at + "on the circle and on the belt");
            }
        });
        yield return ("triangle-lines: Show and Prove keep every name readable, and don't give the answer", () => ShowsAndProves("triangle-lines", 40));
        yield return ("triangle-lines: each task has one place for D, found by measuring", () =>
        {
            for (int seed = 1; seed <= 80; seed++)
            {
                var b = new Bench("triangle-lines", seed); var s = b.E.Scene; string at = $"seed {seed}: "; (double x, double y) P(string name) => NumbersIn(s.Signs.First(q => q.Visible && q.Text.StartsWith($"`{name}(")).Text.Substring(2)); var plane = s.Planes[0];
                for (int task = 0; task < 3; task++)
                {
                    b.Wait(0.05); b.E.Record(); Is(b.E.Table.Rows.Count == task, at + "the start must not count"); var (A, B, C) = (P("A"), P("B"), P("C")); var slide = (LabSlider)b.E.Controls.First(c => c.Id == "slide"); double best = 9e9, place = -1;
                    for (double v = 0; v <= slide.Max; v++)
                    {
                        b.Set("slide", v).Wait(0.02); var d = plane.Of(s.Handles[0].At); double off = task == 0 ? Math.Abs(Tri(A, B, d) - Tri(A, d, C)) : task == 1 ? Math.Sqrt(Math.Pow(A.x - d.x, 2) + Math.Pow(A.y - d.y, 2)) : Math.Abs(NumbersIn(b.Read("From E to B")).x - NumbersIn(b.Read("From E to C")).x); if (off < best - 1e-9) { best = off; place = v; }
                    }
                    b.Set("slide", place == 0 ? 1 : place - 1); b.E.Record(); Is(b.E.Table.Rows.Count == task, at + "one step away is wrong"); b.Set("slide", place).Wait(0.02).Record(); if (task == 1) Is(b.Read("Angle at D") == "90°", at + b.Read("Angle at D"));
                    var row = b.E.Table.Rows[task]; var D = NumbersIn(row[1].Text); var line = Expr.Read(row[2].Text.Trim('`').Split('=')[1]); if (row[2].Text.Contains("y =")) { Close(line.At(_ => D.x), D.y, 1e-9, at + "D is on the line"); if (task < 2) Close(line.At(_ => A.x), A.y, 1e-9, at + "A is on the line"); } if (task < 2) b.Press("next");
                }
                b.AnswerAll(); Is(b.E.Percent == 100, at + "100%");
            }
            double Tri((double x, double y) p, (double x, double y) q, (double x, double y) r) => Math.Abs((q.x - p.x) * (r.y - p.y) - (r.x - p.x) * (q.y - p.y)) / 2;
        });
        yield return ("triangle-lines: the equations are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("triangle-lines", seed); string at = $"seed {seed}: "; var n = NumbersList(b.Q("Equation of a median").Ask); Func<double, double> Line(string c) { var e = Expr.Read(b.Q(c).Reply.Model.Split('=')[1]); return x => e.At(_ => x); } double D(double x, double y, double u, double v) => Math.Sqrt((x - u) * (x - u) + (y - v) * (y - v));
                var median = Line("Equation of a median"); Close(median(n[0]), n[1], 1e-9, at + "P is on the median"); Close(median((n[2] + n[4]) / 2), (n[3] + n[5]) / 2, 1e-9, at + "so is the midpoint");
                var altitude = Line("Equation of an altitude"); Close(altitude(n[0]), n[1], 1e-9, at + "P is on the altitude"); double best = 9e9, bx = 0, by = 0; for (int i = 0; i <= 20000; i++) { double t = i / 20000.0, x = n[2] + (n[4] - n[2]) * t, y = n[3] + (n[5] - n[3]) * t, d = D(x, y, n[0], n[1]); if (d < best) { best = d; bx = x; by = y; } } Close(altitude(bx), by, 0.02, at + "the altitude goes through the nearest point of QR");
                var bisector = Line("Equation of a perpendicular bisector"); foreach (double x in new[] { -4, 0.3, 5 }) Close(D(x, bisector(x), n[2], n[3]), D(x, bisector(x), n[4], n[5]), 1e-9, at + "equally far from Q and R");
                var q = b.Q("Horizontal and vertical lines"); var m = NumbersList(q.Ask); var gap = q.Gaps.All[1]; Is(gap.Options[gap.Right] == $"`y = {Exact.Num(m[1])}`" && m[1] == m[3], at + "the level line");
            }
        });
        //NEXT
    }

    /// <summary>Presses Show, answers, and presses Prove for every question, on a wide screen and on a phone.</summary>
    static void ShowsAndProves(string id, int seeds)
    {
        for (int seed = 1; seed <= seeds; seed++)
        {
            var b = new Bench(id, seed); var e = b.E;
            void See(string when) { b.Wait(0.4); Whole(e, when); NamesApart(e, when); MathsText(when, e.Message); }
            foreach (var q in e.Questions)
            {
                if (q.Show != null) { q.Show(); See($"seed {seed}, Show for '{q.Concept}'"); if (q.Reply != null && q.Reply.Model.Length > 3) foreach (var s in e.Scene.Signs) Is(!s.Visible || !s.Text.Contains(q.Reply.Model), $"{id} seed {seed}: the scene gives the answer to '{q.Concept}': {s.Text}"); if (q.Reply != null && q.Reply.Model.Length > 3) { Is(!e.Message.Contains(q.Reply.Model) && !(e.Formula?.Invoke() ?? "").Contains(q.Reply.Model), $"{id} seed {seed}: the message or formula gives the answer to '{q.Concept}'"); foreach (var r in e.Readings) Is(!r.Value().Contains(q.Reply.Model), $"{id} seed {seed}: a reading gives the answer to '{q.Concept}'"); } }
                Bench.Answer(q); Is(q.Got == q.Marks, $"{id} seed {seed}: {q.Concept}"); if (q.Prove != null) { q.Prove(); See($"seed {seed}, Prove for '{q.Concept}'"); }
            }
        }
    }
}
