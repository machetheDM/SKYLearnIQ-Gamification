using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    const double EnergyG = 9.8;

    /// <summary>Answers one question wrongly or rightly by its number, and returns it.</summary>
    static Question EnergyClose(Bench b, string number) { var q = b.E.Questions.First(x => x.Number == number); Bench.Answer(q); return q; }
    static Question EnergyQ(Bench b, string number) => b.E.Questions.First(x => x.Number == number);
    static Prop EnergyProp(Bench b, string model) => b.E.Scene.Props.First(p => p.Model.Name == model);
    /// <summary>The number in front of a unit in the problem's words, such as the mass in "a mass of 12 kg".</summary>
    static double EnergyGiven(Bench b, string unit, int which = 0)
    {
        var all = System.Text.RegularExpressions.Regex.Matches(string.Join(" ", ((ExamProblem)b.E).Problem).Replace("\u00a0", ""), @"(\d+(?:,\d+)?) " + unit + @"(?![\w·])");
        return double.Parse(all[which].Groups[1].Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
    }
    /// <summary>A reading as a number.</summary>
    static double EnergyRead(Bench b, string name) { Is(Question.Read(b.Read(name).Split(' ')[0], out double v), name + " reads " + b.Read(name)); return v; }
    /// <summary>Steps until the clock stops.</summary>
    static void EnergySettle(Bench b) { for (int i = 0; i < 12000 && b.E.Controls.OfType<LabButton>().First(c => c.Id == "play").Caption == "Pause"; i++) b.E.Step(0.02); }

    public static IEnumerable<(string, Action)> ExamEnergy()
    {
        yield return ("exam-energy-chute: the parcel stops where the energy equations say", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-energy-chute", seed); double m = EnergyGiven(b, "kg"), h = EnergyGiven(b, "m"), f = EnergyGiven(b, "N");
                Is(b.Read("Speed") == "?" && b.Read("Distance from B") == "?", "the readings are hidden before the questions are answered");
                double v = EnergyQ(b, "1.3").Answer(), d = EnergyQ(b, "1.5").Answer();
                Close(v * v / (2 * EnergyG), h, 1e-9, "height for this speed"); Close(d, v * v / 2 / (f / m), 1e-9, "distance from the deceleration"); Is(d > 3.8 && d < 6, "the parcel stops on the mat: " + d);
                foreach (var n in new[] { "1.3", "1.5" }) EnergyClose(b, n);
                b.Press("play"); EnergySettle(b); var parcel = EnergyProp(b, "EnergyParcel"); Close(parcel.At.X - -1.6, d, 1e-6, "where the parcel is"); Close(EnergyRead(b, "Distance from B"), d, 0.006, "distance on the scene");
                EnergyQ(b, "1.3").Prove(); b.Wait(0.1); Close(EnergyRead(b, "Speed"), v, 0.006, "speed at B"); Close(parcel.At.X, -1.6, 1e-6, "the parcel is at B");
                EnergyClose(b, "1.6").Prove(); EnergySettle(b); Close(parcel.At.X - -1.6, 0.6 * d, 1e-6, "a lower start gives a shorter distance");
                EnergyQ(b, "1.5").Show(); EnergySettle(b); Close(parcel.At.X - -1.6, d, 1e-6, "Show goes back to the first run");
            }
        });
        yield return ("exam-energy-rope-breaks: the motion obeys Newton's second law", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-energy-rope-breaks", seed); double m = EnergyGiven(b, "kg"), T = EnergyGiven(b, "N"), f = EnergyGiven(b, "N", 1), d = EnergyGiven(b, "m");
                double angle = double.Parse(System.Text.RegularExpressions.Regex.Match(string.Join(" ", ((ExamProblem)b.E).Problem), @"(\d+)°").Groups[1].Value), slope = EnergyG * Math.Sin(angle * Math.PI / 180);
                double a = (T - f) / m - slope, v = EnergyQ(b, "2.3").Answer(); Close(v, a * Math.Sqrt(2 * d / a), 1e-6, "speed from the acceleration"); Close(EnergyQ(b, "2.4").Answer(), T * d / Math.Sqrt(2 * d / a), 1e-6, "power from work and time");
                Is(m * slope > f * 1.5, "the crate can slide back"); Is(!b.E.Controls.First(c => c.Id == "look").Visible(), "the forces wait for question 2.2");
                EnergyClose(b, "2.2"); EnergyClose(b, "2.3"); EnergyQ(b, "2.3").Prove(); b.Wait(0.1); Close(EnergyRead(b, "Speed"), v, 0.006, "speed at C"); Close(EnergyRead(b, "Distance from A"), d, 0.006, "C");
                // Step through the motion and measure the acceleration in each part from where the crate is.
                b.Press("play"); var crate = EnergyProp(b, "EnergyCrate"); double cos = Math.Cos(angle * Math.PI / 180); double Place() => crate.At.X / cos; var s = new List<double>();
                for (int i = 0; i < 400; i++) { s.Add(Place()); b.E.Step(0.01); }
                int top = s.IndexOf(s.Max()); double Bend(int i) => (s[i + 4] - 2 * s[i + 2] + s[i]) / 0.0004;
                Close(Bend(top / 2), -(slope + f / m), 0.02, "acceleration from C to D"); Close(Bend(top + 40), -(slope - f / m), 0.02, "acceleration down the ramp"); Is(top > 20 && top + 60 < s.Count, "it turns at D");
                EnergySettle(b); Is(b.E.Graph() == null, "the graph waits for its question"); EnergyClose(b, "2.6"); Is(b.E.Graph() != null, "graph"); Is(EnergyRead(b, "Distance from A") < 2.2, "it passes B");
            }
        });
        yield return ("exam-energy-floor-pull: the pull gives the speed in the problem", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-energy-floor-pull", seed); double m = EnergyGiven(b, "kg"), f = EnergyGiven(b, "N"), d = EnergyGiven(b, "m"), v = EnergyGiven(b, "m·s⁻¹");
                double angle = double.Parse(System.Text.RegularExpressions.Regex.Match(string.Join(" ", ((ExamProblem)b.E).Problem), @"(\d+)°").Groups[1].Value) * Math.PI / 180, F = EnergyQ(b, "3.5").Answer();
                Close((F * Math.Cos(angle) - f) / m, v * v / (2 * d), 1e-9, "acceleration two ways"); double mu = f / (m * EnergyG - F * Math.Sin(angle)); Is(mu > 0.15 && mu < 0.3, "a sensible floor: " + mu);
                var crate = EnergyProp(b, "EnergyCrate"); double start = crate.At.X; b.Press("play"); double before = 0; for (int i = 0; i < 3000 && crate.At.X - start < d - 1e-9; i++) { before = crate.At.X; b.E.Step(0.002); }
                Close(crate.At.X - start, d, 1e-6, "B"); b.E.Step(0); EnergyClose(b, "3.5"); Close(EnergyRead(b, "Work done by F"), F * Math.Cos(angle) * d, 0.06, "work by F");
                // The rope must point along F.
                var man = EnergyProp(b, "Learner"); var hook = crate.Anchor("Hook"); var rope = b.E.Scene.Shapes.First(s => s.Colour == "3B2F20"); Close(rope.Turn.Z * Math.PI / 180, angle, 1e-9, "angle of the rope"); Is(man.At.X - hook.X > 0.6, "room for the feet");
                EnergyClose(b, "3.6").Prove(); double t = 0; b.E.Step(0.01); while (crate.At.X - start < d - 1e-9) { b.E.Step(0.01); t += 0.01; Is(t < 12, "the loaded crate still moves"); }
                Close(EnergyRead(b, "Work done by F"), F * Math.Cos(angle) * d, 0.06, "the same work with the bag"); Is(t > 2 * d / v, "but it takes longer");
            }
        });
        yield return ("exam-energy-ramp-down: the crate passes C only when the answer says so", () =>
        {
            int yes = 0;
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-energy-ramp-down", seed); double m = EnergyGiven(b, "kg"), F = EnergyGiven(b, "N"), f = EnergyGiven(b, "N", 1), ab = EnergyGiven(b, "m"), bc = EnergyGiven(b, "m", 1);
                double angle = double.Parse(System.Text.RegularExpressions.Regex.Match(string.Join(" ", ((ExamProblem)b.E).Problem), @"(\d+)°").Groups[1].Value) * Math.PI / 180;
                double v = Math.Sqrt(2 * F / m * ab), slow = f / m - EnergyG * Math.Sin(angle), stop = v * v / (2 * slow);
                Close(EnergyQ(b, "4.2").Answer(), m * v * v / 2, 1e-9, "kinetic energy at B"); Close(EnergyQ(b, "4.4").Answer(), stop, 1e-9, "distance from Newton's second law");
                bool pass = stop > bc; if (pass) yes++; Is(EnergyQ(b, "4.5").Options[EnergyQ(b, "4.5").Right] == (pass ? "Yes" : "No"), "the verdict"); Is(Math.Abs(stop / bc - 1) > 0.1, "not a close call: " + stop / bc);
                var crate = EnergyProp(b, "EnergyCrate"); b.Press("play"); EnergySettle(b); Is(crate.At.X < 1.2, "the scene must not show the end before the question");
                EnergyClose(b, "4.4"); EnergyClose(b, "4.5").Prove(); EnergySettle(b); Close((crate.At.X - 0.15) / Math.Cos(angle), stop, 1e-6, "where it stops"); Close(EnergyRead(b, "Distance from B, down the ramp"), stop, 0.006, "reading");
            }
            Is(yes > 2 && yes < 10, "both answers come up: " + yes + " of 12");
        });
        yield return ("exam-energy-unknown-mass: the mass fits the motion", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-energy-unknown-mass", seed); double v = EnergyGiven(b, "m·s⁻¹"), d1 = EnergyGiven(b, "m"), d2 = EnergyGiven(b, "m", 1), f1 = EnergyGiven(b, "N"), f2 = EnergyGiven(b, "N", 1), M = EnergyQ(b, "5.4").Answer();
                double angle = double.Parse(System.Text.RegularExpressions.Regex.Match(string.Join(" ", ((ExamProblem)b.E).Problem), @"(\d+)°").Groups[1].Value) * Math.PI / 180;
                double y2 = v * v - 2 * (f1 / M) * d1; Close(y2 / (2 * (EnergyG * Math.Sin(angle) + f2 / M)), d2, 1e-9, "distance up the ramp from the accelerations"); Is(Math.Abs(M - Math.Round(M)) < 0.03, "about a whole number of kilograms: " + M);
                var q = EnergyQ(b, "5.3"); var n = System.Text.RegularExpressions.Regex.Match(q.Options[q.Right].Replace("\u00a0", ""), @"= ([\d,]+) − ([\d,]+)/M"); Question.Read(n.Groups[1].Value, out double p); Question.Read(n.Groups[2].Value, out double r); Close(p - r / M, y2, 1e-6, "the expression");
                Close(EnergyQ(b, "5.5").Answer(), M * EnergyG * d2 * Math.Sin(angle) - M * v * v / 2, 1e-9, "work by friction is the change in mechanical energy");
                var block = EnergyProp(b, "EnergyStone"); b.Press("play"); EnergySettle(b); Close((block.At.X + 1.15) / Math.Cos(angle), d2, 1e-6, "where it stops");
                foreach (var x in b.E.Questions) Bench.Answer(x); EnergyQ(b, "5.6").Prove(); EnergySettle(b); Close((block.At.X + 1.15) * Math.Tan(angle), v * v / (2 * EnergyG), 1e-6, "height without friction"); Is((block.At.X + 1.15) / Math.Cos(angle) < 5.6, "it stays on the ramp");
            }
        });
        yield return ("exam-energy-borehole: the water, the time and the power agree", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-energy-borehole", seed); double h = EnergyGiven(b, "m"), rate = EnergyGiven(b, "kg"), m = EnergyGiven(b, "kg", 1);
                Close(EnergyQ(b, "6.6").Answer(), rate * EnergyG * h, 1e-6, "power is the weight of each second's water times the height"); Close(EnergyQ(b, "6.4").Answer() + EnergyQ(b, "6.5").Answer(), 0, 1e-9, "no net work"); Is(EnergyQ(b, "6.6").Answer() < 1500, "a farm pump");
                foreach (var n in new[] { "6.2", "6.3", "6.4", "6.6" }) EnergyClose(b, n);
                b.Press("play"); var fast = b.E.Scene.Shapes.First(s => s.Colour == "F59E0B"); var step = new List<double>(); for (int i = 0; i < 60; i++) { double y = fast.At.Y; b.E.Step(0.02); if (fast.At.Y > y) step.Add(fast.At.Y - y); }
                Close(step.Max(), step.Min(), 1e-6, "the water moves at a constant speed"); EnergySettle(b); var clock = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "time");
                Close(EnergyRead(b, "Water lifted"), m, 0.5, "the tank is full"); Close(clock.Value, m / rate, 1e-6, "time"); double one = clock.Value;
                EnergyQ(b, "6.7").Show(); EnergyClose(b, "6.7").Prove(); EnergySettle(b); Close(clock.Value, one / 2, 1e-6, "half the time"); Close(EnergyRead(b, "Water lifted"), m, 0.5, "the same water");
            }
        });
        yield return ("exam-energy-wrecking-ball: the swing and the stop match the answers", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-energy-wrecking-ball", seed); double m = EnergyGiven(b, "kg"), h = EnergyGiven(b, "m"), dent = EnergyGiven(b, "m", 1), t = EnergyGiven(b, "s"), v = EnergyQ(b, "7.4").Answer(), F = EnergyQ(b, "7.5").Answer();
                Close(EnergyQ(b, "7.1").Answer() * t, m * v * v / 2, 1e-6, "the lift gives the energy of the swing"); Close(F / m, v * v / (2 * dent), 1e-9, "deceleration in the wall");
                var ball = EnergyProp(b, "EnergyWrecker"); double low = 1.75; Close(ball.At.Y - low, h, 1e-9, "R");
                b.Press("play"); double before = 0, fastest = 0; for (int i = 0; i < 6000; i++) { var p = ball.At; b.E.Step(0.002); double speed = (ball.At - p).Length / (0.002 * 0.55); if (ball.At.X < 0) before = speed; fastest = Math.Max(fastest, speed); if (ball.At.X <= 0) Close((ball.At - new V3(0, 11, 0)).Length, 9.25, 0.003, "the cable keeps its length"); }
                Close(before, v, 0.05, "speed measured from the picture"); Is(fastest < v * 1.01, "it is fastest at the bottom"); Close(ball.At.X, dent, 1e-9, "it stops in the wall"); Close(ball.At.Y, low, 1e-9, "at the lowest height");
                EnergyClose(b, "7.4").Prove(); b.Wait(0.1); Close(EnergyRead(b, "Speed"), v, 0.006, "reading");
                EnergyQ(b, "7.1").Show(); b.Wait(1); Is(ball.At.Y < low + h * 0.5, "the crane lifts it slowly"); b.Wait(4); Close(ball.At.Y - low, h, 1e-9, "up to R");
            }
        });
        yield return ("exam-energy-carpet-test: the learner's own runs give the answers", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-energy-carpet-test", seed); var block = EnergyProp(b, "EnergyBlock"); double f = EnergyQ(b, "8.5").Answer(); Is(b.E.Graph() == null, "no graph before a run");
                foreach (double e in new[] { 0.5, 1.5, 3 }) { b.Set("dial", e); b.Wait(0.02); Is(block.At.X <= 0, "back at the launcher"); b.Press("play"); EnergySettle(b); Close(block.At.X / 10, e / f, 1e-6, "distance"); }
                var points = b.E.Graph().Series[0].Points; Is(points.Count == 3, "three points"); var (gradient, zero) = Graph.BestFit(points); Close(1 / gradient, f, 1e-6, "friction from the gradient"); Close(zero, 0, 1e-9, "through the origin");
                EnergyQ(b, "8.7").Show(); b.Wait(0.05); EnergyClose(b, "8.7").Prove(); EnergySettle(b); Close(block.At.X / 10, 4 * 0.5 / f, 1e-6, "four times as far");
                EnergyClose(b, "8.8").Prove(); EnergySettle(b); Close(block.At.X / 10, 2 / f / 1.5, 1e-6, "shorter on the rougher carpet"); Close(b.E.Graph().Series[0].Points.First(p => p.x == 2).y, 2 / f, 1e-9, "the first graph keeps its points");
                b.Set("dial", 1); b.Press("play"); EnergySettle(b); Close(block.At.X / 10, 1 / f, 1e-6, "the first carpet is back");
            }
        });
    }
}
