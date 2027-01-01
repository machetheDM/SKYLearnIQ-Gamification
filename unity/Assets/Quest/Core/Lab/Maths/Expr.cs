using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>The learner's line can't be read as mathematics. The message says why, in plain words.</summary>
    public class MathError : Exception { public MathError(string message) : base(message) { } }

    /// <summary>
    /// An expression that can be worked out, such as 2x^2 - 3x + 1 or sqrt(5)/2. Angles are in degrees. Products without a
    /// sign are read from left to right: 1/2x is half of x.
    /// </summary>
    public class Expr
    {
        public readonly string Op;                  // "num", "var", "+", "*", "/", "^", "neg", or a function
        public readonly double Number;
        public readonly string Name = "";
        public readonly Expr[] Of;
        public bool Bracketed;                      // the learner wrote brackets around it
        public bool Decimal;                        // a number that was typed with a comma

        Expr(string op, params Expr[] of) { Op = op; Of = of; }
        Expr(double number) { Op = "num"; Number = number; Of = new Expr[0]; }
        Expr(string op, string name) { Op = op; Name = name; Of = new Expr[0]; }

        public double At(Func<string, double> value)
        {
            double A(int i) => Of[i].At(value);
            const double rad = Math.PI / 180;
            switch (Op)
            {
                case "num": return Number;
                case "var": return value(Name);
                case "neg": return -A(0);
                case "+": return Of.Sum(e => e.At(value));
                case "*": { double p = 1; foreach (var e in Of) p *= e.At(value); return p; }
                case "/": return A(0) / A(1);
                case "^": return Power(A(0), Of[1], A(1));
                case "sqrt": return Math.Sqrt(A(0));
                case "root": return Power(A(1), new Expr("/", new Expr(1), Of[0]), 1 / A(0));
                case "abs": return Math.Abs(A(0));
                case "sin": return Clean(Math.Sin(A(0) * rad));
                case "cos": return Clean(Math.Cos(A(0) * rad));
                case "tan": { double c = Clean(Math.Cos(A(0) * rad)); return c == 0 ? double.NaN : Clean(Math.Sin(A(0) * rad)) / c; }
                case "cosec": { double v = Clean(Math.Sin(A(0) * rad)); return v == 0 ? double.NaN : 1 / v; }
                case "sec": { double v = Clean(Math.Cos(A(0) * rad)); return v == 0 ? double.NaN : 1 / v; }
                case "cot": { double v = Clean(Math.Sin(A(0) * rad)); return v == 0 ? double.NaN : Clean(Math.Cos(A(0) * rad)) / v; }
                case "log": return Math.Log(A(1)) / Math.Log(A(0));
                case "!": { double n = A(0), f = 1; if (n < 0 || n > 170 || Math.Abs(n - Math.Round(n)) > 1e-9) return double.NaN; for (int i = 2; i <= n + 0.5; i++) f *= i; return f; }
                default: throw new InvalidOperationException(Op);
            }
        }

        static double Clean(double v) => Math.Abs(v) < 1e-15 ? 0 : v;

        /// <summary>A negative number has an odd root, such as the cube root of −8.</summary>
        static double Power(double b, Expr power, double p)
        {
            if (b >= 0 || Math.Abs(p - Math.Round(p)) < 1e-12) return Math.Pow(b, Math.Abs(p - Math.Round(p)) < 1e-12 ? Math.Round(p) : p);
            while (power.Op == "neg") power = power.Of[0];
            if (power.Op == "/" && power.Vars().Count == 0)
            {
                double top = power.Of[0].At(_ => 0), under = power.Of[1].At(_ => 0);
                if (Math.Abs(under % 2) == 1 && Math.Abs(top - Math.Round(top)) < 1e-12) return (Math.Abs(top % 2) == 1 ? -1 : 1) * Math.Pow(-b, p);
            }
            return double.NaN;
        }

        public double Value => At(n => throw new MathError($"There is a letter {n} in your answer. Give a number."));
        public HashSet<string> Vars() { var s = new HashSet<string>(); Walk(e => { if (e.Op == "var") s.Add(e.Name); }); return s; }
        public void Walk(Action<Expr> visit) { visit(this); foreach (var e in Of) e.Walk(visit); }
        /// <summary>How many numbers, letters and signs it has. A smaller one is simpler.</summary>
        public int Size { get { int n = 0; Walk(e => n += e.Op == "neg" ? 0 : 1); return n; } }

        /// <summary>A sum, once needless brackets are taken away.</summary>
        public bool IsSum => Op == "+" || Op == "neg" && Of[0].IsSum;

        // ---- reading
        public static Expr Read(string text)
        {
            var t = Lexer.Read(text);
            if (t.Count == 0) throw new MathError("Type your answer first.");
            return Read(t);
        }

        public static Expr Read(List<Token> tokens)
        {
            if (tokens.Count == 0) throw new MathError("Something is missing in your answer.");
            var p = new Parser { T = tokens }; var e = p.Sum();
            if (!p.Done) throw new MathError(p.Here.Kind == TokenKind.Close ? "There is a bracket too many." : $"I can't read your answer at {p.Here.Text}");
            return e;
        }

        public static bool TryValue(string text, out double value)
        {
            value = double.NaN;
            try { value = Read(text).Value; } catch (MathError) { }
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        class Parser
        {
            public List<Token> T; int i;
            public bool Done => i >= T.Count;
            public Token Here => T[i];
            bool At(string s) => !Done && T[i].Is(s);
            bool Take(string s) { if (!At(s)) return false; i++; return true; }

            public Expr Sum()
            {
                var parts = new List<Expr>(); bool minus = false;
                if (Take("−")) minus = true; else Take("+");
                while (true)
                {
                    var p = Product(); parts.Add(minus ? new Expr("neg", p) : p);
                    if (Take("+")) minus = false; else if (Take("−")) minus = true; else break;
                }
                return parts.Count == 1 ? parts[0] : new Expr("+", parts.ToArray());
            }

            bool Starts => !Done && (T[i].Kind == TokenKind.Number || T[i].Kind == TokenKind.Letter || T[i].Kind == TokenKind.Open || T[i].Kind == TokenKind.Name && T[i].Text != "or" && T[i].Text != "and");

            Expr Product()
            {
                var e = Signed();
                while (true)
                {
                    if (Take("·") || Take("×")) e = Times(e, Signed());
                    else if (Take("/") || Take(":")) e = new Expr("/", e, Signed());
                    else if (Starts) e = Times(e, Power());
                    else return e;
                }
            }

            static Expr Times(Expr a, Expr b) => new Expr("*", (a.Op == "*" && !a.Bracketed ? a.Of : new[] { a }).Concat(new[] { b }).ToArray());
            Expr Signed() { if (Take("−")) return new Expr("neg", Signed()); Take("+"); return Power(); }

            Expr Power()
            {
                var e = After(Atom());
                return Take("^") ? new Expr("^", e, Raised()) : e;
            }
            Expr Raised() { if (Take("−")) return new Expr("neg", Raised()); var e = After(Atom()); return Take("^") ? new Expr("^", e, Raised()) : e; }

            Expr After(Expr e)
            {
                while (true)
                {
                    if (Take("°")) continue;                          // angles are in degrees already
                    if (Take("!")) e = new Expr("!", e);
                    else if (Take("%")) e = new Expr("/", e, new Expr(100));
                    else return e;
                }
            }

            Expr Atom()
            {
                if (Done) throw new MathError("Something is missing at the end of your answer.");
                var k = T[i++];
                if (k.Kind == TokenKind.Number) { if (!Question.Read(k.Text, out double v)) throw new MathError("I can't read the number " + k.Text); return new Expr(v) { Decimal = k.Text.IndexOf(',') >= 0 }; }
                if (k.Kind == TokenKind.Letter)
                {
                    if (k.Text == "π") return new Expr(Math.PI);
                    string name = k.Text;
                    if (At("_")) { i++; name += "_" + (Take("(") ? Inside() : T[i++].Text); }
                    return new Expr("var", name);
                }
                if (k.Kind == TokenKind.Open)
                {
                    var e = Sum(); if (Done) throw new MathError("A bracket is not closed.");
                    if (Here.Kind != TokenKind.Close) throw new MathError($"I can't read your answer at {Here.Text}");
                    i++; e.Bracketed = true; return e;
                }
                if (k.Is("|")) { var e = Sum(); if (!Take("|")) throw new MathError("The sign | needs a partner."); return new Expr("abs", e); }
                if (k.Kind == TokenKind.Name) return Function(k.Text);
                throw new MathError(k.Kind == TokenKind.Close ? "A bracket has nothing in it, or closes too early." : $"I can't read your answer at {k.Text}");
            }

            string Inside() { string s = ""; while (!Done && !At(")")) s += T[i++].Text; i++; return s; }

            Expr Function(string f)
            {
                if (f == "sqrt") return new Expr("sqrt", After(Atom()));
                if (f == "root")
                {
                    if (!Take("(")) throw new MathError("Write a root as root(3 ; x).");
                    var n = Sum(); if (!Take(";")) throw new MathError("Write a root as root(3 ; x)."); var x = Sum(); if (!Take(")")) throw new MathError("A bracket is not closed.");
                    return new Expr("root", n, x);
                }
                if (f != "sin" && f != "cos" && f != "tan" && f != "cosec" && f != "sec" && f != "cot" && f != "log") throw new MathError($"I can't read your answer at {f}");
                Expr power = null, low = null;
                while (At("^") || At("_")) { bool up = T[i++].Is("^"); var e = Raised(); if (up) power = e; else low = e; }
                var arg = Argument();
                var made = f == "log" ? new Expr("log", low ?? new Expr(10), arg) : new Expr(f, arg);
                return power == null ? made : new Expr("^", made, power);
            }

            /// <summary>sin(2x), or sin 2x without brackets: the numbers and letters up to the next sign or function.</summary>
            Expr Argument()
            {
                if (!Done && T[i].Kind == TokenKind.Open) return After(Atom());
                if (Take("−")) return new Expr("neg", Argument());
                Expr e = null;
                while (!Done && (T[i].Kind == TokenKind.Number || T[i].Kind == TokenKind.Letter || T[i].Is("sqrt"))) { var p = Power(); e = e == null ? p : Times(e, p); if (At("/") && i + 1 < T.Count && T[i + 1].Kind == TokenKind.Number && e.Op != "num") { i++; e = new Expr("/", e, Power()); } }
                return e ?? throw new MathError("A function such as sin needs an angle after it.");
            }
        }

        // ---- comparing
        static readonly double[] Tries = { 0.37, 1.31, 2.73, 4.19, 7.6, -0.83, -1.57, -3.41, 11.3, 23.9, 0.071, -8.2 };

        /// <summary>Equal at enough places, for every letter in them.</summary>
        public static bool Same(Expr a, Expr b)
        {
            var names = a.Vars().Union(b.Vars()).OrderBy(n => n).ToArray();
            if (names.Length == 0) return Near(a.Value, b.Value);
            int seen = 0;
            for (int k = 0; k < Tries.Length * 2; k++)
            {
                double At(string n) => Tries[(k * (1 + 2 * Array.IndexOf(names, n)) + 5 * Array.IndexOf(names, n)) % Tries.Length] * (k < Tries.Length ? 1 : 1.17);
                double x = a.At(At), y = b.At(At); bool noX = !Real(x), noY = !Real(y);
                if (noX && noY) continue;
                if (noX != noY) { if (k < Tries.Length && Math.Abs(noX ? y : x) < 1e6) return false; continue; }
                if (!Near(x, y)) return false;
                seen++;
            }
            return seen >= 4;
        }

        public static bool Real(double v) => !double.IsNaN(v) && !double.IsInfinity(v);
        public static bool Near(double a, double b) => Math.Abs(a - b) <= 1e-9 * Math.Max(1, Math.Max(Math.Abs(a), Math.Abs(b)));

        /// <summary>No fraction can still be cancelled, and no root still has a square number in it.</summary>
        public bool IsSimplest()
        {
            bool ok = true;
            bool Whole(Expr e, out long n) { while (e.Op == "neg") e = e.Of[0]; n = 0; if (e.Op != "num" || e.Decimal || Math.Abs(e.Number) > 1e12) return false; n = (long)Math.Round(e.Number); return n != 0; }
            Walk(e =>
            {
                if (e.Op == "/" && Whole(e.Of[0], out long a) && Whole(e.Of[1], out long b) && (Exact.Gcd(a, b) > 1 || b == 1)) ok = false;
                if (e.Op == "/" && e.Of[1].Op == "/" || e.Op == "/" && e.Of[0].Op == "/") ok = false;
                if (e.Op == "sqrt" && Whole(e.Of[0], out long n)) for (long k = 2; k * k <= n; k++) if (n % (k * k) == 0) ok = false;
                if ((e.Op == "+" || e.Op == "*") && e.Of.Count(x => Whole(x, out _)) > 1) ok = false;
                if (e.Op == "^" && Whole(e.Of[0], out _) && Whole(e.Of[1], out _)) ok = false;
            });
            return ok;
        }
    }
}
