using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, reactions of elements with oxygen (21 % of the Term 2 marks, see docs/natural-sciences-grade-9-plan.md). The learner burns
    /// two metals and two non-metals in oxygen, looks at the flame and the product, and tests the product in water with universal
    /// indicator: the oxide of magnesium is basic, and the oxides of the non-metals are acidic.
    /// </summary>
    public class Ns9BurnInOxygen : Experiment, IGrade9
    {
        public class Fuel { public string Name, Kind, Seen, Oxide, Words, Flame, Solid, Gas, Water; public double Ph; }
        public static readonly Fuel[] Fuels =
        {
            new Fuel { Name = "Magnesium", Kind = "metal", Seen = "A very bright white flame, and a white powder", Oxide = "magnesium oxide", Words = "basic", Flame = "FFFFFF", Solid = "CBD5E1", Gas = "FFFFFF", Water = "2F7F93", Ph = 10 },
            new Fuel { Name = "Carbon", Kind = "non-metal", Seen = "An orange glow, and a gas that we can't see", Oxide = "carbon dioxide", Words = "acidic", Flame = "FB923C", Solid = "1F2937", Gas = "", Water = "E8C43A", Ph = 5 },
            new Fuel { Name = "Sulphur", Kind = "non-metal", Seen = "A blue flame, and a gas that stings the nose", Oxide = "sulphur dioxide", Words = "acidic", Flame = "6366F1", Solid = "FACC15", Gas = "E2E8F0", Water = "E4572E", Ph = 3 },
            new Fuel { Name = "Iron wool", Kind = "metal", Seen = "Orange sparks, and a dark solid", Oxide = "iron oxide", Words = "neutral, because it does not dissolve", Flame = "FDBA74", Solid = "6B7280", Gas = "", Water = "4C9F50", Ph = 7 }
        };
        LabChoice fuel; Ns9Steps steps; Prop jar; Shape spoon, lump, powder, water; Sign name, ph, tag; Emitter flame, smoke; double low, t, burn, tested; int solved;

        public override string Id => "ns9-burn-in-oxygen";
        public override string Title => "Burn it in oxygen";
        public override string Topic => "Reactions of non-metals with oxygen";
        public override string Subject => "Matter";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Burn metals and non-metals in oxygen, name the oxides, and find out which oxides are acidic and which are basic.";
        public override string[] Method => new[] { "Choose an element. Lower it, burning, into the jar of oxygen.", "Say what you see, and name the oxide.", "Shake the oxide with water and universal indicator. Record the pH.", "Compare the metals with the non-metals." };
        public override (string, string)[] Variables => new[] { ("Independent", "The element that burns"), ("Dependent", "The pH of the water with its oxide"), ("Controlled", "The amount of water and of indicator") };
        public override string[] Safety => new[] { "Your teacher does this one, in a fume cupboard or outside. Sulphur dioxide is poisonous.", "Never look straight at burning magnesium: the light can harm your eyes." };
        public override string Model => "The pH values are typical ones. Carbon dioxide needs a long shake before the water turns yellow. Iron oxide does not dissolve, so the water stays neutral.";
        public override string[] DataSheet => new[] { "pH below 7: acidic. pH 7: neutral. pH above 7: basic", "Element + oxygen → oxide" };
        public Ns9Steps Steps => steps; public Fuel Now => Fuels[fuel.Index]; public int Solved => solved;

        protected override void Build()
        {
            jar = Scene.Add("GasJar", 0, 0, 0); jar.Scale = 2.3; water = Scene.Shape("93C5FD", 0.6); water.Spin(new[] { (0.0, 0.07), (0.4, 0.07), (0.4, 0.75), (0.0, 0.75) }, 24); spoon = Scene.Shape("64748B"); spoon.Tubes(new[] { new[] { new V3(0, 0, 0), new V3(0, 3.6, 0), new V3(0.5, 3.75, 0) } }, 0.03); lump = Scene.Shape("CBD5E1").Ball(0.15, 12); powder = Scene.Shape("F8FAFC").Boxes(new[] { Ns9Draw.Box(-0.1, 0.03, -0.05, 0.14, 0.06, 0.12), Ns9Draw.Box(0.1, 0.03, 0.05, 0.16, 0.06, 0.12), Ns9Draw.Box(0, 0.05, 0, 0.12, 0.07, 0.1) });
            name = Scene.Label("", 1.75, 2.5, 0, 0.17); tag = Scene.Label("Oxygen", -1.3, 1.6, 0, 0.17); ph = Scene.Label("", 1.5, 0.45, 0, 0.18); flame = Scene.Emit(new Emitter { Speed = new V3(0, 0.55, 0), Life = 0.5, Size = 0.11, Grow = -0.1, Spread = 0.25, Bright = true }); smoke = Scene.Emit(new Emitter { Speed = new V3(0, 0.25, 0), Life = 2.4, Size = 0.09, Grow = 0.05, Spread = 0.25, Alpha = 0.5, Ceiling = 3.0 });
            fuel = Choice("fuel", "Element", Fuels.Select(f => f.Name).ToArray(), Open); steps = new Ns9Steps(this, Random) { Open = () => low > 0, End = () => { solved++; return "Record this row, then choose another element."; } }; Button("lower", "Lower it into the oxygen", Lower, true).Visible = () => low == 0;
            Read("Element", () => Now.Name + ", a " + Now.Kind); Read("pH", () => tested > 0 ? Num(Now.Ph) : "not tested"); Table.Columns = new[] { new Column("Element"), new Column("Metal or not"), new Column("Oxide"), new Column("pH", "", 0) }; Table.Needed = 3; Table.MaxRows = 6; Open(); Ask();
        }
        void Open() { low = burn = tested = t = 0; flame.Clear(); smoke.Clear(); Message = $"Lower the burning {Ns9Draw.Low(Now.Name)} into the jar of oxygen. Watch closely."; }

        void Lower()
        {
            low = 0.001; burn = 0; var f = Now; string n = Ns9Draw.Low(f.Name); string[] oxides = Fuels.Select(x => x.Oxide).ToArray(); var test = new[] { "Acidic", "Neutral", "Basic" }; int right = f.Ph < 7 ? 0 : f.Ph > 7 ? 2 : 1;
            var water = Ns9Steps.Move("Which element of the air did it react with?", $"{(f.Name == "Iron wool" ? "iron" : n)} + oxygen → {f.Oxide}", "Oxygen", ("Nitrogen", "Most of the air is nitrogen, but here the jar is full of another gas. Read its label."), ("Water vapour", "The jar is dry. Read its label.")); water.Then = () => tested = 0.001;
            steps.Begin(new[]
            {
                Ns9Steps.Move("What did you see?", Ns9Draw.Low(f.Seen), f.Seen, Fuels.Where(x => x != f).Take(2).Select(x => (x.Seen, $"That is {Ns9Draw.Low(x.Name)}. To watch again, choose the element once more.")).ToArray()),
                Ns9Steps.Move("What is the product called?", $"the oxide is {f.Oxide}", f.Oxide, Fuels.Where(x => x != f).Take(2).Select(x => (x.Oxide, $"That forms when {Ns9Draw.Low(x.Name)} burns.")).ToArray()),
                water,
                Ns9Steps.Ordered("Look at the colour of the indicator and the pH. What is the water with this oxide?", $"it is {f.Words}: pH {Num(f.Ph)}", test, right, i => $"The pH is {Num(f.Ph)}. {(i == 0 ? "Acidic means below 7" : i == 1 ? "Neutral means exactly 7" : "Basic means above 7")}."),
            });
        }

        protected override Cell[] Measure() { if (!(low > 0 && steps.Finished)) { Message = "First burn the element and answer the steps."; return null; } if (Table.Rows.Any(r => r[0].Text == Now.Name)) { Message = "You have this one. Choose another element."; return null; } Message = "Recorded."; return new Cell[] { Now.Name, Now.Kind, Now.Oxide, Now.Ph }; }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0.15, 1.85, 0, phone ? 9.5 : 8.6, 10, 8); var f = Now; t += dt; if (low > 0) { low = Math.Min(1, low + dt * 0.9); burn += dt; } if (tested > 0) tested = Math.Min(1, tested + dt * 0.7);
            double y = 3.0 - 1.7 * low * low * (3 - 2 * low); bool up = tested > 0; if (up) y += 2.2 * tested; spoon.At = new V3(0, y, 0); lump.At = new V3(0, y + 0.02, 0); bool fire = !up && burn < 9; lump.Colour = burn > 6 ? f.Name == "Magnesium" ? "F8FAFC" : f.Name == "Iron wool" ? "3F3F46" : f.Solid : f.Solid; lump.Visible = burn < 7 || f.Gas == "" && f.Name != "Carbon" || f.Name == "Magnesium"; lump.Scale = V3.One * (f.Name == "Iron wool" || f.Name == "Magnesium" ? 1 : Math.Max(0.35, 1 - burn * 0.09));
            bool inside = low > 0.6; flame.At = new V3(0, y + 0.1, 0); flame.Colour = f.Flame; flame.Rate = fire ? inside ? 60 : 14 : 0; flame.Size = inside ? f.Name == "Magnesium" ? 0.2 : 0.13 : 0.07; flame.Gravity = f.Name == "Iron wool" && inside ? 1.6 : 0; flame.Spread = f.Name == "Iron wool" && inside ? 0.9 : 0.25; flame.Floor = 0.1; smoke.At = new V3(0, y + 0.2, 0); smoke.Colour = f.Gas == "" ? "FFFFFF" : f.Gas; smoke.Rate = fire && inside && f.Gas != "" ? 14 : 0;
            powder.Visible = burn > 5 && (f.Name == "Magnesium" || f.Name == "Iron wool") && !(up && f.Name == "Magnesium" && tested > 0.8); powder.Colour = f.Name == "Iron wool" ? "3F3F46" : "F8FAFC"; powder.At = new V3(0, 0.1, 0); water.Visible = up; water.Scale = new V3(1, Math.Max(0.1, tested), 1); water.Colour = tested > 0.85 ? f.Water : "4C9F50"; ph.Visible = tested > 0.85; ph.Text = "pH " + Num(f.Ph); name.Text = low == 0 ? "Burning " + Ns9Draw.Low(f.Name) : steps.Done > 1 ? char.ToUpper(f.Oxide[0]) + f.Oxide.Substring(1) : f.Name; tag.Text = up ? "Water with\nindicator" : "Oxygen"; tag.At = new V3(-1.35, up ? 0.5 : 1.6, 0);
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("Oxides", 4, "Complete the table.", "Magnesium oxide is basic. The oxides of carbon and sulphur are acidic.", new[] { "Element", "Oxide", "In water" }, new[] { "Magnesium | [0] | [1]", "Sulphur | [2] | [3]" }, Ns9Ask.Gap("The metal keeps its name.", "Magnesium oxide", "Magnesium dioxide", "Manganese oxide"), Ns9Ask.Gap("Its pH was about 10.", "Basic", "Acidic", "Neutral"), Ns9Ask.Gap("Sulphur joins with two oxygen atoms.", "Sulphur dioxide", "Sodium oxide", "Sulphuric acid"), Ns9Ask.Gap("Its pH was about 3.", "Acidic", "Basic", "Neutral")));
            Questions.Add(Ns9Ask.Pick("Acidic or basic", 2, "Which conclusion fits your results?", "Oxides of non-metals are acidic; oxides of metals that dissolve are basic.", "The oxides of the non-metals make water acidic, and magnesium oxide makes it basic", ("All oxides make water acidic", "all", "Look at the pH of magnesium oxide."), ("The oxides of the metals make water acidic", "turned", "Compare magnesium with sulphur in your table."), ("Oxides don't change the pH of water", "none", "Only iron oxide left the water neutral.")));
            Questions.Add(Ns9Ask.Pick("Word equation", 1, "Write the word equation for burning charcoal (carbon) in plenty of oxygen.", "Reactants on the left, the product on the right.", "carbon + oxygen → carbon dioxide", ("carbon dioxide → carbon + oxygen", "turned", "The reactants go on the left."), ("carbon + carbon dioxide → oxygen", "mixed", "Oxygen is used up. It is a reactant."), ("charcoal + fire → ash", "everyday", "Use the names of the substances.")));
            Questions.Add(Ns9Ask.Pick("Testing for carbon dioxide", 1, "How can you show that the gas from burning charcoal is carbon dioxide?", "Clear limewater turns milky with carbon dioxide.", "Shake it with clear limewater: the limewater turns milky", ("Hold a burning match to it: it pops", "hydrogen", "That is the test for hydrogen."), ("A glowing splint starts to burn in it", "oxygen", "That is the test for oxygen."), ("Smell it", "smell", "Carbon dioxide has no smell, and smelling gases is dangerous.")));
        }
    }

    /// <summary>
    /// Grade 9, rust: 11 % of the Term 2 marks, often as the investigation with iron nails in test tubes (see
    /// docs/natural-sciences-grade-9-plan.md). The learner lets the days pass, compares five tubes, and works out that iron needs oxygen and
    /// water to rust, and what stops it.
    /// </summary>
    public class Ns9Rust : Experiment, IGrade9
    {
        public static readonly string[] Tubes = { "Dry air", "Boiled water under oil", "Water and air", "Salt water and air", "Painted nail, water and air" }; static readonly string[] Short = { "Dry air", "Boiled\nwater, oil", "Water\nand air", "Salt water\nand air", "Painted" };
        /// <summary>Milligrams of oxygen that join the nail in a day.</summary>
        public static readonly double[] Rate = { 0, 0, 3, 7, 0 };
        LabChoice tube; LabSlider days; Ns9Steps steps; readonly Prop[] glass = new Prop[5]; readonly Shape[] nails = new Shape[5], rust = new Shape[5], water = new Shape[5]; readonly Sign[] names = new Sign[5]; Shape oil, beads, frame; double shown;

        public override string Id => "ns9-rust";
        public override string Title => "What makes iron rust?";
        public override string Topic => "Reactions of metals with oxygen";
        public override string Subject => "Matter";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find out what iron needs to rust, and how we can stop it.";
        public override string[] Method => new[] { "Five equal iron nails stand in five test tubes. Look at what is different in each one.", "Move the days forward. In which tubes does rust form?", "Choose a tube, wait 14 days and record the increase in mass. Do all five.", "Answer the steps: what do the tubes with rust have that the others don't?" };
        public override (string, string)[] Variables => new[] { ("Independent", "What is round the nail"), ("Dependent", "The increase in the mass of the nail, which shows how much rust has formed"), ("Controlled", "The size of the nail, the kind of iron, the temperature and the time") };
        public override string Model => "Rust is drawn as spots that grow. The masses are typical for a small nail, and two tubes that are the same never give exactly the same result. Here the rust keeps growing at a steady rate.";
        public override string[] DataSheet => new[] { "iron + oxygen → iron oxide. It happens only when there is water too", "Boiling drives the air out of water, and the oil keeps new air out", "The drying agent takes all the water out of the air" };
        public Ns9Steps Steps => steps; public double Gain(int i) => Rate[i] * shown;

        protected override void Build()
        {
            frame = Scene.Shape("B08D57").Boxes(new[] { Ns9Draw.Box(0, 0.12, 0.05, 7.2, 0.24, 1.0), Ns9Draw.Box(0, 1.25, 0.42, 7.2, 0.16, 0.1), Ns9Draw.Box(-3.5, 0.75, 0.4, 0.14, 1.1, 0.14), Ns9Draw.Box(3.5, 0.75, 0.4, 0.14, 1.1, 0.14) }); var spots = new Random(5);
            for (int i = 0; i < 5; i++)
            {
                double x = (i - 2) * 1.35; glass[i] = Scene.Add("TestTube", x, 0.24, 0); glass[i].Scale = 1.75; nails[i] = Scene.Shape(i == 4 ? "2563EB" : "A1A1AA").Boxes(new[] { Ns9Draw.Box(x, 1.0, 0, 0.09, 1.25, 0.09), Ns9Draw.Box(x, 1.64, 0, 0.22, 0.06, 0.18) }); rust[i] = Scene.Shape("B7410E"); if (i > 0) { double top = i == 1 ? 2.1 : 1.2; water[i] = Scene.Shape(i == 3 ? "7DD3FC" : "A5D8F3", 0.45).Spin(new[] { (0.0, 0.3), (0.165, 0.38), (0.165, top), (0.0, top) }, 18); water[i].At = new V3(x, 0, 0); }
                names[i] = Scene.Label(Short[i], x, -0.35, -0.5, 0.17);
            }
            oil = Scene.Shape("FDE047", 0.7).Spin(new[] { (0.0, 2.1), (0.165, 2.1), (0.165, 2.35), (0.0, 2.35) }, 18); oil.At = new V3(-1.35, 0, 0); beads = Scene.Shape("60A5FA").Boxes(Enumerable.Range(0, 10).Select(_ => Ns9Draw.Box(-2.7 + 0.2 * spots.NextDouble() - 0.1, 0.34 + 0.1 * spots.NextDouble(), 0.16 * spots.NextDouble() - 0.08, 0.07, 0.07, 0.07)));
            days = Slider("days", "Days that have passed", 0, 14, 1, 0, "days"); tube = Choice("tube", "Measure the nail in", Tubes); steps = new Ns9Steps(this, Random) { Open = () => Table.Rows.Count >= 5, End = () => "Now open the questions. " + steps.Went };
            Read("Day", () => Num(Math.Round(shown))); Read("Increase in mass", () => Num(Math.Round(Gain(tube.Index))) + " mg"); Table.Columns = new[] { new Column("Tube"), new Column("Oxygen"), new Column("Water"), new Column("Increase in mass", "mg", 0) }; Table.Needed = 5; Table.MaxRows = 5;
            steps.Begin(new[]
            {
                Ns9Steps.Move("Compare the dry air with the water and air. What does iron need to rust?", "without water there is no rust, even in air", "Water", ("Heat", "All the tubes are equally warm."), ("Light", "All the tubes stand in the same light.")),
                Ns9Steps.Move("In boiled water under oil there was no rust either. What is missing there?", "boiling drove the oxygen out, and the oil kept it out. So iron needs oxygen too", "Oxygen from the air", ("Water", "The tube is full of water."), ("Iron", "The nail is there. What can't get through the oil?")),
                Ns9Steps.Move("What does salt do?", "salt makes iron rust faster. That is why cars rust so quickly at the coast", "It makes the rusting faster", ("It stops the rusting", "Compare the increase in mass in tubes 3 and 4."), ("Nothing", "Compare the increase in mass in tubes 3 and 4.")),
                Ns9Steps.Move("Why didn't the painted nail rust?", "paint keeps oxygen and water away from the iron. Oil, grease, plastic and a layer of zinc (galvanising) do it too", "The paint keeps oxygen and water away from the iron", ("Paint is a metal that rusts first", "Paint is not a metal. What can't get through it?"), ("Blue things don't rust", "Any colour works. What does a layer do?")),
                Ns9Steps.Move("Why did the mass of the rusty nail increase?", "oxygen atoms from the air joined with the iron to form iron oxide", "Oxygen joined with the iron", ("The nail grew new iron", "No new iron atoms can form. What came from the air?"), ("Rust is heavy dirt from the water", "Rust is a new substance. What is it made of?"))
            });
            Message = "Move the days to 14. Then record the increase in mass for each tube."; Ask();
        }

        protected override Cell[] Measure()
        {
            int i = tube.Index; if (shown < 13.95) { Message = "Each nail needs the same time. Move the days to 14 and wait."; return null; } if (Table.Rows.Any(r => r[0].Text == Tubes[i])) { Message = "You have this tube. Choose another one."; return null; }
            Message = Table.Rows.Count < 4 ? "Recorded. Choose the next tube." : steps.Now?.Ask ?? "Recorded."; return new Cell[] { Tubes[i], i == 1 ? "no" : i == 4 ? "kept away" : "yes", i == 0 ? "no" : i == 4 ? "kept away" : "yes", Rate[i] * 14 };
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 1.3, 0, phone ? 11.6 : 10.8, 0, 7); shown = dt == 0 ? days.Value : shown < days.Value ? Math.Min(days.Value, shown + 4 * dt) : days.Value;
            for (int i = 0; i < 5; i++) { double k = Rate[i] * shown / 98; int n = (int)Math.Round(44 * k); if (n != had[i]) { had[i] = n; var rnd = new Random(20 + i); double x = (i - 2) * 1.35; rust[i].Boxes(Enumerable.Range(0, n).Select(_ => { double y = 0.42 + 1.2 * rnd.NextDouble(), side = rnd.NextDouble(); return Ns9Draw.Box(x + 0.1 * (side - 0.5), y, -0.045, 0.08, 0.09, 0.05); }).ToArray()); } rust[i].Visible = n > 0; names[i].Colour = i == tube.Index ? "DC2626" : "0F172A"; }
        }
        readonly int[] had = { -1, -1, -1, -1, -1 };

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("The variables", 3, "Name the variables of this investigation.", "Changed: what is round the nail. Measured: the increase in mass. Kept the same: nail, time and temperature.", new[] { "Variable", "In this investigation" }, new[] { "Independent | [0]", "Dependent | [1]", "Controlled | [2]" }, Ns9Ask.Gap("What was different in each tube?", "What is round the nail", "The increase in mass", "The size of the nail"), Ns9Ask.Gap("What did you measure?", "The increase in mass", "What is round the nail", "The temperature"), Ns9Ask.Gap("What was the same in each tube?", "The size of the nail", "The increase in mass", "What is round the nail")));
            Questions.Add(Ns9Ask.Pick("What iron needs", 2, "What two things must iron touch before it rusts?", "Oxygen and water, both at the same time.", "Oxygen and water", ("Oxygen and salt", "salt", "Salt only makes it faster. Tube 3 had no salt."), ("Water and oil", "oil", "The oil kept something out."), ("Nitrogen and water", "nitrogen", "Rust is iron oxide. Which gas is in it?")));
            Questions.Add(Ns9Ask.Pick("The purpose of a tube", 2, "Why was the water boiled and covered with oil?", "So that the nail had water but no oxygen.", "To take the oxygen out of the water and keep new air out", ("To kill the germs in the water", "germs", "Germs don't make rust. What is dissolved in tap water?"), ("To make the nail hot", "hot", "The water had cooled. What does boiling drive out?"), ("To make the rust form faster", "faster", "There was no rust in this tube.")));
            Questions.Add(Ns9Ask.Many("Stopping rust", 3, "Choose every way to keep an iron gate from rusting.", "Each of these keeps water and oxygen away from the iron.", new[] { "Paint it", "Cover it with a layer of zinc (galvanise it)", "Rub oil or grease on it" }, ("Wash it with salt water every day", "salt", "Salt water makes it rust faster."), ("Stand it in the rain", "rain", "Rain brings water.")));
            Questions.Add(Ns9Ask.Pick("The formula of rust", 1, "What is the formula of the iron oxide in rust?", "Two iron atoms and three oxygen atoms.", "Fe₂O₃", ("FeO₃", "one-iron", "There are two iron atoms."), ("Fe₃O₂", "turned", "The numbers have changed places."), ("F₂O₃", "symbol", "F is fluorine. Iron is Fe.")));
        }
    }
}
