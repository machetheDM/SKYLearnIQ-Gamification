using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// Two molecules of one compound beside each other, with dashed lines for the forces between them. The second molecule is
    /// placed by its real distances: atoms of two molecules never come closer than they do in a liquid.
    /// </summary>
    public class OrganicPair
    {
        public const string London = "D97706", Dipole = "7C3AED", Hydrogen = "2563EB";
        /// <summary>The length of a hydrogen bond from H to O, in ångström.</summary>
        public const double HydrogenBond = 1.8;
        /// <summary>H atoms of two chains that are nearer than this get a line, in ångström.</summary>
        const double Near = 3.2;

        readonly OrganicModel one, two; readonly OrganicForce[] forces; readonly double thick; readonly double scale;
        V3[] a = new V3[0], b = new V3[0]; V3 apart;
        /// <summary>The atoms that attract each other: (atom of the first molecule, atom of the second, colour of the force).</summary>
        public List<(int a, int b, string colour)> Lines { get; } = new List<(int, int, string)>();
        public double Width { get; private set; }
        public double Height { get; private set; }
        /// <summary>The attraction between two chains, in units that only mean something when two compounds are compared.</summary>
        public double Pull { get; private set; }

        public OrganicPair(Scene scene, double scale, int most) { this.scale = scale; one = new OrganicModel(scene, scale); two = new OrganicModel(scene, scale); thick = 0.05 * scale; forces = Enumerable.Range(0, most).Select(_ => new OrganicForce(scene, London, 1)).ToArray(); }

        /// <summary>The smallest distance between atoms of two molecules that attract each other only weakly, in ångström.</summary>
        static double Close(string x, string y) => x == "H" && y == "H" ? 2.35 : x == "H" || y == "H" ? 2.6 : 3.2;
        static bool Free(OrganicStructure m, V3[] a, V3[] b)
        { for (int i = 0; i < a.Length; i++) for (int j = 0; j < b.Length; j++) if ((a[i] - b[j]).Length < Close(m.Atoms[i].El, m.Atoms[j].El)) return false; return true; }

        /// <summary>Chains side by side: every place where H atoms of the two chains almost touch gets a line.</summary>
        public OrganicPair Chains(OrganicStructure m)
        {
            var at = m.Atoms.Select(k => k.At).ToArray(); double best = 0; Lines.Clear(); int n = at.Length;
            // Roll both chains about their long axis, and let the second chain also lie the other way round. The best place is the
            // one with the strongest attraction, which falls with the sixth power of the distance.
            V3[] Roll(double x, double z) => at.Select(p => p.Turned(new V3(x, 0, z))).ToArray(); var close = new double[n, n]; for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) { double c = Close(m.Atoms[i].El, m.Atoms[j].El); close[i, j] = c * c; }
            var firsts = Enumerable.Range(0, 8).Select(k => Roll(45 * k, 0)).ToArray(); var seconds = firsts.Concat(Enumerable.Range(0, 8).Select(k => Roll(45 * k, 180))).ToArray();
            foreach (var f in firsts) foreach (var s in seconds) for (double x = -1.5; x <= 1.51; x += 0.5)
            {
                double y = 0; for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) { double dx = s[j].X + x - f[i].X, dz = s[j].Z - f[i].Z, left = close[i, j] - dx * dx - dz * dz; if (left > 0) y = Math.Max(y, Math.Sqrt(left) + f[i].Y - s[j].Y); }
                double pull = 0; for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) { double dx = s[j].X + x - f[i].X, dy = s[j].Y + y - f[i].Y, dz = s[j].Z - f[i].Z, q = dx * dx + dy * dy + dz * dz; pull += 1 / (q * q * q); }
                if (pull > best) { best = pull; a = f; var by = new V3(x, y, 0); b = s.Select(p => p + by).ToArray(); }
            }
            Pull = best; a = a.ToArray();
            foreach (var (i, j) in Touch(m, a, b)) Lines.Add((i, j, London));
            apart = V3.Up; return Ready(m);
        }
        static IEnumerable<(int, int)> Touch(OrganicStructure m, V3[] a, V3[] b)
        { for (int i = 0; i < a.Length; i++) for (int j = 0; j < b.Length; j++) if (m.Atoms[i].El == "H" && m.Atoms[j].El == "H" && (a[i] - b[j]).Length < Near) yield return (i, j); }

        /// <summary>Functional groups beside each other: hydrogen bonds for –OH, and dipole-dipole forces for C=O.</summary>
        public OrganicPair Groups(OrganicStructure m)
        {
            a = m.Atoms.Select(k => k.At).ToArray(); Lines.Clear(); int El(string el, Func<int, bool> ok) => Enumerable.Range(0, a.Length).Where(i => m.Atoms[i].El == el && ok(i)).DefaultIfEmpty(-1).First();
            int twice = El("O", i => m.Next(i).Any(n => n.order == 2)), alone = El("O", i => m.Hydrogens(i) == 1), h = alone < 0 ? -1 : m.Next(alone).First(n => m.Atoms[n.atom].El == "H").atom;
            if (alone >= 0 && twice >= 0)
            {
                // Two acid molecules hold each other at two places. One is the other seen through the middle point.
                var u = (a[h] - a[alone]).Unit; var sum = a[twice] + a[h] + u * HydrogenBond; b = a.Select(p => sum - p).ToArray(); Lines.Add((h, twice, Hydrogen)); Lines.Add((twice, h, Hydrogen));
            }
            else if (alone >= 0)
            {
                // The H atom of one alcohol points at a free electron pair of the other O atom.
                var u = (a[h] - a[alone]).Unit; var o = a[alone] + u * (0.96 + HydrogenBond); double best = 1e9; int c = m.Next(alone).First(n => m.Atoms[n.atom].El == "C").atom;
                for (int x = 0; x < 360; x += 30) for (int y = 0; y < 360; y += 30) for (int z = 0; z < 360; z += 30)
                {
                    var t = new V3(x, y, z); V3 to(int i) => (a[i] - a[alone]).Turned(t).Unit; V3 p = to(c), q = to(h), back = (p + q).Unit * -1, side = V3.Cross(p, q).Unit;
                    if (Math.Max(V3.Dot(back * -0.58 + side * 0.816, u), V3.Dot(back * -0.58 - side * 0.816, u)) < 0.85) continue;
                    var there = a.Select(k => (k - a[alone]).Turned(t) + o).ToArray(); double clash = 0;
                    for (int i = 0; i < a.Length; i++) for (int j = 0; j < a.Length; j++) if (!((i == h || i == alone) && (j == alone || j == h || j == c))) clash = Math.Max(clash, Close(m.Atoms[i].El, m.Atoms[j].El) - (a[i] - there[j]).Length);
                    var way = Middle(there) - Middle(a); double bad = there.Max(k => Math.Abs(k.Z)) - 0.35 * way.Length + 20 * clash; if (bad < best) { best = bad; b = there; }
                }
                Lines.Add((h, alone, Hydrogen));
            }
            else
            {
                // The C=O groups lie side by side and point in opposite ways.
                int c = m.Next(twice).First(n => n.order == 2).atom; var d = (a[twice] - a[c]).Unit; var s = V3.Cross(d, new V3(0, 0, 1)).Unit; double best = 1e9;
                for (int k = 0; k < 24; k++)
                {
                    double w = k * Math.PI / 12; var n = s * Math.Cos(w) + new V3(0, 0, 1) * Math.Sin(w);
                    for (double far = 3.3; far < 7; far += 0.1)
                    {
                        var sum = a[c] + a[twice] + n * far; var there = a.Select(p => sum - p).ToArray(); if (!Free(m, a, there)) continue;
                        double bad = far + Math.Abs(n.Z); if (bad < best) { best = bad; b = there; } break;
                    }
                }
                Lines.Add((twice, c, Dipole)); Lines.Add((c, twice, Dipole));
                // Turn the pair about its long axis until both groups lie in the page, so that the lines can be seen.
                var gap = b[c] + b[twice] - a[c] - a[twice]; var lie = new V3(-Math.Atan2(gap.Z, gap.Y) * 180 / Math.PI, 0, 0); for (int i = 0; i < a.Length; i++) { a[i] = a[i].Turned(lie); b[i] = b[i].Turned(lie); }
            }
            apart = (Middle(b) - Middle(a)).Unit; if (h >= 0) { var level = new V3(0, 0, -Math.Atan2(apart.Y, apart.X) * 180 / Math.PI); for (int i = 0; i < a.Length; i++) { a[i] = a[i].Turned(level); b[i] = b[i].Turned(level); } apart = apart.Turned(level); }
            return Ready(m);
        }
        static V3 Middle(V3[] p) => p.Aggregate(V3.Zero, (s, x) => s + x) * (1.0 / p.Length);

        OrganicPair Ready(OrganicStructure m)
        {
            var all = a.Concat(b).ToArray(); var mid = new V3((all.Min(p => p.X) + all.Max(p => p.X)) / 2, (all.Min(p => p.Y) + all.Max(p => p.Y)) / 2, (all.Min(p => p.Z) + all.Max(p => p.Z)) / 2);
            for (int i = 0; i < a.Length; i++) { a[i] = a[i] - mid; b[i] = b[i] - mid; }
            Width = all.Max(p => p.X) - all.Min(p => p.X) + 0.7; Height = all.Max(p => p.Y) - all.Min(p => p.Y) + 0.7;
            Load(one, m, a); Load(two, m, b);
            for (int i = 0; i < forces.Length; i++) { forces[i].Hide(); if (i < Lines.Count) forces[i].Colour = Lines[i].colour; }
            return this;
        }
        static void Load(OrganicModel model, OrganicStructure m, V3[] at) { int i = 0; model.Show(m, _ => at[i++ % at.Length]); }

        /// <summary>The distance from atom i of the first molecule to atom j of the second, in ångström.</summary>
        public double Between(int i, int j) => (a[i] - b[j]).Length;

        /// <summary>Gap is how far the molecules have moved apart, in ångström. Shake moves them a little, as in a warm liquid.</summary>
        public void Put(V3 at, V3 turn, double size, double gap = 0, double shake = 0, double clock = 0)
        {
            double k = scale * size; V3 Move(double sign, double f) => (apart * (sign * gap / 2) + new V3(Math.Sin(clock * 7.1 * f), Math.Sin(clock * 8.3 * f + 1), 0) * shake) * k; V3 p = Move(-1, 1), q = Move(1, 1.13);
            one.Put(at + p.Turned(turn), turn, size); two.Put(at + q.Turned(turn), turn, size);
            for (int i = 0; i < Math.Min(forces.Length, Lines.Count); i++)
            {
                V3 x = at + (a[Lines[i].a] * k + p).Turned(turn), y = at + (b[Lines[i].b] * k + q).Turned(turn); var d = (y - x).Unit;
                forces[i].Show(x + d * (0.27 * k), y - d * (0.27 * k), Math.Max(thick * size, 0.02) * Math.Max(0, 1 - gap / 3) * (Lines[i].colour == London ? Math.Max(0.45, 1.1 - 0.75 * (Between(Lines[i].a, Lines[i].b) - 2.35)) : 1.5));
            }
        }
        public bool Visible { set { one.Visible = two.Visible = value; if (!value) foreach (var f in forces) f.Hide(); } }
    }

    /// <summary>Particles of a gas in a space. Their number shows how many there are.</summary>
    static class OrganicGas
    {
        static double Wave(double t) { t -= Math.Floor(t); return t < 0.5 ? 2 * t : 2 - 2 * t; }
        /// <summary>A number from 0 to 1 that looks random, but is always the same for the same dot.</summary>
        static double Any(int i, int k) { double x = Math.Sin(i * 12.9898 + k * 78.233) * 43758.5453; return x - Math.Floor(x); }
        public static void Fill(List<Dot> dots, V3 low, V3 high, int n, double clock, double size, string colour, double speed = 1, int first = 0, double alpha = 0.9)
        {
            for (int i = first; i < first + n; i++)
            {
                double w = clock * speed;
                dots.Add(new Dot { At = new V3(low.X + (high.X - low.X) * Wave(Any(i, 0) + w * (0.12 + 0.16 * Any(i, 3))), low.Y + (high.Y - low.Y) * Wave(Any(i, 1) + w * (0.12 + 0.16 * Any(i, 4))), low.Z + (high.Z - low.Z) * Wave(Any(i, 2) + w * (0.1 + 0.12 * Any(i, 5)))), Size = size, Alpha = alpha, Colour = colour });
            }
        }
    }
}
