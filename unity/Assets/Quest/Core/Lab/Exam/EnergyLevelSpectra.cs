using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>An imaginary atom with four energy levels, its bright lines and its dark lines. Energies in 10⁻¹⁹ J.</summary>
    public class EnergyLevelSpectra : ExamProblem
    {
        const double H = 6.63, Rung = 0.37;                     // × 10⁻³⁴ J·s, height on the screen for each 10⁻¹⁹ J
        static readonly V3 Strip = new V3(0.35, 4.45, 1.44);    // the lower edge of the spectrum, in the middle
        const double High = 0.8, Floor = 2.1, Left = -0.75, Wide = 3.1;
        static readonly (int from, int to)[] Jumps = { (4, 1), (3, 1), (2, 1), (4, 2), (3, 2), (4, 3) };
        readonly double[] level = new double[5];                // level[1] to level[4]
        double odd, threshold;                                  // the photon of question 1.6, and a frequency in 10¹⁴ Hz

        double Gap(int a, int b) => level[a] - level[b];
        static double Nm(double e) => VisibleLight.H * VisibleLight.C / (e * 1e-19) * 1e9;
        double Frequency => Gap(3, 1) / H * 10;                 // × 10¹⁴ Hz
        double Kinetic => Gap(4, 1) - H * threshold / 10;

        Prop tube, lamp, cell, rainbow; Shape beam, arrow; Sign source, hidden, note;
        readonly List<Shape> lines = new List<Shape>();
        LabChoice gas, jump; Question longest, dark;
        double clock; string drawn = "";
        bool Hot => gas.Index == 0;

        public override string Id => "exam-energy-levels-spectra";
        public override string Title => "Energy levels and lines of light";
        public override string Topic => "Optical phenomena";
        public override string Subject => "Physics";
        public override string Aim => "Electrons move between the energy levels of an atom. Use the levels to explain a spectrum and to calculate the frequency of the light.";
        public override string[] Problem => new[]
        {
            "The scene shows the four lowest energy levels of the atoms of a gas. The energies are measured from a chosen zero.",
            $"E<sub>1</sub> = {F(level[1])} × 10⁻¹⁹ J, E<sub>2</sub> = {F(level[2])} × 10⁻¹⁹ J, E<sub>3</sub> = {F(level[3])} × 10⁻¹⁹ J, E<sub>4</sub> = {F(level[4])} × 10⁻¹⁹ J.",
            "When the gas is hot, its electrons fall from higher levels to lower levels, and three coloured lines are seen on a dark background.",
            "The same gas can also be cool. Then nearly all its electrons are in level E<sub>1</sub>, and white light is sent through it."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 10.2", "NSC November 2024 P1, question 10.3", "NSC November 2023 P1, question 10.2", "NSC May/June 2022 P1, question 10.2" };
        public override string Model => "This gas is not a real element. The gaps between the levels are drawn to scale, but the picture shows only one electron and four levels. A real gas has very many atoms, and many more levels.";
        public override string[] DataSheet => new[] { "E = hf = hc / λ", "E = W<sub>0</sub> + E<sub>k(max)</sub> and W<sub>0</sub> = hf<sub>0</sub>", "h = 6,63 × 10⁻³⁴ J·s", "c = 3,0 × 10⁸ m·s⁻¹" };

        static string F(double v) => WavesShapes.Fix(v, 1);
        static double X(double nm) => Strip.X + (nm - 600) / 500 * 7.5;
        double Y(int n) => Floor + Gap(n, 1) * Rung;
        Sign Print(string text, double x, double y, double size) { var s = new Sign { Id = "t" + (Scene.Signs.Count + 1), Text = text, At = new V3(x, y, Strip.Z - 0.05), Size = size, Colour = "E2E8F0" }; Scene.Signs.Add(s); return s; }

        protected override void Build()
        {
            level[1] = 1.5 + 0.1 * Random.Next(0, 9);
            double a, b, c;
            do { a = 2.9 + 0.1 * Random.Next(0, 3); b = 3.7 + 0.1 * Random.Next(0, 4); c = 4.6 + 0.1 * Random.Next(0, 4); } while (Math.Abs(c - b - (b - a)) < 0.19);
            level[2] = Math.Round(level[1] + a, 1); level[3] = Math.Round(level[1] + b, 1); level[4] = Math.Round(level[1] + c, 1);
            odd = 3.4; threshold = 5.2 + 0.1 * Random.Next(0, 5);

            Scene.Look(0.1, 2.95, 0, 13.0, 0, 6);
            Scene.Add("BigScreen", Strip.X, 0, 1.6);
            rainbow = Scene.Add("Rainbow", Strip.X, Strip.Y, Strip.Z); foreach (var p in new[] { "White", "Black", "Invisible" }) rainbow[p].Scale = new V3(1, High, 1);
            tube = Scene.Add("DischargeTube", -3.3, 0, -0.9); tube.Tap = "gas"; tube["Gas"].Colour = "F9A8D4"; tube["Cover"].Visible = false;
            lamp = Scene.Add("WhiteLamp", -3.75, 0, -0.9); lamp.Tap = "gas"; lamp["Lens"].Glow = 1;
            cell = Scene.Add("GasCell", -2.35, 0, -0.9); cell.Tap = "gas";
            source = Scene.Label("", -3.3, 2.85, -0.9, 0.2);
            beam = Scene.Shape("FFFFFF", 0.5, true); arrow = Scene.Shape("FFFFFF", 1, true);
            for (int nm = 400; nm <= 700; nm += 100) Print(nm + " nm", X(nm), Strip.Y - 0.16, 0.19);
            for (int n = 1; n <= 4; n++)
            {
                var rung = Scene.Shape("E2E8F0", 1, true).Panel(Wide, 0.035); rung.At = new V3(Left + Wide / 2, Y(n), Strip.Z - 0.05);
                Print("E" + "₁₂₃₄"[n - 1], Left - 0.3, Y(n), 0.25); Print(F(level[n]) + " × 10⁻¹⁹ J", Left + Wide + 0.72, Y(n), 0.19);
            }
            for (int n = 2; n <= 4; n++) { var line = Scene.Shape("FFFFFF", 1, true).Panel(0.055, High); line.At = new V3(X(Nm(Gap(n, 1))), Strip.Y + High / 2, Strip.Z - 0.03); lines.Add(line); }
            hidden = Print("", X(552), Strip.Y + High / 2, 0.21); note = Print("", -2.35, 3.85, 0.21);
            Ask();
            gas = Choice("gas", "The gas", new[] { "Hot gas", "Cool gas in white light" }, () => { clock = 0; Message = Hot ? "Electrons fall to lower levels. Each fall gives out one photon." : "White light goes through the cool gas. Some photons lift an electron to a higher level."; });
            jump = Choice("jump", "The electron falls from", Jumps.Select(j => $"E{"₁₂₃₄"[j.from - 1]} to E{"₁₂₃₄"[j.to - 1]}").ToArray(), () => { clock = 0; Message = "Look at the length of the arrow. It is the energy that the electron loses."; });
            jump.Index = 1; jump.Visible = () => Hot;
            Read("Photon", () => { double nm = Nm(Gap(Drawn.from, Drawn.to)); return VisibleLight.Seen(nm) ? VisibleLight.Name(nm) : nm > 700 ? "infrared (invisible)" : "ultraviolet (invisible)"; });
            ReadAfter(longest, "Wavelength", () => Num(Nm(Gap(Drawn.from, Drawn.to)), 0) + " nm");
            Message = "The gas is hot. An electron falls from one level to a lower one, and a photon goes to the screen.";
        }

        /// <summary>The change of level that is drawn now. In the cool gas the three possible ones take turns.</summary>
        (int from, int to) Drawn => Hot ? Jumps[jump.Index] : Jumps[2 - (int)(clock / 2.4) % 3];

        protected override void Pose(double dt)
        {
            clock += dt; double t = clock % 2.4 / 2.4;
            var (from, to) = Drawn; double nm = Nm(Gap(from, to)); bool seen = VisibleLight.Seen(nm); string colour = seen ? VisibleLight.Colour(nm) : "CBD5E1";
            string now = gas.Index + "/" + from + to + dark.Closed; if (now != drawn) { drawn = now; Redraw(from, to, colour); }
            tube["Gas"].Glow = 0.85 + 0.1 * Math.Sin(clock * 23);

            // Hot: the electron waits, falls, and the photon leaves for its place on the screen. Cool: a photon comes and the electron rises.
            double x = Left + 0.6 + jump.Index % 6 * 0.38; if (!Hot) x = Left + 0.6 + (from - 2) * 0.8;
            double z = Strip.Z - 0.12, top = Y(from) + 0.09, foot = Y(to) + 0.09, step = Math.Max(0, Math.Min(1, (t - 0.3) / 0.12));
            Scene.Dots.Clear();
            Scene.Dots.Add(new Dot { At = new V3(x, Hot ? top + (foot - top) * step : foot + (top - foot) * step, z), Size = 0.13, Alpha = 1, Colour = "60A5FA", Bright = true });
            var middle = new V3(x + 0.2, (top + foot) / 2, z);
            var end = seen ? new V3(X(nm), Strip.Y + High / 2, z) : new V3(Left + Wide + 0.5, 4.1, z);
            double way = Hot ? (t - 0.42) / 0.5 : t / 0.3;
            if (way > 0 && way < 1) Scene.Dots.Add(new Dot { At = Hot ? V3.Lerp(middle, end, way) : V3.Lerp(new V3(-1.9, middle.Y, z), new V3(x, foot, z), way), Size = 0.12, Alpha = 1, Colour = colour, Bright = true });
        }

        void Redraw(int from, int to, string colour)
        {
            tube.Visible = Hot; lamp.Visible = cell.Visible = beam.Visible = !Hot;
            source.Text = Hot ? "Hot gas" : "Cool gas"; source.At = new V3(Hot ? -3.3 : -2.35, Hot ? 2.85 : 2.1, -0.9);
            var l = lamp.Anchor("Lens"); beam.Tube(new[] { l, new V3(-1.2, l.Y, l.Z) }, 0.06);
            bool known = Hot || dark.Closed;
            rainbow["White"].Visible = !Hot && known; rainbow["Black"].Visible = Hot || !known; hidden.Text = known ? "" : "What is seen here? Answer question 1.5 first.";
            note.Text = Hot ? "Photon\ngiven out" : "Photon\ntaken in";
            for (int i = 0; i < 3; i++) { lines[i].Visible = known; lines[i].Colour = Hot ? VisibleLight.Colour(Nm(Gap(i + 2, 1))) : "05070B"; }
            double x = Left + 0.6 + (Hot ? jump.Index * 0.38 : (from - 2) * 0.8), z = Strip.Z - 0.08;
            V3 a = new V3(x, Y(from) - 0.03, z), b = new V3(x, Y(to) + 0.03, z); arrow.Colour = colour; if (Hot) arrow.Arrow(a, b, 0.03); else arrow.Arrow(b, a, 0.03);
        }

        Action With(int which, int fall, string say) => () => { gas.Set(which); jump.Set(fall); clock = 0; Message = say; };

        void Ask()
        {
            string e3 = F(level[3]), e1 = F(level[1]); double g43 = Gap(4, 3), g32 = Gap(3, 2);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Type of spectrum of a hot gas", Marks = 1, Ask = "Name the type of spectrum that the hot gas gives.",
                Options = new[] { "Line emission spectrum", "Line absorption spectrum", "Continuous spectrum" },
                Why = "The gas gives out (emits) light at a few wavelengths only, so there are bright lines on a dark background.",
                Slips = { new Slip { Option = 1, Code = "absorption-for-emission", Help = "An absorption spectrum has dark lines on a coloured background." }, new Slip { Option = 2, Code = "continuous-for-lines", Help = "A continuous spectrum has all the colours, without gaps." } },
                Show = With(0, 1, "Look at the background of the spectrum, and at the lines.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "How a bright line is formed", Marks = 2, Ask = "Explain how one of the coloured lines is formed.",
                Options = new[]
                {
                    "An electron falls to a lower energy level and gives out a photon with energy equal to the difference between the levels", "An electron moves to a higher energy level and gives out a photon with energy equal to the difference between the levels",
                    "An electron leaves the atom and becomes a photon", "An electron falls to a lower energy level and gives out a photon with energy equal to that of the lower level"
                },
                Why = "The levels have fixed energies, so only certain photon energies are possible. Each photon energy gives one wavelength.",
                Slips =
                {
                    new Slip { Option = 1, Code = "rises-and-emits", Help = "An electron needs energy to move to a higher level. When does it lose energy?" }, new Slip { Option = 2, Code = "electron-becomes-photon", Help = "The electron stays in the atom. Follow the blue dot." },
                    new Slip { Option = 3, Code = "level-for-difference", Help = "The electron had some energy before and has some energy after. How much did it lose?" }
                },
                Show = With(0, 1, "The blue dot is the electron. Watch it, and then follow the photon to the screen.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Frequency from two energy levels", Marks = 4, Unit = "× 10¹⁴ Hz", Within = 0.012, Ask = "Calculate the frequency of the light that is given out when an electron falls from E<sub>3</sub> to E<sub>1</sub>.",
                Answer = () => Frequency,
                Slips =
                {
                    new Slip { Code = "level-for-difference", Value = () => level[3] / H * 10, Help = "You used the energy of one level. The photon takes away the difference between the two levels." },
                    new Slip { Code = "wrong-levels", Value = () => Gap(3, 2) / H * 10, Help = "That is for a fall from E<sub>3</sub> to E<sub>2</sub>." }, new Slip { Code = "added-levels", Value = () => (level[3] + level[1]) / H * 10, Help = "Subtract the energies. The electron doesn't lose all its energy." }
                },
                Working = () => new[] { "ΔE = E<sub>3</sub> − E<sub>1</sub> = hf", $"({e3} − {e1}) × 10⁻¹⁹ = (6,63 × 10⁻³⁴)f", $"{F(Gap(3, 1))} × 10⁻¹⁹ = (6,63 × 10⁻³⁴)f", $"f = {Num(Frequency)} × 10¹⁴ Hz" },
                Show = With(0, 1, "The electron falls from E₃ to E₁. The length of the arrow is the energy of the photon.")
            });
            Questions.Add(longest = new Question
            {
                Number = "1.4", Concept = "Longest wavelength", Marks = 2, KeepOrder = true, Ask = "Between which two levels must an electron fall to give out the photon with the longest wavelength?",
                Options = new[] { "E<sub>4</sub> to E<sub>1</sub>", "E<sub>3</sub> to E<sub>2</sub>", "E<sub>4</sub> to E<sub>3</sub>", "E<sub>2</sub> to E<sub>1</sub>" }, Right = g43 < g32 ? 2 : 1,
                Why = $"The smallest energy difference gives the longest wavelength, because E = hc / λ. Here it is {F(Math.Min(g43, g32))} × 10⁻¹⁹ J.",
                Slips =
                {
                    new Slip { Option = 0, Code = "large-energy-long-wavelength", Help = "That is the largest difference in energy. Use E = hc / λ: is its wavelength long or short?" },
                    new Slip { Option = g43 < g32 ? 1 : 2, Code = "gap-not-calculated", Help = "This gap is small, but there is a smaller one. Subtract the energies." }, new Slip { Option = 3, Code = "lowest-levels", Help = "These are the lowest levels, but is the difference between them small?" }
                },
                Show = With(0, 2, "Choose other falls on the Scene tab and compare the lengths of the arrows. Then calculate the differences."),
                Prove = With(0, g43 < g32 ? 5 : 4, "This is the shortest arrow. Compare the wavelength in the scene with those of the other falls.")
            });
            Questions.Add(dark = new Question
            {
                Number = "1.5", Concept = "Spectrum of white light through a cool gas", Marks = 2, Ask = "White light goes through the cool gas. Describe the spectrum of the light that comes out.",
                Options = new[]
                {
                    "All the colours with dark lines, at the same wavelengths as the bright lines of the hot gas", "A dark background with bright lines, at the same wavelengths as for the hot gas",
                    "All the colours with dark lines, at other wavelengths than the bright lines of the hot gas", "All the colours without any lines"
                },
                Why = "The atoms take in the photons whose energy is equal to a difference between levels. This is a line absorption spectrum.",
                Slips =
                {
                    new Slip { Option = 1, Code = "emission-for-absorption", Help = "White light contains all the colours. Does the gas take away all of them?" }, new Slip { Option = 2, Code = "other-wavelengths", Help = "It is the same gas with the same levels. What do you know about the differences between them?" },
                    new Slip { Option = 3, Code = "no-absorption", Help = "Some photons lift electrons to higher levels. What happens to those photons?" }
                },
                Show = With(1, 1, "Watch which photons the atom takes in. They are missing from the light that goes on to the screen."),
                Prove = With(1, 1, "The screen now shows the spectrum. Change to the hot gas to compare the places of the lines.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Which photons can be absorbed", Marks = 2, Ask = $"A photon with an energy of {F(odd)} × 10⁻¹⁹ J strikes an atom of the cool gas. The electron of the atom is in level E<sub>1</sub>. Can the atom absorb this photon?",
                Options = new[]
                {
                    "No, because the energy is not equal to a difference between E<sub>1</sub> and another level", $"Yes, because the energy is more than the difference between E<sub>1</sub> and E<sub>2</sub>",
                    $"Yes, because the energy is more than E<sub>1</sub>", "No, because a cool gas doesn't absorb any photons"
                },
                Why = $"From E<sub>1</sub> the electron needs exactly {F(Gap(2, 1))}, {F(Gap(3, 1))} or {F(Gap(4, 1))} (all × 10⁻¹⁹ J). A photon can't give only a part of its energy.",
                Slips =
                {
                    new Slip { Option = 1, Code = "more-is-enough", Help = "Then some energy is left over. Is there a level for an electron with that energy?" }, new Slip { Option = 2, Code = "level-for-difference", Help = "Compare the photon with the differences between the levels." },
                    new Slip { Option = 3, Code = "cool-gas-no-absorption", Help = "Choose the cool gas in the scene. Some photons are absorbed." }
                },
                Show = With(1, 1, "Look at the three changes that are possible from E₁. Calculate the energy that each one needs.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Light from the gas on a metal", Marks = 4, Unit = "× 10⁻¹⁹ J", Within = 0.03, Ask = $"The light that is given out when electrons fall from E<sub>4</sub> to E<sub>1</sub> shines on a metal with a threshold frequency of {F(threshold)} × 10¹⁴ Hz. Calculate the maximum kinetic energy of the ejected electrons.",
                Answer = () => Kinetic,
                Slips =
                {
                    new Slip { Code = "level-for-difference", Value = () => level[4] - H * threshold / 10, Help = "The energy of the photon is the difference between E<sub>4</sub> and E<sub>1</sub>." },
                    new Slip { Code = "photon-energy-only", Value = () => Gap(4, 1), Help = "That is the energy of the photon. Some of it is used to free the electron." }, new Slip { Code = "work-function-only", Value = () => H * threshold / 10, Help = "That is the work function. One more step is needed." }
                },
                Working = () => new[] { $"E = E<sub>4</sub> − E<sub>1</sub> = {F(Gap(4, 1))} × 10⁻¹⁹ J", "E = hf<sub>0</sub> + E<sub>k(max)</sub>", $"{F(Gap(4, 1))} × 10⁻¹⁹ = (6,63 × 10⁻³⁴)({F(threshold)} × 10¹⁴) + E<sub>k(max)</sub>", $"E<sub>k(max)</sub> = {Num(Kinetic)} × 10⁻¹⁹ J" },
                Show = With(0, 0, "The electron falls from E₄ to E₁. This photon goes on to the metal.")
            });
        }
    }
}
