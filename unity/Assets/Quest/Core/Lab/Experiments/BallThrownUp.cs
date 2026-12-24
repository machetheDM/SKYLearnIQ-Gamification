using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.MechanicsShapes;

namespace Quest.Lab
{
    /// <summary>
    /// Vertical projectile motion with live graphs. In this scene 1 unit is 1 m. Heights are kept in metres above the ground
    /// with up as positive, and turned into the learner's own signs only when they are shown.
    /// </summary>
    public class BallThrownUp : Experiment
    {
        const double G = 9.8, Hand = 6, Bounce = 0.75, Contact = 0.02;     // m·s⁻², m, speed kept in a bounce, s on the ground
        const double Radius = 0.18;                         // the ball as drawn; heights are those of its lowest point
        static readonly string[] Axes = { "Position (m)", "Velocity (m·s⁻¹)", "Acceleration (m·s⁻²)" };

        /// <summary>A stretch of motion with a constant acceleration.</summary>
        struct Part { public double From, To, Y, V, A; public bool Ground; }

        readonly List<Part> parts = new List<Part>();
        double clock, end;
        bool flying, landed;

        Prop ball;
        Figure thrower;
        LabChoice motion, positive, zero, chart;
        LabSlider push, look;
        VectorArrow velocity, acceleration, plus;
        Sign velocityName, accelerationName, plusName, zeroName;
        readonly List<(Sign sign, double height)> scale = new List<(Sign, double)>();
        Shape zeroLine;
        double roof, speed;                                 // for the calculation

