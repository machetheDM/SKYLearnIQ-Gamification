using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Two jobs for a welder. A trough is half of a cylinder made from a fixed area of metal, kπ cm² with k = 3R², so its volume is largest where x = R and h = 2R. A closed
    /// tank with a floor of x by 2x holds a fixed volume, and the steel of its floor costs more than the rest. Both can be laid flat. A graph of the volume or the cost comes when x is found.
    /// </summary>
    public class TroughAndTank : MathsProblem
    {
        const string Steel = "9DB4C8", Strong = "F59E0B", Ends = "5FA8A0", InkX = "B45309", InkH = "1D4ED8", InkV = "1D4ED8", InkC = "7C3AED", Here = "DC2626"; const double Rim = 2, Wide = 6.4, High = 4.2, Foot = 0.75;
        int best, hold, floor, rest; double stand;                                                             // best: R in cm. hold: m³ in the tank. floor and rest: rand for 1 m². stand: its width in m
        int K => 3 * best * best; int C2 => 2 * (floor + rest); int C1 => 3 * rest * hold; double Cube => (double)C1 / (2 * C2); double Side => Math.Pow(Cube, 1 / 3.0);
        double Long(double x) => K / x - x; double V(double x) => Math.PI * (K * x - x * x * x) / 2000; double Tall(double x) => hold / (2 * x * x); double Cost(double x) => C2 * x * x + C1 / x;      // V in litres
        string TextV => $"{K / 2}pi x - 1/2 pi x^3"; string TextC => $"{C2}x^2 + {C1}/x"; string TextH => hold % 2 == 0 ? $"{hold / 2}/x^2" : $"{hold}/(2x^2)";

        LabChoice job, view; LabSlider x, w; Question proof, radius, litres, height, cost, least, narrow; Shape side, ends, seam, water, legs, block; Sign nameX, nameH, nameL, nameA, nameB; Plane pv, pc; Curve cv, cc; Outline tv, tc; Spot sv, sc; Outline shut;
        bool open, areas, blocked; double flat; string key = ""; V3 move, turn; double size = 1;

        public override string Id => "exam-calculus-water-tank";
        public override string Title => "Two jobs for a welder";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Write a volume or a cost in terms of one variable. Then use the derivative to find the largest volume and the lowest cost.";
        public override string[] Problem => new[]
        {
            "Kagiso welds steel for farmers near Vryburg in North West. This week there are two orders.",
            $"ORDER 1 is a water trough for cattle. It is half of a cylinder that lies on its side, and it is open at the top. The radius is `x` cm and the length is `h` cm. Kagiso uses exactly `{K}pi` cm² of sheet metal for the curved side and the two ends.",
            $"ORDER 2 is a CLOSED water tank. It is a rectangular box that must hold {hold} m³. The floor is `x` metres wide and `2x` metres long, and the tank is `h` metres high.",
            $"The strong steel for the floor of the tank costs R{floor} per m². The steel for the four sides and the lid costs R{rest} per m²."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 10", "NSC May/June 2024 P1, question 10", "NSC November 2023 P1, question 9", "NSC November 2020 P1, question 9" };
        public override string Model => "The metal is drawn without its thickness. Real sheets also need a little more metal where the edges are welded.";
        public override string[] DataSheet => new[] { "Circle: area `pi r^2`, circumference `2pi r`", "Volume of a prism or a cylinder: area of the base `*` height", "`1` litre `= 1 000` cm³" };

        void Choose()
        {
            best = 20 + 2 * Random.Next(1, 11);
            do { hold = Random.Next(6, 21); rest = 20 * Random.Next(10, 21); floor = rest + 20 * Random.Next(3, 13); }
            while (Side < 1.1 || Side > 2.1 || Tall(Side) < 1.2 * Side || Math.Abs(Side * 10 - Math.Round(Side * 10)) < 0.05);
            stand = Math.Round(Side - 0.3, 1);
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusFarm"; side = Scene.Shape(Steel); ends = Scene.Shape(Ends); water = Scene.Shape("3B9BD4", 0.85, true); legs = Scene.Shape("64707A"); block = Scene.Shape("B8B2A7"); seam = Scene.Shape("334155", 1, true);
            nameX = Scene.Label("`x`", 0, 0, 0, 0.2, InkX); nameH = Scene.Label("`h`", 0, 0, 0, 0.2, InkH); nameL = Scene.Label("`2x`", 0, 0, 0, 0.2, InkX); nameA = Scene.Label("", 0, 0, 0); nameB = Scene.Label("", 0, 0, 0); foreach (var s in new[] { nameX, nameH, nameL, nameA, nameB }) s.Pixels = 16;
            double end = 1.12 * Math.Sqrt(K), top = 1.2 * V(best); pv = Board(end, top, "`V`"); cv = pv.Curve(InkV, u => u <= Math.Sqrt(K) ? V(u) : double.NaN); tv = pv.Line(Here); sv = pv.Spot(Here, 0, 0);
            end = 2.1 * Side; top = 2 * Cost(Side); pc = Board(end, top, "`C`"); shut = pc.Polygon("94A3B8", "94A3B8", (stand, 0), (end, 0), (end, top), (stand, top)); shut.Pixels = 1; cc = pc.Curve(InkC, u => u > 0.05 ? Cost(u) : double.NaN); tc = pc.Line(Here); sc = pc.Spot(Here, 0, 0); cv.Pixels = cc.Pixels = 4;

            job = Choice("job", "Which order?", new[] { "The trough", "The tank" }, () => { view.Index = 0; open = areas = blocked = false; Message = job.Index == 0 ? "Every trough here needs the same area of metal. Change its radius." : "Every tank here holds the same volume. Change its width."; });
            x = Slider("x", "Radius of the trough, `x`", Math.Ceiling(0.6 * best), Math.Floor(1.6 * best), 1, Math.Round(0.7 * best), "cm"); w = Slider("w", "Width of the tank, `x`", Math.Round(0.6 * Side, 1), Math.Round(1.5 * Side, 1), 0.05, Math.Round(0.6 * Side, 1), "m"); x.Visible = () => job.Index == 0; w.Visible = () => job.Index == 1;
            Button("open", "", () => { open = !open; areas = false; view.Index = 0; }, true).Text = () => open ? "Weld it together" : "Lay the metal flat"; view = Choice("view", "Look at", new[] { "The metal", "The graph" }); view.Visible = () => (job.Index == 0 ? radius : least).Closed; Ask();
            Formula = () => job.Index == 0 ? proof.Closed ? $"`V(x) = {TextV}`" : "`V = 1/2 pi x^2 h`" : cost.Closed ? $"`C(x) = {TextC}`" : $"`2x * x * h = {hold}`";
            Read("`h`", () => job.Index == 0 ? $"{Text.Num(Long(x.Value), 1)} cm" : $"{Text.Num(Tall(w.Value), 2)} m"); Read("Volume of the trough", () => job.Index == 1 ? "–" : radius.Closed && litres.Closed ? $"{Text.Num(V(x.Value), 1)} litres" : "?"); Read("Cost of the tank", () => job.Index == 0 ? "–" : least.Closed ? "R" + Text.Num(Math.Round(Cost(w.Value))) : "?");
            Message = "Change the radius. The trough gets shorter when it gets wider, because the area of the metal stays the same.";
        }
        Plane Board(double end, double top, string name) => new Plane(Scene, 0, end, 0, top, Wide / end, High / top, new V3(-1.4, Foot, 0)) { NameY = name, TextY = _ => "" };

        // ---- the metal. Everything is built around the origin, and stands in front of the learner or, smaller, beside a graph.

        protected override void Pose(double dt)
        {
            bool graph = view.Index == 1 && view.Visible(), first = job.Index == 0; if (graph) open = false; flat = dt == 0 ? open ? 1 : 0 : Ease(flat, open ? 1 : 0, 4, dt); if (flat > 0.997) flat = 1; if (flat < 0.003) flat = 0;
            pv.Frame(graph && first); cv.Visible = tv.Visible = sv.Visible = graph && first; pc.Frame(graph && !first); cc.Visible = tc.Visible = sc.Visible = graph && !first; shut.Visible = graph && !first && blocked;
            size = graph ? first ? 0.75 : 0.95 : 1; turn = graph ? new V3(0, 32, 0) : V3.Zero; move = graph ? new V3(-3.7, 0.25, -0.4) : V3.Zero; foreach (var s in new[] { side, ends, seam, water, legs, block }) { s.At = move; s.Turn = turn; s.Scale = V3.One * size; }
            water.Visible = legs.Visible = first && flat < 0.02; block.Visible = !first && blocked && flat < 0.02; double long_, tall, deep;
            if (first) Trough(out long_, out tall, out deep); else Tank(out long_, out tall, out deep);
            nameA.Visible = nameB.Visible = flat > 0.9 && areas; nameL.Visible = !first && !graph; nameX.Visible = nameH.Visible = !graph;
            if (graph)
            {
                double at = first ? x.Value : w.Value, y = first ? V(at) : Cost(at), m = first ? Math.PI * (K - 3 * at * at) / 2000 : 2 * C2 * at - C1 / (at * at); var p = first ? pv : pc; (first ? sv : sc).To(at, y);
                double far = 1.3 / Math.Sqrt(p.UnitX * p.UnitX + m * m * p.UnitY * p.UnitY); (first ? tv : tc).To((at - far, y - m * far), (at + far, y + m * far)); Scene.Fit(-5.6, Wide - 1.4, 0.1, Foot + High, 64, 62, 14); return;
            }
            // The camera stands just far enough away for the object to fit between the readings and the formula.
            double yaw = 30 * (1 - flat), pitch = 22 + 38 * flat, sy = Math.Sin(yaw * Math.PI / 180), cy = Math.Cos(yaw * Math.PI / 180), sp = Math.Sin(pitch * Math.PI / 180), cp = Math.Cos(pitch * Math.PI / 180), over = long_ * cy + deep * sy, up = tall * cp + (long_ * sy + deep * cy) * sp;
            double unit = 1.14 * Math.Max(over / Math.Max(60, Scene.ScreenWide - 60), up / Math.Max(60, Scene.ScreenHigh - 160)); Scene.LowPitch = 2; Scene.HighPitch = 80; Scene.Look(0, tall / 2 + 5 * unit, first ? 0 : 0.08 * deep * flat, unit * Scene.ScreenHigh / 2 / Math.Tan(16 * Math.PI / 180) / Math.Max(1, 1.25 * Scene.ScreenHigh / Scene.ScreenWide), yaw, pitch);
        }

        void Trough(out double long_, out double tall, out double deep)
        {
            double scale = 0.85 / best, r = x.Value * scale, h = Long(x.Value) * scale, low = (Rim - r) * (1 - flat) + 0.3 * flat, bend = (1 - flat) / r, lean = flat * Math.PI / 2; string now = $"trough {x.Value} {flat:0.000}";
            V3 P(double u, double s) => bend < 1e-6 ? new V3(u * h / 2, low, s) : new V3(u * h / 2, low + (1 - Math.Cos(s * bend)) / bend, Math.Sin(s * bend) / bend);
            V3 End(int k, double far, double z) => new V3(k * (h / 2 + far * Math.Sin(lean)), low + far * Math.Cos(lean), z);
            if (now != key)
            {
                key = now; double half = Math.PI * r / 2; side.Sheet(1, 48, (u, v) => P(2 * u - 1, (2 * v - 1) * half)); var at = new List<V3>(); var tri = new List<int>(); var lines = new List<IList<V3>>();
                foreach (int k in new[] { -1, 1 })
                {
                    var arc = Enumerable.Range(0, 41).Select(i => { double a = Math.PI * i / 40; return End(k, r - r * Math.Sin(a), r * Math.Cos(a)); }).ToList(); int n = at.Count; at.Add(End(k, r, 0)); at.AddRange(arc); for (int i = 1; i <= 40; i++) tri.AddRange(new[] { n, n + i, n + i + 1 });
                    lines.Add(arc.Append(arc[0]).ToList()); lines.Add(Enumerable.Range(0, 41).Select(i => P(k, (i / 20.0 - 1) * half)).ToList()); lines.Add(new[] { P(-1, k * half), P(1, k * half) });
                }
                ends.Set(at, tri); seam.Tubes(lines, 0.022, 6); double level = Rim - 0.07 * r, z1 = r * Math.Sqrt(1 - 0.07 * 0.07) - 0.01; water.Set(new[] { new V3(-h / 2, level, -z1), new V3(-h / 2, level, z1), new V3(h / 2, level, z1), new V3(h / 2, level, -z1) }, new[] { 0, 1, 2, 0, 2, 3 });
                var bars = new List<(V3, V3)>(); foreach (int k in new[] { -1, 1 }) { double u = k * (h / 2 + 0.05); foreach (int q in new[] { -1, 1 }) bars.Add((new V3(u - 0.05, 0, q * (r + 0.05) - 0.05), new V3(u + 0.05, Rim + 0.05, q * (r + 0.05) + 0.05))); bars.Add((new V3(u - 0.04, Rim - r - 0.16, -r), new V3(u + 0.04, Rim - r - 0.06, r))); }
                legs.Boxes(bars);
            }
            ends.Colour = Ends; side.Alpha = 1; long_ = h + 2 * r * flat; tall = flat > 0.5 ? 0.3 : Rim; deep = 2 * r + (Math.PI - 2) * r * flat;
            nameX.Text = "`x`"; nameX.At = flat > 0.5 ? End(-1, r / 2, 0) + new V3(-0.05, 0.1, 0) : new V3(-h / 2, Rim + 0.12, -r / 2); nameH.At = flat > 0.5 ? P(0, -Math.PI * r / 2) + new V3(0, 0.1, -0.2) : new V3(0, Rim + 0.16, r);
            nameA.Text = "`pi x`"; nameA.At = P(0.8, 0) + new V3(0, 0.1, 0); nameB.Text = "half of `pi x^2`"; nameB.At = End(1, 0.6 * r, 1.25 * r) + new V3(0, 0.1, 0); nameA.Colour = nameB.Colour = "0F172A";
        }

        /// <summary>The box, or its net: the four sides fold down from the floor, and the lid stays on the side at the back.</summary>
        void Tank(out double long_, out double tall, out double deep)
        {
            double scale = 0.78 / Side, a = w.Value * scale, l = 2 * a, h = Tall(w.Value) * scale, lift = blocked && flat < 0.02 ? 0.55 : 0.25, lean = flat * Math.PI / 2; string now = $"tank {w.Value} {flat:0.000} {blocked}"; double back = stand * scale;
            V3 B(double u, double far) => new V3(u, lift, a / 2) + new V3(0, far * Math.Cos(lean), far * Math.Sin(lean)); V3 F(double u, double far) => new V3(u, lift + far * Math.Cos(lean), -a / 2 - far * Math.Sin(lean)); V3 S(int k, double z, double far) => new V3(k * (l / 2 + far * Math.Sin(lean)), lift + far * Math.Cos(lean), z);
            V3 Top(double u, double far) => B(u, h) + Lid(far);
            V3 Lid(double far) { double at = Math.PI * (1 - flat); return new V3(0, far * Math.Sin(at), far * Math.Cos(at)); }       // from lying on the box to lying behind it, through the air
            if (now != key)
            {
                key = now; var walls = new[] { new[] { B(-l / 2, 0), B(l / 2, 0), B(l / 2, h), B(-l / 2, h) }, new[] { F(-l / 2, 0), F(l / 2, 0), F(l / 2, h), F(-l / 2, h) }, new[] { S(-1, -a / 2, 0), S(-1, a / 2, 0), S(-1, a / 2, h), S(-1, -a / 2, h) }, new[] { S(1, -a / 2, 0), S(1, a / 2, 0), S(1, a / 2, h), S(1, -a / 2, h) }, new[] { Top(-l / 2, 0), Top(l / 2, 0), Top(l / 2, a), Top(-l / 2, a) } };
                var ground = new[] { B(-l / 2, 0), B(l / 2, 0), F(l / 2, 0), F(-l / 2, 0) }; Quads(side, walls); Quads(ends, new[] { ground }); seam.Tubes(walls.Append(ground).Select(q => (IList<V3>)q.Append(q[0]).ToList()), 0.022, 6); block.Boxes(new[] { (new V3(-l / 2 - 0.25, 0, -back / 2), new V3(l / 2 + 0.25, 0.53, back / 2)) });
            }
            ends.Colour = Strong; side.Alpha = flat > 0.5 ? 1 : 0.55; long_ = l + 2 * h * flat; tall = flat > 0.5 ? 0.3 : lift + h; deep = a + (2 * h + a) * flat;
            nameX.At = flat > 0.5 ? S(-1, 0, h) + new V3(-0.15, 0.1, 0) : S(1, 0, 0) + new V3(0.25, 0.05, 0); nameL.At = flat > 0.5 ? F(0, h) + new V3(0, 0.1, -0.15) : F(0, 0) + new V3(0, 0.08, -0.18); nameH.At = flat > 0.5 ? S(1, -a / 2, h / 2) + new V3(0, 0.1, -0.2) : F(-l / 2, h / 2) + new V3(-0.2, 0, 0);
            nameA.Text = $"R{rest} per m²"; nameA.At = B(0, h / 2) + new V3(0, 0.1, 0); nameB.Text = $"R{floor} per m²"; nameB.At = new V3(0, lift + 0.1, 0.15 * a); nameA.Colour = nameB.Colour = "0F172A";
        }
        static void Quads(Shape s, IEnumerable<V3[]> all) { var at = new List<V3>(); var tri = new List<int>(); foreach (var q in all) { int n = at.Count; at.AddRange(q); tri.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); } s.Set(at, tri); }

        Action Look(int which, double at, string say, bool lay = false, bool graph = false, bool sizes = false, bool on = false) => () =>
        { job.Index = which; if (which == 0) x.Value = Math.Round(at); else w.Value = graph ? Math.Round(at, 2) : Math.Round(Math.Max(w.Min, Math.Min(w.Max, at)) * 20) / 20; open = lay; view.Index = graph ? 1 : 0; areas = sizes; blocked = on; Message = say; };

        void Ask()
        {
            string[] first = { "job", "x", "open" }, second = { "job", "w", "open" };
            Questions.Add(proof = new Question
            {
                Number = "1.1.1", Concept = "A volume in terms of one variable", Marks = 4, Level = 3, Uses = first, Ask = $"Show that the volume of the trough, in cm³, is given by `V(x) = {TextV}`. Tap the lines in the right order. Two of them do not belong.",
                Steps = new Steps
                {
                    Lines = new[] { $"Metal: `pi x^2 + pi x h = {K}pi`, so `h = {K}/x - x`", "`V = 1/2 pi x^2 * h`", $"`V = 1/2 pi x^2 ({K}/x - x)`", $"`V(x) = {TextV}`" },
                    Extra = new[] { $"Metal: `pi x^2 + 2pi x h = {K}pi`, so `h = {K}/(2x) - x/2`", $"`V = pi x^2 ({K}/x - x)`" }, Rank = new[] { 0, 0, 2, 3 }
                },
                Why = "The fixed area of the metal gives `h` in terms of `x`. Then `V` has only one variable.",
                Working = () => new[] { "The two ends are two half circles: `2 * 1/2 pi x^2 = pi x^2`. The curved side is a rectangle of `pi x` by `h`.", $"`pi x^2 + pi x h = {K}pi`, so `h = {K}/x - x`", "The base of this half cylinder is a half circle: `V = 1/2 pi x^2 h`", $"`V = 1/2 pi x^2 ({K}/x - x) = {TextV}`" },
                Show = Look(0, 0.8 * best, "The metal lies flat: two equal ends, and the curved side, which is now a rectangle. One side of the rectangle is `h`. How long is the other side?", true),
                Prove = Look(0, 0.8 * best, "The two ends together are one circle, `pi x^2`. The rectangle is half of a circumference wide, `pi x`, and `h` long.", true, false, true)
            });
            Questions.Add(radius = new Question
            {
                Number = "1.1.2", Concept = "The value of x for the largest volume", Marks = 3, Level = 2, Unit = "cm", Uses = first, Ask = "Calculate the value of `x` for which the volume of the trough is as large as possible.", Reply = Reply.Exact(best),
                Slips =
                {
                    new Slip { Code = "volume-is-zero", Typed = () => $"sqrt({K})", Help = "There the VOLUME is 0, and so is the length `h`. Which equation gives a largest volume?" }, new Slip { Code = "negative-length", Typed = () => $"-{best}", Help = "`x` is a radius. Can it be negative?" },
                    new Slip { Code = "derivative-of-cube", Typed = () => $"sqrt({K / 6})", Help = "Check your derivative. What is `3 * 1/2`?" }, new Slip { Code = "length-for-radius", Typed = () => $"{2 * best}", Help = "That is the length `h` of the best trough. The question asks for `x`." }
                },
                Working = () => new[] { $"`V'(x) = {K / 2}pi - 3/2 pi x^2`", $"`{K / 2}pi - 3/2 pi x^2 = 0`, so `x^2 = {best * best}`", $"`x = {best}` or `x = -{best}`. `x` is a length, so `x = {best}` cm" },
                Show = Look(0, 0.6 * best, "Move the slider from a long, thin trough to a short, wide one. Both of them hold little water. How steep is the graph of `V` where the volume is largest?"),
                Prove = Look(0, best, "At this value of `x` the tangent to the graph of `V` is level. Move the slider: every other trough holds less.", false, true)
            });
            Questions.Add(litres = new Question
            {
                Number = "1.1.3", Concept = "The largest volume", Marks = 2, Level = 2, Unit = "litres", Uses = first, Ask = "How many LITRES of water can this largest trough hold? Round your answer to ONE decimal place.", Reply = Reply.Rounded(V(best), 1),
                Follow = () => radius.Missed && radius.TypedValue > 0 && V(radius.TypedValue) > 0 ? Reply.Rounded(V(radius.TypedValue), 1) : null,
                Slips = { new Slip { Code = "litres", Typed = () => Fixed(1000 * V(best), 1), Help = "That is the volume in cm³. How many cm³ are in 1 litre?" }, new Slip { Code = "whole-cylinder", Typed = () => Fixed(2 * V(best), 1), Help = "The trough is only HALF of a cylinder." } },
                Working = () => new[] { $"`V({best}) = {K / 2}pi({best}) - 1/2 pi({best})^3 = {Fixed(1000 * V(best), 2)}` cm³", $"`{Fixed(1000 * V(best), 2)}/1000 = {Fixed(V(best), 1)}` litres" },
                Show = Look(0, 0.8 * best, "The trough is full up to the rim. `V(x)` gives its volume in cm³."), Prove = Look(0, best, "The reading shows the volume of this trough.", false, true)
            });
            Questions.Add(height = new Question
            {
                Number = "1.2.1", Concept = "The height in terms of x", Marks = 1, Level = 2, Uses = second, Ask = "Write the height `h` of the tank in terms of `x`.", Reply = Reply.Expression($"h = {TextH}"),
                Slips = { new Slip { Code = "square-floor", Typed = () => $"{hold}/x^2", Help = "The floor is not a square. It is `x` wide and `2x` long." }, new Slip { Code = "area-of-floor", Typed = () => $"{hold}/(2x)", Help = "What is `2x * x`?" } },
                Working = () => new[] { $"`2x * x * h = {hold}`, so `h = {hold}/(2x^2)" + (hold % 2 == 0 ? $" = {hold / 2}/x^2`" : "`") },
                Show = Look(1, 0.8 * Side, "Volume = length `*` width `*` height. The volume stays the same. So what must the height do when the floor becomes larger?"), Prove = Look(1, Side, $"Move the slider. For every width, `2x * x * h` is {hold} m³.")
            });
            Questions.Add(cost = new Question
            {
                Number = "1.2.2", Concept = "The cost in terms of x", Marks = 4, Level = 3, Uses = second, Ask = "Determine the total cost `C(x)` of the steel for the tank, in rand, in terms of `x` only. Simplify your answer.", Reply = Reply.Expression($"C(x) = {TextC}"), Follow = FollowCost,
                Slips =
                {
                    new Slip { Code = "no-lid", Typed = () => $"{2 * floor}x^2 + {C1}/x", Help = "The tank is closed. Which part is missing in your answer?" }, new Slip { Code = "lid-of-strong-steel", Typed = () => $"{4 * floor}x^2 + {C1}/x", Help = "Only the floor is made of the strong steel. The lid costs less." },
                    new Slip { Code = "sides-of-strong-steel", Typed = () => $"{C2}x^2 + {3 * floor * hold}/x", Help = "Look at the price of the sides again." }, new Slip { Code = "sides-equal", Typed = () => $"{C2}x^2 + {2 * rest * hold}/x", Help = "The four sides are not equal. Two of them are `x` wide, and two are `2x` wide." },
                    new Slip { Code = "two-sides", Typed = () => $"{C2}x^2 + {C1 / 2.0}/x", Help = "Did you count four sides, or only two?" }
                },
                Working = () => new[] { $"Floor: `2x * x = 2x^2`, which costs `{floor} * 2x^2 = {2 * floor}x^2`", $"Lid and sides: `2x^2 + 2(xh) + 2(2xh) = 2x^2 + 6xh`, which costs `{rest}(2x^2 + 6xh)`", $"`C = {2 * floor}x^2 + {2 * rest}x^2 + {6 * rest}x({TextH})`", $"`C(x) = {TextC}`" },
                Show = Look(1, 0.9 * Side, "The metal of the tank lies flat: one floor, one lid and four sides. Which pieces have the same area? The orange piece is the strong steel.", true), Prove = Look(1, 0.9 * Side, "One orange floor of `2x^2`. The other pieces are the lid, `2x^2`, two sides of `2xh` and two sides of `xh`.", true, false, true)
            });
            Questions.Add(least = new Question
            {
                Number = "1.2.3", Concept = "The value of x for the lowest cost", Marks = 4, Level = 3, Unit = "m", Uses = second, Ask = "Calculate the value of `x` for which the cost of the steel is a minimum. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Side, 2), Follow = FollowLeast,
                Slips =
                {
                    new Slip { Code = "square-root", Typed = () => Fixed(Math.Sqrt(Cube), 2), Help = "Multiply every term by `x^2`. Which power of `x` do you get? So which root do you need?" }, new Slip { Code = "derivative-of-square", Typed = () => Fixed(Math.Pow(2 * Cube, 1 / 3.0), 2), Help = $"What is the derivative of `{C2}x^2`?" },
                    new Slip { Code = "cube", Typed = () => Fixed(Cube, 2), Help = "That is `x^3`. One step is left." }
                },
                Working = () => new[] { $"`C(x) = {C2}x^2 + {C1}x^(-1)`, so `C'(x) = {2 * C2}x - {C1}/x^2`", $"`{2 * C2}x - {C1}/x^2 = 0`", $"`x^3 = {C1}/{2 * C2}`", $"`x = root(3 ; {C1}/{2 * C2}) = {Fixed(Side, 2)}` m" },
                Show = Look(1, 0.6 * Side, "This tank has very high sides. A wide tank has a large floor and a large lid. The cheapest tank lies between them. What is `C'(x)` for this tank?"), Prove = Look(1, Side, "The graph of `C` has its lowest point here, and the tangent is level.", false, true)
            });
            Questions.Add(narrow = new Question
            {
                Number = "1.2.4", Concept = "The lowest cost when x is limited", Marks = 2, Level = 4, Uses = second, Ask = $"The farmer has a concrete block for the tank to stand on. It is only {Text.Num(stand)} m wide, so the width `x` can't be more than {Text.Num(stand)} m. Which value of `x` gives the lowest cost now?",
                Options = new[] { $"`x = {Num(stand)}`, because `C` decreases for all values of `x` up to the answer of 1.2.3", "The answer of 1.2.3, because that is the only value of `x` for which `C'(x) = 0`", $"The smallest possible value of `x`, because `C'(x) < 0` for all `x < {Num(stand)}`", $"There is no lowest cost, because `C'(x)` is not 0 for any `x < {Num(stand)}`" },
                Slips = { new Slip { Option = 1, Code = "outside-the-interval", Help = $"Is that answer more or less than {Text.Num(stand)} m?" }, new Slip { Option = 2, Code = "negative-derivative", Help = "`C'(x) < 0` means that the cost goes DOWN when `x` becomes larger." }, new Slip { Option = 3, Code = "only-turning-points", Help = "A lowest value can also be at the end of an interval." } },
                Why = $"`C'(x) < 0` for `x < {Fixed(Side, 2)}`, so the cost still decreases at `x = {Num(stand)}`. The widest tank that fits is the cheapest.",
                Show = Look(1, 0.6 * Side, "The block is not wide enough for every tank. Move `x`: which tanks fit? What happens to the cost while `x` becomes larger?", false, false, false, true), Prove = Look(1, stand, "The grey part of the graph is not possible now. At the edge of the white part the graph still goes down, so the lowest cost is there.", false, true, false, true)
            });
        }

        // ---- marks for answers that follow from the learner's own wrong answers
        Reply FollowCost()
        {
            if (!height.Missed || !(Learners(height.Typed, "x") is Expr own)) return null; double k = own.At(_ => 1), k2 = own.At(_ => 2); if (!Expr.Real(k) || !Expr.Real(k2) || k <= 0) return null;
            return Reply.Expression($"{C2}x^2 + {6 * rest}x({After(height.Typed)})");
        }
        Reply FollowLeast()
        {
            if (!cost.Missed || !(Learners(cost.Typed, "x") is Expr own)) return null; double Slope(double u) => u < 0.05 ? -1 : (own.At(_ => u + 1e-5) - own.At(_ => u - 1e-5)) / 2e-5;
            var all = Zeros(Slope).Where(u => u > 0.06 && Slope(u + 0.01) > 0).ToList(); return all.Count == 1 ? Reply.Rounded(all[0], 2) : null;
        }
    }
}
