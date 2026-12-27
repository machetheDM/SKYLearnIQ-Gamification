using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A square of new lawn gets a strip on two sides, and a square hedge grows on three sides. The large pieces of the growth give the
    /// derivatives 2x and 3x². 1 unit is 1 m. A piece is a set of directions in which it was added: 1 is right, 2 is the front and 4 is up.
    /// </summary>
    public class GrowingSquare : MathsActivity
    {
        // Pieces with one h are amber, with h² blue and with h³ red, in the scene and in the formula.
        static readonly string[] Paint = { "5E9E45", "F59E0B", "2563EB", "DC2626" }, Ink = { "FFFFFF", "FBBF24", "7DB4FF", "F87171" };
        static readonly double[] Sizes = { 1, 0.5, 0.1, 0.01 };
        const double Thick = 0.16, Gap = 0.75;

        LabChoice shape; LabSlider side, grow; bool apart, picking, asked; double open; string drawn = "";
        readonly Shape[] piece = new Shape[8], rim = new Shape[8]; readonly Sign[] name = new Sign[8]; readonly HashSet<int> picked = new HashSet<int>();

        public override string Id => "growing-square";
        public override string Title => "The square that grows";
        public override string Topic => MathsTopic.Calculus;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "See why the derivative of `x^2` is `2x` and the derivative of `x^3` is `3x^2`. Then use the rule `D_x[ax^n] = nax^(n-1)`.";
        public override string[] Method => new[]
        {
            "The green lawn is a square with sides `x`. Two strips of width `h` are added. Pull the pieces apart to count them.",
            "Make `h` smaller. Which piece becomes too small to matter?",
            "Record the growth divided by `h` for `h = 0,01` and different values of `x`. Look for a rule.",
            "Do the same with the hedge. It is a cube, and it grows on three sides."
        };
        public override string Model => "A real hedge grows unevenly, and not only on three sides. We let one corner stay still, so that the new pieces are easy to count.";
        public override string[] DataSheet => new[] { "`f'(x) = lim_(h->0) col( ; (f(x+h) - f(x))/h)`", "`d/(dx)[ax^n] = nax^(n-1)`, where `n` is any real number", "`sqrt(x) = x^(1/2)` and `1/x^n = x^(-n)`" };

        static int Bits(int n) => (n & 1) + (n >> 1 & 1) + (n >> 2 & 1);
        bool Cube => shape.Index == 1; double X => side.Value; double H => Sizes[(int)grow.Value];
        int Power => Cube ? 3 : 2; double Growth => Math.Pow(X + H, Power) - Math.Pow(X, Power);

        protected override void Build()
        {
            Scene.Room = "CalculusGarden";
            for (int i = 0; i < 8; i++) { piece[i] = Scene.Shape(Paint[Bits(i)]); rim[i] = Scene.Shape("1E293B", 1, true); name[i] = Scene.Label("", 0, 0, 0, 0.2); name[i].Pixels = i == 0 ? 17 : 14; }
            shape = Choice("shape", "What grows?", new[] { "Lawn: a square", "Hedge: a cube" }, () => { picking = false; Say(); });
            side = Slider("x", "Side `x`", 1, 4, 0.5, 3, "m", () => picking = false);
            grow = Slider("h", "Growth `h`", 0, Sizes.Length - 1, 1, 0, "", Say); grow.Format = _ => Text.Num(H) + " m";
            Button("apart", "", () => apart = !apart).Text = () => apart ? "Push the pieces together" : "Pull the pieces apart";
            for (int i = 1; i < 8; i++) { int k = i; var b = Button("piece" + i, "Piece " + i, () => { if (!picked.Remove(k)) picked.Add(k); }); b.InScene = true; b.Visible = () => picking; }

            Formula = () => Cube
                ? $"`((x+h)^3 - x^3)/h = col({Ink[1]} ; 3x^2) + col({Ink[2]} ; 3xh) + col({Ink[3]} ; h^2) = {(picking || asked ? "?" : Num(Growth / H, 4))}`"
                : $"`((x+h)^2 - x^2)/h = col({Ink[1]} ; 2x) + col({Ink[2]} ; h) = {(asked ? "?" : Num(Growth / H, 4))}`";
            Read("Growth", () => asked || picking ? "?" : $"{Text.Num(Growth, 4)} {(Cube ? "m³" : "m²")}"); Read("Growth ÷ `h`", () => asked || picking ? "?" : Text.Num(Growth / H, 4)); Read("Share of the corner", () => asked ? "?" : Share());
            Table.Columns = new[] { new Column("What"), new Column("`x`", "m", 1), new Column("`h`", "m"), new Column("Growth ÷ `h`", "", 4) }; Table.Needed = 4; Table.MaxRows = 12;
            Say(); Ask();
        }

        string Share() { double s = 100 * Math.Pow(H, Power) / Growth; return s < 0.01 ? "less than 0,01%" : Text.Num(s, 2) + "%"; }
        void Say()
        {
            asked = false; int left = Table.Rows.Count;
            Message = left == 0 && H == 1 ? (Cube ? "Three slabs, three bars and one small block are added. Pull them apart to count them." : "Two strips and one small corner are added. Pull them apart to see them.")
                : H > 0.05 ? $"The corner is {Share()} of the growth. Make h smaller until it is less than 1%." : "The corner hardly counts now. Record growth ÷ h, and then change x.";
        }

        protected override void Tick(double dt)
        {
            open = dt == 0 ? (apart ? 1 : 0) : Ease(open, apart ? 1 : 0, 6, dt); double x = X, h = H, g = open * Gap, up = Cube ? x : Thick, wide = x + h + g;
            // The still corner is at the back on the left, on the ground.
            var o = new V3(-(x + h) / 2 - 0.1, 0, (x + h) / 2 + 0.2);
            string key = $"{Cube} {x} {h} {g:0.000}"; double line = Scene.Pixel * 0.8;
            for (int i = 0; i < 8; i++)
            {
                bool on = Cube || i < 4; int bits = Bits(i); piece[i].Visible = rim[i].Visible = on; name[i].Visible = false; if (!on) continue;
                bool r = (i & 1) > 0, f = (i & 2) > 0, t = (i & 4) > 0;
                V3 low = o + new V3(r ? x + g : 0, t ? x + g : 0, f ? -x - g - h : -x), high = o + new V3(r ? x + g + h : x, t ? x + g + h : up, f ? -x - g : 0);
                if (key != drawn) { piece[i].Boxes(new[] { (low, high) }); rim[i].Edges(new[] { (low, high) }, 0.012); }
                bool pale = picking && i > 0 && !picked.Contains(i); piece[i].Colour = Paint[bits]; piece[i].Alpha = pale ? 0.4 : 1; rim[i].Colour = picking && picked.Contains(i) ? "111827" : "1E293B"; piece[i].Tap = picking && i > 0 ? "piece" + i : "";
                // The name stands on the side of the piece that the camera sees.
                var mid = (low + high) * 0.5; name[i].At = Cube ? (t ? new V3(mid.X, high.Y, mid.Z) : r ? new V3(high.X, mid.Y, mid.Z) : new V3(mid.X, mid.Y, low.Z)) : new V3(mid.X, high.Y + 0.02, mid.Z);
                bool room = (!Cube || i > 0) && (bits < 2 && (h > 0.2 || i == 0 || open > 0.6) || open > 0.6); name[i].Visible = room;
                string size = i == 0 ? (Cube ? "x^3" : "x^2") : Cube ? (bits == 1 ? "x^2 h" : bits == 2 ? "xh^2" : "h^3") : bits == 1 ? "xh" : "h^2"; name[i].Text = $"`{size}`"; name[i].Pixels = picking && picked.Contains(i) ? 19 : i == 0 ? 17 : 14; name[i].Colour = i == 0 ? "14532D" : bits == 1 ? "92400E" : bits == 2 ? "1D4ED8" : "B91C1C";
            }
            drawn = key;
            if (Cube) Scene.Look(0.1, wide * 0.42, -0.2, (5.6 + wide * 2.35) * Scene.Back(), 30, 24); else Scene.Look(0, 0.1, -0.1, (4.6 + wide * 1.9) * Scene.Back(), 12, 52);
        }

        protected override Cell[] Measure()
        {
            if (picking || asked) { Message = "Choose what grows, and then record."; return null; }
            string what = Cube ? "Hedge" : "Lawn"; if (Table.Rows.Any(r => r[0].Text == what && r[1].Number == X && r[2].Number == H)) { Message = "This row is in the table already. Change x or h."; return null; }
            Message = H > 0.05 ? "Recorded. A smaller h shows the rule better." : Table.Rows.Count < 3 ? "Recorded. Now change x. Do you see a rule?" : "Recorded. What is the rule for the lawn, and what is it for the hedge?";
            return new Cell[] { what, X, H, Growth / H };
        }

        Action Look(int which, double x, int h, bool pull, string say, bool hide = false, bool pick = false) => () =>
        { shape.Index = which; side.Value = x; grow.Value = h; apart = pull; asked = hide; picking = pick; Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Which pieces give the derivative", Marks = 2, Level = 2, Ask = "Press Show me. In the scene, tap every new piece of the hedge that still counts after you divide the growth by `h` and then let `h` go to 0.",
                Check = () => picked.Count == 0 ? Verdict.Unread("Tap the pieces in the scene first.") : picked.Any(i => Bits(i) > 1) ? Verdict.Wrong("keeps-h", "One of your pieces still has an `h` in it after you divide by `h`. Then it becomes 0.", picked.Count(i => Bits(i) == 1) / 6.0) : picked.Count < 3 ? Verdict.Wrong("piece-missing", "Your choice is right, but the hedge grows on more sides than that.", 0.5) : Verdict.Right(),
                Solve = () => { shape.Index = 1; picking = true; apart = true; picked.Clear(); foreach (int i in new[] { 1, 2, 4 }) picked.Add(i); },
                Why = "Each slab has a volume of `x^2 h`. Divide by `h`, and `x^2` is left. Three slabs give `3x^2`. The bars and the corner keep an `h`, so they go to 0.",
                Show = () => { Look(1, 3, 1, true, "Tap a piece to choose it. Tap it again to leave it out.", false, true)(); picked.Clear(); },
                Prove = Look(1, 3, 3, true, "With h = 0,01 only the three slabs still have a size that you can see.")
            });
            int five = 5 + Random.Next(4);
            Questions.Add(new Question
            {
                Concept = "The rule for a cube", Marks = 1, Level = 1, Ask = $"A hedge is a cube with sides of {five} m. To which number does (growth ÷ `h`) come close when `h` goes to 0?",
                Reply = Reply.Exact($"{3 * five * five}"), Slips = { new Slip { Code = "square-rule", Typed = () => $"{2 * five}", Help = "That is the rule for a square. The hedge gets three slabs, and each is as large as a side of the cube." }, new Slip { Code = "one-slab", Typed = () => $"{five * five}", Help = "On how many sides does the hedge grow?" } },
                Working = () => new[] { $"`3x^2 = 3({five})^2 = {3 * five * five}`" },
                Show = Look(1, 4, 0, true, "Look at the three amber slabs. How large is one of them?", true)
            });
            Questions.Add(new Question
            {
                Concept = "Notation for the derivative", Marks = 2, Level = 1, Ask = "The way in which you write a derivative must match the way in which the function is given. Complete the table.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Given", "Derivative" }, Rows = new[] { "`y = 3x^2` | [0]", "`f(x) = x^3` | [1]", "`D_x[x^2 + 5]` | [2]", "`A = pi r^2` | [3]" },
                    All = new[]
                    {
                        new Gap("`(dy)/(dx) = 6x`", "`f'(x) = 6x`", "`y = 6x`") { Help = "The function has the name `y`. Which notation has a `y` in it, and says that it is a derivative?" },
                        new Gap("`f'(x) = 3x^2`", "`f(x) = 3x^2`", "`(dy)/(dx) = 3x^2`") { Help = "The function has the name `f`." },
                        new Gap("`D_x[x^2 + 5] = 2x`", "`D_x[2x]`", "`f'(x) = 2x`") { Help = "Nobody gave this function a name. Keep `D_x[...]` on the left, and write the answer without `D_x`." },
                        new Gap("`(dA)/(dr) = 2pi r`", "`(dA)/(dx) = 2pi r`", "`(dy)/(dx) = 2pi r`") { Help = "What are the two letters in the formula for this area?" }
                    }
                },
                Why = "`y'` is right for the first one too. It means the same as `(dy)/(dx)`."
            });
            int a = 2 * (1 + Random.Next(4)), b = 2 + Random.Next(5), c = 2 + Random.Next(3);
            Questions.Add(new Question
            {
                Concept = "Write as powers first", Marks = 3, Level = 2, Ask = "The rule `D_x[ax^n] = nax^(n-1)` works only for powers of `x`. Write each term as a power of `x`.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Term", "As a power" }, Rows = new[] { $"`{a}sqrt(x)` | [0]", $"`{b}/x^2` | [1]", $"`1/({c}x)` | [2]" },
                    All = new[]
                    {
                        new Gap($"`{a}x^(1/2)`", $"`({a}x)^(1/2)`", $"`{a}x^2`", $"`{a}x^(-1)`") { Help = "A square root is the power `1/2`. Is the number in front under the root?" },
                        new Gap($"`{b}x^(-2)`", $"`-{b}x^2`", $"`1/{b} x^(-2)`", $"`{b}x^(1/2)`") { Help = "Only the power of `x` moves up from below the line. What happens to its exponent?" },
                        new Gap($"`1/{c} x^(-1)`", $"`{c}x^(-1)`", $"`-{c}x`", $"`x^(-{c})`") { Help = $"The {c} is also below the line, and it has no exponent to change." }
                    }
                },
                Why = $"`1/({c}x) = 1/{c} * 1/x`, so the {c} stays below the line."
            });
            int d = 2 + Random.Next(4);
            Questions.Add(new Question
            {
                Concept = "Derivative of a root and a fraction", Marks = 3, Level = 2, Ask = $"Determine `D_x[{2 * a}sqrt(x) - {d}/x^2 + {b}]`.",
                Reply = Reply.Expression($"{a}x^(-1/2) + {2 * d}x^(-3)"),
                Slips =
                {
                    new Slip { Code = "constant-stays", Typed = () => $"{a}x^(-1/2) + {2 * d}x^(-3) + {b}", Help = $"The derivative of a number such as {b} is 0." },
                    new Slip { Code = "sign-of-power", Typed = () => $"{a}x^(-1/2) - {2 * d}x^(-3)", Help = "Multiply the two negative numbers `-" + d + "` and `-2`." },
                    new Slip { Code = "power-plus-one", Typed = () => $"{a}x^(-1/2) + {2 * d}x^(-1)", Help = "`-2 - 1` is not `-1`." },
                    new Slip { Code = "power-kept", Typed = () => $"{a}x^(1/2) + {2 * d}x^(-2)", Help = "Subtract 1 from each exponent." }
                },
                Working = () => new[] { $"`= D_x[{2 * a}x^(1/2) - {d}x^(-2) + {b}]`", $"`= {a}x^(-1/2) + {2 * d}x^(-3)`" }
            });
            int m = 2 + Random.Next(5), k = 2 + Random.Next(6);
            Questions.Add(new Question
            {
                Concept = "Divide before you differentiate", Marks = 3, Level = 3, Ask = $"Determine `(dy)/(dx)` if `y = (x^2 + {m}x - {k})/x`.",
                Reply = Reply.Expression($"1 + {k}/x^2"),
                Slips =
                {
                    new Slip { Code = "top-over-bottom", Typed = () => $"2x + {m}", Help = "You may not find the derivatives of the top and the bottom separately. First divide each term by `x`." },
                    new Slip { Code = "sign-of-power", Typed = () => $"1 - {k}/x^2", Help = $"`-{k}/x = -{k}x^(-1)`. Multiply two negative numbers." },
                    new Slip { Code = "constant-stays", Typed = () => $"1 + {m} + {k}/x^2", Help = $"After you divide, {m} is a number without `x`." }
                },
                Working = () => new[] { $"`y = x + {m} - {k}x^(-1)`", $"`(dy)/(dx) = 1 + {k}x^(-2) = 1 + {k}/x^2`" }
            });
            int side0 = 4 + Random.Next(6); double thin = new[] { 0.05, 0.02, 0.1 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Using the derivative for a small change", Marks = 2, Level = 3, Unit = "m²", Ask = $"A square lawn has sides of {side0} m, and `(dA)/(dx) = 2x`. Each side becomes {Text.Num(thin)} m longer. Use the derivative to estimate by how much the area grows.",
                Reply = Reply.Exact(Num(2 * side0 * thin)),
                Slips = { new Slip { Code = "derivative-only", Typed = () => $"{2 * side0}", Help = $"That is the growth for each metre. The sides grow by only {Text.Num(thin)} m." }, new Slip { Code = "exact-growth", Typed = () => Num(2 * side0 * thin + thin * thin, 6), Help = "That is the exact growth, with the small corner. The estimate uses only the two strips." }, new Slip { Code = "one-strip", Typed = () => Num(side0 * thin), Help = "How many strips are there?" } },
                Working = () => new[] { $"`2x = 2({side0}) = {2 * side0}`", $"`{2 * side0} * {Num(thin)} = {Num(2 * side0 * thin)}` m²", $"The small corner of {Num(thin * thin, 6)} m² is left out." },
                Show = Look(0, 4, 1, true, "The estimate uses the two amber strips and leaves out the blue corner.", true)
            });
        }
    }
}
