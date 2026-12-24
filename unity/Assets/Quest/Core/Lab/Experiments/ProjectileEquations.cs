using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A launcher on a mast drops a ball, or throws it up or down, and draws the three motion graphs next to it. The learner
    /// then writes the equation of the graphs, and tests it against them. In this scene 1 unit is 1 m. Everything is worked
    /// out with up as positive, and gets the learner's own signs only when it is shown. Position is measured from the launcher.
    /// </summary>
    public class ProjectileEquations : Experiment
    {
        const double G = 9.8, Pace = 0.5, X = -11.6, Letter = 0.9;       // m·s⁻², part of the real speed, where the mast stands, m
        const string PositionColour = "2563EB", VelocityColour = "047857", AccelerationColour = "C2410C";
        enum Stage { Ready, Flying, Landed }
        Stage stage; double clock, end, deck = 10, arm; bool tested, kept;

        Prop tower, ball; AtpMotionChart position, velocity, acceleration; ProjectileGap high; VectorArrow v, a, plus; Sign vName, aName, plusName;
        LabChoice motion, positive, look, sign, chart; LabSlider speed, height, moment, start; LabButton go, test;
        string drawn = "";
        double qDown, qUp, qAxis, qFirst, qTime;

        public override string Id => "projectile-equations";
        public override string Title => "Write the equation of a motion graph";
        public override string Topic => "Vertical projectile motion";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Write equations for the graphs of a ball that is dropped, thrown up or thrown down, and find out what the gradients, the intercepts and the areas mean.";
        public override string[] Method => new[]
        {
            "Choose the motion, the starting speed, the height and the positive direction. Launch the ball.",
            "Watch how the three graphs grow while the ball moves.",
            "Write the equation: choose the starting velocity and the acceleration, each with the right sign.",
            "Test your equation. If your dashed graphs do not lie on the real graphs, change it and test again.",
            "Record it. Then do the same for another motion, and for the other positive direction.",
            "Look at the gradients and the areas of one launch."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "How the ball starts, and the positive direction"), ("Dependent", "The equations of the three graphs"), ("Controlled", "Only the gravitational force acts on the ball")
        };
        public override string[] Safety => new[] { "Never drop or throw things from a real tower or balcony. Keep the landing area clear.", "In class, use a soft ball and a low height." };
        public override string Model => "There is no air resistance. The ball is drawn larger than life, and the picture runs at half the real speed. The clock shows the real time. The graphs end just before the ball lands.";
        public override string[] DataSheet => new[] { "Δy = v<sub>i</sub>Δt + ½aΔt²", "v<sub>f</sub> = v<sub>i</sub> + aΔt", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔy", "g = 9,8 m·s⁻², downwards, so ½g = 4,9 m·s⁻²", "Position is measured from the launcher" };

        /// <summary>The velocity at the start, with up as positive.</summary>
        double Begin => motion.Index == 0 ? 0 : motion.Index == 1 ? speed.Value : -speed.Value;
        double S => positive.Index == 0 ? 1 : -1;
        double Up(double t) => Begin * t - G * t * t / 2;
        // In the learner's own signs.
        double Y(double t) => S * Up(t);
        double V(double t) => S * (Begin - G * t);
        double A => -S * G;
        bool Fits => start.Value == S * Begin && Mine == A;
        double Mine => sign.Index == 0 ? G : -G;

        protected override void Build()
        {
            qDown = Random.Next(3, 9); qUp = Random.Next(5, 12); qAxis = new[] { 4.9, 7.84, 11.76, 14.7 }[Random.Next(4)]; qFirst = Random.Next(2, 7); qTime = new[] { 1.5, 2 }[Random.Next(2)];
            Scene.Room = "ProjectileField"; Scene.Look(0, 12.6, 0, 45.5, 3, 3);
            tower = Scene.Add("AtpMotionTower", X); tower.Tap = "go"; var pad = Scene.Add("AtpMotionPad", X + 2.6);
            ball = Scene.Add("Ball"); ball.Scale = 1.9; ball.Tap = "go"; ball["Ball"].Colour = "F59E0B";
            high = new ProjectileGap(Scene, Letter, "334155");
            const double left = -6.4, right = 15.1; double[] y = { 0, 8.9, 17.2, 25.7 };
            Scene.Shape("94A3B8", 1, true).Panel(right - left + 0.3, y[3] - y[0] + 0.3).At = new V3((left + right) / 2, (y[0] + y[3]) / 2, 0.05);
            position = new AtpMotionChart(Scene, left, right, y[2] + 0.15, y[3], Letter, PositionColour, false);
            velocity = new AtpMotionChart(Scene, left, right, y[1] + 0.15, y[2], Letter, VelocityColour, false);
            acceleration = new AtpMotionChart(Scene, left, right, y[0], y[1], Letter, AccelerationColour, true);
            v = new VectorArrow(Scene, "059669", 0.1); a = new VectorArrow(Scene, "EA580C", 0.1); plus = new VectorArrow(Scene, "0F172A", 0.09);
            vName = Scene.Label("v", 0, 0, 0, Letter, VelocityColour); aName = Scene.Label("a", 0, 0, 0, Letter, AccelerationColour); plusName = Scene.Label("+", 0, 0, 0, Letter * 1.1);

            go = Button("go", "Launch", Go, true); go.Text = () => stage == Stage.Landed ? "Set up another launch" : motion.Index == 0 ? "Drop the ball" : motion.Index == 1 ? "Throw the ball up" : "Throw the ball down"; go.Enabled = () => stage != Stage.Flying;
            motion = Choice("motion", "Motion", new[] { "Dropped", "Thrown up", "Thrown down" }, Hold); motion.Index = 2;
            speed = Slider("speed", "Starting speed", 2, 10, 1, 6, "m·s⁻¹", Hold); speed.Visible = () => stage == Stage.Ready && motion.Index > 0;
            height = Slider("height", "Height of the launcher", 10, 20, 5, 15, "m", Hold); motion.Visible = height.Visible = () => stage == Stage.Ready;
            look = Choice("look", "What to do with the graphs", new[] { "Write the equation", "Gradients", "Areas", "Change direction" }, () => { drawn = ""; Tell(); }); look.Visible = () => stage == Stage.Landed;
            positive = Choice("positive", "Positive direction", new[] { "Up", "Down" }, () => { tested = false; if (stage == Stage.Landed) Tell(); }); positive.Visible = () => stage == Stage.Ready || stage == Stage.Landed && look.Index == 3;
            start = Slider("start", "Your v<sub>i</sub>, with its sign", -10, 10, 1, 0, "m·s⁻¹", Change); start.Format = x => Signed(x) + " m·s⁻¹";
            sign = Choice("sign", "Your a, with its sign", new[] { "+9,8 m·s⁻²", "−9,8 m·s⁻²" }, Change);
            test = Button("test", "Test my equation", Test, true); test.Enabled = () => !tested;
            start.Visible = sign.Visible = test.Visible = () => stage == Stage.Landed && look.Index == 0;
            moment = Slider("moment", "Look at time", 0, 1, 0.02, 0, "s", () => { clock = moment.Value; Tell(); }); moment.Format = x => MechanicsShapes.Fix(x, 2) + " s"; moment.Visible = () => stage == Stage.Landed && (look.Index == 1 || look.Index == 2);
            chart = Choice("chart", "Large graph", new[] { "Position", "Velocity", "Acceleration" }); chart.Visible = () => stage != Stage.Ready;
            Read("Time", () => MechanicsShapes.Fix(clock, 2) + " s");

            Table.Columns = new[] { new Column("Motion"), new Column("Positive"), new Column("v<sub>i</sub>", "m·s⁻¹", 0), new Column("a", "m·s⁻²", 1), new Column("Time to the ground", "s", 2), new Column("Position of the ground", "m", 0) };
            Table.Needed = 3; Table.MaxRows = 6;
            arm = 0; Hold(); deck = height.Value;
            Message = "Choose a motion and a positive direction. Then launch the ball and watch the three graphs.";
            Ask();
        }

        void Hold() { stage = Stage.Ready; clock = 0; tested = false; drawn = ""; Message = motion.Index == 0 ? "The ball will start from rest." : motion.Index == 1 ? "The launcher will throw the ball straight up." : "The launcher will throw the ball straight down."; }

        void Go()
        {
            if (stage == Stage.Landed) { Hold(); Message = "Choose another motion, or the other positive direction."; return; }
            stage = Stage.Flying; clock = 0; tested = kept = false; look.Index = 0; drawn = "";
            end = (Begin + Math.Sqrt(Begin * Begin + 2 * G * height.Value)) / G; moment.Max = Math.Floor(end / 0.02 + 1e-6) * 0.02;
            Message = "Watch the arrows and the graphs. v is the velocity and a is the acceleration.";
        }

        void Change() { tested = false; Message = "Press Test my equation to draw its graphs."; }

        void Test()
        {
            tested = true; double begin = S * Begin;
            Message = Fits ? "Your dashed graphs lie on the real graphs. Record this equation."
                : start.Value != begin ? "Your velocity graph does not start at the right place. Read the value where the green graph starts, with its sign."
                : "Your velocity graph starts at the right place, but it slopes the wrong way. Is g in the positive or in the negative direction?";
        }

        void Tell()
        {
            Message = look.Index == 0 ? "Choose the starting velocity and the acceleration for your equation. Then test it."
                : look.Index == 1 ? "The black line touches the position graph at this time. Its gradient is the velocity. Move the time slider."
                : look.Index == 2 ? "The coloured area under the velocity graph is the change in position. Red areas are negative. Move the time slider."
                : positive.Index == 0 ? "Up is positive. The grey graphs are the same motion with down as positive." : "Down is positive. The grey graphs are the same motion with up as positive.";
        }

        /// <summary>One term of an equation, such as −4,9Δt².</summary>
        static string Terms(double first, string firstUnit, double second, string secondUnit)
            => first == 0 ? Num(second) + secondUnit : Num(first) + firstUnit + (second < 0 ? " − " : " + ") + Num(Math.Abs(second)) + secondUnit;

        protected override void Tick(double dt)
        {
            if (stage == Stage.Flying)
            {
                clock += dt * Pace;
                if (motion.Index == 1 && Math.Abs(clock - speed.Value / G) < 0.03) Message = "Highest point: the velocity graph crosses the time axis here. The acceleration does not change.";
                if (clock >= end) { stage = Stage.Landed; clock = end; moment.Value = moment.Max; Tell(); Message = "The ball is about to land. Now write the equation of these graphs: choose the starting velocity and the acceleration."; }
            }
            go.Main = stage != Stage.Landed || kept; test.Main = !tested || !Fits;
            bool moving = stage != Stage.Ready, equation = stage == Stage.Landed && look.Index == 0, gradient = stage == Stage.Landed && look.Index == 1, area = stage == Stage.Landed && look.Index == 2, flip = stage == Stage.Landed && look.Index == 3;
            if (stage == Stage.Landed) clock = gradient || area ? moment.Value : end;

            // The carriage goes to its height, and the arm moves out of the way after a launch.
            deck = Ease(deck, height.Value, dt == 0 ? 1e9 : 5, dt); if (Math.Abs(deck - height.Value) < 0.004) deck = height.Value;
            double out0 = moving && clock > 0.07 ? 1.5 : 0; arm = Ease(arm, out0, 14, dt);
            tower["Carriage"].Move = new V3(0, deck, 0); tower["Arm"].Move = new V3(-arm, deck, 0);
            double x = X + 2.6, h = moving ? Math.Max(0, height.Value + Up(clock)) : deck; const double r = 0.342;
            ball.At = new V3(x, h + r, 0); ball.Turn = new V3(0, 0, moving ? -70 * clock : 0);
            high.Show(true, X - 2.3, 0, deck, Num(height.Value, 0) + " m");
            double way = S; plus.Show(new V3(X - 3.3, way > 0 ? 13.4 : 16.4, 0), new V3(0, way * 3, 0)); plusName.At = new V3(X - 3.3, 14.9 + way * 2.3, 0);
            double vy = Begin - G * clock, from = Math.Max(h + r, 0.15 - vy * 0.28), drop = Math.Max(h + r, 3.1);
            v.Show(new V3(x + 0.62, from, 0), new V3(0, vy * 0.28, 0), moving || Begin != 0); vName.Visible = v.Shape.Visible; vName.At = new V3(x + 1.25, from + vy * 0.14, 0);
            a.Show(new V3(x - 0.62, drop, 0), new V3(0, -2.6, 0), moving && clock > 0.12); aName.Visible = a.Shape.Visible; aName.At = new V3(x - 1.2, drop - 1.4, 0);
            Scene.Dots.Clear(); for (double t = 0; moving && t < clock && Scene.Dots.Count < 45; t += 0.1) Scene.Dots.Add(new Dot { At = new V3(x, height.Value + Up(t) + r, 0.4), Size = 0.11, Alpha = 0.8, Colour = "F59E0B" });

            Draw(moving, equation, gradient, area, flip);
        }

        void Draw(bool moving, bool equation, bool gradient, bool area, bool flip)
        {
            double top = Begin > 0 ? Begin * Begin / (2 * G) : 0, last = -height.Value, fast = Begin - G * Landing;
            string key = $"{stage}|{clock:0.000}|{motion.Index}|{speed.Value}|{height.Value}|{positive.Index}|{look.Index}|{tested}|{start.Value}|{sign.Index}";
            if (key == drawn) return; drawn = key;
            // Room for both directions when they are compared, and otherwise only for this one.
            void Fit(AtpMotionChart c, double low, double high) { if (S < 0) (low, high) = (-high, -low); if (flip) { high = Math.Max(high, -low); low = -high; } c.Range(Landing * 1.0001, low, high); }
            Fit(position, last, top); Fit(velocity, fast, Math.Max(0, Begin)); Fit(acceleration, -G, 0);
            double t = clock, to = stage == Stage.Landed ? end : clock; Func<double, double> steady = _ => A;
            position.Curve(Y, moving ? to : 0, false); velocity.Curve(V, moving ? to : 0, true); acceleration.Curve(steady, moving ? to : 0, true);
            position.Dot(moving, t, Y(t), gradient || area); velocity.Dot(moving, t, V(t), gradient || area); acceleration.Dot(moving, t, A, gradient || area);

            Func<double, double> g0 = flip ? (Func<double, double>)(u => -Y(u)) : null, g1 = flip ? (Func<double, double>)(u => -V(u)) : null, g2 = flip ? (Func<double, double>)(_ => -A) : null;
            position.Ghost(g0, Landing, false); velocity.Ghost(g1, Landing, true); acceleration.Ghost(g2, Landing, true);
            bool mine = equation && tested; double begin = start.Value, m = Mine;
            position.Mine(mine ? u => begin * u + m * u * u / 2 : (Func<double, double>)null, Landing); velocity.Mine(mine ? u => begin + m * u : (Func<double, double>)null, Landing); acceleration.Mine(mine ? _ => m : (Func<double, double>)null, Landing);
            position.Tangent(gradient, t, Y(t), V(t)); velocity.Tangent(gradient, t, V(t), A); acceleration.Tangent(false);
            position.Area(false); velocity.Area(area, V, t); acceleration.Area(area, steady, t);

            string Now(double value, string unit) => moving ? ": " + Num(value) + unit : ""; const string pink = "BE185D", ink = "0F172A";
            string s0 = equation ? "Δy = " + Terms(begin, "Δt", m / 2, "Δt²") : gradient ? "Gradient = v = " + Num(V(t)) : area ? "" : flip ? Direction : "";
            string s1 = equation ? "v = " + Terms(begin, "", m, "Δt") : gradient ? "Gradient = a = " + Signed(A) : area ? "Area = Δy = " + Num(Y(t)) : "";
            string s2 = equation ? "a = " + Signed(m) : gradient ? "Gradient = 0" : area ? "Area = Δv = " + Num(A * t) : "";
            position.Words("Position" + Now(Y(t), " m"), s0, equation ? pink : ink); velocity.Words("Velocity" + Now(V(t), " m·s⁻¹"), s1, equation ? pink : ink); acceleration.Words("Acceleration" + Now(A, " m·s⁻²"), s2, equation ? pink : ink);
            bool shut = stage == Stage.Landed;
            position.Ends("", 0, shut ? Num(Y(end), 0) : "", Landing, S * last); velocity.Ends(moving && Begin != 0 ? Num(V(0)) : "", V(0), shut ? Num(V(end), 1) : "", Landing, S * fast); acceleration.Ends(moving ? Num(A) : "", A, "", 0, 0);
        }
        string Direction => positive.Index == 0 ? "Up is positive" : "Down is positive";
        double Landing => (Begin + Math.Sqrt(Begin * Begin + 2 * G * height.Value)) / G;

        protected override Cell[] Measure()
        {
            if (stage != Stage.Landed) { Message = stage == Stage.Flying ? "Wait until the ball lands." : "Launch the ball first. Then write its equation."; return null; }
            if (!tested) { Message = "Write the equation and test it before you record it."; return null; }
            if (!Fits) { Message = "Your dashed graphs do not lie on the real graphs yet. Change the equation and test it again."; return null; }
            if (Table.Rows.Any(q => q[0].Text == motion.Picked && q[1].Text == positive.Picked)) { Message = "You have this case. Choose another motion, or the other positive direction."; return null; }
            kept = true; Message = Table.Rows.Count < 2 ? "Recorded. Set up another launch: change the motion or the positive direction." : "Recorded. Compare the signs of v and a in your rows.";
            return new Cell[] { motion.Picked, positive.Picked, start.Value, Mine, Math.Round(end, 2), S * -height.Value };
        }

        public override Graph Graph()
        {
            if (stage == Stage.Ready) return null;
            bool mine = stage == Stage.Landed && look.Index == 0 && tested; int n = chart.Index == 0 ? 36 : 1; double to = stage == Stage.Landed ? end : clock, begin = start.Value, m = Mine;
            Func<double, double> f = chart.Index == 0 ? Y : chart.Index == 1 ? V : (Func<double, double>)(_ => A), g = chart.Index == 0 ? u => begin * u + m * u * u / 2 : chart.Index == 1 ? u => begin + m * u : (Func<double, double>)(_ => m);
            List<(double, double)> Points(Func<double, double> q, double last) => Enumerable.Range(0, n + 1).Select(i => (last * i / n, q(last * i / n))).ToList();
            var o = new Graph { Title = Direction, X = "Time (s)", Y = chart.Picked + (chart.Index == 0 ? " (m)" : chart.Index == 1 ? " (m·s⁻¹)" : " (m·s⁻²)"), MinX = 0, MaxX = Math.Ceiling(Landing * 2) / 2 };
            if (chart.Index == 2) { o.MinY = -15; o.MaxY = 15; }
            o.Series.Add(new Series { Line = true, Colour = "94A3B8", Points = { (0, 0), (o.MaxX.Value, 0) } });
            o.Series.Add(new Series { Line = true, Name = "The ball", Colour = new[] { PositionColour, VelocityColour, AccelerationColour }[chart.Index], Points = Points(f, to) });
            if (mine) o.Series.Add(new Series { Line = true, Name = "Your equation", Colour = "DB2777", Points = Points(g, end) });
            o.Series.Add(new Series { Colour = "0F172A", Points = { (clock, f(clock)) } });
            return o;
        }

        void Ask()
        {
            string down = Num(qDown), up = Num(qUp), axis = Num(qAxis), first = Num(qFirst); double last = qFirst + G * qTime, fall = (qFirst + last) / 2 * qTime;
            Questions.Add(new Question
            {
                Concept = "Equation of a velocity–time graph", Marks = 2, Ask = $"A ball is thrown straight DOWN at {down} m·s⁻¹. Take up as positive. Which equation describes its velocity–time graph?",
                Options = new[] { $"v = −{down} − 9,8Δt", $"v = −{down} + 9,8Δt", $"v = {down} − 9,8Δt", $"v = {down} + 9,8Δt" },
                Why = "Up is positive. The starting velocity and the gravitational acceleration are both downwards, so both are negative.",
                Slips =
                {
                    new Slip { Option = 1, Code = "g-always-positive", Help = "In which direction is g? Is that the positive or the negative direction?" }, new Slip { Option = 2, Code = "throw-sign", Help = "The ball is thrown down. What is the sign of its starting velocity?" },
                    new Slip { Option = 3, Code = "other-positive", Help = "That equation takes down as positive." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "From the equation to the motion", Marks = 2, Ask = $"Take down as positive. The position–time graph of another ball has the equation Δy = −{up}Δt + 4,9Δt². How did this ball start to move?",
                Options = new[] { $"It was thrown up at {up} m·s⁻¹", $"It was thrown down at {up} m·s⁻¹", "It was thrown up at 4,9 m·s⁻¹", "It was dropped from rest" },
                Why = $"The number in front of Δt is the starting velocity. Down is positive, so −{up} m·s⁻¹ is upwards.",
                Slips =
                {
                    new Slip { Option = 1, Code = "minus-means-down", Help = "Minus means against the positive direction. Which direction is positive here?" }, new Slip { Option = 2, Code = "wrong-term", Help = "4,9 is ½g. Compare the equation with Δy = v<sub>i</sub>Δt + ½aΔt²." },
                    new Slip { Option = 3, Code = "rest", Help = "A ball that starts from rest has v<sub>i</sub> = 0. Is there a term with only Δt?" }
                }
            });
            Questions.Add(new Question
            {
                Concept = "The sign of the acceleration", Marks = 2, Ask = "Look at your table and at the graphs. What changes the sign of a in the equation?",
                Options = new[] { "Only the choice of the positive direction", "Throwing the ball up instead of down", "The ball turning around at its highest point", "Launching the ball from a greater height" },
                Why = "The acceleration is always 9,8 m·s⁻² downwards. Down gets a plus sign or a minus sign from your choice of the positive direction, and from nothing else.",
                Slips =
                {
                    new Slip { Option = 1, Code = "acceleration-with-throw", Help = "Write equations for a ball that is thrown up and a ball that is thrown down, with the same positive direction. Compare a." },
                    new Slip { Option = 2, Code = "acceleration-turns", Help = "Launch a ball upwards and watch the acceleration graph at the highest point." }, new Slip { Option = 3, Code = "height-changes-a", Help = "Launch from two heights and compare the acceleration graphs." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Gradients and areas", Marks = 3, Ask = "Choose EVERY statement that is true of the graphs of a projectile.",
                Options = new[]
                {
                    "The gradient of the position–time graph at one moment is the velocity at that moment", "The gradient of the velocity–time graph is the acceleration", "The area between the velocity–time graph and the time axis is the displacement",
                    "The area between the position–time graph and the time axis is the velocity", "The gradient of the acceleration–time graph is the velocity"
                },
                Rights = new[] { 0, 1, 2 },
                Why = "Look at the units. Gradient: m ÷ s is velocity, and m·s⁻¹ ÷ s is acceleration. Area: m·s⁻¹ × s is displacement.",
                Slips = { new Slip { Option = 3, Code = "area-of-position", Help = "Multiply the units of the two axes. Do you get m·s⁻¹?" }, new Slip { Option = 4, Code = "gradient-of-acceleration", Help = "The acceleration graph is horizontal. What is its gradient?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Where the graph crosses the time axis", Marks = 2, Unit = "s", Within = 0.02, Ask = $"Take up as positive. The velocity–time graph of a ball has the equation v = {axis} − 9,8Δt. At what time does the graph cross the time axis?",
                Answer = () => qAxis / G,
                Slips = { new Slip { Code = "half-g", Value = () => qAxis / 4.9, Help = "Use the velocity equation, with 9,8. At which time is v = 0?" }, new Slip { Code = "upside-down", Value = () => G / qAxis, Help = $"Put v = 0: then 9,8Δt = {axis}. Which number must you divide by?" } },
                Working = () => new[] { "On the time axis v = 0.", $"0 = {axis} − 9,8Δt", $"Δt = {axis} ÷ 9,8 = {Num(qAxis / G)} s", "The ball is at its highest point at this time." },
                Why = "The velocity is zero there: the ball is at its highest point."
            });
            Questions.Add(new Question
            {
                Concept = "Height from an area", Marks = 3, Unit = "m", Within = 0.02,
                Ask = $"A ball is thrown down from a bridge. Up is positive. Its velocity–time graph is a straight line from −{first} m·s⁻¹ at 0 s to −{Num(last)} m·s⁻¹ at {Num(qTime)} s, when it reaches the water. Use the area under the graph to calculate the height of the bridge above the water.",
                Answer = () => fall,
                Slips =
                {
                    new Slip { Code = "rectangle", Value = () => last * qTime, Help = "The ball does not move at its greatest speed all the time. The area is not a full rectangle." }, new Slip { Code = "triangle-only", Value = () => last * qTime / 2, Help = "A triangle would start at zero. This graph does not." },
                    new Slip { Code = "small-triangle", Value = () => (last - qFirst) * qTime / 2, Help = "That is only the triangle. Add the rectangle between it and the time axis." }, new Slip { Code = "negative-height", Value = () => -fall, Help = "The displacement is negative, but a height is a positive number." }
                },
                Working = () => new[] { "Area = rectangle + triangle", $"= ({Num(qTime)})({first}) + ½({Num(qTime)})({Num(last)} − {first})", $"= {Num(qFirst * qTime)} + {Num((last - qFirst) * qTime / 2)} = {Num(fall)} m", "The area is below the time axis, so the displacement is downwards." }
            });
        }
    }
}
