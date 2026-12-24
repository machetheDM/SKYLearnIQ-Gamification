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
