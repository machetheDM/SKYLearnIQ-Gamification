using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> ExamProjectile()
    {
        yield return ("exam-balcony-bounce: the scene agrees with the equations", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("exam-balcony-bounce", seed); var ball = b.E.Scene.Props.Find(p => p.Model.Name == "Ball");
                double start = ball.At.Y, high = start, t = 0, top = 0; Is(b.Read("Speed") == "?", "the speed is hidden before the question is answered");
                b.Press("play"); for (; ball.At.Y > 0.2; t += 0.005) { b.E.Step(0.005); if (ball.At.Y > high) { high = ball.At.Y; top = t; } }
                double vi = b.Q("Time to the highest point").Answer() * 9.8;
                Close(top, vi / 9.8, 0.02, "time to the top"); Close(high - start, vi * vi / 19.6, 0.01, "height above the hand");
                Close(b.Q("Speed at the ground").Answer(), Math.Abs(vi - 9.8 * t), 0.1, "speed at the ground");
                b.Until(() => ball.At.Y > 1).Wait(0.5); b.AnswerAll(); Is(b.E.Percent == 100 && b.E.Graph() != null, "the graph appears after the last question");
            }
        });
        yield return ("exam-balloon-drop-bounce: the scene agrees with the equations", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-balloon-drop-bounce", seed); var ball = ProjectileProp(b, "Ball"); var balloon = ProjectileProp(b, "ProjectileBalloon");
                double height = balloon.At.Y, r = ball.At.Y - height, sink = ProjectileGiven(b, 0, " m·s⁻¹"), touch = 0, low = 0, end = 0;
                b.Press("play"); double last = height;
                for (double t = 0; ; t += 0.002)
                {
                    b.E.Step(0.002); double y = ball.At.Y - r;
                    if (touch == 0 && y <= 1e-3) { touch = t; low = balloon.At.Y; }
                    if (touch > 0 && t > touch + 0.3 && y <= last + 1e-9) { end = t; break; }
                    last = y;
                }
                Close(b.Q("Time to reach the ground").Answer(), touch, 0.01, "t1"); Close(b.Q("Height of the balloon").Answer(), low, 0.05, "the balloon's height");
                Close(height - low, sink * touch, 0.02, "the balloon has a constant velocity"); Close(b.Q("Time after the bounce").Answer(), end, 0.02, "t3");
                Is(low > 0 && balloon.At.Y > ball.At.Y + 0.5, "the ball stays below the balloon after the bounce");
            }
        });
        yield return ("exam-balloon-rising-stones: the scene agrees with the equations", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-balloon-rising-stones", seed); Prop balloon = ProjectileProp(b, "ProjectileBalloon"), A = ProjectileProp(b, "Ball"), B = ProjectileProp(b, "Ball", 1);
                double height = ProjectileGiven(b, 0, " m "), hit = ProjectileGiven(b, 0, " m·s⁻¹"), r = A.At.Y - height / 5, last = height, v = 0, t = 0, first = 0; Close(balloon.At.Y * 5, height, 0.01, "the balloon's height");
                b.Press("play");
                for (t = 0; A.At.Y - r > 1e-3 && t < 9; t += 0.002) { b.E.Step(0.002); double y = (A.At.Y - r) * 5; v = Math.Max(v, (last - y) / 0.002); if (t < 0.001) first = (y - last) / 0.002; last = y; }
                Close(v, hit, 0.6, "the speed at the ground"); Close(b.Q("Speed of the balloon").Answer(), first, 0.05, "the stone starts with the balloon's velocity"); Close(first, (balloon.At.Y * 5 - height) / t, 0.05, "the balloon's velocity");
                Close(b.Q("Time for stone A to land").Answer(), t, 0.01, "time"); Close(b.Q("Distance between balloon and stone B").Answer(), (balloon.At.Y - (B.At.Y - r)) * 5, 0.25, "distance");
            }
        });
        yield return ("exam-two-balls-roof: the scene agrees with the equations", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-two-balls-roof", seed); Prop A = ProjectileProp(b, "Ball"), B = ProjectileProp(b, "Ball", 1); double roof = ProjectileProp(b, "ProjectileTower").At.Y, r = A.At.Y - roof;
                double up = ProjectileGiven(b, 0, " m·s⁻¹"), down = ProjectileGiven(b, 1, " m·s⁻¹"), wait = ProjectileGiven(b, 0, " s after"), high = 0, landA = 0, landB = 0, gone = 0, t = 0; b.Press("play");
                for (; landA == 0 || landB == 0; t += 0.002)
                {
                    Is(t < 5, "both balls land"); b.E.Step(0.002); high = Math.Max(high, A.At.Y - r);
                    if (gone == 0 && B.Visible) gone = t; if (landA == 0 && A.At.Y - r < 1e-3) landA = t; if (landB == 0 && B.At.Y - r < 1e-3) landB = t;
                    if (gone > 0 && landA == 0) Is(A.At.Y > B.At.Y - 1e-6, "ball B stays below ball A");
                }
                Close(landA, landB, 0.003, "they land together"); Close(gone, wait, 0.005, "B is thrown later"); Close(b.Q("Time at which both balls land").Answer(), landA, 0.005, "t");
                double fall = landB - wait; Close(roof, down * fall + 4.9 * fall * fall, 0.1, "B's equation"); Close(b.Q("Height of the building").Answer(), roof, 0.006, "Z"); Close(b.Q("Greatest height above the ground").Answer(), high, 0.012, "Y"); Close(high - roof, up * up / 19.6, 0.01, "A's height above the roof");
            }
        });
    }

    static Prop ProjectileProp(Bench b, string model, int n = 0) => b.E.Scene.Props.Where(p => p.Model.Name == model).ElementAt(n);
    /// <summary>The number in the problem's words that comes before a unit, counted from 0.</summary>
    static double ProjectileGiven(Bench b, int n, string unit)
    {
        string text = string.Join(" ", ((ExamProblem)b.E).Problem); var found = System.Text.RegularExpressions.Regex.Matches(text, @"(\d+(?:,\d+)?)" + unit);
        return double.Parse(found[n].Groups[1].Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
    }
}
