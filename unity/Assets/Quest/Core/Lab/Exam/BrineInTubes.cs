using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Concentrated sodium chloride solution, carbon electrodes, and the gases collected in two measuring tubes.</summary>
    public class BrineInTubes : ElectrochemElectrolysis
    {
        const double Molar = 24;                // dm³·mol⁻¹
        double volume, minutes;                 // cm³ of hydrogen at the end
        Shape[] water = new Shape[2], gas = new Shape[2]; Emitter[] bubbles = new Emitter[2];
        Question anode, oxidation, reduction, sodium, net, ph, number;

        double Moles => volume / 1000 / Molar;
        double Electrons => 2 * Moles * 6.02e23;
        string A => LeftIsAnode ? "P" : "Q"; string C => LeftIsAnode ? "Q" : "P";

        public override string Id => "exam-brine-electrolysis";
        public override string Title => "Two gases from salt water";
        public override string Aim => "Explain the products when concentrated sodium chloride solution is electrolysed, and use the volume of a gas.";
        public override string[] Problem => new[]
        {
            "A concentrated solution of sodium chloride, NaCl(aq), is electrolysed. P and Q are carbon electrodes. A tube full of the solution is over each electrode, so that the gases can be collected.",
            "A gas forms at P and a different gas forms at Q.",
            $"After {Num(minutes)} minutes, {Num(volume)} cm³ of gas has collected at electrode {C}. One mole of gas has a volume of 24 dm³ under these conditions."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P2, question 9", "NSC November 2024 P2, question 9.2", "NSC May/June 2022 P2, question 9" };
        public override string Model => "Both gases are collected without loss. In a real cell some chlorine dissolves and reacts with the hydroxide ions, and a little oxygen forms. Chlorine is poisonous, so do this only in a fume cupboard. The round windows show particles about a hundred million times larger than they are.";
        public override string[] DataSheet => new[] { "n = V / V<sub>m</sub>", "n = N / N<sub>A</sub>", "N<sub>A</sub> = 6,02 × 10²³ mol⁻¹", "Na⁺ + e⁻ ⇌ Na: −2,71 V", "2H₂O + 2e⁻ ⇌ H₂ + 2OH⁻: −0,83 V", "O₂ + 4H⁺ + 4e⁻ ⇌ 2H₂O: +1,23 V", "Cl₂ + 2e⁻ ⇌ 2Cl⁻: +1,36 V" };

        protected override void Build()
        {
            LeftIsAnode = Random.Next(2) == 0; volume = new[] { 18, 24, 30, 36 }[Random.Next(4)]; minutes = Random.Next(8, 16); Current = 2 * Moles * Redox.Faraday / (minutes * 60);
            var tubes = Scene.Add("ElectrochemTubes");
            var trough = Scene.Block("CFE6F0", 0.32); trough.At = new V3(0, 0.445, 0); trough.Scale = new V3(1.92, 0.79, 0.77);
            for (int i = 0; i < 2; i++)
            {
                double x = i == 0 ? -0.55 : 0.55; var outline = new[] { (0.0, 0.0), (0.139, 0.0), (0.139, 1.0), (0.0, 1.0) };
                water[i] = Scene.Shape("A9D3E6", 0.5).Spin(outline, 20); water[i].At = new V3(x, 1.24, 0); gas[i] = Scene.Shape("F4F8FA", 0.25).Spin(outline, 20);
                bubbles[i] = Scene.Emit(new Emitter { At = new V3(x, 0.98, 0), Size = 0.018, Life = 3, Spread = 0.07, Speed = new V3(0, 0.6, 0), Alpha = 0.8 });
            }
            LookX = 0.18; Equip(new V3(1.98, 0, -0.1), new V3(-0.6, 0.8, -0.05), new V3(0.6, 0.8, -0.05), "P", "Q", new V3(1.72, 2.45, -0.1), 1.6);
            LeftPole.At = new V3(-0.85, 0.06, -0.75); RightPole.At = new V3(0.85, 0.06, -0.75);
            Scene.Label("P", -0.55, 2.86, 0, 0.19, "1D4ED8"); Scene.Label("Q", 0.55, 2.86, 0, 0.19, "1D4ED8"); OnlyWhole.Add(Scene.Label("NaCl(aq)", 0, 0.52, -0.5, 0.13));
            LeftClip = tubes.Anchor("Left"); RightClip = tubes.Anchor("Right");
            LiquidLow = new V3(-0.42, 0.62, -0.32); LiquidHigh = new V3(0.42, 1.15, 0.2); Movers.Add(("7C6BC4", 1)); Movers.Add((ElectrochemChange.Chlorine, -1));
            LeftLens.Metal = RightLens.Metal = "4A4E53";
            AnodeLens.Changes = new[] { ElectrochemChange.IonsToGas("Cl₂", "Cl⁻", ElectrochemChange.Chlorine) }; CathodeLens.Changes = new[] { ElectrochemChange.WaterToHydrogen() };
            AnodeLens.Waiting.Add((ElectrochemChange.Chlorine, 0.075, 6)); AnodeLens.Waiting.Add(("7C6BC4", 0.06, 2)); CathodeLens.Waiting.Add(("7C6BC4", 0.06, 5)); CathodeLens.Waiting.Add((ElectrochemChange.Chlorine, 0.075, 2));
            Ask();
            SeePoles = SeeWire = () => anode.Closed; SeeIons = () => anode.Closed; SeeAnode = () => oxidation.Closed; SeeCathode = () => reduction.Closed; SeeCurrent = () => number.Closed;
            Timeline(minutes, minutes / 10, "min", 1);
            Read($"Gas at {C}", () => Num(volume * Now / minutes, 1) + " cm³");
            // For 1 dm³ of solution, well mixed.
            ReadAfter(ph, "pH", () => Redox.Fixed(14 + Math.Log10(1e-7 + 2 * Moles * Now / minutes), 1));
            Message = "Press Play, and watch the gases collect in the tubes.";
        }

        protected override void Pose(double dt)
        {
            double level = 2.5 - volume * 0.03 * Now / minutes;
            for (int i = 0; i < 2; i++)
            {
                double x = i == 0 ? -0.55 : 0.55; bool chlorine = i == 0 == LeftIsAnode;
                water[i].Scale = new V3(1, level - 1.24, 1); gas[i].At = new V3(x, level, 0); gas[i].Scale = new V3(1, Math.Max(0.001, 2.5 - level), 1); gas[i].Visible = Now > 0;
                gas[i].Colour = chlorine && oxidation.Closed ? "C9D968" : "F4F8FA"; gas[i].Alpha = chlorine && oxidation.Closed ? 0.6 : 0.25;
                bubbles[i].Rate = Playing ? 26 : 0; bubbles[i].Ceiling = level; bubbles[i].Colour = chlorine && oxidation.Closed ? "D7E48A" : "FFFFFF";
            }
            DrawCircuit(dt, LeftIsAnode ? "← Cl⁻    Na⁺ →" : "← Na⁺    Cl⁻ →", 0.06);
        }

        void Ask()
        {
            string redox = "2Cl⁻ → Cl₂ + 2e⁻", water = "2H₂O + 2e⁻ → H₂ + 2OH⁻";
            Questions.Add(anode = new Question
            {
                Number = "1.1", Concept = "Which electrode is the anode", Marks = 2, Ask = "Which electrode is the anode? Choose the answer with the right reason.",
                Options = new[] { $"{A}: it is on the positive terminal, so oxidation takes place there", $"{C}: it is on the negative terminal, so oxidation takes place there", $"{A}: it is on the positive terminal, so reduction takes place there", $"{C}: positive ions move to it" },
                Why = "The positive terminal pulls electrons away from its electrode. Substances lose electrons there, and that is oxidation.",
                Slips = { new Slip { Option = 1, Code = "galvanic-sign", Help = "In a galvanic cell the anode is negative. Here the power supply decides. Which terminal takes electrons away?" }, new Slip { Option = 2, Code = "reduction-at-anode", Help = "Which process takes place at every anode?" }, new Slip { Option = 3, Code = "cation-anode", Help = "Positive ions are cations. To which electrode do cations move?" } },
                Show = Freeze(() => 0, "Follow each wire from the power supply to its electrode. Which one is on the + terminal?", () => Look(0)),
                Prove = Run(() => 0, () => End, $"Electrons (yellow) leave {A} and go to the positive terminal. So {A} is the anode.", () => Look(0))
            });
            Questions.Add(oxidation = new Question
            {
                Number = "1.2", Concept = "Oxidation half-reaction", Marks = 2, Ask = "Write down the oxidation half-reaction.",
                Options = new[] { redox, "Cl₂ + 2e⁻ → 2Cl⁻", "2Cl⁻ ⇌ Cl₂ + 2e⁻", "Na → Na⁺ + e⁻", "2Cl⁻ + 2e⁻ → Cl₂" }, Why = "The solution is concentrated, so there are many Cl⁻ ions. They are oxidised to chlorine gas.",
                Slips =
                {
                    new Slip { Option = 1, Code = "table-direction", Help = "This half-reaction gains electrons. Is that oxidation?" }, new Slip { Option = 2, Code = "double-arrow", Help = "The reaction goes one way here. Markers take off a mark for a double arrow." },
                    new Slip { Option = 3, Code = "not-present", Help = "Is there any sodium metal in the solution?" }, new Slip { Option = 4, Code = "electron-side", Help = "Check the charges: −4 on the left and 0 on the right." }
                },
                Show = Freeze(() => 0, $"This is the surface of electrode {A}. Which of the ions in the solution can lose electrons?", LookAtAnode),
                Prove = Run(() => 0, () => End, "Two Cl⁻ ions leave two electrons behind, and form one Cl₂ molecule.", LookAtAnode)
            });
            Questions.Add(reduction = new Question
            {
                Number = "1.3", Concept = "Reduction half-reaction", Marks = 2, Ask = $"Write down the half-reaction that takes place at electrode {C}.",
                Options = new[] { water, "Na⁺ + e⁻ → Na", "2H₂O → O₂ + 4H⁺ + 4e⁻", "2H₂O + 2e⁻ ⇌ H₂ + 2OH⁻", "H₂ + 2OH⁻ → 2H₂O + 2e⁻" }, Why = "Water molecules are reduced. Hydrogen gas forms, and OH⁻ ions stay in the solution.",
                Slips =
                {
                    new Slip { Option = 1, Code = "sodium-reduced", Help = "A gas forms at this electrode. Is sodium a gas?" }, new Slip { Option = 2, Code = "oxidation-at-cathode", Help = "This half-reaction loses electrons. Is that reduction?" },
                    new Slip { Option = 3, Code = "double-arrow", Help = "The reaction goes one way here. Markers take off a mark for a double arrow." }, new Slip { Option = 4, Code = "table-direction", Help = "At a cathode the electrons are on the left of the arrow." }
                },
                Show = Freeze(() => 0, $"This is the surface of electrode {C}, with Na⁺ ions near it. There is something else too: the water itself.", LookAtCathode),
                Prove = Run(() => 0, () => End, "Two water molecules take two electrons. One H₂ molecule goes up, and two OH⁻ ions stay behind.", LookAtCathode)
            });
            Questions.Add(sodium = new Question
            {
                Number = "1.4", Concept = "Why no sodium forms", Marks = 2, Ask = $"Explain why sodium does not form at electrode {C}, in terms of the relative strengths of the oxidising agents.",
                Options = new[] { "H₂O is a stronger oxidising agent than Na⁺, so water is reduced", "Na⁺ is a stronger oxidising agent than H₂O, so water is reduced", "H₂O is a stronger reducing agent than Na⁺, so water is reduced", "Na⁺ is a weaker reducing agent than H₂O, so sodium dissolves" },
                Why = "Water (−0,83 V) is higher than Na⁺ (−2,71 V) in E°, so it takes the electrons more easily.",
                Slips = { new Slip { Option = 1, Code = "oxidising-strength", Help = "The stronger oxidising agent has the higher E°. Compare −0,83 V with −2,71 V." }, new Slip { Option = 2, Code = "agent-name", Help = "A substance that is reduced is not the reducing agent. What is it?" }, new Slip { Option = 3, Code = "agent-name", Help = "Na⁺ can only gain electrons. Which kind of agent is it?" } },
                Show = Freeze(() => 0, "Two substances can gain electrons here: Na⁺ and H₂O. Find both on the left of ⇌ on the table.", LookAtCathode)
            });
            Questions.Add(net = new Question
            {
                Number = "1.5", Concept = "Net cell reaction", Marks = 3, Ask = "Choose the balanced net (overall) cell reaction.",
                Options = new[] { "2Cl⁻ + 2H₂O → Cl₂ + H₂ + 2OH⁻", "2Cl⁻ + H₂O → Cl₂ + H₂ + OH⁻", "2NaCl → 2Na + Cl₂", "Cl₂ + H₂ + 2OH⁻ → 2Cl⁻ + 2H₂O" }, Why = "Add the two half-reactions. The two electrons cancel.",
                Slips = { new Slip { Option = 1, Code = "not-balanced", Help = "Count the hydrogen atoms and the charges on both sides." }, new Slip { Option = 2, Code = "sodium-reduced", Help = "That happens in molten sodium chloride. Here there is water." }, new Slip { Option = 3, Code = "reaction-reversed", Help = "Which substances are there at the start?" } }
            });
            Questions.Add(ph = new Question
            {
                Number = "1.6", Concept = "pH of the solution", Marks = 2, Ask = "How does the pH of the solution change during the electrolysis? Choose the answer with the right reason.",
                Options = new[] { "It increases: OH⁻ ions form", "It decreases: OH⁻ ions form", "It decreases: H⁺ ions form", "It stays the same: NaCl is a neutral salt" }, Why = "OH⁻ ions form at the cathode. With the Na⁺ ions they make a solution of sodium hydroxide, a strong base.",
                Slips = { new Slip { Option = 1, Code = "ph-direction", Help = "OH⁻ ions make a solution basic. Is the pH of a base high or low?" }, new Slip { Option = 2, Code = "wrong-water-reaction", Help = "H⁺ ions form when water is oxidised. Here water is reduced." }, new Slip { Option = 3, Code = "products-ignored", Help = "That is true before the current flows. What forms at the cathode, besides the gas?" } },
                Show = Freeze(() => 0, "Look at your net cell reaction. Which new ion is among the products?", () => Look(0)), Prove = Run(() => 0, () => End, "Watch the pH reading at the top. It is for 1 dm³ of solution.", () => Look(0))
            });
            Questions.Add(number = new Question
            {
                Number = "1.7", Concept = "Electrons from gas volume", Marks = 4, Unit = "× 10²¹ electrons", Within = 0.02, Ask = $"Calculate the number of electrons that passed through the wires in the {Num(minutes)} minutes. Give your answer as a number × 10²¹.",
                Answer = () => Electrons / 1e21,
                Slips = { new Slip { Code = "electron-ratio", Value = () => Electrons / 2e21, Help = "Each H₂ molecule needs two electrons." }, new Slip { Code = "ratio-upside-down", Value = () => Electrons / 4e21, Help = "There are more electrons than H₂ molecules, not fewer." }, new Slip { Code = "power-of-ten", Value = () => Electrons / 1e23, Help = "Check the power of ten: the answer box already has × 10²¹." }, new Slip { Code = "cm3-not-dm3", Value = () => Electrons / 1e18, Help = "Change cm³ to dm³ first." } },
                Working = () => new[] { $"n(H₂) = V / V<sub>m</sub> = {Num(volume / 1000, 4)} / 24 = {ElectrochemText.Sci(Moles)} mol", $"n(e⁻) = 2n(H₂) = {ElectrochemText.Sci(2 * Moles)} mol", $"N(e⁻) = nN<sub>A</sub> = ({ElectrochemText.Sci(2 * Moles)})(6,02 × 10²³) = {ElectrochemText.Sci(Electrons)} electrons" },
                Show = Freeze(() => End, $"The gas at {C} is at the top of its tube. How many electrons does one molecule of this gas need?", () => Look(0))
            });
        }
    }
}
