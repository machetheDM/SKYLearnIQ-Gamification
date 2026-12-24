using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.MechanicsShapes;

namespace Quest.Lab
{
    /// <summary>
    /// Conservation of linear momentum: two trolleys on a low-friction track, and two light gates that time a 10 cm card.
    /// Positions are in units of 10 cm, speeds in m·s⁻¹. Right is positive.
    /// </summary>
    public class MomentumTrolleys : Experiment
    {
        const double Card = 0.10, HalfCard = 0.5, Contact = 1.9, Gate1 = -2.4, Gate2 = 1.1, StartA = -4.2, StartB = 0.2, Deck = 0.35;
        const double LeftEnd = -4.34, RightEnd = 4.24;      // where a trolley touches a buffer
        const double Drag = 0.003;                          // m·s⁻², the little friction that is left
        const double SpringEnergy = 0.12, Bounce = 0.97;
        const string Stick = "Stick together", Apart = "Bounce apart", Spring = "Spring explosion";

        class Run { public string Event = ""; public double Ma, Mb, Before, AfterA, AfterB; }   // signed velocities as the gates give them

        double xa, xb, va, vb, launch, clock;
        bool running, done, met, recorded;
        readonly double[,] cut = new double[2, 2];           // when each trolley's card cut each gate
        readonly List<double> times1 = new List<double>(), times2 = new List<double>();
        double tBefore, tAfterA, tAfterB;                    // s, or 0 if the card did not pass
        readonly Dictionary<Cell[], Run> runs = new Dictionary<Cell[], Run>();

        Prop a, b, gate1, gate2;
        LabChoice kind;
        LabSlider push, massA, massB;
        Sign nameA, nameB, show1, show2;
        VectorArrow arrowA, arrowB;
        Question speed, total, burst;

        public override string Id => "momentum-trolleys";
        public override string Title => "Conservation of linear momentum with trolleys";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Compare the total linear momentum of two trolleys before and after they collide or push apart.";
        public override string[] Method => new[]
        {
            "Choose an event. Add mass pieces to the trolleys.",
            "Push trolley A, or release the spring. Watch which trolley passes which light gate, and in which direction.",
            "Each gate shows how long a 10 cm card blocks its beam. Record the times.",
            "Do all three events, then change a mass or the push and repeat.",
            "Calculate velocities and momentum. Right is positive."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Kind of event, masses, starting velocity"), ("Dependent", "Velocities, and so the total momentum after the event"),
            ("Controlled", "Same level low-friction track, same card width")
        };
        public override string[] Safety => new[] { "Keep fingers away from the spring and from between the trolleys.", "Keep the buffers on the track so that a trolley can't fall on someone's foot." };
        public override string Model => "The event happens in an instant, and the track is exactly level. A little friction stays, and each time has a small random error of up to 0,6%.";
        public override string[] DataSheet => new[] { "v = Δx ÷ Δt", "p = mv", "Σp<sub>before</sub> = Σp<sub>after</sub>", "E<sub>k</sub> = ½mv²", "Width of each card: 10 cm" };

