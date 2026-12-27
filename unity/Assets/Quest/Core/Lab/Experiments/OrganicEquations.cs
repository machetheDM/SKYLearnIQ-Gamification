using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// The equation builder, for question 4 of Paper 2: organic reactant + inorganic reactant → organic product + inorganic product,
    /// with the condition on the arrow. The learner builds each equation from choices, and every point is marked on its own, so the
    /// learner sees which point a mistake costs: a wrong kind of formula, the minor product, a catalyst written as a reactant, or an
    /// inorganic product left out.
    /// </summary>
    public class OrganicEquations : OrganicExperiment
    {
        public const string None = "None";
        class Eq { public string From, To, Minor, Twin, Inorganic, Others, Condition, Type, Words; public bool ToGiven; }
        public const string DiluteBase = "Dilute NaOH in water, mild heat", StrongBase = "Concentrated NaOH in ethanol, strong heat", HydrateCat = "A little H₃PO₄ or H₂SO₄ as catalyst",
            Dehydrate = "Concentrated H₂SO₄ or H₃PO₄, heat", Metal = "Pt, Ni or Pd as catalyst", Dry = "No water present", LightHeat = "Light or heat";
        static readonly string[] ConditionList = { DiluteBase, StrongBase, HydrateCat, Dehydrate, Metal, Dry, LightHeat };
        static readonly string[] InorganicIn = { "NaOH", "H₂O", "H₂", "HBr", "HCl", "Br₂", "Cl₂", "H₂SO₄", None };
        static readonly string[] InorganicOut = { "NaBr", "NaCl", "NaBr + H₂O", "NaCl + H₂O", "H₂O", "HBr", "HCl", None };
        public static readonly string[] Points = { "Organic reactant", "Inorganic reactant", "Condition", "Organic product", "Inorganic product" };

        static Eq Hydrolysis(string halo, string alcohol, string twin) { string x = halo.Contains("chloro") ? "Cl" : "Br"; return new Eq { From = halo, To = alcohol, Twin = twin, Inorganic = "NaOH", Others = "Na" + x, Condition = DiluteBase, Type = "Substitution (hydrolysis)", Words = $"{Cap(halo)} is heated gently with a dilute solution of sodium hydroxide." }; }
        static Eq Dehydro(string halo, string alkene, string minor, string twin) { string x = halo.Contains("chloro") ? "Cl" : "Br"; return new Eq { From = halo, To = alkene, Minor = minor, Twin = twin, Inorganic = "NaOH", Others = $"Na{x} + H₂O", Condition = StrongBase, Type = "Elimination (dehydrohalogenation)", Words = $"{Cap(halo)} is heated strongly with concentrated sodium hydroxide dissolved in ethanol." }; }
        static Eq Hydration(string alkene, string alcohol, string minor) => new Eq { From = alkene, To = alcohol, Minor = minor, Inorganic = "H₂O", Others = None, Condition = HydrateCat, Type = "Addition (hydration)", Words = $"{Cap(alkene)} reacts with water in the presence of an acid catalyst." };
        static Eq Dehydration(string alcohol, string alkene, string minor) => new Eq { From = alcohol, To = alkene, Minor = minor, Inorganic = None, Others = "H₂O", Condition = Dehydrate, Type = "Elimination (dehydration)", Words = $"{Cap(alcohol)} is heated with concentrated sulphuric acid." };
        static Eq Hydrogenation(string alkene, string alkane) => new Eq { From = alkene, To = alkane, Inorganic = "H₂", Others = None, Condition = Metal, Type = "Addition (hydrogenation)", Words = $"{Cap(alkene)} reacts with hydrogen in the presence of a metal catalyst." };
        static Eq AddHBr(string alkene, string halo, string minor) => new Eq { From = alkene, To = halo, Minor = minor, Inorganic = "HBr", Others = None, Condition = Dry, Type = "Addition (hydrohalogenation)", Words = $"{Cap(alkene)} reacts with hydrogen bromide." };
        static Eq Halogenation(string alkane, string halo) { string x = halo.Contains("chloro") ? "Cl" : "Br"; return new Eq { From = alkane, To = halo, ToGiven = true, Inorganic = x + "₂", Others = "H" + x, Condition = LightHeat, Type = "Substitution (halogenation)", Words = $"{Cap(alkane)} reacts with {(x == "Cl" ? "chlorine" : "bromine")}, and {halo} forms." }; }
        static string Cap(string s) => char.ToUpperInvariant(s[0]) + s.Substring(1);

        // CAPS reactions. Where two products are possible, To is the major product and Minor the other one.
        static readonly Eq[] All =
        {
            Hydrolysis("2-bromobutane", "butan-2-ol", "but-2-ene"), Hydrolysis("1-chlorobutane", "butan-1-ol", "but-1-ene"), Hydrolysis("1-bromopropane", "propan-1-ol", "propene"),
            Hydrolysis("2-chloropentane", "pentan-2-ol", "pent-2-ene"), Hydrolysis("2-bromo-2-methylbutane", "2-methylbutan-2-ol", "2-methylbut-2-ene"), Hydrolysis("1-bromopentane", "pentan-1-ol", "pent-1-ene"),
            Dehydro("2-bromobutane", "but-2-ene", "but-1-ene", "butan-2-ol"), Dehydro("2-chlorobutane", "but-2-ene", "but-1-ene", "butan-2-ol"), Dehydro("2-bromopentane", "pent-2-ene", "pent-1-ene", "pentan-2-ol"),
            Dehydro("1-bromobutane", "but-1-ene", null, "butan-1-ol"), Dehydro("2-bromo-2-methylbutane", "2-methylbut-2-ene", "2-methylbut-1-ene", "2-methylbutan-2-ol"), Dehydro("1-chloropropane", "propene", null, "propan-1-ol"),
            Hydration("propene", "propan-2-ol", "propan-1-ol"), Hydration("but-1-ene", "butan-2-ol", "butan-1-ol"), Hydration("pent-1-ene", "pentan-2-ol", "pentan-1-ol"), Hydration("ethene", "ethanol", null), Hydration("but-2-ene", "butan-2-ol", null),
            Dehydration("butan-2-ol", "but-2-ene", "but-1-ene"), Dehydration("pentan-2-ol", "pent-2-ene", "pent-1-ene"), Dehydration("propan-2-ol", "propene", null), Dehydration("ethanol", "ethene", null), Dehydration("2-methylbutan-2-ol", "2-methylbut-2-ene", "2-methylbut-1-ene"),
            Hydrogenation("ethene", "ethane"), Hydrogenation("propene", "propane"), Hydrogenation("but-1-ene", "butane"), Hydrogenation("pent-2-ene", "pentane"), Hydrogenation("2-methylbut-2-ene", "2-methylbutane"),
            AddHBr("but-1-ene", "2-bromobutane", "1-bromobutane"), AddHBr("pent-1-ene", "2-bromopentane", "1-bromopentane"), AddHBr("2-methylbut-1-ene", "2-bromo-2-methylbutane", "1-bromo-2-methylbutane"), AddHBr("but-2-ene", "2-bromobutane", null),
            Halogenation("propane", "1-chloropropane"), Halogenation("butane", "2-bromobutane"), Halogenation("pentane", "1-chloropentane")
        };

        readonly List<Eq> rounds = new List<Eq>(); Eq now; int at, tries, first; bool done, marked; double clock;
        readonly bool[] right = new bool[5];
        OrganicModel before, after; Sign[] parts; Sign condition, title, score; Shape arrowLine;
        LabChoice reactant, inorganic, cond, product, others;

        public override string Id => "organic-equations";
        public override string Title => "The equation builder: organic equations point by point";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Build the balanced equation of an organic reaction, with condensed structural formulae and the condition on the arrow, and see which point each mistake costs.";
        public override string[] Method => new[]
        {
            "Read the reaction. Which move is it: add, take out or swap?",
            "Choose the organic reactant as a condensed structural formula, and the inorganic reactant. A catalyst is not a reactant.",
            "Choose the condition that goes on the arrow.",
            "Choose the major organic product, and the inorganic product. Ask: where did the other atoms go?",
            "Check. Every point is marked on its own. Fix what is wrong, then record the equation."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The reactants and the condition"), ("Dependent", "The products"), ("Controlled", "The atoms: every atom on the left is also on the right") };
        public override string[] Safety => new[] { "Concentrated sodium hydroxide and concentrated sulphuric acid burn skin and eyes. Wear goggles.", "Alkenes, alkanes and ethanol burn easily. Heat in a water bath." };
        public override string Model => "The models show the organic reactant and the organic product. The equation is balanced when every atom on the left is also on the right.";
        public override string[] DataSheet => new[] { "Hydrolysis: dilute NaOH, mild heat. Dehydrohalogenation: concentrated NaOH in ethanol, strong heat", "Hydration: H₂O with an acid catalyst. Dehydration: concentrated H₂SO₄ or H₃PO₄, heat", "Hydrogenation: H₂ with Pt, Ni or Pd. Halogenation of an alkane: light or heat" };

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 3.65, 0, 16.5, 0, 4);
            OrganicArt.Card(Scene, 0, 1.75, 0, 10.6, 4.1);
            before = new OrganicModel(Scene, 0.6); after = new OrganicModel(Scene, 0.6);
            parts = Enumerable.Range(0, 7).Select(_ => Scene.Label("", 0, 1.6, -0.4, 0.26, "0F172A")).ToArray();
            condition = Scene.Label("", 0, 2.45, -0.4, 0.17, "1D4ED8"); title = Scene.Label("", 0, 3.3, -0.4, 0.22, "0F172A"); score = Scene.Label("", 0, 0.45, -0.4, 0.16, "0F172A");
            arrowLine = Scene.Shape("475569", 1, true);
            reactant = Choice("reactant", "Organic reactant", new[] { "" }); inorganic = Choice("inorganic", "Inorganic reactant", InorganicIn);
            cond = Choice("condition", "Condition on the arrow", ConditionList); product = Choice("product", "Organic product", new[] { "" }); others = Choice("others", "Inorganic product", InorganicOut);
            foreach (var c in new[] { reactant, inorganic, cond, product, others }) { c.Visible = () => !done; c.Changed = () => marked = false; }
            Button("check", "Check the equation", Check, true).Visible = () => !done;
            Button("next", "Next reaction", Next, true).Visible = () => done;
            Table.Columns = new[] { new Column("Reaction"), new Column("Type"), new Column("Points first time") }; Table.Needed = 3; Table.MaxRows = 30;
            // Shuffle, but keep the reactions with a twin or a major product near the front: they cost the most marks.
            rounds.AddRange(All.OrderBy(e => (e.Minor == null && e.Twin == null ? 1 : 0) + Random.NextDouble()));
            Open(0); Ask();
        }

        void Open(int i)
        {
            at = i; now = rounds[i]; done = marked = false; tries = 0; first = -1; Array.Clear(right, 0, 5);
            reactant.Options = Shuffle(FormulaOptions(now.From, new[] { Isomer(now.From) })); product.Options = Shuffle(FormulaOptions(now.To, new[] { now.Minor, now.Twin, now.Minor == null ? Isomer(now.To) : null }));
            foreach (var c in new[] { reactant, inorganic, cond, product, others }) c.Index = -1;
            Message = $"Reaction {i + 1}. {now.Words} Write a balanced equation using condensed structural formulae, with the condition on the arrow.";
        }

        void Next() => Open((at + 1) % rounds.Count);

        string[] Shuffle(IEnumerable<string> s) => s.OrderBy(_ => Random.Next()).ToArray();

        /// <summary>The right condensed formula, the molecular formula of the same compound, and the condensed formulae of other compounds.</summary>
        static IEnumerable<string> FormulaOptions(string name, IEnumerable<string> others)
        {
            var list = new List<string> { OrganicNames.Condensed(name), OrganicNames.Get(name).Formula };
            foreach (var o in others.Where(o => o != null && o != name)) { var f = OrganicNames.Condensed(o); if (!list.Contains(f) && list.Count < 4) list.Add(f); }
            return list;
        }

        /// <summary>Another compound with the same molecular formula, if the lab knows one.</summary>
        static string Isomer(string name)
        {
            string f = OrganicNames.Get(name).Formula; var s = OrganicPassports.SeriesOf(name);
            return OrganicNames.All.Where(n => n != name && OrganicNames.Get(n).Formula == f && OrganicPassports.SeriesOf(n) == s).OrderBy(n => n).FirstOrDefault();
        }

        void Check()
        {
            var c = new[] { reactant, inorganic, cond, product, others };
            if (c.Any(x => x.Index < 0)) { Message = "Fill in all five parts of the equation first."; return; }
            tries++; marked = true;
            right[0] = reactant.Picked == OrganicNames.Condensed(now.From); right[1] = inorganic.Picked == now.Inorganic; right[2] = cond.Picked == now.Condition;
            right[3] = product.Picked == OrganicNames.Condensed(now.To); right[4] = others.Picked == now.Others;
            int got = right.Count(r => r); if (first < 0) first = got;
            if (got == 5) { done = true; Message = $"5 out of 5. {Balance()} This is {now.Type.ToLowerInvariant()}. Record it, then go on."; return; }
            int k = Array.IndexOf(right, false);
            Message = $"{got} out of 5. {Points[k]} is wrong. {Cap(Help(k))}";
        }

        /// <summary>Why point k is wrong, and where to look.</summary>
        string Help(int k)
        {
            string formula(string name) => OrganicNames.Get(name).Formula;
            switch (k)
            {
                case 0:
                    if (reactant.Picked == formula(now.From)) return "that is a molecular formula. It shows no structure, and the question asks for condensed structural formulae.";
                    return $"write the structural formula of {now.From} first, and check where the functional group is.";
                case 1:
                    if (inorganic.Picked == "H₂SO₄") return "concentrated sulphuric acid is the catalyst. It is not used up, so it goes on the arrow, not in the equation.";
                    if (now.Inorganic == None) return "only the alcohol reacts. The acid on the arrow is a catalyst, and a small molecule leaves the alcohol.";
                    if (now.Inorganic == "NaOH") return "the base is a reactant here: it gives the OH, or takes the H.";
                    return $"which piece joins the {(now.Type.StartsWith("Addition") ? "alkene" : "molecule")}? Read the reaction again.";
                case 2:
                    if (now.Condition == DiluteBase && cond.Picked == StrongBase || now.Condition == StrongBase && cond.Picked == DiluteBase) return "the base twins: dilute, in water and mild heat gives an alcohol. Concentrated, in ethanol and strong heat gives an alkene. Write dilute or concentrated: the word costs a mark.";
                    return $"which condition belongs to {now.Type.ToLowerInvariant()}?";
                case 3:
                    if (product.Picked == formula(now.To)) return "that is a molecular formula. It shows no structure, and the question asks for condensed structural formulae.";
                    if (now.Minor != null && product.Picked == OrganicNames.Condensed(now.Minor))
                        return now.Type.StartsWith("Addition") ? "that is the minor product. The H atom joins the C atom of the double bond that already has more H atoms." : "that is the minor product. The double bond forms towards the C atom that has fewer H atoms, so the H leaves from there.";
                    if (now.Twin != null && product.Picked == OrganicNames.Condensed(now.Twin)) return now.Condition == DiluteBase ? "that is what a concentrated base, with strong heat, gives. A dilute base swaps the halogen atom for –OH." : "that is what a dilute base gives. A concentrated base in ethanol takes H and the halogen atom away, and a double bond forms.";
                    return "count the C atoms, and check where the functional group ends up.";
                default:
                    if (now.Others == None) return "in an addition, everything joins one molecule. Nothing is left over.";
                    if (now.Others.Contains("+") && !others.Picked.Contains("+")) return "H and the halogen atom both leave. The H joins OH from the base to make water, and the halogen joins Na.";
                    if (!now.Others.Contains("+") && others.Picked.Contains("H₂O") && now.Others.StartsWith("Na")) return "this is a swap: OH and the halogen change places. No water forms.";
                    if (others.Picked == None) return "where did the atoms go that left the organic molecule? Write that inorganic product too.";
                    return "count every atom on the left and on the right. Where did the atoms go that left the organic molecule?";
            }
        }

        string Balance() => "Every atom on the left is on the right, so it is balanced.";

        protected override Cell[] Measure()
        {
            if (!done) { Message = "Build the whole equation first, and check it."; return null; }
            string name = $"{now.From} → {now.To}"; if (Table.Rows.Any(r => r[0].Text == name)) { Message = "This equation is recorded already. Go on to the next reaction."; return null; }
            Message = "Recorded. Go on to the next reaction.";
            return new Cell[] { name, now.Type, $"{first} out of 5" };
        }

        protected override void Tick(double dt)
        {
            clock += dt; var turn = new V3(-12, 26 * Math.Sin(clock * 0.55), 0);
            Put(before, OrganicNames.Get(now.From), new V3(-2.8, 5.4, 0), turn); Put(after, OrganicNames.Get(now.To), new V3(2.8, 5.4, 0), turn);
            after.Visible = done || now.ToGiven;
            title.Text = now.ToGiven ? $"{now.From} → {now.To}" : $"{now.From} → ?";
            string Slot(LabChoice c) => c.Index < 0 ? "?" : c.Picked;
            var texts = new[] { Slot(reactant), Slot(inorganic) == None ? "" : Slot(inorganic), "", Slot(product), Slot(others) == None ? "" : Slot(others) };
            // Left side, the arrow, the right side, all on one line and centred.
            var pieces = new List<(Sign s, string text, int point)>(); int p = 0;
            void Piece(string text, int point) { var s = parts[p++]; s.Text = text; pieces.Add((s, text, point)); }
            Piece(texts[0], 0); if (texts[1] != "") { Piece("+", -1); Piece(texts[1], 1); }
            int arrowAt = pieces.Count; Piece(texts[3], 3); if (texts[4] != "") { Piece("+", -1); Piece(texts[4], 4); }
            for (int i = p; i < parts.Length; i++) parts[i].Visible = false;
            double gap = 0.18, arrow = 2.2, size = 0.26, total = pieces.Sum(x => x.s.Wide) + gap * (pieces.Count - 1) + arrow + 2 * gap;
            if (total > 10) { size = 0.26 * 10 / total; foreach (var x in pieces) x.s.Size = size; total = pieces.Sum(x => x.s.Wide) + gap * (pieces.Count - 1) + (arrow + 2 * gap); }
            else foreach (var x in pieces) x.s.Size = size;
            double at = -total / 2, ax = 0;
            for (int i = 0; i < pieces.Count; i++)
            {
                if (i == arrowAt) { ax = at + arrow / 2; at += arrow + gap; }
                var (s, _, point) = pieces[i]; s.Visible = true; s.At = new V3(at + s.Wide / 2, 1.6, -0.4); at += s.Wide + gap;
                s.Colour = !marked || point < 0 ? "0F172A" : right[point] ? "15803D" : "B91C1C";
            }
            arrowLine.Tubes(new IList<V3>[] { new[] { new V3(ax - arrow / 2 + 0.1, 1.6, -0.4), new V3(ax + arrow / 2 - 0.1, 1.6, -0.4) }, new[] { new V3(ax + arrow / 2 - 0.38, 1.76, -0.4), new V3(ax + arrow / 2 - 0.1, 1.6, -0.4), new V3(ax + arrow / 2 - 0.38, 1.44, -0.4) } }, 0.02, 6);
            condition.Text = cond.Index < 0 ? "?" : Wrap(cond.Picked); condition.At = new V3(ax, 2.2, -0.4); condition.Colour = !marked ? "1D4ED8" : right[2] ? "15803D" : "B91C1C";
            score.Text = marked ? string.Join("   ", Points.Select((n, i) => (right[i] ? "✓ " : "✗ ") + n)) : "Each part of the equation earns its own point.";
        }

        static string Wrap(string s) { if (s.Length <= 20) return s; int cut = s.LastIndexOf(' ', s.Length / 2 + 4); return cut < 0 ? s : s.Substring(0, cut) + "\n" + s.Substring(cut + 1); }

        static void Put(OrganicModel m, OrganicStructure s, V3 at, V3 turn)
        {
            m.Show(s, null, s.Group); double size = Math.Min(4.3 / (s.Long + 0.9), 2.4 / (s.Tall + 0.4)) / m.Scale; m.Put(at, turn, Math.Min(1, size));
        }

        void Ask()
        {
            Ask("The missing inorganic product", 2, "2-chlorobutane is heated strongly with concentrated KOH in ethanol. Which list gives ALL the products?", "Take out: H and Cl leave. The Cl joins K, and the H joins OH from the base to make water. The major organic product is but-2-ene.",
                "But-2-ene, KCl and H₂O", ("But-2-ene and KCl", "water-left-out", "H and Cl both leave the haloalkane. Where does the H atom go?"), ("Butan-2-ol and KCl", "hydrolysis-product", "That is what a dilute base, with mild heat, gives."), ("But-1-ene, KCl and H₂O", "minor-product", "The double bond forms towards the C atom that has fewer H atoms."));
            Ask("A catalyst in the equation", 2, "A learner writes: CH₃CH(OH)CH₃ + H₂SO₄ → CH₂=CHCH₃ + H₂O. What is wrong?", "Concentrated sulphuric acid is the catalyst of the dehydration. It is not used up, so it is written on the arrow and not as a reactant.",
                "H₂SO₄ is a catalyst, so it belongs on the arrow", ("The product should be propane", "alkane-for-alkene", "Water leaves, so a double bond forms: an alkene."), ("Water is not a product", "no-water", "The –OH and an H atom leave together as water."), ("Nothing: the equation is right", "catalyst-as-reactant", "Look at what is used up in the reaction."));
            Ask("The right kind of formula", 2, "The question asks for CONDENSED structural formulae. Which formula is right for butan-2-ol?", "A condensed structural formula shows the atoms on each C atom in order, without drawing the bonds. C₄H₁₀O is a molecular formula.",
                "CH₃CH(OH)CH₂CH₃", ("C₄H₁₀O", "molecular-formula", "That is a molecular formula. It fits butan-1-ol too."), ("CH₃CH₂CH₂CH₂OH", "isomer", "That is butan-1-ol: the –OH is on C1."), ("C₄H₉OH", "half-condensed", "This shows the –OH group, but not where it is on the chain."));
            Ask("Hydrolysis", 2, "Bromoethane is heated gently with dilute aqueous NaOH. Which is the balanced equation?", "Swap: the –OH from the base and the Br atom change places. An alcohol and NaBr form, and no water.",
                "CH₃CH₂Br + NaOH → CH₃CH₂OH + NaBr", ("CH₃CH₂Br + NaOH → CH₂=CH₂ + NaBr + H₂O", "elimination-for-hydrolysis", "That needs a concentrated base in ethanol, with strong heat."), ("CH₃CH₂Br + H₂O → CH₃CH₂OH", "unbalanced", "Count the atoms: where did the Br go?"), ("CH₃CH₂Br + NaOH → CH₃CH₂OH + NaBr + H₂O", "extra-water", "Count the H and O atoms on each side."));
        }

        // ---- for the tests
        public (string from, string to, string inorganic, string condition, string others, string minor, string twin) Now => (now.From, now.To, now.Inorganic, now.Condition, now.Others, now.Minor, now.Twin);
        public static IEnumerable<(string from, string to, string inorganic, string others, string type, string minor)> AllEquations => All.Select(e => (e.From, e.To, e.Inorganic, e.Others, e.Type, e.Minor));
        public bool[] Right => right;
        public int Rounds => rounds.Count;
    }
}
