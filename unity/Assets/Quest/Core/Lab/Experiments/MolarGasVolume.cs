using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.AtpMatterAtoms;

namespace Quest.Lab
{
    /// <summary>
    /// Weighed amounts of three gases go into a cylinder with a light piston, at 0 °C or 25 °C and 101,3 kPa. Then hydrogen and
    /// oxygen react in a small tube over water, to compare the volumes that react.
    /// </summary>
    public class MolarGasVolume : AtpMatterExperiment
    {
        class Gas { public string Name, Colour; public double M, Real, Cold, Warm, Size; }
        // Molar volumes in dm³·mol⁻¹ at 101,3 kPa, from Vm = RT/p + B with published second virial coefficients B. An ideal gas has 22,41 and 24,47.
        static readonly Gas[] gases =
        {
            new Gas { Name = "H₂", Colour = "F8FAFC", M = 2, Real = 2.016, Cold = 22.43, Warm = 24.48, Size = 0.055 },
            new Gas { Name = "O₂", Colour = "EF4444", M = 32, Real = 31.998, Cold = 22.39, Warm = 24.45, Size = 0.07 },
            new Gas { Name = "CO₂", Colour = "1F2937", M = 44, Real = 44.01, Cold = 22.26, Warm = 24.34, Size = 0.075 }
        };
        static readonly double[] flows = { 0, 0.025, 0.09, 0.2 };       // mol·s⁻¹
        static readonly string[] opened = { "Closed", "A little open", "Half open", "Open" }, series = { "3B82F6", "DC2626", "1F2937" };
        const double Most = 1.05, Each = 0.16240;                       // mol that the cylinder can hold when it is warm, and the height of 1 dm³
        const double Tube = 0.011014;                                   // height of 1 cm³ in the spark tube

        LabChoice part, gas, bath; LabSlider valve, hydrogen, oxygen;
        Prop cylinder, bottle, balance, trough, tube, sparker; Shape hose, jacket, water, column, red, black; Sign scale, lcd, name, key, tries; readonly List<Prop> large = new List<Prop>(), small = new List<Prop>();
        double moles, molar = 22.4, clock, wait, sparked = -1, h, o; bool recorded, burnt; readonly List<string> log = new List<string>();
        readonly List<(Gas gas, bool cold, Cell[] row)> kept = new List<(Gas, bool, Cell[])>();

        public override string Id => "molar-gas-volume";
        public override string Title => "One mole of gas: how big is it?";
        public override string Topic => "Quantitative chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the volume of one mole of different gases at 0 °C and 101,3 kPa, and the ratio of the volumes of gases that react.";
        public override string[] Method => new[]
        {
            "Choose a gas and keep the cylinder in ice water at 0 °C. The balance shows how much mass the gas bottle loses.",
            "Open the valve and let gas in. Close the valve. Try to let in exactly one mole: use n = m/M to find the mass.",
            "Record the row. Let the gas out, and do the same with the other gases. Compare the volumes.",
            "Use warm water at 25 °C once, and compare.",
            "Look at the graph of volume against number of moles.",
            "Choose \"Gases that react\". Mix different volumes of H₂ and O₂, make a spark, and find the mixture that leaves no gas."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Number of moles, then the kind of gas"), ("Dependent", "Volume of the gas"), ("Controlled", "Temperature (0 °C) and pressure (101,3 kPa)")
        };
        public override string[] Safety => new[]
        {
            "Hydrogen and oxygen explode together. Never let large volumes of them mix. Only a teacher does the spark, with a small, thick tube behind a safety screen.",
            "Tie a gas bottle down, and open its valve slowly.", "CO₂ is heavy and takes the place of air. Open a window."
        };
        public override string Model => "The volumes are those of the real gases: one mole at 0 °C and 101,3 kPa is 22,43 dm³ for H₂, 22,39 dm³ for O₂ and 22,26 dm³ for CO₂. The molecules of a real gas attract each other a little, so the value 22,4 dm³ is rounded. The gas also reaches the temperature of the water much faster than in reality, and it is dry.";
        public override string[] DataSheet => new[]
        {
            "n = m / M, with M(H₂) = 2, M(O₂) = 32 and M(CO₂) = 44 g·mol⁻¹", "n = V / V<sub>m</sub>", "n = N / N<sub>A</sub>, with N<sub>A</sub> = 6,02 × 10<sup>23</sup> mol<sup>−1</sup>",
            "STP: 0 °C (273 K) and 101,3 kPa. V<sub>m</sub> at STP = 22,4 dm³·mol⁻¹", "2H₂ + O₂ → 2H₂O"
        };

