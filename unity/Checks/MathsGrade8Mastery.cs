// Tests of the stars, the weak concepts and the saved text of Grade 8. The rules themselves are tested with Grade 12 in MathsMastery.cs.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    static Experiment Work8(string id, int seed, bool right) { var e = Grade8Lab.All.Select(m => m()).First(x => x.Id == id); e.Start(seed); foreach (var q in e.Questions) { if (right) Bench.Answer(q); for (int i = 0; i < 4 && !q.Closed; i++) AnswerWrong(q, seed + i); if (!q.Closed) { q.Solve?.Invoke(); Bench.Answer(q); } } return e; }

    public static IEnumerable<(string, Action)> Grade8Mastery()
    {
        yield return ("maths: grade 8 mastery: every question of an exam problem leads to an activity of Grade 8", () =>
        {
            var all = Grade8Lab.All.Select(m => m()).ToDictionary(e => e.Id); var problems = all.Values.Where(e => e.Kind == Kind.Exam).Select(e => e.Id).ToArray(); Is(Teaches.Listed8.OrderBy(x => x).SequenceEqual(problems.OrderBy(x => x)), "one line for each problem");
            foreach (string id in problems)
            {
                var e = all[id]; e.Start(3); foreach (string name in Teaches.Named(id)) Is(e.Questions.Any(q => q.Concept == name), $"{id} has no question with the Concept {name}");
                foreach (var q in e.Questions) { string a = Teaches.Activity(id, q.Concept); Is(all.ContainsKey(a) && all[a].Kind != Kind.Exam && Array.IndexOf(Grade8Topic.All, all[a].Topic) <= Array.IndexOf(Grade8Topic.All, e.Topic), $"{id}, {q.Concept}: {a}"); Is(Teaches.Problems(a).Contains(id), a); }
                Is(all[Teaches.Activity(id, "")].Topic == e.Topic, id + ": the main activity has the topic of the problem");
            }
            foreach (var a in all.Values.Where(e => e.Kind != Kind.Exam)) Is(Teaches.Problems(a.Id).Length > 0, a.Id + " has an exam problem to go on with");
        });
        yield return ("maths: grade 8 mastery: stars, weak concepts, the report and the saved text", () =>
        {
            var p = new Progress(8); Is(p.Stars().Select(s => s.Topic).SequenceEqual(Grade8Topic.All) && p.Stars().All(s => !s.Earned && s.Paper >= 1 && s.Paper <= 2), "sixteen topics");
            Is(p.Add(Work("exam-finance-tractor", 1, _ => 1), MasteryDay) == null, "a Grade 12 problem is not Grade 8 work"); Is(new Progress().Add(Work8("exam-g8-tuck-shop", 1, true), MasteryDay) == null, "and the other way round");
            foreach (string topic in Grade8Topic.All) { string id = Grade8Lab.All.Select(m => m()).First(e => e.Kind == Kind.Exam && e.Topic == topic).Id; Is(p.Add(Work8(id, 1, true), MasteryDay) != null && p.Star(topic).Good == 1, id); p.Add(Work8(id, 1, true), MasteryDay); Is(p.Star(topic).Good == 1, "the same numbers don't count twice"); p.Add(Work8(id, 2, true), MasteryDay); Is(p.Star(topic).Earned, topic); }
            Is(p.Weak().Length == 0, "nothing to repair"); p.Add(Work8("exam-g8-school-tent", 9, false), MasteryDay); var weak = p.Weak(99); Is(weak.Length == 5 && weak.Any(w => w.Activity == "g8-squares-on-sides") && weak.All(w => w.Mistake != "" && w.Say != "" && w.Problem != ""), string.Join(", ", weak.Select(w => w.Concept))); Plain(p, "a Grade 8 learner");
            Is(p.Report(MasteryDay).Contains("my Grade 8 Mathematics practice") && p.Report(MasteryDay).Contains("16 of 16"), p.Report(MasteryDay)); string text = p.ToText(); var q = Progress.FromText(text, 8); Is(q.ReadInFull && q.ToText() == text && q.Grade == 8, "the saved text"); Is(!Progress.FromText(text).ReadInFull, "Grade 12 doesn't take it for its own");
        });
    }
}
