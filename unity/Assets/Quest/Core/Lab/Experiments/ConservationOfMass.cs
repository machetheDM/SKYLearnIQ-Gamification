using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.AtpMatterAtoms;

namespace Quest.Lab
{
    /// <summary>
    /// The learner balances an equation by counting atoms, and then does the reaction on a balance, in an open and in a closed bottle.
    /// CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂ and CuSO₄ + 2NaOH → Cu(OH)₂ + Na₂SO₄. The limiting reagent decides how much gas forms.
    /// </summary>
    public class ConservationOfMass : AtpMatterExperiment
    {
        class Change { public AtpMatterFormula[] F; public string[] Elements; public bool Balanced; }
        static AtpMatterFormula Make(string text, bool left, params (string, double, double)[] atoms) => new AtpMatterFormula(text, left, atoms);
        readonly Change[] changes =
        {
            new Change
            {
                Elements = new[] { "Ca", "C", "O", "H", "Cl" },
                F = new[]
                {
                    Make("CaCO₃", true, ("Ca", -2.2, -0.1), ("C", 0.9, 0), ("O", 0.9, 1.35), ("O", 2.1, -0.7), ("O", -0.3, -0.7)), Make("HCl", true, ("H", -0.8, 0), ("Cl", 0.5, 0)),
                    Make("CaCl₂", false, ("Cl", -1.8, 0), ("Ca", 0, 0), ("Cl", 1.8, 0)), Make("H₂O", false, ("H", -0.95, -0.55), ("O", 0, 0.1), ("H", 0.95, -0.55)), Make("CO₂", false, ("O", -1.25, 0), ("C", 0, 0), ("O", 1.25, 0))
                }
            },
            new Change
            {
                Elements = new[] { "Cu", "S", "O", "Na", "H" },
                F = new[]
                {
                    Make("CuSO₄", true, ("Cu", -2.4, 0), ("S", 0.6, 0), ("O", -0.4, 1), ("O", 1.6, 1), ("O", -0.4, -1), ("O", 1.6, -1)), Make("NaOH", true, ("Na", -1.5, 0), ("O", 0.1, 0), ("H", 1.2, 0)),
                    Make("Cu(OH)₂", false, ("H", -2.7, 0), ("O", -1.6, 0), ("Cu", 0, 0), ("O", 1.6, 0), ("H", 2.7, 0)), Make("Na₂SO₄", false, ("Na", -2.5, 0), ("S", 0, 0), ("O", -1, 1), ("O", 1, 1), ("O", -1, -1), ("O", 1, -1), ("Na", 2.5, 0))
                }
            }
        };
        static readonly string[] runs = { "CaCO₃ and acid", "Eggshell and acid", "CuSO₄ and NaOH" };
        const double AcidMoles = 0.05, Carbonate = 100, Dioxide = 44;   // mol of HCl in the tube, and g·mol⁻¹

        /// <summary>One atom of the picture of the bottle: where it is before and after the reaction, and which change it takes part in.</summary>
        class Atom { public string El; public V3 From, To; public int Turn; public bool Gas; }
        class Run { public int Kind; public bool Closed; public double Solid, Loss; public Cell[] Row; }

        Prop board, balance, bottle, cap, vial, heap; Sign display, title, arrow; Emitter fizz;
        readonly List<Sign> formulas = new List<Sign>(), counts = new List<Sign>(), parts = new List<Sign>(), plus = new List<Sign>(); readonly List<Shape> bar = new List<Shape>(); Shape line;
        readonly List<Atom> atoms = new List<Atom>(); readonly List<Run> done = new List<Run>();
        LabChoice what, bottled; readonly LabChoice[] which = new LabChoice[2]; LabSlider number, solid;
        readonly int[][] front = { new[] { 1, 1, 1, 1, 1 }, new[] { 1, 1, 1, 1 } };
        Run run; double time, glass, purity, before, after, made; int turns; bool recorded, bench;
        double salt;                            // mol of CuSO₄ in the question about conservation of mass

