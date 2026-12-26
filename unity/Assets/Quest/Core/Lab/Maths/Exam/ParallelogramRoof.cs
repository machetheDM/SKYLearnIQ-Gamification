using System;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;

namespace Quest.Lab
{
    /// <summary>
    /// The new roof of a taxi rank is a parallelogram: its corners and diagonals, a beam at right angles to a side, the area, and
    /// the rectangle with the same area. The plane lies at the height of the roof, 1 unit is 1 m.
    /// </summary>
    public class ParallelogramRoof : MathsProblem
    {
        const string Ink = "0F172A", Rim = "1E3A8A", Side = "BE123C", Beam = "B45309", One = "7C3AED", Two = "047857"; const double High = 2.4;
        int u, v, whole, step, high;                         // BC goes `whole` times (u ; v) from B; the beam meets it after `step` times; AE is `high` times (-v ; u)
        int bx, by;
        int Cx => bx + whole * u; int Cy => by + whole * v; int Ex => bx + step * u; int Ey => by + step * v; int Ax => Ex - high * v; int Ay => Ey + high * u;
        int Dx => Ax + whole * u; int Dy => Ay + whole * v; int Rx => Ax - step * u; int Ry => Ay - step * v;                            // R is where A must go for a rectangle
        Fraction Kx => new Fraction(Ax + Cx, 2); Fraction Ky => new Fraction(Ay + Cy, 2);
        Fraction Mbc => new Fraction(v, u); Fraction Mae => new Fraction(-u, v); Fraction Cae => Ay - Mae * Ax; Fraction Mac => new Fraction(Cy - Ay, Cx - Ax); Fraction Mbd => new Fraction(Dy - by, Dx - bx);
        int Unit => u * u + v * v; int Area => whole * Math.Abs(high) * Unit;
        string LineBC { get { int s = v < 0 ? -1 : 1; return $"{Sum((s * v, "x"), (-s * u, "y"))} = {-s * u * Cy}"; } }

        Plane plane; Outline roof, old, bc, beam, square, square2, longer, across; readonly Outline[] diagonals = new Outline[2]; Spot a, b, c, d, e, k; readonly Prop[] poles = new Prop[4]; LabChoice view; Question corner, fourth, foot;
        double slide; bool sliding; const double Seconds = 1.6;

