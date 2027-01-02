// Tests of the Grade 10 mock papers: 100 marks in 2 hours, the weights of the CAPS, and only Grade 10 exam problems.
using System;
using System.Collections.Generic;
using System.Linq;
using Quest.Lab;

public static partial class LabTests
{
    public static IEnumerable<(string, Action)> Grade10Papers()
    {
        yield return ("grade 10 papers: Grade 12 papers never take a Grade 10 problem, and every Grade 10 problem has a plan", () =>
        {
            Is(Plan.All.All(p => !p.Id.StartsWith("exam-g10-")), "a Grade 10 problem in the Grade 12 plans");
            var ids = Grade10Exam.All.Select(m => m().Id).ToList(); Is(Plan.All10.Select(p => p.Id).SequenceEqual(ids), "one plan for each Grade 10 problem");
            var named = PaperPlan.Topics10.SelectMany(t => t.SelectMany(x => x.kinds)).ToList(); Is(named.OrderBy(x => x).SequenceEqual(ids.OrderBy(x => x)), "each Grade 10 problem is in one topic of one paper: " + string.Join(" ", ids.Except(named)));
            for (int paper = 1; paper <= 2; paper++) foreach (var t in PaperPlan.Topics10[paper - 1]) foreach (var id in t.kinds) Is(MathsTopic.PaperOf(Plan.Open(id, 1).Topic) == paper, $"{id} is not on Paper {paper}");
            Is(PaperPlan.Topics10.All(t => t.Sum(x => x.marks) == 100), "each paper has 100 marks");
            foreach (var plan in Plan.All10) for (int seed = 1; seed <= 3; seed++)
            {
                var e = Plan.Open(plan.Id, seed); Is(e.Questions.Count == plan.Questions.Length, plan.Id + ": the plan has another number of questions");
                for (int i = 0; i < plan.Questions.Length; i++) { var q = e.Questions[i]; var pq = plan.Questions[i]; Is(q.Number == "1." + pq.Number && q.Marks == pq.Marks && q.Level == pq.Level, $"{plan.Id} 1.{pq.Number}: the plan says {pq.Marks} marks at level {pq.Level}, the problem {q.Marks} at level {q.Level}"); }
            }
        });
        foreach (int kind in new[] { 1, 2 })
        {
            yield return ($"grade 10 papers: 40 times Paper {kind} have 100 marks, the topics of the CAPS and the levels", () =>
            {
                var aim = new[] { 20, 35, 30, 15 }; int near = 0;
                for (int seed = 1; seed <= 40; seed++)
                {
                    var chosen = PaperPlan.Choose(kind, new Random(unchecked(seed * 31 + kind + 1000)), 10); string at = $"Grade 10 Paper {kind}, seed {seed}";
                    var parts = chosen.Select(c => (plan: Plan.All10.First(p => p.Id == c.id), c.numbers)).ToArray(); var asked = parts.SelectMany(x => x.plan.Questions.Where(q => x.numbers.Contains(q.Number)).Select(q => (x.plan.Id, q))).ToArray();
                    if (Environment.GetEnvironmentVariable("PAPERS") != null) System.IO.File.AppendAllText(Environment.GetEnvironmentVariable("PAPERS"), $"G10 PAPER{kind} {string.Join(" ", Enumerable.Range(1, 4).Select(l => asked.Where(x => x.q.Level == l).Sum(x => x.q.Marks)))} | {string.Join(" ", PaperPlan.Topics10[kind - 1].Select(t => asked.Where(x => t.kinds.Contains(x.Id)).Sum(x => x.q.Marks)))} | {string.Join(" ", chosen.Select(c => c.id.Substring(8) + ":" + string.Join(",", c.numbers)))}\n");
                    Is(asked.Sum(x => x.q.Marks) == 100, $"{at}: {asked.Sum(x => x.q.Marks)} marks");
                    foreach (var t in PaperPlan.Topics10[kind - 1]) { int m = asked.Where(x => t.kinds.Contains(x.Id)).Sum(x => x.q.Marks); Is(Math.Abs(m - t.marks) <= PaperPlan.TopicTolerance, $"{at}: {t.topic} has {m} marks"); }
                    Is(chosen.Select(c => c.id).SequenceEqual(PaperPlan.Topics10[kind - 1].SelectMany(t => t.kinds)), at + ": every problem once, in the order of the topics");
                    foreach (var (plan, numbers) in parts)
                    {
                        Is(numbers.Length >= 3 && plan.Questions.Where(q => numbers.Contains(q.Number)).Sum(q => q.Marks) >= PaperPlan.LeastOfProblem, $"{at}: too little is left of {plan.Id}");
                        for (int i = 0; i < plan.Questions.Length; i++) if (numbers.Contains(plan.Questions[i].Number)) foreach (int n in plan.Questions[i].Needs) Is(numbers.Contains(plan.Questions[n].Number), $"{at}: {plan.Id} asks 1.{plan.Questions[i].Number} without 1.{plan.Questions[n].Number}");
                    }
                    bool ok = true; for (int l = 1; l <= 4; l++) { int m = asked.Where(x => x.q.Level == l).Sum(x => x.q.Marks); if (Math.Abs(m - aim[l - 1]) * 10 > PaperPlan.LevelTolerance10[l - 1]) ok = false; Is(Math.Abs(m - aim[l - 1]) <= 8, $"{at}: level {l} has {m} marks"); }
                    if (ok) near++;
                }
                Is(near >= 36, $"only {near} of 40 papers have every level inside the guidelines");
            });
            yield return ($"grade 10 papers: a whole Grade 10 Paper {kind}: all right gives 100 in 2 hours, it comes back from its text, and it stays out of the stars", () =>
            {
                for (int seed = 1; seed <= 4; seed++)
                {
                    var p = MockPaper.Make(kind, seed, 10); string at = $"Grade 10 Paper {kind}, seed {seed}";
                    Is(p.Total == 100 && p.Grade == 10 && p.Clock == "2:00:00" && p.Title == $"Mathematics Grade 10: practice paper {kind}", at + $": {p.Total} marks, {p.Clock}, {p.Title}");
                    Is(p.Parts.All(x => x.Problem is IGrade10), at + ": only Grade 10 problems");
                    for (int n = 0; n < p.Parts.Length; n++) { var part = p.Parts[n]; Is(part.Questions.All(q => q.Number.StartsWith(n + 1 + ".")), $"{at}: {string.Join(" ", part.Questions.Select(q => q.Number))}"); foreach (string t in part.Problem.Paragraphs.Concat(part.Questions.Select(q => q.Ask))) { Is(!t.Contains("not in this paper"), $"{at}: {t}"); MathsText(at, t); } }
                    if (seed % 2 == 1) foreach (var q in p.Questions) Bench.Answer(q);
                    var back = MockPaper.FromText(p.ToText()); Is(back != null && back.Grade == 10 && back.Total == 100 && back.Answered == p.Answered, at + ": from its text");
                    p.HandIn(); Is(p.Got == (seed % 2 == 1 ? 100 : 0), $"{at}: {p.Got} marks. " + string.Join(" ", p.Questions.Where(q => q.Got != q.Marks).Take(5).Select(q => $"{q.Number} {q.Concept}")));
                    var progress = new Progress(); Is(p.AddTo(progress, new DateTime(2027, 1, 2)) == 0 && progress.Attempts.Count == 0, at + ": not in the stars");
                    var text = p.ToText(); Is(MockPaper.FromText(text.Replace(" 10\n", "\n")) == null, at + ": a Grade 10 paper can't be read as a Grade 12 paper");
                }
                var twelve = MockPaper.Make(kind, 3); Is(twelve.Grade == 12 && twelve.Total == 150 && twelve.Parts.All(x => !(x.Problem is IGrade10)), "Grade 12 papers stay as they were");
            });
        }
    }
}
