using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;

namespace Quest.Lab
{
    /// <summary>
    /// An old mine from the side, with the ground on the x-axis. A track rises from A through B on the ground to C, and B is the midpoint. A drill at E makes
    /// a hole down to A, and then turns to make a hole parallel to the track. The learner pulls the skip up and turns the drill.
    /// </summary>
    public class MineDrill : MathsProblem
    {
        const string Track = "1D4ED8", Hole = "B45309", Second = "7C3AED", Tunnel = "047857", Mark = "DC2626", Dark = "3B3530";
        static readonly Fraction[] Slopes = { new Fraction(1, 2), new Fraction(3, 5), new Fraction(3, 4), new Fraction(4, 5), new Fraction(5, 4), new Fraction(3, 2), new Fraction(2) };
        int c, h, q, f, s, d, up, down; Fraction m;                      // C(c ; h), AE: y = kx + q, F is f above the ground, R(d ; s), and up*AR^2 = down*AC^2
        int w => (int)(2 * h / m).Top; int p => c - w; Fraction bx => new Fraction(c + p, 2); Fraction k => new Fraction(-h - q, p); Fraction ex => -q / k; double E => ex.Value;
        double Theta => Math.Atan(m.Value) * 180 / Math.PI; string Given => Fixed(Theta, 2); double Alpha => 180 + Math.Atan(k.Value) * 180 / Math.PI; double Turned => Alpha - Theta;
        int ac2 => w * w + 4 * h * h; int ar2 => (d - p) * (d - p) + (s + h) * (s + h); double Fx => E + f / k.Value; Fraction Part => new Fraction(h, 2 * (h + f));
        string Drilled => Sum((q, "")).StartsWith("-") ? $"- {-q}" : $"+ {q}"; double Deep => 0.8 * h; double Dx => E - Deep / m.Value;

        Plane plane; double midX; Outline track, hole, second, tunnel, whole, small, way, up1, up2, base1, arcB, arcE, arcTurn, arcA, circle, level, extra, shaft, passage; Spot sa, sb, sc, se, sf, sd, sr; Name given, alpha, n1, n2, turned; Prop gear, skip, rig, refuge; LabSlider pull; LabChoice drill; double at; bool front;
        Question deep, slope, left, gradient, obtuse;