        public override string Id => "conservation-of-mass";
        public override string Title => "Where does the mass go? Atoms, balance and bottle";
        public override string Topic => "Quantitative chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Balance equations by counting atoms, and use a balance to find out when the mass of a bottle changes during a reaction.";
        public override string[] Method => new[]
        {
            "Balance the equation. Choose a formula and change the number in front of it, until each kind of atom has the same number on both sides.",
            "Choose the substances, the mass of the solid, and an open or a closed bottle.",
            "Mix the substances. Watch the balance, the bottle and the atoms.",
            "Record the masses. Compare the open bottle with the closed bottle.",
            "In the open bottle, use 1 g to 5 g of CaCO₃ with the same acid. Look at the graph.",
            "Do 2 g of crushed eggshell in the open bottle, to find out how pure it is."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Open or closed bottle, then the mass of CaCO₃"), ("Dependent", "Change in the mass of the bottle and its contents"),
            ("Controlled", "Volume and concentration of the acid (50 cm³ of 1,0 mol·dm⁻³), the bottle and the balance")
        };
        public override string[] Safety => new[]
        {
            "The gas raises the pressure in a closed bottle. Use only a strong plastic cooldrink bottle and small amounts. Never use glass.",
            "Hydrochloric acid and sodium hydroxide harm skin and eyes. Wear goggles.", "Copper(II) sulphate is harmful if swallowed, and it harms life in water. Don't pour it down the drain."
        };
        public override string Model => "In the open bottle all the CO₂ escapes. In reality some of it stays in the bottle for a while, and a little stays dissolved in the water, so learners swirl the bottle and wait. The picture shows only a few of the atoms, and it draws no charges on the ions. The reactions are faster than real ones.";
        public override string[] DataSheet => new[]
        {
            "Relative atomic masses: H 1, C 12, O 16, Na 23, S 32, Cl 35,5, Ca 40, Cu 63,5", "n = m / M, and n = cV",
            "Limiting reagent: the reactant that is used up first", "Percentage of an element = mass of the element in 1 mol ÷ molar mass × 100",
            "Percentage purity = mass of the pure substance ÷ mass of the sample × 100"
        };

        int Kind_ => what.Index == 2 ? 1 : 0;
        Change Now => changes[Kind_];
        AtpMatterFormula Chosen => Now.F[which[Kind_].Index];
        /// <summary>mol of CaCO₃ in this mass of the chosen solid.</summary>
        double Pure(int kind, double grams) => grams * (kind == 1 ? purity : 1) / Carbonate;
        double Loss(int kind, double grams) => Math.Min(Pure(kind, grams), AcidMoles / 2) * Dioxide;

