using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>What the projectile problems share: g, the camera's home, balls with trails, height bars and graphs in the scene.</summary>
    public abstract class ProjectileProblem : ExamProblem
    {
        protected const double G = 9.8;                     // m·s⁻²
        protected const string Blue = "2563EB", Orange = "EA580C", Green = "059669", Ink = "0F172A", Grey = "64748B";

        public override string Topic => "Vertical projectile motion";
        public override string Subject => "Physics";
        public override string[] DataSheet => new[] { "v<sub>f</sub> = v<sub>i</sub> + aΔt", "Δy = v<sub>i</sub>Δt + ½aΔt²", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", "Δy = ((v<sub>i</sub> + v<sub>f</sub>) / 2)Δt", "g = 9,8 m·s⁻²" };

        /// <summary>The height of letters in the scene. Set by Home.</summary>
        protected double Letter;
        V3 home; double far, yaw, pitch;

        /// <summary>The view of the whole scene. Every Show and Prove starts from here.</summary>
        protected void Home(double x, double y, double distance, double yaw = 5, double pitch = 3)
        { home = new V3(x, y, 0); far = distance; this.yaw = yaw; this.pitch = pitch; Letter = distance * 0.0215; Whole(); }
        protected void Whole() => Scene.Look(home.X, home.Y, home.Z, far, yaw, pitch);

        /// <summary>Freeze and Run, from the view of the whole scene. Also comes last, so it can move closer.</summary>
        protected Action Stop(Func<double> at, string say, Action also = null) => Freeze(at, say, () => { Whole(); also?.Invoke(); });
        protected Action Watch(Func<double> from, Func<double> to, string say, Action also = null) => Run(from, to, say, () => { Whole(); also?.Invoke(); });

        /// <summary>The value that a learner writes down and uses in the next step.</summary>
        protected static double Rounded(double v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);

        /// <summary>Dots where the ball was, at equal times.</summary>
        protected void Trail(Func<double, double> height, double x, double from, double to, double every, string colour, double z = 0.3)
        {
            for (int i = 0; from + i * every <= to + 1e-9 && i < 90; i++) Scene.Dots.Add(new Dot { At = new V3(x, height(from + i * every), z), Size = Letter * 0.13, Alpha = 0.8, Colour = colour });
        }

        /// <summary>A bar that shows a height, as in a printed diagram.</summary>
        protected Sign Span(double x, double from, double to, string text, double z = -0.3, string colour = "475569", double side = 0)
        {
            double r = Letter * 0.05, w = Letter * 0.45;
            Scene.Shape(colour, 1, true).Lines(new[] { (new V3(x, from, z), new V3(x, to, z)), (new V3(x - w, from, z), new V3(x + w, from, z)), (new V3(x - w, to, z), new V3(x + w, to, z)) }, r);
            return Scene.Label(text, x + side, (from + to) / 2, z, Letter, "334155");
        }
    }

    /// <summary>A ball with its velocity arrow. Heights are those of the ball's lowest point.</summary>
    class ProjectileBall
    {
        public readonly Prop Prop;
        readonly VectorArrow arrow; readonly Sign name, tag; readonly double radius, look, letter; readonly string colour;
        public double X;
        public ProjectileBall(Scene scene, double x, double letter, double look, string colour, string tag = "")
        {
            X = x; this.look = look; this.letter = letter; this.colour = colour;
            Prop = scene.Add("Ball"); Prop.Scale = letter * 0.4 / 0.18; radius = letter * 0.4; Prop.Tap = "play";
            arrow = new VectorArrow(scene, "059669", letter * 0.11); name = scene.Label("v", 0, 0, 0, letter, "047857");
            if (tag != "") this.tag = scene.Label(tag, 0, 0, 0, letter, colour);
        }

        /// <summary>Squash is 1 for a round ball, and less while the ground pushes it.</summary>
        public void Show(double height, double v, bool withArrow = true, double turn = 0, double squash = 1)
        {
            var part = Prop["Ball"]; if (colour != "") part.Colour = colour;
            part.Scale = new V3(2 - squash, squash, 2 - squash);
            double y = height + radius * squash; Prop.At = new V3(X, y, 0); Prop.Turn = new V3(0, 0, squash < 1 ? 0 : turn);
            double side = X + radius + letter * 0.45, from = Math.Max(y, 0.1 - v * look);       // near the ground the arrow moves up, so that it stays above the ground
            arrow.Show(new V3(side, from, 0), new V3(0, v * look, 0), withArrow && Prop.Visible);
            if (tag != null) { tag.Visible = Prop.Visible; tag.At = new V3(X - radius - letter * 0.6, y + letter * 0.6, 0); }
            name.Visible = arrow.Shape.Visible; name.At = new V3(side + letter * 1.0, from + v * look / 2, 0);
        }
    }

    /// <summary>A graph on a white board in the scene, next to the moving object. A dot on each curve moves with the clock.</summary>
    class ProjectileChart
    {
        readonly Scene scene; readonly double left, right, low, high, tMax, vLow, vHigh, letter, floor; const double Z = -0.35;
        readonly List<(Shape shape, Func<bool> when)> shapes = new List<(Shape, Func<bool>)>();
        readonly List<(Sign sign, Func<string> text, Func<bool> when)> signs = new List<(Sign, Func<string>, Func<bool>)>();
        readonly List<(Shape dot, Func<double, double> value, double from, double to, Func<bool> when)> dots = new List<(Shape, Func<double, double>, double, double, Func<bool>)>();
        public bool On = true;

        /// <summary>Time runs from left to right, and values from low to high. All four are places in the scene.</summary>
        public ProjectileChart(Scene scene, double letter, double left, double right, double low, double high, double tMax, double vLow, double vHigh, string y, bool roomBelow = true, bool timeBelow = false)
        {
            this.scene = scene; this.letter = letter; this.left = left; this.right = right; this.low = low; this.high = high; this.tMax = tMax * 1.2; this.vLow = vLow; this.vHigh = vHigh;
            double x0 = left - letter * 2.9, x1 = right + letter * 1.3, y0 = low - (roomBelow ? letter * 1.5 : 0), y1 = high + letter * 2.6; floor = y0;
            var board = Add(scene.Shape("FFFFFF", 1, true).Panel(x1 - x0, y1 - y0)); board.At = new V3((x0 + x1) / 2, (y0 + y1) / 2, 0);
            Add(scene.Shape("94A3B8", 1, true).Lines(new[] { (new V3(x0, y0, -0.02), new V3(x0, y1, -0.02)), (new V3(x0, y1, -0.02), new V3(x1, y1, -0.02)), (new V3(x1, y1, -0.02), new V3(x1, y0, -0.02)), (new V3(x1, y0, -0.02), new V3(x0, y0, -0.02)) }, letter * 0.06));
            V3 foot = At(0, vLow), top = At(0, vHigh) + V3.Up * (letter * 0.7), start = At(0, 0), end = new V3(right + letter * 0.7, At(0, 0).Y, Z);
            double a = letter * 0.28;
            Add(scene.Shape("0F172A", 1, true).Lines(new[] { (foot, top), (top, top + new V3(-a, -a * 1.3, 0)), (top, top + new V3(a, -a * 1.3, 0)), (start, end), (end, end + new V3(-a * 1.3, a, 0)), (end, end + new V3(-a * 1.3, -a, 0)) }, letter * 0.055));
            Text(y, top + new V3(letter * (0.23 * y.Length - 1.4), letter * 0.85, 0), "0F172A");
            Text("Time (s)", end + new V3(-letter * 1.1, letter * 0.95 * (timeBelow ? -1 : 1), 0), "0F172A");
            Text("0", start + new V3(-letter * 0.75, roomBelow ? 0 : letter * 0.55, 0), "0F172A");
        }

        public V3 At(double t, double v) => new V3(left + (right - left) * t / tMax, low + (high - low) * (v - vLow) / (vHigh - vLow), Z);
        Shape Add(Shape s, Func<bool> when = null) { shapes.Add((s, when ?? (() => true))); return s; }

        public Sign Text(string text, V3 at, string colour = "0F172A", Func<bool> when = null, Func<string> live = null)
        {
            var s = scene.Label(text, at.X, at.Y, at.Z - 0.1, letter * 0.95, colour); s.Floats = at.Y < floor;       // letters on the board need no card behind them
            signs.Add((s, live, when ?? (() => true))); return s;
        }

        /// <summary>A value on the upright axis, with a dashed line to the curve at the time given.</summary>
        public void Value(double v, Func<string> text, double dashTo = 0, Func<bool> when = null) => Tick(At(0, v) + new V3(-letter * 1.45, 0, 0), At(0, v), At(dashTo, v), text, when);
        /// <summary>A time on the time axis. Side is −1 to write it below the axis and 1 to write it above. Slide moves the words to the right.</summary>
        public void Time(double t, Func<string> text, double dashTo = 0, Func<bool> when = null, int side = -1, double slide = 0) => Tick(At(t, 0) + new V3(slide, 0.95 * side, 0) * letter, At(t, 0), At(t, dashTo), text, when);

        void Tick(V3 at, V3 from, V3 to, Func<string> text, Func<bool> when)
        {
            Text(text(), at, "0F172A", when, text);
            double length = (to - from).Length, dash = letter * 0.3; if (length < dash) return;
            var parts = new List<(V3, V3)>(); var d = (to - from).Unit;
            for (double k = 0; k < length; k += dash * 2) parts.Add((from + d * k, from + d * Math.Min(length, k + dash)));
            Add(scene.Shape("94A3B8", 1, true).Lines(parts, letter * 0.035), when);
        }

        /// <summary>A curve through value(t), with a dot that moves along it. Straight curves need only their ends.</summary>
        public void Curve(string colour, Func<double, double> value, double from, double to, bool straight = false, Func<bool> when = null, string name = "", double nameAt = 0.5, double nameUp = 1, bool dot = true, double nameSide = 0)
        {
            int n = straight ? 1 : 36; var parts = new List<(V3, V3)>();
            for (int i = 0; i < n; i++) parts.Add((At(from + (to - from) * i / n, value(from + (to - from) * i / n)), At(from + (to - from) * (i + 1) / n, value(from + (to - from) * (i + 1) / n))));
            Add(scene.Shape(colour, 1, true).Lines(parts, letter * 0.1), when);
            if (dot) Dot(value, from, to, when);
            double t = from + (to - from) * nameAt; if (name != "") Text(name, At(t, value(t)) + new V3(nameSide, nameUp, 0) * letter, colour, when);
        }

        /// <summary>A dot that moves with the clock. Use it alone when a curve has several parts.</summary>
        public void Dot(Func<double, double> value, double from, double to, Func<bool> when = null) => dots.Add((scene.Shape("0F172A", 1, true).Ball(letter * 0.3, 12), value, from, to, when ?? (() => true)));

        /// <summary>Colours the area between the time axis and a straight curve.</summary>
        public void Area(string colour, Func<double, double> value, double from, double to, Func<bool> when)
        {
            var at = new[] { At(from, 0), At(from, value(from)), At(to, value(to)), At(to, 0) }.Select(p => new V3(p.X, p.Y, Z + 0.06));
            Add(scene.Shape(colour, 0.45, true).Set(at, new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }), when);
        }

        /// <summary>Asks the learner to draw first. The curves come later.</summary>
        public void Blank(Func<bool> until, string text = "Draw your graph on paper.\nYou will see it here later.") => Text(text, new V3((left + right) / 2, (low + high) / 2, Z), "64748B", () => !until());

        /// <summary>Call this in Pose. Shows what may be seen now, and moves the dots.</summary>
        public void Show(double now)
        {
            foreach (var (s, when) in shapes) s.Visible = On && when();
            foreach (var (s, text, when) in signs) { s.Visible = On && when(); if (text != null) s.Text = text(); }
            foreach (var (dot, value, from, to, when) in dots)
            {
                dot.Visible = On && when() && now >= from - 1e-9 && now <= to + 1e-9;
                if (dot.Visible) dot.At = At(now, value(now)) + new V3(0, 0, -0.1);
            }
        }
    }

    /// <summary>A thin level line from the ball to its dot on a position graph that has the same scale as the scene.</summary>
    class ProjectileLevel
    {
        readonly Shape line;
        public ProjectileLevel(Scene scene, double letter, string colour) { line = scene.Shape(colour, 0.6, true).Lines(new[] { (V3.Zero, new V3(1, 0, 0)) }, letter * 0.045); }
        public void Show(bool visible, double x, V3 to) { line.Visible = visible && to.X > x; line.At = new V3(x, to.Y, to.Z - 0.05); line.Scale = new V3(Math.Max(0.01, to.X - x), 1, 1); }
    }

    /// <summary>A bar between two heights that can change, with a label.</summary>
    class ProjectileGap
    {
        readonly Shape line; readonly Sign name; readonly double letter;
        public ProjectileGap(Scene scene, double letter, string colour) { this.letter = letter; line = scene.Shape(colour, 1, true).Lines(new[] { (V3.Zero, V3.Up) }, letter * 0.06); name = scene.Label("", 0, 0, 0, letter, colour); }
        public void Show(bool visible, double x, double from, double to, string text)
        { line.Visible = name.Visible = visible; line.At = new V3(x, from, -0.4); line.Scale = new V3(1, Math.Max(0.01, to - from), 1); name.Text = text; name.At = new V3(x, (from + to) / 2, -0.5); }
    }

    static class ProjectileShapes
    {
        /// <summary>Flat lines facing the viewer, as drawn with a thick pen. They join well at sharp corners.</summary>
        public static Shape Lines(this Shape s, IEnumerable<(V3 from, V3 to)> parts, double radius)
        {
            var points = new List<V3>(); var tri = new List<int>();
            void Disc(V3 at)
            {
                int first = points.Count; points.Add(at);
                for (int k = 0; k < 8; k++) { double a = -Math.PI * k / 4; points.Add(at + new V3(Math.Cos(a), Math.Sin(a), 0) * radius); tri.AddRange(new[] { first, first + 1 + k, first + 1 + (k + 1) % 8 }); }
            }
            foreach (var (from, to) in parts)
            {
                var d = (to - from).Unit; var n = new V3(-d.Y, d.X, 0) * radius; int i = points.Count;
                points.AddRange(new[] { from - n, from + n, to + n, to - n }); tri.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
                Disc(from); Disc(to);
            }
            return s.Set(points, tri);
        }
    }
}
