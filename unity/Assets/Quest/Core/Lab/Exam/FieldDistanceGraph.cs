using System;
using static Quest.Text;
using static Quest.Lab.ElectrostaticsField;

namespace Quest.Lab
{
    /// <summary>The field of a charged sphere, measured at different distances and drawn against 1/r². 1 unit is 10 cm.</summary>
    public class FieldDistanceGraph : ExamProblem
    {
        const double At0 = -3.6, High = 2.2, Near = 0.2, Far = 0.7;
        double a, b;                            // nC
        double Charge => ball.Index == 0 ? a : b;
        double Slope(double q) => K * q * 1e-9; // N·m²·C⁻¹
        double Field(double r) => Slope(Charge) / (r * r);

        ElectrostaticsBall sphere; Prop meter; Sign display; ElectrostaticsArrow arrow; ElectrostaticsSpan span; Shape front, around;
        LabSlider place; LabChoice ball; Question pattern, charge, compare;
        double r = 0.4, drawn; int shown = -1;

        public override string Id => "exam-field-distance";
        public override string Title => "Electric field and distance: use the graph";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override string Aim => "Measure the field of a charged sphere at different distances, and find its charge from a straight-line graph.";
        public override string[] Problem => new[]
        {
            "Learners put a small charged sphere A on an insulated stand. They measure the magnitude of the electric field, E, at different distances, r, from the centre of the sphere.",
            "They then replace sphere A with sphere B, which has the same size but a different charge, and repeat the measurements.",
            "The graph on the Scene tab shows E against 1/r² for both spheres. The field meter shows that the field of each sphere points away from it."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2022 P1, question 7.2", "NSC November 2016 P1, question 7.1" };
        public override string Model => "The meter has no measuring errors and does not disturb the field, so all the points lie exactly on the line. The sphere acts as a point charge.";
        public override string[] DataSheet => new[] { "E = kQ/r²", "Gradient = Δy/Δx", "k = 9,0 × 10⁹ N·m²·C⁻²", "1 nC = 10⁻⁹ C" };

        protected override void Build()
        {
            a = 10 * Random.Next(2, 5); b = Random.Next(2) == 0 ? a * 2 : a / 2; if (b == 10) b = 50;
            Scene.Look(0.1, 1.9, 0, 14, 8, 12);
            Scene.Add("ElectrostaticsTrack", At0); sphere = new ElectrostaticsBall(Scene, "A") { Floor = 0.1 }; meter = Scene.Add("ElectrostaticsMeter", 0, 0.1); meter.Tap = "place";
            display = Scene.Display(meter, "Display", 0.33); arrow = new ElectrostaticsArrow(Scene, "E", "EA580C", 0.035); span = new ElectrostaticsSpan(Scene, 0.36);
            front = Scene.Shape("0F766E", 1, true); around = Scene.Shape("0D9488", 0.4, true);
            Ask();
            ball = Choice("ball", "Sphere on the stand", new[] { "Sphere A", "Sphere B" });
            place = Slider("place", "Distance r from the centre of the sphere", Near, Far, 0.01, r, "m", () => r = place.Value);
            Read("E", () => Num(Field(r), 0) + " N·C⁻¹"); Read("1/r²", () => Num(1 / (r * r)) + " m⁻²"); ReadAfter(charge, "Charge on A", () => "+" + Num(a) + " nC"); ReadAfter(compare, "Charge on B", () => "+" + Num(b) + " nC");
            Message = "Slide the meter along the track. The black dot on the graph moves with it.";
        }

        protected override void Pose(double dt)
        {
            bool first = ball.Index == 0, known = first ? charge.Closed : compare.Closed; var middle = new V3(At0, High + 0.1, 0);
            sphere.Put(middle, 0.85); sphere.Charge(pattern.Closed ? known ? (int)Math.Round(Charge / 10) : 1 : 0); sphere.Name.Text = (first ? "A" : "B") + (known ? "  +" + Num(Charge) + " nC" : "");
            drawn = drawn == 0 ? r : Ease(drawn, r, 10, dt); meter.At = new V3(At0 + drawn * 10, 0.1, 0);
            display.Text = Num(Field(r), 0) + " N/C";
            // The arrow is as long as the field is strong, on one scale for both spheres.
            arrow.Show(meter.Anchor("Tip"), new V3(Slope(Charge) / (drawn * drawn) / (Slope(Math.Max(a, b)) / (Near * Near)) * 4.4, 0, 0), true, new V3(0, 0.42, 0));
            span.Set(new V3(At0, 0.28, -1.7), new V3(At0 + drawn * 10, 0.28, -1.7), V3.Up, "r = " + Num(r) + " m");
            front.Visible = around.Visible = pattern.Closed; int lines = Charge > Math.Min(a, b) ? 7 : 4;
            if (front.Visible && shown != lines) { shown = lines; Lines(front, around, new[] { (middle, 1.0) }, new V3(1, 0, 0), sphere.Radius, lines, 1.6, 0.15); }
        }

        public override Graph Graph()
        {
            Series Line(double q, string name, string colour) => new Series { Line = true, Name = name, Colour = colour, Points = { (0, 0), (1 / (Near * Near), Slope(q) / (Near * Near)) } };
            var now = new Series { Colour = "0F172A", Points = { (1 / (r * r), Field(r)) } };
            return new Graph { Title = "Electric field against 1/r²", X = "1/r² (m⁻²)", Y = "E (N·C⁻¹)", MinX = 0, MaxX = 25, Series = { Line(a, "Sphere A", "DC2626"), Line(b, "Sphere B", "2563EB"), now } };
        }

        Action See(int which, double at, string say) => () => { ball.Index = which; r = at; place.Value = at; Message = say; };

        void Ask()
        {
            string m = Num(Slope(a)); bool larger = b > a; string more = larger ? "larger" : "smaller", less = larger ? "smaller" : "larger";
            double y = Slope(a) * 25;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Dependent variable", Marks = 1, Ask = "Which quantity is the dependent variable in this experiment?",
                Options = new[] { "The magnitude of the electric field, E", "The distance, r", "The charge on the sphere", "The size of the sphere" },
                Why = "The learners choose r and measure E. E depends on r.", Slips = { new Slip { Option = 1, Code = "independent-for-dependent", Help = "The learners choose r themselves." } },
                Show = See(0, 0.3, "Slide the meter. Which quantity do you choose, and which one do you then read on the meter?")
            });
            Questions.Add(pattern = new Question
            {
                Number = "1.2", Concept = "Pattern of one positive charge", Marks = 3, Ask = "Draw the electric field pattern of sphere A on paper. Then choose every statement that is true of your drawing.",
                Options = new[] { "The lines are straight and start on the surface of the sphere", "The arrows point away from the sphere", "The lines are closer together near the sphere than far from it", "The lines are circles around the sphere", "The arrows point towards the sphere" },
                Rights = new[] { 0, 1, 2 }, Why = "The field points away from A, so A is positive. The lines are radial. They are closest together where the field is strongest.",
                Slips = { new Slip { Option = 3, Code = "circles", Help = "That is the pattern of the magnetic field around a straight wire." }, new Slip { Option = 4, Code = "wrong-direction", Help = "Read the last paragraph of the problem again. In which direction does the field point?" } },
                Show = See(0, 0.25, "The orange arrow shows the direction and the size of the field at the meter. Slide the meter and compare."), Prove = See(0, 0.35, "The field lines spread out from A in all directions. Turn the scene to see them.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Proportionality from the graph", Marks = 1, Ask = "Which relationship between E and r does the graph show?",
                Options = new[] { "E is directly proportional to 1/r²", "E is directly proportional to r²", "E is inversely proportional to 1/r²", "E is inversely proportional to r" },
                Why = "The graph of E against 1/r² is a straight line through the origin, so E ∝ 1/r².",
                Slips = { new Slip { Option = 1, Code = "axis-not-read", Help = "What is on the horizontal axis?" }, new Slip { Option = 2, Code = "inverse-of-inverse", Help = "When 1/r² increases, does E increase or decrease?" } },
                Show = See(0, 0.5, "Open the Scene tab and look at the graph. What is on each axis, and what shape is the graph?")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Gradient of the graph", Marks = 3, Unit = "N·m²·C⁻¹", Ask = "Calculate the gradient of the graph for sphere A.",
                Answer = () => Slope(a), Within = 0.05,
                Slips = { new Slip { Code = "gradient-upside-down", Value = () => 1 / Slope(a), Help = "Gradient is Δy/Δx. E is on the vertical axis." }, new Slip { Code = "wrong-line", Value = () => Slope(b), Help = "That is the graph of sphere B." } },
                Working = () => new[] { "Gradient = ΔE/Δ(1/r²)", $"Gradient = ({Num(y, 0)} − 0)/(25 − 0)", $"Gradient = {m} N·m²·C⁻¹" },
                Show = See(0, 0.25, "Choose a point that you can read well. The black dot on the graph is the reading of the meter now."), Prove = See(0, 0.2, "Divide the reading of E by the reading of 1/r². You get the same number at every distance.")
            });
            Questions.Add(charge = new Question
            {
                Number = "1.5", Concept = "Charge from the gradient", Marks = 3, Unit = "nC", Ask = "Use the gradient to calculate the charge on sphere A. Give your answer in nC (1 nC = 10⁻⁹ C).",
                Answer = () => a, Within = 0.05,
                Slips = { new Slip { Code = "power-of-ten", Value = () => a / 1000, Help = "1 nC is 10⁻⁹ C. Check the power of ten." }, new Slip { Code = "used-sphere-b", Value = () => b, Help = "That is the charge on sphere B." } },
                Working = () => new[] { "E = kQ × 1/r², so the gradient is kQ", $"{m} = (9 × 10⁹)Q", $"Q = {Num(a / 10)} × 10⁻⁸ C = {Num(a)} nC" },
                Show = See(0, 0.3, "Write E = kQ/r² as E = (kQ)(1/r²), and compare it with y = mx."), Prove = See(0, 0.3, "Read the charge on A on the scene.")
            });
            Questions.Add(compare = new Question
            {
                Number = "1.6", Concept = "Compare the gradients", Marks = 3, Ask = "How does the charge on sphere B compare with the charge on sphere A? Choose the answer with the right reason.",
                Options = new[]
                {
                    $"It is {more}: the gradient is equal to kQ, and the graph of B is {(larger ? "steeper" : "less steep")}",
                    $"It is {less}: the gradient is equal to k/Q, and the graph of B is {(larger ? "steeper" : "less steep")}",
                    "It is equal: both graphs are straight lines through the origin",
                    $"It is {more}: B was measured at {(larger ? "smaller" : "larger")} distances than A"
                },
                Why = $"The gradient is kQ and k is constant. For the same value of 1/r², E is {more} for B.",
                Slips =
                {
                    new Slip { Option = 1, Code = "gradient-inverse", Help = "Write E = kQ/r² in the form y = mx. What is m?" }, new Slip { Option = 2, Code = "same-shape-same-charge", Help = "The shape shows the relationship. What does the steepness show?" },
                    new Slip { Option = 3, Code = "distance-for-charge", Help = "Compare the two graphs at the same value of 1/r²." }
                },
                Show = See(1, 0.25, "Sphere B is on the stand. Change between A and B without moving the meter, and compare the arrows."), Prove = See(1, 0.25, "Both charges are on the scene now. Compare the number of field lines of A and B.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Double the distance", Marks = 2, KeepOrder = true, Ask = "At a distance d from sphere A the magnitude of the field is E. What is it at a distance 2d?",
                Options = new[] { "¼E", "½E", "2E", "4E" }, Right = 0, Why = "E ∝ 1/r². If r becomes 2 times as large, r² becomes 4 times as large, and E becomes 4 times as small.",
                Slips = { new Slip { Option = 1, Code = "inverse-not-square", Help = "The distance is squared." }, new Slip { Option = 2, Code = "directly-proportional", Help = "Does the arrow get longer or shorter when you move away?" }, new Slip { Option = 3, Code = "square-not-inverse", Help = "Does the arrow get longer or shorter when you move away?" } },
                Show = See(0, 0.25, "Think about r²: what happens to it when r is doubled? You can test your idea with the meter."), Prove = See(0, 0.5, "The meter is at 0,5 m now. Read E, and then read it at 0,25 m: there it is 4 times as large.")
            });
        }
    }
}