        protected override void Build()
        {
            purity = 0.86 + 0.01 * Random.Next(11); glass = 58 + Random.NextDouble() * 6; salt = new[] { 0.05, 0.1, 0.2 }[Random.Next(3)];
            board = Scene.Add("AtpMatterBoard", 0.95, 0, 1.6);
            balance = Scene.Add("Balance", -2.75, 0, -0.1); display = Scene.Display(balance, "Display", 0.17, "A7F3D0");
            bottle = Scene.Add("AtpMatterBottle"); vial = Scene.Add("AtpMatterVial"); heap = Scene.Add("Powder"); cap = Scene.Add("AtpMatterCap");
            foreach (var p in new[] { bottle, vial, heap }) p.Tap = "mix"; cap.Tap = "bottle"; balance.Tap = "mix";
            fizz = Scene.Emit(new Emitter { Size = 0.02, Colour = "FFFFFF", Speed = new V3(0, 0.45, 0), Spread = 0.2, Life = 1.2, Alpha = 0.9 });

            title = On("", 0, 3.2, 0.21); arrow = On("→", 0, 0.88, 0.42, "475569"); for (int i = 0; i < 3; i++) plus.Add(On("", 0, 0.86, 0.28, "475569"));
            for (int i = 0; i < 5; i++) { formulas.Add(On("", 0, 0.8, 0.25)); counts.Add(On("", 0, 0.42, 0.19)); }
            for (int i = 0; i < 3; i++) { parts.Add(On("", 0, 2.62, 0.16)); var s = Scene.Shape("FFFFFF", 1, true); s.Parent = board; s.Panel(1, 0.2); bar.Add(s); }
            line = Scene.Shape("1D4ED8", 1, true); line.Parent = board; line.Panel(1, 0.035);

            what = Choice("what", "Substances", runs, () => { number.Value = front[Kind_][which[Kind_].Index]; if (!Now.Balanced) { bench = false; Message = "First balance the equation for these substances."; } else { bench = true; Fresh(); } });
            what.Visible = () => run == null;
            for (int k = 0; k < 2; k++)
            {
                int kind = k; which[k] = Choice("formula" + (k + 1), "Change the number in front of", changes[k].F.Select(f => f.Text).ToArray(), () => number.Value = front[Kind_][which[Kind_].Index]);
                which[k].Visible = () => !bench && Kind_ == kind;
            }
            number = Slider("number", "Number in front", 1, 4, 1, 1, "", () => { front[Kind_][which[Kind_].Index] = (int)number.Value; Message = "Compare the atoms on the left with the atoms on the right."; }); number.Visible = () => !bench;
            Button("check", "Check the equation", Check, true).Visible = () => !bench;
            solid = Slider("solid", "Mass of the solid", 1, 5, 1, 2, "g", Fresh); solid.Visible = () => bench && run == null && Kind_ == 0;
            bottled = Choice("bottle", "Bottle", new[] { "Open", "Closed with a cap" }, Fresh); bottled.Visible = () => bench && run == null;
            var mix = Button("mix", "", Mix, true); mix.Visible = () => bench; mix.Enabled = () => run == null || time > 8;
            mix.Text = () => run == null ? "Tip the bottle to mix" : time > 8 ? "Clean the bottle for the next run" : "It is reacting…";

            Read("Mass", () => bench ? Shown() : $"left {Side(true)}, right {Side(false)}");
            Table.Columns = new[] { new Column("Substances"), new Column("Bottle"), new Column("Solid", "g", 0), new Column("Before", "g"), new Column("After", "g"), new Column("Change", "g") };
            Table.Needed = 4; Table.MaxRows = 12;
            Message = "Count the atoms on the board. They are not the same on both sides yet. Change the numbers in front.";
            Questions_();
        }

        Sign On(string text, double x, double y, double size, string colour = "0F172A") => Write(board, text, x, y, -0.05, size, colour);
        string Side(bool left) => Num(Now.F.Select((f, i) => f.Left == left ? f.Mass * front[Kind_][i] : 0).Sum(), 1) + " g";

        // ---- balancing
        int Tally(string el, bool left) => Now.F.Select((f, i) => f.Left == left ? f.Count(el) * front[Kind_][i] : 0).Sum();
        void Check()
        {
            foreach (var el in Now.Elements)
            {
                int l = Tally(el, true), r = Tally(el, false); if (l == r) continue;
                Message = $"Not balanced yet: there {(l == 1 ? "is 1 atom" : $"are {l} atoms")} of {el} on the left and {r} on the right. Atoms can't appear or disappear."; return;
            }
            if (front[Kind_].All(n => n % 2 == 0)) { Message = "The atoms are equal, but all the numbers can be divided by 2. Write the smallest whole numbers."; return; }
            Now.Balanced = bench = true; Fresh();
            Message = "The equation is balanced, and the masses of the two sides are equal too. Now test it with a real bottle on the balance.";
        }

