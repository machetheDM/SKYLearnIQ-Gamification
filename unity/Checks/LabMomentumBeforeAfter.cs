using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> MomentumTable()
    {
        yield return ("momentum before-and-after: every story conserves momentum, makes no kinetic energy, and has two-decimal answers", () =>
        {
            var b = new Bench("momentum-before-after", 2); var e = (MomentumBeforeAfter)b.E;
            for (int kind = 0; kind < MomentumBeforeAfter.Unknowns.Length; kind++)
                for (int i = 0; i < 40; i++)
                {
                    var s = e.Make(kind); string what = MomentumBeforeAfter.Unknowns[kind];
                    Is(Math.Abs(s.PBefore - s.PAfter) < 1e-9, what + ": momentum is conserved");
                    Is(kind == MomentumBeforeAfter.Explosion || s.KeAfter <= s.KeBefore + 1e-9, what + ": no kinetic energy is made");
                    Is(Math.Abs(s.V1 * 100 - Math.Round(s.V1 * 100)) < 1e-6 && Math.Abs(s.V1) >= 0.1, what + ": the velocity of A after has two decimals or fewer");
                    if (kind == MomentumBeforeAfter.Explosion) Is(s.V1 < 0 && s.U1 == 0 && s.U2 == 0, "a spring sends A to the left from rest");
                    if (kind == MomentumBeforeAfter.StickAfter || kind == MomentumBeforeAfter.Before) Is(s.V1 == s.V2, "stuck together: one velocity after");
                }
        });
        yield return ("momentum before-and-after: the table fills step by step, and the run moves the trolleys apart after the contact", () =>
        {
            var b = new Bench("momentum-before-after", 4); var e = (MomentumBeforeAfter)b.E;
            b.Pick("unknown", MomentumBeforeAfter.Unknowns[MomentumBeforeAfter.Before]);
            Is(e.Cell(0, 1) == "?" && e.Cell(0, 2) == "" && e.AnswerLine == "", "the unknown velocity before is hidden");
            for (int i = 0; i < 4; i++) b.Press("next");
            Is(e.Cell(2, 4) != "" && e.Cell(0, 1) == "?", "the totals show before the unknown");
            b.Press("next"); Is(e.Cell(0, 1) != "?" && e.AnswerLine.Contains("A before") && e.StepNow == 5, "step 5 solves for the unknown");
            b.Record(); Is(b.E.Table.Rows.Count == 1, "the answer can be recorded");
            b.Pick("unknown", MomentumBeforeAfter.Unknowns[MomentumBeforeAfter.Explosion]); double gap0 = e.Bx - e.Ax;
            b.Press("run"); b.Until(() => !e.Running, 10); Is(e.Bx - e.Ax > gap0 + 0.5 && e.Ax < 0 && e.Bx > 0, "the spring pushes them apart");
        });
        yield return ("momentum before-and-after: the questions, with slips that differ from the answers, for many seeds", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var c = new Bench("momentum-before-after", seed);
                foreach (var q in c.E.Questions.Where(q => q.Answer != null))
                {
                    double a = q.Answer(); Is(!double.IsNaN(a) && Math.Abs(a) > 0.05, $"seed {seed}, {q.Concept}: a real answer");
                    foreach (var s in q.Slips.Where(s => s.Value != null)) Is(Math.Abs(s.Value() - a) > 0.04 * Math.Max(0.5, Math.Abs(a)), $"seed {seed}, {q.Concept}: the slip {s.Code} differs from the answer");
                }
                for (int i = 0; i < 5; i++) c.Press("next"); c.Record(); Is(c.AnswerAll() == c.E.Questions.Sum(q => q.Marks), $"seed {seed}: right answers earn every mark");
            }
        });
    }
}
