using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// A graph on a white board in the scene. Time runs to the right. The code chooses the range again for each run, so
    /// that a value above the time axis is positive and a value below it is negative.
    /// </summary>
    class AtpMotionChart
    {
        const double Z = -0.35;
        readonly double left, right, low, high, letter; readonly string colour;
        readonly Shape grid, axes, curve, mine, ghost, tangent, plus, minus, dot, now; readonly Shape board;
        readonly Sign title, note, first, last, zero; readonly Sign[] ticks; readonly bool names;
        double tMax = 1, min = -1, max = 1;

        /// <summary>The four numbers are the edges of the board. Names says that this board also writes the numbers of the time axis.</summary>
        public AtpMotionChart(Scene scene, double x0, double x1, double y0, double y1, double letter, string colour, bool names)
        {
            this.letter = letter; this.colour = colour; this.names = names;
            left = x0 + letter * 2.9; right = x1 - letter * 2.8; low = y0 + letter * (names ? 2.45 : 0.6); high = y1 - letter * 1.75;
            board = scene.Shape("FFFFFF", 1, true).Panel(x1 - x0, y1 - y0); board.At = new V3((x0 + x1) / 2, (y0 + y1) / 2, 0);
            plus = scene.Shape("60A5FA", 0.6, true); minus = scene.Shape("F87171", 0.6, true);
            grid = scene.Shape("DCE3EA", 1, true); axes = scene.Shape("0F172A", 1, true); ghost = scene.Shape("94A3B8", 1, true); curve = scene.Shape(colour, 1, true); mine = scene.Shape("DB2777", 1, true);
            tangent = scene.Shape("0F172A", 1, true); now = scene.Shape("64748B", 1, true); dot = scene.Shape("0F172A", 1, true).Ball(letter * 0.3, 12);
            title = Write(scene, x0, y1 - letter * 0.85, colour); note = Write(scene, x1, y1 - letter * 0.85, "BE185D");
            first = Write(scene, 0, 0, "0F172A"); last = Write(scene, 0, 0, "0F172A"); zero = Write(scene, left - letter * 0.6, 0, "0F172A"); zero.Text = "0";
            ticks = names ? Enumerable.Range(0, 9).Select(_ => Write(scene, 0, y0 + letter * 1.75, "475569")).ToArray() : new Sign[0];
            if (names) Write(scene, (left + right) / 2, y0 + letter * 0.7, "0F172A").Text = "Time (s)";
            edge = (x0, x1);
        }
        readonly (double a, double b) edge;
        Sign Write(Scene scene, double x, double y, string colour) { var s = scene.Label("", x, y, Z - 0.12, letter * 0.92, colour); s.Floats = false; return s; }
        /// <summary>About how wide words are, to line them up with an edge.</summary>
        double Wide(string text) => text.Sum(c => "ijl.,:·()'′⁻¹² ".IndexOf(c) >= 0 ? 0.27 : c == 'm' || c == 'w' ? 0.8 : 0.54) * letter * 0.92;

        public V3 At(double t, double v) => new V3(left + (right - left) * t / tMax, low + (high - low) * (Math.Max(min, Math.Min(max, v)) - min) / (max - min), Z);

        /// <summary>Chooses the range and draws the axes again.</summary>
        public void Range(double end, double lowest, double highest)
        {
            double room = Math.Max(1e-6, highest - lowest) * 0.14; tMax = end; min = Math.Min(0, lowest) - room; max = Math.Max(0, highest) + room;
            if (min > -(max - min) * 0.2) min = -max * 0.25; if (max < (max - min) * 0.2) max = -min * 0.25;
            double step = end > 2.6 ? 0.5 : 0.25, a = letter * 0.26; V3 start = At(0, 0), tip = new V3(right + letter * 0.9, start.Y, Z), bottom = At(0, min), top = At(0, max) + V3.Up * (letter * 0.25);
            var lines = new List<(V3, V3)>(); int n = 0;
            for (double t = step; t <= end + 1e-6; t += step)
            {
                lines.Add((At(t, min) + new V3(0, 0, 0.1), At(t, max) + new V3(0, 0, 0.1)));
                if (names && Math.Abs(t / 0.5 - Math.Round(t / 0.5)) < 1e-6 && n < ticks.Length) { ticks[n].Text = Text.Num(t, 1); ticks[n].At = new V3(At(t, 0).X, ticks[n].At.Y, ticks[n].At.Z); n++; }
            }
            for (; n < ticks.Length; n++) ticks[n].Text = "";
            grid.Lines(lines, letter * 0.035);
            axes.Lines(new[] { (bottom, top), (top, top + new V3(-a, -a * 1.3, 0)), (top, top + new V3(a, -a * 1.3, 0)), (start, tip), (tip, tip + new V3(-a * 1.3, a, 0)), (tip, tip + new V3(-a * 1.3, -a, 0)) }, letter * 0.055);
            zero.At = new V3(left - letter * 0.6, start.Y, zero.At.Z);
        }

        IEnumerable<(V3, V3)> Path(Func<double, double> f, double from, double to, int n)
        { for (int i = 0; i < n; i++) { double a = from + (to - from) * i / n, b = from + (to - from) * (i + 1) / n; double u = f(a), v = f(b); if (Math.Max(u, v) < min || Math.Min(u, v) > max) continue; yield return (At(a, u), At(b, v)); } }

        public void Curve(Func<double, double> f, double to, bool straight) { curve.Visible = to > 0.01; if (curve.Visible) curve.Lines(Path(f, 0, to, straight ? 1 : 30), letter * 0.11); }
        /// <summary>The learner's graph, as dashes in front of the real one.</summary>
        public void Mine(Func<double, double> f, double to) { mine.Visible = f != null; if (f != null) mine.Lines(Path(f, 0, to, 33).Where((_, i) => i % 2 == 0).Select(p => (p.Item1 + new V3(0, 0, -0.06), p.Item2 + new V3(0, 0, -0.06))), letter * 0.13); }
        public void Ghost(Func<double, double> f, double to, bool straight) { ghost.Visible = f != null; if (f != null) ghost.Lines(Path(f, 0, to, straight ? 1 : 30), letter * 0.07); }

        /// <summary>A straight line that touches the graph at one moment.</summary>
        public void Tangent(bool visible, double t = 0, double value = 0, double gradient = 0)
        {
            tangent.Visible = visible; if (!visible) return;
            double k = tMax * 0.17, a = Math.Max(0, t - k), b = Math.Min(tMax, t + k);
            // Stay on the board, or the line would bend at its edge.
            if (Math.Abs(gradient) > 1e-9) { double p = t + (min - value) / gradient, q = t + (max - value) / gradient; a = Math.Max(a, Math.Min(p, q)); b = Math.Min(b, Math.Max(p, q)); }
            var up = new V3(0, 0, -0.08); tangent.Lines(new[] { (At(a, value + gradient * (a - t)) + up, At(b, value + gradient * (b - t)) + up) }, letter * 0.08);
        }

        /// <summary>Colours the area between a straight graph and the time axis: blue above it and red below it.</summary>
        public void Area(bool visible, Func<double, double> f = null, double to = 0)
        {
            plus.Visible = minus.Visible = visible && to > 1e-6; if (!plus.Visible) return;
            double u = f(0), v = f(to), cross = u * v < 0 ? to * u / (u - v) : double.NaN; var up = new List<V3>(); var down = new List<V3>();
            void Piece(double a, double b) { var into = f((a + b) / 2) >= 0 ? up : down; into.AddRange(new[] { At(a, 0), At(a, f(a)), At(b, f(b)), At(b, 0) }.Select(p => p + new V3(0, 0, 0.05))); }
            if (double.IsNaN(cross)) Piece(0, to); else { Piece(0, cross); Piece(cross, to); }
            foreach (var (s, p) in new[] { (plus, up), (minus, down) }) { s.Visible = p.Count > 0; if (p.Count > 0) s.Set(p, new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }); }
        }

        /// <summary>The dot at one moment, with an upright line through the board.</summary>
        public void Dot(bool visible, double t, double value, bool line)
        {
            dot.Visible = visible; dot.At = At(t, value) + new V3(0, 0, -0.12); now.Visible = visible && line;
            if (now.Visible) { if (now.Points.Length == 0) now.Lines(new[] { (V3.Zero, V3.Up) }, letter * 0.03); now.At = At(t, min) + new V3(0, 0, 0.02); now.Scale = new V3(1, At(t, max).Y - At(t, min).Y, 1); }
        }

        public void Words(string name, string side, string sideColour = "BE185D")
        {
            title.Text = name; title.At = new V3(edge.a + letter * 0.5 + Wide(name) / 2, title.At.Y, title.At.Z);
            note.Text = side; note.Colour = sideColour; note.At = new V3(edge.b - letter * 0.45 - Wide(side) / 2, note.At.Y, note.At.Z);
        }

        /// <summary>The values where the graph starts and ends.</summary>
        public void Ends(string start, double startValue, string end, double t, double endValue)
        {
            first.Text = start; first.At = new V3(left - letter * 0.35 - Wide(start) / 2, At(0, startValue).Y, first.At.Z); zero.Visible = start == "" || Math.Abs(At(0, startValue).Y - At(0, 0).Y) > letter * 0.8;
            last.Text = end; var p = At(t, endValue); last.At = new V3(p.X + letter * 0.45 + Wide(end) / 2, p.Y, last.At.Z);
        }
    }

    /// <summary>A small bar chart on a board. Bars above the line are positive and bars below it are negative.</summary>
    class AtpMotionBars
    {
        readonly Shape board, line; readonly Shape[] bars; readonly Sign[] names, numbers; readonly Sign title;
        readonly double x, y, z, step, high, text; readonly string unit; readonly int places;

        /// <summary>x and y are where the zero line starts. High is the longest bar, up or down.</summary>
        public AtpMotionBars(Scene scene, string heading, double x, double y, double z, double width, double high, double text, string unit, int places, params (string name, string colour)[] bar)
        {
            this.x = x; this.y = y; this.z = z; this.high = high; this.text = text; this.unit = unit; this.places = places; step = width / bar.Length;
            double top = high + text * 3.2, bottom = high + text * 1.4;
            board = scene.Shape("FFFFFF", 0.96, true).Panel(width + text, top + bottom); board.At = new V3(x + width / 2, y + (top - bottom) / 2, z + 0.12);
            bars = new Shape[bar.Length]; names = new Sign[bar.Length]; numbers = new Sign[bar.Length];
            for (int i = 0; i < bar.Length; i++)
            {
                double middle = x + step * (i + 0.5); bars[i] = EnergyChart.Box(scene.Shape(bar[i].colour, 1, true)); bars[i].At = new V3(middle, y, z);
                names[i] = Write(scene, bar[i].name, middle, bar[i].colour); numbers[i] = Write(scene, "", middle, "0F172A");
            }
            line = EnergyChart.Box(scene.Shape("0F172A", 1, true)); line.At = new V3(x + width / 2, y - text * 0.04, z); line.Scale = new V3(width, text * 0.08, 0.1);
            title = Write(scene, heading, x + width / 2, "0F172A"); title.At = new V3(title.At.X, y + high + text * 2.4, z - 0.1);
        }
        Sign Write(Scene scene, string words, double at, string colour) { var s = scene.Label(words, at, y, z - 0.12, text, colour); s.Floats = false; return s; }

        /// <summary>Most is the value that gives the longest bar.</summary>
        public void Show(bool visible, double most, params double[] values)
        {
            board.Visible = line.Visible = title.Visible = visible;
            for (int i = 0; i < bars.Length; i++)
            {
                double v = values[i], h = Math.Max(-1, Math.Min(1, v / most)) * high; bool up = h >= 0;
                bars[i].Visible = visible && Math.Abs(h) > 0.004; names[i].Visible = numbers[i].Visible = visible;
                bars[i].Scale = new V3(step * 0.5, Math.Max(0.004, Math.Abs(h)), 0.12); bars[i].At = new V3(bars[i].At.X, y + Math.Min(0, h), z);
                // The name stands on the other side of the line, and the number at the end of the bar.
                names[i].At = new V3(names[i].At.X, y + (up ? -0.75 : 0.75) * text, names[i].At.Z);
                numbers[i].Text = Text.Num(Math.Abs(v) < 0.5 * Math.Pow(10, -places) ? 0 : v, places) + unit; numbers[i].At = new V3(numbers[i].At.X, y + h + (up ? 0.75 : -0.75) * text, numbers[i].At.Z);
            }
        }
    }
}
