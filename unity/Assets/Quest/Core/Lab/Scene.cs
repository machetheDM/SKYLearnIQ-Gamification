using System;
using System.Collections.Generic;

namespace Quest.Lab
{
    /// <summary>Changes to one named part of a model, compared with how Blender made it.</summary>
    public class Part
    {
        public V3 Move, Turn, Scale = V3.One;       // metres/10, degrees, and stretch, all about the part's own origin
        public bool Visible = true;
        public string Colour;                       // RRGGBB, or null for the model's own colour
        public double Glow;                         // 0 to 1
    }

    /// <summary>What a vessel holds.</summary>
    public class Liquid
    {
        public double Volume;                       // cm³
        public string Colour = "D6ECF5";
        public double Alpha = 0.55;
        public double Glow;
    }

    /// <summary>One piece of apparatus on the bench.</summary>
    public class Prop
    {
        public readonly string Id;
        public readonly Model Model;
        public V3 At, Turn;
        public double Scale = 1;
        public bool Visible = true;
        /// <summary>The id of the control that a tap on this prop works. Leave it empty if a tap does nothing.</summary>
        public string Tap = "";
        public readonly Liquid Liquid;
        readonly Dictionary<string, Part> parts = new Dictionary<string, Part>();

        internal Prop(string id, Model model, V3 at) { Id = id; Model = model; At = at; if (model.IsVessel) Liquid = new Liquid(); }

        public IReadOnlyDictionary<string, Part> Parts => parts;
        public Part this[string part]
        {
            get
            {
                if (parts.TryGetValue(part, out var p)) return p;
                if (Array.IndexOf(Model.Parts, part) < 0) throw new ArgumentException($"{Model.Name} has no part {part}. It has {string.Join(", ", Model.Parts)}.");
                return parts[part] = new Part();
            }
        }

        /// <summary>Where one of the model's named points is on the bench now.</summary>
        public V3 Anchor(string name)
        {
            if (!Model.Anchors.TryGetValue(name, out var a)) throw new ArgumentException($"{Model.Name} has no anchor {name}. It has {string.Join(", ", Model.Anchors.Keys)}.");
            return Place(a);
        }

        /// <summary>Turns a point in the model's own space into a point on the bench.</summary>
        public V3 Place(V3 local) => At + (local * Scale).Turned(Turn);

        /// <summary>The height of the liquid surface on the bench.</summary>
        public V3 Surface => Place(new V3(0, Model.LevelFor(Liquid.Volume), 0));
    }

    /// <summary>A small round speck: a bubble, drop, spark, smoke puff or electron.</summary>
    public struct Dot
    {
        public V3 At;
        public double Size, Alpha;
        public string Colour;
        public bool Bright;
    }

    /// <summary>Text in the scene, such as a meter's display or a label.</summary>
    public class Sign
    {
        public string Id = "", Text = "", Colour = "0F172A";
        public V3 At;
        public double Size = 0.2;                   // height of the letters
        /// <summary>True to always face the camera. Meter displays should be false.</summary>
        public bool Floats;
        public bool Visible = true;
        public Prop Parent;                         // At is then in the prop's own space
        /// <summary>Set this to give the letters a size on the screen, on any phone, in place of a size in the scene.</summary>
        public double Pixels;
        /// <summary>False draws the letters without a card behind them, with a light edge. For the numbers on an axis.</summary>
        public bool Card = true;
        // The text may have mathematics between ` signs.
        public double Wide => (Notation.Has(Text) ? Notation.Line(Text, true).Width : Widths.Of(Text, true)) * Size;
    }

    /// <summary>A round grip in the scene that the learner drags with a finger.</summary>
    public class Handle
    {
        public string Id = "", Name = "";
        public V3 At;
        /// <summary>It moves in the flat surface that faces this way: (0, 0, −1) faces the viewer, and (0, 1, 0) is the ground.</summary>
        public V3 Face = new V3(0, 0, -1);
        /// <summary>The finger is here now. Snap it, and set At and everything that follows from it.</summary>
        public Action<V3> Moved = _ => { };
        public Func<bool> Enabled = () => true;
        public bool Visible = true;
        public string Colour = "DC2626";
        /// <summary>How large it is on the screen.</summary>
        public double Pixels = 9;
        internal Shape Ball, Halo;
    }

    /// <summary>A source of dots. Change it at any time; set Rate to 0 to stop it.</summary>
    public class Emitter
    {
        public V3 At, Speed;                        // units per second
        public double Rate, Life = 1, Size = 0.03, Grow, Spread, Wander, Gravity, Alpha = 0.8;
        public double Ceiling = double.PositiveInfinity;    // dots vanish above this height, such as a liquid surface
        public double Floor = double.NegativeInfinity;      // dots stop at this height
        public string Colour = "FFFFFF";
        public bool Bright;

