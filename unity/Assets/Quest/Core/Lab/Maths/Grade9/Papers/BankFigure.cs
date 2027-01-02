using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>A picture of a question of the bank, on its own board. One picture of a section shows at a time.</summary>
    class BankFigure
    {
        const string Dark = EuclidBoard.Ink; readonly EuclidBoard board; readonly List<Action<bool>> parts = new List<Action<bool>>(); bool axes, shown = true;
        public readonly Plane Plane; internal EuclidBoard Board => board; internal readonly List<Outline> Lines = new List<Outline>();
        /// <summary>The number that the questions call it by.</summary>
        public readonly int Number;

        public BankFigure(Scene scene, int number)
        {
            Number = number; board = new EuclidBoard(scene, -6.5, 6.5, -4, 4, 0.62, new V3(0, 3.1, 0)) { Top = 64, Bottom = 60, Side = 20 }; Plane = board.Plane; Plane.Board = "FFFFFF"; Plane.BoardAlpha = 0.96;
        }

        /// <summary>Shows it or hides it. The camera follows the picture that is shown.</summary>
        public void Show(bool on)
        {
            if (shown != on) { shown = on; board.Fill = on; Plane.Board = on ? "FFFFFF" : null; Plane.Axes = Plane.Grid = on && axes; foreach (var p in parts) p(on); }
            board.Update();
        }
        T Keep<T>(T thing, Action<T, bool> see) { parts.Add(on => see(thing, on)); return thing; }

        // ---- graphs
        public void Axes() { axes = Plane.Axes = Plane.Grid = Plane.Numbers = true; Plane.StepX = Plane.StepY = 1; }
        void Quarter(double wide, double high, string x, string y) { axes = Plane.Axes = true; Plane.Window(-0.7, wide, -0.7, high); Plane.NameX = x; Plane.NameY = y; }
        public void Long(int m, int c) { var line = Keep(Plane.Line(EuclidBoard.Blue, Enumerable.Range(0, 41).Select(i => -6.5 + 13 * i / 40.0).Where(x => Math.Abs(m * x + c) <= 4).Select(x => (x, m * x + c)).DefaultIfEmpty((0, c)).ToArray()), (l, on) => l.Visible = on); Lines.Add(line); }
        public void Dot(double x, double y, string name = "") => Keep(Plane.Spot(EuclidBoard.Red, x, y, name), (s, on) => s.Visible = on);
        /// <summary>The distance from home against the time, with the letters A, B, C and D. The axes have no numbers.</summary>
        public void Trip(params (double x, double y)[] at)
        {
            Quarter(at.Max(p => p.x) + 1.4, 4.2, "time", "distance from home"); Plane.Numbers = false; Plane.Grid = axes = true; Keep(Plane.Line(EuclidBoard.Blue, at), (l, on) => l.Visible = on);
            for (int i = 0; i < at.Length; i++) { var s = Plane.Spot(EuclidBoard.Blue, at[i].x, at[i].y, "ABCD".Substring(i, 1)); s.Name.Side = i == 0 ? 70 : i == 3 ? 50 : 90; Keep(s, (q, on) => q.Visible = on); }
        }
        public void Scatter(string x, string y, IEnumerable<(double x, double y)> at) { Quarter(11, 7, x, y); Plane.Numbers = false; foreach (var (a, b) in at) Keep(Plane.Spot(EuclidBoard.Blue, a, b), (s, on) => s.Visible = on); }
        /// <summary>Bars with names under them. Each unit of the board is `each` on the axis.</summary>
        public void Bars(string name, int each, params (string name, int value)[] bars)
        {
            Quarter(1 + 2 * bars.Length, bars.Max(b => b.value) / (double)each + 1.2, "", name); Plane.Window(Plane.X0, Plane.X1, -1.1, Plane.Y1); Plane.StepX = 100; Plane.StepY = 1; Plane.Numbers = true; Plane.TextY = v => v < 0 ? "" : Quest.Text.Num(v * each);
            for (int i = 0; i < bars.Length; i++)
            {
                double x = 0.6 + 2 * i, h = bars[i].value / (double)each; var p = Plane.Polygon(EuclidBoard.Blue, EuclidBoard.Blue, (x, 0), (x + 1.2, 0), (x + 1.2, h), (x, h)); p.Alpha = 0.55; Keep(p, (q, on) => q.Visible = on);
                var n = Plane.Name(bars[i].name, x + 0.6, -0.6); n.Middle = true; Keep(n, (q, on) => q.Visible = on);
            }
        }

        // ---- lines and angles
        readonly Dictionary<string, EuclidPin> pins = new Dictionary<string, EuclidPin>();
        public EuclidPin Pin(string name, double x, double y) { var p = board.Pin(name, x, y); pins[name] = p; return Keep(p, (q, on) => q.Visible = on); }
        public void Line(string names) => Keep(board.Band(Dark, names.Select(n => pins[n.ToString()]).ToArray()), (b, on) => b.Visible = on);
        /// <summary>The angle with these three letters, and what stands in it.</summary>
        public void Angle(string names, string text, string colour = EuclidBoard.Blue) { var a = board.Angle(pins[names.Substring(0, 1)], pins[names.Substring(1, 1)], pins[names.Substring(2, 1)], colour, () => text); a.Square = text == ""; Keep(a, (q, on) => q.Visible = on); }
        public void Arrows(string names, double at = 0.5) { var m = board.Parallel(pins[names.Substring(0, 1)], pins[names.Substring(1, 1)]); m.At = at; Keep(m, (q, on) => q.Visible = on); }
        public void Strokes(string names, int count = 1) => Keep(board.Equal(pins[names.Substring(0, 1)], pins[names.Substring(1, 1)], count), (q, on) => q.Visible = on);
        public void Length(string names, string text, bool other = false) { var l = board.Length(pins[names.Substring(0, 1)], pins[names.Substring(1, 1)], () => text); l.Other = other; Keep(l, (q, on) => q.Visible = on); }

        /// <summary>
        /// Two lines AB and CD and a third line EF that cuts them in G and H. EF makes an angle of so many degrees with both. Angles are
        /// named by three letters, such as EGB, AGH or GHD.
        /// </summary>
        public void Streets(double degrees, bool parallel, params (string names, string text, bool asked)[] angles)
        {
            double t = degrees * Math.PI / 180, cot = Math.Cos(t) / Math.Sin(t), y = 1.5; double X(double at) => at * cot;
            Pin("A", -5.6, y); Pin("B", 5.6, y); Pin("C", -5.6, -y); Pin("D", 5.6, -y); Pin("G", X(y), y); Pin("H", X(-y), -y); Pin("E", X(3.5), 3.5); Pin("F", X(-3.5), -3.5);
            Line("AGB"); Line("CHD"); Line("EGHF"); if (parallel) { Arrows("AB", 0.85); Arrows("CD", 0.85); }
            foreach (var (names, text, asked) in angles) Angle(names, text, asked ? EuclidBoard.Red : EuclidBoard.Blue);
        }

        /// <summary>A triangle with the base AB and the angles at A and B. The third corner is C, and D lies on AB produced.</summary>
        public void Triangle(double a, double b, bool produced)
        {
            double ta = Math.Tan(a * Math.PI / 180), tb = Math.Tan(b * Math.PI / 180), x = tb / (ta + tb), high = x * ta;
            double left = Math.Min(0, x), right = Math.Max(1, x), size = Math.Min(8 / (right - left), 6 / high), at = -(left + right) / 2 * size - (produced ? 1 : 0), low = -high * size / 2;
            Pin("A", at, low); Pin("B", at + size, low); Pin("C", at + x * size, low + high * size); Line("AB"); Line("BC"); Line("CA"); if (produced) { Pin("D", at + size + 2.4, low); Line("BD"); }
        }
    }
}
