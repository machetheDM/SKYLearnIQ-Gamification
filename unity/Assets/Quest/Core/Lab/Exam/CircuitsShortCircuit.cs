using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A switch that bypasses a resistor, and a wire across a battery.</summary>
    public class CircuitsShortCircuit : CircuitsProblem
    {
        // emf, r, R₁, R₂. Both currents and the short-circuit current come out exactly.
        static readonly double[][] Sets = { new[] { 9, 0.5, 4, 5.5 }, new[] { 9, 0.5, 5.5, 3 }, new[] { 12, 0.5, 5.5, 4 }, new[] { 12, 0.5, 4.5, 3 }, new[] { 12, 0.5, 7.5, 4 }, new[] { 18, 0.5, 8.5, 6 } };
        double emf, r, r1, r2, hot;
        CircuitsPart a, v, s, wire; Emitter smoke;
        Question first, second, drop, large, heat;

        double Shut => emf / (r1 + r);
        double Open => emf / (r1 + r2 + r);
        double Short => emf / r;

        public override string Id => "exam-circuit-short-circuit";
        public override string Title => "The path with no resistance";
        public override string Aim => "See what a closed switch or a wire does to a resistor or a battery that it is connected across.";
        public override string[] Problem => new[]
        {
            $"A battery has an emf of {Num(emf)} V and an internal resistance of {Num(r)} Ω. It is connected to an ammeter A, a high-resistance voltmeter V, a switch S and two resistors, R₁ and R₂, of unknown resistance. The switch is connected across R₂.",
            $"When switch S is closed, the reading on the ammeter is {Num(Shut)} A. When switch S is open, the reading is {Num(Open)} A.",
            "The switch, the ammeter and the connecting wires have negligible resistance."
        };
        protected override string Try => "Use the switch and the wire. Watch the meters and the moving charge.";
        public override string[] PastPapers => new[] { "NSC May/June 2024 P1, question 8", "NSC May/June 2022 P1, question 8", "NSC November 2021 P1, question 8" };
        public override string Model => base.Model + " The current in a short circuit is much larger than the dots can show. A real battery would soon be damaged.";
        public override string[] Safety => new[] { "Never connect a wire across a battery. The battery and the wire can burn you, and the battery can burst." };

        protected override void Build()
        {
            var x = Sets[Random.Next(Sets.Length)]; emf = x[0]; r = x[1]; r1 = x[2]; r2 = x[3]; Pace = 1.2 / Shut; Lift = 2.2 / emf;
            v = Voltmeter("V", -2.6, 1.55, 2.6, 1.55, -1, () => wire.Open ? !drop.Closed : !large.Closed); v.At = 0.77;
            Battery($"emf = {Num(emf)} V", $"r = {Num(r)} Ω", emf, r, -2.6, 0.6, 2.6, 0.6, -1);
            a = Ammeter("A", -2.6, -1.45, -2.6, 0.6, 1, () => !wire.Open && !large.Closed);
            Resistor("R₁", r1, -0.6, -1.45, -2.6, -1.45); Resistor("R₂", r2, 2.6, -1.45, -0.6, -1.45).At = 0.6;
            s = Switch("S", true, 2.6, -0.55, -0.6, -0.55); s.At = 0.21;
            Wire(2.6, 0.6, 2.6, -0.55, 2.6, -1.45); Wire(-0.6, -0.55, -0.6, -1.45); Wire(-2.6, 0.6, -2.6, 1.55); Wire(2.6, 0.6, 2.6, 1.55);
            wire = Loose(2.6, 0.6, -2.6, 0.6);
            Assemble();
            SwitchButton("s", s, () => s.Open ? "S is open. All the charge must now go through R₂." : "S is closed. Look at the charge in the switch and in R₂.");
            var clip = Button("wire", "Wire", () => { wire.Open = !wire.Open; Change(); Message = wire.Open ? "The wire is off. The battery cools down." : "The wire joins the two ends of the battery. Look at the coil inside the battery."; });
            clip.Text = () => wire.Open ? "Connect a wire across the battery" : "Take the wire off";
            smoke = Scene.Emit(new Emitter { At = new V3(0.62, 0.75, 0.6), Speed = new V3(0, 0.55, 0), Life = 2.2, Size = 0.07, Grow = 0.09, Spread = 0.12, Wander = 0.12, Colour = "9CA3AF", Alpha = 0.5 });
            Ask();
            Message = "Open and close switch S. Watch R₂ and the ammeter.";
        }
        protected override void Reset() => wire.Open = true;
        protected override void Pose(double dt)
        {
            hot = wire.Open ? Math.Max(0, hot - dt) : Math.Min(2, hot + dt); smoke.Rate = !wire.Open && hot > 0.8 ? 14 : 0;
            base.Pose(dt);
        }
        Action Across(string say, bool height) => () => { See(say, height, (s, false))(); wire.Open = false; Change(); };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "No current in a bypassed resistor", Marks = 2, Ask = "When switch S is closed, there is no current in R₂. Why?",
                Options = new[] { "The closed switch has no resistance, so R₂ is short-circuited", "R₁ uses up the current before it reaches R₂", "The resistance of R₂ becomes zero when the switch is closed", "R₂ and the switch are in series, so the switch stops the current" },
                Why = "The two ends of R₂ are joined by a path with no resistance. The potential difference across R₂ is zero, so its current is zero.",
                Slips = { new Slip { Option = 1, Code = "current-used-up", Help = "Current is not used up. The same current returns to the battery." }, new Slip { Option = 2, Code = "resistance-changes", Help = "R₂ itself is not changed by the switch. What is changed is the path beside it." }, new Slip { Option = 3, Code = "series", Help = "Do both ends of the switch touch both ends of R₂?" } },
                Show = See("S is closed. Look at the two ends of R₂. Is there a slope for the charge to go down?", true, (s, true))
            });
            Questions.Add(first = new Question
            {
                Number = "1.2", Concept = "Resistance from the first reading", Marks = 4, Unit = "Ω", Ask = $"Switch S is closed and the ammeter reads {Num(Shut)} A. Calculate the resistance of R₁.", Answer = () => r1,
                Slips = { new Slip { Code = "forgot-internal", Value = () => emf / Shut, Help = "That is the total resistance. It includes the internal resistance." }, new Slip { Code = "added-internal", Value = () => emf / Shut + r, Help = "The total resistance already includes r." } },
                Working = () => new[] { "R₂ is short-circuited, so the external resistance is R₁ only.", "emf = I(R + r)", $"{Num(emf)} = {Num(Shut)}(R₁ + {Num(r)})", $"R₁ = {Num(r1)} Ω" },
                Show = See("S is closed. Follow the charge all the way round. Which resistances does it go through?", false, (s, true))
            });
            Questions.Add(second = new Question
            {
                Number = "1.3", Concept = "Resistance from the second reading", Marks = 4, Unit = "Ω", Ask = $"Switch S is now opened and the ammeter reads {Num(Open)} A. Calculate the resistance of R₂.", Answer = () => r2,
                Slips =
                {
                    new Slip { Code = "total-external", Value = () => r1 + r2, Help = "That is the total external resistance. R₁ is a part of it." }, new Slip { Code = "total", Value = () => emf / Open, Help = "That is the total resistance. Take away R₁ and r." },
                    new Slip { Code = "forgot-internal", Value = () => emf / Open - r1, Help = "Take away the internal resistance as well." }
                },
                Working = () => new[] { "emf = I(R + r)", $"{Num(emf)} = {Num(Open)}(R + {Num(r)})", $"R = {Num(r1 + r2)} Ω", $"R₁ and R₂ are in series now: R₂ = {Num(r1 + r2)} − {Num(r1)} = {Num(r2)} Ω" },
                Show = See("S is open. Follow the charge all the way round again. What is new?", false, (s, false)),
                Prove = See($"Together, r, R₁ and R₂ bring the charge down {Num(emf)} V. A current of {Num(Open)} A in {Num(r2)} Ω needs {Num(Open * r2)} V.", true, (s, false))
            });
            Questions.Add(drop = new Question
            {
                Number = "1.4", Concept = "Voltmeter when the switch closes", Marks = 4, Ask = "Switch S is closed again. How does the reading on the voltmeter change, and why? Choose the best explanation.",
                Options = new[]
                {
                    "It decreases: the total resistance decreases, the current increases, and more volts are lost inside the battery",
                    "It increases: the total resistance decreases, the current increases, and V = IR gives a larger potential difference",
                    "It remains the same: the voltmeter is connected across the battery, so it always shows the emf",
                    "It decreases: the total resistance increases, so the current and the potential difference both decrease"
                },
                Why = "V<sub>ext</sub> = emf − Ir. The emf and r are constant, so a larger current gives a smaller reading.",
                Slips =
                {
                    new Slip { Option = 1, Code = "only-current-in-v-ir", Help = "In V = IR the external resistance has also changed. Use V = emf − Ir, in which only I changes." },
                    new Slip { Option = 2, Code = "voltmeter-shows-emf", Help = "It shows the emf only when no current flows in the battery." },
                    new Slip { Option = 3, Code = "resistance-increases", Help = "R₂ is bypassed when S is closed. Is the total resistance larger or smaller?" }
                },
                Show = See("S is closed. Look at the drop inside the battery, below the red emf line. Then open S and compare.", true, (s, true)),
                Prove = See("Open and close S, and read the voltmeter each time.", false, (s, true))
            });
            Questions.Add(large = new Question
            {
                Number = "1.5.1", Concept = "Short-circuit current", Marks = 3, Unit = "A", Ask = "Switch S is open. A learner now connects a wire of negligible resistance across the battery by mistake. Calculate the current in the battery.", Answer = () => Short,
                Slips = { new Slip { Code = "ignored-the-wire", Value = () => Open, Help = "The wire is a path with no resistance, so the external resistance is zero." }, new Slip { Code = "resistor-one", Value = () => emf / r1, Help = "R₁ is bypassed too. What resistance is left?" } },
                Working = () => new[] { "The external resistance is 0 Ω.", "emf = I(R + r)", $"{Num(emf)} = I(0 + {Num(r)})", $"I = {Num(Short)} A" },
                Show = Across("The wire joins the two ends of the battery. Which path does the charge take?", false)
            });
            Questions.Add(heat = new Question
            {
                Number = "1.5.2", Concept = "Why the battery becomes hot", Marks = 3, Ask = "The battery quickly becomes very hot. Why?",
                Options = new[]
                {
                    "The total resistance is very small, so the current is very large, and a large current produces much heat in the internal resistance",
                    "The wire has a large resistance, so it produces heat that warms the battery",
                    "The emf of the battery increases, so more energy is given to each coulomb",
                    "The current cannot get out of the battery, so it collects inside as heat"
                },
                Why = "P = I²r. Here r stays the same, but the current is many times larger than before.",
                Slips = { new Slip { Option = 1, Code = "wire-resists", Help = "The resistance of the wire is negligible." }, new Slip { Option = 2, Code = "emf-changes", Help = "The emf stays the same. What does change?" }, new Slip { Option = 3, Code = "current-collects", Help = "The current in the battery and in the wire is the same." } },
                Show = Across("The outside of the circuit has no height left. The whole emf is lost inside the battery.", true),
                Prove = Across($"The power inside the battery is I²r = ({Num(Short)})²({Num(r)}) = {Num(Short * Short * r)} W. With S open it was only {Num(Open * Open * r)} W.", false)
            });
        }
    }
}
