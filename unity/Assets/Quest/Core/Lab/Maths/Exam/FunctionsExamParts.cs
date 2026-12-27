using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>What the exam problems of the topic Functions share.</summary>
    static class FunctionsExamParts
    {
        /// <summary>
        /// The answer that follows from the learner's own answer to an earlier question, or null. A point with one right coordinate earns a part of the
        /// marks, and its wrong coordinate must still count here. So this asks only if the earlier question is closed.
        /// </summary>
        public static Reply After(Question earlier, Func<string, Reply> make)
        {
            if (!earlier.Missed || earlier.Typed == "") return null;
            try { return make(earlier.Typed); } catch (MathError) { return null; } catch (ArithmeticException) { return null; }
        }
        /// <summary>The numbers in a point that the learner typed.</summary>
        public static (double x, double y) Pair(string typed)
        {
            var t = typed.Substring(typed.IndexOf('(') + 1).Split(';'); if (t.Length != 2) throw new MathError("This is not a point.");
            return (Expr.Read(t[0]).Value, Expr.Read(t[1].TrimEnd(' ', ')')).Value);
        }
        public static Reply Hinted(Reply r, string hint) { r.Hint = hint; return r; }
        /// <summary>A number for a message, which is plain text.</summary>
        public static string Say(double v) => Quest.Text.Num(v, 3);
        /// <summary>The parts of an answer such as "x < 2 or x > 5", each as mathematics.</summary>
        public static string Each(string set) => string.Join(" or ", set.Split(new[] { " or " }, StringSplitOptions.None).Select(t => $"`{t}`"));
        /// <summary>
        /// Where a product or quotient of factors (x − at) is not negative. Right is its sign to the right of all of them, and it changes at each one. An open
        /// place is an asymptote.
        /// </summary>
        public static string Where(int right, params (Fraction at, bool open)[] places)
        {
            var all = places.OrderBy(o => o.at.Value).ToArray(); var parts = new List<string>(); int sign = right; string E(bool open) => open ? "" : "=";
            for (int i = all.Length; i >= 0; i--, sign = -sign)
                if (sign > 0) parts.Insert(0, i == all.Length ? $"x >{E(all[i - 1].open)} {all[i - 1].at}" : i == 0 ? $"x <{E(all[0].open)} {all[0].at}" : $"{all[i - 1].at} <{E(all[i - 1].open)} x <{E(all[i].open)} {all[i].at}");
            return string.Join(" or ", parts);
        }
    }
}
