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
    }
}
