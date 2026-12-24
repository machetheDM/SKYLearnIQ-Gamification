using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A loaded mine wagon hits an empty one, they couple, and roll a known distance in a known time. 1 unit is 1 m. Right is positive.</summary>
    public class MomentumCocopans : ExamProblem
    {
        const double Hit = 0.6, Half = 0.9, Rail = 0.1, Wheel = 0.19, Place = -0.75;
        double ma, mb, far, time, contact, u;               // kg, m, s, s, m·s⁻¹
        double Slow => far / time;
        double F => mb * Slow / contact;
        double Kick => mb * Slow;

        Prop a, b; MomentumBoard board; Shape small, large; Sign smallName, largeName, before, afterName;
        MomentumArrow va, fa, fb; Shape[] gauge; Sign gaugeName;
        Question fast, force, harder;

        public override string Id => "exam-cocopans";
        public override string Title => "Mine wagons that lock together";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override string Aim => "A loaded wagon hits an empty wagon and they lock together. Work back to the first velocity, and find how force and time are related.";
        public override string[] Problem => new[]
        {
            $"Wagon A in a mine is loaded with ore. Its total mass is {Num(ma)} kg. It rolls to the right on level rails and hits an empty wagon B, which is at rest. The mass of wagon B is {Num(mb)} kg.",
            $"The wagons lock together. The collision lasts {Num(contact)} s. After the collision they move {Num(far)} m to the right in {Num(time)} s at constant velocity.",
            "Ignore all effects of friction. Take right as positive."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 4", "NSC May/June 2023 P1, question 4", "NSC May/June 2017 P1, question 4" };
        public override string Model => "The wheels turn without friction and the rails are level. The force between the wagons is constant while they collide. Real buffers push hardest in the middle of the collision.";
        public override string[] DataSheet => new[] { "p = mv", "F<sub>net</sub>Δt = Δp", "Δp = mv<sub>f</sub> − mv<sub>i</sub>", "v = Δx ÷ Δt" };

        protected override void Build()
        {
            ma = 900 + 50 * Random.Next(0, 5); mb = 300 + 20 * Random.Next(0, 4); time = 1.5; far = Math.Round(time * (1.2 + 0.1 * Random.Next(0, 4)), 2); contact = 0.2 + 0.05 * Random.Next(0, 3);
            u = (ma + mb) * Slow / ma;
            Scene.Room = "MomentumMine"; Scene.Look(0.4, 2.0, 0, 12, 7, 7);
            a = Scene.Add("MomentumCocopan", 0, Rail, 0, 0, "a"); b = Scene.Add("MomentumCocopan", 0, Rail, 0, 0, "b"); b["Ore"].Visible = false; b["Tub"].Colour = "DC2626"; a.Tap = b.Tap = "play";

            board = new MomentumBoard(Scene, 1.75, 3.45, 2.6, 0.72); board.Axes("Same impulse, different time", "Time", "Net force on B", 0, 2.4, 0, 2.6);
            small = board.Bar("2563EB", 0.85); large = board.Bar("EA580C", 0.85);
            MomentumBoard.Stretch(small, board.At(1, 0), board.At(2.2, 1), true); MomentumBoard.Stretch(large, board.At(0.15, 0), board.At(0.15 + 1.2 / 2.2, 2.2), true);
            smallName = board.Words("small force, long time", 1.4, 0.05, 0.26, "1D4ED8"); largeName = board.Words("large force, short time", 0.75, 0.95, 0.26, "C2410C");

            before = Scene.Label($"A: {Num(ma)} kg", 0, 0, 0, 0.24, "1D4ED8"); afterName = Scene.Label($"B: {Num(mb)} kg", 0, 0, 0, 0.24, "B91C1C");
            va = new MomentumArrow(Scene, "v", "059669", "047857", 0.04, 0.22);
            fa = new MomentumArrow(Scene, "F on A", "EA580C", "C2410C", 0.045, 0.22); fb = new MomentumArrow(Scene, "F on B", "EA580C", "C2410C", 0.045, 0.22);
            gauge = Enumerable.Range(0, 3).Select(_ => Scene.Shape("F59E0B")).ToArray();
            gaugeName = Scene.Label($"{Num(far)} m in {Num(time)} s", 0, 0, 0, 0.26, "92400E");
            Ask();
            Timeline(Hit + contact + time, 0.45);
            ReadAfter(fast, "v of A", () => Num(SpeedA(Now)) + " m·s⁻¹"); ReadAfter(force, "Force", () => Num(Touching ? F : 0, 0) + " N");
            Message = "Press Play. The orange line shows how far the wagons move after the collision.";
        }

        bool Touching => Now > Hit && Now < Hit + contact;
        double Share(double t) => Math.Min(1, Math.Max(0, (t - Hit) / contact));
        double SpeedA(double t) => u + (Slow - u) * Share(t);
        double Moved(double from)
        { double t = Now - Hit, c = Math.Min(contact, Math.Max(0, t)); return from * Math.Min(0, t) + from * c + (Slow - from) * c * c / (2 * contact) + Slow * Math.Max(0, t - contact); }

        protected override void Pose(double dt)
        {
            double ax = Place - Half + Moved(u), bx = Place + Half + Moved(0);
            a.At = new V3(ax, Rail, 0); b.At = new V3(bx, Rail, 0);
            foreach (var w in new[] { "WheelsBack", "WheelsFront" }) { a[w].Turn = new V3(0, 0, -(ax - Place) / Wheel * 180 / Math.PI % 360); b[w].Turn = new V3(0, 0, -(bx - Place) / Wheel * 180 / Math.PI % 360); }
            before.At = new V3(ax, 0.85, -0.75); afterName.At = new V3(bx, 0.85, -0.75);
            const double up = 1.72; bool one = Now >= Hit + contact;
            va.Show(new V3((one ? (ax + bx) / 2 : ax) - 0.35, up, 0), new V3(SpeedA(Now) * 0.42, 0, 0), !Touching);
            fa.Show(new V3((ax + bx) / 2 - 0.15, up, 0), new V3(-0.8, 0, 0), Touching); fb.Show(new V3((ax + bx) / 2 + 0.15, up, 0), new V3(0.8, 0, 0), Touching);

            double front = Place + 2 * Half + Slow * contact / 2, reach = Math.Min(far, Math.Max(0, Now - Hit - contact) * Slow);
            void Rod(int i, V3 from, V3 to) => gauge[i].Tube(new[] { from, to }, 0.025);
            Rod(0, new V3(front, 0.05, -1.05), new V3(front + Math.Max(0.01, reach), 0.05, -1.05)); gauge[0].Visible = reach > 0.02;
            Rod(1, new V3(front, 0.05, -1.2), new V3(front, 0.05, -0.9)); Rod(2, new V3(front + far, 0.05, -1.2), new V3(front + far, 0.05, -0.9));
            gaugeName.At = new V3(front + far / 2, 0, -1.95);
            board.Prop.Visible = harder.Closed;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Conservation of momentum", Marks = 2, Ask = "State the principle of conservation of linear momentum in words.",
                Options = MomentumRules.Conservation, Slips = MomentumRules.ConservationSlips(),
                Why = "Two parts are needed for the marks: the total linear momentum is constant, and the system is isolated."
            });
            Questions.Add(fast = new Question
            {
                Number = "1.2", Concept = "Velocity before the collision", Marks = 5, Unit = "m·s⁻¹", Ask = "Calculate the magnitude of the velocity of wagon A immediately before the collision.",
                Answer = () => u,
                Slips =
                {
                    new Slip { Code = "stopped-too-early", Value = () => Slow, Help = "That is the velocity after the collision. Now use conservation of momentum." },
                    new Slip { Code = "forgot-b", Value = () => mb * Slow / ma, Help = "After the collision both wagons move. Use the total mass." },
                    new Slip { Code = "masses-swapped", Value = () => (ma + mb) * Slow / mb, Help = "Wagon A moves before the collision, not wagon B. Check which mass you divide by." },
                    new Slip { Code = "time-over-distance", Value = () => (ma + mb) * (time / far) / ma, Help = "Velocity is displacement ÷ time." }
                },
                Working = () => new[] { $"After the collision: v<sub>f</sub> = Δx ÷ Δt = {Num(far)} ÷ {Num(time)} = {Num(Slow)} m·s⁻¹", "Right is positive. Σp<sub>i</sub> = Σp<sub>f</sub>", "m<sub>A</sub>v<sub>A</sub> + m<sub>B</sub>v<sub>B</sub> = (m<sub>A</sub> + m<sub>B</sub>)v<sub>f</sub>", $"({Num(ma)})v<sub>A</sub> + ({Num(mb)})(0) = ({Num(ma)} + {Num(mb)})({Num(Slow)})", $"v<sub>A</sub> = {Num(u)} m·s⁻¹" },
                Show = Run(() => Hit - 0.3, () => End, "The wagons move together after the collision. First use the distance and the time to find their velocity."),
                Prove = Freeze(() => Hit - 0.3, "Wagon A is on its way to wagon B. Read its velocity at the top of the scene.")
            });
            Questions.Add(force = new Question
            {
                Number = "1.3", Concept = "Average net force on wagon B", Marks = 3, Unit = "N", Ask = "Calculate the magnitude of the average net force that wagon A exerts on wagon B during the collision.",
                Answer = () => F,
                Slips =
                {
                    new Slip { Code = "no-time", Value = () => Kick, Help = "That is the change in momentum of wagon B. Divide it by the time of the collision." },
                    new Slip { Code = "wrong-time", Value = () => Kick / time, Help = "Use the time of the collision, not the time that they move afterwards." },
                    new Slip { Code = "wrong-mass", Value = () => ma * Slow / contact, Help = "Use the mass of the wagon that the net force acts on, with its own change in velocity." },
                    new Slip { Code = "both-masses", Value = () => (ma + mb) * Slow / contact, Help = "The force acts on wagon B only. Use the mass of wagon B." },
                    new Slip { Code = "final-momentum-of-a", Value = () => ma * u / contact, Help = "Wagon A does not stop. Use a change in momentum, final minus initial." }
                },
                Working = () => new[] { "For wagon B, right is positive:", "F<sub>net</sub>Δt = mv<sub>f</sub> − mv<sub>i</sub>", $"F<sub>net</sub>({Num(contact)}) = ({Num(mb)})({Num(Slow)}) − ({Num(mb)})(0)", $"F<sub>net</sub> = {Num(F, 0)} N" },
                Show = Freeze(() => Hit + contact / 2, "The wagons push each other now. Wagon B was at rest. How much does its momentum change?"),
                Prove = Freeze(() => Hit + contact / 2, "This is during the collision. Read the force at the top of the scene.")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Type of collision", Marks = 2, Ask = "Is this collision elastic or inelastic? Choose the answer with the correct reason.",
                Options = new[] { "Inelastic: the total kinetic energy is not conserved", "Inelastic: the total momentum is not conserved", "Elastic: the total momentum is conserved", "Elastic: the wagons have the same velocity after the collision" },
                Why = "When objects lock together, some of the kinetic energy changes to other forms, such as heat and sound. The total momentum is still conserved.",
                Slips =
                {
                    new Slip { Option = 1, Code = "momentum-lost", Help = "The system is isolated, so the total momentum is conserved. Which quantity is not?" },
                    new Slip { Option = 2, Code = "momentum-reason", Help = "Momentum is conserved in every collision of an isolated system. It does not show the type." },
                    new Slip { Option = 3, Code = "same-velocity", Help = "Calculate the total kinetic energy before and after. Is it the same?" }
                }
            });
            Questions.Add(harder = new Question
            {
                Number = "1.5", Concept = "Force and contact time", Marks = 3, Ask = "In another collision the change in momentum of wagon B is the same, but the average net force on it is greater. How does the contact time compare with that of the first collision?",
                Options = new[] { "It is shorter, because Δt = Δp ÷ F<sub>net</sub> and Δp is the same", "It is longer, because Δt is directly proportional to F<sub>net</sub>", "It is the same, because Δp is the same", "It is longer, because a greater force needs more time to act" },
                Why = "F<sub>net</sub>Δt = Δp. When Δp is constant, Δt is inversely proportional to F<sub>net</sub>.",
                Slips =
                {
                    new Slip { Option = 1, Code = "inverse-taken-as-direct", Help = "Write F<sub>net</sub>Δt = Δp. If the product stays the same and one factor grows, what happens to the other one?" },
                    new Slip { Option = 2, Code = "ignored-force", Help = "The product F<sub>net</sub> × Δt is the same. The force changed, so what must happen to the time?" },
                    new Slip { Option = 3, Code = "inverse-taken-as-direct", Help = "A greater force gives the same change in momentum in a different time. Use F<sub>net</sub>Δt = Δp." }
                },
                Show = Freeze(() => Hit + contact / 2, "Think of F<sub>net</sub> × Δt for wagon B. This product must stay the same. Now make the force greater."),
                Prove = Freeze(() => Hit + contact / 2, "The two blocks on the board have the same area, so the impulse is the same. The higher block is narrower.")
            });
        }
    }
}
