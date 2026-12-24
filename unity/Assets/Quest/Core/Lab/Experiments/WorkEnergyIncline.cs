using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.MechanicsShapes;

namespace Quest.Lab
{
    /// <summary>
    /// A 2 kg block pulled up a rough incline by a winch, or sliding down it. 1 unit is 10 cm. Forces are drawn at 0,9 units
    /// for 10 N. Along the board, up is s; work is found from the forces and the distance moved.
    /// </summary>
    public class WorkEnergyIncline : Experiment
    {
        const double Mass = 2, G = 9.8, Low = 1.35, High = 7.35, Run = 0.6, Slow = 0.4, Lift = 0.112, Scale = 0.09, Rise = 1.2;
        double mu;                                          // coefficient of kinetic friction for this board
        double moved, v, clock;                             // m, m·s⁻¹, s
        bool running, ended;
        double lastRow = -1;

        Prop board, block, jack;
        LabChoice motion, show;
        LabSlider angle, pull;
        Shape rope;
        VectorArrow weight, normal, friction, applied, along, into;
        Sign wName, nName, fName, pName, alongName, intoName, angleName, note;
        double crate, distance, force, rub, slope;          // the crate in the questions

        public override string Id => "work-energy-incline";
        public override string Title => "Work and energy on a rough incline";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the work done by each force on a block on a rough slope, and compare the net work with the change in kinetic energy.";
        public override string[] Method => new[]
        {
            "Choose whether the winch pulls the block up or the block slides down.",
            "Set the angle of the slope and the pull of the winch.",
            "Start. Look at the arrow for each force. Pause anywhere you like.",
            "Record the work done by the pull (W<sub>F</sub>), the weight (W<sub>w</sub>) and friction (W<sub>f</sub>).",
            "Compare the net work (W<sub>net</sub>) with the gain in kinetic energy (ΔE<sub>k</sub>)."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Angle of the slope, pull of the winch, distance"), ("Dependent", "Work done by each force, and the kinetic energy"), ("Controlled", "Mass of 2 kg, same rough surface, starts from rest")
        };
        public override string[] Safety => new[] { "Put a stop at the bottom of the slope and keep feet clear of the block.", "Keep fingers, hair and lanyards away from the winch." };
        public override string Model => "The winch pulls with a constant force. Static and kinetic friction are taken as equal. The motion is shown 2,5 times slower than real life, and the speed sensor is good to about 1%.";
        public override string[] DataSheet => new[] { "W = FΔx cos θ", "W<sub>net</sub> = ΔE<sub>k</sub>", "E<sub>k</sub> = ½mv²", "w<sub>∥</sub> = mg sin θ, w<sub>⊥</sub> = mg cos θ", "f<sub>k</sub> = μ<sub>k</sub>N", "Mass of the block: 2 kg" };

        protected override void Build()
        {
            mu = 0.18 + 0.01 * Random.Next(0, 9);
            crate = new[] { 20, 25, 40 }[Random.Next(3)]; slope = new[] { 20, 25, 30 }[Random.Next(3)]; distance = 3 + Random.Next(0, 4);
            rub = 30 + 5 * Random.Next(0, 5); force = Math.Ceiling((crate * G * Math.Sin(Rad(slope)) + rub + crate * (0.8 + 0.6 * Random.NextDouble())) / 5) * 5;

            Scene.Look(-0.35, 4.55, 0, 17.8, 6, 8);
            Scene.Add("InclineBase", -4.6, Rise);
            board = Scene.Add("InclineBoard", -4.6, Rise + 0.3); board.Tap = "angle";
            jack = Scene.Add("Jack", 2, Rise + 0.14); jack.Tap = "angle";
            block = Scene.Add("SlideBlock"); block.Tap = "go";
            rope = Scene.Shape("1F2937");
            weight = new VectorArrow(Scene, "7C3AED", 0.05); normal = new VectorArrow(Scene, "2563EB", 0.05); friction = new VectorArrow(Scene, "DC2626", 0.05); applied = new VectorArrow(Scene, "059669", 0.05);
            along = new VectorArrow(Scene, "A78BFA", 0.04); into = new VectorArrow(Scene, "A78BFA", 0.04);
            wName = Scene.Label("", 0, 0, 0, 0.32, "6D28D9"); nName = Scene.Label("", 0, 0, 0, 0.32, "1D4ED8"); fName = Scene.Label("", 0, 0, 0, 0.32, "B91C1C"); pName = Scene.Label("", 0, 0, 0, 0.32, "047857");
            alongName = Scene.Label("", 0, 0, 0, 0.3, "6D28D9"); intoName = Scene.Label("", 0, 0, 0, 0.3, "6D28D9");
            angleName = Scene.Label("", -1.55, Rise + 0.42, 0.9, 0.34); note = Scene.Label("", 0.6, 0.3, -1.5, 0.3);

            var go0 = Button("go", "Start", Go, true);
            motion = Choice("motion", "Motion", new[] { "Pulled up", "Slides down" }, Reset);
            angle = Slider("angle", "Angle of the slope", 10, 35, 5, 25, "", Reset); angle.Format = x => Num(x) + "°";
            pull = Slider("pull", "Pull of the winch", 8, 26, 1, 18, "N", Reset);
            foreach (var c in new LabControl[] { motion, angle }) c.Visible = () => !running && moved == 0;
            pull.Visible = () => !running && moved == 0 && motion.Index == 0;
            show = Choice("show", "Weight", new[] { "One arrow", "Components" });
            var go = go0; go.Text = () => running ? "Pause" : ended ? "Back to the start" : moved > 0 ? "Go on" : motion.Index == 0 ? "Start the winch" : "Let the block go";
            var back = Button("back", "Back to the start", Reset); back.Visible = () => !running && !ended && moved > 0;
            Read("Distance moved", () => Fix(moved, 2) + " m"); Read("Speed", () => Fix(v, 2) + " m·s⁻¹"); Read("Friction", () => Fix(moved > 0 || running ? Kinetic : Holding, 1) + " N");

            Table.Columns = new[] { new Column("Motion"), new Column("Angle", "°", 0), new Column("Δx", "m", 2), new Column("W<sub>F</sub>", "J", 2), new Column("W<sub>w</sub>", "J", 2), new Column("W<sub>f</sub>", "J", 2), new Column("W<sub>net</sub>", "J", 2), new Column("ΔE<sub>k</sub>", "J", 2) };
            Table.Needed = 3; Table.MaxRows = 10;
            Reset(); Message = "Start the winch. Before you look: which forces do negative work on the block?";
            Ask();
        }

