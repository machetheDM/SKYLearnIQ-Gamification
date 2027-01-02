using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 2, analytical geometry. Three places on a town map, A, B and C, with a right angle at B: the learner finds a
    /// length in surd form, a midpoint, a gradient, proves the right angle with gradients, works out the area, the fourth corner D of
    /// the rectangle ABCD, and a point on the line AB. AB = (p ; q) and BC = t(−q ; p), so the angle at B is 90°.
    /// </summary>
    public class TownMap10 : MathsProblem, IGrade10
    {
        int ax, ay, p, q, t, py; Plane plane; Outline tri, rect, lineAB; Spot sA, sB, sC, sD, sM, sP; bool showD, showM, showP, showLine;
        Question dQ;

        public override string Id => "exam-g10-analytical-town-map";
        public override string Title => "The town map";
        public override string Topic => "Analytical geometry";
        public override string Aim => "Three places on a town map make a right-angled triangle. Work out lengths, a midpoint and gradients, and find a fourth corner.";
        int Bx => ax + p; int By => ay + q; int Cx => Bx - t * q; int Cy => By + t * p; int N => p * p + q * q;
        public override string[] Problem => new[]
        {
            $"On a map of Upington, one unit is 100 m. The school is at A({ax} ; {ay}), the clinic at B({Bx} ; {By}) and the library at C({Cx} ; {Cy}).",
            "The town wants a park in the shape of a rectangle ABCD.",
            $"A new road runs along the line AB. A bus stop P(k ; {py}) is on that road."
        };
        public override string[] PastPapers => new[] { "NW November 2024 Grade 10 P2 (a right angle from gradients, and an area)", "EC November 2019 Grade 10 P2 (distance, midpoint and area)", "Hudson Park HS November 2024 Grade 10 P2 (the fourth corner of a parallelogram)" };
        public override string Model => "The map is flat and the places are points.";
        public override string[] DataSheet => new[] { "`d = sqrt((x_2 - x_1)^2 + (y_2 - y_1)^2)`", "`M((x_1 + x_2)/2 ; (y_1 + y_2)/2)`", "`m = (y_2 - y_1)/(x_2 - x_1)`" };

        protected override void Build()
        {
            do
            {
                p = (2 + Random.Next(3)) * (Random.Next(2) == 0 ? 1 : -1); q = (1 + Random.Next(3)) * (Random.Next(2) == 0 ? 1 : -1); t = 1 + Random.Next(2); ax = Random.Next(9) - 6; ay = Random.Next(9) - 6;
                py = ay + 2 * q;
            } while (Math.Abs(p) == Math.Abs(q) || ax == 0 && ay == 0 || new[] { Bx, Cx, Cx + ax - Bx }.Any(v => Math.Abs(v) > 10) || new[] { By, Cy, Cy + ay - By }.Any(v => Math.Abs(v) > 10) || ax + Cx == 0 && ay + Cy == 0);
            Scene.Room = "AnalyticalTown";
            plane = new Plane(Scene, -11, 11, -11, 11, 0.42, 0.42, new V3(0, 5, 0)) { StepX = 2, StepY = 2, BoardAlpha = 0.97 };
            lineAB = plane.Line("94A3B8"); lineAB.Dashed = true; lineAB.Pixels = 3; tri = plane.Polygon("1D4ED8", "BFDBFE", (ax, ay), (Bx, By), (Cx, Cy)); tri.Alpha = 0.4; tri.Pixels = 4;
            rect = plane.Polygon("B45309", null, (ax, ay), (Bx, By), (Cx, Cy), (Dx, Dy)); rect.Dashed = true; rect.Pixels = 3;
            sA = plane.Spot("0F172A", ax, ay, "A"); sB = plane.Spot("0F172A", Bx, By, "B"); sC = plane.Spot("0F172A", Cx, Cy, "C"); sD = plane.Spot("B45309", Dx, Dy, "D"); sM = plane.Spot("16A34A", (ax + Cx) / 2.0, (ay + Cy) / 2.0, "M");
            sP = plane.Spot("DC2626", ax + 2 * p, py, "P");
            Ask();
            Formula = () => $"A({ax} ; {ay}), B({Bx} ; {By}), C({Cx} ; {Cy})";
            Message = "The school, the clinic and the library make a triangle. Which angle looks like a right angle?";
        }
        int Dx => ax + Cx - Bx; int Dy => ay + Cy - By;

        protected override void Pose(double dt)
        {
            plane.Fill(64, 62); rect.Visible = showD && dQ.Closed; sD.Visible = sD.Name.Visible = showD && dQ.Closed; sM.Visible = sM.Name.Visible = showM; sP.Visible = sP.Name.Visible = showP;
            lineAB.Visible = showLine || showP; double lo = -99, hi = 99; foreach (var (o, d) in new[] { (ax, p), (ay, q) }) { double s1 = (-11 - o) / (double)d, s2 = (11 - o) / (double)d; lo = Math.Max(lo, Math.Min(s1, s2)); hi = Math.Min(hi, Math.Max(s1, s2)); }
            lineAB.To((ax + lo * p, ay + lo * q), (ax + hi * p, ay + hi * q));
        }

        void Clear() { showD = showM = showP = showLine = false; }
        Action Look(string say, Action also = null) => () => { Clear(); also?.Invoke(); Message = say; };
        static string Surd(int n) { int k = 1, m = n; for (int f = 2; f * f <= m; f++) while (m % (f * f) == 0) { m /= f * f; k *= f; } return m == 1 ? k.ToString() : k == 1 ? $"√{m}" : $"{k}√{m}"; }

        void Ask()
        {
            var mAB = new Fraction(q, p); var mBC = new Fraction(p, -q); double area = t * N / 2.0;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "A length in surd form", Marks = 2, Level = 1, Ask = "Calculate the length of AB. Leave your answer in simplest surd form.", Reply = Reply.Exact(Surd(N), simplest: true).With("√"),
                Slips = { new Slip { Code = "no-root", Typed = () => N.ToString(), Help = "That is `AB^2`. Take the square root." } },
                Working = () => new[] { $"`AB = sqrt(({Bx} - ({ax}))^2 + ({By} - ({ay}))^2)`", $"`= sqrt({N})` = {Surd(N)}" },
                Show = Look("Count the steps across and up from A to B. They are the two short sides of a right-angled triangle.", () => showLine = true)
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "A midpoint", Marks = 2, Level = 1, Ask = "Determine the coordinates of M, the midpoint of AC.", Reply = Reply.Point(new Fraction(ax + Cx, 2), new Fraction(ay + Cy, 2)),
                Slips = { new Slip { Code = "subtracted", Typed = () => Point(new Fraction(Cx - ax, 2), new Fraction(Cy - ay, 2)), Help = "The midpoint is the average of the two points: add the coordinates, then halve." } },
                Working = () => new[] { $"`M(({ax} + {Cx})/2 ; ({ay} + {Cy})/2)`", $"`M{Point(new Fraction(ax + Cx, 2), new Fraction(ay + Cy, 2))}`" },
                Show = Look("M is halfway between A and C.", () => showM = true)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "A gradient", Marks = 2, Level = 1, Ask = "Calculate the gradient of AB.", Reply = Reply.Exact(mAB.ToString()).With("/", "−"),
                Slips = { new Slip { Code = "run-over-rise", Typed = () => new Fraction(p, q).ToString(), Help = "Gradient is the change in `y` over the change in `x`." } },
                Working = () => new[] { $"`m_(AB) = ({By} - ({ay}))/({Bx} - ({ax})) = {mAB}`" }, Show = Look("Go from A to B: how far up for how far across?", () => showLine = true)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "A right angle from gradients", Marks = 3, Level = 2, Ask = "Calculate `m_(AB) xx m_(BC)`. What does your answer tell you about the angle at B?", Reply = Reply.Exact("-1").With("−"),
                Slips = { new Slip { Code = "sign", Typed = () => "1", Help = $"`m_(BC) = {mBC}`. Multiply the two gradients with their signs." } },
                Working = () => new[] { $"`m_(BC) = ({Cy} - ({By}))/({Cx} - ({Bx})) = {mBC}`", $"`m_(AB) xx m_(BC) = {mAB} xx {mBC} = -1`", "So `AB bot BC`, and `hat(B) = 90°`." },
                Show = Look("Look at the angle at B. Is it 90°?")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "The area of a right-angled triangle", Marks = 3, Level = 2, Ask = "Calculate the area of `tri ABC`, in square units.", Reply = Reply.Exact(Num(area)),
                Slips = { new Slip { Code = "no-half", Typed = () => Num(area * 2), Help = "The area of a triangle is half the base times the height." } },
                Working = () => new[] { $"`BC = sqrt({t * t * N}) = {t}sqrt({N})`", $"Area `= 1/2 xx AB xx BC = 1/2 xx sqrt({N}) xx {t}sqrt({N}) = {Num(area)}`" },
                Show = Look("AB and BC meet at a right angle, so one is the base and the other the height.")
            });
            Questions.Add(dQ = new Question
            {
                Number = "1.6", Concept = "The fourth corner of a rectangle", Marks = 2, Level = 2, Ask = "Determine the coordinates of D, so that ABCD is a rectangle.", Reply = Reply.Point($"({Dx} ; {Dy})"),
                Slips = { new Slip { Code = "wrong-corner", Typed = () => $"({ax + Bx - Cx} ; {ay + By - Cy})", Help = "D is opposite B. Go from C the same way as from B to A." } },
                Working = () => new[] { $"From B to A: {ax - Bx} across and {ay - By} up", $"D = ({Cx} + ({ax - Bx}) ; {Cy} + ({ay - By})) = ({Dx} ; {Dy})" },
                Prove = Look("ABCD is a rectangle: its opposite sides are equal and parallel.", () => showD = true)
            });
            int k = ax + 2 * p;
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "A point on a line", Marks = 3, Level = 3, Ask = "Calculate the value of `k`.", Reply = Reply.Exact(k.ToString()),
                Slips = { new Slip { Code = "gradient-upside-down", Typed = () => Num(ax + 2.0 * q * q / p), Help = $"Use the gradient of AB: `({py} - ({ay}))/(k - ({ax})) = {mAB}`." } },
                Working = () => new[] { $"`({py} - ({ay}))/(k - ({ax})) = {mAB}`", $"`k - ({ax}) = {2 * p}`", $"`k = {k}`" },
                Show = Look("P is on the grey line through A and B.", () => showP = true)
            });
            Clear();
        }
    }
}
