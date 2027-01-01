// Tests of the mastery rules: stars, weak concepts, and the text that keeps them. Simulated learners do real items of the catalogue.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    static readonly DateTime MasteryDay = new DateTime(2026, 5, 4);
    static readonly Dictionary<string, Func<Experiment>> MasteryItems = Catalogue.All.Select(make => (make, e: make())).Where(x => x.e.Subject == "Mathematics" && x.e.SchoolGrade == 12).ToDictionary(x => x.e.Id, x => x.make);
    static readonly string[] MasteryTopics = MathsTopic.Paper1.Concat(MathsTopic.Paper2).ToArray();
    static string[] ProblemsOf(string topic) => MasteryItems.Where(x => x.Key.StartsWith("exam-") && x.Value().Topic == topic).Select(x => x.Key).ToArray();

    /// <summary>One try that is wrong. The slip n is used if the question has it.</summary>
    static void AnswerWrong(Question q, int n = 0)
    {
        if (q.Reply != null) { var typed = q.Slips.Where(s => s.Typed != null).Select(s => s.Typed()).Where(t => q.Reply.Judge(t).Is == Judged.Wrong).ToArray(); int tries = q.Codes.Count; if (typed.Length > 0) q.Type(typed[n % typed.Length]); foreach (var t in new[] { "98765", "x = 98765", "(98765 ; 4321)", "y = 98765x + 4", "98765x^7", "x > 98765", "x = 7,77° + k*11°", "98765p^9 + 98765" }) if (q.Codes.Count == tries) try { q.Type(t); } catch (MathError) { } }
        else if (q.Steps != null) q.Place(q.Steps.Model.Reverse());
        else if (q.Gaps != null) q.Fill(q.Gaps.All.Select(g => (g.Right + 1 + n % Math.Max(1, g.Options.Length - 1)) % g.Options.Length));
        else if (q.Check != null) q.CheckDrawing();
        else if (q.IsMany) q.Choose(new[] { Enumerable.Range(0, q.Options.Length).First(i => !q.Rights.Contains(i)) });
        else q.Pick((q.Right + 1 + n % (q.Options.Length - 1)) % q.Options.Length);
    }
    /// <summary>Does an item to the end. Right says for each question if the learner gets it: at the first try (1), at the second (2) or never (0).</summary>
    static Experiment Work(string id, int seed, Func<Question, int> right)
    {
        var e = MasteryItems[id](); e.Start(seed);
        foreach (var q in e.Questions)
        {
            int how = right(q);
            if (how == 2 && q.Tries == 2) AnswerWrong(q, seed);
            if (how > 0) Bench.Answer(q);
            for (int i = 0; i < 4 && !q.Closed; i++) AnswerWrong(q, seed + i);
            if (!q.Closed) { q.Solve?.Invoke(); Bench.Answer(q); }     // a drawing whose start is not a wrong answer
            Is(q.Closed, $"{id} {seed}: {q.Concept} is still open ({string.Join(" ", q.Codes)}: {q.Feedback})"); Is(q.Codes.Count == q.Helps.Count, "one help for each code");
        }
        return e;
    }
    static Progress Did(params (string id, int seed, Func<Question, int> right)[] work) { var p = new Progress(); foreach (var (id, seed, right) in work) p.Add(Work(id, seed, right), MasteryDay); return p; }

    /// <summary>An attempt without an item, for the rules that need many of them.</summary>
    static string MadeUp(string id, int seed, int percent, string topic = null) => $"A\t{id}\t{topic ?? MathsTopic.Finance}\t{seed}\t2026-05-04\t{percent}\t0\t0\nQ\tSimple interest\t2\t100\t{percent}\n{(percent == 100 ? "T\tcorrect\t\n" : "T\tother\t\n")}";
    static Progress Made(IEnumerable<string> attempts) { var all = attempts.ToArray(); return Progress.FromText("SKYLearnIQ progress 1\n" + string.Concat(all) + $"E\t{all.Length}\n"); }

    /// <summary>Every text that a screen can show.</summary>
    static IEnumerable<string> Texts(Progress p) => p.Stars().Select(s => s.Say).Concat(p.Weak(99).SelectMany(w => new[] { w.Mistake, w.Say, w.Concept })).Concat(p.Report(MasteryDay).Split('\n'));
    static readonly HashSet<string> MasteryCodes = new HashSet<string>();
    static void Plain(Progress p, string who)
    {
        foreach (var a in p.Attempts) foreach (var q in a.Questions) foreach (var (code, _) in q.Tries) if (code.Contains('-')) MasteryCodes.Add(code);
        // An author's own words may be the same as a code, such as "y-intercept".
        string own = string.Join(" ", p.Attempts.SelectMany(a => a.Questions).SelectMany(q => q.Tries.Select(t => t.help).Append(q.Concept))).Replace("`", "");
        foreach (var t in Texts(p))
        {
            Is(t != null && !t.Contains("  ") || t.StartsWith("   "), who + ": " + t);
            foreach (Match m in Regex.Matches(t ?? "", @"(?<![\w`])[a-z]+(-[a-z]+)+(?![\w`])")) Is(!MasteryCodes.Contains(m.Value) || own.Contains(m.Value), $"{who}: the code {m.Value} in: {t}");
            Is(!Regex.IsMatch(t ?? "", @"\b(you will|you'll|going to) (pass|fail|get)\b|\b(pass|fail) (mark|the exam)\b", RegexOptions.IgnoreCase), who + " promises something: " + t);
        }
        foreach (var w in p.Weak(99)) Is(w.Mistake.Length > 12 && !MasteryCodes.Contains(w.Mistake) && Teaches.Title(w.Activity) != "" && !Teaches.IsProblem(w.Activity) && (w.Problem == "" || Teaches.IsProblem(w.Problem)) && (w.Open == w.Activity || w.Open == w.Problem) && w.OpenTitle != "" && w.FromTitle != "", $"{who}: {w.Concept}: {w.Mistake} | {w.Activity} | {w.Problem}");
        Is(!p.Report(MasteryDay).Contains('`'), who + ": the report is plain text");
    }

    public static IEnumerable<(string, Action)> MathsMastery()
    {
        yield return ("maths: mastery: every question of an exam problem leads to an activity", () =>
        {
            var problems = MasteryItems.Keys.Where(id => id.StartsWith("exam-")).ToArray();
            foreach (var id in MasteryItems.Keys) Is(Teaches.IsProblem(id) == id.StartsWith("exam-"), id + ": ids of exam problems, and only those, begin with exam-");
            var missing = problems.Where(id => !Teaches.Lists(id)).ToArray(); Is(missing.Length == 0, "Add a line to Core/Lab/Maths/Mastery/Teaches.cs for " + string.Join(", ", missing));
            var gone = Teaches.Listed.Where(id => !MasteryItems.ContainsKey(id)).ToArray(); Is(gone.Length == 0, "Teaches.cs names a problem that doesn't exist: " + string.Join(", ", gone));
            foreach (var id in problems)
            {
                var e = MasteryItems[id](); string title = e.Title; e.Start(3); Is(e.Title == title && Teaches.Title(id) == title, id + ": the title may not change with the numbers");
                foreach (var name in Teaches.Named(id)) Is(e.Questions.Any(q => q.Concept == name), $"Teaches.cs: {id} has no question with the Concept {name}");
                foreach (var q in e.Questions) { string a = Teaches.Activity(id, q.Concept); Is(MasteryItems.ContainsKey(a) && !Teaches.IsProblem(a) && MasteryItems[a]().Topic == e.Topic, $"{id}, {q.Concept}: {a} is not an activity of {e.Topic}"); Is(Teaches.Problems(a).Contains(id), id + " asks what " + a + " teaches"); }
            }
        });
        yield return ("maths: mastery: the map agrees with the coverage table", () =>
        {
            // The main activity of a problem stands in a row of the table with it. A problem whose rows have no activity is free.
            var rows = File.ReadAllLines(Path.Combine(Root(), "docs", "atp-coverage-maths.md")).Where(l => l.StartsWith("| ")).Select(l => Regex.Matches(l, "`([a-z0-9-]+)`").Cast<Match>().Select(m => m.Groups[1].Value).ToHashSet()).ToArray();
            foreach (var id in Teaches.Listed) { string main = Teaches.Activity(id, ""); var with = rows.Where(r => r.Contains(id) && r.Any(x => MasteryItems.ContainsKey(x) && !Teaches.IsProblem(x))).ToArray(); Is(with.Length == 0 || with.Any(r => r.Contains(main)), $"{id} and {main} have no row together in docs/atp-coverage-maths.md"); }
        });
        yield return ("maths: mastery: every general code has a sentence", () =>
        {
            string lab = Path.Combine(Root(), "unity", "Assets", "Quest", "Core", "Lab"); int n = 0;
            foreach (var file in new[] { "Question.cs", "Maths/Reply.cs", "Maths/Steps.cs" })
                foreach (Match m in Regex.Matches(File.ReadAllText(Path.Combine(lab, file)), "(?:Verdict\\.Wrong\\((?:wrong == All\\.Length \\? )?|Code = wrong > 0 \\? |(?<=\") : |Codes\\.Add\\()\"([a-z]+(?:-[a-z]+)*)\"")) { n++; Is(Mistakes.IsGeneral(m.Groups[1].Value), $"{file} gives the code {m.Groups[1].Value}, and Mistakes.cs has no sentence for it"); }
            Is(n >= 24, $"only {n} codes were found");
            foreach (var level in new[] { 0, 1, 2, 3, 4 }) Is(Mistakes.Say("other", "", level).EndsWith("."), "level " + level);
        });
        yield return ("maths: mastery: a learner who is always right earns every star", () =>
        {
            var p = new Progress(); Is(p.Stars().Length == 10 && p.Stars().All(s => !s.Earned && s.Good == 0) && p.Weak().Length == 0, "an empty start"); Plain(p, "nobody");
            foreach (var topic in MasteryTopics) for (int i = 0; i < 2; i++)
            {
                p.Add(Work(ProblemsOf(topic)[i], 5, _ => 1), MasteryDay); var s = p.Star(topic);
                Is(s.Good == i + 1 && s.Earned == (i == 1) && s.Best == 100 && s.Tried == i + 1 && (i == 1 || s.Say == "One more problem with 80% or more."), topic + ": " + s.Say); Plain(p, "always right");
            }
            Is(p.Stars().All(s => s.Earned) && p.Weak().Length == 0 && p.Report(MasteryDay).Contains("Topics with a star: 10 of 10"), p.Report(MasteryDay));
        });
        yield return ("maths: mastery: the star needs different numbers, and stays", () =>
        {
            string a = "exam-finance-tractor", b = "exam-finance-home-loan"; TopicStar Star(Progress p) => p.Star(MathsTopic.Finance);
            Is(Star(Did((a, 1, _ => 1), (a, 2, _ => 1))).Earned, "one problem with two seeds"); Is(Star(Did((a, 1, _ => 1), (b, 1, _ => 1))).Earned, "two problems with one seed");
            Is(!Star(Did((a, 1, _ => 1), (a, 1, _ => 1))).Earned, "the same numbers twice"); Is(Star(Did((a, 1, _ => 0), (a, 1, _ => 1))).Good == 0, "the memo was open");
            Is(!Star(Did(("house-loan", 1, _ => 1), ("house-loan", 2, _ => 1), ("savings-jar", 1, _ => 1))).Earned, "activities give no star");
            var p = Did((a, 1, _ => 1), (a, 2, _ => 0), (b, 3, _ => 1)); Is(Star(p).Earned, "a bad problem in between"); p.Add(Work(b, 4, _ => 0), MasteryDay); Is(Star(p).Earned && Star(p).Best == 100, "a bad problem later");
            Is(Star(Made(new[] { MadeUp(a, 1, 79), MadeUp(a, 2, 80) })).Good == 1 && Star(Made(new[] { MadeUp(a, 1, 80), MadeUp(a, 2, 80) })).Earned, "80% is enough and 79% is not");
            p.Clear(); Is(p.Attempts.Count == 0 && !Star(p).Earned && p.ToText() == new Progress().ToText(), "clear");
            var e = Work(a, 9, _ => 1); var first = p.Add(e, MasteryDay); Is(first != null && p.Add(e, MasteryDay) == first && p.Attempts.Count == 1, "the same finished item is kept once");
            var open = MasteryItems[a](); open.Start(1); Is(p.Add(open, MasteryDay) == null, "not finished"); var lab = Catalogue.All[0](); lab.Start(1); Is(p.Add(lab, MasteryDay) == null && p.Add(null, MasteryDay) == null, "not Mathematics");
        });
        yield return ("maths: mastery: the items of a mock paper", () =>
        {
            var p = new Progress(); Is(p.NextPaper == 1, "the first paper"); p.Add(Work("exam-finance-tractor", 1, _ => 1), MasteryDay, 1);
            var open = MasteryItems["exam-trig-reduction"](); open.Start(1); Bench.Answer(open.Questions[0]); var a = p.Add(open, MasteryDay, 1);
            Is(a != null && a.Questions.Count(q => q.Tries.Count == 0) == open.Questions.Count - 1 && p.OfPaper(1).Length == 2 && p.NextPaper == 2 && p.OfPaper(0).Length == 0, "two items of one paper");
            Is(p.Weak(99).Length == open.Questions.Count - 1 && p.Weak(1)[0].Mistake == Mistakes.Empty, "empty answers"); Is(p.Star(MathsTopic.Finance).Good == 1, "a paper counts for the star"); Plain(p, "paper"); Is(Progress.FromText(p.ToText()).OfPaper(1).Length == 2, "read again");
        });
        for (int part = 0; part < 4; part++)
        {
            int k = part;
            yield return ($"maths: mastery: learners who are always wrong, or right at the second try, part {k + 1}", () =>
            {
                var ids = MasteryItems.Keys.Where((_, i) => i % 4 == k).ToArray(); int lost = 0, listed = 0;
                foreach (var id in ids) foreach (int how in new[] { 0, 2 })
                {
                    var p = Did((id, 3 + k, _ => how)); var a = p.Attempts[0]; var weak = p.Weak(99); Plain(p, $"{id}, {(how == 0 ? "always wrong" : "second try")}");
                    foreach (var q in a.Questions) { Is(q.Lost > 0 == weak.Any(w => w.Concept == q.Concept), $"{id}: {q.Concept}"); Is(q.Lost > 0 || q.Mistake == "", "no mistake"); lost += q.Lost; }
                    listed += weak.Length; foreach (var w in weak) Is(w.Open == w.Activity && w.Activity == Teaches.Activity(id, w.Concept) && w.Problem != id | Teaches.Problems(w.Activity).Length == 1, $"{id}: {w.Concept} opens {w.Open}, then {w.Problem}");
                    if (how == 0 && a.IsProblem) Is(a.Percent < 40 && p.Star(a.Topic).Good == 0 && p.Star(a.Topic).Say == "Two problems with 80% or more earn the star.", id + $": {a.Percent}%");
                }
                Is(lost > 500 && listed > 200, $"{lost} marks and {listed} concepts");
            });
        }
        yield return ("maths: mastery: a learner who is weak in one topic", () =>
        {
            var p = new Progress(); foreach (var topic in MasteryTopics) for (int i = 0; i < 2; i++) p.Add(Work(ProblemsOf(topic)[i], 4, _ => topic == MathsTopic.Euclid ? 0 : 1), MasteryDay);
            Is(p.Stars().Count(s => s.Earned) == 9 && !p.Star(MathsTopic.Euclid).Earned, "nine stars"); var weak = p.Weak();
            Is(weak.Length == 5 && weak.All(w => w.Topic == MathsTopic.Euclid), "only Euclid"); Is(weak.Zip(weak.Skip(1), (x, y) => x.Weight >= y.Weight).All(x => x), "the weakest first"); Plain(p, "weak in Euclid");
            string text = p.Report(new DateTime(2026, 12, 7)); Is(text.Contains("7 December 2026") && text.Contains("9 of 10") && weak.All(w => text.Contains(w.OpenTitle)), text);
        });
        yield return ("maths: mastery: a learner who improves", () =>
        {
            string bad = "Straight-line depreciation", id = "exam-finance-tractor"; bool Lists(Progress x) => x.Weak(99).Any(w => w.Concept == bad);
            var p = Did((id, 1, q => q.Concept == bad ? 0 : 1)); var one = p.Weak().Single(); Is(one.Concept == bad && one.Activity == "taxi-loses-value" && one.Open == one.Activity && one.Problem != id && one.Problem != "", one.Say);
            p.Add(Work("taxi-loses-value", 1, _ => 1), MasteryDay); one = p.Weak().Single(); Is(one.Concept == bad && one.Open == one.Problem && one.Say.StartsWith("You did the activity."), "after the activity comes a problem: " + one.Say);
            var other = Did((id, 1, q => q.Concept == bad ? 0 : 1), (id, 2, _ => 1)); Is(!Lists(other), "right with new numbers");
            Is(Lists(Did((id, 1, q => q.Concept == bad ? 0 : 1), (id, 2, q => q.Concept == bad ? 0 : 1))), "wrong again"); Is(!Lists(Did((id, 1, q => q.Concept == bad ? 0 : 1), (id, 2, q => q.Concept == bad ? 0 : 1), (id, 3, _ => 1))), "right at last");
            var twice = Did((id, 1, q => q.Concept == bad ? 0 : 1), (id, 2, q => q.Concept == bad ? 2 : 1)); Is(twice.Weak(99).Sum(w => w.Lost) == twice.Attempts[1].Questions.Sum(q => q.Lost), "right at the second try leaves only what it lost");
            // Another problem on the same activity repairs a concept whose name only the first one has.
            string cubic = "The equation of a cubic from its intercepts"; var c = Did(("exam-calculus-find-cubic", 1, q => q.Concept == cubic ? 0 : 1)); Is(c.Weak().Single().Activity == "cubic-coaster", "cubic"); c.Add(Work("exam-calculus-cubic-graph", 1, _ => 1), MasteryDay); Is(c.Weak().Length == 0, "repaired by another problem");
            // The newest mistakes weigh more: the same marks lost later stand higher.
            var fresh = Made(new[] { MadeUp("exam-finance-two-banks", 1, 40) }.Concat(Enumerable.Range(1, 6).Select(i => MadeUp("exam-calculus-motion", i, 100, MathsTopic.Calculus))).Concat(new[] { MadeUp("exam-finance-tractor", 1, 50) })).Weak(); Is(fresh.Length == 2 && fresh[0].Lost == 50 && fresh[1].Lost == 60, "newest first");
        });
        yield return ("maths: mastery: 200 histories are saved and read again", () =>
        {
            var r = new Random(12); var ids = MasteryItems.Keys.ToArray(); var done = Enumerable.Range(0, 60).Select(i => { double skill = r.NextDouble(); return Work(ids[r.Next(ids.Length)], 1 + r.Next(3), _ => r.NextDouble() < skill ? 1 : r.Next(3)); }).ToArray();
            for (int n = 0; n < 200; n++)
            {
                var p = new Progress(); int many = r.Next(0, 25); for (int i = 0; i < many; i++) p.Add(done[r.Next(done.Length)], MasteryDay.AddDays(i), r.Next(4) == 0 ? p.NextPaper : 0);
                string text = p.ToText(); var q = Progress.FromText(text);
                Is(q.ReadInFull && q.ToText() == text && q.Attempts.Count == p.Attempts.Count, "the same text"); Is(q.Report(MasteryDay) == p.Report(MasteryDay) && q.Weak(99).Select(w => w.Say + w.Mistake + w.Weight).SequenceEqual(p.Weak(99).Select(w => w.Say + w.Mistake + w.Weight)), "the same report");
                Is(Progress.FromText(text.Replace("\n", "\r\n")).ToText() == text, "other line ends");
            }
            var odd = Work("exam-finance-tractor", 1, _ => 0); odd.Questions[0].Codes[0] = "a\tb\\n\n\r"; var o = new Progress(); o.Add(odd, MasteryDay); Is(Progress.FromText(o.ToText()).Attempts[0].Questions[0].Tries[0].code == "a\tb\\n\n\r", "tabs and lines inside a field");
        });
        yield return ("maths: mastery: damaged and newer texts are read as far as possible", () =>
        {
            var p = new Progress(); foreach (var topic in MasteryTopics.Take(6)) p.Add(Work(ProblemsOf(topic)[0], 2, q => q.Marks % 2), MasteryDay); string text = p.ToText(); var r = new Random(5);
            foreach (var t in new[] { null, "", "  \n " }) Is(Progress.FromText(t).Attempts.Count == 0 && Progress.FromText(t).ReadInFull, "an empty text");
            foreach (var t in new[] { "null", "{\"a\":1}", "\0\0", "A", "Q\t1", "T", "E", "A\t\t\t\t\t\t\t", "SKYLearnIQ progress 1", "SKYLearnIQ progress x\nA\n\\" }) { var d = Progress.FromText(t); Is(!d.ReadInFull && d.Attempts.Count == 0, "damaged: " + t); d.Report(MasteryDay); }
            for (int n = 0; n < 400; n++)
            {
                var c = text.ToCharArray().ToList(); for (int i = r.Next(1, 12); i > 0; i--) { int at = r.Next(c.Count); switch (r.Next(4)) { case 0: c[at] = (char)r.Next(0x3000); break; case 1: c.RemoveAt(at); break; case 2: c.Insert(at, "\t\n\\`9-"[r.Next(6)]); break; default: if (r.Next(6) == 0) c.RemoveRange(at, c.Count - at); break; } if (c.Count == 0) break; }
                var d = Progress.FromText(new string(c.ToArray())); if (n % 4 == 0) { d.Report(MasteryDay); d.Stars(); d.Weak(99); } var again = Progress.FromText(d.ToText()); Is(again.ReadInFull && again.ToText() == d.ToText(), "what is kept can be saved again");
            }
            // One damaged attempt leaves the others alone.
            var lines = text.Split('\n').ToList(); int third = lines.Select((l, i) => (l, i)).Where(x => x.l.StartsWith("A\t")).Skip(2).First().i; lines[third] = "A\t???"; var some = Progress.FromText(string.Join("\n", lines)); Is(some.Attempts.Count == 5 && !some.ReadInFull, "five of six");
            var cut = Progress.FromText(text.Substring(0, text.Length / 2)); Is(cut.Attempts.Count >= 2 && !cut.ReadInFull, "cut in half");
            // A newer version: another number, more fields, and lines that this version doesn't know.
            var newer = Progress.FromText(string.Join("\n", text.Replace("progress 1", "progress 2").Split('\n').Select(l => l.StartsWith("A\t") ? l + "\tnew\nZ\tnew" : l.StartsWith("Q\t") ? l + "\t7" : l))); Is(!newer.ReadInFull && newer.ToText() == text, "a newer version");
            // An item that the lab doesn't have any more keeps its star, and gives no weak concept.
            var old = Made(new[] { MadeUp("exam-finance-gone", 1, 90), MadeUp("exam-finance-gone", 2, 85) }); Is(old.Star(MathsTopic.Finance).Earned && old.Weak().Length == 0, "an old item");
        });
        yield return ("maths: mastery: the size limit keeps the newest attempts and the stars", () =>
        {
            var first = new[] { MadeUp("exam-finance-tractor", 1, 85), MadeUp("exam-finance-tractor", 2, 30), MadeUp("exam-finance-home-loan", 3, 95), MadeUp("exam-finance-home-loan", 4, 100) };
            var p = Made(first.Concat(Enumerable.Range(0, 600).Select(i => MadeUp("exam-calculus-motion", i, i % 60, MathsTopic.Calculus))));
            Is(p.Attempts.Count == Progress.Most && p.Star(MathsTopic.Finance).Earned && p.Star(MathsTopic.Finance).Tried == 2 && p.Attempts[^1].Seed == 599 && p.Attempts[2].Seed == 402, "two for the star and 198 new ones");
            var big = MasteryItems.Keys.OrderByDescending(id => id.StartsWith("exam-")).Take(20).Select(id => Work(id, 1, _ => 0)).ToArray(); for (int i = 0; i < 300; i++) p.Add(big[i % 20], MasteryDay.AddDays(i));
            Is(p.Attempts.Count == Progress.Most && p.Star(MathsTopic.Finance).Earned, "still a star"); int size = System.Text.Encoding.UTF8.GetByteCount(p.ToText()); Is(size < 600000, $"{size} bytes"); Is(p.Attempts.Skip(2).All(a => a.Day >= MasteryDay.AddDays(102)), "the newest");
        });
    }

    static string Root()
    {
        var folder = new DirectoryInfo(Environment.GetEnvironmentVariable("SKYLEARN_ROOT") ?? AppContext.BaseDirectory);
        while (folder != null && !File.Exists(Path.Combine(folder.FullName, "docs", "atp-coverage-maths.md"))) folder = folder.Parent;
        return folder?.FullName ?? throw new Exception("docs/atp-coverage-maths.md was not found");
    }
}
