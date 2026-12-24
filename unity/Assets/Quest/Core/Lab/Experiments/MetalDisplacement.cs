using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Metals in solutions of other metals' ions. A metal reduces the ions of any metal with a higher reduction potential.
    /// One strip goes into five boiling tubes, one after the other.
    /// </summary>
    public class MetalDisplacement : Experiment
    {
        static readonly string[] MetalNames = { "Zinc", "Copper", "Iron", "Magnesium" };
        static readonly string[] IonNames = { "Cu²⁺", "Ag⁺", "Zn²⁺", "Fe²⁺", "Mg²⁺" };
        static readonly string[] Salts = { "CuSO₄", "AgNO₃", "ZnSO₄", "FeSO₄", "MgSO₄" };

        class Tube
        {
            public Prop Glass, Strip; public Metal Ion; public Sign Mark; public Emitter Bubbles, Bits;
            public bool Dipped, Recorded; public double Sunk, Done; public string Guess = "";
        }

        readonly Tube[] tubes = new Tube[5];
        LabChoice metal, solution, guess;
        int right, asked;

        public override string Id => "metal-displacement";
        public override string Title => "Metals in solutions of other metal ions";
        public override string Topic => "Electrochemical reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Put metals in order of how strongly they reduce other metal ions.";
        public override string[] Method => new[]
        {
            "Choose a metal and a solution.", "Predict: will a reaction take place?", "Dip the metal strip into the tube. Watch the strip and the colour of the solution for 20 minutes.",
            "Record what you see. Do this for at least six pairs, with more than one metal."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "Metal, and metal ion in the solution"), ("Dependent", "Whether a reaction can be seen"), ("Controlled", "Volume and concentration of the solutions, size of the strips, time") };
        public override string[] Safety => new[] { "Silver nitrate stains skin and clothes. Wear gloves and goggles.", "Copper(II) sulphate is harmful if swallowed and harms water life. Pour it into the waste bottle.", "Keep flames away: magnesium also makes a little hydrogen with the solutions." };
        public override string Model => "Twenty minutes pass in about seven seconds. All the strips are clean. Real strips have an oxide layer that you must sand off, and some deposits look darker than here.";
        public override string[] DataSheet => new[] { "Mg²⁺ + 2e⁻ ⇌ Mg: −2,36 V", "Zn²⁺ + 2e⁻ ⇌ Zn: −0,76 V", "Fe²⁺ + 2e⁻ ⇌ Fe: −0,44 V", "Cu²⁺ + 2e⁻ ⇌ Cu: +0,34 V", "Ag⁺ + e⁻ ⇌ Ag: +0,80 V", "M(Cu) = 63,5 g·mol⁻¹; M(Ag) = 108 g·mol⁻¹" };

        protected override void Build()
        {
            Scene.Look(0, 1.35, 0, 6.6, 6, 9);
            var rack = Scene.Add("RedoxRack");
            for (int i = 0; i < 5; i++)
            {
                var at = rack.Anchor("Tube" + (i + 1));
                var t = tubes[i] = new Tube { Ion = Redox.Metals.First(m => m.Ion == IonNames[i]) };
                t.Glass = Scene.Add("RedoxTube", at.X, at.Y, at.Z); t.Glass.Liquid.Volume = 45;
                t.Strip = Scene.Add("RedoxStrip", at.X, 2, at.Z, 18); t.Strip.Tap = "dip";
                Scene.Label(Salts[i], at.X, 0.12, -0.42, 0.15);
                t.Mark = Scene.Label("", at.X, -0.1, -0.42, 0.11, "166534");
                t.Bubbles = Scene.Emit(new Emitter { At = new V3(at.X, 0.25, at.Z), Size = 0.013, Life = 2.4, Spread = 0.08, Speed = new V3(0, 0.4, 0), Ceiling = 0.97, Alpha = 0.8 });
                t.Bits = Scene.Emit(new Emitter { At = new V3(at.X, 0.5, at.Z), Size = 0.014, Life = 3, Spread = 0.1, Speed = new V3(0, -0.15, 0), Floor = 0.17, Alpha = 1 });
            }
            metal = Choice("metal", "Metal strip", MetalNames, Fresh);
            solution = Choice("solution", "Solution", Salts, () => { guess.Index = 0; Message = Now.Dipped ? "The strip is already in this tube. Choose another solution, or another metal." : "Make your prediction."; });
            guess = Choice("guess", "Will a reaction take place?", new[] { "Not chosen", "Yes", "No" }, () => { if (guess.Index > 0) Message = "Now dip the strip."; });
            guess.Enabled = () => !Now.Dipped;
            Button("dip", "Dip the strip", Dip, true).Enabled = () => guess.Index > 0 && !Now.Dipped;
            Read("Time in the solution", () => Num(Math.Floor(Now.Done * 20), 0) + " min");
            Read("Right predictions", () => $"{right} of {asked}");
            Table.Columns = new[] { new Column("Metal"), new Column("Solution"), new Column("Predicted"), new Column("What you saw") };
            Table.Needed = 6; Table.MaxRows = 20;
            Fresh();
            Message = "Choose a metal and a solution. Then predict what will happen.";
            Ask(); Questions.Shuffle(Random);
        }

        Metal Strip => Redox.Metals.First(m => m.Name == metal.Picked);
        Tube Now => tubes[solution.Index];
        static bool Reacts(Metal strip, Metal ion) => strip.Potential < ion.Potential - 1e-9;

        void Fresh()
        {
            foreach (var t in tubes) { t.Dipped = t.Recorded = false; t.Sunk = t.Done = 0; t.Guess = ""; t.Bubbles.Clear(); t.Bits.Clear(); t.Mark.Text = ""; }
            if (guess != null) guess.Index = 0;
            Message = $"New tubes and clean {Strip.Name.ToLowerInvariant()} strips.";
        }

        void Dip()
        {
            Now.Dipped = true; Now.Guess = guess.Picked; asked++;
            bool yes = Reacts(Strip, Now.Ion);
            if (yes == (guess.Index == 1)) right++;
            Message = "Watch the strip and the solution.";
        }

        protected override void Tick(double dt)
        {
            for (int i = 0; i < 5; i++)
            {
                var t = tubes[i]; bool here = i == solution.Index, was = t.Done >= 1;
                if (t.Dipped) { t.Sunk = Math.Min(1, t.Sunk + dt * 1.6); if (t.Sunk >= 1) t.Done = Math.Min(1, t.Done + dt / 7); }
                if (!was && t.Done >= 1) Message = "Twenty minutes have passed. Record what you see.";
                Draw(t, here, dt);
            }
        }

        void Draw(Tube t, bool here, double dt)
        {
            var strip = t.Strip; Metal m = Strip, ion = t.Ion; bool reacts = Reacts(m, ion) && t.Dipped;
            strip.Visible = t.Dipped || here;
            double down = t.Sunk * t.Sunk * (3 - 2 * t.Sunk);
            strip.At = new V3(t.Glass.At.X, 1.14 - 1.02 * down, t.Glass.At.Z);
            strip["Metal"].Colour = m.Colour;
            // The deposit shows at once and then thickens.
            double p = reacts ? t.Done : 0, cover = 1 - Math.Exp(-p * 7);
            bool silver = ion.Symbol == "Ag";
            strip["Metal"].Scale = new V3(1, 1, 1);
            strip["Coat"].Visible = p > 0.005; strip["Needles"].Visible = silver && p > 0.03;
            strip["Coat"].Scale = new V3(0.93 + 0.12 * p, 0.97, 0.68 + 0.75 * p);
            string deposit = ion.Symbol == "Cu" ? "B0572B" : silver ? "8E949A" : ion.Symbol == "Fe" ? "3C4045" : "6C737A";
            strip["Coat"].Colour = Mix(ion.Symbol == "Cu" ? "5E3420" : m.Colour, deposit, cover);
            strip["Needles"].Scale = new V3(0.8 + 0.45 * p, 1, 0.6 + 1.9 * p); strip["Needles"].Colour = "CED4D9";
            // Its own ions take the place of the ones that are reduced.
            t.Glass.Liquid.Colour = Mix(ion.Solution, m.Symbol == "Cu" ? "7FC0EC" : m.Symbol == "Fe" ? "D3E6CB" : "DCECF4", 1 - Math.Exp(-p * 2.6));
            // Colourless solutions are clearer than coloured ones.
            double strong = ion.Symbol == "Cu" ? 0.62 : ion.Symbol == "Fe" ? 0.45 : 0.26, later = m.Symbol == "Cu" && reacts ? 0.5 : m.Symbol == "Fe" && reacts ? 0.36 : 0.26;
            t.Glass.Liquid.Alpha = strong + (later - strong) * (1 - Math.Exp(-p * 2.6)); t.Glass.Liquid.Volume = 45 + 5 * down;
            t.Bubbles.Rate = m.Symbol == "Mg" && t.Dipped && t.Sunk >= 1 ? 14 * (1 - 0.6 * t.Done) : 0;
            t.Bits.Colour = deposit; t.Bits.Rate = reacts && ion.Symbol != "Ag" && t.Done > 0.25 && t.Done < 1 ? 5 : 0;
        }

        string Seen(Metal m, Metal ion)
        {
            string gas = m.Symbol == "Mg" ? ", some bubbles" : "";
            if (!Reacts(m, ion)) return m.Symbol == "Mg" ? "A few bubbles, no coat" : "No change";
            switch (ion.Symbol)
            {
                case "Cu": return (m.Symbol == "Fe" ? "Red-brown coat, blue turns pale green" : "Red-brown coat, blue fades") + gas;
                case "Ag": return (m.Symbol == "Cu" ? "Silver crystals, solution turns blue" : "Silver-grey crystals") + gas;
                case "Fe": return "Dark grey coat, green fades" + gas;
                default: return "Grey coat" + gas;
            }
        }

        protected override Cell[] Measure()
        {
            var t = Now;
            if (!t.Dipped) { Message = "Predict first, and then dip the strip."; return null; }
            if (t.Done < 1) { Message = "Wait until the 20 minutes have passed."; return null; }
            if (t.Recorded || Table.Rows.Any(r => r[0].Text == Strip.Name && r[1].Text == solution.Picked)) { Message = "You have already recorded this pair."; return null; }
            t.Recorded = true;
            bool reacts = Reacts(Strip, t.Ion), good = reacts == (t.Guess == "Yes");
            t.Mark.Text = reacts ? "reaction" : "no change"; t.Mark.Colour = reacts ? "166534" : "475569";
            Message = good ? "Your prediction was right. Choose the next pair." : "That was not what you predicted. Look for a pattern before the next one.";
            return new Cell[] { Strip.Name, solution.Picked, t.Guess, Seen(Strip, t.Ion) };
        }

        void Ask()
        {
            double copper = Math.Round(0.4 + 0.05 * Random.Next(0, 9), 2);       // g of copper that dissolves
            double silver = copper / 63.5 * 2 * 108;
            Questions.Add(new Question
            {
                Concept = "Order of the metals", Marks = 2, Ask = "Use your results. Which order goes from the strongest to the weakest reducing agent?",
                Options = new[] { "Mg, Zn, Fe, Cu", "Cu, Fe, Zn, Mg", "Mg, Fe, Zn, Cu", "Zn, Mg, Cu, Fe" }, Right = 0,
                Why = "Magnesium reduces the ions of all the others. Copper reduces only silver ions. A stronger reducing agent has a more negative reduction potential.",
                Slips = { new Slip { Option = 1, Code = "series-reversed", Help = "The strongest reducing agent is the metal that reacted in the most solutions." }, new Slip { Option = 2, Code = "zinc-iron-swapped", Help = "Compare zinc in FeSO₄ with iron in ZnSO₄." } }
            });
            Questions.Add(new Question
            {
                Concept = "Why the blue fades", Marks = 2, Ask = "Zinc stands in copper(II) sulphate. Why does the blue colour fade?",
                Options = new[] { "Cu²⁺ ions gain electrons and become copper metal", "Cu²⁺ ions lose electrons and become copper metal", "The zinc absorbs the blue colour", "The sulphate ions are used up" }, Right = 0,
                Why = "Cu²⁺ ions make the solution blue. Each one gains two electrons from zinc: Cu²⁺ + 2e⁻ → Cu. Fewer Cu²⁺ ions give a paler blue.",
                Slips = { new Slip { Option = 1, Code = "reduction-as-loss", Help = "Cu²⁺ is positive. Must it gain or lose electrons to become neutral?" }, new Slip { Option = 3, Code = "spectator-ion", Help = "Sulphate ions are colourless and do not react here. Which ion is blue?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Net ionic equation", Marks = 2, Ask = "Choose the balanced net ionic equation for copper in silver nitrate.",
                Options = new[] { "Cu + 2Ag⁺ → Cu²⁺ + 2Ag", "Cu + Ag⁺ → Cu²⁺ + Ag", "Cu²⁺ + 2Ag → Cu + 2Ag⁺", "Cu + NO₃⁻ → CuNO₃" }, Right = 0,
                Why = "Copper loses two electrons, and each silver ion gains one. So one copper atom reduces two silver ions.",
                Slips = { new Slip { Option = 1, Code = "charge-not-balanced", Help = "Add up the charges on each side." }, new Slip { Option = 2, Code = "reaction-reversed", Help = "Which metal appeared on the strip?" } }
            });
            Questions.Add(new Question
            {
                Concept = "The oxidising agent", Marks = 1, Ask = "Which substance is the oxidising agent when copper reacts with silver nitrate?",
                Options = new[] { "Ag⁺", "Cu", "Ag", "Cu²⁺" }, Right = 0, Why = "The oxidising agent takes electrons and is reduced. Ag⁺ takes electrons from copper."
            });
            Questions.Add(new Question
            {
                Concept = "Mass of silver", Marks = 4, Unit = "g", Within = 0.02, Ask = $"In one tube {Num(copper)} g of copper dissolves in excess silver nitrate. Calculate the mass of silver that forms.",
                Answer = () => silver,
                Slips = { new Slip { Code = "mole-ratio", Value = () => silver / 2, Help = "Look at the balanced equation. How many moles of silver form for each mole of copper?" }, new Slip { Code = "ratio-upside-down", Value = () => silver / 4, Help = "The ratio is the other way round." }, new Slip { Code = "same-mass", Value = () => copper, Help = "Moles are in a ratio, not grams. Change the mass to moles first." } },
                Working = () => new[] { $"n(Cu) = m / M = {Num(copper)} ÷ 63,5 = {Num(copper / 63.5, 4)} mol", $"n(Ag) = 2 × n(Cu) = {Num(copper / 63.5 * 2, 4)} mol", $"m(Ag) = nM = {Num(copper / 63.5 * 2, 4)} × 108 = {Num(silver, 2)} g" }
            });
            Questions.Add(new Question
            {
                Concept = "Safe containers", Marks = 2, Ask = "A farm mixes copper(II) sulphate spray. Which bucket will the solution damage least?",
                Options = new[] { "A plastic bucket", "A galvanised (zinc-coated) bucket", "A steel bucket", "An aluminium bucket" }, Right = 0,
                Why = "Zinc, iron and aluminium all reduce Cu²⁺ ions. The bucket would dissolve and copper would coat it. Plastic is not a reducing agent.",
                Slips = { new Slip { Option = 1, Code = "galvanised-safe", Help = "You saw zinc in this solution. What happened to the zinc?" }, new Slip { Option = 2, Code = "steel-safe", Help = "Steel is mostly iron. What did iron do in this solution?" } }
            });
        }
    }
}
