using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, electric circuits. Every Grade 10 November paper counted in docs/physical-sciences-grade-10-plan.md has one circuit:
    /// an ideal battery, a resistor in series and a parallel pair, an ammeter and voltmeters. The chain is always the same: the parallel
    /// part, the total resistance, the reading on the ammeter, the potential difference across each part, the current in one branch,
    /// then the charge that flows in a time (Q = IΔt) or the energy that a part changes (W = QV). There is no internal resistance and
    /// no power in Grade 10. The learner takes each step as a choice; each wrong choice is a slip the memos name, with its own help.
    /// The second kind predicts what the meters do when the switch in one branch opens.
    /// </summary>
    public class CircuitChain10 : Experiment, IGrade10
    {
        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; }
        public static readonly string[] Kinds = { "Calculate the readings", "Predict: the switch opens" };
        public double Emf, R1, R2, R3, Rp, RTotal, I, V1, Vp, I3, Seconds, Q, W;
        public readonly List<Move> Steps = new List<Move>(); int done, solved, tries;
        Plane plane; readonly Dictionary<string, Name> tags = new Dictionary<string, Name>(); Outline switchLine; Name result; LabChoice kind, pick;

        public override string Id => "circuit-chain-10";
        public override string Title => "One circuit, one chain: meters, charge and energy";
        public override string Topic => "Electric circuits";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Work out every meter reading of a series–parallel circuit in the same order each time, then the charge that flows and the energy changed, and predict what the meters do when a switch opens.";
        public override string[] Method => new[]
        {
            "Choose a kind of problem. Read the circuit: the battery, R₁ in series, and R₂ and R₃ in parallel.",
            "Choose the answer to each step. A wrong choice gives help. Each meter shows its reading when its step is done.",
            "When the chain is finished, press New circuit for new values.",
            "Then answer the questions."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The resistors and the switch"), ("Dependent", "The meter readings"), ("Controlled", "The emf of the battery, which has no internal resistance") };
        public override string[] Safety => new[] { "Connect an ammeter in series and a voltmeter in parallel. An ammeter across a battery can burn out.", "Switch off between readings: resistors get hot." };
        public override string Model => "The battery, the wires and the ammeter have no resistance, and the voltmeters draw no current, as in the exam.";
        public override string[] DataSheet => new[] { "R = V/I", "R<sub>s</sub> = R<sub>1</sub> + R<sub>2</sub> + …", "1/R<sub>p</sub> = 1/R<sub>1</sub> + 1/R<sub>2</sub> + …", "Q = IΔt", "V = W/Q" };

        public int Done => done; public bool Solved => done == Steps.Count; public int KindNow => kind.Index;

        protected override void Build()
        {
            Scene.Look(0, 1.95, 0, 8.8, 0, 2);
            plane = new Plane(Scene, 0, 10, 0, 7, 0.55, 0.55, new V3(-2.75, 0.05, 0)) { Grid = false, Numbers = false, Axes = false, BoardAlpha = 0.97 };
            void Wire(params (double, double)[] p) => plane.Line("0F172A", p).Pixels = 2.5;
            Wire((1, 5), (4, 5)); Wire((5.5, 5), (7, 5)); Wire((7, 5), (7, 6)); Wire((7, 6), (9, 6)); Wire((7, 5), (7, 4)); Wire((7, 4), (9, 4)); Wire((9, 6), (9, 4));
            Wire((9, 5), (9.5, 5)); Wire((9.5, 5), (9.5, 1)); Wire((9.5, 1), (5.5, 1)); Wire((4.5, 1), (1, 1)); Wire((1, 1), (1, 5));
            plane.Polygon("0F172A", "FDE68A", (4, 4.75), (5.5, 4.75), (5.5, 5.25), (4, 5.25));                         // R1
            plane.Polygon("0F172A", "FDE68A", (7.5, 5.75), (8.5, 5.75), (8.5, 6.25), (7.5, 6.25));                     // R2
            plane.Polygon("0F172A", "FDE68A", (7.5, 3.75), (8.5, 3.75), (8.5, 4.25), (7.5, 4.25));                     // R3
            plane.Line("0F172A", (5.2, 0.6), (5.2, 1.4)).Pixels = 3; plane.Line("0F172A", (4.9, 0.8), (4.9, 1.2)).Pixels = 5;   // the battery
            plane.Circle("0F172A", 2.5, 5, 0.35, "FFFFFF"); plane.Circle("0F172A", 4.75, 3.6, 0.35, "FFFFFF"); plane.Circle("0F172A", 8, 2.6, 0.35, "FFFFFF"); plane.Circle("0F172A", 3, 2.5, 0.35, "FFFFFF");
            Wire((4, 5), (4, 3.6)); Wire((5.5, 5), (5.5, 3.6)); Wire((4, 3.6), (4.4, 3.6)); Wire((5.1, 3.6), (5.5, 3.6));          // V1 across R1
            Wire((7, 4), (7, 2.6)); Wire((9, 4), (9, 2.6)); Wire((7, 2.6), (7.65, 2.6)); Wire((8.35, 2.6), (9, 2.6));               // V2 across the parallel part
            Wire((1, 2.5), (2.65, 2.5)); Wire((3.35, 2.5), (5.05, 2.5)); Wire((5.05, 2.5), (5.05, 1)); Wire((1, 2.5), (1, 2.5));  // V3 across the battery
            switchLine = plane.Line("B91C1C", (8.8, 4), (9, 4)); switchLine.Pixels = 3;
            string[] where = { "A₁", "V₁", "V₂", "V₃", "R₁", "R₂", "R₃", "ε", "S" }; (double x, double y)[] at = { (2.5, 5), (4.75, 3.6), (8, 2.6), (3, 2.5), (4.75, 5.55), (8, 6.55), (8, 3.45), (5.05, 0.3), (9.25, 3.6) };
            for (int i = 0; i < where.Length; i++) { var n = plane.Name(where[i], at[i].x, at[i].y); n.Middle = true; n.Pixels = 14; tags[where[i]] = n; }
            result = plane.Name("", 5, 0.05, 45, "047857"); result.Middle = true;
            kind = Choice("kind", "Problem", Kinds, () => { Make(); });
            pick = Choice("pick", "Step", new[] { "-" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Chosen, true).Visible = () => !Solved;
            Button("new", "New circuit", () => { Make(); }, true).Visible = () => Solved;
            Read("Steps done", () => $"{done} of {Steps.Count}");
            Table.Columns = new[] { new Column("Problem"), new Column("R total", "Ω", 2), new Column("A₁", "A", 2), new Column("V₂", "V", 2) }; Table.Needed = 0;
            Make(); Ask();
        }

        void Make()
        {
            for (int i = 0; i < 300; i++)
            {
                Emf = 1.5 * Random.Next(2, 9); R1 = Random.Next(2, 9); R2 = Random.Next(2, 13); R3 = Random.Next(2, 13); Seconds = 60 * Random.Next(1, 6);
                Rp = 1 / (1 / R2 + 1 / R3); RTotal = R1 + Rp; I = Emf / RTotal; V1 = I * R1; Vp = I * Rp; I3 = Vp / R3; Q = I * Seconds; W = Q * V1;
                if (R2 != R3 && Math.Abs(Rp - Math.Round(Rp, 2)) < 1e-9 && I > 0.2 && I < 4) break;
            }
            Steps.Clear(); done = 0;
            if (kind.Index == 0) Chain(); else Predict();
            if (Steps.Any(m => m.Options.Distinct().Count() < m.Options.Length) && tries++ < 50) { Make(); return; }
            tries = 0;
            Offer(); Message = kind.Index == 0 ? $"The battery has an emf of {Volts(Emf)}. R₁ = {Ohms(R1)}, R₂ = {Ohms(R2)} and R₃ = {Ohms(R3)}. Start with the parallel part." : "Switch S in the branch of R₃ opens. Predict what each meter does, one at a time.";
        }

        static string Ohms(double r) => Num(r, 2) + " Ω"; static string Volts(double v) => Num(v, 2) + " V"; static string Amps(double a) => Num(a, 2) + " A";

        void Add(string ask, string line, string right, params (string wrong, string help)[] others)
        {
            var all = new[] { (right, "") }.Concat(others).ToList(); int r = 0;
            for (int i = all.Count - 1; i > 0; i--) { int j = Random.Next(i + 1); var t = all[i]; all[i] = all[j]; all[j] = t; }
            r = all.FindIndex(x => x.Item2 == "");
            Steps.Add(new Move { Ask = ask, Line = line, Options = all.Select(x => x.Item1).ToArray(), Right = r, Help = all.Select(x => x.Item2).ToArray() });
        }

        void Chain()
        {
            Add("1. The resistance of the parallel part", $"1/R(p) = 1/{Num(R2)} + 1/{Num(R3)}, R(p) = {Ohms(Rp)}", Ohms(Rp),
                (Ohms(R2 + R3), "R₂ and R₃ are in parallel, not in series. Add their reciprocals."),
                (Ohms(1 / R2 + 1 / R3), "That is 1/R(p). Turn it upside down."));
            Add("2. The total resistance", $"R = R₁ + R(p) = {Num(R1)} + {Num(Rp, 2)} = {Ohms(RTotal)}", Ohms(RTotal),
                (Ohms(R1 + R2 + R3), "Only R₁ is in series with the parallel part. Use R(p)."),
                (Ohms(1 / (1 / R1 + 1 / Rp)), "R₁ and the parallel part are in series: add them."));
            Add("3. The reading on A₁", $"I = V/R = {Num(Emf, 2)}/{Num(RTotal, 2)} = {Amps(I)}", Amps(I),
                (Amps(Emf / R1), "The current goes through all the resistance, not only R₁."),
                (Amps(Emf * RTotal), "I = V/R: divide by the resistance."));
            Add("4. The reading on V₁", $"V₁ = IR₁ = ({Num(I, 2)})({Num(R1)}) = {Volts(V1)}", Volts(V1),
                (Volts(Emf), "The battery's potential difference is shared between R₁ and the parallel part."),
                (Volts(I3 * R1), "Use the current in R₁: the whole current from the battery."));
            Add("5. The reading on V₂", $"V₂ = ε − V₁ = {Num(Emf, 2)} − {Num(V1, 2)} = {Volts(Vp)}", Volts(Vp),
                (Volts(V1), "That is across R₁. The potential differences in series add up to the emf."),
                (Volts(Emf), "R₁ takes part of the emf."));
            Add("6. The current in R₃", $"I₃ = V₂/R₃ = {Num(Vp, 2)}/{Num(R3)} = {Amps(I3)}", Amps(I3),
                (Amps(I), "The current splits at the parallel part. Only part of it goes through R₃."),
                (Amps(Vp / R2), "That is the current in R₂. Use R₃."));
            Add($"7. The charge through A₁ in {Num(Seconds / 60)} min", $"Q = IΔt = ({Num(I, 2)})({Num(Seconds)}) = {Num(Q, 1)} C", Num(Q, 1) + " C",
                (Num(I * Seconds / 60, 2) + " C", "Change the minutes into seconds."),
                (Num(Seconds / I, 1) + " C", "Q = IΔt: multiply."));
            Add("8. The energy changed in R₁ in that time", $"W = QV₁ = ({Num(Q, 1)})({Num(V1, 2)}) = {Num(W, 1)} J", Num(W, 1) + " J",
                (Num(Q * Emf, 1) + " J", "Use the potential difference across R₁ alone."),
                (Num(Q / V1, 1) + " J", "V = W/Q, so W = QV."));
        }

        void Predict()
        {
            string[] w = { "Increases", "Decreases", "Stays the same" };
            void P(string ask, string line, int right, string[] helps) => Steps.Add(new Move { Ask = ask, Line = line, Options = w, Right = right, Help = helps });
            P("1. The total resistance of the circuit", "Only R₂ is left in the parallel part, so R(p) grows: the total resistance increases.", 0, new[] { "", "Fewer paths in parallel make it harder for charge to flow.", "The parallel part changes." });
            P("2. The reading on A₁", "I = ε/R, and R is larger: A₁ decreases.", 1, new[] { "The emf stays the same and R grows. Use I = V/R.", "", "R changed." });
            P("3. The reading on V₁", "V₁ = IR₁ and I is smaller: V₁ decreases.", 1, new[] { "R₁ stays the same, but the current through it changes.", "", "V₁ = IR₁. Does I change?" });
            P("4. The reading on V₂", "V₂ = ε − V₁, and V₁ is smaller: V₂ increases.", 0, new[] { "", "V₁ and V₂ add up to the emf. V₁ went down.", "V₁ changed, so V₂ must change too." });
            P("5. The reading on V₃, across the battery", "An ideal battery has no internal resistance: V₃ stays the same.", 2, new[] { "With no internal resistance, nothing is lost inside the battery.", "With no internal resistance, nothing is lost inside the battery.", "" });
        }

        void Offer() { if (Solved) return; var m = Steps[done]; pick.Label = m.Ask; pick.Options = m.Options; pick.Index = 0; }

        void Chosen()
        {
            if (Solved) return; var m = Steps[done];
            if (pick.Index != m.Right) { Message = m.Help[pick.Index]; return; }
            done++; Message = m.Line + (Solved ? "  The chain is finished. Record it, or press New circuit." : ""); if (Solved) solved++; Offer();
        }

        protected override void Tick(double dt)
        {
            bool open = kind.Index == 1 && done > 0;
            switchLine.Points = open ? new[] { (8.8, 4.0), (9.1, 4.35) } : new[] { (8.8, 4.0), (9.0, 4.0) };
            tags["ε"].Text = $"ε = {Volts(Emf)}"; tags["R₁"].Text = $"R₁ = {Ohms(R1)}"; tags["R₂"].Text = $"R₂ = {Ohms(R2)}"; tags["R₃"].Text = $"R₃ = {Ohms(R3)}";
            tags["A₁"].Text = kind.Index == 0 && done >= 3 ? Amps(I) : "A₁"; tags["V₁"].Text = kind.Index == 0 && done >= 4 ? Volts(V1) : "V₁"; tags["V₂"].Text = kind.Index == 0 && done >= 5 ? Volts(Vp) : "V₂"; tags["V₃"].Text = kind.Index == 0 && done >= 3 ? Volts(Emf) : "V₃";
            result.Text = Solved ? (kind.Index == 0 ? $"Q = {Num(Q, 1)} C, W = {Num(W, 1)} J" : "Every change follows from the total resistance") : "";
        }

        protected override Cell[] Measure()
        {
            if (!Solved) { Message = "Finish the chain first."; return null; }
            if (kind.Index == 1) { Message = "Record a calculated circuit. Choose Calculate the readings."; return null; }
            if (Table.Rows.Any(r => Math.Abs(r[1].Number - Math.Round(RTotal, 2)) < 1e-9 && Math.Abs(r[2].Number - Math.Round(I, 2)) < 1e-9)) { Message = "This circuit is recorded already. Press New circuit."; return null; }
            return new Cell[] { Kinds[0], Math.Round(RTotal, 2), Math.Round(I, 2), Math.Round(Vp, 2) };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Potential difference in words", Marks = 2, Ask = "Which statement defines potential difference?",
                Options = new[] { "The work done per unit positive charge between two points", "The rate of flow of charge", "The opposition to the flow of charge", "The total charge that passes a point" },
                Why = "V = W/Q: the energy transferred for each coulomb of charge.",
                Slips = { new Slip { Option = 1, Code = "current", Help = "That is current." }, new Slip { Option = 2, Code = "resistance", Help = "That is resistance." } }
            });
            double r2 = new[] { 3, 4, 6 }[Random.Next(3)], r3 = new[] { 6, 12 }[Random.Next(2)];
            Questions.Add(new Question
            {
                Concept = "Resistors in parallel", Marks = 3, Unit = "Ω",
                Ask = $"Calculate the effective resistance of a {Num(r2)} Ω and a {Num(r3)} Ω resistor in parallel.",
                Answer = () => 1 / (1 / r2 + 1 / r3),
                Working = () => new[] { $"1/R(p) = 1/{Num(r2)} + 1/{Num(r3)} = {Num(1 / r2 + 1 / r3, 3)}", $"R(p) = {Num(1 / (1 / r2 + 1 / r3), 2)} Ω" },
                Why = "In parallel the reciprocals add. The effective resistance is smaller than the smallest resistor.",
                Slips = { new Slip { Value = () => r2 + r3, Code = "parallel-as-series", Help = "That is the series rule." }, new Slip { Value = () => 1 / r2 + 1 / r3, Code = "not-inverted", Help = "That is 1/R(p). Turn it upside down." } }
            });
            double i = new[] { 0.5, 0.75, 1.5 }[Random.Next(3)], mins = new[] { 2, 3, 5 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Charge in a time", Marks = 3, Unit = "C",
                Ask = $"An ammeter reads {Num(i, 2)} A. Calculate the charge that passes through it in {Num(mins)} minutes.",
                Answer = () => i * mins * 60,
                Working = () => new[] { $"Δt = {Num(mins)} × 60 = {Num(mins * 60)} s", $"Q = IΔt = ({Num(i, 2)})({Num(mins * 60)}) = {Num(i * mins * 60, 1)} C" },
                Why = "Current is the rate of flow of charge, so Q = IΔt with the time in seconds.",
                Slips = { new Slip { Value = () => i * mins, Code = "minutes", Help = "Change the minutes into seconds." } }
            });
            double q = new[] { 20, 45, 90 }[Random.Next(3)], v = new[] { 1.5, 3, 4.5 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Energy from charge and potential difference", Marks = 3, Unit = "J",
                Ask = $"{Num(q)} C of charge passes through a resistor with a potential difference of {Num(v, 1)} V across it. Calculate the energy the resistor changes into heat.",
                Answer = () => q * v,
                Working = () => new[] { "V = W/Q, so W = QV", $"W = ({Num(q)})({Num(v, 1)}) = {Num(q * v, 1)} J" },
                Why = "Each coulomb gives up V joules of energy.",
                Slips = { new Slip { Value = () => q / v, Code = "divided", Help = "V = W/Q, so W = QV: multiply." } }
            });
            Questions.Add(new Question
            {
                Concept = "A bulb blows in a parallel branch", Marks = 2, Ask = "One of two bulbs in parallel blows. What happens to the total current from the battery?",
                Options = new[] { "It decreases, because the total resistance increases", "It increases, because the other bulb gets all the current", "It stays the same, because the emf stays the same", "It decreases, because the emf decreases" },
                Why = "With one path fewer, the effective resistance of the parallel part, and so the total resistance, increases. I = V/R decreases.",
                Slips = { new Slip { Option = 1, Code = "current-shared", Help = "The current isn't a fixed amount to share out. What happens to the total resistance?" }, new Slip { Option = 2, Code = "emf-fixes-current", Help = "The emf stays the same, but I = V/R. Does R change?" } }
            });
        }
    }
}