        // ---- the bottle
        void Fresh()
        {
            if (!bench) return;
            recorded = false; time = 0; made = 0; run = null;
            // Bottle, tube, solid and two liquids of about 50 cm³ each, or one.
            before = Math.Round(glass + (Kind_ == 0 ? solid.Value + 50.6 : 101.7) + Wobble(0.004), 2); after = before; Place();
            Message = Kind_ == 1 ? "Blue CuSO₄ solution is in the bottle, and NaOH solution is in the small tube. Choose open or closed, and mix." : $"{Num(solid.Value)} g of {(what.Index == 1 ? "crushed eggshell" : "CaCO₃ powder")} is in the bottle, and 50 cm³ of HCl is in the small tube. Choose open or closed, and mix.";
        }
        void Mix()
        {
            if (run != null) { Fresh(); return; }
            run = new Run { Kind = what.Index, Closed = bottled.Index == 1, Solid = solid.Value, Loss = Kind_ == 0 ? Loss(what.Index, solid.Value) : 0 }; time = 0;
            after = Math.Round(before - (run.Closed ? 0 : run.Loss) + Wobble(0.012), 2);
            Message = "The liquid from the small tube runs into the bottle.";
        }

        /// <summary>The atoms before and after: each picture stands for the same small part of a mole.</summary>
        void Place()
        {
            atoms.Clear(); var c = Now; int first, second;
            // 0,005 mol for each picture. For the salts there are always 4 and 8.
            if (Kind_ == 0) { first = Math.Max(1, (int)Math.Round(Pure(what.Index, solid.Value) / 0.005)); second = 10; } else { first = 4; second = 8; }
            turns = Math.Min(first, second / 2); var places = new List<V3>();
            double Row(int r) => 0.98 + 0.43 * r;
            V3 Low(int i) => new V3(-2.0 + 1.0 * (i % 5), Row(i / 5), 0); V3 High(int i) => new V3(-2.0 + 1.0 * (i % 5), Row(2 + i / 5) + 0.05, 0);
            for (int i = 0; i < first; i++) Add(c.F[0], Low(i), i < turns ? i : -1);
            for (int i = 0; i < second; i++) Add(c.F[1], High(i), i / 2 < turns ? i / 2 : -1);
            // Send each atom of a group to a free place for the same element in the products.
            for (int t = 0; t < turns; t++)
            {
                var mine = atoms.Where(a => a.Turn == t).ToList(); var free = new List<(string el, V3 at, bool gas)>();
                void Product(int f, V3 at, bool gas) { foreach (var (el, x, y) in c.F[f].Atoms) free.Add((el, at + new V3(x, y, 0) * Unit, gas)); }
                if (Kind_ == 0) { Product(2, Low(t), false); Product(3, High(2 * t), false); Product(4, new V3(-1.9 + 0.95 * (t % 5), 2.93, 0), true); }
                else { Product(2, new V3(-1.8 + 1.2 * t, Row(0), 0), false); Product(3, new V3(-1.8 + 1.2 * t, Row(2) + 0.3, 0), false); }
                foreach (var a in mine) { int k = Enumerable.Range(0, free.Count).Where(i => free[i].el == a.El).OrderBy(i => (free[i].at - a.From).Length).First(); a.To = free[k].at; a.Gas = free[k].gas; free.RemoveAt(k); }
            }
        }
        const double Unit = 0.118;
        void Add(AtpMatterFormula f, V3 at, int turn) { foreach (var (el, x, y) in f.Atoms) { var p = at + new V3(x, y, 0) * Unit; atoms.Add(new Atom { El = el, From = p, To = p, Turn = turn }); } }

        string Shown() => time > 0.05 && time < 2.1 && run != null ? "0,00 g" : RatesTools.Fix(run == null ? before : time >= 8 ? after : before - (run.Closed ? 0 : run.Loss) * made, 2) + " g";