        public override string Id => "exam-analytical-parallelogram-roof";
        public override string Title => "A roof for the taxi rank";
        public override string Topic => MathsTopic.Analytical;
        public override string Aim => "The roof of a taxi rank is a parallelogram on the builder's plan. Find its corners, look at its diagonals, calculate its area, and turn it into a rectangle.";
        public override string[] Problem => new[]
        {
            "A taxi rank in Mthatha gets a flat roof. Seen from above, the roof ABCD is a parallelogram, with its corners in that order. On the plan, 1 unit is 1 m.",
            $"Two of the corners are `A{Point(Ax, Ay)}` and `B{Point(bx, by)}`. The equation of the line BC is `{LineBC}`, and C lies on the `y`-axis.",
            "A steel beam runs from A to the point E on the side BC, so that `AE perp BC`."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 3", "NSC May/June 2025 P2, question 3", "NSC May/June 2023 P2, question 3" };
        public override string Model => "The roof is level and has no thickness. A real roof slopes a little, so that the rain runs off.";
        public override string[] DataSheet => new[] { "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "`y - y_1 = m(x - x_1)`" };

        protected override void Build()
        {
            Choose(); Scene.Room = "AnalyticalRankYard";
            plane = new Plane(Scene, -9, 9, -5.5, 6.5, origin: new V3(0, High, 0), ground: true) { StepX = 1, StepY = 1 };
            roof = plane.Polygon(Rim, "60A5FA"); roof.Pixels = 4; roof.Alpha = 0.5; old = plane.Polygon("64748B", null, (Ax, Ay), (bx, by), (Cx, Cy), (Dx, Dy)); old.Dashed = true; old.Pixels = 2;
            bc = plane.Line(Side, (bx, by), (Cx, Cy)); bc.Pixels = 5.5; beam = plane.Line(Beam, (Ax, Ay), (Ex, Ey)); beam.Pixels = 5; square = plane.Line(Beam, AnalyticalTools.Corner(Ex, Ey, Ax - Ex, Ay - Ey, Cx - Ex, Cy - Ey, 0.45)); square.Pixels = 2.5;
            square2 = plane.Line(Two, AnalyticalTools.Corner(bx, by, Rx - bx, Ry - by, Cx - bx, Cy - by, 0.45)); square2.Pixels = 2.5; longer = plane.Line("64748B", Across(plane, Ax, Ay, u, v)); longer.Dashed = true; longer.Pixels = 2.5; across = plane.Line(Side, Across(plane, bx, by, u, v)); across.Dashed = true; across.Pixels = 2.5;
            diagonals[0] = plane.Line(One, (Ax, Ay), (Cx, Cy)); diagonals[1] = plane.Line(Two, (bx, by), (Dx, Dy));
            double mx = Kx.Value, my = Ky.Value; double Out(double x, double y) => Math.Atan2(y - my, x - mx) * 180 / Math.PI;
            a = plane.Spot(Ink, Ax, Ay, "A", Out(Ax, Ay)); b = plane.Spot(Ink, bx, by, $"`B{Point(bx, by)}`", Out(bx, by)); c = plane.Spot(Ink, Cx, Cy, "C", Out(Cx, Cy)); d = plane.Spot(Ink, Dx, Dy, "D", Out(Dx, Dy)); e = plane.Spot(Beam, Ex, Ey, "E", Math.Atan2(Ey - Ay, Ex - Ax) * 180 / Math.PI); k = plane.Spot(Side, Kx.Value, Ky.Value, "K", 90);
            for (int i = 0; i < 4; i++) { poles[i] = Scene.Add("AnalyticalPole"); poles[i]["Pole"].Scale = new V3(1, High, 1); }
            double l = Math.Sqrt(Unit), turn = -Math.Atan2(v, u) * 180 / Math.PI;
            foreach (int s in new[] { -1, 1 }) { double w = Math.Abs(high) * l * 0.24 * s; Scene.Add("AnalyticalTaxi", mx - v / l * w + u / l * 0.8 * s, 0, my + u / l * w + v / l * 0.8 * s).Turn = new V3(0, turn, 0); }

            view = Choice("view", "Look from", new[] { "The side", "Straight above" });
            Ask();
            Formula = () => $"`BC:` `{LineBC}`{Apart}`AE perp BC`";
            Hide(); Message = "Drag to look around. The axes lie at the height of the roof.";
        }

        void Choose()
        {
            do { u = Random.Next(-3, 4); v = Random.Next(-3, 4); whole = Random.Next(3, 8); step = Random.Next(1, whole); high = Random.Next(-5, 6); bx = -whole * u; by = Random.Next(-5, 7); } while (!Fits());
        }

        /// <summary>A roof of a sensible size that clearly leans over, with no upright diagonals and no corner on top of another point.</summary>
        bool Fits()
        {
            bool On(int x, int y) => Math.Abs(x) <= 8 && y >= -5 && y <= 6;
            if (u == 0 || v == 0 || high == 0 || Gcd(u, v) != 1 || Cy == 0 || !On(bx, by) || !On(Cx, Cy) || !On(Ax, Ay) || !On(Dx, Dy) || !On(Rx, Ry) || !On(Rx + whole * u, Ry + whole * v)) return false;
            double l = Math.Sqrt(Unit), wide = whole * l, deep = Math.Abs(high) * l, lean = step * l;
            return wide > 5 && wide < 11 && deep > 3.1 && deep < 7.5 && lean > 1.4 && wide - lean > 1.3 && Ax != Cx && Dx != bx && Ay != Cy && Dy != by && Mac != Mbd && Cae.Low <= 3 && 2 * step != whole
                && Far(Ex, Ey, Kx.Value, Ky.Value) > 1.2 && Far(Ax, Ay, Kx.Value, Ky.Value) > 2 && Far(bx, by, Kx.Value, Ky.Value) > 2 && Ax * Ay != 0 && Dx != 0;
        }

        void Hide()
        {
            foreach (var o in new Drawn[] { old, bc, square2, longer, across, diagonals[0], diagonals[1], k }) o.Visible = false; k.Name.Visible = false; beam.Visible = square.Visible = e.Visible = e.Name.Visible = true; plane.Grid = false; slide = 0; sliding = false;
            c.Name.Text = corner.Closed ? $"`C{Point(Cx, Cy)}`" : "C"; d.Name.Text = fourth.Closed ? $"`D{Point(Dx, Dy)}`" : "D"; e.Name.Text = foot.Closed ? $"`E{Point(Ex, Ey)}`" : "E"; Move();
        }
        Action Look(string say, Action also = null, bool grid = false) => () => { Hide(); view.Index = 1; plane.Grid = grid; also?.Invoke(); Message = say; };
        void NoBeam() { beam.Visible = square.Visible = e.Visible = e.Name.Visible = false; }
        void Diagonals() { diagonals[0].Visible = diagonals[1].Visible = k.Visible = k.Name.Visible = true; NoBeam(); }

        /// <summary>Puts the corners A and D, and the poles, where they are while the roof slides over.</summary>
        void Move()
        {
            double s = slide * step, ax = Ax - s * u, ay = Ay - s * v, dx = Dx - s * u, dy = Dy - s * v; roof.To((ax, ay), (bx, by), (Cx, Cy), (dx, dy)); a.To(ax, ay); d.To(dx, dy); bool there = slide > 0.999;
            a.Name.Text = there ? $"`A{Point(Rx, Ry)}`" : slide > 0 ? "A" : $"`A{Point(Ax, Ay)}`"; if (slide > 0) d.Name.Text = there ? $"`D{Point(Rx + whole * u, Ry + whole * v)}`" : "D"; square2.Visible = there;
            var at = new[] { (ax, ay), (bx, by), (Cx, Cy), (dx, dy) }; for (int i = 0; i < 4; i++) poles[i].At = new V3(at[i].Item1, 0, at[i].Item2);
        }

        protected override void Pose(double dt)
        {
            if (sliding && slide < 1) { slide = Math.Min(1, slide + dt / Seconds); Move(); }
            plane.Fill(56, 60);
            if (view.Index == 0) { Scene.Pitch = 38; Scene.Yaw = 12; Scene.Distance *= 1.1; Scene.Target += new V3(0, -0.8, 0); }
        }

        /// <summary>The point that the learner typed for an earlier question, if it was wrong and has whole coordinates.</summary>
        static (int x, int y)? Wrong(Question q)
        {
            if (!q.Closed || q.Got == q.Marks) return null; var part = q.Typed.Replace("−", "-").Trim().TrimStart('(').TrimEnd(')').Split(';'); if (part.Length != 2) return null;
            return Expr.TryValue(part[0], out double x) && Expr.TryValue(part[1], out double y) && Math.Abs(x) < 100 && Math.Abs(y) < 100 && x == Math.Round(x) && y == Math.Round(y) ? ((int)x, (int)y) : ((int, int)?)null;
        }
        static string P((int x, int y) p) => Point(p.x, p.y);

        void Ask()
        {
            string beamLine = Line(Mae, Cae); long ab2 = (long)(Ax - bx) * (Ax - bx) + (Ay - by) * (Ay - by), bc2 = (long)whole * whole * Unit, ae2 = (long)high * high * Unit; bool rhombus = ab2 == bc2;
            Questions.Add(corner = new Question
            {
                Number = "1.1", Concept = "Intercept of a line", Marks = 2, Level = 1, Ask = "Calculate the coordinates of C.", Reply = Reply.Point(Cx, Cy),
                Working = () => new[] { $"C lies on the `y`-axis, so `x = 0`: `{Sum((-Math.Sign(v) * u, "y"))} = {-Math.Sign(v) * u * Cy}`", $"`C{Point(Cx, Cy)}`" },
                Show = Look("C is where the red line cuts the y-axis. What is x there?", () => across.Visible = true), Prove = Look("C lies on the y-axis and on the line BC.", () => across.Visible = true, true)
            }.Known("swapped", Point(Cy, 0), "On the `y`-axis it is `x` that is 0.").Known("x-intercept", Point(-new Fraction(u * Cy, v), 0), "That is where the line cuts the `x`-axis. C lies on the `y`-axis.").Known("sign-of-intercept", Point(0, -Cy), "Check the sign when you divide."));

            Questions.Add(fourth = new Question
            {
                Number = "1.2", Concept = "Fourth corner of a parallelogram", Marks = 2, Level = 2, Ask = "Determine the coordinates of D.", Reply = Reply.Point(Dx, Dy),
                Follow = () => Wrong(corner) is (int, int) w ? Reply.Point(Ax + w.x - bx, Ay + w.y - by) : null,
                Working = () => new[] { $"From B to C: `x` changes by `{Cx - bx}` and `y` changes by `{Cy - by}`.", "From A to D the change is the same, because `AD || BC` and `AD = BC`.", $"`D({Ax} + {Sub(Cx - bx)} ; {Ay} + {Sub(Cy - by)}) = D{Point(Dx, Dy)}`" },
                Show = Look("AD and BC are parallel and equal. How do you get from B to C?", () => { bc.Visible = true; NoBeam(); }), Prove = Look("The step from A to D is the same as the step from B to C.", () => { bc.Visible = true; NoBeam(); }, true)
            }.Known("wrong-order", Point(Ax + bx - Cx, Ay + by - Cy), "That point gives the parallelogram ACBD. In ABCD, D is opposite B.").Known("wrong-order-2", Point(bx + Cx - Ax, by + Cy - Ay), "That point lies opposite A. In ABCD, D is opposite B.").Known("swapped", Point(Dy, Dx), "Write the `x`-coordinate first."));

            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Diagonals of a parallelogram", Marks = 2, Level = 2, Ask = "A lamp hangs at K, where the diagonals AC and BD cross. Calculate the coordinates of K.", Reply = Reply.Point(Kx, Ky),
                Follow = () => Wrong(corner) is (int, int) w ? Reply.Point(new Fraction(Ax + w.x, 2), new Fraction(Ay + w.y, 2)) : null,
                Working = () => new[] { "K is the midpoint of AC (diags of ∥m).", $"`K(({Ax} + {Sub(Cx)})/2 ; ({Ay} + {Sub(Cy)})/2) = K{Point(Kx, Ky)}`" },
                Show = Look("What do the diagonals of a parallelogram do to each other?", Diagonals), Prove = Look("K is halfway along AC, and also halfway along BD.", () => { Diagonals(); k.Name.Text = $"`K{Point(Kx, Ky)}`"; }, true)
            }.Known("subtracted", Point(new Fraction(Ax - Cx, 2), new Fraction(Ay - Cy, 2)), "For a midpoint you add the coordinates, and then divide by 2.").Known("forgot-half", Point(Ax + Cx, Ay + Cy), "Divide both sums by 2.").Known("midpoint-of-side", Point(new Fraction(bx + Cx, 2), new Fraction(by + Cy, 2)), "That is the midpoint of the side BC. Use a diagonal."));

            string no = "`!= -1`, so ABCD is not a rhombus", yes = "`= -1`, so ABCD is a rhombus", odd = "`!= -1`, so ABCD is not a parallelogram"; Gap Slope(Fraction m) => new Gap(new[] { m, -m, 1 / m, -1 / m }.Distinct().Select(f => $"`{f}`").ToArray()) { Help = "Divide the change in `y` by the change in `x`, in the same order." };
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Is it a rhombus?", Marks = 3, Level = 3, Ask = "Is the roof a rhombus? Complete the table.",
                Gaps = new Gaps { Rows = new[] { "`m_AC =` [0] | gradient", "`m_BD =` [1] | gradient", "`m_AC * m_BD` [2] | diags of rhombus" }, All = new[] { Slope(Mac), Slope(Mbd), new Gap(rhombus ? new[] { yes, no, odd } : new[] { no, yes, odd }) { Help = "Multiply the two gradients. The diagonals of every parallelogram bisect each other, but only a rhombus has diagonals that are perpendicular." } } },
                Why = rhombus ? "The product of the gradients is −1, so the diagonals cross at 90°. A parallelogram with perpendicular diagonals is a rhombus." : $"The product of the gradients is `{Mac * Mbd}`. The diagonals do not cross at 90°, so the sides of the roof are not all equal.",
                Show = Look("Look at the angle at K. When is it 90°?", Diagonals), Prove = Look(rhombus ? "The diagonals cross at 90°." : "The diagonals do not cross at 90°.", Diagonals, true)
            });

            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Equation of a perpendicular line", Marks = 4, Level = 2, Ask = "Determine the equation of the beam AE in the form `y = mx + c`.", Reply = Reply.Equation(beamLine, "y"),
                Working = () => new[] { $"`{LineBC}` gives `{Line(Mbc, Cy)}`, so `m_BC = {Mbc}`", $"`m_AE = {Mae}` (`AE perp BC`)", $"`{Ay} = {Sub(Mae)} * {Sub(Ax)} + c`, so `c = {Cae}`", $"`{beamLine}`" },
                Show = Look("First find the gradient of BC from its equation. The beam makes 90° with BC.", () => bc.Visible = true), Prove = Look("The beam goes through A, and the product of the two gradients is −1.", () => bc.Visible = true, true)
            }.Known("parallel-gradient", Line(Mbc, Ay - Mbc * Ax), "That line is parallel to BC. The product of the gradients of perpendicular lines is `-1`.").Known("only-upside-down", Line(-Mae, Ay + Mae * Ax), "Turn the gradient upside down and also change its sign.").Known("sign-of-c", Line(Mae, -Cae), "The gradient is right. Substitute A again to find `c`.")
             .Known("through-b", Line(Mae, by - Mae * bx), "The gradient is right, but the beam goes through A, not through B."));

            Questions.Add(foot = new Question
            {
                Number = "1.6", Concept = "Where two lines meet", Marks = 3, Level = 3, Ask = "Calculate the coordinates of E.", Reply = Reply.Point(Ex, Ey),
                Working = () => new[] { $"`{Sum((Mbc, "x"), (Cy, ""))} = {Sum((Mae, "x"), (Cae, ""))}`", $"`x = {Ex}`", $"`y = {Ey}`, so `E{Point(Ex, Ey)}`" },
                Show = Look("E lies on BC and on the beam. So its coordinates make both equations true.", () => across.Visible = bc.Visible = true), Prove = Look("E is the only point that lies on both lines.", () => across.Visible = bc.Visible = true, true)
            }.Known("midpoint-for-foot", Point(new Fraction(bx + Cx, 2), new Fraction(by + Cy, 2)), "That is the midpoint of BC. The beam does not end there. Solve the equations of BC and AE together.").Known("swapped", Point(Ey, Ex), "Write the `x`-coordinate first."));

            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Area of a parallelogram", Marks = 4, Level = 3, Unit = "m²", Ask = "Calculate the area of the roof ABCD.", Reply = Reply.Exact($"{Area}"),
                Follow = () => Wrong(foot) is (int, int) w && (w.x != Ax || w.y != Ay) ? Reply.Exact(Root(bc2 * ((long)(w.x - Ax) * (w.x - Ax) + (w.y - Ay) * (w.y - Ay)))) : null,
                Working = () => new[] { $"`BC = sqrt({Sub(Cx - bx)}^2 + {Sub(Cy - by)}^2) = {Root(bc2)}`", $"`AE = sqrt({Sub(Ex - Ax)}^2 + {Sub(Ey - Ay)}^2) = {Root(ae2)}`", "Area = base × perpendicular height = `BC * AE`", $"Area `= {Root(bc2)} * {Root(ae2)} = {Area}` m²" },
                Show = Look("Use BC as the base. Which line in the plan is the height?", () => bc.Visible = true), Prove = Look("The base is red, and the beam is the perpendicular height.", () => bc.Visible = true, true)
            }.Known("half", $"{new Fraction(Area, 2)}", "That is the area of triangle ABC. A diagonal cuts the parallelogram into two such triangles.").Known("side-times-side", Root(ab2 * bc2), "AB is not perpendicular to BC. Use the perpendicular height."));

            Questions.Add(new Question
            {
                Number = "1.8", Concept = "From parallelogram to rectangle", Marks = 3, Level = 4, Ask = "The builder changes the plan. B and C stay where they are, and A and D move along the line AD until ABCD is a rectangle. Calculate the new coordinates of A.", Reply = Reply.Point(Rx, Ry),
                Follow = () => Wrong(foot) is (int, int) w ? Reply.Point(bx + Ax - w.x, by + Ay - w.y) : null,
                Working = () => new[] { "In the rectangle `AB perp BC`. The beam is also perpendicular to BC, so the new side BA is parallel to EA and just as long.", $"From E to the old A: `x` changes by `{Ax - Ex}` and `y` changes by `{Ay - Ey}`.", $"From `B{Point(bx, by)}` the same step gives `A{Point(Rx, Ry)}`." },
                Show = Look("A slides along the dashed line. How large must the angle at B become? Compare the new side BA with the beam.", () => longer.Visible = bc.Visible = true),
                Prove = Look($"The roof slides over until the angle at B is 90°. The base and the height stay the same, so the area is still {Area} m².", () => { NoBeam(); old.Visible = longer.Visible = true; sliding = true; }, true)
            }.Known("moved-to-foot", Point(Ex, Ey), "That is E, on the side BC. A must stay on the line AD.").Known("wrong-way", Point(Ax + step * u, Ay + step * v), "The distance is right, but A moved the wrong way. Make a sketch: the angle at B must be 90°.").Known("corner-d", Point(Rx + whole * u, Ry + whole * v), "That is the new place of D. The question asks for A.")
             .Known("sign-of-step", Point(2 * bx - Rx, 2 * by - Ry), "That point lies on the other side of BC. A must stay on the line AD."));
        }
    }
}
