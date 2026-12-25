using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The pH scale in three parts. Everyday solutions are tested with three indicators and a pH meter. A strong acid and a
    /// strong base are diluted, one step of pH each time. Weak acids and bases are compared by Ka and Kb.
    /// </summary>
    public class PhScale : AcidsExperiment
    {
        class Sample { public string Name, Prop; public double PH, Spread, Row, Shift; }
        // Typical values from published tables of pH. Limewater is a saturated solution at 25 °C.
        static readonly Sample[] samples =
        {
            new Sample { Name = "Lemon juice", Prop = "AtpIonsLemons", PH = 2.2, Spread = 0.1 },
            new Sample { Name = "Vinegar", Prop = "VinegarBottle", PH = 2.8, Spread = 0.1, Row = 1 },
            new Sample { Name = "Rainwater", Prop = "AtpIonsRainGauge", PH = 5.6, Spread = 0.2, Shift = -0.12 },
            new Sample { Name = "Pure water", Prop = "WashBottle", PH = 7.0, Spread = 0, Row = 1 },
            new Sample { Name = "Sea water", Prop = "AtpIonsBucket", PH = 8.1, Spread = 0.1, Shift = 0.12 },
            new Sample { Name = "Household ammonia", Prop = "AcidsCleanerBottle", PH = 11.5, Spread = 0.1, Row = 1 },
            new Sample { Name = "Limewater", Prop = "Bottle", PH = 12.4, Spread = 0 },
        };

        class WeakOne { public string Name, Formula, Ion; public double K; public bool Base; }
        // Ionisation constants at 25 °C, from the usual tables in general chemistry books.
        static readonly WeakOne[] weak =
        {
            new WeakOne { Name = "Methanoic acid", Formula = "HCOOH", Ion = "HCOO⁻", K = 1.8e-4 },
            new WeakOne { Name = "Ethanoic acid", Formula = "CH₃COOH", Ion = "CH₃COO⁻", K = AcidBase.Ethanoic },
            new WeakOne { Name = "Hypochlorous acid", Formula = "HOCl", Ion = "OCl⁻", K = 2.9e-8 },
            new WeakOne { Name = "Methylamine", Formula = "CH₃NH₂", Ion = "CH₃NH₃⁺", K = 4.4e-4, Base = true },
            new WeakOne { Name = "Ammonia", Formula = "NH₃", Ion = "NH₄⁺", K = 1.8e-5, Base = true },
            new WeakOne { Name = "Phenylamine", Formula = "C₆H₅NH₂", Ion = "C₆H₅NH₃⁺", K = 4.3e-10, Base = true },
        };
        const int Most = 7;             // dilutions
        const double Start0 = 0.1;      // mol·dm⁻³

        double[] measured;              // the pH of each everyday solution in this attempt
        readonly bool[] coloured = new bool[7], dipped = new bool[7], tagged = new bool[7];
        readonly double[] drops = new double[3];
        LabChoice part, sample, strong, weakPick, amount; LabSlider place;
        int dilutions; double level = 1, shownPh = 7, dip;
        int lastPart, lastSample;

        Prop scale, store, beaker, probe, meter, rack, pipette, water; readonly Prop[] tubes = new Prop[3], things = new Prop[7];
        Sign display, beakerName, redName, blueName, product, blockNote; readonly Sign[] tubeNames = new Sign[3], tags = new Sign[7]; readonly Shape[] pins = new Shape[7];
        Shape red, blue, ghostRed, ghostBlue, stream, pick; Emitter tears; AtpIonsLens lens; AtpIonsBoard board;
        Sign live1, live2; readonly List<Sign[]> rows = new List<Sign[]>();
        double redShown = -1, blueShown = -1;

        public override string Id => "ph-scale";
        public override string Title => "Place it on the pH scale";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Test everyday solutions with indicators and a pH meter, and find out what one step on the pH scale means.";
        public override string[] Method => new[]
        {
            "Everyday solutions: add the three indicators. Move the black line until the strips match the colours of your three tubes.",
            "Then dip the pH meter in and record. Test at least four solutions.",
            "Add water: dilute the acid or the base ten times. Watch the pH and the blocks. Record at least two solutions.",
            "Weak acids and bases: choose one, and change its concentration. Compare K<sub>a</sub> and K<sub>b</sub>. Record at least two solutions."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The solution; its concentration"), ("Dependent", "pH; colours of the indicators"), ("Controlled", "Temperature (25 °C), volume in each test tube, number of drops of indicator")
        };
        public override string[] Safety => new[]
        {
            "Hydrochloric acid, sodium hydroxide, household ammonia and limewater hurt skin and eyes. Wear goggles.", "Always pour acid into water, never water into a concentrated acid.",
            "Never mix household cleaners. Some mixtures make a poisonous gas.", "Phenylamine is poisonous. Your teacher would not let you use it."
        };
        public override string Model => "Everyday solutions differ from place to place, so their pH values are typical ones. Pure water stays at pH 7 here. In open air it takes up carbon dioxide, and its pH falls below 6. The lens can't show the true numbers: at pH 1 there are 1 000 000 000 000 H₃O⁺ ions for each OH⁻ ion, and in pure water only about 2 in every 1 000 million molecules are ionised.";
        public override string[] DataSheet => new[]
        {
            "pH = −log[H₃O⁺]", "K<sub>w</sub> = [H₃O⁺][OH⁻] = 1 × 10⁻¹⁴ at 298 K", "Methyl orange: pH 3,1 to 4,4 (red to yellow)", "Bromothymol blue: pH 6,0 to 7,6 (yellow to blue)", "Phenolphthalein: pH 8,3 to 10,0 (colourless to pink)"
        };

        // ---- the chemistry
        bool Acid => strong.Index == 0;
        double C => Start0 * Math.Pow(10, -dilutions);
        double StrongPh => Math.Max(0, Acid ? AcidBase.PH(0, C) : AcidBase.PH(C, 0));
        WeakOne Weak => weak[weakPick.Index];
        double WeakC => amount.Index == 0 ? 0.1 : 0.01;
        double WeakPh(WeakOne w, double c) => w.Base ? AcidBase.PH(0, 0, new AcidBase.Weak(c, 1, AcidBase.Kw / w.K)) : AcidBase.PH(0, 0, new AcidBase.Weak(c, 0, w.K));
        double Ph => part.Index == 0 ? measured[sample.Index] : part.Index == 1 ? StrongPh : WeakPh(Weak, WeakC);

        /// <summary>The colour of one indicator in words.</summary>
        static string Word(int i, double ph) => i == 0 ? ph < 3.1 ? "red" : ph <= 4.4 ? "orange" : "yellow" : i == 1 ? ph < 6 ? "yellow" : ph <= 7.6 ? "green" : "blue" : ph < 8.3 ? "colourless" : ph <= 10 ? "pale pink" : "pink";
        static string Words(double ph) => string.Join(", ", Enumerable.Range(0, 3).Select(i => Word(i, ph)));

        protected override void Build()
        {
            measured = samples.Select(s => Math.Round(s.PH + Wobble(s.Spread), 1)).ToArray();
            scale = Scene.Add("AtpIonsScale", 0, 0, 1.3);
            for (int i = 0; i < 7; i++)
            {
                var t = Scene.Add(samples[i].Prop, -3.1, 0, -0.1); things[i] = t; t.Tap = "drop";
                t.Scale = samples[i].Prop == "VinegarBottle" || samples[i].Prop == "AcidsCleanerBottle" ? 0.62 : samples[i].Prop == "WashBottle" || samples[i].Prop == "Bottle" ? 0.85 : samples[i].Prop == "AtpIonsRainGauge" ? 0.95 : 1.15;
                tags[i] = Scene.Label(samples[i].Name, 0, 0, 0, 0.23, "7C2D12"); pins[i] = Scene.Shape("7C2D12", 1, true);
            }
            Scene.Display(things[6], "Label", 0.15).Text = "Ca(OH)₂";
            beaker = Scene.Add("Beaker", -1.55, 0, -0.2); beaker.Tap = "dilute";
            probe = Scene.Add("PhProbe"); probe.Tap = "dip";
            store = Scene.Add("BeakerSmall", 2.25, 0, 0.95); store.Liquid.Volume = 45; store.Liquid.Colour = "D3E9F4"; store.Liquid.Alpha = 0.5;
            meter = Scene.Add("PhMeter", 2.55, 0, -0.15, 4); meter.Tap = "dip"; display = Scene.Display(meter, "Display", 0.26);
            cable = Scene.Shape("1F2937");
            rack = Scene.Add("TubeRack", 0.55, 0, 0.25); rack.Scale = 1.05;
            for (int i = 0; i < 3; i++)
            {
                var at = rack.Anchor("Tube" + (2 * i + 1));
                tubes[i] = Scene.Add("TestTube", at.X, at.Y, at.Z); tubes[i].Scale = 1.2; tubes[i].Tap = "drop"; tubes[i].Liquid.Volume = 15;
                tubeNames[i] = Scene.Label(new[] { "Methyl\norange", "Bromothymol\nblue", "Phenol-\nphthalein" }[i], at.X + (i - 1) * 0.17, -0.32, at.Z - 0.5, 0.19);
            }
            pipette = Scene.Add("DropPipette", 2.15, 0.08, -1.55); pipette.Turn = new V3(0, 0, -90); pipette.Tap = "drop";
            tears = Scene.Emit(new Emitter { Size = 0.035, Gravity = 18, Life = 0.4 });
            beakerName = Scene.Label("", -1.55, -0.32, -0.75, 0.23);

            // Part 2: fourteen blocks, shared by H₃O⁺ and OH⁻.
            ghostRed = Blocks("DC2626", 0.16); ghostBlue = Blocks("2563EB", 0.16); red = Blocks("DC2626", 1); blue = Blocks("2563EB", 1);
            Fill(ghostRed, 14); Fill(ghostBlue, 14);
            redName = Scene.Label("", RedX, 2.85, 0, 0.23, "B91C1C"); blueName = Scene.Label("", BlueX, 2.85, 0, 0.23, "1D4ED8");
            product = Scene.Label("", (RedX + BlueX) / 2, 3.42, 0, 0.23); blockNote = Scene.Label("One block:\nten times more", (RedX + BlueX) / 2, -0.32, -0.3, 0.2, "475569");
            water = Scene.Add("WashBottle", 0.35, 0, 0.75); water.Tap = "dilute"; stream = Scene.Shape("9CCBE6", 0.7); stream.Visible = false;
            lens = new AtpIonsLens(Scene, 2.55, 2.75, 0.4, -62, 1.12);

            // Part 3: the table of constants.
            board = new AtpIonsBoard(Scene, -1.3, 1.3, 0.93);
            pick = board.Patch(0, 0, 2.55, 0.34, "FDE68A", 0.055);
            board.Words(-1.32, 0.98, 0.25, "B91C1C", "Weak acids: Ka"); board.Words(1.32, 0.98, 0.25, "1D4ED8", "Weak bases: Kb");
            for (int i = 0; i < 6; i++)
            {
                double u = i < 3 ? -1.32 : 1.32, v = 0.56 - 0.38 * (i % 3);
                rows.Add(new[] { board.Words(u - 0.58, v, 0.25, "0F172A", weak[i].Formula), board.Words(u + 0.6, v, 0.25, "0F172A", ElectrochemText.Sci(weak[i].K, 1)) });
            }
            live1 = board.Words(0, -0.66, 0.24, "0F172A"); live2 = board.Words(0, -1.0, 0.26, "0F172A");

            part = Choice("part", "Part", new[] { "1 Everyday solutions", "2 Add water", "3 Weak acids and bases" }, Part);
            sample = Choice("sample", "Solution", samples.Select(s => s.Name).ToArray(), NewSample);
            var drop = Button("drop", "Add the three indicators", AddDrops, true);
            place = Slider("place", "Black line: pH", 0, 14, 0.5, 7, "", () => { if (!dipped[sample.Index]) Message = "Do the three strips under the line have the same colours as your three tubes?"; });
            var meterIn = Button("dip", "Dip the pH meter in", Dip, true);
            strong = Choice("strong", "Strong acid or strong base", new[] { "HCl", "NaOH" }, Fresh);
            var dilute = Button("dilute", "Dilute it ten times", Dilute, true); var fresh = Button("fresh", "Start again with 0,1 mol·dm⁻³", Fresh);
            weakPick = Choice("weak", "Weak acid or weak base", weak.Select(w => w.Name).ToArray(), Pour); weakPick.Index = 1;
            amount = Choice("amount", "Concentration", new[] { "0,1 mol·dm⁻³", "0,01 mol·dm⁻³" }, Pour);
            sample.Visible = () => part.Index == 0; drop.Visible = () => part.Index == 0 && !coloured[sample.Index]; place.Visible = () => part.Index == 0 && coloured[sample.Index]; meterIn.Visible = () => part.Index == 0 && coloured[sample.Index];
            meterIn.Enabled = () => !Busy && !dipped[sample.Index]; place.Enabled = () => !dipped[sample.Index];
            strong.Visible = dilute.Visible = fresh.Visible = () => part.Index == 1; dilute.Enabled = () => !Busy && dilutions < Most; fresh.Enabled = () => !Busy && dilutions > 0;
            weakPick.Visible = amount.Visible = () => part.Index == 2;
            part.Enabled = sample.Enabled = drop.Enabled = strong.Enabled = weakPick.Enabled = amount.Enabled = () => !Busy;

            Read("pH meter", MeterText);
            Table.Columns = new[] { new Column("Solution"), new Column("Three indicators"), new Column("pH", "", 1) };
            Table.MaxRows = 14; Table.Needed = 8;
            Arrange(); Message = "Add the three indicators to the lemon juice. Then find the place on the scale where all three colours fit.";
            Ask();
        }
        Shape cable; V3 cableAt;
        const double RedX = -3.0, BlueX = -2.05;

        string Name() => part.Index == 0 ? samples[sample.Index].Name : part.Index == 1 ? $"{strong.Picked}, {Conc(C)}" : $"{Weak.Formula}, {Num(WeakC)}";
        static string Conc(double c) => c > 0.00099 ? Num(c, 3) : ElectrochemText.Sci(c, 0);
        string MeterText() => part.Index == 0 && !dipped[sample.Index] ? "–" : One(shownPh);

        // ---- blocks: each one is ten times more
        Shape Blocks(string colour, double alpha) => Scene.Shape(colour, alpha);
        static void Fill(Shape s, double count)
        {
            var points = new List<V3>(); var tri = new List<int>(); const double w = 0.27, d = 0.16, high = 0.155, pitch = 0.178;
            for (int i = 0; i < Math.Ceiling(count - 0.02); i++)
            {
                double y0 = 0.02 + i * pitch, y1 = y0 + high * Math.Min(1, count - i);
                var p = new[] { new V3(-w, y0, -d), new V3(w, y0, -d), new V3(w, y1, -d), new V3(-w, y1, -d), new V3(-w, y0, d), new V3(w, y0, d), new V3(w, y1, d), new V3(-w, y1, d) };
                foreach (var f in new[] { new[] { 0, 3, 2, 1 }, new[] { 5, 6, 7, 4 }, new[] { 4, 7, 3, 0 }, new[] { 1, 2, 6, 5 }, new[] { 3, 7, 6, 2 } })
                { int n = points.Count; points.AddRange(f.Select(k => p[k])); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); }
            }
            if (points.Count == 0) { points.AddRange(new[] { V3.Zero, V3.Zero, V3.Zero }); tri.AddRange(new[] { 0, 1, 2 }); }
            s.Set(points, tri);
        }

        // ---- what the learner does
        void Part()
        {
            if (part.Index == 0) { Arrange(); NewSample(); return; }
            if (part.Index == 1) { dilutions = 0; Message = "The beaker holds a strong acid or a strong base, 0,1 mol·dm⁻³. Dilute it ten times. How many steps does the pointer move?"; }
            else Message = "The table shows how far each weak acid or base ionises. A larger Ka or Kb means a stronger one. Try them.";
            Arrange();
        }

        /// <summary>Shows what belongs to this part, and sets the camera.</summary>
        void Arrange()
        {
            int p = part.Index; lastPart = p;
            Scene.Look(0, p == 0 ? 2.55 : p == 1 ? 2.5 : 2.62, 0, 11.4, 2, 6);
            scale.Visible = p < 2; scale["Strips"].Visible = scale["Line"].Visible = p == 0; board.Visible = p == 2;
            rack.Visible = pipette.Visible = p == 0; foreach (var t in tubes) t.Visible = p == 0; foreach (var n in tubeNames) n.Visible = p == 0;
            for (int i = 0; i < 7; i++) things[i].Visible = p == 0 && i == sample.Index; Scene.Signs.First(s => s.Parent == things[6]).Visible = things[6].Visible;
            for (int i = 0; i < 7; i++) tags[i].Visible = pins[i].Visible = p == 0 && tagged[i];
            foreach (var s in new[] { red, blue, ghostRed, ghostBlue }) s.Visible = p == 1; foreach (var s in new[] { redName, blueName, product, blockNote }) s.Visible = p == 1;
            store.Visible = p == 0; water.Visible = p == 1; lens.Visible = p > 0;
            beaker.At = p == 0 ? new V3(-1.8, 0, -0.2) : p == 1 ? new V3(-0.6, 0, -0.35) : new V3(-2.2, 0, -0.35);
            meter.At = p == 0 ? new V3(2.75, 0, -0.35) : p == 1 ? new V3(1.05, 0, -0.5) : new V3(-0.3, 0, -0.5);
            beakerName.At = beaker.At + new V3(0, p == 2 ? -0.18 : -0.34, -0.55);
            foreach (var s in new[] { ghostRed, red }) s.At = new V3(RedX, 0, 0); foreach (var s in new[] { ghostBlue, blue }) s.At = new V3(BlueX, 0, 0);
            level = 1; stream.Visible = false; dip = p > 0 || dipped[sample.Index] ? 1 : 0; shownPh = p == 0 && !dipped[sample.Index] ? 7 : Ph;
        }

        void NewSample()
        {
            int i = sample.Index; bool changed = i != lastSample; lastSample = i;
            if (changed || lastPart != 0) { for (int k = 0; k < 3; k++) drops[k] = coloured[i] ? 1 : 0; place.Value = 7; }
            Arrange();
            Message = dipped[i] ? $"{samples[i].Name} is already on the scale. Its pH is {One(measured[i])}." : coloured[i] ? "Move the black line until the strips match your three tubes." : $"{samples[i].Name}. Add the three indicators.";
        }

        void AddDrops()
        {
            int i = sample.Index; Message = "A few drops of a different indicator go into each tube.";
            for (int k = 0; k < 3; k++)
            {
                int t = k; var over = tubes[t].Anchor("Mouth") + V3.Up * 0.14;
                Carry(t == 0 ? 0.5 : 0.25, pipette, over, V3.Zero, t == 0 ? 0.5 : 0.1);
                Then(() => pipette["Contents"].Colour = new[] { "F07F24", "4CAF50", "F1F5F9" }[t]);
                Then(0.55, q => { tears.At = pipette.Anchor("Tip"); tears.Colour = new[] { "F07F24", "3F8F4A", "DCE7EE" }[t]; tears.Rate = 6; tears.Floor = tubes[t].Surface.Y; drops[t] = q; });
                Then(() => tears.Rate = 0);
            }
            Carry(0.4, pipette, new V3(2.15, 0.08, -1.55), new V3(0, 0, -90), 0.4);
            Then(() => { coloured[i] = true; Message = "Move the black line until the strips match your three tubes."; });
        }

        void Dip()
        {
            int i = sample.Index; double mine = place.Value, ph = measured[i];
            var wrong = Enumerable.Range(0, 3).Where(k => Word(k, mine) != Word(k, ph) && Math.Abs(mine - ph) > 0.35).ToList();
            Then(0.7, k => dip = k);
            Then(() =>
            {
                dipped[i] = true; tagged[i] = true; Arrange();
                Message = wrong.Count == 0 ? $"Your place fits all three colours. The meter gives the exact value: pH {One(ph)}. Record it."
                    : $"The meter gives pH {One(ph)}. At your line, pH {Num(mine)}, {Indicator.All[wrong[0]].Name.ToLowerInvariant()} would be {Word(wrong[0], mine)}, but your tube is {Word(wrong[0], ph)}. Record, and try another one.";
            });
        }

        void Fresh() { dilutions = 0; Then(0.35, k => level = 1 - k); Then(() => redShown = -1); Then(0.4, k => level = k); Message = $"{strong.Picked}, 0,1 mol·dm⁻³. It is {(Acid ? "a strong acid: all of it ionises" : "a strong base: all of it dissociates")}, so {(Acid ? "[H₃O⁺]" : "[OH⁻]")} is also 0,1 mol·dm⁻³."; }

        void Dilute()
        {
            Message = "Keep one tenth of the solution. Fill up with pure water.";
            Then(0.5, k => level = 1 - 0.9 * k);
            var home = new V3(0.35, 0, 0.75); var over = beaker.At + new V3(0.72, 0.35, 0.05);
            Carry(0.35, water, over, new V3(0, 0, 8), 0.2);
            Then(0.9, k => { level = 0.1 + 0.9 * k; stream.Visible = k > 0.02 && k < 0.98; if (stream.Visible) Pour(stream, water.Anchor("Tip"), beaker.Surface, 0.022, "9CCBE6"); });
            Then(() => { stream.Visible = false; dilutions++; Message = Diluted(); });
            Carry(0.35, water, home, V3.Zero, 0.2);
        }

        string Diluted()
        {
            string ion = Acid ? "H₃O⁺" : "OH⁻", other = Acid ? "OH⁻" : "H₃O⁺";
            if (dilutions >= 6) return $"Now the water itself makes a large part of the ions. The pH comes close to 7, but water can't make {(Acid ? "an acid basic" : "a base acidic")}.";
            return $"Ten times less {ion}, so one block went from {ion} to {other}. The pH changed by 1. There are always 14 blocks, because Kw stays the same.";
        }

        void Pour()
        {
            Then(0.35, k => level = 1 - k); Then(0.45, k => level = k);
            var w = Weak; string k0 = w.Base ? "Kb" : "Ka";
            Message = lastAmount != amount.Index ? $"The concentration changed, and the pH changed. {k0} of {w.Formula} is still {ElectrochemText.Sci(w.K, 1)}. Only the temperature can change it."
                : w.Base ? $"{w.Name} is a weak base: only some of its molecules take a proton from water, and OH⁻ is left. {k0} = {ElectrochemText.Sci(w.K, 1)}." : $"{w.Name} is a weak acid: only some of its molecules give a proton to water. {k0} = {ElectrochemText.Sci(w.K, 1)}.";
            lastAmount = amount.Index;
        }
        int lastAmount;

        // ---- every frame
        protected override void Tick(double dt)
        {
            StepMoves(dt); Scene.Dots.Clear(); int p = part.Index;
            beaker.Liquid.Volume = 200 * level; beaker.Liquid.Colour = "D3E9F4"; beaker.Liquid.Alpha = 0.55;
            if (dt == 0) shownPh = p == 0 ? 7 : Ph; else shownPh = Ease(shownPh, p == 0 && dip < 0.9 ? 7 : Ph, 5, dt);
            if (Math.Abs(shownPh - Ph) < 0.04) shownPh = Ph;
            display.Text = p == 0 && dip < 0.9 ? "pH –" : "pH " + One(shownPh);
            beakerName.Text = p == 0 ? samples[sample.Index].Name.Replace(" ", "\n") : p == 1 ? $"{strong.Picked}\n{Conc(C)} mol·dm⁻³" : $"{Weak.Formula}\n{Num(WeakC)} mol·dm⁻³";

            var wet = beaker.At + new V3(0.1, 0.2, -0.05); var dry = store.At + new V3(0.06, 0.12, -0.03);
            probe.At = V3.Lerp(dry, wet, dip) + V3.Up * (0.6 * 4 * dip * (1 - dip)); probe.Turn = new V3(-4, 0, -9 * dip);
            var end = probe.Anchor("Cable"); if ((end - cableAt).Length > 0.001 || lastCable != p) { cableAt = end; lastCable = p; cable.Cable(end, meter.Anchor("Socket"), 0.35); }

            if (p == 0) Everyday();
            if (p < 2)
            {
                double at = p == 1 || dip > 0.9 ? shownPh : place.Value;
                pointer = dt == 0 || lastPointer != p ? at : Ease(pointer, at, 12, dt); lastPointer = p;
                scale["Pointer"].Move = scale["Line"].Move = new V3(0.4 * pointer, 0, 0);
            }
            if (p == 1) Strong(dt);
            if (p == 2) Constants();
            lens.Step(dt);
        }
        double pointer = 7; int lastPointer, lastCable = -1;

        void Everyday()
        {
            int s = sample.Index; double ph = measured[s];
            for (int i = 0; i < 3; i++)
            {
                var ind = Indicator.All[i];
                tubes[i].Liquid.Colour = Mix("D3E9F4", ind.Colour(ph), drops[i]); tubes[i].Liquid.Alpha = 0.55 + (ind.Alpha(ph) + 0.1 - 0.55) * drops[i];
            }
            for (int i = 0; i < 7; i++)
            {
                if (!tagged[i]) continue;
                var foot = scale.Anchor("Zero") + new V3(0.4 * measured[i], -0.07, 0); double high = 0.24 + 0.36 * samples[i].Row;
                tags[i].At = foot + new V3(samples[i].Shift, high + 0.02, 0);
                if (pins[i].Points.Length == 0) pins[i].Tube(new[] { foot, foot + V3.Up * high }, 0.014, 6);
            }
        }

        void Strong(double dt)
        {
            double ph = shownPh, h = 14 - ph;
            if (Math.Abs(h - redShown) > 0.01) { Fill(red, h); redShown = h; } if (Math.Abs(ph - blueShown) > 0.01) { Fill(blue, ph); blueShown = ph; }
            double now = Math.Round(Ph, 1), oh = 14 - now;
            redName.Text = "[H₃O⁺]\n" + Power(now); blueName.Text = "[OH⁻]\n" + Power(oh); product.Text = "Kw = [H₃O⁺][OH⁻] = 1 × 10⁻¹⁴";
            // Many ions of one kind, but always at least one of the other.
            int many = 1 + (int)Math.Round(Math.Min(6, Math.Abs(7 - ph)) * 1.7), few = 1;
            string spectator = Acid ? "Cl⁻" : "Na⁺";
            lens.Set(new[] { "H₂O", "H₃O⁺", "OH⁻" }, ("H₂O", 9), ("H₃O⁺", ph < 7 ? many : few), ("OH⁻", ph > 7 ? many : few), (spectator, Math.Abs(7 - ph) > 1.5 ? 2 : 0));
            lens.React("H₂O", "H₂O", "OH⁻", "H₃O⁺");
        }
        static string Power(double ph) => Math.Abs(ph - Math.Round(ph)) < 0.05 ? ElectrochemText.Sci(Math.Pow(10, -Math.Round(ph)), 0) : ElectrochemText.Sci(Math.Pow(10, -ph), 1);

        void Constants()
        {
            var w = Weak; int i = weakPick.Index; double ion = w.Base ? Math.Pow(10, WeakPh(w, WeakC) - 14) : Math.Pow(10, -WeakPh(w, WeakC));
            pick.At = board.Local(i < 3 ? -1.32 : 1.32, 0.56 - 0.38 * (i % 3), 0.055);
            for (int k = 0; k < 6; k++) foreach (var s in rows[k]) s.Colour = k == i ? "B45309" : "334155";
            string made = w.Base ? "OH⁻" : "H₃O⁺";
            live1.Text = $"In this beaker [{made}] = {ElectrochemText.Sci(ion, 1)} mol·dm⁻³"; live2.Text = $"{(w.Base ? "Kb" : "Ka")} = [{made}][{w.Ion}] ÷ [{w.Formula}] = {ElectrochemText.Sci(w.K, 1)}";
            int all = amount.Index == 0 ? 13 : 4, split = w.K > 1e-4 ? all > 4 ? 3 : 1 : w.K > 1e-6 && all > 4 ? 1 : 0;
            lens.Set(new[] { w.Formula, w.Ion, made }, (w.Formula, all - split), (w.Ion, split), (made, split));
            if (w.Base) lens.React("H₂O", w.Formula, "OH⁻", w.Ion); else lens.React(w.Formula, "H₂O", w.Ion, "H₃O⁺");
        }

        protected override Cell[] Measure()
        {
            if (Busy) { Message = "Wait a moment."; return null; }
            if (part.Index == 0 && !dipped[sample.Index]) { Message = coloured[sample.Index] ? "Move the black line first. Then dip the pH meter in." : "Add the three indicators first."; return null; }
            string name = Name();
            if (Table.Rows.Any(r => r[0].Text == name)) { Message = $"{name} is already in your table. Test another solution."; return null; }
            var row = new Cell[] { name, part.Index == 0 ? Words(Ph) : "–", Math.Round(Ph, 1) };
            var all = Table.Rows.Append(row).ToList(); int every = all.Count(r => r[1].Text != "–"), dilute = all.Count(r => r[0].Text.StartsWith("HCl") || r[0].Text.StartsWith("NaOH")), k = all.Count - every - dilute;
            int more = Math.Max(0, 4 - every) + Math.Max(0, 2 - dilute) + Math.Max(0, 2 - k);
            Table.Needed = Math.Min(Table.MaxRows, all.Count + more);
            Message = more == 0 ? "You have enough results for the questions. You may test more solutions."
                : part.Index == 0 && every < 4 ? "Recorded. Test another everyday solution." : dilute < 2 ? "Recorded. " + (part.Index == 1 ? "Dilute it and record again." : "Now go to part 2: add water.") : k < 2 ? "Recorded. " + (part.Index == 2 ? "Now change the concentration, or choose another one." : "Now go to part 3: weak acids and bases.") : "Recorded. Go back to part 1 and test more everyday solutions.";
            return row;
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = "pH after each dilution", X = "Number of times diluted ten times", Y = "pH", MinX = 0, MaxX = 7, MinY = 0, MaxY = 14 };
            foreach (var (name, colour) in new[] { ("HCl", "DC2626"), ("NaOH", "2563EB") })
            {
                var s = new Series { Name = name, Colour = colour };
                foreach (var r in Table.Rows.Where(r => r[0].Text.StartsWith(name + ","))) for (int n = 0; n <= Most; n++) if (r[0].Text == $"{name}, {Conc(Start0 * Math.Pow(10, -n))}") s.Points.Add((n, r[2].Number));
                if (s.Points.Count > 0) g.Series.Add(s);
            }
            return g.Series.Sum(s => s.Points.Count) < 2 ? null : g;
        }

        void Ask()
        {
            var (low, high) = new[] { (2, 5), (3, 6), (2, 6), (3, 5) }[Random.Next(4)]; int steps = high - low;
            Questions.Add(new Question
            {
                Concept = "One step on the scale", Marks = 2, Unit = "times", Within = 0.001, Ask = $"Grapefruit juice has a pH of {low} and black coffee has a pH of {high}. How many times higher is [H<sub>3</sub>O<sup>+</sup>] in the grapefruit juice?",
                Answer = () => Math.Pow(10, steps),
                Slips =
                {
                    new Slip { Code = "ph-difference", Value = () => steps, Help = "That is the number of steps. What does each step do to [H₃O⁺]?" }, new Slip { Code = "ten-per-step-added", Value = () => 10 * steps, Help = "Each step means ten times, so multiply by 10 again for the next step." },
                    new Slip { Code = "ph-ratio", Value = () => (double)high / low, Help = "pH is a logarithm, so you can't divide the two pH values." }
                },
                Working = () => new[] { $"[H₃O⁺] = 10<sup>−{low}</sup> mol·dm⁻³ and 10<sup>−{high}</sup> mol·dm⁻³", $"10<sup>−{low}</sup> ÷ 10<sup>−{high}</sup> = 10<sup>{steps}</sup> = {Num(Math.Pow(10, steps))}" }
            });
            bool sour = Random.Next(2) == 0;
            Questions.Add(new Question
            {
                Concept = "What the colours say", Marks = 2, Ask = $"Three tubes hold the same solution. Methyl orange is yellow in it, bromothymol blue is {(sour ? "yellow" : "blue")} and phenolphthalein is colourless. Which pH fits?",
                Options = sour ? new[] { "5,2", "3,3", "6,8", "8,0" } : new[] { "8,0", "6,8", "9,3", "5,2" }, Right = 0,
                Why = sour ? "Methyl orange is yellow above 4,4 and bromothymol blue is yellow below 6,0. So the pH is between 4,4 and 6,0." : "Bromothymol blue is blue above 7,6 and phenolphthalein is colourless below 8,3. So the pH is between 7,6 and 8,3.",
                Slips =
                {
                    new Slip { Option = 1, Code = sour ? "methyl-orange-range" : "bromothymol-range", Help = sour ? "What colour does methyl orange have at this pH?" : "What colour does bromothymol blue have at this pH?" },
                    new Slip { Option = 2, Code = sour ? "bromothymol-range" : "phenolphthalein-range", Help = sour ? "What colour does bromothymol blue have at this pH?" : "What colour does phenolphthalein have at this pH?" },
                    new Slip { Option = 3, Code = "one-indicator-only", Help = "One of the three colours fits, but check the other two as well." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Auto-ionisation of water", Marks = 2, Ask = "2H<sub>2</sub>O(l) ⇌ H<sub>3</sub>O<sup>+</sup>(aq) + OH<sup>−</sup>(aq). What is this reaction called, and what happens to [OH<sup>−</sup>] in water at 25 °C when an acid is added?",
                Options = new[] { "Auto-ionisation; [OH<sup>−</sup>] decreases", "Auto-ionisation; [OH<sup>−</sup>] stays the same", "Auto-ionisation; [OH<sup>−</sup>] becomes zero", "Hydrolysis; [OH<sup>−</sup>] decreases" }, Right = 0,
                Why = "Water reacts with itself: that is auto-ionisation. K<sub>w</sub> = [H₃O⁺][OH⁻] stays 1 × 10⁻¹⁴, so more H₃O⁺ means less OH⁻. It never becomes zero.",
                Slips =
                {
                    new Slip { Option = 1, Code = "kw-ignored", Help = "The product [H₃O⁺][OH⁻] must stay the same. What happens to one if the other increases?" }, new Slip { Option = 2, Code = "no-hydroxide-in-acid", Help = "If [OH⁻] were zero, what would the product [H₃O⁺][OH⁻] be?" },
                    new Slip { Option = 3, Code = "auto-is-hydrolysis", Help = "Hydrolysis is the reaction of a salt with water. Here water reacts with itself." }
                }
            });
            double acid = new[] { 0.02, 0.03, 0.05 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "pH of a diluted strong acid", Marks = 3, Within = 0, WithinAmount = 0.02, Ask = $"25 cm³ of nitric acid, HNO<sub>3</sub>, with a concentration of {Num(acid)} mol·dm⁻³ is diluted to 250 cm³. Calculate the new pH.",
                Answer = () => -Math.Log10(acid / 10),
                Slips =
                {
                    new Slip { Code = "forgot-dilution", Value = () => -Math.Log10(acid), Help = "That is the pH before the water was added. Find the new concentration first." }, new Slip { Code = "dilution-wrong-way", Value = () => -Math.Log10(acid) - 1, Help = "Water makes the acid less concentrated. Must the pH increase or decrease?" },
                    new Slip { Code = "nine-times", Value = () => -Math.Log10(acid / 9), Help = "The total volume is 250 cm³. How many times larger than 25 cm³ is that?" }
                },
                Working = () => new[] { $"The volume is ten times larger, so c = {Num(acid)} ÷ 10 = {Num(acid / 10, 3)} mol·dm⁻³", $"HNO₃ is a strong monoprotic acid, so [H₃O⁺] = {Num(acid / 10, 3)} mol·dm⁻³", $"pH = −log[H₃O⁺] = −log({Num(acid / 10, 3)}) = {Redox.Fixed(-Math.Log10(acid / 10), 2)}" }
            });
            double b = new[] { 0.002, 0.004, 0.02, 0.04 }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "pH of a strong base", Marks = 3, Within = 0, WithinAmount = 0.02, Ask = $"Calculate the pH of a potassium hydroxide solution, KOH(aq), with a concentration of {Num(b, 3)} mol·dm⁻³ at 25 °C.",
                Answer = () => 14 + Math.Log10(b),
                Slips = { new Slip { Code = "used-hydroxide-in-ph", Value = () => -Math.Log10(b), Help = "KOH is a strong base, so this concentration is [OH⁻]. The equation for pH needs [H₃O⁺]. Use Kw." } },
                Working = () => new[] { $"KOH is a strong base, so [OH⁻] = {Num(b, 3)} mol·dm⁻³", "K<sub>w</sub> = [H₃O⁺][OH⁻] = 1 × 10⁻¹⁴", $"[H₃O⁺] = 1 × 10⁻¹⁴ ÷ {Num(b, 3)} = {ElectrochemText.Sci(1e-14 / b)} mol·dm⁻³", $"pH = −log({ElectrochemText.Sci(1e-14 / b)}) = {Redox.Fixed(14 + Math.Log10(b), 2)}" }
            });
            Questions.Add(new Question
            {
                Concept = "Ka and Kb", Marks = 3, Ask = "At 25 °C K<sub>a</sub> is 1,8 × 10⁻⁴ for methanoic acid and 1,8 × 10⁻⁵ for ethanoic acid. K<sub>b</sub> is 4,4 × 10⁻⁴ for methylamine and 1,8 × 10⁻⁵ for ammonia. Choose all the statements that are right.",
                Options = new[] { "Methanoic acid is a stronger acid than ethanoic acid", "Ammonia is a weaker base than methylamine", "K<sub>a</sub> of ethanoic acid stays the same when water is added", "A concentrated solution of ethanoic acid is a stronger acid than a dilute solution of methanoic acid", "K<sub>a</sub> of methanoic acid becomes larger when more of the acid is dissolved" },
                Rights = new[] { 0, 1, 2 }, Why = "A larger K<sub>a</sub> or K<sub>b</sub> means a stronger acid or base, whatever the concentration is. Only the temperature changes K<sub>a</sub> and K<sub>b</sub>.",
                Slips = { new Slip { Option = 3, Code = "strength-is-concentration", Help = "Concentrated is not the same as strong. Compare the two Ka values." }, new Slip { Option = 4, Code = "ka-depends-on-concentration", Help = "Go back to part 3. Change the concentration and look at Ka." } }
            });
        }
    }
}
