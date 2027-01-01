using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, chemical bonding. Every Grade 10 Paper 2 counted in docs/physical-sciences-grade-10-plan.md asks for Lewis diagrams,
    /// about 10 of 100 marks: how the ions of a compound such as MgCl₂, CaO or AlN form, with arrows for the electrons that move, and
    /// the Lewis diagram of a small molecule such as H₂O, CO₂ or O₂; then the formula from the valencies and the name. The learner picks
    /// a compound and takes each step as a choice: the valence electrons, what each atom does, the formula, or the bonding pairs and
    /// lone pairs. The board draws the atoms with dots for one element's electrons and crosses for the other's, and redraws them as ions
    /// or as the finished molecule when the steps are done. Each wrong choice is a slip the memos name, with its own help.
    /// </summary>
    public class LewisBonding : Experiment, IGrade10
    {
        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; }
        public class Ionic { public string Formula, Name, Metal, NonMetal; public int M, X; }
        public class Covalent { public string Formula, Centre, Outer; public int Count, Order; }
        public static readonly string[] Kinds = { "Ionic: how the ions form", "Covalent: sharing electrons" };
        public static readonly Dictionary<string, int> Valence = new Dictionary<string, int> { ["H"] = 1, ["Li"] = 1, ["Na"] = 1, ["K"] = 1, ["Mg"] = 2, ["Ca"] = 2, ["Al"] = 3, ["C"] = 4, ["N"] = 5, ["O"] = 6, ["S"] = 6, ["F"] = 7, ["Cl"] = 7 };
        static readonly Dictionary<string, string> Names = new Dictionary<string, string> { ["Li"] = "lithium", ["Na"] = "sodium", ["K"] = "potassium", ["Mg"] = "magnesium", ["Ca"] = "calcium", ["Al"] = "aluminium", ["N"] = "nitride", ["O"] = "oxide", ["S"] = "sulphide", ["F"] = "fluoride", ["Cl"] = "chloride" };
        static readonly Dictionary<string, string> Plain = new Dictionary<string, string> { ["N"] = "nitrogen", ["O"] = "oxygen", ["S"] = "sulphur", ["F"] = "fluorine", ["Cl"] = "chlorine" };
        public static readonly Ionic[] Ionics = new[] { ("Na", "Cl"), ("Mg", "O"), ("Ca", "Cl"), ("Mg", "Cl"), ("K", "O"), ("Na", "S"), ("Al", "N"), ("Ca", "O"), ("Li", "F"), ("Al", "O"), ("Ca", "F") }.Select(p => Make(p.Item1, p.Item2)).ToArray();
        public static readonly Covalent[] Covalents =
        {
            new Covalent { Formula = "H₂O", Centre = "O", Outer = "H", Count = 2, Order = 1 }, new Covalent { Formula = "NH₃", Centre = "N", Outer = "H", Count = 3, Order = 1 },
            new Covalent { Formula = "CH₄", Centre = "C", Outer = "H", Count = 4, Order = 1 }, new Covalent { Formula = "HCl", Centre = "Cl", Outer = "H", Count = 1, Order = 1 },
            new Covalent { Formula = "O₂", Centre = "O", Outer = "O", Count = 1, Order = 2 }, new Covalent { Formula = "N₂", Centre = "N", Outer = "N", Count = 1, Order = 3 },
            new Covalent { Formula = "CO₂", Centre = "C", Outer = "O", Count = 2, Order = 2 }, new Covalent { Formula = "Cl₂", Centre = "Cl", Outer = "Cl", Count = 1, Order = 1 },
            new Covalent { Formula = "HF", Centre = "F", Outer = "H", Count = 1, Order = 1 }
        };

        public static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);
        public static string Sub(int n) => n == 1 ? "" : string.Concat(n.ToString().Select(c => "₀₁₂₃₄₅₆₇₈₉"[c - '0']));
        public static string Sup(int charge) { int n = Math.Abs(charge); return (n == 1 ? "" : string.Concat(n.ToString().Select(c => "⁰¹²³⁴⁵⁶⁷⁸⁹"[c - '0']))) + (charge > 0 ? "⁺" : "⁻"); }
        static Ionic Make(string m, string x)
        {
            int cm = Valence[m], cx = 8 - Valence[x], l = cm * cx / Gcd(cm, cx);
            return new Ionic { Metal = m, NonMetal = x, M = l / cm, X = l / cx, Formula = m + Sub(l / cm) + x + Sub(l / cx), Name = Names[m] + " " + Names[x] };
        }
        /// <summary>The lone pairs on the central atom of a molecule.</summary>
        public static int Lone(Covalent c) => (Valence[c.Centre] - c.Count * c.Order) / 2;
        /// <summary>The lone pairs on each outer atom.</summary>
        public static int OuterLone(Covalent c) => (Valence[c.Outer] - c.Order) / 2;
        /// <summary>The electrons an atom shares to fill its outer energy level: two for hydrogen, eight for the rest.</summary>
        public static int Needs(string el) => (el == "H" ? 2 : 8) - Valence[el];

        public readonly List<Move> Steps = new List<Move>(); int done;
        Plane plane; readonly List<Name> marks = new List<Name>(); readonly List<Name> atoms = new List<Name>(); readonly List<Outline> arrows = new List<Outline>(); readonly List<Name> bracket = new List<Name>(); Name caption;
        LabChoice kind, ionic, covalent, pick;

        public override string Id => "lewis-bonding";
        public override string Title => "Lewis diagrams: ions that form and pairs that share";
        public override string Topic => "Chemical bonding";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use Lewis diagrams to show how a metal and a non-metal form ions, and how atoms in a molecule share electron pairs, and write the formula and name from the valencies.";
        public override string[] Method => new[]
        {
            "Choose ionic or covalent, then a compound. Read the atoms: dots for one element's valence electrons, crosses for the other's.",
            "Choose the answer to each step. A wrong choice gives help.",
            "When the steps are done, the board draws the ions or the molecule. Record it and try another compound."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The elements that bond"), ("Dependent", "The ions, or the bonding pairs and lone pairs, and the formula"), ("Controlled", "Only the valence electrons are drawn") };
        public override string[] Safety => new[] { "Sodium and potassium react violently with water and chlorine is poisonous: a teacher shows these, in a fume cupboard." };
        public override string Model => "A Lewis diagram shows only the valence electrons. The dots and crosses are the same kind of electron: they only show where each came from.";
        public override string[] DataSheet => new[] { "Group 1: 1 valence electron, group 2: 2, group 13: 3, group 14: 4, group 15: 5, group 16: 6, group 17: 7", "Valency of a non-metal = 8 − its valence electrons (2 − 1 for hydrogen)" };

        public int Done => done; public bool Solved => done == Steps.Count; public int KindNow => kind.Index;
        public Ionic NowIonic => Ionics[ionic.Index]; public Covalent NowCovalent => Covalents[covalent.Index];

        protected override void Build()
        {
            Scene.Look(0, 1.9, 0, 8.8, 0, 2);
            plane = new Plane(Scene, -3.4, 3.4, -2.25, 2.3, 0.8, 0.8, new V3(0, 1.8, 0)) { Grid = false, Numbers = false, Axes = false, BoardAlpha = 0.97 };
            for (int i = 0; i < 60; i++) { var n = plane.Name("", 0, 0, 45, "1D4ED8"); n.Middle = true; n.Pixels = 17; marks.Add(n); }
            for (int i = 0; i < 6; i++) { var n = plane.Name("", 0, 0); n.Middle = true; n.Pixels = 26; atoms.Add(n); }
            for (int i = 0; i < 24; i++) { var n = plane.Name("", 0, 0); n.Middle = true; n.Pixels = 34; bracket.Add(n); }
            for (int i = 0; i < 6; i++) { var a = plane.Line("B45309"); a.Arrow = true; a.Pixels = 2.5; arrows.Add(a); }
            caption = plane.Name("", 0, -2.05, 45, "047857"); caption.Middle = true; caption.Pixels = 15;
            kind = Choice("kind", "Bonding", Kinds, Fresh);
            ionic = Choice("ionic", "Compound", Ionics.Select(c => c.Formula).ToArray(), Fresh); ionic.Visible = () => kind.Index == 0;
            covalent = Choice("covalent", "Molecule", Covalents.Select(c => c.Formula).ToArray(), Fresh); covalent.Visible = () => kind.Index == 1;
            pick = Choice("pick", "Step", new[] { "-" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Chosen, true).Visible = () => !Solved;
            Read("Steps done", () => $"{done} of {Steps.Count}");
            Table.Columns = new[] { new Column("Compound"), new Column("Bonding"), new Column("Result") }; Table.Needed = 2; Table.MaxRows = 20;
            Fresh(); Ask();
        }

        void Add(string ask, string line, string right, params (string wrong, string help)[] others)
        {
            var all = new[] { (right, "") }.Concat(others).ToList();
            for (int i = all.Count - 1; i > 0; i--) { int j = Random.Next(i + 1); var t = all[i]; all[i] = all[j]; all[j] = t; }
            Steps.Add(new Move { Ask = ask, Line = line, Options = all.Select(x => x.Item1).ToArray(), Right = all.FindIndex(x => x.Item2 == ""), Help = all.Select(x => x.Item2).ToArray() });
        }

        void Fresh()
        {
            Steps.Clear(); done = 0;
            if (kind.Index == 0) IonicSteps(); else CovalentSteps();
            // A step whose wrong answers land on the right one gets plainer wrong answers.
            foreach (var m in Steps) if (m.Options.Distinct().Count() < m.Options.Length) { var keep = m.Options.Select((o, i) => (o, i)).GroupBy(x => x.o).Select(g => g.OrderBy(x => x.i == m.Right ? 0 : 1).First().i).OrderBy(i => i).ToArray(); m.Options = keep.Select(i => m.Options[i]).ToArray(); m.Help = keep.Select(i => m.Help[i]).ToArray(); m.Right = Array.IndexOf(keep, m.Right); }
            Offer();
            Message = kind.Index == 0 ? $"{char.ToUpperInvariant(NowIonic.Name[0]) + NowIonic.Name.Substring(1)}: {Names[NowIonic.Metal]} (dots) and {Plain[NowIonic.NonMetal]} (crosses). How do their atoms become ions?" : $"{NowCovalent.Formula}: how do its atoms share electrons to fill their outer energy levels?";
        }

        static string Electrons(int n) => n + (n == 1 ? " electron" : " electrons");

        void IonicSteps()
        {
            var c = NowIonic; int vm = Valence[c.Metal], vx = Valence[c.NonMetal], cx = 8 - vx;
            Add($"1. The valence electrons of {c.Metal}", $"{c.Metal} has {Electrons(vm)} in its outer energy level.", vm.ToString(),
                ((8 - vm).ToString(), "That is how many it would need to gain. Count the electrons in its outer level: its group."), ((vm + 1).ToString(), $"Count from the group: {c.Metal} is in group {vm}."));
            Add($"2. The valence electrons of {c.NonMetal}", $"{c.NonMetal} has {Electrons(vx)} in its outer energy level.", vx.ToString(),
                (cx.ToString(), "That is how many it needs. How many does it have?"), ((vx - 1).ToString(), $"{c.NonMetal} is in group {vx + 10}: it has {vx} valence electrons."));
            Add($"3. What each {c.Metal} atom does", $"Each {c.Metal} atom loses {Electrons(vm)} and becomes {c.Metal}{Sup(vm)}.", $"It loses {Electrons(vm)}: {c.Metal}{Sup(vm)}",
                ($"It gains {Electrons(8 - vm)}: {c.Metal}{Sup(-(8 - vm))}", "Metals lose their few valence electrons: that is easier than gaining many."),
                ($"It shares {Electrons(vm)}", "A metal and a non-metal don't share: electrons move from one to the other."));
            Add($"4. What each {c.NonMetal} atom does", $"Each {c.NonMetal} atom gains {Electrons(cx)} and becomes {c.NonMetal}{Sup(-cx)}.", $"It gains {Electrons(cx)}: {c.NonMetal}{Sup(-cx)}",
                ($"It loses {Electrons(vx)}: {c.NonMetal}{Sup(vx)}", "A non-metal with many valence electrons gains a few to fill its outer level."),
                ($"It gains {Electrons(vx)}: {c.NonMetal}{Sup(-vx)}", $"It needs only enough to make eight: 8 − {vx}."));
            string swap = c.Metal + Sub(c.X) + c.NonMetal + Sub(c.M), one = c.Metal + c.NonMetal, other = c.M == 1 ? c.Metal + c.NonMetal + Sub(c.X + 1) : c.Metal + Sub(c.M + 1) + c.NonMetal;
            Add("5. The formula", $"The charges must cancel: {c.M} × (+{vm}) + {c.X} × (−{cx}) = 0. The formula is {c.Formula}, {c.Name}.", c.Formula,
                (swap, "Swap the valencies across: the metal's count comes from the non-metal's valency."),
                (one, $"{c.Metal}{Sup(vm)} and {c.NonMetal}{Sup(-cx)} don't cancel one to one."),
                (other, "Make the total charge zero: no more and no fewer ions than that."));
        }

        void CovalentSteps()
        {
            var c = NowCovalent; int v = Valence[c.Centre], need = Needs(c.Centre), pairs = c.Count * c.Order, lone = Lone(c);
            string who = c.Centre == c.Outer ? $"each {c.Centre} atom" : c.Centre;
            Add($"1. The valence electrons of {who}", $"{c.Centre} has {Electrons(v)} in its outer energy level.", v.ToString(),
                ((8 - v).ToString(), "That is how many it still needs. How many does it have?"), ((v + 2).ToString(), $"Count from the group: {c.Centre} is in group {v + 10}."));
            Add($"2. The electrons {who} must share to fill its outer level", $"{c.Centre} needs 8 − {v} = {need} more: it forms {need} bond{(need == 1 ? "" : "s")}.", need.ToString(),
                (v.ToString(), "It has that many. How many more to make eight?"), ("8", "It has some already. Count how many more it needs."));
            string bonds = c.Order == 1 ? "single" : c.Order == 2 ? "double" : "triple";
            Add("3. The bonds", $"{(c.Count == 1 ? "One" : c.Count.ToString())} {bonds} bond{(c.Count == 1 ? "" : "s")}: {pairs} shared pair{(pairs == 1 ? "" : "s")} around {c.Centre}.", $"{(c.Count == 1 ? "One" : c.Count.ToString())} {bonds} bond{(c.Count == 1 ? "" : "s")}",
                ($"{(c.Count == 1 ? "One" : c.Count.ToString())} {(c.Order == 1 ? "double" : "single")} bond{(c.Count == 1 ? "" : "s")}", $"{c.Centre} needs {need} more electrons: share {need} pairs in all."),
                ($"{need * c.Count} single bonds", $"There are only {c.Count} {(c.Count == 1 ? "atom" : "atoms")} of {c.Outer} around it."));
            Add($"4. The lone pairs on {who}", $"{v} valence electrons, {pairs} used in bonds: {v - pairs} left, so {lone} lone pair{(lone == 1 ? "" : "s")}.", lone.ToString(),
                ((v - pairs).ToString(), "That is the number of electrons left. Put them in pairs."), ((lone + 1).ToString(), "Subtract the electrons it uses in bonds, then put the rest in pairs."));
            Add("5. The kind of bond", "The atoms share electron pairs: covalent bonds.", "Covalent: pairs of electrons are shared",
                ("Ionic: electrons are transferred", "Both atoms are non-metals: neither gives electrons away."), ("Metallic: a sea of electrons", "There is no metal here."));
        }

        void Offer() { if (Solved) return; var m = Steps[done]; pick.Label = m.Ask; pick.Options = m.Options; pick.Index = 0; }

        void Chosen()
        {
            if (Solved) return; var m = Steps[done];
            if (pick.Index != m.Right) { Message = m.Help[pick.Index]; return; }
            done++; Message = m.Line + (Solved ? "  The diagram is finished. Record it, or choose another compound." : ""); Offer();
        }

        // Drawing --------------------------------------------------------------------------------------------------------------
        int used;
        void Mark(string text, double x, double y, string colour) { if (used >= marks.Count) return; var n = marks[used++]; n.Text = text; n.Colour = colour; n.To(x, y); n.Visible = true; n.Pixels = markPixels * (text == "×" ? 1.25 : 0.72); }
        double markPixels = 17;
        static readonly (double x, double y)[] Sides = { (0, 1), (1, 0), (0, -1), (-1, 0) };
        /// <summary>Puts n electrons around an atom on the given sides, singly first, then in pairs, as a Lewis diagram does. Electron k is drawn with text(k).</summary>
        void Around(double x, double y, int n, Func<int, (string text, string colour)> look, IList<int> sides, double far = 0.48)
        {
            var count = new int[4];
            for (int k = 0; k < n; k++) count[sides[k % sides.Count]]++;
            for (int k = 0; k < n; k++)
            {
                int side = sides[k % sides.Count], slot = k / sides.Count; var (dx, dy) = Sides[side];
                double off = count[side] == 1 ? 0 : (slot == 0 ? -0.13 : 0.13); var (t, c) = look(k);
                Mark(t, x + dx * far + dy * off, y + dy * far + dx * off, c);
            }
        }
        void Around(double x, double y, int n, string text, string colour, IList<int> sides, double far = 0.48) => Around(x, y, n, _ => (text, colour), sides, far);
        int brackets; public double UnitPixels;
        void Bracket(double x, double y, double half, int charge)
        {
            var b = bracket; if (brackets + 3 > b.Count) return;
            b[brackets].Text = "["; b[brackets++].To(x - half, y); b[brackets].Text = "]"; b[brackets++].To(x + half, y); b[brackets].Text = Sup(charge); b[brackets++].To(x + half + 0.22, y + 0.45);
        }

        protected override void Tick(double dt)
        {
            // The names keep their size on the screen while the board shrinks on a phone, so they shrink with it.
            double unit = plane.UnitX / plane.Pixel; UnitPixels = unit;
            markPixels = Math.Max(6, Math.Min(17, unit * 0.18)); foreach (var n in atoms) n.Pixels = Math.Max(9, Math.Min(26, unit * 0.32));
            foreach (var n in bracket) n.Pixels = Math.Max(11, Math.Min(34, unit * 0.42)); caption.Pixels = Math.Max(9, Math.Min(15, unit * 0.2));
            used = 0; brackets = 0; foreach (var a in atoms) a.Text = ""; foreach (var n in bracket) n.Text = ""; foreach (var a in arrows) a.Points = new (double, double)[0];
            const string Dot = "●", Cross = "×", Blue = "1D4ED8", Red = "B91C1C";
            if (kind.Index == 0)
            {
                var c = NowIonic; int vm = Valence[c.Metal], vx = Valence[c.NonMetal], cx = 8 - vx; bool ions = Solved;
                double[] Row(int n) => Enumerable.Range(0, n).Select(i => (i - (n - 1) / 2.0) * (n > 2 ? 2.15 : 2.4)).ToArray();
                var mx = Row(c.M); var xx = Row(c.X); int a = 0;
                foreach (var x in mx)
                {
                    atoms[a++].Text = c.Metal; atoms[a - 1].To(x, 1.25); atoms[a - 1].Colour = "0F172A"; if (ions) Bracket(x, 1.25, c.Metal.Length > 1 ? 0.5 : 0.4, vm);
                    if (!ions) Around(x + 0.02, 1.25, vm, Dot, Blue, new[] { 1, 3, 0, 2 }, c.Metal.Length > 1 ? 0.55 : 0.45);
                }
                foreach (var x in xx)
                {
                    atoms[a++].Text = c.NonMetal; atoms[a - 1].To(x, -0.75); atoms[a - 1].Colour = "0F172A";
                    Around(x + 0.02, -0.75, ions ? 8 : vx, k => k < vx ? (Cross, Red) : (Dot, Blue), new[] { 0, 1, 2, 3 }, c.NonMetal.Length > 1 ? 0.55 : 0.45);
                    if (ions) Bracket(x, -0.75, c.NonMetal.Length > 1 ? 0.95 : 0.85, -cx);
                }
                // An arrow from each metal atom to each non-metal atom it gives electrons to.
                int k = 0;
                if (!ions) for (int i = 0; i < mx.Length; i++) for (int j = i * xx.Length / mx.Length; j <= Math.Min(xx.Length - 1, ((i + 1) * xx.Length - 1) / mx.Length); j++) if (k < arrows.Count) { double dx = xx[j] - mx[i], len = Math.Sqrt(dx * dx + 4); arrows[k++].Points = new[] { (mx[i] + dx * 0.3 / len, 1.25 - 2 * 0.3 / len), (xx[j] - dx * 0.75 / len, -0.75 + 2 * 0.75 / len) }; }
                caption.Text = ions ? $"{c.Formula}: {c.M} {c.Metal}{Sup(vm)} ion{(c.M == 1 ? "" : "s")} and {c.X} {c.NonMetal}{Sup(-cx)} ion{(c.X == 1 ? "" : "s")}" : $"{c.M * vm} electron{(c.M * vm == 1 ? "" : "s")} move from {c.Metal} to {c.NonMetal}";
            }
            else
            {
                var c = NowCovalent; bool whole = Solved; double d = 1.45;
                int[] where = c.Count == 1 ? new[] { 1 } : c.Count == 2 ? new[] { 3, 1 } : c.Count == 3 ? new[] { 3, 1, 2 } : new[] { 3, 1, 0, 2 };
                atoms[0].Text = c.Centre; atoms[0].To(0, 0.2); atoms[0].Colour = "0F172A";
                for (int i = 0; i < c.Count; i++)
                {
                    var (dx, dy) = Sides[where[i]]; double ox = dx * d, oy = 0.2 + dy * d; atoms[i + 1].Text = c.Outer; atoms[i + 1].To(ox, oy); atoms[i + 1].Colour = "0F172A";
                    if (!whole) continue;
                    for (int k = 0; k < c.Order; k++)
                    {
                        double off = (k - (c.Order - 1) / 2.0) * 0.22, mxp = dx * d / 2, myp = 0.2 + dy * d / 2;
                        Mark(Cross, mxp - dx * 0.11 + dy * off, myp - dy * 0.11 + dx * off, Red); Mark(Dot, mxp + dx * 0.11 + dy * off, myp + dy * 0.11 + dx * off, Blue);
                    }
                    var outerSides = new[] { 0, 1, 2, 3 }.Where(s => s != (where[i] + 2) % 4).OrderBy(s => s == where[i] ? 0 : 1).ToList();
                    int ol = OuterLone(c); Around(ox, oy, 2 * ol, Dot, Blue, outerSides.Take(ol).ToList(), c.Outer.Length > 1 ? 0.55 : 0.45);
                }
                if (whole) { var free = new[] { 0, 2, 3, 1 }.Where(s => !where.Take(c.Count).Contains(s)).Take(Lone(c)).ToList(); Around(0, 0.2, 2 * Lone(c), Cross, Red, free, c.Centre.Length > 1 ? 0.55 : 0.45); }
                else
                {
                    Around(0, 0.2, Valence[c.Centre], Cross, Red, new[] { 0, 1, 2, 3 }, c.Centre.Length > 1 ? 0.55 : 0.45);
                    for (int i = 0; i < c.Count; i++) { var (dx, dy) = Sides[where[i]]; Around(dx * d, 0.2 + dy * d, Valence[c.Outer], Dot, Blue, new[] { 0, 1, 2, 3 }, c.Outer.Length > 1 ? 0.55 : 0.45); }
                }
                caption.Text = whole ? $"{c.Formula}: {c.Count * c.Order} shared pair{(c.Count * c.Order == 1 ? "" : "s")}, {Lone(c)} lone pair{(Lone(c) == 1 ? "" : "s")} on {c.Centre}" : "× from " + c.Centre + ", ● from " + c.Outer;
            }
            for (int i = used; i < marks.Count; i++) marks[i].Visible = false;
        }

        protected override Cell[] Measure()
        {
            if (!Solved) { Message = "Finish the steps first."; return null; }
            string name = kind.Index == 0 ? NowIonic.Formula : NowCovalent.Formula;
            if (Table.Rows.Any(r => r[0].Text == name)) { Message = "This compound is recorded already. Choose another."; return null; }
            string result = kind.Index == 0 ? $"{NowIonic.Metal}{Sup(Valence[NowIonic.Metal])} and {NowIonic.NonMetal}{Sup(-(8 - Valence[NowIonic.NonMetal]))}" : $"{NowCovalent.Count * NowCovalent.Order} shared, {Lone(NowCovalent)} lone";
            return new Cell[] { name, kind.Index == 0 ? "Ionic" : "Covalent", result };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "A covalent bond in words", Marks = 2, Ask = "Which statement defines a covalent bond?",
                Options = new[] { "The sharing of at least one pair of electrons between two atoms", "The transfer of electrons from a metal to a non-metal", "The attraction between positive ions and a sea of electrons", "The attraction between oppositely charged ions" },
                Why = "In a covalent bond two non-metal atoms share a pair of electrons, one electron from each (or both from one atom).",
                Slips = { new Slip { Option = 1, Code = "transfer", Help = "That is how ions form." }, new Slip { Option = 3, Code = "ionic", Help = "That is an ionic bond." } }
            });
            Questions.Add(new Question
            {
                Concept = "An ionic bond in words", Marks = 2, Ask = "Which statement describes an ionic bond?",
                Options = new[] { "The attraction between oppositely charged ions formed by the transfer of electrons", "The sharing of a pair of electrons", "The attraction between molecules", "Two metal atoms sharing their valence electrons" },
                Why = "A metal gives electrons to a non-metal. The positive and negative ions then attract each other.",
                Slips = { new Slip { Option = 1, Code = "covalent", Help = "That is a covalent bond." } }
            });
            Questions.Add(new Question
            {
                Concept = "A formula from the valencies", Marks = 2, Ask = "What is the formula of aluminium oxide?",
                Options = new[] { "Al₂O₃", "AlO", "Al₃O₂", "AlO₃" },
                Why = "Al forms Al³⁺ and O forms O²⁻. Two Al³⁺ (+6) and three O²⁻ (−6) cancel.",
                Slips = { new Slip { Option = 2, Code = "swapped", Help = "Swap the valencies across: Al gets O's 2, O gets Al's 3." }, new Slip { Option = 1, Code = "one-to-one", Help = "+3 and −2 don't cancel one to one." } }
            });
            Questions.Add(new Question
            {
                Concept = "Naming an ionic compound", Marks = 1, Ask = "What is the name of MgCl₂?",
                Options = new[] { "Magnesium chloride", "Magnesium chlorine", "Magnesium dichloride", "Manganese chloride" },
                Why = "The metal keeps its name and the non-metal ends in -ide. The formula already shows how many of each.",
                Slips = { new Slip { Option = 1, Code = "ide", Help = "The non-metal ion ends in -ide." }, new Slip { Option = 3, Code = "symbol", Help = "Mg is magnesium; Mn is manganese." } }
            });
            Questions.Add(new Question
            {
                Concept = "Lone pairs in ammonia", Marks = 2, Ask = "How many lone pairs does the nitrogen atom in NH₃ have?",
                Options = new[] { "1", "0", "2", "3" },
                Why = "N has 5 valence electrons. It uses 3 in bonds with the H atoms, and the other 2 make one lone pair.",
                Slips = { new Slip { Option = 2, Code = "electrons-not-pairs", Help = "Two electrons make one pair." }, new Slip { Option = 3, Code = "bonds", Help = "That is the number of bonding pairs." } }
            });
        }
    }
}
