using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.Grade9Reason;

namespace Quest.Lab
{
    /// <summary>
    /// Two parallel streets AB and CD on the map of a town, and a road EF that crosses them at G and H. The learner takes the five pairs of angles one by one,
    /// says whether they are equal or add up to 180°, and turns the road to see that it stays true. Then street CD can turn too, and three of the pairs break.
    /// The eight angles are numbered as in an exam paper: the numbers are names, and never sizes.
    /// </summary>
    public class AngleDetective : MathsActivity
    {
        enum View { Streets, Names, Chain, Bent, Alternate, CoInterior, Path }
        const string Lines = "AB ∥ CD";
        const string Plain = "334155";      // the numbers of the angles
        const double High = 2.3, Wide = 0.3;
        static readonly string[] Pairs = { "Vertically opposite", "On a straight line", "Corresponding", "Alternate", "Co-interior" };
        static readonly string[] Shape = { "Two straight lines make an X, and the angles lie opposite each other.", "Together they make one straight line.", "Look for the letter F: both angles lie in the same place at their crossing.", "Look for the letter Z: the angles lie between the streets, on different sides of the road.", "Look for the letter U: the angles lie between the streets, on the same side of the road." };
        static bool Same(int pair) => pair == 0 || pair == 2 || pair == 3;

        /// <summary>An angle is a crossing (0 is G, 1 is H) and a corner: 0 above left, 1 above right, 2 below right, 3 below left.</summary>
        readonly struct Corner { public readonly int At, Way; public Corner(int at, int way) { At = at; Way = (way + 4) % 4; } }
        readonly (Corner one, Corner two)[] pairs = new (Corner, Corner)[5]; int shift; View view; bool[] said = new bool[5]; readonly HashSet<int> kept = new HashSet<int>(); bool solved;
        LabSlider turn, bend; LabChoice pair; EuclidBoard board; EuclidPin A, B, C, D, E, F, G, H, K; readonly EuclidAngle[,] angles = new EuclidAngle[2, 4]; readonly EuclidBand[] arms = new EuclidBand[2]; EuclidBand path; EuclidMark m1, m2; EuclidAngle square, rest;
        readonly EuclidPin[] tar = new EuclidPin[12]; readonly EuclidPin[] tips = new EuclidPin[4]; readonly List<Prop> homes = new List<Prop>();
        int start, chainAt, ax, aa, ab, cx, ca, cb, lean;

        public override string Id => "angle-detective";
        public override string Title => "Angle detective in the streets";
        public override string Topic => Grade9Maths.Lines;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the pairs of angles that are equal, and the pairs that add up to 180°, where a road crosses two parallel streets. Learn the reason for each pair.";
        public override string[] Method => new[]
        {
            "The streets AB and CD are parallel. The road EF crosses them at G and at H.",
            "Each crossing has four angles. The numbers 1 to 4 are their names, and not their sizes.",
            "Choose a pair. Two angles get a colour. Say first what you expect: are they equal, or do they add up to 180°?",
            "Turn the road, and see if it stays true. Then record the pair. Do all five pairs.",
            "At the end you can turn street CD as well. Which pairs still work?"
        };
        public override string Model => "The streets are straight lines in the measurements, and the map is flat. The houses are drawn much larger than they are.";
        public override string[] DataSheet => new[]
        {
            "`hat(G)_1` is the name of angle 1 at the point G.", "`A hat(G) E` is the angle at G, between GA and GE.", "Parallel lines (`AB || CD`) have the same arrows, and never meet.",
            "An exam also accepts short reasons, such as \"corresp ∠s; AB ∥ CD\". Always name the parallel lines."
        };

