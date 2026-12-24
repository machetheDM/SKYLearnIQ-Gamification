using System;
using static Quest.Text;
using static Quest.Lab.ElectrostaticsField;
using static Quest.Lab.ElectrostaticsText;

namespace Quest.Lab
{
    /// <summary>
    /// Two hanging balls: one gets a charge, attracts the neutral one, shares its charge and is pushed away. Each thread is
    /// drawn 3,6 units long, and the hooks are 1,7 units apart, so the scale depends on the values in the problem.
    /// </summary>
    public class HangingBallsShare : ExamProblem
    {
        const double Long = 3.6, Hooks = 1.7, Top = 5.9, Charged = 1, Meet = 2.4, Leave = 4, Stop = 9;
        double mass, angle, gap;                // kg, degrees at rest, m between the centres at rest
        double Weight => mass * G;
        double Push => Weight * Math.Tan(angle * Math.PI / 180);
        double Each => gap * Math.Sqrt(Push / K);           // C on each ball after they touch
        double Moved => Each / E;                           // electrons

        ElectrostaticsBall a, b; Prop hookA, hookB; Shape threadA, threadB, arc, upright; Sign angleName; ElectrostaticsSpan between;
        ElectrostaticsArrow weight, tension, push, pushB;
        Question forces, force, initial;

