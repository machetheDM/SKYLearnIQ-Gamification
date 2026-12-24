using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    static string AtpOrganicRight(Question q) => q.Options[q.Right];
    static LabChoice AtpOrganicChoice(Bench b, string id) => (LabChoice)b.E.Controls.First(c => c.Id == id);
    static int AtpOrganicOpen(Bench b) => int.Parse(b.Read("Open roads").Split(' ')[0]);

    public static IEnumerable<(string, Action)> AtpOrganic()
    {
        // ---- the road map
        // What a learner must know: the reagents and conditions of the examination guidelines, CAPS and the marking guidelines.
        var need = new (string[] reagents, string[] conditions, string words)[]
        {
            (new[] { "HBr" }, new[] { "No water present" }, "Addition: hydrohalogenation"), (new[] { "Br₂" }, new[] { "Room temperature, no light needed" }, "Addition: halogenation"),
            (new[] { "H₂O" }, new[] { "Excess water, a little strong acid as catalyst" }, "Addition: hydration"), (new[] { "H₂" }, new[] { "Pt, Pd or Ni as catalyst" }, "Addition: hydrogenation"),
            (new[] { "NaOH or KOH" }, new[] { "Concentrated, in ethanol, strong heat" }, "Elimination: dehydrohalogenation"), (new[] { "H₂SO₄ or H₃PO₄" }, new[] { "Concentrated, with heat" }, "Elimination: dehydration"),
            (new[] { "Nothing else" }, new[] { "High temperature and high pressure", "A catalyst, at a lower temperature and pressure" }, "Elimination: cracking"), (new[] { "NaOH or KOH", "H₂O" }, new[] { "Dilute, in water, mild heat" }, "Substitution: hydrolysis"),
            (new[] { "HBr" }, new[] { "High temperature" }, "Substitution"), (new[] { "Br₂" }, new[] { "Light or heat" }, "Substitution: halogenation"), (new[] { "Ethanoic acid" }, new[] { "Concentrated H₂SO₄ as catalyst, heat" }, "Esterification"), (new[] { "Excess O₂" }, new[] { "A flame or a spark" }, "Combustion")
        };
        yield return ("reaction-map: only the right reagent with the right condition opens a road", () =>
        {
            for (int seed = 1; seed <= 3; seed++) for (int n = 1; n <= 12; n++)
            {
                var b = new Bench("reaction-map", seed); b.Pick("road", n.ToString()); var a = AtpOrganicChoice(b, "reagent" + n); var c = AtpOrganicChoice(b, "condition" + n);
                foreach (string x in a.Options) foreach (string y in c.Options)
                {
                    var one = new Bench("reaction-map", seed); one.Pick("road", n.ToString()).Pick("reagent" + n, x).Pick("condition" + n, y).Press("go"); bool right = need[n - 1].reagents.Contains(x) && need[n - 1].conditions.Contains(y);
                    Is(AtpOrganicOpen(one) == (right ? 1 : 0), $"road {n} with {x} and {y}: {one.E.Message}"); if (right) { Is(one.E.Message.StartsWith(need[n - 1].words + "."), one.E.Message); }
                    one.Wait(7); Is(one.E.Message.Length > 20, one.E.Message);
                }
            }
        });
        yield return ("reaction-map: every equation is balanced, and shows the molecules that react", () =>
        {
            for (int n = 1; n <= 12; n++) foreach (string way in new[] { "Major product", "Minor product" }) foreach (string alcohol in n == 9 ? new[] { "Butan-1-ol (primary)", "Butan-2-ol (secondary)", "2-methylpropan-2-ol (tertiary)" } : new[] { "" }) foreach (string x in need[n - 1].reagents)
            {
                var b = new Bench("reaction-map"); b.Pick("road", n.ToString()); if (n == 9) b.Pick("alcohol", alcohol);
                b.Pick("reagent" + n, x).Pick("condition" + n, alcohol.Contains("tertiary") ? "Room temperature" : need[n - 1].conditions[0]).Press("go"); Is(AtpOrganicOpen(b) == 1, b.E.Message);
                if (way == "Minor product") { if (!AtpOrganicChoice(b, "course").Visible()) continue; b.Pick("course", way); }
                b.Wait(0.1); string eq = b.E.Scene.Signs.Select(s => s.Text).Single(t => t.Contains(" → ") && t.Contains("H") && (t.Contains("+ H") || t.Contains("+ Na") || t.Contains("+ C") || t.Contains(" + "))).Replace(" + energy", "");
                OrganicBalanced(eq); b.Wait(7);
                // The number of atoms that are drawn is the number of atoms in the equation.
                int atoms = OrganicCount(string.Concat(Regex.Replace(eq.Split('→')[0], @"(?<=^|\+ )(\d)(\S+)", m => string.Concat(Enumerable.Repeat(m.Groups[2].Value, int.Parse(m.Groups[1].Value)))).Split('+'))).Values.Sum();
                int balls = b.E.Scene.Shapes.Count(s => s.Visible && s.Points.Length == 14 * 8 * 3 && Math.Abs(s.Scale.X - s.Scale.Y) < 1e-9 && s.Scale.X < 0.5); Is(balls == atoms, $"road {n}: {eq} has {atoms} atoms, and {balls} are drawn");
            }
        });
        yield return ("reaction-map: a primary alcohol needs a high temperature, and a tertiary alcohol doesn't", () =>
        {
            foreach (var (alcohol, right, wrong) in new[] { ("Butan-1-ol (primary)", "High temperature", "Room temperature"), ("Butan-2-ol (secondary)", "High temperature", "Room temperature"), ("2-methylpropan-2-ol (tertiary)", "Room temperature", "High temperature") })
                foreach (string t in new[] { wrong, right }) { var b = new Bench("reaction-map").Pick("road", "9").Pick("alcohol", alcohol).Pick("reagent9", "HBr").Pick("condition9", t).Press("go"); Is(AtpOrganicOpen(b) == (t == right ? 1 : 0), alcohol + " at " + t); }
        });
        yield return ("reaction-map: the base goes along the other road when its conditions are swapped", () =>
        {
            var b = new Bench("reaction-map").Pick("road", "5").Pick("reagent5", "NaOH or KOH").Pick("condition5", "Dilute, in water, mild heat").Press("go").Wait(7); Is(AtpOrganicOpen(b) == 0 && b.E.Scene.Signs.Any(s => s.Text == "This is road 8, not road 5"), b.E.Message);
            b.Press("back").Pick("condition5", "Concentrated, in ethanol, strong heat").Press("go"); Is(AtpOrganicOpen(b) == 1, b.E.Message);
            b = new Bench("reaction-map").Pick("road", "8").Pick("reagent8", "NaOH or KOH").Pick("condition8", "Concentrated, in ethanol, strong heat").Press("go").Wait(7); Is(b.E.Scene.Signs.Any(s => s.Text == "This is road 5, not road 8"), b.E.Message);
        });
        yield return ("reaction-map: the taxi points along its road, with its roof to the viewer", () =>
        {
            for (int a = 0; a < 360; a += 15)
            {
                var d = new V3(Math.Cos(a * Math.PI / 180), Math.Sin(a * Math.PI / 180), 0); var turn = AtpOrganicHeading(d); var front = new V3(1, 0, 0).Turned(turn); var roof = new V3(0, 1, 0).Turned(turn);
                Is((front - d).Length < 0.01 && (roof - new V3(0, 0, -1)).Length < 0.01, $"{a}°: {front.X} {front.Y} {front.Z}");
            }
        });
        yield return ("reaction-map: all 12 roads and all questions", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("reaction-map", seed); for (int n = 1; n <= 12; n++) b.Pick("road", n.ToString()).Pick("reagent" + n, need[n - 1].reagents[0]).Pick("condition" + n, need[n - 1].conditions[0]).Press("go").Wait(6.2);
                Is(b.Read("Open roads") == "12 of 12" && b.E.Message.Contains("Go to the questions"), b.E.Message);
                foreach (var q in b.E.Questions) Is(q.Options.Distinct().Count() == q.Options.Length, q.Concept); b.AnswerAll(); Is(b.E.Percent == 100, "all right");
            }
        });
    }
    static V3 AtpOrganicHeading(V3 d) => (V3)typeof(Experiment).Assembly.GetType("Quest.Lab.AtpOrganicRoads").GetMethod("Heading").Invoke(null, new object[] { d });
}