        static double Rad(double deg) => deg * Math.PI / 180;
        bool Up => motion.Index == 0;
        double Angle => Rad(angle.Value);
        double Down => Mass * G * Math.Sin(Angle);          // the part of the weight along the slope
        double Normal => Mass * G * Math.Cos(Angle);
        double Kinetic => mu * Normal;
        double Pull => Up ? pull.Value : 0;
        /// <summary>The friction that holds a block that does not move.</summary>
        double Holding => Math.Min(Kinetic, Math.Abs(Pull - Down));
        double Net => Up ? Pull - Down - Kinetic : Down - Kinetic;
        static double Tidy(double x) => Math.Abs(x) < 0.005 ? 0 : x;

        void Reset() { moved = v = clock = 0; running = ended = false; lastRow = -1; Message = Up ? "The block is at the bottom of the slope, at rest." : "The block is at the top of the slope, at rest."; }

        void Go()
        {
            if (running) { running = false; Message = "Paused. Record the work done so far, or go on."; return; }
            if (ended) { Reset(); return; }
            if (Net <= 0.02)
            {
                Message = Up ? "The block does not move. The pull must be larger than friction plus the part of the weight down the slope." : "The block does not slide. The slope is not steep enough to overcome friction.";
                return;
            }
            running = true; Message = Up ? "The winch pulls the block up the slope." : "The block slides down the slope.";
        }

