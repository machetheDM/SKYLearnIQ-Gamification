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

        /// <summary>The number in an exam problem, such as 3.2. Leave it empty to count 1, 2, 3.</summary>
        public string Number = "";
        /// <summary>Moves the scene to the moment that this question is about. It must not give the answer away.</summary>
        public Action Show;
        /// <summary>Shows in the scene that the answer is right. The learner can use it once the question is closed.</summary>
        public Action Prove;

        // ---- the learner's progress
        public int Got { get; private set; }
        public bool Closed { get; private set; }
        public string Feedback { get; private set; } = "";
        public readonly List<string> Codes = new List<string>();
        public int Picked { get; private set; } = -1;
        public int[] Chosen { get; private set; } = new int[0];
        public string Typed { get; private set; } = "";

        public bool IsNumber => Answer != null;
        public bool IsMany => Rights != null;
        /// <summary>One mark or two options gives one try. Otherwise a second try earns half, rounded up.</summary>
        public int Tries => !IsMany && (Marks == 1 || Options.Length == 2) ? 1 : 2;
        public bool Correct => Closed && Got > 0;

        /// <summary>Set this when the options have a natural order, such as sizes or yes and no.</summary>
        public bool KeepOrder;

        /// <summary>Puts the options in another order for each attempt, so that the right one isn't always first.</summary>
        internal void Shuffle(Random random)
        {
            if (KeepOrder || Options.Length < 2) return;
            var order = Enumerable.Range(0, Options.Length).OrderBy(_ => random.Next()).ToArray();
            Options = order.Select(i => Options[i]).ToArray();
            Right = Array.IndexOf(order, Right);
            if (IsMany) Rights = Rights.Select(r => Array.IndexOf(order, r)).OrderBy(r => r).ToArray();
            foreach (var s in Slips) if (s.Option >= 0) s.Option = Array.IndexOf(order, s.Option);
        }

        public void Pick(int option)
        {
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
            if (Closed || !IsNumber) return;
            Typed = text;
            if (!Read(text, out double v)) { Feedback = "Type a number, for example 0,25."; return; }
            double right = Answer();
            bool Near(double target) => Math.Abs(v - target) <= Math.Max(Math.Abs(target) * Within, WithinAmount) + 1e-12;
            Mark(Near(right), Slips.FirstOrDefault(s => s.Value != null && Near(s.Value())));
        }

        public static bool Read(string text, out double v)
        {
            text = (text ?? "").Replace(" ", "").Replace("\u00a0", "").Replace(',', '.').Replace('−', '-').Replace("×10^", "e").Replace("x10^", "e");
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && !double.IsNaN(v) && !double.IsInfinity(v);
        }

        void Mark(bool right, Slip slip)
        {
            Codes.Add(right ? "correct" : slip?.Code ?? "other");
            if (right) { Got = Codes.Count == 1 ? Marks : (Marks + 1) / 2; Closed = true; Feedback = Why == "" ? "Right." : Why; return; }
            Closed = Codes.Count >= Tries;
            string help = slip?.Help ?? (IsNumber ? "Check your substitution and units." : "");
            Feedback = Closed ? (help + " " + Why).Trim() : help == "" ? "Not quite. Think again." : help;
        }
    }
}
