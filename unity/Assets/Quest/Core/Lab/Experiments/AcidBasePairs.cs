using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, acids and bases: pairs, ampholytes and neutralisation equations. Acids and bases are about a seventh of the written
    /// marks of Paper 2 in the November papers of 2022 to 2025. Beside the calculations, which the shelf's titration and neutralisation
    /// items cover, every paper asks the learner to pick out the acid, the base and their conjugates in a proton transfer, to name an
    /// ampholyte, to write the products and the balanced equation of a neutralisation, and to choose an indicator
    /// (see docs/physical-sciences-grade-11-plan.md). The board writes the equation species by species and colours each one as the
    /// learner names it, with an arrow for the proton that moves.
    /// </summary>
    public class AcidBasePairs : Experiment, IGrade11
    {
        /// <summary>A proton transfer: the acid, the base, the conjugate base of the acid and the conjugate acid of the base.</summary>
        public class Transfer { public string Acid, Base, ConjBase, ConjAcid; public bool Full; public string Ampholyte; }
        static Transfer P(string a, string b, string cb, string ca, bool full = false, string amph = null) => new Transfer { Acid = a, Base = b, ConjBase = cb, ConjAcid = ca, Full = full, Ampholyte = amph };
        public static readonly Transfer[] Transfers =
        {
            P("HCl", "H₂O", "Cl⁻", "H₃O⁺", true, "H₂O"), P("H₂O", "NH₃", "OH⁻", "NH₄⁺", false, "H₂O"), P("H₂O", "HCO₃⁻", "OH⁻", "H₂CO₃", false, "HCO₃⁻"),
            P("HCO₃⁻", "H₂O", "CO₃²⁻", "H₃O⁺", false, "HCO₃⁻"), P("H₂SO₄", "H₂O", "HSO₄⁻", "H₃O⁺", true, "H₂O"), P("HSO₄⁻", "H₂O", "SO₄²⁻", "H₃O⁺", false, "HSO₄⁻"),
            P("CH₃COOH", "H₂O", "CH₃COO⁻", "H₃O⁺", false, "H₂O"), P("HNO₃", "NH₃", "NO₃⁻", "NH₄⁺", true), P("H₂O", "CO₃²⁻", "OH⁻", "HCO₃⁻", false, "H₂O")
        };

        /// <summary>A neutralisation: its reactants, products and balanced equation, and the indicator for a titration (or none).</summary>
        public class Neutral { public string Acid, Base, Products, Equation, Indicator, Kind; public (string text, string help)[] Wrong, Unbalanced; }
        public static readonly string[] Indicators = { "Bromothymol blue", "Phenolphthalein", "Methyl orange" };
        public static readonly Neutral[] Neutrals =
        {
            new Neutral { Acid = "HCl", Base = "NaOH", Kind = "a strong acid and a strong base", Products = "NaCl + H₂O", Equation = "HCl + NaOH → NaCl + H₂O", Indicator = Indicators[0],
                Wrong = new[] { ("NaCl + H₂", "An acid and a metal hydroxide give a salt and water, not hydrogen."), ("NaCl + H₂O + CO₂", "CO₂ forms only when the base is a carbonate.") },
                Unbalanced = new[] { ("HCl + NaOH → NaCl + 2H₂O", "Count the H atoms: 2 on the left, so one H₂O.") } },
            new Neutral { Acid = "H₂SO₄", Base = "KOH", Kind = "a strong acid and a strong base", Products = "K₂SO₄ + H₂O", Equation = "H₂SO₄ + 2KOH → K₂SO₄ + 2H₂O", Indicator = Indicators[0],
                Wrong = new[] { ("KSO₄ + H₂O", "Sulphate is SO₄²⁻ and potassium is K⁺: the salt needs two K⁺, K₂SO₄."), ("K₂SO₄ + H₂", "An acid and a metal hydroxide give a salt and water.") },
                Unbalanced = new[] { ("H₂SO₄ + KOH → K₂SO₄ + H₂O", "Count the K atoms: K₂SO₄ needs 2 KOH, which gives 2 H₂O."), ("H₂SO₄ + 2KOH → K₂SO₄ + H₂O", "Count the H atoms: 4 on the left need 2 H₂O.") } },
            new Neutral { Acid = "CH₃COOH", Base = "NaOH", Kind = "a weak acid and a strong base", Products = "CH₃COONa + H₂O", Equation = "CH₃COOH + NaOH → CH₃COONa + H₂O", Indicator = Indicators[1],
                Wrong = new[] { ("CH₃COOH + NaOH (no reaction)", "Ethanoic acid is weak, but it still reacts completely with a base."), ("CH₃COONa + H₂", "An acid and a metal hydroxide give a salt and water.") },
                Unbalanced = new[] { ("CH₃COOH + 2NaOH → CH₃COONa + H₂O", "Ethanoic acid gives one H⁺, so one NaOH is enough.") } },
            new Neutral { Acid = "HNO₃", Base = "NH₃", Kind = "a strong acid and a weak base", Products = "NH₄NO₃", Equation = "HNO₃ + NH₃ → NH₄NO₃", Indicator = Indicators[2],
                Wrong = new[] { ("NH₄NO₃ + H₂O", "Ammonia takes the H⁺ itself and becomes NH₄⁺: no water forms."), ("NO₃⁻ + NH₂⁻", "NH₃ is a base: it accepts H⁺ and doesn't lose one.") },
                Unbalanced = new[] { ("HNO₃ + 2NH₃ → NH₄NO₃", "Count the N atoms: one NH₃ takes the one H⁺.") } },
            new Neutral { Acid = "HCl", Base = "Na₂CO₃", Kind = "a strong acid and a weak base", Products = "NaCl + H₂O + CO₂", Equation = "2HCl + Na₂CO₃ → 2NaCl + H₂O + CO₂", Indicator = Indicators[2],
                Wrong = new[] { ("NaCl + H₂O", "A carbonate also gives CO₂ with an acid."), ("Na₂Cl + H₂CO₃", "Chloride is Cl⁻ and sodium is Na⁺: the salt is NaCl. H₂CO₃ breaks up into H₂O and CO₂.") },
                Unbalanced = new[] { ("HCl + Na₂CO₃ → NaCl + H₂O + CO₂", "Count the Na atoms: 2 on the left need 2 NaCl, and 2 HCl."), ("2HCl + Na₂CO₃ → NaCl + H₂O + CO₂", "Count the Na and Cl atoms: 2 of each need 2 NaCl.") } },
            new Neutral { Acid = "HCl", Base = "CaCO₃", Kind = "", Products = "CaCl₂ + H₂O + CO₂", Equation = "2HCl + CaCO₃ → CaCl₂ + H₂O + CO₂", Indicator = null,
                Wrong = new[] { ("CaCl + H₂O + CO₂", "Calcium is Ca²⁺ and chloride is Cl⁻: the salt is CaCl₂."), ("CaCl₂ + H₂", "A carbonate gives water and CO₂ with an acid, not hydrogen.") },
                Unbalanced = new[] { ("HCl + CaCO₃ → CaCl₂ + H₂O + CO₂", "Count the Cl atoms: CaCl₂ needs 2 HCl.") } },
            new Neutral { Acid = "HCl", Base = "MgO", Kind = "", Products = "MgCl₂ + H₂O", Equation = "2HCl + MgO → MgCl₂ + H₂O", Indicator = null,
                Wrong = new[] { ("MgCl₂ + H₂", "A metal oxide gives a salt and water with an acid; a metal gives hydrogen."), ("MgCl₂ + O₂", "The O of the oxide ends up in water.") },
                Unbalanced = new[] { ("HCl + MgO → MgCl₂ + H₂O", "Count the Cl atoms: MgCl₂ needs 2 HCl.") } }
        };

        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; public string Marks; }

        Transfer pair; Neutral salt; bool neutral; int done, wrong, solved; readonly List<Move> steps = new List<Move>();
        AtpForcesBoard board; Sign heading, result; readonly List<Sign> tokens = new List<Sign>(); readonly Sign[] log = new Sign[5];
        Shape hop; Sign hopName; LabChoice kind, which, pick;
        public static readonly string[] Kinds = { "Proton transfer: pairs and ampholytes", "Neutralisation: products, equation, indicator" };

        public override string Id => "acid-base-pairs";
        public override string Title => "Acids and bases: pairs, ampholytes and neutralisation";
        public override string Topic => "Acids and bases";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "In a proton transfer, find the acid, the base and their conjugates, and name the ampholyte. In a neutralisation, write the products and the balanced equation, and choose the indicator for a titration.";
        public override string[] Method => new[]
        {
            "Choose the kind of problem and a reaction.",
            "In a proton transfer, the acid donates H⁺ and becomes its conjugate base; the base accepts H⁺ and becomes its conjugate acid.",
            "In a neutralisation, an acid and a base give a salt and water, and a carbonate gives CO₂ as well.",
            "Make each choice. The board colours each substance as you name it."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The reaction"), ("Dependent", "The pairs, the products and the indicator"), ("Controlled", "Aqueous solutions at room temperature") };
        public override string[] Safety => new[] { "Concentrated acids and bases burn skin and eyes: wear goggles, and add acid to water, never water to acid." };
        public override string Model => "These are the Lowry–Brønsted definitions: an acid is a proton (H⁺) donor and a base is a proton acceptor.";
        public override string[] DataSheet => new[] { "Acid: a proton (H⁺) donor. Base: a proton acceptor (Lowry–Brønsted)", "Conjugate pair: two substances that differ by one H⁺", "Ampholyte: a substance that can act as an acid or as a base", "Indicators: methyl orange (strong acid, weak base), phenolphthalein (weak acid, strong base), bromothymol blue (strong acid, strong base)" };

        public List<Move> Steps => steps; public int Done => done; public bool Solved => done == steps.Count; public bool IsNeutral => neutral; public Transfer Pair => pair; public Neutral Salt => salt;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            heading = board.Words("", 0, 3.35, 0.3, "475569"); result = board.Words("", 0, 1.0, 0.3, "047857");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 0, 0.35 - 0.55 * i, 0.28, "0F172A");
            hop = Scene.Shape("EA580C", 1, true); hopName = board.Words("H⁺", 0, 0, 0.3, "C2410C");
            kind = Choice("kind", "Kind of problem", Kinds, () => { Fill(); Start(); });
            which = Choice("which", "Reaction", new[] { "" }, Start);
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Check, true).Visible = () => !Solved;
            Button("next", "Next reaction", () => which.Set((which.Index + 1) % which.Options.Length), true).Visible = () => Solved;
            Read("Steps", () => $"{done} of {steps.Count}"); Read("Solved", () => solved.ToString());
            Table.Columns = new[] { new Column("Reaction"), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            Fill(); Start(); Ask();
        }

        void Fill() { which.Options = kind.Index == 0 ? Transfers.Select(Equation).ToArray() : Neutrals.Select(n => n.Acid + " + " + n.Base).ToArray(); which.Index = 0; }
        public static string Equation(Transfer t) => $"{t.Acid} + {t.Base} {(t.Full ? "→" : "⇌")} {t.ConjBase} + {t.ConjAcid}";

        void Add(string ask, string line, string right, params (string text, string help)[] slips)
        {
            var all = new List<(string text, string help)> { (right, "") };
            foreach (var x in slips) if (all.Count < 4 && x.text != null && all.All(a => a.text != x.text)) all.Add(x);
            var order = Enumerable.Range(0, all.Count).OrderBy(_ => Random.Next()).ToList();
            steps.Add(new Move { Ask = ask, Line = line, Marks = right, Options = order.Select(j => all[j].text).ToArray(), Right = order.IndexOf(0), Help = order.Select(j => all[j].help).ToArray() });
        }

        void Start()
        {
            neutral = kind.Index == 1; done = 0; wrong = 0; steps.Clear();
            if (!neutral)
            {
                var t = pair = Transfers[which.Index];
                (string, string) Not(string sp, string why) => (sp, why);
                Add("Which reactant donates a proton (H⁺)? It is the acid.", $"Acid: {t.Acid}, which donates H⁺", t.Acid,
                    Not(t.Base, $"{t.Base} accepts the H⁺: it gains an H and becomes {t.ConjAcid}. It is the base."),
                    Not(t.ConjAcid, $"{t.ConjAcid} is a product. Name a reactant."), Not(t.ConjBase, $"{t.ConjBase} is a product. Name a reactant."));
                Add($"What is the conjugate base of {t.Acid}?", $"Conjugate base: {t.ConjBase}, which is {t.Acid} less one H⁺", t.ConjBase,
                    Not(t.ConjAcid, $"{t.ConjAcid} has one H more than {t.Base}: it is the conjugate acid of the base."), Not(t.Base, $"{t.Base} is the other reactant. The conjugate base is what is left when {t.Acid} has given away H⁺."),
                    Not(t.Acid, $"A conjugate pair differs by one H⁺: look among the products."));
                Add("Which reactant accepts the proton? It is the base.", $"Base: {t.Base}, which accepts H⁺", t.Base,
                    Not(t.Acid, $"{t.Acid} gives the H⁺ away: it is the acid."), Not(t.ConjBase, $"{t.ConjBase} is a product. Name a reactant."), Not(t.ConjAcid, $"{t.ConjAcid} is a product. Name a reactant."));
                Add($"What is the conjugate acid of {t.Base}?", $"Conjugate acid: {t.ConjAcid}, which is {t.Base} plus one H⁺", t.ConjAcid,
                    Not(t.ConjBase, $"{t.ConjBase} is the conjugate base of the acid {t.Acid}."), Not(t.Acid, "A conjugate pair differs by one H⁺: look among the products."), Not(t.Base, $"{t.Base} is the base itself."));
                if (t.Ampholyte != null)
                {
                    var others = new[] { t.Acid, t.Base, t.ConjBase, t.ConjAcid }.Where(x => x != t.Ampholyte && !new[] { "H₂O", "HCO₃⁻", "HSO₄⁻" }.Contains(x)).ToArray();
                    string role = t.Ampholyte == t.Acid ? "an acid" : "a base";
                    Add("Which substance here is an ampholyte?", $"Ampholyte: {t.Ampholyte}: it acts as {role} here, and can act as {(role == "an acid" ? "a base" : "an acid")} too", t.Ampholyte,
                        others.Select(o => (o, $"{o} can't act both ways. An ampholyte can donate H⁺ and accept H⁺, like H₂O, HCO₃⁻ and HSO₄⁻.")).ToArray());
                }
            }
            else
            {
                var n = salt = Neutrals[which.Index];
                Add($"What forms when {n.Acid} reacts with {n.Base}?", $"Products: {n.Products}", n.Products, n.Wrong.Concat(new[] { (n.Acid + " + " + n.Base, "Those are the reactants.") }).ToArray());
                var eqSlips = n.Unbalanced.ToList();
                eqSlips.Add((n.Equation.Replace(" → ", " ⇌ "), "A neutralisation goes to completion: use a single arrow."));
                Add("Which is the balanced equation?", "Equation: " + n.Equation, n.Equation, eqSlips.ToArray());
                if (n.Indicator != null)
                    Add($"Which indicator suits a titration of {n.Acid} with {n.Base}?", $"Indicator: {n.Indicator.ToLower()}, for {n.Kind}", n.Indicator,
                        Indicators.Where(i => i != n.Indicator).Select(i => (i, $"This is {n.Kind}. The salt makes the solution at the endpoint {(n.Indicator == Indicators[1] ? "basic" : n.Indicator == Indicators[2] ? "acidic" : "neutral")}, so choose an indicator that changes colour there.")).ToArray());
            }
            pick.Options = steps[0].Options; pick.Index = 0; Message = steps[0].Ask;
        }

        public string Help(int choice) => Solved ? "" : choice == steps[done].Right ? "" : steps[done].Help[choice];

        void Check()
        {
            var h = Help(pick.Index);
            if (h != "") { wrong++; Message = h; return; }
            done++;
            if (Solved)
            {
                solved++; Message = "Solved. " + (wrong == 0 ? "Every choice was right the first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { neutral ? salt.Equation : Equation(pair), wrong });
                return;
            }
            pick.Options = steps[done].Options; pick.Index = 0; Message = "Right: " + steps[done - 1].Line.TrimEnd('.') + ". " + steps[done].Ask;     // the line just written, readable on a phone
        }

        int used;
        Sign Token(string text, double x, double y, double size, string colour)
        {
            if (used == tokens.Count) tokens.Add(board.Words("", 0, 0, size, colour));
            var s = tokens[used++]; s.Text = text; s.Size = size; s.Colour = colour; s.At = board.At(x, y, 0.05); s.Visible = true; return s;
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 3.0 : 2.9, 0, phone ? 23 : 20, 0, 3);
            used = 0; hop.Visible = hopName.Visible = false;
            var named = steps.Take(done).Select(s => s.Marks).ToList();
            if (!neutral)
            {
                heading.Text = "A proton transfer";
                var t = pair; var parts = new[] { (t.Acid, true), ("+", false), (t.Base, true), (t.Full ? "→" : "⇌", false), (t.ConjBase, true), ("+", false), (t.ConjAcid, true) };
                string Colour(string sp, int at) => !named.Contains(sp) && !(at == 0 && named.Contains(t.Acid) || at == 2 && named.Contains(t.Base)) ? "0F172A" : at == 0 ? "B91C1C" : at == 2 ? "1D4ED8" : at == 4 ? "F87171" : "60A5FA";
                const double size = 0.55; double wide = parts.Sum(p => Width(p.Item1, size) + 0.4) - 0.4, x = -wide / 2; var mid = new double[parts.Length];
                for (int i = 0; i < parts.Length; i++) { double w = Width(parts[i].Item1, size); mid[i] = x + w / 2; Token(parts[i].Item1, mid[i], 2.3, size, parts[i].Item2 ? Colour(parts[i].Item1, i) : "0F172A"); x += w + 0.4; }
                // labels under the species as they are named
                string[] roles = { "acid", "", "base", "", "conjugate base", "", "conjugate acid" };
                int[] shown = { named.Contains(t.Acid) ? 1 : 0, 0, named.Contains(t.Base) ? 1 : 0, 0, done >= 2 ? 1 : 0, 0, done >= 4 ? 1 : 0 };
                for (int i = 0; i < parts.Length; i++) if (shown[i] == 1) Token(roles[i], mid[i], 1.75, 0.24, i == 0 ? "B91C1C" : i == 2 ? "1D4ED8" : i == 4 ? "DC2626" : "2563EB");
                if (done >= 3)
                {
                    // the proton jumps from the acid to the base, above the equation
                    var a = board.At(mid[0], 2.75, 0.06); var b = board.At(mid[2], 2.75, 0.06); var top = (a + b) * 0.5 + new V3(0, 0.05, 0);
                    hop.Visible = true; hop.At = a; hop.Arrow(V3.Zero, b - a, 0.035);
                    hopName.Visible = true; hopName.At = top + new V3(0, 0.25, -0.02);
                }
            }
            else
            {
                heading.Text = "A neutralisation";
                Token(done >= 2 ? salt.Equation : done >= 1 ? $"{salt.Acid} + {salt.Base} → {salt.Products}" : $"{salt.Acid} + {salt.Base} → ?", 0, 2.3, 0.5, done >= 2 ? "047857" : "0F172A");
            }
            for (int i = used; i < tokens.Count; i++) tokens[i].Visible = false;
            result.Text = Solved ? (neutral ? $"{salt.Acid} and {salt.Base} neutralise each other." : $"Pairs: {pair.Acid} and {pair.ConjBase};  {pair.Base} and {pair.ConjAcid}") : "";
            var lines = steps.Take(done).Select(s => s.Line).ToList();
            for (int i = 0; i < log.Length; i++) log[i].Text = i < lines.Count ? lines[i] : "";
        }

        static double Width(string t, double size) => Widths.Of(t, true) * size;

        protected override Cell[] Measure() { Message = "Each reaction that you finish is recorded by itself."; return null; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "An acid in words (Lowry–Brønsted)", Marks = 2, Ask = "Which statement defines an acid in the Lowry–Brønsted theory?",
                Options = new[] { "A proton (H⁺) donor", "A proton (H⁺) acceptor", "A substance that produces OH⁻ ions in water", "A substance that tastes sour" },
                Why = "Lowry–Brønsted: an acid donates H⁺, and a base accepts it.",
                Slips = { new Slip { Option = 1, Code = "acceptor", Help = "A proton acceptor is a base." }, new Slip { Option = 2, Code = "arrhenius-base", Help = "That is an Arrhenius base." }, new Slip { Option = 3, Code = "taste", Help = "Give the definition in terms of protons." } }
            });
            Questions.Add(new Question
            {
                Concept = "An ampholyte", Marks = 2, Ask = "Which substance is an ampholyte?",
                Options = new[] { "HCO₃⁻", "CO₃²⁻", "Cl⁻", "NH₄⁺" },
                Why = "HCO₃⁻ can donate H⁺ (to give CO₃²⁻) or accept H⁺ (to give H₂CO₃).",
                Slips = { new Slip { Option = 1, Code = "co3", Help = "CO₃²⁻ has no H to give: it can only be a base." }, new Slip { Option = 2, Code = "cl", Help = "Cl⁻ is a very weak base and has no H to give." }, new Slip { Option = 3, Code = "nh4", Help = "NH₄⁺ can give H⁺, but it can't take one more." } }
            });
            Questions.Add(new Question
            {
                Concept = "A conjugate base", Marks = 1, Ask = "What is the conjugate base of H₂SO₄?",
                Options = new[] { "HSO₄⁻", "SO₄²⁻", "H₃O⁺", "H₂O" },
                Why = "A conjugate base is the acid less one H⁺.",
                Slips = { new Slip { Option = 1, Code = "two-protons", Help = "Take away only one H⁺." }, new Slip { Option = 2, Code = "conjugate-acid", Help = "H₃O⁺ is the conjugate acid of water." }, new Slip { Option = 3, Code = "water", Help = "Water is the base in this reaction." } }
            });
            Questions.Add(new Question
            {
                Concept = "Neutralisation products", Marks = 2, Ask = "Which products form when nitric acid reacts with calcium carbonate?",
                Options = new[] { "Ca(NO₃)₂, H₂O and CO₂", "CaNO₃, H₂O and CO₂", "Ca(NO₃)₂ and H₂", "Ca(NO₃)₂ and H₂O only" },
                Why = "Acid + carbonate → salt + water + carbon dioxide. Ca²⁺ needs two NO₃⁻.",
                Slips = { new Slip { Option = 1, Code = "formula", Help = "Calcium is Ca²⁺ and nitrate is NO₃⁻: the salt needs two nitrates." }, new Slip { Option = 2, Code = "hydrogen", Help = "Hydrogen forms with a metal, not with a carbonate." }, new Slip { Option = 3, Code = "no-co2", Help = "A carbonate gives CO₂ too." } }
            });
            double c = 0.1 * Random.Next(1, 4), v = 5 * Random.Next(4, 7), vb = Math.Round(c * v * 2 / 0.2, 1);
            Questions.Add(new Question
            {
                Concept = "A titration calculation", Marks = 4, Unit = "cm³",
                Ask = $"{Num(v, 0)} cm³ of H₂SO₄ of concentration {Num(c, 1)} mol·dm⁻³ is titrated with NaOH of concentration 0,2 mol·dm⁻³: H₂SO₄ + 2NaOH → Na₂SO₄ + 2H₂O. What volume of NaOH reaches the endpoint?",
                Answer = () => c * v * 2 / 0.2,
                Working = () => new[] { $"n(H₂SO₄) = cV = {Num(c, 1)} × {Num(v / 1000, 3)} = {Num(c * v / 1000, 4)} mol", "H₂SO₄ : NaOH = 1 : 2", $"n(NaOH) = {Num(2 * c * v / 1000, 4)} mol; V = n/c = {Num(2 * c * v / 1000 / 0.2 * 1000, 1)} cm³" },
                Why = "Moles of the acid, across the equation with the ratio, then V = n/c for the base.",
                Slips = { new Slip { Value = () => c * v / 0.2, Code = "ratio", Help = "One H₂SO₄ needs two NaOH." }, new Slip { Value = () => c * v / 2 / 0.2, Code = "ratio-reversed", Help = "One H₂SO₄ needs two NaOH, not half of one." } }
            });
        }
    }
}
