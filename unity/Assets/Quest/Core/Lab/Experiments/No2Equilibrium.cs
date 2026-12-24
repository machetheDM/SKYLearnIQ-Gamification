using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>
    /// 2NO₂ (brown) ⇌ N₂O₄ (colourless), ΔH = −57 kJ·mol⁻¹, with the real equilibrium constant.
    /// Kp for N₂O₄ → 2NO₂ is 0,148 atm at 298 K. The gas starts at about half an atmosphere.
    /// </summary>
    public class No2Equilibrium : Experiment
    {
        const double Atoms = 0.0324, FullVolume = 60;    // [NO₂] + 2[N₂O₄] in mol·dm⁻³, and the syringe's first volume in cm³
        double no2, warm = 25, volume = FullVolume, peak, clock, since = 99, move = 1; int place, from;
        double tubeNo2; bool pending;
        readonly List<(double t, double v)> trace = new List<(double, double)>();
        LabChoice mode, bath; LabSlider plunger;
        Prop tube, same, rack, syringe, lamp; Shape gas; Sign meterText, squeeze;
        readonly List<Prop> tubeProps = new List<Prop>(), syringeProps = new List<Prop>();
        double syringeNo2;

        public override string Id => "equilibrium-no2";
        public override string Title => "Brown gas in balance: nitrogen dioxide";
        public override string Topic => "Chemical equilibrium";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See how temperature and pressure shift the equilibrium between brown NO₂ and colourless N₂O₄.";
        public override string[] Method => new[]
        {
            "Temperature: put the sealed tube in hot water and in ice water. Wait until the colour is steady and record it.",
            "Pressure: choose the syringe. Push the plunger in and watch the colour closely from the first moment.",
            "Read the colour meter just after the change and again when it is steady. The graph helps you.",
            "Record at least two rows for each part."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "Temperature, or volume (pressure) of the gas"), ("Dependent", "Strength of the brown colour"), ("Controlled", "The amount of gas, because the tube and the syringe are sealed") };
        public override string[] Safety => new[] { "Nitrogen dioxide is very poisonous. It must stay sealed, or be used only in a fume cupboard.", "Wear goggles: a sealed tube can break when it is heated." };
        public override string Model => "The colour comes from the real equilibrium constant at each temperature. Real NO₂ reacts in far less than a second, so this lab slows the second step down to let you see it. The syringe stays at 25 °C. A real one warms up a little when you push it quickly.";
        public override string[] DataSheet => new[] { "2NO₂(g) ⇌ N₂O₄(g)", "NO₂ is brown, N₂O₄ is colourless", "The colour meter's reading is directly proportional to [NO₂]", "K<sub>c</sub> = [products] / [reactants], each to the power of its coefficient" };

        /// <summary>Kc = [N₂O₄]/[NO₂]² at a temperature in °C.</summary>
        public static double Kc(double celsius) { double t = celsius + 273; return 0.08206 * t / (0.148 * Boost(57.2, t, 298)); }
        static double Balance(double atoms, double celsius) { double k = 2 * Kc(celsius); return (Math.Sqrt(1 + 4 * k * atoms) - 1) / (2 * k); }

        bool Pressure => mode.Index == 1;
        double Strength => no2 * 1000;
        double Bath => place == 1 ? 80 : place == 2 ? 0 : 25;
        static readonly V3 HotAt = new V3(1.05, 0.3, 0), IceAt = new V3(2.3, 0, 0);

        protected override void Build()
        {
            rack = Scene.Add("BoilingRack", -1.05, 0, 0);
            foreach (var (n, text) in new[] { (1, "25 °C"), (3, "Test") }) Scene.Display(rack, "Label" + n, 0.12).Text = text;
            same = Scene.Add("GasTube"); same.At = rack.Anchor("Tube1") + V3.Up * 0.01;
            tube = Scene.Add("GasTube"); tube.Tap = "bath";
            var plate = Scene.Add("HotPlate", HotAt.X, 0, HotAt.Z); plate["Plate"].Glow = 0.8; plate["Plate"].Colour = "D4472A"; Scene.Display(plate, "Display", 0.12, "FDBA74").Text = "80 °C";
            var hot = Scene.Add("Beaker", HotAt.X, HotAt.Y, HotAt.Z); hot.Liquid.Volume = 230; hot.Liquid.Alpha = 0.12;
            var cold = Scene.Add("Beaker", IceAt.X, IceAt.Y, IceAt.Z); cold.Liquid.Volume = 230; cold.Liquid.Alpha = 0.14; cold.Liquid.Colour = "CDE8F7";
            var lumps = Scene.Add("Ice", IceAt.X, 0.62, IceAt.Z);
            var back = Scene.Add("Tile", HotAt.X, 0.75, 0.62); back.Turn = new V3(-90, 0, 0); back.Scale = 0.98; var back2 = Scene.Add("Tile", IceAt.X, 0.66, 0.62); back2.Turn = new V3(-90, 0, 0); back2.Scale = 0.92;
            tubeProps.AddRange(new[] { back, back2, rack, same, tube, plate, hot, cold, lumps });
            var stand = Scene.Add("SyringeStand", 1.1, 0, 0); syringe = Scene.Add("GasSyringe", 0, 1.75, 0); syringe.Tap = "volume";
            var cap = Scene.Add("SyringeCap"); cap.At = syringe.Anchor("Nozzle");
            var card = Scene.Add("Tile", 0, 1.75, 0.45); card.Turn = new V3(-90, 0, 0); card.Scale = 1.4;
            syringeProps.AddRange(new[] { stand, syringe, cap, card });
            gas = Scene.Shape("A8480F"); gas.Parent = syringe; gas.At = new V3(-0.86, 0, 0);
            foreach (int v in new[] { 0, 20, 40, 60, 80, 100 }) Scene.Signs.Add(new Sign { Id = "scale" + v, Parent = syringe, Text = v.ToString(), Size = 0.13, At = new V3(-0.75 + v * 0.016, 0.26, -0.17) });
            lamp = Scene.Add("Meter", -2.85, 0, 0); lamp.Scale = 0.85; meterText = Scene.Display(lamp, "Display", 0.26);
            squeeze = Scene.Label("Colour meter", -2.85, 1.45, 0, 0.16);

            mode = Choice("mode", "What do you want to change?", new[] { "Temperature", "Pressure" }, () => { trace.Clear(); clock = 0; pending = false; since = 99; Aim2(); Message = Pressure ? "The syringe is sealed. Push the plunger in and watch the colour." : "Put the sealed tube in hot water or in ice water."; });
            bath = Choice("bath", "Put the test tube in", new[] { "Rack (25 °C)", "Hot water (80 °C)", "Ice water (0 °C)" }, () => { from = place; place = bath.Index; move = 0; since = 0; pending = true; peak = 0; Message = "Watch the colour until it is steady."; });
            bath.Visible = () => !Pressure; bath.Enabled = () => move >= 1;
            plunger = Slider("volume", "Volume of the gas", 30, 90, 10, FullVolume, "cm³", Push); plunger.Visible = () => Pressure;
            Read("Colour meter", () => Fix(Strength, 1));
            Read("Gas", () => Pressure ? $"{Num(volume, 0)} cm³" : $"{Num(warm, 0)} °C");
            Table.Columns = new[] { new Column("Test"), new Column("Temperature", "°C", 0), new Column("Volume"), new Column("Colour just after"), new Column("Colour when steady", "", 1) };
            Table.Needed = 4; Table.MaxRows = 10;
            tubeNo2 = Balance(Atoms, 25); syringeNo2 = Balance(Atoms, 25);
            Message = "Put the sealed tube in hot water or in ice water, and watch the colour.";
            Aim2(); Ask();
        }

        void Aim2()
        {
            foreach (var p in tubeProps) p.Visible = !Pressure; foreach (var p in syringeProps) p.Visible = Pressure;
            foreach (var s in Scene.Signs) if (s.Parent != null && s.Parent != lamp) s.Visible = s.Parent.Visible;
            gas.Visible = Pressure;
            if (Pressure) Scene.Look(-0.35, 1.25, 0, 8.2, 0, 9); else Scene.Look(-0.25, 0.85, 0, 8.4, 0, 12);
        }

        void Push()
        {
            // The amounts stay the same at the first moment, so both concentrations jump with the volume.
            syringeNo2 *= volume / plunger.Value; volume = plunger.Value; no2 = syringeNo2; peak = no2; since = 0; pending = true;
            trace.Add((clock, Strength));
            Message = "Watch the colour until it is steady.";
        }

        protected override void Tick(double dt)
        {
            clock += dt; since += dt;
            move = Math.Min(1, move + dt / 1.6);
            V3 Spot(int where) => where == 0 ? rack.Anchor("Tube3") + V3.Up * 0.01 : (where == 1 ? HotAt : IceAt) + V3.Up * 0.06;
            tube.At = from == place ? Spot(place) : Carry(Spot(from), Spot(place), move, 1.6);
            if (move >= 0.8 || from == place) warm = Ease(warm, Bath, 0.9, dt);
            tubeNo2 = Ease(tubeNo2, Balance(Atoms, warm), 2.5, dt);
            // Slowed down on purpose: see Model.
            if (since > 0.6) syringeNo2 = Ease(syringeNo2, Balance(Atoms * FullVolume / volume, 25), 0.9, dt);
            no2 = Pressure ? syringeNo2 : tubeNo2;
            if (trace.Count == 0 || clock - trace[trace.Count - 1].t > 0.12) trace.Add((clock, Strength));
            trace.RemoveAll(p => p.t < clock - 24);

            Paint(same.Liquid, Balance(Atoms, 25)); Paint(tube.Liquid, tubeNo2);
            same.Liquid.Volume = same.Model.Capacity; tube.Liquid.Volume = tube.Model.Capacity;
            double x = volume * 0.016; syringe["Plunger"].Move = new V3(Ease(syringe["Plunger"].Move.X, x, 25, dt == 0 ? 9 : dt), 0, 0);
            gas.Rod(0.152, syringe["Plunger"].Move.X + 0.01); gas.Alpha = 0.1 + 0.85 * Shade(syringeNo2); gas.Colour = Brown(syringeNo2);
            meterText.Text = Fix(Strength, 1);
        }
        static double Shade(double c) => 1 - Math.Exp(-60 * c);
        static void Paint(Liquid l, double c) { l.Colour = Brown(c); l.Alpha = 0.1 + 0.85 * Shade(c); }
        static string Brown(double c) => Mix("E09A45", "7A2A06", Shade(c));

        bool Steady => Pressure ? since > 5.5 : since > 6 && Math.Abs(warm - Bath) < 0.8;

        protected override Cell[] Measure()
        {
            if (!pending) { Message = Pressure ? "Move the plunger first." : "Move the tube first."; return null; }
            if (!Steady) { Message = "Wait until the colour is steady."; return null; }
            pending = false; Message = "Recorded. Make another change.";
            double Meter(double c) => Math.Round(c * 1000 + Wobble(0.08), 1);
            return Pressure ? new Cell[] { "Pressure", 25, Num(volume) + " cm³", Fix(Meter(peak), 1), Meter(no2) }
                : new Cell[] { "Temperature", Bath, "Sealed tube", "–", Meter(no2) };
        }

        public override Graph Graph()
        {
            if (trace.Count < 2) return null;
            double end = Math.Max(24, clock);
            var g = new Graph { Title = "Colour meter against time", X = "Time (s)", Y = "Colour (proportional to [NO₂])", MinX = end - 24, MaxX = end, MinY = 0, MaxY = Math.Max(30, Math.Ceiling(trace.Max(p => p.v) / 5) * 5) };
            var s = new Series { Colour = "A8480F", Line = true }; s.Points.AddRange(trace); g.Series.Add(s);
            return g;
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Heat of reaction", Marks = 2, Ask = "Use your results for the sealed tube. What do they show about the forward reaction, 2NO₂ → N₂O₄?",
                Options = new[] { "It is exothermic", "It is endothermic", "It neither gives out nor takes in heat" },
                Right = 0, Why = "The tube is darker in hot water, so heating favours the reverse reaction. Heating favours the endothermic direction, so the forward reaction is exothermic.",
                Slips = { new Slip { Option = 1, Code = "heat-direction", Help = "Was there more brown NO₂ or less in hot water? Which reaction makes NO₂?" }, new Slip { Option = 2, Code = "no-effect", Help = "Then temperature would not change the colour. Look at your table." } }
            });
            Questions.Add(new Question
            {
                Concept = "At the moment of pushing", Marks = 2, Ask = "Why does the gas become darker at the moment when you push the plunger in?",
                Options = new[] { "The same molecules are in a smaller volume, so the concentration of NO₂ is larger", "The forward reaction makes more NO₂", "Pushing heats the gas, so more NO₂ forms" },
                Right = 0, Why = "Before any shift, the number of NO₂ molecules is the same but the volume is smaller. c = n/V, so the colour is stronger.",
                Slips = { new Slip { Option = 1, Code = "shift-first", Help = "The forward reaction uses up NO₂. What changes at once, before the equilibrium shifts?" }, new Slip { Option = 2, Code = "heating-effect", Help = "This syringe stays at 25 °C. Think of c = n/V." } }
            });
            Questions.Add(new Question
            {
                Concept = "Pressure and equilibrium", Marks = 2, Ask = "Why does the colour then become slightly lighter?",
                Options = new[] { "The forward reaction is favoured, because it makes fewer moles of gas", "The reverse reaction is favoured, because it makes more moles of gas", "Some of the gas leaks out" },
                Right = 0, Why = "Higher pressure favours the side with fewer moles of gas: 2 mol of NO₂ become 1 mol of N₂O₄. The colour stays darker than at the start, because the shift only partly cancels the change.",
                Slips = { new Slip { Option = 1, Code = "pressure-direction", Help = "A lighter colour means less NO₂. Which reaction uses up NO₂?" }, new Slip { Option = 2, Code = "leak", Help = "The syringe is sealed. Compare the number of moles of gas on the two sides." } }
            });
            double a = 0.01 * Random.Next(2, 6), b = 0.05 * Random.Next(3, 8);
            Questions.Add(new Question
            {
                Concept = "Calculating Kc", Marks = 3, Within = 0.03, Ask = $"At another temperature, a container at equilibrium holds {Num(a)} mol·dm⁻³ of NO₂ and {Num(b)} mol·dm⁻³ of N₂O₄. Calculate K<sub>c</sub> for 2NO₂ ⇌ N₂O₄.",
                Answer = () => b / (a * a),
                Slips =
                {
                    new Slip { Code = "no-power", Value = () => b / a, Help = "The coefficient of NO₂ is 2. Use it as a power." },
                    new Slip { Code = "kc-upside-down", Value = () => a * a / b, Help = "Products go at the top of the expression." },
                    new Slip { Code = "times-two", Value = () => b / (2 * a), Help = "The coefficient becomes a power, not a factor." }
                },
                Working = () => new[] { "K<sub>c</sub> = [N₂O₄] / [NO₂]²", $"= {Num(b)} ÷ ({Num(a)})²", $"= {Num(b / (a * a), 1)}" }
            });
            Questions.Add(new Question
            {
                Concept = "Kc and pressure", Marks = 2, Ask = "The gas is squeezed to half its volume at constant temperature. What happens to K<sub>c</sub>?",
                Options = new[] { "It stays the same", "It doubles", "It increases, because more N₂O₄ forms" },
                Right = 0, Why = "Only temperature changes K<sub>c</sub>. The concentrations change, but [N₂O₄]/[NO₂]² returns to the same value.",
                Slips = { new Slip { Option = 1, Code = "kc-with-pressure", Help = "Which one factor can change K<sub>c</sub>?" }, new Slip { Option = 2, Code = "kc-with-pressure", Help = "Which one factor can change K<sub>c</sub>?" } }
            });
        }
    }
}
