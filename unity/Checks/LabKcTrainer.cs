using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> KcTable()
    {
        yield return ("Kc trainer: every story keeps its amounts above zero, and the backward answers give back the Kc that was shown", () =>
        {
            var b = new Bench("kc-trainer", 3); var e = (KcTrainer)b.E;
            for (int kind = 0; kind < 3; kind++)
                for (int r = 0; r < KcTrainer.Reactions.Length; r++)
                    for (int i = 0; i < 25; i++)
                    {
                        var s = e.Make(kind, r);
                        Is(Enumerable.Range(0, 3).All(j => s.Eq(j) > 0.04), $"{KcTrainer.Unknowns[kind]}, {s.Re.Equation}: all amounts stay positive");
                        if (kind == KcTrainer.KcForwards) Is(Math.Abs(s.Answer - s.TrueKc) < 1e-12, "forwards: the answer is Kc");
                        if (kind == KcTrainer.StartBack) Is(Math.Abs(s.TrueKc - s.Kc) / s.Kc < 1e-9 && Math.Abs(s.Answer - s.Start[s.Re.B]) < 1e-9, "backwards: the start found gives the Kc shown");
                        if (kind == KcTrainer.MassBack)
                        {
                            Is(s.R == 0 && Math.Abs(s.TrueKc - s.Kc) / s.Kc < 1e-9, "a mass at equilibrium: H₂ + I₂, and the Kc shown holds");
                            Is(Math.Abs(s.Answer - (s.Ask == 2 ? s.Eq(2) : s.Eq(1)) * s.Re.M[(int)s.Ask]) < 1e-9, "the mass is the amount at equilibrium times M");
                        }
                    }
            Is(KcTrainer.Reactions[3].Expression == "[CO]² / [CO₂]" && KcTrainer.Reactions[1].Expression == "[NH₃]² / ([N₂][H₂]³)", "the expressions leave out the solid and use the coefficients as powers");
            Is(KcTrainer.Sig(0.7316) == "0,732" && KcTrainer.Sig(12.345) == "12,3" && KcTrainer.Sig(0.01834) == "0,0183", "three significant figures");
        });
        yield return ("Kc trainer: Next step fills the table one row at a time, and the unknown shows only at the end", () =>
        {
            var b = new Bench("kc-trainer", 5); var e = (KcTrainer)b.E;
            b.Pick("unknown", KcTrainer.Unknowns[1]).Pick("reaction", KcTrainer.Reactions[1].Equation);
            Is(e.Now.Kind == KcTrainer.StartBack && e.StepNow == 0, "a backward story");
            int unknown = e.Now.Re.B;
            Is(e.Cell(1, unknown) == "?" && e.Cell(2, 0) == "" && e.KcLine == "", "at first only what is given shows");
            b.Press("next"); b.Press("next"); Is(e.Cell(0, 1) == "3", "step 2 shows the ratio");
            b.Press("next"); Is(e.Cell(2, 2).StartsWith("+"), "step 3 shows the change");
            b.Press("next"); b.Press("next"); Is(e.Cell(3, unknown) == "?" && e.Cell(4, unknown) == "?", "the unknown waits for Kc");
            b.Press("next"); Is(e.Cell(1, unknown) != "?" && e.KcLine.Contains("start") && e.StepNow == 6, "step 6 solves for the unknown");
            b.Record(); Is(b.E.Table.Rows.Count == 1, "the answer can be recorded");
            b.Press("fresh"); Is(e.StepNow == 0 && e.Cell(2, 0) == "", "new numbers start the table again");
            b.Pick("unknown", KcTrainer.Unknowns[2]); for (int i = 0; i < 6; i++) b.Press("next");
            Is(e.Now.R == 0 && e.KcLine.Contains("√"), "a mass at equilibrium uses the square root");
        });
        yield return ("Kc trainer: the questions cover the table, the solid, forwards, both backward kinds and what changes Kc", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var c = new Bench("kc-trainer", seed);
                foreach (var q in c.E.Questions.Where(q => q.Answer != null))
                {
                    Is(q.Answer() > 0 && !double.IsNaN(q.Answer()), $"seed {seed}, {q.Concept}: a positive answer");
                    foreach (var s in q.Slips.Where(s => s.Value != null))
                        Is(Math.Abs(s.Value() - q.Answer()) > 0.04 * Math.Abs(q.Answer()), $"seed {seed}, {q.Concept}: the slip {s.Code} differs from the answer");
                }
                for (int i = 0; i < 6; i++) c.Press("next"); c.Record(); Is(c.AnswerAll() == c.E.Questions.Sum(q => q.Marks), $"seed {seed}: right answers earn every mark");
            }
            var b = new Bench("kc-trainer", 9); var e = (KcTrainer)b.E;
            var concepts = b.E.Questions.Select(q => q.Concept).ToArray();
            Is(concepts.Contains("The table of moles") && concepts.Contains("Leave the solid out") && concepts.Contains("Backwards: a starting amount") && concepts.Contains("Backwards: a mass at equilibrium"), "the kinds asked in the papers");
        });
    }
}
