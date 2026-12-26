using System;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;
using static Quest.Lab.AnalyticalExamParts;

namespace Quest.Lab
{
    /// <summary>
    /// A no-fly zone around an airfield, given in expanded form: its centre and radius, where a road cuts it, a point close to the
    /// edge, a chord with a known midpoint, and the lines through a point that miss it. The map lies on the ground, 1 unit is 1 km.
    /// </summary>
    public class NoFlyZone : MathsProblem
    {
        const string Ink = "1D4ED8", Radius = "B45309", Path = "7C3AED", Road = "334155", Club = "047857", Drone = "BE123C";
        int a, b, r2, half, c, hx, hy, ex, ey;               // M(a ; b), r² = r2; the road cuts at a - half and a + half; W(0 ; c); H; E is the midpoint of the chord
        int U => c - b; int H2 => (hx - a) * (hx - a) + (hy - b) * (hy - b); int E2 => (ex - a) * (ex - a) + (ey - b) * (ey - b); double R => Math.Sqrt(r2);
        Fraction Mme => new Fraction(ey - b, ex - a); Fraction Mcd => new Fraction(a - ex, ey - b); Fraction Ccd => ey - Mcd * ex;
        Fraction t1, t2;                                     // the gradients of the two tangents from W, t1 < t2
        bool Between => r2 > a * a;                          // the line misses the circle for t between them; if not, for t outside them
        string Given => Expanded(a, b, r2);

        Plane plane; Outline zone, road, path, line, radius, square, toClub, half1, half2; Spot m, h, e, w, pa, pb, pc, pd; LabChoice view; LabSlider t; Prop craft; Question centre, size;
        double flown; bool flying; const double Seconds = 3;

        public override string Id => "exam-analytical-circle-expanded";
        public override string Title => "The no-fly zone";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "Drones may not fly inside a circle around an airfield. Find its centre and radius, see who is inside it, and find the lines that miss it.";
        public override string[] Problem => new[]
        {
            $"The control tower of an airfield near Upington stands at M. Drones may not fly inside a circle with centre M. On a map, where 1 unit is 1 km, the edge of this no-fly zone is the circle `{Given}`.",
            $"A straight road runs along the `x`-axis. It cuts the circle at A and B, with A to the left of B. A drone club meets at `H{Point(hx, hy)}`.",
            $"An aircraft flies along a straight line that cuts the circle at C and D. The midpoint of CD is `E{Point(ex, ey)}`. A drone stands at `W{Point(0, c)}`."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P2, question 4", "NSC November 2025 P2, question 4", "NSC May/June 2025 P2, question 4" };
        public override string Model => "The map is flat, so heights don't count. A real no-fly zone also has a height. The tower, the aircraft and the drones are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "`(x - a)^2 + (y - b)^2 = r^2`", "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`y - y_1 = m(x - x_1)`", "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "AnalyticalLand"; double r = R;
            double y0 = Math.Floor(Math.Min(b - r, c)) - 1, y1 = Math.Ceiling(Math.Max(b + r, c)) + 1, wide = Math.Max(2 * r + 4, 1.45 * (y1 - y0)), mid = Math.Max(-wide / 2 + 1, Math.Min(wide / 2 - 1, a * 0.75));
            plane = new Plane(Scene, Math.Floor(mid - wide / 2), Math.Ceiling(mid + wide / 2), y0, y1, ground: true) { StepX = 1, StepY = 1 };
            zone = plane.Circle(Ink, a, b, r, "3B82F6"); zone.Alpha = 0.22; road = plane.Line(Road, (plane.X0, 0), (plane.X1, 0)); road.Pixels = 6;
            path = plane.Line(Path, Across(plane, ex, ey, ey - b, a - ex)); path.Pixels = 4; line = plane.Line(Drone); line.Pixels = 4; radius = plane.Line(Radius); radius.Dashed = true; toClub = plane.Line(Club, (hx, hy), (a, b)); toClub.Dashed = true;
            square = plane.Line(Radius, Corner(ex, ey, a - ex, b - ey, ey - b, a - ex, r * 0.09)); square.Pixels = 2.5; half1 = plane.Line(Drone, TangentAt(t1)); half2 = plane.Line(Drone, TangentAt(t2)); half1.Dashed = half2.Dashed = true; half1.Pixels = half2.Pixels = 2.5;
            double run = Math.Sqrt(r2 - E2), l = Math.Sqrt(E2), dx = (ey - b) / l, dy = (a - ex) / l; if (dx < 0) { dx = -dx; dy = -dy; } start = (ex - dx * run, ey - dy * run); end = (ex + dx * run, ey + dy * run);
            double Out(double x, double y) => Math.Atan2(y - b, x - a) * 180 / Math.PI;
            m = plane.Spot(Ink, a, b, "M", Out(2 * a - ex, 2 * b - ey)); pa = plane.Spot(Road, a - half, 0, "A", b > 0 ? 235 : 125); pb = plane.Spot(Road, a + half, 0, "B", b > 0 ? 305 : 55); pc = plane.Spot(Path, start.x, start.y, "C", Out(start.x, start.y) + 25); pd = plane.Spot(Path, end.x, end.y, "D", Out(end.x, end.y) - 25);
            h = plane.Spot(Club, hx, hy, $"`H{Point(hx, hy)}`", Out(hx, hy)); e = plane.Spot(Radius, ex, ey, $"`E{Point(ex, ey)}`", Out(ex, ey)); w = plane.Spot(Drone, 0, c, $"`W{Point(0, c)}`", c > b ? 90 : 270);
            double s = r / 5; Scene.Add("AnalyticalExamTower", a, 0, b).Scale = s; var one = Scene.Add("AnalyticalExamDrone", 0, 0, c); one.Scale = s; craft = Scene.Add("AnalyticalExamAircraft"); craft.Scale = s; craft.Turn = new V3(0, -Math.Atan2(dy, dx) * 180 / Math.PI, 0);

            view = Choice("view", "Look from", new[] { "The hill", "Straight above" });
            double low = Math.Floor(t1.Value) - 1, high = Math.Ceiling(t2.Value) + 1; t = Slider("t", "`t` of the drone's line", low, high, 0.125, Math.Round((Between ? high : (t1.Value + t2.Value) / 2) * 8) / 8); t.Visible = () => line.Visible;
            Ask();
            Formula = () => size.Closed && centre.Closed ? $"`{Centred(a, b, r2)}`" : $"`{Given}`";
            Hide(); Message = "Drag to look around. The road lies on the x-axis.";
        }
        (double x, double y) start, end;

