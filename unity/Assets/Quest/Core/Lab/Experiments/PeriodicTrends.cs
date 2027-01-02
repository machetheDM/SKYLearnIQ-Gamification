using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, the periodic table. Every Grade 10 Paper 2 counted in docs/physical-sciences-grade-10-plan.md asks for a trend and its
    /// reason, about 11 of 100 marks: atomic radius, first ionisation energy or electronegativity across a period or down a group, and
    /// now and then why a second ionisation energy is much larger. The marks go to a chain of reasons: the same number of energy levels
    /// (or one more), more protons (a larger nuclear charge), a stronger (or weaker) pull on the outer electrons, so the property
    /// changes. The learner picks a property and a row or column, sees the values as bars, and builds the explanation point by point.
    /// </summary>
    public class PeriodicTrends : Experiment, IGrade10
    {
        public static readonly string[] Properties = { "Atomic radius", "First ionisation energy", "Electronegativity" };
        public static readonly string[] Rows = { "Across period 3 (Na to Cl)", "Down group 1 (Li to K)", "Down group 17 (F to Br)" };
        static readonly string[][] Elements = { new[] { "Na", "Mg", "Al", "Si", "P", "S", "Cl" }, new[] { "Li", "Na", "K" }, new[] { "F", "Cl", "Br" } };
        // pm, kJ·mol⁻¹, Pauling: data-book values
        static readonly Dictionary<string, (double r, double ie, double en)> Data = new Dictionary<string, (double, double, double)>
        {
            ["Na"] = (186, 496, 0.9), ["Mg"] = (160, 738, 1.2), ["Al"] = (143, 578, 1.5), ["Si"] = (118, 787, 1.8), ["P"] = (110, 1012, 2.1), ["S"] = (104, 1000, 2.5), ["Cl"] = (99, 1251, 3.0),
            ["Li"] = (152, 520, 1.0), ["K"] = (231, 419, 0.8), ["F"] = (71, 1681, 4.0), ["Br"] = (114, 1140, 2.8)
        };
        public class Move { public string Ask; public string[] Options; public int Right; public string[] Help; public string Line; }
        public readonly List<Move> Steps = new List<Move>(); int done;
        Plane plane; readonly List<Outline> bars = new List<Outline>(); readonly List<Name> labels = new List<Name>(); readonly List<Name> values = new List<Name>(); Sign board; LabChoice prop, row, pick;

        public override string Id => "periodic-trends";
        public override string Title => "Trends in the periodic table, point by point";
        public override string Topic => "The periodic table";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See how atomic radius, first ionisation energy and electronegativity change across a period and down a group, and explain each trend with the nuclear charge, the energy levels and the pull on the outer electrons.";
        public override string[] Method => new[]
        {
            "Choose a property and a row or column of the periodic table. Read the bars.",
            "Build the explanation: choose the right point at each step. A wrong point gets help.",
            "When the explanation is complete, record the trend, and try another property or direction."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The element's place in the periodic table"), ("Dependent", "Its atomic radius, first ionisation energy or electronegativity"), ("Controlled", "The values come from one data book") };
        public override string[] Safety => new[] { "Potassium and sodium react violently with water: a teacher shows them, behind a screen." };
        public override string Model => "These are data-book values. The small dips in ionisation energy (from Mg to Al and from P to S) come from how the p electrons fill, which the Grade 10 papers ask only now and then.";
        public override string[] DataSheet => new[] { "First ionisation energy: the energy needed per mole to remove the first electron from an atom in the gas phase", "Electronegativity: how strongly an atom attracts the bonding electrons in a bond", "Atomic radius: half the distance between the nuclei of two bonded atoms" };

        public bool Solved => done == Steps.Count; public int Done => done;
        public double Value(string el) { var d = Data[el]; return prop.Index == 0 ? d.r : prop.Index == 1 ? d.ie : d.en; }
        public string[] Here => Elements[row.Index];

        protected override void Build()
        {
            Scene.Look(0, 1.85, 0, 9, 0, 2);
            plane = new Plane(Scene, 0, 7, -0.12, 1.12, 0.78, 2.2, new V3(-2.75, 0.55, 0)) { Grid = false, Numbers = false, Axes = true, BoardAlpha = 0.97, NameX = "", NameY = "" };
            for (int i = 0; i < 7; i++) { var b = plane.Polygon("1D4ED8", "60A5FA"); b.Alpha = 0.8; bars.Add(b); var l = plane.Name("", i + 0.5, -0.07); l.Middle = true; l.Pixels = 17; labels.Add(l); var v = plane.Name("", i + 0.5, 0.05); v.Middle = true; values.Add(v); }
            board = Scene.Label("", 0, 3.5, 0, 0.19, "0F172A");
            prop = Choice("prop", "Property", Properties, Make); row = Choice("row", "Where", Rows, Make);
            pick = Choice("pick", "Step", new[] { "-" }); pick.Visible = () => !Solved;
            Button("check", "Check this point", Check, true).Visible = () => !Solved;
            Read("Points done", () => $"{done} of {Steps.Count}");
            Table.Columns = new[] { new Column("Property"), new Column("Where"), new Column("Trend") }; Table.Needed = 3; Table.MaxRows = 12;
            Make(); Ask();
        }

        /// <summary>Whether the property grows along the row or column.</summary>
        public bool Grows => Value(Here[Here.Length - 1]) > Value(Here[0]);

        void Add(string ask, string right, string line, params (string wrong, string help)[] others)
        {
            var all = new[] { (right, "") }.Concat(others).ToList();
            for (int i = all.Count - 1; i > 0; i--) { int j = Random.Next(i + 1); var t = all[i]; all[i] = all[j]; all[j] = t; }
            Steps.Add(new Move { Ask = ask, Line = line, Options = all.Select(x => x.Item1).ToArray(), Right = all.FindIndex(x => x.Item2 == ""), Help = all.Select(x => x.Item2).ToArray() });
        }

        void Make()
        {
            if (plane == null) return; Steps.Clear(); done = 0; bool across = row.Index == 0; string what = Properties[prop.Index].ToLowerInvariant();
            Add("1. The energy levels", across ? "The same number of energy levels: the outer electrons are in the same level" : "One more energy level for each element down the group",
                across ? "Same energy levels." : "One more energy level each time.",
                (across ? "One more energy level for each element" : "The same number of energy levels", across ? "Along a period the outer electrons stay in the same energy level." : "Each period down the group adds an energy level."),
                ("The number of neutrons decides it", "Neutrons have no charge: they don't pull on electrons."));
            Add("2. The nucleus", across ? "More protons: the nuclear charge increases" : "The outer electrons are further from the nucleus, and the inner electrons shield them",
                across ? "More protons, a larger nuclear charge." : "Further away, and shielded.",
                (across ? "Fewer protons: the nuclear charge decreases" : "The outer electrons are closer to the nucleus", across ? "The atomic number goes up by one each time." : "A new energy level is further out."),
                ("The nucleus gets smaller", "The size of the nucleus isn't what matters here. What about its charge, or the distance?"));
            Add("3. The pull on the outer electrons", across ? "The nucleus pulls the outer electrons more strongly" : "The nucleus pulls the outer electrons less strongly",
                across ? "A stronger pull on the outer electrons." : "A weaker pull on the outer electrons.",
                (across ? "The nucleus pulls the outer electrons less strongly" : "The nucleus pulls the outer electrons more strongly", across ? "More protons at the same distance pull harder." : "Further away and shielded means a weaker pull."),
                ("The outer electrons repel the nucleus", "Electrons and protons attract each other."));
            string up = Grows ? "increases" : "decreases", down = Grows ? "decreases" : "increases";
            Add($"4. So the {what} …", up, $"So the {what} {up}.", (down, "Look at the bars, and think: a stronger pull makes an atom smaller, holds its electrons harder, and attracts bonding electrons more."), ("stays the same", "The bars change."));
            Offer(); Message = $"{Properties[prop.Index]} {char.ToLowerInvariant(Rows[row.Index][0]) + Rows[row.Index].Substring(1)}. Read the bars, then explain the trend point by point.";
        }

        void Offer() { if (Solved) return; pick.Label = Steps[done].Ask; pick.Options = Steps[done].Options; pick.Index = 0; }

        void Check()
        {
            if (Solved) return; var m = Steps[done];
            if (pick.Index != m.Right) { Message = m.Help[pick.Index]; return; }
            done++; Message = Solved ? "The explanation is complete: " + string.Join(" ", Steps.Select(s => s.Line)) + " Record it." : "Right. " + m.Line; Offer();
        }

        protected override void Tick(double dt)
        {
            var els = Here; double max = els.Max(Value);
            for (int i = 0; i < 7; i++)
            {
                bool on = i < els.Length; double h = on ? Value(els[i]) / max : 0;
                bars[i].Visible = on; bars[i].Points = on ? new[] { (i + 0.15, 0.0), (i + 0.85, 0.0), (i + 0.85, h), (i + 0.15, h) } : new (double, double)[0];
                labels[i].Text = on ? els[i] : ""; values[i].Text = on ? Num(Value(els[i]), prop.Index == 2 ? 1 : 0) : ""; values[i].To(i + 0.5, h + 0.06);
            }
            board.Text = Properties[prop.Index] + (prop.Index == 0 ? " (pm)" : prop.Index == 1 ? " (kJ·mol⁻¹)" : "") + ": " + Rows[row.Index];
            board.Text += Solved ? "\n" + string.Join(" ", Steps.Select(s => s.Line)) : "";
        }

        protected override Cell[] Measure()
        {
            if (!Solved) { Message = "Finish the explanation first."; return null; }
            if (Table.Rows.Any(r => r[0].Text == Properties[prop.Index] && r[1].Text == Rows[row.Index])) { Message = "This trend is recorded already. Choose another."; return null; }
            return new Cell[] { Properties[prop.Index], Rows[row.Index], Grows ? "Increases" : "Decreases" };
        }

        public override Graph Graph() => null;

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "First ionisation energy in words", Marks = 2, Ask = "Which statement defines the first ionisation energy?",
                Options = new[] { "The energy needed per mole to remove the first electron from an atom in the gas phase", "The energy released when an atom gains an electron", "How strongly an atom attracts the electrons in a bond", "The energy needed to break one mole of bonds" },
                Why = "Ionisation energy is needed (it is taken in), for one mole of gas atoms, and it removes the outermost electron.",
                Slips = { new Slip { Option = 1, Code = "electron-affinity", Help = "That is electron affinity." }, new Slip { Option = 2, Code = "electronegativity", Help = "That is electronegativity." } }
            });
            Questions.Add(new Question
            {
                Concept = "Atomic radius across a period", Marks = 3, Ask = "Why is the atomic radius of chlorine smaller than that of magnesium?",
                Options = new[] { "Cl has more protons and the same number of energy levels, so its nucleus pulls the outer electrons closer", "Cl has more electrons, so it is smaller", "Cl is a non-metal and Mg is a metal", "Cl has fewer energy levels than Mg" },
                Why = "Both are in period 3. Cl has 17 protons and Mg 12, so Cl's nucleus pulls its outer electrons, in the same energy level, closer.",
                Slips = { new Slip { Option = 1, Code = "more-electrons-smaller", Help = "More electrons alone would make an atom bigger. What about the protons?" }, new Slip { Option = 3, Code = "levels", Help = "Both are in period 3: the same number of energy levels." } }
            });
            Questions.Add(new Question
            {
                Concept = "Ionisation energy down a group", Marks = 2, Ask = "How does the first ionisation energy change down group 2, and why?",
                Options = new[] { "It decreases: the outer electrons are further from the nucleus and shielded, so they are removed more easily", "It increases: there are more protons", "It stays the same: all group 2 elements have two valence electrons", "It increases: the atoms are bigger" },
                Why = "Each element down the group has one more energy level. The extra distance and shielding outweigh the extra protons.",
                Slips = { new Slip { Option = 1, Code = "protons-win", Help = "The protons increase, but so do the distance and the shielding. Which wins down a group?" } }
            });
            Questions.Add(new Question
            {
                Concept = "The second ionisation energy", Marks = 3, Ask = "The second ionisation energy of sodium is much larger than its first. Why?",
                Options = new[] { "The second electron comes from a full inner energy level, closer to the nucleus and less shielded", "The second electron is further from the nucleus", "Na⁺ has more protons than Na", "The second electron is in the same energy level as the first" },
                Why = "Na has one electron in its third level. Once it is gone, the next electron comes from the full second level, much closer to the nucleus.",
                Slips = { new Slip { Option = 2, Code = "ion-more-protons", Help = "Removing an electron doesn't change the nucleus." }, new Slip { Option = 3, Code = "same-level", Help = "Sodium has only one electron in its outer level." } }
            });
            Questions.Add(new Question
            {
                Concept = "Reactivity of group 1", Marks = 2, Ask = "Why does potassium react more vigorously with water than lithium?",
                Options = new[] { "K's outer electron is further from the nucleus, so it has a lower ionisation energy and is lost more easily", "K has a higher ionisation energy", "K has more valence electrons than Li", "K is a smaller atom" },
                Why = "Group 1 metals react by losing their outer electron. The further down the group, the more easily it is lost.",
                Slips = { new Slip { Option = 2, Code = "valence", Help = "All group 1 metals have one valence electron." } }
            });
        }
    }
}
