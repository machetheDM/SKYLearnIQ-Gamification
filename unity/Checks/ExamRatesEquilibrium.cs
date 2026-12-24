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
    }

    static string RatesTools2(double v) { string s = Quest.Text.Num(v, 2); if (!s.Contains(',')) s += ","; return s.PadRight(s.IndexOf(',') + 3, '0'); }
}
