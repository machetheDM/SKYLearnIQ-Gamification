using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using Quest.Lab;

/// <summary>The doorway between the lab and the page. Everything crosses it as JSON.</summary>
public static partial class Host
{
    static Experiment e;
    static readonly Dictionary<string, int> sent = new Dictionary<string, int>();   // shape versions the page has

    public static void Main() { }

    static int Term(Experiment x) => Grade8Topic.Has(x.Topic) ? Grade8Topic.TermOf(x.Topic) : 0;

    [JSExport]
    public static string List() => Arr(Catalogue.All.Select(make => { var x = make(); return Obj(("id", S(x.Id)), ("title", S(x.Title)), ("topic", S(x.Topic)), ("subject", S(x.Subject)), ("kind", S(x.Kind.ToString())), ("aim", S(x.Aim)), ("paper", N(x.PaperNumber)), ("grade", N(x.SchoolGrade)), ("term", N(Term(x))), ("name", S(x.KindName))); }));

    [JSExport]
    public static string Open(string id, int seed)
    {
        e = Catalogue.Open(id, seed); return Info();
    }

    static string Info()
    {
        sent.Clear();
        return Obj(("id", S(e.Id)), ("title", S(e.Title)), ("topic", S(e.Topic)), ("subject", S(e.Subject)), ("kind", S(e.Kind.ToString())), ("aim", S(e.Aim)), ("paper", N(e.PaperNumber)), ("grade", N(e.SchoolGrade)), ("name", S(e.KindName)),
            ("method", Arr(e.Method.Select(S))), ("safety", Arr(e.Safety.Select(S))), ("model", S(e.Model)), ("sheet", Arr(e.DataSheet.Select(S))), ("problem", Arr(((e as ExamProblem)?.Paragraphs ?? new string[0]).Select(S))), ("past", Arr(((e as ExamProblem)?.PastPapers ?? new string[0]).Select(S))),
            ("variables", Arr(e.Variables.Select(v => Arr(new[] { S(v.name), S(v.value) })))), ("room", S(e.Scene.Room)),
            ("models", Arr(e.Scene.Props.Select(p => p.Model.Name).Distinct().Select(S))), ("columns", Arr(e.Table.Columns.Select(c => S(c.Heading)))));
    }

    [JSExport]
    public static void Act(string kind, string id, string value)
    {
        if (kind == "record") { e.Record(); return; }
        if (kind == "delete") { e.DeleteRow(int.Parse(id)); return; }
        if (kind == "answer" || kind == "show" || kind == "prove")
        {
            var q = e.Questions[int.Parse(id)];
            if (!e.QuestionsOpen) return;
            if (kind == "show") q.Show?.Invoke();
            else if (kind == "prove") { if (q.Closed) q.Prove?.Invoke(); }
            else if (q.Reply != null) q.Type(value);
            else if (q.Steps != null) q.Place(Numbers(value));
            else if (q.Gaps != null) q.Fill(Numbers(value));
            else if (q.Check != null) q.CheckDrawing();
            else if (q.IsNumber) q.Type(value);
            else if (q.IsMany) q.Choose(Numbers(value));
            else q.Pick(int.Parse(value));
            return;
        }
        if (kind == "clear") { e.Questions[int.Parse(id)].Clear(); return; }      // only in a mock paper
        var c = e.Controls.FirstOrDefault(x => x.Id == id);
        if (c == null || !c.Visible() || !c.Enabled()) return;
        if (c is LabSlider s) { if (kind == "nudge") s.Set(s.Value + s.Step * double.Parse(value, CultureInfo.InvariantCulture)); else s.Set(double.Parse(value, CultureInfo.InvariantCulture)); }
        else if (c is LabChoice h) h.Set(kind == "tap" ? (h.Index + 1) % h.Options.Length : int.Parse(value));
        else if (c is LabButton b) b.Press();
    }

    static IEnumerable<int> Numbers(string list) => list.Split(',').Where(x => x != "").Select(int.Parse);

    /// <summary>The size of the 3D view in points, so that letters and grips can stay large enough.</summary>
    [JSExport]
    public static void View(double wide, double high) => e?.Scene.View(wide, high);
    /// <summary>What a finger touches. The ray goes from the eye through the finger, in the lab's own directions.</summary>
    [JSExport]
    public static string Pick(double fromX, double fromY, double fromZ, double x, double y, double z, double reach) => e == null ? "" : e.Scene.Pick(new V3(fromX, fromY, fromZ), new V3(x, y, z), reach);
    [JSExport]
    public static void Drag(string id, double fromX, double fromY, double fromZ, double x, double y, double z) => e?.Scene.Drag(id, new V3(fromX, fromY, fromZ), new V3(x, y, z));

