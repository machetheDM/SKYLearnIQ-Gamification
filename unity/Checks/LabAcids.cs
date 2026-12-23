using System;
using System.Collections.Generic;
using System.Linq;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Acids()
    {
        yield return ("oxalic titration: a careful learner finds the concentration", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = new Bench("titration-oxalic", seed);
                for (int run = 0; run < 3; run++)
                {
                    b.Press("indicator");
                    // Fast at first on every run but the first, then drop by drop until a pink that stays.
                    if (run > 0) { double near = b.E.Table.Rows[0][2].Number - 2; double begin = Level(b); b.Set("tap", 5).Until(() => Level(b) - begin > near); }
                    b.Set("tap", run == 0 ? 3 : 1).Until(() => Pinkness(b) > 0.2).Set("tap", 0).Wait(1).Record();
                    if (run < 2) b.Press("fresh");
                }
                Is(b.E.Table.Rows.Skip(1).All(r => r[3].Text == "Faint pink"), "accurate runs end faint pink");
                double c = b.Q("Concentration from a titration").Answer();
                Close(c * 100, Math.Round(c * 100), 0.35, "concentration is close to a whole hundredth");
                Is(c > 0.17 && c < 0.26, "concentration " + c);
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("oxalic titration: forgetting the mole ratio is recognised", () =>
        {
            var q = new Bench("titration-oxalic").Q("Concentration from a titration");
            q.Type((q.Answer() / 2).ToString(System.Globalization.CultureInfo.InvariantCulture));
            Is(q.Codes[0] == "mole-ratio" && !q.Closed, q.Codes[0]);
        });
    }
    static double Level(Bench b) { Quest.Lab.Question.Read(b.Read("Burette reading").Split('c')[0], out double v); return v; }
    static double Pinkness(Bench b) { var c = b.E.Scene.Props.First(p => p.Model.Name == "Flask").Liquid.Colour; return (0xF0 - Convert.ToInt32(c.Substring(2, 2), 16)) / 207.0; }
}
