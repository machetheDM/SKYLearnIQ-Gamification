using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Quest.Lab
{
    /// <summary>What all the activities of the topic Statistics need: the numbers, the view, and two kinds of answers.</summary>
    static class StatisticsTool
    {
        // ---- the numbers, as the information sheet and the usual school calculators give them
        /// <summary>The population standard deviation, σ.</summary>
        public static double Sd(IReadOnlyCollection<double> x) { double m = x.Average(); return Math.Sqrt(x.Sum(v => (v - m) * (v - m)) / x.Count); }
        /// <summary>The standard deviation of a sample, s, which divides by n − 1. Learners read it by mistake.</summary>
        public static double SampleSd(IReadOnlyCollection<double> x) => Sd(x) * Math.Sqrt(x.Count / (x.Count - 1.0));
        public static double Median(IEnumerable<double> x) { var s = x.OrderBy(v => v).ToArray(); int n = s.Length; return n % 2 == 1 ? s[n / 2] : (s[n / 2 - 1] + s[n / 2]) / 2; }
        /// <summary>Minimum, lower quartile, median, upper quartile and maximum. The median is left out of both halves when n is odd.</summary>
        public static double[] Five(IEnumerable<double> x) { var s = x.OrderBy(v => v).ToArray(); int half = s.Length / 2; return new[] { s[0], Median(s.Take(half)), Median(s), Median(s.Skip(s.Length - half)), s[s.Length - 1] }; }
        /// <summary>The least squares line y = a + bx, and the correlation coefficient r.</summary>
        public static (double a, double b, double r) Line(IReadOnlyList<(double x, double y)> p)
        {
            double mx = p.Average(q => q.x), my = p.Average(q => q.y), xx = p.Sum(q => (q.x - mx) * (q.x - mx)), yy = p.Sum(q => (q.y - my) * (q.y - my)), xy = p.Sum(q => (q.x - mx) * (q.y - my));
            double b = xx < 1e-12 ? 0 : xy / xx; return (my - b * mx, b, xx < 1e-12 || yy < 1e-12 ? 0 : xy / Math.Sqrt(xx * yy));
        }
        /// <summary>a + bx as calculators write it, with two decimals: 1,77 + 0,22x.</summary>
        public static string Straight(double a, double b, int places = 2) => $"{Exact.Fixed(a, places)} {(b < 0 ? "-" : "+")} {Exact.Fixed(Math.Abs(b), places)}x";
        /// <summary>A list of data as the papers print it: 4 ; 7 ; 9.</summary>
        public static string List(IEnumerable<double> x) => string.Join("\u00a0; ", x.Select(v => Quest.Text.Num(v)));

        /// <summary>
        /// Faces a part of the scene from (x0 ; y0) to (x1 ; y1) at a depth z, and steps back just far enough to see all of it on this
        /// screen. The space at the top is for the readings and at the bottom for the formula, in points of the screen.
        /// </summary>
        public static void Frame(Scene scene, double x0, double x1, double y0, double y1, double z = 0, double top = 64, double bottom = 62, double side = 16, double pitch = 6, double yaw = 0)
        {
            double w = scene.ScreenWide, h = scene.ScreenHigh, unit = Math.Max((x1 - x0) / Math.Max(60, w - 2 * side), (y1 - y0) / Math.Max(60, h - top - bottom));
            scene.Look((x0 + x1) / 2, (y0 + y1) / 2 + (top - bottom) / 2 * unit, z, unit * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), yaw, pitch); scene.LowPitch = 0;
        }

        /// <summary>The equation of a least squares line. Its two numbers may be rounded to two decimals, or have more.</summary>
        public static Reply LineReply(Func<(double a, double b)> line) => new StatisticsLineReply(line);
        /// <summary>A number read from a graph. Every value that is near enough is right.</summary>
        public static Reply About(double right, double within, int places = 1, string close = "You are close. Read the graph again, more carefully.", string hint = "a number from the graph") => new StatisticsAboutReply(right, within, places) { Close = close, Hint = hint };
    }

    /// <summary>A cumulative frequency curve: smooth, through the point at the end of every class, and never going down.</summary>
    class StatisticsOgive
    {
        readonly double first, width; readonly int[] f; readonly double[] knots; int K => f.Length;           // the knots are the gradients at the points
        public StatisticsOgive(double first, double width, int[] frequencies)
        {
            this.first = first; this.width = width; f = frequencies.ToArray(); var d = f.Select(v => v / width).ToArray(); knots = new double[K + 1]; knots[0] = d[0] * 0.5; knots[K] = d[K - 1] * 0.3;
            for (int i = 1; i < K; i++) knots[i] = d[i - 1] + d[i] == 0 ? 0 : 2 * d[i - 1] * d[i] / (d[i - 1] + d[i]);
        }
        public double Edge(int i) => first + width * i;
        /// <summary>The cumulative frequency at the end of so many classes.</summary>
        public int Sum(int classes) => f.Take(classes).Sum();
        /// <summary>How many values are less than x.</summary>
        public double InBy(double x)
        {
            if (x <= first) return 0; if (x >= Edge(K)) return Sum(K); int i = Math.Min(K - 1, (int)((x - first) / width)); double u = (x - Edge(i)) / width, a = Sum(i), b = Sum(i + 1), v = 1 - u;
            return a * (1 + 2 * u) * v * v + b * u * u * (3 - 2 * u) + knots[i] * width * u * v * v - knots[i + 1] * width * u * u * v;
        }
        /// <summary>The value with n of the values below it.</summary>
        public double When(double n) { double a = first, b = Edge(K); for (int i = 0; i < 50; i++) { double m = (a + b) / 2; if (InBy(m) < n) a = m; else b = m; } return (a + b) / 2; }
    }

    class StatisticsLineReply : Reply
    {
        public StatisticsLineReply(Func<(double a, double b)> line) { right = () => { var (a, b) = line(); return "y = " + StatisticsTool.Straight(a, b); }; Hint = "y = a + bx"; Keys = new[] { "y", "=", "x", "+", "−", "," }; }
        internal static (double a, double b) Read(string s)
        {
            var sides = Regex.Replace(s, @"ŷ|y\s*\^|hat\(y\)", "y").Split('=');
            if (sides.Length > 2 || sides.Length == 2 && sides[0].Trim() != "y") throw new MathError("Write the line as y = a + bx, with your two numbers");
            var e = Expr.Read(sides[sides.Length - 1]); if (e.Vars().Any(n => n != "x")) throw new MathError("Write numbers in the place of a and b, and keep the x");
            double a = e.At(_ => 0), one = e.At(_ => 1), two = e.At(_ => 2); if (!Expr.Real(a) || !Expr.Real(one) || Math.Abs(two - 2 * one + a) > 1e-7 * Math.Max(1, Math.Abs(two))) throw new MathError("The equation of a straight line is asked, such as y = 2,5 + 1,3x");
            return (a, one - a);
        }
        protected override Verdict Compare(string typed, string right)
        {
            var (a, b) = Read(typed); var (c, d) = Read(right); bool Near(double u, double v) => Math.Abs(u - v) <= 0.01 + 1e-9;         // both may be rounded in their own way
            if (Near(a, c) && Near(b, d)) return Verdict.Right();
            if (Near(a, d) && Near(b, c)) return Verdict.Wrong("a-and-b-swapped", "Your two numbers are right, but they changed places. On the calculator, a is the constant and b is the gradient, in front of x.", 0.6);
            return Near(a, c) ? Verdict.Wrong("gradient-wrong", "Your constant a is right. Check the gradient b.", 0.4) : Near(b, d) ? Verdict.Wrong("constant-wrong", "Your gradient b is right. Check the constant a.", 0.4) : Verdict.Wrong("line-wrong", "Check the values in your calculator, x first and then y, and read a and b again.");
        }
    }

    class StatisticsAboutReply : Reply
    {
        readonly double within; public new string Close = "";
        public StatisticsAboutReply(double value, double within, int places) { this.within = within; right = () => Lab.Exact.Num(value, places); Keys = new[] { ",", "−" }; }
        protected override Verdict Compare(string typed, string right)
        {
            double v = Value(typed), r = Value(right); double off = Math.Abs(v - r);
            return off <= within + 1e-9 ? Verdict.Right() : off <= within * 2 + 1e-9 ? Verdict.Wrong("read-roughly", Close, 0.5) : Verdict.Wrong();
        }
    }
}