        protected override void Build()
        {
            Scene.Look(0, 1.25, 0, 16.2, 8, 14);
            Scene.Add("TrolleyTrack");
            a = Scene.Add("Trolley", StartA, Deck, 0, 0, "a"); b = Scene.Add("Trolley", StartB, Deck, 0, 180, "b");
            b["Body"].Colour = "DC2626"; a.Tap = "massA"; b.Tap = "massB";
            gate1 = Scene.Add("LightGate", Gate1); gate2 = Scene.Add("LightGate", Gate2);
            var timer = Scene.Add("GateTimer", -0.65, 0, -2.15);
            show1 = Scene.Display(timer, "Display1", 0.3, "7CF5A5"); show2 = Scene.Display(timer, "Display2", 0.3, "7CF5A5");
            Scene.Cable(gate1.Anchor("Plug"), timer.Anchor("Plug1"), "1F2937", 0.12); Scene.Cable(gate2.Anchor("Plug"), timer.Anchor("Plug2"), "1F2937", 0.12);
            foreach (double x in new[] { Gate1, Gate2 }) Scene.Shape("FF3B30", 0.55, true).Tube(new[] { new V3(x, 1.55, -0.56), new V3(x, 1.55, 0.56) }, 0.02);
            Scene.Shape("0F172A", 1, true).Arrow(new V3(2.35, 3.15, 0), new V3(4.35, 3.15, 0), 0.05);
            Scene.Label("Right is positive (+)", 3.35, 3.6, 0, 0.3);
            nameA = Scene.Label("", 0, 0, 0, 0.27, "1D4ED8"); nameB = Scene.Label("", 0, 0, 0, 0.27, "B91C1C");
            arrowA = new VectorArrow(Scene, "2563EB"); arrowB = new VectorArrow(Scene, "DC2626");

            var go = Button("go", "Go", Go, true); go.Text = () => running ? "Running…" : done ? "Set up again" : kind.Picked == Spring ? "Release the spring" : "Push trolley A";
            go.Enabled = () => !running;
            kind = Choice("event", "Event", new[] { Stick, Apart, Spring }, Reset);
            push = Slider("push", "Push on trolley A", 1, 5, 1, 3); push.Changed = Reset;
            push.Format = v => new[] { "Very gentle", "Gentle", "Medium", "Strong", "Very strong" }[(int)v - 1];
            massA = Slider("massA", "Mass of trolley A", 0.5, 1, 0.25, 0.5, "kg", Reset);
            massB = Slider("massB", "Mass of trolley B", 0.5, 1, 0.25, 0.5, "kg", Reset);
            foreach (var c in new LabControl[] { kind, massA, massB }) c.Visible = () => !running && !done;
            push.Visible = () => !running && !done && kind.Picked != Spring;
            Read("Gate 1", () => Times(times1)); Read("Gate 2", () => Times(times2));

            Table.Columns = new[] { new Column("Event"), new Column("Mass A", "kg"), new Column("Mass B", "kg"), new Column("Time A before", "s", 3), new Column("Time A after", "s", 3), new Column("Time B after", "s", 3) };
            Table.Needed = 3; Table.MaxRows = 8;
            Reset();
            Message = "Trolley B waits at rest. Choose an event and the masses, then push trolley A.";
            Ask();
        }

        static string Times(List<double> t) => t.Count == 0 ? "–" : string.Join(", then ", t.Select(x => Num3(x) + " s"));
        static string Num3(double v) => Fix(v, 3);

        void Reset()
        {
            running = done = met = recorded = false; times1.Clear(); times2.Clear(); tBefore = tAfterA = tAfterB = 0; clock = 0;
            for (int i = 0; i < 4; i++) cut[i / 2, i % 2] = -1;
            xb = StartB; xa = kind.Picked == Spring ? StartB - Contact : StartA; va = vb = 0;
            if (kind.Picked == Spring) Message = "The spring is squeezed between the trolleys. Both are at rest.";
            else Message = "Trolley B is at rest. Push trolley A towards it.";
        }

        void Go()
        {
            if (done) { Reset(); return; }
            running = true; launch = 0;
            if (kind.Picked == Spring)
            {
                double energy = SpringEnergy * (1 + Wobble(0.08)), ma = massA.Value, mb = massB.Value;
                va = -Math.Sqrt(2 * energy * mb / (ma * (ma + mb))); vb = -ma * va / mb; met = true;
                Message = "The spring pushes both trolleys, with equal forces in opposite directions.";
            }
            else { launch = (0.3 + 0.1 * push.Value) * (1 + Wobble(0.05)); Message = "Trolley A passes gate 1 before the collision."; }
        }

        void Advance(double dt)
        {
            double a0 = xa, b0 = xb;
            if (!met && xa < StartA + 0.3) va = launch * Math.Sqrt((xa - StartA + 0.004) / 0.304);
            else { va = Slow(va, dt); vb = Slow(vb, dt); }
            xa += va * 10 * dt; xb += vb * 10 * dt;
            Watch(0, 0, Gate1, a0, xa, dt); Watch(0, 1, Gate2, a0, xa, dt); Watch(1, 0, Gate1, b0, xb, dt); Watch(1, 1, Gate2, b0, xb, dt);
            clock += dt;
            if (!met && xa >= xb - Contact)
            {
                met = true; xa = xb - Contact;
                double ma = massA.Value, mb = massB.Value, u = va, e = kind.Picked == Stick ? 0 : Bounce;
                va = u * (ma - e * mb) / (ma + mb); vb = u * ma * (1 + e) / (ma + mb);
                if (Math.Abs(va) < 0.0125) va = 0;      // the last trace of static friction holds it
            }
            if (xb > RightEnd) { xb = RightEnd; vb = 0; if (kind.Picked == Stick) va = 0; }
            if (xa < LeftEnd) { xa = LeftEnd; va = 0; }
            if (met && xa > xb - Contact) { xa = xb - Contact; va = vb; }
        }
        static double Slow(double v, double dt) => Math.Abs(v) <= Drag * dt ? 0 : v - Math.Sign(v) * Drag * dt;