        (double x, double y)[] TangentAt(Fraction g) => Across(plane, 0, c, 1, g.Value);

        void Choose()
        {
            do
            {
                r2 = new[] { 25, 25, 50, 65 }[Random.Next(4)]; a = Random.Next(-7, 8); b = Random.Next(-7, 8); c = Random.Next(-10, 11);
                hx = a + Random.Next(-9, 10); hy = b + Random.Next(-9, 10); ex = a + Random.Next(-5, 6); ey = b + Random.Next(-5, 6);
            } while (!Fits());
        }

        /// <summary>Whole numbers on the road, tangents from W with fractions as gradients, H close to the edge, and nothing on top of something else.</summary>
        bool Fits()
        {
            int cut = r2 - b * b, s2 = a * a + U * U - r2; if (a == 0 || b == 0 || c == 0 || cut < 4 || !IsSquare(cut) || a * a + b * b == r2 || a * a == r2 || s2 <= 0 || !IsSquare((long)s2 * r2)) return false;
            half = (int)Math.Round(Math.Sqrt(cut)); if (half == Math.Abs(a)) return false;
            // t²(r² − a²) − 2aut + (r² − u²) = 0 for the lines y = tx + c that touch the circle
            int root = (int)Math.Round(Math.Sqrt((double)s2 * r2)); var one = new Fraction(a * U - root, r2 - a * a); var two = new Fraction(a * U + root, r2 - a * a); (t1, t2) = one.Value < two.Value ? (one, two) : (two, one);
            if (t1 == t2 || Math.Abs(t1.Value) > 4 || Math.Abs(t2.Value) > 4 || t1.Low > 12 || t2.Low > 12 || t1.Top == 0 || t2.Top == 0) return false;
            double r = R, l = Math.Sqrt(E2); if (ex == a || ey == b || l < 0.32 * r || l > 0.72 * r || Ccd.Low > 2 || Ccd.Top == 0 || Mcd == Mme) return false;
            int off = H2 - r2; if (off == 0 || Math.Abs(off) > 6 || IsSquare(H2) || Surd(H2).inside == 1) return false;
            if (Math.Max(b + r, c) > 13 || Math.Min(b - r, c) < -11 || Math.Max(b + r, c) - Math.Min(b - r, c) > 17.5) return false;
            var spots = new (double x, double y)[] { (a, b), (a - half, 0), (a + half, 0), (ex, ey), (hx, hy), (0, c), (0, 0) }; double near = r * 0.34;
            for (int i = 0; i < spots.Length; i++) for (int j = 0; j < i; j++) if (Far(spots[i].x, spots[i].y, spots[j].x, spots[j].y) < near) return false;
            double Off(double x, double y) => Math.Abs((x - ex) * (ex - a) + (y - ey) * (ey - b)) / l;                                  // from the chord
            return spots.Where((_, i) => i != 3 && i != 6).All(p => Off(p.x, p.y) > r * 0.2) && Math.Abs(hy) >= 1 && Math.Abs(Far(0, c, a, b) - r) > 0.5;
        }

