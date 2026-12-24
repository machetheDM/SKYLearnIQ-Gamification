using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>The standard hydrogen half-cell (B) with two partners (A): Fe³⁺, Fe²⁺ on platinum, and then an unknown metal X.</summary>
    public class HydrogenCell : ElectrochemGalvanic
    {
        const double Hours = 60, Load = 4.4;
        ElectrochemMetal x;
        LabChoice cell;
        Question reading, cathode, half, potential, order; bool looked;

        public override string Id => "exam-hydrogen-cell";
        public override string Title => "Reduction potentials from a hydrogen half-cell";
        public override string Aim => "The hydrogen half-cell is the reference for all others. Use it for iron ions, and to identify an unknown metal.";
        public override string[] Problem => new[]
        {
            "Thandi uses the standard hydrogen half-cell to find reduction potentials. It is half-cell B in both of her cells: hydrogen gas bubbles over platinum in a solution with H⁺(aq) ions.",
            "Cell 1: half-cell A is a platinum strip in a solution that contains Fe³⁺(aq) and Fe²⁺(aq) ions.",
            $"Cell 2: half-cell A is a strip of an unknown metal X in a solution with X²⁺(aq) ions. The initial emf of this cell is {Redox.Fixed(-x.Potential, 2)} V. While the cell works, the mass of strip X decreases.",
            "Both cells start under standard conditions. A small motor can be connected, so that a current flows."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 8", "NSC May/June 2023 P2, question 8" };
        public override string Model => "The voltmeter shows only the size of the emf. The change in the strips is drawn larger than it is. The round windows show particles about a hundred million times larger than they are, and far fewer of them.";
        public override string[] DataSheet => new[]
        {
            "E°<sub>cell</sub> = E°<sub>cathode</sub> − E°<sub>anode</sub>", "Zn²⁺ + 2e⁻ ⇌ Zn: −0,76 V", "Fe²⁺ + 2e⁻ ⇌ Fe: −0,44 V", "Cd²⁺ + 2e⁻ ⇌ Cd: −0,40 V", "Ni²⁺ + 2e⁻ ⇌ Ni: −0,27 V", "Sn²⁺ + 2e⁻ ⇌ Sn: −0,14 V",
            "2H⁺ + 2e⁻ ⇌ H₂: 0,00 V", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "Fe³⁺ + e⁻ ⇌ Fe²⁺: +0,77 V", "Pt²⁺ + 2e⁻ ⇌ Pt: +1,20 V"
        };

        bool First => cell.Index == 0;

        protected override void Build()
        {
            var known = ElectrochemMetal.Get(new[] { "Zn", "Cd", "Ni", "Fe" }[Random.Next(4)]);
            // The scene must not name X.
            x = new ElectrochemMetal { Name = known.Name, Symbol = known.Symbol, Ion = "X²⁺", Charge = 2, Potential = known.Potential, MolarMass = known.MolarMass, Colour = "AEB3B5", Solution = "DCECF4", Dot = "6F86A3" };
            left = Half(-1, "A", false); right = Half(1, "B", true); right.Sort = ElectrochemSort.Hydrogen;
            Rest();
            OnlyWhole.Add(Scene.Label("H₂ gas in", 2.1, 1.42, 0.5, 0.12)); OnlyWhole.Add(Scene.Label("Pt", 1.33, 0.42, -0.1, 0.11));
            cell = Choice("cell", "Cell", new[] { "Cell 1: iron ions", "Cell 2: metal X" }, () => { Fresh(); Freeze(() => 0, First ? "Cell 1: iron ions on platinum in half-cell A." : "Cell 2: metal X in half-cell A. Read the voltmeter.")(); });
            view.Options = new[] { "Whole cell", "Surface of A", "Surface of B" };
            Ask();
            Timeline(Hours, 6, "h", 1);
            SeeMeter = () => !First || reading.Closed;
            SeeWire = SeeBridge = () => !First || cathode.Closed;
            SeeLens = () => !First || cathode.Closed || looked;
            SeeElectrons = h => First ? half.Closed : half.Closed && potential.Closed;
            Fresh();
            Message = "Cell 1 is ready. Press Play to connect the motor.";
        }

        void Fresh()
        {
            left.Sort = First ? ElectrochemSort.IronIons : ElectrochemSort.Metal; left.Metal = First ? null : x;
            Prepare(Hours, First ? Load : 9);
        }
        /// <summary>For Show and Prove: changes the cell, but leaves the clock and the message alone.</summary>
        void Use(int i) { if (cell.Index == i) return; cell.Index = i; Fresh(); }

        protected override void Pose(double dt) => DrawCell(dt);

        void Ask()
        {
            string[] names = { "zinc", "iron", "cadmium", "nickel", "tin", "copper" };
            Questions.Add(reading = new Question
            {
                Number = "2.1", Concept = "Reading of cell 1", Marks = 1, Unit = "V", Within = 0, WithinAmount = 0.0051, Ask = "Write down the initial reading on the voltmeter for cell 1.",
                Answer = () => 0.77, Slips = { new Slip { Code = "wrong-iron-half-cell", Value = () => 0.44, Help = "Half-cell A has Fe³⁺ and Fe²⁺ ions, and no solid iron." }, new Slip { Code = "sign-of-emf", Value = () => -0.77, Help = "The emf of a working cell is positive." } },
                Working = () => new[] { "E° of the hydrogen half-cell is 0,00 V.", "E°<sub>cell</sub> = 0,77 − 0,00 = 0,77 V" },
                Show = Freeze(() => 0, "The solution in A contains two kinds of iron ions, and the strip is platinum. Find that half-reaction on the table.", () => { Use(0); Look(0); }),
                Prove = Freeze(() => 0, "The voltmeter shows 0,77 V: the reduction potential of the Fe³⁺, Fe²⁺ half-cell.", () => { Use(0); Look(0); })
            });
            Questions.Add(cathode = new Question
            {
                Number = "2.2", Concept = "The cathode of cell 1", Marks = 3, Ask = "Which electrode is the cathode of cell 1? Choose the full explanation, in terms of the relative strengths of the reducing agents.",
                Options = new[]
                {
                    "A: H₂ is a stronger reducing agent than Fe²⁺, and it will reduce Fe³⁺ to Fe²⁺", "A: Fe²⁺ is a stronger reducing agent than H₂, and it will reduce H⁺ to H₂",
                    "B: H₂ is a stronger reducing agent than Fe²⁺, and H₂ will be reduced", "B: Fe³⁺ is a weaker oxidising agent than H⁺, so H⁺ will be reduced"
                },
                Why = "The stronger reducing agent, H₂, is oxidised at the anode, B. Its electrons reduce Fe³⁺ at the cathode, A.",
                Slips =
                {
                    new Slip { Option = 1, Code = "reducing-strength", Help = "On the table, reducing agents are on the right of ⇌. The one with the lower E° is stronger." }, new Slip { Option = 2, Code = "reducing-agent-reduced", Help = "What happens to a reducing agent itself: is it oxidised or reduced?" },
                    new Slip { Option = 3, Code = "oxidising-strength", Help = "Compare +0,77 V with 0,00 V. Which ion takes electrons more easily?" }
                },
                Show = Run(() => 0, () => Hours * 0.6, "Watch the colour in beaker A. It fades while the yellow-brown Fe³⁺ ions are used up. Do they gain or lose electrons?", () => { Use(0); Look(0); }),
                Prove = Run(() => 0, () => Hours * 0.6, "Electrons flow from B to A. Reduction takes place at A, so A is the cathode.", () => { Use(0); Look(0); })
            });
            Questions.Add(half = new Question
            {
                Number = "2.3", Concept = "Half-reaction at electrode B", Marks = 2, Ask = "Which half-reaction takes place at electrode B in cell 1?",
                Options = new[] { "H₂ → 2H⁺ + 2e⁻", "2H⁺ + 2e⁻ → H₂", "H₂ ⇌ 2H⁺ + 2e⁻", "H₂ → H⁺ + e⁻", "Pt → Pt²⁺ + 2e⁻" },
                Why = "Hydrogen is oxidised. Each H₂ molecule loses two electrons and forms two H⁺ ions. The platinum does not react.",
                Slips =
                {
                    new Slip { Option = 1, Code = "table-direction", Help = "The table shows every half-reaction as a reduction. Is B the cathode?" }, new Slip { Option = 2, Code = "double-arrow", Help = "In a working cell the half-reaction goes one way. Markers take off a mark for a double arrow." },
                    new Slip { Option = 3, Code = "not-balanced", Help = "Count the hydrogen atoms on both sides." }, new Slip { Option = 4, Code = "platinum-reacts", Help = "Platinum is a very weak reducing agent. It only carries the electrons." }
                },
                Show = Run(() => 0, () => Hours * 0.6, "H₂ molecules reach the platinum, and ions leave. The electrons are hidden. Where do they go?", () => { looked = true; Use(0); Look(2); }),
                Prove = Run(() => 0, () => Hours * 0.6, "Each molecule leaves two electrons (yellow) in the platinum, and goes away as two H⁺ ions.", () => { Use(0); Look(2); })
            });
            Questions.Add(new Question
            {
                Number = "2.4", Concept = "Cell notation of cell 1", Marks = 3, Ask = "Choose the correct cell notation for cell 1.",
                Options = new[] { "Pt(s) | H₂(g) | H⁺(aq) || Fe³⁺(aq), Fe²⁺(aq) | Pt(s)", "Pt(s) | Fe²⁺(aq), Fe³⁺(aq) || H⁺(aq) | H₂(g) | Pt(s)", "Pt(s) | H₂(g) | H⁺(aq) || Fe³⁺(aq) | Fe²⁺(aq) | Fe(s)", "H₂(g) | H⁺(aq) || Fe³⁺(aq), Fe²⁺(aq)" },
                Why = "The anode is on the left. A comma separates Fe³⁺ and Fe²⁺, because both are in the same solution. Both electrodes are platinum.",
                Slips =
                {
                    new Slip { Option = 1, Code = "cathode-first", Help = "Which half-cell is the anode? It must be on the left." }, new Slip { Option = 2, Code = "wrong-electrode", Help = "What is the strip in half-cell A made of?" },
                    new Slip { Option = 3, Code = "platinum-missing", Help = "There is no solid metal in this notation. Which electrodes conduct the electrons?" }
                },
                Show = Freeze(() => 0, "Look at each half-cell. Which substances are solid, which are gases, and which are dissolved together?", () => { Use(0); Look(0); })
            });
            Questions.Add(new Question
            {
                Number = "2.5", Concept = "Reading of zero", Marks = 1, Ask = "After cell 1 has worked for a long time, the reading on the voltmeter is zero. Why?",
                Options = new[] { "The cell reaction has reached equilibrium", "The platinum electrodes have dissolved", "The salt bridge has no ions left", "All the electrons are used up" },
                Why = "At equilibrium the forward and the reverse reactions have the same rate, so there is no net flow of electrons. The emf is zero.",
                Show = Run(() => Hours * 0.55, () => Hours, "Watch the motor and the colour in A until the motor stops.", () => { Use(0); Look(0); }),
                Prove = Freeze(() => Hours, "The reading is 0,00 V. Almost all the Fe³⁺ ions have been reduced.", () => { Use(0); Look(0); })
            });
            Questions.Add(potential = new Question
            {
                Number = "2.6.1", Concept = "Reduction potential of X", Marks = 4, Unit = "V", Within = 0, WithinAmount = 0.0051, Ask = "Calculate the standard reduction potential of the half-cell X²⁺ | X in cell 2.",
                Answer = () => x.Potential,
                Slips = { new Slip { Code = "x-as-cathode", Value = () => -x.Potential, Help = "Strip X loses mass. Is X the cathode or the anode?" } },
                Working = () => new[] { "The mass of X decreases, so X is oxidised. X is the anode.", "E°<sub>cell</sub> = E°<sub>reduction</sub> − E°<sub>oxidation</sub>", $"{Redox.Fixed(-x.Potential, 2)} = 0,00 − E°<sub>X</sub>", $"E°<sub>X</sub> = {Redox.Fixed(x.Potential, 2)} V" },
                Show = Run(() => 0, () => Hours, "Read the voltmeter. Strip X gets thinner. Is X the anode or the cathode?", () => { Use(1); Look(0); }),
                Prove = Run(() => 0, () => Hours, "Atoms of X lose electrons, so X is the anode. Its reduction potential is lower than 0,00 V.", () => { Use(1); Look(1); })
            });
            Questions.Add(new Question
            {
                Number = "2.6.2", Concept = "Name of metal X", Marks = 1, Ask = "Use the table of standard reduction potentials. Which metal is X?", KeepOrder = true,
                Options = names, Right = Array.IndexOf(names, x.Name), Why = $"{ElectrochemText.Capital(x.Name)} has a standard reduction potential of {Redox.Fixed(x.Potential, 2)} V."
            });
            string[] right = { "X²⁺ ; H⁺ ; Fe³⁺", "Fe³⁺ ; H⁺ ; X²⁺", "H⁺ ; X²⁺ ; Fe³⁺", "X²⁺ ; Fe³⁺ ; H⁺" };
            Questions.Add(order = new Question
            {
                Number = "2.7", Concept = "Order of oxidising agents", Marks = 3, Ask = "Arrange the oxidising agents H⁺, Fe³⁺ and X²⁺ in order of INCREASING strength.",
                Options = right,
                Why = "Hydrogen reduces Fe³⁺, so Fe³⁺ is a stronger oxidising agent than H⁺. Metal X reduces H⁺, so H⁺ is stronger than X²⁺.",
                Slips =
                {
                    new Slip { Option = 1, Code = "decreasing-order", Help = "Increasing means that the weakest one comes first." }, new Slip { Option = 2, Code = "x-against-hydrogen", Help = "In cell 2, which ions gain electrons: X²⁺ or H⁺?" }, new Slip { Option = 3, Code = "iron-against-hydrogen", Help = "In cell 1, which ions gain electrons: Fe³⁺ or H⁺?" }
                },
                Show = Freeze(() => 0, "Change between cell 1 and cell 2. In each cell, which ion takes the electrons?", () => { Use(0); Look(0); })
            });
        }
    }
}
