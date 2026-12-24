using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Ball A is thrown up from a roof and ball B is thrown down later. They land together. 1 unit is 1 m. Up is positive, from the ground.</summary>
    public class ProjectileTwoFromRoof : ProjectileProblem
    {
        // B's delay (s), speed of A up and of B down (m·s⁻¹), and the time at which both land (s). Each set works out exactly.
        static readonly (double wait, double up, double down, double land)[] Sets =
        { (1.5, 9.5, 3.05, 3), (1.6, 10, 3.52, 3.2), (1.6, 10.5, 2.94, 3.5), (1.8, 10.5, 4.98, 3.2), (1.8, 11, 4.46, 3.6), (1.8, 11.5, 3.46, 3.6), (2, 12.5, 3.5, 3.5), (1.6, 11, 1.52, 3.2) };
        double wait, up, down, land, Edge, AX, BX;
        double Roof => G * land * land / 2 - up * land;
        double Top => Rounded(Roof) + Rounded(up * up / (2 * G));

        ProjectileBall a, b; Figure thrower; ProjectileChart position, velocity; ProjectileLevel levelA, levelB; LabChoice kind; Sign roofName;
        Question time, roof, high, sketch;

        public override string Id => "exam-two-balls-roof";
        public override string Title => "Two balls from a roof land together";
        public override string Aim => "Ball A is thrown up and ball B is thrown down later. Both hit the ground at the same time. Work from their position–time graphs.";
        public override string[] Problem => new[]
        {
            $"Sipho stands on the roof of a building. He throws ball A vertically upwards from the top edge of the building with a speed of {Num(up)} m·s⁻¹.",
            $"He throws ball B vertically downwards from the same height with a speed of {Num(down)} m·s⁻¹, {Num(wait)} s after he threw ball A. Both balls hit the ground at the same moment, t seconds after ball A was thrown.",
            "The position–time graphs of the two balls are shown next to the building. Up is positive and the ground is the zero position.",
            "Ignore the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 3", "NSC November 2019 P1, question 3", "NSC November 2017 P1, question 3", "NSC May/June 2016 P1, question 3", "NSC February/March 2016 P1, question 3" };
        public override string Model => "There is no air friction. The balls are drawn larger than they are, and next to each other so that you can see both. Real balls would move along the same line.";

        protected override void Build()
        {
            (wait, up, down, land) = Sets[Random.Next(Sets.Length)];
            Scene.Room = "ProjectileTown"; double top = Roof + up * up / (2 * G), k = (top + 6.5) / 28.8;           // a taller building needs a wider view
            Home(0, (top + 1.6) / 2, 48 * k); Edge = -8.2 * k; AX = Edge + 1.6 * k; BX = Edge + 4.6 * k;
            Scene.Add("ProjectileTower", Edge, Roof, -1.2);
            thrower = new Figure(Scene.Add("Learner", Edge - 0.62, Roof - 1.1, 0)); thrower.Prop.Tap = "play";
            a = new ProjectileBall(Scene, AX, Letter, 0.2, Blue, "A"); b = new ProjectileBall(Scene, BX, Letter, 0.2, Orange, "B");
            Ask();

            double end = Math.Max(G * land - up, down + G * (land - wait));
            Func<bool> yes = () => sketch.Closed;
            position = new ProjectileChart(Scene, Letter, 0.6 * k, 14 * k, 0, top, land, 0, top, "Position (m)", false);
            position.Value(top, () => high.Closed ? Num(Top) : "Y", up / G); position.Value(Roof, () => roof.Closed ? Num(Roof) : "Z", wait);
            position.Time(land, () => time.Closed ? Num(land) : "t"); position.Time(wait, () => Num(wait), Roof);
            position.Curve(Blue, A, 0, land, name: "A", nameAt: 0.6, nameUp: 0.6, nameSide: 0.9); position.Curve(Orange, B, wait, land, name: "B", nameAt: 0.4, nameUp: -0.5, nameSide: -0.9);
            velocity = new ProjectileChart(Scene, Letter, 0.6 * k, 14 * k, 3.4 * k, top * 0.86, land, -end, up, "Velocity (m·s⁻¹)", timeBelow: true);
            velocity.Value(up, () => Num(up)); velocity.Value(-down, () => "−" + Num(down), wait);
            velocity.Time(wait, () => Num(wait), -down, side: 1); velocity.Time(land, () => Num(land), -end, side: 1);
            velocity.Curve(Blue, t => up - G * t, 0, land, true, name: "A", nameAt: 0.72, nameUp: -0.7, nameSide: -0.8); velocity.Curve(Orange, t => -down - G * (t - wait), wait, land, true, name: "B", nameAt: 0.5, nameUp: 0.7, nameSide: 0.8);
            levelA = new ProjectileLevel(Scene, Letter, Blue); levelB = new ProjectileLevel(Scene, Letter, Orange);
            roofName = Span(Edge - 2.72, 0, Roof, "Z", -2, "0F172A");

            Timeline(land, known: () => time.Closed);
            kind = Choice("kind", "Graph", new[] { "Position", "Velocity" }); kind.Visible = yes;
            Message = "Press Play. Each dot on the graphs moves with its ball.";
        }

        double A(double t) => Roof + up * t - G * t * t / 2;
        double B(double t) => t < wait ? Roof : Roof - down * (t - wait) - G * (t - wait) * (t - wait) / 2;

        protected override void Pose(double dt)
        {
            thrower.Pose(new V3(0, 0.83, 0), new V3(0.06, 0.08, 0), new V3(-0.06, 0.08, 0), 6);
            double swing = Math.Min(1, Now * 5), other = Math.Max(0, Math.Min(1, (Now - wait) * 5 + 1));
            thrower.Arm("R", 62 + 70 * swing, 34 - 25 * swing); thrower.Arm("L", 95 - 45 * other, 30 - 20 * other);
            a.Show(A(Now), up - G * Now, turn: -160 * Now); b.Prop.Visible = Now >= wait - 1e-9; b.Show(B(Now), -down - G * (Now - wait), Now >= wait, 160 * Now);
            Scene.Dots.Clear(); Trail(A, AX, 0, Now, 0.1, Blue); Trail(B, BX, wait, Now, 0.1, Orange);
            roofName.Text = roof.Closed ? Num(Roof) + " m" : "Z";
            position.On = kind.Index == 0; velocity.On = !position.On; position.Show(Now); velocity.Show(Now);
            levelA.Show(position.On, AX, position.At(Now, A(Now))); levelB.Show(position.On && Now >= wait, BX, position.At(Now, B(Now)));
        }

        Action Position(Action show) => () => { kind.Set(0); show(); };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Velocity and acceleration at the highest point", Marks = 2, Ask = "What are the velocity and the acceleration of ball A at its highest point?",
                Options = new[] { "Velocity: zero. Acceleration: 9,8 m·s⁻² downwards", "Velocity: zero. Acceleration: zero", "Velocity: zero. Acceleration: 9,8 m·s⁻² upwards", $"Velocity: {Num(up)} m·s⁻¹ upwards. Acceleration: 9,8 m·s⁻² downwards" },
                Why = "At the highest point the ball stops for a moment, but the gravitational force still acts on it. If the acceleration were zero too, the ball would stay there.",
                Slips =
                {
                    new Slip { Option = 1, Code = "zero-acceleration-at-top", Help = "Does the gravitational force stop at the highest point?" },
                    new Slip { Option = 2, Code = "acceleration-up", Help = "In which direction does the gravitational force act?" },
                    new Slip { Option = 3, Code = "velocity-does-not-change", Help = "That is the velocity at the start. Look at the arrow again." }
                },
                Show = Position(Watch(() => 0, () => up / G, "The picture stops at the highest point. What will ball A do next, and why?"))
            });
            Questions.Add(time = new Question
            {
                Number = "1.2.1", Concept = "Time at which both balls land", Marks = 5, Unit = "s", Ask = "Use equations of motion only. Calculate the value of t on the graph.",
                Answer = () => land,
                Slips =
                {
                    new Slip { Code = "time-of-b", Value = () => land - wait, Help = "That is how long ball B is in the air. The clock started when ball A was thrown." },
                    new Slip { Code = "time-to-top", Value = () => up / G, Help = "That is the time to the highest point." },
                    new Slip { Code = "back-at-roof", Value = () => 2 * up / G, Help = "At that time ball A is back at the roof. It must still fall to the ground." }
                },
                Working = () => new[]
                {
                    "Both balls have the same displacement, from the roof to the ground. Down is positive.",
                    "Δy = v<sub>i</sub>Δt + ½aΔt²",
                    $"Ball A: Δy = −{Num(up)}t + 4,9t²",
                    $"Ball B: Δy = {Num(down)}(t − {Num(wait)}) + 4,9(t − {Num(wait)})²",
                    $"−{Num(up)}t + 4,9t² = {Num(down)}(t − {Num(wait)}) + 4,9(t − {Num(wait)})²",
                    $"t = {Num(land)} s"
                },
                Show = Position(Watch(() => 0, () => land, "Both balls start at the roof and end on the ground at t. So their displacements are the same. For how long does each ball move?")),
                Prove = Position(Stop(() => land, "Both balls touch the ground now. The graph shows the value of t."))
            });
            Questions.Add(roof = new Question
            {
                Number = "1.2.2", Concept = "Height of the building", Marks = 3, Unit = "m", Ask = "Calculate the value of Z on the graph.",
                Answer = () => Roof,
                Slips =
                {
                    new Slip { Code = "from-rest", Value = () => G * land * land / 2, Help = "Ball A was not dropped. It has a starting velocity upwards." },
                    new Slip { Code = "same-signs", Value = () => up * land + G * land * land / 2, Help = "The starting velocity of ball A is upwards and g is downwards. Give them opposite signs." }
                },
                Working = () => new[] { "Use ball A. Down is positive.", "Δy = v<sub>i</sub>Δt + ½aΔt²", $"Δy = (−{Num(up)})({Num(land)}) + ½(9,8)({Num(land)})²", $"Δy = {Num(Roof)} m, so Z = {Num(Roof)} m" },
                Show = Position(Stop(() => 0, "Z is the position of the ball at the start. Which height is that on the building?")),
                Prove = Position(Stop(() => 0, "Z is the height of the building."))
            });
            Questions.Add(high = new Question
            {
                Number = "1.2.3", Concept = "Greatest height above the ground", Marks = 4, Unit = "m", Ask = "Calculate the value of Y on the graph.",
                Answer = () => Top,
                Slips = { new Slip { Code = "height-above-roof", Value = () => up * up / (2 * G), Help = "That is the height above the roof. The zero position is the ground." } },
                Working = () => new[] { "From the roof to the highest point v<sub>f</sub> = 0. Up is positive.", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", $"0 = ({Num(up)})² + 2(−9,8)Δy, so Δy = {Num(up * up / (2 * G))} m", $"Y = {Num(Roof)} + {Num(up * up / (2 * G))} = {Num(Top)} m" },
                Show = Position(Stop(() => up / G, "Ball A is at its highest point. Y is measured from the ground, not from the roof.")),
                Prove = Position(Stop(() => up / G, "The graph now shows the value of Y."))
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.3", Concept = "Velocity–time graphs of two balls", Marks = 4, Ask = "On the same set of axes, sketch velocity–time graphs of ball A and ball B on paper, while they are in free fall. Up is positive. Then choose every statement that is true of your graphs.",
                Options = new[] { "The graphs are two parallel straight lines", $"The graph of ball A starts at {Num(up)} m·s⁻¹ and crosses the time axis", $"The graph of ball B starts at time {Num(wait)} s, below the time axis", "The graphs meet at time t, because the balls land together", "Both graphs end at zero, because the balls stop on the ground" },
                Rights = new[] { 0, 1, 2 },
                Why = "Both balls have an acceleration of −9,8 m·s⁻², so the gradients are the same and the lines never meet. The balls land together, but with different velocities.",
                Slips =
                {
                    new Slip { Option = 3, Code = "position-for-velocity", Help = "The position graphs meet at t. Do the balls have the same velocity at t?" },
                    new Slip { Option = 4, Code = "zero-at-ground", Help = "Look at the velocity arrows just before the balls hit the ground." }
                },
                Show = Position(Watch(() => 0, () => land, "Watch the size and the direction of the two velocity arrows.")),
                Prove = Watch(() => 0, () => land, "These are the velocity–time graphs. The dots move with the balls.", () => kind.Set(1))
            });
        }
    }
}
