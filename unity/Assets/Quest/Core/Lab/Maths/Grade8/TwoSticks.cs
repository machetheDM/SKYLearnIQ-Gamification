using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>Two sticks that cross, with a string around their ends. How they cross decides which quadrilateral the string makes.</summary>
    public class TwoSticks : Grade8Activity
    {
        static readonly string[] Kinds = { "parallelogram", "rectangle", "rhombus", "kite" }; string[] tasks; int at; readonly HashSet<int> kept = new HashSet<int>(); LabSlider half1, half2, length, turn; G8Figure f; readonly EuclidLength[] side = new EuclidLength[4]; static readonly string[] Sides = { "AB", "BC", "CD", "DA" }, At4 = { "DAB", "ABC", "BCD", "CDA" };
        public G8Figure Figure => f;
        public override string Id => "g8-two-sticks";
        public override string Title => "Two sticks and a string";
        public override string Topic => Grade8Topic.Shapes;
        public override string Aim => "See which quadrilateral you get when two diagonals cross in different ways.";
        public override string[] Method => new[] { "Two sticks AC and BD cross at O. A string goes around their ends, and makes a quadrilateral.", "Move the sticks until the string makes the figure in the task.", "Record it. Look how the sticks cross.", "Make four figures, and then answer the questions." };
        public override string Model => "The lengths are rounded off to one decimal, and the angles to whole degrees.";
        public override string[] DataSheet => new[] { "Parallelogram: opposite sides parallel and equal, opposite angles equal.", "Rectangle: a parallelogram with right angles.", "Rhombus: a parallelogram with four equal sides.", "Square: a rectangle with four equal sides.", "Kite: two pairs of equal sides next to each other.", "Trapezium: one pair of parallel sides." };
        protected override void Build()
        {
            Scene.Room = "EuclidKiteShop"; tasks = Kinds.OrderBy(_ => Random.Next()).ToArray(); f = new G8Figure(Scene, -4.6, 4.6, -3.7, 3.7); f.Pin("A", -3, 0).Pin("B", 0, -2).Pin("C", 3, 0).Pin("D", 0, 2).Pin("O", 0, 0); f.Line("AC", 0, EuclidBoard.Amber).Line.Pixels = 6; f.Line("BD", 0, EuclidBoard.Amber).Line.Pixels = 6; f.Line("ABCDA", 0, EuclidBoard.Blue);
            for (int i = 0; i < 4; i++) { string s = Sides[i], g = At4[i]; var l = f.Board.Length(f[s[0]], f[s[1]], () => Exact.Num(Math.Round(Len(s), 1)), EuclidBoard.Blue); l.Other = true; side[i] = l; var v = f.Angle(g, EuclidBoard.Green, () => ""); v.Reach = 16; v.Square = true; }
            half1 = Slider("half1", "AO, the first part of stick AC", 1, 5, 0.5, 2); half2 = Slider("half2", "BO, the first part of stick BD", 1, 5, 0.5, 1.5); length = Slider("length", "Length of stick BD", 3, 6, 0.5, 5); turn = Slider("turn", "Angle between the sticks", 40, 90, 5, 70, "°"); length.Changed = () => half2.Value = Math.Min(half2.Value, length.Value - 0.5); half2.Changed = () => half2.Value = Math.Min(half2.Value, length.Value - 0.5);
            Button("next", "Next figure", () => { at++; Say(); }, true).Visible = () => kept.Contains(at) && at < 3; Read("Your figure", () => Name); Read("Angles", () => string.Join(" ", At4.Select(g => $"{Math.Round(f.Size(g))}°"))); Read("AO and OC", () => $"{Exact.Num(half1.Value)} and {Exact.Num(6 - half1.Value)}"); Read("BO and OD", () => $"{Exact.Num(half2.Value)} and {Exact.Num(length.Value - half2.Value)}");
            Table.Columns = new[] { new Column("Figure"), new Column("Halve each other"), new Column("Equally long"), new Column("Cross at 90°") }; Table.Needed = 4; Say(); Ask();
        }
        double Len(string s) => EuclidBoard.Length(f[s[0]].At, f[s[1]].At); bool H1 => half1.Value == 3; bool H2 => half2.Value * 2 == length.Value; bool Same => length.Value == 6; bool Square => turn.Value == 90;
        public string Name => H1 && H2 ? Square && Same ? "square" : Square ? "rhombus" : Same ? "rectangle" : "parallelogram" : Square && (H1 || H2) ? "kite" : Math.Abs(half1.Value * (length.Value - half2.Value) - half2.Value * (6 - half1.Value)) < 1e-9 || Math.Abs(half1.Value * half2.Value - (6 - half1.Value) * (length.Value - half2.Value)) < 1e-9 ? "trapezium" : "no special name";
        void Say() => Message = $"Figure {at + 1}: make a {tasks[at]}. " + new Dictionary<string, string> { ["parallelogram"] = "Its opposite sides are equal, but it has no right angles.", ["rectangle"] = "Its opposite sides are equal, and all its angles are 90°.", ["rhombus"] = "All four sides are equal, but it has no right angles.", ["kite"] = "It has two pairs of equal sides next to each other." }[tasks[at]];
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this already."; return null; } if (Name != tasks[at]) { Message = Name == "square" ? $"This is a square. It is a special {(tasks[at] == "kite" ? "figure" : tasks[at])}, but make one that is not a square." : tasks[at] == "kite" ? "For a kite, one stick must cut the other one in half, at 90°." : !(H1 && H2) ? "The opposite sides are not equal yet. Where must the sticks cross?" : tasks[at] == "rectangle" ? "The angles are not 90° yet. Compare the lengths of the sticks." : tasks[at] == "rhombus" ? "The four sides are not equal yet. Change the angle between the sticks, or a length." : "This is a special parallelogram. Make one without right angles and without four equal sides."; return null; }
            kept.Add(at); Message = at < 3 ? "Recorded. Make the next figure." : "Four figures are made. Compare the columns of your table."; string Yes(bool v) => v ? "yes" : "no"; return new Cell[] { Name, Yes(H1 && H2), Yes(Same), Yes(Square) };
        }
        protected override void Tick(double dt) { double t = turn.Value * Math.PI / 180, o = half1.Value - 3; double b = half2.Value, d = length.Value - b; double c = Math.Cos(t), s = Math.Sin(t), m = (d - b) / 2; f.Pin("A", -3, -m * s).Pin("C", 3, -m * s).Pin("O", o, -m * s, 45).Pin("D", o + d * c, d * s - m * s).Pin("B", o - b * c, -b * s - m * s); f.Update(); }
        void Ask()
        {
            Action See(double h, double h2, double l, double g, string say) => () => { half1.Value = h; length.Value = l; half2.Value = h2; turn.Value = g; Message = say; };
            int a = From(Random, 52, 84); Questions.Add(Typed("Angles of a parallelogram", 2, 2, $"ABCD is a parallelogram with `hat(A) = {a}°`. Calculate `hat(B)`.", Num(180 - a, "degrees"), new[] { $"`AD || BC`, so `hat(A) + hat(B) = 180°` ({Why.CoInt("`AD || BC`")})", $"`hat(B) = 180° - {a}° = {180 - a}°`" }, See(3, 2.5, 5, 60, "Compare two angles next to each other."), S("made-equal", a.ToString(), "Opposite angles are equal. A and B lie next to each other.")));
            int x = From(Random, 3, 9), k = From(Random, 3, 5), m = From(Random, 2, 8), n = (k - 1) * x - m; while (n < 1) { m--; n++; } Questions.Add(Typed("Equation from equal sides", 3, 3, $"PQRS is a parallelogram. `PQ = {k}x - {m}` and `RS = x + {n}`, both in centimetres. Calculate `x`.", Num(x), new[] { $"`{k}x - {m} = x + {n}` ({Why.ParmSides})", $"`{k - 1}x = {n + m}`", $"`x = {x}`" }, See(3, 2.5, 5, 60, "How are the opposite sides of a parallelogram related?"), S("sign", new Fraction(n - m, k - 1).ToString(), $"Add {m} on both sides.")));
            int p = From(Random, 5, 14); Questions.Add(Typed("Sides of a rhombus", 1, 1, $"One side of a rhombus is {p} cm long. What is its perimeter?", Num(4 * p, "cm"), new[] { $"`4 * {p} = {4 * p}` cm" }, See(3, 2, 4, 90, "How many sides of a rhombus are equal?"), S("two-sides", (2 * p).ToString(), "All four sides of a rhombus are equal.")));
            int q, r; do { q = From(Random, 60, 110); r = From(Random, 40, 90); } while ((360 - q - r) % 2 != 0 || (360 - q - r) / 2 > 130 || q == r); Questions.Add(Typed("Angles of a kite", 3, 3, $"ABCD is a kite with `AB = AD` and `CB = CD`. `hat(A) = {q}°` and `hat(C) = {r}°`. Calculate `hat(B)`.", Num((360 - q - r) / 2, "degrees"), new[] { "`hat(B) = hat(D)` in a kite", $"`2 hat(B) = 360° - {q}° - {r}° = {360 - q - r}°` ({Why.QuadSum})", $"`hat(B) = {(360 - q - r) / 2}°`" }, See(2, 2, 4, 90, "Which two angles of a kite are equal?"), S("did-not-halve", (360 - q - r).ToString(), "That is the sum of the two equal angles."), S("used-180", new Fraction(Math.Abs(180 - q - r), 2).ToString(), "The angles of a quadrilateral make 360°.")));
            Questions.Add(Pick("Name the quadrilateral", 1, 1, "The diagonals of a quadrilateral halve each other, and they are equally long. They don't cross at 90°. Which figure is it?", "Diagonals that halve each other make a parallelogram. Equal diagonals make its angles 90°.", See(3, 3, 6, 60, "Look at the four angles."), "A rectangle", ("A rhombus", "The diagonals of a rhombus cross at 90°."), ("A kite", "The diagonals of a kite cross at 90°."), ("A square", "The diagonals of a square also cross at 90°.")));
            Questions.Add(Pick("Every square is a rhombus", 1, 2, "Is every square also a rhombus?", "A rhombus is a parallelogram with four equal sides, and every square has those.", See(3, 3, 6, 90, "What does a figure need to be a rhombus?"), "Yes, it has four equal sides", ("No, a rhombus has no right angles", "A rhombus may have right angles. What must it have?"), ("No, they have different names", "One figure can have more than one name.")));
        }
    }
}
