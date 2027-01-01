using System;
using System.Collections.Generic;
using System.Linq;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>A figure of points, lines and angles on a EuclidBoard. An angle has a name of three letters, such as APQ with its corner at P.</summary>
    public class G8Figure
    {
        public readonly EuclidBoard Board; readonly Dictionary<string, EuclidPin> pins = new Dictionary<string, EuclidPin>(); readonly Dictionary<string, EuclidAngle> angles = new Dictionary<string, EuclidAngle>();
        public G8Figure(Scene scene, double x0, double x1, double y0, double y1, V3 origin = default, bool ground = false) { Board = new EuclidBoard(scene, x0, x1, y0, y1, 1, origin, ground); }
        public EuclidPin this[char c] => pins[c.ToString()];
        public G8Figure Pin(string name, double x, double y, double? side = null) { if (!pins.TryGetValue(name, out var p)) pins[name] = p = Board.Pin(name, x, y); p.To(x, y); p.Side = side; p.Spot.Pixels = 3.5; return this; }
        /// <summary>A line through the named points. It goes on past its ends by so much.</summary>
        public EuclidBand Line(string names, double past = 0, string colour = EuclidBoard.Ink) { var b = Board.Band(colour, names.Select(c => this[c]).ToArray()); b.Before = b.After = past; b.Line.Pixels = 3.5; return b; }
        /// <summary>The angle with the name of three letters. Text says what stands in it.</summary>
        public EuclidAngle Angle(string name, string colour, Func<string> text) { var a = Board.Angle(this[name[0]], this[name[1]], this[name[2]], colour, text); a.Square = false; a.Reach = 24; angles[name] = a; return a; }
        public EuclidAngle Of(string name) => angles[name];
        /// <summary>The name as in the papers, with a hat over the corner.</summary>
        public static string Hat(string name) => name.Length == 1 ? $"hat({name})" : $"{name[0]} hat({name[1]}) {name[2]}";
        /// <summary>The true size in the figure, for a question and for its test.</summary>
        public double Size(string name) => EuclidBoard.Angle(this[name[0]].At, this[name[1]].At, this[name[2]].At);
        /// <summary>Hides or shows the whole figure, with its marks.</summary>
        public void Show(bool on) { foreach (var m in marks) m.Visible = on; foreach (var b in Board.Bands) b.Visible = on; foreach (var a in Board.Angles) a.Visible = on; foreach (var p in Board.Pins) { p.Visible = on; p.Spot.Visible = on; if (p.Spot.Name != null) p.Spot.Name.Visible = on; } Board.Fill = on; }
        readonly List<EuclidMark> marks = new List<EuclidMark>();
        /// <summary>Arrows on parallel lines.</summary>
        public EuclidMark Arrows(string line, int count = 1, double at = 0.5) { var m = Board.Parallel(this[line[0]], this[line[1]], count); m.At = at; marks.Add(m); return m; }
        /// <summary>Strokes on sides of the same length.</summary>
        public EuclidMark Strokes(string line, int count = 1) { var m = Board.Equal(this[line[0]], this[line[1]], count); marks.Add(m); return m; }
        public void Update() => Board.Update();
        /// <summary>Where a line from a point at height h, which makes this angle with the horizontal, reaches the ground.</summary>
        public static double Cot(double degrees) => 1 / Math.Tan(degrees * Math.PI / 180);
    }

    /// <summary>What can be found next in a figure: this angle, with this reason, once the other angles are known.</summary>
    public class G8Clue
    {
        public string Angle, Reason; public int Size; public string[] Needs;
        public G8Clue(string angle, int size, string reason, params string[] needs) { Angle = angle; Size = size; Reason = reason; Needs = needs; }
    }
}
