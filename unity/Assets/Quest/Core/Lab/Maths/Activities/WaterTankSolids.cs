using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, measurement. A farmer orders water tanks and feed bins in the shapes of a cylinder, a cone, a sphere and a square
    /// pyramid. The learner multiplies every dimension of a tank by the same number k until the new tank holds what the order asks, and
    /// finds that the volume grows by k³ and the surface area by k². The questions are the volume and surface area of the solids, with
    /// the slant height, scaling, and a composite solid. Lengths are in metres.
    /// </summary>
    public class WaterTankSolids : MathsActivity, IGrade10
    {
        enum Solid { Cylinder, Cone, Sphere, Pyramid }
        static readonly string[] Names = { "cylinder", "cone", "sphere", "square pyramid" };
        class Tank { public Solid Kind; public double R, H; public double K; public string Want; }
        Tank[] tanks; int round; bool asked; Tank shown;
        readonly Shape[] before = new Shape[4], after = new Shape[4]; Shape ground; Sign nameBefore, nameAfter;
        LabSlider k;

        public override string Id => "water-tank-solids";
        public override string Title => "Bigger water tanks";
        public override string Topic => "Measurement";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Make a water tank bigger by multiplying every dimension by `k`, and find out what that does to its volume and its surface area.";
        public override string[] Method => new[]
        {
            "The grey tank on the left is the old one. The blue tank on the right is the new one.",
            "Every length of the new tank is `k` times the length of the old one. Change `k` with the slider.",
            "Each order asks for a new tank with a certain volume or surface area. Set `k`, then record it.",
            "Three orders make the round. Compare `k` with the two ratios in your table, and answer the questions."
        };
        public override string Model => "The tanks are solids without a thickness. A real tank has walls, so it holds a little less than its outside volume.";
        public override string[] DataSheet => new[]
        {
            "Cylinder: `V = pi r^2 h`, `A = 2 pi r^2 + 2 pi r h`", "Cone: `V = 1/3 pi r^2 h`, `A = pi r^2 + pi r s`", "Sphere: `V = 4/3 pi r^3`, `A = 4 pi r^2`",
            "Square pyramid: `V = 1/3 b^2 h`, `A = b^2 + 4 * 1/2 b s`, where `s` is the slant height of a face"
        };

        public static double Volume(int kind, double r, double h) => kind == 0 ? Math.PI * r * r * h : kind == 1 ? Math.PI * r * r * h / 3 : kind == 2 ? 4 * Math.PI * r * r * r / 3 : r * r * h / 3;
        public static double Area(int kind, double r, double h) => kind == 0 ? 2 * Math.PI * r * r + 2 * Math.PI * r * h : kind == 1 ? Math.PI * r * r + Math.PI * r * Math.Sqrt(r * r + h * h) : kind == 2 ? 4 * Math.PI * r * r : r * r + 2 * r * Math.Sqrt(h * h + r * r / 4);
        static string Sizes(Tank t) => t.Kind == Solid.Sphere ? $"`r = {Num(t.R)}` m" : t.Kind == Solid.Pyramid ? $"`b = {Num(t.R)}` m, `h = {Num(t.H)}` m" : $"`r = {Num(t.R)}` m, `h = {Num(t.H)}` m";

        Tank Make(Solid kind, int order)
        {
            var t = new Tank { Kind = kind, R = kind == Solid.Pyramid ? 1.5 + 0.5 * Random.Next(3) : 0.8 + 0.2 * Random.Next(3), H = 1.5 + 0.5 * Random.Next(3) };
            (t.K, t.Want) = new[] { (2.0, "8 times the volume"), (3.0, "9 times the surface area"), (0.5, "an eighth of the volume"), (2.0, "4 times the surface area"), (3.0, "27 times the volume"), (1.5, "2,25 times the surface area") }[order];
            return t;
        }

        protected override void Build()
        {
            Scene.Room = "AlgebraYard"; ground = Scene.Shape("C9B79C");
            var kinds = new[] { Solid.Cylinder, Solid.Cone, Solid.Sphere, Solid.Pyramid }.OrderBy(_ => Random.Next()).Take(3).ToArray(); var orders = Enumerable.Range(0, 6).OrderBy(_ => Random.Next()).Take(3).ToArray();
            tanks = new[] { Make(kinds[0], orders[0]), Make(kinds[1], orders[1]), Make(kinds[2], orders[2]) };
            for (int i = 0; i < 4; i++) { before[i] = Unit(Scene.Shape("94A3B8"), i); after[i] = Unit(Scene.Shape("3B82F6"), i); }
            nameBefore = Scene.Label("old", 0, 0, 0); nameBefore.Pixels = 15; nameAfter = Scene.Label("new", 0, 0, 0); nameAfter.Pixels = 15; nameAfter.Colour = "1D4ED8";
            k = Slider("k", "Multiply every length by `k`", 0.5, 3, 0.5, 1); k.Visible = () => !asked;
            Button("back", "Back to the orders", () => { asked = false; shown = null; Clue(); }, true).Visible = () => asked;
            Formula = () => $"Old {Names[(int)Now.Kind]}: {Sizes(Now)}";
            Read("Volume: new ÷ old", () => Num(Math.Pow(K, 3), 3)); Read("Area: new ÷ old", () => Num(K * K, 3));
            Table.Columns = new[] { new Column("Tank"), new Column("Order"), new Column("`k`", "", 1), new Column("Volume ratio", "", 3), new Column("Area ratio", "", 3) }; Table.Needed = 3; Table.MaxRows = 3;
            Clue(); Ask();
        }

        /// <summary>A solid with every length 1 (the radius, the height, or the side of the base), drawn around its own middle at the bottom.</summary>
        static Shape Unit(Shape s, int kind)
        {
            if (kind == 0) s.Spin(new[] { (0.0, 0.0), (1.0, 0.0), (1.0, 1.0), (0.0, 1.0) }, 40);
            else if (kind == 1) s.Spin(new[] { (0.0, 0.0), (1.0, 0.0), (0.0, 1.0) }, 40);
            else if (kind == 2) s.Spin(Enumerable.Range(0, 21).Select(i => (Math.Sin(Math.PI * i / 20), 1 - Math.Cos(Math.PI * i / 20))).ToList(), 32);
            else { s.Spin(new[] { (0.0, 0.0), (Math.Sqrt(0.5), 0.0), (0.0, 1.0) }, 4); s.Turn = new V3(0, 45, 0); }
            return s;
        }

        Tank Now => asked && shown != null ? shown : tanks[Math.Min(round, 2)];
        double K => asked && shown != null ? shown.K : k.Value;
        void Clue() => Message = round > 2 ? "All three orders are recorded. Compare `k` with the volume ratio and the area ratio. Then answer the questions." : $"Order {round + 1} of 3: a new {Names[(int)tanks[round].Kind]} with {tanks[round].Want} of the old one. Set `k`, and record it.";

        protected override Cell[] Measure()
        {
            if (asked) { Message = "Go back to the orders first."; return null; }
            if (round > 2) { Clue(); return null; }
            var t = tanks[round];
            if (k.Value != t.K) { bool volume = t.Want.Contains("volume"); double got = volume ? Math.Pow(k.Value, 3) : k.Value * k.Value; Message = $"With `k = {Num(k.Value)}` the new {(volume ? "volume" : "surface area")} is {Num(got, 3)} times the old one. The order asks for {t.Want}."; return null; }
            var row = new Cell[] { Names[(int)t.Kind], t.Want, t.K, Math.Pow(t.K, 3), t.K * t.K }; round++; k.Value = 1; Clue(); Message = "Recorded. " + Message; return row;
        }

        protected override void Tick(double dt)
        {
            var t = Now; int i = (int)t.Kind; double r = t.R, h = t.Kind == Solid.Sphere ? 2 * t.R : t.H, kk = K;
            double wide0 = t.Kind == Solid.Pyramid ? r * 0.75 : r, wide1 = wide0 * kk, gap = 0.9, x0 = -gap - wide0, x1 = gap + wide1;
            for (int j = 0; j < 4; j++) { before[j].Visible = after[j].Visible = j == i; }
            V3 Size(double f) => t.Kind == Solid.Sphere ? new V3(r * f, r * f, r * f) : t.Kind == Solid.Pyramid ? new V3(r * f, h * f, r * f) : new V3(r * f, h * f, r * f);
            before[i].At = new V3(x0, 0, 0); before[i].Scale = Size(1); after[i].At = new V3(x1, 0, 0); after[i].Scale = Size(kk);
            nameBefore.At = new V3(x0, h + 0.5, 0); nameAfter.At = new V3(x1, h * kk + 0.5, 0); nameAfter.Text = $"new, k = {Num(kk)}";
            double span = x1 + wide1 - (x0 - wide0), top = Math.Max(h, h * kk); ground.Boxes(new[] { (new V3(x0 - wide0 - 1.5, -0.08, -3), new V3(x1 + wide1 + 1.5, 0, 3)) });
            Scene.Look((x0 - wide0 + x1 + wide1) / 2, top * 0.5, 0, (3 + 1.25 * Math.Max(span, top * 1.6)) * (Scene.ScreenWide < 520 ? 1.6 : 1), -20, 0); Scene.LowPitch = 6;
        }

        // ---- the questions
        Action Look(string say, Tank t) => () => { asked = true; shown = t; Message = say; };
        static string Pi2(double v) => Fixed(v, 2);

        void Ask()
        {
            // 1. the volume of a cylinder
            double r1 = 0.5 * (3 + Random.Next(4)), h1 = 0.5 * (3 + Random.Next(8)); double v1 = Volume(0, r1, h1);
            Questions.Add(new Question
            {
                Concept = "The volume of a cylinder", Marks = 2, Level = 1, Unit = "m³", Ask = $"A water tank is a cylinder with radius {Num(r1)} m and height {Num(h1)} m. Calculate its volume. Give TWO decimals.", Reply = Reply.Rounded(v1, 2),
                Slips = { new Slip { Code = "diameter-for-radius", Typed = () => Pi2(Volume(0, 2 * r1, h1)), Help = "Use the radius, not the diameter." }, new Slip { Code = "r-not-squared", Typed = () => Pi2(Math.PI * r1 * h1), Help = "The area of the circle at the bottom is `pi r^2`." } },
                Working = () => new[] { $"`V = pi({Num(r1)})^2({Num(h1)}) = {Pi2(v1)}` m³" },
                Show = Look("The volume is the area of the circle at the bottom times the height.", new Tank { Kind = Solid.Cylinder, R = r1 / 2, H = h1 / 2, K = 2 })
            });

            // 2. the surface area of a closed cylinder
            double r2 = 0.5 * (2 + Random.Next(5)), h2 = 0.5 * (3 + Random.Next(8)); double a2 = Area(0, r2, h2);
            Questions.Add(new Question
            {
                Concept = "The surface area of a cylinder", Marks = 3, Level = 2, Unit = "m²", Ask = $"A closed tank is a cylinder with radius {Num(r2)} m and height {Num(h2)} m. Calculate its total surface area. Give TWO decimals.", Reply = Reply.Rounded(a2, 2),
                Slips = { new Slip { Code = "one-circle", Typed = () => Pi2(Math.PI * r2 * r2 + 2 * Math.PI * r2 * h2), Help = "A closed tank has a circle at the top and one at the bottom." }, new Slip { Code = "no-circles", Typed = () => Pi2(2 * Math.PI * r2 * h2), Help = "That is only the curved side. Add the two circles." } },
                Working = () => new[] { $"`A = 2 pi({Num(r2)})^2 + 2 pi({Num(r2)})({Num(h2)}) = {Pi2(a2)}` m²" }
            });

            // 3. a cone with the slant height
            var (cr, ch, cs) = new[] { (3, 4, 5), (6, 8, 10), (5, 12, 13), (8, 6, 10) }[Random.Next(4)]; double ca = Area(1, cr, ch);
            Questions.Add(new Question
            {
                Concept = "The surface area of a cone", Marks = 4, Level = 2, Unit = "m²", Ask = $"A feed bin is a cone with radius {cr} m and height {ch} m, with a floor. Calculate its total surface area. Give TWO decimals.", Reply = Reply.Rounded(ca, 2),
                Slips = { new Slip { Code = "height-for-slant", Typed = () => Pi2(Math.PI * cr * cr + Math.PI * cr * ch), Help = "The curved part uses the slant height `s`, along the side of the cone. Find it with Pythagoras." }, new Slip { Code = "no-floor", Typed = () => Pi2(Math.PI * cr * cs), Help = "The bin has a floor too: add `pi r^2`." } },
                Working = () => new[] { $"`s = sqrt({cr}^2 + {ch}^2) = {cs}` m", $"`A = pi({cr})^2 + pi({cr})({cs}) = {Pi2(ca)}` m²" }
            });

            // 4. the volume of a cone
            double r4 = 0.5 * (2 + Random.Next(5)), h4 = 0.5 * (3 + Random.Next(8)); double v4 = Volume(1, r4, h4);
            Questions.Add(new Question
            {
                Concept = "The volume of a cone", Marks = 2, Level = 1, Unit = "m³", Ask = $"A funnel is a cone with radius {Num(r4)} m and height {Num(h4)} m. Calculate its volume. Give TWO decimals.", Reply = Reply.Rounded(v4, 2),
                Slips = { new Slip { Code = "forgot-third", Typed = () => Pi2(3 * v4), Help = "A cone holds a third of the cylinder with the same base and height." } },
                Working = () => new[] { $"`V = 1/3 pi({Num(r4)})^2({Num(h4)}) = {Pi2(v4)}` m³" }
            });

            // 5. a sphere
            double r5 = 0.5 * (1 + Random.Next(6)); double v5 = Volume(2, r5, 0);
            Questions.Add(new Question
            {
                Concept = "The volume of a sphere", Marks = 2, Level = 1, Unit = "m³", Ask = $"A round gas tank is a sphere with a diameter of {Num(2 * r5)} m. Calculate its volume. Give TWO decimals.", Reply = Reply.Rounded(v5, 2),
                Slips = { new Slip { Code = "diameter-for-radius", Typed = () => Pi2(Volume(2, 2 * r5, 0)), Help = "The formula uses the radius: half of the diameter." } },
                Working = () => new[] { $"`r = {Num(r5)}` m", $"`V = 4/3 pi({Num(r5)})^3 = {Pi2(v5)}` m³" }
            });

            // 6. a square pyramid
            int b6 = 2 * (2 + Random.Next(4)), h6 = 3 + Random.Next(6); double v6 = Volume(3, b6, h6), s6 = Math.Sqrt(h6 * h6 + b6 * b6 / 4.0), a6 = Area(3, b6, h6);
            Questions.Add(new Question
            {
                Concept = "The surface area of a square pyramid", Marks = 4, Level = 3, Unit = "m²", Ask = $"A roof is a square pyramid with a base of {b6} m by {b6} m and a height of {h6} m. Calculate the total surface area of the pyramid, with its base. Give TWO decimals.", Reply = Reply.Rounded(a6, 2),
                Slips = { new Slip { Code = "height-for-slant", Typed = () => Pi2(b6 * b6 + 2 * b6 * h6), Help = "Each face is a triangle whose height is the slant height `s`, not the height of the pyramid." } },
                Working = () => new[] { $"`s = sqrt({h6}^2 + {b6 / 2}^2) = {Fixed(s6, 2)}` m", $"`A = {b6}^2 + 4 * 1/2 * {b6} * s = {Pi2(a6)}` m²" }
            });

            // 7. multiply every dimension by k
            int k7 = 2 + Random.Next(3); double old7 = 5 * (2 + Random.Next(20)); bool vol = Random.Next(2) == 0;
            Questions.Add(new Question
            {
                Concept = "Multiply every dimension by k", Marks = 2, Level = 2, Unit = vol ? "m³" : "m²", Ask = $"A tank has a {(vol ? "volume" : "surface area")} of {Num(old7)} {(vol ? "m³" : "m²")}. Every one of its lengths is multiplied by {k7}. What is the {(vol ? "volume" : "surface area")} of the new tank?", Reply = Reply.Exact(Num(old7 * Math.Pow(k7, vol ? 3 : 2))),
                Slips = { new Slip { Code = "times-k", Typed = () => Num(old7 * k7), Help = vol ? "The volume has three lengths multiplied together: length, breadth and height." : "An area has two lengths multiplied together." }, new Slip { Code = "wrong-power", Typed = () => Num(old7 * Math.Pow(k7, vol ? 2 : 3)), Help = vol ? "That is what happens to an area. A volume grows by `k^3`." : "That is what happens to a volume. An area grows by `k^2`." } },
                Working = () => new[] { $"New {(vol ? "volume" : "area")} `= {k7}^{(vol ? 3 : 2)} * {Num(old7)} = {Num(old7 * Math.Pow(k7, vol ? 3 : 2))}`" },
                Show = Look("Every length of the new tank is k times as long.", new Tank { Kind = Solid.Cylinder, R = 0.8, H = 1.5, K = k7 })
            });

            // 8. a composite solid
            double r8 = 0.5 * (2 + Random.Next(4)), h8 = 1 + Random.Next(4); double v8 = Volume(0, r8, h8) + Volume(2, r8, 0) / 2;
            Questions.Add(new Question
            {
                Concept = "A cylinder with a dome", Marks = 3, Level = 3, Unit = "m³", Ask = $"A silo is a cylinder with radius {Num(r8)} m and height {Num(h8)} m, with a half sphere on top as a dome. Calculate the volume of the silo. Give TWO decimals.", Reply = Reply.Rounded(v8, 2),
                Slips = { new Slip { Code = "whole-sphere", Typed = () => Pi2(Volume(0, r8, h8) + Volume(2, r8, 0)), Help = "The dome is HALF a sphere." }, new Slip { Code = "only-cylinder", Typed = () => Pi2(Volume(0, r8, h8)), Help = "Add the volume of the dome." } },
                Working = () => new[] { $"Cylinder: `pi({Num(r8)})^2({Num(h8)}) = {Pi2(Volume(0, r8, h8))}`", $"Dome: `1/2 * 4/3 pi({Num(r8)})^3 = {Pi2(Volume(2, r8, 0) / 2)}`", $"`V = {Pi2(v8)}` m³" }
            });
        }
    }
}
