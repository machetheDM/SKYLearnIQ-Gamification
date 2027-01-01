using System;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>A lift in a mine: the surface is level 0, and the levels under it are negative numbers. The learner moves the lift, and calculates with integers and fractions.</summary>
    public class MineLevels : MathsProblem
    {
        const string Mark = "0F172A"; int from, up, down, top, low, deep, k, m, root, people, second, tons, part; LabSlider level; Plane plane; Outline rock, sky, shaft, cage, rope; Name here; Question last;

        public override string Id => "exam-integers-mine";
        public override string Title => "The lift in the mine";
        public override string Topic => Grade9Maths.Integers;
        public override int SchoolGrade => 9;
        public override string Aim => "Calculate with negative numbers, powers, roots and fractions in and around a mine.";
        public override string[] Problem => new[]
        {
            "A lift takes people down into a gold mine near Carletonville. The surface is level 0. The levels above it are positive, and the levels under it are negative: level `-3` is three levels under the surface.", $"The distance from each level to the next one is {deep} m.",
            $"In the morning shift, {people} miners wait for the lift. `2/5` of them go down in the first lift. Then `1/{second}` of the REST go down in the second lift."
        };
        public override string[] PastPapers => new[] { "GEC 2026 P1, question 1", "GEC 2025 P1, question 1", "Gauteng November 2022 P1, question 3", "Gauteng November 2023 P1, question 3" };
        public override string Model => "In a real mine, the levels are not all the same distance apart.";
        public override string[] DataSheet => new[] { "`-3^2` means `-(3^2)`, and `(-3)^2` means `(-3) * (-3)`.", "First brackets, then powers and roots, then `*` and `/`, then `+` and `-`." };
        const string Free = "Move the lift, and read the number of the level.";

        protected override void Build()
        {
            int N(int lo, int hi) => Random.Next(lo, hi + 1); do { from = -N(3, 8); up = N(2, 9); down = N(2, 9); last = null; } while (from + up - down < -11 || from + up > 3 || up == down || from + up - down == 0 || from + up == 0); top = N(1, 3); do low = -N(5, 11); while (low == from); deep = 10 * N(6, 12); do { k = N(3, 6); m = N(2, 5); root = N(3, 9); } while (k == m || -k * k + 3 * m + root == 0 || root == 3 * m); second = N(3, 4); people = 60 * N(3, 7); part = N(0, 1) == 0 ? 3 : 5; tons = part * N(2, 4);
            Scene.Room = "FunctionsWall"; plane = new Plane(Scene, 0, 9, -12, 4, 0.72, 0.72, new V3(-3.2, 3.2, 0)) { StepY = 1, StepX = 100, Grid = false, NameX = "", NameY = "level", BoardAlpha = 0.95 }; sky = plane.Polygon("BAE6FD", "BAE6FD", (1.2, 0), (8.8, 0), (8.8, 3.9), (1.2, 3.9)); rock = plane.Polygon("A8A29E", "A8A29E", (1.2, 0), (8.8, 0), (8.8, -11.9), (1.2, -11.9)); sky.Alpha = rock.Alpha = 0.55; shaft = plane.Polygon("475569", "E2E8F0", (3.6, 3.6), (6.4, 3.6), (6.4, -11.8), (3.6, -11.8)); shaft.Alpha = 0.9; rope = plane.Line(Mark); rope.Pixels = 2; cage = plane.Polygon("B45309", "FBBF24"); cage.Alpha = 1; here = plane.Name("", 0, 0, 0, "B45309"); here.Middle = true;
            level = Slider("level", "Level of the lift", -11, 3, 1, 0, "", () => Message = Free); Ask(); Read("Lift", () => $"level {Num(level.Value)}"); ReadAfter(last, "After the trip", () => $"level {Num(from + up - down)}"); Formula = () => $"`\"level\" = {Num(level.Value)}`"; Message = Free;
        }
        protected override void Pose(double dt) { plane.Fill(64, 60, 12); plane.StepY = Scene.ScreenHigh < 400 ? 2 : 1; double y = level.Value; cage.To((4, y - 0.42), (6, y - 0.42), (6, y + 0.42), (4, y + 0.42)); rope.To((5, 3.6), (5, y + 0.42)); here.Text = Num(y); here.To(7.6, y); }
        Action See(string say, double at = 0) => () => { level.Value = at; Message = say; };

        void Ask()
        {
            int end = from + up - down; Questions.Add(last = new Question
            {
                Number = "1.1", Concept = "Add and subtract integers", Marks = 2, Level = 1, Ask = $"The lift stands at level `{from}`. It goes up {up} levels, and then down {down} levels. At which level is it now?", Reply = Reply.Exact($"{end}"), Slips = { new Slip { Code = "minus-sign-lost", Typed = () => $"{-from + up - down}", Help = $"The lift starts UNDER the surface, at level `{from}`." }, new Slip { Code = "up-and-down-swapped", Typed = () => $"{from - up + down}", Help = "Up makes the number larger, and down makes it smaller." } }, Working = () => new[] { $"`{from} + {up} - {down}`", $"`= {from + up} - {down} = {end}`" }, Show = See("The trip starts here. Move the lift up first, and then down.", from), Prove = See("The trip ends here.", end)
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "The difference of a positive and a negative number", Marks = 2, Level = 2, Unit = "m", Ask = $"How many METRES lie between level {top} and level `{low}`?", Reply = Reply.Exact($"{(top - low) * deep}"), Slips = { new Slip { Code = "minus-sign-lost", Typed = () => $"{(-low - top) * deep}", Help = "One level is above the surface, and the other one is under it. Count the levels from one to the other." }, new Slip { Code = "levels-for-metres", Typed = () => $"{top - low}", Help = $"That is the number of levels. Each one is {deep} m." } }, Working = () => new[] { $"`{top} - ({low}) = {top - low}` levels", $"`{top - low} * {deep} = {(top - low) * deep}` m" }, Show = See("Count the levels from here down.", top), Prove = See("This is the other level.", low)
            });
            int value = -k * k + 3 * m + root; Questions.Add(new Question
            {
                Number = "1.3", Concept = "Order of operations", Marks = 3, Level = 2, Ask = $"Calculate without a calculator: `-{k}^2 - 3 * (-{m}) + sqrt({root * root})`", Reply = Reply.Exact($"{value}"), Slips = { new Slip { Code = "minus-squared", Typed = () => $"{k * k + 3 * m + root}", Help = $"`-{k}^2` means `-({k} * {k})`. Only `(-{k})^2` is positive." }, new Slip { Code = "two-minuses", Typed = () => $"{-k * k - 3 * m + root}", Help = $"`-3 * (-{m})` is positive." }, new Slip { Code = "doubled-for-squared", Typed = () => $"{-2 * k + 3 * m + root}", Help = $"`{k}^2` is `{k} * {k}`, and not `{k} * 2`." } }, Working = () => new[] { $"`= -{k * k} + {3 * m} + {root}`", $"`= {value}`" }
            });
            int first = people * 2 / 5, rest = people - first, next = rest / second, left = rest - next; Questions.Add(new Question
            {
                Number = "1.4", Concept = "A fraction of the rest", Marks = 3, Level = 3, Ask = "How many miners still wait after the second lift?", Reply = Reply.Exact($"{left}"), Slips = { new Slip { Code = "fraction-of-the-whole", Typed = () => $"{new Fraction(people * (3 * second - 5), 5 * second)}", Help = $"The second lift takes `1/{second}` of the REST, and not of all {people} miners." }, new Slip { Code = "stopped-too-early", Typed = () => $"{next}", Help = "So many go down in the second lift. How many are left?" } }, Working = () => new[] { $"First lift: `2/5 * {people} = {first}`, so {rest} are left.", $"Second lift: `1/{second} * {rest} = {next}`", $"`{rest} - {next} = {left}` miners still wait." }, Show = See("First find out how many are left after the first lift.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Divide by a fraction", Marks = 2, Level = 2, Ask = $"One trolley carries `{part}/8` of a ton of rock. How many trips does the trolley need for {tons} tons?", Reply = Reply.Exact($"{tons * 8 / part}"), Slips = { new Slip { Code = "multiplied-for-divided", Typed = () => new Fraction(tons * part, 8).ToString(), Help = $"How many times does `{part}/8` fit into {tons}? That is a division." } }, Working = () => new[] { $"`{tons} -: {part}/8 = {tons} * 8/{part}`", $"`= {tons * 8 / part}` trips" }
            });
            int s = new[] { 5, 6, 7 }[people / 60 % 3]; Questions.Add(new Question
            {
                Number = "1.6", Concept = "Kinds of numbers", Marks = 1, Level = 1, Ask = "Which of these numbers is irrational?", Options = new[] { $"`sqrt({s})`", $"`sqrt({s * s})`", $"`-{s}`", $"`0,{s}`" }, Why = $"`sqrt({s})` goes on for ever without a pattern. The others can be written as fractions.", Slips = { new Slip { Option = 1, Code = "every-root-irrational", Help = $"`sqrt({s * s})` is a whole number." }, new Slip { Option = 2, Code = "negative-for-irrational", Help = "A negative whole number is an integer, and every integer is rational." } }
            });
        }
    }
}
