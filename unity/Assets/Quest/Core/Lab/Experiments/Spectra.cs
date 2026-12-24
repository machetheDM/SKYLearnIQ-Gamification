using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Gas discharge tubes seen through a spectroscope with a diffraction grating, and white light through cool gas.</summary>
    public class Spectra : Experiment
    {
        class Gas
        {
            public string Name, Glow;
            public (double nm, double strength)[] Lines;            // measured wavelengths, and how bright they look from 0 to 1
        }
        static readonly Gas[] Gases =
        {
            new Gas { Name = "Hydrogen", Glow = "F472B6", Lines = new[] { (656.3, 1.0), (486.1, 0.75), (434.0, 0.5), (410.2, 0.35) } },
            new Gas { Name = "Helium", Glow = "FFD0A8", Lines = new[] { (706.5, 0.35), (667.8, 0.7), (587.6, 1.0), (501.6, 0.7), (492.2, 0.35), (471.3, 0.3), (447.1, 0.6) } },
            new Gas { Name = "Neon", Glow = "FF5A1F", Lines = new[] { (703.2, 0.6), (692.9, 0.4), (671.7, 0.35), (650.7, 0.7), (640.2, 1.0), (633.4, 0.6), (626.6, 0.55), (614.3, 0.75), (607.4, 0.5), (594.5, 0.5), (585.2, 0.95), (540.1, 0.4) } },
            new Gas { Name = "Sodium", Glow = "FFB01A", Lines = new[] { (589.6, 1.0), (589.0, 1.0), (568.8, 0.22) } },
            new Gas { Name = "Mercury", Glow = "CFE8FF", Lines = new[] { (579.1, 0.8), (577.0, 0.8), (546.1, 1.0), (435.8, 0.9), (404.7, 0.5), (365.0, 0.8) } }
        };
        const double Lens = 600e-6;                                 // lines per nm in the grating: 600 for each mm
        static readonly V3 Mid = new V3(0.35, 3.82, 1.44);          // the lower edge of the spectrum on the screen, in the middle

        int unknown;
        double wave;
        LabChoice source, setup;
        LabSlider pointer;
        Prop tube, whiteLamp, cell, rainbow, scope;
        Shape above, tip, inBeam, high, low, jump;
        Sign hairText, uv, levelText, highText, lowText, ultraviolet, sourceText;
        readonly List<Shape> lines = new List<Shape>(), rays = new List<Shape>();
        string drawn = "", drawnJump = "";

        public override string Id => "spectra";
        public override string Title => "Emission and absorption spectra";
        public override string Topic => "Photoelectric effect and spectra";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Measure the lines in the light of different gases, link each line to a change of energy level, and identify an unknown gas.";
        public override string[] Method => new[]
        {
            "Choose a gas in the discharge tube. Look at its lines on the screen.",
            "Move the pointer onto a line. Read the wavelength and record it.",
            "Measure at least three lines of the unknown gas. Compare them with the known gases.",
            "Send white light through a cool gas and look at the dark lines."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The gas, and the way the light is made"), ("Dependent", "Wavelengths of the lines"),
            ("Controlled", "Diffraction grating, slit and camera")
        };
        public override string[] Safety => new[] { "Discharge tubes use several thousand volts. Switch off before you touch the tube.", "Mercury tubes also give ultraviolet light, which damages eyes. Never look at the bare tube." };
        public override string Model => "The screen shows the main lines only, at their measured wavelengths. At room temperature most of these gases absorb mainly ultraviolet light. In a school laboratory only sodium vapour gives such clear dark lines in visible light; astronomers see the dark lines of hydrogen in the light of stars.";
        public override string[] DataSheet => new[] { "E = hf = hc / λ", "h = 6,63 × 10⁻³⁴ J·s", "c = 3,0 × 10⁸ m·s⁻¹", "1 nm = 10⁻⁹ m" };

        Gas Now => Gases[source.Index < Gases.Length ? source.Index : unknown];
        bool Emission => setup.Index == 0;
        static double X(double nm) => Mid.X + (nm - 600) / 500 * 7.5;

        protected override void Build()
        {
            unknown = new[] { 0, 1, 2, 4 }[Random.Next(4)];
            Scene.Look(0.2, 2.85, 0, 13.2, 0, 7);
            Scene.Add("BigScreen", Mid.X, 0, 1.6);
            rainbow = Scene.Add("Rainbow", Mid.X, Mid.Y, Mid.Z);
            foreach (var p in new[] { "White", "Black", "Invisible" }) rainbow[p].Scale = new V3(1, 1.35, 1);
            tube = Scene.Add("DischargeTube", -3.5, 0, -0.9); tube.Tap = "gas";
            whiteLamp = Scene.Add("WhiteLamp", -4.15, 0, -0.9); whiteLamp.Tap = "setup"; whiteLamp["Lens"].Glow = 1;
            cell = Scene.Add("GasCell", -2.75, 0, -0.9); cell.Tap = "gas";
            scope = Scene.Add("Spectroscope", 0.15, 0, -0.9);
            Scene.Cable(scope.Anchor("Plug"), new V3(3.6, 0.05, 1.2), "1F2937", 0.1);
            for (int nm = 400; nm <= 800; nm += 100) Print(nm.ToString(), X(nm), Mid.Y - 0.18, 0.22);
            Print("Wavelength (nm)", X(600), Mid.Y - 0.44, 0.2);
            Print("Infrared (invisible)", X(792), Mid.Y + 1.5, 0.2); uv = Print("UV", X(365), Mid.Y + 1.5, 0.2);
            ultraviolet = Print("Ultraviolet (invisible): only the camera sees it", X(458), Mid.Y + 1.5, 0.2);
            sourceText = Scene.Label("", -3.5, 2.85, -0.9, 0.2);

            for (int i = 0; i < 12; i++) lines.Add(Scene.Shape("FFFFFF", 1, true));
            for (int i = 0; i < 7; i++) rays.Add(Scene.Shape("FFFFFF", 0.8, true));
            inBeam = Scene.Shape("FFFFFF", 0.5, true);
            tip = Scene.Shape("FFFFFF", 1, true).Set(new[] { new V3(0, 0, 0), new V3(0.09, -0.16, 0), new V3(-0.09, -0.16, 0) }, new[] { 0, 1, 2 });
            above = Scene.Shape("FFFFFF", 1, true).Set(new[] { new V3(0, 0, 0), new V3(-0.09, 0.14, 0), new V3(0.09, 0.14, 0) }, new[] { 0, 1, 2 });
            hairText = Print("", -1.9, 2.95, 0.34); hairText.Colour = "FDE68A";
            high = Scene.Shape("E2E8F0", 1, true).Panel(1.5, 0.04); low = Scene.Shape("E2E8F0", 1, true).Panel(1.5, 0.04); jump = Scene.Shape("FFFFFF", 1, true);
            highText = Print("", 0, 0, 0.24); lowText = Print("", 0, 0, 0.24); levelText = Print("", 1.25, 2.62, 0.24);

            source = Choice("gas", "Gas", Gases.Select(g => g.Name).Concat(new[] { "Unknown" }).ToArray(), Say);
            setup = Choice("setup", "Light", new[] { "Glowing gas", "White light through cool gas" }, Say);
            pointer = Slider("pointer", "Pointer", 380, 750, 1, 540, "nm");
            Read("Pointer", () => Num(pointer.Value, 0) + " nm, " + VisibleLight.Name(pointer.Value));
            Table.Columns = new[] { new Column("Gas"), new Column("Spectrum"), new Column("Colour"), new Column("Wavelength", "nm", 0) };
            Table.Needed = 4; Table.MaxRows = 16;
            Say();
            Message = "Hydrogen glows in the tube. The grating spreads its light into separate lines. Move the pointer onto a line.";
            Ask(); WavesLab.Mix(Questions.Skip(1), Seed);  // the first question lists the gases in the order of the buttons
        }

        /// <summary>Text on the big screen.</summary>
        Sign Print(string text, double x, double y, double size) { var s = new Sign { Id = "t" + (Scene.Signs.Count + 1), Text = text, At = new V3(x, y, Mid.Z - 0.05), Size = size, Colour = "E2E8F0" }; Scene.Signs.Add(s); return s; }

        void Say()
        {
            string g = source.Picked == "Unknown" ? "the unknown gas" : source.Picked.ToLowerInvariant();
            Message = Emission ? $"The atoms of {g} are excited. They give out light at a few wavelengths only." : $"White light goes through cool {(source.Picked == "Unknown" ? "unknown gas" : g)}. Find the dark lines, and compare them with the lines of the glowing gas.";
        }

        (double nm, double strength)? Under
        {
            get
            {
                var near = Now.Lines.Where(l => VisibleLight.Seen(l.nm) && Math.Abs(l.nm - pointer.Value) <= 2.5).OrderBy(l => Math.Abs(l.nm - pointer.Value)).ToList();
                return near.Count == 0 ? ((double, double)?)null : near[0];
            }
        }

        protected override void Tick(double dt)
        {
            wave += dt;
            string now = source.Index + "/" + setup.Index;
            if (now != drawn) { drawn = now; Redraw(); }
            tube["Gas"].Glow = 0.85 + 0.1 * Math.Sin(wave * 23);

            double x = X(pointer.Value);
            above.At = new V3(x, Mid.Y + 1.26, Mid.Z - 0.06); tip.At = new V3(x, Mid.Y + 0.04, Mid.Z - 0.06);
            hairText.Text = Num(pointer.Value, 0) + " nm\n" + VisibleLight.Name(pointer.Value);
            var under = Under;
            string want = now + "/" + (under == null ? "" : under.Value.nm.ToString());
            if (want != drawnJump) { drawnJump = want; Levels(under); }
        }

        void Redraw()
        {
            bool hidden = source.Picked == "Unknown";
            tube.Visible = Emission; whiteLamp.Visible = cell.Visible = !Emission;
            tube["Cover"].Visible = hidden; tube["Gas"].Colour = Now.Glow;
            rainbow["White"].Visible = !Emission; rainbow["Black"].Visible = Emission;
            sourceText.Text = Emission ? (hidden ? "Unknown gas" : source.Picked) : (hidden ? "Cool unknown gas" : "Cool " + source.Picked.ToLowerInvariant());
            sourceText.At = new V3(Emission ? -3.5 : -2.75, Emission ? 2.85 : 2.05, -0.9);
            ultraviolet.Visible = Emission && Now.Name == "Mercury"; uv.Visible = !ultraviolet.Visible;

            for (int i = 0; i < lines.Count; i++)
            {
                var s = lines[i]; s.Visible = i < Now.Lines.Length && (Emission || VisibleLight.Seen(Now.Lines[i].nm)); if (!s.Visible) continue;
                var (nm, strength) = Now.Lines[i];
                s.Panel(Emission ? 0.03 + 0.03 * strength : 0.045, 1.35);
                s.At = new V3(X(nm), Mid.Y + 0.675, Mid.Z - 0.03);
                // Weak lines are dimmer. Dark lines in white light take out most of that colour.
                s.Colour = !VisibleLight.Seen(nm) ? "D1D5DB" : Emission ? Mix("05070B", VisibleLight.Colour(nm), 0.42 + 0.58 * strength) : Mix(VisibleLight.Colour(nm), "05070B", 0.55 + 0.45 * strength);
            }

            // Light into the slit, then spread by the grating to the camera at the true angles for 600 lines per mm.
            V3 slit = scope.Anchor("Slit"), grating = scope.Anchor("Grating"), begin = Emission ? tube.Anchor("Slit") : whiteLamp.Anchor("Lens");
            inBeam.Tube(new[] { new V3(begin.X, slit.Y, slit.Z), slit }, 0.05); inBeam.Colour = Emission && hidden ? "E5E7EB" : Emission ? Now.Glow : "FFFFFF"; inBeam.Alpha = 0.55;
            var spread = Emission ? Now.Lines.Where(l => VisibleLight.Seen(l.nm)).OrderByDescending(l => l.strength).Take(rays.Count).Select(l => l.nm).ToList() : new List<double> { 660, 610, 583, 545, 500, 465, 425 };
            for (int i = 0; i < rays.Count; i++)
            {
                rays[i].Visible = i < spread.Count; if (!rays[i].Visible) continue;
                double sin = spread[i] * Lens, cos = Math.Sqrt(1 - sin * sin);
                rays[i].Tube(new[] { grating, grating + new V3(cos, 0, -sin) * 1.22 }, 0.014, 6); rays[i].Colour = VisibleLight.Colour(spread[i]);
            }
        }

        /// <summary>The two energy levels behind the line under the pointer. The gap is drawn in proportion to the photon's energy.</summary>
        void Levels((double nm, double strength)? line)
        {
            high.Visible = low.Visible = jump.Visible = line != null;
            highText.Text = lowText.Text = "";
            if (line == null) { levelText.Text = "Move the pointer\nonto a line"; levelText.At = new V3(2.6, 2.7, Mid.Z - 0.05); return; }
            double gap = VisibleLight.Energy(line.Value.nm) * 0.25, y0 = 1.98, x = 3.35;
            low.At = new V3(x, y0, Mid.Z - 0.05); high.At = new V3(x, y0 + gap, Mid.Z - 0.05);
            jump.Colour = VisibleLight.Colour(line.Value.nm);
            var top = new V3(x + 0.35, y0 + gap - 0.03, Mid.Z - 0.08); var foot = new V3(x + 0.35, y0 + 0.03, Mid.Z - 0.08);
            if (Emission) jump.Arrow(top, foot, 0.035); else jump.Arrow(foot, top, 0.035);
            bool hydrogen = source.Picked == "Hydrogen"; int n = line.Value.nm > 600 ? 3 : line.Value.nm > 480 ? 4 : line.Value.nm > 420 ? 5 : 6;
            highText.Text = hydrogen ? "n = " + n : "E₂"; lowText.Text = hydrogen ? "n = 2" : "E₁";
            highText.At = new V3(x - 0.45, y0 + gap + 0.17, Mid.Z - 0.05); lowText.At = new V3(x - 0.45, y0 + 0.17, Mid.Z - 0.05);
            levelText.Text = Emission ? "Electron falls.\nPhoton given out." : "Electron rises.\nPhoton taken in."; levelText.At = new V3(1.3, 2.7, Mid.Z - 0.05);
        }

        protected override Cell[] Measure()
        {
            var line = Under;
            if (line == null) { Message = "The pointer is not on a line. Move it with the + and − buttons."; return null; }
            string kind = Emission ? "Emission" : "Absorption", name = source.Picked;
            if (Table.Rows.Any(r => r[0].Text == name && r[1].Text == kind && Math.Abs(r[3].Number - line.Value.nm) <= 3)) { Message = "You already have this line. Measure another one."; return null; }
            Message = Emission ? "Recorded. Measure another line, or choose another gas." : "Recorded. Compare it with a line of the same gas when it glows.";
            return new Cell[] { name, kind, VisibleLight.Name(line.Value.nm), pointer.Value };
        }

        void Ask()
        {
            var asked = new[] { 656.0, 486.0, 434.0 }[Random.Next(3)]; double energy = VisibleLight.Energy(asked);
            string[] reasons = { "Its light is pink and it gives only four main lines.", "Its brightest line is yellow, near 588 nm, with red, green and blue lines on both sides.", "It has many red and orange lines close together.", "", "It has a pair of yellow lines, a strong green line and a violet line." };
            Questions.Add(new Question
            {
                Concept = "Identify the gas", Marks = 3, Ask = "Which gas is in the unknown tube?", Options = Gases.Select(g => g.Name).ToArray(), Right = unknown,
                Why = "Every element has its own pattern of lines, like a fingerprint. " + reasons[unknown],
                Slips = Enumerable.Range(0, Gases.Length).Where(i => i != unknown).Select(i => new Slip { Option = i, Code = "wrong-gas", Help = "Compare the wavelengths, not only the colour of the tube. All the bright lines must match." }).ToList()
            });
            Questions.Add(new Question
            {
                Concept = "Why there are lines", Marks = 2, Ask = "Why does a glowing gas give separate lines and not a full rainbow?",
                Options = new[] { "Its atoms have only certain energy levels, so only certain photon energies are possible", "The diffraction grating blocks the other colours", "The gas is not hot enough to make all the colours" }, Right = 0,
                Why = "Each line comes from electrons that fall from one energy level to a lower one. The energy of the photon is exactly the difference between the levels.",
                Slips = { new Slip { Option = 1, Code = "grating-filters", Help = "White light went through the same grating. What did the screen show?" }, new Slip { Option = 2, Code = "temperature", Help = "Think about what an electron in an atom does when it loses energy." } }
            });
            Questions.Add(new Question
            {
                Concept = "Energy of a photon", Marks = 4, Unit = "× 10⁻¹⁹ J", Within = 0.02,
                Ask = $"Hydrogen has a {VisibleLight.Name(asked)} line at {Num(asked)} nm. Calculate the difference in energy between the two levels.",
                Answer = () => energy,
                Slips =
                {
                    new Slip { Code = "used-hf-with-wavelength", Value = () => 6.63 * asked / 1000, Help = "You multiplied by the wavelength. Use f = c / λ first." },
                    new Slip { Code = "powers-of-ten", Value = () => energy / 10, Help = "Check the powers of ten. 1 nm = 10⁻⁹ m." }, new Slip { Code = "powers-of-ten", Value = () => energy * 10, Help = "Check the powers of ten. 1 nm = 10⁻⁹ m." }
                },
                Working = () => new[] { "E = hc / λ", $"= (6,63 × 10⁻³⁴)(3,0 × 10⁸) ÷ ({Num(asked)} × 10⁻⁹)", $"= {Num(energy)} × 10⁻¹⁹ J" }
            });
            Questions.Add(new Question
            {
                Concept = "Wavelength and energy levels", Marks = 2, Ask = "One gas has a violet line and a red line. Which line comes from the larger change of energy level?",
                Options = new[] { "The violet line, because its frequency is higher", "The red line, because its wavelength is longer", "They are the same, because they come from the same gas" }, Right = 0,
                Why = "E = hf. Violet light has a higher frequency than red light, so its photons have more energy.",
                Slips = { new Slip { Option = 1, Code = "longer-is-more", Help = "In E = hc / λ, is the energy larger or smaller when λ is larger?" }, new Slip { Option = 2, Code = "same-gas-same-energy", Help = "Put the pointer on two lines of one gas and compare the gaps between the levels." } }
            });
            Questions.Add(new Question
            {
                Concept = "Dark lines", Marks = 2, Ask = "White light passes through a cool gas. Why do the dark lines have the same wavelengths as the bright lines of that gas?",
                Options = new[] { "The same energy levels are used: electrons take in photons to move up and give out photons to move down", "The cool gas gives out dark light", "The gas slows down light of those wavelengths" }, Right = 0,
                Why = "A photon is absorbed only if its energy equals the difference between two levels. The atoms soon give the light out again, but in all directions, so little of it reaches the camera.",
                Slips = { new Slip { Option = 1, Code = "dark-light", Help = "A dark line means that light is missing. Where did it go?" }, new Slip { Option = 2, Code = "slower-light", Help = "Look at the arrow between the energy levels when the pointer is on a dark line." } }
            });
        }
    }
}
