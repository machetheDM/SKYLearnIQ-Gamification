using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A stone dropped from A, which passes B and lands at C. BC is a whole number of times AB. 1 unit is 1 m. Up is positive, from the ground.</summary>
    public class ProjectileDropPast : ProjectileProblem
    {
        // Not 3: then the time for AB is equal to the time that is given.
        static readonly (int times, double second)[] Sets = { (8, 1.4), (8, 1.5), (8, 1.6), (8, 1.7), (15, 1.5), (15, 1.8) };
        int times; double second, Edge, X;                  // BC ÷ AB, s from B to C
        double First => second / (Math.Sqrt(1 + times) - 1);
        double Fall => First + second;
        double Short => G * First * First / 2;
        double Height => G * Fall * Fall / 2;

        ProjectileBall ball; Figure dropper; ProjectileChart chart; ProjectileLevel level; Sign shortName, longName; Shape[] marks; Sign[] markNames;
        Question first, height, atB, sketch;

        public override string Id => "exam-drop-past-point";
        public override string Title => "Dropped past a point on a building";
        public override string Aim => "A stone falls a short distance and then a much longer one. Find the time for the first part, the height and the position–time graph.";
        public override string[] Problem => new[]
        {
            "Ayanda drops a stone from point A at the top of a building. The stone passes point B, which is h metres below A, and then hits the ground at point C.",
            $"The distance from B to C is {times}h metres. The stone takes {Num(second)} s to fall from B to C.",
            "Ignore the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 3", "NSC May/June 2018 P1, question 3", "NSC February/March 2015 P1, question 3" };
        public override string Model => "There is no air friction. The stone is drawn much larger than it is.";

        protected override void Build()
        {
            (times, second) = Sets[Random.Next(Sets.Length)];
            double k = (Height + 6.5) / 28.8; Scene.Room = "ProjectileTown"; Home(0, 11.6 * k, 48 * k); Edge = -9 * k; X = Edge + 1.6 * k;
            Scene.Add("ProjectileTower", Edge, Height, -1.2);
            dropper = new Figure(Scene.Add("Learner", Edge - 0.62, Height - 1.1, 0)); dropper.Prop.Tap = "play";
            ball = new ProjectileBall(Scene, X, Letter, 0.2, "78716C");
            double bar = X + 2.9 * k;
            shortName = Span(bar, Height - Short, Height, "h", colour: "B45309"); longName = Span(bar, 0, Height - Short, times + "h", colour: "6D28D9");
            Scene.Shape(Ink, 1, true).Lines(new[] { (new V3(Edge + 0.2, Height - Short, 0.6), new V3(bar, Height - Short, 0.6)) }, Letter * 0.05);
            foreach (var (n, y) in new[] { ("A", Height + 1.3 * Letter), ("B", Height - Short), ("C", -0.9 * Letter) }) Scene.Label(n, n == "B" ? Edge - 0.4 * Letter : X - (n == "A" ? 0 : 1.2 * Letter), y, -0.3, Letter);
            int steps = (int)Math.Round(Fall / First); marks = new Shape[steps]; markNames = new Sign[steps];
            for (int i = 0; i < steps; i++)
            {
                double y = Height - Short * (i + 1) * (i + 1), above = Height - Short * i * i;
                marks[i] = Scene.Shape("DC2626", 1, true).Lines(new[] { (new V3(X - 1.0 * Letter, y, -0.5), new V3(X + 1.0 * Letter, y, -0.5)) }, Letter * 0.06);
                markNames[i] = Scene.Label(i == 0 ? "h" : 2 * i + 1 + "h", Edge - 2.4 * Letter, (y + above) / 2, -1.4, Letter * 0.9, "B91C1C");
            }
            Ask();

            Func<bool> drawn = () => sketch.Closed;
            chart = new ProjectileChart(Scene, Letter, 0.4 * k, 14 * k, 0, Height, Fall, 0, Height, "Position (m)", false);
            chart.Blank(drawn);
            chart.Value(Height, () => Num(Height), when: drawn); chart.Value(Height - Short, () => Num(Rounded(Height) - Rounded(Short)), First, drawn);
            chart.Time(First, () => Num(First), Height - Short, drawn); chart.Time(Fall, () => Num(Fall), when: drawn);
            chart.Curve(Blue, Y, 0, Fall, false, drawn);
            level = new ProjectileLevel(Scene, Letter, Blue);

            Timeline(Fall, known: () => first.Closed);
            Message = "Press Play. The dots show where the stone was after equal times.";
        }

        double Y(double t) => Height - G * t * t / 2;

        protected override void Pose(double dt)
        {
            dropper.Pose(new V3(0, 0.83, 0), new V3(0.06, 0.08, 0), new V3(-0.06, 0.08, 0), 8);
            dropper.Arm("R", 80, 8); dropper.Arm("L", 30, 40);
            ball.Show(Y(Now), -G * Now);
            Scene.Dots.Clear(); Trail(Y, X, 0, Now, 0.1, "44403C");
            shortName.Text = height.Closed ? Num(Short) + " m" : "h"; longName.Text = atB.Closed ? Num(Rounded(Height) - Rounded(Short)) + " m" : times + "h";
            for (int i = 0; i < marks.Length; i++) { bool on = first.Closed && !height.Closed && Now >= First * (i + 1) - 1e-6; marks[i].Visible = markNames[i].Visible = on; }
            chart.Show(Now); level.Show(sketch.Closed, X, chart.At(Now, Y(Now)));
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define free fall", Marks = 2, Ask = "Define the term free fall.",
                Options = new[] { "Motion during which the only force acting is the gravitational force", "An object on which the only force acting is the gravitational force", "Motion downwards in which air friction balances the weight", "Motion of an object that is dropped and not thrown" },
                Why = "Free fall is a kind of motion. The only force on the stone from A to C is the gravitational force.",
                Slips =
                {
                    new Slip { Option = 1, Code = "projectile-definition", Help = "That is the definition of a projectile, which is an object. Free fall is a motion." },
                    new Slip { Option = 2, Code = "terminal-velocity", Help = "If the forces balance, the object does not accelerate." },
                    new Slip { Option = 3, Code = "only-dropped", Help = "An object that is thrown can be in free fall too." }
                },
                Show = Watch(() => 0, () => Fall, "Nothing touches the stone between A and C. What makes it move faster?")
            });
            Questions.Add(first = new Question
            {
                Number = "1.2", Concept = "Time for the first part", Marks = 4, Unit = "s", Ask = "Use equations of motion only. Calculate the time that the stone takes to fall from A to B.",
                Answer = () => First,
                Slips =
                {
                    new Slip { Code = "at-rest-at-b", Value = () => second / Math.Sqrt(times), Help = "The stone is not at rest at B. Use the motion from A to C, which starts from rest." },
                    new Slip { Code = "time-in-proportion", Value = () => second / times, Help = "The stone speeds up, so the time is not in proportion to the distance." },
                    new Slip { Code = "whole-time", Value = () => Fall, Help = "That is the time from A to C." }
                },
                Working = () => new[]
                {
                    "Let the time from A to B be t. Down is positive and v<sub>i</sub> = 0 at A.",
                    "A to B: Δy = v<sub>i</sub>Δt + ½aΔt², so h = ½(9,8)t²",
                    $"A to C: h + {times}h = {times + 1}h = ½(9,8)(t + {Num(second)})²",
                    $"Divide: {times + 1} = (t + {Num(second)})² ÷ t², so {Num(Math.Sqrt(times + 1))} = (t + {Num(second)}) ÷ t",
                    $"t = {Num(First)} s"
                },
                Show = Watch(() => 0, () => Fall, "The stone starts from rest at A, but it is already moving when it passes B. Which two motions start at A?"),
                Prove = Watch(() => 0, () => Fall, $"The red marks show the stone after each {Num(First)} s. The distances are h, 3h, 5h" + (times > 8 ? ", 7h" : "") + $". After B they add up to {times}h.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Speed at the ground", Marks = 3, Unit = "m·s⁻¹", Ask = "Calculate the speed with which the stone reaches point C.",
                Answer = () => G * Fall,
                Slips =
                {
                    new Slip { Code = "only-second-part", Value = () => G * second, Help = "That is the change in velocity from B to C. The stone already moves at B." },
                    new Slip { Code = "speed-at-b", Value = () => G * First, Help = "That is the speed at B." }
                },
                Working = () => new[] { "From A to C, down is positive:", "v<sub>f</sub> = v<sub>i</sub> + aΔt", $"v<sub>f</sub> = 0 + (9,8)({Num(First)} + {Num(second)})", $"v<sub>f</sub> = {Num(G * Fall)} m·s⁻¹" },
                Show = Stop(() => Fall, "The stone is just about to touch the ground at C. For how long did it speed up?")
            });
            Questions.Add(height = new Question
            {
                Number = "1.4.1", Concept = "Height of A", Marks = 2, Unit = "m", Ask = "Calculate the height above the ground from which the stone is dropped.",
                Answer = () => Height,
                Slips = { new Slip { Code = "only-bc", Value = () => times * Short, Help = "That is the height of B. Use the whole fall from A to C." }, new Slip { Code = "only-h", Value = () => Short, Help = "That is the distance from A to B." } },
                Working = () => new[] { "Down is positive. From A to C:", $"Δy = v<sub>i</sub>Δt + ½aΔt² = 0 + ½(9,8)({Num(Fall)})²", $"Δy = {Num(Height)} m" },
                Show = Stop(() => 0, "The stone falls through both bars, h and " + times + "h.")
            });
            Questions.Add(atB = new Question
            {
                Number = "1.4.2", Concept = "Height of B", Marks = 1, Unit = "m", Ask = "Calculate the height of point B above the ground.",
                Answer = () => Rounded(Height) - Rounded(Short),
                Slips = { new Slip { Code = "distance-below-a", Value = () => Short, Help = "That is how far B is below A." } },
                Working = () => new[] { $"h = ½(9,8)({Num(First)})² = {Num(Short)} m", $"Height of B = {Num(Height)} − {Num(Short)} = {Num(Rounded(Height) - Rounded(Short))} m" },
                Show = Stop(() => First, "The stone is at B now. Which bar shows its height above the ground?"),
                Prove = Stop(() => First, "The purple bar shows the height of B above the ground.")
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.5", Concept = "Position–time graph", Marks = 4, Ask = "Sketch a position–time graph of the stone on paper, from A to C. The ground is the zero position and up is positive. Then choose every statement that is true of your graph.",
                Options = new[] { $"It starts at {Num(Height)} m and ends at 0", "It becomes steeper as time goes on", "It starts at 0 and goes down to negative values", "It is a straight line, because g is constant", "It becomes flat just before the stone reaches the ground" },
                Rights = new[] { 0, 1 },
                Why = "The ground is the zero position, so the graph starts at the height of A. The gradient of a position–time graph is the velocity. The stone gets faster, so the curve becomes steeper.",
                Slips =
                {
                    new Slip { Option = 2, Code = "zero-at-start", Help = "That is right if A is the zero position. Here the ground is zero." },
                    new Slip { Option = 3, Code = "straight-line", Help = "A straight line means a constant velocity." },
                    new Slip { Option = 4, Code = "slows-down", Help = "A flat curve means that the velocity is zero. How fast is the stone just before it lands?" }
                },
                Show = Watch(() => 0, () => Fall, "Look at the dots. How does the distance between them change?"),
                Prove = Watch(() => 0, () => Fall, "The dot on the graph is always at the same height as the stone.")
            });
        }
    }
}
