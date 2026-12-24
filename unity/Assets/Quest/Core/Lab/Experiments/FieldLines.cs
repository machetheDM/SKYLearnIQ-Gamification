using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.ElectrostaticsField;

namespace Quest.Lab
{
    /// <summary>
    /// Electric field lines that the learner draws with a small positive test charge, in space and on paper, for every
    /// configuration that Grade 12 asks. All charges lie in the upright plane z = 0, and so does the test charge. 1 unit is 10 cm.
    /// </summary>
    public class FieldLines : Experiment
    {
        const double High = 3.35, Apart = 3.6, Point = 0.36, Dome = 1.0, Test = 0.1;     // units, units between the middles, radii, nC
        const double Wide = 4.95, Tall = 2.62;                                           // half the size of the part of the paper that lines may use
        const int OnePlus = 0, OneMinus = 1, Unlike = 2, BothPlus = 3, BothMinus = 4, Sphere = 5;
        const int Space = 0, Paper = 1, Check = 2;
        const string Line = "0F766E", Ink = "1E293B", Mine = "DB2777";
        static readonly string[] Names = { "one positive charge", "one negative charge", "a positive and a negative charge", "two positive charges", "two negative charges", "a charged sphere" };

        double q;                                       // nC, the size of every charge
        int right, crossed; readonly int[] order = { 0, 1, 2, 3 };      // which mistake is on drawing A, B, C and D

        Prop page, dome, probe; ElectrostaticsBall left, second; ElectrostaticsArrow force;
        Shape front, around, mine, corner, plusOnDome; readonly Shape[] discs = new Shape[2], marks = new Shape[2]; Sign caption, onDome;
        LabChoice what, view, sheet; LabSlider across, up; LabButton draw, all;
        readonly List<List<V3>> lines = new List<List<V3>>(); double grow = 1; bool whole; string shown = "", inked = "";

        public override string Id => "field-lines";
        public override string Title => "Draw electric field lines";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Use a small positive test charge to find the direction and the strength of an electric field, and learn the rules for drawing field lines.";
        public override string[] Method => new[]
        {
            "Choose the charges. Move the small positive test charge around them. The green arrow is the force on it.",
            "Press Draw the line through here. Move the test charge and draw more lines.",
            "Show the whole pattern. Turn the scene to see it in space, and then look at it on paper.",
            "Do this for every set of charges. For the charged sphere, move the test charge inside too.",
            "Choose Check drawings and look for mistakes in the drawings of four learners."
        };
        public override string[] Safety => new[] { "A real sphere at a high voltage can give a shock. Discharge it with an earthed rod before you touch it." };
        public override string Model => "Point charges are drawn as balls, so that you can see them. A real field fills all the space: only some lines are drawn. The test charge is too small to change the field. The front of the hollow sphere is cut away only to let you look inside: a real one is closed.";
        public override string[] DataSheet => new[] { "E = F/q", "E = kQ/r²", "k = 9,0 × 10⁹ N·m²·C⁻²", $"Every charge has a magnitude of {Num(q)} nC (1 nC = 10⁻⁹ C)", $"Test charge: +{Num(Test)} nC", "Radius of the sphere: 10 cm" };

