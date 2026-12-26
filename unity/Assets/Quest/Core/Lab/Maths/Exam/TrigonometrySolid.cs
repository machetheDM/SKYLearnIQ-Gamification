using System;
using System.Collections.Generic;
using System.Linq;

namespace Quest.Lab
{
    /// <summary>
    /// A figure in three dimensions for an exam problem: points with letters, flat faces, sides and angles with labels. The learner sees the whole figure, or
    /// looks straight at one face. Then the other faces are gone, and lengths and angles have their real shape. Put the points in At, and call Update in every Pose.
    /// </summary>
    class TrigonometrySolid
    {
        /// <summary>The corners in order, and "vertical", "horizontal" or "sloping".</summary>
        public class Face { public string Corners, Colour, Kind; public double Alpha; internal Shape Fill; internal string Key = ""; public bool Has(string letters) => letters.All(c => Corners.Contains(c)); }
        /// <summary>A side between two letters. Text is what stands at it now. Tick puts a short mark across a side on the ground, for equal sides.</summary>
        public class Side { public string Ends, Colour; public Func<string> Text; public Func<bool> Seen = () => true; public double Pixels = 2.4; public bool Tick; internal TrigonometrySpace.Line Line, Mark; internal TrigonometrySpace.Tag Tag; }
        /// <summary>The angle at the middle letter. Without Seen, it is there when it has a text.</summary>
        public class Corner { public string Letters; public Func<string> Text; public Func<bool> Seen; internal TrigonometrySpace.Arc Arc; internal TrigonometrySpace.Tag Tag; }

        readonly Scene scene; readonly TrigonometrySpace space; readonly Dictionary<char, TrigonometrySpace.Tag> names = new Dictionary<char, TrigonometrySpace.Tag>(); readonly Dictionary<char, Shape> dots = new Dictionary<char, Shape>();
        public readonly Dictionary<char, V3> At = new Dictionary<char, V3>(); public readonly List<Face> Faces = new List<Face>(); readonly List<Side> sides = new List<Side>(); readonly List<Corner> corners = new List<Corner>();
        /// <summary>From where the learner sees the whole figure.</summary>
        public double Yaw = -20, Pitch = 20;
        /// <summary>Letters that are only for a line, and have no dot and no name.</summary>
        public string Hidden = "";

        public TrigonometrySolid(Scene scene, string letters)
        {
            this.scene = scene; space = new TrigonometrySpace(scene); foreach (char c in letters) { At[c] = V3.Zero; dots[c] = scene.Shape(TrigonometryBoard.Ink, 1, true).Ball(1, 12); names[c] = space.Name(c.ToString()); }
        }
        public Face Add(string corners, string colour, string kind, double alpha = 0.14) { var f = new Face { Corners = corners, Colour = colour, Kind = kind, Alpha = alpha, Fill = scene.Shape(colour, alpha, true) }; Faces.Add(f); return f; }
        public Side Join(string ends, string colour, Func<string> text = null) { var s = new Side { Ends = ends, Colour = colour, Text = text ?? (() => ""), Line = space.Edge(colour), Mark = space.Edge(colour), Tag = space.Name("", colour) }; sides.Add(s); return s; }
        public Corner Angle(string letters, string colour, Func<string> text) { var a = new Corner { Letters = letters, Text = text, Arc = space.Angle(colour), Tag = space.Name("", colour) }; a.Tag.On = a.Arc; corners.Add(a); return a; }
        public Corner Square(string letters, string colour) { var a = new Corner { Letters = letters, Text = () => "", Seen = () => true, Arc = space.Angle(colour, true), Tag = space.Name() }; corners.Add(a); return a; }

        public double Length(string ends) => (At[ends[0]] - At[ends[1]]).Length;

        /// <summary>Draws the figure. Alone is the face that the learner looks straight at, or null for the whole figure. With is letters that also belong to that view.</summary>
        public void Update(Face alone, string with = "")
        {
            bool Mine(string letters) => alone == null || letters.All(c => alone.Corners.Contains(c) || with.Contains(c)); V3 Middle(IEnumerable<char> of) { var all = of.Select(c => At[c]).ToArray(); return all.Aggregate(V3.Zero, (a, b) => a + b) * (1.0 / all.Length); }
            V3 middle = Middle(alone == null ? At.Keys.Where(c => !Hidden.Contains(c)) : alone.Corners);
            if (alone != null) { var (yaw, pitch) = TrigonometrySpace.Straight(At[alone.Corners[0]], At[alone.Corners[1]], At[alone.Corners[2]]); space.See((alone.Corners + with).Select(c => At[c]).ToArray(), yaw, pitch, 94, 90, 70); }
            else space.See(At.Values.ToArray(), Yaw, Pitch, 94, 84, 50);
            double px = scene.Pixel;
            foreach (char c in At.Keys) { bool on = !Hidden.Contains(c) && Mine(c.ToString()); dots[c].At = At[c]; dots[c].Scale = V3.One * (4 * px); dots[c].Visible = names[c].Visible = on; names[c].At = At[c]; names[c].From = middle; }
            foreach (var s in sides)
            {
                V3 a = s.Line.A = At[s.Ends[0]], b = s.Line.B = At[s.Ends[1]], mid = (a + b) * 0.5; s.Line.Visible = Mine(s.Ends) && s.Seen(); s.Line.Colour = s.Mark.Colour = s.Colour; s.Line.Pixels = alone == null ? s.Pixels : s.Pixels + 1;
                s.Mark.Visible = s.Tick && s.Line.Visible; if (s.Tick) { var across = V3.Cross(V3.Up, b - a).Unit * (7 * px); s.Mark.A = mid - across; s.Mark.B = mid + across; }
                s.Tag.Text = s.Text(); s.Tag.Visible = s.Line.Visible; s.Tag.At = mid; s.Tag.From = middle;
            }
            foreach (var a in corners)
            {
                a.Arc.A = At[a.Letters[0]]; a.Arc.V = At[a.Letters[1]]; a.Arc.B = At[a.Letters[2]]; string text = a.Text(); a.Arc.Visible = Mine(a.Letters) && (a.Seen == null ? text != "" : a.Seen()); a.Tag.Text = text; a.Tag.Visible = a.Arc.Visible;
            }
            foreach (var f in Faces)
            {
                f.Fill.Visible = alone == null || f == alone; f.Fill.Alpha = f == alone ? Math.Max(0.3, f.Alpha) : f.Alpha; V3 lift = f.Kind == "horizontal" ? V3.Up * 0.02 : V3.Zero; var at = f.Corners.Select(c => At[c] + lift).ToArray();
                string key = string.Join(" ", at.Select(p => $"{p.X:0.####} {p.Y:0.####} {p.Z:0.####}")); if (key == f.Key) continue; f.Key = key; f.Fill.Set(at, Enumerable.Range(1, at.Length - 2).SelectMany(i => new[] { 0, i, i + 1 }));
            }
            space.Update();
        }
    }
}
