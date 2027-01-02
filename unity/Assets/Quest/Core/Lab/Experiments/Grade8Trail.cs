using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// What the Grade 8 activities share: a short trail of choices about the scene. Each step asks one thing, a wrong choice gets its own
    /// help, and a right one writes its line. The activity adds the steps of each round and shows in the scene what the line says.
    /// </summary>
    public class Grade8Trail
    {
        public class Move { public string Ask = "", Line = ""; public string[] Options; public int Right; public string[] Help; public Action Then; }

        readonly Experiment owner; readonly Random random; readonly Action next;
        public readonly List<Move> Moves = new List<Move>();
        public readonly LabChoice Pick; public readonly LabButton Check, Next;
        public int Done { get; private set; }
        public int Wrong { get; private set; }
        public int Solved { get; private set; }
        /// <summary>What the message says when the round is finished.</summary>
        public Func<string> Ending = () => "";
        public bool Finished => Moves.Count > 0 && Done == Moves.Count;
        /// <summary>The lines written so far.</summary>
        public IEnumerable<string> Lines => Moves.Take(Done).Select(m => m.Line);

        public Grade8Trail(Experiment owner, Random random, Func<bool> on, string nextLabel, Action next)
        {
            this.owner = owner; this.random = random; this.next = next;
            Pick = new LabChoice { Id = "pick", Label = "Your choice", Options = new[] { "", " " }, Visible = () => on() && !Finished };
            Check = new LabButton { Id = "check", Label = "Check my choice", Press = Press, Main = true, Visible = () => on() && !Finished };
            Next = new LabButton { Id = "new", Label = nextLabel, Press = () => this.next(), Main = true, Visible = () => on() && Finished };
            owner.Controls.Add(Pick); owner.Controls.Add(Check); owner.Controls.Add(Next);
        }

        /// <summary>Empties the trail. Add the steps, then call Start.</summary>
        public void Clear() { Moves.Clear(); Done = Wrong = 0; }

        /// <summary>A step with the right choice first. The choices are shown in another order each time.</summary>
        public Move Add(string ask, string line, string right, params (string text, string help)[] others)
        {
            var all = new[] { (text: right, help: "") }.Concat(others).ToArray(); var order = Enumerable.Range(0, all.Length).OrderBy(_ => random.Next()).ToArray();
            var m = new Move { Ask = ask, Line = line, Options = order.Select(i => all[i].text).ToArray(), Help = order.Select(i => all[i].help).ToArray(), Right = Array.IndexOf(order, 0) };
            Moves.Add(m); return m;
        }

        /// <summary>A step whose choices have a natural order, such as increases, decreases and stays the same. All the wrong ones get the same help.</summary>
        public Move AddOrder(string ask, string line, string[] options, int right, string help)
        {
            var m = new Move { Ask = ask, Line = line, Options = options, Right = right, Help = options.Select((_, i) => i == right ? "" : help).ToArray() };
            Moves.Add(m); return m;
        }

        public void Start(string intro = "") { Show(); owner.Message = (intro + " " + Moves[0].Ask).Trim(); }
        void Show() { Pick.Options = Moves[Done].Options; Pick.Index = 0; }

        void Press()
        {
            if (Finished || Moves.Count == 0) return;
            var m = Moves[Done];
            if (Pick.Index != m.Right) { Wrong++; owner.Message = "Not yet. " + m.Help[Pick.Index]; return; }
            Done++; m.Then?.Invoke();
            if (!Finished) { Show(); owner.Message = $"Right: {m.Line} {Moves[Done].Ask}"; return; }
            Solved++; owner.Message = ($"Right: {m.Line} " + Ending()).Trim();
        }
    }

    /// <summary>Line drawings on a board, in the plane of the board: symbols, rays and outlines. Each one is a single surface.</summary>
    class Grade8Ink
    {
        readonly AtpForcesBoard board; readonly Scene scene;
        public Grade8Ink(Scene scene, AtpForcesBoard board) { this.scene = scene; this.board = board; }

        /// <summary>A new drawing. Front is how far before the board it lies: a larger one covers a smaller one.</summary>
        public Shape New(string colour, double front = 0.03) { var s = scene.Shape(colour, 1, true); s.At = board.At(0, 0, front); return s; }
        public static (V3, V3) Seg(double x0, double y0, double x1, double y1) => (new V3(x0, y0, 0), new V3(x1, y1, 0));
        public static Shape Draw(Shape s, IEnumerable<(V3, V3)> lines, double width = 0.07) => s.Strips(lines, width, new V3(0, 0, 1));

        /// <summary>A circle of short lines. The ends overlap a little, so that no gap shows.</summary>
        public static IEnumerable<(V3, V3)> Ring(double x, double y, double r, int sides = 28)
        {
            for (int i = 0; i < sides; i++)
            {
                double a = 2 * Math.PI * (i - 0.06) / sides, b = 2 * Math.PI * (i + 1.06) / sides;
                yield return (new V3(x + r * Math.Cos(a), y + r * Math.Sin(a), 0), new V3(x + r * Math.Cos(b), y + r * Math.Sin(b), 0));
            }
        }
        public static IEnumerable<(V3, V3)> Box(double x0, double y0, double x1, double y1)
        { yield return Seg(x0, y0, x1, y0); yield return Seg(x1, y0, x1, y1); yield return Seg(x1, y1, x0, y1); yield return Seg(x0, y1, x0, y0); }
        /// <summary>The head of an arrow that points from a to b, with its tip at b.</summary>
        public static IEnumerable<(V3, V3)> Head(V3 a, V3 b, double size = 0.3)
        {
            V3 d = (b - a).Unit, n = new V3(-d.Y, d.X, 0);
            yield return (b, b - d * size + n * (size * 0.55)); yield return (b, b - d * size - n * (size * 0.55));
        }
        /// <summary>A filled disc.</summary>
        public Shape Disc(string colour, double r, double x, double y, double front = 0.025) 
        {
            var p = new List<V3> { V3.Zero }; var tri = new List<int>(); const int n = 28;
            for (int k = 0; k < n; k++) { double a = -2 * Math.PI * k / n; p.Add(new V3(Math.Cos(a) * r, Math.Sin(a) * r, 0)); tri.AddRange(new[] { 0, 1 + k, 1 + (k + 1) % n }); }
            var s = New(colour, front).Set(p, tri); s.At = board.At(x, y, front); return s;
        }
        public static IEnumerable<(V3, V3)> Dashes(double x0, double y0, double x1, double y1, double dash = 0.18)
        {
            V3 a = new V3(x0, y0, 0), b = new V3(x1, y1, 0); double l = (b - a).Length; var d = (b - a).Unit;
            for (double s = 0; s < l; s += 2 * dash) yield return (a + d * s, a + d * Math.Min(l, s + dash));
        }
    }
}
