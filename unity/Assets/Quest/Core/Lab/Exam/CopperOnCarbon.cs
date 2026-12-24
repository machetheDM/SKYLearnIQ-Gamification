using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Concentrated copper(II) chloride solution with carbon rods, and the same solution with a bromide added.</summary>
    public class CopperOnCarbon : ElectrochemElectrolysis
    {
        double before, minutes; ElectrochemMetal other;
        Prop beaker; Prop[] rods = new Prop[2]; Emitter gas; LabChoice salt; Sign solution;
        Question half, possible, larger, charge, mass, added;

        double Passed => Current * minutes * 60;
        double Copper => Passed / Redox.Faraday / 2 * 63.5;
        string A => LeftIsAnode ? "X" : "Y"; string C => LeftIsAnode ? "Y" : "X";
        string Salt => other.Symbol + "Br₂"; string SaltName => other.Name + (other.Symbol == "Ni" ? "(II)" : "") + " bromide";

        public override string Id => "exam-copper-chloride";
        public override string Title => "Copper(II) chloride with carbon rods";
        public override string Aim => "Predict the products at carbon electrodes, and calculate how much copper a current deposits.";
        public override string[] Problem => new[]
        {
            "A concentrated solution of copper(II) chloride, CuCl₂(aq), is electrolysed. X and Y are carbon rods.",
            $"Before the experiment, the mass of rod {C} is {Redox.Fixed(before, 2)} g. A constant current of {Num(Current)} A flows for {Num(minutes)} minutes.",
            $"Later the experiment is done again with a fresh solution. This time a large amount of {SaltName}, {Salt}, is also dissolved in it."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 9", "NSC November 2022 P2, question 9", "NSC May/June 2021 P2, question 9" };
        public override string Model => "All the copper stays on the rod. The layer is drawn thicker than it is. Chlorine and bromine are poisonous, so do this only in a fume cupboard. The round windows show particles about a hundred million times larger than they are.";
        public override string[] DataSheet => new[] { "q = IΔt", "n(e⁻) = Q / F", "n = m / M", "F = 96 500 C·mol⁻¹", "N<sub>A</sub> = 6,02 × 10²³ mol⁻¹", "e = 1,6 × 10⁻¹⁹ C", "2H₂O + 2e⁻ ⇌ H₂ + 2OH⁻: −0,83 V", "Zn²⁺ + 2e⁻ ⇌ Zn: −0,76 V", "Ni²⁺ + 2e⁻ ⇌ Ni: −0,27 V", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "Br₂ + 2e⁻ ⇌ 2Br⁻: +1,07 V", "O₂ + 4H⁺ + 4e⁻ ⇌ 2H₂O: +1,23 V", "Cl₂ + 2e⁻ ⇌ 2Cl⁻: +1,36 V", "M(Cu) = 63,5 g·mol⁻¹" };

        protected override void Build()
        {
            LeftIsAnode = Random.Next(2) == 0; other = ElectrochemMetal.Get(Random.Next(2) == 0 ? "Zn" : "Ni");
            Current = new[] { 1.5, 2, 2.5, 3 }[Random.Next(4)]; minutes = 5 * Random.Next(5, 10); before = Math.Round(8 + 4 * Random.NextDouble(), 2);
            beaker = Scene.Add("CellBeaker"); beaker.Liquid.Volume = 330; Scene.Add("RodHolder");
            for (int i = 0; i < 2; i++) { rods[i] = Scene.Add("GraphiteRod", i == 0 ? -0.2 : 0.2, 0.1, 0); rods[i]["Copper"].Visible = false; }
            Scene.Add("MeterStool", 0, 0, 1.15);
            Equip(new V3(0, 1.5, 1.15), new V3(-0.24, 0.42, -0.03), new V3(0.24, 0.42, -0.03), "X", "Y", new V3(1.52, 1.95, -0.1), 1.28, 6.7);
            LeftPole.At = new V3(-0.72, 1.12, -0.4); RightPole.At = new V3(0.72, 1.12, -0.4);
            OnlyWhole.Add(Scene.Label("X", -0.42, 1.55, 0, 0.19, "1D4ED8")); OnlyWhole.Add(Scene.Label("Y", 0.42, 1.55, 0, 0.19, "1D4ED8")); OnlyWhole.Add(solution = Scene.Label("", 0, 0.02, -0.7, 0.13));
            LiquidLow = new V3(-0.13, 0.14, -0.28); LiquidHigh = new V3(0.13, 0.58, 0);
            LeftLens.Metal = RightLens.Metal = "4A4E53";
            gas = Scene.Emit(new Emitter { Size = 0.017, Life = 1.6, Spread = 0.06, Speed = new V3(0, 0.32, 0), Ceiling = 0.62, Alpha = 0.9, At = new V3(LeftIsAnode ? -0.2 : 0.2, 0.14, 0) });
            salt = Choice("salt", "Solution", new[] { "CuCl₂ only", "CuCl₂ and " + Salt }, () => Freeze(() => 0, salt.Index == 0 ? "A fresh solution of copper(II) chloride." : added.Closed ? "Press Play, and look at the surface of each rod." : "The windows and the rods stay unchanged for this solution until you have answered question 1.6.")());
            Ask();
            SeePoles = SeeWire = SeeIons = () => half.Closed; SeeCathode = () => salt.Index == 0 ? half.Closed : added.Closed; SeeAnode = () => salt.Index == 0 ? possible.Closed && larger.Closed : added.Closed;
            Timeline(minutes, minutes / 10, "min", 1);
            ReadAfter(charge, "Charge", () => Num(Charge(Now * 60), 0) + " C"); ReadAfter(mass, $"Mass of rod {C}", () => Redox.Fixed(before + Copper * Now / minutes, 2) + " g");
            Message = "Press Play, and watch both rods.";
        }

        protected override void Pose(double dt)
        {
            double done = Now / minutes; bool hidden = salt.Index == 1 && !added.Closed, bromide = salt.Index == 1 && added.Closed;
            var cathode = rods[LeftIsAnode ? 1 : 0]; cathode["Copper"].Visible = done > 0.01 && !hidden; cathode["Copper"].Scale = new V3(0.95 + 0.6 * done, 1, 0.95 + 0.6 * done); cathode["Copper"].Colour = Mix("8A4A2A", "DB6A2E", Math.Min(1, done * 5));
            CathodeLens.Metal = Mix("4A4E53", "C9743F", hidden ? 0 : Math.Min(1, done * 4));
            beaker.Liquid.Colour = Mix("1488C8", "8A5A20", bromide ? 0.6 * done : 0); beaker.Liquid.Alpha = 0.4 - 0.05 * done;
            gas.Rate = Playing && salt.Index == 0 ? 30 : 0; gas.Colour = possible.Closed ? "E4EC9C" : "FFFFFF";
            var chlorine = ElectrochemChange.IonsToGas("Cl₂", "Cl⁻", ElectrochemChange.Chlorine);
            // Most of the current makes chlorine and a little makes oxygen.
            if (bromide) AnodeLens.Changes = new[] { ElectrochemChange.IonsToGas("Br₂", "Br⁻", "B5521E") }; else AnodeLens.Changes = new[] { chlorine, chlorine, chlorine, ElectrochemChange.WaterToOxygen(), chlorine };
            var join = ElectrochemChange.Join(ElectrochemMetal.Get("Cu")); join.Joined = "C9743F"; CathodeLens.Changes = new[] { join };
            solution.Text = salt.Index == 0 ? "CuCl₂(aq)" : $"CuCl₂(aq) and {Salt}(aq)";
            Movers.Clear(); Movers.Add((ElectrochemMetal.Get("Cu").Dot, 1)); Movers.Add((ElectrochemChange.Chlorine, -1)); if (salt.Index == 1) Movers.Add(("B5521E", -1));
            AnodeLens.Waiting.Clear(); AnodeLens.Waiting.Add((ElectrochemChange.Chlorine, 0.075, 5)); if (salt.Index == 1) AnodeLens.Waiting.Add(("B5521E", 0.075, 4));
            CathodeLens.Waiting.Clear(); CathodeLens.Waiting.Add((ElectrochemMetal.Get("Cu").Dot, 0.075, 5)); if (salt.Index == 1) CathodeLens.Waiting.Add((other.Dot, 0.075, 3));
            LeftClip = rods[0].Anchor("Clip"); RightClip = rods[1].Anchor("Clip");
            string minus = salt.Index == 0 ? "Cl⁻" : "Cl⁻, Br⁻", plus = salt.Index == 0 ? "Cu²⁺" : "Cu²⁺, " + other.Ion;
            DrawCircuit(dt, LeftIsAnode ? $"← {minus}   {plus} →" : $"← {plus}   {minus} →", -0.17);
        }

        public override Graph Graph()
        {
            if (!mass.Closed) return null;
            var line = new Series { Line = true, Points = { (0, before), (minutes, before + Copper) } };
            return new Graph { Title = $"Mass of rod {C} against time", X = "Time (min)", Y = "Mass (g)", FromZero = false, MinX = 0, MaxX = minutes, Series = { line, new Series { Colour = "DC2626", Name = "Now", Points = { (Now, before + Copper * Now / minutes) } } } };
        }

        void Ask()
        {
            void Only() => salt.Index = 0;
            Questions.Add(half = new Question
            {
                Number = "1.1", Concept = "Half-reaction at the cathode", Marks = 2, Ask = $"Write down the half-reaction that takes place at rod {C}.",
                Options = new[] { "Cu²⁺ + 2e⁻ → Cu", "Cu → Cu²⁺ + 2e⁻", "Cu²⁺ + 2e⁻ ⇌ Cu", "2H₂O + 2e⁻ → H₂ + 2OH⁻", "2Cl⁻ → Cl₂ + 2e⁻" }, Why = $"Rod {C} is on the negative terminal, so it is the cathode. Cu²⁺ is a stronger oxidising agent than water, so Cu²⁺ is reduced.",
                Slips =
                {
                    new Slip { Option = 1, Code = "oxidation-at-cathode", Help = "This half-reaction loses electrons. Is that what happens on the negative terminal?" }, new Slip { Option = 2, Code = "double-arrow", Help = "The reaction goes one way here. Markers take off a mark for a double arrow." },
                    new Slip { Option = 3, Code = "water-against-copper", Help = "Compare the E° values of Cu²⁺ and H₂O. Which one gains electrons more easily?" }, new Slip { Option = 4, Code = "anode-cathode-swapped", Help = "Follow the wire. Is this rod on the positive or the negative terminal?" }
                },
                Show = Run(() => 0, () => End, $"Follow the wire from rod {C} to the power supply. Then watch the rod.", () => { Only(); Look(0); }),
                Prove = Run(() => 0, () => End, "Each Cu²⁺ ion takes two electrons from the rod, and becomes a copper atom.", () => { Only(); LookAtCathode(); })
            });
            Questions.Add(possible = new Question
            {
                Number = "1.2", Concept = "Possible reactions at the anode", Marks = 4, Ask = $"TWO oxidation half-reactions are possible at rod {A}. Choose both.",
                Options = new[] { "2Cl⁻ → Cl₂ + 2e⁻", "2H₂O → O₂ + 4H⁺ + 4e⁻", "Cu → Cu²⁺ + 2e⁻", "2H₂O + 2e⁻ → H₂ + 2OH⁻", "Cl₂ + 2e⁻ → 2Cl⁻" }, Rights = new[] { 0, 1 }, Why = "Cl⁻ ions and water molecules are both near the anode, and both can lose electrons.",
                Slips = { new Slip { Option = 2, Code = "carbon-not-copper", Help = "The rods are carbon. Is there copper metal at the anode?" }, new Slip { Option = 3, Code = "reduction-at-anode", Help = "That half-reaction gains electrons." }, new Slip { Option = 4, Code = "reduction-at-anode", Help = "That half-reaction gains electrons." } },
                Show = Freeze(() => 0, "This is the surface of the anode. Which particles in the solution can lose electrons? Remember the water.", () => { Only(); LookAtAnode(); }),
                Prove = Freeze(() => 0, "Question 1.3 asks which of the two gives more gas. After that, you can watch both here.", () => { Only(); LookAtAnode(); })
            });
            Questions.Add(larger = new Question
            {
                Number = "1.3", Concept = "Which gas forms more", Marks = 2, Ask = $"Which gas forms in the larger amount at rod {A}? Choose the answer with the right reason.",
                Options = new[] { "Cl₂: the concentration of Cl⁻ ions is high", "O₂: water is a stronger reducing agent than Cl⁻", "O₂: there is more water than Cl⁻ in the solution", "Cl₂: Cl⁻ is a stronger reducing agent than water under standard conditions" }, Why = "The E° values are close: +1,23 V and +1,36 V. The high concentration of Cl⁻ ions favours the formation of chlorine.",
                Slips = { new Slip { Option = 1, Code = "concentration-ignored", Help = "That is the order under standard conditions. This solution is concentrated." }, new Slip { Option = 2, Code = "concentration-ignored", Help = "Read the first sentence of the problem again. Which word describes the solution?" }, new Slip { Option = 3, Code = "reducing-strength", Help = "On the table, water has the lower E°, so it is the stronger reducing agent. What else counts here?" } },
                Show = Freeze(() => 0, "Look at the ions near the anode. Is this solution dilute or concentrated?", () => { Only(); LookAtAnode(); }),
                Prove = Run(() => 0, () => End, "Most of the molecules that form are Cl₂. Now and then an O₂ molecule forms.", () => { Only(); LookAtAnode(); })
            });
            Questions.Add(charge = new Question
            {
                Number = "1.4", Concept = "Charge from current", Marks = 3, Unit = "C", Within = 0.005, Ask = "Calculate the charge that passes through the cell.", Answer = () => Passed,
                Slips = { new Slip { Code = "minutes-not-seconds", Value = () => Current * minutes, Help = "The time must be in seconds." }, new Slip { Code = "divided", Value = () => Current / (minutes * 60), Help = "Charge = current × time." } },
                Working = () => new[] { "q = IΔt", $"= ({Num(Current)})({Num(minutes)} × 60)", $"= {Num(Passed, 0)} C" }, Show = Freeze(() => 0, "The problem gives the current and the time. Which unit must the time have?", () => { Only(); Look(0); })
            });
            Questions.Add(mass = new Question
            {
                Number = "1.5", Concept = "Final mass of the cathode", Marks = 5, Unit = "g", Within = 0, WithinAmount = 0.021, Ask = $"Calculate the mass of rod {C} at the end. Give at least two decimals.", Answer = () => before + Copper,
                Slips =
                {
                    new Slip { Code = "rod-forgotten", Value = () => Copper, Help = "That is the mass of the copper. Add the mass of the rod." }, new Slip { Code = "electron-ratio", Value = () => before + 2 * Copper, Help = "Each Cu²⁺ ion needs two electrons, so there are half as many copper atoms." },
                    new Slip { Code = "mass-lost", Value = () => before - Copper, Help = "Copper forms on this rod. Does its mass increase or decrease?" }
                },
                Working = () => new[] { $"n(e⁻) = Q / F = {Num(Passed, 0)} / 96 500 = {Num(Passed / Redox.Faraday, 4)} mol", $"n(Cu) = ½ n(e⁻) = {Num(Passed / Redox.Faraday / 2, 4)} mol", $"m(Cu) = nM = ({Num(Passed / Redox.Faraday / 2, 4)})(63,5) = {Num(Copper, 2)} g", $"Final mass = {Redox.Fixed(before, 2)} + {Num(Copper, 2)} = {Num(before + Copper, 2)} g" },
                Show = Freeze(() => End, "The copper came from Cu²⁺ ions that gained electrons. Start with the charge.", () => { Only(); Look(0); }),
                Prove = Run(() => 0, () => End, "Watch the mass at the top. The graph lower down on the Scene tab is a straight line, because the current is constant.", () => { Only(); Look(0); })
            });
            Questions.Add(added = new Question
            {
                Number = "1.6", Concept = "Products with a bromide added", Marks = 2, Ask = $"The solution now contains CuCl₂ and a large amount of {Salt}. Which products form at rods {A} and {C}?",
                Options = new[] { $"Bromine at {A} and copper at {C}", $"Chlorine at {A} and copper at {C}", $"Bromine at {A} and {other.Name} at {C}", $"Chlorine at {A} and {other.Name} at {C}" },
                Why = $"Br⁻ is a stronger reducing agent than Cl⁻ and water, so it is oxidised. Cu²⁺ is a stronger oxidising agent than {other.Ion}, so it is reduced.",
                Slips =
                {
                    new Slip { Option = 1, Code = "reducing-strength", Help = "Compare Br⁻ and Cl⁻. The stronger reducing agent has the lower E°." }, new Slip { Option = 2, Code = "oxidising-strength", Help = $"Compare Cu²⁺ and {other.Ion}. The stronger oxidising agent has the higher E°." },
                    new Slip { Option = 3, Code = "both-strengths", Help = "At each rod, two kinds of ions compete. Compare their E° values." }
                },
                Show = Freeze(() => 0, $"New ions are near each rod: Br⁻ at the anode, and {other.Ion} at the cathode. Which ion reacts more easily at each one?", () => { salt.Index = 1; Look(0); }),
                Prove = Run(() => 0, () => End, "Br₂ forms at the anode, and it slowly turns the solution brown. Copper still forms at the cathode.", () => { salt.Index = 1; LookAtAnode(); })
            });
        }
    }
}
