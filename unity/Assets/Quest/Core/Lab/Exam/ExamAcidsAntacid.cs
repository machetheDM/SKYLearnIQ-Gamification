using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A back titration. A tablet of calcium carbonate and magnesium hydroxide reacts with a known amount of acid, and
    /// sodium hydroxide solution finds how much acid is left. One bead on the board is 0,001 mol of HCl.
    /// </summary>
    public class ExamAcidsAntacid : AcidsProblem
    {
        // cm³ and mol·dm⁻³ of acid, cm³ and mol·dm⁻³ of NaOH, moles of CaCO₃ for each mole of Mg(OH)₂, mmol of Mg(OH)₂
        static readonly (double va, double ca, double vb, double cb, int ratio, int mg)[] sets =
        { (40, 0.5, 20, 0.4, 1, 3), (60, 0.3, 24, 0.25, 2, 2), (40, 0.6, 25, 0.32, 3, 2), (60, 0.4, 20, 0.3, 2, 3), (50, 0.4, 16, 0.25, 3, 2) };
        double va, ca, vb, cb; int ratio, mg;
        double Added => va * ca / 1000;
        double Left => vb * cb / 1000;
        double Used => Added - Left;
        double Mass => Used / (2 * ratio + 2) * ratio * 100;        // g of CaCO₃

        Prop flask, tablet; AcidsMoles board; AcidsBurette burette; Emitter gas;
        Question added, left, used, mass;
        static readonly V3 Here = new V3(0.75, 0.02, -0.5), Under = new V3(2.5, 0.06, 0);
        static readonly string[] ratios = { "", "equal numbers of moles of the two bases", "twice as many moles of CaCO<sub>3</sub> as of Mg(OH)<sub>2</sub>", "three times as many moles of CaCO<sub>3</sub> as of Mg(OH)<sub>2</sub>" };

        public override string Id => "exam-acids-antacid";
        public override string Title => "An antacid tablet and the acid that is left over";
        public override string Aim => "Add more acid than a tablet can use, then titrate what is left. Work back to the mass of base in the tablet.";
        public override string[] Problem => new[]
        {
            $"An antacid tablet contains only two bases: calcium carbonate, CaCO<sub>3</sub>, and magnesium hydroxide, Mg(OH)<sub>2</sub>. It has {ratios[ratio]}.",
            $"Naledi drops one tablet into {Num(va)} cm³ of a {Num(ca)} mol·dm⁻³ hydrochloric acid solution, HCl(aq). The acid is in excess. Both bases react completely:",
            "CaCO<sub>3</sub>(s) + 2HCl(aq) → CaCl<sub>2</sub>(aq) + CO<sub>2</sub>(g) + H<sub>2</sub>O(l)   and   Mg(OH)<sub>2</sub>(s) + 2HCl(aq) → MgCl<sub>2</sub>(aq) + 2H<sub>2</sub>O(l)",
            $"She then titrates the acid that is left in the flask. It is neutralised by exactly {Num(vb)} cm³ of a {Num(cb)} mol·dm⁻³ sodium hydroxide solution: HCl(aq) + NaOH(aq) → NaCl(aq) + H<sub>2</sub>O(l)"
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P2, question 7.4", "NSC November 2023 P2, question 7", "NSC May/June 2021 P2, question 7.3", "NSC November 2020 P2, question 7.2" };
        public override string Model => "Real tablets also contain sugar, flavour and binder. All the carbon dioxide leaves the flask, and the indicator changes at exactly pH 7. The tablet dissolves faster than a real one.";
        public override string[] DataSheet => new[] { "c = n/V", "n = m/M", "M(CaCO<sub>3</sub>) = 100 g·mol⁻¹", "M[Mg(OH)<sub>2</sub>] = 58 g·mol⁻¹" };

        protected override void Build()
        {
            (va, ca, vb, cb, ratio, mg) = sets[Random.Next(sets.Length)];
            Scene.Look(-0.4, 2.62, 0, 10.1, 3, 7);
            board = new AcidsMoles(Scene, -1.2, 1.25);
            burette = new AcidsBurette(Scene, Under.X, 1.24, 0, 0.75, "E8F1F8");
            Scene.Add("Tile", Under.X, 0, 0).Scale = 0.85;
            flask = Scene.Add("Flask", Here.X, Here.Y, Here.Z); flask.Scale = 0.88; flask.Liquid.Alpha = 0.75; flask.Tap = "play";
            tablet = Scene.Add("AcidsTablet"); tablet.Tap = "play"; tablet.Scale = 0.62;
            var pack = Scene.Add("AcidsTabletBox", -3.1, 0, -0.35, -8); Scene.Display(pack, "Label", 0.17, "9D174D").Text = "ANTACID\nTABLETS";
            var acid = Scene.Add("Bottle", -1.75, 0, 0.1); Scene.Display(acid, "Label", 0.115).Text = $"HCl\n{Num(ca)}\nmol·dm⁻³";
            var alkali = Scene.Add("Bottle", -0.65, 0, 0.1); Scene.Display(alkali, "Label", 0.115).Text = $"NaOH\n{Num(cb)}\nmol·dm⁻³";
            gas = Scene.Emit(new Emitter { Size = 0.022, Colour = "FFFFFF", Speed = new V3(0, 0.5, 0), Spread = 0.13, Wander = 0.1, Life = 1.2, Alpha = 0.95 });
            Ask();
            Story((2, "Tablet and acid", "The flask holds more HCl than the tablet can use. Every red bead on the board is some of that HCl. Press Play."),
                (5, "Tablet reacts", "The bases in the tablet use up some of the acid. Each CaCO₃ and each Mg(OH)₂ takes 2 HCl. Bubbles of CO₂ leave."),
                (2.5, "Acid left over", "The tablet is gone, but red beads are left: this acid is in excess. The indicator is still yellow."),
                (5, "NaOH runs in", "Now NaOH reacts with the acid that is left, one to one."),
                (2, "End point", "The last of the acid is used up. The indicator turns green."));
        }

        protected override void Pose(double dt)
        {
            double drop = Clamp(Part(1) / 0.28), eaten = Part(1, 0.3, 0.97), move = Part(2, 0.35, 0.95), run = Clamp((Part(3) - 0.06) / 0.94);
            Carry(flask, Here, Under, move, 0.15);
            V3 rest0 = new V3(-0.35, 0.02, -1.15), over = Here + V3.Up * 1.6;
            tablet.At = drop < 0.65 ? V3.Lerp(rest0, over, drop / 0.65) + V3.Up * (0.6 * Math.Sin(drop / 0.65 * Math.PI)) : V3.Lerp(over, Here + V3.Up * 0.06, Math.Pow((drop - 0.65) / 0.35, 2));
            tablet.Turn = new V3(-20 * Math.Sin(drop * Math.PI), 0, 0); double size = Math.Pow(1 - eaten, 0.6); tablet.Visible = eaten < 0.98; tablet["Tablet"].Scale = new V3(size, size, size); tablet["Line"].Visible = eaten < 0.05;
            double n = Used * eaten, b = Left * run, volume = va + vb * run;
            flask.Liquid.Volume = volume; double ph = AcidBase.PH((n + b) / volume * 1000, Added / volume * 1000);
            flask.Liquid.Colour = Indicator.BromothymolBlue.Colour(ph);
            gas.At = tablet.At + V3.Up * 0.05; gas.Ceiling = flask.Surface.Y; gas.Rate = eaten > 0 && eaten < 0.98 ? 45 : 0;
            double start = 0.6; burette.Set(start + vb * run, run <= 0 || run >= 1 ? 0 : run > 0.93 ? 0.3 : 1, flask.Surface + V3.Up * 0.02);

            Scene.Dots.Clear();
            bool real = used.Closed; int total = real ? (int)Math.Round(Added * 1000) : 20, ca2 = real ? ratio * mg : 4, mg2 = real ? mg : 3, rest = real ? (int)Math.Round(Left * 1000) : 6, gone = total - rest;
            board.Begin(total, real ? "1 red bead = 0,001 mol of HCl" : "The number of beads is not to scale");
            var from = Here + V3.Up * 0.5;
            board.Top(total, AcidsMoles.Acid, 1, null,
                new AcidsMoles.Team { Units = ca2, Links = 2, Lump = true, Colour = "B45309", Go = Clamp(eaten * (ca2 + mg2) / ca2), From = from },
                new AcidsMoles.Team { Units = mg2, Links = 2, Colour = AcidsMoles.Base, Core = "16A34A", Go = Clamp((eaten * (ca2 + mg2) - ca2) / mg2), From = from },
                new AcidsMoles.Team { Units = rest, Colour = AcidsMoles.Titrant, Go = run, From = Under + V3.Up * 1.3 });
            board.Span(0, 0, total, true, "HCl added: " + (added.Closed ? Num(Added, 4) : "?") + " mol", AcidsMoles.Ink);
            if (StepNow >= 2) { board.Span(1, 0, gone, false, "used by the tablet\n" + (used.Closed ? Num(Used, 4) : "?") + " mol", "B45309"); board.Span(2, gone, total, false, "left over\n" + (left.Closed ? Num(Left, 4) : "?") + " mol", "7C3AED"); }
            Tell();
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Lowry-Brønsted base", Marks = 2, Ask = "Define a base in terms of the Lowry-Brønsted theory.",
                Options = new[] { "A base is a proton (H<sup>+</sup> ion) acceptor", "A base is a proton (H<sup>+</sup> ion) donor", "A base is a substance that forms hydroxide ions (OH<sup>−</sup>) in water", "A base is a substance with a pH greater than 7" },
                Why = "Lowry and Brønsted looked at the proton: an acid gives it and a base takes it. In the tablet, CO₃²⁻ and OH⁻ take protons from the acid.",
                Slips = { new Slip { Option = 1, Code = "acid-definition", Help = "That is an acid. What does a base do with the proton?" }, new Slip { Option = 2, Code = "arrhenius-definition", Help = "That is the definition of Arrhenius. The question asks for Lowry-Brønsted." } }
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Why titrate afterwards", Marks = 2, Ask = "Why does Naledi titrate the solution in the flask after the tablet has reacted?",
                Options = new[] { "To find how many moles of HCl did not react with the tablet", "To find how many moles of HCl she put in the flask at the start", "To dissolve the rest of the tablet", "To make the solution in the flask basic" },
                Why = "The HCl that the tablet used can't be measured directly. She knows what she added, and the titration tells her what is left.",
                Slips = { new Slip { Option = 1, Code = "titrates-all-acid", Help = "The amount at the start comes from the volume and concentration of the acid. Which part of it is still there?" }, new Slip { Option = 2, Code = "tablet-still-there", Help = "The bases in the tablet have reacted completely." } },
                Show = Watch(2, 3, "The tablet is gone. Which beads does the NaOH react with?")
            });
            Questions.Add(added = new Question
            {
                Number = "1.3", Concept = "Moles of acid added", Marks = 3, Why = "This is all the acid: the whole row of beads.", Unit = "mol", Ask = "Calculate the number of moles of HCl that Naledi puts in the flask at the start.",
                Answer = () => Added,
                Slips = { new Slip { Code = "cm3-not-dm3", Value = () => Added * 1000, Help = "The concentration is in mol for each dm³. Change cm³ to dm³ first." }, new Slip { Code = "c-over-v", Value = () => ca / (va / 1000), Help = "Rearrange c = n/V to make n the subject." } },
                Working = () => new[] { "n = cV", $"n = ({Num(ca)})({Num(va / 1000, 4)})", $"n = {Num(Added, 4)} mol" },
                Show = See(0, 0.6, "This is the acid before the tablet goes in. Its volume and concentration are in the problem."),
                Prove = See(0, 0.6, "The board now gives the total: all the red beads together.")
            });
            Questions.Add(left = new Question
            {
                Number = "1.4", Concept = "Moles of acid left over", Marks = 3, Why = "The NaOH only met the acid that the tablet did not use.", Unit = "mol", Ask = "Calculate the number of moles of HCl that are left over after the tablet has reacted.",
                Answer = () => Left,
                Slips = { new Slip { Code = "cm3-not-dm3", Value = () => Left * 1000, Help = "Change cm³ to dm³ first." }, new Slip { Code = "acid-volume-for-base", Value = () => va * cb / 1000, Help = "Use the volume and the concentration of the same solution: the NaOH." }, new Slip { Code = "two-to-one", Value = () => 2 * Left, Help = "Look at the last equation: HCl and NaOH react 1 : 1." } },
                Working = () => new[] { "n(NaOH) = cV", $"n(NaOH) = ({Num(cb)})({Num(vb / 1000, 4)}) = {Num(Left, 4)} mol", "n(HCl) : n(NaOH) = 1 : 1", $"n(HCl) left over = {Num(Left, 4)} mol" },
                Show = Watch(3, 4, "Each purple NaOH bead goes to one red bead. At the end point the two amounts match."),
                Prove = See(4, 0.8, "The NaOH paired with exactly the acid that was left over.")
            });
            Questions.Add(used = new Question
            {
                Number = "1.5", Concept = "Moles of acid used by the tablet", Marks = 2, Why = "The acid added has two parts: used and left over.", Unit = "mol", Ask = "Calculate the number of moles of HCl that reacted with the tablet.",
                Answer = () => Used,
                Slips = { new Slip { Code = "added-not-subtracted", Value = () => Added + Left, Help = "The tablet can't use more acid than Naledi added. Look at the two parts of the row on the board." }, new Slip { Code = "used-left-over", Value = () => Left, Help = "That is the acid that the tablet did not use." } },
                Working = () => new[] { "n(HCl) used = n(HCl) added − n(HCl) left over", $"n(HCl) used = {Num(Added, 4)} − {Num(Left, 4)}", $"n(HCl) used = {Num(Used, 4)} mol" },
                Show = See(2, 0.3, "The row of acid has two parts now: the acid that reacted, and the acid that is left."),
                Prove = See(2, 0.3, "Now the board is to scale. Count the pale red beads: each one is 0,001 mol of HCl that the tablet used.")
            });
            Questions.Add(mass = new Question
            {
                Number = "1.6", Concept = "Mass of calcium carbonate", Marks = 5, Why = "First share the acid between the two bases, then change moles to grams.", Unit = "g", Ask = $"Calculate the mass of calcium carbonate in the tablet. Remember that it has {ratios[ratio]}.",
                Answer = () => Mass, Within = 0.03,
                Slips =
                {
                    new Slip { Code = "all-carbonate", Value = () => Used / 2 * 100, Help = "Not all the acid reacted with CaCO₃. The Mg(OH)₂ used some of it." },
                    new Slip { Code = "ratio-one-to-one", Value = () => Used / (ratio + 1) * ratio * 100, Help = "Look at the equations: each mole of base needs 2 mol of HCl." },
                    new Slip { Code = "used-acid-added", Value = () => Added / (2 * ratio + 2) * ratio * 100, Help = "Use only the HCl that reacted with the tablet." }
                },
                Working = () => new[]
                {
                    $"Let n[Mg(OH)<sub>2</sub>] = x. Then n(CaCO<sub>3</sub>) = {(ratio == 1 ? "x" : ratio + "x")}.",
                    $"Each base needs 2 HCl, so n(HCl) = 2x + {2 * ratio}x = {2 * ratio + 2}x",
                    $"{2 * ratio + 2}x = {Num(Used, 4)}, so x = {Num(mg / 1000.0, 4)} mol",
                    $"n(CaCO<sub>3</sub>) = {Num(ratio * mg / 1000.0, 4)} mol",
                    $"m = nM = ({Num(ratio * mg / 1000.0, 4)})(100) = {Num(Mass)} g"
                },
                Show = Watch(1, 1, "The brown lumps are CaCO₃ and the green ones are Mg(OH)₂. How many red beads does each of them take?"),
                Prove = See(2, 0.3, "Count the brown lumps. Each one stands for 0,001 mol of CaCO₃, which has a mass of 0,1 g.")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Past the end point", Marks = 2, Ask = "Suppose that Naledi runs in too much NaOH and passes the end point. How will this change the mass of CaCO<sub>3</sub> that she calculates?",
                Options = new[] { "It will be too small, because she will think that more acid was left over", "It will be too large, because she will think that more acid was left over", "It will be too large, because the tablet reacts with the extra NaOH", "It will not change, because the tablet has already reacted" },
                Why = "More NaOH means a larger value for the acid left over. She subtracts it from the acid added, so the acid used by the tablet, and the mass, come out too small.",
                Slips = { new Slip { Option = 1, Code = "forgets-subtraction", Help = "What does she do with the amount that is left over: add it, or subtract it?" }, new Slip { Option = 3, Code = "error-has-no-effect", Help = "The tablet did not change, but the amount of NaOH is used in her calculation." } },
                Show = See(2, 0.3, "If the purple part is made longer and the whole row stays the same, what happens to the other part?")
            });
        }
    }
}
