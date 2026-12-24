using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Light of one frequency falls on a metal plate in an evacuated tube. An opposing voltage turns the electrons back.
    /// Frequencies are in 10¹⁴ Hz and energies in 10⁻¹⁹ J, as on the learner's graph.
    /// </summary>
    public class Photoelectric : Experiment
    {
        const double H = VisibleLight.H * 1e33, E = 1.6;            // 10⁻³³ J·s fits 10¹⁴ Hz and 10⁻¹⁹ J; 1 V stops 1,6 × 10⁻¹⁹ J
        const double Full = 60, Falls = 1.3;                        // nA at full brightness, and how the current falls as the voltage rises

        // Accepted work functions of clean metals: 2,14 eV, 2,36 eV, 2,87 eV and 4,30 eV.
        static readonly (string name, double work, string colour)[] Metals =
        {
            ("Caesium", 2.14 * E, "D8C284"), ("Sodium", 2.36 * E, "D5DAE0"), ("Calcium", 2.87 * E, "B9B3A2"), ("Zinc", 4.30 * E, "93A5B8")
        };

        class Photon { public double Way; public V3 Off; public string Colour; public double F; }
        class Electron { public V3 At; public double Speed, Up, Side; }
        readonly List<Photon> photons = new List<Photon>();
        readonly List<Electron> electrons = new List<Electron>();
        const double PerVolt = 1.9;                                 // an electron with 1 eV is drawn at this many units per second

        Prop cell, lamp;
        LabChoice metal;
        LabSlider frequency, bright, voltage;
        Sign amps, volts, supply, light;
        Shape beam, cathodeSpot;
        double due, noise, noiseTimer;
        int main;
        Question gradient, threshold, work;

        public override string Id => "photoelectric";
        public override string Title => "Photoelectric effect: find Planck's constant";
        public override string Topic => "Photoelectric effect and spectra";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find the threshold frequency of a metal and Planck's constant from a graph of the electrons' maximum kinetic energy against the frequency of the light.";
        public override string[] Method => new[]
        {
            "Choose a metal. Raise the frequency until electrons leave the plate and the ammeter shows a current.",
            "Change only the brightness and watch the ammeter. Then change it back.",
            "Raise the opposing voltage slowly until the ammeter first shows 0,0 nA. This is the stopping voltage. Record it.",
            "Repeat for at least five frequencies with the same metal, spread out as far as you can.",
            "If you have time, repeat with another metal and compare the two lines."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Frequency of the light"), ("Dependent", "Maximum kinetic energy of the electrons, from the stopping voltage"),
            ("Controlled", "Metal, brightness of the light")
        };
        public override string[] Safety => new[] { "Ultraviolet light damages eyes and skin. Use a closed lamp and special goggles.", "Caesium, sodium and calcium react with water and air, so the metal must stay sealed in the tube." };
        public override string Model => "Brightness here means the number of photons each second, and it stays the same when you change the frequency. About one photon in three frees an electron; in a real tube it is far fewer. Small extra voltages between the two metals of a real tube are left out.";
        public override string[] DataSheet => new[] { "E = W<sub>0</sub> + E<sub>k(max)</sub>", "E = hf and W<sub>0</sub> = hf<sub>0</sub>", "E<sub>k(max)</sub> = eV<sub>stopping</sub>", "e = 1,6 × 10⁻¹⁹ C", "c = 3,0 × 10⁸ m·s⁻¹" };

        double F => frequency.Value;
        double Nm => VisibleLight.C / (F * 1e14) * 1e9;
        double MaxEnergy => H * F - Metals[metal.Index].work;       // negative below the threshold
        double Stopping => MaxEnergy / E;
        double Current => MaxEnergy <= 0 || voltage.Value >= Stopping ? 0 : Full * bright.Value / 100 * Math.Pow(1 - voltage.Value / Stopping, Falls);
        double Shown => Math.Round(Math.Max(0, Current + noise), 1);

        protected override void Build()
        {
            Scene.Look(0.1, 2.85, 0, 12.2, 6, 9);
            cell = Scene.Add("Photocell"); cell.Tap = "metal";
            var from = new V3(1.35, 4.75, 0); var to = cell.Anchor("PlateFace"); var d = to - from;
            double turn = Math.Atan2(-d.Y, -d.X) * 180 / Math.PI;
            Scene.Add("LampPole", from.X + 0.75 * -d.Unit.X, 0, 0.5);
            lamp = Scene.Add("LightSource", from.X, from.Y, from.Z); lamp.Turn = new V3(0, 0, turn); lamp.Tap = "frequency";
            beam = Scene.Shape("FFFFFF", 0.2, true).Spin(new List<(double, double)> { (0.19, 0.2), (0.5, d.Length) }, 24);
            beam.At = from; beam.Turn = new V3(0, 0, Math.Atan2(d.Y, d.X) * 180 / Math.PI - 90);
            cathodeSpot = Scene.Shape("FFFFFF", 0.35, true).Ring(0, 0.52, 28); cathodeSpot.At = to + new V3(0.01, 0, 0); cathodeSpot.Turn = new V3(0, 0, -90);

            var psu = Scene.Add("PowerSupply", 0, 0, -1.1); psu.Tap = "voltage"; supply = Scene.Display(psu, "Display", 0.26, "7CFFB2");
            var volt = Scene.Add("Meter", -2.15, 0, -1.1); volts = Scene.Display(volt, "Display", 0.24); volt["Case"].Colour = "DC2626";
            var amp = Scene.Add("Meter", 2.15, 0, -1.1); amps = Scene.Display(amp, "Display", 0.2);
            V3 plus = psu.Anchor("Plus"), minus = psu.Anchor("Minus"), post = cell.Anchor("PlatePost");
            Lead("DC2626", post, post + new V3(-0.1, -0.5, -0.1), new V3(-1.75, 1.5, -0.55), new V3(-1.3, 0.9, -1.2), plus + new V3(-0.2, 0.1, -0.2), plus);
            Lead("DC2626", volt.Anchor("Plus"), volt.Anchor("Plus") + new V3(0.1, 0.22, 0), new V3(-1.5, 1.35, -1.35), new V3(-1.35, 0.35, -1.95), plus + new V3(-0.15, -0.12, -0.2), plus);
            Lead("1F2937", volt.Anchor("Minus"), volt.Anchor("Minus") + new V3(0.12, 0.2, 0), new V3(-1.38, 1.1, -1.35), new V3(-1.2, 0.1, -2.05), minus + new V3(-0.15, -0.2, -0.2), minus);
            Lead("1F2937", minus, minus + new V3(0.15, -0.18, -0.25), new V3(1.15, 0.15, -2.0), new V3(1.45, 1.1, -1.35), amp.Anchor("Plus") + new V3(-0.1, 0.2, 0), amp.Anchor("Plus"));
            Scene.Cable(amp.Anchor("Minus"), cell.Anchor("CollectorPost"), "1F2937", 0.2);
            Scene.Label("Ammeter", 2.15, 1.72, -1.1, 0.19); Scene.Label("Voltmeter", -2.15, 1.72, -1.1, 0.19);
            Scene.Label("Collector (negative)", 2.0, 3.62, -0.2, 0.18);
            plateLabel = Scene.Label("", -2.0, 3.62, -0.2, 0.18);
            electronLabel = Scene.Label("Electrons", 0.1, 1.52, -0.6, 0.18);
            light = Scene.Label("", -0.45, 4.6, 0, 0.19);

            metal = Choice("metal", "Metal on the plate", Metals.Select(m => m.name).ToArray(), () => { voltage.Set(0); Say(); });
            metal.Index = main = Random.Next(0, 3);
            frequency = Slider("frequency", "Frequency of the light (× 10<sup>14</sup> Hz)", 4, 14, 0.2, 4.4, "", Say); frequency.Format = v => Fixed(v, 1);
            bright = Slider("brightness", "Brightness of the light", 10, 100, 10, 50, "%", () => Message = MaxEnergy <= 0 ? "The brightness changed. Look at the plate and the ammeter. Did anything else change?" : voltage.Value >= Stopping ? "The brightness changed. Look at the ammeter. Do any electrons reach the collector now?" : "The current changed. Do you think the stopping voltage changes too? Test it.");
            voltage = Slider("voltage", "Opposing voltage", 0, 4, 0.05, 0, "V"); voltage.Format = v => Fixed(v, 2) + " V"; voltage.Changed = () => { if (MaxEnergy <= 0 || voltage.Value == 0) Say(); else Message = Current == 0 ? "No electrons reach the collector. Lower the voltage a little to check that this is the smallest voltage that stops them." : "Slower electrons turn back. The fastest ones still reach the collector."; };
            Read("Light", () => Num(Nm, 0) + " nm, " + VisibleLight.Name(Nm) + (VisibleLight.Seen(Nm) ? "" : " (invisible)"));
            Read("Ammeter", () => Fixed(Shown, 1) + " nA");
            Read("Voltmeter", () => Fixed(voltage.Value, 2) + " V");
            Table.Columns = new[] { new Column("Metal"), new Column("Frequency", "×10¹⁴ Hz", 1), new Column("Stopping voltage", "V"), new Column("E<sub>k(max)</sub>", "×10⁻¹⁹ J") };
            Table.Needed = 5; Table.MaxRows = 14;
            Say(); Ask(); WavesLab.Mix(Questions, Seed);
        }
        Sign plateLabel, electronLabel;
        /// <summary>A number with all its decimals, as an instrument shows it.</summary>
        static string Fixed(double v, int places) => v.ToString("F" + places, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

        /// <summary>A lead that goes round the front of the instruments and not across their displays.</summary>
        void Lead(string colour, params V3[] p)
        {
            var path = new List<V3>();
            for (int i = 0; i + 1 < p.Length; i++)
                for (int k = 0; k <= (i + 2 == p.Length ? 8 : 7); k++)
                {
                    double t = k / 8.0; V3 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(p.Length - 1, i + 2)];
                    path.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * (t * t) + (b * 3 - a - c * 3 + d) * (t * t * t)) * 0.5);
                }
            Scene.Shape(colour).Tube(path, 0.024);
        }

        void Say()
        {
            string m = Metals[metal.Index].name.ToLowerInvariant();
            Message = MaxEnergy <= 0 ? $"{Cap(VisibleLight.Name(Nm))} light falls on {m}, but no electrons leave it."
                : Current > 0 ? $"Electrons leave the {m}. Raise the opposing voltage until the ammeter shows 0,0 nA." : "Electrons leave the plate, but the voltage turns them all back.";
        }
        static string Cap(string s) => char.ToUpperInvariant(s[0]) + s.Substring(1);

        protected override void Tick(double dt)
        {
            bool seen = VisibleLight.Seen(Nm); string colour = VisibleLight.Colour(Nm);
            noiseTimer -= dt; if (noiseTimer <= 0) { noiseTimer = 0.25; noise = Wobble(0.045); }
            amps.Text = Fixed(Shown, 1) + " nA";
            volts.Text = supply.Text = Fixed(voltage.Value, 2) + " V";
            electronLabel.Visible = MaxEnergy > 0;
            cell["Plate"].Colour = Metals[metal.Index].colour;
            plateLabel.Text = Metals[metal.Index].name + " plate (positive)";
            lamp["Lens"].Colour = seen ? colour : "374151"; lamp["Lens"].Glow = seen ? 0.4 + 0.6 * bright.Value / 100 : 0.05;
            beam.Visible = cathodeSpot.Visible = seen; beam.Colour = cathodeSpot.Colour = colour;
            beam.Alpha = 0.06 + 0.26 * bright.Value / 100; cathodeSpot.Alpha = 0.15 + 0.45 * bright.Value / 100;
            light.Text = seen ? Cap(VisibleLight.Name(Nm)) + " light" : "Ultraviolet light (invisible)";

            if (CanDelete && Table.Rows.Count > 0)
            {
                int most = Enumerable.Range(0, Metals.Length).OrderByDescending(i => Points(Metals[i].name).Count).ThenBy(i => i == main ? 0 : 1).First();
                if (most != main) { main = most; NameMetal(); }
            }
            Fly(dt);
        }

        /// <summary>Photons from the lamp and electrons in the tube, following the same energies as the meters.</summary>
        void Fly(double dt)
        {
            V3 from = lamp.Anchor("Lens"), plate = cell.Anchor("PlateFace"), end = cell.Anchor("CollectorFace");
            double way = (plate - from).Length, gap = end.X - plate.X;
            due += dt * bright.Value / 100 * 34;
            while (due >= 1)
            {
                due--;
                double a = Random.NextDouble() * 2 * Math.PI, r = Math.Sqrt(Random.NextDouble()) * 0.46;
                photons.Add(new Photon { Off = new V3(0, r * Math.Cos(a), r * Math.Sin(a)), Colour = VisibleLight.Colour(Nm), F = F });
            }
            foreach (var p in photons)
            {
                p.Way += dt * 5.5 / way;
                double most = H * p.F - Metals[metal.Index].work;
                if (p.Way < 1 || most <= 0 || Random.NextDouble() > 0.35) continue;
                // One photon frees one electron. Most lose some energy on the way out, so few have the maximum.
                double energy = most / E * (1 - Math.Pow(Random.NextDouble(), 1 / Falls));
                electrons.Add(new Electron { At = plate + p.Off + new V3(0.04, 0, 0), Speed = Math.Sqrt(energy) * PerVolt, Up = (Random.NextDouble() - 0.5) * 0.08, Side = (Random.NextDouble() - 0.5) * 0.08 });
            }
            photons.RemoveAll(p => p.Way >= 1);
            double pull = PerVolt * PerVolt * voltage.Value / (2 * gap);
            foreach (var q in electrons) { q.At += new V3(q.Speed * dt - pull * dt * dt / 2, q.Up * dt, q.Side * dt); q.Speed -= pull * dt; }
            electrons.RemoveAll(q => q.At.X >= end.X || q.At.X < plate.X + 0.02 || (q.Speed <= 0.03 && voltage.Value == 0));
            if (electrons.Count > 120) electrons.RemoveRange(0, electrons.Count - 120);

            Scene.Dots.Clear();
            foreach (var p in photons) Scene.Dots.Add(new Dot { At = V3.Lerp(from, plate + p.Off, p.Way), Size = 0.05, Alpha = 1, Colour = p.Colour, Bright = true });
            foreach (var q in electrons) Scene.Dots.Add(new Dot { At = q.At, Size = 0.062, Alpha = 1, Colour = "111827", Bright = true });
        }

        protected override Cell[] Measure()
        {
            string name = Metals[metal.Index].name;
            if (MaxEnergy <= 0) { Message = "No electrons leave the metal, so there is nothing to stop. Try a higher frequency."; return null; }
            if (Current > 0.05) { Message = "Electrons still reach the collector. Raise the opposing voltage until the ammeter shows 0,0 nA."; return null; }
            if (Table.Rows.Any(r => r[0].Text == name && Math.Abs(r[1].Number - F) < 0.01)) { Message = "You already have this frequency for " + name.ToLowerInvariant() + ". Choose another one, or delete that row first."; return null; }
            double v = Math.Round(voltage.Value + Wobble(0.012), 2);
            Message = voltage.Value - Stopping > 0.11 ? "Recorded. But is this the smallest voltage that stops the electrons? Lower it a little to check." : "Recorded. Choose another frequency and find its stopping voltage.";
            return new Cell[] { name, Math.Round(F, 1), v, Math.Round(v * E, 2) };
        }

        List<(double x, double y)> Points(string name) => Table.Rows.Where(r => r[0].Text == name).Select(r => (r[1].Number, r[3].Number)).ToList();

        public override Graph Graph()
        {
            if (Table.Rows.Count == 0) return null;
            var g = new Graph { Title = "Maximum kinetic energy against frequency", X = "Frequency (×10¹⁴ Hz)", Y = "Ek(max) (×10⁻¹⁹ J)", MinX = 0, MaxX = 14 };
            string[] colours = { "D97706", "2563EB", "059669", "7C3AED" };
            for (int i = 0; i < Metals.Length; i++) { var p = Points(Metals[i].name); if (p.Count > 0) g.Series.Add(new Series { Name = Metals[i].name, Colour = colours[i], Points = p, Fit = p.Count > 1 }); }
            return g;
        }

        /// <summary>The learner's best line for the metal with the most readings: gradient in 10⁻³³ J·s and threshold in 10¹⁴ Hz.</summary>
        (double m, double f0) Line
        {
            get
            {
                var p = Points(Metals[main].name);
                if (p.Count > 1) { var (m, c) = Lab.Graph.BestFit(p); if (m > 0.05 && -c / m > 0.5) return (m, -c / m); }
                return (H, Metals[main].work / H);          // no usable line yet
            }
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Brightness below the threshold", Marks = 2, Ask = "Light shines on a metal, but its frequency is lower than the threshold frequency. The light is made ten times brighter. What happens?",
                Options = new[] { "Still no electrons leave the metal", "Electrons leave, because there is now enough energy in total", "Electrons leave after a while, when the metal has collected enough energy" }, Right = 0,
                Why = "One electron takes the energy of one photon. If hf is smaller than W<sub>0</sub>, no photon can free an electron, however many there are.",
                Slips = { new Slip { Option = 1, Code = "intensity-frees-electrons", Help = "Try it at the bench with a low frequency. Move only the brightness." }, new Slip { Option = 2, Code = "energy-collects", Help = "Did any electrons leave if you waited? Think of one photon and one electron." } }
            });
            Questions.Add(new Question
            {
                Concept = "Brightness above the threshold", Marks = 2, Ask = "Electrons leave the metal. Now the brightness is doubled and the frequency stays the same. What changes?",
                Options = new[] { "More electrons leave each second, with the same maximum kinetic energy", "The same number leave each second, with a larger maximum kinetic energy", "More electrons leave each second, with a larger maximum kinetic energy" }, Right = 0,
                Why = "Twice as many photons free twice as many electrons. Each photon still has the energy hf, so the maximum kinetic energy and the stopping voltage stay the same.",
                Slips = { new Slip { Option = 1, Code = "intensity-is-energy", Help = "Does a brighter light change the energy of one photon?" }, new Slip { Option = 2, Code = "intensity-changes-both", Help = "Find a stopping voltage, then make the light brighter. Does the ammeter leave zero?" } }
            });
            gradient = new Question
            {
                Concept = "Planck's constant", Marks = 3, Unit = "× 10⁻³⁴ J·s", Within = 0.08,
                Answer = () => Line.m * 10,
                Slips =
                {
                    new Slip { Code = "powers-of-ten", Value = () => Line.m, Help = "The gradient of your graph is in 10⁻¹⁹ J divided by 10¹⁴ Hz. That is 10⁻³³, not 10⁻³⁴." },
                    new Slip { Code = "gradient-upside-down", Value = () => 1 / Line.m, Help = "Gradient is the change in energy divided by the change in frequency." }
                },
                Working = () => new[] { "E<sub>k(max)</sub> = hf − W<sub>0</sub>, so the gradient is h", $"gradient = {Num(Line.m, 3)} × 10⁻¹⁹ J ÷ 10¹⁴ Hz", $"h = {Num(Line.m * 10)} × 10⁻³⁴ J·s (accepted value 6,63 × 10⁻³⁴ J·s)" }
            };
            threshold = new Question
            {
                Concept = "Threshold frequency", Marks = 2, Unit = "× 10¹⁴ Hz", Within = 0.05,
                Answer = () => Line.f0,
                Slips = { new Slip { Code = "y-intercept", Value = () => Line.m * Line.f0, Help = "That is where the line cuts the energy axis. Use the point where the kinetic energy is zero." } },
                Working = () => new[] { "At the threshold frequency E<sub>k(max)</sub> = 0", $"The line cuts the frequency axis at {Num(Line.f0)} × 10¹⁴ Hz" }
            };
            work = new Question
            {
                Concept = "Work function", Marks = 2, Unit = "× 10⁻¹⁹ J", Within = 0.05,
                Answer = () => H * Line.f0,
                Slips = { new Slip { Code = "powers-of-ten", Value = () => H * Line.f0 * 10, Help = "Check the powers of ten: 10⁻³⁴ × 10¹⁴ = 10⁻²⁰." } },
                Working = () => new[] { "W<sub>0</sub> = hf<sub>0</sub>", $"= (6,63 × 10⁻³⁴)({Num(Line.f0)} × 10¹⁴)", $"= {Num(H * Line.f0)} × 10⁻¹⁹ J (accepted value {Num(Metals[main].work)} × 10⁻¹⁹ J)" }
            };
            Questions.AddRange(new[] { gradient, threshold, work });
            double f = new[] { 8.5, 9, 9.5, 10.5 }[Random.Next(4)], w = new[] { 3.3, 3.7, 4.1, 4.4 }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "Maximum kinetic energy", Marks = 3, Unit = "× 10⁻¹⁹ J", Within = 0.02,
                Ask = $"Another metal has a work function of {Num(w)} × 10⁻¹⁹ J. Light of frequency {Num(f)} × 10¹⁴ Hz shines on it. Calculate the maximum kinetic energy of the electrons. Use h = 6,63 × 10⁻³⁴ J·s.",
                Answer = () => H * f - w,
                Slips =
                {
                    new Slip { Code = "forgot-work-function", Value = () => H * f, Help = "That is the energy of the photon. Part of it is needed to free the electron." },
                    new Slip { Code = "added-work-function", Value = () => H * f + w, Help = "Can the electron leave with more energy than the photon brought?" }
                },
                Working = () => new[] { "hf = W<sub>0</sub> + E<sub>k(max)</sub>", $"(6,63 × 10⁻³⁴)({Num(f)} × 10¹⁴) = {Num(w)} × 10⁻¹⁹ + E<sub>k(max)</sub>", $"E<sub>k(max)</sub> = {Num(H * f - w)} × 10⁻¹⁹ J" }
            });
            NameMetal();
        }

        /// <summary>Asks about the metal with the most readings. It is fixed once the learner starts to answer.</summary>
        void NameMetal()
        {
            string m = Metals[main].name.ToLowerInvariant();
            gradient.Ask = $"Use the gradient of your graph for {m} to calculate Planck's constant.";
            threshold.Ask = $"Read the threshold frequency of {m} from your graph.";
            work.Ask = $"Use this threshold frequency and h = 6,63 × 10⁻³⁴ J·s to calculate the work function of {m}.";
        }
    }
}
