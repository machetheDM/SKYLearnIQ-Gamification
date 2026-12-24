using System;
using static Quest.Text;
using static Quest.Lab.EnergyDraw;

namespace Quest.Lab
{
    /// <summary>
    /// A motor pulls a crate up a rough ramp. The rope breaks at C, the crate stops at D and slides back past B. 1 unit is 1 m.
    /// Up the slope is positive, and s is the distance along the slope from A.
    /// </summary>
    public class EnergyRopeBreaks : ExamProblem
    {
        const double G = 9.8, Foot = -6.7, Begin = 1.7, Ramp = 13.1;      // m·s⁻², m: the bottom of the ramp, A from there, the ramp's length
        double mass, angle, reach, friction, pull, b;                   // kg, degrees, m from A to C, N, N, m from A to B
        double Along => mass * G * Math.Sin(Rad(angle));
        double Press => mass * G * Math.Cos(Rad(angle));
        double NetWork => (pull - Along - friction) * reach;
        double Speed => Math.Sqrt(2 * NetWork / mass);
        double Slow => (Along + friction) / mass;                       // m·s⁻², the size of the acceleration after the rope breaks
        double Back => (Along - friction) / mass;                       // m·s⁻², down the slope
        double Coast => Speed * Speed / (2 * Slow);
        double AtC => 2 * reach / Speed;
        double AtD => AtC + Speed / Slow;
        double AtB => AtD + Math.Sqrt(2 * (reach + Coast - b) / Back);

        Prop crate, winch; EnergyRide up, down; EnergyChart chart; EnergyForces forces; EnergyArrow velocity;
        Shape rope, loose; Sign snap; LabChoice look; Question free, speed, power, graph;

