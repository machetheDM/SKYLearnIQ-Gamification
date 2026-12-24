using System;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A bullet stops inside a block on a trolley that moves towards it. 1 unit is 10 cm. Right is positive. The picture's clock
    /// is not the real clock: the bullet's flight and the 1,5 ms inside the block are stretched so that they can be seen.
    /// </summary>
    public class MomentumBulletBlock : ExamProblem
    {
        const double Mouth = -4.5, Face = -1.1, Line = 1.75, Deck = 0.35, HalfBlock = 2;
        const double Wait = 1.8, Flight = 3.0, Inside = 6.2, Roll = 8.7;        // s of the picture
        const double Early = 0.25;                          // s, real time before the bullet leaves the barrel
        double mb, mt, vt, push, contact;                   // kg, kg, m·s⁻¹ (its size, to the left), N, s
        double After => push * contact / mt - vt;
        double Bullet => After + push * contact / mb;
        double Fly => (Face - Mouth) / 10 / Bullet;
        double Late => Math.Min(0.4, 0.2 / After);

        Prop trolley, bullet, barrel; MomentumBoard board;
        Shape hole; Shape[] bars; double hollow = -1;
        MomentumArrow onBullet, onBlock, speedBullet, speedBlock; Sign bulletName, blockName;
        Emitter chips;
        Question law, together, fast;

        public override string Id => "exam-bullet-block";
        public override string Title => "A bullet stops inside a moving trolley";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override string Aim => "A bullet and a trolley move towards each other. Use the force and the time to find the velocities.";
        public override string[] Problem => new[]
        {
            $"In a laboratory a wooden block is fixed to a trolley. The total mass of the block and the trolley is {Num(mt)} kg. The trolley moves to the left at a constant velocity of {Num(vt)} m·s⁻¹.",
            $"A bullet of mass {Num(mb, 3)} kg is fired horizontally to the right, towards the trolley. It enters the block and comes to rest inside it, relative to the block, in {Num(contact, 4)} s.",
            $"During this time the trolley exerts an average net force of {Num(push)} N on the bullet. The trolley and the bullet then move together to the right.",
            "Ignore friction, and the rotation of the wheels. Take right as positive."
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P1, question 4", "NSC November 2019 P1, question 4", "NSC February/March 2015 P1, question 4" };
        public override string Model => "The force inside the block is constant. The bullet is drawn larger than it is, and the block is cut open. The picture shows the short moments of the flight and the impact much more slowly than the rest.";
        public override string[] DataSheet => new[] { "p = mv", "F<sub>net</sub>Δt = Δp", "Δp = mv<sub>f</sub> − mv<sub>i</sub>", "E<sub>k</sub> = ½mv²" };

        protected override void Build()
        {
            mb = new[] { 0.01, 0.012, 0.015 }[Random.Next(3)]; mt = new[] { 2.5, 3, 3.5 }[Random.Next(3)]; vt = new[] { 0.4, 0.5, 0.6 }[Random.Next(3)]; contact = 0.0015;
            push = 100 * Math.Round(mb * (320 + 10 * Random.Next(0, 5)) / contact / 100);
            Scene.Look(0.3, 3.7, 0, 20, 8, 8);
            Scene.Add("TrolleyTrack")["Buffers"].Visible = false;
            barrel = Scene.Add("MomentumBarrel", Mouth); trolley = Scene.Add("MomentumBlockTrolley"); bullet = Scene.Add("MomentumBullet"); barrel.Tap = trolley.Tap = "play";
            hole = Scene.Shape("4A3218"); hole.Parent = trolley;
            chips = Scene.Emit(new Emitter { Colour = "D9B47A", Size = 0.06, Life = 0.7, Spread = 0.05, Wander = 1.2, Gravity = 4, Alpha = 1, Speed = new V3(-1.6, 1, -0.6) });
            onBullet = new MomentumArrow(Scene, "F on bullet", "EA580C", "C2410C", 0.07, 0.4); onBlock = new MomentumArrow(Scene, "F on block", "EA580C", "C2410C", 0.07, 0.4);
            speedBullet = new MomentumArrow(Scene, "v", "059669", "047857", 0.06, 0.38); speedBlock = new MomentumArrow(Scene, "v", "059669", "047857", 0.06, 0.38);
            blockName = Scene.Label($"{Num(mt)} kg", 0, 0, 0, 0.42, "B91C1C"); bulletName = Scene.Label($"{Num(mb, 3)} kg", 0, 0, 0, 0.42, "92400E");

            board = new MomentumBoard(Scene, 1.9, 5.95, 2.4, 0.9);
            board.Words("Momentum: right is up, left is down", 0, 1.78, 0.34);
            board.Line("334155", 0.035, new V3(-2.6, 0, 0), new V3(2.6, 0, 0));
            string[] names = { "Bullet", "Trolley", "Total" }, colours = { "C2410C", "DC2626", "7C3AED" };
            bars = colours.Select(c => board.Bar(c)).ToArray();
            for (int i = 0; i < 3; i++) board.Words(names[i], -1.7 + 1.7 * i, -1.8, 0.36, colours[i]);

            Ask();
            Timeline(Roll);
            var clock = Controls.OfType<LabSlider>().First(c => c.Id == "time");
            clock.Label = "Real time, from the moment of the hit"; clock.Format = t => Num(Real(t) * 1000, Math.Abs(Real(t)) < 0.01 ? 1 : 0) + " ms";
            ReadAfter(together, "Trolley", () => Num(Trolley(Real(Now))) + " m·s⁻¹"); ReadAfter(fast, "Bullet", () => Num(Shot(Real(Now)), 1) + " m·s⁻¹");
            Message = "Press Play. The picture becomes very slow when the bullet flies and when it is inside the block.";
        }

        /// <summary>The real time in seconds from the moment that the bullet touches the block.</summary>
        double Real(double t)
        {
            if (t < Wait) return -Fly - Early * (1 - t / Wait);
            if (t < Flight) return -Fly * (1 - (t - Wait) / (Flight - Wait));
            if (t < Inside) return contact * (t - Flight) / (Inside - Flight);
            return contact + Late * (t - Inside) / (Roll - Inside);
        }
        double Trolley(double t) => t < 0 ? -vt : t < contact ? -vt + (After + vt) * t / contact : After;
        double Shot(double t) => t < -Fly ? 0 : t < 0 ? Bullet : t < contact ? Bullet + (After - Bullet) * t / contact : After;
        double BlockAt(double t) => Face + HalfBlock + 10 * (t < 0 ? -vt * t : t < contact ? -vt * t + (After + vt) * t * t / (2 * contact) : (After - vt) / 2 * contact + After * (t - contact));
        double NoseAt(double t) => t < -Fly ? Mouth - 0.1 : t < 0 ? Face + 10 * Bullet * t : t < contact ? Face + 10 * (Bullet * t + (After - Bullet) * t * t / (2 * contact)) : BlockAt(t) + Deep - HalfBlock;
        double Deep => 10 * (Bullet + vt) / 2 * contact;    // units

        protected override void Pose(double dt)
        {
            double t = Real(Now), x = BlockAt(t), nose = NoseAt(t), depth = Math.Max(0, nose - (x - HalfBlock));
            trolley.At = new V3(x, Deck, 0);
            foreach (var w in new[] { "WheelsFront", "WheelsBack" }) trolley[w].Turn = new V3(0, 0, -(x - Face) / 0.24 * 180 / Math.PI % 360);
            bullet.At = new V3(nose, Line, -0.22); bullet.Visible = t >= -Fly;
            hole.Visible = depth > 0.05;
            if (hole.Visible && Math.Abs(depth - hollow) > 0.02) { hollow = depth; hole.Tube(new[] { new V3(-HalfBlock, 1.4, -0.03), new V3(-HalfBlock + depth, 1.4, -0.03) }, 0.13, 10); }
            bool inside = t > 0 && t < contact;
            chips.At = new V3(x - HalfBlock, Line, -0.2); chips.Rate = Playing && inside ? 26 : 0;

            const double size = 1.9;
            onBullet.Show(new V3(x - 0.45, 3.3, -0.4), new V3(-size, 0, 0), inside); onBlock.Show(new V3(x + 0.45, 3.3, -0.4), new V3(size, 0, 0), inside);
            speedBullet.Show(new V3(nose - 0.6, Line + 0.45, -0.3), new V3(1.8, 0, 0), t >= -Fly && t <= 0);
            double v = Trolley(t); speedBlock.Show(new V3(x, 2.95, -0.4), new V3(v * 2, 0, 0), !inside);
            blockName.At = new V3(x + 0.2, 0.98, -0.8);
            bulletName.At = t < -Fly ? new V3(Mouth - 0.9, 2.75, -0.3) : new V3(nose - 0.3, Line - 0.55, -0.6); bulletName.Visible = t <= 0;

            board.Prop.Visible = law.Closed;
            double pb = mb * Shot(t), pt = mt * v; if (t < -Fly) pb = 0;
            double k = 1.35 / (mb * Bullet); double[] p = { pb, pt, pb + pt };
            for (int i = 0; i < 3; i++) { double c = -1.7 + 1.7 * i; MomentumBoard.Stretch(bars[i], new V3(c - 0.4, 0, 0), new V3(c + 0.4, p[i] * k, 0)); }
        }

        void Ask()
        {
            Questions.Add(law = new Question
            {
                Number = "1.1", Concept = "Conservation of momentum", Marks = 2, Ask = "State the principle of conservation of linear momentum in words.",
                Options = MomentumRules.Conservation, Slips = MomentumRules.ConservationSlips(),
                Why = "The marks are for “total linear momentum” and for “isolated system”. An isolated system has no net external force.",
                Show = Run(() => Flight - 0.3, () => Inside, "The bullet and the trolley are the system. They push only on each other."),
                Prove = Run(() => Flight, () => Inside, "Watch the bars. The bullet loses momentum and the trolley gains it. The total does not change.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Force of the bullet on the trolley", Marks = 1, Ask = "Write down the magnitude and the direction of the average net force that the bullet exerts on the trolley.",
                Options = new[] { $"{Num(push)} N to the right", $"{Num(push)} N to the left", $"Less than {Num(push)} N to the right, because the bullet is smaller", $"More than {Num(push)} N to the right, because the bullet is faster" },
                Why = "Newton's third law: the bullet and the trolley exert forces on each other that are equal in magnitude and opposite in direction.",
                Slips =
                {
                    new Slip { Option = 1, Code = "same-direction", Help = "The trolley pushes the bullet to the left. What does Newton's third law say about the other force?" },
                    new Slip { Option = 2, Code = "small-object-small-force", Help = "Mass does not matter in Newton's third law." },
                    new Slip { Option = 3, Code = "fast-object-large-force", Help = "Speed does not matter in Newton's third law." }
                },
                Show = Freeze(() => Flight + 0.02, "The bullet touches the block now. Think of the two objects as a pair: each one pushes the other."),
                Prove = Freeze(() => (Flight + Inside) / 2, "The two orange arrows have the same length and opposite directions.")
            });
            Questions.Add(together = new Question
            {
                Number = "1.3", Concept = "Velocity after the collision", Marks = 4, Unit = "m·s⁻¹", Ask = "Calculate the magnitude of the velocity of the trolley and the bullet after the collision.",
                Answer = () => After,
                Slips =
                {
                    new Slip { Code = "no-direction", Value = () => After + 2 * vt, Help = "The trolley first moves to the left. Its initial velocity is negative." },
                    new Slip { Code = "started-at-rest", Value = () => After + vt, Help = "That is the change in velocity. The trolley was not at rest before the collision." }
                },
                Working = () => new[] { "For the trolley, right is positive:", "F<sub>net</sub>Δt = mv<sub>f</sub> − mv<sub>i</sub>", $"({Num(push)})({Num(contact, 4)}) = ({Num(mt)})[v<sub>f</sub> − (−{Num(vt)})]", $"v<sub>f</sub> = {Num(After)} m·s⁻¹, to the right" },
                Show = Run(() => 0, () => Inside, "Look at the trolley only. Which way does it move before the hit? Which way does the bullet push it?"),
                Prove = Freeze(() => Inside + 0.4, "The bullet and the trolley move together. Read the velocity at the top of the scene.")
            });
            Questions.Add(fast = new Question
            {
                Number = "1.4", Concept = "Velocity of the bullet", Marks = 4, Unit = "m·s⁻¹", Ask = "Calculate the magnitude of the velocity with which the bullet hits the block.",
                Answer = () => Bullet,
                Slips =
                {
                    new Slip { Code = "no-direction", Value = () => ((mt + mb) * After + mt * vt) / mb - 2 * mt * vt / mb, Help = "The trolley's initial momentum is to the left. Give it a negative sign." },
                    new Slip { Code = "trolley-at-rest", Value = () => (mt + mb) * After / mb, Help = "The trolley also had momentum before the collision." }
                },
                Working = () => new[] { "Right is positive. Σp<sub>i</sub> = Σp<sub>f</sub>", "m<sub>b</sub>v<sub>b</sub> + m<sub>t</sub>v<sub>t</sub> = (m<sub>b</sub> + m<sub>t</sub>)v<sub>f</sub>", $"({Num(mb, 3)})v<sub>b</sub> + ({Num(mt)})(−{Num(vt)}) = ({Num(mb, 3)} + {Num(mt)})({Num(After, 3)})", $"v<sub>b</sub> = {Num(Bullet, 1)} m·s⁻¹", $"Or use F<sub>net</sub>Δt = Δp for the bullet: (−{Num(push)})({Num(contact, 4)}) = ({Num(mb, 3)})({Num(After, 3)} − v<sub>b</sub>)" },
                Within = 0.025,
                Show = Freeze(() => (Wait + Flight) / 2, "This is before the collision. Which two objects have momentum now, and in which directions?"),
                Prove = Freeze(() => (Wait + Flight) / 2, "The bullet is in the air. Read its velocity at the top of the scene.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Elastic or inelastic", Marks = 2, Ask = "Is this collision elastic or inelastic? Choose the answer with the right reason.",
                Options = new[]
                {
                    "Inelastic: the total kinetic energy after the collision is less than before it", "Inelastic: the total momentum after the collision is less than before it",
                    "Elastic: the total momentum is conserved", "Elastic: no energy leaves the bullet and the block"
                },
                Why = "The bullet does work to make a path into the wood. Kinetic energy changes to heat, sound and a change of shape.",
                Slips =
                {
                    new Slip { Option = 1, Code = "momentum-lost", Help = "There is no net external force, so the total momentum stays the same." },
                    new Slip { Option = 2, Code = "momentum-reason", Help = "Momentum is conserved in elastic and in inelastic collisions. Which other quantity must you compare?" },
                    new Slip { Option = 3, Code = "heat-is-kinetic", Help = "Kinetic energy has changed to heat inside the block." }
                },
                Show = Run(() => Flight, () => Inside, "The bullet makes a path into the wood. What does it lose while it does this?")
            });
        }
    }
}
