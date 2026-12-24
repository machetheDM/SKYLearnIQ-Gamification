using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Two headlights and a starter motor on one car battery. Two sets of readings give the emf and the internal resistance.</summary>
    public class CircuitsCarBattery : CircuitsProblem
    {
        // emf, r, starter, its current, headlight, power of each headlight to one decimal
        static readonly double[][] Sets = { new[] { 12.6, 0.014, 0.07, 150, 8, 19.7 }, new[] { 12.4, 0.024, 0.1, 100, 8, 19 }, new[] { 12.6, 0.026, 0.1, 100, 6, 26 }, new[] { 12.2, 0.022, 0.1, 100, 9, 16.4 }, new[] { 12.6, 0.016, 0.11, 100, 6, 26.2 } };
        double emf, r, starter, big, lamp, watts;
        CircuitsPart v, a1, a2, s1, s2, light;
        Question volts, each, both, total, dim;

        double Vs => big * starter;
        double IL => Math.Sqrt(watts / lamp);
        double Vl => IL * lamp;
        double R => (Vl - Vs) / (big - 2 * IL);     // from the two sets of readings

        public override string Id => "exam-circuit-car-battery";
        public override string Title => "Headlights and the starter motor";
        public override string Aim => "Use two sets of readings to find the emf of a car battery, and explain why the headlights dim when the engine starts.";
        public override string[] Problem => new[]
        {
            $"The battery of a bakkie has an unknown emf and an unknown internal resistance r. It supplies two identical headlights, L₁ and L₂, and a starter motor M. The resistance of each headlight is {Num(lamp)} Ω and that of the starter motor is {Num(starter)} Ω.",
            $"When only switch S₂ is closed, the reading on ammeter A₂ is {Num(big)} A.",
            $"When only switch S₁ is closed, the power dissipated by each headlight is {Num(watts)} W.",
            "The ammeters and the connecting wires have negligible resistance. The voltmeter V has a very high resistance. Both switches are open at first."
        };
        protected override string Try => "Use the two switches. Watch the meters, the headlights and the moving charge.";
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 8", "NSC May/June 2023 P1, question 8", "NSC May/June 2021 P1, question 8" };
        public override string Model => base.Model + " Here the dots show the difference between the two currents much smaller than it is, so that you can see both. A real starter motor needs its largest current only while it begins to turn.";
        protected override double Speed(double amps) => 0.42 * Math.Pow(amps, 0.32);

        protected override void Build()
        {
            var x = Sets[Random.Next(Sets.Length)]; emf = x[0]; r = x[1]; starter = x[2]; big = x[3]; lamp = x[4]; watts = x[5]; Lift = 2.2 / emf;
            Battery("emf", "r", emf, r, 0, -1.4, 0, 1.4, 1);
            a1 = Ammeter("A₁", 0, 1.4, 2.75, 1.4, 1, () => !(s2.Open ? both : dim).Closed && !s1.Open);
            Wire(0, 1.4, -1.05, 1.4); a2 = Ammeter("A₂", -1.05, 1.4, -2.7, 1.4, -1, () => !s2.Open && !s1.Open && !dim.Closed);
            v = Voltmeter("V", -1.05, 1.4, -1.05, -1.4, -1, () => !(!s2.Open && s1.Open ? volts : total).Closed);
            a1.At = 0.54; a2.At = 0.52;
            light = Lamp("L₁", lamp, watts, 2.75, 0.5, 1.15, 0.5, 1, "CircuitsHeadlight"); Lamp("L₂", lamp, watts, 2.75, -0.45, 1.15, -0.45, 1, "CircuitsHeadlight");
            Wire(2.75, 1.4, 2.75, 0.5, 2.75, -0.45); Wire(1.15, 0.5, 1.15, -0.45, 1.15, -1.4);
            s1 = Switch("S₁", false, 1.15, -1.4, 0, -1.4);
            Motor("M", starter, -2.7, 1.4, -2.7, -1.4, 1);
            s2 = Switch("S₂", false, -2.7, -1.4, -1.05, -1.4); Wire(-1.05, -1.4, 0, -1.4); 
            Assemble();
            string Say() => s1.Open && s2.Open ? "Both switches are open. No charge flows, so the voltmeter shows the emf." : s2.Open ? "Only the headlights are on." : s1.Open ? "Only the starter motor is on. The current in the battery is very large." : "Both are on. Compare the headlights with how they were without the starter motor.";
            SwitchButton("s1", s1, Say); SwitchButton("s2", s2, Say);
            Ask();
            Message = "Close S₁ to switch on the headlights. Then close S₂ to start the engine.";
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define emf", Marks = 2, Ask = "Define the term emf of a battery.",
                Options = new[] { "The maximum energy supplied by the battery per unit charge", "The maximum energy supplied by the battery per unit time", "The potential difference across the battery while it delivers a current", "The maximum charge that the battery can deliver" },
                Why = "The emf is energy for each coulomb of charge. The voltmeter shows it only when no current flows.",
                Slips = { new Slip { Option = 1, Code = "per-time", Help = "Energy per unit time is power." }, new Slip { Option = 2, Code = "terminal-pd", Help = "While current flows, some energy is used inside the battery." }, new Slip { Option = 3, Code = "charge", Help = "The unit is the volt, which is a joule per coulomb." } },
                Show = See("Both switches are open. The battery is ready to lift the charge to the height of the red line, but no charge moves.", true, (s1, false), (s2, false))
            });
            Questions.Add(volts = new Question
            {
                Number = "1.2", Concept = "Voltmeter while starting", Marks = 3, Unit = "V", Ask = "Only switch S₂ is closed. Calculate the reading on the voltmeter.", Answer = () => Vs,
                Slips = { new Slip { Code = "divided", Value = () => big / starter, Help = "V = IR. Multiply the current by the resistance." } },
                Working = () => new[] { "The voltmeter is across the starter motor too.", "V = IR", $"V = ({Num(big)})({Num(starter)})", $"V = {Num(Vs)} V" },
                Show = See("Only S₂ is closed. Follow the leads of the voltmeter. Which component is it connected across, besides the battery?", false, (s1, false), (s2, true)),
                Prove = See("Read the voltmeter now. It is much lower than the red emf line, because a large current flows through r.", true, (s1, false), (s2, true))
            });
            Questions.Add(each = new Question
            {
                Number = "1.3.1", Concept = "Current in a headlight", Marks = 3, Unit = "A", Within = 0.015, Ask = "Only switch S₁ is closed. Calculate the current in L₁.", Answer = () => IL,
                Slips = { new Slip { Code = "forgot-root", Value = () => watts / lamp, Help = "P = I²R gives I². Take the square root." }, new Slip { Code = "used-both", Value = () => Math.Sqrt(2 * watts / lamp), Help = "The power that is given is for one headlight." }, new Slip { Code = "used-other-voltage", Value = () => Vs / lamp, Help = "That voltmeter reading was for S₂ closed. It is different now." } },
                Working = () => new[] { "P = I²R", $"{Num(watts)} = I²({Num(lamp)})", $"I = {Num(IL)} A" },
                Show = See("Only S₁ is closed. The headlights glow normally. Follow the charge through L₁.", false, (s1, true), (s2, false))
            });
            Questions.Add(both = new Question
            {
                Number = "1.3.2", Concept = "Ammeter in the headlight circuit", Marks = 1, Unit = "A", Within = 0.015, Ask = "Write down the reading on ammeter A₁ for the same moment.", Answer = () => 2 * IL,
                Slips = { new Slip { Code = "one-branch", Value = () => IL, Help = "A₁ is in the wire that feeds both headlights." } },
                Working = () => new[] { "The headlights are identical and in parallel, so each has the same current.", $"A₁ = 2({Num(IL)}) = {Num(2 * IL)} A" },
                Show = See("Look at the branch point after A₁. Where does the charge go?", false, (s1, true), (s2, false)),
                Prove = See("Read A₁ now. It shows the sum of the two currents.", false, (s1, true), (s2, false))
            });
            Questions.Add(total = new Question
            {
                Number = "1.4", Concept = "Emf from two sets of readings", Marks = 6, Unit = "V", Within = 0.006, Ask = "Calculate the emf of the battery. Use both sets of readings.", Answer = () => emf,
                Slips =
                {
                    new Slip { Code = "used-starter-voltage", Value = () => Vs, Help = "That is the potential difference across the terminals. Add the volts lost inside the battery." }
                },
                Working = () => new[]
                {
                    "The emf is the same in both cases: emf = V<sub>ext</sub> + Ir",
                    $"Only S₂ closed: emf = {Num(Vs)} + {Num(big)}r",
                    $"Only S₁ closed: V = IR = ({Num(IL, 3)})({Num(lamp)}) = {Num(Vl)} V, so emf = {Num(Vl)} + {Num(2 * IL)}r",
                    $"{Num(Vs)} + {Num(big)}r = {Num(Vl)} + {Num(2 * IL)}r", $"r = {Num(R, 3)} Ω", $"emf = {Num(Vs)} + ({Num(big)})({Num(R, 3)}) = {Num(Vs + big * R, 1)} V"
                },
                Show = See("The red line is the emf. It does not move when you open and close the switches. Only the drop inside the battery changes.", true, (s1, false), (s2, true)),
                Prove = See("Both switches are open. No volts are lost, so the voltmeter shows the emf. Read it now.", false, (s1, false), (s2, false))
            });
            Questions.Add(dim = new Question
            {
                Number = "1.5", Concept = "Headlights while the engine starts", Marks = 5, Ask = "Switch S₁ is closed. Now S₂ is closed too. How does the reading on A₁ change, and why? Choose the best explanation.",
                Options = new[]
                {
                    "It decreases: the total resistance decreases, the current in the battery increases, more volts are lost inside the battery, and the potential difference across the headlights decreases",
                    "It decreases: the total resistance increases, the current in the battery decreases, and less current is left for the headlights",
                    "It increases: the total resistance decreases, so the current in every branch increases",
                    "It remains the same: the headlights and the starter motor are in parallel, so the headlights still have the full emf"
                },
                Why = "A larger current through r means a larger Ir. Since V<sub>ext</sub> = emf − Ir, the headlights get a smaller potential difference and so a smaller current.",
                Slips =
                {
                    new Slip { Option = 1, Code = "more-branches-more-resistance", Help = "Another branch in parallel makes the total resistance smaller." },
                    new Slip { Option = 2, Code = "every-branch-increases", Help = "The current in the battery does increase. What does that do to the potential difference across its terminals?" },
                    new Slip { Option = 3, Code = "parallel-independent", Help = "Think of the volts lost inside the battery. Are they the same as before?" }
                },
                Show = See("Both switches are closed. Look how far the top wire is below the red emf line. Then open S₂ and compare.", true, (s1, true), (s2, true)),
                Prove = See("The headlights are dimmer, and A₁ shows less than it did without the starter motor. Open S₂ to compare.", false, (s1, true), (s2, true))
            });
        }
    }
}