        protected override void Build()
        {
            Scene.Room = "AnalyticalTown"; Choose();
            foreach (var (x, y) in new[] { (-5.9, 0.0), (5.9, 0.0), (-8.2, 0.0), (8.2, 0.0), (-8.2, 4.0), (8.2, 4.0), (-8.2, -4.0), (8.2, -4.0) }) { var h = Scene.Add("AnalyticalHomes", x, 0, y); h.Turn = new V3(0, homes.Count * 90 % 360, 0); h.Scale = 0.9; homes.Add(h); }
            board = new EuclidBoard(Scene, -5.2, 5.2, -4.4, 4.4, ground: true) { Top = 64, Bottom = 62 };
            pair = Choice("pair", "Pair of angles", Pairs, () => { if (view == View.Streets) Message = Task; });
            turn = Slider("turn", "Turn the road EF", 45, 135, 1, start, "°"); bend = Slider("bend", "Turn street CD", -12, 12, 4, 0, "°", () => Message = bend.Value == 0 ? "The streets are parallel again." : "The streets are not parallel now. Compare the two angles of each pair.");
            pair.Visible = () => view == View.Streets || view == View.Bent; turn.Visible = () => view == View.Streets || view == View.Bent || view == View.Names; bend.Visible = () => view == View.Bent || view == View.Streets && kept.Count == 5;
            Button("equal", "They are equal", () => Say(true), true).Visible = () => Ask1; Button("sum", "Together they are 180°", () => Say(false), true).Visible = () => Ask1;
            Button("back", "Back to my five pairs", () => { view = View.Streets; bend.Value = 0; Message = Task; }, true).Visible = () => view != View.Streets;

            for (int i = 0; i < 12; i++) { tar[i] = board.Pin("", 0, 0); tar[i].Visible = false; }
            for (int i = 0; i < 3; i++) { var s = board.Piece("CBD5E1", tar[4 * i], tar[4 * i + 1], tar[4 * i + 2], tar[4 * i + 3]); s.Thick = 0.01; s.Lift = 0.005 + 0.004 * i; }
            A = board.Pin("A", -4.9, High); B = board.Pin("B", 4.9, High); C = board.Pin("C", -4.9, -High); D = board.Pin("D", 4.9, -High); G = board.Pin("G", 0, High); H = board.Pin("H", 0, -High); E = board.Pin("E", 0, 4); F = board.Pin("F", 0, -4); K = board.Pin("K", 0, 0); A.Side = B.Side = 90; C.Side = D.Side = 270;
            var ab1 = board.Band(EuclidBoard.Ink, A, B); var cd1 = board.Band(EuclidBoard.Ink, C, D); var ef1 = board.Band(EuclidBoard.Ink, E, F); foreach (var l in new[] { ab1, cd1, ef1 }) l.Line.Pixels = 2.5; ab1.Before = ab1.After = cd1.Before = cd1.After = 8;
            for (int i = 0; i < 4; i++) { tips[i] = board.Pin("", 0, 0); tips[i].Visible = false; }
            arms[0] = board.Band(EuclidBoard.Red, tips[0], G, tips[1]); arms[1] = board.Band(EuclidBoard.Blue, tips[2], H, tips[3]); foreach (var a in arms) a.Line.Pixels = 6;
            path = board.Band(EuclidBoard.Green, H, K); m1 = board.Parallel(A, B, 1); m2 = board.Parallel(C, D, 1); m1.At = m2.At = 0.9; square = board.Angle(D, H, K, EuclidBoard.Green, () => ""); rest = board.Angle(G, H, K, EuclidBoard.Blue, () => solved ? $"{90 - lean}°" : "?"); rest.Reach = 30;
            for (int at = 0; at < 2; at++) for (int way = 0; way < 4; way++) { var c = new Corner(at, way); var (a, v, b) = Ends(c); angles[at, way] = board.Angle(a, v, b, Plain, () => Words(c)); }

            bool twoX() => view == View.Alternate || view == View.CoInterior;
            Read("First angle", () => twoX() ? Words(new Corner(0, 0)) : view == View.Path ? $"{lean}°" : view == View.Chain ? $"{Num(chainAt % 2 == 1 ? start : 180 - start, 0)}°" : view == View.Names ? "?" : $"{Num(Size(pairs[pair.Index].one), 0)}°"); Read("Second angle", () => twoX() ? Words(new Corner(1, 0)) : view == View.Path && solved ? $"{90 - lean}°" : Seen ? $"{Num(Size(pairs[pair.Index].two), 0)}°" : "?");
            Formula = () =>
            {
                if (view == View.Alternate) return $"`A hat(G) H = {Alt1}`, `G hat(H) D = {Alt2}`"; if (view == View.CoInterior) return $"`B hat(G) H = {Co1}`, `G hat(H) D = {Co2}`";
                if (view == View.Path) return "`AB || CD`, `HK perp CD`"; if (view == View.Names || view == View.Chain) return "`AB || CD`";
                var (p, q) = pairs[pair.Index]; return $"`col({EuclidBoard.OnDarkRed} ; {NameOf(p)}) = {Num(Size(p), 0)}°`, `col({EuclidBoard.OnDarkBlue} ; {NameOf(q)}) = {(Seen ? Num(Size(q), 0) + "°" : "?")}`";
            };
            Table.Columns = new[] { new Column("Pair"), new Column("First angle", "°", 0), new Column("Second angle", "°", 0), new Column("What is true") }; Table.Needed = 5;
            Message = Task; Ask();
        }

