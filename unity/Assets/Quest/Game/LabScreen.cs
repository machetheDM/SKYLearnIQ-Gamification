using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>The list of experiments, and the panel beside the bench: steps, controls, results and questions.</summary>
    public partial class LabScreen : Page
    {
        public event Action<string> Opened;             // an experiment's id
        public event Action Left, CrashLab, Again, ToProgress;
        public event Action<string> Copied;
        public event Action<float, float> Turned;       // drag, in panel units
        public event Action<float> Zoomed;
        public event Action<Vector2> Tapped;            // a place on the stage, 0 to 1 from the bottom left

        /// <summary>The learner's progress in Mathematics, one for each grade.</summary>
        readonly Dictionary<int, LabProgress> progress = new Dictionary<int, LabProgress>();
        LabProgress Progress { get { if (!progress.TryGetValue(MathsGrade, out var p)) progress[MathsGrade] = p = new LabProgress(MathsGrade); return p; } }
        const string NotKept = "This device can't keep your results. They stay only until you close the app.";

        public Func<Vector2, string> Held = _ => null;  // the grip under a finger, or null
        public event Action<string, Vector2> Dragged;
        public event Action Straightened;

        readonly VisualElement header, home, list, body, stage, readings, tabs, prepare, work, controls, results, table, questions, subjects, sorts, branches, extras;
        readonly Label name, title, topic;
        readonly MathsText message, formula;
        readonly Button back, record, straight;
        readonly ScrollView homeScroll, scroll;
        readonly LabGraph graph = new LabGraph();
        readonly Dictionary<string, Action> refresh = new Dictionary<string, Action>();
        readonly Dictionary<int, TextField> fields = new Dictionary<int, TextField>();
        readonly Dictionary<int, HashSet<int>> ticks = new Dictionary<int, HashSet<int>>();     // options chosen but not yet checked
        readonly bool crashLab;
        bool exam, reread, counted;
        int shownAt = -1;                               // the question whose moment the scene shows
        MathsText say;
        readonly Dictionary<int, List<int>> orders = new Dictionary<int, List<int>>();          // lines placed but not yet checked
        readonly Dictionary<int, int[]> fills = new Dictionary<int, int[]>();                   // gaps filled but not yet checked
        readonly Dictionary<int, int> gapAt = new Dictionary<int, int>();                       // the gap that is open
        readonly List<Action> used = new List<Action>();                                        // controls that stand under a question
        string branch = "Physical Sciences";
        bool Maths => branch.StartsWith("Mathematics");
        bool Maths12 => branch == "Mathematics";
        bool Starred => Maths12 || branch == "Mathematics Grade 8";        // these grades have stars, progress and mock papers
        int MathsGrade => branch == "Mathematics Grade 8" ? 8 : 12;
        static string BranchOf(Lab.Experiment x) => x.Subject != "Mathematics" ? "Physical Sciences" : x.SchoolGrade == 12 ? "Mathematics" : "Mathematics Grade " + x.SchoolGrade;
        Lab.Experiment e;
        Lab.Experiment[] all;
        string subject = "All", tab = "", controlsKey, tableKey, questionsKey, readingsKey;

        public LabScreen(VisualElement host, bool withCrashLab) : base(host)
        {
            crashLab = withCrashLab;
            header = Box(Root, "header");
            name = Words(header, "name", Display, "SKYLearnIQ virtual lab");
            back = Press(header, "sound", () => { if (leave != null) leave(); else Left?.Invoke(); }, "All experiments");

            home = Box(Root, "home");
            branches = Box(home, "choices");
            sorts = Box(home, "choices");
            subjects = Box(home, "choices");
            extras = Box(home, "extras");
            homeScroll = Scroller(home);
            list = Box(homeScroll, "list");

            BuildBar();
            body = Box(Root, "body");
            stage = Box(body, "stage");
            readings = Box(stage, "readings"); readings.pickingMode = PickingMode.Ignore;
            formula = Rich(stage, "formula"); formula.pickingMode = PickingMode.Ignore;
            straight = Press(stage, "straight", () => Straightened?.Invoke(), "Straighten"); Show(straight, false);
            Watch(stage); Touch();
            var panel = Box(body, "panel");
            scroll = Scroller(panel);
            var page = Box(scroll, "mission");
            title = Words(page, "title", Display);
            topic = Words(page, "concept");
            tabs = Box(page, "choices");
            prepare = Box(page, "part"); work = Box(page, "part"); questions = Box(page, "part");
            message = Rich(work, "message");
            controls = Box(work, "part");
            results = Box(work, "part");
            record = Press(results, "main", () => { e.Record(); Refresh(); }, "Record these readings");
            table = Box(results, "table");
            results.Add(graph);
        }

        /// <summary>A text that may have mathematics in it.</summary>
        MathsText Rich(VisualElement parent, string style, Font font = null, string text = "")
        {
            var t = new MathsText(text); t.AddToClassList(style);
            if (font) t.style.unityFontDefinition = FontDefinition.FromFont(font);
            parent.Add(t); return t;
        }
        static void Set(MathsText t, string text) { t.Text = text; Show(t, !string.IsNullOrEmpty(text)); }

        /// <summary>A button with mathematics on it. Without mathematics it is an ordinary button.</summary>
        Button PressRich(VisualElement parent, string style, Action act, string text)
        {
            if (!Lab.Notation.Has(text)) return Press(parent, style, act, text);
            var b = Press(parent, style, act); b.AddToClassList("rich"); b.Add(new MathsText(text)); return b;
        }

        /// <summary>The size of the 3D view in points.</summary>
        public Vector2 StageSize => stage.contentRect.size;
        public void ShowStraighten(bool on) => Show(straight, on);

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
            var fingers = new Dictionary<int, Vector2>(); float moved = 0, gap = 0; string held = null;
            Vector2 Place(Vector2 p) { var r = stage.worldBound; return new Vector2((p.x - r.xMin) / r.width, 1 - (p.y - r.yMin) / r.height); }
            stage.RegisterCallback<PointerDownEvent>(p =>
            {
                stage.CapturePointer(p.pointerId);
                if (fingers.Count == 0) moved = 0;
                fingers[p.pointerId] = p.position; gap = 0;
                held = fingers.Count == 1 ? Held(Place(p.position)) : null;
            });
            stage.RegisterCallback<PointerMoveEvent>(p =>
            {
                if (!fingers.TryGetValue(p.pointerId, out var last)) return;
                Vector2 now = p.position; fingers[p.pointerId] = now;
                moved += (now - last).magnitude;
                if (held != null) { if (moved > 3) Dragged?.Invoke(held, Place(now)); return; }
                if (fingers.Count == 1) { Turned?.Invoke(now.x - last.x, now.y - last.y); return; }
                var two = fingers.Values.Take(2).ToArray(); float wide = (two[0] - two[1]).magnitude;
                if (gap > 1 && wide > 1) Zoomed?.Invoke(gap / wide);
                gap = wide;
            });
            void Lift(int id) { fingers.Remove(id); gap = 0; if (stage.HasPointerCapture(id)) stage.ReleasePointer(id); }
            stage.RegisterCallback<PointerUpEvent>(p =>
            {
                bool tap = fingers.Count == 1 && moved < 8 && held == null; held = null; Lift(p.pointerId);
                if (tap) Tapped?.Invoke(Place(p.position));
            });
            stage.RegisterCallback<PointerCancelEvent>(p => Lift(p.pointerId));
            stage.RegisterCallback<WheelEvent>(w => Zoomed?.Invoke(Mathf.Exp(w.delta.y * 0.04f)));
        }

        // ---- the list
        public void ShowHome(Lab.Experiment[] experiments)
        {
            all = experiments; e = null; LeavePaper();
            Show(home, true); Show(body, false); Show(back, false); Show(sorts, true); Show(subjects, true);
            sorts.Clear(); subjects.Clear(); branches.Clear(); extras.Clear(); Show(extras, Starred);
            name.text = Maths ? $"SKYLearnIQ {branch} lab" : "SKYLearnIQ virtual lab";
            var parts = all.Select(BranchOf).Distinct().ToArray(); Show(branches, parts.Length > 1);
            foreach (var x in parts) Press(branches, "choice", () => { branch = x; subject = "All"; ShowHome(all); }, x).EnableInClassList("chosen", x == branch);
            Press(sorts, "choice", () => { exam = false; ShowHome(all); }, Maths ? "Activities" : "Experiments").EnableInClassList("chosen", !exam);
            Press(sorts, "choice", () => { exam = true; ShowHome(all); }, "Exam problems").EnableInClassList("chosen", exam);
            foreach (var (s, name) in Maths && !Maths12 ? new[] { ("All", "All"), ("T1", "Term 1"), ("T2", "Term 2"), ("T3", "Term 3"), ("T4", "Term 4") } : Maths ? new[] { ("All", "All"), ("1", "Paper 1"), ("2", "Paper 2") } : new[] { ("All", "All"), ("Physics", exam ? "Paper 1" : "Physics"), ("Chemistry", exam ? "Paper 2" : "Chemistry") })
                Press(subjects, "choice", () => { subject = s; ShowHome(all); }, name).EnableInClassList("chosen", s == subject);
            list.Clear(); homeScroll.scrollOffset = Vector2.zero;
            var stars = Starred ? Progress.Now.Stars() : new Lab.TopicStar[0];
            if (Starred)
            {
                // Other pages of Mathematics have their buttons here, such as mock papers.
                Press(extras, "extra-page", ShowProgress, "My progress");
                Press(extras, "extra-page", () => ShowPapers(), "Mock papers");
                Words(extras, "note", null, $"{stars.Count(s => s.Earned)} of {stars.Length} stars earned");
            }
            foreach (var group in all.Where(x => BranchOf(x) == branch && x.Kind == Lab.Kind.Exam == exam && (subject == "All" || (Maths12 ? x.PaperNumber.ToString() : Maths ? "T" + Lab.Grade8Topic.TermOf(x.Topic) : x.Subject) == subject)).GroupBy(x => x.Topic))
            {
                Words(list, "topic", Display, group.Key);
                foreach (var s in stars.Where(s => s.Topic == group.Key)) StarLine(list, s, s.Say);
                var cards = Box(list, "cards");
                foreach (var x in group) Card(cards, x.KindName, x.Title, x.Aim, () => Opened?.Invoke(x.Id));
                if (crashLab && !exam && group.Key == "Momentum and impulse") Card(cards, "Game", "Momentum crash lab", "Solve five crash tests with a minibus taxi. Each mission is marked.", () => CrashLab?.Invoke());
            }
        }

        void Card(VisualElement parent, string kind, string name, string aim, Action open)
        {
            var c = new Button(open) { text = "" };
            c.AddToClassList("card");
            parent.Add(c);
            Words(c, "kind", Bold, kind); Words(c, "card-name", Bold, name); Rich(c, "card-aim", null, aim);
        }

        /// <summary>The page with only the back button and the list, for My progress and the mock papers.</summary>
        void ListPage()
        {
            Show(home, true); Show(body, false); Show(sorts, false); Show(subjects, false); Show(branches, false); Show(extras, false); Show(back, true);
        }

        // ---- the learner's progress in Mathematics
        VisualElement StarLine(VisualElement parent, Lab.TopicStar s, string text)
        {
            var line = Box(parent, "star-line"); line.Add(new StarMark(s.Good)); Words(line, "star-text", null, text); return line;
        }

        public void ShowProgress() => ShowProgress(false, "");
        void ShowProgress(bool clearing, string said)
        {
            LeavePaper(); ListPage();
            back.text = exam ? "All exam problems" : "All activities";
            var now = Progress.Now; bool done = now.Attempts.Count > 0; list.Clear();
            Words(list, "title", Display, "My progress");
            Words(list, "brief", null, !Progress.Keeps ? NotKept : "Your results stay on this device." + (done ? " You can copy a report for your teacher or parent." : ""));
            if (!Progress.Whole) Words(list, "message", null, "Some of your older results could not be read. This page shows the rest.");
            if (said != "") Words(list, "message", null, said);
            if (!done)
            {
                Words(list, "message", null, "Nothing is finished yet, and that is fine. Choose any activity and try its questions. When you finish it, this page shows what to practise next.");
                Press(list, "main", () => { exam = false; subject = "All"; ShowHome(all); }, "Choose an activity");
            }
            else
            {
                Words(list, "small-title", Display, "Work on these next");
                var weak = now.Weak(); if (weak.Length == 0) Words(list, "brief", null, "Your newest work shows nothing to repair. Try an exam problem of a topic that has no star yet.");
                foreach (var w in weak)
                {
                    var box = Box(list, "question"); Rich(box, "card-name", Bold, w.Concept); Words(box, "note", null, w.Topic); Rich(box, "sheet", null, $"In “{w.FromTitle}”: {w.Mistake}");
                    var cards = Box(box, "cards"); bool did = w.Open == w.Problem;
                    void Activity() => Card(cards, did ? "Activity, to do again" : "First: the activity", Lab.Teaches.Title(w.Activity), "", () => Opened?.Invoke(w.Activity));
                    void Problem() { if (w.Problem != "") Card(cards, did ? "Now: an exam problem" : "Then: an exam problem", Lab.Teaches.Title(w.Problem), "", () => Opened?.Invoke(w.Problem)); }
                    if (did) { Problem(); Activity(); } else { Activity(); Problem(); }
                }
            }
            Words(list, "small-title", Display, "Your stars");
            Words(list, "brief", null, "Score 80% or more on two exam problems to earn a topic's star. The same problem with new numbers counts too. A star shows good practice. It is not a promise about your exam.");
            foreach (var paper in now.Stars().GroupBy(s => s.Paper))
            {
                Words(list, "star-paper", Bold, "Paper " + paper.Key + (MathsGrade == 12 ? "" : paper.Key == 1 ? ", Terms 1 and 2" : ", Terms 3 and 4"));
                foreach (var s in paper) StarLine(list, s, $"<b>{s.Topic}</b>\n{s.Say}" + (s.Tried > 0 && s.Good == 0 ? $" Your best score so far is {s.Best}%." : "")).AddToClassList("ruled");
            }
            if (done)
            {
                Words(list, "small-title", Display, "For your teacher or parent"); Words(list, "brief", null, "The report has your stars and what you practise next. Your name is not in it.");
                var copied = new Label(); copied.AddToClassList("note");
                Press(list, "main", () => { Copied?.Invoke(now.Report(DateTime.Today)); copied.text = "Copied. Paste it into a message."; }, "Copy the report"); list.Add(copied);
            }
            if (!done && Progress.Whole) return;
            Words(list, "small-title", Display, "Start again");
            if (!clearing) { Press(list, "plain", () => ShowProgress(true, ""), "Clear everything"); return; }
            Words(list, "message", null, "Clear all your results and stars on this device? You can't get them back.");
            Press(list, "plain", () => ShowProgress(false, ""), "No, keep them");
            Press(list, "plain", () => { Progress.Clear(); ShowProgress(false, "Everything is cleared."); homeScroll.scrollOffset = Vector2.zero; }, "Yes, clear everything");
        }

        // ---- one experiment
        public void ShowExperiment(Lab.Experiment experiment)
        {
            LeavePaper(); Begin(experiment);
            title.text = e.Title;
            topic.text = $"{e.Topic}, {e.KindName.ToLowerInvariant()}";
            var problem = e as Lab.ExamProblem;
            foreach (var p in problem != null ? problem.Problem : new[] { e.Aim }) Rich(prepare, "brief", null, p);
            Lines("What to do", e.Method.Select((m, i) => $"{i + 1}. {m}"));
            Lines("Variables", e.Variables.Select(v => $"{v.name}: {v.value}"));
            Lines("Safety in a real laboratory", e.Safety);
            Lines(Maths ? "Information sheet" : "Data sheet", e.DataSheet);
            if (problem != null) Lines("Practise on the real papers", new[] { "These past questions use the same idea. This problem has its own words and numbers." }.Concat(problem.PastPapers));
            Lines(Maths ? "About this scene" : "About this model", new[] { e.Model });
            Press(prepare, "main", () => Tab("do"), exam ? "See the scene" : Maths ? "Start exploring" : "Go to the bench");
            Tab("prepare");
            Refresh();
        }

        /// <summary>Clears what belongs to the last experiment, and shows the bench with the panel.</summary>
        void Begin(Lab.Experiment experiment)
        {
            e = experiment; exam = e.Kind == Lab.Kind.Exam; reread = counted = false; shownAt = -1; say = null; ticks.Clear(); orders.Clear(); fills.Clear(); gapAt.Clear(); branch = BranchOf(e);
            name.text = Maths ? $"SKYLearnIQ {branch} lab" : "SKYLearnIQ virtual lab"; back.text = exam ? "All exam problems" : Maths ? "All activities" : "All experiments";
            Show(home, false); Show(body, true); Show(back, true);
            controlsKey = tableKey = questionsKey = readingsKey = null;
            fields.Clear(); prepare.Clear(); questions.Clear();
        }

        void Lines(string heading, IEnumerable<string> lines)
        {
            var some = lines.ToArray();
            if (some.Length == 0) return;
            Words(prepare, "small-title", Display, heading);
            foreach (var l in some) Rich(prepare, "sheet", null, l);
        }

        public void Tab(string to)
        {
            if (tab == to && tabs.childCount > 0 && to == "do") return;
            tab = to;
            tabs.Clear();
            foreach (var (id, name) in sitting ? new[] { ("questions", "Questions"), ("do", "Scene") } : new[] { ("prepare", exam ? "Problem" : Maths ? "Start" : "Prepare"), ("do", exam ? "Scene" : Maths ? "Explore" : e.Kind == Lab.Kind.Demonstration ? "Watch" : "Experiment"), ("questions", "Questions") })
                Press(tabs, "choice", () => Tab(id), name).EnableInClassList("chosen", id == tab);
            Show(prepare, tab == "prepare"); Show(work, tab == "do"); Show(questions, tab == "questions");
            scroll.scrollOffset = Vector2.zero;
        }

        /// <summary>Brings the panel up to date. Idle says that only time passed. Only what changed is built again, so sliders and typing aren't disturbed.</summary>
        public void Refresh(bool idle = false)
        {
            if (e == null) return;
            if (e.Finished && !counted) { counted = true; if (Starred && !sitting) Progress.Add(e); }
            Set(message, e.Message); Set(formula, e.Formula?.Invoke() ?? "");
            if (say != null) Set(say, e.Message);
            ShowReadings();
            ShowControls();
            ShowTable();
            var g = e.Graph();
            Show(graph, g != null);
            if (g != null) graph.Show(g.Draw());
            if (Writing && !idle) KeptLines();
            string key = $"{e.QuestionsOpen} {(e.QuestionsOpen ? 0 : e.Table.Rows.Count)} {string.Join(",", e.Questions.Select(q => q.Codes.Count + q.Feedback.Length))}"; foreach (var u in used) u();
            if (key != questionsKey) { questionsKey = key; ShowQuestions(); }
        }

        void ShowReadings()
        {
            string key = string.Join("|", e.Readings.Select(r => r.Name));
            if (key != readingsKey)
            {
                readingsKey = key; readings.Clear();
                foreach (var r in e.Readings) { var b = Box(readings, "reading"); b.pickingMode = PickingMode.Ignore; Words(b, "reading-name", null, r.Name); Rich(b, "reading-value", Bold); }
            }
            for (int i = 0; i < e.Readings.Count; i++) ((MathsText)readings[i][1]).Text = e.Readings[i].Value();
        }

        void ShowControls()
        {
            var seen = e.Controls.Where(c => c.Visible() && !c.InScene).ToList();
            string key = string.Join("|", seen.Select(c => c.Id));
            if (key != controlsKey) { controlsKey = key; controls.Clear(); refresh.Clear(); foreach (var c in seen) refresh[c.Id] = Build(controls, c); }
            foreach (var r in refresh.Values) r();
        }

        /// <summary>Builds one control, and returns what brings it up to date.</summary>
        Action Build(VisualElement place, Lab.LabControl c)
        {
            var box = Box(place, "setting");
            if (c is Lab.LabSlider s)
            {
                var line = Box(box, "line");
                var name = Rich(line, "dial-label"); var value = Words(line, "value", Display); var dial = new Dial();
                dial.Changed += v => { s.Set(v); Refresh(); };
                box.Add(dial);
                return () => { name.Text = s.Label; value.text = Lab.Notation.Words(s.Text); dial.Show(s.Min, s.Max, s.Step, s.Value); box.SetEnabled(s.Enabled()); };
            }
            if (c is Lab.LabChoice h)
            {
                var name = Rich(box, "dial-label"); var row = Box(box, "choices"); row.AddToClassList("wrap");
                var buttons = h.Options.Select((o, i) => PressRich(row, "choice", () => { h.Set(i); Refresh(); }, o)).ToArray();
                return () => { Set(name, h.Label); box.SetEnabled(h.Enabled()); for (int i = 0; i < buttons.Length; i++) buttons[i].EnableInClassList("chosen", i == h.Index); };
            }
            if (c is Lab.LabButton p)
            {
                var b = Press(box, p.Main ? "main" : "plain", () => { p.Press(); Refresh(); });
                return () => { b.text = p.Caption; b.SetEnabled(p.Enabled()); };
            }
            return () => { };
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
            foreach (var c in t.Columns) Rich(head, "cell", Bold, c.Heading);
            Box(head, "delete");
            for (int i = 0; i < t.Rows.Count; i++)
            {
                int row = i; var line = Box(table, "row");
                for (int j = 0; j < t.Columns.Length; j++) Rich(line, "cell", null, t.Show(i, j));
                if (e.CanDelete) Press(line, "delete", () => { e.DeleteRow(row); Refresh(); }, "×"); else Box(line, "delete");
            }
        }

        void ShowQuestions()
        {
            var typed = fields.ToDictionary(f => f.Key, f => f.Value.value);
            questions.Clear(); fields.Clear(); used.Clear(); say = null;
            if (!e.QuestionsOpen)
            {
                Words(questions, "brief", null, $"Record {e.Table.Needed} {(e.Table.Needed == 1 ? "row" : "rows")} of results first. You have {e.Table.Rows.Count}.");
                return;
            }
            if (sitting) PaperProblem();
            else if (e is Lab.ExamProblem problem)
            {
                Press(questions, "plain", () => { reread = !reread; ShowQuestions(); }, reread ? "Hide the problem" : "Read the problem again");
                if (reread) foreach (var p in problem.Paragraphs) Rich(questions, "brief", null, p);
            }
            for (int i = 0; i < e.Questions.Count; i++)
            {
                int n = i; var q = e.Questions[i]; var box = Box(questions, "question");
                Rich(box, "brief", null, $"{(q.Number != "" ? q.Number : i + 1 + ".")} {q.Ask} ({q.Marks})");
                if (q.Show != null) Press(box, "plain", () => { shownAt = n; q.Show(); ShowQuestions(); }, "Show me in the scene");
                if (q.Uses.Length > 0 && !q.Closed)
                {
                    var uses = Box(box, "uses"); foreach (var c in e.Controls.Where(c => q.Uses.Contains(c.Id))) { var own = Box(uses, "part"); var bring = Build(own, c); void Bring() { Show(own, c.Visible()); bring(); } Bring(); used.Add(Bring); }
                }
                if (q.Reply != null) TypedLine(box, q, i, typed);
                else if (q.Steps != null) StepLines(box, q, i);
                else if (q.Gaps != null) GapRows(box, q, i);
                else if (q.Check != null) { if (Writing) Words(box, "note", null, "Your drawing counts as it stands in the scene."); else if (!q.Closed) Press(box, "main", () => { q.CheckDrawing(); Refresh(); }, "Check my drawing"); }
                else if (q.IsNumber)
                {
                    var row = Box(box, "type");
                    var field = new TextField { value = q.Closed || !typed.TryGetValue(i, out var old) ? q.Typed : old };
                    field.AddToClassList("field"); field.SetEnabled(!q.Closed);
                    row.Add(field); Words(row, "unit", null, q.Unit);
                    fields[i] = field;
                    if (Writing) Typing(field, q);
                    else if (!q.Closed) Press(row, "check", () => { q.Type(field.value); Refresh(); }, "Check");
                }
                else if (q.IsMany)
                {
                    if (!ticks.TryGetValue(i, out var mine)) ticks[i] = mine = new HashSet<int>(q.Chosen);
                    for (int k = 0; k < q.Options.Length; k++)
                    {
                        int option = k; Button b = null;
                        b = PressRich(box, "option", () => { if (!mine.Remove(option)) mine.Add(option); if (Writing) Keep(() => q.Choose(mine)); b.EnableInClassList("chosen", mine.Contains(option)); }, q.Options[k] + (q.Closed && q.Rights.Contains(k) ? "  (correct)" : ""));
                        b.EnableInClassList("chosen", mine.Contains(k)); b.SetEnabled(!q.Closed);
                    }
                    if (!q.Closed && !Writing) Press(box, "main", () => { q.Choose(mine); Refresh(); }, "Check");
                }
                else for (int k = 0; k < q.Options.Length; k++)
                {
                    int option = k;
                    var b = PressRich(box, "option", () => { if (Writing) { Keep(() => q.Pick(option)); ShowQuestions(); } else { q.Pick(option); Refresh(); } }, (q.IsSolution ? $"Line {k + 1}:  " : "") + q.Options[k] + (q.Closed && k == q.Right ? "  (correct)" : ""));
                    b.EnableInClassList("chosen", k == q.Picked); b.SetEnabled(!q.Closed);
                }
                if (Writing) KeptLine(box, q, n); else if (sitting) Given(box, q);
                void Say() { if (shownAt == n) say = Rich(box, "message", null, e.Message); }
                if (q.Feedback == "") { Say(); continue; }
                var answer = Box(box, "result");
                if (q.Closed) answer.AddToClassList(q.Got > 0 ? "good" : "bad"); else answer.AddToClassList("hint");
                Rich(answer, "why", null, q.Feedback);
                if (!q.Closed) { Say(); continue; }
                Words(answer, "earned", Bold, $"{q.Got} of {q.Marks} {(q.Marks == 1 ? "mark" : "marks")}");
                foreach (var line in q.Working()) Rich(answer, "work", null, line);
                if (q.Prove != null) Press(box, "plain", () => { shownAt = n; q.Prove(); ShowQuestions(); }, "See why in the scene");
                Say();
            }
            if (sitting) { PaperTurn(); return; }
            if (!e.Finished) return;
            Words(questions, "percent", Display, e.Percent + "%");
            Words(questions, "sum", Bold, $"{e.Got} of {e.Total} marks");
            var copied = new Label(); copied.AddToClassList("note");
            Press(questions, "main", () => { Copied?.Invoke(e.Report()); copied.text = "Copied. Paste it into a message to your teacher."; }, "Copy my results");
            Press(questions, "plain", () => Again?.Invoke(), "Do it again with new values");
            questions.Add(copied);
            if (!Starred) return;
            var star = Progress.Now.Star(e.Topic); StarLine(questions, star, $"{star.Topic}: {star.Say}{(Progress.Keeps ? "" : " " + NotKept)}");
            Press(questions, "extra-page", () => ToProgress?.Invoke(), "My progress");
        }

        // ---- the answers of mathematics
        /// <summary>A line to type, the signs that a phone hides, and what the learner wrote in real notation.</summary>
        void TypedLine(VisualElement box, Lab.Question q, int i, Dictionary<int, string> typed)
        {
            var row = Box(box, "type"); var field = new TextField { value = q.Closed || !typed.TryGetValue(i, out var old) ? q.Typed : old };
            field.AddToClassList("field"); field.AddToClassList("long"); field.SetEnabled(!q.Closed); row.Add(field); Words(row, "unit", null, q.Unit); fields[i] = field;
            if (Writing) Typing(field, q);
            else if (!q.Closed) Press(row, "check", () => { q.Type(field.value); Refresh(); }, "Check");
            string Seen(string t) => string.IsNullOrWhiteSpace(t) ? "" : $"You wrote: `{t.Replace("`", "")}`";
            var see = Rich(box, "typed", null, !q.Closed ? field.value == "" ? "Write " + q.Reply.Hint + "." : Seen(field.value) : q.Got == q.Marks ? "" : $"Right answer: `{q.Reply.Model}`");
            if (q.Closed) return;
            field.RegisterValueChangedCallback(c => see.Text = Seen(c.newValue));
            var keys = Box(box, "choices"); keys.AddToClassList("wrap");
            foreach (var k in q.Reply.Keys)
            {
                string add = k == "or" ? " or " : k == "√" ? "√(" : k; Button b = null;
                b = Press(keys, "sign", () => { int at = Mathf.Clamp(field.cursorIndex, 0, field.value.Length); field.value = field.value.Insert(at, add); field.Focus(); field.SelectRange(at + add.Length, at + add.Length); }, k); b.focusable = false;
            }
        }

        void StepLines(VisualElement box, Lab.Question q, int i)
        {
            if (!orders.TryGetValue(i, out var mine)) orders[i] = mine = new List<int>(q.Placed);
            var show = q.Closed ? q.Steps.Model.ToList() : mine; Words(box, "note", null, q.Closed ? "The solution" : mine.Count == 0 ? "Your solution: tap the lines below in the right order." : "Your solution. Tap a line to take it out.");
            for (int n = 0; n < show.Count; n++) { int line = show[n]; var b = PressRich(box, "option", () => { mine.Remove(line); if (Writing) Keep(() => q.Place(mine)); ShowQuestions(); }, $"{n + 1}.  {q.Steps.Shown[line]}"); b.AddToClassList("chosen"); b.SetEnabled(!q.Closed); }
            if (q.Closed) return;
            var left = Enumerable.Range(0, q.Steps.Shown.Length).Except(mine).ToList(); if (left.Count > 0) Words(box, "note", null, "Lines to use");
            foreach (int line in left) PressRich(box, "option", () => { mine.Add(line); if (Writing) Keep(() => q.Place(mine)); ShowQuestions(); }, q.Steps.Shown[line]);
            if (!Writing) Press(box, "main", () => { q.Place(mine); Refresh(); }, "Check");
        }

        void GapRows(VisualElement box, Lab.Question q, int i)
        {
            var g = q.Gaps; if (!fills.TryGetValue(i, out var mine)) fills[i] = mine = (int[])g.Picks.Clone();
            bool Open(int k) => !q.Closed && g.Marks[k] != 1; int now = gapAt.TryGetValue(i, out int saved) && Open(saved) ? saved : Enumerable.Range(0, mine.Length).Where(k => Open(k) && mine[k] < 0).DefaultIfEmpty(-1).First();
            void Line(string[] cells, Font font)
            {
                var row = Box(box, "row");
                foreach (var c in cells)
                {
                    var cell = Box(row, "cell"); cell.AddToClassList("gap-cell");
                    var parts = System.Text.RegularExpressions.Regex.Split(c, @"\[(\d+)\]");
                    for (int p = 0; p < parts.Length; p++)
                    {
                        if (p % 2 == 0) { if (parts[p] != "") Rich(cell, "gap-text", font, parts[p].Trim()); continue; }
                        int k = int.Parse(parts[p]), v = q.Closed ? g.All[k].Right : mine[k]; var b = PressRich(cell, "gap", () => { gapAt[i] = k; ShowQuestions(); }, v >= 0 ? g.All[k].Options[v] : "?");
                        b.EnableInClassList("chosen", k == now); b.EnableInClassList("good", g.Marks[k] == 1); b.EnableInClassList("bad", g.Marks[k] == -1 && (q.Closed || mine[k] == g.Picks[k])); b.SetEnabled(Open(k));
                    }
                }
            }
            if (g.Heads.Any(h => h != "")) Line(g.Heads, Bold);
            foreach (var r in g.Rows) Line(Lab.Gaps.Columns(r), null);
            if (now >= 0)
            {
                Words(box, "note", null, "Choose for the open gap");
                for (int k = 0; k < g.All[now].Options.Length; k++)
                { int pick = k, gap = now; var b = PressRich(box, "option", () => { mine[gap] = pick; if (Writing) Keep(() => q.Fill(mine)); int next = Array.FindIndex(mine, v => v < 0); gapAt[i] = next < 0 ? gap : next; ShowQuestions(); }, g.All[now].Options[k]); b.EnableInClassList("chosen", mine[now] == k); }
            }
            if (!q.Closed && !Writing) Press(box, "main", () => { q.Fill(mine); Refresh(); }, "Check");
        }
    }
}
