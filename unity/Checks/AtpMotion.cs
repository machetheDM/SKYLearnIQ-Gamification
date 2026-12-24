using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    const double AtpMotionG = 9.8;
    static double AtpMotionNumber(string text) { Is(Question.Read(System.Text.RegularExpressions.Regex.Match(text.Replace("\u00a0", ""), @"[−\-+]?\d+(,\d+)?").Value.Replace("+", ""), out double v), text); return v; }
    /// <summary>Every number in a text, without signs.</summary>
    static double[] AtpMotionNumbers(string text) => System.Text.RegularExpressions.Regex.Matches(text.Replace("\u00a0", ""), @"\d+(,\d+)?").Select(m => double.Parse(m.Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture)).ToArray();

    /// <summary>Launches a ball and waits until it lands.</summary>
    static void AtpMotionLaunch(Bench b, string motion, double speed, double height, string positive)
    {
        if (b.E.Controls.OfType<LabButton>().First(c => c.Id == "go").Caption.StartsWith("Set up")) b.Press("go");
        b.Pick("motion", motion).Pick("positive", positive).Set("height", height); if (motion != "Dropped") b.Set("speed", speed);
        b.Press("go").Until(() => b.E.Controls.First(c => c.Id == "look").Visible(), 30);
    }

    public static IEnumerable<(string, Action)> AtpMotion()
    {
        yield return ("projectile-equations: only the equation with the right signs fits, in all six cases", () =>
        {
            var b = new Bench("projectile-equations"); int rows = 0;
            foreach (string motion in new[] { "Dropped", "Thrown up", "Thrown down" })
                foreach (string positive in new[] { "Up", "Down" })
                {
                    AtpMotionLaunch(b, motion, 7, 15, positive); double s = positive == "Up" ? 1 : -1, v = motion == "Dropped" ? 0 : motion == "Thrown up" ? 7 * s : -7 * s;
                    foreach (string wrong in new[] { "+9,8 m·s⁻²", "−9,8 m·s⁻²" })
                    {
                        bool a = wrong[0] == (s > 0 ? '−' : '+');
                        b.Set("start", v + 1).Pick("sign", wrong).Press("test"); b.E.Record(); Is(b.E.Table.Rows.Count == rows, "a wrong starting velocity was accepted");
                        b.Set("start", v).Press("test"); b.E.Record(); if (a) rows++; Is(b.E.Table.Rows.Count == rows, $"{motion}, {positive}: {b.E.Message}");
                    }
                    var row = b.E.Table.Rows[rows - 1]; double t = row[4].Number;
                    Close(row[2].Number * t + row[3].Number * t * t / 2, row[5].Number, 0.12, "the equation reaches the ground at the time in the table");
                    Close(row[5].Number, -15 * s, 1e-9, "position of the ground");
                    // The large graphs belong together: gradient of position is velocity.
                    b.Pick("chart", "Position"); var y = b.E.Graph().Series[1].Points; b.Pick("chart", "Velocity"); var u = b.E.Graph().Series[1].Points;
                    int m = y.Count / 2; double slope = (y[m + 1].y - y[m - 1].y) / (y[m + 1].x - y[m - 1].x), at = u[0].y + (u[1].y - u[0].y) * y[m].x / u[1].x; Close(slope, at, 1e-6, "gradient");
                    Close(y.Last().y, (u[0].y + u[1].y) / 2 * u[1].x, 1e-6, "area");
                }
            Is(b.E.QuestionsOpen, "questions");
        });
        yield return ("projectile-equations: the answers by another way", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("projectile-equations", seed); var q = b.Q("Where the graph crosses the time axis"); double v = AtpMotionNumbers(q.Ask)[0]; Close(v - AtpMotionG * q.Answer(), 0, 1e-9, "v = 0");
                q = b.Q("Height from an area"); var n = AtpMotionNumbers(q.Ask); double first = n[0], last = n[2], t = n[3]; Close((last - first) / t, AtpMotionG, 0.01, "the graph has the gradient g"); Close(q.Answer(), first * t + AtpMotionG * t * t / 2, 0.02, "height");
                q = b.Q("Equation of a velocity–time graph"); Is(System.Text.RegularExpressions.Regex.IsMatch(q.Options[q.Right], @"^v = −\d − 9,8Δt$"), q.Options[q.Right]);
                Is(b.E.Total == 14, b.E.Total + " marks");
            }
        });
        yield return ("exam-energy-constant-speed: power, net work and the speed at the same power", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-energy-constant-speed", seed); double m = EnergyGiven(b, "kg"), v = EnergyGiven(b, "m·s⁻¹"), f = EnergyGiven(b, "N"), a = AtpMotionNumbers(((ExamProblem)b.E).Problem[1])[0] * Math.PI / 180;
                double level = EnergyQ(b, "1.2").Answer(), slope = EnergyQ(b, "1.4").Answer(), slow = EnergyQ(b, "1.7").Answer(); Is(b.E.Total == 22, "marks");
                // In one second the engine gives the energy that friction takes and the potential energy that the bakkie gains.
                Close(level, f * v, 1e-6, "level"); Close(slope, f * v + m * AtpMotionG * v * Math.Sin(a), 1e-6, "slope"); Close(level, (f + m * AtpMotionG * Math.Sin(a)) * slow, 1e-6, "same power"); Is(slope < 60000 && slow > 2, $"{slope} W, {slow} m/s");
                Is(b.Read("Power of the engine") == "?", "the power is hidden"); foreach (var q in b.E.Questions) Bench.Answer(q);
                double[] Work() => b.E.Scene.Signs.Where(s => s.Text.EndsWith(" kJ")).Select(s => AtpMotionNumber(s.Text)).ToArray();
                double Speed() => AtpMotionNumber(b.Read("Speed"));
                // The scene, for each way to drive: the net work since B is the change in kinetic energy.
                foreach (string way in new[] { "The same speed", "The same power", "More power" })
                {
                    b.Pick("way", way).Press("play"); EnergySettle(b); var w = Work(); Is(w.Length == 4, "four bars"); double ek = m * (Speed() * Speed() - v * v) / 2000;
                    Close(w[3], ek, 1.6 + Math.Abs(ek) * 0.01, way + ": net work"); Close(w[0] + w[1] + w[2], w[3], 1.6, way + ": sum");
                    Is(way == "The same speed" ? w[3] == 0 : way == "The same power" ? w[3] < 0 : w[3] > 0, way); Is(w[0] > 0 && w[1] < 0 && w[2] < 0, "signs");
                    if (way == "The same power") { Close(Speed(), slow, 0.0051, "final speed"); Close(AtpMotionNumber(b.Read("Power of the engine")) * 1000, level, 6, "power"); }
                    if (way == "The same speed") Close(AtpMotionNumber(b.Read("Power of the engine")) * 1000, slope, 6, "power on the slope");
                }
            }
        });
        yield return ("field-lines: the field, the force and the lines agree with Coulomb's law", () =>
        {
            var b = new Bench("field-lines", 3); double q = AtpMotionNumbers(b.E.DataSheet[3])[0]; Is(q >= 4 && q <= 8, "charge");
            string[] names = { "One +", "One −", "+ and −", "+ and +", "− and −", "Charged sphere" }; int sets = 0;
            foreach (string name in names)
            {
                // The charges in cm and nC, and the field in N/C from E = kQ/r².
                var set = name[0] == '+' || name[0] == '−' ? new[] { (x: -18.0, q: name[0] == '+' ? q : -q), (x: 18.0, q: name.EndsWith("+") ? q : -q) } : new[] { (x: 0.0, q: name == "One −" ? -q : q) };
                (double x, double y) E(double x, double y) { double ex = 0, ey = 0; foreach (var c in set) { double dx = x - c.x, dy = y, r = Math.Sqrt(dx * dx + dy * dy); double e = 9e9 * c.q * 1e-9 / (r * r * 1e-4); ex += e * dx / r; ey += e * dy / r; } return (ex, ey); }
                b.Pick("what", name); double radius = name == "Charged sphere" ? 10 : 3.6;
                foreach (var (x, y) in new[] { (16.0, 12.0), (-30.0, 8.0), (4.0, -14.0), (40.0, 20.0), (2.0, 16.0) })
                {
                    b.Set("across", x).Set("up", y).Wait(0.1); var e = E(x, y); double size = Math.Sqrt(e.x * e.x + e.y * e.y);
                    Close(AtpMotionNumber(b.Read("Field strength here")), size, 0.51, $"{name}: field at {x}, {y}"); Close(AtpMotionNumber(b.Read("Force on the test charge")), size * 1e-4, 0.0051, "F = qE");
                    b.Press("draw").Wait(1.5);
                    if (b.E.Controls.OfType<LabButton>().First(c => c.Id == "draw").Enabled() == false) throw new Exception("too few lines allowed");
                }
                // The first line that the learner drew: a tube of six points a ring. Its middle must follow the field everywhere.
                var p = b.E.Scene.Shapes.First(s => s.Colour == "DB2777").Points; var line = new List<(double x, double y)>();
                for (int k = 0; k + 17 < p.Length; k += 18) { double x = 0, y = 0; for (int j = 0; j < 6; j++) { x += p[k + 3 * j] / 6; y += p[k + 3 * j + 1] / 6; } if (line.Count > 0 && Math.Abs(x * 10 - line[^1].x) + Math.Abs((y - 3.35) * 10 - line[^1].y) > 4) break; line.Add((x * 10, (y - 3.35) * 10)); }
                Is(line.Count > 15, name + ": a line"); double Reach((double x, double y) at) => set.Min(c => Math.Sqrt((at.x - c.x) * (at.x - c.x) + at.y * at.y));
                for (int k = 1; k + 1 < line.Count - 2; k++)
                {
                    double tx = line[k + 1].x - line[k - 1].x, ty = line[k + 1].y - line[k - 1].y; var e = E(line[k].x, line[k].y); double cos = (tx * e.x + ty * e.y) / Math.Sqrt((tx * tx + ty * ty) * (e.x * e.x + e.y * e.y));
                    Is(cos > 0.99, $"{name}: the line leaves the field, cos = {cos}"); Is(Reach(line[k]) > radius - 0.01, "a line inside a charge");
                }
                bool starts = Math.Abs(Reach(line[0]) - radius) < 0.05; if (name == "+ and −") Is(!starts && Math.Abs(Reach(line[^1]) - radius) < 0.05, "this line comes in from far away and ends on the negative charge"); else if (name != "One −" && name != "− and −") Is(starts, name + ": the line starts on a positive charge"); else Is(!starts, "a line can't start on a negative charge");
                sets++;
            }
            Is(sets == 6, "six sets"); b.Pick("what", "Charged sphere").Set("up", 0); foreach (double x in new[] { 0.0, 4, 8 }) { b.Set("across", x).Wait(0.1); Is(b.Read("Field strength here").StartsWith("0 ") && b.Read("Force on the test charge").StartsWith("0 "), "a field inside the hollow sphere"); }
            b.Set("across", 20); double near = AtpMotionNumber(b.Read("Field strength here")); b.Set("across", 40); Close(near / 4, AtpMotionNumber(b.Read("Field strength here")), 0.6, "outside, as if from the centre");
            foreach (string same in new[] { "+ and +", "− and −" }) { b.Pick("what", same).Set("across", 0).Set("up", 0); Is(b.Read("Field strength here").StartsWith("0 "), "the point halfway"); Is(!b.E.Controls.OfType<LabButton>().First(c => c.Id == "draw").Enabled(), "no line where there is no field"); }
        });
        yield return ("field-lines: the right drawing is the two positive charges with outward lines", () =>
        {
            var places = new HashSet<int>();
            for (int seed = 1; seed <= 20; seed++)
            {
                var b = new Bench("field-lines", seed); var q = b.Q("Find the correct drawing"); places.Add(q.Right); b.Pick("view", "Check drawings"); Is(b.E.Total == 11, "marks");
                for (int i = 0; i < 4; i++)
                {
                    b.Pick("sheet", "ABCD"[i].ToString()).Wait(0.1); string words = b.E.Scene.Signs.First(s => s.Visible && s.Text.StartsWith("Drawing")).Text;
                    Is(words.EndsWith("two positive charges") == (i == q.Right), $"{seed}: {words}"); if (words.Contains("a positive and a negative")) Is(b.Q("Why lines never cross").Ask.Contains("drawing " + "ABCD"[i]), "the crossed drawing");
                }
            }
            Is(places.Count == 4, "the right drawing is always in the same place");
        });
        yield return ("machines-at-work: AC, DC, and what each part does", () =>
        {
            foreach (var (name, ac, generator, peak, most) in new[] { ("Power-station generator", true, true, 12.0, 3.0), ("Old car's dynamo", false, true, 12, 3), ("Cordless drill", false, false, 18, 10), ("Cooling fan of a car", false, false, 12, 8) })
            {
                var b = new Bench("machines-at-work").Pick("machine", name); double V() => AtpMotionNumber(b.Read("p.d.")); double I() => AtpMotionNumber(b.Read("Current"));
                double low = 99, high = -99; for (int k = 0; k < 300; k++) { b.Wait(0.02); double v = V(), i = I(); low = Math.Min(low, v); high = Math.Max(high, v); if (generator) Close(v, i * 4, 0.26, name + ": V = IR"); else Close(i, most, 1e-9, "current"); }
                Close(high, peak, 0.05, name + ": maximum"); Close(low, ac ? -peak : generator ? 0 : peak, 0.35, name + ": minimum");
                var g = b.E.Graph(); var u = g.Series[0].Points; var c = g.Series[1].Points; for (int k = 0; k < u.Count; k++) if (generator) Close(u[k].y, 4 * c[k].y, 1e-9, "in step"); Is(u.Any(p => p.y < -1) == ac, "only AC changes direction");
                if (generator) { int zeros = Enumerable.Range(1, u.Count - 1).Count(k => u[k].y <= 1e-9 && u[k - 1].y > 1e-9); Is(zeros == (ac ? 2 : 4), $"{name}: {zeros} falls to zero in 40 ms"); }
                // The hand rules: north is on top, and the top of the coil moves away from the viewer. The induced current in the top side runs to the left, and the current that drives a motor runs to the right.
                b.Press("open").Wait(3); int seen = 0, agree = 0;
                for (int k = 0; k < 200; k++)
                {
                    var was = b.E.Scene.Dots.Select(d => d.At).ToList(); double before = generator ? Math.Abs(V()) : 12; b.Wait(0.02); if (before < 8) continue;
                    foreach (var d in b.E.Scene.Dots.Where(d => d.At.Y > 2.3 + 0.55 && d.At.Y < 2.3 + 0.95 && Math.Abs(d.At.X) < 0.7)) { var o = was.OrderBy(w => (w - d.At).Length).First(); if ((o - d.At).Length > 0.12 || Math.Abs(d.At.X - o.X) < 1e-6) continue; seen++; if (d.At.X < o.X == generator) agree++; }
                }
                Is(seen > 40 && agree > seen * 0.97, $"{name}: the current in the top side, {agree} of {seen}");
                foreach (string part in new[] { "Coil", "Magnets", "Rings", "Brushes" })
                {
                    b.Pick("part", part).Press("take").Wait(3); double a = b.E.Scene.Props.First(p => p.Model.Name == "AtpMotionShaft").Turn.X; b.Wait(0.3); double z = b.E.Scene.Props.First(p => p.Model.Name == "AtpMotionShaft").Turn.X;
                    Is((Math.Abs(a - z) > 1) == generator, $"{name} without {part}: a generator's axle still turns and a motor's stops");
                    if (generator || part != "Magnets") Close(I(), 0, 1e-9, $"{name} without {part}: current"); else Is(b.Read("Current").StartsWith("more than"), "a motor without a field still has a current");
                    b.Press("take").Wait(2);
                }
                b.Pick("speed", "Half speed"); high = 0; for (int k = 0; k < 400; k++) { b.Wait(0.02); high = Math.Max(high, V()); } Close(high, peak / 2, 0.05, "half speed");
            }
            Is(new Bench("machines-at-work").E.Total == 12, "marks");
        });
    }
}