        protected override void Tick(double dt)
        {
            if (running)
            {
                double t = dt * Slow, a = Net / Mass;
                clock += t; moved = 0.5 * a * clock * clock; v = a * clock;
                if (moved >= Run) { moved = Run; v = Math.Sqrt(2 * a * Run); running = false; ended = true; Message = "The clock is stopped as the block passes the end of the 0,60 m run. Record this."; }
            }
            shownAngle = shownAngle == 0 ? angle.Value : Ease(shownAngle, angle.Value, 9, dt);
            if (Math.Abs(shownAngle - angle.Value) < 0.02) shownAngle = angle.Value;
            var tilt = new V3(0, 0, shownAngle); double s = Up ? Low + moved * 10 : High - moved * 10;
            board.Turn = tilt;
            block.At = board.Place(new V3(s, Lift, 0)); block.Turn = tilt;
            // The jack holds the board from below.
            var head = board.Place(new V3(7.4, -0.1, 0));
            jack.At = new V3(head.X, Rise + 0.14, 0); jack["Head"].Move = new V3(0, head.Y - Rise - 0.14, 0); jack["Head"].Turn = tilt;
            jack["Post"].Move = new V3(0, 0.1, 0); jack["Post"].Scale = new V3(1, Math.Max(0.05, head.Y - Rise - 0.14 - 0.17), 1);
            board["Drum"].Turn = new V3(0, 0, Up ? moved * 10 / 0.16 * 180 / Math.PI % 360 : 0);
            var hook = block.Anchor("Hook"); var winch = board.Anchor("Pull"); rope.Visible = Up;
            if (Up && (hook - ropeAt).Length + (winch - ropeTo).Length > 0.004) { ropeAt = hook; ropeTo = winch; rope.Tube(new[] { hook, winch }, 0.022, 6); }

            // ---- the free-body diagram, drawn on the block
            V3 ax = new V3(1, 0, 0).Turned(tilt), up = new V3(0, 1, 0).Turned(tilt), front = new V3(0, 0, -1.05);
            bool still = moved == 0 && !running;
            double fr = still ? Holding : Kinetic, sign = still ? (Pull > Down ? -1 : 1) : Up ? -1 : 1;
            var middle = block.Place(new V3(0, 0.36, 0)) + front; var foot = block.Place(new V3(sign * 0.6, 0.06, 0)) + front;
            bool split = show.Index == 1;
            weight.Show(middle, new V3(0, -Mass * G * Scale, 0), !split);
            along.Show(middle, ax * (-Down * Scale), split); into.Show(middle, up * (-Normal * Scale), split);
            normal.Show(middle, up * (Normal * Scale));
            friction.Show(foot, ax * (sign * fr * Scale)); applied.Show(block.Place(new V3(0.6, 0.5, 0)) + front, ax * (Pull * Scale), Up);
            Name(wName, "w = 19,6 N", weight, middle + new V3(0, -Mass * G * Scale - 0.24, 0));
            Name(alongName, $"w∥ = {Fix(Down, 1)} N", along, middle + ax * (-Down * Scale - 0.85) + up * 0.24);
            Name(intoName, $"w⊥ = {Fix(Normal, 1)} N", into, middle + up * (-Normal * Scale - 0.24));
            Name(nName, $"N = {Fix(Normal, 1)} N", normal, middle + up * (Normal * Scale + 0.24));
            Name(fName, $"f = {Fix(fr, 1)} N", friction, foot + ax * (sign * (fr * Scale + 0.85)) + up * -0.12);
            Name(pName, $"F = {Num(Pull, 1)} N", applied, block.Place(new V3(0.6, 0.5, 0)) + front + ax * (Pull * Scale * 0.6) + up * 0.5);
            angleName.Text = Num(angle.Value) + "°"; angleName.Visible = still;
            note.Text = running ? "Slow motion" : ended ? "Clock stopped at 0,60 m" : ""; note.Visible = note.Text != "";
        }
        double shownAngle; V3 ropeAt, ropeTo;
        static void Name(Sign s, string text, VectorArrow arrow, V3 at) { s.Text = text; s.At = at; s.Visible = arrow.Shape.Visible; }

        protected override Cell[] Measure()
        {
            if (running) { Message = "Pause first, or wait for the end of the run."; return null; }
            if (moved < 0.05) { Message = "The block has not moved far enough. With no displacement there is no work."; return null; }
            if (lastRow == moved) { Message = "This point is already in the table."; return null; }
            lastRow = moved;
            Message = "Recorded. Compare the net work with the gain in kinetic energy.";
            double wp = Pull * moved, wg = (Up ? -1 : 1) * Down * moved, wf = -Kinetic * moved, seen = v * (1 + Wobble(0.01));
            return new Cell[] { Up ? "Up" : "Down", angle.Value, moved, Tidy(wp), wg, wf, wp + wg + wf, 0.5 * Mass * seen * seen };
        }

        public override Graph Graph()
        {
            if (moved <= 0) return null;
            Series Line(string name, string colour, double newtons) => new Series { Name = name, Colour = colour, Line = true, Points = { (0, 0), (moved, newtons * moved) } };
            var g = new Graph { Title = "Work done against distance", X = "Distance (m)", Y = "Work (J)", MinX = 0, MaxX = Run };
            if (Up) g.Series.Add(Line("Pull", "059669", Pull));
            g.Series.Add(Line("Weight", "7C3AED", Up ? -Down : Down)); g.Series.Add(Line("Friction", "DC2626", -Kinetic)); g.Series.Add(Line("Normal force", "2563EB", 0)); g.Series.Add(Line("Net work", "0F172A", Net));
            return g;
        }

        // ---- a crate pulled up a ramp, for the calculations
        double WeightWork => -crate * G * Math.Sin(Rad(slope)) * distance;
        double NetWork => force * distance + WeightWork - rub * distance;
        double Final => Math.Sqrt(2 * NetWork / crate);

