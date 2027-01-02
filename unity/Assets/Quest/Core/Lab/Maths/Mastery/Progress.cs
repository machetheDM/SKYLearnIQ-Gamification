using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Quest.Lab
{
    /// <summary>How far a learner is with the star of one topic.</summary>
    public class TopicStar
    {
        public string Topic = "";
        /// <summary>1 or 2: the paper that asks this topic.</summary>
        public int Paper;
        public bool Earned;
        /// <summary>Exam problems of this topic that count, from 0 to 2. Tried is how many problems the learner finished, and Best is the highest percentage.</summary>
        public int Good, Tried, Best;
        /// <summary>For the learner, such as "One more problem with 80% or more".</summary>
        public string Say = "";
    }

    /// <summary>A concept that the learner gets wrong, and what to open next.</summary>
    public class WeakConcept
    {
        public string Topic = "", Concept = "";
        /// <summary>The newest mistake in plain words. It may have mathematics between ` signs. It often speaks about the answer that the learner gave, so show FromTitle with it.</summary>
        public string Mistake = "";
        /// <summary>The id of the item in which the learner made this mistake.</summary>
        public string From = "";
        public string FromTitle => Teaches.Title(From);
        public int Level, Lost;
        /// <summary>Marks lost, where newer attempts weigh more. The list is in this order.</summary>
        public double Weight;
        /// <summary>The id of the activity that teaches it, and of an exam problem that asks it, or "" if no problem asks it.</summary>
        public string Activity = "", Problem = "";
        /// <summary>The id to open now: the activity first, and the problem once the learner did the activity after the mistake.</summary>
        public string Open = "";
        public string OpenTitle => Teaches.Title(Open);
        /// <summary>What to do next, in a sentence.</summary>
        public string Say = "";
    }

    /// <summary>
    /// What a learner did in Mathematics, on the learner's own device: the finished items, the stars of the topics, and the weak concepts.
    ///
    /// THE STAR. A topic earns its star when the learner scores 80% or more on two of its exam problems, with different numbers.
    ///  - Only exam problems count, also those inside a mock paper. Activities teach, and give no star.
    ///  - "Different numbers" means another problem, or the same problem with another seed. When the learner does a problem again with the same
    ///    numbers, the memo was open already. So that try doesn't count, whatever the first one gave.
    ///  - The percentage is the one that the learner sees on the screen, with the marks after a hint or a second try as they are marked.
    ///  - The two problems needn't follow each other. A lower score in between, or later, takes nothing away. A star stays until the learner clears everything.
    ///
    /// WEAK CONCEPTS come from the newest 40 attempts. Each lost mark counts, and it counts 15% less with every item that is finished after it.
    /// A concept leaves the list when the learner answers it right at the first try later, or scores 80% or more on two or more questions
    /// about the same activity in a later exam problem. A right answer on the second try leaves only the marks that it lost.
    ///
    /// Nothing here says that a learner will pass or fail, or predicts a mark.
    /// </summary>
    public class Progress
    {
        /// <summary>The grade whose stars and weak concepts these are. Each grade has its own Progress.</summary>
        public readonly int Grade;
        public Progress(int grade = 12) { Grade = grade; }
        public const int StarPercent = 80, StarProblems = 2;
        /// <summary>The most attempts that are kept. It is far under 1 MB of text.</summary>
        public const int Most = 200;
        const int Recent = 40, Version = 1, LongestText = 400;
        const double Fade = 0.85;
        const string Head = "SKYLearnIQ progress ";

        readonly List<LabAttempt> all = new List<LabAttempt>();
        /// <summary>The attempts, with the oldest first.</summary>
        public IReadOnlyList<LabAttempt> Attempts => all;
        /// <summary>False when FromText had to leave something out, because the text was damaged or came from a newer version.</summary>
        public bool ReadInFull { get; private set; } = true;

        /// <summary>
        /// Keeps a Mathematics item that is finished, and returns what is kept, or null. Day is the learner's own date. An item of a mock paper has the
        /// paper's number, and is kept with its empty answers too. A second call for the same finished item adds nothing.
        /// </summary>
        public LabAttempt Add(Experiment e, DateTime day, int paper = 0)
        {
            if (e == null || !Mine(e) || e.Questions.Count == 0 || !e.Finished && paper <= 0) return null;
            var a = LabAttempt.Of(e, day, Math.Max(0, paper)); if (Grade != 12) a.Topic = MathsShelves.Of(Grade).TopicOf(e);      // an item of Grade 12 can stand under a topic of this grade
            var same = all.LastOrDefault(x => x.Id == a.Id && x.Seed == a.Seed && x.Paper == a.Paper);
            if (same != null) { a.Again = same.Again; if (Write(same) == Write(a)) return same; }
            a.Again = all.Any(x => x.Id == a.Id && x.Seed == a.Seed);
            all.Add(a); Trim(); return a;
        }

        bool Mine(Experiment e) => e.Subject == "Mathematics" && (Grade == 12 ? e.SchoolGrade == 12 : MathsShelves.Of(Grade).Has(e));

        public void Clear() { all.Clear(); ReadInFull = true; }

        /// <summary>The number for the next mock paper: 1 for the first one.</summary>
        public int NextPaper => all.Count == 0 ? 1 : all.Max(a => a.Paper) + 1;
        /// <summary>The items of one mock paper, in the order in which they were added.</summary>
        public LabAttempt[] OfPaper(int paper) => all.Where(a => paper > 0 && a.Paper == paper).ToArray();

        /// <summary>Keeps the newest attempts, and the two that earned each star.</summary>
        void Trim()
        {
            if (all.Count <= Most) return;
            var needed = new HashSet<LabAttempt>(all.Where(a => a.Counts).GroupBy(a => a.Topic).SelectMany(g => g.Take(StarProblems)));
            for (int i = 0; i < all.Count && all.Count > Most;) if (needed.Contains(all[i])) i++; else all.RemoveAt(i);
        }

        // ---- stars
        /// <summary>All the topics of the grade, in the order of the papers or of the year.</summary>
        public TopicStar[] Stars() => (Grade == 12 ? MathsTopic.Paper1.Concat(MathsTopic.Paper2) : MathsShelves.Of(Grade).Topics.Select(t => t.Name)).Select(Star).ToArray();

        public TopicStar Star(string topic)
        {
            var tries = all.Where(a => a.IsProblem && a.Topic == topic).ToArray(); int good = Math.Min(StarProblems, tries.Count(a => a.Counts));
            var s = new TopicStar { Topic = topic, Paper = MathsShelves.PaperOf(Grade, topic), Good = good, Earned = good >= StarProblems, Tried = tries.Length, Best = tries.Length == 0 ? 0 : tries.Max(a => a.Percent) };
            s.Say = s.Earned ? "You earned the star of this topic." : good == 1 ? $"One more problem with {StarPercent}% or more." :
                tries.Length == 0 ? $"Score {StarPercent}% or more on two exam problems to earn the star." : $"Two problems with {StarPercent}% or more earn the star.";
            return s;
        }

        // ---- weak concepts
        class Miss { public WeakConcept W; public int At; }

        /// <summary>The weakest concepts, with the weakest first. The list is empty when there is nothing to repair.</summary>
        public WeakConcept[] Weak(int most = 5)
        {
            var seen = all.Where(a => Teaches.Has(a.Id)).ToArray(); seen = seen.Skip(Math.Max(0, seen.Length - Recent)).ToArray();
            var open = new Dictionary<string, Miss>();
            for (int n = 0; n < seen.Length; n++)
            {
                var a = seen[n]; double weight = Math.Pow(Fade, seen.Length - 1 - n);
                foreach (var group in a.Questions.GroupBy(q => Teaches.Activity(a.Id, q.Concept)))
                {
                    // Another problem on the same activity went well: what was wrong before is repaired.
                    if ((a.IsProblem || Grade9Section.Is(a.Id)) && group.Count() > 1 && group.Sum(q => q.Got) * 100 >= StarPercent * group.Sum(q => q.Marks))
                        foreach (var key in open.Where(o => o.Value.W.Activity == group.Key).Select(o => o.Key).ToArray()) open.Remove(key);
                    foreach (var same in group.GroupBy(q => q.Concept))
                    {
                        string topic = Teaches.Topic(a.Id, same.Key) ?? a.Topic, key = topic + "|" + group.Key + "|" + same.Key; int lost = same.Sum(q => q.Lost);
                        if (same.All(q => q.Right)) open.Remove(key);
                        if (lost <= 0) continue;
                        if (!open.TryGetValue(key, out var miss)) open[key] = miss = new Miss { W = new WeakConcept { Topic = topic, Concept = same.Key, Activity = group.Key } };
                        var worst = same.OrderByDescending(q => q.Lost).First();
                        miss.At = n; miss.W.From = a.Id; miss.W.Lost += lost; miss.W.Weight += lost * weight; miss.W.Mistake = worst.Mistake; miss.W.Level = worst.Level;
                    }
                }
            }
            // With the same weight, the simpler level comes first, because the others build on it.
            var list = open.Values.OrderByDescending(m => Math.Round(m.W.Weight, 6)).ThenBy(m => m.W.Level).ThenByDescending(m => m.At).ThenBy(m => m.W.Concept, StringComparer.Ordinal).ThenBy(m => m.W.Activity, StringComparer.Ordinal).Take(Math.Max(0, most)).ToArray();
            foreach (var m in list) Lead(m, seen, Grade);
            return list.Select(m => m.W).ToArray();
        }

        /// <summary>Chooses the activity and then the problem to open.</summary>
        static void Lead(Miss m, LabAttempt[] seen, int grade)
        {
            int Last(string id) => Array.FindLastIndex(seen, a => a.Id == id);
            var w = m.W;
            // A problem that the learner did not do yet, or did longest ago. The same problem has new numbers, so it is the last choice.
            w.Problem = Teaches.Problems(w.Activity, grade).Where(p => p != w.From).OrderBy(Last).FirstOrDefault() ?? (Teaches.IsProblem(w.From) ? w.From : "");
            bool done = Last(w.Activity) > m.At && w.Problem != "";
            w.Open = done ? w.Problem : w.Activity;
            w.Say = done ? $"You did the activity. Now try the exam problem \"{Teaches.Title(w.Problem)}\"."
                : w.Problem == "" ? $"Open the activity \"{Teaches.Title(w.Activity)}\"."
                : $"Open the activity \"{Teaches.Title(w.Activity)}\". Then try the exam problem \"{Teaches.Title(w.Problem)}\".";
        }

        // ---- a text for a teacher or parent
        /// <summary>A plain text to copy, without a name or other personal details.</summary>
        public string Report(DateTime day)
        {
            var lines = new List<string> { $"SKYLearnIQ: my {MathsShelves.FieldOf(Grade)} practice", day.ToString("d MMMM yyyy", CultureInfo.InvariantCulture), "" };
            var stars = Stars(); int earned = stars.Count(s => s.Earned);
            lines.Add($"Topics with a star: {earned} of {stars.Length}");
            lines.AddRange(stars.Where(s => s.Earned).Select(s => "- " + s.Topic));
            var half = stars.Where(s => !s.Earned && s.Good > 0).ToArray();
            if (half.Length > 0) { lines.Add("Halfway to a star:"); lines.AddRange(half.Select(s => "- " + s.Topic)); }
            lines.Add($"A star means {StarPercent}% or more on two exam problems of the topic, with different numbers."); lines.Add("");
            var weak = Weak();
            if (all.Count == 0) lines.Add("No activity or problem is finished yet.");
            else if (weak.Length == 0) lines.Add("No concept needs more practice from the newest work.");
            else
            {
                lines.Add("Concepts to practise next:");
                for (int i = 0; i < weak.Length; i++) { lines.Add($"{i + 1}. {Plain(weak[i].Concept)} ({weak[i].Topic})"); lines.Add($"   In \"{weak[i].FromTitle}\": {Plain(weak[i].Mistake)}"); lines.Add("   " + Plain(weak[i].Say)); }
            }
            lines.Add(""); lines.Add("This is practice, and not a school mark or a mark of the Department.");
            return string.Join("\n", lines);
        }

        /// <summary>Mathematics as plain characters. A text that can't be read as mathematics only loses its ` signs.</summary>
        static string Plain(string text) { try { return Notation.Words(text); } catch (MathError) { return text.Replace("`", ""); } }

        // ---- saving. One line for each thing, with a tab between the fields:
        //   A  id  topic  seed  day  percent  paper  again      an attempt
        //   Q  concept  level  marks  got                       a question of it
        //   T  code  help                                       a try at the question
        //   E  how many attempts                                the end
        // A later version may add fields at the end of a line and lines with other letters. This version skips them.
        public string ToText()
        {
            var b = new StringBuilder(Head).Append(Version).Append('\n');
            foreach (var a in all) b.Append(Write(a));
            return b.Append("E\t").Append(all.Count.ToString(CultureInfo.InvariantCulture)).Append('\n').ToString();
        }

        static string Write(LabAttempt a)
        {
            var b = new StringBuilder();
            void Line(params object[] fields) { b.Append(string.Join("\t", fields.Select(f => f is string s ? Pack(s) : Convert.ToString(f, CultureInfo.InvariantCulture)))).Append('\n'); }
            Line("A", a.Id, a.Topic, a.Seed, a.Day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), a.Percent, a.Paper, a.Again ? 1 : 0);
            foreach (var q in a.Questions) { Line("Q", q.Concept, q.Level, q.Marks, q.Got); foreach (var (code, help) in q.Tries) Line("T", code, help); }
            return b.ToString();
        }

        /// <summary>Reads what ToText wrote. It never throws: it keeps every attempt that it can read, and ReadInFull says if that was all.</summary>
        public static Progress FromText(string text, int grade = 12)
        {
            var p = new Progress(grade); if (string.IsNullOrWhiteSpace(text)) return p;
            bool full = true, ended = false; LabAttempt a = null; AnsweredQuestion q = null; int found = 0;
            var lines = text.Split('\n'); int from = 0;
            if (lines[0].TrimEnd('\r') == Head + Version) from = 1; else { full = false; if (lines[0].StartsWith("SKYLearnIQ", StringComparison.Ordinal)) from = 1; }
            for (int i = from; i < lines.Length; i++)
            {
                if (lines[i].TrimEnd('\r') == "") continue;
                var f = lines[i].TrimEnd('\r').Split('\t').Select(Unpack).ToArray();
                bool ok = false;
                switch (f[0])
                {
                    case "A":
                        a = null; q = null; found++;
                        if (f.Length < 8 || !IsId(f[1]) || f[2] == "" || !Int(f[3], int.MinValue, int.MaxValue, out int seed) || !Int(f[5], 0, 100, out int percent)) break;
                        ok = DateTime.TryParseExact(f[4], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) & Int(f[6], 0, 1000000, out int paper) & Int(f[7], 0, 1, out int again);
                        p.all.Add(a = new LabAttempt { Id = f[1], Topic = f[2], Seed = seed, Day = day, Percent = percent, Paper = paper, Again = again == 1 }); break;
                    case "Q":
                        q = null; if (a == null || f.Length < 5 || f[1] == "" || !Int(f[2], 0, 9, out int level) || !Int(f[3], 0, 200, out int marks) || !Int(f[4], 0, marks, out int got)) break;
                        a.Questions.Add(q = new AnsweredQuestion { Concept = f[1], Level = level, Marks = marks, Got = got }); ok = true; break;
                    case "T": if (q == null || f.Length < 3) break; q.Tries.Add((f[1], f[2])); ok = true; break;
                    case "E": ended = ok = f.Length > 1 && Int(f[1], 0, int.MaxValue, out int count) && count == found; break;
                }
                full &= ok;
            }
            p.ReadInFull = full && ended; p.Trim(); return p;
        }

        static bool IsId(string s) => s.Length > 0 && s.Length <= 80 && s.All(c => c >= 'a' && c <= 'z' || c >= '0' && c <= '9' || c == '-');
        static bool Int(string s, int min, int max, out int v) { if (int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out v) && v >= min && v <= max) return true; v = 0; return false; }

        /// <summary>A text on one line without tabs. A very long one is cut, so that the whole stays small.</summary>
        static string Pack(string s)
        {
            if (s.Length > LongestText) s = s.Substring(0, LongestText - 1) + "…";
            return s.Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\n", "\\n").Replace("\r", "\\r");
        }
        static string Unpack(string s)
        {
            if (s.IndexOf('\\') < 0) return s;
            var b = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != '\\' || i + 1 == s.Length) { b.Append(s[i]); continue; }
                char c = s[++i]; b.Append(c == 't' ? '\t' : c == 'n' ? '\n' : c == 'r' ? '\r' : c);
            }
            return b.ToString();
        }
    }
}
