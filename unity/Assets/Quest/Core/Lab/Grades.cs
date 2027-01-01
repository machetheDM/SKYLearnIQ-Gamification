using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>An item made for Grade 11 alone. Every other science item is Grade 12, and some of those are on the Grade 11 shelf too.</summary>
    public interface IGrade11 { }

    /// <summary>An item made for Grade 9 Natural Sciences. Its Subject is its strand in CAPS: Life, Matter, Energy or Earth.</summary>
    public interface IGrade9 { }

    /// <summary>Which grade's shelf each item stands on, and under which topic of that grade's ATP. See docs/physical-sciences-grade-11-plan.md.</summary>
    public static class Grades
    {
        // The topics of the Grade 11 ATP (2023/24, kept for 2026; the same topics in the 2027 ATP), in the order of the year. Term 4 ends with revision.
        public static readonly string[] Grade11Topics =
        {
            "Vectors in two dimensions", "Newton's laws and friction", "Universal gravitation", "Electrostatics", "Electromagnetism",
            "Electric circuits", "Atomic combinations", "Intermolecular forces", "Quantitative aspects of chemical change",
            "Energy and chemical change", "Acids and bases", "Ideal gases", "Redox reactions", "Revision"
        };

        // The topics of the Grade 9 Natural Sciences ATP (2026, kept for 2027), each with its strand.
        public static readonly (string topic, string strand)[] Grade9Topics =
        {
            ("Cells as the basic units of life", "Life"), ("Systems in the human body", "Life"), ("Human reproduction", "Life"), ("Circulatory and respiratory systems", "Life"), ("Digestive system", "Life"),
            ("Compounds", "Matter"), ("Chemical reactions", "Matter"), ("Reactions of metals with oxygen", "Matter"), ("Reactions of non-metals with oxygen", "Matter"), ("Acids, bases and pH", "Matter"), ("Reactions of acids with bases", "Matter"),
            ("Forces", "Energy"), ("Electric cells as energy systems", "Energy"), ("Resistance", "Energy"), ("Series and parallel circuits", "Energy"), ("Safety with electricity", "Energy"), ("Energy and the national electricity grid", "Energy"), ("Cost of electrical power", "Energy"),
            ("The Earth as a system", "Earth"), ("Lithosphere", "Earth"), ("Mining of mineral resources", "Earth"), ("Atmosphere", "Earth"), ("Birth, life and death of stars", "Earth"),
            ("Revision of Life and Matter", "Life"), ("Revision of Energy and Earth", "Energy")
        };

        /// <summary>Items made for Grade 12 that also belong on the Grade 11 shelf, with their Grade 11 topic.</summary>
        public static readonly Dictionary<string, string> AlsoGrade11 = new Dictionary<string, string>
        {
            ["newton-friction"] = "Newton's laws and friction", ["friction-recreate-graph"] = "Newton's laws and friction",
            ["newton-seat-belt"] = "Newton's laws and friction", ["newton-lift"] = "Newton's laws and friction",
            ["exam-newton-steady-slope"] = "Newton's laws and friction", ["exam-newton-angled-pull"] = "Newton's laws and friction",
            ["exam-newton-slip-graph"] = "Newton's laws and friction", ["exam-newton-table-pulley"] = "Newton's laws and friction",
            ["exam-newton-ramp-pair"] = "Newton's laws and friction", ["exam-newton-sloping-string"] = "Newton's laws and friction",
            ["exam-newton-ceiling-pulley"] = "Newton's laws and friction",
            ["free-fall-g"] = "Newton's laws and friction",     // the ATP's other Term 1 formal practical: verify g
            ["exam-newton-gravitation"] = "Universal gravitation",
            ["field-lines"] = "Electrostatics", ["field-recreate-graph"] = "Electrostatics",
            ["exam-three-in-line"] = "Electrostatics", ["exam-corner-charges"] = "Electrostatics", ["exam-hanging-share"] = "Electrostatics",
            ["exam-thread-angle"] = "Electrostatics", ["exam-floating-sphere"] = "Electrostatics", ["exam-field-pattern"] = "Electrostatics",
            ["exam-zero-field"] = "Electrostatics", ["exam-field-distance"] = "Electrostatics",
            ["electromagnetic-induction"] = "Electromagnetism",
            ["ohms-law-lamp"] = "Electric circuits", ["series-parallel"] = "Electric circuits", ["emf-terminal-pd"] = "Electric circuits",
            ["internal-resistance"] = "Electric circuits",
            ["exam-circuit-lamp-switch"] = "Electric circuits", ["exam-circuit-rated-bulbs"] = "Electric circuits",
            ["exam-circuit-same-bulbs"] = "Electric circuits", ["exam-circuit-four-resistors"] = "Electric circuits",
            ["intermolecular-forces"] = "Intermolecular forces",
            ["conservation-of-mass"] = "Quantitative aspects of chemical change", ["molar-gas-volume"] = "Quantitative aspects of chemical change",
            ["energy-profile"] = "Energy and chemical change", ["energy-recreate-graph"] = "Energy and chemical change",
            ["neutralisation"] = "Acids and bases", ["ph-scale"] = "Acids and bases", ["standard-solution"] = "Acids and bases",
            ["titration-oxalic"] = "Acids and bases",
            ["oxidation-numbers"] = "Redox reactions", ["metal-displacement"] = "Redox reactions", ["halogen-displacement"] = "Redox reactions",
        };

        /// <summary>The grades whose shelf shows this item. Mathematics is Grade 12 for now.</summary>
        public static int[] Of(Experiment e) =>
            e is IGrade9 ? new[] { 9 } : e is IGrade11 ? new[] { 11 } : AlsoGrade11.ContainsKey(e.Id) ? new[] { 11, 12 } : new[] { 12 };

        /// <summary>The topic that the item stands under on that grade's shelf.</summary>
        public static string TopicIn(Experiment e, int grade) =>
            grade == 11 && !(e is IGrade11) && AlsoGrade11.TryGetValue(e.Id, out var t) ? t : e.Topic;

        /// <summary>The place of a Grade 9 item's topic in the year, or -1.</summary>
        public static int OrderIn9(Experiment e) => e is IGrade9 ? System.Array.FindIndex(Grade9Topics, t => t.topic == e.Topic) : -1;

        public static bool On(Experiment e, int grade) => Of(e).Contains(grade);
    }
}
