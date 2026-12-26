using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.AnalyticalTools;

namespace Quest.Lab
{
    /// <summary>
    /// A truck with a sliding boom repairs street lights. The boom is a line through the origin: its angle of inclination and
    /// its gradient belong together, m = tan θ. 1 unit is 1 m, and the x-axis is at the height of the pin on which the boom turns.
    /// </summary>
    public class BoomInclination : MathsActivity
    {
        const double Ground = -1.7, Short = 3.3; const string Red = "DC2626", Blue = "1D4ED8", Amber = "B45309", Cable = "0F172A";
        Plane plane; LabSlider theta; Handle grip; Prop truck, boom, basket; readonly Prop[] lamps = new Prop[3]; readonly Spot[] ends = new Spot[3]; readonly Shape[] shine = new Shape[3];
        Outline aim, run, rise, arc, arc2, cable, cable2, corner; Name angle, angle2; readonly (int x, int y)[] at = new (int, int)[3];
        int round; bool atRounds = true, open = true, free = true, moving; double length = Short, wait; readonly HashSet<int> reached = new HashSet<int>(), kept = new HashSet<int>(); double pause;

        public override string Id => "inclination-boom";
        public override string Title => "Reach the street lights";
        public override string Topic => MathsTopic.Analytical;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Turn the boom of a truck to the right angle, so that it reaches broken street lights. Find out why `m = tan theta`: how the gradient and the angle of inclination belong together.";
        public override string[] Method => new[]
        {
            "The boom turns about O. Read the coordinates of the lamp, and work out the gradient from O to the lamp.",
            "Find the angle on your calculator, and round it to a whole number of degrees. Turn the boom with the red grip or the slider.",
            "Press Reach out. The boom slides out in a straight line. Does the worker reach the lamp?",
            "Record each lamp. The third time the gauge for `tan theta` is broken, so you must calculate."
        };
        public override string Model => "A real boom bends a little, and it lifts the basket slowly. The angles are whole degrees here, so the basket may stop a few centimetres from the lamp.";
        public override string[] DataSheet => new[] { "`m = tan theta`", "`m = (y_2 - y_1)/(x_2 - x_1)`", "The angle of inclination `theta` starts at the positive `x`-axis and turns to the left: `0° <= theta <= 180°`." };

        protected override void Build()
        {
            Scene.Room = "AnalyticalStreet"; truck = Scene.Add("AnalyticalTruck"); boom = Scene.Add("AnalyticalBoom"); basket = Scene.Add("AnalyticalBasket");
            plane = new Plane(Scene, -8, 8, Ground, 8.4) { StepX = 1, StepY = 1, BoardAlpha = 0.42, NameX = "`x` (m)", NameY = "`y` (m)" };
            aim = plane.Line(Red); aim.Dashed = true; aim.Pixels = 2.5; run = plane.Line(Blue); rise = plane.Line(Amber); run.Dashed = rise.Dashed = true; run.Pixels = rise.Pixels = 3;
            cable = plane.Line(Cable); cable2 = plane.Line(Cable); arc = plane.Line(Red); arc2 = plane.Line("7C3AED"); arc.Pixels = arc2.Pixels = 3.5; corner = plane.Line(Red); corner.Pixels = 2.5;
            angle = plane.Name("`theta`", 0, 0, 30, Red); angle.Pixels = 18; angle2 = plane.Name("`theta_2`", 0, 0, 30, "7C3AED"); angle2.Pixels = 18;
            for (int i = 0; i < 3; i++) { lamps[i] = Scene.Add("AnalyticalLamp"); ends[i] = plane.Spot("0F172A", 0, 0, "A", 90); shine[i] = Scene.Shape("FDE68A", 0.4, true).Ball(0.62, 18); }

            theta = Slider("theta", "Angle of the boom `theta`", 0, 180, 1, 20, "", () => { if (length > Short + 0.05) Back(); }); theta.Format = v => $"{Num(v)}°"; theta.Visible = () => free;
            Button("reach", "Reach out", () => { moving = true; wait = 0; }, true).Visible = () => atRounds && !reached.Contains(round);
            Button("next", "Next lamp", () => { round = Math.Min(2, round + 1); Work(); }, true).Visible = () => atRounds && round < 2 && kept.Contains(round);
            Button("back", "Back to the lamps", Work, true).Visible = () => !atRounds;
            grip = plane.Grip("end", "end of the boom", 0, 0, (x, y) => theta.Set(y <= 0 ? (x > 0 ? 0 : 180) : Math.Atan2(y, x) * 180 / Math.PI), 0, Red);
            Read("Angle `theta`", () => free ? $"{Num(theta.Value)}°" : "?"); Read("Gradient `m = tan theta`", () => !free || !open ? "?" : theta.Value == 90 ? "not defined" : Fixed(Tan, 2));
            Formula = () => !free ? "`m = tan theta`" : theta.Value == 90 ? $"`tan 90°` is not defined" : $"`m = tan {Num(theta.Value)}° {(open ? $"= {Fixed(Tan, 2)}" : "= ?")}`";
            Table.Columns = new[] { new Column("Lamp"), new Column("Gradient `m`"), new Column("Calculator: `tan^-1(m)`"), new Column("Angle `theta`") };
            Choose(); Ask(); Work();
        }

