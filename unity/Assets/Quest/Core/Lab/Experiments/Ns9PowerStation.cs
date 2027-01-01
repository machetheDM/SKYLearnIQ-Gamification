using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, energy and the national electricity grid. All nine Term 3 and 4 papers ask for the chain of a power station, mostly to name
    /// the parts in order (7.1 %, see docs/natural-sciences-grade-9-plan.md). The learner builds the chain for coal, nuclear, water and
    /// wind power, and sees that only the first part changes. Then the electricity goes through the grid to a house.
    /// </summary>
    public class Ns9PowerStation : Experiment, IGrade9
    {
        public static readonly string[] Stations = { "Coal", "Nuclear", "Water", "Wind" };
        LabChoice kind; Ns9Steps steps; readonly Shape[] cards = new Shape[6], rims = new Shape[6]; readonly Sign[] words = new Sign[6]; readonly Shape[] arrows = new Shape[5]; string[] chain = new string[0]; int solved; readonly HashSet<int> seen = new HashSet<int>();
        Prop station, wind, up, down, house; readonly Prop[] pylons = new Prop[3]; readonly Shape[] wires = new Shape[5]; Shape wall, lake, fall, dome; Emitter steam, smoke; Sign upName, downName, name; double turn, live; readonly List<List<V3>> path = new List<List<V3>>();

        public override string Id => "ns9-power-station";
        public override string Title => "From the power station to your plug";
        public override string Topic => "Energy and the national electricity grid";
        public override string Subject => "Energy";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Build the chain of a power station in the right order, for coal, nuclear, water and wind, and follow the electricity through the grid.";
        public override string[] Method => new[] { "Choose a power station.", "Choose what comes next in its chain. Each right answer fills a card at the top.", "When the chain is complete, the electricity flows to the house.", "Do all four. Which cards are the same every time?" };
        public override string Model => "The parts are much closer together than in real life: power lines can be hundreds of kilometres long. Most of South Africa's electricity comes from coal. Koeberg, near Cape Town, is the only nuclear power station in the country.";
        public Ns9Steps Steps => steps; public int Solved => solved; public string[] Chain => chain;

        protected override void Build()
        {
            Scene.Room = "GridLand"; station = Scene.Add("GridStation", -5.2, 0, 0.6); wind = Scene.Add("TrigonometryTurbine", -5.2, 2.65, 0.8); wind.Scale = 0.5; up = Scene.Add("GridTransformer", -2.35, 0, 0); down = Scene.Add("GridTransformer", 3.35, 0, 0, 180); house = Scene.Add("GridHouse", 5.4, 0, 0.2); house.Scale = 1.25;
            for (int i = 0; i < 3; i++) pylons[i] = Scene.Add("GridPylon", -1 + 1.6 * i, 0, 0.3);
            wall = Scene.Shape("CBD5E1").Boxes(new[] { Ns9Draw.Box(-5.0, 1.1, 1.2, 3.2, 2.2, 0.5) }); lake = Scene.Shape("38BDF8", 0.9).Boxes(new[] { Ns9Draw.Box(-5.0, 1.0, 2.6, 3.0, 1.9, 2.4) }); fall = Scene.Shape("BAE6FD", 0.9).Boxes(new[] { Ns9Draw.Box(-5.5, 0.45, 0.85, 0.5, 0.9, 0.3), Ns9Draw.Box(-4.5, 0.45, 0.85, 0.5, 0.9, 0.3), Ns9Draw.Box(-5, 0.03, 0.2, 2.4, 0.06, 1.4) });
            dome = Scene.Shape("E2E8F0").Spin(new[] { (0.0, 2.1), (0.5, 2.02), (0.85, 1.75), (1.0, 1.35), (1.0, 0.0) }.Select(q => (q.Item1, q.Item2)).Reverse().ToList(), 28); dome.At = new V3(-6.9, 0, 0.2);
            steam = Scene.Emit(new Emitter { Speed = new V3(0.1, 0.5, 0), Life = 3, Size = 0.2, Grow = 0.14, Spread = 0.25, Wander = 0.08, Alpha = 0.55, Colour = "FFFFFF" }); smoke = Scene.Emit(new Emitter { Speed = new V3(0.25, 0.45, 0), Life = 3, Size = 0.09, Grow = 0.1, Wander = 0.06, Alpha = 0.5, Colour = "6B7280" });
            string cable = "334155"; for (int i = 0; i < wires.Length; i++) wires[i] = Scene.Shape(cable);
            List<V3> Sag(V3 a, V3 b, double s) => Enumerable.Range(0, 9).Select(i => V3.Lerp(a, b, i / 8.0) - V3.Up * (s * 4 * (i / 8.0) * (1 - i / 8.0))).ToList();
            var spans = new[] { Sag(new V3(-4.2, 0.9, -0.3), up.Anchor("Low"), 0.05), Sag(up.Anchor("High2"), pylons[0].Anchor("Line1"), 0.08), Sag(pylons[0].Anchor("Line1"), pylons[1].Anchor("Line1"), 0.2), Sag(pylons[1].Anchor("Line1"), pylons[2].Anchor("Line1"), 0.2), Sag(pylons[2].Anchor("Line1"), down.Anchor("High2"), 0.08) };
            for (int i = 0; i < 5; i++) { wires[i].Tube(spans[i], 0.022, 6); path.Add(spans[i]); } var home = Sag(down.Anchor("Low"), house.Anchor("Supply"), 0.05); Scene.Shape(cable).Tube(home, 0.022, 6); path.Add(home);
            upName = Scene.Label("", -2.35, 2.35, -0.3, 0.24); downName = Scene.Label("", 3.35, 2.35, -0.3, 0.24); name = Scene.Label("", -5.2, 0.05, -1.9, 0.26);
            for (int i = 0; i < 6; i++) { rims[i] = Scene.Shape("94A3B8", 1, true); cards[i] = Scene.Shape("FFFFFF", 1, true); words[i] = Scene.Label("", 0, 0, 0, 0.4); words[i].Floats = false; if (i < 5) arrows[i] = Scene.Shape("F59E0B", 1, true); }
            kind = Choice("kind", "Power station", Stations.Select(s => s + " power").ToArray(), Open);
            steps = new Ns9Steps(this, Random, "What comes next?") { End = () => { solved++; seen.Add(kind.Index); return seen.Count == 4 ? "You built all four chains. Every one ends with a turbine, a generator and the grid." : "The light is on. Now build another power station."; } };
            Button("next", "Next power station", () => { kind.Index = (kind.Index + 1) % 4; Open(); }, true).Visible = () => steps.Finished;
            Open(); Ask();
        }

        void Open()
        {
            live = 0; int k = kind.Index;
            var turbine = Ns9Steps.Move("The steam rushes through pipes. What does it turn?", "the steam turns the turbine", "A turbine", ("A transformer", "A transformer has no moving parts. It changes the voltage."), ("The generator's wires, without a turbine", "Something with blades must catch the steam first."));
            var generator = Ns9Steps.Move("What does the turbine turn?", "the turbine turns the generator, which changes movement into electrical energy", "A generator", ("A boiler", "The boiler makes the steam. It comes before the turbine."), ("The blades of a fan at home", "The turbine turns a machine in the power station that makes electricity."));
            var step = Ns9Steps.Move("The electricity leaves the power station. What comes next?", "a step-up transformer raises the voltage, so that less energy is lost as heat in the long lines", "A step-up transformer", ("A step-down transformer", "That one stands near the homes. Think of the long lines: do they need a high or a low voltage?"), ("The plugs in the houses", "The houses are far away. What happens before the long lines?"));
            var end = Ns9Steps.Move("The power lines arrive at the town. What comes next?", "a step-down transformer lowers the voltage to 230 V for the homes", "A step-down transformer", ("A step-up transformer", "The voltage in the lines is far too high for a house."), ("A second generator", "The energy is electrical already. Only the voltage must change."));
            var first = k == 0 ? new[]
                {
                    Ns9Steps.Move("Where does the energy of this power station come from?", "coal is burnt. Coal is a fossil fuel, so it will run out one day", "Coal that is burnt", ("Uranium atoms that are split", "That is a nuclear power station."), ("Wind", "Look at the heap of coal and the smoke.")),
                    Ns9Steps.Move("What does the heat do?", "the heat boils water, and the water becomes steam", "It boils water to make steam", ("It goes straight into the power lines", "Heat can't flow through the lines to your house. It must do some work first."), ("It melts the turbine", "The heat is used for something useful. Think of a kettle."))
                }
                : k == 1 ? new[]
                {
                    Ns9Steps.Move("Where does the energy of this power station come from?", "the nuclei of uranium atoms are split, and that gives off heat", "Uranium atoms that are split", ("Coal that is burnt", "Nothing burns in a nuclear power station."), ("Uranium that is burnt", "Uranium doesn't burn here. Its atoms split.")),
                    Ns9Steps.Move("What does the heat do?", "the heat boils water, and the water becomes steam", "It boils water to make steam", ("It goes straight into the power lines", "Heat can't flow through the lines. It must do some work first."), ("It splits the generator", "The same thing happens here as in a coal power station. Think of a kettle."))
                }
                : new Ns9Move[0];
            var tail = new[] { generator, step, end }; Ns9Move[] all;
            if (k < 2) all = first.Concat(new[] { turbine }).Concat(tail).ToArray();
            else if (k == 2) all = new[] { Ns9Steps.Move("Where does the energy of this power station come from?", "water behind a dam wall falls down through pipes", "Water that falls from a dam", ("Water that is boiled", "Nothing is heated here. What does the water do?"), ("Fish that swim against the wall", "Think of what happens when a gate in the wall opens.")), Ns9Steps.Move("The water rushes through pipes. What does it turn?", "the water turns the turbine. No steam is needed", "A turbine", ("A boiler", "Nothing is heated here."), ("A transformer", "A transformer has no moving parts.")) }.Concat(tail).ToArray();
            else all = new[] { Ns9Steps.Move("Where does the energy of this power station come from?", "moving air. Wind is renewable: it doesn't run out", "Wind", ("An electric motor that turns the blades", "Then it would use electricity. What pushes the blades?"), ("Coal under the tower", "There is no smoke here.")), Ns9Steps.Move("What does the wind turn?", "the wind turns the blades. They are the turbine, so no steam is needed", "The blades, which are the turbine", ("A boiler", "Nothing is heated here."), ("The power lines", "The lines only carry the electricity.")) }.Concat(tail).ToArray();
            chain = k == 0 ? new[] { "Coal\nburns", "Water boils\nto steam", "Turbine", "Generator", "Step-up\ntransformer", "Step-down\ntransformer" } : k == 1 ? new[] { "Uranium\nsplits", "Water boils\nto steam", "Turbine", "Generator", "Step-up\ntransformer", "Step-down\ntransformer" } : new[] { k == 2 ? "Water\nfalls" : "Wind\nblows", "Turbine", "Generator", "Step-up\ntransformer", "Step-down\ntransformer" };
            steps.Begin(all, Stations[k] + " power."); int n = chain.Length; const double wide = 3.7, high = 1.15, gap = 0.55;
            for (int i = 0; i < 6; i++) { bool on = i < n; rims[i].Visible = cards[i].Visible = words[i].Visible = on; if (i < 5) arrows[i].Visible = i < n - 1; if (!on) continue; var at = new V3((i < 3 ? i - 1 : 4 - i) * (wide + gap) - 0.4, i < 3 ? 6.3 : 4.75, -0.5); rims[i].Panel(wide + 0.1, high + 0.1); rims[i].At = at + new V3(0, 0, 0.02); cards[i].Panel(wide, high); cards[i].At = at; words[i].At = at + new V3(0, 0, -0.03); if (i < n - 1) { arrows[i].Set(i == 2 ? new[] { at + new V3(-0.25, -high / 2 - 0.1, -0.04), at + new V3(0.25, -high / 2 - 0.1, -0.04), at + new V3(0, -high / 2 - 0.33, -0.04) } 
                : i > 2 ? new[] { at + new V3(-wide / 2 - 0.1, 0.22, -0.04), at + new V3(-wide / 2 - 0.1, -0.22, -0.04), at + new V3(-wide / 2 - 0.47, 0, -0.04) } : new[] { at + new V3(wide / 2 + 0.1, -0.22, -0.04), at + new V3(wide / 2 + 0.1, 0.22, -0.04), at + new V3(wide / 2 + 0.47, 0, -0.04) }, new[] { 0, 1, 2 }); } }
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(-0.4, phone ? 3.1 : 3.0, 0, phone ? 22.5 : 21.5, 0, 7); int k = kind.Index, d = steps.Done, n = chain.Length;
            for (int i = 0; i < n; i++) { bool on = i < d; words[i].Text = on ? chain[i] : i == d ? "?" : ""; cards[i].Colour = on ? "FEF3C7" : "FFFFFF"; rims[i].Colour = i == d ? "2563EB" : on ? "F59E0B" : "94A3B8"; }
            station.Visible = k < 2; dome.Visible = k == 1; wall.Visible = lake.Visible = fall.Visible = k == 2; wind.Visible = k == 3; name.Text = k == 0 ? "Coal power station" : k == 1 ? "Nuclear power station" : k == 2 ? "Dam with a turbine inside" : "Wind turbine";
            bool runs = d > (k < 2 ? 1 : 0), turns = d >= (k < 2 ? 3 : 2); steam.At = station.Anchor("Steam2"); steam.Rate = k < 2 && runs ? 12 : 0; smoke.At = station.Anchor("Stack1"); smoke.Rate = k == 0 && d > 0 ? 14 : 0; if (k > 0) smoke.Clear(); if (k > 1) steam.Clear();
            turn += dt * (turns ? 90 : 0); wind["Rotor"].Turn = new V3(0, 0, turn); fall.Visible = k == 2 && d > 0; upName.Text = d > n - 2 ? "Step-up transformer" : ""; downName.Text = d > n - 1 ? "Step-down transformer" : ""; upName.Visible = d > n - 2; downName.Visible = d >= n;
            bool lights = d >= n; house["Windows"].Colour = lights ? "FFE27A" : "475569"; house["Windows"].Glow = lights ? 0.9 : 0;
            Scene.Dots.Clear(); if (d >= n - 2) { live += dt; int upTo = lights ? 6 : d >= n - 1 ? 5 : 1; double gap = 0.42, phase = live * 1.3 % gap; for (int i = 0; i < upTo; i++) { double length = 0; for (int j = 1; j < path[i].Count; j++) length += (path[i][j] - path[i][j - 1]).Length; for (double s = phase; s < length; s += gap) { double f = s / length * 8; int j = Math.Min(7, (int)f); Scene.Dots.Add(new Dot { At = V3.Lerp(path[i][j], path[i][j + 1], f - j), Size = 0.05, Alpha = 1, Colour = "FACC15", Bright = true }); } } }
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Order("The chain of a coal power station", 4, "Put the steps in a coal power station in the right order.", "Heat, steam, turbine, generator, grid. Each part gives its energy to the next one.", new[] { "Coal is burnt.", "Water is heated and becomes steam.", "The steam turns the turbine.", "The turbine turns the generator.", "A transformer raises the voltage for the power lines." }, "The sun shines on solar panels."));
            Questions.Add(Ns9Ask.Pick("What a generator does", 1, "Which energy change takes place in a generator?", "A generator turns, and movement energy becomes electrical energy.", "Kinetic (movement) energy to electrical energy", ("Electrical energy to kinetic energy", "motor", "That is an electric motor."), ("Chemical energy to heat", "burning", "That happens where the coal burns."), ("Heat to chemical energy", "reversed", "A generator doesn't work with heat.")));
            Questions.Add(Ns9Ask.Pick("Why such a high voltage", 2, "Why is electricity sent over long distances at a very high voltage?", "A higher voltage needs a smaller current for the same power, so the lines get less hot.", "So that less energy is lost as heat in the lines", ("So that the electricity arrives sooner", "speed", "It arrives almost at once in any case. Think of what gets hot."), ("So that homes can use a high voltage", "homes", "Homes use 230 V. A transformer lowers the voltage again."), ("So that birds stay away from the lines", "birds", "Birds sit on power lines all the time.")));
            Questions.Add(Ns9Ask.Table("Comparing power stations", 4, "Complete the table.", "Coal is non-renewable and gives off carbon dioxide. Nuclear gives no smoke but leaves radioactive waste. Wind is renewable but doesn't always blow.", new[] { "Power station", "Advantage", "Disadvantage" },
                new[] { "Coal | works day and night | [0]", "Nuclear | [1] | [2]", "Wind | [3] | makes no electricity when the air is still" }, Ns9Ask.Gap("Think of the smoke.", "gives off carbon dioxide", "leaves radioactive waste", "needs a strong wind"), Ns9Ask.Gap("Does anything burn here?", "gives off no carbon dioxide", "needs no fuel", "is found in every town"), Ns9Ask.Gap("What is left over after the uranium was used?", "leaves radioactive waste", "gives off a lot of smoke", "stops at night"), Ns9Ask.Gap("Will the wind run out?", "is renewable", "works all the time", "needs coal")));
            Questions.Add(Ns9Ask.Pick("Same part, other station", 2, "A nuclear and a coal power station are alike in most ways. What is different?", "Only the source of the heat is different. Both boil water, and steam turns the turbine.", "Only the way in which the water is heated", ("A nuclear power station has no turbine", "no-turbine", "Look at the two chains. Which cards are the same?"), ("A nuclear power station makes electricity straight from uranium", "direct", "First there is heat, then steam."), ("A coal power station has no generator", "no-generator", "Every one of the four chains has a generator.")));
        }
    }
}
