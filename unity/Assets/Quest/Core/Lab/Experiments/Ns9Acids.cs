using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>The colours of universal indicator, as on the chart that schools use.</summary>
    static class Ns9Ph
    {
        static readonly string[] Chart = { "B91C1C", "DC2626", "EA4C1D", "F27C1E", "F5A623", "F2CB2E", "C5CF3A", "4CA64C", "2E9C8A", "2B7FB8", "2F5FB3", "3B4BA8", "4C3C99", "5B2F8C", "62277F" };
        public static string Colour(double ph) => Chart[(int)Math.Max(0, Math.Min(14, Math.Round(ph)))];
        public static string Word(double ph) => ph < 6.95 ? "acidic" : ph > 7.05 ? "basic" : "neutral";
        /// <summary>A pH scale of 15 colour blocks from 0 to 14, and a place for each pH.</summary>
        public static double X(double ph, double wide) => (ph - 7) * wide / 15;
        public static void Scale(Scene scene, double y, double z, double wide, double size)
        { for (int i = 0; i <= 14; i++) { var p = scene.Shape(Chart[i], 1, true).Panel(wide / 15 - 0.04, size * 1.9); p.At = new V3(X(i, wide), y, z); var s = scene.Label(i.ToString(), X(i, wide), y, z - 0.03, size, i == 5 || i == 4 || i == 6 ? "0F172A" : "FFFFFF"); s.Floats = false; s.Card = false; } }
    }

    /// <summary>
    /// Grade 9, acids, bases and pH: the investigation that the papers ask most, the pH as a base is added to an acid, and the pH scale with
    /// things from home. Only 20 % of South African learners knew acidic, basic or neutral from a pH number, and 42 % thought that an acid
    /// and a base make a stronger acid (see docs/natural-sciences-grade-9-plan.md).
    /// </summary>
    public class Ns9PhGraph : Experiment, IGrade9
    {
        public const double Acid = 20;
        public static double Ph(double added) { double h = 0.1 * (Acid - added) / (Acid + added); return Math.Abs(h) < 1e-9 ? 7 : h > 0 ? -Math.Log10(h) : 14 + Math.Log10(-h); }
        public class Thing { public string Name, Say; public double Ph; }
        public static readonly Thing[] Things = { new Thing { Name = "Lemon juice", Ph = 2, Say = "sour foods have acids in them" }, new Thing { Name = "Vinegar", Ph = 3, Say = "vinegar has acetic acid in it" }, new Thing { Name = "Pure water", Ph = 7, Say = "pure water is neutral" }, new Thing { Name = "Soap", Ph = 10, Say = "soap is basic, and bases feel slippery" }, new Thing { Name = "Bicarb in water", Ph = 8.5, Say = "bicarb is a weak base" }, new Thing { Name = "Drain cleaner", Ph = 14, Say = "drain cleaner is a strong base, and it burns the skin" }, new Thing { Name = "Stomach acid", Ph = 1.5, Say = "the stomach makes hydrochloric acid" } };
        LabChoice mode; LabSlider volume; Ns9Steps steps; Prop beaker, dropper, meter, probe; Shape pointer; Sign ph, name, screen; double shown, t, drip; int[] order; readonly Emitter drops; int at;
        public Ns9PhGraph() { drops = new Emitter(); }

        public override string Id => "ns9-ph-graph";
        public override string Title => "Add a base to an acid: watch the pH";
        public override string Topic => "Acids, bases and pH";
        public override string Subject => "Matter";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Find out how the pH changes when a base is added to an acid, and use the pH scale to say what is acidic, neutral or basic.";
        public override string[] Method => new[] { "Add the base: there are 20 ml of hydrochloric acid with universal indicator in the beaker.", "Record the pH at 0 ml. Add sodium hydroxide, a few millilitres at a time, and record after each.", "Record more often between 18 ml and 22 ml, where the pH changes quickly.", "Read the graph: at which volume is the mixture neutral?", "The pH scale: say for each thing from home whether it is acidic, neutral or basic." };
        public override (string, string)[] Variables => new[] { ("Independent", "The volume of sodium hydroxide that is added"), ("Dependent", "The pH of the mixture"), ("Controlled", "The volume of the acid, the concentrations and the temperature") };
        public override string[] Safety => new[] { "Wear goggles. Acids and bases can burn your skin and eyes.", "If you spill any, wash it off with plenty of water at once.", "Never taste anything in a laboratory." };
        public override string Model => "Both solutions have the same strength, and the pH is worked out for a perfect mixture. In a school laboratory the jump in the middle looks a little less steep. The pH values of things from home are typical ones.";
        public override string[] DataSheet => new[] { "pH 0 to below 7: acidic. pH 7: neutral. Above 7 to 14: basic", "Universal indicator: red in a strong acid, green when neutral, purple in a strong base" };
        public Ns9Steps Steps => steps; public double PhNow => Ph(shown);

        protected override void Build()
        {
            beaker = Scene.Add("Beaker", 0, 0, 0); beaker.Scale = 1.9; beaker.Liquid.Volume = 90; beaker.Liquid.Alpha = 0.75; dropper = Scene.Add("Dropper", -0.15, 2.2, 0, 180); dropper.Scale = 0.9; dropper.Turn = new V3(0, 0, 180); dropper.At = new V3(-0.25, 3.25, 0); meter = Scene.Add("PhMeter", 1.95, 0, 0); screen = Scene.Label("", 1.95, 0.75, -0.5, 0.17); probe = Scene.Add("PhProbe", 0.35, 0.35, 0); probe.Scale = 1.5; Scene.Cable(new V3(0.35, 1.85, 0), new V3(1.75, 0.5, 0), "334155", -0.5); Ns9Ph.Scale(Scene, 4.15, 0, 6.6, 0.24); pointer = Scene.Shape("0F172A", 1, true); pointer.Set(new[] { new V3(-0.16, -0.34, 0), new V3(0, 0, 0), new V3(0.16, -0.34, 0) }, new[] { 0, 1, 2 });
            foreach (var (text, x) in new[] { ("acidic", 3.0), ("neutral", 7.0), ("basic", 11.0) }) { var s = Scene.Label(text, Ns9Ph.X(x, 6.6), 4.66, 0, 0.24); s.Floats = false; } ph = Scene.Label("", -1.75, 0.75, 0, 0.2); name = Scene.Label("", 0, 2.35, -0.4, 0.2); drops.Speed = new V3(0, -1.5, 0); drops.Life = 1; drops.Size = 0.05; drops.Floor = 1; drops.Colour = "DBEAFE"; drops.At = new V3(-0.25, 2.2, 0); Scene.Emit(drops);
            mode = Choice("mode", "What to do", new[] { "Add the base", "The pH scale" }, Open); volume = Slider("volume", "Sodium hydroxide added", 0, 40, 1, 0, "ml"); volume.Visible = () => mode.Index == 0; order = Enumerable.Range(0, Things.Length).OrderBy(_ => Random.Next()).ToArray();
            steps = new Ns9Steps(this, Random) { Open = () => mode.Index == 1, End = () => "You know the pH scale. " + steps.Went }; Button("again", "Start again", Open).Visible = () => mode.Index == 1 && steps.Finished;
            Read("Volume of base", () => mode.Index == 0 ? Num(Math.Round(shown)) + " ml" : "none"); Read("pH", () => One(mode.Index == 0 ? PhNow : Things[order[at]].Ph)); Table.Columns = new[] { new Column("Sodium hydroxide", "ml", 0), new Column("pH", "", 1), new Column("The mixture is") }; Table.Needed = 6; Table.MaxRows = 14; Open(); Ask();
        }
        static string One(double v) { string s = Num(v, 1); return s.Contains(",") ? s : s + ",0"; }

        void Open()
        {
            at = 0; if (mode.Index == 0) { Message = "Record the pH of the acid first. Then add some sodium hydroxide."; return; } var words = new[] { "Acidic", "Neutral", "Basic" };
            steps.Begin(order.Select((k, i) => { var x = Things[k]; int right = x.Ph < 7 ? 0 : x.Ph > 7 ? 2 : 1; var m = Ns9Steps.Ordered($"{x.Name} has a pH of {Num(x.Ph, 1)}. What is it?", x.Say, words, right, w => (w == 0 ? "Acidic means below 7. " : w == 1 ? "Neutral means exactly 7. " : "Basic means above 7. ") + $"Is {Num(x.Ph, 1)} {(w == 0 ? "below 7" : w == 1 ? "equal to 7" : "above 7")}?"); m.Then = () => at = Math.Min(i + 1, order.Length - 1); return m; })
                .Concat(new[] { Ns9Steps.Move("Which one is the strongest acid: pH 1, pH 4 or pH 6?", "the lower the pH, the stronger the acid", "pH 1", ("pH 6", "The lower the number, the stronger the acid."), ("pH 4", "There is a lower number.")), Ns9Steps.Move("You mix equal amounts of an acid and a base of the same strength. What do you get?", "they neutralise each other: a salt and water, with a pH of 7", "A neutral mixture", ("A stronger acid", "The base takes the acid away. Try it: add 20 ml of the base."), ("A stronger base", "The acid takes the base away. Try it: add 20 ml of the base.")) }));
        }

        protected override Cell[] Measure() { if (mode.Index == 1) { Message = "Choose Add the base to record."; return null; } if (Math.Abs(shown - volume.Value) > 0.01) { Message = "Wait until all the base is in."; return null; } if (Table.Numbers("Sodium hydroxide").Any(v => Math.Abs(v - shown) < 0.01)) { Message = "You have this volume. Add more base."; return null; } double p = PhNow; Message = p > 6.9 && p < 7.1 ? "Neutral! Record a few more after this, to see the whole graph." : "Recorded."; return new Cell[] { shown, Math.Round(p, 1), Ns9Ph.Word(p) }; }
        public override Graph Graph() { var g = new Graph { Title = "pH against the volume of base", X = "Volume of sodium hydroxide (ml)", Y = "pH", MinX = 0, MaxX = 40, MinY = 0, MaxY = 14 }; var x = Table.Numbers("Sodium hydroxide"); var y = Table.Numbers("pH"); var p = x.Zip(y, (a, b) => (a, b)).OrderBy(q => q.a).ToList(); g.Series.Add(new Series { Colour = "2563EB", Points = p }); g.Series.Add(new Series { Colour = "93C5FD", Points = p, Line = true }); return g; }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560, add = mode.Index == 0; Scene.Look(0, phone ? 2.2 : 2.15, 0, phone ? 13.6 : 12.6, 0, 5); t += dt; bool pour = add && shown < volume.Value - 0.001; shown = dt == 0 ? volume.Value : shown < volume.Value ? Math.Min(volume.Value, shown + 5 * dt) : volume.Value; double p = add ? PhNow : Things[order[at]].Ph; drip = Ease(drip, p, 6, dt); if (dt == 0) drip = p;
            beaker.Liquid.Volume = add ? 130 + 4 * shown : 220; beaker.Liquid.Colour = Ns9Ph.Colour(p); drops.Rate = pour ? 9 : 0; drops.Floor = beaker.Surface.Y; dropper.Visible = add; pointer.At = new V3(Ns9Ph.X(drip, 6.6), 3.9, -0.1); ph.Text = Ns9Ph.Word(p); ph.Colour = p < 6.95 ? "B91C1C" : p > 7.05 ? "4C1D95" : "166534"; ph.Visible = add || steps.Finished; screen.Text = One(p); name.Text = add ? "" : Things[order[at]].Name; name.Visible = !add; 
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("The variables", 3, "Name the variables of this investigation.", "Changed: the volume of base. Measured: the pH. Kept the same: the volume of acid.", new[] { "Variable", "In this investigation" }, new[] { "Independent | [0]", "Dependent | [1]", "Controlled | [2]" }, Ns9Ask.Gap("What did you change?", "The volume of sodium hydroxide", "The pH", "The volume of acid"), Ns9Ask.Gap("What did you measure?", "The pH", "The volume of sodium hydroxide", "The volume of acid"), Ns9Ask.Gap("What was the same each time?", "The volume of acid", "The pH", "The volume of sodium hydroxide")));
            Questions.Add(Ns9Ask.Pick("Writing a conclusion", 2, "Which conclusion fits the graph?", "Name both variables and the direction of the change.", "As more base is added, the pH of the mixture increases", ("As more base is added, the pH of the mixture decreases", "inverse", "Look at the first and the last row of your table."), ("The mixture became purple", "colour", "That is an observation. A conclusion names both variables."), ("Acids are dangerous", "not-conclusion", "That is true, but it is not what the graph shows.")));
            Questions.Add(Ns9Ask.Number("The neutral point", 1, "How many millilitres of sodium hydroxide make the 20 ml of acid neutral?", 20, "ml", new[] { "Neutral means pH 7", "On the graph the pH is 7 at 20 ml" }, (7, "ph", "7 is the pH. The question asks for the volume."), (40, "end", "At 40 ml there is too much base.")));
            Questions.Add(Ns9Ask.Table("From the number to the word", 4, "Is it acidic, neutral or basic?", "Below 7 acidic, at 7 neutral, above 7 basic.", new[] { "pH", "It is" }, new[] { "2 | [0]", "7 | [1]", "9 | [2]", "6 | [3]" }, Ns9Ask.Trend("2 is below 7.", 0, "Acidic", "Neutral", "Basic"), Ns9Ask.Trend("7 is the middle of the scale.", 1, "Acidic", "Neutral", "Basic"), Ns9Ask.Trend("9 is above 7.", 2, "Acidic", "Neutral", "Basic"), Ns9Ask.Trend("6 is still below 7.", 0, "Acidic", "Neutral", "Basic")));
            Questions.Add(Ns9Ask.Pick("Acid and base together", 2, "What happens when a base is added to an acid until the pH is 7?", "Neutralisation: acid + base → salt + water.", "They neutralise each other and form a salt and water", ("They make a stronger acid", "stronger", "The pH went up, away from the acids."), ("Nothing, because the base sinks to the bottom", "nothing", "The colour of the indicator changed. That shows a reaction."), ("All the liquid turns into gas", "gas", "The beaker is still full.")));
        }
    }

    /// <summary>
    /// Grade 9, reactions of acids with bases: 20 % of the Term 2 marks, mostly hydrochloric acid with magnesium oxide, and where people use
    /// neutralisation (see docs/natural-sciences-grade-9-plan.md).
    /// </summary>
    public class Ns9Neutralise : Experiment, IGrade9
    {
        LabChoice job; Ns9Steps steps; Prop beaker, spoon; Shape powder, rest, stir; readonly List<Shape> field = new List<Shape>(); Sign word, symbols, ph, tag; double p = 1, falling = -1, t; int solved; Prop maize, maize2; Shape soil, stomach, tablet; readonly HashSet<int> seen = new HashSet<int>();

        public override string Id => "ns9-neutralise";
        public override string Title => "Acid + metal oxide: make a salt";
        public override string Topic => "Reactions of acids with bases";
        public override string Subject => "Matter";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Neutralise an acid with a metal oxide, write the equation, and see where people use this at home and on farms.";
        public override string[] Method => new[] { "Make a salt: add magnesium oxide to hydrochloric acid, step by step.", "Watch the indicator, and say which substances are formed.", "Put it to use: choose the right substance for a sore stomach, sour soil and a bee sting.", "Learn the pattern: metal oxide + acid → salt + water." };
        public override string[] Safety => new[] { "Wear goggles. Dilute acid can still harm your eyes.", "Only take medicine that an adult gives you, as the label says." };
        public override string Model => "The reaction is shown faster than it is with cold acid. Farmers usually use ground limestone, and test the soil first. For a sting, see a doctor if the person has trouble breathing.";
        public override string[] DataSheet => new[] { "metal oxide + acid → salt + water", "MgO + 2HCl → MgCl₂ + H₂O", "Hydrochloric acid gives chlorides, sulphuric acid gives sulphates, nitric acid gives nitrates" };
        public Ns9Steps Steps => steps; public double PhNow => p; public int Solved => solved;

        protected override void Build()
        {
            beaker = Scene.Add("Beaker", 0, 0, 0); beaker.Scale = 2.1; beaker.Liquid.Volume = 230; beaker.Liquid.Alpha = 0.75; spoon = Scene.Add("Spatula", 0, 2.5, 0); spoon.Scale = 1.2; powder = Scene.Shape("FFFFFF"); powder.Boxes(Enumerable.Range(0, 9).Select(i => Ns9Draw.Box(0.09 * (i % 3) - 0.09, 0.07 * (i / 3), 0.05 * (i % 2), 0.06, 0.05, 0.06))); rest = Scene.Shape("F8FAFC").Boxes(new[] { Ns9Draw.Box(0, 0.12, 0, 0.9, 0.1, 0.6), Ns9Draw.Box(0.1, 0.2, 0, 0.5, 0.08, 0.4) }); stir = Scene.Shape("E2E8F0", 0.8); stir.Tubes(new[] { new[] { new V3(0.5, 0.25, 0.1), new V3(0.95, 2.6, 0.1) } }, 0.035);
            word = Scene.Label("", 0, 3.75, 0, 0.2, "7C2D12"); symbols = Scene.Label("", 0, 3.3, 0, 0.22); ph = Scene.Label("", 1.75, 1.0, 0, 0.22); tag = Scene.Label("", 0, -0.35, -0.8, 0.19);
            soil = Scene.Shape("7C4A21").Boxes(new[] { Ns9Draw.Box(0, 0.2, 0, 5, 0.4, 2) }); field.Add(soil); maize = Scene.Add("StatisticsMaize", -1.1, -0.05, 0); maize2 = Scene.Add("StatisticsMaize", 1.1, -0.05, 0.3); stomach = Ns9Draw.Bag(Scene.Shape("F4A7A0"), new[] { new V3(-0.55, 3.2, 0), new V3(-0.5, 2.7, 0), new V3(0.15, 2.3, 0), new V3(0.35, 1.5, 0), new V3(-0.4, 0.95, 0), new V3(-1.3, 1.1, 0), new V3(-1.65, 0.75, 0) }, new[] { 0.16, 0.18, 0.72, 0.8, 0.6, 0.26, 0.2 }); tablet = Scene.Shape("FFFFFF"); tablet.Spin(new[] { (0.0, -0.06), (0.22, -0.06), (0.24, 0.0), (0.22, 0.06), (0.0, 0.06) }, 20); sting = Ns9Draw.Bag(Scene.Shape("C98B62"), new[] { new V3(-3.2, 1.0, 0), new V3(-1.5, 1.1, 0), new V3(0.4, 1.2, 0), new V3(1.5, 1.2, 0), new V3(1.95, 1.2, 0), new V3(2.45, 1.2, 0), new V3(2.7, 1.2, 0) }, new[] { 0.55, 0.52, 0.42, 0.3, 0.42, 0.42, 0.12 }); spot = Scene.Shape("DC2626").Ball(0.22, 16); spot.At = new V3(0.2, 1.5, -0.25);
            job = Choice("job", "What to do", new[] { "Make a salt", "Put it to use" }, Open); steps = new Ns9Steps(this, Random) { End = () => { solved++; seen.Add(job.Index); return steps.Went; } }; Button("next", "Next", () => { job.Index = 1 - job.Index; Open(); }, true).Visible = () => steps.Finished; Read("pH", () => job.Index == 0 ? Num(Math.Round(p)) : steps.Done == 0 ? "about 1" : steps.Done < 2 ? "4,5" : steps.Done < 3 ? "6" : "below 7"); Open(); Ask();
        }
        Shape sting, spot;

        void Open()
        {
            p = 1; falling = -1; if (job.Index == 0)
            {
                var add = Ns9Steps.Move("Magnesium oxide is a white powder. What is it?", "a metal oxide is a base. Here goes a spoonful into the acid", "A base, because it is the oxide of a metal", ("An acid, because it has oxygen in it", "The oxides of non-metals are acidic. Magnesium is a metal."), ("A salt, because it is white", "Many things are white. What kind of element is magnesium?")); add.Then = () => falling = 0;
                steps.Begin(new[]
                {
                    Ns9Steps.Move("There is hydrochloric acid with universal indicator in the beaker. What does the red colour say?", "red means a strong acid, with a pH of about 1", "The pH is low: it is a strong acid", ("The pH is high: it is a strong base", "A strong base turns universal indicator purple."), ("It is neutral", "Neutral is green.")), add,
                    Ns9Steps.Move("The powder disappears and the colour turns green. What has happened to the pH?", "the pH rose from 1 to 7: the acid has been neutralised", "It rose to 7: the mixture is neutral", ("It fell to 0: a stronger acid", "Green is in the middle of the scale. A stronger acid would stay red."), ("It rose to 14: a strong base", "That would be purple.")),
                    Ns9Steps.Move("Which salt is formed?", "the metal comes from the oxide and the chloride from hydrochloric acid", "Magnesium chloride", ("Magnesium sulphate", "Sulphates come from sulphuric acid."), ("Sodium chloride", "There is no sodium here. Which metal is there?")),
                    Ns9Steps.Move("What else is formed?", "the oxygen of the oxide and the hydrogen of the acid make water", "Water", ("Hydrogen gas", "The hydrogen joins with the oxygen of the oxide."), ("Oxygen gas", "The oxygen joins with the hydrogen of the acid.")),
                    Ns9Steps.Move("What is the pattern for all reactions like this one?", "metal oxide + acid → salt + water", "metal oxide + acid → salt + water", ("metal oxide + acid → acid + metal", "Look at the products: what did you name?"), ("metal oxide + acid → a stronger acid", "The pH went up to 7, so the acid is gone.")),
                    Ns9Steps.Move("Use the pattern: calcium oxide + hydrochloric acid → …", "the salt is calcium chloride", "calcium chloride + water", ("calcium acid + water", "The salt gets its second name from the acid: a chloride."), ("magnesium chloride + water", "The metal here is calcium."))
                }); return;
            }
            steps.Begin(new[]
            {
                Ns9Steps.Move("Too much acid in the stomach hurts. What can help?", "an antacid is a weak base. It neutralises some of the acid", "An antacid tablet, which is a weak base", ("Lemon juice", "That is an acid too. Acid and acid stay acid."), ("Drain cleaner, because it is a strong base", "A strong base would burn the throat and the stomach. Only a weak base is safe.")),
                Ns9Steps.Move("Maize grows badly in this soil, which has a pH of 4,5. What can the farmer spread on it?", "lime is a base. It raises the pH of the soil", "Lime (calcium oxide or ground limestone), a base", ("Vinegar", "The soil is already acidic."), ("Table salt", "Salt is neutral, and it harms plants.")),
                Ns9Steps.Move("How does the farmer know when there is enough lime?", "the farmer measures the pH again. Maize grows well at a pH of about 6", "Measure the pH of the soil again", ("Taste the soil", "Never taste anything to test it."), ("Add lime until the soil is white", "Too much base harms the plants too.")),
                Ns9Steps.Move("The sting of a bee is acidic. What is the best first help for the skin?", "a paste of bicarb and water is a weak base. Take the sting out first", "A paste of bicarb and water, a weak base", ("Vinegar, an acid", "The sting is already acidic."), ("Oven cleaner, a strong base", "A strong base burns the skin."))
            });
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560, make = job.Index == 0; int d = steps.Done; t += dt; Scene.Look(0, 1.75, 0, phone ? 10.6 : 9.6, 0, 8); bool belly = !make && d == 0, farm = !make && (d == 1 || d == 2), arm = !make && d > 2; beaker.Visible = rest.Visible = stir.Visible = make; spoon.Visible = make && falling < 1.1;
            if (falling >= 0) { falling += dt; if (falling > 1.1) p = Ease(p, 7, 1.1, dt); } beaker.Liquid.Colour = Ns9Ph.Colour(p); double k = Math.Max(0, falling); spoon.At = new V3(0, 2.6, 0); spoon.Turn = new V3(0, 0, -Math.Min(60, k * 120)); spoon["Load"].Visible = falling < 0.25; powder.Visible = make && falling > 0.2 && p < 6.2; double surface = beaker.Surface.Y; powder.At = new V3(0, falling < 1.1 ? 2.6 - (2.6 - surface) * Math.Min(1, (k - 0.2) / 0.9) : surface - 0.15 - 0.25 * Math.Min(1, k - 1.1), 0); powder.Scale = V3.One * Math.Max(0.1, falling < 1.1 ? 1 : 1 - (p - 1) / 6); rest.At = new V3(-2.4, 0, 0); rest.Visible = make; stir.At = new V3(falling > 1.1 && p < 6.9 ? 0.18 * Math.Sin(t * 9) : 0, 0, 0);
            string Q(bool on, string s) => on ? s : "?"; word.Visible = symbols.Visible = make; word.Text = $"magnesium oxide + hydrochloric acid → {Q(d > 3, "magnesium chloride")} + {Q(d > 4, "water")}"; symbols.Text = $"MgO + 2HCl → {Q(d > 3, "MgCl₂")} + {Q(d > 4, "H₂O")}"; ph.Text = "pH " + Num(Math.Round(p)); ph.Visible = make && d > 0; tag.Text = make ? "Hydrochloric acid with universal indicator" : belly ? "A stomach with too much acid" : farm ? d == 1 ? "Soil with a pH of 4,5" : "Soil with lime: pH 6" : d > 3 ? "Bicarb paste on the sting" : "A bee sting"; if (make && p > 6.5) tag.Text = d > 4 ? "Magnesium chloride dissolved in water" : "The mixture is neutral";
            soil.Visible = maize.Visible = maize2.Visible = farm; maize.Scale = maize2.Scale = Ease(maize.Scale, farm && d == 2 ? 0.4 : 0.2, 1.5, dt); foreach (var m in new[] { maize, maize2 }) m.At = new V3(m.At.X, 0.4 - 0.71 * m.Scale, m.At.Z); stomach.Visible = belly; tablet.Visible = belly; tablet.At = new V3(-0.55, 4.1 - 0.9 * ((t * 0.4) % 1), 0); tablet.Turn = new V3(70, 0, t * 60); sting.Visible = spot.Visible = arm; spot.Colour = d > 3 ? "FFFFFF" : "DC2626"; spot.Scale = d > 3 ? new V3(2, 0.7, 1.2) : V3.One;
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Pick("The word equation", 2, "Complete: magnesium oxide + hydrochloric acid → …", "metal oxide + acid → salt + water", "magnesium chloride + water", ("magnesium chloride + hydrogen", "hydrogen", "The hydrogen joins with the oxygen of the oxide."), ("magnesium sulphate + water", "sulphate", "Sulphates come from sulphuric acid."), ("magnesium + water", "no-salt", "A salt is formed. What does the acid give?")));
            Questions.Add(Ns9Ask.Pick("The balanced equation", 2, "Which equation is balanced?", "One Mg, one O, two H and two Cl on each side.", "MgO + 2HCl → MgCl₂ + H₂O", ("MgO + HCl → MgCl₂ + H₂O", "unbalanced", "Count the chlorine atoms: 1 on the left and 2 on the right."), ("MgO + HCl → MgCl + H₂O", "formula", "One magnesium atom joins with two chlorine atoms: MgCl₂."), ("MgO + 2HCl → MgCl₂ + H₂", "oxygen", "Where did the oxygen atom go?")));
            Questions.Add(Ns9Ask.Table("Name the salt", 3, "Which salt does each pair make?", "First the metal, then the name from the acid.", new[] { "Metal oxide and acid", "Salt" }, new[] { "copper oxide + hydrochloric acid | [0]", "copper oxide + sulphuric acid | [1]", "zinc oxide + nitric acid | [2]" }, Ns9Ask.Gap("Hydrochloric acid gives chlorides.", "Copper chloride", "Copper sulphate", "Copper nitrate"), Ns9Ask.Gap("Sulphuric acid gives sulphates.", "Copper sulphate", "Copper chloride", "Copper sulphide"), Ns9Ask.Gap("Nitric acid gives nitrates.", "Zinc nitrate", "Zinc chloride", "Zinc nitride")));
            Questions.Add(Ns9Ask.Pick("Lime on the soil", 2, "Explain why farmers spread lime on acidic soil.", "Cause: lime is a base. Effect: it neutralises the acid, so the pH rises and crops grow better.", "Lime is a base. It neutralises the acid, so the pH rises and the crops grow better", ("Lime is an acid. It makes the soil stronger", "acid", "An acid would make the pH fall further."), ("Lime is a base. It makes the pH fall", "falls", "A base raises the pH."), ("Lime is white, so the soil stays cool", "colour", "Think of the pH.")));
        }
    }

    /// <summary>Grade 9, acid rain: from coal with sulphur to dead lakes, as a chain of causes, and what can be done (see docs/natural-sciences-grade-9-plan.md).</summary>
    public class Ns9AcidRain : Experiment, IGrade9
    {
        static readonly string[] Chain = { "Coal with\nsulphur burns", "Sulphur dioxide\nin the air", "It dissolves in\ncloud water", "Acid rain\nfalls", "Lakes, trees and\nstone suffer", "Less sulphur,\ncleaner rain" };
        Ns9Steps steps; Ns9Cards cards; Prop station; readonly Prop[] trees = new Prop[2]; Emitter smoke, rain; readonly List<Shape> cloud = new List<Shape>(); Shape lake, fish, statue, filter; Sign ph; double t, acid = 5.6; int solved;

        public override string Id => "ns9-acid-rain";
        public override string Title => "Where acid rain comes from";
        public override string Topic => "Reactions of non-metals with oxygen";
        public override string Subject => "Matter";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Explain acid rain as a chain of causes and effects, from burning coal to a lake without fish, and choose what helps.";
        public override string[] Method => new[] { "Answer each step. A card fills in, and the scene changes.", "Watch the pH of the rain.", "Read the chain aloud, with 'so' between the cards.", "Write a two-mark answer: one cause and one effect." };
        public override string Model => "Everything is much closer together than in reality: the wind can carry the gases hundreds of kilometres. Sulphur dioxide has no colour: here it is drawn yellow. Cars also give off nitrogen oxides, which make acid rain too.";
        public override string[] DataSheet => new[] { "sulphur + oxygen → sulphur dioxide", "Clean rain has a pH of about 5,6, because some carbon dioxide dissolves in it", "Acid rain has a pH below 5, and often about 4" };
        public Ns9Steps Steps => steps; public double PhNow => acid; public int Solved => solved;

        protected override void Build()
        {
            Scene.Room = "GridLand"; station = Scene.Add("GridStation", -4.0, 0, 1.2, 180); station.Scale = 0.85; filter = Scene.Shape("2563EB").Boxes(new[] { Ns9Draw.Box(-4.0, 2.0, 0.3, 2.6, 0.18, 0.5) }); foreach (var (x, y, r) in new[] { (0.9, 4.0, 0.55), (1.7, 4.2, 0.7), (2.6, 4.05, 0.62), (3.3, 3.9, 0.45), (2.1, 3.8, 0.55) }) { var b = Scene.Shape("CBD5E1").Ball(r, 16); b.At = new V3(x, y, 0.6); cloud.Add(b); }
            lake = Scene.Shape("3B82F6", 0.9).Spin(new[] { (1.7, 0.0), (1.7, 0.06), (0.0, 0.06) }, 30); lake.Scale = new V3(1, 1, 0.6); lake.At = new V3(1.6, 0.02, -0.8); fish = Scene.Shape("F97316"); fish.Set(new[] { new V3(-0.3, 0, 0), new V3(0.05, 0.12, 0), new V3(0.05, -0.12, 0), new V3(0.3, 0, 0), new V3(-0.3, 0, 0), new V3(-0.5, 0.12, 0), new V3(-0.5, -0.12, 0) }, new[] { 0, 1, 2, 1, 3, 2, 4, 6, 5 }); for (int i = 0; i < 2; i++) { trees[i] = Scene.Add("ThornTree", 4.3 + 1.2 * i, 0, 0.9 - 1.2 * i); trees[i].Scale = 0.5; } statue = Scene.Shape("D6D3D1").Boxes(new[] { Ns9Draw.Box(-0.9, 0.3, -0.6, 0.8, 0.6, 0.6), Ns9Draw.Box(-0.9, 1.0, -0.6, 0.4, 0.9, 0.35), Ns9Draw.Box(-0.9, 1.6, -0.6, 0.28, 0.32, 0.28) });
            smoke = Scene.Emit(new Emitter { At = new V3(-5.75, 2.75, 1.0), Speed = new V3(1.5, 0.27, 0), Life = 5, Size = 0.16, Grow = 0.1, Wander = 0.1, Alpha = 0.6, Colour = "9CA3AF" }); rain = Scene.Emit(new Emitter { At = new V3(2.1, 3.4, 0), Speed = new V3(0, -2.6, 0), Life = 2, Size = 0.045, Spread = 1.3, Floor = 0.05, Colour = "60A5FA", Alpha = 0.9 }); ph = Scene.Label("", 4.6, 3.2, -0.4, 0.3);
            cards = new Ns9Cards(Scene, new V3(0, 6.5, -0.5)); cards.Set(Chain); steps = new Ns9Steps(this, Random) { End = () => { solved++; return steps.Went; } }; Button("again", "Start again", Open).Visible = () => steps.Finished; Read("pH of the rain", () => Num(acid, 1)); Open(); Ask();
        }

        void Open() => steps.Begin(new[]
        {
            Ns9Steps.Move("A power station burns coal. Coal has a little of a yellow non-metal in it. Which one?", "there is some sulphur in coal, and it burns with the coal", "Sulphur", ("Magnesium", "Magnesium is a metal, and it is not in coal."), ("Gold", "Gold is a metal. Think of the element that burns with a blue flame.")),
            Ns9Steps.Move("Sulphur reacts with the oxygen in the air. What is formed?", "sulphur + oxygen → sulphur dioxide, a poisonous gas", "Sulphur dioxide", ("Carbon dioxide", "That comes from the carbon in the coal. What comes from the sulphur?"), ("Water", "Water comes from hydrogen and oxygen.")),
            Ns9Steps.Move("The wind carries the gas up to the clouds. What happens there?", "the oxide of a non-metal makes water acidic. In the end sulphuric acid is formed", "It dissolves in the water and makes an acid", ("It dissolves in the water and makes a base", "The oxides of non-metals are acidic."), ("It falls down again as yellow powder", "It is a gas, and it dissolves in water.")),
            Ns9Steps.Move("Look at the pH of the rain now. What does it say?", "the pH fell from about 5,6 to about 4: this is acid rain", "It is lower than in clean rain, so the rain is more acidic", ("It is lower, so the rain is more basic", "The lower the pH, the more acidic."), ("It is 7, so the rain is neutral", "Read the number beside the rain.")),
            Ns9Steps.Move("What does acid rain do?", "it kills fish and plants, and it eats away marble, limestone and metal", "It kills fish and trees, and it wears away stone", ("It makes crops grow faster", "Most plants grow badly in acidic soil."), ("It closes the hole in the ozone layer", "The ozone layer is far above the clouds.")),
            Ns9Steps.Move("What can a power station do?", "filters (scrubbers) use lime, a base, to take the sulphur dioxide out of the smoke", "Take the sulphur dioxide out of the smoke with lime, a base", ("Build a higher chimney", "Then the gas only falls somewhere else."), ("Burn the coal faster", "That makes the same gas in a shorter time."))
        });

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; int d = steps.Done; t += dt; Scene.Look(0, phone ? 3.5 : 3.4, 0, phone ? 21.5 : 20.5, 0, 5); cards.Show(d); double to = d >= 6 ? 5.4 : d >= 3 ? 4.1 : 5.6; acid = Ease(acid, to, 1.2, dt); bool sour = d >= 3 && d < 6; smoke.Rate = 10; smoke.Colour = d >= 6 ? "F1F5F9" : d >= 2 ? "EAB308" : "9CA3AF"; filter.Visible = d >= 6; foreach (var c in cloud) c.Colour = sour ? "94A3B8" : "E2E8F0"; rain.Rate = 45; rain.Colour = sour ? "F59E0B" : "60A5FA"; ph.Text = "Rain: pH " + Num(acid, 1); ph.Colour = sour ? "B91C1C" : "166534";
            bool dead = d == 5; lake.Colour = dead ? "7C8F5A" : "3B82F6"; fish.At = dead ? new V3(1.4, 0.16, -1.25) : new V3(1.6 + 0.8 * Math.Sin(t * 0.6), 0.3 + 0.12 * Math.Sin(t * 2), -1.25); fish.Turn = dead ? new V3(0, 0, 180) : new V3(0, 0, 0); fish.Colour = dead ? "CBD5E1" : "F97316"; foreach (var x in trees) x["Leaves"].Visible = !dead; statue.Colour = dead ? "A8A29E" : "E7E5E4"; statue.Scale = V3.One;
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Order("The chain", 4, "Put the chain of acid rain in order.", "Burning, the gas, the acid in the cloud, the rain.", new[] { "Coal with sulphur in it burns.", "Sulphur dioxide goes into the air.", "The gas dissolves in the water of the clouds.", "Acid rain falls on the land." }, "The ozone layer becomes thicker."));
            Questions.Add(Ns9Ask.Pick("Two marks for an effect", 2, "Explain how acid rain harms the animals in a lake.", "Cause: the acid lowers the pH of the water. Effect: eggs and fish die.", "The rain makes the water more acidic, and fish and their eggs can't live in it", ("The rain makes the water deeper, and the fish get lost", "depth", "Any rain adds water. What is different here?"), ("The rain makes the water basic, so the fish die", "basic", "Acid lowers the pH."), ("Fish don't like rain", "like", "Say what changes in the water.")));
            Questions.Add(Ns9Ask.Pick("The gas", 1, "Which gas causes most of the acid rain near coal-burning power stations?", "It comes from the sulphur in the coal.", "Sulphur dioxide", ("Oxygen", "oxygen", "Oxygen is a normal part of clean air."), ("Ozone", "ozone", "Ozone is a form of oxygen high above us."), ("Helium", "helium", "Helium reacts with nothing.")));
            Questions.Add(Ns9Ask.Pick("Who can help", 1, "Which action helps most against acid rain?", "Less coal with sulphur burnt means less sulphur dioxide.", "Use more wind and sunlight to make electricity, and burn less coal", ("Use more plastic bags", "plastic", "That has nothing to do with sulphur."), ("Plant flowers beside the power station", "flowers", "Nice, but the gas still goes up."), ("Put salt in the lakes", "salt", "Salt is not a base, and it would harm the fish.")));
        }
    }
}
