using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>What the electricity experiments share: leads that end on terminals, moving charge, digital meters and lamps.</summary>
    public abstract class ElectricityBase : Experiment
    {
        public override string Topic => "Electric circuits";
        public override string Subject => "Physics";
        protected const string Red = "DC2626", Black = "1F2937", Blue = "2563EB", Green = "059669", ChargeColour = "FACC15";
        /// <summary>For the Model text of each circuit.</summary>
        protected const string DotsShow = "The yellow dots show conventional current. Real charges are far too small to see and drift much more slowly.";

        // ---- leads
        /// <summary>A terminal, and the way a plug points out of it.</summary>
        protected readonly struct Post
        {
            public readonly V3 At, Out, Side;   // Side is where the lead bends away first, or zero
            public readonly double Floor;       // the height the lead lies at, close to this terminal
            public Post(V3 at, V3 plug, V3 side = default, double floor = 0.035) { At = at; Out = plug; Side = side; Floor = floor; }
            public static implicit operator Post(V3 at) => new Post(at, V3.Up);
        }
        /// <summary>A terminal on the front of a box, such as a power supply.</summary>
        protected static Post Front(Prop p, string anchor) => new Post(p.Anchor(anchor), new V3(0, 0, -1).Turned(p.Turn));

        /// <summary>A meter's terminal. The lead first goes to the side, so that it doesn't cover the display.</summary>
        protected static Post Pin(Dial d, string anchor) => new Post(d.Prop.Anchor(anchor), V3.Up, new V3(d.Prop.Model.Anchors[anchor].X < 0 ? -0.34 : 0.34, -0.04, 0).Turned(d.Prop.Turn));

        protected class Lead { public Shape Shape; public List<V3> Path = new List<V3>(); }

        /// <summary>A lead with a plug at each end. It lies on the bench and passes through the points given.</summary>
        protected Lead Wire(Post a, Post b, string colour, params V3[] via) => Lay(new Lead { Shape = Scene.Shape(colour) }, a, b, via);
        protected Lead Lay(Lead lead, Post a, Post b, params V3[] via)
        {
            const double floor = 0.035;
            V3 pa = a.At + a.Out * 0.2, pb = b.At + b.Out * 0.2;
            V3 Flat(V3 v) => new V3(v.X, 0, v.Z);
            V3 Land(Post p, V3 plug, V3 next)
            {
                var way = Flat(next - plug); way = way.Length < 1e-6 ? new V3(1, 0, 0) : way.Unit;
                var g = plug + (p.Out.Y > 0.5 ? way * (0.2 + 0.18 * plug.Y) : Flat(p.Out) * 0.12);
                return new V3(g.X, p.Floor, g.Z);
            }
            var way = new List<V3> { a.At, pa };
            V3 qa = pa + a.Side, qb = pb + b.Side;
            if (a.Side.Length > 0) way.Add(qa);
            if (via.Length == 0 && Flat(qb - qa).Length < 1.7) way.Add(V3.Lerp(qa, qb, 0.5) + V3.Up * (Math.Abs(qa.Y - qb.Y) < 0.3 && qa.Y < 0.8 ? 0.1 : -0.1));
            else
            {
                var first = via.Length > 0 ? via[0] : qb; var last = via.Length > 0 ? via[via.Length - 1] : qa;
                if (a.Out.Y > 0.5 && a.Side.Length == 0) way.Add(pa + V3.Up * 0.06 + Flat(first - pa).Unit * 0.14);
                way.Add(Land(a, qa, first));
                way.AddRange(via.Select(v => new V3(v.X, Math.Max(floor, v.Y), v.Z)));
                way.Add(Land(b, qb, last));
                if (b.Out.Y > 0.5 && b.Side.Length == 0) way.Add(pb + V3.Up * 0.06 + Flat(last - pb).Unit * 0.14);
            }
            if (b.Side.Length > 0) way.Add(qb);
            way.Add(pb); way.Add(b.At);
            return Draw(lead, way, a, b);
        }

        /// <summary>A lead that hangs in the air from the top of a meter to a terminal. It goes sideways first, so that it doesn't cover the display.</summary>
        protected Lead Drape(Lead lead, Post a, Post b)
        {
            V3 pa = a.At + a.Out * 0.2, pb = b.At + b.Out * 0.2; var way = new List<V3> { a.At, pa };
            // How far out the other end is, seen from the middle of the meter: past this side, below the display, or past the far side.
            double sign = Math.Sign(a.Side.X), across = (pb.X - a.At.X) * sign + 0.26; bool below = sign != 0 && across < 0.6 && across > -0.5;
            if (sign != 0 && across >= -0.5) way.Add(pa += a.Side);
            for (int i = 1; i < 8; i++)
            {
                double t = i / 8.0, side = below ? Math.Pow(t, 4) : 1 - Math.Pow(1 - t, 2.4);
                way.Add(new V3(pa.X + (pb.X - pa.X) * side, pa.Y + (pb.Y - pa.Y) * Math.Pow(t, 1.7) + 0.1 * Math.Sin(Math.PI * t), pa.Z + (pb.Z - pa.Z) * t));
            }
            way.Add(pb); way.Add(b.At);
            return Draw(lead, way, a, b);
        }
        protected Lead Drape(Post a, Post b, string colour) => Drape(new Lead { Shape = Scene.Shape(colour) }, a, b);

        static Lead Draw(Lead lead, List<V3> way, Post a, Post b)
        {
            lead.Path = Bend(way, 0.22);
            Join(lead.Shape, new Shape().Tube(lead.Path, 0.026, 7), new Shape().Tube(new[] { a.At + a.Out * -0.02, a.At + a.Out * 0.17 }, 0.052, 9), new Shape().Tube(new[] { b.At + b.Out * -0.02, b.At + b.Out * 0.17 }, 0.052, 9));
            return lead;
        }

        /// <summary>Rounds the corners of a path.</summary>
        protected static List<V3> Bend(IList<V3> p, double radius, int steps = 4)
        {
            var o = new List<V3> { p[0] };
            for (int i = 1; i + 1 < p.Count; i++)
            {
                double r = Math.Min(radius, Math.Min((p[i] - p[i - 1]).Length, (p[i + 1] - p[i]).Length) / 2);
                if (r < 1e-6) continue;
                V3 q = p[i] + (p[i - 1] - p[i]).Unit * r, s = p[i] + (p[i + 1] - p[i]).Unit * r;
                for (int k = 0; k <= steps; k++) { double t = (double)k / steps; o.Add(V3.Lerp(V3.Lerp(q, p[i], t), V3.Lerp(p[i], s, t), t)); }
            }
            o.Add(p[p.Count - 1]);
            return o;
        }

        /// <summary>Puts several surfaces into one shape, to keep the count low on phones.</summary>
        protected static Shape Join(Shape into, params Shape[] parts)
        {
            var points = new List<V3>(); var tri = new List<int>();
            foreach (var s in parts)
            {
                int n = points.Count;
                for (int i = 0; i < s.Points.Length; i += 3) points.Add(new V3(s.Points[i], s.Points[i + 1], s.Points[i + 2]));
                tri.AddRange(s.Triangles.Select(t => t + n));
            }
            return into.Set(points, tri);
        }

        /// <summary>The cross product in the real, right-handed world. The bench's z points away from the viewer, so the order is swapped.</summary>
        protected static V3 Cross(V3 a, V3 b) => V3.Cross(b, a);

        // ---- moving charge
        /// <summary>A path that charge follows. Conventional current is positive from the start to the end.</summary>
        protected class Flow
        {
            List<V3> path = new List<V3>(); double[] along = { 0 }; internal double Phase;
            public Flow Set(params IEnumerable<V3>[] pieces)
            {
                path = pieces.SelectMany(p => p).ToList(); along = new double[path.Count];
                for (int i = 1; i < path.Count; i++) along[i] = along[i - 1] + (path[i] - path[i - 1]).Length;
                return this;
            }
            public double Length => along[along.Length - 1];
            public V3 At(double s)
            {
                int i = Array.BinarySearch(along, s); if (i < 0) i = ~i;
                i = Math.Min(Math.Max(i, 1), path.Count - 1);
                return V3.Lerp(path[i - 1], path[i], (s - along[i - 1]) / Math.Max(1e-9, along[i] - along[i - 1]));
            }
        }
        /// <summary>Moves the dots on a path at a speed in units per second, and shows them.</summary>
        protected void Move(Flow f, double speed, double dt, double gap = 0.45, double size = 0.05, string colour = ChargeColour)
        {
            f.Phase = ((f.Phase + speed * dt) % gap + gap) % gap;
            for (double s = f.Phase; s < f.Length; s += gap) Scene.Dots.Add(new Dot { At = f.At(s), Size = size, Alpha = 1, Colour = colour, Bright = true });
        }
        protected static IEnumerable<V3> Back(IEnumerable<V3> path) => path.Reverse();
        /// <summary>The way through a two-terminal component. The points between are in the component's own space.</summary>
        protected static List<V3> Through(Prop p, string from, string to, params V3[] between)
        { var o = new List<V3> { p.Anchor(from) }; o.AddRange(between.Select(p.Place)); o.Add(p.Anchor(to)); return o; }
        protected static List<V3> ThroughLamp(Prop p) => Through(p, "A", "B", new V3(-0.1, 0.12, 0), new V3(-0.05, 0.62, 0), new V3(0.05, 0.62, 0), new V3(0.1, 0.12, 0));
        protected static List<V3> ThroughMeter(Prop p) => Through(p, "Plus", "Minus", new V3(-0.26, 1.2, 0), new V3(0.26, 1.2, 0));

        // ---- instruments
        protected class Dial { public Prop Prop; public Sign Sign; public Func<double> Value; public double Noise, Shown; public int Places; public string Unit; }
        readonly List<Dial> dials = new List<Dial>(); double refresh;

        /// <summary>A digital meter. Ammeters are yellow and voltmeters are blue. Shown is the value on its display, and is what a learner writes down.</summary>
        protected Dial Meter(string unit, double x, double z, Func<double> value, double noise = 0.01, int places = 2)
        {
            var p = Scene.Add("Meter", x, 0, z);
            if (unit == "V") p["Case"].Colour = "2F6FE4";
            return Digital(p, unit, value, noise, places, places > 2 ? 0.2 : 0.235);
        }
        /// <summary>Makes the display of an instrument work.</summary>
        protected Dial Digital(Prop p, string unit, Func<double> value, double noise, int places, double size)
        {
            var d = new Dial { Prop = p, Sign = Scene.Display(p, "Display", size), Value = value, Noise = noise, Places = places, Unit = unit };
            dials.Add(d); return d;
        }
        protected void ReadMeters(double dt)
        {
            if ((refresh -= dt) > 0) return;
            refresh = 0.3; ReadNow();
        }
        protected void ReadNow()
        {
            foreach (var d in dials)
            {
                double v = d.Value();
                d.Shown = Math.Round(Math.Abs(v) < 1e-9 ? 0 : v + Wobble(d.Noise), d.Places) + 0.0;
                d.Sign.Text = Fix(d.Shown, d.Places) + " " + d.Unit;
            }
        }
        /// <summary>A number with a fixed count of decimals, as a digital display shows it.</summary>
        protected static string Fix(double v, int places)
        {
            string s = Num(v, places); if (places == 0) return s;
            int comma = s.IndexOf(','); if (comma < 0) { comma = s.Length; s += ","; }
            return s.PadRight(comma + 1 + places, '0');
        }

        // ---- lamps
        protected class Bulb { public Prop Prop; public Shape[] Halo; }
        protected Bulb AddLamp(double x, double z)
        {
            var b = new Bulb { Prop = Scene.Add("Lamp", x, 0, z) };
            b.Halo = new[] { 0.17, 0.3, 0.48 }.Select(r => { var s = Scene.Shape("FFDF80", 0, true).Ball(r); s.At = b.Prop.Place(new V3(0, 0.62, 0)); return s; }).ToArray();
            return b;
        }
        /// <summary>Brightness from 0 to 1.</summary>
        protected void Shine(Bulb b, double bright)
        {
            bright = Math.Round(Math.Min(1.1, Math.Max(0, bright)), 2);
            b.Prop["Filament"].Colour = Mix("4A4038", bright < 0.4 ? "FF9A3C" : "FFF1B8", Math.Min(1, bright * 2.5)); b.Prop["Filament"].Glow = bright;
            for (int i = 0; i < 3; i++)
            {
                b.Halo[i].Visible = bright > 0.02 && b.Prop.Visible; b.Halo[i].Alpha = Math.Round(new[] { 0.75, 0.34, 0.17 }[i] * Math.Min(1, bright), 2); b.Halo[i].Scale = V3.One * (0.6 + 0.4 * bright);
                b.Halo[i].Colour = Mix("FFA040", "FFE9A0", bright); b.Halo[i].At = b.Prop.Place(new V3(0, 0.62, 0));
            }
        }
    }
}
