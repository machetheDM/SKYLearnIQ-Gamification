using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.AtpMatterAtoms;

namespace Quest.Lab
{
    /// <summary>A look into a liquid: the molecules, the forces between them, and what happens to both when the liquid boils.</summary>
    public class IntermolecularForces : AtpMatterExperiment
    {
        class Compound
        {
            public readonly string Name, Formula, Colour; public readonly double Boils, Start, X; public AtpMatterMolecule Molecule;
            public Compound(string name, string formula, double boils, double start, double x, string colour) { Name = name; Formula = formula; Boils = boils; Start = start; X = x; Colour = colour; }
        }
        // Boiling points in °C at 101,3 kPa from the CRC Handbook (tables in the Python package "chemicals"). X is what the graph shows along the bottom.
        static readonly Compound[][] sets =
        {
            new[] { new Compound("butane", "CH₃CH₂CH₂CH₃", -0.5, -40, 58, "64748B"), new Compound("propanal", "CH₃CH₂CHO", 48, 0, 58, "7C3AED"), new Compound("propan-1-ol", "CH₃CH₂CH₂OH", 97.2, 20, 60, "2563EB"), new Compound("ethanoic acid", "CH₃COOH", 117.9, 20, 60, "DC2626") },
            new[] { new Compound("propane", "CH₃CH₂CH₃", -42.1, -90, 44, "0891B2"), new Compound("pentane", "CH₃(CH₂)₃CH₃", 36.1, -10, 72, "2563EB"), new Compound("heptane", "CH₃(CH₂)₅CH₃", 98.4, 20, 100, "1E3A8A") },
            new[] { new Compound("pentane", "CH₃CH₂CH₂CH₂CH₃", 36.1, -10, 0, "2563EB"), new Compound("2-methylbutane", "CH₃CH(CH₃)CH₂CH₃", 27.8, -10, 1, "D97706"), new Compound("2,2-dimethylpropane", "CH₃C(CH₃)₂CH₃", 9.5, -14, 2, "DC2626") },
            new[] { new Compound("methane", "CH₄", -161.5, -180, 16, "64748B"), new Compound("ammonia", "NH₃", -33.3, -70, 17, "2563EB"), new Compound("water", "H₂O", 100, 20, 18, "DC2626"), new Compound("hydrogen fluoride", "HF", 20, -30, 20, "65A30D") }
        };
        static readonly string[] setNames = { "Kind of force", "Size", "Branches", "H on N, O or F" };
        static readonly double[] scales = { 0.215, 0.165, 0.2, 0.31 };
        static readonly string[] lineColours = { "D97706", "7C3AED", "2563EB" };
        const int Most = 16; const double Wide = 4.68, Tall = 2.86, Deep = 2.6, Floor = 0.62;

        LabChoice set, look; readonly LabChoice[] pick = new LabChoice[4];
        Prop heater; readonly AtpMatterModel[] many = new AtpMatterModel[Most]; AtpMatterModel one, two; readonly OrganicForce[] lines = new OrganicForce[16]; readonly Sign[] charges = new Sign[4];
        Sign name, outer, inner, lcd; readonly List<Compound> boiled = new List<Compound>(); readonly List<(int i, int a, int j, int b)> links = new List<(int, int, int, int)>();
        readonly V3[] home = new V3[Most], tilt = new V3[Most]; readonly double[] free = new double[Most]; int used; double scale, zoom, temperature, clock, boil, gap, swap, choose; int left = -1, right = -1; bool heating, done; Compound shown; bool pairShown;

