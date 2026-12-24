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
        yield return ("exam-bullet-block: momentum is conserved, and the bullet stops inside the block", () =>
        {
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-bullet-block", seed); Prop block = b.E.Scene.Props.Find(p => p.Model.Name == "MomentumBlockTrolley"), bullet = b.E.Scene.Props.Find(p => p.Model.Name == "MomentumBullet");
                double mt = MomentumGiven(b, "trolley is " + MomentumNumber), vt = MomentumGiven(b, "velocity of " + MomentumNumber), mb = MomentumGiven(b, "bullet of mass " + MomentumNumber), f = MomentumGiven(b, "force of " + MomentumNumber), dt = MomentumGiven(b, "in " + MomentumNumber + " s");
                double vb = b.Q("Velocity of the bullet").Answer(), after = b.Q("Velocity after the collision").Answer();
                Close(mb * vb - mt * vt, (mb + mt) * after, 0.002, "momentum"); Close(mb * (vb - after), f * dt, 1e-6, "impulse on the bullet"); Is(vb > 250 && vb < 450 && after > 0.15, $"sensible: {vb}, {after}");
                // How deep the bullet goes, from the work done by the force on both objects.
                MomentumAt(b, 8.7); double deep = bullet.At.X - (block.At.X - 2), lost = (mb * vb * vb + mt * vt * vt - (mb + mt) * after * after) / 2;
                Close(deep / 10, lost / f, 0.002, "depth"); Is(deep < 3.6, "the bullet stays inside"); MomentumAt(b, 6.8); Close(bullet.At.X - (block.At.X - 2), deep, 1e-6, "they move together");
                b.AnswerAll(); MomentumAt(b, 2.4); Close(Value(b, "Bullet"), vb, 0.06, "reading"); MomentumAt(b, 8); Close(Value(b, "Trolley"), after, 0.006, "reading");
            }
        });
        yield return ("exam-bumper-cars: momentum is conserved, kinetic energy is lost, and the graph is right", () =>
        {
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-bumper-cars", seed); Prop x = b.E.Scene.Props.Find(p => p.Id == "x"), y = b.E.Scene.Props.Find(p => p.Id == "y");
                double mx = MomentumGiven(b, "X with its driver is " + MomentumNumber), my = MomentumGiven(b, "Y with its driver is " + MomentumNumber), u = MomentumGiven(b, "moves at " + MomentumNumber), w = MomentumGiven(b, "and at " + MomentumNumber);
                Close(MomentumSpeed(b, () => x.At.X, 0.05, 0.5), u, 1e-6, "X before"); Close(MomentumSpeed(b, () => x.At.X, 0.9, 1.6), w, 1e-6, "X after"); Close(MomentumSpeed(b, () => y.At.X, 0, 0.5), 0, 1e-9, "Y before");
                double vy = MomentumSpeed(b, () => y.At.X, 0.9, 1.6); Close(b.Q("Velocity of car Y").Answer(), vy, 1e-6, "Y after"); Close(mx * u, mx * w + my * vy, 1e-6, "momentum"); Is(vy > w + 0.5, "they move apart");
                Close(b.Q("Average net force").Answer(), my * vy / 0.2, 1e-6, "force on Y"); double before = mx * u * u / 2, after = mx * w * w / 2 + my * vy * vy / 2;
                Close(b.Q("Total kinetic energy after").Answer(), after, 1e-6, "energy"); Is(after < before * 0.92, $"clearly inelastic: {after} of {before}");
            }
        });
        yield return ("exam-skate-throw: the total momentum stays the same, and the hands reach the ball", () =>
        {
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-skate-throw", seed); Prop board = b.E.Scene.Props.Find(p => p.Model.Name == "MomentumSkateboard"), ball = b.E.Scene.Props.Find(p => p.Model.Name == "MomentumMedicineBall");
                double big = MomentumGiven(b, "skateboard is " + MomentumNumber), v = MomentumGiven(b, "velocity of " + MomentumNumber), end = MomentumEnd(b), m = b.Q("Mass of the ball").Answer();
                Close(MomentumSpeed(b, () => board.At.X, 0, 0.8), v, 1e-6, "together"); Close(MomentumSpeed(b, () => ball.At.X, 0, 0.8), v, 1e-6, "the ball moves with her");
                double girl = MomentumSpeed(b, () => board.At.X, 1.2, end), thrown = MomentumSpeed(b, () => ball.At.X, 1.2, end);
                Close((big + m) * v, big * girl + m * thrown, 1e-6, "momentum"); Close(b.Q("Impulse on the ball").Answer(), m * (thrown - v), 1e-6, "impulse"); Is(m > 3 && m < 6.5 && girl > 1 && girl < v - 0.15, $"sensible: {m} kg, {girl}");
                MomentumAt(b, 1.1); double reach = ball.At.X - board.At.X; Is(reach > 0.55 && reach < 0.78, "reach " + reach);
                Is(!b.E.Scene.Signs.Any(s => s.Text == Quest.Text.Num(m) + " kg"), "the mass is hidden");
            }
        });
        yield return ("exam-cocopans: momentum is conserved, and the wagons roll the given distance in the given time", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-cocopans", seed); Prop x = b.E.Scene.Props.Find(p => p.Id == "a"), y = b.E.Scene.Props.Find(p => p.Id == "b");
                double ma = MomentumGiven(b, "total mass is " + MomentumNumber), mb = MomentumGiven(b, "wagon B is " + MomentumNumber), d = MomentumGiven(b, "they move " + MomentumNumber), t = MomentumGiven(b, "right in " + MomentumNumber), touch = MomentumGiven(b, "lasts " + MomentumNumber), end = MomentumEnd(b);
                double u = MomentumSpeed(b, () => x.At.X, 0, 0.5), v = MomentumSpeed(b, () => y.At.X, end - 0.8, end);
                Close(v, d / t, 1e-6, "after"); Close(ma * u, (ma + mb) * v, 1e-6, "momentum"); Close(b.Q("Velocity before the collision").Answer(), u, 1e-6, "before");
                Close(b.Q("Average net force on wagon B").Answer(), mb * v / touch, 1e-6, "force"); Close(end, 0.6 + touch + t, 1e-9, "the scene ends after the given time"); MomentumAt(b, end); Close(y.At.X - x.At.X, 1.8, 0.35, "they stay together");
            }
        });
        yield return ("exam-ball-vectors: the changes in momentum are opposite, and the balls do not pass through each other", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-ball-vectors", seed); Prop x = b.E.Scene.Props.Find(p => p.Id == "a"), y = b.E.Scene.Props.Find(p => p.Id == "b");
                double m = MomentumGiven(b, "ball B is " + MomentumNumber), v = MomentumGiven(b, "collision is " + MomentumNumber), change = MomentumGiven(b, "ball A by " + MomentumNumber), end = MomentumEnd(b);
                double a0 = MomentumSpeed(b, () => x.At.X, 0, 0.18) / 10, b0 = MomentumSpeed(b, () => y.At.X, 0, 0.18) / 10, a1 = MomentumSpeed(b, () => x.At.X, 0.24, end) / 10, b1 = MomentumSpeed(b, () => y.At.X, 0.24, end) / 10;
                Close(b0, -v, 1e-6, "B before"); Close(m * (b1 - b0), change, 1e-6, "change of B"); Close(0.6 * (a1 - a0), -change, 1e-6, "change of A"); Close(b.Q("Velocity of ball B").Answer(), b1, 1e-6, "B after"); Is(a1 < b1 && b1 < 0, "both move left and separate");
                Is(0.3 * (a1 * a1 - a0 * a0) + m / 2 * (b1 * b1 - b0 * b0) < 0, "no kinetic energy is made");
                Close(b.Q("Average net force").Answer(), change / 0.02, 1e-6, "force");
                foreach (var t in new[] { 0.19, 0.205, 0.21, 0.215, 0.23 }) { MomentumAt(b, t); double gap = y.At.X - x.At.X - 1.2 * x["Ball"].Scale.X - 1.4 * y["Ball"].Scale.X; Is(gap > -0.01, $"gap {gap} at {t}"); }
            }
        });
        yield return ("exam-air-bag: the dummy stops in the given times, and the air bag does not change the impulse", () =>
        {
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-air-bag", seed); Prop car = b.E.Scene.Props.Find(p => p.Model.Name == "MomentumCrashCar"), dummy = b.E.Scene.Props.Find(p => p.Model.Name == "MomentumDummy");
                double m = MomentumGiven(b, "mass of the dummy is " + MomentumNumber), v = MomentumGiven(b, "move at " + MomentumNumber), end = MomentumEnd(b);
                Close(MomentumSpeed(b, () => car.At.X, 0, 0.05), v, 1e-6, "car before"); Close(MomentumSpeed(b, () => car.At.X, end - 0.01, end), 0, 1e-6, "car after");
                Close(b.Q("Change in momentum of the dummy").Answer(), -m * v, 1e-6, "change"); Close(b.Q("Average net force").Answer(), m * v / 0.02, 1e-6, "force");
                foreach (int bag in new[] { 0, 1 })
                {
                    b.E.Controls.OfType<LabChoice>().First(c => c.Id == "bag").Set(bag); double given = bag == 0 ? 0.02 : 0.1, moving = 0, last = 0, chest = 0;
                    for (double t = 0.055; t <= end; t += 0.001) { MomentumAt(b, t); double now = Chest(); if (t > 0.056) { double speed = (now - last) / 0.001; if (speed > 0.02 * v && speed < 0.985 * v) moving += 0.001; } last = now; }
                    Close(moving, given, 0.12, "time to stop, bag " + bag); chest = last + 0.115; MomentumAt(b, end); double wheel = car.At.X - 1.55; Is(bag == 1 ? chest < wheel - 0.03 : chest > wheel + 0.05, $"the bag keeps the chest from the wheel: {chest} {wheel}");
                }
                double Chest() => dummy.At.X + 0.36 * Math.Sin(-dummy["Upper"].Turn.Z * Math.PI / 180);
            }
        });
    }
}
