using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// A road map of organic reactions. The learner chooses a road, and picks what must be added and under which condition.
    /// Then the molecules react in space and on the page, and the taxi drives the road.
    /// </summary>
    public class ReactionMap : OrganicExperiment
    {
        enum Look { None, Heat, StrongHeat, Light, Metal }
        /// <summary>One set of molecules that react.</summary>
        class Course { public string Tab = "", Equation = "", Say = ""; public OrganicStructure[] Before, After; public Look Look; public string Metal = ""; }
        class Pick { public string Text, Help = ""; public bool Right; public int Road = -1; }       // Road is where this choice really leads
        class Road
        {
            public string From, To, Kind, Term, Task; public Pick[] Reagents, Conditions; public Course[] Courses;
            public bool Open; public LabChoice Reagent, Condition;
        }

        const string Addition = "Addition", Elimination = "Elimination", Substitution = "Substitution", Combustion = "Combustion", Esterification = "Esterification";
        static readonly Dictionary<string, string> colours = new Dictionary<string, string> { [Addition] = "15803D", [Elimination] = "C2410C", [Substitution] = "7C3AED", [Combustion] = "B91C1C", [Esterification] = "B91C1C" };
        static readonly string[] alcohols = { "Butan-1-ol (primary)", "Butan-2-ol (secondary)", "2-methylpropan-2-ol (tertiary)" };

        Road[] roads; AtpOrganicRoads map; OrganicReaction stage; Sign title, equation, nothing; Shape[] rays; Shape slab; Sign metal, how; Sign[] numbers; Shape[] flames; Shape waves;
        LabChoice road, alcohol, course; LabSlider follow;
        Course now; int driven = -1; double t, still, clock; bool running, done;

        public override string Id => "reaction-map";
        public override string Title => "A road map of organic reactions";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Find the reagent and the condition for each reaction between the homologous series, and see which bonds break and form.";
        public override string[] Method => new[]
        {
            "Choose a road on the map. Each road is one reaction.",
            "Choose what must be added, and the reaction condition. Then start the reaction.",
            "Watch the atoms. Bonds that break turn orange, and bonds that form are green.",
            "Move the slider to look at one moment. If there are two paths, compare the major product with the minor product.",
            "Open all 12 roads. Then plan a route of two roads."
        };
        public override string Model => "Each picture follows one set of molecules from start to end. Real reactions happen in several steps, they need time, and they often give a mixture of products. In a real solution many water molecules surround the ions. All members of a homologous series react in the same way, so one molecule stands for the whole town.";
        public override string[] DataSheet => new[] { "Black: C. White: H. Red: O. Brown: Br. Violet: Na⁺.", "HBr and Br₂ are examples. HCl and Cl₂ react in the same way. KOH reacts like NaOH." };
        public override string[] Safety => new[]
        {
            "Concentrated H₂SO₄ and concentrated NaOH burn the skin and the eyes. Wear goggles and gloves.",
            "Bromine, chlorine and hydrogen halides are poisonous and corrosive. They are used in a fume cupboard.",
            "Alcohols, alkanes and alkenes catch fire easily. Heat them in a water bath, away from flames."
        };

        static OrganicStructure M(string code, string name = "") => new OrganicStructure(code, name);
        static OrganicStructure[] Of(params string[] codes) => codes.Select(c => M(c)).ToArray();
        static Pick Yes(string text) => new Pick { Text = text, Right = true };
        static Pick No(string text, string help, int road = -1) => new Pick { Text = text, Help = help, Road = road - 1 };
        static string F(string formula) => OrganicStructure.Low(formula);

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 3.95, 0, 16.8, 0, 4);
            Rules();
            map = new AtpOrganicRoads(Scene, 0, 0.85, 11.1, 3.5, ("CO₂ + H₂O", -4.6, 2.1, 1.6), ("Alkane", -1.75, 2.1, 1.7), ("Haloalkane", 2.4, 2.1, 2.1), ("Alkene", -1.75, -0.35, 1.7), ("Alcohol", 2.4, -0.35, 1.8), ("Ester", 4.75, -0.35, 1.3));
            map.Add("Alkene", "Haloalkane", 0.54, 0.62); map.Add("Alkene", "Haloalkane", 0.16, 0.5); map.Add("Alkene", "Alcohol", -0.02, 0.4); map.Add("Alkene", "Alkane", 0.6);
            map.Add("Haloalkane", "Alkene", 0.22, 0.62); map.Add("Alcohol", "Alkene", 0.25, 0.4); map.Add("Alkane", "Alkene", -0.14); map.Add("Haloalkane", "Alcohol", 0.6);
            map.Add("Alcohol", "Haloalkane", -0.14); map.Add("Alkane", "Haloalkane", 0.2); map.Add("Alcohol", "Ester", 0, 0.35); map.Add("Alkane", "CO₂ + H₂O", 0, 0.35);
            int k = 0; foreach (string kind in new[] { Addition, Elimination, Substitution, Combustion }) Scene.Label(kind == Combustion ? "Other" : kind, -4.6, 0.9 - 0.42 * k++, -0.12, 0.22, colours[kind]);
            Scene.Label("Colour of an open road:", -4.35, 1.35, -0.12, 0.17, "475569");

            OrganicArt.Card(Scene, 0, 4.2, 0, 11.1, 2.35);
            stage = new OrganicReaction(Scene) { Gap = 1.7 };
            title = Scene.Label("", 0, 5.44, -0.3, 0.27, "1D4ED8"); equation = Scene.Label("", 0, 2.98, -0.3, 0.25, "0F172A"); nothing = Scene.Label("No reaction", 1.1, 8.35, -0.4, 0.4, "B45309");
            rays = Enumerable.Range(0, 4).Select(i => { var s = Scene.Shape("FDE047", 0.55, true); s.Tube(new[] { new V3(-4.6 + i * 1.5, 9.2, 0.9), new V3(-2.6 + i * 1.5, 5.75, 0.9) }, 0.05, 6); return s; }).ToArray();
            var points = new List<V3>(); var tri = new List<int>(); for (int i = 0; i < 19; i++) for (int j = 0; j < 3; j++) OrganicArt.Sphere(points, tri, new V3((i - 9) * 0.5 + j % 2 * 0.25, 0, j * 0.43), 0.26, 8);
            slab = Scene.Shape("A8B3C2").Set(points, tri); slab.At = new V3(0, 5.85, -0.2); metal = Scene.Label("", 4.95, 6.25, -0.4, 0.26, "334155");
            how = Scene.Label("", 1.1, 8.55, -0.4, 0.25, "B45309");
            // Two sets of flames that flicker in turn. Each flame has a bright inner part.
            flames = Enumerable.Range(0, 4).Select(i => { var f = Scene.Shape(i % 2 == 0 ? "F97316" : "FDE047", i % 2 == 0 ? 0.85 : 1, true); Flames(f, i / 2, i % 2 == 0 ? 1 : 0.5); f.At = new V3(0, 5.7, i % 2 == 0 ? 0.3 : 0.05); return f; }).ToArray();

            waves = Scene.Shape("EF4444", 0.85, true); points.Clear(); tri.Clear();
            for (int i = 0; i < 9; i++) { V3 Way(double y) => new V3(-3.6 + 0.9 * i + 0.09 * Math.Sin(y * 13), y, 0); for (double y = 0; y < 0.44; y += 0.05) OrganicArt.Line(points, tri, Way(y), Way(y + 0.05), 0.026, 0.01); }
            waves.Set(points, tri);
            numbers = Enumerable.Range(1, 4).Select(i => Scene.Label("C" + i, 0, 0, 0, 0.16, "1D4ED8")).ToArray();

            road = Choice("road", "Road", roads.Select((_, i) => (i + 1).ToString()).ToArray(), () => Choose(road.Index)); road.Index = -1;
            alcohol = Choice("alcohol", "Alcohol", alcohols, () => Plan()); alcohol.Visible = () => road.Index == 8;
            for (int i = 0; i < roads.Length; i++)
            {
                int n = i; var r = roads[i]; r.Reagents = r.Reagents.OrderBy(_ => Random.Next()).ToArray(); r.Conditions = r.Conditions.OrderBy(_ => Random.Next()).ToArray();
                r.Reagent = Choice("reagent" + (i + 1), "What must be added?", r.Reagents.Select(p => p.Text).ToArray(), () => Message = "Now choose the reaction condition."); r.Reagent.Index = -1;
                r.Condition = Choice("condition" + (i + 1), "Reaction condition", r.Conditions.Select(p => p.Text).ToArray(), () => Message = r.Reagent.Index < 0 ? "Now choose what must be added." : "Start the reaction to see if you are right."); r.Condition.Index = -1;
                r.Reagent.Visible = r.Condition.Visible = () => road.Index == n && driven < 0;
            }
            course = Choice("course", "Path", new[] { "Major product", "Minor product" }, () => Play(now == null ? 0 : course.Index)); course.Visible = () => done && road.Index >= 0 && roads[road.Index].Courses.Length == 2;
            follow = Slider("follow", "Follow the atoms", 0, 100, 1, 0, "%", () => { running = false; t = follow.Value / 100; }); follow.Visible = () => driven >= 0;
            var go = Button("go", "", () => { if (driven < 0) Start_(); else if (t >= 0.999) Play(course.Index); else running = !running; }, true);
            go.Enabled = () => road.Index >= 0 && (driven >= 0 || roads[road.Index].Reagent.Index >= 0 && roads[road.Index].Condition.Index >= 0);
            go.Text = () => driven < 0 ? "Start the reaction" : t >= 0.999 ? "Play again" : running ? "Pause" : "Carry on";
            Button("back", "Choose again on this road", () => Plan("Choose another reagent or condition.")).Visible = () => driven >= 0;
            Read("Open roads", () => $"{roads.Count(r => r.Open)} of {roads.Length}");
            Ask_();
            Message = "Choose a road on the map. Then find out what the reaction needs."; Show_();
        }

        // ---- the learner's choices
        void Choose(int i) { course.Index = 0; Plan(); }
        void Plan(string say = null)
        {
            driven = -1; done = false; running = false; t = 0; still = 0; Prepare();
            var r = roads[road.Index]; int n = road.Index + 1; Message = say ?? $"Road {n}: {(n == 9 ? "change this alcohol to a haloalkane with one Br atom." : r.Task)}" + (r.Open ? " This road is already open. You can drive it again." : ""); Show_();
        }
        /// <summary>Road 9 has other molecules for each kind of alcohol.</summary>
        void Prepare() { if (road.Index == 8) roads[8].Courses = new[] { HaloAlcohol(alcohol.Index) }; }

        void Start_()
        {
            var r = roads[road.Index]; var a = r.Reagents[r.Reagent.Index]; var c = r.Conditions[r.Condition.Index];
            if (!a.Right) { if (a.Road >= 0) Detour(a.Road, a.Help); else Stop(a.Help); return; }
            if (road.Index == 8) { string bad = Alcohol(c); if (bad != "") { Stop(bad); return; } }
            else if (!c.Right) { if (c.Road >= 0 && !(road.Index == 7 && a.Text == "H₂O")) Detour(c.Road, c.Help); else Stop(c.Help); return; }
            if (road.Index == 7) r.Courses = new[] { Hydrolysis(a.Text == "H₂O") };
            r.Open = true; done = true; course.Index = 0; Play(0);
        }
        /// <summary>A tertiary alcohol reacts at room temperature. The other two are slow and need a high temperature.</summary>
        string Alcohol(Pick c)
        {
            bool cold = c.Text.StartsWith("Room"), hot = c.Text.StartsWith("High"); if (!cold && !hot) return c.Help;
            if (alcohol.Index == 2) return cold ? "" : "This is a tertiary alcohol. It reacts quickly without a high temperature.";
            return hot ? "" : $"Almost nothing happens. A {(alcohol.Index == 0 ? "primary" : "secondary")} alcohol reacts slowly with HBr, and only at a high temperature.";
        }
        void Stop(string help) { driven = -1; still = 2.2; t = 0; Message = "This doesn't give the product. " + help; }
        /// <summary>The substances do react, but the taxi ends in another town.</summary>
        void Detour(int other, string help) { driven = other; done = false; now = roads[other].Courses[0]; Load(); t = 0; running = true; Message = help; }
        void Play(int i)
        {
            if (!done) { t = 0; running = driven >= 0; return; }
            var r = roads[road.Index]; i = Math.Min(i, r.Courses.Length - 1); driven = road.Index; now = r.Courses[i]; Load(); t = 0; running = true;
            Message = $"{r.Kind}{(r.Term == "" ? "" : ": " + r.Term)}. {now.Say}";
        }
        /// <summary>Shows the molecules of the chosen road before anything happens.</summary>
        void Show_() { if (road.Index < 0) { now = roads[0].Courses[0]; } else now = roads[road.Index].Courses[0]; Load(true); }
        /// <summary>Before the learner has chosen, only the compound that the road starts from is there. The other substance would give the answer away.</summary>
        void Load(bool alone = false)
        {
            var first = now.Before.Where(m => m.Code != "CC(=O)O:2").Take(1).ToArray();
            stage.Load(alone ? first : now.Before, alone ? first : now.After, 10.4, 0.74, new V3(0, 4.17, -0.02), 10.7, 2.02, 0.62, 1.15);
        }

        // ---- the scene
        protected override void Tick(double dt)
        {
            clock += dt; still = Math.Max(0, still - dt);
            if (running) { t += dt / 6; if (t >= 1) { t = 1; running = false; if (done) Message += roads.All(x => x.Open) ? " All 12 roads are open. Go to the questions." : " Choose the next road."; } }
            follow.Value = Math.Round(t * 100);
            bool on = driven >= 0, plain = road.Index < 0; double shake = still > 0 ? 0.12 * Math.Sin(still * 26) * still / 2.2 : 0;
            stage.Pose(new V3(0.35 + shake, 7.1, 0), new V3(-12, 15 * Math.Sin(clock * 0.55), 0), t);
            var r = plain ? null : roads[road.Index];
            title.Text = plain ? "Choose a road" : !on ? $"Road {road.Index + 1}: " + Goal(r) : done ? $"{r.Kind}{(r.Term == "" ? "" : ": " + r.Term)}" + (now.Tab == "" ? "" : $" ({now.Tab})") : $"This is road {driven + 1}, not road {road.Index + 1}";
            // The numbers of the C atoms, where the rule for the major product needs them.
            var chain = on && now.Tab != "" ? Enumerable.Range(0, now.Before[0].Atoms.Count).Where(i => now.Before[0].Atoms[i].El == "C").ToArray() : new int[0];
            for (int i = 0; i < numbers.Length; i++) { numbers[i].Visible = i < chain.Length; if (i < chain.Length) numbers[i].At = stage.Page(chain[i]) + new V3(0.2, -0.17, -0.1); }
            equation.Text = on ? now.Equation : ""; how.Text = on && (done || t > 0) ? r.Conditions[r.Condition.Index].Text : "";
            nothing.Visible = still > 0;
            for (int i = 0; i < roads.Length; i++) map.Paint(i, roads[i].Open ? colours[roads[i].Kind] : null, i == (on ? driven : road.Index));
            map.Drive(on ? driven : Math.Max(0, road.Index), on ? Smooth(Clamp((t - 0.15) / 0.7)) : 0, on ? 0 : shake * 0.7);
            // The condition, as long as the reaction runs.
            var look = on && t < 0.97 ? now.Look : Look.None; slab.Visible = metal.Visible = look == Look.Metal; metal.Text = now.Metal;
            foreach (var s in rays) { s.Visible = look == Look.Light; s.Alpha = 0.45 + 0.2 * Math.Sin(clock * 5); }
            bool hot = look == Look.StrongHeat; waves.Visible = look == Look.Heat; waves.At = new V3(0, 5.72 + 0.12 * (clock * 1.2 % 1), 0.2);
            for (int i = 0; i < 4; i++) { flames[i].Visible = hot; flames[i].Scale = new V3(1, (0.9 + 0.14 * Math.Sin(clock * 11 + i / 2 * 2.5)), 1); }
        }
        static void Flames(Shape shape, int from, double size)
        {
            var outline = new[] { (0.0, 0.0), (0.11, 0.08), (0.15, 0.2), (0.11, 0.38), (0.05, 0.55), (0.0, 0.7) }.Select(o => (r: o.Item1 * size, y: o.Item2 * size)).ToArray(); var points = new List<V3>(); var tri = new List<int>(); var one = new Shape().Spin(outline, 10);
            for (int i = from; i < 9; i += 2) { int k = points.Count; for (int j = 0; j < one.Points.Length; j += 3) points.Add(new V3(one.Points[j] - 3.6 + 0.9 * i, one.Points[j + 1], one.Points[j + 2])); tri.AddRange(one.Triangles.Select(x => x + k)); }
            shape.Set(points, tri);
        }
        string Goal(Road r) => road.Index == 8 ? alcohols[alcohol.Index].Split(' ')[0].ToLowerInvariant() + " → haloalkane" : r.From + " → " + r.To;

        // ---- the reactions
        static Course HaloAlcohol(int kind)
        {
            string[] from = { "CCCCO", "CC(O)CC", "CC(O)(_C)C" }, to = { "CCCCBr", "CC(Br)CC", "CC(Br)(_C)C" }, eq = { "CH3CH2CH2CH2OH + HBr → CH3CH2CH2CH2Br + H2O", "CH3CH(OH)CH2CH3 + HBr → CH3CHBrCH2CH3 + H2O", "(CH3)3COH + HBr → (CH3)3CBr + H2O" }, name = { "1-bromobutane", "2-bromobutane", "2-bromo-2-methylpropane" };
            return new Course
            {
                Equation = F(eq[kind]), Before = Of(from[kind], "HBr"), After = Of(to[kind], "O"), Look = kind == 2 ? Look.None : Look.StrongHeat,
                Say = $"The Br atom takes the place of the –OH group: {name[kind]} and water form. " + (kind == 2 ? "A tertiary alcohol reacts at room temperature. Now try the primary alcohol." : "This is slow, and it needs a high temperature. Compare it with the tertiary alcohol.")
            };
        }
        static Course Hydrolysis(bool water) => water
            ? new Course { Equation = F("CH3CHBrCH2CH3 + H2O → CH3CH(OH)CH2CH3 + HBr"), Before = Of("CC(Br)CC", "O"), After = Of("CC(O)CC", "HBr"), Look = Look.Heat, Say = "The –OH group takes the place of the Br atom: butan-2-ol and HBr form. With water alone the reaction is slower than with a dilute base." }
            : new Course { Equation = F("CH3CHBrCH2CH3 + NaOH → CH3CH(OH)CH2CH3 + NaBr"), Before = Of("CC(Br)CC", "[Na+]", "[OH-]"), After = Of("CC(O)CC", "[Na+]", "[Br-]"), Look = Look.Heat, Say = "The –OH group takes the place of the Br atom: butan-2-ol and NaBr form. The base must be dilute, and the heat mild." };

        void Rules()
        {
            const string ene = "but-1-ene", dilute = "Dilute, in water, mild heat", strong = "Concentrated, in ethanol, strong heat", joins = "H joins C1, which already has more H atoms. ", few = "H joins C2, which has fewer H atoms. ";
            const string leaves = "H leaves C3, the C atom with fewer H atoms, so the double bond is in the middle: but-2-ene is the major product.", other = "H leaves C1, the C atom with more H atoms. Only a little but-1-ene forms: the minor product.";
            var na = new[] { "[Na+]", "[OH-]" };
            roads = new[]
            {
                new Road
                {
                    From = ene, To = "2-bromobutane", Kind = Addition, Term = "hydrohalogenation", Task = $"change {ene} to 2-bromobutane, which has ONE Br atom.",
                    Reagents = new[] { Yes("HBr"), No("Br₂", "Br₂ puts two Br atoms on the chain. How many Br atoms does 2-bromobutane have?"), No("NaBr", "An alkene doesn't react with this salt. Which substance can give one H atom and one Br atom?"), No("H₂O", "Water has no Br atom to give.") },
                    Conditions = new[] { Yes("No water present"), No("Dilute, in water", "Then water would also join the double bond, and an alcohol would form."), No("Concentrated NaOH, strong heat", "That takes H and Br away from a haloalkane. You want to add them."), No("Pt, Pd or Ni as catalyst", "This metal catalyst is for a reaction with hydrogen gas.") },
                    Courses = new[]
                    {
                        new Course { Tab = "major product", Equation = F("CH2=CHCH2CH3 + HBr → CH3CHBrCH2CH3"), Before = Of("C=CCC", "HBr"), After = Of("CC(Br)CC"), Say = joins + "The Br atom joins C2. 2-bromobutane is the major product." },
                        new Course { Tab = "minor product", Equation = F("CH2=CHCH2CH3 + HBr → CH2BrCH2CH2CH3"), Before = Of("C=CCC", "BrH"), After = Of("C(Br)CCC"), Say = few + "Only a little 1-bromobutane forms: the minor product." }
                    }
                },
                new Road
                {
                    From = ene, To = "1,2-dibromobutane", Kind = Addition, Term = "halogenation", Task = $"change {ene} to 1,2-dibromobutane, which has TWO Br atoms.",
                    Reagents = new[] { Yes("Br₂"), No("HBr", "HBr gives only one Br atom to each molecule. That is road 1.", 1), No("NaBr", "An alkene doesn't react with this salt. Which substance has two Br atoms in each molecule?"), No("H₂", "Hydrogen gives an alkane. That is road 4.") },
                    Conditions = new[] { Yes("Room temperature, no light needed"), No("It only works in sunlight or with heat", "An alkane needs that. The double bond of an alkene reacts without it."), No("Pt, Pd or Ni as catalyst", "This metal catalyst is for a reaction with hydrogen gas."), No("Concentrated H₂SO₄, heat", "That acid takes water away from an alcohol. This road starts with an alkene.") },
                    Courses = new[] { new Course { Equation = F("CH2=CHCH2CH3 + Br2 → CH2BrCHBrCH2CH3"), Before = Of("C=CCC", "BrBr"), After = Of("C(Br)C(Br)CC"), Say = "The double bond opens, and each of its two C atoms gets a Br atom. The orange-brown colour of bromine disappears quickly." } }
                },
                new Road
                {
                    From = ene, To = "butan-2-ol", Kind = Addition, Term = "hydration", Task = $"change {ene} to butan-2-ol.",
                    Reagents = new[] { Yes("H₂O"), No("O₂", "The product also needs an extra H atom. Compare the two formulae."), No("H₂", "Hydrogen gives an alkane. That is road 4."), No("NaOH", "A base doesn't add to a double bond. Which small molecule can give H and OH?") },
                    Conditions = new[] { Yes("Excess water, a little strong acid as catalyst"), No("No catalyst", "Water alone hardly reacts with an alkene. A catalyst is needed."), No("Pt, Pd or Ni as catalyst", "This metal catalyst is for a reaction with hydrogen gas."), No("Concentrated H₂SO₄, strong heat", "That takes water away from an alcohol. You want to add water.") },
                    Courses = new[]
                    {
                        new Course { Tab = "major product", Equation = F("CH2=CHCH2CH3 + H2O → CH3CH(OH)CH2CH3"), Before = Of("C=CCC", "O"), After = Of("CC(O)CC"), Say = joins + "The –OH group joins C2. Butan-2-ol is the major product. The acid is dilute H₂SO₄ or H₃PO₄, and it isn't used up." },
                        new Course { Tab = "minor product", Equation = F("CH2=CHCH2CH3 + H2O → CH2(OH)CH2CH2CH3"), Before = Of("C=CCC", "O"), After = Of("C(O)CCC"), Say = few + "Only a little butan-1-ol forms: the minor product." }
                    }
                },
                new Road
                {
                    From = ene, To = "butane", Kind = Addition, Term = "hydrogenation", Task = $"change {ene} to butane.",
                    Reagents = new[] { Yes("H₂"), No("H₂O", "Water also brings an O atom, and butane has none."), No("HBr", "HBr also brings a Br atom, and butane has none."), No("NaOH", "Butane has only C and H atoms. What must be added?") },
                    Conditions = new[] { Yes("Pt, Pd or Ni as catalyst"), No("No catalyst", "The bond in H₂ is strong. Without a metal catalyst almost nothing happens."), No("Dilute H₂SO₄ as catalyst", "Acid is the catalyst for the addition of water. Hydrogen needs a metal."), No("Concentrated NaOH, strong heat", "That takes atoms away from a haloalkane. You want to add H atoms.") },
                    Courses = new[] { new Course { Equation = F("CH2=CHCH2CH3 + H2 → CH3CH2CH2CH3"), Before = Of("C=CCC", "HH"), After = Of("CCCC"), Look = Look.Metal, Metal = "Pt, Pd or Ni", Say = "On the metal, the bond in H₂ breaks. Each C atom of the double bond gets an H atom. The unsaturated molecule becomes saturated." } }
                },
                new Road
                {
                    From = "2-bromobutane", To = "but-2-ene", Kind = Elimination, Term = "dehydrohalogenation", Task = "change 2-bromobutane to but-2-ene.",
                    Reagents = new[] { Yes("NaOH or KOH"), No("H₂SO₄", "That acid takes H and OH away from an alcohol. Here H and Br must leave."), No("H₂", "Hydrogen adds H atoms. Here an H atom must leave."), No("HBr", "HBr adds H and Br. Here they must leave.") },
                    Conditions = new[] { Yes(strong), No(dilute, "With a dilute base and mild heat, the –OH group takes the place of Br. The taxi goes along road 8, to an alcohol.", 8), No("Room temperature, no water", "The base needs strong heat to take H and Br away."), No("Pt, Pd or Ni as catalyst", "This metal catalyst is for a reaction with hydrogen gas.") },
                    Courses = new[]
                    {
                        new Course { Tab = "major product", Equation = F("CH3CHBrCH2CH3 + NaOH → CH3CH=CHCH3 + NaBr + H2O"), Before = Of(new[] { "CC(Br)CC" }.Concat(na).ToArray()), After = Of("CC=CC", "[Na+]", "[Br-]", "O"), Look = Look.StrongHeat, Say = "H and Br leave, and the base takes them up. " + leaves },
                        new Course { Tab = "minor product", Equation = F("CH3CHBrCH2CH3 + NaOH → CH2=CHCH2CH3 + NaBr + H2O"), Before = Of(new[] { "CC(Br)CC" }.Concat(na).ToArray()), After = Of("C=CCC", "[Na+]", "[Br-]", "O"), Look = Look.StrongHeat, Say = other }
                    }
                },
                new Road
                {
                    From = "butan-2-ol", To = "but-2-ene", Kind = Elimination, Term = "dehydration", Task = "change butan-2-ol to but-2-ene.",
                    Reagents = new[] { Yes("H₂SO₄ or H₃PO₄"), No("NaOH", "A base takes H and Br away from a haloalkane. An alcohol needs an acid that takes up water."), No("H₂O", "Water must leave this molecule. Don't add more."), No("H₂", "Hydrogen adds H atoms. Here an H atom must leave.") },
                    Conditions = new[] { Yes("Concentrated, with heat"), No("Dilute, at room temperature", "A dilute acid contains much water, so it can't take water away from the alcohol."), No("Pt, Pd or Ni as catalyst", "This metal catalyst is for a reaction with hydrogen gas."), No("In sunlight", "Light helps an alkane to react with a halogen. It doesn't help here.") },
                    Courses = new[]
                    {
                        new Course { Tab = "major product", Equation = F("CH3CH(OH)CH2CH3 → CH3CH=CHCH3 + H2O"), Before = Of("CC(O)CC"), After = Of("CC=CC", "O"), Look = Look.StrongHeat, Say = "H and OH leave as water. " + leaves },
                        new Course { Tab = "minor product", Equation = F("CH3CH(OH)CH2CH3 → CH2=CHCH2CH3 + H2O"), Before = Of("CC(O)CC"), After = Of("C=CCC", "O"), Look = Look.StrongHeat, Say = other }
                    }
                },
                new Road
                {
                    From = "hexane", To = "ethene + butane", Kind = Elimination, Term = "cracking", Task = "break the long molecule hexane into ethene and butane.",
                    Reagents = new[] { Yes("Nothing else"), No("O₂", "Oxygen would burn the hexane."), No("H₂", "The products together have the same atoms as hexane. Nothing is added."), No("Br₂", "The products have no Br atoms. Nothing is added.") },
                    Conditions = new[] { Yes("High temperature and high pressure"), Yes("A catalyst, at a lower temperature and pressure"), No("Room temperature", "The bonds between C atoms are strong. Much more energy is needed to break them."), No("Dilute NaOH, mild heat", "A base doesn't react with an alkane.") },
                    Courses = new[] { new Course { Equation = F("C6H14 → C4H10 + C2H4"), Before = Of("CCCCCC"), After = Of("CCCC", "C=C"), Look = Look.StrongHeat, Say = "A bond between two C atoms breaks. A shorter alkane and an alkene form. High temperature and pressure do this without a catalyst. With a catalyst, a lower temperature and pressure are enough." } }
                },
                new Road
                {
                    From = "2-bromobutane", To = "butan-2-ol", Kind = Substitution, Term = "hydrolysis", Task = "change 2-bromobutane to butan-2-ol.",
                    Reagents = new[] { Yes("NaOH or KOH"), Yes("H₂O"), No("H₂SO₄", "Which substance can give an –OH group to take the place of Br?"), No("O₂", "The product also has an extra H atom on the O atom. Which substance can give –OH?") },
                    Conditions = new[] { Yes(dilute), No(strong, "With a concentrated base in ethanol and strong heat, H and Br leave. The taxi goes along road 5, to an alkene.", 5), No("High temperature and high pressure", "That breaks the carbon chain."), No("Pt, Pd or Ni as catalyst", "This metal catalyst is for a reaction with hydrogen gas.") },
                    Courses = new[] { Hydrolysis(false) }
                },
                new Road
                {
                    From = "alcohol", To = "haloalkane", Kind = Substitution, Term = "", Task = "",
                    Reagents = new[] { Yes("HBr"), No("Br₂", "Water must also form, so the reagent must give an H atom too."), No("NaOH", "A base gives an –OH group. Here the –OH group must leave."), No("H₂", "The product has a Br atom. Which substance can give it?") },
                    Conditions = new[] { Yes("Room temperature"), Yes("High temperature"), No("Dilute NaOH, mild heat", "That changes a haloalkane back to an alcohol: road 8."), No("Pt, Pd or Ni as catalyst", "This metal catalyst is for a reaction with hydrogen gas.") },
                    Courses = new[] { HaloAlcohol(0) }
                },
                new Road
                {
                    From = "butane", To = "2-bromobutane", Kind = Substitution, Term = "halogenation", Task = "change butane to 2-bromobutane.",
                    Reagents = new[] { Yes("Br₂"), No("HBr", "HBr adds to a double bond, and butane has none."), No("NaBr", "An alkane doesn't react with this salt."), No("H₂O", "Water has no Br atom to give.") },
                    Conditions = new[] { Yes("Light or heat"), No("Room temperature, in the dark", "The orange-brown colour stays. An alkane needs energy before it reacts with bromine."), No("Pt, Pd or Ni as catalyst", "This metal catalyst is for a reaction with hydrogen gas."), No("Dilute H₂SO₄ as catalyst", "That is the catalyst for adding water to an alkene.") },
                    Courses = new[] { new Course { Equation = F("CH3CH2CH2CH3 + Br2 → CH3CHBrCH2CH3 + HBr"), Before = Of("CCCC", "BrBr"), After = Of("CC(Br)CC", "HBr"), Look = Look.Light, Say = "Light breaks the bond in Br₂. One Br atom takes the place of an H atom, and HBr also forms. It is slower than the addition to an alkene." } }
                },
                new Road
                {
                    From = "ethanol", To = "ethyl ethanoate", Kind = Esterification, Term = "", Task = "change ethanol to the ester ethyl ethanoate.",
                    Reagents = new[] { Yes("Ethanoic acid"), No("Ethene", "An ester is made from an alcohol and a carboxylic acid."), No("Methanoic acid", "That acid gives another ester: ethyl methanoate. Look at the last part of the name."), No("Water", "Water is a product of this reaction.") },
                    Conditions = new[] { Yes("Concentrated H₂SO₄ as catalyst, heat"), No("Concentrated NaOH, strong heat", "A base would react with the acid. This reaction needs an acid as catalyst."), No("Pt, Pd or Ni as catalyst", "This metal catalyst is for a reaction with hydrogen gas."), No("Room temperature, no catalyst", "Without heat and a catalyst this reaction is far too slow.") },
                    Courses = new[] { new Course { Equation = F("CH3COOH + CH3CH2OH → CH3COOCH2CH3 + H2O"), Before = Of("CC(=O)O:2", "OCC"), After = Of("CC(=O)OCC", "O:2"), Look = Look.Heat, Say = "The –OH of the acid and the H of the alcohol leave as water. The two parts join through an O atom. Use a water bath, because the alcohol burns easily." } }
                },
                new Road
                {
                    From = "methane", To = "CO₂ + H₂O", Kind = Combustion, Term = "", Task = "burn methane, the main part of natural gas, completely.",
                    Reagents = new[] { Yes("Excess O₂"), No("A little O₂", "Then poisonous carbon monoxide or soot also forms. For complete combustion, use excess oxygen."), No("CO₂", "CO₂ is a product. It puts a fire out."), No("H₂O", "Water is a product. It puts a fire out.") },
                    Conditions = new[] { Yes("A flame or a spark"), No("Room temperature, no flame", "Gas and air can mix without burning. They need energy to start."), No("Dilute H₂SO₄ as catalyst", "That is the catalyst for adding water to an alkene."), No("In the cold, with light", "Light helps an alkane to react with a halogen. Burning needs a flame or a spark.") },
                    Courses = new[] { new Course { Equation = F("CH4 + 2O2 → CO2 + 2H2O") + " + energy", Before = Of("C", "O=O", "O=O"), After = Of("O=C=O", "O", "O"), Look = Look.StrongHeat, Say = "Every C–H bond breaks. The atoms form carbon dioxide and water, and much energy is released. That is why alkanes are used as fuels." } }
                }
            };
        }

        // ---- questions
        void Ask_()
        {
            var sort = new (string eq, string[] right, string why, string[] wrong)[]
            {
                (F("CH3CHClCH3 + NaOH → CH3CH=CH2 + NaCl + H2O"), new[] { "Elimination", "Dehydrohalogenation" }, "H and Cl leave the haloalkane, and a double bond forms.", new[] { "Substitution", "Hydrolysis", "Dehydration" }),
                (F("CH3CH=CH2 + H2O → CH3CH(OH)CH3"), new[] { "Addition", "Hydration" }, "The double bond opens, and water is added. Nothing leaves.", new[] { "Substitution", "Hydrolysis", "Hydrogenation" }),
                (F("CH3CH2Cl + NaOH → CH3CH2OH + NaCl"), new[] { "Substitution", "Hydrolysis" }, "The –OH group takes the place of the Cl atom. No double bond forms.", new[] { "Elimination", "Hydration", "Dehydrohalogenation" })
            }[Random.Next(3)];
            var many = new Question { Concept = "Classify a reaction", Marks = 2, Ask = $"Which TWO terms describe the reaction {sort.eq}?", Why = sort.why, Options = sort.right.Concat(sort.wrong).ToArray(), Rights = new[] { 0, 1 } };
            many.Slips.Add(new Slip { Option = 2, Code = "wrong-kind", Help = "Look at the C atoms. Does a double bond open, does a double bond form, or does neither happen?" });
            many.Slips.Add(new Slip { Option = 3, Code = "words-mixed-up", Help = "Hydrolysis changes a haloalkane to an alcohol. Hydration adds water to an alkene." }); many.Slips.Add(new Slip { Option = 4, Code = "wrong-term", Help = "Which atoms were added, or which atoms left?" });
            Questions.Add(many);

            bool ol = Random.Next(2) == 0; string wet = "Dilute NaOH(aq) and mild heat", hot = "Concentrated NaOH in ethanol and strong heat";
            Ask("Choose the reaction condition", 2, $"A learner has 2-chloropropane and wants to make {(ol ? "propan-2-ol" : "propene")}. What must the learner use?", ol ? "A dilute base with mild heat puts –OH in the place of Cl. A hot, concentrated base in ethanol gives an alkene." : "A hot, concentrated base in ethanol takes H and Cl away. A dilute base with mild heat gives an alcohol.",
                ol ? wet : hot, (ol ? hot : wet, "conditions-swapped", ol ? "Those conditions make a double bond." : "Those conditions put an –OH group in the place of the Cl atom."), ("Concentrated H₂SO₄ and heat", "wrong-reagent", "That reagent takes water away from an alcohol."), ("Water and platinum", "wrong-reagent", "Platinum is the catalyst for a reaction with hydrogen gas."));

            var major = new (string ask, string right, string minor, string wrong, string help, string why)[]
            {
                ("HCl is added to 2-methylpropene, CH₂=C(CH₃)CH₃.", "2-chloro-2-methylpropane", "1-chloro-2-methylpropane", "1,2-dichloro-2-methylpropane", "One molecule of HCl has only one Cl atom.", "C1 has 2 H atoms and C2 has none. H joins C1, and Cl joins C2."),
                ("Water is added to pent-1-ene, CH₂=CHCH₂CH₂CH₃, with an acid as catalyst.", "pentan-2-ol", "pentan-1-ol", "pentane", "The –OH group also joins the molecule.", "C1 has 2 H atoms and C2 has 1. H joins C1, and –OH joins C2."),
                ("2-bromopentane, CH₃CHBrCH₂CH₂CH₃, is heated with concentrated NaOH in ethanol.", "pent-2-ene", "pent-1-ene", "pentan-2-ol", "That forms with a dilute base and mild heat.", "C1 has 3 H atoms and C3 has 2. H leaves C3, the C atom with fewer H atoms.")
            }[Random.Next(3)];
            Ask("Name the major product", 2, major.ask + " Write down the IUPAC name of the MAJOR organic product.", major.why, major.right, (major.minor, "minor-product-chosen", "That is the minor product. Compare the H atoms on the C atoms on both sides."), (major.wrong, "wrong-product", major.help));

            Ask("Alcohols and hydrogen halides", 2, "Which alcohol reacts quickly with HCl at room temperature, and what is the organic product?", "The –OH group of this alcohol is on a C atom that is bonded to three other C atoms, so it is a tertiary alcohol. Primary and secondary alcohols react slowly and need a high temperature.",
                "2-methylbutan-2-ol. It forms 2-chloro-2-methylbutane.", ("Butan-1-ol. It forms 1-chlorobutane.", "primary-alcohol", "Which kind of alcohol reacts best with HX? Look at road 9 again."), ("Butan-2-ol. It forms 2-chlorobutane.", "secondary-alcohol", "Which kind of alcohol reacts best with HX? Look at road 9 again."), ("2-methylbutan-2-ol. It forms 2-methylbut-2-ene.", "wrong-product", "HCl gives a Cl atom to the molecule."));

            string strongBase = "concentrated NaOH in ethanol, strong heat", acid = "concentrated H₂SO₄, heat", little = "water, a little H₂SO₄ as catalyst", weak = "dilute NaOH, mild heat";
            string Route(string a, string b) => $"Step 1: {a}. Step 2: {b}.";
            var route = new (string from, string to, string mid, string right, string w1, string h1, string w2, string h2, string w3, string h3)[]
            {
                ("propan-1-ol", "propan-2-ol", "propene", Route(acid, little), Route(little, acid), "Step 1 starts with an alcohol. Water can only be added to a double bond.", Route(strongBase, little), "Which substance takes water away from an alcohol?", Route(acid, "H₂, with Pt"), "Step 2 gives an alkane."),
                ("1-bromopropane", "2-bromopropane", "propene", Route(strongBase, "HBr, no water"), Route(weak, "HBr, no water"), "Step 1 gives propan-1-ol. HBr then changes it back to 1-bromopropane.", Route("HBr, no water", strongBase), "The start is a haloalkane. HBr can't be added to it.", Route(strongBase, "Br₂, room temperature"), "Step 2 puts two Br atoms on the chain."),
                ("ethane", "ethanol", "bromoethane", Route("Br₂, in light", weak), Route(little, "Br₂, in light"), "Water can't be added to an alkane.", Route("Br₂, in light", strongBase), "Step 2 gives ethene.", Route("HBr, no water", weak), "HBr doesn't react with an alkane.")
            }[Random.Next(3)];
            Ask("Plan a route in two steps", 3, $"Which route changes {route.from} to {route.to}?", $"The compound in the middle is {route.mid}. Step 1 makes it, and step 2 changes it to {route.to}.", route.right, (route.w1, "steps-in-wrong-order", route.h1), (route.w2, "wrong-reagent", route.h2), (route.w3, "wrong-second-step", route.h3));
        }
    }
}
