using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// Four reversible reactions in a furnace with a window, from almost no product to almost only product. The concentrations
    /// settle at the real equilibrium constant. With the door open the gas escapes, and there is no equilibrium.
    /// </summary>
    public class KcSize : Experiment
    {
        /// <summary>The first two gases react to give the last one or two. Limestone gives one gas and has no gas on the left.</summary>
        class Reaction { public string Name, Equation, Expression, Quotient, Mark; public string[] Gases; public int[] Nu; public double Kc, T, Heat, Speed; public bool Solid; }
        // Kc: worked out at each temperature from the CRC enthalpies of formation and entropies at 298 K and TRC heat capacities
        // (chemicals 1.x package). Limestone: its CO₂ pressure is 101,3 kPa at 1 170 K (897 °C), so [CO₂] = p ÷ RT = 0,0104.
        // Heat is the heat of reaction at that temperature in kJ·mol⁻¹. Speed is chosen for the scene.
        static readonly Reaction[] All =
        {
            new Reaction { Name = "H₂ + Cl₂ ⇌ 2HCl", Equation = "H₂(g) + Cl₂(g) ⇌ 2HCl(g)", Expression = "Kc = [HCl]² ÷ ([H₂][Cl₂])", Quotient = "[HCl]² ÷ ([H₂][Cl₂])", Mark = "HCl", Gases = new[] { "H₂", "Cl₂", "HCl" }, Nu = new[] { -1, -1, 2 }, Kc = 3.3e10, T = 1000, Heat = -188, Speed = 0.6 },
            new Reaction { Name = "CO + H₂O ⇌ CO₂ + H₂", Equation = "CO(g) + H₂O(g) ⇌ CO₂(g) + H₂(g)", Expression = "Kc = [CO₂][H₂] ÷ ([CO][H₂O])", Quotient = "[CO₂][H₂] ÷ ([CO][H₂O])", Mark = "CO₂ + H₂", Gases = new[] { "CO", "H₂O", "CO₂", "H₂" }, Nu = new[] { -1, -1, 1, 1 }, Kc = 0.99, T = 1100, Heat = -34, Speed = 0.33 },
            new Reaction { Name = "N₂ + O₂ ⇌ 2NO", Equation = "N₂(g) + O₂(g) ⇌ 2NO(g)", Expression = "Kc = [NO]² ÷ ([N₂][O₂])", Quotient = "[NO]² ÷ ([N₂][O₂])", Mark = "NO", Gases = new[] { "N₂", "O₂", "NO" }, Nu = new[] { -1, -1, 2 }, Kc = 3.6e-4, T = 2000, Heat = 183, Speed = 0.007 },
            new Reaction { Name = "CaCO₃ ⇌ CaO + CO₂", Equation = "CaCO₃(s) ⇌ CaO(s) + CO₂(g)", Expression = "Kc = [CO₂]", Quotient = "[CO₂]", Mark = "", Gases = new[] { "CO₂" }, Nu = new[] { 1 }, Kc = 0.0104, T = 1170, Heat = 160, Speed = 0.0045, Solid = true }
        };
        const double Start0 = 0.01, Rock = 0.03, Show = 1800, Leak = 0.8, Cold = 298;   // mol·dm⁻³ of each gas at the start, mol of limestone, molecules shown for 1 mol, share of the gas that escapes each second, K
        const string Reactant = "2563EB", Product = "F97316";

        Reaction r; double[] n; double stone, lime, temp, clock, began, oldKc; bool hot, open, atRest, empty; int changes;
        LabChoice pick, from, catalyst, change; Prop furnace, lumps; Shape slab, left, right; Sign shown, slabName, equation, expression, leftText, rightText, doorText; RatesEquilibriumBoard board; Reading ratio;
        readonly Dictionary<Reaction, (Shape, Sign)> marks = new Dictionary<Reaction, (Shape, Sign)>(); readonly List<(double t, double f, double g)> trace = new List<(double, double, double)>();
        AtpChangeGas gas; double doorAt, glow; string bar = "";

        public override string Id => "kc-size";
        public override string Title => "What a high or a low Kc means";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Look into a furnace at equilibrium. See what is inside when K<sub>c</sub> is very high, about 1, or very low, and what happens when the door is open.";
        public override string[] Method => new[]
        {
            "Choose a reaction and heat the closed furnace. Wait for equilibrium, and look at the bar of reactants and products.",
            "Do the same with the other reactions. Compare the bars with the place of each reaction on the K<sub>c</sub> scale.",
            "Start one reaction with only products. A reversible reaction reaches the same equilibrium from both sides.",
            "Make one change at equilibrium. Does the value of K<sub>c</sub> change?",
            "Open the door for the limestone reaction, and see whether it can still reach equilibrium."
        };
        public override string[] Safety => new[] { "These gases are poisonous or explosive, and the furnace is very hot. Don't try this at school.", "Never heat a gas in a closed glass container." };
        public override string Model => "The K<sub>c</sub> values are real values at these temperatures. The first three were calculated from published enthalpies, entropies and heat capacities, and the one for limestone from the temperature at which its CO₂ reaches 101,3 kPa. The speed of each reaction was chosen so that you can watch it. You see only a few molecules, so a very small amount may show as none.";
        public override string[] DataSheet => new[] { "aA + bB ⇌ cC + dD: K<sub>c</sub> = [C]<sup>c</sup>[D]<sup>d</sup> ÷ ([A]<sup>a</sup>[B]<sup>b</sup>)", "Use only gases and dissolved substances in K<sub>c</sub>. Leave out solids and pure liquids.", "Closed system: isolated from its surroundings", "Open system: continuously interacts with its environment", "Reversible reaction: products can be converted back to reactants, and vice versa" };

        // ---- the reaction. The volume is 1 dm³, so amounts are also concentrations.
        double Kc => r.Kc * Boost(r.Heat, temp, r.T); double Catalyst => catalyst.Index == 1 && !r.Solid ? 3 : 1;
        double Side(int sign, double x = 0) { double p = 1; for (int i = 0; i < n.Length; i++) if (r.Nu[i] * sign > 0) p *= Math.Pow(Math.Max(0, n[i] + r.Nu[i] * x), Math.Abs(r.Nu[i])); return p; }
        double Ratio { get { double under = Side(-1); return under < 1e-30 ? double.NaN : Side(1) / under; } }
        // Both rates use the square root of the products of the concentrations, so their ratio still gives Kc at equilibrium.
        double Speed => r.Speed * Catalyst * Boost(60, temp, r.T);
        double Forward => r.Solid ? stone > 1e-9 ? Speed : 0 : Speed * Math.Sqrt(Side(-1));
        double Reverse => r.Solid ? lime > 1e-9 ? Speed * n[0] / Kc : 0 : Speed * Math.Sqrt(Side(1) / Kc);
        /// <summary>How far the forward reaction must still go to reach equilibrium, in mol.</summary>
        double ToGo()
        {
            if (r.Solid) return Math.Max(-Math.Min(lime, n[0]), Math.Min(stone, Kc - n[0]));
            double low = -1e9, high = 1e9; for (int i = 0; i < n.Length; i++) if (r.Nu[i] < 0) high = Math.Min(high, n[i] / -r.Nu[i]); else low = Math.Max(low, -n[i] / r.Nu[i]);
            for (int i = 0; i < 80; i++) { double mid = (low + high) / 2; if (Side(1, mid) < Kc * Side(-1, mid)) low = mid; else high = mid; }
            return (low + high) / 2;
        }
        void Move(double x) { for (int i = 0; i < n.Length; i++) n[i] = Math.Max(0, n[i] + r.Nu[i] * x); if (r.Solid) { stone = Math.Max(0, stone - x); lime = Math.Max(0, lime + x); } }
        /// <summary>For tests: Q or Kc now, and the share of products.</summary>
        public (double ratio, double kc, double share) Now => (r.Solid ? n[0] : Ratio, Kc, Share);
        double Share { get { double a = r.Solid ? stone : n.Where((_, i) => r.Nu[i] < 0).Sum(), b = r.Solid ? lime : n.Where((_, i) => r.Nu[i] > 0).Sum(); return a + b < 1e-12 ? 0 : b / (a + b); } }

        /// <summary>A number as in 3,3 × 10¹⁰.</summary>
        static string Science(double v)
        {
            if (double.IsNaN(v) || double.IsInfinity(v)) return "no reactants"; if (v <= 0) return "0"; if (v >= 0.01 && v < 1000) return Num(v, v < 0.1 ? 4 : v < 10 ? 2 : 1);
            int e = (int)Math.Floor(Math.Log10(v)); double m = v / Math.Pow(10, e); if (m >= 9.95) { m = 1; e++; } return Num(m, 1) + " × 10" + Raise(e);
        }
        static string Raise(int e) => string.Concat(e.ToString().Select(c => c == '-' ? '⁻' : "⁰¹²³⁴⁵⁶⁷⁸⁹"[c - '0']));

        protected override void Build()
        {
            r = All[0]; Scene.Look(0.32, 2.42, 0, 10.4, 0, 8);
            furnace = Scene.Add("AtpChangeFurnace", -0.15, 0, 0); shown = Scene.Display(furnace, "Display", 0.2, "FDBA74"); furnace.Tap = "go"; lumps = Scene.Add("AtpChangeLumps", -0.15, 0.4, 0);
            slab = Scene.Shape("C7CDD4"); slab.Block(0.7, 0.14, 0.5).At = new V3(0.95, 0.47, 0.1); slabName = Scene.Label("catalyst", 0.95, 0.72, -0.2, 0.16); doorText = Scene.Label("", 2.25, 0.16, -0.95, 0.19);
            gas = new AtpChangeGas(Scene, new Random(Seed + 3), () => (furnace.Anchor("Low") + new V3(0.08, r.Solid ? 0.35 : 0.06, 0.05), furnace.Anchor("High") - new V3(0.1, 0.06, 0.05)), () => furnace.Place(new V3(1.6 + 0.2, 1.2, 0)));
            gas.Solid = i => lumps.Place(new V3(-1.24 + i % 6 * 0.4, 0.3, -0.24 + i / 6 % 2 * 0.42));

            board = new RatesEquilibriumBoard(Scene, 0, 2.4, 1.1, 1.12, "", "").Table(); foreach (int side in new[] { -1, 1 }) Scene.Shape("1E2630").Block(0.14, 2.6, 0.14).At = new V3(side * 1.75, 1.3, 1.3);
            equation = board.Text("", 0, 2.19, 0.23, "0F172A"); expression = board.Text("", 0, 1.88, 0.2, "1E3A8A"); left = board.Line(Reactant); right = board.Line(Product); leftText = board.Text("", -1.1, 1.18, 0.17, Reactant); rightText = board.Text("", 1.1, 1.18, 0.17, "C2410C");
            var line = board.Line("334155"); line.Tube(new[] { Log(-5), Log(11) }, 0.014, 6); foreach (int e in new[] { -5, 0, 5, 10 }) { var t = board.Line("334155"); var p = Log(e); t.Tube(new[] { p - V3.Up * 0.06, p + V3.Up * 0.06 }, 0.012, 6); board.Text(e == 0 ? "1" : "10" + Raise(e), p.X, 0.46, 0.17); }
            board.Text("low Kc", -1.5, 0.24, 0.17, Reactant); board.Text("Size of Kc", 0.1, 0.24, 0.17); board.Text("high Kc", 1.45, 0.24, 0.17, "C2410C");
            foreach (var x in All.Where(x => !x.Solid)) { var p = Log(Math.Log10(x.Kc)); var ball = board.Line("7C3AED"); ball.Ball(0.07); ball.At = p; marks[x] = (ball, board.Text(x.Mark, p.X - (x.Kc > 1e9 ? 0.05 : 0), p.Y + 0.2, 0.17, "6D28D9")); ball.Visible = marks[x].Item2.Visible = false; }

            pick = Choice("reaction", "Reaction", All.Select(x => x.Name).ToArray(), () => Fresh()); from = Choice("from", "Start with", new[] { "Only reactants", "Only products" }, () => Fresh()); catalyst = Choice("catalyst", "Catalyst", new[] { "Without", "With" }, () => Fresh());
            var go = Button("go", "Heat the closed furnace", Heat, true); go.Visible = () => !hot; pick.Visible = from.Visible = () => !hot; catalyst.Visible = () => !hot && !r.Solid;
            change = Choice("change", "Change", new[] { "Add more of a reactant", "Heat it by 100 K" }); var make = Button("make", "Make this change", Change, true); change.Visible = make.Visible = () => hot && !open && !empty; make.Enabled = () => atRest && changes < 3; make.Text = () => atRest || changes >= 3 ? "Make this change" : "Wait for equilibrium…";
            var door = Button("door", "Door", Door); door.Visible = () => hot && !empty; door.Text = () => open ? "Close the door" : "Open the door";
            Button("again", "Start again with a cold furnace", () => Fresh()).Visible = () => hot;
            ratio = new Reading { Value = () => r.Solid ? Science(n[0]) + " mol·dm⁻³" : Science(Ratio) }; Readings.Add(ratio); Read("Equilibrium", () => !hot ? "Not started" : atRest ? "Yes" : open ? "No: open" : "Not yet");
            Fresh(); Ask();
        }

        V3 Log(double e) => new V3(-1.7 + (e + 5) / 16 * 3.4, 0.68, -0.1);

        void Fresh()
        {
            r = All[pick.Index]; bool back = from.Index == 1; hot = open = atRest = empty = false; changes = 0; clock = began = 0; temp = r.T; trace.Clear(); bar = "";
            n = r.Nu.Select(v => (v < 0) != back ? Start0 * Math.Abs(v) : 0).ToArray(); stone = lime = 0; if (r.Solid) { n[0] = back ? Rock : 0; stone = back ? 0 : Rock; lime = back ? Rock : 0; }
            gas.Fill(r.Gases, r.Nu, n.Select(v => v * Show).ToArray()); equation.Text = r.Equation; expression.Text = r.Expression; ratio.Name = r.Quotient;
            Message = r.Solid ? back ? "Only lime (CaO, white) and CO₂ are in the furnace. Heat it." : "Only limestone (CaCO₃, grey) is in the furnace. Heat it." : back ? "Only products are in the furnace. Heat it, and see whether they turn back into reactants." : "Only reactants are in the furnace. Heat it, and watch the bar on the screen.";
        }

        void Heat() { hot = true; Restart(); Message = "Green rings: forward reaction. Pink rings: reverse reaction. Wait for equilibrium."; }
        void Restart() { atRest = false; began = clock; firstGap = Math.Max(1e-9, Math.Abs(ToGo())); }
        double firstGap;

        void Change()
        {
            changes++; oldKc = Kc;
            if (change.Index == 1) { temp += 100; Message = $"The furnace is {Num(temp)} K now. Wait for the new equilibrium, and compare Kc."; }
            else if (r.Solid) { stone += Rock / 3; Message = "More limestone was added. Does the gas change?"; }
            else { n[0] += Start0 / 2; gas.Add(0, (int)(Start0 / 2 * Show)); Message = $"More {r.Gases[0]} was added. The forward reaction is faster now. Wait for the new equilibrium."; }
            Restart();
        }

        void Door()
        {
            open = !open; atRest = false;
            if (open) Message = r.Solid ? "The system is open now, and CO₂ escapes. Watch the pink rings and the limestone." : "The system is open now, and the gases escape."; else { Restart(); Message = "The system is closed again. Wait for equilibrium."; }
        }

        protected override void Tick(double dt)
        {
            if (hot && dt > 0 && !empty)
            {
                clock += dt; if (open) for (int i = 0; i < n.Length; i++) { double out_ = n[i] * (1 - Math.Exp(-Leak * dt)); n[i] -= out_; gas.Lose(i, out_ * Show); }
                double go = ToGo(), net = Forward - Reverse; if (Math.Abs(go) > 1e-15) Move(go * (1 - Math.Exp(-Math.Max(0, net / go) * dt)));
                if (!atRest && !open && clock - began > 1.5 && Math.Abs(ToGo()) <= firstGap * 0.006) { Move(ToGo()); atRest = true; Reached(); }
                if (open && stone < 1e-6 && n.Sum() < Start0 * 0.02) { empty = true; for (int i = 0; i < n.Length; i++) n[i] = 0; gas.Clear(); Message = r.Solid ? "All the CO₂ escaped, so all the limestone has turned into lime. There was no equilibrium: this is how lime is made in a kiln." : "All the gas has escaped. In an open system there was no equilibrium."; }
                if (trace.Count == 0 || clock - trace[trace.Count - 1].t > 0.25) trace.Add((clock, Forward * 1000, Reverse * 1000)); if (trace.Count > 400) trace.RemoveAt(0);
            }
            glow = Ease(glow, hot ? 1 : 0, 2, dt); furnace["Coils"].Glow = glow; furnace["Coils"].Colour = Mix("4A3B38", temp > 1500 ? "FFD27A" : "FF7A3C", glow); shown.Text = Num(hot ? temp : Cold) + " K";
            doorAt = Ease(doorAt, open ? 1 : 0, 5, dt); furnace["Door"].Turn = new V3(0, -105 * doorAt, 0); doorText.Text = open ? "open system" : "closed system"; doorText.At = new V3(open ? 2.3 : 1.35, -0.02, -1.25);
            slab.Visible = slabName.Visible = catalyst.Index == 1 && !r.Solid;
            lumps.Visible = r.Solid; if (r.Solid) { double share = lime / Math.Max(1e-9, lime + stone); for (int i = 0; i < 12; i++) { lumps["Lump" + (i + 1)].Colour = Mix("8E887C", "FFFFFF", Math.Max(0, Math.Min(1, share * 12 - (i * 5 % 12)))); lumps["Lump" + (i + 1)].Scale = V3.One * (1 + 0.25 * Math.Max(0, stone + lime - Rock) / Rock); } }
            Scene.Dots.Clear(); double turnover = !hot || empty || Forward < 1e-7 || Reverse < 1e-7 ? 0 : Math.Min(1.1, Math.Max(0.35, Math.Min(Forward, Reverse) * Show)); gas.Step(dt, n.Select(v => v * Show).ToArray(), hot && !empty, turnover, 0.7 + 0.6 * glow);

            double part = Share, cut = -1.75 + 3.5 * (1 - part); string now = Num(part * 100, 1); if (now == bar) return; bar = now;
            Panel(left, -1.75, cut); Panel(right, cut, 1.75);
            string few = part > 0 && part * 100 < 0.05 ? "less than 0,1" : part < 1 && part * 100 > 99.95 && Side(-1) > 0 ? "more than 99,9" : now, rest = part < 1 && part * 100 > 99.95 && Side(-1) > 0 && !r.Solid ? "less than 0,1" : Num(100 - part * 100, 1);
            leftText.Text = (r.Solid ? "CaCO₃: " : "Reactants: ") + rest + "%"; rightText.Text = (r.Solid ? "CaO: " : "Products: ") + few + "%"; double Wide(Sign t) => 0.23 * t.Text.Length * t.Size; leftText.At = new V3(-1.72 + Wide(leftText), 1.2, leftText.At.Z); rightText.At = new V3(1.72 - Wide(rightText), 1.2, rightText.At.Z);
        }

        static void Panel(Shape s, double from, double to) { s.Visible = to - from > 0.004; if (s.Visible) s.Panel(to - from, 0.24).At = new V3((from + to) / 2, 1.5, -0.1); }

        void Reached()
        {
            string value = "Kc = " + Science(Kc); if (marks.TryGetValue(r, out var m) && temp == r.T) m.Item1.Visible = m.Item2.Visible = true;
            Message = changes > 0 ? $"New equilibrium. Before the change, Kc was {Science(oldKc)}. Now {value}."
                : $"Dynamic equilibrium after {Num(clock - began, 0)} s: the rate of the forward reaction equals the rate of the reverse reaction. {value} at {Num(temp)} K.";
        }

        public override Graph Graph()
        {
            if (trace.Count < 2) return null;
            var g = new Graph { Title = "Rates of the two reactions against time", X = "Time in the scene (s)", Y = "Rate (10⁻³ mol·dm⁻³·s⁻¹)", MinX = Math.Max(0, trace[0].t - 0.3), MaxX = Math.Max(12, clock), MinY = 0 };
            var f = new Series { Name = "Forward reaction", Colour = "16A34A", Line = true }; var b = new Series { Name = "Reverse reaction", Colour = "DB2777", Line = true }; foreach (var p in trace) { f.Points.Add((p.t, p.f)); b.Points.Add((p.t, p.g)); }
            g.Series.Add(f); g.Series.Add(b); return g;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Write a Kc expression", Marks = 2, Ask = "Write down the K<sub>c</sub> expression for this reaction in a blast furnace: Fe₂O₃(s) + 3CO(g) ⇌ 2Fe(s) + 3CO₂(g).",
                Options = new[] { "K<sub>c</sub> = [CO₂]<sup>3</sup> ÷ [CO]<sup>3</sup>", "K<sub>c</sub> = [CO]<sup>3</sup> ÷ [CO₂]<sup>3</sup>", "K<sub>c</sub> = [Fe]<sup>2</sup>[CO₂]<sup>3</sup> ÷ ([Fe₂O₃][CO]<sup>3</sup>)", "K<sub>c</sub> = 3[CO₂] ÷ 3[CO]" },
                Why = "Products go above reactants. The coefficients become powers. Iron and iron(III) oxide are solids, so they are left out.",
                Slips = { new Slip { Option = 1, Code = "kc-upside-down", Help = "Which substances go at the top: products or reactants?" }, new Slip { Option = 2, Code = "solids-in-kc", Help = "Compare the limestone reaction: which substances were in its expression?" }, new Slip { Option = 3, Code = "coefficient-not-power", Help = "What do the coefficients become in the expression?" } }
            });
            Questions.Add(new Question
            {
                Concept = "A low Kc", Marks = 2, Ask = "At a certain temperature, a reaction has K<sub>c</sub> = 2 × 10<sup>−9</sup>. What does this say about its equilibrium mixture?",
                Options = new[] { "The concentration of the products is very low compared with that of the reactants", "The concentration of the products is very high compared with that of the reactants", "The reaction needs a very long time to reach equilibrium", "The forward reaction is much slower than the reverse reaction at equilibrium" },
                Why = "K<sub>c</sub> has the products at the top. A very small value means a small amount of product at equilibrium: the position of the equilibrium lies far to the left.",
                Slips = { new Slip { Option = 1, Code = "kc-size-swapped", Help = "Which substances are at the top of the expression? When is the fraction small?" }, new Slip { Option = 2, Code = "kc-is-rate", Help = "K<sub>c</sub> tells how far a reaction goes. Does it say anything about time?" }, new Slip { Option = 3, Code = "rates-differ-at-equilibrium", Help = "What is always true about the two rates at equilibrium?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Kc and rate", Marks = 2, Ask = "At 25 °C, reaction P has K<sub>c</sub> = 10<sup>12</sup> and reaction Q has K<sub>c</sub> = 50. Which statement is correct?",
                Options = new[] { "P forms a larger share of product, but we can't tell which reaction is faster", "P forms a larger share of product, and it is also faster", "P is faster, but we can't tell which one forms more product", "Q is faster, because its K<sub>c</sub> is smaller" },
                Why = "The size of K<sub>c</sub> shows the extent of a reaction, not its rate. A catalyst, for example, makes a reaction faster but leaves K<sub>c</sub> the same.",
                Slips = { new Slip { Option = 1, Code = "kc-is-rate", Help = "You are right about the product. For the rate, run one reaction with and without the catalyst, and compare K<sub>c</sub>." }, new Slip { Option = 2, Code = "kc-is-rate", Help = "It is the other way round. What does the bar on the screen show for a high K<sub>c</sub>?" }, new Slip { Option = 3, Code = "kc-is-rate", Help = "Does K<sub>c</sub> say anything about time?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Open and closed systems", Marks = 2, Ask = "Limestone is heated in a furnace with an open door. Why can't CaCO₃(s) ⇌ CaO(s) + CO₂(g) reach equilibrium?",
                Options = new[] { "CO₂ escapes, so the reverse reaction can never become as fast as the forward reaction", "Heat escapes, so the forward reaction stops at once", "The door lets oxygen in, and oxygen reacts with the CaO", "The K<sub>c</sub> becomes zero when the door is open" },
                Why = "At dynamic equilibrium the two rates are equal. In an open system the CO₂ leaves, so the reverse reaction stays slow and the limestone goes on breaking up until none is left.",
                Slips = { new Slip { Option = 1, Code = "closed-for-heat", Help = "The limestone went on reacting with the door open. What left the furnace?" }, new Slip { Option = 2, Code = "wrong-gas", Help = "Watch which molecules move through the door. In which direction?" }, new Slip { Option = 3, Code = "kc-changed-by-escape", Help = "Only one factor can change the value of K<sub>c</sub>." } }
            });
            Questions.Add(new Question
            {
                Concept = "What changes Kc", Marks = 3, Ask = "The reaction N₂(g) + O₂(g) ⇌ 2NO(g) is at equilibrium in a closed container. The forward reaction is endothermic. Choose EVERY change that gives a DIFFERENT value of K<sub>c</sub>.",
                Options = new[] { "The temperature is raised", "The temperature is lowered", "More O₂ is added", "Some NO is removed", "The pressure is raised by making the container smaller", "A catalyst is added" },
                Rights = new[] { 0, 1 },
                Why = "Only temperature changes the value of K<sub>c</sub>. Concentration, and pressure for gases, can move the position of an equilibrium, but afterwards the K<sub>c</sub> expression has the same value again. A catalyst changes neither.",
                Slips = { new Slip { Option = 2, Code = "kc-with-concentration", Help = "Add more of a reactant in the furnace, wait, and compare K<sub>c</sub> before and after." }, new Slip { Option = 3, Code = "kc-with-concentration", Help = "The system makes new NO. What is the value of the expression when it is at equilibrium again?" }, new Slip { Option = 4, Code = "kc-with-pressure", Help = "Pressure can move the position of some equilibria. Is that the same as changing K<sub>c</sub>?" }, new Slip { Option = 5, Code = "kc-with-catalyst", Help = "Run a reaction with and without the catalyst, and compare K<sub>c</sub>." } }
            });
        }
    }

    /// <summary>
    /// A few molecules that fly about in a box, meet and react. The amounts come from the experiment: this class lets just enough
    /// reactions happen to follow them, and some that go both ways. Molecules can also leave through a door.
    /// </summary>
    class AtpChangeGas
    {
        const string O = "E53935", C = "374151", H = "F8FAFC", N = "2F6FE4", Cl = "4FB04A"; const double Size = 0.08, Meet = 0.45;
        static readonly Dictionary<string, (string colour, double size, double x, double y)[]> Atoms = new Dictionary<string, (string, double, double, double)[]>
        {
            ["H₂"] = new[] { (H, 0.72, -0.45, 0.0), (H, 0.72, 0.45, 0) }, ["Cl₂"] = new[] { (Cl, 1.1, -0.65, 0.0), (Cl, 1.1, 0.65, 0) }, ["HCl"] = new[] { (Cl, 1.1, -0.3, 0.0), (H, 0.72, 0.75, 0) }, ["CO"] = new[] { (C, 1.0, -0.55, 0.0), (O, 1, 0.55, 0) },
            ["CO₂"] = new[] { (C, 1.0, 0.0, 0.0), (O, 1, -1.1, 0), (O, 1, 1.1, 0) }, ["H₂O"] = new[] { (O, 1.0, 0.0, 0.0), (H, 0.72, 0.75, 0.6), (H, 0.72, -0.75, 0.6) }, ["N₂"] = new[] { (N, 1.0, -0.55, 0.0), (N, 1, 0.55, 0) }, ["O₂"] = new[] { (O, 1.0, -0.55, 0.0), (O, 1, 0.55, 0) }, ["NO"] = new[] { (N, 1.0, -0.55, 0.0), (O, 1, 0.55, 0) }
        };
        class Molecule { public int Kind; public V3 At, V, Axis, From; public bool Busy, Leaving; }
        class Meeting { public List<Molecule> All = new List<Molecule>(); public V3 At; public double Age; public int Way; }

        readonly Scene scene; readonly Random chance; readonly Func<(V3 low, V3 high)> box; readonly Func<V3> door; string[] kinds = new string[0]; int[] nu = new int[0];
        readonly List<Molecule> all = new List<Molecule>(); readonly List<Meeting> jobs = new List<Meeting>(); readonly List<(V3 at, double age, bool forward)> rings = new List<(V3, double, bool)>(); double[] lost = new double[0]; double due, rest;
        /// <summary>A place on one of the pieces of solid.</summary>
        public Func<int, V3> Solid { get; set; }

        public AtpChangeGas(Scene scene, Random chance, Func<(V3, V3)> box, Func<V3> door) { this.scene = scene; this.chance = chance; this.box = box; this.door = door; }

        V3 Way() => new V3(chance.NextDouble() - 0.5, chance.NextDouble() - 0.5, chance.NextDouble() - 0.5).Unit;
        V3 Any() { var (l, h) = box(); return new V3(l.X + (h.X - l.X) * chance.NextDouble(), l.Y + (h.Y - l.Y) * chance.NextDouble(), l.Z + (h.Z - l.Z) * chance.NextDouble()); }
        public void Clear() { all.Clear(); jobs.Clear(); rings.Clear(); }
        public void Fill(string[] kinds, int[] nu, double[] want) { Clear(); this.kinds = kinds; this.nu = nu; lost = new double[kinds.Length]; due = 0; rest = 0.4; for (int k = 0; k < kinds.Length; k++) Add(k, (int)Math.Round(want[k])); }
        public void Add(int kind, int count) { for (int i = 0; i < count; i++) all.Add(new Molecule { Kind = kind, At = Any(), V = Way(), Axis = Way() }); }
        public void Lose(int kind, double amount) => lost[kind] += amount;
        int Count(int k) => all.Count(m => m.Kind == k && !m.Leaving) + jobs.Sum(j => j.Way * nu[k]);

        bool Begin(int way)
        {
            var job = new Meeting { Way = way }; V3? first = null;
            for (int k = 0; k < kinds.Length; k++)
                for (int i = 0; i < -nu[k] * way; i++)
                {
                    var free = all.Where(m => m.Kind == k && !m.Busy && !m.Leaving && !job.All.Contains(m)).ToList(); if (free.Count == 0) return false;
                    var m0 = first.HasValue ? free.OrderBy(m => (m.At - first.Value).Length).First() : free[chance.Next(free.Count)]; first = first ?? m0.At; job.All.Add(m0);
                }
            bool solid = kinds.Length == 1; job.At = solid ? Solid(chance.Next(12)) : V3.Zero; if (!solid) foreach (var m in job.All) job.At += m.At * (1.0 / job.All.Count);
            foreach (var m in job.All) { m.Busy = true; m.From = m.At; }
            jobs.Add(job); return true;
        }

        /// <summary>Moves everything. Want is how many of each kind there should be, and turnover is how many extra reactions take place each second.</summary>
        public void Step(double dt, double[] want, bool reacts, double turnover, double speed)
        {
            for (int k = 0; k < kinds.Length; k++) while (lost[k] >= 1) { lost[k]--; var m = all.Where(x => x.Kind == k && !x.Busy && !x.Leaving).OrderBy(x => (x.At - door()).Length).FirstOrDefault(); if (m == null) break; m.Leaving = true; }
            if (reacts && dt > 0)
            {
                double gap = 0; for (int k = 0; k < kinds.Length; k++) gap += (want[k] - Count(k)) / nu[k] / kinds.Length;
                if ((rest -= dt) <= 0 && Math.Abs(gap) > 0.6) { Begin(gap > 0 ? 1 : -1); rest = Math.Max(0.04, 0.3 / Math.Abs(gap)); }
                if ((due += dt * turnover) >= 1) { due -= 1; if (Math.Abs(gap) < 1 && Begin(chance.Next(2) == 0 ? 1 : -1)) rest = 1.1; }
            }
            var (l, h) = box(); var exit = door();
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var m = all[i]; m.Axis = (m.Axis + V3.Cross(m.V, m.Axis) * (dt * 2)).Unit; if (m.Busy) continue;
                if (m.Leaving) { bool outside = m.At.X > exit.X - 0.1; var to = outside ? new V3(1, 0.25, -0.1).Unit : (exit - m.At).Unit; m.At += to * (dt * speed * 2.2); if (m.At.X > exit.X + 1.5) all.RemoveAt(i); continue; }
                var p = m.At + m.V * (speed * dt); double x = p.X, y = p.Y, z = p.Z, a = m.V.X, b = m.V.Y, c = m.V.Z;
                if (x < l.X) { x = l.X; a = Math.Abs(a); } else if (x > h.X) { x = h.X; a = -Math.Abs(a); } if (y < l.Y) { y = Math.Min(l.Y, y + dt * 1.5); b = Math.Abs(b); } else if (y > h.Y) { y = h.Y; b = -Math.Abs(b); } if (z < l.Z) { z = l.Z; c = Math.Abs(c); } else if (z > h.Z) { z = h.Z; c = -Math.Abs(c); }
                m.At = new V3(x, y, z); m.V = new V3(a, b, c);
            }
            for (int i = jobs.Count - 1; i >= 0; i--)
            {
                var j = jobs[i]; j.Age += dt; foreach (var m in j.All) m.At = V3.Lerp(m.From, j.At, Smooth(j.Age / Meet) * 0.92); if (j.Age < Meet) continue;
                jobs.RemoveAt(i); foreach (var m in j.All) all.Remove(m);
                for (int k = 0; k < kinds.Length; k++) for (int c = 0; c < nu[k] * j.Way; c++) { var v = Way(); if (kinds.Length == 1) v = new V3(v.X, Math.Abs(v.Y) + 0.5, v.Z).Unit; all.Add(new Molecule { Kind = k, At = j.At + v * 0.1, V = v, Axis = Way() }); }
                if (rings.Count < 8) rings.Add((j.At, 0, j.Way > 0));
            }
            foreach (var m in all)
            {
                var side = V3.Cross(m.Axis, Math.Abs(m.Axis.Y) < 0.9 ? V3.Up : new V3(1, 0, 0)).Unit; double fade = m.Leaving ? Math.Max(0.1, Math.Min(1, exit.X + 1.6 - m.At.X)) : 1;
                foreach (var (colour, size, x, y) in Atoms[kinds[m.Kind]]) scene.Dots.Add(new Dot { At = m.At + (m.Axis * x + side * y) * Size, Size = Size * size, Alpha = fade, Colour = colour });
            }
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                var (at, age, forward) = rings[i]; age += dt; if (age > 0.6) { rings.RemoveAt(i); continue; }
                rings[i] = (at, age, forward); for (int k = 0; k < 8; k++) { double a = k * Math.PI / 4; scene.Dots.Add(new Dot { At = at + new V3(Math.Cos(a), Math.Sin(a), -0.4) * (0.15 + age * 0.4), Size = 0.05 * (1.2 - age), Alpha = 1 - age * 1.5, Colour = forward ? "16A34A" : "DB2777", Bright = true }); }
            }
        }
    }
}
