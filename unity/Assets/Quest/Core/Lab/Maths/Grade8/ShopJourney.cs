using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A bakkie's day as a graph of distance and time, which the learner reads.</summary>
    public class ShopJourney : Grade8Problem
    {
        int d1, d2, t1, t2, t3, t4, t5; LabSlider hour; Plane plane; Spot car; Outline path; readonly Name[] parts = new Name[5]; public (double x, double y)[] Line => path.Points;
        public override string Id => "exam-g8-bakkie-journey"; public override string Title => "A day on the road"; public override string Topic => Grade8Topic.Graphs;
        public override string Aim => "Read a graph of distance and time.";
        public override string Model => "Each part of the trip has one speed, so the graph has straight parts.";
        public override string[] PastPapers => new[] { "Free State, Grade 8 November 2025 P1, question 6.1", "Gauteng, Grade 8 November 2018, question 5.2", "Western Cape, Grade 8 November 2014 P1, question 2.6" };
        public override string[] Problem => new[] { "A farmer drives to a market in a bakkie and comes back. The graph shows how far the bakkie is from the farm. The five parts of the graph are A, B, C, D and E.", "The bakkie stops twice: to fill up with petrol, and at the market." };
        (double x, double y)[] P => new[] { (0.0, 0.0), (t1, d1), (t2, d1), (t3, d2), (t4, d2), (t5, 0.0) };
        protected override void Build()
        {
            Scene.Room = "FunctionsKaroo"; int v1, v2, v3; do { t1 = From(Random, 1, 2); t2 = t1 + 1; t3 = t2 + From(Random, 1, 2); t4 = t3 + From(Random, 1, 2); t5 = t4 + From(Random, 2, 4); v1 = Of(Random, 50, 60, 70, 80); v2 = Of(Random, 40, 60, 90, 100); d1 = v1 * t1; d2 = d1 + v2 * (t3 - t2); v3 = d2 / (t5 - t4); } while (v1 == v2 || d2 % (t5 - t4) != 0 || d2 % 20 != 0 || d1 % 20 != 0 || d2 > 320 || v3 > 110 || v3 == v1 || v3 == v2 || t5 > 9 || v3 < 40);
            plane = new Plane(Scene, 0, t5 + 0.8, 0, d2 * 1.15, 7.2 / (t5 + 0.8), 4.2 / (d2 * 1.15), new V3(-3.6, 0.9, 0)) { StepX = 1, StepY = d2 > 160 ? 40 : 20, NameX = "hours", NameY = "km from the farm" }; path = plane.Line(Blue, P); path.Pixels = 4; for (int i = 0; i < 5; i++) parts[i] = plane.Name("ABCDE"[i].ToString(), (P[i].x + P[i + 1].x) / 2, (P[i].y + P[i + 1].y) / 2, i == 4 ? 30 : 120); car = plane.Spot(Green, 0, 0); car.Pixels = 7; hour = Slider("hour", "Time", 0, t5, 0.5, 0, "h"); Message = "Move the time, and follow the green point."; Ask();
        }
        double Far(double t) { for (int i = 0; i < 5; i++) if (t <= P[i + 1].x) return P[i].y + (P[i + 1].y - P[i].y) * (t - P[i].x) / (P[i + 1].x - P[i].x); return 0; }
        protected override void Pose(double dt) { plane.Fill(); car.To(hour.Value, Far(hour.Value)); } Action See(double t, string h) => () => { hour.Set(t); Message = h; };
        void Ask()
        {
            Add("1.1", Typed("Read a value from a graph", 1, 1, "How far is the market from the farm?", Num(d2, "km"), new[] { $"The highest part of the graph is at {d2} km" }, See(t3, "Where is the bakkie furthest from the farm?"), S("the-petrol-stop", d1.ToString(), "That is where the bakkie stops for petrol.")));
            Add("1.2", Typed("Read a time from a graph", 1, 1, "How long does the bakkie stand at the market?", Num(t4 - t3, "hours"), new[] { $"From hour {t3} to hour {t4}: `{t4} - {t3} = {t4 - t3}`" }, See(t3, "Which part of the graph is flat at the market?"), S("the-end-time", t4.ToString(), "That is the time at which it leaves.")));
            Add("1.3", Typed("Speed from a graph", 3, 2, "Calculate the speed of the bakkie in part C, in km/h.", Num((d2 - d1) / (t3 - t2), "km/h"), new[] { $"Distance: `{d2} - {d1} = {d2 - d1}` km", $"Time: `{t3} - {t2} = {t3 - t2}` h", $"`{d2 - d1}/{t3 - t2} = {(d2 - d1) / (t3 - t2)}` km/h" }, See(t2, "How far does the bakkie drive in part C, and how long does that take?"), S("from-the-start", Exact.Num(Math.Round(d2 / (double)t3, 2)), "That is from the beginning of the day. Use only part C."), S("distance-from-zero", Exact.Num(Math.Round(d2 / (double)(t3 - t2), 2)), $"Part C starts at {d1} km, and not at 0.")), See(t3, "Part C ends here."));
            var opt = new[] { "increasing", "decreasing", "constant" }; string[] O(int i) => new[] { opt[i] }.Concat(opt.Where((_, k) => k != i)).ToArray(); Add("1.4", new Question { Concept = "Increasing, decreasing or constant", Marks = 3, Level = 1, Ask = "Say for each part if the graph is increasing, decreasing or constant.", Gaps = new Gaps { Heads = new[] { "Part", "The graph is" }, Rows = new[] { "A | [0]", "D | [1]", "E | [2]" }, All = new[] { new Gap(O(0)) { Help = "Does the distance become more or less?" }, new Gap(O(2)) { Help = "Does the distance change while the bakkie stands still?" }, new Gap(O(1)) { Help = "The bakkie drives back to the farm." } } }, Why = "Up is increasing, down is decreasing, and flat is constant.", Show = See(t4, "Read the graph from left to right.") });
            int vA = d1 / t1, vC = (d2 - d1) / (t3 - t2), vE = d2 / (t5 - t4); string best = vA > vC && vA > vE ? "A" : vC > vE ? "C" : "E"; Add("1.5", Pick("Which part is fastest", 2, 3, "In which part does the bakkie drive fastest?", $"Part A: {vA} km/h. Part C: {vC} km/h. Part E: {vE} km/h. The steepest part is the fastest.", () => Message = "How many kilometres does the bakkie drive in one hour of each part?", $"Part {best}", new[] { "A", "C", "E" }.Where(p => p != best).Select(p => ($"Part {p}", "Calculate how many kilometres the bakkie drives in one hour of each part.")).ToArray()));
        }
    }
}
