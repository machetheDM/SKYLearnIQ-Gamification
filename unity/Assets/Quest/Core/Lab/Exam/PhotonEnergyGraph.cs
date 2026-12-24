using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>An unknown metal is identified from the speed of its photoelectrons. Energies in 10⁻¹⁹ J, v² in 10¹¹ m²·s⁻².</summary>
    public class PhotonEnergyGraph : ExamProblem
    {
        const double Half = 9.11 / 20;                          // ½m, for energy in 10⁻¹⁹ J when v² is in 10¹¹ m²·s⁻²
        const double H = 6.63, Tall = 0.44;                     // × 10⁻³⁴ J·s, height of a bar for each 10⁻¹⁹ J
        static readonly (string name, double work)[] Metals = { ("Caesium", 3.42), ("Barium", 4.03), ("Calcium", 4.59), ("Magnesium", 5.86) };
        int metal; double low, high, square;                    // the two photon energies, and v² at the higher one
        double Work => high - Half * square;
        double X => square - (high - low) / Half;

        WavesCell cell; WavesLamp lamp; LabSlider energy; LabChoice bright;
        Shape photonBar, workBar, kineticBar; Sign photonName, workName, kineticName, light;
        Question work, name, value, lines;

        public override string Id => "exam-photon-energy-graph";
        public override string Title => "Name the metal from a graph";
        public override string Topic => "Optical phenomena";
        public override string Subject => "Physics";
        public override string Aim => "A graph links the energy of the photons to the speed of the electrons. Use it to find the work function and to name the metal.";
        public override string[] Problem => new[]
        {
            "Photons with different energies shine on the plate of a photocell. The plate is made of an unknown metal. The maximum speed of the ejected electrons is found for each photon energy.",
            $"A graph of v²<sub>max</sub> against the energy of the photons is a straight line. When the photons have an energy of {Num(high)} × 10⁻¹⁹ J, v²<sub>max</sub> is {WavesShapes.Fix(square, 2)} × 10¹¹ m²·s⁻². When they have an energy of {Num(low)} × 10⁻¹⁹ J, v²<sub>max</sub> has an unknown value X.",
            "The metal is one of these. Work functions: " + string.Join(", ", Metals.Select(m => $"{m.name.ToLowerInvariant()} {Num(m.work)}")) + " (all × 10⁻¹⁹ J)."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 10", "NSC May/June 2025 P1, question 10", "NSC May/June 2023 P1, question 10", "NSC November 2021 P1, question 10", "NSC November 2020 P1, question 10", "NSC November 2019 P1, question 10" };
        public override string Model => "Only a few of the photons and electrons are drawn, and the electrons are much slower than in a real tube. In the scene every photon with enough energy ejects one electron. In a real photocell most photons don't.";
        public override string[] DataSheet => new[] { "E = W<sub>0</sub> + E<sub>k(max)</sub>", "E = hf and W<sub>0</sub> = hf<sub>0</sub>", "E<sub>k(max)</sub> = ½mv<sub>max</sub>²", "Mass of an electron = 9,11 × 10⁻³¹ kg", "h = 6,63 × 10⁻³⁴ J·s" };

        protected override void Build()
        {
            metal = Random.Next(1, 4); double w = Metals[metal].work;
            high = Math.Round(w + 2.0 + 0.1 * Random.Next(0, 6), 1); low = Math.Round(high - 1.0 - 0.1 * Random.Next(0, 4), 1); square = Math.Round((high - w) / Half, 2);
            Scene.Look(-0.75, 2.75, 0, 14.2, 5, 8);
            cell = new WavesCell(Scene) { Work = Work }; cell.Plate.Text = "Unknown metal";
            lamp = cell.Lamp(new V3(1.35, 4.75, 0), 1, "energy"); Scene.Add("LampPole", 2.0, 0, 0.5); light = Scene.Label("", -0.35, 4.75, 0, 0.2);
            photonBar = Scene.Shape("F59E0B", 1, true).Panel(0.5, 1); workBar = Scene.Shape("64748B", 1, true).Panel(0.5, 1); kineticBar = Scene.Shape("16A34A", 1, true).Panel(0.5, 1);
            photonName = Scene.Label("Photon", -5.0, 0.25, -0.9, 0.2); workName = Scene.Label("W₀", -4.25, 0, -0.95, 0.24, "334155"); kineticName = Scene.Label("Ek", -4.25, 0, -0.95, 0.24, "166534");
            Scene.Label("Electron", -4.1, 0.25, -0.9, 0.2);
            Ask();
            energy = Slider("energy", "Energy of each photon (× 10<sup>−19</sup> J)", 3, 9, 0.1, high, "", Say); energy.Format = Scale;
            bright = Choice("bright", "Intensity of the light", new[] { "Normal", "High" }, () => Message = "The intensity changed. Look at the number of photons and electrons, and at their speed.");
            Read("Light", () => VisibleLight.Seen(lamp.Nm) ? VisibleLight.Name(lamp.Nm) : "ultraviolet (invisible)");
            Read("v²<sub>max</sub> (× 10¹¹ m²·s⁻²)", () => At(high) || value.Closed ? WavesShapes.Fix(Math.Max(0, (energy.Value - Work) / Half), 2) : "?");
            Message = "The orange bar is the energy of one photon. The other bar shows what the electron does with it.";
        }

        bool At(double e) => Math.Abs(energy.Value - e) < 0.01;
        /// <summary>Until the work function is known, the slider gives no exact value except at the two energies of the problem.</summary>
        string Scale(double e) => work.Closed || At(high) || At(low) ? WavesShapes.Fix(e, 1) : e < low ? "Below " + WavesShapes.Fix(low, 1) : e > high ? "Above " + WavesShapes.Fix(high, 1) : WavesShapes.Fix(low, 1) + " to " + WavesShapes.Fix(high, 1);
        void Say() => Message = energy.Value <= Work ? "The photons strike the plate, but no electrons are ejected." : "Electrons are ejected. Compare their speed when you change the energy of the photons.";

        protected override void Pose(double dt)
        {
            lamp.Energy = energy.Value; lamp.Rate = bright.Index == 1 ? 18 : 9; cell.Step(dt);
            cell.Current.Text = WavesShapes.Fix(energy.Value > Work ? lamp.Rate / 7.5 : 0, 2) + " µA";
            light.Text = VisibleLight.Seen(lamp.Nm) ? char.ToUpper(VisibleLight.Name(lamp.Nm)[0]) + VisibleLight.Name(lamp.Nm).Substring(1) + " light" : "Ultraviolet light";
            // The energy of one photon, and next to it the two things that the energy is used for.
            double k = energy.Value - Work; const double foot = 0.5;
            Bar(photonBar, -5.0, foot, energy.Value * Tall); Bar(workBar, -4.25, foot, Work * Tall); Bar(kineticBar, -4.25, foot + Work * Tall, Math.Max(0.001, k) * Tall);
            kineticBar.Visible = kineticName.Visible = k > 0.02; workName.At = new V3(-4.25, foot + Work * Tall / 2, -1); kineticName.At = new V3(-3.72, foot + (Work + k / 2) * Tall, -1);
        }
        static void Bar(Shape s, double x, double foot, double tall) { s.Scale = new V3(1, tall, 1); s.At = new V3(x, foot + tall / 2, -0.9); }

        public override Graph Graph()
        {
            if (lines.Closed)
            {
                double f0 = Work / H * 10, zinc = 6.88 / H * 10; var other = new Series { Line = true, Name = "Zinc", Colour = "EA580C", Points = { (zinc, 0), (15, H * 1.5 - 6.88) } };
                return new Graph { Title = "Maximum kinetic energy against frequency", X = "Frequency (× 10¹⁴ Hz)", Y = "Ek(max) (× 10⁻¹⁹ J)", MinX = 0, MaxX = 16, MinY = 0, Series = { new Series { Line = true, Name = Metals[metal].name, Points = { (f0, 0), (15, H * 1.5 - Work) } }, other } };
            }
            var g = new Graph { Title = "v² (maximum) against the energy of the photons", X = "Energy of each photon (× 10⁻¹⁹ J)", Y = "v² (× 10¹¹ m²·s⁻²)", MinX = 0, MaxX = 9, MinY = 0, MaxY = 10 };
            if (work.Closed) g.Series.Add(new Series { Line = true, Points = { (Work, 0), (9, (9 - Work) / Half) } });
            g.Series.Add(new Series { Colour = "DC2626", Points = { (high, square) } }); if (value.Closed) g.Series[g.Series.Count - 1].Points.Add((low, X));
            return g;
        }

        Action With(double e, int intensity, string say) => () => { energy.Set(e); bright.Set(intensity); Message = say; };

        void Ask()
        {
            string v2 = WavesShapes.Fix(square, 2); string own = Metals[metal].name.ToLowerInvariant();
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define work function", Marks = 2, Ask = "Define the term work function of a metal.",
                Options = new[]
                {
                    "The minimum energy that an electron in the metal needs to be ejected from the metal surface", "The minimum frequency of light that can eject electrons from the metal surface",
                    "The maximum kinetic energy of the electrons that are ejected from the metal surface", "The energy of the photons that shine on the metal surface"
                },
                Why = "The work function is an energy, and it is the smallest one that is enough.",
                Slips =
                {
                    new Slip { Option = 1, Code = "threshold-for-work-function", Help = "That is the threshold frequency. The work function is an energy." }, new Slip { Option = 2, Code = "kinetic-for-work-function", Help = "That is the energy that is left after the electron is free." },
                    new Slip { Option = 3, Code = "photon-for-work-function", Help = "The energy of the photons depends on the light. The work function belongs to the metal." }
                },
                Show = With(4.0 < Work ? Math.Round(Work - 0.4, 1) : 3.6, 0, "Raise the energy of the photons slowly. When does the plate begin to eject electrons?")
            });
            Questions.Add(work = new Question
            {
                Number = "1.2", Concept = "Work function from the graph", Marks = 4, Unit = "× 10⁻¹⁹ J", Ask = "Calculate the work function of the metal.",
                Answer = () => Work,
                Slips =
                {
                    new Slip { Code = "forgot-half", Value = () => high - 2 * Half * square, Help = "E<sub>k</sub> = ½mv². Did you use the ½?" }, new Slip { Code = "added-kinetic-energy", Value = () => high + Half * square, Help = "The photon brings all the energy. Can the work function be more than this?" },
                    new Slip { Code = "squared-again", Value = () => high - Half * square * square, Help = "The graph already gives v². Don't square it again." }, new Slip { Code = "kinetic-for-work-function", Value = () => Half * square, Help = "That is the maximum kinetic energy. One more step is needed." }
                },
                Working = () => new[] { "E = W<sub>0</sub> + E<sub>k(max)</sub> = W<sub>0</sub> + ½mv²<sub>max</sub>", $"{Num(high)} × 10⁻¹⁹ = W<sub>0</sub> + ½(9,11 × 10⁻³¹)({v2} × 10¹¹)", $"W<sub>0</sub> = {Num(Work)} × 10⁻¹⁹ J" },
                Show = With(high, 0, "The orange bar is the photon's energy. The electron uses the grey part to get free. The green part is its maximum kinetic energy."),
                Prove = With(Math.Round(Work + 0.1, 1), 0, "The photons now have only a little more energy than the work function. The electrons leave very slowly. On the graph, the line meets the horizontal axis at the work function.")
            });
            Questions.Add(name = new Question
            {
                Number = "1.3", Concept = "Name the metal", Marks = 1, KeepOrder = true, Ask = "Which metal is the plate made of?", Options = Metals.Select(m => $"{m.name} ({Num(m.work)} × 10⁻¹⁹ J)").ToArray(), Right = metal,
                Why = $"Its work function is {Num(Metals[metal].work)} × 10⁻¹⁹ J. Each metal has its own work function."
            });
            Questions.Add(value = new Question
            {
                Number = "1.4", Concept = "Value of X", Marks = 4, Unit = "× 10¹¹ m²·s⁻²", Ask = $"Calculate the value of X, which is v²<sub>max</sub> for photons with an energy of {Num(low)} × 10⁻¹⁹ J.",
                Answer = () => X, Within = 0.03,
                Slips =
                {
                    new Slip { Code = "through-origin", Value = () => square * low / high, Help = "You used direct proportion, but the graph doesn't go through the origin. Where does it meet the horizontal axis?" },
                    new Slip { Code = "forgot-half", Value = () => X / 2, Help = "E<sub>k</sub> = ½mv². Did you use the ½?" }, new Slip { Code = "no-work-function", Value = () => low / Half, Help = "Part of the photon's energy is used to free the electron." }
                },
                Working = () => new[] { "E = W<sub>0</sub> + ½mv²<sub>max</sub>", $"{Num(low)} × 10⁻¹⁹ = {Num(Work)} × 10⁻¹⁹ + ½(9,11 × 10⁻³¹)v²<sub>max</sub>", $"X = {Num(X)} × 10¹¹ m²·s⁻²" },
                Show = With(low, 0, "The photons bring less energy now. The metal is the same, so the grey bar is the same. Which bar has changed?"),
                Prove = With(low, 0, "Read v² on the scene. The point X lies on the straight line of the graph.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Intensity and maximum speed", Marks = 2, Ask = "The intensity of the light is increased, but the energy of each photon stays the same. How does the maximum speed of the electrons change?",
                Options = new[]
                {
                    "It stays the same, because the intensity changes only the number of electrons that are ejected each second", "It increases, because more light energy reaches the metal each second",
                    "It increases, because each electron is struck by more photons", "It decreases, because the energy is shared by more electrons"
                },
                Why = "One photon gives its energy to one electron. The energy of the photon and the work function are the same as before.",
                Slips =
                {
                    new Slip { Option = 1, Code = "intensity-sets-energy", Help = "The total energy does increase. But how much energy does one electron get?" }, new Slip { Option = 2, Code = "many-photons-one-electron", Help = "One electron takes the energy of one photon only." },
                    new Slip { Option = 3, Code = "energy-shared", Help = "There are more electrons, but there are also more photons." }
                },
                Show = With(high, 1, "High intensity. Compare the number of electrons and their speed with Normal intensity. Look at the bars too.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Longest wavelength", Marks = 2, Ask = "Which metal in the list can eject electrons with light of the longest wavelength? Choose the answer with the right reason.",
                Options = new[] { "Caesium, because it has the smallest work function", "Magnesium, because it has the largest work function", "Caesium, because it has the highest threshold frequency", "All of them, because the wavelength doesn't matter" },
                Why = "W<sub>0</sub> = hc / λ<sub>0</sub>. A small work function goes with a low threshold frequency and a long threshold wavelength.",
                Slips =
                {
                    new Slip { Option = 1, Code = "large-work-long-wavelength", Help = "Do photons with a long wavelength have a lot of energy or a little?" }, new Slip { Option = 2, Code = "small-work-high-threshold", Help = "Use W<sub>0</sub> = hf<sub>0</sub>. If W<sub>0</sub> is small, what is f<sub>0</sub>?" },
                    new Slip { Option = 3, Code = "wavelength-no-effect", Help = "Lower the energy of the photons in the scene. Are electrons always ejected?" }
                }
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Gradient of kinetic energy against frequency", Marks = 1, Ask = "The results are used to draw a graph of E<sub>k(max)</sub> against the frequency of the light. Which quantity is the gradient of this graph?",
                Options = new[] { "Planck's constant", "The work function", "The threshold frequency", "The mass of an electron" },
                Why = "E<sub>k(max)</sub> = hf − W<sub>0</sub> has the form y = mx + c, so the gradient is h.",
                Slips = { new Slip { Option = 1, Code = "intercept-for-gradient", Help = "Compare E<sub>k(max)</sub> = hf − W<sub>0</sub> with y = mx + c." } }
            });
            Questions.Add(lines = new Question
            {
                Number = "1.8", Concept = "Graphs for two metals", Marks = 3, Ask = $"Zinc has a larger work function than {own}. On paper, sketch graphs of E<sub>k(max)</sub> against frequency for {own} and for zinc on the same axes. Then choose every statement that is true of your graphs.",
                Options = new[]
                {
                    "Both graphs are straight lines", "The two lines are parallel", "The line for zinc meets the frequency axis at a higher frequency", "The line for zinc is steeper", "Both lines start at the origin"
                },
                Rights = new[] { 0, 1, 2 },
                Why = "The gradient is h for every metal. Each line starts at the threshold frequency of its metal, and zinc has the higher one.",
                Slips = { new Slip { Option = 3, Code = "steeper-for-larger-work", Help = "Which quantity is the gradient? Does it depend on the metal?" }, new Slip { Option = 4, Code = "through-origin", Help = "Does light of a very low frequency eject electrons?" } },
                Show = With(Math.Round(Work + 0.1, 1), 0, $"The electrons have hardly any kinetic energy left at this photon energy. Would the same photons eject electrons from zinc?"),
                Prove = With(high, 0, "Open the Scene tab. The graph now shows both metals.")
            });
        }
    }
}
