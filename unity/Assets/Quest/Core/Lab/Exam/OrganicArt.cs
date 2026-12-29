using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>Colours, letters and small surfaces that the organic exam problems share. The colour of an atom is the same in space and on the page.</summary>
    static class OrganicArt
    {
        static readonly Dictionary<string, (string ball, string ink, double r)> looks = new Dictionary<string, (string, string, double)>
        {
            ["C"] = ("2B2F36", "111827", 0.36), ["H"] = ("F8FAFC", "64748B", 0.25), ["O"] = ("DC2626", "DC2626", 0.35), ["Cl"] = ("16A34A", "15803D", 0.43), ["Br"] = ("9A3412", "9A3412", 0.47), ["Na"] = ("7C3AED", "6D28D9", 0.42)
        };
        public static readonly string[] Elements = looks.Keys.ToArray();
        public static string Ball(string el) => looks[el].ball;
        public static string Ink(string el) => looks[el].ink;
        public static double Radius(string el) => looks[el].r;

        /// <summary>The turn that points something upright along d.</summary>
        public static V3 Along(V3 d) { d = d.Unit; return new V3(Math.Acos(Math.Max(-1, Math.Min(1, d.Y))) * 180 / Math.PI, Math.Atan2(d.X, d.Z) * 180 / Math.PI, 0); }

        // ---- letters, drawn as strokes in a box that is 1 high
        static (double, double)[] Arc(double cx, double cy, double rx, double ry, double from, double to, int n = 12) => Enumerable.Range(0, n + 1).Select(i => { double a = (from + (to - from) * i / n) * Math.PI / 180; return (cx + rx * Math.Cos(a), cy + ry * Math.Sin(a)); }).ToArray();
        static readonly Dictionary<char, (double x, double y)[][]> strokes = new Dictionary<char, (double, double)[][]>
        {
            ['C'] = new[] { Arc(0, 0, 0.36, 0.5, 48, 312, 14) }, ['O'] = new[] { Arc(0, 0, 0.4, 0.5, 0, 360, 18) },
            ['H'] = new[] { new[] { (-0.32, -0.5), (-0.32, 0.5) }, new[] { (0.32, -0.5), (0.32, 0.5) }, new[] { (-0.32, 0.0), (0.32, 0.0) } },
            ['B'] = new[] { new[] { (-0.28, -0.5), (-0.28, 0.5) }, new[] { (-0.28, 0.5), (0.02, 0.5) }.Concat(Arc(0.02, 0.26, 0.24, 0.24, 90, -90, 7)).Concat(new[] { (-0.28, 0.02) }).ToArray(), new[] { (0.02, 0.02) }.Concat(Arc(0.05, -0.24, 0.27, 0.26, 90, -90, 7)).Concat(new[] { (-0.28, -0.5) }).ToArray() },
            ['N'] = new[] { new[] { (-0.32, -0.5), (-0.32, 0.5), (0.32, -0.5), (0.32, 0.5) } },
            ['r'] = new[] { new[] { (-0.12, 0.2), (-0.12, -0.5) }, new[] { (-0.12, -0.02), (-0.02, 0.15), (0.16, 0.19) } },
            ['l'] = new[] { new[] { (0.0, 0.52), (0.0, -0.38), (0.05, -0.48), (0.14, -0.5) } },
            ['a'] = new[] { Arc(0, -0.17, 0.2, 0.32, 0, 360, 12), new[] { (0.2, 0.17), (0.2, -0.5) } },
            ['+'] = new[] { new[] { (-0.22, 0.0), (0.22, 0.0) }, new[] { (0.0, -0.22), (0.0, 0.22) } }, ['-'] = new[] { new[] { (-0.2, 0.0), (0.2, 0.0) } }
        };

        /// <summary>A symbol such as Br in one flat surface. Its first letter is in the middle, where the bond arrives.</summary>
        public static Shape Letters(this Shape s, string text, double height, int charge = 0)
        {
            var points = new List<V3>(); var tri = new List<int>(); double x = 0;
            foreach (char c in text) { Write(points, tri, strokes[c], x, 0, height, 0.075); x += c == 'B' || c == 'N' || c == 'C' ? 0.6 : 0.5; }
            if (charge != 0) Write(points, tri, strokes[charge > 0 ? '+' : '-'], x + 0.15, 0.5, height, 0.06);
            return s.Set(points, tri);
        }
        static void Write(List<V3> points, List<int> tri, (double x, double y)[][] glyph, double x, double y, double height, double pen)
        {
            foreach (var line in glyph) for (int i = 1; i < line.Length; i++)
                Line(points, tri, new V3(x + line[i - 1].x, y + line[i - 1].y, 0) * height, new V3(x + line[i].x, y + line[i].y, 0) * height, pen * height, pen * height * 0.5);
        }
        /// <summary>A flat line that faces the viewer.</summary>
        public static void Line(List<V3> points, List<int> tri, V3 a, V3 b, double half, double over = 0)
        {
            var d = (b - a).Unit; var n = new V3(-d.Y, d.X, 0) * half; a = a - d * over; b = b + d * over; int k = points.Count;
            points.AddRange(new[] { a - n, a + n, b + n, b - n }); tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
        }

        public static void Sphere(List<V3> points, List<int> tri, V3 at, double r, int sides = 14)
        {
            int rows = sides / 2;
            for (int i = 0; i <= rows; i++) for (int k = 0; k < sides; k++)
            {
                double a = Math.PI * i / rows, b = 2 * Math.PI * k / sides; points.Add(at + new V3(Math.Sin(a) * Math.Cos(b), -Math.Cos(a), Math.Sin(a) * Math.Sin(b)) * r);
                if (i == 0) continue; int n = points.Count - 1 - k, q = (k + 1) % sides; tri.AddRange(new[] { n + k - sides, n + k, n + q - sides, n + q - sides, n + k, n + q });
            }
        }
        public static void Rod(List<V3> points, List<int> tri, V3 from, V3 to, double r, int sides = 8)
        {
            var d = (to - from).Unit; var u = V3.Cross(d, Math.Abs(d.Y) < 0.9 ? V3.Up : new V3(1, 0, 0)).Unit; var v = V3.Cross(d, u);
            foreach (var at in new[] { from, to }) for (int k = 0; k < sides; k++)
            { double a = 2 * Math.PI * k / sides; points.Add(at + u * (Math.Cos(a) * r) + v * (Math.Sin(a) * r)); }
            int m = points.Count - 2 * sides;
            for (int k = 0; k < sides; k++) { int q = (k + 1) % sides; tri.AddRange(new[] { m + k, m + sides + k, m + q, m + q, m + sides + k, m + sides + q }); }
        }
        /// <summary>The rods of a bond: one, two or three side by side.</summary>
        public static IEnumerable<V3> Beside(V3 d, int order, double gap)
        { var side = V3.Cross(d.Unit, new V3(0, 0, 1)); side = side.Length < 0.1 ? V3.Up : side.Unit; for (int k = 0; k < order; k++) yield return side * ((k - (order - 1) / 2.0) * gap); }

        /// <summary>A white card with a thin edge, for formulae. Everything on it is just in front of z.</summary>
        public static void Card(Scene scene, double x, double y, double z, double width, double height, string edge = "94A3B8")
        {
            var rim = scene.Shape(edge); rim.Panel(width + 0.1, height + 0.1); rim.Bright = true; rim.At = new V3(x, y, z + 0.03);
            var card = scene.Shape("FFFFFF"); card.Panel(width, height); card.Bright = true; card.At = new V3(x, y, z);
        }
    }

    /// <summary>A flow diagram, as papers print it. The arrow of the reaction on the stage is blue.</summary>
    public class OrganicMap
    {
        const double Half = 0.36; readonly Scene scene; readonly Dictionary<string, (V3 at, double half, Sign sign)> boxes = new Dictionary<string, (V3, double, Sign)>(); readonly List<(Shape arrow, Sign number)> arrows = new List<(Shape, Sign)>();
        public OrganicMap(Scene scene, params (string name, double x, double y, double width)[] put)
        {
            this.scene = scene; List<V3> rim = new List<V3>(), card = new List<V3>(); List<int> a = new List<int>(), b = new List<int>();
            foreach (var (name, x, y, width) in put)
            {
                OrganicArt.Line(rim, a, new V3(x - width / 2 - 0.05, y, 0), new V3(x + width / 2 + 0.05, y, 0), Half + 0.05); OrganicArt.Line(card, b, new V3(x - width / 2, y, 0), new V3(x + width / 2, y, 0), Half);
                boxes[name] = (new V3(x, y, 0), width / 2, scene.Label(name, x, y, -0.12, 0.27));
            }
            scene.Shape("64748B", 1, true).Set(rim, a).At = new V3(0, 0, 0.03); scene.Shape("FFFFFF", 1, true).Set(card, b);
        }
        /// <summary>Adds an arrow between two boxes. Its number stands at the middle, moved by dx and dy.</summary>
        public void Arrow(string from, string to, string number, double dx, double dy, double shift = 0)
        {
            var (p, w, _) = boxes[from]; var (q, v, _) = boxes[to]; p = p + new V3(shift, 0, 0); q = q + new V3(shift, 0, 0); var d = (q - p).Unit;
            V3 Edge(V3 at, double half, V3 way) => at + way * Math.Min(Math.Abs(way.X) < 1e-6 ? 99 : half / Math.Abs(way.X), Math.Abs(way.Y) < 1e-6 ? 99 : Half / Math.Abs(way.Y));
            var a = Edge(p, w, d) + d * 0.08; var b = Edge(q, v, d * -1) - d * 0.1; var points = new List<V3>(); var tri = new List<int>(); var n = new V3(-d.Y, d.X, 0);
            OrganicArt.Line(points, tri, a, b - d * 0.2, 0.035); points.AddRange(new[] { b, b - d * 0.28 + n * 0.14, b - d * 0.28 - n * 0.14 }); tri.AddRange(new[] { points.Count - 3, points.Count - 2, points.Count - 1 });
            var mid = (a + b) * 0.5; arrows.Add((scene.Shape("475569", 1, true).Set(points, tri), scene.Label(number, mid.X + dx, mid.Y + dy, -0.12, 0.25, "475569")));
        }
        public void Name(string box, string text) => boxes[box].sign.Text = text;
        public void Light(int arrow) { for (int i = 0; i < arrows.Count; i++) { arrows[i].arrow.Colour = i == arrow ? "2563EB" : "475569"; arrows[i].number.Colour = i == arrow ? "1D4ED8" : "475569"; } }
    }

    /// <summary>One molecule, or a few that move together, as a ball-and-stick model.</summary>
    class OrganicModel
    {
        readonly Dictionary<string, Shape> balls = new Dictionary<string, Shape>(); readonly Shape sticks, halo; readonly Scene scene;
        public V3 At, Turn; public double Size = 1; public readonly double Scale;
        bool visible = true;
        public bool Visible { get => visible; set { visible = value; foreach (var s in All) s.Visible = value && s.Points.Length > 0; } }
        IEnumerable<Shape> All => balls.Values.Concat(new[] { sticks, halo });

        public OrganicModel(Scene scene, double scale) { this.scene = scene; Scale = scale; sticks = scene.Shape("94A3B8"); halo = scene.Shape("FACC15", 0.45); }

        /// <summary>Glow lists the atoms that get a yellow glow. Place moves each point before it is drawn.</summary>
        public OrganicModel Show(OrganicStructure m, Func<V3, V3> place = null, params int[] glow)
        {
            place ??= p => p; var at = m.Atoms.Select(a => place(a.At) * Scale).ToArray(); var points = new List<V3>(); var tri = new List<int>();
            foreach (var el in OrganicArt.Elements)
            {
                points.Clear(); tri.Clear();
                for (int i = 0; i < at.Length; i++) if (m.Atoms[i].El == el) OrganicArt.Sphere(points, tri, at[i], OrganicArt.Radius(el) * Scale);
                if (points.Count == 0 && !balls.ContainsKey(el)) continue;
                if (!balls.TryGetValue(el, out var s)) s = balls[el] = scene.Shape(OrganicArt.Ball(el));
                s.Set(points, tri);
            }
            points.Clear(); tri.Clear();
            foreach (var (a, b, order) in m.Bonds) foreach (var side in OrganicArt.Beside(at[b] - at[a], order, 0.21 * Scale)) OrganicArt.Rod(points, tri, at[a] + side, at[b] + side, (order == 1 ? 0.09 : 0.065) * Scale);
            sticks.Set(points, tri); Light(m, place, glow);
            return this;
        }
        public void Light(OrganicStructure m, Func<V3, V3> place, params int[] glow)
        {
            place ??= p => p; var points = new List<V3>(); var tri = new List<int>();
            foreach (int i in glow) OrganicArt.Sphere(points, tri, place(m.Atoms[i].At) * Scale, (OrganicArt.Radius(m.Atoms[i].El) + 0.17) * Scale);
            foreach (var (a, b, _) in m.Bonds) if (glow.Contains(a) && glow.Contains(b)) OrganicArt.Rod(points, tri, place(m.Atoms[a].At) * Scale, place(m.Atoms[b].At) * Scale, 0.3 * Scale, 12);
            halo.Set(points, tri); Visible = visible;
        }
        public void Put(V3 at, V3 turn, double size = 1) { At = at; Turn = turn; Size = size; foreach (var s in All) { s.At = at; s.Turn = turn; s.Scale = new V3(size, size, size); } }
        /// <summary>Where a point of the molecule, in ångström, is in the scene now.</summary>
        public V3 Point(V3 p) => At + (p * (Scale * Size)).Turned(Turn);
    }

    /// <summary>A structural formula drawn on the page.</summary>
    class OrganicPage
    {
        readonly Dictionary<string, Shape> letters = new Dictionary<string, Shape>(); readonly Shape lines, glow, groupInk, branchInk; readonly Scene scene; Sign groupKey, branchKey;
        double scale; V3 at; OrganicStructure now;
        public const string GroupColour = "C026D3", BranchColour = "EA580C";
        /// <summary>True draws the atoms and bonds of the functional group in magenta and the branches in orange, with a key under the formula.</summary>
        public bool Colours;
        public OrganicPage(Scene scene)
        {
            this.scene = scene; glow = scene.Shape("FDE047", 1, true); lines = scene.Shape("334155", 1, true); groupInk = scene.Shape(GroupColour, 1, true); branchInk = scene.Shape(BranchColour, 1, true);
        }

        /// <summary>The atoms that the colours mark: the functional group, and the branches, which are the carbon atoms off the main chain with their hydrogen atoms.</summary>
        public static (HashSet<int> group, HashSet<int> branch) Parts(OrganicStructure m)
        {
            var group = new HashSet<int>(m.Group); var branch = new HashSet<int>();
            for (int i = 0; i < m.Atoms.Count; i++) if (m.Atoms[i].El == "C" && !m.Atoms[i].Main && !group.Contains(i)) { branch.Add(i); foreach (var (n, _) in m.Next(i)) if (m.Atoms[n].El == "H") branch.Add(n); }
            return (group, branch);
        }
        /// <summary>0 for an ordinary bond, 1 for a bond of the functional group, 2 for a bond of a branch or to a branch.</summary>
        public static int Kind(OrganicStructure m, (HashSet<int> group, HashSet<int> branch) parts, int a, int b)
        {
            var (group, branch) = parts; bool ga = group.Contains(a), gb = group.Contains(b);
            if ((ga && gb) || (ga && m.Atoms[a].El != "C") || (gb && m.Atoms[b].El != "C")) return 1;
            bool ca = branch.Contains(a) && m.Atoms[a].El == "C", cb = branch.Contains(b) && m.Atoms[b].El == "C";
            return ca || cb ? 2 : 0;
        }

        /// <summary>Draws the formula in the middle of a space, as large as it fits but not larger than most for each bond.</summary>
        public void Show(OrganicStructure m, V3 at, double width, double height, double most = 0.85, params int[] light)
        {
            now = m; this.at = at; scale = Math.Min(most, Math.Min(width / (m.Width + 0.9), height / (m.Height + 0.9)));
            V3 P(int i) => new V3(m.Atoms[i].X, m.Atoms[i].Y, 0) * scale;
            var parts = Colours ? Parts(m) : (new HashSet<int>(), new HashSet<int>());
            int Ink(int i) => parts.Item1.Contains(i) ? 1 : parts.Item2.Contains(i) ? 2 : 0;
            var inks = Enumerable.Range(0, 3).Select(_ => (points: new List<V3>(), tri: new List<int>())).ToArray();
            void Put(List<V3> points, List<int> tri, Shape one, int i) { int k = points.Count; for (int j = 0; j < one.Points.Length; j += 3) points.Add(P(i) + new V3(one.Points[j], one.Points[j + 1], 0)); tri.AddRange(one.Triangles.Select(t => t + k)); }
            foreach (var el in OrganicArt.Elements)
            {
                var some = Enumerable.Range(0, m.Atoms.Count).Where(i => m.Atoms[i].El == el).ToArray(); if (some.Length == 0 && !letters.ContainsKey(el)) continue;
                if (!letters.TryGetValue(el, out var s)) s = letters[el] = scene.Shape(OrganicArt.Ink(el), 1, true);
                var one = new Shape().Letters(el, 0.5 * scale); var points = new List<V3>(); var tri = new List<int>(); int plain = 0;
                foreach (int i in some) { int ink = Ink(i); if (ink == 0) { Put(points, tri, one, i); plain++; } else Put(inks[ink].points, inks[ink].tri, one, i); }
                s.Set(points, tri); s.At = at - new V3(0, 0, 0.05); s.Visible = plain > 0;
            }
            foreach (var (a, b, order) in m.Bonds) { var d = (P(b) - P(a)).Unit; int kind = Colours ? Kind(m, parts, a, b) : 0; foreach (var side in OrganicArt.Beside(d, order, 0.15 * scale)) OrganicArt.Line(inks[kind].points, inks[kind].tri, P(a) + d * (0.35 * scale) + side, P(b) - d * (0.35 * scale) + side, (kind == 0 ? 0.028 : 0.045) * scale); }
            lines.Set(inks[0].points, inks[0].tri); lines.At = at - new V3(0, 0, 0.04);
            groupInk.Set(inks[1].points, inks[1].tri); groupInk.At = at - new V3(0, 0, 0.045); groupInk.Visible = inks[1].points.Count > 0;
            branchInk.Set(inks[2].points, inks[2].tri); branchInk.At = at - new V3(0, 0, 0.045); branchInk.Visible = inks[2].points.Count > 0;
            double low = m.Atoms.Min(x => x.Y) * scale - 0.55 * scale, size = Math.Max(0.2, 0.36 * scale);
            if (groupKey == null && Colours) { groupKey = scene.Label("", 0, 0, 0, 0.2, GroupColour); branchKey = scene.Label("", 0, 0, 0, 0.2, BranchColour); groupKey.Pixels = branchKey.Pixels = 13; }
            if (groupKey == null) { Light(light); return; }
            groupKey.Text = parts.Item1.Count > 0 ? "Functional group" : ""; branchKey.Text = parts.Item2.Count > 0 ? "Branch" : "";
            groupKey.Size = branchKey.Size = size; bool both = groupKey.Text != "" && branchKey.Text != "";
            groupKey.At = at + new V3(m.Atoms.Min(x => x.X) * scale + (both ? -0.2 : 0), low, -0.08); branchKey.At = at + new V3(m.Atoms.Max(x => x.X) * scale + (both ? 0.2 : 0), low, -0.08);
            if (!both) { groupKey.At = branchKey.At = at + new V3((m.Atoms.Min(x => x.X) + m.Atoms.Max(x => x.X)) / 2 * scale, low, -0.08); }
            keyOn = true; ShowKey(true); Light(light);
        }
        bool keyOn;
        void ShowKey(bool on) { if (groupKey == null) return; groupKey.Visible = on && keyOn && groupKey.Text != ""; branchKey.Visible = on && keyOn && branchKey.Text != ""; }
        public void Light(params int[] light)
        {
            var p = new List<V3>(); var t = new List<int>();
            foreach (int i in light) { var c = new V3(now.Atoms[i].X, now.Atoms[i].Y, 0) * scale; OrganicArt.Line(p, t, c - new V3(0.4 * scale, 0, 0), c + new V3(0.4 * scale, 0, 0), 0.4 * scale); }
            foreach (var (a, b, _) in now.Bonds) if (light.Contains(a) && light.Contains(b)) OrganicArt.Line(p, t, new V3(now.Atoms[a].X, now.Atoms[a].Y, 0) * scale, new V3(now.Atoms[b].X, now.Atoms[b].Y, 0) * scale, 0.22 * scale);
            glow.Set(p, t); glow.At = at - new V3(0, 0, 0.02); glow.Visible = light.Length > 0;
        }
        public bool Visible { set { foreach (var s in letters.Values) s.Visible = value && s.Points.Length > 0; lines.Visible = value; glow.Visible = value && glow.Points.Length > 0; groupInk.Visible = value && groupInk.Points.Length > 0; branchInk.Visible = value && branchInk.Points.Length > 0; ShowKey(value); } }
        public V3 Point(int atom) => at + new V3(now.Atoms[atom].X, now.Atoms[atom].Y, 0) * scale - new V3(0, 0, 0.06);
        public double Scale => scale;
    }

    /// <summary>A dashed line for an intermolecular force. Give its two ends each time that something moves.</summary>
    class OrganicForce
    {
        readonly Shape line; readonly double thick;
        public OrganicForce(Scene scene, string colour, double thick)
        {
            this.thick = thick; line = scene.Shape(colour, 1, true); var points = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i < 5; i++) OrganicArt.Rod(points, tri, new V3(0, (i + 0.14) / 5, 0), new V3(0, (i + 0.72) / 5, 0), 1, 6);
            line.Set(points, tri); line.Visible = false;
        }
        public string Colour { set => line.Colour = value; }
        public void Show(V3 from, V3 to, double strength = 1) { var d = to - from; line.Visible = thick * strength > 0.002 && d.Length > 0.02; line.At = from; line.Turn = OrganicArt.Along(d); double r = thick * strength; line.Scale = new V3(r, d.Length, r); }
        public void Hide() => line.Visible = false;
    }
}
