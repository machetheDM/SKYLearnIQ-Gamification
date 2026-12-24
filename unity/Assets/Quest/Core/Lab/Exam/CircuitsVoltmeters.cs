using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>One voltmeter across the battery and one across a switch: what do they read when the switch is closed, and when it is open?</summary>
    public class CircuitsVoltmeters : CircuitsProblem
    {
        // emf, r, R₁, R₂, R₃. The currents come out to two decimals or fewer.
        static readonly double[][] Sets = { new[] { 12, 1, 3, 6, 12.0 }, new[] { 12, 1, 3, 12, 6.0 }, new[] { 15, 1, 5, 6, 12.0 }, new[] { 15, 1, 4, 20, 12.0 }, new[] { 18, 1, 2, 15, 10.0 }, new[] { 12, 0.6, 3, 6, 4 } };
        double emf, r, r1, r2, r3;
        CircuitsPart a, v1, v2, s;
        Question outside, terminal, shut, emfQ, rise, zero;

        double Rp => r2 * r3 / (r2 + r3);
        double Rext => r1 + Rp;
        double I => emf / (Rext + r);
        double After => emf / (r1 + r2 + r);

        public override string Id => "exam-circuit-voltmeters";
        public override string Title => "What does each voltmeter read?";
        public override string Aim => "Work out the readings of a voltmeter across a battery and of a voltmeter across a switch, and explain how they change.";
        public override string[] Problem => new[]
        {
            $"A battery with an unknown emf has an internal resistance of {Num(r)} Ω. It is connected to three resistors, an ammeter A and a switch S. R₁ is {Num(r1)} Ω, R₂ is {Num(r2)} Ω and R₃ is {Num(r3)} Ω.",
            "Voltmeter V₁ is connected across the battery. Voltmeter V₂ is connected across switch S. Both voltmeters have a very high resistance.",
            $"Switch S is closed at first, and the reading on the ammeter is {Num(I)} A. The ammeter, the switch and the connecting wires have negligible resistance."
        };
        protected override string Try => "Use the switch. Watch the meters and the moving charge.";
        public override string[] PastPapers => new[] { "NSC November 2022 P1, question 8", "NSC May/June 2025 P1, question 8", "NSC November 2023 P1, question 1.8", "NSC November 2021 P1, question 8" };

        protected override void Build()
        {
            var x = Sets[Random.Next(Sets.Length)]; emf = x[0]; r = x[1]; r1 = x[2]; r2 = x[3]; r3 = x[4]; Pace = 1.4 / I; Lift = 2.2 / emf;
            v1 = Voltmeter("V₁", -2.6, 1.95, 1.2, 1.95, -1, () => !(s.Open ? rise : terminal).Closed); v1.At = 0.72;
            Battery("emf", $"r = {Num(r)} Ω", emf, r, -2.6, 0.85, 1.2, 0.85, -1);
            a = Ammeter("A", 1.2, 0.85, 2.7, 0.85, 1, () => s.Open && !zero.Closed); a.At = 0.42; Resistor($"R₁ = {Num(r1)} Ω", r1, 2.7, 0.85, 2.7, -0.2, -1);
            Resistor($"R₂ = {Num(r2)} Ω", r2, 0.2, -0.2, -2.6, -0.2, -1); s = Switch("S", true, 2.7, -1.5, 0.2, -1.5); s.At = 0.3; Resistor($"R₃ = {Num(r3)} Ω", r3, 0.2, -1.5, -2.6, -1.5);
            v2 = Voltmeter("V₂", 2.7, -0.85, 0.2, -0.85, 1, () => !(s.Open ? zero : shut).Closed);
            v2.At = 0.68; Wire(0.2, -0.2, 2.7, -0.2, 2.7, -0.85, 2.7, -1.5); Wire(0.2, -0.85, 0.2, -1.5); Wire(-2.6, -1.5, -2.6, -0.2, -2.6, 0.85, -2.6, 1.95); Wire(1.2, 0.85, 1.2, 1.95);
            Assemble(0, 11);
            SwitchButton("s", s, () => s.Open ? "S is open. Look where the charge still moves, and at the two sides of the switch." : "S is closed. Charge moves in both branches.");
            Ask();
            Message = "Find the two voltmeters. Which part is each one connected across?";
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Ohmic conductor", Marks = 2, Ask = "The three resistors are ohmic conductors. What does this mean?",
                Options = new[] { "The potential difference across each one is directly proportional to its current at constant temperature", "Their resistance increases when the current increases", "They have no resistance at constant temperature", "They all have the same resistance" },
                Why = "An ohmic conductor obeys Ohm's law: V ÷ I stays constant as long as the temperature is constant.",
                Slips = { new Slip { Option = 1, Code = "non-ohmic", Help = "That describes the filament of a bulb, which is non-ohmic." }, new Slip { Option = 2, Code = "no-resistance", Help = "Their resistances are given in the problem." }, new Slip { Option = 3, Code = "same", Help = "Different ohmic conductors can have different resistances." } }
            });
            Questions.Add(outside = new Question
            {
                Number = "1.2.1", Concept = "External resistance", Marks = 4, Unit = "Ω", Ask = "Switch S is closed. Calculate the total external resistance.", Answer = () => Rext,
                Slips =
                {
                    new Slip { Code = "all-series", Value = () => r1 + r2 + r3, Help = "The current splits between R₂ and R₃, so they are in parallel." }, new Slip { Code = "parallel-only", Value = () => Rp, Help = "Add R₁, which carries the whole current." },
                    new Slip { Code = "added-internal", Value = () => Rext + r, Help = "The question asks for the external resistance. Leave r out." }
                },
                Working = () => new[] { "1/R<sub>p</sub> = 1/R₂ + 1/R₃", $"1/R<sub>p</sub> = 1/{Num(r2)} + 1/{Num(r3)}, so R<sub>p</sub> = {Num(Rp)} Ω", $"R<sub>ext</sub> = {Num(r1)} + {Num(Rp)} = {Num(Rext)} Ω" },
                Show = See("S is closed. Follow the charge. Where does it split, and where does it join again?", false, (s, true))
            });
            Questions.Add(terminal = new Question
            {
                Number = "1.2.2", Concept = "Voltmeter across the battery", Marks = 3, Unit = "V", Ask = "Switch S is closed. Calculate the reading on voltmeter V₁.", Answer = () => I * Rext,
                Slips = { new Slip { Code = "parallel-only", Value = () => I * Rp, Help = "That is the potential difference across R₂ and R₃. V₁ is across all the external resistance." }, new Slip { Code = "lost-volts", Value = () => I * r, Help = "Those are the volts lost inside the battery." }, new Slip { Code = "emf", Value = () => emf, Help = "That is the emf. V₁ shows less, because current flows." } },
                Working = () => new[] { "V = IR<sub>ext</sub>", $"V = ({Num(I)})({Num(Rext)})", $"V = {Num(I * Rext)} V" },
                Show = See("V₁ shows a height between two points. Which slopes outside the battery make up the same height?", true, (s, true)),
                Prove = See("Read V₁ now.", false, (s, true))
            });
            Questions.Add(shut = new Question
            {
                Number = "1.2.3", Concept = "Voltmeter across a closed switch", Marks = 1, Unit = "V", WithinAmount = 0.001, Ask = "Write down the reading on voltmeter V₂ while switch S is closed.", Answer = () => 0,
                Slips = { new Slip { Code = "parallel-part", Value = () => I * Rp, Help = "That is the potential difference across R₂. V₂ is across the switch." } },
                Working = () => new[] { "The closed switch has no resistance.", "V = IR = I(0) = 0 V" },
                Show = See("S is closed. Look at the two ends of the switch. Is one of them higher than the other?", true, (s, true))
            });
            Questions.Add(emfQ = new Question
            {
                Number = "1.3", Concept = "Emf and the voltmeter reading", Marks = 2, Ask = "A learner says that the emf of the battery is equal to the reading on V₁ while S is closed. Is the learner correct? Choose the answer with the right reason.",
                Options = new[] { "No, because some volts are lost inside the battery when current flows", "Yes, because V₁ is connected across the battery", "No, because V₁ uses up some of the current", "Yes, because the internal resistance does not affect a voltmeter" },
                Why = "emf = V<sub>ext</sub> + Ir. As long as there is a current, V<sub>ext</sub> is less than the emf.",
                Slips = { new Slip { Option = 1, Code = "voltmeter-shows-emf", Help = "The internal resistance is inside the case, between the terminals that V₁ touches." }, new Slip { Option = 2, Code = "voltmeter-uses-current", Help = "A voltmeter has a very high resistance, so its current is almost zero. Think of the battery." }, new Slip { Option = 3, Code = "ignored-internal", Help = "The whole current goes through the internal resistance." } },
                Show = See("Compare the height that V₁ measures with the red emf line.", true, (s, true)),
                Prove = See($"The emf is V₁ + Ir = {Num(I * Rext)} + ({Num(I)})({Num(r)}) = {Num(emf)} V. The difference is the drop inside the battery.", true, (s, true))
            });
            Questions.Add(rise = new Question
            {
                Number = "1.4", Concept = "Voltmeter after the switch opens", Marks = 4, Ask = "Switch S is now opened. How does the reading on V₁ change, and why? Choose the best explanation.",
                Options = new[]
                {
                    "It increases: the total resistance increases, the current decreases, and fewer volts are lost inside the battery",
                    "It decreases: the total resistance increases, the current decreases, and V = IR gives a smaller potential difference",
                    "It remains the same: the emf of the battery does not change",
                    "It increases: the total resistance decreases, the current increases, and the battery supplies more volts"
                },
                Why = "V<sub>ext</sub> = emf − Ir. The emf and r are constant. A smaller current loses fewer volts, so V₁ increases.",
                Slips =
                {
                    new Slip { Option = 1, Code = "only-current-in-v-ir", Help = "In V = IR the resistance changed as well. Use V = emf − Ir, in which only I changes." }, new Slip { Option = 2, Code = "voltmeter-shows-emf", Help = "The emf is constant, but the lost volts are not." },
                    new Slip { Option = 3, Code = "less-resistors-less-resistance", Help = "The change is right, but check the reason. A parallel branch was taken away." }
                },
                Show = See("S is open. Look at the drop inside the battery. Then close S and compare.", true, (s, false)),
                Prove = See("Read V₁ now. Then close S and read it again.", false, (s, false))
            });
            Questions.Add(zero = new Question
            {
                Number = "1.5", Concept = "What is zero when the switch is open", Marks = 3, Ask = "Switch S is open. Choose every quantity that is now equal to zero.",
                Options = new[] { "The current in R₃", "The potential difference across R₃", "The reading on V₂", "The reading on the ammeter", "The resistance of R₃", "The volts lost inside the battery" },
                Rights = new[] { 0, 1 },
                Why = $"No charge can flow in the branch of R₃, so V = IR = 0 for R₃. The current still flows through R₁ and R₂. V₂ now has the same reading as a voltmeter across R₂: {Num(After * r2)} V.",
                Slips =
                {
                    new Slip { Option = 2, Code = "open-switch-no-pd", Help = "One side of the switch is joined to the start of R₂, and the other side to its end. Are they at the same potential?" }, new Slip { Option = 3, Code = "all-open", Help = "Is there still a complete path for the charge?" },
                    new Slip { Option = 4, Code = "resistance-zero", Help = "R₃ is still there, and it is still a resistor. Only its current changed." }, new Slip { Option = 5, Code = "no-lost-volts", Help = "The volts lost are Ir. Is the current in the battery zero?" }
                },
                Show = See("S is open. Look for charge that moves, and for slopes. Compare the heights of the two sides of the switch.", true, (s, false)),
                Prove = See("Read V₂ now. It is across the open switch.", false, (s, false))
            });
        }
    }
}
