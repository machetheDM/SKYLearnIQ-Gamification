using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>A wrong answer that shows a known mistake, with help for it.</summary>
    public class Slip
    {
        public Func<double> Value;      // for a number question
        public Func<string> Typed;      // for a Reply: the wrong answer as a learner would type it
        public int Option = -1;         // for a choice question
        public string Code = "", Help = "";
    }

    /// <summary>
    /// A question about the experiment. Give Answer for a number, Options and Right for one choice, or Options and
    /// Rights for "choose all that apply". Answers are functions, so they can use the learner's own table.
    /// </summary>
    public class Question
    {
        public string Concept = "", Ask = "", Unit = "", Why = "";
        public int Marks = 1;
        public string[] Options = new string[0];
        public int Right;
        public int[] Rights;                    // every right option, for "choose all that apply"
        public Func<double> Answer;
        public double Within = 0.02;            // as a fraction of the answer
        public double WithinAmount;             // or as an amount, whichever is larger
        public List<Slip> Slips = new List<Slip>();
        public Func<string[]> Working = () => new string[0];

        // ---- other kinds of answers, for mathematics. Give one of them in place of Answer or Options.
        /// <summary>A typed answer in mathematics: Reply.Exact("3/4"), Reply.Point("(2 ; -3)") and so on.</summary>
        public Reply Reply;
        /// <summary>Lines to put in order.</summary>
        public Steps Steps;
        /// <summary>A proof, table or solution with gaps to fill.</summary>
        public Gaps Gaps;
        /// <summary>For a drawing that the learner makes in the scene: says if it is right. Solve must make the right drawing.</summary>
        public Func<Verdict> Check;
        public Action Solve;
        /// <summary>
        /// The answer that follows from the learner's own wrong answer to an earlier question, or null. It earns full marks,
        /// as the marking guidelines give for consistent accuracy.
        /// </summary>
        public Func<Reply> Follow;
        /// <summary>
        /// Closed with an answer that isn't the right one, so that later questions go on with the learner's own answer. It can still have marks: for one
        /// of two coordinates, or because it follows from another wrong answer.
        /// </summary>
        public bool Missed => Closed && (Reply != null ? Reply.Judge(Typed).Is != Judged.Right : Got == 0);
        /// <summary>The options are the lines of a solution. The learner picks the line with the mistake.</summary>
        public bool IsSolution;
        /// <summary>The ids of the scene's controls that this question needs. They stand under the question too, so that the learner needn't leave it.</summary>
        public string[] Uses = new string[0];
        /// <summary>1 knowledge, 2 routine procedures, 3 complex procedures, 4 problem solving. Mathematics needs it.</summary>
        public int Level;

        /// <summary>The number in an exam problem, such as 3.2. Leave it empty to count 1, 2, 3.</summary>
        public string Number = "";
        /// <summary>Moves the scene to the moment that this question is about. It must not give the answer away.</summary>
        public Action Show { get => Sealed ? null : show; set => show = value; }
        /// <summary>Shows in the scene that the answer is right. The learner can use it once the question is closed.</summary>
        public Action Prove { get => Sealed ? null : prove; set => prove = value; }
        Action show, prove;

        // ---- the learner's progress
        public int Got { get; private set; }
        public bool Closed { get; private set; }
        public string Feedback { get; private set; } = "";
        public readonly List<string> Codes = new List<string>();
        /// <summary>The help that belongs to each of Codes, or "" for a right answer. The mastery rules keep it.</summary>
        public readonly List<string> Helps = new List<string>();
        public int Picked { get; private set; } = -1;
        public int[] Chosen { get; private set; } = new int[0];
        public string Typed { get; private set; } = "";

        public int[] Placed { get; private set; } = new int[0];
        /// <summary>The number that the learner typed last, for Follow. It is not a number when there is none.</summary>
        public double TypedValue => Expr.TryValue(System.Text.RegularExpressions.Regex.Replace(Typed, @"^\s*[A-Za-zθ][A-Za-z0-9_ ]*=|[°R]", ""), out double v) ? v : double.NaN;

        public bool IsNumber => Answer != null;
        public bool IsMany => Rights != null;
        /// <summary>One mark or two options gives one try. Otherwise a second try earns half, rounded up.</summary>
        public int Tries => once || Sealed ? 1 : !IsMany && Reply == null && Steps == null && Gaps == null && Check == null && (Marks == 1 || Options.Length == 2) ? 1 : 2;
        public bool Correct => Closed && Got > 0;

        // ---- in a mock paper
        /// <summary>
        /// A mock paper is being written. Pick, Choose, Type, Place, Fill and CheckDrawing only keep the answer, and each new answer replaces the last one.
        /// Nothing is marked: the question stays open, with no feedback, no Show, no Prove and no Working, so a scene that waits for Closed stays shut too.
        /// </summary>
        public bool Sealed { get; private set; }
        bool once; Func<string, string> words = t => t;
        internal Func<string> ReadDrawing; internal Action ClearDrawing;
        /// <summary>The drawing that a sealed question keeps, as text, or nothing when the learner hasn't drawn yet.</summary>
        internal string Drawing = "";
        /// <summary>There is an answer, whether it is right or not.</summary>
        public bool Answered => Reply != null || IsNumber ? !string.IsNullOrWhiteSpace(Typed) : Steps != null ? Placed.Length > 0 : Gaps != null ? Gaps.Picks.Any(p => p >= 0) : Check != null ? Drawing != "" : IsMany ? Chosen.Length > 0 : Picked >= 0;
        /// <summary>False when a typed answer has a mistake in its form, such as an open bracket, so that it can't be marked. It doesn't say if an answer is right.</summary>
        public bool CanRead { get { if (!Answered || Reply == null) return !Answered || !IsNumber || Read(Typed, out _); var v = Reply.Judge(Typed); return v.Is != Judged.Unread || v.Rewrite; } }

        /// <summary>Takes a sealed answer away.</summary>
        public void Clear()
        {
            if (!Sealed) return;
            Typed = ""; Picked = -1; Chosen = Placed = new int[0]; Gaps?.Keep(new int[0]); if (Check != null) { ClearDrawing?.Invoke(); Drawing = ""; }
        }

        /// <summary>From now on answers are only kept. Words changes the numbers of the questions in a text to those of the paper.</summary>
        internal void Seal(Func<string, string> words)
        {
            Sealed = true; this.words = words; Ask = words(Ask); Options = Options.Select(words).ToArray(); Steps?.Rename(words); Gaps?.Rename(words);
            var working = Working; Working = () => Sealed ? new string[0] : working().Select(words).ToArray();
        }

        /// <summary>Marks the answer that was kept, with one try. An empty answer has no marks and no mistake code.</summary>
        internal void Open()
        {
            if (!Sealed) return;
            Sealed = false; once = true;
            if (!Answered) { Shut("", "You gave no answer."); return; }
            try
            {
                if (Reply != null || IsNumber) Type(Typed); else if (Steps != null) Take(Steps.Judge(Placed), null); else if (Gaps != null) Fill(Gaps.Picks);
                else if (Check != null) CheckDrawing(); else if (IsMany) Choose(Chosen); else Pick(Picked);
            }
            catch (Exception) { Shut("not-marked", "This answer could not be marked."); }     // one strange answer must not cost the learner the whole paper
            if (!Closed) Shut("unreadable", Feedback);
        }
        void Shut(string code, string say) { if (code != "") { Codes.Add(code); Helps.Add(say); } Got = 0; Closed = true; Feedback = (say + " " + words(Why)).Trim(); }

        /// <summary>Keeps the right answer, for a question that the paper leaves out: the scene must still open after the paper is handed in.</summary>
        internal void KeepModel()
        {
            if (Reply != null) Type(Reply.Model); else if (IsNumber) Type(Answer().ToString("R", CultureInfo.InvariantCulture)); else if (Steps != null) Place(Steps.Model);
            else if (Gaps != null) Fill(Gaps.All.Select(g => g.Right)); else if (Check != null) { Solve(); Drawing = "right"; } else if (IsMany) Choose(Rights); else Pick(Right);
        }

        /// <summary>Set this when the options have a natural order, such as sizes or yes and no.</summary>
        public bool KeepOrder;

        /// <summary>Puts the options in another order for each attempt, so that the right one isn't always first.</summary>
        internal void Shuffle(Random random)
        {
            Steps?.Shuffle(random); Gaps?.Shuffle(random);
            if (KeepOrder || IsSolution || Options.Length < 2) return;
            var order = Enumerable.Range(0, Options.Length).OrderBy(_ => random.Next()).ToArray();
            Options = order.Select(i => Options[i]).ToArray();
            Right = Array.IndexOf(order, Right);
            if (IsMany) Rights = Rights.Select(r => Array.IndexOf(order, r)).OrderBy(r => r).ToArray();
            foreach (var s in Slips) if (s.Option >= 0) s.Option = Array.IndexOf(order, s.Option);
        }

        public void Pick(int option)
        {
            if (Sealed) { if (Options.Length > 0 && !IsMany) Picked = option >= 0 && option < Options.Length ? option : -1; return; }
            if (Closed || IsNumber || IsMany || option < 0 || option >= Options.Length) return;
            Picked = option;
            var slip = Slips.FirstOrDefault(s => s.Option == option);
            Mark(option == Right, slip);
        }

        /// <summary>Marks a set of options. A wrong last try still earns part of the marks: right ones less wrong ones, up to half.</summary>
        public void Choose(IEnumerable<int> options)
        {
            if (Closed || !IsMany) return;
            var some = options.Where(o => o >= 0 && o < Options.Length).Distinct().OrderBy(o => o).ToArray();
            if (Sealed) { Chosen = some; return; }
            if (some.Length == 0) { Feedback = "Choose every option that is right."; return; }
            Chosen = some;
            int hits = some.Count(o => Rights.Contains(o)), wrong = some.Length - hits;
            bool right = hits == Rights.Length && wrong == 0;
            var slip = Slips.FirstOrDefault(s => some.Contains(s.Option) && !Rights.Contains(s.Option));
            if (!right && slip == null) slip = new Slip { Code = wrong > 0 ? "extra-option" : "option-missing", Help = wrong > 0 ? "At least one of your choices does not belong." : "Your choices are right, but there is more." };
            Mark(right, slip);
            if (Closed && !right) Got = Math.Min(Marks / 2, Math.Max(0, (int)Math.Floor((double)Marks * (hits - wrong) / Rights.Length)));
        }

        /// <summary>Marks a typed number. Accepts 0,25 and 0.25, spaces, and a minus sign of either kind.</summary>
        public void Type(string text)
        {
            if (Closed || !IsNumber && Reply == null) return;
            Typed = text ?? "";
            if (Sealed) return;
            if (Reply != null) { MarkReply(); return; }
            if (!Read(text, out double v)) { Feedback = "Type a number, for example 0,25."; return; }
            double right = Answer();
            bool Near(double target) => Math.Abs(v - target) <= Math.Max(Math.Abs(target) * Within, WithinAmount) + 1e-12;
            Mark(Near(right), Slips.FirstOrDefault(s => s.Value != null && Near(s.Value())));
        }

        /// <summary>
        /// Whether the answer follows from the learner's own wrong answer to an earlier question. An earlier answer can be anything, such as a number of 300 digits,
        /// and then nothing follows from it.
        /// </summary>
        bool Follows() { try { return Follow?.Invoke() is Reply mine && mine.Judge(Typed).Is == Judged.Right; } catch (Exception) { return false; } }

        void MarkReply()
        {
            var v = Reply.Judge(Typed);
            if (v.Is == Judged.Wrong && Follows())
            {
                Codes.Add("follow-through"); Helps.Add(""); Got = Codes.Count == 1 ? Marks : (Marks + 1) / 2; Closed = true;
                Feedback = "Your method is right for your earlier answer, so you get the marks. With the right earlier answer it is worked out below.";
                return;
            }
            var slip = v.Is == Judged.Wrong ? Slips.FirstOrDefault(s => s.Typed != null && Reply.Same(Typed, s.Typed())) : null;
            Take(v, slip);
        }

        /// <summary>Checks the order of the lines, given as places in Steps.Shown.</summary>
        public void Place(IEnumerable<int> lines)
        {
            if (Closed || Steps == null) return;
            Placed = lines.Where(i => i >= 0 && i < Steps.Shown.Length).Distinct().ToArray();
            if (Sealed) return;
            Take(Placed.Length < 2 ? Verdict.Unread("Tap the lines in the order of the solution.") : Steps.Judge(Placed), null);
        }

        /// <summary>Checks the gaps: one option for each gap, or −1.</summary>
        public void Fill(IEnumerable<int> picks)
        {
            if (Closed || Gaps == null) return;
            var all = picks.Concat(Enumerable.Repeat(-1, Gaps.All.Length)).Take(Gaps.All.Length).Select((p, i) => p >= 0 && p < Gaps.All[i].Options.Length ? p : -1).ToArray();
            if (Sealed) { Gaps.Keep(all); return; }
            var v = Gaps.Judge(all, Codes.Count == 0, once); Take(v, null);
            if (Closed) Got = v.Is == Judged.Right && Codes.Count == 1 ? Marks : Math.Min(Marks, (int)Math.Floor(Marks * Gaps.Earned + 0.5));
        }

        /// <summary>Checks the drawing that is in the scene now.</summary>
        public void CheckDrawing() { if (Sealed) { if (Check != null && ReadDrawing != null) Drawing = ReadDrawing(); return; } if (!Closed && Check != null) Take(Check(), null); }

        void Take(Verdict v, Slip slip)
        {
            if (v.Is == Judged.Unread && once) { Shut(v.Rewrite ? "form" : "unreadable", words(v.Help)); if (v.Rewrite) Got = Marks - 1; return; }
            if (v.Is == Judged.Unread) { Feedback = v.Help; return; }
            bool right = v.Is == Judged.Right;
            if (!right && slip == null) slip = new Slip { Code = string.IsNullOrEmpty(v.Code) ? "other" : v.Code, Help = string.IsNullOrEmpty(v.Help) ? "Not right yet. Check your steps." : v.Help };
            Mark(right, slip);
            if (right && !string.IsNullOrEmpty(v.Help)) Feedback += " " + words(v.Help);
            if (Closed && !right) Got = Math.Min(Marks / 2, (int)Math.Floor(Marks * v.Part + 1e-9));
        }

        public static bool Read(string text, out double v)
        {
            text = (text ?? "").Replace(" ", "").Replace("\u00a0", "").Replace(',', '.').Replace('−', '-').Replace("×10^", "e").Replace("x10^", "e");
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && !double.IsNaN(v) && !double.IsInfinity(v);
        }

        void Mark(bool right, Slip slip)
        {
            Codes.Add(right ? "correct" : slip?.Code ?? "other"); Helps.Add(right ? "" : slip?.Help ?? "");
            if (right) { Got = Codes.Count == 1 ? Marks : (Marks + 1) / 2; Closed = true; Feedback = Why == "" ? "Right." : words(Why); return; }
            Closed = Codes.Count >= Tries;
            string help = slip?.Help ?? (IsNumber ? "Check your substitution and units." : "");
            help = words(help);
            Feedback = Closed ? (help + " " + words(Why)).Trim() : help == "" ? "Not quite. Think again." : help;
        }
    }
}