        public override string Id => "intermolecular-forces";
        public override string Title => "Look into a liquid: the forces between molecules";
        public override string Topic => "Organic molecules";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "See the three kinds of forces between molecules, and find out how the kind of molecule, its size and its branches change the boiling point.";
        public override string[] Method => new[]
        {
            "Look at the molecules of the liquid. Dashed lines are forces BETWEEN molecules. Grey sticks are bonds INSIDE a molecule.",
            "Choose \"Two neighbours\" to see which atoms attract each other.",
            "Heat the liquid until it boils. Which lines disappear, and which sticks stay?",
            "Do this for every substance in the group. The graph shows the boiling points that you found.",
            "Choose the next group: size, then branches, then H on N, O or F."
        };
        public override string[] Safety => new[] { "Almost all these substances burn easily. Heat them only in a water bath or an oil bath, away from flames.", "Hydrogen fluoride is very poisonous and it attacks glass. It is never used in a school." };
        public override string Model => "The molecules are about 200 million times larger than in reality. A drop of liquid has far more of them, and each one has neighbours on all sides. In the real gas they are about ten times further apart than in the liquid. In the real gases of ethanoic acid and hydrogen fluoride, many molecules stay together in small groups. London forces act between all molecules, but the scene shows only the main kind of force for each substance.";
        public override string[] DataSheet => new[]
        {
            "Induced dipole forces (London forces): forces between non-polar molecules", "Dipole-dipole forces: forces between two polar molecules",
            "Hydrogen bonds: forces between molecules in which H is covalently bonded to N, O or F. They are a strong kind of dipole-dipole force.", "Strength for molecules of about the same size: London forces < dipole-dipole forces < hydrogen bonds"
        };

        Compound Now => sets[set.Index][pick[set.Index].Index];

        protected override void Build()
        {
            Scene.Look(0, 1.4, 0, 9.6, 6, 8);
            heater = Scene.Add("ParticleHeater"); heater.Scale = 1.3; heater.Tap = "heat"; lcd = Scene.Display(heater, "Display", 0.13, "FDE68A");
            var box = Scene.Add("ParticleBox", 0, 0.39, 0); box.Scale = 1.3;
            for (int i = 0; i < Most; i++) many[i] = new AtpMatterModel(Scene); one = new AtpMatterModel(Scene); two = new AtpMatterModel(Scene);
            for (int i = 0; i < lines.Length; i++) lines[i] = new OrganicForce(Scene, lineColours[0], 1);
            name = Scene.Label("", 0, -0.62, -1.62, 0.25); outer = Scene.Label("", 0.95, 0.24, -1.62, 0.19); inner = Scene.Label("Grey sticks: bonds inside a molecule", 0, -0.2, -1.62, 0.19, "475569");
            for (int i = 0; i < charges.Length; i++) charges[i] = Scene.Label("", 0, 0, 0, 0.17, "B91C1C");

            set = Choice("set", "What to compare", setNames, Fresh);
            for (int i = 0; i < sets.Length; i++) { int k = i; pick[i] = Choice("pick" + (i + 1), "Substance", sets[i].Select(c => Up(c.Name)).ToArray(), Fresh); pick[i].Visible = () => set.Index == k; }
            look = Choice("look", "Look at", new[] { "The liquid", "Two neighbours" }, () => Message = look.Index == 0 ? "This is the whole picture again. The molecules slide past each other." : Close_());
            var heat = Button("heat", "", () => { if (done) { Fresh(); return; } heating = true; Message = "The molecules move faster and faster."; }, true);
            heat.Text = () => done ? "Cool it again" : heating ? "It gets hotter…" : "Heat it until it boils"; heat.Enabled = () => !heating || done;
            Read("Temperature", () => Num(temperature, 0) + " °C"); Read("Boiling point", () => boiled.Contains(Now) ? Num(Now.Boils, 1) + " °C" : "not known yet");
            Fresh(); Message = "These are butane molecules in the liquid. Look for the dashed lines between them. Then heat the liquid."; Questions_();
        }
        static string Up(string s) => char.IsLetter(s[0]) ? char.ToUpper(s[0]) + s.Substring(1) : s;

        string Close_()
        {
            switch (Force)
            {
                case AtpMatterForce.London: return "The molecule is not polar. But its electrons move, so for a moment one side is slightly negative. This makes a dipole in its neighbour, and they attract.";
                case AtpMatterForce.Dipole: return "The O atom always pulls the shared electrons towards itself. The positive side of one molecule attracts the negative side of the other.";
                default: string el = Now.Molecule.El[Now.Molecule.Donors[0].on]; return $"H is bonded to {el}, and {el} pulls the electrons strongly. The H atom attracts the {el} atom of its neighbour.";
            }
        }
        AtpMatterForce Force => Now.Molecule.Force;

