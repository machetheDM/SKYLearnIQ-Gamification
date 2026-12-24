using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// First two real reactions in cups: one warms its cup and one cools it. Then one oxygen atom that moves from NO₂ to CO, or
    /// back again, with the energy that goes in and comes out, on the potential energy graph.
    /// </summary>
    public class EnergyProfile : Experiment
    {
        // Published enthalpies of formation (CRC), in kJ·mol⁻¹: CO −110,5; CO₂ −393,5; NO +91,1; NO₂ +34,0; O atom +249,2.
        // So the N–O bond that breaks in NO₂ takes 306, and the C–O bond that forms in CO₂ gives 532.
        public const double OldBond = 306, NewBond = 532, Barrier = 134, Heat = OldBond - NewBond, Lowered = 60, Base = 60;
        // Cup A: Zn + Cu²⁺ → Zn²⁺ + Cu, −153,9 − 64,8 = −218,7. Cup B: NaHCO₃ + H⁺ → Na⁺ + H₂O + CO₂, about +32.
        const double Room = 22, WarmHeat = 0.01 * 218700, ColdHeat = -0.05 * 32000, WarmC = 51 * 4.18, ColdC = 54 * 4.18, ClockRate = 10, CupEnd = 300;

        LabChoice part, way, catalyst; LabButton go;
        readonly List<Prop> cupProps = new List<Prop>(), stageProps = new List<Prop>(); readonly List<Sign> cupSigns = new List<Sign>(), stageSigns = new List<Sign>(); readonly List<Shape> cupShapes = new List<Shape>(), stageShapes = new List<Shape>();
        Prop[] cups, probes, boats, heaps; Prop stage, inGauge, outGauge; Shape[] atoms, arrows; Shape bondOld, bondNew, bondC, bondN; Sign[] letters, temps; Sign inText, outText;
        RatesEquilibriumBoard board; Shape warmLine, coldLine, plain, quick, levels, eaArrow, eaQuick, dhArrow, spot; Sign title, across, eaText, eaQuickText, dhText, complex, left, right, rightName, key, warmName, coldName, zeroT, highT, lowT; Emitter fizz, inFlow, outFlow;
        double pour = -1, clock, warmDone, coldDone, warm = Room, cold = Room;     // the cups
        double path, target; string drawn = "";                      // the molecules: path runs from 0 to 1
        readonly List<(double t, double a, double b)> trace = new List<(double, double, double)>();

        public override string Id => "energy-profile";
        public override string Title => "Energy in, energy out: hot and cold reactions";
        public override string Topic => "Energy and chemical change";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Find out why some reactions warm their surroundings and others cool them. Then follow the energy on a potential energy graph.";
        public override string[] Method => new[]
        {
            "Start with the two cups. Add the solids and watch both thermometers.",
            "Go to “Bonds and graph”. Let the molecules collide, and stop at the top of the graph.",
            "Let the new bond form. Compare the energy that went in with the energy that came out.",
            "Do the reverse reaction, and compare the two graphs.",
            "Do both again with a catalyst. Look at what moves on the graph, and at what stays the same."
        };
        public override string[] Safety => new[] { "Copper(II) sulphate is poisonous and harms water life. Wear goggles, and don't pour it down the drain.", "Baking soda and citric acid foam up. Use a large cup.", "CO, NO and NO₂ are poisonous gases. You can't do that reaction at school." };
        public override string Model => "In the cups, bonds and forces in solids, ions and water change too, so we use a simple gas reaction to look at bonds: one O atom moves. Its bond energies, heat of reaction and activation energy without a catalyst are real values. The value with a catalyst is an example. The zero of potential energy is chosen freely. Cup time runs ten times too fast.";
        public override string[] DataSheet => new[] { "Cup A: Zn(s) + CuSO₄(aq) → ZnSO₄(aq) + Cu(s)", "Cup B: NaHCO₃(s) + H⁺(aq) → Na⁺(aq) + H₂O(ℓ) + CO₂(g)", "Gas reaction: CO(g) + NO₂(g) ⇌ CO₂(g) + NO(g)", "ΔH = E<sub>products</sub> − E<sub>reactants</sub>", "ΔH = energy absorbed to break bonds − energy released when bonds form", "At any place on the graph, the rise in potential energy = energy in so far − energy out so far" };

        bool Bonds => part.Index == 1; bool Back => way.Index == 1; bool Fast => catalyst.Index == 1;

        // ---- energy along the path, in kJ·mol⁻¹. s runs from CO + NO₂ (0) to CO₂ + NO (1).
        static double Potential(double s, bool fast) { double top = Barrier - (fast ? Lowered : 0); return s < 0.5 ? top * Smooth((s - 0.1) / 0.4) : Heat + (top - Heat) * Smooth((0.9 - s) / 0.4); }
        static double Broken(double s) => OldBond * Smooth((s - 0.1) / 0.5);
        static double Formed(double s, bool fast) => Broken(s) - Potential(s, fast);
        /// <summary>Energy absorbed and released up to a place on the path of the chosen reaction.</summary>
        public static (double absorbed, double released) Account(double progress, bool back, bool fast) =>
            back ? (NewBond - Formed(1 - progress, fast), OldBond - Broken(1 - progress)) : (Broken(progress), Formed(progress, fast));
        double S => Back ? 1 - path : path;
        /// <summary>Potential energy on the graph at a place on its course axis, from 0 to 1.</summary>
        double Level(double course, bool fast) => Base - Heat + Potential(Back ? 1 - course : course, fast);

        protected override void Build()
        {
            Scene.Look(0, 2.07, 0, 9.4, 0, 7);
            board = new RatesEquilibriumBoard(Scene, 0, 1.98, 1.15, 1.1, "", "", left: -1.62, bottom: 0.42, right: 1.8, top: 2.0); across = board.Across;
            foreach (int side in new[] { -1, 1 }) Scene.Shape("1E2630").Block(0.14, 2.1, 0.14).At = new V3(side * 1.95, 1.0, 1.3);
            title = board.Text("", -0.72, 2.24, 0.19);

            // ---- the cups
            cups = new[] { Scene.Add("AtpChangeCup", -1.15, 0, -0.1), Scene.Add("AtpChangeCup", 1.15, 0, -0.1) }; probes = new Prop[2]; boats = new Prop[2]; heaps = new Prop[2]; temps = new Sign[2];
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1; var c = cups[i]; c.Scale = 1.2; c.Tap = "go"; c.Liquid.Volume = 50; c.Liquid.Alpha = i == 0 ? 0.75 : 0.45;
                probes[i] = Scene.Add("AtpChangeProbe", c.At.X + 0.17 * side, 0.08, -0.1); probes[i].Turn = new V3(0, 0, 11 * side); temps[i] = Scene.Display(probes[i], "Display", 0.2);
                boats[i] = Scene.Add("PowderBoat", side * 2.25, 0, -0.75); boats[i].Tap = "go"; heaps[i] = Scene.Add("Powder"); heaps[i]["Heap"].Colour = i == 0 ? "8D949C" : "FAFAF5";
                cupProps.AddRange(new[] { c, probes[i], boats[i], heaps[i] }); cupSigns.Add(temps[i]);
            }
            foreach (var (text, x, y) in new[] { ("Cup A", -1.15, 0.12), ("zinc + copper(II) sulphate", -1.3, -0.12), ("Cup B", 1.15, 0.12), ("baking soda + citric acid", 1.3, -0.12) }) cupSigns.Add(Scene.Label(text, x, y, -1.3, y > 0 ? 0.19 : 0.165));
            arrows = Enumerable.Range(0, 4).Select(i => Scene.Shape(i < 2 ? "F97316" : "38BDF8", 1, true)).ToArray(); cupShapes.AddRange(arrows);
            fizz = Scene.Emit(new Emitter { Size = 0.022, Colour = "FFFFFF", Alpha = 0.9, Speed = new V3(0, 0.55, 0), Spread = 0.22, Wander = 0.1, Life = 1.2 });
            warmLine = board.Line("DC2626"); coldLine = board.Line("2563EB"); cupShapes.AddRange(new[] { warmLine, coldLine }); board.MaxX = CupEnd; board.MinY = 10; board.MaxY = 35;
            warmName = board.Text("Cup A", 1.35, 0, 0.19, "DC2626"); coldName = board.Text("Cup B", 1.35, 0, 0.19, "2563EB"); lowT = board.Beside("10", 10, 0.17); zeroT = board.Beside("22", 22, 0.17); highT = board.Beside("34", 34, 0.17); cupSigns.AddRange(new[] { warmName, coldName, lowT, zeroT, highT });

            // ---- the molecules
            stage = Scene.Add("AtpChangeStage", 0, 0, 0); inGauge = Scene.Add("AtpChangeGauge", -2.2, 0, 0); outGauge = Scene.Add("AtpChangeGauge", 2.2, 0, 0); inGauge.Scale = outGauge.Scale = 0.92; stage.Tap = "go"; outGauge["Fill"].Colour = "16A34A"; stageProps.AddRange(new[] { stage, inGauge, outGauge });
            string[] colours = { "374151", "E53935", "E53935", "2F6FE4", "E53935" }, names = { "C", "O", "O", "N", "O" };
            atoms = colours.Select((c, i) => { var a = Scene.Shape(c); a.Ball(i == 0 || i == 3 ? 0.235 : 0.225, 18); return a; }).ToArray(); letters = names.Select(n => { var l = Scene.Label(n, 0, 0, 0, 0.24, "FFFFFF"); l.Floats = false; return l; }).ToArray();
            bondC = Scene.Shape("CBD5E1"); bondN = Scene.Shape("CBD5E1"); bondOld = Scene.Shape("CBD5E1"); bondNew = Scene.Shape("CBD5E1"); stageShapes.AddRange(atoms); stageShapes.AddRange(new[] { bondC, bondN, bondOld, bondNew }); stageSigns.AddRange(letters);
            inText = Scene.Label("", -2.2, 1.78, -0.1, 0.2); outText = Scene.Label("", 2.2, 1.78, -0.1, 0.2); stageSigns.AddRange(new[] { inText, outText, Scene.Label("Energy in", -2.1, -0.02, -1.0, 0.2, "9A3412"), Scene.Label("Energy out", 2.1, -0.02, -1.0, 0.2, "166534") });
            inFlow = Scene.Emit(new Emitter { Size = 0.045, Colour = "FB923C", Bright = true, Life = 0.85, Spread = 0.1, Wander = 0.25, Alpha = 1 }); outFlow = Scene.Emit(new Emitter { Size = 0.045, Colour = "4ADE80", Bright = true, Life = 0.85, Spread = 0.1, Wander = 0.25, Alpha = 1 });
            levels = board.Line("94A3B8"); plain = board.Line("2563EB"); quick = board.Line("15803D"); eaArrow = board.Line("C2410C"); eaQuick = board.Line("15803D"); dhArrow = board.Line("7C3AED"); spot = board.Line("F97316"); spot.Ball(0.065); stageShapes.AddRange(new[] { levels, plain, quick, eaArrow, eaQuick, dhArrow, spot });
            Sign Word(string c, double size) { var s = board.Text("", 0, 0, size, c); stageSigns.Add(s); return s; }
            eaText = Word("C2410C", 0.17); eaQuickText = Word("15803D", 0.17); dhText = Word("6D28D9", 0.17); complex = Word("334155", 0.17); left = Word("0F172A", 0.16); right = Word("0F172A", 0.16); rightName = Word("0F172A", 0.16); key = Word("15803D", 0.16);

            // ---- controls
            part = Choice("part", "Look at", new[] { "Two cups", "Bonds and graph" }, () => { Fresh(); Tell(); });
            way = Choice("way", "Reaction", new[] { "CO + NO₂ → CO₂ + NO", "CO₂ + NO → CO + NO₂" }, () => { Fresh(); Tell(); }); way.Visible = () => Bonds;
            catalyst = Choice("catalyst", "Catalyst", new[] { "Without", "With" }, () => Message = Fast ? "Green is the path with the catalyst. Which arrows are shorter now, and which one is the same?" : "Only the path without a catalyst is left."); catalyst.Visible = () => Bonds;
            go = Button("go", "Start", Go, true); go.Text = () => !Bonds ? pour < 0 ? "Add the solids to both cups" : clock < CupEnd ? "The solids react…" : "Start again" : path < 0.01 ? "Let the molecules collide" : Moving ? "Watch…" : path < 0.6 ? "Let the new bond form" : "Start again";
            go.Enabled = () => Bonds ? !Moving : pour < 0 || clock >= CupEnd;
            Fresh(); Tell(); Ask();
        }

        bool Moving => Math.Abs(path - target) > 1e-6;
        void Tell() => Message = !Bonds ? "Both cups start at 22 °C. Which one will get warm, and which one cold?" : Back ? "The reverse reaction starts with CO₂ and NO. The O atom must go back to N." : "One O atom will move from NO₂ to CO. Its old bond must break first.";

        void Fresh()
        {
            path = target = 0; pour = -1; clock = warmDone = coldDone = 0; warm = cold = Room; trace.Clear(); trace.Add((0, Room, Room)); drawn = "";
        }

        void Go()
        {
            if (!Bonds) { if (pour < 0) { Fresh(); pour = 0; Message = "The solids go in. Watch the two thermometers."; } else { Fresh(); Tell(); } return; }
            if (path < 0.01) { target = 0.5; Message = "Energy goes in while the old bond breaks. The potential energy rises."; }
            else if (path < 0.6) { target = 1; Message = "Energy comes out while the new bond forms. The potential energy falls."; }
            else { Fresh(); Tell(); }
        }

        protected override void Tick(double dt)
        {
            bool b = Bonds; foreach (var p in cupProps) p.Visible = !b; foreach (var p in stageProps) p.Visible = b; foreach (var s in cupShapes) s.Visible = !b; foreach (var s in stageShapes) s.Visible = b; foreach (var s in cupSigns) s.Visible = !b; foreach (var s in stageSigns) s.Visible = b;
            title.Text = b ? "Potential energy (kJ·mol⁻¹)" : "Temperature (°C)"; title.At = new V3(b ? -0.85 : -1.25, 2.24, title.At.Z); across.Text = b ? "Course of reaction" : "Time (s)";
            inFlow.Rate = outFlow.Rate = fizz.Rate = 0;
            if (b) Molecules(dt); else Cups(dt);
        }

        // ---- the two cups
        void Cups(double dt)
        {
            if (pour >= 0)
            {
                pour += dt;
                if (pour > 1 && clock < CupEnd)
                {
                    double t = dt * ClockRate, a = (1 - warmDone) * (1 - Math.Exp(-t / 40)), c = (1 - coldDone) * (1 - Math.Exp(-t / 25)); clock += t; warmDone += a; coldDone += c;
                    warm += a * WarmHeat / WarmC - (warm - Room) * t / 2500; cold += c * ColdHeat / ColdC - (cold - Room) * t / 2500;
                    if (clock - trace[trace.Count - 1].t > 4) trace.Add((clock, warm, cold));
                    if (clock >= CupEnd) Message = "One reaction released energy to its cup, and the other absorbed energy from its cup. Go to “Bonds and graph” to find out why.";
                }
            }
            double[] now = { warm, cold };
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1; temps[i].Text = Fix(now[i], 1) + " °C"; double tip = pour < 0 ? 0 : Smooth(pour / 0.6) * (1 - Smooth((pour - 1.1) / 0.5)); var home = new V3(side * 2.25, 0, -0.75);
                boats[i].At = V3.Lerp(home, new V3(cups[i].At.X + side * 0.42, 1.38, -0.3), tip) + V3.Up * (Math.Sin(Math.PI * tip) * 0.3); boats[i].Turn = new V3(0, 0, 70 * side * tip);
                bool inside = pour > 0.8; heaps[i].At = inside ? cups[i].Place(new V3(0, 0.05, 0)) : boats[i].Place(new V3(0, 0.015, 0)); heaps[i].Turn = inside ? V3.Zero : boats[i].Turn;
                double size = i == 0 ? 0.95 : 1.2 * Math.Pow(1 - coldDone, 0.4); heaps[i].Scale = Math.Max(0.02, size); heaps[i].Visible = size > 0.1;
            }
            heaps[0]["Heap"].Colour = Mix("8D949C", "8A4A2B", warmDone * 1.3); cups[0].Liquid.Colour = Mix("2F7FD6", "D5E3EC", warmDone); cups[1].Liquid.Colour = "E4EDF2";
            fizz.At = cups[1].Place(new V3(0, 0.07, 0)); fizz.Ceiling = cups[1].Surface.Y + 0.02; fizz.Rate = pour > 1 ? 90 * Math.Min(1, (1 - coldDone) * 1.6) : 0; if (fizz.Rate < 1) fizz.Rate = 0;
            // Orange arrows: energy that leaves the reaction. Blue arrows: energy that it takes in.
            for (int i = 0; i < 4; i++)
            {
                double flow = pour > 1 ? i < 2 ? Math.Abs(warm - Room) / 10 : Math.Abs(cold - Room) / 7 : 0; var c = cups[i / 2].At + V3.Up * 0.42; var d = new V3(i % 2 == 0 ? -1 : 1, 0.1, -0.2).Unit;
                arrows[i].Visible = flow > 0.08; if (!arrows[i].Visible) continue;
                double length = 0.18 + 0.36 * Math.Min(1, flow); V3 near = c + d * 0.42, far = c + d * (0.42 + length); if (i < 2) arrows[i].Arrow(near, far, 0.045); else arrows[i].Arrow(far, near, 0.045);
            }
            string key = $"c{trace.Count}"; if (key == drawn) return; drawn = key;
            board.MinX = 0; board.MaxX = CupEnd; board.MinY = 10; board.MaxY = 36;
            board.Curve(warmLine, trace.Select(p => (p.t, p.a))); board.Curve(coldLine, trace.Select(p => (p.t, p.b)), 0, 0.035, 0.008); board.Guides((0, 22, CupEnd, 22));
            var tail = board.At(Math.Max(30, Math.Min(CupEnd - 30, clock)), 0).X; warmName.At = new V3(tail, board.At(0, warm).Y + 0.16, warmName.At.Z); coldName.At = new V3(tail, board.At(0, cold).Y - 0.16, coldName.At.Z); warmName.Text = clock > 0 ? "Cup A" : ""; coldName.Text = clock > 0 ? "Cup B" : "";
        }

        // ---- one oxygen atom that changes partners
        void Molecules(double dt)
        {
            var was = Account(path, Back, Fast);
            if (Moving && dt > 0)
            {
                path += Math.Sign(target - path) * Math.Min(Math.Abs(target - path), dt * 0.17);
                if (!Moving) Message = path < 0.6 ? "This is the activated complex: the unstable transition state from reactants to products. The minimum energy needed to get here is the activation energy, Ea."
                    : "The reaction is over. Compare the two gauges. The difference is the heat of reaction, ΔH: the energy absorbed or released in a chemical reaction.";
            }
            var now = Account(path, Back, Fast); double s = S;
            // Places of C, O of CO, the O that moves, N, and the O that stays with N.
            double near = Smooth(s / 0.42), apart = Smooth((s - 0.58) / 0.42), cx = -0.4 - 0.55 * (1 - near) - 0.4 * apart, nx = 0.46 + 0.6 * (1 - near) + 0.45 * apart, y = 0.92 + (Fast ? -0.18 : 0); const double L = 0.42, z = -0.15;
            var c = new V3(cx, y, z); var n = new V3(nx, y, z); var o = V3.Lerp(n - new V3(L, 0, 0), c + new V3(L, 0, 0), Smooth((s - 0.35) / 0.3)); var oc = c - new V3(L, 0, 0); var on = n + new V3(0.69, 0.72, 0) * L; var at = new[] { c, oc, o, n, on };
            for (int i = 0; i < 5; i++) { atoms[i].At = at[i]; letters[i].At = at[i] + new V3(0, 0, -0.27); }
            void Bond(Shape shape, V3 a, V3 e, double strength) { shape.Visible = strength > 0.06; if (shape.Visible) shape.Tube(new[] { a, e }, 0.03 + 0.055 * strength); }
            double old = 1 - Broken(s) / OldBond, fresh = Formed(s, Fast) / NewBond; Bond(bondC, c, oc, 1); Bond(bondN, n, on, 1); Bond(bondOld, n, o, old); Bond(bondNew, c, o, fresh); bondOld.Colour = Mix("F97316", "CBD5E1", old); bondNew.Colour = Mix("22C55E", "CBD5E1", fresh);
            stage["Catalyst"].Visible = Fast;

            double inside = now.absorbed, outside = now.released; inGauge["Fill"].Scale = new V3(1, Math.Max(0.004, inside / NewBond * 1.55), 1); outGauge["Fill"].Scale = new V3(1, Math.Max(0.004, outside / NewBond * 1.55), 1); inText.Text = Num(inside, 0) + " kJ"; outText.Text = Num(outside, 0) + " kJ";
            if (dt > 0 && Moving)
            {
                double y0 = 1.0; inFlow.At = new V3(-1.95, y0, -0.2); inFlow.Speed = new V3(2.1, 0, 0); inFlow.Rate = Math.Max(0, now.absorbed - was.absorbed) / dt / 3; outFlow.At = new V3(0.2, y0, -0.3); outFlow.Speed = new V3(2.2, 0, 0); outFlow.Rate = Math.Max(0, now.released - was.released) / dt / 3;
            }
            string state = $"{way.Index}{catalyst.Index}"; if (drawn != state) { drawn = state; Profile(); }
            var p = board.At(path, Level(path, Fast), 0.01); spot.At = new V3(p.X, p.Y, p.Z);
        }

        IEnumerable<(double, double)> Course(bool fast) => Enumerable.Range(0, 81).Select(i => i / 80.0).Select(x => (x, Level(x, fast)));

        /// <summary>The potential energy graph with all its labels.</summary>
        void Profile()
        {
            board.MinX = 0; board.MaxX = 1; board.MinY = 0; board.MaxY = 450; double start = Level(0, false), end = Level(1, false), top = Level(0.5, false), low = Level(0.5, true);
            board.Curve(plain, Course(false)); quick.Visible = Fast; if (Fast) board.Curve(quick, Course(true), 1, 0.035, 0.008); else board.Clear(quick);
            double from = Back ? 0 : 0.5, to = Back ? 0.5 : 1; if (Fast) board.Guides((from, top, to, top), (from, low, to, low), (0.1, start, 1, start)); else board.Guides((from, top, to, top), (0.1, start, 1, start));
            void Rise(Shape a, double x, double y0, double y1) => a.Arrow(board.At(x, y0, 0.012), board.At(x, y1, 0.012), 0.016);
            void Put(Sign t, string text, double x, double energy, double up = 0) { t.Text = text; t.At = new V3(board.At(x, 0).X, board.At(0, energy).Y + up, -0.12); }
            // The arrows stand where the curve leaves room: to the right of the top for an exothermic reaction, and to the left for an endothermic one.
            string ea = $"Ea = {Num(top - start)}", eaLow = $"Ea = {Num(low - start)}";
            Rise(eaArrow, Back ? 0.27 : 0.7, start, top); Rise(dhArrow, 0.97, start, end); if (Fast) Rise(eaQuick, Back ? 0.035 : 0.97, start, low); else board.Clear(eaQuick);
            Put(eaText, ea, Back ? 0.15 : 0.82, Back ? start + (top - start) * 0.75 : top - 26); Put(eaQuickText, Fast ? eaLow : "", Back ? 0.15 : 0.85, Back ? start + (low - start) * 0.5 : start + 30);
            Put(dhText, $"ΔH = {(Back ? "+" : "")}{Num(end - start)}", 0.84, start + (end - start) * (Back ? 0.5 : 0.24));
            Put(complex, "Activated complex", 0.5, top, 0.13); Put(left, $"Reactants: {(Back ? "CO₂ + NO" : "CO + NO₂")}", 0.23, start, -0.12);
            Put(right, Back ? "Products:" : "Products: CO₂ + NO", Back ? 0.92 : 0.81, end, Back ? 0.36 : -0.12); Put(rightName, Back ? "CO + NO₂" : "", 0.92, end, 0.17);
            key.Text = Fast ? "- - with catalyst" : ""; key.At = new V3(1.2, 2.24, -0.11);
        }

        public override Graph Graph()
        {
            if (!Bonds)
            {
                var g = new Graph { Title = "Temperature in the two cups", X = "Time (s)", Y = "Temperature (°C)", FromZero = false, MinX = 0, MaxX = CupEnd, MinY = 10, MaxY = 35 };
                var a = new Series { Name = "Cup A", Colour = "DC2626", Line = true }; var b = new Series { Name = "Cup B", Colour = "2563EB", Line = true }; foreach (var p in trace) { a.Points.Add((p.t, p.a)); b.Points.Add((p.t, p.b)); }
                g.Series.Add(a); g.Series.Add(b); return g;
            }
            var e = new Graph { Title = Back ? "CO₂ + NO → CO + NO₂" : "CO + NO₂ → CO₂ + NO", X = "Course of reaction", Y = "Potential energy (kJ·mol⁻¹)", MinY = 0, MaxY = 450, MinX = 0 };
            Series Of(string name, string colour, bool fast) { var s = new Series { Name = name, Colour = colour, Line = true }; s.Points.AddRange(Course(fast).Select(p => (p.Item1 * 10, p.Item2))); return s; }
            e.Series.Add(Of("Without a catalyst", "2563EB", false)); if (Fast) e.Series.Add(Of("With a catalyst", "15803D", true)); return e;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Endothermic or exothermic", Marks = 2, Ask = "The temperature in cup B fell. Which statement about the reaction in cup B is correct?",
                Options = new[] { "It is endothermic, because it absorbed energy from the solution and the cup, so ΔH > 0", "It is endothermic, because the temperature fell, so ΔH < 0", "It is exothermic, because the cup lost energy, so ΔH < 0", "It is exothermic, because the cup became cold, so ΔH > 0" },
                Why = "The reaction took energy in from its surroundings, so they became colder. A reaction that absorbs energy is endothermic, and its heat of reaction is positive.",
                Slips = { new Slip { Option = 1, Code = "dh-follows-temperature", Help = "ΔH is about the reaction, not about the thermometer. Did the reaction gain energy or lose it?" }, new Slip { Option = 2, Code = "exo-endo-swapped", Help = "You are right that the cup lost energy. Where did that energy go?" }, new Slip { Option = 3, Code = "exo-endo-swapped", Help = "Would a reaction that releases energy make its cup cold?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Energy and bonds", Marks = 2, Ask = "Why does the reaction CO + NO₂ → CO₂ + NO release energy?",
                Options = new[] { "More energy is released when the new bond forms than is absorbed to break the old bond", "Energy is released when the old bond breaks, and none is absorbed", "Energy is released when the old bond breaks and also when the new bond forms", "More energy is absorbed to break the old bond than is released when the new bond forms" },
                Why = "Breaking bonds always absorbs energy, and forming bonds always releases energy. Here the new bond is stronger than the old one, so the net effect is that energy is released.",
                Slips = { new Slip { Option = 1, Code = "breaking-releases", Help = "Look at the “Energy in” gauge again. What happens to the bond while it fills?" }, new Slip { Option = 2, Code = "breaking-releases", Help = "To pull two atoms apart, must you put energy in, or does it come out?" }, new Slip { Option = 3, Code = "net-energy-swapped", Help = "Then energy would be absorbed in the end. Compare the two gauges after the reaction." } }
            });
            bool hot = Random.Next(2) == 0; double into = hot ? 679 : 1444, outOf = hot ? 863 : 1262; string equation = hot ? "H₂(g) + Cl₂(g) → 2HCl(g)" : "N₂(g) + O₂(g) → 2NO(g)";
            Questions.Add(new Question
            {
                Concept = "Calculate ΔH", Marks = 3, Unit = "kJ", WithinAmount = 0.6, Within = 0, Ask = $"For the reaction {equation}, {Num(into)} kJ is absorbed to break the bonds, and {Num(outOf)} kJ is released when the new bonds form. Calculate the heat of reaction, ΔH. Give the sign as well.",
                Answer = () => into - outOf,
                Slips = { new Slip { Code = "dh-sign", Value = () => outOf - into, Help = "The size is right. Does this reaction absorb energy or release it in the end? Then choose the sign." }, new Slip { Code = "energies-added", Value = () => into + outOf, Help = "One amount goes in and the other comes out. Find the difference." } },
                Working = () => new[] { "ΔH = energy absorbed − energy released", $"= {Num(into)} − {Num(outOf)}", $"= {Signed(into - outOf)} kJ, so the reaction is {(hot ? "exothermic" : "endothermic")}" }
            });
            Questions.Add(new Question
            {
                Concept = "What a catalyst changes", Marks = 3, Ask = "A catalyst is added to a reversible reaction. Choose EVERY quantity that becomes smaller.",
                Options = new[] { "The activation energy of the forward reaction", "The activation energy of the reverse reaction", "The potential energy of the activated complex", "The heat of reaction (ΔH)", "The potential energy of the products" },
                Rights = new[] { 0, 1, 2 },
                Why = "The catalyst gives another path with a lower top. The start and the end of the graph stay where they are, so ΔH does not change. Both activation energies become smaller by the same amount.",
                Slips = { new Slip { Option = 3, Code = "catalyst-changes-dh", Help = "Switch the catalyst on and off, and watch the purple arrow." }, new Slip { Option = 4, Code = "catalyst-moves-products", Help = "Switch the catalyst on and off, and watch the two flat ends of the graph." } }
            });
            double ea = 180 + 10 * Random.Next(0, 5), dh = 40 + 5 * Random.Next(0, 6), drop = 35 + 5 * Random.Next(0, 4);
            Questions.Add(new Question
            {
                Concept = "Activation energy of the reverse reaction", Marks = 3, Unit = "kJ", WithinAmount = 0.5, Ask = $"The forward reaction of another reversible reaction has ΔH = +{Num(dh)} kJ and an activation energy of {Num(ea)} kJ. A catalyst lowers this activation energy by {Num(drop)} kJ. Sketch the graph on paper. Then calculate the activation energy of the REVERSE reaction WITH the catalyst.",
                Answer = () => ea - dh - drop,
                Slips = { new Slip { Code = "no-catalyst", Value = () => ea - dh, Help = "That is the value without the catalyst. The reverse reaction uses the lower path too." }, new Slip { Code = "forward-not-reverse", Value = () => ea - drop, Help = "That is for the forward reaction. The reverse reaction starts at the products." }, new Slip { Code = "dh-wrong-way", Value = () => ea + dh - drop, Help = "ΔH is positive, so the products lie higher than the reactants. Is the climb from the products longer or shorter?" } },
                Working = () => new[] { $"Forward, with the catalyst: {Num(ea)} − {Num(drop)} = {Num(ea - drop)} kJ", $"The products lie {Num(dh)} kJ higher than the reactants", $"Reverse, with the catalyst: {Num(ea - drop)} − {Num(dh)} = {Num(ea - drop - dh)} kJ" }
            });
        }
    }
}
