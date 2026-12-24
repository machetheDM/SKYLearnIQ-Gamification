using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>Values from the CAPS data sheet (Table 4 and the periodic table) for the electrochemistry exam problems.</summary>
    class ElectrochemMetal
    {
        public string Name, Symbol, Ion, Colour, Solution, Dot;     // Dot is the colour of its ions in a magnified view
        public int Charge;
        public double Potential, MolarMass;

        static ElectrochemMetal New(string name, string symbol, int charge, double potential, double mass, string colour, string solution, string dot) => new ElectrochemMetal
        { Name = name, Symbol = symbol, Charge = charge, Ion = symbol + (charge == 1 ? "⁺" : charge == 2 ? "²⁺" : "³⁺"), Potential = potential, MolarMass = mass, Colour = colour, Solution = solution, Dot = dot };

        static readonly ElectrochemMetal[] all =
        {
            New("magnesium", "Mg", 2, -2.36, 24, "C5CACE", "DCECF4", "7C93A8"), New("aluminium", "Al", 3, -1.66, 27, "C9CED2", "DCECF4", "7C93A8"), New("zinc", "Zn", 2, -0.76, 65, "9FA9B1", "DCECF4", "5F7F99"),
            New("chromium", "Cr", 3, -0.74, 52, "B9C2CC", "4F8F7A", "2F8F6B"), New("iron", "Fe", 2, -0.44, 56, "6A6E73", "BFDDB4", "5C9A55"),
            New("cadmium", "Cd", 2, -0.40, 112, "B7BCC4", "DCECF4", "7F8FB5"), New("nickel", "Ni", 2, -0.27, 59, "B5B09E", "5DB98A", "1F9D63"),
            New("tin", "Sn", 2, -0.14, 119, "C6C9C9", "DCECF4", "8290A0"), New("lead", "Pb", 2, -0.13, 207, "5B626B", "DCECF4", "69758A"),
            New("copper", "Cu", 2, 0.34, 63.5, "C9743F", "1565C8", "1D5FBF"), New("silver", "Ag", 1, 0.80, 108, "DDE1E4", "DCECF4", "7E95A8")
        };
        public static ElectrochemMetal Get(string symbol) => all.First(m => m.Symbol == symbol);
        /// <summary>The electrons in a half-reaction: e⁻, 2e⁻ or 3e⁻.</summary>
        public string Electrons => ElectrochemText.Electrons(Charge);
        public string Oxidation => $"{Symbol} → {Ion} + {Electrons}";
        public string Reduction => $"{Ion} + {Electrons} → {Symbol}";
    }

    static class ElectrochemText
    {
        public static string Electrons(int n) => (n == 1 ? "" : n.ToString()) + "e⁻";
        /// <summary>A power of ten as in a paper: 1,51 × 10²².</summary>
        public static string Sci(double v, int places = 2)
        {
            int p = (int)Math.Floor(Math.Log10(Math.Abs(v)) + 1e-9);
            if (Math.Round(Math.Abs(v) / Math.Pow(10, p), places) >= 10) p++;
            return $"{Text.Num(v / Math.Pow(10, p), places)} × 10{string.Concat(p.ToString().Select(c => c == '-' ? '⁻' : "⁰¹²³⁴⁵⁶⁷⁸⁹"[c - '0']))}";
        }
        /// <summary>A negative potential in brackets, as learners should write it.</summary>
        public static string Volts(double v) => v < 0 ? $"({Redox.Fixed(v, 2)})" : Redox.Fixed(v, 2);
        public static string Capital(string s) => char.ToUpperInvariant(s[0]) + s.Substring(1);
    }

    /// <summary>What happens to one group of particles at the surface of an electrode.</summary>
    class ElectrochemChange
    {
        /// <summary>One atom or ion: where it is in its group before and just after the change, and how it then leaves. x points into the metal.</summary>
        public class Ball { public double X, Y, X2, Y2, AwayX, AwayY, Size = 0.075; public string Colour; }
        public class Name { public string Text; public double X, Y, AwayX, AwayY; }
        public Ball[] Balls; public Name[] Before = new Name[0], After = new Name[0];
        public int Electrons;
        public bool Gains;                  // the particles take electrons from the electrode
        public bool FromMetal, ToMetal;     // an atom that leaves the metal, or an ion that joins it
        public string Joined;               // the colour of the new atom, if it is not the colour of the electrode

        const double Out = -0.36, Down = -0.1;
        static Ball B(double x, double y, double x2, double y2, string colour, double size = 0.075, double awayX = Out, double awayY = Down) => new Ball { X = x, Y = y, X2 = x2, Y2 = y2, Colour = colour, Size = size, AwayX = awayX, AwayY = awayY };
        static Name N(string text, double x, double y, double awayX = Out, double awayY = Down) => new Name { Text = text, X = x, Y = y, AwayX = awayX, AwayY = awayY };
        public const string Chlorine = "4CAF50", Hydrogen = "FFFFFF", Oxygen = "E0483B";

        public static ElectrochemChange Leave(ElectrochemMetal m) => new ElectrochemChange { FromMetal = true, Electrons = m.Charge, Balls = new[] { B(0, 0, 0, 0, m.Dot) }, After = new[] { N(m.Ion, 0, 0.13) } };
        public static ElectrochemChange Join(ElectrochemMetal m) => new ElectrochemChange { ToMetal = true, Gains = true, Electrons = m.Charge, Balls = new[] { B(0, 0, 0, 0, m.Dot) }, Before = new[] { N(m.Ion, 0, 0.13) } };
        /// <summary>X₂ + 2e⁻ → 2X⁻.</summary>
        public static ElectrochemChange GasToIons(string gas, string ion, string colour) => new ElectrochemChange
        { Gains = true, Electrons = 2, Balls = new[] { B(-0.02, 0.055, -0.02, 0.1, colour), B(-0.02, -0.055, -0.02, -0.1, colour) }, Before = new[] { N(gas, -0.02, 0.19) }, After = new[] { N(ion, -0.15, 0.13), N(ion, -0.15, -0.11) } };
        /// <summary>2X⁻ → X₂ + 2e⁻.</summary>
        public static ElectrochemChange IonsToGas(string gas, string ion, string colour) => new ElectrochemChange
        { Electrons = 2, Balls = new[] { B(-0.02, 0.1, -0.02, 0.055, colour, 0.075, -0.2, 0.3), B(-0.02, -0.1, -0.02, -0.055, colour, 0.075, -0.2, 0.3) }, Before = new[] { N(ion, -0.15, 0.13), N(ion, -0.15, -0.11) }, After = new[] { N(gas, -0.16, 0, -0.2, 0.3) } };
        /// <summary>H₂ → 2H⁺ + 2e⁻.</summary>
        public static ElectrochemChange HydrogenToIons() => new ElectrochemChange
        { Electrons = 2, Balls = new[] { B(-0.01, 0.038, -0.02, 0.09, Hydrogen, 0.05), B(-0.01, -0.038, -0.02, -0.09, Hydrogen, 0.05) }, Before = new[] { N("H₂", -0.01, 0.15) }, After = new[] { N("H⁺", -0.13, 0.11), N("H⁺", -0.13, -0.09) } };
        /// <summary>2H⁺ + 2e⁻ → H₂.</summary>
        public static ElectrochemChange IonsToHydrogen() => new ElectrochemChange
        { Gains = true, Electrons = 2, Balls = new[] { B(-0.02, 0.09, -0.01, 0.038, Hydrogen, 0.05, -0.12, 0.3), B(-0.02, -0.09, -0.01, -0.038, Hydrogen, 0.05, -0.12, 0.3) }, Before = new[] { N("H⁺", -0.13, 0.11), N("H⁺", -0.13, -0.09) }, After = new[] { N("H₂", -0.15, 0, -0.12, 0.3) } };
        /// <summary>Fe³⁺ + e⁻ → Fe²⁺. The ion does not join the platinum.</summary>
        public static ElectrochemChange IronIons() => new ElectrochemChange
        { Gains = true, Electrons = 1, Balls = new[] { B(0, 0, 0, 0, "C77B1E") }, Before = new[] { N("Fe³⁺", 0, 0.13) }, After = new[] { N("Fe²⁺", 0, 0.13) } };
        /// <summary>2H₂O + 2e⁻ → H₂ + 2OH⁻.</summary>
        public static ElectrochemChange WaterToHydrogen() => new ElectrochemChange
        {
            Gains = true, Electrons = 2,
            Balls = new[]
            {
                B(-0.05, 0.12, -0.13, 0.13, Oxygen, 0.07), B(-0.05, -0.12, -0.13, -0.13, Oxygen, 0.07), B(0.02, 0.05, 0.01, 0.036, Hydrogen, 0.045, -0.1, 0.34), B(0.02, -0.05, 0.01, -0.036, Hydrogen, 0.045, -0.1, 0.34),
                B(-0.1, 0.19, -0.18, 0.2, Hydrogen, 0.045), B(-0.1, -0.19, -0.18, -0.2, Hydrogen, 0.045)
            },
            Before = new[] { N("H₂O", -0.2, 0.11), N("H₂O", -0.2, -0.11) }, After = new[] { N("H₂", 0.0, 0.13, -0.1, 0.34), N("OH⁻", -0.27, 0.11), N("OH⁻", -0.27, -0.13) }
        };
        /// <summary>2H₂O → O₂ + 4H⁺ + 4e⁻.</summary>
        public static ElectrochemChange WaterToOxygen() => new ElectrochemChange
        {
            Electrons = 4,
            Balls = new[]
            {
                B(-0.05, 0.12, 0, 0.055, Oxygen, 0.07, -0.12, 0.34), B(-0.05, -0.12, 0, -0.055, Oxygen, 0.07, -0.12, 0.34), B(0.02, 0.06, -0.14, 0.05, Hydrogen, 0.045), B(0.02, -0.06, -0.14, -0.05, Hydrogen, 0.045),
                B(-0.1, 0.19, -0.18, 0.16, Hydrogen, 0.045), B(-0.1, -0.19, -0.18, -0.16, Hydrogen, 0.045)
            },
            Before = new[] { N("H₂O", -0.2, 0.11), N("H₂O", -0.2, -0.11) }, After = new[] { N("O₂", 0.0, 0.17, -0.12, 0.34), N("4H⁺", -0.28, 0) }
        };
    }

    /// <summary>
    /// A round window with the surface of an electrode greatly magnified. Metal atoms are on one side and the solution on
    /// the other. Changes take place at the surface, one above the other.
    /// </summary>
    class ElectrochemLens
    {
        public const double Radius = 0.6;
        readonly Scene scene; readonly Prop frame; readonly Sign title; readonly Sign[] names = new Sign[6]; readonly Shape pointer;
        readonly double side, scale;            // side −1: the metal is on the left
        public readonly V3 At;
        public string Metal = "9FA9B1";
        /// <summary>The changes that take turns. An empty array shows only the surface and the ions near it.</summary>
        public ElectrochemChange[] Changes = new ElectrochemChange[0];
        /// <summary>True while a current flows.</summary>
        public bool Moving;
        /// <summary>Hides the changes, also while the clock stands still, so that a window cannot answer a question.</summary>
        public bool Hidden;
        /// <summary>False while a question asks about the electrons.</summary>
        public bool Electrons;
        /// <summary>Ions that wait in the solution: colour, radius and number.</summary>
        public readonly List<(string colour, double size, int count)> Waiting = new List<(string, double, int)>();
        public string Title { get => title.Text; set => title.Text = value; }
        public bool Visible { get => frame.Visible; set { frame.Visible = pointer.Visible = title.Visible = value; } }
        double phase, wander;
        /// <summary>Where the waiting ions are: spread out, so that no two look like a molecule.</summary>
        static readonly (double, double)[] Places = { (-0.33, 0.32), (-0.13, -0.41), (-0.45, -0.06), (-0.1, 0.45), (-0.3, -0.33), (-0.47, 0.17), (-0.18, 0.1), (-0.27, -0.12), (0.02, 0.3), (-0.45, -0.26), (-0.02, -0.2), (-0.2, 0.26), (-0.12, -0.05), (0.03, -0.38), (-0.31, 0.12), (-0.18, -0.24) };

        /// <summary>At is the middle of the window, and spot is the place on the electrode that it magnifies.</summary>
        public ElectrochemLens(Scene scene, V3 at, V3 spot, double side, double scale = 1, string tap = "")
        {
            this.scene = scene; this.side = side; this.scale = scale; At = at;
            frame = scene.Add("ElectrochemLens", at.X, at.Y, at.Z); frame.Scale = scale; frame.Tap = tap; frame["Back"].Colour = "A9CFE0";
            var way = new V3(spot.X - at.X, spot.Y - at.Y, 0).Unit;
            pointer = scene.Shape("5B6B78").Tube(new[] { at + way * (0.63 * scale), spot }, 0.009, 6);
            title = scene.Label("", at.X, at.Y - 0.76 * scale, at.Z - 0.05, 0.11 * scale, "334155");
            for (int i = 0; i < names.Length; i++) names[i] = scene.Label("", at.X, at.Y, at.Z, 0.1 * scale);
        }

        /// <summary>Points the camera at this window.</summary>
        public void Look() => scene.Look(At.X, At.Y - 0.05 * scale, At.Z, 2.75 * scale, 0, 0);

        V3 Place(double x, double y, double z) => At + new V3(x * side, y, z) * scale;
        static double Smooth(double t) { t = Math.Min(1, Math.Max(0, t)); return t * t * (3 - 2 * t); }
        void Ball(double x, double y, double z, double size, string colour, bool bright = false)
        {
            if (size <= 0.002 || x * x + y * y > (Radius - size * 0.6) * (Radius - size * 0.6)) return;      // nothing may stick out of the window
            scene.Dots.Add(new Dot { At = Place(x, y, z), Size = size * scale, Colour = colour, Alpha = 1, Bright = bright });
        }

        public void Draw(double dt, double speed = 1)
        {
            foreach (var n in names) n.Text = "";
            if (!Visible) return;
            wander += dt; if (Moving) phase += dt * 0.27 * speed;
            for (int k = 0; k < 3; k++) for (int j = -3; j <= 3; j++) Ball(0.2 + 0.15 * k, j * 0.15, 0, 0.077, Metal);
            int n0 = 0;
            foreach (var (colour, size, count) in Waiting)
                for (int i = 0; i < count; i++, n0++)
                {
                    var (u, v) = Places[n0 % Places.Length];
                    double x = u + 0.02 * Math.Sin(wander * 0.9 + n0 * 2.1), y = v + 0.025 * Math.Cos(wander * 0.7 + n0 * 1.3);
                    Ball(x, y, 0.06, size * 0.72, colour);
                }
            if (Hidden || Changes.Length == 0 || !Moving && phase == 0) return;
            for (int e = 0; e < 2; e++)
            {
                double all = phase + e * 0.5; int turn = (int)Math.Floor(all) * 2 + e;
                One(Changes[turn % Changes.Length], all - Math.Floor(all), e == 0 ? 0.2 : -0.24, e * 3);
            }
        }

        void One(ElectrochemChange c, double t, double row, int first)
        {
            // Come to the surface until 0,42. Change until 0,6. Then go away.
            double come = Smooth(t / 0.42), change = Smooth((t - 0.42) / 0.18), go = Smooth((t - 0.6) / 0.4);
            double small = Math.Min(1, Math.Min(t / 0.06, (1 - t) / 0.06));
            double touch = c.FromMetal || c.ToMetal ? 0.05 : 0.03;
            foreach (var b in c.Balls)
            {
                double x = touch + (b.X + (b.X2 - b.X) * change), y = row + (b.Y + (b.Y2 - b.Y) * change), size = b.Size;
                string colour = b.Colour;
                if (c.FromMetal) { x += 0.15 * (1 - Smooth(t / 0.25)); if (t < 0.5) colour = Metal; size = 0.077; }
                else { x += -0.5 * (1 - come); y += 0.12 * (1 - come); size *= small; }
                if (c.ToMetal) { x += 0.15 * Smooth((t - 0.75) / 0.25); if (t > 0.52) colour = c.Joined ?? Metal; size = b.Size * Math.Min(1, t / 0.06); }
                else { x += b.AwayX * 1.3 * go; y += b.AwayY * go; size *= Math.Min(1, (1 - t) / 0.06); }
                Ball(x, y, -0.03, size, colour);
            }
            // The Fe³⁺ ion becomes Fe²⁺: only its name changes.
            var labels = t < 0.5 ? c.Before : c.After;
            for (int i = 0; i < Math.Min(3, labels.Length); i++)
            {
                var l = labels[i]; double x = touch + l.X, y = row + l.Y;
                if (t < 0.5) { x += -0.5 * (1 - come); y += 0.12 * (1 - come); } else { x += l.AwayX * 1.3 * go; y += l.AwayY * go; }
                if (small < 1 || x * x + y * y > 0.27) continue;
                names[first + i].Text = l.Text; names[first + i].At = Place(x, y, -0.12);
            }
            if (!Electrons) return;
            // Electrons go through the metal, from its top to the surface or the other way.
            for (int i = 0; i < c.Electrons; i++)
            {
                double start = c.Gains ? 0.08 : 0.46, u = (t - start - i * 0.05) / 0.3; if (u < 0 || u > 1) continue;
                double way = c.Gains ? u : 1 - u; way = Smooth(way);
                double top = 0.52, long1 = top - row, long2 = 0.2, d = way * (long1 + long2);
                var (x, y) = d < long1 ? (0.275, top - d) : (0.275 - (d - long1), row);
                Ball(x, y + 0.03 * (i - 1), -0.12, 0.03, Redox.Electron, true);
            }
        }
    }
}
