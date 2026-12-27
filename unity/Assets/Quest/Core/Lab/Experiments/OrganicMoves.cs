using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// Organic reactions made simple. Part 1, three moves: Add (addition), Take out (elimination) and Swap (substitution). The
    /// learner reads only whether the molecule was saturated before and after, and the piece that joins or leaves gives the
    /// second term. Part 2, the base twins: one haloalkane with sodium hydroxide, dilute or concentrated, gives two products.
    /// </summary>
    public class OrganicMoves : OrganicExperiment
    {
        class Reaction { public string From, To, Piece, Others, Move, Term; }
        static Reaction R(string from, string to, string piece, string others, string move, string term) => new Reaction { From = from, To = to, Piece = piece, Others = others, Move = move, Term = term };
        public const string Add = "Add: addition", TakeOut = "Take out: elimination", Swap = "Swap: substitution";
        static readonly string[] Moves = { Add, TakeOut, Swap };
        static readonly string[] Changes = { "Unsaturated → saturated", "Saturated → unsaturated", "Saturated → saturated" };
        static readonly string[] Terms = { "Hydrogenation", "Hydration", "Halogenation", "Hydrohalogenation", "Dehydration", "Dehydrohalogenation", "Hydrolysis", "Cracking" };
        // CAPS reactions. The major product is given where there are two.
        static readonly Reaction[] All =
        {
            R("ethene", "ethane", "+ H₂", "", Add, "Hydrogenation"), R("but-1-ene", "butane", "+ H₂", "", Add, "Hydrogenation"),
            R("ethene", "ethanol", "+ H₂O", "", Add, "Hydration"), R("propene", "propan-2-ol", "+ H₂O", "", Add, "Hydration"), R("but-1-ene", "butan-2-ol", "+ H₂O", "", Add, "Hydration"),
            R("ethene", "1,2-dibromoethane", "+ Br₂", "", Add, "Halogenation"), R("propene", "1,2-dibromopropane", "+ Br₂", "", Add, "Halogenation"),
            R("but-1-ene", "2-bromobutane", "+ HBr", "", Add, "Hydrohalogenation"),
            R("butan-2-ol", "but-2-ene", "", "+ H₂O", TakeOut, "Dehydration"), R("ethanol", "ethene", "", "+ H₂O", TakeOut, "Dehydration"),
            R("2-bromobutane", "but-2-ene", "+ NaOH", "+ NaBr + H₂O", TakeOut, "Dehydrohalogenation"), R("2-chlorobutane", "but-2-ene", "+ KOH", "+ KCl + H₂O", TakeOut, "Dehydrohalogenation"),
            R("hexane", "ethene", "", "+ butane", TakeOut, "Cracking"), R("butane", "ethene", "", "+ ethane", TakeOut, "Cracking"),
            R("2-bromobutane", "butan-2-ol", "+ NaOH", "+ NaBr", Swap, "Hydrolysis"), R("1-chlorobutane", "butan-1-ol", "+ NaOH", "+ NaCl", Swap, "Hydrolysis"),
            R("butane", "2-bromobutane", "+ Br₂", "+ HBr", Swap, "Halogenation"), R("propane", "1-chloropropane", "+ Cl₂", "+ HCl", Swap, "Halogenation")
        };
        // Haloalkanes for the twins: the alcohol from a dilute base, and the major alkene from a concentrated one.
        static readonly (string halo, string alcohol, string alkene)[] Twins = { ("2-bromobutane", "butan-2-ol", "but-2-ene"), ("2-chlorobutane", "butan-2-ol", "but-2-ene"), ("2-bromopentane", "pentan-2-ol", "pent-2-ene"), ("2-bromo-2-methylbutane", "2-methylbutan-2-ol", "2-methylbut-2-ene"), ("1-bromobutane", "butan-1-ol", "but-1-ene") };
        public const string Dilute = "Dilute, in water, mild heat", Strong = "Concentrated, in ethanol, strong heat";

        readonly List<Reaction> rounds = new List<Reaction>(); int at, twin; bool done, reacted, twinsRight; double clock, shown;
        OrganicModel before, after, left, right; Sign fromName, toName, arrow, leftName, rightName, leftCard, rightCard, middle;
        LabChoice part, change, move, term, dilute, strong, diluteKind, strongKind;

        public override string Id => "organic-three-moves";
        public override string Title => "Add, take out, swap: organic reactions made simple";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the type of any organic reaction in two steps: was the molecule saturated before and after, and which piece joined or left? Then see why one haloalkane with one base gives two different products.";
        public override string[] Method => new[]
        {
            "Part 1: look at the C–C bonds only. Was the molecule saturated before the reaction? Is it saturated after it?",
            "Unsaturated to saturated is Add. Saturated to unsaturated is Take out. Saturated to saturated is Swap.",
            "The piece that joins or leaves gives the second term: hydrogen, water, a halogen or a hydrogen halide. With de- in front, it leaves.",
            "Check your answer, and record it. Then go on to the next reaction.",
            "Part 2: the same haloalkane reacts with a dilute and with a concentrated strong base. Choose each product and each type of reaction."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The reactant, the piece and the conditions"), ("Dependent", "The product and the type of reaction"), ("Controlled", "The number of C atoms, except in cracking") };
        public override string[] Safety => new[] { "Concentrated sodium hydroxide and concentrated sulphuric acid burn skin and eyes. Wear goggles.", "Ethanol and the alkenes burn easily. Heat them in a water bath, never over a flame." };
        public override string Model => "The models show the main organic molecule before and after the reaction. Where two products are possible, the major product is shown.";
        public override string[] DataSheet => new[] { "Addition: unsaturated → saturated, one product", "Elimination: saturated → unsaturated, two or more products", "Substitution: saturated → saturated, two products" };

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 3.65, 0, 15, 0, 4);
            OrganicArt.Card(Scene, 0, 1.75, 0, 10, 4.1);
            before = new OrganicModel(Scene, 0.6); after = new OrganicModel(Scene, 0.6); left = new OrganicModel(Scene, 0.55); right = new OrganicModel(Scene, 0.55);
            fromName = Label(-2.6, 2.4, 0.3); toName = Label(2.6, 2.4, 0.3); arrow = Label(0, 4.2, 0.34); middle = Label(0, 1.2, 0.24);
            leftName = Label(-2.6, 0.8, 0.26); rightName = Label(2.6, 0.8, 0.26); leftCard = Label(-2.6, 3.4, 0.22); rightCard = Label(2.6, 3.4, 0.22);
            part = Choice("part", "Part", new[] { "1. Three moves", "2. Base twins" }, () => Message = part.Index == 0 ? Invite() : TwinInvite());
            change = Choice("change", "Look at the C–C bonds. Before → after?", Changes); move = Choice("move", "Which move is it?", Moves); term = Choice("term", "And its second term, from the piece?", Terms);
            change.Visible = move.Visible = term.Visible = () => part.Index == 0 && !done;
            var check = Button("check", "Check", Check, true); check.Visible = () => part.Index == 0 && !done;
            Button("next", "Next reaction", Next, true).Visible = () => part.Index == 0 && done;
            var react = Button("react", "Heat both flasks", () => { reacted = true; shown = 0; Message = "Look at the two products. Then choose each product and the type of each reaction."; }, true); react.Visible = () => part.Index == 1 && !reacted;
            dilute = Choice("dilute", "Dilute base: the product is", new[] { "" }); strong = Choice("strong", "Concentrated base: the product is", new[] { "" });
            diluteKind = Choice("diluteKind", "Dilute base: the reaction is", new[] { "Swap: substitution (hydrolysis)", "Take out: elimination (dehydrohalogenation)", "Add: addition (hydration)" });
            strongKind = Choice("strongKind", "Concentrated base: the reaction is", diluteKind.Options);
            dilute.Visible = strong.Visible = diluteKind.Visible = strongKind.Visible = () => part.Index == 1 && reacted && !twinsRight;
            var checkTwins = Button("checkTwins", "Check the twins", CheckTwins, true); checkTwins.Visible = () => part.Index == 1 && reacted && !twinsRight;
            Button("nextTwins", "Another haloalkane", () => { twin = (twin + 1) % Twins.Length; OpenTwins(); }, true).Visible = () => part.Index == 1 && twinsRight;
            Table.Columns = new[] { new Column("Reactant"), new Column("Product"), new Column("Move"), new Column("Type") }; Table.Needed = 3; Table.MaxRows = 30;
            foreach (var r in All.Where(r => r.Move != "").OrderBy(_ => Random.Next())) rounds.Add(r);
            twin = Random.Next(Twins.Length); OpenTwins(); Open(0); Ask();
        }

        Sign Label(double x, double y, double size) { var s = Scene.Label("", x, y, -0.4, size, "0F172A"); return s; }

        string Invite() => $"Reaction {at + 1}: {rounds[at].From} becomes {rounds[at].To}. Look at the C–C bonds before and after. Which move is it?";
        string TwinInvite() => $"The same haloalkane, {Twins[twin].halo}, with sodium hydroxide in two flasks: on the left dilute, in water, with mild heat; on the right concentrated, in ethanol, with strong heat. Heat both flasks.";

        void Open(int i) { at = i; done = false; change.Index = move.Index = term.Index = -1; if (part.Index == 0) Message = Invite(); }
        void Next() => Open((at + 1) % rounds.Count);

        static bool Saturated(string name) => OrganicPassports.SeriesOf(name) != OrganicPassports.Series.Alkene;

        void Check()
        {
            var r = rounds[at]; int c = Saturated(r.From) ? Saturated(r.To) ? 2 : 1 : 0;
            if (change.Index < 0 || move.Index < 0 || term.Index < 0) { Message = "Answer all three first."; return; }
            if (change.Index != c) { Message = "Look only at the bonds between C atoms. A double or triple bond between two C atoms makes a molecule unsaturated. A C=O bond doesn't count."; return; }
            if (Moves[move.Index] != r.Move) { Message = $"{Changes[c]}: which move does that? Unsaturated → saturated is Add, saturated → unsaturated is Take out, saturated → saturated is Swap."; return; }
            if (Terms[term.Index] != r.Term) { Message = Hint(r, Terms[term.Index]); return; }
            done = true; Message = $"Right: {r.From} {r.Piece} → {r.To} {r.Others}: {r.Move.Split(':')[1].Trim()}, {r.Term.ToLowerInvariant()}. Record it, then go on.";
        }

        static string Hint(Reaction r, string chosen)
        {
            if (r.Term == "Cracking") return "A long chain breaks into shorter molecules, and one of them is an alkene. What is that called?";
            bool leaves = r.Move == TakeOut, swap = r.Move == Swap; string piece = r.Piece + r.Others;
            if (swap && r.Term == "Hydrolysis") return "The halogen atom swaps places with an –OH group from water or a base. Which term means a reaction with water that splits a molecule?";
            if (swap) return "A halogen atom takes the place of an H atom. The piece is a halogen. Which term?";
            if (chosen.StartsWith("Hydrol")) return "Hydrolysis is a swap. Here something joins or leaves. Look at the piece.";
            if (leaves && !chosen.StartsWith("De")) return "Something leaves the molecule here. The term then starts with de-.";
            if (!leaves && chosen.StartsWith("De")) return "Something joins the molecule here, so the term has no de- in front.";
            return $"Look at the piece: {piece.Replace("+ ", "").Trim()}. Hydrogen gives hydro-genation, water gives hydr-ation, a halogen gives halogen-ation, and a hydrogen halide gives hydrohalogen-ation.";
        }

        void OpenTwins()
        {
            reacted = twinsRight = false; var t = Twins[twin];
            var names = new[] { t.alcohol, t.alkene, t.halo, OrganicPassports.SeriesOf(t.alkene) == OrganicPassports.Series.Alkene ? t.alkene.Replace("-2-", "-1-") : t.halo }.Distinct().Where(n => OrganicNames.All.Contains(n)).OrderBy(_ => Random.Next()).ToArray();
            dilute.Options = strong.Options = names; dilute.Index = strong.Index = diluteKind.Index = strongKind.Index = -1;
            if (part.Index == 1) Message = TwinInvite();
        }

        void CheckTwins()
        {
            var t = Twins[twin];
            if (dilute.Index < 0 || strong.Index < 0 || diluteKind.Index < 0 || strongKind.Index < 0) { Message = "Choose both products and both types first."; return; }
            if (dilute.Picked != t.alcohol) { Message = "The dilute base is mostly water. Its –OH group takes the place of the halogen atom. Which product has an –OH?"; return; }
            if (strong.Picked != t.alkene) { Message = $"The concentrated base in ethanol, with strong heat, takes H and the halogen atom away. A double bond forms{(t.alkene.Contains("2") ? ", towards the C atom with fewer H atoms" : "")}. Which product is that?"; return; }
            if (diluteKind.Index != 0) { Message = "In the dilute flask the molecule stays saturated, and one piece changes places. Which move is that?"; return; }
            if (strongKind.Index != 1) { Message = "In the concentrated flask the molecule becomes unsaturated. Which move is that?"; return; }
            twinsRight = true; Message = $"Right. Dilute and mild heat: swap, and {t.alcohol} forms. Concentrated, in ethanol, strong heat: take out, and {t.alkene} forms. Only the condition decides.";
        }

        protected override Cell[] Measure()
        {
            if (part.Index == 1) { if (!twinsRight) { Message = "Check the twins first."; return null; } var t = Twins[twin]; if (Table.Rows.Any(r => r[0].Text == t.halo + " (twins)")) { Message = "These twins are recorded already."; return null; } Message = "Recorded. Try another haloalkane."; return new Cell[] { t.halo + " (twins)", $"{t.alcohol} or {t.alkene}", "Swap or take out", "Hydrolysis or dehydrohalogenation" }; }
            if (!done) { Message = "Check your answer first."; return null; }
            var r = rounds[at]; if (Table.Rows.Any(x => x[0].Text == r.From && x[1].Text == r.To)) { Message = "This reaction is recorded already. Go on to the next one."; return null; }
            Message = "Recorded. Go on to the next reaction.";
            return new Cell[] { r.From, r.To, r.Move.Split(':')[0], r.Term };
        }

        protected override void Tick(double dt)
        {
            clock += dt; shown += dt; var turn = new V3(-12, 26 * Math.Sin(clock * 0.55), 0); bool one = part.Index == 0;
            if (one)
            {
                var r = rounds[at]; var a = OrganicNames.Get(r.From); var b = OrganicNames.Get(r.To);
                Put(before, a, new V3(-2.6, 5.4, 0), turn); Put(after, b, new V3(2.6, 5.4, 0), turn);
                fromName.Text = r.From; toName.Text = r.To; arrow.Text = (r.Piece == "" ? "" : r.Piece + "  ") + "→" + (r.Others == "" ? "" : "  " + r.Others); middle.Text = done ? $"{r.Move}, {r.Term.ToLowerInvariant()}" : "";
                fromName.At = new V3(-2.6, 2.4, -0.4); toName.At = new V3(2.6, 2.4, -0.4); arrow.At = new V3(0, 4.3, -0.4); middle.At = new V3(0, 1.0, -0.4);
            }
            before.Visible = after.Visible = fromName.Visible = toName.Visible = arrow.Visible = middle.Visible = one;
            var t = Twins[twin]; bool two = !one;
            if (two)
            {
                fromName.Visible = true; fromName.Text = t.halo + " + NaOH"; fromName.At = new V3(0, 1.0, -0.4);
                leftCard.Text = Dilute; rightCard.Text = Strong;
                Put(left, OrganicNames.Get(reacted ? t.alcohol : t.halo), new V3(-2.6, 5.4, 0), turn); Put(right, OrganicNames.Get(reacted ? t.alkene : t.halo), new V3(2.6, 5.4, 0), turn);
                leftName.Text = reacted && twinsRight ? t.alcohol : reacted ? "?" : t.halo; rightName.Text = reacted && twinsRight ? t.alkene : reacted ? "?" : t.halo;
                leftName.At = new V3(-2.6, 2.4, -0.4); rightName.At = new V3(2.6, 2.4, -0.4); leftCard.At = new V3(-2.6, 3.75, -0.4); rightCard.At = new V3(2.6, 3.75, -0.4);
            }
            left.Visible = right.Visible = leftName.Visible = rightName.Visible = leftCard.Visible = rightCard.Visible = two;
        }

        static void Put(OrganicModel m, OrganicStructure s, V3 at, V3 turn)
        {
            m.Show(s, null, s.Group); double size = Math.Min(4.3 / (s.Long + 0.9), 2.4 / (s.Tall + 0.4)) / m.Scale; m.Put(at, turn, Math.Min(1, size));
        }

        void Ask()
        {
            Ask("Type of reaction", 2, "But-1-ene reacts with hydrogen bromide, HBr. What TYPE of reaction is this?", "The double bond between two C atoms opens, and H and Br join the molecule: unsaturated → saturated, so it is addition, called hydrohalogenation.",
                "Addition (hydrohalogenation)", ("Substitution (halogenation)", "swap-for-add", "Was the molecule saturated before? Is it saturated after?"), ("Elimination (dehydrohalogenation)", "takeout-for-add", "With de- something leaves. Here HBr joins."), ("Addition (halogenation)", "halogen-for-halide", "The piece is HBr, a hydrogen halide, not a halogen."));
            Ask("The conditions decide", 2, "2-bromobutane reacts with sodium hydroxide. Which conditions give BUT-2-ENE as the major product?", "A concentrated strong base, in ethanol, with strong heat, takes H and Br away: elimination. A dilute base in water, with mild heat, gives butan-2-ol: substitution.",
                Strong, (Dilute, "dilute-for-concentrated", "With much water, the –OH swaps places with the Br atom. That gives an alcohol."), ("Concentrated H₂SO₄, heat", "acid-for-base", "Concentrated sulphuric acid takes water away from an alcohol. Here you start with a haloalkane."), ("Sunlight, at room temperature", "light", "Light helps an alkane to react with a halogen."));
            Ask("Hydration, hydrolysis or hydrogenation", 2, "Which reaction ADDS water to an alkene?", "Hydration adds H₂O to the double bond, and an alcohol forms. Hydrolysis is a swap with water, and hydrogenation adds H₂.",
                "Hydration", ("Hydrolysis", "hydrolysis-for-hydration", "Hydrolysis is a swap: the molecule stays saturated. An alkene is unsaturated."), ("Hydrogenation", "hydrogen-for-water", "Hydrogenation adds hydrogen, H₂, not water."), ("Dehydration", "de-for-add", "With de- in front, water leaves the molecule."));
            Ask("Cracking", 2, "Which statement describes CRACKING?", "Cracking breaks longer chain hydrocarbons into shorter, more useful molecules. One of the products is an alkene.",
                "Longer chain hydrocarbons are broken down into shorter, more useful molecules", ("Shorter molecules are joined into longer chain hydrocarbons", "polymer", "That is the other way round."), ("An alkane burns in oxygen to form carbon dioxide and water", "combustion", "That is combustion."), ("A compound is broken down into its elements", "elements", "The products of cracking are hydrocarbons, not elements."));
            Ask("Major product", 2, "Propene reacts with water, with a little acid as catalyst. What is the MAJOR product?", "The H atom joins the C atom of the double bond that already has more H atoms, so the –OH goes to C2.",
                "Propan-2-ol", ("Propan-1-ol", "minor-product", "That is the minor product. The H atom joins the C atom that already has more H atoms."), ("Propane", "hydrogenation", "Water adds H and OH, not two H atoms."), ("Propanal", "aldehyde", "Hydration gives an alcohol, not an aldehyde."));
        }

        // ---- for the tests
        public (string from, string to, string move, string term) Now => (rounds[at].From, rounds[at].To, rounds[at].Move, rounds[at].Term);
        public (string halo, string alcohol, string alkene) Twin => Twins[twin];
        public int Rounds => rounds.Count;
    }
}