        class Speck { public V3 At, Speed; public double Age, Size; public string Colour; }
        readonly List<Speck> specks = new List<Speck>();
        double due;

        internal void Step(double dt, Random random, List<Dot> dots)
        {
            due = Math.Min(due + Rate * dt, 40);
            double Swing() => random.NextDouble() * 2 - 1;
            while (due >= 1 && specks.Count < 200)
            {
                due--;
                specks.Add(new Speck { At = At + new V3(Swing(), 0, Swing()) * Spread, Speed = Speed + new V3(Swing(), 0, Swing()) * Wander, Size = Size * (0.7 + random.NextDouble() * 0.6), Colour = Colour });
            }
            specks.RemoveAll(s => (s.Age += dt) > Life || s.At.Y > Ceiling);
            foreach (var s in specks)
            {
                s.Speed = s.Speed - V3.Up * (Gravity * dt);
                s.At = s.At + s.Speed * dt;
                if (s.At.Y < Floor) { s.At = new V3(s.At.X, Floor, s.At.Z); s.Speed = V3.Zero; }
                dots.Add(new Dot { At = s.At, Size = s.Size + Grow * s.Age, Alpha = Alpha * Math.Min(1, (Life - s.Age) / (Life * 0.3)), Colour = s.Colour, Bright = Bright });
            }
        }

        public void Clear() { specks.Clear(); due = 0; }
    }

    /// <summary>Everything the learner sees in 3D. The game draws it and decides nothing itself.</summary>
    public class Scene
    {
        public readonly List<Prop> Props = new List<Prop>();
        public readonly List<Shape> Shapes = new List<Shape>();
        public readonly List<Sign> Signs = new List<Sign>();
        public readonly List<Emitter> Emitters = new List<Emitter>();
        /// <summary>Dots you place yourself. Fill this in Tick; it is not cleared for you.</summary>
        public readonly List<Dot> Dots = new List<Dot>();
        /// <summary>Dots to draw this frame: yours and the emitters'.</summary>
        public readonly List<Dot> AllDots = new List<Dot>();

        /// <summary>The model behind the experiment, or empty for none.</summary>
        public string Room = "Bench";
        // The camera looks at Target. Yaw 0 is from the front, and a positive pitch looks down. The learner can orbit and zoom from here.
        public V3 Target = new V3(0, 1.2, 0);
        public double Distance = 9, Yaw = 12, Pitch = 14;

        // ---- the screen. The game says how large it is, so that letters and grips can stay large enough on a small phone.
        public double ScreenWide { get; private set; } = 680;
        public double ScreenHigh { get; private set; } = 584;
        public void View(double wide, double high) { if (wide > 1 && high > 1) { ScreenWide = wide; ScreenHigh = high; } }
        /// <summary>The same as both screens use: an upright phone sees less to the sides, so the camera steps back.</summary>
        double Back => Distance * Math.Max(1, 1.25 * ScreenHigh / ScreenWide);
        /// <summary>The size in the scene of one point on the screen, at the place that the camera looks at.</summary>
        public double Pixel => 2 * Back * Math.Tan(16 * Math.PI / 180) / ScreenHigh;
        /// <summary>How far the camera sees to the left and right of Target, and above and below it, when it faces a flat plane.</summary>
        public double SeenWide => ScreenWide * Pixel / 2;
        public double SeenHigh => ScreenHigh * Pixel / 2;
        /// <summary>The learner can turn the view this far up and down. A mathematical plane may be seen straight on: 0 to 90.</summary>
        public double LowPitch = 2, HighPitch = 80;

        internal readonly List<Plane> Planes = new List<Plane>();
        public readonly List<Handle> Handles = new List<Handle>();
        public Handle Handle(string id, string name, V3 at, Action<V3> moved, string colour = "DC2626")
        {
            var h = new Handle { Id = id, Name = name, At = at, Moved = moved, Colour = colour };
            h.Halo = Shape(colour, 0.28, true).Ball(1, 16); h.Ball = Shape(colour, 1, true).Ball(1, 16);
            Handles.Add(h); return h;
        }

