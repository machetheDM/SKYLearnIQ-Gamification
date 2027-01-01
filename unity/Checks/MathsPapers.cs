// Tests of the mock papers: which questions they ask, that nothing is given away before the paper is handed in, the marking, and the saved text.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Quest.Lab;

public static partial class LabTests
{
    static string PaperSketch(Question q) { q.Solve(); q.CheckDrawing(); return q.Drawing; }
    /// <summary>A text that is read, and is wrong.</summary>
    static string PaperWrongText(Question q, int n)
    {
        var slips = q.Slips.Where(s => s.Typed != null).Select(s => s.Typed()).Where(t => q.Reply.Judge(t).Is == Judged.Wrong).ToArray(); if (slips.Length > 0) return slips[n % slips.Length];
        return new[] { "98765", "x = 98765", "(98765 ; 4321)", "y = 98765x + 4", "98765x^7", "x > 98765", "x = 7,77° + k*11°", "98765p^9 + 98765", "98765k", "98765h", "98765 ; 4", "y = 98765 + 4x", "98765 : 4" }.FirstOrDefault(t => q.Reply.Judge(t).Is == Judged.Wrong) ?? "98765";
    }
    /// <summary>A wrong answer. It works on a sealed question and on an open one.</summary>
    static void PaperWrong(Question q, int n = 0)
    {
        if (q.Reply != null) q.Type(PaperWrongText(q, n)); else if (q.Steps != null) q.Place(q.Steps.Model.Reverse());
        else if (q.Gaps != null) q.Fill(q.Gaps.All.Select(g => (g.Right + 1 + n % Math.Max(1, g.Options.Length - 1)) % g.Options.Length));
        else if (q.Check != null) q.CheckDrawing(); else if (q.IsMany) q.Choose(new[] { Enumerable.Range(0, q.Options.Length).First(i => !q.Rights.Contains(i)) }); else q.Pick((q.Right + 1 + n % (q.Options.Length - 1)) % q.Options.Length);
    }
    /// <summary>Everything that the scene of a problem says at this moment.</summary>
    static string PaperScene(Experiment e) => string.Join("\n", new[] { e.Message, e.Formula?.Invoke() ?? "" }.Concat(e.Scene.Signs.Where(s => s.Visible).Select(s => s.Text)).Concat(e.Readings.Select(r => r.Name + ": " + r.Value())).Concat(e.Controls.Where(c => c.Visible()).Select(c => c.Label + (c is LabSlider s ? s.Text : c is LabButton b ? b.Caption : ""))));
    static IEnumerable<string> PaperTexts(Question q) => new[] { q.Ask, q.Why }.Concat(q.Options).Concat(q.Slips.Select(s => s.Help)).Concat(q.Working()).Concat(q.Steps?.Shown ?? new string[0]).Concat(q.Gaps == null ? new string[0] : q.Gaps.Rows.Concat(q.Gaps.All.SelectMany(g => g.Options.Append(g.Help))));
    static readonly Regex PaperNumber = new Regex(@"(?<![\d,.])1(\.\d)+(?!\d)");
    /// <summary>The numbers of questions in the prose of a text.</summary>
    static IEnumerable<string> PaperNames(string text) => text.Split('`').Where((_, i) => i % 2 == 0).SelectMany(t => PaperNumber.Matches(t).Cast<Match>().Select(m => m.Value.Substring(2)));
    static HashSet<int> PaperNeeds(Plan p, int q) { var all = new HashSet<int>(); void Add(int i) { foreach (int n in p.Questions[i].Needs) if (all.Add(n)) Add(n); } Add(q); return all; }
    static PaperPart PaperWhole(Plan p, int number, int seed) => MockPaper.Part(number, p.Id, seed, p.Questions.Where(q => !q.Never).Select(q => q.Number).ToArray());

