using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, mechanical energy. Every Grade 10 November paper counted in docs/physical-sciences-grade-10-plan.md has a question on
    /// the conservation of mechanical energy, about 13 of 100 marks: a roller coaster, a pendulum, a thrown stone or a bungee jumper,
    /// with "calculate the speed at B" and "can it reach the next point?". A cart runs on a frictionless track through A, a dip at B,
    /// a hump at C and D. Ep = mgh and Ek = ½mv² change, and their sum stays the same. The learner sets the height of A, a push at A
    /// and the mass, and sees that the speed at each point does not depend on the mass and that the cart only passes C if its
    /// mechanical energy is more than mgh at C.
    /// </summary>
    public class EnergyTrack : Experiment, IGrade10
    {
        public const double G = 9.8, Length = 45;
        public static readonly string[] Points = { "A", "B", "C", "D" };
        public static readonly double[] At = { 0, 15, 30, 45 };
        public static readonly string[] Masses = { "2 kg", "4 kg" };
        double hC, x, dir = 1, clock; bool running;
        Plane plane, bars; Outline track; Spot cart; Outline epBar, ekBar, emBar; LabSlider height, push; LabChoice mass;

        public override string Id => "energy-track";
        public override string Title => "A cart on a track: where does the energy go?";
        public override string Topic => "Mechanical energy";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See how gravitational potential energy and kinetic energy change along a frictionless track while their sum, the mechanical energy, stays the same; find the speed at each point and whether the cart can pass the hump.";
        public override string[] Method => new[]
        {
            "Set the height of A, the speed the cart gets at A, and the mass.",
            "Let the cart go. Watch the bars: Ep, Ek and their sum, the mechanical energy.",
            "At each point, record the height, the speed and the energies.",
            "Change the mass and run it again from the same height. Does the speed at B change?",
            "Lower A until the cart can't pass C. Compare its mechanical energy with mgh at C."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The height of A, the speed at A and the mass"), ("Dependent", "The speed and the energies at each point"), ("Controlled", "No friction and no air resistance: the system is isolated") };
        public override string[] Safety => new[] { "A real roller coaster has brakes and safety bars: riders keep their arms inside." };
        public override string Model => "The track has no friction and there is no air resistance, so mechanical energy is conserved. A real cart slowly loses mechanical energy to heat and sound.";
        public override string[] DataSheet => new[] { "E<sub>p</sub> = mgh", "E<sub>k</sub> = ½mv²", "E<sub>M</sub> = E<sub>p</sub> + E<sub>k</sub>", "g = 9,8 m·s⁻²" };

        public double HC => hC; public double HA => height.Value; public double V0 => push.Value; public double M => mass.Index == 0 ? 2 : 4;
        public double X => x; public bool Running => running;
        /// <summary>The height of the track at x: smooth curves through A, B (0 m), C and D (4 m).</summary>
        public double H(double at)
        {
            double[] hs = { HA, 0, hC, 4 }; int i = Math.Min(2, (int)(Math.Max(0, at) / 15)); double f = (at - At[i]) / 15;
            return hs[i] + (hs[i + 1] - hs[i]) * (1 - Math.Cos(Math.PI * Math.Max(0, Math.Min(1, f)))) / 2;
        }
        public double Emech => M * G * HA + 0.5 * M * V0 * V0;
        /// <summary>The speed at x, from the conservation of mechanical energy, or NaN where the cart can't get.</summary>
        public double Speed(double at) { double k = Emech - M * G * H(at); return k < 0 ? double.NaN : Math.Sqrt(2 * k / M); }
        public bool PassesC => Emech > M * G * hC;

        protected override void Build()
        {
            hC = new[] { 9, 10, 11, 12 }[Random.Next(4)];
            Scene.Look(0.45, 1.75, 0, 11.4, 0, 3);
            plane = new Plane(Scene, -2, Length + 2, -1, 22, 0.105, 0.105, new V3(-3.05, 0.45, 0)) { StepX = 5, StepY = 5, NameX = "Distance along the ground (m)", NameY = "Height (m)" };
            plane.TextX = v => Num(v, 0); plane.TextY = v => Num(v, 0);
            track = plane.Line("7C2D12"); track.Pixels = 5;
            for (int i = 0; i < 4; i++) { var n = plane.Name(Points[i], At[i], 0); n.Middle = true; }
            cart = plane.Spot("DC2626", 0, 0); cart.Pixels = 11;
            bars = new Plane(Scene, 0, 3, 0, 1.15, 0.55, 2.0, new V3(2.45, 0.6, 0)) { Grid = false, Numbers = false, Axes = false, BoardAlpha = 0.9 };
            epBar = bars.Polygon("2563EB", "2563EB"); ekBar = bars.Polygon("DC2626", "DC2626"); emBar = bars.Polygon("7C3AED", "7C3AED");
            foreach (var (t, i) in new[] { ("Ep", 0), ("Ek", 1), ("E(M)", 2) }) { var n = bars.Name(t, 0.5 + i, 1.1); n.Middle = true; }
            height = Slider("height", "Height of A", 6, 20, 1, 15, "m", Reset); push = Slider("push", "Speed at A", 0, 8, 1, 0, "m·s⁻¹", Reset); mass = Choice("mass", "Mass of the cart", Masses, Reset);
            Button("go", "Let it go", () => { Reset(); running = true; Message = "The cart runs along the track. Ep changes into Ek and back."; }, true).Visible = () => !running;
            Button("stop", "Stop here", () => { running = false; Message = "Stopped. Read the energies here, or go on."; }).Visible = () => running;
            Read("Height", () => Num(H(x), 1) + " m"); Read("Speed", () => Num(double.IsNaN(Speed(x)) ? 0 : Speed(x), 2) + " m·s⁻¹");
            Read("Ep", () => Num(M * G * H(x), 0) + " J"); Read("Ek", () => Num(M * G * HA + 0.5 * M * V0 * V0 - M * G * H(x), 0) + " J");
            Table.Columns = new[] { new Column("Point"), new Column("m", "kg", 0), new Column("h", "m", 1), new Column("v", "m·s⁻¹", 2), new Column("Ep", "J", 0), new Column("Ek", "J", 0), new Column("Ep + Ek", "J", 0) }; Table.Needed = 4; Table.MaxRows = 30;
            Reset(); Ask();
        }

        void Reset() { if (plane == null) return; x = 0; dir = 1; running = false; clock = 0; Message = $"C is {Num(hC, 0)} m high. Set A, the push and the mass, then let the cart go."; }

        /// <summary>The point the cart is at now, or "" between points.</summary>
        public string PointHere => Enumerable.Range(0, 4).Where(i => Math.Abs(x - At[i]) < 0.6).Select(i => Points[i]).FirstOrDefault() ?? "";

        protected override void Tick(double dt)
        {
            if (Scene.ScreenWide > 0 && Scene.ScreenWide < 560) Scene.Look(-0.6, 1.8, 0, 13.5, 0, 3); else Scene.Look(0.45, 1.75, 0, 11.4, 0, 3);
            if (running)
            {
                clock += dt;
                for (int k = 0; k < 20; k++)
                {
                    double h = dt * 3 / 20, v = Speed(x);
                    if (double.IsNaN(v) || v < 0.15) { if (clock > 0.3) dir = -dir; v = 0.6; }       // a turning point: the cart rolls back
                    double slope = (H(x + 0.01) - H(x - 0.01)) / 0.02; x += dir * v * h / Math.Sqrt(1 + slope * slope);
                    if (x >= Length) { x = Length; running = false; Message = "The cart reached D. Record the readings at each point, or run it again."; break; }
                    if (x <= 0 && dir < 0) { x = 0; dir = 1; }
                }
                string p = PointHere; if (running) Message = p != "" ? $"At {p}: h = {Num(H(x), 1)} m, v = {Num(Speed(x), 2)} m·s⁻¹. Stop here to record it." : "The cart runs. Ep changes into Ek and back. Stop it at A, B, C or D to record.";
            }
            track.Points = Enumerable.Range(0, 181).Select(i => { double a = Length * i / 180; return (a, H(a)); }).ToArray();
            cart.To(x, H(x) + 0.6);
            double em = Emech, scale = 1.0 / Math.Max(1, M * G * 20 + 0.5 * M * 64), ep = M * G * H(x) * scale, ek = Math.Max(0, em - M * G * H(x)) * scale;
            epBar.Points = new[] { (0.2, 0.0), (0.8, 0.0), (0.8, ep), (0.2, ep) }; ekBar.Points = new[] { (1.2, 0.0), (1.8, 0.0), (1.8, ek), (1.2, ek) }; emBar.Points = new[] { (2.2, 0.0), (2.8, 0.0), (2.8, em * scale), (2.2, em * scale) };
        }

        protected override Cell[] Measure()
        {
            string p = PointHere; if (p == "" || running) { Message = "Stop the cart at a point first: A, B, C or D."; return null; }
            if (Table.Rows.Any(r => r[0].Text == p && r[1].Number == M && Math.Abs(r[2].Number - Math.Round(H(x), 1)) < 1e-9)) { Message = "This point is recorded already."; return null; }
            double ep = M * G * H(x), ek = Emech - ep;
            return new Cell[] { p, M, Math.Round(H(x), 1), Math.Round(Speed(x), 2), Math.Round(ep), Math.Round(ek), Math.Round(ep + ek) };
        }

        /// <summary>For the tests: puts the cart at a point and stops it there.</summary>
        public void Park(int point) { x = At[point]; running = false; }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The law of conservation of mechanical energy", Marks = 2, Ask = "Which statement is the law of conservation of mechanical energy?",
                Options = new[] { "In an isolated system, the total mechanical energy remains constant", "Energy can't be created or destroyed, only changed from one form to another", "The kinetic energy of an object stays the same", "The potential energy of an object at the top equals its kinetic energy everywhere" },
                Why = "Mechanical energy is Ep + Ek. In an isolated system (no friction, no air resistance) it stays the same.",
                Slips = { new Slip { Option = 1, Code = "total-energy", Help = "That is the conservation of all energy. The question asks about mechanical energy." } }
            });
            double h1 = new[] { 20, 25, 30 }[Random.Next(3)], h2 = new[] { 5, 8, 10 }[Random.Next(3)], m = new[] { 2, 3, 5 }[Random.Next(3)];
            double vB = Math.Sqrt(2 * G * (h1 - h2));
            Questions.Add(new Question
            {
                Concept = "Speed lower down", Marks = 4, Unit = "m·s⁻¹",
                Ask = $"A {Num(m)} kg cart starts from rest at A, {Num(h1)} m above the ground, and rolls without friction to B, {Num(h2)} m above the ground. Calculate its speed at B.",
                Answer = () => vB,
                Working = () => new[] { "E(M) at A = E(M) at B: mgh(A) + 0 = mgh(B) + ½mv²", $"({Num(m)})(9,8)({Num(h1)}) = ({Num(m)})(9,8)({Num(h2)}) + ½({Num(m)})v²", $"v = {Num(vB, 2)} m·s⁻¹" },
                Why = "The mass cancels: the speed depends only on how far the cart has dropped.",
                Slips =
                {
                    new Slip { Value = () => Math.Sqrt(2 * G * h1), Code = "ground-as-B", Help = $"B is {Num(h2)} m above the ground, not on it." },
                    new Slip { Value = () => 2 * G * (h1 - h2), Code = "no-root", Help = "That is v². Take the square root." },
                    new Slip { Value = () => Math.Sqrt(G * (h1 - h2)), Code = "no-half", Help = "Ek = ½mv², so mgΔh = ½mv² gives v² = 2gΔh." }
                }
            });
            double hHump = new[] { 12, 14, 16 }[Random.Next(3)], hStart = hHump - new[] { 2, 3 }[Random.Next(2)], vStart = new[] { 6, 8 }[Random.Next(2)];
            bool passes = 0.5 * vStart * vStart + G * hStart > G * hHump;
            Questions.Add(new Question
            {
                Concept = "Can it pass the hump?", Marks = 3,
                Ask = $"A cart passes A, {Num(hStart)} m high, at {Num(vStart)} m·s⁻¹. The hump C is {Num(hHump)} m high. There is no friction. Can the cart pass C?",
                Options = passes ? new[] { "Yes: its mechanical energy is more than mgh at C", "No: C is higher than A", "No: its speed at A is too small to climb", "Yes: every cart passes a hump" }
                                 : new[] { "No: its mechanical energy is less than mgh at C", "Yes: it has kinetic energy at A, so it always gets over", "Yes: the speed stays the same on a frictionless track", "No: C is higher than A, so no cart can pass it" },
                Why = $"Per kilogram: ½v² + gh at A = {Num(0.5 * vStart * vStart + G * hStart, 1)} J·kg⁻¹, and gh at C = {Num(G * hHump, 1)} J·kg⁻¹. It passes C only if the first is larger.",
                Slips = { new Slip { Option = 1, Code = passes ? "height-only" : "always-over", Help = passes ? "The cart also has kinetic energy at A. Compare the whole mechanical energy with mgh at C." : "Compare the mechanical energy at A with mgh at C." } }
            });
            double hw = new[] { 20, 25, 30 }[Random.Next(3)], vw = new[] { 10, 12, 15 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "A stone thrown from a window", Marks = 4, Unit = "m·s⁻¹",
                Ask = $"A stone is thrown from a window {Num(hw)} m above the ground with a speed of {Num(vw)} m·s⁻¹. Ignore air resistance. Calculate its speed just before it hits the ground.",
                Answer = () => Math.Sqrt(vw * vw + 2 * G * hw),
                Working = () => new[] { "E(M) at the window = E(M) at the ground: mgh + ½mv₁² = 0 + ½mv₂²", $"v₂² = {Num(vw)}² + 2(9,8)({Num(hw)}) = {Num(vw * vw + 2 * G * hw, 1)}", $"v₂ = {Num(Math.Sqrt(vw * vw + 2 * G * hw), 2)} m·s⁻¹" },
                Why = "At the window the stone has both Ep and Ek. Both become Ek at the ground.",
                Slips = { new Slip { Value = () => Math.Sqrt(2 * G * hw), Code = "no-first-ek", Help = "The stone is thrown: it has kinetic energy at the window too." }, new Slip { Value = () => vw + Math.Sqrt(2 * G * hw), Code = "speeds-added", Help = "Energies add, speeds don't. Use v₂² = v₁² + 2gh." } }
            });
            Questions.Add(new Question
            {
                Concept = "Speed and mass", Marks = 2, Ask = "A 4 kg cart and a 2 kg cart are let go from the same height on the same frictionless track. How do their speeds at the bottom compare?",
                Options = new[] { "They are the same", "The 4 kg cart is twice as fast", "The 2 kg cart is twice as fast", "The 4 kg cart is √2 times as fast" },
                Why = "mgh = ½mv², so v² = 2gh: the mass cancels.",
                Slips = { new Slip { Option = 1, Code = "heavier-faster", Help = "The heavier cart has more Ep, but it also needs more Ek for the same speed." } }
            });
        }
    }
}
