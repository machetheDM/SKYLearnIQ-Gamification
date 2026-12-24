using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A learner on a scale in a lift. In this scene 1 unit is 1 m. The lift stays in the middle and the building moves past it.
    /// Up is positive.
    /// </summary>
    public class NewtonLift : Experiment
    {
        const int Rest = 0, Faster = 1, Steady = 2, Slower = 3, Cut = 4, Earth = 0, Mars = 1, Moon = 2, Orbit = 3;
        const double Storey = 3.2, Ride = 4, Cruise = 3, FallTime = 2, TrueScale = 0.0016;
        // Weight per kilogram, in N·kg⁻¹. In orbit 400 km up it is GM/r², with the values of the data sheet.
        static readonly double[] Field = { 9.8, 3.7, 1.6, 6.67e-11 * 5.98e24 / (6.78e6 * 6.78e6) };
        static readonly string[] Views = { "Earth", "Mars", "Moon", "Orbit" };
        enum Stage { Ready, Moving, Stopped }

        double mass, clock, travelled, start, height, floating;
        Stage stage;
        double qMass, qSlow, qWeight;

        Prop lift, scale, person, tower, places;
        Figure body;
        LabChoice place, motion, way;
        LabSlider rateHere, rateMoon;
        Shape cable, stub;
        Sign display;
        readonly List<Sign> floors = new List<Sign>();
        AtpForcesVector normal, weight, net;
        Sign nName, wName, netName, none, larger;
        AtpForcesArrow velocity, acceleration;

        public override string Id => "newton-lift";
        public override string Title => "On a scale in a lift";
        public override string Topic => "Newton's laws";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find how the reading of a scale in a lift depends on the lift's acceleration, and tell weight, normal force and mass apart.";
        public override string[] Method => new[]
        {
            "Record the scale reading while the lift is at rest.",
            "Choose a motion, a direction and an acceleration. Start the lift. The clock stops by itself so that you can record.",
            "Do this for lifts that speed up, move at constant velocity and slow down, both up and down.",
            "Cut the cable, and record the reading in free fall.",
            "Take the lift to the Moon or Mars, or go into orbit. Compare the graphs."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Acceleration of the lift"), ("Dependent", "Reading of the scale (the normal force)"), ("Controlled", "The same learner on the same scale")
        };
        public override string[] Safety => new[] { "A real lift hangs from several cables, and brakes grip the rails if it falls. Nobody ever cuts a cable.", "Never jump in a lift or hold its doors open." };
        public override string Model => "This scale shows newtons. A bathroom scale divides the force by 9,8 and shows kilograms. We ignore air friction. The cable is cut only in this virtual lift.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma", "w = mg", "g on the Earth = 9,8 m·s⁻²", "g on Mars = 3,7 m·s⁻²", "g on the Moon = 1,6 m·s⁻²", "Up is positive" };

        protected override void Build()
        {
            mass = 50 + 0.5 * Random.Next(0, 31);
            qMass = 60 + 2 * Random.Next(0, 11); qSlow = 1.2 + 0.2 * Random.Next(0, 5); qWeight = 9.8 * (100 + 25 * Random.Next(0, 5));

            Scene.Room = ""; Scene.Look(0.85, 1.35, 0, 10.6, 5, 4);
            places = Scene.Add("AtpForcesPlaces"); tower = Scene.Add("AtpForcesTower"); lift = Scene.Add("AtpForcesLift"); lift.Tap = "go";
            scale = Scene.Add("AtpForcesScale", 0.25, 0, -0.1); person = Scene.Add("Learner", 0.25, 0.08, -0.1, 62); person.Tap = "go"; body = new Figure(person);
            display = Scene.Display(lift, "Display", 0.3, "4ADE80");
            cable = Scene.Shape("1F2937").Tube(new[] { new V3(0, 3.0, 0.1), new V3(0, 12, 0.1) }, 0.035, 8); stub = Scene.Shape("1F2937").Tube(new[] { new V3(0, 2.8, 0.1), new V3(0, 3.0, 0.1) }, 0.035, 8);
            for (int i = 0; i < 5; i++) { var s = Scene.Label("", -3.35, 0, 1.36, 0.5, "475569"); s.Floats = false; floors.Add(s); }

            var board = new AtpForcesBoard(Scene, new V3(3.0, 1.35, -0.3), 2.3, 3.5);
            board.Words("Forces on the learner", 0, 1.52, 0.21); larger = board.Words("arrows drawn 4 times longer", 0, 1.27, 0.135, "475569"); board.Mark("0F172A", 0.075, Dot, Middle);
            boardAt = board;
            normal = new AtpForcesVector(Scene, "2563EB", 0.04); weight = new AtpForcesVector(Scene, "7C3AED", 0.04); net = new AtpForcesVector(Scene, "EA580C", 0.032);
            nName = board.Words("", 0, 0, 0.19, "1D4ED8"); wName = board.Words("", 0, 0, 0.19, "6D28D9"); netName = board.Words("", 0, -1.52, 0.19, "C2410C"); none = board.Words("no normal force", Dot + 0.15, 0.4, 0.17, "1D4ED8");
            velocity = new AtpForcesArrow(Scene, "v", "059669", "047857", 0.035, 0.2); acceleration = new AtpForcesArrow(Scene, "a", "EA580C", "C2410C", 0.035, 0.2);

            var go = Button("go", "Start the lift", Go, true);
            go.Text = () => stage == Stage.Moving ? "Stop the clock" : motion.Index == Cut ? (stage == Stage.Ready ? "Cut the cable" : "Cut it again") : stage == Stage.Ready ? "Start the lift" : "Run it again";
            motion = Choice("motion", "Motion of the lift", new[] { "At rest", "Speeds up", "Constant velocity", "Slows down", "Cable cut" }, Reset);
            go.Visible = () => place.Index != Orbit && motion.Index != Rest;
            way = Choice("way", "Direction", new[] { "Up", "Down" }, Reset);
            rateHere = Slider("rate", "Size of the acceleration", 0.5, 3, 0.5, 2, "m·s⁻²", Reset); rateMoon = Slider("rateMoon", "Size of the acceleration", 0.25, 1.5, 0.25, 1, "m·s⁻²", Reset);
            place = Choice("place", "Place", new[] { "Earth", "Mars", "Moon", "In orbit" }, Travel);
            motion.Visible = () => place.Index != Orbit;
            way.Visible = () => place.Index != Orbit && motion.Index != Rest && motion.Index != Cut; rateHere.Visible = () => way.Visible() && motion.Index != Steady && place.Index != Moon; rateMoon.Visible = () => way.Visible() && motion.Index != Steady && place.Index == Moon;
            place.Enabled = () => Table.Rows.Count >= 4;
            Read("Scale", () => Num(Shown, 0) + " N"); Read("Acceleration", () => (Now > 0 ? "+" : "") + Num(Now, 1) + " m·s⁻²");

            Table.Columns = new[] { new Column("Place"), new Column("Motion"), new Column("a", "m·s⁻²", 2), new Column("Scale, N", "N", 0) };
            Table.Needed = 6; Table.MaxRows = 14;
            Reset(); Message = "The learner stands on a scale in a lift at rest. Record the reading, then choose a motion.";
            Ask();
        }
        AtpForcesBoard boardAt;
        const double Dot = -0.1, Middle = -0.05;      // the dot of the free-body diagram

        double G => Field[place.Index];
        /// <summary>The forces on the Moon are so small that their arrows are drawn longer. The board says so.</summary>
        double ArrowScale => place.Index == Moon ? 4 * TrueScale : TrueScale;
        /// <summary>A lift that hangs from a cable can't speed up downwards faster than g, so the Moon has a smaller range.</summary>
        LabSlider rate => place.Index == Moon ? rateMoon : rateHere;
        double Sign => way.Index == 0 ? 1 : -1;
        /// <summary>The acceleration that the learner chose, with up as positive.</summary>
        double Chosen => place.Index == Orbit || motion.Index == Cut ? -G : motion.Index == Faster ? Sign * rate.Value : motion.Index == Slower ? -Sign * rate.Value : 0;
        double Now => place.Index == Orbit || stage != Stage.Ready ? Chosen : 0;
        double Weight => mass * G;
        double Normal => Math.Max(0, mass * (G + Now));
        double Shown => Normal < 0.5 ? 0 : Math.Round(Normal);
        bool Falling => Normal < 0.5;
        double Duration => motion.Index == Cut ? FallTime : motion.Index == Slower ? Ride - 0.3 : Ride;
        double Velocity => stage == Stage.Ready || place.Index == Orbit ? 0
            : motion.Index == Faster ? Sign * rate.Value * clock : motion.Index == Slower ? Sign * rate.Value * (Ride - clock) : motion.Index == Steady ? Sign * Cruise : motion.Index == Cut ? -G * clock : 0;

        void Reset()
        {
            stage = Stage.Ready; clock = travelled = 0;
            start = Storey * (motion.Index == Cut || way.Index == 1 && motion.Index != Rest ? 24 : 5);
            Message = motion.Index == Rest ? "The lift is at rest. Read the scale and record." : motion.Index == Cut ? "Before you cut the cable: what will the scale show?" : "Before you start: will the scale show more than the weight, less, or the same?";
        }

        void Travel()
        {
            if (place.Index == Orbit) { motion.Index = Rest; }
            Reset();
            Message = place.Index == Orbit ? "The cabin moves around the Earth, 400 km up. There is no cable and no engine: it is in free fall all the time. Compare w with the scale reading."
                : place.Index == Earth ? "Back on the Earth." : $"The same learner in the same lift, on {(place.Index == Mars ? "Mars" : "the Moon")}. What changed at rest: the mass, or the weight?";
        }

        void Go()
        {
            if (stage == Stage.Moving) { stage = Stage.Stopped; Message = "The clock is stopped. Record, or run it again."; return; }
            Reset(); stage = Stage.Moving;
            Message = motion.Index == Cut ? "The lift and the learner fall together." : motion.Index == Steady ? "The lift moves at constant velocity." : $"The lift moves {way.Picked.ToLower()} and {(motion.Index == Faster ? "speeds up" : "slows down")}. Look at the scale.";
        }

        protected override void Tick(double dt)
        {
            if (stage == Stage.Moving)
            {
                clock = Math.Min(Duration, clock + dt); double t = clock, a = rate.Value;
                travelled = motion.Index == Faster ? Sign * a * t * t / 2 : motion.Index == Slower ? Sign * a * (Ride * t - t * t / 2) : motion.Index == Steady ? Sign * Cruise * t : motion.Index == Cut ? -G * t * t / 2 : 0;
                if (clock >= Duration)
                {
                    stage = Stage.Stopped;
                    Message = motion.Index == Cut ? "The clock is stopped. The learner floats, but look at w: did the weight change? Record." : "The clock is stopped. Compare N with w, and the direction of a with the direction of v. Then record.";
                }
            }
            bool orbit = place.Index == Orbit, cut = motion.Index == Cut && stage != Stage.Ready;
            for (int i = 0; i < 4; i++) { places[Views[i] + "Sky"].Visible = place.Index == i; places[Views[i] == "Orbit" ? "OrbitEarth" : Views[i] + "Land"].Visible = place.Index == i; }

            // The building moves past the lift. It repeats every floor.
            height = start + travelled; int floor = (int)Math.Floor(height / Storey); double past = height - floor * Storey;
            tower.Visible = !orbit; tower.At = new V3(0, -past, 0); lift["Wings"].Visible = orbit;
            for (int i = 0; i < 5; i++) { floors[i].Visible = !orbit; floors[i].Text = Num(floor + i - 1); floors[i].At = new V3(-3.35, (i - 2) * Storey - past + 1.75, 1.36); }
            cable.Visible = !orbit; cable.At = new V3(0, cut ? -travelled : 0, 0); stub.Visible = !orbit;

            // The learner bends the knees a little when the floor pushes harder, and floats when it does not push at all.
            double to = orbit ? 0.34 + 0.05 * Math.Sin(drift += dt) : cut ? 0.2 * clock / FallTime : 0; floating = orbit || !cut ? Ease(floating, to, 5, dt) : to;
            double push = Falling ? 1 : Normal / Weight, loose = Math.Min(1, floating / 0.2);
            person.At = new V3(0.25, 0.08 + floating, -0.1); person.Turn = new V3(0, 62, orbit ? 5 * Math.Sin(drift * 0.6) : 0);
            shownPush = Ease(shownPush, push, 6, dt); double hip = 0.852 - 0.055 * Math.Max(-0.1, shownPush - 1) - 0.04 * loose;
            body.Pose(new V3(0, hip, 0), new V3(-0.16 * loose, 0.08 + 0.05 * loose, 0), new V3(0.05 * loose, 0.08, 0), 4 * loose);
            body.Arm("L", 45 * loose, 12 + 40 * loose); body.Arm("R", 30 * loose, 12 + 50 * loose);
            display.Text = Num(Shown, 0) + " N";

            // ---- the free-body diagram
            larger.Visible = place.Index == Moon;
            var dot = boardAt.At(Dot, Middle, 0.06);
            normal.Show(dot, new V3(0, Normal * ArrowScale, 0)); weight.Show(dot, new V3(0, -Weight * ArrowScale, 0));
            Beside(nName, $"N = {Num(Shown, 0)} N", dot + new V3(0.62, Math.Max(0.2, Normal * ArrowScale * 0.62), 0)); nName.Visible = !Falling; none.Visible = Falling;
            Beside(wName, $"w = {Num(Weight, 0)} N", dot + new V3(0.62, -Math.Max(0.2, Weight * ArrowScale * 0.62), 0));
            double difference = Normal - Weight; netName.Text = Math.Abs(difference) < 0.5 ? "Net force = 0" : $"Net force: {Num(Math.Abs(difference), 0)} N {(difference > 0 ? "up" : "down")}";
            net.Show(boardAt.At(-0.85, Middle - Math.Sign(difference) * Math.Abs(difference) * ArrowScale / 2, 0.06), new V3(0, difference * ArrowScale, 0));

            // ---- how the lift moves
            double v = Velocity, a0 = Now, vLong = Math.Sign(v) * Math.Min(1.7, Math.Abs(v) * 0.14), aLong = Math.Sign(a0) * Math.Min(1.7, Math.Abs(a0) * 0.3);
            velocity.Show(new V3(1.36, 1.2, -0.6), new V3(0, vLong, 0), new V3(0, Math.Sign(v) * 0.22, 0)); acceleration.Show(new V3(1.62, 1.2, -0.6), new V3(0, aLong, 0), new V3(0, Math.Sign(a0) * 0.22, 0));
        }
        double drift, shownPush = 1;
        static void Beside(Sign s, string text, V3 at) { s.Text = text; s.At = at; }

        protected override Cell[] Measure()
        {
            bool orbit = place.Index == Orbit; int n = Table.Rows.Count;
            if (stage == Stage.Moving) { Message = "Wait until the clock stops, or stop it."; return null; }
            if (stage == Stage.Ready && !orbit && motion.Index != Rest) { Message = motion.Index == Cut ? "Cut the cable first." : "Start the lift first."; return null; }
            string words = orbit ? "Free fall around the Earth" : motion.Index == Cut ? "Free fall" : motion.Index == Rest ? "At rest" : $"{way.Picked}, {motion.Picked.ToLower()}"; double a = Math.Round(Chosen, 2);
            if (Table.Rows.Any(r => r[0].Text == place.Picked && r[1].Text == words && Math.Abs(r[2].Number - a) < 0.01)) { Message = "This is already in the table. Change the motion or the acceleration."; return null; }
            bool falls = place.Index == Earth && motion.Index == Cut, fallen = falls || Table.Rows.Any(r => r[0].Text == "Earth" && r[1].Text == "Free fall"), away = place.Index != Earth || Table.Rows.Any(r => r[0].Text != "Earth");
            if (n >= 4 && !fallen) { Message = "First cut the cable on the Earth, and record what the scale shows."; return null; }
            if (n >= 5 && !away) { Message = "You have enough rows for the Earth. Now choose another place."; return null; }
            Message = n + 1 < 4 ? (a == 0 ? "Recorded. Now make the lift speed up or slow down." : "Recorded. Try the other direction, or another acceleration.")
                : !fallen ? "Recorded. Now choose “Cable cut”." : !away ? "Recorded. Now choose Mars, the Moon or an orbit." : "Recorded. Compare the lines on the graph.";
            return new Cell[] { place.Picked, words, a, Shown };
        }

        List<(double x, double y)> Points(string where) => Table.Rows.Where(r => r[0].Text == where).Select(r => (r[2].Number, r[3].Number)).ToList();

        public override Graph Graph()
        {
            if (Table.Rows.Count == 0) return null;
            var g = new Graph { Title = "Scale reading against acceleration", X = "Acceleration, up positive (m·s⁻²)", Y = "Scale reading (N)" };
            string[] c = { "2563EB", "DC2626", "475569", "059669" };
            for (int i = 0; i < 4; i++)
            {
                var p = Points(place.Options[i]); if (p.Count == 0) continue;
                g.Series.Add(new Series { Name = place.Options[i], Colour = c[i], Points = p, Fit = p.Select(q => q.x).Distinct().Count() > 1 });
            }
            return g;
        }

        double Gradient { get { var p = Points("Earth"); return p.Select(q => q.x).Distinct().Count() > 1 ? Quest.Lab.Graph.BestFit(p).gradient : mass; } }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Constant velocity in a lift", Marks = 2, Ask = "A lift moves UP at constant velocity. How does the reading of the scale compare with the weight of the person on it?",
                Options = new[] { "It is equal to the weight, because the net force on the person is zero", "It is larger, because the lift moves up", "It is larger, because the lift must push the person up all the time", "It is smaller, because the lift carries part of the weight" },
                Why = "At constant velocity the acceleration is zero, so F<sub>net</sub> = 0 and N = w. The direction of the motion makes no difference.",
                Slips = { new Slip { Option = 1, Code = "force-with-velocity", Help = "Compare your readings at rest and at constant velocity. Which quantity needs a net force: velocity or acceleration?" }, new Slip { Option = 2, Code = "force-with-velocity", Help = "The floor does push up. But is this push larger than the weight when nothing speeds up?" }, new Slip { Option = 3, Code = "weight-shared", Help = "Look at the free-body diagram for constant velocity. Is N smaller than w?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Mass from the graph", Marks = 3, Unit = "kg", Within = 0.03, Ask = "Use the gradient of your graph for the Earth to find the mass of the learner in the lift.",
                Answer = () => Gradient,
                Slips = { new Slip { Code = "weight-for-mass", Value = () => mass * 9.8, Help = "That is the weight, the reading at a = 0. The gradient is the change in N divided by the change in a." }, new Slip { Code = "upside-down", Value = () => 1 / Gradient, Help = "Gradient = Δy ÷ Δx. Which quantity is on the y-axis?" } },
                Working = () => new[] { "F<sub>net</sub> = ma", "N − mg = ma", "N = ma + mg", "N is on the y-axis and a on the x-axis, so the gradient is m.", $"Gradient = ΔN ÷ Δa = {Num(Gradient, 1)}", $"m = {Num(Gradient, 1)} kg" }
            });
            Questions.Add(new Question
            {
                Concept = "Reading when the lift slows down", Marks = 4, Unit = "N", Within = 0.01,
                Ask = $"A person of mass {Num(qMass)} kg stands on a scale in another lift. The lift moves DOWN and slows down at {Num(qSlow)} m·s⁻². Calculate the reading of the scale, in newtons.",
                Answer = () => qMass * (9.8 + qSlow),
                Slips =
                {
                    new Slip { Code = "wrong-direction-of-a", Value = () => qMass * (9.8 - qSlow), Help = "The lift moves down, but it slows down. In which direction is its acceleration?" },
                    new Slip { Code = "net-force-only", Value = () => qMass * qSlow, Help = "This is the net force. The scale shows the normal force." }, new Slip { Code = "acceleration-ignored", Value = () => qMass * 9.8, Help = "This is the weight. The lift accelerates, so the two forces are not equal." }
                },
                Working = () => new[] { "The lift slows down while it moves down, so its acceleration is up. Take up as positive.", "F<sub>net</sub> = ma", "N − mg = ma", $"N − ({Num(qMass)})(9,8) = ({Num(qMass)})({Num(qSlow)})", $"N = {Num(qMass * (9.8 + qSlow), 1)} N" }
            });
            Questions.Add(new Question
            {
                Concept = "Less than the weight", Marks = 2, Ask = "On the Earth, in which cases does the scale show LESS than the weight? Choose every one.",
                Options = new[] { "The lift moves down and speeds up", "The lift moves up and slows down", "The lift moves down and slows down", "The lift moves down at constant velocity" }, Rights = new[] { 0, 1 },
                Why = "In both cases the acceleration is down. Then the net force is down, so N is smaller than w.",
                Slips = { new Slip { Option = 2, Code = "force-with-velocity", Help = "Don't look at the direction of the motion. In which direction is the acceleration when a lift that moves down slows down?" }, new Slip { Option = 3, Code = "force-with-velocity", Help = "At constant velocity the acceleration is zero. What is the net force then?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Mass and weight on another planet", Marks = 3, Unit = "N", Within = 0.01, Ask = $"A space vehicle has a weight of {Num(qWeight)} N on the Earth. Calculate its weight on Mars, where g = 3,7 m·s⁻².",
                Answer = () => qWeight / 9.8 * 3.7,
                Slips = { new Slip { Code = "mass-for-weight", Value = () => qWeight / 9.8, Help = "This is the mass, and it is the same everywhere. Go on: calculate the weight on Mars." }, new Slip { Code = "weight-is-mass", Value = () => qWeight * 3.7, Help = "The value in the question is a weight, not a mass. Find the mass first." }, new Slip { Code = "weight-same", Value = () => qWeight, Help = "The mass stays the same, but the weight depends on g." } },
                Working = () => new[] { "On the Earth: w = mg", $"{Num(qWeight)} = m(9,8)", $"m = {Num(qWeight / 9.8)} kg, and this is the same on Mars", $"On Mars: w = ({Num(qWeight / 9.8)})(3,7) = {Num(qWeight / 9.8 * 3.7, 1)} N" }
            });
            Questions.Add(new Question
            {
                Concept = "Weightlessness", Marks = 2, Ask = "Astronauts float in a space station that orbits the Earth. What is the reason?",
                Options = new[] { "They and the station are in free fall together. Their weight is the only force on them, so there is no normal force", "There is no gravity at that height, so they have no weight", "The Earth's pull is balanced by an equal force away from the Earth", "They have no mass in space" },
                Why = "At 400 km the gravitational force is still about 89% of its value on the ground. “Weightless” means that there is no contact force: the only force is the weight, so N = 0.",
                Slips = { new Slip { Option = 1, Code = "no-gravity-in-orbit", Help = "Choose “In orbit” in the experiment and look at the arrow for w." }, new Slip { Option = 2, Code = "balanced-in-orbit", Help = "Count the forces on the free-body diagram in orbit." }, new Slip { Option = 3, Code = "mass-is-weight", Help = "Mass is the amount of matter. Does it change when you travel?" } }
            });
        }
    }
}
