using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// Works out the IUPAC name of a molecule one step at a time, with the rules of the examination guidelines: the longest chain
    /// that holds the functional group, the lowest numbers, and side groups in alphabetical order. Side chains must be straight.
    /// </summary>
    public class AtpOrganicNamer
    {
        /// <summary>One way to name the molecule: a chain in one direction, and what follows from it.</summary>
        public class Way
        {
            public int[] Chain; public (string name, int at)[] Sides; public int Group, Bond; public string Stem = "", End = "";
            /// <summary>The numbers of all side groups, from low to high.</summary>
            public int[] Numbers => Sides.Select(s => s.at).OrderBy(x => x).ToArray();
            public string Before => Join(Groups);
            /// <summary>Each kind of side group with its numbers, in alphabetical order. Di and tri do not count for the order.</summary>
            public string[] Groups => Sides.GroupBy(s => s.name).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g => string.Join(",", g.Select(s => s.at).OrderBy(x => x)) + "-" + many[g.Count()] + g.Key).ToArray();
            public string Name => Before + End;
        }
        static readonly string[] many = { "", "", "di", "tri", "tetra", "penta" }, stems = { "", "meth", "eth", "prop", "but", "pent", "hex", "hept", "oct" };
        public static readonly string[] AllSeries = { "Alkane", "Alkene", "Alkyne", "Haloalkane", "Alcohol", "Aldehyde", "Ketone", "Carboxylic acid", "Ester" };

        public readonly OrganicStructure M; public readonly string Series, Name;
        public readonly Way Best;
        /// <summary>For an ester: the atoms and words of the part from the alcohol, and of the part from the acid.</summary>
        public readonly int[] FromAlcohol = new int[0], FromAcid = new int[0]; public readonly string First = "", Last = "";
        readonly int[] group;           // the C atom that holds the functional group, if there is one
        readonly (int a, int b, int order)[] multiple;

        public AtpOrganicNamer(OrganicStructure m)
        {
            M = m; string[] El = m.Atoms.Select(a => a.El).ToArray(); int[] On(int i, string el, int order) => m.Next(i).Where(n => El[n.atom] == el && n.order == order).Select(n => n.atom).ToArray();
            var carbons = Enumerable.Range(0, El.Length).Where(i => El[i] == "C").ToArray(); multiple = m.Bonds.Where(b => b.order > 1 && El[b.a] == "C" && El[b.b] == "C").ToArray();
            int twice = carbons.Where(c => On(c, "O", 2).Length == 1).DefaultIfEmpty(-1).First(), once = carbons.Where(c => On(c, "O", 1).Length > 0).DefaultIfEmpty(-1).First();
            int link = twice < 0 ? -1 : On(twice, "O", 1).DefaultIfEmpty(-1).First();
            Series = twice >= 0 ? link >= 0 ? m.Hydrogens(link) == 1 ? "Carboxylic acid" : "Ester" : m.Hydrogens(twice) > 0 ? "Aldehyde" : "Ketone"
                : once >= 0 ? "Alcohol" : multiple.Length > 0 ? multiple[0].order == 2 ? "Alkene" : "Alkyne" : El.Contains("Br") || El.Contains("Cl") ? "Haloalkane" : "Alkane";
            group = twice >= 0 ? new[] { twice } : once >= 0 ? new[] { once } : new int[0];
            if (Series == "Ester")
            {
                FromAlcohol = Part(m.Next(link).Select(n => n.atom).First(c => c != twice), link); FromAcid = Part(twice, link);
                First = stems[FromAlcohol.Count(i => El[i] == "C")] + "yl"; Last = stems[FromAcid.Count(i => El[i] == "C")] + "anoate"; Name = First + " " + Last; return;
            }
            Best = Chains().SelectMany(c => new[] { c, c.Reverse().ToArray() }).Select(Read).OrderBy(w => w, Comparer<Way>.Create(Compare)).First(); Name = Best.Name;
        }

        int[] Part(int from, int not) { var seen = new List<int> { from }; for (int i = 0; i < seen.Count; i++) foreach (var (n, _) in M.Next(seen[i])) if (n != not && !seen.Contains(n)) seen.Add(n); return seen.ToArray(); }

        /// <summary>Every chain of C atoms that ends where the molecule ends, once.</summary>
        public List<int[]> Chains()
        {
            var all = new List<int[]>(); int[] Near(int i) => M.Next(i).Select(n => n.atom).Where(n => M.Atoms[n].El == "C").ToArray();
            void Walk(List<int> p) { var on = Near(p[p.Count - 1]).Where(n => !p.Contains(n)).ToArray(); if (on.Length == 0) { if (p[0] <= p[p.Count - 1]) all.Add(p.ToArray()); return; } foreach (int n in on) { p.Add(n); Walk(p); p.RemoveAt(p.Count - 1); } }
            for (int i = 0; i < M.Atoms.Count; i++) if (M.Atoms[i].El == "C" && Near(i).Length <= 1) Walk(new List<int> { i });
            return all;
        }
        /// <summary>True if the chain holds the functional group and the double or triple bond.</summary>
        public bool Holds(int[] chain) => group.All(chain.Contains) && multiple.All(b => chain.Contains(b.a) && chain.Contains(b.b));

        /// <summary>Numbers the chain from its first atom and names everything on it.</summary>
        public Way Read(int[] chain)
        {
            var sides = new List<(string, int)>();
            for (int i = 0; i < chain.Length; i++) foreach (var (n, _) in M.Next(chain[i]))
            {
                string el = M.Atoms[n].El; if (el == "Br" || el == "Cl") sides.Add((el == "Br" ? "bromo" : "chloro", i + 1));
                if (el == "C" && !chain.Contains(n)) sides.Add((stems[Part(n, chain[i]).Count(k => M.Atoms[k].El == "C")] + "yl", i + 1));
            }
            var w = new Way { Chain = chain, Sides = sides.ToArray(), Stem = stems[chain.Length], Group = group.Length == 0 ? 0 : Array.IndexOf(chain, group[0]) + 1, Bond = multiple.Length == 0 ? 0 : Math.Min(Array.IndexOf(chain, multiple[0].a), Array.IndexOf(chain, multiple[0].b)) + 1 };
            w.End = Ending(w, chain.Length, Series == "Alcohol" || Series == "Ketone" ? w.Group : w.Bond); return w;
        }
        /// <summary>The last part of the name, for a chain of this length with the group at this place.</summary>
        public string Ending(Way w, int length, int at)
        {
            string s = stems[length];
            switch (Series)
            {
                case "Alkene": case "Alkyne": string e = Series == "Alkene" ? "ene" : "yne"; return length < 4 ? s + e : $"{s}-{at}-{e}";
                case "Alcohol": return length < 3 ? s + "anol" : $"{s}an-{at}-ol";
                case "Ketone": return $"{s}an-{at}-one";
                case "Aldehyde": return s + "anal"; case "Carboxylic acid": return s + "anoic acid"; default: return s + "ane";
            }
        }

        /// <summary>Puts the better way first. The rules, in order: hold the group, longest, most side groups, lowest numbers for the group, the multiple bond and the side groups, and then the alphabet.</summary>
        public int Compare(Way a, Way b)
        {
            int c = Holds(b.Chain).CompareTo(Holds(a.Chain)); if (c != 0) return c; c = b.Chain.Length.CompareTo(a.Chain.Length); if (c != 0) return c;
            c = b.Sides.Length.CompareTo(a.Sides.Length); if (c != 0) return c; c = a.Group.CompareTo(b.Group); if (c != 0) return c; c = a.Bond.CompareTo(b.Bond); if (c != 0) return c;
            c = First_(a.Numbers, b.Numbers); if (c != 0) return c; int[] Order(Way w) => w.Sides.OrderBy(s => s.name, StringComparer.Ordinal).ThenBy(s => s.at).Select(s => s.at).ToArray(); return First_(Order(a), Order(b));
        }
        /// <summary>The first point of difference decides.</summary>
        static int First_(int[] a, int[] b) { for (int i = 0; i < Math.Min(a.Length, b.Length); i++) if (a[i] != b[i]) return a[i].CompareTo(b[i]); return 0; }

        /// <summary>Joins side groups to one word: 2-bromo and 3-methyl become 2-bromo-3-methyl.</summary>
        public static string Join(IEnumerable<string> groups) => string.Join("-", groups);

        /// <summary>Primary, secondary or tertiary: how many C atoms are bonded to the C atom that holds –OH or the halogen. Empty when it does not apply.</summary>
        public string Degree { get { int c = Holder; return c < 0 ? "" : new[] { "Primary", "Primary", "Secondary", "Tertiary" }[M.Next(c).Count(n => M.Atoms[n.atom].El == "C")]; } }
        /// <summary>The C atom that holds –OH or the only halogen atom, or −1.</summary>
        public int Holder
        {
            get
            {
                if (Series == "Alcohol") return group[0]; if (Series != "Haloalkane" || M.Count("Br") + M.Count("Cl") != 1) return -1;
                int x = M.Atoms.FindIndex(a => a.El == "Br" || a.El == "Cl"); return M.Next(x).First().atom;
            }
        }

        /// <summary>The condensed structural formula, along the row that the page shows.</summary>
        public static string Condensed(OrganicStructure m)
        {
            string Unit(int i, int from, bool main)
            {
                var next = m.Next(i).Where(n => n.atom != from && !(main && m.Atoms[n.atom].Main)).ToArray(); string H(int n) => n == 0 ? "" : n == 1 ? "H" : "H" + n;
                if (m.Atoms[i].El != "C" && m.Atoms[i].El != "O") return m.Atoms[i].El;
                int h = m.Hydrogens(i); string s = (m.Atoms[i].El == "C" ? "C" : "O") + H(h); if (m.Atoms[i].El == "O") return s;
                var o = next.Where(n => m.Atoms[n.atom].El == "O").ToArray(); string some = "";
                foreach (var g in next.Where(n => m.Atoms[n.atom].El == "C").Select(n => Branch(n.atom, i)).GroupBy(x => x)) some += $"({g.Key}){(g.Count() > 1 ? g.Count().ToString() : "")}";
                foreach (string el in new[] { "Br", "Cl" }) { int k = next.Count(n => m.Atoms[n.atom].El == el); some += k == 0 ? "" : el + (k > 1 ? k.ToString() : ""); }
                foreach (var (atom, order) in o) some += order == 2 ? "O" : "(OH)";
                return s + some;
            }
            string Branch(int i, int from) { string s = Unit(i, from, true); var on = m.Next(i).Where(n => n.atom != from && m.Atoms[n.atom].El == "C").ToArray(); return on.Length == 0 ? s : "C" + (m.Hydrogens(i) > 1 ? "H" + m.Hydrogens(i) : "H") + Branch(on[0].atom, i); }
            var row = Enumerable.Range(0, m.Atoms.Count).Where(i => m.Atoms[i].Main && m.Atoms[i].El != "H").ToArray(); string all = "";
            for (int k = 0; k < row.Length; k++) { int order = k == 0 ? 1 : m.Next(row[k]).First(n => n.atom == row[k - 1]).order; all += (order == 2 ? "=" : order == 3 ? "≡" : "") + Unit(row[k], k == 0 ? -1 : row[k - 1], true); }
            if (all.StartsWith("CHOO")) all = "HCOO" + all.Substring(4);        // papers write HCOOH and HCOOCH₃
            return OrganicStructure.Low(all);
        }
    }
}
