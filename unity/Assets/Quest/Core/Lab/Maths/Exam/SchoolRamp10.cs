using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 2, trigonometry. A school builds a wheelchair ramp and flies a drone over the field. The ramp is a right-angled
    /// triangle whose sides are a Pythagorean triple; the drone is a point P(k ; y) on the Cartesian plane at a whole distance from O.
    /// The learner finds a side, a reciprocal ratio, an angle, special angles without a calculator, two equations, and ratios of an
    /// angle past 90°.
    /// </summary>
    public class SchoolRamp10 : MathsProblem, IGrade10
    {
        enum View { Ramp, Drone }
        static readonly (int h, int a, int r)[] Ramps = { (5, 12, 13), (7, 24, 25), (8, 15, 17), (9, 40, 41) };
        static readonly (int x, int y, int r)[] Drones = { (6, 8, 10), (8, 6, 10), (5, 12, 13), (12, 5, 13), (8, 15, 17) };
        static readonly (string ask, string value, string slip, string help)[] Specials =
        {
            ("2 sin 30° + tan^2 60°", "4", "1 + sqrt(3)", "Square `tan 60° = sqrt(3)`: `tan^2 60° = 3`."),
            ("cos 60° xx tan 45° + sin^2 45°", "1", "1/2 + sqrt(2)/2", "`sin^2 45°` means `(sin 45°)^2 = 1/2`."),
            ("tan 30° xx sin 60° - cos^2 30°", "-1/4", "1/2 - sqrt(3)/2", "`cos^2 30°` means `(cos 30°)^2 = 3/4`."),
            ("4 sin 45° xx cos 45° - tan 45°", "1", "2", "`sin 45° xx cos 45° = 1/2`, so `4 xx 1/2 = 2`. Then take away `tan 45° = 1`.")
        };
        int h, a, r, px, py, pr, sp, shift, m10, k8, b8; View view;
        Plane plane; Outline tri, op, arc, drop; Spot sA, sB, sC, sP, sO; Name side1, side2, side3, angA, angT;
        Question lengthQ, kQ;

        public override string Id => "exam-g10-trig-school-ramp";
        public override string Title => "The ramp and the drone";
        public override string Topic => "Trigonometry";
        public override string Aim => "Work out a wheelchair ramp and a drone's position with trigonometry: sides, ratios, angles and equations.";
        double Ramp => Math.Atan2(h, a) * 180 / Math.PI; double T5 => Math.Asin(m10 / 20.0) * 180 / Math.PI - shift;
        public override string[] Problem => new[]
        {
            $"A school in George builds a wheelchair ramp AB. It rises BC = {h} dm over a level distance AC = {a} dm, and `hat(C) = 90°`.",
            $"On the sports field a drone hovers at P({px} ; {(py > 0 ? "" : "−")}k) on a Cartesian plane, where O is the coach. OP = {pr} units, and `theta` is the angle from the positive `x`-axis to OP.",
            "The builder's plan also uses angles of 30°, 45° and 60°."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P2 (trigonometry)", "Hudson Park HS November 2024 Grade 10 P2 (a point on a set of axes, special angles)", "NW November 2024 Grade 10 P2 (trigonometry)" };
        public override string Model => "The ramp is drawn as a straight line, and the drone as a point.";
        public override string[] DataSheet => new[] { "`sin theta = y/r`, `cos theta = x/r`, `tan theta = y/x`", "`cosec theta = 1/(sin theta)`, `sec theta = 1/(cos theta)`" };

        protected override void Build()
        {
            (h, a, r) = Ramps[Random.Next(Ramps.Length)]; var d = Drones[Random.Next(Drones.Length)]; pr = d.r;
            int quad = Random.Next(3); px = quad == 2 ? d.x : -d.x; py = quad == 0 ? d.y : -d.y;             // the second, third or fourth quadrant
            sp = Random.Next(Specials.Length); shift = 5 * (2 + Random.Next(3)); do m10 = 11 + Random.Next(9); while (Math.Asin(m10 / 20.0) * 180 / Math.PI - shift < 5);
            k8 = 2 + Random.Next(3); b8 = 1 + Random.Next(2 * k8 - 1);
            Scene.Room = "TrigonometrySchoolPark";
            plane = new Plane(Scene, -19, 19, -19, 19, 0.2, 0.2, new V3(0, 4.2, 0)) { StepX = 5, StepY = 5, BoardAlpha = 0.97 };
            tri = plane.Polygon("B45309", "FDE68A", (0, 0)); tri.Pixels = 4; tri.Alpha = 0.6; op = plane.Line("2563EB"); op.Pixels = 5; drop = plane.Line("64748B"); drop.Dashed = true; drop.Pixels = 3; arc = plane.Line("DC2626"); arc.Pixels = 3;
            sA = plane.Spot("0F172A", 0, 0, "A", 200); sB = plane.Spot("0F172A", 0, 0, "B", 45); sC = plane.Spot("0F172A", 0, 0, "C", -45); sP = plane.Spot("2563EB", px, py, "P", 45); sO = plane.Spot("0F172A", 0, 0, "O", 225);
            Name N(string c) { var n = plane.Name("", 0, 0, 0, c); n.Fixed = true; n.Pixels = 15; return n; }
            side1 = N("92400E"); side2 = N("92400E"); side3 = N("92400E"); angA = N("DC2626"); angT = N("DC2626");
            Ask();
            Formula = () => view == View.Ramp ? $"`tan A = {h}/{a}`" : kQ.Closed ? $"P({px} ; {py}) and OP = {pr}" : $"OP = {pr}";
            Message = "The ramp is a right-angled triangle. Which side is the hypotenuse?";
        }

        protected override void Pose(double dt)
        {
            plane.Fill(64, 62); bool rp = view == View.Ramp; plane.Axes = plane.Grid = plane.Numbers = !rp;
            tri.Visible = sA.Visible = sB.Visible = sC.Visible = sA.Name.Visible = sB.Name.Visible = sC.Name.Visible = side1.Visible = side2.Visible = side3.Visible = angA.Visible = rp;
            op.Visible = drop.Visible = sP.Visible = sP.Name.Visible = sO.Visible = sO.Name.Visible = angT.Visible = !rp; arc.Visible = true;
            if (rp)
            {
                double s = 30.0 / a, x0 = -15, y0 = -8; double W = a * s, H = h * s * 1.6;          // the rise is drawn a bit steeper, so it can be seen
                tri.To((x0, y0), (x0 + W, y0), (x0 + W, y0 + H)); tri.Closed = true; sA.X = x0; sA.Y = y0; sC.X = x0 + W; sC.Y = y0; sB.X = x0 + W; sB.Y = y0 + H;
                foreach (var sp0 in new[] { sA, sB, sC }) sp0.Name.To(sp0.X, sp0.Y);
                side1.To(x0 + W / 2, y0 - 2.2); side1.Text = $"{a} dm"; side2.To(x0 + W - 3.2, y0 + H / 3); side2.Text = $"{h} dm"; side3.To(x0 + W / 2 - 2, y0 + H / 2 + 2.5); side3.Text = lengthQ.Closed ? $"{r} dm" : "?";
                arc.Points = Plane.Round(x0, y0, 5, 0, Math.Atan2(H, W) * 180 / Math.PI); angA.To(x0 + 7, y0 + 1.2); angA.Text = "A"; plane.Window(-19, 19, -12, 12);
            }
            else
            {
                op.To((0, 0), (px, py)); drop.To((px, py), (px, 0)); double t = Math.Atan2(py, px) * 180 / Math.PI; if (t < 0) t += 360;
                arc.Points = Plane.Round(0, 0, 3.5, 0, t); angT.To(3.2 * Math.Cos(t / 2 * Math.PI / 180) + 1.2, 3.2 * Math.Sin(t / 2 * Math.PI / 180) + 1.2); angT.Text = "`theta`";
                sP.Name.Text = kQ.Closed ? $"P({px} ; {py})" : "P"; plane.Window(-19, 19, -19, 19);
            }
        }

        Action Look(View to, string say) => () => { view = to; Message = say; };

        void Ask()
        {
            var s = Specials[sp]; string cosT = new Fraction(px, pr).ToString(), tanT = new Fraction(py, px).ToString(); var sum = new Fraction(px, pr) + new Fraction(py, px);
            Questions.Add(lengthQ = new Question
            {
                Number = "1.1", Concept = "Pythagoras in a right-angled triangle", Marks = 2, Level = 1, Unit = "dm", Ask = "Calculate the length of the ramp AB.", Reply = Reply.Exact(r.ToString()),
                Slips = { new Slip { Code = "subtracted-squares", Typed = () => Num(Math.Round(Math.Sqrt(a * a - h * h), 2)), Help = "AB is the hypotenuse, so add the squares of the other two sides." } },
                Working = () => new[] { $"`AB^2 = {a}^2 + {h}^2 = {r * r}`", $"`AB = {r}` dm" }, Show = Look(View.Ramp, "AB is opposite the right angle, so it is the hypotenuse.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "A reciprocal ratio", Marks = 2, Level = 1, Ask = "Write down the value of `cosec A` as a fraction.", Reply = Reply.Exact($"{r}/{h}").With("/"),
                Slips = { new Slip { Code = "sec-instead", Typed = () => $"{r}/{a}", Help = "`cosec A = 1/(sin A) = \"hypotenuse\"/\"opposite\"`." }, new Slip { Code = "sin-instead", Typed = () => $"{h}/{r}", Help = "That is `sin A`. Cosec is the reciprocal of sin." } },
                Working = () => new[] { $"`cosec A = (AB)/(BC) = {r}/{h}`" }, Show = Look(View.Ramp, "Which side is opposite A, and which is the hypotenuse?")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "An angle from two sides", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate the angle of the ramp, `hat(A)`. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Ramp, 2),
                Slips = { new Slip { Code = "other-angle", Typed = () => Fixed(90 - Ramp, 2), Help = $"`tan A = \"opposite\"/\"adjacent\" = {h}/{a}`." } },
                Working = () => new[] { $"`tan A = {h}/{a}`", $"`hat(A) = {Fixed(Ramp, 2)}°`" }, Show = Look(View.Ramp, "The angle A is at the bottom of the ramp. Which two sides do you know?")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Special angles without a calculator", Marks = 3, Level = 2, Ask = $"Without a calculator, determine the value of `{s.ask}`.", Reply = Reply.Exact(s.value, simplest: true).With("/", "√", "−"),
                Slips = { new Slip { Code = "special-slip", Typed = () => s.slip, Help = s.help } },
                Working = () => new[] { $"`{s.ask} = {s.value}`" }
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "An equation with a calculator", Marks = 3, Level = 2, Unit = "°", Ask = $"Solve for `theta` if `2 sin(theta + {shift}°) = {Fixed(m10 / 10.0, 1)}` and `0° < theta < 90°`. Round your answer to TWO decimal places.", Reply = Reply.Rounded(T5, 2),
                Slips = { new Slip { Code = "shift-left-in", Typed = () => Fixed(T5 + shift, 2), Help = $"That is `theta + {shift}°`. Take away {shift}°." }, new Slip { Code = "not-halved", Typed = () => Fixed(T5 * 2 + shift, 2), Help = "Divide both sides by 2 first." } },
                Working = () => new[] { $"`sin(theta + {shift}°) = {Fixed(m10 / 20.0, 2)}`", $"`theta + {shift}° = {Fixed(T5 + shift, 2)}°`", $"`theta = {Fixed(T5, 2)}°`" }
            });
            Questions.Add(kQ = new Question
            {
                Number = "1.6", Concept = "A point at a distance from O", Marks = 2, Level = 2, Ask = "Calculate the value of `k`.", Reply = Reply.Exact(Math.Abs(py).ToString()),
                Slips = { new Slip { Code = "hypotenuse-minus", Typed = () => (pr - Math.Abs(px)).ToString(), Help = $"Use Pythagoras: `{px}^2 + k^2 = {pr}^2`." } },
                Working = () => new[] { $"`({px})^2 + k^2 = {pr}^2`", $"`k^2 = {pr * pr - px * px}`, so `k = {Math.Abs(py)}`" },
                Show = Look(View.Drone, "The grey line down from P makes a right-angled triangle with OP as its hypotenuse.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Ratios of an angle past 90°", Marks = 3, Level = 3, Ask = "Without a calculator, determine `cos theta + tan theta`.", Reply = Reply.Exact(sum.ToString(), simplest: true).With("/", "−"),
                Slips = { new Slip { Code = "signs-dropped", Typed = () => (new Fraction(Math.Abs(px), pr) + new Fraction(Math.Abs(py), Math.Abs(px))).ToString(), Help = "In this quadrant `x` or `y` is negative. Keep the signs." } },
                Working = () => new[] { $"`cos theta = {px}/{pr}` and `tan theta = {py}/{px}`", $"`cos theta + tan theta = {sum}`" },
                Show = Look(View.Drone, "Use `x`, `y` and `r` of P. Which of them are negative here?"), Prove = Look(View.Drone, $"P is at ({px} ; {py}) and `r = {pr}`.")
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "An equation with a reciprocal ratio", Marks = 2, Level = 2, Unit = "°", Ask = $"Solve for `x` if `{k8} sec x - {b8} = {2 * k8 - b8}` and `0° < x < 90°`.", Reply = Reply.Exact("60"),
                Slips = { new Slip { Code = "sec-as-sin", Typed = () => "30", Help = "`sec x = 1/(cos x)`, so `cos x = 1/2`." } },
                Working = () => new[] { $"`{k8} sec x = {2 * k8}`, so `sec x = 2`", "`cos x = 1/2`", "`x = 60°`" }
            });
        }
    }
}
