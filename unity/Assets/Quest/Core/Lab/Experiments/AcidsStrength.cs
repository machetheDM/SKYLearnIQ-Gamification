using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Strong or weak, concentrated or dilute: 12 of the 17 papers from June 2018 to November 2026 ask one of these
    /// (docs/exam-scenarios/acids-subquestions.md). Three parts: sort the acids and bases that the guidelines list into four
    /// columns; place solutions on a 2 × 2 board of strength against concentration; and close the switch on three cells of
    /// the same concentration to see that the lamp shows the number of ions. A table of K<sub>a</sub> values backs the questions.
    /// </summary>
    public class AcidsStrength : AcidsExperiment
    {
        public const int StrongAcid = 0, WeakAcid = 1, StrongBase = 2, WeakBase = 3;
        public static readonly string[] Columns = { "Strong acid", "Weak acid", "Strong base", "Weak base" };
        public static readonly (string formula, string name, int column, string why)[] Substances =
        {
            ("HCl", "hydrochloric acid", StrongAcid, "HCl ionises completely in water."),
            ("HNO₃", "nitric acid", StrongAcid, "HNO₃ ionises completely in water."),
            ("H₂SO₄", "sulphuric acid", StrongAcid, "H₂SO₄ ionises completely in water: a strong, diprotic acid."),
            ("CH₃COOH", "ethanoic acid", WeakAcid, "CH₃COOH ionises incompletely: most molecules stay whole."),
            ("(COOH)₂", "oxalic acid", WeakAcid, "Oxalic acid ionises incompletely: a weak, diprotic acid."),
            ("H₂CO₃", "carbonic acid", WeakAcid, "H₂CO₃ ionises incompletely."),
            ("NaOH", "sodium hydroxide", StrongBase, "NaOH dissociates completely into Na⁺ and OH⁻ ions."),
            ("KOH", "potassium hydroxide", StrongBase, "KOH dissociates completely into K⁺ and OH⁻ ions."),
            ("Ba(OH)₂", "barium hydroxide", StrongBase, "Ba(OH)₂ dissociates completely, giving two OH⁻ for each Ba²⁺."),
            ("NH₃", "ammonia", WeakBase, "NH₃ ionises incompletely in water: few NH₄⁺ and OH⁻ ions form."),
            ("Na₂CO₃", "sodium carbonate", WeakBase, "In water the CO₃²⁻ ions take protons from only a few water molecules."),
            ("NaHCO₃", "sodium hydrogen carbonate", WeakBase, "In water the HCO₃⁻ ions take protons from only a few water molecules.")
        };
        public static readonly (string label, bool strong, bool concentrated)[] Solutions =
        {
            ("6 mol·dm⁻³ HNO₃", true, true), ("0,01 mol·dm⁻³ HCl", true, false), ("2 mol·dm⁻³ CH₃COOH", false, true), ("0,05 mol·dm⁻³ (COOH)₂", false, false),
            ("5 mol·dm⁻³ H₂SO₄", true, true), ("0,001 mol·dm⁻³ HNO₃", true, false), ("4 mol·dm⁻³ CH₃COOH", false, true), ("0,02 mol·dm⁻³ H₂CO₃", false, false)
        };
        /// <summary>K<sub>a</sub> at 25 °C, rounded: the first ionisation of a diprotic acid.</summary>
        public static readonly (string formula, string name, double ka)[] Kas =
        {
            ("(COOH)₂", "oxalic acid", 5.6e-2), ("HF", "hydrofluoric acid", 6.8e-4), ("HCOOH", "methanoic acid", 1.8e-4), ("CH₃COOH", "ethanoic acid", 1.8e-5), ("H₂CO₃", "carbonic acid", 4.3e-7)
        };
        public static readonly (string formula, double ions, string note)[] Cells =
        {
            ("HCl", 0.2, "H₃O⁺ and Cl⁻: 2 ions for each HCl"), ("H₂SO₄", 0.3, "2H₃O⁺ and SO₄²⁻: 3 ions for each H₂SO₄"), ("CH₃COOH", 0.0027, "few ions: most molecules stay whole")
        };

        LabChoice part, item, put, solution, strength, conc; bool switched;
        readonly List<int>[] placed = Enumerable.Range(0, 4).Select(_ => new List<int>()).ToArray();
        readonly List<int> grid = new List<int>();
        int right, tries;
        Prop bottle; Sign bottleName; readonly Sign[] heads = new Sign[4], lists = new Sign[4]; Shape[] cols = new Shape[4];
        readonly Prop[] lamps = new Prop[3], beakers = new Prop[3]; readonly Sign[] cellNames = new Sign[3], barNames = new Sign[3]; readonly Shape[] halos = new Shape[3], bars = new Shape[3]; Sign kaTable, barHead;

        public int Right => right;
        public int Tries => tries;
        public bool Switched => switched;
        public double Glow(int i) => switched ? Math.Min(1, Cells[i].ions / 0.3) : 0;

        public override string Id => "acids-strength";
        public override string Title => "The strength board: strong, weak, concentrated, dilute";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Sort acids and bases into strong and weak, tell strength apart from concentration, and see why a cell with more ions lights a lamp more brightly.";
        public override string[] Method => new[]
        {
            "Part 1: choose a substance and the column it belongs in, then put it on the board.",
            "Part 2: place each solution on the board of strength against concentration.",
            "Part 3: close the switch on three solutions of the same concentration, and compare the lamps with the ions in each."
        };
        public override string[] Safety => new[] { "Use a low-voltage supply for the cells, and wear goggles with acids." };
        public override string Model => "Concentrated and dilute are compared here with clear cases: 2 mol·dm⁻³ or more, and 0,1 mol·dm⁻³ or less. The lamp shows the total concentration of ions; in a real cell it also depends on which ions they are. H₂SO₄ is taken as completely ionised, as in your exams. The K<sub>a</sub> values are rounded.";
        public override string[] DataSheet => Kas.Select(k => $"K<sub>a</sub>({k.formula}) = {ElectrochemText.Sci(k.ka, 1)}").ToArray();

        protected override void Build()
        {
            Scene.Look(0, 2.5, 0, 11.2, 0, 5);
            bottle = Scene.Add("Bottle", 0, 0, -0.4); bottleName = Scene.Display(bottle, "Label", 0.11, "0F172A");
            for (int c = 0; c < 4; c++)
            {
                double x = (c - 1.5) * 1.45;
                cols[c] = Scene.Shape(c < 2 ? "FEE2E2" : "DBEAFE", 1, true).Panel(1.3, 2.3); cols[c].At = new V3(x, 3.25, 0.95);
                heads[c] = Scene.Label("", x, 4.2, 0.9, 0.15, c < 2 ? "B91C1C" : "1D4ED8"); heads[c].Pixels = 12;
                lists[c] = Scene.Label("", x, 3.15, 0.9, 0.15, "0F172A"); lists[c].Pixels = 12;
            }
            kaTable = Scene.Label("Ka at 25 °C\n" + string.Join("\n", Kas.Select(k => $"{k.formula}: {ElectrochemText.Sci(k.ka, 1)}")), 3.6, 2.6, 0.9, 0.11, "334155"); kaTable.Pixels = 10;
            for (int i = 0; i < 3; i++)
            {
                double x = (i - 1) * 1.9;
                beakers[i] = Scene.Add("Beaker", x - 0.3, 0, 0); beakers[i].Liquid.Volume = 70; beakers[i].Liquid.Colour = "E5EEF6"; beakers[i].Liquid.Alpha = 0.5;
                lamps[i] = Scene.Add("Lamp", x + 0.45, 0, -0.2); lamps[i].Tap = "switch";
                cellNames[i] = Scene.Label($"0,1 mol·dm⁻³\n{Cells[i].formula}", x - 0.3, 1.25, 0, 0.13);
                halos[i] = Scene.Shape("FFE9A8", 0, true).Ball(0.3); halos[i].At = new V3(x + 0.45, 0.78, -0.2);
                double y = 3.75 - 0.55 * i;
                bars[i] = Scene.Shape(i == 2 ? "94A3B8" : "F59E0B", 1, true).Panel(1, 0.3); barNames[i] = Scene.Label("", -1.2, y, 0.9, 0.13, "0F172A"); barNames[i].Pixels = 11;
                double w = Math.Max(0.03, 3.0 * Cells[i].ions / 0.3); bars[i].Scale = new V3(w, 1, 1); bars[i].At = new V3(-0.3 + w / 2, y, 0.92);
                barNames[i].Text = $"{Cells[i].formula}: {Num(Cells[i].ions, 4)} mol·dm⁻³ ions\n{Cells[i].note}";
            }
            barHead = Scene.Label("Ions in each cell", 0.6, 4.25, 0.9, 0.16, "0F172A"); barHead.Pixels = 12;

            part = Choice("part", "Part", new[] { "1 Sort the list", "2 Strength or concentration", "3 Lamps and ions" }, Fresh);
            item = Choice("item", "Substance", Substances.Select(s => s.formula).ToArray(), () => Label()); item.Visible = () => part.Index == 0;
            put = Choice("put", "It is a", Columns); put.Visible = () => part.Index == 0;
            solution = Choice("solution", "Solution", Solutions.Select(s => s.label).ToArray(), () => Label()); solution.Visible = () => part.Index == 1;
            strength = Choice("strength", "Strength", new[] { "Strong", "Weak" }); strength.Visible = () => part.Index == 1;
            conc = Choice("conc", "Concentration", new[] { "Concentrated", "Dilute" }); conc.Visible = () => part.Index == 1;
            var place = Button("place", "Put it on the board", Place, true); place.Visible = () => part.Index < 2;
            var sw = Button("switch", "Close the switch", () => { switched = !switched; for (int i = 0; i < 3; i++) bars[i].Visible = barNames[i].Visible = switched; barHead.Visible = switched; Message = switched ? "The H₂SO₄ lamp is brightest and the CH₃COOH lamp is very dim. Count the ions that each acid gives." : "The switch is open."; }, true);
            sw.Visible = () => part.Index == 2; sw.Text = () => switched ? "Open the switch" : "Close the switch";
            Read("Right first time", () => $"{right} of {tries}");
            Fresh();
            Ask();
        }

        void Fresh()
        {
            int p = part.Index; switched = false;
            bool board = p < 2; bottle.Visible = bottleName.Visible = board;
            for (int c = 0; c < 4; c++) { cols[c].Visible = heads[c].Visible = lists[c].Visible = board; }
            for (int i = 0; i < 3; i++) lamps[i].Visible = beakers[i].Visible = cellNames[i].Visible = halos[i].Visible = p == 2;
            for (int i = 0; i < 3; i++) bars[i].Visible = barNames[i].Visible = false; barHead.Visible = false;
            kaTable.Visible = p == 0;
            string[] names = p == 0 ? Columns : new[] { "Strong and\nconcentrated", "Strong and\ndilute", "Weak and\nconcentrated", "Weak and\ndilute" };
            for (int c = 0; c < 4; c++) heads[c].Text = names[c];
            for (int c = 0; c < 4; c++) cols[c].Colour = p == 0 ? (c < 2 ? "FEE2E2" : "DBEAFE") : (c < 2 ? "FEE2E2" : "FEF3C7");
            Label(); Lists();
            Message = p == 0 ? "Choose a substance and where it belongs, then put it on the board."
                : p == 1 ? "Strength is how far an acid ionises. Concentration is how much acid there is in the water. Place each solution."
                : "Three cells hold acids of the same concentration, 0,1 mol·dm⁻³. Predict which lamp will be brightest, then close the switch.";
        }

        void Label()
        {
            if (part.Index == 0) bottleName.Text = Substances[item.Index].formula;
            if (part.Index == 1) bottleName.Text = Solutions[solution.Index].label.Replace(" mol·dm⁻³ ", " mol·dm⁻³\n");
        }

        int Cell(int s) => Solutions[s].strong ? (Solutions[s].concentrated ? 0 : 1) : (Solutions[s].concentrated ? 2 : 3);

        void Place()
        {
            if (part.Index == 0)
            {
                var s = Substances[item.Index]; if (placed.Any(l => l.Contains(item.Index))) { Message = s.formula + " is already on the board. Choose another."; return; }
                tries++;
                if (put.Index == s.column) { right++; placed[s.column].Add(item.Index); Message = $"Yes: {s.formula} is a {Columns[s.column].ToLowerInvariant()}. {s.why}"; NextFree(); }
                else Message = $"Not a {Columns[put.Index].ToLowerInvariant()}. {Hint(s.column, put.Index)} Try again.";
            }
            else
            {
                var s = Solutions[solution.Index]; if (grid.Contains(solution.Index)) { Message = s.label + " is already on the board."; return; }
                tries++; bool strongOk = (strength.Index == 0) == s.strong, concOk = (conc.Index == 0) == s.concentrated;
                if (strongOk && concOk) { right++; grid.Add(solution.Index); Message = $"Yes: {s.label} is {(s.strong ? "strong" : "weak")} and {(s.concentrated ? "concentrated" : "dilute")}."; NextFree(); }
                else Message = !strongOk ? $"Look at the acid, not the number: {s.label.Split(' ').Last()} is a {(s.strong ? "strong" : "weak")} acid. Try again." : $"Look at the number, not the acid: {s.label.Split(' ')[0]} mol·dm⁻³ is {(s.concentrated ? "a lot" : "very little")} of acid in the water. Try again.";
            }
            Lists();
        }

        void NextFree()
        {
            if (part.Index == 0) { int n = Enumerable.Range(0, Substances.Length).Where(i => !placed.Any(l => l.Contains(i))).DefaultIfEmpty(-1).First(); if (n >= 0) item.Index = n; else Message += " All twelve are on the board."; }
            else { int n = Enumerable.Range(0, Solutions.Length).Where(i => !grid.Contains(i)).DefaultIfEmpty(-1).First(); if (n >= 0) solution.Index = n; else Message += " All eight are on the board."; }
            Label();
        }

        static string Hint(int column, int picked) =>
            (column < 2) != (picked < 2) ? (column < 2 ? "It gives H₃O⁺ ions in water, so it is an acid." : "It gives OH⁻ ions in water, or takes protons, so it is a base.")
            : column % 2 == 0 ? "It ionises or dissociates completely." : "It ionises only incompletely.";

        void Lists()
        {
            for (int c = 0; c < 4; c++)
                lists[c].Text = part.Index == 0 ? string.Join("\n", placed[c].Select(i => Substances[i].formula)) : string.Join("\n", grid.Where(i => Cell(i) == c).Select(i => Solutions[i].label.Replace(" mol·dm⁻³ ", "\n")));
        }

        protected override void Tick(double dt)
        {
            StepMoves(dt);
            for (int i = 0; i < 3; i++) { double g = Glow(i); lamps[i]["Filament"].Glow = g * 3; lamps[i]["Filament"].Colour = AcidBase.Blend("8A6A3A", "FFE9A8", Math.Min(1, g * 1.6)); halos[i].Alpha = 0.5 * g; halos[i].Scale = V3.One * (0.5 + 0.8 * g); }
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Ammonia: strong or weak", Marks = 2, Show = () => { part.Index = 0; Fresh(); item.Index = 9; Label(); },
                Ask = "Is ammonia, NH₃, a strong or a weak base? Give a reason.",
                Options = new[] { "Weak: it ionises incompletely in water", "Strong: it dissolves very well in water", "Weak: it is a gas", "Strong: it reacts completely with acids" }, Right = 0,
                Why = "NH₃ + H₂O ⇌ NH₄⁺ + OH⁻ lies far to the left: only a few NH₃ molecules take a proton, so [OH⁻] is low.",
                Slips = { new Slip { Option = 1, Code = "solubility-for-strength", Help = "How well it dissolves is not strength. Strength is how far it ionises once it is in the water." } }
            });

            var pair = Enumerable.Range(0, Kas.Length).OrderBy(_ => Random.Next()).Take(2).OrderBy(i => i).ToArray();
            var (fa, _, ka) = Kas[pair[0]]; var (fb, _, kb) = Kas[pair[1]];
            bool flip = Random.Next(2) == 0; var first = flip ? (fb, kb) : (fa, ka); var second = flip ? (fa, ka) : (fb, kb);
            Questions.Add(new Question
            {
                Concept = "The stronger acid from K<sub>a</sub>", Marks = 2, Show = () => { part.Index = 0; Fresh(); },
                Ask = $"At 25 °C, K<sub>a</sub>({first.Item1}) = {ElectrochemText.Sci(first.Item2, 1)} and K<sub>a</sub>({second.Item1}) = {ElectrochemText.Sci(second.Item2, 1)}. Which is the stronger acid, and why?",
                Options = new[] { $"{fa}, because its K<sub>a</sub> is larger: it ionises to a greater extent", $"{fb}, because its K<sub>a</sub> is smaller: its ions hold together", $"{fb}, because a smaller K<sub>a</sub> means more H₃O⁺" }, Right = 0,
                Why = $"A larger K<sub>a</sub> means that the equilibrium lies further to the right: more H₃O⁺ forms. {ElectrochemText.Sci(ka, 1)} is larger than {ElectrochemText.Sci(kb, 1)}.",
                Slips = { new Slip { Option = 2, Code = "ka-reversed", Help = "K<sub>a</sub> = [H₃O⁺][A⁻] ÷ [HA]. More H₃O⁺ makes K<sub>a</sub> LARGER." } }
            });

            Questions.Add(new Question
            {
                Concept = "The stronger conjugate base", Marks = 2, Show = () => { part.Index = 0; Fresh(); },
                Ask = $"Use the same two acids: K<sub>a</sub>({fa}) = {ElectrochemText.Sci(ka, 1)} and K<sub>a</sub>({fb}) = {ElectrochemText.Sci(kb, 1)}. Whose conjugate base is the stronger base?",
                Options = new[] { $"The conjugate base of {fb}", $"The conjugate base of {fa}", "They are equally strong, because both acids are weak" }, Right = 0,
                Why = $"The weaker the acid, the stronger its conjugate base. {fb} has the smaller K<sub>a</sub>, so its conjugate base takes protons more readily.",
                Slips = { new Slip { Option = 1, Code = "same-strength", Help = "A strong acid gives its proton away easily, so its conjugate base holds protons badly: a weak base." } }
            });

            Questions.Add(new Question
            {
                Concept = "The brightest lamp", Marks = 2, Show = () => { part.Index = 2; Fresh(); },
                Ask = "Three cells hold 0,1 mol·dm⁻³ HCl, 0,1 mol·dm⁻³ H₂SO₄ and 0,1 mol·dm⁻³ CH₃COOH. In which cell does the lamp glow most brightly, and why?",
                Options = new[] { "H₂SO₄: each molecule gives three ions, so there are the most ions", "HCl: it is the strongest acid", "CH₃COOH: it has the most atoms in each molecule", "All the same: the concentrations are the same" }, Right = 0,
                Why = "Both HCl and H₂SO₄ ionise completely, but H₂SO₄ gives 2H₃O⁺ and SO₄²⁻: 0,3 mol·dm⁻³ of ions against 0,2 for HCl. CH₃COOH gives very few ions.",
                Slips = { new Slip { Option = 3, Code = "concentration-for-ions", Help = "The same concentration of acid doesn't mean the same concentration of ions. Count the ions each acid gives." } }
            });

            Questions.Add(new Question
            {
                Concept = "Strong against weak at the same concentration", Marks = 2, Show = () => { part.Index = 2; Fresh(); },
                Ask = "0,1 mol·dm⁻³ HCl and 0,1 mol·dm⁻³ CH₃COOH are compared. Which has the lower pH, and why?",
                Options = new[] { "HCl: it ionises completely, so [H₃O⁺] is higher", "CH₃COOH: it has more hydrogen atoms in each molecule", "Neither: the concentrations are the same" }, Right = 0,
                Why = "HCl ionises completely: [H₃O⁺] = 0,1 mol·dm⁻³ and pH = 1. CH₃COOH ionises incompletely: [H₃O⁺] is much lower and the pH is near 2,9.",
                Slips = { new Slip { Option = 2, Code = "concentration-for-ions", Help = "Equal concentrations of acid, but not of H₃O⁺. Think about how far each ionises." } }
            });

            int s6 = new[] { 1, 5 }[Random.Next(2)];
            Questions.Add(new Question
            {
                Concept = "A dilute strong acid", Marks = 1, Show = () => { part.Index = 1; Fresh(); solution.Index = s6; Label(); },
                Ask = $"Which description fits {Solutions[s6].label}?",
                Options = new[] { "Dilute and strong", "Dilute and weak", "Concentrated and strong" }, Right = 0,
                Why = $"There is very little acid in the water, so it is dilute; {Solutions[s6].label.Split(' ').Last()} ionises completely, so it is strong.",
                Slips = { new Slip { Option = 1, Code = "dilute-for-weak", Help = "Dilute is about how much acid there is. A strong acid stays strong when it is diluted." } }
            });

            Questions.Add(new Question
            {
                Concept = "Choose the weak bases", Marks = 2, Show = () => { part.Index = 0; Fresh(); },
                Ask = "Choose all the weak bases.",
                Options = new[] { "NH₃", "Na₂CO₃", "KOH", "Ba(OH)₂", "CH₃COOH" }, Rights = new[] { 0, 1 },
                Why = "NH₃ and the CO₃²⁻ ions of Na₂CO₃ take protons from water only to a small extent. KOH and Ba(OH)₂ are strong bases; CH₃COOH is a weak acid."
            });
        }
    }
}
