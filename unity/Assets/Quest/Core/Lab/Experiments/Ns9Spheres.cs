using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, the Earth as a system. All nine Term 3 and 4 papers ask for the four spheres, and nearly half the marks are for how two of
    /// them affect each other in an event (see docs/natural-sciences-grade-9-plan.md). Each event card asks where the cause is, which
    /// sphere feels it, and how: the same three thoughts that a full answer needs.
    /// </summary>
    public class Ns9Spheres : Experiment, IGrade9
    {
        public static readonly string[] Names = { "Lithosphere", "Hydrosphere", "Atmosphere", "Biosphere" }; static readonly string[] Say = { "rock and soil", "water and ice", "air", "living things" }, Colours = { "B45309", "2563EB", "64B5E8", "16A34A" };
        static readonly V3[] Places = { new V3(0, 1.15, 0), new V3(3.0, 3.75, 0), new V3(0, 6.35, 0), new V3(-3.0, 3.75, 0) };
        public class Event { public string Name; public int From, To; public string How; public (string, string)[] Wrong; }
        public static readonly Event[] Events =
        {
            new Event { Name = "A volcano throws ash and gas into the sky", From = 0, To = 2, How = "The ash blocks the sunlight and makes the air dirty", Wrong = new[] { ("The ash makes more oxygen", "Plants make oxygen. What does dust do in the air?"), ("The volcano cools the magma in the Earth", "That stays inside the lithosphere. What happens to the air?") } },
            new Event { Name = "Heavy rain washes the soil off a field", From = 1, To = 0, How = "The water carries the top soil away: soil erosion", Wrong = new[] { ("The water turns the soil into air", "The soil moves to another place. What is this called?"), ("The rain makes the rock harder", "Think of a brown river after a storm. What is in the water?") } },
            new Event { Name = "People cut down a large forest", From = 3, To = 2, How = "Fewer trees take in carbon dioxide, so there is more of it in the air", Wrong = new[] { ("The trees leave a hole in the ozone layer", "Ozone is high above. What do leaves take out of the air?"), ("There is more oxygen, because there is more space", "Trees give off oxygen. What happens when there are fewer?") } },
            new Event { Name = "No rain falls for two years", From = 1, To = 3, How = "Plants dry out, and animals and people have too little food and water", Wrong = new[] { ("The plants grow taller to reach the clouds", "What do plants need to grow?"), ("The animals learn to live on rocks", "Think of cattle on a dry farm.") } },
            new Event { Name = "Acid water from an old mine runs into a river", From = 0, To = 1, How = "The water becomes acid and poisonous", Wrong = new[] { ("The river flows faster", "The speed doesn't change. What is in the water now?"), ("The water becomes cleaner", "The water from the mine has acid and metals in it.") } },
            new Event { Name = "Strong wind blows sand off the dunes", From = 2, To = 0, How = "The moving air carries the sand away: wind erosion", Wrong = new[] { ("The wind melts the sand", "Sand melts only in great heat. What does the wind do to it?"), ("The sand becomes part of the air for ever", "It falls down again in another place.") } },
            new Event { Name = "The roots of a tree grow into a crack in a rock", From = 3, To = 0, How = "The roots push the rock apart: weathering", Wrong = new[] { ("The roots turn the rock into water", "Roots push. What happens to the crack?"), ("The rock grows together with the tree", "The root gets thicker. What must the rock do?") } },
        };
        int at, solved; Ns9Steps steps; readonly Shape[] balls = new Shape[4], rings = new Shape[4]; readonly Sign[] names = new Sign[4]; Shape arrow; Sign title; double t; readonly HashSet<int> seen = new HashSet<int>();

        public override string Id => "ns9-spheres";
        public override string Title => "Four spheres, one Earth";
        public override string Topic => "The Earth as a system";
        public override string Subject => "Earth";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Find out how the four spheres of the Earth affect one another: where each event begins, which sphere feels it, and how.";
        public override string[] Method => new[] { "Read the event. In which sphere does it begin?", "Which other sphere changes?", "Say how: that is the sentence that earns the marks.", "Do all seven events. Then think of one that you have seen yourself." };
        public override string Model => "Most events touch more than two spheres. Here each one shows the two that the sentence is about. People are part of the biosphere.";
        public override string[] DataSheet => new[] { "Lithosphere: rock and soil", "Hydrosphere: all the water and ice", "Atmosphere: the air", "Biosphere: everything that lives" };
        public Event Now => Events[at]; public Ns9Steps Steps => steps; public int Solved => solved;

        protected override void Build()
        {
            Scene.Room = ""; var ring = Scene.Shape("CBD5E1", 1, true); var loop = Enumerable.Range(0, 49).Select(i => new V3(3.0 * Math.Cos(2 * Math.PI * i / 48), 3.75 + 2.6 * Math.Sin(2 * Math.PI * i / 48), 0.9)).ToList(); ring.Strips(loop.Zip(loop.Skip(1), (a, b) => (a, b)), 0.05, new V3(0, 0, -1));
            for (int i = 0; i < 4; i++) { rings[i] = Ns9Draw.Disc(Scene.Shape("F59E0B", 1, true), 1.06); rings[i].At = Places[i] + new V3(0, 0, 0.5); balls[i] = Scene.Shape(Colours[i]).Ball(0.9, 26); balls[i].At = Places[i]; names[i] = Scene.Label(Names[i] + "\n" + Say[i], Places[i].X, Places[i].Y, -1.1, 0.25); }
            // something of each sphere on its ball
            var rocks = Scene.Shape("7C2D12").Boxes(new[] { Ns9Draw.Box(-0.55, 1.85, -0.2, 0.4, 0.3, 0.3), Ns9Draw.Box(0.1, 2.0, -0.1, 0.55, 0.4, 0.3), Ns9Draw.Box(0.6, 1.8, -0.2, 0.3, 0.25, 0.3) }); var ice = Scene.Shape("F8FAFC").Boxes(new[] { Ns9Draw.Box(3.0, 4.6, -0.1, 0.8, 0.2, 0.5), Ns9Draw.Box(2.9, 4.78, -0.1, 0.4, 0.2, 0.3) });
            foreach (var (x, y, r) in new[] { (-0.45, 7.05, 0.3), (0.0, 7.2, 0.38), (0.45, 7.05, 0.3) }) { var c = Scene.Shape("FFFFFF").Ball(r, 14); c.At = new V3(x, y, -0.2); } var tree = Scene.Add("ThornTree", -3.0, 4.58, 0); tree.Scale = Fit(tree, 1.1);
            arrow = Scene.Shape("DC2626", 1, true); title = Scene.Label("", 0, 8.35, -0.5, 0.33);
            steps = new Ns9Steps(this, Random) { End = () => { solved++; seen.Add(at); return seen.Count == Events.Length ? "You have done all seven events. " + steps.Went : "That sentence earns both marks."; } };
            Button("next", "Next event", () => Open((at + 1) % Events.Length), true).Visible = () => steps.Finished; Open(0); Ask();
        }
        static double Fit(Prop p, double high) => high / 4.0;

        void Open(int i)
        {
            at = i; var e = Now; string Clue(int s) => $"The {Ns9Draw.Low(Names[s])} is {Say[s]}.";
            steps.Begin(new[]
            {
                Ns9Steps.Ordered("In which sphere does this begin?", $"it begins in the {Ns9Draw.Low(Names[e.From])}: {Say[e.From]}", Names, e.From, k => Clue(k) + " Is that what starts this event?"),
                Ns9Steps.Ordered("Which other sphere changes because of it?", $"the {Ns9Draw.Low(Names[e.To])} changes: {Say[e.To]}", Names, e.To, k => k == e.From ? "The event begins there. Which other sphere feels it?" : Clue(k) + " Read the event again: what is changed in the end?"),
                Ns9Steps.Move("How does it change?", Ns9Draw.Low(e.How), e.How, e.Wrong)
            }, e.Name + ".");
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; t += dt; Scene.Look(0, phone ? 4.75 : 4.55, 0, phone ? 17 : 16.6, 0, 3); int d = steps.Done; title.Text = Ns9Steps.Wrap(Now.Name, 34);
            for (int i = 0; i < 4; i++) { bool on = d > 0 && i == Now.From || d > 1 && i == Now.To; rings[i].Visible = on; rings[i].Colour = i == Now.From ? "DC2626" : "F59E0B"; balls[i].Scale = V3.One * (on ? 1 + 0.04 * Math.Sin(t * 4) : 1); balls[i].Turn = new V3(0, t * 8, 0); }
            arrow.Visible = d > 1; if (d > 1 && drawn != at) { drawn = at; V3 a = Places[Now.From], b = Places[Now.To], w = (b - a).Unit; arrow.Arrow(a + w * 1.2 + new V3(0, 0, -0.6), b - w * 1.15 + new V3(0, 0, -0.6), 0.09); } if (d <= 1) drawn = -1;
        }
        int drawn = -1;

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("Name the sphere", 4, "To which sphere does each thing belong?", "Rock, water, air and life: litho, hydro, atmo and bio.", new[] { "Thing", "Sphere" }, new[] { "A glacier | [0]", "A gold reef | [1]", "Oxygen and nitrogen | [2]", "Bacteria in the soil | [3]" },
                Ns9Ask.Trend("A glacier is made of ice, and ice is water.", 1, Names), Ns9Ask.Trend("It is rock.", 0, Names), Ns9Ask.Trend("They are gases in the air.", 2, Names), Ns9Ask.Trend("Bacteria are alive.", 3, Names)));
            Questions.Add(Ns9Ask.Pick("Explain the interaction", 2, "A veld fire burns the grass on a mountain. Explain how the biosphere affects the atmosphere.", "One mark for what happens in the first sphere and one for the change in the second.", "The grass burns and gives off smoke and carbon dioxide, which pollute the air", ("The grass grows back after the rain", "one-sphere", "That is only the biosphere. What happens to the air?"), ("The fire makes the soil hot", "wrong-sphere", "Soil is part of the lithosphere. The question asks about the atmosphere."), ("The air is hot", "no-cause", "Say what comes out of the burning grass.")));
            Questions.Add(Ns9Ask.Pick("Which two spheres", 2, "After heavy rain, water freezes in the cracks of a cliff and breaks the rock. Which two spheres affect each other?", "Water and ice belong to the hydrosphere, and rock to the lithosphere.", "Hydrosphere and lithosphere", ("Atmosphere and biosphere", "not-named", "Water and rock: which spheres are those?"), ("Biosphere and lithosphere", "bio", "Nothing alive is in this event."), ("Hydrosphere and biosphere", "bio", "A cliff is not alive.")));
        }
    }
}
