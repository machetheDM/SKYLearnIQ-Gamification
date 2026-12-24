using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Three ways in which a net force changes a momentum: a rocket speeds up, a car brakes, a ball is kicked back. In this scene
    /// 1 unit is 1 m for the car. Right is positive. The second part draws a border around a system and sorts the forces.
    /// </summary>
    public class MomentumChange : Experiment
    {
        const int Rocket = 0, Car = 1, Ball = 2;
        const double Before = 1.1, Acting = 3, After = 1.5;                 // s on the screen
        const double Radius = 0.25, Kicked = 0.5, Tall = 1.5, Player = 1.55, Stage2 = 0.8;
        enum Stage { Ready, Moving, Done }

        /// <summary>One of the three motions. The sizes of force and time are what the sliders show.</summary>
        class Motion
        {
            public string Name = "", Unit = "", TimeUnit = "", Colour = "";
            public double Mass, V, Way, PerForce, PerTime, Zero, Full;       // kg, m·s⁻¹, direction of the force, N per slider unit, s per slider unit; on the board: where p = 0 is, units per kg·m·s⁻¹
            public (double min, double max, double step, double start) F, T;
        }
        static readonly Motion[] Motions =
        {
            new Motion { Name = "rocket", Mass = 2000, V = 3000, Way = 1, Unit = "kN", PerForce = 1000, TimeUnit = "s", PerTime = 1, F = (20, 60, 10, 40), T = (10, 60, 10, 40), Zero = -3.1, Full = 4.1 / 9.6e6 },
            new Motion { Name = "car", Mass = 1200, V = 20, Way = -1, Unit = "kN", PerForce = 1000, TimeUnit = "s", PerTime = 1, F = (2, 8, 1, 6), T = (0.5, 3, 0.5, 2), Zero = -3.1, Full = 4.1 / 24000 },
            new Motion { Name = "ball", Mass = 0.43, V = 12, Way = -1, Unit = "N", PerForce = 1, TimeUnit = "ms", PerTime = 0.001, F = (800, 1600, 200, 1200), T = (8, 12, 1, 10), Zero = -0.05, Full = 4.0 / 19.5 }
        };

        // ---- the second part: what each force acts on and what exerts it. A border is around the first object, or around both.
        class Push { public string Name = "", On = "", By = ""; public V3 From, Along, Word; }
        static readonly (string one, string both, string[] inside, (double x0, double y0, double x1, double y1) small, (double, double, double, double) large, string note, Push[] pushes)[] Systems =
        {
            ("Rocket only", "Rocket and its gas", new[] { "rocket", "gas" }, (-1.62, 0.2, 2.2, 1.8), (-3.75, 0.2, 2.2, 1.8), "We leave gravity out here.", new[]
            {
                new Push { Name = "gas on rocket", On = "rocket", By = "gas", From = new V3(-2.35, 1.16, -0.9), Along = new V3(1.15, 0, 0), Word = new V3(0.55, 0.24, 0) },
                new Push { Name = "rocket on gas", On = "gas", By = "rocket", From = new V3(-2.1, 0.76, -0.9), Along = new V3(-1.15, 0, 0), Word = new V3(0.4, -0.24, 0) }
            }),
            ("Car only", "Car and Earth", new[] { "car", "Earth" }, (-2.15, 0.02, 2.15, 1.62), (-2.6, -1.0, 2.6, 1.72), "Weight and normal force cancel.", new[]
            {
                new Push { Name = "road on car", On = "car", By = "Earth", From = new V3(2.5, 0.2, -1.3), Along = new V3(-1.15, 0, 0), Word = new V3(-0.62, 0.26, 0) },
                new Push { Name = "car on road", On = "Earth", By = "car", From = new V3(0.9, -0.45, -1.8), Along = new V3(1.15, 0, 0), Word = new V3(-1.85, 0, 0) }
            }),
            ("Ball only", "Ball and player", new[] { "ball", "player" }, (0.14, 0.02, 0.84, 0.62), (0.05, 0.02, 2.25, 2.72), "Weight and normal force cancel.", new[]
            {
                new Push { Name = "foot on ball", On = "ball", By = "player", From = new V3(1.25, 0.3, -0.9), Along = new V3(-0.95, 0, 0), Word = new V3(-0.95, 0.02, 0) },
                new Push { Name = "ball on foot", On = "player", By = "ball", From = new V3(0.72, 0.78, -0.9), Along = new V3(0.95, 0, 0), Word = new V3(0.05, 0.24, 0) },
                new Push { Name = "ground on player", On = "player", By = "ground", From = new V3(2.75, 0.1, -0.9), Along = new V3(-0.95, 0, 0), Word = new V3(0.9, 0.26, 0) }
            })
        };

        Stage stage;
        double clock, driven, gone;
        double qBall, qBack, qSpeed, qRocketM, qRocketV, qGain, qBurn;
        List<(double, double)> trace = new List<(double, double)>();
        readonly List<Series> old = new List<Series>();

        Prop places, rocket, road, car, field, ball, player;
        Figure body;
        LabChoice part, which, system;
        readonly LabSlider[] forces = new LabSlider[3], times = new LabSlider[3];   // one of each for every motion
        AtpForcesBoard board; AtpForcesVector pi, pf, dp; Sign title, iName, fName, dName, sum; Shape dash1, dash2, line;
        readonly Sign[] rows = new Sign[5]; Shape border; AtpForcesArrow push, speed; readonly AtpForcesArrow[] outside = new AtpForcesArrow[3], within = new AtpForcesArrow[3], other = new AtpForcesArrow[3];
        Emitter gas; Sign borderName;

        public override string Id => "momentum-change";
        public override string Title => "Three ways to change a momentum";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "See how a net force changes a momentum when an object speeds up, slows down and turns back, draw the vectors, and decide which forces are external.";
        public override string[] Method => new[]
        {
            "Choose the rocket, the car or the ball. Set the size of the net force and its time. Start.",
            "Watch the arrows: p(i) is the momentum before, p(f) is the momentum after, and Δp is the change.",
            "Compare the direction of the net force with the direction of Δp.",
            "Choose “Systems”. A system is the group of objects that we choose to study. Move the border and see which forces come from outside."
        };
        public override string[] Safety => new[] { "Real rockets and cars need a safe distance. Never walk behind a car that brakes or in front of one." };
        public override string Model => "Each net force is constant while it acts. A real rocket gets lighter as it burns fuel. Here its mass stays 2 000 kg. The time on the screen is slower or faster than real life.";
        public override string[] DataSheet => new[] { "p = mv", "Δp = p<sub>f</sub> − p<sub>i</sub>", "F<sub>net</sub> = Δp ÷ Δt", "Rocket: 2 000 kg, 3 000 m·s⁻¹", "Car: 1 200 kg, 20 m·s⁻¹", "Ball: 0,43 kg, 12 m·s⁻¹", "Right is positive" };

        protected override void Build()
        {
            qBall = new[] { 0.41, 0.42, 0.43, 0.44, 0.45 }[Random.Next(5)]; qSpeed = 10 + Random.Next(0, 5); qBack = qSpeed + 3 + Random.Next(0, 5);
            qRocketM = 1000 + 250 * Random.Next(0, 5); qRocketV = 2000 + 100 * Random.Next(0, 6); qGain = 300 + 60 * Random.Next(0, 5); qBurn = new[] { 15, 20, 30 }[Random.Next(3)];

            Scene.Room = ""; Scene.Look(0, 2.42, 0, 12.2, 4, 5);
            places = Scene.Add("AtpForcesPlaces"); foreach (var v in new[] { "Earth", "Mars", "Moon" }) { places[v + "Sky"].Visible = false; places[v + "Land"].Visible = false; }
            rocket = Scene.Add("AtpForcesRocket"); rocket.Scale = Stage2;
            sky = Scene.Add("AtpForcesSkyline"); road = Scene.Add("AtpForcesRoad"); car = Scene.Add("FamilyCar"); field = Scene.Add("AtpForcesField");
            ball = Scene.Add("AtpForcesSoccerBall"); ball.Scale = Radius; player = Scene.Add("Learner", Player, 0, 0, 180); player.Scale = Tall; body = new Figure(player);
            rocket.Tap = car.Tap = ball.Tap = player.Tap = "go";
            gas = Scene.Emit(new Emitter { Colour = "FFD9A0", Size = 0.05, Grow = 0.12, Life = 0.7, Spread = 0.12, Wander = 0.5, Alpha = 0.6, Bright = true });

            board = new AtpForcesBoard(Scene, new V3(0.15, 4.12, 1.4), 7.4, 2.5, 0.05);
            title = board.Words("", 0, 1.0, 0.27); line = board.Line("CBD5E1", 0.02, new V3(-3.4, -0.83, 0), new V3(3.4, -0.83, 0));
            pi = new AtpForcesVector(Scene, "2563EB", 0.055); pf = new AtpForcesVector(Scene, "059669", 0.055); dp = new AtpForcesVector(Scene, "EA580C", 0.055);
            iName = board.Words("", 2.4, 0.55, 0.25, "1D4ED8"); fName = board.Words("", 2.4, 0.05, 0.25, "047857"); dName = board.Words("", 2.4, -0.45, 0.25, "C2410C"); sum = board.Words("", 0, -1.03, 0.25);
            dash1 = Dashed("94A3B8"); dash2 = Dashed("94A3B8");
            for (int i = 0; i < 5; i++) rows[i] = board.Words("", 0, 0.55 - i * 0.36, 0.25);
            border = Scene.Shape("DB2777", 1, true); borderName = Scene.Label("", 0, 0, 0, 0.2, "BE185D");
            push = new AtpForcesArrow(Scene, "F(net)", "EA580C", "C2410C", 0.06, 0.24); speed = new AtpForcesArrow(Scene, "v", "059669", "047857", 0.05, 0.24);
            for (int i = 0; i < 3; i++) { outside[i] = new AtpForcesArrow(Scene, "", "DC2626", "B91C1C", 0.05, 0.2); within[i] = new AtpForcesArrow(Scene, "", "2563EB", "1D4ED8", 0.05, 0.2); other[i] = new AtpForcesArrow(Scene, "", "94A3B8", "475569", 0.05, 0.2); }

            var go = Button("go", "Start", Go, true); go.Text = () => stage == Stage.Ready ? "Start" : stage == Stage.Done ? "Set up again" : "Wait…"; go.Enabled = () => stage != Stage.Moving;
            part = Choice("part", "What to look at", new[] { "Change in momentum", "Systems" }, () => { Reset(); Say(); });
            which = Choice("which", "Motion", new[] { "Rocket speeds up", "Car brakes", "Ball is kicked back" }, Pick);
            for (int i = 0; i < 3; i++)
            {
                var m = Motions[i]; int me = i; bool Mine() => part.Index == 0 && which.Index == me;
                forces[i] = Slider("force-" + m.Name, "Size of the net force", m.F.min, m.F.max, m.F.step, m.F.start, m.Unit, Again); times[i] = Slider("time-" + m.Name, "Time that it acts", m.T.min, m.T.max, m.T.step, m.T.start, m.TimeUnit, Again);
                forces[i].Visible = times[i].Visible = Mine; forces[i].Enabled = times[i].Enabled = go.Enabled;
            }
            system = Choice("system", "System inside the border", new[] { "", "" }, Say);
            go.Visible = () => part.Index == 0; system.Visible = () => part.Index == 1;
            foreach (var c in new LabControl[] { part, which }) c.Enabled = go.Enabled;
            Read("Momentum now", () => part.Index == 1 ? "–" : Signed(Tidy(M.Mass * Now)) + " kg·m·s⁻¹");
            Pick(); Message = "The rocket moves to the right. Its second stage is about to fire. Set the net force and the time, then start.";
            Ask();
        }
        Prop sky;

        Motion M => Motions[which.Index];
        LabSlider force => forces[which.Index];
        LabSlider time => times[which.Index];
        /// <summary>The graph shows large momenta in powers of ten, so that the numbers fit beside the axis.</summary>
        double Thousands => which.Index == Rocket ? 1e6 : which.Index == Car ? 1e3 : 1;
        double Newtons => M.Way * force.Value * M.PerForce;
        double Seconds => time.Value * M.PerTime;
        double Gain => Newtons * Seconds;                                    // Δp
        double Share => part.Index == 1 ? 0.5 : Math.Min(1, Math.Max(0, (clock - Before) / Acting));
        double Now => M.V + Gain / M.Mass * (part.Index == 1 ? 0.25 : Share);
        bool Acts => part.Index == 1 || stage == Stage.Moving && clock >= Before && clock < Before + Acting;
        static string Signed(double p) => (p > 0 ? "+" : "") + Num(p, Math.Abs(p) < 100 ? 2 : 0);

        /// <summary>A value that changes on the screen needs no more digits than a learner can read.</summary>
        double Tidy(double p) => which.Index == Ball || Share >= 1 || Share <= 0 ? p : which.Index == Car ? Math.Round(p / 100) * 100 : Math.Round(p / 1e4) * 1e4;

        void Pick()
        {
            system.Options = new[] { Systems[which.Index].one, Systems[which.Index].both }; old.Clear(); Reset(); Say();
        }
        void Again() { Reset(); Message = "Predict the three arrows: p(i), p(f) and Δp. Then start."; }
        void Reset() { stage = Stage.Ready; clock = driven = gone = 0; trace = new List<(double, double)>(); }

        void Say()
        {
            if (part.Index == 0) { Message = which.Index == Rocket ? "The second stage will push the rocket forward." : which.Index == Car ? "The car moves to the right. The driver will use the brakes." : "The ball rolls to the right. The player will kick it back to the left."; return; }
            Message = system.Index == 0 ? "The border is around one object. A force from an object outside the border is an external force." : "The border is around both objects. Forces between objects inside the border are internal forces. They come in pairs and cancel.";
        }

        void Go()
        {
            if (stage == Stage.Done) { Reset(); Say(); return; }
            stage = Stage.Moving; trace.Add((0, M.Mass * M.V / Thousands)); Message = "No net force yet, so the momentum is constant.";
        }

        protected override void Tick(double dt)
        {
            double rate = Seconds / Acting, was = Share;
            if (stage == Stage.Moving)
            {
                bool acted = Acts; clock += dt;
                if (Acts && !acted) Message = which.Index == Rocket ? "The engine fires. The gas pushes the rocket forward." : which.Index == Car ? "The road pushes the tyres backwards." : "The foot pushes the ball to the left.";
                if (Share > was && (trace.Count < 2 || Share * Seconds - trace[trace.Count - 1].Item1 > Seconds / 60 || Share >= 1)) trace.Add((Share * Seconds, M.Mass * Now / Thousands));
                driven += Now * rate * dt; gone += dt * (Share >= 1 ? 1 : 0);
                if (clock >= Before + Acting + After)
                {
                    stage = Stage.Done; Message = Ending();
                    old.Add(new Series { Name = $"{Num(force.Value)} {M.Unit} for {Num(time.Value)} {M.TimeUnit}", Colour = new[] { "2563EB", "EA580C", "059669" }[old.Count % 3], Line = true, Points = trace }); if (old.Count > 3) old.RemoveAt(0);
                }
            }
            bool systems = part.Index == 1; int k = which.Index;
            places.Visible = rocket.Visible = k == Rocket; sky.Visible = road.Visible = car.Visible = k == Car; field.Visible = ball.Visible = player.Visible = k == Ball;
            if (k == Ball) { sky.Visible = true; }

            var middle = V3.Zero; double p = M.Mass * Now;
            if (k == Rocket)
            {
                double x = systems ? 0.3 : 0.3 + 0.9 * (Share - 0.5) * (Gain / 3.6e6 + 0.3); middle = new V3(x, 1, 0); rocket.At = middle;
                bool fire = Acts; double strong = fire ? 0.7 + 0.5 * force.Value / 60 : 0.01; flicker += dt * 30; rocket["Flame"].Visible = fire; rocket["Flame"].Scale = new V3(strong * (1 + 0.06 * Math.Sin(flicker)), 0.9 + 0.1 * strong, 0.9 + 0.1 * strong);
                gas.At = rocket.Place(new V3(-2.5, 0, 0)); gas.Rate = fire ? 45 : 0; gas.Speed = new V3(-2.6, 0, 0); places.At = new V3(-0.6 * clock, 1.5, 0);
            }
            else gas.Rate = 0;
            if (gasFor != k) { gasFor = k; gas.Clear(); }
            if (k == Car)
            {
                road.At = new V3(Math.IEEERemainder(-driven, 60), 0, 0); car.At = V3.Zero; middle = new V3(0, 0.75, 0); double turn = -driven / 0.31 * 180 / Math.PI % 360;
                for (int i = 1; i <= 4; i++) car["Wheel" + i].Turn = new V3(0, 0, turn); car.Turn = new V3(0, 0, stage == Stage.Moving && Acts ? -0.9 * force.Value / 8 : 0);
            }
            if (k == Ball) middle = Kick(systems);

            // ---- arrows on the object
            double v = Now, tall = k == Rocket ? 0.95 : k == Car ? 1.05 : 0.62, fast = v / (k == Rocket ? 4800.0 : k == Car ? 20 : 30) * 1.7;
            speed.Show(middle + new V3(-Math.Sign(v) * 0.4, tall, -0.8), new V3(fast, 0, 0), new V3(Math.Sign(v) * 0.24, 0, 0), !systems);
            double strength = M.Way * (0.5 + force.Value / M.F.max); var from = k == Rocket ? middle + new V3(-0.7, 0, -0.9) : k == Car ? middle + new V3(0.9, -0.1, -1.2) : middle + new V3(-0.3, 0, -0.6);
            push.Show(from, new V3(strength, 0, 0), new V3(M.Way * 0.42, 0, 0), !systems && Acts);
            double factor = rate < 1 ? 1 / rate : rate; pace = Math.Abs(factor - 1) < 0.05 ? "" : $", shown {Num(Math.Round(factor, factor < 10 ? 1 : 0), 1)} times {(rate < 1 ? "slower" : "faster")}";

            DrawVectors(!systems, p); DrawSystem(systems);
        }
        double flicker; int gasFor = -1; string pace = "";

        string Ending() => which.Index == Rocket ? "The net force and Δp are both to the right, like p(i). So the momentum increased." : which.Index == Car
            ? (Math.Abs(M.Mass * Now) < 1 ? "The net force took away all the momentum: the car is at rest." : "The net force and Δp point to the left, opposite to p(i). So the momentum decreased.")
            : "The momentum changed its direction. Compare the length of Δp with the lengths of p(i) and p(f).";

        /// <summary>Moves the ball and the player's leg. The ball meets the foot at Kicked. Returns the middle of the ball.</summary>
        V3 Kick(bool systems)
        {
            double t = systems ? Before : clock, end = M.V + Gain / M.Mass, x = t < Before ? Kicked - 3.4 * (Before - t) / Before * (stage == Stage.Ready && !systems ? 1 : 1) : Share < 1 || systems ? Kicked - 0.05 * Share : Kicked - 0.05 + end * 0.22 * gone;
            if (stage == Stage.Ready && !systems) x = Kicked - 3.1;
            double press = Acts ? Math.Sin(Math.PI * Math.Min(1, Math.Max(0, Share))) : 0;
            ball.At = new V3(x + 0.03 * press, Radius, 0); ball["Ball"].Scale = new V3(1 - 0.22 * press, 1 + 0.05 * press, 1 + 0.05 * press); ball["Ball"].Turn = new V3(0, 0, -(x - Kicked) / Radius * 180 / Math.PI % 360);
            // The ankle, in the player's own space: back, then through the ball, then up. The player faces left.
            double toe = (Player - (x + 0.03 * press + Radius * (1 - 0.22 * press))) / Tall - 0.18, s = Math.Min(1, Math.Max(0, (t - Before + 0.35) / 0.35)), up = Math.Min(1, gone / 0.5); s = s * s;
            var back = new V3(-0.42, 0.4, 0); var hit = new V3(Math.Min(0.5, toe), 0.13, 0); var ankle = t < Before ? (stage == Stage.Ready && !systems ? new V3(-0.3, 0.2, 0) : V3.Lerp(back, hit, s)) : Share < 1 || systems ? hit : V3.Lerp(new V3(0.4, 0.13, 0), new V3(0.6, 0.45, 0), up);
            body.Pose(new V3(0, 0.82, 0), ankle, new V3(-0.06, 0.08, 0), 4 + 6 * s); body.Arm("R", 30 * s, 25); body.Arm("L", -30 * s, 20);
            return new V3(x, Radius, 0);
        }

        Shape Dashed(string colour) => Scene.Shape(colour, 1, true);
        static Shape Dashes(Shape s, IList<(V3 a, V3 b)> lines, double width, double step)
        {
            var points = new List<V3>(); var tri = new List<int>();
            foreach (var (a, b) in lines)
            {
                var d = (b - a).Unit; var n = new V3(-d.Y, d.X, 0) * (width / 2); int count = Math.Max(1, (int)Math.Round((b - a).Length / step));
                for (int i = 0; i < count; i++) { var p = V3.Lerp(a, b, (i + 0.2) / count); var q = V3.Lerp(a, b, (i + 0.8) / count); int k = points.Count; points.AddRange(new[] { p - n, p + n, q + n, q - n }); tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); }
            }
            return s.Set(points, tri);
        }

        void DrawVectors(bool on, double p)
        {
            foreach (var s in new[] { title, iName, fName, dName, sum }) s.Visible = on; line.Visible = on;
            if (!on) { pi.Show(V3.Zero, V3.Zero, false); pf.Show(V3.Zero, V3.Zero, false); dp.Show(V3.Zero, V3.Zero, false); dash1.Visible = dash2.Visible = false; return; }
            double p0 = M.Mass * M.V, z = M.Zero, a = p0 * M.Full, b = p * M.Full; bool changed = stage != Stage.Ready && Share > 0, over = stage == Stage.Done || Share >= 1;
            title.Text = "p in kg·m·s⁻¹, right is positive"; title.At = board.At(1.5, 1.0, 0.05);
            pi.Show(board.At(z, 0.55, 0.1), new V3(a, 0, 0)); pf.Show(board.At(z, 0.05, 0.1), new V3(b, 0, 0), changed); dp.Show(board.At(z + a, -0.45, 0.1), new V3(b - a, 0, 0), changed);
            iName.Text = "p(i) = " + Signed(p0); fName.Text = changed ? (over ? "p(f) = " : "p now = ") + Signed(Tidy(p)) : ""; dName.Text = changed ? (over ? "Δp = " : "change = ") + Signed(Tidy(p - p0)) : "";
            if (dashA != a || !dash1.Visible) { dashA = a; Dashes(dash1, new[] { (new V3(0, 0.55, 0), new V3(0, -0.45, 0)) }, 0.02, 0.14); }
            dash1.Visible = changed; dash1.At = board.At(z + a, 0, 0.02); if (dash2.Points.Length == 0) Dashes(dash2, new[] { (new V3(0, 0.05, 0), new V3(0, -0.45, 0)) }, 0.02, 0.14); dash2.Visible = changed; dash2.At = board.At(z + b, 0, 0.02);
            sum.Text = stage == Stage.Done ? $"Δp ÷ Δt = {Signed(Gain)} ÷ {Num(Seconds, 3)} s = {Signed(Newtons)} N, the net force" : changed ? "The net force acts for " + Num(time.Value) + " " + M.TimeUnit + pace : "No net force: the momentum is constant"; sum.Colour = stage == Stage.Done ? "C2410C" : "475569";
        }
        double dashA = double.NaN;

        void DrawSystem(bool on)
        {
            foreach (var r in rows) r.Visible = on; border.Visible = borderName.Visible = on;
            for (int i = 0; i < 3; i++) { outside[i].Hide(); within[i].Hide(); other[i].Hide(); }
            if (!on) { drawn = -1; return; }
            var s = Systems[which.Index]; bool both = system.Index == 1; int key = which.Index * 2 + system.Index;
            var (x0, y0, x1, y1) = both ? s.large : s.small; double front = which.Index == Car ? -1.75 : -0.8;
            if (drawn != key) { drawn = key; V3 a = new V3(x0, y0, front), b = new V3(x1, y0, front), c = new V3(x1, y1, front), d = new V3(x0, y1, front); Dashes(border, new[] { (a, b), (b, c), (c, d), (d, a) }, 0.05, 0.22); }
            borderName.Text = "border of the system"; borderName.At = new V3((x0 + x1) / 2, which.Index == Ball && !both ? y0 - 0.2 : y1 + 0.17, front);

            var lines = new List<(string text, string colour)>(); bool any = false;
            for (int i = 0; i < s.pushes.Length; i++)
            {
                var f = s.pushes[i]; bool onIt = f.On == s.inside[0] || both && f.On == s.inside[1], byIt = f.By == s.inside[0] || both && f.By == s.inside[1];
                var arrow = !onIt ? other[i] : byIt ? within[i] : outside[i]; any |= onIt && !byIt;
                arrow.Name.Text = f.Name; arrow.Show(f.From, f.Along, f.Word); string big = char.ToUpper(f.Name[0]) + f.Name.Substring(1);
                if (onIt) lines.Add((byIt ? $"{big}: internal force" : $"{big}: external force", byIt ? "1D4ED8" : "B91C1C"));
            }
            string isolated = any ? "Net external force is not zero: not an isolated system" : "Net external force is zero: an isolated system";
            lines.Add((isolated, any ? "B91C1C" : "047857")); lines.Add((any ? "The momentum of the system changes." : "The total momentum of the system stays constant.", "0F172A")); if (lines.Count < 5) lines.Add((which.Index == Car && both ? "We leave out the Sun and the Moon." : s.note, "475569"));
            title.Visible = true; title.Text = $"System: {(both ? s.both : s.one).ToLower().Replace("earth", "Earth")}"; title.At = board.At(0, 1.0, 0.05);
            for (int i = 0; i < 5; i++) { rows[i].Text = i < lines.Count ? lines[i].text : ""; if (i < lines.Count) rows[i].Colour = lines[i].colour; }
        }
        int drawn = -1;

        public override Graph Graph()
        {
            if (part.Index != 0 || trace.Count < 2 && old.Count == 0) return null;
            var g = new Graph { Title = "Momentum against time. The gradient is the net force.", X = $"Time that the force acts (s)", Y = which.Index == Rocket ? "Momentum (×10⁶ kg·m·s⁻¹)" : which.Index == Car ? "Momentum (×10³ kg·m·s⁻¹)" : "Momentum (kg·m·s⁻¹)", MinX = 0 };
            g.Series.AddRange(old); if (stage == Stage.Moving && trace.Count > 1) g.Series.Add(new Series { Name = "this run", Colour = "0F172A", Line = true, Points = trace });
            return g;
        }

        double BallChange => qBall * -qBack - qBall * qSpeed;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Vectors when a car brakes", Marks = 2, Ask = "A car moves to the right and brakes, but does not stop. On paper, draw arrows for p<sub>i</sub>, p<sub>f</sub> and Δp. Then choose every statement that is true.",
                Options = new[] { "The arrow for p<sub>f</sub> points to the right and is shorter than the one for p<sub>i</sub>", "The arrow for Δp points to the left", "The net force on the car points to the left", "The arrow for p<sub>f</sub> points to the left", "The arrow for Δp points to the right, like the motion" }, Rights = new[] { 0, 1, 2 },
                Why = "Momentum has the direction of the velocity: to the right. The net force and Δp always have the same direction, here opposite to the motion.",
                Slips = { new Slip { Option = 3, Code = "slowing-is-turning", Help = "The car still moves to the right. Which direction does its momentum have?" }, new Slip { Option = 4, Code = "change-along-motion", Help = "Δp = p<sub>f</sub> − p<sub>i</sub>. Which one is larger here?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Change in momentum of a ball that turns back", Marks = 3, Unit = "kg·m·s⁻¹", Within = 0.01, Ask = $"A soccer ball of mass {Num(qBall)} kg moves to the right at {Num(qSpeed)} m·s⁻¹. A player kicks it back, and it moves to the left at {Num(qBack)} m·s⁻¹. Take right as positive. Calculate the change in momentum of the ball, with its sign.",
                Answer = () => BallChange,
                Slips =
                {
                    new Slip { Code = "direction-ignored", Value = () => qBall * (qBack - qSpeed), Help = "The ball turns back, so the two velocities have opposite signs." }, new Slip { Code = "direction-ignored", Value = () => -qBall * (qBack - qSpeed), Help = "The ball turns back, so the two velocities have opposite signs." },
                    new Slip { Code = "initial-minus-final", Value = () => -BallChange, Help = "Δp is final minus initial. Check the sign." }, new Slip { Code = "mass-left-out", Value = () => -qBack - qSpeed, Help = "This is the change in velocity. Multiply by the mass." }
                },
                Working = () => new[] { "Δp = mv<sub>f</sub> − mv<sub>i</sub>", $"= ({Num(qBall)})(−{Num(qBack)}) − ({Num(qBall)})({Num(qSpeed)})", $"= {Num(BallChange)} kg·m·s⁻¹, so it is to the left" }
            });
            Questions.Add(new Question
            {
                Concept = "Net force of a rocket engine", Marks = 3, Unit = "N", Within = 0.01, Ask = $"The second stage of a rocket has a mass of {Num(qRocketM)} kg. Its engine burns for {Num(qBurn)} s and the velocity increases from {Num(qRocketV)} m·s⁻¹ to {Num(qRocketV + qGain)} m·s⁻¹ in the same direction. Calculate the net force on it. Take the mass as constant.",
                Answer = () => qRocketM * qGain / qBurn,
                Slips = { new Slip { Code = "momentum-only", Value = () => qRocketM * qGain, Help = "This is the change in momentum. The net force is the rate of change of momentum." }, new Slip { Code = "times-time", Value = () => qRocketM * qGain * qBurn, Help = "F<sub>net</sub> = Δp ÷ Δt. You multiplied by the time." }, new Slip { Code = "final-momentum", Value = () => qRocketM * (qRocketV + qGain) / qBurn, Help = "You used the final momentum. Use the CHANGE in momentum." } },
                Working = () => new[] { "F<sub>net</sub> = Δp ÷ Δt = (mv<sub>f</sub> − mv<sub>i</sub>) ÷ Δt", $"= (({Num(qRocketM)})({Num(qRocketV + qGain)}) − ({Num(qRocketM)})({Num(qRocketV)})) ÷ {Num(qBurn)}", $"= {Num(qRocketM * qGain / qBurn, 0)} N, in the direction of the motion" }
            });
            Questions.Add(new Question
            {
                Concept = "Isolated system", Marks = 2, Ask = "What is an isolated system in physics?",
                Options = new[] { "A system on which the net external force is zero", "A system on which no forces act, and in which no forces act", "A system that is at rest", "A system of only one object" },
                Why = "Internal forces may act in an isolated system. They come in pairs that cancel, so the total momentum stays constant.",
                Slips = { new Slip { Option = 1, Code = "no-forces-at-all", Help = "Look at the car and the Earth together in “Systems”. Did forces act inside the border?" }, new Slip { Option = 2, Code = "isolated-is-rest", Help = "The rocket and its gas move. Which forces decide whether they are an isolated system?" }, new Slip { Option = 3, Code = "one-object", Help = "The car alone was one object. Was it an isolated system?" } }
            });
            Questions.Add(new Question
            {
                Concept = "External forces", Marks = 2, Ask = "A bakkie pulls a trailer along a road with a tow bar. Choose the system “bakkie and trailer”. Which forces are EXTERNAL? Choose every one.",
                Options = new[] { "The friction of the road on the wheels of the bakkie", "The air friction on the trailer", "The pull of the tow bar on the trailer", "The pull of the trailer on the bakkie" }, Rights = new[] { 0, 1 },
                Why = "The road and the air are outside the system. The tow bar joins two parts of the system, so its forces are internal.",
                Slips = { new Slip { Option = 2, Code = "internal-as-external", Help = "Draw the border around the bakkie and the trailer. Is the tow bar inside or outside?" }, new Slip { Option = 3, Code = "internal-as-external", Help = "Is the trailer inside or outside the border?" } }
            });
        }
    }
}
