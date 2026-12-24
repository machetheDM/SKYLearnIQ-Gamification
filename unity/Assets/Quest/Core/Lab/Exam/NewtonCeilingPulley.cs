using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Two blocks on one string over a pulley at the ceiling. The heavy one falls to the ground and the light one flies on. 3 units are 1 m.</summary>
    public class NewtonCeilingPulley : NewtonProblem
    {
        const double Metre = 3, Axle = 9.7, Wheel = 1, Top = 1.29;
        double drop, speed, mb;                             // m, m·s⁻¹, kg
        double A => speed * speed / 2 / drop;
        double MassA => mb * (G - A) / (G + A);
        double Tension => mb * (G - A);
        double Lands => 2 * drop / speed;
        double Extra => speed * speed / 2 / G;
        bool Landed => Now > Lands + 1e-9;

        Prop light, heavy, hoist; NewtonString cord, slack; Sign nameA, heightName, peak; Shape heightLine, peakLine; VectorArrow v; Sign vName;
        Question acceleration, diagram, mass, after, highest;

        public override string Id => "exam-newton-ceiling-pulley";
        public override string Title => "Two blocks over a ceiling pulley";
        public override string Aim => "A heavy block falls and pulls a light one up. Find the light block's mass, and how high it goes after the heavy block lands.";
        public override string[] Problem => new[]
        {
            $"Blocks A and B are joined by a light inextensible string that runs over a frictionless pulley at the ceiling. The mass of block B is {Num(mb)} kg, and the mass of block A is unknown.",
            $"Block A is on the ground, and block B is held at rest with its base {Num(drop)} m above the ground. Block B is then released. It hits the ground at a speed of {Num(speed)} m·s⁻¹ and stays there.",
            "Block A never reaches the pulley. Ignore air friction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2023 P1, question 2", "NSC November 2014 P1, question 2" };
        public override string Model => "The string has no mass and does not stretch, and the pulley turns without friction. The motion is shown slower than real life.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma, F<sub>net</sub> = Δp/Δt", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", "w = mg", "g = 9,8 m·s⁻²" };

        protected override void SetUp()
        {
            Until(() => A > 1.8 && A < 4.2, () => { mb = 4 + 0.5 * Random.Next(0, 9); drop = 1.2 + 0.1 * Random.Next(0, 6); speed = 2 + 0.2 * Random.Next(0, 9); });
            drop = Math.Round(drop, 1); speed = Math.Round(speed, 1);
            Scene.Room = "NewtonHall"; Camera(0, 5.5, 25, 8, 4); ArrowScale = 0.045;
            hoist = Scene.Add("NewtonHoist", 0, Axle); hoist["Beam"].Scale = new V3(2, 1, 0.35); light = Scene.Add("NewtonBlock"); heavy = Scene.Add("NewtonCrate"); heavy.Tap = "look"; cord = new NewtonString(Scene); slack = new NewtonString(Scene);
            heavy.Scale = 1.05; nameA = Scene.Display(light, "Face", 0.34, "FFFFFF"); Scene.Display(heavy, "Face", 0.36, "3B2508").Text = $"B: {Num(mb)} kg";
            heightLine = Scene.Shape("0F766E", 1, true); double h = drop * Metre; heightLine.Tube(new[] { new V3(-0.25, 0, 0), new V3(0.25, 0, 0), V3.Zero, new V3(0, h, 0), new V3(-0.25, h, 0), new V3(0.25, h, 0) }, 0.045, 6); heightLine.At = new V3(2.6, 0.02, 0);
            heightName = Note(Num(drop) + " m", 3.7, h / 2, 0, 0.5, "0F766E");
            peakLine = Scene.Shape("B91C1C", 1, true); peakLine.Tube(new[] { V3.Zero, new V3(1.9, 0, 0) }, 0.045, 6); peak = Note("", 0, 0, 0, 0.46, "B91C1C");
            v = new VectorArrow(Scene, "334155", 0.055); vName = Note("v", 0, 0, 0, 0.5, "334155");

            Pull(new NewtonBody
            {
                Name = "Block A", Prop = light, Middle = new V3(0, 0.6, 0), Depth = 0.9, Closed = () => mass.Closed && (!Landed || after.Closed), NetKnown = () => true, NetAt = new V3(1.0, 0, 0),
                Touches = { new NewtonTouch { Name = "string", From = new V3(0, 1.25, 0), To = new V3(0, 1.25, 0), Label = new V3(0.9, 0.2, 0), Leaves = () => new V3(0, 1, 0) } },
                Forces = { NewtonTablePulley.Known(NewtonForce.Weight(() => MassA * G), 0, 0, () => true), String(1.29) }
            });
            Pull(new NewtonBody
            {
                Name = "Block B", Prop = heavy, Middle = new V3(0, 0.6, 0), Closed = () => diagram.Closed, NetKnown = () => mass.Closed, Quiet = () => Landed, NetAt = new V3(1.3, 0, 0),
                Touches = { new NewtonTouch { Name = "string", From = new V3(0, 1.2, 0), To = new V3(0, 1.2, 0), Label = new V3(0.9, 0.2, 0), Leaves = () => new V3(0, 1, 0) } },
                Forces =
                {
                    NewtonTablePulley.Known(NewtonForce.Weight(() => mb * G), 0, 0, () => true), String(1.2),
                    new NewtonForce { Name = "N", Colour = "2563EB", Ink = "1D4ED8", Now = () => new V3(0, mb * G, 0), At = new V3(0, 1.2, 0), Known = () => true, Acts = () => Landed }
                }
            });
            Ask();
            ReadAfter(highest, "Height of A", () => Num(Height(Now)) + " m");
            Timeline(Lands + speed / G, 0.35);
            Message = "Press Play. Watch block A at the moment when block B reaches the ground.";
        }
        NewtonForce String(double y) => new NewtonForce { Name = "T", Colour = "EA580C", Ink = "C2410C", Now = () => new V3(0, Tension, 0), At = new V3(0, y, 0), Known = () => mass.Closed, Acts = () => !Landed };

        double Height(double t) { if (t <= Lands) return A * t * t / 2; double on = t - Lands; return drop + speed * on - G * on * on / 2; }

        protected override void Place(double dt)
        {
            double up = Height(Now), fallen = Math.Min(up, drop), free = Landed ? up - drop : 0, now = Landed ? speed - G * (Now - Lands) : A * Now;
            light.At = new V3(-Wheel, up * Metre, 0); heavy.At = new V3(Wheel, (drop - fallen) * Metre, 0); hoist["Wheel"].Turn = new V3(0, 0, -fallen * Metre / Wheel * 180 / Math.PI % 360);
            nameA.Text = mass.Closed ? $"A: {Num(MassA)} kg" : "A"; nameA.Size = mass.Closed ? 0.28 : 0.6;
            V3 axle = new V3(0, Axle, 0), left = new V3(-Wheel, Axle, 0), ring = light.Place(new V3(0, Top, 0));
            cord.Through(NewtonString.Round(axle, Wheel, 180, 0).Append(heavy.Place(new V3(0, 1.2, 0))).ToList());
            // The string on the left hangs loose when block A goes up faster than the string is pulled in.
            double length = left.Y - ring.Y, bow = Math.Sqrt(Math.Max(0, free * Metre * length)) * 0.6; slack.Through(Enumerable.Range(0, bow > 0.02 ? 13 : 2).Select(i => { double p = i / (bow > 0.02 ? 12.0 : 1); return V3.Lerp(left, ring, p) + new V3(-bow * Math.Sin(Math.PI * p), 0, 0); }).ToList());
            v.Show(new V3(-Wheel - 1.2, light.At.Y + 0.5, 0), new V3(0, now * 0.6, 0), SeesWhole); vName.Visible = v.Shape.Visible; vName.At = new V3(-Wheel - 1.75, light.At.Y + 0.6 + now * 0.3, 0);
            heightLine.Visible = cord.Shape.Visible = slack.Shape.Visible = SeesWhole; peak.Visible = peakLine.Visible = highest.Closed && SeesWhole; peakLine.At = new V3(-Wheel - 0.95, (drop + Extra) * Metre, -0.6); peak.Text = $"{Num(drop + Extra)} m"; peak.At = new V3(-Wheel - 2.1, (drop + Extra) * Metre, -0.6);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Newton's second law in terms of momentum", Marks = 2, Ask = "Which statement is Newton's second law of motion in terms of momentum?",
                Options = new[]
                {
                    "The net force acting on an object is equal to the rate of change of momentum of the object, in the direction of the net force", "The net force acting on an object is equal to the change in momentum of the object",
                    "The net force acting on an object is equal to the momentum of the object, in the direction of the net force", "The total momentum of an isolated system remains constant"
                },
                Why = "The key words are NET (or resultant) force and RATE of change of momentum: F<sub>net</sub> = Δp/Δt.",
                Slips =
                {
                    new Slip { Option = 1, Code = "left-out-rate", Help = "Look at the formula on the data sheet. By what is Δp divided?" },
                    new Slip { Option = 2, Code = "momentum-for-change", Help = "An object with a constant momentum has no net force on it." },
                    new Slip { Option = 3, Code = "conservation-for-second-law", Help = "That is the principle of conservation of linear momentum." }
                }
            });
            Questions.Add(acceleration = new Question
            {
                Number = "1.2", Concept = "Acceleration from an equation of motion", Marks = 3, Unit = "m·s⁻²", Ask = "Calculate the magnitude of the acceleration of block B while it falls.",
                Answer = () => A,
                Slips =
                {
                    new Slip { Code = "free-fall", Value = () => G, Help = "Block B does not fall freely. The string also pulls it. Use an equation of motion." },
                    new Slip { Code = "forgot-square", Value = () => speed / 2 / drop, Help = "The equation has v<sub>f</sub>²." },
                    new Slip { Code = "left-out-two", Value = () => speed * speed / drop, Help = "Look at the last term again: 2aΔy." }
                },
                Working = () => new[] { "Down is positive. v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", $"({Num(speed)})² = 0² + 2a({Num(drop)})", $"a = {Num(A)} m·s⁻²" },
                Show = Run(() => 0, () => Lands, "Block B starts from rest. You know how far it falls and its speed at the ground.", () => See(0)),
                Prove = Run(() => 0, () => Lands, "The arrow for v grows steadily. Both blocks have accelerations of the same magnitude.", () => See(0))
            });
            Questions.Add(diagram = new Question
            {
                Number = "1.3", Concept = "Free-body diagram of a hanging block", Marks = 2, Ask = "Draw a labelled free-body diagram for block B on paper, while it falls. Then choose every force that acts ON block B.",
                Options = new[] { "Weight, vertically down", "Tension, vertically up", "The weight of block A, vertically up", "A normal force, vertically up", "A force of motion, vertically down" },
                Rights = new[] { 0, 1 },
                Why = "Only the Earth and the string exert forces on B while it falls. The weight is larger than the tension, because B accelerates down.",
                Slips =
                {
                    new Slip { Option = 2, Code = "weight-of-other-body", Help = "The weight of A acts on A. What touches block B?" },
                    new Slip { Option = 3, Code = "normal-without-surface", Help = "No surface touches block B while it falls." },
                    new Slip { Option = 4, Code = "force-of-motion", Help = "Which object would exert this force? Motion is not a force." }
                },
                Show = Freeze(() => Lands * 0.5, "Block B is pulled apart. A force acts at the yellow mark. Which force acts without touching?", () => See(2)),
                Prove = Freeze(() => Lands * 0.5, "Two forces act on B. The arrow for w is longer than the arrow for T.", () => See(2))
            });
            Questions.Add(mass = new Question
            {
                Number = "1.4", Concept = "Mass of a block on a pulley", Marks = 5, Unit = "kg", Ask = "Apply Newton's second law to each block separately, and calculate the mass of block A.",
                Answer = () => MassA,
                Slips =
                {
                    new Slip { Code = "tension-is-weight", Value = () => mb * G / (G + A), Help = "Block B accelerates, so the tension is not equal to its weight." },
                    new Slip { Code = "sign-of-acceleration", Value = () => mb * (G + A) / (G - A), Help = "Block B accelerates down, so its weight is larger than the tension. Check your signs." },
                    new Slip { Code = "one-tension-left-out", Value = () => Tension / G, Help = "Block A accelerates up, so the tension is larger than its weight." }
                },
                Working = () => new[]
                {
                    "For B, down is positive: mg − T = ma", $"({Num(mb)})(9,8) − T = ({Num(mb)})({Num(A)}), so T = {Num(Tension)} N", "For A, up is positive: T − mg = ma", $"{Num(Tension)} − m(9,8) = m({Num(A)})", $"m = {Num(MassA)} kg"
                },
                Show = Freeze(() => Lands * 0.5, "Start with block B, because you know its mass. Then use the same tension for block A.", () => See(2)),
                Prove = Freeze(() => Lands * 0.5, "On A, T is longer than w: the net force is up. Look at block B alone to see the same T.", () => See(1))
            });
            Questions.Add(after = new Question
            {
                Number = "1.5.1", Concept = "Forces on a body when the string is loose", Marks = 2, Ask = "Block B is now on the ground, and block A still moves up. Which statement about block A is correct?",
                Options = new[]
                {
                    "Only its weight acts on it, so its acceleration is 9,8 m·s⁻² downwards", "Its weight and the tension act on it, so it moves up at constant velocity",
                    "An upward force acts on it, because it moves up", "No force acts on it, so it moves up at constant velocity"
                },
                Why = "The string is loose, so T = 0. Only the weight acts. The block moves up, but gets slower at 9,8 m·s⁻².",
                Slips =
                {
                    new Slip { Option = 1, Code = "slack-string-pulls", Help = "Look at the string above block A. Can a loose string pull?" },
                    new Slip { Option = 2, Code = "motion-needs-force", Help = "It moves up because it already had a velocity. Which object would push it up now?" },
                    new Slip { Option = 3, Code = "no-weight", Help = "The Earth attracts the block all the time." }
                },
                Show = Run(() => Lands * 0.8, () => Lands + speed / G * 0.6, "Block B is on the ground. Look at the string above block A.", () => See(0)),
                Prove = Freeze(() => Lands + speed / G * 0.5, "Only w is left. The net force points down, although the block moves up.", () => See(1))
            });
            Questions.Add(highest = new Question
            {
                Number = "1.5.2", Concept = "Maximum height after the string is loose", Marks = 4, Unit = "m", Ask = "Calculate the maximum height above the ground that the base of block A reaches.",
                Answer = () => drop + Extra,
                Slips =
                {
                    new Slip { Code = "only-second-part", Value = () => Extra, Help = "This is only the distance after block B lands. How high was block A at that moment?" },
                    new Slip { Code = "only-first-part", Value = () => drop, Help = "Block A still has a velocity when block B lands." },
                    new Slip { Code = "old-acceleration", Value = () => 2 * drop, Help = "The string is loose now, so the acceleration has changed." }
                },
                Working = () => new[]
                {
                    $"When B lands, A is {Num(drop)} m above the ground and moves up at {Num(speed)} m·s⁻¹.", "Up is positive. v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", $"0² = ({Num(speed)})² + 2(−9,8)Δy, so Δy = {Num(Extra)} m", $"Height = {Num(drop)} + {Num(Extra)} = {Num(drop + Extra)} m"
                },
                Show = Run(() => 0, () => End, "Block A goes up in two parts: first with the string, then alone. What is its velocity where the second part starts?", () => See(0)),
                Prove = Run(() => 0, () => End, "The red line shows the highest point. The first part is as long as the fall of block B.", () => See(0))
            });
        }
    }
}
