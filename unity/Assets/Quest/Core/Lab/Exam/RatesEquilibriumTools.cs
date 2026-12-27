using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.RatesTools;

namespace Quest.Lab
{
    /// <summary>A graph on the WallScreen model, with its own axes. Give points in the graph's own units.</summary>
    class RatesEquilibriumBoard
    {
        readonly Scene scene; readonly V3 low, high; readonly Shape axes, marks;
        public readonly Prop Screen;
        /// <summary>The name of the time axis.</summary>
        public readonly Sign Across;
        public double MinX { get; set; }
        public double MinY { get; set; }
        public double MaxX = 1, MaxY = 1;
        const double Face = -0.09;

        /// <summary>The visible glass runs from x −2 to 2 and y 0,1 to 2,4, before scaling.</summary>
        public RatesEquilibriumBoard(Scene scene, double x, double y, double z, double scale, string title, string across, double left = -1.4, double bottom = 0.5, double right = 1.8, double top = 2.0)
        {
            this.scene = scene; low = new V3(left, bottom, Face); high = new V3(right, top, Face);
            Screen = scene.Add("WallScreen", x, y, z); Screen.Scale = scale; Screen["Axes"].Visible = false;
            axes = Line("334155"); marks = Line("94A3B8");
            Strips(axes, new[] { new[] { new V3(left, top + 0.06, Face - 0.002), new V3(left, bottom, Face - 0.002), new V3(right + 0.08, bottom, Face - 0.002) } }, 0.025);
            Text(title, 0, 2.24, 0.19); Across = Text(across, (left + right) / 2, 0.2, 0.17);
        }

        public Shape Line(string colour, double alpha = 1) { var s = scene.Shape(colour, alpha, true); s.Parent = Screen; return s; }
        /// <summary>Text at a place on the glass, not on the graph.</summary>
        public Sign Text(string text, double x, double y, double size, string colour = "334155")
        {
            var s = new Sign { Id = "b" + (scene.Signs.Count + 1), Text = text, At = new V3(x, y, Face - 0.02), Size = size, Colour = colour, Parent = Screen };
            scene.Signs.Add(s); return s;
        }
        /// <summary>Hides the axes, so that the screen can hold a table.</summary>
        public RatesEquilibriumBoard Table() { axes.Visible = marks.Visible = false; return this; }
        /// <summary>A label under the time axis.</summary>
        public Sign Under(string text, double x, double size = 0.16, string colour = "334155") => Text(text, At(x, MinY).X, low.Y - 0.13, size, colour);
        /// <summary>A label to the left of the upright axis.</summary>
        public Sign Beside(string text, double y, double size = 0.15, string colour = "334155") => Text(text, low.X - 0.06 - 0.23 * text.Length * size, At(MinX, y).Y, size, colour);

        public V3 At(double x, double y, double lift = 0) => new V3(low.X + (high.X - low.X) * Clip((x - MinX) / (MaxX - MinX)), low.Y + (high.Y - low.Y) * Clip((y - MinY) / (MaxY - MinY)), Face - 0.004 - lift);
        static double Clip(double v) => Math.Max(0, Math.Min(1.05, v));

        /// <summary>Thin broken lines, such as those from a point on a curve to the axes.</summary>
        public void Guides(params (double x0, double y0, double x1, double y1)[] lines) =>
            Strips(marks, lines.SelectMany(l => Dashes(new[] { At(l.x0, l.y0), At(l.x1, l.y1) }, 0.06, 0.05)), 0.014);

        /// <summary>Draws a curve. Kind 0 is solid, 1 is dashed and 2 is dotted.</summary>
        public void Curve(Shape s, IEnumerable<(double x, double y)> points, int kind = 0, double width = 0.035, double lift = 0.004)
        {
            var path = points.Select(p => At(p.x, p.y, lift)).ToList();
            Strips(s, kind == 0 ? new[] { (IList<V3>)path } : Dashes(path, kind == 1 ? 0.13 : 0.035, kind == 1 ? 0.07 : 0.045), width);
        }
        public void Clear(Shape s) => s.Set(new V3[0], new int[0]);

        static IEnumerable<IList<V3>> Dashes(IList<V3> path, double on, double off)
        {
            var all = new List<IList<V3>>(); var now = new List<V3>(); double left = on; bool draw = true;
            if (path.Count > 0) now.Add(path[0]);
            for (int i = 1; i < path.Count; i++)
            {
                V3 a = path[i - 1], b = path[i]; double length = (b - a).Length, done = 0;
                while (length - done > left)
                {
                    done += left; var p = V3.Lerp(a, b, done / length);
                    if (draw) { now.Add(p); all.Add(now); now = new List<V3>(); } else now = new List<V3> { p };
                    draw = !draw; left = draw ? on : off;
                }
                left -= length - done; if (draw) now.Add(b);
            }
            if (draw && now.Count > 1) all.Add(now);
            return all;
        }

