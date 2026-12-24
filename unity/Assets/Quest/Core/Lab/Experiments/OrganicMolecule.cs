using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    public enum Homologous { Alkane, Alkene, Alkyne, Haloalkane, Alcohol, Aldehyde, Ketone, CarboxylicAcid, Ester }

    /// <summary>
    /// An organic molecule with its name, its formulae and real angles: 109,5° at four single bonds, 120° at a double
    /// bond and 180° at a triple bond. Lengths are in ångström (0,1 nm).
    /// </summary>
    public class Molecule
    {
        class Node
        {
            public string El; public int Order = 1; public bool Key;
            public readonly List<Node> Kids = new List<Node>();
            public Node(string el, bool key = false) { El = el; Key = key; }
            public Node Add(Node kid, int order = 1) { kid.Order = order; Kids.Add(kid); return kid; }
        }

        public string Name = "", Condensed = "";
        public readonly List<(string el, V3 at, bool key)> Atoms = new List<(string, V3, bool)>();
        public readonly List<(int a, int b, int order, bool key)> Bonds = new List<(int, int, int, bool)>();

        public static readonly string[] Stem = { "", "meth", "eth", "prop", "but", "pent", "hex", "hept", "oct" };
        static readonly string[] small = { "₀", "₁", "₂", "₃", "₄", "₅", "₆", "₇", "₈", "₉" };
        public static string Sub(int n) => n == 1 ? "" : string.Concat(n.ToString().Select(c => small[c - '0']));

        public int Count(string el) => Atoms.Count(a => a.el == el);
        /// <summary>The molecular formula, such as C₂H₆O.</summary>
        public string Formula => string.Concat(new[] { "C", "H", "Cl", "O" }.Where(e => Count(e) > 0).Select(e => e + Sub(Count(e))));

        // ---- names and limits
        public static int Least(Homologous s) => s == Homologous.Ketone ? 3 : s == Homologous.Alkene || s == Homologous.Alkyne || s == Homologous.Ester ? 2 : 1;
        /// <summary>The last useful position of the group. Further along, the name counts from the other end.</summary>
        public static int LastPlace(Homologous s, int n) => s switch
        {
            Homologous.Alkene => n / 2, Homologous.Alkyne => n / 2, Homologous.Haloalkane => (n + 1) / 2, Homologous.Alcohol => (n + 1) / 2,
            Homologous.Ketone => (n + 1) / 2, Homologous.Ester => n - 1, _ => 1
        };
        public static int FirstPlace(Homologous s) => s == Homologous.Ketone ? 2 : 1;
        /// <summary>The smallest number of carbon atoms that allows a branched molecule of this series.</summary>
        public static int LeastBranched(Homologous s) => s == Homologous.Alkyne || s == Homologous.Ketone || s == Homologous.Ester ? 5 : 4;

        /// <summary>
        /// Makes a member with n carbon atoms. Place is the position of the group, or for an ester the carbon atoms in the
        /// alcohol part. A branched molecule has one methyl group at the end away from the functional group.
        /// </summary>
        public static Molecule Make(Homologous s, int n, int place = 1, bool branched = false)
        {
            if (s == Homologous.Ester) return Ester(n - place, place, branched);
            int chain = branched ? n - 1 : n, side = branched ? (s == Homologous.Alkane ? 2 : n - 2) : 0;
            // Carbon i is written at position chain − i, so the group is on the right.
            var c = Enumerable.Range(1, chain).Select(_ => new Node("C")).ToArray();
            Node At(int locant) => c[chain - locant];
            int bond = s == Homologous.Alkene ? 2 : s == Homologous.Alkyne ? 3 : 1;
            for (int i = 1; i < chain; i++) c[i - 1].Add(c[i], bond > 1 && chain - i == place ? bond : 1);
            if (side > 0) At(side).Add(new Node("C"));
            string branch = side > 0 ? side + "-methyl" : "", stem = Stem[chain];
            string Placed(string end) => stem + "an-" + place + "-" + end;
            var m = new Molecule();
            switch (s)
            {
                case Homologous.Alkane: m.Name = branch + stem + "ane"; break;
                case Homologous.Alkene: case Homologous.Alkyne:
                    At(place).Key = At(place + 1).Key = true;
                    string e = bond == 2 ? "ene" : "yne"; m.Name = branch + (chain < 4 ? stem + e : stem + "-" + place + "-" + e); break;
                case Homologous.Haloalkane:
                    At(place).Add(new Node("Cl", true)); m.Name = (chain < 3 ? "chloro" : place + "-chloro") + (branch == "" ? "" : "-" + branch) + stem + "ane"; break;
                case Homologous.Alcohol:
                    At(place).Add(new Node("O", true)); m.Name = branch + (chain < 3 ? stem + "anol" : Placed("ol")); break;
                case Homologous.Aldehyde: At(1).Key = true; At(1).Add(new Node("O", true), 2); m.Name = branch + stem + "anal"; break;
                case Homologous.Ketone: At(place).Key = true; At(place).Add(new Node("O", true), 2); m.Name = branch + (chain < 5 && branch == "" ? stem + "anone" : Placed("one")); break;
                case Homologous.CarboxylicAcid: At(1).Key = true; At(1).Add(new Node("O", true)); At(1).Add(new Node("O", true), 2); m.Name = branch + stem + "anoic acid"; break;
            }
            m.Finish(c[0]);
            return m;
        }

        /// <summary>The ester of an acid and an alcohol, each with its number of carbon atoms.</summary>
        public static Molecule Ester(int acid, int alcohol, bool branched = false)
        {
            int chain = branched ? acid - 1 : acid;
            var c = Enumerable.Range(1, chain).Select(_ => new Node("C")).ToArray();
            for (int i = 1; i < chain; i++) c[i - 1].Add(c[i]);
            if (branched) c[1].Add(new Node("C"));
            c[chain - 1].Key = true;
            var at = c[chain - 1].Add(new Node("O", true));
            c[chain - 1].Add(new Node("O", true), 2);
            for (int i = 0; i < alcohol; i++) at = at.Add(new Node("C"));
            var m = new Molecule { Name = $"{Stem[alcohol]}yl {(branched ? acid - 2 + "-methyl" : "")}{Stem[chain]}anoate" };
            m.Finish(c[0]);
            return m;
        }

        // ---- shape
        void Finish(Node root)
        {
            Fill(root, 0);
            Condensed = Write(root, true);
            Place(root);
        }

        static void Fill(Node n, int up)
        {
            int free = (n.El == "C" ? 4 : n.El == "O" ? 2 : 1) - up - n.Kids.Sum(k => k.Order);
            foreach (var k in n.Kids) Fill(k, k.Order);
            for (int i = 0; i < free; i++) n.Add(new Node("H", n.El == "O" && n.Key));
        }

        /// <summary>The condensed structural formula, read along the main chain.</summary>
        static string Write(Node n, bool first)
        {
            int h = n.Kids.Count(k => k.El == "H"); var kids = n.Kids.Where(k => k.El != "H").ToList();
            if (n.El != "C") return n.El + (h > 0 ? "H" : "") + (kids.Count > 0 ? Write(kids[0], false) : "");
            var twin = kids.FirstOrDefault(k => k.El == "O" && k.Order == 2); kids.Remove(twin);
            if (twin != null)
            {
                // Written as CHO, COOH, COO or CO. With nothing on the left, H goes first: HCHO, HCOOH, HCOO.
                if (kids.Count == 0) return first ? "HCHO" : "CHO";
                return (h > 0 ? "H" : "") + "CO" + Write(kids[0], false);
            }
            string s = "C" + (h > 0 ? "H" + Sub(h) : "");
            var next = kids.FirstOrDefault(); if (next == null) return s;
            if (kids.Count == 1) return s + (next.Order == 2 ? "=" : next.Order == 3 ? "≡" : "") + Write(next, false);
            foreach (var k in kids.Skip(1)) s += k.El == "Cl" ? "Cl" : "(" + Write(k, false) + ")";
            return s + (next.Order == 2 ? "=" : next.Order == 3 ? "≡" : "") + Write(next, false);
        }

        static double Length(string a, string b, int order)
        {
            string k = string.CompareOrdinal(a, b) < 0 ? a + b : b + a;
            return k == "CC" ? (order == 1 ? 1.54 : order == 2 ? 1.34 : 1.20) : k == "CH" ? 1.09 : k == "HO" ? 0.96 : k == "CCl" ? 1.77 : order == 2 ? 1.22 : 1.43;
        }

        /// <summary>Directions of the other bonds, when one bond arrives along d. The first is opposite to back.</summary>
        static V3[] Fan(Node n, V3 d, V3 back, int count, int up)
        {
            int big = Math.Max(up, n.Kids.Count == 0 ? 1 : n.Kids.Max(k => k.Order));
            if (n.El == "C" && big == 3) return Enumerable.Repeat(d, count).ToArray();
            // After a triple bond the last three atoms are in line, so turn in the plane of the chain instead.
            var turn = back - d * V3.Dot(back, d); var u = turn.Length < 0.01 ? V3.Cross(d, new V3(0, 0, 1)).Unit : turn.Unit * -1; var v = V3.Cross(d, u);
            bool flat = n.El == "C" && big == 2;
            double cos = flat ? -0.5 : -1 / 3.0, sin = Math.Sqrt(1 - cos * cos);
            return Enumerable.Range(0, count).Select(i => { double a = i * (flat ? Math.PI : 2 * Math.PI / 3); return d * -cos + (u * Math.Cos(a) + v * Math.Sin(a)) * sin; }).ToArray();
        }

        void Place(Node root)
        {
            var all = new List<(string el, V3 at, bool key)> { (root.El, V3.Zero, root.Key) };
            void Grow(Node n, int id, V3 at, V3 d, V3 back)
            {
                var fan = Fan(n, d, back, n.Kids.Count, n.Order);
                for (int i = 0; i < n.Kids.Count; i++) Join(n, id, at, n.Kids[i], fan[i], d * -1);
            }
            void Join(Node n, int id, V3 at, Node kid, V3 d, V3 back)
            {
                var p = at + d * Length(n.El, kid.El, kid.Order);
                all.Add((kid.El, p, kid.Key)); int me = all.Count - 1;
                Bonds.Add((id, me, kid.Order, n.Key && kid.Key));
                if (kid.Kids.Count > 0) Grow(kid, me, p, d, back);
            }
            // Tilt the first bond so that a zigzag chain runs level.
            double t = root.Kids[0].Kids.Count > 0 && root.Kids[0].Order < 3 && !root.Kids.Any(k => k.Order == 3) ? -0.6155 : 0;
            var first = new V3(Math.Cos(t), Math.Sin(t), 0);
            Join(root, 0, V3.Zero, root.Kids[0], first, new V3(0, -1, 0));
            // The rest of the root's bonds are opposite to where the chain turns.
            var rest = Fan(root, first * -1, new V3(0, 1, 0), root.Kids.Count - 1, 1);
            for (int i = 1; i < root.Kids.Count; i++) Join(root, 0, V3.Zero, root.Kids[i], rest[i - 1], first);
            double Mid(Func<V3, double> f) => (all.Min(a => f(a.at)) + all.Max(a => f(a.at))) / 2;
            var middle = new V3(Mid(p => p.X), Mid(p => p.Y), Mid(p => p.Z));
            Atoms.AddRange(all.Select(a => (a.el, a.at - middle, a.key)));
        }

        /// <summary>The angle in degrees between two bonds of atom i.</summary>
        public double Angle(int a, int i, int b) => Math.Acos(V3.Dot((Atoms[a].at - Atoms[i].at).Unit, (Atoms[b].at - Atoms[i].at).Unit)) * 180 / Math.PI;
    }

    /// <summary>Draws one molecule as a ball-and-stick model, with one surface for each colour.</summary>
    public class MoleculeModel
    {
        static readonly (string el, string colour, double r)[] looks = { ("C", "2B2F36", 0.36), ("H", "F8FAFC", 0.24), ("O", "DC2626", 0.34), ("Cl", "16A34A", 0.42) };
        readonly Shape[] balls; readonly Shape sticks, halo; readonly double scale;
        public bool Highlight = true;

        public MoleculeModel(Scene scene, double scale)
        {
            this.scale = scale;
            balls = looks.Select(l => scene.Shape(l.colour)).ToArray(); sticks = scene.Shape("94A3B8"); halo = scene.Shape("FACC15", 0.4);
            Visible = false;
        }

        public bool Visible { set { foreach (var s in balls) s.Visible = value && s.Points.Length > 0; sticks.Visible = value; halo.Visible = value && Highlight && halo.Points.Length > 0; } }
        public void Put(V3 at, V3 turn, double size = 1) { foreach (var s in balls.Concat(new[] { sticks, halo })) { s.At = at; s.Turn = turn; s.Scale = new V3(size, size, size); } }

        public void Show(Molecule m)
        {
            for (int i = 0; i < looks.Length; i++)
            {
                var mesh = new Mesh();
                foreach (var a in m.Atoms.Where(a => a.el == looks[i].el)) mesh.Ball(a.at * scale, looks[i].r * scale, 14);
                balls[i].Set(mesh.Points, mesh.Triangles);
            }
            var rods = new Mesh(); var glow = new Mesh();
            foreach (var b in m.Bonds)
            {
                V3 p = m.Atoms[b.a].at * scale, q = m.Atoms[b.b].at * scale;
                // Double and triple bonds lie side by side in the plane of the chain.
                var side = V3.Cross((q - p).Unit, new V3(0, 0, 1)); side = side.Length < 0.1 ? V3.Up : side.Unit;
                for (int k = 0; k < b.order; k++) { var move = side * ((k - (b.order - 1) / 2.0) * 0.2 * scale); rods.Rod(p + move, q + move, (b.order == 1 ? 0.085 : 0.06) * scale, 8); }
                if (b.key) glow.Rod(p, q, 0.32 * scale, 14);
            }
            foreach (var a in m.Atoms.Where(a => a.key)) glow.Ball(a.at * scale, (looks.First(l => l.el == a.el).r + 0.16) * scale, 14);
            sticks.Set(rods.Points, rods.Triangles); halo.Set(glow.Points, glow.Triangles);
        }

        class Mesh
        {
            public readonly List<V3> Points = new List<V3>(); public readonly List<int> Triangles = new List<int>();
            void Rings(IReadOnlyList<(V3 at, double r)> rings, V3 d, int sides)
            {
                var u = V3.Cross(d, Math.Abs(d.Y) < 0.9 ? V3.Up : new V3(1, 0, 0)).Unit; var v = V3.Cross(d, u);
                for (int i = 0; i < rings.Count; i++)
                    for (int k = 0; k < sides; k++)
                    {
                        double a = 2 * Math.PI * k / sides; int n = Points.Count - k, q = (k + 1) % sides;
                        Points.Add(rings[i].at + u * (Math.Cos(a) * rings[i].r) + v * (Math.Sin(a) * rings[i].r));
                        if (i > 0) Triangles.AddRange(new[] { n + k - sides, n + k, n + q - sides, n + q - sides, n + k, n + q });
                    }
            }
            public void Ball(V3 at, double r, int sides) => Rings(Enumerable.Range(0, sides / 2 + 1).Select(i => { double a = Math.PI * i / (sides / 2); return (at + V3.Up * (-Math.Cos(a) * r), Math.Sin(a) * r); }).ToList(), V3.Up, sides);
            public void Rod(V3 a, V3 b, double r, int sides) => Rings(new[] { (a, r), (b, r) }, (b - a).Unit, sides);
        }
    }
}
