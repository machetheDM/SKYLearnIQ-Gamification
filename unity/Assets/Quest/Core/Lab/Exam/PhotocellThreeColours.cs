using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Red, green and blue light on the metal of one photocell. Frequencies in 10¹⁴ Hz and energies in 10⁻¹⁹ J.</summary>
    public class PhotocellThreeColours : ExamProblem
    {
        const double H = 6.63, Mass = 9.11, Charge = 1.6;       // × 10⁻³⁴ J·s, × 10⁻³¹ kg, × 10⁻¹⁹ C
        string metal; double fr, fg, fb, slow;                  // × 10¹⁴ Hz, and the smaller Ek(max) in 10⁻²⁰ J
        double current, blueCurrent;                            // µA from the green lamp and from the blue lamp
        double Work => H * fg / 10 - slow / 10;
        double BlueEnergy => H * fb / 10 - Work;
        double BlueSpeed => Math.Sqrt(2 * BlueEnergy / Mass * 100);     // × 10⁵ m·s⁻¹
        double Photons => current * 10 / Charge / 10;           // × 10¹⁴ in 10 s

        WavesCell cell; LabChoice lamp, bright; WavesLamp red, green, blue;
        Question number, brighter, redder;

        public override string Id => "exam-photocell-three-colours";
        public override string Title => "Red, green and blue light on one metal";
        public override string Topic => "Optical phenomena";
        public override string Subject => "Physics";
        public override string Aim => "Three colours of light shine on a photocell. Decide what each photon can do, and calculate the work function, a speed and a number of photons.";
        public override string[] Problem => new[]
        {
            $"Learners study the photoelectric effect with three lamps: a red one, a green one and a blue one. Every lamp gives light of one frequency. The lamps shine on the {metal} plate of a photocell, which is connected to a battery and a sensitive ammeter.",
            "The learners turn on one lamp at a time and find the maximum kinetic energy of the electrons that leave the plate. They get a value for only two of the lamps. The smaller of the two values is " + Num(slow) + " × 10⁻²⁰ J.",
            $"The frequency of the green light is {Num(fg)} × 10¹⁴ Hz and the frequency of the blue light is {Num(fb)} × 10¹⁴ Hz."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 10", "NSC November 2022 P1, question 10", "NSC May/June 2022 P1, question 10", "NSC May/June 2019 P1, question 10" };
        public override string Model => "Only a few of the photons and electrons are drawn, and the electrons are much slower than in a real tube. In the scene every photon with enough energy ejects one electron. In a real photocell most photons don't.";
        public override string[] DataSheet => new[] { "E = W<sub>0</sub> + E<sub>k(max)</sub>", "E = hf and W<sub>0</sub> = hf<sub>0</sub>", "E<sub>k(max)</sub> = ½mv<sub>max</sub>²", "q = IΔt and n = Q / e", "h = 6,63 × 10⁻³⁴ J·s", "Mass of an electron = 9,11 × 10⁻³¹ kg", "e = 1,6 × 10⁻¹⁹ C" };

        protected override void Build()
        {
            var (name, w) = new[] { ("caesium", 3.42), ("sodium", 3.78) }[Random.Next(2)]; metal = name;
            fr = 4.5; fg = 5.8 + 0.04 * Random.Next(0, 4); fb = 6.3 + 0.1 * Random.Next(0, 6); slow = Math.Round((H * fg / 10 - w) * 10, 2);
            current = 1.6 + 0.16 * Random.Next(0, 8); blueCurrent = 2.4;
            Scene.Look(0.25, 2.75, 0, 13.4, 5, 8);
            cell = new WavesCell(Scene) { Work = Work }; cell.Plate.Text = char.ToUpper(metal[0]) + metal.Substring(1) + " plate";
            red = Light(new V3(0.05, 4.95, 0), fr, "Red", -0.65, 5.45); green = Light(new V3(1.45, 4.62, 0), fg, "Green", 1.35, 5.5); blue = Light(new V3(2.7, 4.12, 0), fb, "Blue", 2.95, 5.0);
            Scene.Shape("64748B").Tube(new[] { new V3(0.4, 5.55, 0.5), new V3(1.9, 5.15, 0.5), new V3(3.35, 4.55, 0.5), new V3(3.6, 4.3, 0.5), new V3(3.6, 0.05, 0.5) }, 0.06, 8);
            Ask();
            lamp = Choice("lamp", "Lamps that are on", new[] { "All", "Red", "Green", "Blue" }, () => { cell.Clear(); Message = lamp.Index == 0 ? "All three lamps shine on the plate." : $"Only the {lamp.Picked.ToLowerInvariant()} lamp is on. Look at the plate."; });
            bright = Choice("bright", "Intensity of the light", new[] { "Normal", "High" }, () => Message = bright.Index == 0 ? "Normal intensity." : "High intensity: more photons strike the plate each second. Each photon has the same energy as before.");
            Read("Ammeter", () => Reading);
            Message = "The coloured dots are photons and the black dots are electrons. Watch what happens when a photon strikes the plate.";
        }

        WavesLamp Light(V3 at, double f, string name, double x, double y)
        { var l = cell.Lamp(at, 0.68, "lamp"); l.Energy = H * f / 10; Scene.Label(name, x, y, -0.1, 0.24); return l; }

        /// <summary>The ammeter tells nothing about the questions that are still open.</summary>
        string Reading
        {
            get
            {
                double i = (lamp.Index == 0 || lamp.Index == 2 ? current : 0) + (lamp.Index == 0 || lamp.Index == 3 ? blueCurrent : 0);
                bool known = bright.Index == 0 ? lamp.Index != 1 || redder.Closed : lamp.Index != 1 ? brighter.Closed : redder.Closed;
                return known ? WavesShapes.Fix(i * (bright.Index + 1), 2) + " µA" : "?";
            }
        }

        protected override void Pose(double dt)
        {
            double each = bright.Index == 1 ? 12 : 6;
            red.Rate = lamp.Index == 0 || lamp.Index == 1 ? each : 0; green.Rate = lamp.Index == 0 || lamp.Index == 2 ? each : 0; blue.Rate = lamp.Index == 0 || lamp.Index == 3 ? each : 0;
            cell.Step(dt); cell.Current.Text = Reading;
        }

        Action With(int lamps, int intensity, string say) => () => { lamp.Set(lamps); bright.Set(intensity); Message = say; };

        void Ask()
        {
            string g = Num(fg), b = Num(fb), i = WavesShapes.Fix(current, 2);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define the photoelectric effect", Marks = 2, Ask = "Define the term photoelectric effect.",
                Options = new[]
                {
                    "The process in which electrons are ejected from a metal surface when light of a suitable frequency shines on it", "The process in which light is given off by a metal surface when electrons strike it",
                    "The process in which electrons are ejected from a metal surface when it is heated", "The process in which electrons are ejected from a metal surface by any light that is bright enough"
                },
                Why = "Light goes in and electrons come out. The frequency of the light must be high enough.",
                Slips =
                {
                    new Slip { Option = 1, Code = "effect-reversed", Help = "Look at the scene. What strikes the plate, and what leaves it?" }, new Slip { Option = 2, Code = "heat-not-light", Help = "Nothing is heated here." },
                    new Slip { Option = 3, Code = "intensity-frees-electrons", Help = "The red light can be made as bright as you like. Does it eject electrons?" }
                },
                Show = With(0, 0, "The coloured dots are photons. The black dots are electrons.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Which light gives the smaller kinetic energy", Marks = 3, Ask = $"Which colour ejects the electrons with a maximum kinetic energy of {Num(slow)} × 10⁻²⁰ J? Choose the answer with the right explanation.",
                Options = new[]
                {
                    "Green: red light ejects no electrons, and a green photon has less energy than a blue photon", "Red: a red photon has the least energy of the three",
                    "Blue: a blue photon has the shortest wavelength, so it has the least energy", "Green: green light has a lower intensity than blue light"
                },
                Why = "There are three colours but only two values, so one colour ejects no electrons. That must be the one with the lowest frequency: red.",
                Slips =
                {
                    new Slip { Option = 1, Code = "red-ejects-electrons", Help = "There are three lamps, but only two values. What does this tell you about one colour?" },
                    new Slip { Option = 2, Code = "short-wavelength-less-energy", Help = "Use E = hc / λ. What happens to E when λ is smaller?" },
                    new Slip { Option = 3, Code = "intensity-sets-energy", Help = "Intensity is the number of photons each second. It doesn't change the energy of one photon." }
                },
                Show = With(0, 0, "Some electrons cross the tube faster than others. Turn on one lamp at a time to see what each colour does.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Work function of the metal", Marks = 4, Unit = "× 10⁻¹⁹ J", Ask = $"Calculate the work function of {metal}.",
                Answer = () => Work,
                Slips =
                {
                    new Slip { Code = "added-kinetic-energy", Value = () => H * fg / 10 + slow / 10, Help = "The photon brings all the energy. Part of it is used to free the electron, and the rest is kinetic energy." },
                    new Slip { Code = "ignored-kinetic-energy", Value = () => H * fg / 10, Help = "That is the energy of the photon. The electron keeps some of it as kinetic energy." }, new Slip { Code = "powers-of-ten", Value = () => Math.Abs(H * fg / 10 - slow), Help = $"Check the powers of ten: {Num(slow)} × 10⁻²⁰ J is {Num(slow / 10, 3)} × 10⁻¹⁹ J." }
                },
                Working = () => new[] { "E = W<sub>0</sub> + E<sub>k(max)</sub>", $"(6,63 × 10⁻³⁴)({g} × 10¹⁴) = W<sub>0</sub> + {Num(slow)} × 10⁻²⁰", $"W<sub>0</sub> = {Num(Work)} × 10⁻¹⁹ J" },
                Show = With(2, 0, "Only green light shines now. Follow one photon: some of its energy frees the electron, and the rest is the electron's kinetic energy.")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Speed with blue light", Marks = 5, Unit = "× 10⁵ m·s⁻¹", Ask = "Calculate the maximum speed of the electrons that are ejected by the blue light.",
                Answer = () => BlueSpeed, Within = 0.025,
                Slips =
                {
                    new Slip { Code = "green-energy-used", Value = () => Math.Sqrt(2 * slow / 10 / Mass * 100), Help = "That is for the green light. A blue photon brings more energy." },
                    new Slip { Code = "no-work-function", Value = () => Math.Sqrt(2 * H * fb / 10 / Mass * 100), Help = "Not all the energy of the photon becomes kinetic energy. What must happen first?" },
                    new Slip { Code = "forgot-half", Value = () => Math.Sqrt(BlueEnergy / Mass * 100), Help = "E<sub>k</sub> = ½mv². Did you use the ½?" }
                },
                Working = () => new[] { "hf = W<sub>0</sub> + ½mv<sub>max</sub>²", $"(6,63 × 10⁻³⁴)({b} × 10¹⁴) = {Num(Work)} × 10⁻¹⁹ + ½(9,11 × 10⁻³¹)v<sub>max</sub>²", $"E<sub>k(max)</sub> = {Num(BlueEnergy, 3)} × 10⁻¹⁹ J", $"v<sub>max</sub> = {Num(BlueSpeed)} × 10⁵ m·s⁻¹" },
                Show = With(3, 0, "Only blue light shines now. The metal is the same, so the work function is the same."),
                Prove = With(0, 0, "Two groups of electrons cross the tube. The blue photons eject the faster ones.")
            });
            Questions.Add(redder = new Question
            {
                Number = "1.5", Concept = "Brighter red light", Marks = 2, Ask = "Only the intensity of the red light is increased. What effect does this have on the number of electrons ejected each second?",
                Options = new[]
                {
                    "It stays the same, because the energy of each red photon is still less than the work function", "It increases, because more red photons strike the plate each second",
                    "It increases, because the energy of each red photon increases", "It decreases, because the red photons get in the way of the other photons"
                },
                Why = "One electron takes the energy of one photon. A red photon can't free an electron, however many there are.",
                Slips =
                {
                    new Slip { Option = 1, Code = "intensity-frees-electrons", Help = "More photons do strike the plate. Can any one of them free an electron?" }, new Slip { Option = 2, Code = "intensity-sets-energy", Help = "The energy of a photon depends only on its frequency." },
                    new Slip { Option = 3, Code = "photons-block", Help = "Photons don't get in each other's way." }
                },
                Show = With(1, 1, "Only red light shines, at high intensity. Look at the plate when a red photon strikes it."),
                Prove = With(1, 1, "Many red photons strike the plate, but the ammeter shows 0,00 µA.")
            });
            Questions.Add(brighter = new Question
            {
                Number = "1.6", Concept = "Brighter blue light", Marks = 3, Ask = "The intensity of the blue light is increased, but its frequency stays the same. Choose every statement that is true.",
                Options = new[] { "The reading on the ammeter increases", "More electrons are ejected each second", "The maximum kinetic energy of the electrons stays the same", "The maximum speed of the electrons increases", "The work function of the metal decreases" },
                Rights = new[] { 0, 1, 2 },
                Why = "Higher intensity means more photons each second, so more electrons are ejected each second and the current is larger. The energy of each photon doesn't change.",
                Slips = { new Slip { Option = 3, Code = "intensity-sets-energy", Help = "The energy of each photon is hf. Has f changed?" }, new Slip { Option = 4, Code = "work-function-changes", Help = "The work function belongs to the metal, not to the light." } },
                Show = With(3, 1, "Only blue light shines, at high intensity. Count the photons and the electrons. Look at the speed of the electrons too."),
                Prove = With(3, 1, "Change between Normal and High on the Scene tab, and read the ammeter. The electrons don't move faster.")
            });
            Questions.Add(number = new Question
            {
                Number = "1.7", Concept = "Number of photons", Marks = 4, Unit = "× 10¹⁴ photons", Ask = $"With only the green light on, the ammeter shows a constant current of {i} µA. Calculate the minimum number of photons that strike the plate in 10 s.",
                Answer = () => Photons,
                Slips =
                {
                    new Slip { Code = "forgot-time", Value = () => Photons / 10, Help = "That is the number for one second. The question asks for 10 s." },
                    new Slip { Code = "micro", Value = () => current * 10 / Charge * 1e5, Help = "The current is in microampere: 1 µA = 10⁻⁶ A. Then type only the number in front of 10¹⁴." }
                },
                Working = () => new[] { $"q = IΔt = ({i} × 10⁻⁶)(10) = {Num(current * 10)} × 10⁻⁶ C", "n = Q / e", $"= {Num(current * 10)} × 10⁻⁶ ÷ (1,6 × 10⁻¹⁹) = {Num(Photons)} × 10¹⁴ electrons", $"One photon ejects one electron, so at least {Num(Photons)} × 10¹⁴ photons strike the plate." },
                Show = With(2, 0, "Follow one green photon. How many electrons does it eject?")
            });
        }
    }
}
