using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>An item made for Grade 11 alone. Every other science item is Grade 12, and some of those are on the Grade 11 shelf too.</summary>
    public interface IGrade11 { }

    /// <summary>An item made for Grade 10 alone. Items of other grades can stand on the Grade 10 shelf too (see Grades.AlsoGrade10).</summary>
    public interface IGrade10 { }

    /// <summary>Which grade's shelf each item stands on, and under which topic of that grade's ATP. See docs/physical-sciences-grade-11-plan.md
    /// and docs/physical-sciences-grade-10-plan.md.</summary>
    public static class Grades
    {
        // The topics of the Grade 11 ATP (2023/24, kept for 2026; the same topics in the 2027 ATP), in the order of the year. Term 4 ends with revision.
        public static readonly string[] Grade11Topics =
        {
            "Vectors in two dimensions", "Newton's laws and friction", "Universal gravitation", "Electrostatics", "Electromagnetism",
            "Electric circuits", "Atomic combinations", "Intermolecular forces", "Quantitative aspects of chemical change",
            "Energy and chemical change", "Acids and bases", "Ideal gases", "Redox reactions", "Revision"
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

        // The topics of the Grade 10 ATP (2024, the latest for Grade 10), in the order of the year. Term 4 ends with revision.
        public static readonly string[] Grade10Topics =
        {
            "Transverse pulses and waves", "Longitudinal waves and sound", "Electromagnetic radiation", "Electrostatics", "Electric circuits",
            "Matter and classification", "States of matter and the kinetic molecular theory", "The atom", "The periodic table", "Chemical bonding",
            "Physical and chemical change", "Representing chemical change", "Quantitative aspects of chemical change",
            "Vectors and scalars", "Motion in one dimension", "Mechanical energy", "Revision"
        };

        /// <summary>Items made for Grade 11 or 12 that also belong on the Grade 10 shelf, with their Grade 10 topic.</summary>
        public static readonly Dictionary<string, string> AlsoGrade10 = new Dictionary<string, string>
        {
            ["series-parallel"] = "Electric circuits", ["emf-terminal-pd"] = "Electric circuits",
            ["heating-curve"] = "States of matter and the kinetic molecular theory",
            ["conservation-of-mass"] = "Physical and chemical change",
            ["mole-road-map"] = "Quantitative aspects of chemical change", ["molar-gas-volume"] = "Quantitative aspects of chemical change",
            ["standard-solution"] = "Quantitative aspects of chemical change",
        };

        /// <summary>The grades whose shelf shows this item. Mathematics is Grade 12 for now.</summary>
        public static int[] Of(Experiment e)
        {
            var own = e is IGrade10 ? 10 : e is IGrade11 ? 11 : 12;
            var g = new List<int> { own };
            if (AlsoGrade10.ContainsKey(e.Id)) g.Add(10);
            if (AlsoGrade11.ContainsKey(e.Id)) g.Add(11);
            return g.Distinct().OrderBy(x => x).ToArray();
        }

        /// <summary>The topic that the item stands under on that grade's shelf.</summary>
        public static string TopicIn(Experiment e, int grade) =>
            grade == 10 && !(e is IGrade10) && AlsoGrade10.TryGetValue(e.Id, out var t10) ? t10 :
            grade == 11 && !(e is IGrade11) && AlsoGrade11.TryGetValue(e.Id, out var t) ? t : e.Topic;

        public static bool On(Experiment e, int grade) => Of(e).Contains(grade);
    }
}
