using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// 2CrO₄²⁻ (yellow) + 2H⁺ ⇌ Cr₂O₇²⁻ (orange) + H₂O, K = 4 × 10¹⁴. Acid and base are counted in mmol, and the
    /// pH and the two ions are solved together, so the colour changes when the amounts really allow it.
    /// </summary>
    public class ChromateEquilibrium : Experiment
    {
        const double K = 4.2e14, Kw = 1e-14, Filled = 15, Chromium = 0.1, Dose = 0.5;     // cm³, mol·dm⁻³ of Cr, cm³

        class Tube { public double Volume, Acid, Orange, Ph; public Prop Prop; }     // Acid is mmol of H⁺ added, minus OH⁻
        readonly Tube[] tubes = { new Tube(), new Tube() };
        double act = -1, given; bool pending; string change = "", before = ""; int target;
        double added;

        LabChoice which, liquid, guess;
        Prop rack, pipette; Prop[] bottles; Emitter drops; Sign[] tags;

        public override string Id => "equilibrium-chromate";
        public override string Title => "Yellow or orange? Chromate and dichromate";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use acid and base to shift the equilibrium between yellow chromate ions and orange dichromate ions, in both directions.";
        public override string[] Method => new[]
        {
            "Tube A starts with chromate and tube B with dichromate. The outside tubes show the pure colours.",
            "Choose a tube and a liquid, and predict what you will see.",
            "Add the liquid 0,5 cm³ at a time. Record the colour and the pH.",
            "Use enough acid to turn tube A orange, and then enough base to bring the yellow back."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "Volume of acid or base added"), ("Dependent", "Colour of the solution"), ("Controlled", "Temperature, and the moles of chromium in each tube") };
        public override string[] Safety => new[] { "Chromates and dichromates are poisonous and can cause cancer. Many schools do not use them, which is a good reason to do this experiment here.", "Never pour chromium solutions down the drain.", "Nitric acid and sodium hydroxide burn skin and eyes. Wear goggles and gloves." };
        public override string Model => "The colour and the pH come from the real equilibrium constant (4 × 10¹⁴). The model leaves out the small amount of HCrO₄⁻ that also forms in acid.";
        public override string[] DataSheet => new[] { "2CrO₄²⁻(aq) + 2H⁺(aq) ⇌ Cr₂O₇²⁻(aq) + H₂O(ℓ)", "CrO₄²⁻ is yellow", "Cr₂O₇²⁻ is orange", "H⁺ + OH⁻ → H₂O", "Acid and base: 1 mol·dm⁻³" };

        protected override void Build()
        {
            Scene.Look(0.15, 0.95, 0, 5.8, 4, 12);
            rack = Scene.Add("BoilingRack", -0.35, 0, 0); tags = new Sign[2];
            foreach (var (n, text) in new[] { (1, "CrO₄²⁻"), (2, "A"), (3, "B"), (4, "Cr₂O₇²⁻") }) Scene.Display(rack, "Label" + n, n == 2 || n == 3 ? 0.13 : 0.11).Text = text;
            foreach (var (n, share) in new[] { (1, 0.0), (4, 1.0) }) { var p = Scene.Add("BoilingTube"); p.At = rack.Anchor("Tube" + n); p.Liquid.Volume = Filled; Paint(p, share); }
            for (int i = 0; i < 2; i++) { tubes[i].Prop = Scene.Add("BoilingTube"); tubes[i].Prop.At = rack.Anchor("Tube" + (i + 2)); tubes[i].Prop.Tap = "add"; tags[i] = Scene.Label("", tubes[i].Prop.At.X, 1.84, 0, 0.13); }
            bottles = new[] { ("HNO₃", "FFFFFF", -0.9), ("NaOH", "DCEBF7", 0.2) }.Select(b => { var p = Scene.Add("Bottle", b.Item3, 0, 1.4); p["Label"].Colour = b.Item2; Scene.Display(p, "Label", 0.17).Text = b.Item1; return p; }).ToArray();
            var meter = Scene.Add("Meter", 1.75, 0, 0.1); meter.Turn = new V3(0, 12, 0); var lcd = Scene.Display(meter, "Display", 0.24); ph = lcd; Scene.Label("pH meter", 1.75, 1.68, 0.1, 0.14);
            pipette = Scene.Add("DropPipette", 0, 3, 0);
            drops = Scene.Emit(new Emitter { Size = 0.026, Colour = "EAF2F8", Gravity = 12, Life = 0.36, Alpha = 0.95 });

            bool Idle() => act < 0;
            which = Choice("tube", "Tube", new[] { "A (chromate)", "B (dichromate)" }); which.Enabled = Idle;
            liquid = Choice("liquid", "Liquid", new[] { "Acid (H⁺)", "Base (OH⁻)" }); liquid.Enabled = Idle;
            guess = Choice("guess", "I predict that the solution becomes", new[] { "More orange", "More yellow", "No change" }); guess.Enabled = Idle;
            Button("add", "Add 0,5 cm³", Add, true).Enabled = () => act < 0 && tubes[which.Index].Volume < 35;
            Button("fresh", "Take two fresh tubes", Fresh).Enabled = Idle;
            Table.Columns = new[] { new Column("Tube"), new Column("Added"), new Column("Prediction"), new Column("Colour before"), new Column("Colour after"), new Column("pH", "", 1) };
            Table.Needed = 4; Table.MaxRows = 12;
            Read("Tube " + "A", () => "pH " + Fix(tubes[0].Ph, 1)); Read("Tube B", () => "pH " + Fix(tubes[1].Ph, 1));
            Fresh();
            Message = "Tube A is yellow and tube B is orange. Choose a tube and a liquid.";
            Ask();
        }
        Sign ph;

        void Fresh()
        {
            for (int i = 0; i < 2; i++)
            {
                var t = tubes[i]; t.Volume = Filled;
                // Dichromate in water is the same mixture as chromate with one H⁺ for each chromium.
                t.Acid = i == 0 ? 0 : Chromium * Filled;
                (t.Orange, t.Ph) = Solve(t.Acid, t.Volume);
            }
            pending = false; added = 0; Message = "Two fresh tubes: A is chromate, B is dichromate.";
        }

        /// <summary>The share of chromium in Cr₂O₇²⁻ and the pH, for an amount of acid in mmol and a volume in cm³.</summary>
        public static (double orange, double ph) Solve(double acid, double volume)
        {
            double cr = Chromium * Filled / volume, h0 = acid / volume, low = -14, high = 1;
            double Dichromate(double h) { double q = 2 * K * h * h; return q * cr < 1e-9 ? q / 2 * cr * cr : 0.5 * (cr - (Math.Sqrt(1 + 4 * q * cr) - 1) / (2 * q)); }
            for (int i = 0; i < 70; i++) { double mid = (low + high) / 2, h = Math.Pow(10, mid); if (h - Kw / h + 2 * Dichromate(h) > h0) high = mid; else low = mid; }
            return (2 * Dichromate(Math.Pow(10, low)) / cr, -low);
        }

        static string Colour(double share) => share < 0.12 ? "Yellow" : share < 0.45 ? "Yellow-orange" : share < 0.85 ? "Light orange" : "Orange";
        static void Paint(Prop p, double share) { p.Liquid.Colour = share < 0.5 ? Mix("FBE116", "FBAF10", share * 2) : Mix("FBAF10", "F0640A", share * 2 - 1); p.Liquid.Alpha = 0.85; }

        void Add()
        {
            if (!pending || target != which.Index || change != liquid.Picked) { before = Colour(tubes[which.Index].Orange); added = 0; }
            act = 0; given = 0; target = which.Index; change = liquid.Picked; pending = true;
            Message = $"Adding {(liquid.Index == 0 ? "nitric acid" : "sodium hydroxide")} to tube {"AB"[target]}.";
        }

        protected override void Tick(double dt)
        {
            var t = tubes[act >= 0 ? target : which.Index];
            if (act >= 0)
            {
                act += dt;
                if (act > 0.6 && given < Dose) { double v = Math.Min(Dose - given, act > 1.3 ? Dose : Dose * dt / 0.6); given += v; t.Volume += v; t.Acid += liquid.Index == 0 ? v : -v; }
                if (act > 2) { act = -1; added += Dose; Message = "Record what you see, or add more."; }
            }
            foreach (var u in tubes)
            {
                var (o, p) = Solve(u.Acid, u.Volume);
                u.Orange = dt == 0 ? o : Ease(u.Orange, o, 4, dt); u.Ph = dt == 0 ? p : Ease(u.Ph, p, 5, dt);
                u.Prop.Liquid.Volume = u.Volume; Paint(u.Prop, u.Orange);
                bool moving = act >= 0.6 && u == t; u.Prop.Turn = moving ? new V3(2.5 * Math.Sin(act * 22), 0, 2.5 * Math.Cos(act * 22)) : V3.Zero;
            }
            for (int i = 0; i < 2; i++) { tags[i].Text = Colour(tubes[i].Orange); tags[i].Visible = !(act >= 0 && act < 1.8 && i == target); }
            ph.Text = Fix(t.Ph, 1);
            pipette.Visible = act >= 0;
            if (act >= 0)
            {
                double reach = Smooth(act / 0.5) * (1 - Smooth((act - 1.45) / 0.45));
                pipette.At = V3.Lerp(bottles[liquid.Index].At + new V3(0, 1.5, -0.4), t.Prop.At + V3.Up * 1.65, reach);
                pipette["Fill"].Scale = new V3(1, Math.Max(0.02, 1 - given / Dose), 1);
            }
            drops.At = t.Prop.At + V3.Up * 1.63; drops.Rate = act > 0.6 && act < 1.2 ? 22 : 0;
        }

        protected override Cell[] Measure()
        {
            if (act >= 0) { Message = "Wait until the liquid is in the tube."; return null; }
            if (!pending) { Message = "Add some acid or base first."; return null; }
            pending = false; var t = tubes[target];
            Message = "Recorded. What will the other liquid do?";
            return new Cell[] { "AB"[target].ToString(), $"{Num(added)} cm³ {(change.StartsWith("Acid") ? "acid" : "base")}", guess.Picked, before, Colour(t.Orange), Math.Round(t.Ph + Wobble(0.05), 1) };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Adding acid", Marks = 2, Ask = "Why does chromate solution turn orange when you add acid?",
                Options = new[] { "The concentration of H⁺ rises, so the forward reaction is favoured", "The concentration of H⁺ rises, so the reverse reaction is favoured", "The acid itself is orange" },
                Right = 0, Why = "The system works against the change. The forward reaction uses up H⁺ and makes more orange Cr₂O₇²⁻.",
                Slips = { new Slip { Option = 1, Code = "shift-direction", Help = "Which reaction uses up H⁺? Look at the equation." }, new Slip { Option = 2, Code = "colour-of-reagent", Help = "The acid is colourless. Look at the ions in the equation." } }
            });
            Questions.Add(new Question
            {
                Concept = "Adding base", Marks = 3, Ask = "OH⁻ is not in the equation for this equilibrium. How does sodium hydroxide bring the yellow back?",
                Options = new[] { "OH⁻ reacts with H⁺ to form water. The drop in [H⁺] favours the reverse reaction", "OH⁻ reacts with H⁺ to form water. The drop in [H⁺] favours the forward reaction", "The extra OH⁻ raises K<sub>c</sub>", "Na⁺ ions are yellow" },
                Right = 0, Why = "The base takes H⁺ out of the solution. The reverse reaction is favoured to make more H⁺, and it also makes yellow CrO₄²⁻.",
                Slips = { new Slip { Option = 1, Code = "shift-direction", Help = "The first part is right. Which reaction makes H⁺?" }, new Slip { Option = 2, Code = "kc-with-concentration", Help = "Only temperature changes K<sub>c</sub>." }, new Slip { Option = 3, Code = "colour-of-reagent", Help = "Sodium hydroxide solution is colourless." } }
            });
            Questions.Add(new Question
            {
                Concept = "Amount of acid", Marks = 3, Unit = "mol", Within = 0.02, Ask = "Tube A holds 15 cm³ of chromate solution of concentration 0,1 mol·dm⁻³. How many moles of H⁺ are needed to change all of it to dichromate?",
                Answer = () => 0.0015,
                Slips =
                {
                    new Slip { Code = "mole-ratio", Value = () => 0.003, Help = "Look at the coefficients of CrO₄²⁻ and H⁺. What is the ratio?" }, new Slip { Code = "mole-ratio", Value = () => 0.00075, Help = "Look at the coefficients of CrO₄²⁻ and H⁺. What is the ratio?" },
                    new Slip { Code = "cm3-not-dm3", Value = () => 1.5, Help = "Change cm³ to dm³ first: divide by 1 000." }
                },
                Working = () => new[] { "n(CrO₄²⁻) = cV = (0,1)(0,015) = 0,0015 mol", "n(CrO₄²⁻) : n(H⁺) = 2 : 2 = 1 : 1", "n(H⁺) = 0,0015 mol" }
            });
            Questions.Add(new Question
            {
                Concept = "Reversible reactions", Marks = 1, Ask = "Which result shows best that the reaction is reversible?",
                Options = new[] { "The same tube can turn orange with acid and yellow again with base", "Tube A and tube B have different colours at the start", "The pH drops when acid is added" },
                Right = 0, Why = "The colour goes both ways in one tube, so the reaction can go both ways."
            });
            Questions.Add(new Question
            {
                Concept = "Dynamic equilibrium", Marks = 2, Ask = "A tube has been a steady yellow-orange for an hour. What is happening in it?",
                Options = new[] { "Both reactions go on at the same rate", "Both reactions have stopped", "The concentrations of the two ions are equal" },
                Right = 0, Why = "Chemical equilibrium is dynamic. The rates are equal, so the concentrations stay constant, but they need not be equal to each other.",
                Slips = { new Slip { Option = 1, Code = "equilibrium-static", Help = "The colour is constant. Does that mean that the ions stop reacting?" }, new Slip { Option = 2, Code = "equal-concentrations", Help = "Constant does not mean equal. What is equal at equilibrium?" } }
            });
        }
    }
}
