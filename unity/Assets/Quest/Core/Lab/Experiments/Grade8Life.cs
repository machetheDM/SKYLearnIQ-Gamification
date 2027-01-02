using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, photosynthesis: bubbles of pondweed against light, and the starch test on a leaf. Photosynthesis and respiration are 29 % of the marks of
    /// the Term 1 tests of 2024 to 2026, a sixth of that as an investigation (see docs/natural-sciences-grade-8-plan.md). In TIMSS 2019 only 9 % of Grade 9
    /// learners named both raw materials, so the rounds ask for the two together.
    /// </summary>
    public class PhotosynthesisLab : Grade8Scene
    {
        public static readonly string[] Kinds = { "Light and bubbles", "Starch test", "Explain" }, Waters = { "Plain water", "With baking soda" };
        /// <summary>The leaves of the starch test: what happened to each, what the iodine shows, and the conclusion.</summary>
        public static readonly (string name, string from, int shows, string end, string why)[] Leaves =
        {
            ("A leaf from the light", "stood in sunlight all day", 0, "The leaf made starch in the light", "Blue-black means starch. Photosynthesis made glucose, and the leaf stored it as starch."),
            ("A leaf from the dark", "stood in a dark cupboard for two days", 1, "Without light the leaf made no starch", "Yellow-brown means no starch. The plant used up its starch in the dark."),
            ("A leaf with a covered strip", "stood in sunlight, with foil around the middle", 2, "Only the parts in the light made starch", "The covered strip had no light, so it has no starch."),
            ("A green and white leaf", "stood in sunlight, and its edge has no chlorophyll", 2, "Only the green parts made starch", "The white edge has no chlorophyll, so it can't use the light.")
        };
        public static int Bubbles(double away, int water, bool on) { double light = 900 / (away * away); return on ? (int)Math.Round((water == 0 ? 40 : 60) * light / (light + 1)) : 0; }
        LabChoice kind, water, lamp; LabSlider away; Grade8Trail trail; Shape glassJar, pool, weed, torch, rays, leafIn, leafEdge, patch, bath, flame, steam; Sign title, big, bigName, eq, eq2, step; double phase, lampX = -4; int leaf, round; readonly double[] rise = new double[16];
        public Grade8Trail Trail => trail; bool Measuring => kind.Index == 0; bool Starch => kind.Index == 1; int Now => Bubbles(away.Value, water.Index, lamp.Index == 0);

        public override string Id => "photosynthesis-lab";
        public override string Title => "Photosynthesis: light, bubbles and the starch test";
        public override string Topic => "Photosynthesis and respiration";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how light changes the rate of photosynthesis, and test a leaf for starch.";
        public override string[] Method => new[] { "Put the lamp 60 cm from the pondweed. Count the oxygen bubbles in one minute and record.", "Move the lamp closer, a little at a time. Record each time.", "Switch the lamp off. Then add baking soda, which gives the plant more carbon dioxide.", "Choose Starch test, and put the steps in the right order.", "Choose Explain, and name everything that the plant needs and makes." };
        public override (string, string)[] Variables => new[] { ("Independent", "The distance of the lamp, so the amount of light"), ("Dependent", "The number of oxygen bubbles in one minute"), ("Controlled", "The pondweed, the temperature and the amount of water") };
        public override string[] Safety => new[] { "Alcohol burns. Switch the flame off, and heat it only in a bath of hot water.", "Iodine stains skin and clothes.", "Keep the lamp and its plug away from the water." };
        public override string Model => "Every bubble counts as the same size here. Real bubbles differ, and the heat of a real lamp also warms the water, so put a glass of water between them.";

        protected override void Build()
        {
            Paper(); title = Words("", 0, 3.25, 0.38); bigName = Words("oxygen bubbles in one minute", 4.6, 1.6, 0.25, "475569"); big = Words("", 4.6, 0.8, 0.8, "0369A1"); eq = Words("", 0, -3.0, 0.36, "15803D"); eq2 = Words("", 0, -3.45, 0.27, "475569"); step = Words("", -3.3, -2.9, 0.28, "475569");
            pool = Pen("DBEAFE", 0.02); weed = Pen("15803D", 0.035); glassJar = Pen("475569", 0.04); torch = Pen("F59E0B", 0.04); rays = Pen("FACC15", 0.03); leafIn = Pen("16A34A", 0.03); patch = Pen("FDE68A", 0.035); leafEdge = Pen("14532D", 0.04); bath = Pen("475569", 0.03); flame = Pen("F97316", 0.03); steam = Pen("DBEAFE", 0.02);
            kind = Choice("kind", "What to do", Kinds, () => { if (Measuring) Tell(); else New(); }); away = Slider("away", "Distance of the lamp", 10, 60, 10, 60, "cm", Tell); lamp = Choice("lamp", "Lamp", new[] { "On", "Off" }, Tell); water = Choice("water", "Water", Waters, Tell); away.Visible = lamp.Visible = water.Visible = () => Measuring;
            trail = new Grade8Trail(this, Random, () => !Measuring, "Next one", New) { Ending = () => Starch ? Leaves[leaf].why : "" }; Read("Oxygen", () => Measuring ? Now + " bubbles/min" : "–"); Read("Light", () => !Measuring ? "–" : lamp.Index == 1 ? "None" : away.Value <= 20 ? "Bright" : away.Value <= 40 ? "Medium" : "Weak");
            Table.Columns = new[] { new Column("Lamp"), new Column("Distance", "cm", 0), new Column("Water"), new Column("Bubbles", "per min", 0) }; Table.Needed = 4; Table.MaxRows = 10; for (int i = 0; i < 16; i++) rise[i] = i / 16.0; Tell(); Ask();
        }
        void Tell() => Message = lamp.Index == 1 ? "No light, no photosynthesis: the pondweed gives off no oxygen." : water.Index == 1 ? "Baking soda gives the plant more carbon dioxide, so it makes oxygen faster." : away.Value >= 50 ? "The light is weak. Count the bubbles, and move the lamp closer." : "More light gives the plant more energy, so the bubbles come faster.";

        public void New() { if (Starch) Test(round++ % 4); else Make(round++ % 3); }
        /// <summary>The starch test on one of the leaves.</summary>
        public void Test(int which)
        {
            leaf = which; var l = Leaves[which]; trail.Clear();
            trail.Add("You want to know whether it has starch. What do you do first?", "boiling water kills the leaf and lets the iodine in later.", "Put the leaf in boiling water for a minute", ("Drop iodine straight onto the leaf", "Iodine can't get through the waxy skin, and the green colour would hide the result."), ("Dry the leaf in an oven", "A dry leaf cracks. First the cells must be opened."));
            trail.Add("The leaf is still green. What is next?", "the flame is off, because alcohol burns. Hot water is hot enough.", "Switch off the flame. Warm the leaf in alcohol, in a bath of hot water", ("Heat the alcohol over the flame", "Alcohol vapour catches fire at once."), ("Paint the leaf white", "The green colour must come out, not be covered."));
            trail.Add("What does the alcohol do?", "it takes out the chlorophyll, and the leaf turns pale.", "It takes the chlorophyll out of the leaf", ("It makes starch in the leaf", "Starch is made in the light, on the living plant."), ("It cleans the dust off", "Look at the colour of the leaf before and after."));
            trail.AddOrder("Rinse the leaf and add iodine. What will you see?", new[] { "the whole leaf turns blue-black.", "the whole leaf stays yellow-brown.", "only a part turns blue-black." }[l.shows], new[] { "All of it blue-black", "All of it yellow-brown", "Only a part blue-black" }, l.shows, $"This leaf {l.from}. Where could it make starch?");
            var no = Leaves.Where(o => o.end != l.end).OrderBy(_ => Random.Next()).Take(2); trail.Add("What is the conclusion?", $"{char.ToLowerInvariant(l.end[0])}{l.end.Substring(1)}.", l.end, no.Select(o => (o.end, "That is the conclusion for another leaf. Read what happened to this one.")).ToArray());
            trail.Start($"This leaf {l.from}.");
        }
        /// <summary>0 what goes in, 1 what comes out, 2 why it matters.</summary>
        public void Make(int which)
        {
            trail.Clear();
            if (which == 0)
            {
                trail.Add("Which two substances does a plant take in for photosynthesis?", "carbon dioxide and water.", "Carbon dioxide and water", ("Oxygen and water", "Oxygen is what it gives off."), ("Carbon dioxide and soil", "A plant does not eat soil. What do its roots take up from it?"));
                trail.Add("How do they get into the leaf?", "carbon dioxide comes in through tiny openings, and water comes up from the roots.", "Carbon dioxide through openings in the leaf, water through the roots", ("Both through the roots", "Carbon dioxide is a gas in the air."), ("Both through the flowers", "Flowers make seeds. Which part has the tiny openings?"));
                trail.Add("Where does the energy come from, and what catches it?", "chlorophyll absorbs the energy of light.", "From light, caught by chlorophyll", ("From the soil, caught by the roots", "The roots take up water and minerals, not energy."), ("From the oxygen in the air", "Why do no bubbles come in the dark?"));
            }
            else if (which == 1)
            {
                trail.Add("Which two substances does a plant make?", "glucose and oxygen.", "Glucose and oxygen", ("Glucose and carbon dioxide", "Carbon dioxide goes in. What were the bubbles?"), ("Starch and water", "Water goes in. Starch is made later, from glucose."));
                trail.Add("Which word equation is right?", "carbon dioxide + water → glucose + oxygen.", "carbon dioxide + water → glucose + oxygen", ("glucose + oxygen → carbon dioxide + water", "That is the other way round: it is respiration."), ("oxygen + water → glucose + carbon dioxide", "The plant takes in carbon dioxide and gives off oxygen."));
                trail.Add("What does the plant do with the glucose?", "it uses some for energy and growth, and stores the rest as starch.", "It uses some for energy and stores the rest as starch", ("It gives all of it off as a gas", "Glucose is a sugar, not a gas."), ("It sends it into the soil", "Plants keep it: think of a potato."));
            }
            else
            {
                trail.Add("Why do animals need photosynthesis?", "it makes their food and the oxygen that they breathe.", "It makes food and oxygen for them", ("It makes carbon dioxide for them", "Animals give that off. They don't need it."), ("They do it themselves in their skin", "Animals have no chlorophyll."));
                trail.Add("The lamp is moved closer, and more bubbles come. Why?", "more light gives more energy, so photosynthesis is faster.", "More light gives more energy for photosynthesis", ("The water boils", "Water boils at 100 °C. This is far cooler."), ("The plant grows more leaves in that minute", "The leaves stay the same. What do they get more of?"));
                trail.Add("Why are leaves thin and flat?", "a flat leaf catches much light, and gases move through it quickly.", "To catch much light and let gases in quickly", ("To be light enough to fly", "A leaf stays on the plant. What does it need to catch?"), ("To keep the rain off the soil", "That may happen, but it is not what the leaf needs."));
            }
            trail.Start();
        }

        static readonly V3[] Leaf = Enumerable.Range(0, 30).Select(i => { double t = i / 15.0; bool up = t < 1; double x = up ? t : 2 - t, y = 0.95 * Math.Pow(Math.Sin(Math.PI * Math.Pow(x, 0.8)), 0.9); return new V3(3.9 * (x - 0.5), up ? y : -y, 0); }).ToArray();
        protected override void Tick(double dt)
        {
            Camera(); phase += dt; bool test = Starch, m = !test; foreach (var s in new[] { glassJar, pool, weed, torch }) s.Visible = m; rays.Visible = m && lamp.Index == 0; big.Visible = bigName.Visible = m && Measuring; foreach (var s in new[] { leafIn, leafEdge, bath }) s.Visible = test; step.Visible = test; Scene.Dots.Clear();
            if (m)
            {
                flame.Visible = steam.Visible = patch.Visible = false; title.Text = "Pondweed in a beaker of water"; eq.Visible = eq2.Visible = true; bool tell = Measuring || round > 0 && trail.Finished; eq.Text = tell ? "carbon dioxide + water → glucose + oxygen" : "? + ? → ? + ?"; eq2.Text = "with energy from light, caught by chlorophyll";
                double want = -1.5 - 0.075 * away.Value; lampX = Ease(lampX, want, 5, dt); Rect(pool, -0.72, -2.3, 2.52, 1.3); pool.Colour = water.Index == 1 ? "E0E7FF" : "DBEAFE"; Draw(glassJar, new[] { Seg(-0.75, 2.0, -0.75, -2.35), Seg(-0.75, -2.35, 2.55, -2.35), Seg(2.55, -2.35, 2.55, 2.0) }, 0.1);
                var w = new List<(V3, V3)>(); for (int k = 0; k < 9; k++) { double y = -2.3 + 0.27 * k, sway = 0.06 * Math.Sin(phase * 1.3 + k * 0.5); V3 a = new V3(0.9 + sway, y, 0), b = new V3(0.9 + 0.06 * Math.Sin(phase * 1.3 + (k + 1) * 0.5), y + 0.28, 0); w.Add((a, b)); foreach (int q in new[] { -1, 1 }) { w.Add((b, b + new V3(q * (0.75 - 0.04 * k), 0.2, 0))); w.Add((b, b + new V3(q * (0.55 - 0.03 * k), -0.06, 0))); } } Draw(weed, w, 0.09);
                torch.Colour = lamp.Index == 0 ? "F59E0B" : "94A3B8"; Draw(torch, new[] { Seg(lampX, -2.35, lampX, 0.4), Seg(lampX - 0.5, -2.35, lampX + 0.5, -2.35), Seg(lampX, 0.4, lampX + 0.35, 0.15), Seg(lampX, 0.75, lampX + 0.55, 0.5), Seg(lampX, 0.0, lampX + 0.55, -0.15), Seg(lampX + 0.02, 0.0, lampX + 0.02, 0.75) }, 0.12); double wide = 0.02 + 0.5 * Math.Min(0.16, 3.2 / away.Value); Draw(rays, new[] { Seg(lampX + 0.6, 0.35, -0.85, 0.9), Seg(lampX + 0.6, 0.18, -0.85, 0.18), Seg(lampX + 0.6, 0.0, -0.85, -0.6) }, wide);
                int n = Measuring ? Now : 24; big.Text = n.ToString(); int show = n == 0 ? 0 : 2 + n * 14 / 60; for (int i = 0; i < 16; i++) { rise[i] += dt * (0.12 + n * 0.012) * (1 + 0.2 * (i % 3)); if (rise[i] > 1) rise[i] -= 1; if (i < show) Ball(0.9 + 0.25 * Math.Sin(i * 2.4) + 0.08 * Math.Sin(phase * 4 + i), 0.1 + 1.15 * rise[i], 0.07, "7DD3FC", false, 0.1); } return;
            }
            // the leaf changes with each step: dull green, pale, and then the colours of iodine
            int d = trail.Done; var l = Leaves[leaf]; title.Text = l.name; eq.Visible = eq2.Visible = false; string green = "16A34A", dull = "4D7C0F", pale = "FEF9C3", none = "D9A441", starch = "1E1B4B"; string main = d == 0 ? green : d == 1 ? dull : d < 4 ? pale : l.shows == 1 ? none : starch;
            leafIn.Fill(Leaf.Select(p => p * 1.25 + new V3(2.6, 0.4, 0)).ToArray(), new V3(0, 0, -1)); leafIn.Colour = main; patch.Visible = l.shows == 2 && (d >= 4 || leaf == 3 && d < 2 || leaf == 2 && d == 0);
            if (leaf == 3) { leafIn.Colour = d >= 4 ? none : d < 2 ? "F7FEE7" : pale; patch.Fill(Leaf.Select(p => p * 0.85 + new V3(2.6, 0.4, 0)).ToArray(), new V3(0, 0, -1)); patch.Colour = d >= 4 ? starch : d == 0 ? green : dull; } else if (patch.Visible) { Rect(patch, 2.1, -0.85, 3.1, 1.6); patch.Colour = d == 0 ? "CBD5E1" : none; }
            var e = new List<(V3, V3)>(); var o = Leaf.Select(p => p * 1.25 + new V3(2.6, 0.4, 0)).ToArray(); for (int i = 0; i < o.Length; i++) e.Add((o[i], o[(i + 1) % o.Length])); e.Add(Seg(0.17, 0.4, -0.35, 0.3)); Draw(leafEdge, e, 0.06); leafEdge.Colour = d >= 4 ? "78716C" : "14532D";
            bool tub = d == 2 || d == 3; steam.Visible = d > 0 && d < 4; Rect(steam, -5.0, -1.6, -1.9, 0.6); steam.Colour = d == 3 ? "BBF7D0" : tub ? "E0F2FE" : "BFDBFE"; flame.Visible = d == 1; double f = 0.5 + 0.08 * Math.Sin(phase * 15); flame.Fill(new[] { new V3(-3.8, -2.5, 0), new V3(-3.7, -2.1, 0), new V3(-3.45, -2.5 + f, 0), new V3(-3.2, -2.1, 0), new V3(-3.1, -2.5, 0) }, new V3(0, 0, -1));
            bath.Visible = d > 0; Draw(bath, d < 4 ? new[] { Seg(-5.05, 1.1, -5.05, -1.65), Seg(-5.05, -1.65, -1.85, -1.65), Seg(-1.85, -1.65, -1.85, 1.1) } : new[] { Seg(-4.1, 1.5, -2.9, 1.5), Seg(-4.1, 1.5, -4.1, 0.3), Seg(-2.9, 1.5, -2.9, 0.3), Seg(-4.1, 0.3, -2.9, 0.3), Seg(-3.5, 0.3, -3.5, -0.4) }, 0.09); step.Text = new[] { "", "1. boiling water", "2. alcohol, flame off", "2. the green comes out", "3. rinse, then iodine", "3. rinse, then iodine" }[Math.Min(5, d)]; step.Visible = d > 0; if (d >= 4) Ball(-3.5, -0.75 - 0.4 * (phase % 1), 0.09, "92400E");
        }

        protected override Cell[] Measure()
        {
            if (!Measuring) { Message = "Choose Light and bubbles to record."; return null; } string on = lamp.Index == 0 ? "On" : "Off"; if (Table.Rows.Any(r => r[0].Text == on && r[1].Number == away.Value && r[2].Text == Waters[water.Index])) { Message = "You already have this row. Change one thing."; return null; }
            Message = "Recorded. Change only one thing for the next row."; return new Cell[] { on, away.Value, Waters[water.Index], Now };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Needed and made", Marks = 4, Ask = "Complete the word equation of photosynthesis.",
                Gaps = new Gaps { Heads = new[] { "The plant takes in", "The plant makes" }, Rows = new[] { "[0] from the air | [2], a sugar", "[1] from the soil | [3], a gas" }, All = new[] { new Gap("carbon dioxide", "oxygen", "nitrogen") { Help = "We breathe it out." }, new Gap("water", "glucose", "chlorophyll") { Help = "The roots take it up." }, new Gap("glucose", "starch", "water") { Help = "The leaf makes this first. Starch is made from it later." }, new Gap("oxygen", "carbon dioxide", "steam") { Help = "It was in the bubbles." } } }, Why = "Name both substances that go in. Light gives the energy, and chlorophyll catches it."
            });
            Questions.Add(new Question
            {
                Concept = "Conclusion", Marks = 2, Ask = "Which conclusion fits your rows with the lamp on?", Options = new[] { "The closer the lamp, the faster the photosynthesis", "The closer the lamp, the slower the photosynthesis", "The distance makes no difference", "Pondweed likes lamps" }, Why = "Closer means brighter light, and more bubbles each minute.",
                Slips = { new Slip { Option = 3, Code = "no-relation", Help = "A conclusion names both variables." } }
            });
            Questions.Add(new Question
            {
                Concept = "Testing for starch", Marks = 2, Ask = "What does it mean when iodine turns blue-black on a leaf?", Options = new[] { "The leaf has starch", "The leaf has chlorophyll", "The leaf has oxygen", "The leaf has no starch" }, Why = "Starch turns iodine from yellow-brown to blue-black.",
                Slips = { new Slip { Option = 1, Code = "iodine-chlorophyll", Help = "The alcohol took out the chlorophyll before the iodine was added." }, new Slip { Option = 3, Code = "iodine-reversed", Help = "Without starch the iodine stays yellow-brown." } }
            });
            Questions.Add(new Question
            {
                Concept = "Safety", Marks = 2, Ask = "Why is the alcohol heated in a water bath and not over a flame?", Options = new[] { "Alcohol catches fire easily", "Water makes the leaf greener", "The flame makes starch", "Alcohol can't get hot" }, Why = "Switch off the flame before you open the alcohol.",
                Slips = { new Slip { Option = 3, Code = "alcohol-cold", Help = "It boils at 78 °C, and its vapour burns." } }
            });
        }
    }

    /// <summary>Grade 8, respiration: the lime water test, and respiration beside photosynthesis.</summary>
    public class RespirationTest : Grade8Scene
    {
        /// <summary>Gives is whether carbon dioxide comes out of the flask.</summary>
        public static readonly (string name, bool gives, string why)[] All =
        {
            ("Germinating seeds", true, "Living seeds respire, and give off carbon dioxide."), ("Boiled seeds", false, "Boiling killed the seeds. Dead seeds don't respire."), ("The air that you breathe out", true, "Your cells respire, and you breathe the carbon dioxide out."),
            ("Fresh air", false, "Fresh air has very little carbon dioxide, less than a tenth of 1 %."), ("A plant in the dark", true, "Plants respire too, and in the dark no photosynthesis uses up the carbon dioxide."), ("A plant in bright light", false, "The plant respires, but photosynthesis uses up the carbon dioxide faster.")
        };
        public static readonly string[] Kinds = { "Test with lime water", "Explain" };
        LabChoice kind, what; LabButton wait; Grade8Trail trail; Shape flask, tube, lime, inside, arrows; Sign title, name, limeName, eq, eq2; double hour = -1, phase; int round;
        public Grade8Trail Trail => trail; bool Testing => kind.Index == 0; public bool Milky => hour >= 1 && All[what.Index].gives;

        public override string Id => "respiration-lime-water";
        public override string Title => "Respiration: who turns lime water milky?";
        public override string Topic => "Photosynthesis and respiration";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use lime water to find out which things respire, and compare respiration with photosynthesis.";
        public override string[] Method => new[] { "Put germinating seeds in the flask. Wait one hour and look at the lime water. Record it.", "Do the same with boiled seeds. They are the control: everything is the same, but they are dead.", "Test the other samples, the plant in the dark and in the light too.", "Choose Explain, and put respiration beside photosynthesis." };
        public override (string, string)[] Variables => new[] { ("Independent", "What is in the flask"), ("Dependent", "Whether the lime water turns milky"), ("Controlled", "The amount of lime water, the time and the temperature") };
        public override string[] Safety => new[] { "Lime water irritates the eyes. Wear safety glasses.", "Blow out through the straw, and never suck in." };
        public override string Model => "One hour takes four seconds. In a real test the lime water also turns slightly cloudy from the air alone, if you wait for a day.";

        protected override void Build()
        {
            Paper(); title = Words("", 0, 3.25, 0.38); name = Words("", -3.2, -2.75, 0.3, "475569"); limeName = Words("", 3.0, -2.75, 0.3, "475569"); eq = Words("", 0, -3.25, 0.34, "B45309"); eq2 = Words("", 0, 2.7, 0.27, "475569"); flask = Pen("475569", 0.05); tube = Pen("94A3B8", 0.04); lime = Pen("E0F2FE", 0.02); inside = Pen("15803D", 0.035); arrows = Pen("B45309", 0.06);
            kind = Choice("kind", "What to do", Kinds, () => { hour = -1; if (Testing) Tell(); else New(); }); what = Choice("what", "In the flask", All.Select(a => a.name).ToArray(), () => { hour = -1; Tell(); }); what.Visible = () => Testing; wait = Button("wait", "Wait one hour", () => { hour = 0; Message = "The gas from the flask bubbles through the lime water."; }, true); wait.Visible = () => Testing && hour < 0;
            trail = new Grade8Trail(this, Random, () => !Testing, "Next one", New); Read("Time", () => hour < 0 ? "0 min" : Num(Math.Floor(60 * Math.Min(1, hour)), 0) + " min"); Read("Lime water", () => Milky ? "Milky" : hour > 0.4 && All[what.Index].gives ? "Cloudy" : "Clear");
            Table.Columns = new[] { new Column("In the flask"), new Column("Lime water"), new Column("Carbon dioxide") }; Table.Needed = 4; Table.MaxRows = 6; Tell(); Ask();
        }
        void Tell() => Message = $"In the flask: {char.ToLowerInvariant(All[what.Index].name[0])}{All[what.Index].name.Substring(1)}. Will the lime water turn milky? Predict, then wait one hour.";

        public void New() => Make(round++ % 3);
        /// <summary>0 what respiration is, 1 respiration and photosynthesis, 2 the control of the test.</summary>
        public void Make(int which)
        {
            trail.Clear(); what.Index = which == 2 ? 1 : which == 1 ? 4 : 0; hour = 1;
            if (which == 0)
            {
                trail.Add("What is respiration?", "cells get energy from glucose, with oxygen.", "Cells release energy from glucose", ("Breathing air in and out", "Breathing moves the air. Respiration happens in every cell."), ("Making food with light", "That is photosynthesis."));
                trail.Add("Which word equation is right?", "glucose + oxygen → carbon dioxide + water + energy.", "glucose + oxygen → carbon dioxide + water + energy", ("carbon dioxide + water → glucose + oxygen", "That is photosynthesis."), ("glucose + carbon dioxide → oxygen + energy", "You breathe oxygen in and carbon dioxide out."));
                trail.Add("Which living things respire?", "plants, animals and micro-organisms, all the time.", "All living things, day and night", ("Only animals", "Look at the plant in the dark: its lime water turned milky."), ("Plants only at night", "Plants respire all day too. In the light, photosynthesis hides it."));
            }
            else if (which == 1)
            {
                trail.Add("When does a plant do photosynthesis, and when does it respire?", "photosynthesis needs light, and respiration never stops.", "Photosynthesis in the light, respiration always", ("Photosynthesis by day, respiration only at night", "A plant needs energy by day too, so it respires all the time."), ("Both only in the light", "Look at the plant in the dark."));
                trail.Add("What happens to the energy?", "photosynthesis stores the energy of light in glucose, and respiration releases it.", "Photosynthesis stores it and respiration releases it", ("Both release it", "Where would the energy in the glucose come from?"), ("Respiration stores it in oxygen", "The energy is in the glucose."));
                trail.Add("What goes in for respiration, and comes out of photosynthesis?", "glucose and oxygen: each one makes what the other needs.", "Glucose and oxygen", ("Carbon dioxide and water", "Those come out of respiration."), ("Light and chlorophyll", "Those are needed, but they are not made."));
            }
            else
            {
                trail.Add("Why do you also test boiled seeds?", "they show that the living seeds cause the change, and not the flask or the air.", "To compare: everything is the same, but they are dead", ("Boiled seeds grow faster", "They are dead. They don't grow at all."), ("To use up the lime water", "A control test has a purpose. What is the only difference?"));
                trail.Add("What does milky lime water show?", "there is carbon dioxide.", "Carbon dioxide", ("Oxygen", "A glowing splint tests for oxygen."), ("Energy", "You feel energy as heat. Lime water tests for a gas."));
                trail.Add("Germinating seeds in a flask also get warm. Why?", "a part of the energy from respiration is heat.", "Respiration releases some of its energy as heat", ("The seeds do photosynthesis", "They have no green leaves yet, and photosynthesis takes energy in."), ("The lime water is hot", "The lime water is in the other tube."));
            }
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            Camera(); phase += dt; if (hour >= 0 && hour < 1) { hour = Math.Min(1, hour + dt / 4); if (hour >= 1 && Testing) Message = (All[what.Index].gives ? "Milky: there is carbon dioxide. " : "Still clear: almost no carbon dioxide. ") + All[what.Index].why; } var a = All[what.Index]; double h = Math.Max(0, hour); Scene.Dots.Clear();
            title.Text = Testing ? "The lime water test" : "Respiration in living cells"; name.Text = a.name; limeName.Text = "lime water"; eq.Text = Testing || trail.Done > 1 ? "glucose + oxygen → carbon dioxide + water + energy" : "glucose + oxygen → ?"; eq2.Text = what.Index == 4 ? "the room is dark" : what.Index == 5 ? "the lamp is on" : ""; eq2.Visible = eq2.Text != "";
            Draw(flask, new[] { Seg(-3.6, 1.9, -3.6, 0.9), Seg(-3.6, 0.9, -5.2, -2.3), Seg(-5.2, -2.3, -1.2, -2.3), Seg(-1.2, -2.3, -2.8, 0.9), Seg(-2.8, 0.9, -2.8, 1.9), Seg(-3.65, 1.75, -2.75, 1.75), Seg(2.2, 1.6, 2.2, -2.1), Seg(2.2, -2.1, 2.5, -2.35), Seg(2.5, -2.35, 3.5, -2.35), Seg(3.5, -2.35, 3.8, -2.1), Seg(3.8, -2.1, 3.8, 1.6) }, 0.09); Draw(tube, new[] { Seg(-3.2, 1.3, -3.2, 2.3), Seg(-3.2, 2.3, 3.0, 2.3), Seg(3.0, 2.3, 3.0, -1.7) }, 0.1); lime.Colour = a.gives ? Mix("BAE6FD", "CBD5E1", h) : "BAE6FD"; Rect(lime, 2.24, -2.2, 3.76, 0.5);
            var w = new List<(V3, V3)>(); int k = what.Index; inside.Visible = k > 3 || k == 2; if (k > 3) { w.Add(Seg(-3.2, -2.25, -3.2, -0.2)); for (int i = 0; i < 4; i++) foreach (int q in new[] { -1, 1 }) { double y = -1.7 + 0.45 * i; w.Add(Seg(-3.2, y, -3.2 + q * (0.85 - 0.16 * i), y + 0.3)); w.Add(Seg(-3.2 + q * (0.85 - 0.16 * i), y + 0.3, -3.2 + q * 0.3, y + 0.28)); } inside.Colour = k == 4 ? "14532D" : "16A34A"; } else if (k == 2) { for (int i = 0; i < 3; i++) { double x = -4.3 + ((phase * 0.5 + i / 3.0) % 1) * 1.9, y = -1.5 + 0.35 * i; w.AddRange(Head(new V3(x - 0.3, y, 0), new V3(x, y, 0), 0.25)); w.Add(Seg(x - 0.6, y, x, y)); } inside.Colour = "64748B"; } if (w.Count > 0) Draw(inside, w, 0.09);
            if (k < 2) for (int i = 0; i < 22; i++) { double x = -4.75 + i % 11 * 0.31, y = -2.1 + i / 11 * 0.27; Ball(x + (i / 11) * 0.14, y, 0.14, k == 0 ? "A3A380" : "78716C", false, 0.1); if (k == 0 && i % 2 == 0) Ball(x + 0.05, y + 0.22 + 0.05 * (i % 3), 0.06, "4ADE80", false, 0.12); }
            arrows.Visible = hour > 0 && hour < 1; if (arrows.Visible) { var v = new List<(V3, V3)>(); for (int i = 0; i < 4; i++) { double s = (phase * 0.8 + i / 4.0) % 1, x = -3.0 + 5.9 * s; v.AddRange(Head(new V3(x - 0.3, 2.3, 0), new V3(x, 2.3, 0), 0.24)); } Draw(arrows, v, 0.06); for (int i = 0; i < 7; i++) { double s = (phase * 0.7 + i / 7.0) % 1; Ball(3.0 + 0.25 * Math.Sin(i * 2.1 + phase * 3), -1.7 + 2.1 * s, 0.07, "FFFFFF", false, 0.1); } }
        }

        protected override Cell[] Measure()
        {
            if (!Testing) { Message = "Choose the test to record."; return null; } if (hour < 1) { Message = "Wait one hour first."; return null; } var a = All[what.Index]; if (Table.Rows.Any(r => r[0].Text == a.name)) { Message = "You already have this row. Put something else in the flask."; return null; }
            Message = "Recorded. " + a.why; return new Cell[] { a.name, a.gives ? "Milky" : "Clear", a.gives ? "Yes" : "Almost none" };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Two processes", Marks = 4, Ask = "Compare the two processes.",
                Gaps = new Gaps { Heads = new[] { "", "Photosynthesis", "Respiration" }, Rows = new[] { "Takes in | carbon dioxide and water | [0]", "When | [1] | [2]", "Energy | is stored in glucose | [3]" }, All = new[] { new Gap("glucose and oxygen", "carbon dioxide and water") { Help = "What do you eat and breathe in?" }, new Gap("only in light", "always", "only at night") { Help = "Without a lamp there were no bubbles." }, new Gap("always", "only in light", "only at night") { Help = "Living things need energy all the time." }, new Gap("is released", "is stored in glucose") { Help = "Your muscles use it." } } }, Why = "Each process makes what the other one needs."
            });
            Questions.Add(new Question
            {
                Concept = "The control", Marks = 2, Ask = "Which row shows that the living seeds make the carbon dioxide?", Options = new[] { "The boiled seeds: the lime water stayed clear", "The fresh air: the lime water stayed clear", "The air that you breathe out: it turned milky", "No row can show it" }, Why = "Only one thing differs from the germinating seeds: the boiled seeds are dead.",
                Slips = { new Slip { Option = 1, Code = "wrong-control", Help = "There are no seeds in that flask, so more than one thing changed." } }
            });
            Questions.Add(new Question
            {
                Concept = "Breathing and respiration", Marks = 2, Ask = "What is the difference between breathing and respiration?", Options = new[] { "Breathing moves air, and respiration releases energy in the cells", "There is no difference", "Breathing is for animals, and respiration is for plants", "Respiration happens only in the lungs" }, Why = "Breathing brings the oxygen in. The cells use it.",
                Slips = { new Slip { Option = 1, Code = "breathing-respiration", Help = "Seeds have no lungs, but they respire." }, new Slip { Option = 3, Code = "lungs-only", Help = "Every cell of your body needs energy." } }
            });
            Questions.Add(new Question
            {
                Concept = "Plants in the light", Marks = 2, Ask = "A plant in bright light respires. Why does the lime water stay clear?", Options = new[] { "Photosynthesis uses up the carbon dioxide faster than respiration makes it", "Plants don't respire in the light", "The light destroys the lime water", "Plants give off only water" }, Why = "In bright light a plant takes in more carbon dioxide than it gives off.",
                Slips = { new Slip { Option = 1, Code = "no-respiration-day", Help = "Every living cell respires all the time." } }
            });
        }
    }
}
