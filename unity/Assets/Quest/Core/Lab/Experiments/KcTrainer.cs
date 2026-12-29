using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// One trainer for the long Kc calculation, which ends question 6 of Paper 2 in every sitting from June 2023 to November 2026
    /// (62 marks; docs/exam-scenarios/rates-equilibrium-subquestions.md). Five of the eight sittings ask it backwards: Kc is given
    /// and the learner works back to a starting amount or a mass at equilibrium. The same table of moles answers all three
    /// unknowns, and the board fills it one step at a time: moles, ratio, change, equilibrium, concentration, Kc.
    /// </summary>
    public class KcTrainer : Experiment
    {
        public const int KcForwards = 0, StartBack = 1, MassBack = 2;
        public static readonly string[] Unknowns = { "Kc, from the amounts", "A starting amount, from Kc", "A mass at equilibrium, from Kc" };
        public static readonly string[] Steps =
        {
            "1. Moles you know: n = m/M. Put them in the table.",
            "2. The ratio from the balanced equation.",
            "3. The change: from the one substance whose start and equilibrium you know, then by the ratio.",
            "4. Equilibrium = initial − change for reactants, + change for products.",
            "5. Concentration: c = n / V. Leave out solids.",
            "6. Kc: products over reactants, coefficients as powers. Solve for the unknown."
        };

        public class Reaction
        {
            public string Equation; public string[] Names; public int[] Nu; public bool[] Solid; public double[] M;
            public int A, B, P;                                // known reactant, unknown reactant (coefficient 1) and product, for backwards
            public string Expression => Top() + " / " + Bottom();
            string Top() => string.Join("", Enumerable.Range(0, 3).Where(i => Nu[i] > 0).Select(i => $"[{Names[i]}]{Power(Nu[i])}"));
            string Bottom() { var r = Enumerable.Range(0, 3).Where(i => Nu[i] < 0 && !Solid[i]).Select(i => $"[{Names[i]}]{Power(-Nu[i])}").ToArray(); return r.Length > 1 ? "(" + string.Join("", r) + ")" : r[0]; }
            static string Power(int n) => n == 1 ? "" : n == 2 ? "²" : "³";
        }
        public static readonly Reaction[] Reactions =
        {
            new Reaction { Equation = "H₂(g) + I₂(g) ⇌ 2HI(g)", Names = new[] { "H₂", "I₂", "HI" }, Nu = new[] { -1, -1, 2 }, Solid = new bool[3], M = new[] { 2.0, 254, 128 }, A = 0, B = 1, P = 2 },
            new Reaction { Equation = "N₂(g) + 3H₂(g) ⇌ 2NH₃(g)", Names = new[] { "N₂", "H₂", "NH₃" }, Nu = new[] { -1, -3, 2 }, Solid = new bool[3], M = new[] { 28.0, 2, 17 }, A = 1, B = 0, P = 2 },
            new Reaction { Equation = "2SO₂(g) + O₂(g) ⇌ 2SO₃(g)", Names = new[] { "SO₂", "O₂", "SO₃" }, Nu = new[] { -2, -1, 2 }, Solid = new bool[3], M = new[] { 64.0, 32, 80 }, A = 0, B = 1, P = 2 },
            new Reaction { Equation = "C(s) + CO₂(g) ⇌ 2CO(g)", Names = new[] { "C", "CO₂", "CO" }, Nu = new[] { -1, -1, 2 }, Solid = new[] { true, false, false }, M = new[] { 12.0, 44, 28 }, A = 0, B = 1, P = 2 }
        };

        /// <summary>One sealed container, its amounts and what is asked.</summary>
        public class Story
        {
            public int Kind, R; public double V = 2, X, Kc, Ask = 1; public double[] Start = new double[3];
            public Reaction Re => Reactions[R];
            public double Eq(int i) => Start[i] + Re.Nu[i] * X;
            public double C(int i) => Eq(i) / V;
            public static double KcOf(Reaction r, Func<int, double> c) { double k = 1; for (int i = 0; i < 3; i++) if (!r.Solid[i]) k *= Math.Pow(c(i), r.Nu[i]); return k; }
            public double TrueKc => KcOf(Re, C);
            /// <summary>The answer, worked from the numbers that the learner is given (Kc rounded as shown).</summary>
            public double Answer
            {
                get
                {
                    if (Kind == KcForwards) return TrueKc;
                    if (Kind == StartBack)
                    {
                        var r = Re; double top = Math.Pow(C(r.P), r.Nu[r.P]), a = r.Solid[r.A] ? 1 : Math.Pow(C(r.A), -r.Nu[r.A]);
                        return top / (Kc * a) * V - r.Nu[r.B] * X;         // [B] at equilibrium, then n = cV, then add what was used
                    }
                    double x = Start[0] * Math.Sqrt(Kc) / (2 + Math.Sqrt(Kc));
                    return (Ask == 2 ? 2 * x : Start[(int)Ask] - x) * Re.M[(int)Ask];
                }
            }
            public string Unit => Kind == KcForwards ? "" : Kind == StartBack ? "mol" : "g";
        }

        Story now; int step; bool recorded; readonly List<Story> made = new List<Story>();
        Prop vessel; RatesEquilibriumBoard board; Sign card, kcLine; readonly Sign[,] cells = new Sign[5, 3]; readonly Sign[] heads = new Sign[3];
        LabChoice unknown, reaction;

        public override string Id => "kc-trainer";
        public override string Title => "Kc forwards and backwards: the table of moles";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Fill the table of moles one step at a time, and use the same six steps for Kc and for the two backward questions: a starting amount and a mass at equilibrium.";
        public override string[] Method => new[]
        {
            "Choose what the question asks for, and the reaction. Read the story on the board.",
            "Press Next step. The table fills one row at a time: the given numbers are blue, the ones you work out green.",
            "Before each step, say what goes in the next row. When the table is full, record the answer and try new numbers.",
            "Then answer the questions: each kind was asked in the papers from 2023 to 2026."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The starting amounts and the volume"), ("Dependent", "The amounts at equilibrium and Kc"), ("Controlled", "The temperature") };
        public override string Model => "Each container is sealed and kept at one temperature, so Kc stays the same. The numbers are chosen to be easy to work with; real values of Kc depend on the temperature.";
        public override string[] DataSheet => new[] { "n = m / M", "c = n / V", "M: H₂ 2, I₂ 254, HI 128, N₂ 28, NH₃ 17, SO₂ 64, O₂ 32, SO₃ 80, C 12, CO₂ 44, CO 28 g·mol⁻¹", "Leave solids and pure liquids out of the Kc expression" };

        static readonly double[] Xs = { 0.1, 0.2, 0.3, 0.4 };
        /// <summary>New numbers. Every amount at equilibrium stays above zero.</summary>
        public Story Make(int kind, int r, double volume = 0)
        {
            if (kind == MassBack) r = 0;
            var s = new Story { Kind = kind, R = r, V = volume > 0 ? volume : new[] { 1.0, 2.0 }[Random.Next(2)] };
            if (kind == MassBack)
            {
                double n = new[] { 1.0, 1.5, 2.0 }[Random.Next(3)]; s.Start = new[] { n, n, 0 }; s.Kc = new[] { 25.0, 36, 49, 64 }[Random.Next(4)];
                s.X = n * Math.Sqrt(s.Kc) / (2 + Math.Sqrt(s.Kc)); s.Ask = Random.Next(2) == 0 ? 1 : 2; return s;
            }
            var re = Reactions[r];
            do
            {
                s.X = Xs[Random.Next(Xs.Length)];
                for (int i = 0; i < 3; i++) s.Start[i] = re.Nu[i] > 0 ? 0 : re.Solid[i] ? 1.0 : Math.Round(-re.Nu[i] * s.X + 0.1 * Random.Next(2, 9), 1);
            }
            while (Enumerable.Range(0, 3).Any(i => s.Eq(i) <= 0.05));
            s.Kc = Round3(s.TrueKc);
            if (kind == StartBack) s.Start[re.B] = s.Answer;     // so that the given Kc fits every number on the board
            return s;
        }

        /// <summary>Three significant figures, as a value.</summary>
        public static double Round3(double v) { if (v == 0) return 0; double p = Math.Pow(10, 2 - Math.Floor(Math.Log10(Math.Abs(v)))); return Math.Round(v * p) / p; }
        /// <summary>Three significant figures, as text.</summary>
        public static string Sig(double v) { int places = Math.Max(0, 2 - (int)Math.Floor(Math.Log10(Math.Abs(v) + 1e-12))); return Num(Round3(v), Math.Min(places, 5)); }

        protected override void Build()
        {
            Scene.Look(-0.25, 2.1, 0, 11.0, 0, 9);
            vessel = Scene.Add("PistonVessel", -2.3, 0, 0); vessel.Tap = "next"; Scene.Display(vessel, "Display", 0.21, "FDBA74").Text = "sealed";
            board = new RatesEquilibriumBoard(Scene, 1.15, 0.85, 0.9, 1.08, "", "").Table(); var legs = Scene.Shape("1E2630").Block(1.2, 0.85, 0.3); legs.At = new V3(1.15, 0.42, 0.95);
            card = board.Text("", 0, 2.08, 0.125, "0F172A"); card.Pixels = 12;
            string[] rows = { "Ratio", "Initial (mol)", "Change (mol)", "Equilibrium (mol)", "Equilibrium (mol·dm⁻³)" };
            for (int i = 0; i < 5; i++) board.Text(rows[i], -1.3, Row(i), 0.115, "334155");
            for (int j = 0; j < 3; j++) { heads[j] = board.Text("", 0.25 + 0.62 * j, Row(-1), 0.15, "1E3A8A"); for (int i = 0; i < 5; i++) cells[i, j] = board.Text("", 0.25 + 0.62 * j, Row(i), 0.13); }
            for (int i = 0; i < 6; i++) { var l = board.Line("CBD5E1"); l.Tube(new[] { new V3(-1.9, Row(i - 1) - 0.1, -0.092), new V3(1.95, Row(i - 1) - 0.105, -0.092) }, 0.006, 4); }
            kcLine = board.Text("", 0, 0.34, 0.12, "065F46"); kcLine.Pixels = 12;

            unknown = Choice("unknown", "The question asks for", Unknowns, () => Fresh(Make(unknown.Index, reaction.Index)));
            reaction = Choice("reaction", "The reaction", Reactions.Select(x => x.Equation).ToArray(), () => Fresh(Make(unknown.Index, reaction.Index)));
            reaction.Visible = () => unknown.Index != MassBack;
            var next = Button("next", "Next step", Next, true); next.Enabled = () => step < Steps.Length; next.Text = () => step < Steps.Length ? $"Next step ({step + 1} of {Steps.Length})" : "The table is full";
            Button("fresh", "New numbers", () => Fresh(Make(unknown.Index, reaction.Index)));
            Read("Step", () => step == 0 ? "not started" : Steps[step - 1]);
            Read("Answer", () => step < Steps.Length ? "fill the table first" : AnswerWords(now));
            Table.Columns = new[] { new Column("Reaction"), new Column("Asked for"), new Column("Answer", "", 3) };
            Table.MaxRows = 8; Table.Needed = 1;
            Fresh(Make(KcForwards, 1));
            Ask();
        }

        public static string AnswerWords(Story s) => s.Kind == KcForwards ? $"Kc = {Sig(s.Answer)}" : s.Kind == StartBack ? $"n({s.Re.Names[s.Re.B]}) at the start = {Num(s.Answer, 2)} mol" : $"m({s.Re.Names[(int)s.Ask]}) at equilibrium = {Num(s.Answer, 1)} g";

        void Fresh(Story s)
        {
            now = s; step = 0; recorded = false;
            if (unknown != null && unknown.Index != s.Kind) unknown.Index = s.Kind;
            if (reaction != null && reaction.Index != s.R) reaction.Index = s.R;
            card.Text = StoryWords(s);
            Draw();
            Message = "Read the story. What do you know in moles? Press Next step.";
        }

        /// <summary>The story in three short lines, for the board.</summary>
        public static string StoryWords(Story s)
        {
            var r = s.Re; string v = Num(s.V, 0) + " dm³";
            if (s.Kind == MassBack) return $"{r.Equation}\n{Num(s.Start[0], 1)} mol H₂ and {Num(s.Start[1], 1)} mol I₂ in {v}. Kc = {Num(s.Kc, 0)}.\nFind the mass of {r.Names[(int)s.Ask]} at equilibrium.";
            string first = r.Solid[0] ? $"Excess C and {Num(s.Start[1], 1)} mol {r.Names[1]}" : $"{Num(s.Start[0], 1)} mol {r.Names[0]} and {Num(s.Start[1], 1)} mol {r.Names[1]}";
            if (s.Kind == KcForwards) return $"{r.Equation}\n{first} in {v}.\nAt equilibrium: {Num(s.Eq(r.P), 2)} mol {r.Names[r.P]}. Find Kc.";
            string known = r.Solid[r.A] ? "Excess C" : $"{Num(s.Start[r.A], 1)} mol {r.Names[r.A]}";
            return $"{r.Equation}\n{known} and some {r.Names[r.B]} in {v}.\nAt equilibrium: {Num(s.Eq(r.P), 2)} mol {r.Names[r.P]}; Kc = {Sig(s.Kc)}. Find n({r.Names[r.B]}) at the start.";
        }

        void Next()
        {
            if (step >= Steps.Length) return;
            step++; Draw();
            Message = Steps[step - 1] + (step == Steps.Length ? " " + AnswerWords(now) + "." : "");
        }

        const string Given = "1D4ED8", Found = "047857", Open = "94A3B8";
        void Draw()
        {
            var s = now; var r = s.Re; bool back = s.Kind == StartBack, mass = s.Kind == MassBack, full = step >= 6;
            for (int j = 0; j < 3; j++)
            {
                heads[j].Text = r.Names[j] + (r.Solid[j] ? "(s)" : "");
                bool unknownStart = back && j == r.B;
                Set(0, j, step >= 2, $"{Math.Abs(r.Nu[j])}", Found);
                Set(1, j, true, r.Solid[j] ? "excess" : unknownStart ? (full ? Num(s.Start[j], 2) : "?") : Num(s.Start[j], 1), unknownStart ? (full ? Found : Open) : Given);
                string change = mass ? (r.Nu[j] < 0 ? "−x" : "+2x") : (r.Nu[j] < 0 ? "−" : "+") + Num(Math.Abs(r.Nu[j]) * s.X, 2);
                Set(2, j, step >= 3, mass && full ? (r.Nu[j] < 0 ? "−" : "+") + Num(Math.Abs(r.Nu[j]) * s.X, 3) : change, Found);
                bool knownEnd = !mass && j == r.P;
                string end = r.Solid[j] ? "excess" : mass && !full ? (j == 2 ? "2x" : $"{Num(s.Start[j], 1)} − x") : back && j == r.B && !full ? "?" : Num(s.Eq(j), mass ? 3 : 2);
                Set(3, j, knownEnd || step >= 4, end, knownEnd ? Given : Found);
                string conc = r.Solid[j] ? "–" : mass && !full ? (j == 2 ? $"2x / {Num(s.V, 0)}" : $"({Num(s.Start[j], 1)} − x) / {Num(s.V, 0)}") : back && j == r.B && !full ? "?" : Sig(s.C(j));
                Set(4, j, step >= 5, conc, Found);
            }
            string expression = "Kc = " + r.Expression;
            kcLine.Text = Wrap(step < 6 ? "" : s.Kind == KcForwards ? $"{expression} = {Sig(s.TrueKc)}" : mass ? $"{expression}: √{Num(s.Kc, 0)} = 2x / ({Num(s.Start[0], 1)} − x), so x = {Num(s.X, 3)} mol. {AnswerWords(s)}" : $"{expression} = {Sig(s.Kc)}: [{r.Names[r.B]}] = {Sig(s.C(r.B))}, n = cV = {Num(s.Eq(r.B), 2)} mol, start = {Num(s.Eq(r.B), 2)} + {Num(-r.Nu[r.B] * s.X, 2)} = {Num(s.Answer, 2)} mol", 66);
        }

        static double Row(int i) => 1.5 - i * 0.2;

        static string Wrap(string text, int width)
        {
            var lines = new List<string>(); var line = "";
            foreach (var w in text.Split(' ')) { if (line.Length + w.Length + 1 > width && line != "") { lines.Add(line); line = w; } else line = line == "" ? w : line + " " + w; }
            lines.Add(line); return string.Join("\n", lines);
        }

        void Set(int row, int col, bool on, string text, string colour) { var c = cells[row, col]; c.Text = on ? text : ""; c.Colour = colour; }

        protected override void Tick(double dt) { }

        protected override Cell[] Measure()
        {
            if (step < Steps.Length) { Message = "Fill the whole table first: press Next step."; return null; }
            if (recorded) { Message = "Already recorded. Try new numbers."; return null; }
            recorded = true;
            return new Cell[] { now.Re.Equation, Unknowns[now.Kind], Math.Round(now.Answer, 3) };
        }

        void Ask()
        {
            // 1. The six steps, with gaps, on fixed numbers: N₂ + 3H₂ ⇌ 2NH₃, 1,0 mol and 3,0 mol in 2 dm³, 0,8 mol NH₃ at equilibrium.
            var first = new Story { Kind = KcForwards, R = 1, V = 2, X = 0.4, Start = new[] { 1.0, 3.0, 0 } };
            Questions.Add(new Question
            {
                Concept = "The table of moles", Marks = 7, KeepOrder = true, Show = () => { Fresh(first); },
                Ask = "1,0 mol N₂ and 3,0 mol H₂ are sealed in a 2 dm³ container: N₂(g) + 3H₂(g) ⇌ 2NH₃(g). At equilibrium there is 0,8 mol NH₃. Fill the gaps to find Kc.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[]
                    {
                        "Ratio | N₂ : H₂ : NH₃ = [0]",
                        "Change of N₂ | [1]",
                        "Change of H₂ | [2]",
                        "H₂ at equilibrium | [3]",
                        "[H₂] at equilibrium | [4]",
                        "The expression | Kc = [5]",
                        "Kc | [6]"
                    },
                    All = new[]
                    {
                        new Gap("1 : 3 : 2", "1 : 1 : 1", "2 : 3 : 1") { Help = "The ratio is the coefficients of the balanced equation." },
                        new Gap("−0,4 mol", "−0,8 mol", "+0,4 mol") { Help = "0,8 mol NH₃ formed. For every 2 NH₃, 1 N₂ is used." },
                        new Gap("−1,2 mol", "−0,4 mol", "−2,4 mol") { Help = "For every 1 N₂ used, 3 H₂ are used." },
                        new Gap("1,8 mol", "1,2 mol", "3,0 mol") { Help = "Equilibrium = initial − change for a reactant: 3,0 − 1,2." },
                        new Gap("0,9 mol·dm⁻³", "1,8 mol·dm⁻³", "3,6 mol·dm⁻³") { Help = "c = n / V = 1,8 / 2." },
                        new Gap("[NH₃]² / ([N₂][H₂]³)", "[NH₃] / ([N₂][H₂])", "[N₂][H₂]³ / [NH₃]²") { Help = "Products over reactants, and each coefficient becomes a power." },
                        new Gap("0,732", "0,183", "1,37") { Help = "Use concentrations, not moles: (0,4)² / ((0,3)(0,9)³)." }
                    }
                },
                Why = "Change: N₂ −0,4, H₂ −1,2, NH₃ +0,8. Equilibrium: 0,6, 1,8 and 0,8 mol; in 2 dm³: 0,3, 0,9 and 0,4 mol·dm⁻³. Kc = (0,4)² / ((0,3)(0,9)³) = 0,732."
            });

            // 2. A solid stays out of Kc.
            Questions.Add(new Question
            {
                Concept = "Leave the solid out", Marks = 2, Show = () => Fresh(Make(KcForwards, 3)),
                Ask = "Which is the Kc expression for C(s) + CO₂(g) ⇌ 2CO(g)?",
                Options = new[] { "Kc = [CO]² / [CO₂]", "Kc = [CO]² / ([C][CO₂])", "Kc = [CO] / [CO₂]", "Kc = 2[CO] / [CO₂]" }, Right = 0,
                Why = "Carbon is a solid: its concentration does not change, so it is left out. The coefficient 2 of CO becomes a power.",
                Slips =
                {
                    new Slip { Option = 1, Code = "kc-with-solid", Help = "Carbon is a solid. Solids and pure liquids are left out of Kc." },
                    new Slip { Option = 2, Code = "kc-no-power", Help = "Each coefficient becomes a power: 2CO gives [CO]²." },
                    new Slip { Option = 3, Code = "kc-times-two", Help = "The coefficient is a power, not a factor." }
                }
            });

            // 3. Kc forwards, gases only.
            Func<Story, double>[] w3 = { s => Story.KcOf(s.Re, s.Eq), s => 1 / s.TrueKc, s => s.C(2) / (s.C(0) * s.C(1)), s => Story.KcOf(s.Re, i => (i == 2 ? s.Eq(2) : Math.Max(0.001, s.Start[i] - s.Eq(2))) / s.V) };
            var s3 = Apart(() => Make(KcForwards, 2, 2), w3); made.Add(s3); var r3 = s3.Re;     // SO₂: the number of moles changes, so a slip with moles shows
            Questions.Add(new Question
            {
                Concept = "Calculate Kc", Marks = 7, Within = 0.03, Show = () => Fresh(s3),
                Ask = $"{Num(s3.Start[0], 1)} mol {r3.Names[0]} and {Num(s3.Start[1], 1)} mol {r3.Names[1]} are sealed in a {Num(s3.V, 0)} dm³ container: {r3.Equation}. At equilibrium there is {Num(s3.Eq(2), 2)} mol {r3.Names[2]}. Calculate Kc.",
                Answer = () => s3.TrueKc,
                Slips =
                {
                    new Slip { Code = "kc-moles", Value = () => w3[0](s3), Help = "You used moles. Divide each amount by the volume first." },
                    new Slip { Code = "kc-upside-down", Value = () => w3[1](s3), Help = "Products go on top, reactants at the bottom." },
                    new Slip { Code = "kc-no-power", Value = () => w3[2](s3), Help = "Each coefficient of the balanced equation becomes a power." },
                    new Slip { Code = "ratio-ignored", Value = () => w3[3](s3), Help = "The reactants are not used in the same amount as the product forms. Use the ratio of the coefficients." }
                },
                Working = () => KcWorking(s3)
            });

            // 4. Kc forwards with a solid.
            Func<Story, double>[] w4 = { s => s.Eq(2) * s.Eq(2) / s.Eq(1), s => Math.Pow(s.Eq(2) / s.V, 2) / Math.Max(0.001, (s.Start[1] - s.Eq(2)) / s.V), s => s.C(2) / s.C(1) };
            var s4 = Apart(() => Make(KcForwards, 3, 2), w4); made.Add(s4);
            Questions.Add(new Question
            {
                Concept = "Kc with a solid", Marks = 6, Within = 0.03, Show = () => Fresh(s4),
                Ask = $"Excess carbon and {Num(s4.Start[1], 1)} mol CO₂ are sealed in a {Num(s4.V, 0)} dm³ container: C(s) + CO₂(g) ⇌ 2CO(g). At equilibrium there is {Num(s4.Eq(2), 2)} mol CO. Calculate Kc.",
                Answer = () => s4.TrueKc,
                Slips =
                {
                    new Slip { Code = "kc-moles", Value = () => w4[0](s4), Help = "You used moles. Divide each amount by the volume first." },
                    new Slip { Code = "co-ratio", Value = () => w4[1](s4), Help = "For every 2 CO that form, only 1 CO₂ is used." },
                    new Slip { Code = "kc-no-power", Value = () => w4[2](s4), Help = "2CO gives [CO]²." }
                },
                Working = () => KcWorking(s4)
            });

            // 5. Backwards: a starting amount.
            int r5i = Random.Next(2) == 0 ? 1 : 2;
            Func<Story, double>[] w5 = { s => s.Answer + s.Re.Nu[s.Re.B] * s.X, s => (s.Answer + s.Re.Nu[s.Re.B] * s.X) / s.V - s.Re.Nu[s.Re.B] * s.X, s => s.C(s.Re.P) / (s.Kc * s.C(s.Re.A)) * s.V - s.Re.Nu[s.Re.B] * s.X };
            var s5 = Apart(() => Make(StartBack, r5i, 2), w5); made.Add(s5); var r5 = s5.Re; int b = r5.B;
            Questions.Add(new Question
            {
                Concept = "Backwards: a starting amount", Marks = 8, Unit = "mol", Within = 0.03, Show = () => Fresh(s5),
                Ask = $"{Num(s5.Start[r5.A], 1)} mol {r5.Names[r5.A]} and some {r5.Names[b]} are sealed in a {Num(s5.V, 0)} dm³ container: {r5.Equation}. At equilibrium there is {Num(s5.Eq(r5.P), 2)} mol {r5.Names[r5.P]}, and Kc = {Sig(s5.Kc)}. Calculate the number of moles of {r5.Names[b]} at the start.",
                Answer = () => s5.Answer,
                Slips =
                {
                    new Slip { Code = "equilibrium-for-start", Value = () => w5[0](s5), Help = "That is the amount at equilibrium. Add what was used to find the amount at the start." },
                    new Slip { Code = "concentration-for-moles", Value = () => w5[1](s5), Help = "Kc gives a concentration. Multiply by the volume to get moles before you add what was used." },
                    new Slip { Code = "kc-no-power", Value = () => w5[2](s5), Help = "Each coefficient becomes a power in Kc." }
                },
                Working = () => new[]
                {
                    $"Change: {r5.Names[r5.P]} +{Num(s5.Eq(r5.P), 2)} mol, so {r5.Names[r5.A]} −{Num(-r5.Nu[r5.A] * s5.X, 2)} mol and {r5.Names[b]} −{Num(-r5.Nu[b] * s5.X, 2)} mol",
                    $"At equilibrium: {r5.Names[r5.A]} {Num(s5.Eq(r5.A), 2)} mol, [{r5.Names[r5.A]}] = {Sig(s5.C(r5.A))}; [{r5.Names[r5.P]}] = {Sig(s5.C(r5.P))} mol·dm⁻³",
                    $"Kc = {r5.Expression}: {Sig(s5.Kc)} = … , so [{r5.Names[b]}] = {Sig(s5.C(b))} mol·dm⁻³",
                    $"n({r5.Names[b]}) at equilibrium = cV = {Num(s5.Eq(b), 2)} mol",
                    $"n({r5.Names[b]}) at the start = {Num(s5.Eq(b), 2)} + {Num(-r5.Nu[b] * s5.X, 2)} = {Num(s5.Answer, 2)} mol"
                }
            });

            // 6. Backwards: a mass at equilibrium, with a square root.
            var s6 = Make(MassBack, 0); s6.Ask = 1; made.Add(s6); double sq = Math.Sqrt(s6.Kc), n6 = s6.Start[0];
            Questions.Add(new Question
            {
                Concept = "Backwards: a mass at equilibrium", Marks = 7, Unit = "g", Within = 0.03, Show = () => Fresh(s6),
                Ask = $"{Num(n6, 1)} mol H₂ and {Num(n6, 1)} mol I₂ are sealed in a {Num(s6.V, 0)} dm³ container: H₂(g) + I₂(g) ⇌ 2HI(g). Kc = {Num(s6.Kc, 0)}. Calculate the mass of I₂ at equilibrium.",
                Answer = () => s6.Answer,
                Slips =
                {
                    new Slip { Code = "no-square-root", Value = () => (n6 - n6 * s6.Kc / (2 + s6.Kc)) * 254, Help = "Both sides are squares: take the square root of Kc." },
                    new Slip { Code = "x-for-2x", Value = () => (n6 - n6 * sq / (1 + sq)) * 254, Help = "2 HI form for every 1 I₂ used: the HI at equilibrium is 2x." },
                    new Slip { Code = "mass-of-what-reacted", Value = () => s6.X * 254, Help = "That is the I₂ that reacted. How much is left?" }
                },
                Working = () => new[] { $"Change: H₂ −x, I₂ −x, HI +2x; at equilibrium {Num(n6, 1)} − x, {Num(n6, 1)} − x and 2x mol", $"Kc = [HI]² / ([H₂][I₂]) = (2x)² / ({Num(n6, 1)} − x)²: the volume cancels", $"√{Num(s6.Kc, 0)} = {Num(sq, 0)} = 2x / ({Num(n6, 1)} − x), so x = {Num(s6.X, 3)} mol", $"n(I₂) = {Num(n6, 1)} − {Num(s6.X, 3)} = {Num(n6 - s6.X, 3)} mol", $"m = nM = {Num(n6 - s6.X, 3)} × 254 = {Num(s6.Answer, 1)} g" }
            });

            // 7 and 8. What changes Kc.
            Questions.Add(new Question
            {
                Concept = "Kc and temperature", Marks = 2, Show = () => Fresh(Make(KcForwards, 0)),
                Ask = "Kc of an equilibrium gets larger when the temperature is raised. What does this show about the forward reaction?",
                Options = new[] { "It is endothermic", "It is exothermic", "It is faster than the reverse reaction at equilibrium", "It uses up all the reactants" }, Right = 0,
                Why = "A larger Kc means more products. Raising the temperature favours the endothermic reaction, so the forward reaction is endothermic.",
                Slips = { new Slip { Option = 1, Code = "kc-temperature-backwards", Help = "Heat favours the reaction that takes in heat. If more products form, which reaction took in the heat?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Only temperature changes Kc", Marks = 1, Show = () => Fresh(Make(KcForwards, 1)),
                Ask = "Which change makes Kc of a reaction different?",
                Options = new[] { "A change of temperature", "Adding more of a reactant", "A smaller volume", "Adding a catalyst" }, Right = 0,
                Why = "Concentration, pressure and a catalyst change where the equilibrium lies or how fast it is reached, but Kc stays the same at one temperature.",
                Slips = { new Slip { Option = 1, Code = "kc-concentration", Help = "Adding a reactant shifts the equilibrium, but the new amounts give the same Kc." } }
            });
        }

        /// <summary>New numbers until every slip gives an answer that is clearly different from the right one.</summary>
        Story Apart(Func<Story> make, Func<Story, double>[] slips)
        {
            Story s = make();
            for (int i = 0; i < 300 && !slips.All(w => { double v = w(s), a = s.Answer; return !double.IsNaN(v) && Math.Abs(v - a) > 0.08 * Math.Abs(a); }); i++) s = make();
            return s;
        }

        static string[] KcWorking(Story s)
        {
            var r = s.Re; var gases = Enumerable.Range(0, 3).Where(i => !r.Solid[i]).ToArray();
            return new[]
            {
                $"Change: " + string.Join(", ", Enumerable.Range(0, 3).Select(i => $"{r.Names[i]} {(r.Nu[i] < 0 ? "−" : "+")}{Num(Math.Abs(r.Nu[i]) * s.X, 2)}")) + " mol",
                "At equilibrium: " + string.Join(", ", gases.Select(i => $"{r.Names[i]} {Num(s.Eq(i), 2)} mol")),
                $"In {Num(s.V, 0)} dm³: " + string.Join(", ", gases.Select(i => $"[{r.Names[i]}] = {Sig(s.C(i))}")),
                $"Kc = {r.Expression} = {Sig(s.TrueKc)}"
            };
        }

        // ---- for the tests
        public Story Now => now;
        public int StepNow => step;
        public IReadOnlyList<Story> Made => made;
        public string Cell(int row, int col) => cells[row, col].Text;
        public string KcLine => kcLine.Text;
    }
}
