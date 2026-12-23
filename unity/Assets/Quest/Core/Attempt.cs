using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest
{
    /// <summary>The result of one finished mission, ready to become an answer in SKYLearnIQ later.</summary>
    public class MissionResult
    {
        public string Id = "", Concept = "";
        public int Marks, Got;
        public List<string> Codes = new List<string>();     // one per test, such as "sign" or "correct"
    }

    /// <summary>One learner playing through a topic: tests used, marks earned and what comes next.</summary>
    public class Attempt
    {
        public const int Tests = 3;

        public readonly string Topic;
        public readonly int Set;
        public readonly Mission[] Missions;
        public readonly List<MissionResult> Results = new List<MissionResult>();

        public int Index { get; private set; }
        public bool Finished { get; private set; }
        public double Value { get; private set; }
        public string Pick { get; private set; } = "";
        public Verdict Verdict { get; private set; }
        /// <summary>The last failed crash of this mission, drawn faintly behind the next force graph.</summary>
        public Crash Previous { get; private set; }
        List<string> codes = new List<string>();

        public Attempt(string topic, int set, Mission[] missions)
        {
            Topic = topic; Set = set; Missions = missions;
            Value = Mission.Control.Start;
        }

        public Mission Mission => Missions[Index];
        public int TestsLeft => Tests - codes.Count;
        /// <summary>The mission is over: solved, or out of tests.</summary>
        public bool Closed => Results.Count > Index;
        public bool CanTest => !Finished && Verdict == null && (Mission.Choices.Length == 0 || Pick != "");
        public int Worth => Award(Mission.Marks, codes.Count + 1);
        public int Got => Results.Sum(r => r.Got);
        public int Total => Missions.Sum(m => m.Marks);
        public int Percent => (int)Math.Round(100.0 * Got / Total, MidpointRounding.AwayFromZero);

        public void SetValue(double v) { if (Verdict == null) Value = Mission.Control.Clamp(v); }
        public void Choose(string pick) { if (Verdict == null) Pick = pick; }

        /// <summary>Uses up one test and marks the current setting.</summary>
        public Verdict Test()
        {
            if (!CanTest) throw new InvalidOperationException("This mission is not ready for a test.");
            Verdict = Mission.Judge(Value, Pick);
            codes.Add(Verdict.Code);
            Previous = Verdict.Ok ? null : Mission.Run(Value);
            if (Verdict.Ok || codes.Count == Tests)
                Results.Add(new MissionResult { Id = Mission.Id, Concept = Mission.Concept, Marks = Mission.Marks, Got = Verdict.Ok ? Award(Mission.Marks, codes.Count) : 0, Codes = codes });
            return Verdict;
        }

        /// <summary>Goes back for another test, or on to the next mission when this one is over.</summary>
        public void Next()
        {
            if (Verdict == null) return;
            bool closed = Closed;
            Verdict = null;
            if (!closed) return;
            codes = new List<string>(); Previous = null; Pick = "";
            if (Index == Missions.Length - 1) { Finished = true; return; }
            Index++;
            Value = Mission.Control.Start;
        }

        /// <summary>Full marks on the first test, half (rounded up) on the second, 1 on the third.</summary>
        public static int Award(int marks, int test) => test == 1 ? marks : test == 2 ? (marks + 1) / 2 : 1;

        /// <summary>The NSC achievement level for a percentage.</summary>
        public static int Level(int percent) => percent >= 80 ? 7 : Math.Max(1, percent / 10 - 1);

        public string Advice()
        {
            var weak = Results.Where(r => r.Got * 2 <= r.Marks).Select(r => r.Concept).ToArray();
            return weak.Length > 0 ? $"Revise next: {string.Join("; ", weak)}."
                : Got == Total ? "Every mission solved on the first test."
                : "All five concepts are in good shape. Play again to solve each one on the first test.";
        }

        public string Report() => string.Join("\n", new[] { $"SKYLearnIQ Quest: {Topic}", $"{Got}/{Total} ({Percent}%), number set {Set + 1}" }
            .Concat(Results.Select(r => $"{r.Concept}: {r.Got}/{r.Marks}, {r.Codes.Count} {(r.Codes.Count == 1 ? "test" : "tests")} ({string.Join(", ", r.Codes)})")));
    }
}
