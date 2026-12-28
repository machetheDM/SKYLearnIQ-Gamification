using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The pH of strong acids and strong bases, forwards and backwards: 12 of the 17 papers from June 2018 to November 2026 ask
    /// one (docs/exam-scenarios/acids-subquestions.md). A ladder of four boxes on the wall goes from the concentration of the
    /// solution, through the ions it gives (two for H₂SO₄ and for Ba(OH)₂) and K<sub>w</sub> for a base, to the pH. Forwards the
    /// learner climbs from c to the pH; backwards from a measured pH down to c, with the inverse of each step.
    /// </summary>
    public class PhTrainer : AcidsExperiment
    {
        public class Solution
        {
            public string Formula, Name; public int Ions; public bool Base;
            public Solution(string formula, string name, int ions, bool isBase) { Formula = formula; Name = name; Ions = ions; Base = isBase; }
            public string Ion => Base ? "OH⁻" : "H₃O⁺";
        }
        public static readonly Solution[] All =
        {
            new Solution("HCl", "hydrochloric acid", 1, false), new Solution("HNO₃", "nitric acid", 1, false), new Solution("H₂SO₄", "sulphuric acid", 2, false),
            new Solution("NaOH", "sodium hydroxide", 1, true), new Solution("KOH", "potassium hydroxide", 1, true), new Solution("Ba(OH)₂", "barium hydroxide", 2, true)
        };
        public static readonly double[] Concentrations = { 0.001, 0.002, 0.005, 0.01, 0.02, 0.05, 0.1, 0.2 };
        public static readonly double[] Phs = { 1.0, 1.5, 2.0, 2.5, 3.0, 11.0, 11.5, 12.0, 12.5, 13.0 };
        public const double Kw = 1e-14;

        public static double PhOf(Solution s, double c) => s.Base ? 14 + Math.Log10(s.Ions * c) : -Math.Log10(s.Ions * c);
        public static double ConcentrationFor(Solution s, double ph) => (s.Base ? Math.Pow(10, ph - 14) : Math.Pow(10, -ph)) / s.Ions;
        static string Sci(double v) => ElectrochemText.Sci(v, 2);

        LabChoice pick, way, conc, given; int steps;        // boxes filled, 0 to 3
        Prop bottle, beaker, probe, meter; Sign display, bottleName, beakerName;
        readonly Sign[] boxes = new Sign[4], arrows = new Sign[3]; readonly Shape[] frames = new Shape[4], links = new Shape[3];
        Shape cable; bool recorded;

        Solution S => All[pick.Index];
        bool Back => way.Index == 1;
        public double C => Back ? ConcentrationFor(S, Phs[given.Index]) : Concentrations[conc.Index];
        public double Ph => Back ? Phs[given.Index] : PhOf(S, C);
        public double Ions => S.Ions * C;
        public double H => Kw * Math.Pow(10, 14 - Ph);
        public double OH => Kw / H;
        public int Filled => steps;

        public override string Id => "ph-trainer";
        public override string Title => "The pH ladder: strong acids and strong bases";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the pH of a strong acid or a strong base from its concentration, and the concentration from a measured pH, one step of the ladder at a time.";
        public override string[] Method => new[]
        {
            "Choose the solution, and whether you go from c to the pH or from the pH to c.",
            "Choose the concentration, or the pH that the meter reads.",
            "Work out the next box yourself, then press Next step to check it. H₂SO₄ and Ba(OH)₂ give two ions each.",
            "Record when the ladder is full, and try another solution."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "The solution and its concentration (or the measured pH)"), ("Dependent", "[H₃O⁺], [OH⁻] and the pH"), ("Controlled", "Temperature, 25 °C, so K<sub>w</sub> = 1 × 10⁻¹⁴")
        };
        public override string[] Safety => new[] { "Concentrated acids and bases burn. Wear goggles, and rinse the probe between solutions." };
        public override string Model => "Strong acids and strong bases ionise or dissociate completely, as in your exams. H₂SO₄ is taken to give two H₃O⁺ for each molecule. The meter reads to two decimals.";
        public override string[] DataSheet => new[] { "pH = −log[H₃O⁺]", "[H₃O⁺] = 10<sup>−pH</sup>", "K<sub>w</sub> = [H₃O⁺][OH⁻] = 1 × 10⁻¹⁴ at 25 °C" };

        const double WallY = 3.7, WallZ = 0.9, Gap = 1.62;
        static double BoxX(int i) => (i - 1.5) * Gap;

        protected override void Build()
        {
            Scene.Look(0, 2.5, 0, 11.6, 0, 6);
            bottle = Scene.Add("Bottle", -1.9, 0, -0.3); bottleName = Scene.Display(bottle, "Label", 0.1, "B91C1C");
            beaker = Scene.Add("Beaker", -0.3, 0, -0.1); beaker.Liquid.Volume = 60; beaker.Liquid.Alpha = 0.7; beaker.Tap = "next";
            probe = Scene.Add("PhProbe", -0.15, 0.3, -0.15); probe.Turn = new V3(-4, 0, -12);
            meter = Scene.Add("PhMeter", 1.5, 0, -0.4, 4); display = Scene.Display(meter, "Display", 0.26); meter.Tap = "next";
            cable = Scene.Shape("1F2937"); cable.Cable(probe.Anchor("Cable"), meter.Anchor("Socket"), 0.3);
            beakerName = Scene.Label("", -0.3, 1.25, -0.1, 0.15);
            for (int i = 0; i < 4; i++)
            {
                frames[i] = Scene.Shape(i == 3 ? "DCFCE7" : "F1F5F9", 1, true).Panel(1.36, 0.95); frames[i].At = new V3(BoxX(i), WallY, WallZ + 0.02);
                boxes[i] = Scene.Label("", BoxX(i), WallY, WallZ, 0.13); boxes[i].Pixels = 12;
            }
            for (int i = 0; i < 3; i++)
            {
                double x = (BoxX(i) + BoxX(i + 1)) / 2;
                links[i] = Scene.Shape("475569", 1, true); arrows[i] = Scene.Label("", x, WallY + 0.36, WallZ, 0.12, "B45309"); arrows[i].Pixels = 11;
            }

            pick = Choice("solution", "Solution", All.Select(a => a.Formula).ToArray(), Fresh);
            way = Choice("way", "Go", new[] { "From c to the pH", "From the pH to c" }, Fresh);
            conc = Choice("c", "Concentration (mol·dm⁻³)", Concentrations.Select(c => Num(c, 3)).ToArray(), Fresh); conc.Index = 3; conc.Visible = () => !Back;
            given = Choice("ph", "The meter reads pH", Phs.Select(p => Num(p, 1)).ToArray(), Fresh); given.Visible = () => Back;
            var next = Button("next", "Next step", Next, true); next.Text = () => steps >= 3 ? "Start again" : "Next step";
            Read("[H₃O⁺]", () => Known(2) ? Sci(H) + " mol·dm⁻³" : "?");
            Read("[OH⁻]", () => (S.Base ? Known(1) : steps >= 3) ? Sci(OH) + " mol·dm⁻³" : "?");
            Read("pH", () => Back || steps >= 3 ? Num(Ph, 2) : "?");
            Table.Columns = new[] { new Column("Solution"), new Column("c", "mol·dm⁻³", 5), new Column("[H₃O⁺]"), new Column("pH", "", 2) };
            Table.MaxRows = 8; Table.Needed = 2;
            Fresh();
            Ask();
        }

        /// <summary>Whether the box of this step is filled: forwards from the left, backwards from the right.</summary>
        bool Known(int box) => Back ? 3 - box <= steps : box <= steps;

        void Fresh()
        {
            steps = 0; recorded = false;
            beaker.Liquid.Colour = AcidBase.Universal(Ph);
            bottleName.Text = S.Formula + (Back ? "\nc = ?" : $"\n{Num(C, 3)} mol·dm⁻³");
            beakerName.Text = S.Formula;
            display.Text = Back ? Num(Ph, 2) : "–";
            for (int i = 0; i < 3; i++)
            {
                V3 a = new V3(BoxX(i) + 0.72, WallY, WallZ), b = new V3(BoxX(i + 1) - 0.72, WallY, WallZ);
                links[i].Arrow(Back ? b : a, Back ? a : b, 0.03);
            }
            Show();
            Message = Back
                ? $"The meter reads pH {Num(Ph, 2)} for {S.Name}. Start at the pH box and work back to c. What is the next box?"
                : $"The bottle holds {Num(C, 3)} mol·dm⁻³ {S.Name}. Work out the next box, then press Next step.";
        }

        void Next()
        {
            if (steps >= 3) { Fresh(); return; }
            steps++; Show();
            if (!Back && steps == 3) display.Text = Num(Ph, 2);
            if (steps == 3) bottleName.Text = $"{S.Formula}\n{Num(C, 5)} mol·dm⁻³";
            Message = Explain();
        }

        /// <summary>The words on the arrow between box i and box i + 1, in the direction that the learner goes.</summary>
        string Arrow(int i)
        {
            if (i == 0) return Back ? (S.Ions == 2 ? "÷ 2" : "÷ 1") : (S.Ions == 2 ? "× 2" : "× 1");
            if (i == 1) return S.Base ? (Back ? "[OH⁻] = Kw ÷ [H₃O⁺]" : "Kw ÷ [OH⁻]") : "no Kw needed";
            return Back ? "10^(−pH)" : "−log";
        }

        void Show()
        {
            string ion = S.Ion;
            string[] text =
            {
                $"c({S.Formula})\n{(Known(0) ? Num(C, 5) + " mol·dm⁻³" : "?")}",
                $"[{ion}]\n{(Known(1) ? Sci(Ions) + " mol·dm⁻³" : "?")}",
                $"[H₃O⁺]\n{(Known(2) ? Sci(H) + " mol·dm⁻³" : "?")}",
                $"pH\n{(Known(3) ? Num(Ph, 2) : "?")}"
            };
            for (int i = 0; i < 4; i++) boxes[i].Text = text[i];
            for (int i = 0; i < 3; i++) arrows[i].Text = Arrow(i);
        }

        string Explain()
        {
            if (!Back)
            {
                if (steps == 1) return S.Ions == 2 ? $"Each {S.Formula} gives two {S.Ion}: [{S.Ion}] = 2 × {Num(C, 3)} = {Sci(Ions)} mol·dm⁻³." : $"{S.Formula} is strong and gives one {S.Ion} each: [{S.Ion}] = {Sci(Ions)} mol·dm⁻³.";
                if (steps == 2) return S.Base ? $"For a base, use Kw: [H₃O⁺] = 1 × 10⁻¹⁴ ÷ {Sci(Ions)} = {Sci(H)} mol·dm⁻³." : "For an acid, [H₃O⁺] is already known. Kw is not needed.";
                return $"pH = −log({Sci(H)}) = {Num(Ph, 2)}. Record it, or start again.";
            }
            if (steps == 1) return $"[H₃O⁺] = 10^(−{Num(Ph, 2)}) = {Sci(H)} mol·dm⁻³.";
            if (steps == 2) return S.Base ? $"For a base, use Kw: [OH⁻] = 1 × 10⁻¹⁴ ÷ {Sci(H)} = {Sci(OH)} mol·dm⁻³." : "For an acid, [H₃O⁺] is what you need. Kw is not needed.";
            return S.Ions == 2 ? $"Each {S.Formula} gives two {S.Ion}, so c = {Sci(Ions)} ÷ 2 = {Sci(C)} mol·dm⁻³." : $"Each {S.Formula} gives one {S.Ion}, so c = [{S.Ion}] = {Sci(C)} mol·dm⁻³.";
        }

        protected override void Tick(double dt) { StepMoves(dt); }

        protected override Cell[] Measure()
        {
            if (steps < 3) { Message = "Fill the ladder first."; return null; }
            if (recorded) { Message = "Already recorded. Choose another solution."; return null; }
            recorded = true;
            return new Cell[] { S.Formula, Math.Round(C, 5), Sci(H) + " mol·dm⁻³", Math.Round(Ph, 2) };
        }

        void Put(int solution, bool back, double value)
        {
            pick.Index = solution; way.Index = back ? 1 : 0;
            if (back) given.Index = Array.IndexOf(Phs, value); else conc.Index = Array.IndexOf(Concentrations, value);
            Fresh();
        }

        void Ask()
        {
            // 1. The ladder for Ba(OH)₂, with gaps.
            double c1 = new[] { 0.005, 0.01, 0.02, 0.05 }[Random.Next(4)], oh1 = 2 * c1, h1 = Kw / oh1, ph1 = 14 + Math.Log10(oh1);
            Questions.Add(new Question
            {
                Concept = "The ladder for a base", Marks = 4, KeepOrder = true, Show = () => Put(5, false, c1),
                Ask = $"Calculate the pH of a {Num(c1, 3)} mol·dm⁻³ Ba(OH)₂ solution at 25 °C. Fill the gaps.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[] { "Ions | Ba(OH)₂ → Ba²⁺ + 2OH⁻, so [OH⁻] = [0]", "K<sub>w</sub> | [H₃O⁺] = [1]", "pH | pH = −log[H₃O⁺] = [2]" },
                    All = new[]
                    {
                        new Gap($"2 × {Num(c1, 3)} = {Num(oh1, 3)} mol·dm⁻³", $"{Num(c1, 3)} mol·dm⁻³", $"{Num(c1 / 2, 4)} mol·dm⁻³") { Help = "Each Ba(OH)₂ gives two OH⁻ ions." },
                        new Gap($"1 × 10⁻¹⁴ ÷ {Num(oh1, 3)} = {Sci(h1)} mol·dm⁻³", $"{Num(oh1, 3)} mol·dm⁻³", $"1 × 10⁻¹⁴ × {Num(oh1, 3)}") { Help = "Kw = [H₃O⁺][OH⁻], so divide Kw by [OH⁻]." },
                        new Gap(Num(ph1, 2), Num(14 - ph1, 2), Num(-Math.Log10(c1), 2)) { Help = "Take −log of [H₃O⁺], not of [OH⁻]." }
                    }
                },
                Why = $"[OH⁻] = {Num(oh1, 3)} mol·dm⁻³, [H₃O⁺] = {Sci(h1)} mol·dm⁻³ and pH = {Num(ph1, 2)}."
            });

            // 2. Forwards with a diprotic acid.
            double c2 = new[] { 0.005, 0.01, 0.02, 0.05 }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "The pH of H₂SO₄", Marks = 3, Unit = "", WithinAmount = 0.02, Show = () => Put(2, false, c2),
                Ask = $"Calculate the pH of a {Num(c2, 3)} mol·dm⁻³ H₂SO₄ solution. Take H₂SO₄ as ionised completely.",
                Answer = () => -Math.Log10(2 * c2),
                Slips =
                {
                    new Slip { Code = "diprotic-ignored", Value = () => -Math.Log10(c2), Help = "Each H₂SO₄ gives two H₃O⁺: [H₃O⁺] = 2c." },
                    new Slip { Code = "halved", Value = () => -Math.Log10(c2 / 2), Help = "Two H₃O⁺ for each H₂SO₄ means MORE H₃O⁺: multiply by 2, don't divide." }
                },
                Working = () => new[] { "H₂SO₄ + 2H₂O → 2H₃O⁺ + SO₄²⁻", $"[H₃O⁺] = 2 × {Num(c2, 3)} = {Num(2 * c2, 3)} mol·dm⁻³", $"pH = −log({Num(2 * c2, 3)}) = {Num(-Math.Log10(2 * c2), 2)}" }
            });

            // 3. Forwards with a monoprotic base.
            double c3 = new[] { 0.002, 0.005, 0.02, 0.05 }[Random.Next(4)], ph3 = 14 + Math.Log10(c3);
            Questions.Add(new Question
            {
                Concept = "The pH of NaOH", Marks = 3, Unit = "", WithinAmount = 0.02, Show = () => Put(3, false, c3),
                Ask = $"Calculate the pH of a {Num(c3, 3)} mol·dm⁻³ NaOH solution at 25 °C.",
                Answer = () => ph3,
                Slips =
                {
                    new Slip { Code = "pOH-for-pH", Value = () => -Math.Log10(c3), Help = "−log[OH⁻] is not the pH. Use Kw to find [H₃O⁺] first." },
                    new Slip { Code = "kw-times", Value = () => -Math.Log10(Kw * c3), Help = "[H₃O⁺] = Kw ÷ [OH⁻]. Divide, don't multiply." }
                },
                Working = () => new[] { $"[OH⁻] = {Num(c3, 3)} mol·dm⁻³", $"[H₃O⁺] = 1 × 10⁻¹⁴ ÷ {Num(c3, 3)} = {Sci(Kw / c3)} mol·dm⁻³", $"pH = −log({Sci(Kw / c3)}) = {Num(ph3, 2)}" }
            });

            // 4. Backwards: c of HCl from the pH.
            double ph4 = new[] { 1.5, 2.0, 2.5, 3.0 }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "Backwards: c of an acid from its pH", Marks = 3, Unit = "mol·dm⁻³", Within = 0.02, Show = () => Put(0, true, ph4),
                Ask = $"A solution of HCl has a pH of {Num(ph4, 1)}. Calculate the concentration of the HCl.",
                Answer = () => Math.Pow(10, -ph4),
                Slips =
                {
                    new Slip { Code = "sign-power", Value = () => Math.Pow(10, ph4), Help = "[H₃O⁺] = 10 to the power −pH. Keep the minus sign." },
                    new Slip { Code = "log-for-power", Value = () => -Math.Log10(ph4), Help = "Going back from the pH you need 10^(−pH), not −log of the pH." }
                },
                Working = () => new[] { $"[H₃O⁺] = 10^(−{Num(ph4, 1)}) = {Sci(Math.Pow(10, -ph4))} mol·dm⁻³", "HCl gives one H₃O⁺ each, so c(HCl) = [H₃O⁺]", $"c = {Sci(Math.Pow(10, -ph4))} mol·dm⁻³" }
            });

            // 5. [OH⁻] from a pH.
            double ph5 = new[] { 11.0, 11.5, 12.0, 12.5 }[Random.Next(4)], h5 = Math.Pow(10, -ph5), oh5 = Kw / h5;
            Questions.Add(new Question
            {
                Concept = "[OH⁻] from the pH", Marks = 3, Unit = "mol·dm⁻³", Within = 0.02, Show = () => Put(4, true, ph5),
                Ask = $"A KOH solution has a pH of {Num(ph5, 1)} at 25 °C. Calculate [OH⁻] in the solution.",
                Answer = () => oh5,
                Slips =
                {
                    new Slip { Code = "h-for-oh", Value = () => h5, Help = "10^(−pH) gives [H₃O⁺]. Then use Kw for [OH⁻]." },
                    new Slip { Code = "kw-times", Value = () => Kw * h5, Help = "[OH⁻] = Kw ÷ [H₃O⁺]. Divide, don't multiply." }
                },
                Working = () => new[] { $"[H₃O⁺] = 10^(−{Num(ph5, 1)}) = {Sci(h5)} mol·dm⁻³", $"[OH⁻] = 1 × 10⁻¹⁴ ÷ {Sci(h5)} = {Sci(oh5)} mol·dm⁻³" }
            });

            // 6. Backwards: c of Ba(OH)₂ from the pH.
            double ph6 = new[] { 12.0, 12.5, 13.0 }[Random.Next(3)], oh6 = Math.Pow(10, ph6 - 14), c6 = oh6 / 2;
            Questions.Add(new Question
            {
                Concept = "Backwards: c of Ba(OH)₂ from its pH", Marks = 4, Unit = "mol·dm⁻³", Within = 0.02, Show = () => Put(5, true, ph6),
                Ask = $"A Ba(OH)₂ solution has a pH of {Num(ph6, 1)} at 25 °C. Calculate the concentration of the Ba(OH)₂.",
                Answer = () => c6,
                Slips =
                {
                    new Slip { Code = "forgot-halve", Value = () => oh6, Help = "That is [OH⁻]. Each Ba(OH)₂ gives two OH⁻, so c is half of [OH⁻]." },
                    new Slip { Code = "doubled", Value = () => 2 * oh6, Help = "c(Ba(OH)₂) is half of [OH⁻], not double." },
                    new Slip { Code = "h-for-oh", Value = () => Math.Pow(10, -ph6) / 2, Help = "10^(−pH) gives [H₃O⁺]. Use Kw to find [OH⁻] first." }
                },
                Working = () => new[] { $"[H₃O⁺] = 10^(−{Num(ph6, 1)}) = {Sci(Math.Pow(10, -ph6))} mol·dm⁻³", $"[OH⁻] = 1 × 10⁻¹⁴ ÷ {Sci(Math.Pow(10, -ph6))} = {Sci(oh6)} mol·dm⁻³", $"c(Ba(OH)₂) = ½ × {Sci(oh6)} = {Sci(c6)} mol·dm⁻³" }
            });

            // 7. Backwards: c of H₂SO₄ from the pH.
            double ph7 = new[] { 1.0, 1.5, 2.0, 2.5 }[Random.Next(4)], h7 = Math.Pow(10, -ph7);
            Questions.Add(new Question
            {
                Concept = "Backwards: c of H₂SO₄ from its pH", Marks = 3, Unit = "mol·dm⁻³", Within = 0.02, Show = () => Put(2, true, ph7),
                Ask = $"A H₂SO₄ solution has a pH of {Num(ph7, 1)}. Take it as ionised completely. Calculate the concentration of the H₂SO₄.",
                Answer = () => h7 / 2,
                Slips =
                {
                    new Slip { Code = "forgot-halve", Value = () => h7, Help = "That is [H₃O⁺]. Each H₂SO₄ gives two H₃O⁺, so c is half of it." },
                    new Slip { Code = "doubled", Value = () => 2 * h7, Help = "c(H₂SO₄) is half of [H₃O⁺], not double." }
                },
                Working = () => new[] { $"[H₃O⁺] = 10^(−{Num(ph7, 1)}) = {Sci(h7)} mol·dm⁻³", "H₂SO₄ gives two H₃O⁺ each", $"c(H₂SO₄) = ½ × {Sci(h7)} = {Sci(h7 / 2)} mol·dm⁻³" }
            });

            // 8. Equal concentrations of HCl and H₂SO₄.
            Questions.Add(new Question
            {
                Concept = "Monoprotic and diprotic compared", Marks = 2, Show = () => Put(2, false, 0.01),
                Ask = "Solutions of HCl and H₂SO₄ both have a concentration of 0,01 mol·dm⁻³. How do their pH values compare?",
                Options = new[] { "The pH of H₂SO₄ is lower, by about 0,3", "The pH of H₂SO₄ is half the pH of HCl", "They are the same, because both acids are strong" }, Right = 0,
                Why = "H₂SO₄ gives twice as much H₃O⁺. pH(HCl) = −log(0,01) = 2,00 and pH(H₂SO₄) = −log(0,02) = 1,70: lower by log 2 = 0,30.",
                Slips = { new Slip { Option = 2, Code = "strength-for-ions", Help = "Strong tells you that they ionise completely, not how many H₃O⁺ each molecule gives." }, new Slip { Option = 1, Code = "halved-ph", Help = "Twice the [H₃O⁺] does not halve the pH: pH is a log. It drops by log 2." } }
            });
        }
    }
}
