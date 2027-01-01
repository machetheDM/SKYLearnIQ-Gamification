using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, states of matter and the kinetic molecular theory. Every Grade 10 Paper 2 counted in docs/physical-sciences-grade-10-plan.md
    /// has a heating or cooling curve to read, about 13 of 100 marks: the melting and boiling points, the phase at a time, why the
    /// temperature stays the same on a flat part (the kinetic energy stays the same while the energy breaks intermolecular forces),
    /// where the particles are closest and which substance has the weakest forces. The learner moves through the time of a heating or
    /// a cooling curve and sees the particles, the phase and what happens to their kinetic and potential energy at that moment.
    /// </summary>
    public class CurveReader : Experiment, IGrade10
    {
        public class Sample { public string Name; public double Mp, Bp, From, To; public bool Cooling; }
        public static readonly Sample[] Samples =
        {
            new Sample { Name = "Ice heated to steam", Mp = 0, Bp = 100, From = -30, To = 130 },
            new Sample { Name = "Steam cooled to ice", Mp = 0, Bp = 100, From = 130, To = -30, Cooling = true },
            new Sample { Name = "Ethanol heated", Mp = -114, Bp = 78, From = -140, To = 110 },
            new Sample { Name = "Ammonia gas cooled", Mp = -78, Bp = -33, From = 0, To = -100, Cooling = true }
        };
        /// <summary>Minutes for each part: the first phase, the first change, the middle phase, the second change, the last phase.</summary>
        public static readonly double[] Parts = { 5, 8, 10, 14, 5 };
        public const double End = 42;
        double lo, hi; Plane graph, box; Curve line; Spot now; readonly List<Spot> dots = new List<Spot>(); Sign phase; LabChoice sample, look; LabSlider time; double clock;

        public override string Id => "heating-curve-reader";
        public override string Title => "Read a heating curve and a cooling curve";
        public override string Topic => "States of matter and the kinetic molecular theory";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the melting and boiling points on heating and cooling curves, say what phase is present at each time, and explain the flat parts with the kinetic molecular theory.";
        public override string[] Method => new[]
        {
            "Choose a substance. Move the time along the curve.",
            "At each time read the temperature and the phase, and watch the particles.",
            "On a flat part, note what happens to the kinetic energy and the potential energy of the particles.",
            "Record the melting point and the boiling point, and compare the substances."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The time the substance is heated or cooled"), ("Dependent", "The temperature"), ("Controlled", "Heat goes in or out at a constant rate") };
        public override string[] Safety => new[] { "Ethanol burns easily: heat it in a water bath, never over a flame.", "Steam scalds: keep hands away from a boiling kettle's spout." };
        public override string Model => "Heat goes in or out at a steady rate, and the thermometer reads the whole sample. Real curves have rounded corners, because the sample doesn't all change at once.";
        public override string[] DataSheet => new[] { "Melting point: the temperature at which a solid changes into a liquid", "Boiling point: the temperature at which the vapour pressure equals the external pressure" };

        public Sample S => Samples[sample.Index];
        /// <summary>The temperature at a time on the curve.</summary>
        public double T(double t)
        {
            var s = S; double a = s.Cooling ? s.Bp : s.Mp, b = s.Cooling ? s.Mp : s.Bp; double[] ends = { s.From, a, a, b, b, s.To };
            double start = 0; for (int i = 0; i < 5; i++) { if (t <= start + Parts[i] || i == 4) { double f = Math.Min(1, (t - start) / Parts[i]); return ends[i] + (ends[i + 1] - ends[i]) * f; } start += Parts[i]; }
            return s.To;
        }
        /// <summary>0 for the first phase, 1 the first change, 2 the middle phase, 3 the second change, 4 the last phase.</summary>
        public int Part(double t) { double start = 0; for (int i = 0; i < 5; i++) { if (t < start + Parts[i]) return i; start += Parts[i]; } return 4; }
        public static readonly string[] HeatPhases = { "Solid", "Solid and liquid: melting", "Liquid", "Liquid and gas: boiling", "Gas" };
        public static readonly string[] CoolPhases = { "Gas", "Gas and liquid: condensing", "Liquid", "Liquid and solid: freezing", "Solid" };
        public string PhaseAt(double t) => (S.Cooling ? CoolPhases : HeatPhases)[Part(t)];
        public string KineticAt(double t) => Part(t) % 2 == 1 ? "stays the same" : S.Cooling ? "decreases" : "increases";
        public string PotentialAt(double t) => Part(t) % 2 == 0 ? "stays the same" : S.Cooling ? "decreases" : "increases";

        protected override void Build()
        {
            Scene.Look(-0.1, 2.0, 0, 11.6, 0, 3);
            graph = new Plane(Scene, 0, End, 0, 1, 0.11, 2.5, new V3(-3.3, 0.35, 0)) { StepX = 5, StepY = 0.1, NameX = "Time (min)", NameY = "Temperature (°C)" };
            graph.TextX = v => Num(v, 0); graph.TextY = v => Num(lo + v * (hi - lo), 0);
            line = graph.Curve("B91C1C", t => Up(T(t))); line.From = 0; line.To = End; line.Pixels = 4;
            now = graph.Spot("0F172A", 0, 0); now.Pixels = 9;
            box = new Plane(Scene, 0, 4, 0, 4, 0.42, 0.42, new V3(1.9, 1.0, 0)) { Grid = false, Numbers = false, Axes = false, BoardAlpha = 0.95 };
            box.Line("0F172A", (0, 0), (4, 0), (4, 4), (0, 4), (0, 0)).Pixels = 2;
            for (int i = 0; i < 16; i++) { var d = box.Spot("2563EB", 0, 0); d.Pixels = 10; dots.Add(d); }
            phase = Scene.Label("", 2.75, 3.0, 0, 0.2, "0F172A");
            sample = Choice("sample", "Substance", Samples.Select(s => s.Name).ToArray(), () => { Rescale(); Message = Invite(); });
            time = Slider("time", "Time", 0, End, 1, 0, "min", () => Message = Describe());
            look = Choice("look", "Look at", new[] { "The curve", "The particles" }); look.Visible = () => Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Button("play", "Heat or cool for 1 min", () => { time.Value = Math.Min(End, time.Value + 1); Message = Describe(); }, true);
            Read("Temperature", () => Num(T(time.Value), 0) + " °C"); Read("Phase", () => PhaseAt(time.Value));
            Read("Kinetic energy of the particles", () => KineticAt(time.Value)); Read("Potential energy of the particles", () => PotentialAt(time.Value));
            Table.Columns = new[] { new Column("Substance"), new Column("Time", "min", 0), new Column("Temperature", "°C", 0), new Column("Phase") }; Table.Needed = 5; Table.MaxRows = 40;
            Rescale(); Message = Invite(); Ask();
        }

        void Rescale() { var s = S; lo = Math.Floor(Math.Min(s.From, s.To) / 20) * 20 - 20; hi = Math.Ceiling(Math.Max(s.From, s.To) / 20) * 20 + 20; graph.StepY = 20 / (hi - lo); }
        double Up(double temperature) => (temperature - lo) / (hi - lo);

        string Invite() => S.Cooling ? $"{S.Name}: heat is taken away at a steady rate. Move the time along the cooling curve." : $"{S.Name}: heat goes in at a steady rate. Move the time along the heating curve.";
        string Describe()
        {
            double t = time.Value; int p = Part(t);
            return p % 2 == 1 ? $"{PhaseAt(t)} at {Num(T(t), 0)} °C. The temperature stays the same: the energy {(S.Cooling ? "that leaves comes from forces forming between the particles" : "goes into overcoming the forces between the particles")}, so their kinetic energy stays the same."
                : $"{PhaseAt(t)}: the temperature {(S.Cooling ? "falls" : "rises")}, so the particles move {(S.Cooling ? "more slowly" : "faster")}: their average kinetic energy {KineticAt(t)}.";
        }

        protected override void Tick(double dt)
        {
            if (Scene.ScreenWide > 0 && Scene.ScreenWide < 560) { if (look.Index == 0) Scene.Look(-1.0, 2.5, 0, 12.5, 0, 3); else Scene.Look(2.74, 2.55, 0, 8, 0, 3); } else Scene.Look(-0.1, 2.0, 0, 11.6, 0, 3);
            clock += dt; double t = time.Value; now.To(t, Up(T(t)));
            int p = Part(t); var s = S;
            double f = p % 2 == 1 ? (t - Parts.Take(p).Sum()) / Parts[p] : 0;         // how far the change has gone
            for (int i = 0; i < 16; i++)
            {
                double gx = 0.5 + i % 4, gy = 0.5 + i / 4, jig = 0.08 + 0.04 * Math.Abs(T(t) - s.From) / 100;
                double wx = Math.Sin(clock * 3 + i * 1.7), wy = Math.Cos(clock * 2.3 + i * 2.9);
                bool changedOne = p % 2 == 1 && i < 16 * f;
                int state = s.Cooling ? (p == 0 ? 2 : p == 1 ? (changedOne ? 1 : 2) : p == 2 ? 1 : p == 3 ? (changedOne ? 0 : 1) : 0)
                                      : (p == 0 ? 0 : p == 1 ? (changedOne ? 1 : 0) : p == 2 ? 1 : p == 3 ? (changedOne ? 2 : 1) : 2);
                double x = state == 0 ? gx + jig * wx : state == 1 ? 0.4 + (i % 4) * 0.8 + 0.3 * wx + (i / 4 % 2) * 0.3 : 0.3 + 3.4 * (0.5 + 0.5 * Math.Sin(clock * 1.3 + i * 2.1));
                double y = state == 0 ? gy + jig * wy : state == 1 ? 0.35 + (i / 4) * 0.55 + 0.2 * wy : 0.3 + 3.4 * (0.5 + 0.5 * Math.Cos(clock * 1.1 + i * 1.3));
                dots[i].To(x, y); dots[i].Colour = state == 0 ? "1D4ED8" : state == 1 ? "0891B2" : "9333EA";
            }
            phase.Text = PhaseAt(t);
        }

        protected override Cell[] Measure()
        {
            double t = time.Value;
            if (Table.Rows.Any(r => r[0].Text == S.Name && r[1].Number == t)) { Message = "This time is recorded already. Move the time on."; return null; }
            return new Cell[] { S.Name, t, Math.Round(T(t)), PhaseAt(t) };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Melting point in words", Marks = 2, Ask = "Which statement defines the melting point of a substance?",
                Options = new[] { "The temperature at which a solid changes into a liquid", "The temperature at which a liquid changes into a gas", "The temperature at which the vapour pressure equals the external pressure", "The heat needed to melt 1 kg of the solid" },
                Why = "At the melting point the solid and the liquid are both present, and the temperature stays the same until all the solid has melted.",
                Slips = { new Slip { Option = 1, Code = "boiling", Help = "That is the boiling point." } }
            });
            Questions.Add(new Question
            {
                Concept = "Why a flat part is flat", Marks = 3, Ask = "On a heating curve, the temperature stays the same while a liquid boils, even though heat goes in. Why?",
                Options = new[] { "The energy is used to overcome the forces between the particles, so their kinetic energy stays the same and their potential energy increases", "The energy is lost to the surroundings, so the particles gain nothing", "The particles stop moving while they change phase", "The kinetic energy increases, and the potential energy stays the same" },
                Why = "Temperature measures the average kinetic energy of the particles. During a change of phase, the energy separates the particles (potential energy) instead of speeding them up.",
                Slips = { new Slip { Option = 3, Code = "ek-rises", Help = "If the kinetic energy rose, the temperature would rise too." }, new Slip { Option = 1, Code = "energy-lost", Help = "The heat does go into the substance. What does it do to the particles?" } }
            });
            var subs = new[] { ("oxygen", -183), ("ethanol", 78), ("water", 100), ("ammonia", -33) }.OrderBy(_ => Random.Next()).Take(3).ToArray(); var weakest = subs.OrderBy(x => x.Item2).First();
            Questions.Add(new Question
            {
                Concept = "The weakest forces", Marks = 2, Ask = $"The boiling points are: {string.Join(", ", subs.Select(x => $"{x.Item1} {Num(x.Item2)} °C"))}. Which substance has the weakest forces between its molecules?",
                Options = new[] { weakest.Item1 }.Concat(subs.Where(x => x.Item1 != weakest.Item1).Select(x => x.Item1)).ToArray(),
                Why = "The weaker the forces between the molecules, the less energy is needed to separate them, and the lower the boiling point.",
                Slips = { new Slip { Option = 1, Code = "high-bp-weak", Help = "A high boiling point means a lot of energy is needed to pull the molecules apart." } }
            });
            Questions.Add(new Question
            {
                Concept = "Gas or liquid", Marks = 1, Ask = "On the cooling curve of steam, in which part can the substance be compressed most?",
                Options = new[] { "The first part, before condensing starts", "While it condenses", "The liquid part", "The last part, as ice" },
                Why = "Only a gas has large spaces between its particles, so only a gas compresses easily.",
                Slips = { new Slip { Option = 3, Code = "solid-compress", Help = "The particles of a solid are packed tightly: there is no space to squeeze out." } }
            });
            Questions.Add(new Question
            {
                Concept = "Energy while a gas condenses", Marks = 2, Ask = "Steam condenses to water at 100 °C. What happens to the energy of the particles?",
                Options = new[] { "Their potential energy decreases and energy is released to the surroundings, while their kinetic energy stays the same", "Their kinetic energy decreases, so the temperature falls", "Energy is taken in from the surroundings", "Nothing happens to their energy" },
                Why = "As forces form between the particles, potential energy is released as heat. The temperature, and so the kinetic energy, stays the same.",
                Slips = { new Slip { Option = 2, Code = "condense-absorbs", Help = "Condensing is the opposite of boiling. Boiling takes energy in." } }
            });
        }
    }
}
