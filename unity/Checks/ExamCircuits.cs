using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    /// <summary>What a meter on the bench shows, read from its label.</summary>
    static double CircuitsShows(Bench b, string meter)
    {
        b.Wait(0.1); string t = b.E.Scene.Signs.Select(s => s.Text).First(x => x.StartsWith(meter + " = "));
        Is(Question.Read(t.Substring(meter.Length + 3).Split(' ')[0], out double v), $"{meter} shows a number, not '{t}'"); return v;
    }
    /// <summary>Kirchhoff's laws hold: the currents at every point balance, and the energy given equals the energy used.</summary>
    static void CircuitsBalance(CircuitsNet net, string what)
    {
        for (int n = 0; n < net.Nodes.Count; n++) Close(net.Parts.Sum(p => p.A == n ? p.Amps : p.B == n ? -p.Amps : 0), 0, 1e-5, what + ": current at point " + n);
        Close(net.Parts.Sum(p => p.Amps * p.Volts), 0, 1e-3, what + ": energy");
    }
    static bool CircuitsHidden(Bench b, string meter) { b.Wait(0.1); return b.E.Scene.Signs.Any(s => s.Text == meter + " = ?"); }

    public static IEnumerable<(string, Action)> ExamCircuits()
    {
        yield return ("exam-circuit solver: a bridge circuit, a loose end and a short circuit", () =>
        {
            var net = new CircuitsNet(); int N(double x) => net.Node(new V3(x, 0, 0));
            CircuitsPart Add(CircuitsKind k, int a, int b, double v) { var p = new CircuitsPart { Kind = k, A = a, B = b, Value = v }; net.Parts.Add(p); return p; }
            // An unbalanced bridge. The answer comes from the mesh equations, worked out by hand: 10 V across 1, 2, 3, 4 and 5 Ω.
            var cell = Add(CircuitsKind.Cell, N(0), N(1), 10); Add(CircuitsKind.Resistor, N(1), N(2), 1); Add(CircuitsKind.Resistor, N(1), N(3), 2); Add(CircuitsKind.Resistor, N(2), N(0), 3); Add(CircuitsKind.Resistor, N(3), N(0), 4); var mid = Add(CircuitsKind.Resistor, N(2), N(3), 5);
            net.Solve(); CircuitsBalance(net, "bridge");
            // Nodes: u(1 + 1/3 + 1/5) − w/5 = 10 and w(1/2 + 1/4 + 1/5) − u/5 = 5
            double a = 1 + 1 / 3.0 + 0.2, d = 0.95, u = (10 * d + 0.2 * 5) / (a * d - 0.04), w = (5 + 0.2 * u) / d; Close(mid.Amps, (u - w) / 5, 1e-9, "bridge current");
            var s = Add(CircuitsKind.Switch, N(1), N(9), 0); s.Open = true; Add(CircuitsKind.Resistor, N(9), N(0), 7); net.Solve(); Close(net.Potential[N(9)], 0, 1e-6, "an open switch leaves the far end at 0 V");
            var shorted = new CircuitsNet(); int M(double x) => shorted.Node(new V3(x, 0, 0));
            shorted.Parts.Add(new CircuitsPart { Kind = CircuitsKind.Cell, A = M(0), B = M(1), Value = 12 }); shorted.Parts.Add(new CircuitsPart { Kind = CircuitsKind.Inner, A = M(1), B = M(2), Value = 0.5 }); var wire = new CircuitsPart { Kind = CircuitsKind.Loose, A = M(2), B = M(0) }; shorted.Parts.Add(wire);
            shorted.Solve(); Close(wire.Amps, 24, 1e-9, "short circuit");
        });
        yield return ("exam-circuit-lamp-switch: the meters agree with the answers", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-circuit-lamp-switch", seed); Is(CircuitsHidden(b, "A"), "the ammeter is hidden");
                var lamp = CircuitsFind(b, "L"); double shut = lamp.Watts; Close(shut, b.Q("Power of the bulb").Answer(), 1e-6, "power"); CircuitsBalance(CircuitsOf(b), "closed");
                b.Press("s"); Is(lamp.Watts > shut * 1.2, "the bulb is clearly brighter"); CircuitsBalance(CircuitsOf(b), "open"); double open = CircuitsFind(b, "A").Amps; b.Press("s");
                b.AnswerAll(); double i = CircuitsShows(b, "A"); Close(i, b.Q("Ammeter reading").Answer(), 0.005, "ammeter"); Is(Math.Abs(open) < i, "less current with S open");
                var battery = CircuitsFind(b, "battery"); var r = CircuitsFind(b, "r"); Close((battery.Value - i * r.Value) / i, b.Q("External resistance").Answer(), 0.02, "terminal pd over current is the external resistance");
            }
        });
        yield return ("exam-circuit: every part is joined, and the laws of Kirchhoff hold for every setting of every problem", () =>
        {
            foreach (var make in CircuitsExam.All) for (int seed = 1; seed <= 6; seed++)
            {
                var b = new Bench(make().Id, seed); var net = CircuitsOf(b); var presses = b.E.Controls.OfType<LabButton>().Select(c => c.Id).ToList();
                foreach (var q in b.E.Questions) foreach (var act in new[] { q.Show, q.Prove }) if (act != null) { act(); b.Wait(0.2); CircuitsBalance(net, b.E.Id + " " + q.Number); }
                foreach (string id in presses.Concat(presses)) { b.Press(id); b.Wait(0.1); CircuitsBalance(net, b.E.Id + " " + id); }
                // A lead that ends on another part, and not at one of its ends, would not be connected to it.
                for (int n = 0; n < net.Nodes.Count; n++) Is(net.Parts.Count(p => p.A == n || p.B == n) >= 2, $"{b.E.Id}: nothing joins the part that ends at {net.Nodes[n].X}; {net.Nodes[n].Z}");
            }
        });
        yield return ("exam-circuit-car-battery: the meters agree with the answers", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-circuit-car-battery", seed); double Q(string c) => b.Q(c).Answer(); Is(CircuitsHidden(b, "V"), "the voltmeter is hidden, because it shows the emf"); b.AnswerAll();
                b.Press("s2"); double i2 = CircuitsShows(b, "A₂"), v2 = CircuitsShows(b, "V"); Close(v2, Q("Voltmeter while starting"), 0.006, "voltmeter while starting");
                b.Press("s2"); b.Press("s1"); double i1 = CircuitsShows(b, "A₁"), v1 = CircuitsShows(b, "V"); Close(i1, Q("Ammeter in the headlight circuit"), 0.006, "headlights"); Close(i1 / 2, Q("Current in a headlight"), 0.006, "one headlight");
                // Two equations with two unknowns, from the meters alone. V₁ = emf − I₁r and V₂ = emf − I₂r.
                double r = (v1 - v2) / (i2 - i1); Close(v1 + i1 * r, Q("Emf from two sets of readings"), 0.03, "emf");
                b.Press("s2"); Is(CircuitsShows(b, "A₁") < i1 * 0.9, "the headlights become dim");
            }
        });
        yield return ("exam-circuit-rated-bulbs: both bulbs work as rated, and then both burn out", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-circuit-rated-bulbs", seed); double Q(string c) => b.Q(c).Answer(); var l1 = CircuitsFind(b, "L₁"); var l2 = CircuitsFind(b, "L₂");
                Close(l1.Watts, l1.Rated, 1e-6, "L₁ works as rated"); Close(l2.Watts, l2.Rated, 1e-6, "L₂ works as rated"); Is(CircuitsHidden(b, "A₁") && CircuitsHidden(b, "A₂"), "meters hidden");
                Close(CircuitsFind(b, "battery").Value, Q("Emf of the battery"), 1e-9, "emf"); Close(CircuitsFind(b, "R₁").Value, Q("Resistor in series with a bulb"), 1e-9, "R₁"); double rated = l2.Amps; b.AnswerAll();
                Close(CircuitsShows(b, "A₂"), Q("Current in the second bulb"), 0.006, "A₂"); Close(CircuitsShows(b, "A₁"), Q("Current in the battery"), 0.006, "A₁");
                b.Press("burn"); Close(CircuitsShows(b, "A₂"), Q("Bulb left after a burn-out"), 0.006, "after the burn-out"); Is(l2.Amps > rated * 1.03, "more than the rated current");
                b.Q("Bulb left after a burn-out").Prove(); b.Wait(5); Is(l2.Open && Math.Abs(l2.Amps) < 1e-6, "L₂ burns out too"); b.Press("burn"); Is(!l2.Open, "new bulbs");
            }
        });
        yield return ("exam-circuit-four-resistors: the meters and the power agree with the answers", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-circuit-four-resistors", seed); double Q(string c) => b.Q(c).Answer(); var r1 = CircuitsFind(b, "R₁"); var r4 = CircuitsFind(b, "R₄"); Is(CircuitsHidden(b, "A₁"), "A₁ is hidden");
                double power = r1.Watts; Close(Math.Sqrt(power / r1.Value), Q("Current from power"), 1e-6, "current"); Close(Math.Abs(r4.Volts / r4.Amps), Q("Unknown resistor in a branch"), 1e-6, "R₄"); Close(CircuitsFind(b, "r").Value, Q("Internal resistance"), 1e-9, "r");
                Is(Math.Abs(CircuitsFind(b, "R₂").Volts) < Math.Abs(r4.Volts), "V across R₂ is less than V across R₄"); b.Press("s"); Is(r1.Watts < power * 0.97 && CircuitsHidden(b, "A₁"), "less power, and the meter does not show it"); b.Press("s");
                b.AnswerAll(); Close(CircuitsShows(b, "A₁"), Q("Current from power"), 0.005, "A₁");
            }
        });
        yield return ("exam-circuit-short-circuit: a bypassed resistor, and a wire across the battery", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-circuit-short-circuit", seed); double Q(string c) => b.Q(c).Answer(); var r1 = CircuitsFind(b, "R₁"); var r2 = CircuitsFind(b, "R₂"); double emf = CircuitsFind(b, "battery").Value, r = CircuitsFind(b, "r").Value;
                Close(r2.Amps, 0, 1e-6, "no current in R₂"); double shut = CircuitsShows(b, "A"); Close(emf / shut - r, Q("Resistance from the first reading"), 0.01, "R₁"); Is(CircuitsHidden(b, "V"), "V is hidden"); double low = Math.Abs(r1.Volts);
                b.Press("s"); double open = CircuitsShows(b, "A"); Close(emf / open - emf / shut, Q("Resistance from the second reading"), 0.02, "R₂"); Is(Math.Abs(r1.Volts + r2.Volts) > low, "V is larger with S open");
                b.Press("wire"); Close(CircuitsFind(b, "r").Amps, Q("Short-circuit current"), 1e-6, "short circuit"); Close(r1.Amps, 0, 1e-6, "nothing in R₁"); b.AnswerAll(); b.Q("Why the battery becomes hot").Show(); Close(CircuitsShows(b, "V"), 0, 0.001, "no potential difference outside");
            }
        });
        yield return ("exam-circuit-voltmeters: the meters agree with the answers, with S closed and open", () =>
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                var b = new Bench("exam-circuit-voltmeters", seed); double Q(string c) => b.Q(c).Answer(); Is(CircuitsHidden(b, "V₁") && CircuitsHidden(b, "V₂"), "voltmeters hidden");
                double i = CircuitsShows(b, "A"); b.Press("s"); Is(CircuitsHidden(b, "V₁") && CircuitsHidden(b, "V₂") && CircuitsHidden(b, "A"), "hidden with S open too"); b.Press("s"); b.AnswerAll(); b.Q("Voltmeter across a closed switch").Show();
                double v = CircuitsShows(b, "V₁"); Close(v, Q("Voltmeter across the battery"), 0.006, "V₁"); Close(v / i, Q("External resistance"), 0.01, "external resistance"); Close(CircuitsShows(b, "V₂"), 0, 0.001, "V₂ across a closed switch");
                b.Press("s"); Is(CircuitsShows(b, "V₁") > v && CircuitsShows(b, "A") < i, "V₁ rises and the current falls"); Close(CircuitsShows(b, "V₂"), Math.Abs(CircuitsFind(b, "R₂").Volts), 0.006, "V₂ is the potential difference across R₂"); Close(CircuitsFind(b, "R₃").Volts, 0, 1e-5, "nothing across R₃");
            }
        });
        yield return ("exam-circuit-same-bulbs: brightness in the three circuits", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-circuit-same-bulbs", seed); double Q(string c) => b.Q(c).Answer(); CircuitsPart Of(string n, int k) => CircuitsOf(b).Parts.Where(p => p.Name == n).ElementAt(k); double W(string n, int k) => Of(n, k).Watts;
                void Dark(string when) => Is(!b.E.Scene.Shapes.Any(s => s.Visible && s.Alpha > 0 && s.Colour == "FDE047"), "no bulb is lit " + when);
                b.Wait(1); Dark("at first"); Is(W("X", 2) > W("X", 1) && W("X", 1) > W("X", 0), "C, then B, then A"); Close(W("X", 0), Q("Power of a bulb in series"), 1e-6, "X in A"); Close(W("X", 1), 4 * W("Y", 1), 1e-6, "X has four times the power of Y in B");
                var first = b.Q("Brightest bulb"); while (!first.Closed) first.Pick(first.Right); first.Prove(); b.Wait(1); Is(Of("X", 0).Bright > 0.1 && Of("X", 1).Bright > Of("X", 0).Bright && Of("X", 2).Bright > Of("X", 1).Bright, "X lights up after question 1.1"); Is(Of("Y", 1).Bright < 0.01, "Y in B stays dark until question 1.3");
                double a = W("X", 0), x = W("X", 1), y = W("Y", 1); b.Press("w"); Close(W("X", 0), a, 1e-9, "W does not change X"); b.Press("z"); Is(W("X", 1) < x && W("Y", 1) > y, "X dims and Y becomes brighter"); b.Press("w"); b.Press("z");
                Close(Of("X", 2).Amps + Of("Y", 2).Amps + Of("Z", 2).Amps, Q("Current in the battery"), 1e-6, "battery of C"); b.AnswerAll(); b.Wait(1); Is(b.E.Scene.Shapes.Any(s => s.Visible && s.Alpha > 0 && s.Colour == "FDE047"), "the bulbs light up after the answers");
            }
        });
        yield return ("exam-circuit-battery-graph: the readings lie on the graphs", () =>
        {
            for (int seed = 1; seed <= 8; seed++)
            {
                var b = new Bench("exam-circuit-battery-graph", seed); double Q(string c) => b.Q(c).Answer(); double I() => CircuitsShows(b, "A"); var ohms = b.E.Controls.OfType<LabSlider>().First(c => c.Id == "ohms");
                ohms.Set(2); double i1 = I(), v1 = CircuitsShows(b, "V₁"), w1 = CircuitsShows(b, "V₂"); ohms.Set(20); double i2 = I(), v2 = CircuitsShows(b, "V₁"); Is(i2 < i1 && v2 > v1, "less current, larger V₁");
                double r = (v2 - v1) / (i1 - i2); Close(r, Q("Internal resistance from the gradient"), 0.03, "r"); Close(v1 + i1 * r, Q("Emf from the graph"), 0.05, "emf"); Close(w1 / i1, Q("Resistance from a graph"), 0.05, "R");
                foreach (var g in new[] { 0, 1 })
                {
                    b.E.Controls.OfType<LabChoice>().First(c => c.Id == "graph").Set(g); b.Wait(0.1); var lines = b.E.Graph().Series.Where(s => s.Line).ToList(); var dots = b.E.Graph().Series.Where(s => !s.Line).SelectMany(s => s.Points).ToList();
                    foreach (var d in dots) Is(lines.Any(l => { var (p, q) = (l.Points[0], l.Points[l.Points.Count - 1]); return Math.Abs(p.Item2 + (q.Item2 - p.Item2) * (d.Item1 - p.Item1) / (q.Item1 - p.Item1) - d.Item2) < 1e-6; }), "the dot is on a line");
                }
            }
        });
    }
    static CircuitsNet CircuitsOf(Bench b) => (CircuitsNet)typeof(CircuitsProblem).GetField("Net", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(b.E);
    static CircuitsPart CircuitsFind(Bench b, string name) => CircuitsOf(b).Parts.First(p => p.Name == name || p.Name.StartsWith(name + " ="));
}
