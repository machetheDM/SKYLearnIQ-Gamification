using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>One question of a finished item: what it was about, its marks, and the mistakes in it.</summary>
    public class AnsweredQuestion
    {
        public string Concept = "";
        public int Level, Marks, Got;
        /// <summary>One for each try, such as "correct" or "sign". Help is the text of the Slip or of the Check, or "" when Mistakes knows the code.</summary>
        public List<(string code, string help)> Tries = new List<(string, string)>();

        public int Lost => Marks - Got;
        /// <summary>The last try was right. It can still have lost marks, on the second try.</summary>
        public bool Right => Tries.Count > 0 && IsRight(Tries[Tries.Count - 1].code);
        internal static bool IsRight(string code) => code == "correct" || code == "follow-through";

        /// <summary>The mistake in plain words, with mathematics between ` signs, or "" if no marks were lost. Never a code.</summary>
        public string Mistake
        {
            get
            {
                if (Lost <= 0) return "";
                if (Tries.Count == 0) return Mistakes.Empty;
                var wrong = Tries.Where(t => !IsRight(t.code)).Reverse().ToArray();
                // The help that belongs to the mistake says most, then the sentence for a general code.
                var best = wrong.Where(t => t.help != "").Concat(wrong.Where(t => Mistakes.IsGeneral(t.code))).FirstOrDefault();
                return Mistakes.Say(best.code, best.help, Level);
            }
        }
    }

    /// <summary>What one finished Mathematics item leaves behind. Progress keeps a list of them.</summary>
    public class LabAttempt
    {
        public string Id = "", Topic = "";
        public int Seed, Percent;
        /// <summary>The learner's own date, without a time.</summary>
        public DateTime Day;
        /// <summary>0, or the number of the mock paper that this item was a part of. Items with the same number belong to one sitting: see Progress.NextPaper.</summary>
        public int Paper;
        /// <summary>The learner had finished this item with these same numbers before, and has seen the memo.</summary>
        public bool Again;
        public List<AnsweredQuestion> Questions = new List<AnsweredQuestion>();

        /// <summary>Ids of exam problems begin with exam-. It holds for a problem that the lab doesn't have any more too.</summary>
        public bool IsProblem => Id.StartsWith("exam-", StringComparison.Ordinal);
        /// <summary>Counts for the star of its topic.</summary>
        public bool Counts => IsProblem && !Again && Percent >= Progress.StarPercent;

        internal static LabAttempt Of(Experiment e, DateTime day, int paper) => new LabAttempt
        {
            Id = e.Id, Topic = e.Topic, Seed = e.Seed, Percent = e.Percent, Day = day.Date, Paper = paper,
            Questions = e.Questions.Select(q => new AnsweredQuestion
            {
                Concept = q.Concept, Level = q.Level, Marks = q.Marks, Got = q.Got,
                Tries = q.Codes.Select((code, i) => (code, HelpFor(q, code, i < q.Helps.Count ? q.Helps[i] : ""))).ToList()
            }).ToList()
        };

        /// <summary>The marking's own help speaks about the try, such as "It is marked". So a general code keeps no help, unless an author wrote it.</summary>
        static string HelpFor(Question q, string code, string help)
        {
            if (AnsweredQuestion.IsRight(code) || help == "") return "";
            bool author = q.Check != null && code != "other" || q.Slips.Any(s => s.Code == code && s.Help == help) || q.Gaps != null && q.Gaps.All.Any(g => g.Help == help);
            return author || code != "other" && !Mistakes.IsGeneral(code) ? help : "";
        }
    }
}
