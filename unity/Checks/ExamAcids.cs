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
    }
}
