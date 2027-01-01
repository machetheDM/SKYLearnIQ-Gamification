using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, intermolecular forces: explain a property point by point. Forces between molecules are about a tenth of the written
    /// marks of Paper 2 in the November papers of 2022 to 2025, and 63 % of those marks are one explanation, worth 3 to 5 marks: why one
    /// small molecule boils higher, melts higher or has a lower vapour pressure than another (see docs/physical-sciences-grade-11-plan.md).
    /// The memos give a mark for each point: the strongest force of each substance, why one substance's forces are stronger, the energy
    /// to overcome them, and the property. The learner earns each point with a choice, and each wrong choice is a slip that the examiners
    /// report, such as breaking bonds instead of overcoming forces, or reasoning from molecular mass where the kind of force decides.
    /// The Grade 12 `organic-four-steps` does the same for organic compounds.
    /// </summary>
    public class ForcesPointByPoint : Experiment, IGrade11
    {
        public static readonly string[] Forces = { "London forces only", "Dipole–dipole forces", "Hydrogen bonds" };
        public static readonly string[] Properties = { "boiling point", "melting point", "vapour pressure" };

        /// <summary>A substance: its formula, molar mass, strongest force, boiling point and the reason for that force.</summary>
        public class Substance { public string Name, Why; public double M, Boils, Melts; public int Force; }
        static Substance S(string name, double m, int force, double boils, double melts, string why) => new Substance { Name = name, M = m, Force = force, Boils = boils, Melts = melts, Why = why };
        public static readonly Dictionary<string, Substance> Data = new[]
        {
            S("H₂O", 18, 2, 100, 0, "H₂O has H bonded to O, a small, very electronegative atom."), S("H₂S", 34, 1, -60, -86, "H₂S is polar (bent), but S is not N, O or F."),
            S("HF", 20, 2, 20, -84, "HF has H bonded to F, a small, very electronegative atom."), S("HCl", 36.5, 1, -85, -114, "HCl is polar, but Cl is not N, O or F."),
            S("HBr", 81, 1, -67, -87, "HBr is polar, but Br is not N, O or F."), S("HI", 128, 1, -35, -51, "HI is polar, but I is not N, O or F."),
            S("NH₃", 17, 2, -33, -78, "NH₃ has H bonded to N, a small, very electronegative atom."), S("PH₃", 34, 1, -88, -133, "PH₃ is polar (pyramidal), but P is not N, O or F."),
            S("CH₄", 16, 0, -162, -182, "CH₄ is non-polar: it is tetrahedral and symmetrical."), S("CCl₄", 154, 0, 77, -23, "CCl₄ is non-polar: it is tetrahedral and symmetrical."),
            S("F₂", 38, 0, -188, -220, "F₂ is non-polar: both atoms are the same."), S("Cl₂", 71, 0, -34, -101, "Cl₂ is non-polar: both atoms are the same."),
            S("Br₂", 160, 0, 59, -7, "Br₂ is non-polar: both atoms are the same."), S("I₂", 254, 0, 184, 114, "I₂ is non-polar: both atoms are the same."),
            S("He", 4, 0, -269, -272, "He is a single atom: it has only London forces."), S("Ne", 20, 0, -246, -249, "Ne is a single atom: it has only London forces."), S("Ar", 40, 0, -186, -189, "Ar is a single atom: it has only London forces."),
            S("CO₂", 44, 0, -78, -78, "CO₂ is non-polar: it is linear, so its bond dipoles cancel."), S("SO₂", 64, 1, -10, -72, "SO₂ is polar: it is bent, so its bond dipoles don't cancel.")
        }.ToDictionary(x => x.Name);

        /// <summary>A comparison from the papers. Size is true where the kind of force is the same and the size of the molecules decides.</summary>
        public class Set { public string[] Names; public bool Size; public Substance[] All => Names.Select(n => Data[n]).ToArray(); public Substance Best => All.OrderByDescending(s => s.Boils).First(); }
        static Set T(bool size, params string[] names) => new Set { Names = names, Size = size };
        public static readonly Set[] Sets =
        {
            T(false, "H₂O", "H₂S"), T(false, "HF", "HCl"), T(false, "NH₃", "PH₃"), T(false, "CH₄", "H₂O"), T(false, "CO₂", "SO₂"),
            T(true, "HCl", "HBr", "HI"), T(true, "F₂", "Cl₂", "Br₂"), T(true, "Cl₂", "I₂"), T(true, "CH₄", "CCl₄"), T(true, "He", "Ne", "Ar")
        };

        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; public int Shows = -1; }

        Set now; int property, done, wrong, solved; readonly List<Move> steps = new List<Move>();
        AtpForcesBoard board; Sign heading, verdict; readonly Sign[] names = new Sign[3], masses = new Sign[3], forces = new Sign[3], points = new Sign[3]; readonly Shape[] bars = new Shape[3];
        readonly Sign[] log = new Sign[4]; LabChoice set, pick;

        public override string Id => "imf-point-by-point";
        public override string Title => "Forces between molecules: explain it point by point";
        public override string Topic => "Intermolecular forces";
        public override string Subject => "Chemistry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Explain why one small molecule has a higher boiling point or melting point, or a lower vapour pressure, than another, with the points that earn the marks.";
        public override string[] Method => new[]
        {
            "Name the strongest force between the molecules of each substance.",
            "Say why one substance has the stronger forces: the kind of force, or the size of the molecules.",
            "Say which substance needs more energy to OVERCOME its forces. Never write that bonds break: the molecules stay whole.",
            "State the property: the higher boiling point or melting point, or the lower vapour pressure. The data then show on the board."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The substance"), ("Dependent", "The boiling point, melting point or vapour pressure"), ("Controlled", "The pressure: boiling points are at sea level") };
        public override string[] Safety => new[] { "Many of these substances are toxic or corrosive gases. This activity uses data only." };
        public override string Model => "Boiling and melting points are from data tables at 101,3 kPa, rounded to whole degrees. CO₂ turns straight into a gas at −78 °C. The bars show the boiling points to scale.";
        public override string[] DataSheet => new[] { "Hydrogen bonds: H bonded to N, O or F, attracted to a lone pair on N, O or F of another molecule", "Hydrogen bonds > dipole–dipole forces > London forces, for molecules of about the same size", "London forces grow with the size of the molecule: more electrons, more easily polarised", "Boiling point: the temperature at which the vapour pressure equals the atmospheric pressure" };

        static double Row(int i) => 2.5 - 0.6 * i;
        public Set Now => now; public List<Move> Steps => steps; public int Done => done; public bool Solved => done == steps.Count; public int Property => property;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            heading = board.Words("", 0, 3.35, 0.32, "7C2D12");
            // one row for each substance: its name, molar mass, strongest force, and a bar for its boiling point
            for (int i = 0; i < 3; i++)
            {
                double y = Row(i);
                names[i] = board.Words("", -5.6, y, 0.38); masses[i] = board.Words("", -4.0, y, 0.24, "475569");
                forces[i] = board.Words("", -1.6, y, 0.26, "1D4ED8"); points[i] = board.Words("", 5.9, y, 0.26, "B91C1C");
                bars[i] = board.Line("F87171", 0.3, board.At(0.6, y, 0) - board.At(0, 0, 0), board.At(0.7, y, 0) - board.At(0, 0, 0));
            }
            verdict = board.Words("", 0, 0.65, 0.27, "047857");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 0, 0.05 - 0.55 * i, 0.27, "0F172A");
            board.Words("Boiling point", 2.85, 3.0, 0.24, "475569");
            set = Choice("set", "Compare", Sets.Select(s => string.Join(", ", s.Names)).ToArray(), () => Start(Sets[set.Index]));
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => !Solved;
            Button("check", "Check this point", Check, true).Visible = () => !Solved;
            Button("next", "Next comparison", () => set.Set((set.Index + 1) % Sets.Length), true).Visible = () => Solved;
            Read("Points", () => $"{done} of {steps.Count}"); Read("Solved", () => solved.ToString());
            Table.Columns = new[] { new Column("Substances"), new Column("Property"), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            Start(Sets[0]); Ask();
        }

        void Start(Set s) { now = s; property = Random.Next(3); if (property == 1 && s.Names.Contains("CO₂")) property = 0;      // CO₂ doesn't melt at 101,3 kPa
             done = 0; wrong = 0; Plan(); pick.Options = steps[0].Options; pick.Index = 0; Message = Question() + " " + steps[0].Ask; }

        string Question()
        {
            var all = now.Names; string list = all.Length == 2 ? $"{all[0]} and {all[1]}" : $"{all[0]}, {all[1]} and {all[2]}";
            return property == 2 ? $"Explain the difference in vapour pressure of {list} at the same temperature." : $"Explain the difference in the {Properties[property]}s of {list}.";
        }

        void Add(string ask, string line, int shows, string right, params (string text, string help)[] slips)
        {
            var all = new List<(string text, string help)> { (right, "") };
            foreach (var x in slips) if (all.Count < 4 && all.All(a => a.text != x.text)) all.Add(x);
            var order = Enumerable.Range(0, all.Count).OrderBy(_ => Random.Next()).ToList();
            steps.Add(new Move { Ask = ask, Line = line, Shows = shows, Options = order.Select(j => all[j].text).ToArray(), Right = order.IndexOf(0), Help = order.Select(j => all[j].help).ToArray() });
        }

        void Plan()
        {
            steps.Clear(); var all = now.All; var best = now.Best; var rest = all.Where(x => x != best).ToArray();
            bool three = all.Length == 3; string er = three ? "strongest" : "stronger", others = three ? "the others" : rest[0].Name;
            // point 1 for each substance: its strongest force
            for (int i = 0; i < all.Length; i++)
            {
                var s = all[i];
                var help = new[] { s.Name + " has more than London forces. " + s.Why, s.Force == 2 ? "Look for H bonded to N, O or F. " + s.Why : s.Why, s.Force == 0 ? s.Why + " It has no permanent dipole." : s.Why + " Hydrogen bonds need H bonded to N, O or F." };
                var slips = Enumerable.Range(0, 3).Where(j => j != s.Force).Select(j => (Forces[j], help[j])).ToArray();
                Add($"What is the strongest force between {s.Name} {(s.Name.Length <= 2 && "HeNeAr".Contains(s.Name) ? "atoms" : "molecules")}?", $"{s.Name}: {Forces[s.Force].ToLower()}", i, Forces[s.Force], slips);
            }
            // point 2: why the best has the stronger forces
            if (!now.Size)
            {
                string kind = best.Force == 2 ? "hydrogen bonds" : "dipole–dipole forces", weak = rest.Max(r => r.Force) == 1 ? "dipole–dipole forces" : "London forces";
                bool heavier = rest.Any(r => r.M > best.M);
                Add($"Why are the forces between {best.Name} molecules {er}?", $"{best.Name} has {kind}, which are stronger than the {weak} of {others}", -1,
                    $"{Cap(kind)} are stronger than {weak}",
                    heavier ? ("It has the larger molecular mass", $"{rest.First(r => r.M > best.M).Name} is heavier ({Num(rest.First(r => r.M > best.M).M, 1)} g·mol⁻¹), yet {best.Name} boils higher. The kind of force decides here.")
                            : ("It is non-polar", $"{best.Name} is polar. " + best.Why),
                    ("Its covalent bonds are stronger", "The bonds inside the molecules don't break when a substance boils or melts. Compare the forces between the molecules."),
                    ($"{Cap(weak)} are stronger than {kind}", $"For molecules of about the same size, hydrogen bonds > dipole–dipole forces > London forces."));
            }
            else
            {
                bool polar = all.Any(a => a.Force == 1);
                Add($"Why are the forces between {best.Name} {(best.Name == "Ar" ? "atoms" : "molecules")} {er}?", $"{best.Name} is the largest, with the most electrons, so its London forces are {er}", -1,
                    "It is larger, with more electrons, so its London forces are stronger",
                    polar ? ("It is the most polar", $"HCl is the most polar of these, yet it boils lowest. All have dipole–dipole forces; the larger molecules have much stronger London forces.") : ("It is polar", $"{best.Name} is non-polar. The size of the molecules decides here."),
                    ("It has hydrogen bonds", $"{best.Name} has no H bonded to N, O or F."),
                    ("Its covalent bonds are stronger", "The bonds inside the molecules don't break when a substance boils or melts. Compare the forces between the molecules."));
            }
            // point 3: energy
            Add("Which statement about the energy is right?", $"More energy is needed to overcome the intermolecular forces in {best.Name}", -1,
                $"More energy is needed to overcome the intermolecular forces in {best.Name}",
                ($"More energy is needed to break the bonds in {best.Name}", "No bonds break: the molecules stay whole and only move apart. Write \"overcome the intermolecular forces\"."),
                ($"Less energy is needed to overcome the intermolecular forces in {best.Name}", $"Stronger forces need more energy to overcome."),
                ($"More energy is needed to overcome the intermolecular forces in {rest[0].Name}", $"{best.Name} has the {er} forces, so it needs more energy."));
            // point 4: the property
            string P(Substance s, bool high) => property == 2 ? $"{s.Name} has the {(high ? "higher" : "lower")} vapour pressure" : $"{s.Name} has the {(high ? "higher" : "lower")} {Properties[property]}";
            bool wantHigh = property != 2;
            Add($"So what about the {Properties[property]}?", P(best, wantHigh) + (three ? " of the three" : ""), 9, P(best, wantHigh),
                (P(best, !wantHigh), property == 2 ? "Stronger forces hold the molecules in the liquid, so fewer escape: the vapour pressure is lower." : $"Stronger forces need more energy, so a higher temperature: the {Properties[property]} is higher."),
                (P(rest[0], wantHigh), $"{rest[0].Name} has the weaker forces."),
                ((three ? "They all have" : "Both have") + $" the same {Properties[property]}", "The forces differ, so the property differs too."));
        }

        static string Cap(string t) => char.ToUpper(t[0]) + t.Substring(1);

        public string Help(int choice) => Solved ? "" : choice == steps[done].Right ? "" : steps[done].Help[choice];

        void Check()
        {
            var h = Help(pick.Index);
            if (h != "") { wrong++; Message = h; return; }
            done++;
            if (Solved)
            {
                solved++; var b = now.Best;
                Message = $"Solved: {b.Name} boils at {Num(b.Boils, 0)} °C. " + (wrong == 0 ? "Every point was right the first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { string.Join(", ", now.Names), Properties[property], wrong });
                return;
            }
            pick.Options = steps[done].Options; pick.Index = 0; Message = "Right: " + steps[done - 1].Line.TrimEnd('.') + ". " + steps[done].Ask;     // the line just written, readable on a phone
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 3.0 : 2.9, 0, phone ? 23 : 20, 0, 3);
            heading.Text = phone ? "" : Question();
            var all = now.All; double lo = -280, hi = 200;
            for (int i = 0; i < 3; i++)
            {
                bool on = i < all.Length; names[i].Visible = masses[i].Visible = forces[i].Visible = points[i].Visible = bars[i].Visible = on; if (!on) continue;
                var s = all[i]; names[i].Text = s.Name; masses[i].Text = $"M = {Num(s.M, 1)} g·mol⁻¹";
                forces[i].Text = steps.Take(done).Any(m => m.Shows == i) ? Forces[s.Force] : "";
                bool shown = Solved; points[i].Text = shown ? $"{Num(s.Boils, 0)} °C" : "?";
                double y = Row(i), end = 0.6 + 4.6 * (shown ? (s.Boils - lo) / (hi - lo) : 0.02);
                var from = board.At(0.6, y, 0) - board.At(0, 0, 0); var to = board.At(end, y, 0) - board.At(0, 0, 0); var n = new V3(0, 0.15, 0);
                bars[i].Set(new[] { from - n, from + n, to + n, to - n }, new[] { 0, 1, 2, 0, 2, 3 });
            }
            var lines = steps.Take(done).Where(m => m.Shows < 0 || m.Shows == 9).Select(m => m.Line).ToList();
            for (int i = 0; i < log.Length; i++) log[i].Text = i < lines.Count ? (i + 2) + ". " + lines[i] : "";
            verdict.Text = done >= now.Names.Length ? "1. The strongest force of each substance is beside its name." : "";
        }

        protected override Cell[] Measure() { Message = "Each comparison that you finish is recorded by itself."; return null; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Intermolecular forces in words", Marks = 2, Ask = "Which statement describes intermolecular forces?",
                Options = new[] { "Weak forces of attraction between molecules", "Strong forces between the atoms inside a molecule", "Forces between the protons and electrons in an atom", "Forces between the ions in an ionic crystal" },
                Why = "Intermolecular forces act between molecules. The covalent bonds inside a molecule are much stronger.",
                Slips = { new Slip { Option = 1, Code = "bonds", Help = "Those are interatomic forces: chemical bonds." }, new Slip { Option = 2, Code = "atom", Help = "That is inside one atom." }, new Slip { Option = 3, Code = "ionic", Help = "That is an ionic bond." } }
            });
            Questions.Add(new Question
            {
                Concept = "A hydrogen bond in words", Marks = 2, Ask = "Which statement describes a hydrogen bond?",
                Options = new[] { "An attraction between H bonded to N, O or F in one molecule and a lone pair on N, O or F of another molecule", "The covalent bond between H and O inside a water molecule", "Any force between two molecules that contain hydrogen", "The bond between two hydrogen atoms in H₂" },
                Why = "A hydrogen bond is an intermolecular force: between molecules, not inside one.",
                Slips = { new Slip { Option = 1, Code = "covalent", Help = "That is a covalent bond inside the molecule." }, new Slip { Option = 2, Code = "any-hydrogen", Help = "The H must be bonded to N, O or F. CH₄ has no hydrogen bonds." }, new Slip { Option = 3, Code = "h2", Help = "H₂ is non-polar and has only London forces between its molecules." } }
            });
            Questions.Add(new Question
            {
                Concept = "Boiling point in words", Marks = 2, Ask = "Which statement defines the boiling point?",
                Options = new[] { "The temperature at which the vapour pressure of a liquid equals the atmospheric pressure", "The temperature at which a liquid turns into a solid", "The temperature at which bubbles first appear", "The highest temperature that a liquid can reach in a closed container" },
                Why = "At the boiling point, the vapour pressure of the liquid equals the pressure above it.",
                Slips = { new Slip { Option = 1, Code = "freezing", Help = "That is the freezing point." }, new Slip { Option = 2, Code = "bubbles", Help = "Dissolved air makes bubbles long before boiling." }, new Slip { Option = 3, Code = "closed", Help = "Boiling is defined by the pressure above the liquid." } }
            });
            Questions.Add(new Question
            {
                Concept = "Which has hydrogen bonds", Marks = 1, Ask = "Between the molecules of which substance are there hydrogen bonds?",
                Options = new[] { "NH₃", "CH₄", "HCl", "H₂S" },
                Why = "NH₃ has H bonded to N.",
                Slips = { new Slip { Option = 1, Code = "ch4", Help = "C is not N, O or F." }, new Slip { Option = 2, Code = "hcl", Help = "Cl is not N, O or F: HCl has dipole–dipole forces." }, new Slip { Option = 3, Code = "h2s", Help = "S is not N, O or F: H₂S has dipole–dipole forces." } }
            });
            Questions.Add(new Question
            {
                Concept = "Ion–dipole forces", Marks = 1, Ask = "When sodium chloride dissolves in water, which force forms between the Na⁺ ions and the water molecules?",
                Options = new[] { "Ion–dipole forces", "Hydrogen bonds", "London forces only", "Covalent bonds" },
                Why = "An ion attracts the oppositely charged end of a polar water molecule: an ion–dipole force.",
                Slips = { new Slip { Option = 1, Code = "h-bond", Help = "Hydrogen bonds are between water molecules. Na⁺ is an ion." }, new Slip { Option = 2, Code = "london", Help = "Water is polar, and Na⁺ is charged: the force is stronger than London forces." }, new Slip { Option = 3, Code = "covalent", Help = "No new bonds form: the ions are surrounded by water molecules." } }
            });
        }
    }
}
