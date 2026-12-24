using System;
using static Quest.Text;
using static Quest.Lab.ElectrostaticsField;
using static Quest.Lab.ElectrostaticsText;

namespace Quest.Lab
{
    /// <summary>
    /// Two positive spheres, and the point between them where their fields cancel. The distance between the spheres is
    /// drawn as 6,4 units, whatever it is in the problem.
    /// </summary>
    public class ZeroFieldPoint : ExamProblem
    {
        const double Wide = 6.4, High = 2.3, Arrow = 1.15, Longest = 3.3;
        const string OfP = "EA580C", OfS = "7C3AED";
        double p, s, gap;                       // µC, µC, m
        double Zero => gap / (1 + Math.Sqrt(s / p));
        double Force => K * p * s * 1e-12 / (gap * gap);

        ElectrostaticsBall ballP, ballS; Prop probe; ElectrostaticsArrow fieldP, fieldS, net, forceP, forceS;
        ElectrostaticsSpan whole, part; Sign nameX;
        LabSlider place;
        Question force, middle, zero, transfer, after;
        double x, clock, seen; bool touched, forces; // the test charge in m from P, and the touching

        public override string Id => "exam-zero-field";
        public override string Title => "Where is the electric field zero?";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override string Aim => "Two positive spheres are close together. Find the point between them where a charge feels no net force.";
        public override string[] Problem => new[]
        {
            $"Two small identical metal spheres, P and S, stand on insulated stands. P carries a charge of {Charge(p, "µC")} and S carries a charge of {Charge(s, "µC")}. The distance between their centres is {Num(gap)} m.",
            "X is a point on the line between P and S, at a distance r from the centre of P. The net electric field at X is zero.",
            "Later, the spheres are brought into contact and put back in their first positions."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 7", "NSC May/June 2019 P1, question 7", "NSC May/June 2018 P1, question 7" };
        public override string Model => "The spheres are drawn much larger than they are and act as point charges. The test charge is so small that it does not disturb them. The longest field arrows are cut short.";
        public override string[] DataSheet => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", "E = kQ/r²", "E = F/q", "k = 9,0 × 10⁹ N·m²·C⁻²", "e = 1,6 × 10⁻¹⁹ C", "1 µC = 10⁻⁶ C" };

        protected override void Build()
        {
            var pairs = new[] { (2, 8), (3, 12), (8, 2), (12, 3), (2, 18), (18, 2) }; var pair = pairs[Random.Next(pairs.Length)]; p = pair.Item1; s = pair.Item2;
            bool thirds = p * 4 == s || s * 4 == p; gap = (thirds ? new[] { 0.12, 0.15, 0.18, 0.24 } : new[] { 0.12, 0.16, 0.2, 0.24 })[Random.Next(4)];
            Scene.Look(0, 2.0, 0, 15.2, 8, 9);
            ballP = new ElectrostaticsBall(Scene, "P  " + Charge(p, "µC")); ballS = new ElectrostaticsBall(Scene, "S  " + Charge(s, "µC"));
            probe = Scene.Add("ElectrostaticsProbe", 0, High); nameX = Scene.Label("X", 0, 0, 0, 0.4);
            fieldP = new ElectrostaticsArrow(Scene, "E from P", OfP); fieldS = new ElectrostaticsArrow(Scene, "E from S", OfS); net = new ElectrostaticsArrow(Scene, "net E", "0F172A", 0.075);
            forceP = new ElectrostaticsArrow(Scene, "F", "047857", 0.075); forceS = new ElectrostaticsArrow(Scene, "F", "047857", 0.075);
            whole = new ElectrostaticsSpan(Scene); part = new ElectrostaticsSpan(Scene);
            double low = 0.6 * Zero, high = gap - 0.6 * (gap - Zero);
            x = Math.Round((low + 2 * high) / 3 / gap * 100) / 100 * gap; if (p > s) x = Math.Round((2 * low + high) / 3 / gap * 100) / 100 * gap;
            Ask();
            place = Slider("place", "Move the test charge between P and S", low, high, (high - low) / 160, x, "m", () => { x = place.Value; forces = false; });
            place.Format = v => zero.Closed ? "r = " + Num(v, 3) + " m" : "r = ?";
            var touch = Button("touch", "", () => { if (clock > 0 && !touched) { clock = 0; Recharge(false); return; } touched = false; Recharge(false); clock = 1e-6; Message = "The spheres move together and touch. Then they go back."; });
            touch.Text = () => clock > 0 && !touched ? "Stop" : touched ? "Let them touch again, with the first charges" : "Let the spheres touch";
            touch.Enabled = () => zero.Closed;
            Read("Charge on P", () => touched && !after.Closed ? "?" : Charge(touched ? (p + s) / 2 : p, "µC")); Read("Charge on S", () => touched && !after.Closed ? "?" : Charge(touched ? (p + s) / 2 : s, "µC"));
            ReadAfter(force, "Force on each sphere", () => touched ? "–" : Num(Force) + " N");
            ReadAfter(zero, "Net field at the test charge", () => Math.Abs(Field) < 500 ? "0 N·C⁻¹" : Sci(Math.Abs(Field)) + " N·C⁻¹");
            Message = "Slide the small positive test charge. The arrows show the field of each sphere where it is.";
        }

        double Mean => (p + s) / 2;
        double PartP => K * (touched ? Mean : p) * 1e-6 / (x * x);
        double PartS => K * (touched ? Mean : s) * 1e-6 / ((gap - x) * (gap - x));
        double Field => PartP - PartS;              // to the right is positive
        void Recharge(bool mixed) { touched = mixed; ballP.Name.Text = mixed ? "P" : "P  " + Charge(p, "µC"); ballS.Name.Text = mixed ? "S" : "S  " + Charge(s, "µC"); }

        protected override void Pose(double dt)
        {
            const double Go = 1.4, Hold = 3.4, Back = 4.8;
            if (clock > 0 && clock < Back) { clock = Math.Min(Back, clock + dt); if (clock >= Back) Recharge(true); }
            double near = clock <= 0 || clock >= Back ? 0 : clock < Go ? clock / Go : clock < Hold ? 1 : (Back - clock) / (Back - Go - (Hold - Go));
            near = near * near * (3 - 2 * near);
            double half = Wide / 2 - near * (Wide / 2 - ballP.Radius), share = clock <= 0 ? touched ? 1 : 0 : Math.Min(1, Math.Max(0, (clock - Go - 0.3) / 1.4)); if (touched) share = 1;
            var a = new V3(-half, High, 0); var b = new V3(half, High, 0);
            ballP.Put(a, 0.78, -0.55 * near); ballS.Put(b, 0.78, 0.55 * near);
            ballP.Charge((int)Math.Round(p + (Mean - p) * share)); ballS.Charge((int)Math.Round(s + (Mean - s) * share));

            bool still = near == 0; double u = Wide / gap, at = -Wide / 2 + x * u, size = Arrow / (K * p * 1e-6 / (Zero * Zero));
            probe.Visible = nameX.Visible = still && !forces; probe.At = new V3(at, High, 0); nameX.At = new V3(at, High - 0.42, 0);
            fieldP.Show(new V3(at + 0.13, High, 0), new V3(Math.Min(Longest, PartP * size), 0, 0), still && !forces, new V3(0.1, 0.36, 0));
            fieldS.Show(new V3(at - 0.13, High, 0), new V3(-Math.Min(Longest, PartS * size), 0, 0), still && !forces, new V3(-0.1, 0.36, 0));
            double sum = Math.Max(-Longest, Math.Min(Longest, Field * size));
            net.Show(new V3(at, High + 1.15, 0), new V3(sum, 0, 0), still && !forces && middle.Closed, new V3(0, 0.36, 0));
            forceP.Show(a + new V3(-0.4, 0, 0), new V3(-1.3, 0, 0), still && forces && !touched); forceS.Show(b + new V3(0.4, 0, 0), new V3(1.3, 0, 0), still && forces && !touched);
            whole.Visible = part.Visible = still; part.Visible = still && !forces;
            whole.Set(new V3(-Wide / 2, 0.62, -0.6), new V3(Wide / 2, 0.62, -0.6), V3.Up, Num(gap) + " m");
            part.Set(new V3(-Wide / 2, 1.3, -0.6), new V3(at, 1.3, -0.6), V3.Up, "r");

            Scene.Dots.Clear(); seen += dt;
            if (transfer.Closed && clock > Go && clock < Hold) for (int i = 0; i < 9; i++)
            {
                double t = (seen * 0.55 + i / 9.0) % 1; int way = s > p ? 1 : -1;       // electrons go to the sphere that is more positive
                Scene.Dots.Add(new Dot { At = new V3(way * (t - 0.5) * 1.5, High + 0.3 * Math.Sin(i * 2.4) * Math.Sin(Math.PI * t), -0.45), Size = 0.075, Alpha = 1, Colour = "1D4ED8", Bright = true });
            }
        }

        Action See(double at, string say, bool force = false) => () => { if (clock > 0 && !touched) clock = 0; x = Math.Max(place.Min, Math.Min(place.Max, at)); place.Value = x; forces = force; Message = say; };
        Action First(Action then) => () => { clock = 0; Recharge(false); then(); };

        void Ask()
        {
            string a = Num(p) + " × 10⁻⁶", b = Num(s) + " × 10⁻⁶", big = s > p ? "S" : "P", small = s > p ? "P" : "S";
            double tooFar = gap * 0.5;
            Questions.Add(ElectrostaticsWords.Coulomb("1.1", First(See(0, "The green arrows are the forces that P and S exert on each other. Their charges and the distance between their centres decide how large the forces are.", true))));
            Questions.Add(force = new Question
            {
                Number = "1.2", Concept = "Force between two charges", Marks = 3, Unit = "N", Ask = "Calculate the magnitude of the electrostatic force that sphere S experiences.",
                Answer = () => Force,
                Slips =
                {
                    new Slip { Code = "r-not-squared", Value = () => Force * gap, Help = "The distance is squared in Coulomb's law." },
                    new Slip { Code = "field-for-force", Value = () => K * p * 1e-6 / (gap * gap), Help = "That is the field of P at S. The force needs both charges." },
                    new Slip { Code = "micro-forgotten", Value = () => Force * 1e12, Help = "Change µC to C first: 1 µC is 10⁻⁶ C." }
                },
                Working = () => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", $"F = (9 × 10⁹)({a})({b})/({Num(gap)})²", $"F = {Num(Force)} N" },
                Show = First(See(0, "S is pushed away from P. Read the charges and the distance between the centres.", true)),
                Prove = First(See(0, "Read the force on the Scene tab. P and S push each other with forces of the same size.", true))
            });
            Questions.Add(ElectrostaticsWords.FieldAtPoint("1.3", First(See(tooFar, "The yellow ball is a small positive test charge. The arrows show the direction in which each sphere pushes it."))));
            Questions.Add(middle = new Question
            {
                Number = "1.4", Concept = "Net field at the midpoint", Marks = 2, Ask = "What is the direction of the net electric field at the point halfway between P and S? Choose the answer with the right reason.",
                Options = new[]
                {
                    $"Towards {small}, because the distances are equal and {big} has the larger charge",
                    $"Towards {big}, because {big} has the larger charge",
                    "There is no net field, because the distances are equal",
                    "There is no net field, because both charges are positive"
                },
                Why = $"Halfway, r is the same for both, so the larger charge makes the larger field. The field of a positive charge points away from it, so the net field points away from {big} and towards {small}.",
                Slips =
                {
                    new Slip { Option = 1, Code = "field-towards-positive", Help = "In which direction does a positive charge push a positive test charge?" },
                    new Slip { Option = 2, Code = "zero-at-midpoint", Help = "E = kQ/r². The distances are equal, but are the charges equal?" },
                    new Slip { Option = 3, Code = "same-sign-cancels", Help = "The two fields have opposite directions here. Do they also have the same size?" }
                },
                Show = First(See(tooFar, "The test charge is halfway between P and S. Compare the lengths of the two arrows.")),
                Prove = First(See(tooFar, "The black arrow is the net field."))
            });
            Questions.Add(zero = new Question
            {
                Number = "1.5", Concept = "Point of zero field", Marks = 5, Unit = "m", Ask = "Calculate r, the distance from the centre of P to X, where the net electric field is zero.",
                Answer = () => Zero,
                Slips =
                {
                    new Slip { Code = "no-square-root", Value = () => gap * p / (p + s), Help = "The distances must be squared. Take the square root on both sides after you make the two fields equal." },
                    new Slip { Code = "distance-from-s", Value = () => gap - Zero, Help = "That is the distance from S. The question asks for the distance from P." },
                    new Slip { Code = "used-midpoint", Value = () => gap / 2, Help = "Halfway, the larger charge makes the larger field." }
                },
                Working = () => new[]
                {
                    "At X the two fields have the same magnitude and opposite directions: E<sub>P</sub> = E<sub>S</sub>",
                    $"k({a})/r² = k({b})/({Num(gap)} − r)²", $"Take the square root: ({Num(gap)} − r)/r = √({Num(s)}/{Num(p)}) = {Num(Math.Sqrt(s / p))}", $"r = {Num(Zero, 3)} m"
                },
                Show = First(See(tooFar, "Slide the test charge until the two arrows look equally long. Is X closer to the smaller or to the larger charge? Then calculate r.")),
                Prove = First(See(Zero, "The two arrows are equally long, so the net field is zero. Read r on the slider."))
            });
            Questions.Add(transfer = new Question
            {
                Number = "1.6.1", Concept = "Direction of electron transfer", Marks = 1, KeepOrder = true, Ask = "When the spheres are in contact, are electrons transferred from P to S or from S to P?",
                Options = new[] { "From P to S", "From S to P" }, Right = s > p ? 0 : 1,
                Why = $"{big} is more positive: it has the larger shortage of electrons. Electrons move from {small} to {big} until the spheres have equal charges.",
                Slips = { new Slip { Option = s > p ? 1 : 0, Code = "positive-charge-moves", Help = "Only electrons move. They are attracted to the sphere that is more positive." } },
                Show = First(() => { clock = 1e-6; forces = false; Message = "Watch the number of plus signs on each sphere. Protons can't move, so which way did the electrons go?"; }),
                Prove = First(() => { clock = 1e-6; forces = false; Message = $"The blue dots are electrons. They move from {small} to {big}."; })
            });
            Questions.Add(after = new Question
            {
                Number = "1.6.2", Concept = "Zero field after contact", Marks = 2, Unit = "m", Ask = "The spheres are back in their first positions. At what distance from P is the net electric field zero now?",
                Answer = () => gap / 2,
                Slips = { new Slip { Code = "zero-point-unchanged", Value = () => Zero, Help = "The charges have changed. How large are they now?" } },
                Working = () => new[] { $"Each sphere now has ({Num(p)} + {Num(s)})/2 = {Num(Mean)} µC", "The charges are equal, so the fields are equal halfway between them", $"r = {Num(gap)}/2 = {Num(gap / 2, 3)} m" },
                Show = () => { clock = 1e-6; Recharge(false); forces = false; Message = "Identical spheres share the charge equally. Compare the plus signs when they are back."; },
                Prove = () => { clock = 5; Recharge(true); forces = false; x = gap / 2; place.Value = x; Message = "The charges are equal, so the arrows are equally long halfway between the spheres."; }
            });
        }
    }
}
