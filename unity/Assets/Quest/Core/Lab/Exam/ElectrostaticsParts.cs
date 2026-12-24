using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A charged ball with plus or minus signs on its surface, and an insulating stand if it needs one.</summary>
    class ElectrostaticsBall
    {
        public const string Red = "E5484D", Blue = "3B7DE0", Metal = "C9CED6", Foam = "F4F4EE";
        public readonly Prop Ball, Stand;
        public readonly Sign Name;
        public readonly double Radius;
        readonly Shape plus, minus;
        readonly string plain;
        int signs = int.MinValue;

        public ElectrostaticsBall(Scene scene, string name, bool stand = true, bool foam = false)
        {
            Ball = scene.Add(foam ? "ElectrostaticsFoam" : "ElectrostaticsSphere"); Radius = foam ? 0.3 : 0.36; plain = foam ? Foam : Metal;
            if (stand) Stand = scene.Add("ElectrostaticsStand");
            plus = scene.Shape("FFFFFF", 1, true); minus = scene.Shape("FFFFFF", 1, true); plus.Parent = minus.Parent = Ball;
            plus.Visible = minus.Visible = false;
            Name = scene.Label(name, 0, 0, 0, 0.4);
        }

        /// <summary>Puts the middle of the ball at a point. The stand and the name follow it.</summary>
        public void Put(V3 at, double nameUp = 0.78, double nameRight = 0)
        {
            Ball.At = at; Name.At = at + new V3(nameRight, nameUp, 0);
            if (Stand != null) { Stand.At = new V3(at.X, Floor, at.Z); Stand["Rod"].Scale = new V3(1, Math.Max(0.05, at.Y - Floor - Radius * 0.9), 1); }
        }
        public double Floor = 0;

        /// <summary>Shows this many plus signs, or minus signs for a negative number. The ball's colour follows.</summary>
        public void Charge(int count)
        {
            if (count == signs) return;
            signs = count; Signs(plus, count > 0 ? Spread(count) : new V3[0], true); Signs(minus, count < 0 ? Spread(-count) : new V3[0], false);
            Ball["Ball"].Colour = count == 0 ? plain : Mix(plain, count > 0 ? Red : Blue, 0.55 + 0.45 * Math.Min(1, Math.Abs(count) / 6.0));
        }

        /// <summary>A neutral ball next to a charged one: the plus and minus charges move apart a little. Towards points to where the plus charges go.</summary>
        public void Polarise(V3 towards)
        {
            if (signs == int.MaxValue) return;
            signs = int.MaxValue; var d = towards.Unit; Ball["Ball"].Colour = Mix(plain, "A9B4C2", 0.6);
            IEnumerable<V3> Cap(V3 way) { var side = V3.Cross(way, V3.Up).Unit; for (int i = 0; i < 4; i++) { double a = Math.PI / 4 + i * Math.PI / 2; yield return (way * 0.55 + V3.Up * Math.Sin(a) + side * Math.Cos(a)).Unit; } }
            Signs(plus, Cap(d).ToArray(), true); Signs(minus, Cap(d * -1).ToArray(), false);
            plus.Colour = "DC2626"; minus.Colour = "1D4ED8";
        }

        /// <summary>All the signs can be counted from the front, and again from the back.</summary>
        static V3[] Spread(int n)
        {
            var all = new V3[2 * n];
            for (int i = 0; i < n; i++)
            {
                double tilt = n == 1 ? 0 : Math.PI / 180 * (n < 5 ? 34 : 64 * Math.Sqrt((i + 0.35) / (n - 0.65))), a = n < 5 ? 2 * Math.PI * i / n + (n == 3 ? Math.PI / 2 : n == 4 ? Math.PI / 4 : 0) : i * 2.39996 + 0.7;
                all[2 * i] = new V3(Math.Sin(tilt) * Math.Cos(a), Math.Sin(tilt) * Math.Sin(a), -Math.Cos(tilt));
                all[2 * i + 1] = new V3(all[2 * i].X, all[2 * i].Y, -all[2 * i].Z);
            }
            return all;
        }

        void Signs(Shape shape, IReadOnlyList<V3> at, bool plusSign)
        {
            shape.Visible = at.Count > 0; if (at.Count == 0) return;
            shape.Colour = "FFFFFF";
            var points = new List<V3>(); var tri = new List<int>(); double Long = at.Count > 24 ? 0.055 : at.Count > 14 ? 0.066 : 0.085, Wide = Long * 0.28;
            foreach (var n in at)
            {
                var right = V3.Cross(V3.Up, n); right = right.Length < 0.05 ? new V3(1, 0, 0) : right.Unit; var up = V3.Cross(n, right).Unit;
                void Bar(V3 a, V3 b)
                {
                    int k = points.Count; var c = n * (Radius + 0.014);
                    points.AddRange(new[] { c - a - b, c - a + b, c + a + b, c + a - b }); tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
                }
                Bar(right * Long, up * Wide); if (plusSign) Bar(up * Long, right * Wide);
            }
            shape.Set(points, tri);
        }

        static string Mix(string a, string b, double t)
        {
            string Part(int i) => ((int)Math.Round(Convert.ToInt32(a.Substring(i, 2), 16) * (1 - t) + Convert.ToInt32(b.Substring(i, 2), 16) * t)).ToString("X2");
            return Part(0) + Part(2) + Part(4);
        }
    }

    /// <summary>An arrow with its name at the tip.</summary>
    class ElectrostaticsArrow
    {
        readonly VectorArrow arrow; public readonly Sign Name;
        public Shape Shape => arrow.Shape;
        public ElectrostaticsArrow(Scene scene, string name, string colour, double radius = 0.055, double size = 0.36)
        { arrow = new VectorArrow(scene, colour, radius); Name = scene.Label(name, 0, 0, 0, size, colour); Name.Visible = false; }

        /// <summary>Beside moves the name away from the middle of the arrow. Without it the name goes just past the tip.</summary>
        public void Show(V3 from, V3 along, bool visible = true, V3? beside = null)
        {
            arrow.Show(from, along, visible); Name.Visible = arrow.Shape.Visible;
            Name.At = beside == null ? from + along + along.Unit * 0.36 : from + along * 0.5 + beside.Value;
        }
    }

    /// <summary>A line with two ends that shows a distance, as on a printed diagram.</summary>
    class ElectrostaticsSpan
    {
        readonly Shape line; public readonly Sign Name; V3 a, b;
        /// <summary>The line is light, for the dark bench. Give a dark colour if it lies in front of the wall.</summary>
        public ElectrostaticsSpan(Scene scene, double size = 0.36, string colour = "F1F5F9") { line = scene.Shape(colour, 1, true); Name = scene.Label("", 0, 0, 0, size, "334155"); }
        public bool Visible { set { line.Visible = Name.Visible = value; } }
        public void Set(V3 from, V3 to, V3 tick, string text, V3? name = null)
        {
            Name.Text = text; Name.At = V3.Lerp(from, to, 0.5) + (name ?? V3.Zero);
            if ((from - a).Length + (to - b).Length < 0.01) return;
            a = from; b = to; var t = tick * 0.14;
            line.Set(new V3[0], new int[0]);
            ElectrostaticsField.Merge(line, new[] { new Shape().Tube(new[] { from, to }, 0.022, 6), new Shape().Tube(new[] { from - t, from + t }, 0.022, 6), new Shape().Tube(new[] { to - t, to + t }, 0.022, 6) });
        }
    }

    /// <summary>Electric fields of small charges, and their field lines in three dimensions.</summary>
    static class ElectrostaticsField
    {
        public const double K = 9e9, E = 1.6e-19, G = 9.8;

        /// <summary>The field of point charges, in the units of the charges and distances that are given, without k.</summary>
        public static V3 At(V3 p, IEnumerable<(V3 at, double q)> charges)
        {
            var sum = V3.Zero;
            foreach (var (at, q) in charges) { var d = p - at; double r = Math.Max(0.02, d.Length); sum += d * (q / (r * r * r)); }
            return sum;
        }

        /// <summary>
        /// Draws the lines through charges that lie on one line. Front gets the lines in the upright plane, which a book
        /// would print. Around gets the lines in the other planes. Rings is the number of lines on each side for a charge of size 1.
        /// </summary>
        public static void Lines(Shape front, Shape around, (V3 at, double q)[] charges, V3 axis, double radius, int rings, double reach, double floor)
        {
            axis = axis.Unit; var up = Math.Abs(axis.Y) > 0.9 ? new V3(1, 0, 0) : V3.Up; var side = V3.Cross(axis, up).Unit; up = V3.Cross(side, axis).Unit;
            var middle = V3.Zero; foreach (var c in charges) middle += c.at * (1.0 / charges.Length);
            var near = new List<Shape>(); var far = new List<Shape>();
            foreach (var c in charges)
            {
                int n = Math.Max(1, (int)Math.Round(rings * Math.Abs(c.q)));
                for (int plane = 0; plane < 8; plane++)
                    for (int i = plane % 4 == 0 && plane == 0 ? 0 : 1; i <= (plane == 0 ? n + 1 : n); i++)
                    {
                        double a = Math.PI * i / (n + 1), turn = Math.PI / 4 * plane;
                        var way = axis * Math.Cos(a) + (up * Math.Cos(turn) + side * Math.Sin(turn)) * Math.Sin(a);
                        var path = Trace(c, way.Unit, charges, middle, radius, reach, floor, out bool landed);
                        if (landed && c.q < 0 || path.Count < 4) continue;      // the positive charge already drew this one
                        if (c.q < 0) path.Reverse();
                        bool flat = plane % 4 == 0;
                        (flat ? near : far).Add(new Shape().Tube(path, flat ? 0.026 : 0.017, flat ? 5 : 4));
                        (flat ? near : far).Add(Head(path, flat ? 0.085 : 0.06, c.q < 0));
                    }
            }
            Merge(front, near); if (around != null) Merge(around, far);
        }

        static List<V3> Trace((V3 at, double q) from, V3 way, (V3 at, double q)[] charges, V3 middle, double radius, double reach, double floor, out bool landed)
        {
            const double Step = 0.05; landed = false;
            double sign = Math.Sign(from.q); var p = from.at + way * radius; var path = new List<V3> { p };
            for (int i = 1; i < 900; i++)
            {
                var half = p + At(p, charges).Unit * (sign * Step / 2); p += At(half, charges).Unit * (sign * Step);
                if (i % 4 == 0) path.Add(p);
                foreach (var c in charges) if (c.q * sign < 0 && (p - c.at).Length < radius) { landed = true; path.Add(p); return path; }
                if ((p - middle).Length > reach || p.Y < floor) { path.Add(p); return path; }
            }
            return path;
        }

        static Shape Head(IList<V3> path, double r, bool inwards)
        {
            // Not too close to a charge and not at the far end, so that every line shows its direction.
            double length = 0; for (int i = 1; i < path.Count; i++) length += (path[i] - path[i - 1]).Length;
            double goal = Math.Min(length * 0.5, 1.1), done = 0; if (inwards) goal = length - goal;
            int k = 1; for (; k < path.Count - 1; k++) { done += (path[k] - path[k - 1]).Length; if (done >= goal) break; }
            var d = (path[k] - path[k - 1]).Unit; return new Shape().Arrow(path[k] - d * (r * 1.5), path[k] + d * (r * 1.7), r / 2.8);
        }

        /// <summary>Joins several surfaces into one, so that a phone draws them in one go.</summary>
        public static void Merge(Shape into, IEnumerable<Shape> parts)
        {
            var points = new List<V3>(); var tri = new List<int>();
            foreach (var s in parts)
            {
                int k = points.Count;
                for (int i = 0; i < s.Points.Length; i += 3) points.Add(new V3(s.Points[i], s.Points[i + 1], s.Points[i + 2]));
                foreach (int t in s.Triangles) tri.Add(t + k);
            }
            into.Set(points, tri);
        }
    }

    static class ElectrostaticsText
    {
        /// <summary>A number in scientific notation, such as 2,25 × 10⁻⁵.</summary>
        public static string Sci(double v, int places = 2)
        {
            int p = (int)Math.Floor(Math.Log10(Math.Abs(v)) + 1e-9); double m = v / Math.Pow(10, p);
            if (Math.Abs(Math.Round(m, places)) >= 10) { m /= 10; p++; }
            return Num(m, places) + " × 10" + Raise(p);
        }
        public static string Raise(int p) => string.Concat(p.ToString().Replace("-", "−").Select(c => c == '−' ? '⁻' : "⁰¹²³⁴⁵⁶⁷⁸⁹"[c - '0']));
        /// <summary>A charge with its sign, such as +3 µC.</summary>
        public static string Charge(double q, string unit) => (q > 0 ? "+" : "") + Num(q) + " " + unit;
        /// <summary>Rounds to a number of figures, as a paper prints a given value.</summary>
        public static double Round(double v, int figures) { double k = Math.Pow(10, figures - 1 - Math.Floor(Math.Log10(Math.Abs(v)))); return Math.Round(v * k) / k; }
    }

    /// <summary>The definitions that almost every paper asks, in the words of the marking guidelines.</summary>
    static class ElectrostaticsWords
    {
        public static Question Coulomb(string number, Action show) => new Question
        {
            Number = number, Concept = "Coulomb's law", Marks = 2, Ask = "Which statement is Coulomb's law?",
            Options = new[]
            {
                "The magnitude of the electrostatic force exerted by one point charge on another is directly proportional to the product of the magnitudes of the charges and inversely proportional to the square of the distance between them",
                "The magnitude of the electrostatic force exerted by one point charge on another is directly proportional to the product of the magnitudes of the charges and inversely proportional to the distance between them",
                "The magnitude of the electrostatic force exerted by one point charge on another is directly proportional to the sum of the charges and inversely proportional to the square of the distance between them",
                "The magnitude of the force exerted by one object on another is directly proportional to the product of their masses and inversely proportional to the square of the distance between them"
            },
            Why = "Write all three parts: the force that one point charge exerts on another, the product of the charges, and the square of the distance between them.",
            Slips =
            {
                new Slip { Option = 1, Code = "no-square", Help = "Look at the formula on the data sheet. What happens to r?" },
                new Slip { Option = 2, Code = "sum-of-charges", Help = "Look at the formula on the data sheet. Are the charges added?" },
                new Slip { Option = 3, Code = "newtons-gravitation", Help = "This is a law for masses. An answer with masses gets no marks here." }
            },
            Show = show
        };

        public static Question FieldAtPoint(string number, Action show) => new Question
        {
            Number = number, Concept = "Electric field at a point", Marks = 2, Ask = "What is the <i>electric field at a point</i>?",
            Options = new[]
            {
                "The electrostatic force experienced per unit positive charge placed at that point",
                "The electrostatic force experienced by any charge that is placed at that point",
                "A region of space in which an electric charge experiences a force",
                "The electrostatic force experienced per unit mass placed at that point"
            },
            Why = "The words per unit positive charge are needed: E = F/q, and the direction of E is the direction of the force on a positive charge.",
            Slips =
            {
                new Slip { Option = 1, Code = "not-per-unit-charge", Help = "This is only a force. A larger charge gets a larger force at the same point, but the field there is the same." },
                new Slip { Option = 2, Code = "field-not-at-point", Help = "This describes an electric field in general. The question asks about one point." },
                new Slip { Option = 3, Code = "per-unit-mass", Help = "That is how we define a gravitational field." }
            },
            Show = show
        };

        public static Question Field(string number, Action show) => new Question
        {
            Number = number, Concept = "Electric field", Marks = 2, Ask = "Describe an <i>electric field</i>.",
            Options = new[]
            {
                "A region of space in which an electric charge experiences a force",
                "The electrostatic force experienced per unit positive charge placed at a point",
                "A region of space in which any mass experiences a force",
                "The distance over which two charges can attract each other"
            },
            Why = "An electric field is a region. The strength of the field at one point of that region is the force per unit positive charge.",
            Slips =
            {
                new Slip { Option = 1, Code = "field-at-point", Help = "This is the electric field at a point. The question asks what a field is." },
                new Slip { Option = 2, Code = "gravitational-field", Help = "That describes a gravitational field." },
                new Slip { Option = 3, Code = "field-is-distance", Help = "One charge is enough to make a field. It is a part of space, not a length." }
            },
            Show = show
        };
    }
}
