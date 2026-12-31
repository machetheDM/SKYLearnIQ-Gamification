using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, atomic combinations: the Lewis diagram and shape builder. Bonding is about a sixth of the written marks of Paper 2 in
    /// the November papers of 2022 to 2025, and every paper asks the same few things of a small molecule: draw its Lewis diagram,
    /// name its shape, say whether its bonds and the molecule are polar, and define the words (see docs/physical-sciences-grade-11-plan.md).
    /// The learner builds the Lewis diagram by choosing the bonds, the lone pairs on the central atom and, for an ion, the dative bond.
    /// The board draws the diagram as it is set, with the central atom's electrons as crosses and the others' as dots, so that a wrong
    /// count shows. When the diagram is right, the learner names the shape and the polarity, one choice at a time.
    /// </summary>
    public class LewisShapes : Experiment, IGrade11
    {
        public static readonly Dictionary<string, (int valence, double en)> Elements = new Dictionary<string, (int, double)>
        {
            ["H"] = (1, 2.1), ["B"] = (3, 2.0), ["C"] = (4, 2.5), ["N"] = (5, 3.0), ["O"] = (6, 3.5), ["F"] = (7, 4.0), ["P"] = (5, 2.1), ["S"] = (6, 2.5), ["Cl"] = (7, 3.0)
        };
        public static readonly string[] Shapes = { "Linear", "Bent (angular)", "Trigonal planar", "Trigonal pyramidal", "Tetrahedral", "Trigonal bipyramidal", "Octahedral" };
        public static readonly string[] Bonds = { "Single bond", "Double bond", "Triple bond" };
        public static readonly string[] BondKinds = { "Non-polar covalent", "Polar covalent", "Ionic" };

        /// <summary>A molecule or ion: its central atom, the atoms around it with their bonds, its lone pairs, dative bonds, charge and shape.</summary>
        public class Molecule
        {
            public string Name, Center, Angle; public (string el, int count, int bond)[] Outer; public int Lone, Dative, Charge, Shape; public bool Polar;
            public int Atoms => Outer.Sum(o => o.count);
            public bool Ion => Charge != 0;
        }

        public static readonly Molecule[] Molecules =
        {
            new Molecule { Name = "H₂O", Center = "O", Outer = new[] { ("H", 2, 1) }, Lone = 2, Shape = 1, Angle = "about 104,5°", Polar = true },
            new Molecule { Name = "NH₃", Center = "N", Outer = new[] { ("H", 3, 1) }, Lone = 1, Shape = 3, Angle = "about 107°", Polar = true },
            new Molecule { Name = "CH₄", Center = "C", Outer = new[] { ("H", 4, 1) }, Lone = 0, Shape = 4, Angle = "109,5°" },
            new Molecule { Name = "HCl", Center = "Cl", Outer = new[] { ("H", 1, 1) }, Lone = 3, Shape = 0, Angle = "180°", Polar = true },
            new Molecule { Name = "HF", Center = "F", Outer = new[] { ("H", 1, 1) }, Lone = 3, Shape = 0, Angle = "180°", Polar = true },
            new Molecule { Name = "H₂S", Center = "S", Outer = new[] { ("H", 2, 1) }, Lone = 2, Shape = 1, Angle = "about 92°", Polar = true },
            new Molecule { Name = "CO₂", Center = "C", Outer = new[] { ("O", 2, 2) }, Lone = 0, Shape = 0, Angle = "180°" },
            new Molecule { Name = "BF₃", Center = "B", Outer = new[] { ("F", 3, 1) }, Lone = 0, Shape = 2, Angle = "120°" },
            new Molecule { Name = "CCl₄", Center = "C", Outer = new[] { ("Cl", 4, 1) }, Lone = 0, Shape = 4, Angle = "109,5°" },
            new Molecule { Name = "N₂", Center = "N", Outer = new[] { ("N", 1, 3) }, Lone = 1, Shape = 0, Angle = "180°" },
            new Molecule { Name = "O₂", Center = "O", Outer = new[] { ("O", 1, 2) }, Lone = 2, Shape = 0, Angle = "180°" },
            new Molecule { Name = "Cl₂", Center = "Cl", Outer = new[] { ("Cl", 1, 1) }, Lone = 3, Shape = 0, Angle = "180°" },
            new Molecule { Name = "HCN", Center = "C", Outer = new[] { ("H", 1, 1), ("N", 1, 3) }, Lone = 0, Shape = 0, Angle = "180°", Polar = true },
            new Molecule { Name = "NH₄⁺", Center = "N", Outer = new[] { ("H", 4, 1) }, Lone = 0, Dative = 1, Charge = 1, Shape = 4, Angle = "109,5°" },
            new Molecule { Name = "H₃O⁺", Center = "O", Outer = new[] { ("H", 3, 1) }, Lone = 1, Dative = 1, Charge = 1, Shape = 3, Angle = "about 107°" },
            new Molecule { Name = "PCl₅", Center = "P", Outer = new[] { ("Cl", 5, 1) }, Lone = 0, Shape = 5, Angle = "90° and 120°" },
            new Molecule { Name = "SF₆", Center = "S", Outer = new[] { ("F", 6, 1) }, Lone = 0, Shape = 6, Angle = "90°" }
        };

        /// <summary>One choice after the diagram is right.</summary>
        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; }

        Molecule now; bool drawn; int done, wrong, solved; List<Move> steps = new List<Move>();
        AtpForcesBoard board; Sign title, verdict; readonly Sign[] log = new Sign[5]; readonly List<Sign> marks = new List<Sign>();
        LabChoice molecule, bondA, bondB, lone, dative, pick;

        public override string Id => "lewis-shapes";
        public override string Title => "Lewis diagrams and shapes: build it, then name it";
        public override string Topic => "Atomic combinations";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Build the Lewis diagram of a small molecule or ion with dots and crosses. Then name its shape, say what kind of bond it has, and decide whether the molecule is polar.";
        public override string[] Method => new[]
        {
            "Choose a molecule. Count the valence electrons of each atom: the group number tells you.",
            "Choose the bond between the central atom and each other atom, and the lone pairs on the central atom. For an ion, choose whether it has a dative bond.",
            "Check the diagram. The board shows the central atom's electrons as crosses and the other atoms' electrons as dots.",
            "When the diagram is right, name the shape, the kind of bond and the polarity of the molecule."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The molecule or ion"), ("Dependent", "The Lewis diagram, the shape and the polarity"), ("Controlled", "The electronegativities on the data sheet") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is drawing and reasoning only." };
        public override string Model => "Electronegativities are Pauling's values from the data sheet. Shapes follow VSEPR: electron pairs around the central atom push each other as far apart as they can. The scale of bond polarity is the one in most Grade 11 textbooks: ΔEN = 0 non-polar, up to 2,1 polar covalent, above 2,1 ionic.";
        public override string[] DataSheet => new[] { "Electronegativity: H 2,1; B 2,0; C 2,5; N 3,0; O 3,5; F 4,0; P 2,1; S 2,5; Cl 3,0", "Valence electrons = the group number (groups 13 to 18: less 10)" };

        public Molecule Now => now; public bool Drawn => drawn; public List<Move> Steps => steps; public int Done => done; public bool Solved => drawn && done == steps.Count;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            title = board.Words("", -5.2, 3.15, 0.5, "0F172A"); verdict = board.Words("", 3.3, 2.3, 0.3, "047857");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 3.3, 1.7 - 0.45 * i, 0.25, "0F172A");
            board.Words("× electrons of the central atom", 3.3, 3.35, 0.27, "B91C1C"); board.Words("• electrons of the other atoms", 3.3, 2.95, 0.27, "1D4ED8");

            molecule = Choice("molecule", "Molecule or ion", Molecules.Select(m => m.Name).ToArray(), () => Start(Molecules[molecule.Index]));
            bondA = Choice("bondA", "Bond", Bonds); bondB = Choice("bondB", "Bond", Bonds); bondB.Visible = () => now.Outer.Length > 1;
            lone = Choice("lone", "Lone pairs on the central atom", new[] { "0", "1", "2", "3" });
            dative = Choice("dative", "Dative bonds", new[] { "None", "One" }); dative.Visible = () => now.Ion;
            foreach (var c in new[] { bondA, bondB, lone, dative }) c.Enabled = () => !drawn;
            Button("draw", "Check the diagram", CheckDiagram, true).Visible = () => !drawn;
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => drawn && !Solved;
            Button("check", "Check this step", CheckStep, true).Visible = () => drawn && !Solved;
            Button("next", "Next molecule", () => molecule.Set((molecule.Index + 1) % Molecules.Length), true).Visible = () => Solved;
            Read("Electrons around the central atom", () => Around().ToString()); Read("Solved", () => solved.ToString());
            Table.Columns = new[] { new Column("Molecule"), new Column("Shape"), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            Start(Molecules[0]); Ask();
        }

        void Start(Molecule m)
        {
            now = m; drawn = false; done = 0; wrong = 0; steps.Clear();
            bondA.Index = 0; bondB.Index = 0; lone.Index = 0; dative.Index = 0;
            bondA.Label = $"Bond between {m.Center} and each {m.Outer[0].el}"; if (m.Outer.Length > 1) bondB.Label = $"Bond between {m.Center} and {m.Outer[1].el}";
            Message = $"Build the Lewis diagram of {m.Name}. {m.Center} is the central atom with {Elements[m.Center].valence} valence electrons" + (m.Ion ? $", and the ion has a charge of {Charge(m)}." : ".");
        }

        static string Charge(Molecule m) => m.Charge > 0 ? "+" + m.Charge : "−" + (-m.Charge);
        int Chosen(int i) => (i == 0 ? bondA.Index : bondB.Index) + 1;

        /// <summary>Electrons around the central atom in the diagram as it is set: two for each bonding pair, two for each lone pair.</summary>
        public int Around() => 2 * now.Outer.Select((o, i) => o.count * Chosen(i)).Sum() + 2 * lone.Index;

        /// <summary>The help for the diagram as it is set, or "" when it is right.</summary>
        public string DiagramHelp()
        {
            var m = now; int v = Elements[m.Center].valence;
            for (int i = 0; i < m.Outer.Length; i++)
            {
                var (el, _, bond) = m.Outer[i]; int ve = Elements[el].valence;
                if (Chosen(i) != bond)
                    return el == "H" ? "Hydrogen has one valence electron and needs one more, so it makes one bond only."
                        : $"{el} has {ve} valence electrons and needs {8 - ve} more for an octet, so it shares {Count(8 - ve)} pair{(8 - ve == 1 ? "" : "s")} with {m.Center}: a {Bonds[8 - ve - 1].ToLower()}.";
            }
            if (m.Ion && dative.Index != m.Dative)
                return dative.Index == 0 ? $"The charge is +1: one of the atoms joined as H⁺, which has no electron. That bond is dative: both of its electrons come from a lone pair on {m.Center}."
                                         : "Only an ion that formed from H⁺ and a lone pair has a dative bond here.";
            if (lone.Index != m.Lone)
            {
                int used = m.Outer.Sum(o => o.count * o.bond) + m.Dative, left = v - used;
                return $"{m.Center} has {v} valence electrons. {used} of them are in the bonds" + (m.Dative > 0 ? ", the dative pair counted twice" : "") + $", so {left} {(left == 1 ? "is" : "are")} left: {Count(left / 2)} lone pair{(left / 2 == 1 ? "" : "s")}.";
            }
            return "";
        }

        static string Count(int n) => n switch { 0 => "no", 1 => "one", 2 => "two", 3 => "three", _ => n.ToString() };

        void CheckDiagram()
        {
            var h = DiagramHelp();
            if (h != "") { wrong++; Message = h; return; }
            drawn = true; Plan(); pick.Options = steps[0].Options; pick.Index = 0;
            Message = $"Right: {Around()} electrons around {now.Center}" + (now.Center == "B" ? ", fewer than an octet, which boron allows." : Around() > 8 ? ", more than an octet, which an atom in period 3 allows." : ".") + " " + steps[0].Ask;
        }

        /// <summary>The steps after the diagram: the shape, the kind of bond and, for a molecule, its polarity.</summary>
        void Plan()
        {
            var m = now; int atoms = m.Atoms;
            var shape = new Move { Ask = $"What is the shape of {m.Name}?", Options = Shapes, Right = m.Shape, Help = new string[Shapes.Length] };
            for (int j = 0; j < Shapes.Length; j++) shape.Help[j] = j == m.Shape ? "" :
                $"Count what sits around {m.Center}: {Count(atoms)} bonded atom{(atoms == 1 ? "" : "s")} and {Count(m.Lone)} lone pair{(m.Lone == 1 ? "" : "s")}. The pairs push as far apart as they can. Lone pairs bend the shape, but the shape is named by the atoms only." +
                (j == 4 && m.Shape == 3 ? " Three atoms and one lone pair: the lone pair is not an atom." : j == 2 && m.Shape == 3 ? " The lone pair pushes the three bonds down out of a flat triangle." : j == 0 && m.Shape == 1 ? " The lone pairs bend the molecule." : "");
            shape.Line = $"Shape: {Shapes[m.Shape].ToLower()}, bond angle {m.Angle}";
            steps.Add(shape);

            var (el, _, _) = m.Outer[0]; double d = Math.Round(Math.Abs(Elements[m.Center].en - Elements[el].en), 1);
            int kind = d == 0 ? 0 : d <= 2.1 ? 1 : 2;
            var bond = new Move { Ask = $"What kind of bond is the {m.Center}–{el} bond? ΔEN = {Num(d, 1)}.", Options = BondKinds, Right = kind, Help = new string[3] };
            double hi = Math.Max(Elements[m.Center].en, Elements[el].en), lo = Math.Min(Elements[m.Center].en, Elements[el].en);
            for (int j = 0; j < 3; j++) bond.Help[j] = j == kind ? "" : kind == 0 ? "The two atoms are the same, so they pull on the shared electrons equally: ΔEN = 0."
                : $"ΔEN = {Num(hi, 1)} − {Num(lo, 1)} = {Num(d, 1)}. That is {(d <= 2.1 ? "more than 0 but not more than 2,1: the electrons are shared, but unequally" : "more than 2,1: an ionic bond")}.";
            bond.Line = $"{m.Center}–{el}: ΔEN = {Num(d, 1)}, {BondKinds[kind].ToLower()} bond";
            steps.Add(bond);

            if (m.Ion) return;      // the papers ask the polarity of molecules, not of ions
            var polar = new Move { Ask = $"Is {m.Name} a polar molecule?", Options = new[] { "Polar", "Non-polar" }, Right = m.Polar ? 0 : 1, Help = new string[2] };
            polar.Help[1 - polar.Right] = m.Polar
                ? (m.Lone > 0 && atoms > 1 ? $"The lone pairs on {m.Center} make the molecule lopsided ({Shapes[m.Shape].ToLower()}), so the bond dipoles don't cancel: one end is slightly negative." : "The molecule has polar bonds and is not symmetrical, so one end is slightly negative and the other slightly positive.")
                : kind == 0 ? "Both atoms are the same, so the bond is non-polar, and so is the molecule."
                : $"The bonds are polar, but the molecule is {Shapes[m.Shape].ToLower()} and symmetrical, so the bond dipoles cancel.";
            polar.Line = $"{m.Name} is a {(m.Polar ? "polar" : "non-polar")} molecule" + (m.Polar ? "" : kind == 0 ? ": the bond is non-polar" : ": symmetrical, so the dipoles cancel");
            steps.Add(polar);
        }

        public string StepHelp(int choice) => Solved || !drawn ? "" : choice == steps[done].Right ? "" : steps[done].Help[choice];

        void CheckStep()
        {
            var h = StepHelp(pick.Index);
            if (h != "") { wrong++; Message = h; return; }
            done++;
            if (Solved)
            {
                solved++;
                Message = $"Solved: {now.Name} is {Shapes[now.Shape].ToLower()}. " + (wrong == 0 ? "Every choice was right the first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { now.Name, Shapes[now.Shape], wrong });
                return;
            }
            pick.Options = steps[done].Options; pick.Index = 0; Message = "Right: " + steps[done - 1].Line.TrimEnd('.') + ". " + steps[done].Ask;     // the line just written, readable on a phone
        }

        // ── The board ────────────────────────────────────────────────────────────────────

        int used;
        Sign Mark(string text, double x, double y, double size, string colour)
        {
            if (used == marks.Count) marks.Add(board.Words("", 0, 0, size, colour));
            var s = marks[used++]; s.Text = text; s.Colour = colour; s.Size = size; s.At = board.At(x, y, 0.05); s.Visible = true; s.Card = size > 0.4; return s;
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 3.0 : 2.9, 0, phone ? 23 : 20, 0, 3);
            title.Text = now.Name;
            used = 0;
            const string Cross = "B91C1C", Dot = "1D4ED8";
            double cx = -3.2, cy = 0.3, r = now.Atoms + lone.Index > 4 ? 2.1 : 2.0;
            Mark(now.Center, cx, cy, 0.66, "0F172A");
            // the places round the central atom: four for up to four groups, six for more
            int groups = now.Atoms + lone.Index; var ways = new List<V3>();
            if (groups <= 4) ways.AddRange(new[] { new V3(1, 0, 0), new V3(-1, 0, 0), new V3(0, 1, 0), new V3(0, -1, 0) });
            else for (int k = 0; k < 6; k++) { double a = Math.PI / 6 + k * Math.PI / 3; ways.Add(new V3(Math.Cos(a), Math.Sin(a), 0)); }
            int slot = 0, dativeLeft = now.Ion ? dative.Index : 0;
            for (int i = 0; i < now.Outer.Length; i++)
                for (int n = 0; n < now.Outer[i].count && slot < ways.Count; n++)
                {
                    var w = ways[slot++]; var at = new V3(cx, cy, 0) + w * r; var side = new V3(-w.Y, w.X, 0);
                    string el = now.Outer[i].el; int bo = Chosen(i); bool isDative = el == "H" && dativeLeft > 0 && n == now.Outer[i].count - 1;
                    if (isDative) dativeLeft--;
                    Mark(el, at.X, at.Y, 0.6, "0F172A");
                    // the shared pairs, half way along: a cross from the central atom and a dot from the other (two crosses for a dative bond)
                    var mid = new V3(cx, cy, 0) + w * (r * 0.5);
                    for (int k = 0; k < bo; k++)
                    {
                        var p = mid + side * ((k - (bo - 1) / 2.0) * 0.3);
                        Mark("×", p.X - w.X * 0.14, p.Y - w.Y * 0.14, 0.4, Cross); Mark(isDative ? "×" : "•", p.X + w.X * 0.14, p.Y + w.Y * 0.14, 0.4, isDative ? Cross : Dot);
                    }
                    // the other atom's own lone pairs, on its far sides
                    int own = Math.Max(0, (Elements[el].valence - bo) / 2); var far = new[] { w, side, side * -1 };
                    for (int k = 0; k < own && k < 3; k++)
                    {
                        var c = at + far[k] * 0.55; var across = new V3(-far[k].Y, far[k].X, 0) * 0.13;
                        Mark("•", c.X + across.X, c.Y + across.Y, 0.4, Dot); Mark("•", c.X - across.X, c.Y - across.Y, 0.4, Dot);
                    }
                }
            // the central atom's lone pairs in the places that are left
            for (int k = 0; k < lone.Index; k++)
            {
                var w = slot < ways.Count ? ways[slot++] : new V3(0, 1, 0); var c = new V3(cx, cy, 0) + w * 0.62; var across = new V3(-w.Y, w.X, 0) * 0.13;
                Mark("×", c.X + across.X, c.Y + across.Y, 0.4, Cross); Mark("×", c.X - across.X, c.Y - across.Y, 0.4, Cross);
            }
            if (now.Ion) { Mark("[", cx - 2.85, cy, 1.5, "0F172A").Card = false; Mark("]", cx + 2.85, cy, 1.5, "0F172A").Card = false; Mark(now.Charge > 0 ? "+" : "−", cx + 3.3, cy + 0.95, 0.5, "0F172A").Card = false; }
            for (int i = used; i < marks.Count; i++) marks[i].Visible = false;

            verdict.Text = Solved ? $"{now.Name}: {Shapes[now.Shape].ToLower()}, {(now.Ion ? "an ion" : now.Polar ? "polar" : "non-polar")}" : drawn ? "The Lewis diagram is right." : "";
            var lines = steps.Take(done).Select(s => s.Line).ToList();
            for (int i = 0; i < log.Length; i++) log[i].Text = i < lines.Count ? lines[i] : "";
        }

        protected override Cell[] Measure() { Message = "Each molecule that you finish is recorded by itself."; return null; }

        // ── Questions ────────────────────────────────────────────────────────────────────

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "A covalent bond in words", Marks = 2, Ask = "Which statement defines a covalent bond?",
                Options = new[] { "The sharing of electrons between two atoms to form a molecule", "The transfer of electrons from one atom to another", "The attraction between positive ions and a sea of delocalised electrons", "The attraction between two molecules" },
                Why = "In a covalent bond, two atoms share one or more pairs of electrons.",
                Slips =
                {
                    new Slip { Option = 1, Code = "ionic", Help = "Transfer of electrons makes ions: that is an ionic bond." },
                    new Slip { Option = 2, Code = "metallic", Help = "That is a metallic bond." },
                    new Slip { Option = 3, Code = "intermolecular", Help = "Forces between molecules are intermolecular forces, not bonds inside a molecule." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Electronegativity in words", Marks = 2, Ask = "Which statement defines electronegativity?",
                Options = new[] { "A measure of the tendency of an atom in a molecule to attract bonding electrons", "The energy needed to remove an electron from an atom", "The number of valence electrons of an atom", "The energy released when a bond forms" },
                Why = "Electronegativity measures how strongly an atom in a molecule pulls on the shared electrons.",
                Slips =
                {
                    new Slip { Option = 1, Code = "ionisation", Help = "That is the ionisation energy." },
                    new Slip { Option = 2, Code = "valence", Help = "Valence electrons are counted, not measured as a pull." },
                    new Slip { Option = 3, Code = "bond-energy", Help = "That is about bond energy." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Lone pairs in NH₃", Marks = 1, Ask = "How many lone pairs are on the nitrogen atom in NH₃?",
                Options = new[] { "1", "0", "2", "3" },
                Why = "N has 5 valence electrons. Three make bonds with H, and the other two make one lone pair.",
                Slips =
                {
                    new Slip { Option = 1, Code = "no-lone-pair", Help = "N has 5 valence electrons, and only 3 are used in bonds." },
                    new Slip { Option = 2, Code = "counted-electrons", Help = "Two electrons are left, and that is one pair." },
                    new Slip { Option = 3, Code = "octet", Help = "Count only the pairs that are not shared with H." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Polar bonds, non-polar molecule", Marks = 2, Ask = "The bonds in CO₂ are polar, but the molecule is non-polar. Why?",
                Options = new[] { "The molecule is linear and symmetrical, so the bond dipoles cancel", "C and O have the same electronegativity", "CO₂ has no lone pairs on its oxygen atoms", "Double bonds are never polar" },
                Why = "Each C=O bond is polar, but the two point in opposite directions in a straight line, so they cancel.",
                Slips =
                {
                    new Slip { Option = 1, Code = "same-en", Help = "O (3,5) is more electronegative than C (2,5)." },
                    new Slip { Option = 2, Code = "lone-pairs", Help = "Each O has two lone pairs. The reason is the shape." },
                    new Slip { Option = 3, Code = "double-bonds", Help = "A bond's polarity comes from ΔEN, not from how many pairs are shared." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Bond length and bond energy", Marks = 2, Ask = "Which statement about bond length and bond energy is true?",
                Options = new[] { "The shorter the bond, the greater the bond energy", "The longer the bond, the greater the bond energy", "Bond length does not affect bond energy", "A double bond is longer than a single bond between the same atoms" },
                Why = "Atoms that are closer together hold the shared electrons more strongly, so more energy is needed to break the bond.",
                Slips =
                {
                    new Slip { Option = 1, Code = "reversed", Help = "A longer bond is weaker: less energy is needed to break it." },
                    new Slip { Option = 2, Code = "no-link", Help = "Shorter bonds are stronger." },
                    new Slip { Option = 3, Code = "double-longer", Help = "More shared pairs pull the atoms closer: a double bond is shorter." }
                }
            });
        }
    }
}
