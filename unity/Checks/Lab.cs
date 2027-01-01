// Checks that every experiment must pass. Topic files add their own tests next to this one.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Quest.Lab;

/// <summary>Drives an experiment the way a learner would.</summary>
public class Bench
{
    public readonly Experiment E;
    public Bench(string id, int seed = 1) { E = Catalogue.Open(id, seed); }

    T Find<T>(string id) where T : LabControl => (T)(E.Controls.FirstOrDefault(c => c.Id == id) ?? throw new Exception($"{E.Id} has no control {id}"));
    static void Usable(LabControl c) { if (!c.Visible() || !c.Enabled()) throw new Exception($"{c.Id} can't be used now"); }
    public Bench Set(string id, double v) { var c = Find<LabSlider>(id); Usable(c); c.Set(v); return this; }
    public Bench Pick(string id, string option)
    {
        var c = Find<LabChoice>(id); Usable(c);
        int i = Array.IndexOf(c.Options, option);
        if (i < 0) throw new Exception($"{id} has no option {option}");
        c.Set(i); return this;
    }
    public Bench Press(string id) { var c = Find<LabButton>(id); Usable(c); c.Press(); return this; }
    public Bench Wait(double seconds) { for (double t = 0; t < seconds; t += 0.02) E.Step(0.02); return this; }
    /// <summary>Runs until the condition holds, and fails after a time limit.</summary>
    public Bench Until(Func<bool> done, double limit = 300)
    { for (double t = 0; !done(); t += 0.02) { if (t > limit) throw new Exception($"{E.Id}: still waiting after {limit} s. {E.Message}"); E.Step(0.02); } return this; }
    /// <summary>Records a row and fails if the experiment refuses.</summary>
    public Bench Record() { int n = E.Table.Rows.Count; E.Record(); if (E.Table.Rows.Count != n + 1) throw new Exception($"{E.Id} did not record: {E.Message}"); return this; }
    public string Read(string name) => E.Readings.First(r => r.Name == name).Value();
    public Question Q(string concept) => E.Questions.First(q => q.Concept == concept);
    public static void Answer(Question q) { if (q.Reply != null) q.Type(q.Reply.Model); else if (q.Steps != null) q.Place(q.Steps.Model); else if (q.Gaps != null) q.Fill(q.Gaps.All.Select(g => g.Right)); else if (q.Check != null) { q.Solve(); q.CheckDrawing(); } else if (q.IsNumber) q.Type(q.Answer().ToString("R", System.Globalization.CultureInfo.InvariantCulture)); else if (q.IsMany) q.Choose(q.Rights); else q.Pick(q.Right); }
    /// <summary>Answers every question correctly and returns the marks.</summary>
    public int AnswerAll()
    {
        if (!E.QuestionsOpen) throw new Exception($"{E.Id}: the questions are still closed");
        foreach (var q in E.Questions) { Answer(q); }
        return E.Got;
    }
}

public static partial class LabTests
{
    static void Is(bool ok, string what) { if (!ok) throw new Exception(what); }
    static void Close(double a, double b, double e, string what) => Is(Math.Abs(a - b) <= e, $"{what}: {a} is not within {e} of {b}");

