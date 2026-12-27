using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// For "recreate the graph": the given graph is a wide pale line, and the learner's own graph is drawn as a thin dark line
    /// over it. Where they are the same, the dark line runs inside the pale one. Something that moves stands to the left.
    /// The size on the screen stays the same for every range of values.
    /// </summary>
    public class GraphBoard
    {
        class Line { public Outline Given; public Shape Mine; public Name Name; public (double x, double y)[] Raw = new (double, double)[0], All = new (double, double)[0]; }
        class Mark { public Outline Line; public Name Name; public double X, Y; }

        public readonly Plane Plane;
        readonly Scene scene; readonly V3 corner; readonly double size; readonly List<Line> lines = new List<Line>(); readonly List<Mark> guides = new List<Mark>(), above = new List<Mark>(); readonly Outline now;
        double wide = 5, high = 5, stepX, stepY, x0, x1 = 1, y0, y1 = 1, kx = 1, ky = 1, drawn; int stamp; bool changed;

        /// <summary>The learner's graph is drawn up to here.</summary>
        public double Seen;
        /// <summary>The part of the scene with the apparatus: left, right, bottom and top.</summary>
        public (double left, double right, double low, double high) Beside = (-3.4, -1.1, 0, 3.6);
        /// <summary>A phone shows either the graph or the apparatus. A wide screen shows both.</summary>
        public bool Narrow => scene.ScreenWide < 560;
        public bool LookBeside;
        /// <summary>True keeps the lowest edge of the board at its corner, so that a board in a scene in metres never goes into the ground.</summary>
        public bool Standing;
        /// <summary>Whether the apparatus is on the screen. On a phone that shows the graph, hide it, so that no part of it peeps in at the edge.</summary>
        public bool ShowsBeside => !Narrow || LookBeside;

        /// <summary>Size is the number of units of the scene for each unit of the board, for scenes in metres that are large.</summary>
        public GraphBoard(Scene scene, double x, double y, double size = 1)
        {
            this.scene = scene; corner = new V3(x, y, 0); this.size = size;
            Plane = new Plane(scene, 0, wide, 0, high, size, size, corner) { Numbers = false, Grid = false, BoardAlpha = 0.97 };
            now = Plane.Line("94A3B8"); now.Pixels = 1.5; now.Visible = false;
        }

        /// <summary>The names of the axes, and the values at the edges of the board. Numbers gives the steps between the numbers on the axes, or 0 for none.</summary>
        public void Axes(string across, string up, double fromX, double toX, double fromY, double toY, double stepX = 0, double stepY = 0)
        {
            Plane.NameX = across; Plane.NameY = up; x0 = fromX; x1 = toX; y0 = fromY; y1 = toY; this.stepX = stepX; this.stepY = stepY;
            foreach (var l in lines) { l.Given.Visible = l.Mine.Visible = l.Name.Visible = false; l.Raw = l.All = new (double, double)[0]; } foreach (var m in guides.Concat(above)) { m.Name.Visible = false; if (m.Line != null) m.Line.Visible = false; }
            Seen = double.NegativeInfinity; Fit();
        }

        /// <summary>Puts everything where it belongs for this range of values and this size of the board.</summary>
        void Fit()
        {
            kx = wide / (x1 - x0); ky = high / (y1 - y0); if (Standing) Plane.Move(corner + new V3(0, -y0 * ky * size, 0)); Plane.Window(x0 * kx, x1 * kx, y0 * ky, y1 * ky); Plane.Numbers = Plane.Grid = Plane.Ticks = stepX > 0 && stepY > 0; Plane.StepX = stepX * kx; Plane.StepY = stepY * ky;
            double ax = kx, ay = ky; Plane.TextX = v => Quest.Text.Num(v / ax, 4); Plane.TextY = v => Quest.Text.Num(v / ay, 4);
            foreach (var l in lines) if (l.Raw.Length > 0) { l.Given.Points = l.Raw.Select(q => At(q.x, q.y)).ToArray(); l.Given.Stamp = "g" + ++stamp; var e = l.Given.Points[l.Given.Points.Length - 1]; l.Name.To(e.x, e.y); }
            foreach (var g in guides) { g.Line.To(At(g.X, 0), At(g.X, y1 - (y1 - y0) * 0.02)); var p = At(g.X, 0); g.Name.To(p.x, p.y); }
            foreach (var m in above) { var p = At(m.X, m.Y); m.Name.To(p.x, p.y); }
            changed = true;
        }

        /// <summary>A place on the graph, in units of the plane.</summary>
        public (double x, double y) At(double x, double y) => (x * kx, y * ky);

        /// <summary>A curve of the given graph, with its name at the end.</summary>
        public void Given(int i, string colour, string name, IEnumerable<(double x, double y)> points)
        {
            while (lines.Count <= i) { var l = new Line { Given = Plane.Line("CBD5E1"), Mine = scene.Shape("0F172A", 1, true), Name = Plane.Name("", 0, 0, 0) }; l.Given.Pixels = 9; lines.Add(l); }
            var line = lines[i]; line.Raw = points.ToArray(); if (line.Raw.Length == 0) return;
            line.Given.Colour = Pale(colour); line.Given.Visible = true; line.Mine.Colour = colour; line.Name.Text = name; line.Name.Colour = colour; line.Name.Visible = name != ""; Fit();
        }

        /// <summary>A curve of the learner's own graph. It shows only as far as Seen.</summary>
        public void Mine(int i, IEnumerable<(double x, double y)> points) { lines[i].All = points.ToArray(); changed = true; }
        public void NoMine() { foreach (var l in lines) l.All = new (double, double)[0]; Seen = double.NegativeInfinity; changed = true; }
        /// <summary>The learner's curve and the given one, for tests.</summary>
        public ((double x, double y)[] given, (double x, double y)[] mine) Curves(int i) => (lines[i].Raw, lines[i].All);

        /// <summary>A dashed line up from the axis at x, with a name below the axis.</summary>
        public void Guide(int i, double x, string name)
        {
            while (guides.Count <= i) { var g = new Mark { Line = Plane.Line("64748B"), Name = Plane.Name("", 0, 0, -90) }; g.Line.Dashed = true; g.Line.Pixels = 1.6; g.Name.Fixed = true; g.Name.Pixels = 14; guides.Add(g); }
            guides[i].X = x; guides[i].Name.Text = name; guides[i].Line.Visible = guides[i].Name.Visible = true; Fit();
        }

        /// <summary>Words at the top of the graph, such as what the learner chose for this part of it.</summary>
        public void Over(int i, double x, double y, string text, string colour)
        {
            while (above.Count <= i) { var n = Plane.Name("", 0, 0); n.Middle = true; n.Pixels = 12; above.Add(new Mark { Name = n }); }
            above[i].X = x; above[i].Y = y; above[i].Name.Text = text; above[i].Name.Colour = colour; above[i].Name.Visible = text != ""; var p = At(x, y); above[i].Name.To(p.x, p.y);
        }

        static string Pale(string colour) => string.Concat(Enumerable.Range(0, 3).Select(i => ((int)Math.Round(255 - (255 - Convert.ToInt32(colour.Substring(i * 2, 2), 16)) * 0.32)).ToString("X2")));

        /// <summary>Call this in Tick, after Seen is set.</summary>
        public void Step(double dt, bool running)
        {
            Size(); Frame(); now.Visible = running && !double.IsInfinity(Seen); if (now.Visible) { now.To(At(Seen, y0), At(Seen, y1)); now.Stamp = "n" + Math.Round(Seen, 2); }
            drawn += dt; if (!changed && !(running && drawn > 0.09)) return;
            drawn = 0; changed = running;
            foreach (var l in lines)
            {   // Only what lies on the board is drawn: a wrong curve can leave it at the top.
                var parts = new List<IList<V3>>(); var part = new List<V3>(); void End() { if (part.Count > 1) parts.Add(part); part = new List<V3>(); }
                V3 P(double x, double y) { var (a, b) = At(x, y); return Plane.At(a, b, 11); }
                for (int i = 0; i < l.All.Length; i++)
                {
                    var (x, y) = l.All[i]; bool stop = x > Seen; if (i == 0) { if (stop) break; if (y <= y1 && y >= y0) part.Add(P(x, y)); continue; }
                    var (ox, oy) = l.All[i - 1]; if (stop) { double k = (Seen - ox) / (x - ox); y = oy + (y - oy) * k; x = Seen; }
                    foreach (double edge in y > oy ? new[] { y0, y1 } : new[] { y1, y0 }) if ((oy - edge) * (y - edge) < 0) { double k = (edge - oy) / (y - oy); part.Add(P(ox + (x - ox) * k, edge)); if (y > y1 || y < y0) End(); }
                    if (y <= y1 && y >= y0) part.Add(P(x, y)); if (stop) break;
                }
                End(); l.Mine.Tubes(parts, 1.5 * scene.Pixel, 6); l.Mine.Visible = parts.Count > 0;
            }
        }

        /// <summary>A phone gets a flat, wide graph, and a large screen a high one next to the apparatus.</summary>
        void Size()
        {
            double w = Narrow ? 4 * Math.Max(1, Math.Min(2.2, (scene.ScreenWide - 40) / Math.Max(80, scene.ScreenHigh - Top - Bottom))) : 5, h = Narrow ? 4 : 5;
            if (Math.Abs(w - wide) < 0.02 && h == high && Math.Abs(scene.Pixel / Math.Max(1e-12, pixel) - 1) < 0.02) return; wide = w; high = h; pixel = scene.Pixel; Fit();
        }
        // On a phone the readings at the top take a larger part of the screen.
        double Top => Narrow ? 80 : 62; const double Bottom = 56; double pixel;

        /// <summary>Puts the graph and the apparatus on the screen, or one of them on a phone.</summary>
        void Frame()
        {
            double top = Top, bottom = Bottom, side = Plane.Numbers ? 38 : 20; double w = scene.ScreenWide, h = scene.ScreenHigh;
            var o = Plane.Origin; var graph = (left: o.X + x0 * kx * size, right: o.X + x1 * kx * size, low: o.Y + y0 * ky * size, high: o.Y + y1 * ky * size);
            var r = Narrow ? LookBeside ? Beside : graph : (left: Math.Min(Beside.left, graph.left), right: Math.Max(Beside.right, graph.right), low: Math.Min(Beside.low, graph.low), high: Math.Max(Beside.high, graph.high));
            double unit = Math.Max((r.right - r.left) / (w - 2 * side), (r.high - r.low) / (h - top - bottom));
            scene.Look((r.left + r.right) / 2, (r.low + r.high) / 2 + (top - bottom) / 2 * unit, 0, unit * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), 0, 0); scene.LowPitch = -20; scene.HighPitch = 60;
        }
    }
}