        void Fresh()
        {
            heating = done = false; boil = 0; gap = 0; temperature = Now.Start; left = right = -1; swap = 1.5; links.Clear(); Array.Clear(free, 0, Most);
            if (Now != shown) Load();
            Message = look.Index == 1 ? Close_() : $"This is liquid {Now.Name}. Compare the lines between the molecules. Then heat the liquid.";
        }

        void Load()
        {
            shown = Now; Now.Molecule ??= AtpMatterMolecule.Get(Now.Name).Pair(); var m = Now.Molecule; scale = scales[set.Index]; int n = m.At.Length;
            // Rows of molecules on the floor of the box: as many as fit, up to four next to each other.
            double lies = (m.At.Max(p => p.X) - m.At.Min(p => p.X) + 1.6) * scale, high = Math.Max(0.72, (m.At.Max(p => p.Y) - m.At.Min(p => p.Y) + 1.7) * scale);
            int across = Math.Max(2, Math.Min(4, (int)(Wide / lies))); double step = Wide / across; high = Math.Min(high, 0.85); used = across * 4;
            for (int i = 0; i < used; i++)
            {
                int x = i % across, back = i / across % 2, up = i / across / 2; home[i] = new V3((x - (across - 1) / 2.0) * step + (back == up ? 0.12 : -0.12), Floor + high * (0.36 + 0.95 * up), back == 0 ? -0.55 : 0.6);
                tilt[i] = new V3(360 * Any(i, 11), 0, (Any(i, 12) < 0.5 ? 0 : 180) + 24 * (Any(i, 13) - 0.5)); many[i].Load(m, m.At, scale, 10);
            }
            for (int i = used; i < Most; i++) many[i].Visible = false;
            zoom = Math.Min(0.46, Math.Min(4.4 / m.Width, 2.65 / m.Height)); one.Load(m, m.A, zoom, 14); two.Load(m, m.B, zoom, 14);
            string colour = lineColours[(int)m.Force]; foreach (var l in lines) l.Colour = colour;
            outer.Colour = colour; outer.Text = m.Force == AtpMatterForce.London ? "Orange lines: London forces" : m.Force == AtpMatterForce.Dipole ? "Violet lines: dipole-dipole forces" : "Blue lines: hydrogen bonds"; name.Text = Up(Now.Name) + ", " + Now.Formula; choose = 0;
        }

        protected override void Tick(double dt)
        {
            clock += dt;
            if (heating && !done)
            {
                if (temperature < Now.Boils) { temperature = Math.Min(Now.Boils, temperature + Math.Max(18, (Now.Boils - Now.Start) / 2.6) * dt); if (temperature >= Now.Boils) { if (!boiled.Contains(Now)) boiled.Add(Now); Message = $"It boils at {Num(Now.Boils, 1)} °C. The molecules leave each other, one after the other."; } }
                else if ((boil += dt / 4.5) >= 1) { boil = 1; done = true; Message = $"Now it is a gas. The forces between the molecules are overcome, but every {Now.Name} molecule is still whole."; }
            }
            double warm = Clamp((temperature - Now.Start) / (Now.Boils - Now.Start)); heater["Plate"].Glow = heating ? 0.5 : 0; heater["Plate"].Colour = heating ? "D9512C" : "4A3B38"; lcd.Text = Num(temperature, 0) + " °C";
            pairShown = look.Index == 1; Liquid(dt, warm); Pair(dt, warm);
        }

        V3 Where(int i, double warm)
        {
            double fast = 1 + 0.8 * warm, a = clock * fast; double move = 0.035 + 0.045 * warm;
            return home[i] + new V3(Math.Sin(a * (2.1 + Any(i, 1)) + i), Math.Sin(a * (2.6 + Any(i, 2)) + 2 * i), Math.Sin(a * (2.3 + Any(i, 3)) + 3 * i)) * move;
        }
        V3 Flight(int i)
        {
            double a = clock * 0.24, x = Wide / 2 - 0.55, z = Deep / 2 - 0.4;
            return new V3(-x + 2 * x * Bounce(Any(i, 4) + a * (0.7 + 0.6 * Any(i, 5))), Floor + 0.35 + (Tall - 0.95) * Bounce(Any(i, 6) + a * (0.7 + 0.6 * Any(i, 7))), -z + 2 * z * Bounce(Any(i, 8) + a * (0.7 + 0.6 * Any(i, 9))));
        }

