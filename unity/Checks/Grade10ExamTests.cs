// Tests of the Grade 10 exam problems. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The model answer and every slip: right and wrong, for every question with a reply.</summary>
    static void ModelsAndSlips(Bench b, string at)
    {
        foreach (var q in b.E.Questions.Where(q => q.Reply != null))
        {
            Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, at + q.Number + " " + q.Concept + ": the model answer is right");
            foreach (var s in q.Slips) Is(q.Reply.Judge(s.Typed()).Is == Judged.Wrong, at + q.Number + " " + q.Concept + ": slip " + s.Code + " is marked wrong");
        }
    }

    public static IEnumerable<(string, Action)> Grade10ExamProblems()
    {
        yield return ("exam-g10-trig-wave-board: q and a fit P and Q, and the count of solutions agrees with a finer search", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-trig-wave-board", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                Question Q(string n) => b.E.Questions.First(q => q.Number == n); double A(string n) => Expr.Read(Q(n).Reply.Model.Replace("−", "-")).Value; double D(double v) => v * Math.PI / 180;
                var pq = NumbersList(e.Problem[1].Split(new[] { "through" }, StringSplitOptions.None)[1].Replace("−", "-")); double q = A("1.1"), a = A("1.2");
                Close(a * Math.Cos(0) + q, pq[1], 1e-9, at + "P"); Close(a * Math.Cos(D(180)) + q, pq[3], 1e-9, at + "Q");
                Func<double, double> f = v => a * Math.Cos(D(v)) + q; int n = 0; double last = double.NaN;
                for (int i = 1; i < 360000; i++) { double v = i / 1000.0; if (Math.Abs(Math.Cos(D(v))) < 1e-6) { last = double.NaN; continue; } double d = f(v) - Math.Tan(D(v)); if (!double.IsNaN(last) && Math.Sign(d) != Math.Sign(last) && Math.Abs(d - last) < 1) n++; last = d; }
                Close(A("1.7"), n, 0, at + "1.7");
                var rng = NumbersList(Q("1.5").Reply.Model.Replace("−", "-")); Close(rng[0], q - a, 1e-9, at + "1.5"); Close(rng[1], q + a, 1e-9, at + "1.5");
                double down = NumbersList(Q("1.8").Ask)[0]; var h = Expr.Read(Q("1.8").Reply.Model.Split('=')[1].Replace("cos x", "*0")); Close(h.Value, q - down, 1e-9, at + "1.8");
            }
        });
        yield return ("exam-g10-measurement-grain-silo: the volumes and areas agree with the silo's lengths, worked out again here", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-measurement-grain-silo", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                Question Q(string n) => b.E.Questions.First(q => q.Number == n); double A(string n) => Expr.Read(Q(n).Reply.Model.Replace(",", ".")).Value; bool Near(double v, double w) => Math.Abs(v - w) <= 0.005 + 1e-9;
                var p0 = NumbersList(e.Problem[0]); double r = p0[0], h = p0[1], hr = NumbersList(e.Problem[1])[0], s = A("1.2"), pi = Math.PI;
                Close(s * s, r * r + hr * hr, 1e-9, at + "1.2"); Is(Near(A("1.1"), pi * r * r * h), at + "1.1"); Is(Near(A("1.3"), pi * r * s), at + "1.3"); Is(Near(A("1.4"), pi * r * r * hr / 3), at + "1.4");
                Is(Near(A("1.5"), pi * r * r * (h + hr / 3)), at + "1.5"); Is(Near(A("1.6"), 2 * pi * r * h + pi * r * s), at + "1.6");
                double k = NumbersList(Q("1.7").Ask)[0]; Close(A("1.7"), k * k * k, 0, at + "1.7"); double R = A("1.8"); Is(Math.Abs(4.0 / 3 * pi * R * R * R - pi * r * r * hr / 3) / (pi * r * r * hr / 3) < 0.01, at + "1.8");
            }
        });
        yield return ("exam-g10-analytical-town-map: the answers agree with the three places, worked out again here", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-analytical-town-map", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                Question Q(string n) => b.E.Questions.First(q => q.Number == n); double A(string n) => Expr.Read(Q(n).Reply.Model.Replace("√", "sqrt").Replace("−", "-")).Value;
                var v = NumbersList(e.Problem[0].Split(new[] { "100 m." }, StringSplitOptions.None)[1].Replace("−", "-")); double ax = v[0], ay = v[1], bx = v[2], by = v[3], cx = v[4], cy = v[5];
                Close(A("1.1"), Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)), 1e-9, at + "1.1"); var m = NumbersList(Q("1.2").Reply.Model.Replace("−", "-")); Close(m[0], (ax + cx) / 2, 1e-9, at + "1.2 x"); Close(m[1], (ay + cy) / 2, 1e-9, at + "1.2 y");
                Close(A("1.3"), (by - ay) / (bx - ax), 1e-9, at + "1.3"); Close((by - ay) / (bx - ax) * (cy - by) / (cx - bx), -1, 1e-9, at + "1.4 a right angle"); Close(A("1.4"), -1, 0, at + "1.4");
                Close(A("1.5"), Math.Abs((bx - ax) * (cy - ay) - (cx - ax) * (by - ay)) / 2, 1e-9, at + "1.5");
                var d = NumbersList(Q("1.6").Reply.Model.Replace("−", "-")); Close(d[0] - ax, cx - bx, 1e-9, at + "1.6 AD = BC"); Close(d[1] - ay, cy - by, 1e-9, at + "1.6");
                double py = NumbersList(e.Problem[2].Replace("−", "-").Split('k')[1])[0], k = A("1.7"); Close((py - ay) * (bx - ax), (by - ay) * (k - ax), 1e-9, at + "1.7 on the line AB");
            }
        });
        yield return ("exam-g10-statistics-running-times: the summaries agree with the marks and the table, worked out again here", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-statistics-running-times", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                Question Q(string n) => b.E.Questions.First(q => q.Number == n); double A(string n) => Expr.Read(Q(n).Reply.Model.Replace(",", ".")).Value;
                var marks = NumbersList(e.Problem[0].Split(':')[1]).Select(v => (int)v).ToList(); Is(marks.Count == 15, at + "15 marks"); var s = marks.OrderBy(v => v).ToList();
                Is(Math.Abs(A("1.1") - marks.Average()) <= 0.005, at + "1.1"); Close(A("1.2"), s[7], 0, at + "1.2"); Close(A("1.3"), s.Skip(8).Take(7).ElementAt(3) - s.Take(7).ElementAt(3), 0, at + "1.3 quartiles are the medians of the halves"); Close(A("1.4"), s[14] - s[0], 0, at + "1.4");
                double newMean = NumbersList(e.Problem[1].Replace("16th", "").Replace("16 marks", ""))[0]; Close((marks.Sum() + A("1.5")) / 16, newMean, 1e-9, at + "1.5");
                var t = NumbersList(e.Problem[2]); int n = (int)t[0]; var f = Enumerable.Range(0, 5).Select(i => t[3 + 3 * i]).ToList(); Close(f.Sum(), n, 0, at + "the table adds up");
                Is(Math.Abs(A("1.6") - Enumerable.Range(0, 5).Sum(i => f[i] * (10 * i + 5)) / n) <= 0.005, at + "1.6");
                int modal = f.IndexOf(f.Max()); Is(NumbersList(Q("1.7").Reply.Model)[0] == 10 * modal, at + "1.7");
                double cum = 0; int med = 0; for (int i = 0; i < 5; i++) { cum += f[i]; if (cum >= (n + 1) / 2.0) { med = i; break; } } Is(NumbersList(Q("1.8").Reply.Model)[0] == 10 * med, at + "1.8");
            }
        });
        yield return ("exam-g10-euclid-shade-frame: x makes DE half of BC, the angles follow the parallel lines, and the reasons are the accepted ones", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-euclid-shade-frame", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                Question Q(string n) => b.E.Questions.First(q => q.Number == n); double A(string n) => Expr.Read(Q(n).Reply.Model).Value;
                var parts = Notation.Split(e.Problem[1]); Expr de = Expr.Read(parts[1]), bc = Expr.Read(parts[3]); double x = A("1.2"); Close(2 * de.At(_ => x), bc.At(_ => x), 1e-9, at + "1.2"); Is(de.At(_ => x) > 0, at + "a real bar");
                var p2 = NumbersList(e.Problem[2].Replace("°", " ")); double angB = p2[0], angC = p2[1], ab = p2[2], ac = p2[3]; Is(angB + angC < 140, at + "angle A at least 40°");
                Close(A("1.5"), angB, 0, at + "1.5"); Close(A("1.6"), angC, 0, at + "1.6"); Close(A("1.7"), ab / 2, 1e-9, at + "1.7"); Close(A("1.8"), (ab + bc.At(_ => x) + ac) / 2, 1e-9, at + "1.8");
                Is(ab < bc.At(_ => x) + ac && ac < ab + bc.At(_ => x) && bc.At(_ => x) < ab + ac, at + "a real triangle");
                foreach (var (n, want) in new[] { ("1.1", EuclidReason.Midpt), ("1.3", EuclidReason.ThroughMidpt), ("1.4", EuclidReason.ConverseParmParallel) }) Is(Q(n).Options[Q(n).Right] == want && EuclidReason.Accepted(want), at + n + " right reason: " + Q(n).Options[Q(n).Right]);
            }
        });
        yield return ("exam-g10-trig-lighthouse-tide: the distances fit both angles of elevation, and the graph answers agree with the graphs", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-trig-lighthouse-tide", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                Question Q(string n) => b.E.Questions.First(q => q.Number == n); double A(string n) => Expr.Read(Q(n).Reply.Model.Replace(",", ".")).Value; double D(double v) => v * Math.PI / 180;
                var p0 = NumbersList(e.Problem[0]); double H = p0[0], al = p0[1], be = p0[2]; Is(be > al, at + "closer means steeper");
                Is(Math.Abs(Math.Atan(H / A("1.1")) * 180 / Math.PI - al) < 0.01, at + "1.1"); Is(Math.Abs(Math.Atan(H / A("1.2")) * 180 / Math.PI - be) < 0.01, at + "1.2"); Is(Math.Abs(A("1.3") - (A("1.1") - A("1.2"))) <= 0.0150001, at + "1.3");
                var m = System.Text.RegularExpressions.Regex.Match(e.Problem[1], @"f\(x\) = (\d) sin x ([-+]) 1`.*g\(x\) = (\d?)cos x"); Is(m.Success, at + "read the graphs");
                double a = double.Parse(m.Groups[1].Value), q = m.Groups[2].Value == "-" ? -1 : 1, bb = m.Groups[3].Value == "" ? 1 : double.Parse(m.Groups[3].Value);
                var fs = Enumerable.Range(0, 3601).Select(i => a * Math.Sin(D(i / 10.0)) + q).ToList(); Close(A("1.4"), (fs.Max() - fs.Min()) / 2, 1e-6, at + "1.4"); Close(A("1.8"), fs.Min(), 1e-6, at + "1.8");
                var rng = NumbersList(Q("1.5").Reply.Model.Replace("−", "-")); Close(rng[0], fs.Min(), 1e-6, at + "1.5 low"); Close(rng[1], fs.Max(), 1e-6, at + "1.5 high");
                var neg = NumbersList(Q("1.7").Reply.Model); for (int v = 0; v <= 360; v += 5) { if (v == 90 || v == 270) continue; Is((bb * Math.Cos(D(v)) < 0) == (v > neg[0] && v < neg[1]), at + "1.7 at " + v); }
                Close(bb * Math.Cos(D(A("1.6"))), bb, 1e-9, at + "1.6 one whole wave");
            }
        });
        yield return ("exam-g10-trig-school-ramp: the sides, angles and ratios agree with the ramp and the drone in the problem", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-trig-school-ramp", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                Question Q(string n) => b.E.Questions.First(q => q.Number == n); double A(string n) => Expr.Read(Q(n).Reply.Model.Replace(",", ".")).Value; double D(double v) => v * Math.PI / 180;
                var p0 = NumbersList(e.Problem[0]); double h = p0[0], a = p0[1], r = A("1.1"); Close(r * r, a * a + h * h, 1e-9, at + "1.1"); Close(A("1.2"), r / h, 1e-9, at + "1.2"); Close(A("1.3"), Math.Round(Math.Atan(h / a) * 180 / Math.PI, 2), 1e-9, at + "1.3");
                var special = new Dictionary<string, double> { ["2 sin 30° + tan^2 60°"] = 4, ["cos 60° xx tan 45° + sin^2 45°"] = 1, ["tan 30° xx sin 60° - cos^2 30°"] = -0.25, ["4 sin 45° xx cos 45° - tan 45°"] = 1 };
                Close(A("1.4"), special[Notation.Split(Q("1.4").Ask)[1]], 1e-9, at + "1.4");
                Is(Math.Abs(2 * Math.Sin(D(30)) + Math.Pow(Math.Tan(D(60)), 2) - 4) + Math.Abs(Math.Cos(D(60)) + 0.5 - 1) + Math.Abs(Math.Tan(D(30)) * Math.Sin(D(60)) - 0.75 + 0.25) + Math.Abs(4 * Math.Sin(D(45)) * Math.Cos(D(45)) - 2) < 1e-9, "the table of special angles");
                var m = System.Text.RegularExpressions.Regex.Match(Q("1.5").Ask.Replace(",", "."), @"theta \+ (\d+)°\) = ([\d.]+)"); Is(m.Success, at + "read 1.5: " + Q("1.5").Ask); double sh = double.Parse(m.Groups[1].Value), rhs = double.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture), t5 = A("1.5");
                Is(Math.Abs(2 * Math.Sin(D(t5 + sh)) - rhs) < 0.001 && t5 > 0 && t5 < 90, at + "1.5 solves the equation");
                var p1 = NumbersList(e.Problem[1].Replace("−", "-")); double px = p1[0], pr = p1[1], k = A("1.6"); Close(px * px + k * k, pr * pr, 1e-9, at + "1.6");
                double py = e.Problem[1].Contains("−k") ? -k : k; Is(px < 0 || py < 0, at + "past 90°"); Close(A("1.7"), px / pr + py / px, 1e-9, at + "1.7");
                var m8 = System.Text.RegularExpressions.Regex.Match(Q("1.8").Ask, @"(\d+) sec x [-−] (\d+) = (\d+)"); Close(double.Parse(m8.Groups[1].Value) / Math.Cos(D(A("1.8"))) - double.Parse(m8.Groups[2].Value), double.Parse(m8.Groups[3].Value), 1e-9, at + "1.8");
            }
        });
        yield return ("exam-g10-probability-clubs-venn: the Venn diagram adds up, and every probability agrees with the numbers in the problem", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-probability-clubs-venn", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                double A(string n) { var m = b.E.Questions.First(q => q.Number == n).Reply.Model.Replace(",", "."); return Expr.Read(m).Value; }
                var p0 = NumbersList(e.Problem[0]); double N = p0[1], S = p0[2], C = p0[3], none = p0[4], x = A("1.1"); Is(p0[0] == 10, at + "Grade 10");
                Close(S - x + x + C - x + none, N, 1e-9, at + "1.1 adds up"); Is(x > 0 && x < Math.Min(S, C), at + "1.1 inside both");
                Close(A("1.2"), (S - x) / N, 1e-9, at + "1.2"); Close(A("1.3"), (S + C - x) / N, 1e-9, at + "1.3"); Close(A("1.4"), none / N, 1e-9, at + "1.4"); Close(A("1.3") + A("1.4"), 1, 1e-9, at + "complement");
                var p1 = NumbersList(e.Problem[1]); Close(p1[0] + p1[1] - p1[2], A("1.5"), 1e-9, at + "1.5"); Close(A("1.6"), 1 - p1[1], 1e-9, at + "1.6");
                var p2 = NumbersList(e.Problem[2]); Close(A("1.7"), p2[1] / p2[0], 1e-9, at + "1.7"); Close(A("1.8"), p2[1] / p2[0] * 300, 1e-9, at + "1.8");
            }
        });
        yield return ("exam-g10-finance-savings-plan: every amount follows from the numbers in the problem, worked out again here", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-finance-savings-plan", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                double A(string n) => double.Parse(System.Text.RegularExpressions.Regex.Replace(b.E.Questions.First(q => q.Number == n).Reply.Model, @"[^0-9,\-]", "").Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);
                double C(double v) => (double)Math.Round((decimal)v, 2, MidpointRounding.AwayFromZero);
                var p0 = NumbersList(e.Problem[0].Replace("R", " ")); double P = p0[0], n = p0[1], i = p0[2] / 100;
                Close(A("1.1"), C(P * (1 + i * n)), 1e-9, at + "1.1"); Close(A("1.2"), C(P * Math.Pow(1 + i, n)), 1e-9, at + "1.2"); Close(A("1.3"), C(P * Math.Pow(1 + i, n)) - C(P * (1 + i * n)), 1e-9, at + "1.3");
                var p1 = NumbersList(e.Problem[1].Replace("R", " ")); double L = p1[0], r = p1[2] / 100; Is(p1[1] == 15 && p1[3] == 2, at + "read the laptop");
                Close(A("1.4"), C(L * 0.85 * (1 + r * 2) / 24), 0.0100001, at + "1.4");
                var p2 = NumbersList(e.Problem[2].Replace("R", " ").Replace("€", " ")); Close(A("1.5"), C(p2[0] * Math.Pow(1 + p2[1] / 100, double.Parse(System.Text.RegularExpressions.Regex.Match(b.E.Questions.First(q => q.Number == "1.5").Ask, @"in (\d+) years").Groups[1].Value))), 1e-9, at + "1.5");
                Close(A("1.6"), C(p2[2] * p2[4]), 1e-9, at + "1.6"); Is(p2[3] == 1, at + "one euro");
                var p7 = NumbersList(b.E.Questions.First(q => q.Number == "1.7").Ask.Replace("R", " ")); Close(p7[0] * (1 + A("1.7") / 100 * p7[1]), p7[2], 1e-6, at + "1.7");
            }
        });
        yield return ("exam-g10-functions-club-logo: the graphs pass through D and P, and every answer agrees with them", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-functions-club-logo", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                Reply R(string n) => b.E.Questions.First(q => q.Number == n).Reply; double A(string n) => Expr.Read(R(n).Model.Split('=').Last()).Value;
                var m = System.Text.RegularExpressions.Regex.Match(e.Problem[1].Replace("−", "-"), @"g\(x\) = (\d+)\^x ([-+]) (\d+)`.*D\((-?\d+) ; (-?\d+)\)"); Is(m.Success, at + "read the problem");
                double bb = double.Parse(m.Groups[1].Value), c = (m.Groups[2].Value == "-" ? -1 : 1) * double.Parse(m.Groups[3].Value), dx = double.Parse(m.Groups[4].Value), dy = double.Parse(m.Groups[5].Value), k = A("1.5");
                Func<double, double> g = x => Math.Pow(bb, x) + c, f = x => k / x + c; Close(f(dx), dy, 1e-9, at + "D on f");
                var y0 = NumbersList(R("1.1").Model); Close(g(0), y0[1], 1e-9, at + "1.1"); Close(A("1.2"), c, 1e-9, at + "1.2"); Is(R("1.3").Model.Replace(" ", "") == $"y>{c}", at + "1.3");
                var px = NumbersList(R("1.4").Model)[0]; Close(g(px), 0, 1e-9, at + "1.4"); Close(f(NumbersList(R("1.6").Model)[0]), 0, 1e-9, at + "1.6");
                for (double x = -4.75; x <= 4.75; x += 0.25) { if (Math.Abs(x) < 1e-9 || Math.Abs(x - px) < 1e-9) continue; bool inside = x > 0 && x < px; Is(inside == (f(x) > g(x)), at + "1.7 at " + x); }
                var axis = Expr.Read(R("1.8").Model.Split('=')[1]); for (double x = 0.5; x <= 4; x += 0.5) { double y = f(x), fx = y - c, fy = x + c; Close(f(fx), fy, 1e-9, at + "1.8 folds f onto itself"); Close(axis.At(_ => 1) - axis.At(_ => 0), 1, 1e-9, at + "1.8 gradient"); }
            }
        });
        yield return ("exam-g10-functions-skate-bowl: the graphs pass through the named points, and every answer agrees with them", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-functions-skate-bowl", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                Reply R(string n) => b.E.Questions.First(q => q.Number == n).Reply; double A(string n) => Expr.Read(R(n).Model.Split('=').Last()).Value;
                double q = A("1.1"), a = A("1.2"); Func<double, double> f = x => a * x * x + q; var pts = NumbersList(e.Problem[1].Replace("−", "-").Split(new[] { "at A" }, StringSplitOptions.None)[1]); double p = -pts[0];
                Close(f(-p), 0, 1e-9, at + "A"); Close(f(p), 0, 1e-9, at + "C"); Close(f(pts[4]), pts[5], 1e-9, at + "E");
                var g = Expr.Read(R("1.4").Model.Split('=')[1]); Close(g.At(_ => -p), 0, 1e-9, at + "g at A"); Close(g.At(_ => 0), q, 1e-9, at + "g at B");
                for (double x = -p - 3; x <= p + 3; x += 0.25) { bool inside = x >= -p - 1e-9 && x <= 1e-9; Is(inside == (g.At(_ => x) >= f(x) - 1e-9), at + "1.5 at " + x); }
                double t = NumbersList(b.E.Questions.First(qq => qq.Number == "1.6").Ask.Replace("−", "-"))[0]; Close(A("1.6"), g.At(_ => t) - f(t), 1e-9, at + "1.6");
                var h = Expr.Read(R("1.7").Model.Split('=')[1]); for (double x = -3; x <= 3; x += 0.5) Close(h.At(_ => x), -f(x), 1e-9, at + "1.7");
                Is(R("1.8").Model.Replace(" ", "") == $"k<{q}", at + "1.8 below the turning point");
            }
        });
        yield return ("exam-g10-patterns-tile-path: the tiles on the board follow the formula, and every answer agrees with them", () =>
        {
            for (int seed = 1; seed <= 200; seed++)
            {
                var b = new Bench("exam-g10-patterns-tile-path", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                var things = (System.Collections.IEnumerable)typeof(Plane).GetField("things", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(b.E.Scene.Planes[0]);
                int Grey(int n) { b.Set("stage", n); b.Wait(0.02); return things.OfType<Outline>().Count(o => o.Visible && o.Inside == "94A3B8"); }
                int g1 = Grey(1), g2 = Grey(2); var given = NumbersList(e.Problem[2]); Is(given[1] == g1 && given[3] == g2, at + "the stages in the words are the stages on the board");
                Func<double, double> T = n => g1 + (n - 1) * (g2 - g1); Is(Grey(5) == T(5), at + "linear on the board");
                double A(string n) => Expr.Read(b.E.Questions.First(q => q.Number == n).Reply.Model.Split('=').Last()).Value; double N(string n) => NumbersList(b.E.Questions.First(q => q.Number == n).Ask).Last();
                Close(A("1.1"), T(4), 0, at + "1.1"); var rule = Expr.Read(b.E.Questions.First(q => q.Number == "1.2").Reply.Model.Split('=')[1]); for (int n = 1; n <= 5; n++) Close(rule.At(_ => n), T(n), 1e-9, at + "1.2");
                Close(A("1.3"), T(N("1.3")), 0, at + "1.3"); Close(T(A("1.4")), N("1.4"), 0, at + "1.4"); double most = A("1.5"), stock = N("1.5"); Is(T(most) <= stock && T(most + 1) > stock, at + "1.5");
                var all = Expr.Read(b.E.Questions.First(q => q.Number == "1.6").Reply.Model); b.Set("stage", 3); b.Wait(0.02); Close(all.At(_ => 3), things.OfType<Outline>().Count(o => o.Visible && (o.Inside == "94A3B8" || o.Inside == "FFFFFF")), 0, at + "1.6");
            }
        });
        yield return ("exam-g10-equations-concert-tickets: every answer solves the equation or inequality in the problem", () =>
        {
            var rnd = new Random(9);
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("exam-g10-equations-concert-tickets", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                double A(string n) => Expr.Read(b.E.Questions.First(q => q.Number == n).Reply.Model.Split('=').Last()).Value; string Ask(string n) => b.E.Questions.First(q => q.Number == n).Ask;
                var p0 = NumbersList(e.Problem[0]); double gap = p0[0], area = p0[1], x = A("1.1"); Close(x * (x + gap), area, 1e-9, at + "the stage"); Is(x > 0, at + "a positive breadth");
                var p1 = NumbersList(e.Problem[1].Replace("R", " ")); double adult = p1[0], learner = p1[1], all = p1[2], taken = p1[3], a = A("1.2"); Close(adult * a + learner * (all - a), taken, 1e-9, at + "the money"); Is(a > 0 && a < all && a == Math.Round(a), at + "whole tickets");
                { var sides = Notation.Split(Ask("1.3")).Where((t, i) => i % 2 == 1 && t.Contains("=")).Last().Split('='); double v = A("1.3"); Close(Expr.Read(sides[0]).At(_ => v), Expr.Read(sides[1]).Value, 1e-9, at + "1.3"); }
                { var sides = Notation.Split(Ask("1.4")).Where((t, i) => i % 2 == 1 && t.Contains(">=")).First().Split(new[] { ">=" }, StringSplitOptions.None); Expr l = Expr.Read(sides[0]), r = Expr.Read(sides[1]); double end = NumbersList(b.E.Questions.First(q => q.Number == "1.4").Reply.Model)[0];
                  Is(l.At(_ => end) >= r.At(_ => end) - 1e-9 && l.At(_ => end - 0.3) > r.At(_ => end - 0.3) && !(l.At(_ => end + 0.3) >= r.At(_ => end + 0.3)), at + "1.4 turns at " + end); }
                { var m = System.Text.RegularExpressions.Regex.Match(Notation.Split(Ask("1.5"))[1].Replace("−", "-"), @"^(-?\d+) <= (.+) < (-?\d+)$"); var mid = Expr.Read(m.Groups[2].Value); int lo = int.Parse(m.Groups[1].Value), hi = int.Parse(m.Groups[3].Value);
                  Close(A("1.5"), Enumerable.Range(-60, 121).Count(v => lo <= mid.At(_ => v) && mid.At(_ => v) < hi), 0, at + "1.5"); }
                { var f = Expr.Read(Notation.Split(Ask("1.6")).Where((t, i) => i % 2 == 1 && t.StartsWith("y =")).First().Substring(3)); var g = Expr.Read(b.E.Questions.First(q => q.Number == "1.6").Reply.Model.Split('=')[1]);
                  for (int i = 0; i < 5; i++) { double y = rnd.NextDouble() * 40; Close(f.At(_ => g.At(_ => y)), y, 1e-9, at + "1.6"); } }
            }
        });
        yield return ("exam-g10-algebra-garden-plots: every answer equals the expression it comes from, at many points", () =>
        {
            var rnd = new Random(5);
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("exam-g10-algebra-garden-plots", seed); string at = $"seed {seed}: "; ModelsAndSlips(b, at); var e = (ExamProblem)b.E;
                string areaA = Notation.Split(e.Problem[1])[1].Replace(" m^2", ""); int m = int.Parse(System.Text.RegularExpressions.Regex.Match(e.Problem[1], @"square of (\d+) m by").Groups[1].Value);
                var pairs = new List<(string given, string number)> { (areaA, "1.1"), ($"x^2 - {m * m}", "1.2") };
                foreach (var n in new[] { "1.3", "1.4", "1.5", "1.6", "1.7" }) pairs.Add((Notation.Split(b.E.Questions.First(q => q.Number == n).Ask).Where((t, i) => i % 2 == 1).Last(), n));
                foreach (var (given, number) in pairs)
                {
                    var q = b.E.Questions.First(x => x.Number == number); var g = Expr.Read(given); var a = Expr.Read(q.Reply.Model);
                    for (int i = 0; i < 12; i++)
                    {
                        double x = rnd.NextDouble() * 6 + m + 0.37, y = rnd.NextDouble() * 4 - 2.1, u = rnd.NextDouble() * 3 + 0.2, v = rnd.NextDouble() * 3 - 1.4;
                        double Val(string name) => name == "x" ? x : name == "y" ? y : name == "a" ? u : v;
                        double want = g.At(Val), got = a.At(Val); Close(got, want, 1e-7 * Math.Max(1, Math.Abs(want)), at + number + " at x = " + x);
                    }
                }
                var r = b.E.Questions.First(q => q.Number == "1.8"); var c = NumbersList(Notation.Split(r.Ask)[1]); Close(Expr.Read(r.Reply.Model).Value, Math.Pow(c[0], 2.0 / 3), 1e-9, at + "1.8");
            }
        });
    }
}