        Gas Now => gases[gas.Index];
        bool Large => part.Index == 0;
        double Volume => moles * molar;
        double Target => bath.Index == 0 ? Now.Cold : Now.Warm;
        double Grams => Math.Round(moles * Now.Real, 2);

        protected override void Build()
        {
            cylinder = Scene.Add("AtpMatterCylinder", 1.55, 0, 0.2); cylinder.Tap = "bath"; lcd = Scene.Display(cylinder, "Display", 0.14, "FDE68A");
            balance = Scene.Add("Balance", -2.5, 0, 0); scale = Scene.Display(balance, "Display", 0.17, "A7F3D0");
            bottle = Scene.Add("AtpMatterGasBottle", -2.5, 0.53, 0.15); bottle.Tap = "valve"; name = Scene.Display(bottle, "Label", 0.26);
            hose = Scene.Shape("4B5563"); jacket = Scene.Shape("BFE3F7", 0.2); jacket.Parent = cylinder; jacket.Spin(new[] { (1.46, 0.31), (1.85, 0.31), (1.85, 4.24), (1.46, 4.24) }, 44);
            key = Scene.Label("1 ball = 10²² molecules", -2.35, 3.05, 0, 0.21);
            trough = Scene.Add("AtpMatterTrough"); tube = Scene.Add("AtpMatterSparkTube"); tube.At = trough.Anchor("Tube"); sparker = Scene.Add("AtpMatterSparker", 1.42, 0, -0.2); sparker.Tap = "spark"; tube.Tap = "spark";
            water = Scene.Shape("7CC4EC", 0.4); RatesTools.Block(water, 1.6, 0.4, 1.1); water.At = new V3(0, 0.24, 0); column = Scene.Shape("7CC4EC", 0.55); column.Spin(new[] { (0.0, 0.0), (0.163, 0.0), (0.163, 1.0), (0.0, 1.0) }, 24);
            red = Scene.Shape("DC2626"); black = Scene.Shape("111827"); red.Cable(sparker.Anchor("Red"), tube.Anchor("Right"), 0.35); black.Cable(sparker.Anchor("Black"), tube.Anchor("Left"), 0.75);
            tries = Scene.Label("", -1.02, 1.6, 0, 0.125);
            large.AddRange(new[] { cylinder, balance, bottle }); small.AddRange(new[] { trough, tube, sparker });

            part = Choice("part", "What to do", new[] { "One mole of gas", "Gases that react" }, () => Message = Large ? "Choose a gas and open the valve." : "Choose the volumes of H₂ and O₂. Then press the spark button."); part.Visible = () => valve.Value == 0;
            gas = Choice("gas", "Gas", gases.Select(g => g.Name).ToArray(), () => { molar = Target; Message = $"The bottle is full of {Now.Name}. Open the valve."; }); gas.Visible = () => Large && moles < 1e-6;
            bath = Choice("bath", "Water around the cylinder", new[] { "Ice water, 0 °C", "Warm water, 25 °C" }, () => { recorded = false; wait = 0; Message = "The gas slowly gets the temperature of the water. Watch the piston."; }); bath.Visible = () => Large && valve.Value == 0;
            valve = Slider("valve", "Valve", 0, 3, 1, 0, "", () => { recorded = false; Message = valve.Value > 0 ? "Gas flows in and lifts the piston. Watch the balance." : Said(); }); valve.Format = v => opened[(int)Math.Round(v)]; valve.Visible = () => Large;
            Button("empty", "Let the gas out", () => { moles = 0; recorded = false; Message = "The cylinder is empty, and the balance is at zero again. Choose a gas."; }).Visible = () => Large && moles > 1e-6 && valve.Value == 0;
            hydrogen = Slider("hydrogen", "Volume of H₂", 10, 60, 10, 30, "cm³", () => Message = "Press the spark button when the mixture is ready."); oxygen = Slider("oxygen", "Volume of O₂", 10, 40, 10, 30, "cm³", () => Message = "Press the spark button when the mixture is ready.");
            hydrogen.Visible = oxygen.Visible = () => !Large; hydrogen.Enabled = oxygen.Enabled = () => sparked < 0;
            var go = Button("spark", "", Spark, true); go.Visible = () => !Large; go.Enabled = () => sparked < 0 || sparked > 2.2; go.Text = () => sparked < 0 ? "Make a spark" : sparked > 2.2 ? "Fill the tube again" : "It reacts…";
            Read("Mass of gas", () => Large ? RatesTools.Fix(Grams, 2) + " g" : "not weighed"); Read("Volume of gas", () => Large ? RatesTools.Fix(Volume, 1) + " dm³" : Num(h + o, 0) + " cm³");
            Table.Columns = new[] { new Column("Gas"), new Column("Mass", "g"), new Column("n = m/M", "mol", 3), new Column("Temperature", "°C", 0), new Column("Volume", "dm³", 1) };
            Table.Needed = 4; Table.MaxRows = 12; h = hydrogen.Value; o = oxygen.Value; molar = Target;
            Message = "The balance is at zero with the full gas bottle on it. Open the valve to let H₂ in.";
            Questions_();
        }

