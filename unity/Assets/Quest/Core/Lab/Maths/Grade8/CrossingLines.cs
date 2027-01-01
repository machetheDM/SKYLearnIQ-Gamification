using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>Two roads that cross. One of them turns. The learner predicts an angle from angle 1, and then measures it.</summary>
    public class CrossingLines : Grade8Activity
    {
        static readonly string[] Names = { "", "COB", "COA", "AOD", "DOB" }; (int first, int other)[] tasks; int at; bool open; readonly HashSet<int> kept = new HashSet<int>(); LabSlider turn, mine; G8Figure f; readonly EuclidAngle[] four = new EuclidAngle[5];
        public G8Figure Figure => f;
        public override string Id => "g8-crossing-lines";
        public override string Title => "Where two roads cross";
        public override string Topic => Grade8Topic.Lines;
        public override string Aim => "Find the other angles where two straight lines cross, if you know one of them.";
        public override string[] Method => new[] { "Two straight roads cross at O. Turn the red road until angle 1 has the size in the task.", "Predict the size of the other angle that the task names.", "Measure it, and record it.", "Do three tasks. Then answer the questions, and give reasons." };
        public override string Model => "Real roads are wide. Here each road is a line without a width.";
        public override string[] DataSheet => new[] { "Angles on a straight line add up to 180°.", "Vertically opposite angles are equal.", "Angles around a point add up to 360°.", "Complementary: together 90°. Supplementary: together 180°." };
        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; var others = new[] { 2, 3, 4 }.OrderBy(_ => Random.Next()).ToArray(); var sizes = Enumerable.Range(7, 22).Where(v => v != 18).OrderBy(_ => Random.Next()).Take(3).ToArray(); tasks = others.Select((o, i) => (sizes[i] * 5, o)).ToArray();
            f = new G8Figure(Scene, -6, 6, -4, 4.2); f.Pin("A", -5, 0).Pin("B", 5, 0).Pin("O", 0, 0).Pin("C", 2, 3).Pin("D", -2, -3); f.Line("AB", 0.6); f.Line("CD", 0.4, EuclidBoard.Red); string[] ink = { "", EuclidBoard.Blue, EuclidBoard.Green, EuclidBoard.Purple, EuclidBoard.Amber };
            for (int i = 1; i < 5; i++) { int k = i; four[i] = f.Angle(Names[i], ink[i], () => k == 1 ? $"1: {turn.Value}°" : k == Now.other && open ? $"{k}: {Size(k)}°" : $"{k}"); four[i].Reach = 30; }
            turn = Slider("turn", "Turn the red road", 20, 160, 5, 60, "°", () => open = false); mine = Slider("mine", "My prediction", 0, 180, 5, 0, "°"); mine.Visible = () => !open && turn.Value == Now.first;
            Button("measure", "Measure the angle", () => { open = true; Message = mine.Value == Size(Now.other) ? $"Your prediction was right: angle {Now.other} is {mine.Value}°. Record it." : $"You predicted {mine.Value}°, but angle {Now.other} is {Size(Now.other)}°. " + (Now.other == 3 ? "Angles 1 and 3 lie opposite each other." : $"Angles 1 and {Now.other} lie together on a straight line.") + " Record it."; }, true).Visible = () => !open && turn.Value == Now.first;
            Button("next", "Next task", () => { at++; open = false; mine.Set(0); Say(); }, true).Visible = () => kept.Contains(at) && at < 2; Read("Angle 1", () => $"{turn.Value}°"); Read("The other angle", () => open ? $"{Size(Now.other)}°" : "?");
            Table.Columns = new[] { new Column("Angle 1", "°", 0), new Column("Other angle"), new Column("Its size", "°", 0), new Column("How they lie") }; Table.Needed = 3; Say(); Ask();
        }
        (int first, int other) Now => tasks[at]; int Size(int k) => k % 2 == 1 ? (int)turn.Value : 180 - (int)turn.Value; void Say() => Message = $"Task {at + 1}: make angle 1 equal to {Now.first}°. How large is angle {Now.other} then?";
        protected override Cell[] Measure() { if (turn.Value != Now.first) { Message = $"First make angle 1 equal to {Now.first}°."; return null; } if (!open) { Message = "Predict the angle first, and then measure it."; return null; } if (!kept.Add(at)) { Message = "You recorded this already."; return null; } Message = at < 2 ? "Recorded. Go to the next task." : "All three are recorded. Which angles are equal, and which make 180° together?"; return new Cell[] { Now.first, $"angle {Now.other}", Size(Now.other), Now.other == 3 ? "opposite" : "on a straight line" }; }
        protected override void Tick(double dt) { double t = turn.Value * Math.PI / 180, r = 3.6; f.Pin("C", r * Math.Cos(t), r * Math.Sin(t)).Pin("D", -r * Math.Cos(t), -r * Math.Sin(t)); f.Update(); }
        void Ask()
        {
            Action hint(string h, double t = 60) => () => { turn.Set(t); Message = h; }; int a = From(Random, 31, 78); Questions.Add(Typed("Angles on a straight line", 1, 1, $"Two angles lie together on a straight line. One of them is {a}°. How large is the other one?", Num(180 - a, "degrees"), new[] { $"`180° - {a}° = {180 - a}°`" }, hint("How many degrees are there on one side of a straight line?"), S("made-90", (90 - a).ToString(), "On a straight line the angles make 180°, and not 90°."), S("equal", a.ToString(), "They would be equal only if they were vertically opposite.")));
            int b = From(Random, 12, 78); Questions.Add(Typed("Complementary angles", 1, 1, $"Two angles are complementary. One of them is {b}°. How large is the other one?", Num(90 - b, "degrees"), new[] { $"`90° - {b}° = {90 - b}°`" }, hint("Complementary angles make a right angle together."), S("made-180", (180 - b).ToString(), "Together they must make 90°. With 180° they are supplementary.")));
            int x, k, c; do { x = From(Random, 11, 32); k = From(Random, 2, 4); c = 180 - (k + 1) * x; } while (c < 25 || c > 120); Questions.Add(Typed("Equation from a straight line", 3, 3, $"Three angles lie together on a straight line. Their sizes are `x`, `{k}x` and `{c}°`. Calculate `x`.", Num(x, "degrees"), new[] { $"`x + {k}x + {c}° = 180°` ({Why.StraightLine})", $"`{k + 1}x = {180 - c}°`", $"`x = {x}°`" }, hint("Write an equation: what do the three angles make together?"), S("only-the-letters", new Fraction(180, k + 1).ToString(), $"The {c}° is a part of the 180° too."), S("used-360", new Fraction(360 - c, k + 1).ToString(), "All the way around a point is 360°. This is only one side of a line.")));
            int y = From(Random, 12, 40), m = From(Random, 2, 3), n = From(Random, 5, 25); Questions.Add(Typed("Equation from vertically opposite angles", 2, 2, $"Two lines cross. Two vertically opposite angles are `{m}y + {n}°` and `{m * y + n}°`. Calculate `y`.", Num(y, "degrees"), new[] { $"`{m}y + {n}° = {m * y + n}°` ({Why.VertOpp})", $"`{m}y = {m * y}°`, so `y = {y}°`" }, hint("Compare angles 1 and 3. How are vertically opposite angles related?", 75), S("made-180", new Fraction(180 - m * y - 2 * n, m).ToString(), "Vertically opposite angles are equal. They don't have to make 180°.")));
            int p = From(Random, 95, 140), q = From(Random, 90, 125); Questions.Add(Typed("Angles around a point", 2, 2, $"Three angles lie around a point. Two of them are {p}° and {q}°. How large is the third one?", Num(360 - p - q, "degrees"), new[] { $"`360° - {p}° - {q}° = {360 - p - q}°`" }, hint("How many degrees are there all the way around?"), S("made-180", Math.Abs(180 - p - q).ToString(), "All the way around is 360°, and not 180°."), S("added", (p + q).ToString(), "That is the sum of the two angles. What is left of 360°?")));
            Questions.Add(Pick("Choose the reason", 1, 1, "Two straight lines cross. Two angles that lie opposite each other are equal. Which reason do you write?", "The angles lie vertically opposite each other.", hint("How do the two angles lie?", 110), Why.VertOpp, (Why.StraightLine, "These two angles don't lie next to each other on a line."), (Why.RoundPoint, "That reason is for all the angles around the point, and they make 360°.")));
        }
    }
}
