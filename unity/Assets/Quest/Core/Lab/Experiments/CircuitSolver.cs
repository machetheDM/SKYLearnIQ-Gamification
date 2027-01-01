using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, electric circuits: the circuit solver. Circuits are about a fifth of the written marks of Paper 1 in the November
    /// papers of 2022 to 2025, and two thirds of those marks are one chain of calculations on the same kind of circuit: a battery
    /// (with or without internal resistance), a resistor in series and a parallel pair, with ammeters and voltmeters
    /// (see docs/physical-sciences-grade-11-plan.md). The chain always runs the same way: the parallel part, the total resistance,
    /// the current from the battery, the potential difference across the parallel part, the current in one branch, and then the
    /// terminal potential difference or a power. The learner takes each step as a choice. The wrong choices are the slips that the
    /// examiners report, such as a parallel resistance that is not inverted or an emf used where the terminal potential difference
    /// belongs. Each meter on the board shows its reading as soon as its step is done.
    /// </summary>
    public class CircuitSolver : Experiment, IGrade11
    {
        /// <summary>One step: what to find, the choices, the right one, the help for each other one and the line of working.</summary>
        public class Move { public string Ask, Line, Meter = ""; public string[] Options; public int Right; public string[] Help; public double Value; }

        public class Problem
        {
            public double Emf, R, R1, R2, R3, Rp, Total, I, Vp, I3, Terminal, P1, P2;
            public bool Ideal; public List<Move> Steps = new List<Move>();
            /// <summary>For a prediction: what changes (0 the switch in R₃'s branch opens, 1 R₄ joins R₁ in parallel, 2 a wire
            /// shorts R₁), R₄, and the readings before and after.</summary>
            public bool Predict; public int Change; public double R4; public State Before, After;
        }

        /// <summary>Every reading of the circuit at one moment.</summary>
        public class State
        {
            public double Total, I, Lost, V1, V2, A2;
            public static State Of(double emf, double r, double r1, double rp, double r3, bool branch)
            {
                var x = new State { Total = r1 + rp + r }; x.I = emf / x.Total; x.Lost = x.I * r; x.V1 = emf - x.Lost; x.V2 = x.I * rp; x.A2 = branch ? x.V2 / r3 : 0;
                return x;
            }
        }

        Problem now; int done, wrong, solved;
        AtpForcesBoard board; Sign result; readonly Sign[] log = new Sign[7];
        readonly Dictionary<string, Sign> meters = new Dictionary<string, Sign>(); Sign battery, r1, r2, r3;
        LabChoice pick, kind;
        public static readonly string[] Kinds = { "Calculate: a battery with internal resistance", "Calculate: an ideal battery", "Predict: a battery with internal resistance", "Predict: an ideal battery" };
        public static readonly string[] Changes = { "Switch S in the branch of R₃ is opened.", "Resistor R₄ is connected in parallel with R₁.", "A wire is connected across R₁." };
        public static readonly string[] Trends = { "Increases", "Decreases", "Stays the same", "Becomes zero" };
        Shape[] extra; Sign extraName, change, sign;

        public override string Id => "circuit-solver";
        public override string Title => "The circuit solver: the chain of calculations, step by step";
        public override string Topic => "Electric circuits";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Work out every reading in a circuit with a resistor in series and a parallel pair, one step at a time: the parallel part, the total resistance, the current, the potential differences, the current in a branch and a power.";
        public override string[] Method => new[]
        {
            "Read the emf, the internal resistance and the resistors on the board.",
            "For each step, choose the value that you calculate, then check it. Each meter shows its reading once its step is done.",
            "When a choice is wrong, read the help and choose again.",
            "When the chain is done, take a new circuit, or a battery of the other kind."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The emf, the internal resistance and the resistors"), ("Dependent", "The meter readings and the power in each resistor"), ("Controlled", "The meters are ideal: the ammeters have no resistance and the voltmeters draw no current") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is calculation only." };
        public override string Model => "The ammeters have no resistance, the voltmeters have a very high resistance, and the connecting wires have no resistance.";
        public override string[] DataSheet => new[] { "R = V/I", "R<sub>s</sub> = R<sub>1</sub> + R<sub>2</sub> + …", "1/R<sub>p</sub> = 1/R<sub>1</sub> + 1/R<sub>2</sub> + …", "emf (ε) = I(R + r)", "P = VI = I²R = V²/R", "W = Pt" };

        public Problem Now => now; public int Done => done; public bool Solved => now != null && done == now.Steps.Count;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            DrawCircuit();
            result = board.Words("", 0, -0.35, 0.3, "047857");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 0, -0.85 - 0.4 * i, 0.25, "0F172A");

            kind = Choice("kind", "Kind of problem", Kinds, New);
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Check, true).Visible = () => !Solved;
            Button("new", "New circuit", New, true).Visible = () => Solved;
            Read("Steps", () => $"{done} of {now.Steps.Count}"); Read("Solved", () => solved.ToString());
            Table.Columns = new[] { new Column("Battery"), new Column("Current", "A"), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            New(); Ask();
        }

        // ── The board ────────────────────────────────────────────────────────────────────

        V3 B(double x, double y) => board.At(x, y, 0) - board.At(0, 0, 0);
        Shape Wire(double x0, double y0, double x1, double y1) => board.Line("334155", 0.07, B(x0, y0), B(x1, y1));

        /// <summary>
        /// The battery on the left, A₁ and R₁ on the top wire, then two branches: R₃ with A₂ at x = 2,6 and R₂ at x = 5,2.
        /// V₁ is across the battery and V₂ across R₂.
        /// </summary>
        void DrawCircuit()
        {
            const double top = 3.0, low = 0.35, left = -4.8, b1 = 2.6, b2 = 5.2;
            // the top wire, with gaps for A₁ and R₁
            Wire(left, top, -3.1, top); Wire(-2.5, top, -1.6, top); Wire(0.2, top, b2, top);
            Wire(left, low, b2, low);
            // the battery: two plates across a gap in the left wire
            Wire(left, top, left, 1.85); Wire(left, low, left, 1.5);
            board.Line("0F172A", 0.06, B(left - 0.45, 1.85), B(left + 0.45, 1.85)); board.Line("0F172A", 0.16, B(left - 0.22, 1.5), B(left + 0.22, 1.5));
            board.Words("+", left + 0.65, 2.05, 0.3, "B91C1C");
            battery = board.Words("", left + 1.55, 1.68, 0.26, "0F172A");
            // R₁ on the top wire
            Box(-1.6, top - 0.17, 0.2, top + 0.17); r1 = board.Words("", -0.7, top - 0.45, 0.26);
            // the branch with A₂ and R₃
            Wire(b1, top, b1, 2.45); Wire(b1, 1.85, b1, 1.55); var closed = Wire(b1, 0.75, b1, low);
            // what a prediction changes: switch S below R₃, and a path across R₁, with or without R₄ on it
            var open = board.Line("334155", 0.07, B(b1, 0.75), B(b1 + 0.32, 0.42)); sign = board.Words("S", b1 + 0.55, 0.62, 0.26);
            var hi = top + 0.55;
            var path = new[] { Wire(-2.05, top, -2.05, hi), Wire(-2.05, hi, -1.6, hi), Wire(0.2, hi, 0.65, hi), Wire(0.65, hi, 0.65, top) };
            var across = Wire(-1.6, hi, 0.2, hi);
            var box = new[] { board.Line("FFFFFF", 0.34, B(-1.6, hi), B(0.2, hi)), Wire(-1.6, hi - 0.17, 0.2, hi - 0.17), Wire(-1.6, hi + 0.17, 0.2, hi + 0.17), Wire(-1.6, hi - 0.17, -1.6, hi + 0.17), Wire(0.2, hi - 0.17, 0.2, hi + 0.17) };
            extraName = board.Words("", 1.6, hi, 0.26); change = board.Words("", 0, 0.0, 0.27, "B45309");
            extra = new[] { closed, open }.Concat(path).Concat(new[] { across }).Concat(box).ToArray();
            Box(b1 - 0.17, 0.75, b1 + 0.17, 1.55); r3 = board.Words("", b1 - 0.95, 1.15, 0.26);
            // the branch with R₂, and V₂ across it
            Wire(b2, top, b2, 2.2); Wire(b2, 1.1, b2, low);
            Box(b2 - 0.17, 1.1, b2 + 0.17, 2.2); r2 = board.Words("", b2 - 0.95, 1.65, 0.26);
            Wire(b2, 2.4, 6.1, 2.4); Wire(6.1, 2.4, 6.1, 1.95); Wire(6.1, 1.35, 6.1, 0.9); Wire(6.1, 0.9, b2, 0.9);
            // V₁ across the battery
            Wire(left, 2.6, -5.95, 2.6); Wire(-5.95, 2.6, -5.95, 2.0); Wire(-5.95, 1.4, -5.95, 0.75); Wire(-5.95, 0.75, left, 0.75);
            Meter("A₁", -2.8, top, -2.8, top - 0.5); Meter("A₂", b1, 2.15, b1 + 1.3, 2.15); Meter("V₁", -5.95, 1.7, -5.6, 0.05); Meter("V₂", 6.1, 1.65, 5.5, 0.05);
        }

        void Box(double x0, double y0, double x1, double y1)
        {
            board.Line("FFFFFF", Math.Abs(x1 - x0) > Math.Abs(y1 - y0) ? y1 - y0 : x1 - x0, B(x0, (y0 + y1) / 2), B(x1, (y0 + y1) / 2));
            Wire(x0, y0, x1, y0); Wire(x0, y1, x1, y1); Wire(x0, y0, x0, y1); Wire(x1, y0, x1, y1);
        }

        void Meter(string name, double x, double y, double rx, double ry)
        {
            board.Mark("334155", 0.31, x, y); board.Mark("FFFFFF", 0.25, x, y).At += new V3(0, 0, -0.005); var s = board.Words(name, x, y, 0.24); s.At += new V3(0, 0, -0.03);
            meters[name] = board.Words("", rx, ry, 0.24, "047857");
        }

        // ── Numbers and problems ─────────────────────────────────────────────────────────

        static string Cap(string t) => t.Length == 0 ? t : char.ToUpper(t[0]) + t.Substring(1);
        static string Ohms(double v) => Num(v, 2) + " Ω";
        static string Amps(double v) => Num(v, 2) + " A";
        static string Volts(double v) => Num(v, 2) + " V";
        static string Watts(double v) => Num(v, 2) + " W";

        public void New()
        {
            done = 0; wrong = 0; Problem p = null;
            for (int tries = 0; p == null && tries < 200; tries++) p = kind.Index >= 2 ? Predict(kind.Index == 3) : Make(kind.Index == 1);
            now = p; pick.Options = p.Steps[0].Options; pick.Index = 0; Message = p.Steps[0].Ask;
        }

        Problem Make(bool ideal)
        {
            var p = new Problem { Ideal = ideal, Emf = 3 * Random.Next(2, 9), R = ideal ? 0 : 0.5 * Random.Next(1, 5), R1 = Random.Next(2, 9), R2 = Random.Next(2, 13), R3 = Random.Next(2, 13) };
            if (p.R2 == p.R3 && Random.Next(2) == 0) return null;          // two equal branches now and then, not often
            p.Rp = p.R2 * p.R3 / (p.R2 + p.R3); p.Total = p.R1 + p.Rp + p.R; p.I = p.Emf / p.Total;
            p.Vp = p.I * p.Rp; p.I3 = p.Vp / p.R3; p.Terminal = p.Emf - p.I * p.R; p.P1 = p.I * p.I * p.R1; p.P2 = p.Vp * p.Vp / p.R2;
            if (p.I < 0.3 || p.I > 5) return null;

            Move Step(string ask, string meter, double right, Func<double, string> show, string line, params (double v, string help)[] slips)
            {
                var all = new List<(double v, string help)> { (right, "") };
                foreach (var s in slips) if (s.v > 0 && all.All(a => Math.Abs(show(a.v).CompareTo(show(s.v))) != 0 && Math.Abs(a.v - s.v) > 0.04 * Math.Max(a.v, s.v))) all.Add(s);
                if (all.Count < 3) return null;
                var order = Enumerable.Range(0, all.Count).Take(4).OrderBy(_ => Random.Next()).ToList();
                return new Move { Ask = ask, Meter = meter, Value = right, Line = line, Options = order.Select(j => show(all[j].v)).ToArray(), Right = order.IndexOf(0), Help = order.Select(j => all[j].help).ToArray() };
            }
            string Rn(double v) => Num(v, 2);
            var steps = new[]
            {
                Step("What is the resistance of the parallel part, R₂ and R₃?", "", p.Rp, Ohms,
                    $"1/Rp = 1/R₂ + 1/R₃ = 1/{Rn(p.R2)} + 1/{Rn(p.R3)}, so Rp = {Ohms(p.Rp)}",
                    (p.R2 + p.R3, "R₂ and R₃ are in parallel, not in series: use 1/Rp = 1/R₂ + 1/R₃."),
                    (1 / p.R2 + 1 / p.R3, "That is 1/Rp. Turn it upside down to get Rp."),
                    ((p.R2 + p.R3) / 2, "The parallel resistance is not the average. Use 1/Rp = 1/R₂ + 1/R₃: it is smaller than either resistor.")),
                Step(ideal ? "What is the total resistance of the circuit?" : "What is the total resistance of the circuit, the internal resistance included?", "", p.Total, Ohms,
                    ideal ? $"R(total) = R₁ + Rp = {Rn(p.R1)} + {Rn(p.Rp)} = {Ohms(p.Total)}" : $"R(total) = R₁ + Rp + r = {Rn(p.R1)} + {Rn(p.Rp)} + {Rn(p.R)} = {Ohms(p.Total)}",
                    (p.R1 + p.Rp, "The battery has internal resistance too. It is in series with the rest of the circuit."),
                    (p.R1 + p.R2 + p.R3 + p.R, "R₂ and R₃ are in parallel: use Rp for them, not R₂ + R₃."),
                    (p.Rp + p.R, "R₁ is in series with the parallel part, so add it."),
                    (p.R1 + p.Rp + 2 * p.R, "Add the internal resistance once.")),
                Step("What does ammeter A₁ read?", "A₁", p.I, Amps,
                    ideal ? $"I = V/R = {Rn(p.Emf)}/{Rn(p.Total)} = {Amps(p.I)}" : $"I = ε/(R + r) = {Rn(p.Emf)}/({Rn(p.R1 + p.Rp)} + {Rn(p.R)}) = {Amps(p.I)}",
                    (p.Emf / (p.R1 + p.Rp), "Use the total resistance, the internal resistance included: ε = I(R + r)."),
                    (p.Emf / (p.R1 + p.R2 + p.R3 + p.R), "Use Rp for the parallel part, not R₂ + R₃."),
                    (p.Emf / p.R1, "A₁ measures the current through the whole circuit. Use the total resistance."),
                    (p.Emf * p.Total, "I = V/R: divide by the resistance.")),
                Step("What does voltmeter V₂ read, across R₂?", "V₂", p.Vp, Volts,
                    $"V(parallel) = I·Rp = {Rn(p.I)} × {Rn(p.Rp)} = {Volts(p.Vp)}",
                    (p.Emf, "The emf is shared out round the circuit. V₂ is only across the parallel part: V = I·Rp."),
                    (p.I * p.R2, "The whole current does not flow through R₂. Use the whole current with Rp, the resistance of the parallel part."),
                    (p.I * p.R1, "That is the potential difference across R₁."),
                    (p.Emf / 2, "The potential difference does not split in half. Use V = I·Rp.")),
                Step("What does ammeter A₂ read, in the branch with R₃?", "A₂", p.I3, Amps,
                    $"I₃ = V/R₃ = {Rn(p.Vp)}/{Rn(p.R3)} = {Amps(p.I3)}",
                    (p.I / 2, "The current only splits in half when the two branches have the same resistance. Use I = V/R₃."),
                    (p.Vp / p.R2, "That is the current in R₂. A₂ is in the branch with R₃."),
                    (p.Emf / p.R3, "Use the potential difference across the parallel part, not the emf."),
                    (p.I, "The current splits between the two branches. Only part of it flows through R₃.")),
                ideal
                ? Step("What is the power dissipated in R₁?", "", p.P1, Watts,
                    $"P = I²R = {Rn(p.I)}² × {Rn(p.R1)} = {Watts(p.P1)}",
                    (p.I * p.R1, "That is the potential difference across R₁. Power is P = I²R."),
                    (p.I * p.I * p.Total, "That is the power of the whole circuit. Use R₁ only."),
                    (p.I * p.R1 * p.R1, "Square the current, not the resistance: P = I²R."))
                : Step("What does voltmeter V₁ read, across the battery, while the current flows?", "V₁", p.Terminal, Volts,
                    $"V(terminal) = ε − Ir = {Rn(p.Emf)} − {Rn(p.I)} × {Rn(p.R)} = {Volts(p.Terminal)}",
                    (p.Emf, "While current flows, some energy is used inside the battery: the lost volts Ir. V = ε − Ir."),
                    (p.I * p.R, "That is the lost volts. V₁ reads what is left: ε − Ir."),
                    (p.Emf + p.I * p.R, "Lost volts are taken away from the emf, not added.")),
                Step("What is the power dissipated in R₂?", "", p.P2, Watts,
                    $"P = V²/R = {Rn(p.Vp)}² / {Rn(p.R2)} = {Watts(p.P2)}",
                    (p.Vp / p.R2, "That is the current in R₂. Power is P = V²/R."),
                    (p.I * p.I * p.R2, "The whole current does not flow through R₂. Use the potential difference across it: P = V²/R."),
                    (p.Vp * p.Vp * p.R2, "Divide by the resistance: P = V²/R."))
            };
            if (steps.Any(s => s == null)) return null;
            p.Steps.AddRange(steps);
            return p;
        }

        /// <summary>
        /// A prediction: one change to the circuit, and for each reading the choice of whether it goes up, goes down, stays or becomes
        /// zero. The steps follow the chain that the memos mark: the resistance, the current, the lost volts, then each meter.
        /// </summary>
        Problem Predict(bool ideal)
        {
            var p = Make(ideal); if (p == null) return null;
            p.Predict = true; p.Change = Random.Next(3); p.R4 = Random.Next(2, 13); p.Steps.Clear();
            p.Before = State.Of(p.Emf, p.R, p.R1, p.Rp, p.R3, true);
            p.After = p.Change == 0 ? State.Of(p.Emf, p.R, p.R1, p.R2, p.R3, false) : State.Of(p.Emf, p.R, p.Change == 1 ? p.R1 * p.R4 / (p.R1 + p.R4) : 0, p.Rp, p.R3, true);
            var (b, a) = (p.Before, p.After); bool up = a.Total > b.Total;
            string because = p.Change == 0 ? "Opening S takes away one path for the charge. The parallel part is only R₂ now, so its resistance goes up, and so does the total."
                : p.Change == 1 ? "R₄ gives the charge a second path past R₁. Two resistors in parallel have less resistance than R₁ alone, so the total goes down."
                : "The wire has no resistance, so the charge goes through it and not through R₁. R₁ no longer counts, so the total goes down.";
            int T(double before, double after) => after < 1e-12 && before > 1e-12 ? 3 : Math.Abs(after - before) < 1e-9 * Math.Max(1, before) ? 2 : after > before ? 0 : 1;
            void Add(string ask, string meter, double before, double after, Func<double, string> show, string help)
            {
                int right = T(before, after);
                p.Steps.Add(new Move { Ask = ask, Meter = meter, Value = after, Options = Trends, Right = right, Help = Trends.Select((_, j) => j == right ? "" : help).ToArray(),
                    Line = $"{Cap(ask.Replace("What happens to ", "").Replace("?", ""))}: {show(before)} → {show(after)}, {Trends[right].ToLower()}" });
            }
            Add("What happens to the total resistance of the circuit?", "", b.Total, a.Total, Ohms, because);
            Add("What happens to the reading on A₁?", "A₁", b.I, a.I, Amps, $"I = ε/(R + r). The emf stays the same and the total resistance {(up ? "goes up" : "goes down")}, so the current {(up ? "goes down" : "goes up")}.");
            if (!ideal) Add("What happens to the lost volts, Ir?", "", b.Lost, a.Lost, Volts, "The internal resistance r stays the same, so the lost volts Ir change in the same way as the current.");
            Add("What happens to the reading on V₁?", "V₁", b.V1, a.V1, Volts, ideal ? "With no internal resistance there are no lost volts, so V₁ always reads the emf." : "V₁ = ε − Ir. The emf stays the same, so V₁ changes the opposite way to the lost volts.");
            Add("What happens to the reading on V₂?", "V₂", b.V2, a.V2, Volts, p.Change == 0
                ? "V₂ = ε − I(R₁ + r). The current is smaller, so R₁ and the battery use fewer volts, and more are left for the parallel part."
                : "V₂ = I·Rp, and the parallel part has not changed. So V₂ changes in the same way as the current.");
            Add("What happens to the reading on A₂?", "A₂", b.A2, a.A2, Amps, p.Change == 0 ? "A₂ is in the branch with S. With S open, no charge can flow there." : "I₃ = V₂/R₃, and R₃ stays the same. So A₂ changes in the same way as V₂.");
            return p;
        }

        /// <summary>The help for a choice at this step, or "" when it is right.</summary>
        public string Help(int choice) => Solved ? "" : choice == now.Steps[done].Right ? "" : now.Steps[done].Help[choice];

        void Check()
        {
            var h = Help(pick.Index);
            if (h != "") { wrong++; Message = h; return; }
            done++;
            if (Solved)
            {
                solved++;
                Message = "Solved: every reading is on the board. " + (wrong == 0 ? "Every step was right the first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { Kinds[kind.Index], Math.Round(now.Predict ? now.After.I : now.I, 2), wrong });
                return;
            }
            pick.Options = now.Steps[done].Options; pick.Index = 0; Message = "Right: " + now.Steps[done - 1].Line.TrimEnd('.') + ". " + now.Steps[done].Ask;     // the line just written, readable on a phone
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 3.1 : 2.9, 0, phone ? 23 : 20, 0, 3);
            battery.Text = now.Ideal ? $"ε = {Volts(now.Emf)}" : $"ε = {Volts(now.Emf)}, r = {Ohms(now.R)}";
            r1.Text = "R₁ = " + Ohms(now.R1); r2.Text = "R₂ = " + Ohms(now.R2); r3.Text = "R₃ = " + Ohms(now.R3);
            // what a prediction changes: before the first step the board shows the circuit as it was; the change shows from the start
            bool pr = now.Predict; int c = now.Change;
            extra[0].Visible = !(pr && c == 0); extra[1].Visible = sign.Visible = pr && c == 0; sign.Text = "S";
            for (int k = 2; k < 6; k++) extra[k].Visible = pr && c > 0;
            extra[6].Visible = pr && c == 2; for (int k = 7; k < extra.Length; k++) extra[k].Visible = pr && c == 1;
            extraName.Text = pr && c == 1 ? "R₄ = " + Ohms(now.R4) : pr && c == 2 ? "wire" : "";
            change.Text = pr ? Changes[c] : "";
            if (pr)
            {
                foreach (var m in meters)
                {
                    var b = now.Before; double before = m.Key == "A₁" ? b.I : m.Key == "A₂" ? b.A2 : m.Key == "V₁" ? b.V1 : b.V2;
                    Func<double, string> show = m.Key[0] == 'A' ? (Func<double, string>)Amps : Volts;
                    var s = now.Steps.Take(done).FirstOrDefault(x => x.Meter == m.Key); m.Value.Text = show(before) + (s == null ? "" : " → " + show(s.Value));
                }
            }
            else foreach (var m in meters) { var s = now.Steps.Take(done).FirstOrDefault(x => x.Meter == m.Key); m.Value.Text = s == null ? "" : m.Key == "A₁" || m.Key == "A₂" ? Amps(s.Value) : Volts(s.Value); }
            if (now.Ideal && !pr) meters["V₁"].Text = Volts(now.Emf);      // no lost volts: V₁ reads the emf all the time
            for (int i = 0; i < log.Length; i++) log[i].Text = i < done ? now.Steps[i].Line : "";
            result.Text = Solved && pr ? "Every reading is explained by the chain: resistance, current, lost volts, then the meters." : Solved ? $"A₁ = {Amps(now.I)},  V₂ = {Volts(now.Vp)},  A₂ = {Amps(now.I3)}" + (now.Ideal ? "" : $",  V₁ = {Volts(now.Terminal)}") : "";
        }

        protected override Cell[] Measure() { Message = "Each circuit that you solve is recorded by itself."; return null; }

        // ── Questions ────────────────────────────────────────────────────────────────────

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Ohm's law in words", Marks = 2,
                Ask = "Which statement is Ohm's law?",
                Options = new[]
                {
                    "The potential difference across a conductor is directly proportional to the current in the conductor at constant temperature.",
                    "The potential difference across a conductor is directly proportional to the current in the conductor.",
                    "The resistance of a conductor is directly proportional to the potential difference across it at constant temperature.",
                    "The current in a conductor is inversely proportional to the potential difference across it at constant temperature."
                },
                Why = "Both parts earn a mark: V is directly proportional to I, and the temperature stays the same.",
                Slips =
                {
                    new Slip { Option = 1, Code = "no-temperature", Help = "The law holds only at constant temperature: say so." },
                    new Slip { Option = 2, Code = "resistance", Help = "For an ohmic conductor the resistance stays the same." },
                    new Slip { Option = 3, Code = "inverse", Help = "V and I go up together: they are directly proportional." }
                }
            });

            double a = Random.Next(2, 7) * 2, b = a * (Random.Next(2) == 0 ? 2 : 0.5), c = Random.Next(2, 8), rp = a * b / (a + b);
            Questions.Add(new Question
            {
                Concept = "Resistance of a network", Marks = 3, Unit = "Ω",
                Ask = $"A {Num(a, 0)} Ω resistor and a {Num(b, 0)} Ω resistor are connected in parallel. This pair is connected in series with a {Num(c, 0)} Ω resistor. Calculate the total resistance.",
                Answer = () => rp + c,
                Working = () => new[] { $"1/Rp = 1/{Num(a, 0)} + 1/{Num(b, 0)}, so Rp = {Num(rp, 2)} Ω", $"R = Rp + {Num(c, 0)} = {Num(rp + c, 2)} Ω" },
                Why = "Find the parallel part first, then add the resistor in series.",
                Slips =
                {
                    new Slip { Value = () => a + b + c, Code = "all-series", Help = "The pair is in parallel." },
                    new Slip { Value = () => 1 / a + 1 / b + c, Code = "not-inverted", Help = "Invert 1/Rp before you add." }
                }
            });

            double emf = 3 * Random.Next(3, 7), r = 0.5 * Random.Next(1, 4), R = Random.Next(4, 11), i = emf / (R + r);
            Questions.Add(new Question
            {
                Concept = "Current and lost volts", Marks = 4, Unit = "V",
                Ask = $"A battery with an emf of {Num(emf, 0)} V and an internal resistance of {Num(r, 1)} Ω is connected to a {Num(R, 0)} Ω resistor. Calculate the reading on a voltmeter across the battery while the current flows.",
                Answer = () => emf - i * r,
                Working = () => new[] { $"I = ε/(R + r) = {Num(emf, 0)}/({Num(R, 0)} + {Num(r, 1)}) = {Num(i, 2)} A", $"V = ε − Ir = {Num(emf, 0)} − {Num(i, 2)} × {Num(r, 1)} = {Num(emf - i * r, 2)} V" },
                Why = "The terminal potential difference is the emf less the lost volts, Ir.",
                Slips =
                {
                    new Slip { Value = () => emf, Code = "emf-for-terminal", Help = "While current flows, some volts are lost inside the battery." },
                    new Slip { Value = () => i * r, Code = "lost-volts", Help = "That is the lost volts. Take it away from the emf." }
                }
            });

            double v = 3 * Random.Next(2, 6), rb = Random.Next(2, 9), minutes = 5 * Random.Next(2, 7), pw = v * v / rb;
            Questions.Add(new Question
            {
                Concept = "Power and energy", Marks = 4, Unit = "J",
                Ask = $"The potential difference across a {Num(rb, 0)} Ω resistor is {Num(v, 0)} V. Calculate the energy that it changes into heat in {Num(minutes, 0)} minutes.",
                Answer = () => pw * minutes * 60,
                Working = () => new[] { $"P = V²/R = {Num(v, 0)}²/{Num(rb, 0)} = {Num(pw, 2)} W", $"W = Pt = {Num(pw, 2)} × {Num(minutes * 60, 0)} = {Num(pw * minutes * 60, 0)} J" },
                Why = "Find the power first, then multiply by the time in seconds.",
                Slips =
                {
                    new Slip { Value = () => pw * minutes, Code = "minutes", Help = "Change the time into seconds." },
                    new Slip { Value = () => v / rb * minutes * 60, Code = "current-for-power", Help = "V/R is the current. Power is V²/R." }
                }
            });

            Questions.Add(new Question
            {
                Concept = "Another resistor in parallel", Marks = 3,
                Ask = "A battery with internal resistance is connected to two resistors in parallel. A third resistor is now connected in parallel with them. What happens to the reading on a voltmeter across the battery?",
                Options = new[] { "It decreases", "It increases", "It stays the same" },
                Why = "Another branch in parallel makes the total resistance smaller, so the current grows. The lost volts, Ir, grow, so the terminal potential difference, ε − Ir, gets smaller.",
                Slips =
                {
                    new Slip { Option = 1, Code = "more-resistance", Help = "Another branch in parallel makes the total resistance smaller, not larger." },
                    new Slip { Option = 2, Code = "ideal-battery", Help = "That is true only for a battery with no internal resistance. Here the lost volts grow with the current." }
                }
            });
        }
    }
}
