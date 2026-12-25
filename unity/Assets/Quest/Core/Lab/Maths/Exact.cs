using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>A fraction, always in its simplest form.</summary>
    public readonly struct Fraction : IEquatable<Fraction>
    {
        public readonly long Top; readonly long low;
        public long Low => low == 0 ? 1 : low;
        public Fraction(long top, long under = 1)
        {
            if (under == 0) throw new DivideByZeroException("a fraction with 0 below the line");
            long g = Exact.Gcd(top, under); if (under < 0) g = -g;
            Top = top / g; low = under / g;
        }
        public double Value => (double)Top / Low;
        public bool IsWhole => Low == 1;
        public static implicit operator Fraction(long n) => new Fraction(n);
        public static implicit operator Fraction(int n) => new Fraction(n);
        public static Fraction operator +(Fraction a, Fraction b) => new Fraction(a.Top * b.Low + b.Top * a.Low, a.Low * b.Low);
        public static Fraction operator -(Fraction a, Fraction b) => a + -b;
        public static Fraction operator -(Fraction a) => new Fraction(-a.Top, a.Low);
        public static Fraction operator *(Fraction a, Fraction b) => new Fraction(a.Top * b.Top, a.Low * b.Low);
        public static Fraction operator /(Fraction a, Fraction b) => new Fraction(a.Top * b.Low, a.Low * b.Top);
        public static bool operator ==(Fraction a, Fraction b) => a.Equals(b);
        public static bool operator !=(Fraction a, Fraction b) => !a.Equals(b);
        public bool Equals(Fraction b) => Top == b.Top && Low == b.Low;
        public override bool Equals(object o) => o is Fraction f && Equals(f);
        public override int GetHashCode() => (Top * 397 ^ Low).GetHashCode();
        /// <summary>As mathematics: -3/4 or 5.</summary>
        public override string ToString() => (Top < 0 ? "-" : "") + (Low == 1 ? Quest.Text.Num(Math.Abs(Top)) : $"{Math.Abs(Top)}/{Low}");
    }

    /// <summary>Writes exact numbers and polynomials as mathematics, with the signs and the ones that a person would write.</summary>
    public static class Exact
    {
        public static long Gcd(long a, long b) { a = Math.Abs(a); b = Math.Abs(b); while (b != 0) { long t = a % b; a = b; b = t; } return a == 0 ? 1 : a; }
        /// <summary>The root of a whole number: (6, 2) for √72 = 6√2.</summary>
        public static (long outside, long inside) Surd(long n) { long k = 1; for (long i = 2; i * i <= n; i++) while (n % (i * i) == 0) { n /= i * i; k *= i; } return (k, n); }
        /// <summary>√n as mathematics: 6sqrt(2), sqrt(5) or 4.</summary>
        public static string Root(long n) { var (k, m) = Surd(n); return m == 1 ? $"{k}" : m == 0 ? "0" : (k == 1 ? "" : $"{k}") + $"sqrt({m})"; }
        public static bool IsSquare(long n) { if (n < 0) return false; long r = (long)Math.Round(Math.Sqrt(n)); return r * r == n; }

        /// <summary>A number for mathematics: 2,5 or -3. Fractions stay fractions when you pass a Fraction to the other methods.</summary>
        public static string Num(double v, int places = 4) => Quest.Text.Num(v, places).Replace("−", "-");
        /// <summary>A number with exactly this many decimals: 3,50.</summary>
        public static string Fixed(double v, int places)
        {
            string s = Num(v, places); if (places == 0) return s;
            int c = s.IndexOf(','); if (c < 0) { s += ","; c = s.Length - 1; }
            return s.PadRight(c + 1 + places, '0');
        }
        /// <summary>South African money: R12 500,00.</summary>
        public static string Rand(double v) => (v < 0 ? "−" : "") + "R" + Fixed(Math.Abs(v), 2);

        /// <summary>
        /// A sum of terms with their signs: Sum((2, "x^2"), (-1, "x"), (0, "y"), (5, "")) is 2x^2 - x + 5. A term that is 0 is left out.
        /// </summary>
        public static string Sum(params (Fraction k, string of)[] terms)
        {
            string s = "";
            foreach (var (k, of) in terms)
            {
                if (k.Top == 0) continue;
                var size = k.Top < 0 ? -k : k; string body = of == "" ? size.ToString() : size == 1 ? of : size.IsWhole ? size + of : $"{size} {of}";
                s += s == "" ? (k.Top < 0 ? "-" : "") + body : (k.Top < 0 ? " - " : " + ") + body;
            }
            return s == "" ? "0" : s;
        }
        /// <summary>A polynomial from its highest power: Poly("x", 1, -5, 6) is x^2 - 5x + 6.</summary>
        public static string Poly(string x, params Fraction[] k) => Sum(k.Select((c, i) => { int p = k.Length - 1 - i; return (c, p == 0 ? "" : p == 1 ? x : $"{x}^{p}"); }).ToArray());
        /// <summary>x moved by a number, for a bracket: Shift("x", 3) is x - 3 and Shift("x", 0) is x.</summary>
        public static string Shift(string x, Fraction by) => Sum((1, x), (-by, ""));
        /// <summary>One factor (x - 3), or just x when the root is 0.</summary>
        public static string Factor(string x, Fraction root) => root.Top == 0 ? x : root.IsWhole ? $"({Shift(x, root)})" : $"({Sum((root.Low, x), (-root.Top, ""))})";
        /// <summary>A negative number gets brackets, for showing substitution.</summary>
        public static string Sub(Fraction v) => v.Top < 0 || !v.IsWhole ? $"({v})" : v.ToString();
        /// <summary>A point as printed in the papers: (2 ; -3).</summary>
        public static string Point(Fraction x, Fraction y) => $"({x} ; {y})";
        public static string Point(double x, double y, int places = 2) => $"({Num(x, places)} ; {Num(y, places)})";
    }
}
