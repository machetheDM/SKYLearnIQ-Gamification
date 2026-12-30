using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> CircuitsChainTests()
    {
        yield return ("exam-circuit-chain: every link of every chain agrees with the solved circuit", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-circuit-chain", seed); var e = (CircuitsChain)b.E;
                string Way(double before, double after) => Math.Abs(after - before) < 1e-9 * Math.Max(1, Math.Abs(before)) ? CircuitsChain.Same : after > before ? CircuitsChain.Up : CircuitsChain.Down;
                double r = e.Inner, r1 = e.R1, up = r1 + 4;
                // 1.1 and 1.2: S closes.
                var expect11 = new[] { Way(r1 + e.Rp(false), r1 + e.Rp(true)), Way(e.I(false, r1, r), e.I(true, r1, r)), Way(e.I(false, r1, r) * r, e.I(true, r1, r) * r), Way(e.V(false, r1, r), e.V(true, r1, r)) };
                var expect12 = new[] { Way(e.I(false, r1, r), e.I(true, r1, r)), Way(e.I(false, r1, r) * r1, e.I(true, r1, r) * r1), Way(e.A2(false, r1, r) * 0 + e.V(false, r1, r) - e.I(false, r1, r) * r1, e.V(true, r1, r) - e.I(true, r1, r) * r1), Way(e.A2(false, r1, r), e.A2(true, r1, r)) };
                var expect15 = new[] { Way(r1 + e.Rp(false), up + e.Rp(false)), Way(e.I(false, r1, r), e.I(false, up, r)), Way(e.I(false, r1, r) * r, e.I(false, up, r) * r), Way(e.V(false, r1, r), e.V(false, up, r)) };
                foreach (var (concept, expect) in new[] { ("Chain: voltmeter after a branch is added", expect11), ("Chain: ammeter in a branch", expect12), ("Chain: the rheostat is turned up", expect15) })
                {
                    var q = b.Q(concept); var got = q.Gaps.All.Select(g => g.Options[g.Right]).ToArray();
                    Is(got.SequenceEqual(expect), $"seed {seed}, {concept}: {string.Join(", ", got)} against {string.Join(", ", expect)}");
                }
                Is(e.V(false, r1, 2 * r) < e.V(false, r1, r), "a warm battery gives a smaller terminal pd");
                // The meters in the scene agree with the formulas.
                b.AnswerAll(); b.Q("Chain: voltmeter after a branch is added").Prove(); b.Wait(0.2);
                Close(Math.Abs(e.Meter("V").Volts), e.V(true, r1, r), 1e-6, "V with S closed"); Close(Math.Abs(e.Meter("A₂").Amps), e.A2(true, r1, r), 1e-6, "A₂ with S closed");
                b.Q("A warm battery").Show(); b.Wait(0.2); Close(Math.Abs(e.Meter("V").Volts), e.V(false, r1, 2 * r), 1e-6, "V with a warm battery");
                Is(b.Q("Internal resistance from two readings").Answer() == r && b.E.Got == b.E.Questions.Sum(q => q.Marks), "right answers earn every mark");
            }
        });
        yield return ("exam-circuit-chain: the meters stay hidden until their chain is answered", () =>
        {
            var b = new Bench("exam-circuit-chain", 3);
            Is(CircuitsHidden(b, "V") && CircuitsHidden(b, "A") && CircuitsHidden(b, "A₂"), "all three meters are hidden at first");
            Bench.Answer(b.Q("Chain: voltmeter after a branch is added")); Is(!CircuitsHidden(b, "V") && CircuitsHidden(b, "A₂"), "V shows after its chain");
        });
    }
}