        protected override void Tick(double dt)
        {
            if (run != null) time += dt;
            made = run == null ? 0 : time >= 8 ? 1 : Clamp((1 - Math.Exp(-Math.Max(0, time - 1.1) / 1.7)) * 1.015);
            if (run != null && time >= 8 && time - dt < 8) Message = Kind_ == 1 ? "A light blue solid has formed: Cu(OH)₂. Record the masses." : "The bubbles have stopped" + (Loss(run.Kind, run.Solid) / Dioxide * Carbonate < run.Solid * 0.8 ? ", but some white solid is left" : "") + (run.Closed ? ". The gas is still in the bottle. Record the masses." : ". Record the masses.");
            else if (run != null && time > 1.6 && time < 8 && time - dt <= 1.6) Message = Kind_ == 1 ? "A blue solid forms at once. Follow the atoms on the board." : run.Closed ? "It bubbles, and the bottle gets hard. Follow the CO₂ on the board." : "It bubbles. Follow the CO₂ on the board.";
            if (bench) Scene.Look(-0.32, 1.75, 0.4, 10.9, 0, 6); else Scene.Look(0.95, 1.83, 1.6, 9.0, 0, 2);
            Bottle(); Board();
        }

        void Bottle()
        {
            // Lift the bottle, tip it twice, and put it back.
            double lift = run == null ? 0 : Smooth(time / 0.4) * (1 - Smooth((time - 1.6) / 0.45)), tip = run == null ? 0 : Math.Sin(Clamp((time - 0.35) / 1.3) * Math.PI * 2);
            var pan = balance.Anchor("Pan"); bottle.At = pan + new V3(0, 0.55 * lift, 0); bottle.Turn = new V3(0, 0, -38 * tip * lift);
            foreach (var p in new[] { bottle, vial, cap }) p.Visible = true;
            vial.At = bottle.Place(new V3(-0.1, 0.055, 0)); vial.Turn = bottle.Turn + new V3(0, 0, -11);
            cap.At = bottled.Index == 1 ? bottle.Place(new V3(0, 1.43, 0)) : new V3(-1.62, 0, -1.2); cap.Turn = bottled.Index == 1 ? bottle.Turn : V3.Zero;
            double poured = run == null ? 0 : Smooth((time - 0.4) / 0.9); bool acid = Kind_ == 0;
            vial.Liquid.Volume = 50 * (1 - poured); vial.Liquid.Colour = "D6E9F2"; vial.Liquid.Alpha = 0.6;
            bottle.Liquid.Volume = (acid ? 0 : 50) + 50 * poured;
            bottle.Liquid.Colour = acid ? "DCEBF3" : Mix("2E8BD8", "6DB9E4", made); bottle.Liquid.Alpha = acid ? 0.5 + 0.35 * (run != null && time < 8 ? 1 - made : 0) : 0.7 + 0.28 * made;
            double grams = solid.Value, used = acid ? Loss(what.Index, grams) / Dioxide * Carbonate : 0, left = Clamp(1 - made * used / grams);
            heap.Visible = acid && left > 0.02; heap.At = bottle.Place(new V3(0.06, 0.045, 0)); heap.Turn = bottle.Turn; heap["Heap"].Scale = new V3(1.1, 0.75, 1.1) * (0.62 * Math.Pow(grams * left, 1 / 3.0)); heap["Heap"].Colour = what.Index == 1 ? "EAD9C0" : "F8FAF9";
            fizz.At = bottle.Place(new V3(0, 0.06, 0)); fizz.Ceiling = bottle.Surface.Y - 0.01; fizz.Rate = acid && run != null && time > 1.1 && time < 8 ? 90 * (1 - made) + 4 : 0;
            display.Text = bench ? Shown().Replace(" g", "") : "0,00";
        }

