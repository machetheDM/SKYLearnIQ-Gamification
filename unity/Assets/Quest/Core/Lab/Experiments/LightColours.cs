using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, visible light: why things have colours, and shadows. Most November papers ask why an object looks its colour, or what it
    /// looks like in light of one colour, in terms of reflected and absorbed light; most also ask about opaque, translucent and transparent
    /// materials (see docs/natural-sciences-grade-8-plan.md).
    /// </summary>
    public class LightColours : Experiment, IGrade8
    {
        public static readonly string[] Kinds = { "Colours: explore", "Colours: explain", "Shadows: explore", "Shadows: explain" };
        public static readonly string[] Lamps = { "White light", "Red light", "Green light", "Blue light" }, Shirts = { "White", "Red", "Green", "Blue", "Black" }, Stuff = { "Window glass", "Wax paper", "A book" };
        static readonly string[] Beam = { "F87171", "4ADE80", "60A5FA" };
        static readonly string[] Seen = { "F8FAFC", "EF4444", "22C55E", "3B82F6", "0B0F19" };

        LabChoice kind, lamp, shirt, stuff; LabSlider place; Grade8Trail trail; string drawn = ""; double phase;
        Shape night, body, screen, shade, lampBody, glow, pane, paneEdge, eye, edges; readonly Shape[] into = new Shape[3], outOf = new Shape[3]; Sign looks, lampName, word, eyeName, screenName;
        AtpForcesBoard board;

        public override string Id => "light-colours";
        public override string Title => "Why is the shirt red? Colours and shadows";
        public override string Topic => "Visible light";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Explain the colour of an object with the light that it reflects and absorbs, and find out which materials make a dark shadow.";
        public override string[] Method => new[]
        {
            "Shine white light on each shirt. Look at which colours come back to your eye.",
            "Change the light to red, green or blue. What colour does the shirt look now? Record it.",
            "Explain what you see, one step at a time.",
            "Do the same for shadows: change the material, and move it closer to the torch."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The colour of the light, or the material"), ("Dependent", "The colour that you see, or how dark the shadow is"), ("Controlled", "The same shirt, torch and screen, in a dark room") };
        public override string[] Safety => new[] { "Never look straight into a bright torch or at the Sun." };
        public override string Model => "White light is drawn as red, green and blue light only. Real white light has all the colours of the spectrum. Real shirts also reflect a little of the other colours, so in real life they don't look perfectly black.";

        public Grade8Trail Trail => trail; bool Colours => kind.Index < 2; bool Exploring => kind.Index % 2 == 0;
        /// <summary>Whether the lamp gives light of this colour (0 red, 1 green, 2 blue), and whether the shirt reflects it.</summary>
        public static bool Gives(int lamp, int c) => lamp == 0 || lamp == c + 1;
        public static bool Reflects(int shirt, int c) => shirt == 0 || shirt == c + 1;
        /// <summary>The colour that the eye sees, as a place in Shirts.</summary>
        public static int Look(int lamp, int shirt) { var back = Enumerable.Range(0, 3).Where(c => Gives(lamp, c) && Reflects(shirt, c)).ToArray(); return back.Length == 3 ? 0 : back.Length == 0 ? 4 : back[0] + 1; }

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board);
            night = pen.New("1E293B", 0.01); night.Panel(13.4, 7.6); night.At = board.At(0, 0, 0.01);
            lampBody = pen.New("94A3B8", 0.04); lampBody.Fill(new[] { new V3(-6.3, -0.35, 0), new V3(-6.3, 0.35, 0), new V3(-5.3, 0.35, 0), new V3(-4.9, 0.7, 0), new V3(-4.9, -0.7, 0), new V3(-5.3, -0.35, 0) }, new V3(0, 0, -1));
            glow = pen.New("FFFFFF", 0.045); glow.Fill(new[] { new V3(-4.9, -0.7, 0), new V3(-4.9, 0.7, 0), new V3(-4.75, 0.7, 0), new V3(-4.75, -0.7, 0) }, new V3(0, 0, -1));
            body = pen.New("FFFFFF", 0.05); body.Fill(Shirt, new V3(0, 0, -1)); edges = pen.New("94A3B8", 0.052); Draw(edges, Shirt.Select((p, i) => (p, Shirt[(i + 1) % Shirt.Length])), 0.04);
            for (int c = 0; c < 3; c++) { into[c] = pen.New(Beam[c], 0.03); outOf[c] = pen.New(Beam[c], 0.055); }
            eye = pen.New("F8FAFC", 0.05); Draw(eye, Ring(4.6, -2.3, 0.28).Concat(Enumerable.Range(0, 10).SelectMany(k => { double Y(double t) => 0.62 * Math.Sin(Math.PI * t); double a = k / 10.0, b = (k + 1.1) / 10; return new[] { Seg(3.7 + 1.8 * a, -2.3 + Y(a), 3.7 + 1.8 * b, -2.3 + Y(b)), Seg(3.7 + 1.8 * a, -2.3 - Y(a), 3.7 + 1.8 * b, -2.3 - Y(b)) }; })), 0.07);
            screen = pen.New("FEF9C3", 0.03); shade = pen.New("1E293B", 0.035); pane = pen.New("BAE6FD", 0.05); paneEdge = pen.New("E2E8F0", 0.052);
            looks = board.Words("", 0, 3.25, 0.42); lampName = board.Words("", -5.3, 1.2, 0.34); word = board.Words("", 0, -3.35, 0.36); eyeName = board.Words("your eye", 4.6, -3.3, 0.32); screenName = board.Words("screen", 5.2, -3.3, 0.32);

            foreach (var t in new[] { looks, lampName, word, eyeName, screenName }) t.Colour = "F1F5F9";
            kind = Choice("kind", "What to do", Kinds, () => { if (Exploring) Hello(); else New(); });
            lamp = Choice("lamp", "Light", Lamps, Tell); shirt = Choice("shirt", "Shirt", Shirts, Tell); lamp.Visible = shirt.Visible = () => Colours && Exploring;
            stuff = Choice("stuff", "Put in the light", Stuff, Tell); stuff.Visible = () => !Colours && Exploring; shirt.Index = 1;
            place = Slider("place", "Distance from the torch", 20, 60, 5, 40, "cm", () => Message = "The closer to the torch, the larger the shadow: the light travels past its edges in straight lines."); place.Visible = () => !Colours && Exploring;
            trail = new Grade8Trail(this, Random, () => !Exploring, "Next one", New) { Ending = () => "Take the next one." };
            Read("You see", () => !Exploring && !trail.Finished ? "?" : Colours ? "A " + Shirts[Look(lamp.Index, shirt.Index)].ToLowerInvariant() + " shirt" : ShadowWord(stuff.Index));
            Table.Columns = new[] { new Column("Light"), new Column("Object"), new Column("What you see") }; Table.Needed = 4; Table.MaxRows = 12;
            Hello(); Ask();
        }

        static readonly V3[] Shirt = new[] { (-1.6, 1.3), (-0.55, 1.75), (-0.25, 1.45), (0.25, 1.45), (0.55, 1.75), (1.6, 1.3), (1.95, 0.3), (1.2, 0.05), (1.05, 0.5), (1.05, -1.7), (-1.05, -1.7), (-1.05, 0.5), (-1.2, 0.05), (-1.95, 0.3) }.Select(p => new V3(p.Item1, p.Item2, 0)).ToArray();
        static string ShadowWord(int s) => new[] { "Almost no shadow", "A faint shadow", "A dark shadow" }[s];
        void Hello() => Message = Colours ? "The torch shines on the shirt. Only the light that the shirt reflects can reach your eye." : "The torch shines on the screen. Put something in the light.";
        void Tell()
        {
            if (!Colours) { Message = new[] { "Window glass is transparent: almost all the light goes through.", "Wax paper is translucent: some light goes through, but it is scattered.", "A book is opaque: no light goes through." }[stuff.Index]; return; }
            int see = Look(lamp.Index, shirt.Index); Message = see == 4 ? "No light comes back from the shirt, so it looks black." : see == 0 ? "All the colours come back, so the shirt looks white." : $"Only {Shirts[see].ToLowerInvariant()} light comes back, so the shirt looks {Shirts[see].ToLowerInvariant()}.";
        }

        /// <summary>A new one to explain.</summary>
        public void New()
        {
            trail.Clear();
            if (!Colours)
            {
                int s = Random.Next(3); stuff.Index = s; place.Set(5 * Random.Next(5, 10)); string thing = new[] { "window glass", "wax paper", "a book" }[s], kindWord = new[] { "Transparent", "Translucent", "Opaque" }[s];
                trail.AddOrder($"How much light goes through {thing}?", new[] { "almost all the light goes through.", "some light goes through, but it is scattered.", "no light goes through." }[s], new[] { "Almost all of it", "Some of it", "None of it" }, s, $"Could you read this page through {thing}?");
                trail.AddOrder("What do we call such a material?", $"it is {kindWord.ToLowerInvariant()}.", new[] { "Transparent", "Translucent", "Opaque" }, s, "Transparent: clear. Translucent: some light, but blurry. Opaque: no light.");
                trail.AddOrder("What shadow does it make?", new[] { "almost no shadow, because the light goes through.", "a faint shadow, because some light is blocked.", "a dark shadow, because all the light is blocked." }[s], new[] { "Almost no shadow", "A faint shadow", "A dark shadow" }, s, "A shadow is the place where the light does not arrive.");
                trail.Add("Why does a shadow have the same shape as the object?", "light travels in straight lines, so it can't bend around the object.", "Light travels in straight lines", ("Light bends around the object", "Then the light would fill in the shadow."), ("The object gives off darkness", "Darkness is only the absence of light."));
                trail.Start($"The torch shines on {thing}."); return;
            }
            do { lamp.Index = Random.Next(4); shirt.Index = Random.Next(5); } while (lamp.Index > 0 && shirt.Index == 4 && Random.Next(3) > 0);
            int l = lamp.Index, t = shirt.Index, see = Look(l, t); string light = Lamps[l].ToLowerInvariant(), name = Shirts[t].ToLowerInvariant(), part = t > 0 && t < 4 ? name : "";
            string all = "It reflects all of it", none = "It absorbs all of it", some = part == "" ? "It reflects the red part and absorbs the rest" : $"It reflects the {part} part and absorbs the rest";
            string help = t == 0 ? "A white shirt reflects every colour." : t == 4 ? "A black shirt absorbs every colour." : l == 0 ? $"A {name} shirt reflects {name} light. What happens to the other colours?" : l == t ? $"A {name} shirt reflects {name} light, and this light is {name}." : $"A {name} shirt reflects only {name} light. Is there any {name} in {light}?";
            string right = see == 4 ? none : l == 0 && t > 0 ? some : all;
            trail.Add($"What does the {name} shirt do with the {light}?", right == some ? $"it reflects the {part} light and absorbs the other colours." : right == all ? "it reflects all of this light." : "it absorbs all of this light.", right, new[] { all, none, some }.Where(x => x != right).Select(x => (x, help)).ToArray());
            trail.Add("So which light reaches your eye?", see == 4 ? "no light reaches your eye from the shirt." : see == 0 ? "all the colours reach your eye." : $"only {Shirts[see].ToLowerInvariant()} light reaches your eye.",
                see == 4 ? "No light" : see == 0 ? "All the colours" : $"Only {Shirts[see].ToLowerInvariant()} light",
                new[] { "No light", "All the colours", "Only red light", "Only green light", "Only blue light" }.Where(x => x != (see == 4 ? "No light" : see == 0 ? "All the colours" : $"Only {Shirts[see].ToLowerInvariant()} light")).OrderBy(_ => Random.Next()).Take(3).Select(x => (x, "Your eye gets only the light that the shirt reflects.")).ToArray());
            trail.AddOrder("What colour does the shirt look?", $"the shirt looks {Shirts[see].ToLowerInvariant()}.", Shirts, see, see == 4 ? "When no light reaches your eye, what do you see?" : "The shirt looks like the light that it reflects to your eye.");
            trail.Start($"A {name} shirt is in {light}.");
        }

        void Diagram()
        {
            int l = lamp.Index, t = shirt.Index, see = Look(l, t); bool tell = Exploring || trail.Finished;
            foreach (var s in new[] { body, edges, eye }) s.Visible = Colours; foreach (var s in new[] { screen, shade, pane, paneEdge }) s.Visible = !Colours;
            glow.Colour = Colours ? Seen[l] : "FEF9C3"; body.Colour = tell ? Seen[see] : "64748B";
            for (int c = 0; c < 3; c++)
            {
                double y = 0.45 - 0.45 * c; into[c].Visible = !Colours || Gives(l, c); outOf[c].Visible = Colours && tell && Gives(l, c) && Reflects(t, c);
                if (Colours) { V3 a = new V3(-4.6, y, 0), b = new V3(-1.1, y, 0); Draw(into[c], new[] { (a, b) }.Concat(Head(a, V3.Lerp(a, b, 0.6), 0.3)), 0.1); V3 p = new V3(1.1, y, 0), q = new V3(3.75 + 0.3 * c, -1.6, 0); Draw(outOf[c], new[] { (p, q) }.Concat(Head(p, V3.Lerp(p, q, 0.6), 0.3)), 0.1); into[c].Colour = Beam[c]; }
            }
            looks.Visible = Colours; looks.Text = tell ? $"{Shirts[t]} shirt in {Lamps[l].ToLowerInvariant()}: it looks {Shirts[see].ToLowerInvariant()}" : $"{Shirts[t]} shirt in {Lamps[l].ToLowerInvariant()}: what do you see?";
            lampName.Text = Colours ? Lamps[l] : "Torch"; eyeName.Visible = Colours; screenName.Visible = !Colours;
            if (Colours) { word.Text = tell ? (see == 4 ? "All the light is absorbed" : l == 0 && t > 0 ? "The other colours are absorbed" : "All the light is reflected") : ""; return; }
            // shadows: the torch is a point at x = −4,8, the object stands at d and the screen at 5,2
            double d = -4.8 + place.Value / 100 * 10, h = 0.75, far = h * 10 / (place.Value / 100 * 10), big = Math.Min(3.1, far); int k = stuff.Index;
            void Rect(Shape s, double x0, double y0, double x1, double y1) => s.Fill(new[] { new V3(x0, y0, 0), new V3(x0, y1, 0), new V3(x1, y1, 0), new V3(x1, y0, 0) }, new V3(0, 0, -1));
            Rect(screen, 5.05, -3.1, 5.35, 3.1); Rect(shade, 5.0, -big, 5.36, big); shade.Alpha = new[] { 0.1, 0.5, 1 }[k]; shade.Visible = true;
            Rect(pane, d - 0.1, -h, d + 0.1, h); pane.Colour = new[] { "BAE6FD", "FDE68A", "92400E" }[k]; pane.Alpha = new[] { 0.35, 0.75, 1 }[k]; Draw(paneEdge, Box(d - 0.1, -h, d + 0.1, h), 0.04);
            V3 o = new V3(-4.75, 0, 0); for (int c = 0; c < 3; c++) { into[c].Visible = true; into[c].Colour = "FDE68A"; }
            V3 up = new V3(5.05, far, 0), low = new V3(5.05, -far, 0); double cut = far > 3.6 ? 3.6 / far : 1;
            Draw(into[0], new[] { (o, o + (up - o) * cut) }.Concat(Head(o, V3.Lerp(o, up, 0.3 * cut), 0.3)), 0.07); Draw(into[2], new[] { (o, o + (low - o) * cut) }.Concat(Head(o, V3.Lerp(o, low, 0.3 * cut), 0.3)), 0.07);
            V3 mid = new V3(k == 2 ? d - 0.1 : 5.05, 0, 0); Draw(into[1], new[] { (o, mid) }.Concat(Head(o, V3.Lerp(o, mid, 0.5), 0.3)), 0.07); word.Text = tell ? new[] { "Transparent", "Translucent", "Opaque" }[k] + ": " + ShadowWord(k).ToLowerInvariant() : "";
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); phase += dt;
            string key = $"{kind.Index} {lamp.Index} {shirt.Index} {stuff.Index} {place.Value} {trail.Finished}"; if (key != drawn) { drawn = key; Diagram(); }
        }

        protected override Cell[] Measure()
        {
            if (!Exploring) { Message = "Choose an explore kind to record."; return null; }
            string a = Colours ? Lamps[lamp.Index] : "Torch", b = Colours ? Shirts[shirt.Index] + " shirt" : Stuff[stuff.Index];
            if (Table.Rows.Any(r => r[0].Text == a && r[1].Text == b)) { Message = "You already have this row. Change the light or the object."; return null; }
            Message = "Recorded. Change one thing and look again."; return new Cell[] { a, b, Colours ? Shirts[Look(lamp.Index, shirt.Index)] : ShadowWord(stuff.Index) };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Why a blue book is blue", Marks = 2, Ask = "Explain why a blue book looks blue in white light.",
                Options = new[] { "It reflects blue light and absorbs the other colours", "It absorbs blue light and reflects the other colours", "It makes its own blue light", "It reflects all the colours" }, Why = "One mark is for the reflected colour, and one is for the colours that are absorbed.",
                Slips = { new Slip { Option = 1, Code = "absorb-reflect-swapped", Help = "Which light reaches your eye: the light that is absorbed or the light that is reflected?" }, new Slip { Option = 2, Code = "object-makes-light", Help = "Is the book still blue in a dark room?" }, new Slip { Option = 3, Code = "white-for-colour", Help = "Then it would look white." } }
            });
            int s = Random.Next(1, 4), l = 1 + (s + Random.Next(0, 2)) % 3; if (l == s) l = 1 + l % 3; int ss = s, ll = l;
            Questions.Add(new Question
            {
                Concept = "Coloured light", Marks = 2, Ask = $"A {Shirts[ss].ToLowerInvariant()} cap is placed in {Lamps[ll].ToLowerInvariant()}. What colour does it look, and why?",
                Options = new[] { $"Black, because it absorbs the {Lamps[ll].ToLowerInvariant()} and reflects no light", $"{Shirts[ss]}, because a {Shirts[ss].ToLowerInvariant()} cap is always {Shirts[ss].ToLowerInvariant()}", $"{Shirts[ll]}, because it reflects the {Lamps[ll].ToLowerInvariant()}", "White, because the two colours mix" }, Why = $"There is no {Shirts[ss].ToLowerInvariant()} light to reflect, so no light comes back from the cap.",
                Slips = { new Slip { Option = 1, Code = "colour-fixed", Help = $"To look {Shirts[ss].ToLowerInvariant()} it must reflect {Shirts[ss].ToLowerInvariant()} light. Is there any?" }, new Slip { Option = 2, Code = "reflects-any", Help = "Which colour does the cap reflect?" }, new Slip { Option = 3, Code = "mixes", Help = "The cap gives no light of its own, so there is nothing to mix." } }
            });
            Questions.Add(new Question
            {
                Concept = "White and black clothes", Marks = 2, Ask = "Why do white clothes stay cooler than black clothes in the sun?",
                Options = new[] { "White reflects most of the light, and black absorbs it", "White absorbs most of the light, and black reflects it", "Black clothes are always thicker", "White clothes make cold air" }, Why = "The light that is absorbed warms the cloth.",
                Slips = { new Slip { Option = 1, Code = "absorb-reflect-swapped", Help = "Look at your rows for the white shirt and the black shirt." } }
            });
            Questions.Add(new Question
            {
                Concept = "Opaque, translucent, transparent", Marks = 3, Ask = "Complete the table.",
                Gaps = new Gaps { Heads = new[] { "Material", "Word" }, Rows = new[] { "Window glass | [0]", "Wax paper | [1]", "A wooden door | [2]" }, All = new[] { new Gap("Transparent", "Translucent", "Opaque") { Help = "You can see clearly through it." }, new Gap("Translucent", "Transparent", "Opaque") { Help = "Some light goes through, but you can't see clearly." }, new Gap("Opaque", "Transparent", "Translucent") { Help = "No light goes through." } } },
                Why = "The word says how much light goes through."
            });
            Questions.Add(new Question
            {
                Concept = "Luminous objects", Marks = 2, Ask = "Which TWO are luminous objects, which give off their own light?",
                Options = new[] { "The Sun", "A burning candle", "The Moon", "A mirror" }, Rights = new[] { 0, 1 }, Why = "The Moon and a mirror only reflect light from something else.",
                Slips = { new Slip { Option = 2, Code = "moon-luminous", Help = "The Moon reflects the light of the Sun." }, new Slip { Option = 3, Code = "mirror-luminous", Help = "In a dark room a mirror gives no light." } }
            });
        }
    }
}
