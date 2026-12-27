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