        /// <summary>Times the card through a gate, to better than the length of a step.</summary>
        void Watch(int trolley, int gate, double at, double from, double to, double dt)
        {
            bool was = Math.Abs(from - at) < HalfCard, now = Math.Abs(to - at) < HalfCard;
            if (was == now) return;
            double side = to > from ? 1 : -1, edge = now ? at - side * HalfCard : at + side * HalfCard, when = clock + dt * (edge - from) / (to - from);
            if (now) { cut[trolley, gate] = when; return; }
            if (cut[trolley, gate] < 0) return;
            double t = Math.Round((when - cut[trolley, gate]) * (1 + Wobble(0.006)), 3);
            (gate == 0 ? times1 : times2).Add(t);
            if (trolley == 1) tAfterB = t; else if (met) tAfterA = t; else tBefore = t;
        }

        protected override void Tick(double dt)
        {
            if (running)
            {
                int n = Math.Max(1, (int)Math.Ceiling(dt / 0.001));
                for (int i = 0; i < n; i++) Advance(dt / n);
                bool settled = met && (tAfterA > 0 || va == 0) && (tAfterB > 0 || vb == 0);
                if (settled || clock > 15)
                {
                    running = false; done = true;
                    Message = tAfterA == 0 ? "Trolley A stopped, so it has no time after the collision. Record the times." : va < 0 || xa < Gate1 ? "Trolley A moved to the left and trolley B to the right. Record the times." : "Both trolleys moved to the right. Record the times.";
                }
            }
            else if (done)
            {
                // Let the trolleys roll on to the buffers, without timing them again.
                xa = Math.Max(LeftEnd, xa + va * 10 * dt); xb = Math.Min(RightEnd, xb + vb * 10 * dt);
                if (xb == RightEnd) vb = 0;
                if (xa > xb - Contact) { xa = xb - Contact; va = vb; }
                if (xa == LeftEnd) va = 0;
            }

            a.At = new V3(xa, Deck, 0); b.At = new V3(xb, Deck, 0);
            const double r = 0.13 * Math.PI / 180;
            foreach (var w in new[] { "WheelsFront", "WheelsBack" }) { a[w].Turn = new V3(0, 0, -(xa - StartA) / r % 360); b[w].Turn = new V3(0, 0, (xb - StartB) / r % 360); }
            foreach (var (p, m) in new[] { (a, massA.Value), (b, massB.Value) }) { p["Mass1"].Visible = m > 0.6; p["Mass2"].Visible = m > 0.9; }
            foreach (var p in new[] { a, b }) { p["Velcro"].Visible = kind.Picked == Stick; p["Magnet"].Visible = kind.Picked == Apart; p["Spring"].Visible = p == a && kind.Picked == Spring; }
            double gap = xb - xa - Contact;
            a["Spring"].Scale = new V3(Math.Min(1, 0.4 + gap / 0.5), 1, 1);
            foreach (var (g, x) in new[] { (gate1, Gate1), (gate2, Gate2) })
            { bool lit = Math.Abs(xa - x) < HalfCard || Math.Abs(xb - x) < HalfCard; g["Light"].Glow = lit ? 1 : 0; g["Light"].Colour = lit ? "FF2D20" : "7F1D1D"; }
            show1.Text = times1.Count == 0 ? "0,000" : Num3(times1.Last()); show2.Text = times2.Count == 0 ? "0,000" : Num3(times2.Last());
            nameA.Text = $"A: {Num(massA.Value)} kg"; nameB.Text = $"B: {Num(massB.Value)} kg";
            nameA.At = new V3(xa - (gap < 0.3 ? 0.12 : 0), 2.35, 0); nameB.At = new V3(xb + (gap < 0.3 ? 0.12 : 0), 2.35, 0);
            arrowA.Show(new V3(xa, 2.75, 0), new V3(va * 2.4, 0, 0)); arrowB.Show(new V3(xb, 2.75, 0), new V3(vb * 2.4, 0, 0));
            Reask();
        }

