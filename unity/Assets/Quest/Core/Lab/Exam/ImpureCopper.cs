using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Copper with zinc and silver in it is refined. Zinc also dissolves, so the solution loses copper ions.</summary>
    public class ImpureCopper : ElectrochemElectrolysis
    {
        double copper, zinc, hours;             // mol of copper that forms, mol of zinc that dissolves
        Prop bar, sheet, heap; Shape liquid; Emitter specks;
        Question half, flowing, ions, silver, mass, current;

        double Gain => copper * 63.5;
        double Loss => (copper - zinc) * 63.5 + zinc * 65;
        double Passed => 2 * copper * Redox.Faraday;

        public override string Id => "exam-impure-copper";
        public override string Title => "Purify copper that contains zinc and silver";
        public override string Aim => "Explain what happens to copper, zinc and silver during refining, and calculate a mass and a current.";
        public override string[] Problem => new[]
        {
            "A cell is used to purify copper. Electrode R is a block of impure copper, and electrode S is a thin sheet of pure copper. The electrolyte is copper(II) sulphate solution, CuSO₄(aq).",
            "The only impurities in R are zinc and silver.",
            $"A constant current flows for {Num(hours)} hours. The mass of electrode S increases by {Num(Gain, 2)} g."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 9", "NSC November 2023 P2, question 9" };
        public override string Model => "Real impure copper is about 99% pure. This block has more zinc and silver, so that you can see what happens to them. The change in both electrodes is drawn larger than it is. The round windows show particles about a hundred million times larger than they are.";
        public override string[] DataSheet => new[] { "n = m / M", "n(e⁻) = Q / F", "q = IΔt", "F = 96 500 C·mol⁻¹", "N<sub>A</sub> = 6,02 × 10²³ mol⁻¹", "e = 1,6 × 10⁻¹⁹ C", "Zn²⁺ + 2e⁻ ⇌ Zn: −0,76 V", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "Ag⁺ + e⁻ ⇌ Ag: +0,80 V", "M(Cu) = 63,5 g·mol⁻¹, M(Zn) = 65 g·mol⁻¹, M(Ag) = 108 g·mol⁻¹" };

        protected override void Build()
        {
            copper = new[] { 0.4, 0.5, 0.6, 0.8 }[Random.Next(4)]; zinc = new[] { 0.02, 0.03, 0.04 }[Random.Next(3)]; hours = Random.Next(4, 8);
            LeftIsAnode = true; Current = Passed / (hours * 3600);
            ElectrochemMetal cu = ElectrochemMetal.Get("Cu"), zn = ElectrochemMetal.Get("Zn");
            Scene.Add("PlateTank"); liquid = Scene.Block("1565C8", 0.34); liquid.At = new V3(0, 0.045, 0); liquid.Scale = new V3(1.99, 1.02, 0.79);
            bar = Scene.Add("ImpureBar", -0.55, 1.24, 0); sheet = Scene.Add("MetalSheet", 0.55, 1.24, 0); sheet["Sheet"].Colour = "EE8A4C"; heap = Scene.Add("Sludge", -0.55, 0.045, 0);
            Scene.Add("MeterStool", 0, 0, 1.3);
            Equip(new V3(0, 1.5, 1.3), new V3(-0.62, 0.75, -0.1), new V3(0.6, 0.72, -0.05), "R", "S", new V3(1.82, 2.5, -0.1));
            OnlyWhole.Add(Scene.Label("R, impure copper", -0.95, -0.1, -0.6, 0.13)); OnlyWhole.Add(Scene.Label("S, pure copper", 0.95, -0.1, -0.6, 0.13));
            Movers.Add((cu.Dot, 1)); Movers.Add(("EA580C", -1));
            LeftLens.Metal = "B5673A"; RightLens.Metal = "EE8A4C";
            LeftLens.Changes = new[] { ElectrochemChange.Leave(cu), ElectrochemChange.Leave(cu), ElectrochemChange.Leave(cu), ElectrochemChange.Leave(zn), ElectrochemChange.Leave(cu) }; RightLens.Changes = new[] { ElectrochemChange.Join(cu) };
            specks = Scene.Emit(new Emitter { Colour = "C9CDD1", Size = 0.014, Life = 2.6, Spread = 0.1, Speed = new V3(0, -0.22, 0), Floor = 0.08, Alpha = 1, At = new V3(-0.55, 0.38, 0) });
            Ask();
            SeePoles = () => half.Closed; SeeCathode = () => half.Closed; SeeWire = () => flowing.Closed; SeeIons = () => half.Closed && ions.Closed; SeeAnode = () => ions.Closed && silver.Closed; SeeCurrent = () => current.Closed;
            Timeline(hours, hours / 10, "h", 1);
            Read("Mass gained by S", () => Redox.Fixed(Gain * Now / hours, 2) + " g");
            ReadAfter(mass, "Cu and Zn lost by R", () => Redox.Fixed(Loss * Now / hours, 2) + " g");
            ReadAfter(ions, "Cu²⁺ change in solution", () => Redox.Fixed(-zinc * Now / hours, 3) + " mol");
            Message = "Press Play. Watch both electrodes and the floor of the tank.";
        }

        protected override void Pose(double dt)
        {
            double done = Now / hours;
            bar["Bar"].Scale = new V3(1 - 0.5 * done, 1 - 0.08 * done, 1 - 0.08 * done); sheet["Sheet"].Scale = new V3(0.7 + 1.2 * done, 1, 1);
            bool sludge = silver.Closed; heap.Visible = sludge && done > 0.02; double size = Math.Pow(done, 0.4); heap["Heap"].Scale = new V3(0.35 + 0.5 * size, 0.2 + 0.8 * size, 0.35 + 0.5 * size); heap["Heap"].Colour = "B9BEC3";
            specks.Rate = sludge && Playing ? 12 : 0;
            LeftLens.Waiting.Clear(); LeftLens.Waiting.Add((ElectrochemMetal.Get("Cu").Dot, 0.075, 5)); if (ions.Closed && done > 0.4) LeftLens.Waiting.Add((ElectrochemMetal.Get("Zn").Dot, 0.075, 1));
            RightLens.Waiting.Clear(); RightLens.Waiting.Add((ElectrochemMetal.Get("Cu").Dot, 0.075, 5));
            LeftClip = new V3(-0.55, 1.24, 0.6); RightClip = new V3(0.55, 1.24, 0.6);
            DrawCircuit(dt, "Cu²⁺ →    ← SO₄²⁻", -0.32);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "6.1", Concept = "Define electrolysis", Marks = 2, Ask = "Define the term electrolysis.",
                Options = new[] { "The chemical process in which electrical energy is converted to chemical energy", "The chemical process in which chemical energy is converted to electrical energy", "The movement of electrons through a solution", "The process in which a substance breaks up into ions when it dissolves" },
                Why = "Electrolysis is the use of electrical energy to produce a chemical change.",
                Slips = { new Slip { Option = 1, Code = "galvanic-not-electrolytic", Help = "That is what a galvanic cell does. Does this cell need a power supply?" }, new Slip { Option = 2, Code = "electrons-in-solution", Help = "Electrons move in the wires. Which particles move in the solution?" }, new Slip { Option = 3, Code = "dissociation", Help = "That is dissociation. It happens without a power supply." } }
            });
            Questions.Add(half = new Question
            {
                Number = "6.2", Concept = "Half-reaction at electrode S", Marks = 2, Ask = "Write down the half-reaction that takes place at electrode S.",
                Options = new[] { "Cu²⁺ + 2e⁻ → Cu", "Cu → Cu²⁺ + 2e⁻", "Cu²⁺ + 2e⁻ ⇌ Cu", "Cu²⁺ + e⁻ → Cu", "Zn²⁺ + 2e⁻ → Zn" }, Why = "The mass of S increases, so copper ions are reduced there. S is the cathode.",
                Slips =
                {
                    new Slip { Option = 1, Code = "anode-cathode-swapped", Help = "The mass of S increases. Does copper form there, or dissolve?" }, new Slip { Option = 2, Code = "double-arrow", Help = "The reaction goes one way here. Markers take off a mark for a double arrow." },
                    new Slip { Option = 3, Code = "charge-not-balanced", Help = "The total charge must be the same on both sides." }, new Slip { Option = 4, Code = "zinc-at-cathode", Help = "S must stay pure. Which ion is the stronger oxidising agent: Cu²⁺ or Zn²⁺?" }
                },
                Show = Run(() => 0, () => End, "Watch sheet S. Its mass increases, and it stays pure copper.", () => Look(0)),
                Prove = Run(() => 0, () => End, "Each Cu²⁺ ion takes two electrons (yellow) from S, and becomes a copper atom.", () => Look(2))
            });
            Questions.Add(flowing = new Question
            {
                Number = "6.3", Concept = "Direction of the electrons", Marks = 1, Ask = "In which direction do electrons flow in the wires?", KeepOrder = true,
                Options = new[] { "From R to S, through the supply", "From S to R, through the supply" }, Why = "Metal atoms in R are oxidised and leave their electrons behind. The supply pushes electrons to S.",
                Show = Freeze(() => 0, "Find the + and − terminals on the power supply. Which electrode needs electrons for its half-reaction?", () => Look(0)), Prove = Run(() => 0, () => End, "Follow the yellow electrons from R, through the supply, to S.", () => Look(0))
            });
            Questions.Add(ions = new Question
            {
                Number = "6.4", Concept = "Amount of copper ions", Marks = 3, Ask = "How does the amount (in mol) of Cu²⁺ ions in the solution change while the cell works? Choose the full explanation.",
                Options = new[] { "It decreases: Zn is also oxidised at R, so fewer Cu²⁺ ions form at R than are reduced at S", "It stays the same: Cu is oxidised at R as fast as Cu²⁺ is reduced at S", "It increases: Ag is not oxidised, so more Cu²⁺ ions form at R than are reduced at S", "It decreases: Cu²⁺ ions are reduced at S, and no Cu²⁺ ions form at R" },
                Why = "Some of the electrons that leave R come from zinc. All the electrons that reach S reduce Cu²⁺. So the solution loses a few Cu²⁺ ions and gains Zn²⁺ ions.",
                Slips =
                {
                    new Slip { Option = 1, Code = "zinc-forgotten", Help = "That is right for pure copper. Which impurity is oxidised more easily than copper?" }, new Slip { Option = 2, Code = "silver-effect", Help = "Silver falls out and gives no electrons. Does it change the number of Cu²⁺ ions?" },
                    new Slip { Option = 3, Code = "one-electrode-only", Help = "R is mostly copper. What happens to its copper atoms?" }
                },
                Show = Run(() => 0, () => End, "R contains zinc too. Find zinc and copper on the table. Which metal loses electrons more easily?", () => Look(0)),
                Prove = Freeze(() => End, "The reading at the top shows it: the solution has lost a little Cu²⁺.", () => Look(0))
            });
            Questions.Add(silver = new Question
            {
                Number = "6.5", Concept = "Silver in the sludge", Marks = 2, Ask = "Silver is not oxidised. It falls to the floor of the tank. Explain why, in terms of the relative strengths of the reducing agents.",
                Options = new[] { "Ag is a weaker reducing agent than Cu and Zn", "Ag is a stronger reducing agent than Cu and Zn", "Ag is a weaker oxidising agent than Cu²⁺", "Ag⁺ is a weaker oxidising agent than Cu²⁺ and Zn²⁺" }, Why = "Copper and zinc lose electrons more easily, so they are oxidised and silver is not.",
                Slips = { new Slip { Option = 1, Code = "reducing-strength", Help = "The stronger reducing agent has the lower E°. Silver has +0,80 V." }, new Slip { Option = 2, Code = "metal-as-oxidising-agent", Help = "A metal can only lose electrons, so it is a reducing agent." }, new Slip { Option = 3, Code = "oxidising-strength", Help = "Ag⁺ has the highest E° of the three." } },
                Show = Freeze(() => 0, "Compare the E° values of silver, copper and zinc on the table.", () => Look(1)),
                Prove = Run(() => 0, () => End, "Silver atoms do not lose electrons. When the copper round them is gone, they fall down as sludge.", () => Look(0))
            });
            string a = Num(zinc);
            Questions.Add(mass = new Question
            {
                Number = "6.6", Concept = "Mass of copper and zinc from R", Marks = 6, Unit = "g", Within = 0, WithinAmount = 0.013, Ask = $"In the {Num(hours)} hours, the amount of Cu²⁺ ions in the solution changes by {a} mol. Calculate the total mass of copper and zinc that is oxidised at R. Give at least two decimals.",
                Answer = () => Loss,
                Slips =
                {
                    new Slip { Code = "zinc-forgotten", Value = () => Gain, Help = "That is the copper that formed on S. How many moles of the electrons came from zinc?" }, new Slip { Code = "sign-of-change", Value = () => (copper + zinc) * 63.5 + zinc * 65, Help = "Fewer Cu²⁺ ions formed than were used up. Subtract the change." },
                    new Slip { Code = "zinc-added", Value = () => Gain + zinc * 65, Help = "Then R gives more electrons than S takes. Less copper is oxidised at R." }, new Slip { Code = "zinc-mass-left-out", Value = () => (copper - zinc) * 63.5, Help = "That is only the copper. Add the mass of zinc." }
                },
                Working = () => new[]
                {
                    $"At S: n(Cu) = m / M = {Num(Gain, 2)} / 63,5 = {Num(copper)} mol", $"At R: n(Cu) = {Num(copper)} − {a} = {Num(copper - zinc)} mol", $"n(Zn) = {a} mol, because Cu and Zn both lose 2 electrons for each atom", $"m(Cu) = ({Num(copper - zinc)})(63,5) = {Num((copper - zinc) * 63.5, 2)} g", $"m(Zn) = ({a})(65) = {Num(zinc * 65, 2)} g", $"Total mass = {Num(Loss, 2)} g"
                },
                Show = Freeze(() => End, "Start with the mass that S gained. R and S have the same number of electrons, but R's electrons come from two metals.", () => Look(0)),
                Prove = Freeze(() => End, "The readings at the top show both masses. They are not equal, because a zinc atom is a little heavier than a copper atom.", () => Look(0))
            });
            Questions.Add(current = new Question
            {
                Number = "6.7", Concept = "Current from mass", Marks = 5, Unit = "A", Within = 0.02, Ask = "Calculate the current in the cell.",
                Answer = () => Current,
                Slips =
                {
                    new Slip { Code = "electron-ratio", Value = () => Current / 2, Help = "Each Cu²⁺ ion needs two electrons." }, new Slip { Code = "hours-not-seconds", Value = () => Passed / hours, Help = "The time must be in seconds." }, new Slip { Code = "minutes-not-seconds", Value = () => Passed / hours / 60, Help = "The time must be in seconds. One hour is 3 600 s." }
                },
                Working = () => new[] { $"n(Cu) at S = {Num(copper)} mol", $"n(e⁻) = 2 × {Num(copper)} = {Num(2 * copper)} mol", $"Q = n(e⁻)F = ({Num(2 * copper)})(96 500) = {Num(Passed, 0)} C", $"I = Q / Δt = {Num(Passed, 0)} / ({Num(hours)} × 3 600) = {Num(Current, 2)} A" },
                Show = Freeze(() => End, "All the electrons that reach S reduce copper ions. Use the mass that S gained.", () => Look(0)),
                Prove = Run(() => 0, () => End, $"The power supply shows {Redox.Fixed(Current, 2)} A.", () => Look(0))
            });
        }
    }
}
