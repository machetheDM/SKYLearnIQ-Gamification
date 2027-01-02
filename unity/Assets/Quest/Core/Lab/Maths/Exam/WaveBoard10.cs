using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 2, trigonometry graphs. The graphs f(x) = a cos x + q and g(x) = tan x for 0° ≤ x ≤ 360°, with the points
    /// P(0° ; a + q) and Q(180° ; q − a) on f. The learner finds q and a from the two points, reads the period and the asymptotes of g,
    /// the range of f, where f increases, how many times the graphs cross, and the equation of f moved down.
    /// </summary>
    public class WaveBoard10 : MathsProblem, IGrade10
    {
        int a, q, down; Plane plane; Curve cF, cG, cH; Outline[] asym = new Outline[2]; Spot sP, sQ; Name nameF, nameG; LabSlider x; Outline cut; Spot onF, onG;
        Question qQ, aQ, shiftQ; bool showAsym, showShift;

        public override string Id => "exam-g10-trig-wave-board";
        public override string Title => "Waves on the board";
        public override string Topic => "Trigonometry";
        public override string Aim => "Read the graphs of a cosine function and of tan x: find a and q, the period, the asymptotes and the range, and see where the graphs meet.";
        double Rad(double d) => d * Math.PI / 180; double F(double v) => a * Math.Cos(Rad(v)) + q; double G(double v) => Math.Tan(Rad(v));
        /// <summary>The number of times f and g meet for 0° ≤ x ≤ 360°, counted where f − g changes sign on each branch of tan x.</summary>
        internal int Meets
        {
            get
            {
                int n = 0; foreach (var (from, to) in new[] { (0.0, 90.0), (90.0, 270.0), (270.0, 360.0) })
                {
                    double last = double.NaN; for (double v = from + 1e-4; v <= to - 1e-4 + 1e-9; v += 0.01) { double d = F(v) - G(v); if (!double.IsNaN(last) && Math.Sign(d) != Math.Sign(last)) n++; last = d; }
                    if (to == 360 && Math.Abs(F(360) - G(360)) < 1e-9) n++;
                }
                if (Math.Abs(F(0) - G(0)) < 1e-9) n++; return n;
            }
        }
        public override string[] Problem => new[]
        {
            "Learners in a Grade 10 class in Pietermaritzburg draw two graphs on a large board, for `0° <= x <= 360°`.",
            $"The graph of `f(x) = a cos x + q` passes through P(0° ; {a + q}) and Q(180° ; {q - a}). The other graph is `g(x) = tan x`.",
            "The board shows the two graphs. Move the line `x = t` to read them."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P2 (the graphs)", "NW November 2024 Grade 10 P2 (the graphs)", "EC November 2019 Grade 10 P2 (the graphs)" };
        public override string Model => "The board shows only `0° <= x <= 360°`.";
        public override string[] DataSheet => new[] { "`y = a cos x + q`: the amplitude is `|a|` and the period is 360°.", "`y = tan x` has the period 180°." };

        protected override void Build()
        {
            a = 2 + Random.Next(2); q = Random.Next(2) == 0 ? -1 : 1; down = 1 + Random.Next(3);
            Scene.Room = "TrigonometryHall";
            plane = new Plane(Scene, -20, 380, -5.5, 5.5, 0.026, 0.95, new V3(0, 5.6, 0)) { StepX = 90, StepY = 1, BoardAlpha = 0.97 };
            cF = plane.Curve("2563EB", F); cF.From = 0; cF.To = 360; cF.Pixels = 5; cG = plane.Curve("DC2626", G); cG.From = 0; cG.To = 360; cG.Pixels = 5;
            cH = plane.Curve("9333EA", v => F(v) - down); cH.From = 0; cH.To = 360; cH.Dashed = true; cH.Pixels = 4;
            for (int i = 0; i < 2; i++) { asym[i] = plane.Line("64748B", (90 + 180 * i, -5.5), (90 + 180 * i, 5.5)); asym[i].Dashed = true; asym[i].Pixels = 3; }
            sP = plane.Spot("0F172A", 0, a + q, "P", 45); sQ = plane.Spot("0F172A", 180, q - a, "Q", -60);
            nameF = plane.Name("`f`", 40, F(40), 90, "1D4ED8"); nameG = plane.Name("`g`", 60, G(60), 180, "B91C1C");
            cut = plane.Line("16A34A"); cut.Pixels = 4; onF = plane.Spot("2563EB", 0, 0); onG = plane.Spot("DC2626", 0, 0);
            x = Slider("t", "The line `x = t`", 0, 360, 5, 45, "°");
            Ask();
            Formula = () => (qQ.Closed && aQ.Closed ? $"`f(x) = {a} cos x {(q < 0 ? "-" : "+")} 1`" : "`f(x) = a cos x + q`") + " and `g(x) = tan x`";
            Read("f(t) ; g(t)", () => qQ.Closed && aQ.Closed ? $"{Two(F(x.Value))} ; {(Math.Abs(Math.Cos(Rad(x.Value))) < 1e-9 ? "none" : Two(G(x.Value)))}" : "?");
            Message = "Read P and Q on the blue graph. How far is it from the top to the bottom?";
        }
        string Cos(int c) => c == 0 ? $"y = {a} cos x" : $"y = {a} cos x {(c < 0 ? "-" : "+")} {Math.Abs(c)}";
        static string Two(double v) => Fixed(Math.Abs(v) < 0.005 ? 0 : v, 2);

        protected override void Pose(double dt)
        {
            plane.Fill(64, 62); foreach (var o in asym) o.Visible = showAsym; cH.Visible = showShift && shiftQ.Closed;
            double v = x.Value; bool on = Math.Abs(Math.Cos(Rad(v))) > 0.02; cut.Visible = onG.Visible = on; onF.X = v; onF.Y = F(v);
            if (on) { double gy = Math.Max(-5.5, Math.Min(5.5, G(v))); cut.To((v, F(v)), (v, gy)); onG.X = v; onG.Y = gy; onG.Visible = Math.Abs(G(v)) <= 5.5; }
        }

        void Clear() { showAsym = showShift = false; }
        Action Look(string say, Action also = null) => () => { Clear(); also?.Invoke(); Message = say; };

        void Ask()
        {
            string qs = q < 0 ? "- 1" : "+ 1";
            Questions.Add(qQ = new Question
            {
                Number = "1.1", Concept = "q from two points of a cosine graph", Marks = 2, Level = 3, Ask = "Use P and Q to calculate the value of `q`.", Reply = Reply.Exact(q.ToString()).With("−"),
                Slips = { new Slip { Code = "top-value", Typed = () => (a + q).ToString(), Help = "That is the top of the graph. `q` is the middle: halfway between the top and the bottom." } },
                Working = () => new[] { $"`a + q = {a + q}` and `-a + q = {q - a}`", $"Add: `2q = {2 * q}`, so `q = {q}`" },
                Show = Look("P is at the top of the blue graph and Q at the bottom. Where is the middle?", () => x.Value = 0)
            });
            Questions.Add(aQ = new Question
            {
                Number = "1.2", Concept = "a from a point of a cosine graph", Marks = 1, Level = 1, Ask = "Calculate the value of `a`.", Reply = Reply.Exact(a.ToString()),
                Slips = { new Slip { Code = "whole-height", Typed = () => (2 * a).ToString(), Help = "That is the distance from the top to the bottom. `a` is half of it." } },
                Working = () => new[] { $"`a + ({q}) = {a + q}`, so `a = {a}`" }
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "The period of tan x", Marks = 1, Level = 1, Unit = "°", Ask = "Write down the period of `g`.", Reply = Reply.Exact("180"),
                Slips = { new Slip { Code = "cosine-period", Typed = () => "360", Help = "The graph of `tan x` repeats after every 180°." } },
                Working = () => new[] { "Period `= 180°`" }, Show = Look("How far along is it from one part of the red graph to the next?", () => showAsym = true)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "The asymptotes of tan x", Marks = 2, Level = 1, Ask = "Write down the equations of the asymptotes of `g` for `0° <= x <= 360°`.", Reply = Reply.Values("x = 90 or x = 270"),
                Slips = { new Slip { Code = "zeros-instead", Typed = () => "x = 0 or x = 180 or x = 360", Help = "Those are where `tan x = 0`. The asymptotes are where `tan x` is not defined." } },
                Working = () => new[] { "`x = 90°` and `x = 270°`" }, Show = Look("The grey dashed lines are where the red graph has no value.", () => showAsym = true)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "The range of a cosine graph", Marks = 2, Level = 2, Ask = "Write down the range of `f`.", Reply = Reply.Interval($"{q - a} <= y <= {q + a}"),
                Slips = { new Slip { Code = "q-left-out", Typed = () => $"-{a} <= y <= {a}", Help = $"The graph `{a} cos x` is moved {(q < 0 ? "down" : "up")} 1." } },
                Working = () => new[] { $"`{q - a} <= y <= {q + a}`" }, Show = Look("The top of the blue graph is at P and the bottom at Q.")
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Where a graph increases", Marks = 2, Level = 3, Ask = "For which values of `x` does `f` increase?", Reply = Reply.Increasing("180 < x < 360"),
                Slips = { new Slip { Code = "decreases", Typed = () => "0 < x < 180", Help = "From P to Q the blue graph goes down." } },
                Working = () => new[] { "From Q at 180° to 360° the graph goes up: `180° < x < 360°`" },
                Show = Look("Move `x = t` from left to right. Where does the blue point go up?", () => x.Value = 270)
            });
            int meets = Meets;
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "The number of solutions of an equation", Marks = 2, Level = 4, Ask = "How many solutions does the equation `a cos x + q = tan x` have for `0° <= x <= 360°`?", Reply = Reply.Exact(meets.ToString()),
                Slips = { new Slip { Code = "one-branch", Typed = () => (meets == 1 ? 2 : 1).ToString(), Help = "Count every point where the blue and the red graphs cross, on each part of the red graph." } },
                Working = () => new[] { "Each solution is a point where `f` and `g` cross", $"They cross {meets} times" },
                Show = Look("Count the points where the blue graph and the red graph cross.", () => showAsym = true)
            });
            Questions.Add(shiftQ = new Question
            {
                Number = "1.8", Concept = "Move a graph down", Marks = 1, Level = 2, Ask = $"The graph of `f` is moved {down} {(down == 1 ? "unit" : "units")} down to give `h`. Write down the equation of `h`.", Reply = Reply.Equation(Cos(q - down), "y"),
                Slips = { new Slip { Code = "moved-up", Typed = () => Cos(q + down), Help = "Moving down takes away from `q`." } },
                Working = () => new[] { $"`h(x) = {a} cos x {qs} - {down}`" },
                Prove = Look("The purple graph is `h`: every point of `f` moved down.", () => showShift = true)
            });
            Clear();
        }
    }
}
