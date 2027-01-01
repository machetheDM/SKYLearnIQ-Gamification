using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quest
{
    /// <summary>
    /// The learner's mock papers in files on this device: one open Paper 1, one open Paper 2 and the last results. Core/Lab/Maths/Papers has the rules.
    /// When the device can't keep a file, everything still works for this visit, and Keeps is false so that the screens can say so.
    /// </summary>
    public class LabPapers
    {
        [Serializable]
        public class Kept { public int number, seed, answered, count, got, total; public float left; public string day = "", text = ""; }
        [Serializable]
        class Results { public List<Kept> all = new List<Kept>(); }

        public bool Keeps { get; private set; } = true;
        readonly Kept[] open = new Kept[2];
        readonly Results done = new Results();
        public Kept Open(int number) => open[number - 1];
        public IReadOnlyList<Kept> Done => done.all;
        public readonly int Grade;
        string Place(string name) => Path.Combine(Application.persistentDataPath, (Grade == 12 ? "maths-paper-" : $"maths-{Grade}-paper-") + name + ".json");

        public LabPapers(int grade)
        {
            Grade = grade;
            for (int n = 1; n <= 2; n++) { var k = Read<Kept>(n.ToString()); if (k != null && k.number == n && !string.IsNullOrEmpty(k.text)) open[n - 1] = k; }
            done = Read<Results>("results") ?? done; if (done.all == null) done.all = new List<Kept>();
        }

        public void Save(Lab.MockPaper p)
        {
            open[p.Number - 1] = new Kept { number = p.Number, seed = p.Seed, answered = p.Answered, count = p.Questions.Count(), left = (float)p.Left, text = p.ToText() };
            Write(p.Number.ToString(), open[p.Number - 1]);
        }

        /// <summary>The paper is marked: it is no longer open, and it stands first in the results.</summary>
        public void Finish(Lab.MockPaper p)
        {
            done.all.RemoveAll(k => k.seed == p.Seed); done.all.Insert(0, new Kept { number = p.Number, seed = p.Seed, got = p.Got, total = p.Total, day = DateTime.Today.ToString("d MMMM yyyy", CultureInfo.InvariantCulture), text = p.ToText() });
            if (done.all.Count > 6) done.all.RemoveRange(6, done.all.Count - 6);
            Write("results", done); Drop(p.Number);
        }

        public void Drop(int number) { open[number - 1] = null; try { File.Delete(Place(number.ToString())); } catch (Exception x) { Failed(x); } }

        T Read<T>(string name) where T : class
        {
            try { return File.Exists(Place(name)) ? JsonUtility.FromJson<T>(File.ReadAllText(Place(name))) : null; }
            catch (ArgumentException) { return null; }          // a damaged file
            catch (Exception x) { Failed(x); return null; }
        }

        // The new text is complete before it takes the place of the old one.
        void Write(string name, object what)
        {
            try { string next = Place(name) + ".new"; File.WriteAllText(next, JsonUtility.ToJson(what)); File.Copy(next, Place(name), true); File.Delete(next); Keeps = true; }
            catch (Exception x) { Failed(x); }
        }

        void Failed(Exception x) { Keeps = false; Debug.LogWarning("The mock paper could not be kept: " + x.Message); }
    }

    /// <summary>The pages of the mock papers, the same as in the browser (web/lab/lab.js).</summary>
    public partial class LabScreen
    {
        readonly Dictionary<int, LabPapers> papers = new Dictionary<int, LabPapers>();
        LabPapers Papers { get { if (!papers.TryGetValue(MathsGrade, out var p)) papers[MathsGrade] = p = new LabPapers(MathsGrade); return p; } }
        public event Action<Lab.Experiment> Showed;     // a problem of a paper, or null for a page of text

        Lab.MockPaper paper;                            // the open one, or the one whose memo shows
        bool sitting, clockOn, noClock, mapOpen;        // sitting: the bench shows a problem of the paper
        int at;                                         // which problem
        float unsaved, calmFor;
        Action leave;                                   // where the button in the header goes, when it isn't the list
        VisualElement bar, turnBar, writeBar, map;
        Label clock, count, calm;
        Button hide, place, before, after;
        readonly List<(Lab.Question q, Label say, Button clear)> kept = new List<(Lab.Question, Label, Button)>();
        bool Writing => sitting && !paper.Done;
        const string NoRoom = "This device can't keep your paper. You can still write it now, but don't close the app before you are finished.";

        void BuildBar()
        {
            bar = Box(Root, "paper-bar"); Show(bar, false);
            writeBar = Box(bar, "paper-row"); clock = Words(writeBar, "clock", Display); hide = Press(writeBar, "extra-page", () => { noClock = !noClock; ShowBar(); }, "Hide");
            count = Words(writeBar, "paper-count"); Press(writeBar, "extra-page", ShowEnding, "Hand in");
            turnBar = Box(bar, "paper-row"); before = Press(turnBar, "extra-page", () => ShowPart(at - 1), "Previous"); place = Press(turnBar, "extra-page", () => { mapOpen = !mapOpen; ShowBar(); }); after = Press(turnBar, "extra-page", () => ShowPart(at + 1), "Next");
            calm = Words(bar, "message"); Show(calm, false);
            map = Scroller(bar); map.AddToClassList("paper-map"); Show(map, false);
        }

        /// <summary>Another page comes: the clock stops, and the paper is kept.</summary>
        void LeavePaper() { SavePaper(); sitting = clockOn = mapOpen = false; leave = null; Show(bar, false); }

        public void SavePaper() { if (!clockOn || paper == null || paper.Done) return; unsaved = 0; Papers.Save(paper); }

        static string Time(double seconds)
        {
            int m = (int)(seconds / 60); return m < 1 ? "less than a minute" : m < 60 ? $"{m} min" : m % 60 == 0 ? $"{m / 60} h" : $"{m / 60} h {m % 60} min";
        }

        /// <summary>A page of text for the papers, in place of the list.</summary>
        void PaperPage(string title, string backTo, Action goBack)
        {
            LeavePaper(); e = null; Showed?.Invoke(null); ListPage(); leave = goBack;
            name.text = $"SKYLearnIQ {branch} lab"; back.text = backTo; Show(back, backTo != ""); list.Clear(); homeScroll.scrollOffset = Vector2.zero; Words(list, "title", Display, title);
        }

        /// <summary>Shows a message first, because the work can take a few seconds.</summary>
        void Wait(string title, string say, Action work) { PaperPage(title, "", null); Words(list, "brief", null, say); Root.schedule.Execute(work).ExecuteLater(80); }

        // ---- the first page
        public void ShowPapers(string said = "")
        {
            PaperPage("Mock papers", exam ? "All exam problems" : "All activities", null);
            Words(list, "brief", null, "A mock paper is practice for the exam. It has the marks and the time of " + (MathsGrade == 12 ? "a real Mathematics paper." : $"many Grade {MathsGrade} November papers."));
            var (marks, minutes) = Lab.MockPaper.Facts(MathsGrade); string hours = minutes % 60 == 0 ? $"{minutes / 60} hours" : $"{minutes / 60} hour{(minutes < 120 ? "" : "s")} and {minutes % 60} minutes";
            foreach (var l in new[] { $"A paper has {marks} marks and takes {hours}. Keep a pen, paper and your calculator next to you.", "You write each paper once. You can change your answers until you hand it in.", "There are no hints. After you hand in, you see your marks and the memo with all the working.", "You can stop and go on later. The clock runs only while you write.", "Every new paper has other problems and new numbers." }) Words(list, "sheet", null, "•  " + l);
            if (said != "") Words(list, "message", null, said);
            if (!Papers.Keeps) Words(list, "message", null, NoRoom);
            for (int n = 1; n <= 2; n++)
            {
                int number = n; var open = Papers.Open(n); var box = Box(list, "question"); Words(box, "small-title", Display, "Paper " + n);
                Words(box, "sheet", null, string.Join("; ", all.Where(x => x.Subject == "Mathematics" && x.SchoolGrade == MathsGrade && x.PaperNumber == number).Select(x => x.Topic).Distinct()) + ".");
                if (open == null) { Press(box, "main", () => StartPaper(number), "Start Paper " + n); continue; }
                Press(box, "main", () => GoOn(number), $"Go on with Paper {n} ({Time(open.left)} left)"); Words(box, "note", null, $"{open.answered} of {open.count} questions have an answer.");
            }
            Words(list, "note", null, Lab.MockPaper.Notice);
            if (Papers.Done.Count == 0) return;
            Words(list, "small-title", Display, "Your last results");
            foreach (var r in Papers.Done.ToArray()) { var box = Box(list, "question"); Words(box, "card-name", Bold, $"Paper {r.number}: {r.got} of {r.total} marks"); Words(box, "note", null, r.day); Press(box, "plain", () => OpenResult(r), "Marks and memo"); }
        }

        void StartPaper(int number) => Wait($"Making Paper {number}…", "This can take a few seconds. The clock starts when your paper is on the screen.", () =>
        {
            paper = Lab.MockPaper.Make(number, UnityEngine.Random.Range(1, 1000000000), MathsGrade); Papers.Save(paper); ShowPart(0);
        });

        void GoOn(int number)
        {
            if (paper != null && !paper.Done && paper.Number == number) { ShowPart(at); return; }
            Wait($"Opening Paper {number}…", "Your answers are kept.", () =>
            {
                var p = Lab.MockPaper.FromText(Papers.Open(number).text);
                if (p == null) { Papers.Drop(number); ShowPapers("That paper can't be opened any more. You can start a new one."); return; }
                paper = p; if (p.Done) Finish(0); else ShowPart(0);
            });
        }

        void OpenResult(LabPapers.Kept r)
        {
            if (paper != null && paper.Done && paper.Seed == r.seed) { ShowResult(); return; }
            Wait($"Opening Paper {r.number}…", "This can take a few seconds.", () =>
            {
                var p = Lab.MockPaper.FromText(r.text); if (p == null) { ShowPapers("This paper can't be opened any more. The lab has changed since you wrote it."); return; }
                paper = p; ShowResult();
            });
        }

        // ---- writing, and the memo
        void ShowPart(int i, int question = -1)
        {
            if (i < 0 || i >= paper.Parts.Length) return;
            LeavePaper(); at = i; sitting = true; var part = paper.Parts[i]; Begin(part.Problem); counted = true; Showed?.Invoke(e);
            clockOn = !paper.Done; name.text = paper.Done ? $"Memo of Paper {paper.Number}" : $"Practice paper {paper.Number}"; back.text = paper.Done ? "My marks" : "Stop for now"; leave = paper.Done ? ShowResult : (Action)(() => ShowPapers());
            title.text = $"Question {part.Number} ({(paper.Done ? part.Got + " of " : "")}{part.Marks} marks)"; topic.text = part.Problem.Title;
            Show(bar, true); ShowBar(); Tab("questions"); Refresh(); if (question >= 0) ScrollTo(question);
        }

        void ScrollTo(int question)
        {
            if (tab != "questions") Tab("questions");
            questions.schedule.Execute(() => { var all = questions.Query(className: "question").ToList(); if (question < all.Count) scroll.ScrollTo(all[question]); }).ExecuteLater(60);
        }

        void ShowBar()
        {
            if (!sitting) return; bool done = paper.Done; Show(writeBar, !done); Show(clock, !noClock); hide.text = noClock ? "Show clock" : "Hide"; clock.text = paper.Clock;
            if (!done) count.text = $"{paper.Answered} of {paper.Questions.Count()} answered";
            place.text = $"Question {at + 1} of {paper.Parts.Length}"; before.SetEnabled(at > 0); after.SetEnabled(at < paper.Parts.Length - 1); Show(map, mapOpen); map.Clear(); if (!mapOpen) return;
            for (int k = 0; k < paper.Parts.Length; k++)
            {
                int part = k; var p = paper.Parts[k]; Words(map, "card-name", Bold, $"Question {p.Number} ({(done ? p.Got + " of " : "")}{p.Marks} marks)"); var row = Box(map, "choices"); row.AddToClassList("wrap");
                for (int j = 0; j < p.Questions.Count; j++)
                { int ask = j; var q = p.Questions[j]; Press(row, "sign", () => { mapOpen = false; if (part == at) { ShowBar(); ScrollTo(ask); } else ShowPart(part, ask); }, q.Number + (done || !q.Answered ? "" : q.CanRead ? " +" : " !")); }
            }
            if (!done) Words(map, "note", null, "+ has an answer. ! has an answer that we can't read.");
        }

        /// <summary>The problem stands above its questions.</summary>
        void PaperProblem()
        {
            kept.Clear(); var p = (Lab.ExamProblem)e; foreach (var l in p.Paragraphs) Rich(questions, "brief", null, l);
            if (p.DataSheet.Length == 0) return;
            Press(questions, "plain", () => { reread = !reread; ShowQuestions(); }, reread ? "Hide the information sheet" : "Information sheet"); if (reread) foreach (var l in p.DataSheet) Rich(questions, "sheet", null, l);
        }

        void PaperTurn()
        {
            if (at > 0) Press(questions, "plain", () => ShowPart(at - 1), "Previous question");
            if (at < paper.Parts.Length - 1) Press(questions, "main", () => ShowPart(at + 1), "Next question"); else if (paper.Done) Press(questions, "main", ShowResult, "Back to my marks"); else Press(questions, "main", ShowEnding, "Hand in");
        }

        void Typing(TextField field, Lab.Question q) => field.RegisterValueChangedCallback(c => { q.Type(c.newValue); field.schedule.Execute(KeptNow).ExecuteLater(500); });
        void Keep(Action answer) { answer(); KeptNow(); }
        void KeptNow() { if (!Writing) return; KeptLines(); SavePaper(); }

        void KeptLine(VisualElement box, Lab.Question q, int i)
        {
            var row = Box(box, "line"); var say = Words(row, "note");
            var clear = Press(row, "sign", () => { q.Clear(); orders.Remove(i); fills.Remove(i); gapAt.Remove(i); ticks.Remove(i); fields.Remove(i); ShowQuestions(); KeptNow(); }, "Clear");
            kept.Add((q, say, clear)); KeptSay(q, say, clear);
        }
        static void KeptSay(Lab.Question q, Label say, Button clear)
        {
            say.text = !q.Answered ? "No answer yet" : q.CanRead ? "Kept" : "We can't read this yet. Look at the brackets and the signs."; Show(clear, q.Answered);
        }
        void KeptLines()
        {
            foreach (var (q, _, _) in kept) if (q.Check != null) q.CheckDrawing();
            foreach (var (q, say, clear) in kept) KeptSay(q, say, clear); ShowBar();
        }

        /// <summary>In the memo: the learner's own lines or gaps, where the page shows only the right ones.</summary>
        void Given(VisualElement box, Lab.Question q)
        {
            if (q.Got == q.Marks || !q.Answered) return;
            if (q.Steps != null) { Words(box, "note", null, "Your answer"); foreach (int line in q.Placed) Rich(box, "sheet", null, q.Steps.Shown[line]); }
            if (q.Gaps == null) return;
            Words(box, "note", null, "Your answer");
            for (int k = 0; k < q.Gaps.All.Length; k++) { int v = q.Gaps.Picks[k]; var g = q.Gaps.All[k]; if (v != g.Right) Rich(box, "sheet", null, $"Gap {k + 1}: " + (v < 0 ? "empty" : "you chose " + g.Options[v]) + $". Right: {g.Options[g.Right]}"); }
        }

        // ---- the clock
        /// <summary>Real seconds that passed.</summary>
        public void Pass(float seconds)
        {
            if (!clockOn || paper == null || paper.Done) return;
            if (paper.Left - seconds <= 0) { Finish(paper.Left + 1); return; }
            double was = paper.Left; paper.Tick(seconds); clock.text = paper.Clock; bool Cross(int m) => was > m * 60 && paper.Left <= m * 60;
            if (Cross(5)) Calm("5 minutes left. Finish the answer you are busy with. What you have written is kept."); else if (Cross(30)) Calm("30 minutes left. Go on calmly. Your paper is handed in by itself when the time is over.");
            if (calmFor > 0 && (calmFor -= seconds) <= 0) Calm("");
            if ((unsaved += seconds) > 20) SavePaper();
        }
        void Calm(string say) { calmFor = say == "" ? 0 : 60; Set(calm, say); }

        // ---- handing in
        void ShowEnding()
        {
            PaperPage($"Hand in Paper {paper.Number}?", "Stop for now", () => ShowPapers());
            Words(list, "brief", null, $"You can't change your answers after that. You still have {Time(paper.Left)}.");
            void Numbers(string heading, string say, Func<Lab.Question, bool> which)
            {
                if (!paper.Questions.Any(which)) return;
                Words(list, "small-title", Display, heading); Words(list, "brief", null, say); var row = Box(list, "choices"); row.AddToClassList("wrap");
                for (int k = 0; k < paper.Parts.Length; k++) for (int j = 0; j < paper.Parts[k].Questions.Count; j++) { int part = k, ask = j; var q = paper.Parts[k].Questions[j]; if (which(q)) Press(row, "sign", () => ShowPart(part, ask), q.Number); }
            }
            int empty = paper.Questions.Count() - paper.Answered; if (empty == 0) Words(list, "brief", null, "Every question has an answer.");
            Numbers(empty == 1 ? "One question has no answer" : $"{empty} questions have no answer", "Tap a number to go to the question.", q => !q.Answered);
            Numbers("Answers that we can't read", "Look at the brackets and the signs. An answer that we can't read gets no marks.", q => q.Answered && !q.CanRead);
            Press(list, "plain", () => ShowPart(at), "No, go on writing"); Press(list, "main", () => Finish(0), "Yes, hand in");
            clockOn = true;
        }

        /// <summary>Marks the paper, keeps it in the progress once, and shows the result. Seconds is the time that was left, when the clock ends the paper.</summary>
        void Finish(double seconds)
        {
            Calm(""); var p = paper;
            Wait(seconds > 0 ? "The time is over." : "Marking your paper…", seconds > 0 ? "Your paper is handed in. We are marking it now." : "This can take a few seconds.", () =>
            {
                if (seconds > 0) p.Tick(seconds); p.HandIn(); Progress.Add(p); Papers.Finish(p); ShowResult();
            });
        }

        static readonly string[] Levels = { "facts, formulas and proofs that you learn", "steps that you have practised often", "longer problems with more than one idea", "new problems where you find the way yourself" };
        void ShowResult()
        {
            PaperPage($"Paper {paper.Number}: your marks", "Mock papers", () => ShowPapers()); at = 0;
            if (paper.TimeUp) Words(list, "message", null, "The time was over, so your paper was handed in.");
            Words(list, "title", Display, $"{paper.Got} of {paper.Total} marks ({paper.Percent}%)"); string result = paper.Result(); var lines = result.Split('\n'); foreach (var l in lines.Skip(lines.Length - 2)) Words(list, "brief", null, l);
            if (!Papers.Keeps) Words(list, "message", null, "This device can't keep your result. Copy it before you close the app.");
            var copied = new Label(); copied.AddToClassList("note"); Press(list, "main", () => { Copied?.Invoke(result); copied.text = "Copied. Paste it into a message."; }, "Copy my result"); list.Add(copied);
            Press(list, "extra-page", ShowProgress, "My progress");
            Words(list, "small-title", Display, "Each question, with the memo");
            for (int k = 0; k < paper.Parts.Length; k++) { int part = k; var p = paper.Parts[k]; var box = Box(list, "question"); Words(box, "card-name", Bold, $"Question {p.Number}: {p.Got} of {p.Marks} marks"); Words(box, "note", null, p.Problem.Title); Press(box, "plain", () => ShowPart(part), "Open the memo"); }
            Words(list, "small-title", Display, "Marks for each topic"); foreach (var (n, got, marks) in paper.Topics) Words(list, "sheet", null, $"{n}: {got} of {marks}");
            Words(list, "small-title", Display, "Marks for each level"); int level = 0; foreach (var (n, got, marks) in paper.Levels) Words(list, "sheet", null, $"{n} ({Levels[level++]}): {got} of {marks}");
            Words(list, "note", null, Lab.MockPaper.Notice);
        }
    }
}