        double Rad => theta.Value * Math.PI / 180;
        double Tan => theta.Value == 0 || theta.Value == 180 ? 0 : Math.Tan(Rad);
        double Want(int i) => Inclination(at[i].x, at[i].y);
        double Reach(int i) => Far(0, 0, at[i].x, at[i].y);
        bool Aimed => Math.Abs(theta.Value - Want(round)) <= 0.5 + 1e-9;

        void Choose()
        {
            for (int i = 0; i < 3; i++)
                do at[i] = (Random.Next(3, 8) * (i == 0 ? 1 : -1), Random.Next(2, 8));
                while (Reach(i) < 5 || Reach(i) > 9 || Math.Abs(at[i].x) == at[i].y || i == 2 && Math.Abs(Want(2) - Want(1)) < 12);
        }

        // ---- the scene
        void Clear()
        {
            foreach (var l in new[] { aim, run, rise, arc, arc2, cable, cable2, corner }) l.Visible = false; angle.Visible = angle2.Visible = false; grip.Visible = free = false; angle.Text = "`theta`";
            truck.Visible = boom.Visible = basket.Visible = false; for (int i = 0; i < 3; i++) { lamps[i].Visible = ends[i].Visible = shine[i].Visible = false; }
        }
        void Lamp(int i, string name, double x, double y, bool on)
        {
            var p = lamps[i]; p.Visible = ends[i].Visible = true; p.At = new V3(x, y, 0.05); p["Pole"].Scale = new V3(1, y - Ground, 1); p["Foot"].Move = new V3(0, Ground - y, 0); ends[i].To(x, y); ends[i].Name.Text = $"`{name}{Point(x, y)}`"; ends[i].Name.Side = x < 0 ? 150 : 30; Light(i, on);
        }
        void Light(int i, bool on) { lamps[i]["Glass"].Colour = on ? "FDE047" : "8B95A3"; lamps[i]["Glass"].Glow = on ? 1 : 0.1; shine[i].Visible = on; shine[i].At = lamps[i].At + new V3(0, 0.05, 0.1); }
        void Boom(double degrees, bool canMove) { truck.Visible = boom.Visible = basket.Visible = true; free = grip.Visible = canMove; theta.Value = degrees; length = Short; moving = false; pause = 0; }
        void Back() { moving = false; pause = 0; length = Short; }

        void Work()
        {
            Clear(); atRounds = true; open = round < 2; var (x, y) = at[round]; bool done = reached.Contains(round);
            Boom(done ? Math.Round(Want(round)) : round == 0 ? 70 : 60, true); if (done) length = Reach(round); Lamp(round, "ABC".Substring(round, 1), x, y, done);
            Message = done ? "This lamp works again." : round == 0 ? $"Lamp A is broken. What is the gradient from O to `A{Point(x, y)}`? Turn the boom until `tan theta` has that value." : round == 1 ? $"Lamp B is on the other side, so the gradient of OB is negative. Which angle does the boom need now?" : $"The gauge for `tan theta` is broken. Calculate the angle for `C{Point(x, y)}`, set it, and reach out.";
        }

