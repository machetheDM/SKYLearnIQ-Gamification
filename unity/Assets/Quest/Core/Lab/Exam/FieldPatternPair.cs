using System;
using static Quest.Text;
using static Quest.Lab.ElectrostaticsField;
using static Quest.Lab.ElectrostaticsText;

namespace Quest.Lab
{
    /// <summary>
    /// One charge, a pair of opposite charges and a pair of equal charges, with their field lines in three dimensions.
    /// The distance between P and S is drawn as 3,6 units.
    /// </summary>
    public class FieldPatternPair : ExamProblem
    {
        const double Apart = 3.6, High = 2.7;
        const string OfP = "EA580C", OfS = "7C3AED";
        const int Alone = 0, Pair = 1, WithT = 2, Same = 3;
        double q, a, d, tee, force;             // nC, m from P to X, m from P to S, nC (negative), N on T
        double AtX => K * q * 1e-9 / (a * a);
        double FromS => K * q * 1e-9 / ((a + d) * (a + d));
        double AnswerT => force / (AtX - FromS) * 1e9;

        ElectrostaticsBall ballP, ballS, ballT; Prop probe; ElectrostaticsArrow push, net, byP, byS; ElectrostaticsSpan left, right;
        Sign nameX; Shape cross, front, around;
        LabChoice which, view; LabSlider place;
        Question field, pattern, polarity, size, same;
        int drawn = -1;

