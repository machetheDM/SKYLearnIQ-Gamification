using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>Molecules and ions as balls, for the boards and the lens of the ions experiments. An oxygen atom has a radius of 0,2.</summary>
    static class AtpIonsAtoms
    {
        public const string O = "D7263D", H = "B4C0CD", Mn = "8B5CF6", Fe = "C77B1E", Cr = "0E9F6E", Ag = "8FA0B0", C = "4B5563", N = "2F55E0", Cl = "22A652", S = "EAB308", Na = "9254DE", K = "7038B8", Proton = "F59E0B";

        static readonly Dictionary<string, (double x, double y, double r, string colour)[]> kinds = new Dictionary<string, (double, double, double, string)[]>
        {
            ["H₂O"] = new[] { (0.0, 0.0, 0.2, O), (0.17, 0.17, 0.12, H), (-0.17, 0.17, 0.12, H) },
            ["H₃O⁺"] = new[] { (0.0, 0.0, 0.2, O), (0.0, 0.25, 0.12, H), (0.21, -0.13, 0.12, H), (-0.21, -0.13, 0.12, H) },
            ["OH⁻"] = new[] { (0.0, 0.0, 0.2, O), (0.24, 0.06, 0.12, H) },
            ["H₂"] = new[] { (-0.1, 0.0, 0.13, H), (0.1, 0.0, 0.13, H) },
            ["Cl₂"] = new[] { (-0.19, 0.0, 0.25, Cl), (0.19, 0.0, 0.25, Cl) },
            ["HCl"] = new[] { (0.0, 0.0, 0.26, Cl), (0.31, 0.0, 0.12, H) },
            ["CO₂"] = new[] { (0.0, 0.0, 0.17, C), (0.29, 0.0, 0.18, O), (-0.29, 0.0, 0.18, O) },
            ["SO₂"] = new[] { (0.0, 0.05, 0.22, S), (0.26, -0.12, 0.18, O), (-0.26, -0.12, 0.18, O) },
            ["NH₃"] = new[] { (0.0, 0.0, 0.2, N), (0.12, 0.21, 0.12, H), (0.12, -0.21, 0.12, H), (0.24, 0.0, 0.12, H) },
            ["NH₄⁺"] = new[] { (0.0, 0.0, 0.2, N), (0.17, 0.17, 0.12, H), (-0.17, 0.17, 0.12, H), (0.17, -0.17, 0.12, H), (-0.17, -0.17, 0.12, H) },
            ["Cl⁻"] = new[] { (0.0, 0.0, 0.26, Cl) },
            ["Na⁺"] = new[] { (0.0, 0.0, 0.18, Na) },
            ["K⁺"] = new[] { (0.0, 0.0, 0.22, K) },
            ["H⁺"] = new[] { (0.0, 0.0, 0.12, Proton) },
            ["NO₃⁻"] = new[] { (0.0, 0.0, 0.17, N), (0.0, 0.28, 0.18, O), (0.24, -0.14, 0.18, O), (-0.24, -0.14, 0.18, O) },
            ["SO₄²⁻"] = new[] { (0.0, 0.0, 0.2, S), (0.2, 0.2, 0.18, O), (-0.2, 0.2, 0.18, O), (0.2, -0.2, 0.18, O), (-0.2, -0.2, 0.18, O) },
            ["CH₃COO⁻"] = new[] { (-0.24, 0.0, 0.18, C), (0.02, 0.0, 0.17, C), (0.17, 0.23, 0.18, O), (0.17, -0.23, 0.18, O), (-0.42, 0.1, 0.1, H), (-0.42, -0.1, 0.1, H) },
            ["CH₃COOH"] = new[] { (-0.24, 0.0, 0.18, C), (0.02, 0.0, 0.17, C), (0.17, 0.23, 0.18, O), (0.17, -0.23, 0.18, O), (-0.42, 0.1, 0.1, H), (-0.42, -0.1, 0.1, H), (0.38, -0.23, 0.12, H) },
            ["(COO)₂²⁻"] = new[] { (0.0, 0.14, 0.17, C), (0.0, -0.14, 0.17, C), (0.22, 0.3, 0.18, O), (-0.22, 0.3, 0.18, O), (0.22, -0.3, 0.18, O), (-0.22, -0.3, 0.18, O) },
            ["(COOH)₂"] = new[] { (0.0, 0.14, 0.17, C), (0.0, -0.14, 0.17, C), (0.22, 0.3, 0.18, O), (-0.22, 0.3, 0.18, O), (0.22, -0.3, 0.18, O), (-0.22, -0.3, 0.18, O), (0.44, 0.33, 0.12, H), (0.44, -0.33, 0.12, H) },
            ["Mg"] = new[] { (0.0, 0.0, 0.28, "8A97A6") },
            ["MgCl₂"] = new[] { (0.0, 0.0, 0.16, "8A97A6"), (-0.4, 0.0, 0.25, Cl), (0.4, 0.0, 0.25, Cl) },
            ["MnO₂"] = new[] { (0.0, 0.0, 0.2, Mn), (-0.35, 0.0, 0.18, O), (0.35, 0.0, 0.18, O) },
            ["MnCl₂"] = new[] { (0.0, 0.0, 0.17, Mn), (-0.41, 0.0, 0.25, Cl), (0.41, 0.0, 0.25, Cl) },
            ["MnO₄⁻"] = new[] { (0.0, 0.0, 0.2, Mn), (0.21, 0.21, 0.18, O), (-0.21, 0.21, 0.18, O), (0.21, -0.21, 0.18, O), (-0.21, -0.21, 0.18, O) },
            ["Mn²⁺"] = new[] { (0.0, 0.0, 0.18, Mn) }, ["Fe²⁺"] = new[] { (0.0, 0.0, 0.2, Fe) }, ["Fe³⁺"] = new[] { (0.0, 0.0, 0.17, Fe) }, ["Cr³⁺"] = new[] { (0.0, 0.0, 0.18, Cr) },
            ["Cr₂O₇²⁻"] = new[] { (-0.32, 0.0, 0.19, Cr), (0.32, 0.0, 0.19, Cr), (0.0, 0.12, 0.17, O), (-0.36, 0.31, 0.17, O), (0.36, 0.31, 0.17, O), (-0.36, -0.31, 0.17, O), (0.36, -0.31, 0.17, O), (-0.63, 0.0, 0.17, O), (0.63, 0.0, 0.17, O) },
            ["NaOH"] = new[] { (-0.36, 0.0, 0.18, Na), (0.0, 0.0, 0.2, O), (0.24, 0.06, 0.12, H) }, ["NaCl"] = new[] { (-0.24, 0.0, 0.18, Na), (0.2, 0.0, 0.26, Cl) }, ["AgCl"] = new[] { (-0.23, 0.0, 0.21, Ag), (0.21, 0.0, 0.26, Cl) },
            ["AgNO₃"] = new[] { (-0.42, 0.0, 0.21, Ag), (0.2, 0.0, 0.17, N), (0.2, 0.28, 0.18, O), (0.44, -0.14, 0.18, O), (-0.04, -0.14, 0.18, O) },
            ["NaNO₃"] = new[] { (-0.42, 0.0, 0.18, Na), (0.2, 0.0, 0.17, N), (0.2, 0.28, 0.18, O), (0.44, -0.14, 0.18, O), (-0.04, -0.14, 0.18, O) },
            ["CO₃²⁻"] = new[] { (0.0, 0.0, 0.17, C), (0.27, 0.0, 0.18, O), (-0.14, 0.25, 0.18, O), (-0.14, -0.25, 0.18, O) },
            ["HCO₃⁻"] = new[] { (0.0, 0.0, 0.17, C), (0.27, 0.0, 0.18, O), (-0.14, 0.25, 0.18, O), (-0.14, -0.25, 0.18, O), (0.42, 0.15, 0.12, H) },
            ["HCOO⁻"] = new[] { (0.0, 0.0, 0.17, C), (0.17, 0.22, 0.18, O), (0.17, -0.22, 0.18, O), (-0.24, 0.0, 0.12, H) },
            ["HCOOH"] = new[] { (0.0, 0.0, 0.17, C), (0.17, 0.22, 0.18, O), (0.17, -0.22, 0.18, O), (-0.24, 0.0, 0.12, H), (0.38, -0.22, 0.12, H) },
            ["OCl⁻"] = new[] { (-0.14, 0.0, 0.24, Cl), (0.2, 0.0, 0.19, O) },
            ["HOCl"] = new[] { (-0.14, 0.0, 0.24, Cl), (0.2, 0.0, 0.19, O), (0.34, 0.19, 0.12, H) },
            ["CH₃NH₂"] = new[] { (-0.18, 0.0, 0.18, C), (0.14, 0.0, 0.19, N), (-0.36, 0.1, 0.1, H), (-0.36, -0.1, 0.1, H), (0.25, 0.2, 0.12, H), (0.25, -0.2, 0.12, H) },
            ["CH₃NH₃⁺"] = new[] { (-0.18, 0.0, 0.18, C), (0.14, 0.0, 0.19, N), (-0.36, 0.1, 0.1, H), (-0.36, -0.1, 0.1, H), (0.25, 0.2, 0.12, H), (0.25, -0.2, 0.12, H), (0.38, 0.0, 0.12, H) },
            ["C₆H₅NH₂"] = new[] { (-0.06, 0.0, 0.12, C), (-0.16, 0.17, 0.12, C), (-0.36, 0.17, 0.12, C), (-0.46, 0.0, 0.12, C), (-0.36, -0.17, 0.12, C), (-0.16, -0.17, 0.12, C), (0.18, 0.0, 0.17, N), (0.28, 0.17, 0.11, H), (0.28, -0.17, 0.11, H) },
            ["C₆H₅NH₃⁺"] = new[] { (-0.06, 0.0, 0.12, C), (-0.16, 0.17, 0.12, C), (-0.36, 0.17, 0.12, C), (-0.46, 0.0, 0.12, C), (-0.36, -0.17, 0.12, C), (-0.16, -0.17, 0.12, C), (0.18, 0.0, 0.17, N), (0.28, 0.17, 0.11, H), (0.28, -0.17, 0.11, H), (0.38, 0.0, 0.11, H) },
        };
        public static bool Has(string kind) => kinds.ContainsKey(kind);

        public static void Draw(List<Dot> dots, V3 at, string kind, double size, double turn = 0)
        {
            double c = Math.Cos(turn), s = Math.Sin(turn);
            foreach (var (x, y, r, colour) in kinds[kind]) dots.Add(new Dot { At = at + new V3(x * c - y * s, x * s + y * c, 0) * size, Size = r * size, Alpha = 1, Colour = colour });
        }
    }

    /// <summary>The white board of the exam scenes, with words and molecules on it. u is right and v is up from its middle. It is 5,4 wide and 2,5 high.</summary>
    class AtpIonsBoard
    {
        readonly Scene scene; readonly List<Sign> words = new List<Sign>(); readonly List<Shape> shapes = new List<Shape>();
        readonly double middle;
        public readonly Prop Prop;
        public AtpIonsBoard(Scene scene, double x, double z, double scale = 1) { this.scene = scene; Prop = scene.Add("AcidsBoard", x, 0, z); Prop.Scale = scale; middle = Prop.Model.Anchors["Face"].Y; }

        public bool Visible { get => Prop.Visible; set { Prop.Visible = value; foreach (var w in words) w.Visible = value; foreach (var s in shapes) s.Visible = value; } }
        public V3 Local(double u, double v, double front = 0.07) => new V3(u, middle + v, -front);
        public V3 At(double u, double v, double front = 0.28) => Prop.Place(Local(u, v, front));

        public Sign Words(double u, double v, double size, string colour = "0F172A", string text = "")
        {
            var s = new Sign { Id = "t" + (scene.Signs.Count + 1), Text = text, Size = size * Prop.Scale, Colour = colour, Parent = Prop, At = Local(u, v) };
            scene.Signs.Add(s); words.Add(s); return s;
        }

        /// <summary>A coloured rectangle on the board, behind the words.</summary>
        public Shape Patch(double u, double v, double wide, double high, string colour, double front = 0.012)
        { var s = scene.Shape(colour, 1, true).Panel(wide, high); s.Parent = Prop; s.At = Local(u, v, front); shapes.Add(s); return s; }

        public void Ball(double u, double v, double r, string colour, double front = 0.34) { if (r > 0.004) scene.Dots.Add(new Dot { At = At(u, v, front), Size = r * Prop.Scale, Colour = colour, Alpha = 1 }); }
        public void Molecule(double u, double v, string kind, double size, double turn = 0) { if (size > 0.02) AtpIonsAtoms.Draw(scene.Dots, At(u, v), kind, size * Prop.Scale, turn); }
    }

    /// <summary>
    /// A magnifying glass over a drop of solution. Particles drift about. In the middle, two of them now and then react: a
    /// proton (orange) goes from one to the other, and later it goes back.
    /// </summary>
    class AtpIonsLens
    {
        class Bit { public string Kind; public double X, Y, VX, VY, Turn, Spin, Size; public bool Gone; }
        readonly List<Bit> bits = new List<Bit>(); readonly Scene scene; readonly Prop glass; readonly double size;
        readonly Sign[] key = new Sign[4]; readonly Sign giver, taker; readonly Random random = new Random(11);
        const double Room = 0.86, Small = 0.3, Large = 0.62;
        string[] names = new string[0];
        double clock;
        /// <summary>The giver becomes the third name and the taker the fourth.</summary>
        (string giver, string taker, string left, string made)? pair;

        public AtpIonsLens(Scene scene, double x, double y, double z, double handle, double size)
        {
            this.scene = scene; this.size = size;
            glass = scene.Add("AcidLens", x, y, z); glass.Turn = new V3(0, 0, handle); glass.Scale = size;
            for (int i = 0; i < 4; i++) key[i] = scene.Label("", x, y, z, 0.24 * size);
            giver = scene.Label("", x, y, z, 0.2 * size, "9A3412"); taker = scene.Label("", x, y, z, 0.2 * size, "9A3412");
        }

        public bool Visible { get => glass.Visible; set { glass.Visible = giver.Visible = taker.Visible = value; foreach (var k in key) k.Visible = value; } }
        public int Count(string kind) => bits.Count(b => b.Kind == kind && !b.Gone);

        public void React(string giver, string taker, string left, string made) { if (pair == null || pair.Value.giver != giver || pair.Value.taker != taker) clock = 0; pair = (giver, taker, left, made); }

        /// <summary>The particles that should be in view now, and the names in the key.</summary>
        public void Set(string[] names, params (string kind, int count)[] what)
        {
            this.names = names;
            foreach (var b in bits) if (what.All(w => w.kind != b.Kind)) b.Gone = true;
            foreach (var (kind, count) in what)
            {
                int have = Count(kind);
                for (; have < count; have++) { double a = random.NextDouble() * 6.283, r = 0.45 + 0.4 * Math.Sqrt(random.NextDouble()); bits.Add(new Bit { Kind = kind, X = r * Math.Cos(a), Y = r * Math.Sin(a), Turn = random.NextDouble() * 6.3, Spin = random.NextDouble() - 0.5 }); }
                for (; have > count; have--) bits.Last(b => b.Kind == kind && !b.Gone).Gone = true;
            }
        }

        V3 At(double x, double y, double front) => glass.At + new V3(x, y, -front) * size;

        public void Step(double dt)
        {
            if (!Visible) return;
            for (int i = 0; i < 4; i++)
            {
                double x = (i - (names.Length - 1) / 2.0) * 0.9; bool on = i < names.Length;
                key[i].Text = on ? names[i] : ""; key[i].Size = (names.Any(n => n.Length > 6) ? 0.2 : 0.24) * size; key[i].At = At(x, -1.62, 0);
                if (on) AtpIonsAtoms.Draw(scene.Dots, At(x, -1.32, 0), names[i], Small * 1.1 * size);
            }
            bits.RemoveAll(b => (b.Size = Math.Min(1, Math.Max(0, b.Size + (b.Gone ? -3 : 3) * dt))) <= 0 && b.Gone);
            for (int i = 0; i < bits.Count; i++)
            {
                var b = bits[i];
                b.VX += (random.NextDouble() - 0.5) * 4 * dt; b.VY += (random.NextDouble() - 0.5) * 4 * dt;
                void Push(double dx, double dy, double reach, Bit o)
                {
                    double d2 = dx * dx + dy * dy; if (d2 > reach * reach || d2 < 1e-6) return;
                    double k = (reach - Math.Sqrt(d2)) * 14 * dt / Math.Sqrt(d2); b.VX += dx * k; b.VY += dy * k;
                    if (o != null) { o.VX -= dx * k; o.VY -= dy * k; }
                }
                for (int j = 0; j < i; j++) Push(b.X - bits[j].X, b.Y - bits[j].Y, 0.24, bits[j]);
                if (pair != null) Push(b.X, b.Y * 1.5, 0.62, null);        // room for the pair in the middle
                double speed = Math.Sqrt(b.VX * b.VX + b.VY * b.VY); if (speed > 0.4) { b.VX *= 0.4 / speed; b.VY *= 0.4 / speed; }
                b.X += b.VX * dt; b.Y += b.VY * dt; b.Turn += b.Spin * dt;
                double r = Math.Sqrt(b.X * b.X + b.Y * b.Y);
                if (r > Room) { b.X *= Room / r; b.Y *= Room / r; double away = (b.VX * b.X + b.VY * b.Y) / (Room * Room); if (away > 0) { b.VX -= 2 * away * b.X; b.VY -= 2 * away * b.Y; } }
                AtpIonsAtoms.Draw(scene.Dots, At(b.X, b.Y, 0.03 + i % 5 * 0.01), b.Kind, Small * size * b.Size, b.Turn);
            }
            Pair(dt);
        }

        /// <summary>The seats of the proton, compared with the middle of its owner, in the units of AtpIonsAtoms.</summary>
        void Pair(double dt)
        {
            giver.Text = taker.Text = ""; if (pair == null) return;
            var (g, t, left, made) = pair.Value; clock = (clock + dt) % 7.2;
            double Part(double a, double b) { double k = Math.Min(1, Math.Max(0, (clock - a) / (b - a))); return k * k * (3 - 2 * k); }
            double over = Part(1.6, 2.6) - Part(5.4, 6.4), near = 0.33 - 0.07 * (Part(0.8, 1.6) - Part(2.6, 3.4) + Part(4.6, 5.4) - Part(6.4, 7.2));
            // The giver stands on the left with its proton to the right. The taker turns its open side to the left.
            bool water = g == "H₂O";
            AtpIonsAtoms.Draw(scene.Dots, At(-near, 0, 0.16), left, Large * size, water ? 2.6 : 0);
            AtpIonsAtoms.Draw(scene.Dots, At(near, 0, 0.16), t, Large * size, t == "H₂O" ? -1.57 : t == "NH₃" ? 0 : Math.PI);
            var from = new V3(-near, 0, 0) + new V3(water ? 0.25 : 0.38, water ? 0 : left == "OCl⁻" ? 0.02 : -0.22, 0) * Large; var to = new V3(near, 0, 0) - new V3(t == "H₂O" || t == "NH₃" ? 0.27 : 0.38, 0, 0) * Large;
            var p = V3.Lerp(from, to, over);
            scene.Dots.Add(new Dot { At = At(p.X, p.Y, 0.2), Size = 0.13 * Large * size, Colour = AtpIonsAtoms.Proton, Alpha = 1 });
            giver.Text = over < 0.5 ? g : left; taker.Text = over < 0.5 ? t : made;
            giver.At = At(-near - (giver.Text.Length > 5 ? 0.14 : 0.02), 0.36, 0.2); taker.At = At(near + (taker.Text.Length > 5 ? 0.14 : 0.02), 0.36, 0.2);
        }
    }
}
