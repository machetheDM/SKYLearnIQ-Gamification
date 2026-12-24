using System;
using System.Collections.Generic;

namespace Quest.Lab
{
    public enum CircuitsKind { Wire, Resistor, Rheostat, Lamp, Motor, Switch, Loose, Ammeter, Voltmeter, Cell, Inner }

    /// <summary>One component between two points of a circuit. Current is positive from A to B. A Cell has its negative end at A.</summary>
    public class CircuitsPart
    {
        public CircuitsKind Kind;
        public int A, B;
        public string Name = "", Label = "";
        /// <summary>Resistance in Ω, or the emf in V for a Cell.</summary>
        public double Value;
        /// <summary>An open switch, a lead that isn't connected, or a lamp that has burnt out.</summary>
        public bool Open;
        /// <summary>For an open lamp: the bulb was taken out of its holder, and did not burn out.</summary>
        public bool Taken;
        public double Amps, Volts;                  // Volts is the potential at A less the potential at B
        public double Watts => Math.Abs(Amps * Volts);

        // ---- what the learner sees
        public Func<bool> Hidden = () => false;     // the reading of a meter shows ? while this is true
        public double Side = 1, Rated = 1, At = 0.5;
        public string Model = "";
        internal V3 Middle, Along; internal double Half, Turn, Lever, Bright, Phase, BoardPhase;
        internal Prop Prop; internal Sign Tag, Mark, Letter; internal Shape Plank, Closed, Opened, Glow, Cable; internal Shape[] Halo;
        internal List<(V3 at, double f)> Path = new List<(V3, double)>(); internal V3 From, To;
    }

    /// <summary>
    /// Works out every current and potential in a circuit from Kirchhoff's laws, by solving one set of linear equations.
    /// Wires, ammeters and closed switches have no resistance. The negative end of each battery is at 0 V.
    /// </summary>
    public class CircuitsNet
    {
        public readonly List<V3> Nodes = new List<V3>();
        public readonly List<CircuitsPart> Parts = new List<CircuitsPart>();
        public double[] Potential = new double[0];
        const double Voltmeter = 1e8, Leak = 1e-13;     // Ω, and the S that keeps a loose end from having no potential at all

        /// <summary>The point at a place. The same place always gives the same point.</summary>
        public int Node(V3 at)
        {
            int i = Nodes.FindIndex(n => (n - at).Length < 1e-6);
            if (i < 0) { i = Nodes.Count; Nodes.Add(at); }
            return i;
        }

        static bool Ideal(CircuitsPart p) => p.Kind == CircuitsKind.Wire || p.Kind == CircuitsKind.Ammeter || p.Kind == CircuitsKind.Cell || (p.Kind == CircuitsKind.Switch || p.Kind == CircuitsKind.Loose || p.Kind == CircuitsKind.Inner && p.Value == 0) && !p.Open;

        public void Solve()
        {
            int n = Nodes.Count; var ideal = Parts.FindAll(Ideal); var cells = Parts.FindAll(p => p.Kind == CircuitsKind.Cell); int size = n + ideal.Count;
            var m = new double[size, size + 1];
            for (int i = 0; i < n; i++) m[i, i] = Leak;
            foreach (var p in Parts)
            {
                if (Ideal(p) || p.Open) continue;
                double g = 1 / (p.Kind == CircuitsKind.Voltmeter ? Voltmeter : p.Value);
                m[p.A, p.A] += g; m[p.B, p.B] += g; m[p.A, p.B] -= g; m[p.B, p.A] -= g;
            }
            for (int k = 0; k < ideal.Count; k++)
            {
                var p = ideal[k]; int row = n + k;
                m[p.A, row] += 1; m[p.B, row] -= 1;                     // its current leaves A and enters B
                m[row, p.A] += 1; m[row, p.B] -= 1; m[row, size] = p.Kind == CircuitsKind.Cell ? -p.Value : 0;
            }
            // The currents already balance at the negative end of a battery, so that equation can fix its potential at 0 V.
            foreach (var c in cells) { for (int j = 0; j <= size; j++) m[c.A, j] = 0; m[c.A, c.A] = 1; }

            for (int c = 0; c < size; c++)
            {
                int best = c; for (int r = c + 1; r < size; r++) if (Math.Abs(m[r, c]) > Math.Abs(m[best, c])) best = r;
                if (Math.Abs(m[best, c]) < 1e-18) throw new InvalidOperationException("This circuit has no single solution. Look for a loop of wires.");
                if (best != c) for (int j = c; j <= size; j++) (m[c, j], m[best, j]) = (m[best, j], m[c, j]);
                for (int r = c + 1; r < size; r++)
                {
                    double f = m[r, c] / m[c, c]; if (f == 0) continue;
                    for (int j = c; j <= size; j++) m[r, j] -= f * m[c, j];
                }
            }
            var x = new double[size];
            for (int r = size - 1; r >= 0; r--) { double s = m[r, size]; for (int j = r + 1; j < size; j++) s -= m[r, j] * x[j]; x[r] = s / m[r, r]; }

            Potential = new double[n]; Array.Copy(x, Potential, n);
            for (int i = 0; i < n; i++) if (Math.Abs(Potential[i]) < 1e-6) Potential[i] = 0;
            foreach (var p in Parts)
            {
                p.Volts = Potential[p.A] - Potential[p.B];
                int k = ideal.IndexOf(p);
                p.Amps = k >= 0 ? x[n + k] : p.Open ? 0 : p.Volts / (p.Kind == CircuitsKind.Voltmeter ? Voltmeter : p.Value);
                if (Math.Abs(p.Amps) < 1e-6) p.Amps = 0;
            }
        }
    }
}
