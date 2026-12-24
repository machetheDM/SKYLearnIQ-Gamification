using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.EnergyDraw;

namespace Quest.Lab
{
    /// <summary>
    /// A bakkie at a constant speed on a level gravel road, and then on a slope. 1 unit is 1 m. The bakkie stays in the
    /// middle of the scene and the road moves past it. A is 45 m before B, where the slope starts. Up the road is positive.
    /// </summary>
    public class EnergyConstantSpeed : ExamProblem
    {
        const double G = 9.8, Lead = 45, Dt = 0.02, Axle = 1.565, Wheel = 0.37;       // m·s⁻², m from A to B, s, m from the middle to each axle, m
        const int SameSpeed = 0, SamePower = 1, MorePower = 2;
        const string Engine = "047857", Friction = "B91C1C", Weight = "6D28D9", Net = "334155";
        double mass, speed, friction, angle;                            // kg, m·s⁻¹, N, degrees
        double Along => mass * G * Math.Sin(Rad(angle));
        double Level => friction * speed;                               // W on the level road
        double Slope => (friction + Along) * speed;                     // W on the slope at the same speed
        double Slow => Level / (friction + Along);                      // m·s⁻¹ in the end, on the slope with the power of the level road
        double AtB => Lead / speed;

        /// <summary>One way to drive: distance from A, speed, and the work of the engine, in small steps of time.</summary>
        class Drive { public readonly List<double> S = new List<double>(), V = new List<double>(), W = new List<double>(); public double End => (S.Count - 1) * Dt; }
        Drive[] drives;

        Prop bakkie; readonly List<(Prop prop, bool up, double at)> land = new List<(Prop, bool, double)>(); readonly List<Sign> letters = new List<Sign>();
        LabChoice way; EnergyArrow velocity, push, rub, pull; EnergyForces forces; AtpMotionBars work; Emitter dust, smoke; Sign scale;
        Question level, free, steep, net, last;