        string Said()
        {
            if (moles < 0.02) return "Only a little gas went in. Open the valve for longer.";
            double n = Grams / Now.M; return Math.Abs(n - 1) < 0.02 ? $"{RatesTools.Fix(Grams, 2)} g of {Now.Name} is one mole: about 6,02 × 10²³ molecules. Record the row." : $"{RatesTools.Fix(Grams, 2)} g of {Now.Name} is in the cylinder. How many moles is that? Record the row{(moles < Most ? ", or let in more gas" : "")}.";
        }

        void Spark()
        {
            if (sparked >= 0) { sparked = -1; burnt = false; Message = "The tube has a new mixture. Change a volume, and then make a spark."; return; }
            sparked = 0; Message = "The mixture explodes!";
        }

        protected override void Tick(double dt)
        {
            clock += dt; wait += dt;
            if (Large && valve.Value > 0)
            {
                moles += flows[(int)Math.Round(valve.Value)] * dt * (0.95 + 0.1 * Random.NextDouble());
                if (moles >= Most) { moles = Most; valve.Value = 0; recorded = false; Message = "The piston is near the top, so the valve closed by itself. " + Said(); }
            }
            molar = Ease(molar, Target, 1.6, dt); if (Math.Abs(molar - Target) < 0.01) molar = Target;
            if (sparked >= 0)
            {
                sparked += dt;
                if (sparked > 0.25 && !burnt)
                {
                    burnt = true; double used = Math.Min(hydrogen.Value / 2, oxygen.Value), left = hydrogen.Value - 2 * used + oxygen.Value - used; string rest = Num(left) + " left";
                    log.Add($"{Num(hydrogen.Value)} H₂ + {Num(oxygen.Value)} O₂: {rest}"); if (log.Count > 4) log.RemoveAt(0);
                    Message = left < 0.5 ? "No gas is left, only a little water. All the H₂ and all the O₂ reacted." : $"{Num(left)} cm³ of gas is left. The water that formed is a liquid, and its volume is very small. Which gas was too much?";
                }
            }
            double gone = sparked < 0.25 ? 0 : RatesTools.Smooth((sparked - 0.3) / 0.9), react = Math.Min(hydrogen.Value / 2, oxygen.Value);
            h = Ease(h, hydrogen.Value - (sparked < 0 ? 0 : 2 * react * gone), 9, dt); o = Ease(o, oxygen.Value - (sparked < 0 ? 0 : react * gone), 9, dt); if (sparked > 2.1) { h = hydrogen.Value - 2 * react; o = oxygen.Value - react; }
            foreach (var p in large) p.Visible = Large; foreach (var p in small) p.Visible = !Large;
            hose.Visible = jacket.Visible = Large; water.Visible = column.Visible = red.Visible = black.Visible = !Large; name.Visible = scale.Visible = lcd.Visible = key.Visible = Large; tries.Visible = !Large;
            Scene.Dots.Clear(); if (Large) { Scene.Look(0.42, 2.3, 0, 12.1, 0, 5); Cylinder(); } else { Scene.Look(0.18, 1.1, 0, 5.7, 0, 6); Reaction(); }
        }