        protected override Cell[] Measure()
        {
            if (running) { Message = "Wait until the trolleys have passed the gates."; return null; }
            if (!done) { Message = "There are no times yet. Start the event first."; return null; }
            if (recorded) { Message = "This run is already in the table. Set up again."; return null; }
            // The questions use one of each event, so the first three rows must be different.
            var have = Table.Rows.Select(x => x[0].Text).ToList();
            if (have.Contains(kind.Picked) && new[] { Stick, Apart, Spring }.Any(k => !have.Contains(k)) && have.Count >= 1) { Message = "You already have this event. Record the other kinds of event first."; return null; }
            recorded = true;
            var run = new Run { Event = kind.Picked, Ma = massA.Value, Mb = massB.Value, Before = V(tBefore), AfterA = Math.Sign(kind.Picked == Spring || massA.Value < massB.Value && kind.Picked == Apart ? -1 : 1) * V(tAfterA), AfterB = V(tAfterB) };
            var row = new Cell[] { kind.Picked, run.Ma, run.Mb, tBefore == 0 ? (Cell)"at rest" : tBefore, tAfterA == 0 ? "at rest" : Num3(tAfterA) + (run.AfterA < 0 ? " left" : " right"), tAfterB == 0 ? "at rest" : Num3(tAfterB) + " right" };
            runs[row] = run;
            int left = 3 - Table.Rows.Count - 1;
            Message = left > 0 ? "Recorded. Set up again and choose another kind of event." : "Recorded. You can answer the questions now, or do more runs.";
            return row;
        }
        static double V(double t) => t == 0 ? 0 : Card / t;

        // ---- the questions use the learner's own rows
        static readonly Run sampleStick = new Run { Event = Stick, Ma = 0.5, Mb = 0.75, Before = 0.6, AfterA = 0.238, AfterB = 0.238 };
        static readonly Run sampleSpring = new Run { Event = Spring, Ma = 0.5, Mb = 1, AfterA = -0.56, AfterB = 0.281 };
        Run First(string what, Run other) => Table.Rows.Where(r => r[0].Text == what).Select(r => runs[r]).FirstOrDefault() ?? other;
        Run Stuck => First(Stick, sampleStick);
        Run Burst => First(Spring, sampleSpring);
        static double After(Run r) => r.Ma * r.AfterA + r.Mb * r.AfterB;
        static string T(double v) => Num3(Math.Abs(Card / v)) + " s";

        public override Graph Graph()
        {
            // It would give away the answers, so it waits until they are in.
            if (Table.Rows.Count == 0 || !burst.Closed || !total.Closed) return null;
            var points = Table.Rows.Select(r => runs[r]).Select(r => (r.Ma * r.Before, After(r))).ToList();
            double far = Math.Max(0.5, points.Max(p => p.Item1));
            return new Graph
            {
                Title = "Total momentum after against before", X = "Total momentum before (kg·m·s⁻¹)", Y = "Total momentum after (kg·m·s⁻¹)",
                Series = { new Series { Name = "Your runs", Points = points }, new Series { Name = "After = before", Colour = "94A3B8", Line = true, Points = { (0, 0), (far, far) } } }
            };
        }

