using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>Solid shapes and small helpers for the activities of the topic Calculus.</summary>
    static class CalculusShapes
    {
        // In the texts of this topic a fraction after lim stands in col( ; …), a colour that changes nothing. Without it, lim is drawn above the line of the fraction.
        /// <summary>Straight boxes in one surface, each from its low corner to its high corner.</summary>
        public static Shape Boxes(this Shape s, IEnumerable<(V3 low, V3 high)> boxes)
        {
            var at = new List<V3>(); var tri = new List<int>();
            foreach (var (a, b) in boxes)
            {
                V3 P(int x, int y, int z) => new V3(x == 0 ? a.X : b.X, y == 0 ? a.Y : b.Y, z == 0 ? a.Z : b.Z);
                void Side(V3 p, V3 q, V3 r, V3 t) { int n = at.Count; at.AddRange(new[] { p, q, r, t }); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); }
                Side(P(0, 0, 0), P(0, 1, 0), P(1, 1, 0), P(1, 0, 0)); Side(P(1, 0, 1), P(1, 1, 1), P(0, 1, 1), P(0, 0, 1)); Side(P(0, 0, 1), P(0, 1, 1), P(0, 1, 0), P(0, 0, 0));
                Side(P(1, 0, 0), P(1, 1, 0), P(1, 1, 1), P(1, 0, 1)); Side(P(0, 1, 0), P(0, 1, 1), P(1, 1, 1), P(1, 1, 0)); Side(P(0, 0, 1), P(0, 0, 0), P(1, 0, 0), P(1, 0, 1));
            }
            return s.Set(at, tri);
        }

        /// <summary>The edges of boxes as thin bars, so that each box can be told from the next one.</summary>
        public static Shape Edges(this Shape s, IEnumerable<(V3 low, V3 high)> boxes, double r)
        {
            var bars = new List<(V3, V3)>(); var d = new V3(r, r, r);
            foreach (var (a, b) in boxes) for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++)
            {
                double x = i == 0 ? a.X : b.X, y = j == 0 ? a.Y : b.Y, z = j == 0 ? a.Z : b.Z, y2 = i == 0 ? a.Y : b.Y;
                bars.Add((new V3(a.X, y2, z) - d, new V3(b.X, y2, z) + d)); bars.Add((new V3(x, a.Y, z) - d, new V3(x, b.Y, z) + d)); bars.Add((new V3(x, y, a.Z) - d, new V3(x, y, b.Z) + d));
            }
            return s.Boxes(bars);
        }

        /// <summary>The front of solid ground under a graph, from the graph down to a level.</summary>
        public static Shape Front(this Shape s, Func<double, double> f, double from, double to, double low, double high, double z, int n = 90)
        {
            var at = new List<V3>(); var tri = new List<int>();
            for (int i = 0; i <= n; i++) { double x = from + (to - from) * i / n, y = Math.Min(high, Math.Max(low, f(x))); at.Add(new V3(x, y, z)); at.Add(new V3(x, low, z)); if (i > 0) { int k = 2 * i; tri.AddRange(new[] { k - 2, k, k - 1, k - 1, k, k + 1 }); } }
            return s.Set(at, tri);
        }

        /// <summary>The surface on top of solid ground, which runs back from the graph.</summary>
        public static Shape Top(this Shape s, Func<double, double> f, double from, double to, double low, double high, double z, double back, int n = 90) =>
            s.Sheet(n, 1, (u, v) => { double x = from + (to - from) * u; return new V3(x, Math.Min(high, Math.Max(low, f(x))), z + (back - z) * v); });

        /// <summary>Lets the numbers on the y-axis stand for more. The plane writes its numbers again only when a step changes, so the step changes by almost nothing.</summary>
        public static void Scaled(this Plane p, double step, double times) => p.StepY = step + times * 1e-9;

        /// <summary>Looks straight at a part of the scene and steps back until it fits between the readings and the formula, for two planes together.</summary>
        public static void Fit(this Scene s, double x0, double x1, double y0, double y1, double top, double bottom, double side = 22)
        {
            double unit = Math.Max((x1 - x0) / Math.Max(60, s.ScreenWide - 2 * side), (y1 - y0) / Math.Max(60, s.ScreenHigh - top - bottom));
            s.Look((x0 + x1) / 2, (y0 + y1) / 2 + (top - bottom) / 2 * unit, 0, unit * s.ScreenHigh / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * s.ScreenHigh / s.ScreenWide), 0, 0);
        }

        /// <summary>How much further back the camera must stand on a small screen, where the readings and the formula take a larger part of the height.</summary>
        public static double Back(this Scene s) => s.ScreenHigh / Math.Max(100, s.ScreenHigh - 140) / 1.315;

        /// <summary>The gradient of a graph at x, found with numbers. Only for drawing: the answers use the exact derivative.</summary>
        public static double Slope(Func<double, double> f, double x) => (f(x + 1e-5) - f(x - 1e-5)) / 2e-5;

        /// <summary>Hides or shows the frame of a plane: its board, grid and axes.</summary>
        public static void Frame(this Plane p, bool on, string board = "FFFFFF") { p.Grid = p.Axes = p.Numbers = on; p.Board = on ? board : null; }
    }
}