        void Liquid(double dt, double warm)
        {
            // Now and then two neighbours change places, because in a liquid the molecules slide past each other.
            if (!heating && !pairShown && (swap -= dt) <= 0)
            {
                if (left >= 0) { (home[left], home[right]) = (home[right], home[left]); left = -1; swap = 0.5; }
                else { left = Random.Next(used); var near = Enumerable.Range(0, used).Where(j => j != left && (home[j] - home[left]).Length < 1.75).ToArray(); if (near.Length > 0) { right = near[Random.Next(near.Length)]; swap = 1.6; } else { left = -1; swap = 0.3; } }
            }
            else if (heating && left >= 0) left = -1;
            var m = Now.Molecule; double t = left >= 0 ? Smooth(1 - swap / 1.6) : 0;
            for (int i = 0; i < used; i++)
            {
                many[i].Visible = !pairShown; if (pairShown) continue;
                // The top of the liquid empties first.
                double turn = (used - 1 - i + 0.3) / used; free[i] = heating && temperature >= Now.Boils ? Clamp((boil - turn * 0.8) / 0.2) : 0; double k = Smooth(free[i]);
                var at = Where(i, warm); if (left >= 0 && (i == left || i == right)) { var to = home[i == left ? right : left] - home[i]; at = at + to * t + V3.Cross(to.Unit, V3.Up) * (0.42 * Math.Sin(Math.PI * t)); }
                var spin = tilt[i] + new V3(9 * Math.Sin(clock * 1.7 + i), 10 * Math.Sin(clock * 1.3 + 2 * i), 9 * Math.Sin(clock * 1.9 + 3 * i)) * (0.7 + warm) + new V3(70 * Any(i, 14) + 20, 50, 60 * Any(i, 15) - 30) * (k * (boil * 4.5 + (done ? clock : 0)));
                many[i].Put(V3.Lerp(at, Flight(i), k), spin);
            }
            foreach (var l in lines) l.Hide(); if (pairShown) return;
            if ((choose -= dt) <= 0) { choose = 0.25; Choose(m); }
            for (int n = 0; n < links.Count; n++)
            {
                var (i, a, j, b) = links[n]; if (free[i] > 0 || free[j] > 0) continue; V3 p = many[i].At + (m.At[a] * scale).Turned(many[i].Turn), q = many[j].At + (m.At[b] * scale).Turned(many[j].Turn), d = (q - p).Unit; double length = (q - p).Length;
                if (length < 1.35) lines[n].Show(p + d * (0.3 * scale), q - d * (0.4 * scale), m.Force == AtpMatterForce.London ? 0.016 : m.Force == AtpMatterForce.Dipole ? 0.021 : 0.027);
            }
        }

        /// <summary>Joins atoms that attract each other: each molecule with its nearest neighbour or neighbours.</summary>
        void Choose(AtpMatterMolecule m)
        {
            links.Clear(); int[] from, to;
            if (m.Force == AtpMatterForce.Hydrogen) { from = m.Donors.Select(d => d.h).ToArray(); to = m.Double >= 0 ? new[] { m.Double } : m.Acceptors; } else if (m.Force == AtpMatterForce.Dipole) { from = new[] { m.Double }; to = new[] { m.Carbon }; } else from = to = Enumerable.Range(0, m.El.Length).Where(i => m.El[i] == "C").ToArray();
            V3 At(int i, int a) => many[i].At + (m.At[a] * scale).Turned(many[i].Turn); var all = new List<(double far, int i, int a, int j, int b)>(); var places = Enumerable.Range(0, used).Select(i => to.Select(b => At(i, b)).ToArray()).ToArray();
            for (int i = 0; i < used; i++)
            {
                if (free[i] > 0) continue;
                foreach (int a in m.Force == AtpMatterForce.London ? new[] { from[i % from.Length], from[(i + from.Length / 2 + 1) % from.Length] }.Distinct() : from)
                {
                    var p = At(i, a); double best = 1e9; int bj = -1, bb = 0; for (int j = 0; j < used; j++) if (j != i && free[j] <= 0) for (int b = 0; b < to.Length; b++) { double far = (places[j][b] - p).Length; if (far < best) { best = far; bj = j; bb = b; } }
                    if (bj >= 0 && !all.Any(x => x.i == bj && x.j == i && m.Force == AtpMatterForce.London)) all.Add((best, i, a, bj, to[bb]));
                }
            }
            foreach (var x in all.OrderBy(x => x.far).Take(lines.Length)) links.Add((x.i, x.a, x.j, x.b));
        }

