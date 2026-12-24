using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Boiling points of organic liquids, measured in the vapour of a small distillation over an oil bath.</summary>
    public class BoilingPoints : OrganicExperiment
    {
        class Compound
        {
            public readonly string Name, Family; public readonly double Bp; public readonly int Mass, X;
            public Compound(string name, double bp, int mass, int x, string family = "") { Name = name; Bp = bp; Mass = mass; X = x; Family = family; }
        }
        // Boiling points in °C at sea level (101,3 kPa), from standard data tables. X is what the graph shows along the bottom.
        static readonly Compound[][] sets =
        {
            new[] { new Compound("Pentane", 36.1, 72, 5), new Compound("Hexane", 68.7, 86, 6), new Compound("Heptane", 98.4, 100, 7), new Compound("Octane", 125.7, 114, 8) },
            new[] { new Compound("Methanol", 64.7, 32, 1), new Compound("Ethanol", 78.2, 46, 2), new Compound("Propan-1-ol", 97.2, 60, 3), new Compound("Butan-1-ol", 117.7, 74, 4), new Compound("Pentan-1-ol", 138.0, 88, 5) },
            new[] { new Compound("Pentane", 36.1, 72, 72, "Alkane"), new Compound("Methyl ethanoate", 56.9, 74, 74, "Ester"), new Compound("Butanal", 74.8, 72, 72, "Aldehyde"), new Compound("Butanone", 79.6, 72, 72, "Ketone"), new Compound("Butan-1-ol", 117.7, 74, 74, "Alcohol"), new Compound("Propanoic acid", 141.1, 74, 74, "Carboxylic acid") },
            new[] { new Compound("Hexane", 68.7, 86, 0), new Compound("2-methylpentane", 60.3, 86, 1), new Compound("2,2-dimethylbutane", 49.7, 86, 2) }
        };
        static readonly string[] setNames = { "Chain length: alkanes", "Chain length: alcohols", "Functional groups", "Branched chains" };
        static readonly string[] colours = { "64748B", "16A34A", "D97706", "7C3AED", "2563EB", "DC2626" };
        const double Start = 40, Room = 22;     // cm³ in the flask, and °C

        double bath = Room, liquid = Room, shown = Room, front, volume, error, clock, flow;
        Compound inFlask; int loadedSet; bool recorded, warned;
        readonly List<(int set, Compound c, double value, bool steady)> runs = new List<(int, Compound, double, bool)>();

        LabChoice set; readonly LabChoice[] pick = new LabChoice[4]; LabSlider heat;
        Prop plate, oil, flask, condenser, thermometer, receiver, bottle; Sign bottleSign;
        Emitter bubbles, drops, steam;
        Shape chips;

        public override string Id => "boiling-points";
        public override string Title => "Compare the boiling points of organic compounds";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how chain length, functional group and branching change the boiling points of organic compounds.";
        public override string[] Method => new[]
        {
            "Choose what to compare. Everything else must stay the same.",
            "Put a liquid and a few boiling chips in the flask.",
            "Heat the oil bath until the liquid boils. Keep the oil 20 °C to 50 °C hotter than the boiling point.",
            "Wait until liquid drips from the condenser and the thermometer stays steady. Record the reading.",
            "Empty the flask before it boils dry. Repeat with the other compounds in the group.",
            "Look for a pattern in the graph."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Chain length, functional group or number of branches"), ("Dependent", "Boiling point"),
            ("Controlled", "Air pressure, method, and the other features of the molecules")
        };
        public override string[] Safety => new[]
        {
            "These liquids burn easily. Use an oil bath on a hot plate, never a flame.",
            "Run cold water through the condenser, so that no vapour escapes. Keep the end of the condenser open to the air.",
            "Boiling chips stop the liquid from bumping. Never let the flask boil dry.",
            "Hot oil burns badly. Let it cool before you move it."
        };
        public override string Model => "The pressure is 101,3 kPa, as at sea level. In Johannesburg the air pressure is lower, and these liquids would boil about 5 °C lower. Heating and cooling are much faster than in a real laboratory.";
        public override string[] DataSheet => new[] { "A liquid boils when its vapour pressure equals the air pressure.", "Alkanes: only London forces. Aldehydes, ketones and esters: dipole-dipole forces too. Alcohols and carboxylic acids: hydrogen bonds too." };

        Compound Chosen => sets[set.Index][pick[set.Index].Index];

        protected override void Build()
        {
            Scene.Look(0.95, 2.25, 0, 9.9, 6, 7);
            Scene.Add("SideStand")["Clamp"].Move = new V3(0, 2.42, 0);
            plate = Scene.Add("WarmPlate"); plate.Tap = "heat";
            oil = Scene.Add("BeakerLarge", 0, 0.4, 0); oil.Liquid.Volume = 330; oil.Liquid.Colour = "E3B341"; oil.Liquid.Alpha = 0.5; oil.Tap = "heat";
            flask = Scene.Add("StillFlask", 0, 0.62, 0); flask.Tap = "load"; flask.Liquid.Alpha = 0.6;
            condenser = Scene.Add("StillCondenser", 0, 0.62, 0);
            thermometer = Scene.Add("StillThermometer"); thermometer.At = flask.Anchor("Bulb");
            var mid = condenser.Anchor("Middle");
            var back = Scene.Add("Stand", mid.X, 0, 0.12); back["Clamp"].Move = new V3(0, mid.Y - 0.02, 0);
            receiver = Scene.Add("BeakerSmall", condenser.Anchor("Drip").X, 0, 0); receiver.Liquid.Alpha = 0.55;
            bottle = Bottle("", -2.75, -0.5, 0.12, "load"); bottleSign = Scene.Signs[0];
            var oilName = Scene.Label("Oil bath", 0.95, 0.75, -0.6, 0.15);
            chips = Scene.Shape("F1F5F9"); chips.Set(new V3[0], new int[0]);
            var lumps = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i < 9; i++)
            {
                double a = i * 2.4, r = 0.02 + 0.012 * i; int n = lumps.Count; var c = new V3(r * Math.Cos(a), 0.055 + r * r * 0.8, r * Math.Sin(a));
                lumps.AddRange(new[] { c + new V3(0.018, 0, 0), c + new V3(-0.012, 0, 0.016), c + new V3(-0.012, 0, -0.016), c + new V3(0, 0.026, 0) });
                foreach (int k in new[] { 0, 1, 2, 0, 3, 1, 1, 3, 2, 2, 3, 0 }) tri.Add(n + k);
            }
            chips.Set(lumps, tri); chips.Parent = flask;
            bubbles = Scene.Emit(new Emitter { Size = 0.03, Colour = "FFFFFF", Speed = new V3(0, 0.75, 0), Spread = 0.15, Life = 1, Alpha = 0.85 });
            steam = Scene.Emit(new Emitter { Size = 0.045, Colour = "F1F5F9", Speed = new V3(0, 0.75, 0), Spread = 0.05, Life = 1.3, Alpha = 0.25 });
            drops = Scene.Emit(new Emitter { Size = 0.045, Colour = "D7E8F0", Gravity = 9, Life = 0.6, Alpha = 0.95 }); drops.At = condenser.Anchor("Drip");

            set = Choice("set", "What to compare", setNames); set.Visible = () => inFlask == null;
            for (int i = 0; i < 4; i++) { int k = i; pick[i] = Choice("pick" + (i + 1), "Compound", sets[i].Select(c => c.Name).ToArray()); pick[i].Visible = () => inFlask == null && set.Index == k; }
            Button("load", "Put it in the flask", Load, true).Visible = () => inFlask == null;
            heat = Slider("heat", "Oil bath", 20, 200, 10, 20, "°C"); heat.Visible = () => inFlask != null;
            Button("empty", "Cool and empty the flask", Empty).Visible = () => inFlask != null;
            Read("Thermometer", () => Num(shown, 1) + " °C"); Read("Oil bath", () => Num(bath, 0) + " °C");
            Table.Columns = new[] { new Column("Compound"), new Column("Molar mass", "g·mol⁻¹", 0), new Column("Temperature", "°C", 1), new Column("Reading was") };
            Table.Needed = 3; Table.MaxRows = 12;
            Message = "Choose what to compare, and choose the first compound.";
            Questions_();
        }

        void Load()
        {
            inFlask = Chosen; loadedSet = set.Index; volume = Start; liquid = shown = Room; front = 0; recorded = warned = false; error = Wobble(0.4);
            heat.Value = 20; Message = $"40 cm³ of {inFlask.Name.ToLowerInvariant()} is in the flask. Turn up the oil bath.";
        }

        void Empty()
        {
            inFlask = null; volume = 0; bath = Math.Min(bath, 40); liquid = Room; front = 0; heat.Value = 20;
            if (pick[loadedSet].Index < pick[loadedSet].Options.Length - 1 && recorded) pick[loadedSet].Index++;
            Message = "The flask is cool and clean. Choose the next compound.";
        }

        /// <summary>The temperature of the vapour at the bulb. Much too hot a bath overheats it a little.</summary>
        double Target => inFlask == null ? Room : inFlask.Bp + error + 0.08 * Math.Max(0, bath - inFlask.Bp - 60);
        bool Steady => inFlask != null && front >= 1 && flow > 0.15 && Math.Abs(shown - Target) < 0.35;

        protected override void Tick(double dt)
        {
            clock += dt;
            bath += Math.Max(-22 * dt, Math.Min(16 * dt, Math.Max(heat.Value, Room) - bath));
            flow = 0;
            if (inFlask != null)
            {
                liquid = Math.Min(Ease(liquid, bath, 0.7, dt), inFlask.Bp);
                double extra = bath - inFlask.Bp - 4;
                if (liquid > inFlask.Bp - 0.6 && extra > 0 && volume > 2) { flow = Math.Min(2.6, extra * 0.04); front = Math.Min(1.4, front + flow * 0.45 * dt); if (front >= 1) volume = Math.Max(2, volume - flow * 0.75 * dt); }
                else front = Math.Max(0, front - 0.35 * dt);
                shown = front >= 1 && flow > 0 ? Ease(shown, Target, 2.2, dt) : Ease(shown, Room + (liquid - Room) * 0.12, 0.5, dt);
                if (volume < 8 && volume > 2 && !warned) { warned = true; Message = "The flask is almost dry. Record now, and then empty it."; }
                else if (volume <= 2) Message = "The flask is dry, and the thermometer no longer sits in vapour. Empty the flask.";
                else if (!recorded && !warned) Message = Steady ? "Liquid drips from the condenser, and the thermometer is steady." : flow > 0 ? "It boils. The hot vapour climbs towards the thermometer bulb." : bath > Room + 5 ? "The liquid gets hotter. It is not boiling yet." : Message;
            }
            else shown = Ease(shown, Room, 1.5, dt);

            flask.Liquid.Volume = volume; flask.Liquid.Colour = "D3E7F0"; chips.Visible = inFlask != null;
            receiver.Liquid.Volume = inFlask == null ? 0 : Math.Max(0, Start - volume - 1.5) ; receiver.Liquid.Colour = "D3E7F0";
            plate["Light"].Glow = heat.Value > 20 ? 1 : 0; plate["Knob"].Turn = new V3(0, 0, -(heat.Value - 20) * 1.5);
            thermometer["Thread"].Scale = new V3(1, Math.Max(0.02, shown / 200), 1);
            bubbles.At = flask.Place(new V3(0, 0.1, 0)); bubbles.Ceiling = flask.Surface.Y; bubbles.Rate = flow > 0 ? 12 + 22 * flow : 0;
            steam.At = flask.Place(new V3(0, 0.75, 0)); steam.Ceiling = flask.Place(new V3(0, 0.75 + 0.98 * Math.Min(1, front), 0)).Y; steam.Rate = flow > 0 ? 14 : 0;
            drops.Rate = front >= 1 && volume > 2 ? flow * 2.2 : 0;
            bottleSign.Text = Chosen.Name.Contains("yl") && Chosen.Name.Length > 11 ? Chosen.Name.Replace("methyl", "methyl-\n").Replace("-\n ", "\n") : Chosen.Name.Replace(" ", "\n");
            bottleSign.Size = bottleSign.Text.Split('\n').Max(l => l.Length) > 9 ? 0.105 : 0.13;
        }

        protected override Cell[] Measure()
        {
            if (inFlask == null) { Message = "Put a liquid in the flask first."; return null; }
            if (recorded) { Message = "This compound is already recorded. Empty the flask and try the next one."; return null; }
            if (liquid < Room + 3) { Message = "Heat the liquid first."; return null; }
            recorded = true; bool steady = Steady; double value = Math.Round(shown + Wobble(0.2), 1);
            runs.Add((loadedSet, inFlask, value, steady));
            Message = steady ? "Recorded. Empty the flask before it boils dry." : "Recorded, but the thermometer was not steady. This is not the boiling point.";
            return new Cell[] { inFlask.Name, inFlask.Mass, value, steady ? "Steady" : "Not steady" };
        }

        /// <summary>The steady results of one comparison that are still in the table, one for each compound.</summary>
        List<(Compound c, double value)> Good(int s) => runs.Where(r => r.set == s && r.steady && Table.Rows.Any(t => t[0].Text == r.c.Name && t[2].Number == r.value))
            .GroupBy(r => r.c).Select(g => (g.Key, g.Average(r => r.value))).OrderBy(r => r.Key.X).ToList();

        public override Graph Graph()
        {
            int s = inFlask != null ? loadedSet : set.Index; var good = Good(s);
            if (good.Count == 0) return null;
            var g = new Graph { Title = setNames[s], Y = "Boiling point (°C)", MinY = 0 };
            if (s == 2) { g.X = "Molar mass (g·mol⁻¹)"; g.MinX = 70; g.MaxX = 76; foreach (var (c, v) in good) g.Series.Add(new Series { Name = c.Family, Colour = colours[Array.IndexOf(sets[2], c)], Points = { (c.Mass, v) } }); return g; }
            g.X = s == 3 ? "Number of methyl branches" : "Number of carbon atoms"; g.MinX = 0; g.MaxX = s == 3 ? 3 : 10;
            g.Series.Add(new Series { Colour = s == 1 ? "2563EB" : "64748B", Points = good.Select(r => ((double)r.c.X, r.value)).ToList() });
            g.Series.Add(new Series { Colour = s == 1 ? "93B4F5" : "B6C2D1", Points = good.Select(r => ((double)r.c.X, r.value)).ToList(), Line = true });
            return g;
        }

        // The chain that the calculation uses: the learner's alkanes, or their alcohols, or the values given in the question.
        List<(int x, double value)> Chain
        {
            get
            {
                foreach (int s in new[] { 0, 1 }) { var g = Good(s); if (g.Count >= 2) return g.Select(r => (r.c.X, r.value)).ToList(); }
                return new List<(int, double)> { (5, 36), (8, 126) };
            }
        }
        double Rise { get { var c = Chain; return (c[c.Count - 1].value - c[0].value) / (c[c.Count - 1].x - c[0].x); } }

        void Questions_()
        {
            Ask("Intermolecular forces", 1, "Which forces must be overcome when liquid octane boils?", "Octane molecules are not polar, so only London forces act between them. The bonds inside the molecules do not break.",
                "London forces between the molecules", ("Covalent bonds between carbon atoms", "", ""), ("Hydrogen bonds between the molecules", "", ""));
            Ask("Chain length", 2, "How does a longer chain change the boiling point in a homologous series, and why?", "A longer molecule has more electrons and a larger surface. The London forces are stronger, so more energy is needed.",
                "It rises, because the London forces get stronger", ("It rises, because the covalent bonds get stronger", "bonds-inside", "Do molecules break apart when a liquid boils?"), ("It falls, because heavy molecules move slowly", "trend-direction", "Look at your graph again."), ("It stays the same, because the functional group is the same", "trend-ignored", "Look at your graph again."));
            Questions.Add(new Question
            {
                Concept = "Rate of change", Marks = 3, Unit = "°C", Within = 0.02, WithinAmount = 0.15,
                Ask = "Calculate the average rise in boiling point for each extra carbon atom, from the shortest chain to the longest chain in your results. Use alkanes if you measured them, or else alcohols. If you measured no series, use pentane (36 °C) and octane (126 °C).",
                Answer = () => Rise,
                Slips = { new Slip { Code = "divided-by-n", Value = () => { var c = Chain; return (c[c.Count - 1].value - c[0].value) / c[c.Count - 1].x; }, Help = "Divide by the number of extra carbon atoms, not by the length of the chain." }, new Slip { Code = "not-divided", Value = () => { var c = Chain; double d = c[c.Count - 1].value - c[0].value; return c[c.Count - 1].x - c[0].x > 1 ? d : d * 2; }, Help = "This is the whole rise. How many carbon atoms were added?" } },
                Working = () => { var c = Chain; var (p, q) = (c[0], c[c.Count - 1]); return new[] { $"rise = {Num(q.value, 1)} − {Num(p.value, 1)} = {Num(q.value - p.value, 1)} °C", $"extra carbon atoms = {q.x} − {p.x} = {q.x - p.x}", $"rise for each = {Num(Rise, 1)} °C" }; }
            });
            Ask("Hydrogen bonding", 2, "Propan-1-ol and ethanoic acid have the same molar mass (60 g·mol⁻¹), but ethanoic acid boils at a higher temperature. Why?", "Two acid molecules can hold each other with two hydrogen bonds. An alcohol molecule has only one –OH group, and no C=O group, for this.",
                "Each pair of acid molecules can form two hydrogen bonds", ("Ethanoic acid has stronger covalent bonds", "bonds-inside", "Think about the forces between molecules."), ("Only ethanoic acid has hydrogen bonds", "alcohol-hydrogen-bonds", "Look at the –OH group of the alcohol. Can it form hydrogen bonds?"));
            Ask("Vapour pressure", 2, "Pentane, butanone and propanoic acid are in open bottles at 20 °C. Which has the highest vapour pressure?", "The weakest forces let the most molecules escape. So the liquid with the lowest boiling point has the highest vapour pressure.",
                "Pentane", ("Propanoic acid", "vapour-pressure-direction", "Strong forces hold molecules back. Does that raise or lower the vapour pressure?"), ("Butanone", "vapour-pressure-direction", "Which of the three has the weakest forces between its molecules?"));
            Ask("Branched chains", 2, "Pentane and 2,2-dimethylpropane are both C₅H₁₂. Which has the lower boiling point, and why?", "A compact molecule touches its neighbours over a smaller area, so its London forces are weaker.",
                "2,2-dimethylpropane, because its molecules have a smaller contact surface", ("Pentane, because it has no branches to hold on with", "branching-direction", "Compare a pile of balls with a bundle of sticks. Which touch each other more?"), ("Neither, because the molar masses are the same", "mass-only", "Molar mass is not the only thing that changes the forces."));
        }
    }
}
