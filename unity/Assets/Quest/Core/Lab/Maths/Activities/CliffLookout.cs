using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, trigonometry in two dimensions. A coast guard stands at O on top of a cliff OF and looks down at boats on the sea. The
    /// learner moves the boats until the angle of depression is right, and sees the right-angled triangle OFB with its common side OF.
    /// 1 unit is 1 m.
    /// </summary>
    public class CliffLookout : MathsActivity, IGrade10
    {
        class Round { public int High, Angle; }
        Round[] rounds; int round; bool secret;
        Plane plane; Outline cliff, tower, sight, sight2, level, arcTop, arcBoat, arcTop2, height, sea; Spot o, f, b, b2, t; Name beta, betaBoat, beta2, nameH, nameD; Handle boat, top;
        LabSlider h, d, d2; LabChoice boats;

        public override string Id => "cliff-lookout";
        public override string Title => "The coast guard's lookout";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Move boats on the sea below a cliff until the angle of depression is right. See the right-angled triangle in the problem, and why the angle of depression equals the angle of elevation.";
        public override string[] Method => new[]
        {
            "The coast guard stands at `O` on top of the cliff `OF`. The line `OB` is the line of sight to the boat `B`.",
            "The angle of depression is measured DOWN from the horizontal at `O`. The angle of elevation is measured UP from the sea at `B`.",
            "Drag the boat, or use the sliders. Each round gives the height of the cliff and an angle. Work out where the boat must be, then move it there and record it.",
            "Choose Two boats to see two triangles with the same side `OF`."
        };
        public override string Model => "The sea is flat, and the coast guard's eyes are at the top of the cliff. A real cliff is not upright, and the earth curves a little over long distances.";
        public override string[] DataSheet => new[] { "`tan beta = (opposite)/(adjacent) = (OF)/(FB)`", "Angle of depression = angle of elevation (alt `angle`s, the horizontal at `O` `||` the sea)" };

        double H => h.Value; double D => d.Value; double Beta => Math.Atan2(H, D) * 180 / Math.PI; double Beta2 => Math.Atan2(H, d2.Value) * 180 / Math.PI;
        bool Two => boats.Index == 1;

        protected override void Build()
        {
            Scene.Room = "FunctionsSea";
            plane = new Plane(Scene, -10, 64, -3, 48) { StepX = 10, StepY = 10, BoardAlpha = 0.8, NameX = "distance (m)", NameY = "height (m)" };
            sea = plane.Polygon("0EA5E9", "7DD3FC", (0, 0), (64, 0), (64, -3), (0, -3)); sea.Alpha = 0.6; sea.Pixels = 0;
            cliff = plane.Polygon("78350F", "B45309", (-10, 0), (0, 0), (0, 25), (-10, 25)); cliff.Alpha = 0.55; cliff.Pixels = 2;
            tower = plane.Polygon("334155", "94A3B8", (0, 0)); tower.Alpha = 0.6; tower.Pixels = 2; tower.Visible = false;
            height = plane.Line(Y); height.Pixels = 6; level = plane.Line(Grey); level.Dashed = true; level.Pixels = 2;
            sight = plane.Line(R); sight.Pixels = 5; sight2 = plane.Line("7C3AED"); sight2.Pixels = 5;
            arcTop = plane.Line(Red); arcTop.Pixels = 2.5; arcBoat = plane.Line(Red); arcBoat.Pixels = 2.5; arcTop2 = plane.Line("7C3AED"); arcTop2.Pixels = 2.5;
            o = plane.Spot(Ink, 0, 25, "O", 135); f = plane.Spot(Ink, 0, 0, "F", 225); b = plane.Spot(Ink, 30, 0, "B", 300); b2 = plane.Spot(Ink, 50, 0, "C", 300); t = plane.Spot(Ink, 0, 0, "T", 45); t.Visible = t.Name.Visible = false;
            beta = plane.Name("`beta`", 0, 0, 0, Red); betaBoat = plane.Name("`beta`", 0, 0, 90, Red); beta2 = plane.Name("`alpha`", 0, 0, 0, "7C3AED");
            nameH = plane.Name("", 0, 0, 180, Y); nameD = plane.Name("", 0, 0, 270, X);

            h = Slider("h", "Height of the cliff `OF`", 10, 40, 5, 25, "m"); h.Format = v => Num(v) + " m";
            d = Slider("d", "Boat `B` from the foot `F`", 5, 60, 1, 30, "m"); d.Format = v => secret ? "?" : Num(v) + " m";
            d2 = Slider("d2", "Boat `C` from the foot `F`", 5, 60, 1, 50, "m"); d2.Visible = () => Two;
            boats = Choice("boats", "Boats on the sea", new[] { "One boat", "Two boats" });
            Button("back", "Back to the rounds", () => { secret = false; tower.Visible = false; Clue(); }, true).Visible = () => secret || tower.Visible;
            boat = plane.Grip("boat", "boat B", 30, 0, (x, y) => d.Set(Math.Max(5, Math.Min(60, Math.Round(x)))), 0, Red);
            top = plane.Grip("top", "top of the cliff", 0, 25, (x, y) => h.Set(Math.Max(10, Math.Min(40, Math.Round(y / 5) * 5))), 0, Y);

            Formula = () => secret ? "`tan beta = ?`" : $"`tan beta = col({LightY} ; OF)/col({LightX} ; FB) = col({LightY} ; {Num(H)})/col({LightX} ; {Num(D)})`, so `beta = {Fixed(Beta, 1)}°`";
            Read("Depression", () => secret ? "?" : $"`beta = {Fixed(Beta, 1)}°`");
            Read("Cliff OF", () => $"{Num(H)} m");
            Read("Boat FB", () => secret ? "?" : $"{Num(D)} m");
            Read("Sight OB", () => secret ? "?" : $"{Fixed(Math.Sqrt(H * H + D * D), 2)} m");
            Table.Columns = new[] { new Column("Round", "", 0), new Column("`OF`", "m", 0), new Column("`beta`", "°", 0), new Column("`FB`", "m", 0), new Column("`(OF)/(tan beta)`", "m", 2) }; Table.Needed = 3; Table.MaxRows = 3;
            rounds = new Round[3]; var used = new HashSet<int>();
            for (int i = 0; i < 3; i++)
            {
                Round r; do r = new Round { High = 10 + 5 * Random.Next(7), Angle = 5 * (3 + Random.Next(10)) }; while (used.Contains(r.Angle) || r.High / Tan(r.Angle) < 6 || r.High / Tan(r.Angle) > 59 || Math.Abs(Math.Atan2(r.High, Math.Round(r.High / Tan(r.Angle))) * 180 / Math.PI - r.Angle) > 0.5);
                used.Add(r.Angle); rounds[i] = r;
            }
            Clue(); Ask();
        }

        void Clue() => Message = round > 2 ? "All three rounds are recorded. Compare `FB` with `(OF)/(tan beta)` in the table. Then answer the questions." : $"Round {round + 1} of 3: the cliff is {rounds[round].High} m high. Move the boat to where the angle of depression from `O` is {rounds[round].Angle}°. Then record it.";

        protected override void Tick(double dt)
        {
            plane.Fill(66, 64);
            cliff.Points = new[] { (-10.0, 0.0), (0.0, 0.0), (0.0, H), (-10.0, H) };
            height.To((0, 0), (0, H)); o.To(0, H); f.To(0, 0); b.To(D, 0); plane.Put(boat, D, 0); plane.Put(top, 0, H);
            sight.To((0, H), (D, 0)); level.To((0, H), (Math.Min(63, Math.Max(D, Two ? d2.Value : 0) + 6), H));
            double r = 6; arcTop.Points = Plane.Round(0, H, r, -Beta, 0); arcBoat.Points = Plane.Round(D, 0, r * 0.8, 180 - Beta, 180);
            beta.To(r * 1.35 * Cos(Beta / 2), H - r * 1.35 * Sin(Beta / 2)); beta.Side = -Beta / 2; betaBoat.To(D - r * 1.1 * Cos(Beta / 2), r * 1.1 * Sin(Beta / 2)); betaBoat.Side = 180 - Beta / 2;
            beta.Visible = betaBoat.Visible = arcTop.Visible = arcBoat.Visible = !secret;
            nameH.To(0, H / 2); nameH.Text = $"{Num(H)} m"; nameD.To(D / 2, 0); nameD.Text = secret ? "?" : $"{Num(D)} m";
            b2.Visible = b2.Name.Visible = sight2.Visible = arcTop2.Visible = beta2.Visible = Two;
            if (Two) { double e = d2.Value; b2.To(e, 0); sight2.To((0, H), (e, 0)); arcTop2.Points = Plane.Round(0, H, r * 1.7, -Beta2, 0); beta2.To(r * 2.1 * Cos(Beta2 / 2), H - r * 2.1 * Sin(Beta2 / 2)); beta2.Text = "`alpha`"; }
        }

        protected override Cell[] Measure()
        {
            if (secret || tower.Visible) { Message = "Go back to the rounds first."; return null; }
            if (round > 2) { Message = "All three rounds are recorded."; return null; }
            var want = rounds[round];
            if (H != want.High) { Message = $"This round's cliff is {want.High} m high. Set the height first."; return null; }
            double need = want.High / Tan(want.Angle);
            if (Math.Abs(Beta - want.Angle) > 0.6)
            {
                Message = Beta > want.Angle ? $"The angle is {Fixed(Beta, 1)}°, too steep: the boat is too close to the cliff. Use `FB = (OF)/(tan {want.Angle}°)`." : $"The angle is {Fixed(Beta, 1)}°, too flat: the boat is too far away. Use `FB = (OF)/(tan {want.Angle}°)`.";
                return null;
            }
            var row = new Cell[] { round + 1, H, want.Angle, D, need }; round++;
            Clue(); Message = $"Recorded. `tan {want.Angle}° = {Num(H)}/(FB)`, so `FB = {Fixed(need, 2)}` m. The boat moves in whole metres. " + Message; return row;
        }

        // ---- the questions
        Action Look(string say, double high, double far, bool two = false, double far2 = 50, bool hide = false) => () => { secret = hide; tower.Visible = false; t.Visible = t.Name.Visible = false; h.Value = high; d.Value = far; boats.Index = two ? 1 : 0; d2.Value = far2; Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Depression equals elevation", Marks = 1, Level = 1, Ask = "Why is the angle of depression from `O` to `B` equal to the angle of elevation from `B` to `O`?",
                Options = new[] { "They are alternate angles: the horizontal at `O` is parallel to the sea", "They are vertically opposite angles", "They are corresponding angles on the line `OF`", "The triangle `OFB` is isosceles" }, Right = 0,
                Why = "The horizontal line through `O` and the sea `FB` are parallel. The line of sight `OB` cuts both, so the two angles are alternate angles.",
                Slips = { new Slip { Option = 2, Code = "which-parallel-lines", Help = "Which two lines are parallel, and which line cuts them?" }, new Slip { Option = 3, Code = "isosceles-triangle", Help = "The sides `OF` and `FB` are not equal in most cases." } },
                Show = Look("Look at the dashed horizontal line at O and the sea. How do they lie?", 25, 35), Prove = Look("The line of sight cuts two parallel lines. The two red angles are alternate.", 25, 35)
            });

            int dist = 15 + Random.Next(46), up = 20 + Random.Next(36); while (Math.Abs(up - 45) < 3) up = 20 + Random.Next(36); double tall = dist * Math.Tan(up * Math.PI / 180);
            Questions.Add(new Question
            {
                Concept = "Height from an angle of elevation", Marks = 3, Level = 2, Unit = "m", Ask = $"From a point on level ground, {dist} m from the foot of a tower, the angle of elevation of the top of the tower is {up}°. Calculate the height of the tower. Round your answer to TWO decimal places.", Reply = Reply.Rounded(tall, 2),
                Slips =
                {
                    new Slip { Code = "sin-for-tan", Typed = () => Fixed(dist * Math.Sin(up * Math.PI / 180), 2), Help = "You know the side next to the angle and want the side opposite it. Which ratio uses those two?" },
                    new Slip { Code = "divided", Typed = () => Fixed(dist / Math.Tan(up * Math.PI / 180), 2), Help = $"`tan {up}° = (height)/{dist}`. Multiply both sides by {dist}." }
                },
                Working = () => new[] { $"`tan {up}° = h/{dist}`", $"`h = {dist} tan {up}°`", $"`h = {Fixed(tall, 2)}` m" },
                Show = Look("Turn the picture around in your head: the tower is the cliff, and the point on the ground is the boat.", 30, dist), Prove = Look("The height is opposite the angle, and the distance is adjacent to it.", 30, dist)
            });

            int hi = 10 + 5 * Random.Next(7), dep = 15 + Random.Next(46); double away = hi / Math.Tan(dep * Math.PI / 180);
            while (away > 60 || away < 5 || Math.Abs(dep - 45) < 3) { dep = 15 + Random.Next(46); away = hi / Math.Tan(dep * Math.PI / 180); }
            Questions.Add(new Question
            {
                Concept = "Distance from an angle of depression", Marks = 3, Level = 2, Unit = "m", Ask = $"From the top `O` of a cliff {hi} m high, the angle of depression of a boat `B` is {dep}°. Calculate the distance from the boat to the foot `F` of the cliff. Round your answer to TWO decimal places.", Reply = Reply.Rounded(away, 2),
                Slips =
                {
                    new Slip { Code = "multiplied", Typed = () => Fixed(hi * Math.Tan(dep * Math.PI / 180), 2), Help = "The angle of depression is equal to the angle at `B`. At `B`, the cliff is the opposite side and `FB` is the adjacent side." },
                    new Slip { Code = "line-of-sight", Typed = () => Fixed(hi / Math.Sin(dep * Math.PI / 180), 2), Help = "That is the line of sight `OB`, the hypotenuse. The question asks for `FB` along the sea." }
                },
                Working = () => new[] { $"`hat(B) = {dep}°` (alt `angle`s)", $"`tan {dep}° = {hi}/(FB)`", $"`FB = {hi}/(tan {dep}°) = {Fixed(away, 2)}` m" },
                Show = Look("The angle at B is the same as the angle of depression. Which sides of the triangle does it use?", hi, 30, false, 50, true), Prove = Look("Here the angle of depression is right.", hi, Math.Round(away))
            });

            int hh, near, farA; double n1, n2;
            do { hh = 15 + 5 * Random.Next(5); farA = 20 + Random.Next(16); near = farA + 10 + Random.Next(20); n1 = hh / Math.Tan(near * Math.PI / 180); n2 = hh / Math.Tan(farA * Math.PI / 180); } while (n2 > 60 || n2 - n1 < 8 || n1 < 5);
            Questions.Add(new Question
            {
                Concept = "Two boats on the same side", Marks = 4, Level = 3, Unit = "m", Ask = $"The cliff `OF` is {hh} m high. From `O`, the angles of depression of two boats `B` and `C`, on the same side of the cliff and in line with `F`, are {near}° and {farA}°. Calculate the distance `BC` between the boats. Round your answer to TWO decimal places.", Reply = Reply.Rounded(n2 - n1, 2),
                Slips =
                {
                    new Slip { Code = "added-distances", Typed = () => Fixed(n1 + n2, 2), Help = "Both boats are on the same side of the cliff. `BC = FC - FB`." },
                    new Slip { Code = "one-triangle", Typed = () => Fixed(n2, 2), Help = "That is `FC`, from the cliff to the far boat. Take away `FB`." }
                },
                Working = () => new[] { $"`FB = {hh}/(tan {near}°) = {Fixed(n1, 2)}` m", $"`FC = {hh}/(tan {farA}°) = {Fixed(n2, 2)}` m", $"`BC = FC - FB = {Fixed(n2 - n1, 2)}` m" },
                Show = Look("Choose two boats. Both triangles have the side OF. Work out each distance from F first.", hh, 20, true, 50, true), Prove = Look("BC is the difference of the two distances from F.", hh, Math.Round(n1), true, Math.Round(n2))
            });

            int hx = 10 + 5 * Random.Next(7), dx = 8 + Random.Next(50); while (Math.Abs(hx - dx) < 3) dx = 8 + Random.Next(50); double angle = Math.Atan2(hx, dx) * 180 / Math.PI;
            Questions.Add(new Question
            {
                Concept = "An angle from two sides", Marks = 2, Level = 2, Unit = "°", Ask = $"A boat is {dx} m from the foot of a cliff that is {hx} m high. Calculate the angle of depression of the boat from the top of the cliff. Round your answer to TWO decimal places.", Reply = Reply.Rounded(angle, 2),
                Slips =
                {
                    new Slip { Code = "angle-with-the-cliff", Typed = () => Fixed(90 - angle, 2), Help = "That is the angle between the line of sight and the cliff. The angle of depression is measured from the HORIZONTAL." },
                    new Slip { Code = "radians", Typed = () => Fixed(angle * Math.PI / 180, 2), Help = "Your calculator is in radians. Set it to degrees (DEG)." }
                },
                Working = () => new[] { $"`tan beta = {hx}/{dx}`", $"`beta = {Fixed(angle, 2)}°`" },
                Show = Look("Which ratio uses the height and the distance along the sea?", hx, dx, false, 50, true), Prove = Look("The reading shows this angle.", hx, dx)
            });

            int win = 10 + 5 * Random.Next(3), down = 25 + Random.Next(21), upA = 20 + Random.Next(26); double gap = win / Math.Tan(down * Math.PI / 180), above = gap * Math.Tan(upA * Math.PI / 180);
            while (gap > 45 || gap < 10 || win + above > 46 || Math.Abs(gap - win) < 1.5) { down = 25 + Random.Next(21); upA = 20 + Random.Next(26); gap = win / Math.Tan(down * Math.PI / 180); above = gap * Math.Tan(upA * Math.PI / 180); }
            Questions.Add(new Question
            {
                Concept = "Elevation and depression from one window", Marks = 4, Level = 3, Unit = "m", Ask = $"A window `O` is {win} m above the ground. From `O`, the angle of depression of the foot of a building across the road is {down}°, and the angle of elevation of the top `T` of that building is {upA}°. Calculate the height of the building. Round your answer to TWO decimal places.", Reply = Reply.Rounded(win + above, 2),
                Slips =
                {
                    new Slip { Code = "top-part-only", Typed = () => Fixed(above, 2), Help = "That is only the part of the building above the window. Add the height of the window." },
                    new Slip { Code = "same-triangle", Typed = () => Fixed(win + win * Math.Tan(upA * Math.PI / 180), 2), Help = "First find the width of the road from the angle of depression. Then use it in the upper triangle." }
                },
                Working = () => new[] { $"width of the road `= {win}/(tan {down}°) = {Fixed(gap, 2)}` m", $"part above the window `= {Fixed(gap, 2)} tan {upA}° = {Fixed(above, 2)}` m", $"height `= {win} + {Fixed(above, 2)} = {Fixed(win + above, 2)}` m" },
                Show = () => { Look("Two right-angled triangles share the horizontal line from O. Find its length first.", win, Math.Round(gap), false, 50, true)(); Building(gap, win + above); },
                Prove = () => { Look("The upper triangle uses the same width of the road.", win, Math.Round(gap))(); Building(gap, win + above); }
            });

            int foot = 1 + Random.Next(4), lean = 55 + 5 * Random.Next(6); double ladder = foot / Math.Cos(lean * Math.PI / 180);
            Questions.Add(new Question
            {
                Concept = "A ladder against a wall", Marks = 2, Level = 2, Unit = "m", Ask = $"A ladder leans against an upright wall. Its foot stands {foot} m from the wall, and it makes an angle of {lean}° with the level ground. Calculate the length of the ladder. Round your answer to TWO decimal places.", Reply = Reply.Rounded(ladder, 2),
                Slips =
                {
                    new Slip { Code = "multiplied", Typed = () => Fixed(foot * Math.Cos(lean * Math.PI / 180), 2), Help = $"`cos {lean}° = {foot}/(ladder)`. The ladder is under the fraction, so divide." },
                    new Slip { Code = "tan-for-cos", Typed = () => Fixed(foot * Math.Tan(lean * Math.PI / 180), 2), Help = "That is the height on the wall. The ladder is the hypotenuse." }
                },
                Working = () => new[] { $"`cos {lean}° = {foot}/L`", $"`L = {foot}/(cos {lean}°) = {Fixed(ladder, 2)}` m" },
                Show = Look("The ladder is like the line of sight OB: the hypotenuse. The ground is the adjacent side.", 25, 20), Prove = Look("Hypotenuse = adjacent ÷ cos of the angle.", 25, 20)
            });
        }

        /// <summary>The building across the road, for the question about one window: its foot at the boat, its top at T.</summary>
        void Building(double gap, double top)
        {
            tower.Visible = true; tower.Points = new[] { (gap, 0.0), (gap + 8, 0.0), (gap + 8, top), (gap, top) }; t.Visible = t.Name.Visible = true; t.To(gap, top);
        }
    }
}
