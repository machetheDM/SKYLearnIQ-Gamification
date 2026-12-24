using System;
using static Quest.Text;
using static Quest.Lab.EnergyDraw;

namespace Quest.Lab
{
    /// <summary>
    /// A parcel slides down a smooth chute and stops on a rough floor. 1 unit is 1 m. The chute's surface is
    /// y = top(1 − x/3)², measured from the chute's own origin. Point A is a little below the crest.
    /// </summary>
    public class EnergyChuteProblem : ExamProblem
    {
        const double G = 9.8, Left = -4.6, Span = 3, Crest = 0.32, Force = 0.007;   // m·s⁻², m, m, m, units of arrow for each newton
        double mass, height, friction;                      // kg, m, N
        double top;                                         // height of the crest
        double start;                                       // height that the parcel is released from now
        double Speed => Math.Sqrt(2 * G * height);
        double Distance => mass * G * height / friction;
        double LowHeight => height * 0.6;
        double AtB;                                         // s, when it reaches the floor
        const double B = Left + Span;

        Prop parcel; EnergyRide ride; EnergyChart chart;
        EnergyArrow velocity; EnergyForces forces;
        Shape gate; Sign pointC, pointA; Shape ghost; Sign ghostName;
        LabChoice look; Question speed, distance, lower;

        public override string Id => "exam-energy-chute";
        public override string Title => "Down a smooth chute, then along a rough floor";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override string Aim => "A parcel slides down a curved chute without friction, and stops on a rough floor. Find its speed and where it stops.";
        public override string[] Problem => new[]
        {
            $"At a parcel depot, a parcel of mass {Num(mass)} kg is released from rest at point A on a curved chute. Point A is {Num(height)} m above the floor.",
            $"The chute from A to B is frictionless. From B the parcel moves along a rough horizontal floor, where a constant frictional force of {Num(friction)} N acts on it. It comes to rest at point C.",
            "Ignore the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2024 P1, question 5", "NSC November 2021 P1, question 5", "NSC November 2014 P1, question 5.1" };
        public override string Model => "The parcel moves as a point at the middle of its base, and it does not tip over. The frictional force on the floor is constant.";
        public override string[] DataSheet => new[] { "E<sub>p</sub> = mgh", "E<sub>k</sub> = ½mv²", "W = FΔx cos θ", "W<sub>net</sub> = ΔE<sub>k</sub>", "W<sub>nc</sub> = ΔE<sub>k</sub> + ΔE<sub>p</sub>", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            mass = new[] { 12, 15, 18, 20 }[Random.Next(4)]; height = new[] { 1.8, 2.0, 2.2, 2.4 }[Random.Next(4)];
            friction = Math.Round(mass * G * height / (4.2 + 1.3 * Random.NextDouble()));
            top = height / Math.Pow(1 - Crest / Span, 2); start = height;
            Scene.Room = "EnergyDepot"; Scene.Look(-1.05, 2.6, 0, 17.2, 6, 9);
            var chute = Scene.Add("EnergyChute", Left); chute["Chute"].Scale = new V3(1, top, 1);
            var mat = Scene.Add("EnergyMat", B); mat["Mat"].Scale = new V3(7, 1, 1);
            parcel = Scene.Add("EnergyParcel"); parcel.Tap = "play";
            var label = Scene.Display(parcel, "Label", 0.19); label.Text = Num(mass) + " kg";
            gate = EnergyChart.Box(Scene.Shape("DC2626")); gate.Scale = new V3(0.05, 0.3, 0.7);
            velocity = new EnergyArrow(Scene, "v", "047857", 0.045, 0.34);
            forces = new EnergyForces(Scene, Force, 0.05, 0.36, ("w", "6D28D9"), ("N", "1D4ED8"), ("f", "B91C1C"));
            Scene.Measure(new V3(Left - 1.5, 0, -0.55), new V3(Left - 1.5, height, -0.55), Num(height) + " m", new V3(0.1, 0, -0.1));
            Scene.Shape("334155", 0.7, true).Tube(new[] { new V3(Left - 1.6, height, -0.55), new V3(Left + Crest, height, -0.55) }, 0.012, 5);
            pointA = Scene.Point("A", 0, 0, -0.55); Scene.Point("B", B, -0.32, -0.75); pointC = Scene.Point("C", 0, -0.32, -0.75);
            Scene.Label("rough", B + 1.6, -0.32, -0.75, 0.28, "475569"); Scene.Label("frictionless", Left + 0.4, 0.5, -0.6, 0.28, "475569");
            ghost = EnergyChart.Box(Scene.Shape("B45309", 0.35)); ghost.Scale = new V3(0.6, 0.44, 0.5); ghostName = Scene.Label("first run", 0, 0, 0, 0.26, "B45309");
            chart = new EnergyChart(Scene, "Energy of the parcel", 0.35, 2.75, 0.6, 3.9, 1.7, mass * G * height, 0, 0.29, ("kinetic", "047857"), ("potential", "1D4ED8"), ("total", "334155"));
            Ask();
            Timeline(1, 0.6); SetRide(height);
            look = Choice("look", "Show", new[] { "Energy", "Forces" });
            ReadAfter(speed, "Speed", () => Num(ride.At(Now).v) + " m·s⁻¹");
            ReadAfter(distance, "Distance from B", () => Num(Math.Max(0, ride.At(Now).at.X - B)) + " m");
            Message = "Press Play. Watch the parcel and its energy at the same time.";
        }