        void Cylinder()
        {
            double height = Volume * Each; cylinder["Piston"].Move = new V3(0, height, 0); cylinder["Ice"].Visible = bath.Index == 0; jacket.Colour = bath.Index == 0 ? "A9DBF5" : "DDEBE4";
            lcd.Text = bath.Index == 0 ? "0 °C" : "25 °C"; scale.Text = Grams > 0 ? "−" + RatesTools.Fix(Grams, 2) : "0,00"; name.Text = Now.Name;
            bottle["Wheel"].Turn = new V3(0, valve.Value * 70, 0);
            if (hose.Points.Length == 0) { var a = bottle.Anchor("Out"); var b = cylinder.Anchor("Inlet"); RatesTools.Hose(hose, 0.045, a, a + new V3(0.45, 0, 0), new V3(b.X - 0.45, b.Y + 0.5, b.Z), b - new V3(0.5, 0, 0), b); }
            // Each ball stands for 10²² molecules, so there are 60 in one mole of any gas. Light molecules move faster.
            int count = (int)Math.Round(moles * 60.2); double fast = Math.Sqrt((bath.Index == 0 ? 273 : 298) / 273.0) / Math.Sqrt(Now.M / 2) * 0.55 + 0.1, top = Math.Max(0.02, height - 0.16);
            for (int i = 0; i < count; i++)
            {
                double w = clock * fast; Scene.Dots.Add(new Dot { At = cylinder.At + new V3(-0.95 + 1.9 * Bounce(Any(i, 0) + w * (0.2 + 0.2 * Any(i, 3))), 0.38 + top * Bounce(Any(i, 1) + w * (0.17 + 0.2 * Any(i, 4))), -0.95 + 1.9 * Bounce(Any(i, 2) + w * (0.2 + 0.2 * Any(i, 5)))), Size = Now.Size, Alpha = 1, Colour = Now.Colour });
            }
        }

        void Reaction()
        {
            double zero = tube.Anchor("Zero").Y, jump = sparked >= 0.25 && sparked < 0.5 ? 0.05 * Math.Sin((sparked - 0.25) * 4 * Math.PI) : 0, level = Math.Max(0.44, zero - (h + o) * Tube - jump);
            column.At = new V3(0, 0.13, 0); column.Scale = new V3(1, level - 0.13, 1); sparker["Button"].Move = new V3(0, sparked >= 0 && sparked < 0.4 ? -0.03 : 0, 0);
            int first = (int)Math.Round(h / 2.5), all = first + (int)Math.Round(o / 2.5); double room = Math.Max(0, zero - level - 0.05);
            for (int i = 0; i < all; i++) Scene.Dots.Add(new Dot { At = new V3(-0.09 + 0.18 * Bounce(Any(i, 0) + clock * 0.2 * (1 + Any(i, 3))), level + 0.025 + room * Bounce(Any(i, 1) + clock * 0.11 * (1 + Any(i, 4))), -0.09 + 0.18 * Bounce(Any(i, 2) + clock * 0.2 * (1 + Any(i, 5)))), Size = i < first ? 0.018 : 0.023, Alpha = 1, Colour = i < first ? "F8FAFC" : "EF4444" });
            if (sparked >= 0.15 && sparked < 0.55) for (int i = 0; i < 26; i++) Scene.Dots.Add(new Dot { At = new V3((Any(i, 6) - 0.5) * 0.24, zero - 0.05 - Any(i, 7) * (sparked - 0.12) * 2.2 * Math.Max(0.2, zero - level), (Any(i, 8) - 0.5) * 0.2), Size = 0.05 * (0.6 - sparked) + 0.012, Alpha = 1, Colour = i % 2 == 0 ? "FDE047" : "FB923C", Bright = true });
            tries.Text = log.Count == 0 ? "White balls: H₂\nRed balls: O₂" : "Your tries (cm³)\n" + string.Join("\n", log);
        }