    static void Whole(Experiment e, string when)
    {
        void Fine(V3 v, string what) => Is(!double.IsNaN(v.X + v.Y + v.Z) && v.Length < 2000, $"{e.Id} {when}: {what} is at {v.X}, {v.Y}, {v.Z}");
        void Colour(string c, string what) => Is(c == null || (c.Length == 6 && c.All(Uri.IsHexDigit)), $"{e.Id} {when}: {what} has the colour '{c}'");
        foreach (var p in e.Scene.Props)
        {
            Fine(p.At, p.Id); Fine(p.Turn, p.Id);
            foreach (var x in p.Parts) { Fine(x.Value.Move, p.Id + " " + x.Key); Fine(x.Value.Turn, p.Id + " " + x.Key); Fine(x.Value.Scale, p.Id + " " + x.Key); Colour(x.Value.Colour, p.Id + " " + x.Key); }
            if (p.Liquid != null) { Is(p.Liquid.Volume >= 0 && p.Liquid.Volume <= p.Model.Capacity * 1.001, $"{e.Id} {when}: {p.Id} holds {p.Liquid.Volume} cm³ of {p.Model.Capacity}"); Colour(p.Liquid.Colour, p.Id); }
            Is(p.Tap == "" || e.Controls.Any(c => c.Id == p.Tap), $"{e.Id}: tapping {p.Id} works a control that doesn't exist: {p.Tap}");
        }
        foreach (var s in e.Scene.Shapes) { Is(s.Points.All(v => !double.IsNaN(v) && Math.Abs(v) < 2000), $"{e.Id} {when}: shape {s.Id} has a bad point"); Colour(s.Colour, s.Id); Is(s.Points.Length < 60000, $"{s.Id} is too detailed for a phone"); }
        foreach (var d in e.Scene.AllDots) { Fine(d.At, "a dot"); Colour(d.Colour, "a dot"); }
        Is(e.Scene.AllDots.Count <= 600, $"{e.Id} {when}: {e.Scene.AllDots.Count} dots are too many for a phone");
        foreach (var r in e.Readings) Is(!string.IsNullOrEmpty(r.Value()) && !r.Value().Contains("NaN") && !r.Value().Contains("∞"), $"{e.Id} {when}: {r.Name} reads '{r.Value()}'");
        e.Graph()?.Draw();
        foreach (var h in e.Scene.Handles) Fine(h.At, "the grip " + h.Id);
        foreach (var s in e.Scene.Shapes) Is(s.Tap == "" || e.Controls.Any(c => c.Id == s.Tap), $"{e.Id}: tapping {s.Id} works a control that doesn't exist: {s.Tap}");
        if (e.Subject == "Mathematics") { MathsText(e.Id + " message", e.Message); foreach (var s in e.Scene.Signs) if (s.Visible) MathsText(e.Id + " label", s.Text); foreach (var r in e.Readings) MathsText(e.Id + " " + r.Name, r.Value()); if (e.Formula != null) MathsText(e.Id + " formula", e.Formula()); }
        int size = e.Scene.Shapes.Where(s => s.Visible).Sum(s => s.Triangles.Length / 3); Is(size < 60000, $"{e.Id} {when}: {size} triangles in the shapes are too many for a phone"); Is(e.Scene.Props.Count + e.Scene.Shapes.Count(s => s.Visible) <= (e.Subject == "Mathematics" ? 220 : 400), $"{e.Id} {when}: too many props and shapes");
    }

    /// <summary>On a wide screen and on a phone, no name on a plane covers another one.</summary>
    static void NamesApart(Experiment e, string when)
    {
        if (e.Scene.Planes.Count == 0) return;
        foreach (var (w, h) in new[] { (390.0, 328.0), (680.0, 584.0) }) { e.Scene.View(w, h); e.Step(0.02); foreach (var p in e.Scene.Planes) Is(p.Overlap() < 40, $"{e.Id} {when}: names cover each other on a screen of {w} by {h}: {p.Overlap():0}"); }
    }

    /// <summary>Mathematics in a text is closed, can be laid out, and uses only signs that the fonts have.</summary>
    public static void MathsText(string where, string text)
    {
        if (text == null) return; var parts = Notation.Split(text); Is(parts.Length % 2 == 1, $"{where}: a ` sign is missing in '{text}'"); Is(!text.Contains("NaN") && !text.Contains("Infinity"), $"{where}: '{text}'");
        for (int i = 0; i < parts.Length; i++)
        {
            if (i % 2 == 1) { Is(!parts[i].Contains("<s") && parts[i].Trim() != "", $"{where}: '{text}'"); foreach (var b in Notation.Lay(parts[i])) foreach (var r in b.Runs) foreach (char c in r.Text) Is(Widths.Has(c), $"{where}: the fonts have no {c} in '{text}'"); }
            else { foreach (char c in parts[i]) Is(c == '\n' || Widths.Has(c), $"{where}: the fonts have no {c} in '{text}'"); Is(!System.Text.RegularExpressions.Regex.IsMatch(parts[i], @"\w\^|sqrt\("), $"{where}: put mathematics between ` signs: '{text}'"); }
        }
    }

    static void MathsQuestion(Experiment e, Question q, string at)
    {
        Is(q.Uses.All(u => e.Controls.Any(c => c.Id == u)), at + ": Uses names a control that doesn't exist");
        Is(q.Level >= 1 && q.Level <= 4, at + ": give its Level, 1 to 4");
        foreach (var t in q.Options.Append(q.Ask).Append(q.Why).Concat(q.Working()).Concat(q.Slips.Select(s => s.Help))) MathsText(at, t);
        if (q.Options.Length > 1)
        {
            if (q.IsMany) Is(q.Rights.Length > 0 && q.Rights.All(r => r >= 0 && r < q.Options.Length) && q.Why != "" && q.Slips.All(s => s.Option >= 0 && !q.Rights.Contains(s.Option)), at + ": options, slips and an explanation");
            else Is(q.Right >= 0 && q.Right < q.Options.Length && q.Why != "" && q.Slips.All(s => s.Option >= 0 && s.Option != q.Right), at + ": right option, slips and an explanation");
            Is(q.Options.Distinct().Count() == q.Options.Length, at + ": two options are the same");
        }
        if (q.IsNumber) Is(false, at + ": use Reply.Rounded or Reply.Exact, not Answer, in Mathematics");
        NewerAnswer(e, q, at);
    }

