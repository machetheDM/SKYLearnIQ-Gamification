using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Acid and base chemistry at 25 °C, from equilibrium constants and the balance of charge.</summary>
    public static class AcidBase
    {
        public const double Kw = 1e-14;
        // Acid ionisation constants. A base is given by the constant of its conjugate acid, Ka = Kw / Kb.
        public const double Ethanoic = 1.8e-5, Ammonium = Kw / 1.8e-5, Carbonic1 = 4.3e-7, Carbonic2 = 5.6e-11;

        /// <summary>A weak acid or base in all its forms. Charge is that of the form with the most H⁺.</summary>
        public readonly struct Weak
        {
            public readonly double C; public readonly int Charge; public readonly double[] Ka;
            public Weak(double c, int charge, params double[] ka) { C = c; Charge = charge; Ka = ka; }
        }

        /// <summary>
        /// The pH at which positive and negative charges balance. Plus and minus are the concentrations of ions that
        /// don't react with water, such as Na⁺ and Cl⁻. It covers strong and weak acids, salts and half-finished titrations.
        /// </summary>
        public static double PH(double plus, double minus, params Weak[] weak)
        {
            double low = -1, high = 15;
            for (int i = 0; i < 60; i++)
            {
                double ph = (low + high) / 2, h = Math.Pow(10, -ph), charge = plus - minus + h - Kw / h;
                foreach (var w in weak)
                {
                    double term = 1, all = 1, lost = 0;
                    for (int k = 0; k < w.Ka.Length; k++) { term *= w.Ka[k] / h; all += term; lost += (k + 1) * term; }
                    charge += w.C * (w.Charge - lost / all);
                }
                if (charge > 0) low = ph; else high = ph;
            }
            return (low + high) / 2;
        }

        static readonly string[] chart = { "C4122F", "DD2E2A", "EE5A24", "F58A1F", "F9B31A", "E9D51E", "5DB546", "2A9D78", "1D8A9E", "1F6FB5", "3551A4", "47398F", "4B2A7B", "3A1C5E" };
        /// <summary>Universal indicator, with the same colours as the model ColourChart: pH 1 to 14.</summary>
        public static string Universal(double ph)
        {
            double at = Math.Min(13, Math.Max(0, ph - 1)); int i = Math.Min(12, (int)at);
            return Blend(chart[i], chart[i + 1], at - i);
        }

        public static string Blend(string a, string b, double t)
        {
            t = Math.Min(1, Math.Max(0, t));
            string Part(int i) => ((int)Math.Round(Convert.ToInt32(a.Substring(i, 2), 16) * (1 - t) + Convert.ToInt32(b.Substring(i, 2), 16) * t)).ToString("X2");
            return Part(0) + Part(2) + Part(4);
        }
    }

    /// <summary>An acid-base indicator with its real range and colours.</summary>
    public class Indicator
    {
        public const string Clear = "E3F0F6";
        public readonly string Name; public readonly double Low, High;
        readonly string acid, middle, basic;
        Indicator(string name, double low, double high, string acid, string middle, string basic) { Name = name; Low = low; High = high; this.acid = acid; this.middle = middle; this.basic = basic; }

        public static readonly Indicator MethylOrange = new Indicator("Methyl orange", 3.1, 4.4, "E0322B", "F07F24", "F6D32D"),
            BromothymolBlue = new Indicator("Bromothymol blue", 6.0, 7.6, "F0D21E", "4CAF50", "2563C9"),
            Phenolphthalein = new Indicator("Phenolphthalein", 8.3, 10.0, Clear, "F0A0CB", "E0218A");
        public static readonly Indicator[] All = { MethylOrange, BromothymolBlue, Phenolphthalein };

        /// <summary>How far the change has gone, from 0 (acid colour) to 1 (basic colour).</summary>
        public double Change(double ph) => 1 / (1 + Math.Pow(10, ((Low + High) / 2 - ph) * 2 / (High - Low)));
        public string Colour(double ph) { double f = Change(ph); return f < 0.5 ? AcidBase.Blend(acid, middle, f * 2) : AcidBase.Blend(middle, basic, f * 2 - 1); }
        /// <summary>Colourless solutions are easier to see through.</summary>
        public double Alpha(double ph) => this == Phenolphthalein ? 0.5 + 0.35 * Change(ph) : 0.8;
    }

    /// <summary>What the acid and base experiments share: hand movements, streams of liquid and the topic's name.</summary>
    public abstract class AcidsExperiment : Experiment
    {
        public override string Topic => "Acids and bases";
        public override string Subject => "Chemistry";

        // ---- hand movements, one after the other
        readonly Queue<(double time, Action<double> during)> moves = new Queue<(double, Action<double>)>();
        double moveClock;
        protected bool Busy => moves.Count > 0;

        /// <summary>Adds a movement. It is called with 0 to 1 as time passes, and always ends with 1.</summary>
        protected void Then(double seconds, Action<double> during) => moves.Enqueue((seconds, during));
        protected void Then(Action now) => moves.Enqueue((0, k => { if (k == 1) now(); }));
        /// <summary>Moves a prop smoothly from wherever it is by then.</summary>
        protected void Carry(double seconds, Prop p, V3 at, V3 turn, double lift = 0)
        {
            bool begun = false; V3 from = V3.Zero, fromTurn = V3.Zero;
            Then(seconds, k =>
            {
                if (!begun) { begun = true; from = p.At; fromTurn = p.Turn; }
                p.At = V3.Lerp(from, at, k) + V3.Up * (lift * 4 * k * (1 - k)); p.Turn = V3.Lerp(fromTurn, turn, k);
            });
        }
        protected void StepMoves(double dt)
        {
            moveClock = moves.Count == 0 ? 0 : moveClock + dt;
            while (moves.Count > 0)
            {
                var (time, during) = moves.Peek();
                if (moveClock < time) { double k = moveClock / time; during(k * k * (3 - 2 * k)); return; }
                during(1); moveClock -= time; moves.Dequeue();
            }
        }

        /// <summary>Always one decimal, as a burette is read: 23,0 and not 23.</summary>
        /// <summary>Turns something with a label towards the camera of a view, so that the label looks centred.</summary>
        protected static void Face(Prop p, double cameraX, double cameraZ) => p.Turn = new V3(0, -Math.Atan2(cameraX - p.At.X, p.At.Z - cameraZ) * 180 / Math.PI, 0);

        protected static string One(double v) { string s = Num(Math.Abs(v) < 0.05 ? 0 : v, 1); return s.Contains(",") ? s : s + ",0"; }

        // ---- a thin stream of liquid
        protected static void Pour(Shape stream, V3 from, V3 to, double radius, string colour)
        {
            stream.Visible = true; stream.Colour = colour; stream.Alpha = 0.7;
            var path = new List<V3>();
            for (int i = 0; i <= 5; i++) { double t = i / 5.0; path.Add(new V3(from.X + (to.X - from.X) * t, from.Y + (to.Y - from.Y) * t * (0.4 + 0.6 * t), from.Z + (to.Z - from.Z) * t)); }
            stream.Tube(path, radius, 6);
        }

        /// <summary>
        /// The curved surface of water in a narrow glass tube, seen from the front. Its lowest point is at height y in
        /// the vessel. Move it with SetMeniscus.
        /// </summary>
        protected (Shape fill, Shape edge) Meniscus(Prop vessel, double radius, string colour)
        {
            double Curve(double x) => Edge * Math.Pow(Math.Abs(x), 3.2);
            var fill = Scene.Shape(colour, 0.75); var edge = Scene.Shape("3F7CA8", 0.9, true);
            fill.Sheet(20, 1, (u, v) => new V3((2 * u - 1) * radius, Curve(2 * u - 1) * v, 0));
            edge.Sheet(20, 1, (u, v) => new V3((2 * u - 1) * radius, Curve(2 * u - 1) + 0.0022 * v, -0.001));
            fill.Parent = edge.Parent = vessel;
            return (fill, edge);
        }
        protected static void SetMeniscus((Shape fill, Shape edge) m, double y, bool on = true)
        { m.fill.At = m.edge.At = new V3(0, y, 0); m.fill.Visible = m.edge.Visible = on; }
        protected const double Edge = 0.021;        // how far the liquid climbs up the glass
    }

    /// <summary>
    /// A magnifying glass that shows ions and molecules, with a key below it. Atoms have their usual model colours:
    /// oxygen red, hydrogen white, carbon grey, nitrogen blue, chlorine green, sodium and potassium purple.
    /// </summary>
    public class ParticleLens
    {
        const string O = "D7263D", H = "F3F4F6", C = "4B5563", N = "2F55E0";
        static readonly Dictionary<string, (double x, double y, double r, string colour)[]> kinds = new Dictionary<string, (double, double, double, string)[]>
        {
            ["H₃O⁺"] = new[] { (0, 0, 0.055, O), (0, 0.068, 0.034, H), (0.06, -0.034, 0.034, H), (-0.06, -0.034, 0.034, H) },
            ["OH⁻"] = new[] { (0, 0, 0.055, O), (0.066, 0.02, 0.034, H) },
            ["Cl⁻"] = new[] { (0.0, 0.0, 0.078, "22A652") },
            ["Na⁺"] = new[] { (0.0, 0.0, 0.052, "9254DE") },
            ["K⁺"] = new[] { (0.0, 0.0, 0.07, "7038B8") },
            ["NH₄⁺"] = new[] { (0, 0, 0.055, N), (0.045, 0.05, 0.032, H), (-0.045, 0.05, 0.032, H), (0.045, -0.05, 0.032, H), (-0.045, -0.05, 0.032, H) },
            ["NH₃"] = new[] { (0, 0, 0.055, N), (0, 0.068, 0.032, H), (0.06, -0.034, 0.032, H), (-0.06, -0.034, 0.032, H) },
            ["NO₃⁻"] = new[] { (0, 0, 0.045, N), (0, 0.082, 0.05, O), (0.071, -0.041, 0.05, O), (-0.071, -0.041, 0.05, O) },
            ["CO₃²⁻"] = new[] { (0, 0, 0.045, C), (0, 0.082, 0.05, O), (0.071, -0.041, 0.05, O), (-0.071, -0.041, 0.05, O) },
            ["HCO₃⁻"] = new[] { (0, 0, 0.045, C), (0, 0.082, 0.05, O), (0.071, -0.041, 0.05, O), (-0.071, -0.041, 0.05, O), (0.06, 0.105, 0.032, H) },
            ["CH₃COO⁻"] = new[] { (-0.085, 0, 0.052, C), (0, 0, 0.048, C), (0.045, 0.07, 0.05, O), (0.045, -0.07, 0.05, O) },
            ["CH₃COOH"] = new[] { (-0.085, 0, 0.052, C), (0, 0, 0.048, C), (0.045, 0.07, 0.05, O), (0.045, -0.07, 0.05, O), (0.108, -0.07, 0.034, H) },
        };

        class Bit { public string Kind; public double X, Y, VX, VY, Turn, Spin; }
        readonly List<Bit> bits = new List<Bit>();
        readonly List<Dot> dots;
        readonly List<Sign> key = new List<Sign>();
        readonly Random random = new Random(11);
        readonly V3 middle;
        string[] shown = new string[0];
        Bit pair; double until; string whole, plus, minus;
        const double Room = 0.86;
        readonly bool beside; readonly double size;

        /// <summary>The key is a row below the lens, or a column to its right.</summary>
        public ParticleLens(Scene scene, double x, double y, double z, double handle, bool keyBeside = false, double scale = 1)
        {
            beside = keyBeside; size = scale;
            middle = new V3(x, y, z); dots = scene.Dots;
            var glass = scene.Add("AcidLens", x, y, z); glass.Turn = new V3(0, 0, handle); glass.Scale = scale;
            for (int i = 0; i < 4; i++) { var s = scene.Label("", 0, 0, 0, 0.21 * scale); key.Add(s); }
        }

        /// <summary>Puts particles in the lens: name and number. The names make the key.</summary>
        public void Show(params (string kind, int count)[] what)
        {
            bits.Clear(); pair = null; whole = null; until = 1.5;
            foreach (var (kind, count) in what)
                for (int i = 0; i < count; i++)
                {
                    double a = random.NextDouble() * 2 * Math.PI, r = Room * Math.Sqrt(random.NextDouble());
                    bits.Add(new Bit { Kind = kind, X = r * Math.Cos(a), Y = r * Math.Sin(a), Turn = random.NextDouble() * 6.3, Spin = random.NextDouble() * 2 - 1 });
                }
            Key(what.Select(w => w.kind).ToArray());
        }

        void Key(string[] names)
        {
            shown = names;
            for (int i = 0; i < key.Count; i++) { key[i].Text = i < shown.Length ? shown[i] : ""; key[i].At = middle + (beside ? Spot(i) + new V3(0.6, 0, 0) : Spot(i) - V3.Up * 0.29) * size; }
        }

        V3 Spot(int i) => beside ? new V3(1.45, 0.75 - 0.36 * i, 0) : new V3((i - (shown.Length - 1) / 2.0) * 1.12, -1.36, 0);

        /// <summary>From time to time one molecule splits into two ions, which soon join again.</summary>
        public void Splits(string molecule, string positive, string negative) { whole = molecule; plus = positive; minus = negative; Key(new[] { molecule, positive, negative }); }

        public void Step(double dt)
        {
            if (whole != null && (until -= dt) <= 0)
            {
                if (pair == null)
                {
                    pair = bits.First(b => b.Kind == whole); pair.Kind = minus; until = 2.6;
                    bits.Add(new Bit { Kind = plus, X = pair.X * 0.8, Y = pair.Y * 0.8 + 0.1, VX = -pair.VX, VY = 0.5, Spin = 0.6 });
                }
                else { pair.Kind = whole; pair = null; bits.RemoveAt(bits.Count - 1); until = 1.6; }
            }
            dots.Clear();
            for (int i = 0; i < bits.Count; i++)
            {
                var b = bits[i];
                b.VX += (random.NextDouble() - 0.5) * 5 * dt; b.VY += (random.NextDouble() - 0.5) * 5 * dt;
                for (int j = 0; j < i; j++)
                {
                    var o = bits[j]; double dx = b.X - o.X, dy = b.Y - o.Y, d2 = dx * dx + dy * dy;
                    if (d2 > 0.04 || d2 < 1e-6) continue;
                    double push = (0.2 - Math.Sqrt(d2)) * 14 * dt / Math.Sqrt(d2);
                    b.VX += dx * push; b.VY += dy * push; o.VX -= dx * push; o.VY -= dy * push;
                }
                double speed = Math.Sqrt(b.VX * b.VX + b.VY * b.VY), most = 0.45;
                if (speed > most) { b.VX *= most / speed; b.VY *= most / speed; }
                b.X += b.VX * dt; b.Y += b.VY * dt; b.Turn += b.Spin * dt;
                double r = Math.Sqrt(b.X * b.X + b.Y * b.Y);
                if (r > Room) { b.X *= Room / r; b.Y *= Room / r; double out_ = (b.VX * b.X + b.VY * b.Y) / (Room * Room); if (out_ > 0) { b.VX -= 2 * out_ * b.X; b.VY -= 2 * out_ * b.Y; } }
                Draw(b.Kind, b.X, b.Y, b.Turn, i % 5 * 0.01);
            }
            for (int i = 0; i < shown.Length; i++) { var p = Spot(i); Draw(shown[i], p.X, p.Y, 0, 0); }
        }

        void Draw(string kind, double x, double y, double turn, double deep)
        {
            double c = Math.Cos(turn), s = Math.Sin(turn);
            foreach (var (bx, by, r, colour) in kinds[kind]) dots.Add(new Dot { At = middle + new V3(x + bx * c - by * s, y + bx * s + by * c, deep - 0.05) * size, Size = r * size, Alpha = 1, Colour = colour });
        }
    }

    /// <summary>
    /// A titration with the finely marked burette. The learner works the tap, goes close to the scale, and moves a red
    /// line to the bottom of the meniscus to take a reading.
    /// </summary>
    public abstract class BuretteExperiment : AcidsExperiment
    {
        protected Prop Burette;
        protected LabSlider Tap, Line;
        protected LabChoice View;
        /// <summary>The true burette reading in cm³, and the volume that has run out since the last fresh flask.</summary>
        public double Level { get; protected set; }
        public double Added { get; protected set; }
        /// <summary>What the learner read before this run.</summary>
        protected double FirstReading;
        protected (V3 at, double distance, double yaw, double pitch) BenchView, FlaskView;
        Shape stream, line, card;
        (Shape, Shape) meniscus;
        /// <summary>Labels that would be in the way close up.</summary>
        protected readonly List<Sign> BenchLabels = new List<Sign>();
        Emitter drops;
        double dropTimer, clock;
        string liquid;

        protected virtual bool CanPour => true;
        protected bool Open => Tap.Value > 0;
        /// <summary>Where drops land.</summary>
        protected abstract V3 Landing { get; }

        protected void AddBurette(double x, double y, string colour)
        {
            liquid = colour;
            Scene.Add("Stand", x)["Clamp"].Move = new V3(0, y + 1.75, 0);
            Burette = Scene.Add("FineBurette", x, y, 0);
            Burette.Liquid.Colour = colour; Burette.Liquid.Alpha = 0.6; Burette.Tap = "tap";
            meniscus = Meniscus(Burette, 0.0587, "8FC1E3");
            line = Scene.Shape("DC2626", 1, true); line.Parent = Burette;
            line.Tube(Enumerable.Range(0, 13).Select(i => (i * 14 - 84) * Math.PI / 180).Select(a => new V3(0.0795 * Math.Sin(a), 0, -0.0795 * Math.Cos(a))).ToList(), 0.0009, 5);
            card = Scene.Shape("EDF3F7", 1, true).Panel(0.6, 0.6);
            stream = Scene.Shape(colour, 0.7);
            drops = Scene.Emit(new Emitter { Size = 0.034, Colour = AcidBase.Blend(colour, "7FB4D8", 0.4), Alpha = 0.95, Gravity = 24, Life = 0.6 });
        }

        protected void AddTap()
        {
            Tap = Slider("tap", "Burette tap", 0, 10, 1, 0);
            Tap.Format = v => v == 0 ? "Closed" : v <= 2 ? "Drops" : v <= 5 ? "Slow stream" : "Open";
            Tap.Enabled = () => Level < 50 && !Busy && CanPour;
        }

        /// <summary>The names of the views. A third one is always the burette scale, with the red line to read it.</summary>
        protected void AddView(params string[] names)
        {
            Look();
            View = Choice("view", "View", names, () =>
            {
                Look();
                if (View.Index != 2) return;
                // Start the line near the meniscus, but never on it.
                double off = 0.4 + 0.1 * Random.Next(0, 5);
                Line.Set(Level > 1 && Random.Next(2) == 0 ? Level - off : Level + off);
                Message = "Your eye is level with the liquid. Move the red line to the bottom of the curve.";
            });
            if (names.Length < 3) return;
            Line = Slider("line", "My reading", 0, 50, 0.1, 0, "cm³");
            Line.Format = v => One(v) + " cm³";
            Line.Visible = () => View.Index == 2;
        }

        void Look()
        {
            int i = View?.Index ?? 0;
            if (i == 2) { var p = Burette.Place(new V3(0.01, Height(Level), 0)); Scene.Look(p.X, p.Y, p.Z, 0.52, 0, 0); }
            else { var v = i == 0 ? BenchView : FlaskView; Scene.Look(v.at.X, v.at.Y, v.at.Z, v.distance, v.yaw, v.pitch); }
        }

        /// <summary>Fills the burette. It is rarely exactly at zero.</summary>
        protected void Refill() { Level = FirstReading = Math.Round(0.1 * Random.Next(0, 13), 1); }

        double Height(double reading)
        {
            double y0 = Burette.Model.Anchors["Zero"].Y, y1 = Burette.Model.Anchors["Fifty"].Y;
            return y0 + (y1 - y0) * reading / 50;
        }

        double VolumeAt(double reading)
        {
            double y = Height(reading), low = 0, high = Burette.Model.Capacity;
            for (int i = 0; i < 30; i++) { double mid = (low + high) / 2; if (Burette.Model.LevelFor(mid) < y) low = mid; else high = mid; }
            return low;
        }

        protected void StepBurette(double dt)
        {
            clock += dt;
            double open = Level < 50 && !Busy && CanPour ? Tap.Value : 0;
            // One drop is 0,05 cm³. Wide open gives about 2 cm³ each second.
            if (open > 0 && open <= 2) { dropTimer += dt * open * 0.9; while (dropTimer >= 1) { dropTimer--; Run(0.05); } }
            else { dropTimer = 0; if (open > 2) Run(0.12 * Math.Pow(open - 2, 1.35) * dt); }
            if (Level >= 50 || !CanPour) Tap.Set(0);

            Burette.Liquid.Volume = VolumeAt(Level);
            Burette.Liquid.Colour = View != null && View.Index == 2 ? "9CC9E8" : liquid;
            Burette["Tap"].Turn = new V3(0, 0, 90 - 9 * open);
            SetMeniscus(meniscus, Height(Level));
            var tip = Burette.Anchor("Tip");
            drops.At = tip; drops.Rate = open > 0 && open <= 2 ? open * 0.9 : 0; drops.Ceiling = double.PositiveInfinity; drops.Floor = Landing.Y;
            drops.Life = Math.Sqrt(2 * Math.Max(0.05, tip.Y - Landing.Y) / 24);
            stream.Visible = false;
            if (open > 2) Pour(stream, tip, Landing, 0.006 + open * 0.0012, liquid);

            bool close = View != null && View.Index == 2;
            line.Visible = card.Visible = close;
            foreach (var label in BenchLabels) label.Visible = View == null || View.Index == 0;
            if (close)
            {
                line.At = new V3(0, Height(Line.Value), 0);
                card.At = Burette.Place(new V3(0, Height(Level), 0.13));
                Look();
            }
        }

        void Run(double v) { v = Math.Min(v, 50 - Level); Level += v; Added += v; }

        /// <summary>The learner's reading, or null after a message that says what is wrong with it.</summary>
        protected double? TakeReading()
        {
            if (Open) { Message = "Close the tap before you read the burette."; return null; }
            if (View.Index != 2) { Message = "Read the scale first: choose the view “Burette scale” and move the red line."; return null; }
            double off = Line.Value - Level;
            if (Math.Abs(off) <= 0.16) return Line.Value;
            Message = off > -0.42 && off < 0 ? "That is the top edge of the curve. Read the bottom of the curve." : "The red line is not at the bottom of the curve yet.";
            return null;
        }
    }
}