        public override string Id => "exam-analytical-inclination";
        public override string Title => "The drill at the old gold mine";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "An old gold mine gets a new air hole. Use the angles of inclination of a track and a hole to find points, gradients, an angle and a ratio of areas.";
        public override string[] Problem => new[]
        {
            "An old gold mine near Barberton is now a museum. The picture shows the mine from the side. The `x`-axis is the ground, and 1 unit is 5 m.",
            $"A skip is a steel box on wheels. It runs on a straight track from `A(p ; t)`, deep under the ground, to `C({c} ; {h})`, at the top of a steel frame. The track comes out of the ground at B, on the `x`-axis. B is the midpoint of AC. The angle of inclination of AC is `{Given}°`.",
            $"A drill stands at E, on the `x`-axis. It has made a straight hole from E down to A, so that fresh air can reach the mine. The equation of AE is `y = kx {Drilled}`, and its angle of inclination is `alpha`. F is the top of the drill. F lies on AE produced, {f} units above the ground.",
            $"A straight tunnel goes from A to a refuge chamber at `R(d ; {s})`. This is a safe room for an emergency. R is to the right of A."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2023 P2, question 3", "NSC May/June 2024 P2, question 3", "NSC May/June 2025 P2, question 3", "NSC May/June 2026 P2, question 3" };
        public override string Model => "The track, the holes and the tunnel are lines without a thickness. The skip, the drill and the refuge chamber are drawn larger than they are.";
        public override string[] DataSheet => new[] { "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`m = tan theta`", "`y - y_1 = m(x - x_1)`", "`\"Area of \" tri ABC = 1/2 ab * sin C`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "AnalyticalExamMine"; double x0 = Math.Min(Math.Min(Dx, Fx), Math.Min(E, 0)) - 1.6, x1 = Math.Max(Math.Max(c, d), 0) + 1.7, y0 = -h - 1.1, y1 = 1.12 * h + 0.9, more = Math.Max(0, 1.4 * (y1 - y0) - (x1 - x0)) / 2; x0 -= more; x1 += more; midX = (x0 + x1) / 2;
            plane = new Plane(Scene, x0, x1, y0, y1, 1, 1, new V3(-midX, 0, 0)) { Board = null };
            double tan = m.Value, ux = Math.Cos(Theta * Math.PI / 180), uy = Math.Sin(Theta * Math.PI / 180);
            shaft = Band(p, -h, bx.Value, 0, 0.55); passage = Band(p, -h, d, s, 0.4);
            whole = plane.Polygon(Second, "C4B5FD", (p, -h), (c, h), (Fx, f)); small = plane.Polygon(Mark, "FCA5A5", (p, -h), (bx.Value, 0), (E, 0)); whole.Pixels = small.Pixels = 2; whole.Alpha = 0.45; small.Alpha = 0.6;
            track = plane.Line(Track, (p, -h), (c, h)); hole = plane.Line(Hole, (p, -h), (E, 0)); way = plane.Line(Hole, (E, 0), (Fx, f)); second = plane.Line(Second); tunnel = plane.Line(Tunnel, (p, -h), (d, s)); track.Pixels = hole.Pixels = second.Pixels = 4; tunnel.Pixels = 3; way.Pixels = 2; way.Dashed = true;
            up1 = plane.Line(Mark); up2 = plane.Line(Mark); base1 = plane.Line(Mark); extra = plane.Line(Hole); foreach (var o in new[] { up1, up2, base1, extra }) { o.Pixels = 3; o.Dashed = true; }
            level = plane.Line(Tunnel, (x0, s), (x1, s)); level.Dashed = true; level.Pixels = 2; double far = Math.Sqrt(ar2); circle = plane.Circle(Tunnel, p, -h, far); circle.Points = Plane.Round(p, -h, far, 4, 176); circle.Closed = false; circle.Pixels = 2; circle.Dashed = true;
            arcB = plane.Line(Track, Plane.Round(bx.Value, 0, 1, 0, Theta)); arcE = plane.Line(Hole, Plane.Round(E, 0, 0.9, 0, Alpha)); arcTurn = plane.Line(Mark); arcA = plane.Line(Mark, Plane.Round(p, -h, 0.9, Theta, Alpha)); foreach (var o in new[] { arcB, arcE, arcTurn, arcA }) o.Pixels = 3;
            sa = plane.Spot("0F172A", p, -h, "`A(p ; t)`", 250); sb = plane.Spot(Track, bx.Value, 0, "B", -40); sc = plane.Spot(Track, c, h, $"`C({c} ; {h})`", 150); se = plane.Spot(Hole, E, 0, "E", 215); sf = plane.Spot(Hole, Fx, f, "F", 180); sd = plane.Spot(Second, Dx, -Deep, "D", 200); sr = plane.Spot(Tunnel, d, s, $"`R(d ; {s})`", -60);
            given = plane.Name($"{Given}°", bx.Value + 1.02 * Math.Cos(Theta * Math.PI / 360), Math.Sin(Theta * Math.PI / 360), Theta / 2, Track); alpha = plane.Name("`alpha`", E + 0.92 * Math.Cos(Alpha * Math.PI / 360), 0.92 * Math.Sin(Alpha * Math.PI / 360), Alpha / 2, Hole); n1 = plane.Name("", 0, 0, 0, Mark); n2 = plane.Name("", 0, 0, 0, Mark); turned = plane.Name("", 0, 0, 0, Mark);

            gear = Scene.Add("AnalyticalExamHeadgear", c - midX, 0, 0); gear["Frame"].Scale = new V3(h / tan, h, 1); gear["Wheel"].Move = new V3(0, 1.12 * h, 0.7);
            skip = Scene.Add("AnalyticalExamSkip"); rig = Scene.Add("AnalyticalExamDrill", E - midX, 0, 0); rig["Mast"].Scale = new V3(1, f * Math.Sqrt(1 + 1 / (k.Value * k.Value)) + 0.15, 1); refuge = Scene.Add("AnalyticalExamRefuge", d - midX, s - 0.05, 0);
            pull = Slider("pull", "Pull the skip up the track", 0, 100, 1, 18, "%"); drill = Choice("drill", "Turn the drill", new[] { "Along EA", "Parallel to the track" });
            Ask();
            Formula = () => $"AE: `y = {(gradient.Closed ? Sum((k, "x"), (q, "")) : $"kx {Drilled}")}`" + (slope.Closed ? $"{Apart}`m_AC = {m}`" : "");
            Hide(); Message = "Drag to look around. Pull the skip up with the slider. Then turn the drill, and watch the line of the new hole.";
        }

        /// <summary>The dark space of a tunnel from one point to another.</summary>
        Outline Band(double x, double y, double u, double v, double wide)
        {
            double l = Far(x, y, u, v), nx = -(v - y) / l * wide / 2, ny = (u - x) / l * wide / 2; var o = plane.Polygon(Dark, Dark, (x + nx, y + ny), (u + nx, v + ny), (u - nx, v - ny), (x - nx, y - ny)); o.Pixels = 0; o.Alpha = 0.55; return o;
        }

        void Choose()
        {
            for (int tries = 0; tries < 200000; tries++)
            {
                h = Random.Next(3, 7); m = Slopes[Random.Next(Slopes.Length)]; if (!(2 * h / m).IsWhole) continue; c = Random.Next(2, 13); q = Random.Next(-15, 12); f = Random.Next(2, 4); s = -Random.Next(1, h); d = p + Random.Next(2, 13); if (Fits()) return;
            }
            throw new InvalidOperationException("No numbers for the mine");
        }

        /// <summary>A hole with an obtuse inclination and a simple gradient, and a chamber to the right of the track.</summary>
        bool Fits()
        {
            if (p == 0 || q == 0 || d == 0 || q == -h || Math.Abs(p) > 9) return false; var g = k; double v = g.Value; if (v >= -0.38 || v < -3.1 || g == -1 || g.Low > 4 || g * m == -1 || ex.Low > 3 || Math.Abs(E) < 0.9) return false;
            if (bx.Value - E < 3 || bx.Value - E > 11 || Math.Max(c, d) - Math.Min(Dx, Fx) > 21) return false;                      // E lies clearly to the left of B
            if (Turned < 35 || Turned > 125 || Math.Abs(Turned - 90) < 3 || Fixed(Math.Round(Alpha, 1) - Math.Round(Theta, 2), 1) != Fixed(Turned, 1)) return false;
            double along = p + (s + h) / m.Value; if (d < along + 1.8 || d > c + 4 || 2 * p - d == 0 || d == c) return false;       // R is not on the track
            int cut = (int)Gcd(ar2, ac2); up = ac2 / cut; down = ar2 / cut; return up <= 13 && down <= 13 && up != down;
        }

        void Hide()
        {
            pull.Value = 18; drill.Index = 0; plane.StepX = plane.StepY = 0; foreach (var o in new[] { whole, small, up1, up2, base1, extra, level, circle, arcTurn, arcA }) o.Visible = false; n1.Visible = n2.Visible = turned.Visible = false;
            foreach (var o in new[] { track, hole, way, tunnel, shaft, passage, arcB, arcE }) o.Visible = true; foreach (var o in new[] { sa, sb, sc, se, sf, sr }) o.Visible = o.Name.Visible = true; given.Visible = alpha.Visible = refuge.Visible = skip.Visible = true;
        }
        Action Look(string say, Action also = null) => () => { Hide(); front = true; also?.Invoke(); Message = say; };
        void Fine() { plane.StepX = plane.StepY = 1; }
        void NoTunnel() { tunnel.Visible = passage.Visible = sr.Visible = sr.Name.Visible = refuge.Visible = false; }
        void NoDrill() { hole.Visible = way.Visible = se.Visible = se.Name.Visible = sf.Visible = sf.Name.Visible = arcE.Visible = alpha.Visible = false; }
        void Tell(Name n, string text, double x, double y, double side) { n.Text = text; n.To(x, y); n.Side = side; n.Visible = true; }

        protected override void Pose(double dt)
        {
            double want = drill.Index; at += Math.Sign(want - at) * Math.Min(Math.Abs(want - at), dt / 1.6); double ease = at * at * (3 - 2 * at), now = Alpha + (Theta - Alpha) * ease, e = E - midX;
            rig["Mast"].Turn = new V3(0, 0, now - 90); second.Visible = sd.Visible = sd.Name.Visible = at > 0; double go = at >= 1 ? 1 : 0; second.Dashed = at < 1; second.To((E, 0), (E - Deep / m.Value, -Deep)); second.Pixels = go > 0 ? 4 : 2.5;
            if (arcTurn.Visible) arcTurn.Points = Plane.Round(E, 0, 1.15, 180 + Theta, 180 + Alpha);
            double t = pull.Value / 100, x = p + w * t, y = -h + 2 * h * t; skip.At = new V3(x - midX, y, -0.1); skip.Turn = new V3(0, 0, Theta); gear["Wheel"].Turn = new V3(0, 0, -t * 720);
            way.Visible = at <= 0 && sf.Name.Visible; sf.Visible = way.Visible; plane.Fill(56, 60); if (!front) { Scene.Pitch = 9; Scene.Yaw = 15; Scene.Distance *= 1.04; }      // from the side at first, so that the learner sees that the mine is cut open
        }

        void Ask()
        {
            Questions.Add(deep = new Question
            {
                Number = "1.1", Concept = "A midpoint on the x-axis", Marks = 2, Level = 2, Ask = "Calculate the value of `t`.",
                Reply = Reply.Exact(-h),
                Working = () => new[] { $"B lies on the `x`-axis, so its `y`-coordinate is 0: `(t + {h})/2 = 0`", $"`t = {-h}`" },
                Show = Look("B is the midpoint of AC. What is the `y`-coordinate of B?", () => { NoDrill(); NoTunnel(); }),
                Prove = Look("A is as far below the ground as C is above it.", () => { Fine(); NoDrill(); NoTunnel(); up1.Visible = up2.Visible = true; up1.To((c, 0), (c, h)); up2.To((p, 0), (p, -h)); Tell(n1, $"{h}", c, h / 2.0, 0); Tell(n2, $"{h}", p, -h / 2.0, 180); })
            }.Known("above", $"{h}", "A lies under the ground. Must `t` be positive or negative?").Known("halved", $"{new Fraction(-h, 2)}", "Halve the SUM of the two `y`-coordinates. The answer must be 0.").Known("doubled", $"{-2 * h}", "That is how far the track falls from C to A. The `y`-coordinate of A is measured from the ground."));

            Questions.Add(slope = new Question
            {
                Number = "1.2", Concept = "Gradient from an inclination", Marks = 2, Level = 2, Ask = "Calculate the gradient of AC. Round your answer to TWO decimal places.",
                Reply = Reply.Rounded(m.Value, 2),
                Working = () => new[] { $"`m_AC = tan {Given}°`", $"`m_AC = {Fixed(m.Value, 2)}{(m.IsWhole ? "" : $" = {m}")}`" },
                Show = Look("The blue angle is the angle of inclination of the track. How do you get a gradient from it?", () => { NoDrill(); NoTunnel(); }),
                Prove = Look($"For each step of 1 unit to the right, the track goes up by {Num(m.Value)} units.", () => { Fine(); NoDrill(); NoTunnel(); arcB.Visible = given.Visible = false; double b = bx.Value; base1.Visible = up1.Visible = true; base1.To((b, 0), (b + 1, 0)); up1.To((b + 1, 0), (b + 1, m.Value)); base1.Dashed = up1.Dashed = false; Tell(n1, "1", b + 0.5, 0, -90); Tell(n2, Num(m.Value), b + 1, m.Value / 2, 0); })
            }.Known("inverse-tangent", Fixed(1 / m.Value, 2), "That is the run divided by the rise. Use `m = tan theta`.").Known("sine", Fixed(Math.Sin(Math.Atan(m.Value)), 2), "You used the sine. The gradient is the tangent of the angle.").Known("cosine", Fixed(Math.Cos(Math.Atan(m.Value)), 2), "You used the cosine. The gradient is the tangent of the angle.")
             .Known("radians", Fixed(Math.Tan(Math.Round(Theta, 2)), 2), "Set your calculator to degrees."));

            Questions.Add(left = new Question
            {
                Number = "1.3", Concept = "An unknown coordinate from a gradient", Marks = 2, Level = 2, Ask = "Calculate the value of `p`.",
                Reply = Reply.Exact(p), Follow = OwnLeft,
                Working = () => new[] { $"`m_AC = ({h} - ({-h}))/({c} - p) = {m}`", $"`{c} - p = {w}`, so `p = {p}`" },
                Show = Look("You know the gradient, and the rise from A to C. How long is the run?", () => { NoDrill(); NoTunnel(); }),
                Prove = Look($"From A to C the track goes {w} units to the right and {2 * h} units up.", () => { Fine(); NoDrill(); NoTunnel(); arcB.Visible = given.Visible = false; base1.Visible = up1.Visible = true; base1.To((p, -h), (c, -h)); up1.To((c, -h), (c, h)); Tell(n1, $"{w}", (p + c) / 2.0, -h, -90); Tell(n2, $"{2 * h}", c, -h / 2.0, 0); })
            }.Known("found-b", $"{bx}", "That is the `x`-coordinate of B. A is twice as far from C.").Known("wrong-way", $"{c + w}", "A lies to the left of C. Check the signs in the denominator.").Known("the-run", $"{w}", "That is the run from A to C. One step is left.").Known("the-run", $"{-w}", "That is the step from C to A. One step is left.")
             .Known("sign", $"{-p}", "Check the sign when you solve for `p`.").Known("upside-down", $"{c - 2 * h * m}", "The gradient is the difference in `y` divided by the difference in `x`."));

            Questions.Add(gradient = new Question
            {
                Number = "1.4", Concept = "An unknown gradient from a point", Marks = 1, Level = 1, Ask = "Calculate the value of `k`.",
                Reply = Reply.Exact(k, rounded: 2), Follow = OwnGradient,
                Working = () => new[] { $"Substitute A: `{-h} = k({p}) {Drilled}`, so `k = {k}`" },
                Show = Look("Which point on the line AE do you know now?", () => { NoTunnel(); arcB.Visible = given.Visible = false; }),
                Prove = Look($"The line AE passes through A and cuts the `y`-axis at `{q}`.", () => { Fine(); NoTunnel(); arcB.Visible = given.Visible = false; extra.Visible = true; extra.Points = Across(plane, p, -h, 1, k.Value); Tell(n1, $"`(0 ; {q})`", 0, q, 0); n1.Visible = plane.Inside(0, q); })
            }.Known("sign", $"{-k}", "Check the signs again. Does the line go up or down from left to right?").Known("used-c", $"{new Fraction(h - q, c)}", "C does not lie on this line. Use A.").Known("upside-down", $"{1 / k}", "Divide by the `x`-coordinate of A to get `k`.").Known("lost-constant", $"{new Fraction(-h, p)}", $"Substitute A into the whole equation. Don't leave out `{q}`.")
             .Known("sign-of-constant", $"{new Fraction(-h + q, p)}", $"Look at the sign of {Math.Abs(q)} when you take it to the other side."));

            double sharp = 180 - Alpha;
            Questions.Add(obtuse = new Question
            {
                Number = "1.5", Concept = "An obtuse inclination", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate the size of `alpha`. Round your answer to ONE decimal place.",
                Reply = Reply.Rounded(Alpha, 1), Follow = OwnObtuse,
                Working = () => new[] { $"`tan alpha = {k}`, so the reference angle is {Fixed(sharp, 1)}°.", $"`alpha = 180° - {Fixed(sharp, 1)}° = {Fixed(Alpha, 1)}°`" },
                Show = Look("`alpha` starts at the positive `x`-axis and turns to the left until it reaches the line EF.", () => { NoTunnel(); arcB.Visible = given.Visible = false; }),
                Prove = Look("The line falls from left to right, so its angle of inclination is obtuse.", () => { NoTunnel(); arcB.Visible = given.Visible = false; alpha.Text = $"{Fixed(Alpha, 1)}°"; })
            }.Known("calculator-angle", Fixed(-sharp, 1), "Your calculator gives a negative angle. An angle of inclination is between 0° and 180°.").Known("reference-angle", Fixed(sharp, 1), "That is the acute angle between the line and the `x`-axis. Where does `alpha` start?")
             .Known("added-90", Fixed(90 + sharp, 1), "The reference angle is measured from the `x`-axis, not from a vertical line.").Known("added-180", Fixed(180 + sharp, 1), "`alpha` is less than 180°. Must you add or subtract the reference angle?"));

            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Angle between two lines at an x-intercept", Marks = 3, Level = 3, Unit = "°", Ask = "The drill must now turn, and make a second hole from E down to D, with ED `||` AC. Calculate the size of `D hat(E) A`, the angle between the two holes. Round your answer to ONE decimal place.",
                Reply = Reply.Rounded(Turned, 1), Follow = OwnTurn, Uses = new[] { "drill" },
                Working = () => new[] { $"`A hat(B) E = {Given}°` (vert opp ∠s =)", $"`B hat(E) A = 180° - {Fixed(Alpha, 1)}° = {Fixed(sharp, 1)}°` (∠s on a str line)", $"`E hat(A) B = 180° - {Given}° - {Fixed(sharp, 1)}° = {Fixed(Turned, 1)}°` (sum of ∠s in Δ)", $"`D hat(E) A = E hat(A) B = {Fixed(Turned, 1)}°` (alt ∠s; ED ∥ AC)", $"Or: ED has the inclination {Given}°, and `{Fixed(Alpha, 1)}° - {Given}° = {Fixed(Turned, 1)}°`." },
                Show = Look("Look for equal angles between the parallel lines ED and AC.", () => { NoTunnel(); drill.Index = 1; }),
                Prove = Look("The angles at E and at A are alternate angles. The drill turns through the same angle.", () => { NoTunnel(); drill.Index = 1; arcE.Visible = alpha.Visible = false; arcTurn.Visible = arcA.Visible = true; string text = $"{Fixed(Turned, 1)}°"; double mid = (Theta + Alpha) * Math.PI / 360; Tell(turned, text, E - 1.2 * Math.Cos(mid), -1.2 * Math.Sin(mid), 180 + mid * 180 / Math.PI); Tell(n1, text, p + 0.95 * Math.Cos(mid), -h + 0.95 * Math.Sin(mid), mid * 180 / Math.PI); })
            }.Known("other-angle", Fixed(180 - Turned, 1), "That is the angle on the other side of ED. Look at the two holes under the ground.").Known("added", Fixed(Alpha + Theta, 1), "Both angles start at the positive `x`-axis. Must you add or subtract them?").Known("only-alpha", Fixed(Alpha, 1), "That is `alpha`. The angle between the two holes is smaller.")
             .Known("reference-angle", Fixed(sharp, 1), "That is `B hat(E) A`, the angle between the ground and the hole EA.").Known("only-theta", Given, "That is the inclination of ED. You need the angle between ED and EA."));

