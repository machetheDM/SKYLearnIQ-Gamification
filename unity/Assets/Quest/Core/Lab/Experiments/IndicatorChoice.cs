using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Titration curves from a pH meter for three pairs of acid and base. The learner chooses the indicator whose range
    /// lies on the steep part of the curve.
    /// </summary>
    public class IndicatorChoice : BuretteExperiment
    {
        const double AcidVolume = 50, AcidC = 0.1;          // cm³, mol·dm⁻³
        double baseC;                                       // the same for NaOH and NH₃
        double shownPh, clock;
        readonly List<(double v, double ph)> curve = new List<(double, double)>();
        readonly Dictionary<int, List<(double v, double ph)>> earlier = new Dictionary<int, List<(double, double)>>();
        double? starts, ends;
        double logged;              // volume up to which the curve is drawn
        bool recorded;

        Prop beaker, stirrer; Sign display; LabChoice pair, indicator;
        static readonly string[] pairs = { "HCl + NaOH", "CH₃COOH + NaOH", "HCl + NH₃" };

        public override string Id => "indicator-choice";
        public override string Title => "Choose the right indicator";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use titration curves to choose an indicator for strong and weak acids and bases.";
        public override string[] Method => new[]
        {
            "Choose an acid and a base, and an indicator.",
            "Open the burette. The pH meter draws the curve. The coloured band shows the range of the indicator.",
            "Watch the beaker. Stop when the colour change is complete, and record.",
            "Do all three pairs, and try more than one indicator."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Volume of base added; the acid and base; the indicator"), ("Dependent", "pH of the mixture; colour of the indicator"),
            ("Controlled", "Volume and concentration of the acid, concentration of the base, temperature")
        };
        public override string[] Safety => new[] { "Sodium hydroxide burns skin and eyes. Wear goggles.", "Ammonia solution gives off a sharp gas. Work in a well-ventilated room." };
        public override string Model => "The pH is calculated from the ionisation constants at 25 °C: K<sub>a</sub> = 1,8 × 10⁻⁵ for ethanoic acid and K<sub>b</sub> = 1,8 × 10⁻⁵ for ammonia. Mixing is instant.";
        public override string[] DataSheet => new[] { "Methyl orange: pH 3,1 to 4,4 (red to yellow)", "Bromothymol blue: pH 6,0 to 7,6 (yellow to blue)", "Phenolphthalein: pH 8,3 to 10,0 (colourless to pink)", "c = n / V" };

        Indicator Used => Indicator.All[indicator.Index];
        protected override V3 Landing => new V3(0, beaker.Surface.Y, 0);

        double PHAt(double v)
        {
            double all = AcidVolume + v, a = AcidC * AcidVolume / all, b = baseC * v / all;
            if (pair.Index == 0) return AcidBase.PH(b, a);
            if (pair.Index == 1) return AcidBase.PH(b, 0, new AcidBase.Weak(a, 0, AcidBase.Ethanoic));
            return AcidBase.PH(0, a, new AcidBase.Weak(b, 1, AcidBase.Ammonium));
        }

        protected override void Build()
        {
            baseC = new[] { 0.18, 0.2, 0.22, 0.25 }[Random.Next(4)];
            BenchView = (new V3(-0.75, 3.05, 0), 13.4, 10, 7); FlaskView = (new V3(-1.0, 1.1, 0), 6.6, 8, 12);
            AddBurette(0, 1.52, "D9E9F5");
            stirrer = Scene.Add("Stirrer", 0, 0.12, -0.05);
            beaker = Scene.Add("BeakerSmall", 0, stirrer.Anchor("Plate").Y, -0.05); beaker.Tap = "indicator";
            stirrer["Flea"].Move = new V3(0, 0.01, 0);
            var meter = Scene.Add("PhMeter", -2.3, 0, -0.2); Face(meter, 1.6, -13.1);
            display = Scene.Display(meter, "Display", 0.22);
            var probe = Scene.Add("PhProbe", -0.13, 0.62, -0.05); probe.Turn = new V3(0, 0, 9);
            Scene.Cable(probe.Anchor("Cable"), meter.Anchor("Socket"), "1F2937", 0.35);
            var arm = Scene.Shape("9AA4AF");
            var top = probe.Place(new V3(0, 1.1, 0));
            arm.Tube(new[] { new V3(0, top.Y, 0.72), new V3(top.X, top.Y, 0.3), top }, 0.028);
            var acid = Scene.Add("Bottle", -3.75, 0, 0.6); Face(acid, 1.6, -13.1); acidName = Scene.Display(acid, "Label", 0.11);
            var alkali = Scene.Add("Bottle", 2.3, 0, 0.3); baseName = Scene.Display(alkali, "Label", 0.13);
            var drops = Scene.Add("Dropper", 1.35, 0, -0.5); dropper = drops; drops.Tap = "indicator";

            pair = Choice("pair", "Acid and base", pairs, () => { Fresh(); Message = pair.Index == 0 ? "A strong acid and a strong base." : pair.Index == 1 ? "A weak acid and a strong base." : "A strong acid and a weak base."; });
            indicator = Choice("indicator", "Indicator", Indicator.All.Select(i => i.Name).ToArray(), () => { Fresh(); Message = $"{Used.Name} is in the beaker."; });
            pair.Visible = indicator.Visible = () => Added == 0;
            AddTap(); AddView("Bench", "Beaker");
            var fresh = Button("fresh", "Start again with fresh acid", () => { Fresh(); Message = "Fresh acid is in the beaker. Choose the pair and the indicator."; }); fresh.Visible = () => Added > 0;
            Read("pH", () => Fixed(shownPh));
            Read("Base added", () => One(Added) + " cm³");
            Table.Columns = new[] { new Column("Acid and base"), new Column("Indicator"), new Column("Colour starts to change", "cm³", 1), new Column("Change complete", "cm³", 1) };
            Table.Needed = 3; Table.MaxRows = 9;
            Fresh();
            Message = "Choose the acid and base and the indicator, then open the burette tap.";
            Ask();
        }
        Sign acidName, baseName; Prop dropper;

        static string Fixed(double ph) { string s = Num(ph, 2); int c = s.IndexOf(','); return c < 0 ? s + ",00" : s.PadRight(c + 3, '0'); }

        void Fresh()
        {
            if (curve.Count > 1) earlier[lastPair] = Longer(curve.ToList(), earlier.TryGetValue(lastPair, out var old) ? old : null);
            lastPair = pair.Index;
            Tap?.Set(0); Level = FirstReading = 0; Added = logged = 0; starts = ends = null; recorded = false;
            curve.Clear(); curve.Add((0, PHAt(0))); shownPh = PHAt(0);
            acidName.Text = (pair.Index == 1 ? "CH₃COOH" : "HCl") + "\n0,1\nmol·dm⁻³"; baseName.Text = (pair.Index == 2 ? "NH₃" : "NaOH") + "\nc = ?";
            dropper["Contents"].Colour = new[] { "E8702A", "D9C222", "F1F5F9" }[indicator.Index];
        }
        int lastPair;
        static List<(double, double)> Longer(List<(double v, double ph)> a, List<(double v, double ph)> b) => b != null && b[b.Count - 1].v > a[a.Count - 1].v ? b : a;

        protected override void Tick(double dt)
        {
            StepBurette(dt);
            while (logged + 0.05 <= Added + 1e-9)
            {
                logged += 0.05;
                double v = logged, ph = PHAt(v);
                if (starts == null && ph >= Used.Low) starts = v;
                if (ends == null && ph >= Used.High) { ends = v; Message = $"The change of {Used.Name.ToLowerInvariant()} is complete. Close the tap and record, or go on to see the whole curve."; }
                var (lastV, lastPh) = curve[curve.Count - 1];
                if (v - lastV >= 0.5 || Math.Abs(ph - lastPh) > 0.12) curve.Add((v, ph));
            }
            double now = PHAt(Added);
            shownPh = Ease(shownPh, now, 6, dt); clock += dt;
            beaker.Liquid.Volume = AcidVolume + Added;
            beaker.Liquid.Colour = Used.Colour(shownPh); beaker.Liquid.Alpha = Used.Alpha(shownPh);
            stirrer["Flea"].Turn = new V3(0, clock * 500 % 360, 0);
            display.Text = "pH " + Fixed(shownPh);
        }

        public override Graph Graph()
        {
            var g = new Graph { Title = pairs[pair.Index], X = "Volume of base added (cm³)", Y = "pH", MinX = 0, MaxX = 50, MinY = 0, MaxY = 14 };
            // The indicator's range, painted in its own colours.
            int lines = (int)Math.Ceiling((Used.High - Used.Low) / 0.12);
            for (int i = 0; i <= lines; i++)
            {
                double ph = Used.Low + (Used.High - Used.Low) * i / lines; string c = Used.Colour(ph);
                if (Used == Indicator.Phenolphthalein) c = Mix("F9D3E6", "E0218A", Used.Change(ph));
                g.Series.Add(new Series { Colour = c, Line = true, Name = i == lines * 3 / 4 ? "Range of " + Used.Name.ToLowerInvariant() : "", Points = { (0, ph), (50, ph) } });
            }
            if (earlier.TryGetValue(pair.Index, out var old)) g.Series.Add(new Series { Colour = "94A3B8", Line = true, Points = old, Name = "Earlier run" });
            g.Series.Add(new Series { Name = "pH of the mixture", Colour = "2563EB", Line = true, Points = curve.Append((Added, PHAt(Added))).ToList() });
            return g;
        }

        protected override Cell[] Measure()
        {
            if (Open) { Message = "Close the tap first."; return null; }
            if (recorded) { Message = "You have already recorded this titration. Start again with fresh acid."; return null; }
            if (ends == null && Added < 35) { Message = "The colour change is not complete yet. Add more base."; return null; }
            recorded = true;
            Cell Show(double? v) => v == null ? (Cell)$"Not by {Num(Added, 0)} cm³" : Math.Round(v.Value, 1);
            double wide = (ends ?? 50) - (starts ?? 50);
            Message = wide < 1 ? "The change was sudden. Does it happen on the steep part of the curve?" : "The change was slow. A slow change does not give a clear endpoint.";
            return new Cell[] { pairs[pair.Index], Used.Name, Show(starts), Show(ends) };
        }

        double Equal => AcidC * AcidVolume / baseC;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Read the equivalence point", Marks = 2, Unit = "cm³", Within = 0, WithinAmount = 0.8,
                Ask = "Look at the curve of HCl + NaOH. At what volume of base is the middle of the steep part?",
                Answer = () => Equal, Working = () => new[] { $"The curve is steepest at {Num(Equal, 1)} cm³. This is the equivalence point." }
            });
            Questions.Add(new Question
            {
                Concept = "Concentration from the curve", Marks = 3, Unit = "mol·dm⁻³", Within = 0.04,
                Ask = "The beaker held 50 cm³ of HCl with a concentration of 0,1 mol·dm⁻³. Calculate the concentration of the sodium hydroxide.",
                Answer = () => baseC,
                Slips = { new Slip { Code = "volumes-swapped", Value = () => AcidC * Equal / AcidVolume, Help = "Which volume belongs to the acid, and which to the base?" } },
                Working = () => new[] { "n<sub>a</sub> = cV = (0,1)(0,05) = 0,005 mol", "n<sub>b</sub> = n<sub>a</sub> = 0,005 mol", $"c<sub>b</sub> = 0,005 ÷ {Num(Equal / 1000, 4)} = {Num(baseC)} mol·dm⁻³" }
            });
            Questions.Add(new Question
            {
                Concept = "pH at the equivalence point", Marks = 2, Ask = "The equivalence point of CH₃COOH + NaOH is above pH 7. Which equation explains this?",
                Options = new[] { "CH₃COO⁻ + H₂O ⇌ CH₃COOH + OH⁻", "CH₃COOH + H₂O ⇌ CH₃COO⁻ + H₃O⁺", "Na⁺ + 2H₂O ⇌ NaOH + H₃O⁺" },
                Right = 0, Why = "The ethanoate ion is the conjugate base of a weak acid. It takes H⁺ from water and leaves OH⁻ ions, so the solution is basic.",
                Slips = { new Slip { Option = 1, Code = "acid-not-salt", Help = "At the equivalence point the acid is used up. Which ions are left?" }, new Slip { Option = 2, Code = "cation-hydrolysis", Help = "This would make the solution acidic. Na⁺ does not react with water." } }
            });
            Questions.Add(new Question
            {
                Concept = "Choose an indicator", Marks = 2, Ask = "Which indicator is best for HCl + NH₃?",
                Options = new[] { "Methyl orange", "Phenolphthalein", "Any indicator, because the base neutralises the acid anyway" },
                Right = 0, Why = "The steep part of this curve is on the acidic side, because NH₄⁺ makes the solution acidic. Only the range of methyl orange lies on it.",
                Slips = { new Slip { Option = 1, Code = "phenolphthalein-always", Help = "Compare its range, pH 8,3 to 10, with the steep part of your curve." }, new Slip { Option = 2, Code = "any-indicator", Help = "Look at the volumes in your table for different indicators." } }
            });
            Questions.Add(new Question
            {
                Concept = "The wrong indicator", Marks = 2, Ask = "A learner uses methyl orange for CH₃COOH + NaOH and stops when it is yellow. What happens to the calculated concentration of the acid?",
                Options = new[] { "It is much too low", "It is much too high", "It is correct" },
                Right = 0, Why = "Methyl orange changes long before the equivalence point. Too little base is used, so the calculated number of moles of acid is too small.",
                Slips = { new Slip { Option = 1, Code = "error-direction", Help = "Does methyl orange change before or after the steep part?" }, new Slip { Option = 2, Code = "any-indicator", Help = "Try this pair with methyl orange and look at the volume." } }
            });
            Questions.Add(new Question
            {
                Concept = "Strong acid and strong base", Marks = 1, Ask = "Why do all three indicators work well for HCl + NaOH?",
                Options = new[] { "The steep part is so long that all three ranges lie on it", "All three indicators change at pH 7", "Strong acids don't need an indicator" },
                Right = 0, Why = "Near the equivalence point one or two drops change the pH from about 4 to about 10."
            });
        }
    }
}