        protected override void Build()
        {
            q = Random.Next(4, 9);
            for (int i = 3; i > 0; i--) { int k = Random.Next(i + 1); (order[i], order[k]) = (order[k], order[i]); }
            right = Array.IndexOf(order, 0); crossed = Array.IndexOf(order, 2);
            page = Scene.Add("AtpMotionPage", 0, 0, 0.45); dome = Scene.Add("AtpMotionDome");
            left = new ElectrostaticsBall(Scene, ""); second = new ElectrostaticsBall(Scene, ""); probe = Scene.Add("ElectrostaticsProbe"); probe.Tap = "draw";
            force = new ElectrostaticsArrow(Scene, "F", "047857");
            front = Scene.Shape(Line, 1, true); around = Scene.Shape("0D9488", 0.45, true); mine = Scene.Shape(Mine, 1, true); corner = Scene.Shape("EA580C", 1, true);
            for (int i = 0; i < 2; i++) { discs[i] = Scene.Shape(Ink, 1, true); marks[i] = Scene.Shape("FFFFFF", 1, true); }
            var signs = new List<(V3, V3)>(); for (int i = 0; i < 16; i++) { double a = Math.PI * (i + 0.5) / 8; var c = new V3(Math.Cos(a), Math.Sin(a), 0) * 0.965 + new V3(0, High, -0.14); signs.Add((c - new V3(0.05, 0, 0), c + new V3(0.05, 0, 0))); signs.Add((c - new V3(0, 0.05, 0), c + new V3(0, 0.05, 0))); }
            plusOnDome = Scene.Shape("FFFFFF", 1, true).Lines(signs, 0.012);
            caption = Scene.Label("", 0, High - 2.95, 0.3, 0.32, "334155"); caption.Floats = false;
            onDome = Scene.Label("+" + Num(q) + " nC", -1.5, High - 0.95, 0, 0.34, "B91C1C");

            what = Choice("what", "Charges", new[] { "One +", "One −", "+ and −", "+ and +", "− and −", "Charged sphere" }, Clear); what.Visible = () => view.Index != Check;
            view = Choice("view", "Look at", new[] { "In space", "On paper", "Check drawings" }, () => { shown = ""; Aim0(); Message = view.Index == Space ? "Drag the scene to look at the field from another side." : view.Index == Paper ? "This is how you draw the field in an examination. The lines are the same as those in space." : "Four learners drew field patterns. Which drawing has no mistake?"; });
            sheet = Choice("sheet", "Drawing", new[] { "A", "B", "C", "D" }); sheet.Visible = () => view.Index == Check;
            across = Slider("across", "Test charge: left or right", -48, 48, 2, 16, "cm", Moved); up = Slider("up", "Test charge: down or up", -24, 24, 2, 12, "cm", Moved);
            across.Format = up.Format = x => Signed(x) + " cm"; across.Visible = up.Visible = () => view.Index != Check;
            draw = Button("draw", "Draw the line through here", Draw, true); draw.Visible = () => view.Index != Check; draw.Enabled = () => Strength > 0 && lines.Count < 14;
            all = Button("all", "Show the whole pattern", () => { whole = !whole; shown = ""; Message = !whole ? "Only your own lines are left." : "Compare the pattern with your own lines. Where are the lines close together, and how strong is the field there?"; }); all.Text = () => whole ? "Show only my lines" : "Show the whole pattern"; all.Visible = () => view.Index != Check; all.Enabled = () => whole || lines.Count >= 2;
            Read("Field strength here", () => view.Index == Check ? "–" : Num(Strength, 0) + " N·C⁻¹"); Read("Force on the test charge", () => view.Index == Check ? "–" : Num(Strength * Test / 1000, 2) + " µN");
            Aim0(); Message = "The test charge is small and positive. Move it around the ball and watch the green arrow. Then draw a line.";
            Ask();
        }

        void Aim0() { if (view == null || view.Index == Space) Scene.Look(0, 3.1, 0, 17.2, 10, 9); else Scene.Look(0, 3.3, 0, 17.2, 0, 2); }

        int What => what.Index;
        bool Pair => What >= Unlike && What <= BothMinus;
        static (V3 at, double q)[] Charges(int which)
        {
            V3 a = new V3(-Apart / 2, High, 0), b = new V3(Apart / 2, High, 0), m = new V3(0, High, 0);
            return which == OneMinus ? new[] { (m, -1.0) } : which == Unlike ? new[] { (a, 1.0), (b, -1.0) } : which == BothPlus ? new[] { (a, 1.0), (b, 1.0) } : which == BothMinus ? new[] { (a, -1.0), (b, -1.0) } : new[] { (m, 1.0) };
        }
        static double Radius(int which) => which == Sphere ? Dome : Point;

        /// <summary>Where the test charge is. It can't go into a small ball, but it can go into the hollow sphere.</summary>
        V3 Place
        {
            get
            {
                var p = new V3(across.Value / 10, High + up.Value / 10, 0);
                if (What != Sphere) foreach (var (at, _) in Charges(What)) { var d = p - at; if (d.Length < Point + 0.12) p = at + (d.Length < 1e-6 ? V3.Up : d.Unit) * (Point + 0.12); }
                else if (Math.Abs((p - new V3(0, High, 0)).Length - Dome) < 0.09) p = new V3(0, High, 0) + (p - new V3(0, High, 0)).Unit * (Dome + 0.1);      // not in the metal
                return p;
            }
        }
        bool Inside => What == Sphere && (Place - new V3(0, High, 0)).Length < Dome;
        /// <summary>The field at the test charge, in N·C⁻¹. Inside a hollow conductor there is none.</summary>
        V3 Field => Inside ? V3.Zero : At(Place, Charges(What)) * (K * q * 1e-9 / 0.01);
        double Strength { get { double e = Field.Length; return e < 1 ? 0 : e; } }

