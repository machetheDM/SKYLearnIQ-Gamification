using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The formal test for unsaturated hydrocarbons, with bromine water and potassium permanganate, in the dark and in bright light.
    /// C₆H₁₂ + Br₂ → C₆H₁₂Br₂ is fast. C₆H₁₄ + Br₂ → C₆H₁₃Br + HBr needs light and takes minutes.
    /// </summary>
    public class AlkaneAlkeneBromine : OrganicExperiment
    {
        const double Pace = 10;             // seconds of laboratory time for each real second
        const double Water = 7, Oil = 4.5;  // cm³ in each tube: the watery layer and the hydrocarbon on top

        class Tube
        {
            public Prop Glass; public Shape Top; public Sign Tag;
            public int Sample = -1, Reagent; public bool Lamp;
            public double Time, Colour = 1, Mixed; public bool Recorded;
        }
        readonly List<Tube> tubes = new List<Tube>();
        Tube now;                       // the tube being watched, or null
        bool alkene;                    // whether liquid X is an alkene
        double shake, boxY, drip;
        bool looking;

        LabChoice sample, reagent, light;
        Prop rack, box, lamp, dropper; Emitter drops; readonly Prop[] bottles = new Prop[5];

        public override string Id => "alkane-alkene-bromine";
        public override string Title => "Test alkanes and alkenes with bromine water";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Compare how fast an alkane and an alkene react with bromine water and with potassium permanganate, and use this to identify an unknown liquid.";
        public override string[] Method => new[]
        {
            "Choose hexane or hex-1-ene. Choose bromine water, and choose the dark or bright light.",
            "Mix a new tube. It is shaken for you. Watch the colour and the time.",
            "In the dark, lift the box to look. Close it again quickly.",
            "Record the colour. Take the next tube, and change only one thing.",
            "Test some tubes with potassium permanganate too.",
            "Test liquid X. Decide if it is an alkane or an alkene."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The hydrocarbon, and light or dark"), ("Dependent", "Time for the colour to disappear"),
            ("Controlled", "Volumes, concentration of the bromine water, temperature, shaking")
        };
        public override string[] Safety => new[]
        {
            "Hexane and hexene catch fire easily. Put out all flames.",
            "Bromine water harms the skin and lungs. Wear goggles and gloves, and work in a fume cupboard.",
            "Permanganate stains skin and cloth. Acidified permanganate also burns."
        };
        public override string Model => $"One second here is {Num(Pace)} seconds in the laboratory. The lamp is as bright as strong sunlight. With bromine water, some of the hexene also reacts with water, but the test looks the same.";
        public override string[] DataSheet => new[] { "Hexane C₆H₁₄, hex-1-ene C₆H₁₂", "Bromine water is orange-brown. Potassium permanganate, KMnO₄, is purple.", "M(C) = 12, M(H) = 1 g·mol⁻¹" };

        protected override void Build()
        {
            alkene = Random.Next(2) == 0;
            Scene.Look(-0.25, 1.3, 0, 10.2, 0, 10);
            rack = Scene.Add("TubeRack");
            for (int i = 0; i < 6; i++)
            {
                var g = Scene.Add("TestTube"); g.At = rack.Anchor("Tube" + (i + 1)); g.Visible = false;
                var tag = Scene.Label("", g.At.X, i % 2 == 0 ? 1.84 : 2.17, 0, 0.115); tag.Visible = false;
                tubes.Add(new Tube { Glass = g, Top = Column(0.079, Clear, 0.7), Tag = tag });
            }
            bottles[0] = Bottle("Hexane", -3.15, 0, 0.14, "sample"); bottles[1] = Bottle("Hex-1-ene", -2.5, -0.1, 0.108, "sample"); bottles[2] = Bottle("Liquid X", -1.87, 0, 0.13, "sample");
            bottles[3] = Bottle("Bromine\nwater", 1.95, -0.1, 0.125, "reagent"); bottles[4] = Bottle("KMnO₄", 2.6, 0, 0.15, "reagent");
            foreach (var b in bottles) b.Scale = 0.82;
            lamp = Scene.Add("SunLamp", 2.55, 0, 1.0, -22); lamp.Tap = "light";
            box = Scene.Add("DarkBox"); box.Tap = "look"; box.Visible = false; boxY = 3;
            dropper = Scene.Add("TeatPipette"); dropper.Visible = false;
            drops = Scene.Emit(new Emitter { Size = 0.035, Gravity = 9, Life = 0.6, Alpha = 1 });

            sample = Choice("sample", "Hydrocarbon", new[] { "Hexane", "Hex-1-ene", "Liquid X" }); sample.Enabled = () => now == null;
            reagent = Choice("reagent", "Add", new[] { "Bromine water", "KMnO₄ with acid", "KMnO₄, neutral" }); reagent.Enabled = () => now == null;
            light = Choice("light", "Light", new[] { "Bright light", "Dark" }); light.Enabled = () => now == null;
            Button("mix", "Mix a new tube", Mix, true).Visible = () => now == null;
            var look = Button("look", "Lift the box and look", () => { looking = !looking; Message = looking ? "Light can now reach the tube. Look quickly." : "The tube is in the dark again."; });
            look.Visible = () => now != null && !now.Lamp; look.Text = () => looking ? "Put the box back" : "Lift the box and look";
            Button("next", "Take the next tube", Next).Visible = () => now != null;
            Read("Time since mixing", () => now == null ? "–" : Clock(now.Time));
            Read("Colour in the tube", () => now == null ? "–" : now.Lamp || looking ? Words(now) : "Hidden");
            Table.Columns = new[] { new Column("Liquid"), new Column("Added"), new Column("Light"), new Column("Time", "s", 0), new Column("Colour then") };
            Table.Needed = 4; Table.MaxRows = 10;
            Message = "Choose what goes into the first tube.";
            Questions_();
        }

        void Mix()
        {
            now = tubes.FirstOrDefault(t => t.Sample < 0);
            if (now == null) { foreach (var t in tubes) { t.Sample = -1; t.Glass.Visible = t.Tag.Visible = false; } now = tubes[0]; }
            now.Sample = sample.Index; now.Reagent = reagent.Index; now.Lamp = light.Index == 0; now.Time = now.Mixed = 0; now.Colour = 1; now.Recorded = false;
            now.Glass.Visible = now.Tag.Visible = true; now.Tag.Text = sample.Picked + "\n" + (now.Lamp ? "light" : "dark");
            looking = false; shake = 1.6; drip = 0.7;
            Message = now.Lamp ? "The tube is shaken in bright light. Watch the colour." : "The tube is shaken and covered at once.";
        }

        void Next() { now = null; looking = false; Message = "Choose what goes into the next tube. Change only one thing."; }

        bool Unsaturated(Tube t) => t.Sample == 1 || (t.Sample == 2 && alkene);
        /// <summary>How fast the colour goes, per second. An alkane reacts only with bromine, and only in light.</summary>
        double Rate(Tube t) => Unsaturated(t) ? (t.Reagent == 0 ? 1.1 : 0.35) * (t.Sample == 2 ? 0.8 : 1) : t.Reagent == 0 && (t.Lamp || looking) ? Math.Log(2) / (t.Sample == 2 ? 62 : 50) / (t.Lamp ? 1 : 8) : 0.00001;

        static string Words(Tube t)
        {
            if (t.Mixed < 1) return "Mixing";
            if (t.Reagent == 0) return t.Colour > 0.7 ? "Orange-brown" : t.Colour > 0.3 ? "Lighter orange" : t.Colour > 0.05 ? "Pale yellow" : "Colourless";
            return t.Colour > 0.7 ? "Purple" : t.Colour > 0.05 ? (t.Reagent == 1 ? "Pale pink" : "Red-brown") : t.Reagent == 1 ? "Colourless" : "Brown solid";
        }

        protected override void Tick(double dt)
        {
            shake = Math.Max(0, shake - dt); drip = Math.Max(0, drip - dt);
            if (now != null)
            {
                now.Mixed = Math.Min(1, now.Mixed + dt / 1.5); now.Time += dt * Pace;
                now.Colour *= Math.Exp(-Rate(now) * dt * Pace * (now.Mixed < 1 ? 0.4 : 1));
                now.Glass.Turn = new V3(0, 0, shake > 0 ? 9 * Math.Sin(shake * 30) * Math.Min(1, shake) : 0);
            }
            foreach (var t in tubes)
            {
                t.Top.Visible = t.Sample >= 0; if (t.Sample < 0) continue;
                // Bromine moves into the hydrocarbon layer when it is shaken. Permanganate stays in the water.
                double m = Smooth(t.Mixed), c = Math.Pow(t.Colour, 0.6);
                t.Glass.Liquid.Volume = Water; t.Glass.Liquid.Alpha = 0.8;
                if (t.Reagent == 0) { t.Glass.Liquid.Colour = Mix(Clear, Bromine, c * (1 - 0.7 * m)); t.Top.Colour = Mix("EEF3F4", "C2480A", c * m); t.Top.Alpha = 0.7 + 0.28 * c * m; }
                else { t.Glass.Liquid.Colour = Mix(t.Reagent == 1 ? "F1EEF3" : "7A4520", "7E1FA0", c); t.Top.Colour = "EEF3F4"; t.Glass.Liquid.Alpha = 0.75 + 0.22 * c; if (t.Reagent == 2) t.Glass.Liquid.Alpha = 0.95; }
                t.Top.At = t.Glass.Surface; t.Top.Turn = t.Glass.Turn; t.Top.Scale = new V3(1, Oil / 21.6, 1);
            }
            bool dark = now != null && !now.Lamp, lit = now == null ? light.Index == 0 : now.Lamp;
            boxY = Ease(boxY, dark && !looking && shake < 0.6 ? 0 : 2.1, 6, dt);
            box.Visible = dark && boxY < 1.95; foreach (var t in tubes) t.Tag.Visible = t.Sample >= 0 && !(box.Visible && boxY < 1.7); box.At = new V3(0, 0.02 + boxY, 0);
            lamp["Beam"].Visible = lit; lamp["Bulb"].Glow = lit ? 1 : 0;
            dropper.Visible = drip > 0 && now != null;
            if (now != null) { dropper.At = now.Glass.At + V3.Up * 1.6; drops.At = dropper.At; drops.Colour = now.Reagent == 0 ? Bromine : "7E1FA0"; }
            drops.Rate = drip > 0.2 ? 9 : 0;
            foreach (var (b, on) in bottles.Select((b, i) => (b, i < 3 ? sample.Index == i : i == 3 ? reagent.Index == 0 : reagent.Index > 0))) b["Label"].Colour = on ? "FDE68A" : "F4F4EE";
        }

        protected override Cell[] Measure()
        {
            if (now == null) { Message = "Mix a tube first."; return null; }
            if (now.Recorded) { Message = "This tube is already in the table. Take the next tube."; return null; }
            if (now.Mixed < 1) { Message = "Wait until the tube is mixed."; return null; }
            if (!now.Lamp && !looking) { Message = "You can't see the colour. Lift the box first."; return null; }
            now.Recorded = true;
            Message = now.Colour > 0.7 && now.Time < 200 ? "Recorded. Did you wait long enough to be sure?" : "Recorded. Take the next tube.";
            return new Cell[] { sample.Options[now.Sample], reagent.Options[now.Reagent], now.Lamp ? "Bright" : "Dark", Math.Round(now.Time), Words(now) };
        }

        void Questions_()
        {
            Ask("Addition", 1, "What type of reaction takes place between hex-1-ene and bromine?", "The double bond opens, and one bromine atom joins to each of its two carbon atoms. Nothing leaves the molecule.",
                "Addition", ("Substitution", "", ""), ("Elimination", "", ""), ("Hydrolysis", "", ""));
            Ask("Substitution", 2, "Hexane reacts slowly with bromine in bright light. Which products form?", "A bromine atom takes the place of a hydrogen atom, and the hydrogen leaves as HBr. This is substitution.",
                "C₆H₁₃Br and HBr", ("C₆H₁₂Br₂ only", "addition-to-alkane", "Hexane has no double bond, so nothing can simply add to it."), ("C₆H₁₃Br and H₂", "wrong-side-product", "Br₂ has two atoms. One replaces a hydrogen. Where does the other one go?"));
            Ask("Name of the product", 2, "Name the product when bromine, Br₂, adds to hex-1-ene.", "The double bond was between carbon 1 and carbon 2, so the bromine atoms are there. The double bond is gone.",
                "1,2-dibromohexane", ("1,2-dibromohexene", "double-bond-kept", "What happens to the double bond during addition?"), ("1-bromohexane", "one-atom-added", "How many bromine atoms are there in Br₂?"), ("1,6-dibromohexane", "wrong-carbons", "The atoms add where the double bond was."));
            Ask("Role of light", 2, "Why must light shine on the mixture before hexane reacts with bromine?", "Light gives the energy that splits Br₂ into bromine atoms. These atoms are very reactive.",
                "Light gives the energy to break the Br–Br bond", ("Light is a catalyst that hexane uses up", "light-as-catalyst", "A catalyst is a substance, and it is not used up. What does light carry?"), ("Light makes the double bond open", "no-double-bond", "Look at the structure of hexane. Does it have a double bond?"));
            Ask("Unknown liquid", 2, "Use your results. What is liquid X?", alkene ? "X takes the colour away within seconds, even in the dark. Only the alkene does that." : "X keeps the colour in the dark and loses it only slowly in bright light, like hexane.",
                alkene ? "An alkene" : "An alkane", (alkene ? "An alkane" : "An alkene", "unknown-swapped", "Compare X with hexane and hex-1-ene under the same conditions."), ("It is impossible to tell", "no-conclusion", "Test X in the dark, and compare it with your other tubes."));
            int h = alkene ? 14 : 16;
            Questions.Add(new Question
            {
                Concept = "General formula", Marks = 3, Unit = "g·mol⁻¹", Within = 0, WithinAmount = 0.05, Ask = "A molecule of liquid X has 7 carbon atoms and no ring. Use your conclusion to calculate the molar mass of X.",
                Answer = () => 84 + h,
                Slips = { new Slip { Code = "wrong-series", Value = () => 84 + 30 - h, Help = "Which general formula fits your conclusion about X: CₙH₂ₙ or CₙH₂ₙ₊₂?" }, new Slip { Code = "hydrogen-forgotten", Value = () => 84, Help = "Add the mass of the hydrogen atoms." } },
                Working = () => new[] { alkene ? "Alkene: C<sub>n</sub>H<sub>2n</sub> with n = 7 is C₇H₁₄" : "Alkane: C<sub>n</sub>H<sub>2n+2</sub> with n = 7 is C₇H₁₆", $"M = 7(12) + {h}(1) = {84 + h} g·mol⁻¹" }
            });
        }
    }
}
