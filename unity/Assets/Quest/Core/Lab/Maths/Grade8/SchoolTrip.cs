using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A school trip by bus: ratio, average speed, the unitary method and a percentage increase.</summary>
    public class SchoolTrip : Grade8Problem
    {
        int teachers, each, learners, speed, minutes, km, litres, per, fare, rise, hour; G8Road road; (Shape, Sign) town, half; LabSlider time; string place;
        public override string Id => "exam-g8-school-trip"; public override string Title => "A bus trip to the museum"; public override string Topic => Grade8Topic.Money;
        public override string Aim => "Use ratio, speed, fuel and percentage to plan a school trip.";
        public override string Model => "The bus drives at the same speed all the way, so its speed is the average speed.";
        public override string[] DataSheet => new[] { "`\"speed\" = \"distance\"/\"time\"`" };
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2025 P1, question 2.2", "KwaZulu-Natal, Grade 8 November 2023 P1, question 3.4", "Gauteng, Grade 8 November 2018, question 3.3", "Gauteng, Grade 8 November 2017, question 1.2" };
        static string Time(int m) => m % 60 == 0 ? $"{m / 60} h" : $"{m / 60} h {m % 60} min";
        static string Clock(int m) => $"{m / 60:00}:{m % 60:00}";
        public override string[] Problem => new[]
        {
            $"Grade 8 visits a museum in {place}, {km} km from the school. The ratio of teachers to learners on the trip is {Rat(1, each)}, and {teachers + learners} people go.",
            $"The bus leaves at {Clock(hour * 60)} and drives for {Time(minutes)} without a stop. It uses {litres} litres of diesel for every {per} km.",
            $"The trip costs {R(fare)} for each learner. Next year the price will go up by {rise}%."
        };
        protected override void Build()
        {
            Scene.Room = "AnalyticalKaroo"; place = Of(Random, "Kimberley", "Oudtshoorn", "Mahikeng", "Makhanda", "Upington"); each = Of(Random, 8, 9, 11, 12, 14); teachers = From(Random, 3, 60 / (each + 1)); learners = teachers * each; speed = Of(Random, 60, 70, 80, 90); minutes = Of(Random, 90, 150, 210); km = speed * minutes / 60;
            per = Of(Random, 10, 15, 5); while (km % per != 0) per = 5; litres = per == 5 ? 2 : per == 10 ? 3 : 4; fare = 20 * From(Random, 6, 14); rise = Of(Random, 5, 10, 15, 20); hour = From(Random, 7, 9);
            road = new G8Road(Scene); town = road.Flag(Green); half = road.Flag(Blue); time = Slider("drive", "Part of the trip", 0, 100, 1, 0, "%"); Read("Distance from the school", () => $"{Quest.Text.Num(km * time.Value / 100, 0)} km"); Message = "Move the slider to drive the bus."; Ask();
        }
        protected override void Pose(double dt) { road.Draw(Math.Ceiling(km * 1.15 / 50) * 50, km * time.Value / 100); road.Put(town, km, place); road.Put(half, 0, "school", 1.6); }
        Action See(double part, string say) => () => { time.Set(part); Message = say; };
        void Ask()
        {
            Add("1.1", Typed("Share in a ratio", 2, 2, "How many learners go on the trip?", Num(learners, "learners"), new[] { $"Parts: `1 + {each} = {each + 1}`, and `{teachers + learners}/{each + 1} = {teachers}`", $"Learners: `{each} * {teachers} = {learners}`" }, See(0, "For each teacher there is one group. How many people are in a group with its teacher?"),
                S("teachers", teachers.ToString(), "That is the number of teachers."), S("divided-by-learners-only", Exact.Num(Math.Round((teachers + learners) / (double)each, 2)), "A group has its learners and also one teacher."), S("took-one", (teachers + learners - 1).ToString(), "There is more than one teacher.")));
            double h = minutes / 60.0, trap = minutes / 60 + minutes % 60 / 100.0;
            Add("1.2", Typed("Average speed", 3, 2, "Calculate the average speed of the bus in km/h.", Num(speed, "km/h"), new[] { $"{Time(minutes)} `= {Exact.Num(h)}` h", "Speed is distance divided by time", $"`{km}/({Exact.Num(h)}) = {speed}` km/h" }, See(100, "The bus is at the museum. How many hours did it drive?"), S("hundred-minutes", Exact.Num(Math.Round(km / trap, 2)), $"{Time(minutes)} is not {Exact.Num(trap)} h. An hour has 60 minutes."), S("multiplied", Exact.Num(km * h), "You multiplied. Speed is the distance for one hour.")),
                See(100 / h, $"After one hour the bus is {speed} km from the school."));
            int arrive = hour * 60 + minutes;
            Add("1.3", Pick("Time of arrival", 1, 1, "At what time does the bus arrive?", $"{Clock(hour * 60)} and {Time(minutes)} later is {Clock(arrive)}.", See(100, "Add the hours first, and then the minutes."), Clock(arrive), (Clock(arrive - 30), "Did you add the minutes?"), (Clock(arrive + 30), "Add the hours, and then only the minutes that are left."), (Clock(arrive + 60), "Count the hours again.")));
            Add("1.4", Typed("Unitary method", 3, 2, "How many litres of diesel does the bus need to drive to the museum and back to the school?", Num(2.0 * km / per * litres, "litres"), new[] { $"There and back: `2 * {km} = {2 * km}` km", $"`{2 * km}/{per} = {2 * km / per}`", $"`{2 * km / per} * {litres} = {2 * km / per * litres}` litres" }, See(0, $"How many times does {per} km fit into the whole trip?"),
                S("one-way", Exact.Num((double)km / per * litres), "That is enough to drive there. The bus must also come back."), S("upside-down", Exact.Num(Math.Round(2.0 * km * per / litres, 2)), $"For {per} km the bus uses {litres} litres. Find how many times {per} km fits into the trip.")));
            double next = fare * (100 + rise) / 100.0;
            Add("1.5", Typed("Percentage increase", 2, 2, "What will a learner pay next year?", Reply.Money(next), new[] { $"`{rise}/100 * {fare} = {Exact.Num(next - fare)}`", $"`{fare} + {Exact.Num(next - fare)} = {Exact.Num(next)}`, so {R(next)}" }, See(0, "Find the increase first. Then add it to the price of this year."), S("only-the-increase", Exact.Num(next - fare), "That is the increase. What is the new price?"), S("added-rands", (fare + rise).ToString(), $"{rise}% is not {R(rise)}.")));
        }
    }
}
