using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Four resistors, one power and one ammeter reading: find a resistance and the internal resistance.</summary>
    public class CircuitsFourResistors : CircuitsProblem
    {
        // emf, r, R₁, R₂, R₃, R₄. The currents and the power come out to two decimals or fewer.
        static readonly double[][] Sets = { new[] { 18, 0.25, 5, 2, 4, 10 }, new[] { 18, 1, 5, 2, 4, 12.0 }, new[] { 24, 0.8, 4, 3, 5, 12 }, new[] { 24, 1, 5, 4, 6, 15.0 }, new[] { 18, 0.4, 5, 6, 3, 6 }, new[] { 12, 0.5, 4, 2, 4, 2 } };
        double emf, r, r1, r2, r3, r4;
        CircuitsPart a1, a2, s, first;
        Question main, unknown, inner, compare, after;

        double Rs => r2 + r3;
        double Rp => Rs * r4 / (Rs + r4);
        double I => emf / (r1 + Rp + r);
        double Ib => I * r4 / (Rs + r4);
        double P => I * I * r1;
        double Vp => Ib * Rs;

        public override string Id => "exam-circuit-four-resistors";
        public override string Title => "From one power and one ammeter to the whole circuit";
        public override string Aim => "Find an unknown resistance and the internal resistance of a battery from the power of one resistor and the current in one branch.";
        public override string[] Problem => new[]
        {
            $"A battery with an emf of {Num(emf)} V and an unknown internal resistance r is connected to four resistors, as shown. R₁ is {Num(r1)} Ω, R₂ is {Num(r2)} Ω and R₃ is {Num(r3)} Ω. The resistance of R₄ is unknown.",
            $"When switch S is closed, the reading on ammeter A₂ is {Num(Ib)} A and the power dissipated by R₁ is {Num(P)} W.",
            "The ammeters and the connecting wires have negligible resistance."
        };
        protected override string Try => "Use the switch. Watch the meters and the moving charge.";
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 8.1", "NSC November 2022 P1, question 8", "NSC November 2015 P1, question 9" };

        protected override void Build()
        {
            var x = Sets[Random.Next(Sets.Length)]; emf = x[0]; r = x[1]; r1 = x[2]; r2 = x[3]; r3 = x[4]; r4 = x[5]; Pace = 1.4 / I; Lift = 2.2 / emf;
            Battery($"emf = {Num(emf)} V", "r", emf, r, -2.7, 1.35, 0.8, 1.35);
            first = Resistor($"R₁ = {Num(r1)} Ω", r1, 0.8, 1.35, 2.7, 1.35); first.Rated = P;
            a1 = Ammeter("A₁", -2.7, 0, -2.7, 1.35, 1, () => !(s.Open ? after : main).Closed);
            a2 = Ammeter("A₂", 2.7, 0, 1.1, 0, 1, () => s.Open && !after.Closed); Resistor($"R₂ = {Num(r2)} Ω", r2, 1.1, 0, -0.8, 0); Resistor($"R₃ = {Num(r3)} Ω", r3, -0.8, 0, -2.7, 0);
            s = Switch("S", true, 2.7, -1.3, 0.2, -1.3); Resistor("R₄", r4, 0.2, -1.3, -2.7, -1.3);
            Wire(2.7, 1.35, 2.7, 0, 2.7, -1.3); Wire(-2.7, -1.3, -2.7, 0);
            Assemble();
            SwitchButton("s", s, () => s.Open ? "S is open. R₄ carries no current now." : "S is closed. The current splits between the two branches.");
            Ask();
            Message = "Follow the charge from the battery through R₁ to the branch point.";
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Meaning of an emf", Marks = 2, Ask = $"What is meant by an emf of {Num(emf)} V?",
                Options = new[] { $"The battery supplies a maximum of {Num(emf)} J of energy to each coulomb of charge", $"The battery supplies {Num(emf)} J of energy in each second", $"The battery supplies {Num(emf)} C of charge for each joule of energy", $"The potential difference across the battery is {Num(emf)} V for any current" },
                Why = "1 V is 1 J·C⁻¹. The emf is the maximum energy supplied per unit charge.",
                Slips = { new Slip { Option = 1, Code = "per-second", Help = "Energy in each second is power, in watts." }, new Slip { Option = 2, Code = "upside-down", Help = "1 V is one joule per coulomb." }, new Slip { Option = 3, Code = "terminal-pd", Help = "When current flows, some volts are lost inside the battery." } },
                Show = See("The battery lifts each coulomb of charge to the red line. This height is the emf.", true, (s, true))
            });
            Questions.Add(main = new Question
            {
                Number = "1.2.1", Concept = "Current from power", Marks = 3, Unit = "A", Ask = "Calculate the current in R₁.", Answer = () => I,
                Slips = { new Slip { Code = "forgot-root", Value = () => P / r1, Help = "P = I²R gives I². Take the square root." }, new Slip { Code = "used-emf", Value = () => P / emf, Help = "In P = VI, V must be the potential difference across R₁. It is not the emf." }, new Slip { Code = "ammeter-two", Value = () => Ib, Help = "A₂ is after the branch point. It shows only a part of the current." } },
                Working = () => new[] { "P = I²R", $"{Num(P)} = I²({Num(r1)})", $"I = {Num(I)} A" },
                Show = See("R₁ is before the branch point. Compare the speed of the charge in R₁ and in A₂.", false, (s, true)),
                Prove = See("A₁ carries the whole current back to the battery. It is the same as the current in R₁. Read it now.", false, (s, true))
            });
            Questions.Add(unknown = new Question
            {
                Number = "1.2.2", Concept = "Unknown resistor in a branch", Marks = 4, Unit = "Ω", Ask = "Calculate the resistance of R₄.", Answer = () => r4,
                Slips =
                {
                    new Slip { Code = "total-current", Value = () => Vp / I, Help = "That is the resistance of the whole parallel part. Use only the current in R₄." }, new Slip { Code = "one-resistor-only", Value = () => Ib * r3 / (I - Ib), Help = "The potential difference across R₄ is the same as across R₂ and R₃ together." },
                    new Slip { Code = "same-current", Value = () => Vp / Ib, Help = "The two branches have different currents. Subtract to find the current in R₄." }
                },
                Working = () => new[] { $"Current in R₄: {Num(I)} − {Num(Ib)} = {Num(I - Ib)} A", $"V<sub>p</sub> = I(R₂ + R₃) = ({Num(Ib)})({Num(r2)} + {Num(r3)}) = {Num(Vp)} V", "R = V / I", $"R₄ = {Num(Vp)} / {Num(I - Ib)} = {Num(r4)} Ω" },
                Show = See("The branch with R₂ and R₃ goes down in two steps. R₄ goes down in one step. Compare where they start and end.", true, (s, true))
            });
            Questions.Add(inner = new Question
            {
                Number = "1.3", Concept = "Internal resistance", Marks = 5, Unit = "Ω", Within = 0.05, Ask = "Calculate the internal resistance of the battery.", Answer = () => r,
                Slips =
                {
                    new Slip { Code = "total-resistance", Value = () => emf / I, Help = "That is the total resistance. Take away the external resistance." }, new Slip { Code = "lost-volts", Value = () => I * r, Help = "Those are the lost volts, Ir. Divide by the current." },
                    new Slip { Code = "left-out-series", Value = () => emf / I - Rp, Help = "R₁ is a part of the external resistance." }
                },
                Working = () => new[] { "emf = V<sub>ext</sub> + Ir", $"V<sub>R1</sub> = IR₁ = ({Num(I)})({Num(r1)}) = {Num(I * r1)} V", $"V<sub>ext</sub> = {Num(I * r1)} + {Num(Vp)} = {Num(I * r1 + Vp)} V", $"{Num(emf)} = {Num(I * r1 + Vp)} + {Num(I)}r", $"r = {Num(r)} Ω" },
                Show = See("The charge goes down from the red line in three steps: inside the battery, in R₁, and in one of the branches.", true, (s, true))
            });
            Questions.Add(compare = new Question
            {
                Number = "1.4", Concept = "Compare potential differences", Marks = 2, Ask = "How does the potential difference across R₂ compare with that across R₄? Choose the answer with the right reason.",
                Options = new[] { "Less than, because V across R₂ plus V across R₃ equals V across R₄", "Equal to, because the branches are in parallel", "Greater than, because the current goes through R₂ first", "Less than, because the current in R₂ is used up by R₃" },
                Why = "The whole branch with R₂ and R₃ has the same potential difference as R₄. R₂ alone has only a part of it.",
                Slips = { new Slip { Option = 1, Code = "parallel-to-one", Help = "R₄ is in parallel with R₂ and R₃ together, not with R₂ alone." }, new Slip { Option = 2, Code = "first-gets-more", Help = "Add the two steps of the upper branch. What must they be equal to?" }, new Slip { Option = 3, Code = "current-used-up", Help = "The current in R₂ and in R₃ is the same." } },
                Show = See("Compare the height of the slope of R₂ with the height of the slope of R₄.", true, (s, true))
            });
            Questions.Add(after = new Question
            {
                Number = "1.5", Concept = "Power after the switch opens", Marks = 2, Ask = "Switch S is now opened. How is the power dissipated by R₁ affected? Choose the answer with the right reason.",
                Options = new[] { "It decreases, because the total resistance increases and the current in R₁ decreases", "It increases, because R₁ no longer shares the current with R₄", "It remains the same, because the resistance of R₁ is constant", "It becomes zero, because the circuit is open" },
                Why = "Without the branch of R₄, the total resistance is larger. The current is smaller, and P = I²R₁.",
                Slips = { new Slip { Option = 1, Code = "less-sharing", Help = "R₁ carries the whole current of the battery. Does that current become larger or smaller?" }, new Slip { Option = 2, Code = "resistance-only", Help = "Power also depends on the current." }, new Slip { Option = 3, Code = "all-open", Help = "There is still a complete path through R₂ and R₃." } },
                Show = See("S is open. Compare the speed of the charge in R₁ with how it was when S was closed.", false, (s, false)),
                Prove = See("A₁ shows a smaller current now. Close S to compare.", false, (s, false))
            });
        }
    }
}
