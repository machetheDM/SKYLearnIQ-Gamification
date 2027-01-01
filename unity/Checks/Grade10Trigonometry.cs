// Tests of the Grade 10 Trigonometry activities. Test names start with the id.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Trigonometry()
    {
        const double D = Math.PI / 180;
        /// the angle from 0 to top where f(θ) comes closest to 0, searched in small steps
        static double Search(Func<double, double> f, double from, double to) { double best = from, size = double.MaxValue; for (double t = from + 1e-4; t < to; t += 0.0005) { double v = Math.Abs(f(t)); if (v < size) { size = v; best = t; } } return best; }
        yield return ("roof-truss-ratios: only the right angle records each roof, and the sides agree with the pitch", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("roof-truss-ratios", seed); string at = $"seed {seed}: ";
                for (int roof = 0; roof < 4; roof++)
                {
                    int found = 0;
                    for (int t = 5; t <= 85; t += 5)
                    {
                        b.Set("theta", t); b.Set("length", 6 + seed % 5); b.Wait(0.05); int n = b.E.Table.Rows.Count; b.E.Record();
                        double rise = double.Parse(b.Read("Rise BC").Split(' ')[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture), run = double.Parse(b.Read("Run AC").Split(' ')[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                        Close(Math.Atan2(rise, run) / D, b.E.Table.Rows.Count > n ? t : Math.Round(Math.Atan2(rise, run) / D), 0.6, at + "the sides give the pitch");
                        if (b.E.Table.Rows.Count > n)
                        {
                            found++; var row = b.E.Table.Rows[n]; string clue = row[0].Text;
                            bool fits = clue.Contains("half as long as the rafter") ? (clue.Contains("rise") ? Math.Abs(Math.Sin(t * D) - 0.5) < 1e-9 : Math.Abs(Math.Cos(t * D) - 0.5) < 1e-9)
                                : clue.Contains("as long as the run") ? Math.Abs(Math.Tan(t * D) - 1) < 1e-9 : Math.Abs(Math.Tan(t * D) - NumbersList(clue).Last()) < 0.005;
                            Is(fits, $"{at}{t}° fits the clue {clue}"); break;
                        }
                    }
                    Is(found == 1, at + "roof " + (roof + 1) + " can be set");
                }
                Is(b.E.Table.Rows.Count == 4, at + "four roofs");
            }
        });
        yield return ("roof-truss-ratios: the answers are right by another method", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("roof-truss-ratios", seed); string at = $"seed {seed}: "; double V(Question q) => Expr.Read(q.Reply.Model).Value;
                // a reciprocal ratio: the sides measured from the angle itself
                var one = b.Q("A reciprocal ratio from two sides"); var n = NumbersList(one.Ask); double ac = n[1], bc = n[2], a = Math.Atan2(bc, ac);
                string f = one.Ask.Contains("cosec") ? "cosec" : one.Ask.Contains("sec") ? "sec" : "cot";
                Close(V(one), f == "cosec" ? 1 / Math.Sin(a) : f == "sec" ? 1 / Math.Cos(a) : 1 / Math.Tan(a), 1e-9, at + "reciprocal");
                // special angles: the expression itself, read by the engine
                var two = b.Q("Special angles without a calculator"); Close(V(two), Expr.Read(Notation.Split(two.Ask)[1]).Value, 1e-9, at + two.Ask);
                foreach (var s in two.Slips) Is(Math.Abs(Expr.Read(s.Typed()).Value - V(two)) > 1e-6, at + "the slip is wrong");
                // a calculator
                var three = b.Q("Evaluate with a calculator"); var m = NumbersList(Notation.Split(three.Ask)[1]); Close(V(three), m[0] * Math.Cos(m[1] * D) - 1 / Math.Cos(m[2] * D), 0.005, at + "calculator");
                // one ratio from another: search the whole turn for the angle
                var four = b.Q("One ratio from another, with a sketch"); var k = NumbersList(Notation.Split(four.Ask)[1]); double cos = k[1] / k[0];
                string cond = Notation.Split(four.Ask)[3]; bool Holds(double t) => cond.Contains("sin") ? (Math.Sin(t * D) > 0) == cond.Contains(">") : (Math.Tan(t * D) > 0) == cond.Contains(">");
                var ts = Enumerable.Range(0, 3600000).Select(i => i / 10000.0).Where(t => Math.Abs(Math.Cos(t * D) - cos) < 2e-5 && Holds(t)).ToList(); Is(ts.Count > 0, at + "an angle exists");
                double t4 = ts[ts.Count / 2]; Close(V(four), Math.Sin(t4 * D) + Math.Tan(t4 * D), 2e-3, at + "sketch");
                // the equations: search 0° to 90°
                foreach (var c in new[] { "An equation for 0° to 90°", "An equation with a reciprocal ratio" })
                {
                    var q = b.Q(c); string eq = Notation.Split(q.Ask).Where((_, i) => i % 2 == 1).First(x => x.Contains("=")).Replace("theta", "x"); var lhs = Expr.Read(eq.Split('=')[0]); var rhs = Expr.Read(eq.Split('=')[1]);
                    double t = Search(x => lhs.At(_ => x) - rhs.At(_ => x), 0, 90); Close(V(q), t, 0.006, at + q.Ask);
                    foreach (var s in q.Slips) Is(Math.Abs(Expr.Read(s.Typed()).Value - t) > 0.004, at + "a slip is right: " + s.Code);
                }
                var seven = b.Q("sin 2θ is not 2 sin θ"); double t7 = NumbersList(seven.Ask)[0]; Is(seven.Options[seven.Right].Contains("!=") && Math.Abs(Math.Sin(2 * t7 * D) - 2 * Math.Sin(t7 * D)) > 0.03, at + "sin 2θ at " + t7 + " right " + seven.Right + " in " + seven.Ask);
            }
        });
    }
}

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10TwoDimensions()
    {
        const double D = Math.PI / 180;
        // the length x where the angle of a right triangle with the other side `side` reaches `angle`, found by walking along the ground
        static double Walk(double side, double angle) { double x = 0.001; while (Math.Atan2(side, x) / D > angle) x += 0.0005; return x; }
        yield return ("cliff-lookout: each round records only at the right place, and the boat is where the angle says", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var b = new Bench("cliff-lookout", seed); string at = $"seed {seed}: ";
                for (int r = 0; r < 3; r++)
                {
                    var m = NumbersList(b.E.Message.Substring(b.E.Message.IndexOf("Round"))); double high = m[2], angle = m[3];
                    b.Set("h", high); int ok = 0;
                    for (int x = 5; x <= 60; x++) { b.Set("d", x); b.Wait(0.02); int n = b.E.Table.Rows.Count; b.E.Record(); if (b.E.Table.Rows.Count > n) { ok++; Close(Math.Atan2(high, x) / D, angle, 0.6, at + "the recorded angle"); Close(Walk(high, angle), b.E.Table.Rows[n][4].Number, 0.01, at + "FB from the table"); break; } }
                    Is(ok == 1, at + "round " + (r + 1) + " can be done: " + b.E.Message);
                }
                Is(b.E.Table.Rows.Count == 3, at + "three rounds");
            }
        });
        yield return ("cliff-lookout: the answers agree with triangles measured by walking along the ground", () =>
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var b = new Bench("cliff-lookout", seed); string at = $"seed {seed}: "; double V(Question q) => Expr.Read(q.Reply.Model).Value;
                var q1 = b.Q("Depression equals elevation"); Is(q1.Options[q1.Right].StartsWith("They are alternate"), at + "alternate angles");
                var q2 = b.Q("Height from an angle of elevation"); var n = NumbersList(q2.Ask); double up = 0.001; while (Math.Atan2(up, n[0]) / D < n[1]) up += 0.0005; Close(V(q2), up, 0.006, at + "tower");
                var q3 = b.Q("Distance from an angle of depression"); n = NumbersList(q3.Ask); Close(V(q3), Walk(n[0], n[1]), 0.006, at + "boat");
                var q4 = b.Q("Two boats on the same side"); n = NumbersList(q4.Ask); Close(V(q4), Walk(n[0], n[2]) - Walk(n[0], n[1]), 0.01, at + "two boats");
                var q5 = b.Q("An angle from two sides"); n = NumbersList(q5.Ask); double t = 0; while (Math.Tan(t * D) < n[1] / n[0]) t += 0.0005; Close(V(q5), t, 0.006, at + "angle");
                var q6 = b.Q("Elevation and depression from one window"); n = NumbersList(q6.Ask); double road = Walk(n[0], n[1]), top = n[0]; while (Math.Atan2(top - n[0], road) / D < n[2]) top += 0.0005; Close(V(q6), top, 0.01, at + "building");
                var q7 = b.Q("A ladder against a wall"); n = NumbersList(q7.Ask); double len = n[0]; while (Math.Acos(n[0] / len) / D < n[1]) len += 0.0005; Close(V(q7), len, 0.006, at + "ladder");
                foreach (var q in new[] { q2, q3, q4, q5, q6, q7 }) foreach (var s in q.Slips) Is(Math.Abs(Expr.Read(s.Typed()).Value - V(q)) > 0.01, at + q.Concept + ": a slip is right");
            }
        });
    }
}