        /// <summary>Flat lines that face the viewer, all in one shape.</summary>
        static void Strips(Shape s, IEnumerable<IList<V3>> paths, double width)
        {
            var points = new List<V3>(); var tri = new List<int>();
            foreach (var p in paths)
            {
                // Points that lie on top of each other have no direction.
                var path = new List<V3>(); foreach (var q in p) if (path.Count == 0 || (q - path[path.Count - 1]).Length > 1e-4) path.Add(q);
                for (int i = 0; i + 1 < path.Count; i++)
                {
                    var d = (path[i + 1] - path[i]).Unit; var up = new V3(-d.Y, d.X, 0) * (width / 2); int n = points.Count;
                    V3 a = path[i] - d * (i > 0 ? width * 0.2 : 0), b = path[i + 1] + d * (i + 2 < path.Count ? width * 0.2 : 0);
                    points.Add(a - up); points.Add(a + up); points.Add(b - up); points.Add(b + up);
                    tri.AddRange(new[] { n, n + 1, n + 3, n, n + 3, n + 2 });
                }
            }
            s.Set(points, tri);
        }
    }

    /// <summary>
    /// A reversible reaction in a closed container. Forward rate = kf × [reactants] and reverse rate = kr × [products], each to
    /// the power of its coefficient, with kf/kr = Kc(T). So the concentrations settle at the equilibrium constant.
    /// </summary>
    class RatesEquilibriumRun
    {
        public class Sample { public double Time, V, T, Forward, Reverse; public double[] N; public double C(int i) => N[i] / V; }
        readonly int[] nu; readonly double kc0, t0, heat, energy, kf;
        public double[] N; public double V, T, Catalyst = 1, Time;
        public readonly List<Sample> Trace = new List<Sample>();

        /// <summary>Coefficients are negative for reactants, and 0 for a solid, which is not in the expression. Heat and energy are in kJ·mol⁻¹.</summary>
        public RatesEquilibriumRun(int[] nu, double kc0, double t0, double heat, double energy, double kf, double[] n, double v, double t)
        { this.nu = nu; this.kc0 = kc0; this.t0 = t0; this.heat = heat; this.energy = energy; this.kf = kf; N = (double[])n.Clone(); V = v; T = t; Keep(); }

        public double Kc => kc0 * Boost(heat, T, t0);
        double Product(int sign) { double p = 1; for (int i = 0; i < nu.Length; i++) if (nu[i] * sign > 0) p *= Math.Pow(Math.Max(0, N[i] / V), Math.Abs(nu[i])); return p; }
        public double Forward => kf * Catalyst * Boost(energy, T, t0) * Product(-1);
        public double Reverse => kf * Catalyst * Boost(energy, T, t0) / Kc * Product(1);
        public double Quotient => Product(1) / Product(-1);

        public void Keep() => Trace.Add(new Sample { Time = Time, V = V, T = T, Forward = Forward, Reverse = Reverse, N = (double[])N.Clone() });

        void Move(double x) { for (int i = 0; i < nu.Length; i++) N[i] += nu[i] * x; }

        /// <summary>Lets the reaction run for some time.</summary>
        public void Advance(double dt)
        {
            double left = dt;
            for (int k = 0; k < 20000 && left > 1e-12; k++)
            {
                double least = double.MaxValue; for (int i = 0; i < nu.Length; i++) if (nu[i] != 0) least = Math.Min(least, Math.Max(N[i], 1e-3) / Math.Abs(nu[i]));
                double f = Forward, g = Reverse, step = Math.Min(left, 0.01 * least / (Math.Max(f, g) * V + 1e-12));
                Move((f - g) * step * V); left -= step;
            }
            Time += dt;
        }

        public RatesEquilibriumRun To(double end, double every)
        { while (Time < end - 1e-9) { Advance(Math.Min(every, end - Time)); Keep(); } return this; }

        /// <summary>Moves the amounts to equilibrium at once.</summary>
        public RatesEquilibriumRun Settle()
        {
            double low = -1e9, high = 1e9;
            for (int i = 0; i < nu.Length; i++) { if (nu[i] < 0) high = Math.Min(high, N[i] / -nu[i]); if (nu[i] > 0) low = Math.Max(low, -N[i] / nu[i]); }
            var from = (double[])N.Clone();
            for (int k = 0; k < 100; k++) { double mid = (low + high) / 2; for (int i = 0; i < nu.Length; i++) N[i] = from[i] + nu[i] * mid; if (Quotient < Kc) low = mid; else high = mid; }
            Trace.Clear(); Keep(); return this;
        }

