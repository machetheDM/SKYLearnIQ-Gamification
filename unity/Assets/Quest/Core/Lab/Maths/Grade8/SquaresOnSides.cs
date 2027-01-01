using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A triangle with a square on each side. Only when the angle is 90° are the two small squares together as large as the third one.</summary>
    public class SquaresOnSides : Grade8Activity
    {
        LabSlider p, q, turn; Plane plane; readonly Outline[] squares = new Outline[3]; Outline tri, corner; readonly Name[] text = new Name[3], sides = new Name[3]; Name at; readonly HashSet<string> done = new HashSet<string>(); static readonly string[] Ink = { Blue, Green, Amber };
        public override string Id => "g8-squares-on-sides";
        public override string Title => "A square on every side";
        public override string Topic => Grade8Topic.Pythagoras;
        public override string Aim => "Compare the squares on the three sides of a triangle, and find out when two of them together are as large as the third.";
        public override string[] Method => new[] { "Choose the lengths of the two sides at the red corner, and the angle between them.", "The numbers in the squares are their areas. Add the blue and the green one, and compare the sum with the yellow one.", "Record two triangles with a right angle, one with a smaller angle and one with a larger angle.", "What is special about 90°? Answer the questions." };
        public override string Model => "The area of the yellow square is rounded off to one decimal.";
        public override string[] DataSheet => new[] { "The hypotenuse is the longest side. It lies opposite the right angle.", "Theorem of Pythagoras, only with a right angle: `c^2 = a^2 + b^2`", "Useful triples: 3, 4, 5; 5, 12, 13; 8, 15, 17; 7, 24, 25" };
        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; plane = new Plane(Scene, -9.2, 11.2, -5.4, 11.4, 0.42, 0.42, new V3(-0.4, -0.9, 0)) { Axes = false, Grid = false, Numbers = false, Board = null }; for (int i = 0; i < 3; i++) { squares[i] = plane.Polygon(Ink[i], Ink[i]); squares[i].Alpha = 0.35; text[i] = plane.Name("", 0, 0); text[i].Middle = true; text[i].Pixels = 17; } tri = plane.Polygon(Dark, "FFFFFF"); tri.Alpha = 0.9; corner = plane.Line(Red, (0, 0), (1, 0)); at = plane.Name("", 0, 0, 45, Red); at.Middle = true; at.Pixels = 13;
            p = Slider("p", "Blue side", 2, 5, 1, 4, "cm"); q = Slider("q", "Green side", 2, 5, 1, 3, "cm"); turn = Slider("turn", "Angle between them", 50, 130, 5, 70, "°"); Read("Blue and green", () => $"{p.Value * p.Value} + {q.Value * q.Value} = {Two}"); Read("Yellow", () => Exact.Num(Math.Round(Third, 1)) + " cm²");
            Formula = () => { double c = Math.Round(Third, 1); return $"`{Ink8(0, p.Value * p.Value)} + {Ink8(1, q.Value * q.Value)} {(turn.Value == 90 ? "=" : Two > c ? ">" : "<")} {Ink8(2, Exact.Num(c))}`"; }; Table.Columns = new[] { new Column("Angle", "°", 0), new Column("Blue + green", "cm²", 0), new Column("Yellow", "cm²", 1), new Column("Compared") }; Table.Needed = 4; Message = "Turn the green side, and watch the yellow square."; Ask();
        }
        static string Ink8(int i, object v) => G8.Ink(new[] { InkBlue, InkGreen, InkAmber }[i], v); double Two => p.Value * p.Value + q.Value * q.Value; double Third => Two - 2 * p.Value * q.Value * (turn.Value == 90 ? 0 : Math.Cos(turn.Value * Math.PI / 180));
        protected override Cell[] Measure()
        {
            string key = turn.Value < 90 ? "small" : turn.Value > 90 ? "large" : $"{Math.Min(p.Value, q.Value)} {Math.Max(p.Value, q.Value)}"; int right = done.Count(d => d.Contains(" ")); if (done.Contains(key) || turn.Value == 90 && right >= 2) { Message = key == "small" || key == "large" ? $"You have a triangle with an angle of {(key == "small" ? "less" : "more")} than 90° already. " + Missing(right) : right >= 2 ? "Two right-angled triangles are enough. " + Missing(right) : "You have this right-angled triangle already. Change a side."; return null; }
            done.Add(key); right = done.Count(d => d.Contains(" ")); Message = (key == "small" ? "Here the yellow square is smaller than the other two together. " : key == "large" ? "Here the yellow square is larger than the other two together. " : "With 90° they are equal. ") + Missing(right); return new Cell[] { turn.Value, Two, Math.Round(Third, 1), key == "small" ? "yellow is smaller" : key == "large" ? "yellow is larger" : "equal" };
        }
        string Missing(int right) => right < 2 ? "Record " + (right == 0 ? "a" : "another") + " triangle with an angle of 90°." : !done.Contains("small") ? "Now record an angle of less than 90°." : !done.Contains("large") ? "Now record an angle of more than 90°." : "All four are recorded. Answer the questions.";
        protected override void Tick(double dt)
        {
            double t = turn.Value * Math.PI / 180, a = p.Value, b = q.Value; (double x, double y) C = (0, 0), A = (a, 0), B = (b * Math.Cos(t), b * Math.Sin(t)); tri.Points = new[] { C, A, B };
            void Sq(int i, (double x, double y) u, (double x, double y) v, string size) { double dx = v.x - u.x, dy = v.y - u.y; squares[i].Points = new[] { u, v, (v.x + dy, v.y - dx), (u.x + dy, u.y - dx) }; text[i].Text = size; text[i].To((u.x + v.x + dy) / 2, (u.y + v.y - dx) / 2); }
            Sq(0, C, A, $"{a * a}"); Sq(1, B, C, $"{b * b}"); Sq(2, A, B, Exact.Num(Math.Round(Third, 1))); if (turn.Value == 90) corner.Points = new[] { (0.5, 0.0), (0.5, 0.5), (0.0, 0.5) }; else corner.Points = Plane.Round(0, 0, 0.7, 0, turn.Value); at.Text = $"{turn.Value}°"; double h = t / 2; at.To(1.35 * Math.Cos(h), 1.25 * Math.Sin(h)); plane.Fill(64, 62, 10);
        }
        void Ask()
        {
            Action See(double a, double b, double t, string h) => () => { p.Set(a); q.Set(b); turn.Set(t); Message = h; }; var (x, y, z) = Of(Random, (6, 8, 10), (5, 12, 13), (9, 12, 15), (8, 15, 17), (12, 16, 20));
            Questions.Add(Typed("Hypotenuse", 3, 2, $"The two short sides of a right-angled triangle are {x} cm and {y} cm. Calculate the hypotenuse.", Num(z, "cm"), new[] { $"`c^2 = {x}^2 + {y}^2` (Pythagoras)", $"`= {x * x} + {y * y} = {z * z}`", $"`c = sqrt({z * z}) = {z}` cm" }, See(4, 3, 90, "Which area does the yellow square have? How long is its side?"), S("added-the-sides", (x + y).ToString(), "Add the squares of the sides, and not the sides."), S("no-root", (z * z).ToString(), "That is the area of the square. Its side is the square root.")));
            var (a2, b2, c2) = Of(Random, (7, 24, 25), (10, 24, 26), (15, 20, 25), (16, 30, 34), (5, 12, 13)); Questions.Add(Typed("A short side", 3, 2, $"The hypotenuse of a right-angled triangle is {c2} cm, and another side is {b2} cm. Calculate the third side.", Num(a2, "cm"), new[] { $"`a^2 = {c2}^2 - {b2}^2` (Pythagoras)", $"`= {c2 * c2} - {b2 * b2} = {a2 * a2}`", $"`a = sqrt({a2 * a2}) = {a2}` cm" }, See(4, 3, 90, "The yellow square minus the blue square leaves the green one."), S("subtracted-the-sides", (c2 - b2).ToString(), "Subtract the squares of the sides, and not the sides."), S("added-the-squares", Exact.Root(c2 * c2 + b2 * b2), "The hypotenuse is the longest side, so here you subtract.")));
            int u = From(Random, 2, 6), v = From(Random, 2, 7); while (u == v || Exact.Surd(u * u + v * v).inside == 1) v = From(Random, 2, 7); int s = u * u + v * v; var surd = Reply.Exact($"sqrt({s})"); surd.Hint = "√…"; surd.Keys = new[] { "√", "(", ")" }; Questions.Add(Typed("Leave the answer as a root", 2, 3, $"The two short sides of a right-angled triangle are {u} cm and {v} cm. Calculate the hypotenuse. Leave your answer as a square root.", surd, new[] { $"`c^2 = {u * u} + {v * v} = {s}`", $"`c = sqrt({s})` cm" }, See(Math.Min(5, u), Math.Min(5, v), 90, "The side of a square with area 20 is `sqrt(20)`."), S("no-root", s.ToString(), "That is `c^2`. Take the square root."), S("added-the-sides", (u + v).ToString(), "`sqrt(a^2 + b^2)` is not `a + b`.")));
            var (k, l, m) = Of(Random, (6, 8, 10), (9, 12, 15), (8, 15, 17), (10, 24, 26)); bool yes = Random.Next(2) == 0; if (!yes) m += Of(Random, -1, 1); Questions.Add(Pick("Is it a right angle", 3, 3, $"A triangle has sides of {k} cm, {l} cm and {m} cm. Does it have a right angle?", $"`{k}^2 + {l}^2 = {k * k + l * l}`, and `{m}^2 = {m * m}`.", See(4, 3, yes ? 90 : 95, "Compare the squares of the two short sides with the square of the longest side."), yes ? $"Yes, because `{k}^2 + {l}^2 = {m}^2`" : $"No, because `{k}^2 + {l}^2` is not `{m}^2`", (yes ? $"No, because `{k} + {l}` is not {m}" : "Yes, because it has three different sides", "Compare the squares of the sides."), (yes ? "No, because the sides are all different" : $"Yes, because `{k} + {l} > {m}`", "That is true for many triangles. Compare the squares of the sides.")));
            Questions.Add(Pick("When may you use it", 1, 1, "When may you use the theorem of Pythagoras?", "In your table, the areas were equal only with an angle of 90°.", See(4, 3, 60, "Look at the three areas. Are they equal?"), "Only in a right-angled triangle", ("In every triangle", "Look at the rows with other angles in your table."), ("Only if all the sides are whole numbers", "A side can also be `sqrt(20)` cm long.")));
        }
    }
}
