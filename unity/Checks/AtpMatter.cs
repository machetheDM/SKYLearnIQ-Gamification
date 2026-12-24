using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static string AtpMatterRight(Question q) => q.Options[q.Right];
    /// <summary>Balances both equations and leaves the first reaction ready.</summary>
    static Bench AtpMatterBalanced(int seed)
    {
        var b = new Bench("conservation-of-mass", seed).Pick("formula1", "HCl").Set("number", 2).Press("check");
        return b.Pick("what", "CuSO₄ and NaOH").Pick("formula2", "NaOH").Set("number", 2).Press("check").Pick("what", "CaCO₃ and acid");
    }
    static double AtpMatterChange(Bench b, string what, string bottle, double grams = 2)
    {
        b.Pick("what", what).Pick("bottle", bottle); if (what != "CuSO₄ and NaOH") b.Set("solid", grams);
        b.Press("mix").Until(() => b.E.Message.Contains("Record the masses"), 20).Record().Press("mix").Wait(0.2); return b.E.Table.Rows.Last()[5].Number;
    }

    public static IEnumerable<(string, Action)> AtpMatter()
    {
        // ---- conservation-of-mass
        yield return ("conservation-of-mass: only the balanced equation with the smallest numbers passes", () =>
        {
            var b = new Bench("conservation-of-mass"); bool Bench_() => b.E.Controls.First(c => c.Id == "mix").Visible();
            b.Press("check"); Is(!Bench_() && b.E.Message.Contains("of H on the left and 2 on the right"), b.E.Message);
            b.Pick("formula1", "HCl").Set("number", 4); foreach (var f in new[] { "CaCO₃", "CaCl₂", "H₂O", "CO₂" }) b.Pick("formula1", f).Set("number", 2);
            b.Press("check"); Is(!Bench_() && b.E.Message.Contains("divided by 2"), b.E.Message);
            foreach (var f in new[] { "CaCO₃", "CaCl₂", "H₂O", "CO₂" }) b.Pick("formula1", f).Set("number", 1); b.Pick("formula1", "HCl").Set("number", 2); b.Wait(0.1); Is(b.Read("Mass") == "left 173 g, right 173 g", b.Read("Mass"));
            b.Press("check"); Is(Bench_(), b.E.Message);
            b.Pick("what", "CuSO₄ and NaOH"); Is(!Bench_(), "the second equation was not balanced"); b.Press("check"); Is(!Bench_(), b.E.Message); b.Pick("formula2", "NaOH").Set("number", 2).Wait(0.1); Is(b.Read("Mass") == "left 239,5 g, right 239,5 g", b.Read("Mass")); b.Press("check"); Is(Bench_(), b.E.Message);
        });
        yield return ("conservation-of-mass: only escaping gas changes the mass, and the acid limits it", () =>
        {
            for (int seed = 1; seed <= 5; seed++)
            {
                var b = AtpMatterBalanced(seed);
                Close(AtpMatterChange(b, "CuSO₄ and NaOH", "Open"), 0, 0.021, "salts, open"); Close(AtpMatterChange(b, "CaCO₃ and acid", "Closed with a cap", 4), 0, 0.021, "carbonate, closed");
                foreach (var (g, co2) in new[] { (1.0, 0.44), (2, 0.88), (3, 1.1), (4, 1.1), (5, 1.1) }) Close(AtpMatterChange(b, "CaCO₃ and acid", "Open", g), -co2, 0.021, g + " g open");
                Is(b.E.Graph().Series[0].Points.Count == 5, "the graph has the open runs only");
                double lost = -AtpMatterChange(b, "Eggshell and acid", "Open", 2), pure = b.Q("Percentage purity").Answer(); Close(pure, lost / 44 * 100 / 2 * 100, 0.01, "purity"); Is(pure > 82 && pure < 99.5, "eggshell is " + pure);
                Close(b.Q("Conservation of mass").Answer() / 142, new[] { 0.05, 0.1, 0.2 }.OrderBy(n => Math.Abs(n - b.Q("Conservation of mass").Answer() / 142)).First(), 1e-9, "salt");
                Is(b.AnswerAll() == b.E.Total && b.E.Total == 14, "marks: " + b.E.Total);
            }
        });
        yield return ("conservation-of-mass: a run is recorded once, and only when it has ended", () =>
        {
            var b = AtpMatterBalanced(1); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "recorded before mixing"); b.Press("mix").Wait(2); b.E.Record(); Is(b.E.Table.Rows.Count == 0, "recorded too soon");
            b.Wait(8).Record(); b.E.Record(); Is(b.E.Table.Rows.Count == 1, "recorded twice"); Close(AtpMatterAtomsLeft(b), 0, 0.5, "carbon atoms on the board");
        });
    }
    static double AtpMatterAtomsLeft(Bench b) => double.Parse(b.E.Scene.Signs.First(s => s.Text.StartsWith("C: ")).Text.Substring(3).Split('\n')[0]);
}