    /// <summary>The rules for typed mathematics, lines in order, gaps and drawings. They hold for every subject.</summary>
    static void NewerAnswer(Experiment e, Question q, string at)
    {
        if (q.Reply != null)
        {
            Is(q.Reply.Judge(q.Reply.Model).Is == Judged.Right, $"{at}: the answer {q.Reply.Model} does not mark itself right: {q.Reply.Judge(q.Reply.Model).Help}");
            foreach (var s in q.Slips) Is(s.Typed != null && q.Reply.Judge(s.Typed()).Is == Judged.Wrong, $"{at}: the slip {s.Code} ({s.Typed?.Invoke()}) should be a wrong answer that can be read");
            Is(q.Working().Length > 0, at + ": show the working"); Is(!q.Ask.Contains(q.Reply.Model) || q.Reply.Model.Length < 4, at + ": the question gives its answer");
            Is(q.Follow?.Invoke() == null, at + ": Follow must be null until the learner has a wrong answer to the earlier question");
        }
        if (q.Steps != null)
        {
            Is(q.Steps.Lines.Length >= 3 && q.Steps.Lines.Length <= 8 && q.Why != "", at + ": 3 to 8 lines, and Why"); foreach (var t in q.Steps.Shown) MathsText(at, t);
            Is(q.Steps.Shown.Distinct().Count() == q.Steps.Shown.Length && (q.Steps.Rank.Length == 0 || q.Steps.Rank.Length == q.Steps.Lines.Length), at + ": the lines are different, with one rank each");
        }
        if (q.Gaps != null)
        {
            Is(q.Gaps.All.Length >= 1 && q.Why != "", at + ": gaps, and Why"); string rows = string.Join("\n", q.Gaps.Rows);
            for (int i = 0; i < q.Gaps.All.Length; i++) { Is(System.Text.RegularExpressions.Regex.Matches(rows, $@"\[{i}\]").Count == 1, $"{at}: [{i}] must be in the rows once"); var g = q.Gaps.All[i]; Is(g.Options.Length >= 2 && g.Options.Distinct().Count() == g.Options.Length, $"{at}: options of gap {i}"); foreach (var t in g.Options.Append(g.Help)) MathsText(at, t); }
            foreach (var r in q.Gaps.Rows) { Is(Gaps.Columns(r).Length == q.Gaps.Heads.Length, $"{at}: the row '{r}' needs {q.Gaps.Heads.Length} columns"); MathsText(at, System.Text.RegularExpressions.Regex.Replace(r, @"\[\d+\]", "")); }
        }
        if (q.Check != null) Is(q.Solve != null && q.Why != "" && q.Check().Is != Judged.Right, at + ": a drawing needs Solve and Why, and must not be right before the learner starts");
    }