    /// <summary>Mathematics as small drawings (SVG) that flow with the text. A line may break between them.</summary>
    [JSExport]
    public static string Maths(string line)
    {
        string F(double v) => (v * 100).ToString("0.##", CultureInfo.InvariantCulture); string E(string t) => t.Replace("&", "&amp;").Replace("<", "&lt;").Replace("\"", "&quot;");
        var all = Notation.Lay(line).Select(b =>
        {
            double up = b.Up + 0.06, down = b.Down + 0.06, w = b.Width + 0.04;
            var s = new StringBuilder($"<svg viewBox=\"-2 {F(-up)} {F(w)} {F(up + down)}\" style=\"width:{F(w / 100)}em;height:{F((up + down) / 100)}em;vertical-align:{F(-down / 100)}em\" aria-hidden=\"true\">");
            foreach (var r in b.Runs) { string look = "font-size:" + F(r.Size) + "px" + (r.Italic ? ";font-style:italic" : "") + (r.Colour != null ? ";fill:#" + r.Colour : ""); s.Append($"<text x=\"{F(r.X)}\" y=\"{F(-r.Y)}\" style=\"{look}\">{E(r.Text)}</text>"); }
            foreach (var l in b.Strokes) { string look = "stroke-width:" + F(l.Thick) + (l.Colour != null ? ";stroke:#" + l.Colour : ""), line2 = string.Join(" ", l.Points.Select(p => F(p.x) + "," + F(-p.y))); s.Append($"<polyline points=\"{line2}\" style=\"{look}\"/>"); }
            return s.Append("</svg>").ToString();
        });
        return $"<span class=\"maths\" role=\"img\" aria-label=\"{E(Notation.Say(line))}\">" + string.Join(" ", all) + "</span>";
    }

    /// <summary>A label in the scene that has mathematics in it: where each letter and line goes, in letter heights.</summary>
    static string Label(string text)
    {
        var b = Notation.Line(text, true);
        return Obj(("w", N(b.Width)), ("up", N(b.Up)), ("down", N(b.Down)), ("runs", Arr(b.Runs.Select(r => Arr(new[] { S(r.Text), N(r.X), N(r.Y), N(r.Size), B(r.Italic), S(r.Colour ?? "") })))), ("lines", Arr(b.Strokes.Select(l => Arr(new[] { N(l.Thick), S(l.Colour ?? "") }.Concat(l.Points.SelectMany(p => new[] { N(p.x), N(p.y) })))))));
    }

