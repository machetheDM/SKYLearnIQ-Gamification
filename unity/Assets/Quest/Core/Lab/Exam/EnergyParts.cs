using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Motion along a line of points. Give the square of the speed at each point, from the energy equation. Between two
    /// points the acceleration is constant, so the times are exact on straight parts.
    /// </summary>
    class EnergyRide
    {
        readonly List<(V3 at, double s, double v, double t)> stops = new List<(V3, double, double, double)>();
        public EnergyRide(V3 start, double speed = 0) { stops.Add((start, 0, speed, 0)); }
        public double End => stops[stops.Count - 1].t;
        public double Length => stops[stops.Count - 1].s;

        public EnergyRide To(V3 point, double square)
        {
            var p = stops[stops.Count - 1]; double v = Math.Sqrt(Math.Max(0, square)), ds = (point - p.at).Length;
            stops.Add((point, p.s + ds, v, p.t + 2 * ds / Math.Max(1e-9, p.v + v)));
            return this;
        }

        /// <summary>Where it is, how far it has come, and its speed.</summary>
        public (V3 at, double s, double v) At(double t)
        {
            for (int i = 1; i < stops.Count; i++)
            {
                var (a, b) = (stops[i - 1], stops[i]);
                if (t > b.t && i < stops.Count - 1) continue;
                double u = Math.Max(0, Math.Min(t, b.t) - a.t), acceleration = (b.v - a.v) / (b.t - a.t), s = a.v * u + acceleration * u * u / 2;
                return (V3.Lerp(a.at, b.at, Math.Min(1, s / (b.s - a.s))), a.s + s, a.v + acceleration * u);
            }
            return (stops[0].at, 0, stops[0].v);
        }
    }

    /// <summary>A small bar chart in the scene, for energy or for work. Bars can go below the line. Numbers stay away until they are asked for.</summary>
    class EnergyChart
    {
        readonly Shape board, line; readonly Shape[] bars; readonly Sign[] names, numbers; readonly Sign title;
        readonly string[] colours; readonly double x, y, z, width, high, max, text;
        double step => width / bars.Length;

        /// <summary>x and y are where the zero line starts. High is the height of a bar of size max. Low is the room below the line, as a part of high.</summary>
        public EnergyChart(Scene scene, string heading, double x, double y, double z, double width, double high, double max, double low, double text, params (string name, string colour)[] bar)
        {
            this.x = x; this.y = y; this.z = z; this.width = width; this.high = high; this.max = max; this.text = text;
            double top = high * 1.1 + text * 3.0, bottom = high * low + text * 1.9;
            board = scene.Shape("FFFFFF", 0.95, true).Panel(width + text, top + bottom); board.At = new V3(x + width / 2, y + (top - bottom) / 2, z + 0.12);
            bars = new Shape[bar.Length]; names = new Sign[bar.Length]; numbers = new Sign[bar.Length]; colours = new string[bar.Length];
            for (int i = 0; i < bar.Length; i++)
            {
                double middle = x + step * (i + 0.5);
                bars[i] = Box(scene.Shape(bar[i].colour, 1, true)); bars[i].At = new V3(middle, y, z); colours[i] = bar[i].colour;
                names[i] = scene.Label(bar[i].name, middle, y - high * low - text * 1.0, z - 0.1, text, bar[i].colour);
                numbers[i] = scene.Label("", middle, y, z - 0.1, text * 0.95);
            }
            line = Box(scene.Shape("0F172A", 1, true)); line.At = new V3(x + width / 2, y - text * 0.04, z); line.Scale = new V3(width, text * 0.08, 0.1);
            title = scene.Label(heading, x + width / 2, y + high * 1.1 + text * 2.1, z - 0.1, text * 1.05);
        }

        /// <summary>A box 1 wide, 1 high from its foot and 1 deep. Bright shapes have no shading, so its corners can be shared.</summary>
        public static Shape Box(Shape s)
        {
            var p = new List<V3>();
            for (int i = 0; i < 8; i++) p.Add(new V3((i & 1) - 0.5, (i >> 1) & 1, (i >> 2) - 0.5));
            return s.Set(p, new[] { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 4, 2, 4, 6, 2, 1, 3, 5, 5, 3, 7, 2, 6, 3, 3, 6, 7, 0, 1, 4, 1, 5, 4 });
        }

        public void Show(bool visible, bool withNumbers, params double[] values)
        {
            board.Visible = line.Visible = title.Visible = visible;
            for (int i = 0; i < bars.Length; i++)
            {
                double h = Math.Max(-1.2, Math.Min(1.2, values[i] / max)) * high;
                bars[i].Visible = visible && Math.Abs(h) > 0.004; names[i].Visible = visible; numbers[i].Visible = visible && withNumbers;
                bars[i].Scale = new V3(step * 0.56, Math.Max(0.004, Math.Abs(h)), 0.12); bars[i].At = new V3(bars[i].At.X, y + Math.Min(0, h), z);
                numbers[i].Text = withNumbers ? Num(Math.Abs(values[i]) < 0.005 ? 0 : values[i], Math.Abs(values[i]) < 100 ? 1 : 0) + " J" : ""; numbers[i].At = new V3(numbers[i].At.X, y + (h >= 0 ? h + text * 0.75 : -h > text ? text * 0.75 : text * 0.75), z - 0.1);
            }
        }
    }

    /// <summary>An arrow for a force or a velocity, with its name at the point.</summary>
    class EnergyArrow
    {
        readonly VectorArrow arrow; readonly Sign name; readonly double size;
        public EnergyArrow(Scene scene, string text, string colour, double radius, double size) { arrow = new VectorArrow(scene, colour, radius); name = scene.Label(text, 0, 0, 0, size, colour); this.size = size; }
        public string Text { set => name.Text = value; }
        /// <summary>Aside moves the name away from the arrow's point.</summary>
        public void Show(V3 from, V3 along, bool visible = true, V3 aside = default)
        {
            arrow.Show(from, along, visible); name.Visible = arrow.Shape.Visible;
            name.At = from + along + along.Unit * (size * (0.7 + 0.35 * name.Text.Length * Math.Abs(along.Unit.X))) + aside;
        }
    }

    /// <summary>
    /// A free-body diagram that floats above the object, drawn to scale: a dot, with every force pointing away from it.
    /// It floats so that the ground can't hide the weight. A force of zero is not shown.
    /// </summary>
    class EnergyForces
    {
        readonly Shape dot; readonly EnergyArrow[] arrows; readonly double scale, size; readonly Scene scene;
        Shape board; Sign title; V3 home;
        public EnergyForces(Scene scene, double scale, double radius, double size, params (string name, string colour)[] force)
        {
            this.scene = scene; this.size = size; this.scale = scale; dot = scene.Shape("0F172A", 1, true).Ball(radius * 2.6, 12); arrows = new EnergyArrow[force.Length];
            for (int i = 0; i < force.Length; i++) arrows[i] = new EnergyArrow(scene, force[i].name, force[i].colour, radius, size);
        }
        /// <summary>Puts a white board behind the diagram, so that it stays in one place. The board's middle is at the point.</summary>
        public EnergyForces OnBoard(string heading, V3 middle, double width, double high)
        {
            home = middle; board = scene.Shape("FFFFFF", 0.95, true).Panel(width, high); board.At = middle + new V3(0, size * 0.6, 0.4);
            title = scene.Label(heading, middle.X, middle.Y + size * 0.6 + high / 2 - size * 0.8, middle.Z, size);
            return this;
        }
        public void Show(bool visible, params V3[] forces) { board.Visible = title.Visible = visible; Show(home, visible, forces); }
        /// <summary>The forces in newton, in the same order as their names.</summary>
        public void Show(V3 at, bool visible, params V3[] forces)
        { dot.Visible = visible; dot.At = at; for (int i = 0; i < arrows.Length; i++) arrows[i].Show(at, forces[i] * scale, visible); }
        public void Name(int i, string text) => arrows[i].Text = text;
    }

    /// <summary>A person who walks to the right without sliding feet. Uses the Learner from the mechanics models.</summary>
    class EnergyWalker
    {
        const double Reach = 0.3, Stance = 0.6, Upper = 0.25, Fore = 0.26;
        readonly Figure figure; readonly double lean, swing, bend;
        public Prop Prop => figure.Prop;
        public EnergyWalker(Prop prop, double lean, double swing, double bend) { figure = new Figure(prop); this.lean = lean; this.swing = swing; this.bend = bend; }

        static V3 Turn(double degrees, double length) => new V3(0, -length, 0).Turned(new V3(0, 0, degrees));
        /// <summary>The middle of the hands, from the point on the ground below the hips.</summary>
        public V3 Hand => new V3(0, 0.8, 0) + new V3(0, 0.47, 0).Turned(new V3(0, 0, -lean)) + Turn(swing, Upper) + Turn(swing + bend, Fore);

        /// <summary>Walked is the distance in metres since the start.</summary>
        public void Walk(double walked)
        {
            V3 Foot(double p)
            {
                p -= Math.Floor(p);
                if (p < Stance) return new V3(Reach * (1 - 2 * p / Stance), 0.08, 0);
                double k = (p - Stance) / (1 - Stance); return new V3(Reach * (-Math.Cos(Math.PI * k)), 0.08 + 0.11 * Math.Sin(Math.PI * k), 0);
            }
            double phase = 0.12 + walked / (2 * Reach / Stance);
            figure.Pose(new V3(0, 0.8, 0), Foot(phase), Foot(phase + 0.5), lean);
            figure.Arm("L", swing, bend); figure.Arm("R", swing, bend);
        }
    }

    static class EnergyDraw
    {
        public static double Rad(double degrees) => degrees * Math.PI / 180;

        /// <summary>A measuring line between two points, with its length written beside it.</summary>
        public static Sign Measure(this Scene scene, V3 a, V3 b, string text, V3 aside, double size = 0.32, string colour = "334155")
        {
            var d = (b - a).Unit; var tick = new V3(-d.Y, d.X, 0) * 0.13;
            foreach (var (p, q) in new[] { (a, b), (a - tick, a + tick), (b - tick, b + tick) }) scene.Shape(colour, 1, true).Tube(new[] { p, q }, 0.02, 5);
            var m = V3.Lerp(a, b, 0.5) + aside; return scene.Label(text, m.X, m.Y, m.Z, size);
        }

        /// <summary>A straight rope that code can stretch between two points without making it again.</summary>
        public static Shape Rope(this Scene scene, double radius = 0.025, string colour = "3B2F20") => scene.Shape(colour).Tube(new[] { V3.Zero, new V3(1, 0, 0) }, radius, 6);
        public static void Stretch(this Shape rope, V3 a, V3 b)
        {
            var d = b - a; rope.At = a; rope.Scale = new V3(Math.Max(0.001, d.Length), 1, 1);
            rope.Turn = new V3(0, Math.Atan2(-d.Z, d.X) * 180 / Math.PI * (Math.Abs(d.Z) < 1e-9 ? 0 : 1), Math.Atan2(d.Y, d.X) * 180 / Math.PI);
        }

        /// <summary>The letter of a point.</summary>
        public static Sign Point(this Scene scene, string letter, double x, double y, double z, double size = 0.4) => scene.Label(letter, x, y, z, size, "B45309");
    }

    /// <summary>Questions on definitions, in the words of the marking guidelines, that several energy problems ask.</summary>
    static class EnergyAsk
    {
        public static Question Theorem(string number, Action show = null) => new Question
        {
            Number = number, Concept = "Work–energy theorem in words", Marks = 2, Ask = "State the work–energy theorem in words.",
            Options = new[]
            {
                "The net work done on an object is equal to the change in the object's kinetic energy", "The work done by any force on an object is equal to the object's kinetic energy",
                "The net work done on an object is equal to the change in the object's mechanical energy", "The net force on an object is equal to the change in the object's kinetic energy"
            },
            Why = "The key words are net (or total) work, and change in kinetic energy. W<sub>net</sub> = ΔE<sub>k</sub>.",
            Slips =
            {
                new Slip { Option = 1, Code = "one-force-only", Help = "One force can do work while another force undoes it. Which work do you need?" },
                new Slip { Option = 2, Code = "mechanical-for-kinetic", Help = "The work of the non-conservative forces changes the mechanical energy. The net work includes the gravitational force too." },
                new Slip { Option = 3, Code = "force-for-work", Help = "The theorem is about work, not about force." }
            },
            Show = show
        };

        public static Question Conservation(string number) => new Question
        {
            Number = number, Concept = "Conservation of mechanical energy", Marks = 2, Ask = "State the principle of conservation of mechanical energy in words.",
            Options = new[]
            {
                "The total mechanical energy in an isolated system remains constant", "The total mechanical energy of an object always remains constant",
                "The kinetic energy in an isolated system remains constant", "The potential energy of an object is equal to its kinetic energy"
            },
            Why = "The key words are total mechanical energy and isolated system. Mechanical energy is the sum of kinetic energy and gravitational potential energy.",
            Slips =
            {
                new Slip { Option = 1, Code = "isolated-left-out", Help = "Is this true when there is friction?" }, new Slip { Option = 2, Code = "kinetic-only", Help = "Kinetic energy may change into another kind of energy, even in an isolated system." },
                new Slip { Option = 3, Code = "equal-energies", Help = "An object at rest on a high shelf has potential energy but no kinetic energy." }
            }
        };

        public static Question NonConservative(string number, string example) => new Question
        {
            Number = number, Concept = "Define a non-conservative force", Marks = 2, Ask = "What is a non-conservative force?",
            Options = new[]
            {
                "A force for which the work done in moving an object between two points depends on the path taken", "A force for which the work done in moving an object between two points does not depend on the path taken",
                "A force that does no work on an object", "A force that always acts opposite to the motion of an object"
            },
            Why = "The key words are work done and depends on the path. " + example,
            Slips =
            {
                new Slip { Option = 1, Code = "conservative-mixed", Help = "The gravitational force is like this. Is it conservative or non-conservative?" }, new Slip { Option = 2, Code = "no-work", Help = "A non-conservative force can do work. Friction does." },
                new Slip { Option = 3, Code = "friction-only", Help = "Friction is one example. A pull by a rope is also non-conservative, and it can act forwards." }
            }
        };

        public static Question Conservative(string number, string example) => new Question
        {
            Number = number, Concept = "Define a conservative force", Marks = 2, Ask = "What is a conservative force?",
            Options = new[]
            {
                "A force for which the work done in moving an object between two points does not depend on the path taken", "A force for which the work done in moving an object between two points depends on the path taken",
                "A force that remains constant while an object moves between two points", "A force that keeps the kinetic energy of an object constant"
            },
            Why = "The key words are work done and independent of the path. " + example,
            Slips =
            {
                new Slip { Option = 1, Code = "conservative-mixed", Help = "Friction is like this: a longer path means more work. Is friction conservative?" }, new Slip { Option = 2, Code = "constant-force", Help = "A constant frictional force is still not conservative. Think about work and the path." },
                new Slip { Option = 3, Code = "kinetic-constant", Help = "The gravitational force is conservative, but it can make a falling object faster." }
            }
        };

        public static Question Power(string number) => new Question
        {
            Number = number, Concept = "Define power", Marks = 2, Ask = "What is power?",
            Options = new[] { "The rate at which work is done", "The total work that is done", "The force needed to move an object at a constant velocity", "The work done for each metre that an object moves" },
            Why = "Power is the rate at which work is done or energy is expended. P = W/Δt, in watt.",
            Slips =
            {
                new Slip { Option = 1, Code = "work-for-power", Help = "Two machines can do the same work in different times. Do they have the same power?" }, new Slip { Option = 2, Code = "force-for-power", Help = "Power is measured in watt, which is joule per second." },
                new Slip { Option = 3, Code = "per-metre", Help = "Work for each metre is force. Power is measured in watt, which is joule per second." }
            }
        };
    }
}
