using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, both papers: the definitions drill, the Grade 10 twin of the Grade 11 drill. The Grade 10 papers counted in
    /// docs/physical-sciences-grade-10-plan.md open many questions with a definition for 2 marks: vectors, motion, energy, waves,
    /// charge and circuits in Paper 1; elements and compounds, isotopes, ionisation energy, bonding, melting and boiling, the mole and
    /// concentration in Paper 2. The learner fills each definition's blanks with the key words, and each wrong phrase says which mark
    /// it would lose. The definitions follow the wording of the Grade 10 examination guidelines.
    /// </summary>
    public class DefinitionsDrill10 : Experiment, IGrade10
    {
        static DefinitionsDrill.Blank B(string right, params (string, string)[] wrong) => new DefinitionsDrill.Blank { Right = right, Wrong = wrong };
        static DefinitionsDrill.Definition D(int paper, string topic, string term, string text, params DefinitionsDrill.Blank[] blanks) => new DefinitionsDrill.Definition { Paper = paper, Topic = topic, Term = term, Text = text, Blanks = blanks };

        public static readonly DefinitionsDrill.Definition[] All =
        {
            D(1, "Vectors and scalars", "Vector", "A physical quantity with {0}.",
                B("both magnitude and direction", ("magnitude only", "That is a scalar."), ("a direction only", "A vector has a size too."))),
            D(1, "Vectors and scalars", "Resultant vector", "The single vector that has the same effect as {0} acting together.",
                B("all the original vectors", ("the largest vector", "The resultant replaces ALL the vectors, not one of them."), ("the two opposite vectors", "Any number of vectors have a resultant."))),
            D(1, "Motion in one dimension", "Displacement", "The {0} of an object, from its start to its end.",
                B("change in position", ("total length of the path", "That is distance, a scalar."), ("speed", "Displacement is a position, in metres."))),
            D(1, "Motion in one dimension", "Velocity", "The {0} of position: displacement per unit time.",
                B("rate of change", ("total change", "Velocity is per second: a rate."), ("size", "Velocity is a rate, with a direction."))),
            D(1, "Motion in one dimension", "Acceleration", "The rate of change of {0}.",
                B("velocity", ("position", "That is velocity."), ("distance", "That is speed."))),
            D(1, "Mechanical energy", "Gravitational potential energy", "The energy an object has because of its {0}.",
                B("position in the gravitational field relative to a reference point", ("motion", "That is kinetic energy."), ("mass alone", "Its height above a reference point matters too."))),
            D(1, "Mechanical energy", "Kinetic energy", "The energy an object has because of its {0}.",
                B("motion", ("position", "That is potential energy."), ("mass", "An object at rest has no kinetic energy, whatever its mass."))),
            D(1, "Mechanical energy", "Conservation of mechanical energy", "In the absence of {0}, the total mechanical energy of an object {1}.",
                B("air resistance and other external forces", ("gravity", "Gravity is what changes Ep into Ek: it stays."), ("mass", "The mass doesn't stop energy from being conserved.")),
                B("remains constant", ("is zero", "Ep + Ek stays the same, not zero."), ("increases", "Energy isn't created."))),
            D(1, "Transverse pulses and waves", "Transverse wave", "A wave in which the particles of the medium vibrate {0} the direction of motion of the wave.",
                B("perpendicular to", ("parallel to", "That is a longitudinal wave."), ("in", "That describes a longitudinal wave."))),
            D(1, "Longitudinal waves and sound", "Longitudinal wave", "A wave in which the particles of the medium vibrate {0} the direction of motion of the wave.",
                B("parallel to", ("perpendicular to", "That is a transverse wave."), ("away from", "They vibrate back and forth, in line with the wave."))),
            D(1, "Transverse pulses and waves", "Amplitude", "The {0} of a particle from its rest position.",
                B("maximum disturbance", ("distance travelled", "The amplitude is how far it moves from rest, at most."), ("speed", "The amplitude is a distance."))),
            D(1, "Transverse pulses and waves", "Wavelength", "The distance between two successive points {0}.",
                B("in phase", ("at rest", "Points in phase, such as two crests."), ("of the medium", "Two points in phase: crest to crest, or compression to compression."))),
            D(1, "Transverse pulses and waves", "Frequency", "The number of {0} per second.",
                B("complete waves (or pulses)", ("metres", "That would be a speed."), ("vibrations of the source per minute", "Per second, in hertz."))),
            D(1, "Transverse pulses and waves", "Principle of superposition", "The {0} of the amplitudes of two pulses that occupy the same space at the same time.",
                B("algebraic sum", ("product", "The amplitudes add, with their signs."), ("difference", "Add them with their signs: a trough is negative."))),
            D(1, "Electrostatics", "Principle of conservation of charge", "The net charge of an isolated system {0} during any physical process.",
                B("remains constant", ("becomes zero", "The total stays what it was."), ("increases", "Charge is neither created nor destroyed."))),
            D(1, "Electrostatics", "Principle of charge quantisation", "Every charge in the universe is {0} the charge of an electron.",
                B("an integer multiple of", ("a fraction of", "No charge is smaller than e."), ("equal to", "A charge can be many electrons."))),
            D(1, "Electric circuits", "Potential difference", "The {0} between two points.",
                B("work done per unit positive charge", ("rate of flow of charge", "That is current."), ("opposition to current", "That is resistance."))),
            D(1, "Electric circuits", "Current", "The {0}.",
                B("rate of flow of charge", ("energy per charge", "That is potential difference."), ("number of electrons", "Per second: a rate."))),
            D(1, "Electric circuits", "Resistance", "The {0} of a material to the flow of electric current.",
                B("opposition", ("attraction", "Resistance opposes the current."), ("energy", "Resistance is measured in ohms, not joules."))),
            D(2, "Matter and classification", "Element", "A pure substance that {0} by chemical means.",
                B("cannot be broken down into simpler substances", ("can be broken down", "That is a compound."), ("can be separated", "A mixture can be separated by physical means."))),
            D(2, "Matter and classification", "Compound", "A pure substance of two or more elements {0}.",
                B("combined in a fixed ratio", ("mixed in any ratio", "That is a mixture."), ("that can be separated by filtering", "A compound needs a chemical change to break it down."))),
            D(2, "The atom", "Isotope", "Atoms of the same element with the same number of protons but {0}.",
                B("a different number of neutrons", ("a different number of electrons", "That makes an ion."), ("a different number of protons", "Then it would be a different element."))),
            D(2, "The atom", "Relative atomic mass", "The mass of an atom relative to {0} of a carbon-12 atom.",
                B("1/12 of the mass", ("the whole mass", "Carbon-12 would have a relative mass of 1, not 12."), ("the number of protons", "It compares masses."))),
            D(2, "The periodic table", "First ionisation energy", "The energy needed per mole to remove {0} from an atom in the gas phase.",
                B("the first electron", ("the last electron", "The first one out: the outermost."), ("a proton", "Ionisation removes electrons."))),
            D(2, "The periodic table", "Electronegativity", "A measure of the tendency of an atom {0}.",
                B("to attract a bonding pair of electrons", ("to lose electrons", "That is low ionisation energy."), ("to form ions", "It is about the shared pair in a bond."))),
            D(2, "Chemical bonding", "Covalent bond", "The {0} of at least one pair of electrons by two atoms.",
                B("sharing", ("transfer", "That is how ions form."), ("loss", "Both atoms keep the shared pair."))),
            D(2, "Chemical bonding", "Ionic bond", "The {0} between oppositely charged ions formed by the transfer of electrons.",
                B("electrostatic attraction", ("sharing of electrons", "That is a covalent bond."), ("repulsion", "Opposite charges attract."))),
            D(2, "States of matter and the kinetic molecular theory", "Melting point", "The temperature at which a solid {0}.",
                B("changes into a liquid", ("changes into a gas", "That is sublimation."), ("starts to heat up", "At the melting point the temperature stays the same while it melts."))),
            D(2, "States of matter and the kinetic molecular theory", "Boiling point", "The temperature at which the vapour pressure of a liquid {0}.",
                B("equals the atmospheric pressure", ("is zero", "Vapour pressure rises as it heats."), ("is greatest", "It boils when its vapour pressure reaches the pressure above it."))),
            D(2, "Physical and chemical change", "Law of conservation of mass", "The total mass of the {0} in a closed system.",
                B("reactants equals the total mass of the products", ("products is greater than that of the reactants", "Mass is neither created nor destroyed."), ("molecules stays the same", "The number of molecules can change."))),
            D(2, "Quantitative aspects of chemical change", "One mole", "The amount of substance that has {0}.",
                B("as many particles as there are atoms in 12 g of carbon-12", ("a mass of 12 g", "Only carbon-12 has a molar mass of 12 g."), ("one particle", "A mole is 6,02 × 10²³ particles."))),
            D(2, "Quantitative aspects of chemical change", "Concentration", "The number of moles of solute {0}.",
                B("per unit volume of solution", ("per unit mass of solvent", "Concentration is per dm³ of solution."), ("in the whole solution", "Per unit volume: mol·dm⁻³.")))
        };

        public class Move { public string Ask; public string[] Options; public int Right; public string[] Help; }
        DefinitionsDrill.Definition now; int done, wrong, solved, at; int[] order; readonly List<Move> steps = new List<Move>();
        AtpForcesBoard board; Sign term, topic, text, score; LabChoice paper, pick;
        public static readonly string[] Papers = { "Both papers", "Paper 1: physics", "Paper 2: chemistry" };

        public override string Id => "definitions-drill-10";
        public override string Title => "Definitions drill: the key words that earn the marks";
        public override string Topic => "Revision";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Fill in the key words of the definitions and laws that the Grade 10 papers ask, so that each one earns both of its marks.";
        public override string[] Method => new[]
        {
            "Choose Paper 1, Paper 2 or both.",
            "Read the term, then choose the key words for each blank in its definition.",
            "A wrong choice tells you which mark it would lose. Choose again.",
            "When the definition is complete, go on to the next one. Try to finish them all with no wrong choices."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The definition"), ("Dependent", "The key words you choose"), ("Controlled", "The wording of the examination guidelines") };
        public override string[] Safety => new[] { "Nothing to look out for: this is a word drill." };
        public override string Model => "The wording follows the Grade 10 examination guidelines. Other wordings that keep the key words also earn the marks.";
        public override string[] DataSheet => new string[0];

        public DefinitionsDrill.Definition Now => now; public List<Move> Steps => steps; public int Done => done; public bool Solved => done == steps.Count;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            topic = board.Words("", 0, 3.25, 0.26, "475569"); term = board.Words("", 0, 2.55, 0.55, "7C2D12");
            text = board.Words("", 0, 1.2, 0.34); score = board.Words("", 0, -2.6, 0.28, "047857");
            paper = Choice("paper", "Definitions from", Papers, Shuffle);
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => !Solved;
            Button("check", "Check this blank", Check, true).Visible = () => !Solved;
            Button("next", "Next definition", Next, true).Visible = () => Solved;
            Read("Definition", () => $"{at + 1} of {order.Length}"); Read("Complete", () => solved.ToString());
            Table.Columns = new[] { new Column("Term"), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            Shuffle(); Ask();
        }

        void Shuffle()
        {
            order = Enumerable.Range(0, All.Length).Where(i => paper.Index == 0 || All[i].Paper == paper.Index).OrderBy(_ => Random.Next()).ToArray();
            at = 0; Open(All[order[0]]);
        }

        void Next() { at = (at + 1) % order.Length; Open(All[order[at]]); }

        void Open(DefinitionsDrill.Definition d)
        {
            now = d; done = 0; wrong = 0; steps.Clear();
            for (int i = 0; i < d.Blanks.Length; i++)
            {
                var b = d.Blanks[i]; var all = new List<(string text, string help)> { (b.Right, "") }; all.AddRange(b.Wrong);
                var o = Enumerable.Range(0, all.Count).OrderBy(_ => Random.Next()).ToList();
                steps.Add(new Move { Ask = d.Blanks.Length == 1 ? "Choose the key words for the blank." : $"Choose the key words for blank {i + 1}.", Options = o.Select(j => all[j].text).ToArray(), Right = o.IndexOf(0), Help = o.Select(j => all[j].help).ToArray() });
            }
            pick.Options = steps[0].Options; pick.Index = 0; Message = $"{d.Term}: " + steps[0].Ask;
        }

        public string Help(int choice) => Solved ? "" : choice == steps[done].Right ? "" : steps[done].Help[choice];

        void Check()
        {
            var h = Help(pick.Index);
            if (h != "") { wrong++; Message = h; return; }
            done++;
            if (Solved)
            {
                solved++; Message = $"{now.Term}: complete. " + (wrong == 0 ? "Both marks, first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way: say it once more to yourself.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { now.Term, wrong });
                return;
            }
            pick.Options = steps[done].Options; pick.Index = 0; Message = "Right. " + steps[done].Ask;
        }

        /// <summary>The definition with its blanks: filled with the key words once chosen, and numbered gaps until then.</summary>
        public string Shown()
        {
            var parts = now.Blanks.Select((b, i) => i < done ? b.Right.ToUpperInvariant() : now.Blanks.Length == 1 ? "_______" : $"___({i + 1})___").ToArray();
            return string.Format(now.Text, parts);
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 3.0 : 2.9, 0, phone ? 23 : 20, 0, 3);
            topic.Text = $"Paper {now.Paper}: {now.Topic}"; term.Text = now.Term; text.Text = Wrap(Shown(), 52);
            score.Text = solved > 0 ? $"{solved} complete" : "";
        }

        /// <summary>Breaks a long line at spaces, so that the definition fits the board.</summary>
        static string Wrap(string s, int width)
        {
            var lines = new List<string>(); var line = "";
            foreach (var w in s.Split(' ')) { if (line.Length + w.Length + 1 > width && line != "") { lines.Add(line); line = w; } else line = line == "" ? w : line + " " + w; }
            if (line != "") lines.Add(line); return string.Join("\n", lines);
        }

        protected override Cell[] Measure() { Message = "Each definition that you complete is recorded by itself."; return null; }

        void Ask()
        {
            foreach (var term in new[] { "Vector", "Isotope", "Covalent bond" })
            {
                var d = All.First(x => x.Term == term); var b = d.Blanks[0];
                var q = new Question { Concept = d.Term + " in words", Marks = 2, Ask = $"Which key words complete the definition of {d.Term.ToLower()}? " + string.Format(d.Text, d.Blanks.Select((x, k) => k == 0 ? "…" : x.Right).ToArray()), Options = new[] { b.Right }.Concat(b.Wrong.Select(w => w.text)).ToArray(), Why = "These are the words that earn the mark." };
                for (int k = 0; k < b.Wrong.Length; k++) q.Slips.Add(new Slip { Option = k + 1, Code = "wrong-words-" + k, Help = b.Wrong[k].help });
                Questions.Add(q);
            }
        }
    }
}
