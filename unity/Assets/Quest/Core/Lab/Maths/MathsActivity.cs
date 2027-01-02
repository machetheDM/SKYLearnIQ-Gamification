using System;

namespace Quest.Lab
{
    /// <summary>The ten topics of Grade 12 Mathematics, with the names and papers of the exam guidelines.</summary>
    public static class MathsTopic
    {
        public const string Algebra = "Algebra, equations and inequalities", Patterns = "Patterns, sequences and series", Functions = "Functions and graphs",
            Finance = "Finance, growth and decay", Calculus = "Differential calculus", Probability = "Counting and probability",
            Statistics = "Statistics and regression", Analytical = "Analytical geometry", Trigonometry = "Trigonometry", Euclid = "Euclidean geometry";
        public static readonly string[] Paper1 = { Algebra, Patterns, Functions, Finance, Calculus, Probability }, Paper2 = { Statistics, Analytical, Trigonometry, Euclid };
        public static int PaperOf(string topic) => Array.IndexOf(Paper1, topic) >= 0 || Array.IndexOf(Grades.Grade10Paper1, topic) >= 0 ? 1 : Array.IndexOf(Paper2, topic) >= 0 || Array.IndexOf(Grades.Grade10Paper2, topic) >= 0 ? 2 : throw new ArgumentException("There is no Mathematics topic " + topic);
    }

    /// <summary>
    /// A concept activity (Kind.Informal), an investigation (Kind.Formal) or a demonstration in Mathematics. Topic is one of
    /// MathsTopic. See docs/maths-authoring.md before writing one.
    /// </summary>
    public abstract class MathsActivity : Experiment
    {
        public sealed override string Subject => "Mathematics";
        public sealed override int PaperNumber => MathsTopic.PaperOf(Topic);
        /// <summary>
        /// A row is often a round that is finished and can't be recorded again. So a row can be removed only to make room in a full table, and never so
        /// that the questions close.
        /// </summary>
        public sealed override bool CanDelete => base.CanDelete && Table.Rows.Count >= Table.MaxRows && Table.Rows.Count > Table.Needed;
    }

    /// <summary>A problem of the kind asked in Mathematics Paper 1 or 2.</summary>
    public abstract class MathsProblem : ExamProblem
    {
        public sealed override string Subject => "Mathematics";
        public sealed override int PaperNumber => MathsTopic.PaperOf(Topic);
        public override string[] Method => new[] { "Read the problem.", "Move the scene and look at it from all sides.", "Work on paper, as in the exam. Then type or build your answers.", "Press Show me to see what a question is about." };
        /// <summary>For problems in which nothing plays: called about 60 times a second. dt is for easing.</summary>
        protected override void Pose(double dt) { }
    }
}
