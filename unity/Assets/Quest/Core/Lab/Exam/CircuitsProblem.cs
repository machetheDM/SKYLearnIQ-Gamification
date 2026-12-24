using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// What the electric circuit problems share. A problem lists its components on a plan, as x and z on the bench. The same plan
    /// gives the apparatus, the circuit diagram on the white board behind it, and a picture in which height is potential.
    /// All currents and potentials come from CircuitsNet. 1 unit is 10 cm.
    /// </summary>
    public abstract class CircuitsProblem : ExamProblem
    {
        public override string Topic => "Electric circuits";
        public override string Subject => "Physics";
        /// <summary>What the learner can change in this problem.</summary>
        protected virtual string Try => "Use the switch. Watch the meters, the bulbs and the moving charge.";
        public override string[] Method => new[]
        {
            "Read the problem. Find each part on the bench and on the diagram behind it.",
            Try,
            "Choose Potential as height. The battery lifts the charge, and each resistor lets it down again.",
            "Answer the questions. Press Show me to see what a question is about."
        };
        public override string Model => "Red wires are at a high potential and blue wires at a low one. " + DotsShow + " The bulbs keep the same resistance, as exam questions assume. A real filament has more resistance when it is hot.";
        protected const string DotsShow = "The yellow dots show conventional current, and move faster when the current is larger. Real charge moves much more slowly.";
        public override string[] DataSheet => new[] { "R = V / I", "emf = I(R + r)", "R<sub>s</sub> = R₁ + R₂ + ...", "1/R<sub>p</sub> = 1/R₁ + 1/R₂ + ...", "P = VI = I²R = V² / R", "W = VIΔt = I²RΔt" };

        protected readonly CircuitsNet Net = new CircuitsNet();
        const double Lie = 0.045, Post = 0.22, Wide = 0.028, BoardZ = 2.6, BoardY = 2.02, Gap = 0.36;
        const string Ink = "111827";
        double middle;                              // z of the plan that is at the middle of the board
        /// <summary>Speed of the dots for each ampere, and height for each volt.</summary>
        protected double Pace = 0.6, Lift = 0.18;
        /// <summary>How fast the dots move for a current. Change it when the currents in a problem are of very different sizes.</summary>
        protected virtual double Speed(double amps) => amps * Pace;

        LabChoice picture; double up, pulse;        // up is 0 for the bench and 1 for the picture of height
        double[] shown = new double[0];             // the potentials as drawn, which ease towards the real ones
        double drawnUp = -1; double[] drawn = new double[0];
        bool High => picture.Index == 1;
        Prop board; Shape ink, slopes, emfLine; Sign emfName; readonly List<(Shape shape, V3 at)> onBoard = new List<(Shape, V3)>(); readonly List<(Sign sign, V3 at)> words = new List<(Sign, V3)>();
        readonly List<(int node, Shape wire, Shape drop)> groups = new List<(int, Shape, Shape)>();
        readonly List<(CircuitsPart cell, CircuitsPart inner, Shape box)> batteries = new List<(CircuitsPart, CircuitsPart, Shape)>();

        // ---- laying out the plan
        static V3 P(double x, double z) => new V3(x, 0, z);
        CircuitsPart Put(CircuitsKind kind, string name, string label, double value, V3 a, V3 b, double side)
        {
            var p = new CircuitsPart { Kind = kind, Name = name, Label = label, Value = value, A = Net.Node(a), B = Net.Node(b), Side = side };
            Net.Parts.Add(p); return p;
        }
        /// <summary>A bare wire through the points x, z, x, z...</summary>
        protected void Wire(params double[] xz) { for (int i = 0; i + 3 < xz.Length; i += 2) Put(CircuitsKind.Wire, "", "", 0, P(xz[i], xz[i + 1]), P(xz[i + 2], xz[i + 3]), 1); }
        /// <summary>Side is 1 to write the label above or to the right of the symbol, and −1 for below or to the left.</summary>
        protected CircuitsPart Resistor(string label, double ohm, double x1, double z1, double x2, double z2, double side = 1) => Put(CircuitsKind.Resistor, label, label, ohm, P(x1, z1), P(x2, z2), side);
        protected CircuitsPart Rheostat(string label, double ohm, double x1, double z1, double x2, double z2, double side = 1) => Put(CircuitsKind.Rheostat, label, label, ohm, P(x1, z1), P(x2, z2), side);
        /// <summary>Rated is the power in watts at which the bulb has its normal brightness.</summary>
        protected CircuitsPart Lamp(string label, double ohm, double rated, double x1, double z1, double x2, double z2, double side = 1, string model = "Lamp")
        { var p = Put(CircuitsKind.Lamp, label, label, ohm, P(x1, z1), P(x2, z2), side); p.Rated = rated; p.Model = model; return p; }
        protected CircuitsPart Motor(string label, double ohm, double x1, double z1, double x2, double z2, double side = 1) => Put(CircuitsKind.Motor, label, label, ohm, P(x1, z1), P(x2, z2), side);
        protected CircuitsPart Switch(string name, bool closed, double x1, double z1, double x2, double z2, double side = 1) { var p = Put(CircuitsKind.Switch, name, name, 0, P(x1, z1), P(x2, z2), side); p.Open = !closed; return p; }
        /// <summary>A lead that the learner can clip on. It starts unconnected.</summary>
        protected CircuitsPart Loose(double x1, double z1, double x2, double z2) { var p = Put(CircuitsKind.Loose, "wire", "", 0, P(x1, z1), P(x2, z2), 1); p.Open = true; return p; }
        /// <summary>Hidden says when the reading must not be seen, because a question asks for it.</summary>
        protected CircuitsPart Ammeter(string name, double x1, double z1, double x2, double z2, double side = 1, Func<bool> hidden = null) => Meter(CircuitsKind.Ammeter, name, x1, z1, x2, z2, side, hidden);
        protected CircuitsPart Voltmeter(string name, double x1, double z1, double x2, double z2, double side = 1, Func<bool> hidden = null) => Meter(CircuitsKind.Voltmeter, name, x1, z1, x2, z2, side, hidden);
        CircuitsPart Meter(CircuitsKind kind, string name, double x1, double z1, double x2, double z2, double side, Func<bool> hidden) { var p = Put(kind, name, name, 0, P(x1, z1), P(x2, z2), side); if (hidden != null) p.Hidden = hidden; return p; }

        /// <summary>A battery in its case, with its negative end at the first point. Give null for a battery with no internal resistance.</summary>
        protected CircuitsPart Battery(string emfLabel, string innerLabel, double emf, double r, double x1, double z1, double x2, double z2, double side = 1)
        {
            V3 a = P(x1, z1), b = P(x2, z2), d = (b - a).Unit, c = V3.Lerp(a, b, 0.5);
            if (innerLabel == null) { var only = Put(CircuitsKind.Cell, "battery", emfLabel, emf, a, b, side); batteries.Add((only, null, null)); return only; }
            // The point between the two parts is inside the case, at the height of their ends.
            V3 join = c + d * 0.24 + V3.Up * 0.27;
            var cell = Put(CircuitsKind.Cell, "battery", emfLabel, emf, a, join, side); var inner = Put(CircuitsKind.Inner, "r", innerLabel, r, join, b, side);
            cell.Middle = c - d * 0.36; inner.Middle = c + d * 0.62;
            batteries.Add((cell, inner, null)); return cell;
        }
        protected CircuitsPart InnerOf(CircuitsPart cell) => batteries.First(b => b.cell == cell).inner;

        /// <summary>Call this after the plan is complete. It makes everything the learner sees.</summary>
        protected void Assemble(double yaw = 0, double distance = 10.7, double high = 0.88)
        {
            SplitWires();
            foreach (var p in Net.Parts) Measure(p);
            middle = (Net.Nodes.Min(n => n.Z) + Net.Nodes.Max(n => n.Z)) / 2;
            view = (yaw, distance, high);
            board = Scene.Add("CircuitsWhiteboard", 0, 0, BoardZ); ink = Scene.Shape(Ink, 1, true); onBoard.Add((ink, V3.Zero));
            slopes = Scene.Shape("94A3B8", 0.22, true);
            for (int i = 0; i < batteries.Count; i++) if (batteries[i].inner != null) { var b = batteries[i]; b.box = Scene.Shape("93C5FD", 0.2, true); Case(b.box, b.cell, b.inner); batteries[i] = b; }
            foreach (var p in Net.Parts) Dress(p);
            Groups(); Diagram();
            emfLine = Scene.Shape("DC2626", 1, true); emfName = Scene.Label("emf", 0, 0, 0, 0.22, "B91C1C");
            picture = Choice("picture", "Picture", new[] { "Bench and diagram", "Potential as height" }, () => Message = High
                ? "Height is potential now. The battery lifts the charge. Each resistor is a slope down, and a voltmeter is the height between two points."
                : "This is the bench, with the same circuit on the board.");
            Net.Solve(); shown = (double[])Net.Potential.Clone(); Camera();
        }
        (double yaw, double distance, double high) view;
        /// <summary>Set this to look at a part of the scene.</summary>
        protected (double x, double z, double distance)? Close;
        void Camera()
        {
            if (Close is var (x, z, far)) { Scene.Look(x, High ? 1.1 : 0.9, z, far, High ? -24 : view.yaw, High ? 20 : 30); return; }
            if (High) Scene.Look(0, 1.05, 0, view.distance * view.high, -24, 24); else Scene.Look(0, 1.6, 0.7, view.distance, view.yaw, 27);
        }

        /// <summary>Cuts a wire wherever a point of the circuit lies on it, so that every branch point joins.</summary>
        void SplitWires()
        {
            for (int i = 0; i < Net.Parts.Count; i++)
            {
                var w = Net.Parts[i]; if (w.Kind != CircuitsKind.Wire) continue;
                V3 a = Net.Nodes[w.A], b = Net.Nodes[w.B];
                for (int n = 0; n < Net.Nodes.Count; n++)
                {
                    if (n == w.A || n == w.B) continue;
                    V3 c = Net.Nodes[n]; if (Math.Abs((c - a).Length + (b - c).Length - (b - a).Length) > 1e-6) continue;
                    Net.Parts.Add(new CircuitsPart { Kind = CircuitsKind.Wire, A = n, B = w.B }); w.B = n; i--; break;
                }
            }
        }

        static bool Bare(CircuitsPart p) => p.Kind == CircuitsKind.Wire;
        void Measure(CircuitsPart p)
        {
            V3 a = Net.Nodes[p.A], b = Net.Nodes[p.B], flat = new V3(b.X - a.X, 0, b.Z - a.Z);
            p.Along = flat.Unit; p.Turn = Math.Atan2(-p.Along.Z, p.Along.X) * 180 / Math.PI;
            if (p.Middle.Length == 0) { p.Middle = V3.Lerp(a, b, p.At); p.Middle = new V3(p.Middle.X, 0, p.Middle.Z); }
            bool meter = p.Kind == CircuitsKind.Ammeter || p.Kind == CircuitsKind.Voltmeter, across = Math.Abs(p.Along.X) > 0.5;
            p.Half = p.Kind == CircuitsKind.Inner ? 0.27 : p.Kind == CircuitsKind.Cell ? 0.48 : p.Kind == CircuitsKind.Motor ? 0.45 : p.Kind == CircuitsKind.Rheostat ? 0.61 : meter && !across ? 0.36 : 0.42;
            double post = p.Kind == CircuitsKind.Inner || p.Kind == CircuitsKind.Cell ? 0.27 : p.Kind == CircuitsKind.Rheostat ? 0.516 : meter && across ? 0.62 : Post;
            V3 ends(double s) => p.Middle + p.Along * (p.Half * s) + V3.Up * post + (meter && across ? new V3(0, 0, 0.2) : p.Kind == CircuitsKind.Motor ? new V3(0, 0, -0.16).Turned(new V3(0, p.Turn, 0)) : V3.Zero);
            p.From = ends(-1); p.To = ends(1);
            var path = p.Path; path.Clear();
            if (Bare(p)) { path.Add((a + V3.Up * Lie, 0)); path.Add((b + V3.Up * Lie, 1)); return; }
            if (p.Kind == CircuitsKind.Loose) { for (int i = 0; i <= 12; i++) { double t = i / 12.0; path.Add((V3.Lerp(a, b, t) + V3.Up * (Lie + 3.2 * t * (1 - t)) + new V3(0, 0, -1.2 * t * (1 - t)), t)); } return; }
            foreach (var q in Lead(p, true)) path.Add((q, 0));
            if (p.Kind == CircuitsKind.Lamp && p.Model == "Lamp") foreach (var (x, y) in new[] { (-0.1, 0.16), (-0.05, 0.62), (0.05, 0.62), (0.1, 0.16) }) path.Add((p.Middle + p.Along * x + V3.Up * y, x < 0 ? 0.3 : 0.7));
            if (p.Kind == CircuitsKind.Switch) { path.Add((p.Middle - p.Along * 0.24 + V3.Up * 0.26, 0.2)); path.Add((p.Middle + p.Along * 0.26 + V3.Up * 0.26, 0.8)); }
            foreach (var q in Lead(p, false)) path.Add((q, 1));
        }
        /// <summary>The lead from a point of the circuit up to a terminal, or down from the other terminal.</summary>
        List<V3> Lead(CircuitsPart p, bool first)
        {
            V3 n = Net.Nodes[first ? p.A : p.B], t = first ? p.From : p.To; var o = new List<V3>();
            if (n.Y > 0) { o.Add(n); o.Add(t); }
            else
            {
                n += V3.Up * Lie; double s = first ? -1 : 1;
                var foot = p.Middle + p.Along * (s * (p.Half + 0.2)) + V3.Up * Lie; bool short_ = V3.Dot(foot - n, p.Along) * s > 0;
                o.Add(n); if (!short_) { o.Add(foot); o.Add(new V3(foot.X, t.Y * 0.7, foot.Z + (t.Z - p.Middle.Z) * (Math.Abs(p.Along.X) > 0.5 ? 1 : 0))); } o.Add(t);
            }
            if (!first) o.Reverse();
            return o;
        }

        // ---- the bench
        void Case(Shape s, CircuitsPart cell, CircuitsPart inner)
        {
            V3 d = cell.Along, w = V3.Cross(V3.Up, d) * 0.33, a = cell.Middle - d * 0.6, b = inner.Middle + d * 0.4; const double h = 0.6;
            var p = new[] { a - w, a + w, b + w, b - w }; var all = p.Concat(p.Select(q => q + V3.Up * h));
            s.Set(all, new[] { 0, 4, 5, 0, 5, 1, 1, 5, 6, 1, 6, 2, 2, 6, 7, 2, 7, 3, 3, 7, 4, 3, 4, 0, 4, 7, 6, 4, 6, 5 });
        }

        void Dress(CircuitsPart p)
        {
            string model = p.Kind == CircuitsKind.Resistor ? "Resistor" : p.Kind == CircuitsKind.Rheostat ? "Rheostat" : p.Kind == CircuitsKind.Lamp ? p.Model : p.Kind == CircuitsKind.Motor ? "CircuitsStarter" : p.Kind == CircuitsKind.Switch ? "Switch"
                : p.Kind == CircuitsKind.Cell ? "CircuitsBattery" : p.Kind == CircuitsKind.Inner ? "CircuitsInner" : p.Kind == CircuitsKind.Ammeter || p.Kind == CircuitsKind.Voltmeter ? "CircuitsMeter" : null;
            if (p.Kind == CircuitsKind.Loose) p.Cable = Scene.Shape("111827");
            if (model == null) return;
            p.Prop = Scene.Add(model, p.Middle.X, 0, p.Middle.Z, p.Turn);
            if (p.Kind == CircuitsKind.Rheostat) p.Prop.Scale = 0.6;
            if (model == "CircuitsMeter")
            {
                bool across = Math.Abs(p.Along.X) > 0.5; p.Prop.Turn = V3.Zero; p.Prop["PostsX"].Visible = across; p.Prop["PostsZ"].Visible = !across;
                if (p.Kind == CircuitsKind.Voltmeter) p.Prop["Case"].Colour = "2F6FE4";
            }
            if (Slopes(p) || p.Kind == CircuitsKind.Voltmeter) p.Plank = Scene.Shape(p.Kind == CircuitsKind.Voltmeter ? "1D4ED8" : p.Kind == CircuitsKind.Cell ? "16A34A" : "94A3B8", 1, p.Kind == CircuitsKind.Voltmeter);
            if (p.Kind == CircuitsKind.Lamp) p.Halo = new[] { 0.2, 0.42 }.Select(r => Scene.Shape("FFDF80", 0, true).Ball(r, 12)).ToArray();
            p.Tag = Scene.Label("", 0, 0, 0, 0.22, p.Kind == CircuitsKind.Voltmeter ? "1D4ED8" : p.Kind == CircuitsKind.Ammeter ? "92400E" : "0F172A");
        }
        static bool Slopes(CircuitsPart p) => p.Kind == CircuitsKind.Resistor || p.Kind == CircuitsKind.Rheostat || p.Kind == CircuitsKind.Lamp || p.Kind == CircuitsKind.Motor || p.Kind == CircuitsKind.Cell || p.Kind == CircuitsKind.Inner;

        /// <summary>One surface for all the wire that is joined, because all of it has the same potential.</summary>
        void Groups()
        {
            var of = Enumerable.Range(0, Net.Nodes.Count).ToArray();
            int Root(int i) => of[i] == i ? i : of[i] = Root(of[i]);
            foreach (var w in Net.Parts.Where(Bare)) of[Root(w.A)] = Root(w.B);
            foreach (var g in Enumerable.Range(0, Net.Nodes.Count).GroupBy(Root))
            {
                var tubes = new List<Shape>(); var points = new List<V3>(); var tri = new List<int>();
                void Curtain(V3 a, V3 b) { int n = points.Count; points.AddRange(new[] { new V3(a.X, 0, a.Z), new V3(a.X, 1, a.Z), new V3(b.X, 1, b.Z), new V3(b.X, 0, b.Z) }); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); }
                foreach (var p in Net.Parts)
                {
                    if (Bare(p)) { if (g.Contains(p.A)) { tubes.Add(new Shape().Tube(p.Path.Select(q => q.at).ToList(), Wide, 7)); Curtain(Net.Nodes[p.A], Net.Nodes[p.B]); } continue; }
                    if (p.Kind == CircuitsKind.Loose) continue;
                    foreach (bool first in new[] { true, false })
                        if (g.Contains(first ? p.A : p.B)) { var way = Lead(p, first); tubes.Add(new Shape().Tube(way, Wide, 7)); Curtain(way[0], way[way.Count - 1]); }
                }
                foreach (int n in g) if (Net.Parts.Count(p => p.A == n || p.B == n) > 2 && Net.Nodes[n].Y == 0) { var b = new Shape().Ball(0.07, 10); tubes.Add(Moved(b, Net.Nodes[n] + V3.Up * Lie)); }
                if (tubes.Count == 0) continue;
                groups.Add((g.Key, Join(Scene.Shape("2563EB"), tubes), Scene.Shape("2563EB", 0.18, true).Set(points, tri)));
            }
        }
        static Shape Moved(Shape s, V3 by) => new Shape().Set(Enumerable.Range(0, s.Points.Length / 3).Select(i => new V3(s.Points[i * 3], s.Points[i * 3 + 1], s.Points[i * 3 + 2]) + by), s.Triangles);
        static Shape Join(Shape into, IEnumerable<Shape> parts)
        {
            var points = new List<V3>(); var tri = new List<int>();
            foreach (var s in parts) { int n = points.Count; for (int i = 0; i < s.Points.Length; i += 3) points.Add(new V3(s.Points[i], s.Points[i + 1], s.Points[i + 2])); tri.AddRange(s.Triangles.Select(t => t + n)); }
            return into.Set(points, tri);
        }

        // ---- the diagram. Everything is flat and faces the viewer.
        class CircuitsPen
        {
            public readonly List<V3> Points = new List<V3>(); public readonly List<int> Tri = new List<int>();
            public void Line(V3 a, V3 b, double w = 0.04)
            {
                V3 d = (b - a).Unit, s = new V3(-d.Y, d.X, 0) * (w / 2), e = d * (w / 2); a -= e; b += e; int n = Points.Count;
                Points.AddRange(new[] { a - s, a + s, b + s, b - s }); Tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
            }
            public void Dot(V3 c, double r) { int n = Points.Count; Points.Add(c); for (int i = 0; i <= 14; i++) { double t = -i * Math.PI / 7; Points.Add(c + new V3(Math.Cos(t), Math.Sin(t), 0) * r); if (i > 0) Tri.AddRange(new[] { n, n + i, n + i + 1 }); } }
            public void Circle(V3 c, double r) { for (int i = 0; i < 28; i++) { double t = i * Math.PI / 14, u = t + Math.PI / 14; Line(c + new V3(Math.Cos(t), Math.Sin(t), 0) * r, c + new V3(Math.Cos(u), Math.Sin(u), 0) * r, 0.036); } }
            public void Loop(params V3[] p) { for (int i = 0; i < p.Length; i++) Line(p[i], p[(i + 1) % p.Length]); }
            public void Dashes(V3 a, V3 b) { double l = (b - a).Length; for (double s = 0; s < l; s += 0.16) Line(V3.Lerp(a, b, s / l), V3.Lerp(a, b, Math.Min(1, (s + 0.09) / l)), 0.022); }
            public Shape Into(Shape s) => s.Set(Points, Tri);
        }
        V3 OnBoard(V3 plan, double before = 0.004) => new V3(plan.X, BoardY + (plan.Z - middle) * 0.94, BoardZ - before);
        static double Symbol(CircuitsPart p) => p.Kind == CircuitsKind.Resistor || p.Kind == CircuitsKind.Rheostat ? 0.33 : p.Kind == CircuitsKind.Cell ? 0.28 : p.Kind == CircuitsKind.Inner ? 0.2 : p.Kind == CircuitsKind.Lamp ? 0.21 : 0.24;

        Sign Word(string text, V3 at, double size, string colour = Ink) { var s = Scene.Label(text, at.X, at.Y, at.Z, size, colour); s.Floats = false; words.Add((s, at)); return s; }
        void Beside(Sign s, CircuitsPart p, double away)
        {
            // About half the height of a letter for each letter, so that text next to an upright symbol clears it.
            var lines = s.Text.Split('\n'); double wide = lines.Max(l => l.Length) * s.Size * 0.5; bool across = Math.Abs(p.Along.X) > 0.5;
            if (p.Kind == CircuitsKind.Lamp && !across) away -= 0.09; var at = OnBoard(p.Middle, 0.012) + (across ? new V3(0, p.Side * (away + s.Size * (0.12 + 0.6 * lines.Length)), 0) : new V3(p.Side * (away + 0.08 + wide / 2), 0, 0));
            if (across && p.Label.Length > 5 && (p.Kind == CircuitsKind.Cell || p.Kind == CircuitsKind.Inner)) at += new V3(p.Kind == CircuitsKind.Cell ? -0.18 : 0.14, 0, 0); // room for two labels side by side
            for (int i = 0; i < words.Count; i++) if (words[i].sign == s) words[i] = (s, at);
        }

        void Diagram()
        {
            var pen = new CircuitsPen();
            foreach (var p in Net.Parts)
            {
                V3 a = OnBoard(Net.Nodes[p.A]), b = OnBoard(Net.Nodes[p.B]), c = OnBoard(p.Middle), d = new V3(p.Along.X, p.Along.Z, 0), s = new V3(-d.Y, d.X, 0);
                if (Bare(p)) { pen.Line(a, b); continue; }
                if (p.Kind == CircuitsKind.Loose) { p.Closed = Scene.Shape("DC2626", 1, true); var arc = new CircuitsPen(); for (int i = 0; i < 12; i++) { V3 At(int k) { double t = k / 12.0; return V3.Lerp(a, b, t) + new V3(0, 1.5 * t * (1 - t), -0.004); } arc.Line(At(i), At(i + 1), 0.05); } arc.Into(p.Closed); onBoard.Add((p.Closed, V3.Zero)); continue; }
                double h = Symbol(p); pen.Line(a, c - d * h); pen.Line(c + d * h, b);
                switch (p.Kind)
                {
                    case CircuitsKind.Resistor: case CircuitsKind.Inner: case CircuitsKind.Rheostat:
                        double w = p.Kind == CircuitsKind.Inner ? 0.1 : 0.13; pen.Loop(c - d * h - s * w, c - d * h + s * w, c + d * h + s * w, c + d * h - s * w);
                        if (p.Kind == CircuitsKind.Rheostat) { V3 tip = c + d * 0.27 + s * 0.27; pen.Line(c - d * 0.27 - s * 0.27, tip); pen.Line(tip, tip - s * 0.13, 0.035); pen.Line(tip, tip - d * 0.13, 0.035); }
                        break;
                    case CircuitsKind.Lamp: pen.Circle(c, h); foreach (int k in new[] { -1, 1 }) pen.Line(c - new V3(0.148, 0.148 * k, 0), c + new V3(0.148, 0.148 * k, 0), 0.03); break;
                    case CircuitsKind.Ammeter: case CircuitsKind.Voltmeter: case CircuitsKind.Motor: pen.Circle(c, h); p.Letter = Word(p.Kind == CircuitsKind.Motor ? "M" : p.Name, c - new V3(0, 0, 0.008), p.Name.Length > 1 ? 0.2 : 0.24); break;
                    case CircuitsKind.Cell:
                        for (int k = 0; k < 3; k++) { double t = -h + k * 2 * h / 2.6; pen.Line(c + d * t - s * 0.12, c + d * t + s * 0.12, 0.075); pen.Line(c + d * (t + h / 2.6) - s * 0.25, c + d * (t + h / 2.6) + s * 0.25, 0.035); }
                        pen.Line(c + d * (h * 1.92 - h + 0.02), c + d * h, 0.03); break;
                    case CircuitsKind.Switch:
                        pen.Dot(c - d * h, 0.05); pen.Dot(c + d * h, 0.05);
                        p.Closed = Scene.Shape(Ink, 1, true); p.Opened = Scene.Shape("DC2626", 1, true); var shut = new CircuitsPen(); shut.Line(c - d * h, c + d * h); shut.Into(p.Closed);
                        var apart = new CircuitsPen(); apart.Line(c - d * h, c - d * h + (d * 0.86 + s * (s.Y < 0 ? -0.5 : 0.5)) * (2 * h)); apart.Into(p.Opened); onBoard.Add((p.Closed, V3.Zero)); onBoard.Add((p.Opened, V3.Zero)); break;
                }
                if (p.Kind == CircuitsKind.Lamp) { var disc = new CircuitsPen(); disc.Dot(V3.Zero, 0.2); p.Glow = disc.Into(Scene.Shape("FDE047", 0, true)); onBoard.Add((p.Glow, c + new V3(0, 0, 0.002)));
                    if (p.Taken) { var none = new CircuitsPen(); none.Dot(V3.Zero, 0.19); p.Opened = none.Into(Scene.Shape("FFFFFF", 1, true)); onBoard.Add((p.Opened, c - new V3(0, 0, 0.004))); } }
                p.Mark = Word(p.Kind == CircuitsKind.Motor ? "" : p.Label, c, 0.24); Beside(p.Mark, p, p.Kind == CircuitsKind.Cell || p.Kind == CircuitsKind.Inner ? 0.36 : p.Kind == CircuitsKind.Rheostat ? 0.28 : p.Kind == CircuitsKind.Resistor ? 0.16 : 0.25);
            }
            foreach (var (cell, inner, _) in batteries)
            {
                if (inner == null) continue;
                V3 d = new V3(cell.Along.X, cell.Along.Z, 0), s = new V3(-d.Y, d.X, 0) * 0.33, a = OnBoard(cell.Middle) - d * 0.42, b = OnBoard(inner.Middle) + d * 0.33;
                pen.Dashes(a - s, b - s); pen.Dashes(b - s, b + s); pen.Dashes(b + s, a + s); pen.Dashes(a + s, a - s);
            }
            for (int n = 0; n < Net.Nodes.Count; n++) if (Net.Parts.Count(p => p.A == n || p.B == n) > 2) pen.Dot(OnBoard(Net.Nodes[n]), 0.06);
            pen.Into(ink);
        }

        /// <summary>A heading on the board and on the bench, for scenes with more than one circuit.</summary>
        protected void Heading(string text, double x, double z)
        {
            headings.Add(Scene.Label(text, x, 0.1, z, 0.24, "1E40AF")); Word(text, OnBoard(P(x, z), 0.012), 0.27, "1E40AF");
        }
        readonly List<Sign> headings = new List<Sign>();

        // ---- using it
        /// <summary>Call this after a switch or a value has changed.</summary>
        protected void Change() => Net.Solve();
        protected LabButton SwitchButton(string id, CircuitsPart s, Func<string> say, Action also = null)
        {
            var b = Button(id, s.Name, () => { s.Open = !s.Open; also?.Invoke(); Change(); Message = say(); }); b.Text = () => (s.Open ? "Close switch " : "Open switch ") + s.Name;
            s.Prop.Tap = id; return b;
        }
        /// <summary>For Question.Show and Question.Prove: sets the picture and the switches, and says what to look at.</summary>
        protected Action See(string say, bool height, params (CircuitsPart part, bool closed)[] set) => () =>
        {
            foreach (var (part, closed) in set) part.Open = !closed;
            Close = null; Reset(); picture.Index = height ? 1 : 0; Change(); Message = say;
        };
        /// <summary>For a problem with more state than its switches. See calls it first.</summary>
        protected virtual void Reset() { }
        protected static string Amp(CircuitsPart p) => p.Hidden() ? "?" : Reading(p, "A");
        protected static string Volt(CircuitsPart p) => p.Hidden() ? "?" : Reading(p, "V");
        static string Reading(CircuitsPart p, string unit) { double v = Math.Abs(unit == "A" ? p.Amps : p.Volts); return Num(v) + " " + unit; }

        V3 Raise(double v) => V3.Up * (v * Lift * up);
        static string Warmth(double t)
        {
            var c = new[] { "2563EB", "0D9488", "F59E0B", "DC2626" }; t = Math.Max(0, Math.Min(1, t)) * 3; int i = Math.Min(2, (int)t);
            return Mix(c[i], c[i + 1], t - i);
        }

        protected override void Pose(double dt)
        {
            double k = dt == 0 ? 1 : dt; pulse += dt;
            up = Math.Abs(up - (High ? 1 : 0)) < 0.004 ? High ? 1 : 0 : Ease(up, High ? 1 : 0, 5, k);
            double top = Net.Parts.Where(p => p.Kind == CircuitsKind.Cell).Max(p => p.Value);
            for (int i = 0; i < shown.Length; i++) shown[i] = Math.Abs(shown[i] - Net.Potential[i]) < 0.002 ? Net.Potential[i] : Ease(shown[i], Net.Potential[i], 6, k);
            bool moved = drawn.Length != shown.Length || Math.Abs(drawnUp - up) > 1e-9 || Enumerable.Range(0, shown.Length).Any(i => Math.Abs(shown[i] - drawn[i]) > 1e-9);
            Camera();

            V3 sink = V3.Up * (-5.2 * up);
            board.At = new V3(0, sink.Y, BoardZ); board.Visible = up < 0.99;
            foreach (var (shape, at) in onBoard) { shape.At = at + sink; shape.Visible = up < 0.99; }
            foreach (var (sign, at) in words) { sign.At = at + sink; sign.Visible = up < 0.99; }
            foreach (var (node, wire, drop) in groups)
            {
                double y = shown[node] * Lift * up; wire.At = V3.Up * y; wire.Colour = drop.Colour = Warmth(shown[node] / top);
                drop.Visible = y > 0.02; drop.Scale = new V3(1, Math.Max(0.001, y), 1);
            }
            foreach (var (cell, inner, box) in batteries) if (box != null) { box.Scale = new V3(1, 1 + up * top * Lift / 0.6, 1); box.Alpha = 0.2 - 0.08 * up; }
            if (moved) { Ramps(top); drawnUp = up; drawn = (double[])shown.Clone(); }

            Scene.Dots.Clear();
            foreach (var p in Net.Parts) { Place(p, k); Stream(p, dt); }
        }

        void Ramps(double top)
        {
            var skirts = new List<Shape>();
            foreach (var p in Net.Parts)
            {
                if (p.Plank == null) continue;
                V3 a = p.From + Raise(shown[p.A]), b = p.To + Raise(shown[p.B]); p.Plank.Visible = up > 0.02;
                if (p.Kind == CircuitsKind.Voltmeter)
                {
                    if (Math.Abs(a.Y - b.Y) < 0.12) { p.Plank.Visible = false; continue; }
                    V3 low = new V3(p.Middle.X, Math.Min(a.Y, b.Y) - p.From.Y + Lie, p.Middle.Z), high = new V3(low.X, Math.Max(a.Y, b.Y) - p.From.Y + Lie, low.Z), mid = V3.Lerp(low, high, 0.5);
                    Join(p.Plank, new[] { new Shape().Arrow(mid, high), new Shape().Arrow(mid, low), Bar(a, high), Bar(b, low) }); continue;
                }
                V3 s = V3.Cross(V3.Up, p.Along) * 0.1, u = V3.Cross(s.Unit, (b - a).Unit); u = u * (u.Y < 0 ? 0.09 : -0.09); a += u; b += u; V3 t = u * 0.4;
                p.Plank.Set(new[] { a - s, a + s, b + s, b - s, a - s + t, a + s + t, b + s + t, b - s + t }, new[] { 0, 1, 2, 0, 2, 3, 4, 6, 5, 4, 7, 6, 0, 4, 5, 0, 5, 1, 2, 6, 7, 2, 7, 3, 1, 5, 6, 1, 6, 2, 3, 7, 4, 3, 4, 0 });
                p.Plank.Colour = p.Kind == CircuitsKind.Cell ? "16A34A" : Warmth((shown[p.A] + shown[p.B]) / 2 / top);
                skirts.Add(new Shape().Set(new[] { new V3(a.X, 0, a.Z), a, b, new V3(b.X, 0, b.Z) }, new[] { 0, 1, 2, 0, 2, 3 }));
            }
            slopes.Visible = up > 0.02; Join(slopes, skirts);
            // The level that the terminals would have if the battery lost no volts inside.
            var battery = batteries[0]; emfLine.Visible = emfName.Visible = battery.inner != null && up > 0.3;
            if (!emfLine.Visible) return;
            double y = battery.cell.Value * Lift * up + 0.27, z = battery.cell.Middle.Z + 0.02; var dashes = new List<Shape>();
            for (double x = -2.3; x < 2.8; x += 0.34) dashes.Add(Bar(new V3(x, y, z), new V3(x + 0.2, y, z)));
            Join(emfLine, dashes); emfName.At = Math.Abs(battery.cell.Along.X) > 0.5 ? new V3(-2.0, y + 0.22, z) : new V3(2.85, y + 0.3, z); emfName.Text = "emf";
        }
        static Shape Bar(V3 a, V3 b) => new Shape().Tube(new[] { a, b }, 0.016, 5);

        void Place(CircuitsPart p, double k)
        {
            if (p.Cable != null)
            {
                p.Cable.Visible = p.Closed.Visible = !p.Open; p.Closed.Visible &= up < 0.99; if (p.Open) return;
                if (p.Cable.Points.Length == 0) p.Cable.Tube(p.Path.Select(q => q.at).ToList(), 0.045, 8); p.Cable.At = Raise(shown[p.A]); return;
            }
            if (p.Prop == null) return;
            double ya = shown[p.A] * Lift * up, yb = shown[p.B] * Lift * up, length = 2 * p.Half;
            bool open = p.Kind == CircuitsKind.Switch;
            double tilt = Slopes(p) ? Math.Atan2(yb - ya, length) * 180 / Math.PI : 0, post = p.From.Y - p.Middle.Y;
            var turn = p.Kind == CircuitsKind.Ammeter || p.Kind == CircuitsKind.Voltmeter ? V3.Zero : new V3(0, p.Turn, tilt);
            double level = Slopes(p) ? (ya + yb) / 2 : open ? ya : ya;
            p.Prop.Turn = turn; p.Prop.At = p.Middle + V3.Up * (level + post) - (V3.Up * post).Turned(turn);
            double head = p.Kind == CircuitsKind.Lamp ? 1.02 : p.Kind == CircuitsKind.Motor ? 1.08 : p.Kind == CircuitsKind.Ammeter || p.Kind == CircuitsKind.Voltmeter ? 0.5 : p.Kind == CircuitsKind.Rheostat ? 0.72 : 0.66;
            p.Tag.At = p.Prop.At + V3.Up * head + new V3(0, 0, p.Prop.Model.Name == "CircuitsMeter" ? -0.2 : 0);
            if (up > 0.02 && Slopes(p) && Math.Abs(p.Along.X) < 0.5) p.Tag.At += new V3((p.Middle.X > 2 ? 0.35 : 0.3 * p.Side) * up, 0, 0);

            string text = p.Label;
            if (p.Kind == CircuitsKind.Ammeter || p.Kind == CircuitsKind.Voltmeter) { string r = p.Kind == CircuitsKind.Ammeter ? Amp(p) : Volt(p); text = p.Name + " = " + r; if (p.Mark.Text != r) { p.Mark.Text = r; Beside(p.Mark, p, 0.25); } }
            if (p.Kind == CircuitsKind.Voltmeter) { p.Prop.Visible = up < 0.5; if (up >= 0.5) p.Tag.At = p.Middle + V3.Up * ((ya + yb) / 2 + 0.1) + new V3(p.Side > 0 ? 0.4 : 0.1, 0, -0.1); }
            if (p.Kind == CircuitsKind.Lamp && p.Open) text = p.Name + (p.Taken ? "\nempty" : up > 0.5 ? " burnt out" : "");
            if (p.Kind == CircuitsKind.Lamp) { string mark = p.Open && !p.Taken ? p.Name + "\nburnt out" : p.Label; if (p.Opened != null) p.Opened.Visible = p.Open && up < 0.99; if (p.Mark.Text != mark) { p.Mark.Text = mark; Beside(p.Mark, p, 0.25); } if (p.Model == "Lamp") p.Prop["Bulb"].Visible = p.Prop["Filament"].Visible = !(p.Open && p.Taken); }
            if (p.Kind == CircuitsKind.Inner && up > 0.5) text += "\nlost volts";
            if (p.Kind == CircuitsKind.Cell && Math.Abs(p.Along.X) > 0.5 && p.Label.Length > 5) p.Tag.At += new V3(-0.18, 0, 0);
            if (p.Kind == CircuitsKind.Inner) p.Tag.At += new V3((Math.Abs(p.Along.X) > 0.5 ? 0.2 : -0.75) * up, 0, 0);
            p.Tag.Text = text;

            if (p.Kind == CircuitsKind.Switch)
            {
                p.Lever = Ease(p.Lever, p.Open ? 45 : 0, 14, k); p.Prop["Lever"].Turn = new V3(0, 0, p.Lever);
                p.Closed.Visible = !p.Open && up < 0.99; p.Opened.Visible = p.Open && up < 0.99;
            }
            if (p.Kind == CircuitsKind.Inner) { double hot = Math.Min(1, p.Watts / 60); p.Prop["Coil"].Colour = Mix("C2410C", "FF7A1A", hot); p.Prop["Coil"].Glow = Math.Round(hot, 2); }
            if (p.Kind == CircuitsKind.Motor) { p.Lever += p.Watts > 0.1 ? k * 540 * Math.Min(1, p.Watts / 400) : 0; p.Prop["Gear"].Turn = new V3(p.Lever % 360, 0, 0); }
            if (p.Kind == CircuitsKind.Lamp) Shine(p, k);
        }

        /// <summary>Make this false while the brightness of a bulb would answer a question.</summary>
        protected virtual bool Lit(CircuitsPart bulb) => true;
        void Shine(CircuitsPart p, double k)
        {
            p.Bright = Ease(p.Bright, Lit(p) ? Math.Min(1.7, Math.Pow(p.Watts / p.Rated, 0.85)) : 0, 9, k);
            double b = Math.Round(p.Bright, 2), one = Math.Min(1, b); bool head = p.Model != "Lamp"; string part = head ? "Lens" : "Filament";
            p.Prop[part].Colour = p.Open ? "1C1917" : b < 0.03 ? null : Mix(head ? "9AA5B1" : "4A4038", b < 0.3 ? "FF9A3C" : "FFF1B8", Math.Min(1, b * 2.5)); p.Prop[part].Glow = one;
            var at = p.Prop.Place(head ? new V3(0, 0.46, -0.2) : new V3(0, 0.62, 0));
            for (int i = 0; i < 2; i++) { p.Halo[i].Visible = b > 0.02; p.Halo[i].Alpha = Math.Round((i == 0 ? 0.6 : 0.2) * one, 2); p.Halo[i].Scale = V3.One * Math.Round(0.45 + 0.6 * b, 2); p.Halo[i].Colour = Mix("FF9F40", "FFE9A0", one); p.Halo[i].At = at; }
            p.Glow.Alpha = Math.Round(0.95 * one, 2); p.Glow.Visible = b > 0.02 && up < 0.99; p.Glow.Scale = V3.One * (1 + 0.35 * Math.Max(0, b - 1));
        }

        /// <summary>The moving charge, on the bench and on the diagram.</summary>
        void Stream(CircuitsPart p, double dt)
        {
            if (Math.Abs(p.Amps) < 1e-4 && p.Kind != CircuitsKind.Wire || p.Kind == CircuitsKind.Voltmeter || p.Open) return;
            double v = Math.Abs(p.Amps) < 1e-4 ? 0 : Math.Sign(p.Amps) * Math.Min(3.4, Speed(Math.Abs(p.Amps)));
            if (v == 0) return;
            double total = 0; for (int i = 1; i < p.Path.Count; i++) total += (p.Path[i].at - p.Path[i - 1].at).Length;
            p.Phase = ((p.Phase + v * dt) % Gap + Gap) % Gap; int seg = 1; double before = 0;
            for (double s = p.Phase; s < total; s += Gap)
            {
                double l; while (seg < p.Path.Count - 1 && before + (l = (p.Path[seg].at - p.Path[seg - 1].at).Length) < s) { before += l; seg++; }
                var (a, fa) = p.Path[seg - 1]; var (b, fb) = p.Path[seg]; double t = (s - before) / Math.Max(1e-9, (b - a).Length), f = fa + (fb - fa) * t; var at = V3.Lerp(a, b, t);
                double plain = up * (Slopes(p) && f > 0 && f < 1 ? 1 : 0);
                at = new V3(at.X, at.Y + (p.From.Y + 0.28 - at.Y) * plain, at.Z) + Raise(shown[p.A] + (shown[p.B] - shown[p.A]) * f);
                Scene.Dots.Add(new Dot { At = at, Size = 0.052, Alpha = 1, Colour = "FACC15", Bright = true });
            }
            if (up > 0.6) return;
            V3 from = OnBoard(Net.Nodes[p.A], 0.03) + V3.Up * (-5.2 * up), to = OnBoard(Net.Nodes[p.B], 0.03) + V3.Up * (-5.2 * up); double long_ = (to - from).Length;
            if (p.Kind == CircuitsKind.Loose) return;
            p.BoardPhase = ((p.BoardPhase + v * dt) % Gap + Gap) % Gap;
            for (double s = p.BoardPhase; s < long_; s += Gap) Scene.Dots.Add(new Dot { At = V3.Lerp(from, to, s / long_), Size = 0.05, Alpha = 1, Colour = "F59E0B", Bright = true });
        }
    }
}
