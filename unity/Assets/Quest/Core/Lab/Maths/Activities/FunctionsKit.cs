using System;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// What the activities of the topic Functions share: the colours of a, p, q and b, the equations as a person writes them,
    /// and a scene that a question can borrow and give back.
    /// </summary>
    public abstract class FunctionsActivity : MathsActivity
    {
        // For words on the dark strip of the formula, and for lines in the scene. a is red, p is blue, q is green and b is brown everywhere.
        protected const string InkA = "F87171", InkP = "7DB4FF", InkQ = "4ADE9C", InkB = "FBBF24", LineA = "DC2626", LineP = "1D4ED8", LineQ = "047857", LineB = "B45309", Slate = "64748B", Good = "10B981", Wait = "F59E0B", Night = "0F172A";
        public sealed override string Topic => MathsTopic.Functions;
        public override Kind Kind => Kind.Informal;

        /// <summary>A question has borrowed the scene. The button back gives it back to the learner's own work.</summary>
        protected bool Looking { get; private set; }
        /// <summary>Takes away what the last question put in the scene.</summary>
        protected abstract void Clear();
        /// <summary>Shows the learner's own work again.</summary>
        protected abstract void Resume();
        protected Action Look(string say, Action set) => () => { Looking = true; Clear(); set(); Message = say; };
        protected void BackButton(string label) => Button("back", label, () => { Looking = false; Clear(); Resume(); }, true).Visible = () => Looking;

        /// <summary>Hides a point. The plane never draws a point that is not Visible the first time, so we move it out of the window.</summary>
        protected static void Away(Spot s) => s.To(1000, 1000);
        protected static Reply Hinted(Reply r, string hint) { r.Hint = hint; return r; }

        protected int Side() => Random.Next(2) * 2 - 1;
        protected T One<T>(params T[] some) => some[Random.Next(some.Length)];

        // ---- equations. With ink, each number has its colour. The sign always stands between the numbers, outside the colour.
        static string Paint(bool ink, string colour, string number) => ink ? $"col({colour} ; {number})" : number;
        /// <summary> + q or - q, or nothing for 0.</summary>
        protected static string Plus(double q, bool ink = false, string colour = InkQ) => q == 0 ? "" : $" {(q > 0 ? "+" : "-")} {Paint(ink, colour, Num(Math.Abs(q)))}";
        /// <summary>x - p, or x for 0.</summary>
        protected static string Moved(double p, bool ink = false, string x = "x") => x + Plus(-p, ink, InkP);
        /// <summary>a(x - p)^2 + q</summary>
        protected static string Parabola(double a, double p, double q, bool ink = false) => (a < 0 ? "-" : "") + (Math.Abs(a) == 1 ? "" : Paint(ink, InkA, Num(Math.Abs(a)))) + (p == 0 ? "x^2" : $"({Moved(p, ink)})^2") + Plus(q, ink);
        /// <summary>a/(x - p) + q</summary>
        protected static string Hyperbola(double a, double p, double q, bool ink = false) => (a < 0 ? "-" : "") + Paint(ink, InkA, Num(Math.Abs(a))) + "/" + (p == 0 ? "x" : $"({Moved(p, ink)})") + Plus(q, ink);
        /// <summary>a * b^(x - p) + q. The base is a fraction, so that 1/2 stays 1/2.</summary>
        protected static string Exponential(double a, Fraction b, double p, double q, bool ink = false)
        {
            string of = b.IsWhole ? Paint(ink, InkB, b.ToString()) : Paint(ink, InkB, $"(({b}))"), power = p == 0 ? "x" : $"({Moved(p, ink)})";
            return (a < 0 ? "-" : "") + (Math.Abs(a) == 1 ? "" : Paint(ink, InkA, Num(Math.Abs(a))) + " * ") + of + "^" + power + Plus(q, ink);
        }
        /// <summary>mx + c</summary>
        protected static string Straight(Fraction m, Fraction c) => Sum((m, "x"), (c, ""));
    }
}