        void Choose()
        {
            shift = 1 + Random.Next(3); do start = 52 + Random.Next(77); while (Math.Abs(start - 90) < 8);
            int a = Random.Next(4), b = Random.Next(4), c = Random.Next(4), s = Random.Next(2); pairs[0] = (new Corner(Random.Next(2), a), default); pairs[0].two = new Corner(pairs[0].one.At, a + 2); pairs[1] = (new Corner(Random.Next(2), b), default); pairs[1].two = new Corner(pairs[1].one.At, b + 1);
            pairs[2] = (new Corner(0, c), new Corner(1, c)); pairs[3] = (new Corner(0, 2 + s), new Corner(1, s)); pairs[4] = (new Corner(0, 2 + s), new Corner(1, 1 - s));
            chainAt = Random.Next(4);
            do { aa = 10 + Random.Next(45); ab = 5 + Random.Next(40); ax = aa + ab; } while (!Nice(ax + aa) || aa == ab);
            do { ca = 5 + Random.Next(50); cb = 5 + Random.Next(40); cx = (180 - ca + cb) / 5; } while ((180 - ca + cb) % 5 != 0 || !Nice(3 * cx - cb) || ca + cb == cx || ca == cb);
            lean = 52 + Random.Next(25);
        }
        static bool Nice(int angle) => angle >= 50 && angle <= 130 && Math.Abs(angle - 90) >= 5;
        string Alt1 => $"{Sum((1, "x"), (aa, ""))}°"; string Alt2 => $"{Sum((2, "x"), (-ab, ""))}°"; string Co1 => $"{Sum((2, "x"), (ca, ""))}°"; string Co2 => $"{Sum((3, "x"), (-cb, ""))}°";

        // ---- the eight angles
        (EuclidPin, EuclidPin, EuclidPin) Ends(Corner c) { bool left = c.Way == 0 || c.Way == 3, up = c.Way < 2; return c.At == 0 ? (left ? A : B, G, up ? E : H) : (left ? C : D, H, up ? G : F); }
        /// <summary>The number of an angle. At H the numbers start at another corner, so that equal numbers never mean equal angles.</summary>
        int Number(Corner c) => c.At == 0 ? c.Way + 1 : (c.Way + shift) % 4 + 1;
        string NameOf(Corner c) => $"hat({(c.At == 0 ? "G" : "H")})_{Number(c)}";
        /// <summary>The size, from the two sliders alone. Above right and below left are the angle of the road with the street.</summary>
        double Size(Corner c) { double t = turn.Value - (c.At == 1 ? bend.Value : 0); return c.Way % 2 == 1 ? t : 180 - t; }
        string Words(Corner c)
        {
            if (view == View.Alternate) return solved ? $"{ax + aa}°" : c.At == 0 ? $"`{Alt1}`" : $"`{Alt2}`"; if (view == View.CoInterior) return solved ? (c.At == 0 ? $"{2 * cx + ca}°" : $"{3 * cx - cb}°") : c.At == 0 ? $"`{Co1}`" : $"`{Co2}`";
            return view == View.Path ? $"{lean}°" : $"{Number(c)}";
        }

        // ---- the five pairs
        bool Seen => view == View.Bent || view == View.Streets && said[pair.Index];
        bool Ask1 => view == View.Streets && !said[pair.Index];
        string Task => kept.Count == 5 ? "You have all five pairs. Now turn street CD a little: which pairs still work? Then go to the questions." : kept.Contains(pair.Index) ? "You have this pair. Choose another one." : said[pair.Index] ? "Turn the road: does it stay true? Then record this pair." : $"{Pairs[pair.Index]}. {Shape[pair.Index]} Are the red angle and the blue angle equal, or do they add up to 180°?";
        void Say(bool equal)
        {
            int i = pair.Index; double one = Size(pairs[i].one), two = Size(pairs[i].two);
            if (equal == Same(i)) { said[i] = true; Message = equal ? "Yes, they are equal. Turn the road: does it stay true? Then record this pair." : $"Yes: `{Num(one, 0)}° + {Num(two, 0)}° = 180°`. Turn the road: does it stay true? Then record this pair."; }
            else Message = equal ? "Look again. Is one of them smaller than 90°, and the other one larger?" : "Look again. Both angles open equally wide. Do they have to add up to 180°?";
        }