        public override string Id => "exam-energy-rope-breaks";
        public override string Title => "Pulled up a rough ramp, until the rope breaks";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override string Aim => "A motor pulls a crate up a rough slope. The rope breaks. Find the speed and the power, and describe the motion after that.";
        public override string[] Problem => new[]
        {
            $"At a building site, an electric motor pulls a crate of mass {Num(mass)} kg from rest at point A up a rough ramp, by means of a light inextensible rope. The ramp makes an angle of {Num(angle)}° with the horizontal.",
            $"The motor exerts a constant force of {Num(pull)} N on the crate, parallel to the ramp. A constant frictional force of {Num(friction)} N acts on the crate while it moves.",
            $"When the crate reaches point C, a distance of {Num(reach)} m from A, the rope breaks. The crate still moves up the ramp and stops for a moment at point D. It then slides back down the ramp, past point B."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2023 P1, question 5", "NSC November 2022 P1, question 5", "NSC May/June 2019 P1, question 5" };
        public override string Model => "The friction is the same size on the way up and on the way down. The rope has no mass and does not stretch. Air friction is ignored.";
        public override string[] DataSheet => new[] { "W = FΔx cos θ", "W<sub>net</sub> = ΔE<sub>k</sub>", "E<sub>k</sub> = ½mv²", "E<sub>p</sub> = mgh", "W<sub>nc</sub> = ΔE<sub>k</sub> + ΔE<sub>p</sub>", "P<sub>ave</sub> = Fv<sub>ave</sub>", "P = W/Δt", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            mass = new[] { 20, 25, 30 }[Random.Next(3)]; angle = new[] { 18, 20, 22 }[Random.Next(3)]; reach = 7 + 0.5 * Random.Next(0, 3); b = 2.2;
            friction = Math.Round(Along * (0.36 + 0.12 * Random.NextDouble())); pull = Math.Round(Along + friction + mass * (0.75 + 0.3 * Random.NextDouble()));
            Scene.Room = "EnergySite"; Scene.Look(0.25, 3.3, 0, 21.6, 6, 7);
            double c = Math.Cos(Rad(angle)), h = Math.Sin(Rad(angle));
            var wedge = Scene.Add("EnergyWedge", Foot); wedge["Wedge"].Scale = new V3(Ramp * c, Ramp * h, 1);
            var top = Scene.Add("EnergyPlatform", Foot + Ramp * c); top["Platform"].Scale = new V3(1.7, Ramp * h, 1);
            winch = Scene.Add("EnergyWinch", Foot + Ramp * c + 0.75, Ramp * h); winch.Tap = "play";
            crate = Scene.Add("EnergyCrate"); crate.Tap = "play"; Scene.Display(crate, "Label", 0.24).Text = Num(mass) + " kg";
            rope = Scene.Rope(0.03); loose = Scene.Rope(0.03); snap = Scene.Label("The rope breaks!", 0, 0, 0, 0.36, "B91C1C");
            velocity = new EnergyArrow(Scene, "v", "047857", 0.055, 0.42);
            var side = new V3(0, 0, -0.85);
            foreach (var (letter, s) in new[] { ("A", 0.0), ("B", b), ("C", reach), ("D", reach + Coast) })
            {
                var p = On(s) + side; Scene.Shape("B45309", 1, true).Tube(new[] { p + new V3(-h, c, 0) * 0.02, p - new V3(-h, c, 0) * 0.6 }, 0.03, 5);
                var q = p - new V3(-h, c, 0) * 0.9; Scene.Point(letter, q.X, q.Y, q.Z, 0.42);
            }
            var low = new V3(h, -c, 0) * 0.42 + side; Scene.Measure(On(0) + low, On(reach) + low, Num(reach) + " m", new V3(0, 0, -0.05), 0.4);
            Scene.Label(Num(angle) + "°", Foot + 0.2, 0.42, -1.0, 0.4);
            up = new EnergyRide(On(0)).To(On(reach), Speed * Speed).To(On(reach + Coast), 0); down = new EnergyRide(On(reach + Coast)).To(On(b - 0.8), 2 * Back * (reach + Coast - b + 0.8));
            chart = new EnergyChart(Scene, "Energy of the crate", -6.8, 4.3, 0.6, 5.2, 1.75, mass * Speed * Speed / 2 + Along * reach, 0, 0.36, ("kinetic", "047857"), ("potential", "1D4ED8"), ("total", "334155"));
            forces = new EnergyForces(Scene, 1.65 / (mass * G), 0.04, 0.4, ("w", "6D28D9"), ("N", "1D4ED8"), ("f", "B91C1C"), ("T", "047857")).OnBoard("Forces on the crate", new V3(-4.1, 5.05, 0), 5.4, 5.1);
            Ask();
            Timeline(AtB + 0.2, 1);
            look = Choice("look", "Show", new[] { "Energy", "Forces" }); look.Visible = () => free.Closed;
            ReadAfter(speed, "Speed", () => Num(Math.Abs(V(Now))) + " m·s⁻¹");
            Read("Distance from A", () => Num(S(Now)) + " m");
            Message = "Press Play. Watch the velocity arrow when the rope breaks.";
        }

        V3 On(double s) => new V3(Foot + (Begin + s) * Math.Cos(Rad(angle)), (Begin + s) * Math.Sin(Rad(angle)), 0);
        double S(double t) => t <= AtD ? up.At(t).s : reach + Coast - down.At(t - AtD).s;
        /// <summary>Up the slope is positive.</summary>
        double V(double t) => t <= AtD ? up.At(t).v : -down.At(t - AtD).v;

        protected override void Pose(double dt)
        {
            double s = S(Now), v = V(Now); var turn = new V3(0, 0, angle); V3 along = new V3(1, 0, 0).Turned(turn), out0 = V3.Up.Turned(turn);
            crate.At = On(s) + out0 * 0.012; crate.Turn = turn;
            bool tied = Now <= AtC + 1e-9, free0 = look.Index == 1 && free.Closed;
            rope.Visible = tied; loose.Visible = !tied;
            var drum = winch.Anchor("Rope"); rope.Stretch(crate.Anchor("Hook"), drum); loose.Stretch(On(reach + Coast + 1) + out0 * 0.04, drum);
            winch["Drum"].Turn = new V3(0, 0, -Math.Min(s, reach) / 0.14 * 180 / Math.PI % 360 * (tied ? 1 : 0));
            snap.Visible = !tied && Now < AtC + 0.7; snap.At = On(reach) + out0 * 1.55;
            velocity.Show(crate.Place(new V3(0, 0.78, 0)), along * (v * 0.5), Math.Abs(v) > 0.05);
            double ek = mass * v * v / 2, ep = Along * s; chart.Show(!free0, speed.Closed, ek, ep, ek + ep);
            forces.Show(free0, new V3(0, -mass * G, 0), out0 * Press, along * (Now <= AtD ? -friction : friction), along * (tied ? pull : 0));
        }

        public override Graph Graph()
        {
            if (!graph.Closed) return null;
            var g = new Graph { Title = "Velocity against time, up the ramp is positive", X = "Time (s)", Y = "Velocity (m·s⁻¹)", MinX = 0 };
            g.Series.Add(new Series { Line = true, Colour = "94A3B8", Points = { (0, 0), (End, 0) } });
            g.Series.Add(new Series { Line = true, Name = "Motor pulls, A to C", Colour = "059669", Points = { (0, 0), (AtC, Speed) } });
            g.Series.Add(new Series { Line = true, Name = "Moves up, C to D", Colour = "DC2626", Points = { (AtC, Speed), (AtD, 0) } });
            g.Series.Add(new Series { Line = true, Name = "Slides down", Colour = "2563EB", Points = { (AtD, 0), (End, V(End)) } });
            g.Series.Add(new Series { Colour = "0F172A", Points = { (Now, V(Now)) } });
            return g;
        }

        void Ask()
        {
            Questions.Add(EnergyAsk.NonConservative("1.1", "Friction and the pull of the rope are non-conservative. The gravitational force is conservative."));
            Questions.Add(free = new Question
            {
                Number = "1.2", Concept = "Free-body diagram on the way up", Marks = 4, Ask = "On paper, draw a labelled free-body diagram for the crate while the motor pulls it up the ramp. Then choose every force that is on your diagram.",
                Options = new[]
                {
                    "The gravitational force (weight), vertically downwards", "The normal force, perpendicular to the ramp", "The tension in the rope, up the ramp", "The frictional force, down the ramp",
                    "A force of motion, up the ramp", "The weight, perpendicular to the ramp"
                },
                Rights = new[] { 0, 1, 2, 3 },
                Why = "Four forces act: w, N, T and f. Friction acts down the ramp because the crate moves up. Motion itself is not a force. Use Forces on the Scene tab to compare your diagram.",
                Slips = { new Slip { Option = 4, Code = "force-of-motion", Help = "Every force needs an object that exerts it. What exerts this one?" }, new Slip { Option = 5, Code = "weight-direction", Help = "The Earth pulls the crate towards its centre. Is that perpendicular to the ramp?" } },
                Show = Run(() => 0, () => AtC * 0.6, "What touches the crate here? Each thing that touches it can exert a force. The Earth also pulls it."),
                Prove = Freeze(() => AtC * 0.6, "Compare your diagram with this one. The arrows are drawn to scale.", () => look.Set(1))
            });
            Questions.Add(speed = new Question
            {
                Number = "1.3", Concept = "Speed when the rope breaks", Marks = 5, Unit = "m·s⁻¹", Ask = "Use ENERGY PRINCIPLES to calculate the speed of the crate when it reaches point C.",
                Answer = () => Speed,
                Slips =
                {
                    new Slip { Code = "forgot-weight", Value = () => Math.Sqrt(2 * (pull - friction) * reach / mass), Help = "The crate also rises. Include the work done by the gravitational force." },
                    new Slip { Code = "forgot-friction", Value = () => Math.Sqrt(2 * (pull - Along) * reach / mass), Help = "Include the work done by friction." },
                    new Slip { Code = "friction-helps", Value = () => Math.Sqrt(2 * (pull - Along + friction) * reach / mass), Help = "Friction acts opposite to the displacement. Is its work positive or negative?" },
                    new Slip { Code = "no-square-root", Value = () => Speed * Speed, Help = "That is v². Take the square root." }
                },
                Working = () => new[]
                {
                    "W<sub>net</sub> = ΔE<sub>k</sub>", "W<sub>T</sub> + W<sub>f</sub> + W<sub>w</sub> = ½mv<sub>f</sub>² − ½mv<sub>i</sub>²",
                    $"({Num(pull)})({Num(reach)}) cos 0° + ({Num(friction)})({Num(reach)}) cos 180° + ({Num(mass)})(9,8)(sin {Num(angle)}°)({Num(reach)}) cos 180° = ½({Num(mass)})v<sub>f</sub>² − 0", $"v<sub>f</sub> = {Num(Speed)} m·s⁻¹"
                },
                Show = Run(() => 0, () => AtC, "The crate moves from A to C. The motor does work on it. Where does that energy go?", () => look.Set(0)),
                Prove = Freeze(() => AtC, "Read the speed at C on the scene. Kinetic energy and potential energy both increased.", () => look.Set(0))
            });
            Questions.Add(power = new Question
            {
                Number = "1.4", Concept = "Average power of the motor", Marks = 3, Unit = "W", Ask = "Calculate the average power of the motor while it pulls the crate from A to C.",
                Answer = () => pull * Speed / 2,
                Slips =
                {
                    new Slip { Code = "final-for-average", Value = () => pull * Speed, Help = "You used the speed at C. The crate started from rest, so what is its average speed?" },
                    new Slip { Code = "net-force", Value = () => (pull - Along - friction) * Speed / 2, Help = "Use the force that the motor exerts, not the net force." },
                    new Slip { Code = "work-for-power", Value = () => pull * reach, Help = "That is the work done by the motor. Power is the work done per second." }
                },
                Working = () => new[] { "P<sub>ave</sub> = Fv<sub>ave</sub>", $"= ({Num(pull)})((0 + {Num(Speed)})/2)", $"= {Num(pull * Speed / 2)} W" },
                Show = Run(() => 0, () => AtC, "Is the speed the same all the way from A to C?", () => look.Set(0))
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Net force going up and coming down", Marks = 3, Ask = "After the rope breaks, how does the magnitude of the net force on the crate while it still moves UP compare with that while it slides DOWN? Choose the answer with the right reason.",
                Options = new[]
                {
                    "Greater on the way up: friction and the component of the weight along the ramp act in the same direction", "Equal: the weight and the frictional force have the same size on the way up and down",
                    "Smaller on the way up: friction acts up the ramp and helps the crate", "Greater on the way down: only the weight acts on the crate then"
                },
                Why = "Friction always acts opposite to the motion. Going up, friction and mg sin θ both act down the ramp. Coming down, friction acts up the ramp, so the net force is smaller. That is also why a truck stops in a shorter distance on a gravel bed that goes uphill.",
                Slips =
                {
                    new Slip { Option = 1, Code = "direction-of-friction", Help = "The sizes are the same. Are the directions the same?" }, new Slip { Option = 2, Code = "friction-helps", Help = "The crate moves up here. In which direction does friction act?" },
                    new Slip { Option = 3, Code = "forgot-friction", Help = "The ramp is rough. Friction acts while the crate slides down too." }
                },
                Show = Run(() => AtC, () => End, "Watch how quickly the velocity arrow changes on the way up, and then on the way down.", () => look.Set(0)),
                Prove = Run(() => AtC, () => End, "Look at the red arrow, f. It turns around when the crate turns around.", () => look.Set(1))
            });
            Questions.Add(graph = new Question
            {
                Number = "1.6", Concept = "Velocity–time graph", Marks = 4, Ask = "Sketch the velocity–time graph on paper, from A until the crate passes B on its way down. Take up the ramp as positive. Then choose every statement that is true of your graph.",
                Options = new[]
                {
                    "The first line starts at zero and slopes upwards", "The velocity is zero when the crate is at D", "The graph goes below the time axis when the crate slides down",
                    "The line after D is less steep than the line from C to D", "The velocity becomes zero at the moment that the rope breaks", "The lines from C to D and after D have the same gradient"
                },
                Rights = new[] { 0, 1, 2, 3 },
                Why = "The gradient is the acceleration. After the rope breaks, the net force is larger on the way up than on the way down, so the line bends at the time axis.",
                Slips = { new Slip { Option = 4, Code = "stops-when-rope-breaks", Help = "Look at the velocity arrow just after the rope breaks." }, new Slip { Option = 5, Code = "same-gradient", Help = "Compare the net force on the way up and on the way down." } },
                Show = Run(() => 0, () => End, "Watch the length and the direction of the velocity arrow."),
                Prove = Run(() => 0, () => End, "Open the Scene tab. The dot moves along the graph with the crate.")
            });
        }
    }
}