    /// <summary>The rules that hold for every experiment.</summary>
    public static void Contract(Func<Experiment> make)
    {
        var e = make(); string id = e.Id;
        foreach (var s in new[] { e.Id, e.Title, e.Topic, e.Aim, e.Model }) Is(!string.IsNullOrWhiteSpace(s), id + ": a description is missing");
        Is(e.Subject == "Physics" || e.Subject == "Chemistry" || e is MathsActivity || e is MathsProblem || e is IGrade9 && Grades.Grade9Topics.Contains((e.Topic, e.Subject)), id + ": subject");
        Is(e.Method.Length >= 2 && e.Method.Length <= 7, id + ": give 2 to 7 steps");
        Is(e.Kind == Kind.Demonstration || e.Kind == Kind.Exam || e.Subject == "Mathematics" || e.Variables.Length >= 3, id + ": an experiment needs its variables");
        for (int seed = 1; seed <= 4; seed++) { var x = make(); x.Start(seed); Whole(x, "at the start"); NamesApart(x, "at the start"); Is(x.Questions.Count >= 3, id + ": ask at least 3 questions"); }

        // Use every control at both ends, in a fixed random order, and make sure nothing breaks.
        e = make(); e.Start(2); var random = new Random(3);
        for (int turn = 0; turn < 160; turn++)
        {
            var usable = e.Controls.Where(c => c.Visible() && c.Enabled()).ToList();
            if (usable.Count > 0)
            {
                var c = usable[random.Next(usable.Count)];
                if (c is LabSlider s) { s.Set(random.Next(3) switch { 0 => s.Min, 1 => s.Max, _ => s.Min + random.NextDouble() * (s.Max - s.Min) }); Is(!string.IsNullOrEmpty(s.Text), s.Id); }
                else if (c is LabChoice h) h.Set(random.Next(h.Options.Length));
                else if (c is LabButton b) { Is(!string.IsNullOrEmpty(b.Caption), b.Id); b.Press(); }
            }
            foreach (var h in e.Scene.Handles.ToArray())
            {   // drag every grip to a random place near it, as a careless finger would
                if (random.Next(3) > 0 || !h.Visible || !h.Enabled()) continue; var eye = h.At - h.Face * -20; double near = e.Scene.SeenWide;
                e.Scene.Drag(h.Id, eye, h.At + V3.Cross(h.Face, new V3(0.6, 0.6, 0.6)) * ((random.NextDouble() - 0.5) * near) + V3.Cross(h.Face, new V3(0.7, -0.7, 0.1)) * ((random.NextDouble() - 0.5) * near) - eye);
            }
            for (int i = 0; i < 12; i++) e.Step(0.05);
            Whole(e, $"after {turn} actions");
            if (turn % 9 == 0) { e.Record(); if (e.Table.Rows.Count == e.Table.MaxRows) e.DeleteRow(0); }
        }

        // Every question can be answered, and gives sensible help.
        for (int seed = 1; seed <= 4; seed++)
        {
            e = make(); e.Start(seed);
            foreach (var q in e.Questions)
            {
                string at = $"{id}, question '{q.Concept}'";
                Is(q.Marks >= 1 && q.Concept != "" && q.Ask != "", at);
                Is((q.IsNumber ? 1 : 0) + (q.Options.Length > 1 ? 1 : 0) + (q.Reply != null ? 1 : 0) + (q.Steps != null ? 1 : 0) + (q.Gaps != null ? 1 : 0) + (q.Check != null ? 1 : 0) == 1, at + ": give one kind of answer: Answer, Options, Reply, Steps, Gaps or Check");
                if (e.Subject == "Mathematics") MathsQuestion(e, q, at);
                else if (q.Reply != null || q.Steps != null || q.Gaps != null || q.Check != null) { NewerAnswer(e, q, at); Is(q.Uses.All(u => e.Controls.Any(c => c.Id == u)), at + ": Uses names a control that doesn't exist"); }
                else if (q.IsNumber)
                {
                    double a = q.Answer(); Is(!double.IsNaN(a) && !double.IsInfinity(a), at + ": the answer is " + a);
                    foreach (var s in q.Slips) Is(s.Value != null && Math.Abs(s.Value() - a) > Math.Max(Math.Abs(a) * q.Within, q.WithinAmount) * 0.999 || e.Table.Rows.Count == 0, $"{at}: the slip {s.Code} is the same as the answer");
                    Is(q.Working().Length > 0, at + ": show the working");
                }
                else if (q.IsMany) Is(q.Rights.Length > 0 && q.Rights.All(r => r >= 0 && r < q.Options.Length) && q.Why != "" && q.Slips.All(s => s.Option >= 0 && !q.Rights.Contains(s.Option)), at + ": options, slips and an explanation");
                else { Is(q.Right >= 0 && q.Right < q.Options.Length && q.Why != "", at + ": explain why"); Is(q.Slips.All(s => s.Option >= 0 && s.Option != q.Right), at + ": slips"); }
                Is(q.Slips.All(s => s.Code != "" && s.Help != ""), at + ": slips need a code and help");
                Bench.Answer(q);
                Is(q.Got == q.Marks, at + ": the right answer did not get full marks");
                Is(q.Feedback != "", at + ": a right answer needs feedback, or the screens show no marks");
            }
            Is(e.Percent == 100, id + ": all right should be 100%");
        }
        if (e is ExamProblem) ExamContract(make);
    }

