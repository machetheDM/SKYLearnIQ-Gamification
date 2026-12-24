using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>What the acids exam problems share: a story told in named steps, and ways to write numbers.</summary>
    public abstract class AcidsProblem : ExamProblem
    {
        public sealed override string Topic => "Acids and bases";
        public sealed override string Subject => "Chemistry";
        protected const string Conc = "mol·dm⁻³";

        (double time, string name, string say)[] parts = new (double, string, string)[0];
        double[] starts = new double[0];
        bool telling = true; int told = -1;

        /// <summary>A timeline made of steps. While the learner plays it or moves the slider, each step says its own words.</summary>
        protected void Story(params (double time, string name, string say)[] parts)
        {
            this.parts = parts; starts = new double[parts.Length + 1];
            for (int i = 0; i < parts.Length; i++) starts[i + 1] = starts[i] + parts[i].time;
            Timeline(starts[parts.Length]);
            void Tells(Action act) { telling = true; told = -1; act(); }
            var play = (LabButton)Controls.Find(c => c.Id == "play"); var press = play.Press; play.Press = () => Tells(press);
            var time = (LabSlider)Controls.Find(c => c.Id == "time"); var move = time.Changed; time.Changed = () => Tells(move);
            time.Label = "Step"; time.Format = v => { int i = At(v); return $"{i + 1}. {parts[i].name}"; };
            Message = parts[0].say; told = 0;
        }

        int At(double t) { int i = 0; while (i < parts.Length - 1 && t >= starts[i + 1] - 1e-6) i++; return i; }
        /// <summary>The step that the scene is in, from 0.</summary>
        protected int StepNow => At(Now);
        /// <summary>How far a step has gone, from 0 to 1.</summary>
        protected double Part(int i) => Clamp((Now - starts[i]) / parts[i].time);
        /// <summary>Part of a step, from 0 to 1 while the step goes from a to b. It starts and stops gently.</summary>
        protected double Part(int i, double a, double b) { double k = Clamp((Part(i) - a) / (b - a)); return k * k * (3 - 2 * k); }
        protected static double Clamp(double k) => Math.Min(1, Math.Max(0, k));
        /// <summary>Call this at the end of Pose: it says what the step is about.</summary>
        protected void Tell() { if (!telling || parts.Length == 0 || told == StepNow) return; told = StepNow; Message = parts[told].say; }

        /// <summary>For Show and Prove: stops the story at a point of a step, from 0 to 1.</summary>
        protected Action See(int step, double at, string say, Action also = null) => Freeze(() => { telling = false; return starts[step] + parts[step].time * Math.Min(at, 0.9999); }, say, also);
        /// <summary>For Show and Prove: plays from the start of one step to the end of another.</summary>
        protected Action Watch(int from, int to, string say, Action also = null) => Run(() => { telling = false; return starts[from]; }, () => starts[to + 1] - (to + 1 < parts.Length ? 1e-4 : 0), say, also);
        /// <summary>For Show and Prove when nothing has to move.</summary>
        protected static Action Do(params Action[] all) => () => { foreach (var a in all) a(); };

        /// <summary>A number with all its decimals, as a reading is written: 24,0 and not 24.</summary>
        protected static string Fix(double v, int places)
        {
            string s = Num(v, places); if (places <= 0) return s;
            int comma = s.IndexOf(','); if (comma < 0) { s += ","; comma = s.Length - 1; }
            return s.PadRight(comma + 1 + places, '0');
        }

        /// <summary>A number in scientific notation, such as 2,51 × 10⁻³.</summary>
        protected static string Sci(double v, int places = 2)
        {
            if (v == 0) return "0";
            int power = (int)Math.Floor(Math.Log10(Math.Abs(v)) + 1e-9); double front = Math.Round(v / Math.Pow(10, power), places);
            if (Math.Abs(front) >= 10) { front /= 10; power++; }
            string up = string.Concat(power.ToString().Select(c => c == '-' ? '⁻' : "⁰¹²³⁴⁵⁶⁷⁸⁹"[c - '0']));
            return $"{Num(front, places)} × 10{up}";
        }

        /// <summary>Moves a prop along a low arch from one place to another.</summary>
        protected static void Carry(Prop p, V3 from, V3 to, double k, double lift = 0) => p.At = V3.Lerp(from, to, k) + V3.Up * (lift * 4 * k * (1 - k));

        /// <summary>A stream of liquid that falls from one point to another.</summary>
        protected static void Pour(Shape stream, bool on, V3 from, V3 to, string colour, double radius = 0.03)
        {
            stream.Visible = on; if (!on) return;
            stream.Colour = colour; stream.Alpha = 0.75;
            stream.Tube(Enumerable.Range(0, 7).Select(i => i / 6.0).Select(t => new V3(from.X + (to.X - from.X) * Math.Sqrt(t), from.Y + (to.Y - from.Y) * t, from.Z + (to.Z - from.Z) * Math.Sqrt(t))).ToList(), radius, 7);
        }

        /// <summary>
        /// Picks up a small beaker, empties it into another vessel and puts it back, as k goes from 0 to 1. Returns how
        /// much has been poured, from 0 to 1. The beaker ends up on the left of the vessel's mouth.
        /// </summary>
        protected static double Empty(Prop small, V3 home, Prop into, double k, double volume, Shape stream)
        {
            double Eased(double a, double b) { double t = Clamp((k - a) / (b - a)); return t * t * (3 - 2 * t); }
            var mouth = into.Anchor("Mouth"); var over = mouth + new V3(-0.62, 0.02, 0);
            double there = Eased(0, 0.25) - Eased(0.82, 1), tilt = Eased(0.2, 0.7) - Eased(0.78, 0.92), poured = Clamp((k - 0.36) / 0.4);
            Carry(small, home, over, there, 0.35); small.Turn = new V3(0, 0, -84 * tilt);
            small.Liquid.Volume = volume * (1 - poured);
            Pour(stream, poured > 0.01 && poured < 0.99, small.Place(new V3(0.27, 0.69, 0)), into.Surface, small.Liquid.Colour, 0.028);
            return poured;
        }

        /// <summary>
        /// A pipette takes a sample from one place, lets it run out at another and goes back, as k goes from 0 to 1. Its
        /// tip dips at the first point and drains at the second. Returns how much it has taken and given, from 0 to 1.
        /// </summary>
        protected static (double taken, double given) Pipette(Prop pipette, V3 rest, V3 dip, V3 drain, double k, double volume, string colour, double high)
        {
            double Eased(double a, double b) { double t = Clamp((k - a) / (b - a)); return t * t * (3 - 2 * t); }
            double taken = Eased(0.16, 0.34), given = Eased(0.62, 0.82);
            V3 up = new V3(dip.X, high, dip.Z), across = new V3(drain.X, high, drain.Z);
            V3 at = k < 0.14 ? V3.Lerp(V3.Lerp(rest, up, Eased(0, 0.09)), dip, Eased(0.08, 0.14)) : V3.Lerp(dip, up, Eased(0.35, 0.44));
            if (k > 0.44) at = V3.Lerp(V3.Lerp(up, across, Eased(0.44, 0.56)), drain, Eased(0.54, 0.62));
            if (k > 0.83) at = V3.Lerp(V3.Lerp(drain, across, Eased(0.83, 0.9)), rest, Eased(0.88, 1));
            pipette.At = at; pipette.Liquid.Colour = colour; pipette.Liquid.Alpha = 0.75; pipette.Liquid.Volume = Math.Max(0, volume * (taken - given));
            return (taken, given);
        }
    }

    /// <summary>
    /// The mole board. Each bead is a fixed number of moles. One row stands on the board, and the beads of the other
    /// substance come and pair with it until one of the two runs out. Pairs that reacted turn pale.
    /// </summary>
    public class AcidsMoles
    {
        public const string Acid = "DC2626", Base = "2563EB", Titrant = "7C3AED", Ink = "0F172A";
        /// <summary>The pale colour of a bead that has reacted.</summary>
        public static string Used(string colour) => AcidBase.Blend(colour, "D5DDE6", 0.68);

        /// <summary>One kind of particle that pairs with the top row.</summary>
        public class Team
        {
            public int Units, Links = 1;            // how many, and how many beads of the top row each one takes
            public string Colour = Base, Core;      // the beads, and what holds them together (null for none)
            public bool Lump;                       // one wide lump instead of separate beads, for a carbonate
            public double Go;                       // 0 to 1: how far the reaction has gone
            public V3 From;                         // where they come from, on the bench
        }

        class Bracket { public Shape Shape; public Sign Text; }
        readonly Scene scene; readonly Prop board; readonly List<Bracket> brackets = new List<Bracket>();
        readonly Sign key; readonly double middle;
        Shape cover; Sign coverText;
        const double Wide = 4.9;
        double pitch = 0.245, left; int slots = 20;

        public AcidsMoles(Scene scene, double x, double z)
        {
            this.scene = scene; board = scene.Add("AcidsBoard", x, 0, z); middle = board.Model.Anchors["Face"].Y;
            key = Words("", 0.18, "64748B"); key.At = Local(0, -1.08);
        }

        V3 Local(double u, double v, double front = 0.06) => new V3(u, middle + v, -front);
        Sign Words(string text, double size, string colour)
        {
            var s = new Sign { Id = "t" + (scene.Signs.Count + 1), Text = text, Size = size, Colour = colour, Parent = board };
            scene.Signs.Add(s); return s;
        }

        /// <summary>Starts a new picture: how many places the rows have, and what one bead means.</summary>
        public void Begin(int slots, string key)
        {
            this.slots = slots; pitch = Math.Min(0.3, Wide / slots); left = -pitch * slots / 2; this.key.Text = key;
            foreach (var b in brackets) b.Shape.Visible = b.Text.Visible = false;
            if (cover != null) cover.Visible = coverText.Visible = false;
        }

        /// <summary>Shows or hides the whole board. Draw no rows while it is hidden.</summary>
        public void Show(bool on)
        {
            board.Visible = key.Visible = on; if (on) return;
            foreach (var b in brackets) b.Shape.Visible = b.Text.Visible = false;
            if (cover != null) cover.Visible = coverText.Visible = false;
        }

        /// <summary>A row of beads of several colours in which nothing reacts.</summary>
        public void Row(params (int count, string colour)[] beads)
        {
            int i = 0;
            foreach (var (count, colour) in beads) for (int k = 0; k < count; k++) Bead(Spot(i++, 0.44), colour, Size);
        }

        /// <summary>Hides some places of the row behind a card with a question on it.</summary>
        public void Cover(double from, double to, string text)
        {
            if (cover == null)
            {
                cover = scene.Shape("DBE7F5", 1, true).Panel(1, 0.62); cover.Parent = board;
                coverText = Words("", 0.23, "1D4ED8");
            }
            double u = left + (from + to) / 2 * pitch;
            cover.Visible = coverText.Visible = true; cover.Scale = new V3((to - from) * pitch, 1, 1); cover.At = Local(u, 0.33, 0.3); coverText.At = Local(u, 0.33, 0.31); coverText.Text = text;
        }

        double Size => Math.Min(0.115, pitch * 0.44);
        V3 Spot(double slot, double v) => board.Place(Local(left + (slot + 0.5) * pitch, v, 0.16));
        void Bead(V3 at, string colour, double size, double alpha = 1) => scene.Dots.Add(new Dot { At = at, Size = size, Colour = colour, Alpha = alpha });

        /// <summary>The top row: the beads that wait to react. Links and core join them in groups, such as the 2 H⁺ of H₂SO₄.</summary>
        public void Top(int beads, string colour, int links, string core, params Team[] teams)
        {
            double top = 0.44, low = top - Size * 2.05, size = Size;
            var done = new double[Math.Max(beads, 1)];
            int next = 0;
            foreach (var t in teams)
                for (int u = 0; u < t.Units; u++)
                {
                    double own = Math.Min(1, Math.Max(0, t.Go * (t.Units + 2) - u) / 3), k = own * own * (3 - 2 * own);
                    bool partner = next + t.Links <= beads;
                    double fade = partner ? Math.Max(0, (own - 0.85) / 0.15) : 0;
                    var from = t.From + new V3((u % 5 - 2) * 0.09, (u % 3) * 0.1, 0);
                    if (t.Go > 0)
                    {
                        V3 Way(double slot, double v) => V3.Lerp(from + new V3((slot - next) * size * 1.6, 0, 0), Spot(slot, v), k) + V3.Up * (0.5 * k * (1 - k));
                        double show = Math.Min(1, own * 6);
                        if (show > 0)
                        {
                            string body = AcidBase.Blend(t.Colour, Used(t.Colour), fade);
                            double mid = next + (t.Links - 1) / 2.0;
                            if (t.Lump)
                                for (int q = 0; q <= 4; q++) Bead(Way(mid + (q - 2) * 0.24 * t.Links / 2.0, low - 0.01), body, size * (q == 0 || q == 4 ? 0.8 : 1) * show);
                            else
                                for (int q = 0; q < t.Links; q++) Bead(Way(next + q, low), body, size * show);
                            if (t.Core != null) Bead(Way(mid, low - size * 0.95) + new V3(0, 0, -0.03), AcidBase.Blend(t.Core, Used(t.Core), fade), size * 0.72 * show);
                        }
                    }
                    for (int q = 0; q < t.Links && partner; q++) done[next + q] = fade;
                    next += t.Links;
                }
            for (int i = 0; i < beads; i++) Bead(Spot(i, top), AcidBase.Blend(colour, Used(colour), done[i]), size);
            if (core != null) for (int i = 0; i + links <= beads; i += links) Bead(Spot(i + (links - 1) / 2.0, top + size * 0.95) + new V3(0, 0, -0.03), AcidBase.Blend(core, Used(core), Enumerable.Range(i, links).Min(q => done[q])), size * 0.72);
        }

        /// <summary>A bracket over or under some places of the row, with words. Text may have two lines.</summary>
        public void Span(int n, double from, double to, bool above, string text, string colour)
        {
            while (brackets.Count <= n)
            {
                var s = scene.Shape(Ink, 1, true); s.Parent = board;
                s.Set(new[] { new V3(-0.5, 0, 0), new V3(-0.5, 0.03, 0), new V3(0.5, 0.03, 0), new V3(0.5, 0, 0), new V3(-0.5, 0, 0), new V3(-0.5, -0.09, 0), new V3(-0.488, -0.09, 0), new V3(-0.488, 0, 0), new V3(0.488, 0, 0), new V3(0.488, -0.09, 0), new V3(0.5, -0.09, 0), new V3(0.5, 0, 0) },
                    new[] { 0, 1, 2, 0, 2, 3, 4, 7, 6, 4, 6, 5, 8, 11, 10, 8, 10, 9 });
                brackets.Add(new Bracket { Shape = s, Text = Words("", 0.25, Ink) });
            }
            var b = brackets[n]; bool on = to - from > 0.01;
            b.Shape.Visible = b.Text.Visible = on; if (!on) return;
            double u = left + (from + to) / 2 * pitch, v = above ? 0.7 : -0.04;
            b.Shape.At = Local(u, v); b.Shape.Scale = new V3((to - from) * pitch - 0.05, above ? 1 : -1, 1); b.Shape.Colour = colour;
            b.Text.At = Local(u, above ? v + 0.23 : v - 0.44); b.Text.Text = text; b.Text.Colour = colour;
        }
    }

    /// <summary>
    /// A magnifying glass over one drop of a solution. It shows a few of the particles, with a key. The numbers can
    /// change while the learner watches: particles that react shrink away. Atoms have their usual model colours.
    /// </summary>
    public class AcidsDrop
    {
        const string O = "D7263D", H = "F3F4F6", C = "4B5563", N = "2F55E0", S = "EAB308";
        static readonly Dictionary<string, (double x, double y, double r, string colour)[]> kinds = new Dictionary<string, (double, double, double, string)[]>
        {
            ["H₂O"] = new[] { (0, 0, 0.055, O), (0.05, 0.042, 0.034, H), (-0.05, 0.042, 0.034, H) },
            ["H₃O⁺"] = new[] { (0, 0, 0.055, O), (0, 0.068, 0.034, H), (0.06, -0.034, 0.034, H), (-0.06, -0.034, 0.034, H) },
            ["OH⁻"] = new[] { (0, 0, 0.055, O), (0.066, 0.02, 0.034, H) },
            ["Cl⁻"] = new[] { (0.0, 0.0, 0.078, "22A652") },
            ["Na⁺"] = new[] { (0.0, 0.0, 0.052, "9254DE") },
            ["K⁺"] = new[] { (0.0, 0.0, 0.07, "7038B8") },
            ["Ba²⁺"] = new[] { (0.0, 0.0, 0.072, "0D9488") },
            ["SO₄²⁻"] = new[] { (0, 0, 0.05, S), (0.055, 0.055, 0.048, O), (-0.055, 0.055, 0.048, O), (0.055, -0.055, 0.048, O), (-0.055, -0.055, 0.048, O) },
            ["NH₄⁺"] = new[] { (0, 0, 0.055, N), (0.045, 0.05, 0.032, H), (-0.045, 0.05, 0.032, H), (0.045, -0.05, 0.032, H), (-0.045, -0.05, 0.032, H) },
            ["NH₃"] = new[] { (0, 0, 0.055, N), (0, 0.068, 0.032, H), (0.06, -0.034, 0.032, H), (-0.06, -0.034, 0.032, H) },
            ["CH₃COO⁻"] = new[] { (-0.085, 0, 0.052, C), (0, 0, 0.048, C), (0.045, 0.07, 0.05, O), (0.045, -0.07, 0.05, O) },
            ["CH₃COOH"] = new[] { (-0.085, 0, 0.052, C), (0, 0, 0.048, C), (0.045, 0.07, 0.05, O), (0.045, -0.07, 0.05, O), (0.108, -0.07, 0.034, H) },
        };

        class Bit { public string Kind; public double X, Y, VX, VY, Turn, Spin, Size; public bool Gone; }
        readonly List<Bit> bits = new List<Bit>();
        readonly Scene scene; readonly Prop glass; readonly Sign[] key = new Sign[4];
        readonly Random random = new Random(11);
        readonly double size; readonly bool beside;
        string[] shown = new string[0];
        const double Room = 0.85;

        public AcidsDrop(Scene scene, double x, double y, double z, double handle, double size = 1, bool keyBeside = false)
        {
            this.scene = scene; this.size = size; beside = keyBeside;
            glass = scene.Add("AcidLens", x, y, z); glass.Turn = new V3(0, 0, handle); glass.Scale = size;
            for (int i = 0; i < key.Length; i++) key[i] = scene.Label("", x, y, z, 0.22 * size);
        }

        /// <summary>The particles in the key, if they are not simply the ones in view, and how far apart they stand.</summary>
        public string[] Key; public double Gap = 0.8;
        /// <summary>Gives ions a glow, pink for positive and blue for negative, so that they stand out between molecules.</summary>
        public bool Glow;
        string[] Named => Key ?? shown;

        public V3 At { get => glass.At; set => glass.At = value; }
        public bool Visible { get => glass.Visible; set => glass.Visible = value; }
        /// <summary>How many of one kind are in view.</summary>
        public int Count(string kind) => bits.Count(b => b.Kind == kind && !b.Gone);

        /// <summary>The particles that should be in view now. Call it as often as you like.</summary>
        public void Set(params (string kind, int count)[] what)
        {
            shown = what.Select(w => w.kind).ToArray();
            foreach (var b in bits) if (Array.IndexOf(shown, b.Kind) < 0) b.Gone = true;
            foreach (var (kind, count) in what)
            {
                int have = Count(kind);
                for (; have < count; have++)
                {
                    double a = random.NextDouble() * 2 * Math.PI, r = Room * Math.Sqrt(random.NextDouble());
                    bits.Add(new Bit { Kind = kind, X = r * Math.Cos(a), Y = r * Math.Sin(a), Turn = random.NextDouble() * 6.3, Spin = random.NextDouble() * 2 - 1 });
                }
                for (; have > count; have--) bits.Last(b => b.Kind == kind && !b.Gone).Gone = true;
            }
        }

        public void Step(double dt)
        {
            for (int i = 0; i < key.Length; i++) { key[i].Text = i < Named.Length ? Named[i] : ""; key[i].Visible = Visible; key[i].At = At + (beside ? Spot(i) + new V3(0.52, 0, 0) : Spot(i) - V3.Up * 0.3) * size; }
            bits.RemoveAll(b => (b.Size = Math.Min(1, Math.Max(0, b.Size + (b.Gone ? -3 : 3) * dt))) <= 0 && b.Gone);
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
                if (r > Room) { b.X *= Room / r; b.Y *= Room / r; double away = (b.VX * b.X + b.VY * b.Y) / (Room * Room); if (away > 0) { b.VX -= 2 * away * b.X; b.VY -= 2 * away * b.Y; } }
                Draw(b.Kind, b.X, b.Y, b.Turn, i % 5 * 0.01, b.Size);
            }
            for (int i = 0; i < Named.Length; i++) { var p = Spot(i); Draw(Named[i], p.X, p.Y, 0, 0, 1.15); }
        }

        V3 Spot(int i) => beside ? new V3(1.4, 0.6 - 0.4 * i, 0) : new V3((i - (Named.Length - 1) / 2.0) * Gap, -1.32, 0);

        void Draw(string kind, double x, double y, double turn, double deep, double grown)
        {
            if (!Visible || grown <= 0.01) return;
            double c = Math.Cos(turn), s = Math.Sin(turn);
            if (Glow && (kind.EndsWith("⁺") || kind.EndsWith("⁻"))) scene.Dots.Add(new Dot { At = At + new V3(x, y, deep + 0.02) * size, Size = 0.15 * size * grown, Alpha = 0.55, Colour = kind.EndsWith("⁺") ? "FB7185" : "60A5FA", Bright = true });
            foreach (var (bx, by, r, colour) in kinds[kind]) scene.Dots.Add(new Dot { At = At + new V3(x + (bx * c - by * s) * grown, y + (bx * s + by * c) * grown, deep - 0.05) * size, Size = r * size * grown, Alpha = 1, Colour = colour });
        }
    }

    /// <summary>A burette in its stand, drawn smaller than in the lab so that the mole board fits beside it.</summary>
    public class AcidsBurette
    {
        public readonly Prop Prop, Stand;
        readonly Shape stream; readonly Emitter drops; readonly string colour;

        public AcidsBurette(Scene scene, double x, double y, double z, double scale, string colour)
        {
            this.colour = colour;
            Stand = scene.Add("Stand", x, 0, z); Stand.Scale = scale; Stand["Clamp"].Move = new V3(0, y / scale + 1.75, 0);
            Prop = scene.Add("Burette", x, y, z); Prop.Scale = scale; Prop.Liquid.Colour = colour; Prop.Liquid.Alpha = 0.7; Prop.Tap = "play";
            stream = scene.Shape(colour, 0.7);
            drops = scene.Emit(new Emitter { Size = 0.034, Colour = AcidBase.Blend(colour, "7FB4D8", 0.4), Alpha = 0.95, Gravity = 24, Life = 0.3 });
        }

        /// <summary>The scale reading in cm³, and whether it runs: 0 closed, below 0,5 in drops, otherwise in a stream that ends at the landing point.</summary>
        public void Set(double reading, double open, V3 landing)
        {
            double y0 = Prop.Model.Anchors["Zero"].Y, y1 = Prop.Model.Anchors["Fifty"].Y, y = y0 + (y1 - y0) * reading / 50, low = 0, high = Prop.Model.Capacity;
            for (int i = 0; i < 30; i++) { double mid = (low + high) / 2; if (Prop.Model.LevelFor(mid) < y) low = mid; else high = mid; }
            Prop.Liquid.Volume = low;
            Prop["Tap"].Turn = new V3(0, 0, 90 - 80 * Math.Min(1, open));
            var tip = Prop.Anchor("Tip");
            stream.Visible = open >= 0.5;
            if (stream.Visible) stream.Tube(new[] { tip, V3.Lerp(tip, landing, 0.5), landing }, 0.014, 6);
            drops.At = tip; drops.Rate = open > 0 && open < 0.5 ? 6 : 0; drops.Floor = landing.Y; drops.Life = Math.Sqrt(2 * Math.Max(0.03, tip.Y - landing.Y) / 24);
        }
    }

    /// <summary>
    /// A solution is made up in a volumetric flask, a pipette takes a sample of it to a conical flask, and an acid runs
    /// in from a burette. The mole board stands behind.
    /// </summary>
    public abstract class AcidsTitration : AcidsProblem
    {
        protected const double Made = 250;                      // cm³ in the volumetric flask
        protected AcidsMoles Board; protected AcidsBurette Burette;
        protected Prop Flask, Volumetric; Prop pipette, bottle; Shape stream;
        protected static readonly V3 Here = new V3(0.35, 0, -0.1), Under = new V3(2.5, 0.02, 0), VolumetricAt = new V3(-1.5, 0, 0);
        static readonly V3 bottleHome = new V3(-0.65, 0, 0.6);

        protected void Rig()
        {
            Scene.Look(-0.4, 2.62, 0, 10.1, 3, 7);
            Board = new AcidsMoles(Scene, -1.2, 1.25);
            Burette = new AcidsBurette(Scene, Under.X, 1.24, 0, 0.75, "E8F1F8"); Scene.Add("Tile", Under.X, 0, 0).Scale = 0.85;
            Flask = Scene.Add("Flask", Here.X, Here.Y, Here.Z); Flask.Scale = 0.88; Flask.Liquid.Alpha = 0.75; Flask.Tap = "play";
            Volumetric = Scene.Add("MeasuringFlask", VolumetricAt.X, 0, VolumetricAt.Z); Volumetric.Scale = 0.85; Volumetric["Stopper"].Visible = false; Volumetric.Tap = "play"; Volumetric.Liquid.Alpha = 0.7;
            pipette = Scene.Add("Pipette"); pipette.Scale = 0.6; pipette.Tap = "play";
            bottle = Scene.Add("WashBottle", bottleHome.X, 0, bottleHome.Z); Scene.Display(bottle, "Label", 0.12).Text = "Distilled\nwater";
            stream = Scene.Shape("CFE6F3", 0.7);
        }

        /// <summary>The wash bottle fills the volumetric flask as k goes from 0 to 1. Returns how much water has gone in, from 0 to 1.</summary>
        protected double Fill(double k)
        {
            double Eased(double a, double b) { double t = Clamp((k - a) / (b - a)); return t * t * (3 - 2 * t); }
            double w = Clamp((k - 0.25) / 0.55);
            var tip = bottle.Model.Anchors["Tip"]; Carry(bottle, bottleHome, Volumetric.Anchor("Mouth") + new V3(-tip.X, 0.12 - tip.Y, 0), Eased(0, 0.2) - Eased(0.85, 1), 0.2);
            Pour(stream, w > 0.01 && w < 0.99, bottle.Anchor("Tip"), Volumetric.Surface, "CFE6F3", 0.02);
            return w;
        }

        /// <summary>A pipette carries liquid from one place to another. It is out of sight when it has nothing to do.</summary>
        protected (double taken, double given) Transfer(double k, V3 dip, V3 drain, double volume, string colour)
        {
            pipette.Visible = k > 0 && k < 1;
            return Pipette(pipette, new V3(dip.X, 2.3, dip.Z), dip, drain, k, volume, colour, 2.05);
        }

        /// <summary>Moves the conical flask under the burette and lets acid run in. Returns the volume that has run in.</summary>
        protected double Titrate(double move, double run, double start, double volume)
        {
            Carry(Flask, Here, Under, move, 0.15);
            Burette.Set(start + volume * run, run <= 0 || run >= 1 ? 0 : run > 0.93 ? 0.3 : 1, Flask.Surface + V3.Up * 0.02);
            return volume * run;
        }
    }
}
