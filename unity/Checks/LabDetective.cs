using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Detective()
    {
        yield return ("organic-detective: every arrow agrees with the C–C bonds and the C atoms, and each diagram has one answer", () =>
        {
            foreach (var (from, to, type) in OrganicDetective.AllEdges)
            {
                int a = OrganicNames.Get(from).Count("C"), c = OrganicNames.Get(to).Count("C"); Is(type == "Cracking" ? c < a : c == a, $"{from} → {to}: C atoms");
                if (type == "Cracking") continue;
                bool add = type == "Hydrogenation" || type == "Hydration" || type == "Hydrohalogenation" || type == "Halogenation" && Unsaturated(from), take = type.StartsWith("De");
                Is(add ? Unsaturated(from) && !Unsaturated(to) : take ? !Unsaturated(from) && Unsaturated(to) : !Unsaturated(from) && !Unsaturated(to), $"{from} → {to}: {type}");
            }
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("organic-detective", seed); var e = (OrganicDetective)b.E; string L(int i) => "ABCDEFG"[i].ToString();
                for (int d = 0; d < 7; d++)
                {
                    var names = e.Names; var types = e.StepTypes; Is(names.Length == Math.Min(6, 2 + d) + 1, "the board grows");
                    Is(e.KnownBoxes.Any(k => k) && e.KnownTypes.Any(k => !k), "something known, something to find");
                    int hidden = Enumerable.Range(0, names.Length).First(i => !e.KnownBoxes[i] || i == names.Length - 1);
                    if (!e.KnownBoxes[hidden]) { var c = e.Controls.OfType<LabChoice>().First(x => x.Id == "box" + L(hidden)); b.Pick(c.Id, c.Options.First(o => o != names[hidden])).Press("check"); Is(e.Message.Contains("still to solve") && !types.Any(t => e.Message.Contains(t.ToLowerInvariant() + ".")), e.Message); }
                    for (int i = 0; i < names.Length; i++) if (!e.KnownBoxes[i]) b.Pick("box" + L(i), names[i]);
                    for (int i = 0; i < types.Length; i++) if (!e.KnownTypes[i]) b.Pick("type" + (i + 1), types[i]);
                    b.Press("check"); Is(e.Message.StartsWith("Case closed"), e.Message);
                    if (d < 3) b.Record(); b.Press("next");
                }
                if (seed == 1) Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
    }
}
