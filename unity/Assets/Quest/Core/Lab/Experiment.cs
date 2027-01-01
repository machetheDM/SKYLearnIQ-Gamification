using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    public enum Kind { Formal, Informal, Demonstration, Exam }

    /// <summary>
    /// One virtual experiment or demonstration: its apparatus, how it behaves, what is measured and what is asked.
    /// Nothing here knows about Unity. See docs/lab-authoring.md before writing a new one.
    /// </summary>
    public abstract class Experiment
    {
        public abstract string Id { get; }
        public abstract string Title { get; }
        public abstract string Topic { get; }
        /// <summary>The grade whose lab this item was made for. A lab of another grade may show it too: see MathsShelves.</summary>
        public virtual int SchoolGrade => 12;
        public abstract string Subject { get; }          // "Physics", "Chemistry" or "Mathematics"
        public abstract Kind Kind { get; }
        public abstract string Aim { get; }
        /// <summary>Short steps, in order.</summary>
        public abstract string[] Method { get; }
        /// <summary>Independent, dependent and controlled variables, as name and value. Leave it empty for a demonstration.</summary>
        public virtual (string name, string value)[] Variables => new (string, string)[0];
        /// <summary>Real hazards of the real experiment.</summary>
        public virtual string[] Safety => new string[0];
        /// <summary>Where the virtual version is simpler than the real one, in one or two sentences.</summary>
        public abstract string Model { get; }
        /// <summary>Formulae and constants the learner may use.</summary>
        public virtual string[] DataSheet => new string[0];

        public readonly Scene Scene = new Scene();
        public readonly List<LabControl> Controls = new List<LabControl>();
        public readonly List<Reading> Readings = new List<Reading>();
        public readonly Table Table = new Table();
        public readonly List<Question> Questions = new List<Question>();
        /// <summary>A short message about what just happened or what to do next.</summary>
        public string Message { get => Sealed ? "" : words(message); set => message = value; }
        string message = "";
        /// <summary>A mock paper is being written with this problem. The scene moves as always, but it says nothing, and what waits for a closed question stays shut.</summary>
        public bool Sealed { get; private set; }
        Func<string, string> words = t => t;
        /// <summary>The equation that the scene shows now, in mathematics between ` signs. It stands large at the foot of the scene.</summary>
        public Func<string> Formula;
        /// <summary>The Mathematics paper that asks this topic, or 0.</summary>
        public virtual int PaperNumber => 0;
        /// <summary>What a learner calls this kind of activity.</summary>
        public string KindName => Kind == Kind.Exam ? "Exam problem" : Subject == "Mathematics" ? (Kind == Kind.Formal ? "Investigation" : Kind == Kind.Informal ? "Concept activity" : "Demonstration") : Kind == Kind.Formal ? "Formal experiment" : Kind == Kind.Informal ? "Informal experiment" : "Demonstration";
        /// <summary>Different for each learner's attempt: use it to choose unknown values.</summary>
        public int Seed { get; private set; }
        protected Random Random { get; private set; }

        public bool HasTable => Table.Columns.Length > 0;
        public bool QuestionsOpen => !HasTable || Table.Rows.Count >= Table.Needed;
        public int Got => Questions.Sum(q => q.Got);
        public int Total => Questions.Sum(q => q.Marks);
        public bool Finished => Questions.Count > 0 && Questions.All(q => q.Closed);
        public int Percent => Total == 0 ? 0 : (int)Math.Round(100.0 * Got / Total, MidpointRounding.AwayFromZero);

        public void Start(int seed)
        {
            Seed = seed; Random = new Random(seed);
            Build();
            var order = new Random(seed * 7919 + 17);
            foreach (var q in Questions) q.Shuffle(order);
            foreach (var d in Controls.GroupBy(c => c.Id).Where(g => g.Count() > 1 || g.Key == "")) throw new InvalidOperationException($"{Id}: control ids must be different and not empty ({d.Key}).");
            Step(0);
        }

        /// <summary>For a mock paper: seals every question. Words changes the numbers of the questions in a text to those of the paper.</summary>
        internal void Seal(Func<string, string> words)
        {
            Sealed = true; this.words = words; foreach (var q in Questions) q.Seal(words);
            foreach (var c in Controls) { c.Label = words(c.Label); if (c is LabChoice h) h.Options = h.Options.Select(words).ToArray(); if (c is LabButton b && b.Text is Func<string> text) b.Text = () => words(text()); }
        }
        /// <summary>The paper is handed in, and its questions are marked: the scene speaks again.</summary>
        internal void Unseal() { Sealed = false; message = ""; }
        /// <summary>A text of this problem as it must be read now: in a mock paper the questions have other numbers.</summary>
        public string Numbered(string text) => words(text);

        /// <summary>Put out the apparatus, and add the controls, readings, table columns and questions.</summary>
        protected abstract void Build();
        /// <summary>Move time on by dt seconds and update the scene. dt is 0 for the first call.</summary>
        protected abstract void Tick(double dt);
        /// <summary>The row to record now, or null after setting Message to say why it can't be recorded.</summary>
        protected virtual Cell[] Measure() => null;
        /// <summary>The graph to show now, or null.</summary>
        public virtual Graph Graph() => null;

        public void Step(double dt) { Tick(Math.Min(dt, 0.05)); Scene.Step(Math.Min(dt, 0.05)); }

        public void Record()
        {
            if (Table.Rows.Count >= Table.MaxRows) { Message = CanDelete ? "The table is full. Delete a row to record another." : "The table is full. Answer the questions."; return; }
            var row = Measure();
            if (row == null) return;
            if (row.Length != Table.Columns.Length) throw new InvalidOperationException($"{Id}: the row has {row.Length} cells and the table has {Table.Columns.Length} columns.");
            Table.Rows.Add(row);
        }

        /// <summary>Rows can't be removed after the questions start, because the answers use them.</summary>
        public virtual bool CanDelete => Questions.All(q => q.Codes.Count == 0);
        public void DeleteRow(int i) { if (CanDelete && i >= 0 && i < Table.Rows.Count) Table.Rows.RemoveAt(i); }

        public string Report() => string.Join("\n", new[] { $"SKYLearnIQ Quest lab: {Title}", $"{Got}/{Total} ({Percent}%)" }
            .Concat(Questions.Select((q, i) => $"{i + 1}. {q.Concept}: {q.Got}/{q.Marks} ({string.Join(", ", q.Codes)})")));

        // ---- shortcuts for Build
        protected LabSlider Slider(string id, string label, double min, double max, double step, double value, string unit = "", Action changed = null)
        { var c = new LabSlider { Id = id, Label = label, Min = min, Max = max, Step = step, Value = value, Unit = unit, Changed = changed ?? (() => { }) }; Controls.Add(c); return c; }
        protected LabChoice Choice(string id, string label, string[] options, Action changed = null)
        { var c = new LabChoice { Id = id, Label = label, Options = options, Changed = changed ?? (() => { }) }; Controls.Add(c); return c; }
        protected LabButton Button(string id, string label, Action press, bool main = false)
        { var c = new LabButton { Id = id, Label = label, Press = press, Main = main }; Controls.Add(c); return c; }
        protected void Read(string name, Func<string> value) => Readings.Add(new Reading { Name = name, Value = value });
        /// <summary>A small random error, as a real instrument or person would make.</summary>
        protected double Wobble(double size) => (Random.NextDouble() + Random.NextDouble() - 1) * size;
        /// <summary>Moves a value towards a target smoothly. Rate is about how many times per second it closes the gap.</summary>
        protected static double Ease(double now, double target, double rate, double dt) => target + (now - target) * Math.Exp(-rate * dt);
        /// <summary>Mixes two RRGGBB colours.</summary>
        protected static string Mix(string a, string b, double t)
        {
            t = Math.Min(1, Math.Max(0, t));
            string Part(int i) => ((int)Math.Round(Convert.ToInt32(a.Substring(i, 2), 16) * (1 - t) + Convert.ToInt32(b.Substring(i, 2), 16) * t)).ToString("X2");
            return Part(0) + Part(2) + Part(4);
        }
    }

    /// <summary>Every experiment, by topic. Each topic's file lists its own.</summary>
    public static class Catalogue
    {
        public static readonly Func<Experiment>[] All = new[]
        {
            AtpForcesLab.All, MechanicsLab.All, WavesLab.All, AtpMotionLab.All, ElectricityLab.All, AtpMatterLab.All, OrganicLab.All, AtpOrganicLab.All, AtpChangeLab.All, RatesEquilibriumLab.All, AcidsLab.All, ElectrochemLab.All, AtpIonsLab.All,
            NewtonExam.All, ProjectileExam.All, MomentumExam.All, EnergyExam.All, WavesExam.All, ElectrostaticsExam.All, CircuitsExam.All, ElectrodynamicsExam.All,
            OrganicExam.All, RatesEquilibriumExam.All, AcidsExam.All, ElectrochemExam.All,
            // Mathematics: activities and then exam problems, in the order of the papers
            AlgebraMaths.All, PatternsMaths.All, FunctionsMaths.All, FinanceMaths.All, CalculusMaths.All, ProbabilityMaths.All, StatisticsMaths.All, AnalyticalMaths.All, TrigonometryMaths.All, EuclidMaths.All,
            AlgebraMathsExam.All, PatternsMathsExam.All, FunctionsMathsExam.All, FinanceMathsExam.All, CalculusMathsExam.All, ProbabilityMathsExam.All, StatisticsMathsExam.All, AnalyticalMathsExam.All, TrigonometryMathsExam.All, EuclidMathsExam.All
        }.SelectMany(x => x).Concat(MathsShelves.All.SelectMany(s => s.Items)).ToArray();

        public static Experiment Open(string id, int seed)
        {
            foreach (var make in All) { var e = make(); if (e.Id == id) { e.Start(seed); return e; } }
            throw new ArgumentException("There is no experiment " + id);
        }
    }
}