        void Board()
        {
            Scene.Dots.Clear(); var c = Now; int n = c.F.Length;
            void Ball(string el, double x, double y, double size = 1, double z = 0) => Scene.Dots.Add(new Dot { At = board.Place(new V3(x, y, -0.16 - z)), Size = Of[el].Radius * Unit * size, Alpha = 1, Colour = Of[el].Colour });
            double gap = 4.9 / c.Elements.Length;
            foreach (var s in formulas.Concat(counts).Concat(parts).Concat(plus)) s.Text = "";
            foreach (var s in bar) s.Visible = false; line.Visible = !bench; arrow.Visible = !bench;
            if (!bench)
            {
                double[] at = n == 5 ? new[] { -2.08, -1.06, 0.22, 1.24, 2.1 } : new[] { -1.95, -0.85, 0.72, 1.95 }; arrow.At = new V3(n == 5 ? -0.46 : -0.1, 0.88, -0.05); int between = 0;
                for (int i = 0; i < n; i++)
                {
                    int k = front[Kind_][i]; bool on = which[Kind_].Index == i; 
                    if (i + 1 < n && c.F[i].Left == c.F[i + 1].Left) { plus[between].Text = "+"; plus[between++].At = new V3((at[i] + at[i + 1]) / 2 + (n == 5 && i == 0 ? 0.08 : 0), 0.86, -0.05); }
                    formulas[i].Text = (k > 1 ? k.ToString() : "") + c.F[i].Text; formulas[i].At = new V3(at[i], 0.86, -0.05); formulas[i].Colour = on ? "1D4ED8" : "0F172A";
                    if (on) { line.At = new V3(at[i], 0.7, -0.05); line.Scale = new V3(0.8, 1, 1); }
                    for (int j = 0; j < k; j++) foreach (var (el, x, y) in c.F[i].Atoms) Ball(el, at[i] + x * Unit, 1.22 + 0.4 * j + y * Unit);
                }
                for (int i = 0; i < c.Elements.Length; i++)
                {
                    string el = c.Elements[i]; int l = Tally(el, true), r = Tally(el, false); double x = -2.45 + gap * (i + 0.5);
                    Ball(el, x - 0.38, 0.4, 0.75); counts[i].Text = $"{el}: {l} {(l == r ? "=" : "≠")} {r}"; counts[i].Colour = l == r ? "15803D" : "B91C1C"; counts[i].At = new V3(x + 0.1, 0.4, -0.05);
                }
                // The mass of one mole of the chosen formula, cut into its elements.
                var f = Chosen; double left = -1.9, from = left, end = -9; title.Text = $"1 mol of {f.Text} has a mass of {Num(f.Mass, 1)} g";
                for (int i = 0; i < f.Elements.Length; i++)
                {
                    string el = f.Elements[i]; double m = f.Count(el) * Of[el].Mass, w = 3.8 * m / f.Mass;
                    bar[i].Visible = true; bar[i].Colour = Of[el].Colour; bar[i].At = new V3(from + w / 2, 2.92, -0.05); bar[i].Scale = new V3(w, 1, 1);
                    double x = Math.Max(from + w / 2, end + 0.72); parts[i].Text = $"{el} {Num(m, 1)} g"; parts[i].At = new V3(x, 2.72, -0.05); end = x; from += w;
                }
                return;
            }
            title.Text = run == null ? "Some of the atoms in the bottle" : time < 1.1 ? "The substances mix" : time < 8 ? "The atoms change partners" : "After the reaction";
            double p = made * turns; var here = c.Elements.ToDictionary(e => e, e => 0);
            foreach (var a in atoms)
            {
                double k = a.Turn < 0 ? 0 : Smooth(p - a.Turn); var at = V3.Lerp(a.From, a.To, k); double size = 1;
                if (a.Gas && run != null && !run.Closed)
                {
                    // In the open bottle the gas goes on, over the top of the board and away.
                    double away = Clamp((p - a.Turn - 1) / 1.2 + (time >= 8 ? time - 8 : 0)); if (away >= 1) continue;
                    at = at + new V3(0, 1.1 * away, 0); size = away > 0.45 ? 1 - (away - 0.45) / 0.55 : 1; if (away < 0.45) here[a.El]++;
                }
                else here[a.El]++;
                double wave = Math.Sin(time * 2.1 + at.X * 3 + at.Y * 5) * 0.012; Ball(a.El, at.X + wave, at.Y + wave, size, a.Gas ? 0.05 : 0);
            }
            for (int i = 0; i < c.Elements.Length; i++)
            {
                string el = c.Elements[i]; int all = atoms.Count(a => a.El == el); double x = -2.45 + gap * (i + 0.5);
                Ball(el, x - 0.3, 0.42, 0.75); counts[i].Text = $"{el}: {here[el]}" + (here[el] < all ? $"\nwas {all}" : ""); counts[i].Colour = here[el] < all ? "B91C1C" : "0F172A"; counts[i].At = new V3(x + 0.1, 0.42, -0.05);
            }
        }