        /// <summary>What the finger touches: "drag handle", "tap control" or "". Reach is how far beside it a touch still counts, for each unit of distance.</summary>
        public string Pick(V3 eye, V3 way, double reach)
        {
            way = way.Unit; string found = ""; double best = reach;
            foreach (var h in Handles)
            {
                if (!h.Visible || !h.Enabled()) continue;
                double along = V3.Dot(h.At - eye, way); if (along <= 0) continue;
                double off = (h.At - eye - way * along).Length / along; if (off < best) { best = off; found = "drag " + h.Id; }
            }
            if (found != "") return found;
            double near = double.PositiveInfinity;
            foreach (var s in Shapes) { if (s.Tap == "" || !s.Visible) continue; double d = s.Meets(eye, way); if (d < near) { near = d; found = "tap " + s.Tap; } }
            return found;
        }

        /// <summary>Moves a grip to where the finger points now.</summary>
        public void Drag(string id, V3 eye, V3 way)
        {
            var h = Handles.Find(x => x.Id == id); if (h == null || !h.Visible || !h.Enabled()) return;
            double down = V3.Dot(way, h.Face); if (Math.Abs(down) < 1e-6) return;
            double t = V3.Dot(h.At - eye, h.Face) / down; if (t > 0) h.Moved(eye + way * t);
        }

        readonly Random random = new Random(5);
        readonly Dictionary<Prop, (Shape shape, double volume)> liquids = new Dictionary<Prop, (Shape, double)>();

        public Prop Add(string model, double x = 0, double y = 0, double z = 0, double turn = 0, string id = null)
        {
            var p = new Prop(id ?? model + (Props.Count + 1), Kit.Get(model), new V3(x, y, z)) { Turn = new V3(0, turn, 0) };
            Props.Add(p);
            return p;
        }

        public Shape Shape(string colour, double alpha = 1, bool bright = false)
        {
            var s = new Shape { Id = "s" + (Shapes.Count + 1), Colour = colour, Alpha = alpha, Bright = bright };
            Shapes.Add(s);
            return s;
        }

        public Shape Cable(V3 from, V3 to, string colour = "DC2626", double slack = 0.25) => Shape(colour).Cable(from, to, slack);

        /// <summary>Text that floats at a point and faces the camera.</summary>
        public Sign Label(string text, double x, double y, double z, double size = 0.18, string colour = "0F172A")
        {
            var s = new Sign { Id = "t" + (Signs.Count + 1), Text = text, At = new V3(x, y, z), Size = size, Colour = colour, Floats = true };
            Signs.Add(s);
            return s;
        }

        /// <summary>Text fixed to a prop, such as the reading on a meter.</summary>
        public Sign Display(Prop prop, string anchor, double size = 0.2, string colour = "111827")
        {
            var s = new Sign { Id = "t" + (Signs.Count + 1), At = prop.Model.Anchors[anchor], Size = size, Colour = colour, Parent = prop };
            Signs.Add(s);
            return s;
        }

        public Emitter Emit(Emitter e) { Emitters.Add(e); return e; }

        public void Look(double x, double y, double z, double distance, double yaw = 12, double pitch = 14)
        { Target = new V3(x, y, z); Distance = distance; Yaw = yaw; Pitch = pitch; }

        internal void Step(double dt)
        {
            foreach (var p in Props) if (p.Liquid != null) Fill(p);
            foreach (var p in Planes) p.Update();
            foreach (var h in Handles)
            {
                h.Ball.At = h.Halo.At = h.At; h.Ball.Visible = h.Visible; h.Halo.Visible = h.Visible && h.Enabled(); h.Ball.Colour = h.Halo.Colour = h.Colour;
                h.Ball.Scale = V3.One * (h.Pixels * Pixel); h.Halo.Scale = V3.One * (h.Pixels * 1.9 * Pixel);
            }
            foreach (var s in Signs) if (s.Pixels > 0) s.Size = s.Pixels * Pixel;
            AllDots.Clear();
            AllDots.AddRange(Dots);
            foreach (var e in Emitters) e.Step(dt, random, AllDots);
        }

        void Fill(Prop p)
        {
            var q = p.Liquid;
            if (!liquids.TryGetValue(p, out var now))
            {
                now = (new Shape { Id = "liquid-" + p.Id, Parent = p }, -1);
                Shapes.Add(now.shape);
            }
            now.shape.Visible = p.Visible && q.Volume > 0.01;
            now.shape.Colour = q.Colour; now.shape.Alpha = q.Alpha; now.shape.Bright = q.Glow > 0.5;
            if (now.shape.Visible && Math.Abs(q.Volume - now.volume) > p.Model.Capacity * 0.0004)
            {
                now.shape.Spin(p.Model.Outline(p.Model.LevelFor(Math.Min(q.Volume, p.Model.Capacity))));
                now.volume = q.Volume;
            }
            liquids[p] = now;
        }
    }
}