        public override string Id => "exam-field-pattern";
        public override string Title => "The field pattern of two charges";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override string Aim => "Find out how a second charge changes an electric field, draw the pattern, and use the field to find an unknown charge.";
        public override string[] Problem => new[]
        {
            $"P is a {Charge(q, "nC")} point charge. X is a point {Num(a * 100)} cm to the left of P.",
            $"A second point charge S, with a charge of −{Num(q)} nC, is now placed {Num(d * 100)} cm to the right of P.",
            $"A third point charge, T, is then placed at X. T experiences a net electrostatic force of {Sci(force)} N to the right because of P and S."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 7", "NSC November 2023 P1, question 7", "NSC May/June 2023 P1, question 7" };
        public override string Model => "Point charges are drawn as spheres, so that you can see them. Real field lines fill all the space around the charges: only some are drawn. The charge that you move is too small to change the field.";
        public override string[] DataSheet => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", "E = kQ/r²", "E = F/q", "k = 9,0 × 10⁹ N·m²·C⁻²", "1 nC = 10⁻⁹ C" };

        protected override void Build()
        {
            q = Random.Next(3, 9); a = 0.01 * Random.Next(3, 5); d = 0.01 * Random.Next(4, 7); tee = -Random.Next(3, 9);
            force = Round(-tee * 1e-9 * (AtX - FromS), 3);
            Scene.Look(0, 2.75, 0, 17.5, 6, 8);
            ballP = new ElectrostaticsBall(Scene, "P  " + Charge(q, "nC")); ballS = new ElectrostaticsBall(Scene, "S"); ballT = new ElectrostaticsBall(Scene, "T  ?");
            probe = Scene.Add("ElectrostaticsProbe");
            push = new ElectrostaticsArrow(Scene, "", "047857"); net = new ElectrostaticsArrow(Scene, "net F", "0F172A", 0.075);
            byP = new ElectrostaticsArrow(Scene, "F by P", OfP); byS = new ElectrostaticsArrow(Scene, "F by S", OfS);
            left = new ElectrostaticsSpan(Scene); right = new ElectrostaticsSpan(Scene);
            cross = Scene.Shape("DC2626", 1, true); nameX = Scene.Label("X", 0, 0, 0, 0.4);
            front = Scene.Shape("0F766E", 1, true); around = Scene.Shape("0D9488", 0.45, true);
            Ask();
            which = Choice("which", "Charges", new[] { "P", "P and S", "P, S and T", "P and S both +" }, () => Message = LinesOn ? "The field lines of these charges are drawn. Turn the scene to see them in space." : which.Index == WithT ? "T is at X. The black arrow is the net force on T." : "Draw the field lines on paper first. Move the small positive charge to see in which direction it is pushed.");
            view = Choice("view", "Field lines", new[] { "All around", "In front only" }); view.Enabled = () => LinesOn;
            place = Slider("place", "Move a small positive charge around", 0, 360, 5, 40); place.Format = v => Num(v, 0) + "°"; place.Enabled = () => which.Index != WithT;
            ReadAfter(field, "Field of P at X", () => Num(AtX, 0) + " N·C⁻¹");
            Read("Charge on T", () => size.Closed ? Charge(-AnswerT, "nC") : polarity.Closed ? "negative" : "?");
            Message = "These are the field lines of P alone. The green arrow shows how P pushes a small positive charge.";
        }

        bool LinesOn => which.Index == Alone || which.Index == Pair && pattern.Closed || which.Index == Same && same.Closed;
        double XP => (a / d - 1) * Apart / 2; double XS => XP + Apart; double XT => XP - a / d * Apart;

        protected override void Pose(double dt)
        {
            int now = which.Index; double y = High;
            var p = new V3(XP, y, 0); var s = new V3(XS, y, 0); var t = new V3(XT, y, 0);
            bool lines = LinesOn, second = now != Alone;
            ballP.Put(p, 0.9); ballP.Charge((int)q); ballS.Put(s, 0.9); ballS.Charge(now == Same ? (int)q : -(int)q);
            Show(ballS, second); ballS.Name.Text = now == Same ? "S  " + Charge(q, "nC") : "S  " + Charge(-q, "nC");
            ballT.Put(t, 0.9); Show(ballT, now == WithT); ballT.Charge(polarity.Closed ? -3 : 0); ballT.Name.Text = size.Closed ? "T  " + Charge(-AnswerT, "nC") : polarity.Closed ? "T  −" : "T  ?";
            nameX.Visible = cross.Visible = now != WithT; nameX.At = t + new V3(0, -0.42, 0);
            if (cross.Points.Length == 0) Merge(cross, new[] { new Shape().Tube(new[] { new V3(-0.12, -0.12, 0), new V3(0.12, 0.12, 0) }, 0.03, 5), new Shape().Tube(new[] { new V3(-0.12, 0.12, 0), new V3(0.12, -0.12, 0) }, 0.03, 5) });
            cross.At = t;

            left.Set(new V3(XT, 0.5, -0.65), new V3(XP, 0.5, -0.65), V3.Up, Num(a * 100) + " cm"); right.Visible = second; right.Set(new V3(XP, 0.5, -0.65), new V3(XS, 0.5, -0.65), V3.Up, Num(d * 100) + " cm");

            front.Visible = lines; around.Visible = lines && view.Index == 0;
            if (lines && drawn != now)
            {
                drawn = now;
                var charges = now == Alone ? new[] { (p, 1.0) } : new[] { (p, 1.0), (s, now == Pair ? -1.0 : 1.0) };
                Lines(front, around, charges, new V3(1, 0, 0), ballP.Radius, 5, now == Alone ? 2.6 : 4.4, 0.05);
            }

            // The small positive charge goes around the charges on an oval path in the upright plane.
            double angle = place.Value * Math.PI / 180, middle = second ? (XP + XS) / 2 : XP, wide = second ? Apart / 2 + 1.25 : 1.6;
            var at = new V3(middle - wide * Math.Cos(angle), y + 1.55 * Math.Sin(angle), 0);
            probe.Visible = now != WithT; probe.At = at;
            var pull = At(at, second ? new[] { (p, 1.0), (s, now == Same ? 1.0 : -1.0) } : new[] { (p, 1.0) });
            push.Show(at, pull.Unit * 1.1, probe.Visible && pull.Length > 0.004); push.Name.Visible = false;

            // T is negative: P pulls it to the right and S pushes it to the left.
            double k = 1.5 / AtX; bool know = polarity.Closed;
            net.Show(t + new V3(0, know ? -0.75 : 0, -0.4), new V3((AtX - FromS) * k, 0, 0), now == WithT, new V3(0, -0.42, 0));
            byP.Show(t + new V3(0.36, 0, 0), new V3(AtX * k, 0, 0), now == WithT && know, new V3(0, 0.42, 0)); byS.Show(t + new V3(-0.36, 0, 0), new V3(-FromS * k, 0, 0), now == WithT && know, new V3(-0.35, 0.42, 0));
        }

        static void Show(ElectrostaticsBall b, bool on) { b.Ball.Visible = b.Stand.Visible = b.Name.Visible = on; }

        Action See(int charges, string say, double angle = -1) => () => { which.Index = charges; if (angle >= 0) place.Value = angle; Message = say; };

        void Ask()
        {
            string n = Num(q) + " × 10⁻⁹", near = Num(a), far = Num(a + d);
            Questions.Add(field = new Question
            {
                Number = "1.1", Concept = "Field of a point charge", Marks = 3, Unit = "N·C⁻¹", Ask = "Calculate the magnitude of the electric field at X when only P is there.",
                Answer = () => AtX,
                Slips =
                {
                    new Slip { Code = "r-not-squared", Value = () => AtX * a, Help = "The distance is squared in E = kQ/r²." },
                    new Slip { Code = "cm-not-m", Value = () => AtX * 1e-4, Help = "Change the distance to metres first." }
                },
                Working = () => new[] { "E = kQ/r²", $"E = (9 × 10⁹)({n})/({near})²", $"E = {Num(AtX, 0)} N·C⁻¹" },
                Show = See(Alone, "Only P is there. The red cross is X. Read the charge and the distance from P to X.", 0)
            });
            Questions.Add(ElectrostaticsWords.Field("1.2", See(Alone, "Move the small positive charge around P. What happens to it at every point?")));
            Questions.Add(pattern = new Question
            {
                Number = "1.3", Concept = "Pattern of opposite charges", Marks = 3, Ask = "S is now in place. Draw the resultant electric field pattern of P and S on paper. Then choose every statement that is true of your drawing.",
                Options = new[]
                {
                    "The arrows on the lines between the spheres point from P to S", "The line that joins the centres is straight, and the lines above and below it are curved", "The lines touch the spheres and never cross each other",
                    "The arrows on the lines between the spheres point from S to P", "Halfway between P and S there is a space without any field lines"
                },
                Rights = new[] { 0, 1, 2 },
                Why = "Marks are for the direction (away from positive, towards negative), for the shape, and for lines that touch the spheres but don't cross or go inside.",
                Slips =
                {
                    new Slip { Option = 3, Code = "wrong-direction", Help = "A field line shows the direction of the force on a positive charge. P is positive." },
                    new Slip { Option = 4, Code = "pattern-of-like-charges", Help = "That is the pattern of two charges with the same sign." }
                },
                Show = See(Pair, "Slide the small positive charge around P and S. A field line has the direction of the green arrow at every point.", 90),
                Prove = See(Pair, "The lines go from P to S. Turn the scene: the pattern is the same on all sides of the line that joins them.", 90)
            });
            Questions.Add(polarity = new Question
            {
                Number = "1.4", Concept = "Sign of an unknown charge", Marks = 1, KeepOrder = true, Ask = "T is placed at X. Is the charge on T positive or negative?",
                Options = new[] { "Positive", "Negative" }, Right = 1,
                Why = "P is nearer to T than S is, so the force of P is the larger one. The net force is towards P, so P attracts T. P is positive, so T is negative.",
                Slips = { new Slip { Option = 0, Code = "far-charge-decides", Help = "The nearer sphere exerts the larger force. Does P attract or repel T?" } },
                Show = See(WithT, "The black arrow is the net force on T. P is nearer to T than S is. Which of the two exerts the larger force?"),
                Prove = See(WithT, "P attracts T to the right. S repels T to the left, but with a smaller force because S is farther away.")
            });
            Questions.Add(size = new Question
            {
                Number = "1.5", Concept = "Unknown charge from the net force", Marks = 5, Unit = "nC", Ask = "Calculate the magnitude of the charge on T. Give your answer in nC (1 nC = 10⁻⁹ C).",
                Answer = () => AnswerT, Within = 0.025,
                Slips =
                {
                    new Slip { Code = "forces-added", Value = () => force / (AtX + FromS) * 1e9, Help = "P and S exert forces on T in opposite directions. Subtract them." },
                    new Slip { Code = "only-nearest-charge", Value = () => force / AtX * 1e9, Help = "S also exerts a force on T." },
                    new Slip { Code = "wrong-distance-to-s", Value = () => force / Math.Abs(AtX - K * q * 1e-9 / (d * d)) * 1e9, Help = "How far is S from T? Look at the scene." }
                },
                Working = () => new[]
                {
                    "Take right as positive. F<sub>net</sub> = F<sub>P on T</sub> − F<sub>S on T</sub>", $"{Sci(force)} = (9 × 10⁹)({n})Q<sub>T</sub>/({near})² − (9 × 10⁹)({n})Q<sub>T</sub>/({far})²",
                    $"{Sci(force)} = ({Num(AtX, 0)} − {Num(FromS, 0)})Q<sub>T</sub>", $"Q<sub>T</sub> = {Num(AnswerT)} × 10⁻⁹ C = {Num(AnswerT)} nC"
                },
                Show = See(WithT, "P and S both exert a force on T. Read the two distances from T: to P, and all the way to S."),
                Prove = See(WithT, "The black arrow is as long as the orange arrow minus the purple arrow. Read the charge on T on the scene.")
            });
            Questions.Add(same = new Question
            {
                Number = "1.6", Concept = "Pattern of like charges", Marks = 2, Ask = $"T is removed, and S is replaced by a charge of {Charge(q, "nC")}. Which statement is true of the field pattern of P and S now?",
                Options = new[]
                {
                    "The lines from P and S bend away from each other, and the net field halfway between them is zero", "The lines still go from P to S, because S is on the right",
                    "The lines from P and S cross halfway between them", "All the lines point towards the spheres"
                },
                Why = "Both charges push a positive charge away, so all the lines point away from the spheres. Halfway between them the two fields are equal and opposite. Field lines never cross.",
                Slips =
                {
                    new Slip { Option = 1, Code = "lines-end-on-positive", Help = "A field line can't end on a positive charge." },
                    new Slip { Option = 2, Code = "lines-cross", Help = "If two lines crossed, the field would have two directions at that point." },
                    new Slip { Option = 3, Code = "wrong-direction", Help = "In which direction does a positive charge push a positive test charge?" }
                },
                Show = See(Same, "Both charges are positive now. Slide the small positive charge around them and watch the green arrow.", 60),
                Prove = See(Same, "The lines bend away from each other. Look at the empty place halfway: the net field there is zero.", 60)
            });
        }
    }
}
