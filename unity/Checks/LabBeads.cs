using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Beads()
    {
        yield return ("oxalic titration: the bead board pairs one acid bead with two NaOH beads, and shows the excess", () =>
        {
            var b = new Bench("titration-oxalic", 2); b.Pick("part", "2. Titrate");
            string Board() => b.E.Scene.Signs.First(s => s.Visible && (s.Text.StartsWith("Each bead") || s.Text.Contains("paired"))).Text; b.Wait(0.1);
            Is(Board().Contains("0,0005 mol"), Board());
            b.Press("indicator").Wait(2).Set("tap", 3).Until(() => Board().StartsWith("2 of 5")).Set("tap", 0);
            Is(Board().Contains("4 NaOH") || Board().Contains("5 NaOH"), Board());
            b.Set("tap", 2).Until(() => Pinkness(b) > 0.2 && Settled(b)).Set("tap", 0).Wait(1);
            Is(Board().StartsWith("All 5 paired, with 10 NaOH"), Board());
            b.Set("tap", 9).Wait(6).Set("tap", 0).Wait(1); Is(Board().Contains("in excess"), Board());
            b.Pick("beads", "Hidden").Wait(0.1); Is(!b.E.Scene.Signs.Any(s => s.Visible && s.Text.Contains("paired")), "the board can be hidden");
        });
    }
}

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> BackVariations()
    {
        yield return ("back titration: the variations of the papers work out, and every mistake gives another answer", () =>
        {
            string[] concepts = { "A diprotic acid in excess", "A base in excess", "The pH of the excess", "Only a sample is titrated", "An unknown metal carbonate" };
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("titration-back", seed);
                foreach (var c in concepts)
                {
                    var q = b.Q(c); double a = q.Answer(); Is(a > 0, $"{c}: {a}");
                    if (q.Unit == "%") Is(a > 40 && a < 100, $"{c}: {a} %");
                    foreach (var s in q.Slips) { double v = s.Value(); Is(Math.Abs(v - a) > Math.Abs(a) * 0.05, $"{c}: slip {s.Code} gives {v}, too close to {a}"); }
                    Is(q.Working().Length >= 3, c + " has working");
                }
                // The molar mass names one metal only, as in the periodic table.
                var m = b.Q("An unknown metal carbonate").Answer(); var name = b.Q("Name the metal"); var ar = new Dictionary<string, double> { ["Magnesium"] = 24, ["Calcium"] = 40, ["Zinc"] = 65, ["Barium"] = 137 };
                Is(Math.Abs(ar[name.Options[name.Right]] + 60 - m) < 2 && ar.Values.Count(x => Math.Abs(x + 60 - m) < 10) == 1, $"M = {m}");
            }
        });
    }
}