        void Clear() { lines.Clear(); whole = false; grow = 1; shown = ""; Message = What == Sphere ? "The sphere is hollow, and its charge is on the outside. Move the test charge around it, and then into it." : "Now there is " + Names[What] + ". Move the test charge and watch the arrow."; }

        void Moved()
        {
            Message = Inside ? "The test charge is inside the hollow sphere. Look at the arrow and at the field strength."
                : Strength == 0 ? "Here the forces of the two charges are equal and opposite." : "The arrow shows the force on the test charge at this point. Press Draw to see the field line here.";
        }

        void Draw()
        {
            lines.Add(Trace(Place, What)); grow = 0; whole = false; shown = "";
            Message = lines.Count == 1 ? "Your line follows the force from point to point. Compare the arrow on the line with the green arrow."
                : lines.Count == 2 ? "Look at the orange corner where the line touches the ball. What is the angle between the line and the surface?"
                : lines.Count == 3 ? "Put the test charge close to one of your lines and draw again. Do two lines ever cross?" : "Read the field strength where your lines are close together, and where they are far apart.";
        }

        /// <summary>Follows the field from a point, forwards and backwards, to a charge or to the edge of the paper.</summary>
        static List<V3> Trace(V3 start, int which)
        {
            var charges = Charges(which); double r = Radius(which); const double step = 0.03; var both = new[] { new List<V3>(), new List<V3>() };
            for (int k = 0; k < 2; k++)
            {
                double sign = k == 0 ? -1 : 1; var p = start;
                for (int i = 1; i < 1200; i++)
                {
                    var half = p + At(p, charges).Unit * (sign * step / 2); var next = p + At(half, charges).Unit * (sign * step);
                    bool hit = charges.Any(c => (next - c.at).Length < r), stuck = At(next, charges).Length < 0.015;
                    if (hit) { var c = charges.OrderBy(x => (next - x.at).Length).First(); both[k].Add(c.at + (next - c.at).Unit * r); break; }
                    if (stuck || Math.Abs(next.X) > Wide || Math.Abs(next.Y - High) > Tall) break;
                    p = next; if (i % 4 == 0) both[k].Add(p);
                }
            }
            both[0].Reverse(); both[0].Add(start); both[0].AddRange(both[1]); return both[0];
        }

        /// <summary>The pattern as a learner draws it on paper: twelve lines at each charge, evenly spaced at its surface.</summary>
        static void Pattern(Shape ink, int which)
        {
            var charges = Charges(which); double r = Radius(which); var parts = new List<Shape>(); var drawn = new List<List<V3>>();
            foreach (var (at, _) in charges)
                for (int i = 0; i < 12; i++)
                {
                    var o = new V3(Math.Cos(i * Math.PI / 6), Math.Sin(i * Math.PI / 6), 0); var start = at + o * r;
                    if (drawn.Any(l => (l[l.Count - 1] - start).Length < 0.1)) continue;      // a line from the other charge ends here
                    drawn.Add(Trace(at + o * (r + 0.02), which));
                }
            foreach (var l in drawn) { parts.Add(new Shape().Tube(l, 0.026, 5)); parts.Add(Tip(l, 0.5, 0.085)); }
            Merge(ink, parts);
        }

        static double Long(List<V3> p) { double s = 0; for (int i = 1; i < p.Count; i++) s += (p[i] - p[i - 1]).Length; return s; }
        static List<V3> Part(List<V3> p, double part)
        {
            if (part >= 1) return p; double left = Long(p) * Math.Max(0.02, part); var o = new List<V3> { p[0] };
            for (int i = 1; i < p.Count; i++) { double d = (p[i] - p[i - 1]).Length; if (d > left) { o.Add(V3.Lerp(p[i - 1], p[i], left / d)); break; } o.Add(p[i]); left -= d; }
            return o;
        }
        static Shape Tip(List<V3> p, double part, double size)
        { double goal = Long(p) * part, s = 0; int k = 1; for (; k < p.Count - 1; k++) { s += (p[k] - p[k - 1]).Length; if (s >= goal) break; } var d = (p[k] - p[k - 1]).Unit; return new Shape().Arrow(p[k] - d * size * 1.6, p[k] + d * size * 1.6, size / 2.7); }

