using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// Hard balls that really collide in a box. A collision is effective when the energy along the line between the two
    /// centres is at least the activation energy, so its chance is exp(−Ea/RT). The bars on the screen come from the balls,
    /// and the curve is the Maxwell–Boltzmann equation.
    /// </summary>
    public class CollisionTheory : Experiment
    {
        const double W = 3.6, H = 2.2, D = 2.0, Radius = 0.1, Floor = 0.4;      // the box, and its floor above the bench
        const double PerKelvin = 0.853 / 300;           // kT in the box's own energy units, for balls of mass 1
        const double KjPerUnit = 0.00831 / PerKelvin;   // turns those units into kJ·mol⁻¹
        const double HighEa = 10, LowEa = 6;            // kJ·mol⁻¹
        const int Bins = 20; const double Top = 25;     // the energy axis, in kJ·mol⁻¹

        class Ball { public V3 At, V; }
        readonly List<Ball> balls = new List<Ball>();
        readonly List<(V3 at, double age)> flashes = new List<(V3, double)>();
        readonly List<V3> blocks = new List<V3>(); double side;      // middles of the pieces of solid
        readonly double[] share = new double[Bins];

        LabSlider temp, count; LabChoice catalyst, solid;
        double real = 300, due, shown = 1, counting = -1, perSecond, effectivePerSecond;
        int hits, good, countedHits, countedGood; bool counted;
        ScreenPlot plot; Shape curve, bars, shaded, wall; Sign wallText, heat;
        Shape[] pieces; Prop heater;
        Random chance;

        public override string Id => "collision-theory";
        public override string Title => "Collision theory: see the particles react";
        public override string Topic => "Rate and extent of reaction";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Watch particles collide, and see why only some collisions lead to a reaction. Orange particles have at least the activation energy.";
        public override string[] Method => new[]
        {
            "Watch the box. A yellow flash is an effective collision: the particles react.",
            "Count for 10 s and record the row.",
            "Change the temperature, the number of particles, the catalyst or the solid. Change one thing at a time and count again.",
            "Compare the orange particles with the shaded part under the curve."
        };
        public override string Model => "The particles are hard balls, much larger and slower than real molecules. The activation energy is small so that you can see reactions: real ones are often 50 kJ·mol⁻¹ or more, and then only one collision in millions is effective. Particles that react are replaced at once. The model leaves out the direction in which the particles hit each other. With a solid in the box, only collisions with the solid count.";
        public override string[] DataSheet => new[] { "Effective collision: enough energy and the correct orientation", "Reaction rate = number of effective collisions per second (in each unit of volume)", "Without a catalyst E<sub>a</sub> = 10 kJ·mol⁻¹ here, and with one 6 kJ·mol⁻¹" };

        double Ea => (catalyst.Index == 1 ? LowEa : HighEa) / KjPerUnit;     // in the box's units
        double Kinetic(Ball b) => 0.5 * V3.Dot(b.V, b.V);

        protected override void Build()
        {
            chance = new Random(Seed + 77);
            Scene.Look(0.05, 2.62, 0.4, 11.1, 4, 8);
            heater = Scene.Add("ParticleHeater", 0, 0, 0); heater.Tap = "temp"; heat = Scene.Display(heater, "Display", 0.17, "FDBA74");
            var box = Scene.Add("ParticleBox", 0, 0.3, 0); box.Tap = "count";
            var screen = Scene.Add("WallScreen", 0, 2.95, 1.9);
            plot = new ScreenPlot(Scene, screen) { MaxX = Top, MaxY = 0.3 };
            bars = plot.Curve("A9C4F5"); shaded = plot.Curve("F97316", 0.75); curve = plot.Curve("1E3A8A"); wall = plot.Curve("DC2626");
            plot.Label("XLabel", "Kinetic energy (kJ·mol⁻¹)", 0.19); plot.Label("Title", "Number of particles at each energy", 0.19);
            wallText = plot.Text("Ea", V3.Zero, 0.2, "DC2626");
            pieces = Enumerable.Range(0, 8).Select(_ => Scene.Shape("9AA3AD")).ToArray();

            temp = Slider("temp", "Temperature", 300, 600, 50, 300, "K", Restart);
            count = Slider("count", "Particles in the box", 20, 80, 20, 60, "", () => { Fill(); Restart(); });
            catalyst = Choice("catalyst", "Catalyst", new[] { "Without", "With" }, Restart);
            solid = Choice("solid", "Solid", new[] { "None", "One lump", "Small pieces" }, () => { Pieces(); Restart(); });
            var go = Button("time", "Count collisions for 10 s", () => { counting = 0; counted = false; countedHits = countedGood = 0; Message = "Counting…"; }, true);
            go.Enabled = () => counting < 0; go.Text = () => counting < 0 ? "Count collisions for 10 s" : $"Counting: {Num(Math.Floor(counting))} s";
            Read("Collisions each second", () => Fix(perSecond, 0));
            Read("Effective each second", () => Fix(effectivePerSecond, 1));
            Table.Columns = new[] { new Column("Temperature", "K", 0), new Column("Particles", "", 0), new Column("Catalyst"), new Column("Solid"), new Column("Collisions in 10 s", "", 0), new Column("Effective in 10 s", "", 0) };
            Table.Needed = 2; Table.MaxRows = 10;
            Message = "Every ball is a particle. Look for the yellow flashes.";
            Fill(); Ask();
        }

        void Restart()
        {
            counted = false; hits = good = 0; since = 0;
            if (counting >= 0) { counting = -1; Message = "You changed something while counting. Start the count again."; }
            else Message = "Count again and compare.";
        }
        double since;

        bool Blocked(V3 p) => blocks.Any(b => Math.Abs(p.X - b.X) < side / 2 + Radius && Math.Abs(p.Y - b.Y) < side / 2 + Radius && Math.Abs(p.Z - b.Z) < side / 2 + Radius);
        V3 Somewhere()
        {
            for (int i = 0; ; i++)
            {
                double In(double size) => (chance.NextDouble() - 0.5) * (size - 2 * Radius);
                var p = new V3(In(W), Floor + H / 2 + In(H), In(D));
                if (i > 400 || !Blocked(p) && balls.All(b => (b.At - p).Length > 2 * Radius)) return p;
            }
        }
        double Bell() => Math.Sqrt(-2 * Math.Log(1 - chance.NextDouble())) * Math.Cos(2 * Math.PI * chance.NextDouble());

        void Fill()
        {
            while (balls.Count > count.Value) balls.RemoveAt(balls.Count - 1);
            while (balls.Count < count.Value) balls.Add(new Ball { At = Somewhere(), V = new V3(Bell(), Bell(), Bell()) * Math.Sqrt(real * PerKelvin) });
            Warm();
        }

        /// <summary>Sets the average kinetic energy to 3/2 kT exactly.</summary>
        void Warm()
        {
            double k = Math.Sqrt(1.5 * real * PerKelvin / balls.Average(Kinetic));
            foreach (var b in balls) b.V *= k;
        }

        void Pieces()
        {
            blocks.Clear(); double mid = Floor + H / 2;
            if (solid.Index == 1) { side = 1.2; blocks.Add(new V3(0, mid, 0)); }
            // The same solid cut into eight: half the side, twice the area.
            if (solid.Index == 2) { side = 0.6; for (int i = 0; i < 8; i++) blocks.Add(new V3(-1.26 + i % 4 * 0.84, mid + (i < 4 ? 0.52 : -0.52), (i + i / 4) % 2 == 0 ? 0.45 : -0.45)); }
            foreach (var b in balls) if (Blocked(b.At)) b.At = Somewhere();
            for (int i = 0; i < 8; i++) { pieces[i].Visible = i < blocks.Count; if (i < blocks.Count) pieces[i].Block(side, side, side).At = blocks[i]; }
        }

        protected override void Tick(double dt)
        {
            if (dt == 0) Pieces();
            double before = real; real = Ease(real, temp.Value, 3, dt); if (Math.Abs(real - temp.Value) < 0.5) real = temp.Value;
            if (before != real || dt == 0) Warm();

            hits = good = 0;
            for (due += dt; due > 1e-9; due -= 0.0167) Move(Math.Min(due, 0.0167));
            due = 0;
            if (counting >= 0)
            {
                counting += dt; countedHits += hits; countedGood += good;
                if (counting >= 10) { counting = -1; counted = true; Message = $"{countedHits} collisions in 10 s, and {countedGood} of them were effective. Record the row."; }
            }
            // Averages over the last ten seconds or so, and quicker just after a change.
            since += dt; double rate = dt / Math.Min(10, Math.Max(since, 0.05));
            if (dt > 0) { rate = Math.Min(1, rate); perSecond += (hits / dt - perSecond) * rate; effectivePerSecond += (good / dt - effectivePerSecond) * rate; }

            var now = new double[Bins];
            foreach (var b in balls) { int i = (int)(Kinetic(b) * KjPerUnit / Top * Bins); if (i < Bins) now[i] += 1.0 / balls.Count; }
            for (int i = 0; i < Bins; i++) share[i] = dt == 0 ? now[i] : share[i] + (now[i] - share[i]) * Math.Min(1, dt / Math.Min(12, Math.Max(since, 0.1)));

            Scene.Dots.Clear();
            foreach (var b in balls) Scene.Dots.Add(new Dot { At = b.At, Size = Radius, Alpha = 1, Colour = Kinetic(b) >= Ea ? "F97316" : "2F6FE4" });
            for (int i = flashes.Count - 1; i >= 0; i--)
            {
                var (at, age) = flashes[i]; age += dt;
                if (age > 0.45) { flashes.RemoveAt(i); continue; }
                flashes[i] = (at, age);
                for (int k = 0; k < 8; k++) { double a = k * Math.PI / 4; Scene.Dots.Add(new Dot { At = at + new V3(Math.Cos(a), Math.Sin(a), -0.3) * (0.12 + age * 0.7), Size = 0.05 * (1 - age), Alpha = 1 - age * 2, Colour = "FDE047", Bright = true }); }
            }
            if ((shown += dt) > 0.2) { shown = 0; Draw(); }
            heat.Text = Num(real, 0) + " K"; heater["Plate"].Colour = Mix("4A3B38", "F0522B", (real - 300) / 300); heater["Plate"].Glow = (real - 300) / 300;
        }

        void Move(double dt)
        {
            foreach (var b in balls)
            {
                b.At += b.V * dt; double x = b.At.X, y = b.At.Y, z = b.At.Z, vx = b.V.X, vy = b.V.Y, vz = b.V.Z;
                double wx = W / 2 - Radius, wz = D / 2 - Radius, low = Floor + Radius, high = Floor + H - Radius;
                if (Math.Abs(x) > wx) { x = Math.Sign(x) * wx; vx = -Math.Sign(x) * Math.Abs(vx); }
                if (Math.Abs(z) > wz) { z = Math.Sign(z) * wz; vz = -Math.Sign(z) * Math.Abs(vz); }
                if (y < low) { y = low; vy = Math.Abs(vy); } else if (y > high) { y = high; vy = -Math.Abs(vy); }
                b.At = new V3(x, y, z); b.V = new V3(vx, vy, vz);
                foreach (var c in blocks)
                {
                    double h = side / 2; V3 d = b.At - c, near = new V3(Clamp(d.X, h), Clamp(d.Y, h), Clamp(d.Z, h)), out_ = d - near; double gap = out_.Length;
                    if (gap >= Radius || gap < 1e-9) continue;
                    var n = out_ * (1 / gap); double into = -V3.Dot(b.V, n);
                    b.At = c + near + n * Radius;
                    if (into <= 0) continue;
                    b.V += n * (2 * into); Hit(0.5 * into * into >= Ea, b.At - n * Radius, true);
                }
            }
            for (int i = 0; i < balls.Count; i++)
                for (int j = i + 1; j < balls.Count; j++)
                {
                    Ball a = balls[i], b = balls[j];
                    double dx = b.At.X - a.At.X; if (dx > 2 * Radius || dx < -2 * Radius) continue;
                    var d = b.At - a.At; double gap = d.Length;
                    if (gap >= 2 * Radius || gap < 1e-9) continue;
                    // Go back to the moment when they touched, so that the direction of the push is right, and then on again.
                    var w = b.V - a.V; double ww = V3.Dot(w, w), dw = V3.Dot(d, w), root = dw * dw - ww * (gap * gap - 4 * Radius * Radius), ago = ww < 1e-9 ? 0 : (dw + Math.Sqrt(Math.Max(0, root))) / ww;
                    if (ago > 0.05) ago = 0;        // they started too close together
                    a.At -= a.V * ago; b.At -= b.V * ago;
                    var n = (b.At - a.At).Unit; double into = V3.Dot(a.V - b.V, n);
                    if (ago == 0) { var push = n * ((2 * Radius - gap) / 2); a.At -= push; b.At += push; }
                    if (into <= 0) continue;
                    a.V -= n * into; b.V += n * into; a.At += a.V * ago; b.At += b.V * ago;
                    Hit(0.25 * into * into >= Ea, (a.At + b.At) * 0.5, false);     // ½μv² with μ = ½
                }
        }
        static double Clamp(double v, double h) => Math.Max(-h, Math.Min(h, v));

        void Hit(bool effective, V3 at, bool onSolid)
        {
            if (onSolid != blocks.Count > 0) return;
            hits++; if (!effective) return;
            good++; if (flashes.Count < 14) flashes.Add((at, 0));
        }

        /// <summary>The Maxwell–Boltzmann share of particles for each kJ·mol⁻¹, at temperature T.</summary>
        static double Boltzmann(double e, double t) { double rt = 0.00831 * t; return 2 / Math.Sqrt(Math.PI) * Math.Pow(rt, -1.5) * Math.Sqrt(e) * Math.Exp(-e / rt); }

        void Draw()
        {
            double ea = Ea * KjPerUnit; var line = new List<V3>(); var over = new List<V3> { plot.At(ea, Boltzmann(ea, real), 0.006) };
            for (int i = 0; i <= 60; i++) { double e = Top * i / 60; line.Add(plot.At(e, Boltzmann(e, real), 0.012)); if (e > ea) over.Add(plot.At(e, Boltzmann(e, real), 0.006)); }
            curve.Ribbon(line, 0.035); shaded.Area(over, plot.At(0, 0).Y);
            wall.Ribbon(new[] { plot.At(ea, 0, 0.01), plot.At(ea, 0.27, 0.01) }, 0.03); wallText.At = plot.At(ea + 1.1, 0.25, 0.01); 
            var points = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i < Bins; i++)
            {
                double w = Top / Bins, y = share[i] / w; int k = points.Count;
                points.AddRange(new[] { plot.At((i + 0.08) * w, 0), plot.At((i + 0.08) * w, y), plot.At((i + 0.92) * w, y), plot.At((i + 0.92) * w, 0) });
                tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
            }
            bars.Set(points, tri);
        }

        /// <summary>For tests: the averaged share of particles at or above an energy, from the balls and from the equation.</summary>
        public (double balls, double curve) ShareAbove(double kj)
        {
            double w = Top / Bins, from = 0, eq = 0; int first = (int)Math.Round(kj / w);
            for (int i = first; i < Bins; i++) from += share[i];
            for (int i = 0; i < 400; i++) { double e = kj + (Top - kj) * (i + 0.5) / 400; eq += Boltzmann(e, real) * (Top - kj) / 400; }
            return (from, eq);
        }

        protected override Cell[] Measure()
        {
            if (!counted) { Message = counting >= 0 ? "Wait until the count ends." : "Count the collisions for 10 s first."; return null; }
            counted = false; Message = "Recorded. Change one thing and count again.";
            return new Cell[] { temp.Value, count.Value, catalyst.Picked, solid.Picked, countedHits, countedGood };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Effective collisions", Marks = 2, Ask = "What must be true for a collision to be effective in a real reaction?",
                Options = new[] { "The particles have at least the activation energy and hit each other in the right direction", "The particles hit each other, because every collision gives a reaction", "The particles have exactly the activation energy" },
                Right = 0, Why = "Colliding is not enough. The particles need enough energy and the correct orientation.",
                Slips = { new Slip { Option = 1, Code = "all-collisions", Help = "Compare the two counts in your table." }, new Slip { Option = 2, Code = "exactly-ea", Help = "What about particles with more energy than that?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Distribution curve and temperature", Marks = 2, Ask = "What happens to the distribution curve when the temperature rises?",
                Options = new[] { "The peak becomes lower and moves to the right", "The peak becomes higher and moves to the right", "The whole curve moves up, because there are more particles" },
                Right = 0, Why = "The area under the curve is the number of particles, which stays the same. The energies spread out, so the peak is lower and lies further right.",
                Slips = { new Slip { Option = 1, Code = "area-grows", Help = "The number of particles stays the same, so the area under the curve can't grow. Watch the screen while you heat the box." }, new Slip { Option = 2, Code = "heat-adds-particles", Help = "Heating does not add particles. Watch the screen while you heat the box." } }
            });
            Questions.Add(new Question
            {
                Concept = "Catalyst and the curve", Marks = 2, Ask = "What changes on the distribution graph when you add a catalyst?",
                Options = new[] { "Only the line for the activation energy: it moves to the left", "The curve moves to the right", "Both the curve and the activation energy line move" },
                Right = 0, Why = "The temperature is the same, so the curve is the same. The lower activation energy means that more particles have enough energy.",
                Slips = { new Slip { Option = 1, Code = "catalyst-heats", Help = "The curve depends on temperature. Does the catalyst change the temperature?" }, new Slip { Option = 2, Code = "catalyst-heats", Help = "The curve depends on temperature. Does the catalyst change the temperature?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Concentration", Marks = 2, Ask = "The box holds twice as many particles at the same temperature. Which statement is true?",
                Options = new[] { "There are more collisions each second, but the same fraction of them is effective", "A larger fraction of the collisions is effective", "The particles move faster" },
                Right = 0, Why = "Particles that are closer together collide more often. The fraction with enough energy depends only on the temperature and the activation energy.",
                Slips = { new Slip { Option = 1, Code = "fraction-changes", Help = "Divide effective collisions by all collisions, for few and for many particles." }, new Slip { Option = 2, Code = "crowding-speeds", Help = "What decides how fast the particles move?" } }
            });
        }
    }
}