    /// <summary>The panel: controls, readings, table, graph and questions.</summary>
    [JSExport]
    public static string State()
    {
        string graph = "null";
        var g = e.Graph();
        if (g != null)
        {
            var d = g.Draw();
            string Path((string colour, List<(double x, double y)> points) p) => Obj(("c", S(p.colour)), ("p", Arr(p.points.SelectMany(q => new[] { N(q.x), N(q.y) }))));
            graph = Obj(("title", S(d.Title)), ("x", S(d.X)), ("y", S(d.Y)), ("xt", Arr(d.XTicks.Select(t => Arr(new[] { N(t.at), S(t.text) })))), ("yt", Arr(d.YTicks.Select(t => Arr(new[] { N(t.at), S(t.text) })))),
                ("lines", Arr(d.Lines.Select(Path))), ("marks", Arr(d.Marks.Select(Path))), ("keys", Arr(d.Keys.Select(k => Arr(new[] { S(k.colour), S(k.name) })))));
        }
        return Obj(("message", S(e.Message)), ("controls", Arr(e.Controls.Where(c => c.Visible() && !c.InScene).Select(Control))),
            ("readings", Arr(e.Readings.Select(r => Arr(new[] { S(r.Name), S(r.Value()) })))),
            ("rows", Arr(e.Table.Rows.Select((r, i) => Arr(r.Select((_, j) => S(e.Table.Show(i, j))))))), ("canDelete", B(e.CanDelete)), ("full", B(e.Table.Rows.Count >= e.Table.MaxRows)),
            ("open", B(e.QuestionsOpen)), ("needed", N(e.Table.Needed)), ("got", N(e.Got)), ("total", N(e.Total)), ("percent", N(e.Percent)), ("finished", B(e.Finished)), ("report", S(e.Report())), ("graph", graph), ("formula", S(e.Formula?.Invoke() ?? "")),
            ("questions", Arr(e.Questions.Select(q => Obj(("concept", S(q.Concept)), ("ask", S(q.Ask)), ("marks", N(q.Marks)), ("unit", S(q.Unit)), ("number", B(q.IsNumber)), ("options", Arr(q.Options.Select(S))),
                ("closed", B(q.Closed)), ("got", N(q.Got)), ("feedback", S(q.Feedback)), ("picked", N(q.Picked)), ("right", N(q.Closed ? q.Right : -1)), ("typed", S(q.Typed)), ("left", N(q.Tries - q.Codes.Count)), ("at", S(q.Number)), ("many", B(q.IsMany)), ("chosen", Arr(q.Chosen.Select(x => N(x)))), ("rights", Arr((q.Closed && q.IsMany ? q.Rights : new int[0]).Select(x => N(x)))), ("show", B(q.Show != null)), ("prove", B(q.Closed && q.Prove != null)), ("solution", B(q.IsSolution)), ("uses", Arr(q.Uses.Select(S))), ("kind", S(q.Reply != null ? "reply" : q.Steps != null ? "steps" : q.Gaps != null ? "gaps" : q.Check != null ? "draw" : "")),
                ("hint", S(q.Reply?.Hint ?? "")), ("keys", Arr((q.Reply?.Keys ?? new string[0]).Select(S))), ("model", S(q.Closed && q.Reply != null ? q.Reply.Model : "")), ("placed", Arr(q.Placed.Select(x => N(x)))),
                ("lines", Arr((q.Steps?.Shown ?? new string[0]).Select(S))), ("order", Arr((q.Closed && q.Steps != null ? q.Steps.Model : new int[0]).Select(x => N(x)))),
                ("gaps", q.Gaps == null ? "null" : Obj(("heads", Arr(q.Gaps.Heads.Select(S))), ("rows", Arr(q.Gaps.Rows.Select(r => Arr(Gaps.Columns(r).Select(S))))), ("options", Arr(q.Gaps.All.Select(g => Arr(g.Options.Select(S))))), ("picks", Arr(q.Gaps.Picks.Select(x => N(x)))), ("marks", Arr(q.Gaps.Marks.Select(x => N(x)))), ("rights", Arr((q.Closed ? q.Gaps.All.Select(g => g.Right) : new int[0]).Select(x => N(x)))))),
                ("working", Arr(q.Closed ? q.Working().Select(S) : new string[0])))))));
    }

    /// <summary>Labels with mathematics are laid out once and then kept by the page.</summary>
    [JSExport]
    public static string Written(string text) => Label(text);

    static string Control(LabControl c)
    {
        var common = new List<(string, string)> { ("id", S(c.Id)), ("label", S(c is LabButton b ? b.Caption : c.Label)), ("on", B(c.Enabled())) };
        if (c is LabSlider s) common.AddRange(new[] { ("type", S("slider")), ("min", N(s.Min)), ("max", N(s.Max)), ("step", N(s.Step)), ("value", N(s.Value)), ("text", S(s.Text)) });
        else if (c is LabChoice h) common.AddRange(new[] { ("type", S("choice")), ("options", Arr(h.Options.Select(S))), ("index", N(h.Index)) });
        else common.AddRange(new[] { ("type", S("button")), ("main", B(((LabButton)c).Main)) });
        return Obj(common.ToArray());
    }

