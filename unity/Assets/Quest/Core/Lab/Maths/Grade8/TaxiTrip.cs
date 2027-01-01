using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A minibus must reach a town in a given time. The learner chooses the speed. Times are in hours and minutes, and 2 h 30 min is 2,5 h and not 2,3 h.</summary>
    public class TaxiTrip : Grade8Activity
    {
        (int km, int minutes, string town)[] trips; int at; double gone; bool driving, done; readonly HashSet<int> kept = new HashSet<int>(); LabSlider speed; Prop taxi; Shape road, marks; G8Shape posts; readonly Sign[] signs = new Sign[7]; Sign town; Shape flag; const double Long = 11;

        public override string Id => "g8-taxi-trip";
        public override string Title => "On time in the next town";
        public override string Topic => Grade8Topic.Money;
        public override string Aim => "Choose the speed that brings a minibus to a town on time, and work with rates such as km/h and rand per kilogram.";
        public override string[] Method => new[] { "Read how far the town is, and how long the trip may take.", "Write the time in hours. Calculate the speed, and set it.", "Press Drive. The minibus drives for exactly that time. Does it stop at the town?", "Record three trips, and then answer the questions." };
        public override string Model => "A real minibus slows down for hills, traffic and stops. Here it drives at the same speed all the way, so the speed is the average speed.";
        public override string[] DataSheet => new[] { "`\"speed\" = \"distance\"/\"time\"`", "`\"distance\" = \"speed\" * \"time\"`", "`\"time\" = \"distance\"/\"speed\"`", "1 hour `= 60` minutes, so 30 minutes `= 0,5` hours" };

        static string Time(int m) => m % 60 == 0 ? $"{m / 60} h" : m < 60 ? $"{m} min" : $"{m / 60} h {m % 60} min";
        protected override void Build()
        {
            Scene.Room = "AnalyticalKaroo"; string[] towns = { "Colesberg", "Cradock", "Beaufort West", "Graaff-Reinet", "Aliwal North", "Three Sisters" }; towns = towns.OrderBy(_ => Random.Next()).ToArray(); var seen = new HashSet<int>();
            trips = new[] { Of(Random, 120, 180), Of(Random, 150, 90), Of(Random, 75, 105, 165, 135) }.Select((m, i) => { int v; do v = Of(Random, 60, 64, 72, 80, 84, 88, 96, 100); while (!seen.Add(v) || v * m % 60 != 0); return (v * m / 60, m, towns[i]); }).ToArray();
            road = Scene.Shape("475569"); marks = Scene.Shape("F8FAFC", 1, true); road.Boxes(new[] { (new V3(-Long / 2 - 1.5, 0, -0.7), new V3(Long / 2 + 1.5, 0.03, 0.7)) }); marks.Boxes(Enumerable.Range(0, 24).Select(i => (new V3(-Long / 2 - 1.3 + i * 0.58, 0.03, -0.03), new V3(-Long / 2 - 1.0 + i * 0.58, 0.04, 0.03))));
            taxi = Scene.Add("AnalyticalTaxi"); taxi.Scale = 1; posts = new G8Shape(Scene, "F8FAFC"); for (int i = 0; i < signs.Length; i++) { signs[i] = Scene.Label("", 0, 0, 0); signs[i].Pixels = 12; } town = Scene.Label("", 0, 0, 0); town.Pixels = 15; town.Colour = Green; flag = Scene.Shape(Green, 1, true);
            speed = Slider("speed", "Speed", 40, 120, 4, 60, "km/h", () => { if (!driving) { gone = 0; done = false; } }); speed.Enabled = () => !driving;
            Button("go", "Drive", () => { gone = 0; driving = true; done = false; Message = $"The minibus drives for {Time(Now.minutes)} at {speed.Value} km/h."; }, true).Visible = () => !driving && !done;
            Button("next", "Next trip", () => { at++; gone = 0; done = false; Say(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("Distance to the town", () => $"{Now.km} km"); Read("Time for the trip", () => Time(Now.minutes)); Read("Driven", () => $"{Quest.Text.Num(Driven, 0)} km");
            Formula = () => $"distance `=` `{Ink(InkAmber, speed.Value)}` km/h `*` " + (kept.Contains(at) ? $"`{Ink(InkGreen, Exact.Num(Now.minutes / 60.0))}` h" : $"{Time(Now.minutes)}");
            Table.Columns = new[] { new Column("Distance", "km", 0), new Column("Time", "h", 2), new Column("Speed", "km/h", 0) }; Table.Needed = 3; Say(); Ask();
        }
        (int km, int minutes, string town) Now => trips[at]; double Driven => speed.Value * gone; double Top => Math.Ceiling(Math.Max(Now.km * 1.25, 120 * Now.minutes / 60.0) / 50) * 50;
        void Say() => Message = $"Trip {at + 1}. {Now.town} is {Now.km} km away. You must arrive in exactly {Time(Now.minutes)}. Which speed is right?";
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this trip already."; return null; } if (!done || Math.Abs(Driven - Now.km) > 1e-6) { Message = done ? "The minibus did not stop at the town. Try another speed first." : "Drive first."; return null; }
            kept.Add(at); Message = at < 2 ? "Recorded. Go to the next trip." : "Three trips are done. Answer the questions."; return new Cell[] { Now.km, Now.minutes / 60.0, speed.Value };
        }
        protected override void Tick(double dt)
        {
            double hours = Now.minutes / 60.0; if (driving) { gone = Math.Min(hours, gone + dt * hours / 2.6); if (gone >= hours) { driving = false; done = true; double off = Driven - Now.km; double trap = Now.minutes / 60 + Now.minutes % 60 / 100.0;
                Message = Math.Abs(off) < 1e-6 ? $"On time in {Now.town}. Record this trip." : (off < 0 ? $"Too slow: {Quest.Text.Num(-off, 0)} km are left." : $"Too fast: the minibus is {Quest.Text.Num(off, 0)} km past the town.") + (Now.minutes % 60 != 0 && Math.Abs(speed.Value - Now.km / trap) <= 4 ? $" Is {Time(Now.minutes)} really {Exact.Num(trap)} h? How many minutes are in an hour?" : " Divide the distance by the time in hours."); } }
            double X(double km) => -Long / 2 + km / Top * Long; taxi.At = new V3(X(Driven), 0.03, 0); taxi.Turn = new V3(0, 0, 0);
            int step = (int)Math.Max(25, Math.Ceiling(Top / 6 / 50) * 50); posts.Draw($"{Top}{step}", m => { for (int i = 0; i * step <= Top && i < signs.Length; i++) m.Box(new V3(X(i * step) - 0.04, 0, -1.0), new V3(X(i * step) + 0.04, 0.45, -0.92)); return m; });
            for (int i = 0; i < signs.Length; i++) { signs[i].Visible = i * step <= Top; signs[i].Text = i == 0 ? "start" : $"{i * step}"; signs[i].At = new V3(X(i * step), 0.45 + 9 * Scene.Pixel, -0.96); }
            flag.Boxes(new[] { (new V3(X(Now.km) - 0.04, 0, 0.9), new V3(X(Now.km) + 0.04, 2.3, 0.98)), (new V3(X(Now.km), 1.7, 0.92), new V3(X(Now.km) + 0.8, 2.3, 0.96)) }); town.Text = Now.town; town.At = new V3(X(Now.km), 2.3 + 12 * Scene.Pixel, 0.94);
            PatternsParts.Frame(Scene, new V3(0, 0.9, 0), Long + 1.8, 3.4, 0, 16); Scene.LowPitch = 4;
        }
        void Ask()
        {
            int h = From(Random, 1, 4), m = Of(Random, 15, 30, 45, 30);
            Questions.Add(Typed("Minutes as part of an hour", 1, 1, $"Write {h} h {m} min as a number of hours, with a decimal comma.", Num(h + m / 60.0, "hours"), new[] { $"`{m}/60 = {Exact.Num(m / 60.0)}`, so {h} h {m} min `= {Exact.Num(h + m / 60.0)}` h" }, () => Message = "One hour has 60 minutes, and not 100.", S("hundred-minutes", Exact.Num(h + m / 100.0), "An hour has 60 minutes, and not 100. What part of 60 is it?")));
            int v = Of(Random, 60, 70, 80, 90, 100), t2 = Of(Random, 90, 150, 210), km = v * t2 / 60; double wrong = t2 / 60 + t2 % 60 / 100.0;
            Questions.Add(Typed("Average speed", 3, 2, $"A bus drives {km} km in {Time(t2)}. Calculate its average speed in km/h.", Num(v, "km/h"), new[] { $"Time `= {Exact.Num(t2 / 60.0)}` h", "Speed `=` distance `/` time".Replace(" `/` ", " divided by "), $"`{km}/{Exact.Num(t2 / 60.0)} = {v}` km/h".Replace($"{km}/{Exact.Num(t2 / 60.0)}", $"{km}/({Exact.Num(t2 / 60.0)})") }, () => Message = "Write the time in hours first.",
                S("hundred-minutes", Exact.Num(Math.Round(km / wrong, 2)), $"{Time(t2)} is not {Exact.Num(wrong)} h. An hour has 60 minutes."), S("multiplied", Exact.Num(km * t2 / 60.0), "You multiplied. Speed is the distance for one hour.")));
            int v2 = Of(Random, 60, 80, 90, 120), t3 = Of(Random, 3, 4, 5), d3 = v2 * t3;
            Questions.Add(Typed("Time for a trip", 2, 2, $"A truck drives at {v2} km/h. How long does it take for {d3} km?", Num(t3, "hours"), new[] { "Time is distance divided by speed", $"`{d3}/{v2} = {t3}` h" }, () => Message = "How far does it drive in one hour?", S("multiplied", (d3 * v2).ToString(), "You multiplied. How many times does one hour of driving fit into the distance?")));
            int cans = Of(Random, 6, 8, 12), many = cans + Of(Random, 3, 7, 10), each = From(Random, 7, 15);
            Questions.Add(Typed("Unitary method", 2, 2, $"{cans} cans of cooldrink cost {R(cans * each)}. What do {many} cans cost at the same price?", Reply.Money(many * each), new[] { $"One can: `{cans * each}/{cans} = {each}`, so {R(each)}", $"{many} cans: `{many} * {each} = {many * each}`, so {R(many * each)}" }, () => Message = "What does one can cost?", S("added", (cans * each + many - cans).ToString(), "More cans cost more, but not R1 each. Find the price of one can.")));
            int s1 = Of(Random, 2, 4), s2 = s1 == 2 ? 5 : 10, u1 = From(Random, 17, 24), u2 = u1 - From(Random, 1, 3); bool big = Random.Next(3) > 0; if (!big) (u1, u2) = (u2, u1);
            Questions.Add(Pick("Compare two prices", 2, 3, $"Maize meal costs {R(s1 * u1)} for {s1} kg, and {R(s2 * u2)} for {s2} kg. Which bag is cheaper for each kilogram?", $"The {s1} kg bag costs `{s1 * u1}/{s1} = {u1}` rand for each kilogram. The {s2} kg bag costs `{s2 * u2}/{s2} = {u2}` rand.", () => Message = "Find the price of one kilogram for each bag.",
                $"The {(big ? s2 : s1)} kg bag", ($"The {(big ? s1 : s2)} kg bag", "Divide each price by the number of kilograms."), ("They cost the same for each kilogram", "Divide each price by the number of kilograms, and compare.")));
        }
    }
}
