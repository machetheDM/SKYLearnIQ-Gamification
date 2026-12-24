using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    public enum AtpMatterForce { London, Dipole, Hydrogen }

    /// <summary>A molecule in space, in ångström, and a second one next to it at the distance that the forces between them give.</summary>
    class AtpMatterMolecule
    {
        public readonly string[] El; public readonly V3[] At; public readonly (int a, int b, int order)[] Bonds; public AtpMatterForce Force;
        /// <summary>The C and the O atom of a C=O group, or −1.</summary>
        public readonly int Carbon = -1, Double = -1;
        /// <summary>H atoms bonded to N, O or F, with that atom, and all N, O and F atoms.</summary>
        public readonly (int h, int on)[] Donors; public readonly int[] Acceptors;

        // ---- the pair
        public V3[] A, B; public readonly List<(int a, int b)> Lines = new List<(int, int)>(); public V3 Apart; public double Width, Height;

        AtpMatterMolecule(string[] el, V3[] at, (int, int, int)[] bonds)
        {
            El = el; var mid = Middle(at); At = at.Select(p => p - mid).ToArray(); Bonds = bonds;
            Acceptors = Enumerable.Range(0, el.Length).Where(i => el[i] == "N" || el[i] == "O" || el[i] == "F").ToArray();
            Donors = Bonds.Select(b => el[b.a] == "H" ? (h: b.a, on: b.b) : (h: b.b, on: b.a)).Where(d => el[d.h] == "H" && Acceptors.Contains(d.on)).ToArray();
            foreach (var b in Bonds) if (b.order == 2) { Carbon = el[b.a] == "C" ? b.a : b.b; Double = b.a + b.b - Carbon; }
            Force = Donors.Length > 0 ? AtpMatterForce.Hydrogen : Double >= 0 ? AtpMatterForce.Dipole : AtpMatterForce.London;
        }

        public static AtpMatterMolecule Get(string name)
        {
            // Bond lengths in ångström and angles in degrees from data tables.
            AtpMatterMolecule Small(string el, double length, double angle, int n)
            {
                // The H atoms lie on a cone around z, with this angle between any two of them.
                double half = n == 2 ? angle * Math.PI / 360 : n == 1 ? 0 : Math.Asin(Math.Sin(angle * Math.PI / 360) * 2 / Math.Sqrt(3)); var at = new List<V3> { V3.Zero };
                for (int i = 0; i < n; i++) { double a = 2 * Math.PI * i / n; at.Add(new V3(Math.Sin(half) * Math.Cos(a), -Math.Cos(half), Math.Sin(half) * Math.Sin(a)) * length); }
                return new AtpMatterMolecule(new[] { el }.Concat(Enumerable.Repeat("H", n)).ToArray(), at.ToArray(), Enumerable.Range(1, n).Select(i => (0, i, 1)).ToArray());
            }
            if (name == "water") return Small("O", 0.96, 104.5, 2);
            if (name == "ammonia") return Small("N", 1.01, 106.7, 3);
            if (name == "hydrogen fluoride") return Small("F", 0.92, 0, 1);
            var m = OrganicNames.Get(name); return new AtpMatterMolecule(m.Atoms.Select(a => a.El).ToArray(), m.Atoms.Select(a => name == "methane" ? a.At.Turned(new V3(25, 35, 0)) : a.At).ToArray(), m.Bonds.ToArray()); // so that all four H atoms of methane can be seen
        }

        static V3 Middle(V3[] p) => new V3((p.Min(q => q.X) + p.Max(q => q.X)) / 2, (p.Min(q => q.Y) + p.Max(q => q.Y)) / 2, (p.Min(q => q.Z) + p.Max(q => q.Z)) / 2);
        /// <summary>Atoms of two molecules don't come nearer than this, unless a hydrogen bond pulls them together.</summary>
        static double Near(string x, string y) => x == "H" && y == "H" ? 2.4 : x == "H" || y == "H" ? 2.65 : 3.3;
        double Clash(V3[] b, Func<int, int, bool> skip = null)
        { double worst = 0; for (int i = 0; i < A.Length; i++) for (int j = 0; j < b.Length; j++) if (skip == null || !skip(i, j)) worst = Math.Max(worst, Near(El[i], El[j]) - (A[i] - b[j]).Length); return worst; }

        /// <summary>Puts a second molecule next to the first one.</summary>
        public AtpMatterMolecule Pair()
        {
            A = At.ToArray(); Lines.Clear(); double best = 1e9;
            if (Force == AtpMatterForce.London)
            {
                // Side by side, as near as the H atoms allow.
                for (double x = -1.6; x <= 1.61; x += 0.4) for (int roll = 0; roll < 360; roll += 45)
                {
                    var turned = At.Select(p => p.Turned(new V3(roll, 0, 0))).ToArray();
                    for (double y = 2.5; y < 8; y += 0.15) { var by = new V3(x, y, 0); var there = turned.Select(p => p + by).ToArray(); if (Clash(there) > 0) continue; double bad = y + 0.1 * Math.Abs(x); if (bad < best) { best = bad; B = there; } break; }
                }
                for (int i = 0; i < A.Length; i++) for (int j = 0; j < B.Length; j++) if (El[i] == "H" && El[j] == "H" && (A[i] - B[j]).Length < 3.25) Lines.Add((i, j));
                Apart = V3.Up;
            }
            else if (Force == AtpMatterForce.Dipole)
            {
                // The C=O groups lie side by side and point in opposite ways.
                var d = (A[Double] - A[Carbon]).Unit; var s = V3.Cross(d, new V3(0, 0, 1)).Unit; V3 way = V3.Up;
                for (int k = 0; k < 24; k++)
                {
                    double w = k * Math.PI / 12; var n = s * Math.Cos(w) + new V3(0, 0, 1) * Math.Sin(w);
                    for (double far = 3.3; far < 7; far += 0.1) { var sum = A[Carbon] + A[Double] + n * far; var there = A.Select(p => sum - p).ToArray(); if (Clash(there) > 0) continue; double bad = far + Math.Abs(n.Z); if (bad < best) { best = bad; B = there; way = n; } break; }
                }
                var lie = new V3(-Math.Atan2(way.Z, way.Y) * 180 / Math.PI, 0, 0); A = A.Select(p => p.Turned(lie)).ToArray(); B = B.Select(p => p.Turned(lie)).ToArray();
                Lines.Add((Double, Carbon)); Lines.Add((Carbon, Double)); Apart = (Middle(B) - Middle(A)).Unit;
            }
            else if (Double >= 0)
            {
                // Two acid molecules hold each other at two places. One is the other, seen through the middle point.
                var (h, on) = Donors[0]; var sum = A[Double] + A[h] + (A[h] - A[on]).Unit * 1.75; B = A.Select(p => sum - p).ToArray(); Lines.Add((h, Double)); Lines.Add((Double, h)); Apart = (Middle(B) - Middle(A)).Unit;
            }
            else
            {
                // An H atom of one molecule points at a free electron pair of N, O or F in the other molecule.
                var (h, on) = Donors[0]; var u = (A[h] - A[on]).Unit; string el = El[on]; var place = A[h] + u * (el == "F" ? 1.6 : el == "N" ? 2.3 : 1.85); var mine = Bonds.Where(b => b.a == on || b.b == on).Select(b => b.a == on ? b.b : b.a).ToArray();
                double want = mine.Length == 1 ? 0.42 : mine.Length == 2 ? 0.58 : 1;
                for (int x = 0; x < 360; x += 30) for (int y = 0; y < 360; y += 45) for (int z = 0; z < 360; z += 30)
                {
                    var t = new V3(x, y, z); var sum = mine.Aggregate(V3.Zero, (v, i) => v + (A[i] - A[on]).Unit).Turned(t).Unit; double off = Math.Abs(V3.Dot(sum, u) - want); if (off > 0.25) continue;
                    var there = A.Select(p => (p - A[on]).Turned(t) + place).ToArray(); double bad = off + 0.25 * there.Max(p => Math.Abs(p.Z)) + 12 * Clash(there, (i, j) => (i == h || i == on) && (j == on || mine.Contains(j)));
                    if (bad < best) { best = bad; B = there; }
                }
                Lines.Add((h, on)); Apart = (Middle(B) - Middle(A)).Unit;
                var level = new V3(0, 0, -Math.Atan2(Apart.Y, Apart.X) * 180 / Math.PI); A = A.Select(p => p.Turned(level)).ToArray(); B = B.Select(p => p.Turned(level)).ToArray(); Apart = Apart.Turned(level);
            }
            var mid = Middle(A.Concat(B).ToArray()); A = A.Select(p => p - mid).ToArray(); B = B.Select(p => p - mid).ToArray(); var all = A.Concat(B).ToArray();
            Width = 2 * all.Max(p => p.X) + 1.4; Height = 2 * all.Max(p => p.Y) + 1.4; return this;
        }
    }

    /// <summary>Draws one molecule as balls and sticks: one surface for each element. It can show one molecule after another.</summary>
    class AtpMatterModel
    {
        static readonly Dictionary<string, double> size = new Dictionary<string, double> { ["H"] = 0.3, ["C"] = 0.42, ["N"] = 0.42, ["O"] = 0.42, ["F"] = 0.4 };
        readonly Shape[] balls; readonly Shape sticks;
        public V3 At, Turn;
        public AtpMatterModel(Scene scene) { balls = Enumerable.Range(0, 3).Select(_ => scene.Shape("FFFFFF")).ToArray(); sticks = scene.Shape("94A3B8"); }

        public void Load(AtpMatterMolecule m, V3[] at, double scale, int sides)
        {
            var points = new List<V3>(); var tri = new List<int>(); var kinds = m.El.Distinct().ToArray();
            for (int k = 0; k < balls.Length; k++)
            {
                points.Clear(); tri.Clear();
                if (k < kinds.Length) { balls[k].Colour = AtpMatterAtoms.Of[kinds[k]].Colour; for (int i = 0; i < at.Length; i++) if (m.El[i] == kinds[k]) OrganicArt.Sphere(points, tri, at[i] * scale, size[kinds[k]] * scale, sides); }
                balls[k].Set(points, tri);
            }
            points.Clear(); tri.Clear();
            foreach (var (a, b, order) in m.Bonds) foreach (var side in OrganicArt.Beside(at[b] - at[a], order, 0.24 * scale)) OrganicArt.Rod(points, tri, at[a] * scale + side, at[b] * scale + side, (order == 1 ? 0.12 : 0.08) * scale, 6);
            sticks.Set(points, tri);
        }
        public bool Visible { set { foreach (var b in balls) b.Visible = value && b.Points.Length > 0; sticks.Visible = value; } }
        public void Put(V3 at, V3 turn) { At = at; Turn = turn; foreach (var s in balls) { s.At = at; s.Turn = turn; } sticks.At = at; sticks.Turn = turn; }
    }
}