        protected override void Tick(double dt)
        {
            int at = What; bool check = view.Index == Check, paper = view.Index != Space;
            grow = Math.Min(1, grow + dt / 1.1);
            page.Visible = paper; caption.Visible = paper;
            var charges = Charges(at); bool dome0 = !paper && at == Sphere, balls = !paper && at != Sphere;
            dome.Visible = plusOnDome.Visible = onDome.Visible = dome0;
            left.Put(charges[0].at, -0.62, -0.85); second.Put(charges[charges.Length - 1].at, -0.62, 0.85);
            Show(left, balls); Show(second, balls && Pair);
            foreach (var (b, c) in new[] { (left, charges[0]), (second, charges[charges.Length - 1]) }) { b.Charge(c.q > 0 ? 6 : -6); b.Name.Text = (c.q > 0 ? "+" : "−") + Num(q) + " nC"; b.Name.Size = 0.34; }

            probe.Visible = !check; probe.At = Place; var e = Field; double size = Strength;
            double typical = K * q * 1e-9 / 0.04;                   // the field 20 cm from one charge
            force.Show(Place, e.Unit * Math.Min(1.7, 0.35 + 0.55 * Math.Sqrt(size / typical)), !check && size > 0);

            string key = check ? "check" + sheet.Index : $"{at}|{view.Index}|{whole}|{lines.Count}|{(grow < 1 ? grow : 1):0.000}";
            if (key == shown) return; shown = key;
            Pen(paper, check, at);
            if (check) { Sheet(order[sheet.Index]); return; }
            front.Visible = whole; around.Visible = whole && !paper;
            string pattern = at + (paper ? "p" : "s");
            if (whole && inked != pattern) { inked = pattern; if (paper) Pattern(front, at); else Lines(front, around, charges, new V3(1, 0, 0), Radius(at), 5, at < Unlike || at == Sphere ? 3.1 : 4.6, 0.12); }
            front.Colour = paper ? Ink : Line;
            mine.Visible = lines.Count > 0; corner.Visible = lines.Count > 0;
            if (lines.Count > 0)
            {
                var parts = new List<Shape>(); var corners = new List<Shape>();
                for (int i = 0; i < lines.Count; i++)
                {
                    double part = i == lines.Count - 1 ? grow : 1; parts.Add(new Shape().Tube(Part(lines[i], part), 0.034, 6)); if (part > 0.55 && Long(lines[i]) > 0.4) parts.Add(Tip(lines[i], 0.5, 0.11));
                    if (part < 1) continue;
                    foreach (var (end, next) in new[] { (lines[i][0], lines[i][1]), (lines[i][lines[i].Count - 1], lines[i][lines[i].Count - 2]) })
                    {
                        var c = charges.OrderBy(x => (end - x.at).Length).First(); if ((end - c.at).Length > Radius(at) + 0.02) continue;
                        var o = (end - c.at).Unit; var s = new V3(-o.Y, o.X, 0); const double k = 0.26; var f = new V3(0, 0, -0.12);
                        corners.Add(new Shape().Tube(new[] { end + s * k + f, end + s * k + o * k + f, end + o * k + f }, 0.026, 5));
                    }
                }
                Merge(mine, parts); corner.Visible = corners.Count > 0; if (corners.Count > 0) Merge(corner, corners);
            }
        }

        static void Show(ElectrostaticsBall b, bool on) { b.Ball.Visible = b.Stand.Visible = b.Name.Visible = on; }

