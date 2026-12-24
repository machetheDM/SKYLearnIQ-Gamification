using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Halogens in solutions of halide ions. A halogen oxidises the ions of any halogen with a lower reduction potential.
    /// Cyclohexane floats on the water, takes up the halogen, and shows its colour clearly.
    /// </summary>
    public class HalogenDisplacement : Experiment
    {
        class Halogen { public string Name, Symbol, Water, Mixed, MixedName, Faded, Layer, LayerName; public double Potential; }
        static readonly Halogen[] Halogens =
        {
            new Halogen { Name = "Chlorine water", Symbol = "Cl", Potential = 1.36, Water = "DFE9A6", Mixed = "E9F0C6", MixedName = "Very pale green", Faded = "EDF3EE", Layer = "F0F5D2", LayerName = "Almost colourless" },
            new Halogen { Name = "Bromine water", Symbol = "Br", Potential = 1.07, Water = "D9691A", Mixed = "EE9A3A", MixedName = "Orange", Faded = "F6E3BE", Layer = "DB5F10", LayerName = "Orange" },
            new Halogen { Name = "Iodine water", Symbol = "I", Potential = 0.54, Water = "7A3410", Mixed = "A65A22", MixedName = "Brown", Faded = "EBD3AE", Layer = "7D1FA8", LayerName = "Purple" }
        };
        static readonly string[] Salts = { "KCl", "KBr", "KI" };

        const int Empty = 0, Adding = 1, Added = 2, Shaking = 3, Done = 4;
        class Tube { public Prop Glass, Bung; public Shape Layer; public int Stage; public double Clock, Drops; public bool Recorded; }

        readonly Tube[] tubes = new Tube[3];
        readonly Prop[] beakers = new Prop[3];
        LabChoice halogen, salt, guess;
        Prop pipette, solvent;
        Emitter drops;
        int right, asked;
        double time;

        public override string Id => "halogen-displacement";
        public override string Title => "Halogens in solutions of halide ions";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Compare how strongly chlorine, bromine and iodine oxidise other halide ions.";
        public override string[] Method => new[]
        {
            "Choose a halogen and a potassium halide solution.", "Predict: will a different halogen form?", "Add the halogen water. Note the colour of the mixture.",
            "Add cyclohexane and shake. Halogens dissolve better in this top layer, and it shows their colours clearly.", "Record at least six pairs."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "Halogen, and halide ion in the solution"), ("Dependent", "Colours of the mixture and of the top layer"), ("Controlled", "Volumes and concentrations, amount of cyclohexane, shaking") };
        public override string[] Safety => new[] { "Chlorine and bromine are poisonous and burn the lungs and eyes. Work in a fume cupboard.", "Cyclohexane catches fire easily. Keep flames away.", "Wear gloves and goggles." };
        public override string Model => "Colours are typical ones. Real colours depend on how concentrated the solutions are. The layers separate faster here than in a real tube.";
        public override string[] DataSheet => new[] { "Cl₂ + 2e⁻ ⇌ 2Cl⁻: +1,36 V", "Br₂ + 2e⁻ ⇌ 2Br⁻: +1,07 V", "I₂ + 2e⁻ ⇌ 2I⁻: +0,54 V", "E°<sub>cell</sub> = E°<sub>reduction</sub> − E°<sub>oxidation</sub>", "In cyclohexane: chlorine almost colourless, bromine orange, iodine purple" };

        protected override void Build()
        {
            Scene.Look(0, 1.15, -0.2, 6.6, 0, 10);
            var rack = Scene.Add("RedoxRack");
            for (int i = 0; i < 3; i++)
            {
                var at = rack.Anchor("Tube" + (i + 2));
                var t = tubes[i] = new Tube { Glass = Scene.Add("RedoxTube", at.X, at.Y, at.Z) };
                t.Glass.Tap = "add";
                t.Bung = Scene.Add("RedoxBung"); t.Bung.Visible = false;
                t.Layer = Scene.Shape("FFFFFF", 0.8); t.Layer.Parent = t.Glass;
                Scene.Label(Salts[i], at.X, 0.1, -0.42, 0.16);
                beakers[i] = Scene.Add("BeakerSmall", -1.4, 0, -0.75); beakers[i].Liquid.Volume = 95; beakers[i].Liquid.Colour = Halogens[i].Water; beakers[i].Liquid.Alpha = 0.75;
            }
            bottleName = Scene.Label("", -1.4, 0.02, -1.15, 0.13);
            solvent = Scene.Add("Bottle", 1.45, 0, -0.8); Scene.Label("cyclohexane", 1.4, 0.02, -1.2, 0.13);
            pipette = Scene.Add("RedoxPipette");
            drops = Scene.Emit(new Emitter { Size = 0.028, Gravity = 20, Life = 0.35, Alpha = 1, Wander = 0.02, Speed = new V3(0, -0.5, 0) });

            halogen = Choice("halogen", "Halogen to add", Halogens.Select(h => h.Name).ToArray(), () => { foreach (var t in tubes) Clear(t); guess.Index = 0; Message = "Clean tubes with fresh halide solutions."; });
            salt = Choice("salt", "Potassium halide solution", Salts, () => { guess.Index = 0; Message = Now.Stage == Empty ? "Make your prediction." : "This tube is already used."; });
            guess = Choice("guess", "Will a different halogen form?", new[] { "Not chosen", "Yes", "No" }, () => { if (guess.Index > 0) Message = "Now add the halogen water."; });
            guess.Enabled = () => Now.Stage == Empty && !Busy;
            halogen.Enabled = salt.Enabled = () => !Busy;
            var add = Button("add", "Add the halogen water", Next, true);
            add.Text = () => Now.Stage <= Adding ? "Add the halogen water" : "Add cyclohexane and shake";
            add.Enabled = () => !Busy && (Now.Stage == Empty && guess.Index > 0 || Now.Stage == Added);
            Read("Tube", () => Salts[salt.Index] + (Now.Stage == Empty ? "" : " + " + halogen.Picked.ToLowerInvariant()));
            Read("Right predictions", () => $"{right} of {asked}");
            Table.Columns = new[] { new Column("Added"), new Column("Solution"), new Column("Mixture"), new Column("Top layer") };
            Table.Needed = 6; Table.MaxRows = 9;
            foreach (var t in tubes) Clear(t);
            Message = "Choose a halogen and a solution. Then predict what will happen.";
            Ask(); Questions.Shuffle(Random);
        }
        Sign bottleName;

        Tube Now => tubes[salt.Index];
        bool Busy => tubes.Any(t => t.Stage == Adding || t.Stage == Shaking);
        /// <summary>The halogen in the tube after any reaction.</summary>
        Halogen Free(int tube) => Halogens[Math.Max(halogen.Index, tube)];
        bool Reacts => halogen.Index < salt.Index;

        static void Clear(Tube t) { t.Stage = Empty; t.Clock = t.Drops = 0; t.Recorded = false; }

        void Next()
        {
            if (Now.Stage == Empty)
            {
                Now.Stage = Adding; asked++;
                if (Reacts == (guess.Index == 1)) right++;
                Message = "Look at the colour of the mixture.";
            }
            else { Now.Stage = Shaking; Message = "The tube is shaken. Wait for the layers to separate."; }
            Now.Clock = 0;
        }

        protected override void Tick(double dt)
        {
            time += dt;
            var free = pipette.At; bool pouring = false; string fill = Halogens[halogen.Index].Water;
            var home = halogen.Index < 0 ? free : new V3(-1.34, 0.32, -0.75);
            V3 target = home, lean = new V3(0, 0, -8);
            for (int i = 0; i < 3; i++)
            {
                var t = tubes[i]; t.Clock += dt;
                var over = t.Glass.Model.Anchors["Mouth"]; var mouth = new V3(over.X + X(i), 1.75, 0);
                double shake = 0;
                if (t.Stage == Adding)
                {
                    target = mouth; lean = V3.Zero;
                    if (t.Clock > 1.0) { pouring = true; t.Drops = Math.Min(12, t.Drops + dt * 10); drops.Colour = fill; }
                    if (t.Drops >= 12) { t.Stage = Added; t.Clock = 0; Message = "Halogen water added. Now add cyclohexane to see which halogen is in the tube."; }
                }
                else if (t.Stage == Shaking)
                {
                    // Pour for 1 s, shake for 2 s, and then let the layers separate for 1,5 s.
                    if (t.Clock < 1.9) { target = mouth; lean = V3.Zero; fill = "E8EEF0"; if (t.Clock > 0.8) { pouring = true; drops.Colour = "E8EEF0"; } }
                    else if (t.Clock < 4) shake = Math.Sin((t.Clock - 1.9) / 2.1 * Math.PI);
                    else if (t.Clock > 5.6) { t.Stage = Done; Message = "Two layers have formed. Record the colours."; }
                }
                Draw(t, i, shake);
            }
            pipette.At = V3.Lerp(target, pipette.At, Math.Exp(-7 * dt)); pipette.Turn = lean;
            pipette["Fill"].Colour = fill;
            drops.At = pipette.At; drops.Rate = pouring ? 26 : 0; drops.Floor = 0.7;
            for (int i = 0; i < 3; i++) beakers[i].Visible = i == halogen.Index;
            bottleName.Text = halogen.Picked.ToLowerInvariant();
        }
        double X(int tube) => (tube - 1) * 0.62;

        void Draw(Tube t, int i, double shake)
        {
            var g = t.Glass; var free = Free(i); var added = Halogens[halogen.Index];
            double mixed = t.Drops / 12;
            double upper = t.Stage == Shaking ? Math.Min(14, Math.Max(0, t.Clock - 0.8) * 13) : t.Stage == Done ? 14 : 0;
            double split = t.Stage == Done ? 1 : t.Stage == Shaking ? Math.Min(1, Math.Max(0, (t.Clock - 4) / 1.5)) : 0;
            bool cloudy = t.Stage == Shaking && t.Clock > 1.9 && split < 0.15;
            // The colour changes as the drops mix in.
            string water = Mix("DCECF4", mixed < 1 ? Mix(added.Mixed, free.Mixed, mixed) : free.Mixed, Math.Min(1, mixed * 1.6));
            g.Liquid.Volume = 16 + t.Drops + (cloudy ? upper : 0);
            g.Liquid.Colour = cloudy ? Mix(free.Mixed, free.Layer, 0.55) : Mix(water, free.Faded, split);
            g.Liquid.Alpha = cloudy ? 0.92 : 0.5 + 0.25 * Math.Min(1, mixed) * (1 - split * 0.6);
            double low = g.Model.LevelFor(16 + t.Drops) + 0.004, high = g.Model.LevelFor(16 + t.Drops + Math.Max(0.1, upper));
            t.Layer.Visible = upper > 0.3 && !cloudy;
            if (t.Layer.Visible && Math.Abs(high - layerTop[i]) > 0.004) { t.Layer.Spin(new[] { (0.0, low), (0.122, low), (0.122, high), (0.0, high) }, 24); layerTop[i] = high; }
            t.Layer.Colour = t.Stage == Shaking && t.Clock < 4 ? "E4ECEF" : free.Layer;
            t.Layer.Alpha = free.Symbol == "Cl" ? 0.6 : 0.88;
            var foot = new V3(X(i), 0.1, 0);
            g.At = foot + new V3(0.02 * shake * Math.Sin(time * 40), 0.9 * shake + 0.05 * shake * Math.Sin(time * 34), 0); g.Turn = new V3(0, 0, shake * 14 * Math.Sin(time * 34));
            t.Bung.Visible = t.Stage == Shaking && t.Clock > 1.9 && t.Clock < 4.3; t.Bung.At = g.Place(new V3(0, 1.43, 0)); t.Bung.Turn = g.Turn;
        }
        readonly double[] layerTop = new double[3];

        protected override Cell[] Measure()
        {
            var t = Now;
            if (t.Stage < Added) { Message = "Predict first, and then add the halogen water."; return null; }
            if (t.Stage < Done) { Message = "Add cyclohexane and wait for the two layers."; return null; }
            string name = halogen.Picked, solution = salt.Picked;
            if (Table.Rows.Any(r => r[0].Text == name && r[1].Text == solution)) { Message = "You have already recorded this pair."; return null; }
            Message = Reacts == (guess.Index == 1) ? "Your prediction was right. Choose the next pair." : "That was not what you predicted. Look for a pattern before the next one.";
            return new Cell[] { name, solution, Free(salt.Index).MixedName, Free(salt.Index).LayerName };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The top layer", Marks = 1, Ask = "Chlorine water is added to potassium iodide and shaken with cyclohexane. The top layer turns purple. Which substance is purple?",
                Options = new[] { "Iodine, I₂", "Iodide ions, I⁻", "Chlorine, Cl₂", "Potassium chloride, KCl" }, Right = 0, Why = "Iodide ions are colourless and stay in the water. Iodine molecules formed, and they dissolve in cyclohexane with a purple colour."
            });
            Questions.Add(new Question
            {
                Concept = "Order of the halogens", Marks = 2, Ask = "Use your results. Which order goes from the strongest to the weakest oxidising agent?",
                Options = new[] { "Cl₂, Br₂, I₂", "I₂, Br₂, Cl₂", "Br₂, Cl₂, I₂" }, Right = 0,
                Why = "Chlorine oxidises both Br⁻ and I⁻. Bromine oxidises only I⁻. Iodine oxidises neither. This matches their reduction potentials.",
                Slips = { new Slip { Option = 1, Code = "series-reversed", Help = "The strongest oxidising agent changed the most solutions. Which one was it?" }, new Slip { Option = 2, Code = "chlorine-bromine-swapped", Help = "Did bromine water change potassium chloride?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Net ionic equation", Marks = 2, Ask = "Choose the balanced net ionic equation for bromine water in potassium iodide solution.",
                Options = new[] { "Br₂ + 2I⁻ → 2Br⁻ + I₂", "Br₂ + I⁻ → Br⁻ + I₂", "2Br⁻ + I₂ → Br₂ + 2I⁻", "Br₂ + 2K⁺ → 2KBr" }, Right = 0,
                Why = "Each bromine molecule takes two electrons, one from each of two iodide ions.",
                Slips = { new Slip { Option = 1, Code = "not-balanced", Help = "Count the iodine atoms and the charges on each side." }, new Slip { Option = 2, Code = "reaction-reversed", Help = "Which halogen did you add, and which one coloured the top layer?" }, new Slip { Option = 3, Code = "spectator-ion", Help = "K⁺ does not change. Leave it out of a net ionic equation." } }
            });
            Questions.Add(new Question
            {
                Concept = "The reducing agent", Marks = 2, Ask = "Which substance is the reducing agent when chlorine water reacts with potassium bromide?",
                Options = new[] { "Br⁻", "Cl₂", "K⁺", "Br₂" }, Right = 0, Why = "The reducing agent gives electrons and is oxidised: 2Br⁻ → Br₂ + 2e⁻.",
                Slips = { new Slip { Option = 1, Code = "agents-swapped", Help = "Chlorine takes electrons. So which kind of agent is it?" }, new Slip { Option = 3, Code = "product-as-agent", Help = "Br₂ is a product. Which reactant does it come from?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Is the reaction spontaneous?", Marks = 3, Unit = "V", Within = 0, WithinAmount = 0.011, Ask = "Calculate E°<sub>cell</sub> for the reaction of chlorine with iodide ions.",
                Answer = () => 0.82,
                Slips = { new Slip { Code = "added-potentials", Value = () => 1.90, Help = "Subtract. The iodide half-reaction is the oxidation." }, new Slip { Code = "sign-reversed", Value = () => -0.82, Help = "Which substance is reduced? Its potential comes first." }, new Slip { Code = "used-bromine", Value = () => 0.29, Help = "That uses bromine. The question is about iodide ions." } },
                Working = () => new[] { "E°<sub>cell</sub> = E°<sub>reduction</sub> − E°<sub>oxidation</sub>", "= 1,36 − 0,54", "= +0,82 V. It is positive, so the reaction is spontaneous." }
            });
            Questions.Add(new Question
            {
                Concept = "Control tubes", Marks = 1, Ask = "Why is it useful to add chlorine water to potassium chloride as well?",
                Options = new[] { "It shows the colours when no reaction takes place", "It makes the chlorine stronger", "It removes the chloride ions" }, Right = 0,
                Why = "This tube is a control. Without it you can't tell a new halogen's colour from the colour of the chlorine water."
            });
        }
    }
}
