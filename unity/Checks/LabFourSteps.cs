using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> FourSteps()
    {
        yield return ("organic-four-steps: one card is right in each step, and it uses the words that the marking guidelines want", () =>
        {
            var b = new Bench("organic-four-steps", 3); var e = (OrganicFourSteps)b.E; int pressure = 0;
            for (int q = 0; q < e.Count; q++)
            {
                string best = e.Best; b.Pick("what", e.WhatChanged);
                var steps = Enumerable.Range(1, 4).Select(k => e.Controls.OfType<LabChoice>().First(c => c.Id == "step" + k)).ToArray(); var right = new string[4];
                for (int k = 0; k < 4; k++)
                    foreach (var o in steps[k].Options)
                    {
                        if (!steps[k].Enabled()) { right[k] = steps[k].Picked; break; }
                        b.Pick(steps[k].Id, o); for (int j = 0; j < 4; j++) if (j != k && steps[j].Enabled()) b.Pick(steps[j].Id, steps[j].Options[0]);
                        b.Press("check"); if (!steps[k].Enabled() || e.Message.StartsWith("Four steps")) right[k] = o; else Is(e.Message.Contains("costs a mark"), e.Message);
                        if (e.Message.StartsWith("Four steps")) { for (int j = k + 1; j < 4; j++) right[j] = steps[j].Picked; break; }
                    }
                Is(e.Message.StartsWith("Four steps"), $"{string.Join(", ", e.Compounds)}: {e.Message}");
                // The right cards, checked against the rules of the marking guidelines.
                Is(right[1].Contains(best) && right[1].Contains("forces") && !right[1].Contains("bonds"), right[1]);
                Is(right[2].Contains("overcome") && right[2].Contains("More energy") && right[2].Contains(best), right[2]);
                bool three = e.Compounds.Length == 3; if (e.AboutPressure) pressure++;
                Is(right[3].Contains(best) && right[3].Contains(e.AboutPressure ? (three ? "lowest vapour" : "lower vapour") : (three ? "highest boiling" : "higher boiling")), right[3]);
                Is(!three || right[1].Contains("strongest"), right[1]);
                if (e.WhatChanged.StartsWith("The functional")) foreach (var n in e.Compounds) { var s = OrganicPassports.SeriesOf(n); string f = s == OrganicPassports.Series.Alcohol || s == OrganicPassports.Series.CarboxylicAcid ? "hydrogen bonds" : s == OrganicPassports.Series.Alkane ? "London forces" : "dipole–dipole forces"; Is(right[0].Contains($"{n}: {f}"), right[0]); }
                else Is(right[0].Contains(best), right[0]);
                if (q < 3) b.Record(); b.Press("next");
            }
            Is(pressure > 0 && pressure < e.Count, "boiling points and vapour pressures");
            Is(b.AnswerAll() == b.E.Total, "full marks");
        });
    }
}
