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

    [JSExport]
    public static string List() => Arr(Catalogue.All.Select(make => { var x = make(); return Obj(("id", S(x.Id)), ("title", S(x.Title)), ("topic", S(x.Topic)), ("subject", S(x.Subject)), ("kind", S(x.Kind.ToString())), ("aim", S(x.Aim))); }));

    [JSExport]
    public static string Open(string id, int seed)
    {
        e = Catalogue.Open(id, seed); sent.Clear();
        return Obj(("id", S(e.Id)), ("title", S(e.Title)), ("topic", S(e.Topic)), ("subject", S(e.Subject)), ("kind", S(e.Kind.ToString())), ("aim", S(e.Aim)),
            ("method", Arr(e.Method.Select(S))), ("safety", Arr(e.Safety.Select(S))), ("model", S(e.Model)), ("sheet", Arr(e.DataSheet.Select(S))), ("problem", Arr(((e as ExamProblem)?.Problem ?? new string[0]).Select(S))), ("past", Arr(((e as ExamProblem)?.PastPapers ?? new string[0]).Select(S))),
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
            else if (q.IsNumber) q.Type(value);
            else if (q.IsMany) q.Choose(value.Split(',').Where(x => x != "").Select(int.Parse));
            else q.Pick(int.Parse(value));
            return;
        }
        var c = e.Controls.FirstOrDefault(x => x.Id == id);
        if (c == null || !c.Visible() || !c.Enabled()) return;
        if (c is LabSlider s) { if (kind == "nudge") s.Set(s.Value + s.Step * double.Parse(value, CultureInfo.InvariantCulture)); else s.Set(double.Parse(value, CultureInfo.InvariantCulture)); }
        else if (c is LabChoice h) h.Set(kind == "tap" ? (h.Index + 1) % h.Options.Length : int.Parse(value));
        else if (c is LabButton b) b.Press();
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
        return Obj(("message", S(e.Message)), ("controls", Arr(e.Controls.Where(c => c.Visible()).Select(Control))),
            ("readings", Arr(e.Readings.Select(r => Arr(new[] { S(r.Name), S(r.Value()) })))),
            ("rows", Arr(e.Table.Rows.Select((r, i) => Arr(r.Select((_, j) => S(e.Table.Show(i, j))))))), ("canDelete", B(e.CanDelete)), ("full", B(e.Table.Rows.Count >= e.Table.MaxRows)),
            ("open", B(e.QuestionsOpen)), ("needed", N(e.Table.Needed)), ("got", N(e.Got)), ("total", N(e.Total)), ("percent", N(e.Percent)), ("finished", B(e.Finished)), ("report", S(e.Report())), ("graph", graph),
            ("questions", Arr(e.Questions.Select(q => Obj(("concept", S(q.Concept)), ("ask", S(q.Ask)), ("marks", N(q.Marks)), ("unit", S(q.Unit)), ("number", B(q.IsNumber)), ("options", Arr(q.Options.Select(S))),
                ("closed", B(q.Closed)), ("got", N(q.Got)), ("feedback", S(q.Feedback)), ("picked", N(q.Picked)), ("right", N(q.Closed ? q.Right : -1)), ("typed", S(q.Typed)), ("left", N(q.Tries - q.Codes.Count)), ("at", S(q.Number)), ("many", B(q.IsMany)), ("chosen", Arr(q.Chosen.Select(x => N(x)))), ("rights", Arr((q.Closed && q.IsMany ? q.Rights : new int[0]).Select(x => N(x)))), ("show", B(q.Show != null)), ("prove", B(q.Closed && q.Prove != null)),
                ("working", Arr(q.Closed ? q.Working().Select(S) : new string[0])))))));
    }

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
        return Obj(("camera", Arr(new[] { c.Target.X, c.Target.Y, c.Target.Z, c.Distance, c.Yaw, c.Pitch }.Select(N))),
            ("props", Arr(c.Props.Select(p => Obj(("id", S(p.Id)), ("m", S(p.Model.Name)), ("at", P(p.At)), ("turn", P(p.Turn)), ("s", N(p.Scale)), ("v", B(p.Visible)), ("tap", S(p.Tap)),
                ("parts", "{" + string.Join(",", p.Parts.Select(x => S(x.Key) + ":" + Arr(new[] { P(x.Value.Move), P(x.Value.Turn), P(x.Value.Scale), B(x.Value.Visible), x.Value.Colour == null ? "null" : S(x.Value.Colour), N(x.Value.Glow) }))) + "}"))))),
            ("shapes", Arr(c.Shapes.Select(s =>
            {
                bool news = !sent.TryGetValue(s.Id, out int v) || v != s.Version; sent[s.Id] = s.Version;
                return Obj(("id", S(s.Id)), ("c", S(s.Colour)), ("a", N(s.Alpha)), ("b", B(s.Bright)), ("v", B(s.Visible && (s.Parent == null || s.Parent.Visible))), ("in", s.Parent == null ? "null" : S(s.Parent.Id)), ("at", P(s.At)), ("turn", P(s.Turn)), ("s", P(s.Scale)),
                    ("p", news ? Arr(s.Points.Select(N)) : "null"), ("t", news ? Arr(s.Triangles.Select(t => t.ToString())) : "null"));
            }))),
            ("signs", Arr(c.Signs.Select(s => Obj(("id", S(s.Id)), ("text", S(s.Text)), ("c", S(s.Colour)), ("at", P(s.At)), ("size", N(s.Size)), ("f", B(s.Floats)), ("v", B(s.Visible && (s.Parent == null || s.Parent.Visible))), ("in", s.Parent == null ? "null" : S(s.Parent.Id)))))),
            ("dots", Arr(c.AllDots.SelectMany(d => new[] { N(d.At.X), N(d.At.Y), N(d.At.Z), N(d.Size), N(d.Alpha), Convert.ToInt32(d.Colour, 16).ToString(), B(d.Bright) }))));
    }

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
