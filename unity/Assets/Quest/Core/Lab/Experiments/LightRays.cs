using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, visible light: rays at a mirror, through a glass block and through a prism. Light is about 18 % of the marks of the
    /// November papers of 2022 to 2025, a fifth of them for labels on a ray diagram (see docs/natural-sciences-grade-8-plan.md). The
    /// learner first moves the ray and records the angles, then labels the same diagram and explains it. The papers like to
    /// give the angle with the mirror in place of the angle with the normal, so the trail does too.
    /// </summary>
    public class LightRays : Experiment, IGrade8
    {
        public static readonly string[] Kinds = { "Mirror", "Glass block", "Prism" }, Modes = { "Explore", "Label and explain" };
        public static readonly string[] Colours = { "Red", "Orange", "Yellow", "Green", "Blue", "Indigo", "Violet" };
        static readonly string[] Paint = { "DC2626", "F97316", "EAB308", "16A34A", "2563EB", "4338CA", "9333EA" };
        const double Glass = 1.5, MirrorY = -2.2, BlockTop = 0.6, BlockLow = -2.0;

        AtpForcesBoard board; LabChoice kind, mode; LabSlider angle; Grade8Trail trail; double drawnAngle = -1; int drawnKind = -1;
        Shape mirror, hatch, normal, incident, reflected, block, inside, beyond, prismFill, prismEdge, white, arcIn, arcOut; readonly Shape[] spectrum = new Shape[7]; readonly Sign[] tags = new Sign[4], names = new Sign[7]; Sign inText, outText, screen, glassWord;

        public override string Id => "light-rays";
        public override string Title => "Where does the ray go? Mirror, glass and prism";
        public override string Topic => "Visible light";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the law of reflection, see how light bends when it goes into glass and out again, and see the colours in white light.";
        public override string[] Method => new[]
        {
            "Choose the mirror. Change the angle of the ray and record three pairs of angles.",
            "Choose the glass block and do the same.",
            "Choose the prism and look at the order of the colours.",
            "Then choose Label and explain, and name each part of the diagram."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The angle of incidence"), ("Dependent", "The angle of reflection or the angle of refraction"), ("Controlled", "The same mirror, the same glass block, the same ray box") };
        public override string[] Safety => new[] { "Never look into a bright beam or a laser, and never at the Sun.", "A glass block or a prism can have sharp edges. Put it down gently." };
        public override string Model => "The glass has an optical density like that of ordinary glass. The prism spreads the colours more than a real one does, so that you can see each colour.";

        public Grade8Trail Trail => trail; bool Exploring => mode.Index == 0; double I => angle.Value;
        /// <summary>The angle of refraction in the glass.</summary>
        public static double Bent(double i) => Math.Asin(Math.Sin(i * Math.PI / 180) / Glass) * 180 / Math.PI;

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board);
            block = pen.New("CFE8F7", 0.015); block.Fill(new[] { new V3(-5.2, BlockLow, 0), new V3(-5.2, BlockTop, 0), new V3(5.2, BlockTop, 0), new V3(5.2, BlockLow, 0) }, new V3(0, 0, -1)); glassWord = board.Words("glass", 4.3, BlockLow + 0.35, 0.34, "0369A1");
            mirror = pen.New("475569", 0.02); Draw(mirror, new[] { Seg(-5, MirrorY, 5, MirrorY) }, 0.14); hatch = pen.New("94A3B8", 0.018); Draw(hatch, Enumerable.Range(0, 20).Select(k => Seg(-4.9 + k * 0.5, MirrorY - 0.05, -5.15 + k * 0.5, MirrorY - 0.4)), 0.05);
            normal = pen.New("64748B", 0.022); incident = pen.New("DC2626", 0.05); reflected = pen.New("2563EB", 0.05); inside = pen.New("2563EB", 0.05); beyond = pen.New("DC2626", 0.05); arcIn = pen.New("DC2626", 0.03); arcOut = pen.New("2563EB", 0.03);
            prismFill = pen.New("CFE8F7", 0.015); prismFill.Fill(Corners, new V3(0, 0, -1)); prismEdge = pen.New("0369A1", 0.02); Draw(prismEdge, new[] { (Corners[0], Corners[1]), (Corners[1], Corners[2]), (Corners[2], Corners[0]) });
            white = pen.New("64748B", 0.05);
            for (int k = 0; k < 7; k++) { spectrum[k] = pen.New(Paint[k], 0.04 + 0.001 * k); names[k] = board.Words(Colours[k], 0, 0, 0.3, k == 2 ? "A16207" : Paint[k]); }
            for (int k = 0; k < 4; k++) tags[k] = board.Words("", 0, 0, 0.44, "0F172A");
            inText = board.Words("", 0, 0, 0.36, "B91C1C"); outText = board.Words("", 0, 0, 0.36, "1D4ED8"); screen = board.Words("", 0, 3.35, 0.36, "334155");

            kind = Choice("kind", "Shine the ray on", Kinds, () => { if (Exploring) Hello(); else New(); });
            mode = Choice("mode", "What to do", Modes, () => { if (Exploring) Hello(); else New(); });
            angle = Slider("angle", "Angle of the ray with the normal", 0, 80, 5, 40, "°", () => { Message = I == 0 ? "The ray comes in along the normal." : kind.Index == 0 ? "Compare the two angles." : "The ray bends where it goes in, and again where it comes out."; }); angle.Visible = () => Exploring && kind.Index < 2;
            trail = new Grade8Trail(this, Random, () => !Exploring, "Next diagram", () => { kind.Index = (kind.Index + 1) % 3; New(); }) { Ending = () => "Take the next diagram." };
            Read("Angle of incidence", () => kind.Index == 2 ? "—" : Exploring || trail.Finished ? Num(I, 0) + "°" : "?"); Read("After the surface", () => kind.Index == 2 ? "Seven colours" : (kind.Index == 0 ? "Reflection " : "Refraction ") + (Exploring || trail.Finished ? Num(Out, 0) + "°" : "?"));
            Table.Columns = new[] { new Column("Surface"), new Column("Angle of incidence", "°", 0), new Column("Angle of reflection or refraction", "°", 0) }; Table.Needed = 3; Table.MaxRows = 10;
            Hello(); Ask();
        }

        double Out => kind.Index == 0 ? I : Bent(I);
        static readonly V3[] Corners = { new V3(-3.9, -2.4, 0), new V3(-1.4, 1.95, 0), new V3(1.1, -2.4, 0) };
        void Hello() => Message = kind.Index == 0 ? "Move the slider. Both angles are measured from the dashed line, the normal." : kind.Index == 1 ? "Watch the ray bend at the top of the glass, and again at the bottom." : "White light goes in. Look at what comes out, and at the order of the colours.";

        // ── The diagram ──────────────────────────────────────────────────────────────────

        static V3 Way(double fromUp, int side, int up) => new V3(side * Math.Sin(fromUp * Math.PI / 180), up * Math.Cos(fromUp * Math.PI / 180), 0);
        static void Ray(Shape s, V3 a, V3 b) { var m = V3.Lerp(a, b, 0.56); Draw(s, new[] { (a, b) }.Concat(Head(a, m, 0.34)), 0.085); }
        static void Arc(Shape s, V3 at, double r, double from, double to) => Draw(s, Enumerable.Range(0, 12).Select(k => (at + Way(from + (to - from) * k / 12, 1, 1) * r, at + Way(from + (to - from) * (k + 1.1) / 12, 1, 1) * r)), 0.05);

        void Diagram()
        {
            int k = kind.Index; double i = I, r = Bent(i); drawnAngle = i; drawnKind = k;
            foreach (var s in new[] { mirror, hatch, reflected }) s.Visible = k == 0; foreach (var s in new[] { block, inside, beyond }) s.Visible = k == 1; glassWord.Visible = k != 0; var g = board.At(k == 1 ? 4.3 : -1.4, k == 1 ? BlockLow + 0.35 : -2.0, 0.05); glassWord.At = g;
            prismFill.Visible = prismEdge.Visible = white.Visible = k == 2; foreach (var s in spectrum) s.Visible = k == 2; incident.Visible = normal.Visible = arcIn.Visible = arcOut.Visible = k < 2;
            if (k == 0)
            {
                var at = new V3(0, MirrorY + 0.07, 0); Ray(incident, at + Way(i, -1, 1) * 4.6, at); Ray(reflected, at, at + Way(i, 1, 1) * 4.6);
                Draw(normal, Dashes(0, MirrorY, 0, 2.7), 0.05); Arc(arcIn, at, 1.35, -i, 0); Arc(arcOut, at, 1.55, 0, i);
                double w = i < 35 ? i + 14 : i / 2; Put(inText, at + Way(w, -1, 1) * 2.1); Put(outText, at + Way(w, 1, 1) * 2.15);
            }
            else if (k == 1)
            {
                double deep = BlockTop - BlockLow; var at = new V3(-1.2, BlockTop, 0); var low = at + new V3(Math.Tan(r * Math.PI / 180) * deep, -deep, 0); double l = Math.Min(3.1, 2.4 / Math.Max(0.2, Math.Cos(i * Math.PI / 180)));
                Ray(incident, at + Way(i, -1, 1) * l, at); Ray(inside, at, low); Ray(beyond, low, low + Way(i, 1, -1) * Math.Min(3, 1.35 / Math.Max(0.12, Math.Cos(i * Math.PI / 180))));
                Draw(normal, Dashes(at.X, BlockTop + 2.3, at.X, BlockTop - 1.9).Concat(Dashes(low.X, BlockLow + 1.0, low.X, BlockLow - 1.4)), 0.05); Arc(arcIn, at, 1.15, -i, 0); Arc(arcOut, at, 1.15, 180 - r, 180);
                Put(inText, at + Way(i < 35 ? i + 16 : i / 2, -1, 1) * 1.75); Put(outText, at + new V3(-0.75, -1.3, 0));
            }
            else
            {
                var hit = V3.Lerp(Corners[0], Corners[1], 0.52); V3 face = (Corners[1] - Corners[0]).Unit, n = new V3(-face.Y, face.X, 0); double tilt = 50 * Math.PI / 180;      // n points out of the glass, to the left
                V3 into = (n * -Math.Cos(tilt) + face * Math.Sin(tilt)).Unit; Ray(white, hit - into * 2.6, hit); V3 f2 = (Corners[2] - Corners[1]).Unit, n2 = new V3(-f2.Y, f2.X, 0) * -1; if (n2.X < 0) n2 *= -1;
                for (int c = 0; c < 7; c++)
                {
                    double dense = 1.45 + 0.03 * c; var a = Bend(into, n, 1 / dense); V3 o = Cut(hit, a, Corners[1], Corners[2]); var b = Bend(a, n2 * -1, dense); double far = (4.6 - o.X) / b.X; var end = o + b * far;
                    Draw(spectrum[c], new[] { (hit, o), (o, end) }, 0.06); names[c].At = board.At(5.6, -0.3 - c * 0.47, 0.05);
                }
            }
        }
        void Put(Sign s, V3 p) => s.At = board.At(p.X, p.Y, 0.06);
        /// <summary>Snell's law. Ratio is the density in front of the surface over the density behind it, and out points back to where the ray comes from.</summary>
        static V3 Bend(V3 d, V3 outward, double ratio)
        { double c = -V3.Dot(d, outward); double s2 = ratio * ratio * (1 - c * c); return (d * ratio + outward * (ratio * c - Math.Sqrt(Math.Max(0, 1 - s2)))).Unit; }
        static V3 Cut(V3 p, V3 d, V3 a, V3 b) { V3 e = b - a; double t = ((a.X - p.X) * e.Y - (a.Y - p.Y) * e.X) / (d.X * e.Y - d.Y * e.X); return p + d * t; }

        // ── Label and explain ────────────────────────────────────────────────────────────

        /// <summary>A new diagram to label, of the kind that is chosen.</summary>
        public void New()
        {
            trail.Clear(); int i = 5 * Random.Next(5, 13); if (i == 45) i = 50; angle.Set(i);      // 25° to 60°, and not 45°, where both angles are the same
            (string, string) Not(string name, string what) => (name, what);
            if (kind.Index == 0)
            {
                trail.Add("Ray A goes towards the mirror. What is its name?", "A is the incident ray.", "The incident ray", Not("The reflected ray", "The reflected ray leaves the mirror. Look at the arrow."), Not("The normal", "The normal is not a ray. It is the dashed line."));
                trail.Add("What is the dashed line B?", "B is the normal.", "The normal", Not("The mirror line", "It stands at 90° to the mirror. It has its own name."), Not("The reflected ray", "No light travels along it here. It is only a line to measure from."));
                trail.Add("What is ray C?", "C is the reflected ray.", "The reflected ray", Not("The refracted ray", "Refraction is when light goes into another medium and bends. This ray bounces off."), Not("The incident ray", "The incident ray comes in. This one leaves."));
                trail.Add($"The angle between ray A and the mirror is {90 - i}°. What is the angle of incidence?", $"the angle of incidence is 90° − {90 - i}° = {i}°, because it is measured from the normal.", i + "°", (90 - i + "°", "That is the angle with the mirror. The angle of incidence is measured from the normal."), (180 - i + "°", "The normal and the mirror make 90°. Take the angle away from 90°."));
                trail.Add("How large is the angle of reflection?", $"the angle of reflection is also {i}°: this is the law of reflection.", $"{i}°, the same as the angle of incidence", ($"Smaller than {i}°", "Compare the two angles when you explore. What do you notice?"), ($"Larger than {i}°", "Compare the two angles when you explore. What do you notice?"));
            }
            else if (kind.Index == 1)
            {
                trail.Add("Light changes direction when it goes into the glass. What is this called?", "this is refraction.", "Refraction", ("Reflection", "Reflection is when light bounces off a surface. This light goes through."), ("Dispersion", "Dispersion is when white light splits into its colours."));
                trail.Add("What is ray C, inside the glass?", "C is the refracted ray.", "The refracted ray", ("The reflected ray", "It did not bounce off the glass. It went in."), ("The incident ray", "The incident ray is the one in the air, before the glass."));
                trail.Add("What is angle D, between ray C and the normal?", "D is the angle of refraction.", "The angle of refraction", ("The angle of incidence", "The angle of incidence is in the air, between the incident ray and the normal."), ("The angle of reflection", "No ray is reflected here."));
                trail.Add("Which way does the light bend when it goes from air into glass?", "it bends towards the normal.", "Towards the normal", ("Away from the normal", "Compare the two angles with the normal. Which one is smaller?"), ("It does not bend", "Look at the ray at the top of the glass."));
                trail.Add("Why does it bend towards the normal?", "glass is optically denser than air, so light travels slower in it.", "Glass is optically denser than air, so the light slows down", ("Glass is optically less dense than air, so the light speeds up", "Light travels slower in glass than in air."), ("The glass pulls the light", "No force pulls it. Think about the speed of light in glass."));
            }
            else
            {
                trail.Add("A prism splits white light into its colours. What is this called?", "this is dispersion.", "Dispersion", ("Reflection", "The light goes through the prism. It does not bounce off."), ("Absorption", "Then no light would come out."));
                trail.Add("What is the range of the seven colours called?", "it is the spectrum of visible light.", "The spectrum", ("The normal", "The normal is a line to measure angles from."), ("The prism", "The prism is the glass block."));
                trail.Add("Which colour bends the least?", "red bends the least.", "Red", ("Violet", "Violet is at the other end: it bends the most."), ("Green", "Green is in the middle."));
                trail.Add("Which colour has the longest wavelength?", "red has the longest wavelength and the lowest frequency.", "Red", ("Violet", "Violet has the shortest wavelength and the highest frequency."), ("Yellow", "Look at the two ends of the spectrum."));
                trail.Add("Why do the colours separate in the glass?", "each colour is refracted by a different amount.", "Each colour is refracted by a different amount", ("The glass has coloured paint in it", "The glass is clear. The colours were in the white light already."), ("The prism makes new light", "The colours were in the white light already."));
            }
            trail.Start();
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3);
            if (drawnAngle != I || drawnKind != kind.Index) Diagram();
            int k = kind.Index; bool ask = !Exploring; screen.Text = k == 0 ? "A ray meets a mirror" : k == 1 ? "A ray goes through a glass block" : "White light goes through a prism";
            bool tell = Exploring || trail.Finished; inText.Visible = outText.Visible = k < 2; double pad = I < 20 ? 0 : 1;
            inText.Text = pad == 0 ? "" : tell ? Num(I, 0) + "°" : ""; outText.Text = pad == 0 ? "" : tell ? Num(Out, 0) + "°" : k == 1 ? "D" : "";
            for (int c = 0; c < 7; c++) names[c].Visible = k == 2 && (Exploring || trail.Finished);
            var at = new V3(k == 0 ? 0 : -1.2, k == 0 ? MirrorY : BlockTop, 0); double l = Math.Min(3.1, 2.4 / Math.Max(0.2, Math.Cos(I * Math.PI / 180)));
            string[] t = !ask || k == 2 ? new[] { "", "", "", "" } : k == 0 ? new[] { "A", "B", "C", "" } : new[] { "A", "B", "C", "" };
            for (int j = 0; j < 4; j++) tags[j].Text = t[j];
            if (!ask || k == 2) return;
            Put(tags[0], at + Way(I, -1, 1) * (k == 0 ? 4.2 : l * 0.85) + new V3(-0.35, -0.35, 0)); Put(tags[1], at + new V3(0.35, k == 0 ? 4.6 : 2.0, 0));
            Put(tags[2], k == 0 ? at + Way(I, 1, 1) * 4.2 + new V3(0.4, -0.35, 0) : at + new V3(Math.Tan(Bent(I) * Math.PI / 180) * 1.5 + 0.45, -1.35, 0));
        }

        protected override Cell[] Measure()
        {
            if (!Exploring) { Message = "Choose Explore to record angles."; return null; }
            if (kind.Index == 2) { Message = "Record angles with the mirror or the glass block."; return null; }
            if (I == 0) { Message = "Choose an angle that is not zero."; return null; }
            if (Table.Rows.Any(r => r[0].Text == Kinds[kind.Index] && r[1].Number == I)) { Message = "You already have this angle. Choose another one."; return null; }
            Message = "Recorded. Choose another angle and look for a pattern."; return new Cell[] { Kinds[kind.Index], I, Math.Round(Out) };
        }

        void Ask()
        {
            int m = 5 * Random.Next(4, 9);      // 20° to 40°, the angle with the mirror
            Questions.Add(new Question
            {
                Concept = "Angle of reflection", Marks = 2, Unit = "°", WithinAmount = 0.4, Within = 0, Ask = $"A ray makes an angle of {m}° with the surface of a mirror. Calculate the angle of reflection.", Answer = () => 90 - m,
                Working = () => new[] { $"Angle of incidence = 90° − {m}° = {90 - m}°", $"Angle of reflection = angle of incidence = {90 - m}°" }, Why = "Both angles are measured from the normal, which is at 90° to the mirror.",
                Slips = { new Slip { Value = () => m, Code = "angle-with-mirror", Help = "That is the angle with the mirror. Measure from the normal." }, new Slip { Value = () => 90 + m, Code = "added", Help = "Take the angle away from 90°." } }
            });
            Questions.Add(new Question
            {
                Concept = "Law of reflection", Marks = 2, Ask = "Which statement is the law of reflection?",
                Options = new[] { "The angle of incidence is equal to the angle of reflection", "The angle of incidence is larger than the angle of reflection", "Light bends towards the normal in glass", "The angle of incidence is equal to the angle of refraction" }, Why = "Your mirror rows show it: the two angles are always equal.",
                Slips = { new Slip { Option = 3, Code = "refraction-for-reflection", Help = "Reflection is at a mirror. Refraction is through glass or water." }, new Slip { Option = 2, Code = "refraction-for-reflection", Help = "That is refraction. Think of a mirror." } }
            });
            Questions.Add(new Question
            {
                Concept = "Out of the glass", Marks = 2, Ask = "A ray leaves a glass block and goes back into the air. Which way does it bend?",
                Options = new[] { "Away from the normal, because air is optically less dense", "Towards the normal, because air is optically less dense", "Towards the normal, because air is optically denser", "It stops in the glass" }, Why = "The light speeds up in the less dense air, so it bends away from the normal.",
                Slips = { new Slip { Option = 1, Code = "wrong-way", Help = "Look at the ray under the block. Which angle is larger?" }, new Slip { Option = 2, Code = "density-swapped", Help = "Glass is optically denser than air." } }
            });
            Questions.Add(new Question
            {
                Concept = "Colours in order", Marks = 3, Ask = "Complete the spectrum, from the longest wavelength to the shortest.",
                Gaps = new Gaps { Heads = new[] { "Place", "Colour" }, Rows = new[] { "1 | [0]", "2 | Orange", "3 | Yellow", "4 | [1]", "5 | Blue", "6 | Indigo", "7 | [2]" }, All = new[] { new Gap("Red", "Violet", "White") { Help = "Red has the longest wavelength." }, new Gap("Green", "Brown", "Pink") { Help = "It is the colour of leaves." }, new Gap("Violet", "Red", "Black") { Help = "Violet has the shortest wavelength." } } },
                Why = "Red, orange, yellow, green, blue, indigo, violet."
            });
            Questions.Add(new Question
            {
                Concept = "The straw in the glass", Marks = 1, Ask = "A straw in a glass of water looks bent at the surface. What causes this?",
                Options = new[] { "Refraction", "Reflection", "Dispersion" }, Why = "Light from the straw changes direction when it goes from the water into the air."
            });
        }
    }
}