        public override string Id => "exam-hanging-share";
        public override string Title => "Hanging balls that touch and push apart";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override string Aim => "A charged ball touches a neutral ball. Use the angle of the threads to find how much charge it had.";
        public override string[] Problem => new[]
        {
            $"Two identical polystyrene balls, A and B, hang from a wooden beam on light, inextensible, insulating threads of the same length. Each ball has a mass of {Num(mass * 1000)} g and a thin metal coating. Both balls are neutral.",
            "Ball B is given a negative charge. The balls then attract each other, touch, and move apart.",
            $"The balls come to rest with their centres {Num(gap * 100)} cm apart. Each thread then makes an angle of {Num(angle)}° with the vertical."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P1, question 7", "NSC February/March 2016 P1, question 7" };
        public override string Model => "The balls are drawn larger than they are. No charge leaks into the air, and the balls swing for a shorter time than real ones would. Each minus sign stands for very many electrons. The arrow of the electrostatic force is drawn too long, so that you can see it.";
        public override string[] DataSheet => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", "F<sub>g</sub> = mg", "n = Q/e", "k = 9,0 × 10⁹ N·m²·C⁻²", "g = 9,8 m·s⁻²", "e = 1,6 × 10⁻¹⁹ C", "1 nC = 10⁻⁹ C" };

        protected override void Build()
        {
            mass = 0.0001 * Random.Next(3, 9); angle = Random.Next(8, 13); gap = 0.01 * Random.Next(8, 13);
            Scene.Look(0, 3.3, 0, 14.8, 8, 5);
            Scene.Add("ElectrostaticsFrame"); hookA = Scene.Add("ElectrostaticsHook", -Hooks / 2, Top - 0.15); hookB = Scene.Add("ElectrostaticsHook", Hooks / 2, Top - 0.15);
            hookA.Tap = hookB.Tap = "play";
            a = new ElectrostaticsBall(Scene, "A", false, true); b = new ElectrostaticsBall(Scene, "B", false, true); a.Ball.Tap = b.Ball.Tap = "play";
            threadA = Scene.Shape("334155"); threadB = Scene.Shape("334155"); foreach (var t in new[] { threadA, threadB }) t.Tube(new[] { V3.Zero, new V3(0, -Long, 0) }, 0.018, 6);
            threadA.At = new V3(-Hooks / 2, Top - 0.15, 0); threadB.At = new V3(Hooks / 2, Top - 0.15, 0);
            upright = Scene.Shape("64748B", 1, true); upright.Tube(new[] { V3.Zero, new V3(0, -Long * 0.8, 0) }, 0.012, 5); upright.At = threadA.At;
            arc = Scene.Shape("0F172A", 1, true); angleName = Scene.Label(Num(angle) + "°", 0, 0, 0, 0.36);
            var bend = new V3[9]; for (int i = 0; i < 9; i++) { double t = angle * Math.PI / 180 * i / 8; bend[i] = new V3(-Math.Sin(t), -Math.Cos(t), 0) * (Long * 0.62); }
            arc.Tube(bend, 0.02, 5); arc.At = threadA.At;
            between = new ElectrostaticsSpan(Scene);
            weight = new ElectrostaticsArrow(Scene, "Fg", "B45309"); tension = new ElectrostaticsArrow(Scene, "T", "2563EB"); push = new ElectrostaticsArrow(Scene, "FE", "047857"); pushB = new ElectrostaticsArrow(Scene, "FE", "047857");
            Ask();
            Timeline(Stop, 1);
            ReadAfter(force, "Force on each ball", () => Now > Leave ? Sci(Push) + " N" : "–");
            ReadAfter(initial, "Charge on B", () => Now < Charged ? "0" : Now < Leave - 0.6 ? Num(-2 * Each * 1e9) + " nC" : Num(-Each * 1e9) + " nC");
            Message = "Press Play. Ball B gets a charge, and then the balls move.";
        }

        /// <summary>The angle of each thread from the vertical, in degrees. Outwards is positive.</summary>
        double Swing(double t)
        {
            double touch = Math.Asin((Hooks / 2 - 0.3) / (Long + 0.3)) * 180 / Math.PI;     // the surfaces meet
            if (t < Charged) return 0;
            if (t < Meet) { double k = (t - Charged) / (Meet - Charged); return -touch * k * k * k; }
            if (t < Leave) return -touch;
            double s = t - Leave, end = Math.Pow(s / (Stop - Leave), 4); return angle + (-touch - angle) * Math.Exp(-1.15 * s) * (1 - end) * (Math.Cos(3.1 * s) + 1.15 / 3.1 * Math.Sin(3.1 * s));
        }

        protected override void Pose(double dt)
        {
            double t = Now, turn = Swing(t), r = turn * Math.PI / 180; bool rest = t >= Stop - 1e-6;
            var atA = threadA.At + new V3(-Math.Sin(r), -Math.Cos(r), 0) * (Long + 0.3); var atB = threadB.At + new V3(Math.Sin(r), -Math.Cos(r), 0) * (Long + 0.3);
            threadA.Turn = new V3(0, 0, -turn); threadB.Turn = new V3(0, 0, turn);
            a.Put(atA, -0.5, -0.5); b.Put(atB, -0.5, 0.5); a.Ball.Turn = threadA.Turn; b.Ball.Turn = threadB.Turn;
            double share = t < Meet + 0.2 ? 0 : Math.Min(1, (t - Meet - 0.2) / 1.1);
            b.Charge(t < Charged * 0.5 ? 0 : -(int)Math.Round(10 - 5 * share));
            if (t < Charged || share > 0) a.Charge(-(int)Math.Round(5 * share)); else a.Polarise(new V3(1, 0, 0));      // plus charges of A turn to B

            angleName.Visible = arc.Visible = upright.Visible = rest; angleName.At = upright.At + new V3(-Math.Sin(r / 2), -Math.Cos(r / 2), 0) * (Long * 0.62 - 0.34);
            angleName.At += new V3(0.42, 0, 0);
            between.Visible = rest; double low = atA.Y - 1.35; between.Set(new V3(atA.X, low, 0), new V3(atB.X, low, 0), V3.Up, Num(gap * 100) + " cm");

            const double Scale = 1.55;         // the weight is this long
            bool on = rest && forces.Closed; double fe = Scale * Math.Tan(r);
            weight.Show(atA, new V3(0, -Scale, 0), on, new V3(0.42, -0.3, 0)); tension.Show(atA, new V3(Math.Sin(r), Math.Cos(r), 0) * (Scale / Math.Cos(r)), on, new V3(-0.36, 0.1, 0));
            push.Show(atA + new V3(-0.3, 0, 0), new V3(-Math.Max(0.5, fe), 0, 0), on, new V3(-0.1, 0.4, 0)); pushB.Show(atB + new V3(0.3, 0, 0), new V3(Math.Max(0.5, fe), 0, 0), on, new V3(0.1, 0.4, 0));

            // Electrons cross from B to A while the balls touch.
            Scene.Dots.Clear();
            if (t > Meet + 0.1 && t < Leave - 0.2) for (int i = 0; i < 8; i++)
            {
                double k = (t * 0.8 + i / 8.0) % 1;
                Scene.Dots.Add(new Dot { At = V3.Lerp(atB, atA, k) + new V3(0, 0.22 * Math.Sin(i * 2.4) * Math.Sin(Math.PI * k), -0.36), Size = 0.06, Alpha = 1, Colour = "1D4ED8", Bright = true });
            }
        }

        void Ask()
        {
            string f = Sci(Push), n = Num(gap), one = Num(Each * 1e9);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Charging by electrons", Marks = 1, KeepOrder = true, Ask = "Ball B is given a negative charge. Are electrons added to B or removed from B?",
                Options = new[] { "Added to B", "Removed from B" }, Right = 0,
                Why = "Electrons are negative. A ball with more electrons than protons is negative.",
                Slips = { new Slip { Option = 1, Code = "protons-moved", Help = "Protons stay in the atoms. Which particles can move, and what is their charge?" } },
                Show = Run(() => 0, () => Charged, "B was neutral. Watch it get its negative charge.")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Why the balls repel", Marks = 2, Ask = "Why do the balls move apart after they touch?",
                Options = new[]
                {
                    "Electrons move from B to A when they touch, so both balls are negative and repel each other",
                    "Protons move from A to B when they touch, so both balls are neutral and fall back",
                    "All the electrons of B move to A, so A repels the empty ball B",
                    "The electrons move into the threads, so the balls no longer attract each other"
                },
                Why = "Identical balls share the charge equally. Both have the same negative charge, and like charges repel.",
                Slips =
                {
                    new Slip { Option = 1, Code = "protons-moved", Help = "Protons can't move from ball to ball. And neutral balls would hang straight down." },
                    new Slip { Option = 2, Code = "all-charge-moves", Help = "The balls are identical. Why would one ball keep nothing?" },
                    new Slip { Option = 3, Code = "charge-lost", Help = "The threads are insulators." }
                },
                Show = Run(() => Meet - 0.6, () => Leave + 1.2, "Look at the signs on both balls before, during and after the contact.")
            });
            Questions.Add(ElectrostaticsWords.Coulomb("1.3", Freeze(() => Stop, "The balls are at rest. The charge on each ball and the distance between them decide how hard they repel.")));
            Questions.Add(forces = new Question
            {
                Number = "1.4", Concept = "Forces on a hanging charged ball", Marks = 3, Ask = "Draw a free-body diagram of ball A at rest. Then choose every force that acts on A.",
                Options = new[] { "The tension in the thread, along the thread and away from the ball", "The weight of the ball, straight down", "The electrostatic force of B on A, horizontal and away from B", "A normal force of the beam, straight up", "A net force towards B" },
                Rights = new[] { 0, 1, 2 },
                Why = "Three forces act on A. The ball is at rest, so the net force is zero. Don't draw components in place of the forces, and don't add other forces.",
                Slips =
                {
                    new Slip { Option = 3, Code = "extra-normal-force", Help = "The beam doesn't touch the ball. What does touch it?" },
                    new Slip { Option = 4, Code = "net-force-at-rest", Help = "The ball is at rest. How large is the net force?" }
                },
                Show = Freeze(() => Stop, "A is at rest. What touches it? What pulls or pushes it without touching?"),
                Prove = Freeze(() => Stop, "The arrows show the three forces on A: tension T, weight Fg and the electrostatic force FE.")
            });
            Questions.Add(force = new Question
            {
                Number = "1.5", Concept = "Electrostatic force from the angle", Marks = 3, Unit = "× 10⁻⁴ N", Ask = "Calculate the magnitude of the electrostatic force on ball A at rest. Type only the number that goes before × 10⁻⁴ N.",
                Answer = () => Push * 1e4,
                Slips =
                {
                    new Slip { Code = "sin-for-tan", Value = () => Weight * Math.Sin(angle * Math.PI / 180) * 1e4, Help = "The weight is the vertical side of the triangle of forces, not the longest side." },
                    new Slip { Code = "tan-upside-down", Value = () => Weight / Math.Tan(angle * Math.PI / 180) * 1e4, Help = "The angle is between the thread and the vertical. Which side is opposite it?" },
                    new Slip { Code = "weight-for-force", Value = () => Weight * 1e4, Help = "That is the weight. The electrostatic force is horizontal." },
                    new Slip { Code = "gram-not-kilogram", Value = () => Push * 1e7, Help = "Change the mass to kilograms." }
                },
                Working = () => new[]
                {
                    "At rest: T cos θ = mg and T sin θ = F<sub>E</sub>, so F<sub>E</sub> = mg tan θ", $"F<sub>E</sub> = ({Sci(mass)})(9,8)(tan {Num(angle)}°)", $"F<sub>E</sub> = {Num(Push * 1e4)} × 10⁻⁴ N"
                },
                Show = Freeze(() => Stop, "The ball is at rest, so the vertical part of T balances the weight, and the horizontal part of T balances the electrostatic force."),
                Prove = Freeze(() => Stop, "The three forces are in balance. Read the electrostatic force on the scene.")
            });
            Questions.Add(initial = new Question
            {
                Number = "1.6", Concept = "Charge before contact", Marks = 4, Unit = "nC", Ask = "Calculate the magnitude of the charge that ball B had before it touched ball A. Give your answer in nC (1 nC = 10⁻⁹ C).",
                Answer = () => 2 * Each * 1e9,
                Slips =
                {
                    new Slip { Code = "charge-after-contact", Value = () => Each * 1e9, Help = "That is the charge on each ball after they touched. How much did B have before it shared?" },
                    new Slip { Code = "no-square-root", Value = () => Each * Each * 1e18, Help = "Q × Q = Q². Take the square root." }
                },
                Working = () => new[]
                {
                    "After contact the balls have equal charges: F = kQ²/r²", $"{f} = (9 × 10⁹)Q²/({n})²", $"Q = {one} × 10⁻⁹ C on each ball", $"Before contact all of it was on B: 2 × {one} = {Num(2 * Each * 1e9)} nC"
                },
                Show = Run(() => Charged, () => Leave, "Count the minus signs on B before the contact, and on A and B after it."),
                Prove = Freeze(() => Meet - 0.05, "This is just before the balls touch. Read the charge on B. Then press Carry on: B keeps half of it.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Number of electrons", Marks = 3, Unit = "× 10¹⁰ electrons", Ask = "Calculate the number of electrons that moved from B to A. Type only the number that goes before × 10¹⁰.",
                Answer = () => Moved / 1e10,
                Slips = { new Slip { Code = "all-electrons-moved", Value = () => 2 * Moved / 1e10, Help = "Only half of the charge moved to A." }, new Slip { Code = "divided-upside-down", Value = () => E / Each * 1e10, Help = "n = Q/e. The answer must be a very large number." } },
                Working = () => new[] { $"A was neutral, and now has a charge of {one} nC. This charge came from B.", "n = Q/e", $"n = ({one} × 10⁻⁹)/(1,6 × 10⁻¹⁹)", $"n = {Num(Moved / 1e10)} × 10¹⁰ electrons" },
                Show = Run(() => Meet, () => Leave, "The blue dots are electrons. Each one carries a charge of 1,6 × 10⁻¹⁹ C from B to A.")
            });
        }
    }
}
