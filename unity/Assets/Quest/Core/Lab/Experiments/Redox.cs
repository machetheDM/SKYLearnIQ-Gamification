using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>A metal and its ions, with the standard reduction potential from the CAPS data sheet (Table 4B).</summary>
    class Metal
    {
        public string Name, Symbol, Ion, Colour, Solution;
        public int Charge;
        public double Potential, MolarMass;
    }

    /// <summary>What the electrochemistry experiments share.</summary>
    static class Redox
    {
        public const double Faraday = 96500;
        public static readonly Metal[] Metals =
        {
            new Metal { Name = "Magnesium", Symbol = "Mg", Ion = "Mg²⁺", Charge = 2, Potential = -2.36, MolarMass = 24, Colour = "C5CACE", Solution = "DCECF4" },
            new Metal { Name = "Zinc", Symbol = "Zn", Ion = "Zn²⁺", Charge = 2, Potential = -0.76, MolarMass = 65, Colour = "9FA9B1", Solution = "DCECF4" },
            new Metal { Name = "Iron", Symbol = "Fe", Ion = "Fe²⁺", Charge = 2, Potential = -0.44, MolarMass = 56, Colour = "6A6E73", Solution = "BFDDB4" },
            new Metal { Name = "Lead", Symbol = "Pb", Ion = "Pb²⁺", Charge = 2, Potential = -0.13, MolarMass = 207, Colour = "5B626B", Solution = "DCECF4" },
            new Metal { Name = "Copper", Symbol = "Cu", Ion = "Cu²⁺", Charge = 2, Potential = 0.34, MolarMass = 63.5, Colour = "C9743F", Solution = "1565C8" },
            new Metal { Name = "Silver", Symbol = "Ag", Ion = "Ag⁺", Charge = 1, Potential = 0.80, MolarMass = 108, Colour = "DDE1E4", Solution = "DCECF4" }
        };
        public static Metal Get(string symbol) => Metals.First(m => m.Symbol == symbol);

        public const string Electron = "FFD400", Red = "DC2626", Black = "1F2937";

        /// <summary>Dots spread evenly along a path. The phase counts how many gaps they have moved.</summary>
        public static void Along(List<Dot> dots, IList<V3> path, double phase, int count, string colour, double size, bool bright = false)
        {
            double total = 0; for (int i = 1; i < path.Count; i++) total += (path[i] - path[i - 1]).Length;
            for (int n = 0; n < count; n++)
            {
                double t = (n + phase) / count, left = (t - Math.Floor(t)) * total; int i = 1;
                while (i < path.Count - 1 && left > (path[i] - path[i - 1]).Length) { left -= (path[i] - path[i - 1]).Length; i++; }
                double length = (path[i] - path[i - 1]).Length;
                dots.Add(new Dot { At = length < 1e-9 ? path[i] : V3.Lerp(path[i - 1], path[i], Math.Min(1, left / length)), Colour = colour, Size = size, Alpha = 1, Bright = bright });
            }
        }

        /// <summary>A number as an instrument shows it, always with the same number of decimals: 0,60.</summary>
        public static string Fixed(double n, int places)
        {
            string s = Text.Num(n, places); int comma = s.IndexOf(',');
            if (comma < 0) { comma = s.Length; s += ","; }
            return s.PadRight(comma + 1 + places, '0');
        }

        /// <summary>Puts the options of the choice questions in a random order, so that the right one isn't always first.</summary>
        public static void Shuffle(this IEnumerable<Question> questions, Random random)
        {
            foreach (var q in questions.Where(q => !q.IsNumber))
            {
                var order = Enumerable.Range(0, q.Options.Length).OrderBy(_ => random.Next()).ToList();
                q.Options = order.Select(i => q.Options[i]).ToArray();
                q.Right = order.IndexOf(q.Right);
                foreach (var s in q.Slips) s.Option = order.IndexOf(s.Option);
            }
        }

        /// <summary>A box of liquid 1 unit wide, deep and high, standing on its At. Stretch it with Scale.</summary>
        public static Shape Block(this Scene scene, string colour, double alpha)
        {
            const double h = 0.5;
            var p = new[] { new V3(-h, 0, -h), new V3(h, 0, -h), new V3(h, 1, -h), new V3(-h, 1, -h), new V3(-h, 0, h), new V3(h, 0, h), new V3(h, 1, h), new V3(-h, 1, h) };
            // Each face has its own corners, so that the edges stay sharp.
            int[][] faces = { new[] { 0, 3, 2, 1 }, new[] { 5, 6, 7, 4 }, new[] { 4, 7, 3, 0 }, new[] { 1, 2, 6, 5 }, new[] { 3, 7, 6, 2 }, new[] { 4, 0, 1, 5 } };
            return scene.Shape(colour, alpha).Set(faces.SelectMany(f => f.Select(i => p[i])), Enumerable.Range(0, 6).SelectMany(f => new[] { 0, 1, 2, 0, 2, 3 }.Select(i => f * 4 + i)));
        }
    }

    /// <summary>A lead between two terminals that can show electrons moving along it.</summary>
    class Lead
    {
        readonly Shape shape; readonly double slack;
        V3 from, to; bool set;
        public Lead(Scene scene, string colour, double slack = 0.3) { shape = scene.Shape(colour); this.slack = slack; shape.Visible = false; }
        public bool Visible { get => shape.Visible; set => shape.Visible = value; }
        public List<V3> Path { get; private set; } = new List<V3>();

        public Lead Join(V3 a, V3 b)
        {
            shape.Visible = true;
            if (set && (a - from).Length < 1e-6 && (b - to).Length < 1e-6) return this;
            set = true; from = a; to = b;
            shape.Cable(a, b, slack, 0.024);
            // The same curve that Cable draws.
            Path = Enumerable.Range(0, 17).Select(i => i / 16.0).Select(t => V3.Lerp(a, b, t) + V3.Up * (slack * 4 * t * (1 - t))).ToList();
            return this;
        }

        /// <summary>Electrons moving from the first end to the second, or back if forward is false.</summary>
        public void Carry(List<Dot> dots, double phase, bool forward, int count = 9, double size = 0.042)
        { if (Visible) Redox.Along(dots, Path, forward ? phase : -phase, count, Redox.Electron, size, true); }
    }
}