        protected override Cell[] Measure()
        {
            if (!bench) { Message = "Balance the equation first."; return null; }
            if (run == null) { Message = "Mix the substances first."; return null; }
            if (time < 8) { Message = "Wait until the reaction stops."; return null; }
            if (recorded) { Message = "This run is already in the table. Clean the bottle for the next run."; return null; }
            recorded = true; double change = Math.Round(after - before, 2);
            run.Row = new Cell[] { runs[run.Kind], run.Closed ? "Closed" : "Open", run.Kind == 2 ? (Cell)"–" : run.Solid, before, after, change }; done.Add(run);
            Message = done.Count(d => Table.Rows.Contains(d.Row)) + 1 < Table.Needed ? "Recorded. Clean the bottle, change one thing and do it again." : "Recorded. You can answer the questions now, or do more runs.";
            return run.Row;
        }

        IEnumerable<Run> Kept => done.Where(r => Table.Rows.Contains(r.Row));
        static double Lost(Run r) => Math.Round(r.Row[3].Number - r.Row[4].Number, 2);
        public override Graph Graph()
        {
            var open = Kept.Where(r => r.Kind == 0 && !r.Closed).ToList(); if (open.Count == 0) return null;
            return new Graph { Title = "CaCO₃ and 50 cm³ of acid in the open bottle", X = "Mass of CaCO₃ used (g)", Y = "Mass of CO₂ that escapes (g)", MinX = 0, MaxX = 6, MinY = 0, MaxY = 1.5, Series = { new Series { Points = open.Select(r => (r.Solid, Lost(r))).ToList() } } };
        }

        // ---- questions
        /// <summary>The learner's own eggshell run in the open bottle, with acid to spare. Without one, the values in the question.</summary>
        Run Shell => Kept.LastOrDefault(r => r.Kind == 1 && !r.Closed && r.Solid <= 2);
        double ShellMass => Shell?.Solid ?? 2;
        double ShellLoss => Shell != null ? Lost(Shell) : 0.81;

