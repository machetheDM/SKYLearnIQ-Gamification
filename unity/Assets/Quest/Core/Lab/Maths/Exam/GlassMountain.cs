using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Two orders of a gift studio, with a list of formulae to choose from. The first is the largest cone in a glass ball with radius R: its height is 4R/3, and it always fills
    /// 8/27 of the ball. The second is a money box made of two shapes, a cylinder with half of a sphere on top. It takes up kπ cm³, so its surface is smallest where x³ = 3k/5, and there h = x.
    /// </summary>
    public class GlassMountain : MathsProblem
    {
        const string Glass = "BFE3F5", Grass = "4E8F4A", Clay = "D08A5B", Lid = "E3B04B", Floor = "8C5A3C", InkX = "B45309", InkH = "1D4ED8", InkR = "0F766E", InkV = "1D4ED8", InkS = "7C3AED", Here = "DC2626"; const double A = 1.5, Up = 0.22, Wide = 6.4, High = 4.2, Foot = 0.75;
        int ball, space; double size = 1, flat; string key = "", keyBall = "";                                  // ball: its radius in cm. space: how many times pi cm³ the money box takes up
        Fraction Two => new Fraction(2 * ball, 3); Fraction Best => new Fraction(4 * ball, 3); double Tallest => 4 * ball / 3.0; double Cube => 3 * space / 5.0; double Least => Math.Pow(Cube, 1 / 3.0);
        double Foot2(double x) => 2 * ball * x - x * x; double V(double x) => Math.PI / 3 * Foot2(x) * x; double Tall(double x) => space / (x * x) - 2 * x / 3; double S(double x) => Math.PI * (5 * x * x / 3 + 2 * space / x);
        string TextV => Sum((Two, "pi x^2"), (new Fraction(-1, 3), "pi x^3")); string TextS => $"5/3 pi x^2 + ({2 * space}pi)/x";

        LabChoice job, view; LabSlider x, w; Question tall, least; Shape glass, stand, hill, snow, axis, foot, radius, middle, mark, side, dome, disc, slot, seam; Sign nameX, nameR, nameBall, nameM, nameGap, nameW, nameH, nameA, nameB, nameC; Plane pv, ps; Curve cv, cs; Outline tv, ts; Spot sv, ss;
        bool open, gap, areas;

        public override string Id => "exam-calculus-cone-and-sphere";
        public override string Title => "A mountain in a glass ball";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Choose the right formula for a cone and a sphere. Then find the largest cone in a ball, and the smallest surface of a shape that is made of two shapes.";
        public override string[] Problem => new[]
        {
            "Palesa makes gifts in a studio in Clarens, near the Maluti Mountains. This week there are two orders.",
            $"ORDER 1 is a glass ball with a mountain inside it. The ball is a sphere with centre M and a radius of {ball} cm. The mountain is a cone. Its top touches the glass, and so does the whole edge of its base. The mountain is `x` cm high, with `x > {ball}`, and the radius of its base is `r` cm.",
            $"ORDER 2 is a closed clay money box. It is made of two shapes: a cylinder with a flat bottom, and half of a sphere on top. Both have a radius of `x` cm, and the cylinder is `h` cm high. The whole money box takes up `{space}pi` cm³. Palesa paints all of its outside, also the bottom.",
            "Choose from these formulae. You don't need all of them. `s` is the slant height of a cone.",
            "`V = pi r^2 h`; `V = 1/3 pi r^2 h`; `V = 4/3 pi r^3`; `S = 2pi r^2 + 2pi r h`; `S = pi r^2 + pi r s`; `S = 4pi r^2`"
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 10", "NSC November 2020 P1, question 9" };
        public override string Model => "The glass and the clay are drawn without their thickness. The slot for the coins is so small that we leave it out of the area.";

        void Choose() { ball = Random.Next(5, 13); do space = 10 * Random.Next(12, 91); while (Math.Abs(Least * 100 - Math.Floor(Least * 100) - 0.5) < 0.05); }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusWorkshop"; stand = Scene.Shape("7A4A2B").Spin(new[] { (0.0, 0.0), (0.86, 0.0), (0.86, 0.0), (0.9, 0.1), (0.66, 0.36), (0.66, 0.36), (0.5, 0.3) }, 36); hill = Scene.Shape(Grass); snow = Scene.Shape("F8FAFC"); axis = Scene.Shape(InkX, 1, true); foot = Scene.Shape(InkR, 1, true); radius = Scene.Shape(Here, 1, true); middle = Scene.Shape("0F172A", 1, true).Ball(0.055, 12); mark = Scene.Shape(InkX, 1, true);
            side = Scene.Shape(Clay); dome = Scene.Shape(Lid); disc = Scene.Shape(Floor); slot = Scene.Shape("1E293B"); seam = Scene.Shape("5B3A24", 1, true); glass = Scene.Shape(Glass, 0.24).Ball(A, 40);
            Sign Name(string text, string ink) { var s = Scene.Label(text, 0, 0, 0, 0.2, ink); s.Pixels = 16; return s; }
            nameX = Name("`x`", InkX); nameR = Name("`r`", InkR); nameBall = Name($"`{ball}`", Here); nameM = Name("M", "0F172A"); nameGap = Name($"`x - {ball}`", InkX); nameW = Name("`x`", InkX); nameH = Name("`h`", InkH); nameA = Name("`2pi x h`", "0F172A"); nameB = Name("`2pi x^2`", "0F172A"); nameC = Name("`pi x^2`", "0F172A");
            double end = 2.12 * ball, top = 1.2 * V(Tallest); pv = Board(end, top, "`V`"); cv = pv.Curve(InkV, u => u <= 2 * ball ? V(u) : double.NaN); tv = pv.Line(Here); sv = pv.Spot(Here, 0, 0);
            end = 1.9 * Least; top = 2 * S(Least); ps = Board(end, top, "`S`"); cs = ps.Curve(InkS, u => u > 0.05 ? S(u) : double.NaN); ts = ps.Line(Here); ss = ps.Spot(Here, 0, 0); cv.Pixels = cs.Pixels = 4;

            job = Choice("job", "Which order?", new[] { "The glass ball", "The money box" }, () => { view.Index = 0; open = gap = areas = false; Message = job.Index == 0 ? "Every mountain here touches the glass. Change its height." : "Every money box here takes up the same space. Change its radius."; });
            x = Slider("x", "Height of the mountain, `x`", ball + 0.5, 2 * ball - 0.5, 0.1, ball + 0.5, "cm", () => gap = false); w = Slider("w", "Radius of the money box, `x`", Math.Round(0.65 * Least, 1), Math.Round(1.3 * Least, 1), 0.1, Math.Round(0.7 * Least, 1), "cm"); x.Visible = () => job.Index == 0; w.Visible = () => job.Index == 1;
            Button("open", "", () => { open = !open; gap = areas = false; view.Index = 0; }, true).Text = () => job.Index == 0 ? open ? "Cover the mountain" : "Look inside the mountain" : open ? "Put it together" : "Take it apart";
            view = Choice("view", "Look at", new[] { "The gift", "The graph" }); view.Visible = () => (job.Index == 0 ? tall : least).Closed; Ask();
            Formula = () => job.Index == 0 ? tall.Closed ? $"`V(x) = {TextV}`" : $"`x = {Text.Num(x.Value, 1)}` cm, `r = {Text.Num(Math.Sqrt(Foot2(x.Value)), 1)}` cm" : least.Closed ? $"`S(x) = {TextS}`" : $"`V = {space}pi` cm³";
            Read("`h`", () => job.Index == 0 ? "–" : $"{Text.Num(Tall(w.Value), 1)} cm"); Read("Volume of the mountain", () => job.Index == 1 ? "–" : tall.Closed ? $"{Text.Num(V(x.Value), 1)} cm³" : "?"); Read("Area to paint", () => job.Index == 0 ? "–" : least.Closed ? $"{Text.Num(S(w.Value), 1)} cm²" : "?");
            Message = "Change the height of the mountain. Its top and the edge of its base always touch the glass.";
        }
        Plane Board(double end, double top, string name) => new Plane(Scene, 0, end, 0, top, Wide / end, High / top, new V3(-1.4, Foot, 0)) { NameY = name, TextY = _ => "" };

        // ---- the gifts stand on the workbench in front of the learner or, smaller, beside a graph

        protected override void Pose(double dt)
        {
            bool graph = view.Index == 1 && view.Visible(), first = job.Index == 0; if (graph) open = false; bool apart = open && !first; flat = dt == 0 ? apart ? 1 : 0 : Ease(flat, apart ? 1 : 0, 4, dt); if (flat > 0.997) flat = 1; if (flat < 0.003) flat = 0;
            pv.Frame(graph && first); cv.Visible = tv.Visible = sv.Visible = graph && first; ps.Frame(graph && !first); cs.Visible = ts.Visible = ss.Visible = graph && !first;
            size = graph ? 0.62 : 1; var move = graph ? new V3(-3.4, 0, -0.4) : V3.Zero; foreach (var s in new[] { glass, stand, hill, snow, axis, foot, radius, middle, mark, side, dome, disc, slot, seam }) { s.At = move; s.Scale = V3.One * size; }
            foreach (var s in new[] { glass, stand, hill, snow }) s.Visible = first; foreach (var s in new[] { side, dome, disc, slot, seam }) s.Visible = !first; bool inside = first && open; foreach (var s in new[] { axis, foot, radius, middle }) s.Visible = inside; mark.Visible = first && !graph;
            nameX.Visible = first && !graph; nameR.Visible = nameBall.Visible = nameM.Visible = inside; nameGap.Visible = inside && gap; nameW.Visible = nameH.Visible = !first && !graph; nameA.Visible = nameB.Visible = nameC.Visible = flat > 0.9 && areas; double wide, high;
            if (first) Ball(out wide, out high); else Box(out wide, out high);
            if (graph)
            {
                double at = first ? x.Value : w.Value, y = first ? V(at) : S(at), m = first ? Math.PI * (4 * ball * at / 3 - at * at) : Math.PI * (10 * at / 3 - 2 * space / (at * at)); var p = first ? pv : ps; (first ? sv : ss).To(at, y);
                double far = 1.3 / Math.Sqrt(p.UnitX * p.UnitX + m * m * p.UnitY * p.UnitY); (first ? tv : ts).To((at - far, y - m * far), (at + far, y + m * far)); Scene.Fit(-4.9, Wide - 1.4, 0, Foot + High, 64, 62, 14); return;
            }
            // The camera stands just far enough away for the gift to fit between the readings and the formula.
            double yaw = first ? 0 : 16 * (1 - flat), pitch = first ? 7 : 14 + 8 * flat, unit = 1.12 * Math.Max(wide / Math.Max(60, Scene.ScreenWide - 60), high / Math.Max(60, Scene.ScreenHigh - 160)); Scene.LowPitch = 2; Scene.HighPitch = 80;
            Scene.Look(0, (first ? Up + A : high / 2 - 0.9 * flat) + 5 * unit, 0, unit * Scene.ScreenHigh / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * Scene.ScreenHigh / Scene.ScreenWide), yaw, pitch);
        }

        void Ball(out double wide, out double high)
        {
            double k = A / ball, top = Up + 2 * A, tip = top - x.Value * k, r = Math.Sqrt(Foot2(x.Value)) * k, mid = Up + A; glass.At += new V3(0, mid * size, 0); middle.At += new V3(0, mid * size, 0); hill.Alpha = snow.Alpha = open ? 0.35 : 1; string now = $"{x.Value}";
            if (now != keyBall)
            {
                keyBall = now; double cap = 0.3, y1 = top - cap * (top - tip); hill.Spin(new[] { (0.0, tip), (r, tip), (r, tip), (cap * r, y1) }, 48); snow.Spin(new[] { (cap * r, y1), (0.0, top) }, 48);
                axis.Tube(new[] { new V3(0, tip, 0), new V3(0, top, 0) }, 0.018); foot.Tube(new[] { new V3(0, tip, 0), new V3(r, tip, 0) }, 0.022); radius.Tube(new[] { new V3(0, mid, 0), new V3(r, tip, 0) }, 0.022);
                double left = -A - 0.3; mark.Tubes(new IList<V3>[] { new[] { new V3(left, tip, 0), new V3(left, top, 0) }, new[] { new V3(left - 0.1, tip, 0), new V3(left + 0.1, tip, 0) }, new[] { new V3(left - 0.1, top, 0), new V3(left + 0.1, top, 0) } }, 0.018);
            }
            nameX.At = new V3(-A - 0.3, (top + tip) / 2, -0.05); nameR.At = new V3(r / 2, tip - 0.17, -0.05); nameBall.At = new V3(r / 2 + 0.16, (mid + tip) / 2 + 0.1, -0.05); nameM.At = new V3(-0.2, mid + 0.12, -0.05); nameGap.At = new V3(-0.42, (mid + tip) / 2 - 0.04, -0.05); wide = 2 * A + 1.2; high = top + 0.1;
        }

        /// <summary>The side of the money box rolls open into a rectangle, the half sphere goes up, and the bottom lies in front.</summary>
        void Box(out double wide, out double high)
        {
            double k = 1 / Least, r = w.Value * k, h = Tall(w.Value) * k, bend = (1 - flat) / r, rise = h + 0.45 * flat, front = -(2 * r + 0.3) * flat, low = 0.02; string now = $"{w.Value} {flat:0.000}";
            V3 P(double u, double v) { double s = u * Math.PI * r; return bend < 1e-6 ? new V3(s, low + v * h, -r) : new V3(Math.Sin(s * bend) / bend, low + v * h, -r + (1 - Math.Cos(s * bend)) / bend); }
            if (now != key)
            {
                key = now; side.Sheet(64, 1, (u, v) => P(2 * u - 1, v)); dome.Spin(Enumerable.Range(0, 17).Select(i => { double a = Math.PI * i / 32; return (r * Math.Cos(a), low + rise + r * Math.Sin(a)); }).ToList(), 48); disc.Ring(0, r, 48); double up = low + rise + r;
                slot.Boxes(new[] { (new V3(-0.24, up - 0.05, -0.03), new V3(0.24, up + 0.012, 0.03)) }); V3[] Round(double y, double z) => Enumerable.Range(0, 49).Select(i => new V3(r * Math.Cos(Math.PI * i / 24), y, z + r * Math.Sin(Math.PI * i / 24))).ToArray(); V3[] Edge(double v) => Enumerable.Range(0, 49).Select(i => P(i / 24.0 - 1, v)).ToArray();
                seam.Tubes(new IList<V3>[] { Edge(0), Edge(1), new[] { P(-1, 0), P(-1, 1) }, new[] { P(1, 0), P(1, 1) }, Round(low + rise, 0), Round(low, front) }, 0.014, 6);
            }
            disc.At += new V3(0, low, front) * size; nameW.At = flat > 0.5 ? new V3(r / 2, low + 0.1, front) : new V3(r / 2, low + 0.1, -r - 0.1); nameH.At = P(-0.5 - 0.42 * flat, 0.5) + new V3(-0.12, 0, -0.1);
            nameA.At = P(0, 0.5) + new V3(0.6 * flat, 0, -0.1); nameB.At = new V3(0, low + rise + r / 2, -r); nameC.At = new V3(-r / 2, low + 0.1, front - 0.2 * r); wide = 2 * r + 1 + (2 * Math.PI * r - 2 * r) * flat; high = low + rise + r + 0.15 + 1.3 * flat;
        }

        Action Look(int which, double at, string say, bool inside = false, bool graph = false, bool names = false) => () =>
        { job.Index = which; if (which == 0) x.Value = graph ? at : Math.Round(at, 1); else w.Value = graph ? at : Math.Round(at, 1); open = inside; view.Index = graph ? 1 : 0; gap = names && which == 0; areas = names && which == 1; Message = say; };

        void Ask()
        {
            string[] first = { "job", "x", "open" }, second = { "job", "w", "open" }; int cube = ball * ball * ball; var whole = new Fraction(4 * cube, 3);
            Questions.Add(new Question
            {
                Number = "1.1.1", Concept = "Choose the formula for a solid", Marks = 1, Level = 1, Uses = first, Ask = "Which formula in the list gives the volume of the mountain?", Options = new[] { "`V = 1/3 pi r^2 h`", "`V = pi r^2 h`", "`V = 4/3 pi r^3`", "`S = pi r^2 + pi r s`" },
                Slips = { new Slip { Option = 1, Code = "cylinder-for-cone", Help = "That is the volume of a cylinder. A cone with the same base and height is smaller." }, new Slip { Option = 2, Code = "sphere-for-cone", Help = "That is the volume of a sphere. The mountain is a cone." }, new Slip { Option = 3, Code = "area-for-volume", Help = "That is the surface area of a cone. The question asks for a volume." } },
                Why = "A cone fills one third of a cylinder with the same base and the same height.",
                Show = Look(0, 1.5 * ball, "What is the shape of the mountain? Which formulae in the list give a volume, and which give an area?"), Prove = Look(0, 1.5 * ball, "The mountain is a cone: it has a round base and one point at the top. Its height is `x`, so here `h = x`.", true)
            });
            Questions.Add(new Question
            {
                Number = "1.1.2", Concept = "The volume of a sphere", Marks = 2, Level = 1, Unit = "cm³", Uses = first, Ask = "Calculate the volume of the glass ball. Leave your answer in terms of `pi`.", Reply = Reply.Exact(whole.IsWhole ? $"{whole}pi" : $"({4 * cube}pi)/3"),
                Slips =
                {
                    new Slip { Code = "area-for-volume", Typed = () => $"{4 * ball * ball}pi", Help = "That is the surface area of the ball, in cm². Which formula gives the volume?" }, new Slip { Code = "cube-as-times-three", Typed = () => $"{4 * ball}pi", Help = $"`{ball}^3` means `{ball} * {ball} * {ball}`." },
                    new Slip { Code = "cone-for-sphere", Typed = () => $"{new Fraction(cube, 3)}*pi", Help = "Look at the number in front of `pi`. The ball is a sphere, not a cone." }, new Slip { Code = "diameter", Typed = () => $"{8 * whole}*pi", Help = $"{ball} cm is the radius already. Don't double it." }
                },
                Working = () => new[] { $"`V = 4/3 pi r^3 = 4/3 pi({ball})^3`", $"`V = {(whole.IsWhole ? $"{whole}pi" : $"({4 * cube}pi)/3")}` cm³" },
                Show = Look(0, 1.5 * ball, "The ball is a sphere. Look at the list: which formulae belong to a sphere, and which one of them gives a volume?"), Prove = Look(0, 1.5 * ball, $"The radius of the ball is {ball} cm, from M to the glass.", true)
            });
            Questions.Add(new Question
            {
                Number = "1.1.3", Concept = "The volume of a cone in a sphere", Marks = 3, Level = 3, Uses = first, Ask = $"Show that the volume of the mountain, in cm³, is given by `V(x) = {TextV}`. Tap the lines in the right order. Two of them do not belong.",
                Steps = new Steps
                {
                    Lines = new[] { $"M is `x - {ball}` above the base: `r^2 + (x - {ball})^2 = {ball}^2`", $"`r^2 = {2 * ball}x - x^2`", $"`V = 1/3 pi r^2 x = 1/3 pi({2 * ball}x - x^2)x`", $"`V(x) = {TextV}`" },
                    Extra = new[] { $"M is `x` above the base: `r^2 + x^2 = {ball}^2`", $"`V = pi r^2 x = pi({2 * ball}x - x^2)x`" }
                },
                Why = "The theorem of Pythagoras gives `r^2` in terms of `x`. Then `V` has only one variable.",
                Working = () => new[] { $"From M to the top of the mountain is {ball} cm, so from M down to the base is `x - {ball}`. Pythagoras: `r^2 + (x - {ball})^2 = {ball}^2`", $"`r^2 = {ball * ball} - (x^2 - {2 * ball}x + {ball * ball}) = {2 * ball}x - x^2`", $"`V = 1/3 pi r^2 x = 1/3 pi({2 * ball}x - x^2)x = {TextV}`" },
                Show = Look(0, 1.6 * ball, $"Look at the triangle inside the mountain, with a right angle at the base. Its longest side is a radius of the ball, {ball} cm. How far is M above the base?", true), Prove = Look(0, 1.6 * ball, $"From M to the top is {ball} cm, and the whole height is `x`. So the upright side of the triangle is `x - {ball}`.", true, false, true)
            });
            Questions.Add(tall = new Question
            {
                Number = "1.1.4", Concept = "The value of x for the largest volume", Marks = 3, Level = 2, Unit = "cm", Uses = first, Ask = $"The volume of the mountain is `V(x) = {TextV}`. Calculate the height `x` of the mountain with the largest volume. Give a fraction, or round your answer to TWO decimal places.", Reply = Reply.Exact(Best, rounded: 2),
                Slips =
                {
                    new Slip { Code = "volume-is-zero", Typed = () => $"{2 * ball}", Help = "There the VOLUME is 0, because the base of the mountain has no size. Which equation gives a largest volume?" }, new Slip { Code = "zero-root", Typed = () => "0", Help = "A mountain with a height of 0 cm has no volume. Look at the other answer of your equation." },
                    new Slip { Code = "power-not-multiplied", Typed = () => $"{Two}", Help = $"Check the derivative of `{Sum((Two, "pi x^2"))}`. The power 2 comes to the front." }, new Slip { Code = "distance-from-centre", Typed = () => $"{new Fraction(ball, 3)}", Help = "That is how far the base is below M. The question asks for the height `x`." }
                },
                Working = () => new[] { $"`V'(x) = {Sum((2 * Two, "pi x"), (-1, "pi x^2"))}`", $"`{Sum((2 * Two, "pi x"), (-1, "pi x^2"))} = 0`, so `pi x({Best} - x) = 0`", $"`x = 0` or `x = {Best}`. `x > {ball}`, so `x = {Best}`" + (Best.IsWhole ? " cm" : $", which is about {Fixed(Tallest, 2)} cm") },
                Show = Look(0, 1.9 * ball, "This mountain is high and very thin. A low mountain has a wide base. The largest one lies between them. How steep is the graph of `V` where the volume is largest?"), Prove = Look(0, Tallest, "At this value of `x` the tangent to the graph of `V` is level. Move the slider: every other mountain is smaller.", false, true)
            });
            Questions.Add(new Question
            {
                Number = "1.1.5", Concept = "The part of a sphere that the largest cone fills", Marks = 2, Level = 4, Uses = first, Ask = "Palesa also makes glass balls of other sizes. In each one, the mountain has the largest possible volume. Which fraction of the volume of a ball with radius `R` does its mountain fill?", Reply = Reply.Exact("8/27", rounded: 2),
                Follow = () => tall.Missed && tall.TypedValue > 0 && tall.TypedValue < 2 * ball ? Reply.Exact(Neat(V(tall.TypedValue) / (4 * Math.PI * cube / 3)), rounded: 2) : null,
                Slips =
                {
                    new Slip { Code = "base-through-centre", Typed = () => "1/4", Help = "That is a mountain with its base through M. Is it the largest one?" }, new Slip { Code = "radius-of-base", Typed = () => "1/3", Help = "The radius of the base is smaller than the radius of the ball. Calculate `r^2` first." },
                    new Slip { Code = "ratio-upside-down", Typed = () => "27/8", Help = "The mountain is smaller than the ball, so the fraction is less than 1." }, new Slip { Code = "the-empty-part", Typed = () => "19/27", Help = "That is the part of the ball around the mountain." }
                },
                Working = () => new[] { "The same work with `R` gives `x = 4/3 R`, and `r^2 = 2Rx - x^2 = 8/9 R^2`. So `V = 1/3 pi * 8/9 R^2 * 4/3 R = 32/81 pi R^3`", "`(32/81 pi R^3)/(4/3 pi R^3) = 8/27`, for every value of `R`" },
                Show = Look(0, Tallest, "This is the largest mountain. A larger ball with its largest mountain looks the same, only larger. Write the height and `r^2` in terms of `R`."), Prove = Look(0, Tallest, $"Here the mountain is {Text.Num(V(Tallest), 1)} cm³ and the ball is {Text.Num(4 * Math.PI * cube / 3, 1)} cm³. All the lengths grow together with `R`, so the fraction stays the same.", true)
            });
            Questions.Add(new Question
            {
                Number = "1.2.1", Concept = "The area of half a sphere", Marks = 2, Level = 1, Uses = second, Ask = "Look at the round top of the money box. It is half of a sphere with radius `x`. Write down its area, on the outside only, in terms of `x`.", Reply = Reply.Expression("2pi x^2"),
                Slips =
                {
                    new Slip { Code = "whole-sphere", Typed = () => "4pi x^2", Help = "That is the area of a whole sphere. The top is only half of one." }, new Slip { Code = "circle-inside", Typed = () => "3pi x^2", Help = "You added the flat circle between the two shapes. It is inside the money box, and nobody can paint it." },
                    new Slip { Code = "volume-for-area", Typed = () => "2/3 pi x^3", Help = "That is the volume of half a sphere. The question asks for an area." }
                },
                Working = () => new[] { "Area of a sphere: `S = 4pi r^2 = 4pi x^2`", "Half of it: `1/2 * 4pi x^2 = 2pi x^2`" },
                Show = Look(1, 0.9 * Least, "Which formula in the list gives the area of a whole sphere?", true), Prove = Look(1, 0.9 * Least, "The top is half of a sphere, `2pi x^2`. That is as much as two circles with radius `x`.", true, false, true)
            });
            Questions.Add(new Question
            {
                Number = "1.2.2", Concept = "The surface of a shape made of two shapes", Marks = 4, Level = 3, Uses = second, Ask = $"Show that the area that Palesa paints, in cm², is given by `S(x) = {TextS}`. Tap the lines in the right order. Two of them do not belong.",
                Steps = new Steps
                {
                    Lines = new[] { $"Volume: `pi x^2 h + 2/3 pi x^3 = {space}pi`", $"`h = {space}/x^2 - 2/3 x`", $"`S = pi x^2 + 2pi x h + 2pi x^2 = 3pi x^2 + 2pi x({space}/x^2 - 2/3 x)`", $"`S(x) = {TextS}`" },
                    Extra = new[] { $"Volume: `pi x^2 h + 4/3 pi x^3 = {space}pi`", $"`S = 2pi x^2 + 2pi x h + 2pi x^2 = 4pi x^2 + 2pi x({space}/x^2 - 2/3 x)`" }
                },
                Why = "The fixed volume gives `h` in terms of `x`. The circle between the cylinder and the half sphere is inside, so it does not count.",
                Working = () => new[] { $"Cylinder and half a sphere: `pi x^2 h + 2/3 pi x^3 = {space}pi`", $"`h = {space}/x^2 - 2/3 x`", $"Bottom, side and top: `S = pi x^2 + 2pi x h + 2pi x^2 = 3pi x^2 + 2pi x({space}/x^2 - 2/3 x)`", $"`S(x) = 3pi x^2 - 4/3 pi x^2 + ({2 * space}pi)/x = {TextS}`" },
                Show = Look(1, 0.9 * Least, "The money box is in pieces: the bottom, the side and the top. The side is a rectangle now. Which pieces does Palesa paint?", true), Prove = Look(1, 0.9 * Least, "One circle, one rectangle and half of a sphere. There is no circle under the round top, because nobody can see that place.", true, false, true)
            });
            Questions.Add(least = new Question
            {
                Number = "1.2.3", Concept = "The value of x for the smallest surface", Marks = 3, Level = 2, Unit = "cm", Uses = second, Ask = $"The area that Palesa paints is `S(x) = {TextS}`. Calculate the value of `x` for which this area is as small as possible. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Least, 2),
                Slips =
                {
                    new Slip { Code = "square-root", Typed = () => Fixed(Math.Sqrt(Cube), 2), Help = "Multiply every term by `x^2`. Which power of `x` do you get? So which root do you need?" }, new Slip { Code = "derivative-of-square", Typed = () => Fixed(Math.Pow(2 * Cube, 1 / 3.0), 2), Help = "What is the derivative of `5/3 pi x^2`?" },
                    new Slip { Code = "cube", Typed = () => Fixed(Cube, 2), Help = "That is `x^3`. One step is left." }
                },
                Working = () => new[] { $"`S'(x) = 10/3 pi x - ({2 * space}pi)/x^2`", $"`10/3 pi x - ({2 * space}pi)/x^2 = 0`, so `x^3 = {2 * space} * 3/10 = {Num(Cube)}`", $"`x = root(3 ; {Num(Cube)}) = {Fixed(Least, 2)}` cm" },
                Show = Look(1, 0.65 * Least, "This money box is thin and high, so its side is large. A wide one has a large bottom and a large top. The best one lies between them. What is `S'(x)` for that one?"), Prove = Look(1, Least, "The graph of `S` has its lowest point here, and the tangent is level. The reading shows that `h` and `x` are equal for this money box.", false, true)
            });
        }
    }
}
