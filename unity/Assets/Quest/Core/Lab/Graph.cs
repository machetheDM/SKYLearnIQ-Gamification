using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    public class Series
    {
        public string Name = "", Colour = "2563EB";
        public List<(double x, double y)> Points = new List<(double, double)>();
        /// <summary>Join the points with a line. Otherwise they are drawn as dots.</summary>
        public bool Line;
        /// <summary>Also draw the straight line of best fit.</summary>
        public bool Fit;
    }

    /// <summary>A graph. The lab works out the axes, so every screen draws it the same way.</summary>
    public class Graph
    {
        public string Title = "", X = "", Y = "";
        public List<Series> Series = new List<Series>();
        public bool FromZero = true;
        // Set these to stop the axes moving while a live graph grows.
        public double? MinX, MaxX, MinY, MaxY;

        /// <summary>Least squares: y = gradient × x + intercept.</summary>
        public static (double gradient, double intercept) BestFit(IReadOnlyList<(double x, double y)> p)
        {
            if (p.Count < 2) return (0, p.Count == 1 ? p[0].y : 0);
            double mx = p.Average(q => q.x), my = p.Average(q => q.y), sxx = p.Sum(q => (q.x - mx) * (q.x - mx));
            double m = sxx < 1e-15 ? 0 : p.Sum(q => (q.x - mx) * (q.y - my)) / sxx;
            return (m, my - m * mx);
        }

        /// <summary>The graph ready to draw. Positions run from 0 to 1, from the bottom left.</summary>
        public Drawing Draw()
        {
            var all = Series.SelectMany(s => s.Points).ToList();
            var (x0, x1, xs) = Axis(all.Select(p => p.x), MinX, MaxX);
            var (y0, y1, ys) = Axis(all.Select(p => p.y).Concat(Series.Where(s => s.Fit && s.Points.Count > 1 && x0 <= 0).Select(s => BestFit(s.Points).intercept)), MinY, MaxY);
            (double, double) At(double x, double y) => ((x - x0) / (x1 - x0), (y - y0) / (y1 - y0));
            var d = new Drawing { Title = Title, X = X, Y = Y };
            foreach (double v in xs) d.XTicks.Add((At(v, 0).Item1, Text.Num(v, 6)));
            foreach (double v in ys) d.YTicks.Add((At(0, v).Item2, Text.Num(v, 6)));
            foreach (var s in Series)
            {
                var points = s.Points.Select(p => At(p.x, p.y)).ToList();
                if (s.Line) d.Lines.Add((s.Colour, points)); else d.Marks.Add((s.Colour, points));
                if (!s.Fit || s.Points.Count < 2) continue;
                var (m, c) = BestFit(s.Points);
                d.Lines.Add((s.Colour, Clip(x0, m * x0 + c, x1, m * x1 + c, y0, y1).Select(p => At(p.x, p.y)).ToList()));
            }
            d.Keys.AddRange(Series.Where(s => s.Name != "").Select(s => (s.Colour, s.Name)));
            return d;
        }

        static IEnumerable<(double x, double y)> Clip(double xa, double ya, double xb, double yb, double low, double high)
        {
            (double, double) Cut(double x, double y, double ox, double oy)
            {
                double limit = y < low ? low : y > high ? high : y;
                return limit == y || oy == y ? (x, y) : (x + (ox - x) * (limit - y) / (oy - y), limit);
            }
            yield return Cut(xa, ya, xb, yb);
            yield return Cut(xb, yb, xa, ya);
        }

        (double, double, List<double>) Axis(IEnumerable<double> values, double? min, double? max)
        {
            var v = values.DefaultIfEmpty(0).ToList();
            double low = min ?? (FromZero ? Math.Min(0, v.Min()) : v.Min()), high = max ?? (FromZero ? Math.Max(0, v.Max()) : v.Max());
            if (high - low < 1e-12) high = low + 1;
            double raw = (high - low) / 5, size = Math.Pow(10, Math.Floor(Math.Log10(raw))), k = raw / size;
            double step = (k <= 1.001 ? 1 : k <= 2.001 ? 2 : k <= 5.001 ? 5 : 10) * size;
            if (min == null) low = Math.Floor(low / step + 1e-9) * step;
            if (max == null) high = Math.Ceiling(high / step - 1e-9) * step;
            var ticks = new List<double>();
            for (double t = Math.Ceiling(low / step - 1e-9) * step; t <= high + step * 1e-6; t += step) ticks.Add(Math.Abs(t) < step * 1e-6 ? 0 : t);
            return (low, high, ticks);
        }
    }

    public class Drawing
    {
        public string Title = "", X = "", Y = "";
        public readonly List<(double at, string text)> XTicks = new List<(double, string)>(), YTicks = new List<(double, string)>();
        public readonly List<(string colour, List<(double x, double y)> points)> Lines = new List<(string, List<(double, double)>)>(), Marks = new List<(string, List<(double, double)>)>();
        public readonly List<(string colour, string name)> Keys = new List<(string, string)>();
    }
}
