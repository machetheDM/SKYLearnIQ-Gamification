using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>Letters in a piece of laid-out mathematics. All sizes are in letter heights (em), and y is up from the line of writing.</summary>
    public struct MathRun { public string Text, Colour; public double X, Y, Size, Width; public bool Italic; }

    /// <summary>A line made of straight parts: the bar of a fraction, the sign of a root, a tall bracket or a hat.</summary>
    public struct MathStroke { public (double x, double y)[] Points; public double Thick; public string Colour; }

    /// <summary>A piece of mathematics with every letter and line in its place. Each screen only paints it.</summary>
    public class MathBox
    {
        public double Width, Up, Down;          // Up and Down are how far it reaches above and below the line of writing
        public readonly List<MathRun> Runs = new List<MathRun>();
        public readonly List<MathStroke> Strokes = new List<MathStroke>();

        public MathBox Put(MathBox b, double x, double y)
        {
            foreach (var r in b.Runs) { var q = r; q.X += x; q.Y += y; Runs.Add(q); }
            foreach (var s in b.Strokes) { var q = s; q.Points = s.Points.Select(p => (p.x + x, p.y + y)).ToArray(); Strokes.Add(q); }
            Width = Math.Max(Width, x + b.Width); Up = Math.Max(Up, b.Up + y); Down = Math.Max(Down, b.Down - y);
            return this;
        }

        public MathBox Line(double thick, params (double x, double y)[] points)
        {
            Strokes.Add(new MathStroke { Points = points, Thick = thick });
            foreach (var (_, y) in points) { Up = Math.Max(Up, y + thick / 2); Down = Math.Max(Down, thick / 2 - y); }
            return this;
        }

        /// <summary>Letters are drawn this far below the top of their own line: the height above the line of writing in the fonts.</summary>
        public const double Ascent = 1.0, LineHeight = 1.2;

        internal static MathBox Letters(string text, double size, bool italic, bool heavy)
        {
            var b = new MathBox { Width = Widths.Of(text, heavy) * size, Up = 0.72 * size, Down = 0.02 * size };
            if (italic) b.Width += (text == "f" ? 0.1 : 0.04) * size;       // a leaning letter needs a little more room on its right
            if (text.Any(c => "gjpqy;,βγφρ⊥Q()[]{}".IndexOf(c) >= 0)) b.Down = 0.2 * size;
            if (text.Any(c => "()[]{}".IndexOf(c) >= 0)) b.Up = 0.78 * size;
            b.Runs.Add(new MathRun { Text = text, Size = size, Width = Widths.Of(text, heavy) * size, Italic = italic });
            return b;
        }
    }
}