        protected override Cell[] Measure()
        {
            int i = pair.Index; if (view != View.Streets) { Message = "Go back to your five pairs first."; return null; }
            if (!said[i]) { Message = "First say what you expect: are they equal, or do they add up to 180°?"; return null; }
            if (kept.Contains(i)) { Message = Task; return null; } if (bend.Value != 0) { Message = "Turn street CD back first, so that the streets are parallel."; return null; }
            kept.Add(i); Message = kept.Count == 5 ? Task : "Recorded. Choose the next pair."; return new Cell[] { Pairs[i], Size(pairs[i].one), Size(pairs[i].two), Same(i) ? "equal" : "together 180°" };
        }

        protected override void Tick(double dt)
        {
            bool free = view == View.Streets || view == View.Bent, names = view == View.Names || view == View.Chain, x = view == View.Alternate || view == View.CoInterior, walk = view == View.Path;
            double road = view == View.Alternate ? ax + aa : view == View.CoInterior ? 3 * cx - cb : walk ? lean : view == View.Chain ? start : turn.Value, tilt = free ? bend.Value : 0, r = road * Math.PI / 180, q = tilt * Math.PI / 180, go = Math.Cos(r) / Math.Sin(r);
            G.To(go * High, High); H.To(-go * High, -High); double end = 4.15; E.To(go * end, end); F.To(-go * end, -end); E.Side = road < 90 ? 0 : 180; F.Side = road < 90 ? 180 : 0;
            C.To(-4.9, H.Y + (-4.9 - H.X) * Math.Tan(q)); D.To(4.9, H.Y + (4.9 - H.X) * Math.Tan(q)); C.Side = C.Y < -3.2 ? 90 : 270; D.Side = D.Y < -3.2 ? 90 : 270;
            G.Side = Free(0, road, tilt); H.Side = Free(1, road, tilt);
            Street(0, A.At, B.At); Street(1, C.At, D.At); Street(2, E.At, F.At);
            // the coloured pair, with arms that draw the letter
            var (one, two) = view == View.Alternate ? (new Corner(0, 3), new Corner(1, 1)) : view == View.CoInterior ? (new Corner(0, 2), new Corner(1, 1)) : walk ? (new Corner(0, 1), default) : view == View.Chain ? (new Corner(0, chainAt), default) : pairs[pair.Index];
            foreach (var a in angles) { a.Visible = names || free; a.Colour = Plain; a.Alpha = 0; a.Square = false; a.Arcs = 1; a.Reach = 17; }
            void Paint(Corner c, string colour) { var a = angles[c.At, c.Way]; a.Visible = true; a.Colour = colour; a.Alpha = 0.4; a.Reach = 24; }
            if (!names || view == View.Chain) Paint(one, EuclidBoard.Red); if (free || x) Paint(two, EuclidBoard.Blue);
            arms[0].Visible = arms[1].Visible = free || x; if (free || x) { Arm(0, one); Arm(1, two); }
            K.To(H.X, 0.9); K.Visible = path.Visible = square.Visible = walk; square.Reach = 14;
            rest.Visible = walk; m1.Visible = true; m2.Visible = tilt == 0;
            board.Update();
        }
        /// <summary>The place of the name G or H: in the widest corner that has no coloured angle.</summary>
        double Free(int at, double road, double tilt)
        {
            var (p, q) = pairs[pair.Index]; bool taken(int way) => (view == View.Streets || view == View.Bent) && (p.At == at && p.Way == way || q.At == at && q.Way == way) || view == View.Alternate && way == (at == 0 ? 3 : 1) || view == View.CoInterior && way == (at == 0 ? 2 : 1) || view == View.Path && way == 1;
            double Middle(int way) { double t = road, s = at == 1 ? tilt : 0; return way == 1 ? (s + t) / 2 : way == 0 ? (t + 180 + s) / 2 : way == 3 ? (180 + s + 180 + t) / 2 : (180 + t + 360 + s) / 2; }
            double Open(int way) => way % 2 == 1 ? road - (at == 1 ? tilt : 0) : 180 - road + (at == 1 ? tilt : 0);
            return Middle(Enumerable.Range(0, 4).Where(w => !taken(w)).OrderByDescending(Open).First());
        }
        void Arm(int i, Corner c)
        {
            var (a, v, b) = Ends(c); arms[i].Pins[1] = v; double long1 = Math.Min(1.9, EuclidBoard.Length(v.At, a.At)), all = EuclidBoard.Length(v.At, b.At), long2 = b == G || b == H ? all / 2 : Math.Min(1.6, all);
            void Tip(EuclidPin t, EuclidPin to, double far) { double d = EuclidBoard.Length(v.At, to.At); t.To(v.X + (to.X - v.X) * far / d, v.Y + (to.Y - v.Y) * far / d); }
            Tip(tips[2 * i], a, long1); Tip(tips[2 * i + 1], b, long2);
        }
        void Street(int i, (double x, double y) p, (double x, double y) q)
        {
            double d = EuclidBoard.Length(p, q), ux = (q.x - p.x) / d, uy = (q.y - p.y) / d, more = i == 2 ? 3 : 8, w = Wide;
            tar[4 * i].To(p.x - ux * more - uy * w, p.y - uy * more + ux * w); tar[4 * i + 1].To(q.x + ux * more - uy * w, q.y + uy * more + ux * w); tar[4 * i + 2].To(q.x + ux * more + uy * w, q.y + uy * more - ux * w); tar[4 * i + 3].To(p.x - ux * more + uy * w, p.y - uy * more - ux * w);
        }

