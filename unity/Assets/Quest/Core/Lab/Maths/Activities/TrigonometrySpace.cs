using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// What trigonometry problems in three dimensions share: a camera that fits the figure, lines and arcs with the same thickness
    /// on every screen, and names that don't cover each other. Call See and then Update in every Tick.
    /// </summary>
    class TrigonometrySpace
    {
        /// <summary>A name at a place in the scene, or On an arc. It stands on the side that is away from From.</summary>
        public class Tag { public string Text = "", Colour = "0F172A"; public V3 At, From; public bool Visible = true; public double Pixels = 15; public Arc On; internal Sign Sign; internal int Chosen = -1; }
        public class Line { public V3 A, B; public string Colour; public double Pixels = 2; public bool Visible = true; internal Shape Shape; internal string Key = ""; }
        /// <summary>The arc of the angle at V between the arms to A and B, or a square corner. Size is in points of the screen.</summary>
        public class Arc { public V3 V, A, B; public string Colour; public bool Right, Visible = true; public double Size = 30; internal Shape Shape; internal string Key = ""; internal V3[] Path = new V3[0]; public V3 Middle { get; internal set; } }

        const double Rad = Math.PI / 180; static readonly double Wide = Math.Tan(16 * Rad);
        readonly Scene s; readonly List<Tag> tags = new List<Tag>(); readonly List<Line> lines = new List<Line>(); readonly List<Arc> arcs = new List<Arc>();
        V3 right, up, forward; double back; string key = "";
        public TrigonometrySpace(Scene scene) { s = scene; }

        public Tag Name(string text = "", string colour = "0F172A") { var t = new Tag { Text = text, Colour = colour, Sign = s.Label(text, 0, 0, 0, 0.2, colour) }; tags.Add(t); return t; }
        public Line Edge(string colour, double pixels = 2) { var l = new Line { Colour = colour, Pixels = pixels, Shape = s.Shape(colour, 1, true) }; lines.Add(l); return l; }
        public Arc Angle(string colour, bool square = false) { var a = new Arc { Colour = colour, Right = square, Size = square ? 13 : 30, Shape = s.Shape(colour, 1, true) }; arcs.Add(a); return a; }

        // ---- the camera
        void Face(double yaw, double pitch)
        {
            double y = yaw * Rad, p = pitch * Rad; right = new V3(Math.Cos(y), 0, Math.Sin(y)); up = new V3(-Math.Sin(y) * Math.Sin(p), Math.Cos(p), Math.Cos(y) * Math.Sin(p)); forward = new V3(-Math.Sin(y) * Math.Cos(p), -Math.Sin(p), Math.Cos(y) * Math.Cos(p));
        }
        double Focus => s.ScreenHigh / 2 / Wide;
        double Depth(V3 p) => back + V3.Dot(p - s.Target, forward);
        /// <summary>Where a place is on the screen, in points from the middle. Up is positive.</summary>
        public (double x, double y) Screen(V3 p) { double k = Focus / Math.Max(0.1, Depth(p)); return (V3.Dot(p - s.Target, right) * k, V3.Dot(p - s.Target, up) * k); }

        /// <summary>Turns the camera, and steps back just far enough to see all the points.</summary>
        public void See(IList<V3> points, double yaw, double pitch, double top = 72, double bottom = 74, double side = 44)
        {
            Face(yaw, pitch); double w = s.ScreenWide, h = s.ScreenHigh; var to = points.Aggregate(V3.Zero, (a, b) => a + b) * (1.0 / points.Count); back = 20;
            for (int i = 0; i < 14; i++)
            {
                double x0 = 1e9, x1 = -1e9, y0 = 1e9, y1 = -1e9; foreach (var p in points) { double k = Focus / Math.Max(1, back + V3.Dot(p - to, forward)), x = V3.Dot(p - to, right) * k, y = V3.Dot(p - to, up) * k; x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
                to = to + right * ((x0 + x1) / 2 * back / Focus) + up * (((y0 + y1) / 2 - (bottom - top) / 2) * back / Focus);
                back *= Math.Max((x1 - x0) / Math.Max(60, w - 2 * side), (y1 - y0) / Math.Max(60, h - top - bottom));
            }
            s.Look(to.X, to.Y, to.Z, back / Math.Max(1, 1.25 * h / w), yaw, pitch); s.LowPitch = 2; s.HighPitch = 90;
        }

        /// <summary>The camera's yaw and pitch to look straight at the triangle, from above the ground and as near to the front as possible.</summary>
        public static (double yaw, double pitch) Straight(V3 a, V3 b, V3 c)
        {
            var n = V3.Cross(b - a, c - a).Unit; if (Math.Abs(n.Y) > 0.999) return (0, 90); if (n.Y < -1e-9 || Math.Abs(n.Y) <= 1e-9 && n.Z > 0) n = n * -1;
            double yaw = Math.Atan2(n.Z, n.X) / Rad + 90; return (yaw > 180 ? yaw - 360 : yaw, Math.Asin(Math.Max(0, Math.Min(1, n.Y))) / Rad);
        }

        // ---- every step
        public void Update()
        {
            double px = s.Pixel;
            foreach (var l in lines)
            {
                l.Shape.Visible = l.Visible; l.Shape.Colour = l.Colour; string k = $"{l.A.X:0.####} {l.A.Y:0.####} {l.A.Z:0.####} {l.B.X:0.####} {l.B.Y:0.####} {l.B.Z:0.####} {l.Pixels} {px:0.####}"; if (!l.Visible || k == l.Key) continue;
                l.Key = k; l.Shape.Tube(new[] { l.A, l.B }, l.Pixels / 2 * px, 6);
            }
            foreach (var a in arcs)
            {
                V3 u = (a.A - a.V).Unit, v = (a.B - a.V).Unit; double r = Math.Min(a.Size * px, 0.45 * Math.Min((a.A - a.V).Length, (a.B - a.V).Length)), open = Math.Acos(Math.Max(-1, Math.Min(1, V3.Dot(u, v)))); var across = (v - u * V3.Dot(u, v)).Unit;
                a.Middle = a.V + (u * Math.Cos(open / 2) + across * Math.Sin(open / 2)) * r; a.Shape.Visible = a.Visible; a.Shape.Colour = a.Colour; string k = $"{a.V.X:0.####} {a.V.Z:0.####} {u.X:0.####} {u.Y:0.####} {u.Z:0.####} {v.X:0.####} {v.Y:0.####} {v.Z:0.####} {r:0.####}"; if (!a.Visible || k == a.Key) continue;
                a.Key = k; a.Path = a.Right ? new[] { a.V + u * r, a.V + (u + v) * r, a.V + v * r } : Enumerable.Range(0, 15).Select(i => a.V + (u * Math.Cos(open * i / 14) + across * Math.Sin(open * i / 14)) * r).ToArray(); a.Shape.Tube(a.Path, 1.1 * px, 5);
            }
            Place();
        }

        void Place()
        {
            foreach (var t in tags) { if (t.On != null) { t.At = t.On.Middle; t.From = t.On.V; } t.Sign.Text = t.Text; t.Sign.Colour = t.Colour; t.Sign.Pixels = t.Pixels; t.Sign.Visible = t.Visible && t.Text != ""; }
            string now = $"{s.ScreenWide} {s.ScreenHigh} {s.Target.X:0.###} {s.Target.Y:0.###} {s.Target.Z:0.###} {back:0.###} {forward.X:0.###} {forward.Y:0.###}" + string.Join("|", tags.Where(t => t.Sign.Visible).Select(t => $"{t.Text}{t.At.X:0.###},{t.At.Y:0.###},{t.At.Z:0.###}")) + string.Join("", lines.Select(l => l.Visible ? 1 : 0)); if (now == key) return; key = now;
            // Names keep off the lines, off the arcs and off each other. Everything here is in points of the screen.
            var way = new List<(double x, double y)>(); void Along(V3 a, V3 b) { var (x0, y0) = Screen(a); var (x1, y1) = Screen(b); int n = 1 + (int)(Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)) / 9); for (int i = 0; i <= n; i++) way.Add((x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n)); }
            foreach (var l in lines) if (l.Visible) Along(l.A, l.B); foreach (var a in arcs) if (a.Visible) for (int i = 1; i < a.Path.Length; i++) Along(a.Path[i - 1], a.Path[i]);
            var seen = tags.Where(t => t.Sign.Visible).ToList(); var put = new (double x, double y, double w, double h)[seen.Count]; var done = new bool[seen.Count]; double maxX = s.ScreenWide / 2 - 4, maxY = s.ScreenHigh / 2 - 6;
            for (int pass = 0; pass < 3; pass++) for (int i = 0; i < seen.Count; i++)
            {
                var t = seen[i]; double near = back / Math.Max(0.1, Depth(t.At)), w = (t.Sign.Wide / Math.Max(1e-9, t.Sign.Size) * t.Pixels / 2 + 5) * near, h = t.Pixels * 0.76 * near, bx = 0, by = 0, best = double.MaxValue; int chosen = 0;
                var (ax, ay) = Screen(t.At); var (fx, fy) = Screen(t.From); double side = Math.Abs(ax - fx) + Math.Abs(ay - fy) < 1 ? 45 : Math.Atan2(ay - fy, ax - fx) / Rad;
                for (int k = 0; k < 64; k++)
                {
                    double turn = (side + (k % 16 + 1) / 2 * 22.5 * (k % 2 == 0 ? 1 : -1)) * Rad, gap = 6 + 11 * (k / 16), x = ax + Math.Cos(turn) * (w + gap), y = ay + Math.Sin(turn) * (h + gap), cost = k % 16 * 1.3 + k / 16 * 14;
                    for (int j = 0; j < seen.Count; j++) if (j != i && done[j]) { double u = Math.Min(x + w, put[j].x + put[j].w) - Math.Max(x - w, put[j].x - put[j].w), v = Math.Min(y + h, put[j].y + put[j].h) - Math.Max(y - h, put[j].y - put[j].h); if (u > 0 && v > 0) cost += 200 + u * v * 2; }
                    foreach (var (qx, qy) in way) if (Math.Abs(qx - x) < w && Math.Abs(qy - y) < h) cost += 6;
                    cost += (Math.Max(0, Math.Abs(x) + w - maxX) + Math.Max(0, y + h - maxY) + Math.Max(0, 48 - maxY - y + h)) * 8;      // the formula stands at the foot
                    if (k == t.Chosen) cost -= 5;
                    if (cost < best) { best = cost; bx = x; by = y; chosen = k; }
                }
                t.Chosen = chosen; put[i] = (bx, by, w, h); done[i] = true; double unit = Depth(t.At) / Focus; t.Sign.At = t.At + right * ((bx - ax) * unit) + up * ((by - ay) * unit);
            }
        }
    }
}
