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
        yield return ("exam-dc-motor-direction: the coil turns the way that I × B pushes it", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-dc-motor-direction", seed); var e = b.E; string text = string.Concat(((ExamProblem)e).Problem);
                var battery = ElectrodynamicsProp(b, "Battery6V"); bool plusLeft = battery.Anchor("Plus").X < battery.Anchor("Minus").X;
                Is(text.Contains("connected to the brush on the " + (plusLeft ? "left" : "right")), "the battery is as the words say");
                Is(e.Scene.Signs.First(s => s.Text == "+").At.X < e.Scene.Signs.First(s => s.Text == "−").At.X == plusLeft, "the signs are at the right terminals");
                var field = ElectrodynamicsField(b); Is(text.Contains("north pole is on the " + (field.X > 0 ? "left" : "right")), "the poles are as the words say");
                Is(!e.Controls.First(c => c.Id == "play").Enabled(), "the coil is held until the learner has predicted"); var before = ElectrodynamicsSide(b); b.Wait(1); Is((ElectrodynamicsSide(b) - before).Length < 1e-9, "the coil stays still");
                // Current goes in at the side of the positive terminal: away from the viewer in that side of the coil.
                int left = ElectrodynamicsArrow(b); Close(left, plusLeft ? -1 : 1, 0, "the current in the copper side, on the left");
                double up = V3.Cross(new V3(0, 0, left), field).Y; string way = up > 0 ? "Clockwise" : "Anticlockwise"; seen.Add(plusLeft + " " + field.X);
                Is(ElectrodynamicsWord(b.Q("Direction of rotation")) == way, "the direction");
                b.AnswerAll(); b.E.Step(0); b.Set("time", 0.1); b.E.Step(0); Is(ElectrodynamicsSide(b).Y > 1.85 == up > 0, "the scene turns that way");
                // After half a turn the copper side is on the right, and its current has reversed.
                b.Set("time", 0.5); b.E.Step(0); Close(ElectrodynamicsArrow(b), -left, 0, "the commutator reverses the current in the coil");
                b.Pick("leads", "Swapped"); b.Set("time", 0.1); b.E.Step(0); Is(ElectrodynamicsSide(b).Y > 1.85 != up > 0, "one change reverses it");
                b.Pick("magnets", "Swapped"); b.E.Step(0); Is(ElectrodynamicsSide(b).Y > 1.85 == up > 0, "two changes don't"); Is(ElectrodynamicsField(b).X == -field.X, "the poles are swapped");
            }
            Is(seen.Count == 4, "all four arrangements come up");
        });
        yield return ("exam-dc-generator-graph: the answers come from the graphs", () =>
        {
            var seen = new HashSet<string>();
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-dc-generator-graph", seed); double turn = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "time").Max / 2;
                List<(double x, double y)> Line(int i) => b.E.Graph().Series[i].Points;
                int Humps(List<(double x, double y)> p) => Enumerable.Range(1, p.Count - 2).Count(i => p[i].y > p[i - 1].y && p[i].y >= p[i + 1].y);
                double Turned(double t) { ElectrodynamicsAt(b, t); return Math.Abs(ElectrodynamicsProp(b, "ElectrodynamicsCoil").Turn.Z - 90); }
                var one = Line(0); Is(one.All(p => p.y >= 0) && Humps(one) == 4, "graph 1 is DC and shows two rotations"); Close(Turned(turn / 2), 180, 1e-6, "half a turn");
                Close(b.Q("Frequency of rotation").Answer(), Humps(one) / 2.0 / (2 * turn), 1e-9, "frequency"); Close(b.Q("Peaks in one second").Answer(), Humps(one) / (2 * turn), 1e-9, "peaks in a second");
                Close(b.Q("rms current").Answer(), Math.Sqrt(one.Take(160).Average(p => p.y * p.y)), 1e-3, "rms");
                b.Pick("graph", "Graph 2: after the change"); var two = Line(1); b.Press("play").Wait(1); Close(Turned(turn / 4), 0, 1e-9, "the coil stands still, so that it doesn't answer");
                double speed = (double)Humps(two) / Humps(one), high = two.Max(p => p.y) / one.Max(p => p.y);
                string right = ElectrodynamicsWord(b.Q("Describe the change")); seen.Add(right);
                Is(right == (speed == 0.5 && high == 0.5 ? "The speed of rotation of the coil was halved" : speed == 2 && high == 2 ? "The speed of rotation of the coil was doubled" : speed == 1 && high == 0.5 ? "The magnets were replaced with magnets of half the strength" : "?"), $"the change: {speed}, {high}, {right}");
                b.AnswerAll(); Close(Turned(turn / 5), 72 * speed, 1e-6, "afterwards the coil turns at its new speed");
            }
            Is(seen.Count == 3, "all three changes come up");
        });
        yield return ("exam-kettle-and-heater: rms values, energy and cost by another way", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-kettle-and-heater", seed); string text = string.Concat(((ExamProblem)b.E).Problem);
                double Given(string pattern) => double.Parse(System.Text.RegularExpressions.Regex.Match(text, pattern).Groups[1].Value.Replace("\u202F", "").Replace("\u00A0", "").Replace(" ", "").Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                double top = Given(@"in it is ([\d,]+) A"), watts = Given(@"marked ([\d\s]+) W"); string Meter() { b.E.Step(0); return b.E.Scene.Signs.First(s => s.Text.EndsWith(" A") && s.Colour == "7CFC9A").Text; }
                Is(Meter() == "? A", "the ammeter doesn't give the answer away"); b.Pick("heater", "On"); Is(Meter() == "? A", "nor with both on");
                double mean = Enumerable.Range(0, 1000).Average(i => Math.Pow(top * Math.Sin(2 * Math.PI * i / 1000), 2)), rms = Math.Sqrt(mean);
                Close(b.Q("rms current from the maximum").Answer(), rms, 1e-9, "rms"); double r = b.Q("Resistance of an appliance").Answer(); Close(r * rms, 220, 1e-9, "resistance");
                double other = b.Q("Current from the power rating").Answer(); Close(other * 220, watts, 1e-9, "power"); double all = b.Q("Total current in parallel").Answer();
                Close(220 / all, 1 / (1 / r + other / 220), 1e-9, "both in parallel"); var e = b.Q("Energy of an appliance"); double minutes = double.Parse(System.Text.RegularExpressions.Regex.Match(e.Ask, @"for (\d+) min").Groups[1].Value);
                Close(e.Answer(), mean * r * minutes * 60, 1e-6 * e.Answer(), "energy as I²Rt"); var c = b.Q("Cost of electricity"); var m = System.Text.RegularExpressions.Regex.Match(c.Ask, @"for (\d+) hours.*R(\d+),(\d+) per");
                Close(c.Answer(), watts * 3600 * double.Parse(m.Groups[1].Value) * 30 / 3.6e6 * (double.Parse(m.Groups[2].Value) + double.Parse(m.Groups[3].Value) / 100), 1e-9, "cost from joules");
                b.AnswerAll(); b.Pick("kettle", "On"); b.Pick("heater", "On"); Is(Meter() == all.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " A", "the ammeter: " + Meter());
                b.Pick("heater", "Off"); Is(Meter() == rms.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " A", "the kettle alone keeps its current"); b.Pick("kettle", "Off"); Is(Meter() == "0,00 A", "no current with both off");
            }
        });
        yield return ("exam-same-heat-ac-dc: equal energy in both resistors at the end of a cycle", () =>
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench("exam-same-heat-ac-dc", seed); string text = string.Concat(((ExamProblem)b.E).Problem);
                double Given(string pattern) => double.Parse(System.Text.RegularExpressions.Regex.Match(text, pattern).Groups[1].Value.Replace("\u202F", "").Replace("\u00A0", "").Replace(" ", "").Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                double r = Given(@"resistance of (\d+)"), joules = Given(@"transfers ([\d\s,]+) J"), time = Given(@"to P in (\d+)"), turn = Given(@"cycle in ([\d,]+) s");
                double v = b.Q("rms voltage from energy").Answer(), top = b.Q("Maximum voltage").Answer(), f = b.Q("Frequency of the source").Answer(); Close(f * turn, 1, 1e-9, "frequency");
                double Heat(double peak) { double sum = 0; int n = 20000; for (int i = 0; i < n; i++) { double u = peak * Math.Sin(2 * Math.PI * f * turn * 4 * i / n); sum += u * u / r / n; } return sum * time; }
                Close(Heat(top), joules, 1e-6 * joules, "the energy of the AC source, added up"); Close(v * v / r * time, joules, 1e-6 * joules, "the battery's energy");
                Is(ElectrodynamicsWord(b.Q("Half the maximum voltage")).StartsWith("One quarter"), "a quarter"); Close(Heat(top / 2) / joules, 0.25, 1e-6, "a quarter, added up");
                var line = b.E.Graph().Series; Close(line[0].Points.Last().y, line[1].Points.Last().y, 1e-9, "equal at the end"); Is(Math.Abs(line[0].Points[5].y - line[1].Points[5].y) > 1e-3, "but not at every moment");
                b.AnswerAll(); b.Pick("source", "Halved"); line = b.E.Graph().Series; Close(line[1].Points.Last().y / line[0].Points.Last().y, 0.25, 1e-9, "the columns after the change");
            }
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