    /// <summary>The extra rules for an exam problem.</summary>
    static void ExamContract(Func<Experiment> make)
    {
        for (int seed = 1; seed <= 4; seed++)
        {
            var e = (ExamProblem)make(); e.Start(seed); string id = e.Id;
            Is(id.StartsWith("exam-"), id + ": start the id with exam-");
            Is(!e.HasTable || e.Subject == "Mathematics", id + ": an exam problem has no table"); foreach (var p in e.Problem) if (e.Subject == "Mathematics") MathsText(id + " problem", p);
            Is(e.Problem.Length >= 1 && e.Problem.All(p => p != "" && p.Length < 600) && !string.Concat(e.Problem).Contains("NaN"), id + ": the problem's words");
            Is(e.PastPapers.Length >= 1 && e.PastPapers.All(p => System.Text.RegularExpressions.Regex.IsMatch(p, @"^NSC (November|May/June|February/March) 20\d\d P[12], question \d+(\.\d+)*( and \d+(\.\d+)*)?$")), id + ": write past papers as NSC November 2024 P1, question 3");
            Is(e.Questions.Count >= 4 && e.Total >= 8 && e.Total <= 24, $"{id}: {e.Questions.Count} questions for {e.Total} marks");
            Is(e.Questions.All(q => System.Text.RegularExpressions.Regex.IsMatch(q.Number, @"^1(\.\d+)+$")) && e.Questions.Select(q => q.Number).Distinct().Count() == e.Questions.Count, id + ": number the questions 1.1, 1.2, 1.2.1");
            Is(e.Questions.Count(q => q.Show != null) * 2 >= e.Questions.Count, id + ": at least half of the questions need Show");
            Is(e.Questions.Any(q => q.Prove != null), id + ": at least one question needs Prove");
            foreach (var q in e.Questions)
            {
                q.Show?.Invoke(); Is(!e.Message.Contains("<"), $"{id}: the message is plain text, but Show for {q.Number} says {e.Message}"); for (int i = 0; i < 40; i++) e.Step(0.05); Whole(e, $"after Show for {q.Number}"); NamesApart(e, $"after Show for {q.Number}");
                Bench.Answer(q);
                q.Prove?.Invoke(); Is(!e.Message.Contains("<"), $"{id}: the message is plain text, but Prove for {q.Number} says {e.Message}"); for (int i = 0; i < 40; i++) e.Step(0.05); Whole(e, $"after Prove for {q.Number}"); NamesApart(e, $"after Prove for {q.Number}");
            }
        }
    }

    /// <summary>Files on disk for every model, and nothing left over.</summary>
    public static void ModelsExist(string root)
    {
        foreach (var m in Kit.All)
        {
            Is(File.Exists($"{root}/unity/Assets/Quest/Resources/Quest/Models/Lab/{m.Name}.fbx"), m.Name + ".fbx is missing");
            Is(File.Exists($"{root}/web/lab/models/{m.Name}.glb"), m.Name + ".glb is missing");
        }
        foreach (var e in Catalogue.All.Select(make => make()).Where(e => e.Scene.Room != ""))
            Is(Kit.All.Any(m => m.Name == e.Scene.Room), $"{e.Id}: there is no room {e.Scene.Room}");
    }

    public static IEnumerable<(string name, Action body)> Common()
    {
        yield return ("a vessel's level matches its volume", () =>
        {
            foreach (var m in Kit.All.Where(m => m.IsVessel))
            {
                Is(m.Capacity > 1, m.Name + " holds nothing");
                double last = -1; for (int i = 0; i <= 10; i++) { double y = m.LevelFor(m.Capacity * i / 10); Is(y >= last, m.Name); last = y; }
            }
            Is(Kit.Get("Beaker").Capacity > 250 && Kit.Get("Flask").Capacity > 250, "beaker and flask sizes");
        });
        yield return ("numbers are read the way learners type them", () =>
        {
            foreach (var (t, v) in new[] { ("0,25", 0.25), ("0.25", 0.25), ("−3", -3.0), ("1 250", 1250.0), ("2,5x10^-3", 0.0025) }) { Is(Question.Read(t, out double x), t); Close(x, v, 1e-12, t); }
            Is(!Question.Read("", out _) && !Question.Read("abc", out _), "bad text");
        });
        yield return ("graph axes and best fit", () =>
        {
            var g = new Graph { Series = { new Series { Points = { (0.2, 1.4), (0.4, 1.3), (0.6, 1.2) }, Fit = true } } };
            var (m, c) = Graph.BestFit(g.Series[0].Points); Close(m, -0.5, 1e-9, "gradient"); Close(c, 1.5, 1e-9, "intercept");
            var d = g.Draw(); Is(d.XTicks.Count >= 3 && d.YTicks.All(t => t.at > -0.01 && t.at < 1.01) && d.Lines.Count == 1, "drawing");
        });
        yield return ("ids are all different", () => Is(Catalogue.All.Select(m => m().Id).Distinct().Count() == Catalogue.All.Length, "two experiments share an id"));
    }
}
