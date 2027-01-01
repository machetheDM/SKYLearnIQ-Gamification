using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, representing chemical change. Every Grade 10 Paper 2 counted in docs/physical-sciences-grade-10-plan.md asks the
    /// learner to balance an equation, about 10 of 100 marks with physical and chemical change: the combustion of methane or propane,
    /// the synthesis of ammonia or water, a metal in acid, the decomposition of hydrogen peroxide or calcium carbonate. Then it asks
    /// the learner to show that mass is conserved. The learner sets the number in front of each formula, reads the atoms on each side
    /// as a table, and checks. A wrong check names the element that doesn't balance, or says that the numbers aren't the smallest.
    /// When it balances, the board adds the molar masses on each side, to show that the mass is the same.
    /// </summary>
    public class EquationBalancer : Experiment, IGrade10
    {
        public class Species { public string Formula; public Dictionary<string, int> Atoms; public bool Left; }
        public class Equation { public string Name; public Species[] S; public int[] Right; }
        public static readonly Dictionary<string, double> Molar = new Dictionary<string, double> { ["H"] = 1, ["C"] = 12, ["N"] = 14, ["O"] = 16, ["Na"] = 23, ["Mg"] = 24, ["Al"] = 27, ["Cl"] = 35.5, ["Ca"] = 40, ["Fe"] = 56, ["Zn"] = 65 };
        static Species L(string f, string atoms) => new Species { Formula = f, Atoms = Parse(atoms), Left = true };
        static Species R(string f, string atoms) => new Species { Formula = f, Atoms = Parse(atoms), Left = false };
        static Dictionary<string, int> Parse(string atoms) => atoms.Split(' ').Select(a => a.Split(':')).ToDictionary(a => a[0], a => int.Parse(a[1]));
        public static readonly Equation[] Equations =
        {
            new Equation { Name = "Water from hydrogen", S = new[] { L("H₂", "H:2"), L("O₂", "O:2"), R("H₂O", "H:2 O:1") }, Right = new[] { 2, 1, 2 } },
            new Equation { Name = "Magnesium burns", S = new[] { L("Mg", "Mg:1"), L("O₂", "O:2"), R("MgO", "Mg:1 O:1") }, Right = new[] { 2, 1, 2 } },
            new Equation { Name = "Ammonia", S = new[] { L("N₂", "N:2"), L("H₂", "H:2"), R("NH₃", "N:1 H:3") }, Right = new[] { 1, 3, 2 } },
            new Equation { Name = "Methane burns", S = new[] { L("CH₄", "C:1 H:4"), L("O₂", "O:2"), R("CO₂", "C:1 O:2"), R("H₂O", "H:2 O:1") }, Right = new[] { 1, 2, 1, 2 } },
            new Equation { Name = "Sodium chloride", S = new[] { L("Na", "Na:1"), L("Cl₂", "Cl:2"), R("NaCl", "Na:1 Cl:1") }, Right = new[] { 2, 1, 2 } },
            new Equation { Name = "Iron rusts", S = new[] { L("Fe", "Fe:1"), L("O₂", "O:2"), R("Fe₂O₃", "Fe:2 O:3") }, Right = new[] { 4, 3, 2 } },
            new Equation { Name = "Propane burns", S = new[] { L("C₃H₈", "C:3 H:8"), L("O₂", "O:2"), R("CO₂", "C:1 O:2"), R("H₂O", "H:2 O:1") }, Right = new[] { 1, 5, 3, 4 } },
            new Equation { Name = "Hydrogen peroxide decomposes", S = new[] { L("H₂O₂", "H:2 O:2"), R("H₂O", "H:2 O:1"), R("O₂", "O:2") }, Right = new[] { 2, 2, 1 } },
            new Equation { Name = "Aluminium in acid", S = new[] { L("Al", "Al:1"), L("HCl", "H:1 Cl:1"), R("AlCl₃", "Al:1 Cl:3"), R("H₂", "H:2") }, Right = new[] { 2, 6, 2, 3 } },
            new Equation { Name = "Zinc in acid", S = new[] { L("Zn", "Zn:1"), L("HCl", "H:1 Cl:1"), R("ZnCl₂", "Zn:1 Cl:2"), R("H₂", "H:2") }, Right = new[] { 1, 2, 1, 1 } },
            new Equation { Name = "Limestone decomposes", S = new[] { L("CaCO₃", "Ca:1 C:1 O:3"), R("CaO", "Ca:1 O:1"), R("CO₂", "C:1 O:2") }, Right = new[] { 1, 1, 1 } }
        };

        Plane plane; Name line, verdict, masses; readonly List<Name> heads = new List<Name>(); readonly List<Name> cells = new List<Name>(); LabChoice which; readonly LabSlider[] coef = new LabSlider[4];
        public bool Balanced { get; private set; }

        public override string Id => "equation-balancer";
        public override string Title => "Balance the equation, then weigh both sides";
        public override string Topic => "Representing chemical change";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Balance chemical equations by counting the atoms of each element on both sides, and show with molar masses that the total mass doesn't change.";
        public override string[] Method => new[]
        {
            "Choose an equation. Change the number in front of each formula. Never change a formula itself.",
            "Read the table: the atoms of each element on the left and on the right.",
            "Press Check. When it balances, read the total molar mass of each side, and record it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The numbers in front of the formulae"), ("Dependent", "The atoms and the mass on each side"), ("Controlled", "The formulae of the substances") };
        public override string[] Safety => new[] { "Burning magnesium gives a very bright light: don't look straight at it.", "Hydrochloric acid burns skin and eyes: wear safety glasses." };
        public override string Model => "An equation counts particles. The numbers in front give the ratio of the particles (and of the moles) that react. The molar masses are rounded as on the data sheet.";
        public override string[] DataSheet => new[] { "Law of conservation of mass: the total mass of the reactants equals the total mass of the products", "Molar masses (g·mol⁻¹): H 1, C 12, N 14, O 16, Na 23, Mg 24, Al 27, Cl 35,5, Ca 40, Fe 56, Zn 65" };

        public Equation Now => Equations[which.Index];
        public int[] Coefficients => Now.S.Select((s, i) => (int)Math.Round(coef[i].Value)).ToArray();
        public static Dictionary<string, int> Count(Equation e, int[] k, bool left) { var d = new Dictionary<string, int>(); for (int i = 0; i < e.S.Length; i++) if (e.S[i].Left == left) foreach (var a in e.S[i].Atoms) d[a.Key] = (d.TryGetValue(a.Key, out var v) ? v : 0) + k[i] * a.Value; return d; }
        public static double Mass(Equation e, int[] k, bool left) => e.S.Select((s, i) => s.Left == left ? k[i] * s.Atoms.Sum(a => a.Value * Molar[a.Key]) : 0).Sum();
        public static string[] Elements(Equation e) => e.S.SelectMany(s => s.Atoms.Keys).Distinct().ToArray();
        static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);

        protected override void Build()
        {
            Scene.Look(0, 1.9, 0, 8.8, 0, 2);
            plane = new Plane(Scene, 0, 10, 0, 7, 0.55, 0.55, new V3(-2.75, 0.05, 0)) { Grid = false, Numbers = false, Axes = false, BoardAlpha = 0.97 };
            line = plane.Name("", 5, 6.1); line.Middle = true; line.Pixels = 24;
            var h1 = plane.Name("Element", 2.4, 4.9, 45, "475569"); var h2 = plane.Name("Left", 5, 4.9, 45, "475569"); var h3 = plane.Name("Right", 7.4, 4.9, 45, "475569");
            foreach (var h in new[] { h1, h2, h3 }) { h.Middle = true; h.Pixels = 15; heads.Add(h); }
            plane.Line("94A3B8", (1.2, 4.5), (8.6, 4.5)).Pixels = 1.5;
            for (int r = 0; r < 5; r++) for (int c = 0; c < 3; c++) { var n = plane.Name("", 2.4 + 2.5 * c - (c == 0 ? 0 : 0.1), 4 - 0.62 * r); n.Middle = true; n.Pixels = 17; cells.Add(n); }
            verdict = plane.Name("", 5, 0.75, 45, "047857"); verdict.Middle = true; verdict.Pixels = 16;
            masses = plane.Name("", 5, 0.15, 45, "0F172A"); masses.Middle = true; masses.Pixels = 14;
            which = Choice("equation", "Equation", Equations.Select(e => e.Name).ToArray(), Fresh);
            for (int i = 0; i < 4; i++) { int j = i; coef[i] = Slider("k" + i, "Number in front", 1, 8, 1, 1, "", () => { Balanced = false; }); coef[i].Visible = () => j < Now.S.Length; }
            Button("check", "Check", Check, true);
            Read("Atoms left", () => Count(Now, Coefficients, true).Values.Sum().ToString()); Read("Atoms right", () => Count(Now, Coefficients, false).Values.Sum().ToString());
            Table.Columns = new[] { new Column("Equation"), new Column("Mass left", "g", 1), new Column("Mass right", "g", 1) }; Table.Needed = 3; Table.MaxRows = 12;
            Fresh(); Ask();
        }

        void Fresh()
        {
            Balanced = false; for (int i = 0; i < 4; i++) { coef[i].Value = 1; if (i < Now.S.Length) coef[i].Label = "Number in front of " + Now.S[i].Formula; }
            Message = $"{Now.Name}. Change the numbers in front until every element has as many atoms on the left as on the right.";
        }

        void Check()
        {
            var k = Coefficients; var left = Count(Now, k, true); var right = Count(Now, k, false);
            var off = Elements(Now).Where(el => left.GetValueOrDefault(el) != right.GetValueOrDefault(el)).ToArray();
            if (off.Length > 0) { Balanced = false; var el = off[0]; Message = $"{el} doesn't balance: {left.GetValueOrDefault(el)} on the left and {right.GetValueOrDefault(el)} on the right."; return; }
            int g = k.Aggregate(Gcd);
            if (g > 1) { Balanced = false; Message = $"It balances, but every number can be divided by {g}. Use the smallest whole numbers."; return; }
            Balanced = true;
            Message = $"Balanced. Mass on the left: {Num(Mass(Now, k, true), 1)} g; on the right: {Num(Mass(Now, k, false), 1)} g. Record it.";
        }

        public static string Written(Equation e, int[] k)
        {
            string Side(bool left) => string.Join(" + ", e.S.Select((s, i) => (s, i)).Where(x => x.s.Left == left).Select(x => (k[x.i] == 1 ? "" : k[x.i].ToString()) + x.s.Formula));
            return Side(true) + " → " + Side(false);
        }

        protected override void Tick(double dt)
        {
            // The names keep their size on the screen while the board shrinks on a phone, so they shrink with it.
            double unit = plane.UnitX / plane.Pixel; double Px(double most, double part) => Math.Max(8, Math.Min(most, unit * part));
            line.Pixels = Px(24, 0.42); foreach (var c in cells) c.Pixels = Px(17, 0.3); foreach (var h in heads) h.Pixels = Px(15, 0.26); verdict.Pixels = Px(16, 0.27); masses.Pixels = Px(14, 0.25);
            var k = Coefficients; line.Text = Written(Now, k);
            var left = Count(Now, k, true); var right = Count(Now, k, false); var els = Elements(Now);
            for (int r = 0; r < 5; r++)
            {
                bool on = r < els.Length; string el = on ? els[r] : ""; int a = on ? left.GetValueOrDefault(el) : 0, b = on ? right.GetValueOrDefault(el) : 0; string colour = a == b ? "047857" : "B91C1C";
                cells[3 * r].Text = el; cells[3 * r + 1].Text = on ? a.ToString() : ""; cells[3 * r + 2].Text = on ? b.ToString() : "";
                cells[3 * r + 1].Colour = cells[3 * r + 2].Colour = colour;
            }
            verdict.Text = Balanced ? "Balanced: the same atoms, only joined differently" : "";
            masses.Text = Balanced ? $"Σ mass left = {Num(Mass(Now, k, true), 1)} g      Σ mass right = {Num(Mass(Now, k, false), 1)} g" : "";
        }

        protected override Cell[] Measure()
        {
            if (!Balanced) { Message = "Balance the equation and press Check first."; return null; }
            string w = Written(Now, Coefficients);
            if (Table.Rows.Any(r => r[0].Text == w)) { Message = "This equation is recorded already. Choose another."; return null; }
            return new Cell[] { w, Mass(Now, Coefficients, true), Mass(Now, Coefficients, false) };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Balancing: what may change", Marks = 1, Ask = "When you balance an equation, what may you change?",
                Options = new[] { "Only the numbers in front of the formulae", "The small numbers inside the formulae", "Both the formulae and the numbers in front", "The products, to make it fit" },
                Why = "A formula says what the substance is. Changing H₂O to H₂O₂ makes a different substance.",
                Slips = { new Slip { Option = 1, Code = "subscripts", Help = "That changes the substance itself." } }
            });
            Questions.Add(new Question
            {
                Concept = "Counting atoms", Marks = 1, Unit = "atoms", Ask = "How many atoms are there in 3CO₂?",
                Answer = () => 9, Working = () => new[] { "One CO₂ has 1 C and 2 O: 3 atoms", "3CO₂ has 3 × 3 = 9 atoms" },
                Why = "The number in front multiplies every atom in the formula.",
                Slips = { new Slip { Value = () => 3, Code = "one-molecule", Help = "The 3 in front means three molecules." }, new Slip { Value = () => 6, Code = "only-oxygen", Help = "Count the carbon atoms too." } }
            });
            Questions.Add(new Question
            {
                Concept = "The law of conservation of mass", Marks = 2, Ask = "Which statement is the law of conservation of mass?",
                Options = new[] { "In a closed system, the total mass of the reactants equals the total mass of the products", "The number of molecules stays the same in a reaction", "Mass is lost when a gas forms", "The mass of each substance stays the same" },
                Why = "Atoms are rearranged, not created or destroyed, so the total mass stays the same. A gas that escapes from an open container only seems to lose mass.",
                Slips = { new Slip { Option = 1, Code = "molecules", Help = "Molecules can change in number: 2H₂ + O₂ → 2H₂O has 3 molecules on the left and 2 on the right." }, new Slip { Option = 2, Code = "gas", Help = "The gas still has mass: it only leaves an open container." } }
            });
            Questions.Add(new Question
            {
                Concept = "Physical or chemical change", Marks = 2, Ask = "Which of these is a chemical change?",
                Options = new[] { "Magnesium burns in oxygen to form a white powder", "Ice melts", "Sugar dissolves in water", "Water evaporates" },
                Why = "In a chemical change new substances form: the bonds between atoms break and new bonds form. In a physical change the molecules stay the same.",
                Slips = { new Slip { Option = 2, Code = "dissolving", Help = "The sugar molecules only spread out among the water molecules. You get the sugar back when the water evaporates." } }
            });
            Questions.Add(new Question
            {
                Concept = "The decomposition of water", Marks = 2, Ask = "Electricity decomposes water into hydrogen and oxygen. What is the ratio of the volumes of hydrogen to oxygen?",
                Options = new[] { "2 : 1", "1 : 2", "1 : 1", "1 : 8" },
                Why = "2H₂O → 2H₂ + O₂. Equal volumes of gases hold equal numbers of molecules, so twice as much hydrogen forms.",
                Slips = { new Slip { Option = 3, Code = "mass-ratio", Help = "That is the ratio of the masses, not the volumes." }, new Slip { Option = 1, Code = "upside-down", Help = "Read the equation: 2 H₂ for every 1 O₂." } }
            });
        }
    }
}
