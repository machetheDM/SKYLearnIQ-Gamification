using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>Chooses the right option of every step until the steps are done. Returns how many there were.</summary>
    static int Solve9(Bench b, Ns9Steps s) { int n = 0; while (!s.Finished) { if (++n > 200) throw new Exception(b.E.Id + ": the steps never end"); b.Pick("pick", s.Now.Options[s.Now.Right]).Press("check").Wait(0.1); } return n; }
    /// <summary>Every step gives its own help for each wrong option, never the same words twice, and the wrong one doesn't move on.</summary>
    static void Steps9(Bench b, Ns9Steps s)
    {
        int guard = 0;
        while (!s.Finished)
        {
            if (++guard > 200) throw new Exception(b.E.Id + ": the steps never end"); var m = s.Now; int done = s.Done;
            Is(m.Options.Distinct().Count() == m.Options.Length && m.Options.Length >= 2, $"{b.E.Id}: options of '{m.Ask}'");
            for (int i = 0; i < m.Options.Length; i++) if (i != m.Right) { Is(m.Help[i].Length > 8, $"{b.E.Id}: '{m.Options[i]}' needs help for '{m.Ask}'"); b.Pick("pick", m.Options[i]).Press("check"); Is(s.Done == done && b.E.Message == m.Help[i], $"{b.E.Id}: a wrong choice stays on the step: {b.E.Message}"); }
            b.Pick("pick", m.Options[m.Right]).Press("check").Wait(0.1); Is(s.Done == done + 1, $"{b.E.Id}: the right choice moves on from '{m.Ask}'");
        }
    }

    public static IEnumerable<(string, Action)> Grade9()
    {
        yield return ("grade 9 shelf: every item stands under a topic of the Grade 9 ATP with its strand, and on no other shelf", () =>
        {
            var all = Catalogue.All.Select(make => make()).ToList();
            foreach (var e in all)
            {
                Is(e is IGrade9 == Grades.Of(e).SequenceEqual(new[] { 9 }), e.Id + ": its shelf");
                if (e is IGrade9) Is(Grades.OrderIn9(e) >= 0 && Grades.Grade9Topics[Grades.OrderIn9(e)].strand == e.Subject && e.Id.StartsWith("ns9-"), e.Id + ": its topic and strand"); else Is(Grades.OrderIn9(e) == -1, e.Id + " is not in Grade 9");
            }
            Is(Grade9Lab.All.Length == all.Count(e => e is IGrade9), "every Grade 9 item is in the list");
        });
        yield return ("ns9-circuit-predictor: every change gives what the physics says, and a careful learner gets all four", () =>
        {
            const int up = 1, down = 2, same = 3, zero = 4;
            var want = new Dictionary<string, int[]>        // A₁, V₁, V₂ or A₂, bulb 1
            {
                ["0 Add one more bulb in series"] = new[] { down, same, down, down }, ["0 Add one more cell in series"] = new[] { up, up, up, up },
                ["0 Open the switch"] = new[] { zero, same, zero, zero }, ["0 Move the ammeter to the other side of the bulbs"] = new[] { same, same, same, same },
                ["1 Add one more bulb in parallel"] = new[] { up, same, same, same }, ["1 Take out bulb 2"] = new[] { down, same, same, same },
                ["1 Add one more cell in series"] = new[] { up, up, up, up }, ["1 Open the main switch"] = new[] { zero, same, zero, zero },
            };
            int seen = 0;
            for (int n = 0; n < 2; n++) foreach (var c in n == 0 ? Ns9CircuitPredictor.Series : Ns9CircuitPredictor.Parallel)
            {
                var b = new Bench("ns9-circuit-predictor", 4); var e = (Ns9CircuitPredictor)b.E;
                if (n == 1) b.Pick("network", "Bulbs in parallel"); if (c != (n == 0 ? Ns9CircuitPredictor.Series : Ns9CircuitPredictor.Parallel)[0]) b.Pick("change", c.Name);
                var a = e.Answers(); Is(a.SequenceEqual(want[n + " " + c.Name]), $"{n} {c.Name}: {string.Join(",", a)}"); seen++;
                b.Press("make"); Is(e.Message.StartsWith("Make all four"), "predictions come first");
                for (int i = 0; i < 4; i++) b.Pick("guess" + i, Ns9CircuitPredictor.Trends[a[i]]);
                string before = b.Read("A₁"); b.Press("make").Wait(1); Is(e.Message.StartsWith("All 4"), e.Message); Is((before == b.Read("A₁")) == (a[0] == same), c.Name + ": A₁ " + before + " " + b.Read("A₁"));
                foreach (var w in c.Wrong) { b.Pick("pick", w.Item1).Press("check"); Is(e.Message == w.Item2, e.Message); }
                b.Pick("pick", c.Right).Press("check"); Is(e.Table.Rows.Count == 1 && e.Table.Rows[0][2].Number == 4, c.Name + " is recorded: " + e.Message);
                b.Press("again").Wait(0.3); Is(b.Read("A₁") == before, c.Name + ": the circuit is as it was");
            }
            Is(seen == want.Count, "every change is checked");
            var x = new Bench("ns9-circuit-predictor", 1); Is(x.Read("A₁") == "0,30 A" && x.Read("V₁") == "3,0 V" && x.Read("V₂ or A₂") == "1,5 V", x.Read("A₁") + x.Read("V₁") + x.Read("V₂ or A₂"));
            x.Pick("network", "Bulbs in parallel").Wait(0.4); Is(x.Read("A₁") == "1,20 A" && x.Read("V₂ or A₂") == "0,60 A", x.Read("A₁") + x.Read("V₂ or A₂"));
        });
        yield return ("ns9-circuit-drawer: the right diagram earns 5, and each wrong part gets its own help", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("ns9-circuit-drawer", seed); var e = (Ns9CircuitDrawer)b.E; var o = new[] { Ns9CircuitDrawer.CellsOf, Ns9CircuitDrawer.SwitchOf, Ns9CircuitDrawer.BulbsOf, Ns9CircuitDrawer.AmmeterOf, Ns9CircuitDrawer.VoltmeterOf };
                for (int turn = 0; turn < 3; turn++)
                {
                    var a = e.Answers(); b.Press("check"); Is(e.Message.StartsWith("0 out of 5. Something is still missing"), e.Message);
                    for (int i = 0; i < 5; i++) b.Pick("part" + i, o[i][a[i]]);
                    for (int i = 0; i < 5; i++) for (int w = 1; w < o[i].Length; w++) if (w != a[i]) { b.Pick("part" + i, o[i][w]).Press("check"); Is(e.Message == "4 out of 5. " + Ns9CircuitDrawer.Help(i, w, a[i]), e.Message); b.Pick("part" + i, o[i][a[i]]); }
                    b.Press("check"); Is(e.Solved, e.Message); b.Press("new"); Is(!e.Solved, "a new circuit");
                }
            }
        });
    }
}
