using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A trainer for the equations of questions 8 and 9 of Paper 2: a half-reaction or a net cell reaction written from Table 4
    /// came in 7 of the 8 sittings from June 2023 to November 2026, often twice (34 marks;
    /// docs/exam-scenarios/electrochem-subquestions.md). Two half-reactions are taken from the table. The board shows, one step at a
    /// time, which one is reduced, how the other is turned round, how the electrons are balanced, the net equation and E°cell.
    /// </summary>
    public class TableFourEquations : Experiment
    {
        public class Couple
        {
            public string Name; public (int c, string s)[] Ox, Red; public int N; public double E;
            public string Reduction(int k = 1) => $"{Side(Ox, k)} + {ElectrochemText.Electrons(N * k)} → {Side(Red, k)}";
            public string Oxidation(int k = 1) => $"{Side(Red, k)} → {Side(Ox, k)} + {ElectrochemText.Electrons(N * k)}";
            public IEnumerable<string> Species => Ox.Concat(Red).Select(x => x.s);
        }
        static Couple C(string name, double e, int n, (int, string)[] ox, (int, string)[] red) => new Couple { Name = name, E = e, N = n, Ox = ox, Red = red };
        static (int, string)[] S(params (int, string)[] x) => x;

        /// <summary>From Table 4 of the data sheet, weakest oxidising agent first.</summary>
        public static readonly Couple[] All =
        {
            C("Mg²⁺/Mg", -2.36, 2, S((1, "Mg²⁺")), S((1, "Mg"))), C("Al³⁺/Al", -1.66, 3, S((1, "Al³⁺")), S((1, "Al"))), C("Zn²⁺/Zn", -0.76, 2, S((1, "Zn²⁺")), S((1, "Zn"))),
            C("Fe²⁺/Fe", -0.44, 2, S((1, "Fe²⁺")), S((1, "Fe"))), C("Ni²⁺/Ni", -0.27, 2, S((1, "Ni²⁺")), S((1, "Ni"))), C("Pb²⁺/Pb", -0.13, 2, S((1, "Pb²⁺")), S((1, "Pb"))),
            C("H⁺/H₂", 0.00, 2, S((2, "H⁺")), S((1, "H₂"))), C("Cu²⁺/Cu", 0.34, 2, S((1, "Cu²⁺")), S((1, "Cu"))), C("I₂/I⁻", 0.54, 2, S((1, "I₂")), S((2, "I⁻"))),
            C("Fe³⁺/Fe²⁺", 0.77, 1, S((1, "Fe³⁺")), S((1, "Fe²⁺"))), C("Ag⁺/Ag", 0.80, 1, S((1, "Ag⁺")), S((1, "Ag"))), C("Br₂/Br⁻", 1.07, 2, S((1, "Br₂")), S((2, "Br⁻"))),
            C("Cl₂/Cl⁻", 1.36, 2, S((1, "Cl₂")), S((2, "Cl⁻"))), C("MnO₄⁻/Mn²⁺", 1.51, 5, S((1, "MnO₄⁻"), (8, "H⁺")), S((1, "Mn²⁺"), (4, "H₂O")))
        };

        static string Side((int c, string s)[] terms, int k) => string.Join(" + ", terms.Select(t => (t.c * k == 1 ? "" : (t.c * k).ToString()) + t.s));
        static (int c, string s)[] Times((int c, string s)[] terms, int k) => terms.Select(t => (t.c * k, t.s)).ToArray();
        static (int c, string s)[] Merge(IEnumerable<(int c, string s)> terms) => terms.GroupBy(t => t.s).Select(g => (g.Sum(t => t.c), g.Key)).ToArray();
        static string F(double v) => (v > 0 ? "+" : "") + Redox.Fixed(v, 2);
        static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);

        /// <summary>One pair from the table: the one with the higher E° is reduced, at the cathode.</summary>
        public class Pair
        {
            public Couple Cathode, Anode;
            public int L => Cathode.N * Anode.N / Gcd(Cathode.N, Anode.N);
            public int KC => L / Cathode.N; public int KA => L / Anode.N;
            public double Emf => Cathode.E - Anode.E;
            public string Net => $"{Side(Merge(Times(Cathode.Ox, KC).Concat(Times(Anode.Red, KA))), 1)} → {Side(Merge(Times(Cathode.Red, KC).Concat(Times(Anode.Ox, KA))), 1)}";
            public string Unbalanced => $"{Side(Merge(Cathode.Ox.Concat(Anode.Red)), 1)} → {Side(Merge(Cathode.Red.Concat(Anode.Ox)), 1)}";
            public string Backwards => $"{Side(Merge(Times(Cathode.Red, KC).Concat(Times(Anode.Ox, KA))), 1)} → {Side(Merge(Times(Cathode.Ox, KC).Concat(Times(Anode.Red, KA))), 1)}";
            public string OxidisingAgent => Cathode.Ox[0].s;
            public string ReducingAgent => Anode.Red[0].s;
        }
        /// <summary>Two couples make a pair only if no species is in both, so that nothing cancels across the arrow.</summary>
        public static bool Fits(Couple a, Couple b) => a != b && Math.Abs(a.E - b.E) > 0.05 && !a.Species.Intersect(b.Species).Any();
        public static Pair Make(Couple a, Couple b) => a.E > b.E ? new Pair { Cathode = a, Anode = b } : new Pair { Cathode = b, Anode = a };

        Pair now; int step; LabChoice first, second; RatesEquilibriumBoard board; readonly Sign[] lines = new Sign[7]; Sign table;
        public static readonly string[] Steps =
        {
            "1. Find both half-reactions in Table 4. The table writes each one as a reduction.",
            "2. The higher E° is the stronger oxidising agent: it is reduced. Copy it as it is.",
            "3. The other is oxidised: turn it round, so that the electrons are on the right.",
            "4. Balance the electrons: multiply each half-reaction to the same number.",
            "5. Add, and cancel the electrons: the net cell reaction.",
            "6. E°cell = E°cathode − E°anode, both from the table as they stand."
        };

        public override string Id => "table4-equations";
        public override string Title => "Equations from Table 4: half-reactions and the net reaction";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Pick two half-reactions from Table 4. Decide which is reduced and which is oxidised, balance the electrons, and write the net cell reaction and E°cell, one step at a time.";
        public override string[] Method => new[]
        {
            "Choose two half-reactions. Press Next step, and say what comes next before you press again.",
            "Press New pair for a random pair from the table.",
            "Then answer the questions: each is a pair of the kind the papers use."
        };
        public override string Model => "The half-reactions and E° values are those of Table 4 of the data sheet, at standard conditions. Only pairs with no species in common are offered, so nothing cancels across the arrow.";
        public override string[] DataSheet => All.Reverse().Select(c => $"{c.Reduction()}   E° = {F(c.E)} V").ToArray();

        protected override void Build()
        {
            Scene.Look(0, 2.3, 0, 10.5, 0, 5);
            board = new RatesEquilibriumBoard(Scene, 0, 0.95, 0.9, 1.2, "", "").Table(); var legs = Scene.Shape("1E2630").Block(1.2, 0.95, 0.3); legs.At = new V3(0, 0.47, 0.95);
            table = board.Text("", 0, 2.05, 0.12, "1E3A8A"); table.Pixels = 12;
            for (int i = 0; i < lines.Length; i++) { lines[i] = board.Text("", 0, 1.62 - i * 0.22, 0.12, i == 4 ? "065F46" : "1E293B"); lines[i].Pixels = 12; }
            var names = All.Select(c => c.Name).ToArray();
            first = Choice("first", "First half-reaction", names, () => Fresh()); second = Choice("second", "Second half-reaction", names, () => Fresh());
            first.Index = Array.FindIndex(All, c => c.Name == "Zn²⁺/Zn"); second.Index = Array.FindIndex(All, c => c.Name == "Cu²⁺/Cu");
            var next = Button("next", "Next step", Next, true); next.Enabled = () => now != null && step < Steps.Length; next.Text = () => step < Steps.Length ? $"Next step ({step + 1} of {Steps.Length})" : "Done";
            Button("pair", "New pair", () => { Couple a, b; do { a = All[Random.Next(All.Length)]; b = All[Random.Next(All.Length)]; } while (!Fits(a, b)); first.Index = Array.IndexOf(All, a); second.Index = Array.IndexOf(All, b); Fresh(); });
            Read("Step", () => now == null ? "choose another pair" : step == 0 ? "not started" : Steps[step - 1]);
            Read("E°cell", () => now == null || step < 6 ? "–" : F(now.Emf) + " V");
            Fresh(); Ask();
        }

        void Fresh()
        {
            var a = All[first.Index]; var b = All[second.Index]; step = 0;
            now = Fits(a, b) ? Make(a, b) : null;
            Message = now == null ? (a == b ? "Choose two different half-reactions." : "These two share a species, or their E° values are too close. Choose another pair.") : "Press Next step.";
            Draw();
        }

        void Next() { if (now == null || step >= Steps.Length) return; step++; Draw(); Message = Steps[step - 1]; }

        void Draw()
        {
            foreach (var l in lines) l.Text = "";
            if (now == null) { table.Text = ""; return; }
            var p = now; var top = p.Cathode; var low = p.Anode;
            table.Text = $"Table 4:  {top.Reduction()}   E° = {F(top.E)} V\n              {low.Reduction()}   E° = {F(low.E)} V";
            if (step >= 2) lines[0].Text = $"Reduction (cathode): {top.Reduction()}";
            if (step >= 3) lines[1].Text = $"Oxidation (anode): {low.Oxidation()}";
            if (step >= 4) lines[2].Text = p.L == top.N && p.L == low.N ? $"The electrons balance already: {ElectrochemText.Electrons(p.L)} each" : $"× {p.KC}: {top.Reduction(p.KC)}\n× {p.KA}: {low.Oxidation(p.KA)}";
            if (step >= 5) lines[4].Text = "Net: " + p.Net;
            if (step >= 6) lines[5].Text = $"E°cell = {F(top.E)} − ({F(low.E)}) = {F(p.Emf)} V";
        }

        protected override void Tick(double dt) { }

        /// <summary>A wrong net reaction: both half-reactions added as the table writes them, without turning one round.</summary>
        public static string NotTurned(Pair p) => $"{Side(Merge(p.Cathode.Ox.Concat(p.Anode.Ox)), 1)} → {Side(Merge(p.Cathode.Red.Concat(p.Anode.Red)), 1)}";

        static Pair P(string a, string b) => Make(All.First(c => c.Name == a), All.First(c => c.Name == b));

        void Ask()
        {
            // Pairs of the kinds the papers use: two metals, three against two electrons, a halogen and a halide, and the permanganate.
            var pairs = new[] { P("Zn²⁺/Zn", "Cu²⁺/Cu"), P("Al³⁺/Al", "Cu²⁺/Cu"), P("Cl₂/Cl⁻", "Br₂/Br⁻"), P("Cu²⁺/Cu", "Ag⁺/Ag"), P("MnO₄⁻/Mn²⁺", "Fe³⁺/Fe²⁺") };
            foreach (var p in pairs)
            {
                var pair = p; bool extra = p.KC > 1 || p.KA > 1;
                var gaps = new List<Gap>
                {
                    new Gap(p.Cathode.Reduction(), p.Cathode.Oxidation(), p.Anode.Reduction()) { Help = "The higher E° in the table is reduced. Copy its half-reaction as it stands." },
                    new Gap(p.Anode.Oxidation(), p.Anode.Reduction(), $"{Side(p.Anode.Red, 1)} + {ElectrochemText.Electrons(p.Anode.N)} → {Side(p.Anode.Ox, 1)}") { Help = "The lower E° is oxidised: turn the half-reaction round, so that the electrons come out on the right." },
                    new Gap(p.Net, p.Backwards, extra ? p.Unbalanced : NotTurned(p)) { Help = extra ? "The electrons given must equal the electrons taken: multiply first." : "The oxidising agent and the reducing agent are on the left, and the reduced half is not turned round." },
                    new Gap($"{F(p.Emf)} V", $"{F(p.Cathode.E + p.Anode.E)} V", $"{F(-p.Emf)} V") { Help = "E°cell = E°cathode − E°anode, with the signs from the table." }
                };
                Questions.Add(new Question
                {
                    Concept = $"Equations: {p.Cathode.Name} and {p.Anode.Name}", Marks = 6, KeepOrder = true,
                    Show = () => { Put(pair); },
                    Ask = $"A cell is made from the {p.Cathode.Name} and the {p.Anode.Name} half-cells, at standard conditions. Use Table 4. Fill the gaps.",
                    Gaps = new Gaps
                    {
                        Heads = new[] { "Part", "Answer" },
                        Rows = new[] { "Reduction half-reaction | [0]", "Oxidation half-reaction | [1]", "Net cell reaction | [2]", "E°cell | [3]" },
                        All = gaps.ToArray()
                    },
                    Why = $"{p.Cathode.Name} has the higher E°, so {p.OxidisingAgent} is reduced and {p.ReducingAgent} is oxidised. Net: {p.Net}. E°cell = {F(p.Cathode.E)} − ({F(p.Anode.E)}) = {F(p.Emf)} V."
                });
            }
            var q = P("Cl₂/Cl⁻", "I₂/I⁻");
            Questions.Add(new Question
            {
                Concept = "Which is the oxidising agent", Marks = 2, Show = () => Put(q),
                Ask = "Chlorine gas is bubbled through a solution of potassium iodide. Which substance is the oxidising agent, and why?",
                Options = new[] { "Cl₂, because it is a stronger oxidising agent than I₂", "I⁻, because it gives electrons away", "Cl⁻, because it is lower in Table 4", "I₂, because it forms in the reaction" }, Right = 0,
                Why = "Cl₂ is higher in Table 4 than I₂, so Cl₂ is the stronger oxidising agent: it takes electrons from I⁻ and is reduced to Cl⁻.",
                Slips = { new Slip { Option = 1, Code = "reducing-for-oxidising", Help = "Giving electrons away makes I⁻ the reducing agent. The oxidising agent takes electrons." } }
            });
        }

        void Put(Pair p) { first.Index = Array.IndexOf(All, p.Cathode); second.Index = Array.IndexOf(All, p.Anode); Fresh(); for (int i = 0; i < Steps.Length; i++) Next(); }

        // ---- for the tests
        public Pair Now => now;
        public int StepNow => step;
        public string Line(int i) => lines[i].Text;
    }
}