        public override string Id => "exam-energy-constant-speed";
        public override string Title => "A loaded bakkie at a constant speed";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override string Aim => "Find the power of an engine at a constant speed on a level road and on a slope, and see what happens if the driver does not give more power on the slope.";
        public override string[] Problem => new[]
        {
            $"A bakkie with a load of oranges has a total mass of {Num(mass, 0)} kg. It travels at a constant speed of {Num(speed)} m·s⁻¹ along a straight, rough, HORIZONTAL gravel road from A to B.",
            $"At B the road starts to rise. From B to C the road is straight, and it makes an angle of {Num(angle)}° with the horizontal.",
            $"A constant frictional force of {Num(friction, 0)} N, parallel to the road, acts on the bakkie all the way from A to C. The force of the engine on the bakkie is also parallel to the road. Ignore the rotational effects of the wheels.",
            "On the slope, the driver can keep the same speed, or keep the same power, or use more power. Each question says which one."
        };
        public override string[] PastPapers => new[] { "NSC November 2022 P1, question 1.4", "NSC November 2020 P1, question 5.4", "NSC May/June 2016 P1, question 5.3", "NSC November 2014 P1, question 5.2" };
        public override string Model => "One force stands for the whole push of the engine through the wheels, and one frictional force for the road and the air together. The friction of the air on a real bakkie gets smaller when it slows down. A real driver would also change to a lower gear. The picture runs faster than real time.";
        public override string[] DataSheet => new[] { "P<sub>ave</sub> = Fv<sub>ave</sub>", "P = W/Δt", "W = FΔx cos θ", "W<sub>net</sub> = ΔE<sub>k</sub>", "E<sub>k</sub> = ½mv²", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            mass = 1600 + 100 * Random.Next(0, 5); speed = new[] { 12, 14, 15, 16 }[Random.Next(4)]; friction = 850 + 50 * Random.Next(0, 6); angle = Random.Next(5, 8);
            drives = new[] { SameSpeed, SamePower, MorePower }.Select(Plan).ToArray();
            Scene.Room = "Pass"; Scene.Look(0, 5.6, 0, 30, 6, 6);
            for (int i = 0; i < 2; i++) land.Add((Scene.Add("AtpMotionRoad"), false, Lead - 60 * (i + 1)));
            for (int i = 0; i < 6; i++) land.Add((Scene.Add("AtpMotionRoad"), true, 60 * i));
            foreach (var (letter, up, at) in new[] { ("A", false, 0.0), ("B", false, Lead), ("C", true, 90.0) })
            { var p = Scene.Add("AtpMotionPole"); land.Add((p, up, at)); var s = Scene.Display(p, "Letter", 0.62); s.Text = letter; letters.Add(s); }
            bakkie = Scene.Add("AtpMotionBakkie"); bakkie.Tap = "play";
            velocity = new EnergyArrow(Scene, "v", "0F172A", 0.07, 0.5);
            push = new EnergyArrow(Scene, "F", Engine, 0.09, 0.5); rub = new EnergyArrow(Scene, "f", Friction, 0.09, 0.5); pull = new EnergyArrow(Scene, "mg sin θ", Weight, 0.09, 0.5);
            forces = new EnergyForces(Scene, 1, 0.045, 0.46, ("w", Weight), ("N", "1D4ED8"), ("F", Engine), ("f", Friction)).OnBoard("Free-body diagram", new V3(-6.3, 8.1, 0), 6.2, 6.4);
            scale = Scene.Label("(not to scale)", -6.3, 5.6, -0.1, 0.4, "475569"); scale.Floats = false;
            work = new AtpMotionBars(Scene, "Work on the bakkie since B", 0.9, 8.0, 0, 8, 1.7, 0.5, " kJ", 0, ("F", Engine), ("f", Friction), ("w", Weight), ("net", Net));
            dust = Scene.Emit(new Emitter { Colour = "D9BE98", Size = 0.12, Grow = 0.7, Life = 0.9, Spread = 0.3, Wander = 0.7, Alpha = 0.4 }); smoke = Scene.Emit(new Emitter { Colour = "8A8F98", Size = 0.05, Grow = 0.35, Life = 0.7, Spread = 0.03, Wander = 0.25, Alpha = 0.4 });
            Ask();
            Timeline(drives[0].End, 1.5, places: 1);
            way = Choice("way", "On the slope the driver keeps", new[] { "The same speed", "The same power", "More power" }, () => { Set(); Message = way.Index == SameSpeed ? "The driver presses the accelerator so that the speed stays the same on the slope." : way.Index == SamePower ? "The driver does nothing at B, so the power stays the same as on the level road." : "The driver presses the accelerator further than for a constant speed."; });
            Read("Speed", () => way.Index == SamePower && Now > AtB && !last.Closed ? "?" : Num(V) + " m·s⁻¹");
            Read("Power of the engine", () => (Now <= AtB || way.Index == SamePower ? level.Closed : steep.Closed) ? Num(Power / 1000, 2) + " kW" : "?");
            Read("Slope", () => S > Lead ? Num(angle) + "°" : "0°");
            Message = "Press Play. Watch the bakkie on the level road and on the slope.";
        }

        /// <summary>The motion in small steps. The engine's force is the power divided by the speed.</summary>
        Drive Plan(int mode)
        {
            var d = new Drive(); double s = 0, v = speed, w = 0; bool done = false;
            for (int i = 0; ; i++)
            {
                double t = i * Dt; d.S.Add(s); d.V.Add(v); d.W.Add(w);
                if (mode != SamePower && t > AtB + 7) break;
                if (done || i > 6000) break;
                bool up = s > Lead - 1e-6; double power = !up || mode == SamePower ? Level : mode == SameSpeed ? Slope : Slope * 1.45;
                if (!up || mode == SameSpeed) s += v * Dt;
                else
                {
                    double Rate(double u) => (power / u - friction - Along) / mass; double half = v + Rate(v) * Dt / 2, next = v + Rate(half) * Dt;
                    if (mode == SamePower && next - Slow < 0.003) { next = Slow; done = true; }
                    s += (v + next) / 2 * Dt; v = next;
                }
                w += power * Dt;
            }
            return d;
        }
        Drive Now0 => drives[way.Index];
        double Value(List<double> of) { double k = Now / Dt; int i = Math.Min(of.Count - 1, (int)Math.Floor(k + 1e-6)), j = Math.Min(of.Count - 1, i + 1); return of[i] + (of[j] - of[i]) * Math.Max(0, k - i); }
        double S => Value(Now0.S); double V => Value(Now0.V);
        double Power => S <= Lead || way.Index == SamePower ? Level : way.Index == SameSpeed ? Slope : Slope * 1.45;

        void Set() { if (Math.Abs(End - Now0.End) > 1e-9) SetEnd(Now0.End); }
        /// <summary>A point on the road, from the distance along the road.</summary>
        V3 On(double s) => s <= Lead ? new V3(s - Lead, 0, 0) : new V3((s - Lead) * Math.Cos(Rad(angle)), (s - Lead) * Math.Sin(Rad(angle)), 0);

