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
    }
}