        protected override void Tick(double dt)
        {
            plane.Fill(66, 58);
            if (moving && atRounds)
            {
                double to = Reach(round); length = Math.Min(to, length + dt * 3.4);
                if (length >= to - 1e-9)
                {
                    moving = false; double off = length * Math.Sin(Rad) - at[round].y, gap = 2 * length * Math.Sin(Math.Abs(theta.Value - Want(round)) * Math.PI / 360);
                    if (Aimed) { reached.Add(round); Light(round, true); Message = "The worker reaches the lamp, and it works again. Record it."; }
                    else { pause = 1.6; Message = $"The basket stops {Quest.Text.Num(gap, 1)} m from the lamp. " + (Math.Abs(theta.Value - Want(round)) > 60 ? "It is on the wrong side. Look where the angle starts." : theta.Value < Want(round) ? "The angle is too small." : "The angle is too large."); }
                }
            }
            else if (pause > 0) { pause -= dt; if (pause <= 0) wait = 1; }
            else if (wait > 0) { length = Math.Max(Short, length - dt * 5); if (length <= Short) wait = 0; }

            double tx = length * Math.Cos(Rad), ty = length * Math.Sin(Rad);
            boom.Turn = new V3(0, 0, theta.Value); boom["Tip"].Move = new V3(length - 3.1, 0, 0); boom["Mid"].Move = new V3((length - 3.1) / 2, 0, 0); basket.At = new V3(tx, ty, -0.12);
            if (!boom.Visible) return; plane.Put(grip, tx, ty);
            bool good = atRounds && reached.Contains(round);
            if (free) { aim.Visible = round == 0 || good || !atRounds; aim.Points = Across(plane, 0, 0, Math.Cos(Rad), Math.Sin(Rad)); aim.Colour = good ? "047857" : Red; }
            if (free) { run.To((0, 0), (tx, 0)); rise.To((tx, 0), (tx, ty)); run.Visible = rise.Visible = theta.Value != 90; }
            Arc(arc, angle, 0, 0, 1.5, 0, theta.Value); if (!free) angle.Visible = arc.Visible = shownAngle;
        }
        bool shownAngle;

        static void Arc(Outline l, Name n, double x, double y, double r, double from, double to)
        { l.Points = to - from < 1 ? new (double, double)[0] : Plane.Round(x, y, r, from, to); l.Visible = n.Visible = to - from >= 1; double m = (from + to) / 2; n.To(x + r * Math.Cos(m * Math.PI / 180), y + r * Math.Sin(m * Math.PI / 180)); n.Side = m; }

        protected override Cell[] Measure()
        {
            if (!atRounds) { Message = "Press Back to the lamps first."; return null; }
            if (!reached.Contains(round)) { Message = "The lamp is still broken. Set the angle and press Reach out."; return null; }
            if (!kept.Add(round)) { Message = "This lamp is recorded already."; return null; }
            Message = round < 2 ? "Recorded. Press Next lamp." : "All the lamps work. Compare the last two columns of your table, and go to the questions.";
            var m = new Fraction(at[round].y, at[round].x); return new Cell[] { "ABC".Substring(round, 1), $"`{m}`", $"{Num(Math.Atan(m.Value) * 180 / Math.PI, 1)}°".Replace("-", "−"), $"{Num(theta.Value)}°" };
        }

        // ---- the questions
        Action Look(string say, Action set) => () => { Clear(); atRounds = false; open = true; shownAngle = false; set(); Message = say; };