        /// <summary>The state at a time. At the moment of a sudden change, this is the state just after it.</summary>
        public Sample At(double t)
        {
            int a = 0, b = Trace.Count - 1; while (a < b) { int m = (a + b + 1) / 2; if (Trace[m].Time <= t) a = m; else b = m - 1; }
            var p = Trace[a]; if (a == Trace.Count - 1) return p;
            var q = Trace[a + 1]; double k = Math.Max(0, (t - p.Time) / (q.Time - p.Time)); double Mid(double u, double v) => u + (v - u) * k;
            return new Sample { Time = t, V = Mid(p.V, q.V), T = Mid(p.T, q.T), Forward = Mid(p.Forward, q.Forward), Reverse = Mid(p.Reverse, q.Reverse), N = p.N.Select((n, i) => Mid(n, q.N[i])).ToArray() };
        }
    }

    /// <summary>
    /// Molecules that fly about, meet, react and break up again. Tell it how many there should be: it lets just enough
    /// reactions happen to get there. A green ring marks a forward reaction, and a pink ring a reverse one.
    /// </summary>
    class RatesEquilibriumGas
    {
        public const string ForwardColour = "16A34A", ReverseColour = "DB2777";
        const string O = "E53935", S = "F5C518", C = "374151", H = "F8FAFC", N = "2F6FE4", X = "7C3AED", Y = "F59E0B";
        // For each atom: colour, size, and place along the molecule's axis and to its two sides, in atom widths.
        static readonly Dictionary<string, (string colour, double size, V3 at)[]> Shapes = new Dictionary<string, (string, double, V3)[]>
        {
            ["O₂"] = Pair(O, O), ["CO"] = Pair(C, O), ["NO"] = Pair(N, O), ["N₂"] = Pair(N, N), ["X₂"] = Pair(X, X), ["Y₂"] = Pair(Y, Y), ["XY"] = Pair(X, Y),
            ["H₂"] = new[] { (H, 0.72, new V3(-0.5, 0, 0)), (H, 0.72, new V3(0.5, 0, 0)) },
            ["A₂"] = Pair(X, X), ["B₂"] = Pair(Y, Y), ["AB"] = Pair(X, Y),
            ["N₂O₄"] = new[] { (N, 1.0, new V3(-0.6, 0, 0)), (N, 1.0, new V3(0.6, 0, 0)), (O, 1.0, new V3(-1.2, 0.95, 0)), (O, 1.0, new V3(-1.2, -0.95, 0)), (O, 1.0, new V3(1.2, 0.95, 0)), (O, 1.0, new V3(1.2, -0.95, 0)) },
            ["SO₂"] = Bent(S), ["NO₂"] = Bent(N), ["CO₂"] = new[] { (C, 1.0, V3.Zero), (O, 1, new V3(-1.15, 0, 0)), (O, 1, new V3(1.15, 0, 0)) },
            ["SO₃"] = Star(S, O, 1, 1.15), ["NH₃"] = Star(N, H, 0.72, 0.95),
            ["CH₃OH"] = new[] { (C, 1.0, V3.Zero), (O, 1, new V3(1.15, 0, 0)), (H, 0.72, new V3(1.6, 0.8, 0)), (H, 0.72, new V3(-0.4, 0.85, 0)), (H, 0.72, new V3(-0.4, -0.45, 0.75)), (H, 0.72, new V3(-0.4, -0.45, -0.75)) }
        };
        static (string, double, V3)[] Pair(string a, string b) => new[] { (a, 1.0, new V3(-0.6, 0, 0)), (b, 1, new V3(0.6, 0, 0)) };
        static (string, double, V3)[] Bent(string a) => new[] { (a, 1.0, V3.Zero), (O, 1, new V3(0.95, 0.6, 0)), (O, 1, new V3(-0.95, 0.6, 0)) };
        static (string, double, V3)[] Star(string a, string b, double size, double far) => new[] { (a, 1.0, V3.Zero) }.Concat(Enumerable.Range(0, 3).Select(i => (b, size, new V3(Math.Cos(i * 2.0944) * far, Math.Sin(i * 2.0944) * far, 0)))).ToArray();

        class Molecule { public int Kind; public V3 At, V, Axis, From; public Meeting Job; }
        class Meeting { public List<Molecule> All = new List<Molecule>(); public V3 At; public double Age; public bool Forward; }

