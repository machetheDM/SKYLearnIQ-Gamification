using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> RateChainTests()
    {
        yield return ("rate chain: every story gives a sensible answer, and the chain on the board ends with it", () =>
        {
            var b = new Bench("rate-chain", 2); var e = (RateChain)b.E;
            for (int kind = 0; kind < RateChain.Unknowns.Length; kind++)
                for (int i = 0; i < 40; i++)
                {
                    var s = e.Make(kind); string what = RateChain.Unknowns[kind];
                    Is(s.Answer > 0 && !double.IsNaN(s.Answer), what + ": a positive answer");
                    if (kind == RateChain.Purity) Is(s.Answer > 55 && s.Answer < 100, what + ": a purity below 100 %");
                    if (kind == RateChain.MassLeft) Is(s.Answer < s.Mass, what + ": some metal was used");
                    Is(s.Chain.Length == 4, what + ": four links");
                }
            b.Pick("unknown", RateChain.Unknowns[RateChain.Purity]); Is(e.Link(0) == "", "the chain starts empty");
            for (int i = 0; i < 4; i++) b.Press("next");
            Is(e.Link(3).Contains("%") && e.StepNow == 4, "the last link gives the purity");
            b.Record(); Is(b.E.Table.Rows.Count == 1, "the answer can be recorded");
        });
        yield return ("rate chain: the questions, with slips that differ from the answers, for many seeds", () =>
        {
            for (int seed = 1; seed <= 40; seed++)
            {
                var c = new Bench("rate-chain", seed);
                foreach (var q in c.E.Questions.Where(q => q.Answer != null))
                    foreach (var s in q.Slips.Where(s => s.Value != null)) Is(Math.Abs(s.Value() - q.Answer()) > 0.04 * Math.Abs(q.Answer()), $"seed {seed}, {q.Concept}: the slip {s.Code} differs from the answer");
                for (int i = 0; i < 4; i++) c.Press("next"); c.Record(); Is(c.AnswerAll() == c.E.Questions.Sum(q => q.Marks), $"seed {seed}: right answers earn every mark");
            }
        });
    }
}