        void Pair(double dt, double warm)
        {
            one.Visible = two.Visible = pairShown; foreach (var c in charges) c.Visible = false; if (!pairShown) { gap = 0; return; }
            var m = Now.Molecule; gap = Ease(gap, heating && temperature >= Now.Boils ? (m.Force == AtpMatterForce.London || m.Force == AtpMatterForce.Dipole ? 1.3 : 2.2) : 0, 1.6, dt); double shake = 0.012 + 0.03 * warm, fly = Clamp(gap / 1.2);
            V3 middle = new V3(0, Floor + 1.38, 0), rock = new V3(6 * Math.Sin(clock * 0.9), 12 * Math.Sin(clock * 0.6) * (1 - 0.4 * fly), 0);
            V3 Side(double sign, double f) => middle + (m.Apart * (sign * gap / 2)).Turned(rock) + new V3(Math.Sin(clock * 7 * f), Math.Sin(clock * 8.3 * f + 1), 0) * shake;
            one.Put(Side(-1, 1), rock); two.Put(Side(1, 1.13), rock); V3 A(int i) => one.At + (m.A[i] * zoom).Turned(rock); V3 B(int i) => two.At + (m.B[i] * zoom).Turned(rock);
            for (int i = 0; i < Math.Min(lines.Length, m.Lines.Count); i++) { V3 p = A(m.Lines[i].a), q = B(m.Lines[i].b), d = (q - p).Unit; lines[i].Show(p + d * (0.33 * zoom), q - d * (0.43 * zoom), (m.Force == AtpMatterForce.London ? 0.022 : m.Force == AtpMatterForce.Dipole ? 0.032 : 0.042) * Math.Max(0, 1 - 1.6 * fly)); }
            void Charge(int k, V3 at, bool plus) { charges[k].Visible = true; charges[k].Text = plus ? "+" : "−"; charges[k].Colour = plus ? "B91C1C" : "1D4ED8"; charges[k].At = at; }
            if (m.Force == AtpMatterForce.London)
            {
                // The electrons of the first molecule swing, and those of its neighbour follow.
                if (fly > 0.6) return; bool now = Math.Sin(clock * 2.4) > 0;
                void Sides(int k, V3 place, V3[] at)
                {
                    double x = at.Min(p => p.X) * zoom - 0.3, low = at.Min(p => p.Y) * zoom, high = at.Max(p => p.Y) * zoom;
                    Charge(k, place + new V3(x, low + 0.12, 0).Turned(rock), now); Charge(k + 1, place + new V3(x, high - 0.12, 0).Turned(rock), !now);
                }
                Sides(0, one.At, m.A); Sides(2, two.At, m.B); return;
            }
            var (a, b) = m.Lines[0]; int plus1 = m.Force == AtpMatterForce.Dipole ? m.Carbon : m.Donors[0].h, minus1 = m.Force == AtpMatterForce.Dipole ? m.Double : m.Donors[0].on; var off = new V3(0, 0.34, -0.3); var down = new V3(0, -0.34, -0.3); bool stacked = Math.Abs(m.Apart.Y) > 0.7;
            Charge(0, A(plus1) + (stacked ? down : off), true); Charge(1, A(minus1) + (stacked ? down : off), false); Charge(3, B(minus1) + off, false); if (m.Double >= 0) Charge(2, B(plus1) + off, true);
        }

