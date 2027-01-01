using System;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>What the mock papers of one grade are like: their marks and time, their topics and the mix of levels. PaperPlan looks for papers that keep these rules.</summary>
    class PaperRules
    {
        public int Grade, Marks, Seconds, TopicTolerance, Least;
        /// <summary>The marks at levels 1 to 4, times ten, and how far a paper may be from them.</summary>
        public int[] Levels, LevelTolerance;
        /// <summary>Paper 2 asks the proof of a theorem. Only Grade 12 has this rule.</summary>
        public bool Theorems;
        /// <summary>The parts of Paper 1 and of Paper 2, as in PaperPlan.Topics. In Grade 8 a part takes the problems of more than one topic.</summary>
        public (string topic, int marks, string[] kinds)[][] Topics;
        /// <summary>The part of a paper to which a topic of the lab belongs.</summary>
        public Func<string, string> Part = topic => topic;
        /// <summary>The problems, in the order in which a paper asks them.</summary>
        public Plan[] Plans;
        /// <summary>The topics that earn a star.</summary>
        public string[] Stars;
        /// <summary>For a title: "Mathematics" or "Mathematics Grade 8".</summary>
        public string Name => Grade == 12 ? "Mathematics" : "Mathematics Grade " + Grade;

        public static readonly PaperRules Grade12 = new PaperRules
        {
            Grade = 12, Marks = PaperPlan.Marks, Seconds = 3 * 60 * 60, TopicTolerance = PaperPlan.TopicTolerance, Least = PaperPlan.LeastOfProblem, Levels = PaperPlan.Levels, LevelTolerance = PaperPlan.LevelTolerance,
            Theorems = true, Topics = PaperPlan.Topics, Plans = Plan.All, Stars = MathsTopic.Paper1.Concat(MathsTopic.Paper2).ToArray()
        };
        public static readonly PaperRules Grade8 = new PaperRules
        {
            Grade = 8, Marks = 60, Seconds = 90 * 60, TopicTolerance = 3, Least = 6, Levels = new[] { 150, 270, 120, 60 }, LevelTolerance = new[] { 40, 60, 60, 40 },
            Topics = Grade8Paper.Parts, Part = Grade8Paper.Part, Plans = Plan.Grade8, Stars = Grade8Topic.All
        };
        /// <summary>The rules of a grade, or null when the lab has no mock papers for it.</summary>
        public static PaperRules Of(int grade) => grade == 12 ? Grade12 : grade == 8 ? Grade8 : null;
    }
}
