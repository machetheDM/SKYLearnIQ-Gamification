using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, redox reactions: the redox balancer. Redox is about an eighth of the written marks of Paper 2 in the November papers of
    /// 2022 to 2025, and the largest part of those marks, 43 %, is equations: the oxidation half-reaction, the reduction half-reaction and
    /// the balanced net equation (see docs/physical-sciences-grade-11-plan.md). The shelf already has oxidation numbers and the
    /// displacement experiments. This board takes the learner through the ion–electron method one choice at a time: the atom that is
    /// reduced, each half-reaction, the numbers that make the electrons equal, the net equation, and the oxidising and reducing agents.
    /// Every wrong choice is a slip that the examiners report, such as electrons on the wrong side or a net equation with electrons left in.
    /// </summary>
    public class RedoxBalancer : Experiment, IGrade11
    {
        /// <summary>A half-reaction: species on the left and on the right with their numbers, and its electrons on one side.</summary>
        public class Half
        {
            public (string sp, int n)[] Left, Right; public int E; public bool GainsOnLeft;
            public string Text(int times = 1, int e = -1, bool flipE = false, bool reverse = false)
            {
                int ne = e < 0 ? E * times : e; string el = ne == 0 ? "" : (ne == 1 ? "" : ne.ToString()) + "e⁻";
                bool eLeft = GainsOnLeft ^ flipE;
                var l = Left.Select(x => Term(x.sp, x.n * times)).ToList(); var r = Right.Select(x => Term(x.sp, x.n * times)).ToList();
                if (el != "") (eLeft ? l : r).Add(el);
                return reverse ? string.Join(" + ", r) + " → " + string.Join(" + ", l) : string.Join(" + ", l) + " → " + string.Join(" + ", r);
            }
        }
        static string Term(string sp, int n) => (n == 1 ? "" : n.ToString()) + sp;

        public class Reaction
        {
            public string Story, Skeleton; public Half Ox, Red; public (string el, string from, string to) Reduced, Oxidised;
            public string OxidisingAgent, ReducingAgent; public string[] Others;
            public int L => Lcm(Ox.E, Red.E); public int TimesOx => L / Ox.E; public int TimesRed => L / Red.E;
            public string Net(int a, int b, bool keepE = false)
            {
                var left = Red.Left.Select(x => Term(x.sp, x.n * b)).Concat(Ox.Left.Select(x => Term(x.sp, x.n * a))).ToList();
                var right = Red.Right.Select(x => Term(x.sp, x.n * b)).Concat(Ox.Right.Select(x => Term(x.sp, x.n * a))).ToList();
                if (keepE) { int el = Red.E * b, er = Ox.E * a; if (el > 0) left.Add(Term("e⁻", el)); if (er > 0) right.Add(Term("e⁻", er)); }
                return string.Join(" + ", left) + " → " + string.Join(" + ", right);
            }
        }
        static int Lcm(int a, int b) { int x = a, y = b; while (y != 0) { int t = x % y; x = y; y = t; } return a / x * b; }

        static Half H((string, int)[] l, (string, int)[] r, int e, bool red) => new Half { Left = l, Right = r, E = e, GainsOnLeft = red };
        public static readonly Reaction[] Reactions =
        {
            new Reaction { Story = "Zinc is placed in a solution of copper(II) sulphate.", Skeleton = "Zn + Cu²⁺ → Zn²⁺ + Cu",
                Ox = H(new[] { ("Zn", 1) }, new[] { ("Zn²⁺", 1) }, 2, false), Red = H(new[] { ("Cu²⁺", 1) }, new[] { ("Cu", 1) }, 2, true),
                Reduced = ("Cu", "+2", "0"), Oxidised = ("Zn", "0", "+2"), OxidisingAgent = "Cu²⁺", ReducingAgent = "Zn", Others = new[] { "Zn²⁺", "Cu", "SO₄²⁻" } },
            new Reaction { Story = "Magnesium is placed in a solution of silver nitrate.", Skeleton = "Mg + Ag⁺ → Mg²⁺ + Ag",
                Ox = H(new[] { ("Mg", 1) }, new[] { ("Mg²⁺", 1) }, 2, false), Red = H(new[] { ("Ag⁺", 1) }, new[] { ("Ag", 1) }, 1, true),
                Reduced = ("Ag", "+1", "0"), Oxidised = ("Mg", "0", "+2"), OxidisingAgent = "Ag⁺", ReducingAgent = "Mg", Others = new[] { "Mg²⁺", "Ag", "NO₃⁻" } },
            new Reaction { Story = "Aluminium foil is placed in a solution of copper(II) chloride.", Skeleton = "Al + Cu²⁺ → Al³⁺ + Cu",
                Ox = H(new[] { ("Al", 1) }, new[] { ("Al³⁺", 1) }, 3, false), Red = H(new[] { ("Cu²⁺", 1) }, new[] { ("Cu", 1) }, 2, true),
                Reduced = ("Cu", "+2", "0"), Oxidised = ("Al", "0", "+3"), OxidisingAgent = "Cu²⁺", ReducingAgent = "Al", Others = new[] { "Al³⁺", "Cu", "Cl⁻" } },
            new Reaction { Story = "Chlorine gas is bubbled through a solution of potassium bromide.", Skeleton = "Cl₂ + Br⁻ → Cl⁻ + Br₂",
                Ox = H(new[] { ("Br⁻", 2) }, new[] { ("Br₂", 1) }, 2, false), Red = H(new[] { ("Cl₂", 1) }, new[] { ("Cl⁻", 2) }, 2, true),
                Reduced = ("Cl", "0", "−1"), Oxidised = ("Br", "−1", "0"), OxidisingAgent = "Cl₂", ReducingAgent = "Br⁻", Others = new[] { "Cl⁻", "Br₂", "K⁺" } },
            new Reaction { Story = "Acidified potassium permanganate is added to a solution of iron(II) sulphate.", Skeleton = "MnO₄⁻ + Fe²⁺ → Mn²⁺ + Fe³⁺ (in acid)",
                Ox = H(new[] { ("Fe²⁺", 1) }, new[] { ("Fe³⁺", 1) }, 1, false), Red = H(new[] { ("MnO₄⁻", 1), ("H⁺", 8) }, new[] { ("Mn²⁺", 1), ("H₂O", 4) }, 5, true),
                Reduced = ("Mn", "+7", "+2"), Oxidised = ("Fe", "+2", "+3"), OxidisingAgent = "MnO₄⁻", ReducingAgent = "Fe²⁺", Others = new[] { "Mn²⁺", "Fe³⁺", "H⁺" } },
            new Reaction { Story = "Acidified potassium dichromate is added to a solution of iron(II) sulphate.", Skeleton = "Cr₂O₇²⁻ + Fe²⁺ → Cr³⁺ + Fe³⁺ (in acid)",
                Ox = H(new[] { ("Fe²⁺", 1) }, new[] { ("Fe³⁺", 1) }, 1, false), Red = H(new[] { ("Cr₂O₇²⁻", 1), ("H⁺", 14) }, new[] { ("Cr³⁺", 2), ("H₂O", 7) }, 6, true),
                Reduced = ("Cr", "+6", "+3"), Oxidised = ("Fe", "+2", "+3"), OxidisingAgent = "Cr₂O₇²⁻", ReducingAgent = "Fe²⁺", Others = new[] { "Cr³⁺", "Fe³⁺", "H⁺" } },
            new Reaction { Story = "Acidified potassium permanganate is added to hydrochloric acid.", Skeleton = "MnO₄⁻ + Cl⁻ → Mn²⁺ + Cl₂ (in acid)",
                Ox = H(new[] { ("Cl⁻", 2) }, new[] { ("Cl₂", 1) }, 2, false), Red = H(new[] { ("MnO₄⁻", 1), ("H⁺", 8) }, new[] { ("Mn²⁺", 1), ("H₂O", 4) }, 5, true),
                Reduced = ("Mn", "+7", "+2"), Oxidised = ("Cl", "−1", "0"), OxidisingAgent = "MnO₄⁻", ReducingAgent = "Cl⁻", Others = new[] { "Mn²⁺", "Cl₂", "H⁺" } },
            new Reaction { Story = "Copper is placed in concentrated nitric acid, and a brown gas, NO₂, forms.", Skeleton = "Cu + NO₃⁻ → Cu²⁺ + NO₂ (in acid)",
                Ox = H(new[] { ("Cu", 1) }, new[] { ("Cu²⁺", 1) }, 2, false), Red = H(new[] { ("NO₃⁻", 1), ("H⁺", 2) }, new[] { ("NO₂", 1), ("H₂O", 1) }, 1, true),
                Reduced = ("N", "+5", "+4"), Oxidised = ("Cu", "0", "+2"), OxidisingAgent = "NO₃⁻", ReducingAgent = "Cu", Others = new[] { "Cu²⁺", "NO₂", "H⁺" } },
            new Reaction { Story = "Hydrogen peroxide is added to an acidified solution of iron(II) sulphate.", Skeleton = "H₂O₂ + Fe²⁺ → H₂O + Fe³⁺ (in acid)",
                Ox = H(new[] { ("Fe²⁺", 1) }, new[] { ("Fe³⁺", 1) }, 1, false), Red = H(new[] { ("H₂O₂", 1), ("H⁺", 2) }, new[] { ("H₂O", 2) }, 2, true),
                Reduced = ("O", "−1", "−2"), Oxidised = ("Fe", "+2", "+3"), OxidisingAgent = "H₂O₂", ReducingAgent = "Fe²⁺", Others = new[] { "H₂O", "Fe³⁺", "H⁺" } }
        };

        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; }

        Reaction now; int done, wrong, solved; readonly List<Move> steps = new List<Move>();
        AtpForcesBoard board; Sign story, skeleton, result; readonly Sign[] log = new Sign[7]; LabChoice reaction, pick;

        public override string Id => "redox-balancer";
        public override string Title => "The redox balancer: half-reactions to the net equation";
        public override string Topic => "Redox reactions";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Write the oxidation and reduction half-reactions of a redox reaction, make the electrons equal, and write the balanced net equation. Then name the oxidising and reducing agents.";
        public override string[] Method => new[]
        {
            "Choose a reaction and read its unbalanced equation.",
            "Find the atom whose oxidation number goes down: it is reduced.",
            "Choose each half-reaction. Oxidation loses electrons, reduction gains electrons. In acid, balance oxygen with H₂O and hydrogen with H⁺.",
            "Multiply the half-reactions so that the electrons lost equal the electrons gained, and add them. The electrons cancel.",
            "Name the oxidising agent and the reducing agent."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The reaction"), ("Dependent", "The half-reactions and the net equation"), ("Controlled", "Acidic solution where the reaction needs H⁺") };
        public override string[] Safety => new[] { "Acidified permanganate and dichromate are strong oxidising agents: wear gloves and goggles. Dichromate is toxic.", "Concentrated nitric acid is corrosive, and NO₂ is a toxic brown gas: use a fume cupboard." };
        public override string Model => "Each half-reaction is taken from the table of standard reduction potentials, read in the direction that the reaction goes.";
        public override string[] DataSheet => new[] { "Oxidation: a loss of electrons, the oxidation number goes up", "Reduction: a gain of electrons, the oxidation number goes down", "Oxidising agent: the substance that is reduced", "Reducing agent: the substance that is oxidised" };

        public Reaction Now => now; public List<Move> Steps => steps; public int Done => done; public bool Solved => done == steps.Count;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            story = board.Words("", 0, 3.3, 0.28); skeleton = board.Words("", 0, 2.6, 0.38, "7C2D12");
            result = board.Words("", 0, 1.95, 0.32, "047857");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 0, 1.25 - 0.62 * i, 0.32, "0F172A");
            reaction = Choice("reaction", "Reaction", Reactions.Select(r => r.Skeleton.Replace(" (in acid)", "")).ToArray(), () => Start(Reactions[reaction.Index]));
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Check, true).Visible = () => !Solved;
            Button("next", "Next reaction", () => reaction.Set((reaction.Index + 1) % Reactions.Length), true).Visible = () => Solved;
            Read("Steps", () => $"{done} of {steps.Count}"); Read("Solved", () => solved.ToString());
            Table.Columns = new[] { new Column("Reaction"), new Column("Electrons moved", "", 0), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            Start(Reactions[0]); Ask();
        }

        void Start(Reaction r) { now = r; done = 0; wrong = 0; Plan(); pick.Options = steps[0].Options; pick.Index = 0; Message = r.Story + " " + steps[0].Ask; }

        /// <summary>Adds a step whose options are the right one and its slips, in a random order.</summary>
        void Add(string ask, string line, string right, params (string text, string help)[] slips)
        {
            var all = new List<(string text, string help)> { (right, "") };
            foreach (var s in slips) if (all.Count < 4 && all.All(a => a.text != s.text)) all.Add(s);
            var order = Enumerable.Range(0, all.Count).OrderBy(_ => Random.Next()).ToList();
            steps.Add(new Move { Ask = ask, Line = line, Options = order.Select(j => all[j].text).ToArray(), Right = order.IndexOf(0), Help = order.Select(j => all[j].help).ToArray() });
        }

        void Plan()
        {
            var r = now; steps.Clear(); var (re, rf, rt) = r.Reduced; var (oe, of, ot) = r.Oxidised;
            Add("Which atom is reduced, and how does its oxidation number change?", $"Reduced: {re}, from {rf} to {rt}. Oxidised: {oe}, from {of} to {ot}.", $"{re}: from {rf} to {rt}",
                ($"{oe}: from {of} to {ot}", $"The oxidation number of {oe} goes up: {oe} loses electrons, so it is oxidised, not reduced."),
                ($"{re}: from {rt} to {rf}", $"Read the equation from left to right: {re} starts at {rf} and ends at {rt}."),
                (r.Red.Left.Any(x => x.sp == "H⁺") ? "H: from +1 to +1" : $"{oe}: from {ot} to {of}", r.Red.Left.Any(x => x.sp == "H⁺") ? "The oxidation number of H stays +1: it is neither oxidised nor reduced." : $"Read the equation from left to right: {oe} starts at {of}."));

            var ox = r.Ox; var red = r.Red;
            Add("Which is the oxidation half-reaction?", "Oxidation: " + ox.Text(), ox.Text(),
                (ox.Text(flipE: true), "Oxidation is a loss of electrons, so the electrons are on the right of the arrow."),
                (ox.Text(reverse: true), "That is the reduction of the product, the reverse reaction. Here the reaction goes from left to right."),
                (ox.Text(e: ox.E + 1), $"Count the charges: both sides must have the same total charge. {ox.E} electron{(ox.E == 1 ? "" : "s")} balance it."));
            bool acid = red.Left.Any(x => x.sp == "H⁺");
            var redSlips = new List<(string, string)>
            {
                (red.Text(flipE: true), "Reduction is a gain of electrons, so the electrons are on the left of the arrow."),
                (red.Text(e: red.E + (red.E > 1 ? -1 : 1)), $"Count the charges: both sides must have the same total charge. {red.E} electron{(red.E == 1 ? "" : "s")} balance it.")
            };
            if (acid)
            {
                var bare = new Half { Left = red.Left.Where(x => x.sp != "H⁺").ToArray(), Right = red.Right.Where(x => x.sp != "H₂O").ToArray(), E = red.E, GainsOnLeft = true };
                redSlips.Insert(0, (bare.Text(), "The oxygen atoms are not balanced. In acid, add H₂O to the side that needs oxygen, and H⁺ to the other side."));
            }
            else redSlips.Add((red.Text(reverse: true), "That is the oxidation of the product, the reverse reaction. Here the reaction goes from left to right."));
            Add("Which is the reduction half-reaction?", "Reduction: " + red.Text(), red.Text(), redSlips.ToArray());

            int a = r.TimesOx, b = r.TimesRed;
            string M(int x, int y) => $"Oxidation × {x}, reduction × {y}";
            Add($"How do you make the electrons equal? Oxidation loses {ox.E}, reduction gains {red.E}.", $"Electrons: {ox.E} × {a} = {red.E} × {b} = {r.L}", M(a, b),
                (M(b, a), "Multiply so that the electrons lost equal the electrons gained. Try the numbers the other way round."),
                (M(1, 1), $"As written, {ox.E} electron{(ox.E == 1 ? " is" : "s are")} lost and {red.E} gained. These must be equal before you add."),
                (M(2 * a, 2 * b), "That makes the electrons equal, but use the smallest whole numbers."),
                (M(a, b + 1), $"Then {ox.E * a} electron{(ox.E * a == 1 ? " is" : "s are")} lost but {red.E * (b + 1)} gained. They must be equal."),
                (M(a + 1, b), $"Then {ox.E * (a + 1)} electrons are lost but {red.E * b} gained. They must be equal."));

            var slips = new List<(string, string)> { (r.Net(a, b, true), "The electrons cancel: they are lost and gained in the same number, so they don't appear in the net equation.") };
            if (a != 1 || b != 1) slips.Add((r.Net(1, 1), "Multiply each half-reaction first, so that the electrons cancel. Check that the charges are the same on both sides."));
            var parts = r.Net(a, b).Split(new[] { " → " }, StringSplitOptions.None);
            slips.Add((parts[1] + " → " + parts[0], "That goes the other way. Write the reactants of the reaction on the left."));
            Add("Which is the balanced net equation?", "Net: " + r.Net(a, b), r.Net(a, b), slips.ToArray());

            Add("Which is the oxidising agent?", $"Oxidising agent: {r.OxidisingAgent}, which is reduced", r.OxidisingAgent,
                (r.ReducingAgent, $"{r.ReducingAgent} loses electrons: it is the reducing agent. The oxidising agent takes electrons."),
                (r.Others[0], $"{r.Others[0]} is a product. The agents are reactants."),
                (r.Others[2], $"{r.Others[2]} is not oxidised or reduced here."));
            Add("Which is the reducing agent?", $"Reducing agent: {r.ReducingAgent}, which is oxidised", r.ReducingAgent,
                (r.OxidisingAgent, $"{r.OxidisingAgent} gains electrons: it is the oxidising agent. The reducing agent gives electrons."),
                (r.Others[1], $"{r.Others[1]} is a product. The agents are reactants."),
                (r.Others[2], $"{r.Others[2]} is not oxidised or reduced here."));
        }

        public string Help(int choice) => Solved ? "" : choice == steps[done].Right ? "" : steps[done].Help[choice];

        void Check()
        {
            var h = Help(pick.Index);
            if (h != "") { wrong++; Message = h; return; }
            done++;
            if (Solved)
            {
                solved++;
                Message = "Solved: " + now.Net(now.TimesOx, now.TimesRed) + ". " + (wrong == 0 ? "Every step was right the first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { now.Skeleton.Replace(" (in acid)", ""), now.L, wrong });
                return;
            }
            pick.Options = steps[done].Options; pick.Index = 0; Message = "Right: " + steps[done - 1].Line.TrimEnd('.') + ". " + steps[done].Ask;     // the line just written, readable on a phone
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 3.0 : 2.9, 0, phone ? 23 : 20, 0, 3);
            story.Text = phone ? "" : now.Story; skeleton.Text = now.Skeleton;
            var lines = steps.Take(done).Select(s => s.Line).Where(l => l != "").ToList();
            for (int i = 0; i < log.Length; i++) log[i].Text = i < lines.Count ? lines[i] : "";
            result.Text = Solved ? $"{now.L} electron{(now.L == 1 ? "" : "s")} move from {now.ReducingAgent} to {now.OxidisingAgent}" : "";
        }

        protected override Cell[] Measure() { Message = "Each reaction that you balance is recorded by itself."; return null; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Oxidation in words", Marks = 2, Ask = "Which statement defines oxidation in terms of electrons?",
                Options = new[] { "A loss of electrons", "A gain of electrons", "A gain of oxygen only", "A loss of protons" },
                Why = "OIL RIG: oxidation is loss, reduction is gain, of electrons.",
                Slips = { new Slip { Option = 1, Code = "gain", Help = "A gain of electrons is reduction." }, new Slip { Option = 2, Code = "oxygen", Help = "Give the definition in terms of electrons." }, new Slip { Option = 3, Code = "protons", Help = "Redox is about electrons, not protons." } }
            });
            Questions.Add(new Question
            {
                Concept = "An oxidising agent in words", Marks = 2, Ask = "Which statement defines an oxidising agent?",
                Options = new[] { "A substance that accepts electrons, and is itself reduced", "A substance that donates electrons, and is itself oxidised", "A substance that contains oxygen", "A substance that is oxidised" },
                Why = "An oxidising agent takes electrons from another substance, so it is reduced.",
                Slips = { new Slip { Option = 1, Code = "reducing-agent", Help = "That is a reducing agent." }, new Slip { Option = 2, Code = "oxygen", Help = "Many oxidising agents, such as Cl₂, have no oxygen." }, new Slip { Option = 3, Code = "oxidised", Help = "An oxidising agent is reduced." } }
            });
            Questions.Add(new Question
            {
                Concept = "Oxidation number of Mn in MnO₄⁻", Marks = 2, Ask = "What is the oxidation number of manganese in the permanganate ion, MnO₄⁻?",
                Options = new[] { "+7", "+8", "−1", "+6" },
                Why = "x + 4(−2) = −1, so x = +7.",
                Slips = { new Slip { Option = 1, Code = "ignored-charge", Help = "The ion has a charge of −1: the oxidation numbers add up to −1, not 0." }, new Slip { Option = 2, Code = "charge", Help = "That is the charge of the whole ion." }, new Slip { Option = 3, Code = "arithmetic", Help = "x − 8 = −1." } }
            });
            Questions.Add(new Question
            {
                Concept = "The reduction half-reaction in acid", Marks = 2, Ask = "Which is the balanced reduction half-reaction of the dichromate ion in acid?",
                Options = new[] { "Cr₂O₇²⁻ + 14H⁺ + 6e⁻ → 2Cr³⁺ + 7H₂O", "Cr₂O₇²⁻ + 6e⁻ → 2Cr³⁺", "Cr₂O₇²⁻ + 14H⁺ → 2Cr³⁺ + 7H₂O + 6e⁻", "Cr₂O₇²⁻ + 14H⁺ + 3e⁻ → 2Cr³⁺ + 7H₂O" },
                Why = "Seven O atoms become seven H₂O, which needs 14 H⁺; then 6 electrons balance the charge: +12 on the left, +6 on the right.",
                Slips = { new Slip { Option = 1, Code = "no-oxygen", Help = "Balance the oxygen with H₂O and the hydrogen with H⁺." }, new Slip { Option = 2, Code = "electrons-right", Help = "Reduction gains electrons: they go on the left." }, new Slip { Option = 3, Code = "charge", Help = "Count the charges: +12 on the left must fall to +6." } }
            });
            Questions.Add(new Question
            {
                Concept = "The net equation", Marks = 3, Ask = "Which is the balanced net equation for the reaction of Al with Cu²⁺ ions?",
                Options = new[] { "2Al + 3Cu²⁺ → 2Al³⁺ + 3Cu", "Al + Cu²⁺ → Al³⁺ + Cu", "3Al + 2Cu²⁺ → 3Al³⁺ + 2Cu", "2Al + 3Cu²⁺ + 6e⁻ → 2Al³⁺ + 3Cu + 6e⁻" },
                Why = "Al loses 3 electrons and Cu²⁺ gains 2: multiply by 2 and 3 so that 6 electrons move, and they cancel.",
                Slips = { new Slip { Option = 1, Code = "not-multiplied", Help = "The charges don't balance: +2 on the left, +3 on the right." }, new Slip { Option = 2, Code = "swapped", Help = "3 Al would lose 9 electrons, but 2 Cu²⁺ gain only 4." }, new Slip { Option = 3, Code = "electrons-left-in", Help = "The electrons cancel: leave them out of the net equation." } }
            });
        }
    }
}
