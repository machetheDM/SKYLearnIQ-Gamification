using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A series–parallel circuit with a bulb. Opening the switch in the other branch makes the bulb brighter.</summary>
    public class CircuitsLampSwitch : CircuitsProblem
    {
        // emf, r, R₁, bulb, R₂. The currents come out to two decimals or fewer.
        static readonly double[][] Sets = { new[] { 12, 1, 5, 6, 12.0 }, new[] { 15, 1, 5, 6, 12.0 }, new[] { 18, 1, 5, 12, 6.0 }, new[] { 12, 0.6, 5, 4, 6 }, new[] { 18, 1, 2, 15, 10.0 }, new[] { 24, 1, 5, 10, 15.0 } };
        double emf, r, r1, lamp, r2;
        CircuitsPart bulb, a, s;
        Question outside, amps, power, less, bright;

        double Rp => lamp * r2 / (lamp + r2);
        double Rext => r1 + Rp;
        double I => emf / (Rext + r);
        double Vp => I * Rp;
        double IL => Vp / lamp;
        double Watts => IL * IL * lamp;
        double After => emf / (r1 + lamp + r);

        public override string Id => "exam-circuit-lamp-switch";
        public override string Title => "A switch opens, and a bulb changes";
        public override string Aim => "Calculate resistance, current and power in a series–parallel circuit. Then explain what an open switch does to a bulb.";
        public override string[] Problem => new[]
        {
            $"A battery has an emf of {Num(emf)} V and an internal resistance of {Num(r)} Ω. It is connected to two resistors, a light bulb L, an ammeter A and a switch S.",
            $"R₁ is {Num(r1)} Ω and R₂ is {Num(r2)} Ω. The resistance of the bulb is {Num(lamp)} Ω, and it stays constant.",
            "The ammeter and the connecting wires have negligible resistance. Switch S is closed at first."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 8", "NSC November 2023 P1, question 8", "NSC November 2020 P1, question 8" };

        protected override void Build()
        {
            var v = Sets[Random.Next(Sets.Length)]; emf = v[0]; r = v[1]; r1 = v[2]; lamp = v[3]; r2 = v[4];
            Pace = 1.5 / I; Lift = 2.2 / emf;
            Battery($"emf = {Num(emf)} V", $"r = {Num(r)} Ω", emf, r, -2.6, 1.35, 0.7, 1.35);
            a = Ammeter("A", 0.7, 1.35, 2.6, 1.35, 1, () => !amps.Closed); 
            Resistor($"R₁ = {Num(r1)} Ω", r1, 2.6, 1.35, 2.6, 0, -1);
            bulb = Lamp($"L = {Num(lamp)} Ω", lamp, Watts, 2.6, 0, -2.6, 0);
            s = Switch("S", true, 2.6, -1.3, 0.2, -1.3); Resistor($"R₂ = {Num(r2)} Ω", r2, 0.2, -1.3, -2.6, -1.3);
            Wire(2.6, 0, 2.6, -1.3); Wire(-2.6, -1.3, -2.6, 0, -2.6, 1.35);
            Assemble();
            SwitchButton("s", s, () => s.Open ? "S is open. No charge flows in R₂. Compare the bulb with how it was." : "S is closed. The current splits between the bulb and R₂.");
            Read("Ammeter A", () => Amp(a));
            Ask();
            Message = "Open and close switch S. Watch the bulb and the moving charge.";
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "State Ohm's law", Marks = 2, Ask = "State Ohm's law in words.",
                Options = new[]
                {
                    "The potential difference across a conductor is directly proportional to the current in the conductor at constant temperature",
                    "The potential difference across a conductor is inversely proportional to the current in the conductor at constant temperature",
                    "The resistance of a conductor is directly proportional to the current in the conductor at constant temperature",
                    "The potential difference across a conductor is equal to the current in the conductor"
                },
                Why = "Both parts are needed: directly proportional, and constant temperature. The resistance V ÷ I is then constant.",
                Slips = { new Slip { Option = 1, Code = "inverse", Help = "What happens to the current if the potential difference is doubled?" }, new Slip { Option = 2, Code = "resistance-with-current", Help = "For an ohmic conductor the resistance stays the same." }, new Slip { Option = 3, Code = "equal-not-proportional", Help = "Proportional quantities have a constant ratio. They are not equal." } }
            });
            Questions.Add(outside = new Question
            {
                Number = "1.2.1", Concept = "External resistance", Marks = 4, Unit = "Ω", Ask = "Switch S is closed. Calculate the total external resistance of the circuit.", Answer = () => Rext,
                Slips =
                {
                    new Slip { Code = "all-series", Value = () => r1 + lamp + r2, Help = "Look at the branches. The current splits between L and R₂, so they are in parallel." },
                    new Slip { Code = "parallel-only", Value = () => Rp, Help = "That is the parallel part. The whole current also goes through R₁." },
                    new Slip { Code = "added-internal", Value = () => Rext + r, Help = "The question asks for the external resistance. Leave r out." },
                    new Slip { Code = "forgot-to-invert", Value = () => r1 + 1 / Rp, Help = "You found 1/R<sub>p</sub>. Turn it over to get R<sub>p</sub>." }
                },
                Working = () => new[] { "L and R₂ are in parallel:", "1/R<sub>p</sub> = 1/R<sub>L</sub> + 1/R₂", $"1/R<sub>p</sub> = 1/{Num(lamp)} + 1/{Num(r2)}, so R<sub>p</sub> = {Num(Rp)} Ω", $"R<sub>ext</sub> = R<sub>p</sub> + R₁ = {Num(Rp)} + {Num(r1)} = {Num(Rext)} Ω" },
                Show = See("Follow the dots from the battery. In which parts is the whole current? Where does it split?", false, (S, true)),
                Prove = See("L and R₂ start at the same height and end at the same height, so they are in parallel. R₁ is a separate slope before them.", true, (S, true))
            });
            Questions.Add(amps = new Question
            {
                Number = "1.2.2", Concept = "Ammeter reading", Marks = 3, Unit = "A", Ask = "Switch S is closed. Calculate the reading on the ammeter.", Answer = () => I,
                Slips = { new Slip { Code = "ignored-internal", Value = () => emf / Rext, Help = "The current also goes through the battery. Include its internal resistance." }, new Slip { Code = "upside-down", Value = () => (Rext + r) / emf, Help = "Current is emf divided by the total resistance." } },
                Working = () => new[] { "emf = I(R + r)", $"{Num(emf)} = I({Num(Rext)} + {Num(r)})", $"I = {Num(I)} A" },
                Show = See("The red dashed line is the emf. The small slope in the battery is caused by r. The current goes down every slope.", true, (S, true)),
                Prove = See("Read the ammeter now. It agrees with your calculation.", false, (S, true))
            });
            Questions.Add(power = new Question
            {
                Number = "1.2.3", Concept = "Power of the bulb", Marks = 4, Unit = "W", Within = 0.025, Ask = "Switch S is closed. Calculate the power dissipated by bulb L.", Answer = () => Watts,
                Slips =
                {
                    new Slip { Code = "used-total-current", Value = () => I * I * lamp, Help = "That uses the current in the battery. Only a part of it goes through L." },
                    new Slip { Code = "used-emf", Value = () => emf * emf / lamp, Help = "The potential difference across L is not the emf. Find the potential difference across the parallel part." },
                    new Slip { Code = "forgot-square", Value = () => IL * lamp, Help = "That is the potential difference across L. Now calculate the power." },
                    new Slip { Code = "other-branch", Value = () => Vp * Vp / r2, Help = "That is the power of R₂." }
                },
                Working = () => new[] { $"V<sub>p</sub> = IR<sub>p</sub> = ({Num(I)})({Num(Rp)}) = {Num(Vp)} V", "P = V² / R", $"P = ({Num(Vp)})² / {Num(lamp)}", $"P = {Num(Watts)} W" },
                Show = See("The current splits at the branch point. Compare the speed of the dots in L and in R₁.", false, (S, true)),
                Prove = See($"The current in L is {Num(IL)} A, so P = I²R = ({Num(IL)})²({Num(lamp)}) = {Num(Watts)} W too.", false, (S, true))
            });
            Questions.Add(less = new Question
            {
                Number = "1.3.1", Concept = "Ammeter after the switch opens", Marks = 2, Ask = "Switch S is now opened. How does the reading on the ammeter change? Choose the answer with the right reason.",
                Options = new[] { "It decreases, because the total resistance increases", "It increases, because the total resistance decreases", "It remains the same, because the emf remains the same", "It decreases, because the emf decreases" },
                Why = "One parallel path is gone, so the total resistance increases. The emf is constant, so the current decreases.",
                Slips = { new Slip { Option = 1, Code = "less-resistors-less-resistance", Help = "Taking away a parallel branch takes away a path for the current." }, new Slip { Option = 2, Code = "battery-constant-current", Help = "The emf is constant, but the current also depends on the resistance." }, new Slip { Option = 3, Code = "emf-changes", Help = "The emf belongs to the battery. A switch does not change it." } },
                Show = See("S is open. Compare the speed of the charge in the battery with how it was when S was closed.", false, (S, false)),
                Prove = See("The ammeter now reads less than it did with S closed.", false, (S, false))
            });
            Questions.Add(bright = new Question
            {
                Number = "1.3.2", Concept = "Brightness after the switch opens", Marks = 4, Ask = "Switch S is opened. What happens to the brightness of bulb L, and why? Choose the best explanation.",
                Options = new[]
                {
                    "It increases: the current in the battery decreases, so Ir and the potential difference across R₁ decrease, and the potential difference across L increases",
                    "It decreases: the current in the battery decreases, so the current in L decreases too",
                    "It remains the same: L and R₂ are in parallel, so they don't affect each other",
                    "It increases: the current in the battery increases, so there is more current for L"
                },
                Why = "Fewer volts are used by r and R₁, so L gets more. P = V² / R and R is constant, so L is brighter.",
                Slips =
                {
                    new Slip { Option = 1, Code = "follows-the-ammeter", Help = "With S closed, L had only a part of the current. How much of the current does it have now?" },
                    new Slip { Option = 2, Code = "parallel-independent", Help = "That is only true if nothing is in series with the parallel part, not even an internal resistance." },
                    new Slip { Option = 3, Code = "current-increases", Help = "Is the bulb's change right? Now check the ammeter." }
                },
                Show = See("S is open. Look at the drop inside the battery, at the slope of R₁ and at the slope of L. Then close S and compare.", true, (S, false)),
                Prove = See("With S open the bulb is brighter. Close S to see it dim again.", false, (S, false))
            });
        }
        CircuitsPart S => s;
    }
}