        double Rise(double x) => x >= B ? 0 : top * Math.Pow(1 - (x - Left) / Span, 2);

        void SetRide(double from)
        {
            start = from; double x0 = Left + Span * (1 - Math.Sqrt(from / top));
            ride = new EnergyRide(new V3(x0, from, 0));
            for (int i = 1; i <= 60; i++) { double x = x0 + (B - x0) * i / 60; ride.To(new V3(x, Rise(x), 0), 2 * G * (from - Rise(x))); }
            AtB = ride.End; ride.To(new V3(B + mass * G * from / friction, 0, 0), 0);
            pointA.At = new V3(x0 - 0.05, from + 0.85, -0.55);
            SetEnd(ride.End);
        }

        Action Again(double from, Action then) => () => { if (start != from) SetRide(from); then(); };

        protected override void Pose(double dt)
        {
            var (at, s, v) = ride.At(Now); double tangent = at.X >= B ? 0 : -2 * top / Span * (1 - (at.X - Left) / Span), tilt = Math.Atan(tangent) * 180 / Math.PI;
            var turn = new V3(0, 0, tilt); V3 along = new V3(1, 0, 0).Turned(turn), up = V3.Up.Turned(turn);
            parcel.At = at + up * 0.012; parcel.Turn = turn;
            gate.At = at + along * 0.35; gate.Turn = turn;
            bool floor = at.X >= B - 1e-9, moving = v > 0.02, free = look.Index == 1; var middle = parcel.Anchor("Middle");
            double bend = floor ? 0 : 2 * top / (Span * Span) / Math.Pow(1 + tangent * tangent, 1.5), press = mass * (G * Math.Cos(Math.Atan(tangent)) + v * v * bend);
            gate.Visible = Now <= 0 && !free;
            velocity.Show(middle + up * 0.45, along * (v * 0.26), moving);
            forces.Show(middle + new V3(0, 2.4, 0), free, new V3(0, -mass * G, 0), up * press, along * (floor && moving ? -friction : 0));
            double ek = mass * v * v / 2, ep = mass * G * at.Y;
            chart.Show(!free, speed.Closed, ek, ep, ek + ep);
            pointC.Visible = Now >= End - 1e-9; pointC.At = new V3(ride.At(End).at.X, -0.32, -0.75);
            ghost.Visible = ghostName.Visible = start < height; ghost.At = new V3(B + Distance, 0.01, 0); ghostName.At = new V3(B + Distance, 0.75, 0);
        }

