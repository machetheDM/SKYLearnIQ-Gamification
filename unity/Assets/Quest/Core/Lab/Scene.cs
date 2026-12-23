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
