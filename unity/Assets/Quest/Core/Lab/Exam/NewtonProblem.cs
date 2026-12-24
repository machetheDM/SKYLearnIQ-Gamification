using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>One force on one body. Now gives it in newtons, in the directions of the scene.</summary>
    class NewtonForce
    {
        public string Name = "", Colour = "7C3AED", Ink = "6D28D9";
        public Func<V3> Now;
        /// <summary>Where it acts, in the body's own space. The front of the body is found by itself.</summary>
        public V3 At;
        /// <summary>True when its number may be shown, because it is given or its question is closed.</summary>
        public Func<bool> Known = () => false;
        /// <summary>True when the problem itself shows this force, as a diagram in a paper would.</summary>
        public bool Given;
        /// <summary>True while a given force has no number yet.</summary>
        public Func<bool> Unknown = () => false;
        public Func<bool> Acts = () => true;
        /// <summary>Names of the components along and perpendicular to the surface. Leave empty for a force that needs none.</summary>
        public string Along = "", Across = "";
        public Func<bool> PartsKnown = () => false;
        /// <summary>The angle in degrees between this force and the horizontal, when the problem uses one.</summary>
        public Func<double> Angle;
        public Func<string> AngleText;
        /// <summary>Draws the arrow so that its point, not its tail, is at the place where the force acts.</summary>
        public bool Push;
        /// <summary>Puts the name below the arrow.</summary>
        public bool Below;

        internal VectorArrow Arrow, AlongArrow, AcrossArrow; internal Sign Sign, AlongSign, AcrossSign; internal NewtonArc Arc;

        public static NewtonForce Weight(Func<double> newtons) => new NewtonForce { Name = "w", Now = () => new V3(0, -newtons(), 0) };
        public static NewtonForce Normal(Func<V3> now) => new NewtonForce { Name = "N", Colour = "2563EB", Ink = "1D4ED8", Now = now };
        public static NewtonForce Friction(string name, Func<V3> now) => new NewtonForce { Name = name, Colour = "DC2626", Ink = "B91C1C", Now = now, Below = true };
        public static NewtonForce Tension(Func<V3> now) => new NewtonForce { Name = "T", Colour = "EA580C", Ink = "C2410C", Now = now };
        public static NewtonForce Applied(Func<V3> now) => new NewtonForce { Name = "F", Colour = "059669", Ink = "047857", Now = now, Given = true, Known = () => true };
    }

    /// <summary>Something that touches a body: a surface along a line, or a string at a point.</summary>
    class NewtonTouch
    {
        public string Name = ""; public V3 From, To, Label;
        /// <summary>For a string or rope: the way it leaves the body, in the scene's directions.</summary>
        public Func<V3> Leaves;
        /// <summary>True when the scene already shows the pull at this point as a given force.</summary>
        public bool Given;
        internal Shape Mark, Stub; internal Sign Sign; internal V3 Made;
    }

    /// <summary>A body that the learner can pull apart from its surroundings.</summary>
    class NewtonBody
    {
        public string Name; public Prop Prop;
        /// <summary>Its middle and its depth, in its own space.</summary>
        public V3 Middle; public double Depth = 1.3;
        public List<NewtonForce> Forces = new List<NewtonForce>(); public List<NewtonTouch> Touches = new List<NewtonTouch>();
        /// <summary>Its forces stay hidden until this is true.</summary>
        public Func<bool> Closed = () => true;
        public Func<bool> NetKnown = () => false;
        /// <summary>True while its forces must stay out of the whole scene.</summary>
        public Func<bool> Quiet = () => false;
        /// <summary>Where the net force is drawn, from the middle of the body.</summary>
        public V3 NetAt = new V3(-2.3, -1.9, 0);
        /// <summary>The angle of the surface under it, in degrees.</summary>
        public Func<double> Slope = () => 0;
        /// <summary>The name of that angle, when its number must not be shown.</summary>
        public Func<string> SlopeText;
        public V3 Net() => Forces.Where(f => f.Acts()).Aggregate(V3.Zero, (sum, f) => sum + f.Now());
        internal V3 HomeAt, HomeTurn; internal double Out;
    }

    /// <summary>An angle: a level line, an arc and a label.</summary>
    class NewtonArc
    {
        readonly Shape line, arc; public readonly Sign Sign; double a0 = double.NaN, a1, made;
        public NewtonArc(Scene scene, double size) { line = scene.Shape("64748B", 1, true); arc = scene.Shape("64748B", 1, true); Sign = scene.Label("", 0, 0, 0, size, "334155"); Hide(); }
        public void Hide() { line.Visible = arc.Visible = Sign.Visible = false; }
        /// <summary>Angles are in degrees from the right, turning up. The plain line is drawn along the first.</summary>
        public void Show(V3 at, double from, double to, double radius, string text, double size)
        {
            if (Math.Abs(from - a0) > 0.05 || Math.Abs(to - a1) > 0.05 || radius != made)
            {
                a0 = from; a1 = to; made = radius;
                line.Tube(new[] { V3.Zero, NewtonProblem.Way(from) * (radius * 1.45) }, 0.02, 5);
                arc.Tube(Enumerable.Range(0, 13).Select(i => NewtonProblem.Way(from + (to - from) * i / 12) * radius).ToArray(), 0.022, 5);
            }
            line.At = arc.At = at; line.Visible = arc.Visible = Math.Abs(to - from) > 1; Sign.Visible = text != ""; Sign.Text = text; Sign.Size = size;
            Sign.At = at + NewtonProblem.Way((from + to) / 2) * (radius + size * 1.25);
        }
    }

    /// <summary>A string that is made again only when it moves.</summary>
    class NewtonString
    {
        public readonly Shape Shape; readonly double radius; List<V3> made = new List<V3>();
        public NewtonString(Scene scene, string colour = "3F2A14", double radius = 0.035) { Shape = scene.Shape(colour); this.radius = radius; }
        public void Through(params V3[] path) => Through(path.ToList());
        public void Through(List<V3> path)
        {
            if (made.Count == path.Count && !path.Where((p, i) => (p - made[i]).Length > 0.004).Any()) return;
            made = path; Shape.Tube(path, radius, 6);
        }
        /// <summary>Part of a circle round a pulley, between two angles in degrees.</summary>
        public static IEnumerable<V3> Round(V3 centre, double radius, double from, double to) => Enumerable.Range(0, 9).Select(i => centre + NewtonProblem.Way(from + (to - from) * i / 8) * radius);
    }

    /// <summary>
    /// The engine of the Newton's laws problems. The learner looks at the whole scene, or pulls one body apart from
    /// everything that touches it. First the yellow marks show only the places of contact. When the question about the
    /// free-body diagram is closed, the forces take their place, to scale. They can also be drawn as on paper, from a dot.
    /// </summary>
    public abstract class NewtonProblem : ExamProblem
    {
        protected const double G = 9.8;
        const double Letters = 0.36;                        // size of the names beside a body that is pulled out
        const int Whole = 0;

        LabChoice look, draw; Shape sheet, dot; VectorArrow net; Sign netSign; NewtonArc slopeArc;
        readonly List<NewtonBody> bodies = new List<NewtonBody>(); readonly List<Sign> sceneSigns = new List<Sign>(), away = new List<Sign>();
        bool split;                                         // some force here has components
        double cx, cy, distance = 20, yaw, pitch = 6;
        /// <summary>Units of arrow for each newton in the whole scene.</summary>
        protected double ArrowScale = 0.05;
        protected double SignSize = 0.5;

        public override string Topic => "Newton's laws";
        public override string Subject => "Physics";

        // ---- for the problems
        internal static V3 Way(double degrees) => new V3(Math.Cos(degrees * Math.PI / 180), Math.Sin(degrees * Math.PI / 180), 0);
        protected static double Sin(double degrees) => Math.Sin(degrees * Math.PI / 180);
        protected static double Cos(double degrees) => Math.Cos(degrees * Math.PI / 180);
        protected static double Deg(double radians) => radians * 180 / Math.PI;
        /// <summary>A given value is rounded as it is printed, so the learner and the scene use the same number.</summary>
        protected static double Given(double v, int places = 2) => Math.Round(v, places, MidpointRounding.AwayFromZero);

        /// <summary>Chooses values again until they give a sensible problem.</summary>
        protected static void Until(Func<bool> good, Action choose) { for (int i = 0; i < 400; i++) { choose(); if (good()) return; } throw new InvalidOperationException("No sensible values were found."); }

        protected void Camera(double x, double y, double wide, double yaw = 0, double pitch = 6) { cx = x; cy = y; distance = wide; this.yaw = yaw; this.pitch = pitch; }
        protected bool SeesWhole => look == null || look.Index == Whole;
        /// <summary>A label that belongs to the whole scene, and is put away when a body is pulled out.</summary>
        protected Sign Note(string text, double x, double y, double z, double size = 0.5, string colour = "0F172A") { var s = Scene.Label(text, x, y, z, size, colour); sceneSigns.Add(s); return s; }
        internal NewtonBody Pull(NewtonBody b) { bodies.Add(b); b.Prop.Tap = "look"; return b; }

        /// <summary>Puts out the scene, the bodies and the questions.</summary>
        protected abstract void SetUp();
        /// <summary>Puts every body where it belongs in the whole scene.</summary>
        protected abstract void Place(double dt);

        /// <summary>Shows the whole scene (0) or one body, with its forces (0), components (1) or the drawing on paper (2).</summary>
        protected void See(int body, int how = 0) { look.Index = body; draw.Index = how == 2 ? draw.Options.Length - 1 : split ? how : 0; }

        protected sealed override void Build()
        {
            SetUp();
            look = Choice("look", "Look at", new[] { "Whole scene" }.Concat(bodies.Select(b => b.Name + " alone")).ToArray(), () =>
            {
                if (look.Index == Whole) { Message = "This is the whole scene again."; return; }
                var b = bodies[look.Index - 1];
                Message = b.Closed() ? $"These are all the forces on {The(b.Name, false)}." : $"{The(b.Name, true)} is pulled apart from everything that touches it. A force acts at every yellow mark. Which force acts without touching?";
            });
            split = bodies.Any(b => b.Forces.Any(f => f.Along != ""));
            draw = Choice("draw", "Show", split ? new[] { "Forces", "Components", "As on paper" } : new[] { "Forces", "As on paper" }, () =>
            {
                Message = draw.Index == draw.Options.Length - 1 ? "This drawing earns the marks: every arrow starts at the dot, and has a head and a name. The lengths are not to scale."
                    : draw.Index == 1 ? "One force is split into two parts: along the surface and perpendicular to it. Drawn to scale." : "These are all the forces, drawn to scale.";
            }); draw.Visible = () => look.Index != Whole && bodies[look.Index - 1].Closed();
            foreach (var c in Controls) if (c.Id == "play" || c.Id == "pace" || c.Id == "time") { var was = c.Visible; c.Visible = () => look.Index == Whole && was(); }

            sheet = Scene.Shape("EEF3F7", 0, true).Panel(60, 44); dot = Scene.Shape("0F172A", 1, true).Ball(0.13);
            foreach (var b in bodies)
            {
                foreach (var f in b.Forces)
                {
                    f.Arrow = new VectorArrow(Scene, f.Colour, 0.055); f.Sign = Scene.Label("", 0, 0, 0, Letters, f.Ink);
                    if (f.Along != "") { f.AlongArrow = new VectorArrow(Scene, f.Colour, 0.045); f.AlongSign = Scene.Label("", 0, 0, 0, Letters, f.Ink); }
                    if (f.Across != "") { f.AcrossArrow = new VectorArrow(Scene, f.Colour, 0.045); f.AcrossSign = Scene.Label("", 0, 0, 0, Letters, f.Ink); }
                    if (f.Angle != null) f.Arc = new NewtonArc(Scene, Letters);
                }
                foreach (var t in b.Touches)
                {
                    t.Mark = Scene.Shape("FACC15", 1, true); t.Mark.Parent = b.Prop; t.Sign = Scene.Label(t.Name, 0, 0, 0, Letters, "854D0E");
                    double z = -b.Depth / 2 - 0.1; V3 a = new V3(t.From.X, t.From.Y, z), c = new V3(t.To.X, t.To.Y, z);
                    if (t.Leaves == null) t.Mark.Tube(new[] { a, c }, 0.075, 8); else { t.Mark.Ball(0.15); t.Mark.At = new V3(t.From.X, t.From.Y, 0); t.Stub = Scene.Shape("3F2A14"); }
                }
            }
            net = new VectorArrow(Scene, "0F172A", 0.055); netSign = Scene.Label("", 0, 0, 0, Letters, "0F172A"); slopeArc = new NewtonArc(Scene, Letters);
        }
        // "Crate A" is a name, but "Crate" needs an article
        static string The(string name, bool first) => name.Contains(' ') ? (first ? name : char.ToLowerInvariant(name[0]) + name.Substring(1)) : (first ? "The " : "the ") + name.ToLowerInvariant();

        // The sheet of paper stands between the scene and the viewer. A body that is pulled out hangs in front of it.
        V3 Front => new V3(cx, cy + 5, -8);            // high up, so that the floor stays out of view

        protected sealed override void Pose(double dt)
        {
            foreach (var s in away) s.Visible = true; away.Clear();
            Place(dt);
            bool any = look.Index != Whole; double most = 0;
            for (int i = 0; i < bodies.Count; i++)
            {
                var b = bodies[i]; b.HomeAt = b.Prop.At; b.HomeTurn = b.Prop.Turn;
                b.Out = dt == 0 ? (look.Index == i + 1 ? 1 : 0) : Ease(b.Out, look.Index == i + 1 ? 1 : 0, 7, dt);
                if (b.Out < 0.004) b.Out = 0; else if (b.Out > 0.996) b.Out = 1;
                if (b.Out > 0) b.Prop.At = V3.Lerp(b.HomeAt, Front - b.Middle.Turned(b.HomeTurn), b.Out);
                most = Math.Max(most, b.Out);
            }
            sheet.At = new V3(cx, Front.Y, -5.4); sheet.Visible = most > 0.01; sheet.Alpha = most > 0.99 ? 1 : most;
            if (any) Scene.Look(cx, Front.Y, Front.Z, 13.6 + 2 * Math.Max(0, bodies[look.Index - 1].Middle.Y - 0.7), 0, 3); else Scene.Look(cx, cy, 0, distance, yaw, pitch);
            if (any || most > 0.3) foreach (var s in sceneSigns) if (s.Visible) { s.Visible = false; away.Add(s); }
            dot.Visible = net.Shape.Visible = netSign.Visible = false; slopeArc.Hide();
            foreach (var b in bodies) Draw(b, any);
        }

        void Draw(NewtonBody b, bool any)
        {
            bool alone = b.Out > 0.55 && any && ReferenceEquals(bodies[look.Index - 1], b), closed = b.Closed(), paper = alone && closed && draw.Index == draw.Options.Length - 1, parts = alone && closed && !paper && draw.Index == 1;
            b.Prop.Visible = !paper;
            var middle = b.Prop.Place(new V3(b.Middle.X, b.Middle.Y, -b.Depth / 2 - 0.12)); double tilt = b.Slope();
            foreach (var t in b.Touches)
            {
                bool on = alone && !closed; t.Mark.Visible = t.Sign.Visible = on; if (t.Stub != null) t.Stub.Visible = on && !t.Given; if (!on) continue;
                t.Sign.At = b.Prop.Place((t.From + t.To) * 0.5) + t.Label;
                if (t.Leaves == null) continue;
                var end = t.Leaves().Unit * 1.1; if ((end - t.Made).Length > 0.01) { t.Made = end; t.Stub.Tube(new[] { V3.Zero, end }, 0.035, 6); }
                t.Stub.At = b.Prop.Place(new V3(t.From.X, t.From.Y, 0));
            }
            double biggest = b.Forces.Where(f => f.Acts()).Select(f => f.Now().Length).DefaultIfEmpty(1).Max(), scale = alone ? Math.Min(2.3, 3.6 - b.Middle.Y) / Math.Max(1e-6, biggest) : ArrowScale, size = alone ? Letters : SignSize;
            foreach (var f in b.Forces)
            {
                var newtons = f.Now(); var along = newtons * scale; if (paper) along = newtons.Unit * (0.7 + 0.7 * along.Length);   // so that a small force can be seen
                bool on = f.Acts() && (alone ? closed || f.Given : !any && b.Out < 0.3 && (closed && !b.Quiet() || f.Given));
                var from = paper ? middle + (f.Below ? Way(tilt - 90) * 0.13 : V3.Zero) : b.Prop.Place(new V3(f.At.X, f.At.Y, -b.Depth / 2 - 0.12));
                if (f.Push && !paper) from -= along;
                bool split = parts && f.Along != "" && on;
                f.Arrow.Show(from, along, on); f.Arrow.Shape.Alpha = split ? 0.3 : 1;
                Name(f.Sign, f.Arrow, (f.Known() || f.Given) && !f.Unknown() ? $"{f.Name} = {Num(newtons.Length)} N" : f.Name, from, along, size, f.Below, !split, f.Arc == null, paper);
                if (f.Along != "")
                {
                    V3 ax = Way(tilt), up = Way(tilt + 90), one = ax * V3.Dot(along, ax), two = up * V3.Dot(along, up);
                    f.AlongArrow.Show(from, one, split); f.AcrossArrow.Show(from, two, split);
                    string Part(string name, V3 v) => f.PartsKnown() ? $"{name} = {Num(v.Length / scale)} N" : name;
                    Name(f.AlongSign, f.AlongArrow, Part(f.Along, one), from, one, size, two.Y > 0, true); Name(f.AcrossSign, f.AcrossArrow, Part(f.Across, two), from, two, size, false, true);
                    if (!paper) f.AcrossSign.At += new V3(Math.Sign(f.At.X) * size * 1.6, 0, 0);
                }
                if (f.Arc != null)
                {
                    double a = f.Angle(), level = newtons.X < 0 ? 180 : 0, end = newtons.X < 0 ? (newtons.Y < 0 ? 180 + a : 180 - a) : newtons.Y < 0 ? -a : a;
                    if (on && (alone || f.Given) && f.Arrow.Shape.Visible && !(split && newtons.X < 0)) f.Arc.Show(f.Push ? from + along : from, f.Push ? 180 : level, f.Push ? 180 - a : end, Math.Max(alone ? 0.95 : 1.5, along.Length + 0.12), f.AngleText != null ? f.AngleText() : Num(a, 1) + "°", size * 0.9); else f.Arc.Hide();
                }
            }
            if (!alone) return;
            dot.Visible = paper; dot.At = middle;
            if (parts && tilt > 1) slopeArc.Show(middle, -90, -90 + tilt, 1.15, b.SlopeText != null ? b.SlopeText() : Num(tilt, 1) + "°", size * 0.9);
            if (closed && b.NetKnown() && !paper)
            {
                var sum = b.Net(); var at = new V3(cx, Front.Y, Front.Z - b.Depth / 2) + b.NetAt; bool none = sum.Length < 0.02;
                net.Show(at, sum * scale, !none); netSign.Visible = true; netSign.Size = size;
                netSign.Text = none ? "Net force = 0" : $"Net force = {Num(sum.Length)} N"; netSign.At = none ? at : at + sum * (scale / 2) + (Math.Abs(sum.X) >= Math.Abs(sum.Y) ? new V3(0, -0.42, 0) : new V3(1.75, 0, 0));
            }
        }

        /// <summary>Puts a name beside a level arrow, or past the end of an upright one.</summary>
        static void Name(Sign s, VectorArrow arrow, string text, V3 from, V3 along, double size, bool below, bool visible, bool past = false, bool paper = false)
        {
            s.Visible = visible && arrow.Shape.Visible; if (!s.Visible) return;
            s.Text = text; s.Size = size;
            double wide = size * (0.62 + 0.47 * text.Length); var way = along.Unit;
            if (Math.Abs(way.X) < 0.6) { s.At = from + along + way * (size * 0.95) + new V3(way.X * way.Y < 0 ? (way.Y > 0 ? 0 : way.X * wide * 0.85) : way.X * wide * 0.5, 0, 0); return; }
            if (paper && Math.Abs(way.Y) > 0.25) { s.At = from + along + new V3(Math.Sign(way.X) * wide * 0.35, below || !past && way.Y < 0 ? -size * 1.1 : size * 1.1, 0); return; }
            if (past && !below && Math.Abs(way.Y) > 0.3 && along.Length < wide / 2) { s.At = from + along + new V3(way.X * wide * 0.5, way.Y * size * 0.7, 0) + way * 0.15; return; }
            var up = new V3(-way.Y, way.X, 0); if (up.Y < 0) up = up * -1; if (below) up = up * -1;
            double far = Math.Max(along.Length * 0.62, wide / 2 + 0.12);
            s.At = from + way * far + up * (size * 0.95 + Math.Abs(way.Y) * wide * 0.36);
        }
    }
}
