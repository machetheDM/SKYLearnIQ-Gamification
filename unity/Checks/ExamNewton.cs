using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>Closes every question before this one, so that its forces and numbers show.</summary>
    static Bench NewtonAnswer(Bench b, params string[] concepts) { foreach (var c in concepts) Bench.Answer(b.Q(c)); return b; }
    static Prop NewtonProp(Bench b, string model, int which = 0) => b.E.Scene.Props.Where(p => p.Model.Name == model).ElementAt(which);
    /// <summary>The number on a label in the scene, such as T = 17,12 N. The label must be visible.</summary>
    static double NewtonLabel(Bench b, string name)
    {
        var s = b.E.Scene.Signs.FirstOrDefault(x => x.Visible && x.Text.StartsWith(name + " = ")) ?? throw new Exception($"{b.E.Id}: there is no label {name}. There is {string.Join("; ", b.E.Scene.Signs.Where(x => x.Visible).Select(x => x.Text))}");
        Is(Question.Read(s.Text.Substring(name.Length + 3).Split(' ')[0].Replace("N", ""), out double v), s.Text); return v;
    }
    /// <summary>Plays from the start and measures the acceleration of a body in m·s⁻² from where it is.</summary>
    static double NewtonAccelerationSeen(Bench b, Prop p, double unitsPerMetre)
    {
        var slider = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "time"); double end = slider.Max;
        V3 At(double part) { slider.Set(end * part); b.E.Step(0.02); return p.At; }
        double t = slider.Step * 100; V3 start = At(0), half = At(0.5), last = At(1);
        return ((last - half) - (half - start)).Length / unitsPerMetre / (end * end / 4) * (t > 0 ? 1 : 0);
    }

    public static IEnumerable<(string, Action)> ExamNewton()
    {
        yield return ("exam-newton-table-pulley: the motion, the arrows and the answers agree", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-table-pulley", seed); Is(!b.E.Scene.Signs.Any(s => s.Visible && (s.Text == "f" || s.Text == "T")), "no force is shown before the diagram is closed");
                b.Pick("look", "Crate A alone").Wait(1.5); Is(b.E.Scene.Signs.Any(s => s.Visible && s.Text == "table") && !b.E.Scene.Signs.Any(s => s.Visible && s.Text == "N"), "only the places of contact are marked");
                b.Pick("look", "Whole scene").Wait(1.5); double seen = NewtonAccelerationSeen(b, NewtonProp(b, "NewtonCrate"), 5), other = NewtonAccelerationSeen(b, NewtonProp(b, "NewtonBlock"), 5);
                b.AnswerAll(); double a = b.Q("Acceleration of joined bodies").Answer(); Close(seen, a, 0.03, "acceleration of A"); Close(other, a, 0.03, "acceleration of B"); Is(a > 0.8 && a < 2.4, "a sensible acceleration " + a);
                b.Pick("look", "Crate A alone").Wait(1.5); double w = NewtonLabel(b, "w"), ma = w / 9.8, f = NewtonLabel(b, "f"), t = NewtonLabel(b, "T"); b.Pick("draw", "Components").Wait(0.1);
                Close(NewtonLabel(b, "F cos θ") - f - t, ma * a, 0.03, "Newton's second law for A"); Close(NewtonLabel(b, "N") + NewtonLabel(b, "F sin θ"), w, 0.02, "vertical forces on A"); Is(NewtonLabel(b, "N") > 10, "the crate stays on the table");
                b.Pick("look", "Block B alone").Wait(1.5); double wb = NewtonLabel(b, "w"); Close(NewtonLabel(b, "T") - wb, wb / 9.8 * a, 0.02, "Newton's second law for B"); Close(NewtonLabel(b, "T"), t, 0.001, "one tension");
            }
        });
        yield return ("exam-newton-slip-graph: friction holds the crate up to the limit, and then the crate slips", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-slip-graph", seed); var box = NewtonProp(b, "NewtonCrateBig"); var hanger = NewtonProp(b, "NewtonHanger");
                double Slides(double m) { b.Set("hanging", m).Wait(0.1); return NewtonAccelerationSeen(b, box, 5); }
                double least = 0.5; while (Slides(least) < 0.01) least = Math.Round(least + 0.1, 1);
                Is(b.E.Readings.All(r => r.Value() == "?"), "the readings wait for the answers"); b.AnswerAll();
                double mu = b.Q("Coefficient of static friction").Answer(); b.Set("hanging", least - 0.1).Pick("look", "Crate alone").Wait(1.5);
                Close(NewtonLabel(b, "T"), NewtonLabel(b, "f"), 1e-9, "at rest"); Close(NewtonLabel(b, "f") / NewtonLabel(b, "N"), mu, 0.001, "the coefficient from the arrows");
                double large = double.Parse(b.Q("Acceleration from the graph").Ask.Split("is ")[1].Split(' ')[0]), y = b.Q("Acceleration from the graph").Answer();
                b.Pick("look", "Whole scene").Wait(1.5); Close(Slides(large), y, 0.03, "Y from the motion"); Close(NewtonAccelerationSeen(b, hanger, 5), y, 0.03, "the hanger");
                Is(b.E.Graph().Series.Any(s => s.Points.Any(p => Math.Abs(p.x - large) < 0.2 && Math.Abs(p.y - y) < 0.25)), "Y lies on the graph");
                b.Pick("look", "Crate alone").Wait(1.5); double m = NewtonLabel(b, "w") / 9.8; Close(NewtonLabel(b, "T") - NewtonLabel(b, "f"), m * y, 0.05, "Newton's second law"); Is(NewtonLabel(b, "f") < mu * m * 9.8 - 1, "kinetic friction is smaller");
            }
        });
        yield return ("exam-newton-sloping-string: the string's slope, the friction and the break", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-newton-sloping-string", seed); Prop low = NewtonProp(b, "NewtonCrate"), tall = NewtonProp(b, "NewtonCrateTall");
                double a = NewtonAccelerationSeen(b, low, 5); Close(a, NewtonAccelerationSeen(b, tall, 5), 1e-6, "both crates accelerate together"); b.AnswerAll();
                double angle = b.Q("Angle of the string").Answer(), fb = b.Q("Friction from the second law").Answer();
                Is(((ExamProblem)b.E).Problem[1].Contains(Quest.Text.Num(a) + " m·s⁻²"), "the acceleration given is the one seen: " + a);
                // the string's own slope, from where its two ends are
                var from = low.Anchor("Right"); var left = tall.Anchor("Left") + tall["Left"].Move; Close(Math.Atan2(left.Y - from.Y, left.X - from.X) * 180 / Math.PI, angle, 0.3, "slope of the string");
                b.Pick("look", "Crate A alone").Pick("draw", "Components").Wait(1.5); double ma = NewtonLabel(b, "w") / 9.8, tx = NewtonLabel(b, "T cos θ"), ty = NewtonLabel(b, "T sin θ"), n = NewtonLabel(b, "N"), f = NewtonLabel(b, "f");
                Close(tx - f, ma * a, 0.02, "second law for A"); Close(n + ty, ma * 9.8, 0.02, "vertical forces on A"); Is(((ExamProblem)b.E).Problem[2].Contains(Quest.Text.Num(f / n)), "the coefficient of friction");
                b.Pick("look", "Crate B alone").Wait(1.5); double mb = NewtonLabel(b, "w") / 9.8; Close(NewtonLabel(b, "f"), fb, 0.01, "friction on B"); Close(NewtonLabel(b, "F") - tx - fb, mb * a, 0.02, "second law for B"); Close(NewtonLabel(b, "N"), mb * 9.8 + ty, 0.02, "the string pulls B down");
                b.Q("Friction when the string breaks").Prove(); b.Wait(1.5); Is(NewtonLabel(b, "f") > f + 0.3, "friction on A is larger after the break"); Close(NewtonLabel(b, "N"), ma * 9.8, 0.01, "N equals the weight after the break");
                b.Q("Friction when the string breaks").Show(); b.Wait(6); Is(tall.At.X - low.At.X > 5.2, "crate A stays behind");
            }
        });
    }
}