            string multiple(int n) => n == 1 ? "" : $"{n}"; double off = Math.Sqrt((double)ac2 * up / down - (s + h) * (s + h)); int run = d - p;
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "An unknown coordinate from squared lengths", Marks = 4, Level = 3, Ask = $"It is given that `{multiple(up)}AR^2 = {multiple(down)}AC^2`. Calculate the value of `d`.",
                Reply = Reply.Exact(d, rounded: 2), Follow = OwnChamber,
                Working = () => new[] { $"`AC^2 = ({c} - {Sub(p)})^2 + ({h} - ({-h}))^2 = {ac2}`", $"`AR^2 = ({Shift("d", p)})^2 + ({s} - ({-h}))^2 = ({Shift("d", p)})^2 + {(s + h) * (s + h)}`", $"`{(up == 1 ? "" : up.ToString())}[({Shift("d", p)})^2 + {(s + h) * (s + h)}] = {(down == 1 ? "" : down + " * ")}{ac2}`", $"`({Shift("d", p)})^2 = {run * run}`, so `d = {d}` or `d = {2 * p - d}`", $"R is to the right of A, so `d = {d}`." },
                Show = Look("Write AC² as a number first. Then write AR² with `d` in it.", () => { NoDrill(); arcB.Visible = given.Visible = false; }),
                Prove = Look($"All the points of the green circle are as far from A as R is. Two of them are at `y = {s}`, and R is the one on the right.", () => { Fine(); NoDrill(); arcB.Visible = given.Visible = false; circle.Visible = level.Visible = true; })
            }.Known("other-root", $"{2 * p - d}", "That point is as far from A, but it lies to the left of A.").Known("only-the-step", $"{run}", "That is the run from A to R. One step is left.").Known("only-the-step", $"{-run}", "That is not yet `d`. Look at the bracket with `d` again.")
             .Known("sign-in-bracket", $"{run - p}", "Look at the sign in the bracket again when you take the number to the other side.").Known("ratio-upside-down", Fixed(p + off, 2), $"Look at the two sides again. Which square do you multiply by {up}, and which by {down}?"));

            var part = Part;
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "Ratio of areas with a shared angle", Marks = 4, Level = 4, Ask = "Calculate the value of `(\"Area of \" tri ABE)/(\"Area of \" tri ACF)`. Give a fraction in its simplest form.",
                Reply = Reply.Exact(part, simplest: true), Follow = OwnRatio,
                Working = () => new[] { "`(\"Area of \" tri ABE)/(\"Area of \" tri ACF) = (1/2 AB * AE * sin hat(A))/(1/2 AC * AF * sin hat(A)) = AB/AC * AE/AF`", "`AB/AC = 1/2` (B is the midpoint of AC)", $"`AE/AF = {h}/({h} + {f}) = {new Fraction(h, h + f)}` (compare the heights above A, or use the distance formula)", $"`1/2 * {new Fraction(h, h + f)} = {part}`" },
                Show = Look("The two triangles share the angle at A. Which sides stand next to this angle in each triangle?", () => { NoTunnel(); whole.Visible = small.Visible = true; arcB.Visible = arcE.Visible = given.Visible = alpha.Visible = false; }),
                Prove = Look($"AB is half of AC. AE has the height {h}, and AF has the height {h + f}.", () => { Fine(); NoTunnel(); whole.Visible = small.Visible = true; arcB.Visible = arcE.Visible = given.Visible = alpha.Visible = false; up1.Visible = up2.Visible = true; up1.To((E, -h), (E, 0)); up2.To((Fx, 0), (Fx, f)); base1.Visible = true; base1.To((Math.Min(E, Fx), -h), (p, -h)); Tell(n1, $"{h}", E, -h / 2.0, 180); Tell(n2, $"{f}", Fx, f / 2.0, 180); })
            }.Known("upside-down", $"{1 / part}", "The area of the small triangle must be on top.").Known("forgot-the-midpoint", $"{new Fraction(h, h + f)}", "That is `AE/AF`. The sides AB and AC are not equal either.").Known("only-the-midpoint", "1/2", "That is `AB/AC`. The sides AE and AF are not equal either.")
             .Known("part-to-part", $"{new Fraction(h, 2 * f)}", "Compare AE with the whole of AF, not with EF.").Known("squared", $"{new Fraction(h * h, (h + f) * (h + f))}", "You square a ratio only for similar triangles. Are BE and CF parallel?").Known("squared", "1/4", "You square a ratio only for similar triangles. Are BE and CF parallel?"));
        }

        static bool Ok(double v) => !double.IsNaN(v) && Math.Abs(v) < 1000;
        /// <summary>The learner's own answers, or the right ones.</summary>
        double T => deep.Missed ? deep.TypedValue : -h; double M => slope.Missed ? slope.TypedValue : m.Value; double P => left.Missed ? left.TypedValue : p; double K => gradient.Missed ? gradient.TypedValue : k.Value; double A => obtuse.Missed ? obtuse.TypedValue : Alpha;
        Reply OwnLeft() { if (!deep.Missed && !slope.Missed) return null; double v = c - (h - T) / M; return Ok(v) ? Reply.Rounded(v, 2) : null; }
        Reply OwnGradient() { if (!deep.Missed && !left.Missed) return null; double v = (T - q) / P; return Ok(v) ? Reply.Rounded(v, 2) : null; }
        Reply OwnObtuse() { if (!gradient.Missed || !Ok(K) || K == 0) return null; double v = Math.Atan(K) * 180 / Math.PI; return Reply.Rounded(v < 0 ? v + 180 : v, 1); }
        Reply OwnTurn() { if (!obtuse.Missed || !Ok(A)) return null; double v = Math.Abs(A - Theta); return v > 0.5 && v < 179.5 ? Reply.Rounded(v, 1) : null; }
        Reply OwnChamber()
        {
            if (!deep.Missed && !left.Missed) return null; double sq = ((c - P) * (c - P) + (h - T) * (h - T)) * down / up - (s - T) * (s - T), v = P + Math.Sqrt(sq); return Ok(v) ? Reply.Rounded(v, 2) : null;
        }
        Reply OwnRatio() { if (!deep.Missed || !Ok(T) || T >= 0 || T != Math.Round(T)) return null; return Reply.Exact(new Fraction((long)-T, 2 * (long)(f - T)), simplest: true); }
    }
}
