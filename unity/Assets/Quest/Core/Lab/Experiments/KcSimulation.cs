using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// A closed container with a piston. Forward rate = kf[A]^a[B]^b and reverse rate = kr[C]^c with kf/kr = Kc(T), so the
    /// concentrations always settle at the real equilibrium constant. The graphs are the ones in NSC papers.
    /// </summary>
    public class KcSimulation : Experiment
    {
        class Reaction
        {
            public string Equation, Expression; public string[] Names; public int[] Nu; public double Kc, T, Heat, Energy, PerMinute; public double[] Start; public string[][] Atoms;
        }
        // Kc values: HI at 700 K, SO₃ at 1 000 K, NH₃ at 773 K. Heat and Energy (forward activation energy) are in kJ·mol⁻¹.
        static readonly Reaction[] All =
        {
            new Reaction { Equation = "H₂ + I₂ ⇌ 2HI", Expression = "[HI]² / ([H₂][I₂])", Names = new[] { "H₂", "I₂", "HI" }, Nu = new[] { 1, 1, 2 }, Kc = 54, T = 700, Heat = -9.5, Energy = 110, PerMinute = 0.5, Start = new[] { 1.0, 1.2, 0 }, Atoms = new[] { new[] { "F8FAFC", "F8FAFC" }, new[] { "8B3FC7", "8B3FC7" }, new[] { "8B3FC7", "F8FAFC" } } },
            new Reaction { Equation = "2SO₂ + O₂ ⇌ 2SO₃", Expression = "[SO₃]² / ([SO₂]²[O₂])", Names = new[] { "SO₂", "O₂", "SO₃" }, Nu = new[] { 2, 1, 2 }, Kc = 280, T = 1000, Heat = -198, Energy = 90, PerMinute = 0.35, Start = new[] { 1.2, 0.7, 0 }, Atoms = new[] { new[] { "F5C518", "E53935", "E53935" }, new[] { "E53935", "E53935" }, new[] { "F5C518", "E53935", "E53935", "E53935" } } },
            new Reaction { Equation = "N₂ + 3H₂ ⇌ 2NH₃", Expression = "[NH₃]² / ([N₂][H₂]³)", Names = new[] { "N₂", "H₂", "NH₃" }, Nu = new[] { 1, 3, 2 }, Kc = 0.06, T = 773, Heat = -92, Energy = 80, PerMinute = 0.2, Start = new[] { 1.4, 3.6, 0 }, Atoms = new[] { new[] { "2F6FE4", "2F6FE4" }, new[] { "F8FAFC", "F8FAFC" }, new[] { "2F6FE4", "F8FAFC", "F8FAFC", "F8FAFC" } } }
        };
        static readonly string[] Colours = { "2563EB", "059669", "DC2626" };
        static readonly string[] Changes = { "Add first reactant", "Remove product", "Push piston in", "Pull piston out", "Heat by 50 K", "Cool by 50 K", "Add a catalyst" };

        Reaction r; double[] n = new double[3]; double volume, temp, catalyst, clock, steady, wait; bool mystery, atRest;
        double pistonAt, kf0; int hidden;
        readonly List<(double t, double a, double b, double c, double f, double g)> trace = new List<(double, double, double, double, double, double)>();

        class Mol { public int Kind; public V3 At, V, Axis; }
        readonly List<Mol> mols = new List<Mol>(); Random chance;
        LabChoice pick, change, show; Prop vessel, screen; ScreenPlot plot; Shape[] curves; Sign heat, title; Sign[] keys; double drawn = 1;
        Emitter inlet;

        public override string Id => "equilibrium-kc";
        public override string Title => "Equilibrium in a closed container: graphs and Kc";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Follow a reaction to equilibrium, disturb it, and use your own readings to calculate the equilibrium constant, K<sub>c</sub>.";
        public override string[] Method => new[]
        {
            "Choose a reaction. Start with only reactants and let it reach equilibrium.",
            "Record the equilibrium concentrations.",
            "Make one change. Watch how the concentrations and the two rates react, until they are steady again.",
            "Record again. Do this for at least three rows, with one change of temperature.",
            "Try the mystery change, and work out from the graphs what was changed."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The change you make: concentration, volume or temperature"), ("Dependent", "Equilibrium concentrations"), ("Controlled", "The other two factors") };
        public override string[] Safety => new[] { "These gases are poisonous or explosive, and the real reactions need a strong steel container.", "Never heat a closed glass container." };
        public override string Model => "The equilibrium constants are close to the real values at these temperatures. The rates follow the balanced equation directly, which real reactions often don't, and the time scale is chosen so that you can watch. One second is one minute. The clock waits when nothing changes any more. Each molecule you see stands for about 0,05 mol.";
        public override string[] DataSheet => new[] { "K<sub>c</sub> = [products] / [reactants], each to the power of its coefficient", "c = n / V", "All three forward reactions are exothermic" };

        double Conc(int i) => n[i] / volume;
        double Kc => r.Kc * Boost(r.Heat, temp, r.T);
        double Product(int from, int to) { double p = 1; for (int i = from; i < to; i++) p *= Math.Pow(Math.Max(0, Conc(i)), r.Nu[i]); return p; }
        double Forward => kf0 * catalyst * Boost(r.Energy, temp, r.T) * Product(0, 2);
        double Reverse => kf0 * catalyst * Boost(r.Energy, temp, r.T) / Kc * Product(2, 3);

        protected override void Build()
        {
            chance = new Random(Seed + 5); hidden = Random.Next(4);
            Scene.Look(0.18, 2.0, 0, 10.3, 0, 9);
            vessel = Scene.Add("PistonVessel", -1.75, 0, 0); vessel.Tap = "go"; heat = Scene.Display(vessel, "Display", 0.21, "FDBA74");
            screen = Scene.Add("WallScreen", 1.75, 0.9, 0.9); screen.Scale = 0.86; var legs = Scene.Shape("1E2630").Block(1.2, 0.9, 0.3); legs.At = new V3(1.75, 0.45, 0.95);
            plot = new ScreenPlot(Scene, screen);
            title = plot.Label("Title", "", 0.2); plot.Label("XLabel", "Time (min)", 0.18);
            curves = Colours.Select(c => plot.Curve(c)).ToArray();
            keys = Colours.Select((c, i) => plot.Text("", new V3(1.72, 0, -0.1), 0.2, c)).ToArray();
            inlet = Scene.Emit(new Emitter { Size = 0.05, Colour = "FFFFFF", Speed = new V3(-1.6, 0.4, 0), Life = 0.5, Wander = 0.5 });

            pick = Choice("reaction", "Reaction", All.Select(x => x.Equation).ToArray(), Fresh); pick.Index = 0;
            change = Choice("change", "Change", Changes);
            var go = Button("go", "Make this change", () => Apply(change.Index), true); go.Enabled = () => atRest && Possible(change.Index); go.Text = () => atRest ? "Make this change" : "Wait for equilibrium…";
            var m = Button("mystery", "Mystery change", Mystery); m.Enabled = () => atRest && Possible(Secret) && !mystery;
            Button("fresh", "Start again with only reactants", Fresh);
            show = Choice("show", "Graph", new[] { "Concentration", "Rate" });
            Read("Temperature", () => mystery && !Solved ? "?" : Num(temp) + " K"); Read("Volume", () => Num(volume) + " dm³"); Read("Time", () => Num(clock, 0) + " min");
            Table.Columns = new[] { new Column("Reaction"), new Column("Temperature", "K", 0), new Column("Volume", "dm³", 1), new Column("First reactant", "mol·dm⁻³", 3), new Column("Second reactant", "mol·dm⁻³", 3), new Column("Product", "mol·dm⁻³", 3) };
            Table.Needed = 3; Table.MaxRows = 8;
            Fresh(); Ask();
        }

        // The mystery is one of: add first reactant, remove product, heat, add a catalyst.
        int Secret => new[] { 0, 1, 4, 6 }[hidden];
        bool Solved => Questions.Count > 0 && Questions[0].Closed;

        void Fresh()
        {
            r = All[pick.Index]; n = (double[])r.Start.Clone(); volume = 2; temp = r.T; catalyst = 1; clock = steady = 0; atRest = false; mystery = false; trace.Clear(); mols.Clear();
            kf0 = 1; kf0 = r.PerMinute * Conc(0) / Product(0, 2); pistonAt = volume;
            Sample(); Message = $"The container holds only {r.Names[0]} and {r.Names[1]}. Watch the graphs until equilibrium.";
        }

        bool Possible(int c) => c switch { 0 => n.Sum() < 5.4, 1 => n[2] > 0.1, 2 => volume > 1, 3 => volume < 4, 4 => temp < r.T + 100, 5 => temp > r.T - 100, _ => catalyst == 1 };

        void Mystery() { mystery = true; Apply(Secret); Message = "Something was changed. Look at both graphs, and then answer the first question."; }

        void Apply(int c)
        {
            if (Solved) mystery = false;
            Sample(); atRest = false; steady = 0; wait = 0;
            switch (c)
            {
                case 0: n[0] += 0.5; if (!mystery) { inlet.Colour = r.Atoms[0][0]; wait = 0.8; Message = $"Added 0,5 mol of {r.Names[0]}."; } break;
                case 1: n[2] *= 0.5; Message = $"Half of the {r.Names[2]} was removed."; break;
                case 2: volume = volume > 2 ? 2 : 1; Message = $"The volume is now {Num(volume)} dm³. All the concentrations jump."; break;
                case 3: volume = volume < 2 ? 2 : 4; Message = $"The volume is now {Num(volume)} dm³. All the concentrations drop."; break;
                case 4: temp += 50; Message = "Heated by 50 K."; break;
                case 5: temp -= 50; Message = "Cooled by 50 K."; break;
                default: catalyst = 4; Message = "Added a catalyst. Look at the rate graph."; break;
            }
            Sample();
        }

        void Sample() => trace.Add((clock, Conc(0), Conc(1), Conc(2), Forward, Reverse));

        protected override void Tick(double dt)
        {
            if (!atRest && dt > 0)
            {
                // Small steps, and never more than a small part of the smallest amount.
                double left = dt;
                for (int i = 0; i < 400 && left > 1e-9; i++)
                {
                    double speed = Math.Max(Forward, Reverse), least = Math.Min(Conc(0) / r.Nu[0], Conc(1) / r.Nu[1]), step = Math.Min(left, Math.Max(dt / 400, 0.01 * Math.Max(least, 1e-4) / Math.Max(speed, 1e-9)));
                    double x = (Forward - Reverse) * step * volume;
                    x = Math.Min(x, 0.5 * Math.Min(n[0] / r.Nu[0], n[1] / r.Nu[1])); x = Math.Max(x, -0.5 * n[2] / r.Nu[2]);
                    n[0] -= r.Nu[0] * x; n[1] -= r.Nu[1] * x; n[2] += r.Nu[2] * x; left -= step;
                }
                clock += dt;
                if (clock - trace[trace.Count - 1].t > 0.35) Sample();
                trace.RemoveAll(p => p.t < clock - 60);
                double f = Forward, g = Reverse; steady = Math.Abs(f - g) < 0.004 * Math.Max(f, g) ? steady + dt : 0;
                if (steady > 7) { atRest = true; if (!mystery) Message = "Equilibrium. Record the concentrations, or make a change."; else Message = "Equilibrium again. What was changed? See the first question."; }
            }
            Show(dt);
        }

        void Show(double dt)
        {
            pistonAt = Ease(pistonAt, volume, 7, dt == 0 ? 9 : dt);
            double floor = vessel.Anchor("Floor").Y, top = floor + pistonAt * 0.75;
            vessel["Piston"].Move = new V3(0, pistonAt * 0.75, 0);
            bool secret = mystery && !Solved; heat.Text = secret ? "? K" : Num(temp) + " K";
            double hot = secret ? 0.4 : 0.4 + (temp - r.T) / 250; vessel["Coil"].Colour = Mix("4A3B38", "F0522B", hot); vessel["Coil"].Glow = hot;
            inlet.At = vessel.Anchor("Inlet"); wait = Math.Max(0, wait - dt); inlet.Rate = wait > 0 ? 45 : 0;
            Molecules(dt, floor + 0.09, Math.Max(floor + 0.35, top - 0.09));
            if ((drawn += dt) > 0.25) { drawn = 0; Draw(); }
        }

        void Molecules(double dt, double low, double high)
        {
            const double R0 = 0.8; var middle = new V3(vessel.At.X, 0, vessel.At.Z);
            V3 Any() { double a = chance.NextDouble() * 2 * Math.PI, d = Math.Sqrt(chance.NextDouble()) * R0; return middle + new V3(d * Math.Cos(a), low + chance.NextDouble() * (high - low), d * Math.Sin(a)); }
            V3 Way() => new V3(chance.NextDouble() - 0.5, chance.NextDouble() - 0.5, chance.NextDouble() - 0.5).Unit;
            for (int k = 0; k < 3; k++)
            {
                int want = (int)Math.Round(n[k] / 0.05), have = mols.Count(m => m.Kind == k);
                for (; have > want; have--) mols.RemoveAt(mols.FindIndex(m => m.Kind == k));
                for (; have < want; have++) mols.Add(new Mol { Kind = k, At = Any(), V = Way(), Axis = Way() });
            }
            double speed = 1.1 * Math.Sqrt(mystery && !Solved ? 1 : temp / r.T); Scene.Dots.Clear();
            foreach (var m in mols)
            {
                m.At += m.V * (speed * dt); var d = m.At - middle; double x = d.X, z = d.Z, y = m.At.Y, vy = m.V.Y; double far = Math.Sqrt(x * x + z * z);
                if (far > R0) { var o = new V3(x / far, 0, z / far); m.V -= o * (2 * Math.Max(0, V3.Dot(m.V, o))); x *= R0 / far; z *= R0 / far; }
                if (y < low) { y = low; vy = Math.Abs(vy); } else if (y > high) { y = high; vy = -Math.Abs(vy); }
                m.V = new V3(m.V.X, vy, m.V.Z); m.At = middle + new V3(x, y, z);
                m.Axis = (m.Axis + V3.Cross(m.V, m.Axis) * (dt * 2)).Unit;
                var atoms = r.Atoms[m.Kind]; var side = V3.Cross(m.Axis, Math.Abs(m.Axis.Y) < 0.9 ? V3.Up : new V3(1, 0, 0)).Unit; var up = V3.Cross(m.Axis, side);
                for (int i = 0; i < atoms.Length; i++)
                {
                    bool h = atoms[i] == "F8FAFC"; V3 at = m.At;
                    if (atoms.Length == 2) at += m.Axis * (i == 0 ? -0.04 : 0.04);
                    else if (i > 0) { double a = i * 2 * Math.PI / (atoms.Length - 1); at += side * (0.066 * Math.Cos(a)) + up * (0.066 * Math.Sin(a)); }
                    Scene.Dots.Add(new Dot { At = at, Size = h ? 0.036 : 0.052, Alpha = 1, Colour = atoms[i] });
                }
            }
        }

        double End => Math.Max(30, clock); double Begin => Math.Max(0, End - 60);
        double Peak(bool rates) { double p = trace.Max(q => rates ? Math.Max(q.f, q.g) : Math.Max(q.a, Math.Max(q.b, q.c))); return p * 1.08; }

        void Draw()
        {
            plot.MinX = Begin; plot.MaxX = End + (End - Begin) * 0.08; plot.MaxY = Peak(false); title.Text = "Concentration";
            for (int k = 0; k < 3; k++)
            {
                double Y((double t, double a, double b, double c, double f, double g) p) => k == 0 ? p.a : k == 1 ? p.b : p.c;
                curves[k].Ribbon(trace.Select(p => plot.At(p.t, Y(p), 0.004 * (k + 1))).ToList(), 0.035);
            }
            // Names at the ends of the curves, kept apart.
            var last = trace[trace.Count - 1]; var ends = new[] { last.a, last.b, last.c }; var order = Enumerable.Range(0, 3).OrderBy(k => ends[k]).ToArray(); double y = 0;
            foreach (int k in order) { var at = plot.At(last.t, ends[k]); y = Math.Max(y + 0.2, at.Y); keys[k].Text = r.Names[k]; keys[k].At = new V3(Math.Min(at.X + 0.2, 1.85), y, -0.1); }
        }

        protected override Cell[] Measure()
        {
            if (!atRest) { Message = "Wait for equilibrium: the concentrations must be constant."; return null; }
            Message = "Recorded. Make a change and wait for the new equilibrium.";
            double Read(int i) => Math.Round(Conc(i), 3);
            return new Cell[] { r.Equation, mystery && !Solved ? (Cell)"?" : temp, volume, Read(0), Read(1), Read(2) };
        }

        public override Graph Graph()
        {
            bool rates = show.Index == 1;
            var g = new Graph { Title = rates ? "Reaction rate against time" : "Concentration against time", X = "Time (min)", Y = rates ? "Rate (mol·dm⁻³·min⁻¹)" : "Concentration (mol·dm⁻³)", MinX = Begin, MaxX = End, MinY = 0 };
            if (rates) { g.Series.Add(Line("Forward reaction", "2563EB", p => p.f)); g.Series.Add(Line("Reverse reaction", "DC2626", p => p.g)); }
            else { g.Series.Add(Line(r.Names[0], Colours[0], p => p.a)); g.Series.Add(Line(r.Names[1], Colours[1], p => p.b)); g.Series.Add(Line(r.Names[2], Colours[2], p => p.c)); }
            return g;
        }
        Series Line(string name, string colour, Func<(double t, double a, double b, double c, double f, double g), double> y)
        { var s = new Series { Name = name, Colour = colour, Line = true }; s.Points.AddRange(trace.Select(p => (p.t, y(p)))); return s; }

        // ---- questions on the learner's first row
        (Reaction r, double a, double b, double c) First()
        {
            if (Table.Rows.Count == 0) return (All[0], 0.12, 0.22, 1.19);
            var row = Table.Rows[0]; return (All.First(x => x.Equation == row[0].Text), Math.Max(0.001, row[3].Number), Math.Max(0.001, row[4].Number), Math.Max(0.001, row[5].Number));
        }
        double FirstKc() { var (q, a, b, c) = First(); return Math.Pow(c, q.Nu[2]) / (Math.Pow(a, q.Nu[0]) * Math.Pow(b, q.Nu[1])); }

        void Ask()
        {
            var facts = new[] { "Some of the first reactant was added", "Some of the product was removed", "The temperature was raised", "A catalyst was added" };
            var why = new[]
            {
                "Only the first reactant's concentration jumps up, so more of it was added. Then the reactants drop and the product rises.",
                "Only the product's concentration drops suddenly, so it was removed. Then more product forms.",
                "No concentration jumps, but both rates rise at once and the reverse rate rises more. That is heating: the reverse reaction is endothermic.",
                "The concentrations do not change at all, and both rates rise by the same amount. Only a catalyst does that."
            };
            Questions.Add(new Question
            {
                Concept = "Reading the graphs", Marks = 2, Ask = "Press “Mystery change” at equilibrium, and look at the concentration graph and the rate graph. What was changed?",
                Options = facts, Right = hidden, Why = why[hidden],
                Slips = Enumerable.Range(0, 4).Where(i => i != hidden).Select(i => new Slip { Option = i, Code = "misread-graph", Help = "Look at the first moment of the change. Does one concentration jump, or none? Do both rates jump equally?" }).ToList()
            });
            Questions.Add(new Question
            {
                Concept = "Calculating Kc", Marks = 3, Within = 0.04, Ask = "Use the concentrations in the first row of your table. Calculate K<sub>c</sub> for that reaction at that temperature.",
                Answer = FirstKc,
                Slips =
                {
                    new Slip { Code = "kc-upside-down", Value = () => 1 / FirstKc(), Help = "Products go at the top of the expression." },
                    new Slip { Code = "no-power", Value = () => { var (q, a, b, c) = First(); return c / (a * b); }, Help = "Use the coefficients in the balanced equation as powers." }
                },
                Working = () => { var (q, a, b, c) = First(); return new[] { "K<sub>c</sub> = " + q.Expression, $"Substitute [{q.Names[0]}] = {Num(a, 3)}, [{q.Names[1]}] = {Num(b, 3)} and [{q.Names[2]}] = {Num(c, 3)}", $"K<sub>c</sub> = {Num(FirstKc(), FirstKc() < 1 ? 3 : 1)}" }; }
            });
            Questions.Add(new Question
            {
                Concept = "What changes Kc", Marks = 2, Ask = "All three forward reactions here are exothermic. Which change makes K<sub>c</sub> smaller?",
                Options = new[] { "Raising the temperature", "Pulling the piston out", "Removing some product", "Lowering the temperature" },
                Right = 0, Why = "Only temperature changes K<sub>c</sub>. Heating favours the endothermic reverse reaction, so there is less product and K<sub>c</sub> is smaller.",
                Slips = { new Slip { Option = 1, Code = "kc-with-pressure", Help = "Only one factor changes K<sub>c</sub>. Compare K<sub>c</sub> for rows with different volumes." }, new Slip { Option = 2, Code = "kc-with-concentration", Help = "Only one factor changes K<sub>c</sub>." }, new Slip { Option = 3, Code = "heat-direction", Help = "You chose the right factor. Which reaction does cooling favour?" } }
            });
            int s = Random.Next(3); double a0 = new[] { 4, 6, 3 }[s], b0 = new[] { 3.5, 5, 2.5 }[s], z = new[] { 3, 4, 2 }[s], v = 2;     // moles, in 2 dm³
            double Value(double a, double b, double c) => c * c / (a * a * b);
            Questions.Add(new Question
            {
                Concept = "Kc from a table", Marks = 5, Within = 0.03, Ask = $"{Num(a0)} mol of SO₂ and {Num(b0)} mol of O₂ are sealed in an empty container of 2 dm³. At equilibrium there are {Num(z)} mol of SO₃. Calculate K<sub>c</sub> for 2SO₂ + O₂ ⇌ 2SO₃.",
                Answer = () => Value((a0 - z) / v, (b0 - z / 2) / v, z / v),
                Slips =
                {
                    new Slip { Code = "moles-not-concentration", Value = () => Value(a0 - z, b0 - z / 2, z), Help = "K<sub>c</sub> uses concentrations. Divide each number of moles by the volume." },
                    new Slip { Code = "ratio-ignored", Value = () => Value((a0 - z) / v, (b0 - z) / v, z / v), Help = "Use the mole ratio: 2 mol of SO₃ need only 1 mol of O₂." },
                    new Slip { Code = "used-initial", Value = () => Value(a0 / v, b0 / v, z / v), Help = "Use the concentrations at equilibrium, not the initial ones." },
                    new Slip { Code = "kc-upside-down", Value = () => 1 / Value((a0 - z) / v, (b0 - z / 2) / v, z / v), Help = "Products go at the top of the expression." }
                },
                Working = () => new[]
                {
                    $"SO₂: {Num(a0)} − {Num(z)} = {Num(a0 - z)} mol, so {Num((a0 - z) / v)} mol·dm⁻³", $"O₂: {Num(b0)} − {Num(z / 2)} = {Num(b0 - z / 2)} mol, so {Num((b0 - z / 2) / v)} mol·dm⁻³", $"SO₃: {Num(z)} mol, so {Num(z / v)} mol·dm⁻³",
                    "K<sub>c</sub> = [SO₃]² / ([SO₂]²[O₂])", $"= ({Num(z / v)})² ÷ (({Num((a0 - z) / v)})² × {Num((b0 - z / 2) / v)}) = {Num(Value((a0 - z) / v, (b0 - z / 2) / v, z / v))}"
                }
            });
            Questions.Add(new Question
            {
                Concept = "Rates at equilibrium", Marks = 2, Ask = "What does the rate graph show when the reaction has reached equilibrium?",
                Options = new[] { "The two rates are equal and larger than zero", "Both rates are zero", "The forward rate is larger than the reverse rate" },
                Right = 0, Why = "At equilibrium both reactions go on at the same rate, so the concentrations stay constant.",
                Slips = { new Slip { Option = 1, Code = "equilibrium-static", Help = "Look at the height of the two lines where they meet." }, new Slip { Option = 2, Code = "still-reacting", Help = "Then more product would keep forming. Look at the two lines again." } }
            });
        }
    }
}