    public static IEnumerable<(string, Action)> MathsPapers() => MathsPapers(PaperRules.Grade12).Concat(MathsPapers(PaperRules.Grade8));
    static IEnumerable<(string, Action)> MathsPapers(PaperRules rules)
    {
        string name = rules.Grade == 12 ? "maths: papers" : "maths: grade 8 papers"; bool twelve = rules.Grade == 12; int whole = rules.Marks;
        for (int k = 0; k < 3; k++)
        {
            int part = k;
            yield return ($"{name}: a question that may stand alone needs no other one ({k + 1} of 3)", () =>
            {
                Is(rules.Plans.Select(p => p.Id).OrderBy(x => x).SequenceEqual(Catalogue.All.Select(m => m()).Where(e => e is MathsProblem && e.SchoolGrade == rules.Grade).Select(e => e.Id).OrderBy(x => x)), "one plan for each problem"); var follows = new HashSet<string>();
                foreach (var p in rules.Plans.Where((_, i) => i % 3 == part)) for (int seed = 1; seed <= 7; seed++)
                {
                    var e = Plan.Open(p.Id, seed); string at = p.Id + " " + seed; var numbers = p.Questions.Select(q => q.Number).ToList();
                    Is(e.Questions.Select(q => $"{q.Number}:{q.Marks}:{q.Level}").SequenceEqual(p.Questions.Select(q => $"1.{q.Number}:{q.Marks}:{q.Level}")), at + ": the plan has other questions, marks or levels");
                    for (int i = 0; i < p.Questions.Length; i++)
                    {
                        var needs = PaperNeeds(p, i); var q = e.Questions[i]; Is(needs.All(n => n != i || p.Questions[i].Needs.Length > 0), at);
                        foreach (string n in PaperTexts(q).SelectMany(PaperNames)) { int j = numbers.IndexOf(n); Is(j == i || j >= 0 && needs.Contains(j), $"{at}: 1.{p.Questions[i].Number} names 1.{n}, so it needs it"); }
                        if (Regex.IsMatch(q.Ask, @"\b[Hh]ence\b(?!, or otherwise)|\b(use|from|to|at|with|trust|see) your (two )?(answer|equation|value|graph|price|rate|drawing|work)s?\b|\byour (two equations|prediction)\b", RegexOptions.IgnoreCase) && i > 0) Is(needs.Count > 0, $"{at}: 1.{p.Questions[i].Number} goes on from an earlier question");
                    }
                    foreach (string n in e.Problem.Concat(e.Controls.Select(c => c.Label)).Concat(e.Controls.OfType<LabChoice>().SelectMany(c => c.Options)).SelectMany(PaperNames))
                        Is(p.Questions.Any(q => q.Always && (q.Number == n || q.Number.StartsWith(n + "."))), $"{at}: the problem or a control names 1.{n}, so a paper always asks it");
                    // the marking follows a wrong answer to an earlier question
                    for (int a = 0; a < e.Questions.Count; a++)
                    {
                        var x = Plan.Open(p.Id, seed); if (x.Questions[a].Reply == null) continue;
                        for (int i = 0; i < x.Questions.Count; i++) { var q = x.Questions[i]; if (i == a) for (int n = 0; n < 3; n++) PaperWrong(q, seed); else if (i > a && q.Follow?.Invoke() != null) if (!PaperNeeds(p, i).Contains(a)) follows.Add($"{p.Id}: the marking of 1.{p.Questions[i].Number} follows 1.{p.Questions[a].Number}"); }
                    }
                }
                Is(follows.Count == 0, string.Join("; ", follows));
            });
        }
        foreach (int kind in new[] { 1, 2 })
        {
            yield return ($"{name}: 100 times Paper {kind} have the marks, topics and levels of the guidelines", () =>
            {
                var seen = new HashSet<string>(); string[] last = null; var order = rules.Topics[kind - 1].Select(t => t.topic).ToArray(); var marksOf = twelve ? kind == 1 ? new[] { 25, 25, 35, 15, 35, 15 } : new[] { 20, 40, 50, 40 } : kind == 1 ? new[] { 27, 33 } : new[] { 13, 27, 20 };
                if (twelve) Is(order.SequenceEqual(kind == 1 ? MathsTopic.Paper1 : MathsTopic.Paper2), "the topics of the guidelines");
                for (int seed = 1; seed <= 100; seed++)
                {
                    var chosen = PaperPlan.Choose(kind, new Random(unchecked(seed * 31 + kind)), rules); string at = $"Paper {kind}, seed {seed}"; var parts = chosen.Select(c => (plan: rules.Plans.First(p => p.Id == c.id), c.numbers)).ToArray();
                    var asked = parts.SelectMany(x => x.plan.Questions.Where(q => x.numbers.Contains(q.Number)).Select(q => (Topic: rules.Part(x.plan.Topic), q))).ToArray();
                    Is(asked.Sum(x => x.q.Marks) == whole, $"{at}: {asked.Sum(x => x.q.Marks)} marks"); Is(parts.Select(x => rules.Part(x.plan.Topic)).Distinct().SequenceEqual(order), at + ": the order of the topics"); Is(chosen.Select(c => c.id).Distinct().Count() == chosen.Length, at + ": the same problem twice");
                    for (int t = 0; t < order.Length; t++) Is(Math.Abs(asked.Where(x => x.Topic == order[t]).Sum(x => x.q.Marks) - marksOf[t]) <= 3, $"{at}: {order[t]} has {asked.Where(x => x.Topic == order[t]).Sum(x => x.q.Marks)} marks");
                    var aim = twelve ? new[] { 30, 52.5, 45, 22.5 } : new[] { 15.0, 27, 12, 6 }; for (int l = 1; l <= 4; l++) { int m = asked.Where(x => x.q.Level == l).Sum(x => x.q.Marks); Is(Math.Abs(m - aim[l - 1]) * 10 <= rules.LevelTolerance[l - 1], $"{at}: level {l} has {m} marks"); }
                    foreach (var t in rules.Topics[kind - 1])
                    {
                        // Each kind of problem has its place: a line and a set of data in Statistics, lines and circles in Analytical geometry, and so on.
                        var mine = parts.Where(x => rules.Part(x.plan.Topic) == t.topic).Select(x => x.plan).ToArray(); Is(mine.Length == t.kinds.Length, $"{at}: {mine.Length} problems for {t.topic}");
                        foreach (var g in t.kinds.GroupBy(k => k)) Is(mine.Count(p => PaperPlan.Kind(t.topic, t.kinds, g.Key, rules).Contains(p)) == g.Count(), $"{at}: {t.topic} has no problem of the kind '{g.Key}'");
                    }
                    if (Environment.GetEnvironmentVariable("PAPERS") != null) Console.WriteLine($"PAPER{kind} {string.Join(" ", asked.GroupBy(x => x.q.Level).OrderBy(g => g.Key).Select(g => g.Sum(x => x.q.Marks)))} | {string.Join(" ", chosen.Select(c => c.id + ":" + c.numbers.Length))}");
                    foreach (var (plan, numbers) in parts)
                    {
                        Is(numbers.Length >= (twelve ? 3 : 2) && plan.Questions.Where(q => numbers.Contains(q.Number)).Sum(q => q.Marks) >= rules.Least, $"{at}: too little is left of {plan.Id}");
                        for (int i = 0; i < plan.Questions.Length; i++)
                        {
                            var q = plan.Questions[i]; bool on = numbers.Contains(q.Number); Is(!(on && q.Never) && !(q.Always && !on), $"{at}: {plan.Id} 1.{q.Number}");
                            if (on) foreach (int n in PaperNeeds(plan, i)) Is(numbers.Contains(plan.Questions[n].Number), $"{at}: {plan.Id} asks 1.{q.Number} without 1.{plan.Questions[n].Number}");
                        }
                    }
                    if (kind == 2 && twelve) { int proofs = asked.Where(x => x.q.Bookwork).Sum(x => x.q.Marks); Is(proofs <= 12 && asked.Any(x => x.q.Bookwork && x.Topic == MathsTopic.Euclid), $"{at}: {proofs} marks of bookwork"); }
                    seen.Add(string.Join(" ", chosen.Select(c => c.id))); var ids = chosen.Select(c => c.id).ToArray(); if (last != null) Is(!twelve || ids.Intersect(last).Count() <= ids.Length - 2, at + ": almost the same problems as the paper before"); last = ids;
                }
                foreach (var t in rules.Topics[kind - 1]) foreach (string k in t.kinds.Where(k => k != "")) Is(PaperPlan.Kind(t.topic, t.kinds, k, rules).Length == k.Split(' ').Length, $"a name in '{k}' has no problem");
                Is(seen.Count >= (twelve ? 97 : 10), $"only {seen.Count} different papers"); Is(parts100(kind, rules) >= 9 * rules.Plans.Count(p => MathsTopic.PaperOf(p.Topic) == kind) / 10, "most problems are used");
            });
            yield return ($"{name}: a whole Paper {kind}: all right gives {whole}, nothing gives 0, and the numbers are right", () =>
            {
                for (int seed = 1; seed <= 6; seed++)
                {
                    var p = MockPaper.Make(kind, seed, rules.Grade); string at = $"Paper {kind}, seed {seed}"; Is(p.Total == whole && p.Number == kind && !p.Done && p.Clock == (twelve ? "3:00:00" : "1:30:00"), at);
                    Is(p.Parts.Select(x => x.Problem.Id).SequenceEqual(PaperPlan.Choose(kind, new Random(seed * 31 + kind), rules).Select(c => c.id)), at + ": the same seed gives the same paper");
                    for (int n = 0; n < p.Parts.Length; n++)
                    {
                        var part = p.Parts[n]; Is(part.Number == n + 1 && part.Questions.All(q => Regex.IsMatch(q.Number, $@"^{n + 1}(\.\d)+$")) && part.Questions[0].Number.StartsWith(n + 1 + ".1") && part.Questions.Select(q => q.Number).Distinct().Count() == part.Questions.Count, $"{at}: {string.Join(" ", part.Questions.Select(q => q.Number))}");
                        foreach (string t in part.Problem.Paragraphs.Concat(part.Questions.SelectMany(q => new[] { q.Ask }.Concat(q.Options)))) { Is(!t.Contains("not in this paper"), $"{at}: {t}"); MathsText(at, t); }
                    }
                    Is(p.Answered == 0, at + ": no answers yet");
                    if (seed % 2 == 1) { foreach (var q in p.Questions) Bench.Answer(q); Is(p.Answered == p.Questions.Count(), $"{at}: {string.Join(" ", p.Questions.Where(q => !q.Answered).Select(q => q.Number + q.Concept))} is not kept"); }
                    p.HandIn(); Is(p.Got == (seed % 2 == 1 ? whole : 0) && p.Done, $"{at}: {p.Got} marks. " + string.Join(" ", p.Questions.Where(q => q.Got != q.Marks).Take(5).Select(q => $"{q.Number} {q.Concept}: {string.Join(",", q.Codes)} {q.Feedback}")));
                    Is(p.Questions.All(q => q.Closed && !q.Sealed && q.Feedback != "" && (seed % 2 == 1 || q.Codes.Count == 0)), at + ": every question is closed, and an empty one has no mistake code");
                    Is(p.Topics.Sum(t => t.marks) == whole && p.Levels.Sum(l => l.marks) == whole && p.Topics.Sum(t => t.got) == p.Got && p.Levels.Sum(l => l.got) == p.Got, at + ": the sums");
                    foreach (var part in p.Parts) { Is(!part.Problem.Sealed && part.All.All(q => q.Closed), at); 
                        // Why and the help of a slip get their new numbers when they are shown. The other texts have them already, and a second time would be wrong.
                        foreach (var q in part.Questions) { var raw = q.Slips.Select(s => s.Help).Append(q.Why).ToArray(); foreach (string t in PaperTexts(q).Except(raw).Concat(raw.Select(part.Problem.Numbered))) Is(!t.Contains("not in this paper"), $"{at}: the memo names a question that is left out: {t}"); }
                     }
                    foreach (string t in p.Questions.Select(q => q.Feedback)) { Is(!t.Contains("not in this paper"), $"{at}: {t}"); MathsText(at, t); }
                }
            });
        }
        for (int k = 0; k < 3; k++)
        {
            int part = k;
            yield return ($"{name}: a sealed problem gives nothing away, and is marked right ({k + 1} of 3)", () =>
            {
                foreach (var plan in rules.Plans.Where((_, i) => i % 3 == part)) for (int seed = 5; seed <= 6; seed++)
                {
                    var p = PaperWhole(plan, 7, seed); var free = PaperWhole(plan, 7, seed); var e = p.Problem; string at = $"{plan.Id} {seed}"; var random = new Random(seed); Is(free.Problem.Sealed && e.Message == "", at);
                    // the same moves, with and without the right answers: the scene must say the same
                    var moves = e.Controls.Where(c => !p.Questions.Any(q => q.Check != null && q.Uses.Contains(c.Id))).Select(c => c.Id).ToArray();
                    foreach (var q in p.Questions.Where(q => q.Check == null)) Bench.Answer(q);
                    for (int turn = 0; turn < 14; turn++)
                    {
                        if (turn > 0 && moves.Length > 0)
                        {
                            string id = moves[random.Next(moves.Length)]; double to = random.NextDouble();
                            foreach (var x in new[] { e, free.Problem }) { var c = x.Controls.First(o => o.Id == id); if (!c.Visible() || !c.Enabled()) continue; if (c is LabSlider s) s.Set(s.Min + to * (s.Max - s.Min)); else if (c is LabChoice h) h.Set((int)(to * h.Options.Length)); else if (c is LabButton b) b.Press(); }
                        }
                        for (int i = 0; i < 3; i++) { e.Step(0.05); free.Problem.Step(0.05); }
                        string mine = PaperScene(e), other = PaperScene(free.Problem); Is(mine == other, $"{at}: the scene shows that there is an answer:\n{mine}\n---\n{other}"); Is(e.Message == "", at + ": a message");
                        if (turn == 0) foreach (var q in p.Questions) if (q.Reply != null && q.Reply.Model.Length > 7) Is(!mine.Replace(" ", "").Contains(q.Reply.Model.Replace(" ", "")), $"{at}: the scene gives the answer {q.Reply.Model} away");
                    }
                    foreach (var q in p.Questions)
                    {
                        Is(q.Sealed && !q.Closed && q.Got == 0 && q.Codes.Count == 0 && q.Feedback == "" && q.Show == null && q.Prove == null && q.Working().Length == 0 && q.CanRead && q.Tries == 1 && !q.Missed, $"{at}: {q.Number} says something");
                        Is(q.Gaps == null || q.Gaps.Marks.All(m => m == 0), at + ": a gap is marked");
                        // change the answer, take it away, and give it again
                        PaperWrong(q, seed); if (q.Check == null) { Is(q.Answered, $"{at}: {q.Number}"); q.Clear(); Is(!q.Answered, $"{at}: {q.Number} is still there"); } if (q.Check != null) { PaperSketch(q); Is(q.Answered, $"{at}: {q.Number} is not drawn"); q.Clear(); q.CheckDrawing(); Is(!q.Answered, $"{at}: {q.Number} is still drawn"); }
                        Bench.Answer(q); Is(q.Feedback == "" && !q.Closed && q.Answered, $"{at}: {q.Number}");
                    }
                    e.Unseal(); foreach (var q in p.All) { if (!p.Questions.Contains(q)) q.KeepModel(); q.Open(); } e.Step(0);
                    Is(p.Got == p.Marks, $"{at}: {p.Got} of {p.Marks}: " + string.Join(" ", p.Questions.Where(q => q.Got < q.Marks).Select(q => $"{q.Number} {string.Join(",", q.Codes)} {q.Feedback}")));
                    foreach (var q in p.Questions) { q.Show?.Invoke(); e.Step(0.02); q.Prove?.Invoke(); e.Step(0.02); foreach (string n in PaperNames(e.Message)) throw new Exception($"{at}: the old number 1.{n} in: {e.Message}"); }
                }
            });
            yield return ($"{name}: right, wrong and follow-through are marked as in a normal try ({k + 1} of 3)", () =>
            {
                int followed = 0;
                foreach (var plan in rules.Plans.Where((_, i) => i % 3 == part)) for (int seed = 1; seed <= 6; seed++)
                {
                    var p = PaperWhole(plan, 2, seed); var normal = Plan.Open(plan.Id, seed); string at = $"{plan.Id} {seed}"; var random = new Random(seed * 13); var typed = new Dictionary<Question, string>();
                    // the learner's answers to a normal problem, one after the other, with the answer that follows from a wrong one
                    for (int i = 0; i < p.All.Length; i++)
                    {
                        var q = normal.Questions[i]; var mine = p.All[i]; bool asked = p.Questions.Contains(mine);
                        if (q.Check != null || !asked) { Bench.Answer(q); if (asked) Bench.Answer(mine); continue; }
                        string follow = q.Reply != null && q.Follow?.Invoke() is Reply f && q.Reply.Judge(f.Model).Is == Judged.Wrong ? f.Model : null;
                        if (follow != null) { q.Type(follow); mine.Type(follow); if (q.Codes.Count == 1 && q.Codes[0] == "follow-through") followed++; }
                        else if (random.Next(2) == 0) { Bench.Answer(q); Bench.Answer(mine); }
                        else if (q.Reply != null) { string t = PaperWrongText(q, seed); q.Type(t); q.Type(t); mine.Type(t); } else { PaperWrong(q, seed); PaperWrong(q, seed); PaperWrong(mine, seed); }
                    }
                    p.Problem.Unseal(); foreach (var q in p.All) { if (!p.Questions.Contains(q)) q.KeepModel(); q.Open(); }
                    for (int i = 0; i < p.All.Length; i++)
                    {
                        var q = normal.Questions[i]; var mine = p.All[i]; if (q.Codes.Count == 0) throw new Exception($"{at} {q.Number} has no answer: {q.Typed}"); string now = $"{at}: 1.{plan.Questions[i].Number} {q.Concept}: {string.Join(",", mine.Codes)} {mine.Got}, and normally {string.Join(",", q.Codes)} {q.Got}"; Is(mine.Codes.Count == 1 && mine.Codes[0] == q.Codes[0] && mine.Helps.Count == 1, now);
                        Is(mine.Codes[0] != "not-marked" && mine.Codes[0] != "unreadable" && (mine.Codes[0] == "correct" || mine.Codes[0] == "follow-through" ? mine.Got == mine.Marks : mine.Got < mine.Marks), now);
                        if (q.Codes.Count > 1 && q.Gaps == null) Is(mine.Got == q.Got, now);
                    }
                }
                Is(followed > (twelve ? 20 : 0), $"only {followed} answers follow a wrong one");
            });
        }
        yield return (name + ": a new problem works without a line in the plan", () =>
        {
            foreach (var p in rules.Plans)
            {
                var w = Plan.Whole(p.Id); Is(w.Topic == p.Topic && w.Questions.Select(q => $"{q.Number}:{q.Marks}:{q.Level}").SequenceEqual(p.Questions.Select(q => $"{q.Number}:{q.Marks}:{q.Level}")), p.Id);
                for (int i = 0; i < w.Questions.Length; i++) { var needs = PaperNeeds(w, i); Is(needs.Count == i, p.Id + ": each question needs all those before it"); Is(!p.Questions[i].Always || w.Questions[i].Always || p.Questions.Skip(i).Any(q => q.Always), $"{p.Id} 1.{p.Questions[i].Number} must always be asked"); Is(!p.Questions[i].Never || w.Questions[i].Never, $"{p.Id} 1.{p.Questions[i].Number} can't be answered"); }
            }
        });
        yield return (name + ": a drawing can be made while the paper is sealed", () =>
        {
            // In every drawing question that a paper asks, the learner can see and move a slider for each thing that the right drawing changes.
            foreach (var plan in rules.Plans)
            {
                var p = PaperWhole(plan, 1, 4); var e = p.Problem; foreach (var q in p.Questions.Where(q => q.Check != null))
                {
                    var used = q.Uses.Select(id => e.Controls.FirstOrDefault(c => c.Id == id)).OfType<LabSlider>().ToArray(); var from = used.Select(s => s.Value).ToArray(); q.Solve(); e.Step(0.01);
                    for (int i = 0; i < used.Length; i++) if (used[i].Value != from[i]) Is(used[i].Visible() && used[i].Enabled(), $"{plan.Id} {q.Number}: the slider {used[i].Id} can't be moved in a paper"); q.Clear();
                }
            }
        });
        yield return (name + ": every kind of strange answer is marked, and none stops the paper", () =>
        {
            var odd = new[] { "2x+", "((", "abc", "1/0", "x = = 3", "sqrt(-1)", "∞", "(1 ; ", new string('7', 300), "x < 2 or", "k", "\u0000\ud800~", "y = z", "0", "-0", "x elem R", "no solution" }; int n = 0;
            foreach (var plan in rules.Plans)
            {
                var p = PaperWhole(plan, 1, 3); foreach (var q in p.Questions) if (q.Reply != null) q.Type(odd[n++ % odd.Length]); else if (q.Gaps != null) q.Fill(new[] { q.Gaps.All[0].Right }); else if (q.Steps != null) q.Place(new[] { 0 }); else PaperWrong(q);
                foreach (var q in p.Questions) Is(q.Feedback == "" && (q.CanRead || q.Reply != null), plan.Id);
                p.Problem.Unseal(); foreach (var q in p.All) { if (!p.Questions.Contains(q)) q.KeepModel(); q.Open(); }
                foreach (var q in p.Questions) Is(q.Closed && !q.Codes.Contains("not-marked") && q.Got >= 0 && q.Got <= q.Marks && (q.Gaps == null || q.Gaps.All.Length == 1 || q.Got < q.Marks), $"{plan.Id} {q.Number}: '{q.Typed}' {string.Join(",", q.Codes)} {q.Got}");
            }
            // right, but not in the form that is asked: one mark less
            var form = new Question { Marks = 3, Reply = Reply.Exact("1/2", simplest: true) }; form.Seal(t => t); form.Type("2/4"); Is(form.CanRead && form.Feedback == "", "nothing is said about the form"); form.Open(); Is(form.Got == 2 && form.Codes[0] == "form", $"{form.Got} {form.Codes[0]}");
        });
        yield return (name + ": a drawing counts as it stands, also after another part of the scene was used", () =>
        {
            int drawings = 0;
            foreach (var plan in rules.Plans.Where(p => p.Questions.Any(q => !q.Never)))
            {
                if (Plan.Open(plan.Id, 1).Questions.All(q => q.Check == null)) continue;
                for (int seed = 1; seed <= 5; seed++)
                {
                    var p = PaperWhole(plan, 1, seed); var twin = PaperWhole(plan, 1, seed); var e = p.Problem;
                    foreach (var q in p.Questions.Where(q => q.Check != null))
                    {
                        string at = $"{plan.Id} {seed} {q.Number}"; drawings++; string drawing = PaperSketch(q); Is(q.Answered, at); q.Clear(); q.CheckDrawing(); Is(!q.Answered, at + ": the empty drawing"); Is(PaperDrawing.Write(e, q, drawing), at); q.CheckDrawing(); Is(q.Drawing == drawing, $"{at}: {q.Drawing} is not {drawing}");
                    }
                    foreach (var c in e.Controls.OfType<LabChoice>()) c.Set(c.Options.Length - 1);
                    e.Unseal(); for (int i = 0; i < p.All.Length; i++) { var q = p.All[i]; if (!p.Questions.Contains(q)) q.KeepModel(); else if (q.Check != null) PaperDrawing.Ready(e, q, i, p.All.Length); q.Open(); if (q.Check != null) Is(q.Got == q.Marks || !p.Questions.Contains(q), $"{plan.Id} {seed} {q.Number}: {q.Got} {q.Feedback}"); }
                }
            }
            Is(drawings >= (twelve ? 40 : 15), $"{drawings} drawings");
        });
        foreach (int kind in new[] { 1, 2 }) yield return ($"{name}: stop and carry on gives the same marks, Paper {kind}", () =>
        {
            for (int seed = 11; seed <= 14; seed++)
            {
                var p = MockPaper.Make(kind, seed, rules.Grade); var all = p.Questions.ToArray(); var random = new Random(seed); string at = $"Paper {kind}, seed {seed}";
                void Write(MockPaper to, int from, int until, int with) { var r = new Random(with); var q = to.Questions.ToArray(); for (int i = from; i < until; i++) switch (r.Next(4)) { case 0: PaperWrong(q[i], i); break; case 1: break; default: Bench.Answer(q[i]); break; } }
                Write(p, 0, all.Length / 2, seed); p.Tick(rules.Seconds * 0.37 + 0.4); string text = p.ToText(); Is(!text.Contains("correct"), "no marks in the text"); var again = MockPaper.FromText(text); Is(again != null && again.ToText() == text, at + ": the text changes"); Is(again.Left == Math.Ceiling(p.Left) && !again.Done && again.Answered == p.Answered, at);
                Is(again.Questions.Select(q => q.Number + q.Ask + string.Join("|", q.Options) + q.Typed + q.Picked).SequenceEqual(p.Questions.Select(q => q.Number + q.Ask + string.Join("|", q.Options) + q.Typed + q.Picked)), at + ": another paper");
                Write(p, all.Length / 2, all.Length, seed + 1); Write(again, all.Length / 2, all.Length, seed + 1); p.HandIn(); again.HandIn(); string Marks(MockPaper x) => string.Join(" ", x.Questions.Select(q => $"{q.Got}{string.Join(",", q.Codes)}"));
                Is(Marks(p) == Marks(again) && p.Got > whole / 8 && p.Got < whole - 2, $"{at}: {p.Got} and {again.Got}"); var opened = MockPaper.FromText(p.ToText()); Is(opened != null && opened.Done && Marks(opened) == Marks(p) && opened.Result() == p.Result(), at + ": a marked paper opens again");
            }
        });
        yield return (name + ": a damaged text never crashes", () =>
        {
            var p = MockPaper.Make(1, 5, rules.Grade); foreach (var q in p.Questions) Bench.Answer(q); string good = p.ToText(); Is(MockPaper.FromText(good) != null && MockPaper.FromText(good.Replace("\n", "\r\n")) != null, "the text itself");
            foreach (string bad in new[] { null, "", "x", "\n\n\n", good.Substring(0, good.Length / 2), good.Substring(7), good + "1", good.Replace("paper 1", "paper 2"), good.ToUpperInvariant() }) Is(MockPaper.FromText(bad) == null, "a damaged text was read");
            // damaged lines with the right sum: it may be read or refused, but it must not throw
            string body = good.Substring(0, good.LastIndexOf('\n')); string Sum(string s) { uint h = 2166136261; foreach (char c in s) h = unchecked((h ^ c) * 16777619); return s + "\nend " + h.ToString("x8"); } Is(MockPaper.FromText(Sum(body)) != null, "the sum");
            var random = new Random(4); var lines = body.Split('\n');
            for (int i = 0; i < 60; i++)
            {
                var x = lines.ToArray(); int at = i < 12 ? 1 : random.Next(1, x.Length); string l = x[at]; int cut = random.Next(l.Length);
                x[at] = (i % 5) switch { 0 => l.Substring(0, cut), 1 => l.Remove(cut, 1), 2 => l.Insert(cut, "9"), 3 => l.Insert(cut, " "), _ => l.Substring(0, cut) + "-;,~"[random.Next(4)] + l.Substring(cut + 1) };
                MockPaper.FromText(Sum(string.Join("\n", x)))?.HandIn();
            }
        });
        yield return (name + ": the clock, the result and the learner's progress", () =>
        {
            var p = MockPaper.Make(2, 3, rules.Grade); foreach (var q in p.Questions.Take(9)) Bench.Answer(q); foreach (double odd in new[] { -5, 0, double.NaN }) p.Tick(odd); Is(p.Left == rules.Seconds, "the clock doesn't go back"); p.Tick(1); Is(p.Clock == (twelve ? "2:59:59" : "1:29:59"), p.Clock); p.Tick(rules.Seconds - 1.5); Is(!p.Done && p.Clock == "0:00:01", p.Clock);
            var progress = new Progress(rules.Grade); Is(p.AddTo(progress, MasteryDay) == 0 && progress.Attempts.Count == 0, "nothing is kept before the end"); Is(!p.Result().Contains("marks") && p.Result().Contains(MockPaper.Notice), p.Result());
            p.Tick(3); Is(p.Done && p.TimeUp && p.Left == 0 && p.Got > 0 && p.Got == p.Questions.Take(9).Sum(q => q.Marks), $"{p.Got}"); int got = p.Got; p.HandIn(); p.Tick(5); p.Questions.Last().Type("3"); p.Questions.Last().Clear(); Is(p.Got == got, "a marked paper doesn't change");
            string r = p.Result(); foreach (string word in new[] { MockPaper.Notice, "not a paper of the Department of Basic Education", $"{got} out of {whole}", "They don't say what you will get in the exam", "The time was over" }) Is(r.Contains(word), $"'{word}' is not in: {r}"); Is(!Regex.IsMatch(r, @"\b(pass|fail|guarantee|ready for)\b"), r); foreach (string line in r.Split('\n')) MathsText("the result", line);
            int number = p.AddTo(progress, MasteryDay); Is(number == 1 && p.Kept == 1 && progress.OfPaper(1).Length == p.Parts.Length, "every problem is kept"); Is(progress.OfPaper(1).Sum(a => a.Questions.Sum(q => q.Got)) == got && progress.OfPaper(1).Select(a => a.Seed).SequenceEqual(p.Parts.Select(x => x.Problem.Seed)), "with its marks and its seed");
            var later = MockPaper.FromText(p.ToText()); Is(later.AddTo(progress, MasteryDay) == 1 && progress.Attempts.Count == p.Parts.Length, "it is kept once"); var next = MockPaper.Make(1, 3, rules.Grade); next.HandIn(); Is(next.Got == 0 && next.AddTo(progress, MasteryDay) == 2, "the next paper has the next number"); Is(progress.Weak(99).All(w => w.Mistake != ""), "a mistake in words");
        });
    }
    static int parts100(int kind, PaperRules rules) => Enumerable.Range(1, 100).SelectMany(seed => PaperPlan.Choose(kind, new Random(seed * 31 + kind), rules).Select(c => c.id)).Distinct().Count();
}
