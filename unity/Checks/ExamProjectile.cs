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
    }
}
