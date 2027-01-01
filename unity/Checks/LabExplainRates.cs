using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;
using X = Quest.Lab.ExplainRatesEquilibrium;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> ExplainRates()
    {
        yield return ("explain it: Le Chatelier's chains follow the rules for every reaction and change", () =>
        {
            var haber = X.Reactions[0]; var no2 = X.Reactions[2]; var hi = X.Reactions[4];
            Is(X.Explain(haber, X.Hotter).Favoured == X.Reverse && X.Explain(haber, X.Hotter).Kc == "decreases", "heat shifts an exothermic reaction back, and Kc falls");
            Is(X.Explain(no2, X.Hotter).Favoured == X.Forward && X.Explain(no2, X.Hotter).Kc == "increases", "heat shifts an endothermic reaction forward, and Kc rises");
            Is(X.Explain(haber, X.Squeeze).Favoured == X.Forward && X.Explain(no2, X.Squeeze).Favoured == X.Reverse && X.Explain(hi, X.Squeeze).Favoured == X.Neither, "pressure favours fewer gas molecules");
            foreach (var r in X.Reactions) for (int c = 0; c < X.Changes.Length; c++)
            {
                if (!X.Possible(r, c)) continue; var x = X.Explain(r, c);
                Is(x.Links.Length == 4 && x.Links.All(l => l.EndsWith(".")), r.Equation + ", " + X.Changes[c] + ": four links");
                Is(c == X.Hotter || c == X.Cooler || x.Kc == "stays the same", "only temperature changes Kc");
                Is(c != X.Catalyst && c != X.AddSolid || x.Favoured == X.Neither, "a catalyst or a solid shifts nothing");
                Is(X.Explain(r, c == X.Hotter ? X.Cooler : c).Favoured != x.Favoured || c != X.Hotter || x.Favoured == X.Neither, "heating and cooling favour opposite reactions");
            }
        });
        yield return ("explain it: the board builds each chain, and the questions can be answered with different options", () =>
        {
            var b = new Bench("explain-rates-equilibrium", 3); var e = (X)b.E;
            Is(e.Link(0) == "", "the chain starts empty");
            for (int i = 0; i < 4; i++) b.Press("next"); Is(e.Link(3).Contains("NH₃") && e.StepNow == 4, "four links for Le Chatelier");
            b.Pick("mode", "Collision theory").Pick("factor", X.Factors[1]); for (int i = 0; i < 4; i++) b.Press("next");
            Is(e.Link(1).Contains("E ≥ Ea") && e.Link(3).Contains("increases"), "temperature works through the energy of the particles");
            Is(b.AnswerAll() == b.E.Questions.Sum(q => q.Marks), "right answers earn every mark");
            foreach (var q in b.E.Questions.Where(q => q.Gaps != null)) foreach (var g in q.Gaps.All) Is(g.Options.Distinct().Count() == g.Options.Length && g.Help != "", q.Concept + ": the options differ, and each gap has help");
        });
    }
}