        void Ask()
        {
            Questions.Add(EnergyAsk.Conservation("1.1"));
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Is mechanical energy conserved?", Marks = 2, Ask = "Is the mechanical energy of the parcel conserved during the whole motion, from A to C? Choose the answer with the right reason.",
                Options = new[]
                {
                    "No: friction is a non-conservative force, and it does work on the parcel from B to C", "Yes: energy can't be created or destroyed",
                    "No: potential energy changes into kinetic energy from A to B", "Yes: the parcel starts at rest and ends at rest"
                },
                Why = "From A to B only the gravitational force does work, so mechanical energy is conserved. From B to C friction does negative work, and the mechanical energy decreases to zero.",
                Slips =
                {
                    new Slip { Option = 1, Code = "total-energy", Help = "That is about all kinds of energy together, with heat. Mechanical energy is only kinetic and potential energy." },
                    new Slip { Option = 2, Code = "change-is-loss", Help = "When one kind changes into the other, what happens to their sum?" }, new Slip { Option = 3, Code = "rest-to-rest", Help = "Compare the potential energy at A with that at C." }
                },
                Show = Again(height, Run(() => 0, () => End, "Watch all three bars from A to C. Which forces do work on the parcel in each part?", () => look.Set(0)))
            });
            Questions.Add(speed = new Question
            {
                Number = "1.3", Concept = "Speed at the bottom of the chute", Marks = 3, Unit = "m·s⁻¹", Ask = "Use ENERGY PRINCIPLES only. Calculate the speed of the parcel at point B.",
                Answer = () => Speed,
                Slips =
                {
                    new Slip { Code = "no-square-root", Value = () => Speed * Speed, Help = "That is v². Take the square root." }, new Slip { Code = "forgot-half", Value = () => Math.Sqrt(G * height), Help = "Check the formula for kinetic energy. It has a ½." },
                    new Slip { Code = "energy-for-speed", Value = () => mass * G * height, Help = "That is the energy in joule. Now find the speed." }
                },
                Working = () => new[]
                {
                    "(E<sub>p</sub> + E<sub>k</sub>)<sub>A</sub> = (E<sub>p</sub> + E<sub>k</sub>)<sub>B</sub>", "(mgh + ½mv²)<sub>A</sub> = (mgh + ½mv²)<sub>B</sub>",
                    $"({Num(mass)})(9,8)({Num(height)}) + 0 = 0 + ½({Num(mass)})v²", $"v = {Num(Speed)} m·s⁻¹"
                },
                Show = Again(height, Run(() => 0, () => AtB, "The parcel is at B. Compare the bars now with the bars at A.", () => look.Set(0))),
                Prove = Again(height, Freeze(() => AtB, "Read the speed at B on the scene. All the potential energy at A is now kinetic energy.", () => look.Set(0)))
            });
            Questions.Add(EnergyAsk.Theorem("1.4"));
            Questions.Add(distance = new Question
            {
                Number = "1.5", Concept = "Distance on the rough floor", Marks = 4, Unit = "m", Ask = "Use ENERGY PRINCIPLES only. Calculate the distance that the parcel moves from point B to point C.",
                Answer = () => Distance, Within = 0.015,
                Slips =
                {
                    new Slip { Code = "forgot-half", Value = () => 2 * Distance, Help = "Check the formula for kinetic energy. It has a ½." },
                    new Slip { Code = "speed-not-squared", Value = () => mass * Speed / 2 / friction, Help = "The speed must be squared in ½mv²." },
                    new Slip { Code = "sign-of-work", Value = () => -Distance, Help = "The angle between friction and the displacement is 180°, so the work is negative. ΔE<sub>k</sub> is negative too." }
                },
                Working = () => new[]
                {
                    "W<sub>net</sub> = ΔE<sub>k</sub>", "fΔx cos θ = ½mv<sub>f</sub>² − ½mv<sub>i</sub>²", $"({Num(friction)})Δx cos 180° = 0 − ½({Num(mass)})({Num(Speed)})²", $"Δx = {Num(Distance)} m"
                },
                Show = Again(height, Run(() => AtB, () => End, "Only one of these forces does work on the floor. Which one? Is its work positive or negative?", () => look.Set(1))),
                Prove = Again(height, Freeze(() => End, "The parcel is at rest at C. Read its distance from B on the scene."))
            });
            Questions.Add(lower = new Question
            {
                Number = "1.6", Concept = "Released from a lower point", Marks = 3, Ask = "The same parcel is now released from rest from a LOWER point on the chute. How does the distance that it moves on the rough floor compare with your answer in 1.5? Choose the answer with the right reason.",
                Options = new[]
                {
                    "Smaller: it starts with less mechanical energy, so it has less kinetic energy at B for friction to remove", "Equal: the frictional force on the floor is the same",
                    "Greater: the chute is less steep where it starts, so it loses less energy", "Equal: the mass of the parcel is the same"
                },
                Why = "Less potential energy at the start means less kinetic energy at B. The frictional force is the same, so it stops the parcel in a shorter distance.",
                Slips =
                {
                    new Slip { Option = 1, Code = "force-only", Help = "The force is the same. Is the change in kinetic energy also the same?" }, new Slip { Option = 2, Code = "loss-on-smooth", Help = "The chute is frictionless. Does the parcel lose mechanical energy there?" },
                    new Slip { Option = 3, Code = "mass-only", Help = "The energy at A depends on the mass and on the height." }
                },
                Show = Again(height, Freeze(() => 0, "This is the first run, before the parcel moves. Which bar would be different at the start if A was lower?", () => look.Set(0))),
                Prove = Again(LowHeight, Run(() => 0, () => End, "The parcel starts lower. The orange block shows where it stopped in the first run.", () => look.Set(0)))
            });
        }
    }
}
