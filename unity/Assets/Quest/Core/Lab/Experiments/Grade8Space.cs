using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>What the Grade 8 space and life activities share: a board with a night sky and light words, or a white board.</summary>
    public abstract class Grade8Scene : Experiment, IGrade8
    {
        protected const string Pale = "E2E8F0", Soft = "94A3B8", Gold = "FCD34D";
        AtpForcesBoard board; Grade8Ink pen; protected Shape Stars { get; private set; }
        public override string Subject => "Physics";

        string ink = Pale;
        /// <summary>A white board with dark words.</summary>
        protected void Paper() { ink = "0F172A"; Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); pen = new Grade8Ink(Scene, board); }
        protected void Sky(int stars = 90)
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); pen = new Grade8Ink(Scene, board); var night = Pen("0B1026", 0.01); night.Panel(13.4, 7.6); night.At = board.At(0, 0, 0.01);
            var r = new Random(41); Stars = Pen("64748B", 0.015); Specks(Stars, Enumerable.Range(0, stars).Select(_ => (new V3(r.NextDouble() * 13 - 6.5, r.NextDouble() * 7.2 - 3.6, 0), 0.018 + 0.02 * r.NextDouble())));
        }
        protected Shape Pen(string colour, double front = 0.03) => pen.New(colour, front);
        protected Shape Disc(string colour, double r, double x, double y, double front = 0.03) => pen.Disc(colour, r, x, y, front);
        protected Sign Words(string text, double x, double y, double size, string colour = "") => board.Words(text, x, y, size, colour == "" ? ink : colour);
        protected V3 At(double x, double y, double front = 0.05) => board.At(x, y, front);
        protected void Ball(double x, double y, double size, string colour, bool bright = false, double front = 0.2) => Scene.Dots.Add(new Dot { At = board.At(x, y, front), Size = size, Alpha = 1, Colour = colour, Bright = bright });
        /// <summary>Many small squares in one surface: stars, or a belt of rocks.</summary>
        protected static void Specks(Shape s, IEnumerable<(V3 at, double half)> all)
        {
            var p = new List<V3>(); var t = new List<int>(); foreach (var (c, h) in all) { int o = p.Count; p.AddRange(new[] { c + new V3(-h, 0, 0), c + new V3(0, h, 0), c + new V3(h, 0, 0), c + new V3(0, -h, 0) }); t.AddRange(new[] { o, o + 1, o + 2, o, o + 2, o + 3 }); } s.Set(p, t);
        }
        protected static void Rect(Shape s, double x0, double y0, double x1, double y1) => s.Fill(new[] { new V3(x0, y0, 0), new V3(x0, y1, 0), new V3(x1, y1, 0), new V3(x1, y0, 0) }, new V3(0, 0, -1));
        protected void Camera() { bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); }
        protected static string Cap(string t) => char.ToUpperInvariant(t[0]) + t.Substring(1);
    }

    /// <summary>
    /// Grade 8, the Solar System: the planets in order, the belt, Pluto and a comet, the planet table and the reasons. It is 22 % of the marks of the
    /// November papers of 2022 to 2025, and a quarter of that is listing (see docs/natural-sciences-grade-8-plan.md). The values are those of the NASA
    /// planetary fact sheet, rounded.
    /// </summary>
    public class SolarSystem : Grade8Scene
    {
        public class Planet { public string Name, Colour, Moons, Note; public double Away, Wide, Days, Warm, Size; public bool Rocky; public double Years => Days / 365.2; }
        /// <summary>Away is in million kilometres, Wide in kilometres, and Warm is the mean temperature in degrees Celsius.</summary>
        public static readonly Planet[] All =
        {
            new Planet { Name = "Mercury", Colour = "A8A29E", Away = 58, Wide = 4900, Days = 88, Warm = 167, Moons = "0", Size = 0.09, Rocky = true, Note = "It is closest to the Sun, and has almost no atmosphere." },
            new Planet { Name = "Venus", Colour = "FDE68A", Away = 108, Wide = 12100, Days = 224.7, Warm = 464, Moons = "0", Size = 0.13, Rocky = true, Note = "It is the hottest planet: its thick atmosphere traps the heat." },
            new Planet { Name = "Earth", Colour = "3B82F6", Away = 150, Wide = 12800, Days = 365.2, Warm = 15, Moons = "1", Size = 0.135, Rocky = true, Note = "It is the only planet where we know of life." },
            new Planet { Name = "Mars", Colour = "EF4444", Away = 228, Wide = 6800, Days = 687, Warm = -65, Moons = "2", Size = 0.1, Rocky = true, Note = "It is red because of rust in its soil." },
            new Planet { Name = "Jupiter", Colour = "D6A77A", Away = 779, Wide = 143000, Days = 4331, Warm = -110, Moons = "more than 90", Size = 0.27, Note = "It is the largest planet. Its red spot is a huge storm." },
            new Planet { Name = "Saturn", Colour = "EAD7A4", Away = 1432, Wide = 120500, Days = 10747, Warm = -140, Moons = "more than 270", Size = 0.24, Note = "Its wide rings are made of ice and rock." },
            new Planet { Name = "Uranus", Colour = "67E8F9", Away = 2867, Wide = 51100, Days = 30589, Warm = -195, Moons = "more than 25", Size = 0.19, Note = "It spins on its side." },
            new Planet { Name = "Neptune", Colour = "2563EB", Away = 4515, Wide = 49500, Days = 59800, Warm = -200, Moons = "16", Size = 0.19, Note = "It is the furthest planet, with the strongest winds." }
        };
        static readonly double[] Path = { 0.62, 0.93, 1.25, 1.56, 2.2, 2.57, 2.92, 3.24 }; const double Cx = -2.95, Belt = 1.88, Far = 3.52;
        public static readonly string[] Kinds = { "Explore", "Read the table", "Explain" }; static readonly string[] Others = { "Asteroid belt", "Pluto", "Comet" };
        LabChoice kind, look; Grade8Trail trail; Shape orbits, chosen, belt, kuiper, sun, tail, ring, grid; Sign name, note, note2, sunName; readonly Sign[] heads = new Sign[6], facts = new Sign[6]; Sign[,] table; double years; int round;
        public Grade8Trail Trail => trail; bool Exploring => kind.Index == 0; bool Tabled => kind.Index == 1;

        public override string Id => "solar-system";
        public override string Title => "The Solar System: planets, belts and a comet";
        public override string Topic => "The Solar System";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Know the planets in their order from the Sun, read a planet table, and find out how the distance from the Sun changes the length of a year.";
        public override string[] Method => new[] { "Choose each planet, from Mercury to Neptune. Say the order to yourself.", "Record four planets or more. Compare the distance with the length of the year.", "Look at the asteroid belt, Pluto and the comet.", "Choose Read the table, and answer from the table on the board.", "Choose Explain, and give the reasons." };
        public override (string, string)[] Variables => new[] { ("Independent", "The distance of the planet from the Sun"), ("Dependent", "The time for one orbit: the length of its year"), ("Controlled", "All the planets orbit the same star, the Sun") };
        public override string[] Safety => new[] { "Never look at the Sun, and never through a telescope or binoculars: it blinds you." };
        public override string Model => "One year of the Earth takes six seconds here, and the planets move at their true speeds compared with each other. The sizes and the distances are not to scale: if the Sun were as large as a soccer ball, the Earth would be a small bead about 24 metres away.";

        protected override void Build()
        {
            Sky(); orbits = Pen("475569", 0.02); Draw(orbits, Path.SelectMany(r => Ring(Cx, 0, r, 48)), 0.022); var rnd = new Random(9);
            IEnumerable<(V3, double)> Rocks(double r, double wide, int n) => Enumerable.Range(0, n).Select(i => { double a = 2 * Math.PI * (i + rnd.NextDouble()) / n, q = r + (rnd.NextDouble() - 0.5) * wide; return (new V3(Cx + q * Math.Cos(a), q * Math.Sin(a), 0), 0.018 + 0.02 * rnd.NextDouble()); });
            belt = Pen("A8A29E", 0.025); Specks(belt, Rocks(Belt, 0.2, 130)); kuiper = Pen("7DD3FC", 0.025); Specks(kuiper, Rocks(Far, 0.14, 120)); sun = Disc("FBBF24", 0.36, Cx, 0, 0.05); sun.Bright = true; chosen = Pen(Gold, 0.04); tail = Pen("BAE6FD", 0.045); ring = Pen("EAD7A4", 0.24); grid = Pen("475569", 0.03);
            sunName = Words("Sun", Cx, 0, 0.24, "78350F"); name = Words("", 3.7, 2.95, 0.6, Gold); note = Words("", 3.7, -2.55, 0.27); note2 = Words("", 3.7, -3.0, 0.27);
            string[] h = { "Distance from the Sun", "One year", "Mean temperature", "Diameter", "Moons", "Kind" }; for (int i = 0; i < 6; i++) { heads[i] = Words(h[i], 2.3, 2.1 - 0.75 * i, 0.25, Soft); facts[i] = Words("", 5.05, 2.1 - 0.75 * i, 0.3); }
            table = new Sign[9, 6]; double[] x = { -5.5, -3.35, -1.25, 0.85, 2.95, 5.25 }; for (int r = 0; r < 9; r++) for (int c = 0; c < 6; c++) table[r, c] = Words(r == 0 ? new[] { "Planet", "Million km away", "Earth years", "°C", "km across", "Moons" }[c] : Cell(All[r - 1], c), x[c], 2.95 - 0.76 * r, r == 0 ? 0.28 : 0.3, r == 0 ? Gold : Pale);
            Draw(grid, Enumerable.Range(0, 8).Select(r => Seg(-6.5, 2.57 - 0.76 * r, 6.5, 2.57 - 0.76 * r)), 0.02);
            kind = Choice("kind", "What to do", Kinds, () => { if (Exploring) Tell(); else New(); }); look = Choice("look", "Look at", All.Select(p => p.Name).Concat(Others).ToArray(), Tell); look.Index = 2; look.Visible = () => Exploring;
            trail = new Grade8Trail(this, Random, () => !Exploring, "Next one", New); Read("Earth years gone by", () => Num(Math.Floor(years), 0)); Read("Looking at", () => Exploring ? look.Options[look.Index] : Tabled ? "The table" : "All of it");
            Table.Columns = new[] { new Column("Planet"), new Column("Distance", "million km", 0), new Column("One year", "Earth years", 1), new Column("Temperature", "°C", 0) }; Table.Needed = 4; Table.MaxRows = 8; Tell(); Ask();
        }
        static string Year(Planet p) => p.Years < 10 ? Num(Math.Round(p.Years, 1), 1) : Num(Math.Round(p.Years), 0);
        static string Cell(Planet p, int c) => new[] { p.Name, Num(p.Away, 0), Year(p), Num(p.Warm, 0), Num(p.Wide, 0), p.Moons }[c];
        void Tell() => Message = look.Index < 8 ? $"{All[look.Index].Name} is planet number {look.Index + 1} from the Sun. {All[look.Index].Note}" : new[] { "The asteroid belt lies between Mars and Jupiter. Asteroids are pieces of rock that orbit the Sun.", "Pluto is a dwarf planet: round, but too small to clear other objects from its path. It is in the Kuiper belt, past Neptune.", "A comet is a ball of ice and dust on a long, narrow orbit. Near the Sun the ice turns to gas, and the tail points away from the Sun." }[look.Index - 8];

        public void New() { if (Tabled) Scan(Random.Next(8)); else Make(round++ % 4); }
        /// <summary>Questions on the table. The first asks for a planet that is described.</summary>
        public void Scan(int k)
        {
            trail.Clear(); var p = All[k]; var two = All.Where(o => o != p).OrderBy(o => Math.Abs(o.Away - p.Away)).Take(2).ToArray(); string Why(Planet o) => $"{o.Name} is {Num(o.Away, 0)} million km from the Sun, and its year is {Year(o)} Earth years.";
            trail.Add($"Which planet is {Num(p.Away, 0)} million km from the Sun?", $"{p.Name}, and one year there is {Year(p)} Earth years.", p.Name, two.Select(o => (o.Name, Why(o))).ToArray());
            trail.Add("Which planet is the hottest?", "Venus is the hottest, at 464 °C.", "Venus", ("Mercury", "It is closest to the Sun, but read the temperatures: one planet is hotter."), ("Neptune", "Its temperature is −200 °C. A minus sign means below freezing."));
            trail.AddOrder("Read the year from top to bottom. What happens when the distance gets larger?", "the further from the Sun, the longer the year.", new[] { "The year gets longer", "The year gets shorter", "The year stays the same" }, 0, "Compare Mercury with Neptune.");
            trail.Add("Most planets get colder with distance. Which one breaks the pattern, and why?", "Venus is hotter than Mercury, because its thick atmosphere traps heat.", "Venus: its thick atmosphere traps heat", ("Mars: it is red", "Mars is colder than Earth, as the pattern says."), ("Jupiter: it is the largest", "Jupiter is colder than Mars, as the pattern says."));
            trail.Add("About how many times is the diameter of Jupiter that of the Earth?", "143 000 ÷ 12 800 is about 11.", "About 11 times", ("About 2 times", "Divide 143 000 by 12 800."), ("About 130 000 times", "You subtracted. How many times means divide."));
            trail.Start();
        }
        /// <summary>0 inner and outer planets, 1 the small bodies, 2 orbits and gravity, 3 the Sun.</summary>
        public void Make(int which)
        {
            trail.Clear();
            if (which == 0)
            {
                trail.Add("Which are the four inner planets, in order from the Sun?", "Mercury, Venus, Earth and Mars.", "Mercury, Venus, Earth, Mars", ("Venus, Mercury, Mars, Earth", "Mercury is closest to the Sun, and Mars is fourth."), ("Jupiter, Saturn, Uranus, Neptune", "Those are the outer planets."));
                trail.Add("What are the inner planets made of?", "they are small and rocky, with a solid surface.", "Rock, with a solid surface", ("Gas, with no solid surface", "Think of the Earth: can you stand on it?"), ("Ice and dust", "That is what a comet is made of."));
                trail.Add("How do the outer planets differ?", "they are very large, made mostly of gas and ice, with rings and many moons.", "They are very large, mostly gas, with many moons", ("They are small, rocky and hot", "Compare the diameters of Mars and Jupiter."), ("They don't orbit the Sun", "All eight planets orbit the Sun."));
                trail.Add("What lies between the inner and the outer planets?", "the asteroid belt lies between Mars and Jupiter.", "The asteroid belt", ("The Kuiper belt", "That lies past Neptune."), ("The Moon", "The Moon orbits the Earth."));
            }
            else if (which == 1)
            {
                trail.Add("A piece of rock that orbits the Sun, mostly between Mars and Jupiter. What is it?", "an asteroid.", "An asteroid", ("A comet", "A comet is made of ice and dust, and has a tail near the Sun."), ("A moon", "A moon orbits a planet, not the Sun."));
                trail.Add("A ball of ice and dust on a long, narrow orbit. What is it?", "a comet.", "A comet", ("A star", "A star makes its own light and is far larger."), ("An asteroid", "An asteroid is made of rock or metal."));
                trail.Add("Which way does the tail of a comet point?", "the Sun's light and particles push it away from the Sun.", "Away from the Sun", ("Towards the Sun", "Look at the comet on the board while it passes the Sun."), ("Always behind the comet", "When the comet moves away from the Sun, the tail goes ahead of it."));
                trail.Add("Why is Pluto a dwarf planet?", "it shares its path with many other icy bodies.", "It is too small to clear other objects from its path", ("It does not orbit the Sun", "It does, in about 248 years."), ("It is not round", "It is round. That is one thing that it shares with planets."));
            }
            else if (which == 2)
            {
                trail.Add("What keeps the planets in their orbits?", "the gravity of the Sun pulls on them.", "The gravity of the Sun", ("The wind in space", "There is no air in space, so there is no wind."), ("The magnetism of the Earth", "It is far too weak to hold any planet."));
                trail.Add("What is one year of a planet?", "one orbit around the Sun.", "The time for one orbit around the Sun", ("The time for one turn around its own axis", "That is one day."), ("365 days on every planet", "Only for the Earth. Read the table."));
                trail.Add("Why do we have day and night?", "the Earth spins on its axis once in 24 hours.", "The Earth spins on its axis", ("The Sun moves around the Earth", "It only looks that way. The Earth turns."), ("The Moon covers the Sun each night", "At night your side of the Earth faces away from the Sun."));
                trail.Add("Why is the year of Neptune so long?", "its path is much longer, and it moves more slowly.", "Its orbit is longer and it moves more slowly", ("It is heavier than the Earth", "The mass of the planet does not decide. Look at its orbit."), ("It is very cold there", "The temperature does not change how it moves."));
            }
            else
            {
                trail.Add("What is the Sun?", "the Sun is a star, the one closest to us.", "A star", ("A planet", "Planets orbit the Sun. They don't make their own light."), ("A ball of burning coal", "Burning coal would have run out long ago."));
                trail.Add("Where does the Sun get its energy?", "in its core hydrogen joins into helium, and this nuclear reaction gives off energy.", "Hydrogen turns into helium in nuclear reactions", ("Gas burns in oxygen", "There is no fire in the Sun. Fire is a chemical reaction."), ("It reflects the light of other stars", "That is how we see the Moon and the planets: they reflect sunlight."));
                trail.Add("Why can we see the planets at night?", "they reflect the light of the Sun.", "They reflect light from the Sun", ("They make their own light", "Only stars do."), ("They reflect light from the Earth", "The light comes from a star. Which one is near?"));
                trail.Add("How much of the mass of the Solar System is in the Sun?", "more than 99 %, and so its gravity holds everything together.", "More than 99 %", ("About half", "Much more. That is why its gravity holds all the planets."), ("Less than Jupiter", "About 1 000 Jupiters have the mass of the Sun."));
            }
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            Camera(); years += dt / 6; bool map = !Tabled; foreach (var s in new[] { orbits, belt, kuiper, sun, tail, ring }) s.Visible = map; sunName.Visible = map; grid.Visible = Tabled; foreach (var s in table) s.Visible = Tabled; chosen.Visible = map && Exploring; Scene.Dots.Clear();
            for (int i = 0; i < 6; i++) heads[i].Visible = facts[i].Visible = Exploring && look.Index < 8; name.Visible = map; note.Visible = note2.Visible = !Tabled; if (Tabled) return; int at = look.Index;
            for (int i = 0; i < 8; i++) { var p = All[i]; double a = 2 * Math.PI * years / p.Years + i * 2.3, x = Cx + Path[i] * Math.Cos(a), y = Path[i] * Math.Sin(a); Ball(x, y, p.Size, p.Colour); if (i == 5) { ring.At = At(x, y, 0.24); Draw(ring, Enumerable.Range(0, 20).Select(k => { V3 E(double t) => new V3(0.42 * Math.Cos(t), 0.12 * Math.Sin(t), 0); return (E(k * Math.PI / 10), E((k + 1.1) * Math.PI / 10)); }), 0.05); } if (Exploring && at == i) Draw(chosen, Ring(x, y, p.Size + 0.16, 24), 0.04); }
            // Pluto, and a comet on a narrow orbit with the Sun near one end; the comet moves fastest near the Sun
            double pa = years * 2 * Math.PI / 248 + 0.7, px = Cx + Far * Math.Cos(pa), py = Far * Math.Sin(pa); Ball(px, py, 0.07, "FCA5A5"); double m = 2 * Math.PI * (years / 7 % 1), ec = m; for (int k = 0; k < 12; k++) ec = m + 0.82 * Math.Sin(ec); double L = 1.75, u = L * (Math.Cos(ec) - 0.82), w = L * 0.57 * Math.Sin(ec), tilt = 2.6, cx = Cx + u * Math.Cos(tilt) - w * Math.Sin(tilt), cy = u * Math.Sin(tilt) + w * Math.Cos(tilt), d = Math.Sqrt(u * u + w * w);
            Ball(cx, cy, 0.07, "E0F2FE", true); var way = new V3(cx - Cx, cy, 0).Unit; double len = Math.Max(0.05, Math.Min(1.0, 0.75 / d)); var c0 = new V3(cx, cy, 0); var n = new V3(-way.Y, way.X, 0); tail.Fill(new[] { c0 + n * 0.05, c0 + way * len + n * 0.1, c0 + way * len - n * 0.1, c0 - n * 0.05 }, new V3(0, 0, -1));
            if (!Exploring) { name.Text = trail.Finished ? "Well explained" : "Look at the map"; note.Text = "The planets: Mercury, Venus, Earth, Mars,"; note2.Text = "Jupiter, Saturn, Uranus, Neptune"; if (round > 0 && trail.Done == 0 && trail.Moves[0].Ask.StartsWith("Which are")) note.Text = note2.Text = ""; note.Visible = note2.Visible = note.Text != ""; return; }
            name.Text = look.Options[at]; note2.Visible = false; if (at < 8) { var p = All[at]; var f = new[] { Num(p.Away, 0) + " million km", p.Years < 1 ? Num(Math.Round(p.Days), 0) + " days" : at == 2 ? "365 days" : Year(p) + " Earth years", Num(p.Warm, 0) + " °C", Num(p.Wide, 0) + " km", p.Moons, p.Rocky ? "rocky" : "gas and ice" }; for (int i = 0; i < 6; i++) facts[i].Text = f[i]; note.Text = $"Planet number {at + 1} from the Sun"; }
            else { note.Text = new[] { "between Mars and Jupiter", "a dwarf planet, past Neptune", "ice and dust, with a tail near the Sun" }[at - 8]; Draw(chosen, at == 8 ? Ring(Cx, 0, Belt - 0.15, 48).Concat(Ring(Cx, 0, Belt + 0.15, 48)) : at == 9 ? Ring(px, py, 0.2, 24) : Ring(cx, cy, 0.2, 24), 0.035); }
        }

        protected override Cell[] Measure()
        {
            if (!Exploring) { Message = "Choose Explore to record."; return null; } if (look.Index > 7) { Message = "Choose one of the eight planets to record."; return null; } var p = All[look.Index];
            if (Table.Rows.Any(r => r[0].Text == p.Name)) { Message = $"You already have {p.Name}. Choose another planet."; return null; } Message = "Recorded. Compare the distance and the year with your other rows."; return new Cell[] { p.Name, p.Away, p.Years, p.Warm };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "The order of the planets", Marks = 4, Ask = "Complete the list of the planets, from the Sun outwards.",
                Gaps = new Gaps { Heads = new[] { "Place", "Planet" }, Rows = new[] { "1st | Mercury", "2nd | [0]", "3rd | Earth", "4th | [1]", "5th | [2]", "6th | Saturn", "7th | [3]", "8th | Neptune" }, All = new[] { new Gap("Venus", "Mars", "Jupiter") { Help = "It is the hottest planet." }, new Gap("Mars", "Venus", "Uranus") { Help = "It is the red planet." }, new Gap("Jupiter", "Mars", "Uranus") { Help = "It is the largest planet." }, new Gap("Uranus", "Venus", "Jupiter") { Help = "It comes just before Neptune." } } }, Why = "My Very Easy Method Just Speeds Up Naming: each first letter is a planet."
            });
            Questions.Add(new Question
            {
                Concept = "The length of a year", Marks = 2, Ask = "Which conclusion fits your rows?", Options = new[] { "The further a planet is from the Sun, the longer its year", "The further a planet is from the Sun, the shorter its year", "The larger a planet is, the longer its year", "Every planet has a year of 365 days" }, Why = "The orbit is longer, and the planet moves more slowly.",
                Slips = { new Slip { Option = 2, Code = "size-year", Help = "Jupiter is larger than Neptune. Which one has the longer year?" }, new Slip { Option = 3, Code = "all-365", Help = "Look at the year column of your table." } }
            });
            Questions.Add(new Question
            {
                Concept = "Small bodies", Marks = 3, Ask = "Which object is described?", Gaps = new Gaps { Heads = new[] { "Description", "Object" }, Rows = new[] { "Ice and dust, with a tail near the Sun | [0]", "Rock, mostly between Mars and Jupiter | [1]", "Round, orbits the Sun, in the Kuiper belt | [2]" }, All = new[] { new Gap("Comet", "Asteroid", "Dwarf planet") { Help = "Only one of them has a tail." }, new Gap("Asteroid", "Comet", "Dwarf planet") { Help = "The belt there has the same name." }, new Gap("Dwarf planet", "Asteroid", "Comet") { Help = "Pluto is one." } } }, Why = "All three orbit the Sun."
            });
            Questions.Add(new Question
            {
                Concept = "Inner and outer planets", Marks = 2, Ask = "Which one is true of the outer planets and not of the inner planets?", Options = new[] { "They are made mostly of gas and ice", "They have a solid, rocky surface", "They orbit the Sun", "They are close to the Sun" }, Why = "Jupiter, Saturn, Uranus and Neptune are large, cold and mostly gas and ice.",
                Slips = { new Slip { Option = 2, Code = "true-of-both", Help = "That is true, but the inner planets do it too." } }
            });
        }
    }

    /// <summary>
    /// Grade 8, why there is life on the Earth: the distance from the Sun, liquid water and the atmosphere. Papers of five provinces ask it, nearly always as a
    /// list with reasons. The temperatures come from the heat that a planet gets from the Sun and from how much its atmosphere holds back.
    /// </summary>
    public class LifeZone : Grade8Scene
    {
        public static readonly string[] Airs = { "No atmosphere", "Like the Earth's", "Very thick, like on Venus" }, Kinds = { "Move the planet", "Explain" }; static readonly double[] Holds = { 1, 1.13, 2.456 };
        /// <summary>The mean temperature in degrees Celsius, at a distance compared with that of the Earth.</summary>
        public static double Warmth(double away, int air) => 255 / Math.Sqrt(away) * Holds[air] - 273;
        public static int Water(double away, int air) { double t = Warmth(away, air); return t < 0 ? 0 : t > 100 || air == 0 ? 2 : 1; }
        public static bool Life(double away, int air) => air == 1 && Water(away, air) == 1 && Warmth(away, air) < 50;
        LabChoice kind, air; LabSlider away; Grade8Trail trail; Shape sun, zone, haze, land, edge; Sign title, zoneName, planetName, verdict, warm; readonly Sign[] need = new Sign[3]; double x; int round;
        public Grade8Trail Trail => trail; bool Exploring => kind.Index == 0;

        public override string Id => "life-on-earth";
        public override string Title => "Why is there life on Earth?";
        public override string Topic => "The Solar System";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out which conditions a planet needs for life, and explain why the Earth has them all.";
        public override string[] Method => new[] { "Start with the Earth at its true distance. Read the temperature and the state of the water.", "Move the planet closer to the Sun, and then further away. Record what happens.", "Put the planet back at 1, and take the atmosphere away. Then try a very thick one.", "Choose Explain, and give a reason for each condition." };
        public override (string, string)[] Variables => new[] { ("Independent", "The distance from the Sun, or the atmosphere"), ("Dependent", "The temperature and the state of the water"), ("Controlled", "The same Sun and the same planet") };
        public override string Model => "The temperature is the mean for the whole planet, from a simple calculation. Real climates also depend on clouds, ice and seas. Scientists still look for life on other planets and moons: so far they have found none.";

        protected override void Build()
        {
            Sky(60); sun = Disc("FBBF24", 1.5, -6.7, 0.6, 0.02); sun.Bright = true; zone = Pen("14532D", 0.018); Rect(zone, Px(0.75), -0.75, Px(1.12), 1.95); zoneName = Words("water can be liquid", Px(0.935), 2.2, 0.24, "86EFAC"); title = Words("", 0, 3.2, 0.38, Gold); planetName = Words("", 0, 0, 0.27); haze = Disc("FFFFFF", 0.58, 0, 0, 0.03); land = Disc("3B82F6", 0.42, 0, 0, 0.04); edge = Pen("64748B", 0.02); Draw(edge, new[] { Seg(-5.2, 0.6, 6.5, 0.6) }, 0.02);
            warm = Words("", -3.9, -1.75, 0.5); for (int i = 0; i < 3; i++) need[i] = Words("", 2.3, -1.45 - 0.55 * i, 0.3); verdict = Words("", 0, -3.35, 0.38);
            kind = Choice("kind", "What to do", Kinds, () => { if (Exploring) { away.Value = 1; air.Index = 1; Tell(); } else New(); }); away = Slider("away", "Distance from the Sun (Earth = 1)", 0.4, 2, 0.1, 1, "", Tell); air = Choice("air", "Atmosphere", Airs, Tell); air.Index = 1; away.Visible = air.Visible = () => Exploring;
            trail = new Grade8Trail(this, Random, () => !Exploring, "Next one", New); Read("Temperature", () => Num(Math.Round(Warmth(away.Value, air.Index)), 0) + " °C"); Read("Water", () => State); x = Px(1);
            Table.Columns = new[] { new Column("Distance", "Earth = 1", 1), new Column("Atmosphere"), new Column("Temperature", "°C", 0), new Column("Water"), new Column("Life as we know it") }; Table.Needed = 4; Table.MaxRows = 10; Tell(); Ask();
        }
        static double Px(double away) => -4.9 + 5.4 * away; string State => air.Index == 0 && Warmth(away.Value, 0) >= 0 ? "Boiled away" : new[] { "Ice", "Liquid", "Steam" }[Water(away.Value, air.Index)];
        void Tell()
        {
            double t = Warmth(away.Value, air.Index); int w = Water(away.Value, air.Index); Message = Life(away.Value, air.Index) ? "Not too hot and not too cold. Water is liquid, and there is oxygen to breathe." : air.Index == 0 ? "Without an atmosphere there is no oxygen, no protection, and water can't stay liquid." : air.Index == 2 ? "The thick atmosphere traps too much heat. This is what happened on Venus." : w == 0 ? "Too far from the Sun: all the water is frozen." : "Too close to the Sun: it is too hot for life, and the water dries up.";
        }

        public void New() => Make(round++ % 3);
        /// <summary>0 the three conditions of the Earth, 1 why not Venus, 2 why not Mars.</summary>
        public void Make(int which)
        {
            trail.Clear(); away.Value = which == 0 ? 1 : which == 1 ? 0.7 : 1.5; air.Index = which == 0 ? 1 : which == 1 ? 2 : 0;
            if (which == 0)
            {
                trail.Add("Why is the distance of the Earth from the Sun just right?", "it is not too hot and not too cold, so water is liquid.", "It is not too hot and not too cold", ("We are close enough to see the Sun well", "You can see it from Mercury too. What does the distance change?"), ("The gravity of the Sun is weakest here", "Gravity gets weaker further out. Think of the temperature."));
                trail.Add("Why must water be liquid for life?", "every living cell needs liquid water for its reactions.", "All living things need liquid water in their cells", ("Fish need somewhere to swim", "Some do. But what do all living things need, also on land?"), ("Liquid water is heavier than ice", "That is true, but it is not what a cell needs."));
                trail.Add("Name two ways in which the atmosphere helps life.", "it has oxygen for breathing, and it keeps the planet warm.", "It gives oxygen and keeps the Earth warm", ("It holds the Earth in its orbit and makes it spin", "Gravity holds the Earth in its orbit."), ("It makes light and blocks the heat", "The light comes from the Sun."));
                trail.Add("What does the ozone layer do?", "it absorbs most of the harmful ultraviolet rays from the Sun.", "It absorbs harmful ultraviolet rays", ("It makes the oxygen that we breathe", "Plants make the oxygen."), ("It keeps the water from leaving", "Gravity holds the air and the water."));
            }
            else if (which == 1)
            {
                trail.AddOrder("This planet is like Venus. What is the state of water there?", "it is far too hot, so there is only steam.", new[] { "Ice", "Liquid water", "Steam" }, 2, "Read the temperature on the board.");
                trail.Add("Why is it so hot?", "its thick atmosphere of carbon dioxide traps the heat.", "Its thick atmosphere traps the heat", ("It is the planet closest to the Sun", "Mercury is closer, and it is cooler than Venus."), ("It has many volcanoes that burn", "The heat comes from the Sun. What keeps it in?"));
                trail.Add("Could you breathe there?", "the air is nearly all carbon dioxide, with no oxygen for us.", "No, there is almost no oxygen", ("Yes, because there is a lot of air", "Ask which gas that air is made of."), ("Yes, if you wore sunglasses", "The gas is the problem, and so is the heat."));
            }
            else
            {
                trail.AddOrder("This planet is at the distance of Mars, with almost no atmosphere. What is the state of its water?", "it is about −65 °C, so the water is ice.", new[] { "Ice", "Liquid water", "Steam" }, 0, "Read the temperature on the board.");
                trail.Add("Why is it so cold?", "it is further from the Sun, and its thin atmosphere holds little heat.", "It is far from the Sun and has a thin atmosphere", ("It is in the shadow of the Earth", "The Earth is much too far away and too small for that."), ("It is red", "The colour comes from rust in the soil."));
                trail.Add("What would people need to live on Mars?", "warm, closed rooms with air, water and protection from rays.", "Closed, heated rooms with oxygen and water", ("Only warm clothes", "What would they breathe?"), ("Nothing: Mars is like the Earth", "Compare the temperature and the air."));
            }
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            Camera(); x = Ease(x, Px(away.Value), 5, dt); int a = air.Index, w = Water(away.Value, a); double t = Warmth(away.Value, a); Scene.Dots.Clear(); land.At = At(x, 0.6, 0.04); haze.At = At(x, 0.6, 0.03); haze.Visible = a > 0; haze.Colour = a == 2 ? "FDE68A" : "93C5FD"; haze.Alpha = a == 2 ? 0.9 : 0.5;
            land.Colour = a == 2 ? "D97706" : w == 0 ? "E0F2FE" : w == 1 ? "2563EB" : "B45309"; planetName.At = At(x, -0.35); planetName.Text = Exploring ? (away.Value == 1 && a == 1 ? "the Earth" : "the planet") : round > 0 || trail.Moves.Count > 0 ? (a == 1 ? "the Earth" : a == 2 ? "like Venus" : "like Mars") : ""; title.Text = (a == 0 ? "No atmosphere" : a == 1 ? "An atmosphere like the Earth's" : "A very thick atmosphere") + (away.Value == 1 ? ", at the distance of the Earth" : $", {Num(away.Value, 1)} times as far as the Earth");
            warm.Text = Num(Math.Round(t), 0) + " °C"; warm.Colour = t < 0 ? "7DD3FC" : t < 50 ? "86EFAC" : "FCA5A5"; void Put(int i, bool ok, string yes, string no) { need[i].Text = ok ? yes : no; need[i].Colour = ok ? "86EFAC" : "FCA5A5"; }
            Put(0, t >= 0 && t < 50, "Temperature: right for life", t < 0 ? "Temperature: too cold" : "Temperature: too hot"); Put(1, w == 1, "Water: liquid", "Water: " + State.ToLowerInvariant()); Put(2, a == 1, "Air: oxygen to breathe", a == 0 ? "Air: none" : "Air: thick, no oxygen"); bool ok2 = Life(away.Value, a); verdict.Text = ok2 ? "Life as we know it is possible" : "No life as we know it"; verdict.Colour = ok2 ? "86EFAC" : "FCA5A5";
        }

        protected override Cell[] Measure()
        {
            if (!Exploring) { Message = "Choose Move the planet to record."; return null; } if (Table.Rows.Any(r => r[0].Number == away.Value && r[1].Text == Airs[air.Index])) { Message = "You already have this row. Change one thing."; return null; }
            Message = "Recorded. Change only one thing for the next row."; return new Cell[] { away.Value, Airs[air.Index], Math.Round(Warmth(away.Value, air.Index)), State, Life(away.Value, air.Index) ? "Possible" : "No" };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Three conditions", Marks = 3, Ask = "The Earth has conditions for life. Match each condition with its reason.",
                Gaps = new Gaps { Heads = new[] { "Condition", "Reason" }, Rows = new[] { "The right distance from the Sun | [0]", "Liquid water | [1]", "An atmosphere with oxygen | [2]" }, All = new[] { new Gap("it is not too hot or too cold", "living things need it to breathe", "cells need it for their reactions") { Help = "What does the distance decide?" }, new Gap("cells need it for their reactions", "it is not too hot or too cold", "living things need it to breathe") { Help = "Where is the water in your body?" }, new Gap("living things need it to breathe", "cells need it for their reactions", "it is not too hot or too cold") { Help = "What do you take in with each breath?" } } }, Why = "Name the condition and give the reason: that is where the second mark is."
            });
            Questions.Add(new Question
            {
                Concept = "Too close, too far", Marks = 2, Ask = "What would happen to the water if the Earth were twice as far from the Sun?", Options = new[] { "It would freeze, because the Earth would be much colder", "It would boil, because there would be less air", "Nothing, because the atmosphere keeps it warm", "It would fall off the Earth" }, Why = "At twice the distance the mean temperature is far below 0 °C.",
                Slips = { new Slip { Option = 2, Code = "air-enough", Help = "Set the distance to 2 and keep the atmosphere. Read the temperature." } }
            });
            Questions.Add(new Question
            {
                Concept = "The ozone layer", Marks = 2, Ask = "How does the ozone layer protect living things?", Options = new[] { "It absorbs most of the harmful ultraviolet rays from the Sun", "It keeps oxygen from leaving the Earth", "It makes rain", "It stops all the light of the Sun" }, Why = "Too much ultraviolet light burns the skin and can cause cancer.",
                Slips = { new Slip { Option = 3, Code = "all-light", Help = "Plants need sunlight. Which part of it is harmful?" }, new Slip { Option = 1, Code = "holds-air", Help = "Gravity holds the air." } }
            });
            Questions.Add(new Question
            {
                Concept = "Venus", Marks = 2, Ask = "Mercury is closer to the Sun, but Venus is hotter. Why?", Options = new[] { "The thick atmosphere of Venus traps heat", "Venus is larger than Mercury", "Venus is closer to the Earth", "Venus makes its own heat, like a star" }, Why = "Mercury has almost no atmosphere, so its heat escapes into space.",
                Slips = { new Slip { Option = 3, Code = "planet-star", Help = "Planets don't make energy as stars do." } }
            });
        }
    }

    /// <summary>
    /// Grade 8, beyond the Solar System: how far light travels, the Milky Way and our place in it. The light year is taken for a time in many answers, so every
    /// round returns to it. Galaxies and light years are about 6 % of the November papers of 2022 to 2025.
    /// </summary>
    public class LightYears : Grade8Scene
    {
        public class Goal { public string Name, Say, Time, Unit, Colour, More; public double Long, Size; }
        /// <summary>Long is the time that light takes, in the unit given.</summary>
        public static readonly Goal[] All =
        {
            new Goal { Name = "The Moon", Long = 1.3, Unit = "seconds", Time = "1,3 seconds", Colour = "CBD5E1", Size = 0.3, More = "The Moon is 384 000 km away. That is 1,3 light seconds." },
            new Goal { Name = "The Sun", Long = 8, Unit = "minutes", Time = "about 8 minutes", Colour = "FBBF24", Size = 0.75, More = "The Sun is 150 million km away. That is about 8 light minutes." },
            new Goal { Name = "Neptune", Long = 4, Unit = "hours", Time = "about 4 hours", Colour = "2563EB", Size = 0.4, More = "Neptune is the furthest planet, and light still gets there in about 4 hours." },
            new Goal { Name = "Proxima Centauri", Long = 4.2, Unit = "years", Time = "4,2 years", Colour = "F87171", Size = 0.35, More = "This is the nearest star after the Sun. It is 4,2 light years away." },
            new Goal { Name = "The centre of our galaxy", Long = 26000, Unit = "years", Time = "about 26 000 years", Colour = "FDE68A", Size = 0.7, More = "The light that we see from there left when people still lived in caves." },
            new Goal { Name = "The Andromeda galaxy", Long = 2500000, Unit = "years", Time = "about 2,5 million years", Colour = "C4B5FD", Size = 0.7, More = "This is the nearest large galaxy, and you can see it without a telescope on a very dark night." }
        };
        public static readonly string[] Kinds = { "Send a beam of light", "Our galaxy", "Explain" }; const int Dust = 420;
        LabChoice kind, goal, side; LabButton send; Grade8Trail trail; Shape beam, road, here; Sign title, clock, left, right, foot, place; double run = -1, turn, tilt = 1; int round, scene;
        public Grade8Trail Trail => trail; bool Explaining => kind.Index == 2; bool Galaxy => kind.Index == 1 || Explaining && scene == 1; public bool There => run >= 1;

        public override string Id => "light-years";
        public override string Title => "Light years and our galaxy";
        public override string Topic => "Beyond the Solar System";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Use the speed of light to understand how far away the stars are, and find the place of the Sun in the Milky Way.";
        public override string[] Method => new[] { "Send a beam of light to the Moon and watch the clock.", "Send it further: to the Sun, to Neptune and to the nearest star. Watch the unit on the clock.", "Choose Our galaxy. Find the Sun in the Milky Way, from above and from the side.", "Choose Explain. A light year is a distance: say why." };
        public override string[] DataSheet => new[] { "Light travels 300 000 km in one second.", "1 light year is about 9,5 million million km." };
        public override string Model => "Every beam here takes four seconds to arrive, so that you don't wait for years. The distances on the board are not to scale. The galaxy shows 420 points: the Milky Way has more than 100 000 million stars.";

        protected override void Build()
        {
            Sky(110); title = Words("", 0, 3.2, 0.4, Gold); clock = Words("", 0, 1.7, 0.66); left = Words("Earth", -5.6, -0.75, 0.3); right = Words("", 4.4, -1.15, 0.32); foot = Words("", 0, -3.25, 0.32, "BAE6FD"); place = Words("", 0, 0, 0.3, "86EFAC"); road = Pen("334155", 0.02); Draw(road, Dashes(-5.1, 0.3, 3.5, 0.3, 0.12), 0.03); beam = Pen("FDE047", 0.05); beam.Bright = true; here = Pen("86EFAC", 0.3);
            kind = Choice("kind", "What to do", Kinds, () => { run = -1; if (Explaining) New(); else Tell(); }); goal = Choice("goal", "Send it to", All.Select(g => g.Name).ToArray(), () => { run = -1; Tell(); }); goal.Visible = () => kind.Index == 0; side = Choice("side", "Look at the Milky Way", new[] { "From above", "From the side" }, Tell); side.Visible = () => kind.Index == 1;
            send = Button("send", "Send the light", () => { run = 0; Message = "The light is on its way. Nothing travels faster."; }, true); send.Visible = () => kind.Index == 0 && (run < 0 || run >= 1);
            trail = new Grade8Trail(this, Random, () => Explaining, "Next one", New); Read("Light takes", () => Galaxy ? "100 000 years across" : Explaining && !trail.Finished ? "?" : All[goal.Index].Time); Tell(); Ask();
        }
        void Tell() => Message = kind.Index == 0 ? $"Send a beam of light from the Earth to {(goal.Index < 2 || goal.Index > 3 ? "t" + All[goal.Index].Name.Substring(1) : All[goal.Index].Name)}." : side.Index == 0 ? "The Milky Way is a spiral galaxy. The Sun is in one of its arms, about halfway from the centre to the edge." : "From the side the galaxy is a thin disc with a thick middle. We are inside it, so we see it as a bright band across the night sky.";

        public void New() => Make(round++ % 3);
        /// <summary>0 the light year, 1 the galaxy, 2 looking back in time.</summary>
        public void Make(int which)
        {
            trail.Clear(); scene = which == 1 ? 1 : 0; run = -1; goal.Index = which == 0 ? 3 : 1; side.Index = 0;
            if (which == 0)
            {
                trail.Add("What is a light year?", "the distance that light travels in one year.", "The distance that light travels in one year", ("The time that light takes to reach us", "It sounds like a time, but it is a distance."), ("A year with a lot of sunlight", "It has to do with how far light goes in a year."));
                trail.Add("Why do we measure the distance to stars in light years?", "in kilometres the numbers would be far too long.", "The numbers in kilometres are far too large", ("Light years are more modern", "Both are units of distance. Which number is easier to use?"), ("You can't measure space in kilometres", "You can: one light year is about 9,5 million million km."));
                trail.Add("Proxima Centauri is 4,2 light years away. What does that mean?", "its light travels for 4,2 years before it reaches us.", "Its light takes 4,2 years to reach us", ("A rocket takes 4,2 years to get there", "No rocket is as fast as light. It would take many thousands of years."), ("The star is 4,2 years old", "It is a distance, not an age.")).Then = () => run = 0;
            }
            else if (which == 1)
            {
                trail.Add("What is a galaxy?", "a huge collection of stars, gas and dust, held together by gravity.", "A huge group of stars held together by gravity", ("The Sun with its planets", "That is a solar system. A galaxy has very many of them."), ("All of space", "That is the universe. It has very many galaxies."));
                trail.Add("What is the name and the shape of our galaxy?", "our galaxy is the Milky Way, a spiral.", "The Milky Way, a spiral", ("Andromeda, a spiral", "Andromeda is our neighbour."), ("The Milky Way, a ball", "Look at its arms."));
                trail.Add("Where is the Sun in the Milky Way?", "in one of the arms, about halfway to the edge.", "In an arm, about halfway from the centre", ("In the centre", "Look for the green mark on the board."), ("Outside the galaxy", "Every star that you can see with your eyes is inside it, and so are we."));
                trail.AddOrder("Which is the largest?", "the universe holds everything: planet, solar system, galaxy, universe.", new[] { "Solar system", "Galaxy", "Universe" }, 2, "A galaxy has very many solar systems, and the universe has very many galaxies.");
            }
            else
            {
                trail.Add("The Sun is 8 light minutes away. If it went dark now, when would we know?", "its last light would still travel for 8 minutes.", "After about 8 minutes", ("At once", "Light is fast, but it still needs time for 150 million km."), ("After a year", "It is 8 light minutes, not one light year.")).Then = () => run = 0;
                trail.Add("When we look at a star 1 000 light years away, what do we see?", "the light left 1 000 years ago, so we see the past.", "The star as it was 1 000 years ago", ("The star as it is now", "The light that reaches you now has travelled for a long time."), ("The star as it will be in 1 000 years", "Light can't come from the future. When did it leave the star?"));
                trail.Add("Which is the nearest star to the Earth?", "the Sun. The next one is Proxima Centauri.", "The Sun", ("Proxima Centauri", "That is the nearest one after the star of our own Solar System."), ("The Southern Cross", "That is a pattern of stars, hundreds of times further than Proxima Centauri."));
            }
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            Camera(); bool g = Galaxy; var t = All[goal.Index]; if (run >= 0 && run < 1) { run = Math.Min(1, run + dt / 4); if (run >= 1 && !Explaining) Message = $"It arrived after {t.Time}. {t.More}"; }
            foreach (var s in new[] { clock, left, right }) s.Visible = !g; road.Visible = !g; beam.Visible = !g && run > 0; here.Visible = place.Visible = g; Scene.Dots.Clear(); turn += dt * 0.06; tilt = Ease(tilt, side.Index == 0 ? 1 : 0.1, 3, dt);
            if (!g)
            {
                bool tell = !Explaining || trail.Finished || run >= 0; title.Text = "How long does light take?"; right.Text = t.Name; Ball(-5.6, 0.3, 0.38, "3B82F6"); if (goal.Index < 4) Ball(4.4, 0.3, t.Size, t.Colour, goal.Index == 1 || goal.Index == 3); else for (int k = 0; k < 90; k++) { double a = k * 0.42 + turn * 4, r = t.Size * 1.5 * Math.Sqrt(k / 90.0); double x = r * Math.Cos(a), y = 0.45 * r * Math.Sin(a); Ball(4.4 + x * 0.9 - y * 0.4, 0.3 + x * 0.4 + y * 0.9, 0.05, k < 20 ? "FEF3C7" : t.Colour, true); }
                clock.Text = run < 0 ? (tell ? "0 " + t.Unit : "") : Num(t.Long < 10 ? Math.Round(t.Long * run, 1) : Math.Round(t.Long * run / (t.Long / 100)) * (t.Long / 100), t.Long < 10 ? 1 : 0) + " " + t.Unit; clock.Visible = clock.Text != ""; if (run > 0) Draw(beam, new[] { Seg(Math.Max(-5.1, -5.1 + 8.6 * run - 1.4), 0.3, -5.1 + 8.6 * run, 0.3) }, 0.12); foot.Text = run >= 1 ? "It arrived: " + t.Time : run >= 0 ? "300 000 km each second" : "";
            }
            else
            {
                // two arms and a bright middle, all turning together
                title.Text = "The Milky Way, our galaxy"; for (int k = 0; k < Dust; k++) { double u = (k + 0.5) / Dust, z = Math.Sin(k * 12.9898) * 43758.5453; z -= Math.Floor(z); double q = Math.Sin(k * 78.233) * 12543.123; q -= Math.Floor(q); bool mid = k % 4 == 0; double r = mid ? 0.75 * Math.Sqrt(z) : 0.45 + 2.15 * u, a = mid ? 2 * Math.PI * q : (k % 2) * Math.PI + 5.6 * Math.Log(1 + r) + (z - 0.5) * (1.1 - 0.15 * r); a -= turn; double thick = (1 - tilt) * (q - 0.5) * (mid ? 0.9 * Math.Sqrt(Math.Max(0, 1 - r)) : 0.22); Ball(1.35 * r * Math.Cos(a), 0.15 + r * Math.Sin(a) * tilt + thick, mid ? 0.045 : 0.032 + 0.016 * q, mid ? "FEF3C7" : q > 0.8 ? "FCA5A5" : "BFDBFE", true, 0.1); }
                double sr = 1.4, sa = 5.6 * Math.Log(1 + sr) - turn, sx = 1.35 * sr * Math.Cos(sa), sy = 0.15 + sr * Math.Sin(sa) * tilt; Draw(here, Ring(sx, sy, 0.17, 20), 0.05); Ball(sx, sy, 0.06, "FDE047", true); place.Text = "the Sun is here"; place.At = At(sx, sy + 0.38, 0.35); foot.Text = "about 100 000 light years across";
            }
            foot.Visible = foot.Text != "";
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Light year", Marks = 2, Ask = "What is a light year?", Options = new[] { "The distance that light travels in one year", "The time that light takes to travel from the Sun", "A year on a bright planet", "The speed of light" }, Why = "One mark is for distance, and one for what light travels in one year.",
                Slips = { new Slip { Option = 1, Code = "light-year-time", Help = "It is a unit like a kilometre, only far larger." }, new Slip { Option = 3, Code = "light-year-speed", Help = "The speed is 300 000 km each second. A light year is how far that takes you." } }
            });
            Questions.Add(new Question
            {
                Concept = "From small to large", Marks = 3, Ask = "Put these in order, from the smallest to the largest.",
                Gaps = new Gaps { Heads = new[] { "Size", "Name" }, Rows = new[] { "Smallest | The Earth", "| [0]", "| [1]", "Largest | [2]" }, All = new[] { new Gap("The Solar System", "The Milky Way", "The universe") { Help = "The Sun and its planets." }, new Gap("The Milky Way", "The Solar System", "The universe") { Help = "Our galaxy." }, new Gap("The universe", "The Milky Way", "The Solar System") { Help = "It holds everything." } } }, Why = "The Earth is in the Solar System, which is in the Milky Way, which is in the universe."
            });
            Questions.Add(new Question
            {
                Concept = "Looking back", Marks = 2, Ask = "Light from the Sun takes about 8 minutes to reach us. What do you see in the sky now?", Options = new[] { "The Sun as it was 8 minutes ago", "The Sun as it is now", "The Sun as it will be in 8 minutes", "Only the reflection of the Sun" }, Why = "The light left the Sun 8 minutes ago. Remember: never look straight at it.",
                Slips = { new Slip { Option = 1, Code = "light-instant", Help = "Light is very fast, but not infinitely fast." } }
            });
            Questions.Add(new Question
            {
                Concept = "The nearest stars", Marks = 2, Ask = "Which star is the nearest to us, after the Sun?", Options = new[] { "Proxima Centauri, 4,2 light years away", "Andromeda, 2,5 million light years away", "Venus, the morning star", "The Moon" }, Why = "It is part of Alpha Centauri, one of the two Pointers beside the Southern Cross.",
                Slips = { new Slip { Option = 1, Code = "galaxy-star", Help = "Andromeda is a whole galaxy." }, new Slip { Option = 2, Code = "planet-star", Help = "Venus is a planet. It reflects the light of the Sun." } }
            });
        }
    }

    /// <summary>
    /// Grade 8, looking into space: telescopes with a lens, a mirror or a dish, the large telescopes of South Africa, and finding south with the Southern Cross.
    /// About 5 % of the November papers of 2022 to 2025, and more than half of it is giving the term.
    /// </summary>
    public class LookingIntoSpace : Grade8Scene
    {
        public static readonly string[] Kinds = { "Telescopes", "Find south", "Explain" }, Types = { "With a lens (refracting)", "With a mirror (reflecting)", "With a dish (radio)" }, Skies = { "Clear night", "Cloudy night", "Daytime" }, Widths = { "5 cm", "1 m", "11 m, like SALT" };
        static readonly int[] Seen = { 14, 60, 200 };
        LabChoice kind, type, sky, wide; LabSlider mark; LabButton check, next; Grade8Trail trail; Shape body, rays, glass, viewEdge, ground, lines, flag, cover; Sign title, foot, view, note, south; double clock, hour, pole; int round, scene; bool found;
        public Grade8Trail Trail => trail; bool Explaining => kind.Index == 2; bool Cross => kind.Index == 1 || Explaining && scene == 1; public bool Found => found; public double South => pole; public bool Works => type.Index == 2 || sky.Index == 0;
        /// <summary>Right ascension in hours and declination in degrees: the five stars of the Southern Cross from foot to head, then the two Pointers and two other bright stars.</summary>
        static readonly (double ra, double dec, double size)[] Bright = { (12.44, -63.1, 0.085), (12.52, -57.1, 0.075), (12.8, -59.7, 0.08), (12.25, -58.7, 0.06), (12.36, -60.4, 0.035), (14.06, -60.4, 0.085), (14.66, -60.8, 0.1), (1.63, -57.2, 0.08), (6.4, -52.7, 0.1) };
        const double Deg = 2.6 / 27, Py = 0.45, Land = -2.45;

        public override string Id => "looking-into-space";
        public override string Title => "Looking into space: telescopes and the Southern Cross";
        public override string Topic => "Looking into space";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Compare three kinds of telescopes, and use the Southern Cross to find south.";
        public override string[] Method => new[] { "Look through each telescope on a clear night. Make it wider and count more stars.", "Let the clouds come, or the Sun rise. Which telescope still works?", "Choose Find south. Find the Southern Cross and its two Pointers.", "Make the long line of the Cross four and a half times as long, and drop straight down to the ground. Mark south there.", "Choose Explain, and name the great telescopes of South Africa." };
        public override string[] Safety => new[] { "Never point a telescope at the Sun: it blinds you at once.", "Watch the stars from a safe place, with an adult." };
        public override string Model => "The stars of the Cross stand at their true places around the south pole of the sky, as seen from about 27° south. The telescopes are drawn simply: a real one has more lenses or mirrors, and a radio telescope gives numbers that a computer turns into a picture.";

        protected override void Build()
        {
            Sky(70); title = Words("", 0, 3.25, 0.38, Gold); foot = Words("", -2.9, -3.3, 0.3, "BAE6FD"); body = Pen("94A3B8", 0.03); rays = Pen("FDE047", 0.05); glass = Pen("7DD3FC", 0.045); viewEdge = Pen("94A3B8", 0.05); Draw(viewEdge, Ring(4.3, -0.1, 2.05, 44), 0.09); cover = Disc("475569", 2.0, 4.3, -0.1, 0.025); view = Words("", 4.3, 2.3, 0.28); note = Words("", 4.3, -2.65, 0.28);
            ground = Pen("1C2A1A", 0.06); Rect(ground, -6.65, -3.75, 6.65, Land); lines = Pen("F472B6", 0.045); flag = Pen("F8FAFC", 0.08); south = Words("", 0, 0, 0.3, "86EFAC"); south.At = At(0, -3.3, 0.1);
            kind = Choice("kind", "What to do", Kinds, () => { if (Explaining) New(); else if (Cross) Night(); else Tell(); }); type = Choice("type", "Telescope", Types, Tell); sky = Choice("sky", "Sky", Skies, Tell); wide = Choice("wide", "Width of the lens or mirror", Widths, Tell); type.Visible = sky.Visible = () => kind.Index == 0; wide.Visible = () => kind.Index == 0 && type.Index < 2;
            mark = Slider("mark", "Your flag for south", -6, 6, 0.25, 0, "", () => { }); mark.Visible = () => kind.Index == 1 && !found; check = Button("south", "Is this south?", Test, true); check.Visible = () => kind.Index == 1 && !found; next = Button("night", "Another night", Night, true); next.Visible = () => kind.Index == 1 && found;
            trail = new Grade8Trail(this, Random, () => Explaining, "Next one", New); Read("You see", () => Cross ? (found ? "South" : "Find south") : !Works ? "Nothing" : type.Index == 2 ? "Radio waves" : $"{Seen[wide.Index]} stars"); hour = 12.5; Tell(); Ask();
        }
        void Tell() => Message = !Works ? (sky.Index == 1 ? "Clouds block the light of the stars. A telescope with a lens or a mirror sees nothing." : "By day the sky is too bright to see the stars.") : type.Index == 2 ? "Radio waves pass through clouds, and they arrive by day and by night. MeerKAT in the Karoo has 64 dishes like this." : type.Index == 0 ? "The lens bends the light and brings it together. A wider lens collects more light." : "The curved mirror reflects the light and brings it together. Large telescopes use mirrors, because large lenses are too heavy.";

        void Night() { found = false; pole = -3.5 + 0.25 * Random.Next(0, 29); hour = 9.2 + 6.6 * Random.NextDouble(); mark.Value = pole > 0 ? pole - 3 : pole + 3; Message = "Find the Southern Cross. Make its long line four and a half times as long, drop straight down, and put your flag there."; }
        void Test()
        {
            if (Math.Abs(mark.Value - pole) < 0.55) { found = true; mark.Value = pole; Message = "Right: that is south. The pink line shows how: four and a half times the length of the Cross, and then straight down."; return; }
            Message = Math.Abs(mark.Value - Spot(0).X) < 0.6 ? "You are straight below the Cross. First make its long line longer, from the head through the foot." : $"Not yet. South is further to the {(mark.Value < pole ? "right" : "left")}. Start at the head of the Cross and go through its foot.";
        }
        V3 Spot(int i) => Sky(Bright[i].ra, Bright[i].dec);
        /// <summary>A star's place on the board, looking south: the sky turns clockwise around the pole.</summary>
        V3 Sky(double ra, double dec) { double a = Math.PI / 2 + (ra - hour) * Math.PI / 12, r = (90 + dec) * Deg; return new V3(pole + r * Math.Cos(a), Py + r * Math.Sin(a), 0); }

        public void New() => Make(round++ % 3);
        /// <summary>0 optical telescopes and SALT, 1 the stars as a map, 2 radio telescopes and telescopes in space.</summary>
        public void Make(int which)
        {
            trail.Clear(); scene = which == 1 ? 1 : 0; pole = 0; hour = 13.5; found = false; type.Index = which == 2 ? 2 : 1; sky.Index = 0; wide.Index = 2;
            if (which == 0)
            {
                trail.Add("What does a wider mirror do for a telescope?", "it collects more light, so fainter stars can be seen.", "It collects more light, so you see fainter stars", ("It brings the stars closer", "The stars stay where they are. What falls on the mirror?"), ("It makes the night darker", "The mirror only catches the light that falls on it."));
                trail.Add("Which part of a reflecting telescope collects the light?", "a large curved mirror.", "A curved mirror", ("A lens", "That is the refracting telescope."), ("A dish with wires", "That is a radio telescope."));
                trail.Add("What is SALT, and where is it?", "the Southern African Large Telescope, at Sutherland in the Northern Cape.", "A large mirror telescope at Sutherland", ("A radio telescope in Johannesburg", "SALT collects light. And a city is far too bright."), ("A telescope in orbit", "SALT stands on a hill in the Karoo."));
                trail.Add("Why was Sutherland chosen?", "the sky there is dark, dry and clear, far from city lights.", "Dark, clear skies, far from city lights", ("It is close to the stars", "A hill makes no difference for distances like those."), ("It has many shops", "More lights would spoil the view."));
            }
            else if (which == 1)
            {
                trail.Add("What is a constellation?", "a group of stars that seem to form a pattern.", "A pattern of stars as seen from the Earth", ("A group of planets", "Planets move across the patterns. A constellation is made of stars."), ("A galaxy far away", "The stars of a constellation are all in our own galaxy."));
                trail.Add("Which constellation shows us south?", "the Southern Cross, with its two Pointers.", "The Southern Cross", ("Orion", "Orion stands high in summer, but it does not point south."), ("The Pole Star", "That is one star, and it can't be seen from South Africa.")).Then = () => found = true;
                trail.Add("How did people use the stars long ago?", "to find their way, and to know when to plant.", "To find their way and to know the seasons", ("To heat their homes", "The stars are much too far away for that."), ("To see in the dark", "They give very little light."));
                trail.Add("Why do the stars seem to move during the night?", "the Earth spins, so the whole sky seems to turn.", "The Earth spins on its axis", ("The stars orbit the Earth", "It looks like that, as it does with the Sun."), ("The wind moves them", "There is no wind in space."));
            }
            else
            {
                trail.Add("What does a radio telescope collect?", "radio waves from space.", "Radio waves from space", ("Visible light", "That is what SALT collects."), ("Sound from the stars", "Sound can't travel through empty space."));
                trail.Add("Why can it work on a cloudy day?", "radio waves pass through clouds, and sunlight does not hide them.", "Radio waves pass through clouds", ("Its dish blows the clouds away", "It only receives. What happens to the waves in a cloud?"), ("It stands above the clouds", "MeerKAT stands on the ground in the Karoo.")).Then = () => sky.Index = 1;
                trail.Add("What is the SKA?", "the Square Kilometre Array: many radio dishes that work together, in South Africa and Australia.", "Many radio dishes that work as one large telescope", ("One very large mirror", "It is an array: many of them."), ("A spaceship that carries a camera", "The SKA stands on the ground."));
                trail.Add("Why is the Hubble telescope in space?", "the air of the Earth makes the picture of a star unclear.", "Above the air its pictures are sharper", ("It is closer to the stars there", "It is only about 500 km up. That is nothing beside light years."), ("There is more room in space", "Think of what the light goes through before it reaches the ground."));
            }
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            Camera(); clock += dt; bool c = Cross; foreach (var s in new[] { body, rays, viewEdge }) s.Visible = !c; glass.Visible = !c && type.Index < 2; cover.Visible = !c && (type.Index == 2 || !Works); view.Visible = note.Visible = !c; ground.Visible = c; flag.Visible = kind.Index == 1; lines.Visible = c && found; south.Visible = c && found; Stars.Visible = !c && sky.Index == 0; Scene.Dots.Clear();
            if (c)
            {
                title.Text = ""; title.Visible = false; if (kind.Index == 1 && !found || Explaining) hour += Explaining ? dt * 0.12 : 0; for (int i = 0; i < Bright.Length; i++) { var p = Spot(i); if (p.Y > Land + 0.05 && Math.Abs(p.X) < 6.5 && p.Y < 3.6) Ball(p.X, p.Y, Bright[i].size, i == 1 ? "FDBA74" : "F8FAFC", true, 0.05); }
                for (int k = 0; k < 150; k++) { double z = Math.Sin(k * 12.9898) * 43758.5453, q = Math.Sin(k * 78.233) * 12543.123; z -= Math.Floor(z); q -= Math.Floor(q); var p = Sky(24 * z, -90 + 75 * Math.Sqrt(q)); if (p.Y > Land + 0.05 && Math.Abs(p.X) < 6.5 && p.Y < 3.6) Ball(p.X, p.Y, 0.02 + 0.012 * q, "94A3B8", true, 0.04); }
                if (flag.Visible) Draw(flag, new[] { Seg(mark.Value, Land - 0.5, mark.Value, Land + 0.45), Seg(mark.Value, Land + 0.45, mark.Value + 0.4, Land + 0.3), Seg(mark.Value + 0.4, Land + 0.3, mark.Value, Land + 0.15) }, 0.06); V3 head = Spot(1), pt = new V3(pole, Py, 0); if (found) { var l = Dashes(head.X, head.Y, pt.X, pt.Y).Concat(Dashes(pt.X, pt.Y, pt.X, Land)).Concat(Ring(pt.X, pt.Y, 0.14, 20)); Draw(lines, l, 0.05); south.Text = "south"; south.At = At(pole, Land - 0.75, 0.1); }
                foot.Visible = Explaining; foot.Text = "the sky turns around one point"; foot.At = At(-4.0, -3.35, 0.1); return;
            }
            int t = type.Index; title.Visible = true; title.Text = Types[t]; foot.Visible = true; foot.At = At(-2.9, -3.3); foot.Text = t == 2 ? "radio waves → dish → receiver → computer" : t == 0 ? "light → lens → eyepiece" : "light → curved mirror → small mirror → eyepiece"; view.Text = Explaining ? "What it sees" : Skies[sky.Index]; double f = clock * 0.9 % 1; var b = new List<(V3, V3)>(); var ray = new List<(V3, V3)>(); var gl = new List<(V3, V3)>();
            IEnumerable<(V3, V3)> Flow(params V3[] p) { double whole = 0; for (int i = 1; i < p.Length; i++) { yield return (p[i - 1], p[i]); whole += (p[i] - p[i - 1]).Length; } double s = f * whole; for (int i = 1; i < p.Length; i++) { double d = (p[i] - p[i - 1]).Length; if (s > d) { s -= d; continue; } var u = (p[i] - p[i - 1]).Unit; var q = p[i - 1] + u * s; foreach (var h in Head(q - u * 0.2, q, 0.24)) yield return h; yield break; } } V3 P(double x, double y) => new V3(x, y, 0);
            if (t == 0) { b.AddRange(new[] { Seg(-5.2, 1.15, -1.7, 0.45), Seg(-5.2, -1.15, -1.7, -0.45), Seg(-1.7, 0.45, 0.2, 0.45), Seg(-1.7, -0.45, 0.2, -0.45) }); for (int i = 0; i < 12; i++) { double a = -1.1 + 2.2 * i / 12, e = a + 2.2 / 12; double W(double y) => 0.16 * (1 - y * y / 1.21); gl.Add(Seg(-5.2 - W(a), a, -5.2 - W(e), e)); gl.Add(Seg(-5.2 + W(a), a, -5.2 + W(e), e)); } gl.Add(Seg(0.0, -0.3, 0.0, 0.3)); foreach (double y in new[] { 0.8, 0.0, -0.8 }) ray.AddRange(Flow(P(-6.5, y), P(-5.2, y), P(0, -y * 0.25), P(1.1, -y * 0.25))); }
            else if (t == 1) { b.AddRange(new[] { Seg(-5.4, 1.2, 0.3, 1.2), Seg(-5.4, -1.2, -4.4, -1.2), Seg(-3.6, -1.2, 0.3, -1.2), Seg(-4.4, -1.2, -4.4, -1.9), Seg(-3.6, -1.2, -3.6, -1.9) }); for (int i = 0; i < 12; i++) { double a = -1.1 + 2.2 * i / 12, e = a + 2.2 / 12; double W(double y) => 0.2 - 0.3 * (1 - y * y / 1.21) * -1; gl.Add(Seg(W(a) - 0.3, a, W(e) - 0.3, e)); } gl.Add(Seg(-4.25, 0.25, -3.75, -0.25)); foreach (double y in new[] { 0.85, -0.85 }) ray.AddRange(Flow(P(-6.5, y), P(-0.05, y), P(-4 + y * 0.1, y * 0.1), P(-4 + y * 0.12, -2.5))); }
            else { var dish = new V3(-3, -0.9, 0); V3 D(double k) => dish + P(2.1 * k, 1.15 * k * k); for (int i = 0; i < 14; i++) b.Add((D(-1 + i / 7.0), D(-1 + (i + 1) / 7.0))); b.AddRange(new[] { Seg(-3, -0.9, -3, -2.3), Seg(-3.9, -2.3, -2.1, -2.3), (D(-0.75), P(-3, 0.75)), (D(0.75), P(-3, 0.75)), Seg(-2.1, -2.3, 0.2, -2.3) }); b.AddRange(Box(0.2, -2.6, 1.2, -1.9)); foreach (double k in new[] { -0.8, -0.35, 0.35, 0.8 }) { var d = D(k); ray.AddRange(Flow(P(d.X, 2.7), d, P(-3, 0.75))); } }
            Draw(body, b, 0.09); Draw(rays, ray, 0.045); if (t < 2) Draw(glass, gl, 0.1); rays.Visible = Works; note.Text = !Works ? (sky.Index == 1 ? "clouds: nothing to see" : "too bright to see stars") : t == 2 ? "a radio picture" : $"{Seen[wide.Index]} stars";
            cover.Colour = t == 2 ? "1E1B4B" : sky.Index == 1 ? "64748B" : "7DD3FC"; if (!Works) return;
            if (t == 2) for (int k = 0; k < 130; k++) { double a = k * 2.39996, r = 1.75 * Math.Sqrt(k / 130.0), heat = Math.Exp(-Math.Pow(r * Math.Cos(a) * 0.9 + r * Math.Sin(a) * 0.5, 2) * 2.2); Ball(4.3 + r * Math.Cos(a), -0.1 + r * Math.Sin(a), 0.075, Mix("4338CA", "FDE047", heat), true, 0.06); }
            else for (int k = 0; k < Seen[wide.Index]; k++) { double a = k * 2.39996 + 1, r = 1.85 * Math.Sqrt(((k * 37) % 200 + 0.5) / 200.0); Ball(4.3 + r * Math.Cos(a), -0.1 + r * Math.Sin(a), k < 14 ? 0.055 : k < 60 ? 0.032 : 0.02, "F8FAFC", true, 0.06); }
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Telescopes", Marks = 4, Ask = "Complete the table.",
                Gaps = new Gaps { Heads = new[] { "Telescope", "It collects", "With a" }, Rows = new[] { "SALT, at Sutherland | [0] | [1]", "MeerKAT, in the Karoo | [2] | [3]" }, All = new[] { new Gap("light", "radio waves", "sound") { Help = "It works only on clear nights." }, new Gap("mirror", "lens", "dish") { Help = "Large telescopes for light use this." }, new Gap("radio waves", "light", "sound") { Help = "It also works by day." }, new Gap("dish", "mirror", "lens") { Help = "There are 64 of them." } } }, Why = "An optical telescope collects light, and a radio telescope collects radio waves."
            });
            Questions.Add(new Question
            {
                Concept = "The place of a telescope", Marks = 2, Ask = "Why are large optical telescopes built far from cities?", Options = new[] { "City lights make the night sky too bright", "The telescopes are too noisy for a city", "Stars stand only above the Karoo", "The ground in a city is too hard" }, Why = "In a dark sky fainter stars can be seen. Dry, clear air helps too.",
                Slips = { new Slip { Option = 2, Code = "stars-place", Help = "The same stars stand above the city. Why can't you see them?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Constellation", Marks = 2, Ask = "What is a constellation?", Options = new[] { "A group of stars that forms a pattern in the sky", "A group of planets around a star", "Another word for a galaxy", "The path of the Moon" }, Why = "The Southern Cross and Orion are constellations.",
                Slips = { new Slip { Option = 1, Code = "solar-system", Help = "That is a solar system." }, new Slip { Option = 2, Code = "galaxy", Help = "A galaxy has thousands of millions of stars." } }
            });
            Questions.Add(new Question
            {
                Concept = "Finding south", Marks = 2, Ask = "How do you find south with the Southern Cross?", Options = new[] { "Make its long line four and a half times as long, then drop straight down", "Look straight below the Cross", "Look at the brightest star", "Follow the two Pointers to the Moon" }, Why = "The end of the long line is the point around which the southern sky turns. South is straight below it.",
                Slips = { new Slip { Option = 1, Code = "below-cross", Help = "The Cross turns during the night. Only the point around which it turns stays in place." } }
            });
        }
    }

    /// <summary>Term 4: planet Earth and beyond.</summary>
    public class WordsSpace : Grade8Words
    {
        public override string Id => "words-space"; public override string Title => "Words of Term 4: planet Earth and beyond"; public override string Subject => "Physics";
        protected override (string, string[])[] Groups => new[]
        {
            ("The Sun and its planets", new[] { "Star: a ball of hot gas that makes its own light", "Planet: a large, round body that orbits a star and clears its path", "Orbit: the path of one body around another", "Gravity: the force that holds the planets around the Sun", "Solar System: the Sun and everything that orbits it", "Moon: a body that orbits a planet", "Nuclear reaction: hydrogen joins into helium in the Sun", "Axis: the line around which a planet spins" }),
            ("Small bodies and belts", new[] { "Asteroid: a piece of rock that orbits the Sun", "Comet: a ball of ice and dust with a tail near the Sun", "Dwarf planet: a round body that has not cleared its path", "Asteroid belt: the ring of rocks between Mars and Jupiter", "Kuiper belt: the ring of icy bodies past Neptune", "Meteor: a streak of light from a rock in our atmosphere", "Meteorite: a rock from space that reaches the ground" }),
            ("Conditions for life", new[] { "Atmosphere: the layer of gases around a planet", "Habitable zone: the distance from a star where water can be liquid", "Ozone layer: gas that absorbs harmful ultraviolet rays", "Greenhouse effect: gases in the air keep heat in", "Oxygen: the gas that we need to breathe", "Ultraviolet: rays from the Sun that burn the skin" }),
            ("Beyond the Solar System", new[] { "Galaxy: a huge group of stars held together by gravity", "Milky Way: the galaxy that we live in", "Universe: everything that exists", "Light year: the distance that light travels in one year", "Light minute: the distance that light travels in one minute", "Proxima Centauri: the nearest star after the Sun", "Andromeda: the nearest large galaxy to ours" }),
            ("Looking into space", new[] { "Constellation: a pattern of stars in the sky", "Optical telescope: an instrument that collects light from space", "Radio telescope: an instrument that collects radio waves from space", "Refracting telescope: a telescope that uses a lens", "Reflecting telescope: a telescope that uses a curved mirror", "SALT: the large optical telescope at Sutherland", "SKA: many radio dishes that work as one telescope", "Hubble: a telescope in orbit around the Earth" })
        };
        protected override void Ask() { Match(0, "The Sun and its planets", "Star", "Planet", "Orbit", "Gravity"); Match(1, "Small bodies", "Asteroid", "Comet", "Dwarf planet"); Match(3, "Beyond", "Galaxy", "Universe", "Light year"); Match(4, "Looking into space", "Constellation", "Optical telescope", "Radio telescope"); }
    }
}
