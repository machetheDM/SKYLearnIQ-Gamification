using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>One lamp that shines on the plate of the photocell.</summary>
    class WavesLamp
    {
        public Prop Prop; public Shape Beam;
        public double Energy;           // of one photon, × 10⁻¹⁹ J
        public double Rate;             // photons drawn each second
        public double Due;
        public double Nm => VisibleLight.H * VisibleLight.C / (Energy * 1e-19) * 1e9;
    }

    /// <summary>
    /// A photocell in a circuit with a battery and an ammeter. Every photon with enough energy frees one electron, and the
    /// battery takes all of them round the circuit. Energies are in 10⁻¹⁹ J.
    /// </summary>
    class WavesCell
    {
        class Photon { public WavesLamp Lamp; public double Way, Energy; public V3 Off; public string Colour; }
        class Electron { public V3 At; public double Speed; }
        const double PerRoot = 1.55;    // units per second of an electron with 10⁻¹⁹ J

        public readonly Prop Cell; public readonly Sign Current, Plate, Collector;
        public readonly List<WavesLamp> Lamps = new List<WavesLamp>();
        public double Work;
        /// <summary>Electrons freed since the start, for tests.</summary>
        public int Freed { get; private set; }
        readonly List<Photon> photons = new List<Photon>(); readonly List<Electron> electrons = new List<Electron>();
        readonly Scene scene; readonly Random random = new Random(3);

        public WavesCell(Scene scene)
        {
            this.scene = scene; Cell = scene.Add("Photocell");
            var supply = scene.Add("PowerSupply", -0.6, 0, -1.1); scene.Display(supply, "Display", 0.26, "7CFFB2").Text = "6,0 V";
            var amp = scene.Add("Meter", 1.95, 0, -1.1); Current = scene.Display(amp, "Display", 0.2);
            V3 plus = supply.Anchor("Plus"), minus = supply.Anchor("Minus"), post = Cell.Anchor("PlatePost");
            Lead("1F2937", post, post + new V3(-0.1, -0.5, -0.1), new V3(-2.3, 1.2, -0.75), new V3(-1.95, 0.35, -1.7), minus + new V3(-0.35, -0.15, -0.3), minus);
            Lead("DC2626", plus, plus + new V3(0.15, -0.18, -0.25), new V3(0.85, 0.2, -2.0), new V3(1.3, 1.0, -1.4), amp.Anchor("Plus") + new V3(-0.1, 0.22, 0), amp.Anchor("Plus"));
            scene.Cable(amp.Anchor("Minus"), Cell.Anchor("CollectorPost"), "DC2626", 0.2);
            scene.Label("Ammeter", 1.95, 1.72, -1.1, 0.2); scene.Label("Battery", -0.6, 1.5, -1.1, 0.2);
            Plate = scene.Label("Metal plate", -2.3, 3.62, -0.2, 0.2); Collector = scene.Label("Collector", 0.95, 1.62, -0.5, 0.2);
        }

        /// <summary>A lead that goes smoothly through the points.</summary>
        void Lead(string colour, params V3[] p)
        {
            var path = new List<V3>();
            for (int i = 0; i + 1 < p.Length; i++)
                for (int k = 0; k <= (i + 2 == p.Length ? 8 : 7); k++)
                {
                    double t = k / 8.0; V3 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(p.Length - 1, i + 2)];
                    path.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * (t * t) + (b * 3 - a - c * 3 + d) * (t * t * t)) * 0.5);
                }
            scene.Shape(colour).Tube(path, 0.024);
        }

        /// <summary>Adds a lamp that points at the plate.</summary>
        public WavesLamp Lamp(V3 at, double scale, string tap)
        {
            var d = Cell.Anchor("PlateFace") - at; double turn = Math.Atan2(-d.Y, -d.X) * 180 / Math.PI;
            var lamp = new WavesLamp { Prop = scene.Add("LightSource", at.X, at.Y, at.Z), Beam = scene.Shape("FFFFFF", 0.2, true) };
            lamp.Prop.Turn = new V3(0, 0, turn); lamp.Prop.Scale = scale; lamp.Prop.Tap = tap;
            lamp.Beam.Spin(new List<(double, double)> { (0.19 * scale, 0.2 * scale), (0.42, d.Length) }, 24); lamp.Beam.At = at; lamp.Beam.Turn = new V3(0, 0, Math.Atan2(d.Y, d.X) * 180 / Math.PI - 90);
            Lamps.Add(lamp); return lamp;
        }

        public void Clear() { photons.Clear(); electrons.Clear(); }

        public void Step(double dt)
        {
            V3 plate = Cell.Anchor("PlateFace"); double end = Cell.Anchor("CollectorFace").X;
            foreach (var lamp in Lamps)
            {
                bool seen = VisibleLight.Seen(lamp.Nm), on = lamp.Rate > 0; string colour = seen ? VisibleLight.Colour(lamp.Nm) : "7C3AED";
                lamp.Prop["Lens"].Colour = seen && on ? colour : "374151"; lamp.Prop["Lens"].Glow = seen && on ? 0.9 : 0.05;
                lamp.Beam.Visible = seen && on; lamp.Beam.Colour = colour; lamp.Beam.Alpha = Math.Min(0.32, 0.07 + lamp.Rate * 0.013);
                lamp.Due += lamp.Rate * dt;
                for (; lamp.Due >= 1; lamp.Due--)
                {
                    double a = random.NextDouble() * 2 * Math.PI, r = Math.Sqrt(random.NextDouble()) * 0.4;
                    photons.Add(new Photon { Lamp = lamp, Energy = lamp.Energy, Off = new V3(0, r * Math.Cos(a), r * Math.Sin(a)), Colour = colour });
                }
            }
            foreach (var p in photons)
            {
                p.Way += dt * 3.6 / (plate - p.Lamp.Prop.At).Length;
                if (p.Way < 1 || p.Energy <= Work + 1e-9) continue;
                // Electrons lose a little energy on the way out, so not all of them have the maximum.
                Freed++; electrons.Add(new Electron { At = plate + p.Off + new V3(0.04, 0, 0), Speed = Math.Max(0.25, Math.Sqrt((p.Energy - Work) * (0.8 + 0.2 * random.NextDouble())) * PerRoot) });
            }
            photons.RemoveAll(p => p.Way >= 1);
            foreach (var e in electrons) e.At += new V3(e.Speed * dt, 0, 0);
            electrons.RemoveAll(e => e.At.X >= end); if (electrons.Count > 130) electrons.RemoveRange(0, electrons.Count - 130);
            scene.Dots.Clear();
            foreach (var p in photons) scene.Dots.Add(new Dot { At = V3.Lerp(p.Lamp.Prop.At, plate + p.Off, p.Way), Size = 0.075, Alpha = 1, Colour = p.Colour, Bright = true });
            foreach (var e in electrons) scene.Dots.Add(new Dot { At = e.At, Size = 0.07, Alpha = 1, Colour = "111827", Bright = true });
        }
    }
}
