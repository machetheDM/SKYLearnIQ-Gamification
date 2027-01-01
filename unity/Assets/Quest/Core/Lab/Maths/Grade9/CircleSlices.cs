using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// First a wheel rolls one turn, so its rim is laid out as a straight line: always a little more than 3 diameters. Then the same circle is cut into slices that
    /// are put side by side. They become almost a rectangle, half the circumference long and one radius high.
    /// </summary>
    public class CircleSlices : MathsActivity
    {
        const string Rim = "DC2626", Ray = "2563EB"; int round; bool guest, gSlices; double gR; readonly int[] d = new int[3]; readonly HashSet<int> kept = new HashSet<int>(); LabSlider turn, slices, open; Plane plane; Outline wheel, spoke, rolled, arc, diameter, half, high; Shape up, down; Name nameR, nameC; string drawn = "";
        int d1, r2, r3, d4, s5;

        public override string Id => "circle-slices";
        public override string Title => "Roll it, and slice it";
        public override string Topic => Grade9Maths.Measurement;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out where `pi` comes from, and why the area of a circle is `pi * r^2`.";
        public override string[] Method => new[]
        {
            "Rounds 1 to 3: let the wheel roll exactly one turn. The red line is then as long as the rim: the circumference.", "Record it, and look at the last column: the circumference divided by the diameter. What do you notice after three wheels?",
            "Round 4: cut the circle into slices and put them side by side. Take many slices.", "Then it is almost a rectangle. How long is it, and how high is it?"
        };
        public override string Model => "Even with 48 slices, the long sides are not quite straight. The more slices you take, the closer it comes to a rectangle.";
        public override string[] DataSheet => new[] { "`pi = \"circumference\"/\"diameter\" ~= 3,14`", "Circumference: `C = pi * d = 2 * pi * r`", "Area: `A = pi * r^2`", "The radius `r` is half of the diameter `d`." };
        const double Pi = Math.PI; bool Cut => guest ? gSlices : round == 3; double R => guest ? gR : d[Math.Min(round, 2)] / 2.0; bool Done => kept.Contains(round); int Cuts => 2 * (int)slices.Value;

        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsWall"; plane = new Plane(Scene, -1, 1, -1, 1) { Axes = false, Grid = false, Numbers = false, NameX = "", NameY = "", BoardAlpha = 0.97 }; up = Scene.Shape("FB923C", 1, true); down = Scene.Shape("60A5FA", 1, true); wheel = plane.Circle("334155", 0, 0, 1, "E2E8F0"); wheel.Pixels = 3; diameter = plane.Line(Ray); diameter.Pixels = 3; spoke = plane.Line("94A3B8"); rolled = plane.Line(Rim); rolled.Pixels = 5; arc = plane.Line(Rim); arc.Pixels = 5; half = plane.Line(Rim); half.Pixels = 4; high = plane.Line(Ray); high.Pixels = 4; nameR = plane.Name("", 0, 0, 180, Ray); nameC = plane.Name("", 0, 0, -90, Rim);
            turn = Slider("turn", "Roll the wheel", 0, 100, 5, 0, "% of a turn", Tell); slices = Slider("slices", "Number of slices", 2, 24, 1, 3, "", Tell); slices.Format = v => Num(2 * v); open = Slider("open", "Put the slices side by side", 0, 100, 10, 0, "%", Tell); turn.Visible = () => !guest && !Done && round < 3; slices.Visible = () => !guest && round == 3; open.Visible = () => !guest && round == 3;
            Button("next", "Next round", () => { round = Math.Min(3, round + 1); Lay(); }, true).Visible = () => !guest && round < 3 && Done; Button("back", "Back to my round", Lay, true).Visible = () => guest;
            Read("Radius", () => Num(R, 1)); Read("Red line", () => guest ? "?" : Num(Cut ? Pi * R : Pi * 2 * R * turn.Value / 100, 2)); Formula = () => Cut ? "`A = (1/2 * C) * r = pi * r * r`" : guest || turn.Value < 100 && !Done ? "`pi = C/d`" : $"`C/d = {Num(2 * Pi * R, 2)}/{Num(2 * R)} ~= 3,14`"; Table.Columns = new[] { new Column("Round", "", 0), new Column("`d` or `r`", "", 1), new Column("Length", "", 2), new Column("Result", "", 2) }; Lay(); Ask();
        }
        void Choose()
        {
            d[0] = Random.Next(2, 4); d[1] = Random.Next(4, 7); d[2] = Random.Next(7, 11); d1 = 10 * Random.Next(3, 9); do { r2 = Random.Next(3, 10); } while (2 * r2 == d1); r3 = 5 * Random.Next(2, 9); d4 = 20 * Random.Next(3, 8); s5 = 2 * Random.Next(5, 11); if (s5 == 2 * r2) s5 += 2;
        }

        // ---- the rounds
        void Lay() { guest = false; turn.Value = Done ? 100 : 0; if (round == 3) { slices.Value = Done ? 24 : 3; open.Value = Done ? 100 : 0; } Tell(); }
        void Tell()
        {
            if (guest) return; if (Done) { Message = round < 2 ? "This wheel is recorded. Press Next round." : round == 2 ? "Three wheels: the result is the same each time. This number is `pi`. Press Next round." : "All four rounds are done. Go to the questions."; return; }
            Message = round < 3 ? turn.Value < 100 ? $"Round {round + 1}. This wheel has a diameter of {d[round]}. Let it roll one full turn." : $"One turn. The red line is {Num(Pi * d[round], 2)} long. Record it." : open.Value < 100 ? "Round 4. Put the slices side by side." : Cuts < 24 ? "The edge is still wavy. Take more slices." : "Almost a rectangle: one radius high, and half of the rim long. Record it.";
        }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your round first."; return null; } if (Done) { Tell(); return null; } if (round < 3 && turn.Value < 100) { Message = "Let the wheel roll one FULL turn first."; return null; } if (round == 3 && (open.Value < 100 || Cuts < 24)) { Tell(); return null; }
            double r = R; kept.Add(round); Tell(); return round < 3 ? new Cell[] { round + 1, d[round], Pi * d[round], Pi } : new Cell[] { 4, r, Pi * r, Pi * r * r };
        }

        // ---- the scene
        protected override void Tick(double dt)
        {
            double r = R; bool cut = Cut; plane.Fill(66, 62, 14); double t = guest ? 1 : turn.Value / 100; int n = guest ? 48 : Cuts; double o = guest ? 1 : open.Value / 100; string key = $"{r} {cut} {t} {n} {o}"; if (key == drawn) return; drawn = key;
            plane.Window(cut ? 1.6 * r : -r * 1.25, cut ? 6.3 * r : 2 * Pi * r + r * 1.25, cut ? -0.1 * r : -r * 0.6, 2.45 * r); plane.Fill(66, 62, 14); foreach (var x in new[] { wheel, diameter, spoke, rolled, arc }) x.Visible = !cut; up.Visible = down.Visible = cut; half.Visible = high.Visible = cut && o > 0.95;
            if (!cut)
            {
                double c = 2 * Pi * r * t, a0 = -Math.PI / 2 - 2 * Pi * t; wheel.To(Plane.Round(c, r, r)); diameter.To((c - r * Math.Cos(a0), r - r * Math.Sin(a0)), (c + r * Math.Cos(a0), r + r * Math.Sin(a0))); spoke.To((-r, 0), (2 * Pi * r + r, 0)); rolled.To((0, 0), (c, 0)); rolled.Visible = t > 0; arc.Visible = t < 1;
                int k = 48; arc.To(Enumerable.Range(0, k + 1).Select(i => { double a = -Math.PI / 2 - 2 * Pi * t + (-2 * Pi * (1 - t)) * i / k * -1; return (c + r * Math.Cos(a), r + r * Math.Sin(a)); }).ToArray()); nameR.Text = $"`d = {Num(2 * r)}`"; nameR.Side = 90; nameR.To(c, r); nameC.Text = guest ? "`C = ?`" : $"{Num(c, 2)}"; nameC.To(c / 2, 0); nameC.Visible = t > 0;
            }
            else
            {
                double w = 2 * Pi / n, cx = Pi * r, cy = r; var a = new List<V3>(); var ai = new List<int>(); var b = new List<V3>(); var bi = new List<int>(); double chord = 2 * r * Math.Sin(w / 2), left = Pi * r / 2 + r * 0.5;
                for (int i = 0; i < n; i++)
                {   // every slice turns from its place in the circle to its place in the row
                    bool flat = i % 2 == 0; double mid = Math.PI / 2 + Math.PI - (i + 0.5) * w; if (mid < -Math.PI / 2) mid += 2 * Pi; double end = flat ? -Math.PI / 2 : Math.PI / 2, tipX = left + (i + 0.5) * chord / 2 * 1.0, tipY = flat ? 0.5 * r + r : 0.5 * r; double off = end - mid; while (off > Math.PI) off -= 2 * Pi; while (off < -Math.PI) off += 2 * Pi; double at = mid + off * o, x = cx + (tipX - cx) * o, y = cy + (tipY - cy) * o;
                    var (p, q) = flat ? (a, ai) : (b, bi); int m = Math.Max(2, 48 / n), first = p.Count; p.Add(plane.At(x, y, 3)); for (int k = 0; k <= m; k++) { double g = at - w / 2 + w * k / m; p.Add(plane.At(x + r * Math.Cos(g), y + r * Math.Sin(g), 3)); } for (int k = 0; k < m; k++) { q.AddRange(new[] { first, first + k + 2, first + k + 1 }); }
                }
                up.Set(a, ai); down.Set(b, bi); double l0 = left, l1 = left + n * chord / 2; half.To((l0, 0.5 * r), (l1, 0.5 * r)); high.To((l1 + 0.12 * r, 0.5 * r), (l1 + 0.12 * r, 1.5 * r)); nameC.Visible = half.Visible; nameC.Text = guest ? "half of the rim" : $"{Num(Pi * r, 2)}"; nameC.To((l0 + l1) / 2, 0.5 * r); nameR.Visible = true; nameR.Text = $"`r = {Num(r, 1)}`"; if (half.Visible) { nameR.Side = 0; nameR.To(l1 + 0.12 * r, r); } else { nameR.Side = 90; nameR.To(cx, 2 * r); }
            }
        }

        // ---- the questions
        Action See(string say, double r, bool cut) => () => { guest = true; gR = r; gSlices = cut; Message = say; };
        void Ask()
        {
            string N(double v) => Num(Math.Round(v, 4)); const double P = 3.14; Questions.Add(new Question
            {
                Concept = "Circumference", Marks = 2, Level = 1, Unit = "cm", Ask = $"A bicycle wheel has a diameter of {d1} cm. How far does the bicycle go when the wheel turns once? Use `pi = 3,14`.", Reply = Reply.Exact(N(P * d1)), Slips = { new Slip { Code = "diameter-as-radius", Typed = () => N(2 * P * d1), Help = "You used `2 * pi * r`, but the number that is given is the DIAMETER." }, new Slip { Code = "area-for-circumference", Typed = () => N(P * d1 * d1 / 4), Help = "That is an area. The way along the ground is the circumference." } }, Working = () => new[] { "`C = pi * d`", $"`C = 3,14 * {d1} = {N(P * d1)}` cm" }, Show = See("One turn lays out the whole rim on the ground.", 2, false)
            });
            Questions.Add(new Question
            {
                Concept = "Area of a circle", Marks = 2, Level = 1, Unit = "cm²", Ask = $"Calculate the area of a circle with a radius of {r2} cm. Use `pi = 3,14`.", Reply = Reply.Exact(N(P * r2 * r2)), Slips = { new Slip { Code = "circumference-for-area", Typed = () => N(2 * P * r2), Help = "That is the circumference. The area is measured in square centimetres." }, new Slip { Code = "pi-squared-too", Typed = () => N(P * r2 * P * r2), Help = "Only the radius is squared, and not `pi`." } }, Working = () => new[] { "`A = pi * r^2`", $"`A = 3,14 * {r2}^2 = 3,14 * {r2 * r2}`", $"`A = {N(P * r2 * r2)}` cm²" }, Show = See("The slices make a shape that is one radius high, and `pi * r` long.", 2, true)
            });
            Questions.Add(new Question
            {
                Concept = "Radius from the circumference", Marks = 2, Level = 2, Unit = "cm", Ask = $"The rim of a round table is {N(2 * P * r3)} cm long. Calculate the radius of the table. Use `pi = 3,14`.", Reply = Reply.Exact($"{r3}"), Slips = { new Slip { Code = "diameter-for-radius", Typed = () => $"{2 * r3}", Help = "That is the diameter. How long is the radius?" } }, Working = () => new[] { $"`2 * 3,14 * r = {N(2 * P * r3)}`", $"`r = {N(2 * P * r3)}/6,28 = {r3}`" }, Show = See("How many diameters fit along the rim?", 2, false)
            });
            Questions.Add(new Question
            {
                Concept = "Perimeter of a half circle", Marks = 3, Level = 3, Unit = "cm", Ask = $"A window has the shape of a half circle. Its straight side is {d4} cm long. Calculate the perimeter of the window. Use `pi = 3,14`.", Reply = Reply.Exact(N(P * d4 / 2 + d4)), Slips = { new Slip { Code = "straight-side-left-out", Typed = () => N(P * d4 / 2), Help = "That is only the curved part. The perimeter goes all the way around." }, new Slip { Code = "whole-circle", Typed = () => N(P * d4 + d4), Help = "The curved part is only HALF of a circumference." }, new Slip { Code = "area-for-circumference", Typed = () => N(P * d4 * d4 / 8), Help = "That is the area. The perimeter is a length." } }, Working = () => new[] { $"Curved part: `1/2 * 3,14 * {d4} = {N(P * d4 / 2)}`", $"Perimeter: `{N(P * d4 / 2)} + {d4} = {N(P * d4 / 2 + d4)}` cm" }
            });
            Questions.Add(new Question
            {
                Concept = "Area of a shape with a hole", Marks = 3, Level = 2, Unit = "cm²", Ask = $"Nandi cuts the largest possible circle from a square sheet of paper. The side of the square is {s5} cm. Calculate the area of the paper that is left over. Use `pi = 3,14`.", Reply = Reply.Exact(N(s5 * s5 - P * s5 * s5 / 4)), Slips = { new Slip { Code = "diameter-as-radius", Typed = () => N(Math.Abs(s5 * s5 - P * s5 * s5)), Help = "The side of the square is the DIAMETER of the circle." }, new Slip { Code = "circle-only", Typed = () => N(P * s5 * s5 / 4), Help = "That is the area of the circle. How much paper is left?" } }, Working = () => new[] { $"Square: `{s5}^2 = {s5 * s5}`. The radius of the circle is {s5 / 2}.", $"Circle: `3,14 * {s5 / 2}^2 = {N(P * s5 * s5 / 4)}`", $"Left over: `{s5 * s5} - {N(P * s5 * s5 / 4)} = {N(s5 * s5 - P * s5 * s5 / 4)}` cm²" }
            });
            Questions.Add(new Question
            {
                Concept = "Double the radius", Marks = 1, Level = 3, Ask = "The radius of a circle is doubled. What happens to its area?", Options = new[] { "It becomes 4 times as large", "It becomes twice as large", "It becomes `pi` times as large", "It becomes 8 times as large" }, Why = "`pi * (2r)^2 = pi * 4r^2 = 4 * pi * r^2`. Both the length and the height of the shape from the slices are doubled.",
                Slips = { new Slip { Option = 1, Code = "double-length-double-area", Help = "The circumference becomes twice as large. But `r` stands in the area formula as a square." }, new Slip { Option = 2, Code = "double-length-double-area", Help = "`pi` stays the same number. Put `2r` in the place of `r`." }, new Slip { Option = 3, Code = "area-as-volume", Help = "That is what happens to the volume of a cube. An area has only two directions." } }, Show = See("The slices make almost a rectangle. What happens to its length and to its height?", 3, true)
            });
        }
    }
}
