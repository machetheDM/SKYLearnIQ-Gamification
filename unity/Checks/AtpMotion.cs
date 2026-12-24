using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    const double AtpMotionG = 9.8;
    static double AtpMotionNumber(string text) { Is(Question.Read(System.Text.RegularExpressions.Regex.Match(text.Replace("\u00a0", ""), @"[−\-+]?\d+(,\d+)?").Value.Replace("+", ""), out double v), text); return v; }
    /// <summary>Every number in a text, without signs.</summary>
    static double[] AtpMotionNumbers(string text) => System.Text.RegularExpressions.Regex.Matches(text.Replace("\u00a0", ""), @"\d+(,\d+)?").Select(m => double.Parse(m.Value.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture)).ToArray();

    /// <summary>Launches a ball and waits until it lands.</summary>
    static void AtpMotionLaunch(Bench b, string motion, double speed, double height, string positive)
    {
        if (b.E.Controls.OfType<LabButton>().First(c => c.Id == "go").Caption.StartsWith("Set up")) b.Press("go");
        b.Pick("motion", motion).Pick("positive", positive).Set("height", height); if (motion != "Dropped") b.Set("speed", speed);
        b.Press("go").Until(() => b.E.Controls.First(c => c.Id == "look").Visible(), 30);
    }

    public static IEnumerable<(string, Action)> AtpMotion()
    {
        yield return ("projectile-equations: only the equation with the right signs fits, in all six cases", () =>
        {
            var b = new Bench("projectile-equations"); int rows = 0;
            foreach (string motion in new[] { "Dropped", "Thrown up", "Thrown down" })
                foreach (string positive in new[] { "Up", "Down" })
                {
                    AtpMotionLaunch(b, motion, 7, 15, positive); double s = positive == "Up" ? 1 : -1, v = motion == "Dropped" ? 0 : motion == "Thrown up" ? 7 * s : -7 * s;
                    foreach (string wrong in new[] { "+9,8 m·s⁻²", "−9,8 m·s⁻²" })
                    {
                        bool a = wrong[0] == (s > 0 ? '−' : '+');
                        b.Set("start", v + 1).Pick("sign", wrong).Press("test"); b.E.Record(); Is(b.E.Table.Rows.Count == rows, "a wrong starting velocity was accepted");
                        b.Set("start", v).Press("test"); b.E.Record(); if (a) rows++; Is(b.E.Table.Rows.Count == rows, $"{motion}, {positive}: {b.E.Message}");
                    }
                    var row = b.E.Table.Rows[rows - 1]; double t = row[4].Number;
                    Close(row[2].Number * t + row[3].Number * t * t / 2, row[5].Number, 0.12, "the equation reaches the ground at the time in the table");
                    Close(row[5].Number, -15 * s, 1e-9, "position of the ground");
                    // The large graphs belong together: gradient of position is velocity.
                    b.Pick("chart", "Position"); var y = b.E.Graph().Series[1].Points; b.Pick("chart", "Velocity"); var u = b.E.Graph().Series[1].Points;
                    int m = y.Count / 2; double slope = (y[m + 1].y - y[m - 1].y) / (y[m + 1].x - y[m - 1].x), at = u[0].y + (u[1].y - u[0].y) * y[m].x / u[1].x; Close(slope, at, 1e-6, "gradient");
                    Close(y.Last().y, (u[0].y + u[1].y) / 2 * u[1].x, 1e-6, "area");
                }
            Is(b.E.QuestionsOpen, "questions");
        });
        yield return ("projectile-equations: the answers by another way", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("projectile-equations", seed); var q = b.Q("Where the graph crosses the time axis"); double v = AtpMotionNumbers(q.Ask)[0]; Close(v - AtpMotionG * q.Answer(), 0, 1e-9, "v = 0");
                q = b.Q("Height from an area"); var n = AtpMotionNumbers(q.Ask); double first = n[0], last = n[2], t = n[3]; Close((last - first) / t, AtpMotionG, 0.01, "the graph has the gradient g"); Close(q.Answer(), first * t + AtpMotionG * t * t / 2, 0.02, "height");
                q = b.Q("Equation of a velocity–time graph"); Is(System.Text.RegularExpressions.Regex.IsMatch(q.Options[q.Right], @"^v = −\d − 9,8Δt$"), q.Options[q.Right]);
                Is(b.E.Total == 14, b.E.Total + " marks");
            }
        });
    }
}
