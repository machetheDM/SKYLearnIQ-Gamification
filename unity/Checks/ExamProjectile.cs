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
    }

    static Prop ProjectileProp(Bench b, string model, int n = 0) => b.E.Scene.Props.Where(p => p.Model.Name == model).ElementAt(n);
    /// <summary>The number in the problem's words that comes before a unit, counted from 0.</summary>
    static double ProjectileGiven(Bench b, int n, string unit)
    {
        string text = string.Join(" ", ((ExamProblem)b.E).Problem); var found = System.Text.RegularExpressions.Regex.Matches(text, @"(\d+(?:,\d+)?)" + unit);
        return double.Parse(found[n].Groups[1].Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
    }
}
