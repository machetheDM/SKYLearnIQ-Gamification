using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The formal experiment on esters. Acid + alcohol ⇌ ester + water, with concentrated sulphuric acid as the catalyst.
    /// The mixture gets close to equilibrium in about ten minutes at 60 °C, and hardly reacts without the catalyst.
    /// </summary>
    public class EsterPreparation : OrganicExperiment
    {
        const double Pace = 20;                 // seconds of laboratory time for each real second
        const double Limit = 0.66;              // the most ester at equilibrium from equal amounts (K is about 4)
        static readonly string[] alcohols = { "Methanol", "Ethanol", "Pentan-1-ol", "Octan-1-ol" }, acids = { "Ethanoic acid", "Butanoic acid" };
        static readonly int[] alcoholC = { 1, 2, 5, 8 }, acidC = { 2, 4 };
        static readonly double[] boils = { 65, 78, 138, 195 };
        // Rows are acids and columns are alcohols.
        static readonly string[,] smells =
        {
            { "Sweet, like glue", "Nail varnish remover", "Ripe bananas", "Oranges" },
            { "Apples", "Pineapple", "Apricots", "Parsnips" }
        };

        enum Stage { Choose, Mixed, Poured, Smelt }
        Stage stage;
        bool catalyst, recorded;
        double temperature, bath, hottest, minutes, ester, left;       // °C, °C, °C, min, and fractions of 1
        double pour, drip, flash, waft, clock;

        LabChoice alcohol, acid, warm;
        LabSlider plate;
        Prop tube, stand, hot, beaker, thermometer, burner, pipette, soda, sulphuric;
        Emitter drops, stream, fizz, smell, fire, bubbles;
        Shape layer;
        MoleculeModel model; Sign modelName;

        public override string Id => "esters";
        public override string Title => "Make esters and smell them";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Prepare different esters from alcohols and carboxylic acids, and identify them by their smells.";
        public override string[] Method => new[]
        {
            "Choose an alcohol and a carboxylic acid. Mix a little of each in a boiling tube.",
            "Add 4 drops of concentrated sulphuric acid.",
            "Warm the tube in a hot water bath for 5 to 10 minutes.",
            "Pour the mixture into sodium carbonate solution. It neutralises the acid that is left.",
            "Smell it by wafting the vapour towards your nose. Record what you notice.",
            "Make at least three different esters. Find out what happens without the sulphuric acid."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The alcohol and the carboxylic acid"), ("Dependent", "The smell of the product"),
            ("Controlled", "Volumes, drops of sulphuric acid, temperature and time of warming")
        };
        public override string[] Safety => new[]
        {
            "Alcohols burn easily. Never warm them over a flame. Heat the water first, and put out all flames.",
            "Concentrated sulphuric acid burns skin and cloth. Your teacher adds it, with gloves and goggles.",
            "Methanol is poisonous. Work with good ventilation, and don't let it touch your skin.",
            "Never sniff from a tube. Waft the vapour with your hand."
        };
        public override string Model => $"One second here is {Num(Pace)} seconds in the laboratory. Smells are described in words, and people don't all describe them in the same way. The real reaction is a little faster with some alcohols than with others.";
        public override string[] DataSheet => new[] { "carboxylic acid(l) + alcohol(l) ⇌ ester(l) + water(l)", "The alcohol gives the first part of the name (-yl). The acid gives the second part (-oate).", "M(C) = 12, M(H) = 1, M(O) = 16 g·mol⁻¹", "n = m / M" };

        Molecule Product => Molecule.Ester(acidC[acid.Index], alcoholC[alcohol.Index]);
        double Share => ester / Limit;      // how close the reaction came to the most ester it can give

        protected override void Build()
        {
            Scene.Look(-0.15, 1.85, 0, 9.9, 5, 9);
            stand = Scene.Add("SideStand");
            hot = Scene.Add("WarmPlate"); hot.Tap = "plate";
            beaker = Scene.Add("BeakerLarge", 0, 0.4, 0); beaker.Liquid.Volume = 430; beaker.Liquid.Colour = "CFE8F5"; beaker.Liquid.Alpha = 0.4; beaker.Tap = "plate";
            thermometer = Scene.Add("Thermometer", 0.3, 0.6, 0.1); thermometer.Turn = new V3(0, 0, -5); thermometer.Scale = 0.75;
            burner = Scene.Add("Burner"); burner.Visible = false;
            tube = Scene.Add("BoilingTube"); tube.Tap = "drops";
            var a = Bottle("Alcohol", -3.0, -0.55, 0.17, "alcohol"); var b = Bottle("Acid", -2.24, -0.55, 0.17, "acid");
            alcoholSign = Scene.Signs.First(s => s.Parent == a); acidSign = Scene.Signs.First(s => s.Parent == b);
            sulphuric = Scene.Add("Dropper", 1.2, 0, -0.55); sulphuric.Tap = "drops"; Scene.Label("Conc. H₂SO₄", 1.2, 1.38, -0.55, 0.15);
            soda = Scene.Add("Beaker", 2.35, 0, -0.1); soda.Tap = "pour"; soda.Liquid.Volume = 120; soda.Liquid.Colour = Clear; Scene.Label("Na₂CO₃ solution", 2.35, -0.12, -0.75, 0.15);
            pipette = Scene.Add("TeatPipette"); pipette.Visible = false;
            layer = Column(0.335, "F3E2A0", 0.7);
            drops = Scene.Emit(new Emitter { Size = 0.035, Colour = "E8EEF2", Gravity = 9, Life = 0.7, Alpha = 0.95 });
            stream = Scene.Emit(new Emitter { Size = 0.05, Colour = "E6EDF0", Gravity = 12, Life = 0.55, Alpha = 0.9 });
            fizz = Scene.Emit(new Emitter { Size = 0.03, Colour = "FFFFFF", Speed = new V3(0, 0.6, 0), Spread = 0.28, Life = 1 });
            smell = Scene.Emit(new Emitter { Size = 0.03, Grow = 0.018, Speed = new V3(-0.15, 0.5, -0.5), Wander = 0.28, Spread = 0.22, Life = 2.4, Alpha = 0.5 });
            fire = Scene.Emit(new Emitter { Size = 0.12, Colour = "FB923C", Speed = new V3(0, 1.7, 0), Wander = 0.35, Spread = 0.08, Life = 0.6, Alpha = 0.9, Bright = true });
            bubbles = Scene.Emit(new Emitter { Size = 0.022, Colour = "FFFFFF", Speed = new V3(0, 0.5, 0), Spread = 0.07, Life = 1.2, Alpha = 0.8 });
            model = new MoleculeModel(Scene, 0.24); modelName = Scene.Label("", 1.75, 2.5, 0, 0.17);

            bool At(params Stage[] s) => s.Contains(stage) && flash <= 0;
            alcohol = Choice("alcohol", "Alcohol", alcohols); alcohol.Visible = () => At(Stage.Choose);
            acid = Choice("acid", "Carboxylic acid", acids); acid.Visible = () => At(Stage.Choose);
            Button("mix", "Mix them in the tube", Mix, true).Visible = () => At(Stage.Choose);
            var d = Button("drops", "Add 4 drops of concentrated H₂SO₄", () => { catalyst = true; drip = 1.6; Message = "The sulphuric acid is mixed in. Now warm the tube."; }, true); d.Visible = () => At(Stage.Mixed); d.Enabled = () => !catalyst;
            warm = Choice("warm", "Warm the tube", new[] { "Not warmed", "Hot water bath", "Burner flame" }, Warm); warm.Visible = () => At(Stage.Mixed);
            plate = Slider("plate", "Water bath", 20, 90, 5, 60, "°C"); plate.Visible = () => At(Stage.Mixed) && warm.Index != 2;
            var p = Button("pour", "Pour into sodium carbonate solution", () => { stage = Stage.Poured; pour = 0.001; Message = "The left-over acid is neutralised and gives off carbon dioxide."; }); p.Visible = () => At(Stage.Mixed); p.Enabled = () => minutes > 0.4; p.Main = false;
            Button("smell", "Waft and smell", Smell, true).Visible = () => At(Stage.Poured, Stage.Smelt) && pour >= 1;
            Button("fresh", "Start with a clean tube", Fresh).Visible = () => At(Stage.Poured, Stage.Smelt) && pour >= 1;
            Read("Mixture", () => stage == Stage.Choose ? "None" : Num(temperature, 0) + " °C");
            Read("Time since mixing", () => Num(minutes, 1) + " min");
            Table.Columns = new[] { new Column("Reactants"), new Column("H₂SO₄"), new Column("Highest temperature", "°C", 0), new Column("Time", "min", 0), new Column("Smell") };
            Table.Needed = 3; Table.MaxRows = 8;
            bath = 60;
            Fresh();
            Message = "Choose an alcohol and an acid, and mix them.";
            Questions_();
        }
        Sign alcoholSign, acidSign;

        void Mix()
        {
            stage = Stage.Mixed; minutes = ester = 0; left = 1; temperature = hottest = 22; catalyst = false; recorded = false; warm.Index = 0;
            Message = $"{alcohols[alcohol.Index]} and {acids[acid.Index].ToLowerInvariant()} are in the tube. What does the reaction still need?";
        }

        void Fresh()
        {
            stage = Stage.Choose; pour = 0; waft = 0; ester = 0; minutes = 0; temperature = 22; catalyst = false; warm.Index = 0;
            model.Visible = false; modelName.Text = "";
            Message = "The tube and beaker are clean. Choose the next pair.";
        }

        void Warm()
        {
            if (warm.Index == 2) Message = "The burner is lit under the tube.";
            else if (warm.Index == 1) Message = "The tube stands in hot water. Watch the time.";
        }

        void Smell()
        {
            stage = Stage.Smelt; waft = 2.5;
            string s = smells[acid.Index, alcohol.Index].ToLowerInvariant();
            if (Share >= 0.5) { var m = Product; Message = $"You waft the vapour towards your nose. It has a strong smell: {s}. You made {m.Name}."; model.Show(m); model.Visible = true; modelSize = Math.Min(1, 1.4 / (0.24 * m.Atoms.Max(a => Math.Abs(a.at.X)))); modelName.Text = m.Name + "\n" + (m.Condensed.Length > 22 ? m.Condensed.Replace("COO", "COO\n") : m.Condensed); }
            else if (Share >= 0.12) Message = $"There is a very faint smell: {s}. Most of the alcohol and acid did not react.";
            else Message = "You smell only the alcohol. Almost no ester formed.";
        }

        protected override void Tick(double dt)
        {
            clock += dt; bath = Ease(bath, plate.Value, 0.6, dt);
            if (flash > 0) { flash -= dt; if (flash <= 0) { Fresh(); Message = "The alcohol vapour caught fire! Your teacher covered the tube to put it out. Use a hot water bath, not a flame."; } }
            if (stage == Stage.Mixed && flash <= 0)
            {
                double target = warm.Index == 1 ? bath : warm.Index == 2 ? 120 : 22, m = dt * Pace / 60, top = boils[alcohol.Index];
                temperature = Math.Min(Ease(temperature, target, 1.1, dt), top + 1); hottest = Math.Max(hottest, temperature); minutes += m;
                if (temperature > top) { left *= Math.Exp(-0.25 * m); if (warm.Index == 1) Message = $"The {alcohols[alcohol.Index].ToLowerInvariant()} is boiling away. Use cooler water."; }
                double k = (catalyst ? 0.45 : 0.0005) * Math.Pow(2, (temperature - 60) / 9);
                ester = Limit * left - (Limit * left - ester) * Math.Exp(-k * m); ester = Math.Min(ester, Limit);
                if (warm.Index == 2 && temperature > 50) { flash = 2.2; Message = "Fire!"; }
            }
            if (pour > 0 && pour < 1) pour = Math.Min(1, pour + dt / 1.7);
            drip = Math.Max(0, drip - dt); waft = Math.Max(0, waft - dt);

            // The tube goes down into the bath, or across to the beaker to pour.
            bool flame = warm.Index == 2 && (stage == Stage.Mixed || flash > 0), inBath = warm.Index == 1 && stage == Stage.Mixed;
            lift = Ease(lift, inBath ? 0 : 1, 4, dt);
            var home = new V3(0, 0.56 + 1.5 * lift, 0);
            double go = pour <= 0 || pour >= 1 ? 0 : Math.Min(1, Math.Min(pour, 1 - pour) * 4), tip = Smooth(go);
            tube.At = V3.Lerp(home, new V3(0.85, 2.15, -0.1), tip); tube.Turn = new V3(0, 0, -105 * tip);
            stand["Clamp"].Move = new V3(0, 1.75 + 1.5 * lift, 0);
            bool full = stage == Stage.Mixed || (pour > 0 && pour < 0.3);
            tube.Liquid.Volume = full ? (9 + (catalyst ? 0.4 : 0)) * (0.6 + 0.4 * Math.Max(0.2, left)) : 0; tube.Liquid.Colour = catalyst ? "F3EBC8" : "E3EEF2"; tube.Liquid.Alpha = 0.7;
            hot.Visible = beaker.Visible = thermometer.Visible = !flame; burner.Visible = flame;
            hot["Light"].Glow = 0.9; hot["Knob"].Turn = new V3(0, 0, -(plate.Value - 20) * 3.4);
            thermometer["Thread"].Scale = new V3(1, (0.4 + 0.02 * bath) / 2.4, 1);
            bubbles.At = tube.At + V3.Up * 0.08; bubbles.Ceiling = tube.Surface.Y; bubbles.Rate = stage == Stage.Mixed && temperature > boils[alcohol.Index] - 0.5 ? 22 : 0;
            fire.At = tube.At + V3.Up * 1.5; fire.Rate = flash > 0 ? 45 : 0;
            burner["Flame"].Scale = new V3(1, 1 + 0.06 * Math.Sin(clock * 17), 1);
            pipette.Visible = drip > 0; pipette.At = tube.At + new V3(0, 1.62 + 0.1 * Math.Abs(drip - 0.8), 0); drops.At = pipette.At; drops.Rate = drip > 0.3 && drip < 1.3 ? 4 : 0; sulphuric["Cap"].Visible = drip <= 0;
            stream.At = tube.Place(new V3(0.1, 1.5, 0)); stream.Rate = pour > 0.25 && pour < 0.75 ? 60 : 0;

            bool poured = pour >= 0.5; double soak = Smooth((pour - 0.4) / 0.5);
            soda.Liquid.Volume = 120 + 9 * soak; soda.Liquid.Colour = Clear;
            // Long esters float as an oily layer. The short ones mostly dissolve.
            double oily = Share * (0.12 + 0.88 * Clamp((alcoholC[alcohol.Index] + acidC[acid.Index] - 3) / 4.0));
            layer.At = soda.Surface - V3.Up * 0.004; layer.Scale = new V3(1, 0.012 + 0.05 * oily, 1); layer.Visible = poured && oily > 0.05;
            fizz.At = soda.At + V3.Up * 0.1; fizz.Ceiling = soda.Surface.Y; fizz.Rate = poured && pour < 1 ? 60 : Math.Max(0, fizz.Rate - 25 * dt);
            smell.At = soda.At + V3.Up * 0.75; smell.Rate = waft > 0.4 ? 34 : 0; smell.Colour = Share < 0.12 ? "DCE5EA" : new[] { "D9C7F0", "BFD7F5", "F7DC5B", "FBA64A" }[alcohol.Index];
            model.Put(new V3(1.75, 3.4, 0), new V3(-10, 30 * Math.Sin(clock * 0.8), 0), modelSize);
            alcoholSign.Text = alcohols[alcohol.Index]; acidSign.Text = acids[acid.Index].Replace(" acid", "\nacid"); alcoholSign.Size = alcohol.Index > 1 ? 0.1 : 0.12; acidSign.Size = 0.13;
        }
        double lift = 1, modelSize = 1;

        protected override Cell[] Measure()
        {
            if (stage != Stage.Smelt) { Message = "Finish the test first: pour the mixture out, and then smell it."; return null; }
            if (recorded) { Message = "This tube is already in the table. Start with a clean tube."; return null; }
            recorded = true;
            string s = smells[acid.Index, alcohol.Index];
            return new Cell[] { alcohols[alcohol.Index] + " + " + acids[acid.Index].ToLowerInvariant(), catalyst ? "4 drops" : "None", Math.Round(hottest), Math.Round(minutes), Share >= 0.5 ? s : Share >= 0.12 ? "Very faint: " + s.ToLowerInvariant() : "Only the alcohol" };
        }

        void Questions_()
        {
            Ask("Catalyst", 1, "Why is concentrated sulphuric acid added?", "It is a catalyst, so the ester forms faster. It also takes up water, which helps the forward reaction.",
                "It speeds up the reaction and takes up water", ("It neutralises the alcohol", "", ""), ("It gives the ester its smell", "", ""));
            // Pairs that are not on the bench, so that the names must be worked out.
            var (a, c) = new[] { (3, 1), (4, 3), (3, 2), (2, 3), (4, 1) }[Random.Next(5)];
            string Name(int alk, int ac) => char.ToUpper(Molecule.Stem[alk][0]) + Molecule.Stem[alk].Substring(1) + "yl " + Molecule.Stem[ac] + "anoate";
            string Alcohol(int n) => Molecule.Make(Homologous.Alcohol, n).Name;
            Ask("Naming esters", 2, $"{char.ToUpper(Alcohol(a)[0]) + Alcohol(a).Substring(1)} reacts with {Molecule.Stem[c]}anoic acid. Name the ester.", $"The alcohol gives “{Molecule.Stem[a]}yl”. The acid gives “{Molecule.Stem[c]}anoate”.", Name(a, c),
                (Name(c, a), "name-swapped", "Which reactant gives the first word, ending in -yl?"), (Name(a, c + 2), "acid-carbons", "Count the carbon atoms in the acid again. The carbon of –COOH counts too."), (Name(a, c).Replace("oate", "oic acid"), "suffix", "The name of an ester does not end in “acid”."));
            Ask("Structural formula", 2, "Which is the structural formula of ethyl propanoate?", "The propanoate part has three carbon atoms, with the C=O. The ethyl part is joined to the single-bonded oxygen.",
                Molecule.Ester(3, 2).Condensed, (Molecule.Ester(2, 3).Condensed, "name-swapped", "Find the C=O. How many carbon atoms are in that part?"), (Molecule.Make(Homologous.Ketone, 5, 3).Condensed, "ketone-for-ester", "An ester has two oxygen atoms."), (Molecule.Make(Homologous.CarboxylicAcid, 5).Condensed, "acid-for-ester", "This one ends in –COOH. To which series does it belong?"));
            Ask("Equation", 2, "Ethanoic acid and ethanol are warmed with concentrated H₂SO₄. Which equation is correct?", "Water is the other product. The double arrow shows that the reaction is reversible.",
                "CH₃COOH(l) + C₂H₅OH(l) ⇌ CH₃COOC₂H₅(l) + H₂O(l)", ("CH₃COOH(l) + C₂H₅OH(l) ⇌ CH₃COOC₂H₅(l) + H₂(g)", "water-missing", "Count the oxygen atoms on both sides."), ("CH₃COOH(l) + C₂H₅OH(l) → C₄H₁₀O₃(l)", "nothing-left-out", "Is anything given off when the two molecules join?"));
            Ask("Safety", 1, "Why is a water bath used, and not a flame?", "The vapour of an alcohol can catch fire. Warm water has no flame, and it never gets hotter than 100 °C.",
                "Alcohols give off a vapour that burns easily", ("A flame makes the acid stronger", "", ""), ("The ester only forms in water", "", ""));
            double moles = 0.05 * Random.Next(2, 6), percent = 60 + Random.Next(0, 13), start = Math.Round(60 * moles, 1), got = Math.Round(88 * moles * percent / 100, 1);
            Questions.Add(new Question
            {
                Concept = "Percentage yield", Marks = 4, Unit = "%", Within = 0.015, Ask = $"{Num(start)} g of ethanoic acid (CH₃COOH) reacts with extra ethanol. The mass of pure ethyl ethanoate (CH₃COOC₂H₅) is {Num(got)} g. Calculate the percentage yield.",
                Answer = () => got / (88 * start / 60) * 100,
                Slips = { new Slip { Code = "mass-ratio", Value = () => got / start * 100, Help = "Don't compare the two masses. First find the moles of acid, and then the greatest mass of ester." }, new Slip { Code = "molar-mass", Value = () => got / (60 * start / 88) * 100, Help = "Check which molar mass you used for the acid, and which for the ester." } },
                Working = () => new[] { $"n(acid) = m / M = {Num(start)} ÷ 60 = {Num(start / 60, 3)} mol", $"n(ester) = {Num(start / 60, 3)} mol, because the ratio is 1 : 1", $"m(ester) = nM = {Num(start / 60, 3)} × 88 = {Num(88 * start / 60)} g", $"yield = {Num(got)} ÷ {Num(88 * start / 60)} × 100 = {Num(got / (88 * start / 60) * 100, 1)} %" }
            });
        }
    }
}
