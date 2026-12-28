using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Two topics that the papers of 2026 asked in a new way (docs/exam-scenarios/acids-subquestions.md): an indicator explained
    /// as an equilibrium, HIn ⇌ In⁻ + H₃O⁺, with Le Chatelier's principle; and K<sub>w</sub> rising with temperature, so that pure
    /// water has a pH below 7 when it is hot and is still neutral. A third part chooses an indicator from a table of ranges.
    /// </summary>
    public class IndicatorsKw : AcidsExperiment
    {
        public static readonly (string name, string acidColour, string baseColour, string acidHex, string baseHex, double pka, double low, double high)[] Indicators =
        {
            ("Phenolphthalein", "colourless", "pink", "F8FAFC", "EC4899", 9.3, 8.3, 10.0),
            ("Methyl orange", "red", "yellow", "DC2626", "FACC15", 3.7, 3.1, 4.4),
            ("Bromothymol blue", "yellow", "blue", "FDE047", "2563EB", 7.1, 6.0, 7.6)
        };
        /// <summary>K<sub>w</sub> of pure water, rounded.</summary>
        public static readonly (double t, double kw)[] Water = { (10, 2.9e-15), (20, 6.8e-15), (25, 1.0e-14), (30, 1.5e-14), (40, 2.9e-14), (50, 5.5e-14), (60, 9.6e-14) };
        public static readonly (string pair, double equivalence, int best, string why)[] Titrations =
        {
            ("CH₃COOH and NaOH", 8.7, 0, "The salt CH₃COONa is basic, so the equivalence point is above 7."),
            ("Na₂CO₃ and HCl", 3.9, 1, "At the second equivalence point the flask holds dissolved CO₂, H₂CO₃, so the pH is well below 7."),
            ("HCl and NaOH", 7.0, 2, "The salt NaCl is neutral, so the equivalence point is at 7."),
            ("(COOH)₂ and KOH", 8.4, 0, "The salt K₂C₂O₄ is basic, so the equivalence point is above 7.")
        };

        LabChoice part, ind, temp; double ph; int drops;
        Prop flask, dropper, beaker, plate, thermometer, meter; Sign display, eq, ratio, kwBoard, tableBoard; Shape hinBar, inBar;
        public double Ph => ph;
        public double Fraction => 1 / (1 + Math.Pow(10, Indicators[ind.Index].pka - ph));
        public double Kw => Water[temp.Index].kw;
        public double WaterPh => -Math.Log10(Math.Sqrt(Kw));

        public override string Id => "indicators-kw";
        public override string Title => "Indicators as equilibria, and Kw when water warms";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Explain the colour change of an indicator with Le Chatelier's principle, choose an indicator for a titration, and see how K<sub>w</sub> and the pH of pure water change with temperature.";
        public override string[] Method => new[]
        {
            "Part 1: choose an indicator. Add acid or base a drop at a time, and watch the two colours of HIn and In⁻ on the board.",
            "Part 2: warm the water and read K<sub>w</sub>, [H₃O⁺] and the pH. Is hot water acidic?",
            "Part 3: compare the pH at the equivalence point of each titration with the range of each indicator."
        };
        public override string[] Safety => new[] { "Wear goggles. Hot water and hot plates burn: let them cool before you touch them." };
        public override string Model => "Each drop moves the pH by half a unit, much more than a real drop would. The K<sub>w</sub> values are rounded. The pH at the equivalence points is for about 0,1 mol·dm⁻³ solutions.";
        public override string[] DataSheet => Indicators.Select(i => $"{i.name}: pH {Num(i.low, 1)} to {Num(i.high, 1)}, {i.acidColour} to {i.baseColour}").Concat(new[] { "K<sub>w</sub> = [H₃O⁺][OH⁻]" }).ToArray();

        protected override void Build()
        {
            Scene.Look(0, 2.5, 0, 11, 0, 5);
            flask = Scene.Add("Flask", -0.6, 0, 0); flask.Liquid.Volume = 40; flask.Liquid.Alpha = 0.75; flask.Tap = "base";
            dropper = Scene.Add("DropPipette", 0.5, 0.08, -0.5); dropper.Turn = new V3(0, 0, -90);
            eq = Scene.Label("", 0, 4.2, 0.9, 0.3, "0F172A"); eq.Pixels = 18;
            ratio = Scene.Label("", 0, 2.55, 0.9, 0.15, "334155"); ratio.Pixels = 12;
            hinBar = Scene.Shape("DC2626", 1, true).Panel(1, 0.35); inBar = Scene.Shape("2563EB", 1, true).Panel(1, 0.35);
            plate = Scene.Add("HotPlate", 0.2, 0, 0); beaker = Scene.Add("Beaker", 0.2, 0.18, 0); beaker.Liquid.Volume = 70; beaker.Liquid.Colour = "DCEBF5"; beaker.Liquid.Alpha = 0.5;
            thermometer = Scene.Add("Thermometer", 0.27, 0.3, 0.05); thermometer.Turn = new V3(0, 0, -4);
            meter = Scene.Add("PhMeter", 1.7, 0, -0.4, 4); display = Scene.Display(meter, "Display", 0.26);
            kwBoard = Scene.Label("", 0, 3.6, 0.9, 0.2, "0F172A"); kwBoard.Pixels = 14;
            tableBoard = Scene.Label("", 0, 3.2, 0.9, 0.22, "0F172A"); tableBoard.Pixels = 15;

            part = Choice("part", "Part", new[] { "1 The indicator equilibrium", "2 Kw and temperature", "3 Choose an indicator" }, Fresh);
            ind = Choice("indicator", "Indicator", Indicators.Select(i => i.name).ToArray(), Fresh); ind.Visible = () => part.Index == 0;
            var acid = Button("acid", "Add a drop of acid", () => Drop(-0.5)); acid.Visible = () => part.Index == 0; acid.Enabled = () => ph > 1.5;
            var bas = Button("base", "Add a drop of base", () => Drop(0.5), true); bas.Visible = () => part.Index == 0; bas.Enabled = () => ph < 13;
            temp = Choice("temp", "Temperature of the water", Water.Select(w => Num(w.t, 0) + " °C").ToArray(), Fresh); temp.Index = 2; temp.Visible = () => part.Index == 1;
            Read("pH", () => part.Index == 0 ? Num(ph, 1) : part.Index == 1 ? Num(WaterPh, 2) : "–");
            Read("Kw", () => part.Index == 1 ? ElectrochemText.Sci(Kw, 1) : "–");
            Fresh();
            Ask();
        }

        void Fresh()
        {
            int p = part.Index; var i = Indicators[ind.Index];
            flask.Visible = dropper.Visible = hinBar.Visible = inBar.Visible = ratio.Visible = p == 0; eq.Visible = p < 2;
            plate.Visible = beaker.Visible = thermometer.Visible = meter.Visible = display.Visible = kwBoard.Visible = p == 1; tableBoard.Visible = p == 2;
            if (p == 0) { ph = Math.Round(i.pka - 2.5); drops = 0; hinBar.Colour = i.acidHex; inBar.Colour = i.baseHex; eq.Text = $"HIn ({i.acidColour}) + H₂O ⇌ In⁻ ({i.baseColour}) + H₃O⁺"; Board(); Message = $"{i.name} in an acid: most of it is HIn, so it is {i.acidColour}. Add base a drop at a time."; }
            else if (p == 1)
            {
                eq.Text = "2H₂O(ℓ) ⇌ H₃O⁺(aq) + OH⁻(aq)"; double h = Math.Sqrt(Kw);
                kwBoard.Text = $"At {Num(Water[temp.Index].t, 0)} °C: Kw = {ElectrochemText.Sci(Kw, 1)}\n[H₃O⁺] = [OH⁻] = √Kw = {ElectrochemText.Sci(h, 2)} mol·dm⁻³\npH = {Num(WaterPh, 2)}: still neutral, because [H₃O⁺] = [OH⁻]";
                display.Text = Num(WaterPh, 2); beaker.Liquid.Colour = Water[temp.Index].t > 30 ? "D4E6F3" : "DCEBF5";
                Message = Water[temp.Index].t > 25 ? "Kw is larger when the water is warmer: the forward reaction is endothermic, so heating shifts it to the right. The pH drops below 7, but the water stays neutral." : Water[temp.Index].t < 25 ? "Below 25 °C, Kw is smaller and the pH of pure water is above 7. The water is still neutral." : "At 25 °C, Kw = 1 × 10⁻¹⁴ and the pH of pure water is 7.";
            }
            else
            {
                tableBoard.Text = "Indicator: range\n" + string.Join("\n", Indicators.Select(x => $"{x.name}: pH {Num(x.low, 1)} to {Num(x.high, 1)}")) + "\n\nTitration: pH at the equivalence point\n" + string.Join("\n", Titrations.Select(t => $"{t.pair}: {Num(t.equivalence, 1)}"));
                Message = "Choose the indicator whose range includes the pH at the equivalence point.";
            }
        }

        void Drop(double step)
        {
            if (Busy) return;
            var i = Indicators[ind.Index]; double before = Fraction; drops++;
            Carry(0.3, dropper, flask.Anchor("Mouth") + new V3(0, 0.4, 0), V3.Zero);
            Then(() => { ph = Math.Max(1, Math.Min(13.5, ph + step)); Board(); });
            Carry(0.3, dropper, new V3(0.5, 0.08, -0.5), new V3(0, 0, -90));
            Then(() =>
            {
                Message = step > 0
                    ? $"OH⁻ reacts with H₃O⁺, so [H₃O⁺] drops. The equilibrium shifts to the right to make more H₃O⁺, and more In⁻ forms: {Num(100 * Fraction, 0)} % In⁻ ({i.baseColour})."
                    : $"H₃O⁺ is added, so the equilibrium shifts to the left to use some of it up, and more HIn forms: {Num(100 * (1 - Fraction), 0)} % HIn ({i.acidColour}).";
            });
        }

        void Board()
        {
            var i = Indicators[ind.Index]; double f = Fraction, w = 3.6;
            hinBar.Scale = new V3(Math.Max(0.001, w * (1 - f)), 1, 1); hinBar.At = new V3(-1.8 + w * (1 - f) / 2, 3.35, 0.9);
            inBar.Scale = new V3(Math.Max(0.001, w * f), 1, 1); inBar.At = new V3(-1.8 + w * (1 - f) + w * f / 2, 3.35, 0.9);
            ratio.Text = $"HIn {Num(100 * (1 - f), 0)} %   |   In⁻ {Num(100 * f, 0)} %   (pH {Num(ph, 1)})";
            flask.Liquid.Colour = AcidBase.Blend(i.acidHex, i.baseHex, f);
        }

        protected override void Tick(double dt) => StepMoves(dt);

        void Ask()
        {
            var i1 = Indicators[Random.Next(Indicators.Length)];
            Questions.Add(new Question
            {
                Concept = "The colour as base is added", Marks = 1, Show = () => { part.Index = 0; ind.Index = Array.IndexOf(Indicators, i1); Fresh(); },
                Ask = $"An acid in a flask has a few drops of {i1.name.ToLowerInvariant()}. A base is added from a burette until it is in excess. How does the colour change?",
                Options = new[] { $"From {i1.acidColour} to {i1.baseColour}", $"From {i1.baseColour} to {i1.acidColour}", $"It stays {i1.acidColour}" }, Right = 0,
                Why = $"{i1.name} is {i1.acidColour} as HIn in acid and {i1.baseColour} as In⁻ in base."
            });

            var i2 = Indicators[Random.Next(Indicators.Length)];
            Questions.Add(new Question
            {
                Concept = "Le Chatelier and the indicator", Marks = 3, Show = () => { part.Index = 0; ind.Index = Array.IndexOf(Indicators, i2); Fresh(); },
                Ask = $"{i2.name}: HIn ({i2.acidColour}) + H₂O ⇌ In⁻ ({i2.baseColour}) + H₃O⁺. Use Le Chatelier's principle to explain why the colour changes when a base is added.",
                Options = new[] { $"OH⁻ reacts with H₃O⁺, so [H₃O⁺] decreases. The forward reaction is favoured, [In⁻] increases, and the colour becomes {i2.baseColour}.", $"OH⁻ adds to the products, so the reverse reaction is favoured and the colour becomes {i2.acidColour}.", $"The base reacts with HIn directly, so the equilibrium no longer exists and the colour becomes {i2.baseColour}." }, Right = 0,
                Why = "Removing a product (H₃O⁺) makes the system make more of it: the equilibrium shifts to the right, towards In⁻.",
                Slips = { new Slip { Option = 1, Code = "oh-as-product", Help = "OH⁻ is not in the equation. It removes H₃O⁺, a product." } }
            });

            Questions.Add(new Question
            {
                Concept = "Kw rises with temperature", Marks = 2, Show = () => { part.Index = 1; temp.Index = 5; Fresh(); },
                Ask = "Kw is 1,0 × 10⁻¹⁴ at 25 °C and 5,5 × 10⁻¹⁴ at 50 °C. Is the ionisation of water exothermic or endothermic?",
                Options = new[] { "Endothermic: a higher temperature favours the forward reaction, so Kw increases", "Exothermic: a higher temperature favours the forward reaction, so Kw increases", "Endothermic: water needs heat to boil" }, Right = 0,
                Why = "A rise in temperature favours the endothermic reaction. More ions form at 50 °C, so the forward reaction is the endothermic one.",
                Slips = { new Slip { Option = 1, Code = "exo-endo", Help = "Heating favours the reaction that takes in heat: the endothermic one." } }
            });

            int t4 = new[] { 0, 1, 4, 5, 6 }[Random.Next(5)]; var w4 = Water[t4]; double h4 = Math.Sqrt(w4.kw);
            Questions.Add(new Question
            {
                Concept = "[H₃O⁺] in pure water", Marks = 2, Unit = "mol·dm⁻³", Within = 0.02, Show = () => { part.Index = 1; temp.Index = t4; Fresh(); },
                Ask = $"At {Num(w4.t, 0)} °C, Kw = {ElectrochemText.Sci(w4.kw, 1)}. Calculate [H₃O⁺] in pure water at this temperature.",
                Answer = () => h4,
                Slips = { new Slip { Code = "kw-for-h", Value = () => w4.kw, Help = "Kw = [H₃O⁺][OH⁻], and in pure water the two are equal: [H₃O⁺] = √Kw." }, new Slip { Code = "half", Value = () => w4.kw / 2, Help = "Equal concentrations multiply to Kw, so take the square root, not half." } },
                Working = () => new[] { "In pure water [H₃O⁺] = [OH⁻], so [H₃O⁺]² = Kw", $"[H₃O⁺] = √({ElectrochemText.Sci(w4.kw, 1)}) = {ElectrochemText.Sci(h4, 2)} mol·dm⁻³" }
            });
            Questions.Add(new Question
            {
                Concept = "The pH of pure water", Marks = 2, Unit = "", WithinAmount = 0.02, Show = () => { part.Index = 1; temp.Index = t4; Fresh(); },
                Ask = $"Use your [H₃O⁺] at {Num(w4.t, 0)} °C. Calculate the pH of pure water at this temperature.",
                Answer = () => -Math.Log10(h4),
                Slips = { new Slip { Code = "kw-for-h", Value = () => -Math.Log10(w4.kw), Help = "Take −log of [H₃O⁺], not of Kw." } },
                Working = () => new[] { $"pH = −log({ElectrochemText.Sci(h4, 2)})", $"= {Num(-Math.Log10(h4), 2)}" }
            });
            Questions.Add(new Question
            {
                Concept = "Is hot water acidic", Marks = 2, Show = () => { part.Index = 1; temp.Index = 6; Fresh(); },
                Ask = "Pure water at 60 °C has a pH of about 6,5. Is it acidic, neutral or basic?",
                Options = new[] { "Neutral: [H₃O⁺] is still equal to [OH⁻]", "Acidic: its pH is below 7", "Basic: Kw is larger" }, Right = 0,
                Why = "Neutral means [H₃O⁺] = [OH⁻]. pH 7 is neutral only at 25 °C.",
                Slips = { new Slip { Option = 1, Code = "seven-neutral", Help = "pH 7 is neutral only at 25 °C. Compare [H₃O⁺] with [OH⁻] instead." } }
            });

            int t7 = Random.Next(Titrations.Length); var tt = Titrations[t7];
            Questions.Add(new Question
            {
                Concept = "Choose an indicator from the table", Marks = 2, Show = () => { part.Index = 2; Fresh(); },
                Ask = $"Use the table on the board. Which indicator is the best for the titration of {tt.pair}, and why?",
                Options = Indicators.Select(x => $"{x.name}: its range, pH {Num(x.low, 1)} to {Num(x.high, 1)}, " + (tt.equivalence >= x.low && tt.equivalence <= x.high ? "includes" : "is near") + $" the pH at the equivalence point, {Num(tt.equivalence, 1)}").ToArray(), Right = tt.best,
                Why = tt.why + $" {Indicators[tt.best].name} changes colour between pH {Num(Indicators[tt.best].low, 1)} and {Num(Indicators[tt.best].high, 1)}."
            });
        }
    }
}
