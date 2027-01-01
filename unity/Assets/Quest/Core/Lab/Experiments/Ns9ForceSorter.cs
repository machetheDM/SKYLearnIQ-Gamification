using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, forces: name the force, say if it is a contact or a field force, and give the other force of the pair. All nine Term 3
    /// and 4 papers ask it (5.6 %, see docs/natural-sciences-grade-9-plan.md), mostly with a small picture, as here.
    /// </summary>
    public class Ns9ForceSorter : Experiment, IGrade9
    {
        public class Case { public string Name, On, Force; public bool Field; public string Pair; public (string text, string help)[] WrongPairs; }
        const string SameSide = "The two forces of a pair always point in opposite directions.", SameBody = "The two forces of a pair act on two different objects.";
        public static readonly Case[] Cases =
        {
            new Case { Name = "A foot kicks a ball", On = "the force of the foot on the ball", Force = "A push", Pair = "The ball pushes the foot to the left", WrongPairs = new[] { ("The ball pushes the foot to the right", SameSide), ("The ground pushes the ball to the left", "Take the same two things and turn the sentence round.") } },
            new Case { Name = "A crate slides over the ground and slows down", On = "the force of the ground on the crate", Force = "Friction", Pair = "The crate pulls the ground to the right", WrongPairs = new[] { ("The crate pulls the ground to the left", SameSide), ("The crate pulls itself to the right", SameBody) } },
            new Case { Name = "A block hangs on a rope", On = "the force of the rope on the block", Force = "Tension", Pair = "The block pulls the rope down", WrongPairs = new[] { ("Gravity pulls the block down", "That is another force on the block. The pair is between the rope and the block."), ("The block pulls the rope up", SameSide) } },
            new Case { Name = "A heavy block squashes a sponge", On = "the force of the block on the sponge", Force = "Compression", Pair = "The sponge pushes the block up", WrongPairs = new[] { ("The sponge pushes the block down", SameSide), ("The table pushes the sponge up", "That is a pair with the table. Take the block and the sponge.") } },
            new Case { Name = "A ball falls to the ground", On = "the force of the Earth on the ball", Force = "Gravity", Field = true, Pair = "The ball pulls the Earth up", WrongPairs = new[] { ("The air pushes the ball up", "Take the same two things: the Earth and the ball."), ("There is no other force, because the ball doesn't touch the Earth", "Every force has a partner, field forces too.") } },
            new Case { Name = "A magnet pulls nails", On = "the force of the magnet on the nails", Force = "Magnetic force", Field = true, Pair = "The nails pull the magnet down", WrongPairs = new[] { ("The nails push the magnet up", "The magnet and the nails attract each other. Both of them pull."), ("The nails do nothing to the magnet, because only the magnet is magnetic", "Forces always come in pairs of the same size.") } },
            new Case { Name = "A rubbed ruler lifts bits of paper", On = "the force of the ruler on the paper", Force = "Electrostatic force", Field = true, Pair = "The paper pulls the ruler down", WrongPairs = new[] { ("The paper pushes the ruler up", "They attract each other. Both of them pull."), ("Gravity pulls the paper down", "That is another force on the paper. The pair is between the ruler and the paper.") } },
        };
        static readonly Dictionary<string, string> About = new Dictionary<string, string>
        {
            ["A push"] = "Is something being pushed straight by something that touches it?", ["Friction"] = "Friction acts between two surfaces that rub, against the movement.", ["Tension"] = "Tension is the pull in something that is being stretched, such as a rope.",
            ["Compression"] = "Compression is a squeeze. Is something being squashed here?", ["Gravity"] = "Gravity is the pull of a planet, such as the Earth.", ["Magnetic force"] = "Is there a magnet in the picture?", ["Electrostatic force"] = "An electrostatic force needs a charged object, such as a ruler that was rubbed."
        };

        int at, solved; Ns9Steps steps; double clock; Shape arrow, rope, beam, sponge, magnet, magnetRed, nails, ruler, bits, table; Sign label, kind; Prop person, ball, crate, block;
        readonly HashSet<int> seen = new HashSet<int>();

        public override string Id => "ns9-force-sorter";
        public override string Title => "Name that force: contact or field?";
        public override string Topic => "Forces";
        public override string Subject => "Energy";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Name the force in each picture, say if it is a contact force or a field force, and find the other force of the pair.";
        public override string[] Method => new[] { "Look at the red arrow. It shows the force that is asked.", "Name the force. Then ask: do the two things touch?", "Say what the other force of the pair is. Use the same two things, turned round.", "Go through all seven pictures." };
        public override string Model => "Only the force that is asked has an arrow. Other forces act in every picture too, such as gravity. The distances that field forces reach are shown larger than they are.";

        public Case Now => Cases[at]; public Ns9Steps Steps => steps; public int Solved => solved;

        protected override void Build()
        {
            Scene.Room = "AtpForcesField"; person = Scene.Add("Learner", -1.05, 0, 0); ball = Scene.Add("AtpForcesSoccerBall"); ball.Scale = 0.13; crate = Scene.Add("NewtonCrate"); crate.Scale = 0.75; block = Scene.Add("NewtonBlock"); block.Scale = 0.75;
            table = Scene.Shape("A16207").Boxes(new[] { Ns9Draw.Box(0, 0.68, 0, 2.6, 0.08, 1.1), Ns9Draw.Box(-1.2, 0.32, -0.45, 0.09, 0.64, 0.09), Ns9Draw.Box(1.2, 0.32, -0.45, 0.09, 0.64, 0.09), Ns9Draw.Box(-1.2, 0.32, 0.45, 0.09, 0.64, 0.09), Ns9Draw.Box(1.2, 0.32, 0.45, 0.09, 0.64, 0.09) });
            rope = Scene.Shape("D6B370").Tube(new[] { new V3(0, 1.5, 0), new V3(0, 2.6, 0) }, 0.03); beam = Scene.Shape("7C5A3A").Boxes(new[] { Ns9Draw.Box(0, 2.66, 0, 2.4, 0.12, 0.2), Ns9Draw.Box(-1.15, 1.3, 0, 0.12, 2.6, 0.2), Ns9Draw.Box(1.15, 1.3, 0, 0.12, 2.6, 0.2) });
            sponge = Scene.Shape("FACC15").Boxes(new[] { Ns9Draw.Box(0, 0.5, 0, 1, 1, 0.8) });
            magnet = Scene.Shape("2563EB").Boxes(new[] { Ns9Draw.Box(-0.35, 0, 0, 0.7, 0.28, 0.28) }); magnetRed = Scene.Shape("DC2626").Boxes(new[] { Ns9Draw.Box(0.35, 0, 0, 0.7, 0.28, 0.28) });
            nails = Scene.Shape("94A3B8").Boxes(Enumerable.Range(0, 7).Select(i => Ns9Draw.Box(-0.15 + 0.16 * i, -0.04 * (i % 3), 0.05 * (i % 2), 0.04, 0.3, 0.04)));
            ruler = Scene.Shape("38BDF8", 0.85).Boxes(new[] { Ns9Draw.Box(0, 0, 0, 1.7, 0.06, 0.3) }); bits = Scene.Shape("FFFFFF", 1, true).Boxes(Enumerable.Range(0, 12).Select(i => Ns9Draw.Box(-0.7 + 0.13 * i, 0.05 * (i % 3), -0.1 + 0.07 * (i % 4), 0.08, 0.02, 0.06)));
            arrow = Scene.Shape("DC2626", 1, true); label = Scene.Label("", 0, 2.95, 0, 0.2); kind = Scene.Label("", 0, 0, 0, 0.18, "B91C1C");
            steps = new Ns9Steps(this, Random) { End = () => { solved++; seen.Add(at); return seen.Count == Cases.Length ? "You have done all seven. " + steps.Went : "Take the next picture."; } };
            Button("next", "Next picture", () => Open((at + 1) % Cases.Length), true).Visible = () => steps.Finished;
            Open(0); Ask();
        }

        void Open(int i)
        {
            at = i; clock = 0; var c = Now; var names = Cases.Select(x => x.Force).Where(f => f != c.Force).OrderBy(_ => Random.Next()).Take(3).Select(f => (f, About[f])).ToArray();
            steps.Begin(new[]
            {
                Ns9Steps.Move($"Name {c.On}.", $"{Ns9Draw.Low(c.On)} is {(c.Force == "A push" ? "a push" : c.Force == "Gravity" || c.Force == "Friction" || c.Force == "Tension" || c.Force == "Compression" ? Ns9Draw.Low(c.Force) : (c.Force[0] == 'E' ? "an " : "a ") + Ns9Draw.Low(c.Force))}", c.Force, names),
                Ns9Steps.Ordered("Is it a contact force or a field force?", c.Field ? "a field force, because it acts without touching" : "a contact force, because the two things touch", new[] { "A contact force", "A field force" }, c.Field ? 1 : 0, _ => c.Field ? "Look at the gap between the two things. They don't touch, and the force still acts." : "Look where the force acts. The two things must touch each other."),
                Ns9Steps.Move("Forces come in pairs. What is the other force of this pair?", Ns9Draw.Low(c.Pair), c.Pair, c.WrongPairs)
            }, c.Name + ".");
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, phone ? 1.6 : 1.5, 0, phone ? 7.9 : 7.6, 4, 6); clock = (clock + dt) % (at == 4 ? 1.9 : 4); double t = clock;
            person.Visible = at == 0; ball.Visible = at == 0 || at == 4; crate.Visible = at == 1; block.Visible = at == 2 || at == 3; table.Visible = at == 3 || at == 5 || at == 6; rope.Visible = beam.Visible = at == 2; sponge.Visible = at == 3; magnet.Visible = magnetRed.Visible = nails.Visible = at == 5; ruler.Visible = bits.Visible = at == 6;
            V3 from = V3.Zero, along = V3.Zero;
            if (at == 0)
            {   // the leg swings, then the ball goes
                double swing = t < 0.5 ? -40 * t / 0.5 : t < 0.7 ? -40 + 75 * (t - 0.5) / 0.2 : t < 1.6 ? 35 * (1.6 - t) / 0.9 : 0; person["ThighR"].Turn = new V3(0, 0, swing); double x = t < 0.68 ? 0 : Math.Min(2.2, 2.4 * (t - 0.68)); ball.At = new V3(-0.5 + x, 0.13, 0); ball.Turn = new V3(0, 0, -x * 200);
                from = new V3(-0.35 + x, 0.13, -0.2); along = t > 0.62 && t < 1.2 ? new V3(0.9, 0, 0) : V3.Zero; if (along.X == 0) { from = new V3(-0.35, 0.13, -0.2); if (t < 0.62) along = new V3(0.9, 0, 0); }
            }
            else if (at == 1) { double x = -1.3 + 1.8 * (1 - Math.Pow(1 - Math.Min(1, t / 2.4), 2)); crate.At = new V3(x, 0, 0); from = new V3(x - 0.35, 0.12, -0.62); along = new V3(-0.95, 0, 0); }
            else if (at == 2) { block.At = new V3(0, 0.5, 0); from = new V3(0.16, 1.5, -0.2); along = new V3(0, 0.95, 0); }
            else if (at == 3) { double s = 0.62 + 0.38 * Math.Exp(-3 * Math.Max(0, t - 0.5)) * (t < 0.5 ? 0 : 1) + (t < 0.5 ? 0.38 : 0); sponge.At = new V3(0, 0.72, 0); sponge.Scale = new V3(1 + (1 - s) * 0.5, s * 0.6, 1); block.At = new V3(0, 0.72 + s * 0.6, 0); from = new V3(0.62, 0.72 + s * 0.6 + 0.55, -0.35); along = new V3(0, -0.95, 0); }
            else if (at == 4) { double y = Math.Max(0.13, 2.4 - 4.9 * Math.Max(0, t - 0.6) * Math.Max(0, t - 0.6) * 0.5); ball.At = new V3(0, y, 0); ball.Turn = V3.Zero; from = new V3(0.3, y + 0.1, -0.1); along = t > 1.5 ? V3.Zero : new V3(0, -Math.Min(0.8, y), 0); }
            else if (at == 5) { double near = Math.Min(1, t / 1.5); magnet.At = magnetRed.At = new V3(0, 2.35 - 0.55 * near, 0); double lift = t < 1.5 ? 0 : Math.Min(1, (t - 1.5) * 3); nails.At = new V3(0, 0.9 + 0.58 * lift, 0); from = new V3(1, 0.95 + 0.2 * lift, -0.1); along = new V3(0, 0.7, 0); }
            else { double near = Math.Min(1, t / 1.5); ruler.At = new V3(0, 2.0 - 0.5 * near, 0); double lift = t < 1.5 ? 0 : Math.Min(1, (t - 1.5) * 2.5); bits.At = new V3(0, 0.76 + 0.55 * lift, 0); from = new V3(1.1, 0.85, -0.1); along = new V3(0, 0.65, 0); }
            arrow.Visible = along.Length > 0.05; if (arrow.Visible) { arrow.At = from; arrow.Arrow(V3.Zero, along, 0.045); }
            label.Text = Now.Name; label.At = new V3(0, at == 2 ? 3.0 : 2.85, 0); kind.Visible = steps.Done > 0; kind.Text = Now.Force + (steps.Done > 1 ? Now.Field ? ": a field force" : ": a contact force" : ""); kind.At = at <= 1 ? from + new V3(at == 0 ? 0.5 : -0.5, 0.38, 0) : at <= 3 ? from + new V3(1.0, 0.3, 0) : at == 4 ? new V3(0, 0.55, -1.2) : new V3(0, 0.35, -0.8);
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("Contact or field", 4, "Say what kind of force each one is.", "Contact forces need two things that touch. Gravity, magnetic and electrostatic forces act over a distance.", new[] { "Force", "Kind" },
                new[] { "The pull of the Earth on a satellite | [0]", "The brakes that rub against a bicycle wheel | [1]", "A compass needle that turns to the north | [2]", "A cable that pulls a broken car | [3]" },
                Ns9Ask.Trend("Does the satellite touch the Earth?", 1, "contact force", "field force"), Ns9Ask.Trend("The brakes and the wheel rub against each other.", 0, "contact force", "field force"), Ns9Ask.Trend("Nothing touches the needle to turn it.", 1, "contact force", "field force"), Ns9Ask.Trend("The cable is tied to the car.", 0, "contact force", "field force")));
            Questions.Add(Ns9Ask.Pick("Force pairs", 2, "You push against a wall with a force of 50 N to the right. What does the wall do?", "The forces of a pair have the same size and opposite directions, and act on different objects.",
                "It pushes you with 50 N to the left", ("Nothing, because a wall can't push", "no-pair", "You can feel it on your hands. Every force has a partner."), ("It pushes you with a smaller force to the left", "smaller", "The two forces of a pair always have the same size."), ("It pushes you with 50 N to the right", "same-side", "Then you would fall into the wall. Which way does it push?")));
            Questions.Add(Ns9Ask.Pick("What a force can do", 1, "Which of these can a force NOT do?", "A force can change how something moves and change its shape. It can't change the amount of matter.",
                "Change the mass of an object", ("Change the shape of an object", "shape", "Think of the sponge."), ("Change the direction in which an object moves", "direction", "Think of a wind that blows a ball to the side."), ("Make an object move faster", "speed", "Think of the foot and the ball.")));
            Questions.Add(Ns9Ask.Pick("Balanced forces", 2, "Two teams pull a rope with equal forces in opposite directions. What happens to the rope, and why?", "Equal forces in opposite directions are balanced. The net force is zero, so nothing changes.",
                "It stays where it is, because the net force is zero", ("It moves to the stronger team, because one team always wins", "unequal", "The forces are equal here."), ("It moves, because there are two forces on it", "two-forces", "Two forces can balance each other."), ("It stays where it is, because there are no forces on it", "no-force", "Both teams pull hard. Add the two forces, with their directions.")));
        }
    }
}