        protected override Cell[] Measure()
        {
            if (!Large) { Message = "This part needs no table. Your tries are on the note next to the tube."; return null; }
            if (valve.Value > 0) { Message = "Close the valve first."; return null; }
            if (moles < 0.05) { Message = "Let more gas in first."; return null; }
            if (molar != Target) { Message = "Wait until the piston stops."; return null; }
            if (recorded) { Message = "This is already in the table. Let the gas out, and try another gas or mass."; return null; }
            recorded = true; double m = Grams, n = Math.Round(m / Now.M, 3), v = Math.Round(Volume + Wobble(0.06), 1); var row = new Cell[] { Now.Name, m, n, bath.Index == 0 ? 0 : 25, v };
            kept.Add((Now, bath.Index == 0, row)); int others = kept.Where(k => k.cold && (Table.Rows.Contains(k.row) || k.row == row)).Select(k => k.gas).Distinct().Count();
            Message = others < 3 ? "Recorded. Now try another gas at 0 °C." : kept.All(k => k.cold) ? "Recorded. Now warm the cylinder to 25 °C, and record again." : "Recorded. Look at the graph. Then try the gases that react.";
            return row;
        }

        IEnumerable<(Gas gas, bool cold, Cell[] row)> Rows => kept.Where(k => Table.Rows.Contains(k.row));
        public override Graph Graph()
        {
            var all = Rows.ToList(); if (all.Count == 0) return null;
            var g = new Graph { Title = "Volume against number of moles at 101,3 kPa", X = "Number of moles (mol)", Y = "Volume (dm³)", MinX = 0, MaxX = 1.2, MinY = 0, MaxY = 30 };
            foreach (bool cold in new[] { true, false })
            {
                var some = all.Where(k => k.cold == cold).ToList(); if (some.Count == 0) continue;
                for (int i = 0; i < gases.Length; i++) { var p = some.Where(k => k.gas == gases[i]).Select(k => (k.row[2].Number, k.row[4].Number)).ToList(); if (p.Count > 0) g.Series.Add(new Series { Name = $"{gases[i].Name}, {(cold ? 0 : 25)} °C", Colour = cold ? series[i] : new[] { "93C5FD", "FCA5A5", "9CA3AF" }[i], Points = p }); }
                // The line through the origin that fits all the gases at this temperature.
                double k_ = some.Sum(k => k.row[2].Number * k.row[4].Number) / some.Sum(k => k.row[2].Number * k.row[2].Number);
                if (some.Count > 1) g.Series.Add(new Series { Colour = cold ? "64748B" : "F59E0B", Line = true, Points = { (0, 0), (1.15, 1.15 * k_) } });
            }
            return g;
        }

        // ---- questions
        (double n, double v) First { get { foreach (var k in Rows) if (k.cold) return (k.row[2].Number, k.row[4].Number); return (0.5, 11.2); } }

