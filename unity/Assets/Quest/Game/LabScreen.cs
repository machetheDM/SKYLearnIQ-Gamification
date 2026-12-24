using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>The list of experiments, and the panel beside the bench: steps, controls, results and questions.</summary>
    public class LabScreen : Page
    {
        public event Action<string> Opened;             // an experiment's id
        public event Action Left, CrashLab, Again;
        public event Action<string> Copied;
        public event Action<float, float> Turned;       // drag, in panel units
        public event Action<float> Zoomed;
        public event Action<Vector2> Tapped;            // a place on the stage, 0 to 1 from the bottom left

        static readonly Dictionary<Lab.Kind, string> Kinds = new Dictionary<Lab.Kind, string>
        { [Lab.Kind.Formal] = "Formal experiment", [Lab.Kind.Informal] = "Informal experiment", [Lab.Kind.Demonstration] = "Demonstration", [Lab.Kind.Exam] = "Exam problem" };

        readonly VisualElement header, home, list, body, stage, readings, tabs, prepare, work, controls, results, table, questions, subjects, sorts;
        readonly Label title, topic, message;
        readonly Button back, record;
        readonly ScrollView homeScroll, scroll;
        readonly LabGraph graph = new LabGraph();
        readonly Dictionary<string, Action> refresh = new Dictionary<string, Action>();
        readonly Dictionary<int, TextField> fields = new Dictionary<int, TextField>();
        readonly Dictionary<int, HashSet<int>> ticks = new Dictionary<int, HashSet<int>>();     // options chosen but not yet checked
        readonly bool crashLab;
        bool exam, reread;
        int shownAt = -1;                               // the question whose moment the scene shows
        Label say;
        Lab.Experiment e;
        Lab.Experiment[] all;
        string subject = "All", tab = "", controlsKey, tableKey, questionsKey, readingsKey;

        public LabScreen(VisualElement host, bool withCrashLab) : base(host)
        {
            crashLab = withCrashLab;
            header = Box(Root, "header");
            Words(header, "name", Display, "SKYLearnIQ virtual lab");
            back = Press(header, "sound", () => Left?.Invoke(), "All experiments");

            home = Box(Root, "home");
            sorts = Box(home, "choices");
            subjects = Box(home, "choices");
            homeScroll = Scroller(home);
            list = Box(homeScroll, "list");

            body = Box(Root, "body");
            stage = Box(body, "stage");
            readings = Box(stage, "readings"); readings.pickingMode = PickingMode.Ignore;
            Watch(stage); Touch();
            var panel = Box(body, "panel");
            scroll = Scroller(panel);
            var page = Box(scroll, "mission");
            title = Words(page, "title", Display);
            topic = Words(page, "concept");
            tabs = Box(page, "choices");
            prepare = Box(page, "part"); work = Box(page, "part"); questions = Box(page, "part");
            message = Words(work, "message");
            controls = Box(work, "part");
            results = Box(work, "part");
            record = Press(results, "main", () => { e.Record(); Refresh(); }, "Record these readings");
            table = Box(results, "table");
            results.Add(graph);
        }

        static ScrollView Scroller(VisualElement parent)
        {
            var s = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            s.AddToClassList("scroll");
            parent.Add(s);
            return s;
        }

        protected override void Fitted(Vector2Int size, float left, float right, float top, float bottom)
        {
            header.style.paddingTop = 8 + top;
            header.style.paddingLeft = home.style.paddingLeft = 16 + left;
            header.style.paddingRight = home.style.paddingRight = 16 + right;
            scroll.style.paddingRight = right;
            list.style.paddingBottom = prepare.style.paddingBottom = work.style.paddingBottom = questions.style.paddingBottom = 16 + bottom;
            readings.style.left = 10 + left;
        }

        // ---- the stage: drag to look around, pinch or scroll to zoom, tap to use
        void Touch()
        {
            var fingers = new Dictionary<int, Vector2>(); float moved = 0, gap = 0;
            stage.RegisterCallback<PointerDownEvent>(p =>
            {
                stage.CapturePointer(p.pointerId);
                if (fingers.Count == 0) moved = 0;
                fingers[p.pointerId] = p.position; gap = 0;
            });
            stage.RegisterCallback<PointerMoveEvent>(p =>
            {
                if (!fingers.TryGetValue(p.pointerId, out var last)) return;
                Vector2 now = p.position; fingers[p.pointerId] = now;
                moved += (now - last).magnitude;
                if (fingers.Count == 1) { Turned?.Invoke(now.x - last.x, now.y - last.y); return; }
                var two = fingers.Values.Take(2).ToArray(); float wide = (two[0] - two[1]).magnitude;
                if (gap > 1 && wide > 1) Zoomed?.Invoke(gap / wide);
                gap = wide;
            });
            void Lift(int id) { fingers.Remove(id); gap = 0; if (stage.HasPointerCapture(id)) stage.ReleasePointer(id); }
            stage.RegisterCallback<PointerUpEvent>(p =>
            {
                bool tap = fingers.Count == 1 && moved < 8; Lift(p.pointerId);
                var r = stage.worldBound;
                if (tap) Tapped?.Invoke(new Vector2((p.position.x - r.xMin) / r.width, 1 - (p.position.y - r.yMin) / r.height));
            });
            stage.RegisterCallback<PointerCancelEvent>(p => Lift(p.pointerId));
            stage.RegisterCallback<WheelEvent>(w => Zoomed?.Invoke(Mathf.Exp(w.delta.y * 0.04f)));
        }

        // ---- the list
        public void ShowHome(Lab.Experiment[] experiments)
        {
            all = experiments; e = null;
            Show(home, true); Show(body, false); Show(back, false);
            sorts.Clear(); subjects.Clear();
            Press(sorts, "choice", () => { exam = false; ShowHome(all); }, "Experiments").EnableInClassList("chosen", !exam);
            Press(sorts, "choice", () => { exam = true; ShowHome(all); }, "Exam problems").EnableInClassList("chosen", exam);
            foreach (var (s, name) in new[] { ("All", "All"), ("Physics", exam ? "Paper 1" : "Physics"), ("Chemistry", exam ? "Paper 2" : "Chemistry") })
                Press(subjects, "choice", () => { subject = s; ShowHome(all); }, name).EnableInClassList("chosen", s == subject);
            list.Clear();
            foreach (var group in all.Where(x => x.Kind == Lab.Kind.Exam == exam && (subject == "All" || x.Subject == subject)).GroupBy(x => x.Topic))
            {
                Words(list, "topic", Display, group.Key);
                var cards = Box(list, "cards");
                foreach (var x in group) Card(cards, Kinds[x.Kind], x.Title, x.Aim, () => Opened?.Invoke(x.Id));
                if (crashLab && !exam && group.Key == "Momentum and impulse") Card(cards, "Game", "Momentum crash lab", "Solve five crash tests with a minibus taxi. Each mission is marked.", () => CrashLab?.Invoke());
            }
        }

        void Card(VisualElement parent, string kind, string name, string aim, Action open)
        {
            var c = new Button(open) { text = "" };
            c.AddToClassList("card");
            parent.Add(c);
            Words(c, "kind", Bold, kind); Words(c, "card-name", Bold, name); Words(c, "card-aim", null, aim);
        }

        // ---- one experiment
        public void ShowExperiment(Lab.Experiment experiment)
        {
            e = experiment; exam = e.Kind == Lab.Kind.Exam; reread = false; shownAt = -1; say = null; ticks.Clear();
            back.text = exam ? "All exam problems" : "All experiments";
            Show(home, false); Show(body, true); Show(back, true);
            title.text = e.Title;
            topic.text = $"{e.Topic}, {Kinds[e.Kind].ToLowerInvariant()}";
            controlsKey = tableKey = questionsKey = readingsKey = null;
            fields.Clear();
            prepare.Clear();
            var problem = e as Lab.ExamProblem;
            foreach (var p in problem != null ? problem.Problem : new[] { e.Aim }) Words(prepare, "brief", null, Text.Tie(p));
            Lines("What to do", e.Method.Select((m, i) => $"{i + 1}. {m}"));
            Lines("Variables", e.Variables.Select(v => $"{v.name}: {v.value}"));
            Lines("Safety in a real laboratory", e.Safety);
            Lines("Data sheet", e.DataSheet);
            if (problem != null) Lines("Practise on the real papers", new[] { "These past questions use the same idea. This problem has its own words and numbers." }.Concat(problem.PastPapers));
            Lines("About this model", new[] { e.Model });
            Press(prepare, "main", () => Tab("do"), exam ? "See the scene" : "Go to the bench");
            Tab("prepare");
            Refresh();
        }

        void Lines(string heading, IEnumerable<string> lines)
        {
            var some = lines.ToArray();
            if (some.Length == 0) return;
            Words(prepare, "small-title", Display, heading);
            foreach (var l in some) Words(prepare, "sheet", null, l);
        }

        public void Tab(string to)
        {
            if (tab == to && tabs.childCount > 0 && to == "do") return;
            tab = to;
            tabs.Clear();
            foreach (var (id, name) in new[] { ("prepare", exam ? "Problem" : "Prepare"), ("do", exam ? "Scene" : e.Kind == Lab.Kind.Demonstration ? "Watch" : "Experiment"), ("questions", "Questions") })
                Press(tabs, "choice", () => Tab(id), name).EnableInClassList("chosen", id == tab);
            Show(prepare, tab == "prepare"); Show(work, tab == "do"); Show(questions, tab == "questions");
            scroll.scrollOffset = Vector2.zero;
        }

        /// <summary>Brings the panel up to date. Only what changed is built again, so sliders and typing aren't disturbed.</summary>
        public void Refresh()
        {
            if (e == null) return;
            Set(message, e.Message);
            if (say != null) Set(say, e.Message);
            ShowReadings();
            ShowControls();
            ShowTable();
            var g = e.Graph();
            Show(graph, g != null);
            if (g != null) graph.Show(g.Draw());
            string key = $"{e.QuestionsOpen} {(e.QuestionsOpen ? 0 : e.Table.Rows.Count)} {string.Join(",", e.Questions.Select(q => q.Codes.Count + q.Feedback.Length))}";
            if (key != questionsKey) { questionsKey = key; ShowQuestions(); }
        }

        void ShowReadings()
        {
            string key = string.Join("|", e.Readings.Select(r => r.Name));
            if (key != readingsKey)
            {
                readingsKey = key; readings.Clear();
                foreach (var r in e.Readings) { var b = Box(readings, "reading"); b.pickingMode = PickingMode.Ignore; Words(b, "reading-name", null, r.Name); Words(b, "reading-value", Bold); }
            }
            for (int i = 0; i < e.Readings.Count; i++) ((Label)readings[i][1]).text = e.Readings[i].Value();
        }

        void ShowControls()
        {
            var seen = e.Controls.Where(c => c.Visible()).ToList();
            string key = string.Join("|", seen.Select(c => c.Id));
            if (key != controlsKey) { controlsKey = key; controls.Clear(); refresh.Clear(); foreach (var c in seen) Build(c); }
            foreach (var r in refresh.Values) r();
        }

        void Build(Lab.LabControl c)
        {
            var box = Box(controls, "setting");
            if (c is Lab.LabSlider s)
            {
                var line = Box(box, "line");
                var name = Words(line, "dial-label"); var value = Words(line, "value", Display); var dial = new Dial();
                dial.Changed += v => { s.Set(v); Refresh(); };
                box.Add(dial);
                refresh[c.Id] = () => { name.text = s.Label; value.text = s.Text; dial.Show(s.Min, s.Max, s.Step, s.Value); box.SetEnabled(s.Enabled()); };
            }
            else if (c is Lab.LabChoice h)
            {
                var name = Words(box, "dial-label"); var row = Box(box, "choices"); row.AddToClassList("wrap");
                var buttons = h.Options.Select((o, i) => Press(row, "choice", () => { h.Set(i); Refresh(); }, o)).ToArray();
                refresh[c.Id] = () => { Set(name, h.Label); box.SetEnabled(h.Enabled()); for (int i = 0; i < buttons.Length; i++) buttons[i].EnableInClassList("chosen", i == h.Index); };
            }
            else if (c is Lab.LabButton p)
            {
                var b = Press(box, p.Main ? "main" : "plain", () => { p.Press(); Refresh(); });
                refresh[c.Id] = () => { b.text = p.Caption; b.SetEnabled(p.Enabled()); };
            }
        }

        void ShowTable()
        {
            var t = e.Table;
            Show(record, e.HasTable);
            record.SetEnabled(t.Rows.Count < t.MaxRows);
            string key = t.Rows.Count + "|" + e.CanDelete + "|" + string.Join("|", t.Rows.Select((r, i) => string.Concat(r.Select((_, j) => t.Show(i, j)))));
            if (key == tableKey) return;
            tableKey = key; table.Clear();
            if (t.Rows.Count == 0) return;
            Words(table, "small-title", Display, "Results");
            var head = Box(table, "row");
            foreach (var c in t.Columns) Words(head, "cell", Bold, c.Heading);
            Box(head, "delete");
            for (int i = 0; i < t.Rows.Count; i++)
            {
                int row = i; var line = Box(table, "row");
                for (int j = 0; j < t.Columns.Length; j++) Words(line, "cell", null, t.Show(i, j));
                if (e.CanDelete) Press(line, "delete", () => { e.DeleteRow(row); Refresh(); }, "×"); else Box(line, "delete");
            }
        }

        void ShowQuestions()
        {
            var typed = fields.ToDictionary(f => f.Key, f => f.Value.value);
            questions.Clear(); fields.Clear(); say = null;
            if (!e.QuestionsOpen)
            {
                Words(questions, "brief", null, $"Record {e.Table.Needed} {(e.Table.Needed == 1 ? "row" : "rows")} of results first. You have {e.Table.Rows.Count}.");
                return;
            }
            if (e is Lab.ExamProblem problem)
            {
                Press(questions, "plain", () => { reread = !reread; ShowQuestions(); }, reread ? "Hide the problem" : "Read the problem again");
                if (reread) foreach (var p in problem.Problem) Words(questions, "brief", null, Text.Tie(p));
            }
            for (int i = 0; i < e.Questions.Count; i++)
            {
                int n = i; var q = e.Questions[i]; var box = Box(questions, "question");
                Words(box, "brief", null, $"{(q.Number != "" ? q.Number : i + 1 + ".")} {Text.Tie(q.Ask)} ({q.Marks})");
                if (q.Show != null) Press(box, "plain", () => { shownAt = n; q.Show(); ShowQuestions(); }, "Show me in the scene");
                if (q.IsNumber)
                {
                    var row = Box(box, "type");
                    var field = new TextField { value = q.Closed || !typed.TryGetValue(i, out var old) ? q.Typed : old };
                    field.AddToClassList("field"); field.SetEnabled(!q.Closed);
                    row.Add(field); Words(row, "unit", null, q.Unit);
                    fields[i] = field;
                    if (!q.Closed) Press(row, "check", () => { q.Type(field.value); Refresh(); }, "Check");
                }
                else if (q.IsMany)
                {
                    if (!ticks.TryGetValue(i, out var mine)) ticks[i] = mine = new HashSet<int>(q.Chosen);
                    for (int k = 0; k < q.Options.Length; k++)
                    {
                        int option = k; Button b = null;
                        b = Press(box, "option", () => { if (!mine.Remove(option)) mine.Add(option); b.EnableInClassList("chosen", mine.Contains(option)); }, q.Options[k] + (q.Closed && q.Rights.Contains(k) ? "  (correct)" : ""));
                        b.EnableInClassList("chosen", mine.Contains(k)); b.SetEnabled(!q.Closed);
                    }
                    if (!q.Closed) Press(box, "main", () => { q.Choose(mine); Refresh(); }, "Check");
                }
                else for (int k = 0; k < q.Options.Length; k++)
                {
                    int option = k;
                    var b = Press(box, "option", () => { q.Pick(option); Refresh(); }, q.Options[k] + (q.Closed && k == q.Right ? "  (correct)" : ""));
                    b.EnableInClassList("chosen", k == q.Picked); b.SetEnabled(!q.Closed);
                }
                void Say() { if (shownAt == n) say = Words(box, "message", null, e.Message); }
                if (q.Feedback == "") { Say(); continue; }
                var answer = Box(box, "result");
                if (q.Closed) answer.AddToClassList(q.Got > 0 ? "good" : "bad"); else answer.AddToClassList("hint");
                Words(answer, "why", null, Text.Tie(q.Feedback));
                if (!q.Closed) { Say(); continue; }
                Words(answer, "earned", Bold, $"{q.Got} of {q.Marks} {(q.Marks == 1 ? "mark" : "marks")}");
                foreach (var line in q.Working()) Words(answer, "work", null, line);
                if (q.Prove != null) Press(box, "plain", () => { shownAt = n; q.Prove(); ShowQuestions(); }, "See why in the scene");
                Say();
            }
            if (!e.Finished) return;
            Words(questions, "percent", Display, e.Percent + "%");
            Words(questions, "sum", Bold, $"{e.Got} of {e.Total} marks");
            var copied = new Label(); copied.AddToClassList("note");
            Press(questions, "main", () => { Copied?.Invoke(e.Report()); copied.text = "Copied. Paste it into a message to your teacher."; }, "Copy my results");
            Press(questions, "plain", () => Again?.Invoke(), "Do it again with new values");
            questions.Add(copied);
        }
    }
}
