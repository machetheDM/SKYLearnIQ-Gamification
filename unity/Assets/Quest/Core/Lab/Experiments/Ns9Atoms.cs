using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>The atoms and the simple pictures of substances that the Grade 9 Matter activities share.</summary>
    public static class Ns9Atoms
    {
        /// <summary>The first 20 elements, and the ones of the same row that Grade 9 needs, with row and column in the table.</summary>
        public class Element { public string Symbol, Name; public int Number, Row, Column; public char Kind; }
        static Element E(int n, string s, string name, int row, int column, char kind) => new Element { Number = n, Symbol = s, Name = name, Row = row, Column = column, Kind = kind };
        public static readonly Element[] Table =
        {
            E(1, "H", "Hydrogen", 1, 1, 'n'), E(2, "He", "Helium", 1, 18, 'n'), E(3, "Li", "Lithium", 2, 1, 'm'), E(4, "Be", "Beryllium", 2, 2, 'm'), E(5, "B", "Boron", 2, 13, 's'), E(6, "C", "Carbon", 2, 14, 'n'), E(7, "N", "Nitrogen", 2, 15, 'n'), E(8, "O", "Oxygen", 2, 16, 'n'), E(9, "F", "Fluorine", 2, 17, 'n'), E(10, "Ne", "Neon", 2, 18, 'n'),
            E(11, "Na", "Sodium", 3, 1, 'm'), E(12, "Mg", "Magnesium", 3, 2, 'm'), E(13, "Al", "Aluminium", 3, 13, 'm'), E(14, "Si", "Silicon", 3, 14, 's'), E(15, "P", "Phosphorus", 3, 15, 'n'), E(16, "S", "Sulphur", 3, 16, 'n'), E(17, "Cl", "Chlorine", 3, 17, 'n'), E(18, "Ar", "Argon", 3, 18, 'n'), E(19, "K", "Potassium", 4, 1, 'm'), E(20, "Ca", "Calcium", 4, 2, 'm'),
            E(26, "Fe", "Iron", 4, 8, 'm'), E(29, "Cu", "Copper", 4, 11, 'm'), E(30, "Zn", "Zinc", 4, 12, 'm')
        };
        public static Element Of(string symbol) => Table.First(e => e.Symbol == symbol);
        public static string Kind(Element e) => e.Kind == 'm' ? "metal" : e.Kind == 's' ? "semi-metal" : "non-metal";
        static readonly Dictionary<string, (string colour, double r)> Look = new Dictionary<string, (string, double)> { ["H"] = ("F8FAFC", 0.2), ["O"] = ("EF4444", 0.28), ["C"] = ("334155", 0.29), ["S"] = ("FACC15", 0.35), ["Mg"] = ("A3B18A", 0.36), ["Fe"] = ("B45309", 0.36), ["Cl"] = ("22C55E", 0.34), ["Na"] = ("8B5CF6", 0.36), ["Cu"] = ("E07A3F", 0.35), ["Ca"] = ("94A3B8", 0.4) };
        public static string Colour(string symbol) => Look[symbol].colour; public static double Radius(string symbol) => Look[symbol].r;
        /// <summary>Where the atoms of one unit lie, in the order of the formula.</summary>
        static readonly Dictionary<string, (string e, double x, double y)[]> Units = new Dictionary<string, (string, double, double)[]>
        {
            ["O₂"] = new[] { ("O", -0.24, 0.0), ("O", 0.24, 0.0) }, ["H₂"] = new[] { ("H", -0.17, 0.0), ("H", 0.17, 0.0) }, ["Cl₂"] = new[] { ("Cl", -0.3, 0.0), ("Cl", 0.3, 0.0) }, ["Mg"] = new[] { ("Mg", 0.0, 0.0) }, ["Fe"] = new[] { ("Fe", 0.0, 0.0) }, ["C"] = new[] { ("C", 0.0, 0.0) }, ["S"] = new[] { ("S", 0.0, 0.0) },
            ["H₂O"] = new[] { ("H", -0.34, -0.2), ("H", 0.34, -0.2), ("O", 0.0, 0.05) }, ["CO₂"] = new[] { ("C", 0.0, 0.0), ("O", -0.48, 0.0), ("O", 0.48, 0.0) }, ["CO"] = new[] { ("C", -0.24, 0.0), ("O", 0.26, 0.0) }, ["SO₂"] = new[] { ("S", 0.0, 0.1), ("O", -0.44, -0.16), ("O", 0.44, -0.16) },
            ["MgO"] = new[] { ("Mg", -0.28, 0.0), ("O", 0.32, 0.0) }, ["CuO"] = new[] { ("Cu", -0.28, 0.0), ("O", 0.32, 0.0) }, ["CaO"] = new[] { ("Ca", -0.3, 0.0), ("O", 0.34, 0.0) }, ["Fe₂O₃"] = new[] { ("Fe", -0.44, 0.13), ("Fe", 0.44, 0.13), ("O", -0.88, -0.2), ("O", 0.0, -0.2), ("O", 0.88, -0.2) },
            ["HCl"] = new[] { ("H", -0.34, 0.0), ("Cl", 0.14, 0.0) }, ["NaCl"] = new[] { ("Na", -0.34, 0.0), ("Cl", 0.34, 0.0) }, ["MgCl₂"] = new[] { ("Mg", 0.0, 0.0), ("Cl", -0.66, 0.0), ("Cl", 0.66, 0.0) },
            ["CaCO₃"] = new[] { ("Ca", -0.78, 0.0), ("C", 0.2, 0.0), ("O", -0.22, 0.24), ("O", 0.62, 0.24), ("O", 0.2, -0.46) }, ["NaHCO₃"] = new[] { ("Na", -0.86, 0.0), ("H", 1.0, 0.1), ("C", 0.2, 0.0), ("O", -0.22, 0.24), ("O", 0.64, 0.24), ("O", 0.2, -0.46) }, ["H₂SO₄"] = new[] { ("H", -0.85, 0.3), ("H", 0.85, 0.3), ("S", 0.0, 0.0), ("O", -0.45, 0.28), ("O", 0.45, 0.28), ("O", -0.34, -0.42), ("O", 0.34, -0.42) }
        };
        public static (string e, double x, double y)[] Unit(string formula) => Units[formula];
        public static string[] Elements(IEnumerable<string> formulas) => formulas.SelectMany(f => Units[f].Select(a => a.e)).Distinct().ToArray();
        public static int Count(string formula, string element) => Units[formula].Count(a => a.e == element);
        /// <summary>Draws one unit as balls.</summary>
        public static void Draw(Scene scene, string formula, V3 at, double scale = 1, double alpha = 1)
        { foreach (var (e, x, y) in Units[formula]) Ball(scene, e, at + new V3(x * scale, y * scale, e == "O" ? -0.02 : 0), scale, alpha); }
        public static void Ball(Scene scene, string element, V3 at, double scale = 1, double alpha = 1) => scene.Dots.Add(new Dot { At = at, Size = Radius(element) * scale, Alpha = alpha, Colour = Colour(element) });
    }

    /// <summary>
    /// Grade 9, atoms, elements and compounds (14 % and 11 % of the Term 2 marks, see docs/natural-sciences-grade-9-plan.md). Three jobs:
    /// find an element in the Periodic Table, build a compound from its name by choosing how many atoms of each, and read a formula.
    /// </summary>
    public class Ns9Formulae : Experiment, IGrade9
    {
        public class Compound { public string Formula, Name, A, B, Hint; public int Na, Nb; }
        static Compound K(string formula, string name, string a, int na, string b, int nb, string hint) => new Compound { Formula = formula, Name = name, A = a, B = b, Na = na, Nb = nb, Hint = hint };
        public static readonly Compound[] Compounds =
        {
            K("H₂O", "Water", "H", 2, "O", 1, "In water, two hydrogen atoms share one oxygen atom."), K("CO₂", "Carbon dioxide", "C", 1, "O", 2, "'Di' means two: two oxygen atoms."), K("CO", "Carbon monoxide", "C", 1, "O", 1, "'Mono' means one: one oxygen atom."), K("SO₂", "Sulphur dioxide", "S", 1, "O", 2, "'Di' means two: two oxygen atoms."),
            K("MgO", "Magnesium oxide", "Mg", 1, "O", 1, "One magnesium atom joins with one oxygen atom."), K("Fe₂O₃", "Iron oxide (rust)", "Fe", 2, "O", 3, "Two iron atoms join with three oxygen atoms."), K("NaCl", "Sodium chloride (table salt)", "Na", 1, "Cl", 1, "One sodium atom joins with one chlorine atom."), K("MgCl₂", "Magnesium chloride", "Mg", 1, "Cl", 2, "One magnesium atom joins with two chlorine atoms."), K("HCl", "Hydrogen chloride", "H", 1, "Cl", 1, "One hydrogen atom joins with one chlorine atom.")
        };
        static readonly string[] Jobs = { "Find the element", "Build a compound", "Read a formula" };
        LabChoice job; LabSlider a, b; Ns9Steps steps; readonly Dictionary<string, Shape> rims = new Dictionary<string, Shape>(); Sign formula, name; int[] order; int at, built, solved; bool right, big; string show = ""; double snap;

        public override string Id => "ns9-formulae";
        public override string Title => "From atoms to formulae";
        public override string Topic => "Compounds";
        public override string Subject => "Matter";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Find elements in the Periodic Table, build compounds from their names, and read what a formula says.";
        public override string[] Method => new[] { "Find the element: match the symbol, the name and the place in the table.", "Build a compound: choose how many atoms of each element, and watch the formula change.", "Read a formula: count the atoms.", "Say each name aloud: a compound of two elements usually ends in -ide." };
        public override string Model => "Real atoms have no colour, and they are far too small to see. Solids such as magnesium oxide and table salt are large blocks with these numbers of atoms, not separate pairs. The table shows only the elements that Grade 9 needs, and its empty middle part is narrower than in the full table.";
        public override string[] DataSheet => new[] { "The small number after a symbol counts the atoms of that element in one unit", "A large number in front counts the units", "Metals are on the left of the table and non-metals on the right" };
        public Ns9Steps Steps => steps; public Compound Now => Compounds[order[at]]; public int Built => built; public int Solved => solved;

        /// <summary>The empty middle of the table is narrower than in a real one, so that the symbols stay large on a phone.</summary>
        static V3 Cell(Ns9Atoms.Element e) { double c = e.Column <= 2 ? e.Column - 1 : e.Column == 8 ? 2.35 : e.Column <= 12 ? e.Column - 7.65 : e.Column - 7.3; return new V3(-5.85 + 1.09 * c, 6.5 - 1.02 * (e.Row - 1), 0); }
        protected override void Build()
        {
            Scene.Room = ""; foreach (var e in Ns9Atoms.Table) { var c = Cell(e); var rim = Scene.Shape("94A3B8", 1, true).Panel(1.06, 0.99); rim.At = c + new V3(0, 0, 0.03); rims[e.Symbol] = rim; var p = Scene.Shape(e.Kind == 'm' ? "BFDBFE" : e.Kind == 's' ? "DDD6FE" : "FDE68A", 1, true).Panel(0.96, 0.89); p.At = c; var s = Scene.Label(e.Symbol, c.X, c.Y, -0.05, 0.48); s.Floats = false; }
            foreach (var (text, x, colour) in new[] { ("Metals", -2.9, "1D4ED8"), ("Semi-metals", 0.2, "6D28D9"), ("Non-metals", 3.3, "A16207") }) { var s = Scene.Label(text, x, 6.5, -0.05, 0.4, colour); s.Floats = false; }
            formula = Scene.Label("", 0, 0.1, -0.5, 0.5, "7C2D12"); name = Scene.Label("", 0, 2.5, -0.5, 0.36);
            order = Enumerable.Range(0, Compounds.Length).OrderBy(_ => Random.Next()).ToArray(); job = Choice("job", "What to do", Jobs, Open);
            a = Slider("a", "", 0, 4, 1, 0); b = Slider("b", "", 0, 4, 1, 0); a.Visible = b.Visible = () => job.Index == 1 && !right; steps = new Ns9Steps(this, Random) { Open = () => job.Index != 1, End = () => { solved++; show = job.Index == 2 ? show : ""; return steps.Went; } };
            Button("build", "Check my compound", CheckIt, true).Visible = () => job.Index == 1 && !right; Button("next", "Next", Next, true).Visible = () => job.Index == 1 ? right : steps.Finished; Open(); Ask();
        }
        void Next() { if (job.Index == 1) { at = (at + 1) % order.Length; } Open(); }

        void Open()
        {
            right = false; show = ""; snap = 0; big = false;
            if (job.Index == 1) { var k = Now; a.Value = b.Value = 1; if (k.Na == 1 && k.Nb == 1) a.Value = 2; a.Label = $"Atoms of {Ns9Draw.Low(Ns9Atoms.Of(k.A).Name)} ({k.A})"; b.Label = $"Atoms of {Ns9Draw.Low(Ns9Atoms.Of(k.B).Name)} ({k.B})"; Message = $"Build {Ns9Draw.Low(k.Name)}. How many atoms of each element are in one unit?"; return; }
            if (job.Index == 0)
            {
                var pool = new[] { "Na", "K", "Fe", "Cu", "Mg", "Cl", "S", "O", "C", "Ca", "N", "H" }.OrderBy(_ => Random.Next()).Take(5).Select(Ns9Atoms.Of).ToArray();
                steps.Begin(pool.SelectMany((e, i) =>
                {
                    string[] near = { "Na|Nitrogen|Sulphur", "K|Calcium|Krypton", "Fe|Fluorine|Lead", "Cu|Carbon|Cobalt", "Mg|Manganese|Mercury", "Cl|Calcium|Carbon", "S|Sodium|Silver", "O|Gold|Ozone", "C|Copper|Calcium", "Ca|Carbon|Cadmium", "N|Sodium|Neon", "H|Helium|Mercury" }; var w = near.First(x => x.StartsWith(e.Symbol + "|")).Split('|'); var real = new Dictionary<string, string> { ["Nitrogen"] = "N", ["Sulphur"] = "S", ["Calcium"] = "Ca", ["Krypton"] = "Kr", ["Fluorine"] = "F", ["Lead"] = "Pb", ["Carbon"] = "C", ["Cobalt"] = "Co", ["Manganese"] = "Mn", ["Mercury"] = "Hg", ["Sodium"] = "Na", ["Silver"] = "Ag", ["Gold"] = "Au", ["Ozone"] = "O₃", ["Copper"] = "Cu", ["Cadmium"] = "Cd", ["Neon"] = "Ne", ["Helium"] = "He" };
                    (string, string) No(string n) => (n, n == "Ozone" ? "Ozone is not an element with its own place. It is a form of this one, O₃." : $"The symbol for {Ns9Draw.Low(n)} is {real[n]}.");
                    string latin = e.Symbol == "Na" ? ". The symbol comes from its Latin name, natrium" : e.Symbol == "K" ? ". The symbol comes from its Latin name, kalium" : e.Symbol == "Fe" ? ". The symbol comes from its Latin name, ferrum" : e.Symbol == "Cu" ? ". The symbol comes from its Latin name, cuprum" : ""; var m = Ns9Steps.Move($"Which element has the symbol {e.Symbol}?", $"{e.Symbol} is {Ns9Draw.Low(e.Name)}, number {e.Number} in the table" + latin, e.Name, No(w[1]), No(w[2])); m.Then = () => show = e.Symbol;
                    if (i > 1) return new[] { m }; string kind = Ns9Atoms.Kind(e); return new[] { m, Ns9Steps.Ordered($"Look at the place of {Ns9Draw.Low(e.Name)} in the table. What is it?", $"{Ns9Draw.Low(e.Name)} is a {kind}", new[] { "A metal", "A non-metal" }, kind == "metal" ? 0 : 1, k => k == 0 ? "Metals are on the left and in the middle, in blue. Find this cell." : "Non-metals are on the right, in yellow, with hydrogen at the top left. Find this cell.") };
                })); return;
            }
            Ns9Move Draw(string f, bool two, Ns9Move m) { var then = m; then.Then = () => { }; shows.Add((f, two)); return m; } shows.Clear(); string N(int n) => Quest.Text.Num(n);
            Ns9Move Ask(string q, string line, int answer, params (int n, string help)[] wrong) => Ns9Steps.Ordered(q, line, wrong.Select(w => w.n).Concat(new[] { answer }).OrderBy(x => x).Select(N).ToArray(), wrong.Count(w => w.n < answer), i => wrong.OrderBy(w => w.n).ElementAt(i > wrong.Count(w => w.n < answer) ? i - 1 : i).help);
            steps.Begin(new[]
            {
                Draw("H₂O", false, Ns9Steps.Move("What does the small 2 in H₂O say?", "the small 2 stands after H, so it counts hydrogen atoms", "There are two hydrogen atoms", ("There are two oxygen atoms", "The small number belongs to the symbol in front of it."), ("There are two units of water", "Then the 2 would be large and in front: 2H₂O."))),
                Draw("SO₂", false, Ask("How many atoms are there in one unit of SO₂?", "one sulphur atom and two oxygen atoms make 3", 3, (2, "The 2 counts only the oxygen atoms. Add the sulphur atom."), (4, "Only the O has the small 2, not the S."))),
                Draw("CaCO₃", false, Ask("How many atoms are there in one unit of CaCO₃?", "one calcium, one carbon and three oxygen atoms make 5", 5, (3, "There are three elements, and oxygen has a small 3. Count the atoms."), (6, "Ca is one symbol with two letters, so it is one atom."))),
                Draw("NaHCO₃", false, Ask("How many elements are there in NaHCO₃ (bicarb)?", "sodium, hydrogen, carbon and oxygen: four capital letters, four elements", 4, (3, "Count the capital letters. Each one begins a new element."), (6, "That is the number of atoms. The question is about elements."))),
                Draw("H₂O", true, Ask("How many hydrogen atoms are there in 2H₂O?", "two units with two hydrogen atoms each make 4", 4, (2, "That is one unit. The large 2 says that there are two units."), (3, "Multiply the large number by the small one."))),
                Draw("CO₂", true, Ask("How many oxygen atoms are there in 2CO₂?", "2 × 2 = 4 oxygen atoms", 4, (2, "That is one unit of CO₂."), (6, "That is all the atoms. Count only oxygen.")))
            });
        }
        readonly List<(string f, bool two)> shows = new List<(string, bool)>();

        void CheckIt()
        {
            var k = Now; int x = (int)Math.Round(a.Value), y = (int)Math.Round(b.Value); string A = Ns9Draw.Low(Ns9Atoms.Of(k.A).Name), B = Ns9Draw.Low(Ns9Atoms.Of(k.B).Name);
            if (x == k.Na && y == k.Nb) { right = true; built++; Message = $"Right: {k.Formula}. {k.Hint}"; return; }
            if (x == 0 || y == 0) { Message = $"A compound of {A} and {B} has atoms of both."; return; } if (x * k.Nb == y * k.Na) { Message = $"The ratio is right. Now use the smallest numbers."; return; } Message = (x == k.Na ? $"The number of {k.A} is right. " : y == k.Nb ? $"The number of {k.B} is right. " : "") + k.Hint;
        }
        static string Small(int n) => n <= 1 ? "" : ((char)('₀' + n)).ToString();

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, phone ? 3.4 : 3.3, 0, phone ? 19.2 : 18.6, 0, 2); Scene.Dots.Clear(); int j = job.Index; var lit = new List<string>();
            if (j == 1)
            {
                var k = Now; lit.Add(k.A); lit.Add(k.B); int x = (int)Math.Round(a.Value), y = (int)Math.Round(b.Value); snap = right ? Math.Min(1, snap + dt * 1.5) : 0; formula.Text = right ? k.Formula : x == 0 && y == 0 ? "?" : (x > 0 ? k.A + Small(x) : "") + (y > 0 ? k.B + Small(y) : ""); name.Text = k.Name;
                var unit = Ns9Atoms.Unit(k.Formula); int na = 0, nb = 0; double s = snap * snap * (3 - 2 * snap);
                if (right) foreach (var (e, ux, uy) in unit) { bool first = e == k.A; int i = first ? na++ : nb++; var from = Row(first, i, first ? k.Na : k.Nb); Ns9Atoms.Ball(Scene, e, from + (new V3(ux * 1.7, 1.35 + uy * 1.7, e == "O" ? -0.05 : 0) - from) * s, 1 + 0.7 * s); }
                else { for (int i = 0; i < x; i++) Ns9Atoms.Ball(Scene, k.A, Row(true, i, x)); for (int i = 0; i < y; i++) Ns9Atoms.Ball(Scene, k.B, Row(false, i, y)); }
            }
            else if (j == 2) { int i = Math.Min(steps.Done, shows.Count - 1); var (f, two) = shows[i]; big = two; formula.Text = (two ? "2" : "") + f; name.Text = ""; if (two) { Ns9Atoms.Draw(Scene, f, new V3(-1.6, 1.5, 0), 1.7); Ns9Atoms.Draw(Scene, f, new V3(1.6, 1.5, 0), 1.7); } else Ns9Atoms.Draw(Scene, f, new V3(0, 1.5, 0), 1.9); lit.AddRange(Ns9Atoms.Unit(f).Select(q => q.e)); }
            else { var e = show == "" ? null : Ns9Atoms.Of(show); if (e != null) lit.Add(show); formula.Text = e == null ? "" : e.Symbol; name.Text = e == null ? "" : $"{e.Name}: number {e.Number}, a {Ns9Atoms.Kind(e)}"; }
            formula.At = new V3(0, j == 0 ? 1.2 : 0.0, -0.5); formula.Size = j == 0 ? 1.1 : 0.55; formula.Visible = formula.Text != ""; name.Visible = name.Text != ""; foreach (var r in rims) r.Value.Colour = lit.Contains(r.Key) ? "DC2626" : "CBD5E1";
        }
        static V3 Row(bool first, int i, int n) => new V3((first ? -1.9 : 1.9) + (i - (n - 1) / 2.0) * 0.82, 1.4, 0);

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("Symbols and names", 4, "Complete the table.", "Learn the symbols that come from Latin names: Na, K, Fe and Cu.", new[] { "Element", "Symbol" }, new[] { "Sodium | [0]", "Iron | [1]", "Copper | [2]", "Potassium | [3]" },
                Ns9Ask.Gap("S is sulphur. The Latin name is natrium.", "Na", "S", "So"), Ns9Ask.Gap("The Latin name is ferrum.", "Fe", "I", "Ir"), Ns9Ask.Gap("Co is cobalt. The Latin name is cuprum.", "Cu", "Co", "C"), Ns9Ask.Gap("P is phosphorus. The Latin name is kalium.", "K", "P", "Po")));
            Questions.Add(Ns9Ask.Pick("Names of compounds", 1, "What is the name of MgO?", "The metal keeps its name, and the non-metal ends in -ide.", "Magnesium oxide", ("Manganese oxide", "manganese", "Mn is manganese. Mg is another metal."), ("Magnesium oxygen", "ide", "In a compound the second name ends in -ide."), ("Magnesium dioxide", "di", "'Di' needs two oxygen atoms.")));
            Questions.Add(Ns9Ask.Number("Counting atoms", 1, "How many atoms are there in one unit of Fe₂O₃?", 5, "", new[] { "Two iron atoms and three oxygen atoms", "2 + 3 = 5" }, (2, "elements", "That is the number of elements. Count the atoms."), (6, "product", "Add the small numbers. Don't multiply them.")));
            Questions.Add(Ns9Ask.Pick("Element or compound", 2, "Why is O₂ an element, and CO₂ a compound?", "An element has one kind of atom; a compound has two or more kinds joined together.", "O₂ has one kind of atom, and CO₂ has two kinds joined together", ("O₂ has two atoms, and CO₂ has three", "number", "The number of atoms doesn't decide. Think of the kinds of atoms."), ("O₂ is a gas, and CO₂ is not", "gas", "Both are gases."), ("O₂ is in the air, and CO₂ is not", "air", "Both are in the air.")));
            Questions.Add(Ns9Ask.Pick("Atoms stay the same", 1, "A piece of copper is hammered flat. What happens to its atoms?", "The atoms keep their size and kind. They only move past one another.", "The atoms stay the same, but they lie in another way", ("The atoms become flat too", "flat", "Atoms don't change shape when you hammer the metal."), ("Some atoms disappear", "gone", "The mass stays the same, so no atom is lost."), ("The atoms become another element", "other", "It is still copper.")));
        }
    }

    /// <summary>
    /// Grade 9, chemical reactions: pictures, words, symbols, balance. Writing equations and formulae is 22 % of the Term 2 marks, and the
    /// same six reactions come back every year (see docs/natural-sciences-grade-9-plan.md). The learner names the product, chooses its
    /// formula, and then adds units until each side has the same atoms.
    /// </summary>
    public class Ns9EquationBuilder : Experiment, IGrade9
    {
        public class Reaction { public string Words, Product, Line; public string[] Left, Right; public int[] Balance; public (string, string)[] NotProduct, NotFormula; }
        static Reaction R(string words, string product, string line, string left, string right, string balance, (string, string)[] no, (string, string)[] not) => new Reaction { Words = words, Product = product, Line = line, Left = left.Split(' '), Right = right.Split(' '), Balance = balance.Split(' ').Select(int.Parse).ToArray(), NotProduct = no, NotFormula = not };
        public static readonly Reaction[] Reactions =
        {
            R("magnesium + oxygen", "magnesium oxide", "magnesium burns with a bright white flame", "Mg O₂", "MgO", "2 1 2", new[] { ("magnesium dioxide", "'Di' needs two oxygen atoms for each magnesium atom."), ("magnesium oxygen", "In a compound the second name ends in -ide.") }, new[] { ("MgO₂", "One magnesium atom joins with one oxygen atom."), ("Mg₂O", "One magnesium atom joins with one oxygen atom, not two with one.") }),
            R("carbon + oxygen", "carbon dioxide", "charcoal burns to a gas that we can't see", "C O₂", "CO₂", "1 1 1", new[] { ("carbon oxygen", "In a compound the second name changes. How?"), ("coal", "Coal is what we burn. What is formed?") }, new[] { ("CO", "That is carbon monoxide, with one oxygen atom."), ("C₂O", "'Di' belongs to the oxygen.") }),
            R("sulphur + oxygen", "sulphur dioxide", "sulphur burns with a blue flame to a gas that stings", "S O₂", "SO₂", "1 1 1", new[] { ("sulphur oxygen", "In a compound the second name ends in -ide."), ("sodium dioxide", "Na is sodium. S is sulphur.") }, new[] { ("SO", "'Di' means two oxygen atoms."), ("S₂O", "'Di' belongs to the oxygen.") }),
            R("hydrogen + oxygen", "water", "hydrogen burns with a pop, and drops of water form", "H₂ O₂", "H₂O", "2 1 2", new[] { ("hydrogen gas", "Hydrogen is what burns. What is formed?"), ("carbon dioxide", "There is no carbon here.") }, new[] { ("HO", "Water has two hydrogen atoms for each oxygen atom."), ("HO₂", "The small 2 belongs to the hydrogen.") }),
            R("iron + oxygen", "iron oxide", "this is the red-brown oxide that is in rust", "Fe O₂", "Fe₂O₃", "4 3 2", new[] { ("iron oxygen", "In a compound the second name ends in -ide."), ("steel", "Steel is mostly iron. It is not formed with oxygen.") }, new[] { ("FeO₃", "Two iron atoms join with three oxygen atoms."), ("Fe₃O₂", "The numbers have changed places.") }),
            R("magnesium oxide + hydrochloric acid", "magnesium chloride + water", "metal oxide + acid gives salt + water", "MgO HCl", "MgCl₂ H₂O", "1 2 1 1", new[] { ("magnesium + water", "The magnesium joins with the chlorine of the acid."), ("magnesium chloride + hydrogen", "The oxygen of the oxide joins with the hydrogen of the acid. What do they make?") }, new[] { ("MgCl + H₂O", "One magnesium atom joins with two chlorine atoms."), ("MgCl₂ + H₂", "The oxygen must go somewhere. H₂ is hydrogen gas.") })
        };
        LabChoice which; readonly LabSlider[] n = new LabSlider[4]; Ns9Steps steps; readonly Sign[] words = new Sign[4]; Sign title, plus, plus2; Shape arrow, tray; readonly Sign[] tally = new Sign[4]; readonly Shape[] bars = new Shape[4]; bool balanced; int solved; readonly HashSet<int> seen = new HashSet<int>();

        public override string Id => "ns9-equation-builder";
        public override string Title => "Words, pictures, symbols: build the equation";
        public override string Topic => "Chemical reactions";
        public override string Subject => "Matter";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Write six reactions as equations: in words, in symbols, and balanced, with the same atoms on both sides.";
        public override string[] Method => new[] { "Name the product. That completes the word equation.", "Choose the formula of the product.", "Balance: change the numbers of units until each element has the same number of atoms on both sides.", "Never change a small number to balance: that would be another substance." };
        public override string Model => "Each ball is one atom. In a real reaction there are billions of billions of them, in the same ratio. Solids are drawn as separate units so that you can count them.";
        public override string[] DataSheet => new[] { "No atom is made and no atom is lost in a chemical reaction", "Oxygen gas is O₂, and hydrogen gas is H₂: these atoms go in pairs" };
        public Reaction Now => Reactions[which.Index]; public Ns9Steps Steps => steps; public bool Balanced => balanced; public int Solved => solved; string[] All => Now.Left.Concat(Now.Right).ToArray();

        protected override void Build()
        {
            Scene.Room = ""; tray = Ns9Draw.Flat(Scene, "FFFFFF", 0.6, (-7.1, 0.75), (-7.1, 6.1), (7.1, 6.1), (7.1, 0.75)); title = Scene.Label("", 0, 6.65, -0.3, 0.34, "7C2D12"); arrow = Scene.Shape("F59E0B", 1, true); plus = Scene.Label("+", 0, 1.35, -0.3, 0.5); plus2 = Scene.Label("+", 0, 1.35, -0.3, 0.5);
            for (int i = 0; i < 4; i++) { words[i] = Scene.Label("", 0, 1.35, -0.3, 0.46); bars[i] = Scene.Shape("DCFCE7", 1, true).Panel(3.2, 0.62); tally[i] = Scene.Label("", 0, 0, -0.1, 0.3); tally[i].Floats = false; }
            which = Choice("which", "Reaction", Reactions.Select(r => char.ToUpper(r.Words[0]) + r.Words.Substring(1)).ToArray(), Open); steps = new Ns9Steps(this, Random) { End = () => Sum() ? Finish() : "Now balance: the same atoms on both sides." };
            for (int i = 0; i < 4; i++) { int k = i; n[i] = Slider("n" + i, "", 1, 4, 1, 1); n[i].Visible = () => steps.Finished && !balanced && k < All.Length; } Button("balance", "Check the balance", Balance, true).Visible = () => steps.Finished && !balanced; Button("next", "Next reaction", () => { which.Index = (which.Index + 1) % Reactions.Length; Open(); }, true).Visible = () => balanced; Open(); Ask();
        }
        string Finish() { balanced = true; solved++; seen.Add(which.Index); return "It is balanced already: the same atoms on both sides." + (seen.Count == Reactions.Length ? " You have done all six." : ""); }

        void Open()
        {
            balanced = false; var r = Now; for (int i = 0; i < 4; i++) { n[i].Value = 1; n[i].Label = i < All.Length ? "Units of " + All[i] : ""; } string f = string.Join(" + ", r.Right);
            steps.Begin(new[] { Ns9Steps.Move("What is formed?", r.Words + " → " + r.Product + ": " + r.Line, r.Product, r.NotProduct), Ns9Steps.Move($"What is the formula for {r.Product}?", $"{r.Product} is {f}", f, r.NotFormula) }, char.ToUpper(r.Words[0]) + r.Words.Substring(1) + " react.");
        }
        int Atoms(string e, bool left) { var a = All; int k = Now.Left.Length, sum = 0; for (int i = 0; i < a.Length; i++) if (i < k == left) sum += (int)Math.Round(n[i].Value) * Ns9Atoms.Count(a[i], e); return sum; }
        bool Sum() => Ns9Atoms.Elements(All).All(e => Atoms(e, true) == Atoms(e, false));
        void Balance()
        {
            var off = Ns9Atoms.Elements(All).FirstOrDefault(e => Atoms(e, true) != Atoms(e, false));
            if (off == null) { var v = All.Select((_, i) => (int)Math.Round(n[i].Value)).ToArray(); if (!v.SequenceEqual(Now.Balance)) { Message = "The atoms are equal on both sides. Now use the smallest whole numbers that work."; return; } balanced = true; solved++; seen.Add(which.Index); Message = "Balanced: " + Symbols() + "." + (seen.Count == Reactions.Length ? " You have done all six." : ""); return; }
            int l = Atoms(off, true), r = Atoms(off, false); string name = Ns9Draw.Low(Ns9Atoms.Of(off).Name); Message = $"Count the {name}: {l} on the left and {r} on the right. Add units on the {(l < r ? "left" : "right")}.";
        }
        string Symbols() { string One(string f, int i) => ((int)Math.Round(n[i].Value) > 1 ? Quest.Text.Num(n[i].Value) : "") + f; int k = Now.Left.Length; return string.Join(" + ", Now.Left.Select((f, i) => One(f, i))) + " → " + string.Join(" + ", Now.Right.Select((f, i) => One(f, i + k))); }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, phone ? 3.25 : 3.1, 0, phone ? 21 : 19.5, 0, 2); var r = Now; int d = steps.Done, k = r.Left.Length; bool two = r.Right.Length == 2; double[] x = { -5.4, -2.3, two ? 2.3 : 3.6, 5.6 };
            title.Text = char.ToUpper(r.Words[0]) + r.Words.Substring(1) + " → " + (d > 0 ? r.Product : "?"); if (drawn != which.Index) { drawn = which.Index; arrow.Arrow(new V3(-0.65, 1.35, 0), new V3(0.75, 1.35, 0), 0.07); } Scene.Dots.Clear();
            for (int i = 0; i < 4; i++)
            {
                bool on = i < All.Length; words[i].Visible = on; if (!on) continue; bool known = i < k || d > 1; int c = (int)Math.Round(n[i].Value); words[i].Text = known ? (c > 1 ? c.ToString() : "") + All[i] : "?"; words[i].At = new V3(x[i], 1.35, -0.3);
                if (known) for (int u = 0; u < c; u++) Ns9Atoms.Draw(Scene, All[i], new V3(x[i], 2.4 + 1.02 * u, 0), 1.12);
            }
            plus.At = new V3(-3.85, 1.35, -0.3); plus2.At = new V3(4.0, 1.35, -0.3); plus2.Visible = two; var el = Ns9Atoms.Elements(All); double span = 3.45;
            for (int i = 0; i < 4; i++) { bool on = d > 1 && i < el.Length; tally[i].Visible = bars[i].Visible = on; if (!on) continue; int a = Atoms(el[i], true), b = Atoms(el[i], false); var at = new V3((i - (el.Length - 1) / 2.0) * span, 0, 0); bars[i].At = at; bars[i].Colour = a == b ? "BBF7D0" : "FECACA"; tally[i].At = at + new V3(0, 0, -0.05); tally[i].Text = $"{el[i]}: {a} left, {b} right"; }
        }
        int drawn = -1;

        void Ask()
        {
            Questions.Add(Ns9Ask.Pick("Word equations", 1, "Complete: sulphur + oxygen → …", "The product has both elements in it.", "sulphur dioxide", ("sulphur oxygen", "ide", "The second name ends in -ide."), ("sulphuric acid", "acid", "That needs water too."), ("carbon dioxide", "carbon", "There is no carbon in sulphur.")));
            Questions.Add(Ns9Ask.Pick("Balanced equations", 2, "Which equation is balanced?", "Left: 2 Mg and 2 O. Right: 2 Mg and 2 O.", "2Mg + O₂ → 2MgO", ("Mg + O₂ → MgO", "unbalanced", "Two oxygen atoms on the left, one on the right."), ("Mg + O → MgO", "pairs", "Oxygen gas is O₂. Its atoms go in pairs."), ("Mg + O₂ → MgO₂", "small", "Never change a small number. MgO₂ is not magnesium oxide.")));
            Questions.Add(Ns9Ask.Number("Balancing iron oxide", 2, "4Fe + 3O₂ → … Fe₂O₃. Which number is missing?", 2, "", new[] { "4 iron atoms on the left", "2 units with 2 iron atoms each: 2 × 2 = 4" }, (4, "atoms", "4 is the number of iron atoms. Each unit has two."), (3, "oxygen", "Check the iron: 3 units would have 6 iron atoms.")));
            Questions.Add(Ns9Ask.Table("Reactants and products", 3, "Hydrogen + oxygen → water. Name each part.", "Reactants are used up, and products are formed.", new[] { "Substance", "Reactant or product" }, new[] { "Hydrogen | [0]", "Oxygen | [1]", "Water | [2]" }, Ns9Ask.Gap("It is there before the reaction.", "Reactant", "Product"), Ns9Ask.Gap("It is there before the reaction.", "Reactant", "Product"), Ns9Ask.Gap("It is formed.", "Product", "Reactant")));
            Questions.Add(Ns9Ask.Pick("Why we balance", 2, "Why must an equation be balanced?", "Conservation: the atoms are only joined in a new way.", "No atoms are made or lost in a reaction, so both sides need the same atoms", ("The two sides must have the same number of substances", "substances", "Two substances can become one. Count the atoms."), ("The equation must look neat", "neat", "There is a reason in nature: what happens to the atoms?"), ("The reactants must weigh more than the product", "mass", "The mass stays the same.")));
        }
    }
}
