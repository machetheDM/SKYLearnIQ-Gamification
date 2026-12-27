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
                var b = new Bench("titration-oxalic", seed); b.Pick("part", "2. Titrate");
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
            var b = new Bench("titration-oxalic", 3); b.Pick("part", "2. Titrate");
            b.Press("indicator").Wait(2).Set("tap", 9).Wait(5).Set("tap", 0).Wait(1);
            b.E.Record(); Is(b.E.Table.Rows.Count == 0 && b.E.Message.Contains("Burette scale"), b.E.Message);
            b.Pick("view", "Burette scale"); b.Set("line", Titration(b).Level - 0.3); b.E.Record();
            Is(b.E.Table.Rows.Count == 0 && b.E.Message.Contains("top edge"), b.E.Message);
            b.Set("line", Titration(b).Level); b.Record();
        });
        yield return ("oxalic titration: every instrument is named and its use given, and wrong answers get a hint", () =>
        {
            string[] names = { "Burette", "Tap of the burette", "Retort stand and clamp", "Pipette", "Conical flask", "White tile", "Funnel", "Volumetric flask" };
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("titration-oxalic", seed); var e = b.E; var name = e.Controls.OfType<LabChoice>().First(c => c.Id == "name"); var use = e.Controls.OfType<LabChoice>().First(c => c.Id == "use");
                Is(name.Visible() && !e.Controls.First(c => c.Id == "indicator").Visible(), "part 1 comes first");
                var found = new HashSet<string>();
                for (int k = 0; k < names.Length; k++)
                {
                    string right = null; int tries = 0;
                    foreach (var n in name.Options) { if (right != null) break; b.Pick("name", n).Pick("use", use.Options[0]).Press("check"); tries++; if (e.Message.StartsWith("Yes") || e.Message.StartsWith("Right") || e.Message.StartsWith("You know")) right = n; }
                    Is(right != null && tries >= 1, "one name is right"); found.Add(right);
                    if (!e.Message.StartsWith("Right") && !e.Message.StartsWith("You know"))
                    {
                        bool ok = false; foreach (var u in use.Options) { if (ok) break; b.Pick("name", right).Pick("use", u).Press("check"); ok = e.Message.StartsWith("Right") || e.Message.StartsWith("You know"); if (ok) Is(Array.IndexOf(use.Options, u) == Array.IndexOf(names, right), $"{right}: {u}"); }
                        Is(ok, "one use is right");
                    }
                }
                Is(found.Count == names.Length && !name.Visible() && e.Message.StartsWith("You know"), "all eight named: " + e.Message);
                b.Pick("part", "2. Titrate").Press("indicator").Wait(2); Is(e.Controls.First(c => c.Id == "tap").Visible(), "then the titration");
            }
        });
        yield return ("back titration: a careful learner finds the purity, and the two reactions add up", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("titration-back", seed); var e = (BackTitration)b.E;
                Is(!e.Controls.First(c => c.Id == "tap").Enabled(), "no titration before reaction 1");
                for (int run = 0; run < 3; run++)
                {
                    b.Press("limestone").Until(() => !e.Controls.First(c => c.Id == "limestone").Visible() && (e.Controls.First(c => c.Id == "indicator").Visible() || e.Controls.First(c => c.Id == "evidence").Visible()), 30);
                    if (run == 0) { b.Pick("evidence", "The bubbles stopped"); Is(e.Message.Contains("enough"), e.Message); b.Pick("evidence", "The acid was added in excess, so the solution stays acidic"); }
                    b.Press("indicator").Wait(2);
                    // Fast to a little before the end, as a learner does after the rough run, then drop by drop.
                    double near = run > 0 ? b.E.Table.Rows[0][2].Number - 2 : e.Endpoint - 4; b.Set("tap", 8).Until(() => Titration(b).Added > near);
                    b.Set("tap", run == 0 ? 3 : 1).Until(() => Pinkness(b) > 0.2 && Settled(b)).Set("tap", 0).Wait(1);
                    ReadScale(b); b.Record();
                    if (run < 2) { b.Pick("view", "Bench"); b.Press("fresh").Wait(1); }
                }
                Is(b.E.Table.Rows.Skip(1).All(r => r[3].Text == "Faint pink"), "accurate runs end faint pink");
                // The purity worked out from the readings only: n(HCl) used = 0,02 − 0,25 V, and CaCO₃ : HCl = 1 : 2, M = 100.
                double v = b.E.Table.Rows.Where(r => r[3].Text == "Faint pink").Average(r => r[2].Number) / 1000, purity = (0.02 - 0.25 * v) / 2 * 100 / 1.0 * 100;
                Close(purity, e.Purity * 100, 1.2, $"seed {seed}: purity");
                Close(b.Q("Percentage purity").Answer(), purity, 0.01, "the question agrees with the readings");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("back titration: forgetting to subtract, and the ratio of the titration, are recognised", () =>
        {
            var q = new Bench("titration-back", 2).Q("Percentage purity"); var bad = q.Slips.First(s => s.Code == "forgot-subtract").Value();
            q.Type(bad.ToString(System.Globalization.CultureInfo.InvariantCulture)); Is(q.Codes[0] == "forgot-subtract" && !q.Closed, q.Codes[0]);
            var r = new Bench("titration-back", 2).Q("Percentage purity"); r.Type(r.Slips.First(s => s.Code == "titration-ratio").Value().ToString(System.Globalization.CultureInfo.InvariantCulture)); Is(r.Codes[0] == "titration-ratio", r.Codes[0]);
        });
        yield return ("oxalic titration: forgetting the mole ratio is recognised", () =>
        {
            var q = new Bench("titration-oxalic").Q("Concentration from a titration");
            q.Type((q.Answer() / 2).ToString(System.Globalization.CultureInfo.InvariantCulture));
            Is(q.Codes[0] == "mole-ratio" && !q.Closed, q.Codes[0]);
        });

        yield return ("standard solution: careful work gives the right concentration, and mistakes show", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("standard-solution", seed);
                double good = Prepare(b, 126, 3, 0);
                double wanted = Num(b.Read("Concentration to make"));
                Close(good / wanted, 1, 0.012, "careful work");
                Close(b.Q("Concentration from the mass").Answer() / good, 1, 0.012, "the calculated concentration agrees with the real one");
                b.Press("again");
                // Compared with the mass weighed, so that a small weighing error cannot hide the loss.
                double Weighed() => b.E.Table.Rows.Last()[0].Number / 126 / 0.25;
                good = Prepare(b, 126, 0, 0); Is(good / Weighed() < 0.978, $"without rinsing it is too dilute: {good / Weighed()}");
                b.Press("again");
                good = Prepare(b, 126, 3, 5); Is(good / Weighed() < 0.988, "overfilled it is too dilute");
                b.Press("again");
                Close(Prepare(b, 90, 3, 0) / wanted, 90 / 126.0, 0.015, "without the crystal water in M it is far too dilute");
                Is(b.E.Table.Rows.Select(r => r[2].Text).SequenceEqual(new[] { "To the mark", "To the mark", "Above the mark", "To the mark" }), "volumes");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("standard solution: the flask holds 250 cm³ at its mark", () =>
        {
            var m = Kit.Get("MeasuringFlask"); Close(m.LevelFor(250), m.Anchors["Mark"].Y, 0.003, "mark");
        });
        yield return ("vinegar: a careful learner finds each brand's acid and judges the label", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                int brand = seed % 3; string name = ((LabChoice)new Bench("titration-vinegar", seed).E.Controls.First(c => c.Id == "vinegar")).Options[brand];
                var b = new Bench("titration-vinegar", seed);
                for (int run = 0; run < 3; run++)
                {
                    b.Pick("vinegar", name).Pick("dilute", "Dilute 10 times").Press("prepare").Wait(11);
                    if (run > 0) { double near = b.E.Table.Rows[0][3].Number - 1.5; b.Set("tap", 9).Until(() => Titration(b).Added > near); }
                    b.Set("tap", run == 0 ? 3 : 1).Until(() => Pinkness(b) > 0.2 && Settled(b)).Set("tap", 0).Wait(1);
                    ReadScale(b); b.Record();
                    if (run < 2) b.Press("fresh");
                }
                double p = b.Q("Percentage of acid").Answer(), label = brand == 2 ? 6 : 5;
                Is(p > 4 && p < 6.4, name + ": " + p);
                var q = b.Q("Check the label"); Is(q.Options[q.Right].StartsWith(p < label * 0.95 ? "The vinegar has clearly less" : "The label agrees"), $"{name} has {p} %, but the right answer is: {q.Options[q.Right]}");
                Is(b.Q("Check the label").Ask.Contains(name), "the question is about the tested brand");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("vinegar: undiluted vinegar empties the burette without an endpoint", () =>
        {
            var b = new Bench("titration-vinegar", 2);
            b.Press("prepare").Wait(11).Set("tap", 10).Until(() => Titration(b).Level >= 50).Wait(1);
            Is(Pinkness(b) < 0.2 && b.E.Message.Contains("too concentrated"), b.E.Message);
        });
        yield return ("indicators: ranges, colours and the volumes where they change", () =>
        {
            foreach (var i in Indicator.All) Is(i.Change(i.Low) < 0.12 && i.Change(i.High) > 0.88, i.Name);
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("indicator-choice", seed);
                double equal = b.Q("Read the equivalence point").Answer();
                Cell[] Run(string pair, string indicator)
                {
                    b.Pick("pair", pair).Pick("indicator", indicator).Set("tap", 9).Until(() => Titration(b).Added > 38).Set("tap", 0).Wait(0.5).Record();
                    b.Press("fresh"); return b.E.Table.Rows.Last();
                }
                foreach (var i in Indicator.All) { var r = Run("HCl + NaOH", i.Name); Close(r[2].Number, equal, 0.45, "HCl + NaOH, " + i.Name); Close(r[3].Number, equal, 0.16, "HCl + NaOH, " + i.Name); }
                var good = Run("CH₃COOH + NaOH", "Phenolphthalein"); Close(good[2].Number, equal, 0.16, "right indicator"); Close(good[3].Number, equal, 0.16, "right indicator");
                var bad = Run("CH₃COOH + NaOH", "Methyl orange"); Is(bad[3].Number < equal * 0.4, "methyl orange changes far too early");
                good = Run("HCl + NH₃", "Methyl orange"); Close(good[3].Number, equal, 0.15, "right indicator");
                Is(Run("HCl + NH₃", "Phenolphthalein")[3].Text != null, "phenolphthalein never finishes with ammonia");
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("strong and weak acids: a dilute strong acid beats a concentrated weak one", () =>
        {
            for (int seed = 1; seed <= 4; seed++)
            {
                var b = new Bench("strong-weak-acids", seed);
                foreach (var acid in new[] { "Hydrochloric acid", "Ethanoic acid" })
                    foreach (var c in new[] { "1,0 mol·dm⁻³", "0,1 mol·dm⁻³" }) b.Pick("acid", acid).Wait(1.5).Pick("concentration", c).Wait(1.5).Press("magnesium").Wait(14).Record();
                var r = b.E.Table.Rows; // HCl 1,0; HCl 0,1; ethanoic 1,0; ethanoic 0,1
                Close(r[0][3].Number, 0, 0.05, "pH"); Close(r[1][3].Number, 1, 0.05, "pH"); Close(r[2][3].Number, 2.4, 0.05, "pH"); Close(r[3][3].Number, 2.9, 0.05, "pH");
                Is(r.All(row => row[4].Number > 0), "every acid makes some gas");
                for (int i = 0; i < 3; i++) Is(r[i][2].Number > r[i + 1][2].Number * 1.3 && r[i][4].Number > r[i + 1][4].Number, "order of current and gas in row " + i);
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("salts: every tube's colour gives the right pH and result", () =>
        {
            var expected = new Dictionary<string, (int, string)> { ["NaCl"] = (7, "Neutral"), ["NH₄Cl"] = (5, "Acidic"), ["CH₃COONa"] = (9, "Basic"), ["Na₂CO₃"] = (12, "Basic"), ["KNO₃"] = (7, "Neutral") };
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("hydrolysis-salts", seed);
                foreach (var s in ((LabChoice)b.E.Controls[0]).Options)
                {
                    b.Pick("salt", s).Wait(1).Press("drop").Wait(4);
                    int ph = 0; for (int k = 1; k <= 14 && ph == 0; k++) { b.Set("match", k).Wait(0.5); int n = b.E.Table.Rows.Count; b.E.Record(); if (b.E.Table.Rows.Count > n) ph = k; }
                    var row = b.E.Table.Rows.Last();
                    if (expected.TryGetValue(s, out var e)) { Close(ph, e.Item1, 1, s); Is(row[3].Text == e.Item2, s + " " + row[3].Text); }
                    else { var q = b.Q("The unknown salt"); Is(q.Options[q.Right] == (row[3].Text == "Acidic" ? "A strong acid and a weak base" : "A weak acid and a strong base"), "salt X"); }
                }
                Is(b.AnswerAll() == b.E.Total, "full marks");
            }
        });
        yield return ("mine water: the calculated lime makes the stream safe; half and double don't", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
                foreach (var part in new[] { 1, 0.5, 2, 1.05 })
                {
                    var b = new Bench("mine-drainage", seed);
                    double volume = Num(b.Read("Water in the tank")), needed = 0.01 * volume * 1000 / 2 * 74 / 1000 * part;
                    while (needed > 0) { double some = Math.Min(800, needed); b.Set("dose", some).Press("add").Wait(6.5); needed -= some; if (needed < 5) break; }
                    b.Press("release").Wait(5);
                    Is(b.E.Message.Contains("fish are fine") == (part == 1 || part == 1.05), $"{volume} m³, {part} times the lime: {b.Read("pH of the tank")} {b.E.Message}");
                    Is(b.AnswerAll() == b.E.Total, "full marks");
                }
        });
    }

    static double Num(string reading) { Question.Read(new string(reading.TakeWhile(c => char.IsDigit(c) || c == ',' || c == '−' || c == '\u00a0').ToArray()), out double v); return v; }

    /// <summary>Makes one solution as a learner would, and returns its real concentration.</summary>
    static double Prepare(Bench b, double molarMass, int rinses, double extra)
    {
        double mass = Num(b.Read("Concentration to make")) * 0.25 * molarMass;
        double Shown() => Num(b.Read("Balance"));
        b.Press("zero");
        while (Shown() < mass - 1) b.Press("scoop").Wait(1);
        for (int i = 0; i < 60 && Math.Abs(Shown() - mass) > 0.03; i++) b.Press(Shown() < mass ? "pinch" : "less").Wait(1);
        b.Press("tip").Wait(3).Press("rinse-boat").Wait(3).Press("dissolve").Wait(6).Press("transfer").Wait(4);
        for (int i = 0; i < rinses; i++) b.Press("rinse").Wait(4);
        var flask = b.E.Scene.Props.First(p => p.Model.Name == "MeasuringFlask");
        b.Set("squeeze", 10).Until(() => flask.Liquid.Volume > 238).Set("squeeze", 3).Until(() => flask.Liquid.Volume > 249 + extra * 0.9);
        if (extra == 0) { b.Pick("view", "Neck of the flask").Set("squeeze", 1).Until(() => flask.Surface.Y >= flask.Anchor("Mark").Y - 0.002); }
        b.Set("squeeze", 0).Press("mix").Wait(6).Record();
        return b.E.Table.Rows.Last()[3].Number;
    }

    static BuretteExperiment Titration(Bench b) => (BuretteExperiment)b.E;
    static void ReadScale(Bench b) { b.Pick("view", "Burette scale").Wait(1); b.Set("line", Titration(b).Level); }
    static double Pinkness(Bench b) { var c = b.E.Scene.Props.First(p => p.Model.Name == "Flask").Liquid.Colour; return (0xF0 - Convert.ToInt32(c.Substring(2, 2), 16)) / 207.0; }
    /// <summary>True once the colour has stopped changing, so that a passing flash doesn't count.</summary>
    static bool Settled(Bench b) { double before = Pinkness(b); b.Set("tap", 0).Wait(1); bool stays = Pinkness(b) > 0.2; if (!stays) b.Set("tap", 1); return stays && before > 0; }
}
