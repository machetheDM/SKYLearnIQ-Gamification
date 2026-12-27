using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>Something drawn on a Plane. Change its fields at any time; the plane draws it again when it needs to.</summary>
    public abstract class Drawn
    {
        public string Colour = "2563EB";
        public bool Visible = true;
        internal string Key = "";
        internal Shape Shape;
        internal abstract string State();
        internal abstract void Draw(Plane p);
        /// <summary>Points that labels should keep away from.</summary>
        internal readonly List<(double x, double y)> Way = new List<(double, double)>();
    }

    /// <summary>The graph of a function. A gap in the graph, such as an asymptote, is left open.</summary>
    public class Curve : Drawn
    {
        public Func<double, double> F;
        public double From = double.NegativeInfinity, To = double.PositiveInfinity, Pixels = 3;
        public bool Dashed;
        internal List<List<(double x, double y)>> Parts = new List<List<(double, double)>>();
        internal Plane On;

        internal override string State()
        {
            Parts = On.Trace(F, Math.Max(From, On.X0), Math.Min(To, On.X1));
            double sum = 0; int n = 0; foreach (var part in Parts) foreach (var (x, y) in part) sum += (x * 1.37 + y) * (1 + ++n % 97);
            return $"{sum:R}|{n}|{Dashed}|{Pixels}";
        }
        internal override void Draw(Plane p)
        {
            Way.Clear(); foreach (var part in Parts) for (int i = 0; i < part.Count; i += 2) Way.Add(part[i]);
            if (Dashed) p.Dash(Shape, Parts, Pixels); else Shape.Tubes(Parts.Select(part => (IList<V3>)part.Select(q => p.At(q.x, q.y, 4)).ToList()), Pixels / 2 * p.Pixel, 6);
        }
    }

    /// <summary>A line through points: a segment, a polygon, a path or a circle.</summary>
    public class Outline : Drawn
    {
        public (double x, double y)[] Points = new (double, double)[0];
        public bool Closed, Dashed, Arrow;
        public double Pixels = 3;
        /// <summary>The colour inside a closed shape, or null for none.</summary>
        public string Inside; public double Alpha = 0.3;
        /// <summary>For a line with many points: it is drawn again only when this text changes, and the points are not compared.</summary>
        public string Stamp;
        internal Shape Fill;
        internal override string State() => Stamp ?? string.Join(" ", Points.Select(q => $"{q.x:0.#####},{q.y:0.#####}")) + Closed + Dashed + Arrow + Pixels + Inside;
        internal override void Draw(Plane p)
        {
            Way.Clear(); var all = Points.ToList(); if (Closed && all.Count > 2) all.Add(all[0]);
            for (int i = 1; i < all.Count; i++) { int n = Math.Max(1, Math.Min(60, (int)(p.Far(all[i - 1], all[i]) / 9))); for (int k = 0; k <= n; k++) Way.Add((all[i - 1].x + (all[i].x - all[i - 1].x) * k / n, all[i - 1].y + (all[i].y - all[i - 1].y) * k / n)); }
            if (all.Count < 2 || Pixels <= 0) Shape.Set(new V3[0], new int[0]);
            else if (Arrow) Shape.Arrow(p.At(all[0].x, all[0].y, 4), p.At(all[all.Count - 1].x, all[all.Count - 1].y, 4), Pixels / 2 * p.Pixel);
            else if (Dashed) p.Dash(Shape, new[] { all }, Pixels);
            else Shape.Tubes(new[] { (IList<V3>)all.Select(q => p.At(q.x, q.y, 4)).ToList() }, Pixels / 2 * p.Pixel, 6);
            if (Inside != null && Points.Length > 2) Fill.Fill(Points.Select(q => p.At(q.x, q.y, 0.5)).ToList(), p.Face);
        }
        public Outline To(params (double x, double y)[] points) { Points = points; return this; }
    }

    /// <summary>The area between two graphs, or between a graph and the x-axis.</summary>
    public class Region : Drawn
    {
        public Func<double, double> Top, Under = _ => 0; public double From, To, Alpha = 0.3;
        internal Plane On;
        List<(double x, double a, double b)> cuts = new List<(double, double, double)>();
        internal override string State()
        {
            cuts = new List<(double, double, double)>(); double a = Math.Max(From, On.X0), b = Math.Min(To, On.X1);
            if (b > a) for (int i = 0; i <= 60; i++) { double x = a + (b - a) * i / 60, u = Top(x), v = Under(x); if (Expr.Real(u) && Expr.Real(v)) cuts.Add((x, On.InY(u), On.InY(v))); }
            double sum = 0; foreach (var c in cuts) sum = sum * 1.0001 + c.x + c.a * 1.7 + c.b * 2.3; return $"{sum:R}{cuts.Count}{Alpha}";
        }
        internal override void Draw(Plane p)
        {
            var at = new List<V3>(); var tri = new List<int>();
            foreach (var (x, a, b) in cuts) { int n = at.Count; at.Add(p.At(x, a, 0.6)); at.Add(p.At(x, b, 0.6)); if (n > 0) tri.AddRange(new[] { n - 2, n, n - 1, n - 1, n, n + 1 }); }
            Shape.Set(at, tri);
        }
    }

    /// <summary>A point with an optional name. An open point is one that does not belong to the graph.</summary>
    public class Spot : Drawn
    {
        public double X, Y, Pixels = 5; public bool Open;
        public Name Name; internal Shape Hole;
        internal override string State() => "spot";
        internal override void Draw(Plane p) => Shape.Ball(1, 14);
        public Spot To(double x, double y) { X = x; Y = y; if (Name != null) { Name.X = x; Name.Y = y; } return this; }
    }

    /// <summary>Words next to a place on the plane. The plane finds a side where they cover nothing.</summary>
    public class Name
    {
        public string Text = "", Colour = "0F172A"; public double X, Y, Pixels = 15; public bool Visible = true;
        /// <summary>The side that is best, in degrees: 0 is to the right and 90 is above. The plane uses another one if this side is full.</summary>
        public double Side = 45;
        /// <summary>Keep exactly this side, and write over what is there.</summary>
        public bool Fixed;
        /// <summary>Written in the middle of the place itself, for the name of a region.</summary>
        public bool Middle;
        internal Sign Sign; internal int Chosen = -1; internal bool Owned = true;
        public Name To(double x, double y) { X = x; Y = y; return this; }
    }

    /// <summary>
    /// A flat plane with axes that stands in the scene, or lies on the ground. It keeps lines, letters and gaps the right size
    /// on the screen, chooses the numbers on the axes, and places the names so that they don't cover each other.
    /// </summary>
    public class Plane
    {
        public double X0 { get; private set; }
        public double X1 { get; private set; }
        public double Y0 { get; private set; }
        public double Y1 { get; private set; }
        public readonly double UnitX, UnitY;
        public V3 Origin { get; private set; }
        public readonly V3 Along, Upward, Face;
        /// <summary>Moves the whole plane, for a board that keeps its lowest edge in one place when its range changes.</summary>
        public void Move(V3 origin) { if ((origin - Origin).Length > 1e-9) { Origin = origin; shifted = true; } }
        bool shifted;
        public readonly Scene Scene;
        public bool Grid = true, Numbers = true, Axes = true;
        /// <summary>Small marks on the axes at each step. Without numbers they only say that there is a scale, so a sketch can leave them out.</summary>
        public bool Ticks = true;
        /// <summary>The names at the ends of the axes, as mathematics.</summary>
        public string NameX = "`x`", NameY = "`y`";
        /// <summary>The distance between numbers on an axis. 0 lets the plane choose.</summary>
        public double StepX, StepY;
        public Func<double, string> TextX = v => Quest.Text.Num(v, 4), TextY = v => Quest.Text.Num(v, 4);
        /// <summary>The colour behind the plane, or null to see the scene through it.</summary>
        public string Board = "FFFFFF"; public double BoardAlpha = 0.93;
        public double Pixel => Scene.Pixel;

        readonly List<Drawn> things = new List<Drawn>();
        readonly List<Name> names = new List<Name>();
        readonly List<Sign> numbers = new List<Sign>();
        readonly Shape board, grid, axes; readonly Sign nameX, nameY;
        string frameKey = "", nameKey = "";
        double pixel;
        List<(double x, double y, double w, double h)> taken = new List<(double, double, double, double)>();

        /// <summary>A plane from (x0 ; y0) to (x1 ; y1). Origin is where (0 ; 0) is in the scene, and the units say how large 1 is there.</summary>
        public Plane(Scene scene, double x0, double x1, double y0, double y1, double unitX = 1, double unitY = 1, V3 origin = default, bool ground = false)
        {
            Scene = scene; UnitX = unitX; UnitY = unitY; Origin = origin; Along = new V3(1, 0, 0);
            Upward = ground ? new V3(0, 0, 1) : V3.Up; Face = ground ? V3.Up : new V3(0, 0, -1);
            if (ground) Board = null;
            board = scene.Shape("FFFFFF", 0.93, true); grid = scene.Shape(ground ? "FFFFFF" : "CBD5E1", ground ? 0.45 : 1, true); axes = scene.Shape("0F172A", 1, true);
            nameX = Tag(""); nameY = Tag(""); nameX.Pixels = nameY.Pixels = 16; Window(x0, x1, y0, y1); scene.Planes.Add(this);
        }

        Sign Tag(string text) { var s = Scene.Label(text, 0, 0, 0); s.Card = false; s.Pixels = 12.5; s.Colour = "334155"; return s; }

        /// <summary>Shows another part of the plane.</summary>
        public void Window(double x0, double x1, double y0, double y1) { X0 = x0; X1 = x1; Y0 = y0; Y1 = y1; }
        /// <summary>A place on the plane, in the scene. Lift brings it towards the viewer by so many points of the screen.</summary>
        public V3 At(double x, double y, double lift = 0) => Origin + Along * (x * UnitX) + Upward * (y * UnitY) + Face * (lift * Scene.Pixel);
        /// <summary>The coordinates of a place in the scene.</summary>
        public (double x, double y) Of(V3 p) => (V3.Dot(p - Origin, Along) / UnitX, V3.Dot(p - Origin, Upward) / UnitY);
        internal double InY(double y) => Math.Min(Y1, Math.Max(Y0, y));
        public bool Inside(double x, double y) => x >= X0 - 1e-9 && x <= X1 + 1e-9 && y >= Y0 - 1e-9 && y <= Y1 + 1e-9;
        internal double Far((double x, double y) a, (double x, double y) b) => Math.Sqrt(Math.Pow((a.x - b.x) * UnitX, 2) + Math.Pow((a.y - b.y) * UnitY, 2)) / Scene.Pixel;

        /// <summary>
        /// Turns the camera to the plane and steps back just far enough to see all of it, on this screen. The space at the top
        /// is for the readings and at the bottom for the formula, in points of the screen. Call it in Tick, so that it still fits when the phone turns.
        /// </summary>
        public void Fill(double top = 64, double bottom = 62, double side = 26)
        {
            double wide = (X1 - X0) * UnitX, high = (Y1 - Y0) * UnitY, w = Scene.ScreenWide, h = Scene.ScreenHigh;
            double unit = Math.Max(wide / Math.Max(60, w - 2 * side), high / Math.Max(60, h - top - bottom));        // scene units for one point
            var middle = At((X0 + X1) / 2, (Y0 + Y1) / 2) + Upward * ((top - bottom) / 2 * unit);
            Scene.Look(middle.X, middle.Y, middle.Z, unit * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), 0, Face.Y > 0.5 ? 90 : 0);
            Scene.LowPitch = Face.Y > 0.5 ? 10 : -20; Scene.HighPitch = 90;
        }

        // ---- what a topic draws
        T Keep<T>(T d, string colour, double alpha = 1) where T : Drawn { d.Colour = colour; d.Shape = Scene.Shape(colour, alpha, true); things.Add(d); return d; }
        public Curve Curve(string colour, Func<double, double> f) => Keep(new Curve { F = f, On = this }, colour);
        public Outline Line(string colour, params (double x, double y)[] points) => Shaped(colour, points, false, null);
        /// <summary>A closed shape. Inside is its colour, or null.</summary>
        public Outline Polygon(string colour, string inside, params (double x, double y)[] points) => Shaped(colour, points, true, inside);
        Outline Shaped(string colour, (double, double)[] points, bool closed, string inside)
        { var o = new Outline { Points = points, Closed = closed, Inside = inside, Fill = Scene.Shape(inside ?? colour, 0.3, true) }; return Keep(o, colour); }
        /// <summary>A circle. To move it, give its Points from Plane.Round again.</summary>
        public Outline Circle(string colour, double x, double y, double r, string inside = null) => Shaped(colour, Round(x, y, r), true, inside);
        /// <summary>The points of a circle, or of a part of it between two angles in degrees.</summary>
        public static (double x, double y)[] Round(double x, double y, double r, double from = 0, double to = 360)
        { int n = Math.Max(6, (int)Math.Ceiling(Math.Abs(to - from) / 5)); return Enumerable.Range(0, Math.Abs(to - from) >= 360 ? n : n + 1).Select(i => { double a = (from + (to - from) * i / n) * Math.PI / 180; return (x + r * Math.Cos(a), y + r * Math.Sin(a)); }).ToArray(); }
        public Region Region(string colour, Func<double, double> top, double from, double to, double alpha = 0.3) => Keep(new Region { Top = top, From = from, To = to, Alpha = alpha, On = this }, colour, alpha);
        public Spot Spot(string colour, double x, double y, string name = "", double side = 45)
        {
            var s = Keep(new Spot { X = x, Y = y }, colour); s.Hole = Scene.Shape("FFFFFF", 1, true).Ball(1, 12);
            if (name != "") s.Name = Name(name, x, y, side, "0F172A");
            return s;
        }
        public Name Name(string text, double x, double y, double side = 45, string colour = "0F172A")
        { var n = new Name { Text = text, X = x, Y = y, Side = side, Colour = colour, Sign = Scene.Label(text, 0, 0, 0, 0.2, colour) }; n.Sign.Pixels = n.Pixels; names.Add(n); return n; }
        /// <summary>A round grip on the plane. Moved gets the coordinates under the finger, already kept inside the window and snapped to a step.</summary>
        public Handle Grip(string id, string name, double x, double y, Action<double, double> moved, double step = 0.5, string colour = "DC2626")
        {
            var h = Scene.Handle(id, name, At(x, y, 8), null, colour); h.Face = Face;
            h.Moved = p => { var (a, b) = Of(p); double Snap(double v, double low, double high) { v = Math.Min(high, Math.Max(low, v)); return step > 0 ? Math.Round(Math.Round(v / step) * step, 6) : v; } moved(Snap(a, X0, X1), Snap(b, Y0, Y1)); };
            grips.Add(h); return h;
        }
        readonly List<Handle> grips = new List<Handle>();
        public void Put(Handle grip, double x, double y) => grip.At = At(x, y, 8);

        // ---- tracing a graph
        internal List<List<(double x, double y)>> Trace(Func<double, double> f, double from, double to)
        {
            var parts = new List<List<(double, double)>>(); if (!(to > from)) return parts;
            var part = new List<(double, double)>(); int n = 180; double lx = double.NaN, ly = double.NaN, tall = Y1 - Y0;
            void End() { if (part.Count > 1) parts.Add(part); part = new List<(double, double)>(); }
            bool In(double y) => y >= Y0 - 1e-9 && y <= Y1 + 1e-9;
            for (int i = 0; i <= n; i++)
            {
                double x = from + (to - from) * i / n, y = f(x);
                if (!Expr.Real(y))
                {   // The graph starts or stops here, such as sqrt or log: come as near to the end as we can.
                    if (Expr.Real(ly)) { double a = lx, b = x; for (int k = 0; k < 30; k++) { double m = (a + b) / 2; if (Expr.Real(f(m))) a = m; else b = m; } if (In(f(a)) && a > lx) part.Add((a, f(a))); }
                    End(); lx = x; ly = y; continue;
                }
                if (!Expr.Real(ly) && i > 0) { double a = x, b = lx; for (int k = 0; k < 30; k++) { double m = (a + b) / 2; if (Expr.Real(f(m))) a = m; else b = m; } double fa = f(a); if (In(fa)) part.Add((a, fa)); else if (In(y)) part.Add((Cross(f, a, x, fa > Y1 ? Y1 : Y0), fa > Y1 ? Y1 : Y0)); }
                else if (Expr.Real(ly))
                {
                    double mid = f((lx + x) / 2); bool jump = !Expr.Real(mid) || Math.Abs(y - ly) > tall * 0.8 && (mid - ly) * (y - mid) < 0 || Math.Abs(y - ly) > tall * 3 && y * ly < 0;
                    if (jump) End();
                    else if (In(ly) != In(y)) { double edge = (In(ly) ? y : ly) > Y1 ? Y1 : Y0, cx = Cross(f, lx, x, edge); part.Add((cx, edge)); if (!In(y)) End(); }
                    else if (!In(ly) && !In(y) && ly > Y1 != y > Y1) { double a = Cross(f, lx, x, ly > Y1 ? Y1 : Y0), b = Cross(f, lx, x, ly > Y1 ? Y0 : Y1); part.Add((a, ly > Y1 ? Y1 : Y0)); part.Add((b, ly > Y1 ? Y0 : Y1)); End(); }
                }
                if (In(y)) part.Add((x, y));
                lx = x; ly = y;
            }
            End(); return parts;
        }
        static double Cross(Func<double, double> f, double a, double b, double y)
        { bool up = f(a) > y; for (int i = 0; i < 40; i++) { double m = (a + b) / 2, v = f(m); if (!Expr.Real(v)) { b = m; continue; } if (v > y == up) a = m; else b = m; } return (a + b) / 2; }

        internal void Dash(Shape s, IEnumerable<IList<(double x, double y)>> parts, double thick)
        {
            const double on = 8, off = 6; var dashes = new List<(V3, V3)>();
            foreach (var part in parts)
            {
                double at = 0;
                for (int i = 1; i < part.Count; i++)
                {
                    double length = Far(part[i - 1], part[i]); if (length < 1e-9) continue;
                    for (double d = 0; d < length;)
                    {
                        double phase = (at + d) % (on + off), left = phase < on ? on - phase : on + off - phase, end = Math.Min(length, d + Math.Max(left, 1e-6));
                        if (phase < on) { V3 P(double k) => At(part[i - 1].x + (part[i].x - part[i - 1].x) * k / length, part[i - 1].y + (part[i].y - part[i - 1].y) * k / length, 3); dashes.Add((P(d), P(end))); }
                        d = end; if (dashes.Count > 1500) break;
                    }
                    at += length;
                }
            }
            s.Strips(dashes, thick * 0.8 * Pixel, Face);
        }

        // ---- every step
        internal void Update()
        {
            bool sized = Math.Abs(Scene.Pixel / Math.Max(1e-12, pixel) - 1) > 0.02; if (sized) pixel = Scene.Pixel; if (shifted) { sized = true; shifted = false; }
            Frame(sized); bool moved = sized;
            foreach (var d in things)
            {
                d.Shape.Visible = d.Visible; if (d.Shape.Colour != d.Colour) d.Shape.Colour = d.Colour;
                if (d is Outline o) { o.Fill.Visible = d.Visible && o.Inside != null; if (o.Inside != null) { o.Fill.Colour = o.Inside; o.Fill.Alpha = o.Alpha; } }
                if (d is Region g) g.Shape.Alpha = g.Alpha;
                if (d is Spot s)
                {
                    bool seen = d.Visible && Inside(s.X, s.Y); s.Shape.Visible = seen; s.Hole.Visible = seen && s.Open;
                    s.Shape.At = At(s.X, s.Y, 6); s.Shape.Scale = V3.One * (s.Pixels * Pixel); s.Hole.At = At(s.X, s.Y, 6 + s.Pixels * 0.75); s.Hole.Scale = V3.One * (s.Pixels * 0.66 * Pixel);
                    if (s.Name != null) { s.Name.X = s.X; s.Name.Y = s.Y; s.Name.Owned = d.Visible; }
                }
                if (!d.Visible) continue;
                string key = d.State(); if (key == d.Key && !sized) continue;
                d.Key = key; d.Draw(this); moved = true;
            }
            Place(moved);
        }

        /// <summary>1, 2 or 5 times a power of ten, or a part of 360 for angles, that leaves enough room for the numbers.</summary>
        static double Nice(double least)
        { double size = Math.Pow(10, Math.Floor(Math.Log10(least))), k = least / size; return (k <= 1.0001 ? 1 : k <= 2.0001 ? 2 : k <= 5.0001 ? 5 : 10) * size; }

        void Frame(bool sized)
        {
            string key = $"{X0:R} {X1:R} {Y0:R} {Y1:R} {Grid} {Numbers} {Axes} {Ticks} {Board} {StepX} {StepY} {NameX} {NameY}"; if (key == frameKey && !sized) return;
            frameKey = key; double px = UnitX / Pixel, py = UnitY / Pixel;             // points of the screen for one unit
            board.Visible = Board != null; if (Board != null) { board.Colour = Board; board.Alpha = BoardAlpha; double m = 6 / px, n = 6 / py; board.Fill(new[] { At(X0 - m, Y0 - n, -3), At(X1 + m, Y0 - n, -3), At(X1 + m, Y1 + n, -3), At(X0 - m, Y1 + n, -3) }, Face); }
            double wideX = 14 + 13 * Math.Max(Widths.Of(TextX(X0)), Widths.Of(TextX(X1)));
            double sx = StepX > 0 ? StepX * Math.Max(1, Math.Ceiling(wideX / px / StepX - 1e-9)) : Nice(wideX / px), sy = StepY > 0 ? StepY * Math.Max(1, Math.Ceiling(24 / py / StepY - 1e-9)) : Nice(26 / py);
            double gx = StepX > 0 ? StepX : sx, gy = StepY > 0 ? StepY : sy; if (gx * px < 9) gx = sx; if (gy * py < 9) gy = sy;
            IEnumerable<double> Marks(double a, double b, double step) { for (double k = Math.Ceiling(a / step - 1e-9); k * step <= b + step * 1e-9; k++) yield return Math.Abs(k) < 1e-9 ? 0 : k * step; }
            var lines = new List<(V3, V3)>();
            if (Grid) { foreach (double x in Marks(X0, X1, gx)) lines.Add((At(x, Y0, 1), At(x, Y1, 1))); foreach (double y in Marks(Y0, Y1, gy)) lines.Add((At(X0, y, 1), At(X1, y, 1))); }
            grid.Strips(lines, 1.1 * Pixel, Face); grid.Visible = Grid; lines.Clear();
            double ax = Math.Min(Y1, Math.Max(Y0, 0)), ay = Math.Min(X1, Math.Max(X0, 0));     // an axis that is out of sight stands at the edge
            if (Axes)
            {
                lines.Add((At(X0, ax, 2), At(X1, ax, 2))); lines.Add((At(ay, Y0, 2), At(ay, Y1, 2))); double h = 9;
                foreach (int s in new[] { -1, 1 }) { lines.Add((At(X1, ax, 2), At(X1 - h / px, ax + s * h * 0.55 / py, 2))); lines.Add((At(ay, Y1, 2), At(ay + s * h * 0.55 / px, Y1 - h / py, 2))); }
                if (Ticks) { foreach (double x in Marks(X0, X1, sx)) lines.Add((At(x, ax - 3.5 / py, 2), At(x, ax + 3.5 / py, 2))); foreach (double y in Marks(Y0, Y1, sy)) lines.Add((At(ay - 3.5 / px, y, 2), At(ay + 3.5 / px, y, 2))); }
            }
            axes.Strips(lines, 2 * Pixel, Face); axes.Visible = Axes;
            // ---- numbers. taken holds the middle and half the size of everything that is written, in units of the plane.
            taken = new List<(double, double, double, double)>(); int used = 0;
            void Number(string text, double x, double y)
            {
                if (used == numbers.Count) numbers.Add(Tag("")); var s = numbers[used++]; s.Text = text; s.At = At(x, y, 5); s.Visible = true;
                taken.Add((x, y, (Widths.Of(text, true) * 6.3 + 2) / px, 8 / py));
            }
            bool under = ax - 20 / py > Y0 - 22 / py, left = ay - 4 / px > X0 || ay == X0;
            if (Numbers && Axes)
            {
                foreach (double x in Marks(X0, X1, sx)) if (x != 0 || X0 == 0 && ax != 0) { if (X1 - x < 13 / px) continue; Number(TextX(x), x, ax - 13 / py); }
                foreach (double y in Marks(Y0, Y1, sy)) if (y != 0 || Y0 == 0 && ay != 0) { if (Y1 - y < 11 / py) continue; string t = TextY(y); Number(t, ay - (Widths.Of(t, true) * 6.3 + 8) / px, y); }
                if (ax == 0 && ay == 0) Number(TextX(0), -9 / px, -13 / py);
            }
            for (int i = used; i < numbers.Count; i++) numbers[i].Visible = false;
            nameX.Text = NameX; nameY.Text = NameY; nameX.Visible = nameY.Visible = Axes;
            double wx = nameX.Wide / Math.Max(1e-9, nameX.Size) * 8, wy = nameY.Wide / Math.Max(1e-9, nameY.Size) * 8;
            nameX.At = At(X1 - Math.Max(6, wx) / px, ax + 17 / py, 5); nameY.At = At(ay + (wy + 11) / px, Y1 - 8 / py, 5);
            taken.Add((X1 - Math.Max(6, wx) / px, ax + 17 / py, wx / px, 9 / py)); taken.Add((ay + (wy + 11) / px, Y1 - 8 / py, wy / px, 9 / py));
        }

        // ---- names that don't cover each other
        void Place(bool moved)
        {
            string key = string.Join("|", names.Select(n => $"{n.Visible}{n.Owned}{n.Text}{n.X:0.####},{n.Y:0.####}{n.Side}")) + string.Join("|", grips.Select(g => $"{g.Visible}{g.At.X:0.###},{g.At.Y:0.###},{g.At.Z:0.###}"));
            foreach (var n in names) { n.Sign.Text = n.Text; n.Sign.Colour = n.Colour; n.Sign.Pixels = n.Pixels; n.Sign.Visible = n.Visible && n.Owned && n.Text != "" && Inside(n.X, n.Y); }
            if (key == nameKey && !moved) return; nameKey = key;
            double px = UnitX / Pixel, py = UnitY / Pixel; var boxes = taken.Select(t => (t.x * px, t.y * py, t.w * px, t.h * py, 1.0)).ToList();   // from here on in points of the screen
            foreach (var g in grips) if (g.Visible) { var (x, y) = Of(g.At); boxes.Add((x * px, y * py, 11, 11, 3)); }
            foreach (var s in things.OfType<Spot>()) if (s.Visible) boxes.Add((s.X * px, s.Y * py, 5, 5, 2));
            var way = things.Where(d => d.Visible).SelectMany(d => d.Way).Select(q => (x: q.x * px, y: q.y * py)).ToList();
            if (Axes) { double ax = Math.Min(Y1, Math.Max(Y0, 0)) * py, ay = Math.Min(X1, Math.Max(X0, 0)) * px; for (double x = X0 * px; x < X1 * px; x += 9) way.Add((x, ax)); for (double y = Y0 * py; y < Y1 * py; y += 9) way.Add((ay, y)); }
            // A name may stand beside the plane, as long as it is on the screen.
            double outX = Math.Max(4, (Scene.ScreenWide - (X1 - X0) * px) / 2 - 6), outY = 8; var seen = names.Where(n => n.Sign.Visible).ToList(); var put = new (double x, double y, double w, double h)[seen.Count]; var done = new bool[seen.Count];
            // Place each name, and then twice more, when the places of the others are known.
            for (int pass = 0; pass < 3; pass++) for (int i = 0; i < seen.Count; i++)
            {
                var n = seen[i]; double w = n.Sign.Wide / Math.Max(1e-9, n.Sign.Size) * n.Pixels / 2 + n.Pixels * 0.32, h = n.Pixels * (Notation.Has(n.Text) ? Tall(n.Text) : 1.2) / 2 + n.Pixels * 0.16, bx = 0, by = 0, best = double.MaxValue; int chosen = 0;
                for (int k = 0; k < (n.Middle || n.Fixed ? 1 : 48); k++)
                {
                    double turn = (n.Side + (k % 16 + 1) / 2 * 22.5 * (k % 2 == 0 ? 1 : -1)) * Math.PI / 180, gap = 8 + 12 * (k / 16), c = Math.Cos(turn), s = Math.Sin(turn), reach = n.Middle ? 0 : 1;
                    double x = n.X * px + reach * c * (w + gap), y = n.Y * py + reach * s * (h + gap), cost = k % 16 * 1.2 + k / 16 * 16;
                    void Cover(double ox, double oy, double ow, double oh, double heavy) { double u = Math.Min(x + w, ox + ow) - Math.Max(x - w, ox - ow), v = Math.Min(y + h, oy + oh) - Math.Max(y - h, oy - oh); if (u > 0 && v > 0) cost += heavy * (30 + u * v * 0.4); }
                    foreach (var (ox, oy, ow, oh, heavy) in boxes) Cover(ox, oy, ow, oh, heavy);
                    for (int j = 0; j < seen.Count; j++) if (j != i && done[j]) Cover(put[j].x, put[j].y, put[j].w, put[j].h, 6);
                    foreach (var (qx, qy) in way) if (Math.Abs(qx - x) < w && Math.Abs(qy - y) < h) cost += 7;
                    cost += Math.Max(0, x + w - X1 * px - outX) * 6 + Math.Max(0, X0 * px - outX - x + w) * 6 + Math.Max(0, y + h - Y1 * py - outY) * 6 + Math.Max(0, Y0 * py - outY - y + h) * 6;
                    if (k == n.Chosen) cost -= 5;                  // don't jump about while something moves
                    if (cost < best) { best = cost; bx = x; by = y; chosen = k; }
                }
                n.Chosen = chosen; n.Sign.At = At(bx / px, by / py, 10); put[i] = (bx, by, w, h); done[i] = true;
            }
        }
        static double Tall(string text) { var b = Notation.Line(text, true); return Math.Max(1.2, b.Up + b.Down + 0.15); }

        /// <summary>For tests: how much the names cover each other, in square points of the screen.</summary>
        public double Overlap()
        {
            var b = names.Where(n => n.Sign.Visible).Select(n => { var (x, y) = Of(n.Sign.At); return (x: x * UnitX / Pixel, y: y * UnitY / Pixel, w: n.Sign.Wide / Pixel / 2, h: n.Pixels * 0.6); }).ToList(); double sum = 0;
            for (int i = 0; i < b.Count; i++) for (int j = 0; j < i; j++) sum += Math.Max(0, Math.Min(b[i].x + b[i].w, b[j].x + b[j].w) - Math.Max(b[i].x - b[i].w, b[j].x - b[j].w)) * Math.Max(0, Math.Min(b[i].y + b[i].h, b[j].y + b[j].h) - Math.Max(b[i].y - b[i].h, b[j].y - b[j].h));
            return sum;
        }
    }
}
