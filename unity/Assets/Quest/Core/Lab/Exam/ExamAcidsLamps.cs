using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Three acid solutions, each with its own lamp. The lamps show how many ions there are, and the lenses show how far
    /// each acid is ionised. The lamps stay covered until the learner has predicted which one is brightest.
    /// </summary>
    public class ExamAcidsLamps : AcidsProblem
    {
        const double Volts = 6, LampOhms = 20, Cell = 0.02;      // V, Ω, cm⁻¹: large plates close together
        static readonly double[] amounts = { 0.1, 0.08, 0.12, 0.05 };
        double c, phB;
        double IonsB => Math.Pow(10, -phB);
        double Ka => IonsB * IonsB / (c - IonsB);

        readonly Prop[] beakers = new Prop[3], lamps = new Prop[3]; readonly Shape[] halos = new Shape[3]; readonly AcidsDrop[] lenses = new AcidsDrop[3]; readonly Sign[] marks = new Sign[3];
        Question bright;

        public override string Id => "exam-acids-lamps";
        public override string Title => "Three acids and three lamps";
        public override string Aim => "Compare a strong and a weak acid. Keep strong apart from concentrated, and calculate Kₐ from a pH.";
        public override string[] Problem => new[]
        {
            "Zinhle has three acid solutions at 25 °C, all with the same volume:",
            $"A: hydrochloric acid, HCl(aq), {Num(c)} mol·dm⁻³. B: ethanoic acid, CH<sub>3</sub>COOH(aq), {Num(c)} mol·dm⁻³. C: ethanoic acid, CH<sub>3</sub>COOH(aq), {Num(10 * c)} mol·dm⁻³.",
            "She puts two carbon rods in each solution. Each pair of rods is connected in series with a lamp, and the three lamps are the same. They are connected to the same power supply.",
            $"She measures the pH of solution B: it is {Fix(phB, 2)}. Ethanoic acid ionises in water: CH<sub>3</sub>COOH(aq) + H<sub>2</sub>O(l) ⇌ CH<sub>3</sub>COO<sup>−</sup>(aq) + H<sub>3</sub>O<sup>+</sup>(aq)"
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 7.3", "NSC May/June 2023 P2, question 7.1", "NSC May/June 2022 P2, question 7.1", "NSC November 2021 P2, question 7.1" };
        public override string Model => "The lenses leave out the water, and they show ethanoic acid ions too often: in solution B only about 1 in every 75 molecules is ionised. The power supply gives alternating current, so hardly any gas forms at the rods.";
        public override string[] DataSheet => new[] { "pH = −log[H<sub>3</sub>O<sup>+</sup>]", "K<sub>a</sub> = [H<sub>3</sub>O<sup>+</sup>][CH<sub>3</sub>COO<sup>−</sup>]/[CH<sub>3</sub>COOH]", "c = n/V" };

        double IonsIn(int i) => i == 0 ? c : Math.Pow(10, -AcidBase.PH(0, 0, new AcidBase.Weak(i == 1 ? c : 10 * c, 0, AcidBase.Ethanoic)));
        /// <summary>The share of the lamp's full power. The solution and the lamp are in series. H⁺ 350, Cl⁻ 76, CH₃COO⁻ 41 S·cm²·mol⁻¹.</summary>
        double Power(int i) { double ohms = Cell / (IonsIn(i) / 1000 * (350 + (i == 0 ? 76 : 41))), share = LampOhms / (LampOhms + ohms); return share * share; }

        protected override void Build()
        {
            c = amounts[Random.Next(amounts.Length)]; phB = Math.Round(AcidBase.PH(0, 0, new AcidBase.Weak(c, 0, AcidBase.Ethanoic)), 2);
            Scene.Look(0, 2.55, 0, 10.6, 0, 8);
            var supply = Scene.Add("PowerSupply", -2.75, 0, 1.9); Scene.Display(supply, "Display", 0.24, "8CF5B0").Text = $"{Num(Volts)} V ~";
            const double red = 1.05, black = 0.8;
            Scene.Shape("DC2626").Tube(new[] { new V3(-3.35, 0.05, red), new V3(3.1, 0.05, red) }, 0.035, 8); Scene.Shape("1F2937").Tube(new[] { new V3(-3.35, 0.05, black), new V3(3.1, 0.05, black) }, 0.035, 8);
            Scene.Cable(supply.Anchor("Plus"), new V3(-3.3, 0.05, red), "DC2626", 0.05); Scene.Cable(supply.Anchor("Minus"), new V3(-2.9, 0.05, black), "1F2937", 0.05);
            string[] names = { $"A: HCl\n{Num(c)} mol·dm⁻³", $"B: CH₃COOH\n{Num(c)} mol·dm⁻³", $"C: CH₃COOH\n{Num(10 * c)} mol·dm⁻³" };
            for (int i = 0; i < 3; i++)
            {
                double x = (i - 1) * 2.25;
                beakers[i] = Scene.Add("Beaker", x - 0.42, 0, -0.2); beakers[i].Tap = "play"; beakers[i].Liquid.Volume = 200; beakers[i].Liquid.Colour = "D6ECF5"; beakers[i].Liquid.Alpha = 0.6;
                var rods = Scene.Add("ElectrodePair", x - 0.42, 0.99, -0.2);
                lamps[i] = Scene.Add("Lamp", x + 0.55, 0, -0.05); lamps[i].Tap = "play";
                halos[i] = Scene.Shape("FFE27A", 0.5, true).Ball(0.26); halos[i].At = lamps[i].Place(new V3(0, 0.62, 0));
                Scene.Cable(rods.Anchor("B"), lamps[i].Anchor("A"), "DC2626", 0.12); Scene.Cable(lamps[i].Anchor("B"), new V3(x + 1.02, 0.07, red), "DC2626", 0.03); Scene.Cable(rods.Anchor("A"), new V3(x - 0.9, 0.07, black), "1F2937", 0.1);
                Scene.Label(names[i], x, 0.12, -1.0, 0.19, i == 0 ? "B91C1C" : "1D4ED8");
                marks[i] = Scene.Label("?", x + 0.55, 1.35, -0.05, 0.4, "1D4ED8");
                lenses[i] = new AcidsDrop(Scene, x, 3.95, 0.6, 180, 1.0);
            }
            Ask();
            Story((3, "Three solutions", "The three lenses show one drop of each solution. The water is left out. The switch is still open. Press Play."),
                (3.5, "Close the switch", "The switch is closed. If a lamp has a ? above it, first predict in question 1.2 which lamp is the brightest."),
                (2, "Compare", "Compare the three lamps with the number of ions in the three lenses."));
        }

        protected override void Pose(double dt)
        {
            Scene.Dots.Clear(); double on = Part(1, 0.1, 0.35);
            for (int i = 0; i < 3; i++)
            {
                double glow = bright.Closed ? on * Math.Min(1, 1.1 * Power(i)) : 0;
                lamps[i]["Filament"].Glow = glow * 3; lamps[i]["Filament"].Colour = Mix("8A6A3A", "FFE9A8", Math.Min(1, glow * 1.8));
                halos[i].Visible = glow > 0.02; halos[i].Alpha = 0.1 + 0.6 * glow; double size = 0.7 + 0.75 * glow; halos[i].Scale = new V3(size, size, size);
                marks[i].Visible = !bright.Closed && on > 0;
            }
            lenses[0].Set(("H₃O⁺", 10), ("Cl⁻", 10)); lenses[1].Set(("CH₃COOH", 3), ("CH₃COO⁻", 1), ("H₃O⁺", 1)); lenses[2].Set(("CH₃COOH", 27), ("CH₃COO⁻", 3), ("H₃O⁺", 3));
            foreach (var l in lenses) l.Step(dt);
            Tell();
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Electrolyte", Marks = 2, Ask = "All three solutions conduct electricity, because both acids are electrolytes. Define the term electrolyte.",
                Options = new[] { "A substance that dissolves in water to give a solution that conducts electricity", "A substance with free electrons that can move through a solution", "A solid that conducts electricity", "A substance that ionises completely in water" },
                Why = "The solution conducts because it contains ions that can move. A weak electrolyte forms only a few ions, but it is still an electrolyte.",
                Slips = { new Slip { Option = 1, Code = "electrons-in-solution", Help = "In a solution the charge is carried by ions, not by free electrons." }, new Slip { Option = 3, Code = "electrolyte-is-strong", Help = "That is a strong electrolyte only." } }
            });
            Questions.Add(bright = new Question
            {
                Number = "1.2", Concept = "The brightest lamp", Marks = 3, Ask = "Zinhle closes the switch. Which lamp is the brightest?",
                Options = new[] { "The lamp of A, because its solution has the highest concentration of ions", "The lamp of C, because its solution has the highest concentration of acid", "The lamps of A and B are equally bright and brighter than C, because their acids have the same concentration", "All three are equally bright, because all three are acids" },
                Why = "The ions carry the charge. HCl ionises completely, so A has far more ions in each dm³ than B or C.",
                Slips = { new Slip { Option = 1, Code = "concentration-means-ions", Help = "C has the most molecules, but molecules carry no charge. Count the ions." }, new Slip { Option = 2, Code = "same-c-same-ions", Help = "A and B have the same concentration of acid. Do they have the same number of ions?" } },
                Show = See(0, 0.5, "Count only the ions in each lens. Molecules of CH₃COOH have no charge."),
                Prove = Watch(1, 2, "Now the lamps are on. More ions in each dm³ means a larger current.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Weak but concentrated", Marks = 2, Ask = "Which description of solution C is correct?",
                Options = new[] { "A concentrated solution of a weak acid", "A concentrated solution of a strong acid", "A dilute solution of a weak acid", "A dilute solution of a strong acid" },
                Why = "It holds many moles of acid in each dm³, so it is concentrated. Only a few of the molecules are ionised, so the acid is weak.",
                Slips = { new Slip { Option = 1, Code = "concentrated-is-strong", Help = "Strong means that all the molecules ionise. Look at the molecules in lens C." }, new Slip { Option = 2, Code = "weak-is-dilute", Help = "Compare the number of particles in lenses B and C." } },
                Show = See(0, 0.5, "Ask two things about lens C. How many acid particles are there? How many of them have ionised?")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "pH of the strong acid", Marks = 2, Ask = "Calculate the pH of solution A.",
                Why = "HCl ionises completely, so the concentration of H<sub>3</sub>O<sup>+</sup> equals the concentration of the acid.",
                Answer = () => -Math.Log10(c), Within = 0.004, WithinAmount = 0.011,
                Slips = { new Slip { Code = "minus-forgotten", Value = () => Math.Log10(c), Help = "The formula has a minus sign." }, new Slip { Code = "natural-log", Value = () => -Math.Log(c), Help = "Use the log key (base 10), not ln." } },
                Working = () => new[] { $"[H<sub>3</sub>O<sup>+</sup>] = {Num(c)} mol·dm⁻³", "pH = −log[H<sub>3</sub>O<sup>+</sup>]", $"pH = −log({Num(c)}) = {Num(-Math.Log10(c))}" },
                Show = See(0, 0.5, "Look at lens A. Is there any HCl left that has not ionised?")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Hydronium ions in the weak acid", Marks = 2, Unit = "mol·dm⁻³", Ask = "Use the pH of solution B to calculate the concentration of its H<sub>3</sub>O<sup>+</sup> ions.",
                Why = "This is much less than the concentration of the acid, because the acid is weak.",
                Answer = () => IonsB, Within = 0.03,
                Slips = { new Slip { Code = "acid-concentration", Value = () => c, Help = "Ethanoic acid is weak: only some of it ionises. Use the pH." } },
                Working = () => new[] { "pH = −log[H<sub>3</sub>O<sup>+</sup>]", $"[H<sub>3</sub>O<sup>+</sup>] = 10<sup>−{Fix(phB, 2)}</sup> = {Sci(IonsB)} mol·dm⁻³" }
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Ka of ethanoic acid", Marks = 4, Ask = "Calculate the value of K<sub>a</sub> for ethanoic acid at 25 °C.",
                Why = "K<sub>a</sub> is much smaller than 1. That is another sign that the acid is weak.",
                Answer = () => Ka, Within = 0.05,
                Slips = { new Slip { Code = "not-squared", Value = () => IonsB / c, Help = "There are two ions on top: H₃O⁺ and CH₃COO⁻. Multiply their concentrations." }, new Slip { Code = "ka-upside-down", Value = () => (c - IonsB) / (IonsB * IonsB), Help = "The products go on top." } },
                Working = () => new[]
                {
                    $"[CH<sub>3</sub>COO<sup>−</sup>] = [H<sub>3</sub>O<sup>+</sup>] = {Sci(IonsB)} mol·dm⁻³", $"[CH<sub>3</sub>COOH] = {Num(c)} − {Sci(IonsB)} = {Num(c - IonsB, 4)} mol·dm⁻³",
                    "K<sub>a</sub> = [H<sub>3</sub>O<sup>+</sup>][CH<sub>3</sub>COO<sup>−</sup>]/[CH<sub>3</sub>COOH]", $"K<sub>a</sub> = ({Sci(IonsB)})²/{Num(c - IonsB, 4)} = {Sci(Ka)}"
                },
                Show = See(0, 0.5, "Look at lens B. For each H₃O⁺ ion there is one CH₃COO⁻ ion.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Ka and concentration", Marks = 2, Ask = "How does K<sub>a</sub> of ethanoic acid in solution C compare with K<sub>a</sub> in solution B?",
                Options = new[] { "It is the same, because both solutions are at the same temperature", "It is larger, because the acid in C is more concentrated", "It is smaller, because a smaller part of the acid in C is ionised", "It is ten times as large, because the concentration is ten times as large" },
                Why = "K<sub>a</sub> is an equilibrium constant. Only a change in temperature changes it.",
                Slips = { new Slip { Option = 1, Code = "k-depends-on-c", Help = "What is the only thing that changes an equilibrium constant?" }, new Slip { Option = 2, Code = "k-depends-on-c", Help = "A smaller part is ionised, but the constant does not change. What is the only thing that changes it?" }, new Slip { Option = 3, Code = "k-depends-on-c", Help = "What is the only thing that changes an equilibrium constant?" } }
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Base needed for a weak acid", Marks = 2, Ask = "Zinhle neutralises 25 cm³ of A and 25 cm³ of B with the same sodium hydroxide solution, NaOH(aq). How do the volumes of NaOH that she needs compare?",
                Options = new[] { "They are equal, because both samples can give the same number of moles of protons", "A needs more, because it has more H<sub>3</sub>O<sup>+</sup> ions", "B needs more, because its pH is higher", "B needs none, because it is a weak acid" },
                Why = "n = cV is the same for both. As OH⁻ takes H₃O⁺ ions away, more CH₃COOH molecules ionise, until all of them have reacted.",
                Slips = { new Slip { Option = 1, Code = "weak-means-less-base", Help = "What do the other CH₃COOH molecules do when OH⁻ takes the H₃O⁺ ions away?" } }
            });
        }
    }
}