        void Hide()
        {
            line.Visible = radius.Visible = square.Visible = toClub.Visible = half1.Visible = half2.Visible = false; path.Visible = pc.Visible = pd.Visible = pc.Name.Visible = pd.Name.Visible = e.Visible = e.Name.Visible = craft.Visible = h.Visible = h.Name.Visible = true;
            flown = 0; flying = false;
        }
        Action Look(string say, Action also = null) => () => { Hide(); view.Index = 1; also?.Invoke(); Message = say; };
        void NoPath() { path.Visible = pc.Visible = pd.Visible = pc.Name.Visible = pd.Name.Visible = e.Visible = e.Name.Visible = craft.Visible = false; }

        protected override void Pose(double dt)
        {
            if (flying && flown < 1) flown = Math.Min(1, flown + dt / Seconds);
            double s = flying ? flown : -0.12; craft.At = new V3(start.x + s * (end.x - start.x), 0.5, start.y + s * (end.y - start.y));
            plane.Fill(56, 60);
            if (view.Index == 0) { Scene.Pitch = 50; Scene.Yaw = 10; Scene.Distance *= 1.06; Scene.Target += new V3(0, 0, -0.6); }
            if (line.Visible)
            {
                double g = t.Value, far = Math.Abs(g * a - b + c) / Math.Sqrt(1 + g * g); line.Points = Across(plane, 0, c, 1, g); line.Colour = far < R - 1e-9 ? Drone : far > R + 1e-9 ? "059669" : "D97706";
            }
        }

        void Ask()
        {
            int f = a * a + b * b - r2;
            Questions.Add(centre = new Question
            {
                Number = "1.1", Concept = "Centre from the expanded form", Marks = 3, Level = 2, Ask = "Calculate the coordinates of M, the centre of the circle.",
                Reply = Reply.Point(a, b),
                Working = () => new[] { $"`{Sum((1, "x^2"), (-2 * a, "x"), (a * a, ""))} + {Sum((1, "y^2"), (-2 * b, "y"), (b * b, ""))} = {-f} + {a * a} + {b * b}`", $"`{Square("x", a)} + {Square("y", b)} = {r2}`", $"`M{Point(a, b)}`" },
                Show = Look("Complete the square for `x` and for `y`. The tower stands at the centre."), Prove = Look("Read the coordinates of the foot of the tower on the axes.")
            }.Known("centre-signs", Point(-a, -b), "In `(x - a)^2` the centre has the opposite sign of the number in the bracket.").Known("not-halved", Point(2 * a, 2 * b), "Halve the numbers in front of `x` and `y` when you complete the squares.")
             .Known("not-halved-signs", Point(-2 * a, -2 * b), "Those are the numbers in front of `x` and `y`. Complete the squares first.").Known("swapped", Point(b, a), "Write the `x`-coordinate first."));

            size = new Question
            {
                Number = "1.2", Concept = "Radius from the expanded form", Marks = 1, Level = 1, Unit = "km", Ask = "Write down the length of the radius. Leave your answer in simplest surd form if necessary.",
                Reply = Reply.Exact(Exact.Root((long)r2), simplest: true), Working = () => new[] { $"`r^2 = {r2}`, so `r = {Exact.Root((long)r2)}`" },
                Show = Look("Which number stands alone on the right after you complete the squares?", () => { radius.Points = new[] { ((double)a, (double)b), (a + R * 0.6, b + R * 0.8 * (b > 0 ? 1 : -1)) }; radius.Visible = true; }),
                Prove = Look("Compare the dashed radius with the units on the axes.", () => { radius.Points = new[] { ((double)a, (double)b), (a + (a > 0 ? -R : R), b) }; radius.Visible = true; })
            }.Known("radius-squared", $"{r2}", "That is `r^2`. The radius is its square root.");
            if (f != 0) size.Known("used-constant", Exact.Root((long)Math.Abs(f)), "That is the root of the number in the expanded form. Add the squares that you completed first.");
            Questions.Add(size);

            var roadCut = new Question
            {
                Number = "1.3", Concept = "Where a circle cuts the x-axis", Marks = 3, Level = 2, Ask = "Calculate the `x`-coordinates of A and B, where the road cuts the circle.",
                Reply = Reply.Values($"x = {a - half} or x = {a + half}"),
                Follow = () => WrongPoint(centre) is (int, int) p && r2 - p.y * p.y > 0 && IsSquare(r2 - p.y * p.y) ? Reply.Values($"x = {p.x - (int)Math.Round(Math.Sqrt(r2 - p.y * p.y))} or x = {p.x + (int)Math.Round(Math.Sqrt(r2 - p.y * p.y))}") : null,
                Working = () => new[] { "On the `x`-axis `y = 0`:", $"`{Sum((1, "x^2"), (-2 * a, "x"), (f, ""))} = 0`", $"`{Factor("x", a - half)}{Factor("x", a + half)} = 0`", $"`x = {a - half}` at A or `x = {a + half}` at B" },
                Show = Look("Look at the road. What is `y` at every point of it?", NoPath), Prove = Look("Read A and B on the x-axis. They are equally far from the point below or above M.", NoPath)
            }.Known("signs-of-roots", $"x = {-a - half} or x = {-a + half}", "Your numbers have the wrong signs. Put each bracket equal to 0.").Known("y-axis", YAxis(), "That is where the circle cuts the `y`-axis. On the `x`-axis, `y = 0`.");
            Questions.Add(roadCut);

            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Distance from the centre", Marks = 2, Level = 2, Unit = "km", Ask = "Calculate the length of HM. Leave your answer in simplest surd form.",
                Reply = Reply.Exact(Exact.Root((long)H2), simplest: true),
                Follow = () => WrongPoint(centre) is (int, int) p ? Reply.Exact(Exact.Root((long)(hx - p.x) * (hx - p.x) + (hy - p.y) * (hy - p.y)), simplest: true) : null,
                Working = () => new[] { $"`HM = sqrt(({hx} - {Sub(a)})^2 + ({hy} - {Sub(b)})^2)`", $"`HM = {(Surd(H2).outside > 1 ? $"sqrt({H2}) = " : "")}{Exact.Root((long)H2)}`" },
                Show = Look("Use the coordinates of H and M.", () => { NoPath(); toClub.Visible = true; }), Prove = Look("Count the units across and up between H and M, and use Pythagoras.", () => { NoPath(); toClub.Visible = true; })
            }.Known("added-coordinates", Exact.Root((long)(hx + a) * (hx + a) + (hy + b) * (hy + b)), "Subtract the coordinates. Take care when one of them is negative.").Known("no-root", $"{H2}", "That is `HM^2`. Take the square root."));

