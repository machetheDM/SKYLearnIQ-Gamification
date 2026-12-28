using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// A drill of the definitions of acids and bases. 14 of the 17 papers from June 2018 to November 2026 open the question with
    /// one (docs/exam-scenarios/acids-subquestions.md), and the marks go only for the key words. The board shows each definition
    /// with its key words, hides them to test, and the questions ask the nine that the papers asked. The wording is ours, with
    /// the key words that the examination guidelines name.
    /// </summary>
    public class AcidsDefinitions : AcidsExperiment
    {
        public class Term
        {
            public string Name, Group, Before, Key1, Middle, Key2, After; public int Asked;     // sittings out of 17 that asked it
            public string[] Wrong1, Wrong2;
            public string Text => Before + Key1 + Middle + Key2 + After;
            public string Hidden => Before + "______" + Middle + "______" + After;
        }
        static Term T(string group, string name, int asked, string before, string key1, string[] wrong1, string middle, string key2, string[] wrong2, string after = "")
            => new Term { Group = group, Name = name, Asked = asked, Before = before, Key1 = key1, Wrong1 = wrong1, Middle = middle, Key2 = key2, Wrong2 = wrong2, After = after };

        public static readonly string[] Groups = { "Acids and bases", "Strength and concentration", "Titration and salts" };
        public static readonly Term[] All =
        {
            T(Groups[0], "Arrhenius acid", 2, "A substance that ", "produces H₃O⁺ ions", new[] { "accepts H₃O⁺ ions", "produces OH⁻ ions" }, " when it ", "dissolves in water", new[] { "reacts with a base", "is heated" }, "."),
            T(Groups[0], "Arrhenius base", 1, "A substance that ", "produces OH⁻ ions", new[] { "produces H₃O⁺ ions", "accepts OH⁻ ions" }, " when it ", "dissolves in water", new[] { "reacts with an acid", "is heated" }, "."),
            T(Groups[0], "Lowry-Brønsted acid", 4, "A ", "proton", new[] { "electron", "hydroxide ion" }, " (H⁺ ion) ", "donor", new[] { "acceptor", "producer in water" }, "."),
            T(Groups[0], "Lowry-Brønsted base", 0, "A ", "proton", new[] { "electron", "hydroxide ion" }, " (H⁺ ion) ", "acceptor", new[] { "donor", "producer in water" }, "."),
            T(Groups[0], "Ampholyte", 0, "A substance that can act ", "as an acid", new[] { "as a salt", "as a catalyst" }, " or ", "as a base", new[] { "as an indicator", "as an electrolyte" }, ", depending on what it reacts with."),
            T(Groups[0], "Electrolyte", 2, "A substance that ", "dissolves in water", new[] { "melts when heated", "reacts with water" }, " to give a solution that ", "conducts electricity", new[] { "changes colour", "is neutral" }, "."),
            T(Groups[1], "Strong acid", 0, "An acid that ", "ionises completely", new[] { "ionises partially", "dissolves completely" }, " in water to form a ", "high concentration of H₃O⁺ ions", new[] { "low concentration of H₃O⁺ ions", "high concentration of OH⁻ ions" }, "."),
            T(Groups[1], "Weak acid", 0, "An acid that ", "ionises incompletely", new[] { "ionises completely", "dissolves slowly" }, " in water to form a ", "low concentration of H₃O⁺ ions", new[] { "high concentration of H₃O⁺ ions", "low concentration of OH⁻ ions" }, "."),
            T(Groups[1], "Strong base", 1, "A base that ", "dissociates completely", new[] { "dissociates partially", "reacts completely" }, " in water to form a ", "high concentration of OH⁻ ions", new[] { "low concentration of OH⁻ ions", "high concentration of H₃O⁺ ions" }, "."),
            T(Groups[1], "Weak base", 1, "A base that ", "dissociates or ionises incompletely", new[] { "dissociates completely", "dissolves slowly" }, " in water to form a ", "low concentration of OH⁻ ions", new[] { "high concentration of OH⁻ ions", "low concentration of H₃O⁺ ions" }, "."),
            T(Groups[1], "Concentrated acid", 0, "An acid that contains a ", "large amount (number of moles) of acid", new[] { "small amount (number of moles) of acid", "strong acid" }, " in proportion to the ", "volume of water", new[] { "mass of the salt", "number of H₃O⁺ ions" }, "."),
            T(Groups[1], "Dilute acid", 1, "An acid that contains a ", "small amount (number of moles) of acid", new[] { "large amount (number of moles) of acid", "weak acid" }, " in proportion to the ", "volume of water", new[] { "mass of the salt", "number of H₃O⁺ ions" }, "."),
            T(Groups[2], "Standard solution", 1, "A solution of which the ", "concentration", new[] { "volume", "pH" }, " is ", "known precisely", new[] { "close to 1 mol·dm⁻³", "found by titration" }, "."),
            T(Groups[2], "Hydrolysis of a salt", 2, "The reaction of a salt ", "(its ions)", new[] { "(its electrons)", "(its acid)" }, " with ", "water", new[] { "an acid", "a base" }, "."),
            T(Groups[2], "Equivalence point", 0, "The point at which the acid and the base have ", "reacted completely", new[] { "the same volume", "the same colour" }, ", in the ", "mole ratio of the balanced equation", new[] { "ratio of their volumes", "ratio of their concentrations" }, "."),
            T(Groups[2], "End point", 0, "The point in a titration at which the ", "indicator", new[] { "pH", "burette" }, " ", "changes colour", new[] { "reaches pH 7", "becomes clear" }, ".")
        };
        /// <summary>The nine that the papers asked from June 2018 to November 2026, most often first.</summary>
        public static Term[] Asked => All.Where(t => t.Asked > 0).OrderByDescending(t => t.Asked).ToArray();

        LabChoice group; readonly LabChoice[] terms = new LabChoice[3]; bool hidden; int tested;
        Sign title, words, keys, count; Shape panel, line1;
        public Term Now => All.Where(t => t.Group == Groups[group.Index]).ElementAt(terms[group.Index].Index);
        public bool Hidden => hidden;

        public override string Id => "acids-definitions";
        public override string Title => "Definitions drill: acids and bases";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Learn the definitions of acids and bases with the key words that earn the marks, and test yourself on the nine that the papers ask.";
        public override string[] Method => new[]
        {
            "Choose a group and a term. Read the definition; the key words are in orange.",
            "Press Hide the key words, say the definition aloud or write it, then press Show to check.",
            "Press Test me for a random term, and answer the questions: each one is a definition asked in a past paper."
        };
        public override string[] Safety => new string[0];
        public override string Model => "These definitions are written in our own words, with the key words that the examination guidelines expect. A definition with other words around the same key words also earns the mark.";
        public override string[] DataSheet => new[] { "H₃O⁺: hydronium ion; OH⁻: hydroxide ion; H⁺: proton" };

        protected override void Build()
        {
            Scene.Look(0, 2.6, 0, 10.5, 0, 4);
            panel = Scene.Shape("F8FAFC", 1, true).Panel(5.8, 2.75); panel.At = new V3(0, 3.05, 0.95);
            line1 = Scene.Shape("F59E0B", 1, true).Panel(5.2, 0.03); line1.At = new V3(0, 3.82, 0.93);
            title = Scene.Label("", 0, 4.1, 0.9, 0.3, "0F172A"); title.Pixels = 18;
            words = Scene.Label("", 0, 3.1, 0.9, 0.27, "1E293B"); words.Pixels = 16;
            keys = Scene.Label("", 0, 2.3, 0.9, 0.2, "B45309"); keys.Pixels = 14;
            count = Scene.Label("", 0, 1.93, 0.9, 0.14, "475569"); count.Pixels = 12;
            Scene.Add("Beaker", -2.2, 0, -0.3).Liquid.Volume = 40; Scene.Add("Bottle", 2.2, 0, -0.3);

            group = Choice("group", "Group", Groups, () => { hidden = false; Show(); });
            for (int g = 0; g < 3; g++) { int k = g; terms[g] = Choice("term" + g, "Term", All.Where(t => t.Group == Groups[k]).Select(t => t.Name).ToArray(), () => { hidden = false; Show(); }); terms[g].Visible = () => group.Index == k; }
            var hide = Button("hide", "Hide the key words", () => { hidden = !hidden; Show(); }, true); hide.Text = () => hidden ? "Show the key words" : "Hide the key words";
            Button("test", "Test me", TestMe);
            Read("Asked in the papers", () => Now.Asked == 0 ? "not from 2018 to 2026" : $"{Now.Asked} of 17 sittings");
            Read("Tested", () => tested.ToString());
            Show();
            Ask();
        }

        void TestMe()
        {
            var pool = Asked; var t = pool[Random.Next(pool.Length)];
            if (t == Now && pool.Length > 1) t = pool.First(x => x != Now);
            Put(t); hidden = true; tested++; Show();
            Message = $"Define: {t.Name}. Say or write it, then press Show the key words.";
        }

        void Put(Term t) { group.Index = Array.IndexOf(Groups, t.Group); terms[group.Index].Index = All.Where(x => x.Group == t.Group).ToList().IndexOf(t); }

        void Show()
        {
            var t = Now; title.Text = t.Name;
            words.Text = Wrap(hidden ? t.Hidden : t.Text, 34);
            keys.Text = hidden ? "Key words hidden" : $"Key words: {t.Key1} … {t.Key2}";
            count.Text = t.Asked == 0 ? "In the guidelines; not asked from 2018 to 2026" : $"Asked in {t.Asked} of 17 sittings, 2018 to 2026";
            if (!hidden) Message = $"{t.Name}: {t.Text}";
        }

        static string Wrap(string s, int width)
        {
            var lines = new List<string>(); var line = "";
            foreach (var w in s.Split(' ')) { if (line.Length + w.Length + 1 > width && line != "") { lines.Add(line); line = w; } else line = line == "" ? w : line + " " + w; }
            lines.Add(line); return string.Join("\n", lines);
        }

        protected override void Tick(double dt) => StepMoves(dt);

        void Ask()
        {
            foreach (var t in Asked)
            {
                var term = t;
                Questions.Add(new Question
                {
                    Concept = "Define: " + t.Name, Marks = 2, KeepOrder = true, Show = () => { Put(term); hidden = true; Show(); },
                    Ask = $"Define {Phrase(t)}. Fill the gaps with the key words.",
                    Gaps = new Gaps
                    {
                        Heads = new[] { "Term", "Definition" },
                        Rows = new[] { $"{t.Name} | {t.Before}[0]{t.Middle}[1]{t.After}" },
                        All = new[] { new Gap(new[] { t.Key1 }.Concat(t.Wrong1).ToArray()) { Help = Hint(t, 1) }, new Gap(new[] { t.Key2 }.Concat(t.Wrong2).ToArray()) { Help = Hint(t, 2) } }
                    },
                    Why = $"{t.Name}: {t.Text}"
                });
            }
            Questions.Add(new Question
            {
                Concept = "Strong is not concentrated", Marks = 2, Show = () => { Put(All.First(x => x.Name == "Weak acid")); hidden = false; Show(); },
                Ask = "A bottle holds 5 mol·dm⁻³ ethanoic acid, CH₃COOH. Which description is right?",
                Options = new[] { "A concentrated, weak acid", "A concentrated, strong acid", "A dilute, weak acid" }, Right = 0,
                Why = "Concentrated is about the amount of acid in the water: 5 mol·dm⁻³ is a lot. Weak is about how far it ionises: CH₃COOH ionises incompletely.",
                Slips = { new Slip { Option = 1, Code = "strength-for-concentration", Help = "Strong or weak tells how far the acid ionises, not how much of it there is. Ethanoic acid ionises incompletely." } }
            });
        }

        /// <summary>The term as it stands in a sentence: "an Arrhenius acid", "a dilute acid", "the hydrolysis of a salt".</summary>
        public static string Phrase(Term t)
        {
            if (t.Name.StartsWith("Hydrolysis")) return "the hydrolysis of a salt";
            string name = t.Name.StartsWith("Arrhenius") || t.Name.StartsWith("Lowry") ? t.Name : t.Name.ToLowerInvariant();
            return ("aeiouAEIOU".IndexOf(name[0]) >= 0 ? "an " : "a ") + name;
        }

        static string Hint(Term t, int gap)
        {
            if (t.Name.StartsWith("Lowry")) return gap == 1 ? "Lowry-Brønsted is about protons, H⁺ ions." : "An acid gives protons away; a base takes them.";
            if (t.Name.StartsWith("Arrhenius")) return gap == 1 ? "Arrhenius is about the ions that form in water: H₃O⁺ for an acid, OH⁻ for a base." : "Arrhenius definitions are about substances in water.";
            if (t.Name.StartsWith("Strong") || t.Name.StartsWith("Weak")) return gap == 1 ? "Strength is about how far it ionises or dissociates, not how much there is." : "Completely means many ions; incompletely means few.";
            if (t.Name.EndsWith("acid")) return "Concentration is about how much acid there is for the amount of water, not how far it ionises.";
            return "Look at the board: the key words are in orange.";
        }
    }

}
