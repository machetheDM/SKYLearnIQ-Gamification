using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>A surface made in code: liquid, wire, ray, arrow, wave. Colours are RRGGBB.</summary>
    public class Shape
    {
        public string Id = "", Colour = "2563EB";
        public double Alpha = 1;
        /// <summary>Lights itself, so shadow and sun don't change its colour. Use it for rays and field lines.</summary>
        public bool Bright;
        public bool Visible = true;
        public Prop Parent;         // moves with this prop, or null for the bench
        /// <summary>The id of the control that a tap on this surface works, such as one part of a Venn diagram.</summary>
        public string Tap = "";
        public V3 At, Turn, Scale = V3.One;
        public double[] Points { get; private set; } = new double[0];
        public int[] Triangles { get; private set; } = new int[0];
        /// <summary>Goes up when the surface changes, so the screen knows to load it again.</summary>
        public int Version { get; private set; }

        public Shape Set(IEnumerable<V3> points, IEnumerable<int> triangles)
        {
            Points = points.SelectMany(p => new[] { p.X, p.Y, p.Z }).ToArray();
            Triangles = triangles.ToArray();
            Version++;
            return this;
        }

        // ---- builders. Each replaces the surface and returns the shape.
        /// <summary>A round wire, hose or ray through the points.</summary>
        public Shape Tube(IList<V3> path, double radius, int sides = 8)
        {
            var points = new List<V3>(); var tri = new List<int>();
            V3 side = V3.Zero;
            for (int i = 0; i < path.Count; i++)
            {
                var d = (path[Math.Min(i + 1, path.Count - 1)] - path[Math.Max(i - 1, 0)]).Unit;
                if (i == 0) side = V3.Cross(d, Math.Abs(d.Y) < 0.9 ? V3.Up : new V3(1, 0, 0));
                side = (side - d * V3.Dot(side, d)).Unit;
                var up = V3.Cross(d, side);
                for (int k = 0; k < sides; k++)
                {
                    double a = 2 * Math.PI * k / sides;
                    points.Add(path[i] + side * (Math.Cos(a) * radius) + up * (Math.Sin(a) * radius));
                    if (i == 0) continue;
                    int q = (k + 1) % sides, n = i * sides;
                    tri.AddRange(new[] { n + k - sides, n + k, n + q - sides, n + q - sides, n + k, n + q });
                }
            }
            return Set(points, tri);
        }

        /// <summary>Several round lines in one surface, such as the parts of a graph with a gap.</summary>
        public Shape Tubes(IEnumerable<IList<V3>> paths, double radius, int sides = 6)
        {
            var points = new List<V3>(); var tri = new List<int>(); var one = new Shape();
            foreach (var path in paths)
            {
                if (path.Count < 2) continue;
                one.Tube(path, radius, sides); int n = points.Count;
                for (int i = 0; i < one.Points.Length; i += 3) points.Add(new V3(one.Points[i], one.Points[i + 1], one.Points[i + 2]));
                tri.AddRange(one.Triangles.Select(t => t + n));
            }
            return Set(points, tri);
        }

        /// <summary>Flat straight lines in one surface, for a grid or a dashed line. Face is the direction from which they are seen.</summary>
        public Shape Strips(IEnumerable<(V3 from, V3 to)> lines, double width, V3 face)
        {
            var points = new List<V3>(); var tri = new List<int>();
            foreach (var (a, b) in lines)
            {
                var side = V3.Cross(face, b - a); if (side.Length < 1e-12) continue; side = side.Unit * (width / 2);
                int n = points.Count; points.AddRange(new[] { a - side, a + side, b + side, b - side }); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
            }
            return Set(points, tri);
        }

        /// <summary>Many boxes in one surface, each from its lowest to its highest corner. The faces stay flat.</summary>
        public Shape Boxes(IEnumerable<(V3 low, V3 high)> boxes)
        {
            var at = new List<V3>(); var tri = new List<int>();
            void Face(V3 a, V3 b, V3 c, V3 d) { int n = at.Count; at.AddRange(new[] { a, b, c, d }); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); }
            foreach (var (l, h) in boxes)
            {
                V3 P(int x, int y, int z) => new V3(x == 0 ? l.X : h.X, y == 0 ? l.Y : h.Y, z == 0 ? l.Z : h.Z);
                Face(P(0, 0, 0), P(0, 1, 0), P(1, 1, 0), P(1, 0, 0)); Face(P(1, 0, 1), P(1, 1, 1), P(0, 1, 1), P(0, 0, 1));      // front and back
                Face(P(0, 1, 0), P(0, 1, 1), P(1, 1, 1), P(1, 1, 0)); Face(P(0, 0, 1), P(0, 0, 0), P(1, 0, 0), P(1, 0, 1));      // top and bottom
                Face(P(0, 0, 1), P(0, 1, 1), P(0, 1, 0), P(0, 0, 0)); Face(P(1, 0, 0), P(1, 1, 0), P(1, 1, 1), P(1, 0, 1));      // left and right
            }
            return Set(at, tri);
        }

        /// <summary>A flat shape with these corners. It may have dents, but its edges may not cross.</summary>
        public Shape Fill(IList<V3> corners, V3 face)
        {
            var left = Enumerable.Range(0, corners.Count).ToList(); var tri = new List<int>();
            double Turn(int a, int b, int c) => V3.Dot(V3.Cross(corners[b] - corners[a], corners[c] - corners[b]), face);
            double all = 0; for (int i = 1; i + 1 < corners.Count; i++) all += V3.Dot(V3.Cross(corners[i] - corners[0], corners[i + 1] - corners[0]), face);
            if (all < 0) left.Reverse();
            for (int guard = 0; left.Count > 2 && guard < 4000; guard++)
            {
                int n = left.Count, i = guard % n, a = left[(i + n - 1) % n], b = left[i], c = left[(i + 1) % n];
                if (Turn(a, b, c) <= 1e-12 && guard < 2000) { if (Math.Abs(Turn(a, b, c)) <= 1e-12) left.RemoveAt(i); continue; }
                if (guard < 2000 && left.Any(p => p != a && p != b && p != c && Turn(a, b, p) >= -1e-12 && Turn(b, c, p) >= -1e-12 && Turn(c, a, p) >= -1e-12)) continue;
                tri.AddRange(new[] { a, b, c }); left.RemoveAt(i);
            }
            return Set(corners, tri);
        }

        /// <summary>Where a ray first meets this surface, as a distance along it, or infinity.</summary>
        internal double Meets(V3 eye, V3 way)
        {
            double near = double.PositiveInfinity;
            V3 P(int i) { var p = new V3(Points[i * 3] * Scale.X, Points[i * 3 + 1] * Scale.Y, Points[i * 3 + 2] * Scale.Z).Turned(Turn) + At; return Parent == null ? p : Parent.Place(p); }
            for (int i = 0; i < Triangles.Length; i += 3)
            {
                V3 a = P(Triangles[i]), u = P(Triangles[i + 1]) - a, v = P(Triangles[i + 2]) - a, h = V3.Cross(way, v); double d = V3.Dot(u, h); if (Math.Abs(d) < 1e-12) continue;
                V3 s = eye - a, q = V3.Cross(s, u); double x = V3.Dot(s, h) / d, y = V3.Dot(way, q) / d, t = V3.Dot(v, q) / d;
                if (x >= -1e-9 && y >= -1e-9 && x + y <= 1 + 1e-9 && t > 1e-6 && t < near) near = t;
            }
            return near;
        }

        /// <summary>A hanging lead between two points.</summary>
        public Shape Cable(V3 from, V3 to, double slack = 0.25, double radius = 0.022)
        {
            var path = new List<V3>();
            for (int i = 0; i <= 16; i++) { double t = i / 16.0; path.Add(V3.Lerp(from, to, t) + V3.Up * (slack * 4 * t * (1 - t))); }
            return Tube(path, radius);
        }

        public Shape Arrow(V3 from, V3 to, double radius = 0.035)
        {
            double length = (to - from).Length, head = Math.Min(radius * 7, length * 0.45);
            var neck = to - (to - from).Unit * head;
            return Rings(new[] { (from, 0.0), (from, radius), (neck, radius), (neck, radius * 2.8), (to, 0.0) }, (to - from).Unit, 12);
        }

        Shape Rings(IList<(V3 at, double r)> rings, V3 d, int sides)
        {
            var side = V3.Cross(d, Math.Abs(d.Y) < 0.9 ? V3.Up : new V3(1, 0, 0)).Unit; var up = V3.Cross(d, side);
            var points = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i < rings.Count; i++)
                for (int k = 0; k < sides; k++)
                {
                    double a = 2 * Math.PI * k / sides;
                    points.Add(rings[i].at + side * (Math.Cos(a) * rings[i].r) + up * (Math.Sin(a) * rings[i].r));
                    if (i == 0) continue;
                    int q = (k + 1) % sides, n = i * sides;
                    tri.AddRange(new[] { n + k - sides, n + k, n + q - sides, n + q - sides, n + k, n + q });
                }
            return Set(points, tri);
        }

        /// <summary>A flat rectangle facing the viewer, with its middle at the shape's At.</summary>
        public Shape Panel(double width, double height)
        {
            double w = width / 2, h = height / 2;
            return Set(new[] { new V3(-w, -h, 0), new V3(-w, h, 0), new V3(w, h, 0), new V3(w, -h, 0) }, new[] { 0, 1, 2, 0, 2, 3 });
        }

        /// <summary>A flat ring or disc lying on the bench. Use inner 0 for a disc.</summary>
        public Shape Ring(double inner, double outer, int sides = 40)
        {
            var points = new List<V3>(); var tri = new List<int>();
            for (int k = 0; k < sides; k++)
            {
                double a = 2 * Math.PI * k / sides, c = Math.Cos(a), s = Math.Sin(a);
                points.Add(new V3(c * inner, 0, s * inner)); points.Add(new V3(c * outer, 0, s * outer));
                int n = k * 2, m = (k + 1) % sides * 2;
                tri.AddRange(new[] { n, m, n + 1, n + 1, m, m + 1 });
            }
            return Set(points, tri);
        }

        /// <summary>A ball, for ions, beads and electrons that need to be larger than a Dot.</summary>
        public Shape Ball(double radius, int sides = 14)
        {
            var outline = new List<(double, double)>();
            for (int i = 0; i <= sides / 2; i++) { double a = Math.PI * i / (sides / 2); outline.Add((Math.Sin(a) * radius, -Math.Cos(a) * radius)); }
            return Spin(outline, sides);
        }

        /// <summary>Spins an outline of (radius, height) around the upright axis.</summary>
        public Shape Spin(IList<(double r, double y)> outline, int sides = 28)
        {
            var points = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i < outline.Count; i++)
                for (int k = 0; k < sides; k++)
                {
                    double a = 2 * Math.PI * k / sides;
                    points.Add(new V3(outline[i].r * Math.Cos(a), outline[i].y, outline[i].r * Math.Sin(a)));
                    if (i == 0) continue;
                    int q = (k + 1) % sides, n = i * sides;
                    tri.AddRange(new[] { n + k - sides, n + k, n + q - sides, n + q - sides, n + k, n + q });
                }
            return Set(points, tri);
        }

        /// <summary>A surface over a grid, such as a wave. Rows run away from the viewer.</summary>
        public Shape Sheet(int columns, int rows, Func<double, double, V3> at)
        {
            var points = new List<V3>(); var tri = new List<int>();
            for (int j = 0; j <= rows; j++)
                for (int i = 0; i <= columns; i++)
                {
                    points.Add(at((double)i / columns, (double)j / rows));
                    if (i == 0 || j == 0) continue;
                    int n = j * (columns + 1) + i, up = n - columns - 1;
                    tri.AddRange(new[] { up - 1, n - 1, up, up, n - 1, n });
                }
            return Set(points, tri);
        }
    }
}
