using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>The learner draws the graph of a walk in three parts of ten minutes. Flat means standing still, steep means fast, and down means back home.</summary>
    public class JourneyGraph : Grade8Activity
    {
        (string text, int[] d)[] stories; int at; readonly HashSet<int> kept = new HashSet<int>(); readonly LabSlider[] d = new LabSlider[3]; readonly Handle[] grips = new Handle[3]; Plane plane; Outline path; Spot walker; double clock; bool play;
        public override string Id => "g8-journey-graph";
        public override string Title => "Draw the walk";
        public override string Topic => Grade8Topic.Graphs;
        public override string Aim => "Turn a story about a walk into a graph, and read what each part of a graph says.";
        public override string[] Method => new[] { "The graph shows how far Lebo is from home. Each part takes 10 minutes.", "Drag the three grips, or use the sliders, until the graph tells the story.", "Press Play, and watch the point. Then record the graph.", "Draw three walks, and answer the questions." };
        public override string Model => "Real people don't change their speed in one moment. Here each part has one speed, so the parts are straight.";
        public override string[] DataSheet => new[] { "Going up: the distance becomes more. Going down: it becomes less.", "Flat: the distance stays the same.", "The steeper the line, the faster the walk." };
        protected override void Build()
        {
            Scene.Room = "FunctionsPark"; int D(int lo, int hi) => 100 * From(Random, lo, hi); int a = D(3, 6), b = a, e = D(2, 4), f = e + D(3, 5), g = D(6, 9);
            stories = new[] { ($"Lebo walks to a shop that is {a} m from home in 10 minutes. Lebo waits there for 10 minutes, and then walks back home in 10 minutes.", new[] { a, b, 0 }), ($"Lebo walks slowly for 10 minutes and is then {e} m from home. Then Lebo runs, and is {f} m from home 10 minutes later. Lebo rests there for 10 minutes.", new[] { e, f, f }), ($"Lebo runs {g} m in 10 minutes. In the next 10 minutes Lebo walks {g / 200 * 100} m back towards home. In the last 10 minutes Lebo stands still and talks to a friend.", new[] { g, g - g / 200 * 100, g - g / 200 * 100 }) }.OrderBy(_ => Random.Next()).ToArray();
            plane = new Plane(Scene, 0, 32, 0, 1050, 0.2, 0.0045, new V3(-3.2, 0.9, 0)) { StepX = 10, StepY = 200, NameX = "minutes", NameY = "metres from home" }; path = plane.Line(Blue, (0, 0), (10, 0)); path.Pixels = 4; walker = plane.Spot(Green, 0, 0); walker.Pixels = 7;
            for (int i = 0; i < 3; i++) { int k = i; d[i] = Slider("d" + i, $"Distance after {(i + 1) * 10} minutes", 0, 1000, 100, 0, "m", () => play = false); grips[i] = plane.Grip("g" + i, $"after {(i + 1) * 10} minutes", (i + 1) * 10, 0, (_, y) => d[k].Set(y), 100); }
            Button("play", "Play the walk", () => { play = true; clock = 0; }, true); Button("next", "Next walk", () => { at++; foreach (var s in d) s.Set(0); clock = 0; Say(); }, true).Visible = () => kept.Contains(at) && at < 2; Read("Time", () => $"{Quest.Text.Num(Math.Floor(clock), 0)} min"); Read("From home", () => $"{Quest.Text.Num(Math.Round(At(clock) / 10) * 10, 0)} m");
            Table.Columns = new[] { new Column("After 10 min", "m", 0), new Column("After 20 min", "m", 0), new Column("After 30 min", "m", 0) }; Table.Needed = 3; Say(); Ask();
        }
        double At(double t) { double p = 0; for (int i = 0; i < 3; i++) { if (t <= (i + 1) * 10) return p + (d[i].Value - p) * (t - i * 10) / 10; p = d[i].Value; } return p; } void Say() => Message = $"Walk {at + 1}. {stories[at].text}";
        protected override Cell[] Measure() { if (kept.Contains(at)) { Message = "You recorded this already."; return null; } var w = stories[at].d; int bad = Array.FindIndex(w, v => false); for (int i = 0; i < 3; i++) if (d[i].Value != w[i]) { bad = i; break; } if (bad >= 0) { bool flat = bad > 0 && w[bad] == w[bad - 1]; Message = $"Look at the point after {(bad + 1) * 10} minutes. " + (flat ? "Lebo stands still, so the distance from home does not change. " : w[bad] == 0 ? "At home the distance is 0. " : "") + stories[at].text; return null; } kept.Add(at); Message = at < 2 ? "Recorded. Go to the next walk." : "Three walks are drawn. Answer the questions."; return new Cell[] { w[0], w[1], w[2] }; }
        protected override void Tick(double dt) { plane.Fill(); if (play) { clock = Math.Min(30, clock + dt * 6); if (clock >= 30) play = false; } path.To((0, 0), (10, d[0].Value), (20, d[1].Value), (30, d[2].Value)); walker.To(clock, At(clock)); for (int i = 0; i < 3; i++) plane.Put(grips[i], (i + 1) * 10, d[i].Value); }
        void Ask()
        {
            Action hint(string h) => () => Message = h;
            Questions.Add(Pick("A flat part of a graph", 1, 1, "A graph shows the distance from home and the time. One part of it is flat. What does that mean?", "On a flat part the distance stays the same while the time goes on.", hint("What stays the same on a flat line?"), "The person is not moving", ("The person walks on a flat road", "The graph is not a picture of the road. It shows the distance from home."), ("The person is at home", "At home the distance is 0. A flat part can be at any height."), ("The person walks at the same speed", "Then the distance would change.")));
            int v1 = 10 * From(Random, 4, 8), t1 = Of(Random, 5, 10, 15, 20); Questions.Add(Typed("Speed from a graph", 2, 2, $"One part of the graph goes from (0 min ; 0 m) to ({t1} min ; {v1 * t1} m). How many metres does the person walk in one minute?", Num(v1, "m/min"), new[] { $"`{v1 * t1}/{t1}`", $"`= {v1}` metres in one minute" }, hint("The whole distance belongs to all the minutes together."), S("multiplied", (v1 * t1 * t1).ToString(), "Divide the distance by the time.")));
            int far = 100 * From(Random, 6, 12), t0 = Of(Random, 10, 15), t2 = t0 + Of(Random, 10, 20), v = Of(Random, 50, 60, 100); while (far % v != 0) far += 100; int t3 = t2 + far / v; Questions.Add(Typed("When does the walk end", 3, 3, $"Busi walks for {t0} minutes to the library, which is {far} m from home. She stays until minute {t2}. She walks home at {v} metres per minute. At which minute does her graph reach 0 again?", Num(t3, "the minute"), new[] { $"Walk home: `{far}/{v} = {far / v}` minutes", $"`{t2} + {far / v}`", $"`= {t3}`" }, hint("How long does the walk home take? When does it start?"), S("only-the-walk", (far / v).ToString(), "That is how long the walk takes. When does it start?"), S("wrong-start", (t0 + far / v).ToString(), $"At minute {t0} she arrives. When does she leave?")));
            Questions.Add(Pick("Increasing and decreasing", 1, 1, "A part of the graph goes down from left to right. What happens?", "The distance from home becomes less, so the person comes nearer to home. The graph is decreasing there.", hint("What happens to the height of the graph, which is the distance?"), "The person comes nearer to home", ("The person walks down a hill", "The graph is not a picture of the road."), ("The person walks more slowly", "How steep the line is shows the speed.")));
            int a1 = 100 * From(Random, 2, 4), a2 = a1 * 2 + 100; Questions.Add(Pick("Which part is fastest", 2, 2, $"Part A goes from (0 min ; 0 m) to (10 min ; {a1} m). Part B goes from (10 min ; {a1} m) to (20 min ; {a1 + a2} m). Part C goes from (20 min ; {a1 + a2} m) to (30 min ; {a1 + a2 + 100} m). In which part is the person fastest?", $"In 10 minutes the person walks {a1} m in part A, {a2} m in part B and 100 m in part C.", hint("How many metres does each part cover?"), "Part B", ("Part A", "How many metres does the person walk in each part?"), ("Part C", "Part C ends furthest from home, but how many metres does it cover?"), ("They are equally fast", "Each part takes 10 minutes. Are the distances equal?")));
        }
    }
}
