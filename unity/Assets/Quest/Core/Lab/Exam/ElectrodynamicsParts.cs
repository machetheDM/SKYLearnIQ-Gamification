using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>What the electrodynamics exam problems share. 1 unit is 10 cm.</summary>
    public abstract class ElectrodynamicsProblem : ExamProblem
    {
        public override string Topic => "Electrodynamics";
        public override string Subject => "Physics";
        protected const string FrontView = "Clockwise and anticlockwise are as seen from the front, where the brushes are.";
        protected static readonly string[] AcSheet = { "V<sub>rms</sub> = V<sub>max</sub> / √2", "I<sub>rms</sub> = I<sub>max</sub> / √2", "P<sub>ave</sub> = V<sub>rms</sub>I<sub>rms</sub> = I<sub>rms</sub>²R = V<sub>rms</sub>² / R", "R = V / I", "W = PΔt" };
        /// <summary>The control with this id, to change when it can be used.</summary>
        protected LabControl The(string id) => Controls.Find(c => c.Id == id);
        /// <summary>A number with a fixed count of decimals, as a digital display shows it.</summary>
        protected static string Fix(double v, int places)
        {
            string s = Num(v, places); if (places == 0) return s;
            int comma = s.IndexOf(','); if (comma < 0) { comma = s.Length; s += ","; }
            return s.PadRight(comma + 1 + places, '0');
        }
        /// <summary>The value as a learner writes it down after rounding, for the next step of a calculation.</summary>
        protected static double Round(double v, int places = 2) => Math.Round(v, places, MidpointRounding.AwayFromZero);
    }

    static class ElectrodynamicsDraw
    {
        public const string Field = "0284C7", Move = "15803D", Charge = "F5B400", North = "DC2626", South = "2563EB", Plain = "8A94A3";

        /// <summary>Puts several surfaces into one shape, to keep the count low on phones.</summary>
        public static Shape Join(Shape into, params Shape[] parts)
        {
            var points = new List<V3>(); var tri = new List<int>();
            foreach (var s in parts)
            {
                int n = points.Count;
                for (int i = 0; i < s.Points.Length; i += 3) points.Add(new V3(s.Points[i], s.Points[i + 1], s.Points[i + 2]));
                tri.AddRange(s.Triangles.Select(t => t + n));
            }
            return into.Set(points, tri);
        }

        /// <summary>Rounds the corners of a path.</summary>
        public static List<V3> Bend(IList<V3> p, double radius = 0.2, int steps = 4)
        {
            var o = new List<V3> { p[0] };
            for (int i = 1; i + 1 < p.Count; i++)
            {
                double r = Math.Min(radius, Math.Min((p[i] - p[i - 1]).Length, (p[i + 1] - p[i]).Length) / 2);
                if (r < 1e-6) continue;
                V3 q = p[i] + (p[i - 1] - p[i]).Unit * r, s = p[i] + (p[i + 1] - p[i]).Unit * r;
                for (int k = 0; k <= steps; k++) { double t = (double)k / steps; o.Add(V3.Lerp(V3.Lerp(q, p[i], t), V3.Lerp(p[i], s, t), t)); }
            }
            o.Add(p[p.Count - 1]);
            return o;
        }

        /// <summary>The cross product of the real, right-handed world. The bench's z points away from the viewer, so the order is swapped.</summary>
        public static V3 Cross(V3 a, V3 b) => V3.Cross(b, a);

        /// <summary>The turn in degrees that carries a model's y axis to up and its z axis to ahead. The two must be at right angles.</summary>
        public static V3 Aim(V3 up, V3 ahead)
        {
            const double d = 180 / Math.PI;
            var side = V3.Cross(up, ahead); double cos = Math.Sqrt(ahead.X * ahead.X + ahead.Z * ahead.Z);
            double x = Math.Atan2(-ahead.Y, cos) * d;
            return cos < 1e-6 ? new V3(x, 0, Math.Atan2(-up.X, side.X) * d) : new V3(x, Math.Atan2(ahead.X, ahead.Z) * d, Math.Atan2(side.Y, up.Y) * d);
        }

        /// <summary>Turns v about an axis of length 1.</summary>
        public static V3 Swing(V3 v, V3 axis, double angle) => v * Math.Cos(angle) + V3.Cross(axis, v) * Math.Sin(angle) + axis * (V3.Dot(axis, v) * (1 - Math.Cos(angle)));

        /// <summary>A flat ribbon that faces the viewer, for lines on a screen.</summary>
        public static Shape Ribbon(Shape into, IList<(double x, double y)> line, double width, double z = -0.02)
        {
            var points = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i < line.Count; i++)
            {
                var a = line[Math.Max(0, i - 1)]; var b = line[Math.Min(line.Count - 1, i + 1)];
                double dx = b.x - a.x, dy = b.y - a.y, l = Math.Max(1e-9, Math.Sqrt(dx * dx + dy * dy)); dx *= width / 2 / l; dy *= width / 2 / l;
                points.Add(new V3(line[i].x + dy, line[i].y - dx, z)); points.Add(new V3(line[i].x - dy, line[i].y + dx, z));
                if (i > 0) { int n = i * 2; tri.AddRange(new[] { n - 2, n - 1, n + 1, n - 2, n + 1, n }); }
            }
            return into.Set(points, tri);
        }
    }

    /// <summary>A path that charge follows, shown as moving dots of conventional current.</summary>
    class ElectrodynamicsFlow
    {
        const double Gap = 0.46;
        List<V3> path = new List<V3>(); double[] along = { 0 }; double phase;
        public double Length => along[along.Length - 1];
        public ElectrodynamicsFlow Set(params IEnumerable<V3>[] pieces)
        {
            path = pieces.SelectMany(p => p).ToList(); along = new double[path.Count];
            for (int i = 1; i < path.Count; i++) along[i] = along[i - 1] + (path[i] - path[i - 1]).Length;
            return this;
        }
        public V3 At(double s)
        {
            int i = Array.BinarySearch(along, s); if (i < 0) i = ~i;
            i = Math.Min(Math.Max(i, 1), path.Count - 1);
            return V3.Lerp(path[i - 1], path[i], (s - along[i - 1]) / Math.Max(1e-9, along[i] - along[i - 1]));
        }
        /// <summary>Speed is in units per second, and positive from the start of the path to its end.</summary>
        public void Move(Scene scene, double speed, double dt, double size)
        {
            phase = ((phase + speed * dt) % Gap + Gap) % Gap;
            for (double s = phase; s < Length; s += Gap) scene.Dots.Add(new Dot { At = At(s), Size = size, Alpha = 1, Colour = ElectrodynamicsDraw.Charge, Bright = true });
        }
    }

    /// <summary>
    /// A coil between two poles, which is a generator or a motor. Angle is 0 when the coil lies flat with its copper side on the
    /// left, and grows anticlockwise from the front. Current is positive when it leaves the coil at the brush on the right.
    /// </summary>
    class ElectrodynamicsMachine
    {
        public const double Axle = 1.85, Half = 1.22, Long = 1.15;
        static readonly double[] Heights = { -0.99, -0.66, -0.33, 0, 0.33, 0.66, 0.99 };
        readonly Scene scene; readonly double z;
        public readonly Prop Frame, Coil, Split, Slip, Left, Right;
        readonly Shape heads; readonly Shape[] lines, along; readonly VectorArrow[] sides; readonly Shape turn;
        public readonly Sign[] Names; readonly Sign fieldName;
        readonly ElectrodynamicsFlow inside = new ElectrodynamicsFlow(), outside = new ElectrodynamicsFlow();
        List<V3> load = new List<V3>();

        /// <summary>Degrees, anticlockwise from the front.</summary>
        public double Angle;
        /// <summary>1 when the north pole is on the left, and −1 when it is on the right.</summary>
        public int North = 1;
        /// <summary>False hides which pole is which.</summary>
        public bool Poles = true;
        public bool ShowField = true;
        /// <summary>False names the arrow on the copper side only.</summary>
        public bool BothNames { get; set; }
        bool slips = true; Action rewire = () => { };

        public ElectrodynamicsMachine(Scene scene, double z, bool slip)
        {
            this.scene = scene; this.z = z;
            Frame = scene.Add("ElectrodynamicsFrame", 0, 0, z); Coil = scene.Add("ElectrodynamicsCoil", 0, Axle, z);
            Split = scene.Add("SplitRing", 0, Axle, z - 0.4); Slip = scene.Add("SlipRings", 0, Axle, z - 0.4);
            Left = scene.Add("Brush"); Right = scene.Add("Brush", 0, 0, 0, 180);
            lines = Heights.Select(h =>
            {
                double w = Math.Sqrt(1.6 * 1.6 - h * h); var s = scene.Shape("7DD3FC", 1, true); s.At = new V3(0, Axle + h, z);
                return ElectrodynamicsDraw.Join(s, new[] { -0.75, 0, 0.75 }.Select(k => new Shape().Tube(new[] { new V3(-w, 0, k), new V3(w, 0, k) }, 0.016, 5)).ToArray());
            }).ToArray();
            heads = scene.Shape(ElectrodynamicsDraw.Field, 1, true); heads.At = new V3(0, Axle, z);
            ElectrodynamicsDraw.Join(heads, new[] { -0.99, 0, 0.99 }.SelectMany(h => new[] { -0.75, 0.75 }.Select(k => new Shape().Arrow(new V3(-0.2, h, k), new V3(0.2, h, k), 0.035))).ToArray());
            along = new[] { -1, 1 }.Select(s => { var a = scene.Shape(ElectrodynamicsDraw.Charge, 1, true).Arrow(new V3(0, 0, -0.62), new V3(0, 0, 0.62), 0.06); a.Parent = Coil; a.At = new V3(s * (Half - 0.24), 0, 0); a.Visible = false; return a; }).ToArray();
            sides = new[] { 0, 1 }.Select(_ => new VectorArrow(scene, "16A34A", 0.06)).ToArray();
            Names = new[] { 0, 1 }.Select(_ => scene.Label("", 0, 0, 0, 0.24, "166534")).ToArray();
            fieldName = scene.Label("", 0.75, Axle + 1.3, z + 0.6, 0.24, "0369A1");
            turn = scene.Shape("0F172A", 1, true); turn.At = new V3(0, Axle, z - 1.62); turn.Visible = false;
            Rings(slip);
        }

        public bool Slips => slips;
        public void Rings(bool slip)
        {
            slips = slip; Slip.Visible = slip; Split.Visible = !slip;
            Left.At = new V3(0, 0, z - (slip ? 2.0 : 2.2)); Right.At = new V3(0, 0, z - (slip ? 2.4 : 2.2)); rewire();
        }

        /// <summary>A curved arrow over the axle: 1 is clockwise, −1 is anticlockwise and 0 hides it.</summary>
        public void Turning(int clockwise)
        {
            turn.Visible = clockwise != 0; if (clockwise == 0) return;
            V3 On(double a, double r) => new V3(-clockwise * r * Math.Cos(a), r * Math.Sin(a), 0);
            const double r0 = 0.78;
            ElectrodynamicsDraw.Join(turn, new Shape().Tube(Enumerable.Range(0, 15).Select(i => On(0.75 + 1.35 * i / 14, r0)).ToList(), 0.04, 7), new Shape().Arrow(On(2.02, r0), On(2.02, r0) + (On(2.4, r0 * 0.97) - On(2.02, r0)).Unit * 0.36, 0.048));
        }

        double Cos => Math.Cos(Angle * Math.PI / 180);
        double Sin => Math.Sin(Angle * Math.PI / 180);
        /// <summary>True when the copper side is on the left.</summary>
        public bool CopperLeft => Cos >= 0;
        /// <summary>How much of its greatest value the flux linkage has now, from 0 to 1.</summary>
        public double Flux => Math.Abs(Sin);
        /// <summary>The middle of the copper side or of the silver side.</summary>
        public V3 Side(bool copper) => Coil.Place(new V3(copper ? -Half : Half, 0, 0));
        /// <summary>How the copper side moves when the coil turns: 1 is clockwise.</summary>
        public V3 Motion(int clockwise) => new V3(-Sin, Cos, 0) * clockwise;
        /// <summary>The right-hand rule for the copper side: from −1 to 1, positive away from the viewer.</summary>
        public double Induced(int clockwise) => ElectrodynamicsDraw.Cross(Motion(clockwise), new V3(North, 0, 0)).Z;
        /// <summary>The current that leaves at the brush on the right when current flows away from the viewer in the copper side.</summary>
        public double Out(double away) => slips || CopperLeft ? away : -away;
        /// <summary>The force on the copper side, from −1 to 1 upwards, when a current from the right-hand brush's side flows.</summary>
        public double Push(double current) => ElectrodynamicsDraw.Cross(new V3(0, 0, Out(current)), new V3(North, 0, 0)).Y;

        /// <summary>The leads and the load, from the brush on the right to the brush on the left.</summary>
        public void Connect(IEnumerable<V3> path)
        {
            load = path.ToList();
            List<V3> Arm(Prop b) => new[] { b.Anchor("Post"), b.Place(new V3(-1.0, 0.25, 0)), b.Place(new V3(-1.0, Axle - 0.5, 0)), b.Place(new V3(-0.62, Axle, 0)), b.Anchor("Tip") }.ToList();
            var home = Arm(Right); home.Reverse(); outside.Set(home, load, Arm(Left));
        }

        /// <summary>
        /// Puts everything in place. current is from −1 to 1 and sideArrows are the vectors on the copper side, or nothing.
        /// </summary>
        public void Pose(double dt, double current, V3 sideArrow, string sideName, bool dots = true, bool arrows = true, double pace = 1.5)
        {
            var at = new V3(0, 0, Angle % 360); Coil.Turn = at; Split.Turn = at; Slip.Turn = at;
            Frame["PoleL"].Colour = !Poles ? ElectrodynamicsDraw.Plain : North > 0 ? ElectrodynamicsDraw.North : ElectrodynamicsDraw.South;
            Frame["PoleR"].Colour = !Poles ? ElectrodynamicsDraw.Plain : North < 0 ? ElectrodynamicsDraw.North : ElectrodynamicsDraw.South;
            Frame["LeftN"].Visible = Poles && North > 0; Frame["LeftS"].Visible = Poles && North < 0; Frame["RightN"].Visible = Poles && North < 0; Frame["RightS"].Visible = Poles && North > 0;
            bool field = Poles && ShowField; heads.Visible = field; heads.Turn = new V3(0, North > 0 ? 0 : 180, 0);
            fieldName.Text = field ? North > 0 ? "Field →" : "← Field" : "";
            for (int i = 0; i < lines.Length; i++)
            {
                // A line goes through the coil if its height is less than the height of the coil's sides.
                bool through = Math.Abs(Heights[i]) < Half * Flux - 1e-6;
                lines[i].Visible = field; lines[i].Colour = through ? "0369A1" : "A5D8F3"; lines[i].Alpha = through ? 1 : 0.55;
            }
            double away = Out(current);
            for (int i = 0; i < 2; i++)
            {
                double way = i == 0 ? away : -away; bool copper = i == 0;
                along[i].Visible = arrows && Math.Abs(way) > 0.06; along[i].Turn = new V3(0, way > 0 ? 0 : 180, 0);
                var v = copper ? sideArrow : sideArrow * -1; var from = Side(copper) + v.Unit * 0.09;
                sides[i].Show(from, v); Names[i].Text = sides[i].Shape.Visible && (copper || BothNames) ? sideName : ""; Names[i].At = from + v + v.Unit * 0.2 + new V3(0, 0, -0.1);
            }
            scene.Dots.Clear();
            if (!dots) return;
            var way1 = ElectrodynamicsDraw.Bend(new[] { new V3(-0.15, 0, slips ? -2.0 : -2.1), new V3(-0.15, 0, -Long), new V3(-Half, 0, -Long), new V3(-Half, 0, Long), new V3(Half, 0, Long), new V3(Half, 0, -Long), new V3(0.15, 0, -Long), new V3(0.15, 0, slips ? -2.4 : -2.1) }, 0.16, 3);
            inside.Set(way1.Select(Coil.Place));
            inside.Move(scene, away * pace, dt, 0.105); if (load.Count > 1) outside.Move(scene, current * pace, dt, 0.062);
        }

        // ---- leads and the load in front of the machine
        /// <summary>Leads from both brushes to a load on the base, 2,75 in front of the coil, with a terminal on the left and one on the right. The points between are inside the load, from right to left.</summary>
        public void Wire(Shape leftLead, Shape rightLead, Prop part, params V3[] between) => Wire(leftLead, rightLead, part, "A", "B", between);
        public void Wire(Shape leftLead, Shape rightLead, Prop part, string left, string right, params V3[] between)
        {
            List<V3> Lead(Prop brush, V3 end)
            {
                var a = brush.Anchor("Post"); double side = Math.Sign(a.X);
                return ElectrodynamicsDraw.Bend(new[] { a, a + V3.Up * 0.24, new V3(a.X + side * 0.22, 0.5, a.Z - 0.25), new V3(a.X + side * 0.1, 0.42, end.Z - 0.1), new V3(end.X + side * 0.18, end.Y + 0.22, end.Z), end + V3.Up * 0.2, end }, 0.2);
            }
            rewire = () => Wire(leftLead, rightLead, part, left, right, between);
            var l = Lead(Left, part.Anchor(left)); var r = Lead(Right, part.Anchor(right));
            leftLead.Tube(l, 0.032, 7); rightLead.Tube(r, 0.032, 7);
            l.Reverse(); Connect(r.Concat(between.Select(part.Place)).Concat(l));
        }
    }

    /// <summary>A hand for Fleming's rules. The learner sets two of the three fingers, and the hand itself shows the third.</summary>
    class ElectrodynamicsHand
    {
        readonly bool right; readonly Shape[] arrows; readonly Sign[] names; readonly string[] words;
        public readonly Prop Prop;
        V3 up = V3.Up, ahead = new V3(1, 0, 0);
        /// <summary>Where the thumb and the first finger should point: at right angles to each other.</summary>
        public V3 Thumb = V3.Up, First = new V3(1, 0, 0);
        public bool Visible = true;

        public ElectrodynamicsHand(Scene scene, bool right, V3 at, double scale = 1.15)
        {
            this.right = right; Prop = scene.Add(right ? "ElectrodynamicsRightHand" : "ElectrodynamicsLeftHand", at.X, at.Y, at.Z); Prop.Scale = scale;
            words = new[] { right ? "Thumb: motion" : "Thumb: force", "First finger: field", "Second finger: current" };
            var colours = new[] { "16A34A", ElectrodynamicsDraw.Field, ElectrodynamicsDraw.Charge }; var ways = new[] { V3.Up, new V3(0, 0, 1), new V3(right ? -1 : 1, 0, 0) };
            var tips = new[] { "Thumb", "First", "Second" };
            arrows = tips.Select((t, i) => { var s = scene.Shape(colours[i], 1, true).Arrow(V3.Zero, ways[i] * 0.62, 0.05); s.Parent = Prop; s.At = Prop.Model.Anchors[t]; return s; }).ToArray();
            names = tips.Select((t, i) => scene.Label(words[i], 0, 0, 0, 0.23, new[] { "166534", "0369A1", "854D0E" }[i])).ToArray();
            this.ways = ways; this.tips = tips;
        }
        readonly V3[] ways; readonly string[] tips;

        /// <summary>Which way the second finger points now. For a right hand this is the induced current, and for a left hand the current.</summary>
        public V3 Second => right ? ElectrodynamicsDraw.Cross(Thumb, First) : ElectrodynamicsDraw.Cross(First, Thumb);

        public void Pose(double dt)
        {
            double step = dt == 0 ? 10 : dt * 5;
            V3 Toward(V3 from, V3 to, V3 axis)
            {
                double angle = Math.Acos(Math.Max(-1, Math.Min(1, V3.Dot(from, to)))); if (angle < 1e-4) return to;
                double way = V3.Dot(V3.Cross(from, to), axis) >= 0 ? 1 : -1; return angle <= step ? to : ElectrodynamicsDraw.Swing(from, axis, way * step);
            }
            // First the first finger turns about the thumb, and then the thumb about the first finger.
            if (Math.Abs(V3.Dot(up, First)) > 0.001) { up = Thumb; ahead = First; }
            if (V3.Dot(ahead, First) < 0.99999) ahead = Toward(ahead, First, up).Unit; else { ahead = First; up = Toward(up, Thumb, ahead).Unit; }
            Prop.Turn = ElectrodynamicsDraw.Aim(up, ahead); Prop.Visible = Visible;
            for (int i = 0; i < 3; i++)
            {
                arrows[i].Visible = Visible; names[i].Visible = Visible;
                var way = ways[i].Turned(Prop.Turn);
                names[i].At = Prop.Place(Prop.Model.Anchors[tips[i]] + ways[i] * 0.62) + way * 0.22 + new V3(0, Math.Abs(way.Y) > 0.5 ? 0 : 0.3, 0);
            }
        }
    }

    /// <summary>A screen with a graph, which moves in step with the scene.</summary>
    class ElectrodynamicsBoard
    {
        const double Right = 2.4, Bottom = -0.9, Top = 0.95;
        /// <summary>Where the vertical axis is, from −2,05. Move it to the right to make room for an end view.</summary>
        public double Left = -2.05;
        public readonly Prop Prop; readonly Scene scene; readonly Shape axes, dot; readonly List<Shape> lines = new List<Shape>(); readonly List<Sign> signs = new List<Sign>(); readonly List<string> keys = new List<string>();
        double maxX = 1, maxY = 1, minY = -1; bool visible = true, dotOn;

        public ElectrodynamicsBoard(Scene scene, V3 at, double scale = 1)
        {
            this.scene = scene; Prop = scene.Add("ElectrodynamicsBoard", at.X, at.Y, at.Z); Prop.Scale = scale;
            axes = scene.Shape("334155", 1, true); axes.Parent = Prop; dot = scene.Shape("DC2626", 1, true).Ball(0.09, 12); dot.Parent = Prop; dot.Visible = false;
        }

        public bool Visible { get => visible; set { visible = value; Prop.Visible = value; axes.Visible = value; dot.Visible = value && dotOn; foreach (var s in signs) s.Visible = value; for (int i = 0; i < lines.Count; i++) lines[i].Visible = value && lines[i].Points.Length > 0; } }
        double X(double x) => Left + (Right - Left) * x / maxX;
        double Y(double y) => Bottom + (Top - Bottom) * (y - minY) / (maxY - minY);

        Sign Write(string text, double x, double y, double size, string colour = "1E293B")
        {
            var s = scene.Display(Prop, "Screen", size, colour); s.Text = text; s.At = new V3(x, y, -0.03); s.Visible = visible; signs.Add(s); return s;
        }

        /// <summary>New axes. The ticks are values and the words at them; an empty word draws only the line.</summary>
        public void Axes(string title, string xName, double maxX, double minY, double maxY, IEnumerable<(double at, string text)> xs, IEnumerable<(double at, string text)> ys)
        {
            this.maxX = maxX; this.minY = minY; this.maxY = maxY;
            foreach (var s in signs) { s.Text = ""; s.Visible = false; }
            int used = 0; Sign Put(string text, double x, double y, double size)
            {
                if (used >= signs.Count) Write("", 0, 0, 0.2);
                var s = signs[used++]; s.Text = text; s.At = new V3(x, y, -0.03); s.Size = size; s.Visible = visible; return s;
            }
            var parts = new List<Shape>(); void Line(double x0, double y0, double x1, double y1, double w) => parts.Add(ElectrodynamicsDraw.Ribbon(new Shape(), new[] { (x0, y0), (x1, y1) }, w, -0.012));
            Line(Left, Bottom - 0.02, Left, Top + 0.12, 0.028); Line(Left, Y(0), Right + 0.12, Y(0), 0.028);
            foreach (var (at, text) in xs) { Line(X(at), Y(0) - 0.06, X(at), Y(0) + 0.06, 0.022); if (text != "") Put(text, X(at), Y(0) - 0.2, 0.2); }
            foreach (var (at, text) in ys) { Line(Left - 0.06, Y(at), Left + 0.06, Y(at), 0.022); if (text != "") Put(text, Left - 0.33, Y(at), 0.2); }
            Put(title, (Left + Right) / 2, Top + 0.24, 0.22); Put(xName, Right - 0.25, Bottom - 0.24, 0.2);
            ElectrodynamicsDraw.Join(axes, parts.ToArray());
        }

        /// <summary>Draws y against x from one value to another. Nothing is drawn again unless the key changes.</summary>
        public void Curve(int slot, string key, string colour, Func<double, double> f, double from, double to, int steps = 120, double width = 0.045)
        {
            while (lines.Count <= slot) { var s = scene.Shape(colour, 1, true); s.Parent = Prop; s.Visible = false; lines.Add(s); keys.Add(""); }
            lines[slot].Colour = colour; key += "|" + Math.Round(to / maxX, 3);
            if (keys[slot] == key) { lines[slot].Visible = visible && lines[slot].Points.Length > 0; return; }
            keys[slot] = key;
            if (to - from < maxX * 0.002) { lines[slot].Set(new V3[0], new int[0]); lines[slot].Visible = false; return; }
            int n = Math.Max(2, (int)Math.Ceiling(steps * (to - from) / maxX));
            ElectrodynamicsDraw.Ribbon(lines[slot], Enumerable.Range(0, n + 1).Select(i => { double x = from + (to - from) * i / n; return (X(x), Y(f(x))); }).ToList(), width, -0.016 - 0.002 * slot);
            lines[slot].Visible = visible;
        }
        public void Hide(int slot) { if (slot < lines.Count) { keys[slot] = ""; lines[slot].Set(new V3[0], new int[0]); lines[slot].Visible = false; } }

        public void Mark(double x, double y, bool on = true) { dotOn = on; dot.At = new V3(X(x), Y(y), -0.05); dot.Visible = visible && on; }
        /// <summary>A name on the graph, such as a position of the coil.</summary>
        public Sign Name(string text, string colour = "1E293B", double size = 0.22) { var s = scene.Display(Prop, "Screen", size, colour); s.Text = text; s.Visible = false; return s; }
        public void Put(Sign s, double x, double y, bool on, double up = 0.17) { s.At = new V3(X(x), Y(y) + up, -0.06); s.Visible = on && visible; }
    }

    /// <summary>The machine seen from the front, as a flat drawing on the board: the coil end on, its motion and the field.</summary>
    class ElectrodynamicsEndView
    {
        const double R = 0.66;
        readonly Shape poles, field, copper, silver, motion, ghosts; readonly Sign[] letters; readonly List<Sign> marks = new List<Sign>(); readonly Scene scene; readonly ElectrodynamicsBoard board; readonly V3 at;
        public ElectrodynamicsEndView(Scene scene, ElectrodynamicsBoard board, double x, double y)
        {
            this.scene = scene; this.board = board; at = new V3(x, y, 0);
            Shape Make(string colour, double z) { var s = scene.Shape(colour, 1, true); s.Parent = board.Prop; s.At = at + new V3(0, 0, z); return s; }
            Shape Flat(params (double x, double y)[] corners) => new Shape().Set(corners.Select(c => new V3(c.x, c.y, 0)), Enumerable.Range(1, corners.Length - 2).SelectMany(i => new[] { 0, i, i + 1 }));
            Shape Bar(double x0, double y0, double x1, double y1, double w) => ElectrodynamicsDraw.Ribbon(new Shape(), new[] { (x0, y0), (x1, y1) }, w, 0);
            Shape Disc(double cx, double cy, double r) => Flat(Enumerable.Range(0, 16).Select(i => (cx - r * Math.Cos(i * Math.PI / 8), cy + r * Math.Sin(i * Math.PI / 8))).ToArray());
            poles = Make("CBD5E1", -0.012); ElectrodynamicsDraw.Join(poles, Flat((-1.24, -0.6), (-1.24, 0.6), (-0.98, 0.6), (-0.98, -0.6)), Flat((0.98, -0.6), (0.98, 0.6), (1.24, 0.6), (1.24, -0.6)));
            field = Make("7DD3FC", -0.012); ElectrodynamicsDraw.Join(field, new[] { -0.45, -0.15, 0.15, 0.45 }.SelectMany(h => new[] { Bar(-0.96, h, 0.82, h, 0.022), Flat((0.8, h - 0.055), (0.8, h + 0.055), (0.95, h)) }).ToArray());
            ghosts = Make("CBD5E1", -0.018); ghosts.Set(new V3[0], new int[0]);
            copper = Make("D9731A", -0.026); ElectrodynamicsDraw.Join(copper, Bar(0, 0, -R, 0, 0.05), Disc(-R, 0, 0.085));
            silver = Make("64748B", -0.026); ElectrodynamicsDraw.Join(silver, Bar(0, 0, R, 0, 0.05), Disc(R, 0, 0.085));
            // For a clockwise turn the copper side moves up when it is on the left.
            motion = Make("16A34A", -0.03); ElectrodynamicsDraw.Join(motion, Bar(-R, 0.1, -R, 0.3, 0.05), Flat((-R - 0.09, 0.28), (-R, 0.45), (-R + 0.09, 0.28)), Bar(R, -0.1, R, -0.3, 0.05), Flat((R + 0.09, -0.28), (R, -0.45), (R - 0.09, -0.28)));
            letters = new[] { board.Name("N", "B91C1C", 0.3), board.Name("S", "1D4ED8", 0.3), board.Name("Seen from the front", "1E293B", 0.19) };
            letters[0].At = at + new V3(-1.11, 0, -0.03); letters[1].At = at + new V3(1.11, 0, -0.03); letters[2].At = at + new V3(0, 1.2, -0.03);
        }

        /// <summary>Faint lines for the numbered positions. The angles are where the copper side is, in the machine's degrees.</summary>
        public void Positions(IList<double> angles)
        {
            var parts = angles.Select(a => { double r = a * Math.PI / 180; return ElectrodynamicsDraw.Ribbon(new Shape(), new[] { (0.0, 0.0), (-R * Math.Cos(r), -R * Math.Sin(r)) }, 0.02, 0); }).ToArray(); ElectrodynamicsDraw.Join(ghosts, parts);
            foreach (var (a, i) in angles.Select((a, i) => (a * Math.PI / 180, i))) { var s = board.Name((i + 1).ToString(), "9A3412", 0.22); s.At = at + new V3(-(R + 0.18) * Math.Cos(a), -(R + 0.24) * Math.Sin(a), -0.034); marks.Add(s); }
        }

        public void Pose(double angle, bool on, bool arrows)
        {
            foreach (var s in new[] { copper, silver, motion }) s.Turn = new V3(0, 0, angle % 360);
            foreach (var s in new[] { poles, field, copper, silver, ghosts }) s.Visible = on && s.Points.Length > 0; motion.Visible = on && arrows;
            foreach (var s in letters.Concat(marks)) s.Visible = on;
        }
    }
}
