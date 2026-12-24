using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>The number that follows a word in the problem, such as the volume before " cm³ of a".</summary>
    static double AcidsNumber(ExamProblem e, string pattern)
    {
        var m = System.Text.RegularExpressions.Regex.Match(string.Join(" ", e.Problem), pattern);
        Is(m.Success && Question.Read(m.Groups[1].Value, out _), $"{e.Id}: the problem has no value for {pattern}");
        Question.Read(m.Groups[1].Value, out double v); return v;
    }
    /// <summary>Beads of one colour on the mole board.</summary>
    static int AcidsBeads(Experiment e, string colour) => e.Scene.Dots.Count(d => d.Colour == colour);
    static void AcidsShow(Bench b, string concept) { b.Q(concept).Show(); b.Wait(9); }
    static void AcidsProve(Bench b, string concept) { b.Q(concept).Prove(); b.Wait(9); }

    public static IEnumerable<(string, Action)> ExamAcids()
    {
        yield return ("exam-acids-antacid: the tablet, the acid and the beads agree", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-acids-antacid", seed); var e = (ExamProblem)b.E;
                double acid = AcidsNumber(e, @"into (\S+) cm³") * AcidsNumber(e, @"cm³ of a (\S+) mol") / 1000, alkali = AcidsNumber(e, @"exactly (\S+) cm³") * AcidsNumber(e, @"exactly \S+ cm³ of a (\S+) mol") / 1000;
                AcidsShow(b, "Moles of acid left over"); var flask = e.Scene.Props.First(p => p.Model.Name == "Flask");
                Is(!e.Scene.Signs.Any(s => s.Text.Contains(Quest.Text.Num(alkali, 4))), "Show does not give the answer");
                b.AnswerAll(); Is(e.Percent == 100, "all right");
                AcidsProve(b, "Moles of acid left over"); Is(AcidsBeads(e, "DC2626") == 0, "no acid is left at the end point"); Close(flask.Liquid.Volume, AcidsNumber(e, @"into (\S+) cm³") + AcidsNumber(e, @"exactly (\S+) cm³"), 0.01, "volume in the flask");
                AcidsProve(b, "Mass of calcium carbonate");
                Close(AcidsBeads(e, "DC2626") * 0.001, alkali, 1e-9, "red beads left"); Close(AcidsBeads(e, AcidsMoles.Used("DC2626")) * 0.001, acid - alkali, 1e-9, "pale beads");
                // the mass a second way: both bases together use the acid that the NaOH did not
                double caco3 = b.Q("Mass of calcium carbonate").Answer() / 100, each = e.Problem[0].Contains("equal") ? 1 : e.Problem[0].Contains("twice") ? 2 : 3;
                Close(2 * caco3 + 2 * caco3 / each + alkali, acid, 1e-6, "all the acid is used"); Is(caco3 * 100 >= 0.2 && caco3 * 100 <= 0.7, "a sensible tablet");
            }
        });
        yield return ("exam-acids-mixture: charges balance at the calculated pH", () =>
        {
            var kinds = new HashSet<string>();
            for (int seed = 1; seed <= 15; seed++)
            {
                var b = new Bench("exam-acids-mixture", seed); var e = (ExamProblem)b.E;
                double va = AcidsNumber(e, @"pours (\S+) cm³"), ca = AcidsNumber(e, @"of concentration (\S+) mol"), vb = AcidsNumber(e, @"adds (\S+) cm³"), cb = AcidsNumber(e, @"KOH\(aq\), of concentration (\S+) mol"), v = va + vb;
                AcidsShow(b, "Which one is in excess"); Is(e.Scene.Signs.Any(s => s.Visible && s.Text.StartsWith("Which one")), "the end of the row is covered"); Is(e.Scene.Signs.Any(s => s.Text == "pH ?"), "the meter is hidden");
                b.AnswerAll(); Is(e.Percent == 100, "all right");
                double ph = AcidBase.PH(vb * cb / v, 2 * va * ca / v); Close(b.Q("pH of the final solution").Answer(), ph, 0.001, "pH from the balance of charge");
                AcidsProve(b, "pH of the final solution"); Is(e.Scene.Signs.Any(s => s.Text.StartsWith("pH ") && Math.Abs(double.Parse(s.Text.Substring(3).Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture) - ph) < 0.006), "the meter reads the answer");
                Close(e.Scene.Props.First(p => p.Model.Name == "Beaker").Liquid.Volume, v, 0.01, "volume");
                AcidsProve(b, "Concentration of the ion in excess"); bool basic = ph > 7; kinds.Add(basic ? "basic" : "acidic");
                Close(AcidsBeads(e, basic ? "2563EB" : "DC2626") / v, b.Q("Concentration of the ion in excess").Answer(), 1e-6, "bright beads"); Is(AcidsBeads(e, basic ? "DC2626" : "2563EB") == 0, "the other one is used up");
                b.Q("Diluting the mixture").Prove(); b.Wait(5); double thin = double.Parse(e.Scene.Signs.First(s => s.Text.StartsWith("pH ")).Text.Substring(3).Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                Is(Math.Abs(thin - 7) < Math.Abs(ph - 7) && b.Q("Diluting the mixture").Options[b.Q("Diluting the mixture").Right].Contains(thin < ph ? "decrease," : "increase,"), "water moves the pH towards 7");
            }
            Is(kinds.Count == 2, "some attempts end basic and some acidic");
        });
        yield return ("exam-acids-barium: the mass gives back the pH", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-acids-barium", seed); var e = (ExamProblem)b.E;
                double made = AcidsNumber(e, @"makes (\S+) cm³"), va = AcidsNumber(e, @"adds (\S+) cm³"), ca = AcidsNumber(e, @"cm³ of a (\S+) mol"), ph = AcidsNumber(e, @"beaker is (\S+) at");
                AcidsShow(b, "Hydroxide ions in the mixture"); Is(e.Scene.Signs.Any(s => s.Text == "pH " + (Quest.Text.Num(ph) + "0").Substring(0, 5)), "the meter shows the pH of the problem"); Close(e.Scene.Props.Where(p => p.Model.Name == "Beaker").Last().Liquid.Volume, 25 + va, 0.01, "volume");
                Close(e.Scene.Props.First(p => p.Model.Name == "Beaker").Liquid.Volume, made - 25, 0.01, "the stock loses the sample");
                b.AnswerAll(); Is(e.Percent == 100, "all right");
                double c = b.Q("Mass used to make the solution").Answer() / 171 / (made / 1000);       // forward again, from the mass to the pH
                Close(AcidBase.PH(2 * c * 25 / (25 + va), va * ca / (25 + va)), ph, 0.0005, "pH worked out from the mass");
                AcidsProve(b, "Moles of barium hydroxide in the sample"); Close((AcidsBeads(e, "2563EB") + AcidsBeads(e, AcidsMoles.Used("2563EB"))) * 0.00025, b.Q("Moles of barium hydroxide in the sample").Answer(), 3e-5, "pairs of beads"); Is(AcidsBeads(e, "DC2626") == 0, "all the acid reacted");
            }
        });
        yield return ("exam-acids-limestone: the pure mass uses exactly the acid that is gone", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-acids-limestone", seed); var e = (ExamProblem)b.E;
                double mass = AcidsNumber(e, @"sample of (\S+) g"), v = AcidsNumber(e, @"sample to (\S+) cm³"), c = AcidsNumber(e, @"cm³ of a (\S+) mol"), ph = AcidsNumber(e, @"pH is now (\S+?)\.$");
                b.Press("play"); b.Wait(3); double early = e.Scene.Props.First(p => p.Model.Name == "AcidsLimestone")["Rock"].Scale.X; b.Wait(4); Is(e.Scene.Props.First(p => p.Model.Name == "AcidsLimestone")["Rock"].Scale.X < early, "the lumps shrink");
                Is(e.Scene.Signs.Any(s => s.Text == "pH –"), "the meter waits");
                b.AnswerAll(); Is(e.Percent == 100, "all right");
                double pure = b.Q("Percentage purity").Answer() / 100 * mass, minus = c, plus = 2 * pure / 100 / (v / 1000);
                Close(AcidBase.PH(plus, minus), ph, 0.0005, "pH worked out from the purity"); Is(pure < mass * 0.95 && pure > mass * 0.7, "a believable sample");
                AcidsProve(b, "Percentage purity"); Close(AcidsBeads(e, AcidsMoles.Used("DC2626")) * 0.002, b.Q("Moles of acid that reacted").Answer(), 1e-4, "pale beads"); Is(!e.Scene.Props.First(p => p.Model.Name == "AcidsLimestone")["Rock"].Visible, "only the impurities are left");
            }
        });
        yield return ("exam-acids-washing-soda: the crystals weigh what the formula says", () =>
        {
            for (int seed = 1; seed <= 15; seed++)
            {
                var b = new Bench("exam-acids-washing-soda", seed); var e = (ExamProblem)b.E;
                double mass = AcidsNumber(e, @"dissolves (\S+) g"), c = AcidsNumber(e, @"with a (\S+) mol"), from = AcidsNumber(e, @"reading is (\S+) cm³"), to = AcidsNumber(e, @"start and (\S+) cm³");
                AcidsShow(b, "Mass of sodium carbonate"); AcidsShow(b, "The value of x"); Is(e.Scene.Signs.Count(s => s.Visible && s.Text.Contains("?")) == 2, "both parts of the mass are hidden");
                b.AnswerAll(); Is(e.Percent == 100, "all right");
                double x = b.Q("The value of x").Answer(); Close(c * (to - from) / 1000 / 2 * 10 * (106 + 18 * x), mass, 0.006, "mass of the crystals"); Is(to <= 50, "the burette is long enough");
                AcidsProve(b, "The value of x"); Is(AcidsBeads(e, "38A3DB") == (int)x, "water beads");
                AcidsProve(b, "Moles of sodium carbonate in the sample"); Close(AcidsBeads(e, AcidsMoles.Used("DC2626")) * 0.0002, c * (to - from) / 1000, 1e-9, "red beads"); Is(AcidsBeads(e, "DC2626") == 0, "all have reacted");
                Close(e.Scene.Props.First(p => p.Model.Name == "Flask").Liquid.Volume, 25 + to - from, 0.01, "volume in the flask"); Close(e.Scene.Props.First(p => p.Model.Name == "MeasuringFlask").Liquid.Volume, 225, 0.01, "volume left");
            }
        });
        yield return ("exam-acids-cleaner: the ammonia is ten times as thin after the water", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-acids-cleaner", seed); var e = (ExamProblem)b.E;
                double c = AcidsNumber(e, @"with a (\S+) mol"), v = AcidsNumber(e, @"end point, (\S+) cm³");
                b.AnswerAll(); Is(e.Percent == 100, "all right");
                // forward again: from the mass in the bottle to the volume of acid
                Close(b.Q("Ammonia in the cleaner").Answer() / 17 * 0.025 * 20 / 250 / c * 1000, v, 1e-6, "volume of acid");
                AcidsProve(b, "Ammonia in the cleaner"); Close(e.Scene.Props.First(p => p.Model.Name == "MeasuringFlask").Liquid.Volume, 250, 0.5, "full to the mark");
                AcidsProve(b, "Moles of ammonia in the sample"); Close(AcidsBeads(e, AcidsMoles.Used("DC2626")) * 0.0002, c * v / 1000, 1e-9, "red beads");
                Is(AcidBase.PH(0, c * v / (20 + v), new AcidBase.Weak(c * v / (20 + v), 1, AcidBase.Ammonium)) < 6, "the salt makes the solution acidic");
            }
        });
        yield return ("exam-acids-lamps: covered until the prediction, then bright, dim and dimmer", () =>
        {
            for (int seed = 1; seed <= 10; seed++)
            {
                var b = new Bench("exam-acids-lamps", seed); var e = (ExamProblem)b.E; var lamps = e.Scene.Props.Where(p => p.Model.Name == "Lamp").ToArray();
                b.Press("play"); b.Wait(9); Is(lamps.All(l => l["Filament"].Glow == 0) && e.Scene.Signs.Count(s => s.Visible && s.Text == "?") == 3, "the lamps are covered");
                b.AnswerAll(); Is(e.Percent == 100, "all right"); AcidsProve(b, "The brightest lamp");
                double[] glow = lamps.Select(l => l["Filament"].Glow).ToArray(); Is(glow[0] > glow[2] * 1.5 && glow[2] > glow[1] * 1.5 && glow[1] > 0.05, "A, then C, then B");
                Close(b.Q("Ka of ethanoic acid").Answer() / AcidBase.Ethanoic, 1, 0.04, "Ka");
            }
        });
        yield return ("exam-acids-water: neutral at every temperature", () =>
        {
            var seen = new HashSet<double>();
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-acids-water", seed); var e = (ExamProblem)b.E; double t = AcidsNumber(e, @"to (\S+) °C\."); seen.Add(t);
                AcidsShow(b, "pH of hot water"); Is(e.Scene.Signs.Count(s => s.Visible && s.Text == "pH ?") == 2, "the pH is hidden");
                b.AnswerAll(); Is(e.Percent == 100, "all right"); double ph = b.Q("pH of hot water").Answer(), k = t + 273.15;
                Close(ph, (4470.99 / k - 6.0875 + 0.01706 * k) / 2, 0.01, "half of pKw"); Close(-Math.Log10(b.Q("A base in hot water").Answer()), 2 * ph + Math.Log10(0.02), 1e-6, "Kw again");
            }
            Is(seen.Count == 3, "three temperatures");
        });
    }
}
