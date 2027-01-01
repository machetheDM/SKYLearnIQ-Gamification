using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, mining of mineral resources (7.9 % of the Terms 3 and 4 exam, a third of it explanations, see
    /// docs/natural-sciences-grade-9-plan.md). One load of ore goes through the plant from the mine to the metal; then the learner
    /// chooses the way to separate three ores by what makes the mineral different from the waste rock; then weighs up a mine.
    /// </summary>
    public class Ns9OreToMetal : Experiment, IGrade9
    {
        public static readonly string[] Jobs = { "From ore to iron", "Separate it", "A mine comes to town" }; static readonly string[] Chain = { "Mine the\nore", "Crush and\nmill it", "Separate the\nmineral", "Smelt it in\na furnace", "Refine and\nuse the metal" };
        LabChoice job; Ns9Steps steps; Ns9Cards cards; int solved; double t, x; readonly HashSet<int> seen = new HashSet<int>();
        readonly List<Shape> plant = new List<Shape>(), bath = new List<Shape>(); Shape drumA, magnet, fire, bars, waste, grains, good, water, tub, hood; Prop cart, loadA; Emitter smoke; Sign name, goodName, wasteName; readonly Sign[] tags = new Sign[4]; readonly List<Prop> town = new List<Prop>();

        public override string Id => "ns9-ore-to-metal";
        public override string Title => "From ore to metal";
        public override string Topic => "Mining of mineral resources";
        public override string Subject => "Earth";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Take ore from the mine to the finished metal, choose the right way to separate three ores, and weigh up what a mine brings and what it costs.";
        public override string[] Method => new[] { "From ore to iron: choose what happens next, and watch the load move on.", "Separate it: ask what makes the mineral different from the waste rock.", "A mine comes to town: choose the best reason or the best plan.", "Write one benefit and one cost of mining in full sentences." };
        public override string Model => "Each step stands for a whole part of a large plant. Much of South Africa's iron ore comes from open mines near Sishen in the Northern Cape.";
        public override string[] Safety => new[] { "Old mines are dangerous: never go into one. The holes can fall in, and there can be poisonous gas and deep water." };
        public Ns9Steps Steps => steps; public int Solved => solved;

        protected override void Build()
        {
            Scene.Room = "GridLand"; Shape P(List<Shape> l, string c, params (V3, V3)[] b) { var s = Scene.Shape(c).Boxes(b); l.Add(s); return s; }
            cart = Scene.Add("MomentumCocopan"); cart.Scale = 0.85; P(plant, "475569", Ns9Draw.Box(0, 0.05, 0, 13.4, 0.06, 0.1), Ns9Draw.Box(0, 0.05, 0.75, 13.4, 0.06, 0.1));
            P(plant, "B08D57", Ns9Draw.Box(-6.1, 0.55, 2.4, 2.4, 1.1, 1.5), Ns9Draw.Box(-6.4, 1.35, 2.7, 1.5, 0.6, 1)); P(plant, "334155", Ns9Draw.Box(-3.2, 1.9, 1.9, 1.5, 1.2, 1.1), Ns9Draw.Box(-3.8, 0.7, 1.5, 0.12, 1.4, 0.12), Ns9Draw.Box(-2.6, 0.7, 1.5, 0.12, 1.4, 0.12)); drumA = Scene.Shape("94A3B8"); drumA.Boxes(Enumerable.Range(0, 6).Select(i => { double a = Math.PI * i / 3; return Ns9Draw.Box(0.42 * Math.Cos(a), 0.42 * Math.Sin(a), 0, 0.2, 0.2, 0.5); })); drumA.At = new V3(-3.2, 1.9, 1.2); plant.Add(drumA);
            P(plant, "64748B", Ns9Draw.Box(-0.1, 2.0, 1.6, 2.0, 0.25, 0.6), Ns9Draw.Box(-1.0, 1.0, 1.6, 0.14, 2, 0.14), Ns9Draw.Box(0.8, 1.0, 1.6, 0.14, 2, 0.14)); magnet = P(plant, "DC2626", Ns9Draw.Box(-0.1, 1.65, 1.5, 1.1, 0.4, 0.5));
            P(plant, "7C2D12", Ns9Draw.Box(3.1, 1.2, 1.9, 1.7, 2.4, 1.2), Ns9Draw.Box(3.1, 2.7, 1.9, 1.1, 0.7, 0.9)); fire = P(plant, "FB923C", Ns9Draw.Box(3.1, 0.6, 1.27, 0.8, 0.6, 0.06)); fire.Bright = true; bars = P(plant, "CBD5E1", Enumerable.Range(0, 6).Select(i => Ns9Draw.Box(5.7 + 0.28 * (i % 3) - 0.28, 0.25 + 0.24 * (i / 3), 1.3, 0.24, 0.2, 1.1)).ToArray()); smoke = Scene.Emit(new Emitter { At = new V3(3.1, 3.1, 1.9), Speed = new V3(0.15, 0.5, 0), Life = 3, Size = 0.14, Grow = 0.12, Wander = 0.08, Alpha = 0.5, Colour = "6B7280" });
            // the second job: a tub with a mixed load
            tub = P(bath, "94A3B8", Ns9Draw.Box(-2.4, 1.3, 0, 0.12, 2.3, 1.6), Ns9Draw.Box(2.4, 1.3, 0, 0.12, 2.3, 1.6), Ns9Draw.Box(0, 0.18, 0, 4.9, 0.12, 1.6), Ns9Draw.Box(0, 1.3, 0.8, 4.9, 2.3, 0.08)); water = P(bath, "93C5FD", Ns9Draw.Box(0, 1.15, 0, 4.65, 1.8, 1.45)); water.Alpha = 0.4; hood = P(bath, "DC2626", Ns9Draw.Box(-0.5, 0, 0, 1, 0.45, 0.6), Ns9Draw.Box(0.5, 0, 0, 1, 0.45, 0.6)); grains = Scene.Shape("8A7B68"); good = Scene.Shape("334155"); bath.Add(grains); bath.Add(good); goodName = Scene.Label("", 0, 0, 0, 0.27); wasteName = Scene.Label("Waste rock", 3.5, 0.5, -0.5, 0.27);
            town.Add(Scene.Add("GridHouse", 2.1, 0, 0.4)); town.Add(Scene.Add("GridHouse", 4.4, 0, 1.4)); foreach (var h in town) h.Scale = 1.15; loadA = Scene.Add("Truck", -1.9, 0, -1.0, 180); loadA.Scale = 0.33; waste = P(new List<Shape>(), "A8814F", Ns9Draw.Box(-4.6, 0.6, 2.3, 3.6, 1.2, 2), Ns9Draw.Box(-4.6, 1.5, 2.3, 2.4, 0.6, 1.4)); name = Scene.Label("", 0, 0.2, -1.6, 0.3);
            cards = new Ns9Cards(Scene, new V3(0, 5.6, -0.5)); job = Choice("job", "What to do", Jobs, Open); steps = new Ns9Steps(this, Random) { End = () => { solved++; seen.Add(job.Index); return steps.Went; } };
            Button("next", "Next", () => { job.Index = (job.Index + 1) % 3; Open(); }, true).Visible = () => steps.Finished; Open(); Ask();
        }

        public static readonly string[] Ways = { "With a strong magnet", "By washing: heavy grains sink first", "By flotation: the mineral sticks to bubbles" };
        void Open()
        {
            t = 0; x = -6; cards.Set(job.Index == 0 ? Chain : new string[0]); Ns9Move Way(string ore, string fact, int right, string line) => Ns9Steps.Ordered($"{ore}: {fact} How do you separate the mineral from the waste rock?", line, Ways, right, i => i == 0 ? "A magnet pulls only iron, nickel and cobalt, and a few of their minerals. Is this mineral magnetic?" : i == 1 ? "Washing works when the mineral is much heavier than the sand. Is that what you were told here?" : "Flotation works when the mineral sticks to soapy bubbles and the sand doesn't. Is that what you were told here?");
            if (job.Index == 0) steps.Begin(new[]
            {
                Ns9Steps.Move("There is iron ore in the ground. What must the miners do first?", "the ore is dug out of the ground. Near the surface this is an open mine, and deep down it is a shaft mine", "Blast and dig the ore out of the ground", ("Melt the mountain", "First the ore must come out. Heat comes much later."), ("Paint the iron", "There is no metal yet, only rock with iron in it.")),
                Ns9Steps.Move("The ore comes out in large rocks. What happens next?", "the ore is crushed and milled to a powder, to set the mineral grains free from the waste rock", "It is crushed and milled to a powder", ("It goes straight into cars and bridges", "This is still rock. The iron is locked up inside it."), ("It is refined", "Refining is the last step, when there is metal already.")),
                Ns9Steps.Move("In the powder, grains of mineral lie between grains of waste rock. What now?", "the mineral is separated from the waste. Iron minerals can be pulled out with a magnet", "Separate the mineral from the waste rock", ("Mix in more waste rock", "The waste rock is useless. Get rid of it."), ("Crush it once more", "The grains are free now. They must be taken apart from each other.")),
                Ns9Steps.Move("Iron oxide is iron joined to oxygen. How do you get the metal out?", "in a furnace, carbon from coke takes the oxygen away and leaves iron. This is smelting", "Heat it in a furnace with coke (carbon)", ("Wait until it rusts", "Rust is iron with oxygen. We want to take the oxygen away."), ("Wash it in cold water", "Water can't take the oxygen out of iron oxide.")),
                Ns9Steps.Move("The iron from the furnace still has other substances in it. What is the last step?", "the metal is refined to make it pure, and then shaped into useful things, such as steel", "Refine it to make it pure, and shape it", ("Throw it back into the mine", "All that work for nothing? This is almost pure metal."), ("Mix it with waste rock", "It must get purer, not dirtier."))
            });
            else if (job.Index == 1) steps.Begin(new[]
            {
                Way("Iron ore", "the mineral magnetite is magnetic, and the waste rock is not.", 0, "a magnet pulls the magnetite out, because it is magnetic"),
                Way("Gold", "gold grains are much denser than sand.", 1, "the heavy gold sinks first and the sand washes away. That is how gold panning works"),
                Way("Copper ore", "the copper mineral sticks to soapy bubbles, and the waste rock doesn't.", 2, "the mineral floats up with the bubbles, and the waste sinks")
            });
            else steps.Begin(new[]
            {
                Ns9Steps.Move("A company wants to open a mine near a small town. Which is a benefit for the people?", "a mine brings work, and the country can sell the minerals", "It brings jobs and money", ("It makes the river cleaner", "Mines often make river water dirty."), ("It gives farmers more land", "A mine takes land away from farms.")),
                Ns9Steps.Move("Which is a cost for the environment?", "open mines destroy the plants and the homes of animals, and leave a large hole", "Plants and the homes of animals are destroyed", ("The price of houses in the town changes", "That is a change for people. Think of nature."), ("More taxis drive to the town", "That is a small thing. What happens to the land where the mine is?")),
                Ns9Steps.Move("Water runs through the waste dump and becomes acid. What does this do to the river?", "acid water from a mine kills fish and plants, and people can't drink it", "It kills plants and fish, and people can't use the water", ("It makes the water safer to drink", "Acid water with metals in it is poisonous."), ("Nothing, because a river is large", "The Vaal and the Olifants rivers show that this is not true.")),
                Ns9Steps.Move("What should the company do when the mine closes?", "the land is filled in and planted again. This is called rehabilitation, and the law asks for it", "Fill in the holes and plant the land again", ("Leave everything and go to the next mine", "Then the holes and the acid water stay for the people of the town."), ("Put a fence round the hole and forget it", "A fence doesn't stop acid water, and it doesn't bring the plants back."))
            });
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; int j = job.Index, d = steps.Done; t += dt; Scene.Look(0, j == 0 ? phone ? 3.2 : 3.1 : 1.9, 0, j == 0 ? phone ? 22.5 : 21.5 : j == 1 ? 12 : 14, 0, j == 1 ? 8 : 7); cards.Show(d);
            foreach (var s in plant) s.Visible = j == 0; foreach (var s in bath) s.Visible = j == 1; foreach (var h in town) h.Visible = j == 2; loadA.Visible = j == 2; waste.Visible = j == 2; cart.Visible = j == 0 && d < 5;
            double[] stop = { -6, -3.2, -0.1, 3.1, 5.6, 5.6 }; x = Ease(x, d == 0 ? -6 : stop[Math.Min(d, 5) - 1], 2, dt); if (d == 0) x = -6; cart.At = new V3(x, 0.1, 0.35); cart["Ore"].Colour = d >= 4 ? "CBD5E1" : d == 3 ? "3B3F46" : null; cart["Ore"].Visible = d >= 1; drumA.Turn = new V3(0, 0, t * (d == 2 ? 200 : 20)); fire.Colour = d == 4 ? "FDE047" : "9A3412"; smoke.Rate = j == 0 && d == 4 ? 12 : 0; if (j != 0) smoke.Clear(); bars.Visible = j == 0 && d >= 5;
            name.Text = j == 0 ? new[] { "Iron ore in the ground", "Rocks of ore", "Powder", "Iron mineral", "Hot iron", "Iron bars" }[Math.Min(d, 5)] : j == 2 ? "A mine near a town" : ""; name.Visible = j != 1;
            goodName.Visible = wasteName.Visible = j == 1;
            if (j == 1)
            {
                int k = Math.Min(d, 3); if (k != phase) { phase = k; sep = 0; } int ore = Math.Max(0, k - 1); bool solvedOne = k > 0; if (solvedOne) sep = Math.Min(1, sep + dt * 0.5); int showing = solvedOne ? ore : 0; if (solvedOne && sep >= 1 && (wait += dt) > 1.6 && k < 3) { solvedOne = false; showing = k; } if (sep < 1) wait = 0;
                double s = solvedOne ? sep * sep * (3 - 2 * sep) : 0; var rnd = new Random(4); var w = new List<(V3, V3)>(); var g = new List<(V3, V3)>();
                for (int i = 0; i < 70; i++) { double gx = rnd.NextDouble() * 4.2 - 2.1, gy = showing == 0 ? 0.35 + 0.5 * rnd.NextDouble() : 0.4 + 1.5 * rnd.NextDouble(), gz = rnd.NextDouble() * 1.1 - 0.65; bool mineral = i % 3 == 0; double to = showing == 0 ? mineral ? 1.95 - 0.1 * (i % 2) : gy : showing == 1 ? mineral ? 0.3 : 1.2 + 0.6 * rnd.NextDouble() : mineral ? 2.05 : 0.3 + 0.25 * rnd.NextDouble(); double tx = showing == 0 && mineral ? gx * 0.42 : showing == 1 && !mineral ? gx * 0.5 + 1.1 : gx; (mineral ? g : w).Add(Ns9Draw.Box(gx + (tx - gx) * s, gy + (to - gy) * s, gz, 0.15, 0.13, 0.13)); }
                grains.Boxes(w); good.Boxes(g); good.Colour = new[] { "1F2937", "EAB308", "B45309" }[showing]; water.Visible = showing > 0; hood.Visible = showing == 0 && solvedOne; hood.At = new V3(0, 2.3, 0); goodName.Text = new[] { "Magnetite (iron)", "Gold", "Copper mineral" }[showing]; goodName.At = new V3(0, 3.0, -0.3); goodName.Colour = new[] { "1F2937", "A16207", "B45309" }[showing]; wasteName.At = new V3(0, -0.35, -1.2);
                Scene.Dots.Clear(); if (showing == 2 && solvedOne) for (int i = 0; i < 26; i++) { double up = (t * 0.8 + i * 0.137) % 1; Scene.Dots.Add(new Dot { At = new V3(-2 + 4 * ((i * 0.618) % 1), 0.3 + 1.75 * up, -0.4 + 0.3 * (i % 3)), Size = 0.07, Alpha = 0.7, Colour = "FFFFFF" }); }
            }
            else Scene.Dots.Clear();
        }
        int phase = -1; double sep, wait;

        void Ask()
        {
            Questions.Add(Ns9Ask.Order("From ore to metal", 4, "Put the steps from the ground to the metal in the right order.", "Mining, crushing and milling, separating, smelting, refining.", new[] { "The ore is mined.", "The ore is crushed and milled.", "The mineral is separated from the waste rock.", "The mineral is smelted in a furnace.", "The metal is refined." }, "The metal rusts."));
            Questions.Add(Ns9Ask.Table("The words of mining", 3, "Match each word with its meaning.", "A mineral is the useful substance. An ore is rock with enough of it to mine.", new[] { "Word", "Meaning" }, new[] { "Ore | [0]", "Smelting | [1]", "Refining | [2]" },
                Ns9Ask.Gap("It is still rock.", "rock with enough of a useful mineral to mine it", "heating a mineral to get the metal out", "making a metal pure"), Ns9Ask.Gap("It happens in a furnace.", "heating a mineral to get the metal out", "rock with enough of a useful mineral to mine it", "making a metal pure"), Ns9Ask.Gap("It is the last step.", "making a metal pure", "rock with enough of a useful mineral to mine it", "heating a mineral to get the metal out")));
            Questions.Add(Ns9Ask.Pick("Why crush the ore", 2, "Why is ore crushed and milled before the mineral is separated?", "One mark for the cause, the grains are locked together, and one for the effect, they can now be taken apart.", "To set the mineral grains free from the waste rock, so that they can be separated", ("To make the ore lighter", "lighter", "The mass stays the same when you crush something."), ("To change the mineral into metal", "smelting", "Crushing is a physical change. The metal comes in the furnace."), ("To cool the ore down", "cool", "Crushing makes things warmer, not cooler.")));
            Questions.Add(Ns9Ask.Pick("Smelting", 2, "Iron oxide + carbon → iron + carbon dioxide. What does the carbon do in the furnace?", "Carbon takes the oxygen from the iron oxide and becomes carbon dioxide.", "It takes the oxygen away from the iron oxide", ("It gives oxygen to the iron", "gives-oxygen", "Look at the two sides of the equation. Where is the oxygen at the end?"), ("It makes the iron magnetic", "magnetic", "Iron is always magnetic. Look at the oxygen."), ("It cools the furnace", "cools", "The coke burns and makes the furnace very hot.")));
            Questions.Add(Ns9Ask.Pick("A cost of mining", 2, "Explain one way in which a mine can harm the people who live near it.", "Name what the mine does, and then what it does to people.", "Dust from the mine dumps blows into the houses, and people get sick in their lungs", ("The mine gives people jobs", "benefit", "That is a benefit. The question asks for harm."), ("The mine makes noise for the gold", "noise-gold", "Say what happens to the people."), ("The mine sells its metal in other countries", "export", "That doesn't harm the people nearby.")));
        }
    }
}