        // ---- the questions
        Action Look(View to, string say, Action also = null) => () => { view = to; solved = false; bend.Value = 0; also?.Invoke(); Message = say; };

        void Ask()
        {
            var (v1, v2) = pairs[0]; var (c1, c2) = pairs[2]; var (a1, a2) = pairs[3]; var (o1, o2) = pairs[4]; string Two((Corner, Corner) p) => $"`{NameOf(p.Item1)}` and `{NameOf(p.Item2)}`";
            Questions.Add(new Question
            {
                Concept = "Names of pairs of angles", Marks = 2, Level = 1, Ask = "The road EF crosses the parallel streets AB and CD. Press Show me, and find each pair on the map. Choose the name of each pair.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Pair", "Name" }, Rows = new[] { Two((v1, v2)) + " | [0]", Two((c1, c2)) + " | [1]", Two((a1, a2)) + " | [2]", Two((o1, o2)) + " | [3]" },
                    All = new[]
                    {
                        new Gap("vertically opposite angles", "angles on a straight line", "corresponding angles") { Help = "They have the same point, and they lie opposite each other." }, new Gap("corresponding angles", "alternate angles", "vertically opposite angles") { Help = "Each of them lies in the same place at its own crossing." },
                        new Gap("alternate angles", "co-interior angles", "corresponding angles") { Help = "Both lie between the streets, on different sides of the road." }, new Gap("co-interior angles", "alternate angles", "corresponding angles") { Help = "Both lie between the streets, on the same side of the road." }
                    }
                },
                Why = "The numbers only name the angles. Look at the place of each angle, not at its number.", Show = Look(View.Names, "The eight angles have numbers. Find the two angles of each line in the question.")
            });
            // from one angle at G to an angle at H, with a reason for each step
            var first = new Corner(0, chainAt); var opposite = new Corner(0, chainAt + 2); var low = new Corner(1, chainAt + 2); var beside = new Corner(1, chainAt + 3); int size = (int)(chainAt % 2 == 1 ? start : 180 - start);
            Questions.Add(new Question
            {
                Concept = "Steps with reasons on parallel lines", Marks = 3, Level = 2, Ask = $"`AB || CD` and `{NameOf(first)} = {size}°`. Find the other three angles, step by step. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"`{NameOf(first)} = {size}°` | {R.Given}", $"`{NameOf(opposite)} = {size}°` | [0]", $"`{NameOf(low)} =` [1] | [2]", $"`{NameOf(beside)} =` [3] | [4]" },
                    All = new[]
                    {
                        new Gap(R.VertOpp, R.Line, R.Corresp(Lines)) { Help = "Both angles are at G, on opposite sides." }, new Gap($"{size}°", $"{180 - size}°", "90°") { Help = "Compare it with the angle in the line above. They lie in the same place at their crossings." },
                        new Gap(R.Corresp(Lines), R.Alt(Lines), R.CoInt(Lines)) { Help = "Compare it with the angle in the line above. Where does each of them lie at its crossing?" }, new Gap($"{180 - size}°", $"{size}°", $"{360 - size}°") { Help = "These two angles lie next to each other on one street." },
                        new Gap(R.Line, R.VertOpp, R.Sum) { Help = "These two angles lie next to each other at H." }
                    }
                },
                Why = "Each step needs its own reason. In an exam, a right size without a reason often loses a mark.", Show = Look(View.Chain, $"The red angle is {size}°. Go on from it, one step at a time.")
            });
            string alt = R.Alt(Lines), co = R.CoInt(Lines);
            Questions.Add(new Question
            {
                Concept = "Find x from alternate angles", Marks = 3, Level = 3, Unit = "°", Ask = $"`AB || CD`, `A hat(G) H = {Alt1}` and `G hat(H) D = {Alt2}`. Calculate `x`.", Reply = Reply.Exact($"{ax}"),
                Slips = { new Slip { Code = "equal-not-180", Typed = () => new Fraction(180 - aa + ab, 3).ToString(), Help = "You added the two angles to get 180°. Which letter do they make: a Z or a U?" }, new Slip { Code = "angle-not-x", Typed = () => $"{ax + aa}", Help = "That is the size of the angles. The question asks for x." }, new Slip { Code = "sign-across", Typed = () => $"{Math.Abs(aa - ab)}", Help = "Check the sign of the number that you moved to the other side." } },
                Working = () => new[] { $"`{Sum((1, "x"), (aa, ""))} = {Sum((2, "x"), (-ab, ""))}` ({alt})", $"`{aa} + {ab} = 2x - x`", $"`x = {ax}°`" },
                Show = Look(View.Alternate, "Follow the red and blue lines. Which letter do they make? What do you know about those two angles?"), Prove = Look(View.Alternate, $"Both angles are {ax + aa}°, so your `x` is right.", () => solved = true)
            });
            Questions.Add(new Question
            {
                Concept = "Find x from co-interior angles", Marks = 3, Level = 3, Unit = "°", Ask = $"`AB || CD`, `B hat(G) H = {Co1}` and `G hat(H) D = {Co2}`. Calculate `x`.", Reply = Reply.Exact($"{cx}"),
                Slips = { new Slip { Code = "180-not-equal", Typed = () => $"{ca + cb}", Help = "You made the two angles equal. Is one of them clearly larger than the other?" }, new Slip { Code = "angle-not-x", Typed = () => $"{3 * cx - cb}", Help = "That is the size of one of the angles. The question asks for x." } },
                Working = () => new[] { $"`{Sum((2, "x"), (ca, ""))} + {Sum((3, "x"), (-cb, ""))} = 180` ({co})", $"`{Sum((5, "x"), (ca - cb, ""))} = 180`", $"`x = {cx}°`" },
                Show = Look(View.CoInterior, "Follow the red and blue lines. Which letter do they make? What do you know about those two angles?"), Prove = Look(View.CoInterior, $"`{2 * cx + ca}° + {3 * cx - cb}° = 180°`, so your `x` is right.", () => solved = true)
            });
            Questions.Add(new Question
            {
                Concept = "Pairs that need parallel lines", Marks = 2, Level = 2, Uses = new[] { "pair", "bend" }, Ask = "Street CD turns, so that it is NOT parallel to AB. For which pairs is the rule still true? Choose all of them.",
                Options = new[] { "Vertically opposite angles", "Angles on a straight line", "Corresponding angles", "Alternate angles", "Co-interior angles" }, Rights = new[] { 0, 1 },
                Why = $"The other three rules need parallel lines. So their reasons must name the lines, as in \"{alt}\".", Show = Look(View.Bent, "Now CD is not parallel to AB. Choose each pair, and compare the two angles.", () => bend.Value = 8)
            });
            Questions.Add(new Question
            {
                Concept = "Parallel and perpendicular lines together", Marks = 3, Level = 3, Unit = "°", Ask = $"`AB || CD` and `E hat(G) B = {lean}°`. A footpath HK starts at H, and `HK perp CD`. Calculate the size of `G hat(H) K`.", Reply = Reply.Exact($"{90 - lean}"),
                Slips = { new Slip { Code = "not-from-90", Typed = () => $"{180 - lean}", Help = "You used 180°. Which size does the angle between HK and CD have?" }, new Slip { Code = "whole-angle", Typed = () => $"{lean}", Help = "That is the angle between the road and HD. The footpath makes another angle with the road." } },
                Working = () => new[] { $"`G hat(H) D = E hat(G) B = {lean}°` ({R.Corresp(Lines)})", $"`K hat(H) D = 90°` (`HK perp CD`)", $"`G hat(H) K = 90° - {lean}° = {90 - lean}°`" },
                Show = Look(View.Path, "The green footpath makes an angle of 90° with CD. Find the angle between the road and HD first."), Prove = Look(View.Path, $"`{lean}° + {90 - lean}° = 90°`.", () => solved = true)
            });
        }
    }
}