    /// <summary>Moves time on and returns the 3D scene. A shape's surface is only sent when it changes.</summary>
    [JSExport]
    public static string Frame(double dt)
    {
        for (double left = dt; left > 1e-9; left -= 0.05) e.Step(Math.Min(left, 0.05));
        var c = e.Scene;
        return Obj(("low", N(c.LowPitch)), ("high", N(c.HighPitch)), ("camera", Arr(new[] { c.Target.X, c.Target.Y, c.Target.Z, c.Distance, c.Yaw, c.Pitch }.Select(N))),
            ("props", Arr(c.Props.Select(p => Obj(("id", S(p.Id)), ("m", S(p.Model.Name)), ("at", P(p.At)), ("turn", P(p.Turn)), ("s", N(p.Scale)), ("v", B(p.Visible)), ("tap", S(p.Tap)),
                ("parts", "{" + string.Join(",", p.Parts.Select(x => S(x.Key) + ":" + Arr(new[] { P(x.Value.Move), P(x.Value.Turn), P(x.Value.Scale), B(x.Value.Visible), x.Value.Colour == null ? "null" : S(x.Value.Colour), N(x.Value.Glow) }))) + "}"))))),
            ("shapes", Arr(c.Shapes.Select(s =>
            {
                bool news = !sent.TryGetValue(s.Id, out int v) || v != s.Version; sent[s.Id] = s.Version;
                return Obj(("id", S(s.Id)), ("c", S(s.Colour)), ("a", N(s.Alpha)), ("b", B(s.Bright)), ("v", B(s.Visible && (s.Parent == null || s.Parent.Visible))), ("in", s.Parent == null ? "null" : S(s.Parent.Id)), ("at", P(s.At)), ("turn", P(s.Turn)), ("s", P(s.Scale)),
                    ("p", news ? Arr(s.Points.Select(N)) : "null"), ("t", news ? Arr(s.Triangles.Select(t => t.ToString())) : "null"));
            }))),
            ("signs", Arr(c.Signs.Select(s => Obj(("id", S(s.Id)), ("text", S(s.Text)), ("c", S(s.Colour)), ("at", P(s.At)), ("size", N(s.Size)), ("f", B(s.Floats)), ("k", B(s.Card)), ("v", B(s.Visible && (s.Parent == null || s.Parent.Visible))), ("in", s.Parent == null ? "null" : S(s.Parent.Id)))))),
            ("dots", Arr(c.AllDots.SelectMany(d => new[] { N(d.At.X), N(d.At.Y), N(d.At.Z), N(d.Size), N(d.Alpha), Convert.ToInt32(d.Colour, 16).ToString(), B(d.Bright) }))));
    }

#if LABTEST
    /// <summary>For pictures and tests only: gives the right answer. The page for learners is built without it.</summary>
    [JSExport]
    public static void Solve(int i)
    {
        var q = e.Questions[i]; if (q.Closed || !e.QuestionsOpen) return;
        if (q.Reply != null) q.Type(q.Reply.Model); else if (q.Steps != null) q.Place(q.Steps.Model); else if (q.Gaps != null) q.Fill(q.Gaps.All.Select(g => g.Right)); else if (q.Check != null) { q.Solve(); q.CheckDrawing(); }
        else if (q.IsNumber) q.Type(q.Answer().ToString("R", CultureInfo.InvariantCulture)); else if (q.IsMany) q.Choose(q.Rights); else q.Pick(q.Right);
    }
    [JSExport]
    public static void Unlock() => e.Table.Needed = 0;
#endif

    // ---- the learner's progress in Mathematics. The page keeps the text on the device.
    // Each school grade has its own progress. Grade says which one the page shows now.
    static int grade = 12; static readonly Dictionary<int, Progress> grades = new Dictionary<int, Progress>();
    static Progress progress { get { if (!grades.TryGetValue(grade, out var p)) grades[grade] = p = new Progress(grade); return p; } set => grades[grade] = value; }
    static DateTime Day(string day) => DateTime.TryParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : DateTime.Today;

    /// <summary>The calls for progress and for a new mock paper are about this school grade from now on: 12 or 8.</summary>
    [JSExport]
    public static void Grade(int of) => grade = of;
    /// <summary>Takes over the text that the page kept. False when some of it can't be read.</summary>
    [JSExport]
    public static bool LoadProgress(string text) { progress = Progress.FromText(text, grade); return progress.ReadInFull; }
    /// <summary>Adds the open item when it is finished, and returns the text to keep, or "" when there is nothing to add. Day is the learner's own date, as 2027-03-31.</summary>
    [JSExport]
    public static string AddProgress(string day) => progress.Add(e, Day(day)) == null ? "" : progress.ToText();
    [JSExport]
    public static void ClearProgress() => progress.Clear();
    [JSExport]
    public static string ProgressReport(string day) => progress.Report(Day(day));
    [JSExport]
    public static string Stars() => Arr(progress.Stars().Select(s => Obj(("topic", S(s.Topic)), ("paper", N(s.Paper)), ("earned", B(s.Earned)), ("good", N(s.Good)), ("tried", N(s.Tried)), ("best", N(s.Best)), ("say", S(s.Say)))));
    /// <summary>What to work on next, and how many items are finished.</summary>
    [JSExport]
    public static string Weak() => Obj(("done", N(progress.Attempts.Count)), ("weak", Arr(progress.Weak().Select(w => Obj(("topic", S(w.Topic)), ("concept", S(w.Concept)), ("mistake", S(w.Mistake)), ("from", S(w.FromTitle)),
        ("open", S(w.Open)), ("activity", S(w.Activity)), ("problem", S(w.Problem)), ("activityTitle", S(Teaches.Title(w.Activity))), ("problemTitle", S(w.Problem == "" ? "" : Teaches.Title(w.Problem))))))));