        void Ask()
        {
            int x, y; do { x = Random.Next(3, 8); y = Random.Next(2, 8); } while (x == y || Far(0, 0, x, y) < 5 || Far(0, 0, x, y) > 9 || (x, y) == at[0]); double t = Inclination(x, y); var m = new Fraction(y, x); int fx = x, fy = y;
            Questions.Add(new Question
            {
                Concept = "Angle from a gradient", Marks = 2, Level = 1, Unit = "°", Ask = $"The boom must point from O to a lamp at `P{Point(x, y)}`. Calculate its angle of inclination. Round your answer to ONE decimal place.",
                Reply = Reply.Rounded(t, 1), Working = () => new[] { $"`tan theta = m = {m}`", $"`theta = {Fixed(t, 1)}°`" },
                Show = Look("tan θ is the gradient of the line OP: rise over run.", () => { Lamp(0, "P", fx, fy, false); Boom(90, false); run.To((0, 0), (fx, 0)); rise.To((fx, 0), (fx, fy)); run.Visible = rise.Visible = true; }),
                Prove = Look("At this angle the boom points at the lamp.", () => { Lamp(0, "P", fx, fy, true); Boom(t, false); length = Far(0, 0, fx, fy); shownAngle = true; run.To((0, 0), (fx, 0)); rise.To((fx, 0), (fx, fy)); run.Visible = rise.Visible = true; })
            }.Known("run-over-rise", Fixed(90 - t, 1), "Gradient is the change in `y` divided by the change in `x`. You turned it over."));

            int px, py, qx, qy; do { px = Random.Next(-7, -1); py = Random.Next(4, 8); qx = Random.Next(2, 8); qy = Random.Next(1, 5); } while (py - qy < 2 || qx - px == py - qy || Far(px, py, qx, qy) < 6); var m2 = new Fraction(qy - py, qx - px); double t2 = Inclination(qx - px, qy - py);
            double cross = px - py / m2.Value; bool seen = cross < 6.4;
            void Line2(bool on) { Lamp(1, "P", px, py, on); Lamp(2, "Q", qx, qy, on); cable.To((px, py), (qx, qy)); cable.Visible = true; }
            Questions.Add(new Question
            {
                Concept = "Angle when the gradient is negative", Marks = 3, Level = 2, Unit = "°", Ask = $"A straight cable joins `P{Point(px, py)}` and `Q{Point(qx, qy)}`. Calculate the angle of inclination of PQ. Round your answer to ONE decimal place.",
                Reply = Reply.Rounded(t2, 1), Working = () => new[] { $"`m_PQ = ({qy} - {py})/({qx} - {Sub(px)}) = {m2}`", $"The reference angle is `tan^-1({-m2}) = {Fixed(180 - t2, 1)}°`.", $"`theta = 180° - {Fixed(180 - t2, 1)}° = {Fixed(t2, 1)}°`" },
                Show = Look("The cable goes down from left to right. Is its angle of inclination smaller or larger than 90°?", () => Line2(false)),
                Prove = Look("The angle starts at the positive x-axis and turns to the left, up to the line.", () => { Line2(true); aim.Colour = Red; aim.Points = Across(plane, px, py, qx - px, qy - py); aim.Visible = true; if (seen) Arc(arc, angle, cross, 0, 1.3, 0, t2); else { run.To((qx, qy), (Math.Min(8, qx + 2.4), qy)); run.Visible = true; Arc(arc, angle, qx, qy, 1.0, 0, t2); } })
            }.Known("negative-angle", Fixed(t2 - 180, 1), "Your calculator gives an angle below the `x`-axis. An angle of inclination lies between 0° and 180°, so add 180°.").Known("reference-only", Fixed(180 - t2, 1), "That is the sharp angle with the `x`-axis. A line that goes down has an angle larger than 90°.").Known("run-over-rise", Fixed(270 - t2, 1), "You turned the gradient over. Use the change in `y` divided by the change in `x`."));

            var (deg, exact) = new[] { (30, "sqrt(3)/3"), (60, "sqrt(3)"), (120, "-sqrt(3)"), (135, "-1"), (150, "-sqrt(3)/3") }[Random.Next(5)]; string flip = exact[0] == '-' ? exact.Substring(1) : "-" + exact;
            Questions.Add(new Question
            {
                Concept = "Gradient from a special angle", Marks = 2, Level = 2, Ask = $"The boom has an angle of inclination of {deg}°. Without a calculator, determine the gradient of the boom. Leave your answer in surd form if necessary.",
                Reply = Reply.Exact(exact), Working = () => new[] { $"`m = tan {deg}°`" + (deg > 90 ? $" `= -tan {180 - deg}°`" : ""), $"`= {exact}`" },
                Show = Look(deg < 90 ? "Does the boom go up or down from left to right? Use the special triangle." : "On which side does the boom lean? So what is the sign of the gradient?", () => { Boom(deg, false); shownAngle = true; }),
                Prove = Look("The rise divided by the run gives the same gradient.", () => { Boom(deg, true); open = true; })
            }.Known("sign", flip, "Look at the picture: does the line go up or down from left to right?").Known("other-special-angle", deg == 30 ? "sqrt(3)" : deg == 60 ? "sqrt(3)/3" : deg == 120 ? "-sqrt(3)/3" : deg == 150 ? "-sqrt(3)" : "-sqrt(3)", "You used the wrong special angle. Draw the triangle with 30°, 60° and 90°."));

            Questions.Add(new Question
            {
                Concept = "What happens at 90°", Marks = 1, Level = 1, Uses = new[] { "theta" }, Ask = "The boom turns from 80° to 100°. What happens to its gradient?",
                Options = new[] { "It becomes very large, is not defined at 90°, and is negative after that", "It becomes very large, and stays positive after 90°", "It becomes smaller, is 0 at 90°, and is negative after that", "It grows from 80 to 100" },
                Why = "Near 90° the run is almost 0. At 90° you would divide by 0, so an upright line has no gradient.",
                Slips = { new Slip { Option = 2, Code = "zero-gradient", Help = "Which line has a gradient of 0: a level line or an upright line?" }, new Slip { Option = 3, Code = "angle-for-gradient", Help = "The gradient is `tan theta`, not `theta`." } },
                Show = Look("Move the slider slowly from 80° to 100°, and watch the gradient.", () => Boom(80, true))
            });

            // Two lines from one point: the angle between them is the difference of the inclinations.
            int ax, ay, bx, by, cx, cy; double t3, t4; do { ax = Random.Next(-3, 4); ay = Random.Next(0, 2); bx = Random.Next(2, 8); by = Random.Next(2, 8); cx = Random.Next(-7, 3); cy = Random.Next(3, 8); t3 = Inclination(bx - ax, by - ay); t4 = Inclination(cx - ax, cy - ay); } while (bx - ax < 3 || by <= ay + 1 || cx - ax > -1 || cy < ay + 2 || Far(ax, ay, bx, by) < 4.2 || Far(ax, ay, cx, cy) < 4.2 || t4 - t3 > 125 || t4 - t3 < 35 || Math.Abs(t4 - t3 - 90) < 2 || bx - ax == by - ay || ax - cx == cy - ay);
            var m3 = new Fraction(by - ay, bx - ax); var m4 = new Fraction(cy - ay, cx - ax); double between = t4 - t3; double at0 = ax - ay / m3.Value;
            void Two(bool on) { Lamp(1, "B", bx, by, on); Lamp(2, "C", cx, cy, on); ends[0].Visible = true; ends[0].To(ax, ay); ends[0].Name.Text = $"`A{Point(ax, ay)}`"; ends[0].Name.Side = 290; cable.To((ax, ay), (bx, by)); cable2.To((ax, ay), (cx, cy)); cable.Visible = cable2.Visible = true; }
            Questions.Add(new Question
            {
                Concept = "Angle between two lines", Marks = 4, Level = 3, Unit = "°", Ask = $"Two cables are fixed at `A{Point(ax, ay)}`. They go to `B{Point(bx, by)}` and `C{Point(cx, cy)}`. Calculate the size of `B hat(A) C`. Round your answer to ONE decimal place.",
                Reply = Reply.Rounded(between, 1), Working = () => new[] { $"`m_AB = {m3}`, so the inclination of AB is {Fixed(t3, 1)}°", $"`m_AC = {m4}`", $"The inclination of AC is `180° - {Fixed(180 - t4, 1)}° = {Fixed(t4, 1)}°`", $"`B hat(A) C = {Fixed(t4, 1)}° - {Fixed(t3, 1)}° = {Fixed(between, 1)}°`" + (Math.Abs(Math.Round(t4, 1) - Math.Round(t3, 1) - Math.Round(between, 1)) > 0.05 ? " (with all the digits in the calculator)" : "") },
                Show = Look("Think of the boom at A: it points at B, and then it turns to C. Through which angle does it turn?", () => Two(false)),
                Prove = Look("The large angle less the small angle is the angle between the cables.", () => { Two(true); run.To((ax, ay), (8, ay)); run.Visible = true; Arc(arc, angle, ax, ay, 1.3, 0, t3); angle.Text = "`theta_1`"; Arc(arc2, angle2, ax, ay, 2.1, 0, t4); })
            }.Known("forgot-180", Fixed(Math.Abs(t4 - 180 - t3), 1), "One of the cables has a negative gradient. First change its angle to one between 0° and 180°.").Known("added", Fixed(t3 + t4, 1), "Both angles start at the positive `x`-axis. Is the angle between the cables their sum or their difference?").Known("one-line-only", Fixed(t4, 1), "That is the inclination of AC. Now use the inclination of AB too."));

            var g = new[] { new Fraction(3, 4), new Fraction(-3, 4), new Fraction(1, 2), new Fraction(-1, 2), new Fraction(2, 3), new Fraction(-2, 3), new Fraction(1, 3), new Fraction(-1, 3), new Fraction(2, 5), new Fraction(-2, 5) }[Random.Next(10)]; int up = Random.Next(5, 7); double right = Inclination(-g.Value, 1), own = Inclination(1, g.Value); bool ready = false;
            void Wall(double start, bool can) { Boom(start, can); cable.Points = Across(plane, 0, up, 1, g.Value); cable.Visible = true; }
            string wire = AnalyticalTools.Line(g, up);
            Questions.Add(new Question
            {
                Concept = "A line at a right angle", Marks = 2, Level = 3, Uses = new[] { "theta" }, Ask = $"A cable hangs along the line `{wire}`. Turn the boom so that it is perpendicular to the cable. Work out the angle to the nearest degree. Press Show me first.",
                Check = () => !ready || atRounds || !cable.Visible || !free ? Verdict.Unread("Press Show me in the scene first, and then turn the boom.") : Math.Abs(theta.Value - right) <= 0.6 ? Verdict.Right() : Math.Abs(theta.Value - own) <= 0.6 ? Verdict.Wrong("parallel", "Now the boom is parallel to the cable. Perpendicular lines have gradients with a product of −1.") : Math.Abs(theta.Value - (180 - right)) <= 0.6 ? Verdict.Wrong("sign-of-perpendicular", "You turned the gradient over, but its sign must change too.", 0.5) : Math.Abs(theta.Value - right) <= 4 ? Verdict.Wrong("nearly", "You are close. Don't guess: find the gradient, and use your calculator.", 0.5) : Verdict.Wrong("not-perpendicular", "What is the gradient of the cable? And of a line that is perpendicular to it?"),
                Solve = () => { Look("", () => Wall(Math.Round(right), true))(); ready = true; }, Why = $"The gradient of the cable is `{g}`, so the boom needs `m = {-1 / g}`. `tan theta = {-1 / g}` gives `theta = {Fixed(right, 1)}°`.",
                Show = () => { Look("Turn the boom with the red grip or the slider.", () => Wall(own < 90 ? 60 : 120, true))(); ready = true; },
                Prove = Look("The boom meets the line of the cable at 90°.", () => { Wall(right, false); shownAngle = true; double k = up / (-1 / g.Value - g.Value); aim.Points = Across(plane, 0, 0, Math.Cos(Rad), Math.Sin(Rad)); aim.Visible = true; corner.Points = Corner(k, -k / g.Value, -Math.Cos(Rad), -Math.Sin(Rad), 1, g.Value, 0.5); corner.Visible = true; })
            });
        }
    }
}
