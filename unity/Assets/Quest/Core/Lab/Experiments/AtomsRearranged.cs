using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, chemical reactions: the same atoms, joined in new ways. Reactants, products and no atom lost; then chemical or physical change. About 8 % of
    /// the June papers of 2023 to 2025 (see docs/natural-sciences-grade-8-plan.md). The word equations come first: this grade does not balance equations.
    /// </summary>
    public class AtomsRearranged : Experiment, IGrade8
    {
        public class Reaction { public string Name, From, To, Say; public string[] Left, Right; public string[] Names; }
        /// <summary>A particle is a list of atoms: element, x and y. The same atoms stand on the left and on the right.</summary>
        public static readonly Reaction[] All =
        {
            new Reaction { Name = "Burn carbon", From = "carbon + oxygen", To = "carbon dioxide", Names = new[] { "carbon", "oxygen", "carbon dioxide" }, Left = new[] { "C -3 0", "O 1.6 0|O 2.4 0" }, Right = new[] { "C 0 0|O -0.82 0|O 0.82 0" }, Say = "One carbon atom joins with two oxygen atoms." },
            new Reaction { Name = "Hydrogen and oxygen", From = "hydrogen + oxygen", To = "water", Names = new[] { "hydrogen", "oxygen", "water" }, Left = new[] { "H -3.27 0.9|H -2.73 0.9", "H -3.27 -0.9|H -2.73 -0.9", "O 1.6 0|O 2.4 0" }, Right = new[] { "O -1.9 0.15|H -2.45 -0.28|H -1.35 -0.28", "O 1.9 0.15|H 1.35 -0.28|H 2.45 -0.28" }, Say = "The two oxygen atoms let go of each other. Each joins with two hydrogen atoms." },
            new Reaction { Name = "Iron and sulfur", From = "iron + sulfur", To = "iron sulfide", Names = new[] { "iron", "sulfur", "iron sulfide" }, Left = new[] { "Fe -3.2 0.9", "Fe -3.2 -0.9", "S 2 0.9", "S 2 -0.9" }, Right = new[] { "Fe -0.44 0.9|S 0.44 0.9", "Fe -0.44 -0.9|S 0.44 -0.9" }, Say = "Each iron atom joins with one sulfur atom. The magnet no longer pulls the iron out." },
            new Reaction { Name = "Break down copper chloride", From = "copper chloride", To = "copper + chlorine", Names = new[] { "copper", "chlorine", "copper chloride" }, Left = new[] { "Cu 0 0|Cl -0.9 0|Cl 0.9 0" }, Right = new[] { "Cu -2.6 0", "Cl 1.6 0|Cl 2.46 0" }, Say = "An electric current breaks the compound into its elements." }
        };
        static readonly Dictionary<string, (string name, string colour, double size)> Atoms = new Dictionary<string, (string, string, double)>
        { ["H"] = ("hydrogen", "CBD5E1", 0.34), ["O"] = ("oxygen", "DC2626", 0.5), ["C"] = ("carbon", "334155", 0.52), ["Fe"] = ("iron", "B45309", 0.58), ["S"] = ("sulfur", "FACC15", 0.52), ["Cu"] = ("copper", "EA580C", 0.58), ["Cl"] = ("chlorine", "84CC16", 0.54) };
        public static readonly string[] Kinds = { "Watch the atoms", "Explain the reaction", "Chemical or physical?" };
        /// <summary>A change, whether it is chemical, and how you can tell.</summary>
        public static readonly (string what, bool chemical, string why)[] Changes =
        {
            ("Ice melts in a glass", false, "it is still water: only the state changes."), ("Wood burns in a fire", true, "ash and gases form, and heat is given off."), ("An iron gate rusts", true, "rust is a new, brown substance."), ("Sugar dissolves in tea", false, "the sugar is still there: you can taste it."),
            ("Bread is baked from dough", true, "new substances and gas form, and you can't get the dough back."), ("Water boils in a kettle", false, "steam is still water, in another state."), ("Milk turns sour", true, "a new, sour substance forms."), ("A glass breaks", false, "every piece is still glass."),
            ("Vinegar fizzes on baking soda", true, "a new gas forms, and you see its bubbles."), ("Candle wax melts", false, "it is still wax: it becomes solid again when it cools."), ("Candle wax burns at the wick", true, "the wax and oxygen become new gases, and heat and light are given off."), ("Iron filings are mixed with sand", false, "nothing new forms: a magnet pulls the iron out again.")
        };

        AtpForcesBoard board; LabChoice kind, which; LabButton go, back; Grade8Trail trail; Sign title, words, count; Shape bonds, bonds2; double done; bool react; int now, change = -1, round;
        public Grade8Trail Trail => trail; public Reaction Now => All[now]; int Mode => kind.Index; public double Done => done;

        public override string Id => "atoms-rearranged";
        public override string Title => "Chemical reactions: the same atoms, joined in new ways";
        public override string Topic => "Chemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Show that a chemical reaction makes new substances, while no atom is made or lost.";
        public override string[] Method => new[] { "Choose a reaction and count the atoms of each kind.", "Let it react. Watch which atoms let go of each other, and which join.", "Count the atoms again and compare.", "Choose Explain the reaction, and name the reactants and the products.", "Then decide whether everyday changes are chemical or physical." };
        public override string[] Safety => new[] { "Hydrogen and oxygen explode when they react. Only your teacher may show it, with very little gas.", "Heated iron and sulfur give off a choking gas. Work near an open window." };
        public override string Model => "Only a few atoms are drawn. In a real spoon of carbon there are more atoms than you could ever count. Iron sulfide and copper chloride are really large, regular crystals, not small separate particles.";

        static List<(string e, V3 at, int of)> Read(string[] parts)
        {
            var l = new List<(string, V3, int)>(); for (int k = 0; k < parts.Length; k++) foreach (var a in parts[k].Split('|')) { var w = a.Split(' '); double N(string t) => double.Parse(t, System.Globalization.CultureInfo.InvariantCulture); l.Add((w[0], new V3(N(w[1]) * 1.25, N(w[2]) * 1.15, 0), k)); } return l;
        }
        public static (string e, int n)[] Count(string[] parts) => Read(parts).GroupBy(a => a.e).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => (g.Key, g.Count())).ToArray();

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); title = board.Words("", 0, 3.15, 0.4); words = board.Words("", 0, -2.45, 0.44, "1D4ED8"); count = board.Words("", 0, -3.2, 0.32, "475569"); var pen = new Grade8Ink(Scene, board); bonds = pen.New("94A3B8", 0.03); bonds2 = pen.New("94A3B8", 0.03);
            kind = Choice("kind", "What to do", Kinds, () => { react = false; done = 0; if (Mode == 0) Look(); else New(); }); which = Choice("which", "Reaction", All.Select(r => r.Name).ToArray(), Look); which.Visible = () => Mode == 0;
            go = Button("react", "Let it react", () => { react = true; Message = Now.Say + " No atom is made and none is lost."; }, true); go.Visible = () => Mode == 0 && !react; back = Button("before", "Show it before the reaction", Look); back.Visible = () => Mode == 0 && react;
            trail = new Grade8Trail(this, Random, () => Mode > 0, "Next one", New) { Ending = () => Mode == 1 ? "The same atoms, in new particles." : "" };
            Read("Now", () => Mode == 2 ? "–" : done < 0.5 ? "Before" : "After"); Look(); Ask();
        }
        void Look() { now = which.Index; react = false; done = 0; Message = $"Before the reaction: {Now.From}. Count the atoms of each kind."; }

        public void New() { if (Mode == 1) Make(round++ % All.Length); else { int old = change; while (change == old) change = Random.Next(Changes.Length); Judge(change); } }
        public void Make(int r)
        {
            now = r; react = false; done = 0; trail.Clear(); var x = Now; bool apart = r == 3; string Low(string s) => char.ToUpperInvariant(s[0]) + s.Substring(1);
            trail.Add("These are the substances before the reaction. What do we call them, and which are they?", $"the reactants: {x.From}.", $"Reactants: {x.From}", ($"Products: {x.From}", "The products are what you get at the end."), ($"Reactants: {x.To}", $"Look at the particles. This is before the reaction."));
            trail.Add("What happens to the atoms during the reaction?", "the atoms are rearranged: they let go and join in new ways.", "They let go of each other and join in new ways", ("They change into other kinds of atoms", "Count them: an atom of one element stays an atom of that element."), ("Some of them disappear", "Count them before and after. Is one missing?")).Then = () => react = true;
            trail.Add("What is the product now?", $"{x.From} → {x.To}.", Low(x.To), (Low(x.From), "That was there before the reaction."), (apart ? "A mixture of copper chloride and water" : $"A mixture of {x.From.Replace(" + ", " and ")}", apart ? "Look at the particles: the copper is no longer joined to the chlorine." : "Look at the particles: the atoms are joined now."));
            trail.AddOrder("Compare the number of atoms before and after.", "the number of each kind of atom stays the same.", new[] { "More atoms after", "Fewer atoms after", "The same number" }, 2, "Read the counts at the bottom of the board.");
            trail.Add(apart ? "Is copper chloride an element, a compound or a mixture?" : $"Is {x.To} an element, a compound or a mixture?", "different atoms are joined together: a compound.", "A compound", ("An element", "It has more than one kind of atom."), ("A mixture", "Its different atoms are joined together."));
            trail.Start();
        }
        public void Judge(int k)
        {
            change = k; var c = Changes[k]; trail.Clear();
            trail.AddOrder($"{c.what}. Is this a chemical or a physical change?", c.chemical ? "a chemical change." : "a physical change.", new[] { "Chemical change", "Physical change" }, c.chemical ? 0 : 1, c.chemical ? "Ask whether a new substance forms." : "Ask whether it is still the same substance.");
            string why = char.ToUpperInvariant(c.why[0]) + c.why.Substring(1).TrimEnd('.');
            var no = Changes.Where(o => o.chemical != c.chemical).OrderBy(_ => Random.Next()).First(); trail.Add("How can you tell?", c.why, why, c.chemical ? ("It changes only its state or its shape", "Something new forms here. What is it?") : ("New substances form", "Is anything there that was not there before?"), ("The particles get larger", "Particles never change their size."));
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); done = react ? Math.Min(1, done + dt * 0.55) : 0; Scene.Dots.Clear(); bool sort = Mode == 2; bonds.Visible = bonds2.Visible = !sort; count.Visible = !sort;
            if (sort) { var c = Changes[change]; title.Text = "Chemical or physical change?"; words.Text = c.what; words.At = board.At(0, 0.6, 0.05); words.Size = 0.55; if (trail.Done > 0) { count.Visible = true; count.Text = c.chemical ? "Chemical: a new substance forms" : "Physical: it is still the same substance"; count.At = board.At(0, -0.6, 0.05); } return; }
            words.At = board.At(0, -2.45, 0.05); words.Size = 0.44; count.At = board.At(0, -3.2, 0.05); var a = Read(Now.Left); var b = Read(Now.Right); double s = done * done * (3 - 2 * done); title.Text = s < 0.5 ? "Before the reaction" : "After the reaction"; bool name = Mode == 0 || trail.Done > 2; words.Text = s < 0.5 ? (Mode == 0 || trail.Done > 0 ? Now.From : "?") : name ? $"{Now.From} → {Now.To}" : $"{Now.From} → ?";
            count.Text = string.Join(", ", Count(Now.Left).Select(c => $"{c.n} {Atoms[c.e].name} atom{(c.n == 1 ? "" : "s")}")); var taken = new HashSet<int>();
            foreach (var p in a)
            {
                int j = Enumerable.Range(0, b.Count).First(k => b[k].e == p.e && !taken.Contains(k)); taken.Add(j); var q = b[j].at; double lift = 1.1 * Math.Sin(Math.PI * s) * (j % 2 == 0 ? 1 : -1) * (p.at - q).Length / 4; var at = p.at + (q - p.at) * s + new V3(0, lift + 0.4, 0); Scene.Dots.Add(new Dot { At = board.At(at.X, at.Y, 0.55), Size = Atoms[p.e].size, Alpha = 1, Colour = Atoms[p.e].colour });
            }
            // a pale outline round each particle that is joined: it goes when the atoms let go, and comes when they join
            void Hold(Shape sh, List<(string e, V3 at, int of)> l, bool on) { sh.Visible = on; if (!on) return; var e = new List<(V3, V3)>(); foreach (var g in l.GroupBy(z => z.of)) { double x0 = g.Min(z => z.at.X - Atoms[z.e].size) - 0.2, x1 = g.Max(z => z.at.X + Atoms[z.e].size) + 0.2, y0 = g.Min(z => z.at.Y - Atoms[z.e].size) + 0.2, y1 = g.Max(z => z.at.Y + Atoms[z.e].size) + 0.6; e.AddRange(Box(x0, y0, x1, y1)); } Draw(sh, e, 0.045); }
            Hold(bonds, a, s < 0.02); Hold(bonds2, b, s > 0.98);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Reactants and products", Marks = 3, Ask = "Iron reacts with sulfur to form iron sulfide. Complete the table.",
                Gaps = new Gaps { Heads = new[] { "Substance", "It is a" }, Rows = new[] { "Iron | [0]", "Sulfur | [1]", "Iron sulfide | [2]" }, All = new[] { new Gap("reactant", "product") { Help = "Was it there before the reaction?" }, new Gap("reactant", "product") { Help = "Was it there before the reaction?" }, new Gap("product", "reactant") { Help = "Was it there before the reaction?" } } }, Why = "Reactants are there before the reaction. Products form during it."
            });
            Questions.Add(new Question
            {
                Concept = "What happens to the atoms", Marks = 2, Ask = "What happens to the atoms in a chemical reaction?", Options = new[] { "They are rearranged: none is made and none is lost", "New atoms are made for the product", "Some atoms are destroyed by the heat", "They change into atoms of other elements" }, Why = "That is why the mass of the products is equal to the mass of the reactants.",
                Slips = { new Slip { Option = 1, Code = "atoms-made", Help = "Count the atoms before and after." }, new Slip { Option = 3, Code = "atoms-change", Help = "The colours of the balls stayed the same." } }
            });
            Questions.Add(new Question
            {
                Concept = "Word equation", Marks = 2, Ask = "Magnesium burns in oxygen and forms magnesium oxide. Which word equation is right?", Options = new[] { "magnesium + oxygen → magnesium oxide", "magnesium oxide → magnesium + oxygen", "magnesium → oxygen + magnesium oxide", "magnesium + magnesium oxide → oxygen" }, Why = "The reactants stand on the left of the arrow, and the product on the right.",
                Slips = { new Slip { Option = 1, Code = "reversed", Help = "The arrow points to what forms." } }
            });
            Questions.Add(new Question
            {
                Concept = "Signs of a reaction", Marks = 2, Ask = "Which one shows that a chemical reaction took place?", Options = new[] { "A gas with a new smell forms and the mixture gets hot", "A solid is crushed to a powder", "Salt dissolves in water", "Water becomes ice" }, Why = "A new substance, a new colour or smell, gas bubbles, and heat or light are signs of a reaction.",
                Slips = { new Slip { Option = 2, Code = "dissolving", Help = "The salt is still salt: let the water evaporate and you have it back." }, new Slip { Option = 3, Code = "state-change", Help = "Ice and water are the same substance." } }
            });
        }
    }
}