        readonly Scene scene; readonly Random chance; readonly string[] kinds; readonly int[] nu;
        readonly List<Molecule> all = new List<Molecule>(); readonly List<Meeting> jobs = new List<Meeting>();
        readonly List<(V3 at, double age, bool forward)> rings = new List<(V3, double, bool)>();
        double due, rest;
        /// <summary>A random place inside the container.</summary>
        public Func<V3> Somewhere;
        /// <summary>Keeps a molecule inside: gives its place and velocity after it meets a wall.</summary>
        public Func<V3, V3, (V3 at, V3 v)> Wall;
        /// <summary>Where the solid lies, if molecules must react on a solid.</summary>
        public Func<V3> Solid { get; set; }
        public double Speed = 1, Size = 0.075;
        public int Forwards, Reverses;                  // how many reactions the learner has seen

        /// <summary>Name each gas as in O₂. The name of a solid is empty. Coefficients are negative for reactants.</summary>
        public RatesEquilibriumGas(Scene scene, Random chance, string[] kinds, int[] nu) { this.scene = scene; this.chance = chance; this.kinds = kinds; this.nu = nu; }

        V3 Way() => new V3(chance.NextDouble() - 0.5, chance.NextDouble() - 0.5, chance.NextDouble() - 0.5).Unit;
        public int Count(int kind) => all.Count(m => m.Kind == kind);
        /// <summary>The number of each kind when the reactions that have begun are over.</summary>
        int Due(int kind) => Count(kind) + jobs.Sum(j => j.Forward ? nu[kind] : -nu[kind]);

        /// <summary>Puts the right number of each molecule in the container at once.</summary>
        public void Fill(IList<double> want, V3? inlet = null)
        {
            foreach (var j in jobs) foreach (var m in j.All) m.Job = null;
            jobs.Clear();
            for (int k = 0; k < kinds.Length; k++)
            {
                if (kinds[k] == "") continue;
                int target = (int)Math.Round(want[k]);
                for (int n = Count(k); n > target; n--) all.RemoveAt(all.FindLastIndex(m => m.Kind == k));
                for (int n = Count(k); n < target; n++) all.Add(new Molecule { Kind = k, At = inlet.HasValue ? inlet.Value + Way() * 0.15 : Somewhere(), V = Way(), Axis = Way() });
            }
        }
        public void Scatter() { foreach (var m in all) m.At = Somewhere(); }

        bool Start(bool forward)
        {
            int sign = forward ? -1 : 1; var needs = Enumerable.Range(0, kinds.Length).Where(k => kinds[k] != "" && nu[k] * sign > 0).ToArray();
            var free = all.Where(m => m.Job == null).ToList();
            if (needs.Any(k => free.Count(m => m.Kind == k) < Math.Abs(nu[k]))) return false;
            var first = free.Where(m => m.Kind == needs[0]).OrderBy(_ => chance.Next()).First(); var job = new Meeting { Forward = forward };
            foreach (int k in needs) job.All.AddRange(free.Where(m => m.Kind == k).OrderBy(m => (m.At - first.At).Length).Take(Math.Abs(nu[k])));
            var mid = V3.Zero; foreach (var m in job.All) mid += m.At * (1.0 / job.All.Count);
            job.At = Solid != null ? Solid() : mid;
            foreach (var m in job.All) { m.Job = job; m.From = m.At; }
            jobs.Add(job); return true;
        }

        /// <summary>Moves everything. Want is the number of each kind, and background is how many more reactions each second go both ways.</summary>
        public void Step(double dt, IList<double> want, double background)
        {
            if (dt > 0)
            {
                double gap = 0; int gases = 0;
                for (int k = 0; k < kinds.Length; k++) if (kinds[k] != "" && nu[k] != 0) { gap += (want[k] - Due(k)) / nu[k]; gases++; }
                gap /= gases; rest -= dt;
                if (Math.Abs(gap) > 0.55 && rest <= 0) { Start(gap > 0); rest = Math.Max(0.03, 0.25 / Math.Abs(gap)); }
                due += dt * background; if (due >= 1) { due -= 1; Start(chance.Next(2) == 0); }
            }
            foreach (var m in all)
            {
                m.Axis = (m.Axis + V3.Cross(m.V, m.Axis) * (dt * 2)).Unit;
                if (m.Job != null) { m.At = V3.Lerp(m.From, m.Job.At, Smooth(m.Job.Age / 0.4) * 0.9); continue; }
                (m.At, m.V) = Wall(m.At + m.V * (Speed * dt), m.V);
            }
            for (int i = jobs.Count - 1; i >= 0; i--)
            {
                var j = jobs[i]; if ((j.Age += dt) < 0.4) continue;
                jobs.RemoveAt(i); foreach (var m in j.All) all.Remove(m);
                int sign = j.Forward ? 1 : -1; if (j.Forward) Forwards++; else Reverses++;
                for (int k = 0; k < kinds.Length; k++) for (int n = 0; kinds[k] != "" && n < nu[k] * sign; n++) { var v = Way(); all.Add(new Molecule { Kind = k, At = Wall(j.At + v * 0.08, v).at, V = v, Axis = Way() }); }
                if (rings.Count < 10) rings.Add((j.At, 0, j.Forward));
            }
            Draw(dt);
        }

