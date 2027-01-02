using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Quest.Lab
{
    /// <summary>One question of a mock paper with its own numbers: QUESTION 3 is Number 3, and its parts are 3.1, 3.2 …</summary>
    public class PaperPart
    {
        public int Number { get; internal set; }
        /// <summary>
        /// The problem with its scene, opened with its own seed. Its Questions are those that the paper asks, with the numbers of the paper. After the paper is
        /// handed in, this is an exam problem that is finished: Id, Seed, and for each question Concept, Level, Marks, Got and Codes.
        /// </summary>
        public ExamProblem Problem { get; internal set; }
        public string Topic => Problem.Topic;
        public IReadOnlyList<Question> Questions => Problem.Questions;
        public int Marks => Problem.Total;
        public int Got => Problem.Got;

        internal Question[] All;                    // with those that the paper leaves out, in the order of the problem
        internal string[] Asked;                    // the numbers in the problem of those that it asks, without "1."
        internal readonly Dictionary<Question, string> Blank = new Dictionary<Question, string>();
    }

    /// <summary>
    /// A practice paper of 150 marks (Grade 12) or 75 marks (Grade 9), put together from the exam problems, and in Grade 9 from a bank of short questions too. The learner answers, may change every answer, and hands it in once. Until then nothing is marked
    /// and nothing is shown. See "Mock papers" in docs/maths-authoring.md.
    /// </summary>
    public class MockPaper
    {
        public const double Time = 3 * 60 * 60;
        public const string Notice = "This is a practice paper made by SKYLearnIQ. It is not a paper of the Department of Basic Education.";

        public int Number { get; private set; }
        /// <summary>12 or 9.</summary>
        public int Grade { get; private set; } = 12;
        /// <summary>The time and the marks of a whole paper of a grade.</summary>
        public static double TimeOf(int grade) => grade == 9 ? Grade9Paper.Time : Time;
        public static int MarksOf(int grade) => grade == 9 ? Grade9Paper.Marks : PaperPlan.Marks;
        public int Seed { get; private set; }
        public PaperPart[] Parts { get; private set; } = new PaperPart[0];
        /// <summary>The seconds that are left.</summary>
        public double Left { get; private set; } = Time;
        /// <summary>The paper is handed in and marked. It can't be changed any more.</summary>
        public bool Done { get; private set; }
        /// <summary>The time was over before the learner handed it in.</summary>
        public bool TimeUp => Done && Left <= 0;

        public string Title => $"{MathsShelves.FieldOf(Grade)}: practice paper {Number}";
        /// <summary>The time that is left, as 2:59:59.</summary>
        public string Clock { get { int s = (int)Math.Ceiling(Left); return $"{s / 3600}:{s / 60 % 60:00}:{s % 60:00}"; } }
        public IEnumerable<Question> Questions => Parts.SelectMany(p => p.Questions);
        public int Total => Parts.Sum(p => p.Marks);
        public int Got => Parts.Sum(p => p.Got);
        public int Percent => Total == 0 ? 0 : (int)Math.Round(100.0 * Got / Total, MidpointRounding.AwayFromZero);
        /// <summary>How many questions have an answer, right or wrong.</summary>
        public int Answered { get { KeepDrawings(); return Questions.Count(q => q.Answered); } }
        /// <summary>The number that this paper has in the learner's Progress, or 0 before AddTo.</summary>
        public int Kept { get; private set; }

        MockPaper() { }

        /// <summary>Paper 1 or 2 of Grade 12 or Grade 9. The same seed gives the same paper.</summary>
        public static MockPaper Make(int paper, int seed, int grade = 12)
        {
            if (paper != 1 && paper != 2) throw new ArgumentException("There is a Paper 1 and a Paper 2."); if (grade != 12 && grade != 9) throw new ArgumentException("There are no mock papers for Grade " + grade);
            var random = new Random(unchecked(seed * 31 + paper)); var made = new MockPaper { Number = paper, Seed = seed, Grade = grade, Left = TimeOf(grade) };
            if (grade == 9) { made.Parts = Grade9Paper.Choose(paper, random).Select((c, i) => Part(i + 1, c.id, c.seed, c.numbers)).ToArray(); return made; }
            made.Parts = PaperPlan.Choose(paper, random).Select((c, i) => Part(i + 1, c.id, random.Next(1, 1000000), c.numbers)).ToArray();
            return made;
        }

        internal static PaperPart Part(int number, string id, int seed, string[] asked)
        {
            var e = Plan.Open(id, seed); if (e == null) return null;
            var part = new PaperPart { Number = number, Problem = e, All = e.Questions.ToArray(), Asked = asked };
            if (asked.Length == 0 || asked.Distinct().Count() != asked.Length || asked.Any(a => part.All.All(q => q.Number != "1." + a))) return null;
            var names = Renumber(number, part.All.Select(q => q.Number).Where(n => asked.Contains(n.Substring(2))));
            e.Seal(t => Rename(t, names));
            foreach (var q in part.All)
            {
                if (!asked.Contains(q.Number.Substring(2))) { e.Questions.Remove(q); continue; }
                q.Number = names[q.Number]; if (q.Check == null) continue;
                string blank = part.Blank[q] = PaperDrawing.Read(e, q); q.ReadDrawing = () => { string now = PaperDrawing.Read(e, q); return now == blank ? "" : now; }; q.ClearDrawing = () => PaperDrawing.Write(e, q, blank);
            }
            return part;
        }

        /// <summary>The new number of each question, and of the groups that they stand in: without 1.2, question 1.3.1 becomes 4.2.1 and 1.3 becomes 4.2.</summary>
        static Dictionary<string, string> Renumber(int paper, IEnumerable<string> numbers)
        {
            var names = new Dictionary<string, string> { ["1"] = paper.ToString(CultureInfo.InvariantCulture) }; var children = new Dictionary<string, int>();
            foreach (string n in numbers)
                for (int dot = n.IndexOf('.'); dot >= 0;)
                {
                    string parent = n.Substring(0, dot); dot = n.IndexOf('.', dot + 1); string node = dot < 0 ? n : n.Substring(0, dot);
                    if (names.ContainsKey(node)) continue;
                    children.TryGetValue(parent, out int count); children[parent] = ++count; names[node] = names[parent] + "." + count;
                }
            return names;
        }

        static readonly Regex Named = new Regex(@"(\b[Qq]uestion )?(?<![\d,.])1(\.\d)+(?!\d)");
        /// <summary>Gives the questions that a text names their numbers in the paper. A number in mathematics, between ` signs, is never the number of a question.</summary>
        static string Rename(string text, Dictionary<string, string> names)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf("1.", StringComparison.Ordinal) < 0) return text;
            var part = text.Split('`');
            for (int i = 0; i < part.Length; i += 2) part[i] = Named.Replace(part[i], m => names.TryGetValue(m.Value.Substring(m.Groups[1].Length), out string name) ? m.Groups[1].Value + name : "a question that is not in this paper");
            return string.Join("`", part);
        }

        // ---- writing
        /// <summary>Real seconds that passed while the paper was open. When no time is left, the paper is handed in.</summary>
        public void Tick(double seconds)
        {
            if (Done || !(seconds > 0)) return;
            Left = Math.Max(0, Left - seconds); if (Left <= 0) HandIn();
        }

        /// <summary>A drawing counts as it stands in the scene, also when the learner didn't press the button under the question.</summary>
        void KeepDrawings() { if (!Done) foreach (var q in Questions) if (q.Check != null) q.CheckDrawing(); }

        /// <summary>Marks every question in order, and opens the memo, the scenes, Show and Prove.</summary>
        public void HandIn()
        {
            if (Done) return;
            KeepDrawings(); Done = true;
            foreach (var part in Parts)
            {
                var e = part.Problem; e.Unseal();
                foreach (var q in part.All)
                {
                    if (!e.Questions.Contains(q)) q.KeepModel(); else if (q.Check != null && q.Answered) PaperDrawing.Ready(e, q, Array.IndexOf(part.All, q), part.All.Length);
                    q.Open();
                }
                e.Step(0); e.Message = "";
            }
        }

        // ---- the results
        /// <summary>
        /// Keeps every problem of a marked paper in the learner's Progress, for the stars and the weak concepts, and gives the number that the paper has there. Before the
        /// paper is handed in it keeps nothing and gives 0. A second call adds nothing, also after ToText and FromText: so call ToText after it.
        /// </summary>
        public int AddTo(Progress progress, DateTime day)
        {
            if (!Done || Kept > 0) return Kept;
            if (progress.Grade != Grade) return 0;
            Kept = progress.NextPaper; foreach (var p in Parts) progress.Add(p.Problem, day, Kept); return Kept;
        }

        /// <summary>The marks of each topic, in the order of the paper.</summary>
        public (string name, int got, int marks)[] Topics
        {
            get
            {
                var rows = Parts.SelectMany(p => p.Questions.Select(q => (topic: TopicOf(p, q), q))).GroupBy(x => x.topic).Select(g => (g.Key, g.Sum(x => x.q.Got), g.Sum(x => x.q.Marks)));
                return (Grade == 12 ? rows : rows.OrderBy(r => MathsShelves.Of(Grade).Order(r.Key))).ToArray();
            }
        }
        /// <summary>A section with short questions has questions on all the topics of its paper.</summary>
        static string TopicOf(PaperPart p, Question q) => p.Problem is Grade9Section ? Grade9Bank.Find(q.Concept).Topic : p.Topic;
        static readonly string[] LevelNames = { "Knowledge", "Routine procedures", "Complex procedures", "Problem solving" };
        /// <summary>The marks at each of the four levels of the exam guidelines.</summary>
        public (string name, int got, int marks)[] Levels => LevelNames.Select((n, i) => (n, Questions.Where(q => q.Level == i + 1).Sum(q => q.Got), Questions.Where(q => q.Level == i + 1).Sum(q => q.Marks))).ToArray();

        /// <summary>The result for the learner, in plain words. While the paper is being written it has no marks.</summary>
        public string Result()
        {
            var lines = new List<string> { "SKYLearnIQ. " + Title, Notice };
            if (!Done) { lines.Add($"{Answered} of {Questions.Count()} questions have an answer. {Clock} is left."); return string.Join("\n", lines); }
            string Row((string name, int got, int marks) r) => $"{r.name}: {r.got} out of {r.marks}";
            if (TimeUp) lines.Add("The time was over, so the paper was handed in.");
            lines.Add($"You got {Got} out of {Total} marks. That is {Percent}%.");
            int empty = Questions.Count(q => !q.Answered); if (empty > 0) lines.Add(empty == 1 ? "One question has no answer." : $"{empty} questions have no answer.");
            lines.Add(""); lines.Add("Marks for each topic"); lines.AddRange(Topics.Select(Row));
            lines.Add(""); lines.Add("Marks for each level"); lines.AddRange(Levels.Select(Row));
            lines.Add(""); lines.Add("Marks for each question"); foreach (var p in Parts) lines.Add($"Question {p.Number}, {p.Problem.Title}: {p.Got} out of {p.Marks} (" + string.Join(", ", p.Questions.Select(q => $"{q.Number}: {q.Got}/{q.Marks}")) + ")");
            lines.Add("");
            var weak = Topics.OrderBy(t => (double)t.got / t.marks).First();
            lines.Add(Got == Total ? "Every answer is right. Do another paper with new numbers when you want to practise again." : $"Read the memo of each question where you lost marks. Then practise {weak.name} first: there you lost the largest part of the marks.");
            lines.Add("These marks are for this practice paper only. They don't say what you will get in the exam.");
            return string.Join("\n", lines);
        }

        // ---- stop and carry on later
        const string Head = "SKYLearnIQ mock paper 1";
        static string Int(int n) => n.ToString(CultureInfo.InvariantCulture);
        static string List(IEnumerable<int> all) => string.Join(",", all.Select(Int));
        static bool Whole(string s, out int n) => int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out n);

        /// <summary>The whole paper as a text for the learner's own device: which paper it is, its problems and seeds, the answers so far and the time that is left.</summary>
        public string ToText()
        {
            KeepDrawings();
            var lines = new List<string> { Head, $"paper {Int(Number)} {Int(Seed)} {Int((int)Math.Ceiling(Left))} {(Done ? 1 : 0)} {Int(Kept)}{(Grade == 12 ? "" : " " + Int(Grade))}" };
            foreach (var p in Parts)
            {
                lines.Add($"part {p.Problem.Id} {Int(p.Problem.Seed)} {string.Join(" ", p.Asked)}");
                foreach (var q in p.Questions) if (q.Answered) lines.Add($"answer {q.Number} {Pack(q)}");
            }
            string text = string.Join("\n", lines); return text + "\nend " + Sum(text);
        }

        /// <summary>The paper of a saved text, or null when the text is damaged or its problems have changed. It never throws.</summary>
        public static MockPaper FromText(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length > 200000) return null;
            text = text.Replace("\r", "").TrimEnd(); int end = text.LastIndexOf("\nend ", StringComparison.Ordinal); if (end < 0 || Sum(text.Substring(0, end)) != text.Substring(end + 5)) return null;
            var lines = text.Substring(0, end).Split('\n'); if (lines.Length < 3 || lines[0] != Head) return null;
            var first = lines[1].Split(' '); int grade = 12; if (first.Length == 7 && !(Whole(first[6], out grade) && grade == 9)) return null;
            if (first.Length < 6 || first.Length > 7 || first[0] != "paper" || !Whole(first[1], out int number) || number < 1 || number > 2 || !Whole(first[2], out int seed) || !Whole(first[3], out int left) || left < 0 || left > TimeOf(grade) || first[4] != "0" && first[4] != "1" || !Whole(first[5], out int kept) || kept < 0 || kept > 0 && first[4] == "0") return null;
            var paper = new MockPaper { Number = number, Seed = seed, Grade = grade, Left = left, Kept = kept }; var parts = new List<PaperPart>(); var answers = new List<(string number, string value)>();
            foreach (string line in lines.Skip(2))
            {
                var w = line.Split(' ');
                if (w[0] == "part" && w.Length > 3 && parts.Count < 20 && Whole(w[2], out int own) && own > 0 && Part(parts.Count + 1, w[1], own, w.Skip(3).ToArray()) is PaperPart p) parts.Add(p);
                else if (w[0] == "answer" && w.Length == 3) answers.Add((w[1], w[2]));
                else return null;
            }
            paper.Parts = parts.ToArray(); if (paper.Total != MarksOf(grade) || parts.Any(p => p.Problem.SchoolGrade != grade || p.Problem.PaperNumber != number)) return null;
            foreach (var (n, value) in answers) { var p = parts.FirstOrDefault(x => x.Questions.Any(q => q.Number == n)); if (p == null || !Unpack(p, p.Questions.First(q => q.Number == n), value)) return null; }
            if (first[4] == "1" || left == 0) paper.HandIn();
            return paper;
        }

        static string Pack(Question q) => q.Reply != null || q.IsNumber ? Hide(q.Typed) : q.Steps != null ? List(q.Placed) : q.Gaps != null ? List(q.Gaps.Picks) : q.Check != null ? q.Drawing : q.IsMany ? List(q.Chosen) : Int(q.Picked);

        static bool Unpack(PaperPart part, Question q, string value)
        {
            if (q.Reply != null || q.IsNumber) { string typed = Seek(value); if (typed == null) return false; q.Type(typed); return true; }
            if (q.Check != null) { bool done = PaperDrawing.Write(part.Problem, q, value); q.CheckDrawing(); return done; }
            var all = new List<int>(); foreach (string s in value.Split(',')) { if (!Whole(s, out int n)) return false; all.Add(n); }
            if (q.Steps != null) q.Place(all); else if (q.Gaps != null) q.Fill(all); else if (q.IsMany) q.Choose(all); else q.Pick(all[0]);
            return true;
        }

        /// <summary>A typed answer as letters and digits only: every other character is ~ and four digits.</summary>
        static string Hide(string s)
        {
            var t = new StringBuilder(); foreach (char c in s) if (c < 128 && char.IsLetterOrDigit(c)) t.Append(c); else t.Append('~').Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
            return t.ToString();
        }
        static string Seek(string s)
        {
            var t = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != '~') { t.Append(s[i]); continue; }
                if (i + 4 >= s.Length || !int.TryParse(s.Substring(i + 1, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int c)) return null;
                t.Append((char)c); i += 4;
            }
            return t.ToString();
        }
        /// <summary>A small sum over the text, to notice when a part of it is lost or changed.</summary>
        static string Sum(string s) { uint h = 2166136261; foreach (char c in s) h = unchecked((h ^ c) * 16777619); return h.ToString("x8", CultureInfo.InvariantCulture); }
    }

    /// <summary>
    /// Reads a drawing from the controls of its question, and draws it again. The controls are sliders, and mostly a choice "point" that says which point the sliders move.
    /// </summary>
    static class PaperDrawing
    {
        const string Point = "point";
        static LabChoice Picker(Experiment e, Question q) => q.Uses.Contains(Point) ? e.Controls.OfType<LabChoice>().First(c => c.Id == Point) : null;
        static LabSlider[] Sliders(Experiment e, Question q) => q.Uses.Select(id => e.Controls.FirstOrDefault(c => c.Id == id)).OfType<LabSlider>().ToArray();

        /// <summary>The places of all the sliders for each point, such as 1.5,2;3,0.</summary>
        public static string Read(Experiment e, Question q)
        {
            var pick = Picker(e, q); var sliders = Sliders(e, q); string Row() => string.Join(",", sliders.Select(s => Math.Round(s.Value, 6).ToString("R", CultureInfo.InvariantCulture)));
            if (pick == null) return Row();
            int now = pick.Index; var rows = new string[pick.Options.Length]; pick.Set(rows.Length - 1);
            for (int i = 0; i < rows.Length; i++) { pick.Set(i); rows[i] = Row(); }
            pick.Set(now); return string.Join(";", rows);
        }

        public static bool Write(Experiment e, Question q, string drawing)
        {
            var pick = Picker(e, q); var sliders = Sliders(e, q); var rows = drawing.Split(';'); if (rows.Length != (pick == null ? 1 : pick.Options.Length)) return false;
            var values = new List<double[]>();
            foreach (string row in rows)
            {
                var parts = row.Split(','); if (parts.Length != sliders.Length) return false; var v = new double[parts.Length];
                for (int i = 0; i < v.Length; i++) if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out v[i]) || double.IsNaN(v[i]) || double.IsInfinity(v[i])) return false;
                values.Add(v);
            }
            for (int i = 0; i < rows.Length; i++) { pick?.Set(i); for (int k = 0; k < sliders.Length; k++) sliders[k].Set(values[i][k]); }
            pick?.Set(0); return true;
        }

        /// <summary>Before marking: turns the other choices of the scene to where this drawing is made. A copy of the problem that solves the question knows where that is.</summary>
        public static void Ready(Experiment e, Question q, int index, int count)
        {
            var twin = Plan.Open(e.Id, e.Seed); if (twin == null || twin.Questions.Count != count) return; twin.Questions[index].Solve();
            foreach (var c in twin.Controls.OfType<LabChoice>()) if (c.Id != Point && e.Controls.FirstOrDefault(x => x.Id == c.Id) is LabChoice mine) mine.Set(c.Index);
        }
    }
}
