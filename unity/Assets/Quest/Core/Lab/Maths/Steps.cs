using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>Put the lines of a solution in the right order. Lines that don't belong may be mixed in.</summary>
    public class Steps
    {
        /// <summary>The solution, in a right order.</summary>
        public string[] Lines = new string[0];
        /// <summary>Lines with a mistake, or that don't help. The learner must leave them out.</summary>
        public string[] Extra = new string[0];
        /// <summary>Lines with the same number may change places, such as two given facts. Leave it empty when only one order is right.</summary>
        public int[] Rank = new int[0];

        /// <summary>All the lines, in the order that this learner sees them.</summary>
        public string[] Shown { get; private set; } = new string[0];
        int[] from = new int[0];                    // which line each shown one is; extras count on after the lines

        internal void Shuffle(Random random)
        {
            var all = Lines.Concat(Extra).ToArray();
            do from = Enumerable.Range(0, all.Length).OrderBy(_ => random.Next()).ToArray();
            while (all.Length > 2 && Enumerable.Range(0, Lines.Length).All(i => from[i] == i));
            Shown = from.Select(i => all[i]).ToArray();
        }

        internal void Rename(Func<string, string> words) { Lines = Lines.Select(words).ToArray(); Extra = Extra.Select(words).ToArray(); Shown = Shown.Select(words).ToArray(); }
        int RankOf(int line) => Rank.Length > 0 ? Rank[line] : line;
        /// <summary>The right answer, as places in Shown.</summary>
        public int[] Model => Enumerable.Range(0, Lines.Length).Select(i => Array.IndexOf(from, i)).ToArray();

        internal Verdict Judge(int[] placed)
        {
            var lines = placed.Select(p => from[p]).ToArray(); int extra = lines.Count(l => l >= Lines.Length);
            var kept = lines.Where(l => l < Lines.Length).Select(RankOf).ToArray();
            // The longest part of it that is in a right order earns marks.
            var best = new int[kept.Length]; for (int i = 0; i < kept.Length; i++) { best[i] = 1; for (int j = 0; j < i; j++) if (kept[j] <= kept[i]) best[i] = Math.Max(best[i], best[j] + 1); }
            int good = kept.Length == 0 ? 0 : best.Max(); double part = Math.Max(0, (good - extra - 1.0) / Math.Max(1, Lines.Length - 1));
            if (good == Lines.Length && extra == 0) return Verdict.Right();
            if (extra > 0) return Verdict.Wrong("extra-line", "One of your lines does not belong in this solution. Read each line again.", part);
            if (lines.Length < Lines.Length) return Verdict.Wrong("line-missing", "A line of the solution is still missing.", part);
            int bad = 1; while (bad < kept.Length && kept[bad] >= kept[bad - 1]) bad++;
            return Verdict.Wrong("order", $"Look again at lines {bad} and {bad + 1}. Which one needs the other?", part);
        }
    }

    /// <summary>One empty place in a proof, a table or a tree, with the choices for it.</summary>
    public class Gap
    {
        public string[] Options; public int Right;
        public string Help = "";
        public bool KeepOrder;
        /// <summary>The right option comes first.</summary>
        public Gap(params string[] options) { Options = options; }

        internal void Shuffle(Random random)
        {
            if (KeepOrder) return;
            var order = Enumerable.Range(0, Options.Length).OrderBy(_ => random.Next()).ToArray();
            Options = order.Select(i => Options[i]).ToArray(); Right = Array.IndexOf(order, Right);
        }
    }

    /// <summary>
    /// A proof, table or solution with gaps. In Rows, [0] is the place of the first gap, [1] of the second, and | goes between
    /// columns, such as "`hat(A) = hat(D)` | [0]".
    /// </summary>
    public class Gaps
    {
        public string[] Heads = { "Statement", "Reason" };
        public string[] Rows = new string[0];
        public Gap[] All = new Gap[0];
        public int[] Picks { get; private set; } = new int[0];
        /// <summary>1 when a gap was right at the last check, −1 when it was wrong, and 0 before that.</summary>
        public int[] Marks { get; private set; } = new int[0];
        double earned;

        /// <summary>The columns of a row. A | inside mathematics, such as AB || CD, is not a new column.</summary>
        public static string[] Columns(string row)
        {
            var all = new List<string> { "" }; bool maths = false;
            foreach (char c in row) { if (c == '`') maths = !maths; if (c == '|' && !maths) all.Add(""); else all[all.Count - 1] += c; }
            return all.Select(x => x.Trim()).ToArray();
        }

        internal void Shuffle(Random random) { foreach (var g in All) g.Shuffle(random); Picks = All.Select(_ => -1).ToArray(); Marks = new int[All.Length]; }

        internal void Rename(Func<string, string> words) { Heads = Heads.Select(words).ToArray(); Rows = Rows.Select(words).ToArray(); foreach (var g in All) g.Options = g.Options.Select(words).ToArray(); }
        /// <summary>Keeps the choices without marking them. A gap may stay empty.</summary>
        internal void Keep(int[] picks) { Picks = All.Select((_, i) => i < picks.Length ? picks[i] : -1).ToArray(); }

        /// <summary>With blanks, an empty gap is wrong. Without, the learner must fill it first.</summary>
        internal Verdict Judge(int[] picks, bool first, bool blanks = false)
        {
            for (int i = 0; i < All.Length; i++) if (Marks[i] != 1) Picks[i] = picks[i];
            int missing = Picks.Count(p => p < 0); if (missing > 0 && !blanks) return Verdict.Unread(missing == 1 ? "One gap is still empty." : $"{missing} gaps are still empty.");
            for (int i = 0; i < All.Length; i++)
            {
                if (Marks[i] == 1) continue;
                Marks[i] = Picks[i] == All[i].Right ? 1 : -1;
                if (Marks[i] == 1) earned += first ? 1 : 0.5;
            }
            int wrong = Marks.Count(m => m < 0); if (wrong == 0) return Verdict.Right();
            var help = Enumerable.Range(0, All.Length).Where(i => Marks[i] < 0).Select(i => All[i].Help).FirstOrDefault(h => h != "");
            return Verdict.Wrong(wrong == All.Length ? "gaps-wrong" : "some-gaps-wrong", help ?? (wrong == 1 ? "One gap is wrong. It is marked." : $"{wrong} gaps are wrong. They are marked."), Earned);
        }

        /// <summary>From 0 to 1. A gap that is right the second time counts half.</summary>
        internal double Earned => All.Length == 0 ? 0 : earned / All.Length;
    }
}