        void Questions_()
        {
            Work("Molar volume from your results", 2, "dm³·mol⁻¹", "Use your first row at 0 °C. (If you have none, use 11,2 dm³ and 0,5 mol.) Calculate the volume of one mole of this gas.", () => First.v / First.n,
                () => new[] { "V<sub>m</sub> = V / n", $"= {Num(First.v, 1)} ÷ {Num(First.n, 3)}", $"= {Num(First.v / First.n, 1)} dm³·mol⁻¹" }, ("upside-down", () => First.n / First.v, "The molar volume is the volume of ONE mole. Divide the volume by the number of moles."));
            Pick("The same volume for every gas", 2, "One mole of H₂, one mole of O₂ and one mole of CO₂ have different masses. What do your results show about their volumes at the same temperature and pressure?", "In a gas the molecules are far apart, so their size and mass hardly matter. Equal numbers of moles of gases have equal volumes at the same temperature and pressure.",
                "They are the same", ("The heaviest gas has the largest volume", "heavy-gas-large", "Compare the volumes in your table for about the same number of moles."), ("The gas with the largest molecules has the largest volume", "size-of-molecules", "How much of the space in a gas do the molecules fill?"));
            Work("From volume to mass", 3, "g", "A balloon contains 5,6 dm³ of CO₂ at STP. Calculate the mass of the CO₂.", () => 11, () => new[] { "n = V / V<sub>m</sub> = 5,6 ÷ 22,4 = 0,25 mol", "m = nM = 0,25 × 44 = 11 g" },
                ("divided-by-m", () => 0.25 / 44, "Change n = m/M to find m."), ("used-24", () => 5.6 / 24 * 44, "At STP the molar volume is 22,4 dm³·mol⁻¹."), ("volume-times-m", () => 5.6 * 44, "First find the number of moles."));
            Work("Number of molecules", 2, "× 10²³ molecules", "How many molecules are in 4,48 dm³ of O₂ at STP? Your answer is a number × 10<sup>23</sup>. Type only the first number.", () => 1.204, () => new[] { "n = V / V<sub>m</sub> = 4,48 ÷ 22,4 = 0,2 mol", "N = nN<sub>A</sub> = 0,2 × 6,02 × 10<sup>23</sup> = 1,20 × 10<sup>23</sup> molecules" },
                ("atoms-counted", () => 2.408, "This is the number of atoms. The question asks for molecules."), ("moles-only", () => 0.2, "This is the number of moles. Now use Avogadro's number."));
            Pick("Not at STP", 2, "A gas is at 25 °C and 101,3 kPa. May you use 22,4 dm³·mol⁻¹ to find the number of moles?", "22,4 dm³·mol⁻¹ is the molar volume at 0 °C and 101,3 kPa only. At 25 °C the molecules move faster and the same gas takes up more space, about 24,5 dm³ for one mole.",
                "No, because one mole has a larger volume at 25 °C than at 0 °C", ("Yes, because the molar volume is the same for all gases", "stp-everywhere", "Compare your rows at 0 °C and at 25 °C."), ("Yes, because the pressure is the same as at STP", "pressure-only", "STP has two conditions. What is the other one?"), ("No, because gas molecules get larger when they are warm", "molecules-expand", "What changes when a gas gets warm: the molecules, or the space between them?"));
            Work("Volumes of gases that react", 3, "cm³", "Methane burns: CH₄ + 2O₂ → CO₂ + 2H₂O. A mixture of 40 cm³ of CH₄ and 100 cm³ of O₂ burns until one gas is used up. Then it cools to room temperature, and the water becomes a liquid. All volumes are at the same temperature and pressure. Calculate the total volume of GAS that is left.", () => 60,
                () => new[] { "The ratio of the volumes is the ratio of the moles: 1 : 2 : 1", "40 cm³ of CH₄ needs 80 cm³ of O₂, so 100 − 80 = 20 cm³ of O₂ is left", "40 cm³ of CO₂ forms", "Total = 20 + 40 = 60 cm³" },
                ("product-forgotten", () => 20, "You found the O₂ that is left. Which other gas is there now?"), ("excess-forgotten", () => 40, "You found the CO₂. Was all the O₂ used?"), ("water-as-gas", () => 140, "At room temperature the water is a liquid. Leave it out."), ("one-to-one", () => 100, "Look at the number in front of O₂."));
        }
    }
}
