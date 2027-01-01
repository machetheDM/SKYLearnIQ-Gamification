using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A trainer for the long calculation of question 5 of Paper 2: a chain from an average rate to moles, through the mole ratio,
    /// to a mass, a volume, a mass left, a purity, a rate of another substance or a time. It ends the question in every sitting
    /// from June 2023 to November 2026 (55 marks; docs/exam-scenarios/rates-equilibrium-subquestions.md). The board shows the four
    /// links one at a time: rate, moles, ratio, and the unknown.
    /// </summary>
    public class RateChain : Experiment
    {
        public const int GasRate = 0, MassLeft = 1, Purity = 2, OtherRate = 3, Time = 4;
        public static readonly string[] Unknowns = { "The average rate of a gas, from the mass lost", "The mass of metal left, from the rate of a gas", "A percentage purity, from a rate and a time", "The rate of a reactant, from the rate of a product", "The time, from an average rate" };
        public static readonly string[] Steps =
        {
            "1. Average rate = change in amount ÷ time, for the substance it is given for.",
            "2. Moles of that substance: n = m/M, n = V/Vm, or rate × time.",
            "3. The mole ratio from the balanced equation, to the substance that is asked.",
            "4. The unknown: m = nM, a percentage, c = n/V, or a time."
        };
        public const double Vm = 24.0;    // dm³·mol⁻¹ at room temperature, as the questions give it

        public class Story
        {
            public int Kind; public double Mass, Lost, Rate, Seconds, Volume, Moles, Sample;
            public string Equation => Kind == MassLeft || Kind == Time ? "Mg(s) + 2HCl(aq) → MgCl₂(aq) + H₂(g)" : "CaCO₃(s) + 2HCl(aq) → CaCl₂(aq) + H₂O(ℓ) + CO₂(g)";
            public double Answer => Kind switch
            {
                GasRate => Lost / 44 / Seconds,                                     // mol·s⁻¹ of CO₂
                MassLeft => Mass - Rate * Seconds / 1000 / Vm * 24,                  // g of Mg left: rate in cm³·s⁻¹
                Purity => Rate * Seconds / 44 * 100 / Sample * 100,                  // %: rate in g·s⁻¹ of CO₂
                OtherRate => 2 * Rate / (Volume / 1000),                             // mol·dm⁻³·s⁻¹ of HCl: rate in mol·s⁻¹ of CO₂
                _ => Mass / 24 / Rate                                                // s: rate in mol·s⁻¹ of H₂
            };
            public string Unit => Kind switch { GasRate => "mol·s⁻¹", MassLeft => "g", Purity => "%", OtherRate => "mol·dm⁻³·s⁻¹", _ => "s" };
            public string Words => Kind switch
            {
                GasRate => $"CaCO₃ chips react with excess HCl in an open flask on a balance. The mass drops by {Num(Lost, 2)} g in {Num(Seconds, 0)} s. Find the average rate of formation of CO₂ in mol·s⁻¹.",
                MassLeft => $"{Num(Mass, 2)} g of Mg reacts with excess HCl. H₂ forms at an average rate of {Num(Rate, 1)} cm³·s⁻¹ for {Num(Seconds, 0)} s. Vm = {Num(Vm, 0)} dm³·mol⁻¹. Find the mass of Mg left.",
                Purity => $"{Num(Sample, 2)} g of impure CaCO₃ reacts completely with excess HCl in {Num(Seconds, 0)} s. CO₂ forms at an average rate of {Num(Rate, 4)} g·s⁻¹. Find the percentage of CaCO₃ in the sample.",
                OtherRate => $"CaCO₃ reacts with {Num(Volume, 0)} cm³ of HCl. CO₂ forms at an average rate of {Num(Rate, 4)} mol·s⁻¹. Find the average rate at which the concentration of HCl drops.",
                _ => $"{Num(Mass, 2)} g of Mg reacts completely with excess HCl. H₂ forms at an average rate of {Num(Rate, 5)} mol·s⁻¹. How long does the reaction take?"
            };
            public string[] Chain => Kind switch
            {
                GasRate => new[] { "Rate of CO₂ = Δn(CO₂) ÷ Δt", $"n(CO₂) = m/M = {Num(Lost, 2)} ÷ 44 = {Num(Lost / 44, 4)} mol: the mass lost is CO₂", "No ratio is needed: the rate is asked for CO₂ itself", $"Rate = {Num(Lost / 44, 4)} ÷ {Num(Seconds, 0)} = {Sci(Answer)} mol·s⁻¹" },
                MassLeft => new[] { $"V(H₂) = rate × time = {Num(Rate, 1)} × {Num(Seconds, 0)} = {Num(Rate * Seconds, 0)} cm³", $"n(H₂) = V/Vm = {Num(Rate * Seconds / 1000, 3)} ÷ {Num(Vm, 0)} = {Num(Rate * Seconds / 1000 / Vm, 4)} mol", $"Mg : H₂ = 1 : 1, so n(Mg) used = {Num(Rate * Seconds / 1000 / Vm, 4)} mol", $"m(Mg) used = nM = {Num(Rate * Seconds / 1000 / Vm * 24, 3)} g; left = {Num(Mass, 2)} − {Num(Rate * Seconds / 1000 / Vm * 24, 3)} = {Num(Answer, 2)} g" },
                Purity => new[] { $"m(CO₂) = rate × time = {Num(Rate, 4)} × {Num(Seconds, 0)} = {Num(Rate * Seconds, 3)} g", $"n(CO₂) = m/M = {Num(Rate * Seconds, 3)} ÷ 44 = {Num(Rate * Seconds / 44, 4)} mol", $"CaCO₃ : CO₂ = 1 : 1, so n(CaCO₃) = {Num(Rate * Seconds / 44, 4)} mol", $"m(CaCO₃) = {Num(Rate * Seconds / 44 * 100, 2)} g; % = {Num(Rate * Seconds / 44 * 100, 2)} ÷ {Num(Sample, 2)} × 100 = {Num(Answer, 1)} %" },
                OtherRate => new[] { $"Rate of CO₂ = {Num(Rate, 4)} mol·s⁻¹", "Moles per second are given: no time is needed", $"HCl : CO₂ = 2 : 1, so HCl is used at {Num(2 * Rate, 4)} mol·s⁻¹", $"c drops at {Num(2 * Rate, 4)} ÷ {Num(Volume / 1000, 3)} = {Num(Answer, 4)} mol·dm⁻³·s⁻¹" },
                _ => new[] { "Rate of H₂ = Δn(H₂) ÷ Δt, so Δt = Δn ÷ rate", $"n(Mg) = m/M = {Num(Mass, 2)} ÷ 24 = {Num(Mass / 24, 4)} mol", $"Mg : H₂ = 1 : 1, so n(H₂) = {Num(Mass / 24, 4)} mol", $"Δt = {Num(Mass / 24, 4)} ÷ {Num(Rate, 5)} = {Num(Answer, 0)} s" }
            };
        }
        public static string Sci(double v) { int e = (int)Math.Floor(Math.Log10(Math.Abs(v))); return e >= -2 ? Num(v, 4) : $"{Num(v / Math.Pow(10, e), 2)} × 10{Super(e)}"; }
        static string Super(int e) => string.Concat(e.ToString().Select(c => c == '-' ? '⁻' : "⁰¹²³⁴⁵⁶⁷⁸⁹"[c - '0']));

        Story now; int step; bool recorded; LabChoice unknown; RatesEquilibriumBoard board; Sign card; readonly Sign[] links = new Sign[4]; Prop flask;

        public override string Id => "rate-chain";
        public override string Title => "From a rate to an amount: the chain";
        public override string Topic => "Rate and extent of reaction";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use the same four links for every rate calculation: rate, moles, mole ratio, and the unknown. Find a rate of a gas, a mass left, a purity, the rate of another substance or a time.";
        public override string[] Method => new[]
        {
            "Choose what the question asks for. Read the story on the board.",
            "Press Next step, and say the next link before you press again.",
            "Record the answer, try new numbers, then answer the questions."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The amounts, the average rate and the time"), ("Dependent", "The unknown asked for"), ("Controlled", "The reaction and the temperature") };
        public override string Model => "The average rates are taken over the whole time given, as in the questions. The gas leaves the open flask completely, and the molar volume is 24 dm³·mol⁻¹ at room temperature.";
        public override string[] DataSheet => new[] { "Average rate = Δ(amount) ÷ Δt", "n = m/M", "n = V/Vm", "c = n/V", "M: CaCO₃ 100, CO₂ 44, Mg 24 g·mol⁻¹" };

        /// <summary>New numbers. Every answer is positive, and a purity stays between 60 and 95 %.</summary>
        public Story Make(int kind)
        {
            var s = new Story { Kind = kind };
            switch (kind)
            {
                case GasRate: s.Seconds = 10 * Random.Next(6, 19); s.Lost = 0.44 * Random.Next(2, 9) / 4; break;
                case MassLeft: s.Mass = new[] { 0.6, 0.8, 1.2 }[Random.Next(3)]; s.Seconds = 10 * Random.Next(3, 9); s.Rate = new[] { 1.5, 2, 2.5, 3 }[Random.Next(4)]; while (s.Answer <= 0.05) s.Seconds -= 10; break;
                case Purity: s.Sample = new[] { 2.0, 2.5, 3.0 }[Random.Next(3)]; s.Seconds = 20 * Random.Next(3, 7); double pure = 0.01 * Random.Next(60, 96) * s.Sample; s.Rate = Math.Round(pure / 100 * 44 / s.Seconds, 4); break;
                case OtherRate: s.Volume = 25 * Random.Next(2, 5); s.Rate = 0.0001 * Random.Next(2, 9); break;
                default: s.Mass = new[] { 0.12, 0.24, 0.36, 0.48 }[Random.Next(4)]; s.Rate = new[] { 0.0002, 0.0004, 0.0005 }[Random.Next(3)]; break;
            }
            return s;
        }

        protected override void Build()
        {
            Scene.Look(0.4, 2.2, 0, 10.5, 0, 6);
            flask = Scene.Add("FlaskSmall", -2.6, 0, 0); flask.Liquid.Volume = 50; flask.Liquid.Colour = "DCEBF3"; flask.Liquid.Alpha = 0.45; flask.Tap = "next";
            board = new RatesEquilibriumBoard(Scene, 0.9, 0.9, 0.9, 1.15, "", "").Table(); var legs = Scene.Shape("1E2630").Block(1.2, 0.9, 0.3); legs.At = new V3(0.9, 0.45, 0.95);
            card = board.Text("", 0, 1.95, 0.11, "0F172A"); card.Pixels = 11;
            for (int i = 0; i < 4; i++) { links[i] = board.Text("", 0, 1.35 - i * 0.3, 0.12, i == 3 ? "065F46" : "1E293B"); links[i].Pixels = 11; }
            unknown = Choice("unknown", "The question asks for", Unknowns, () => Fresh(Make(unknown.Index)));
            var next = Button("next", "Next step", Next, true); next.Enabled = () => step < Steps.Length; next.Text = () => step < Steps.Length ? $"Next step ({step + 1} of {Steps.Length})" : "The chain is complete";
            Button("fresh", "New numbers", () => Fresh(Make(unknown.Index)));
            Read("Step", () => step == 0 ? "not started" : Steps[step - 1]);
            Read("Answer", () => step < Steps.Length ? "follow the chain first" : AnswerWords(now));
            Table.Columns = new[] { new Column("Asked for"), new Column("Answer"), new Column("Unit") };
            Table.MaxRows = 8; Table.Needed = 1;
            Fresh(Make(GasRate)); Ask();
        }

        public static string AnswerWords(Story s) => s.Kind == GasRate ? $"{Sci(s.Answer)} mol·s⁻¹" : s.Kind == OtherRate ? $"{Num(s.Answer, 4)} mol·dm⁻³·s⁻¹" : s.Kind == Purity ? $"{Num(s.Answer, 1)} %" : s.Kind == Time ? $"{Num(s.Answer, 0)} s" : $"{Num(s.Answer, 2)} g";

        void Fresh(Story s)
        {
            now = s; step = 0; recorded = false; if (unknown != null && unknown.Index != s.Kind) unknown.Index = s.Kind;
            card.Text = Wrap(s.Equation, 60) + "\n" + Wrap(s.Words, 60); Draw(); Message = "Read the story. Which substance is the rate given for? Press Next step.";
        }

        void Next() { if (step >= Steps.Length) return; step++; Draw(); Message = Steps[step - 1] + (step == Steps.Length ? " " + AnswerWords(now) + "." : ""); }

        void Draw() { var c = now.Chain; for (int i = 0; i < 4; i++) links[i].Text = step > i ? Wrap(c[i], 62) : ""; }

        static string Wrap(string text, int width)
        {
            var lines = new List<string>(); var line = "";
            foreach (var w in text.Split(' ')) { if (line.Length + w.Length + 1 > width && line != "") { lines.Add(line); line = w; } else line = line == "" ? w : line + " " + w; }
            lines.Add(line); return string.Join("\n", lines);
        }

        protected override void Tick(double dt) { }

        protected override Cell[] Measure()
        {
            if (step < Steps.Length) { Message = "Follow the whole chain first: press Next step."; return null; }
            if (recorded) { Message = "Already recorded. Try new numbers."; return null; }
            recorded = true; return new Cell[] { Unknowns[now.Kind], AnswerWords(now), now.Unit };
        }

        Story Apart(int kind, Func<Story, double>[] slips) { var s = Make(kind); for (int i = 0; i < 300 && !slips.All(w => Math.Abs(w(s) - s.Answer) > 0.06 * Math.Abs(s.Answer)); i++) s = Make(kind); return s; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Rates through the mole ratio", Marks = 2, Show = () => Fresh(Make(OtherRate)),
                Ask = "In CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂, carbon dioxide forms at 0,01 mol·s⁻¹. At what rate is HCl used up?",
                Options = new[] { "0,02 mol·s⁻¹", "0,01 mol·s⁻¹", "0,005 mol·s⁻¹" }, Right = 0,
                Why = "Two HCl are used for every CO₂ that forms, so HCl is used twice as fast: 0,02 mol·s⁻¹.",
                Slips = { new Slip { Option = 2, Code = "ratio-upside-down", Help = "HCl : CO₂ = 2 : 1. Is HCl used faster or slower than CO₂ forms?" } }
            });
            var kinds = new (int kind, string concept, Func<Story, double>[] slips, string[] codes, string[] helps)[]
            {
                (GasRate, "Average rate of a gas, from the mass lost", new Func<Story, double>[] { s => s.Lost / s.Seconds, s => s.Lost / 100 / s.Seconds },
                    new[] { "grams-not-moles", "wrong-molar-mass" }, new[] { "That is the rate in g·s⁻¹. The question asks for mol·s⁻¹: divide by M(CO₂).", "The mass lost is CO₂, which escapes. Use M(CO₂) = 44 g·mol⁻¹." }),
                (MassLeft, "Mass of metal left, from the rate of a gas", new Func<Story, double>[] { s => s.Rate * s.Seconds / 1000 / Vm * 24, s => s.Mass - s.Rate * s.Seconds / Vm * 24, s => s.Mass - 2 * s.Rate * s.Seconds / 1000 / Vm * 24 },
                    new[] { "used-not-left", "cm3-for-dm3", "ratio-two" }, new[] { "That is the mass that reacted. The question asks for what is left.", "Vm is in dm³·mol⁻¹: change cm³ to dm³ first.", "Mg : H₂ = 1 : 1." }),
                (Purity, "Percentage purity, from a rate and a time", new Func<Story, double>[] { s => s.Rate * s.Seconds / s.Sample * 100, s => 100 - s.Answer },
                    new[] { "co2-mass-for-caco3", "impurity-not-purity" }, new[] { "That compares the mass of CO₂ with the sample. Turn the CO₂ into CaCO₃ first.", "That is the percentage of impurities. The question asks for CaCO₃." }),
                (OtherRate, "Rate of a reactant, from the rate of a product", new Func<Story, double>[] { s => s.Rate / (s.Volume / 1000), s => 2 * s.Rate },
                    new[] { "ratio-ignored", "moles-not-concentration" }, new[] { "HCl : CO₂ = 2 : 1: HCl is used twice as fast.", "That is in mol·s⁻¹. The question asks how fast the concentration drops: divide by the volume in dm³." }),
                (Time, "Time, from an average rate", new Func<Story, double>[] { s => s.Mass / s.Rate, s => s.Mass / 24 * s.Rate },
                    new[] { "grams-not-moles", "times-not-divide" }, new[] { "The rate is in mol·s⁻¹: change the mass of Mg to moles first.", "Δt = Δn ÷ rate." })
            };
            foreach (var k in kinds)
            {
                var item = k; var s = Apart(k.kind, k.slips);
                var q = new Question
                {
                    Concept = k.concept, Marks = 5, Unit = s.Unit, Within = 0.03, Show = () => Fresh(s), Prove = () => { Fresh(s); for (int i = 0; i < 4; i++) Next(); },
                    Ask = s.Equation + ". " + s.Words, Answer = () => s.Answer, Working = () => s.Chain
                };
                for (int i = 0; i < k.slips.Length; i++) { int j = i; q.Slips.Add(new Slip { Code = item.codes[j], Value = () => item.slips[j](s), Help = item.helps[j] }); }
                Questions.Add(q);
            }
        }

        // ---- for the tests
        public Story Now => now;
        public int StepNow => step;
        public string Link(int i) => links[i].Text;
    }
}
