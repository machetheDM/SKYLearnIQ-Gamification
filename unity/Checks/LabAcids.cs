using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Acids()
    {
        yield return ("acids: pH agrees with the known values", () =>
        {
            AcidBase.Weak W(double c, int charge, params double[] ka) => new AcidBase.Weak(c, charge, ka);
            Close(AcidBase.PH(0, 0), 7, 0.001, "water");
            Close(AcidBase.PH(0, 0.1), 1, 0.001, "0,1 HCl");
            Close(AcidBase.PH(0.1, 0), 13, 0.001, "0,1 NaOH");
            Close(AcidBase.PH(0, 0, W(0.1, 0, AcidBase.Ethanoic)), 2.88, 0.01, "0,1 ethanoic acid");
            Close(AcidBase.PH(0.05, 0, W(0.1, 0, AcidBase.Ethanoic)), 4.74, 0.01, "half neutralised: pH = pKa");
            Close(AcidBase.PH(0.1, 0, W(0.1, 0, AcidBase.Ethanoic)), 8.87, 0.01, "0,1 sodium ethanoate");
            Close(AcidBase.PH(0, 0.1, W(0.1, 1, AcidBase.Ammonium)), 5.13, 0.01, "0,1 ammonium chloride");
            Close(AcidBase.PH(0.2, 0, W(0.1, 0, AcidBase.Carbonic1, AcidBase.Carbonic2)), 11.62, 0.03, "0,1 sodium carbonate");
        });
        yield return ("oxalic titration: a careful learner finds the concentration", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("titration-oxalic", seed);
                for (int run = 0; run < 3; run++)
                {
                    b.Press("indicator").Wait(2);
                    // Fast at first on every run but the first, then drop by drop until a pink that stays.
                    if (run > 0) { double near = b.E.Table.Rows[0][2].Number - 2; b.Set("tap", 8).Until(() => Titration(b).Added > near); }
                    b.Set("tap", run == 0 ? 3 : 1).Until(() => Pinkness(b) > 0.2 && Settled(b)).Set("tap", 0).Wait(1);
                    ReadScale(b);
                    b.Record();
                    if (run < 2) b.Press("fresh").Wait(1);
                }
                Is(b.E.Table.Rows.Skip(1).All(r => r[3].Text == "Faint pink"), "accurate runs end faint pink");
                Close(b.E.Table.Rows[1][2].Number, b.E.Table.Rows[2][2].Number, 0.25, "accurate runs agree");
                double c = b.Q("Concentration from a titration").Answer();
                Close(c * 100, Math.Round(c * 100), 0.3, "concentration is close to a whole hundredth");
                Is(c > 0.17 && c < 0.26, "concentration " + c);
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("oxalic titration: the reading must be at the bottom of the meniscus", () =>
        {
            var b = new Bench("titration-oxalic", 3);
            b.Press("indicator").Wait(2).Set("tap", 9).Wait(5).Set("tap", 0).Wait(1);
            b.E.Record(); Is(b.E.Table.Rows.Count == 0 && b.E.Message.Contains("Burette scale"), b.E.Message);
            b.Pick("view", "Burette scale"); b.Set("line", Titration(b).Level - 0.3); b.E.Record();
            Is(b.E.Table.Rows.Count == 0 && b.E.Message.Contains("top edge"), b.E.Message);
            b.Set("line", Titration(b).Level); b.Record();
        });
        yield return ("oxalic titration: forgetting the mole ratio is recognised", () =>
        {
            var q = new Bench("titration-oxalic").Q("Concentration from a titration");
            q.Type((q.Answer() / 2).ToString(System.Globalization.CultureInfo.InvariantCulture));
            Is(q.Codes[0] == "mole-ratio" && !q.Closed, q.Codes[0]);
        });
    }

    static BuretteExperiment Titration(Bench b) => (BuretteExperiment)b.E;
    static void ReadScale(Bench b) { b.Pick("view", "Burette scale").Wait(1); b.Set("line", Titration(b).Level); }
    static double Pinkness(Bench b) { var c = b.E.Scene.Props.First(p => p.Model.Name == "Flask").Liquid.Colour; return (0xF0 - Convert.ToInt32(c.Substring(2, 2), 16)) / 207.0; }
    /// <summary>True once the colour has stopped changing, so that a passing flash doesn't count.</summary>
    static bool Settled(Bench b) { double before = Pinkness(b); b.Set("tap", 0).Wait(1); bool stays = Pinkness(b) > 0.2; if (!stays) b.Set("tap", 1); return stays && before > 0; }
}
