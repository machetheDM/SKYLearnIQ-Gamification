using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;
using static Quest.Lab.AnalyticalExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// A garden in the shape of a kite, with a sprinkler at the corner A that just reaches the corners B and D. The path AC is the perpendicular bisector of
    /// the path BD: the learner can fold the plan along AC, and B lands on D. A side of known length gives C, and a tree completes a parallelogram.
    /// The plane lies on the ground, and 1 unit is 1 m.
    /// </summary>
    public class KiteGarden : MathsProblem
    {
        const string Edge = "15803D", Spine = "BE185D", Cross = "B45309", Water = "0284C7", Tree = "7C3AED";
        int bx, by, dx, dy, ax, ay, cx, cy, more;                   // the corners, and how much farther the sprinkler reaches in the end
        Fraction Ex => new Fraction(bx + dx, 2); Fraction Ey => new Fraction(by + dy, 2); int Sx => ax + cx - bx; int Sy => ay + cy - by;
        int BD2 => Sq(bx - dx) + Sq(by - dy); int AC2 => Sq(ax - cx) + Sq(ay - cy); int AB2 => Sq(ax - bx) + Sq(ay - by); int BC2 => Sq(cx - bx) + Sq(cy - by); static int Sq(int v) => v * v;
        Fraction Mbd => new Fraction(dy - by, dx - bx); Fraction Mac => -1 / Mbd; Fraction Cac => Ey - Mac * Ex; string SpineLine => Line(Mac, Cac);
        Fraction Area => new Fraction(Math.Abs((ax - cx) * (by - dy) - (ay - cy) * (bx - dx)), 2);
        double Wet => Math.Sqrt(AB2); double Reach => Wet + more; double AS => Math.Sqrt(BC2); bool Inside => AS < Reach;

        Plane plane; double midX, midY, time, reach; bool wider, reached;
        Outline kite, spine, cross, wet, square, half1, half2, toS, fromS, radius, toTree, side; Spot sa, sb, sc, sd, se, ss; Shape paper; Prop sprinkler, tree; readonly List<Prop> jets = new List<Prop>(), plants = new List<Prop>(); LabChoice view; LabSlider fold; Question middle, line, value, corner, last;

        public override string Id => "exam-analytical-kite";
        public override string Title => "The kite-shaped garden";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "A school garden has the shape of a kite, and a sprinkler stands at one corner. Find its paths, its corners and its area, and work out whether the water reaches a tree.";
        public override string[] Problem => new[]
        {
            $"The learners of a school in Vryburg plant a garden in the shape of a kite ABCD, with `AB = AD` and `CB = CD`. On a plan of the garden 1 unit is 1 m. Two of the corners are `B{Point(bx, by)}` and `D{Point(dx, dy)}`.",
            "Two straight paths, AC and BD, cross at E. E lies between A and C.",
            $"A sprinkler stands at the corner `A({ax} ; p)`. The ground that it wets is a circle with centre A, and B and D lie on the edge of this circle.",
            $"The side BC is `{Exact.Root((long)BC2)}` m long."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P2, question 4", "NSC November 2024 P2, question 3", "NSC May/June 2025 P2, question 4" };
        public override string Model => "The sprinkler wets an exact circle here. Wind and low pressure change the shape of the wet ground. The tree is a point on the plan.";
        public override string[] DataSheet => new[] { "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`y - y_1 = m(x - x_1)`" };

        protected override void Build()
        {
            int tries = 0; reached = Random.Next(2) == 0; do { Choose(); if (++tries > 1000000) throw new InvalidOperationException("No numbers for a kite"); } while (!Fits());
            Scene.Room = "AnalyticalExamSchoolGarden"; var w = Window(Wet); midX = (w.x0 + w.x1) / 2; midY = (w.y0 + w.y1) / 2;
            plane = new Plane(Scene, w.x0, w.x1, w.y0, w.y1, 1, 1, new V3(-midX, 0, -midY), true);
            double ex = Ex.Value, ey = Ey.Value; double Out(double x, double y) => Math.Atan2(y - ey, x - ex) * 180 / Math.PI;
            wet = plane.Circle(Water, ax, ay, Wet, "7DD3FC"); wet.Alpha = 0.4; kite = plane.Polygon(Edge, "4ADE80", (ax, ay), (bx, by), (cx, cy), (dx, dy)); kite.Alpha = 0.45; kite.Pixels = 4;
            spine = plane.Line(Spine, (ax, ay), (cx, cy)); cross = plane.Line(Cross, (bx, by), (dx, dy)); spine.Pixels = cross.Pixels = 4;
            square = plane.Line("0F172A", Corner(ex, ey, cx - ex, cy - ey, dx - ex, dy - ey, 0.5)); square.Pixels = 2.5; half1 = Tick(bx, by); half2 = Tick(dx, dy);
            side = plane.Line("DC2626", (bx, by), (cx, cy)); side.Pixels = 6; toS = plane.Line(Tree, (cx, cy), (Sx, Sy)); fromS = plane.Line(Tree, (Sx, Sy), (ax, ay)); toS.Dashed = fromS.Dashed = true; radius = plane.Line(Water, (ax, ay)); radius.Pixels = 4; toTree = plane.Line(Tree, (ax, ay), (Sx, Sy)); toTree.Pixels = 4;
            sa = plane.Spot(Water, ax, ay, $"`A({ax} ; p)`", Out(ax, ay)); sb = plane.Spot(Edge, bx, by, $"`B{Point(bx, by)}`", Out(bx, by)); sc = plane.Spot(Edge, cx, cy, "C", Out(cx, cy)); sd = plane.Spot(Edge, dx, dy, $"`D{Point(dx, dy)}`", Out(dx, dy)); se = plane.Spot(Spine, ex, ey, "E", (Out(ax, ay) + Out(bx, by)) / 2); ss = plane.Spot(Tree, Sx, Sy, "S", Out(Sx, Sy));
            paper = Scene.Shape("FDE047", 0.8, true);

            sprinkler = Scene.Add("AnalyticalExamSprinkler", ax - midX, 0, ay - midY); for (int i = 0; i < 3; i++) jets.Add(Scene.Add("AnalyticalExamJet", ax - midX, 0, ay - midY)); tree = Scene.Add("AnalyticalExamLemonTree", Sx - midX, 0, Sy - midY); Plant();
            view = Choice("view", "Look from", new[] { "The school", "Straight above" }); fold = Slider("fold", "Fold the plan along AC", 0, 180, 5, 0, "°"); fold.Visible = () => kite.Visible && spine.Visible;
            Ask();
            Formula = () => (line.Closed ? $"`{SpineLine}`{Apart}" : "") + $"`BC = {Exact.Root((long)BC2)}`";
            Hide(); Message = "Fold the plan along AC with the slider. Where does B land?";
        }

        /// <summary>A short stroke in the middle of the part of BD from E to this corner: the two parts are equal.</summary>
        Outline Tick(double x, double y)
        {
            double hx = (x + Ex.Value) / 2, hy = (y + Ey.Value) / 2, lx = ax - cx, ly = ay - cy, l = Math.Sqrt(lx * lx + ly * ly) / 0.3; var o = plane.Line("0F172A", (hx - lx / l, hy - ly / l), (hx + lx / l, hy + ly / l)); o.Pixels = 3; return o;
        }

        /// <summary>The plants stand in rows in the garden, and leave the two paths open.</summary>
        void Plant()
        {
            var c = new (double x, double y)[] { (ax, ay), (bx, by), (cx, cy), (dx, dy) }; double step = Area.Value > 45 ? 1.25 : Area.Value < 12 ? 0.75 : 1;
            bool In(double x, double y) { int sign = 0; for (int i = 0; i < 4; i++) { var u = c[i]; var v = c[(i + 1) % 4]; int t = Math.Sign((v.x - u.x) * (y - u.y) - (v.y - u.y) * (x - u.x)); if (sign == 0) sign = t; else if (t != sign) return false; } return true; }
            for (double x = plane.X0 + 0.5; x < plane.X1; x += step) for (double y = plane.Y0 + 0.5; y < plane.Y1; y += step)
                if (In(x, y) && plants.Count < 70 && Enumerable.Range(0, 4).All(i => FromSegment(x, y, c[i], c[(i + 1) % 4]) > 0.4) && FromSegment(x, y, c[0], c[2]) > 0.55 && FromSegment(x, y, c[1], c[3]) > 0.55 && Far(x, y, ax, ay) > 0.8) plants.Add(Scene.Add("AnalyticalExamPlants", x - midX, 0, y - midY, plants.Count * 77 % 360));
        }

        /// <summary>The part of the ground with the garden, the tree, and a wet circle with this radius. It is at least 1,4 times as wide as high.</summary>
        (double x0, double x1, double y0, double y1) Window(double radius)
        {
            var x = new[] { ax - radius, ax + radius, bx, cx, dx, Sx }; var y = new[] { ay - radius, ay + radius, by, cy, dy, Sy }; double y0 = Math.Floor(y.Min() - 1), y1 = Math.Ceiling(y.Max() + 1), x0 = x.Min() - 1, x1 = x.Max() + 1, half = Math.Max(x1 - x0, 1.4 * (y1 - y0)) / 2, mid = (x0 + x1) / 2; return (Math.Floor(mid - half), Math.Ceiling(mid + half), y0, y1);
        }

        void Choose()
        {
            int g = Random.Next(-3, 4), h = Random.Next(-3, 4), k = Random.Next(1, 7), i = Random.Next(1, 7), j = Random.Next(3, 13), x = Random.Next(-16, 17), y = Random.Next(-14, 15);      // k, i, j, x and y count halves
            if ((x - k * h) % 2 != 0 || (y + k * g) % 2 != 0 || (x - i * g) % 2 != 0 || (y - i * h) % 2 != 0 || (x + j * g) % 2 != 0 || (y + j * h) % 2 != 0) { more = 0; return; }
            bx = (x - k * h) / 2; by = (y + k * g) / 2; dx = (x + k * h) / 2; dy = (y - k * g) / 2; ax = (x - i * g) / 2; ay = (y - i * h) / 2; cx = (x + j * g) / 2; cy = (y + j * h) / 2; if (Random.Next(2) == 0) { (bx, dx) = (dx, bx); (by, dy) = (dy, by); }
            more = Random.Next(1, 5); if (2 * i + 2 > 2 * j - 1 || g == 0 || h == 0 || Gcd(g, h) != 1) more = 0;
        }

        /// <summary>A clear kite that is not a rhombus, simple equations, and a tree that is clearly inside or outside the new circle.</summary>
        bool Fits()
        {
            if (more == 0 || bx == dx || by == dy || Mac.Low > 3 || !Cac.IsWhole || Cac == 0 || ax == 0 || ay == 0 || cx == 0 || cy == 0 || Math.Abs(Cac.Value) > 25) return false;
            if (AB2 < 8 || BC2 > 120 || AC2 < 30 || BD2 < 12 || AC2 < 0.7 * BD2 || Far(ax, ay, Ex.Value, Ey.Value) < 1.3 || Area.Value > 60 || Far(Sx, Sy, dx, dy) < 1.9) return false;
            double gap = Math.Abs(AS - Reach); if (gap < 0.3 || gap > 2.4 || Inside != reached) return false;
            var w = Window(Reach); return w.y1 - w.y0 <= 21 && w.x1 - w.x0 <= 31;
        }

        void See(double radius) { var w = Window(radius); plane.Window(w.x0, w.x1, w.y0, w.y1); }

        void Hide()
        {
            See(Wet); fold.Value = 0; wider = false; time = 0; plane.StepX = plane.StepY = 5; foreach (var o in new Drawn[] { square, half1, half2, toS, fromS, radius, toTree, side }) o.Visible = false; foreach (var o in new Drawn[] { kite, spine, cross, wet, se }) o.Visible = true; se.Name.Visible = true; TreeOn(false);
            sa.Name.Text = value.Closed ? $"`A{Point(ax, ay)}`" : $"`A({ax} ; p)`";
        }
        void TreeOn(bool on) => ss.Visible = ss.Name.Visible = on;
        Action Look(string say, Action also = null) => () => { Hide(); view.Index = 1; also?.Invoke(); Message = say; };
        void Fine() { plane.StepX = plane.StepY = 1; }

        protected override void Pose(double dt)
        {
            time += dt; bool above = view.Index == 1, folded = fold.Value > 0.5; double want = wider ? Wet + more * Math.Min(1, Math.Max(0, time - 0.4) / 1.6) : Wet; reach = want; wet.Points = Plane.Round(ax, ay, reach); if (radius.Visible) { double l = Math.Sqrt(AB2); radius.Points = new[] { ((double)ax, (double)ay), (ax + (bx - ax) * reach / l, ay + (by - ay) * reach / l) }; }
            sprinkler.Visible = !above; foreach (var o in plants) o.Visible = !above && !folded; tree.Visible = !above && ss.Visible;
            for (int i = 0; i < 3; i++) { jets[i].Visible = !above && !folded; jets[i]["Jet"].Scale = new V3(reach, 1, 1); jets[i].Turn = new V3(0, (time * 40 + i * 120) % 360, 0); }
            // The half ABC of a paper copy turns about AC. After half a turn it lies on ADC.
            double t = fold.Value * Math.PI / 180, hx = bx - Ex.Value, hy = by - Ey.Value, up = Math.Sin(t) * Math.Sqrt(hx * hx + hy * hy); paper.Visible = folded && fold.Visible();
            if (paper.Visible) paper.Set(new[] { plane.At(ax, ay, 2), plane.At(Ex.Value + hx * Math.Cos(t), Ey.Value + hy * Math.Cos(t), 2) + new V3(0, up, 0), plane.At(cx, cy, 2) }, new[] { 0, 1, 2, 0, 2, 1 });
            plane.Fill(56, 60);
            if (!above) { Scene.Pitch = 36; Scene.Yaw = -10; Scene.Distance *= 1.08; Scene.Target += new V3(0, 1.2, 0); }
        }

        void Ask()
        {
            string bc = Exact.Root((long)BC2);
            Questions.Add(middle = new Question
            {
                Number = "1.1", Concept = "Where the diagonals of a kite cross", Marks = 2, Level = 1, Ask = "Calculate the coordinates of E.",
                Reply = Reply.Point(Ex, Ey),
                Working = () => new[] { "The diagonal AC of the kite bisects BD, so E is the midpoint of BD.", $"`E(({bx} + {Sub(dx)})/2 ; ({by} + {Sub(dy)})/2)`", $"`E{Point(Ex, Ey)}`" },
                Show = Look("Fold the plan along AC. What does that tell you about BE and ED?"), Prove = Look("BE = ED, so E is the midpoint of BD.", () => { Fine(); half1.Visible = half2.Visible = true; })
            }.Known("half-the-difference", Point(new Fraction(dx - bx, 2), new Fraction(dy - by, 2)), "You subtracted the coordinates. For a midpoint, add them and divide by 2.").Known("half-the-difference-other", Point(new Fraction(bx - dx, 2), new Fraction(by - dy, 2)), "You subtracted the coordinates. For a midpoint, add them and divide by 2.")
             .Known("not-halved", Point(bx + dx, by + dy), "Divide both sums by 2."));

            Questions.Add(line = new Question
            {
                Number = "1.2", Concept = "Perpendicular bisector of a chord", Marks = 4, Level = 2, Ask = "Determine the equation of the path AC in the form `y = mx + c`.",
                Reply = Reply.Equation(SpineLine, "y"), Follow = () => WrongPlace(middle) is (Fraction, Fraction) e ? Reply.Equation(Line(Mac, e.Item2 - Mac * e.Item1), "y") : null,
                Working = () => new[] { $"`m_BD = ({dy} - {Sub(by)})/({dx} - {Sub(bx)}) = {Mbd}`", $"`m_AC = {Mac}` (`AC perp BD`, diags of kite)", $"Substitute `E{Point(Ex, Ey)}`: `{Ey} = {Term(Mac, Ex)} + c`, so `c = {Cac}`", $"`{SpineLine}`" },
                Show = Look("AC goes through E. What is the size of the angle between the two paths?"), Prove = Look("AC is perpendicular to BD, and goes through its midpoint. It is the perpendicular bisector of BD.", () => { Fine(); square.Visible = half1.Visible = half2.Visible = true; })
            }.Known("the-other-path", Line(Mbd, Ey - Mbd * Ex), "That is the path BD. The path AC is perpendicular to it.").Known("sign-of-gradient", Line(-Mac, Ey + Mac * Ex), "Check the sign: the product of the two gradients must be `-1`.").Known("only-the-sign", Line(-Mbd, Ey + Mbd * Ex), "Turn the gradient upside down AND change its sign.")
             .Known("used-b", Line(Mac, by - Mac * bx), "That line goes through B. Which point of the path AC do you know?").Known("used-d", Line(Mac, dy - Mac * dx), "That line goes through D. Which point of the path AC do you know?").Known("sign-of-c", Line(Mac, -Cac), "The gradient is right. Substitute E again to find `c`."));

            Questions.Add(value = new Question
            {
                Number = "1.3", Concept = "Centre of a circle from a chord", Marks = 1, Level = 2, Ask = "Calculate the value of `p`.",
                Reply = Reply.Exact(ay), Follow = () => line.Missed && Typed(line) is (double, double) own && Near(own.Item1 * ax + own.Item2) is Fraction y ? Reply.Exact(y) : null,
                Working = () => new[] { $"A lies on the path AC: `p = {Term(Mac, ax)}{(Cac.Top < 0 ? $" - {-Cac}" : $" + {Cac}")} = {ay}`" },
                Show = Look("The centre of a circle lies on the perpendicular bisector of every chord. BD is a chord of the wet circle."), Prove = Look($"The sprinkler stands at height {ay} on the plan, as far from B as from D.".Replace("-", "−"), () => { Fine(); square.Visible = true; })
            });

            var (ox, oy) = (2 * Ex - cx, 2 * Ey - cy);
            Questions.Add(corner = new Question
            {
                Number = "1.4", Concept = "A point on a line at a given distance", Marks = 5, Level = 4, Ask = "Calculate the coordinates of the corner C.",
                Reply = Reply.Point(cx, cy),
                Working = () => new[]
                {
                    $"`BC^2 = {BC2}`: `{Square("x", bx)} + {Square("y", by)} = {BC2}`", $"C lies on AC. Substitute `{SpineLine}`: `{Square("x", bx)} + ({Sum((Mac, "x"), (Cac - by, ""))})^2 = {BC2}`", $"`{Poly("x", 1, -(cx + ox), cx * ox)} = 0`",
                    $"`x = {cx}` or `x = {ox}`. E must lie between A and C, so `x = {cx}`.", $"`y = {Term(Mac, cx)}{(Cac.Top < 0 ? $" - {-Cac}" : $" + {Cac}")} = {cy}`, so `C{Point(cx, cy)}`"
                },
                Show = Look("C lies on the path AC, and you know its distance from B. Write each of these as an equation in x and y.", () => side.Visible = true), Prove = Look("There are two points of the line AC at this distance from B. The other one lies on the same side of E as A.", () => { Fine(); side.Visible = true; })
            }.Known("other-root", Point(ox, oy), "That point lies on the line AC at the right distance from B, but E must lie between A and C.").Known("swapped", Point(cy, cx), "Write the `x`-coordinate first.").Known("sign-of-x", Point(-cx, cy), "The value of `y` is right. Look at the sign of `x`.").Known("sign-of-y", Point(cx, -cy), "The value of `x` is right. Substitute it into the equation of AC again."));

            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Area of a kite", Marks = 3, Level = 3, Unit = "m²", Ask = "Calculate the area of the garden ABCD.",
                Reply = Reply.Exact(Area, rounded: 2), Follow = OwnArea,
                Working = () => new[] { $"`AC = sqrt(({cx} - {Sub(ax)})^2 + ({cy} - {Sub(ay)})^2) = {Exact.Root((long)AC2)}`", $"`BD = sqrt(({dx} - {Sub(bx)})^2 + ({dy} - {Sub(by)})^2) = {Exact.Root((long)BD2)}`", $"Area `= 1/2 * AC * BD = 1/2 * {Exact.Root((long)AC2)} * {Exact.Root((long)BD2)} = {Area}`" },
                Show = Look("The path AC divides the garden into two triangles. What are their heights if AC is the base?"), Prove = Look("BE and ED are the heights of the two triangles. Together they are BD.", () => { Fine(); square.Visible = true; })
            }.Known("not-halved", (2 * Area).ToString(), "That is the area of a rectangle with the sides AC and BD. The kite is half of it.").Known("one-triangle", (Area / 2).ToString(), "That is only the triangle ABC. The garden has two of them.").Known("sides", Root(new Fraction(AB2) * BC2), "You multiplied two sides. They are not perpendicular. Use the diagonals."));

            Questions.Add(last = new Question
            {
                Number = "1.6", Concept = "The fourth corner of a parallelogram", Marks = 2, Level = 2, Ask = "A lemon tree stands at S, so that ABCS, in this order, is a parallelogram. Write down the coordinates of S.",
                Reply = Reply.Point(Sx, Sy), Follow = () => OwnPoints() is (var k, var l) ? Reply.Point(k.x + l.x - bx, k.y + l.y - by) : null,
                Working = () => new[] { $"From B to A: `(x ; y) -> ({Step("x", ax - bx)} ; {Step("y", ay - by)})`", $"The same step from `C{Point(cx, cy)}` to S: `S{Point(Sx, Sy)}`" },
                Show = Look("In ABCS the side CS is parallel to BA and just as long. Which way do you go from B to A?", () => { cross.Visible = se.Visible = se.Name.Visible = false; }), Prove = Look("From C to S is the same step as from B to A.", () => { Fine(); TreeOn(true); toS.Visible = fromS.Visible = true; cross.Visible = se.Visible = se.Name.Visible = false; })
            }.Known("order-abs", Point(ax + bx - cx, ay + by - cy), "Then ASBC is the parallelogram. In ABCS, S is next to C and next to A.").Known("order-bsc", Point(bx + cx - ax, by + cy - ay), "Then ABSC is the parallelogram. In ABCS, S is next to C and next to A.").Known("the-kite", Point(dx, dy), "That is D. The opposite sides of a kite are not parallel."));

            string M(double v) => Fixed(v, 2); bool whole = IsSquare(AB2); string now = Exact.Root((long)AB2), then = whole ? $"`{now} + {more} = {M(Reach).Replace(",00", "")}` m" : $"`{now} + {more} ~= {M(Reach)}` m"; string Len(int n) => IsSquare(n) ? $"`{Exact.Root((long)n)}` m" : $"`{Exact.Root((long)n)} ~= {M(Math.Sqrt(n))}` m"; int bs2 = Sq(Sx - bx) + Sq(Sy - by);
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Inside or outside the larger circle", Marks = 3, Level = 3, Ask = $"The learners open the tap more, and the radius of the wet circle becomes {more} m longer. Does the water reach the lemon tree at S? Complete the calculation.",
                Gaps = new Gaps
                {
                    Rows = new[] { "New radius = [0] | `AB` and the change", "`AS =` [1] | distance formula", "The tree stands [2] | compare AS with the new radius" },
                    All = new[]
                    {
                        new Gap(new[] { then, $"`{AB2} + {more} = {AB2 + more}` m", $"`sqrt({AB2} + {more}) ~= {M(Math.Sqrt(AB2 + more))}` m" }) { Help = "The radius was AB. Work out AB with the distance formula, and add the change to it." },
                        new Gap(new[] { Len(BC2), Len(bs2), Len(AC2), Len(BD2) }.Distinct().ToArray()) { Help = "Use the coordinates of A and of S." },
                        new Gap(Inside ? new[] { "inside the circle: the water reaches it", "outside the circle: it stays dry", "on the edge of the circle" } : new[] { "outside the circle: it stays dry", "inside the circle: the water reaches it", "on the edge of the circle" }) { Help = "Is AS shorter or longer than the new radius?" }
                    }
                },
                Why = $"The new radius is {then}, and `AS = {bc} ~= {M(AS)}` m. AS is {(Inside ? "shorter, so S is inside" : "longer, so S is outside")}. (AS = BC, opp sides of parm.)".Replace(IsSquare(BC2) ? $"`AS = {bc} ~= {M(AS)}` m" : "\0", $"`AS = {bc}` m"),
                Show = Look("How far is the tree from the sprinkler? Compare this distance with the new radius.", () => { See(Reach); TreeOn(last.Closed); toTree.Visible = last.Closed; radius.Visible = true; }), Prove = Look(Inside ? "The wet circle grows, and the tree is inside it now." : "The wet circle grows, but it does not reach the tree.", () => { See(Reach); TreeOn(true); wider = radius.Visible = toTree.Visible = true; })
            });
        }

        static string Step(string x, int by) => by == 0 ? x : Sum((1, x), (by, ""));
        static string Term(Fraction m, Fraction x) => m == 1 ? $"{x}" : m == -1 ? $"-{Sub(x)}" : x.IsWhole ? $"{m} * {Sub(x)}" : $"{m} * ({x})";

        /// <summary>A and C as the learner has them after a mistake in 1.3 or 1.4.</summary>
        ((Fraction x, Fraction y) k, (Fraction x, Fraction y) l)? OwnPoints()
        {
            if (!value.Missed && !corner.Missed) return null; Fraction y = ay; if (value.Missed) { if (Near(value.TypedValue) is Fraction v) y = v; else return null; }
            return WrongPlace(corner) is (Fraction, Fraction) c ? ((ax, y), (c.Item1, c.Item2)) : ((ax, y), (cx, cy));
        }
        Reply OwnArea()
        {
            if (!(OwnPoints() is (var k, var l))) return null; var square = Far2(k.x, k.y, l.x, l.y) * BD2 / 4; return square == 0 ? null : Reply.Exact(Root(square), rounded: 2);
        }
    }
}
