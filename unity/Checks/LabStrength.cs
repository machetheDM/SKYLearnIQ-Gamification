using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Strength()
    {
        yield return ("strength board: the twelve substances and eight solutions go only where they belong", () =>
        {
            var b = new Bench("acids-strength", 3); var e = (AcidsStrength)b.E;
            foreach (var (formula, _, column, _) in AcidsStrength.Substances)
            {
                int wrong = (column + 1) % 4; b.Pick("item", formula).Pick("put", AcidsStrength.Columns[wrong]).Press("place");
                Is(!b.E.Scene.Signs.Any(s => s.Visible && s.Text.Split('\n').Contains(formula) && s.Text != formula), formula + " is not placed in the wrong column");
                b.Pick("item", formula).Pick("put", AcidsStrength.Columns[column]).Press("place");
            }
            Is(e.Right == 12 && e.Tries == 24, $"{e.Right} of {e.Tries}");
            b.Pick("part", "2 Strength or concentration");
            foreach (var (label, strong, concentrated) in AcidsStrength.Solutions)
                b.Pick("solution", label).Pick("strength", strong ? "Strong" : "Weak").Pick("conc", concentrated ? "Concentrated" : "Dilute").Press("place");
            Is(e.Right == 20, "every solution is placed first time");
            Is(AcidsStrength.Solutions.Count(s => s.strong && s.concentrated) == 2 && AcidsStrength.Solutions.Count(s => !s.strong && !s.concentrated) == 2, "two in each square");
        });
        yield return ("strength board: the lamps follow the ions, and the Ka table goes from strongest to weakest", () =>
        {
            var b = new Bench("acids-strength", 3); var e = (AcidsStrength)b.E; b.Pick("part", "3 Lamps and ions").Press("switch").Wait(0.2);
            Is(e.Switched && e.Glow(1) > e.Glow(0) && e.Glow(0) > 5 * e.Glow(2), "H₂SO₄ brightest, then HCl, and CH₃COOH dim");
            var k = AcidsStrength.Kas.Select(x => x.ka).ToArray(); Is(k.Zip(k.Skip(1), (x, y) => x > y).All(z => z), "the table is in order");
            for (int seed = 1; seed <= 20; seed++)
            {
                var q = new Bench("acids-strength", seed).Q("The stronger acid from K<sub>a</sub>");
                var best = AcidsStrength.Kas.Where(x => q.Ask.Contains($"K<sub>a</sub>({x.formula})")).OrderByDescending(x => x.ka).First();
                Is(q.Options[q.Right].StartsWith(best.formula), $"{q.Ask} -> {q.Options[q.Right]}");
            }
        });
    }
}