        void Ask()
        {
            string story = $"A constant force of {Num(force)} N, parallel to the slope, pulls a {Num(crate)} kg crate {Num(distance)} m up a rough ramp at {Num(slope)}° to the horizontal. The kinetic frictional force is {Num(rub)} N.";
            Questions.Add(new Question
            {
                Concept = "Work by the normal force", Marks = 1, Ask = "Why does the normal force do no work on the block?",
                Options = new[] { "It is perpendicular to the displacement", "It is cancelled by the weight", "It is too small" }, Right = 0,
                Why = "W = FΔx cos θ, and cos 90° = 0.", Slips = { new Slip { Option = 1, Code = "forces-cancel", Help = "Each force does its own work. Look at the angle between this force and the displacement." } }
            });
            Questions.Add(new Question
            {
                Concept = "Work done by friction", Marks = 2, Unit = "J", Within = 0.02, Ask = story + " Calculate the work done by friction on the crate.",
                Answer = () => -rub * distance,
                Slips = { new Slip { Code = "sign-of-work", Value = () => rub * distance, Help = "Friction acts opposite to the displacement, so θ = 180°. What is cos 180°?" }, new Slip { Code = "used-slope-angle", Value = () => -rub * distance * Math.Cos(Rad(slope)), Help = "θ is the angle between the force and the displacement, not the angle of the ramp." } },
                Working = () => new[] { "W<sub>f</sub> = f Δx cos θ", $"= ({Num(rub)})({Num(distance)}) cos 180°", $"= {Num(-rub * distance)} J" }
            });
            Questions.Add(new Question
            {
                Concept = "Work done by gravity", Marks = 3, Unit = "J", Within = 0.02, Ask = "Calculate the work done on the same crate by the gravitational force.",
                Answer = () => WeightWork,
                Slips =
                {
                    new Slip { Code = "sign-of-work", Value = () => -WeightWork, Help = "The crate moves up, but its weight pulls down. Is this work positive or negative?" },
                    new Slip { Code = "sin-for-cos", Value = () => -crate * G * Math.Cos(Rad(slope)) * distance, Help = "You need the part of the weight along the slope. Check sin and cos." },
                    new Slip { Code = "height-not-used", Value = () => -crate * G * distance, Help = "The crate moves along the slope, so its height changes by less than Δx." }
                },
                Working = () => new[] { "W<sub>w</sub> = −(mg sin θ)Δx", $"= −({Num(crate)})(9,8)(sin {Num(slope)}°)({Num(distance)})", $"= {Num(WeightWork)} J" }
            });
            Questions.Add(new Question
            {
                Concept = "Work–energy theorem", Marks = 4, Unit = "m·s⁻¹", Within = 0.03, Ask = $"The crate starts from rest. Use the work–energy theorem to calculate its speed after {Num(distance)} m.",
                Answer = () => Final,
                Slips =
                {
                    new Slip { Code = "forgot-friction", Value = () => Math.Sqrt(2 * (NetWork + rub * distance) / crate), Help = "Net work includes the work done by friction." },
                    new Slip { Code = "forgot-weight", Value = () => Math.Sqrt(2 * (NetWork - WeightWork) / crate), Help = "Net work includes the work done by the gravitational force." },
                    new Slip { Code = "no-square-root", Value = () => Final * Final, Help = "You have v². Take the square root." }
                },
                Working = () => new[] { $"W<sub>net</sub> = ({Num(force)})({Num(distance)}) − {Num(-WeightWork)} − {Num(rub * distance)} = {Num(NetWork)} J", "W<sub>net</sub> = ΔE<sub>k</sub> = ½mv² − 0", $"{Num(NetWork)} = ½({Num(crate)})v²", $"v = {Num(Final)} m·s⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "Constant speed", Marks = 2, Ask = "The winch now pulls the block up the slope at a constant speed. What is the net work done on the block?",
                Options = new[] { "Positive, because the winch does work", "Zero, because the kinetic energy does not change", "Negative, because the block moves up against its weight" }, Right = 1,
                Why = "W<sub>net</sub> = ΔE<sub>k</sub>. At constant speed ΔE<sub>k</sub> = 0. The positive work by the winch equals the size of the negative work by friction and the weight.",
                Slips = { new Slip { Option = 0, Code = "one-force-only", Help = "Net work is the total for all the forces, not only the pull." }, new Slip { Option = 2, Code = "one-force-only", Help = "Net work is the total for all the forces. What happens to the kinetic energy?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Conservative forces", Marks = 2, Ask = "Which force on the block is conservative, so that its work does not depend on the path?",
                Options = new[] { "The frictional force", "The pull of the winch", "The gravitational force" }, Right = 2,
                Why = "The work done by the gravitational force depends only on the change in height. Friction and the pull are non-conservative.",
                Slips = { new Slip { Option = 0, Code = "conservative-mixed", Help = "A longer path means more work done by friction." }, new Slip { Option = 1, Code = "conservative-mixed", Help = "The winch adds energy to the block. Its work depends on the path." } }
            });
        }
    }
}