        /// <summary>The charges as a book draws them: circles with a sign.</summary>
        void Pen(bool paper, bool check, int which)
        {
            if (check) which = new[] { BothPlus, BothMinus, Unlike, Sphere }[order[sheet.Index]];
            var charges = Charges(which); double r = Radius(which);
            for (int i = 0; i < 2; i++)
            {
                discs[i].Visible = marks[i].Visible = paper && i < charges.Length; if (!discs[i].Visible) continue;
                var (at, c) = charges[i]; bool big = which == Sphere; var m = at + new V3(0, 0, 0.2);
                discs[i].Colour = big ? Ink : c > 0 ? "DC2626" : "2563EB"; marks[i].Colour = big ? "DC2626" : "FFFFFF";
                var ring = Enumerable.Range(0, 41).Select(k => m + new V3(Math.Cos(k * Math.PI / 20), Math.Sin(k * Math.PI / 20), 0) * r).ToArray();
                if (big) discs[i].Lines(Enumerable.Range(0, 40).Select(k => (ring[k], ring[k + 1])), 0.04);
                else discs[i].Set(new[] { m }.Concat(ring), Enumerable.Range(0, 40).SelectMany(k => new[] { 0, k + 2, k + 1 }));
                var strokes = new List<(V3, V3)>();
                foreach (var s in big ? Enumerable.Range(0, 12).Select(k => m + new V3(Math.Cos((k + 0.5) * Math.PI / 6), Math.Sin((k + 0.5) * Math.PI / 6), 0) * (r - 0.13)) : new[] { m })
                { double k = big ? 0.07 : 0.17; var z = new V3(0, 0, -0.02); strokes.Add((s - new V3(k, 0, 0) + z, s + new V3(k, 0, 0) + z)); if (c > 0) strokes.Add((s - new V3(0, k, 0) + z, s + new V3(0, k, 0) + z)); }
                marks[i].Lines(strokes, big ? 0.018 : 0.035);
            }
            caption.Text = !paper ? "" : check ? "Drawing " + sheet.Picked + ": " + (which == Sphere ? "a positively charged hollow sphere" : Names[which]) : char.ToUpper(Names[which][0]) + Names[which].Substring(1);
        }

        /// <summary>One learner's drawing: 0 has no mistake, 1 has arrows the wrong way, 2 has lines that cross, 3 has lines inside a hollow sphere.</summary>
        void Sheet(int which)
        {
            front.Visible = true; front.Colour = Ink; around.Visible = mine.Visible = corner.Visible = false; inked = "";
            if (which < 2) Pattern(front, BothPlus);          // in drawing 1 the charges are negative, so these arrows are wrong
            else if (which == 3)
            {
                var m = new V3(0, High, 0); var parts = new List<Shape>();
                for (int i = 0; i < 12; i++) { var d = new V3(Math.Cos(i * Math.PI / 6), Math.Sin(i * Math.PI / 6), 0); var p = new List<V3> { m + d * 0.12, m + d * 1.5, m + d * Tall }; parts.Add(new Shape().Tube(p, 0.026, 5)); parts.Add(new Shape().Arrow(m + d * 1.9, m + d * 2.17, 0.03)); }
                Merge(front, parts);
            }
            else
            {
                V3 a = Charges(Unlike)[0].at, b = Charges(Unlike)[1].at; var parts = new List<Shape>();
                void Add(double from, double to, double bow)
                {
                    // A smooth curve that leaves the first circle at one angle and reaches the second at another.
                    V3 p0 = a + new V3(Math.Cos(from), Math.Sin(from), 0) * Point, p3 = b + new V3(-Math.Cos(to), Math.Sin(to), 0) * Point, p1 = a + new V3(Math.Cos(from), Math.Sin(from), 0) * bow, p2 = b + new V3(-Math.Cos(to), Math.Sin(to), 0) * bow; var path = new List<V3>();
                    for (int i = 0; i <= 24; i++) { double t = i / 24.0, u = 1 - t; path.Add(p0 * (u * u * u) + p1 * (3 * u * u * t) + p2 * (3 * u * t * t) + p3 * (t * t * t)); }
                    parts.Add(new Shape().Tube(path, 0.026, 5)); parts.Add(Tip(path, 0.3, 0.085));
                }
                const double d = Math.PI / 180;
                foreach (int s in new[] { -1, 1 }) { Add(80 * s * d, 80 * s * d, 2.4); Add(52 * s * d, 52 * s * d, 1.9); Add(26 * s * d, -26 * s * d, 1.9); }
                Merge(front, parts);
            }
        }

        Action See(int look, int charges, string say, double x = 16, double y = 12) => () => { view.Index = look; if (look == Check) sheet.Index = charges; else if (what.Index != charges) { what.Index = charges; Clear(); } across.Value = x; up.Value = y; shown = ""; Aim0(); Message = say; };

