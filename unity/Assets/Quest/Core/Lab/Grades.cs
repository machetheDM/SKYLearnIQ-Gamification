using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>A Mathematics item made for Grade 10 alone. Every other item is Grade 12, and some of those are on the Grade 10 shelf too.</summary>
    public interface IGrade10 { }

    /// <summary>Which grade's shelf each item stands on, and under which topic of that grade's ATP. See docs/mathematics-grade-10-plan.md.</summary>
    public static class Grades
    {
        // The topics of the Grade 10 Mathematics papers (CAPS, section 4), Paper 1 and then Paper 2.
        public static readonly string[] Grade10Paper1 =
        {
            "Algebraic expressions", "Exponents", "Equations and inequalities", "Number patterns", "Functions", "Finance and growth", "Probability"
        };
        public static readonly string[] Grade10Paper2 = { "Trigonometry", "Euclidean geometry", "Analytical geometry", "Statistics", "Measurement" };
        public static readonly string[] Grade10Topics = Grade10Paper1.Concat(Grade10Paper2).ToArray();

        /// <summary>Items made for Grade 12 that also belong on the Grade 10 shelf, with their Grade 10 topic. Every question in them is Grade 10 work.</summary>
        public static readonly Dictionary<string, string> AlsoGrade10 = new Dictionary<string, string>
        {
            ["algebra-tiles"] = "Algebraic expressions",
            ["simple-or-compound"] = "Finance and growth",
            ["many-tries"] = "Probability",
            ["kite-sticks"] = "Euclidean geometry",
            ["shape-prover"] = "Analytical geometry",
        };

        /// <summary>The grades whose shelf shows this item. Physical Sciences is Grade 12 here.</summary>
        public static int[] Of(Experiment e) =>
            e is IGrade10 ? new[] { 10 } : AlsoGrade10.ContainsKey(e.Id) ? new[] { 10, 12 } : new[] { 12 };

        /// <summary>The topic that the item stands under on that grade's shelf.</summary>
        public static string TopicIn(Experiment e, int grade) =>
            grade == 10 && !(e is IGrade10) && AlsoGrade10.TryGetValue(e.Id, out var t) ? t : e.Topic;

        /// <summary>The paper of the item on that grade's shelf.</summary>
        public static int PaperIn(Experiment e, int grade) =>
            grade == 10 && On(e, 10) ? (Array.IndexOf(Grade10Paper1, TopicIn(e, 10)) >= 0 ? 1 : 2) : e.PaperNumber;

        public static bool On(Experiment e, int grade) => Of(e).Contains(grade);
    }
}
