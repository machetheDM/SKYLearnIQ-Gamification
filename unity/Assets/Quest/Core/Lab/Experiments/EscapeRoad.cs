using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A loaded truck without brakes runs into an escape road of loose gravel. In this scene 1 unit is 1 m. The truck stays
    /// near the middle and the mountain moves past it. Distances are measured along the road from the start of the gravel to
    /// the front wheels.
    /// </summary>
    public class EscapeRoad : Experiment
    {
        const double G = 9.8, Bed = 100, Downhill = 5, Front = 3.05, Back = -2.375, Sink = 0.13;
        static readonly double[] Grip = { 0.25, 0.15 };     // friction as a fraction of the normal force: loose gravel, sand
        enum Stage { Ready, Approach, Gravel, Stopped, Crashed }

        Stage stage;
        double d, v, clock, crashV, crashTime, spin, wait;
        readonly List<Series> old = new List<Series>();
        List<(double, double)> trace = new List<(double, double)>();

        Prop truck, road, bed;
        readonly List<Prop> drums = new List<Prop>();
        readonly List<V3> kick = new List<V3>();
        LabSlider speed, slope, mass;
        LabChoice surface;
        Emitter smoke, sprayFront, sprayBack;
        readonly Shape[] ruts = new Shape[2];
        VectorArrow friction, gravity;
        Sign fName, gName, result;
        double qMass, qSpeed, qForce, qSlope;

        public override string Id => "escape-road";
        public override string Title => "Runaway truck on a mountain pass";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Use the work–energy theorem to see whether an escape road can stop a loaded truck when its brakes fail.";
        public override string[] Method => new[]
        {
            "Set the truck's speed as it reaches the escape road, and its mass.",
            "Set the slope of the escape road and its surface.",
            "Predict: will the truck stop within 100 m?",
            "Send the truck in and look at the kinetic energy graph. Change one thing and try again."
        };
        public override string[] Safety => new[] { "In real life, stay off escape roads. Never stop or park there: a truck without brakes may need it.", "Truck drivers must stop, check their brakes and use a low gear before a long downhill." };
        public override string Model => "The friction of the surface is a fixed fraction of the normal force: 0,25 for loose gravel and 0,15 for sand. Real wheels sink deeper as they slow down, so the friction changes a little.";
        public override string[] DataSheet => new[] { "W<sub>net</sub> = ΔE<sub>k</sub>", "W<sub>nc</sub> = ΔE<sub>k</sub> + ΔE<sub>p</sub>", "E<sub>k</sub> = ½mv²", "E<sub>p</sub> = mgh", "1 m·s⁻¹ = 3,6 km·h⁻¹", "Friction: f = 0,25N on gravel, 0,15N on sand" };

        protected override void Build()
        {
            qMass = 1000 * (12 + 2 * Random.Next(0, 5)); qSpeed = new[] { 72, 90 }[Random.Next(2)]; qSlope = new[] { 6, 8, 10 }[Random.Next(3)];
            qForce = Math.Round(0.25 * qMass * G * Math.Cos(Rad(qSlope)) / 1000) * 1000;

            Scene.Room = "Pass";
            Scene.Look(0.6, 4.4, 0, 36, 16, 8);
            truck = Scene.Add("Truck"); truck.Tap = "go";
            road = Scene.Add("PassRoad"); bed = Scene.Add("EscapeBed");
            for (int i = 0; i < 6; i++) { drums.Add(Scene.Add("SandDrum")); kick.Add(new V3(3 + Random.NextDouble() * 4, 3 + Random.NextDouble() * 4, (i % 3 - 1) * 2.5 + Random.NextDouble())); }
            for (int i = 0; i < 2; i++) { ruts[i] = Scene.Shape("9C8A63").Panel(1, 0.5); ruts[i].Parent = bed; ruts[i].Turn = new V3(90, 0, 0); }
            smoke = Scene.Emit(new Emitter { Colour = "D1D5DB", Size = 0.14, Grow = 0.45, Life = 0.9, Spread = 0.2, Wander = 0.7, Alpha = 0.6 });
            sprayFront = Scene.Emit(new Emitter { Colour = "D8C8A4", Size = 0.09, Life = 0.7, Spread = 0.35, Wander = 1.6, Gravity = 9.8, Alpha = 0.95 });
            sprayBack = Scene.Emit(new Emitter { Colour = "C9B68C", Size = 0.11, Life = 0.8, Spread = 0.5, Wander = 1.8, Gravity = 9.8, Alpha = 0.95 });
            friction = new VectorArrow(Scene, "DC2626", 0.13); gravity = new VectorArrow(Scene, "7C3AED", 0.13);
            fName = Scene.Label("", 0, 0, 0, 0.75, "B91C1C"); gName = Scene.Label("", 0, 0, 0, 0.75, "6D28D9"); result = Scene.Label("", 0, 6.6, 0, 1.0);

            var go = Button("go", "Send the truck in", Go, true); go.Text = () => stage >= Stage.Stopped ? "Change something and try again" : "Send the truck in"; go.Enabled = () => stage == Stage.Ready || stage >= Stage.Stopped;
            speed = Slider("speed", "Speed at the escape road", 40, 120, 10, 80, "km·h⁻¹"); slope = Slider("slope", "Slope of the escape road", 0, 10, 1, 5); slope.Format = x => Num(x) + "°";
            mass = Slider("mass", "Mass of the truck and load", 8, 26, 2, 16, "t"); surface = Choice("surface", "Surface", new[] { "Loose gravel", "Sand" });
            foreach (var c in new LabControl[] { speed, slope, mass, surface }) { c.Visible = () => stage == Stage.Ready; }
            speed.Changed = slope.Changed = mass.Changed = surface.Changed = () => { if (stage == Stage.Ready) Message = "Will the truck stop within 100 m? Predict, then send it in."; };
            Read("Speed", () => stage == Stage.Ready ? Num(speed.Value) + " km·h⁻¹" : $"{Num(v * 3.6, 0)} km·h⁻¹ = {Num(v, 1)} m·s⁻¹");
            Read("Distance in the bed", () => Num(Math.Min(Bed, Math.Max(0, d)), 0) + " m of 100 m");
            Read("Kinetic energy", () => Num((stage == Stage.Ready ? Energy(speed.Value / 3.6) : Energy(v)), 2) + " MJ");
            Reset();
            Message = "The brakes have failed on a long downhill. The driver steers for the escape road.";
            Ask();
        }

        static double Rad(double deg) => deg * Math.PI / 180;
        double Kg => mass.Value * 1000;
        double Energy(double u) => 0.5 * Kg * u * u / 1e6;
        double Rub => Grip[surface.Index] * G * Math.Cos(Rad(slope.Value));        // m·s⁻²
        double Slowing => Rub + G * Math.Sin(Rad(slope.Value));
        double Gain => G * Math.Sin(Rad(Downhill));                                 // speeding up on the pass

        void Reset() { stage = Stage.Ready; v = 0; clock = crashTime = wait = 0; d = -26; trace = new List<(double, double)>(); }

        void Go()
        {
            if (stage >= Stage.Stopped) { Reset(); Message = "Set up the next run. What do you expect?"; return; }
            double entry = speed.Value / 3.6, t = 2.4;
            v = Math.Max(3, entry - Gain * t); d = -(entry * entry - v * v) / (2 * Gain);
            stage = Stage.Approach; Message = "No brakes! The truck gains speed down the pass.";
        }

        protected override void Tick(double dt)
        {
            double before = d;
            if (stage == Stage.Approach)
            {
                v += Gain * dt; d += v * dt;
                if (d >= 0) { d = 0; v = speed.Value / 3.6; stage = Stage.Gravel; clock = 0; trace.Add((0, Energy(v))); Message = "The wheels sink into the " + surface.Picked.ToLower() + ". Friction and the slope do negative work on the truck."; }
            }
            else if (stage == Stage.Gravel)
            {
                double a = Slowing, t = Math.Min(dt, v / a); d += v * t - 0.5 * a * t * t; v = Math.Max(0, v - a * t); clock += t;
                if (d >= Bed)
                {
                    v = Math.Sqrt(Math.Max(0, Math.Pow(speed.Value / 3.6, 2) - 2 * a * Bed)); crashV = v; stage = Stage.Crashed; crashTime = 0; Add(Bed);
                    Message = $"The truck did not stop in time. It hit the drums at {Num(crashV * 3.6, 0)} km·h⁻¹."; Keep();
                }
                else if (v < 1e-6)
                {
                    v = 0; d = Math.Pow(speed.Value / 3.6, 2) / (2 * a); stage = Stage.Stopped; Add(d);
                    Message = $"The truck stopped after {Num(d, 0)} m, with {Num(Bed - d, 0)} m to spare. Friction and its weight did enough negative work."; Keep();
                }
                else if (d - trace[trace.Count - 1].Item1 > 2) Add(d);
            }
            else if (stage == Stage.Crashed) { crashTime += dt; v = Math.Max(0, v - 45 * dt); d += v * dt; }
            if (stage >= Stage.Stopped) wait += dt;
            Draw(dt, d - before);
        }
        void Add(double x) => trace.Add((x, Energy(v)));
        void Keep()
        {
            string[] c = { "2563EB", "EA580C", "059669", "DB2777" };
            old.Add(new Series { Name = $"{Num(speed.Value)} km·h⁻¹, {Num(slope.Value)}°, {Num(mass.Value)} t{(surface.Index == 1 ? ", sand" : "")}", Colour = c[old.Count % 4], Line = true, Points = trace });
            if (old.Count > 4) old.RemoveAt(0);
        }

        /// <summary>A point on the road, a distance along it from the start of the gravel.</summary>
        V3 Road(double s)
        {
            double sink = Sink * Math.Min(1, Math.Max(0, s) / 4);
            return s < 0 ? new V3(s * Math.Cos(Rad(Downhill)), -s * Math.Sin(Rad(Downhill)), 0) : new V3(s * Math.Cos(Rad(slope.Value)) , s * Math.Sin(Rad(slope.Value)) - sink, 0);
        }

        void Draw(double dt, double moved)
        {
            V3 f = Road(d), b = Road(d - Front + Back); double tilt = Math.Atan2(f.Y - b.Y, f.X - b.X) * 180 / Math.PI;
            // The mountain moves, so that the truck stays in the light near the middle.
            var middle = (f + b) * 0.5; var home = new V3(-middle.X, -middle.Y, 0);
            truck.Turn = new V3(0, 0, tilt); truck.At = f + home - new V3(Front, 0, 0).Turned(truck.Turn);
            road.At = bed.At = home; road.Turn = new V3(0, 0, -Downhill); bed.Turn = new V3(0, 0, slope.Value);
            bed["Gravel"].Colour = surface.Index == 0 ? null : "E8D5A3";
            spin -= moved / 0.52 * 180 / Math.PI; spin %= 360;
            foreach (var w in new[] { "WheelsFront", "WheelsMiddle", "WheelsBack" }) truck[w].Turn = new V3(0, 0, spin);
            for (int i = 0; i < drums.Count; i++)
            {
                // Two rows of three drums across the end of the bed.
                var at = new V3(Bed + 2.1 + (i / 3) * 1.15, 0, (i % 3 - 1) * 1.35); drums[i].Turn = bed.Turn;
                if (crashTime > 0)
                {
                    var k = kick[i] * (0.35 + crashV / 22); double t = crashTime, y = k.Y * t - 4.9 * t * t, land = k.Y / 4.9, tt = Math.Min(t, land);
                    at = at + new V3(k.X * tt, Math.Max(0, y), k.Z * tt); double roll = 95 * Math.Min(1, t / Math.Max(0.1, land)); drums[i].Turn = new V3(k.Z * 12 * tt, 0, slope.Value - roll);
                    if (t >= land) at = at + new V3(0, 0.5, 0); else at = at + new V3(0, 0.5 * tt / land, 0);
                }
                drums[i].At = bed.Place(at);
            }

            for (int i = 0; i < 2; i++) { double s = Math.Min(Bed, d); ruts[i].Visible = s > 0.2 && stage != Stage.Ready; ruts[i].At = new V3(s / 2, 0.075, i * 2 - 1); ruts[i].Scale = new V3(Math.Max(0.2, s), 1, 1); }

            bool rolling = v > 0.3, gravel = d > 0 && stage != Stage.Ready;
            smoke.At = truck.Anchor("Smoke"); smoke.Rate = stage == Stage.Approach ? 26 : 0; smoke.Speed = new V3(-v * 0.7, 1.2, 0);
            foreach (var (e, name) in new[] { (sprayFront, "Front"), (sprayBack, "Back") })
            { e.At = truck.Anchor(name); e.Rate = gravel && rolling ? 20 + 3.5 * v : 0; e.Speed = new V3(-v * 0.75, 1.5 + v * 0.11, 0); e.Floor = -1.4; }

            // The forces along the road, at a scale of 1 m for 1 m·s⁻² of slowing.
            var back = new V3(-1, 0, 0).Turned(truck.Turn); bool show = stage == Stage.Gravel || stage == Stage.Stopped && v > 0;
            var low = truck.Place(new V3(-4.5, 0.55, -1.6)); var high = truck.Place(new V3(-4.5, 2.3, -1.6));
            friction.Show(low, back * (Rub * 1.7), show); gravity.Show(high, back * (G * Math.Sin(Rad(slope.Value)) * 1.7), show && slope.Value > 0);
            fName.Visible = friction.Shape.Visible; fName.Text = $"Friction {Num(Rub * Kg / 1000, 0)} kN"; fName.At = low + new V3(-2.4, -1.0, 0);
            gName.Visible = gravity.Shape.Visible; gName.Text = $"Weight along slope {Num(G * Math.Sin(Rad(slope.Value)) * Kg / 1000, 0)} kN"; gName.At = high + new V3(-2.2, 1.5, 0);
            result.Visible = stage >= Stage.Stopped; result.Text = stage == Stage.Stopped ? $"Stopped after {Num(d, 0)} m" : $"Not stopped: {Num(crashV * 3.6, 0)} km·h⁻¹ at the end"; result.Colour = stage == Stage.Stopped ? "047857" : "B91C1C";
        }

        public override Graph Graph()
        {
            if (trace.Count == 0 && old.Count == 0) return null;
            var g = new Graph { Title = "Kinetic energy in the escape road", X = "Distance from the start of the gravel (m)", Y = "Kinetic energy (MJ)", MinX = 0, MaxX = Bed };
            g.Series.AddRange(old);
            if (stage == Stage.Gravel) g.Series.Add(new Series { Name = "This run", Colour = "0F172A", Line = true, Points = trace });
            return g;
        }

        double QV => qSpeed / 3.6;
        double QEnergy => 0.5 * qMass * QV * QV;
        double QAlong => qMass * G * Math.Sin(Rad(qSlope));

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Negative work", Marks = 1, Ask = "Why does the gravel take kinetic energy away from the truck?",
                Options = new[] { "Friction acts opposite to the displacement, so it does negative work", "The normal force does negative work on the wheels", "The truck becomes heavier as it sinks" }, Right = 0,
                Why = "Friction is a non-conservative force. It acts opposite to the displacement, so it does negative work and the energy becomes heat.",
                Slips = { new Slip { Option = 1, Code = "normal-does-work", Help = "The normal force is perpendicular to the displacement." } }
            });
            Questions.Add(new Question
            {
                Concept = "Stopping distance", Marks = 5, Unit = "m", Within = 0.03,
                Ask = $"A truck of {Num(qMass)} kg enters an escape road at {Num(qSpeed)} km·h⁻¹. The road slopes up at {Num(qSlope)}° and the frictional force is {Num(qForce)} N. Use energy principles to calculate how far the truck moves up the escape road before it stops.",
                Answer = () => QEnergy / (qForce + QAlong),
                Slips =
                {
                    new Slip { Code = "forgot-slope", Value = () => QEnergy / qForce, Help = "The truck also gains height. The gravitational force does negative work too." },
                    new Slip { Code = "kmh-not-ms", Value = () => QEnergy * 12.96 / (qForce + QAlong), Help = "Change the speed to m·s⁻¹ first: divide by 3,6." },
                    new Slip { Code = "cos-for-sin", Value = () => QEnergy / (qForce + qMass * G * Math.Cos(Rad(qSlope))), Help = "The height gained is Δx sin θ. Check sin and cos." },
                    new Slip { Code = "sign-of-work", Value = () => QEnergy / Math.Max(1, qForce - QAlong), Help = "The truck moves up the slope, so the gravitational force also slows it down." }
                },
                Working = () => new[] { $"v = {Num(qSpeed)} ÷ 3,6 = {Num(QV)} m·s⁻¹", "W<sub>nc</sub> = ΔE<sub>k</sub> + ΔE<sub>p</sub>", $"−{Num(qForce)}Δx = (0 − ½({Num(qMass)})({Num(QV)})²) + ({Num(qMass)})(9,8)(Δx sin {Num(qSlope)}°)", $"{Num(QEnergy, 0)} = ({Num(qForce)} + {Num(QAlong, 0)})Δx", $"Δx = {Num(QEnergy / (qForce + QAlong), 1)} m" }
            });
            Questions.Add(new Question
            {
                Concept = "Speed and stopping distance", Marks = 2, Ask = "Another truck enters the same escape road at twice the speed. How far does it need to stop?",
                Options = new[] { "The same distance", "Twice as far", "Four times as far" }, Right = 2,
                Why = "E<sub>k</sub> = ½mv². Twice the speed means four times the kinetic energy, so the same forces need four times the distance.",
                Slips = { new Slip { Option = 1, Code = "speed-not-squared", Help = "Look at the v² in ½mv²." }, new Slip { Option = 0, Code = "speed-ignored", Help = "Try 40 km·h⁻¹ and then 80 km·h⁻¹ in the demonstration." } }
            });
            Questions.Add(new Question
            {
                Concept = "Mass and stopping distance", Marks = 2, Ask = "In this model, friction is a fixed fraction of the normal force. How does a heavier load change the stopping distance at the same speed?",
                Options = new[] { "It does not change", "A truck with twice the mass needs twice the distance", "A heavier truck stops sooner" }, Right = 0,
                Why = "Twice the mass has twice the kinetic energy, but the friction and the weight along the slope are also twice as large. The mass cancels.",
                Slips = { new Slip { Option = 1, Code = "force-ignored", Help = "The kinetic energy doubles. What happens to the friction and the weight?" }, new Slip { Option = 2, Code = "energy-ignored", Help = "The friction is larger. What happens to the kinetic energy?" } }
            });
        }
    }
}