        void Ask()
        {
            string letter = "ABCD"[crossed].ToString();
            Questions.Add(new Question
            {
                Concept = "Direction of an electric field", Marks = 2, Ask = "How do we decide the direction of the electric field at a point?",
                Options = new[] { "It is the direction in which a positive test charge would move if we placed it at that point", "It is the direction in which a negative test charge would move if we placed it at that point", "It is always the direction away from the charge that makes the field", "It is the direction in which the charge that makes the field would move" },
                Why = "An electric field is a region of space in which an electric charge experiences a force. Its direction at a point is the direction that a positive test charge would move if placed at that point.",
                Slips =
                {
                    new Slip { Option = 1, Code = "negative-test-charge", Help = "Look at the sign on the small test charge in the scene." }, new Slip { Option = 2, Code = "always-away", Help = "Try the test charge near one negative charge." },
                    new Slip { Option = 3, Code = "source-moves", Help = "The field at a point tells us about a charge that we place at that point." }
                },
                Show = See(Space, OneMinus, "Move the small positive test charge around this negative charge. Which way does the arrow point?", -16, 14)
            });
            Questions.Add(new Question
            {
                Concept = "Rules for field lines", Marks = 3, Ask = "Choose EVERY rule that is true for drawing electric field lines.",
                Options = new[] { "The lines touch the surface of a charge at right angles", "The lines never cross", "The lines are closer together where the field is stronger", "The arrows point from the negative charge to the positive charge", "There is no field in the open spaces between the lines" },
                Rights = new[] { 0, 1, 2 },
                Why = "The arrows point away from positive charges and towards negative charges. The field also fills the space between the lines: we can't draw every line.",
                Slips = { new Slip { Option = 3, Code = "wrong-direction", Help = "A field line has the direction of the force on a positive test charge." }, new Slip { Option = 4, Code = "empty-between-lines", Help = "Put the test charge between two of your lines and read the field strength." } },
                Show = See(Space, Unlike, "Draw a few lines here. Check each rule with your own lines.")
            });
            Questions.Add(new Question
            {
                Concept = "Find the correct drawing", Marks = 2, KeepOrder = true, Ask = "Four learners drew field patterns. Which drawing is correct? Look at each one in the scene.",
                Options = new[] { "Drawing A", "Drawing B", "Drawing C", "Drawing D" }, Right = right,
                Why = "In the correct drawing the lines leave both positive charges, bend away from each other and never cross.",
                Slips = Enumerable.Range(0, 4).Where(i => i != right).Select(i => new Slip { Option = i, Code = new[] { "", "arrows-reversed", "lines-crossed", "lines-inside" }[order[i]], Help = new[] { "", "Look at the signs of the charges and at the arrows. Which way would a positive test charge move?", "Follow each line from its start to its end. Does it meet another line?", "This sphere is a hollow conductor. Where can field lines start on it?" }[order[i]] }).ToList(),
                Show = See(Check, 0, "Choose drawing A, B, C and D on the Watch tab. Check the arrows, the shapes and the places where the lines start.")
            });
            Questions.Add(new Question
            {
                Concept = "Why lines never cross", Marks = 2, Ask = $"In drawing {letter} two field lines cross. Why is this impossible?",
                Options = new[] { "At the crossing the field would have two directions, but a test charge there experiences one net force in one direction", "The lines would push each other away", "The field would be zero at the crossing", "Field lines are always straight, and these lines are curved" },
                Why = "The net field at a point has only one direction. So only one field line can go through a point.",
                Slips =
                {
                    new Slip { Option = 1, Code = "lines-are-real", Help = "Field lines are only a drawing. They can't exert forces." }, new Slip { Option = 2, Code = "zero-at-crossing", Help = "What would the arrow of the test charge do at the crossing?" },
                    new Slip { Option = 3, Code = "always-straight", Help = "Look at the lines of a positive and a negative charge." }
                },
                Show = See(Check, crossed, "Find a place where two lines cross. In which direction would the force on a test charge be there?")
            });
            Questions.Add(new Question
            {
                Concept = "Field of a hollow charged sphere", Marks = 2, Ask = "A hollow metal sphere has a positive charge. What is its electric field like?",
                Options = new[] { "Zero inside the sphere; outside it is the same as if all the charge were at the centre", "Strongest at the centre of the sphere, and weaker outside", "The same strength everywhere inside, and equal to the field at the surface", "Zero inside the sphere, and the same strength everywhere outside" },
                Why = "The charge is on the outer surface of the conductor. No field lines are drawn inside it. The lines outside point straight away from the centre, and the field gets weaker with distance.",
                Slips =
                {
                    new Slip { Option = 1, Code = "strongest-at-centre", Help = "Move the test charge to the middle of the sphere and read the field strength." }, new Slip { Option = 2, Code = "field-inside", Help = "Move the test charge from the outside to the inside. What happens to the arrow?" },
                    new Slip { Option = 3, Code = "constant-outside", Help = "Move the test charge further away from the sphere and read the field strength again." }
                },
                Show = See(Space, Sphere, "Move the test charge towards the sphere, and then into it.", 30, 0)
            });
        }
    }
}