            bool inside = H2 < r2; string hm = Exact.Root((long)H2), rr = Exact.Root((long)r2);
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Point inside or outside a circle", Marks = 1, Level = 1, Ask = "May the club fly its drones at H? Choose the answer with the right reason.",
                Options = new[] { inside ? "No: `HM < r`, so H lies inside the circle" : "Yes: `HM > r`, so H lies outside the circle", inside ? "Yes: `HM < r`, so H lies outside the circle" : "No: `HM > r`, so H lies inside the circle", inside ? "Yes: `HM > r`, so H lies outside the circle" : "No: `HM < r`, so H lies inside the circle" },
                Why = $"`HM^2 = {H2}` and `r^2 = {r2}`, so H is {(inside ? "closer to M than" : "further from M than")} the edge of the zone.",
                Slips = { new Slip { Option = 1, Code = "inside-outside", Help = "Your comparison is right. Is a point that is closer to the centre than the edge inside or outside?" }, new Slip { Option = 2, Code = "compare-lengths", Help = $"Compare again: `HM^2 = {H2}`. What is `r^2`?" } },
                Show = Look("H is so close to the edge that you must calculate. Compare HM with the radius.", () => { NoPath(); toClub.Visible = true; }), Prove = Look($"Look closely: H lies just {(inside ? "inside" : "outside")} the edge.", () => { NoPath(); toClub.Visible = true; })
            });

            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Equation of a chord with a known midpoint", Marks = 4, Level = 3, Ask = "Determine the equation of the chord CD in the form `y = mx + c`.",
                Reply = Reply.Equation(Line(Mcd, Ccd), "y"), Follow = OwnChord,
                Working = () => new[] { "`ME perp CD` (line from centre to midpt of chord)", $"`m_ME = ({ey} - {Sub(b)})/({ex} - {Sub(a)}) = {Mme}`", $"`m_CD = {Mcd}`", $"`{ey} = {Mcd}{(ex < 0 ? Sub(ex) : $"({ex})")} + c`, so `c = {Ccd}`", $"`{Line(Mcd, Ccd)}`" },
                Show = Look("Join M to the midpoint E of the chord. What do you know about this line?", () => { radius.Points = new[] { ((double)a, (double)b), (ex, ey) }; radius.Visible = true; }),
                Prove = Look("The line from the centre to the midpoint of the chord is perpendicular to the chord. The aircraft flies along your line.", () => { radius.Points = new[] { ((double)a, (double)b), (ex, ey) }; radius.Visible = square.Visible = true; flying = true; })
            }.Known("line-from-centre", Line(Mme, ey - Mme * ex), "That is the line ME. The chord is perpendicular to it.").Known("sign-of-gradient", Line(-Mcd, ey + Mcd * ex), "Check the sign: the product of the two gradients must be `-1`.")
             .Known("only-the-sign", Line(-Mme, ey + Mme * ex), "Turn the gradient upside down AND change its sign.").Known("used-centre", Line(Mcd, b - Mcd * a), "That line goes through M. Substitute the coordinates of E.").Known("sign-of-c", Line(Mcd, -Ccd), "The gradient is right. Substitute E again to find `c`."));

            // Δ/4 = (r² − a²)t² − 2aut + (r² − u²)
            int k2 = r2 - a * a, k1 = -2 * a * U, k0 = r2 - U * U, free = a * a + U * U - r2; int sign = k2 < 0 ? -1 : 1; long g = Gcd(Gcd(k2, k1), k0) * sign; string small = Sum((k2 / g, "t^2"), (k1 / g, "t"), (k0 / g, "")), sense = sign > 0 ? "<" : ">";
            string right = Between ? $"{t1} < t < {t2}" : $"t < {t1} or t > {t2}";
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Lines that miss a circle", Marks = 6, Level = 4, Ask = "The drone at W will fly along the straight line `y = tx " + (c < 0 ? $"- {-c}" : $"+ {c}") + "`. Calculate the values of `t` for which this line does not meet the circle.", Uses = new[] { "t" },
                Reply = Reply.Interval(right),
                Slips =
                {
                    new Slip { Code = "lines-that-cut", Typed = () => Between ? $"t < {t1} or t > {t2}" : $"{t1} < t < {t2}", Help = "Your two numbers are right, but these lines cut the circle. When is there no point in common: `Delta > 0` or `Delta < 0`?" },
                    new Slip { Code = "touching-included", Typed = () => Between ? $"{t1} <= t <= {t2}" : $"t <= {t1} or t >= {t2}", Help = "Your two numbers are right. What does the line do at the two end values: does it touch the circle?" }
                },
                Working = () => new[]
                {
                    $"`{(a == 0 ? "x^2" : Square("x", a))} + (tx {(c < 0 ? $"- {-c}" : $"+ {c}")} {(b < 0 ? $"+ {-b}" : $"- {b}")})^2 = {r2}`", $"`(1 + t^2)x^2 + ({Sum((2 * U, "t"), (-2 * a, ""))})x + {free} = 0`",
                    $"No point in common: `Delta < 0`, so `({Sum((2 * U, "t"), (-2 * a, ""))})^2 - 4(1 + t^2)({free}) < 0`", $"`{small} {sense} 0`", $"`{Product()} {sense} 0`", $"`{right}`"
                },
                Show = Look("Move the slider `t`. The line is red when it cuts the circle, and green when it misses it. Put `y` of the line into the equation of the circle to find the exact values.", () => { NoPath(); line.Visible = true; }),
                Prove = Look("The two dashed lines touch the circle. " + (Between ? "For every gradient between theirs the line misses the circle." : "For a gradient between theirs the line cuts the circle, and for every other gradient it misses the circle."), () => { NoPath(); line.Visible = half1.Visible = half2.Visible = true; t.Set(Miss()); })
            });
        }

        /// <summary>A value of t for which the line misses the circle, for the picture at the end.</summary>
        double Miss() => Between ? Math.Round((t1.Value + t2.Value) * 4) / 8 : Math.Ceiling(t2.Value) + 1;

        string Product()
        {
            Fraction x = t1, y = t2; return $"{Factor("t", x)}{Factor("t", y)}";
        }

        string YAxis() { int cut = r2 - a * a; return cut > 0 && IsSquare(cut) ? $"x = {b - (int)Math.Sqrt(cut)} or x = {b + (int)Math.Sqrt(cut)}" : $"x = {-a - half} or x = {-a + half}"; }

        /// <summary>The chord that follows from a wrong centre with whole coordinates.</summary>
        Reply OwnChord()
        {
            if (!(WrongPoint(centre) is (int, int) p) || p.y == ey) return null; var g = new Fraction(p.x - ex, ey - p.y); return Reply.Equation(Line(g, ey - g * ex), "y");
        }
    }
}
