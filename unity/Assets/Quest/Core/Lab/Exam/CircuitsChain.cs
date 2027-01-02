using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The "what changes, and why" questions of question 8, built as a chain. Every sitting from June 2023 to November 2026 asks
    /// one, and they are growing (41 marks; docs/exam-scenarios/paper1-subquestions.md). One circuit, three changes: a switch
    /// adds a parallel branch, a rheostat in series is turned up, and the battery warms so that its internal resistance grows.
    /// Each explanation is a chain of links: total resistance, current, lost volts, then the reading. The last questions find
    /// the emf and the internal resistance from two pairs of readings.
    /// </summary>
    public class CircuitsChain : CircuitsProblem
    {
        // emf, r, R₁ (rheostat at first), R₂, R₃. The readings come out to two decimals or fewer.
        static readonly double[][] Sets = { new[] { 12, 1, 4, 6, 3.0 }, new[] { 9, 0.5, 3, 6, 6 }, new[] { 12, 1, 5, 4, 4.0 }, new[] { 6, 0.5, 2, 6, 3 }, new[] { 9, 1, 4, 12, 6.0 }, new[] { 12, 0.5, 3, 6, 3 } };
        public const string Up = "increases", Down = "decreases", Same = "stays the same";
        double emf, r, r1, r2, r3;
        CircuitsPart s, a, a2, v, slide, inner; LabSlider ohms; bool warm;
        Question chainV, chainA2, inside, emfQ, rheostat, warmQ;

        public double Rp(bool closed) => closed ? r2 * r3 / (r2 + r3) : r2;
        public double I(bool closed, double rheo, double rIn) => emf / (rheo + Rp(closed) + rIn);
        public double V(bool closed, double rheo, double rIn) => emf - I(closed, rheo, rIn) * rIn;
        public double A2(bool closed, double rheo, double rIn) => I(closed, rheo, rIn) * Rp(closed) / r2;
        public double Emf => emf; public double Inner => r; public double R1 => r1;

        public override string Id => "exam-circuit-chain";
        public override string Title => "What changes, and why: build the chain";
        public override string Aim => "Explain what a switch, a rheostat and a warm battery do to the meters, one link at a time: total resistance, current, lost volts, reading. Then find the emf and the internal resistance.";
        public override string[] Problem => new[]
        {
            $"A battery with an unknown emf and internal resistance r is connected to a rheostat R₁, resistors R₂ = {Num(r2)} Ω and R₃ = {Num(r3)} Ω, a switch S and two ammeters, A and A₂. Voltmeter V is connected across the battery.",
            $"The rheostat is set to {Num(r1)} Ω. The meters are ideal and the connecting wires have negligible resistance. Switch S is open at first.",
            "In the questions, choose increases, decreases or stays the same for each link of the chain."
        };
        protected override string Try => "Close switch S, move the rheostat and warm the battery. Watch the meters, the moving charge and the heights.";
        public override string[] PastPapers => new[] { "NSC November 2026 P1, question 8.1.4", "NSC May/June 2026 P1, question 8.2.2", "NSC November 2025 P1, question 8.5", "NSC May/June 2025 P1, question 8.4", "NSC May/June 2023 P1, question 8.4" };
        public override string[] DataSheet => new[] { "emf = I(R + r)", "emf = V<sub>terminal</sub> + Ir", "R = V / I", "R<sub>s</sub> = R₁ + R₂ + ...", "1/R<sub>p</sub> = 1/R₁ + 1/R₂ + ..." };

        protected override void Build()
        {
            var x = Sets[Random.Next(Sets.Length)]; emf = x[0]; r = x[1]; r1 = x[2]; r2 = x[3]; r3 = x[4];
            Pace = 1.2 / I(true, r1, r); Lift = 2.2 / emf;
            v = Voltmeter("V", -2.6, 1.55, 2.6, 1.55, -1, () => !chainV.Closed); v.At = 0.77;
            var cell = Battery("emf", "r", emf, r, -2.6, 0.6, 2.6, 0.6); inner = InnerOf(cell);
            a = Ammeter("A", 2.6, 0.6, 2.6, -1.4, -1, () => !chainV.Closed);
            slide = Rheostat("R₁", r1, 2.6, -1.4, 0.6, -1.4);
            s = Switch("S", false, 0.6, -1.4, -0.8, -1.4); Resistor($"R₃ = {Num(r3)} Ω", r3, -0.8, -1.4, -2.6, -1.4);
            a2 = Ammeter("A₂", 0.6, -0.4, -0.6, -0.4, 1, () => !chainA2.Closed); Resistor($"R₂ = {Num(r2)} Ω", r2, -0.6, -0.4, -2.6, -0.4);
            Wire(0.6, -1.4, 0.6, -0.4); Wire(-2.6, -1.4, -2.6, -0.4, -2.6, 0.6, -2.6, 1.55); Wire(2.6, 0.6, 2.6, 1.55);
            Assemble(0, 10.8);
            SwitchButton("s", s, () => s.Open ? "S is open: all the current goes through R₂." : "S is closed: the current splits between R₂ and R₃. Compare the speed of the charge in the battery.");
            ohms = Slider("ohms", "Resistance of the rheostat R₁", 1, 12, 0.5, r1, "Ω", () => { Change(); Message = "Watch the ammeter and the voltmeter as the rheostat changes."; }); slide.Prop.Tap = "ohms";
            var w = Button("warm", "Warm the battery", () => { warm = !warm; Change(); Message = warm ? "The battery is warm: its internal resistance has doubled. Look at the slope inside the battery." : "The battery is cool again."; });
            w.Text = () => warm ? "Cool the battery" : "Warm the battery (r doubles)";
            Ask();
            Message = "Switch S is open. Close it, and watch the moving charge. The meters show their readings once you have answered the questions about them.";
        }

        protected override void Reset() { warm = false; ohms.Set(r1); }

        protected override void Pose(double dt)
        {
            slide.Value = Math.Max(0.1, ohms.Value); inner.Value = warm ? 2 * r : r; Net.Solve();
            slide.Prop["Slider"].Move = new V3(-0.75 + 1.5 * (ohms.Value - 1) / 11, 0, 0);
            base.Pose(dt);
        }

        Action With(string say, bool closed, double rheo, bool hot) => () => { See(say, true, (s, closed))(); ohms.Set(rheo); warm = hot; Change(); Message = say; };

        /// <summary>One link of a chain: what changes, and the three choices.</summary>
        static Gap Link(string right, string help) => new Gap(right, right == Up ? Down : Up, Same) { Help = help };

        void Ask()
        {
            Questions.Add(chainV = new Question
            {
                Number = "1.1", Concept = "Chain: voltmeter after a branch is added", Marks = 4, KeepOrder = true,
                Ask = "Switch S is now closed. How does the reading on voltmeter V change? Explain, link by link.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Link", "Change" },
                    Rows = new[] { "The total resistance of the circuit | [0]", "The current in the battery | [1]", "The lost volts, Ir | [2]", "The reading on V = emf − Ir | [3]" },
                    All = new[]
                    {
                        Link(Down, "R₃ adds a second path in parallel with R₂: more paths, less resistance."),
                        Link(Up, "The emf stays the same and the resistance is smaller, so I = emf / (R + r) is larger."),
                        Link(Up, "r stays the same and the current is larger, so Ir is larger."),
                        Link(Down, "The emf stays the same, and more of it is lost inside the battery.")
                    }
                },
                Why = "Closing S puts R₃ in parallel with R₂, so the total resistance decreases. The current increases, so the lost volts Ir increase, and the reading on V = emf − Ir decreases.",
                Show = With("S is closed. Compare the speed of the charge in the battery, and the slope inside the battery, with S open.", true, r1, false),
                Prove = With("Open and close S: the voltmeter reads less with S closed, and the ammeter more.", true, r1, false)
            });
            Questions.Add(chainA2 = new Question
            {
                Number = "1.2", Concept = "Chain: ammeter in a branch", Marks = 4, KeepOrder = true,
                Ask = "Switch S is closed. How does the reading on ammeter A₂ change? Explain, link by link.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Link", "Change" },
                    Rows = new[] { "The current in R₁ | [0]", "The potential difference across R₁, IR₁ | [1]", "The potential difference across R₂ (the terminal pd − IR₁) | [2]", "The reading on A₂ = V(R₂) / R₂ | [3]" },
                    All = new[]
                    {
                        Link(Up, "All the current of the battery goes through R₁, and it has increased."),
                        Link(Up, "R₁ stays the same and the current is larger."),
                        Link(Down, "The terminal pd has decreased and more of it is used by R₁, so less is left for the parallel part."),
                        Link(Down, "R₂ stays the same and the potential difference across it is smaller.")
                    }
                },
                Why = "The current through R₁ increases, so IR₁ increases. The terminal potential difference decreases, so the potential difference across the parallel part decreases, and so does the current in R₂.",
                Show = With("Look at the heights: how far does the potential drop across R₁, and how much is left for R₂?", true, r1, false),
                Prove = With("A₂ reads less with S closed, although A reads more: the current in R₂ decreases.", true, r1, false)
            });
            double iOpen = I(false, r1, r), vOpen = V(false, r1, r), iClosed = I(true, r1, r), vClosed = V(true, r1, r);
            Questions.Add(inside = new Question
            {
                Number = "1.3", Concept = "Internal resistance from two readings", Marks = 4, Unit = "Ω",
                Ask = $"With S open, V reads {Num(vOpen)} V and A reads {Num(iOpen)} A. With S closed, V reads {Num(vClosed)} V and A reads {Num(iClosed)} A. Calculate the internal resistance of the battery.",
                Answer = () => r,
                Slips =
                {
                    new Slip { Code = "v-over-i", Value = () => vOpen / iOpen, Help = "V / I gives the external resistance. The internal resistance comes from how much V drops when the current grows." },
                    new Slip { Code = "difference-upside-down", Value = () => (iClosed - iOpen) / (vOpen - vClosed), Help = "r = the drop in V divided by the rise in I." }
                },
                Working = () => new[] { "emf = V + Ir for both pairs of readings, and the emf is the same:", $"{Num(vOpen)} + {Num(iOpen)}r = {Num(vClosed)} + {Num(iClosed)}r", $"r = ({Num(vOpen)} − {Num(vClosed)}) / ({Num(iClosed)} − {Num(iOpen)}) = {Num(r)} Ω" },
                Show = With("Open and close S and compare both meters: how much does V drop for the extra current?", false, r1, false),
                Prove = With($"The slope inside the battery is Ir: {Num(iClosed)} × {Num(r)} = {Num(iClosed * r)} V with S closed.", true, r1, false)
            });
            Questions.Add(emfQ = new Question
            {
                Number = "1.4", Concept = "emf from a reading", Marks = 2, Unit = "V",
                Ask = "Use your answer to 1.3. Calculate the emf of the battery.",
                Answer = () => emf,
                Slips = { new Slip { Code = "terminal-for-emf", Value = () => vOpen, Help = "That is the terminal potential difference. Add the lost volts Ir." }, new Slip { Code = "lost-volts-subtracted", Value = () => vOpen - iOpen * r, Help = "emf = V + Ir: the lost volts are added." } },
                Working = () => new[] { "emf = V + Ir", $"emf = {Num(vOpen)} + ({Num(iOpen)})({Num(r)})", $"emf = {Num(emf)} V" },
                Show = With("S is open. The red dashed line is the emf: the terminal pd plus the drop inside the battery.", false, r1, false),
                Prove = With($"{Num(vOpen)} V + {Num(iOpen * r)} V = {Num(emf)} V.", false, r1, false)
            });
            double up = r1 + 4;
            Questions.Add(rheostat = new Question
            {
                Number = "1.5", Concept = "Chain: the rheostat is turned up", Marks = 4, KeepOrder = true,
                Ask = $"Switch S is open again, and the resistance of the rheostat is increased to {Num(up)} Ω. How does the reading on V change? Explain, link by link.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Link", "Change" },
                    Rows = new[] { "The total resistance of the circuit | [0]", "The current in the battery | [1]", "The lost volts, Ir | [2]", "The reading on V = emf − Ir | [3]" },
                    All = new[]
                    {
                        Link(Up, "The rheostat is in series: a larger resistance in series makes the total larger."),
                        Link(Down, "The emf stays the same and the resistance is larger, so the current is smaller."),
                        Link(Down, "r stays the same and the current is smaller."),
                        Link(Up, "Less of the emf is lost inside the battery, so the terminal pd is larger.")
                    }
                },
                Why = "The total resistance increases, so the current decreases. Fewer volts are lost inside the battery, so the reading on V increases.",
                Show = With($"S is open. Move the rheostat up to {Num(up)} Ω and watch the speed of the charge.", false, up, false),
                Prove = With($"With {Num(up)} Ω the voltmeter reads more and the ammeter less than with {Num(r1)} Ω.", false, up, false)
            });
            Questions.Add(warmQ = new Question
            {
                Number = "1.6", Concept = "A warm battery", Marks = 3,
                Ask = "The rheostat is set back, and the battery warms up so that its internal resistance increases. What happens to the reading on V, and why?",
                Options = new[]
                {
                    "It decreases: the current decreases, but the lost volts increase, so the terminal pd decreases",
                    "It increases: the current decreases, so fewer volts are lost inside the battery",
                    "It stays the same: the emf of the battery stays the same",
                    "It decreases: the emf of the battery decreases when it is warm"
                },
                Why = "The total resistance increases, so the current decreases. The external resistance is the same, so V = IR decreases; the rest of the emf is lost inside the battery.",
                Slips =
                {
                    new Slip { Option = 1, Code = "lost-volts-follow-current", Help = "r itself is larger now. Use V = IR for the outside: R is the same and I is smaller." },
                    new Slip { Option = 2, Code = "terminal-equals-emf", Help = "The voltmeter shows the terminal pd, not the emf. Some of the emf is lost inside the battery." },
                    new Slip { Option = 3, Code = "emf-changes", Help = "In these questions the emf stays the same. What changes is how much of it is lost inside." }
                },
                Show = With("The battery is warm: its internal resistance has doubled. Look at the slope inside the battery.", false, r1, true),
                Prove = With("Warm and cool the battery: the voltmeter reads less when it is warm.", false, r1, true)
            });
        }

        // ---- for the tests
        public CircuitsPart Meter(string name) => new[] { a, a2, v }.First(p => p.Name == name);
        public bool Warm { get => warm; set { warm = value; Change(); } }
        public LabSlider Rheo => ohms;
    }
}