        public override Graph Graph()
        {
            int s = set.Index; var found = sets[s].Where(boiled.Contains).ToList(); if (found.Count == 0) return null;
            var g = new Graph { Title = "Boiling points that you found", X = s == 2 ? "Number of methyl branches" : "Molar mass (g·mol⁻¹)", Y = "Boiling point (°C)" };
            (g.MinX, g.MaxX, g.MinY, g.MaxY) = s == 0 ? (55, 65, -50, 150) : s == 1 ? (40, 110, -50, 150) : s == 2 ? (0, 3, 0, 50) : (14, 22, -200, 150);
            foreach (var c in found) g.Series.Add(new Series { Name = Up(c.Name), Colour = c.Colour, Points = { (c.X, c.Boils) } }); return g;
        }

        void Questions_()
        {
            Pick("Forces between and inside molecules", 2, "What is inside the bubbles when pure ethanol (CH₃CH₂OH) boils?", "Boiling overcomes the forces between the molecules. The covalent bonds inside them don't break, so the gas is still ethanol.",
                "Ethanol molecules that are far apart", ("Hydrogen gas and oxygen gas", "bonds-break", "Did the grey sticks inside the molecules break when the liquid boiled?"), ("Carbon, hydrogen and oxygen atoms", "bonds-break", "Did the grey sticks inside the molecules break when the liquid boiled?"), ("Air", "bubbles-of-air", "Where would so much air come from? Look at what leaves the liquid."));
            Pick("Hydrogen bonds", 2, "Which substance has hydrogen bonds between its molecules?", "In CH₃NH₂ there are H atoms bonded to N. In the others, all the H atoms are bonded to C.",
                "CH₃NH₂", ("CH₃F", "any-h-and-f", "The H atom must be bonded to N, O or F itself. Which atom are these H atoms bonded to?"), ("CH₃OCH₃", "any-h-and-o", "The H atom must be bonded to N, O or F itself. Which atom are these H atoms bonded to?"), ("CH₄", "any-h", "Which atom are these H atoms bonded to?"));
            Pick("Size of the molecule", 2, "At room temperature chlorine (Cl₂) is a gas, and iodine (I₂) is a solid. Both have non-polar molecules. What is the best explanation?", "Larger molecules have more electrons, so the London forces between them are stronger. More energy is needed to overcome them.",
                "I₂ molecules are larger, so the London forces between them are stronger", ("The bond between the two I atoms is stronger", "bonds-inside", "Melting and boiling don't break the bonds inside molecules."), ("I₂ has dipole-dipole forces, and Cl₂ has London forces", "non-polar-dipole", "The two atoms in I₂ are the same. Can one side stay negative?"), ("I₂ molecules are larger, so the London forces between them are weaker", "size-direction", "Compare the boiling points of propane, pentane and heptane."));
            Pick("Branches", 2, "Butane and 2-methylpropane are both C₄H₁₀. Which one has the lower boiling point, and why?", "The branched molecule is more like a ball. Its contact surface with its neighbours is smaller, so the London forces are weaker.",
                "2-methylpropane, because its London forces are weaker", ("Butane, because its London forces are weaker", "branching-direction", "Compare pentane with 2,2-dimethylpropane again."), ("2-methylpropane, because it has fewer covalent bonds", "bonds-inside", "Count the bonds. And do they break when the liquid boils?"), ("Neither, because their molar masses are the same", "mass-only", "Do pentane and 2,2-dimethylpropane boil at the same temperature?"));
            Pick("Same molar mass, different forces", 2, "Propanone (CH₃COCH₃) boils at 56 °C and 2-methylpropane at −12 °C. Their molar masses are the same. What is the best explanation?", "Propanone has a polar C=O group, so there are dipole-dipole forces between its molecules, as well as London forces. 2-methylpropane has London forces only.",
                "Propanone has dipole-dipole forces, which need more energy to overcome", ("Propanone has hydrogen bonds, which need more energy to overcome", "ketone-hydrogen-bonds", "Is any H atom in CH₃COCH₃ bonded to O?"), ("The C=O double bond needs more energy to break", "bonds-inside", "Do bonds inside a molecule break when a liquid boils?"), ("Propanone has stronger London forces, because its molecules are much larger", "size-direction", "Their molar masses are the same. Look at the kind of force."));
        }
    }
}
