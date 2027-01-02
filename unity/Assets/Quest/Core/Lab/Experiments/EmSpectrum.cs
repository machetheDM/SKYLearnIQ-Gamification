using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, electromagnetic radiation. Four of the six Grade 10 Paper 1s counted in docs/physical-sciences-grade-10-plan.md ask
    /// about it, about 6 of 100 marks: the order of the spectrum, a radiation named from its wavelength or its use, and the energy of
    /// a photon from E = hf and c = fλ, with the wavelength given in nanometres. The learner moves along the spectrum and reads the
    /// wavelength, frequency and energy together; then calculates a photon's energy step by step, or names radiations from their uses.
    /// Each wrong choice is a slip the memos name, with its own help.
    /// </summary>
    public class EmSpectrum : Experiment, IGrade10
    {
        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; }
        public const double C = 3e8, H = 6.63e-34;
        public static readonly string[] Kinds = { "Explore the spectrum", "Calculate a photon's energy", "Name it from its use" };
        public static readonly string[] Regions = { "Radio waves", "Microwaves", "Infrared", "Visible light", "Ultraviolet", "X-rays", "Gamma rays" };
        /// <summary>The shortest wavelength of each region, in metres. Gamma rays go on below 10⁻¹¹ m.</summary>
        public static readonly double[] From = { 1, 1e-3, 7e-7, 4e-7, 1e-8, 1e-11, 0 };
        static readonly string[] Colours = { "B45309", "D97706", "DC2626", "16A34A", "7C3AED", "2563EB", "0F172A" };
        static readonly (string use, int region)[] Uses =
        {
            ("Radio and television broadcasts", 0), ("Cooking food and cellphone signals", 1), ("A TV remote control and night-vision cameras", 2), ("Seeing, and photosynthesis in plants", 3),
            ("Sterilising water and causing sunburn", 4), ("Photographs of broken bones", 5), ("Killing cancer cells, and the most penetrating", 6)
        };
        static readonly double[] Problems = { 250, 350, 420, 450, 500, 550, 600, 650, 700, 900, 1200 };

        public readonly List<Move> Steps = new List<Move>(); int done, tries;
        Plane plane; readonly List<(Name n, double px)> sized = new List<(Name, double)>(); Outline marker; Curve wave; Name where; LabChoice kind, pick; LabSlider slide; public double Nm;

        public override string Id => "em-spectrum";
        public override string Title => "The electromagnetic spectrum and the energy of a photon";
        public override string Topic => "Electromagnetic radiation";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Order the electromagnetic spectrum, name a radiation from its wavelength or its use, and calculate the frequency and the energy of a photon.";
        public override string[] Method => new[]
        {
            "Explore: move the wavelength along the spectrum. Read the frequency and the energy of one photon, and record a few.",
            "Calculate: take each step of the energy of a photon from its wavelength. A wrong choice gives help.",
            "Name it: choose the radiation for each use."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The wavelength of the radiation"), ("Dependent", "Its frequency and the energy of one photon"), ("Controlled", "The speed of light in a vacuum") };
        public override string[] Safety => new[] { "Ultraviolet, X-rays and gamma rays can damage cells: they carry the most energy per photon.", "Never look at the sun or a laser." };
        public override string Model => "All electromagnetic waves travel at 3 × 10⁸ m·s⁻¹ in a vacuum. The regions overlap a little in real life; the boundaries drawn are the usual ones.";
        public override string[] DataSheet => new[] { "c = fλ", "E = hf = hc/λ", "c = 3 × 10⁸ m·s⁻¹", "h = 6,63 × 10⁻³⁴ J·s", "1 nm = 10⁻⁹ m" };

        public int Done => done; public bool Solved => done == Steps.Count; public int KindNow => kind.Index;
        public double Lambda => kind.Index == 1 ? Nm * 1e-9 : Math.Pow(10, slide.Value);
        public static int Region(double lambda) { for (int i = 0; i < 6; i++) if (lambda >= From[i]) return i; return 6; }
        public static double Energy(double lambda) => H * C / lambda;
        static string Sci(double v) { double a = Math.Abs(v); return a >= 0.01 && a < 1000 ? Num(v, a >= 100 ? 0 : a >= 10 ? 1 : a >= 1 ? 2 : 3) : ElectrostaticsText.Sci(v); }
        double X(double lambda) => -Math.Log10(lambda);   // the board runs from long waves on the left to short waves on the right

        protected override void Build()
        {
            Scene.Look(0, 1.9, 0, 8.8, 0, 2);
            plane = new Plane(Scene, -3.4, 12.6, -1.2, 3.2, 0.34, 0.62, new V3(-1.56, 1.34, 0)) { Grid = false, Numbers = false, Axes = false, BoardAlpha = 0.97 };
            for (int i = 0; i < 7; i++)
            {
                double a = i == 0 ? -3.4 : X(From[i - 1]), b = i == 6 ? 12.6 : X(From[i]);
                if (i == 3) { string[] rainbow = { "DC2626", "EA580C", "EAB308", "16A34A", "2563EB", "7C3AED" }; for (int k = 0; k < 6; k++) { double s = a + (b - a) * k / 6, t = a + (b - a) * (k + 1) / 6; var p = plane.Polygon(rainbow[k], rainbow[k], (s, 0), (t, 0), (t, 0.7), (s, 0.7)); p.Alpha = 0.9; p.Pixels = 0.5; } }
                else { var p = plane.Polygon(Colours[i], Colours[i], (a, 0), (b, 0), (b, 0.7), (a, 0.7)); p.Alpha = 0.35; p.Pixels = 1; }
                string[] shortName = { "Radio", "Micro", "Infrared", "Visible", "UV", "X-rays", "Gamma" };
                var n = plane.Name(i == 3 ? "Visible" : shortName[i], i == 3 ? (a + b) / 2 : (a + b) / 2, i == 3 ? -0.45 : 0.35); n.Middle = true; n.Pixels = 13; sized.Add((n, 13));
            }
            foreach (var (l, t) in new[] { (1e3, "10³ m"), (1.0, "1 m"), (1e-3, "1 mm"), (1e-6, "1 µm"), (1e-9, "1 nm"), (1e-12, "1 pm") }) { var n = plane.Name(t, X(l), -0.9, 45, "475569"); n.Middle = true; n.Pixels = 12; sized.Add((n, 12)); plane.Line("94A3B8", (X(l), -0.1), (X(l), -0.6)).Pixels = 1; }
            var lo = plane.Name("Longer wavelength, lower frequency, less energy", 1.2, 2.95, 45, "475569"); lo.Middle = true; lo.Pixels = 12; sized.Add((lo, 12));
            var hi = plane.Name("→ more energy per photon", 9.6, 2.95, 45, "475569"); hi.Middle = true; hi.Pixels = 12; sized.Add((hi, 12));
            marker = plane.Line("0F172A", (0, -0.15), (0, 0.85)); marker.Pixels = 3;
            wave = plane.Curve("0F172A", x => 1.75 + 0.55 * Math.Sin(2 * Math.PI * x / Period())); wave.Pixels = 2.5;
            where = plane.Name("", 0, 1.0); where.Middle = true; where.Pixels = 15; sized.Add((where, 15));
            kind = Choice("kind", "Activity", Kinds, Fresh);
            slide = Slider("log", "Wavelength", -12, 3, 0.05, -6.3, "", null); slide.Format = v => Sci(Math.Pow(10, v)) + " m"; slide.Visible = () => kind.Index == 0;
            pick = Choice("pick", "Step", new[] { "-" }); pick.Visible = () => kind.Index > 0 && !Solved;
            Button("check", "Check this step", Chosen, true).Visible = () => kind.Index > 0 && !Solved;
            Button("new", "New problem", Fresh, true).Visible = () => kind.Index > 0 && Solved;
            Read("Wavelength", () => Sci(Lambda) + " m"); Read("Frequency", () => Sci(C / Lambda) + " Hz"); Read("Energy of a photon", () => Sci(Energy(Lambda)) + " J");
            Table.Columns = new[] { new Column("Radiation"), new Column("Wavelength (m)"), new Column("Energy (J)") }; Table.Needed = 3; Table.MaxRows = 12;
            Fresh(); Ask();
        }

        /// <summary>The drawn wave's wavelength on the board: long for radio waves, short for gamma rays.</summary>
        double Period() => 4.0 * Math.Pow(0.82, X(Lambda) + 3);

        void Add(string ask, string line, string right, params (string wrong, string help)[] others)
        {
            var all = new[] { (right, "") }.Concat(others).ToList();
            for (int i = all.Count - 1; i > 0; i--) { int j = Random.Next(i + 1); var t = all[i]; all[i] = all[j]; all[j] = t; }
            Steps.Add(new Move { Ask = ask, Line = line, Options = all.Select(x => x.Item1).ToArray(), Right = all.FindIndex(x => x.Item2 == ""), Help = all.Select(x => x.Item2).ToArray() });
        }

        void Fresh()
        {
            Steps.Clear(); done = 0;
            if (kind.Index == 0) { Message = "Move the wavelength along the spectrum. Watch the frequency and the energy of one photon."; return; }
            if (kind.Index == 1)
            {
                var fresh = Problems.Where(p => p != Nm && !Table.Rows.Any(r => r[1].Text == Sci(p * 1e-9))).ToArray(); if (fresh.Length == 0) fresh = Problems.Where(p => p != Nm).ToArray();
                Nm = fresh[Random.Next(fresh.Length)];
                double l = Nm * 1e-9, f = C / l, e = H * f;
                Add("1. The wavelength in metres", $"λ = {Num(Nm)} nm = {Num(Nm)} × 10⁻⁹ m = {Sci(l)} m", Sci(l) + " m", (Sci(Nm * 1e-6) + " m", "1 nm = 10⁻⁹ m, not 10⁻⁶."), (Sci(Nm * 1e-3) + " m", "1 nm = 10⁻⁹ m: a millimetre is 10⁻³ m."));
                Add("2. The frequency", $"f = c/λ = 3 × 10⁸/{Sci(l)} = {Sci(f)} Hz", Sci(f) + " Hz", (Sci(l / C) + " Hz", "c = fλ, so f = c/λ: the speed on top."), (Sci(C * l) + " Hz", "Divide the speed by the wavelength."));
                Add("3. The energy of one photon", $"E = hf = (6,63 × 10⁻³⁴)({Sci(f)}) = {Sci(e)} J", Sci(e) + " J", (Sci(H / f) + " J", "E = hf: multiply."), (Sci(H * Nm) + " J", "Use the frequency, or hc/λ with λ in metres."));
                int r = Region(l);
                Add("4. The kind of radiation", $"{Num(Nm)} nm is {Regions[r].ToLowerInvariant()}" + (r == 3 ? ": visible light runs from about 400 to 700 nm." : "."), Regions[r],
                    (Regions[r == 3 ? 4 : 3], r == 3 ? "Ultraviolet is shorter than 400 nm." : "Visible light runs from about 400 to 700 nm."), (Regions[r == 2 ? 1 : r == 4 ? 5 : 2], "Look at where the wavelength falls on the spectrum."));
                if (Steps.Any(m => m.Options.Distinct().Count() < m.Options.Length) && tries++ < 30) { Fresh(); return; }
                tries = 0; Message = $"Radiation of wavelength {Num(Nm)} nm. Calculate the energy of one photon, step by step.";
            }
            else
            {
                foreach (var (use, region) in Uses.OrderBy(_ => Random.Next()).Take(5))
                {
                    var wrong = Enumerable.Range(0, 7).Where(i => i != region).OrderBy(_ => Random.Next()).Take(2).ToArray();
                    Add($"{Steps.Count + 1}. {use}", $"{use}: {Regions[region].ToLowerInvariant()}.", Regions[region], wrong.Select(i => (Regions[i], Hint(i, region))).ToArray());
                }
                Message = "Name the radiation for each use.";
            }
            Offer();
        }

        static string Hint(int wrong, int right) => wrong < right ? $"{Regions[wrong]} have a longer wavelength and less energy than what this use needs." : $"{Regions[wrong]} carry more energy per photon than this use needs.";

        void Offer() { if (Solved || kind.Index == 0) return; var m = Steps[done]; pick.Label = m.Ask; pick.Options = m.Options; pick.Index = 0; }

        void Chosen()
        {
            if (Solved || kind.Index == 0) return; var m = Steps[done];
            if (pick.Index != m.Right) { Message = m.Help[pick.Index]; return; }
            done++; Message = m.Line + (Solved ? "  All done. " + (kind.Index == 1 ? "Record it, or press New problem." : "Press New problem for other uses.") : ""); Offer();
        }

        protected override void Tick(double dt)
        {
            // The names keep their size on the screen while the board shrinks on a phone, so they shrink with it.
            double scale = Math.Max(0.45, Math.Min(1, (plane.UnitX * 16) / plane.Pixel / 600)); foreach (var (n, px) in sized) n.Pixels = px * scale;
            double x = Math.Max(-3.3, Math.Min(12.5, X(Lambda))); marker.Points = new[] { (x, -0.15), (x, 0.85) };
            double from = Math.Max(-3.4, x - 2.6), to = Math.Min(12.6, x + 2.6); wave.From = from; wave.To = to;
            where.To(Math.Max(-1.4, Math.Min(10.6, x)), 1.05); where.Text = kind.Index == 2 ? "" : $"{Regions[Region(Lambda)]}: λ = {Sci(Lambda)} m";
            marker.Visible = wave.Visible = kind.Index != 2;
        }

        protected override Cell[] Measure()
        {
            if (kind.Index == 2) { Message = "Record from Explore or Calculate."; return null; }
            if (kind.Index == 1 && !Solved) { Message = "Finish the steps first."; return null; }
            string l = Sci(Lambda);
            if (Table.Rows.Any(r => r[1].Text == l)) { Message = "This wavelength is recorded already. Choose another."; return null; }
            return new Cell[] { Regions[Region(Lambda)], l, Sci(Energy(Lambda)) };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The order of the spectrum", Marks = 2, Ask = "Which list is in order of increasing energy of the photons?",
                Options = new[] { "Radio waves, infrared, visible light, X-rays", "X-rays, visible light, infrared, radio waves", "Infrared, radio waves, visible light, X-rays", "Visible light, infrared, radio waves, X-rays" },
                Why = "E = hc/λ: the shorter the wavelength, the more energy each photon carries. Radio waves are longest, then microwaves, infrared, visible, ultraviolet, X-rays and gamma rays.",
                Slips = { new Slip { Option = 1, Code = "reversed", Help = "That is in order of decreasing energy." } }
            });
            double nm = new[] { 400.0, 500, 600 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "The energy of a photon", Marks = 4, Unit = "J",
                Ask = $"Calculate the energy of a photon of light with a wavelength of {Num(nm)} nm.",
                Answer = () => H * C / (nm * 1e-9),
                Working = () => new[] { $"λ = {Num(nm)} × 10⁻⁹ m", $"E = hc/λ = (6,63 × 10⁻³⁴)(3 × 10⁸)/({Num(nm)} × 10⁻⁹)", $"E = {Sci(H * C / (nm * 1e-9))} J" },
                Why = "Change the nanometres into metres first. E = hf, and f = c/λ.",
                Slips = { new Slip { Value = () => H * C / nm, Code = "nanometres", Help = "Change nm into m: × 10⁻⁹." }, new Slip { Value = () => H * nm * 1e-9 / C, Code = "upside-down", Help = "E = hc/λ: the wavelength goes at the bottom." } }
            });
            Questions.Add(new Question
            {
                Concept = "What all EM waves share", Marks = 2, Ask = "Which statement is true of all electromagnetic waves?",
                Options = new[] { "They travel at 3 × 10⁸ m·s⁻¹ in a vacuum and need no medium", "They need a medium to travel through", "They are longitudinal waves", "They all have the same frequency" },
                Why = "Electromagnetic waves are transverse: electric and magnetic fields at right angles to each other and to the direction of motion. They travel through a vacuum at the speed of light.",
                Slips = { new Slip { Option = 1, Code = "medium", Help = "Light reaches us from the sun through space." }, new Slip { Option = 2, Code = "longitudinal", Help = "Sound is longitudinal. Electromagnetic waves are transverse." } }
            });
            Questions.Add(new Question
            {
                Concept = "A photon in words", Marks = 2, Ask = "What is a photon?",
                Options = new[] { "A packet (quantum) of energy of electromagnetic radiation", "A particle of matter with a mass", "The wavelength of light", "An electron that gives off light" },
                Why = "Light and other electromagnetic radiation carry energy in packets called photons. The energy of one photon is E = hf.",
                Slips = { new Slip { Option = 1, Code = "matter", Help = "A photon has no mass: it is energy." } }
            });
            Questions.Add(new Question
            {
                Concept = "The most penetrating radiation", Marks = 1, Ask = "Which radiation is the most penetrating?",
                Options = new[] { "Gamma rays", "Ultraviolet", "Radio waves", "Visible light" },
                Why = "Gamma rays have the shortest wavelength and the most energy per photon. They pass through most materials, and can damage living cells.",
                Slips = { new Slip { Option = 2, Code = "longest", Help = "Radio waves have the least energy per photon." } }
            });
        }
    }
}
