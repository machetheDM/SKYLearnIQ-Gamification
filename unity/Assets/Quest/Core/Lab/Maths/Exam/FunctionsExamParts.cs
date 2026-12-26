using System;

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
            if (!earlier.Closed || earlier.Got == earlier.Marks || earlier.Typed == "") return null;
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
    }
}
