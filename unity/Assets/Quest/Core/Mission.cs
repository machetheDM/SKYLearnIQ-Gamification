using System;

namespace Quest
{
    /// <summary>What the learner sets before a crash test.</summary>
    public class Control
    {
        public string Label = "", Unit = "";
        public double Min, Max, Step, Start;
        public bool Signed;

        public string Show(double v) => (Signed ? Text.Signed(v) : Text.Num(v)) + " " + Unit;

        public double Clamp(double v) =>
            Math.Round(Math.Min(Max, Math.Max(Min, Min + Math.Round((v - Min) / Step) * Step)), 4);
    }

    public class Verdict
    {
        public bool Ok;
        public string Code = "", Head = "", Why = "";
    }

    /// <summary>
    /// One mission with one set of numbers. The learner's setting is the answer, and Judge names the
    /// mistake behind a wrong one. New topics add new missions; nothing here knows about Unity.
    /// </summary>
    public abstract class Mission
    {
        public abstract string Id { get; }
        public abstract string Title { get; }
        public abstract string Concept { get; }
        public abstract int Marks { get; }
        public abstract Control Control { get; }
        public abstract double Answer { get; }
        public abstract string Brief { get; }
        public abstract string[][] Given { get; }
        public abstract string[] Working { get; }
        public virtual string Note => "";
        public virtual string BoardLabel => "";
        public virtual string ChoiceLabel => "";
        public virtual string[] Choices => new string[0];
        /// <summary>Metres of vehicle that fold at this setting, or null if the mission has no crumple zone.</summary>
        public virtual double? Zone(double value) => null;
        public abstract Crash Run(double value);
        public abstract Verdict Judge(double value, string pick);

        protected static bool Near(double a, double b, double tolerance) => Math.Abs(a - b) <= tolerance + 1e-9;
        protected static Verdict Right(string head, string why) => new Verdict { Ok = true, Code = "correct", Head = head, Why = why };
        protected static Verdict Wrong(string code, string head, string why) => new Verdict { Code = code, Head = head, Why = why };
        protected static string[] Row(string name, string value) => new[] { name, value };
    }
}
