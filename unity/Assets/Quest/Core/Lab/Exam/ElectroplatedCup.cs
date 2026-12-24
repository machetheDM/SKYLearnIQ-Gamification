using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A steel trophy is covered with chromium, nickel or silver. The charge and the current follow from the mass.</summary>
    public class ElectroplatedCup : ElectrochemElectrolysis
    {
        ElectrochemMetal m; string salt, formula;
        double mass, minutes;
        Prop cup, plate; Shape liquid;
        Question terminal, half, same, charge, current, flowing;

        double Moles => mass / m.MolarMass;
        double Electrons => Moles * m.Charge;
        double Passed => Electrons * Redox.Faraday;
        double Deposited => mass * Now / minutes;

        public override string Id => "exam-electroplating";
        public override string Title => "Electroplate a trophy";
        public override string Aim => "Explain how a metal layer forms on a steel trophy, and calculate the charge and the current.";
        public override string[] Problem => new[]
        {
            $"A school wants to cover a steel trophy with a thin layer of {m.Name}. The trophy and a plate of pure {m.Name} are the two electrodes of an electrolytic cell.",
            $"The electrolyte is a solution of {salt}, {formula}. It contains {m.Ion}(aq) ions.",
            $"The power supply keeps the current constant for {Num(minutes)} minutes. In this time a mass of {Num(mass, 2)} g of {m.Name} forms on the trophy.",
            "On the Scene tab, a card covers the terminals of the power supply, because question 5.2 asks about them."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P2, question 9", "NSC May/June 2023 P2, question 9", "NSC November 2021 P2, question 9" };
        public override string Model => "The layer is drawn thicker and brighter than it is. All the current forms metal on the trophy. Factories use other mixtures for a smooth layer, and some of them are very poisonous. The round windows show particles about a hundred million times larger than they are.";
        public override string[] DataSheet => new[]
        {
            "n = m / M", "n(e⁻) = Q / F", "q = IΔt", "F = 96 500 C·mol⁻¹", "N<sub>A</sub> = 6,02 × 10²³ mol⁻¹", "e = 1,6 × 10⁻¹⁹ C", "Cr³⁺ + 3e⁻ ⇌ Cr: −0,74 V", "Fe²⁺ + 2e⁻ ⇌ Fe: −0,44 V", "Ni²⁺ + 2e⁻ ⇌ Ni: −0,27 V", "Ag⁺ + e⁻ ⇌ Ag: +0,80 V",
            "M(Cr) = 52 g·mol⁻¹, M(Ni) = 59 g·mol⁻¹, M(Ag) = 108 g·mol⁻¹"
        };

        protected override void Build()
        {
            int pick = Random.Next(3); m = ElectrochemMetal.Get(new[] { "Cr", "Ni", "Ag" }[pick]);
            salt = new[] { "chromium(III) nitrate", "nickel(II) nitrate", "silver nitrate" }[pick]; formula = new[] { "Cr(NO₃)₃", "Ni(NO₃)₂", "AgNO₃" }[pick];
            minutes = 5 * Random.Next(6, 13);                                                       // 30 to 60 min
            mass = Math.Round(new[] { 0.03, 0.036, 0.045, 0.054, 0.06 }[Random.Next(5)] / m.Charge * m.MolarMass, 2);
            LeftIsAnode = true; Current = Passed / (minutes * 60);

            Scene.Add("PlateTank"); liquid = Scene.Block(m.Solution, 0.34); liquid.At = new V3(0, 0.045, 0); liquid.Scale = new V3(1.99, 1.02, 0.79);
            plate = Scene.Add("MetalSheet", -0.55, 1.24, 0); plate["Sheet"].Colour = m.Colour; cup = Scene.Add("ElectrochemCup", 0.55, 1.24, 0);
            Scene.Add("MeterStool", 0, 0, 1.3);
            Equip(new V3(0, 1.5, 1.3), new V3(-0.6, 0.75, -0.05), new V3(0.62, 0.72, -0.1), "the plate", "the trophy", new V3(1.82, 2.5, -0.1));
            View.Options = new[] { "Whole cell", "Surface of plate", "Surface of trophy" };
            OnlyWhole.Add(Scene.Label("pure " + m.Name, -0.95, -0.1, -0.6, 0.13)); OnlyWhole.Add(Scene.Label("steel trophy", 0.95, -0.1, -0.6, 0.13));
            Movers.Add((m.Dot, 1)); Movers.Add(("EA580C", -1));
            LeftLens.Metal = m.Colour; LeftLens.Changes = new[] { ElectrochemChange.Leave(m) };
            var join = ElectrochemChange.Join(m); join.Joined = Mix(m.Colour, "FFFFFF", 0.3); RightLens.Changes = new[] { join };
            LeftLens.Waiting.Add((m.Dot, 0.075, 5)); RightLens.Waiting.Add((m.Dot, 0.075, 5));
            Ask();
            SeeTerminals = SeePoles = () => terminal.Closed; SeeIons = () => terminal.Closed && half.Closed && same.Closed; SeeWire = () => terminal.Closed && flowing.Closed;
            SeeCathode = () => terminal.Closed && half.Closed; SeeAnode = () => terminal.Closed && half.Closed && same.Closed; SeeCurrent = () => current.Closed;
            Timeline(minutes, minutes / 10, "min", 1);
            Read("Metal on the trophy", () => Redox.Fixed(Deposited, 2) + " g");
            ReadAfter(charge, "Charge", () => Num(Charge(Now * 60), 0) + " C");
            Message = "Press Play to switch on the current. Watch the trophy and the plate.";
        }

        protected override void Pose(double dt)
        {
            double done = Now / minutes;
            cup["Metal"].Colour = Mix("747B83", Mix(m.Colour, "FFFFFF", m.Symbol == "Ag" ? 0.75 : m.Symbol == "Cr" ? 0.35 : 0.15), Math.Min(1, done * 1.6));
            RightLens.Metal = Mix("747B83", Mix(m.Colour, "FFFFFF", 0.3), Math.Min(1, done * 1.6));
            plate["Sheet"].Scale = new V3(1.5 - 0.7 * done, 1, 1);
            LeftClip = new V3(-0.55, 1.24, 0.6); RightClip = new V3(0.55, 1.24, 0.6);
            DrawCircuit(dt, $"{m.Ion} →    ← NO₃⁻", -0.32);
        }

        void Ask()
        {
            string M = m.Symbol, ion = m.Ion, name = m.Name; int z = m.Charge;
            Questions.Add(new Question
            {
                Number = "5.1", Concept = "Energy conversion", Marks = 1, Ask = "Write down the energy conversion that takes place in this cell.",
                Options = new[] { "Electrical energy to chemical energy", "Chemical energy to electrical energy", "Electrical energy to kinetic energy", "Heat energy to chemical energy" },
                Why = "An electrolytic cell uses electrical energy to produce a chemical change. A galvanic cell does the opposite."
            });
            Questions.Add(terminal = new Question
            {
                Number = "5.2", Concept = "Connecting the trophy", Marks = 2, Ask = "To which terminal of the power supply must the trophy be connected? Choose the answer with the right reason.",
                Options = new[] { $"Negative: {ion} ions must be reduced on the trophy", $"Positive: {ion} ions must be oxidised on the trophy", "Positive: the trophy must attract negative ions", "Negative: the steel must be oxidised" },
                Why = $"The negative terminal gives electrons to the trophy, so the trophy is the cathode. {ion} ions gain the electrons and become {name}.",
                Slips =
                {
                    new Slip { Option = 1, Code = "oxidise-or-reduce", Help = $"{ion} must become {M}. Does it gain or lose electrons?" }, new Slip { Option = 2, Code = "wrong-ions", Help = "Which ions form the metal layer: positive or negative ones?" },
                    new Slip { Option = 3, Code = "electrode-oxidised", Help = "If the steel is oxidised, the trophy is eaten away." }
                },
                Show = Run(() => 0, () => End, "The trophy slowly gets a new colour. What do the positive ions need before they can become metal atoms?", () => Look(0)),
                Prove = Run(() => 0, () => End, "The card is gone. The trophy is on the negative terminal, so it is the cathode.", () => Look(0))
            });
            string wrong = z == 1 ? $"{ion} + 2e⁻ → {M}" : $"{ion} + e⁻ → {M}";
            Questions.Add(half = new Question
            {
                Number = "5.3", Concept = "Half-reaction on the trophy", Marks = 2, Ask = "Write down the half-reaction that takes place at the trophy.",
                Options = new[] { m.Reduction, m.Oxidation, $"{ion} + {m.Electrons} ⇌ {M}", wrong, "Fe → Fe²⁺ + 2e⁻" }, Why = $"Reduction takes place at the cathode. Each {ion} ion gains {(z == 1 ? "one electron" : z == 2 ? "two electrons" : "three electrons")}.",
                Slips =
                {
                    new Slip { Option = 1, Code = "oxidation-at-cathode", Help = "That is what happens at the plate." }, new Slip { Option = 2, Code = "double-arrow", Help = "The reaction goes one way here. Markers take off a mark for a double arrow." },
                    new Slip { Option = 3, Code = "charge-not-balanced", Help = "The total charge must be the same on both sides." }, new Slip { Option = 4, Code = "electrode-oxidised", Help = "The steel stays. Which substance forms on it?" }
                },
                Show = Freeze(() => 0, $"This is the surface of the trophy, with {ion} ions near it. What must happen to an ion before it can stay there?", () => Look(2)),
                Prove = Run(() => 0, () => End, $"Each {ion} ion takes {(z == 1 ? "one electron" : z + " electrons")} (yellow) from the trophy, and stays there as an atom.", () => Look(2))
            });
            Questions.Add(flowing = new Question
            {
                Number = "5.4", Concept = "Direction of the electrons", Marks = 1, Ask = "In which direction do electrons flow in the wires?",
                Options = new[] { "From the plate to the supply, and from the supply to the trophy", "From the trophy to the supply, and from the supply to the plate", "From both electrodes to the supply", "Through the solution, from the trophy to the plate" }, Why = $"{ElectrochemText.Capital(name)} atoms leave their electrons in the plate. The supply pushes electrons to the trophy.",
                Show = Freeze(() => 0, "At which electrode are electrons used up? At which one are they set free?", () => Look(0)), Prove = Run(() => 0, () => End, "Follow the yellow electrons in the wires.", () => Look(0))
            });
            Questions.Add(same = new Question
            {
                Number = "5.5", Concept = "Concentration of the electrolyte", Marks = 2, Ask = $"What happens to the concentration of the {ion} ions while the cell works? Choose the answer with the right reason.",
                Options = new[] { $"It stays the same: {M} is oxidised as fast as {ion} is reduced", $"It decreases: {ion} ions are used up at the trophy", $"It increases: the plate forms more and more {ion} ions", "It stays the same: no ions react at the electrodes" },
                Why = $"For every {ion} ion that becomes {name} at the trophy, one {name} atom of the plate becomes an ion.",
                Slips = { new Slip { Option = 1, Code = "one-electrode-only", Help = "That is right for the trophy. What happens at the plate at the same time?" }, new Slip { Option = 2, Code = "one-electrode-only", Help = "That is right for the plate. What happens at the trophy at the same time?" }, new Slip { Option = 3, Code = "no-reaction", Help = "The plate gets thinner. Where do its atoms go?" } },
                Show = Run(() => 0, () => End, "Compare the plate and the trophy. One loses metal and the other gains it.", () => Look(0)),
                Prove = Run(() => 0, () => End, "The two windows work at the same speed: one ion comes for each ion that goes.", () => Look(0))
            });
            Questions.Add(charge = new Question
            {
                Number = "5.6", Concept = "Charge from mass", Marks = 4, Unit = "C", Within = 0.02, Ask = $"Calculate the total charge that passes through the cell while {Num(mass, 2)} g of {name} forms.",
                Answer = () => Passed,
                Slips =
                {
                    new Slip { Code = "electron-ratio", Value = () => z == 1 ? double.NaN : Moles * Redox.Faraday, Help = $"One mole of {M} needs {z} moles of electrons." }, new Slip { Code = "ratio-upside-down", Value = () => z == 1 ? double.NaN : Moles / z * Redox.Faraday, Help = "There are more electrons than atoms, not fewer." },
                    new Slip { Code = "one-electron-charge", Value = () => Electrons * 1.6e-19, Help = "That is the charge if n(e⁻) were a number of electrons. First change mol to a number, or use F." }
                },
                Working = () => new[] { $"n({M}) = m / M = {Num(mass, 2)} / {Num(m.MolarMass)} = {Num(Moles, 4)} mol", $"n(e⁻) = {(z == 1 ? "" : z + " × ")}n({M}) = {Num(Electrons, 4)} mol", $"Q = n(e⁻)F = ({Num(Electrons, 4)})(96 500) = {Num(Passed, 0)} C", $"Or: N(e⁻) = nN<sub>A</sub> = {ElectrochemText.Sci(Electrons * 6.02e23)}, and Q = N × 1,6 × 10⁻¹⁹ C" },
                Show = Freeze(() => End, "The mass on the trophy is at the top. How many moles of atoms is that, and how many electrons did each ion need?", () => Look(0))
            });
            Questions.Add(current = new Question
            {
                Number = "5.7", Concept = "Current", Marks = 3, Unit = "A", Within = 0.025, Ask = $"Calculate the current that the power supply gives for the {Num(minutes)} minutes.",
                Answer = () => Current,
                Slips = { new Slip { Code = "minutes-not-seconds", Value = () => Passed / minutes, Help = "The time must be in seconds." } },
                Working = () => new[] { "q = IΔt", $"{Num(Passed, 0)} = I({Num(minutes)} × 60)", $"I = {Num(Current, 2)} A" },
                Show = Freeze(() => End, "Current is the charge that passes in one second.", () => Look(0)),
                Prove = Run(() => 0, () => End, $"The power supply shows {Redox.Fixed(Current, 2)} A.", () => Look(0))
            });
        }
    }
}
