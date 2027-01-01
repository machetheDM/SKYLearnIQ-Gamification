using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, analytical geometry: distance, midpoint and gradient, and what gradients say about collinear, parallel and
    /// perpendicular lines. A farm map lies on the ground with a grid of 1 unit = 100 m. The learner moves a new post P to the place that
    /// each job needs: the midpoint of a pipe, a point on the same straight pipe, or the end of a pipe at right angles to another one.
    /// </summary>
    public class FarmPipes : MathsActivity, IGrade10
    {
        enum Job { Middle, Straight, Square }
        class Round { public Job Job; public int Ax, Ay, Bx, By, Px, Py; }
        Round[] rounds; int round; bool asked; Round shown;
        Plane plane; Spot a, b, p; Outline pipe, branch; Handle grip;
        LabSlider px, py;

        public override string Id => "farm-pipes";
        public override string Title => "Pipes on the farm";
        public override string Topic => "Analytical geometry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Place new posts for water pipes on a farm map, and use the distance, the midpoint and the gradient to check that each post is in the right place.";
        public override string[] Method => new[]
        {
            "A pipe runs from the tank A to the trough B. The map has a grid, and 1 unit on the map is 100 m.",
            "Each job needs a new post P. Drag P, or use the sliders, until it stands where the job says.",
            "The readings show the lengths AP and PB, and the gradients of AB and BP. Use them to check your post. Then record it.",
            "Three jobs make the round. Then answer the questions."
        };
        public override string Model => "The pipes are straight lines between the centres of the posts. Real pipes go around rocks and trees.";
        public override string[] DataSheet => new[] { "Distance: `d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "Midpoint: `M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "Gradient: `m = (y_2 - y_1)/(x_2 - x_1)`", "Parallel lines: `m_1 = m_2`. Perpendicular lines: `m_1 * m_2 = -1`." };

        static Fraction Slope(int x1, int y1, int x2, int y2) => new Fraction(y2 - y1, x2 - x1);
        static string At(int x, int y) => $"({x} ; {y})";

        protected override void Build()
        {
            Scene.Room = "AnalyticalTown";
            plane = new Plane(Scene, -8, 8, -5, 6, ground: true) { StepX = 1, StepY = 1 };
            pipe = plane.Line("2563EB"); pipe.Pixels = 5; branch = plane.Line("DC2626"); branch.Pixels = 4; branch.Dashed = true;
            a = plane.Spot("2563EB", 0, 0, "A", 135); b = plane.Spot("2563EB", 0, 0, "B", 45); p = plane.Spot("DC2626", 0, 0, "P", 315);
            px = Slider("px", "`x` of P", -8, 8, 1, 0); py = Slider("py", "`y` of P", -5, 6, 1, 0); px.Visible = py.Visible = () => !asked;
            grip = plane.Grip("p", "the post P", 0, 0, (x, y) => { px.Set(x); py.Set(y); }, 1, "DC2626"); grip.Enabled = () => !asked;
            Button("back", "Back to the jobs", () => { asked = false; shown = null; Clue(); }, true).Visible = () => asked;

            rounds = new[] { Make(Job.Middle), Make(Job.Straight), Make(Job.Square) };
            Formula = () => $"`A{At(Now.Ax, Now.Ay)}`, `B{At(Now.Bx, Now.By)}`, `P{At((int)px.Value, (int)py.Value)}`";
            Read("AP ; PB", () => { double x = px.Value, y = py.Value, ap = Math.Sqrt((x - Now.Ax) * (x - Now.Ax) + (y - Now.Ay) * (y - Now.Ay)), pb = Math.Sqrt((x - Now.Bx) * (x - Now.Bx) + (y - Now.By) * (y - Now.By)); return $"{Fixed(ap, 2)} ; {Fixed(pb, 2)}"; });
            Read("`m_(AB)`", () => $"`{Slope(Now.Ax, Now.Ay, Now.Bx, Now.By)}`");
            Read("`m_(BP)`", () => (int)px.Value == Now.Bx ? "undefined" : $"`{Slope(Now.Bx, Now.By, (int)px.Value, (int)py.Value)}`");
            Table.Columns = new[] { new Column("Job"), new Column("`A`"), new Column("`B`"), new Column("`P`"), new Column("Check") }; Table.Needed = 3; Table.MaxRows = 3;
            Clue(); Ask();
        }

        Round Now => asked && shown != null ? shown : rounds[Math.Min(round, 2)];
        /// <summary>A pipe AB with a gradient that is not 0 and not undefined, and the place of P that the job needs, all on the map.</summary>
        Round Make(Job job)
        {
            while (true)
            {
                var r = new Round { Job = job }; int dx = (Random.Next(2) * 2 - 1) * (2 + Random.Next(3)), dy = (Random.Next(2) * 2 - 1) * (1 + Random.Next(3));
                if (job == Job.Middle) { dx *= 2; dy *= 2; } else if (Math.Abs(dx) == Math.Abs(dy)) continue;
                r.Ax = Random.Next(17) - 8; r.Ay = Random.Next(12) - 5; r.Bx = r.Ax + dx; r.By = r.Ay + dy;
                if (job == Job.Middle) { r.Px = r.Ax + dx / 2; r.Py = r.Ay + dy / 2; }
                else if (job == Job.Straight) { r.Px = r.Bx + dx; r.Py = r.By + dy; }
                else { int k = Random.Next(2) * 2 - 1; r.Px = r.Bx - k * dy; r.Py = r.By + k * dx; }
                bool In(int x, int y) => x >= -7 && x <= 7 && y >= -4 && y <= 5;
                if (In(r.Ax, r.Ay) && In(r.Bx, r.By) && In(r.Px, r.Py)) return r;
            }
        }

        static readonly string[] Jobs = { "Midpoint", "Straight on", "At 90°" };
        void Clue()
        {
            if (round > 2) { Message = "All three jobs are recorded. Then answer the questions."; return; }
            var r = Now; Message = $"Job {round + 1} of 3: " + (r.Job == Job.Middle ? "put the post P at the midpoint of the pipe AB."
                : r.Job == Job.Straight ? $"the pipe goes on in a straight line from B. Put P on that line, where `x = {r.Px}`."
                : $"a pipe from B must make 90° with AB. Put P on that pipe, where `x = {r.Px}`.");
        }

        bool Right(Round r) => (int)px.Value == r.Px && (int)py.Value == r.Py;

        protected override Cell[] Measure()
        {
            if (asked) { Message = "Go back to the jobs first."; return null; }
            if (round > 2) { Clue(); return null; }
            var r = Now; int x = (int)px.Value, y = (int)py.Value;
            if (!Right(r))
            {
                if (r.Job == Job.Middle) Message = $"P is not halfway. The midpoint is at the middle of each coordinate: `x = ({r.Ax} + {r.Bx})/2`.";
                else if (x != r.Px) Message = $"The job says `x = {r.Px}`. Move P there first.";
                else Message = r.Job == Job.Straight ? $"A straight pipe keeps its gradient. `m_(AB) = {Slope(r.Ax, r.Ay, r.Bx, r.By)}`, but `m_(BP) = {Slope(r.Bx, r.By, x, y)}`." : $"At 90°, `m_(AB) * m_(BP) = -1`. Here it is `{Slope(r.Ax, r.Ay, r.Bx, r.By) * Slope(r.Bx, r.By, x, y)}`.";
                return null;
            }
            string check = r.Job == Job.Middle ? "midpoint" : r.Job == Job.Straight ? "m(AB) = m(BP)" : "m(AB) × m(BP) = −1";
            var row = new Cell[] { Jobs[(int)r.Job], At(r.Ax, r.Ay), At(r.Bx, r.By), At(x, y), check }; round++; Clue(); Message = "Recorded. " + Message; return row;
        }

        protected override void Tick(double dt)
        {
            plane.Fill(64, 62); var r = Now; int x = (int)px.Value, y = (int)py.Value;
            a.To(r.Ax, r.Ay); b.To(r.Bx, r.By); p.To(x, y); plane.Put(grip, x, y);
            pipe.To((r.Ax, r.Ay), (r.Bx, r.By)); branch.To((r.Bx, r.By), (x, y)); branch.Visible = r.Job != Job.Middle || asked;
        }

        // ---- the questions
        Action Look(string say, Round show, bool answer) => () => { asked = true; shown = show; px.Value = answer ? show.Px : show.Bx; py.Value = answer ? show.Py : show.By; Message = say; };

        void Ask()
        {
            var triples = new[] { (3, 4, 5), (6, 8, 10), (5, 12, 13), (8, 6, 10), (4, 3, 5), (9, 12, 15) };
            // 1. a distance
            var (tx, ty, d1) = triples[Random.Next(triples.Length)]; int x1 = Random.Next(7) - 4, y1 = Random.Next(7) - 4, sx = Random.Next(2) * 2 - 1, sy = Random.Next(2) * 2 - 1; int x2 = x1 + sx * tx, y2 = y1 + sy * ty;
            Questions.Add(new Question
            {
                Concept = "The length of a pipe", Marks = 2, Level = 1, Unit = "units", Ask = $"A pipe runs from `C{At(x1, y1)}` to `D{At(x2, y2)}`. Calculate the length of CD.", Reply = Reply.Exact(d1.ToString()),
                Slips = { new Slip { Code = "no-square-root", Typed = () => (d1 * d1).ToString(), Help = "That is `CD^2`. Take the square root." }, new Slip { Code = "added-the-differences", Typed = () => (tx + ty).ToString(), Help = "Square the differences first, then add them and take the root." } },
                Working = () => new[] { $"`CD = sqrt(({x2} - {Sub(x1)})^2 + ({y2} - {Sub(y1)})^2)`", $"`= sqrt({tx * tx} + {ty * ty}) = {d1}`" }
            });

            // 2. a midpoint
            int mx1 = Random.Next(11) - 5, my1 = Random.Next(9) - 4, mx2 = Random.Next(11) - 5, my2 = Random.Next(9) - 4; while (mx2 == mx1 || my2 == my1 || mx1 == 0 && my1 == 0) { mx1 = Random.Next(11) - 5; my1 = Random.Next(9) - 4; mx2 = Random.Next(11) - 5; my2 = Random.Next(9) - 4; }
            Questions.Add(new Question
            {
                Concept = "The midpoint of a pipe", Marks = 2, Level = 1, Ask = $"Calculate the coordinates of M, the midpoint of `E{At(mx1, my1)}` and `F{At(mx2, my2)}`.", Reply = Reply.Point(Point(new Fraction(mx1 + mx2, 2), new Fraction(my1 + my2, 2))),
                Slips = { new Slip { Code = "difference-not-sum", Typed = () => Point(new Fraction(mx2 - mx1, 2), new Fraction(my2 - my1, 2)), Help = "The midpoint adds the coordinates, and then halves them." } },
                Working = () => new[] { $"`M(({mx1} + {Sub(mx2)})/2 ; ({my1} + {Sub(my2)})/2) = {Point(new Fraction(mx1 + mx2, 2), new Fraction(my1 + my2, 2))}`" }
            });

            // 3. the other end from the midpoint
            int gx = Random.Next(9) - 4, gy = Random.Next(9) - 4, hx = Random.Next(9) - 4, hy = Random.Next(9) - 4; while (hx == gx && hy == gy) hx++;
            int kx = 2 * hx - gx, ky = 2 * hy - gy;
            Questions.Add(new Question
            {
                Concept = "The other end of a pipe", Marks = 2, Level = 2, Ask = $"`M{At(hx, hy)}` is the midpoint of the pipe from `G{At(gx, gy)}` to K. Determine the coordinates of K.", Reply = Reply.Point(At(kx, ky)),
                Slips = { new Slip { Code = "midpoint-of-g-and-m", Typed = () => Point(new Fraction(gx + hx, 2), new Fraction(gy + hy, 2)), Help = "That is the midpoint of GM. M is in the middle of GK, so K is as far past M as G is before it." } },
                Working = () => new[] { $"`({gx} + x)/2 = {hx}`, so `x = {kx}`", $"`({gy} + y)/2 = {hy}`, so `y = {ky}`", $"`K{At(kx, ky)}`" }
            });

            // 4. a gradient
            var r4 = Make(Job.Straight); var m4 = Slope(r4.Ax, r4.Ay, r4.Bx, r4.By); var back = new Fraction(r4.Bx - r4.Ax, r4.By - r4.Ay);
            Questions.Add(new Question
            {
                Concept = "The gradient of a pipe", Marks = 2, Level = 1, Ask = $"Calculate the gradient of the pipe from `A{At(r4.Ax, r4.Ay)}` to `B{At(r4.Bx, r4.By)}`.", Reply = Reply.Exact(m4.ToString(), true),
                Slips = { new Slip { Code = "run-over-rise", Typed = () => back.ToString(), Help = "The gradient is the change in `y` divided by the change in `x`." } },
                Working = () => new[] { $"`m = ({r4.By} - {Sub(r4.Ay)})/({r4.Bx} - {Sub(r4.Ax)}) = {m4}`" },
                Show = Look("This is the pipe AB.", r4, false)
            });

            // 5. collinear points
            var r5 = Make(Job.Straight); var m5 = Slope(r5.Ax, r5.Ay, r5.Bx, r5.By);
            Questions.Add(new Question
            {
                Concept = "Three posts in a straight line", Marks = 3, Level = 2, Ask = $"The posts `A{At(r5.Ax, r5.Ay)}`, `B{At(r5.Bx, r5.By)}` and `P({r5.Px} ; t)` stand in a straight line. Calculate `t`.", Reply = Reply.Exact(r5.Py.ToString()),
                Slips = { new Slip { Code = "gradient-upside-down", Typed = () => Num(r5.By + (double)(r5.Px - r5.Bx) * (r5.Bx - r5.Ax) / (r5.By - r5.Ay)), Help = "Use the same gradient, change in `y` over change in `x`, for AB and for BP." } },
                Working = () => new[] { $"`m_(AB) = {m5}`", $"`m_(BP) = (t - {Sub(r5.By)})/({r5.Px} - {Sub(r5.Bx)}) = {m5}`", $"`t = {r5.Py}`" },
                Show = Look("A, B and P are in a straight line when the gradient of AB is the gradient of BP.", r5, false), Prove = Look("P is on the line AB.", r5, true)
            });

            // 6. a perpendicular gradient
            var r6 = Make(Job.Square); var m6 = Slope(r6.Ax, r6.Ay, r6.Bx, r6.By); var n6 = new Fraction(-1) / m6;
            Questions.Add(new Question
            {
                Concept = "A pipe at 90°", Marks = 2, Level = 2, Ask = $"A pipe from B makes 90° with the pipe from `A{At(r6.Ax, r6.Ay)}` to `B{At(r6.Bx, r6.By)}`. Determine the gradient of the new pipe.", Reply = Reply.Exact(n6.ToString(), true),
                Slips = { new Slip { Code = "only-the-reciprocal", Typed = () => (new Fraction(1) / m6).ToString(), Help = "The product of the two gradients must be `-1`. Check the sign." }, new Slip { Code = "only-the-sign", Typed = () => (-m6).ToString(), Help = "The product of the two gradients must be `-1`. Turn the fraction upside down too." } },
                Working = () => new[] { $"`m_(AB) = {m6}`", $"`m * {(m6.Value < 0 ? $"({m6})" : m6.ToString())} = -1`, so `m = {n6}`" },
                Show = Look("The red pipe must make 90° with the blue pipe.", r6, false), Prove = Look("This pipe makes 90° with AB.", r6, true)
            });

            // 7. a missing coordinate from a length
            var (ux, uy, d7) = triples[Random.Next(triples.Length)]; int qx = Random.Next(7) - 4, qy = Random.Next(5) - 4; int wx = qx + ux, wy = qy + uy;
            Questions.Add(new Question
            {
                Concept = "A missing coordinate from a length", Marks = 3, Level = 3, Ask = $"The pipe from `Q{At(qx, qy)}` to `W({wx} ; w)` is {d7} units long, and W lies above Q. Calculate `w`.", Reply = Reply.Exact(wy.ToString()),
                Slips = { new Slip { Code = "the-other-root", Typed = () => (qy - uy).ToString(), Help = "That W lies below Q. The question says that W is above Q." } },
                Working = () => new[] { $"`({wx} - {Sub(qx)})^2 + (w - {Sub(qy)})^2 = {d7}^2`", $"`(w - {Sub(qy)})^2 = {d7 * d7 - ux * ux}`, so `w - {Sub(qy)} = +-{uy}`", $"W is above Q, so `w = {wy}`" }
            });
        }

        static string Sub(int v) => v < 0 ? $"({v})" : v.ToString();
    }
}
