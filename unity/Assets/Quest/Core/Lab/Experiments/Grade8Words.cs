using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// The words of a term: read the meaning and choose the word, or the other way round. Choosing, matching or giving the term earns half the marks of the
    /// June papers and 39 % of the marks of the November papers that we counted (see docs/natural-sciences-grade-8-plan.md).
    /// </summary>
    public abstract class Grade8Words : Experiment, IGrade8
    {
        /// <summary>Each group holds words that are easily confused. A line is "word: meaning".</summary>
        protected abstract (string name, string[] words)[] Groups { get; }
        public IEnumerable<(string word, string meaning)> Words(int g) => Groups[g].words.Select(t => { int k = t.IndexOf(": ", StringComparison.Ordinal); return (t.Substring(0, k), t.Substring(k + 2)); });
        public int GroupCount => Groups.Length; public override string Topic => "Investigations and revision"; public override Kind Kind => Kind.Demonstration; public Grade8Trail Trail => trail;
        public override string Aim => "Know the words of this term, in both directions: from the meaning to the word, and from the word to the meaning.";
        public override string[] Method => new[] { "Choose a group of words.", "Read what is on the board and choose the answer that fits.", "When you choose a wrong one, read what that word really means.", "Repeat a group until you finish it with no wrong choices." };
        public override string Model => "The meanings are short, in the words of Grade 8. Learn them together with the other activities, so that you know a picture with every word.";
        AtpForcesBoard board; LabChoice group; Grade8Trail trail; Sign title, big, count; readonly Sign[] small = new Sign[2], past = new Sign[6]; readonly List<(string word, string meaning, bool toWord)> round = new List<(string, string, bool)>(); int turn;
        protected abstract void Ask();

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); title = board.Words("", 0, 3.15, 0.32, "475569"); big = board.Words("", 0, 1.9, 0.7, "1D4ED8"); for (int i = 0; i < 2; i++) small[i] = board.Words("", 0, 2.1 - i * 0.55, 0.37); for (int i = 0; i < 6; i++) past[i] = board.Words("", 0, 0.5 - 0.58 * i, 0.27, "15803D"); count = board.Words("", 0, -3.4, 0.26, "475569");
            group = Choice("group", "Words", Groups.Select(g => g.name).ToArray(), () => Make(group.Index)); trail = new Grade8Trail(this, Random, () => true, "Another round", () => Make(group.Index)) { Ending = () => trail.Wrong == 0 ? "All six at the first try!" : $"{trail.Wrong} wrong choice{(trail.Wrong == 1 ? "" : "s")} this time. Try the group again." };
            Read("Words right", () => $"{trail.Done} of {trail.Moves.Count}"); Make(0); Ask();
        }

        public void Make(int g)
        {
            group.Index = g; trail.Clear(); round.Clear(); var all = Words(g).ToArray(); turn++; int k = 0;
            foreach (var w in all.OrderBy(_ => Random.Next()).Take(6))
            {
                bool toWord = (k++ + turn) % 2 == 0; round.Add((w.word, w.meaning, toWord)); var no = all.Where(o => o.word != w.word).OrderBy(_ => Random.Next()).Take(2).ToArray(); string line = $"{w.word} is the word for \"{w.meaning}\".";
                if (toWord) trail.Add("Which word fits the meaning on the board?", line, w.word, no.Select(o => (o.word, $"{o.word}: {o.meaning}.")).ToArray()); else trail.Add($"What does \"{w.word}\" mean?", line, Cap(w.meaning), no.Select(o => (Cap(o.meaning), $"That is {o.word}.")).ToArray());
            }
            trail.Start();
        }
        static string Cap(string t) => char.ToUpperInvariant(t[0]) + t.Substring(1);

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); bool end = trail.Finished; var r = round[Math.Min(trail.Done, round.Count - 1)]; bool word = !end && !r.toWord; title.Text = end ? "All the words of this round" : word ? "What does this word mean?" : "Which word has this meaning?"; big.Visible = word || end; big.Text = end ? "Well done" : r.word; small[0].Visible = small[1].Visible = !word && !end;
            var w = r.meaning.Split(' '); int cut = w.Length; if (r.meaning.Length > 46) { cut = 1; while (string.Join(" ", w.Take(cut + 1)).Length <= r.meaning.Length / 2 + 4) cut++; } small[0].Text = Cap(string.Join(" ", w.Take(cut))); small[1].Text = string.Join(" ", w.Skip(cut));
            for (int i = 0; i < 6; i++) { past[i].Visible = i < trail.Done; past[i].Text = i < trail.Done ? $"{round[i].word}: {round[i].meaning}" : ""; } count.Text = Groups[group.Index].name;
        }

        /// <summary>A table question from one group: four meanings, and the word for each.</summary>
        protected void Match(int g, string concept, params string[] words)
        {
            var of = Words(g).ToDictionary(w => w.word, w => w.meaning); Questions.Add(new Question { Concept = concept, Marks = words.Length, Ask = "Give the word for each meaning.", Gaps = new Gaps { Heads = new[] { "Meaning", "Word" }, Rows = words.Select((w, i) => $"{Cap(of[w])} | [{i}]").ToArray(), All = words.Select((w, i) => new Gap(w, words[(i + 1) % words.Length], words[(i + 2) % words.Length]) { Help = $"Practise the group {Groups[g].name}." }).ToArray() }, Why = "One mark for each word, spelled correctly." });
        }
    }

    /// <summary>Term 2: matter and materials.</summary>
    public class WordsMatter : Grade8Words
    {
        public override string Id => "words-matter"; public override string Title => "Words of Term 2: matter and materials"; public override string Subject => "Chemistry";
        protected override (string, string[])[] Groups => new[]
        {
            ("Atoms and elements", new[] { "Atom: the smallest particle of an element", "Nucleus: the centre of an atom, with protons and neutrons", "Proton: a positive particle in the nucleus", "Neutron: a neutral particle in the nucleus", "Electron: a negative particle that moves around the nucleus", "Atomic number: the number of protons in an atom", "Period: a row of the periodic table", "Group: a column of the periodic table" }),
            ("Elements, compounds and mixtures", new[] { "Element: a substance with only one kind of atom", "Compound: two or more kinds of atoms, joined in a fixed ratio", "Mixture: substances that are together but not joined", "Molecule: two or more atoms joined together", "Pure substance: an element or a compound, with nothing else in it", "Diatomic: made of two atoms", "Decomposition: breaking a compound down into simpler substances" }),
            ("Particles on the move", new[] { "Diffusion: particles spread by themselves from many to few", "Melting: a solid becomes a liquid", "Freezing: a liquid becomes a solid", "Evaporation: a liquid becomes a gas at its surface", "Condensation: a gas becomes a liquid", "Sublimation: a solid becomes a gas directly", "Boiling point: the temperature at which a liquid boils" }),
            ("Density and pressure", new[] { "Density: the mass in one unit of volume", "Mass: the amount of matter in an object", "Volume: the space that an object takes up", "Expansion: getting larger when heated", "Contraction: getting smaller when cooled", "Gas pressure: particles hit the walls of a container" }),
            ("Chemical reactions", new[] { "Reactant: a substance that is there before the reaction", "Product: a substance that forms in the reaction", "Chemical change: a new substance forms", "Physical change: the substance stays the same", "Word equation: a reaction written with names and an arrow", "Chemical bond: the force that holds atoms together" })
        };
        protected override void Ask() { Match(0, "Atoms", "Proton", "Neutron", "Electron", "Atomic number"); Match(1, "Pure substances", "Element", "Compound", "Mixture"); Match(2, "Changes of state", "Melting", "Freezing", "Condensation", "Evaporation"); Match(4, "Reactions", "Reactant", "Product", "Chemical change", "Physical change"); }
    }

    /// <summary>Term 3: energy and change.</summary>
    public class WordsEnergy : Grade8Words
    {
        public override string Id => "words-energy"; public override string Title => "Words of Term 3: energy and change"; public override string Subject => "Physics";
        protected override (string, string[])[] Groups => new[]
        {
            ("Static electricity", new[] { "Friction: the force when two surfaces rub together", "Static electricity: electric charge that stays in one place", "Attract: to pull towards each other", "Repel: to push away from each other", "Neutral: with as many electrons as protons", "Discharge: electrons jump away and the charge is gone", "Earthing: a path for charge into the ground" }),
            ("Circuits", new[] { "Electric current: the flow of charge through a conductor", "Conductor: a material that lets current through easily", "Insulator: a material that does not let current through", "Cell: a part that gives a circuit its energy", "Battery: two or more cells joined together", "Switch: a part that opens and closes a circuit", "Resistor: a part that opposes the current", "Ammeter: an instrument that measures current" }),
            ("Joining parts", new[] { "Series circuit: a circuit with only one path for the current", "Parallel circuit: a circuit with more than one path for the current", "Closed circuit: a complete path, so the current flows", "Open circuit: a path with a break, so no current flows", "Short circuit: an easy path with almost no resistance", "Fuse: a thin wire that melts when the current is too large", "Electromagnet: a magnet that works only while a current flows", "Electrolysis: a current breaks down a compound" }),
            ("Light meets a surface", new[] { "Reflection: light bounces off a surface", "Refraction: light bends when it goes into another material", "Dispersion: white light splits into its colours", "Absorption: light is taken in by a material", "Normal: the line at 90° to the surface", "Angle of incidence: the angle between the incoming ray and the normal", "Angle of reflection: the angle between the reflected ray and the normal" }),
            ("Materials and light", new[] { "Transparent: lets light through clearly", "Translucent: lets some light through, but not a clear picture", "Opaque: lets no light through", "Spectrum: the band of colours from red to violet", "Shadow: a dark place where an object blocks the light", "Luminous: gives off its own light", "Radiation: the way that light travels through empty space" })
        };
        protected override void Ask() { Match(0, "Static electricity", "Attract", "Repel", "Neutral", "Discharge"); Match(1, "Circuits", "Electric current", "Conductor", "Insulator", "Ammeter"); Match(3, "Light", "Reflection", "Refraction", "Dispersion", "Absorption"); Match(4, "Materials", "Transparent", "Translucent", "Opaque"); }
    }
}
