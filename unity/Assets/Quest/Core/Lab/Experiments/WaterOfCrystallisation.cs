using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10 formal practical, quantitative aspects of chemical change: the water of crystallisation of copper(II) sulphate. Blue
    /// crystals of CuSO₄·xH₂O are weighed in an evaporating dish and heated until the mass stays the same. The mass lost is water.
    /// Moles of water ÷ moles of CuSO₄ gives x = 5. Quantitative aspects are the biggest part of Paper 2 in the Grade 10 November
    /// papers (about 39 of 100 marks, see docs/physical-sciences-grade-10-plan.md), and hydrates, percentage composition, atoms in
    /// a formula unit and the mass of a hydrate for a solution come up in most of them. The questions take those on.
    /// </summary>
    public class WaterOfCrystallisation : Experiment, IGrade10
    {
        public const double MAnhydrous = 160, MWater = 18, Tau = 0.8, Decompose = 8;     // minutes: water leaves with τ = 0,8 min; past 8 min CuSO₄ starts to break down
        double dish, sample, water, heated, clock; bool crystals, heating, onPan; int weighings; double lastMass = double.NaN;
        Prop balance, burner, tripod, pot; Sign display, timer;

        public override string Id => "water-of-crystallisation";
        public override string Title => "How much water is in blue copper(II) sulphate?";
        public override string Topic => "Quantitative aspects of chemical change";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find the number of moles of water of crystallisation, x, in CuSO₄·xH₂O by heating the crystals until their mass stays the same.";
        public override string[] Method => new[]
        {
            "Weigh the clean, dry evaporating dish and record its mass.",
            "Add blue copper(II) sulphate crystals. Weigh the dish and crystals and record the mass.",
            "Heat the dish for one minute, let it cool, and weigh it again. Record the mass.",
            "Heat, cool and weigh again until two masses in a row are the same: the crystals are now anhydrous.",
            "Work out the mass of water and the mass of anhydrous CuSO₄, then the moles of each, and x."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The time the crystals are heated"), ("Dependent", "The mass of the dish and its contents"), ("Controlled", "The same dish and balance; cooling before each weighing") };
        public override string[] Safety => new[] { "The dish is hot: move it with tongs and let it cool on a heat-proof mat.", "Copper(II) sulphate is harmful if swallowed and irritates the eyes: wear safety glasses.", "Heat gently. Very strong heating breaks down CuSO₄ itself." };
        public override string Model => "The virtual balance reads to 0,01 g with a small error. Water leaves the crystals at a rate that slows down as less is left. A real dish must cool before it is weighed, or rising hot air makes the reading too low.";
        public override string[] DataSheet => new[] { "n = m/M", "M(CuSO₄) = 160 g·mol⁻¹", "M(H₂O) = 18 g·mol⁻¹", "x = n(H₂O) ÷ n(CuSO₄)" };

        /// <summary>The mass of water still in the crystals after this many minutes of heating.</summary>
        public double WaterLeft(double minutes) => water * Math.Exp(-minutes / Tau);
        /// <summary>What the dish and its contents weigh now: past Decompose minutes the CuSO₄ slowly loses SO₃ too.</summary>
        public double Mass => dish + (crystals ? sample - water + WaterLeft(heated) - Math.Max(0, heated - Decompose) * 0.02 * (sample - water) : 0);
        public double Heated => heated;
        public double SampleMass => sample; public double DishMass => dish;

        protected override void Build()
        {
            dish = Math.Round(38 + Random.NextDouble() * 6, 2); double n = 0.012 + Random.NextDouble() * 0.01; sample = n * 250; water = n * 5 * MWater;
            Scene.Look(-0.6, 1.7, 0, 9.6, 6, 12);
            balance = Scene.Add("Balance", -2.6, 0, 0); display = Scene.Display(balance, "Display", 0.2, "A7F3D0"); balance.Tap = "weigh";
            tripod = Scene.Add("Tripod", 1.6, 0, 0); burner = Scene.Add("Burner", 1.6, 0, 0); burner.Tap = "heat";
            pot = Scene.Add("Dish", 1.6, 2.07, 0);
            timer = Scene.Label("", 1.6, 3.4, 0, 0.2, "0F172A");
            Button("add", "Add blue crystals", () => { crystals = true; Message = "The dish holds blue crystals of CuSO₄·xH₂O. Weigh it."; }, true).Visible = () => !crystals && weighings > 0;
            Button("weigh", "Weigh the dish", Weigh, true).Enabled = () => !heating;
            Button("heat", "Heat for 1 minute, then cool", () => { if (!crystals) { Message = "First weigh the empty dish and add the crystals."; return; } heating = true; clock = 0; onPan = false; Message = "Heating gently. Steam leaves the crystals."; }).Enabled = () => !heating && crystals && weighings > 1;
            Read("Balance", () => onPan ? Num(lastMass, 2) + " g" : "-");
            Read("Time heated", () => Num(heated, 0) + " min");
            Table.Columns = new[] { new Column("Weighing"), new Column("Time heated", "min", 0), new Column("Mass", "g", 2) }; Table.Needed = 4; Table.MaxRows = 14;
            Message = "Weigh the clean, empty dish first.";
            Ask();
        }

        void Weigh()
        {
            if (heating) return;
            lastMass = Math.Round(Mass + Wobble(0.004), 2); onPan = true; weighings++;
            Message = !crystals ? "That is the mass of the empty dish. Record it, then add the crystals."
                : heated == 0 ? "That is the mass of the dish and the blue crystals. Record it, then heat."
                : "Record the mass. If it is the same as the last one, the crystals are anhydrous.";
        }

        protected override void Tick(double dt)
        {
            if (heating) { clock += dt; heated += dt / 3; if (clock >= 3) { heating = false; heated = Math.Round(heated); Message = "The dish has cooled. Weigh it."; } }
            display.Text = onPan ? Num(lastMass, 2) + " g" : "0,00 g";
            burner["Flame"].Visible = heating; burner["Flame"].Scale = new V3(1, 1 + 0.06 * Math.Sin(clock * 17), 1);
            pot.At = onPan ? balance.Anchor("Pan") : tripod.Anchor("Top");
            double left = water > 0 ? WaterLeft(heated) / water : 1;
            pot.Liquid.Volume = crystals ? 18 : 0; pot.Liquid.Alpha = 1;
            pot.Liquid.Colour = Mix("2B6CD9", "EDEFF2", Math.Pow(1 - left, 2.5));      // the blue fades slowly at first, and the last water turns it white
            timer.Text = heating ? "Heating…" : heated > 0 ? $"Heated {Num(heated, 0)} min" : "";
        }

        protected override Cell[] Measure()
        {
            if (!onPan || double.IsNaN(lastMass)) { Message = "Weigh the dish first."; return null; }
            var what = !crystals ? "Empty dish" : heated == 0 ? "Dish and blue crystals" : "After heating";
            if (Table.Rows.Count > 0 && Table.Rows[Table.Rows.Count - 1][1].Number == heated && Table.Rows[Table.Rows.Count - 1][0].Text == what) { Message = "This weighing is recorded already."; return null; }
            onPan = false; return new Cell[] { what, heated, lastMass };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            var salts = new[] { ("MgSO₄", 120.0, 7), ("Na₂CO₃", 106.0, 10), ("CuSO₄", 160.0, 5), ("CoCl₂", 130.0, 6) };
            var (salt, ms, xs) = salts[Random.Next(salts.Length)]; double nn = new[] { 0.01, 0.02, 0.025 }[Random.Next(3)];
            double mh = nn * (ms + 18 * xs), ma = nn * ms;
            Questions.Add(new Question
            {
                Concept = "x from the masses", Marks = 4, Unit = "", Within = 0.05,
                Ask = $"A learner heats {Num(mh, 2)} g of {salt}·xH₂O until the mass stays at {Num(ma, 2)} g. Calculate x. (M({salt}) = {Num(ms, 0)} g·mol⁻¹)",
                Answer = () => xs,
                Working = () => new[] { $"m(H₂O) = {Num(mh, 2)} − {Num(ma, 2)} = {Num(mh - ma, 2)} g", $"n(H₂O) = {Num(mh - ma, 2)}/18 = {Num((mh - ma) / 18, 3)} mol", $"n({salt}) = {Num(ma, 2)}/{Num(ms, 0)} = {Num(nn, 3)} mol", $"x = {Num((mh - ma) / 18, 3)} ÷ {Num(nn, 3)} = {xs}" },
                Why = "The mass lost is the water. Moles of water for each mole of the anhydrous salt gives x.",
                Slips =
                {
                    new Slip { Value = () => (mh - ma) / ma, Code = "masses-not-moles", Help = "x is a ratio of moles, not of masses. Change each mass into moles first." },
                    new Slip { Value = () => (mh / 18) / (ma / ms), Code = "whole-mass-is-water", Help = "Only the mass lost is water. The hydrate's mass includes the salt too." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Percentage water of crystallisation", Marks = 3, Unit = "%",
                Ask = "Calculate the percentage by mass of water in CuSO₄·5H₂O.",
                Answer = () => 90.0 / 250 * 100,
                Working = () => new[] { "M(CuSO₄·5H₂O) = 160 + 5(18) = 250 g·mol⁻¹", "% water = 5(18)/250 × 100", "= 36 %" },
                Why = "Percentage composition is the mass of the part in one mole, over the molar mass of the whole, × 100.",
                Slips =
                {
                    new Slip { Value = () => 18.0 / 250 * 100, Code = "one-water", Help = "There are five water molecules in each formula unit." },
                    new Slip { Value = () => 90.0 / 160 * 100, Code = "anhydrous-as-whole", Help = "Divide by the molar mass of the whole hydrate, water included." }
                }
            });
            var salts2 = new[] { ("Na₂CO₃", 106.0, 3, "O"), ("(NH₄)₂SO₄", 132.0, 2, "N"), ("Ca(NO₃)₂", 164.0, 6, "O") };
            var (f, mf, atoms, el) = salts2[Random.Next(salts2.Length)]; double m2 = new[] { 5.3, 10.6, 2.65 }[Random.Next(3)] * mf / 106;
            Questions.Add(new Question
            {
                Concept = "Atoms in a mass of a compound", Marks = 4, Unit = "atoms", Within = 0.02,
                Ask = $"How many {el} atoms are there in {Num(m2, 2)} g of {f}? (M = {Num(mf, 0)} g·mol⁻¹)",
                Answer = () => m2 / mf * atoms * 6.02e23,
                Working = () => new[] { $"n({f}) = {Num(m2, 2)}/{Num(mf, 0)} = {Num(m2 / mf, 3)} mol", $"n({el}) = {atoms} × {Num(m2 / mf, 3)} mol", $"N = {Num(m2 / mf * atoms, 3)} × 6,02 × 10²³ = {Sci(m2 / mf * atoms * 6.02e23)}" },
                Why = $"Each formula unit of {f} holds {atoms} {el} atoms, so the moles of {el} are {atoms} times the moles of {f}.",
                Slips =
                {
                    new Slip { Value = () => m2 / mf * 6.02e23, Code = "units-not-atoms", Help = $"That is the number of formula units. How many {el} atoms does each one hold?" },
                    new Slip { Value = () => m2 / mf * atoms, Code = "moles-not-particles", Help = "That is the number of moles. Multiply by Avogadro's number." }
                }
            });
            double v = new[] { 100, 250, 500 }[Random.Next(3)], c = new[] { 0.1, 0.2, 0.05 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Mass of a hydrate for a solution", Marks = 4, Unit = "g", Within = 0.02,
                Ask = $"Calculate the mass of CuSO₄·5H₂O needed to make {Num(v, 0)} cm³ of a {Num(c, 2)} mol·dm⁻³ copper(II) sulphate solution.",
                Answer = () => c * v / 1000 * 250,
                Working = () => new[] { $"V = {Num(v, 0)} cm³ = {Num(v / 1000, 3)} dm³", $"n = cV = ({Num(c, 2)})({Num(v / 1000, 3)}) = {Num(c * v / 1000, 4)} mol", $"m = nM = ({Num(c * v / 1000, 4)})(250) = {Num(c * v / 4, 2)} g" },
                Why = "The crystals you weigh are the hydrate, so use the molar mass of the hydrate: 250 g·mol⁻¹.",
                Slips =
                {
                    new Slip { Value = () => c * v / 1000 * 160, Code = "anhydrous-M", Help = "You weigh the blue crystals, water and all. Use M of CuSO₄·5H₂O." },
                    new Slip { Value = () => c * v * 250, Code = "cm3-not-dm3", Help = "c is in mol·dm⁻³. Change the volume into dm³." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Heating to constant mass", Marks = 2, Ask = "A learner stops heating while a little blue is still left. How does that change the value of x that they get?",
                Options = new[] { "x is too small", "x is too large", "x stays the same" },
                Why = "Some water is still in the crystals, so the mass lost, and the moles of water, are too small. The last mass also makes the moles of CuSO₄ look too large.",
                Slips = { new Slip { Option = 1, Code = "more-left-more-water", Help = "Which mass is too small: the mass of water that left, or the mass of salt?" } }
            });
        }

        static string Sci(double v) { int e = (int)Math.Floor(Math.Log10(v)); return $"{Num(v / Math.Pow(10, e), 2)} × 10{string.Concat(e.ToString().Select(ch => ch == '-' ? '⁻' : "⁰¹²³⁴⁵⁶⁷⁸⁹"[ch - '0']))}"; }
    }
}
