using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> PhLadder()
    {
        yield return ("ph trainer: every solution climbs the ladder both ways, and the boxes agree with the meter", () =>
        {
            foreach (var s in PhTrainer.All)
                foreach (var way in new[] { "From c to the pH", "From the pH to c" })
                {
                    var b = new Bench("ph-trainer", 1); var e = (PhTrainer)b.E;
                    b.Pick("solution", s.Formula).Pick("way", way);
                    bool back = way.StartsWith("From the pH");
                    if (back) b.Pick("ph", Quest.Text.Num(s.Base ? 12.5 : 2.5, 1)); else b.Pick("c", Quest.Text.Num(0.02, 3));
                    Is(e.Filled == 0 && b.Read("pH") == (back ? Quest.Text.Num(e.Ph, 2) : "?"), "forwards the pH is hidden; backwards the meter gives it");
                    for (int i = 0; i < 3; i++) b.Press("next");
                    double ph = s.Base ? 14 + Math.Log10(s.Ions * e.C) : -Math.Log10(s.Ions * e.C);
                    Is(Math.Abs(ph - e.Ph) < 1e-9 && Math.Abs(e.H * e.OH - 1e-14) < 1e-20, $"{s.Formula} {way}: pH {e.Ph}, c {e.C}");
                    if (back) Is(Math.Abs(e.C - PhTrainer.ConcentrationFor(s, e.Ph)) < 1e-12, "c from the pH");
                    Is(b.E.Scene.Signs.Any(x => x.Visible && x.Text == Quest.Text.Num(e.Ph, 2)), "the meter shows the pH");
                    Is(b.E.Scene.Signs.Count(x => x.Visible && x.Text.Contains("?")) == 0, "every box is filled");
                    b.Record(); b.E.Record(); Is(b.E.Table.Rows.Count == 1, "one row for each ladder");
                    b.Press("next"); Is(e.Filled == 0, "start again");
                }
            // Two ions for each H₂SO₄: half the concentration of HCl gives the same pH.
            Is(Math.Abs(PhTrainer.PhOf(PhTrainer.All[2], 0.005) - PhTrainer.PhOf(PhTrainer.All[0], 0.01)) < 1e-9, "H₂SO₄ gives two H₃O⁺");
            Is(Math.Abs(PhTrainer.PhOf(PhTrainer.All[5], 0.05) - 13) < 1e-9, "0,05 mol·dm⁻³ Ba(OH)₂ has pH 13");
        });
        yield return ("ph trainer: every learner's numbers work out, and every slip gives another answer", () =>
        {
            for (int seed = 1; seed <= 25; seed++)
            {
                var b = new Bench("ph-trainer", seed);
                foreach (var q in b.E.Questions.Where(q => q.IsNumber))
                {
                    double a = q.Answer(); Is(a > 0 && !double.IsInfinity(a), $"{q.Concept}: {a}");
                    if (q.Unit == "") Is(a < 14, $"{q.Concept}: pH {a}");
                    foreach (var s in q.Slips)
                    {
                        double v = s.Value(), room = q.Unit == "" ? 0.1 : Math.Abs(a) * 0.1;
                        Is(!double.IsNaN(v) && Math.Abs(v - a) > room, $"{q.Concept}: slip {s.Code} gives {v}, too close to {a}");
                    }
                    Is(q.Working().Length >= 2, q.Concept + " has working");
                    q.Show(); for (int i = 0; i < 3; i++) b.Press("next");
                    var e = (PhTrainer)b.E;
                    Is(q.Unit == "" ? Math.Abs(e.Ph - a) < 1e-9 : q.Concept.StartsWith("[OH") ? Math.Abs(e.OH - a) < 1e-12 : Math.Abs(e.C - a) < 1e-12, $"{q.Concept}: Show puts its numbers on the bench");
                }
            }
        });
    }
}
