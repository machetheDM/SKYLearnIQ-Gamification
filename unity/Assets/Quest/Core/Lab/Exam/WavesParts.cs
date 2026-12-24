using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>One wave front: where it started, and how far it has spread since then, both in units of the scene.</summary>
    struct WavesFront { public V3 From; public double Radius; }

    /// <summary>Wave fronts of sound over a road. Each one is half a ball: a ring on the road, an arch above it, and a faint dome.</summary>
    class WavesRings
    {
        class Shell { public Shape Ring, Arch, Dome; public double Built; }
        readonly List<Shell> shells = new List<Shell>();
        const double Thick = 0.06;

        public WavesRings(Scene scene, int count, string colour = "1D4ED8", string dome = "3B82F6")
        {
            for (int i = 0; i < count; i++)
            {
                var s = new Shell { Ring = scene.Shape(colour, 1, true), Arch = scene.Shape(colour, 1, true), Dome = scene.Shape(dome, 0.03, true) };
                s.Dome.Spin(Enumerable.Range(0, 9).Select(k => (Math.Cos(k * Math.PI / 16), Math.Sin(k * Math.PI / 16))).ToList(), 32);
                shells.Add(s);
            }
        }

        /// <summary>Shows these fronts and hides the rest. They fade away towards the distance far.</summary>
        public void Draw(IReadOnlyList<WavesFront> fronts, double far)
        {
            for (int i = 0; i < shells.Count; i++)
            {
                var s = shells[i]; double r = i < fronts.Count ? fronts[i].Radius : 0;
                bool on = r > 0.15 && r < far; s.Ring.Visible = s.Arch.Visible = s.Dome.Visible = on; if (!on) continue;
                // The line keeps about the same thickness whatever the size of the ring.
                if (s.Built == 0 || r / s.Built > 1.3 || r / s.Built < 0.77)
                { s.Built = r; double w = Math.Min(0.4, Thick / r); s.Ring.Ring(1 - w, 1, 48); WavesShapes.Arc(s.Arch, 1 - w, 0, 180, 28); }
                double fade = Math.Round(Math.Max(0.08, Math.Min(1, 1.2 * (1 - r / far))) * 20) / 20;
                foreach (var x in new[] { s.Ring, s.Arch, s.Dome }) { x.At = fronts[i].From; x.Scale = new V3(r, r, r); }
                s.Ring.Alpha = 0.95 * fade; s.Arch.Alpha = 0.6 * fade; s.Dome.Alpha = 0.035 * fade;
            }
        }
    }

    /// <summary>The part of each wave front that goes one way: an upright arc that faces the viewer.</summary>
    class WavesArcs
    {
        readonly List<(Shape shape, double[] built)> arcs = new List<(Shape, double[])>();
        readonly double middle, half;

        /// <summary>Middle is the direction in degrees: 0 for right and 180 for left. Half is the angle on each side of it.</summary>
        public WavesArcs(Scene scene, int count, string colour, double middle, double half)
        { this.middle = middle; this.half = half; for (int i = 0; i < count; i++) arcs.Add((scene.Shape(colour, 1, true), new double[1])); }

        public void Draw(IReadOnlyList<WavesFront> fronts, double far)
        {
            for (int i = 0; i < arcs.Count; i++)
            {
                var (s, built) = arcs[i]; double r = i < fronts.Count ? fronts[i].Radius : 0;
                s.Visible = r > 0.15 && r < far; if (!s.Visible) continue;
                if (built[0] == 0 || r / built[0] > 1.25 || r / built[0] < 0.8) { built[0] = r; WavesShapes.Arc(s, 1 - Math.Min(0.4, 0.085 / r), middle - half, middle + half, 20); }
                s.At = fronts[i].From; s.Scale = new V3(r, r, 1); s.Alpha = Math.Round(Math.Max(0.12, Math.Min(1, 1.35 * (1 - r / far))) * 20) / 20;
            }
        }
    }

    static class WavesShapes
    {
        /// <summary>A flat arc facing the viewer, with an outer radius of 1. Angles are in degrees from the right.</summary>
        public static Shape Arc(Shape s, double inner, double from, double to, int steps)
        {
            var points = new List<V3>(); var tri = new List<int>();
            for (int k = 0; k <= steps; k++)
            {
                double a = (from + (to - from) * k / steps) * Math.PI / 180, x = Math.Cos(a), y = Math.Sin(a);
                points.Add(new V3(x * inner, y * inner, 0)); points.Add(new V3(x, y, 0));
                if (k > 0) { int n = k * 2; tri.AddRange(new[] { n - 2, n, n - 1, n - 1, n, n + 1 }); }
            }
            return s.Set(points, tri);
        }

        /// <summary>A line with a small crossbar at each end, for marking a distance.</summary>
        public static Shape Span(Shape s, V3 a, V3 b, double bar = 0.16, double thick = 0.05)
        {
            var d = (b - a).Unit; var up = new V3(-d.Y, d.X, 0);
            var points = new List<V3>(); var tri = new List<int>();
            void Box(V3 p, V3 q, V3 side) { int n = points.Count; points.AddRange(new[] { p - side, p + side, q + side, q - side }); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); }
            Box(a, b, up * (thick / 2)); Box(a, a + d * thick, up * bar); Box(b - d * thick, b, up * bar);
            return s.Set(points, tri);
        }

        /// <summary>A number with all its decimals, as an instrument shows it.</summary>
        public static string Fix(double v, int places) => MechanicsShapes.Fix(v, places);

        /// <summary>Places a vehicle from blender/lab/waves.py, turns its wheels, and flashes the lamps of an ambulance.</summary>
        public static void Drive(Prop vehicle, double x, double z, double metres, double clock, bool left = false)
        {
            vehicle.At = new V3(x, 0, z); vehicle.Turn = new V3(0, left ? 180 : 0, 0);
            foreach (var w in new[] { "Wheel1", "Wheel2", "Wheel3", "Wheel4" }) vehicle[w].Turn = new V3(0, 0, -(left ? -x : x) * metres / 0.36 * 180 / Math.PI % 360);
            if (Array.IndexOf(vehicle.Model.Parts, "LampA") < 0) return;
            bool first = clock % 0.7 < 0.35;
            foreach (var (n, on) in new[] { ("LampA", first), ("LampB", !first) }) { vehicle[n].Colour = on ? "FF2A1F" : "7F1D1D"; vehicle[n].Glow = on ? 1 : 0.1; }
        }
    }
}
