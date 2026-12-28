using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Conjugate pairs, ampholytes and the hydrolysis of salts: together 43 marks in 12 of the 17 papers from June 2018 to
    /// November 2026 (docs/exam-scenarios/acids-subquestions.md). Part 1 labels the four species of an equation; part 2 shows an
    /// ampholyte with an acid and with a base; part 3 dissolves a salt, measures its pH and writes the equation of the ion that
    /// reacts with water.
    /// </summary>
    public class AcidsPairs : AcidsExperiment
    {
        public static readonly string[] Roles = { "Acid", "Base", "Conjugate acid", "Conjugate base" };
        public const int Acid = 0, Base = 1, ConjugateAcid = 2, ConjugateBase = 3;

        /// <summary>An equation as written, with the role of each species in the same order.</summary>
        public class Reaction { public string[] Species; public int[] Role; public bool Arrow; }
        static Reaction R(string a, string b, string c, string d, int ra, int rb, int rc, int rd, bool equilibrium = true) => new Reaction { Species = new[] { a, b, c, d }, Role = new[] { ra, rb, rc, rd }, Arrow = equilibrium };
        public static readonly Reaction[] Reactions =
        {
            R("HCl", "H₂O", "H₃O⁺", "Cl⁻", Acid, Base, ConjugateAcid, ConjugateBase, false),
            R("NH₃", "H₂O", "NH₄⁺", "OH⁻", Base, Acid, ConjugateAcid, ConjugateBase),
            R("HSO₄⁻", "H₂O", "SO₄²⁻", "H₃O⁺", Acid, Base, ConjugateBase, ConjugateAcid),
            R("HCO₃⁻", "H₂O", "H₂CO₃", "OH⁻", Base, Acid, ConjugateAcid, ConjugateBase),
            R("CH₃COOH", "H₂O", "CH₃COO⁻", "H₃O⁺", Acid, Base, ConjugateBase, ConjugateAcid),
            R("CO₃²⁻", "H₂O", "HCO₃⁻", "OH⁻", Base, Acid, ConjugateAcid, ConjugateBase),
            R("H₂PO₄⁻", "OH⁻", "HPO₄²⁻", "H₂O", Acid, Base, ConjugateBase, ConjugateAcid),
            R("NH₄⁺", "H₂O", "NH₃", "H₃O⁺", Acid, Base, ConjugateBase, ConjugateAcid)
        };

        public static readonly (string formula, string asAcid, string asBase)[] Ampholytes =
        {
            ("H₂O", "H₂O + NH₃ ⇌ OH⁻ + NH₄⁺", "H₂O + HCl → H₃O⁺ + Cl⁻"),
            ("HCO₃⁻", "HCO₃⁻ + OH⁻ ⇌ CO₃²⁻ + H₂O", "HCO₃⁻ + H₃O⁺ ⇌ H₂CO₃ + H₂O"),
            ("HSO₄⁻", "HSO₄⁻ + H₂O ⇌ SO₄²⁻ + H₃O⁺", "HSO₄⁻ + H₃O⁺ ⇌ H₂SO₄ + H₂O"),
            ("H₂PO₄⁻", "H₂PO₄⁻ + OH⁻ ⇌ HPO₄²⁻ + H₂O", "H₂PO₄⁻ + H₃O⁺ ⇌ H₃PO₄ + H₂O"),
            ("HPO₄²⁻", "HPO₄²⁻ + OH⁻ ⇌ PO₄³⁻ + H₂O", "HPO₄²⁻ + H₃O⁺ ⇌ H₂PO₄⁻ + H₂O")
        };

        public static readonly string[] Kinds = { "Acidic", "Neutral", "Basic" };
        public static readonly (string formula, string name, string acid, string baseName, int kind, string ion, string equation, double ph)[] Salts =
        {
            ("NH₄Cl", "ammonium chloride", "HCl, strong", "NH₃, weak", 0, "NH₄⁺", "NH₄⁺ + H₂O ⇌ NH₃ + H₃O⁺", 5.1),
            ("(NH₄)₂SO₄", "ammonium sulphate", "H₂SO₄, strong", "NH₃, weak", 0, "NH₄⁺", "NH₄⁺ + H₂O ⇌ NH₃ + H₃O⁺", 5.2),
            ("CH₃COONa", "sodium ethanoate", "CH₃COOH, weak", "NaOH, strong", 2, "CH₃COO⁻", "CH₃COO⁻ + H₂O ⇌ CH₃COOH + OH⁻", 8.9),
            ("Na₂CO₃", "sodium carbonate", "H₂CO₃, weak", "NaOH, strong", 2, "CO₃²⁻", "CO₃²⁻ + H₂O ⇌ HCO₃⁻ + OH⁻", 11.6),
            ("K₂C₂O₄", "potassium oxalate", "(COOH)₂, weak", "KOH, strong", 2, "C₂O₄²⁻", "C₂O₄²⁻ + H₂O ⇌ HC₂O₄⁻ + OH⁻", 8.4),
            ("NaCl", "sodium chloride", "HCl, strong", "NaOH, strong", 1, "", "No ion reacts with water", 7.0),
            ("KNO₃", "potassium nitrate", "HNO₃, strong", "KOH, strong", 1, "", "No ion reacts with water", 7.0),
            ("Na₂SO₄", "sodium sulphate", "H₂SO₄, strong", "NaOH, strong", 1, "", "No ion reacts with water", 7.0)
        };

        LabChoice part, sp0, sp1, sp2, sp3, amph, with, salt, predict; LabChoice[] roles;
        int reaction, right, tries; bool tested, solved;
        readonly Sign[] species = new Sign[4], roleTags = new Sign[4], signs = new Sign[2]; readonly Shape[] links = new Shape[2];
        Sign big, note; Prop beaker, meter, probe, jar; Sign display, jarName; Shape cable;

        public int Equation => reaction;
        public int Right => right;
        public int Tries => tries;
        public bool Tested => tested;
        public double Ph => Salts[salt.Index].ph;

        public override string Id => "acids-pairs";
        public override string Title => "Conjugate pairs, ampholytes and salts in water";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Label the acid, base and conjugate pairs in an equation, write both equations of an ampholyte, and predict and explain the pH of a salt in water.";
        public override string[] Method => new[]
        {
            "Part 1: give each species its role, then check. Follow the proton: the acid gives it, the base takes it.",
            "Part 2: choose an ampholyte, and let it react with an acid or a base.",
            "Part 3: choose a salt, predict acidic, neutral or basic, then dissolve it and measure the pH."
        };
        public override string[] Safety => new[] { "Wear goggles. Rinse the pH probe between solutions." };
        public override string Model => "pH values are for about 0,1 mol·dm⁻³ solutions at 25 °C, rounded. Salts of a strong acid and a strong base are taken as neutral, as in your exams.";
        public override string[] DataSheet => new[] { "An acid and its conjugate base differ by one H⁺", "Salt of a strong acid and a weak base: acidic", "Salt of a weak acid and a strong base: basic", "Salt of a strong acid and a strong base: neutral" };

        protected override void Build()
        {
            Scene.Look(0, 2.5, 0, 11, 0, 5);
            for (int i = 0; i < 4; i++)
            {
                species[i] = Scene.Label("", X(i), 3.85, 0.9, 0.36, "0F172A"); species[i].Pixels = 22;
                roleTags[i] = Scene.Label("", X(i), 3.25, 0.9, 0.17, "475569"); roleTags[i].Pixels = 13;
            }
            signs[0] = Scene.Label("+", (X(0) + X(1)) / 2, 3.85, 0.9, 0.3); signs[1] = Scene.Label("+", (X(2) + X(3)) / 2, 3.85, 0.9, 0.3);
            var arrow = Scene.Label("⇌", 0, 3.85, 0.9, 0.36); arrowSign = arrow;
            links[0] = Scene.Shape("DC2626", 1, true); links[1] = Scene.Shape("2563EB", 1, true);
            big = Scene.Label("", 0, 3.85, 0.9, 0.3, "0F172A"); big.Pixels = 20;
            note = Scene.Label("", 0, 2.7, 0.9, 0.15, "B45309"); note.Pixels = 12;
            jar = Scene.Add("Bottle", -2, 0, -0.3); jarName = Scene.Display(jar, "Label", 0.1, "0F172A");
            beaker = Scene.Add("Beaker", -0.4, 0, -0.1); beaker.Liquid.Volume = 0; beaker.Liquid.Alpha = 0.7; beaker.Tap = "test";
            probe = Scene.Add("PhProbe", -0.25, 0.3, -0.15); probe.Turn = new V3(-4, 0, -12);
            meter = Scene.Add("PhMeter", 1.4, 0, -0.4, 4); display = Scene.Display(meter, "Display", 0.26);
            cable = Scene.Shape("1F2937"); cable.Cable(probe.Anchor("Cable"), meter.Anchor("Socket"), 0.3);

            part = Choice("part", "Part", new[] { "1 Conjugate pairs", "2 Ampholytes", "3 Salts in water" }, Fresh);
            roles = new[] { sp0 = Choice("r0", "First species", Roles, Edit), sp1 = Choice("r1", "Second species", Roles, Edit), sp2 = Choice("r2", "Third species", Roles, Edit), sp3 = Choice("r3", "Fourth species", Roles, Edit) };
            for (int i = 0; i < 4; i++) roles[i].Visible = () => part.Index == 0;
            var check = Button("check", "Check the roles", Check, true); check.Visible = () => part.Index == 0 && !solved;
            var next = Button("next", "Next equation", () => { reaction = (reaction + 1 + Random.Next(Reactions.Length - 1)) % Reactions.Length; Fresh(); }); next.Visible = () => part.Index == 0;
            amph = Choice("ampholyte", "Ampholyte", Ampholytes.Select(a => a.formula).ToArray(), Fresh); amph.Visible = () => part.Index == 1;
            with = Choice("with", "It reacts with", new[] { "A base: it acts as an acid", "An acid: it acts as a base" }, Fresh); with.Visible = () => part.Index == 1;
            salt = Choice("salt", "Salt", Salts.Select(s => s.formula).ToArray(), Fresh); salt.Visible = () => part.Index == 2;
            predict = Choice("predict", "The solution will be", Kinds); predict.Index = 1; predict.Visible = () => part.Index == 2; predict.Enabled = () => !tested;
            var test = Button("test", "Dissolve it and measure", Test, true); test.Visible = () => part.Index == 2; test.Enabled = () => !Busy && !tested;
            Read("Right first time", () => $"{right} of {tries}");
            reaction = Random.Next(Reactions.Length);
            Fresh();
            Ask();
        }

        Sign arrowSign;
        static double X(int i) => (i - 1.5) * 1.75 + (i < 2 ? -0.15 : 0.15);

        void Fresh()
        {
            int p = part.Index; solved = false; tested = false;
            for (int i = 0; i < 4; i++) { species[i].Visible = roleTags[i].Visible = p == 0; roles[i].Index = 0; }
            signs[0].Visible = signs[1].Visible = arrowSign.Visible = p == 0; links[0].Visible = links[1].Visible = false;
            big.Visible = p > 0; note.Visible = true;
            jar.Visible = jarName.Visible = beaker.Visible = meter.Visible = probe.Visible = display.Visible = cable.Visible = p == 2;
            if (p == 0)
            {
                var r = Reactions[reaction];
                for (int i = 0; i < 4; i++) { species[i].Text = r.Species[i]; roleTags[i].Text = "?"; roleTags[i].Colour = "475569"; }
                arrowSign.Text = r.Arrow ? "⇌" : "→"; note.Text = "Follow the H⁺: who gives it, who takes it?";
                Message = "Give each species its role, then press Check the roles.";
            }
            else if (p == 1)
            {
                var a = Ampholytes[amph.Index]; bool asAcid = with.Index == 0;
                big.Text = asAcid ? a.asAcid : a.asBase;
                note.Text = asAcid ? $"{a.formula} gives a proton: it acts as an acid" : $"{a.formula} takes a proton: it acts as a base";
                Message = $"{a.formula} is an ampholyte: it can act as an acid or as a base. Write both equations.";
            }
            else
            {
                var s = Salts[salt.Index]; big.Text = s.formula; jarName.Text = s.formula; note.Text = $"made from {s.acid} and {s.baseName}";
                beaker.Liquid.Volume = 60; beaker.Liquid.Colour = "E5EEF6"; display.Text = "–";
                Message = $"{Capital(s.name)}, {s.formula}. Predict: is its solution acidic, neutral or basic? Then dissolve it and measure.";
            }
        }
        static string Capital(string s) => char.ToUpperInvariant(s[0]) + s.Substring(1);

        void Edit() { if (part.Index == 0 && !solved) for (int i = 0; i < 4; i++) { roleTags[i].Text = "your pick:\n" + Roles[roles[i].Index]; roleTags[i].Colour = "475569"; } }

        void Check()
        {
            var r = Reactions[reaction]; tries++;
            var wrong = Enumerable.Range(0, 4).Where(i => roles[i].Index != r.Role[i]).ToList();
            if (wrong.Count == 0)
            {
                right++; solved = true;
                for (int i = 0; i < 4; i++) { roleTags[i].Text = Roles[r.Role[i]]; roleTags[i].Colour = "15803D"; }
                int acid = Array.IndexOf(r.Role, Acid), cb = Array.IndexOf(r.Role, ConjugateBase), bas = Array.IndexOf(r.Role, Base), ca = Array.IndexOf(r.Role, ConjugateAcid);
                Pair(links[0], acid, cb, 2.95); Pair(links[1], bas, ca, 2.75);
                Message = $"Right. {r.Species[acid]} gives H⁺ and becomes {r.Species[cb]}: one pair. {r.Species[bas]} takes H⁺ and becomes {r.Species[ca]}: the other pair.";
            }
            else
            {
                int i = wrong[0]; string sp = r.Species[i];
                Message = r.Role[i] <= Base
                    ? $"Look at {sp} on the left. Does it give away H⁺ or take one? Compare it with what it becomes on the right."
                    : $"Look at {sp} on the right. It has one H⁺ {(r.Role[i] == ConjugateAcid ? "more" : "fewer")} than the species it came from on the left.";
                Message += " Try again.";
            }
        }

        void Pair(Shape line, int a, int b, double y)
        {
            line.Visible = true;
            line.Tube(new List<V3> { new V3(X(a), 3.55, 0.88), new V3(X(a), y, 0.88), new V3(X(b), y, 0.88), new V3(X(b), 3.55, 0.88) }, 0.025, 6);
        }

        void Test()
        {
            if (tested || Busy) return;
            var s = Salts[salt.Index]; tested = true;
            Then(1.2, k => beaker.Liquid.Colour = AcidBase.Blend("E5EEF6", AcidBase.Universal(s.ph), k));
            Then(() =>
            {
                display.Text = Num(s.ph, 1); tries++; bool ok = predict.Index == s.kind; if (ok) right++;
                big.Text = s.equation;
                note.Text = s.kind == 1 ? "Neither ion reacts with water: [H₃O⁺] = [OH⁻]" : $"{s.ion} reacts with water and forms {(s.kind == 0 ? "H₃O⁺" : "OH⁻")}";
                Message = (ok ? "Your prediction is right. " : $"You predicted {Kinds[predict.Index].ToLowerInvariant()}. ")
                    + $"pH {Num(s.ph, 1)}: {Kinds[s.kind].ToLowerInvariant()}. It is the salt of {s.acid.Replace(", ", " (")}) and {s.baseName.Replace(", ", " (")}).";
            });
        }

        protected override void Tick(double dt) => StepMoves(dt);

        void Ask()
        {
            // 1. The roles in one equation, with gaps.
            var r1 = Reactions[new[] { 1, 2, 3, 5 }[Random.Next(4)]];
            Questions.Add(new Question
            {
                Concept = "The roles in an equation", Marks = 4, KeepOrder = true, Show = () => { part.Index = 0; reaction = Array.IndexOf(Reactions, r1); Fresh(); },
                Ask = $"{r1.Species[0]} + {r1.Species[1]} {(r1.Arrow ? "⇌" : "→")} {r1.Species[2]} + {r1.Species[3]}. Give the role of each species.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Species", "Role" },
                    Rows = Enumerable.Range(0, 4).Select(i => $"{r1.Species[i]} | [{i}]").ToArray(),
                    All = Enumerable.Range(0, 4).Select(i => new Gap(new[] { Roles[r1.Role[i]] }.Concat(Roles.Where((_, j) => j != r1.Role[i])).ToArray()) { Help = i < 2 ? "On the left: the acid gives H⁺, the base takes it." : "On the right: each species is the conjugate of one on the left, one H⁺ apart." }).ToArray()
                },
                Why = $"{r1.Species[Array.IndexOf(r1.Role, Acid)]} gives H⁺ and becomes {r1.Species[Array.IndexOf(r1.Role, ConjugateBase)]}; {r1.Species[Array.IndexOf(r1.Role, Base)]} takes it and becomes {r1.Species[Array.IndexOf(r1.Role, ConjugateAcid)]}."
            });

            // 2. A conjugate.
            var pairs = new[] { ("H₂SO₄", "conjugate base", "HSO₄⁻", new[] { "SO₄²⁻", "H₃SO₄⁺" }), ("NH₃", "conjugate acid", "NH₄⁺", new[] { "NH₂⁻", "NH₃⁺" }), ("H₂O", "conjugate base", "OH⁻", new[] { "H₃O⁺", "O²⁻" }), ("HCO₃⁻", "conjugate acid", "H₂CO₃", new[] { "CO₃²⁻", "H₂CO₃⁻" }), ("CH₃COOH", "conjugate base", "CH₃COO⁻", new[] { "CH₃COOH₂⁺", "CH₃⁻" }) };
            var c2 = pairs[Random.Next(pairs.Length)];
            Questions.Add(new Question
            {
                Concept = "Write a conjugate", Marks = 1, Show = () => { part.Index = 0; Fresh(); },
                Ask = $"What is the {c2.Item2} of {c2.Item1}?",
                Options = new[] { c2.Item3 }.Concat(c2.Item4).ToArray(), Right = 0,
                Why = c2.Item2 == "conjugate base" ? $"Take one H⁺ away from {c2.Item1}: {c2.Item3}." : $"Add one H⁺ to {c2.Item1}: {c2.Item3}.",
                Slips = { new Slip { Option = 1, Code = "wrong-direction", Help = "A conjugate acid has one H⁺ MORE; a conjugate base has one H⁺ FEWER. The charge changes by one." } }
            });

            // 3. Which is an ampholyte.
            var a3 = Ampholytes[Random.Next(Ampholytes.Length)];
            Questions.Add(new Question
            {
                Concept = "Find the ampholyte", Marks = 1, Show = () => { part.Index = 1; Fresh(); },
                Ask = "Which one of these can act as an ampholyte?",
                Options = new[] { a3.formula, "Cl⁻", "NH₄⁺", "SO₄²⁻" }, Right = 0,
                Why = $"{a3.formula} can give a proton ({a3.asAcid}) and take one ({a3.asBase}).",
                Slips = { new Slip { Option = 2, Code = "acid-only", Help = "NH₄⁺ can give a proton, but it can't take another one." } }
            });

            // 4. Both equations of an ampholyte.
            int a4 = new[] { 1, 3, 4 }[Random.Next(3)]; var am = Ampholytes[a4];
            string Wrong(string eq) => eq.Replace("⇌", "→").Replace("H₂O", "H₃O⁺").Replace(" + H₃O⁺ → ", " + H₂O → ");
            Questions.Add(new Question
            {
                Concept = "Both equations of an ampholyte", Marks = 4, KeepOrder = true, Show = () => { part.Index = 1; amph.Index = a4; Fresh(); },
                Ask = $"{am.formula} is an ampholyte. Choose its equation as an acid with OH⁻ and its equation as a base with H₃O⁺.",
                Gaps = new Gaps
                {
                    Heads = new[] { "It acts as", "Equation" },
                    Rows = new[] { "An acid | [0]", "A base | [1]" },
                    All = new[] { new Gap(am.asAcid, am.asBase, Wrong(am.asAcid)) { Help = "As an acid it GIVES H⁺: it loses one H on the right." }, new Gap(am.asBase, am.asAcid, Wrong(am.asBase)) { Help = "As a base it TAKES H⁺: it gains one H on the right." } }
                },
                Why = $"As an acid: {am.asAcid}. As a base: {am.asBase}."
            });

            // 5. The pH of a salt solution.
            int s5 = new[] { 0, 2, 3, 4, 5 }[Random.Next(5)]; var sa = Salts[s5];
            Questions.Add(new Question
            {
                Concept = "Acidic, neutral or basic", Marks = 2, Show = () => { part.Index = 2; salt.Index = s5; Fresh(); },
                Ask = $"Is a solution of {sa.name}, {sa.formula}, acidic, neutral or basic? Choose the answer with its reason.",
                Options = new[] { sa.kind == 0 ? "Acidic: the salt of a strong acid and a weak base" : sa.kind == 2 ? "Basic: the salt of a weak acid and a strong base" : "Neutral: the salt of a strong acid and a strong base",
                    sa.kind == 0 ? "Basic: the salt of a weak acid and a strong base" : "Acidic: the salt of a strong acid and a weak base",
                    sa.kind == 1 ? "Basic: salts of sodium are basic" : "Neutral: every salt is neutral" }, Right = 0,
                Why = sa.kind == 1 ? $"{sa.formula} comes from {sa.acid} and {sa.baseName}: neither ion reacts with water." : $"{sa.formula} comes from {sa.acid} and {sa.baseName}. {sa.equation}.",
            });
            if (sa.kind != 1) Questions.Last().Slips.Add(new Slip { Option = 2, Code = "salts-neutral", Help = "Neutralisation forms a salt, but the salt itself can react with water: hydrolysis." });

            // 6. The hydrolysis equation.
            int s6 = new[] { 0, 2, 3, 4 }[Random.Next(4)]; var sb = Salts[s6];
            Questions.Add(new Question
            {
                Concept = "The hydrolysis equation", Marks = 2, Show = () => { part.Index = 2; salt.Index = s6; Fresh(); },
                Ask = $"{Capital(sb.name)}, {sb.formula}, dissolves in water. Which equation shows the hydrolysis that sets its pH?",
                Options = new[] { sb.equation, sb.kind == 0 ? $"Cl⁻ + H₂O ⇌ HCl + OH⁻" : $"Na⁺ + H₂O ⇌ NaOH + H⁺", sb.kind == 0 ? $"NH₄⁺ + OH⁻ ⇌ NH₃ + H₂O" : $"{sb.ion} + H₃O⁺ ⇌ H₂O + {sb.equation.Split('+')[1].Split('⇌')[1].Trim()}" }, Right = 0,
                Why = $"Only the ion from the weak acid or weak base reacts with water: {sb.equation}.",
                Slips = { new Slip { Option = 1, Code = "spectator-hydrolysed", Help = "The ion from the STRONG acid or base doesn't react with water. Which ion comes from the weak one?" } }
            });

            // 7. The salt at an equivalence point.
            Questions.Add(new Question
            {
                Concept = "The salt at the equivalence point", Marks = 2, Show = () => { part.Index = 2; salt.Index = 2; Fresh(); },
                Ask = "Ethanoic acid is titrated with sodium hydroxide. What is the pH at the equivalence point, and why?",
                Options = new[] { "Above 7: CH₃COO⁻ ions react with water and form OH⁻", "Exactly 7: the acid and the base have neutralised each other", "Below 7: ethanoic acid is an acid" }, Right = 0,
                Why = "At the equivalence point the flask holds CH₃COONa. CH₃COO⁻ + H₂O ⇌ CH₃COOH + OH⁻, so the solution is basic. This is why phenolphthalein is used.",
                Slips = { new Slip { Option = 1, Code = "equivalence-neutral", Help = "Equivalent amounts have reacted, but the salt that forms can still react with water." } }
            });
        }
    }
}
