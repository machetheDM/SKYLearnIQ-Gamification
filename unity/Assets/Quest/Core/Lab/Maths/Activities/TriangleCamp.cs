using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A surveyor measures three-cornered camps on a farm. Some parts can't be reached, so the learner chooses what to measure and
    /// which rule to use: sine, cosine or area. The last camp is the ambiguous case of the sine rule. 1 unit is 10 m.
    /// </summary>
    public class TriangleCamp : MathsActivity
    {
        const string Fence = "57534E", Given = "B45309", Water = "3B82F6", Found = "047857", Height = "7C3AED"; const double M = 0.1;
        /// <summary>One camp. Parts are a, b, c, A, B and C.</summary>
        class Camp { public double Ang, B, C, Swing; public string Find, Shut, Why, Rule; }
        static readonly string[] Parts = { "a", "b", "c", "A", "B", "C" }, Rules = { "sine rule", "cosine rule", "area rule" };
        Camp[] camps; Camp now; int round; bool asking, done, plain; readonly HashSet<string> known = new HashSet<string>(); double shownA;
        Plane land; Outline side_a, side_b, side_c, height, square, circle, other, inside; readonly Dictionary<string, Shape> touch = new Dictionary<string, Shape>(); readonly Dictionary<string, Name> tags = new Dictionary<string, Name>(); readonly Dictionary<string, Outline> arcs = new Dictionary<string, Outline>();
        Spot pa, pb, pc, pd, second; Name nameH, nameX, nameC; readonly Prop[] poles = new Prop[4]; Shape dam; LabChoice rule; LabSlider swing; string key = "";

        public override string Id => "triangle-rules";
        public override string Title => "The surveyor's triangles";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Measure four camps on a farm. Decide which parts you need, and whether the sine rule, the cosine rule or the area rule works.";
        public override string[] Method => new[]
        {
            "Read what the farmer wants to know. A blue part can't be measured: water or bush is in the way.",
            "Tap three sides or angles in the scene to measure them. Tap again to take a measurement away.",
            "Choose a rule. If your three parts don't fit the rule, the message says what is missing.",
            "In the last camp, change the length of the fence `a`. Find out when two different triangles fit."
        };
        public override string Model => "The land is flat, and the fences are straight lines. A surveyor measures real distances with a laser, and real angles with a theodolite. The poles are drawn much larger than they are.";
        public override string[] DataSheet => new[] { "In any `tri ABC`: `a/(sin A) = b/(sin B) = c/(sin C)`", "`a^2 = b^2 + c^2 - 2bc cos A`", "Area of `tri ABC = 1/2 ab sin C`" };

        // ---- the triangle: A is the origin and B lies on the x-axis
        double SideA => now.Swing > 0 ? shownA : Math.Sqrt(now.B * now.B + now.C * now.C - 2 * now.B * now.C * Cos(now.Ang));
        double Of(string part)
        {
            double a = SideA, b = now.B, c = LengthC; double Angle(double x, double y, double z) => Math.Acos(Math.Max(-1, Math.Min(1, (y * y + z * z - x * x) / (2 * y * z)))) * 180 / Math.PI;
            return part == "a" ? a : part == "b" ? b : part == "c" ? c : part == "A" ? now.Ang : part == "B" ? Angle(b, a, c) : Angle(c, a, b);
        }
        double High => now.B * Sin(now.Ang); double Foot => now.B * Cos(now.Ang);
        /// <summary>Where a fence of length a from C reaches the line AB: none, one or two places.</summary>
        double[] Reach { get { double half = shownA * shownA - High * High; if (half < -1e-9) return new double[0]; half = Math.Sqrt(Math.Max(0, half)); return new[] { Foot + half, Foot - half }.Where(x => x > 0.5).Distinct().ToArray(); } }
        double LengthC => now.Swing > 0 ? (Reach.Length > 0 ? Reach[0] : Foot) : now.C;

        protected override void Build()
        {
            Scene.Room = "TrigonometryVeld"; land = new Plane(Scene, -14, 225, -14, 118, M, M, ground: true); land.Show(false, null);
            inside = land.Polygon(Fence, "F5E6A8"); inside.Pixels = 0; inside.Alpha = 0.55; dam = Scene.Shape(Water, 0.75);
            side_c = land.Line(Fence); side_b = land.Line(Fence); side_a = land.Line(Fence); foreach (var s in new[] { side_a, side_b, side_c }) s.Pixels = 5;
            other = land.Line("BE185D"); other.Dashed = true; other.Pixels = 4; circle = land.Line("BE185D"); circle.Pixels = 2; height = land.Line(Height); height.Dashed = true; square = land.Line(Height); square.Pixels = 1.5;
            foreach (var p in Parts) { var s = Scene.Shape(Given, 0.25, true); s.Tap = "m" + (Array.IndexOf(Parts, p) + 1); touch[p] = s; if (p[0] < 'a') { arcs[p] = land.Line(Given); arcs[p].Pixels = 3; } tags[p] = land.Name("", 0, 0, 0, Ink); }
            pa = land.Spot(Ink, 0, 0, "A", 200); pb = land.Spot(Ink, 0, 0, "B", 340); pc = land.Spot(Ink, 0, 0, "C", 90); pd = land.Spot(Height, 0, 0, "D", 270); second = land.Spot("BE185D", 0, 0, "`B_2`", 300); nameH = land.Name("`h`", 0, 0, 0, Height); nameX = land.Name("`x`", 0, 0, 270, Height); nameC = land.Name("`c - x`", 0, 0, 270, Height);
            for (int i = 0; i < 4; i++) { poles[i] = Scene.Add("TrigonometryPole"); poles[i]["Flag"].Colour = new[] { "DC2626", "2563EB", "F59E0B", "BE185D" }[i]; }

            Make(); for (int i = 0; i < 6; i++) { string part = Parts[i]; var b = Button($"m{i + 1}", (i < 3 ? "Side " : "Angle ") + part, () => Measure(part)); b.InScene = true; b.Enabled = () => !asking && !done; }
            rule = Choice("rule", "Which rule do you use?", Rules, Try); rule.Index = -1; rule.Visible = () => !asking && round < 3;
            swing = Slider("swing", "Length of the fence `a`", 30, 130, 2, 30, "m", () => { if (now.Swing > 0) shownA = swing.Value; }); swing.Visible = () => !asking && round == 3;
            Button("next", "Next camp", () => { round++; Begin(); }, true).Visible = () => !asking && Table.Rows.Count > round && round < 3;
            Button("back", "Back to the camps", () => { asking = plain = false; Begin(); }, true).Visible = () => asking;
            Formula = () => plain ? "`h` is the height from C to AB" : asking ? "`tri ABC`" : round == 3 ? $"`A = {Num(now.Ang)}°`, `b = {Num(now.B)}` m, `a = {Num(shownA)}` m" : rule.Index == 0 ? "`a/(sin A) = b/(sin B) = c/(sin C)`" : rule.Index == 1 ? (now.Find == "C" ? "`cos C = (a^2 + b^2 - c^2)/(2ab)`" : "`a^2 = b^2 + c^2 - 2bc cos A`") : rule.Index == 2 ? "Area `= 1/2 ab sin C`" : $"{Wanted} = ?";
            Read("The farmer asks for", () => asking ? "?" : round == 3 ? "how many triangles fit" : Wanted); Read("Triangles that fit", () => asking ? "?" : round < 3 ? "1" : Num(Reach.Length));
            Table.Columns = new[] { new Column("Camp", "", 0), new Column("Measured"), new Column("Rule"), new Column("Result") }; Table.Needed = 4; Table.MaxRows = 4;
            Begin(); Ask();
        }

        string Wanted => now.Find == "area" ? "the area" : now.Find[0] < 'a' ? $"angle `{now.Find}`" : $"side `{now.Find}`";
        void Make()
        {
            Camp New(int low, int high) { Camp c; do c = new Camp { Ang = Random.Next(low, high), B = 5 * Random.Next(14, 23), C = 5 * Random.Next(20, 27) }; while (c.B * Cos(c.Ang) > c.C - 20 || c.B * Sin(c.Ang) > 104 || c.B * Sin(c.Ang) < 55 || c.B == c.C); return c; }
            Camp one = New(45, 72), two = New(45, 72), three = New(45, 72), four = null; one.Find = "a"; one.Shut = "aBC"; one.Rule = "cosine rule"; one.Why = "A dam lies between B and C. You can walk only along AB and AC.";
            two.Find = "a"; two.Shut = "ac"; two.Rule = "sine rule"; two.Why = "Thick bush covers the sides `a` and `c`, but you can see all three corners.";
            if (Random.Next(2) == 0) { three.Find = "area"; three.Shut = "c"; three.Rule = "area rule"; three.Why = "Water covers side `c`. The farmer buys grass seed for the whole camp."; } else { three.Find = "C"; three.Shut = "ABC"; three.Rule = "cosine rule"; three.Why = "The theodolite is broken, so you can't measure any angle."; }
            do four = new Camp { Ang = Random.Next(33, 45), B = 5 * Random.Next(19, 23), C = 100, Swing = 1 }; while (four.B * Sin(four.Ang) > 74 || four.B * Sin(four.Ang) < 55); four.Find = "a"; four.Shut = ""; four.Rule = "sine rule"; four.Why = "";
            camps = new[] { one, two, three, four };
        }
        void Begin()
        {
            now = camps[round]; known.Clear(); done = Table.Rows.Count > round; rule.Index = -1; if (round == 3) { shownA = swing.Value = 30; known.UnionWith(new[] { "A", "b" }); }
            Message = Table.Rows.Count > 3 ? "All four camps are done. Answer the questions." : round == 3 ? "Camp 4. An old plan gives only `A`, `b` and the length of `a`. Swing the fence `a` around C. For which lengths do two triangles fit? Set such a length and record it." : $"Camp {round + 1}. {now.Why} Find {Wanted}. Tap three parts to measure them.";
        }
        void Measure(string part)
        {
            if (asking || done || round == 3) return; rule.Index = -1; bool side = part[0] >= 'a';
            if (now.Shut.Contains(part)) { Message = $"You can't measure {(side ? "side" : "angle")} `{part}` here. {now.Why}"; return; }
            if (!known.Remove(part)) { if (known.Count > 2) { Message = "Three measurements are enough. Tap one of them to take it away first."; return; } known.Add(part); Message = known.Count == 3 ? "You have three measurements. Which rule fits them?" : $"Measured. You have {known.Count} of 3."; }
        }
        bool Has(params string[] parts) => parts.All(known.Contains);
        string Show(string part) => part[0] < 'a' ? $"{Num(Of(part), 1)}°" : $"{Num(Of(part), 1)} m";

        void Try()
        {
            if (rule.Index < 0 || asking || done) return; if (known.Count < 3) { Message = "Measure three parts first."; rule.Index = -1; return; }
            string f = now.Find, r = Rules[rule.Index]; string Opposite(string p) => p.ToUpperInvariant();
            if (r == "area rule")
            {
                if (f != "area") { Message = "The area rule gives the area of a triangle. The farmer asks for something else."; return; }
                foreach (var (p, q, w) in new[] { ("a", "b", "C"), ("b", "c", "A"), ("a", "c", "B") }) if (Has(p, q, w)) { Done($"Area `= 1/2 * {Num(Of(p), 1)} * {Num(Of(q), 1)} * sin {Num(Of(w), 1)}° = {Num(0.5 * Of(p) * Of(q) * Sin(Of(w)), 0)}` m²", $"{Num(0.5 * Of(p) * Of(q) * Sin(Of(w)), 0)} m²"); return; }
                Message = "The area rule needs two sides and the angle between them. Which angle lies between your two sides?"; return;
            }
            if (f == "area") { Message = "This rule gives a side or an angle. Which rule gives the area?"; return; }
            if (r == "cosine rule")
            {
                if (f == "C" && Has("a", "b", "c")) { Done($"`cos C = ({Num(Of("a"), 1)}^2 + {Num(Of("b"), 1)}^2 - {Num(Of("c"), 1)}^2)/(2 * {Num(Of("a"), 1)} * {Num(Of("b"), 1)})`, so `C = {Show("C")}`", "`C = " + Show("C") + "`"); return; }
                if (f == "a" && Has("b", "c", "A")) { Done($"`a^2 = {Num(Of("b"))}^2 + {Num(Of("c"))}^2 - 2 * {Num(Of("b"))} * {Num(Of("c"))} * cos {Num(Of("A"))}°`, so `a = {Num(Of("a"), 1)}` m", $"`a = {Num(Of("a"), 1)}` m"); return; }
                Message = "The cosine rule needs two sides and the angle between them, or three sides. You don't have that here."; return;
            }
            var angles = known.Where(p => p[0] < 'a').ToArray(); var sides = known.Where(p => p[0] >= 'a').ToArray(); var pair = sides.FirstOrDefault(s => known.Contains(Opposite(s)) || angles.Length == 2);
            if (f == "a" && angles.Length == 2 && pair != null)
            {
                string o = Opposite(pair), third = known.Contains(o) && known.Contains("A") ? "" : $"The third angle is `180° - {Num(Of(angles[0]), 1)}° - {Num(Of(angles[1]), 1)}°`. ";
                Done($"{third}`a/(sin {Num(Of("A"), 1)}°) = {Num(Of(pair), 1)}/(sin {Num(Of(o), 1)}°)`, so `a = {Num(Of("a"), 1)}` m", $"`a = {Num(Of("a"), 1)}` m"); return;
            }
            Message = "The sine rule needs one side with the angle opposite it, and one more part. You don't have such a pair here.";
        }
        void Done(string working, string result) { done = true; Message = working + ". Record it."; results = result; }
        string results = "";

        protected override void Tick(double dt)
        {
            Scene.LowPitch = 12; Scene.HighPitch = 90; double w = Scene.ScreenWide, h = Scene.ScreenHigh, wide = Math.Max(17.4, LengthC * M + 4.9), unit = Math.Max(wide / Math.Max(60, w - 20), 11.6 / Math.Max(60, h - 112)); Scene.Look(wide / 2 - 2.6, 0, 4.5 + unit * 4, unit * h / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * h / w), 0, 56);
            double c = LengthC, x = Foot, y = High; bool two = now.Swing > 0, fits = !two || Reach.Length > 0; pa.To(0, 0); pc.To(x, y); pb.To(c, 0); pb.Visible = fits; pd.Visible = plain; pd.To(x, 0);
            side_b.To((0, 0), (x, y)); if (two && !asking) side_c.To((0, 0), (220, 0)); else side_c.To((0, 0), (c, 0)); if (fits) side_a.To((c, 0), (x, y)); else { double t = -62; side_a.To((x, y), (x + shownA * Cos(t), y + shownA * Sin(t))); }
            inside.Points = fits ? new[] { (0.0, 0.0), (c, 0), (x, y) } : new (double, double)[0]; inside.Visible = fits; bool both = two && Reach.Length > 1; second.Visible = both; other.Visible = both; if (both) { second.To(Reach[1], 0); other.To((Reach[1], 0), (x, y)); } pb.Name.Text = both ? "`B_1`" : "B";
            circle.Visible = two; if (two) circle.Points = Plane.Round(x, y, shownA, 200, 340);
            height.Visible = square.Visible = nameH.Visible = nameX.Visible = nameC.Visible = plain; height.To((x, y), (x, 0)); square.To((x + 6, 0), (x + 6, 6), (x, 6)); nameH.To(x, y * 0.45); nameX.To(x / 2, 0); nameC.To((x + c) / 2, 0);
            poles[0].At = land.At(0, 0); poles[1].At = land.At(c, 0); poles[2].At = land.At(x, y); poles[1].Visible = fits; poles[3].Visible = both; if (both) poles[3].At = land.At(Reach[1], 0);
            foreach (var p in Parts)
            {
                bool side = p[0] >= 'a', shut = !asking && now.Shut.Contains(p), have = known.Contains(p); var (at, from) = p == "a" ? ((x + c) / 2, y / 2) is var m ? (m, 25.0) : default : p == "b" ? ((x / 2, y / 2), 150.0) : p == "c" ? ((c / 2, 0.0), 270.0) : p == "A" ? ((0.0, 0.0), 0.0) : p == "B" ? ((c, 0.0), 180 - Of("B")) : ((x, y), 180 + now.Ang);
                double size = 17, open = p == "A" ? now.Ang : side ? 0 : Of(p), half = from + open / 2; var tag = tags[p];
                if (side) { tag.To(at.Item1, at.Item2); tag.Side = from; } else { arcs[p].Points = Plane.Round(at.Item1, at.Item2, size, from, from + open); arcs[p].Visible = fits && (have || two && p == "A"); tag.To(at.Item1 + size * Cos(half), at.Item2 + size * Sin(half)); tag.Side = half; }
                string sign = side ? p : $"hat({p})"; tag.Text = asking ? (side && !(plain && p == "c") ? $"`{p}`" : "") : have ? $"`{sign} = {Num(Of(p), 1)}{(side ? "" : "°")}`{(side ? " m" : "")}" : done && p == now.Find && round < 3 ? $"`{sign} = {Num(Of(p), 1)}{(side ? "" : "°")}`{(side ? " m" : "")}" : two ? (p == "a" ? $"`a = {Num(shownA)}` m" : "") : p == now.Find ? $"`{sign} = ?`" : $"`{sign}`"; tag.Colour = have ? Given : done && p == now.Find ? Found : shut ? "1D4ED8" : Ink; tag.Visible = (fits || p == "b" || p == "A" || p == "a") && !(both && p == "c");
                touch[p].Visible = !asking && !two && !done; touch[p].Colour = shut ? Water : Given; touch[p].Alpha = have ? 0.75 : shut ? 0.5 : 0.28;
            }
            string k = $"{round} {asking} {c} {x} {y}"; if (k == key) return; key = k;
            foreach (var p in Parts)
            {
                if (p[0] >= 'a') { var (s, e) = p == "a" ? ((c, 0.0), (x, y)) : p == "b" ? ((0.0, 0.0), (x, y)) : ((0.0, 0.0), (c, 0.0)); double l = Math.Sqrt((e.Item1 - s.Item1) * (e.Item1 - s.Item1) + (e.Item2 - s.Item2) * (e.Item2 - s.Item2)), ux = (e.Item1 - s.Item1) / l, uy = (e.Item2 - s.Item2) / l, g = 4.2, d = 20; touch[p].Fill(new[] { land.At(s.Item1 + ux * d - uy * g, s.Item2 + uy * d + ux * g, 2), land.At(e.Item1 - ux * d - uy * g, e.Item2 - uy * d + ux * g, 2), land.At(e.Item1 - ux * d + uy * g, e.Item2 - uy * d - ux * g, 2), land.At(s.Item1 + ux * d + uy * g, s.Item2 + uy * d - ux * g, 2) }, V3.Up); }
                else { var (cx, cy, f, t) = p == "A" ? (0.0, 0.0, 0.0, now.Ang) : p == "B" ? (c, 0.0, 180 - Of("B"), 180.0) : (x, y, 180 + now.Ang, 180 + now.Ang + Of("C")); touch[p].Fill(new[] { land.At(cx, cy, 2) }.Concat(Plane.Round(cx, cy, 17, f, t).Select(q => land.At(q.x, q.y, 2))).ToList(), V3.Up); }
            }
            // Water or bush across the side that can't be measured.
            string wet = !asking && !two ? new[] { "a", "c" }.FirstOrDefault(s => now.Shut.Contains(s)) ?? "" : ""; dam.Visible = wet != ""; dam.Colour = now.Shut == "ac" ? "6B7F3A" : Water; if (wet == "") return; double mx = wet == "a" ? (x + c) / 2 + 4 : c / 2, my = wet == "a" ? y / 2 + 4 : -3;
            dam.Fill(Enumerable.Range(0, 28).Select(i => { double t = i * 360 / 28.0, r = 1 + 0.12 * Math.Sin(i * 1.9) + 0.1 * Math.Cos(i * 0.9); return land.At(mx + r * 19 * Cos(t), my + r * (wet == "a" ? 15 : 8) * Sin(t), 1); }).ToList(), V3.Up);
        }

        protected override Cell[] Measure()
        {
            if (asking) { Message = "Go back to the camps first."; return null; } if (Table.Rows.Count > round) { Message = round < 3 ? "This camp is recorded. Press Next camp." : "All four camps are recorded."; return null; }
            if (round == 3)
            {
                if (Reach.Length < 2) { Message = Reach.Length == 0 ? "The fence `a` is too short: it doesn't reach the line AB. No triangle fits." : "Only one triangle fits. Make `a` shorter than `b`, but long enough to reach the line AB."; return null; }
                double big = Of("B"); Message = $"Two triangles fit, because `a` is longer than `b sin A = {Num(High, 1)}` m but shorter than `b`. The two angles at B add up to 180°. Answer the questions."; return new Cell[] { 4, "`A`, `a`, `b`", "sine rule", $"`B = {Num(big, 1)}°` or `B = {Num(180 - big, 1)}°`" };
            }
            if (!done) { Message = "First measure three parts, and choose a rule that works with them."; return null; }
            Message = "Recorded. Press Next camp."; return new Cell[] { round + 1, string.Join(", ", Parts.Where(known.Contains).Select(p => $"`{p}`")), Rules[rule.Index], results };
        }

        // ---- the questions
        Action Look(string say, bool proof, Camp camp = null) => () => { asking = true; plain = proof; now = camp ?? new Camp { Ang = 52, B = 105, C = 125, Find = "a", Shut = "" }; if (now.Swing > 0) shownA = now.Swing; known.Clear(); rule.Index = -1; Message = say; };

        void Ask()
        {
            var (words, right) = new[] { ("two sides and the angle between them. You need the third side", 1), ("three sides. You need an angle", 1), ("two angles and one side. You need another side", 0), ("two sides and the angle between them. You need the area", 2) }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "Which rule", Marks = 1, Level = 1, KeepOrder = true, Ask = $"You know {words}. Which rule do you use first?", Options = new[] { "The sine rule", "The cosine rule", "The area rule" }, Right = right,
                Why = right == 0 ? "With two angles you also know the third one. So you have a side with the angle opposite it, and that is what the sine rule needs." : right == 1 ? "There is no side with its opposite angle here, so the sine rule can't start. The cosine rule works with three sides and one angle." : "The area is half the product of two sides and the sine of the angle between them.", Show = Look("Draw the triangle and mark the parts that you know.", false)
            });
            Questions.Add(new Question
            {
                Concept = "Proof of the area rule", Marks = 3, Level = 2, Ask = "Complete the proof of the area rule for an acute-angled `tri ABC`. `CD perp AB` and `CD = h`.",
                Gaps = new Gaps
                {
                    Rows = new[] { "`\"Area\" = 1/2 *` [0] `* h` | half base times height", "`sin A =` [1] | in the right-angled `tri ACD`", "`h = b sin A` | multiply by `b`", "`\"Area\" =` [2] | substitute `h`" },
                    All = new[] { new Gap("`c`", "`a`", "`b`") { Help = "On which side does the height stand?" }, new Gap("`h/b`", "`h/c`", "`b/h`", "`h/a`") { Help = "The side opposite `A`, divided by the hypotenuse of `tri ACD`." }, new Gap("`1/2 bc sin A`", "`1/2 ab sin A`", "`bc sin A`") { Help = "Put `b sin A` in the place of `h` in the first line." } }
                },
                Why = "The two sides in the formula are the arms of the angle. In the same way the area is `1/2 ab sin C` and `1/2 ac sin B`.", Show = Look("The purple line is the height h. In which right-angled triangles is it a side?", true)
            });
            Questions.Add(new Question
            {
                Concept = "Proof of the sine rule", Marks = 3, Level = 2, Ask = "Prove that `a/(sin A) = b/(sin B)` in an acute-angled `tri ABC`, with `CD perp AB` and `CD = h`. Put the lines in order, and leave out the wrong line.",
                Steps = new Steps { Lines = new[] { "In `tri ACD`: `sin A = h/b`, so `h = b sin A`", "In `tri BCD`: `sin B = h/a`, so `h = a sin B`", "`a sin B = b sin A`, because both are equal to `h`", "`a/(sin A) = b/(sin B)`" }, Rank = new[] { 0, 0, 1, 2 }, Extra = new[] { "`a sin A = b sin B`, because both are equal to `h`" } },
                Why = "The height `h` belongs to both right-angled triangles. That is why the two products are equal.", Show = Look("The height h belongs to two right-angled triangles. Write it in two ways.", true)
            });
            Questions.Add(new Question
            {
                Concept = "Proof of the cosine rule", Marks = 4, Level = 2, Ask = "Prove that `a^2 = b^2 + c^2 - 2bc cos A` in an acute-angled `tri ABC`, with `CD perp AB`, `CD = h` and `AD = x`. Put the lines in order, and leave out the wrong line.",
                Steps = new Steps { Lines = new[] { "In `tri BCD`: `a^2 = h^2 + (c - x)^2`", "`a^2 = h^2 + c^2 - 2cx + x^2`", "`a^2 = b^2 + c^2 - 2cx`, because `h^2 + x^2 = b^2`", "`a^2 = b^2 + c^2 - 2bc cos A`, because `x = b cos A`" }, Extra = new[] { "`a^2 = b^2 + c^2 - 2bc sin A`, because `x = b sin A`" } },
                Why = "Use Pythagoras in both right-angled triangles, and `cos A = x/b` in `tri ACD`.", Show = Look("D divides the side c into two parts: x and c − x. Use Pythagoras in both triangles.", true)
            });
            int ang, b, a; double sin; do { ang = Random.Next(32, 46); b = Random.Next(9, 13); a = Random.Next(6, 11); sin = b * Sin(ang) / a; } while (a >= b || sin > 0.96 || b * Cos(ang) - Math.Sqrt(a * a - Math.Pow(b * Sin(ang), 2)) < 1.2); double b1 = Math.Asin(sin) * 180 / Math.PI, b2 = 180 - b1;
            var camp = new Camp { Ang = ang, B = b * 9, C = 1, Swing = a * 9, Find = "a", Shut = "" };
            Questions.Add(new Question
            {
                Concept = "The ambiguous case", Marks = 3, Level = 3, Ask = $"In `tri ABC`, `hat(A) = {ang}°`, `b = {b}` m and `a = {a}` m. Two triangles fit. Calculate both possible sizes of `hat(B)`. Round to ONE decimal place.", Reply = Reply.Values($"{Fixed(b1, 1)}° or {Fixed(b2, 1)}°", 1).With("°", "or", ","),
                Slips = { new Slip { Code = "other-triangle-missing", Typed = () => $"{Fixed(b1, 1)}°", Help = "That is one of them. Which obtuse angle has the same sine?" }, new Slip { Code = "sides-swapped", Typed = () => $"{Fixed(Math.Asin(a * Sin(ang) / b) * 180 / Math.PI, 1)}°", Help = "Each side belongs to the angle opposite it: `a` with `A`, and `b` with `B`." } },
                Working = () => new[] { $"`(sin B)/{b} = (sin {ang}°)/{a}`", $"`sin B = ({b} sin {ang}°)/{a} = {Num(sin, 4)}`", $"`B = {Fixed(b1, 1)}°` or `B = 180° - {Fixed(b1, 1)}° = {Fixed(b2, 1)}°`" },
                Show = Look("The fence a swings around C. It reaches the line AB in two places.", false, camp), Prove = Look("In one triangle the angle at B is acute, and in the other one it is obtuse. They add up to 180°.", false, camp)
            });
            int p, q, r; double cosR; do { p = Random.Next(5, 13); q = Random.Next(5, 13); r = Random.Next(6, 16); cosR = (p * p + q * q - r * r) / (2.0 * p * q); } while (r >= p + q - 1 || r <= Math.Abs(p - q) + 1 || Math.Abs(cosR) > 0.85 || Math.Abs(cosR) < 0.08 || p == q); double size = Math.Acos(cosR) * 180 / Math.PI, wrong = Math.Acos((p * p + r * r - q * q) / (2.0 * p * r)) * 180 / Math.PI;
            Questions.Add(new Question
            {
                Concept = "An angle from three sides", Marks = 2, Level = 2, Unit = "°", Ask = $"In `tri PQR`, `PR = {q}` m, `QR = {p}` m and `PQ = {r}` m. Calculate `hat(R)`. Round to TWO decimal places.", Reply = Reply.Rounded(size, 2),
                Slips = { new Slip { Code = "wrong-angle", Typed = () => Fixed(wrong, 2), Help = "That is another angle of the triangle. Which side lies opposite `hat(R)`?" } }, Working = () => new[] { $"`PQ^2 = PR^2 + QR^2 - 2 * PR * QR * cos R`", $"`cos R = ({q}^2 + {p}^2 - {r}^2)/(2 * {q} * {p}) = {Num(cosR, 4)}`", $"`hat(R) = {Fixed(size, 2)}°`" }
            });
        }
    }
}