    // ---- mock papers. One paper is open here, and the page keeps its text on the device.
    static MockPaper paper;

    [JSExport]
    public static string PaperNotice() => MockPaper.Notice;
    /// <summary>The marks of a paper of this grade, and its time in minutes.</summary>
    [JSExport]
    public static string PaperFacts() { var (marks, minutes) = MockPaper.Facts(grade); return Obj(("marks", N(marks)), ("minutes", N(minutes))); }
    [JSExport]
    public static void PaperMake(int number, int seed) => paper = MockPaper.Make(number, seed, grade);
    /// <summary>Opens a paper that the page kept. False when it can't be read, and then nothing changes.</summary>
    [JSExport]
    public static bool PaperRead(string text) { var p = MockPaper.FromText(text); if (p != null) paper = p; return p != null; }
    [JSExport]
    public static string PaperText() => paper.ToText();
    /// <summary>The paper without the answers. It has marks only after it is handed in.</summary>
    [JSExport]
    public static string Paper()
    {
        string Rows((string name, int got, int marks)[] rows) => Arr((paper.Done ? rows : rows.Take(0)).Select(r => Arr(new[] { S(r.name), N(r.got), N(r.marks) })));
        return Obj(("n", N(paper.Number)), ("seed", N(paper.Seed)), ("left", N(paper.Left)), ("clock", S(paper.Clock)), ("done", B(paper.Done)), ("up", B(paper.TimeUp)), ("got", N(paper.Got)), ("total", N(paper.Total)), ("percent", N(paper.Percent)),
            ("result", S(paper.Done ? paper.Result() : "")), ("topics", Rows(paper.Topics)), ("levels", Rows(paper.Levels)),
            ("parts", Arr(paper.Parts.Select(p => Obj(("n", N(p.Number)), ("title", S(p.Problem.Title)), ("marks", N(p.Marks)), ("got", N(p.Got)))))));
    }
    /// <summary>The questions of one problem: number, answered or not, and if the answer can be read.</summary>
    [JSExport]
    public static string PaperQuestions(int i) => Arr(paper.Parts[i].Questions.Select(q => { if (q.Sealed && q.Check != null) q.CheckDrawing(); return Obj(("at", S(q.Number)), ("on", B(q.Answered)), ("ok", B(paper.Done || q.CanRead))); }));
    /// <summary>Puts one problem of the paper on the page, as Open does.</summary>
    [JSExport]
    public static string PaperOpen(int i) { e = paper.Parts[i].Problem; return Info(); }
    /// <summary>Moves the clock on, and gives the seconds that are left. At 0 the paper is handed in.</summary>
    [JSExport]
    public static double PaperTick(double seconds) { paper.Tick(seconds); return paper.Left; }
    [JSExport]
    public static string PaperClock() => paper.Clock;
    [JSExport]
    public static void PaperHandIn() => paper.HandIn();
    /// <summary>Adds the marked paper to the learner's progress once, and returns the text of the progress.</summary>
    [JSExport]
    public static string PaperAdd(string day) { paper.AddTo(progress, Day(day)); return progress.ToText(); }

    // ---- JSON
    static string N(double v) => Math.Round(v, 5).ToString("R", CultureInfo.InvariantCulture);
    static string B(bool b) => b ? "1" : "0";
    static string P(V3 v) => "[" + N(v.X) + "," + N(v.Y) + "," + N(v.Z) + "]";
    static string Arr(IEnumerable<string> items) => "[" + string.Join(",", items) + "]";
    static string Obj(params (string key, string value)[] items) => "{" + string.Join(",", items.Select(i => "\"" + i.key + "\":" + i.value)) + "}";
    static string S(string s)
    {
        var b = new StringBuilder("\"");
        foreach (char c in s ?? "") { if (c == '"' || c == '\\') b.Append('\\').Append(c); else if (c < ' ') b.Append("\\u").Append(((int)c).ToString("x4")); else b.Append(c); }
        return b.Append('"').ToString();
    }
}
