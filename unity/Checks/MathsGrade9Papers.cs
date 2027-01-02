// Tests of the mock papers, the stars and the weak concepts of Grade 9.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    static string[] Papers9Steps(Progress p) => p.Stars().Where(s => s.Earned).Select(s => s.Topic).ToArray();

    public static IEnumerable<(string, Action)> MathsGrade9Papers()
    {
        yield return ("maths: grade 9 papers: the plan agrees with the exam problems", () =>
        {
            var items = Grade9Maths.Shelf.Items.Select(m => m()).OfType<MathsProblem>().ToArray(); Is(items.Select(e => e.Id).OrderBy(x => x).SequenceEqual(Grade9Paper.Problems.Select(p => p.Id).OrderBy(x => x)), "every exam problem has one line in Grade9Paper.Problems");
            foreach (var e in items)
            {
                e.Start(3); var p = Grade9Paper.Problems.First(x => x.Id == e.Id); Is(p.Topic == e.Topic, e.Id + ": topic"); string Say(string n, int m, int l) => $"{n}:{m}:{l}";
                Is(p.Questions.Select(q => Say(q.Number, q.Marks, q.Level)).SequenceEqual(e.Questions.Select(q => Say(q.Number.Substring(2), q.Marks, q.Level))), $"{e.Id}: the plan has {string.Join(" ", p.Questions.Select(q => Say(q.Number, q.Marks, q.Level)))} and the problem {string.Join(" ", e.Questions.Select(q => Say(q.Number.Substring(2), q.Marks, q.Level)))}");
                // A question with Follow needs the question that it follows, and a question that is named elsewhere must be there.
                for (int i = 0; i < p.Questions.Length; i++) if (e.Questions[i].Follow != null) Is(p.Questions[i].Needs.Length > 0, $"{e.Id} {p.Questions[i].Number} follows an earlier question, and the plan doesn't say which");
                foreach (var t in e.Problem) Is(!PaperNames(t).Any(), $"{e.Id} names a question: {t}");
                for (int i = 0; i < p.Questions.Length; i++) foreach (var t in PaperTexts(e.Questions[i])) foreach (string name in PaperNames(t)) Is(name == p.Questions[i].Number || PaperNeeds(p, i).Any(k => p.Questions[k].Number == name), $"{e.Id} {p.Questions[i].Number} names 1.{name}, and the plan doesn't say that it needs it: {t}");
            }
        });
        foreach (int kind in new[] { 1, 2 })
        {
            yield return ($"maths: grade 9 papers: 60 times Paper {kind} have the sections, marks and topics of the 2026 layout", () =>
            {
                var seen = new HashSet<string>(); var used = new HashSet<string>(); var level = new double[4];
                for (int seed = 1; seed <= 60; seed++)
                {
                    string at = $"Paper {kind}, seed {seed}"; var (choices, shorts) = Grade9Paper.Questions(kind, seed); var all = choices.Concat(shorts).ToArray();
                    Is(choices.Length == 30 && shorts.Length == 15 && all.Distinct().Count() == 45 && shorts.All(i => i.Short) && all.All(i => Grade9Maths.Shelf.PaperOf(i.Topic) == kind), at + ": 30 and 15 different questions of this paper"); foreach (var i in all) used.Add(i.Key);
                    foreach (var g in all.GroupBy(i => i.Topic)) Is(g.Count() == Grade9Paper.Share[g.Key].all, at + ": " + g.Key);
                    var parts = Grade9Paper.Choose(kind, new Random(seed)); Is(parts.Length == 5 && parts[0].seed == parts[1].seed && parts.Skip(2).Select(p => p.id).Distinct().Count() == 3, at); int sum = 0;
                    foreach (var (id, _, numbers) in parts.Skip(2))
                    {
                        var plan = Grade9Paper.Problems.First(p => p.Id == id); var mine = plan.Questions.Where(q => numbers.Contains(q.Number)).ToArray(); int marks = mine.Sum(q => q.Marks); sum += marks; used.Add(id); Is(marks >= 8 && marks <= 12 && mine.Length >= 3, $"{at}: {id} has {marks} marks");
                        foreach (var q in mine) { foreach (int n in q.Needs) Is(mine.Contains(plan.Questions[n]), $"{at}: {id} asks {q.Number} without {plan.Questions[n].Number}"); level[q.Level - 1] += q.Marks / 60.0; }
                    }
                    Is(sum == 30, at + ": Section C"); foreach (var i in all) level[i.Level - 1] += 1 / 60.0; seen.Add(string.Join(" ", parts.Skip(2).Select(p => p.id)));
                }
                Is(seen.Count >= 8, $"only {seen.Count} different sets of problems"); int may = Grade9Bank.All.Count(i => Grade9Maths.Shelf.PaperOf(i.Topic) == kind) + Grade9Paper.Problems.Count(p => Grade9Maths.Shelf.PaperOf(p.Topic) == kind); Is(used.Count == may, $"{used.Count} of {may} items are used, not " + string.Join(" ", Grade9Bank.All.Where(i => Grade9Maths.Shelf.PaperOf(i.Topic) == kind).Select(i => i.Key).Concat(Grade9Paper.Problems.Where(p => Grade9Maths.Shelf.PaperOf(p.Topic) == kind).Select(p => p.Id)).Except(used)));
                Is(level[0] >= 14 && level[0] <= 24 && level[1] >= 30 && level[1] <= 42 && level[2] >= 12 && level[2] <= 24, "marks at the levels: " + string.Join(" ", level.Select(l => l.ToString("0.0"))));
                if (Environment.GetEnvironmentVariable("PAPERS") != null) Console.WriteLine($"GRADE9 PAPER{kind} levels {string.Join(" ", level.Select(l => l.ToString("0.0")))}");
            });
            for (int part = 0; part < 2; part++)
            {
                int first = 1 + part;
                yield return ($"maths: grade 9 papers: a whole Paper {kind}, right, wrong and empty, and kept in between ({part + 1} of 2)", () =>
                {
                    for (int seed = first; seed <= 6; seed += 2)
                    {
                        string at = $"Paper {kind}, seed {seed}"; var p = MockPaper.Make(kind, seed, 9); Is(p.Grade == 9 && p.Total == 75 && p.Clock == "2:00:00" && p.Title == $"Mathematics Grade 9: practice paper {kind}" && p.Questions.Count() >= 54, $"{at}: {p.Total} {p.Clock} {p.Title}");
                        Is(p.Questions.Select(q => q.Number).Distinct().Count() == p.Questions.Count() && p.Parts[0].Questions[29].Number == "1.30" && p.Parts[1].Questions[14].Number == "2.15" && p.Parts[4].Questions[0].Number == "5.1", at + ": numbers");
                        foreach (var x in p.Parts) { foreach (var t in x.Problem.Paragraphs.Concat(x.Questions.SelectMany(q => new[] { q.Ask }.Concat(q.Options)))) { MathsText(at, t); Is(!t.Contains("not in this paper"), $"{at}: {t}"); } for (int i = 0; i < 3; i++) x.Problem.Step(0.05); Whole(x.Problem, at); }
                        int n = 0; bool right = seed <= 2; foreach (var q in p.Questions) { if (seed == 5 && n % 3 == 0) { n++; continue; } if (right || n % 2 == 0) Bench.Answer(q); else PaperWrong(q, n); n++; Is(q.Answered && !q.Closed && q.Feedback == "" && q.Show == null, $"{at}: {q.Number} is kept and says nothing"); }
                        p.Tick(600); var copy = MockPaper.FromText(p.ToText()); Is(copy != null && copy.Grade == 9 && copy.Clock == "1:50:00" && copy.Answered == p.Answered, at + ": the saved text"); p.HandIn(); copy.HandIn(); Is(p.Got == copy.Got && (!right || p.Got == 75) && (right || p.Got < 75), $"{at}: {p.Got} and {copy.Got} marks. " + string.Join(" ", p.Questions.Where(q => right && q.Got < q.Marks).Select(q => q.Number + " " + q.Concept + " " + q.Feedback)));
                        Is(p.Topics.Sum(t => t.marks) == 75 && p.Topics.Sum(t => t.got) == p.Got && p.Levels.Sum(l => l.marks) == 75 && p.Topics.Length >= 7 && p.Topics.All(t => Grade9Maths.Shelf.PaperOf(t.name) == kind), at + ": the sums");
                        foreach (var q in p.Questions) { MathsText(at, q.Feedback); foreach (var t in q.Working()) MathsText(at, t); Is(!q.Feedback.Contains("not in this paper"), at + ": " + q.Feedback); } string result = p.Result(); Is(result.Contains($"You got {p.Got} out of 75 marks") && result.Contains(p.Topics[0].name), result);
                        var mine = new Progress(9); Is(p.AddTo(new Progress(), MasteryDay) == 0 && p.AddTo(mine, MasteryDay) == 1 && mine.Attempts.Count == 5, at + ": the progress of the right grade"); var back = Progress.FromText(mine.ToText(), 9); Is(back.ReadInFull && back.ToText() == mine.ToText(), at + ": the saved progress");
                        var weak = back.Weak(99); Is(right ? weak.Length == 0 : weak.Length > 5, $"{at}: {weak.Length} weak concepts"); foreach (var w in weak) Is(Grade9Maths.Shelf.PaperOf(w.Topic) == kind && Teaches.Title(w.Activity) != "" && w.FromTitle != "" && w.Mistake.Length > 12 && w.OpenTitle != "" && (w.Problem == "" || Grade9Paper.Problems.Any(x => x.Id == w.Problem)), $"{at}: {w.Topic} | {w.Concept} | {w.Activity} | {w.Problem} | {w.FromTitle} | {w.Mistake}");
                        Is(Papers9Steps(back).Length == 0 && !back.Report(MasteryDay).Contains('`') && back.Report(MasteryDay).Contains("Mathematics Grade 9 practice"), at + ": one paper gives no star");
                    }
                });
            }
        }
        yield return ("maths: grade 9 papers: the pictures have the sizes that the questions say", () =>
        {
            int angles = 0, pictures = 0;
            foreach (int kind in new[] { 1, 2 }) for (int seed = 1; seed <= 40; seed++) foreach (bool brief in new[] { false, true })
            {
                var e = new Grade9Section(kind, brief); e.Start(seed); var right = e.Questions.ToDictionary(q => q.Number, q => q.Reply != null ? q.Reply.Model : BankMaths(q.Options[q.Right]));
                foreach (var q in e.Questions.Where(q => q.Uses.Length > 0))
                {
                    pictures++; string at = $"Paper {kind}, seed {seed}, {q.Concept}"; var button = (LabButton)e.Controls.First(c => c.Id == q.Uses[0]); Is(q.Ask.Contains("picture " + button.Id.Split('-')[1]) && button.Caption.EndsWith("picture " + button.Id.Split('-')[1]), at + ": " + q.Ask);
                    button.Press(); e.Step(0.05); e.Step(0.05); Whole(e, at); var f = e.Pictures.First(x => x.Number == int.Parse(button.Id.Split('-')[1])); Is(f.Plane.Board != null && e.Pictures.Count(x => x.Plane.Board != null) == 1, at + ": only this picture shows"); if (seed <= 6) NamesApart(e, at);
                    double x = Expr.TryValue(right[q.Number], out double v) ? v : double.NaN;
                    foreach (var a in f.Board.Angles) { string t = BankMaths(a.Text()).Replace("°", ""); if (t == "p" || t == "q" || double.IsNaN(x) && t.Contains('x')) continue; angles++; if (q.Concept == "Are the lines parallel?") { Is(Math.Abs(a.Size - BankValue(t)) <= 3.01, at); continue; } Close(a.Size, BankValue(t, x), 0.01, $"{at}: the angle {a.Text()}"); }
                    if (q.Concept == "Read a bar graph") { e.Scene.View(390, 328); e.Step(0.05); string top = Quest.Text.Num(Math.Floor(f.Plane.Y1)); Is(f.Plane.Axes && f.Plane.Numbers && e.Scene.Signs.Count(s => s.Visible && Regex.IsMatch(s.Text, "^\\d+$")) >= 3, at + ": the axis has numbers"); }
                    if (q.Concept == "Equation of a line in a picture") { var line = f.Lines.Single(); var rule = right[q.Number].Substring(4); foreach (var p in line.Points) Close(p.y, BankValue(rule, p.x), 1e-9, at); }
                    if (q.Concept == "Gradient of a line in a picture") { var p = f.Lines.Single().Points; Close((p[p.Length - 1].y - p[0].y) / (p[p.Length - 1].x - p[0].x), x, 1e-9, at); }
                }
            }
            Is(angles > 300 && pictures > 300, $"{angles} angles in {pictures} pictures");
        });
        yield return ("maths: grade 9 papers: the stars and the weak concepts of a learner", () =>
        {
            var makers = Grade9Maths.Shelf.Items; var problems = makers.Where(m => m() is MathsProblem).ToArray(); var p = new Progress(9); Is(p.Stars().Select(s => s.Topic).SequenceEqual(Grade9Maths.Shelf.Topics.Select(t => t.Name)) && p.Stars().All(s => !s.Earned), "15 topics, in the order of the year");
            foreach (var make in problems) for (int seed = 1; seed <= 2; seed++) { var e = make(); e.Start(seed); foreach (var q in e.Questions) Bench.Answer(q); Is(p.Add(e, MasteryDay) != null && new Progress().Add(e, MasteryDay) == null, e.Id + " belongs to Grade 9 only"); Is(p.Star(e.Topic).Earned == (seed == 2), e.Id); }
            Is(p.Stars().All(s => s.Earned) && p.Weak().Length == 0, "always right earns every star");
            var twelve = Catalogue.All.Select(m => m()).First(e => e.Id == "exam-algebra-garden-path"); twelve.Start(1); foreach (var q in twelve.Questions) Bench.Answer(q); Is(p.Add(twelve, MasteryDay) == null, "a problem of Grade 12 is not for Grade 9");
            foreach (var id in Teaches.ListedFor(9)) { var e = problems.Select(m => m()).First(x => x.Id == id); e.Start(1); foreach (var name in Teaches.Named(id)) Is(e.Questions.Any(q => q.Concept == name), $"Teaches.cs: {id} has no question with the Concept {name}"); foreach (var q in e.Questions) { string a = Teaches.Activity(id, q.Concept); Is(Teaches.Has(a) && !Teaches.IsProblem(a) && Teaches.Problems(a, 9).Contains(id) && !Teaches.Problems(a).Contains(id), $"{id}, {q.Concept}: {a}"); } }
            Is(Teaches.ListedFor(9).Count() == problems.Length, "Teaches.cs has a line for every problem of Grade 9");
            // An item of Grade 12 that stands on this shelf too counts under the topic of this shelf.
            p = new Progress(9); var tiles = Catalogue.All.Select(m => m()).First(e => e.Id == "algebra-tiles"); tiles.Start(2); foreach (var q in tiles.Questions) for (int i = 0; i < 3 && !q.Closed; i++) PaperWrong(q, i); if (tiles.Finished) { var a = p.Add(tiles, MasteryDay); Is(a != null && a.Topic == Grade9Maths.Equations && p.Weak().All(w => w.Topic == Grade9Maths.Equations && (w.Problem == "" || Grade9Paper.Problems.Any(x => x.Id == w.Problem))), "algebra-tiles"); }
            // A weak concept leads to the activity first, and then to a problem.
            p = new Progress(9); var section = new Grade9Section(1, false); section.Start(4); foreach (var q in section.Questions) q.Pick((q.Right + 1) % 4); p.Add(section, MasteryDay, 1); var w0 = p.Weak(1)[0]; Is(w0.Open == w0.Activity && w0.FromTitle == "Multiple choice in a mock paper" && w0.Problem.StartsWith("exam-"), $"{w0.Open} {w0.FromTitle} {w0.Problem}");
        });
    }
}