        void Questions_()
        {
            Pick("Balancing an equation", 2, "Hydrogen and oxygen react: H₂ + O₂ → H₂O. A learner writes H₂ + O₂ → H₂O₂, so that the atoms are equal. Why is this wrong?", "The formula of a substance never changes. Only the numbers in front may change: 2H₂ + O₂ → 2H₂O.",
                "The new formula is another substance. Only the numbers in front of the formulae may change.", ("The number of oxygen atoms is not equal.", "atoms-miscounted", "Count the oxygen atoms on each side of the learner's equation."), ("Both sides must have the same number of molecules.", "molecules-conserved", "Count the molecules in 2H₂ + O₂ → 2H₂O. Are they equal?"));
            double cu = 159.5, na = 40, solidMass = 97.5, left = 142;
            Work("Conservation of mass", 2, "g", $"{Num(cu * salt)} g of CuSO₄ reacts completely with {Num(2 * na * salt)} g of NaOH. The mass of the Cu(OH)₂ that forms is {Num(solidMass * salt)} g. Calculate the mass of the Na₂SO₄ that forms.",
                () => left * salt, () => new[] { "Total mass of the reactants = total mass of the products", $"{Num(cu * salt)} + {Num(2 * na * salt)} = {Num(solidMass * salt)} + m", $"m(Na₂SO₄) = {Num(left * salt)} g" },
                ("solid-only", () => cu * salt - solidMass * salt, "Two substances react. Add both masses."), ("not-subtracted", () => (cu + 2 * na) * salt, "This is the mass of both products together."));
            Pick("Open and closed containers", 2, "CaCO₃ and HCl react in an open bottle, and its mass decreases. Which statement is correct?", "No atoms are lost in a chemical reaction. The atoms of the CO₂ are now outside the bottle, so the balance does not weigh them.",
                "The total mass stays the same, but the gas leaves the bottle, so the balance does not weigh it", ("Some of the atoms are destroyed in the reaction", "atoms-destroyed", "Compare your open bottle with your closed bottle."), ("The solid becomes a gas, and a gas has no mass", "gas-no-mass", "The closed bottle also has gas in it. What happens to its mass?"), ("The products always have less mass than the reactants", "mass-not-conserved", "Compare the relative atomic masses on the two sides of the balanced equation."));
            Work("Limiting reagent", 3, "g", "2,0 g of CaCO₃ is added to an acid solution that contains 0,03 mol of HCl. Calculate the mass of CO₂ that forms. First find the limiting reagent.", () => 0.66,
                () => new[] { "n(CaCO₃) = m / M = 2,0 ÷ 100 = 0,02 mol. This needs 2 × 0,02 = 0,04 mol of HCl", "There is only 0,03 mol of HCl, so HCl is the limiting reagent", "n(CO₂) = 0,03 ÷ 2 = 0,015 mol", "m(CO₂) = nM = 0,015 × 44 = 0,66 g" },
                ("used-excess", () => 0.88, "You used the CaCO₃. Is there enough acid for all of it?"), ("mole-ratio", () => 1.32, "Look at the numbers in the balanced equation: how many moles of HCl give one mole of CO₂?"));
            Work("Percentage composition", 2, "%", "Calculate the percentage of chlorine, by mass, in CaCl₂.", () => 7100 / 111.0, () => new[] { "M(CaCl₂) = 40 + 2(35,5) = 111 g·mol⁻¹", "%Cl = 71 ÷ 111 × 100 = 64,0%" },
                ("one-atom", () => 3550 / 111.0, "How many chlorine atoms are in one CaCl₂?"), ("by-atoms", () => 200 / 3.0, "You counted atoms. Use their masses."));
            Work("Percentage purity", 3, "%", "Calculate the percentage of CaCO₃ in the eggshell. Use your last run with 1 g or 2 g of eggshell in the open bottle. If you did not do one, use 2,00 g of eggshell and 0,81 g of CO₂. The acid was in excess.",
                () => ShellLoss / Dioxide * Carbonate / ShellMass * 100, () => new[] { $"n(CO₂) = m / M = {Num(ShellLoss)} ÷ 44 = {Num(ShellLoss / 44, 4)} mol", "n(CaCO₃) = n(CO₂), because the ratio is 1 : 1", $"m(CaCO₃) = {Num(ShellLoss / 44, 4)} × 100 = {Num(ShellLoss / 44 * 100)} g", $"% CaCO₃ = {Num(ShellLoss / 44 * 100)} ÷ {Num(ShellMass)} × 100 = {Num(ShellLoss / 44 * 1e4 / ShellMass, 1)}%" },
                ("mass-of-gas", () => ShellLoss / ShellMass * 100, "This is the percentage of CO₂. First find the mass of CaCO₃ that made this gas."));
        }
    }
}
