using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A standard cell with a metal half-cell (P) and a chlorine half-cell with a platinum electrode (Q).</summary>
    public class ChlorineCell : ElectrochemGalvanic
    {
        const double High = 3;      // mol·dm⁻³ of chloride ions after more salt is added
        ElectrochemMetal m;
        LabChoice chloride; bool looked;
        Question flow, reduction, emf, change;

        public override string Id => "exam-chlorine-cell";
        public override string Title => "A cell with a chlorine electrode";
        public override string Aim => "A metal half-cell is joined to a chlorine half-cell. Find its notation, its half-reactions and its emf.";
        public override string[] Problem => new[]
        {
            $"Sipho sets up a standard galvanic cell. Half-cell P is a strip of {m.Name}, {m.Symbol}, in a solution that contains {m.Ion}(aq) ions.",
            "In half-cell Q, chlorine gas bubbles over a platinum electrode in a solution that contains Cl⁻(aq) ions. A salt bridge joins the two solutions.",
            "A voltmeter measures the emf of the cell. A small motor can also be connected between P and Q, so that a current flows."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 8", "NSC November 2019 P2, question 8", "NSC May/June 2019 P2, question 8" };
        public override string Model => "The voltmeter shows only the size of the emf. The change in the strips is drawn larger than it is. The round windows show particles about a hundred million times larger than they are, and far fewer of them. A real chlorine electrode must stand in a fume cupboard, because chlorine is poisonous.";
        public override string[] DataSheet => new[]
        {
            "E°<sub>cell</sub> = E°<sub>cathode</sub> − E°<sub>anode</sub>", "Zn²⁺ + 2e⁻ ⇌ Zn: −0,76 V", "Fe²⁺ + 2e⁻ ⇌ Fe: −0,44 V", "Ni²⁺ + 2e⁻ ⇌ Ni: −0,27 V",
            "2H⁺ + 2e⁻ ⇌ H₂: 0,00 V", "Pt²⁺ + 2e⁻ ⇌ Pt: +1,20 V", "Cl₂ + 2e⁻ ⇌ 2Cl⁻: +1,36 V"
        };

        protected override void Build()
        {
            m = ElectrochemMetal.Get(new[] { "Zn", "Ni", "Fe" }[Random.Next(3)]);
            left = Half(-1, "P", false); left.Sort = ElectrochemSort.Metal; left.Metal = m;
            right = Half(1, "Q", true); right.Sort = ElectrochemSort.Chlorine;
            Rest();
            OnlyWhole.Add(Scene.Label("Cl₂ gas in", 2.1, 1.42, 0.5, 0.12, "4D7C0F")); OnlyWhole.Add(Scene.Label("Pt", 1.33, 0.42, -0.1, 0.11));
            chloride = Choice("chloride", "Concentration of Cl⁻ in Q (mol·dm⁻³)", new[] { "1", Num(High) }, () => { Use(chloride.Index); if (emf.Closed && !change.Closed && chloride.Index == 1) Message = "The reading stays hidden until you have answered the last question."; });
            Ask();
            Timeline(40, 4, "h", 1);
            SeeMeter = () => emf.Closed && (chloride.Index == 0 || change.Closed);
            SeeWire = SeeBridge = () => flow.Closed;
            SeeLens = () => flow.Closed || looked;
            SeeElectrons = h => reduction.Closed;
            Prepare(40, 9);
            Message = "Press Play to connect the motor. Watch strip P for some hours.";
        }

        /// <summary>Changes the concentration of Cl⁻, but leaves the clock and the message alone.</summary>
        void Use(int i) { chloride.Index = i; right.Start = i == 0 ? 1 : High; Prepare(40, 9); }

        protected override void Pose(double dt) => DrawCell(dt);

        void Ask()
        {
            double answer = 1.36 - m.Potential;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define galvanic cell", Marks = 2, Ask = "What is a galvanic cell?",
                Options = new[] { "A cell in which chemical energy is converted to electrical energy", "A cell in which electrical energy is converted to chemical energy", "A cell in which two metals react with each other", "A cell that stores electrical energy in its solutions" },
                Why = "The redox reaction is spontaneous, and it drives the electrons through the motor.",
                Slips = { new Slip { Option = 1, Code = "electrolytic-cell", Help = "That is the definition of an electrolytic cell. Is there a battery in this circuit?" } },
                Show = Run(() => 0, () => 40, "There is no battery, but the motor turns. Where does the energy come from?", () => Look(0))
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Standard conditions", Marks = 3, Ask = "This cell works under standard conditions. Choose every condition that is needed.",
                Options = new[] { "A temperature of 25 °C", "A pressure of 101,3 kPa for the gas", "A concentration of 1 mol·dm⁻³ for each electrolyte", "A temperature of 0 °C", "Electrodes with the same mass", "A volume of 1 dm³ for each solution" },
                Rights = new[] { 0, 1, 2 },
                Why = "Standard conditions are 25 °C (298 K), 101,3 kPa (1 atm) and 1 mol·dm⁻³. The size of the electrodes and beakers does not matter.",
                Slips = { new Slip { Option = 3, Code = "stp-temperature", Help = "0 °C belongs to STP, which is used for gas volumes. Cells use another temperature." }, new Slip { Option = 4, Code = "electrode-size", Help = "The size of an electrode does not change the emf." }, new Slip { Option = 5, Code = "volume-for-concentration", Help = "The emf depends on the concentration, not on the volume." } }
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Electron flow", Marks = 1, Ask = "In which direction do electrons flow in this cell?",
                Options = new[] { "From P to Q through the wires", "From Q to P through the wires", "From P to Q through the salt bridge", "From Q to P through the salt bridge" },
                Why = $"{ElectrochemText.Capital(m.Name)} has a lower reduction potential than chlorine, so {m.Name} is oxidised. P is the anode, and electrons leave it through the wire.",
                Slips = { new Slip { Option = 1, Code = "flow-reversed", Help = "Which substance loses electrons?" }, new Slip { Option = 2, Code = "electrons-in-bridge", Help = "Only ions move in the salt bridge." }, new Slip { Option = 3, Code = "electrons-in-bridge", Help = "Only ions move in the salt bridge." } },
                Show = Run(() => 0, () => 40, "Watch the mass of strip P. Do its atoms lose electrons, or do its ions gain electrons?", () => Look(0)),
                Prove = Run(() => 0, () => 40, "The yellow dots are electrons. They leave P, turn the motor and go to Q.", () => Look(0))
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Cell notation", Marks = 3, Ask = "Choose the correct cell notation for this cell.",
                Options = new[]
                {
                    $"{m.Symbol}(s) | {m.Ion}(aq) || Cl₂(g) | Cl⁻(aq) | Pt(s)", $"Pt(s) | Cl⁻(aq) | Cl₂(g) || {m.Ion}(aq) | {m.Symbol}(s)", $"{m.Symbol}(s) | {m.Ion}(aq) || Cl₂(g) | Cl⁻(aq)", $"{m.Ion}(aq) | {m.Symbol}(s) || Cl⁻(aq) | Cl₂(g) | Pt(s)"
                },
                Why = "The anode is on the left and the cathode on the right. Each side is written in the order of the reaction: reactant, then product. Platinum is the electrode in Q, so it must be there.",
                Slips =
                {
                    new Slip { Option = 1, Code = "cathode-first", Help = "Which half-cell must be on the left: the anode or the cathode?" }, new Slip { Option = 2, Code = "platinum-missing", Help = "Neither chlorine gas nor Cl⁻(aq) can be a solid electrode. What is missing?" },
                    new Slip { Option = 3, Code = "order-in-half-cell", Help = "Write the reactant first in each half-cell, and then the product." }
                },
                Show = Freeze(() => 0, "Name every substance from left to right: strip P, the solution, the bridge, and everything in half-cell Q.", () => Look(0))
            });
            Questions.Add(reduction = new Question
            {
                Number = "1.5", Concept = "Reduction half-reaction", Marks = 2, Ask = "Which equation shows the reduction half-reaction in this cell, as you must write it in the exam?",
                Options = new[] { "Cl₂ + 2e⁻ → 2Cl⁻", "Cl₂ + 2e⁻ ⇌ 2Cl⁻", "2Cl⁻ → Cl₂ + 2e⁻", m.Reduction, "Cl₂ + e⁻ → Cl⁻" },
                Why = "Reduction is a gain of electrons. Each chlorine molecule gains two electrons and forms two chloride ions.",
                Slips =
                {
                    new Slip { Option = 1, Code = "double-arrow", Help = "The table uses ⇌. In a working cell the half-reaction goes one way, and markers take off a mark for a double arrow." }, new Slip { Option = 2, Code = "oxidation-for-reduction", Help = "Here the electrons are lost. Reduction is a gain of electrons." },
                    new Slip { Option = 3, Code = "wrong-half-cell", Help = $"Strip P gets thinner. Are {m.Ion} ions used up there, or formed?" }, new Slip { Option = 4, Code = "not-balanced", Help = "Count the chlorine atoms on both sides." }
                },
                Show = Run(() => 0, () => 40, "Molecules arrive at the platinum and ions leave it. The electrons are hidden. How many are needed?", () => { looked = true; Look(2); }),
                Prove = Run(() => 0, () => 40, "Two electrons (yellow) come through the platinum to each Cl₂ molecule. Two Cl⁻ ions leave.", () => Look(2))
            });
            Questions.Add(emf = new Question
            {
                Number = "1.6", Concept = "Initial emf", Marks = 4, Unit = "V", Within = 0, WithinAmount = 0.0051, Ask = "Calculate the initial emf of this cell.",
                Answer = () => answer,
                Slips =
                {
                    new Slip { Code = "sign-lost", Value = () => 1.36 + m.Potential, Help = "You subtract a negative number. What happens to its sign?" }, new Slip { Code = "anode-minus-cathode", Value = () => -answer, Help = "The emf of a working cell is positive. Which electrode is the cathode?" },
                    new Slip { Code = "potential-doubled", Value = () => 2 * 1.36 - m.Potential, Help = "Never multiply a reduction potential, even if you multiply the half-reaction." }
                },
                Working = () => new[] { "E°<sub>cell</sub> = E°<sub>reduction</sub> − E°<sub>oxidation</sub>", $"= 1,36 − {ElectrochemText.Volts(m.Potential)}", $"= {Redox.Fixed(answer, 2)} V" },
                Show = Freeze(() => 0, $"Find the half-reactions of {m.Name} and chlorine on the table. Which one is the cathode?", () => { Use(0); Look(0); }),
                Prove = Freeze(() => 0, $"The cell is fresh, and the voltmeter shows {Redox.Fixed(answer, 2)} V.", () => { Use(0); Look(0); })
            });
            Questions.Add(change = new Question
            {
                Number = "1.7", Concept = "More chloride ions", Marks = 3, Ask = "More sodium chloride is dissolved in half-cell Q, so that the concentration of the Cl⁻ ions increases. What happens to the initial reading on the voltmeter, and why?",
                Options = new[]
                {
                    "It decreases: the reverse reaction, 2Cl⁻ → Cl₂ + 2e⁻, is favoured", "It increases: the forward reaction, Cl₂ + 2e⁻ → 2Cl⁻, is favoured", "It increases: there are more ions, so the solution conducts better", "It stays the same: E° values are constant"
                },
                Why = "Cl₂ + 2e⁻ ⇌ 2Cl⁻. Extra Cl⁻ favours the reverse reaction, so chlorine is reduced less easily and the emf decreases.",
                Slips =
                {
                    new Slip { Option = 1, Code = "le-chatelier-direction", Help = "Is Cl⁻ a reactant or a product of the reduction?" }, new Slip { Option = 2, Code = "conduction-for-emf", Help = "The emf does not depend on how well the solution conducts." },
                    new Slip { Option = 3, Code = "standard-values-only", Help = "E° values are only for 1 mol·dm⁻³. The concentration is no longer standard." }
                },
                Show = Freeze(() => 0, "There are more green Cl⁻ ions at the platinum now. Cl₂ + 2e⁻ ⇌ 2Cl⁻: does that help the reduction, or work against it?", () => { Use(1); Look(2); }),
                Prove = Freeze(() => 0, $"With {Num(High)} mol·dm⁻³ of Cl⁻ the reading is lower than {Redox.Fixed(answer, 2)} V. Change the concentration to compare.", () => { Use(1); Look(0); })
            });
            flow = Questions[2];
        }
    }
}
