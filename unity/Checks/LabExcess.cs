using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Excess()
    {
        yield return ("excess trainer: every story mixes to the right pH, and the board shows what is left", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
                for (int kind = 0; kind < ExcessTrainer.Unknowns.Length; kind++)
                    foreach (var acid in new[] { "HCl: monoprotic", "H₂SO₄: diprotic" })
                    {
                        var b = new Bench("excess-trainer", seed); var e = (ExcessTrainer)b.E;
                        b.Pick("unknown", ExcessTrainer.Unknowns[kind]).Pick("acid", acid).Wait(0.1);
                        var s = e.Now; Is(s.Kind == kind && s.Gives == (acid.StartsWith("H₂") ? 2 : 1), "the story follows the choices");
                        Is(s.Left > 0 && !double.IsNaN(s.PH) && s.PH > 0 && s.PH < 14, $"{s.Words}: left {s.Left}, pH {s.PH}");
                        Is(b.Read("Left over") == "mix first", "nothing is given away before mixing");
                        b.Press("mix").Until(() => e.Mixed >= 1).Wait(0.5);
                        Is(b.E.Scene.Signs.Any(x => x.Visible && x.Text == Quest.Text.Num(s.PH, 2)), "the meter shows the pH");
                        Is(b.E.Scene.Signs.Any(x => x.Visible && x.Text.StartsWith("orange: ")), "the board shows the excess");
                        b.Record(); b.E.Record(); Is(b.E.Table.Rows.Count == 1, "one row for each mix");
                        b.Press("fresh").Wait(0.1); Is(e.Mixed == 0 && e.Now != s, "new numbers start again");
                    }
        });
        yield return ("excess trainer: the paper's numbers work out for every learner, and every mistake gives another answer", () =>
        {
            string[] numbers = { "The pH of what is left", "The pH when the base is left over", "Backwards: a starting concentration", "Backwards: the mass that reacted", "Backwards: a percentage purity", "Backwards: the molar mass of an unknown carbonate" };
            var ar = new Dictionary<string, double> { ["Magnesium"] = 24, ["Calcium"] = 40, ["Zinc"] = 65, ["Barium"] = 137 };
            for (int seed = 1; seed <= 25; seed++)
            {
                var b = new Bench("excess-trainer", seed);
                foreach (var c in numbers)
                {
                    var q = b.Q(c); double a = q.Answer(); Is(a > 0 && !double.IsInfinity(a), $"{c}: {a}");
                    if (q.Unit == "%") Is(a > 30 && a < 100, $"{c}: {a} %");
                    if (q.Unit == "") Is(a < 14, $"{c}: pH {a}");
                    foreach (var s in q.Slips)
                    {
                        double v = s.Value(), room = q.Unit == "" ? 0.1 : Math.Abs(a) * Math.Max(0.05, 2 * q.Within);   // a pH is marked to ±0,03
                        Is(!double.IsNaN(v) && Math.Abs(v - a) > room, $"{c}: slip {s.Code} gives {v}, too close to {a}");
                    }
                    Is(q.Working().Length >= 3, c + " has working");
                }
                var m = b.Q("Backwards: the molar mass of an unknown carbonate").Answer(); var name = b.Q("Name the metal from its carbonate");
                Is(Math.Abs(ar[name.Options[name.Right]] + 60 - m) < 2 && ar.Values.Count(x => Math.Abs(x + 60 - m) < 10) == 1, $"M = {m}");
            }
        });
        yield return ("excess trainer: Show puts the question's own numbers on the bench", () =>
        {
            var b = new Bench("excess-trainer", 3); var e = (ExcessTrainer)b.E;
            foreach (var q in e.Questions.Where(q => q.IsNumber))
            {
                q.Show(); b.Wait(0.1); b.Press("mix").Until(() => e.Mixed >= 1);
                if (q.Unit == "") Is(Math.Abs(e.Now.PH - q.Answer()) < 1e-9, $"{q.Concept}: the bench gives pH {e.Now.PH}, the answer is {q.Answer()}");
                else Is(e.Now.AcidLeft, q.Concept + ": the acid is in excess");
            }
        });
    }
}
