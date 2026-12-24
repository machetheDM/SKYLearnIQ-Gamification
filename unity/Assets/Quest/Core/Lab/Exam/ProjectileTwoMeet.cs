using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Ball A goes up from the ground and passes P on its way down. Then ball B goes up, and they pass each other at Q. 1 unit is 1 m. Up is positive, from the ground.</summary>
    public class ProjectileTwoMeet : ProjectileProblem
    {
        double up, passing, q, AX, BX;                      // m·s⁻¹, m·s⁻¹ downwards at P, m
        double TP => (up + passing) / G;
        double P => (up * up - passing * passing) / (2 * G);
        double AtQ => Math.Sqrt(passing * passing + 2 * G * (Rounded(P) - q));      // speed of A at Q, as a learner works it out
        double Fall => (Rounded(AtQ) - passing) / G;
        double Launch => q / Rounded(Fall) + G * Rounded(Fall) / 2;
        // The same without rounding, for the scene.
        double Tau => (-passing + Math.Sqrt(passing * passing + 2 * G * (P - q))) / G;
        double TQ => TP + Tau;
        double V0 => q / Tau + G * Tau / 2;

        ProjectileBall a, b; ProjectileChart chart; ProjectileLevel levelA, levelB; Sign pName, bSpeed;
        Question timeP, heightP, launch, sketch;

        public override string Id => "exam-two-balls-meet";
        public override string Title => "Two balls from the ground pass each other";
        public override string Aim => "Ball A is on its way down when ball B is shot up. They pass each other in the air. Find when, where and how fast.";
        public override string[] Problem => new[]
        {
            $"A machine on a sports field shoots ball A vertically upwards from the ground with a speed of {Num(up)} m·s⁻¹. On its way down, ball A passes point P with a speed of {Num(passing)} m·s⁻¹.",
            "At the moment that ball A passes point P on its way down, a second machine shoots ball B vertically upwards from the ground.",
            $"The two balls pass each other at point Q, which is {Num(q)} m above the ground.",
            "Ignore the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 3", "NSC May/June 2023 P1, question 3", "NSC May/June 2022 P1, question 3", "NSC November 2015 P1, question 3" };
        public override string Model => "There is no air friction. The balls are drawn larger than they are and move along two lines next to each other, so that they can pass.";

        protected override void Build()
        {
            do { up = 17 + Random.Next(0, 6); passing = 4.5 + 0.5 * Random.Next(0, 7); q = 5 + Random.Next(0, 5); } while (P < 13 || P - q < 5 || V0 < G * Tau + 1 || up == 20);
            double top = up * up / (2 * G), k = (top + 6.5) / 28.8;
            Scene.Room = "ProjectileField"; Home(0, (top + 1.6) / 2, 48 * k);
            Scene.Add("ProjectileMast", -13.6 * k, 0, 1.2); AX = -9.6 * k; BX = -5.4 * k;
            foreach (double x in new[] { AX, BX }) { var m = Scene.Add("ProjectileLauncher", x, 0, 0); m.Scale = Letter * 1.05; m.Tap = "play"; }
            a = new ProjectileBall(Scene, AX, Letter, 0.2, Blue, "A"); b = new ProjectileBall(Scene, BX, Letter, 0.2, Orange, "B");
            Ask();

            foreach (var (y, colour) in new[] { (P, "7C3AED"), (q, "B45309") })
                Scene.Shape(colour, 1, true).Lines(new[] { (new V3(-13.6 * k, y, 0.6), new V3(BX + 1.6 * k, y, 0.6)) }, Letter * 0.05);
            pName = Scene.Label("P", -13.6 * k, P, 0.4, Letter, "6D28D9"); Scene.Label("Q", -12.4 * k, q, 0.4, Letter, "92400E");
            Span(-15.2 * k, 0, q, Num(q) + " m", 0.2, side: Letter * 0.6);
            bSpeed = Scene.Label("", BX, -Letter * 1.0, -0.6, Letter, "047857");

            Func<bool> drawn = () => sketch.Closed;
            chart = new ProjectileChart(Scene, Letter, 0.6 * k, 14 * k, 0, top, TQ, 0, top, "Position (m)", false);
            chart.Blank(drawn);
            chart.Value(P, () => Num(P), TP, drawn); chart.Value(q, () => Num(q), TQ, drawn); chart.Time(TP, () => Num(TP), P, drawn);
            chart.Curve(Blue, A, 0, TQ, false, drawn, "A", 0.3, 0, nameSide: -1.2); chart.Curve(Orange, B, TP, TQ, false, drawn, "B", 0.4, -0.3, nameSide: 0.9);
            levelA = new ProjectileLevel(Scene, Letter, Blue); levelB = new ProjectileLevel(Scene, Letter, Orange);

            Timeline(TQ, known: () => launch.Closed && timeP.Closed);
            Message = "Press Play. Ball A passes P twice. Ball B starts when A passes P the second time.";
        }

        double A(double t) => up * t - G * t * t / 2;
        double B(double t) => t < TP ? 0 : V0 * (t - TP) - G * (t - TP) * (t - TP) / 2;

        protected override void Pose(double dt)
        {
            a.Show(A(Now), up - G * Now, turn: -160 * Now); b.Show(B(Now), V0 - G * (Now - TP), Now >= TP - 1e-9, 160 * Now);
            Scene.Dots.Clear(); Trail(A, AX, 0, Now, 0.1, Blue); Trail(B, BX, TP, Now, 0.1, Orange);
            pName.Text = heightP.Closed ? "P: " + Num(P) + " m" : "P"; bSpeed.Text = launch.Closed ? Num(Launch) + " m·s⁻¹" : "";
            chart.Show(Now); levelA.Show(sketch.Closed, AX, chart.At(Now, A(Now))); levelB.Show(sketch.Closed && Now >= TP, BX, chart.At(Now, B(Now)));
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define a projectile", Marks = 2, Ask = "What is a projectile?",
                Options = new[] { "An object on which the only force acting is the gravitational force", "Motion in which the only force acting is the gravitational force", "An object that moves through the air at a constant velocity", "An object that keeps moving upwards because of the force of the throw" },
                Why = "A projectile is an object that got a starting velocity. After that, the only force that acts on it is the gravitational force.",
                Slips =
                {
                    new Slip { Option = 1, Code = "free-fall-definition", Help = "That is the definition of free fall. Free fall is a motion, but a projectile is an object." },
                    new Slip { Option = 2, Code = "constant-velocity", Help = "Watch the velocity arrow of ball A. Is it constant?" },
                    new Slip { Option = 3, Code = "force-of-throw", Help = "The machine stops pushing the ball when the ball leaves it." }
                },
                Show = Watch(() => 0, () => TP, "The machine does not touch ball A any more. Which force changes its velocity?")
            });
            Questions.Add(timeP = new Question
            {
                Number = "1.2.1", Concept = "Time to P on the way down", Marks = 3, Unit = "s", Ask = "Use equations of motion only. Ball A is at P for the second time when it comes down. Calculate the time from its launch to this moment.",
                Answer = () => TP,
                Slips =
                {
                    new Slip { Code = "p-on-the-way-up", Value = () => (up - passing) / G, Help = "That is the time when the ball passes P on its way up. On the way down its velocity has the opposite sign." },
                    new Slip { Code = "time-to-top", Value = () => up / G, Help = "That is the time to the highest point. The ball must still come down to P." }
                },
                Working = () => new[] { "Up is positive. On the way down the velocity at P is negative.", "v<sub>f</sub> = v<sub>i</sub> + aΔt", $"−{Num(passing)} = {Num(up)} + (−9,8)Δt", $"Δt = {Num(TP)} s" },
                Show = Stop(() => TP, "Ball A is at P, on its way down. Compare the direction of its velocity now with its direction at the start.")
            });
            Questions.Add(heightP = new Question
            {
                Number = "1.2.2", Concept = "Height of P", Marks = 3, Unit = "m", Ask = "How high above the ground is P? Calculate this height.",
                Answer = () => P,
                Slips =
                {
                    new Slip { Code = "highest-point", Value = () => up * up / (2 * G), Help = "That is the height of the highest point, where the velocity is zero. The ball is moving at P." },
                    new Slip { Code = "below-the-top", Value = () => passing * passing / (2 * G), Help = "That is how far P is below the highest point." }
                },
                Working = () => new[] { "Up is positive.", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", $"(−{Num(passing)})² = ({Num(up)})² + 2(−9,8)Δy", $"Δy = {Num(P)} m" },
                Show = Stop(() => TP, "The purple line shows the height of P. You know the speed of ball A at the ground and at P."),
                Prove = Stop(() => TP, "The sign at P now shows its height.")
            });
            Questions.Add(launch = new Question
            {
                Number = "1.3", Concept = "Speed of ball B", Marks = 5, Unit = "m·s⁻¹", Ask = "Calculate the speed with which ball B is shot upwards.",
                Answer = () => Launch,
                Slips =
                {
                    new Slip { Code = "stops-at-q", Value = () => Math.Sqrt(2 * G * q), Help = "That is for a ball that stops at Q. Ball B is still moving when it passes ball A." },
                    new Slip { Code = "a-from-rest-at-p", Value = () => { double t = Math.Sqrt(2 * (P - q) / G); return q / t + G * t / 2; }, Help = $"Ball A does not start from rest at P. It already moves down at {Num(passing)} m·s⁻¹." },
                    new Slip { Code = "whole-time", Value = () => q / TQ + G * TQ / 2, Help = "Ball B starts later than ball A. Use only the time from P to Q." }
                },
                Working = () => new[]
                {
                    "Ball A from P to Q, down is positive:", $"v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy = ({Num(passing)})² + 2(9,8)({Num(P)} − {Num(q)}), so v<sub>f</sub> = {Num(AtQ)} m·s⁻¹",
                    $"v<sub>f</sub> = v<sub>i</sub> + aΔt: {Num(AtQ)} = {Num(passing)} + 9,8Δt, so Δt = {Num(Fall)} s",
                    "Ball B from the ground to Q in the same time, up is positive:", $"Δy = v<sub>i</sub>Δt + ½aΔt²: {Num(q)} = v<sub>i</sub>({Num(Fall)}) + ½(−9,8)({Num(Fall)})²", $"v<sub>i</sub> = {Num(Launch)} m·s⁻¹"
                },
                Show = Watch(() => TP, () => TQ, "A falls from P to Q while B rises from the ground to Q. Both take the same time. Start with the ball that you know more about."),
                Prove = Watch(() => TP, () => TQ, "The number under machine B is its starting speed. The balls meet exactly at Q.")
            });
            Questions.Add(sketch = new Question
            {
                Number = "1.4", Concept = "Position–time graphs of two balls", Marks = 5, Ask = "On the same set of axes, sketch position–time graphs of ball A and ball B on paper, from the moment that ball A is shot until both balls are at Q. The ground is the zero position and up is positive. Then choose every statement that is true of your graphs.",
                Options = new[] { "The graph of ball A starts at 0, curves up and then curves down", "The graph of ball B starts on the time axis, at the time when ball A is at P", $"The two graphs meet at a position of {Num(q)} m", "The graph of ball B starts at the height of P", "The two graphs meet where the graph of ball A is highest" },
                Rights = new[] { 0, 1, 2 },
                Why = "Two balls are at the same place at the same time where their position–time graphs meet. Here that is at Q. Ball B starts from the ground, so its graph starts at zero, but later than the graph of ball A.",
                Slips =
                {
                    new Slip { Option = 3, Code = "b-starts-at-p", Help = "Ball A is at P at that moment. Where is ball B?" },
                    new Slip { Option = 4, Code = "meet-at-top", Help = "Is ball A at its highest point when the balls pass each other?" }
                },
                Show = Watch(() => 0, () => TQ, "Follow the height of each ball. When does ball B leave the ground?"),
                Prove = Watch(() => 0, () => TQ, "The dots on the graphs move with the balls, and they meet at Q.")
            });
        }
    }
}
