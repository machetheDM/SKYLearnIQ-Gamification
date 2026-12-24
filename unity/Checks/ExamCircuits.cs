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
    static bool CircuitsHidden(Bench b, string meter) => b.E.Scene.Signs.Any(s => s.Text == meter + " = ?");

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
    }
    static CircuitsNet CircuitsOf(Bench b) => (CircuitsNet)typeof(CircuitsProblem).GetField("Net", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(b.E);
    static CircuitsPart CircuitsFind(Bench b, string name) => CircuitsOf(b).Parts.First(p => p.Name == name || p.Name.StartsWith(name + " ="));
}