        /// <summary>Puts the learner's own readings into the questions.</summary>
        void Reask()
        {
            var s = Stuck; var e = Burst;
            speed.Ask = $"In your “{Stick.ToLower()}” run, the card on trolley A took {T(s.Before)} to pass gate 1 before the collision. Calculate the velocity of trolley A before the collision. Right is positive.";
            total.Ask = $"In the same run, A ({Num(s.Ma)} kg) and B ({Num(s.Mb)} kg) stuck together. B's card took {T(s.AfterB)} to pass gate 2. Calculate the total momentum after the collision.";
            burst.Ask = $"In your “{Spring.ToLower()}” run, A ({Num(e.Ma)} kg) moved left with a time of {T(e.AfterA)}, and B ({Num(e.Mb)} kg) moved right with a time of {T(e.AfterB)}. Calculate the total momentum after the explosion.";
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Isolated system", Marks = 1, Ask = "Why must the track be level and have very little friction?",
                Options = new[] { "So that the net external force on the trolleys is almost zero", "So that the trolleys always have the same speed", "So that kinetic energy is always conserved" },
                Right = 0, Why = "Total linear momentum is conserved only in an isolated system, where the net external force is zero.",
                Slips = { new Slip { Option = 2, Code = "energy-for-momentum", Help = "Kinetic energy is not always conserved, even without friction." } }
            });
            Questions.Add(speed = new Question
            {
                Concept = "Velocity from a light gate", Marks = 2, Unit = "m·s⁻¹", Within = 0.02, Answer = () => Stuck.Before,
                Slips =
                {
                    new Slip { Code = "cm-not-m", Value = () => Stuck.Before * 100, Help = "Change the width of the card to metres." },
                    new Slip { Code = "time-over-distance", Value = () => 1 / Stuck.Before, Help = "Velocity is displacement divided by time, not the other way round." }
                },
                Working = () => new[] { "v = Δx ÷ Δt", $"= 0,10 ÷ {T(Stuck.Before)}", $"= {Num(Stuck.Before, 3)} m·s⁻¹" }
            });
            Questions.Add(total = new Question
            {
                Concept = "Total momentum", Marks = 3, Unit = "kg·m·s⁻¹", Within = 0.03, Answer = () => After(Stuck),
                Slips =
                {
                    new Slip { Code = "one-mass", Value = () => Stuck.Mb * Stuck.AfterB, Help = "Both trolleys are moving. Use the mass of everything that moves." },
                    new Slip { Code = "old-velocity", Value = () => (Stuck.Ma + Stuck.Mb) * Stuck.Before, Help = "Use the velocity after the collision, from gate 2." },
                    new Slip { Code = "cm-not-m", Value = () => 100 * After(Stuck), Help = "Change the width of the card to metres." }
                },
                Working = () => new[] { $"v = 0,10 ÷ {T(Stuck.AfterB)} = {Num(Stuck.AfterB, 3)} m·s⁻¹", "Σp = (m<sub>A</sub> + m<sub>B</sub>)v", $"= ({Num(Stuck.Ma)} + {Num(Stuck.Mb)})({Num(Stuck.AfterB, 3)}) = {Num((Stuck.Ma + Stuck.Mb) * Stuck.AfterB, 3)} kg·m·s⁻¹", $"Before: Σp = ({Num(Stuck.Ma)})({Num(Stuck.Before, 3)}) = {Num(Stuck.Ma * Stuck.Before, 3)} kg·m·s⁻¹. The two agree within the errors of the experiment." }
            });
            Questions.Add(burst = new Question
            {
                Concept = "Direction in momentum", Marks = 3, Unit = "kg·m·s⁻¹", Within = 0, WithinAmount = 0.02, Answer = () => After(Burst),
                Slips =
                {
                    new Slip { Code = "no-direction", Value = () => Burst.Ma * Math.Abs(Burst.AfterA) + Burst.Mb * Burst.AfterB, Help = "Momentum is a vector. Give the trolley that moves left a negative velocity." },
                    new Slip { Code = "no-direction", Value = () => -Burst.Ma * Math.Abs(Burst.AfterA) - Burst.Mb * Burst.AfterB, Help = "The trolleys move in opposite directions, so their momenta have opposite signs." }
                },
                Working = () => new[] { $"p<sub>A</sub> = ({Num(Burst.Ma)})({Num(Burst.AfterA, 3)}) = {Num(Burst.Ma * Burst.AfterA, 3)} kg·m·s⁻¹", $"p<sub>B</sub> = ({Num(Burst.Mb)})({Num(Burst.AfterB, 3)}) = +{Num(Burst.Mb * Burst.AfterB, 3)} kg·m·s⁻¹", $"Σp = {Num(After(Burst), 3)} kg·m·s⁻¹, which is about zero, as it was before." }
            });
            Questions.Add(new Question
            {
                Concept = "Momentum and kinetic energy", Marks = 2, Ask = "When the trolleys stick together, momentum is conserved. What happens to the total kinetic energy?",
                Options = new[] { "It becomes less, because the collision is inelastic", "It stays the same, because momentum stays the same", "It becomes more, because more mass is moving" },
                Right = 0, Why = "The collision is inelastic. Some kinetic energy changes to heat, sound and changes of shape in the pads.",
                Slips = { new Slip { Option = 1, Code = "energy-for-momentum", Help = "Kinetic energy uses v², so it is not conserved just because mv is. Test it with your own values." }, new Slip { Option = 2, Code = "energy-created", Help = "The mass is larger, but the speed is smaller. Test it with your own values." } }
            });
            Questions.Add(new Question
            {
                Concept = "Sources of error", Marks = 2, Ask = "On a real track, the total momentum after a collision is usually slightly smaller than before. What is the most likely cause?",
                Options = new[] { "Friction acts on the trolleys between the gates", "Momentum is used up when objects collide", "The cards on the trolleys are 10 cm wide" },
                Right = 0, Why = "Friction is an external force opposite to the motion. It takes away a little momentum between one gate and the next.",
                Slips = { new Slip { Option = 1, Code = "momentum-used-up", Help = "The trolleys push each other with equal and opposite forces. Can that change their total momentum?" }, new Slip { Option = 2, Code = "error-ignored", Help = "The card width is the same before and after. Look for something that changes the velocity." } }
            });
        }
    }
}
