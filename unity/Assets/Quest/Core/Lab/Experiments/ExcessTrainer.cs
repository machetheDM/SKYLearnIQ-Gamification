using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// One trainer for every question in which something is in excess: 14 of the 17 papers from June 2018 to November 2026 ask
    /// one (docs/exam-scenarios/acids-subquestions.md). Two things react; one of them is used up and the rest of the other is
    /// left over. The board on the wall shows the protons that the acid can give against the protons that the base or the solid
    /// can take: the part that sticks out is what is left. The same five steps answer all five unknowns that the papers ask: the
    /// pH of what is left, a starting concentration, a mass, a percentage and an unknown metal.
    /// </summary>
    public class ExcessTrainer : AcidsExperiment
    {
        public const int PhLeft = 0, Concentration = 1, Mass = 2, Percentage = 3, Metal = 4;
        public static readonly string[] Unknowns = { "The pH of what is left", "A starting concentration", "The mass that reacted", "A percentage purity", "An unknown metal" };
        public static readonly string[] Steps =
        {
            "1. Moles of everything you know: n = cV, n = m/M, or n from the pH",
            "2. The ratio from the balanced equation",
            "3. Left over = added − used, or used = added − left over",
            "4. The right volume: the total volume, or the whole flask and not only the sample",
            "5. The unknown: pH, c, m, the percentage or M"
        };

        static readonly string[] Short = { "1. Moles you know: cV, m/M or the pH", "2. The ratio from the equation", "3. Left over = added − used", "4. The total volume, or the whole flask", "5. The unknown: pH, c, m, % or M" };

        /// <summary>One story: an acid in a beaker, and a base solution or a solid that takes its protons.</summary>
        public class Story
        {
            public int Kind; public string Acid = "HCl", Base = "NaOH", Solid = "";
            public int Gives = 1, Takes = 1;                    // protons that one acid gives; protons that one base or solid takes
            public double CA, VA, CB, VB, Mass, M = 100, Titrant, TitrantC, Part = 1;   // mol·dm⁻³, cm³, g, g·mol⁻¹
            public double H => Gives * CA * VA / 1000;          // mol of H₃O⁺ that the acid can give
            public double Taken => Solid == "" ? Takes * CB * VB / 1000 : Takes * Mass / M;
            public double Left => Math.Abs(H - Taken);
            public bool AcidLeft => H > Taken;
            public double Total => VA + (Solid == "" ? VB : 0);
            public double PH => AcidLeft ? -Math.Log10(Left / (Total / 1000)) : 14 + Math.Log10(Left / (Total / 1000));
            public string AcidWords => $"{Num(VA, 0)} cm³ of {Num(CA, 2)} mol·dm⁻³ {Acid}";
            public string OtherWords => Solid == "" ? $"{Num(VB, 0)} cm³ of {Num(CB, 2)} mol·dm⁻³ {Base}" : $"{Num(Mass, 2)} g of {Solid}";
            public string Words => AcidWords + " + " + OtherWords;
        }

        Story now; readonly List<Story> made = new List<Story>();
        double mixed, clock; bool mixing, recorded;
        Prop acidBeaker, baseBeaker, boat, pile, big, meter; Sign display, card, acidName, baseName, takeName, leftName, stepsCard;
        Shape giveBar, takeBar, leftBar, frame, stream1, stream2; Emitter bubbles;
        LabChoice unknown, acid, help;

        public override string Id => "excess-trainer";
        public override string Title => "One reactant in excess: the five steps";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Mix an acid with a base or a solid. Find which one is in excess and how much of it is left, and use the same five steps for any unknown: the pH, a concentration, a mass, a percentage or a metal.";
        public override string[] Method => new[]
        {
            "Choose what the question asks for, and the acid. Read the story on the card.",
            "Mix. The red bar is the H₃O⁺ that the acid can give, and the blue bar is what the base or the solid can take.",
            "The part that sticks out is the reactant in excess: it is left over. Read the pH meter.",
            "Record, then try new numbers, or follow the five steps on the board for the questions."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Amounts of the acid and of the base or the solid"), ("Dependent", "Which reactant is in excess, how much is left, and the pH"),
            ("Controlled", "Temperature (25 °C) and the kind of acid")
        };
        public override string[] Safety => new[] { "Acids and bases are corrosive. Wear goggles, and add the solid slowly so that it doesn't froth over." };
        public override string Model => "Strong acids and strong bases ionise completely, as in your exams. The volumes add when two solutions are mixed. A solid doesn't change the volume. The impurities don't react, and all the carbon dioxide bubbles out.";
        public override string[] DataSheet => new[] { "n = cV and n = m/M", "pH = −log[H₃O⁺]", "Kw = [H₃O⁺][OH⁻] = 1 × 10⁻¹⁴ at 25 °C", "CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂", "Mg(OH)₂ + 2HCl → MgCl₂ + 2H₂O" };

        /// <summary>New numbers for a story of this kind. The answers always come out positive and sensible.</summary>
        public Story Make(int kind, int gives)
        {
            var s = new Story { Kind = kind, Gives = gives, Acid = gives == 2 ? "H₂SO₄" : "HCl" };
            if (kind == PhLeft || kind == Concentration)
            {
                // Either side may be left over. Ba(OH)₂ takes two protons.
                s.Takes = Random.Next(2) + 1; s.Base = s.Takes == 2 ? "Ba(OH)₂" : "NaOH";
                do { s.CA = new[] { 0.1, 0.15, 0.2 }[Random.Next(3)]; s.VA = 10 * Random.Next(3, 7); s.CB = new[] { 0.1, 0.2, 0.25 }[Random.Next(3)]; s.VB = 5 * Random.Next(4, 11); }
                while (s.Left < 0.0008 || s.Left / s.Total * 1000 > 0.2);
            }
            else
            {
                s.CA = 1.0; s.VA = 50; s.Takes = 2;
                // Calcium and barium sulphate don't dissolve, so with H₂SO₄ the solid is a magnesium or zinc compound.
                if (kind == Metal) { var m = gives == 2 ? Metals[Random.Next(2) == 0 ? 0 : 2] : Metals[Random.Next(Metals.Length)]; s.Solid = "MCO₃"; s.M = m.ar + 60; s.Mass = Math.Round(0.001 * Random.Next(10, 18) * s.M, 2); }
                else if (kind == Percentage) { s.Solid = "Mg(OH)₂"; s.M = 58; s.Mass = Math.Round(0.0001 * Random.Next(120, 200) * s.M, 2); }
                else if (gives == 2) { s.Solid = "MgCO₃"; s.M = 84; s.Mass = Math.Round(0.0001 * Random.Next(80, 200) * s.M, 2); }
                else { s.Solid = "CaCO₃"; s.M = 100; s.Mass = Math.Round(0.0001 * Random.Next(80, 200) * s.M, 2); }
                if (gives == 2) s.CA = 0.5;
            }
            return s;
        }
        public static readonly (string name, double ar)[] Metals = { ("magnesium", 24), ("calcium", 40), ("zinc", 65), ("barium", 137) };

        protected override void Build()
        {
            Scene.Look(0, 2.6, 0, 12.4, 0, 6);
            acidBeaker = Scene.Add("Beaker", -2.4, 0, 0); acidBeaker.Tap = "mix";
            baseBeaker = Scene.Add("Beaker", 2.4, 0, 0); baseBeaker.Tap = "mix";
            boat = Scene.Add("WeighBoat", 2.4, 0.05, 0); pile = Scene.Add("CrystalPile"); pile.Scale = 0.6; pile["Crystals"].Colour = "E7E1D3"; boat.Tap = "mix";
            big = Scene.Add("BeakerLarge", 0, 0, 0.1); big.Liquid.Alpha = 0.7;
            meter = Scene.Add("PhMeter", 1.35, 0, -0.9); display = Scene.Display(meter, "Display", 0.24);
            acidName = Scene.Label("", -2.4, 1.35, 0, 0.16, "B91C1C"); baseName = Scene.Label("", 2.4, 1.35, 0, 0.16, "1D4ED8");
            stream1 = Scene.Shape("F3C4C4", 0.7); stream2 = Scene.Shape("BFD3F5", 0.7); stream1.Visible = stream2.Visible = false;
            bubbles = Scene.Emit(new Emitter { At = new V3(0, 0.2, 0.1), Colour = "FFFFFF", Size = 0.035, Life = 1.2, Spread = 0.3, Speed = new V3(0, 0.5, 0), Alpha = 0.8 });

            // The board on the wall.
            frame = Scene.Shape("F1F5F9", 1, true).Panel(BarWide + 0.5, 1.5); frame.At = new V3(BoardX, BoardY - 0.15, BoardZ + 0.03);
            giveBar = Scene.Shape("DC2626", 1, true).Panel(1, 0.26); takeBar = Scene.Shape("2563EB", 1, true).Panel(1, 0.26); leftBar = Scene.Shape("F59E0B", 1, true).Panel(1, 0.1);
            card = Scene.Label("", -1.7, BoardY + 0.75, BoardZ, 0.14, "0F172A"); card.Pixels = 12;
            takeName = Scene.Label("", BoardX, BoardY - 0.68, BoardZ, 0.14, "1D4ED8"); takeName.Pixels = 12;
            leftName = Scene.Label("", BoardX, BoardY - 1.05, BoardZ, 0.15, "B45309"); leftName.Pixels = 12;
            stepsCard = Scene.Label(string.Join("\n", Short), -1.7, BoardY - 0.45, BoardZ, 0.12, "334155"); stepsCard.Pixels = 11;

            unknown = Choice("unknown", "The question asks for", Unknowns, () => Fresh(Make(unknown.Index, acid.Index + 1)));
            acid = Choice("acid", "The acid", new[] { "HCl: monoprotic", "H₂SO₄: diprotic" }, () => Fresh(Make(unknown.Index, acid.Index + 1)));
            var mix = Button("mix", "Mix", Mix, true); mix.Enabled = () => !mixing && mixed < 1; mix.Text = () => mixing ? "Mixing…" : "Mix";
            var fresh = Button("fresh", "New numbers", () => Fresh(Make(unknown.Index, acid.Index + 1))); fresh.Enabled = () => !mixing;
            help = Choice("help", "The five steps on the board", new[] { "Shown", "Hidden" });
            Read("H₃O⁺ the acid can give", () => Num(now.H, 4) + " mol");
            Read("What the other reactant can take", () => mixed >= 1 ? Num(now.Taken, 4) + " mol" : "mix first");
            Read("Left over", () => mixed >= 1 ? $"{Num(now.Left, 4)} mol {(now.AcidLeft ? "H₃O⁺" : "OH⁻")} in {Num(now.Total, 0)} cm³" : "mix first");
            Table.Columns = new[] { new Column("Story"), new Column("In excess"), new Column("Left over", "mol", 4), new Column("pH", "", 2) };
            Table.MaxRows = 8; Table.Needed = 2;
            Fresh(Make(PhLeft, 1));
            Ask();
        }

        const double BarWide = 2.5, BoardX = 1.65, BoardY = 3.6, BoardZ = 0.9;

        void Fresh(Story s)
        {
            now = s; mixed = 0; mixing = false; recorded = false; stream1.Visible = stream2.Visible = false; bubbles.Rate = 0;
            if (unknown != null && unknown.Index != s.Kind) unknown.Index = s.Kind;
            if (acid != null && acid.Index != s.Gives - 1) acid.Index = s.Gives - 1;
            bool solid = s.Solid != "";
            acidBeaker.Liquid.Volume = s.VA; acidBeaker.Liquid.Colour = "F3C4C4"; acidBeaker.Liquid.Alpha = 0.6;
            baseBeaker.Visible = !solid; baseBeaker.Liquid.Volume = solid ? 0 : s.VB; baseBeaker.Liquid.Colour = "BFD3F5"; baseBeaker.Liquid.Alpha = 0.6;
            boat.Visible = pile.Visible = solid; boat.At = new V3(2.4, 0.05, 0); boat.Turn = V3.Zero; pile.At = boat.Anchor("Middle");
            big.Liquid.Volume = 0; display.Text = "–";
            acidName.Text = $"{Num(s.VA, 0)} cm³\n{Num(s.CA, 2)} mol·dm⁻³ {s.Acid}";
            baseName.Text = solid ? $"{Num(s.Mass, 2)} g {s.Solid}" : $"{Num(s.VB, 0)} cm³\n{Num(s.CB, 2)} mol·dm⁻³ {s.Base}";
            card.Text = $"{Unknowns[s.Kind]}\n{s.AcidWords}\n+ {s.OtherWords}";
            Message = solid ? $"The {s.Solid} reacts with the {s.Acid}. Predict: which one will be left over? Then mix." : $"Predict: which one will be left over, the {s.Acid} or the {s.Base}? Then mix.";
        }

        void Mix()
        {
            if (mixing || mixed >= 1) return;
            mixing = true; clock = 0; bool solid = now.Solid != "";
            Then(1.6, k =>
            {
                mixed = 0.999 * k;
                acidBeaker.Liquid.Volume = now.VA * (1 - k); big.Liquid.Volume = now.VA * k + (solid ? 0 : now.VB * k);
                Pour(stream1, acidBeaker.Anchor("Mouth") + new V3(0.35, 0, 0), new V3(-0.2, big.Surface.Y + 0.05, 0.1), 0.03, "F3C4C4"); stream1.Visible = k < 1;
                if (solid) { boat.At = new V3(2.4 - 2.0 * k, 0.05 + 1.5 * Math.Sin(Math.PI * Math.Min(1, k * 1.2)) , 0); boat.Turn = new V3(0, 0, 60 * k); pile.At = boat.Anchor("Middle"); pile.Visible = k < 0.8; }
                else { baseBeaker.Liquid.Volume = now.VB * (1 - k); Pour(stream2, baseBeaker.Anchor("Mouth") - new V3(0.35, 0, 0), new V3(0.2, big.Surface.Y + 0.05, 0.1), 0.03, "BFD3F5"); stream2.Visible = k < 1; }
            });
            Then(() =>
            {
                mixed = 1; mixing = false; stream1.Visible = stream2.Visible = false; boat.At = new V3(2.4, 0.05, 0); boat.Turn = V3.Zero;
                display.Text = Num(now.PH, 2);
                string what = now.AcidLeft ? now.Acid : solid ? now.Solid : now.Base;
                Message = now.AcidLeft
                    ? $"The {what} is in excess: {Num(now.Left, 4)} mol of H₃O⁺ is left over in {Num(now.Total, 0)} cm³, so the pH is {Num(now.PH, 2)}."
                    : $"The {what} is in excess: {Num(now.Left, 4)} mol of OH⁻ is left over in {Num(now.Total, 0)} cm³, so the pH is {Num(now.PH, 2)}.";
            });
        }

        protected override void Tick(double dt)
        {
            StepMoves(dt); clock += dt;
            bubbles.Rate = now.Solid != "" && now.Solid != "Mg(OH)₂" && mixed > 0.4 ? Math.Max(0, 60 - 15 * clock) : 0;
            big.Liquid.Colour = mixed >= 1 ? AcidBase.Universal(now.PH) : "E3E8F0"; big.Liquid.Alpha = 0.7;
            stepsCard.Visible = help.Index == 0;
            Board();
        }

        /// <summary>Red is what the acid can give, blue what the other reactant can take, both in moles of protons. The longer bar is in excess.</summary>
        void Board()
        {
            double most = Math.Max(now.H, now.Taken), unit = BarWide / most, start = BoardX - BarWide / 2, k = Math.Min(1, mixed);
            double g = now.H * unit, t = now.Taken * unit * (mixed > 0 ? 1 : 0.0001);
            giveBar.Scale = new V3(Math.Max(0.001, g), 1, 1); giveBar.At = new V3(start + g / 2, BoardY + 0.2, BoardZ);
            takeBar.Scale = new V3(Math.Max(0.001, t * k), 1, 1); takeBar.At = new V3(start + t * k / 2, BoardY - 0.18, BoardZ); takeBar.Visible = mixed > 0;
            double l = now.Left * unit; leftBar.Visible = mixed >= 1; leftBar.Scale = new V3(Math.Max(0.001, l), 1, 1);
            leftBar.At = new V3(start + Math.Min(g, now.Taken * unit) + l / 2, now.AcidLeft ? BoardY + 0.38 : BoardY - 0.36, BoardZ - 0.01);
            bool solid = now.Solid != "";
            takeName.Text = mixed > 0 ? $"red: {now.Acid} gives {Num(now.H, 4)} mol H₃O⁺\nblue: {(solid ? now.Solid : now.Base)} takes {Num(now.Taken, 4)} mol" : $"red: {now.Acid} gives {Num(now.H, 4)} mol H₃O⁺";
            leftName.Text = mixed >= 1 ? $"orange: {Num(now.Left, 4)} mol {(now.AcidLeft ? "H₃O⁺" : "OH⁻")} left over" : "";
        }

        protected override Cell[] Measure()
        {
            if (mixed < 1) { Message = "Mix first."; return null; }
            if (recorded) { Message = "Already recorded. Try new numbers."; return null; }
            recorded = true;
            string what = now.AcidLeft ? now.Acid : now.Solid != "" ? now.Solid : now.Base;
            return new Cell[] { Unknowns[now.Kind], what, Math.Round(now.Left, 4), Math.Round(now.PH, 2) };
        }

        void Show(Story s) { Fresh(s); }

        void Ask()
        {
            // 1. The five steps with gaps, on fixed numbers.
            var first = new Story { Kind = PhLeft, CA = 0.2, VA = 50, CB = 0.25, VB = 30 };
            Questions.Add(new Question
            {
                Concept = "The five steps", Marks = 5, KeepOrder = true, Show = () => Show(first),
                Ask = "50 cm³ of 0,2 mol·dm⁻³ HCl is mixed with 30 cm³ of 0,25 mol·dm⁻³ NaOH. Fill the gaps to find the pH of the mixture.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[]
                    {
                        "1. Moles | n(HCl) = (0,2)(0,05) = 0,01 mol; n(NaOH) = [0]",
                        "2. Ratio | HCl : NaOH = [1]",
                        "3. Left over | n(HCl) left = [2]",
                        "4. Volume | [H₃O⁺] = n/V = [3]",
                        "5. pH | pH = −log[H₃O⁺] = [4]"
                    },
                    All = new[]
                    {
                        new Gap("0,0075 mol", "7,5 mol", "0,075 mol") { Help = "n = cV, with V in dm³: 30 cm³ = 0,03 dm³." },
                        new Gap("1 : 1", "1 : 2", "2 : 1") { Help = "HCl + NaOH → NaCl + H₂O." },
                        new Gap("0,01 − 0,0075 = 0,0025 mol", "0,01 mol", "0,0075 mol") { Help = "Some of the acid was used by the base. Subtract it." },
                        new Gap("0,0025 ÷ 0,08 = 0,031 mol·dm⁻³", "0,0025 ÷ 0,05 = 0,05 mol·dm⁻³", "0,0025 ÷ 0,03 = 0,083 mol·dm⁻³") { Help = "After mixing, the acid is spread through both volumes: 50 + 30 = 80 cm³." },
                        new Gap("1,51", "1,30", "2,60") { Help = "pH = −log(0,031)." }
                    }
                },
                Why = "The base uses 0,0075 mol of the acid; 0,0025 mol is left in the whole 80 cm³: [H₃O⁺] = 0,031 mol·dm⁻³ and pH = 1,51."
            });

            // 2. Which is in excess, and why we always find that first.
            Questions.Add(new Question
            {
                Concept = "Find the excess first", Marks = 2, Show = () => Show(first),
                Ask = "In every one of these questions, what must you find before you can work out the pH or the unknown?",
                Options = new[] { "Which reactant is in excess, and how many moles of it are left over", "The volume of water that was added", "Which indicator to use", "The mass of the salt that forms" }, Right = 0,
                Why = "Only what is left over sets the pH, and only what was used belongs to the ratio of the equation. So compare the moles with the ratio first.",
                Slips = { new Slip { Option = 3, Code = "salt-mass", Help = "The salt doesn't change the pH of a strong acid and a strong base. What is left of the reactants?" } }
            });

            // 3. The pH when a diprotic acid is left over.
            Story s3; do s3 = Make(PhLeft, 2); while (!s3.AcidLeft || s3.Takes != 1 || s3.CA * s3.VA / 1000 - s3.Taken < 0.0005 || s3.Taken < 0.3 * s3.H);
            made.Add(s3);
            Questions.Add(new Question
            {
                Concept = "The pH of what is left", Marks = 6, Unit = "", WithinAmount = 0.03, Show = () => Show(s3),
                Ask = $"{Num(s3.VA, 0)} cm³ of {Num(s3.CA, 2)} mol·dm⁻³ H₂SO₄ is mixed with {Num(s3.VB, 0)} cm³ of {Num(s3.CB, 2)} mol·dm⁻³ NaOH. Calculate the pH of the mixture. Assume that the volumes add.",
                Answer = () => s3.PH,
                Slips =
                {
                    new Slip { Code = "diprotic-ignored", Value = () => -Math.Log10((s3.CA * s3.VA / 1000 - s3.Taken) / (s3.Total / 1000)), Help = "H₂SO₄ is diprotic: each one gives two H₃O⁺. Double the moles of the acid." },
                    new Slip { Code = "one-volume", Value = () => -Math.Log10(s3.Left / (s3.VA / 1000)), Help = "After mixing, the acid is spread through the TOTAL volume of both solutions." },
                    new Slip { Code = "forgot-subtract", Value = () => -Math.Log10(s3.H / (s3.Total / 1000)), Help = "The base used some of the acid. Subtract what the base took before you find the pH." }
                },
                Working = () => new[] { $"n(H₃O⁺) = 2 × ({Num(s3.CA, 2)})({Num(s3.VA / 1000, 3)}) = {Num(s3.H, 4)} mol", $"n(OH⁻) = ({Num(s3.CB, 2)})({Num(s3.VB / 1000, 3)}) = {Num(s3.Taken, 4)} mol", $"H₃O⁺ left = {Num(s3.H, 4)} − {Num(s3.Taken, 4)} = {Num(s3.Left, 4)} mol", $"[H₃O⁺] = {Num(s3.Left, 4)} ÷ {Num(s3.Total / 1000, 3)} = {Num(s3.Left / s3.Total * 1000, 4)} mol·dm⁻³", $"pH = −log({Num(s3.Left / s3.Total * 1000, 4)}) = {Num(s3.PH, 2)}" }
            });

            // 4. The pH when the base is left over: Ba(OH)₂ gives two OH⁻.
            Story s4; do s4 = Make(PhLeft, 1); while (s4.AcidLeft || s4.Takes != 2 || s4.CB * s4.VB / 1000 - s4.H < 0.0005);
            made.Add(s4);
            Questions.Add(new Question
            {
                Concept = "The pH when the base is left over", Marks = 6, Unit = "", WithinAmount = 0.03, Show = () => Show(s4),
                Ask = $"{Num(s4.VA, 0)} cm³ of {Num(s4.CA, 2)} mol·dm⁻³ HCl is mixed with {Num(s4.VB, 0)} cm³ of {Num(s4.CB, 2)} mol·dm⁻³ Ba(OH)₂. Calculate the pH of the mixture. Assume that the volumes add.",
                Answer = () => s4.PH,
                Slips =
                {
                    new Slip { Code = "pOH-for-pH", Value = () => 14 - s4.PH, Help = "−log[OH⁻] is the pOH. Use Kw, or pH = 14 − pOH." },
                    new Slip { Code = "one-volume", Value = () => 14 + Math.Log10(s4.Left / (s4.VB / 1000)), Help = "After mixing, the base is spread through the TOTAL volume of both solutions." },
                    new Slip { Code = "two-oh-ignored", Value = () => 14 + Math.Log10(Math.Abs(s4.CB * s4.VB / 1000 - s4.H) / (s4.Total / 1000)), Help = "Each Ba(OH)₂ gives two OH⁻. Double the moles of the base." }
                },
                Working = () => new[] { $"n(H₃O⁺) = ({Num(s4.CA, 2)})({Num(s4.VA / 1000, 3)}) = {Num(s4.H, 4)} mol", $"n(OH⁻) = 2 × ({Num(s4.CB, 2)})({Num(s4.VB / 1000, 3)}) = {Num(s4.Taken, 4)} mol", $"OH⁻ left = {Num(s4.Taken, 4)} − {Num(s4.H, 4)} = {Num(s4.Left, 4)} mol", $"[OH⁻] = {Num(s4.Left, 4)} ÷ {Num(s4.Total / 1000, 3)} = {Num(s4.Left / s4.Total * 1000, 4)} mol·dm⁻³", $"[H₃O⁺] = 1 × 10⁻¹⁴ ÷ {Num(s4.Left / s4.Total * 1000, 4)}, so pH = {Num(s4.PH, 2)}" }
            });

            // 5. Backwards: the final pH is given, find the starting concentration of the base.
            var s5 = new Story { Kind = Concentration, CA = 0.3, VA = 50, VB = 50 };
            double ph5 = new[] { 1.2, 1.3, 1.5 }[Random.Next(3)], c5 = Math.Pow(10, -ph5), left5 = c5 * 0.1; s5.CB = (s5.H - left5) / 0.05; made.Add(s5);
            Questions.Add(new Question
            {
                Concept = "Backwards: a starting concentration", Marks = 6, Unit = "mol·dm⁻³", Within = 0.02, Show = () => Show(s5),
                Ask = $"50 cm³ of 0,3 mol·dm⁻³ HCl is mixed with 50 cm³ of NaOH of unknown concentration. The pH of the mixture is {Num(ph5, 1)}. Calculate the starting concentration of the NaOH.",
                Answer = () => s5.CB,
                Slips =
                {
                    new Slip { Code = "one-volume", Value = () => (s5.H - c5 * 0.05) / 0.05, Help = "The acid that is left is in the TOTAL volume, 100 cm³, not 50 cm³." },
                    new Slip { Code = "left-for-used", Value = () => left5 / 0.05, Help = "That is the acid that is LEFT. The base used the acid added minus the acid left." }
                },
                Working = () => new[] { $"[H₃O⁺] = 10^(−{Num(ph5, 1)}) = {Num(c5, 4)} mol·dm⁻³", $"H₃O⁺ left = ({Num(c5, 4)})(0,1) = {Num(left5, 5)} mol", "n(HCl) added = (0,3)(0,05) = 0,015 mol", $"n(NaOH) = used = 0,015 − {Num(left5, 5)} = {Num(s5.H - left5, 5)} mol", $"c(NaOH) = {Num(s5.H - left5, 5)} ÷ 0,05 = {Num(s5.CB, 3)} mol·dm⁻³" }
            });

            // 6. A mass: marble in excess acid, the excess titrated.
            double vn6 = 2 * Random.Next(10, 21), left6 = 0.5 * vn6 / 1000, used6 = 0.05 - left6, m6 = used6 / 2 * 100;
            var s6 = new Story { Kind = Mass, CA = 1, VA = 50, Solid = "CaCO₃", Takes = 2, M = 100, Mass = Math.Round(m6, 2) }; made.Add(s6);
            Questions.Add(new Question
            {
                Concept = "Backwards: the mass that reacted", Marks = 6, Unit = "g", Within = 0.02, Show = () => Show(s6),
                Ask = $"Marble chips (CaCO₃) react with 50 cm³ of 1,0 mol·dm⁻³ HCl, which is in excess: CaCO₃ + 2HCl → CaCl₂ + H₂O + CO₂. The acid that is left needs {Num(vn6, 0)} cm³ of 0,5 mol·dm⁻³ NaOH. Calculate the mass of CaCO₃ that reacted.",
                Answer = () => m6,
                Slips =
                {
                    new Slip { Code = "forgot-subtract", Value = () => left6 / 2 * 100, Help = "The titration gives the acid that is LEFT. The marble used the acid added minus the acid left." },
                    new Slip { Code = "wrong-ratio", Value = () => used6 * 100, Help = "CaCO₃ : HCl = 1 : 2. There is half as much CaCO₃ as HCl used." }
                },
                Working = () => new[] { "n(HCl) added = (1,0)(0,05) = 0,05 mol", $"n(HCl) left = n(NaOH) = (0,5)({Num(vn6 / 1000, 3)}) = {Num(left6, 4)} mol", $"n(HCl) used = 0,05 − {Num(left6, 4)} = {Num(used6, 4)} mol", $"n(CaCO₃) = ½ × {Num(used6, 4)} = {Num(used6 / 2, 4)} mol", $"m = nM = {Num(used6 / 2, 4)} × 100 = {Num(m6, 2)} g" }
            });

            // 7. A percentage, with only a sample of a larger flask titrated.
            double va7 = 2 * Random.Next(9, 18), part7 = 0.2 * va7 / 1000, left7 = 10 * part7, used7 = 0.1 - left7, mg7 = used7 / 2 * 58, pct7 = mg7 / 2.0 * 100;
            var s7 = new Story { Kind = Percentage, CA = 1, VA = 100, Solid = "Mg(OH)₂", Takes = 2, M = 58, Mass = Math.Round(mg7, 2) }; made.Add(s7);
            Questions.Add(new Question
            {
                Concept = "Backwards: a percentage purity", Marks = 7, Unit = "%", Within = 0.02, Show = () => Show(s7),
                Ask = $"2,0 g of an impure antacid powder that contains Mg(OH)₂ reacts with 100 cm³ of 1,0 mol·dm⁻³ HCl, which is in excess: Mg(OH)₂ + 2HCl → MgCl₂ + 2H₂O. The solution is made up to 250 cm³ in a volumetric flask, and 25 cm³ of it needs {Num(va7, 0)} cm³ of 0,2 mol·dm⁻³ NaOH. Calculate the percentage of Mg(OH)₂ in the powder. M(Mg(OH)₂) = 58 g·mol⁻¹.",
                Answer = () => pct7,
                Slips =
                {
                    new Slip { Code = "sample-only", Value = () => (0.1 - part7) / 2 * 58 / 2.0 * 100, Help = "Only 25 cm³ of the 250 cm³ was titrated. The whole flask holds ten times as much acid." },
                    new Slip { Code = "forgot-subtract", Value = () => left7 / 2 * 58 / 2.0 * 100, Help = "That is the acid that is LEFT. The powder used the acid added minus the acid left." },
                    new Slip { Code = "wrong-ratio", Value = () => used7 * 58 / 2.0 * 100, Help = "Mg(OH)₂ : HCl = 1 : 2. There is half as much Mg(OH)₂ as HCl used." }
                },
                Working = () => new[] { "n(HCl) added = (1,0)(0,1) = 0,1 mol", $"In 25 cm³: n(HCl) = n(NaOH) = (0,2)({Num(va7 / 1000, 3)}) = {Num(part7, 4)} mol; in 250 cm³: {Num(left7, 3)} mol", $"n(HCl) used = 0,1 − {Num(left7, 3)} = {Num(used7, 3)} mol, so n(Mg(OH)₂) = {Num(used7 / 2, 4)} mol", $"m = nM = {Num(used7 / 2, 4)} × 58 = {Num(mg7, 2)} g", $"Percentage = {Num(mg7, 2)} ÷ 2,0 × 100 = {Num(pct7, 1)} %" }
            });

            // 8 and 9. An unknown metal, from the pH of what is left.
            var (metal, ar) = Metals[Random.Next(Metals.Length)];
            double ph8 = new[] { 1.0, 1.3 }[Random.Next(2)], left8 = Math.Pow(10, -ph8) * 0.1, n8 = (0.05 - left8) / 2, mass8 = Math.Round(n8 * (ar + 60), 2);
            var s8 = new Story { Kind = Metal, CA = 0.5, VA = 100, Solid = "MCO₃", Takes = 2, M = ar + 60, Mass = mass8 }; made.Add(s8);
            Questions.Add(new Question
            {
                Concept = "Backwards: the molar mass of an unknown carbonate", Marks = 6, Unit = "g·mol⁻¹", Within = 0.02, Show = () => Show(s8),
                Ask = $"{Num(mass8, 2)} g of a pure carbonate, MCO₃, reacts with 100 cm³ of 0,5 mol·dm⁻³ HCl, which is in excess: MCO₃ + 2HCl → MCl₂ + H₂O + CO₂. Afterwards the pH of the solution is {Num(ph8, 1)}. Take the volume as 100 cm³. Calculate the molar mass of MCO₃.",
                Answer = () => mass8 / n8,
                Slips =
                {
                    new Slip { Code = "wrong-ratio", Value = () => mass8 / (0.05 - left8), Help = "MCO₃ : HCl = 1 : 2. There are half as many moles of MCO₃ as of HCl used." },
                    new Slip { Code = "left-for-used", Value = () => mass8 / (left8 / 2), Help = "The pH gives the acid that is LEFT. The carbonate used the acid added minus the acid left." }
                },
                Working = () => new[] { $"[H₃O⁺] = 10^(−{Num(ph8, 1)}) = {Num(left8 * 10, 4)} mol·dm⁻³, so H₃O⁺ left = {Num(left8, 4)} mol", "n(HCl) added = (0,5)(0,1) = 0,05 mol", $"n(HCl) used = 0,05 − {Num(left8, 4)} = {Num(0.05 - left8, 4)} mol, n(MCO₃) = {Num(n8, 4)} mol", $"M = m ÷ n = {Num(mass8, 2)} ÷ {Num(n8, 4)} = {Num(mass8 / n8, 0)} g·mol⁻¹" }
            });
            var names = Metals.Select(x => char.ToUpperInvariant(x.name[0]) + x.name.Substring(1)).ToArray();
            Questions.Add(new Question
            {
                Concept = "Name the metal from its carbonate", Marks = 2, Show = () => Show(s8),
                Ask = "Use your molar mass of MCO₃. CO₃ has a molar mass of 60 g·mol⁻¹. Which metal is M?",
                Options = names, Right = Array.IndexOf(Metals.Select(x => x.name).ToArray(), metal),
                Why = $"M(MCO₃) − 60 = {Num(ar + 60, 0)} − 60 = {Num(ar, 0)} g·mol⁻¹, the relative atomic mass of {metal}."
            });
        }

        // ---- for the tests
        public Story Now => now;
        public IReadOnlyList<Story> Made => made;
        public double Mixed => mixed;
    }
}
