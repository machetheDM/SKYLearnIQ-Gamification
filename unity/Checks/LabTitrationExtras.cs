using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> TitrationMore()
    {
        yield return ("titration extras: every part runs to its end, and the burette and the board agree", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
                foreach (var part in Quest.Lab.TitrationExtras.Parts)
                {
                    var b = new Bench("titration-extras", seed); var e = (Quest.Lab.TitrationExtras)b.E; b.Pick("part", part);
                    for (int i = 0; i < e.StepsInPart; i++) b.Press("next").Wait(6);
                    Is(e.Done == e.StepsInPart, part + " ends");
                    double shown = e.Part == Quest.Lab.TitrationExtras.Mistakes ? e.Mistaken(e.MistakeIndex) : e.Titre;
                    Is(shown > 10 && shown < 49, $"{part}: {shown} cm³ fits a burette");
                    Is(b.Read("NaOH added") != "–", $"{part}: the volume is shown");
                    b.Record(); b.Press("next"); Is(e.Done == 0, "start again");
                }
        });
        yield return ("titration extras: each mistake moves the volume the way its answer says", () =>
        {
            var b = new Bench("titration-extras", 2); var e = (Quest.Lab.TitrationExtras)b.E;
            for (int i = 0; i < Quest.Lab.TitrationExtras.Errors.Length; i++)
            {
                var (name, _, answer, effect) = Quest.Lab.TitrationExtras.Errors[i]; double d = e.Mistaken(i) - e.DiluteTitre;
                Is(effect == 0 ? d > 0 && answer == "higher" : effect == 1 ? d < 0 && answer == "lower" : d == 0 && answer == "the same", name);
            }
        });
        yield return ("titration extras: every learner's numbers work out, and every slip gives another answer", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                var b = new Bench("titration-extras", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber))
                {
                    double a = q.Answer(); Is(a > 0 && !double.IsInfinity(a), $"{q.Concept}: {a}");
                    foreach (var s in q.Slips) { double v = s.Value(); Is(Math.Abs(v - a) > (q.WithinAmount > 0 ? 3 * q.WithinAmount : Math.Abs(a) * 0.1), $"{q.Concept}: slip {s.Code} gives {v}, too close to {a}"); }
                    Is(q.Working().Length >= 2, q.Concept + " has working");
                }
                double m = b.Q("The molar mass of the crystals").Answer(), x = b.Q("The water of crystallisation").Answer();
                Is(Math.Abs(m - 126) < 2 && Math.Abs(x - 2) < 0.15, $"M = {m}, x = {x}: the rounded burette reading still gives the dihydrate");
            }
        });
    }
}
