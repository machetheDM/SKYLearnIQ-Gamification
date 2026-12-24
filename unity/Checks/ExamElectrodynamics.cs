using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    // ---- what the learner sees of the machine, in real right-handed directions: x right, y up, z towards the viewer
    static V3 ElectrodynamicsReal(V3 v) => new V3(v.X, v.Y, -v.Z);
    static Prop ElectrodynamicsProp(Bench b, string model) => b.E.Scene.Props.Find(p => p.Model.Name == model);
    static V3 ElectrodynamicsSide(Bench b) => ElectrodynamicsProp(b, "ElectrodynamicsCoil").Anchor("A");
    /// <summary>The field direction from the colours of the poles: red is north.</summary>
    static V3 ElectrodynamicsField(Bench b)
    {
        var f = ElectrodynamicsProp(b, "ElectrodynamicsFrame"); string l = f["PoleL"].Colour, r = f["PoleR"].Colour;
        Is(l != r && f["LeftN"].Visible == (l == "DC2626") && f["RightS"].Visible == (r == "2563EB"), "the letters and colours of the poles agree");
        return new V3(l == "DC2626" ? 1 : -1, 0, 0);
    }
    /// <summary>The direction of the yellow arrow on the copper side: 1 is towards the viewer, and 0 is no arrow.</summary>
    static int ElectrodynamicsArrow(Bench b)
    {
        var a = b.E.Scene.Shapes.First(s => s.Colour == "F5B400" && s.Parent == ElectrodynamicsProp(b, "ElectrodynamicsCoil"));
        return !a.Visible ? 0 : new V3(0, 0, 1).Turned(a.Turn).Z > 0 ? -1 : 1;
    }
    static string ElectrodynamicsWord(Question q) => q.Options[q.Right];
    static void ElectrodynamicsAt(Bench b, double t) { b.E.Controls.OfType<LabSlider>().First(c => c.Id == "time").Value = -1; b.Set("time", t); b.E.Step(0); }

    public static IEnumerable<(string, Action)> ExamElectrodynamics()
    {
        yield return ("exam-coil-positions: the emf is the rate of change of the flux in the scene", () =>
        {
            var starts = new HashSet<bool>();
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-coil-positions", seed); double turn = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "time").Max;
                // Flux through the coil, from two points on it. The field is along x, so only the height of the coil counts.
                double Flux(double t) { ElectrodynamicsAt(b, t); var c = ElectrodynamicsProp(b, "ElectrodynamicsCoil"); return (c.Anchor("B") - c.Anchor("A")).Y; }
                double Emf(double t) { double d = turn / 200; return -(Flux(Math.Min(turn, t + d)) - Flux(Math.Max(0, t - d))) / (Math.Min(turn, t + d) - Math.Max(0, t - d)); }
                double most = Enumerable.Range(0, 5).Max(i => Math.Abs(Emf(turn * i / 8)));
                var q = b.Q("Position of maximum emf"); var right = Enumerable.Range(0, 5).Where(i => Math.Abs(Emf(turn * i / 8)) > 0.98 * most).ToArray();
                Is(right.SequenceEqual(q.Rights), "the positions of maximum emf"); starts.Add(q.Rights.Length == 2);
                b.AnswerAll(); var line = b.E.Graph().Series.First(s => s.Points.Count > 100).Points; double peak = line.Max(p => p.y), sign = Math.Sign(Emf(turn * 0.05) * line[6].y);
                foreach (int i in new[] { 4, 17, 38, 52, 71, 96, 111 }) Close(line[i].y / peak, sign * Emf(line[i].x) / most, 0.02, "the graph follows the flux");
                string sketch = string.Join("|", b.Q("emf–time graph with positions").Rights.Select(i => b.Q("emf–time graph with positions").Options[i]));
                Is(sketch.Contains("Position 1 is " + (Math.Abs(line[0].y) < 1e-6 ? "on the time axis" : "at a peak")) && sketch.Contains("Position 3 is " + (Math.Abs(line[30].y) < 1e-6 ? "on the time axis" : "at a peak")), "the statements about the graph: " + sketch);
                // rms from the graph itself: the square root of the mean of the squares.
                double r = double.Parse(System.Text.RegularExpressions.Regex.Match(string.Concat(((ExamProblem)b.E).Problem), @"resistor of (\d+) Ω").Groups[1].Value);
                Close(b.Q("rms current in the resistor").Answer(), Math.Sqrt(line.Take(120).Average(p => p.y * p.y)) / r, 1e-3, "rms current");
                b.Q("Change AC to DC").Prove(); b.Wait(1); var dc = b.E.Graph().Series.First(s => s.Points.Count > 100).Points; Is(dc.All(p => p.y >= 0), "DC never changes sign"); Close(dc.Max(p => p.y), peak, 1e-9, "the same peak");
            }
            Is(starts.Count == 2, "both starting positions come up");
        });
        yield return ("exam-unknown-pole: the poles, the currents and the graph follow v × B", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-unknown-pole", seed); var time = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "time"); double turn = time.Max / 2;
                Is(ElectrodynamicsProp(b, "ElectrodynamicsFrame")["PoleL"].Colour == ElectrodynamicsProp(b, "ElectrodynamicsFrame")["PoleR"].Colour, "the poles are hidden at first");
                int given = ElectrodynamicsArrow(b); Is(given != 0, "the current is shown at the start");
                string text = string.Concat(((ExamProblem)b.E).Problem); Is(text.Contains(given < 0 ? "flows from X to Y" : "flows from Y to X"), "the words give the same current as the arrow");
                // The motion comes from two positions of the coil, and the field from the answer.
                var p0 = ElectrodynamicsSide(b); ElectrodynamicsAt(b, time.Step); var v = ElectrodynamicsReal(ElectrodynamicsSide(b) - p0);
                Is(ElectrodynamicsArrow(b) == 0, "the current is hidden after the start"); Is(text.Contains(v.Y > 0 ? "turns the coil clockwise" : "turns the coil anticlockwise"), "direction of rotation");
                bool north = ElectrodynamicsWord(b.Q("Polarity of the magnet")) == "North"; seen.Add($"{north} {given} {v.Y > 0}");
                Close(Math.Sign(V3.Cross(v, new V3(north ? 1 : -1, 0, 0)).Z), given, 0, "v × B gives the current for the chosen pole");
                Is(ElectrodynamicsWord(b.Q("Current after half a turn")) == (given < 0 ? "Y to X" : "X to Y"), "after half a turn");
                Is(ElectrodynamicsWord(b.Q("Current in the external circuit")) == (given < 0 ? "Q to P" : "P to Q"), "outside");
                b.AnswerAll(); b.E.Step(0); var field = ElectrodynamicsField(b); Is(field.X > 0 == north, "the scene shows the poles");
                foreach (double part in new[] { 0.1, 0.35, 0.6, 0.85, 1.1, 1.7 })
                {
                    ElectrodynamicsAt(b, part * turn); var now = ElectrodynamicsReal(ElectrodynamicsSide(b)); int arrow = ElectrodynamicsArrow(b);
                    ElectrodynamicsAt(b, (part + 0.01) * turn); var motion = ElectrodynamicsReal(ElectrodynamicsSide(b)) - now;
                    Close(Math.Sign(V3.Cross(motion, field).Z), arrow, 0, $"the yellow arrow at {part} of a turn");
                    var dot = b.E.Graph().Series.Last().Points[0]; Close(Math.Sign(dot.y), arrow * given, 0, "the sign on the graph");
                }
                var g = b.E.Graph(); double top = g.Series[1].Points.Max(q => q.y); Close(g.Series[1].Points[0].y, top, 1e-9, "the graph starts at a maximum");
                Close(g.Series[2].Points.Max(q => q.y), 2 * top, 1e-9, "twice the emf"); Close(g.Series[2].Points.Last().x, turn / 2, 1e-9, "half the time");
            }
            Is(seen.Count == 4, "both poles and both directions come up: " + string.Join("; ", seen));
        });
    }
}