        protected override void Pose(double dt)
        {
            double s = S, v = V; V3 back = On(s - Axle), front = On(s + Axle), middle = V3.Lerp(back, front, 0.5); double tilt = Math.Atan2(front.Y - back.Y, front.X - back.X) * 180 / Math.PI;
            var turn = new V3(0, 0, tilt); var along = new V3(1, 0, 0).Turned(turn); var up = V3.Up.Turned(turn);
            bakkie.At = V3.Zero; bakkie.Turn = turn;
            for (int i = 1; i <= 4; i++) bakkie["Wheel" + i].Turn = new V3(0, 0, -(s / Wheel * 180 / Math.PI % 360));
            foreach (var (prop, rises, at) in land)
            {
                bool pole = prop.Model.Name == "AtpMotionPole"; var p = rises ? On(Lead + at) : new V3(at - Lead, 0, 0);
                prop.At = p - middle + (pole ? new V3(0, 0, 3.2) : V3.Zero); prop.Turn = new V3(0, 0, rises && !pole ? angle : 0);
                prop.Visible = Math.Abs(prop.At.X + (pole ? 0 : 30)) < (pole ? 25 : 95);
            }
            for (int i = 0; i < 3; i++) letters[i].Visible = letters[i].Parent.Visible;

            bool moving = Playing; double real = moving ? 1 : 0;
            dust.At = bakkie.Anchor("Dust"); dust.Speed = along * (-v * 0.55) + V3.Up * 0.25; dust.Rate = real * v * 1.1;
            smoke.At = bakkie.Anchor("Smoke"); smoke.Speed = along * (-v * 0.35 - 0.6) + V3.Up * 0.3; smoke.Rate = real * Power / 1500;

            // The forces along the road, to scale and tip to tail, so that their lengths can be compared.
            bool rises2 = s > Lead, show = rises2 ? steep.Closed : level.Closed; double k = 4.6 / (friction + Along), y = 2.75; var from = up * y;
            velocity.Show(along * 2.9 + up * 0.95, along * (v * 0.17));
            push.Show(from, along * (Power / v * k), show, up * -0.5); rub.Show(from, along * (-friction * k), show, up * -0.5 + along * 0.6);
            pull.Show(from - along * (friction * k), along * (-Along * k), show && rises2, up * -0.52 + along * 1.7);
            bool board = free.Closed && rises2; forces.Show(board, new V3(0, -1.75, 0), up * (1.75 * Math.Cos(Rad(tilt))), along * (Power / v / (friction + Along) * 1.75), along * (-friction / (friction + Along) * 1.75));
            scale.Visible = board;
            double wf = (Value(Now0.W) - Level * AtB) / 1000, wr = -friction * (s - Lead) / 1000, ww = -Along * (s - Lead) / 1000;
            work.Show(net.Closed && rises2, Math.Max(40, Math.Abs(wf)), Math.Max(0, wf), wr, ww, wf + wr + ww);
        }

        public override Graph Graph()
        {
            if (!last.Closed) return null;
            var g = new Graph { Title = "Speed of the bakkie", X = "Time (s)", Y = "Speed (m·s⁻¹)", MinX = 0, MinY = 0 };
            for (int m = 0; m < 3; m++)
            {
                var d = drives[m]; int n = d.V.Count, every = Math.Max(1, n / 60);
                g.Series.Add(new Series { Line = true, Name = new[] { "Same speed", "Same power", "More power" }[m], Colour = new[] { "2563EB", "DC2626", "059669" }[m], Points = Enumerable.Range(0, n).Where(i => i % every == 0 || i == n - 1).Select(i => (i * Dt, d.V[i])).ToList() });
            }
            g.Series.Add(new Series { Colour = "0F172A", Points = { (Now, V) } });
            return g;
        }

        Action Way(int mode) => () => { way.Index = mode; Set(); };
        Action See(int mode, Func<double> from, Func<double> to, string say) => () => { Way(mode)(); Run(from, to, say)(); };

