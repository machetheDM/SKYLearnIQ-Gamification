using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Light on the zinc disc of a negatively charged electroscope. Energies in 10⁻¹⁹ J.</summary>
    public class ElectroscopeUltraviolet : ExamProblem
    {
        const double H = 6.63, Work = 6.88;                     // × 10⁻³⁴ J·s, and the work function of zinc
        const int Full = 34;                                    // extra electrons drawn when it is charged
        double nm, charge, green;                               // wavelength of the ultraviolet light, nC, and wavelength of the green light
        double Photon => H * 3 / nm * 100;
        double Threshold => Work / H;                           // × 10¹⁵ Hz
        double Kinetic => Photon - Work;
        double Count => charge / 1.6;                           // × 10¹⁰

        class Flying { public double Way; public V3 To; public bool Frees; }
        class Loose { public V3 At, Speed; public double Age; }
        readonly List<Flying> photons = new List<Flying>(); readonly List<Loose> loose = new List<Loose>();
        readonly Random random = new Random(8);
        Prop scope, lamp; Shape beam; Sign sort, state;
        LabChoice light, bright;
        double due, foil; int extra = Full;
        Question count;

        public override string Id => "exam-electroscope-ultraviolet";
        public override string Title => "Ultraviolet light on a charged electroscope";
        public override string Topic => "Optical phenomena";
        public override string Subject => "Physics";
        public override string Aim => "One kind of light makes the gold foil fall and another kind doesn't. Explain why, and calculate energies.";
        public override string[] Problem => new[]
        {
            "A teacher uses an electroscope to show what light can do to a metal. A strip of gold foil is joined to a metal stem below a zinc disc. The more charge there is on the electroscope, the further the foil stands away from the stem.",
            $"The teacher gives the electroscope a charge of −{WavesShapes.Fix(charge, 1)} nC and points a lamp at the zinc disc. Ultraviolet light with a wavelength of {Num(nm)} nm lets the foil sink back to the stem. Green light has no effect on the foil.",
            "The work function of zinc is 6,88 × 10⁻¹⁹ J."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P1, question 10", "NSC November 2023 P1, question 10", "NSC November 2022 P1, question 10", "NSC November 2025 P1, question 10.1" };
        public override string Model => "Only a few of the extra electrons and photons are drawn. In the scene each ultraviolet photon ejects one electron, and all the ejected electrons get away. The scene stops ejecting electrons when the electroscope is neutral.";
        public override string[] DataSheet => new[] { "E = W<sub>0</sub> + E<sub>k(max)</sub>", "E = hf = hc / λ and W<sub>0</sub> = hf<sub>0</sub>", "n = Q / e", "h = 6,63 × 10⁻³⁴ J·s", "c = 3,0 × 10⁸ m·s⁻¹", "e = 1,6 × 10⁻¹⁹ C" };

        static readonly V3 LampAt = new V3(2.35, 5.05, 0), DiscAt = new V3(0.1, 3.62, 0);

        protected override void Build()
        {
            nm = new[] { 240, 244, 250, 254, 260 }[Random.Next(5)]; charge = 3.2 + 0.4 * Random.Next(0, 9); green = 530;
            Scene.Look(0.55, 2.85, 0, 12.6, 8, 7);
            scope = Scene.Add("WavesElectroscope"); scope.Tap = "charge";
            Scene.Add("LampPole", LampAt.X + 0.65, 0, 0.5); lamp = Scene.Add("LightSource", LampAt.X, LampAt.Y, LampAt.Z); var d = DiscAt - LampAt; lamp.Turn = new V3(0, 0, Math.Atan2(-d.Y, -d.X) * 180 / Math.PI); lamp.Tap = "light";
            beam = Scene.Shape(VisibleLight.Colour(green), 0.22, true).Spin(new List<(double, double)> { (0.19, 0.2), (0.5, d.Length) }, 24); beam.At = LampAt; beam.Turn = new V3(0, 0, Math.Atan2(d.Y, d.X) * 180 / Math.PI - 90);
            Scene.Label("Zinc disc", -1.5, 3.62, 0, 0.2); Scene.Label("Stem", -0.5, 1.9, -0.5, 0.2); Scene.Label("Gold foil", 0.72, 0.55, -0.5, 0.2);
            sort = Scene.Label("", 0.55, 5.2, 0, 0.2); state = Scene.Label("", -2.2, 1.6, 0, 0.22);
            Ask();
            light = Choice("light", "Light on the disc", new[] { "None", "Green", "Ultraviolet" }, () => { photons.Clear(); Message = light.Index == 0 ? "The lamp is off." : light.Index == 1 ? "Green light shines on the disc. Watch the foil." : "Ultraviolet light shines on the disc. You can't see it, but the dots show its photons. Watch the foil."; });
            bright = Choice("bright", "Intensity of the light", new[] { "Normal", "High" }, () => Message = "The intensity changed. Watch the photons, the electrons and the foil.");
            Button("charge", "Charge the electroscope again", () => { extra = Full; loose.Clear(); Message = "The electroscope is negatively charged again. The blue dots are its extra electrons."; });
            Message = "The electroscope is negatively charged. The blue dots are its extra electrons. Choose a light.";
        }

        protected override void Pose(double dt)
        {
            bool on = light.Index > 0, uv = light.Index == 2;
            beam.Visible = light.Index == 1; lamp["Lens"].Colour = light.Index == 1 ? VisibleLight.Colour(green) : "374151"; lamp["Lens"].Glow = light.Index == 1 ? 0.9 : 0.05;
            sort.Text = !on ? "" : uv ? "Ultraviolet light" : "Green light";
            state.Text = extra == Full ? "Negatively\ncharged" : extra > 0 ? "Less\ncharge" : "Neutral";
            due += on ? dt * (bright.Index == 1 ? 9 : 4.5) : 0;
            for (; due >= 1; due--) { double a = random.NextDouble() * 2 * Math.PI, r = Math.Sqrt(random.NextDouble()) * 0.5; photons.Add(new Flying { To = DiscAt + new V3(r * Math.Cos(a), 0, r * Math.Sin(a)), Frees = uv }); }
            foreach (var p in photons)
            {
                p.Way += dt * 1.7; if (p.Way < 1 || !p.Frees || extra <= 0) continue;
                extra--; loose.Add(new Loose { At = p.To, Speed = new V3(-0.55 - 0.6 * random.NextDouble(), 0.9 + 0.7 * random.NextDouble(), 0.5 * (random.NextDouble() - 0.5)) });
                if (extra == 0) Message = "The foil hangs straight down: the electroscope is neutral.";
            }
            photons.RemoveAll(p => p.Way >= 1);
            foreach (var e in loose) { e.At += e.Speed * dt; e.Age += dt; } loose.RemoveAll(e => e.Age > 2.2);
            // The foil stands further out when there is more charge.
            foil = Ease(foil, 46 * Math.Pow((double)extra / Full, 0.7), 7, dt); if (dt == 0) foil = 46;
            scope["Foil"].Turn = new V3(0, 0, foil);
            Scene.Dots.Clear();
            for (int i = 0; i < extra; i++) Scene.Dots.Add(new Dot { At = Place(i), Size = 0.055, Alpha = 1, Colour = "2563EB", Bright = true });
            foreach (var e in loose) Scene.Dots.Add(new Dot { At = e.At, Size = 0.065, Alpha = Math.Min(1, 2.2 - e.Age), Colour = "2563EB", Bright = true });
            foreach (var p in photons) Scene.Dots.Add(new Dot { At = V3.Lerp(lamp.Anchor("Lens"), p.To, p.Way), Size = 0.075, Alpha = 1, Colour = uv ? "7C3AED" : VisibleLight.Colour(green), Bright = true });
        }

        /// <summary>The places of the extra electrons, taken in turn from the disc, the stem and the foil, so that they stay spread out.</summary>
        V3 Place(int i)
        {
            int n = i / 3; double t = (n + 0.5) / (Full / 3 + 1), mixed = (n * 7 % 12 + 0.5) / 12;
            if (i % 3 == 0) { double a = mixed * 2 * Math.PI; return new V3(0.84 * Math.Cos(a), 3.6, 0.84 * Math.Sin(a)); }
            if (i % 3 == 1) return new V3(-0.06, 0.75 + 1.65 * mixed, -0.12);
            var end = new V3(0.05, -1.3 * mixed - 0.05, -0.12).Turned(new V3(0, 0, foil)); return scope.Anchor("Hinge") + end;
        }

        Action With(int which, int intensity, bool again, string say) => () => { if (again) extra = Full; light.Set(which); bright.Set(intensity); Message = say; };

        void Ask()
        {
            string l = Num(nm), q = WavesShapes.Fix(charge, 1);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define threshold frequency", Marks = 2, Ask = "Define the term threshold frequency.",
                Options = new[]
                {
                    "The minimum frequency of light that is needed to eject electrons from a metal surface", "The minimum energy that is needed to eject electrons from a metal surface",
                    "The maximum frequency of light that can eject electrons from a metal surface", "The frequency at which the ejected electrons have the greatest speed"
                },
                Why = "Below this frequency, no electrons are ejected. The threshold frequency is a frequency, not an energy.",
                Slips =
                {
                    new Slip { Option = 1, Code = "work-function-for-threshold", Help = "That is the work function." }, new Slip { Option = 2, Code = "maximum-for-minimum", Help = "Ultraviolet light has a higher frequency than green light. Which one ejects electrons?" },
                    new Slip { Option = 3, Code = "threshold-is-fastest", Help = "At the threshold frequency an electron is only just freed." }
                }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Threshold frequency of zinc", Marks = 3, Unit = "× 10¹⁵ Hz", Ask = "Calculate the threshold frequency of zinc.",
                Answer = () => Threshold,
                Slips = { new Slip { Code = "powers-of-ten", Value = () => Threshold * 10, Help = "Check the powers of ten. The unit here is 10¹⁵ Hz." }, new Slip { Code = "formula-upside-down", Value = () => H / Work, Help = "Start with W<sub>0</sub> = hf<sub>0</sub> and make f<sub>0</sub> the subject." } },
                Working = () => new[] { "W<sub>0</sub> = hf<sub>0</sub>", "6,88 × 10⁻¹⁹ = (6,63 × 10⁻³⁴)f<sub>0</sub>", $"f<sub>0</sub> = {Num(Threshold)} × 10¹⁵ Hz" }
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Frequency of the ultraviolet light", Marks = 1, KeepOrder = true, Ask = "Compare the ultraviolet light with zinc. Its frequency is … the threshold frequency of zinc.",
                Options = new[] { "higher than", "lower than", "equal to" }, Why = "The foil falls because electrons are ejected with kinetic energy. For this the frequency must be higher than the threshold frequency.",
                Slips = { new Slip { Option = 1, Code = "below-threshold-ejects", Help = "Below the threshold frequency no electrons are ejected." } },
                Show = With(2, 0, true, "Watch the disc. Does the ultraviolet light eject electrons?")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Why the foil falls", Marks = 3, Ask = "Explain why the foil falls back to the stem when ultraviolet light shines on the disc.",
                Options = new[]
                {
                    "Photons eject electrons from the disc, so the negative charge decreases and the foil and the stem repel each other less", "Photons bring positive charge to the disc, so the electroscope becomes neutral and the repulsion stops",
                    "The light heats the foil, so it becomes softer and hangs down", "Photons push the electrons from the disc down to the foil, so the foil becomes heavier"
                },
                Why = "Fewer extra electrons means less negative charge on the stem and the foil, so the electrostatic force between them is smaller.",
                Slips =
                {
                    new Slip { Option = 1, Code = "photons-have-charge", Help = "Photons have no charge. What leaves the disc?" }, new Slip { Option = 2, Code = "heat-not-light", Help = "Green light also brings energy, but the foil doesn't move. Look for another reason." },
                    new Slip { Option = 3, Code = "electrons-pushed-down", Help = "Watch the blue dots. In which direction do they leave the disc?" }
                },
                Show = With(2, 0, true, "The blue dots are the extra electrons. Follow them, and watch the angle of the foil."),
                Prove = With(2, 1, true, "Each electron that leaves the disc makes the charge smaller. The foil falls a little each time.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Brighter green light", Marks = 2, Ask = "Green light with a higher intensity shines on the negatively charged electroscope. Will the foil fall? Choose the answer with the right reason.",
                Options = new[]
                {
                    "No, because each green photon still has less energy than the work function of zinc", "Yes, because more photons strike the disc each second", "Yes, because each photon has more energy now",
                    "No, because green light can't eject electrons from any metal"
                },
                Why = "Higher intensity gives more photons, but the frequency and the energy of each photon stay the same.",
                Slips =
                {
                    new Slip { Option = 1, Code = "intensity-frees-electrons", Help = "One electron takes the energy of one photon. Is one green photon enough?" }, new Slip { Option = 2, Code = "intensity-sets-energy", Help = "The energy of a photon is hf. Has f changed?" },
                    new Slip { Option = 3, Code = "colour-never-ejects", Help = "Potassium has a smaller work function than zinc, and green light can eject electrons from it." }
                },
                Show = With(1, 0, true, "Green light of normal intensity. Compare the energy of one green photon with the work function of zinc."),
                Prove = With(1, 1, true, "High intensity: many more green photons strike the disc, but the foil doesn't move.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Kinetic energy with ultraviolet light", Marks = 5, Unit = "× 10⁻¹⁹ J", Within = 0.03, Ask = $"Calculate the maximum kinetic energy of an electron that is ejected by the ultraviolet light of wavelength {l} nm.",
                Answer = () => Kinetic,
                Slips =
                {
                    new Slip { Code = "photon-energy-only", Value = () => Photon, Help = "That is the energy of the photon. Part of it is used to free the electron." }, new Slip { Code = "added-work-function", Value = () => Photon + Work, Help = "Can the electron have more energy than the photon brings?" }
                },
                Working = () => new[] { "hc / λ = W<sub>0</sub> + E<sub>k(max)</sub>", $"(6,63 × 10⁻³⁴)(3,0 × 10⁸) ÷ ({l} × 10⁻⁹) = 6,88 × 10⁻¹⁹ + E<sub>k(max)</sub>", $"{Num(Photon, 3)} × 10⁻¹⁹ = 6,88 × 10⁻¹⁹ + E<sub>k(max)</sub>", $"E<sub>k(max)</sub> = {Num(Kinetic)} × 10⁻¹⁹ J" },
                Show = With(2, 0, true, "Follow one photon. Its energy is used for two things: to free the electron, and to make it move.")
            });
            Questions.Add(count = new Question
            {
                Number = "1.7", Concept = "Number of photons", Marks = 3, Unit = "× 10¹⁰ photons", Ask = $"Calculate the minimum number of ultraviolet photons that must strike the disc to remove the charge of −{q} nC.",
                Answer = () => Count,
                Slips = { new Slip { Code = "nano", Value = () => charge / 1.6 * 1e9, Help = "The charge is in nanocoulomb: 1 nC = 10⁻⁹ C. Then type only the number in front of 10¹⁰." }, new Slip { Code = "multiplied-by-e", Value = () => charge * 1.6, Help = "Divide the total charge by the charge of one electron." } },
                Working = () => new[] { "n = Q / e", $"= {q} × 10⁻⁹ ÷ (1,6 × 10⁻¹⁹)", $"= {Num(Count)} × 10¹⁰ electrons", $"One photon ejects one electron, so at least {Num(Count)} × 10¹⁰ photons are needed." },
                Show = With(2, 0, true, "How many electrons does one photon eject? The foil hangs straight down when all the extra electrons are gone.")
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Nature of light", Marks = 1, Ask = "What does the photoelectric effect show about the nature of light?",
                Options = new[] { "Light behaves like particles", "Light behaves like a wave", "Light has an electric charge", "Light has the same energy at all frequencies" },
                Why = "Light brings its energy in small packets, the photons. One photon gives all its energy to one electron.",
                Slips =
                {
                    new Slip { Option = 1, Code = "wave-for-particle", Help = "Light also has wave properties, for example in diffraction. But if light were only a wave, bright green light would eject electrons in the end." },
                    new Slip { Option = 2, Code = "photons-have-charge", Help = "Photons have no charge. The electrons that leave the disc do." }, new Slip { Option = 3, Code = "energy-all-equal", Help = "Compare green light with ultraviolet light. Which photons have enough energy?" }
                }
            });
        }
    }
}