        public override string Id => "ball-thrown-up";
        public override string Title => "A ball thrown up: motion graphs";
        public override string Topic => "Vertical projectile motion";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See how the graphs of position, velocity and acceleration match the motion of a ball, and how your choice of positive direction changes them.";
        public override string[] Method => new[]
        {
            "Throw the ball up from the balcony, or drop it and let it bounce.",
            "Choose which direction is positive and which point is zero.",
            "Look at each graph. Move the time slider to match the graph with the ball.",
            "Record the ball on the way up, at the top and on the way down."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Time"), ("Dependent", "Position and velocity"), ("Controlled", "Acceleration: only the gravitational force acts")
        };
        public override string[] Safety => new[] { "Never throw things from a real balcony. In class, throw a soft ball up outside.", "Keep the landing area clear of people." };
        public override string Model => "There is no air resistance. The ball is drawn larger than life, and each bounce keeps 75% of the speed and lasts 0,02 s.";
        public override string[] DataSheet => new[] { "v<sub>f</sub> = v<sub>i</sub> + aΔt", "Δy = v<sub>i</sub>Δt + ½aΔt²", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", "g = 9,8 m·s⁻², downwards", "Throwing height: 6 m above the ground" };

        protected override void Build()
        {
            roof = 15 + 5 * Random.Next(0, 3); speed = 12 + Random.Next(0, 4);
            Scene.Room = "BalconyStreet";
            Scene.Look(0.9, 7.4, 0, 27.5, 9, 3);
            thrower = new Figure(Scene.Add("Learner", -0.72, 4.9, 0)); thrower.Prop.Tap = "go";
            ball = Scene.Add("Ball", 0, Hand, 0); ball.Tap = "go";
            for (int h = 0; h <= 12; h += 2)
            {
                scale.Add((Scene.Label("", 2.75, h, -0.4, 0.42), h));
                Scene.Shape("475569").Tube(new[] { new V3(1.85, h, -0.4), new V3(2.15, h, -0.4) }, 0.03, 6);
            }
            Scene.Shape("475569").Tube(new[] { new V3(2, 0, -0.4), new V3(2, 12.4, -0.4) }, 0.04, 6);
            zeroLine = Scene.Shape("F59E0B", 1, true).Tube(new[] { new V3(-0.3, 0, -0.4), new V3(2.1, 0, -0.4) }, 0.03, 6);
            zeroName = Scene.Label("Zero", 1.2, 0, -0.4, 0.36, "92400E");
            plus = new VectorArrow(Scene, "0F172A", 0.07); plusName = Scene.Label("", 4.6, 0, -0.4, 0.42);
            velocity = new VectorArrow(Scene, "059669", 0.07); acceleration = new VectorArrow(Scene, "EA580C", 0.07);
            velocityName = Scene.Label("v", 0, 0, 0, 0.42, "047857"); accelerationName = Scene.Label("a", 0, 0, 0, 0.42, "C2410C");

            var go = Button("go", "Throw", Go, true); go.Text = () => landed ? "Go again" : motion.Index == 0 ? "Throw the ball up" : "Drop the ball"; go.Enabled = () => !flying;
            motion = Choice("motion", "Motion", new[] { "Thrown up", "Dropped, then bounces" }, Hold);
            push = Slider("speed", "Throwing speed", 3, 10, 1, 7, "m·s⁻¹"); push.Changed = Hold;
            motion.Visible = () => !flying && !landed; push.Visible = () => !flying && !landed && motion.Index == 0;
            look = Slider("look", "Look at time", 0, 1, 0.05, 0, "s", () => { clock = look.Value; double u = Velocity(clock); Message = At(clock).Ground ? "The ball is touching the ground." : u > 0.3 ? "The ball is on its way up." : u < -0.3 ? "The ball is on its way down." : "The ball is very close to its highest point."; });
            look.Visible = () => landed; look.Format = v => Fix(v, 2) + " s";
            chart = Choice("chart", "Graph", new[] { "Position", "Velocity", "Acceleration" });
            positive = Choice("positive", "Positive direction", new[] { "Up", "Down" });
            zero = Choice("zero", "Zero position", new[] { "Thrower's hand", "Ground" });
            Read("Time", () => Fix(clock, 2) + " s"); Read("Position", () => Plus(Y(clock)) + " m"); Read("Velocity", () => Plus(V(clock)) + " m·s⁻¹");

            Table.Columns = new[] { new Column("Positive"), new Column("Zero at"), new Column("Time", "s", 2), new Column("Position", "m", 2), new Column("Velocity", "m·s⁻¹", 2), new Column("Acceleration", "m·s⁻²", 1) };
            Table.Needed = 3; Table.MaxRows = 12;
            Hold();
            Message = "Throw the ball up. Watch the green velocity arrow and the orange acceleration arrow.";
            Ask();
        }

        void Hold() { parts.Clear(); clock = end = 0; flying = landed = false; Message = motion.Index == 0 ? "Choose a speed and throw the ball straight up." : "The ball is dropped from rest and bounces twice."; }

        void Go()
        {
            if (landed) { Hold(); return; }
            parts.Clear(); clock = 0; flying = true;
            double t = 0, y = Hand, v = motion.Index == 0 ? push.Value : 0;
            for (int n = motion.Index == 0 ? 1 : 3; n > 0; n--)
            {
                double down = (v + Math.Sqrt(v * v + 2 * G * y)) / G, hit = v - G * down;
                parts.Add(new Part { From = t, To = t + down, Y = y, V = v, A = -G }); t += down; y = 0;
                if (n == 1) break;
                v = -hit * Bounce;
                parts.Add(new Part { From = t, To = t + Contact, Y = 0, V = hit, A = (v - hit) / Contact, Ground = true }); t += Contact;
            }
            end = t;
            Message = motion.Index == 0 ? "The ball slows down on the way up." : "The ball speeds up as it falls.";
        }

        Part At(double t) => parts.Count == 0 ? new Part { Y = Hand, A = 0 } : parts.LastOrDefault(p => p.From <= t + 1e-9);
        double Height(double t) { var p = At(t); t -= p.From; return p.Ground ? 0 : Math.Max(0, p.Y + p.V * t + 0.5 * p.A * t * t); }
        double Velocity(double t) { var p = At(t); return p.V + p.A * (t - p.From); }

        // In the learner's own signs.
        double Sign => positive.Index == 0 ? 1 : -1;
        double Zero => zero.Index == 0 ? Hand : 0;
        double Y(double t) => Tidy(Sign * (Height(t) - Zero));
        double V(double t) => Tidy(Sign * Velocity(t));
        static string Plus(double v) => (v > 0 ? "+" : "") + Fix(v, 2);
        static double Tidy(double v) => Math.Abs(v) < 0.005 ? 0 : v;

        protected override void Tick(double dt)
        {
            if (flying)
            {
                clock += dt;
                if (clock > 0.02 && motion.Index == 0 && Math.Abs(clock - push.Value / G) < 0.03) Message = "At the highest point the velocity is zero for an instant. Look at the acceleration.";
                if (clock >= end)
                {
                    clock = end; flying = false; landed = true;
                    look.Max = Math.Floor(end / 0.05) * 0.05; look.Value = look.Max; clock = look.Value;
                    Message = "This is just before the ball lands. Change the graph and the signs, and move the time slider.";
                }
            }
            double h = Height(clock), v = Velocity(clock); bool moving = flying || landed;
            ball.At = new V3(0, h + Radius, 0);
            double turn = motion.Index == 0 ? 160 * clock : 60 * clock; ball.Turn = new V3(0, 0, -turn);

            // The thrower stands behind the rail and lets go at 6 m. The model's origin is at 4,9 m.
            double swing = moving ? Math.Min(1, clock * 5) : 0;
            thrower.Pose(new V3(0, 0.83, 0), new V3(0.06, 0.08, 0), new V3(-0.06, 0.08, 0), 6);
            double arm = motion.Index == 0 ? 62 + 60 * swing : 70 - 20 * swing;
            thrower.Arm("R", arm, motion.Index == 0 ? 34 - 25 * swing : 14); thrower.Arm("L", 35, 40);

            // Near the ground the arrows move up beside the ball, so that they don't go into the pavement.
            double from = Math.Max(h + Radius, 0.1 - v * 0.28), drop = Math.Max(h + Radius, 1.8);
            velocity.Show(new V3(0.45, from, 0), new V3(0, v * 0.28, 0), moving);
            acceleration.Show(new V3(-0.45, drop, 0), new V3(0, -1.7, 0), moving && !At(clock).Ground);
            velocityName.Visible = velocity.Shape.Visible; velocityName.At = new V3(0.95, from + v * 0.16, 0);
            accelerationName.Visible = acceleration.Shape.Visible; accelerationName.At = new V3(-0.95, drop - 0.9, 0);

            // Ghosts of the ball every 0,1 s
            Scene.Dots.Clear();
            for (double t = 0; moving && t < (landed ? end : clock) && Scene.Dots.Count < 60; t += 0.1) Scene.Dots.Add(new Dot { At = new V3(0, Height(t) + Radius, 0.25), Size = 0.07, Alpha = 0.7, Colour = "65A30D" });

            foreach (var (s, height) in scale) s.Text = height == Zero ? "0" : Signed(Sign * (height - Zero)) + " m";
            zeroLine.At = new V3(0, Zero, 0); zeroName.At = new V3(1.15, Zero + 0.42, -0.4);
            plus.Show(new V3(4.6, Sign > 0 ? 6.4 : 8.6, -0.4), new V3(0, Sign * 2.2, 0)); plusName.Text = Sign > 0 ? "Up is positive" : "Down is positive"; plusName.At = new V3(4.6, 9.2, -0.4);
        }

        protected override Cell[] Measure()
        {
            if (!landed) { Message = flying ? "Wait until the ball has landed. Then move the time slider." : "Throw the ball first."; return null; }
            if (At(clock).Ground) { Message = "The ball is touching the ground here. Choose another time."; return null; }
            if (Table.Rows.Any(r => r[2].Number == Math.Round(clock, 2) && r[0].Text == positive.Picked && r[1].Text == zero.Picked && Math.Abs(r[3].Number - Y(clock)) < 0.01)) { Message = "You have this one. Move the time slider."; return null; }
            Message = "Recorded. Move the time slider to another part of the motion.";
            return new Cell[] { positive.Picked, zero.Picked, Math.Round(clock, 2), Y(clock), V(clock), Sign * -G };
        }

        public override Graph Graph()
        {
            if (!flying && !landed) return null;
            Func<double, double> f = chart.Index == 0 ? Y : chart.Index == 1 ? V : (Func<double, double>)(_ => Sign * -G);
            var g = new Graph { Title = chart.Picked + " against time, " + positive.Picked.ToLower() + " is positive", X = "Time (s)", Y = Axes[chart.Index], MinX = 0, MaxX = Math.Ceiling(end * 2 + 0.01) / 2 };
            if (chart.Index == 2) { g.MinY = -15; g.MaxY = 15; }
            double until = landed ? end : clock;
            foreach (var p in parts.Where(p => p.From < until))
            {
                if (p.Ground && chart.Index == 2) continue;                 // far off the scale: more than 700 m·s⁻²
                var line = new Series { Colour = "2563EB", Line = true }; double last = Math.Min(until, p.To);
                int n = p.Ground || chart.Index > 0 ? 1 : 24;
                for (int i = 0; i <= n; i++) { double t = p.From + (last - p.From - 1e-7) * i / n; line.Points.Add((t, chart.Index == 0 ? Sign * (Height(t) - Zero) : chart.Index == 1 ? Sign * Velocity(t) : f(t))); }
                g.Series.Add(line);
            }
            if (chart.Index < 2) g.Series.Add(new Series { Colour = "94A3B8", Line = true, Points = { (0, 0), (g.MaxX.Value, 0) } });
            g.Series.Add(new Series { Colour = "EA580C", Points = { (clock, f(clock)) } });
            return g;
        }

        double TimeDown => (speed + Math.Sqrt(speed * speed + 2 * G * roof)) / G;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Acceleration at the highest point", Marks = 1, Ask = "What is the acceleration of the ball at its highest point?",
                Options = new[] { "Zero", "9,8 m·s⁻² downwards", "9,8 m·s⁻² upwards" }, Right = 1,
                Why = "Only the gravitational force acts on the ball during the whole motion, so the acceleration is always 9,8 m·s⁻² downwards.",
                Slips = { new Slip { Option = 0, Code = "zero-acceleration-at-top", Help = "The velocity is zero there. If the acceleration were zero too, the ball would stay there." }, new Slip { Option = 2, Code = "acceleration-with-motion", Help = "Acceleration has the direction of the net force." } }
            });
            Questions.Add(new Question
            {
                Concept = "Velocity–time graph", Marks = 2, Ask = "Take up as positive. Which describes the velocity–time graph of a ball thrown up and falling back to the ground?",
                Options = new[] { "A V shape: down to zero, then up again", "A curve that rises and then falls", "One straight line that goes from positive, through zero, to negative", "A horizontal line" }, Right = 2,
                Why = "The acceleration is constant, so the graph is one straight line with a gradient of −9,8 m·s⁻². It crosses zero at the highest point.",
                Slips = { new Slip { Option = 0, Code = "speed-for-velocity", Help = "That is the shape for speed. Which sign does the velocity have on the way down?" }, new Slip { Option = 1, Code = "graph-as-picture", Help = "The graph is not a picture of the path. Look at the velocity graph on the Experiment tab." }, new Slip { Option = 3, Code = "acceleration-graph", Help = "That is the acceleration–time graph." } }
            });
            Questions.Add(new Question
            {
                Concept = "Changing the positive direction", Marks = 2, Ask = "You now take down as positive for the same throw. How does the velocity–time graph change?",
                Options = new[] { "It stays the same, because the motion is the same", "It starts at a negative value and has a positive gradient", "It starts at a positive value and has a negative gradient" }, Right = 1,
                Why = "All the signs change. The starting velocity is upwards, so it is negative. The acceleration is downwards, so the gradient is +9,8 m·s⁻².",
                Slips = { new Slip { Option = 0, Code = "sign-ignored", Help = "The motion is the same, but velocity has a direction. What sign does it get now?" }, new Slip { Option = 2, Code = "sign-mixed", Help = "That is the graph with up as positive." } }
            });
            Questions.Add(new Question
            {
                Concept = "Maximum height", Marks = 3, Unit = "m", Within = 0.02,
                Ask = $"A ball is thrown straight up at {Num(speed)} m·s⁻¹ from the edge of a roof that is {Num(roof)} m above the ground. Calculate the greatest height of the ball above the ground.",
                Answer = () => roof + speed * speed / (2 * G),
                Slips =
                {
                    new Slip { Code = "forgot-roof", Value = () => speed * speed / (2 * G), Help = "That is the height above the roof. The question asks for the height above the ground." },
                    new Slip { Code = "sign-of-g", Value = () => roof - speed * speed / (2 * G), Help = "The ball goes up from the roof. Check your signs for a and v." },
                    new Slip { Code = "forgot-two", Value = () => roof + speed * speed / G, Help = "The equation is v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy." }
                },
                Working = () => new[] { "Up is positive. At the top v<sub>f</sub> = 0.", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", $"0 = ({Num(speed)})² + 2(−9,8)Δy", $"Δy = {Num(speed * speed / (2 * G))} m", $"Height = {Num(roof)} + {Num(speed * speed / (2 * G))} = {Num(roof + speed * speed / (2 * G))} m" }
            });
            Questions.Add(new Question
            {
                Concept = "Time to reach the ground", Marks = 4, Unit = "s", Within = 0.02,
                Ask = "The same ball misses the roof on its way down. Calculate the time from the throw until it reaches the ground.",
                Answer = () => TimeDown,
                Slips =
                {
                    new Slip { Code = "back-to-roof", Value = () => 2 * speed / G, Help = "That is the time to come back to the height of the roof. It must still fall to the ground." },
                    new Slip { Code = "only-falling", Value = () => Math.Sqrt(2 * (roof + speed * speed / (2 * G)) / G), Help = "That is the time from the highest point. Add the time to go up." },
                    new Slip { Code = "thrown-down", Value = () => (-speed + Math.Sqrt(speed * speed + 2 * G * roof)) / G, Help = "The first velocity and the displacement have opposite signs, because the ball is thrown up but ends below." }
                },
                Working = () => new[] { "Up is positive. Δy = −" + Num(roof) + " m", "Δy = v<sub>i</sub>Δt + ½aΔt²", $"−{Num(roof)} = {Num(speed)}Δt − 4,9Δt²", $"Δt = {Num(TimeDown)} s" }
            });
            Questions.Add(new Question
            {
                Concept = "Area under a graph", Marks = 2, Ask = "What does the area between a velocity–time graph and the time axis give?",
                Options = new[] { "The displacement", "The acceleration", "The maximum velocity" }, Right = 0,
                Why = "Area = velocity × time, which is displacement. Areas below the time axis are negative. The gradient gives the acceleration.",
                Slips = { new Slip { Option = 1, Code = "area-for-gradient", Help = "That is the gradient. For the area, multiply the units of the two axes." }, new Slip { Option = 2, Code = "area-for-value", Help = "Multiply the units of the two axes: m·s⁻¹ × s." } }
            });
        }
    }
}
