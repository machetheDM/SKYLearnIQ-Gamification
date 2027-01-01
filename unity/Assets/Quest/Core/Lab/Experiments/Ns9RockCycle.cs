using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, the lithosphere: the rock cycle (8.1 % of the Terms 3 and 4 exam, see docs/natural-sciences-grade-9-plan.md). The papers
    /// mostly ask for the word: weathering, erosion, deposition, and the three kinds of rock. The learner sends one rock round the whole
    /// cycle, naming each change as it happens, and then tells rocks apart by what they look like.
    /// </summary>
    public class Ns9RockCycle : Experiment, IGrade9
    {
        public class Rock { public string Name, Look; public int Kind; public string Colour, Spots; }
        public static readonly string[] Kinds = { "Igneous", "Sedimentary", "Metamorphic" };
        public static readonly Rock[] Rocks =
        {
            new Rock { Name = "Granite", Look = "It has large crystals of different colours. It cooled slowly, deep under the ground.", Kind = 0, Colour = "C9B7AE", Spots = "4B5563" }, new Rock { Name = "Sandstone", Look = "It is made of grains of sand, pressed together in layers.", Kind = 1, Colour = "D9A566", Spots = "B9793A" },
            new Rock { Name = "Marble", Look = "It was limestone once. Great heat and pressure changed it.", Kind = 2, Colour = "F1F5F9", Spots = "94A3B8" }, new Rock { Name = "Basalt", Look = "It is dark, with crystals too small to see. Lava cooled quickly in the air.", Kind = 0, Colour = "3F4752", Spots = "1F2937" },
            new Rock { Name = "Limestone", Look = "It has pieces of shells in it, from animals that lived in the sea.", Kind = 1, Colour = "DCD3BC", Spots = "FFFFFF" }, new Rock { Name = "Slate", Look = "It was mud stone once. Pressure changed it, and now it splits into thin, flat sheets.", Kind = 2, Colour = "475569", Spots = "64748B" }
        };
        static readonly string[] KindHelp = { "An igneous rock forms when magma or lava cools. Does this one come from hot, liquid rock?", "A sedimentary rock is made of small pieces or shells in layers, pressed together.", "A metamorphic rock was another rock first. Heat and pressure changed it." };
        static readonly V3[] Stops = { new V3(4, 0.75, 0), new V3(5.1, 5.75, 0), new V3(5.1, 5.75, 0), new V3(-3.1, 3.75, 0), new V3(-6, 2.55, 0), new V3(-6, 1.65, 0), new V3(-1.6, 1.25, 0), new V3(4, 0.75, 0) };

        LabChoice mode; Ns9Steps steps; readonly List<Shape> land = new List<Shape>(); Shape rock, crumbs, sample, spots; Sign label; readonly Sign[] names = new Sign[8]; V3 at; double t; int solved;

        public override string Id => "ns9-rock-cycle";
        public override string Title => "A rock's journey: the rock cycle";
        public override string Topic => "Lithosphere";
        public override string Subject => "Earth";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Follow one rock through the whole rock cycle and name every change. Then tell igneous, sedimentary and metamorphic rocks apart.";
        public override string[] Method => new[] { "Read what happens to the rock.", "Choose the right word. The rock moves on and its new name appears on the picture.", "Go round the whole cycle.", "Then choose Which rock is it, and name the kind of six rocks." };
        public override string Model => "You look at a slice through the land. In real life one trip round the cycle takes millions of years, and a rock can leave the circle at any point: a metamorphic rock can weather too.";
        public Ns9Steps Steps => steps; public int Solved => solved;

        protected override void Build()
        {
            Scene.Room = ""; Shape L(string c, double z, params (double, double)[] p) { var s = Ns9Draw.Flat(Scene, c, z, p); land.Add(s); return s; }
            L("CFE8F7", 0.6, (-8, 0), (-8, 8.4), (8, 8.4), (8, 0)); L("3B82C4", 0.5, (-8, 1), (-8, 3.45), (-2.95, 3.45), (-2.5, 1));
            L("A98B62", 0.4, (-8, 0), (-8, 2.45), (-5.4, 2.25), (-3.6, 3.0), (-2.4, 3.75), (-1, 4.15), (0.3, 5.7), (0.8, 5.95), (1.5, 5.1), (2.3, 4.5), (3.7, 6.75), (4.3, 6.75), (5.4, 5.0), (6.6, 4.1), (8, 3.9), (8, 0));
            L("E7C98F", 0.35, (-8, 1.95), (-8, 2.45), (-5.4, 2.25), (-3.6, 3.0), (-3.3, 2.7), (-5.3, 1.75)); L("D1A35F", 0.34, (-8, 1.35), (-8, 1.95), (-5.3, 1.75), (-3.3, 2.7), (-3.05, 2.35), (-5.2, 1.2)); L("B98545", 0.33, (-8, 0.8), (-8, 1.35), (-5.2, 1.2), (-3.05, 2.35), (-2.8, 1.95), (-5.1, 0.65));
            L("8B7AA8", 0.33, (-4.6, 0.3), (-4.2, 0.95), (-2.6, 1.95), (-0.4, 2.1), (1.2, 1.6), (1.4, 0.5), (0.2, 0.15)); L("F97316", 0.32, (1.9, 0), (2.0, 0.9), (2.9, 1.6), (3.75, 1.8), (3.85, 6.72), (4.15, 6.72), (4.25, 1.8), (5.2, 1.6), (6.0, 0.9), (6.1, 0)); L("FDBA74", 0.31, (2.7, 0), (2.9, 0.7), (4, 1.15), (5.1, 0.7), (5.3, 0));
            var river = Ns9Draw.Smooth(new V3(0.95, 5.7, 0.3), new V3(0.1, 5.25, 0.3), new V3(-0.7, 4.3, 0.3), new V3(-1.8, 3.9, 0.3), new V3(-3.0, 3.42, 0.3)); var flow = Scene.Shape("60A5FA", 1, true); flow.Strips(river.Zip(river.Skip(1), (a, b) => (a, b)), 0.16, new V3(0, 0, -1)); land.Add(flow); L("F8FAFC", 0.3, (0.3, 5.7), (0.8, 5.95), (1.5, 5.1), (1.1, 5.35), (0.8, 5.2), (0.45, 5.4));
            rock = Scene.Shape("6B7280"); rock.Ball(0.36, 10); crumbs = Scene.Shape("6B7280"); crumbs.Boxes(Enumerable.Range(0, 9).Select(i => Ns9Draw.Box(-0.4 + 0.1 * i, 0.12 * (i % 3) - 0.1, 0, 0.13, 0.1, 0.1)));
            sample = Scene.Shape("FFFFFF"); spots = Scene.Shape("000000"); sample.Ball(1.9, 9); label = Scene.Label("", 0, 7.75, -0.4, 0.42);
            string[] text = { "Magma", "Igneous rock", "Weathering", "Erosion", "Deposition", "Sedimentary rock", "Metamorphic rock", "" }; var place = new[] { new V3(4, 0.35, -0.3), new V3(6.1, 5.75, -0.3), new V3(1.7, 6.45, -0.3), new V3(-1.3, 4.95, -0.3), new V3(-6.2, 3.1, -0.3), new V3(-5.9, 1.05, -0.3), new V3(-1.6, 0.6, -0.3), V3.Zero };
            for (int i = 0; i < 8; i++) { names[i] = Scene.Label(text[i], place[i].X, place[i].Y, place[i].Z, 0.42); }
            mode = Choice("mode", "What to do", new[] { "Follow the rock", "Which rock is it?" }, Open); steps = new Ns9Steps(this, Random) { End = () => { solved++; return steps.Went; } };
            Button("again", "Start again", Open).Visible = () => steps.Finished; Button("other", "", () => { mode.Index = 1 - mode.Index; Open(); }, true).Text = () => mode.Index == 0 ? "Which rock is it?" : "Follow the rock again"; Controls.Last().Visible = () => steps.Finished;
            Open(); Ask();
        }

        void Open()
        {
            t = 0; at = Stops[0];
            if (mode.Index == 1)
            {
                steps.Begin(Rocks.Select(r => Ns9Steps.Ordered($"This is {Ns9Draw.Low(r.Name)}. {r.Look} What kind of rock is it?", $"{Ns9Draw.Low(r.Name)} is {(r.Kind == 0 ? "an" : "a")} {Ns9Draw.Low(Kinds[r.Kind])} rock", Kinds, r.Kind, i => KindHelp[i])));
                return;
            }
            steps.Begin(new[]
            {
                Ns9Steps.Move("Melted rock, magma, rises in a volcano. It cools and becomes hard. Which kind of rock is this?", "magma that cools makes igneous rock", "Igneous rock", ("Sedimentary rock", "That one is made of small pieces that were pressed together."), ("Metamorphic rock", "That one was another rock before. This one comes from liquid rock.")),
                Ns9Steps.Move("Rain, wind, heat and cold break the rock into small pieces. What is this called?", "weathering breaks rock into pieces, in the same place", "Weathering", ("Erosion", "Erosion carries the pieces away. Here they still lie where they broke off."), ("Melting", "The rock is broken, but it is not hot."), ("Deposition", "Deposition is when the pieces settle somewhere.")),
                Ns9Steps.Move("The river carries the pieces down to the sea. What is this called?", "erosion carries the pieces away, with water, wind or ice", "Erosion", ("Weathering", "Weathering breaks the rock. Now the pieces move."), ("Deposition", "They are still on the way. Deposition comes when they stop."), ("Cementation", "That is when pieces are glued together.")),
                Ns9Steps.Move("In the sea the water is calm, and the pieces sink to the bottom. What is this called?", "deposition: the pieces, called sediment, settle in layers", "Deposition", ("Erosion", "The pieces don't move away any more. They settle."), ("Weathering", "The pieces don't break here. They settle."), ("Evaporation", "That is when water becomes a gas.")),
                Ns9Steps.Move("More and more layers press down. The pieces are squeezed and glued together. Which kind of rock is this?", "pressed and cemented layers make sedimentary rock. Fossils are found in it", "Sedimentary rock", ("Igneous rock", "Nothing has melted here. Look at the layers."), ("Metamorphic rock", "First the layers become a rock. Great heat comes later.")),
                Ns9Steps.Move("The rock sinks deep into the crust. Great heat and pressure change it, but it doesn't melt. Which kind of rock is this?", "heat and pressure change a rock into metamorphic rock", "Metamorphic rock", ("Igneous rock", "For an igneous rock, it must melt first and then cool."), ("Sedimentary rock", "It was sedimentary. Now it has changed.")),
                Ns9Steps.Move("It sinks even deeper, and now it melts. What is it now?", "melted rock under the ground is magma, and the cycle can start again", "Magma", ("Lava", "Lava is the word for melted rock that has come out at the surface."), ("Sediment", "Sediment is small, cold pieces of rock."))
            });
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560, trip = mode.Index == 0; int d = steps.Done; t += dt; foreach (var s in land) s.Visible = trip;
            Scene.Look(0, trip ? phone ? 4.4 : 4.15 : 4.3, 0, trip ? phone ? 22 : 21.5 : 13, 0, 2); rock.Visible = trip && (d < 2 || d >= 5); crumbs.Visible = trip && d >= 2 && d < 5; sample.Visible = spots.Visible = !trip;
            for (int i = 0; i < 8; i++) names[i].Visible = trip && i < 7 && (i == 0 || i <= d);
            if (trip)
            {
                var to = Stops[Math.Min(d, 7)]; if (d == 3) { double k = Math.Min(1, ride += dt * 0.45); to = Along(new[] { Stops[2], new V3(1.1, 5.85, 0), new V3(-0.6, 4.55, 0), new V3(-1.8, 4.1, 0), Stops[3] }, k); at = to; } else { ride = 0; at = at + (to - at) * (1 - Math.Exp(-2.2 * dt)); }
                rock.At = crumbs.At = at + new V3(0, 0, -0.35); rock.Colour = d == 0 || d >= 7 ? "FF7A1A" : d == 1 ? "4B5563" : d == 5 ? "D9A566" : "8B7AA8"; rock.Bright = d == 0 || d >= 7; crumbs.Colour = d == 4 ? "C98F45" : "4B5563"; label.Text = d >= 7 ? "The cycle can start again" : ""; label.Visible = d >= 7; label.Size = 0.36;
            }
            else
            {
                var r = Rocks[Math.Min(d, Rocks.Length - 1)]; sample.Colour = r.Colour; sample.At = spots.At = new V3(0, 3.6, 0); sample.Scale = spots.Scale = new V3(1.25, 0.85, 1); sample.Turn = spots.Turn = new V3(0, t * 14, 0); label.Visible = true; label.Size = 0.5; label.Text = steps.Finished ? "All six named" : r.Name; label.At = new V3(0, 6.3, -0.4);
                if (drawn != d) { drawn = d; var rnd = new Random(d + 7); var boxes = new List<(V3, V3)>(); if (r.Kind == 1 || r.Name == "Slate") { for (int k = -4; k <= 4; k++) { double y = k * 0.38, rad = Math.Sqrt(Math.Max(0, 1.86 * 1.86 - y * y)); for (int q = 0; q < 26; q++) { double a = 2 * Math.PI * q / 26; boxes.Add(Ns9Draw.Box(Math.Cos(a) * rad, y, Math.Sin(a) * rad, 0.5, r.Name == "Limestone" ? 0.11 : 0.05, 0.5)); } } } else for (int q = 0; q < (r.Name == "Basalt" ? 20 : 120); q++) { double y = rnd.NextDouble() * 3.3 - 1.65, a = rnd.NextDouble() * 2 * Math.PI, rad = Math.Sqrt(1.82 * 1.82 - y * y); double big = r.Name == "Granite" ? 0.24 : 0.12; boxes.Add(Ns9Draw.Box(Math.Cos(a) * rad, y, Math.Sin(a) * rad, big, big, big)); } spots.Boxes(boxes); }
                spots.Colour = r.Spots;
            }
        }
        double ride; int drawn = -1;
        static V3 Along(V3[] p, double k) { double f = k * (p.Length - 1); int i = Math.Min(p.Length - 2, (int)f); return V3.Lerp(p[i], p[i + 1], f - i); }

        void Ask()
        {
            Questions.Add(Ns9Ask.Order("How sedimentary rock forms", 4, "Put the steps in the right order, from a mountain to a sedimentary rock.", "Weathering, erosion, deposition, and then compaction and cementation.", new[] { "Rain, heat and cold break the rock into pieces.", "A river carries the pieces away.", "The pieces sink to the bottom of the sea in layers.", "The layers are pressed and cemented into rock." }, "The rock melts and becomes magma."));
            Questions.Add(Ns9Ask.Table("Weathering or erosion", 3, "Is it weathering or erosion?", "Weathering breaks the rock. Erosion carries the pieces away.", new[] { "What happens", "Word" }, new[] { "The roots of a tree split a rock | [0]", "Wind blows sand off a farm | [1]", "Water freezes in a crack and breaks the rock | [2]" },
                Ns9Ask.Trend("The rock breaks. Do the pieces move away?", 0, "weathering", "erosion"), Ns9Ask.Trend("The sand moves to another place.", 1, "weathering", "erosion"), Ns9Ask.Trend("The rock breaks where it is.", 0, "weathering", "erosion")));
            Questions.Add(Ns9Ask.Pick("Fossils", 2, "Why are fossils found in sedimentary rock and almost never in igneous rock?", "Sediment covers dead animals gently and builds up in layers. Igneous rock comes from magma, which would burn them.", "Sediment covers dead animals in layers, but hot magma would destroy them", ("Animals lived only in the sea", "only-sea", "Fossils of land animals exist too, such as the dinosaurs of the Karoo."), ("Igneous rock is too young", "age", "Many igneous rocks are older than any animal."), ("Igneous rock is too heavy for animals to carry", "heavy", "Think of how each kind of rock forms.")));
            Questions.Add(Ns9Ask.Pick("Crystals", 2, "Granite has large crystals and basalt has tiny ones. Why?", "Slow cooling gives crystals time to grow. That happens deep under the ground.", "Granite cooled slowly under the ground, so its crystals had time to grow", ("Granite cooled quickly in the air", "fast", "Quick cooling gives small crystals."), ("Granite was pressed in layers", "sediment", "That is how sandstone forms."), ("Granite is older, and crystals grow every year", "age", "The crystals stop growing when the rock is solid.")));
        }
    }
}
