using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static string RatesEquilibriumRight(Question q) => q.Options[q.Right];

    public static IEnumerable<(string, Action)> ExamRatesEquilibrium()
    {
        yield return ("exam-rates-mass-loss: the graph, the balances and the rates agree", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-rates-mass-loss", seed); var e = (ExamProblem)b.E; var g = b.E.Graph();
                double At(string curve, double t) { var p = g.Series.First(s => s.Name == "Curve " + curve).Points; int i = p.FindIndex(q => q.x >= t - 1e-9); return p[i].y; }
                var rate = b.Q("Average rate in dm³ per second"); string middle = rate.Ask.Substring(10, 1); double time = double.Parse(rate.Ask.Split("first ")[1].Split(' ')[0]);
                Close(rate.Answer() * time / 24.5 * 44, At(middle, 0) - At(middle, time), 0.011, "mass lost");
                // The lowest curve belongs to the most concentrated acid.
                var order = new[] { "A", "B", "C" }.OrderByDescending(c => At(c, time)).ToArray(); Is(order[1] == middle, "the question is about the middle curve");
                Is(RatesEquilibriumRight(b.Q("Match a curve to a concentration")) == order[0], "the slowest curve");
                Is(b.E.Scene.Signs.Count(s => s.Text == "– – –") == 3, "the balances are hidden");
                b.AnswerAll(); b.Wait(0.1); b.Q("Total mass of gas").Prove(); b.Wait(0.1); g = b.E.Graph(); var ends = g.Series.Select(s => s.Points[s.Points.Count - 1].y).ToArray();
                Close(ends.Max(), ends.Min(), 1e-9, "all flasks end at the same mass");
                var shown = b.E.Scene.Signs.Where(s => s.Parent != null && s.Parent.Model.Name == "Balance").Select(s => s.Text).Distinct().ToArray(); Is(shown.Length == 1 && shown[0] == RatesTools2(ends[0]), "the balances agree with the graph: " + string.Join(" ", shown));
            }
        });
        yield return ("exam-rates-gas-syringe: the syringe, the graph and the masses agree", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-rates-gas-syringe", seed); var syringe = b.E.Scene.Props.Find(p => p.Model.Name == "GasSyringe"); var e = (ExamProblem)b.E;
                double Gas() => syringe["Plunger"].Move.X / 0.016; double Said(string text, string before) => double.Parse(text.Split(before)[1].Trim().Split(' ')[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                double mass = Said(e.Problem[0], "mass of"), v2 = Said(e.Problem[3], "hydrogen is");
                Is(b.Read("Temperature of the mixture") == "?", "the temperature is hidden");
                b.Q("Mass of magnesium left").Show(); b.Wait(0.1); Close(Gas(), v2, 0.6, "the syringe at t2");
                Close(b.Q("Mass of magnesium left").Answer(), mass * (1 - v2 / (mass / 24 * 24000)), 0.0002, "magnesium left"); Is(v2 > 0.25 * mass * 1000 && v2 < 0.8 * mass * 1000, "t2 is in the middle of the reaction: " + v2);
                // Steepest at t2, from the picture itself.
                var g = b.E.Graph().Series[0].Points; int best = Enumerable.Range(1, g.Count - 2).OrderByDescending(i => g[i + 1].y - g[i - 1].y).First(); double at = g.OrderBy(p => Math.Abs(p.y - v2)).First().x; Close(g[best].x, at, 4.1, "steepest at t2"); Is(best >= 5, "the rate rises first");
                b.AnswerAll(); b.Wait(0.1); b.Q("Sketch for a higher concentration").Prove(); b.Wait(0.1); Close(Gas(), mass * 1000, 0.05, "all the magnesium reacts"); g = b.E.Graph().Series[0].Points; var h = b.E.Graph().Series[1].Points;
                Close(g.Last().y, h.Last().y, 0.05, "same final volume"); Is(Enumerable.Range(1, 20).All(i => h[i].y > g[i].y), "B is above A at first"); Is(double.Parse(b.Read("Temperature of the mixture").Split(' ')[0]) is > 45 and < 75, b.Read("Temperature of the mixture"));
            }
        });
    }

    static string RatesTools2(double v) { string s = Quest.Text.Num(v, 2); if (!s.Contains(',')) s += ","; return s.PadRight(s.IndexOf(',') + 3, '0'); }
}
