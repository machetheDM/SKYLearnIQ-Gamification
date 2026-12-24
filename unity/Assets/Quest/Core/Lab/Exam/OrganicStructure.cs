using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// A molecule as an exam paper prints it and as it is in space: a flat structural formula with every atom and bond, and
    /// real bond angles and lengths in ångström. The code is a short form of SMILES. The first row of atoms is the chain that
    /// runs across the page: CC(Br)CC is 2-bromobutane, = and # are double and triple bonds, (_C) draws a branch downwards,
    /// [Na] and [OH] get no extra hydrogen, and O:1 gives an atom a number, so that a reaction can follow it.
    /// </summary>
    public class OrganicStructure
    {
        public class Atom
        {
            public string El = "C"; public int Tag, Up = -1, Order = 1, Charge; public bool Main, Down;
            public double X, Y;                         // on the page, in bond lengths
            public V3 At;                               // in space, in ångström, about the middle of the molecule
            internal readonly List<int> Kids = new List<int>();
            internal bool Filled;
        }

        public readonly string Code, Name, Condensed;
        public readonly List<Atom> Atoms = new List<Atom>();
        public readonly List<(int a, int b, int order)> Bonds = new List<(int, int, int)>();

        public OrganicStructure(string code, string name = "", string condensed = "")
        {
            Code = code; Name = name; Condensed = Low(condensed);
            Read(); Fill();
            for (int i = 0; i < Atoms.Count; i++) if (Atoms[i].Up >= 0) Bonds.Add((Atoms[i].Up, i, Atoms[i].Order));
            Flatten(); Stand();
        }

        /// <summary>Writes numbers in a formula as subscripts: CH3CH2OH becomes CH₃CH₂OH. A number at the start stays as it is.</summary>
        public static string Low(string formula)
        {
            var s = ""; char last = ' ';
            foreach (char c in formula) { s += c >= '0' && c <= '9' && (char.IsLetter(last) || last == ')' || last >= '₀' && last <= '₉') ? (char)('₀' + (c - '0')) : c; last = s[s.Length - 1]; }
            return s;
        }

        public int Count(string el) => Atoms.Count(a => a.El == el);
        public string Formula => string.Concat(new[] { "C", "H", "Br", "Cl", "O" }.Where(e => Count(e) > 0).Select(e => e + Molecule.Sub(Count(e))));
        public double Mass => Atoms.Sum(a => a.El == "C" ? 12 : a.El == "H" ? 1 : a.El == "O" ? 16 : a.El == "Cl" ? 35.5 : a.El == "Br" ? 80 : 23);
        public double Width => Atoms.Max(a => a.X) - Atoms.Min(a => a.X);
        public double Height => Atoms.Max(a => a.Y) - Atoms.Min(a => a.Y);
        /// <summary>The largest height of the model when it turns about its long axis, and its length, in ångström.</summary>
        public double Tall => 2 * Atoms.Max(a => Math.Sqrt(a.At.Y * a.At.Y + a.At.Z * a.At.Z));
        public double Long => Atoms.Max(a => a.At.X) - Atoms.Min(a => a.At.X);
        public IEnumerable<(int atom, int order)> Next(int i) => Bonds.Where(b => b.a == i || b.b == i).Select(b => (b.a == i ? b.b : b.a, b.order));
        public int Hydrogens(int i) => Next(i).Count(n => Atoms[n.atom].El == "H");

        /// <summary>The atoms of the functional group: multiple bonds between carbon atoms, and halogen, oxygen and what belongs to them.</summary>
        public int[] Group
        {
            get
            {
                var g = new HashSet<int>();
                foreach (var (a, b, order) in Bonds)
                {
                    string x = Atoms[a].El, y = Atoms[b].El; if (x == "C" && y == "C") { if (order > 1) { g.Add(a); g.Add(b); } continue; }
                    if (x == "O" || y == "O" || x == "Br" || y == "Br" || x == "Cl" || y == "Cl") foreach (int i in new[] { a, b }) if (Atoms[i].El != "C" || order == 2) g.Add(i);
                }
                return g.ToArray();
            }
        }

        // ---- reading
        void Read()
        {
            var open = new Stack<int>(); int last = -1, order = 1; bool down = false;
            for (int i = 0; i < Code.Length;)
            {
                char c = Code[i];
                if (c == '(') { open.Push(last); i++; continue; }
                if (c == ')') { last = open.Pop(); i++; continue; }
                if (c == '=' || c == '#') { order = c == '=' ? 2 : 3; i++; continue; }
                if (c == '_') { down = true; i++; continue; }
                bool closed = c == '['; if (closed) i++;
                string el = Code.Substring(i, i + 1 < Code.Length && char.IsLower(Code[i + 1]) ? 2 : 1); i += el.Length;
                var a = new Atom { El = el, Up = last, Order = order, Main = open.Count == 0, Down = down, Filled = closed || el == "H" }; order = 1; down = false;
                Atoms.Add(a); int me = Atoms.Count - 1; if (last >= 0) Atoms[last].Kids.Add(me);
                if (closed)
                {
                    if (Code[i] == 'H') { i++; Atoms.Add(new Atom { El = "H", Up = me, Filled = true }); a.Kids.Add(me + 1); }
                    if (Code[i] == '+' || Code[i] == '-') a.Charge = Code[i++] == '+' ? 1 : -1;
                    i++;
                }
                if (i < Code.Length && Code[i] == ':') { a.Tag = Code[i + 1] - '0'; i += 2; }
                last = me;
            }
        }

        void Fill()
        {
            for (int i = 0, n = Atoms.Count; i < n; i++)
            {
                var a = Atoms[i]; if (a.Filled) continue;
                int free = (a.El == "C" ? 4 : a.El == "O" ? 2 : 1) - (a.Up >= 0 ? a.Order : 0) - a.Kids.Sum(k => Atoms[k].Order);
                if (free < 0) throw new ArgumentException(Code + ": an atom has too many bonds");
                for (int k = 0; k < free; k++) { Atoms.Add(new Atom { El = "H", Up = i }); a.Kids.Add(Atoms.Count - 1); }
            }
            // The chain comes first, then branches, then hydrogen.
            foreach (var a in Atoms) { var s = a.Kids.OrderBy(k => Atoms[k].Main ? 0 : Atoms[k].El == "H" ? 2 : 1).ToArray(); a.Kids.Clear(); a.Kids.AddRange(s); }
        }

        // ---- on the page
        static readonly (int x, int y)[] ways = { (1, 0), (0, 1), (0, -1), (-1, 0) };       // right, up, down, left

        void Flatten()
        {
            var chain = Enumerable.Range(0, Atoms.Count).Where(i => Atoms[i].Main).ToList(); int gaps = Math.Max(0, chain.Count - 1);
            // Atoms that would touch get a longer bond between them, as in the papers. Try the fewest long bonds first.
            foreach (int wide in Enumerable.Range(0, 1 << Math.Min(gaps, 9)).OrderBy(w => Bits(w)).ThenBy(w => w))
            {
                double x = 0; for (int i = 0; i < chain.Count; i++) { if (i > 0) x += 1 + (wide >> (i - 1) & 1); Atoms[chain[i]].X = x; Atoms[chain[i]].Y = 0; }
                for (int i = 0; i < chain.Count; i++) Spread(chain[i], i == 0 ? (int?)null : 0, i < chain.Count - 1);
                if (Clear()) break;
            }
            double mx = (Atoms.Max(a => a.X) + Atoms.Min(a => a.X)) / 2, my = (Atoms.Max(a => a.Y) + Atoms.Min(a => a.Y)) / 2;
            foreach (var a in Atoms) { a.X -= mx; a.Y -= my; }
        }
        static int Bits(int n) { int c = 0; for (; n > 0; n >>= 1) c += n & 1; return c; }

        /// <summary>Puts the branches and hydrogen atoms around one atom. Came is the way in which the bond to it runs.</summary>
        void Spread(int i, int? came, bool onward)
        {
            var a = Atoms[i]; int main = a.Main ? 0 : came.Value;
            var free = new List<int>(); int back = came.HasValue ? 3 - came.Value : -1;
            foreach (int w in main == 0 ? new[] { 1, 2, 0, 3 } : new[] { main, 3, 0, 3 - main }) if (w != back && !(w == 0 && a.Main && onward)) free.Add(w);
            if (a.Main && a.El == "O") free = free.OrderBy(w => w == 0 ? 0 : w == 3 ? 1 : 2).ToList();
            foreach (int k in a.Kids.Where(k => !Atoms[k].Main))
            {
                var kid = Atoms[k]; int w = kid.Down && free.Contains(2) ? 2 : free[0];
                // Hydrogen at an end goes on the line of the chain first.
                if (kid.El == "H" && a.Main && a.El == "C") { int end = free.Contains(0) ? 0 : free.Contains(3) ? 3 : -1; if (end >= 0) w = end; }
                free.Remove(w);
                double far = kid.El == "C" && a.Main ? 2 : 1;
                kid.X = a.X + ways[w].x * far; kid.Y = a.Y + ways[w].y * far;
                Spread(k, w, false);
            }
        }

        bool Clear()
        {
            for (int i = 0; i < Atoms.Count; i++)
            {
                for (int j = 0; j < i; j++) if (Math.Abs(Atoms[i].X - Atoms[j].X) < 0.9 && Math.Abs(Atoms[i].Y - Atoms[j].Y) < 0.9) return false;
                foreach (var (a, b, _) in Bonds)
                {
                    if (a == i || b == i) continue;
                    double x0 = Math.Min(Atoms[a].X, Atoms[b].X), x1 = Math.Max(Atoms[a].X, Atoms[b].X), y0 = Math.Min(Atoms[a].Y, Atoms[b].Y), y1 = Math.Max(Atoms[a].Y, Atoms[b].Y);
                    if (Atoms[i].X > x0 - 0.5 && Atoms[i].X < x1 + 0.5 && Atoms[i].Y > y0 - 0.5 && Atoms[i].Y < y1 + 0.5) return false;
                }
            }
            return true;
        }

        // ---- in space
        static double Length(string a, string b, int order)
        {
            string k = string.CompareOrdinal(a, b) < 0 ? a + b : b + a;
            switch (k)
            {
                case "CC": return order == 1 ? 1.54 : order == 2 ? 1.34 : 1.20;
                case "CH": return 1.09; case "HO": return 0.96; case "CCl": return 1.77; case "BrC": return 1.94; case "HH": return 0.74;
                case "BrH": return 1.41; case "ClH": return 1.27; case "BrBr": return 2.28; case "ClCl": return 1.99;
                case "OO": return 1.21; case "CO": return order == 2 ? 1.22 : 1.41; default: return 1.6;
            }
        }

        /// <summary>Directions of an atom's other bonds, when one bond arrives along d. The first is opposite to back.</summary>
        V3[] Fan(Atom n, V3 d, V3 back, int[] kids, int up)
        {
            int big = Math.Max(up, kids.Length == 0 ? 1 : kids.Max(k => Atoms[k].Order));
            if (n.El == "C" && (big == 3 || up == 2 && kids.Any(k => Atoms[k].Order == 2))) return Enumerable.Repeat(d, kids.Length).ToArray();
            var turn = back - d * V3.Dot(back, d); var u = turn.Length < 0.01 ? V3.Cross(d, new V3(0, 0, 1)).Unit : turn.Unit * -1; var v = V3.Cross(d, u);
            bool flat = n.El == "C" && big == 2; double cos = flat ? -0.5 : n.El == "O" ? -0.26 : -1 / 3.0, sin = Math.Sqrt(1 - cos * cos);
            return kids.Select((_, i) => { double a = i * (flat ? Math.PI : 2 * Math.PI / 3); return d * -cos + (u * Math.Cos(a) + v * Math.Sin(a)) * sin; }).ToArray();
        }

        void Stand()
        {
            void Grow(int i, V3 d, V3 back) { var kids = Atoms[i].Kids.ToArray(); var fan = Fan(Atoms[i], d, back, kids, Atoms[i].Order); for (int k = 0; k < kids.Length; k++) Join(i, kids[k], fan[k], d * -1); }
            void Join(int i, int kid, V3 d, V3 back) { Atoms[kid].At = Atoms[i].At + d * Length(Atoms[i].El, Atoms[kid].El, Atoms[kid].Order); Grow(kid, d, back); }
            var root = Atoms[0];
            if (root.Kids.Count > 0)
            {
                // Tilt the first bond, so that a zigzag chain runs level.
                double t = Atoms[root.Kids[0]].Kids.Count > 0 && Atoms[root.Kids[0]].Order < 3 && !Atoms[root.Kids[0]].Kids.Any(k => Atoms[k].Order == 3) ? -0.6155 : 0;
                var first = new V3(Math.Cos(t), Math.Sin(t), 0); Join(0, root.Kids[0], first, new V3(0, -1, 0));
                var rest = root.Kids.Skip(1).ToArray(); var fan = Fan(root, first * -1, new V3(0, 1, 0), rest, Atoms[root.Kids[0]].Order);
                for (int k = 0; k < rest.Length; k++) Join(0, rest[k], fan[k], first);
            }
            // In an acid group, the H atom of –OH is on the same side as the C=O bond.
            for (int o = 0; o < Atoms.Count; o++)
            {
                int c = Atoms[o].Up; if (Atoms[o].El != "O" || c < 0 || Atoms[c].El != "C" || Atoms[o].Kids.Count != 1 || Atoms[Atoms[o].Kids[0]].El != "H") continue;
                int twice = Atoms[c].Kids.Where(k => Atoms[k].El == "O" && Atoms[k].Order == 2).DefaultIfEmpty(-1).First(); if (twice < 0) continue;
                var h = Atoms[Atoms[o].Kids[0]]; var d = (Atoms[o].At - Atoms[c].At).Unit; V3 Across(V3 p) => p - d * V3.Dot(p, d);
                double far = Across(h.At - Atoms[o].At).Length; h.At = Atoms[o].At + d * V3.Dot(h.At - Atoms[o].At, d) + Across(Atoms[twice].At - Atoms[c].At).Unit * far;
            }
            // Turn the whole molecule in the plane of the page, so that the chain runs level from its first atom to its last.
            var row = Atoms.Where(a => a.Main && a.El != "H").ToList();
            if (row.Count > 1) { var run = row[row.Count - 1].At - row[0].At; double tilt = -Math.Atan2(run.Y, run.X) * 180 / Math.PI; foreach (var a in Atoms) a.At = a.At.Turned(new V3(0, 0, tilt)); }
            double Mid(Func<V3, double> f) => (Atoms.Min(a => f(a.At)) + Atoms.Max(a => f(a.At))) / 2;
            var middle = new V3(Mid(p => p.X), Mid(p => p.Y), Mid(p => p.Z));
            foreach (var a in Atoms) a.At = a.At - middle;
        }

        /// <summary>The atoms on the longest path of carbon atoms that holds all of these atoms, from one end to the other.</summary>
        public List<int> Longest(params int[] through)
        {
            var best = new List<int>();
            void Walk(List<int> path)
            {
                foreach (var (n, _) in Next(path[path.Count - 1])) if (Atoms[n].El == "C" && !path.Contains(n)) { path.Add(n); Walk(path); path.RemoveAt(path.Count - 1); }
                if (path.Count > best.Count && through.All(path.Contains)) best = path.ToList();
            }
            for (int i = 0; i < Atoms.Count; i++) if (Atoms[i].El == "C") Walk(new List<int> { i });
            return best;
        }
    }
}
