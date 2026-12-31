using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, quantitative aspects of chemical change: the mole road map. Stoichiometry is about a quarter of the written marks of
    /// Paper 2 in the November papers of 2022 to 2025, and 83 % of those marks are calculations (see docs/physical-sciences-grade-11-plan.md).
    /// Every one of them goes the same way: change what is given into moles, cross the equation with the mole ratio, and change the moles
    /// into what is asked. The board is a road map with two hubs, n of the given substance and n of the asked one, and a road for each
    /// formula. The learner walks the roads one at a time and each road writes its line of working with the numbers. Five kinds of problem:
    /// one substance to another, a limiting reagent, percentage purity, percentage yield, and the empirical and molecular formula
    /// (each element's mass into moles, divide by the smallest, whole numbers, then M ÷ M of the empirical formula). Each wrong road
    /// gets a hint about why it doesn't go there.
    /// </summary>
    public class MoleRoadMap : Experiment, IGrade11
    {
        public const double Vm = 22.4, Na = 6.02e23;
        public static readonly string[] Roads =
        {
            "m → n: n = m/M", "N → n: n = N ÷ 6,02 × 10²³", "V → n: n = V/Vm (a gas)", "c and V → n: n = cV", "Compare n ÷ coefficient: which runs out first?",
            "Cross the equation: the mole ratio", "n → m: m = nM", "n → N: N = n × 6,02 × 10²³", "n → V: V = nVm", "n → c: c = n/V", "Purity: m(pure) ÷ m(sample) × 100",
            "Divide each n by the smallest n", "Whole numbers: multiply the ratio", "Molecular formula: M ÷ M(empirical)",
            "Yield: m(actual) ÷ m(theoretical) × 100"
        };
        public const int MtoN = 0, NtoN = 1, VtoN = 2, CtoN = 3, Compare = 4, Ratio = 5, NtoM = 6, NtoP = 7, NtoV = 8, NtoC = 9, Purity = 10, Divide = 11, Whole = 12, Molecular = 13, Yield = 14;
        public static readonly string[] Kinds = { "One substance to another", "A limiting reagent", "Percentage purity", "Percentage yield", "Empirical and molecular formula" };

        /// <summary>Molar masses of the elements, as on the data sheet.</summary>
        public static readonly Dictionary<string, double> Elements = new Dictionary<string, double> { ["C"] = 12, ["H"] = 1, ["O"] = 16, ["N"] = 14, ["Fe"] = 56, ["Mg"] = 24, ["S"] = 32, ["Na"] = 23 };
        /// <summary>Compounds for the formula problems: the elements in the true formula, whether it is made of molecules (so a molecular
        /// formula is asked), and whether the data comes as masses from an experiment instead of percentages.</summary>
        public static readonly ((string el, int count)[] atoms, bool molecules, bool masses)[] Compounds =
        {
            (new[] { ("C", 6), ("H", 12), ("O", 6) }, true, false), (new[] { ("C", 2), ("H", 6) }, true, false), (new[] { ("C", 4), ("H", 10) }, true, false),
            (new[] { ("C", 3), ("H", 8) }, true, false), (new[] { ("C", 2), ("H", 4) }, true, false), (new[] { ("C", 6), ("H", 6) }, true, false),
            (new[] { ("N", 2), ("O", 4) }, true, false), (new[] { ("C", 2), ("H", 4), ("O", 2) }, true, false),
            (new[] { ("Fe", 2), ("O", 3) }, false, true), (new[] { ("Mg", 1), ("O", 1) }, false, true), (new[] { ("Na", 2), ("S", 1), ("O", 4) }, false, false)
        };

        /// <summary>A formula with subscript numbers, such as C₆H₁₂O₆.</summary>
        public static string Write(IEnumerable<(string el, int count)> atoms) =>
            string.Concat(atoms.Select(a => a.el + (a.count == 1 ? "" : string.Concat(a.count.ToString().Select(ch => "₀₁₂₃₄₅₆₇₈₉"[ch - '0'])))));

        /// <summary>A balanced equation: each species with its coefficient, molar mass and whether it is a gas.</summary>
        public class Reaction
        {
            public string Text; public (string f, int k, double M, bool gas)[] Species; public int Reactants;
            public (string f, int k, double M, bool gas) this[string f] => Species.First(s => s.f == f);
        }
        public static readonly Reaction[] Reactions =
        {
            new Reaction { Text = "Zn + 2HCl → ZnCl₂ + H₂", Reactants = 2, Species = new[] { ("Zn", 1, 65.0, false), ("HCl", 2, 36.5, false), ("ZnCl₂", 1, 136.0, false), ("H₂", 1, 2.0, true) } },
            new Reaction { Text = "Mg + 2HCl → MgCl₂ + H₂", Reactants = 2, Species = new[] { ("Mg", 1, 24.0, false), ("HCl", 2, 36.5, false), ("MgCl₂", 1, 95.0, false), ("H₂", 1, 2.0, true) } },
            new Reaction { Text = "CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂", Reactants = 2, Species = new[] { ("CaCO₃", 1, 100.0, false), ("HCl", 2, 36.5, false), ("CaCl₂", 1, 111.0, false), ("H₂O", 1, 18.0, false), ("CO₂", 1, 44.0, true) } },
            new Reaction { Text = "N₂ + 3H₂ → 2NH₃", Reactants = 2, Species = new[] { ("N₂", 1, 28.0, true), ("H₂", 3, 2.0, true), ("NH₃", 2, 17.0, true) } },
            new Reaction { Text = "C₃H₈ + 5O₂ → 3CO₂ + 4H₂O", Reactants = 2, Species = new[] { ("C₃H₈", 1, 44.0, true), ("O₂", 5, 32.0, true), ("CO₂", 3, 44.0, true), ("H₂O", 4, 18.0, false) } },
            new Reaction { Text = "2NaOH + H₂SO₄ → Na₂SO₄ + 2H₂O", Reactants = 2, Species = new[] { ("NaOH", 2, 40.0, false), ("H₂SO₄", 1, 98.0, false), ("Na₂SO₄", 1, 142.0, false), ("H₂O", 2, 18.0, false) } }
        };

        /// <summary>One problem: the steps it needs in order, each with its road and its line of working.</summary>
        public class Problem
        {
            public string Story, Asked; public Reaction R; public List<(int road, string line)> Steps = new List<(int, string)>(); public double Answer; public string Unit;
            /// <summary>Roads that may come in either order: the two reactants of a limiting reagent problem.</summary>
            public int Free;
            /// <summary>A formula problem: no equation to cross, and the answer is a formula.</summary>
            public bool Formula; public string Text;
        }

        Problem now; int done, wrong, solved; string hint = "";
        AtpForcesBoard board; Sign story, equation, result; readonly Sign[] log = new Sign[7]; readonly List<(Shape road, int id)> roads = new List<(Shape, int)>();
        readonly Dictionary<string, Sign> hubs = new Dictionary<string, Sign>(); Shape walker; LabChoice kind, road;

        public override string Id => "mole-road-map";
        public override string Title => "The mole road map: every stoichiometry problem in three moves";
        public override string Topic => "Quantitative aspects of chemical change";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Solve stoichiometry problems as a walk on a road map: change what is given into moles, cross the equation with the mole ratio, and change the moles into what is asked. Then do the same for a limiting reagent, percentage purity and percentage yield, and find empirical and molecular formulae.";
        public override string[] Method => new[]
        {
            "Read the problem and the balanced equation. What is given, of which substance? What is asked, of which substance?",
            "Choose a road and take it. Each road writes its line of working.",
            "Moles are the only way across the equation: the mole ratio links n of one substance to n of another.",
            "When you reach what is asked, the answer shows. Then take a new problem, or another kind."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "What is given and what is asked"), ("Dependent", "The roads to take, and the answer"), ("Controlled", "The balanced equation; gases at STP") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is calculation only." };
        public override string Model => "Gases are at STP, where one mole of any gas has a volume of 22,4 dm³. Molar masses are rounded as on the data sheet.";
        public override string[] DataSheet => new[] { "n = m/M", "n = N/N<sub>A</sub>, N<sub>A</sub> = 6,02 × 10²³ mol⁻¹", "n = V/V<sub>m</sub>, V<sub>m</sub> = 22,4 dm³·mol⁻¹ at STP", "c = n/V", "% purity = m(pure) ÷ m(sample) × 100", "% yield = m(actual) ÷ m(theoretical) × 100" };

        public Problem Now => now; public int Done => done; public bool Solved => now != null && done == now.Steps.Count;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            story = board.Words("", 0, 3.4, 0.3); equation = board.Words("", 0, 2.85, 0.34, "7C2D12");
            // the two hubs and their roads; the walker shows where the working stands
            Hub("nA", "n(given)", -3.2, 0.9, "1D4ED8"); Hub("nB", "n(asked)", 3.2, 0.9, "1D4ED8");
            Hub("m", "m", -5.6, 2.0); Hub("N", "N", -5.6, 0.9); Hub("V", "V", -5.6, -0.2); Hub("c", "c, V", -3.2, -0.45);
            Hub("m2", "m", 5.6, 2.0); Hub("N2", "N", 5.6, 0.9); Hub("V2", "V", 5.6, -0.2); Hub("c2", "c", 3.2, -0.45);
            Hub("ratio", "simplest ratio", -1.3, 2.05, "6D28D9"); Hub("ef", "empirical", 1.4, 2.05, "6D28D9"); Hub("mf", "molecular", 3.9, 2.05, "6D28D9");
            Road(MtoN, -5.1, 1.85, -3.8, 1.05); Road(NtoN, -5.1, 0.9, -3.95, 0.9); Road(VtoN, -5.1, -0.05, -3.8, 0.75); Road(CtoN, -3.2, -0.15, -3.2, 0.6);
            Road(Ratio, -2.35, 0.9, 2.35, 0.9); Road(NtoM, 3.8, 1.05, 5.1, 1.85); Road(NtoP, 3.95, 0.9, 5.1, 0.9); Road(NtoV, 3.8, 0.75, 5.1, -0.05); Road(NtoC, 3.2, 0.6, 3.2, -0.15);
            Road(Divide, -2.75, 1.15, -1.9, 1.8); Road(Whole, -0.25, 2.05, 0.55, 2.05); Road(Molecular, 2.25, 2.05, 3.05, 2.05);
            board.Words("mole ratio", 0, 1.25, 0.26, "7C2D12");
            walker = board.Mark("F59E0B", 0.16, -3.2, 0.9);
            result = board.Words("", 0, -0.95, 0.32, "047857");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 0, -1.45 - 0.33 * i, 0.24, "0F172A");

            kind = Choice("kind", "Kind of problem", Kinds, () => { New(); });
            road = Choice("road", "Road", Roads); road.Visible = () => !Solved;
            Button("take", "Take this road", Take, true).Visible = () => !Solved;
            Button("new", "New problem", New, true).Visible = () => Solved;
            Button("again", "Start this problem again", () => { done = 0; wrong = 0; hint = ""; Message = "Back at the start. " + now.Story; }).Visible = () => !Solved && done > 0;
            Read("Steps", () => $"{done} of {now.Steps.Count}"); Read("Solved", () => solved.ToString());
            Table.Columns = new[] { new Column("Kind"), new Column("Problem"), new Column("Answer"), new Column("Wrong roads", "", 0) }; Table.Needed = 0;
            New(); Ask();
        }

        void Hub(string id, string text, double x, double y, string colour = "334155") { var s = board.Words(text, x, y, 0.3, colour); hubs[id] = s; }
        void Road(int id, double x0, double y0, double x1, double y1) { var s = board.Line("CBD5E1", 0.08, board.At(x0, y0, 0) - board.At(0, 0, 0), board.At(x1, y1, 0) - board.At(0, 0, 0)); roads.Add((s, id)); }

        static string Sci(double v)
        {
            int e = (int)Math.Floor(Math.Log10(Math.Abs(v))); double m = v / Math.Pow(10, e);
            if (Math.Round(m, 2) >= 10) { m /= 10; e++; }
            const string sup = "⁰¹²³⁴⁵⁶⁷⁸⁹"; string p = string.Concat(Math.Abs(e).ToString().Select(ch => sup[ch - '0']));
            return $"{Num(m, 2)} × 10{(e < 0 ? "⁻" : "")}{p}";
        }

        /// <summary>A new problem of the kind chosen, with its steps worked out.</summary>
        public void New()
        {
            done = 0; wrong = 0; hint = "";
            var r = Reactions[Random.Next(Reactions.Length)];
            if (kind.Index == 1) { NewLimiting(r); return; }
            if (kind.Index == 2) { NewPurity(); return; }
            if (kind.Index == 3) { NewYield(); return; }
            if (kind.Index == 4) { NewFormula(); return; }
            var sp = r.Species; var a = sp[Random.Next(sp.Length)]; var b = sp.Where(s => s.f != a.f).ElementAt(Random.Next(sp.Length - 1));
            // what is given: a mass, or a gas volume, or particles; what is asked the same
            int give = a.gas && Random.Next(2) == 0 ? VtoN : Random.Next(4) == 0 ? NtoN : MtoN, ask = b.gas && Random.Next(2) == 0 ? NtoV : Random.Next(5) == 0 ? NtoP : NtoM;
            double n = Math.Round(0.05 * Random.Next(2, 9) * a.k, 3), nb = n * b.k / a.k;
            var p = new Problem { R = r };
            string Given() => give == MtoN ? $"{Num(n * a.M, 2)} g of {a.f}" : give == VtoN ? $"{Num(n * Vm, 2)} dm³ of {a.f} at STP" : $"{Sci(n * Na)} molecules of {a.f}";
            bool aIn = Array.IndexOf(sp, a) < r.Reactants, bIn = Array.IndexOf(sp, b) < r.Reactants;
            p.Asked = (ask == NtoM ? $"the mass of {b.f}" : ask == NtoV ? $"the volume of {b.f} at STP" : $"the number of {b.f} particles") + (bIn ? " that reacts" : " that forms");
            p.Story = $"{Given()} {(aIn ? "reacts completely" : "forms")}. Find {p.Asked}.";
            p.Steps.Add((give, give == MtoN ? $"n({a.f}) = m/M = {Num(n * a.M, 2)}/{Num(a.M, 1)} = {Num(n, 3)} mol" : give == VtoN ? $"n({a.f}) = V/Vm = {Num(n * Vm, 2)}/22,4 = {Num(n, 3)} mol" : $"n({a.f}) = N ÷ 6,02 × 10²³ = {Sci(n * Na)} ÷ 6,02 × 10²³ = {Num(n, 3)} mol"));
            p.Steps.Add((Ratio, $"{a.f} : {b.f} = {a.k} : {b.k}, so n({b.f}) = {Num(n, 3)} × {b.k}/{a.k} = {Num(nb, 3)} mol"));
            if (ask == NtoM) { p.Answer = nb * b.M; p.Unit = "g"; p.Steps.Add((NtoM, $"m({b.f}) = nM = {Num(nb, 3)} × {Num(b.M, 1)} = {Num(p.Answer, 2)} g")); }
            else if (ask == NtoV) { p.Answer = nb * Vm; p.Unit = "dm³"; p.Steps.Add((NtoV, $"V({b.f}) = nVm = {Num(nb, 3)} × 22,4 = {Num(p.Answer, 2)} dm³")); }
            else { p.Answer = nb * Na; p.Unit = "particles"; p.Steps.Add((NtoP, $"N({b.f}) = n × 6,02 × 10²³ = {Num(nb, 3)} × 6,02 × 10²³ = {Sci(p.Answer)}")); }
            Start(p);
        }

        void NewLimiting(Reaction r)
        {
            var x = r.Species[0]; var y = r.Species[1]; var z = r.Species[r.Reactants];
            double nx = Math.Round(0.05 * Random.Next(2, 8), 2), ny = Math.Round(nx * y.k / x.k * (Random.Next(2) == 0 ? 0.6 : 1.6), 3);
            bool xLimits = nx / x.k < ny / y.k; var lim = xLimits ? x : y; double nl = xLimits ? nx : ny, nz = nl * z.k / lim.k;
            var p = new Problem { R = r, Free = 2 };
            string Amount((string f, int k, double M, bool gas) s, double n) => s.f == "HCl" || s.f == "H₂SO₄" || s.f == "NaOH" ? $"{Num(n * s.M, 2)} g of {s.f}" : s.gas ? $"{Num(n * Vm, 2)} dm³ of {s.f} at STP" : $"{Num(n * s.M, 2)} g of {s.f}";
            int Road((string f, int k, double M, bool gas) s) => s.gas && !(s.f == "HCl") ? VtoN : MtoN;
            string Line((string f, int k, double M, bool gas) s, double n) => Road(s) == VtoN ? $"n({s.f}) = V/Vm = {Num(n * Vm, 2)}/22,4 = {Num(n, 3)} mol" : $"n({s.f}) = m/M = {Num(n * s.M, 2)}/{Num(s.M, 1)} = {Num(n, 3)} mol";
            p.Asked = z.gas ? $"the volume of {z.f} at STP" : $"the mass of {z.f}";
            p.Story = $"{Amount(x, nx)} and {Amount(y, ny)} react. Which is the limiting reagent, and what is {p.Asked}?";
            p.Steps.Add((Road(x), Line(x, nx))); p.Steps.Add((Road(y), Line(y, ny)));
            p.Steps.Add((Compare, $"n ÷ coefficient: {x.f} {Num(nx / x.k, 3)}, {y.f} {Num(ny / y.k, 3)}: {lim.f} is the limiting reagent"));
            p.Steps.Add((Ratio, $"{lim.f} : {z.f} = {lim.k} : {z.k}, so n({z.f}) = {Num(nl, 3)} × {z.k}/{lim.k} = {Num(nz, 3)} mol"));
            if (z.gas) { p.Answer = nz * Vm; p.Unit = "dm³"; p.Steps.Add((NtoV, $"V({z.f}) = nVm = {Num(nz, 3)} × 22,4 = {Num(p.Answer, 2)} dm³")); }
            else { p.Answer = nz * z.M; p.Unit = "g"; p.Steps.Add((NtoM, $"m({z.f}) = nM = {Num(nz, 3)} × {Num(z.M, 1)} = {Num(p.Answer, 2)} g")); }
            Start(p);
        }

        void NewPurity()
        {
            var r = Reactions[Random.Next(3)]; var metal = r.Species[0]; var gas = r.Species.Last();
            double n = Math.Round(0.02 * Random.Next(3, 10), 2), pure = n * metal.M, pct = 60 + 5 * Random.Next(0, 7), sample = Math.Round(pure / pct * 100, 2);
            var p = new Problem { R = r, Asked = $"the percentage purity of the {metal.f}" };
            p.Story = $"A {Num(sample, 2)} g sample of impure {metal.f} reacts with excess acid and gives {Num(n * Vm, 3)} dm³ of {gas.f} at STP. Find the percentage purity.";
            p.Steps.Add((VtoN, $"n({gas.f}) = V/Vm = {Num(n * Vm, 3)}/22,4 = {Num(n, 3)} mol"));
            p.Steps.Add((Ratio, $"{gas.f} : {metal.f} = 1 : 1, so n({metal.f}) = {Num(n, 3)} mol"));
            p.Steps.Add((NtoM, $"m({metal.f}) pure = nM = {Num(n, 3)} × {Num(metal.M, 1)} = {Num(pure, 2)} g"));
            p.Answer = pure / sample * 100; p.Unit = "%";
            p.Steps.Add((Purity, $"% purity = {Num(pure, 2)} ÷ {Num(sample, 2)} × 100 = {Num(p.Answer, 1)} %"));
            Start(p);
        }

        void NewYield()
        {
            var r = Reactions[Random.Next(Reactions.Length)]; var a = r.Species[Random.Next(r.Reactants)]; var other = r.Species.First(x => x.f != a.f && Array.IndexOf(r.Species, x) < r.Reactants);
            var z = r.Species.Skip(r.Reactants).First(x => x.f != "H₂O");
            double n = Math.Round(0.05 * Random.Next(2, 9) * a.k, 3), nz = n * z.k / a.k, theory = nz * z.M, pct = 60 + 5 * Random.Next(0, 7), actual = Math.Round(theory * pct / 100, 2);
            var p = new Problem { R = r, Asked = $"the percentage yield of {z.f}" };
            p.Story = $"{Num(n * a.M, 2)} g of {a.f} reacts with excess {other.f}, and {Num(actual, 2)} g of {z.f} is collected. Find the percentage yield.";
            p.Steps.Add((MtoN, $"n({a.f}) = m/M = {Num(n * a.M, 2)}/{Num(a.M, 1)} = {Num(n, 3)} mol"));
            p.Steps.Add((Ratio, $"{a.f} : {z.f} = {a.k} : {z.k}, so n({z.f}) = {Num(n, 3)} × {z.k}/{a.k} = {Num(nz, 3)} mol"));
            p.Steps.Add((NtoM, $"m({z.f}) theoretical = nM = {Num(nz, 3)} × {Num(z.M, 1)} = {Num(theory, 2)} g"));
            p.Answer = actual / theory * 100; p.Unit = "%";
            p.Steps.Add((Yield, $"% yield = {Num(actual, 2)} ÷ {Num(theory, 2)} × 100 = {Num(p.Answer, 1)} %"));
            Start(p);
        }

        /// <summary>The empirical formula from percentages or from masses, and the molecular formula from the molar mass.</summary>
        public void NewFormula()
        {
            var (atoms, molecules, masses) = Compounds[Random.Next(Compounds.Length)];
            double M = atoms.Sum(x => x.count * Elements[x.el]);
            int g = atoms.Select(x => x.count).Aggregate(Gcd); var ef = atoms.Select(x => (x.el, count: x.count / g)).ToArray();
            double Mef = ef.Sum(x => x.count * Elements[x.el]);
            var p = new Problem { Formula = true, Unit = "" };
            // the data: percentages to one decimal, or masses from burning a metal
            double scale = masses ? Math.Round(0.1 * Random.Next(2, 9), 1) : 1;
            var data = atoms.Select(x => (x.el, m: masses ? Math.Round(scale * x.count * Elements[x.el], 2) : Math.Round(x.count * Elements[x.el] / M * 100, 1))).ToArray();
            var n = data.Select(d => (d.el, n: d.m / Elements[d.el])).ToArray(); double least = n.Min(x => x.n);
            var ratio = n.Select(x => (x.el, r: x.n / least)).ToArray();
            int k = Enumerable.Range(1, 4).First(i => ratio.All(x => Math.Abs(x.r * i - Math.Round(x.r * i)) < 0.08));
            string metalName = atoms[0].el == "Fe" ? "iron" : "magnesium";
            double total = Math.Round(data.Sum(d => d.m), 2);
            if (masses)
                p.Story = $"{Num(data[0].m, 2)} g of {metalName} burns in oxygen and gives {Num(total, 2)} g of its oxide. Find the empirical formula of the oxide.";
            else
                p.Story = $"A compound is {string.Join(", ", data.Select(d => $"{Num(d.m, 1)} % {d.el}").ToArray())} by mass." + (molecules ? $" Its molar mass is {Num(M, 0)} g·mol⁻¹. Find its empirical and molecular formulae." : " Find its empirical formula.");
            p.Asked = molecules ? "the molecular formula" : "the empirical formula";
            string first = masses ? $"m(O) = {Num(total, 2)} − {Num(data[0].m, 2)} = {Num(data[1].m, 2)} g; " : "In 100 g: ";
            p.Steps.Add((MtoN, first + string.Join(", ", n.Select((x, i) => $"n({x.el}) = {Num(data[i].m, 2)}/{Num(Elements[x.el], 0)} = {Num(x.n, 3)} mol"))));
            string efText = Write(ef);
            p.Steps.Add((Divide, $"÷ {Num(least, 3)}: " + string.Join(" : ", ratio.Select(x => $"{x.el} {Num(x.r, 2)}")) + (k == 1 ? $", so the empirical formula is {efText}" : "")));
            if (k > 1) p.Steps.Add((Whole, $"× {k}: " + string.Join(" : ", ratio.Select(x => $"{x.el} {Num(Math.Round(x.r * k), 0)}")) + $", so the empirical formula is {efText}"));
            p.Text = efText; p.Answer = Mef;
            if (molecules)
            {
                int times = (int)Math.Round(M / Mef); p.Text = Write(atoms); p.Answer = M;
                p.Steps.Add((Molecular, $"M({efText}) = {Num(Mef, 0)} g·mol⁻¹; {Num(M, 0)} ÷ {Num(Mef, 0)} = {times}, so the molecular formula is {p.Text}"));
            }
            Start(p);
        }

        static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);

        void Start(Problem p) { now = p; road.Index = 0; Message = p.Story; }

        /// <summary>The help for a road that is not the next one, or "" when it is right.</summary>
        public string Check(int r)
        {
            var p = now; if (Solved) return "";
            var want = p.Steps[done].road;
            bool ok = r == want || p.Free == 2 && done < 2 && (r == p.Steps[0].road || r == p.Steps[1].road);
            if (ok) return "";
            if (p.Formula)
            {
                if (r == Ratio || r == Compare) return "There is no equation here. You find the ratio of the atoms in one compound.";
                if (want == MtoN) return r == Divide || r == Whole || r == Molecular ? "First change the mass of each element into moles. Atoms combine in a ratio of moles, not of grams." : "Each element is given as a mass (or a percentage, which is the mass in 100 g). Use n = m/M.";
                if (want == Divide) return r == Molecular ? "Find the simplest ratio first: the empirical formula." : "Now compare the moles: divide each one by the smallest.";
                if (want == Whole) return r == Molecular ? "The ratio isn't whole numbers yet. Multiply it until every number is whole." : "One number in the ratio isn't whole. Multiply them all by the same small number.";
                if (want == Molecular) return "You have the empirical formula. The molar mass tells how many of those units make one molecule.";
            }
            if (r == Divide || r == Whole || r == Molecular) return "Those roads are for finding a formula. This problem crosses an equation.";
            if (want == Yield) return "You have the theoretical mass, the most that could form. Compare the mass collected with it.";
            if (r == Yield) return p.Steps.Any(x => x.road == Yield) ? "First find the theoretical mass: the mass that would form if all of it reacted." : "Yield compares the mass collected with the theoretical mass. This problem doesn't ask about yield.";
            bool atStart = done == 0 || p.Free == 2 && done < 2;
            if (r == Ratio && atStart) return "The mole ratio links moles to moles. First change what is given into moles.";
            if (r == Ratio && p.Free == 2 && want == Compare) return "Two reactants are given. Which one runs out first? Only the limiting reagent decides how much product forms.";
            if (r == Compare && p.Free != 2) return "Only one reactant is given here, so there is nothing to compare.";
            if (atStart && (r == NtoM || r == NtoV || r == NtoP || r == NtoC)) return "Those roads leave the moles. You don't have moles yet: what is given?";
            if (atStart && r == MtoN && want == VtoN) return "The given quantity is a volume of a gas, not a mass.";
            if (atStart && r == VtoN && want == MtoN) return "The given quantity is a mass. n = V/Vm is only for a volume of gas.";
            if (atStart && r == NtoN) return "No number of particles is given.";
            if (want == Ratio && (r == NtoM || r == NtoV || r == NtoP)) return "These moles belong to the given substance. Cross the equation first: the question asks about another substance.";
            if (want == NtoM && r == NtoV || want == NtoV && r == NtoM) return $"Read the question again: it asks for {p.Asked}.";
            if (want == Purity) return "You have the mass of pure substance. Compare it with the mass of the sample.";
            if (r == Purity && p.Steps.Any(x => x.road == Yield)) return "The sample isn't impure here: some product was lost. Find the percentage yield.";
            if (r == Purity) return "Purity compares the mass of the pure substance with the mass of the sample. Do you have the pure mass yet?";
            return $"That road doesn't help here. You need {p.Asked}.";
        }

        void Take()
        {
            var h = Check(road.Index);
            if (h != "") { wrong++; hint = h; Message = h; return; }
            if (now.Free == 2 && done < 2 && road.Index != now.Steps[done].road) { var t = now.Steps[0]; now.Steps[0] = now.Steps[1]; now.Steps[1] = t; }
            done++; hint = "";
            if (Solved)
            {
                solved++;
                Message = $"Solved: {Answer()}. " + (wrong == 0 ? "Every road was right the first time." : $"{wrong} wrong road{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { Kinds[kind.Index], now.Story, Answer(), wrong });
            }
            else Message = "Right road: " + now.Steps[done - 1].line + ". " + (now.Steps[done].road == Ratio ? "Next: cross the equation." : "Choose the next road.");     // the line just written, readable on a phone
        }

        string Answer() => now.Formula ? now.Text : now.Unit == "particles" ? Sci(now.Answer) + " particles" : $"{Num(now.Answer, now.Unit == "%" ? 1 : 2)} {now.Unit}";

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 2.4 : 2.9, 0, phone ? 21.5 : 20, 0, 3);
            story.Text = phone ? "" : now.Story.Length > 90 ? now.Story.Substring(0, now.Story.LastIndexOf(' ', 90)) + " …" : now.Story; equation.Text = now.R?.Text ?? "No equation: the moles of each element give the formula";
            for (int i = 0; i < log.Length; i++) log[i].Text = i < done ? now.Steps[i].line : "";
            result.Text = Solved ? "Answer: " + Answer() : "";
            int last = done > 0 ? now.Steps[done - 1].road : -1;
            foreach (var (shape, id) in roads) shape.Colour = now.Steps.Take(done).Any(s => s.road == id) ? "F59E0B" : "CBD5E1";
            var at = last == Ratio ? hubs["nB"] : last == NtoM || last == Purity ? hubs["m2"] : last == NtoV ? hubs["V2"] : last == NtoP ? hubs["N2"] : last == NtoC ? hubs["c2"] : last == Yield ? hubs["m2"] :
                last == Divide ? hubs["ratio"] : last == Whole ? hubs["ef"] : last == Molecular ? hubs["mf"] : hubs["nA"];
            walker.At = at.At + new V3(0, -0.32, -0.02);
        }

        protected override Cell[] Measure() { Message = "Each problem that you solve is recorded by itself."; return null; }

        void Ask()
        {
            double m = 0.5 * Random.Next(4, 13), nMg = m / 24;
            Questions.Add(new Question
            {
                Concept = "Volume of gas from a mass", Marks = 4, Unit = "dm³",
                Ask = $"{Num(m, 1)} g of magnesium reacts completely with excess hydrochloric acid: Mg + 2HCl → MgCl₂ + H₂. Calculate the volume of hydrogen formed at STP.",
                Answer = () => nMg * Vm,
                Working = () => new[] { $"n(Mg) = m/M = {Num(m, 1)}/24 = {Num(nMg, 3)} mol", "Mg : H₂ = 1 : 1", $"V(H₂) = nVm = {Num(nMg, 3)} × 22,4 = {Num(nMg * Vm, 2)} dm³" },
                Why = "Mass to moles, across the equation with the ratio, then moles to volume.",
                Slips =
                {
                    new Slip { Value = () => m / 24 * 2 * Vm, Code = "ratio-of-acid", Help = "Use the ratio of Mg to H₂, not of HCl." },
                    new Slip { Value = () => m * Vm, Code = "mass-for-moles", Help = "Change the mass into moles first." },
                    new Slip { Value = () => m / 2 * Vm, Code = "wrong-molar-mass", Help = "Use the molar mass of the substance that is given, Mg." }
                }
            });
            double zn = 0.05 * Random.Next(2, 6), hcl = Math.Round(zn * 2 * 0.6, 3);
            Questions.Add(new Question
            {
                Concept = "Find the limiting reagent", Marks = 3,
                Ask = $"{Num(zn * 65, 2)} g of Zn is added to a solution with {Num(hcl * 36.5, 2)} g of HCl: Zn + 2HCl → ZnCl₂ + H₂. Which is the limiting reagent?",
                Options = new[] { "HCl", "Zn", "Neither: they react exactly" },
                Why = $"n(Zn) = {Num(zn, 3)} mol needs {Num(2 * zn, 3)} mol HCl, but there is only {Num(hcl, 3)} mol. So HCl runs out first.",
                Slips = { new Slip { Option = 1, Code = "smaller-mass", Help = "Compare moles divided by coefficients, not masses." }, new Slip { Option = 2, Code = "forgot-ratio", Help = "One Zn needs two HCl. Divide each n by its coefficient." } }
            });
            Questions.Add(new Question
            {
                Concept = "Product from the limiting reagent", Marks = 3, Unit = "dm³",
                Ask = "In the same reaction, calculate the volume of hydrogen at STP.",
                Answer = () => hcl / 2 * Vm,
                Working = () => new[] { $"n(HCl) = {Num(hcl * 36.5, 2)}/36,5 = {Num(hcl, 3)} mol: HCl limits", "HCl : H₂ = 2 : 1", $"V(H₂) = {Num(hcl / 2, 4)} × 22,4 = {Num(hcl / 2 * Vm, 2)} dm³" },
                Why = "The limiting reagent decides how much product forms.",
                Slips = { new Slip { Value = () => zn * Vm, Code = "excess-for-limiting", Help = "Zn is in excess. Use the reagent that runs out." }, new Slip { Value = () => hcl * Vm, Code = "ratio-skipped", Help = "Two HCl give one H₂." } }
            });
            double nc = 0.02 * Random.Next(4, 10), pct = 70 + 5 * Random.Next(0, 5), sample = Math.Round(nc * 100 / pct * 100, 2);
            Questions.Add(new Question
            {
                Concept = "Percentage purity", Marks = 4, Unit = "%",
                Ask = $"A {Num(sample, 2)} g sample of impure limestone reacts with excess HCl and gives {Num(nc * Vm, 3)} dm³ of CO₂ at STP: CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂. Calculate the percentage purity of the CaCO₃.",
                Answer = () => nc * 100 / sample * 100, Within = 0.03,
                Working = () => new[] { $"n(CO₂) = {Num(nc * Vm, 3)}/22,4 = {Num(nc, 3)} mol", "CO₂ : CaCO₃ = 1 : 1", $"m(CaCO₃) = {Num(nc, 3)} × 100 = {Num(nc * 100, 2)} g", $"% purity = {Num(nc * 100, 2)} ÷ {Num(sample, 2)} × 100 = {Num(nc * 100 / sample * 100, 1)} %" },
                Why = "Only the pure CaCO₃ makes gas, so the gas gives the mass of pure CaCO₃.",
                Slips = { new Slip { Value = () => sample / (nc * 100) * 100, Code = "purity-upside-down", Help = "The pure mass is part of the sample: divide it by the sample." }, new Slip { Value = () => nc * 44 / sample * 100, Code = "mass-of-gas", Help = "That is the mass of CO₂. You need the mass of CaCO₃." } }
            });
            double nMg2 = 0.05 * Random.Next(2, 7), pctY = 65 + 5 * Random.Next(0, 6), theoryY = nMg2 * 95, actualY = Math.Round(theoryY * pctY / 100, 2);
            Questions.Add(new Question
            {
                Concept = "Percentage yield", Marks = 4, Unit = "%", Within = 0.03,
                Ask = $"{Num(nMg2 * 24, 2)} g of Mg reacts with excess HCl: Mg + 2HCl → MgCl₂ + H₂. Only {Num(actualY, 2)} g of MgCl₂ is collected. Calculate the percentage yield.",
                Answer = () => actualY / theoryY * 100,
                Working = () => new[] { $"n(Mg) = {Num(nMg2 * 24, 2)}/24 = {Num(nMg2, 3)} mol", "Mg : MgCl₂ = 1 : 1", $"m(MgCl₂) theoretical = {Num(nMg2, 3)} × 95 = {Num(theoryY, 2)} g", $"% yield = {Num(actualY, 2)} ÷ {Num(theoryY, 2)} × 100 = {Num(actualY / theoryY * 100, 1)} %" },
                Why = "The theoretical mass is what would form if all the Mg reacted. The yield compares what was collected with it.",
                Slips = { new Slip { Value = () => theoryY / actualY * 100, Code = "yield-upside-down", Help = "The mass collected is part of the theoretical mass: divide it by the theoretical mass." }, new Slip { Value = () => actualY / (nMg2 * 24) * 100, Code = "reactant-for-theory", Help = "Compare with the mass of MgCl₂ that could form, not the mass of Mg." } }
            });
            Questions.Add(new Question
            {
                Concept = "Empirical formula", Marks = 4,
                Ask = "A compound is 40,0 % C, 6,7 % H and 53,3 % O by mass. Its molar mass is 180 g·mol⁻¹. What is its empirical formula?",
                Options = new[] { "CH₂O", "C₆H₁₂O₆", "C₃H₇O₃", "CHO" },
                Why = "In 100 g: n(C) = 40,0/12 = 3,33 mol, n(H) = 6,7/1 = 6,7 mol, n(O) = 53,3/16 = 3,33 mol. Divide by 3,33: 1 : 2 : 1, so CH₂O. The molecular formula is C₆H₁₂O₆, because 180 ÷ 30 = 6.",
                Slips = { new Slip { Option = 1, Code = "molecular-for-empirical", Help = "That is the molecular formula. The empirical formula is the simplest whole-number ratio." }, new Slip { Option = 2, Code = "mass-ratio", Help = "Change each percentage into moles before you compare." }, new Slip { Option = 3, Code = "forgot-divide", Help = "Divide each number of moles by the smallest one: H is twice the others." } }
            });
            Questions.Add(new Question
            {
                Concept = "Define limiting reagent", Marks = 2, Ask = "Which statement describes the limiting reagent?",
                Options = new[] { "The substance that is used up completely in a reaction", "The substance with the smallest mass", "The substance that is left over at the end", "The substance with the smallest coefficient in the equation" },
                Why = "The limiting reagent is used up first, and so it stops the reaction and decides how much product forms.",
                Slips = { new Slip { Option = 1, Code = "smaller-mass", Help = "Masses don't decide it: moles and the ratio do." }, new Slip { Option = 2, Code = "excess-for-limiting", Help = "That is the reagent in excess." } }
            });
        }
    }
}
