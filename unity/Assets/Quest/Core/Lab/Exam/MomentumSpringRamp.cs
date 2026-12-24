using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A spring pushes two trolleys apart, and one rolls up a ramp. 1 unit is 10 cm. Right is positive.</summary>
    public class MomentumSpringRamp : ExamProblem
    {
        const double G = 9.8, Level = 0.35, Bend = 2.5, Slope = 40 * Math.PI / 180, Wheel = 0.55, Half = 0.85, Squeezed = 0.42, StartB = -0.95, Stop = -4.75;
        double ma, mb, mc, high, push;                          // kg, kg, kg, m, N
        double VB => Math.Sqrt(2 * G * high);
        double P => mb * VB;                                    // the momentum that the spring gives to each trolley
        double VA => P / ma;
        double Contact => P / push;                             // s
        double Mass => heavy ? mc : mb;
        double Away => P / Mass;                                // speed of the trolley on the right
        bool heavy;                                             // trolley C in the place of B
        readonly List<double> path = new List<double>();        // distance along the track after the spring lets go, every 0,1 ms
        const double Tick1 = 0.0001;

        Prop a, b, spring, loadA, loadB;
        Sign nameA, nameB, rise;
        MomentumArrow forceA, forceB, speedA, speedB, gainA, gainB;
        Shape ruler; LabChoice cart;
        Question bottom, change, other, slow, time, swap;

        public override string Id => "exam-spring-ramp";
        public override string Title => "Two trolleys, a spring and a ramp";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override string Aim => "A spring pushes two trolleys apart and one rolls up a ramp. Work back from its height to the speeds and the time.";
        public override string[] Problem => new[]
        {
            $"Trolley A of mass {Num(ma)} kg and trolley B of mass {Num(mb)} kg are held at rest on a level track. A compressed spring is between them, but is not fixed to them.",
            "The trolleys are released. The spring pushes them apart until it reaches its natural length, and then falls onto the track.",
            $"Trolley A moves to the left. Trolley B moves to the right and then up a ramp, to a maximum vertical height of {Num(high)} m.",
            "Ignore friction and the rotation of the wheels. Take right as positive."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 4", "NSC May/June 2024 P1, question 4", "NSC February/March 2016 P1, question 4" };
        public override string Model => "The spring has no mass and pushes with a constant force, equal to its average force. Real springs push hardest at the start. A foam buffer stops trolley A at the end of the track.";
        public override string[] DataSheet => new[] { "p = mv", "F<sub>net</sub>Δt = Δp", "Δp = mv<sub>f</sub> − mv<sub>i</sub>", "E<sub>k</sub> = ½mv²", "E<sub>p</sub> = mgh", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            mb = 1.5 + 0.5 * Random.Next(0, 3); ma = mb + 0.5 + 0.5 * Random.Next(1, 3); mc = mb + 1.5; high = 0.16 + 0.02 * Random.Next(0, 5);
            push = 5 * Math.Round(P / 0.05 / 5);
            Scene.Look(-0.1, 1.55, 0, 20, 6, 11);
            Scene.Add("MomentumRampTrack");
            a = Scene.Add("Trolley", 0, 0, 0, 0, "a"); b = Scene.Add("Trolley", 0, 0, 0, 0, "b"); a.Tap = b.Tap = "play";
            foreach (var t in new[] { a, b }) foreach (var p in new[] { "Card", "Mass1", "Mass2", "Magnet", "Velcro", "Spring" }) t[p].Visible = false;
            b["Body"].Colour = "DC2626";
            spring = Scene.Add("MomentumSpring"); loadA = Scene.Add("MomentumLoad"); loadB = Scene.Add("MomentumLoad");
            nameA = Scene.Label("", 0, 0, 0, 0.48, "1D4ED8"); nameB = Scene.Label("", 0, 0, 0, 0.48, "B91C1C");
            forceA = new MomentumArrow(Scene, "Force on A", "EA580C", "C2410C", 0.07, 0.34); forceB = new MomentumArrow(Scene, "Force on B", "EA580C", "C2410C", 0.07, 0.34);
            speedA = new MomentumArrow(Scene, "v", "059669", "047857", 0.055, 0.36); speedB = new MomentumArrow(Scene, "v", "059669", "047857", 0.055, 0.36);
            gainA = new MomentumArrow(Scene, "Δp", "7C3AED", "6D28D9", 0.07, 0.38); gainB = new MomentumArrow(Scene, "Δp", "7C3AED", "6D28D9", 0.07, 0.38);
            ruler = Scene.Shape("0F172A"); rise = Scene.Label("", 0, 0, 0, 0.48);
            Ask();
            Timeline(1, 0.1, places: 3, known: () => time.Closed);
            cart = Choice("cart", "Trolley on the right", new[] { "Trolley B", "Trolley C" }, () => Use(cart.Index == 1)); cart.Visible = () => swap.Closed;
            ReadAfter(bottom, "Speed on the right", () => Num(SpeedB(Now)) + " m·s⁻¹"); ReadAfter(slow, "Speed of A", () => Num(SpeedA(Now)) + " m·s⁻¹");
            Use(false);
            Message = "Press Play. The picture is slowed down: the real event takes less than a second.";
        }

        /// <summary>Puts trolley B or the heavier trolley C on the track, and works out how it climbs.</summary>
        void Use(bool c)
        {
            heavy = c; cart.Index = c ? 1 : 0; path.Clear();
            double v = Away, s = 0, start = LeaveB - 1;
            // Energy fixes the speed at each height. The last step is where the speed becomes zero.
            for (int i = 0; i < 40000 && v > 0; i++)
            {
                path.Add(s); double here = Middle(start + s).y, there = Middle(start + s + 0.001).y;
                v -= G * (there - here) / 0.001 * Tick1; s += v * Tick1 * 10;
            }
            SetEnd(Contact + path.Count * Tick1);
        }

        double DriftA => 5 * VA * Contact;                      // units that A moves while the spring pushes: ½vt
        double DriftB => 5 * Away * Contact;
        double LeaveB => StartB + DriftB;
        double StartA => StartB - 2 * Half - Squeezed;
        double Natural => Squeezed + DriftA + DriftB;

        /// <summary>A point of the track, a distance along it from where the bend starts.</summary>
        static (double x, double y) Track(double s)
        {
            double turn = Bend * Slope;
            if (s <= 0) return (1 + s, Level);
            if (s <= turn) return (1 + Bend * Math.Sin(s / Bend), Level + Bend * (1 - Math.Cos(s / Bend)));
            return (1 + Bend * Math.Sin(Slope) + (s - turn) * Math.Cos(Slope), Level + Bend * (1 - Math.Cos(Slope)) + (s - turn) * Math.Sin(Slope));
        }
        /// <summary>The middle of a trolley and its tilt in degrees, from its two pairs of wheels.</summary>
        static (double x, double y, double tilt) Middle(double s)
        {
            var (x0, y0) = Track(s - Wheel); var (x1, y1) = Track(s + Wheel);
            return ((x0 + x1) / 2, (y0 + y1) / 2, Math.Atan2(y1 - y0, x1 - x0) * 180 / Math.PI);
        }

        double PlaceA(double t) => Math.Max(Stop, t < Contact ? StartA - 5 * VA * t * t / Contact : StartA - DriftA - 10 * VA * (t - Contact));
        double SpeedA(double t) => t < Contact ? VA * t / Contact : PlaceA(t) > Stop + 1e-9 ? VA : 0;
        double PlaceB(double t) => t < Contact ? StartB - 1 + 5 * Away * t * t / Contact : LeaveB - 1 + path[Math.Min(path.Count - 1, (int)((t - Contact) / Tick1))];
        double SpeedB(double t)
        {
            if (t < Contact) return Away * t / Contact;
            double h = (Middle(PlaceB(t)).y - Level) / 10; double v = Math.Sqrt(Math.Max(0, Away * Away - 2 * G * h)); return v < 0.05 ? 0 : v;
        }

        protected override void Pose(double dt)
        {
            double xa = PlaceA(Now), s = PlaceB(Now); var m = Middle(s);
            a.At = new V3(xa, Level, 0); b.At = new V3(m.x, m.y, 0); b.Turn = new V3(0, 0, m.tilt);
            const double r = 0.13 * Math.PI / 180;
            foreach (var w in new[] { "WheelsFront", "WheelsBack" }) { a[w].Turn = new V3(0, 0, -(xa - StartA) / r % 360); b[w].Turn = new V3(0, 0, -(s - StartB) / r % 360); }
            loadA.At = a.Place(new V3(0, 0.39, 0)); loadB.At = b.Place(new V3(0, 0.39, 0)); loadB.Turn = b.Turn;
            loadA["Block"].Scale = new V3(1, 0.5 * ma, 1); loadB["Block"].Scale = new V3(1, 0.5 * Mass, 1);

            double gap = m.x - xa - 2 * Half, left = StartA - DriftA + Half, fall = Math.Max(0, Now - Contact);
            bool pushing = Now < Contact;
            double long1 = pushing ? gap : Natural;
            spring["Coil"].Scale = new V3(long1, 1, 1);
            spring.At = new V3((pushing ? xa + Half : left) + long1 / 2, Math.Max(Level + 0.2, Level + 0.4 - 49 * fall * fall), 0);

            nameA.Text = $"A: {Num(ma)} kg"; nameB.Text = $"{(heavy ? "C" : "B")}: {Num(Mass)} kg";
            nameA.At = new V3(xa - 0.3, Level + 1.45, 0); nameB.At = new V3(m.x + 0.3, m.y + 1.45, 0) + new V3(-0.7, 0.2, 0) * (m.tilt / 40);
            bool force = pushing; const double size = 1.7;
            forceA.Show(new V3(xa - Half + 0.3, Level + 2.15, 0), new V3(-size, 0, 0), force); forceB.Show(new V3(m.x + Half - 0.3, Level + 2.15, 0), new V3(size, 0, 0), force);
            forceB.Name.Text = heavy ? "Force on C" : "Force on B";
            double va = SpeedA(Now), vb = SpeedB(Now);
            speedA.Show(new V3(xa - 0.2, Level + 2.15, 0), new V3(-va * 0.75, 0, 0), !force);
            var along = new V3(Math.Cos(m.tilt * Math.PI / 180), Math.Sin(m.tilt * Math.PI / 180), 0);
            speedB.Show(b.Place(new V3(0.2, 2.2, 0)), along * (vb * 0.75), !force);
            bool gain = other.Closed && change.Closed && !force && Now < Contact + 0.12;
            gainA.Show(new V3(xa + 0.3, Level + 3.05, 0), new V3(-P * 0.4, 0, 0), gain); gainB.Show(new V3(m.x - 0.3, Level + 3.05, 0), new V3(P * 0.4, 0, 0), gain);

            bool top = Now > End - 0.05; double h = m.y; double at = m.x + 1.35;
            ruler.Visible = rise.Visible = top;
            if (top)
            {
                double low = Level;
                var pts = new[] { new V3(at - 0.2, low, -0.95), new V3(at + 0.2, low, -0.95), new V3(at, low, -0.95), new V3(at, h, -0.95), new V3(at - 0.2, h, -0.95), new V3(at + 0.2, h, -0.95) };
                if (Math.Abs(drawn - h) > 0.01) { ruler.Tube(pts, 0.03, 6); drawn = h; }
                rise.Text = heavy ? Num((h - Level) / 10) + " m" : Num(high) + " m"; rise.At = new V3(at + 0.05, (low + h) / 2, -0.95);
            }
        }
        double drawn = -1;

        Action With(bool c, Action then) => () => { Use(c); then(); };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Conservation of mechanical energy", Marks = 2, Ask = "State the principle of conservation of mechanical energy.",
                Options = new[] { "The total mechanical energy in an isolated system remains constant", "The mechanical energy of an object before a collision is equal to its mechanical energy after the collision", "The net work done on an object is equal to the change in its kinetic energy", "The potential energy of an object always remains constant" },
                Why = "Mechanical energy is the sum of gravitational potential energy and kinetic energy. In an isolated system the total stays the same.",
                Slips =
                {
                    new Slip { Option = 1, Code = "energy-in-collisions", Help = "In many collisions mechanical energy is lost. For which kind of system does the total stay constant?" },
                    new Slip { Option = 2, Code = "work-energy-theorem", Help = "That is the work–energy theorem." },
                    new Slip { Option = 3, Code = "potential-only", Help = "Look at trolley B on the ramp. Does its potential energy stay the same?" }
                },
                Show = With(false, Run(() => Contact, () => End, "The spring no longer pushes. Watch the speed of B and its height."))
            });
            Questions.Add(bottom = new Question
            {
                Number = "1.2", Concept = "Speed at the bottom of the ramp", Marks = 4, Unit = "m·s⁻¹", Ask = "Calculate the speed of trolley B at the bottom of the ramp.",
                Answer = () => VB,
                Slips =
                {
                    new Slip { Code = "no-square-root", Value = () => 2 * G * high, Help = "That is v². Take the square root." },
                    new Slip { Code = "half-left-out", Value = () => Math.Sqrt(G * high), Help = "Kinetic energy is ½mv². You left out the ½." }
                },
                Working = () => new[] { "E<sub>mech</sub> at the bottom = E<sub>mech</sub> at the top", "(E<sub>p</sub> + E<sub>k</sub>)<sub>bottom</sub> = (E<sub>p</sub> + E<sub>k</sub>)<sub>top</sub>", $"0 + ½({Num(mb)})v² = ({Num(mb)})(9,8)({Num(high)}) + 0", $"v = {Num(VB)} m·s⁻¹" },
                Show = With(false, Run(() => Contact, () => End, "B has only kinetic energy at the bottom. What kind of energy does it have at the top, where it stops for a moment?")),
                Prove = With(false, Freeze(() => Contact + 0.005, "B is still on the level track, at the bottom of the ramp. Read its speed."))
            });
            Questions.Add(change = new Question
            {
                Number = "1.3", Concept = "Change in momentum of B", Marks = 3, Unit = MomentumRules.Unit, Ask = "Calculate the change in momentum of trolley B while the spring pushes it.",
                Answer = () => P,
                Slips =
                {
                    new Slip { Code = "wrong-mass", Value = () => ma * VB, Help = "Use the mass of trolley B with the velocity of trolley B." },
                    new Slip { Code = "energy-for-momentum", Value = () => mb * G * high, Help = "That is an energy in joules. Momentum is mass × velocity." },
                    new Slip { Code = "sign-of-change", Value = () => -P, Help = "Δp is final minus initial. Right is positive, and B moves to the right." }
                },
                Working = () => new[] { "Right is positive.", "Δp = mv<sub>f</sub> − mv<sub>i</sub>", $"= ({Num(mb)})({Num(VB)}) − ({Num(mb)})(0)", $"= {Num(P)} kg·m·s⁻¹, to the right" },
                Show = With(false, Run(() => 0, () => Contact, "B starts from rest. This is the moment that the spring reaches its natural length and stops pushing."))
            });
            Questions.Add(other = new Question
            {
                Number = "1.4", Concept = "Change in momentum of A", Marks = 1, Ask = "How does the change in momentum of trolley A compare with that of trolley B, for the same time?",
                Options = new[] { "It is the same size, but to the left", "It is the same size, and to the right", "It is larger, because A has the larger mass", "It is smaller, because A moves more slowly" },
                Why = "The spring pushes both trolleys with equal forces in opposite directions for the same time. The total momentum was zero and stays zero, so Δp of A = −Δp of B.",
                Slips =
                {
                    new Slip { Option = 1, Code = "no-direction", Help = "Momentum is a vector. In which direction does A move?" },
                    new Slip { Option = 2, Code = "mass-only", Help = "Compare the forces on A and B, and the time that they act." },
                    new Slip { Option = 3, Code = "speed-only", Help = "Momentum depends on mass and velocity. A is slower, but it has more mass." }
                },
                Show = With(false, Freeze(() => Contact / 2, "The spring pushes both trolleys now. Compare the two forces: their sizes, their directions and how long they act.")),
                Prove = With(false, Freeze(() => Contact + 0.02, "The two purple arrows have the same length and opposite directions. Their sum is zero."))
            });
            Questions.Add(slow = new Question
            {
                Number = "1.5", Concept = "Speed of A", Marks = 2, Unit = "m·s⁻¹", Ask = "Calculate the speed of trolley A when the spring stops pushing.",
                Answer = () => VA,
                Slips =
                {
                    new Slip { Code = "same-speed", Value = () => VB, Help = "The trolleys have equal sizes of momentum, not equal speeds. Their masses are different." },
                    new Slip { Code = "masses-swapped", Value = () => ma * VB / mb, Help = "Then the heavier trolley would be the faster one. Check which mass belongs to which velocity." },
                    new Slip { Code = "sign-for-speed", Value = () => -VA, Help = "The velocity is negative, but speed has no direction." }
                },
                Working = () => new[] { "Right is positive. Σp<sub>i</sub> = Σp<sub>f</sub>", $"0 = ({Num(ma)})v<sub>A</sub> + ({Num(mb)})({Num(VB)})", $"v<sub>A</sub> = −{Num(VA)} m·s⁻¹", $"The speed is {Num(VA)} m·s⁻¹." },
                Show = With(false, Run(() => Contact, () => Contact + 0.09, "Compare the speeds of the two trolleys. Which one has the larger mass?")),
                Prove = With(false, Freeze(() => Contact + 0.01, "Read the speed of A on the scene."))
            });
            Questions.Add(time = new Question
            {
                Number = "1.6", Concept = "Time that the spring pushes", Marks = 3, Unit = "s", Within = 0.03, Ask = $"The spring pushes on each trolley with an average force of {Num(push)} N. Calculate the time that the spring takes to reach its natural length.",
                Answer = () => Contact,
                Slips =
                {
                    new Slip { Code = "force-times-momentum", Value = () => P * push, Help = "Make Δt the subject: Δt = Δp ÷ F." },
                    new Slip { Code = "upside-down", Value = () => push / P, Help = "Your fraction is upside down. Δt = Δp ÷ F." },
                    new Slip { Code = "twice-the-force", Value = () => P / (2 * push), Help = "The net force on one trolley is the force of the spring on that trolley only." }
                },
                Working = () => new[] { "For trolley B, right is positive:", "F<sub>net</sub>Δt = Δp", $"({Num(push)})Δt = {Num(P)}", $"Δt = {Num(Contact, 3)} s" },
                Show = With(false, Run(() => 0, () => Contact, "The orange arrows show the force of the spring. They disappear when the spring reaches its natural length.")),
                Prove = With(false, Freeze(() => Contact, "The force has just stopped. Read the time on the Scene tab."))
            });
            Questions.Add(swap = new Question
            {
                Number = "1.7", Concept = "A heavier trolley", Marks = 3, Ask = $"Trolley B is replaced by trolley C, of mass {Num(mc)} kg. The spring pushes with the same average force for the same time. How does the speed of C compare with the speed of B, when the spring stops pushing?",
                Options = new[]
                {
                    "Smaller: the change in momentum is the same, so a larger mass gets a smaller change in velocity", "Smaller: a larger mass gets a smaller change in momentum",
                    "Equal: the force and the time are the same", "Greater: a larger mass gets more momentum"
                },
                Why = "F<sub>net</sub>Δt = mΔv. The impulse F<sub>net</sub>Δt stays the same, so if m increases, Δv decreases.",
                Slips =
                {
                    new Slip { Option = 1, Code = "momentum-depends-on-mass", Help = "The speed is smaller, but look at the reason. Which quantities decide the change in momentum?" },
                    new Slip { Option = 2, Code = "same-impulse-same-speed", Help = "The same force and time give the same impulse. Is that the same as an equal velocity?" },
                    new Slip { Option = 3, Code = "mass-only", Help = "Use F<sub>net</sub>Δt = mΔv. F<sub>net</sub> and Δt do not change." }
                },
                Show = With(false, Run(() => 0, () => Contact, "This is B again. Force and time decide the impulse. Now imagine a larger mass here.")),
                Prove = With(true, Run(() => 0, () => End, "This is trolley C. Its speed is smaller, so it does not climb as high. You can change trolleys on the Scene tab."))
            });
        }
    }
}
