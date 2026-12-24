using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Two balls roll towards each other and collide. Only the change in momentum of one of them is given. 1 unit is 10 cm. Right is positive.</summary>
    public class MomentumBallVectors : ExamProblem
    {
        const double Hit = 0.2, Contact = 0.02, Stop = 0.36, Light = 0.6, Ra = 1.2, Rb = 1.4, Scale = 10;
        double mb, ub, ua, change;                          // kg, m·s⁻¹ to the left, m·s⁻¹ to the right, kg·m·s⁻¹
        double EndA => ua - change / Light;
        double EndB => -ub + change / mb;
        double F => change / Contact;

        Prop a, b; MomentumBoard board; VectorArrow first, last, delta; Sign[] names;
        MomentumArrow va, vb, fa, fb; Sign na, nb;
        Question after, force, diagram;

        public override string Id => "exam-ball-vectors";
        public override string Title => "Two balls and a momentum vector diagram";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override string Aim => "Two balls collide head-on. Use the change in momentum of one ball to find the velocity of the other, and draw the momentum vectors.";
        public override string[] Problem => new[]
        {
            $"In a school hall, ball A rolls to the right and ball B rolls to the left. They collide head-on. The mass of ball B is {Num(mb)} kg and its velocity before the collision is {Num(ub)} m·s⁻¹ to the left.",
            $"The collision changes the momentum of ball A by {Num(change)} kg·m·s⁻¹. The balls are in contact for {Num(Contact)} s. After the collision ball A moves to the left.",
            "Ignore all effects of friction. Take right as positive."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 4", "NSC November 2021 P1, question 4", "NSC November 2020 P1, question 4" };
        public override string Model => "The force between the balls is constant while they touch. We ignore friction and the turning of the balls. The picture plays much more slowly than the real collision.";
        public override string[] DataSheet => new[] { "p = mv", "F<sub>net</sub>Δt = Δp", "Δp = mv<sub>f</sub> − mv<sub>i</sub>" };

        protected override void Build()
        {
            mb = 2 + 0.2 * Random.Next(0, 3); ub = 4 + 0.2 * Random.Next(0, 3); ua = 4 + 0.2 * Random.Next(0, 3); change = 5.4 + 0.1 * Random.Next(0, 7);
            Scene.Room = "MomentumGym"; Scene.Look(0, 6.6, 0, 33, 6, 8);
            a = Scene.Add("MomentumBasketball", 0, 0, 0, 0, "a"); b = Scene.Add("MomentumMedicineBall", 0, 0, 0, 0, "b"); a.Tap = b.Tap = "play";

            board = new MomentumBoard(Scene, 2.6, 10.9, 6, 2.05); board.Words("Momentum vectors of ball A", 0, 1.8, 0.34);
            first = board.Arrow("059669", 0.075); last = board.Arrow("2563EB", 0.075); delta = board.Arrow("EA580C", 0.075);
            names = new[] { board.Words("before", 0, 0, 0.32, "047857"), board.Words("after", 0, 0, 0.32, "1D4ED8"), board.Words("change, Δp", 0, 0, 0.32, "C2410C") };

            na = Scene.Label("A", 0, 0, 0, 0.8, "9A3412"); nb = Scene.Label($"B: {Num(mb)} kg", 0, 0, 0, 0.8, "1F2937");
            va = new MomentumArrow(Scene, "v", "059669", "047857", 0.13, 0.75); vb = new MomentumArrow(Scene, "v", "059669", "047857", 0.13, 0.75);
            fa = new MomentumArrow(Scene, "F on A", "EA580C", "C2410C", 0.14, 0.75); fb = new MomentumArrow(Scene, "F on B", "EA580C", "C2410C", 0.14, 0.75);
            Ask();
            Timeline(Stop, 0.08);
            ReadAfter(after, "v of B", () => Num(SpeedB(Now)) + " m·s⁻¹"); ReadAfter(force, "Force", () => Num(Touching ? F : 0, 0) + " N");
            Message = "Press Play. Watch the direction in which each ball moves before and after the collision.";
        }

        bool Touching => Now > Hit && Now < Hit + Contact;
        double Share(double t) => Math.Min(1, Math.Max(0, (t - Hit) / Contact));
        double SpeedA(double t) => ua + (EndA - ua) * Share(t);
        double SpeedB(double t) => -ub + (EndB + ub) * Share(t);
        /// <summary>How far a ball has moved at a time, in units, since the balls touched.</summary>
        static double Moved(double now, double from, double to)
        { double t = now - Hit, c = Math.Min(Contact, Math.Max(0, t)); return Scale * (from * Math.Min(0, t) + from * c + (to - from) * c * c / (2 * Contact) + to * Math.Max(0, t - Contact)); }

        protected override void Pose(double dt)
        {
            double ax = -Ra + Moved(Now, ua, EndA), bx = Rb + Moved(Now, -ub, EndB), overlap = Math.Max(0, Ra + Rb - (bx - ax));
            a.At = new V3(ax, Ra, 0); b.At = new V3(bx, Rb, 0);
            // Each ball is narrower while they press on each other. The balls turn only while they are free, from the moment they lose contact.
            double free = Hit + Contact, squeezed = Ra + Rb - (Ra + Rb + Moved(free, -ub, EndB) - Moved(free, ua, EndA)); free += Math.Max(0, squeezed) / (Scale * (EndB - EndA));
            a["Ball"].Scale = new V3(1 - 0.6 * overlap / Ra, 1, 1); b["Ball"].Scale = new V3(1 - 0.4 * overlap / Rb, 1, 1);
            double Turned(double r, double u, double v) => Now <= Hit ? -Moved(Now, u, v) / r : Now < free ? 0 : -(Moved(Now, u, v) - Moved(free, u, v)) / r;
            a["Ball"].Turn = new V3(0, 0, Turned(Ra, ua, EndA) * 180 / Math.PI % 360); b["Ball"].Turn = new V3(0, 0, Turned(Rb, -ub, EndB) * 180 / Math.PI % 360);
            na.At = new V3(ax, -0.1, -2.6); nb.At = new V3(bx, -0.1, -2.6);
            const double up = 3.6, k = 0.75;
            va.Show(new V3(ax - Math.Sign(SpeedA(Now)) * 1.5, up, 0), new V3(SpeedA(Now) * k, 0, 0), !Touching); vb.Show(new V3(bx - Math.Sign(SpeedB(Now)) * 1.5, up, 0), new V3(SpeedB(Now) * k, 0, 0), !Touching);
            fa.Show(new V3((ax + bx) / 2 - 0.5, up, 0), new V3(-2.8, 0, 0), Touching); fb.Show(new V3((ax + bx) / 2 + 0.5, up, 0), new V3(2.8, 0, 0), Touching);

            board.Prop.Visible = diagram.Closed;
            const double z = -0.22, size = 0.74; double left = -Light * ua * size / 2 + change * size / 2 - 0.35, tip = left + Light * ua * size, end = tip - change * size;
            first.Show(new V3(left, 0.75, z), new V3(tip - left, 0, 0), diagram.Closed); last.Show(new V3(left, -0.1, z), new V3(end - left, 0, 0), diagram.Closed); delta.Show(new V3(tip, -0.95, z), new V3(end - tip, 0, 0), diagram.Closed);
            names[0].At = new V3((left + tip) / 2, 1.12, names[0].At.Z); names[1].At = new V3((left + end) / 2, 0.27, names[1].At.Z); names[2].At = new V3((tip + end) / 2, -0.58, names[2].At.Z);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Definition of momentum", Marks = 2, Ask = "Define the term momentum in words.",
                Options = new[] { "The product of the mass and the velocity of an object", "The product of the mass and the speed of an object", "The product of the net force on an object and the time that it acts", "The product of the mass and the acceleration of an object" },
                Why = "Momentum is a vector, so the definition must say velocity. The direction of the momentum is the direction of the velocity.",
                Slips =
                {
                    new Slip { Option = 1, Code = "speed-not-velocity", Help = "Momentum has a direction. Does speed have a direction?" },
                    new Slip { Option = 2, Code = "impulse-for-momentum", Help = "That is impulse. It is equal to the change in momentum." },
                    new Slip { Option = 3, Code = "force-for-momentum", Help = "That is the net force. Look at the equation p = mv." }
                }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Direction of the change in momentum", Marks = 2, Ask = "In which direction is the change in momentum of ball A?",
                Options = new[] { "To the left, because the net force on ball A is to the left", "To the right, because ball A moves to the right before the collision", "To the right, because ball A pushes ball B to the right", "There is no direction, because it is a change" },
                Why = "The change in momentum is always in the direction of the net force on the object. Ball B pushes ball A to the left.",
                Slips =
                {
                    new Slip { Option = 1, Code = "initial-direction", Help = "That is the direction of the first momentum, not of its change. Which force acts on ball A?" },
                    new Slip { Option = 2, Code = "wrong-object", Help = "That force acts on ball B. Look for the force on ball A." },
                    new Slip { Option = 3, Code = "vector-ignored", Help = "The change in a vector is also a vector: Δp = p<sub>f</sub> − p<sub>i</sub>." }
                },
                Show = Freeze(() => Hit + Contact / 2, "The balls push each other now. Look at the arrow for the force on ball A.")
            });
            Questions.Add(after = new Question
            {
                Number = "1.3", Concept = "Velocity of ball B", Marks = 5, Unit = "m·s⁻¹", Ask = "Calculate the velocity of ball B immediately after the collision. Take right as positive and give the sign.",
                Answer = () => EndB,
                Slips =
                {
                    new Slip { Code = "sign-left-out", Value = () => -EndB, Help = "The size is right. Look at the direction of ball B again. Right is positive." },
                    new Slip { Code = "same-change-for-both", Value = () => -ub - change / mb, Help = "The change in momentum of ball B is opposite to that of ball A." },
                    new Slip { Code = "forgot-initial", Value = () => change / mb, Help = "That is the change in the velocity of ball B. Ball B already moves before the collision." },
                    new Slip { Code = "direction-of-b", Value = () => ub + change / mb, Help = "Ball B moves to the left before the collision. Its first velocity is negative." }
                },
                Working = () => new[] { "Right is positive. For ball A, Δp<sub>A</sub> = −" + Num(change) + " " + MomentumRules.Unit, "Momentum is conserved: Δp<sub>B</sub> = −Δp<sub>A</sub> = +" + Num(change) + " " + MomentumRules.Unit, "Δp<sub>B</sub> = mv<sub>f</sub> − mv<sub>i</sub>", $"{Num(change)} = ({Num(mb)})v<sub>f</sub> − ({Num(mb)})(−{Num(ub)})", $"v<sub>f</sub> = {Num(EndB)} m·s⁻¹, so ball B still moves to the left at {Num(-EndB)} m·s⁻¹" },
                Show = Freeze(() => Hit + Contact / 2, "The two forces are equal and opposite, and they act for the same time. What does this say about the two changes in momentum?"),
                Prove = Run(() => Hit - 0.1, () => Stop, "Ball B becomes slower but keeps its direction. Read its velocity at the top of the scene.")
            });
            Questions.Add(force = new Question
            {
                Number = "1.4", Concept = "Average net force", Marks = 3, Unit = "N", Ask = "Calculate the magnitude of the average net force on ball B during the collision.",
                Answer = () => F,
                Slips =
                {
                    new Slip { Code = "times-time", Value = () => change * Contact, Help = "F<sub>net</sub> = Δp ÷ Δt. You multiplied by the time." },
                    new Slip { Code = "final-momentum", Value = () => mb * -EndB / Contact, Help = "Use the change in momentum, not the final momentum." }, new Slip { Code = "initial-momentum", Value = () => mb * ub / Contact, Help = "Use the change in momentum, not the momentum before the collision." }
                },
                Working = () => new[] { "F<sub>net</sub>Δt = Δp", $"F<sub>net</sub>({Num(Contact)}) = {Num(change)}", $"F<sub>net</sub> = {Num(F, 0)} N" },
                Show = Freeze(() => Hit + Contact / 2, "The force acts only while the balls touch. You know this time and the change in momentum."),
                Prove = Freeze(() => Hit + Contact / 2, "The balls touch now. Read the force at the top of the scene.")
            });
            Questions.Add(diagram = new Question
            {
                Number = "1.5", Concept = "Vector diagram", Marks = 3, Ask = "On paper, draw arrows for the momentum of ball A before the collision, its momentum after the collision, and its change in momentum. Then choose every statement that is true of your diagram.",
                Options = new[] { "The arrow for the momentum before the collision points to the right", "The arrow for the change in momentum points to the left", "The arrow for the change in momentum is the longest", "The arrow for the momentum after the collision is the longest", "All three arrows point to the left" },
                Rights = new[] { 0, 1, 2 },
                Why = "Δp = p<sub>f</sub> − p<sub>i</sub>. Ball A changes its direction, so the length of the arrow for Δp is the sum of the other two lengths.",
                Slips =
                {
                    new Slip { Option = 3, Code = "subtracted-lengths", Help = "Ball A turns around. Its momentum first becomes zero and then grows to the left. How big is the whole change?" },
                    new Slip { Option = 4, Code = "initial-direction", Help = "In which direction does ball A move before the collision?" }
                },
                Show = Run(() => Hit - 0.12, () => Stop, "Watch ball A only. In which direction does it move first, and in which direction after the collision?"),
                Prove = Freeze(() => Stop, "The board shows the three arrows. The orange arrow is as long as the green and the blue arrows together.")
            });
        }
    }
}
