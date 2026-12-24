using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>Moves the time slider and returns the time that the scene really shows.</summary>
    static double MomentumAt(Bench b, double t) { var s = (LabSlider)b.E.Controls.First(c => c.Id == "time"); b.Set("time", t); b.E.Step(0); return s.Value; }
    static double MomentumEnd(Bench b) => ((LabSlider)b.E.Controls.First(c => c.Id == "time")).Max;
    /// <summary>The velocity of something in the scene, in its units per second of the problem's time.</summary>
    static double MomentumSpeed(Bench b, Func<double> place, double t0, double t1) { double a = MomentumAt(b, t0), x = place(), c = MomentumAt(b, t1); return (place() - x) / (c - a); }
    static double MomentumGiven(Bench b, string pattern, int nth = 0) => double.Parse(System.Text.RegularExpressions.Regex.Matches(string.Join(" ", ((ExamProblem)b.E).Problem).Replace("\u00a0", ""), pattern)[nth].Groups[1].Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
    const string MomentumNumber = @"(\d+(?:,\d+)?)";

    public static IEnumerable<(string, Action)> ExamMomentum()
    {
        yield return ("exam-spring-ramp: momentum and energy in the scene agree with the answers", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-spring-ramp", seed); Prop a = b.E.Scene.Props.Find(p => p.Id == "a"), c = b.E.Scene.Props.Find(p => p.Id == "b");
                double ma = MomentumGiven(b, "A of mass " + MomentumNumber), mb = MomentumGiven(b, "B of mass " + MomentumNumber), h = MomentumGiven(b, "height of " + MomentumNumber);
                double t = b.Q("Time that the spring pushes").Answer(), vb = MomentumSpeed(b, () => c.At.X, t + 0.006, t + 0.03) / 10, va = MomentumSpeed(b, () => a.At.X, t + 0.006, t + 0.03) / 10;
                Close(b.Q("Speed at the bottom of the ramp").Answer(), vb, 0.02 * vb, "speed of B"); Close(b.Q("Speed of A").Answer(), -va, 0.02 * vb, "speed of A"); Close(ma * va + mb * vb, 0, 0.05, "total momentum");
                Is(ma > mb && b.Q("A heavier trolley").Ask.Length > 0 && t > 0.03 && t < 0.08, "sensible values, " + t);
                MomentumAt(b, 0); double low = c.At.Y; MomentumAt(b, MomentumEnd(b)); Close((c.At.Y - low) / 10, h, 0.004, "height on the ramp");
                Is(b.Read("Speed of A") == "?" && b.E.Controls.First(x => x.Id == "time") is LabSlider s && s.Text == "?", "nothing is given away");
                b.AnswerAll(); b.E.Questions.Last().Prove(); b.Until(() => c.At.X > 1.5).Wait(9); Is((c.At.Y - low) / 10 < h * 0.8, "the heavier trolley climbs less");
            }
        });
        yield return ("exam-stick-ball: the ball in the scene has the momentum of the graph", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-stick-ball", seed); var ball = b.E.Scene.Props.Find(p => p.Model.Name == "MomentumHockeyBall");
                double vi = b.Q("Initial velocity").Answer(), f = b.Q("Net force from the graph").Answer(), given = MomentumGiven(b, @"0,02 s; " + MomentumNumber);
                Close(-MomentumSpeed(b, () => ball.At.X, 0.001, 0.02) / 10, vi, 0.05, "speed before");
                foreach (var (name, t) in new[] { ("0,008 s", 0.008), ("0,012 s", 0.012), ("0,016 s", 0.016), ("0,02 s", 0.02) })
                {
                    b.Pick("contact", name); double end = MomentumEnd(b), after = MomentumSpeed(b, () => ball.At.X, end - 0.02, end) / 10;
                    Close(0.16 * after + 0.16 * vi, f * t, 0.02, "impulse for " + name); if (t == 0.02) Close(0.16 * after, given, 0.01, "the point on the graph");
                }
                Is(b.Read("Net force") == "?" && b.Read("Velocity") == "?", "hidden"); b.AnswerAll();
            }
        });
    }
}
