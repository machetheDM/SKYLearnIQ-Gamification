using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, a food web of the South African veld: read it, remove one organism and see what follows. Interactions and interdependence are 52 % of the marks
    /// of the Term 1 tests of 2024 to 2026; a third of that is explaining and a sixth is reading a web (see docs/natural-sciences-grade-8-plan.md).
    /// </summary>
    public class FoodWeb : Grade8Scene
    {
        /// <summary>Role is 0 producer, 1 herbivore, 2 omnivore, 3 carnivore.</summary>
        public static readonly (string name, string many, int role, double x, double y)[] All =
        {
            ("Grass", "grass", 0, -3.4, -2.75), ("Acacia", "acacia trees", 0, 3.3, -2.75), ("Grasshopper", "grasshoppers", 1, -5.3, -0.95), ("Mouse", "mice", 1, -2.2, -0.95), ("Impala", "impala", 1, 1.6, -0.95), ("Caterpillar", "caterpillars", 1, 5.2, -0.95),
            ("Snake", "snakes", 3, -3.9, 0.85), ("Guineafowl", "guineafowl", 2, 0.6, 0.85), ("Eagle", "eagles", 3, -2.2, 2.45), ("Leopard", "leopards", 3, 3.6, 2.45)
        };
        /// <summary>Who is eaten, and who eats it. The arrow points the way that the energy goes.</summary>
        public static readonly (int food, int eater)[] Links = { (0, 2), (0, 3), (0, 4), (0, 7), (1, 4), (1, 5), (2, 7), (5, 7), (3, 6), (3, 8), (6, 8), (7, 8), (7, 9), (4, 9) };
        public static readonly string[] Roles = { "Producer", "Herbivore", "Omnivore", "Carnivore" }, Kinds = { "Explore the web", "Remove one", "Read and explain" }; static readonly string[] Tints = { "BBF7D0", "FEF08A", "DDD6FE", "FECACA" };
        public static IEnumerable<int> Food(int i) => Links.Where(l => l.eater == i).Select(l => l.food); public static IEnumerable<int> Eaters(int i) => Links.Where(l => l.food == i).Select(l => l.eater);
        /// <summary>How many there are compared with a balanced web, after one is gone. Less food means fewer, and fewer eaters mean more.</summary>
        public static double[] Balance(int gone)
        {
            var p = Enumerable.Repeat(1.0, All.Length).ToArray(); if (gone < 0) return p;
            for (int step = 0; step < 300; step++) { var q = (double[])p.Clone(); for (int i = 0; i < p.Length; i++) { double food = Food(i).Any() ? Food(i).Average(f => p[f]) : 1, eaters = Eaters(i).Any() ? Eaters(i).Average(f => p[f]) : 1; double want = i == gone ? 0 : Math.Max(0, food * (1 + 0.45 * (1 - eaters))); q[i] = p[i] + 0.2 * (want - p[i]); } p = q; } return p;
        }
        LabChoice kind, look, gone; LabButton put; Grade8Trail trail; Shape arrows, chosen, frame, bars, barsLow, cross; readonly Shape[] tint = new Shape[4]; Sign foot, title; readonly Sign[] names = new Sign[10]; readonly double[] now = Enumerable.Repeat(1.0, 10).ToArray(); bool removed; int round;
        public Grade8Trail Trail => trail; public IReadOnlyList<double> Amounts => now; bool Exploring => kind.Index == 0; bool Removing => kind.Index == 1; int Missing => removed ? gone.Index : -1;

        public override string Id => "food-web";
        public override string Title => "Food web of the veld: who eats whom?";
        public override string Topic => "Interactions and interdependence";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Read a food web, and explain what happens to the others when one organism disappears.";
        public override string[] Method => new[] { "Choose an organism. The blue arrows come from its food, and go to what eats it.", "Name its role: producer, herbivore, omnivore or carnivore.", "Choose Remove one. Predict who becomes more and who becomes fewer, and then remove it.", "Record three cases. Compare the food of the missing one with its eaters.", "Choose Read and explain, and give the reasons." };
        public override (string, string)[] Variables => new[] { ("Independent", "The organism that is removed"), ("Dependent", "The numbers of the other organisms"), ("Controlled", "The rain and the size of the veld") };
        public override string Model => "Only ten organisms are shown, and the numbers follow a simple rule: less food means fewer animals, and fewer eaters mean more. In the real veld there are hundreds of kinds, and animals also move away or change their food.";

        protected override void Build()
        {
            Paper(); title = Words("", 0, 3.35, 0.3, "475569"); arrows = Pen("94A3B8", 0.02); chosen = Pen("2563EB", 0.03); for (int r = 0; r < 4; r++) tint[r] = Pen(Tints[r], 0.035); frame = Pen("334155", 0.04); bars = Pen("16A34A", 0.045); barsLow = Pen("DC2626", 0.045); cross = Pen("DC2626", 0.06); foot = Words("", 0, -3.5, 0.27, "475569");
            for (int r = 0; r < 4; r++) { var v = new List<V3>(); var t = new List<int>(); foreach (var o in All.Where(o => o.role == r)) { int k = v.Count; double w = Half(o.name); v.AddRange(new[] { new V3(o.x - w, o.y - 0.29, 0), new V3(o.x - w, o.y + 0.29, 0), new V3(o.x + w, o.y + 0.29, 0), new V3(o.x + w, o.y - 0.29, 0) }); t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); } tint[r].Set(v, t); }
            Draw(frame, All.SelectMany(o => Box(o.x - Half(o.name), o.y - 0.29, o.x + Half(o.name), o.y + 0.29)), 0.045); Draw(arrows, Links.SelectMany(l => Arrow(l.food, l.eater)), 0.04); for (int i = 0; i < 10; i++) names[i] = Words(All[i].name, All[i].x, All[i].y, 0.32);
            kind = Choice("kind", "What to do", Kinds, () => { Back(); if (Exploring || Removing) Tell(); else New(); }); look = Choice("look", "Look at", All.Select(o => o.name).ToArray(), Tell); look.Visible = () => Exploring; look.Index = 3;
            gone = Choice("gone", "Take away", All.Select(o => o.name).ToArray(), () => { Back(); Tell(); }); gone.Index = 6; gone.Visible = () => Removing; var take = Button("take", "Remove it from the web", () => { removed = true; Message = After(gone.Index); }, true); take.Visible = () => Removing && !removed; put = Button("put", "Put it back", () => { Back(); Tell(); }); put.Visible = () => Removing && removed;
            trail = new Grade8Trail(this, Random, () => kind.Index == 2, "Next one", New); Read("Role", () => Exploring ? Roles[All[look.Index].role] : Removing ? (removed ? All[gone.Index].name + " removed" : "All are there") : "–"); Table.Columns = new[] { new Column("Removed"), new Column("More of"), new Column("Fewer") }; Table.Needed = 3; Table.MaxRows = 10; Tell(); Ask();
        }
        static double Half(string t) => 0.28 + 0.093 * t.Length; void Back() { removed = false; for (int i = 0; i < 10; i++) now[i] = 1; }
        static IEnumerable<(V3, V3)> Arrow(int from, int to)
        {
            var a = All[from]; var b = All[to]; V3 p = new V3(a.x, a.y + 0.3, 0), q = new V3(b.x, b.y - 0.33, 0); double turn = Math.Max(-1, Math.Min(1, (b.x - a.x) * 0.16)); p += new V3(Math.Max(-Half(a.name), Math.Min(Half(a.name), turn)), 0, 0); q -= new V3(Math.Max(-Half(b.name), Math.Min(Half(b.name), turn)), 0, 0); yield return (p, q); foreach (var h in Head(p, q, 0.22)) yield return h;
        }
        static string List(IEnumerable<int> of) { var n = of.Select(i => All[i].many).ToArray(); return n.Length == 0 ? "nothing" : n.Length == 1 ? n[0] : string.Join(", ", n.Take(n.Length - 1)) + " and " + n[n.Length - 1]; }
        void Tell()
        {
            if (Removing) { Message = $"Who eats {All[gone.Index].many}, and what do {(gone.Index == 0 ? "it" : "they")} need to live? Predict what will happen, then remove {(gone.Index == 0 ? "it" : "them")}."; return; } int i = look.Index; var o = All[i];
            Message = o.role == 0 ? $"{o.name} is a producer: it makes its own food with photosynthesis. It is eaten by {List(Eaters(i))}." : $"{o.name}: {(o.role == 1 ? "a herbivore, it eats only plants" : o.role == 2 ? "an omnivore, it eats plants and animals" : "a carnivore, it eats other animals")}. Food: {List(Food(i))}. {(Eaters(i).Any() ? $"Eaten by {List(Eaters(i))}." : "Nothing here eats it: a top consumer.")}";
        }
        /// <summary>The organisms whose numbers change clearly when one is gone: first more, then fewer.</summary>
        public static (int[] more, int[] fewer) Changed(int i) { var b = Balance(i); var k = Enumerable.Range(0, 10).Where(j => j != i).ToArray(); return (k.Where(j => b[j] > 1.04).OrderByDescending(j => b[j]).ToArray(), k.Where(j => b[j] < 0.96).OrderBy(j => b[j]).ToArray()); }
        static string After(int i) { var (more, fewer) = Changed(i); return (more.Length > 0 ? $"More {List(more.Take(3))}. " : "") + (fewer.Length > 0 ? $"Fewer {List(fewer.Take(3))}. " : "") + "One change runs through the whole web."; }

        public void New() { int k = round++; if (k % 2 == 0) Reading(); else Without(new[] { 6, 3, 4, 7 }[k / 2 % 4]); }
        public void Reading()
        {
            trail.Clear(); Back(); var animals = Enumerable.Range(2, 8).ToArray(); int a = animals[Random.Next(8)]; var o = All[a];
            trail.Add("What does an arrow in a food web show?", "it points from the food to the eater: the way that the energy goes.", "The way that energy goes, from the food to the eater", ("Who hunts whom: from the eater to the food", "Look at the grass: its arrows point away from it."), ("Which animal is larger", "A grasshopper is smaller than a guineafowl, but what does the arrow mean?"));
            trail.Add("Which are the producers in this web?", "grass and acacia make their own food.", "Grass and acacia", ("Grasshopper and caterpillar", "They eat plants, so they are consumers."), ("Eagle and leopard", "They are at the top. Who makes food with sunlight?"));
            trail.AddOrder($"What kind of consumer is the {o.name.ToLowerInvariant()}?", $"the {o.name.ToLowerInvariant()} eats {List(Food(a))}: {(o.role == 2 ? "an" : "a")} {Roles[o.role].ToLowerInvariant()}.", new[] { "Herbivore", "Omnivore", "Carnivore" }, o.role - 1, "Follow the arrows that end at it. Do they come from plants, from animals, or from both?");
            trail.Add("Which one is a food chain from this web?", "grass → mouse → snake → eagle.", "grass → mouse → snake → eagle", ("eagle → snake → mouse → grass", "The arrows go from the food to the eater, so start with the producer."), ("mouse → grass → impala → leopard", "A chain starts with a producer, and grass does not eat mice."));
            trail.Add("What happens to all of them when they die?", "bacteria and fungi break them down, and the minerals go back to the soil.", "Decomposers break them down into minerals", ("They stay in the soil for ever", "Then the veld would be full of old leaves and bones."), ("The sun burns them up", "Living things do this work. Which ones?")); trail.Start();
        }
        /// <summary>One animal dies out: what happens to its food, and to what eats it?</summary>
        public void Without(int i)
        {
            trail.Clear(); Back(); gone.Index = i; var o = All[i]; int prey = Food(i).OrderByDescending(f => Balance(i)[f]).First(), eater = Eaters(i).OrderBy(f => Balance(i)[f]).First(); string p = All[prey].many, q = All[eater].many; bool grass = prey < 2; string[] ways = { "They increase", "They decrease", "They stay the same" }, one = { "It increases", "It decreases", "It stays the same" };
            trail.AddOrder($"All the {o.many} die of a disease. What happens to the {p} first?", $"the {p} increase{(prey == 0 ? "s" : "")}.", prey == 0 ? one : ways, 0, $"Who ate the {p}? Are there more or fewer of them now?").Then = () => removed = true;
            trail.Add("Why?", $"fewer animals eat the {p}.", $"Fewer animals eat the {p}", ($"The {p} get more food from the {o.many}", $"The {o.many} did not feed them. They ate them."), ("There is more rain", "The weather did not change. What did?"));
            trail.AddOrder($"What happens to the {q}?", $"the {q} decrease.", ways, 1, $"What do the {q} eat? One kind of their food is gone.");
            trail.Add("Why?", $"the {q} have less food.", "They have less food", ("They have more enemies", "Nothing new eats them. What did they lose?"), ($"They move in with the {p}", "Think of what they eat."));
            trail.Add("What do we call it when living things need each other like this?", "interdependence: a change in one reaches the others.", "Interdependence", ("Photosynthesis", "That is how plants make food."), ("Competition", "That is when two need the same food or space.")); trail.Start($"{o.name}: it eats {List(Food(i))}, and it is eaten by {List(Eaters(i))}.");
        }

        protected override void Tick(double dt)
        {
            Camera(); var want = Balance(Missing); for (int i = 0; i < 10; i++) now[i] = Ease(now[i], want[i], 1.6, dt); bool count = !Exploring && (Removing || trail.Moves.Count > 0 && trail.Moves[0].Ask.StartsWith("All the")); bars.Visible = barsLow.Visible = count; cross.Visible = removed; chosen.Visible = Exploring; title.Text = count ? "The bar shows how many there are" : "The arrows point from the food to the eater";
            foot.Text = count ? "green: as many as before, or more   red: fewer" : "green: producer   yellow: herbivore   purple: omnivore   red: carnivore"; if (Exploring) { int k = look.Index; var o = All[k]; double w = Half(o.name) + 0.08; Draw(chosen, Links.Where(l => l.food == k || l.eater == k).SelectMany(l => Arrow(l.food, l.eater)).Concat(Box(o.x - w, o.y - 0.37, o.x + w, o.y + 0.37)), 0.075); return; }
            if (!count) return; IEnumerable<(V3, V3)> Bar(Func<double, bool> which) => Enumerable.Range(0, 10).Where(i => which(now[i]) && now[i] > 0.02).Select(i => Seg(All[i].x - 0.55, All[i].y - 0.42, All[i].x - 0.55 + 1.1 * Math.Min(1.6, now[i]) / 1.3, All[i].y - 0.42)); Draw(bars, Bar(v => v >= 0.96), 0.13); Draw(barsLow, Bar(v => v < 0.96), 0.13);
            if (removed) { var o = All[gone.Index]; double w = Half(o.name); Draw(cross, new[] { Seg(o.x - w, o.y - 0.3, o.x + w, o.y + 0.3), Seg(o.x - w, o.y + 0.3, o.x + w, o.y - 0.3) }, 0.08); }
        }

        protected override Cell[] Measure()
        {
            if (!Removing || !removed) { Message = Removing ? "Remove it first." : "Choose Remove one to record."; return null; } string n = All[gone.Index].name; if (Table.Rows.Any(r => r[0].Text == n)) { Message = "You already have this row. Remove another one."; return null; } var (more, fewer) = Changed(gone.Index);
            Message = "Recorded. Look: its food becomes more, and its eaters become fewer."; return new Cell[] { n, more.Length == 0 ? "none" : All[more[0]].many, fewer.Length == 0 ? "none" : All[fewer[0]].many };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Roles", Marks = 4, Ask = "Give the role of each organism in the web.",
                Gaps = new Gaps { Heads = new[] { "Organism", "Role" }, Rows = new[] { "Grass | [0]", "Impala | [1]", "Guineafowl | [2]", "Leopard | [3]" }, All = new[] { new Gap("producer", "herbivore", "decomposer") { Help = "It makes its own food." }, new Gap("herbivore", "producer", "carnivore") { Help = "It eats only plants." }, new Gap("omnivore", "herbivore", "carnivore") { Help = "It eats grass seeds, and insects too." }, new Gap("carnivore", "herbivore", "omnivore") { Help = "It eats other animals." } } }, Why = "Follow the arrows that end at the organism: they come from its food."
            });
            Questions.Add(new Question
            {
                Concept = "One is gone", Marks = 2, Ask = "All the snakes disappear. What happens to the mice, and why?", Options = new[] { "They increase, because fewer animals eat them", "They decrease, because they lose their food", "They stay the same, because eagles don't eat mice", "They increase, because the grass grows faster" }, Why = "One mark is for the change, and one for the reason.",
                Slips = { new Slip { Option = 1, Code = "snake-food", Help = "Do mice eat snakes, or is it the other way round?" }, new Slip { Option = 2, Code = "web-read", Help = "Look at the arrow from the mouse to the eagle." } }
            });
            Questions.Add(new Question
            {
                Concept = "The arrows", Marks = 2, Ask = "Grass → mouse. What does this arrow mean?", Options = new[] { "The mouse eats the grass and gets its energy", "The grass eats the mouse", "The mouse makes the grass grow", "The mouse lives in the grass" }, Why = "Energy goes from the food to the eater.",
                Slips = { new Slip { Option = 1, Code = "arrow-reversed", Help = "The arrow points to the eater." } }
            });
            Questions.Add(new Question
            {
                Concept = "Decomposers", Marks = 2, Ask = "Why does the veld need decomposers?", Options = new[] { "They break down dead matter and give minerals back to the soil", "They make food with sunlight", "They eat living leopards", "They bring rain" }, Why = "Plants take the minerals up again, so the cycle goes on.",
                Slips = { new Slip { Option = 1, Code = "producer", Help = "That is what producers do." } }
            });
        }
    }

    /// <summary>Grade 8, the energy pyramid: about a tenth of the energy reaches the next level, so there are few lions.</summary>
    public class EnergyPyramid : Grade8Scene
    {
        static readonly string[] Names = { "Grass", "Grasshoppers", "Frogs", "Snakes", "Eagles" }, Levels = { "producers", "primary consumers", "secondary consumers", "tertiary consumers", "top consumers" }, Tints = { "86EFAC", "FDE68A", "FDBA74", "FCA5A5", "C4B5FD" };
        public static readonly string[] Kinds = { "Follow the energy", "Calculate and explain" };
        LabChoice kind; LabSlider plants, levels; Grade8Trail trail; readonly Shape[] step = new Shape[5]; readonly Sign[] name = new Sign[5], energy = new Sign[5]; Shape heat, sun; Sign title, foot; double phase; int round;
        public Grade8Trail Trail => trail; public static double At(double plants, int level) => plants / Math.Pow(10, level);

        public override string Id => "energy-pyramid";
        public override string Title => "Energy pyramid: why are there so few eagles?";
        public override string Topic => "Interactions and interdependence";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Calculate how much energy reaches each level of a food chain, and explain why the chain is short.";
        public override string[] Method => new[] { "Look at the energy in the grass, and then at each level above it.", "Give the grass more energy. What happens to all the other levels?", "Add levels, one by one. How much is left for the last one?", "Choose Calculate and explain. Divide by 10 for each step up." };
        public override string[] DataSheet => new[] { "About 10 % of the energy goes to the next level.", "Energy is measured in joules (J). 1 kJ = 1 000 J." };
        public override string Model => "Ten per cent is a rule of thumb: real food chains pass on between 5 % and 20 %. The steps are drawn wider than they should be. At the true scale the top one would be too thin to see.";

        protected override void Build()
        {
            Paper(); title = Words("", 0, 3.3, 0.36); foot = Words("", 0, -3.45, 0.28, "B45309"); sun = Disc("FBBF24", 0.5, -5.9, 2.9, 0.03); heat = Pen("F97316", 0.04); for (int i = 0; i < 5; i++) { step[i] = Pen(Tints[i], 0.03); double y = -2.45 + 1.12 * i, w = 3.6 - 0.68 * i; Rect(step[i], -1.2 - w, y - 0.5, -1.2 + w, y + 0.5); name[i] = Words($"{Names[i]}", -1.2, y + 0.14, 0.32); var l = Words(Levels[i], -1.2, y - 0.24, 0.23, "475569"); sub.Add(l); energy[i] = Words("", 4.9, y, 0.36, "B45309"); }
            kind = Choice("kind", "What to do", Kinds, () => { if (kind.Index == 0) Tell(); else New(); }); plants = Slider("plants", "Energy in the grass", 10000, 50000, 10000, 20000, "kJ", Tell); levels = Slider("levels", "Levels in the food chain", 2, 5, 1, 4, "", Tell); plants.Visible = levels.Visible = () => kind.Index == 0;
            trail = new Grade8Trail(this, Random, () => kind.Index == 1, "Next one", New); Read("Energy at the top", () => kind.Index == 1 && !trail.Finished ? "?" : Kj(At(plants.Value, (int)levels.Value - 1))); Tell(); Ask();
        }
        readonly List<Sign> sub = new List<Sign>(); static string Kj(double v) => Num(v, v < 10 ? 1 : 0) + " kJ";
        void Tell() => Message = levels.Value == 5 ? $"Only {Kj(At(plants.Value, 4))} of {Kj(plants.Value)} reaches the eagles. There is not enough for another level." : $"Each level gets about a tenth of the level below. The {Names[(int)levels.Value - 1].ToLowerInvariant()} get {Kj(At(plants.Value, (int)levels.Value - 1))}.";

        public void New() => Make(round++ % 3, 10000 * Random.Next(1, 6));
        /// <summary>0 calculate two steps, 1 where the energy goes, 2 why the chain is short.</summary>
        public void Make(int which, double grass)
        {
            trail.Clear(); plants.Value = grass; levels.Value = which == 2 ? 5 : 3; string G(double v) => Kj(v);
            if (which == 0)
            {
                trail.Add($"The grass has {G(grass)}. How much reaches the grasshoppers?", $"10 % of {G(grass)} is {G(grass / 10)}.", G(grass / 10), (G(grass * 0.9), "That is what is lost. Only 10 % goes on."), (G(grass / 2), "Ten per cent is a tenth. Divide by 10."));
                trail.Add("How much reaches the frogs?", $"again a tenth: {G(grass / 100)}.", G(grass / 100), (G(grass / 10), "That is the energy of the grasshoppers. Divide by 10 again."), (G(grass / 20), "Ten per cent of ten per cent is a hundredth."));
                trail.Add("How much of the energy of the grasshoppers does not reach the frogs?", "90 % is used or lost on the way.", "90 %", ("10 %", "That part does reach them."), ("100 %", "Then the frogs would starve."));
            }
            else if (which == 1)
            {
                trail.Add("Where does all the energy in this pyramid come from?", "the Sun: the grass stores the energy of light in glucose.", "From the Sun", ("From the soil", "The soil gives minerals, not energy."), ("From the eagles", "They are at the top. They take energy in."));
                trail.Add("Why does only about 10 % go to the next level?", "animals use energy to move and keep warm, and some leaves in their waste.", "Most is used for moving and lost as heat and waste", ("The animals hide the energy", "What does a grasshopper do all day? It needs energy for that."), ("The energy falls into the soil", "Some is in the waste. Where does most of it go?"));
                trail.Add("Is the lost energy destroyed?", "energy is never destroyed: most of it becomes heat.", "No, most of it becomes heat", ("Yes, it is gone", "Energy can only change into another form."), ("No, it goes back to the Sun", "It spreads out around the animals. In which form?"));
            }
            else
            {
                trail.Add("Why are there far fewer eagles than grasshoppers?", "very little energy is left at the top, so it can feed only a few.", "There is little energy left for the top level", ("Eagles are afraid of grasshoppers", "Look at the numbers on the right side."), ("Grasshoppers eat the eagles", "Follow the energy upwards."));
                trail.Add("Why does a food chain seldom have more than five levels?", "there is not enough energy for another level.", "Too little energy is left for a sixth level", ("There are only five kinds of animals", "There are very many kinds. What runs out?"), ("The animals become too large", "Some top consumers are quite small. What runs out?"));
                trail.Add("A drought halves the energy in the grass. What happens at the top?", "every level gets half, so fewer eagles can live.", "The eagles also get only half", ("Nothing, because eagles don't eat grass", "Their food needs the grass."), ("The eagles get more", "Each level is a tenth of the one below it."));
            }
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            Camera(); phase += dt; int n = (int)levels.Value; title.Text = "Energy in a food chain"; bool ask = kind.Index == 1 && !trail.Finished; for (int i = 0; i < 5; i++) { bool on = i < n; step[i].Visible = name[i].Visible = sub[i].Visible = energy[i].Visible = on; energy[i].Text = ask && i > trail.Done ? "?" : Kj(At(plants.Value, i)); }
            var h = new List<(V3, V3)>(); for (int i = 0; i < n; i++) { double y = -2.45 + 1.12 * i, w = 3.6 - 0.68 * i, s = 0.35 + 0.5 * ((phase * 0.6 + i * 0.3) % 1); V3 a = new V3(-1.2 - w - 0.1, y, 0), b = new V3(-1.2 - w - 0.1 - s, y + 0.12, 0); h.Add((a, b)); h.AddRange(Head(a, b, 0.2)); } Draw(heat, h, 0.06); foot.Text = "orange arrows: heat and waste, about 90 % at each level";
        }

        void Ask()
        {
            int k = 1000 * Random.Next(2, 9); Questions.Add(new Question { Concept = "Ten per cent", Marks = 2, Unit = "kJ", Ask = $"The plants in a pond hold {Num(k * 10, 0)} kJ. About how much energy reaches the secondary consumers?", Answer = () => k / 10.0, Why = "Producers to primary consumers is one step, and to secondary consumers is the second. Divide by 10 for each step.", Working = () => new[] { $"{Num(k * 10, 0)} ÷ 10 = {Num(k, 0)} kJ for the primary consumers", $"{Num(k, 0)} ÷ 10 = {Num(k / 10.0, 0)} kJ for the secondary consumers" }, Slips = { new Slip { Code = "one-step", Help = "That reaches the primary consumers. Go one step further.", Value = () => k }, new Slip { Code = "three-steps", Help = "You went one step too far.", Value = () => k / 100.0 } } });
            Questions.Add(new Question
            {
                Concept = "Energy is lost", Marks = 2, Ask = "Why does less energy reach each higher level?", Options = new[] { "Animals use energy to live, and much of it is lost as heat", "Higher animals need no energy", "The Sun shines less on them", "The plants take the energy back" }, Why = "Moving, keeping warm and growing all use energy.",
                Slips = { new Slip { Option = 1, Code = "no-energy", Help = "Every living thing needs energy." } }
            });
            Questions.Add(new Question
            {
                Concept = "Levels", Marks = 3, Ask = "In the chain grass → grasshopper → frog → snake, who is who?", Gaps = new Gaps { Heads = new[] { "Level", "Organism" }, Rows = new[] { "Producer | [0]", "Primary consumer | [1]", "Secondary consumer | [2]" }, All = new[] { new Gap("grass", "grasshopper", "frog", "snake") { Help = "It makes its own food." }, new Gap("grasshopper", "grass", "frog", "snake") { Help = "It eats the producer." }, new Gap("frog", "grass", "grasshopper", "snake") { Help = "It eats the primary consumer." } } }, Why = "Primary means first: the first one that eats."
            });
        }
    }

    /// <summary>Grade 8, the parts and levels of an ecosystem, adaptations, and what upsets the balance.</summary>
    public class EcosystemTrainer : Grade8Scene
    {
        public static readonly string[] Kinds = { "Parts and levels", "Adaptations", "Balance" };
        /// <summary>An organism, where it lives, what helps it, how, and whether it is something that it does.</summary>
        public static readonly (string who, string where, string what, string how, bool does)[] Adapted =
        {
            ("An aloe", "in the dry veld", "Thick leaves with a waxy skin", "they store water and lose very little", false), ("An African penguin", "in the cold sea", "Thick waterproof feathers", "they keep it warm and dry", false), ("A bat-eared fox", "in the hot, open veld", "Very large ears", "they give off heat and hear insects under the ground", false),
            ("A giraffe", "in the bushveld", "A very long neck", "it reaches leaves that others can't", false), ("A water lily", "in a pond", "Wide leaves with air inside", "they float and catch the light", false), ("A stone plant", "in the Karoo", "Leaves that look like pebbles", "animals don't notice it", false),
            ("A tortoise", "in the fynbos", "Pulling its head into its shell", "an enemy can't bite it", true), ("A swallow", "in South Africa only in summer", "Flying north before winter", "it always finds insects to eat", true), ("A meerkat", "in the Kalahari", "Taking turns to stand guard", "the others can look for food in safety", true)
        };
        /// <summary>What happens, whether people cause it, what follows, and what helps.</summary>
        public static readonly (string what, bool people, string then, string help)[] Upsets =
        {
            ("A long drought", false, "Plants die, and then the animals that eat them", "Save water, and keep fewer animals on the land"), ("Too many cattle on one farm", true, "The grass is eaten bare and the soil washes away", "Move the cattle from camp to camp"), ("Alien trees beside a river", true, "They use up the water and crowd out local plants", "Cut them down and plant local trees"),
            ("Poaching of rhinos", true, "The rhinos may die out", "Protect them, and don't buy their horn"), ("Plastic and sewage in a river", true, "Fish die, and the water makes people ill", "Clean the water before it goes back, and recycle"), ("A flood", false, "Soil and nests are washed away", "Keep plants on the river banks"), ("Trees cut down for firewood", true, "Birds and insects lose their homes", "Plant new trees and use other fuel")
        };
        static readonly (string term, string means)[] Level = { ("Population", "all the impala in one reserve"), ("Community", "all the plants and animals in one reserve"), ("Ecosystem", "a pond with all its living and non-living parts"), ("Biosphere", "all the places on Earth where there is life") };
        static readonly (string what, bool lives)[] Things = { ("Sunlight", false), ("Grass", true), ("Water", false), ("A beetle", true), ("The temperature", false), ("Bacteria in the soil", true), ("Wind", false), ("A mushroom", true), ("Soil", false) };
        LabChoice kind; Grade8Trail trail; Sign title, big, small; readonly Sign[] line = new Sign[6]; int round; string head = "", sub = "";
        public Grade8Trail Trail => trail;

        public override string Id => "ecosystem-trainer";
        public override string Title => "Ecosystems: parts, adaptations and balance";
        public override string Topic => "Interactions and interdependence";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Name the parts and levels of an ecosystem, explain adaptations, and say what upsets the balance and how to help.";
        public override string[] Method => new[] { "Choose Parts and levels. Sort living from non-living, and small from large.", "Choose Adaptations. Name the feature, and then say how it helps: that is the second mark.", "Choose Balance. Ask who causes the change, what follows, and what we can do.", "Repeat each part until you make no wrong choices." };
        public override string Model => "Each case is made short. In real life a change has many effects, and scientists measure them over years.";

        protected override void Build()
        {
            Paper(); title = Words("", 0, 3.2, 0.32, "475569"); big = Words("", 0, 2.2, 0.62, "15803D"); small = Words("", 0, 1.5, 0.34, "475569"); for (int i = 0; i < 6; i++) line[i] = Words("", 0, 0.55 - 0.62 * i, 0.29);
            kind = Choice("kind", "What to do", Kinds, () => New()); trail = new Grade8Trail(this, Random, () => true, "Next one", New) { Ending = () => trail.Wrong == 0 ? "No wrong choices." : "" }; Read("Rounds done", () => trail.Solved.ToString()); New(); Ask();
        }
        static string Low(string t) => char.ToLowerInvariant(t[0]) + t.Substring(1); int last = -1;
        public void New() { int n = kind.Index == 0 ? 3 : kind.Index == 1 ? Adapted.Length : Upsets.Length, k; if (kind.Index == 0) { Parts(round++ % n); return; } do k = Random.Next(n); while (k == last); last = k; if (kind.Index == 1) Adapt(k); else Upset(k); }
        public void Parts(int from)
        {
            trail.Clear(); head = "An ecosystem"; sub = "living and non-living parts together"; for (int i = 0; i < 3; i++) { var t = Things[(from * 3 + i) % Things.Length]; trail.AddOrder($"{t.what}: is it biotic or abiotic?", $"{Low(t.what)} is {(t.lives ? "biotic: it is or was alive" : "abiotic: it was never alive")}.", new[] { "Biotic (living)", "Abiotic (non-living)" }, t.lives ? 0 : 1, "Ask: does it grow, feed and make more of itself?"); }
            var l = Level[(from + round) % 4]; var no = Level.Where(o => o.term != l.term).OrderBy(_ => Random.Next()).Take(2); trail.Add($"What do we call {l.means}?", $"{l.term.ToLowerInvariant()}: {l.means}.", l.term, no.Select(o => (o.term, $"{o.term} means, for example, {o.means}.")).ToArray());
            trail.Add("Put them in order, from small to large.", "population, community, ecosystem, biosphere.", "population, community, ecosystem, biosphere", ("community, population, ecosystem, biosphere", "A population is one kind. A community has many kinds."), ("biosphere, ecosystem, community, population", "That is from large to small.")); trail.Start();
        }
        public void Adapt(int k)
        {
            trail.Clear(); var a = Adapted[k]; head = a.who; sub = a.where; var no = Adapted.Where(o => o.who != a.who && o.does == a.does).OrderBy(_ => Random.Next()).Take(2).ToArray();
            trail.Add($"{a.who} lives {a.where}. Which adaptation helps it?", $"{Low(a.what)}.", a.what, no.Select(o => (o.what, $"That helps {Low(o.who)}, {o.where}.")).ToArray());
            trail.Add("How does it help?", $"{a.how}.", Cap(a.how), no.Select(o => (Cap(o.how), $"That fits {Low(o.what)}. Think of {Low(a.what)}.")).ToArray());
            trail.AddOrder("Is this a part of its body, or something that it does?", a.does ? "it is a behaviour." : "it is a part of its structure.", new[] { "A part of its body", "Something that it does" }, a.does ? 1 : 0, a.does ? "It has to do it. It is not there all the time." : "It is there all the time, also when it rests.");
            trail.Add("What could happen to a kind that is not adapted when its surroundings change?", "it may move away or die out.", "It may move away or die out", ("It changes its body in a few days", "Adaptations take very many generations."), ("Nothing at all", "Think of a penguin in the Kalahari.")); trail.Start();
        }
        public void Upset(int k)
        {
            trail.Clear(); var u = Upsets[k]; head = u.what; sub = "upsets the balance"; var no = Upsets.Where(o => o.what != u.what).OrderBy(_ => Random.Next()).Take(2).ToArray();
            trail.AddOrder($"{u.what}: do people cause it directly, or is it natural?", u.people ? "people cause it." : "it is a natural event.", new[] { "People cause it", "It is natural" }, u.people ? 0 : 1, u.people ? "Could it happen if no people lived there?" : "It can happen where nobody lives.");
            trail.Add("What follows?", $"{Low(u.then)}.", u.then, no.Select(o => (o.then, $"That follows from {Low(o.what)}.")).ToArray()); trail.Add("What can we do?", $"{Low(u.help)}.", u.help, no.Select(o => (o.help, $"That helps against {Low(o.what)}.")).ToArray()); trail.Start();
        }

        protected override void Tick(double dt) { Camera(); title.Text = Kinds[kind.Index]; big.Text = head; small.Text = sub; int i = 0; foreach (var l in trail.Lines.Take(6)) { line[i].Text = Cap(l); line[i].Visible = true; i++; } for (; i < 6; i++) line[i].Visible = false; }

        void Ask()
        {
            Questions.Add(new Question { Concept = "Biotic and abiotic", Marks = 4, Ask = "Sort the parts of an ecosystem.", Gaps = new Gaps { Heads = new[] { "Part", "It is" }, Rows = new[] { "Water | [0]", "Grass | [1]", "Sunlight | [2]", "Bacteria | [3]" }, All = new[] { "abiotic", "biotic", "abiotic", "biotic" }.Select(r => new Gap(r, r == "biotic" ? "abiotic" : "biotic") { Help = "Biotic means living." }).ToArray() }, Why = "Living things depend on the non-living parts too." });
            Questions.Add(new Question
            {
                Concept = "Explain an adaptation", Marks = 2, Ask = "How do the needle-like leaves (thorns) of a cactus help it in a desert?", Options = new[] { "They lose very little water", "They catch a lot of light", "They store food for the winter", "They help it to float" }, Why = "A small surface loses less water. Thorns also keep animals away.",
                Slips = { new Slip { Option = 1, Code = "leaf-light", Help = "Thorns are thin. The green stem catches the light." } }
            });
            Questions.Add(new Question
            {
                Concept = "Population or community", Marks = 2, Ask = "What is a population?", Options = new[] { "All the organisms of one kind in an area", "All the kinds of organisms in an area", "All the people on Earth and nothing else", "The living and non-living parts of an area" }, Why = "All the impala in a reserve are a population. With all the other living things they are a community.",
                Slips = { new Slip { Option = 1, Code = "community", Help = "That is a community." }, new Slip { Option = 3, Code = "ecosystem", Help = "That is an ecosystem." } }
            });
            Questions.Add(new Question
            {
                Concept = "Overgrazing", Marks = 2, Ask = "Too many goats graze on one hill. What is the first effect?", Options = new[] { "The plants are eaten faster than they grow back", "More grass grows, because of the goats", "The goats become carnivores", "The rain stops" }, Why = "Bare soil then washes away, and even fewer plants grow.",
                Slips = { new Slip { Option = 1, Code = "more-grass", Help = "A few goats feed the soil. Too many eat it bare." } }
            });
        }
    }
}
