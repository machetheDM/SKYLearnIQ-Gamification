using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Two test dummies in a minibus taxi that brakes, crashes or pulls away. In this scene 1 unit is 1 m. Right is positive.
    /// The road moves past the taxi. In the crash the camera stops with the barrier. The second part is about pairs of forces.
    /// </summary>
    public class NewtonSeatBelt : Experiment
    {
        const int Brake = 0, Crash = 1, Away = 2;
        const double Mass = 60, G = 9.8;
        const double Crush = 0.6, Give = 0.25, Gap = 0.75, Hit = 0.08;      // m: the nose folds, the belt stretches, free space, how far the chest moves after it touches
        const double Slowing = 7, Pulling = 2.5, Lead = 1.1, Chest = 0.36, HipY = 0.87;   // m·s⁻², m·s⁻², s before the event, m from hip to chest, and the height of the hips
        enum Stage { Ready, Approach, Event, Done }

        /// <summary>One dummy: how far it is ahead of its place in the taxi, its velocity and the net force on it.</summary>
        class Rider
        {
            public Prop Dummy; public double HipX; public bool Belt;
            public double Ahead, Speed, Force, Largest, Stopped;
            public Shape Strap, Lap; public AtpForcesArrow V, F; public Sign Tag, Result; public double Drawn = double.NaN; public readonly List<(double, double)> Trace = new List<(double, double)>();
        }

        // Every force of the second part: what it acts on, what exerts it, its kind, its direction and its size.
        static readonly (string name, string on, string by, string kind, V3 way)[] Forces =
        {
            ("Belt on passenger", "passenger", "belt", "belt", new V3(-1, 0, 0)), ("Passenger on belt", "belt", "passenger", "belt", new V3(1, 0, 0)),
            ("Earth on passenger (w)", "passenger", "Earth", "gravity", new V3(0, -1, 0)), ("Passenger on Earth", "Earth", "passenger", "gravity", new V3(0, 1, 0)),
            ("Seat on passenger (N)", "passenger", "seat", "seat", new V3(0, 1, 0)), ("Passenger on seat", "seat", "passenger", "seat", new V3(0, -1, 0))
        };
        static double Size(int i) => i < 2 ? Mass * Slowing : Mass * G;

        Stage stage;
        double clock, driven, taxiV, taxiX, spin;
        readonly HashSet<int> found = new HashSet<int>();
        readonly List<(double, double)> taxiTrace = new List<(double, double)>();
        double qMass, qSpeed, qTime;

        Prop taxi, road, barrier;
        Rider front, back;
        LabChoice part, happening, belts, first, second;
        LabSlider speed;
        AtpForcesArrow taxiArrow, one, two;
        AtpForcesBoard board; readonly Sign[] checks = new Sign[5]; Sign verdict; Sign slow;

        public override string Id => "newton-seat-belt";
        public override string Title => "Why you need a seat belt";
        public override string Topic => "Newton's laws";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Use Newton's first law to see why a passenger keeps moving when a taxi stops, and find the action–reaction pairs of forces on a passenger.";
        public override string[] Method => new[]
        {
            "Choose what the taxi does and who wears a belt. Start.",
            "Compare the green arrows (velocity) of the taxi and of each dummy. Look at the graph.",
            "Do the crash with one belt on. Compare the stopping times and the net forces.",
            "Choose “Pairs of forces”. For each force on the passenger, find its reaction force."
        };
        public override string[] Safety => new[] { "Wear a seat belt on every trip, also in the back and also in a taxi.", "Never try this. Crash tests use dummies." };
        public override string Model => "We ignore the friction between the dummies and the seats. Each net force is constant while a dummy stops: the nose of the taxi folds 0,6 m, the belt gives 0,25 m, and a dummy without a belt stops in only 8 cm. In a real crash the forces rise and fall.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma", "F<sub>net</sub>Δt = Δp", "p = mv", "Mass of each dummy: 60 kg", "1 m·s⁻¹ = 3,6 km·h⁻¹" };

        protected override void Build()
        {
            qMass = 50 + 5 * Random.Next(0, 7); qSpeed = 12 + Random.Next(0, 6); qTime = new[] { 0.1, 0.12, 0.15 }[Random.Next(3)];

            Scene.Room = "AtpForcesSkyline";
            road = Scene.Add("AtpForcesRoad"); taxi = Scene.Add("AtpForcesTaxi"); barrier = Scene.Add("AtpForcesBarrier"); taxi.Tap = barrier.Tap = "go";
            front = Seat("Front", "f"); back = Seat("Back", "b");
            taxiArrow = new AtpForcesArrow(Scene, "v of the taxi", "475569", "334155", 0.045, 0.2);
            slow = Scene.Label("", 0.4, 2.98, 0, 0.21, "475569");
            one = new AtpForcesArrow(Scene, "", "2563EB", "1D4ED8", 0.035, 0.115); two = new AtpForcesArrow(Scene, "", "EA580C", "C2410C", 0.035, 0.115);
            board = new AtpForcesBoard(Scene, new V3(2.16, 1.1, -1.5), 1.62, 1.72, 0.03);
            board.Words("Are they a pair?", 0, 0.7, 0.145);
            for (int i = 0; i < 5; i++) checks[i] = board.Words("", 0, 0.44 - i * 0.2, 0.108); verdict = board.Words("", 0, -0.68, 0.135);

            var go = Button("go", "Start", Go, true); go.Text = () => stage == Stage.Ready ? "Start" : stage == Stage.Done ? "Set up again" : "Wait…"; go.Enabled = () => stage == Stage.Ready || stage == Stage.Done;
            part = Choice("part", "What to look at", new[] { "The ride", "Pairs of forces" }, () => { Reset(); Say(); });
            happening = Choice("event", "The taxi", new[] { "Brakes hard", "Hits a barrier", "Pulls away" }, () => { Reset(); Say(); });
            belts = Choice("belts", "Who wears a belt?", new[] { "Front", "Back", "Both", "Nobody" }, () => { Reset(); Say(); });
            speed = Slider("speed", "Speed of the taxi", 20, 60, 10, 40, "km·h⁻¹", () => { Reset(); Say(); });
            first = Choice("first", "Blue force", Forces.Select(f => f.name).ToArray(), Pair); second = Choice("second", "Orange force", Forces.Select(f => f.name).ToArray(), Pair); second.Index = 4;
            foreach (var c in new LabControl[] { go, happening, belts, speed }) c.Visible = () => part.Index == 0;
            speed.Visible = () => part.Index == 0 && happening.Index != Away; first.Visible = second.Visible = () => part.Index == 1;
            foreach (var c in new LabControl[] { happening, belts, speed }) c.Enabled = go.Enabled;
            Read("Net force, front", () => part.Index == 1 ? "–" : Kilo(front)); Read("Net force, back", () => part.Index == 1 ? "–" : Kilo(back)); Read("Pairs found", () => found.Count + " of 3");
            Reset(); Message = "Two dummies sit in a taxi. Only the front one wears a belt. Which one keeps moving when the taxi brakes?";
            Ask();
        }

        Rider Seat(string at, string id)
        {
            var spot = taxi.Anchor(at);
            var r = new Rider { Dummy = Scene.Add("MomentumDummy", spot.X, spot.Y, spot.Z, 0, id), HipX = spot.X };
            r.Strap = Scene.Shape("DC2626"); r.Lap = Scene.Shape("DC2626");
            r.V = new AtpForcesArrow(Scene, "v", "059669", "047857", 0.035, 0.17); r.F = new AtpForcesArrow(Scene, "F", "EA580C", "C2410C", 0.04, 0.17);
            r.Tag = Scene.Label("", spot.X - 0.1, 2.42, 0, 0.17); r.Result = Scene.Label("", spot.X, 2.85, 0, 0.17);
            return r;
        }
        string Kilo(Rider r) => r.Largest < 1 ? "0 N" : Num(Math.Round(r.Largest / 100) * 100, 0) + " N";

        double First => happening.Index == Away ? 0 : speed.Value / 3.6;

        void Reset()
        {
            stage = Stage.Ready; clock = -Lead; taxiX = 0; driven = 0; taxiV = First; taxiTrace.Clear();
            front.Belt = belts.Index == 0 || belts.Index == 2; back.Belt = belts.Index == 1 || belts.Index == 2;
            foreach (var r in new[] { front, back }) { r.Ahead = r.Force = r.Largest = r.Stopped = 0; r.Speed = First; r.Trace.Clear(); }
        }

        void Say()
        {
            if (part.Index == 1) { Pair(); return; }
            Message = happening.Index == Away ? "The taxi is at rest. What will the dummies do when it pulls away?" : belts.Index == 3 ? "Nobody wears a belt. Which force can stop the dummies?" : "Predict: what will each dummy do? Then start.";
        }

        void Go()
        {
            if (stage == Stage.Done) { Reset(); Say(); return; }
            stage = Stage.Approach; Message = happening.Index == Away ? "The driver is ready to pull away." : "Constant velocity: the taxi and both dummies move together.";
        }

        // ---- the rules. t is the time since the taxi began to brake, crash or pull away, in s.
        double End => happening.Index == Away ? 2.4 : happening.Index == Crash ? 1.95 / First : Math.Max(First / Slowing, 0.8) + 0.05;
        double Rate => stage == Stage.Approach ? 1 : happening.Index == Away ? 1 : happening.Index == Crash ? End / 4.2 : 0.3;

        void TaxiAt(double t, out double x, out double v)
        {
            double u = First;
            if (happening.Index == Away) { x = Pulling * t * t / 2; v = Pulling * t; return; }
            double a = happening.Index == Crash ? u * u / (2 * Crush) : Slowing, s = Math.Min(t, u / a); x = u * s - a * s * s / 2; v = u - a * s;
        }

        void RiderAt(Rider r, double t)
        {
            double u = First; TaxiAt(t, out double x, out double v);
            if (happening.Index == Away) { r.Speed = v; r.Ahead = -0.05 * Math.Min(1, t / 0.25); r.Force = Mass * Pulling; return; }
            if (happening.Index == Crash)
            {
                // With a belt the dummy stops over the length that the nose folds and the belt gives. Without one it moves on until it hits something.
                double free = r.Belt ? 0 : (Crush + Gap) / u, over = r.Belt ? Crush + Give : Hit, a = u * u / (2 * over), s = Math.Min(Math.Max(0, t - free), u / a);
                r.Speed = u - a * s; r.Ahead = u * Math.Min(t, free) + u * s - a * s * s / 2 - x; r.Force = t > free && s < u / a ? Mass * a : 0; r.Stopped = u / a; return;
            }
            if (r.Belt) { r.Speed = v; r.Ahead = 0.07 * Math.Min(1, t / 0.15); r.Force = v > 0 ? Mass * Slowing : 0; r.Stopped = u / Slowing; return; }
            double touch = Math.Sqrt(2 * Gap / Slowing), faster = Slowing * touch, soft = faster * faster / (2 * Hit), last = faster / soft;
            if (t < touch) { r.Speed = u; r.Ahead = u * t - x; r.Force = 0; }
            else { double s = Math.Min(t - touch, last); r.Speed = Math.Max(0, v + faster - soft * s); r.Ahead = Gap + faster * s - soft * s * s / 2; r.Force = t - touch < last ? Mass * (soft + Slowing) : v > 0 ? Mass * Slowing : 0; r.Stopped = last; }
        }

        protected override void Tick(double dt)
        {
            double before = taxiV * dt;
            if (stage == Stage.Approach)
            {
                clock = Math.Min(0, clock + dt); driven += First * dt;
                if (clock >= 0) { stage = Stage.Event; Message = happening.Index == Away ? "The taxi speeds up. The dummies tend to stay at rest until the seats push them." : happening.Index == Crash ? "The nose of the taxi folds up. Watch the velocity of each dummy." : "The brakes slow down the taxi. Watch the velocity of each dummy."; }
            }
            else if (stage == Stage.Event)
            {
                double was = clock; clock = Math.Min(End, clock + dt * Rate); before = taxiV * (clock - was);
                if (clock >= End) { stage = Stage.Done; Message = Ending(); }
            }
            if (stage == Stage.Event || stage == Stage.Done && taxiTrace.Count > 0)
            {
                TaxiAt(clock, out taxiX, out taxiV); foreach (var r in new[] { front, back }) { RiderAt(r, clock); r.Largest = Math.Max(r.Largest, r.Force); }
            }
            if (stage == Stage.Approach || stage == Stage.Event)
                if (taxiTrace.Count == 0 || clock - taxiTrace[taxiTrace.Count - 1].Item1 > End / 90 || stage == Stage.Done) { taxiTrace.Add((clock, taxiV)); front.Trace.Add((clock, front.Speed)); back.Trace.Add((clock, back.Speed)); }

            bool pairs = part.Index == 1, crash = happening.Index == Crash && !pairs;
            // In the crash the barrier stands still. For the other events the camera drives along.
            double at = crash ? taxiX : 0, past = driven + (crash ? 0 : taxiX), full = crash ? First * Lead : 0;
            taxi.At = new V3(at, 0, 0); road.At = new V3(Math.IEEERemainder(-past, 60), 0, 0); barrier.Visible = crash; barrier.At = new V3(2.57 + full - driven, 0, 0.2);
            if (stage == Stage.Ready && crash) barrier.At = new V3(2.57 + full, 0, 0.2);
            spin -= before / 0.32 * 180 / Math.PI; spin %= 360; taxi["WheelFront"].Turn = taxi["WheelBack"].Turn = new V3(0, 0, spin);
            taxi["Nose"].Scale = new V3(1 - at / 0.95, 1, 1); taxi["WheelFront"].Move = new V3(-0.3 * at / Crush, 0, 0);
            if (pairs) Scene.Look(1.12, 0.93, 0, 6.6, 3, 4); else Scene.Look(0.42, 1.42, 0, 9.6, 5, 5);

            foreach (var r in new[] { front, back }) Draw(r, at, pairs);
            taxiArrow.Show(new V3(at - 0.9, 0.43, -1.1), new V3(taxiV * 0.075, 0, 0), new V3(0.75, 0, 0), !pairs);
            slow.Visible = !pairs && stage == Stage.Event && Rate < 1; slow.Text = $"Slow motion: {Num(Math.Round(1 / Rate), 0)} times slower";
            Checks(pairs);
        }

        string Ending()
        {
            if (happening.Index == Away) return "The seats pushed both dummies forward. Before that, no horizontal force acted on them, so they stayed behind.";
            if (front.Belt && back.Belt) return "The belts stopped both dummies. Now try it without a belt.";
            if (!front.Belt && !back.Belt) return "Both dummies kept moving until they hit something. Now give one of them a belt.";
            return $"The dummy without a belt kept its velocity until it hit {(front.Belt ? "the front seat" : "the dashboard")}. Compare the two stopping times and forces.";
        }

        /// <summary>Force arrows of one ride have the same scale. The largest one is 1,5 long.</summary>
        double Reach => happening.Index == Away ? 0.6 / (Mass * Pulling) : 1.5 / (happening.Index == Crash ? Mass * First * First / (2 * Hit) : Mass * Slowing * (Gap / Hit + 1));

        void Draw(Rider r, double at, bool pairs)
        {
            double ahead = pairs ? 0.05 : r.Ahead, slide = ahead * (r.Belt || pairs ? 0.4 : 0.74), lean = Math.Asin(Math.Max(-0.9, Math.Min(0.9, (ahead - slide) / Chest))) * 180 / Math.PI, x = at + r.HipX + slide;
            var hip = new V3(x, HipY, -0.15); r.Dummy.At = hip; r.Dummy["Upper"].Turn = new V3(0, 0, -lean);
            V3 On(double dx, double dy, double dz) => hip + new V3(dx, dy, dz).Turned(new V3(0, 0, -lean));
            bool strapped = r.Belt || pairs && r == front; r.Strap.Visible = r.Lap.Visible = strapped;
            if (strapped && !(Math.Abs(r.Drawn - (at + ahead * 7)) < 0.002))
            {
                r.Drawn = at + ahead * 7;
                r.Strap.Tube(new[] { new V3(at + r.HipX - 0.3, 1.52, -0.42), On(-0.05, 0.56, -0.12), On(0.07, 0.52, -0.1), On(0.135, 0.4, -0.05), On(0.135, 0.2, 0.05), On(0.12, 0.05, 0.12) }, 0.022, 6);
                r.Lap.Tube(new[] { new V3(at + r.HipX - 0.2, 0.76, -0.36), On(-0.02, 0.05, -0.2), On(0.1, 0.09, -0.15), On(0.135, 0.09, 0), On(0.12, 0.09, 0.13) }, 0.022, 6);
            }
            var chest = On(0, Chest, 0); double v = r.Speed;
            r.V.Show(new V3(chest.X - 0.05, 2.22, -0.5), new V3(v * 0.075, 0, 0), new V3(0.13, 0, 0), !pairs);
            r.F.Show(new V3(chest.X - (r.Force > 0 && happening.Index == Away ? -0.1 : 0.1), chest.Y - 0.02, -0.75), new V3((happening.Index == Away ? 1 : -1) * (r.Force < 1 ? 0 : r.Force * Reach), 0, 0), new V3(happening.Index == Away ? 0.13 : -0.13, 0, 0), !pairs && stage == Stage.Event);
            r.Tag.Visible = !pairs; r.Tag.Text = r.Belt ? "belt" : "no belt"; r.Tag.Colour = r.Belt ? "047857" : "B91C1C"; r.Tag.At = new V3(at + r.HipX - 0.35, 2.52, -0.5);
            r.Result.Visible = !pairs && stage == Stage.Done && happening.Index != Away && r.Stopped > 0; r.Result.Colour = r.Tag.Colour;
            r.Result.Text = $"{(happening.Index == Crash || r.Belt ? "stopped in" : "hit lasted")} {Short(r.Stopped)} s\nnet force {Kilo(r)}"; r.Result.At = new V3(at + r.HipX - (r == back ? 0.5 : -0.5), 2.95, -0.5);
        }
        static string Short(double t) => Num(t, t < 0.1 ? 3 : 2);

        // ---- pairs of forces
        bool Same(int a, int b) => Forces[a].kind == Forces[b].kind;
        bool Opposite(int a, int b) => (Forces[a].way + Forces[b].way).Length < 0.01;
        bool IsPair(int a, int b) => a != b && Same(a, b) && Opposite(a, b) && Forces[a].on == Forces[b].by && Forces[a].by == Forces[b].on;

        void Pair()
        {
            if (part.Index != 1) return; int a = first.Index, b = second.Index;
            if (IsPair(a, b)) { bool fresh = found.Add(a / 2); Message = found.Count == 3 ? "You found all three action–reaction pairs." : fresh ? "That is an action–reaction pair. Choose another blue force and find its reaction." : "You have this pair already. Try another blue force."; }
            else Message = a == b ? "This is the same force twice. Choose another orange force." : "Not a pair. Read the board: which answers must change? Try another orange force.";
        }

        void Checks(bool pairs)
        {
            board.Show(pairs); int a = first.Index, b = second.Index;
            if (!pairs) { one.Hide(); two.Hide(); return; }
            void Line(int i, string ask, bool yes, string no = "no") { checks[i].Text = ask + " " + (yes ? "yes" : no); checks[i].Colour = yes ? "047857" : "B91C1C"; }
            Line(0, "Same kind of force?", Same(a, b)); Line(1, "Equal in size?", Math.Abs(Size(a) - Size(b)) < 1); Line(2, "Opposite directions?", Opposite(a, b));
            Line(3, "On two different objects?", Forces[a].on != Forces[b].on, "no, both on the " + Forces[a].on); checks[3].Text = Forces[a].on != Forces[b].on ? "On two different objects? yes" : $"Both act on the {Forces[a].on}"; Line(4, "At the same time?", true);
            bool ok = IsPair(a, b); verdict.Text = ok ? "Action–reaction pair" : "Not a pair"; verdict.Colour = ok ? "047857" : "B91C1C";
            Force(one, a, 0); Force(two, b, a == b ? 0.12 : 0);
        }

        void Force(AtpForcesArrow arrow, int i, double shift)
        {
            var from = i == 0 ? new V3(0.46, 1.2, -0.6) : i == 1 ? new V3(0.56, 1.32, -0.6) : i == 2 ? new V3(0.36, 1.1, -0.85) : i == 3 ? new V3(0.2, -0.46, -1.75) : i == 4 ? new V3(0.17, 0.79, -0.85) : new V3(0.17, 0.76, -0.85);
            var along = Forces[i].way * (Size(i) / 588 * 0.5); arrow.Name.Text = Forces[i].name;
            var name = i == 0 ? new V3(-0.2, 0.15, 0) : i == 1 ? new V3(-0.12, 0.17, 0) : i == 2 ? new V3(0.1, -0.1, 0) : i == 3 ? new V3(0, 0.12, 0) : i == 4 ? new V3(-0.46, -0.24, 0) : new V3(-0.3, -0.1, 0);
            arrow.Show(from + new V3(shift, 0, 0), along, name + new V3(0, shift * 1.4, 0));
        }

        public override Graph Graph()
        {
            if (part.Index != 0 || taxiTrace.Count < 2) return null;
            var g = new Graph { Title = "Velocity against time", X = "Time from the start of the event (s)", Y = "Velocity (m·s⁻¹)", MinX = -End * 0.15, MaxX = End };
            void Add(string name, string colour, List<(double, double)> p) => g.Series.Add(new Series { Name = name, Colour = colour, Line = true, Points = p.Where(q => q.Item1 >= -End * 0.15).ToList() });
            Add("taxi", "475569", taxiTrace);
            if (front.Belt == back.Belt) { Add("both dummies", front.Belt ? "059669" : "DC2626", front.Trace); return g; }
            Add("front dummy", front.Belt ? "059669" : "DC2626", front.Trace); Add("back dummy", back.Belt ? "059669" : "DC2626", back.Trace);
            return g;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Newton's first law", Marks = 2, Ask = "Which statement is Newton's first law of motion?",
                Options = new[] { "A body will remain in its state of rest or motion at constant velocity unless a non-zero net force acts on it", "A body will remain at rest unless a non-zero net force keeps it moving", "A body moves at constant velocity when a constant net force acts on it", "When a net force acts on a body, the body accelerates in the direction of the net force" },
                Why = "The law speaks of rest and of motion at constant velocity. Neither needs a net force.",
                Slips = { new Slip { Option = 1, Code = "motion-needs-force", Help = "The dummy without a belt kept its velocity. Which horizontal force kept it moving?" }, new Slip { Option = 2, Code = "motion-needs-force", Help = "A net force changes the velocity. What must the net force be when the velocity stays the same?" }, new Slip { Option = 3, Code = "second-law", Help = "This is part of the second law." } }
            });
            Questions.Add(new Question
            {
                Concept = "Why the passenger keeps moving", Marks = 2, Ask = "A taxi brakes hard. A passenger without a seat belt moves towards the front of the taxi. What is the reason?",
                Options = new[] { "The net force on the passenger is almost zero, so the passenger keeps the velocity that the taxi had", "The brakes exert a forward force on the passenger", "The passenger accelerates forward, because the taxi slows down", "The passenger is lighter than the taxi, so it is thrown forward" },
                Why = "The passenger obeys the first law: the velocity stays the same. The taxi slows down, so it is left behind. No force pushes the passenger forward.",
                Slips = { new Slip { Option = 1, Code = "forward-force", Help = "The brakes act on the wheels. Did you see any forward force on the dummy?" }, new Slip { Option = 2, Code = "forward-acceleration", Help = "Look at the graph: did the velocity of the dummy without a belt increase?" }, new Slip { Option = 3, Code = "mass-matters", Help = "Does Newton's first law say anything about light and heavy bodies?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Reaction force", Marks = 2, Ask = "The seat belt exerts a force on the passenger to the LEFT. Which force is the reaction to this force, by Newton's third law?",
                Options = new[] { "The force of the passenger on the belt, to the right", "The force of the seat on the passenger, to the right", "The force of the belt on the taxi, to the right", "The weight of the passenger, down" },
                Why = "When A exerts a force on B, B at the same time exerts a force of equal size on A, in the opposite direction. Change round the two objects: belt on passenger, passenger on belt.",
                Slips = { new Slip { Option = 1, Code = "same-object", Help = "The two forces of a pair act on two different objects. On which object does this one act?" }, new Slip { Option = 2, Code = "third-object", Help = "Only two objects take part in a pair. Which are they here?" }, new Slip { Option = 3, Code = "different-kind", Help = "Both forces of a pair are of the same kind, and in opposite directions." } }
            });
            Questions.Add(new Question
            {
                Concept = "Weight and normal force", Marks = 2, Ask = "On a level road, the weight of a passenger and the normal force of the seat on the passenger are equal in size and opposite. Why are they NOT an action–reaction pair? Choose every right reason.",
                Options = new[] { "They act on the same object", "They are different kinds of forces: one is gravitational, the other is a contact force", "They do not act at the same time", "The normal force is always larger" }, Rights = new[] { 0, 1 },
                Why = "The reaction to the weight is the pull of the passenger on the Earth. The reaction to the normal force is the push of the passenger on the seat.",
                Slips = { new Slip { Option = 2, Code = "time-differs", Help = "Both forces act all the time while the passenger sits." }, new Slip { Option = 3, Code = "sizes-differ", Help = "Read the question again: how do their sizes compare?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Net force of a belt", Marks = 3, Unit = "N", Within = 0.01, Ask = $"In a crash, a seat belt brings a passenger of mass {Num(qMass)} kg from {Num(qSpeed)} m·s⁻¹ to rest in {Num(qTime)} s. Calculate the magnitude of the average net force on the passenger.",
                Answer = () => qMass * qSpeed / qTime,
                Slips = { new Slip { Code = "times-time", Value = () => qMass * qSpeed * qTime, Help = "F<sub>net</sub> = Δp ÷ Δt. You multiplied by the time." }, new Slip { Code = "mass-left-out", Value = () => qSpeed / qTime, Help = "This is the size of the acceleration. Now use the mass." }, new Slip { Code = "momentum-only", Value = () => qMass * qSpeed, Help = "This is the change in momentum. How quickly does it happen?" } },
                Working = () => new[] { "F<sub>net</sub>Δt = Δp = mv<sub>f</sub> − mv<sub>i</sub>", $"F<sub>net</sub>({Num(qTime)}) = 0 − ({Num(qMass)})({Num(qSpeed)})", $"F<sub>net</sub> = −{Num(qMass * qSpeed / qTime, 0)} N, so the magnitude is {Num(qMass * qSpeed / qTime, 0)} N", "Without a belt Δp is the same, but Δt is about ten times shorter. The net force is then about ten times larger." }
            });
        }
    }
}