        /// <summary>Draws one molecule, for example as a key. Call it after Step.</summary>
        public void One(int kind, V3 at, V3 axis, double big)
        {
            var side = V3.Cross(axis, Math.Abs(axis.Y) < 0.9 ? V3.Up : new V3(1, 0, 0)).Unit; var up = V3.Cross(axis, side);
            foreach (var (colour, size, p) in Shapes[kinds[kind]]) scene.Dots.Add(new Dot { At = at + (axis * p.X + side * p.Y + up * p.Z) * big, Size = big * size, Alpha = 1, Colour = colour });
        }

        void Draw(double dt)
        {
            foreach (var m in all) One(m.Kind, m.At, m.Axis, Size);
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                var (at, age, forward) = rings[i]; age += dt; if (age > 0.5) { rings.RemoveAt(i); continue; }
                rings[i] = (at, age, forward);
                for (int k = 0; k < 8; k++) { double a = k * Math.PI / 4; scene.Dots.Add(new Dot { At = at + new V3(Math.Cos(a), Math.Sin(a), -0.4) * (Size * 1.8 + age * 0.45), Size = 0.045 * (1.2 - age), Alpha = 1 - age * 1.6, Colour = forward ? ForwardColour : ReverseColour, Bright = true }); }
            }
        }

        // ---- containers
        public RatesEquilibriumGas InBox(Func<(V3 low, V3 high)> box)
        {
            Somewhere = () => { var (l, h) = box(); return new V3(l.X + (h.X - l.X) * chance.NextDouble(), l.Y + (h.Y - l.Y) * chance.NextDouble(), l.Z + (h.Z - l.Z) * chance.NextDouble()); };
            Wall = (p, v) =>
            {
                var (l, h) = box(); double x = p.X, y = p.Y, z = p.Z, a = v.X, b = v.Y, c = v.Z;
                if (x < l.X) { x = l.X; a = Math.Abs(a); } else if (x > h.X) { x = h.X; a = -Math.Abs(a); }
                if (y < l.Y) { y = l.Y; b = Math.Abs(b); } else if (y > h.Y) { y = h.Y; b = -Math.Abs(b); }
                if (z < l.Z) { z = l.Z; c = Math.Abs(c); } else if (z > h.Z) { z = h.Z; c = -Math.Abs(c); }
                return (new V3(x, y, z), new V3(a, b, c));
            };
            return this;
        }

        public RatesEquilibriumGas InCylinder(V3 foot, double radius, Func<(double low, double high)> height)
        {
            Somewhere = () => { var (l, h) = height(); double a = chance.NextDouble() * 2 * Math.PI, d = Math.Sqrt(chance.NextDouble()) * radius; return new V3(foot.X + d * Math.Cos(a), l + (h - l) * chance.NextDouble(), foot.Z + d * Math.Sin(a)); };
            Wall = (p, v) =>
            {
                var (l, h) = height(); double x = p.X - foot.X, z = p.Z - foot.Z, y = p.Y, far = Math.Sqrt(x * x + z * z), b = v.Y;
                if (far > radius) { var o = new V3(x / far, 0, z / far); v -= o * (2 * Math.Max(0, V3.Dot(v, o))); x *= radius / far; z *= radius / far; b = v.Y; }
                if (y < l) { y = l; b = Math.Abs(b); } else if (y > h) { y = h; b = -Math.Abs(b); }
                return (new V3(foot.X + x, y, foot.Z + z), new V3(v.X, b, v.Z));
            };
            return this;
        }

        public RatesEquilibriumGas InBall(V3 middle, double radius)
        {
            Somewhere = () => middle + Way() * (radius * Math.Pow(chance.NextDouble(), 1 / 3.0));
            Wall = (p, v) => { var d = p - middle; double far = d.Length; if (far <= radius) return (p, v); var o = d * (1 / far); return (middle + o * radius, v - o * (2 * Math.Max(0, V3.Dot(v, o)))); };
            return this;
        }
    }
}
