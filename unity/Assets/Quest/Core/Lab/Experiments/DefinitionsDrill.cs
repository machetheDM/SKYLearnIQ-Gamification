using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, both papers: the definitions drill. Every Grade 11 paper of 2022 to 2025 opens most questions with a definition or a
    /// law for 2 marks, about a tenth of each paper (see docs/physical-sciences-grade-11-plan.md). The memos mark the key words: "net
    /// force", "at constant temperature", "rate of change". The learner fills each definition's blanks with the key words, and each
    /// wrong phrase says which mark it would lose. The definitions follow the wording of the Grade 11 examination guidelines.
    /// </summary>
    public class DefinitionsDrill : Experiment, IGrade11
    {
        public class Blank { public string Right; public (string text, string help)[] Wrong; }
        public class Definition { public int Paper; public string Topic, Term, Text; public Blank[] Blanks; }
        static Blank B(string right, params (string, string)[] wrong) => new Blank { Right = right, Wrong = wrong };
        static Definition D(int paper, string topic, string term, string text, params Blank[] blanks) => new Definition { Paper = paper, Topic = topic, Term = term, Text = text, Blanks = blanks };

        public static readonly Definition[] All =
        {
            D(1, "Vectors in two dimensions", "Resultant vector", "The single vector that has the same effect as {0} acting together.",
                B("all the original vectors", ("the largest vector", "The resultant replaces ALL the vectors, not one of them."), ("two perpendicular vectors", "Any number of vectors, in any directions, have a resultant."))),
            D(1, "Newton's laws and friction", "Newton's first law", "An object continues in a state of {0} unless it is acted upon by {1}.",
                B("rest or uniform motion (constant velocity)", ("rest", "Say both: rest or uniform motion."), ("constant acceleration", "Without a net force, the velocity stays constant: no acceleration.")),
                B("a net (resultant) force", ("a force", "Say NET or resultant force: balanced forces don't change the motion."), ("friction", "Any net force changes the motion, not only friction."))),
            D(1, "Newton's laws and friction", "Newton's second law", "When a net force acts on an object, the object accelerates in the direction of the net force. The acceleration is {0} the net force and {1} the mass of the object.",
                B("directly proportional to", ("inversely proportional to", "A larger net force gives a larger acceleration."), ("equal to", "The acceleration is proportional to the force, not equal to it.")),
                B("inversely proportional to", ("directly proportional to", "A larger mass gets a smaller acceleration from the same force."), ("independent of", "Mass matters: a = F/m."))),
            D(1, "Newton's laws and friction", "Newton's third law", "When object A exerts a force on object B, object B simultaneously exerts {0} on object A.",
                B("an oppositely directed force of equal magnitude", ("a force in the same direction", "The two forces point in opposite directions."), ("a smaller force", "The forces are always equal in size."), ("a balancing force on itself", "The second force acts on A, a different object, so they never cancel."))),
            D(1, "Newton's laws and friction", "Normal force", "The force exerted by a surface on an object in contact with it, {0} to the surface.",
                B("perpendicular", ("parallel", "Parallel to the surface is friction."), ("equal and opposite", "The normal force is not always equal to the weight, for example on a slope."))),
            D(1, "Newton's laws and friction", "Frictional force", "The force that opposes the motion of an object and acts {0} to the surface.",
                B("parallel", ("perpendicular", "Perpendicular to the surface is the normal force."), ("upwards", "Friction acts along the surface, against the motion."))),
            D(1, "Universal gravitation", "Newton's law of universal gravitation", "Every particle with mass in the universe attracts every other particle with a force that is directly proportional to {0} and inversely proportional to {1}.",
                B("the product of their masses", ("the sum of their masses", "Use the product of the masses."), ("the distance between them", "The masses go here; the distance comes next.")),
                B("the square of the distance between their centres", ("the distance between their centres", "Square the distance."), ("the product of their masses", "The force is directly, not inversely, proportional to the masses."))),
            D(1, "Electrostatics", "Coulomb's law", "The magnitude of the electrostatic force between two point charges is directly proportional to {0} and inversely proportional to the square of the distance between them.",
                B("the product of the charges", ("the sum of the charges", "Use the product of the charges."), ("the distance between them", "The distance comes in as its square, inversely."))),
            D(1, "Electrostatics", "Electric field at a point", "The {0} per unit {1} placed at that point.",
                B("electrostatic force", ("energy", "Energy per charge is potential difference."), ("charge", "The field is a force per charge.")),
                B("positive charge", ("negative charge", "The test charge is positive by agreement."), ("mass", "That would be a gravitational field."))),
            D(1, "Electric circuits", "Ohm's law", "The potential difference across a conductor is directly proportional to the current in the conductor {0}.",
                B("at constant temperature", ("at constant current", "The current changes with the potential difference."), ("for every conductor", "It holds for ohmic conductors at constant temperature only."))),
            D(1, "Electric circuits", "Emf", "The maximum energy provided by a battery {0}.",
                B("per coulomb of charge passing through it", ("per second", "Energy per second is power."), ("per ampere", "The emf is energy per coulomb: 1 V = 1 J·C⁻¹."))),
            D(1, "Electric circuits", "Power", "The rate at which {0}.",
                B("electrical energy is transferred (work is done)", ("charge flows", "The rate of flow of charge is current."), ("the potential difference changes", "Power is energy per second: P = W/Δt."))),
            D(1, "Electromagnetism", "Faraday's law", "The emf induced in a conductor is directly proportional to {0} through the conductor.",
                B("the rate of change of magnetic flux", ("the magnetic flux", "A steady flux induces nothing: it is the RATE of change."), ("the magnetic field", "It is the change of flux that counts."))),
            D(2, "Atomic combinations", "Covalent bond", "The sharing of {0} between two atoms to form a molecule.",
                B("electrons", ("protons", "Atoms share electrons, not protons."), ("ions", "Ions attract each other in an ionic bond."))),
            D(2, "Atomic combinations", "Electronegativity", "A measure of the tendency of an atom in a molecule to {0}.",
                B("attract bonding electrons", ("lose electrons", "That is about ionisation energy."), ("form ions", "Electronegativity is about shared electrons."))),
            D(2, "Atomic combinations", "Bond energy", "The energy needed to {0} one mole of its molecules into separate atoms.",
                B("break", ("form", "Energy is released when bonds form; bond energy is needed to break them."), ("melt", "Melting overcomes forces between molecules, not bonds."))),
            D(2, "Atomic combinations", "Bond length", "The average distance between the {0} of two bonded atoms.",
                B("nuclei", ("electrons", "Bond length is measured between nuclei."), ("outer edges", "Bond length is measured between nuclei."))),
            D(2, "Intermolecular forces", "Intermolecular forces", "Weak forces of attraction between {0}.",
                B("molecules", ("atoms in a molecule", "Forces inside a molecule are bonds."), ("ions in a crystal", "That is an ionic bond."))),
            D(2, "Intermolecular forces", "Boiling point", "The temperature at which the vapour pressure of a liquid equals {0}.",
                B("the atmospheric (external) pressure", ("zero", "A liquid has a vapour pressure at every temperature."), ("the pressure of the gas inside the bubbles", "Compare with the pressure above the liquid."))),
            D(2, "Ideal gases", "Boyle's law", "The pressure of an enclosed gas is {0} its volume, provided that {1}.",
                B("inversely proportional to", ("directly proportional to", "A smaller volume gives a larger pressure."), ("equal to", "p and V are inversely proportional.")),
                B("the temperature and the amount of gas stay the same", ("the pressure stays the same", "The pressure is what changes."), ("the gas is real", "The law is for ideal gases; real gases follow it closely at low pressure and high temperature."))),
            D(2, "Ideal gases", "Ideal gas", "A gas that obeys the gas laws {0}.",
                B("at all temperatures and pressures", ("only at high pressure", "Real gases deviate most at high pressure."), ("only at low temperature", "Real gases deviate most at low temperature."))),
            D(2, "Quantitative aspects of chemical change", "One mole", "The amount of substance with the same number of particles as there are atoms in {0}.",
                B("12 g of carbon-12", ("1 g of hydrogen", "The standard is 12 g of carbon-12."), ("22,4 dm³ of any gas", "22,4 dm³ is the molar volume of a gas at STP."))),
            D(2, "Quantitative aspects of chemical change", "Molar mass", "The mass of {0} of a substance, in g·mol⁻¹.",
                B("one mole", ("one molecule", "Molar mass is for a mole of particles."), ("one litre", "That would be a density."))),
            D(2, "Quantitative aspects of chemical change", "Limiting reagent", "The reactant that is {0}.",
                B("completely used up first", ("in excess", "The reactant in excess is left over."), ("added first", "The order of adding doesn't matter."))),
            D(2, "Energy and chemical change", "Exothermic reaction", "A reaction that {0} energy, so ΔH is negative.",
                B("releases", ("absorbs", "A reaction that absorbs energy is endothermic."), ("needs no", "Every reaction needs activation energy."))),
            D(2, "Energy and chemical change", "Activation energy", "The minimum energy needed {0}.",
                B("for a reaction to take place", ("to break all the bonds", "Only enough to start the reaction: to reach the activated complex."), ("to release the products", "It is the energy needed to start the reaction."))),
            D(2, "Acids and bases", "Acid (Lowry–Brønsted)", "A {0}.",
                B("proton (H⁺) donor", ("proton (H⁺) acceptor", "A proton acceptor is a base."), ("substance that gives OH⁻ ions", "That is an Arrhenius base."))),
            D(2, "Acids and bases", "Ampholyte", "A substance that can act {0}.",
                B("as an acid or as a base", ("only as an acid", "An ampholyte can do both."), ("as a catalyst", "An ampholyte donates or accepts H⁺."))),
            D(2, "Redox reactions", "Oxidation", "A {0} of electrons.",
                B("loss", ("gain", "A gain of electrons is reduction."), ("sharing", "Redox is about electrons moving from one substance to another."))),
            D(2, "Redox reactions", "Oxidising agent", "A substance that {0}.",
                B("accepts electrons, so it is reduced", ("donates electrons, so it is oxidised", "That is a reducing agent."), ("contains oxygen", "Many oxidising agents, such as Cl₂, have no oxygen.")))
        };

        public class Move { public string Ask; public string[] Options; public int Right; public string[] Help; }
        Definition now; int done, wrong, solved, at; int[] order; readonly List<Move> steps = new List<Move>();
        AtpForcesBoard board; Sign term, topic, text, score; LabChoice paper, pick;
        public static readonly string[] Papers = { "Both papers", "Paper 1: physics", "Paper 2: chemistry" };

        public override string Id => "definitions-drill";
        public override string Title => "Definitions drill: the key words that earn the marks";
        public override string Topic => "Revision";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Fill in the key words of the definitions and laws that the Grade 11 papers ask, so that each one earns both of its marks.";
        public override string[] Method => new[]
        {
            "Choose Paper 1, Paper 2 or both.",
            "Read the term, then choose the key words for each blank in its definition.",
            "A wrong choice tells you which mark it would lose. Choose again.",
            "When the definition is complete, go on to the next one. Try to finish them all with no wrong choices."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The definition"), ("Dependent", "The key words you choose"), ("Controlled", "The wording of the examination guidelines") };
        public override string[] Safety => new[] { "Nothing to look out for: this is a word drill." };
        public override string Model => "The wording follows the Grade 11 examination guidelines. Other wordings that keep the key words also earn the marks.";
        public override string[] DataSheet => new string[0];

        public Definition Now => now; public List<Move> Steps => steps; public int Done => done; public bool Solved => done == steps.Count;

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

        void Open(Definition d)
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
            foreach (var i in new[] { 2, 9, 19 })
            {
                var d = All[i]; var b = d.Blanks[0];
                var q = new Question { Concept = d.Term + " in words", Marks = 2, Ask = $"Which key words complete the definition of {d.Term.ToLower()}? " + string.Format(d.Text, d.Blanks.Select((x, k) => k == 0 ? "…" : x.Right).ToArray()), Options = new[] { b.Right }.Concat(b.Wrong.Select(w => w.text)).ToArray(), Why = "These are the words that earn the mark." };
                for (int k = 0; k < b.Wrong.Length; k++) q.Slips.Add(new Slip { Option = k + 1, Code = "wrong-words-" + k, Help = b.Wrong[k].help });
                Questions.Add(q);
            }
        }
    }
}
