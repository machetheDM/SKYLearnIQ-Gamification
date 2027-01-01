using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Quest.Lab
{
    public enum Judged { Unread, Wrong, Right }

    /// <summary>What the marker says about one answer. An unread answer costs no try.</summary>
    public struct Verdict
    {
        public Judged Is;
        /// <summary>For a wrong answer: how much of it is right, from 0 to 1.</summary>
        public double Part;
        public string Code, Help;
        /// <summary>For an unread answer: it is equal to the right one, but not in the form that the question asks for. In a mock paper it loses one mark.</summary>
        public bool Rewrite;
        public static Verdict Right(string note = "") => new Verdict { Is = Judged.Right, Part = 1, Help = note };
        public static Verdict Wrong(string code = "", string help = "", double part = 0) => new Verdict { Is = Judged.Wrong, Code = code, Help = help, Part = part };
        public static Verdict Unread(string help) => new Verdict { Is = Judged.Unread, Help = help };
        public static Verdict Again(string help) => new Verdict { Is = Judged.Unread, Help = help, Rewrite = true };
        public static implicit operator Verdict(bool right) => right ? Right() : Wrong();
    }

    /// <summary>A typed answer in mathematics, and how to mark it. Make one with Reply.Exact, Reply.Point and the others.</summary>
    public abstract class Reply
    {
        /// <summary>Shown in the empty box: how to write this kind of answer.</summary>
        public string Hint = "";
        /// <summary>The keys that the screen puts under the box, because phones hide them.</summary>
        public string[] Keys = { "/", "√", "^", "(", ")", "−" };
        protected Func<string> right;
        /// <summary>A right answer, as a learner would type it.</summary>
        public string Model => right();

        /// <summary>Marks what the learner typed.</summary>
        public Verdict Judge(string typed)
        {
            if (string.IsNullOrWhiteSpace(typed)) return Verdict.Unread("Type your answer first.");
            if (typed.Length > 160) return Verdict.Unread("Your answer is too long.");
            try { return Compare(typed.Trim(), Model); }
            catch (MathError e) { return Verdict.Unread(e.Message + (e.Message.EndsWith(".") ? "" : ".")); }
        }

        /// <summary>The two answers are the same. Slips use this.</summary>
        public bool Same(string typed, string other) { try { return Compare(typed, other).Is == Judged.Right; } catch (MathError) { return false; } }
        protected abstract Verdict Compare(string typed, string right);

        // ---- the kinds
        /// <summary>An exact number: a fraction, a surd, a multiple of π or a decimal that ends. With rounded: 2, an answer rounded to two decimals is right too.</summary>
        public static Reply Exact(Func<string> right, bool simplest = false, int rounded = -1) => new ExactReply { right = right, Simplest = simplest, Places = rounded, Hint = "a number" };
        public static Reply Exact(string right, bool simplest = false, int rounded = -1) => Exact(() => right, simplest, rounded);
        public static Reply Exact(Fraction right, bool simplest = false, int rounded = -1) => Exact(right.ToString(), simplest, rounded);
        /// <summary>A number rounded to so many decimals.</summary>
        public static Reply Rounded(Func<double> right, int places = 2) => new RoundedReply { right = () => Lab.Exact.Fixed(right(), places), Target = right, Places = places, Hint = places == 0 ? "a whole number" : places == 1 ? "one decimal" : places == 2 ? "two decimals" : places + " decimals", Keys = new[] { "−", "," } };
        public static Reply Rounded(double right, int places = 2) => Rounded(() => right, places);
        /// <summary>Rands and cents.</summary>
        public static Reply Money(Func<double> right) => new RoundedReply { right = () => "R" + Lab.Exact.Fixed(right(), 2), Target = right, Places = 2, IsMoney = true, Hint = "R0,00", Keys = new[] { "R", "," } };
        public static Reply Money(double right) => Money(() => right);
        /// <summary>An expression in any equal form, such as 2x(x - 3).</summary>
        public static Reply Expression(Func<string> right, Form form = Form.Any) => new ExpressionReply { right = right, Form = form, Hint = "an expression" };
        public static Reply Expression(string right, Form form = Form.Any) => Expression(() => right, form);
        /// <summary>An equation in any equal form. With subject: "y" it must start with y =.</summary>
        public static Reply Equation(Func<string> right, string subject = "") => new EquationReply { right = right, Subject = subject, Hint = subject == "" ? "an equation with =" : subject + " = …", Keys = new[] { "x", "y", "=", "/", "√", "^", "(", ")", "−" } };
        public static Reply Equation(string right, string subject = "") => Equation(() => right, subject);
        /// <summary>A point, written (x ; y).</summary>
        public static Reply Point(Func<string> right, int rounded = -1) => new PointReply { right = right, Places = rounded, Hint = "(x ; y)", Keys = new[] { "(", ";", ")", "/", "√", "−" } };
        public static Reply Point(string right, int rounded = -1) => Point(() => right, rounded);
        public static Reply Point(Fraction x, Fraction y) => Point(Lab.Exact.Point(x, y));
        /// <summary>All the values, in any order: "x = 2 or x = -3".</summary>
        public static Reply Values(Func<string> right, int rounded = -1) => new ValuesReply { right = right, Places = rounded, Hint = "x = … or x = …", Keys = new[] { "or", "=", "/", "√", "^", "−" } };
        public static Reply Values(string right, int rounded = -1) => Values(() => right, rounded);
        /// <summary>An interval or inequality: "-1 &lt; x &lt;= 4", "x &lt; 2 or x > 5", "x ∈ (−1 ; 4]" or "x ∈ ℝ".</summary>
        public static Reply Interval(Func<string> right, int rounded = -1) => new IntervalReply { right = right, Places = rounded, Hint = "such as −1 < x ≤ 4", Keys = new[] { "<", "≤", ">", "≥", "≠", "or", "∈", "ℝ", ";", "∞", "/", "−" } };
        public static Reply Interval(string right, int rounded = -1) => Interval(() => right, rounded);
        /// <summary>Where a function increases or decreases: x &lt; 2 and x ≤ 2 are both right, because the marking guidelines accept both.</summary>
        public static Reply Increasing(Func<string> right, int rounded = -1) { var r = (IntervalReply)Interval(right, rounded); r.AnyEnds = true; return r; }
        public static Reply Increasing(string right, int rounded = -1) => Increasing(() => right, rounded);
        /// <summary>A general solution: "x = 30° + k·360° or x = 150° + k·360°".</summary>
        public static Reply General(Func<string> right, int rounded = 2) => new GeneralReply { right = right, Places = rounded, Hint = "x = … + k·360°", Keys = new[] { "x", "=", "°", "k", "·", "or", "±", "θ", "−", "∈", "ℤ" } };
        public static Reply General(string right, int rounded = 2) => General(() => right, rounded);

        // ---- helpers for the kinds
        protected static readonly Regex Units = new Regex(@"\s*(degrees|units²|units\^2|units|unit|cm³|cm²|cm|m³|m²|mm|km|m/s²|m/s|m|litres|years|months|days|terms|%|°)\s*$");
        /// <summary>Takes away x = at the front, and a unit at the end.</summary>
        protected static string Bare(string s) => Units.Replace(Regex.Replace(s, @"^\s*[A-Za-zθαβ∠Δ][A-Za-z0-9_₀-₉θαβ^()\s]{0,8}(=|≈)\s*", ""), "");
        protected static string[] Parts(string s, string at) => Regex.Split(s, at).Select(x => x.Trim()).Where(x => x != "").ToArray();
        protected static double Value(string s) { double v = Expr.Read(Bare(s)).Value; if (!Expr.Real(v)) throw new MathError("Your answer is not a real number."); return v; }
        /// <summary>Equal, or a right rounding when the question asks for one.</summary>
        protected static bool Near(double typed, double right, int rounded) => Expr.Near(typed, right) || rounded >= 0 && Math.Abs(typed - right) <= 0.5 * Math.Pow(10, -rounded) * (1 + 1e-6);
        protected static bool Close(double typed, double right, int rounded) => Math.Abs(typed - right) <= Math.Max(Math.Abs(right) * 0.006, rounded >= 0 ? 2.5 * Math.Pow(10, -rounded) : 0);
    }

    /// <summary>
    /// How an expression must be written. Simplest: no brackets, and like terms are added. Full: factorised until no factor can be factorised again;
    /// an answer that stops too early is wrong, with half of the marks.
    /// </summary>
    public enum Form { Any, Factors, NoBrackets, Simplest, Full }

    class ExactReply : Reply
    {
        public bool Simplest; public int Places = -1;
        protected override Verdict Compare(string typed, string right)
        {
            var e = Expr.Read(Bare(typed)); double v = e.Value, r = Value(right);
            if (!Expr.Real(v)) return Verdict.Unread("Your answer is not a real number.");
            if (Expr.Near(v, r)) return Simplest && !e.IsSimplest() ? Verdict.Again("The value is right. Now write it in its simplest form.") : Verdict.Right();
            if (Near(v, r, Places)) return Verdict.Right();
            if (Close(v, r, Places)) return Verdict.Wrong("rounded", Places >= 0 ? "You are very close. Round only at the end." : "You are very close, but the exact value is asked. Use a fraction or a root and don't round.", 0.5);
            return Expr.Near(v, -r) ? Verdict.Wrong("sign", "Check the sign of your answer.", 0.5) : Verdict.Wrong();
        }
    }

    class RoundedReply : Reply
    {
        public Func<double> Target; public int Places; public bool IsMoney;
        protected override Verdict Compare(string typed, string right)
        {
            string Tidy(string s) { s = Bare(s); if (IsMoney) { s = Regex.Replace(s, @"^\s*(R|ZAR)\s*", ""); if (s.IndexOf('.') >= 0) s = s.Replace(",", ""); } return s; }
            double v = Expr.Read(Tidy(typed)).Value, r = right == Model ? Target() : Expr.Read(Tidy(right)).Value, unit = Math.Pow(10, -Places);
            if (!Expr.Real(v)) return Verdict.Unread("Your answer is not a real number.");
            if (Math.Abs(v - r) <= unit * 0.5 * (1 + 1e-6)) return Verdict.Right();
            if (IsMoney && Math.Abs(v - r) <= Math.Max(0.011, Math.Abs(r) * 2e-7)) return Verdict.Right();
            // A number of payments or years that is wrong by 1 is wrong, and not rounded too early.
            if (Places > 0 && Close(v, r, Places)) return Verdict.Wrong("rounded-early", "You are very close. Keep all the digits in your calculator, and round only the last answer.", 0.5);
            return Math.Abs(v + r) <= unit * 0.5 ? Verdict.Wrong("sign", "Check the sign of your answer.", 0.5) : Verdict.Wrong();
        }
    }

    class ExpressionReply : Reply
    {
        public Form Form;
        protected override Verdict Compare(string typed, string right)
        {
            string Side(string s) { int i = s.LastIndexOf('='); return i >= 0 ? s.Substring(i + 1) : s; }        // f'(x) = 2x + 1 is fine
            Expr e = Expr.Read(Side(typed)), r = Expr.Read(Side(right)); var known = r.Vars();
            var odd = e.Vars().FirstOrDefault(n => !known.Contains(n));
            if (odd != null && known.Count > 0) return Verdict.Unread($"There is a letter {odd} in your answer. Use {string.Join(" and ", known.OrderBy(n => n))}.");
            if (!Expr.Same(e, r)) return Verdict.Wrong();
            bool Below(Expr z) { bool found = false; z.Walk(y => found |= y.Op == "/" && y.Of[1].Vars().Count > 0); return found; }        // a letter in a denominator
            if ((e.Op == "/" || Form == Form.Simplest) && Below(e) && !Below(r) && e.Size > r.Size) return Verdict.Again("That is equal to the right answer. Now simplify the fraction.");
            bool sum = false; e.Walk(x => { if ((x.Op == "*" || x.Op == "^") && x.Of.Any(y => y.IsSum) && x.Of[x.Of.Length - 1].Vars().Count == 0 | x.Op == "*") sum = true; });
            if ((Form == Form.Factors || Form == Form.Full) && e.IsSum) return Verdict.Again("That is equal to the right answer. Now write it as a product of factors.");
            if ((Form == Form.NoBrackets || Form == Form.Simplest) && sum) return Verdict.Again("That is equal to the right answer. Now multiply out the brackets.");
            if (Form == Form.Simplest && r.Op == "/") return e.Size > r.Size + 4 ? Verdict.Again("That is equal to the right answer. Now simplify it: factorise, and divide by what is in both parts.") : Verdict.Right();
            if (Form == Form.Simplest && Terms(e) > Terms(r)) return Verdict.Again("That is equal to the right answer. Now add the like terms.");
            if (Form == Form.Full && (Factors(e).Count < Factors(r).Count || Factors(e).Any(HasCommon))) return Verdict.Wrong("not-fully", "That is right so far, but one of your factors can be factorised again.", 0.5);
            if (e.Size > r.Size * 2 + 4) return Verdict.Again("That is equal to the right answer. Now simplify it.");
            return Verdict.Right();
        }

        static int Terms(Expr e) => e.Op == "+" || e.Op == "neg" ? e.Of.Sum(Terms) : 1;
        /// <summary>The factors with a letter in them. A factor that is squared counts twice.</summary>
        static List<Expr> Factors(Expr e)
        {
            if (e.Op == "neg") return Factors(e.Of[0]); if (e.Op == "*") return e.Of.SelectMany(Factors).ToList(); if (e.Vars().Count == 0) return new List<Expr>();
            if (e.Op == "^" && e.Of[1].Op == "num") return Enumerable.Range(0, (int)Math.Max(1, Math.Min(9, Math.Round(e.Of[1].Number)))).SelectMany(_ => Factors(e.Of[0])).ToList(); return new List<Expr> { e };
        }
        /// <summary>A factor such as 2x − 6 still has the common factor 2. Only for one letter and powers up to 2.</summary>
        static bool HasCommon(Expr f)
        {
            if (!f.IsSum || f.Vars().Count != 1) return false; double c = f.At(_ => 0), p = f.At(_ => 1), m = f.At(_ => -1), a = (p + m) / 2 - c, b = (p - m) / 2; if (Math.Abs(f.At(_ => 2) - 4 * a - 2 * b - c) > 1e-9 || new[] { a, b, c }.Any(v => Math.Abs(v - Math.Round(v)) > 1e-9)) return false;
            int g = 0; foreach (double v in new[] { a, b, c }) { int x = (int)Math.Abs(Math.Round(v)), y = g; while (x != 0) (y, x) = (x, y % x); g = y; } return g > 1 || Math.Abs(c) < 1e-9;
        }
    }

    class EquationReply : Reply
    {
        public string Subject = "";
        // f(x) = and f⁻¹(x) = mean the same as y =, unless y is not in the answer at all.
        static string Named(string s) => Regex.Replace(s, @"^\s*(f|g|h|k|p|q|m|t)\s*(′|'|⁻¹|\^\(?[-−]1\)?)?\s*\(\s*x\s*\)\s*=", "y =");
        static (Expr left, Expr right) Sides(string s)
        {
            var p = Named(s).Split('=');
            if (p.Length != 2 || p.Any(string.IsNullOrWhiteSpace)) throw new MathError("Write an equation with one = sign, such as y = 2x + 1.");
            return (Expr.Read(p[0]), Expr.Read(p[1]));
        }

        protected override Verdict Compare(string typed, string right)
        {
            var (a, b) = Sides(typed); var (c, d) = Sides(right);
            var known = c.Vars().Union(d.Vars()).ToArray(); var used = a.Vars().Union(b.Vars()).ToArray(); var odd = used.FirstOrDefault(n => !known.Contains(n) && n != "x" && n != "y");
            if (odd != null) return Verdict.Unread($"There is a letter {odd} in your answer. Use {string.Join(" and ", known.OrderBy(n => n))}.");
            if (Subject != "" && !(a.Op == "var" && a.Name == Subject && !b.Vars().Contains(Subject)))
                return SameEquation(a, b, c, d) ? Verdict.Again($"That is right, but write it in the form {Subject} = …") : Verdict.Wrong();
            return SameEquation(a, b, c, d) ? Verdict.Right() : Verdict.Wrong();
        }

        static bool SameEquation(Expr a, Expr b, Expr c, Expr d)
        {
            // Two equations are the same when one is the other times a number.
            double[] xs = { 0.37, 1.31, 2.73, -0.83, -3.41, 5.17, 7.6, -6.2, 11.3 }; double ratio = 0; int seen = 0; bool straight = true;
            for (int i = 0; i < 40 && straight; i++)
            {
                double x = xs[i % 9] * (1 + i / 9 * 0.13), y = xs[(i * 4 + 2) % 9] * (1.09 + i / 9 * 0.07); double V(string n) => n == "y" ? y : n == "x" ? x : 1.7 + n[0] % 7;
                double p = a.At(V) - b.At(V), q = c.At(V) - d.At(V);
                if (!Expr.Real(p) || !Expr.Real(q) || Math.Abs(q) < 1e-6) continue;
                if (seen++ == 0) ratio = p / q; else if (Math.Abs(p / q - ratio) > 1e-7 * Math.Max(1, Math.Abs(ratio))) straight = false;
            }
            if (straight && seen >= 6) return Math.Abs(ratio) > 1e-9;
            // Or when the learner's equation holds everywhere on the right graph, and nowhere just off it.
            if (c.Op != "var" || c.Name != "y" || d.Vars().Contains("y")) return false;
            int on = 0;
            foreach (double x in xs.Concat(xs.Select(k => k * 1.37 + 0.21)))
            {
                double y = d.At(n => n == "x" ? x : 1.7 + n[0] % 7); if (!Expr.Real(y)) continue;
                double Off(double dy) { double v = a.At(n => n == "x" ? x : n == "y" ? y + dy : 1.7 + n[0] % 7) - b.At(n => n == "x" ? x : n == "y" ? y + dy : 1.7 + n[0] % 7); return v; }
                double at = Off(0), near = Off(0.31), far = Off(-0.47); if (!Expr.Real(at)) continue;
                double scale = Math.Max(1, Math.Max(Expr.Real(near) ? Math.Abs(near) : 0, Math.Abs(y)));
                if (Math.Abs(at) > 1e-7 * scale || Expr.Real(near) && Math.Abs(near) < 1e-7 || Expr.Real(far) && Math.Abs(far) < 1e-7) return false;
                on++;
            }
            return on >= 6;
        }
    }

    class PointReply : Reply
    {
        public int Places = -1;
        static (double x, double y) Read(string s)
        {
            var named = Regex.Match(s, @"^\s*x\s*=(.+?)(?:;|,\s|\band\b|\s)\s*y\s*=(.+)$");
            if (named.Success) return (Value(named.Groups[1].Value), Value(named.Groups[2].Value));
            s = Regex.Replace(s.Trim(), @"^[A-Z]['′]*\s*(?=\()", "").Trim();
            if (s.StartsWith("(") && s.EndsWith(")")) s = s.Substring(1, s.Length - 2);
            var p = s.Split(';'); if (p.Length == 1) p = Regex.Split(s, @",\s+"); if (p.Length == 1 && s.Count(c => c == ',') == 1 && s.IndexOf('.') < 0) p = s.Split(',');
            if (p.Length != 2) throw new MathError("Write a point as (x ; y), such as (2 ; −3).");
            return (Value(p[0]), Value(p[1]));
        }
        protected override Verdict Compare(string typed, string right)
        {
            var (x, y) = Read(typed); var (a, b) = Read(right); bool okX = Near(x, a, Places), okY = Near(y, b, Places);
            if (okX && okY) return Verdict.Right();
            if (Near(x, b, Places) && Near(y, a, Places)) return Verdict.Wrong("swapped", "Write the x-coordinate first, and then the y-coordinate.", 0.5);
            return okX ? Verdict.Wrong("one-coordinate", "Your x-coordinate is right. Check the y-coordinate.", 0.5) : okY ? Verdict.Wrong("one-coordinate", "Your y-coordinate is right. Check the x-coordinate.", 0.5) : Verdict.Wrong();
        }
    }

    class ValuesReply : Reply
    {
        public int Places = -1;
        static List<double> Read(string s)
        {
            var all = new List<double>();
            foreach (var p in Parts(s, @"\bor\b|\band\b|;|,\s+"))
            {
                string q = Bare(p);
                if (q.IndexOf('±') >= 0) { all.Add(Value(q.Replace('±', '+'))); all.Add(Value(q.Replace("±", "-"))); }
                else if (q.IndexOf("+-") >= 0) { all.Add(Value(q.Replace("+-", "+"))); all.Add(Value(q.Replace("+-", "-"))); }
                else all.Add(Value(q));
            }
            return all;
        }
        protected override Verdict Compare(string typed, string right)
        {
            if (Regex.IsMatch(typed, @"^\s*no\b", RegexOptions.IgnoreCase)) return Verdict.Wrong("no-solution", "There is at least one value.");
            List<double> t = Read(typed), r = Read(right); if (t.Count == 0) return Verdict.Unread("Type your answer first.");
            int hits = r.Count(v => t.Any(x => Near(x, v, Places))), extra = t.Count(x => !r.Any(v => Near(x, v, Places)));
            if (hits == r.Count && extra == 0) return Verdict.Right();
            if (hits == r.Count) return Verdict.Wrong("extra-value", "You have the right value, but also one that does not belong. Test your values.", 0.5);
            if (hits > 0 && extra == 0) return Verdict.Wrong("value-missing", hits == 1 ? "That value is right, but there is more than one." : "Those values are right, but there are more.", (double)hits / r.Count);
            if (hits > 0) return Verdict.Wrong("one-value-wrong", "Not all of your values are right.", (double)hits / r.Count * 0.8);
            if (t.Count == r.Count && r.All(v => t.Any(x => Close(x, v, Places)))) return Verdict.Wrong("rounded-early", Places >= 0 ? "You are very close. Check your rounding." : "You are very close, but give exact values.", 0.5);
            return t.Count == r.Count && r.All(v => t.Any(x => Expr.Near(x, -v))) ? Verdict.Wrong("sign", "Check the signs.", 0.5) : Verdict.Wrong();
        }
    }

    /// <summary>A set of numbers on the number line, as pieces that don't touch.</summary>
    public class NumberLine
    {
        public struct Piece { public double Low, High; public bool WithLow, WithHigh; }
        public readonly List<Piece> Pieces = new List<Piece>();
        const double Inf = double.PositiveInfinity;

        public static NumberLine All() => new NumberLine(-Inf, false, Inf, false);
        public NumberLine() { }
        public NumberLine(double low, bool withLow, double high, bool withHigh) { if (low < high || low == high && withLow && withHigh) Pieces.Add(new Piece { Low = low, High = high, WithLow = withLow && low > -Inf, WithHigh = withHigh && high < Inf }); }

        public NumberLine Or(NumberLine b)
        {
            var r = new NumberLine();
            foreach (var p in Pieces.Concat(b.Pieces).OrderBy(p => p.Low).ThenBy(p => p.WithLow ? 0 : 1))
            {
                int n = r.Pieces.Count - 1;
                if (n < 0 || p.Low > r.Pieces[n].High || p.Low == r.Pieces[n].High && !p.WithLow && !r.Pieces[n].WithHigh) { r.Pieces.Add(p); continue; }
                var q = r.Pieces[n];
                if (p.High > q.High) { q.High = p.High; q.WithHigh = p.WithHigh; } else if (p.High == q.High) q.WithHigh |= p.WithHigh;
                r.Pieces[n] = q;
            }
            return r;
        }
        public NumberLine And(NumberLine b)
        {
            var r = new NumberLine();
            foreach (var p in Pieces) foreach (var q in b.Pieces)
            {
                double low = Math.Max(p.Low, q.Low), high = Math.Min(p.High, q.High);
                bool wl = (p.Low < low || p.WithLow) && (q.Low < low || q.WithLow), wh = (p.High > high || p.WithHigh) && (q.High > high || q.WithHigh);
                r = r.Or(new NumberLine(low, wl, high, wh));
            }
            return r;
        }
        public bool Has(double v) => Pieces.Any(p => (v > p.Low || v == p.Low && p.WithLow) && (v < p.High || v == p.High && p.WithHigh));

        /// <summary>Reads -1 &lt; x ≤ 4, x &lt; 2 or x > 5, x ∈ (−1 ; 4], [2 ; ∞), x ≠ 3 and x ∈ ℝ.</summary>
        public static NumberLine Read(string s)
        {
            var words = Lexer.Read(s); if (words.Count == 0) throw new MathError("Type your answer first.");
            NumberLine all = null, piece = null; bool joinAnd = false; var part = new List<Token>(); int depth = 0;
            void Close(bool nextAnd)
            {
                if (part.Count > 0) { var one = One(part); piece = piece == null ? one : joinAnd ? piece.And(one) : one; part = new List<Token>(); }
                if (!nextAnd && piece != null) { all = all == null ? piece : all.Or(piece); piece = null; }
                joinAnd = nextAnd;
            }
            foreach (var t in words)
            {
                if (t.Kind == TokenKind.Open) depth++; if (t.Kind == TokenKind.Close) depth--;
                if (depth == 0 && (t.Is("or") || t.Is("∪"))) Close(false);
                else if (depth == 0 && (t.Is("and") || t.Is("∩") || t.Is(";") || t.Is(","))) Close(true);
                else part.Add(t);
            }
            Close(false);
            return all ?? throw new MathError("Write an inequality, such as x > 2.");
        }

        static double Number(List<Token> t)
        {
            if (t.Count == 1 && t[0].Is("∞")) return Inf;
            if (t.Count == 2 && t[1].Is("∞")) return t[0].Is("−") ? -Inf : Inf;
            double v = Expr.Read(t).Value; if (!Expr.Real(v)) throw new MathError("One of your numbers is not real."); return v;
        }
        static bool IsName(List<Token> t) => t.Count >= 1 && t[0].Kind == TokenKind.Letter && t[0].Text != "π" && (t.Count == 1 || t.Any(x => x.Kind == TokenKind.Open || x.Is("_")));

        static NumberLine One(List<Token> t)
        {
            int at = t.FindIndex(x => x.Is("∈"));
            if (at >= 0) t = t.Skip(at + 1).ToList();
            if (t.Count == 1 && t[0].Is("ℝ")) return All();
            if (t.Count > 2 && t[0].Kind == TokenKind.Open && t[t.Count - 1].Kind == TokenKind.Close && t.Any(x => x.Is(";")))
            {
                int mid = t.FindIndex(x => x.Is(";")); double a = Number(t.GetRange(1, mid - 1)), b = Number(t.GetRange(mid + 1, t.Count - mid - 2));
                if (a > b) throw new MathError("Write the smaller number first in an interval.");
                return new NumberLine(a, t[0].Is("["), b, t[t.Count - 1].Is("]"));
            }
            var signs = t.Select((x, i) => (x, i)).Where(p => p.x.Is("<") || p.x.Is(">") || p.x.Is("≤") || p.x.Is("≥") || p.x.Is("≠") || p.x.Is("=")).ToArray();
            if (signs.Length == 0 || signs.Length > 2) throw new MathError("Write an inequality, such as −1 < x ≤ 4.");
            var sides = new List<List<Token>>(); int from = 0;
            foreach (var (_, i) in signs) { sides.Add(t.GetRange(from, i - from)); from = i + 1; }
            sides.Add(t.GetRange(from, t.Count - from)); if (sides.Any(x => x.Count == 0)) throw new MathError("Something is missing next to your sign.");
            int name = sides.FindIndex(IsName); if (name < 0 || sides.Count(IsName) != 1) throw new MathError("Write the letter, such as x, with your numbers.");
            var r = All();
            for (int i = 0; i < signs.Length; i++)
            {
                string s = signs[i].x.Text; bool left = name <= i;                // the letter is on the left of this sign
                if (sides.Count == 3 && name != 1) throw new MathError("Write the letter between the two numbers.");
                double v = Number(sides[left ? i + 1 : i]); if (!left) s = s == "<" ? ">" : s == ">" ? "<" : s == "≤" ? "≥" : s == "≥" ? "≤" : s;
                r = r.And(s == "<" ? new NumberLine(-Inf, false, v, false) : s == "≤" ? new NumberLine(-Inf, false, v, true) : s == ">" ? new NumberLine(v, false, Inf, false) : s == "≥" ? new NumberLine(v, true, Inf, false) : s == "=" ? new NumberLine(v, true, v, true) : new NumberLine(-Inf, false, v, false).Or(new NumberLine(v, false, Inf, false)));
            }
            return r;
        }
    }

    class IntervalReply : Reply
    {
        public int Places = -1; public bool AnyEnds;
        protected override Verdict Compare(string typed, string right)
        {
            bool No(string s) => Regex.IsMatch(s, @"^\s*(no\b|none|∅)", RegexOptions.IgnoreCase); if (No(typed) || No(right)) return No(typed) == No(right);
            NumberLine a = NumberLine.Read(typed), b = NumberLine.Read(right);
            if (a.Pieces.Count == 0) return Verdict.Wrong("nothing-left", "No number can do all of that. Should there be an \"or\"?");
            bool Edge(double x, double y) => double.IsInfinity(x) || double.IsInfinity(y) ? x == y : Near(x, y, Places);
            if (a.Pieces.Count == b.Pieces.Count)
            {
                bool ends = true, signs = true;
                for (int i = 0; i < a.Pieces.Count; i++) { var p = a.Pieces[i]; var q = b.Pieces[i]; if (!Edge(p.Low, q.Low) || !Edge(p.High, q.High)) ends = false; if (p.WithLow != q.WithLow || p.WithHigh != q.WithHigh) signs = false; }
                if (ends) return signs || AnyEnds ? Verdict.Right() : Verdict.Wrong("end-points", "Your numbers are right. Look again at which end points belong: is it < or ≤?", 0.6);
            }
            double[] Ends(NumberLine r) => r.Pieces.SelectMany(p => new[] { p.Low, p.High }).Where(v => !double.IsInfinity(v)).Distinct().OrderBy(v => v).ToArray();
            double[] x1 = Ends(a), y1 = Ends(b);
            return x1.Length > 0 && x1.Length == y1.Length && x1.Zip(y1, Edge).All(ok => ok) ? Verdict.Wrong("wrong-side", "Your numbers are right, but you chose the wrong part of the number line.", 0.4) : Verdict.Wrong();
        }
    }

    class GeneralReply : Reply
    {
        public int Places = 2;
        static List<(double start, double step)> Read(string s, out bool letter)
        {
            letter = Regex.IsMatch(s, @"k\s*(∈|elem)\s*(ℤ|Z)"); s = Regex.Replace(s, @"[,;]?\s*\(?\s*(for\s+|where\s+)?k\s*(∈|elem)\s*(ℤ|ZZ|Z)\s*\)?\.?", ""); var all = new List<(double, double)>();
            foreach (var p in Parts(s, @"\bor\b|;|,\s+"))
            {
                string q = Bare(p).Replace("+-", "±");
                foreach (var sign in q.IndexOf('±') >= 0 ? new[] { "+", "-" } : new[] { "" })
                {
                    var e = Expr.Read(sign == "" ? q : q.Replace("±", sign)); var names = e.Vars();
                    if (names.Any(n => n != "k" && n != "n")) throw new MathError($"Use only the letter k in your solution, not {names.First(n => n != "k" && n != "n")}.");
                    double a = e.At(_ => 0), b = e.At(_ => 1), c = e.At(_ => 2);
                    if (!Expr.Real(a) || !Expr.Near(c - b, b - a)) throw new MathError("Write each solution as an angle plus k times the period.");
                    all.Add((a, Math.Abs(b - a)));
                }
            }
            return all;
        }
        static List<double> Angles(List<(double start, double step)> all)
        {
            var v = new List<double>();
            foreach (var (a, d) in all) { if (d < 1e-6) { v.Add(a); continue; } double x = a - Math.Floor((a + 720) / d) * d; for (; x < 720 - 1e-6; x += d) v.Add(x); }
            return v;
        }
        protected override Verdict Compare(string typed, string right)
        {
            var t = Read(typed, out bool letter); var r = Read(right, out _); double off = 0.75 * Math.Pow(10, -Math.Max(0, Places));
            if (t.All(x => x.step < 1e-6)) return Verdict.Wrong("no-period", "Those are single angles. A general solution also needs + k times the period.", 0.3);
            List<double> a = Angles(t), b = Angles(r); bool In(double v, List<double> all) => all.Any(x => { double g = Math.Abs(x - v); return g < off || Math.Abs(g - 1440) < off; });
            int hits = b.Count(v => In(v, a)); bool extra = a.Any(v => !In(v, b));
            if (hits == b.Count && !extra) return Verdict.Right(letter ? "" : "In the exam, also write k ∈ ℤ. There is a mark for it.");
            if (hits == b.Count) return Verdict.Wrong("extra-solution", "All the right angles are there, but also some that don't belong. Check your period.", 0.5);
            if (hits > 0 && !extra) return Verdict.Wrong("solution-missing", "Those angles are right, but there are more. Look for the second family, or check the period.", (double)hits / b.Count);
            return hits > 0 ? Verdict.Wrong("one-family-wrong", "Some of your angles are right. Check each family.", (double)hits / b.Count * 0.7) : Verdict.Wrong();
        }
    }
}