        void Ask()
        {
            string m = Num(mass, 0), f = Num(friction, 0), v = Num(speed), a = Num(angle); double needed = friction + Along;
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "What a constant speed tells you", Marks = 2, Ask = "The bakkie moves in a straight line at a constant speed. What do you know about the net force and the net work on it?",
                Options = new[] { "The net force and the net work are both zero", "The net force is forwards, and the net work is positive", "The net force is zero, but the net work is positive because the bakkie moves", "Both are equal to those of the engine" },
                Why = "At a constant velocity the acceleration is zero, so F<sub>net</sub> = 0. The kinetic energy does not change, so W<sub>net</sub> = ΔE<sub>k</sub> = 0.",
                Slips =
                {
                    new Slip { Option = 1, Code = "motion-needs-force", Help = "A net force would change the velocity. Does the velocity change?" }, new Slip { Option = 2, Code = "net-work-of-motion", Help = "Use the work–energy theorem. How much does the kinetic energy change?" },
                    new Slip { Option = 3, Code = "engine-for-net", Help = "The engine is not the only thing that exerts a force along the road." }
                },
                Show = See(SameSpeed, () => 0, () => AtB, "Watch the velocity arrow between A and B. Does it change?")
            });
            Questions.Add(level = new Question
            {
                Number = "1.2", Concept = "Power on the level road", Marks = 3, Unit = "W", Within = 0.015, Ask = "Calculate the average power of the engine between A and B.",
                Answer = () => Level,
                Slips =
                {
                    new Slip { Code = "weight-for-force", Value = () => mass * G * speed, Help = "The weight acts at right angles to this road. Which horizontal force must the engine balance?" }, new Slip { Code = "divided", Value = () => friction / speed, Help = "Look at the formula again: P = Fv." },
                    new Slip { Code = "mass-for-force", Value = () => mass * speed, Help = "You used the mass. The formula needs a force." }
                },
                Working = () => new[] { "Constant speed: F<sub>net</sub> = 0, so F = f = " + f + " N", "P<sub>ave</sub> = Fv<sub>ave</sub>", $"= ({f})({v})", $"= {Num(Level)} W" },
                Show = See(SameSpeed, () => 0, () => AtB, "The road is level here. Which two forces act along the road?"),
                Prove = See(SameSpeed, () => 0, () => AtB * 0.7, "The green arrow and the red arrow are equally long: the force of the engine is equal to the friction.")
            });
            Questions.Add(free = new Question
            {
                Number = "1.3", Concept = "Free-body diagram on the slope", Marks = 4, Ask = "On paper, draw a labelled free-body diagram for the bakkie while it moves up the slope. Then choose every force that is on your diagram.",
                Options = new[] { "The weight (gravitational force), vertically downwards", "The normal force, perpendicular to the slope", "The force of the engine, up the slope", "The frictional force, down the slope", "A force that keeps the bakkie moving at a constant speed", "The weight, straight down, and also mg sin θ as another force" },
                Rights = new[] { 0, 1, 2, 3 },
                Why = "Four forces act: w, N, F and f. mg sin θ is only a component of the weight, so it is not another force on the diagram.",
                Slips = { new Slip { Option = 4, Code = "force-of-motion", Help = "Every force needs an object that exerts it. What exerts this one?" }, new Slip { Option = 5, Code = "component-as-force", Help = "The Earth pulls the bakkie once. Is a component another force?" } },
                Show = See(SameSpeed, () => AtB + 0.4, () => AtB + 4, "The bakkie is on the slope. What touches it, and what pulls it without touching it?"),
                Prove = See(SameSpeed, () => AtB + 0.4, () => AtB + 3, "Compare your diagram with this one. It is not to scale.")
            });
            Questions.Add(steep = new Question
            {
                Number = "1.4", Concept = "Power on the slope at the same speed", Marks = 5, Unit = "W", Within = 0.015, Ask = $"Calculate the average power of the engine if the bakkie moves up the slope at the same constant speed of {v} m·s⁻¹.",
                Answer = () => Slope,
                Slips =
                {
                    new Slip { Code = "forgot-weight", Value = () => Level, Help = "On the slope, a component of the weight also acts down the road." }, new Slip { Code = "forgot-friction", Value = () => Along * speed, Help = "The slope is rough too. Include the friction." },
                    new Slip { Code = "cos-for-sin", Value = () => (friction + mass * G * Math.Cos(Rad(angle))) * speed, Help = "The component of the weight parallel to the slope is mg sin θ." }, new Slip { Code = "friction-helps", Value = () => (Along - friction) * speed, Help = "The bakkie moves up. In which direction does the friction act?" },
                    new Slip { Code = "forgot-g", Value = () => (friction + Along / G) * speed, Help = "The weight is mg, not m." }
                },
                Working = () => new[] { "Constant speed: F<sub>net</sub> = 0, so F = f + mg sin θ", $"F = {f} + ({m})(9,8) sin {a}° = {Num(needed)} N", "P<sub>ave</sub> = Fv<sub>ave</sub>", $"= ({Num(needed)})({v})", $"= {Num(Slope)} W" },
                Show = See(SameSpeed, () => AtB - 1, () => AtB + 4, "The road starts to rise at B, and the speed stays the same. What must the engine balance now?"),
                Prove = See(SameSpeed, () => AtB - 1, () => AtB + 4, "The arrows are to scale. On the slope, F is as long as f and mg sin θ together.")
            });
            Questions.Add(net = new Question
            {
                Number = "1.5", Concept = "Positive, negative and zero net work", Marks = 3, Ask = "Think of the bakkie on the slope. Choose EVERY statement that is true.",
                Options = new[]
                {
                    "At a constant speed the net work is zero, although the bakkie rises", "If the bakkie slows down, the net work on it is negative", "If the bakkie speeds up, the net work on it is positive",
                    "The gravitational force does positive work, because the potential energy increases", "The net work is always positive when the engine does work"
                },
                Rights = new[] { 0, 1, 2 },
                Why = "W<sub>net</sub> = ΔE<sub>k</sub>, so only the change in speed decides the sign of the net work. On the way up, the gravitational force does negative work. The engine does positive work, and friction does negative work.",
                Slips = { new Slip { Option = 3, Code = "sign-of-weight", Help = "The bakkie moves up. In which direction does the gravitational force act?" }, new Slip { Option = 4, Code = "engine-for-net", Help = "Add the work of ALL the forces. Friction and the weight also do work." } },
                Show = See(MorePower, () => AtB, () => AtB + 7, "Here the driver uses more power. Look at the velocity arrow. Then choose another way to drive, and compare."),
                Prove = See(MorePower, () => AtB, () => AtB + 7, "The bakkie speeds up, and the bar for the net work is above the line. Now try the same power, and the same speed.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "The same power on a slope", Marks = 2, Ask = "Another time, the driver keeps the SAME POWER on the slope as on the level road. What happens to the speed after B?",
                Options = new[] { "It decreases until F = P/v is as large as f + mg sin θ, and then stays constant", "It stays the same, because the power stays the same", "It decreases until the bakkie stops and rolls back", "It decreases because the friction becomes larger on the slope" },
                Why = "At B the engine's force only balances the friction, so mg sin θ gives a net force down the slope. The speed drops. With P constant, a lower speed means a larger force, until the forces balance again.",
                Slips =
                {
                    new Slip { Option = 1, Code = "power-is-speed", Help = "P = Fv. On the slope the engine needs a larger force. What must happen to v if P stays the same?" }, new Slip { Option = 2, Code = "stops-on-slope", Help = "P = Fv with a constant P. What happens to F when v gets smaller?" },
                    new Slip { Option = 3, Code = "friction-changes", Help = "Read the problem again: is the friction on the slope different?" }
                },
                Show = See(SamePower, () => AtB - 1, () => AtB + 9, "The driver does nothing at B. Watch the velocity arrow."),
                Prove = See(SamePower, () => AtB, () => End, "The green arrow grows while the speed drops. At last it is as long as the red and the purple arrows together.")
            });
            Questions.Add(last = new Question
            {
                Number = "1.7", Concept = "Constant speed at the same power", Marks = 3, Unit = "m·s⁻¹", Within = 0.02, Ask = "Calculate the constant speed that the bakkie reaches on the slope when the engine keeps the power of the level road.",
                Answer = () => Slow,
                Slips =
                {
                    new Slip { Code = "level-force", Value = () => speed, Help = "On the slope the engine must balance more than the friction." }, new Slip { Code = "forgot-friction", Value = () => Level / Along, Help = "The engine must balance the friction and mg sin θ." },
                    new Slip { Code = "slope-power", Value = () => Slope / friction, Help = "Use the power on the LEVEL road and the force on the SLOPE." }
                },
                Working = () => new[] { "P<sub>ave</sub> = Fv<sub>ave</sub>, with P from question 1.2 and F from question 1.4", $"{Num(Level)} = ({Num(needed)})v", $"v = {Num(Slow)} m·s⁻¹" },
                Show = See(SamePower, () => AtB, () => End, "The speed drops at first. In the end the velocity arrow does not change any more. Which forces balance then?"),
                Prove = See(SamePower, () => AtB, () => End, "Read the speed at the end. The Scene tab also has a graph of the three ways to drive.")
            });
        }
    }
}
