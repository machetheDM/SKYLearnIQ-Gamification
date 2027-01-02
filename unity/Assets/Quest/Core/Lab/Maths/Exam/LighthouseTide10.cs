using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 2, trigonometry. A boat sails towards a lighthouse and the angle of elevation of its top grows: two right-angled
    /// triangles give two distances and the distance sailed. Then the height of the tide and the swell are drawn as the graphs
    /// f(x) = a sin x + q and g(x) = b cos x for 0° ≤ x ≤ 360°, and the learner reads their amplitude, range, period and signs.
    /// </summary>
    public class LighthouseTide10 : MathsProblem, IGrade10
    {
        enum View { Boat, Graphs }
        int tall, alpha, beta, a, q, b; View view;
        Plane sea, graph; Outline far, near, tower, water, cut; Spot sA, sC, sB, sT, sF, sG; Curve cF, cG; Name nameF, nameG, angA, angC, hName;
        LabSlider x; Question ab, cb;

        public override string Id => "exam-g10-trig-lighthouse-tide";
        public override string Title => "The lighthouse and the tide";
        public override string Topic => "Trigonometry";
        public override string Aim => "Find distances to a lighthouse from angles of elevation, and read the graphs of the tide and the swell.";
        double Rad(double d) => d * Math.PI / 180; double AB => tall / Math.Tan(Rad(alpha)); double CB => tall / Math.Tan(Rad(beta));
        double F(double v) => a * Math.Sin(Rad(v)) + q; double G(double v) => b * Math.Cos(Rad(v));
        public override string[] Problem => new[]
        {
            $"The lighthouse TB at Cape Agulhas is {tall} m tall. From a boat at A, the angle of elevation of the top T is {alpha}°. The boat sails straight towards the lighthouse to C, where the angle of elevation is {beta}°.",
            $"Near the lighthouse, the height of the tide in metres is `f(x) = {a} sin x {(q < 0 ? "-" : "+")} {Math.Abs(q)}`, and the swell is `g(x) = {(b == 1 ? "" : b.ToString())}cos x`, for `0° <= x <= 360°`.",
            "A height below 0 m means the water is below its usual level. The board shows the boat and the lighthouse, or the two graphs."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P2 (two angles of elevation, and the graphs)", "NW November 2024 Grade 10 P2 (angles of depression, and the graphs)", "Hudson Park HS November 2024 Grade 10 P2 (angles of elevation)" };
        public override string Model => "The sea is flat, the boat is a point, and the tide follows the graph exactly. Real tides are not so regular.";
        public override string[] DataSheet => new[] { "`tan theta = \"opposite\"/\"adjacent\"`", "`y = a sin x + q`: the amplitude is `|a|`, and the period is 360°." };

        protected override void Build()
        {
            tall = 20 + Random.Next(41); alpha = 15 + Random.Next(21); beta = alpha + 10 + Random.Next(16); a = 2 + Random.Next(2); q = Random.Next(2) == 0 ? -1 : 1; b = 1 + Random.Next(2);
            Scene.Room = "FunctionsSea";
            sea = new Plane(Scene, -2, 22, -2, 12, 0.5, 0.5, new V3(0, 3.2, 0)) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.97 };
            graph = new Plane(Scene, -20, 380, -4.5, 4.5, 0.028, 1.1, new V3(-5, 8, 0)) { StepX = 90, StepY = 1, BoardAlpha = 0.97 };
            water = sea.Line("0EA5E9", (-2, 0), (22, 0)); water.Pixels = 4; tower = sea.Polygon("B91C1C", "FECACA", (0, 0)); tower.Alpha = 0.9;
            far = sea.Line("475569"); far.Dashed = true; far.Pixels = 3; near = sea.Line("475569"); near.Dashed = true; near.Pixels = 3;
            sA = sea.Spot("0F172A", 0, 0, "A", -90); sC = sea.Spot("0F172A", 0, 0, "C", -90); sB = sea.Spot("0F172A", 0, 0, "B", -45); sT = sea.Spot("0F172A", 0, 0, "T", 0);
            Name N(Plane p, string c) { var n = p.Name("", 0, 0, 0, c); n.Fixed = true; n.Pixels = 15; return n; }
            angA = N(sea, "DC2626"); angC = N(sea, "DC2626"); hName = N(sea, "92400E");
            cF = graph.Curve("2563EB", F); cF.From = 0; cF.To = 360; cF.Pixels = 5; cG = graph.Curve("DC2626", G); cG.From = 0; cG.To = 360; cG.Pixels = 5;
            cut = graph.Line("16A34A"); cut.Pixels = 4; sF = graph.Spot("2563EB", 0, 0); sG = graph.Spot("DC2626", 0, 0);
            nameF = graph.Name("`f`", 100, F(100), 90, "1D4ED8"); nameG = graph.Name("`g`", 330, G(330), 90, "B91C1C");
            x = Slider("x", "The angle `x`", 0, 360, 5, 45, "°"); x.Visible = () => view == View.Graphs;
            Ask();
            Formula = () => view == View.Boat ? (ab.Closed ? $"AB = {Fixed(AB, 2)} m" + (cb.Closed ? $" and CB = {Fixed(CB, 2)} m" : "") : $"`tan {alpha}° = {tall}/(AB)`")
                : $"`f({x.Value}°) = {Two(F(x.Value))}` and `g({x.Value}°) = {Two(G(x.Value))}`";
            Message = "The lighthouse stands straight up from the sea. Which triangles have a right angle?";
        }

        protected override void Pose(double dt)
        {
            bool bt = view == View.Boat; foreach (var d in new Drawn[] { water, tower, far, near, sA, sC, sB, sT }) d.Visible = bt;
            foreach (var n in new[] { sA.Name, sC.Name, sB.Name, sT.Name, angA, angC, hName }) n.Visible = bt; cF.Visible = cG.Visible = cut.Visible = sF.Visible = sG.Visible = !bt; nameF.Visible = nameG.Visible = !bt;
            (bt ? sea : graph).Fill(64, 62); graph.Axes = graph.Numbers = graph.Grid = !bt; sea.Board = bt ? "FFFFFF" : null; graph.Board = bt ? null : "FFFFFF";
            if (bt)
            {
                double s = 20.0 / AB, xb = 20, ht = tall * s * 1.4, xa = xb - AB * s, xc = xb - CB * s;           // the height is drawn a bit taller, to be seen
                tower.To((xb - 0.3, 0), (xb + 0.3, 0), (xb + 0.3, ht), (xb - 0.3, ht)); tower.Closed = true; far.To((xa, 0), (xb, ht)); near.To((xc, 0), (xb, ht));
                sA.X = xa; sA.Y = 0; sC.X = xc; sC.Y = 0; sB.X = xb; sB.Y = 0; sT.X = xb; sT.Y = ht; foreach (var p in new[] { sA, sC, sB, sT }) p.Name.To(p.X, p.Y);
                angA.To(xa + 2.2, 0.6); angA.Text = $"{alpha}°"; angC.To(xc + 1.8, 0.9); angC.Text = $"{beta}°"; hName.To(xb - 2, ht / 2); hName.Text = $"{tall} m"; sea.Window(-2, 22, -2, Math.Max(12, ht + 1.5));
            }
            else { double v = x.Value; cut.To((v, F(v)), (v, G(v))); sF.X = v; sF.Y = F(v); sG.X = v; sG.Y = G(v); }
        }

        static string Two(double v) => Fixed(Math.Abs(v) < 0.005 ? 0 : v, 2);
        Action Look(View to, string say, Action also = null) => () => { view = to; also?.Invoke(); Message = say; };

        void Ask()
        {
            Questions.Add(ab = new Question
            {
                Number = "1.1", Concept = "A distance from an angle of elevation", Marks = 3, Level = 3, Unit = "m", Ask = "Calculate AB, the distance from A to the foot of the lighthouse. Round your answer to TWO decimal places.", Reply = Reply.Rounded(AB, 2),
                Slips = { new Slip { Code = "tan-upside-down", Typed = () => Fixed(tall * Math.Tan(Rad(alpha)), 2), Help = $"`tan {alpha}° = (TB)/(AB)`, so `AB = (TB)/(tan {alpha}°)`." } },
                Working = () => new[] { $"`tan {alpha}° = {tall}/(AB)`", $"`AB = {tall}/(tan {alpha}°) = {Fixed(AB, 2)}` m" },
                Show = Look(View.Boat, "In the big triangle TBA you know an angle and the side opposite it.")
            });
            Questions.Add(cb = new Question
            {
                Number = "1.2", Concept = "A second angle of elevation", Marks = 2, Level = 3, Unit = "m", Ask = "Calculate CB. Round your answer to TWO decimal places.", Reply = Reply.Rounded(CB, 2),
                Slips = { new Slip { Code = "sin-instead", Typed = () => Fixed(tall / Math.Sin(Rad(beta)), 2), Help = "That is TC, the hypotenuse. CB is next to the angle: use tan." } },
                Working = () => new[] { $"`CB = {tall}/(tan {beta}°) = {Fixed(CB, 2)}` m" }, Show = Look(View.Boat, "The small triangle TBC has the bigger angle.")
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "The distance sailed", Marks = 1, Level = 4, Unit = "m", Ask = "How far did the boat sail from A to C? Round your answer to TWO decimal places.", Reply = Reply.Rounded(AB - CB, 2),
                Slips = { new Slip { Code = "added", Typed = () => Fixed(AB + CB, 2), Help = "C is between A and B. Take CB away from AB." } },
                Working = () => new[] { $"`AC = {Fixed(AB, 2)} - {Fixed(CB, 2)} = {Fixed(AB - CB, 2)}` m" }, Show = Look(View.Boat, "A, C and B are on one straight line on the sea.")
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "The amplitude of a sine graph", Marks = 1, Level = 1, Ask = "Write down the amplitude of `f`.", Reply = Reply.Exact(a.ToString()),
                Slips = { new Slip { Code = "height-of-top", Typed = () => (a + q).ToString(), Help = "The amplitude is how far the graph goes above and below its middle line." } },
                Working = () => new[] { $"Amplitude `= {a}`" }
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "The range of a sine graph", Marks = 2, Level = 2, Ask = "Write down the range of `f`.", Reply = Reply.Interval($"{q - a} <= y <= {q + a}"),
                Slips = { new Slip { Code = "q-left-out", Typed = () => $"-{a} <= y <= {a}", Help = $"The graph `{a} sin x` is moved {(q < 0 ? "down" : "up")} 1." } },
                Working = () => new[] { $"`{q - a} <= y <= {q + a}`, or `y in [{q - a} ; {q + a}]`" },
                Show = Look(View.Graphs, "Move `x`. What is the highest and the lowest tide?", () => x.Value = 90)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "The period of a cosine graph", Marks = 1, Level = 1, Unit = "°", Ask = "Write down the period of `g`.", Reply = Reply.Exact("360"),
                Slips = { new Slip { Code = "half", Typed = () => "180", Help = "The period is the length of one whole wave: from a top to the next top." } },
                Working = () => new[] { "Period `= 360°`" }
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Where a graph is negative", Marks = 2, Level = 2, Ask = "For which values of `x` is `g(x) < 0`?", Reply = Reply.Interval("90 < x < 270"),
                Slips = { new Slip { Code = "outside", Typed = () => "x < 90 or x > 270", Help = "Look where the red graph is below the `x`-axis." }, new Slip { Code = "sine-zeros", Typed = () => "180 < x < 360", Help = "That is where `sin x < 0`. The cosine graph cuts the axis at 90° and 270°." } },
                Working = () => new[] { "`g(x) < 0` for `90° < x < 270°`" },
                Show = Look(View.Graphs, "Where is the red graph below the `x`-axis?", () => x.Value = 180), Prove = Look(View.Graphs, "At 90° and 270° the red graph cuts the axis.", () => x.Value = 270)
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "The lowest point of a graph", Marks = 1, Level = 2, Ask = "Write down the minimum value of `f`.", Reply = Reply.Exact((q - a).ToString()),
                Slips = { new Slip { Code = "minus-a", Typed = () => (-a).ToString(), Help = $"Remember the {(q < 0 ? "−1" : "+1")} in `f(x)`." } },
                Working = () => new[] { $"`f(270°) = {a}(-1) {(q < 0 ? "-" : "+")} 1 = {q - a}`" }
            });
        }
    }
}
