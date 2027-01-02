using System;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>The questions of Paper 2: geometry, measurement, data and chance.</summary>
    public static partial class Grade9Bank
    {
        static void PaperTwo()
        {
            LinesTwo(); ShapesTwo(); MeasurementTwo(); DataTwo(); ChanceTwo(); ObjectsTwo(); TransformationsTwo();
        }

        static void LinesTwo()
        {
            Of(Grade9Maths.Lines, "angle-detective");
            Add("vertically-opposite", "Vertically opposite angles", 1, r =>
            {
                int a = r.N(8, 15) * 4 + r.N(1, 3); if (a > 80 && a < 100) return null;
                return T("In the picture, two straight lines cross. Calculate `x`.", a, "Vertically opposite angles are equal.", (180 - a, "That is the angle next to it. The two marked angles lie OPPOSITE each other."), (90 - a < 0 ? a - 45 : 90 - a, "These angles don't make a right angle together."), (360 - a, "")).In("°")
                    .Look(f => { double t = a * Math.PI / 360, c = 4.2 * Math.Cos(t), s = Math.Min(3.3, 4.2 * Math.Sin(t)); c = s / Math.Tan(t); f.Pin("A", -c, s); f.Pin("B", c, -s); f.Pin("C", -c, -s); f.Pin("D", c, s); f.Pin("O", 0, 0); f.Line("AOB"); f.Line("COD"); f.Angle("AOC", a + "°"); f.Angle("BOD", "`x`", EuclidBoard.Red); });
            });
            Add("corresponding", "Corresponding angles", 1, r =>
            {
                int a = r.N(48, 76);
                return T("In the picture, AB ∥ CD. Calculate `x`.", a, "Corresponding angles are equal, because AB ∥ CD.", (180 - a, "Both angles lie above and to the right of a crossing. They are equal."), (90 - a, "These angles don't make a right angle together."), (a / 2, "")).In("°").Look(f => f.Streets(a, true, ("EGB", a + "°", false), ("GHD", "`x`", true)));
            });
            Add("alternate", "Alternate angles", 1, r =>
            {
                int a = r.N(48, 76);
                return T("In the picture, AB ∥ CD. Calculate `x`.", a, "Alternate angles are equal, because AB ∥ CD.", (180 - a, "The two angles make a Z, so they are equal."), (90 - a, "These angles don't make a right angle together."), (2 * a, "")).In("°").Look(f => f.Streets(a, true, ("AGH", a + "°", false), ("GHD", "`x`", true)));
            });
            Add("co-interior", "Co-interior angles", 1, r =>
            {
                int a = r.N(48, 76);
                return T("In the picture, AB ∥ CD. Calculate `x`.", 180 - a, $"Co-interior angles add up to 180°, because AB ∥ CD: `180° - {a}° = {180 - a}°`.", (a, "These two angles lie on the same side between the parallel lines. They are not equal."), (90 - a, "Co-interior angles add up to 180°, and not to 90°."), (360 - a, "")).In("°").Look(f => f.Streets(a, true, ("GHD", a + "°", false), ("BGH", "`x`", true)));
            });
            Add("name-the-pair", "Names of pairs of angles", 1, r =>
            {
                int kind = r.N(0, 2), a = r.N(50, 74); string[] names = { "Corresponding angles", "Alternate angles", "Co-interior angles" }, why = { "They have the same place at the two crossings.", "They lie between the lines, on different sides of EF.", "They lie between the lines, on the same side of EF." };
                var wrong = names.Where((_, i) => i != kind).Select(n => (n, why[kind])).Append(("Vertically opposite angles", "Those lie at ONE crossing.")).ToArray();
                return C("In the picture, AB ∥ CD. What do we call the two marked angles?", names[kind], why[kind], wrong).Look(f => f.Streets(a, true, (kind == 0 ? "EGB" : kind == 1 ? "AGH" : "BGH", "`p`", false), ("GHD", "`q`", true)));
            });
            Add("lines-parallel-or-not", "Are the lines parallel?", 3, r =>
            {
                int a = r.N(55, 75), off = r.One(-3, -2, 2, 3);
                return C($"In the picture, two co-interior angles are {a}° and {180 - a + off}°. Are AB and CD parallel?", $"No, because the two angles add up to {180 + off}°", "Co-interior angles must add up to 180° when the lines are parallel.", ("Yes, because the lines look parallel", "Calculate. A picture can mislead you."), ("No, because the two angles are not equal", "Co-interior angles needn't be equal."), ("Yes, because the angles lie between the two lines", "Any two lines have angles between them. Add the two angles."))
                    .Look(f => f.Streets(a, false, ("GHD", a + "°", false), ("BGH", 180 - a + off + "°", false)));
            });
            Add("x-from-co-interior", "An equation from two angles", 3, r =>
            {
                int x = r.N(20, 34), p = r.N(2, 3), a = r.N(1, 4) * 5, one = p * x - a, two = 180 - one, b = two - x; if (one < 45 || one > 75 || b < 5) return null;
                return T("In the picture, AB ∥ CD. Calculate `x`.", x, $"Co-interior angles add up to 180°: `{p}x - {a}° + x + {b}° = 180°`, so `{p + 1}x = {180 + a - b}°`.", (new Fraction(a + b, p - 1), "These two angles are not equal. They add up to 180°."), (one, "That is the size of one of the angles, and not `x`."), (new Fraction(90 + a - b, p + 1), "Co-interior angles add up to 180°.")).In("°")
                    .Look(f => f.Streets(one, true, ("GHD", $"`{p}x - {a}°`", false), ("BGH", $"`x + {b}°`", false)));
            });
            Add("straight-line", "Angles on a straight line", 1, r =>
            {
                int a = r.N(25, 80), b = r.N(25, 80), x = 180 - a - b;
                return T($"Three angles next to each other make a straight line. Two of them are {a}° and {b}°. Calculate the third angle.", x, $"`180° - {a}° - {b}° = {x}°`", (360 - a - b, "Angles on a straight line add up to 180°, and not to 360°."), (a + b, "Subtract them from 180°."), (180 - a, "There are three angles.")).In("°");
            });
            Add("around-a-point", "Angles around a point", 2, r =>
            {
                int x = r.N(20, 35), k = r.N(2, 3), a = 360 - (k + 1) * x; if (a > 260) return null;
                return T($"Three angles around a point are `x`, `{k}x` and {a}°. Calculate `x`.", x, $"`x + {k}x + {a}° = 360°`, so `{k + 1}x = {360 - a}°`.", (new Fraction(Math.Abs(180 - a), k + 1), "Angles around a point add up to 360°."), (k * x, "That is the second angle."), (360 - a, $"That is `{k + 1}x`.")).In("°");
            });
        }

        static void ShapesTwo()
        {
            Of(Grade9Maths.Shapes, "triangle-corners");
            Add("triangle-sum", "The third angle of a triangle", 1, r =>
            {
                int a = r.N(25, 80), b = r.N(25, 80), x = 180 - a - b;
                return T($"Two angles of a triangle are {a}° and {b}°. Calculate the third angle.", x, $"`180° - {a}° - {b}° = {x}°`", (a + b, "Subtract them from 180°."), (360 - a - b, "The angles of a triangle add up to 180°."), (180 - b, "Subtract both angles.")).In("°");
            });
            Add("exterior-angle", "Exterior angle of a triangle", 2, r =>
            {
                int a = r.N(38, 65), c = r.N(40, 75), b = 180 - a - c; if (b < 35 || b > 85 || a == c) return null;
                return T("In the picture, D lies on AB produced. Calculate `x`.", a + c, $"The exterior angle is the sum of the two angles at A and C: `{a}° + {c}° = {a + c}°`.", (b, "That is the angle INSIDE the triangle at B."), (180 - a, "Use the angle at C too."), (Math.Abs(a - c), "Add the two angles.")).In("°").Look(f => { f.Triangle(a, b, true); f.Angle("BAC", a + "°"); f.Angle("ACB", c + "°"); f.Angle("CBD", "`x`", EuclidBoard.Red); });
            });
            Add("isosceles-base", "Base angles of an isosceles triangle", 2, r =>
            {
                int b = r.N(41, 74), top = 180 - 2 * b;
                return T("In the picture, AC = BC. Calculate `x`.", b, $"The angles opposite the equal sides are equal: `(180° - {top}°)/2 = {b}°`.", (180 - top, "Two equal angles share this size."), (top, "The angle at C is not one of the two equal angles."), (Math.Abs(90 - top), "")).In("°").Look(f => { f.Triangle(b, b, false); f.Angle("ACB", top + "°"); f.Angle("BAC", "`x`", EuclidBoard.Red); f.Strokes("AC"); f.Strokes("BC"); });
            });
            Add("triangle-equation", "Angles of a triangle with x", 2, r =>
            {
                var (p, q) = r.One((2, 3), (1, 2), (2, 6), (3, 5), (4, 5), (3, 6), (2, 7), (1, 4)); int s = 1 + p + q, x = 180 / s; if (180 % s != 0) return null;
                return T($"The angles of a triangle are `x`, `{Sum((p, "x"))}` and `{q}x`. Calculate `x`.", x, $"`{s}x = 180°`", (360 / s, "The angles of a triangle add up to 180°."), (q * x, "That is the largest angle."), (60, "The angles are not equal.")).In("°");
            });
            Add("kinds-of-triangles", "Name a triangle", 1, r =>
            {
                var (a, b, c, name, why) = r.One((40, 40, 100, "Obtuse-angled and isosceles", "One angle is larger than 90°, and two angles are equal."), (45, 45, 90, "Right-angled and isosceles", "One angle is 90°, and two angles are equal."), (50, 65, 65, "Acute-angled and isosceles", "All angles are smaller than 90°, and two angles are equal."), (30, 60, 90, "Right-angled and scalene", "One angle is 90°, and no two angles are equal."), (25, 35, 120, "Obtuse-angled and scalene", "One angle is larger than 90°, and no two angles are equal."));
                var all = new[] { "Obtuse-angled and isosceles", "Right-angled and isosceles", "Acute-angled and isosceles", "Right-angled and scalene", "Obtuse-angled and scalene" };
                return C($"The angles of a triangle are {a}°, {b}° and {c}°. What kind of triangle is it?", name, why, r.Mix(all.Where(x => x != name).ToArray()).Take(3).Select(x => (x, "Look at the largest angle first, and then ask if two angles are equal.")).ToArray());
            });
            Of(Grade9Maths.Shapes, "crossed-sticks");
            Add("quadrilateral-sum", "The fourth angle of a quadrilateral", 1, r =>
            {
                int a = r.N(60, 110), b = r.N(60, 110), c = r.N(60, 110), x = 360 - a - b - c; if (x < 40 || x > 150) return null;
                return T($"Three angles of a quadrilateral are {a}°, {b}° and {c}°. Calculate the fourth angle.", x, $"`360° - {a + b + c}° = {x}°`", (a + b + c - 180, "The angles of a quadrilateral add up to 360°."), (a + b + c, "Subtract this from 360°."), (x + 10, "")).In("°");
            });
            Add("parallelogram-angle", "Angles of a parallelogram", 2, r =>
            {
                int a = r.N(48, 82); bool next = r.N(0, 2) > 0;
                return T($"ABCD is a parallelogram with `hat(A) = {a}°`. Calculate `hat({(next ? "B" : "C")})`.", next ? 180 - a : a, next ? "AD ∥ BC, so `hat(A)` and `hat(B)` are co-interior angles. They add up to 180°." : "Opposite angles of a parallelogram are equal.", (next ? a : 180 - a, next ? "Only OPPOSITE angles are equal. A and B lie next to each other." : "A and C lie opposite each other."), (90 - a, ""), (360 - 2 * a, "That is two angles together.")).In("°");
            });
            Add("rhombus-diagonal", "A diagonal of a rhombus", 3, r =>
            {
                int half = r.N(24, 39);
                return T($"ABCD is a rhombus, and `A hat(B) D = {half}°`. Calculate `hat(A)`.", 180 - 2 * half, $"The diagonal BD halves `hat(B)`, so `hat(B) = {2 * half}°`, and `hat(A) = 180° - {2 * half}°`.", (180 - half, $"`A hat(B) D` is only HALF of `hat(B)`."), (2 * half, "That is `hat(B)`. A and B lie next to each other."), (90 - half, "")).In("°");
            });
            Add("diagonals", "Diagonals of special quadrilaterals", 2, r =>
            {
                var facts = new[] { ("Rectangle", "halve each other and are equally long, but don't cross at 90°"), ("Rhombus", "halve each other and cross at 90°, but are not equally long"), ("Square", "halve each other, cross at 90° and are equally long"), ("Kite", "cross at 90°, but only ONE of them is cut in half") }; int i = r.N(0, 3);
                return C($"The diagonals of a quadrilateral {facts[i].Item2}. What is it?", facts[i].Item1, $"These are the facts about the diagonals of a {facts[i].Item1.ToLowerInvariant()}.", facts.Where((_, k) => k != i).Select(x => (x.Item1, $"The diagonals of a {x.Item1.ToLowerInvariant()} {x.Item2}.")).ToArray());
            });
            Add("name-quadrilateral", "Name a quadrilateral", 1, r =>
            {
                var all = new[] { ("Trapezium", "has only one pair of parallel sides"), ("Rhombus", "has four equal sides, and no angle of 90°"), ("Kite", "has two pairs of equal sides next to each other, and no parallel sides"), ("Rectangle", "has four angles of 90°, and is twice as long as it is wide") }; int i = r.N(0, 3);
                return C($"Which quadrilateral {all[i].Item2}?", all[i].Item1, $"A {all[i].Item1.ToLowerInvariant()} {all[i].Item2}.", all.Where((_, k) => k != i).Select(x => (x.Item1, $"A {x.Item1.ToLowerInvariant()} {x.Item2}.")).ToArray());
            });
            Of(Grade9Maths.Shapes, "twin-triangles");
            Add("congruent-case", "Choose the case of congruence", 2, r =>
            {
                var all = new[]
                {
                    ("SSS", "`AB = DE`, `BC = EF` and `AC = DF`", "Three pairs of sides are equal."), ("SAS", "`AB = DE`, `hat(B) = hat(E)` and `BC = EF`", "The equal angle lies BETWEEN the two equal sides."), ("AAS", "`hat(A) = hat(D)`, `hat(B) = hat(E)` and `BC = EF`", "Two pairs of angles and one pair of sides are equal."),
                    ("RHS", "`hat(B) = hat(E) = 90°`, `AC = DF` and `AB = DE`", "The right angle, the hypotenuse and one more side are equal.")
                };
                int i = r.N(0, 3); return C($"In `tri ABC` and `tri DEF`, {all[i].Item2}. Why are the triangles congruent?", all[i].Item1, all[i].Item3, all.Where((_, k) => k != i).Select(x => (x.Item1, "Count the pairs: how many sides, and how many angles?")).ToArray());
            });
            Add("congruent-partner", "Partners in congruent triangles", 1, r =>
            {
                var (one, two) = r.One(("ABC", "PQR"), ("KLM", "DEF"), ("PQR", "TSV"), ("DEF", "RST")); var (i, j) = r.One((0, 1), (1, 2), (0, 2)); string S(string n, int a, int b) => $"{n[a]}{n[b]}"; var other = new[] { (0, 1), (1, 2), (0, 2) }.Where(x => x != (i, j)).ToArray();
                return C($"`tri {one} == tri {two}`. Which side is as long as {S(one, i, j)}?", S(two, i, j), "The order of the letters shows the partners.", (S(two, other[0].Item1, other[0].Item2), "Use the order of the letters: first with first, second with second."), (S(two, other[1].Item1, other[1].Item2), "Use the order of the letters: first with first, second with second."), (S(one, other[0].Item1, other[0].Item2), "That side is in the same triangle."));
            });
            Of(Grade9Maths.Shapes, "scaled-triangles");
            Add("similar-side", "A side of similar triangles", 2, r =>
            {
                int ab = r.N(3, 8), bc = r.N(3, 9), num = r.One(2, 3, 5), den = num == 2 ? 1 : 2; if (ab == bc || ab * num % den != 0 || bc * num % den != 0) return null; int de = ab * num / den, ef = bc * num / den;
                return T($"`tri ABC ||| tri DEF`, with AB = {ab} cm, BC = {bc} cm and DE = {de} cm. Calculate EF.", ef, $"`EF/BC = DE/AB`, so `EF = {bc} xx {de}/{ab} = {ef}`.", (bc + de - ab, "Similar triangles have equal RATIOS, and not equal differences."), (Num((double)bc * ab / de, 2), "You divided by the scale factor. `tri DEF` is the larger one."), (de, "")).In("cm");
            });
            Add("similar-sizes", "Which triangles are similar", 2, r =>
            {
                var (a, b, c) = r.One((3, 4, 6), (4, 5, 6), (3, 5, 7), (2, 4, 5)); int k = r.N(2, 4); string W(int x, int y, int z) => $"{x} cm, {y} cm and {z} cm";
                return C($"The sides of a triangle are {W(a, b, c)}. Which sides belong to a SIMILAR triangle?", W(a * k, b * k, c * k), $"Each side is {k} times as long.", (W(a + k, b + k, c + k), $"{k} was added to every side. Similar triangles need the same RATIO."), (W(a * k, b * k, c * k + k), "Two ratios are equal, but the third one is different."), (W(a * 2, b * 3, c * 4), "Every side has its own factor here."));
            });
            Add("similar-angles", "Angles of similar triangles", 2, r =>
            {
                int a = r.N(35, 75), b = r.N(35, 75), c = 180 - a - b, k = r.N(2, 4); if (a == b || b == c || a == c) return null;
                return T($"`tri ABC ||| tri PQR`, and the sides of `tri PQR` are {k} times as long. `hat(A) = {a}°` and `hat(B) = {b}°`. Calculate `hat(R)`.", c, $"R is the partner of C, and the angles are equal: `180° - {a}° - {b}° = {c}°`.", (k * c > 180 ? 180 - c : k * c, "An enlargement changes the sides, and not the angles."), (a, "R is the partner of C."), (b, "R is the partner of C.")).In("°");
            });
        }

        static void MeasurementTwo()
        {
            Of(Grade9Maths.Measurement, "measure-shapes");
            Add("hypotenuse", "Calculate the hypotenuse", 1, r =>
            {
                var (a, b, c) = r.Triple(); return T($"The two short sides of a right-angled triangle are {a} cm and {b} cm. Calculate the hypotenuse.", c, $"`{a}^2 + {b}^2 = {c * c}`, and `sqrt({c * c}) = {c}`.", (a + b, "Add the SQUARES of the sides, and then take the root."), (c * c, "Take the root."), (Num((a * a + b * b) / 2.0), "")).In("cm");
            });
            Add("short-side", "Calculate a short side with Pythagoras", 2, r =>
            {
                var (a, b, c) = r.One((3, 4, 5), (6, 8, 10), (5, 12, 13), (8, 15, 17)); var (ladder, wall) = (c, b);
                return T($"A ladder of {ladder} m leans against a wall and reaches {wall} m high. How far from the wall does it stand on the ground?", a, $"`{c}^2 - {b}^2 = {a * a}`, and `sqrt({a * a}) = {a}`.", (c - b, "Subtract the SQUARES, and then take the root."), (a * a, "Take the root."), (Num(Math.Sqrt(c * c + b * b), 1), "The ladder is the longest side, so subtract.")).In("m");
            });
            Add("right-angled-or-not", "Test if a triangle is right-angled", 2, r =>
            {
                var (a, b, c) = r.Triple(); var (p, q, s) = r.One((4, 5, 6), (5, 6, 8), (4, 6, 7)); var (t, u, v) = r.One((6, 7, 9), (7, 8, 10), (2, 3, 4)); int k = r.N(2, 4); string W(int x, int y, int z) => $"{x} cm, {y} cm and {z} cm";
                return C("Which three sides make a right-angled triangle?", W(a, b, c), $"`{a}^2 + {b}^2 = {a * a + b * b} = {c}^2`", (W(p, q, s), $"`{p}^2 + {q}^2 = {p * p + q * q}`, but `{s}^2 = {s * s}`."), (W(t, u, v), $"`{t}^2 + {u}^2 = {t * t + u * u}`, but `{v}^2 = {v * v}`."), (W(5 * k, 5 * k, 5 * k), "All three angles of this triangle are 60°."));
            });
            Add("area-trapezium", "Area of a trapezium", 2, r =>
            {
                int a = r.N(4, 9), b = a + r.N(2, 6), h = 2 * r.N(2, 5);
                return T($"The parallel sides of a trapezium are {a} cm and {b} cm long, and they are {h} cm apart. Calculate its area.", (a + b) * h / 2, $"`1/2 ({a} + {b}) xx {h} = {(a + b) * h / 2}`", ((a + b) * h, "Don't forget the half."), (a * b * h / 2, "ADD the two parallel sides."), (a * h, "Use both parallel sides.")).In("cm²");
            });
            Add("area-triangle", "Area of a triangle", 1, r =>
            {
                var (a, b, c) = r.Triple();
                return T($"A right-angled triangle has sides of {a} cm, {b} cm and {c} cm. Calculate its area.", a * b / 2, $"The base and the height are the two sides at the right angle: `1/2 xx {a} xx {b} = {a * b / 2}`.", (a * b, "That is a whole rectangle."), (a + b + c, "That is the perimeter."), (Num(b * c / 2.0), "The hypotenuse is not the height.")).In("cm²");
            });
            Add("square-units", "Change square units", 2, r =>
            {
                int a = r.N(2, 9); bool km = r.N(0, 1) == 0;
                return km ? T($"How many square metres are in {a} km²?", a * 1000000, $"1 km² is 1 000 m by 1 000 m, so it is 1 000 000 m².", (a * 1000, "That is right for a LENGTH. An area has two sides."), (a * 100, ""), (a * 10000, "")).In("m²")
                    : T($"How many square centimetres are in {a} m²?", a * 10000, $"1 m² is 100 cm by 100 cm, so it is 10 000 cm².", (a * 100, "That is right for a LENGTH. An area has two sides."), (a * 1000, ""), (a * 1000000, "")).In("cm²");
            });
            Add("square-area-to-perimeter", "From the area of a square to its perimeter", 2, r =>
            {
                int s = r.N(5, 12); return T($"The area of a square is {s * s} cm². Calculate its perimeter.", 4 * s, $"Each side is `sqrt({s * s}) = {s}` cm, and `4 xx {s} = {4 * s}`.", (s, "That is one side. The perimeter has four sides."), (Num(s * s / 4.0), "First find the side: take the root of the area."), (2 * s, "")).In("cm");
            });
            Add("larger-sides", "Longer sides, larger area", 3, r =>
            {
                int k = r.N(3, 5);
                return C($"Every side of a rectangle becomes {k} times as long. What happens to its area?", $"It becomes {k * k} times as large", $"The length AND the width grow: `{k} xx {k} = {k * k}`.", ($"It becomes {k} times as large", "That is right for the perimeter. The length AND the width grow."), ($"It becomes {2 * k} times as large", "Multiply the two factors, and don't add them."), ($"It becomes {k * k * k} times as large", "That is right for a volume."));
            });
            Of(Grade9Maths.Measurement, "circle-slices");
            Add("circle-area", "Area of a circle", 1, r =>
            {
                int d = 2 * r.N(3, 10), q = d / 2;
                return T($"The DIAMETER of a circle is {d} cm. What is its area, in terms of `pi`?", $"{q * q}pi", $"The radius is {q} cm, and `pi xx {q}^2 = {q * q}pi`.", ($"{d * d}pi", "Use the radius, and not the diameter."), ($"{d}pi", "That is the circumference, in cm."), ($"{q}pi", "Square the radius.")).In("cm²");
            });
            Add("circumference", "Circumference of a circle", 1, r =>
            {
                int q = r.N(3, 12);
                return T($"The radius of a wheel is {q} dm. How far does it roll in one turn, in terms of `pi`?", $"{2 * q}pi", $"The circumference is `2pi xx {q} = {2 * q}pi`.", ($"{q}pi", "The circumference is `2pi r`."), ($"{q * q}pi", "That is the area of the circle."), ($"{2 * q}", "Don't forget `pi`.")).In("dm");
            });
        }

        static void DataTwo()
        {
            Of(Grade9Maths.Data, "data-story");
            string L(int[] d) => string.Join("; ", d);
            Add("mean", "Mean", 1, r =>
            {
                int m = r.N(6, 15), a = r.N(1, 5), b = r.N(1, 5), c = r.N(1, 4); var d = r.Mix(m - a, m + b, m - b - c, m + a, m + c); var s = d.OrderBy(x => x).ToArray(); if (s[2] == m || s[4] - s[0] == m) return null;
                return T($"Calculate the mean of these numbers: {L(d)}", m, $"The sum is {5 * m}, and `{5 * m} -: 5 = {m}`.", (s[2], "That is the median."), (5 * m, "Divide the sum by how many numbers there are."), (s[4] - s[0], "That is the range."));
            });
            Add("median-even", "Median of an even number of values", 2, r =>
            {
                int a = r.N(2, 8); var s = new[] { a, a + r.N(1, 3), 0, 0, 0, 0 }; s[2] = s[1] + r.N(1, 3); s[3] = s[2] + 2 * r.N(1, 3) - 1; s[4] = s[3] + r.N(1, 4); s[5] = s[4] + r.N(1, 6); var d = r.Mix(s); double v = (s[2] + s[3]) / 2.0, no = (d[2] + d[3]) / 2.0; if (no == v) return null;
                return T($"What is the median of these numbers? {L(d)}", v, $"In order: {L(s)}. The median lies between {s[2]} and {s[3]}.", (no, "First put the numbers in order."), (s[2], "There are two numbers in the middle."), (s[3], "There are two numbers in the middle."));
            });
            Add("range", "Range", 1, r =>
            {
                int low = -r.N(1, 6), high = r.N(8, 18); var d = r.Mix(low, high, r.N(0, 3), r.N(4, 7), r.N(1, 7));
                return T($"The temperatures at noon on five days were {string.Join("; ", d.Select(x => $"{Quest.Text.Num(x)}°C"))}. Calculate the range.", high - low, $"`{high} - ({low}) = {high - low}`", (high + low, "Subtract the smallest number. To subtract a negative number, you add."), (high, "That is the largest number."), (Math.Abs(d[4] - d[0]) == high - low ? 5 : Math.Abs(d[4] - d[0]), "Use the largest and the smallest number."));
            });
            Add("missing-value", "A missing value from the mean", 3, r =>
            {
                int m = r.N(10, 20), a = m + r.N(-4, 4), b = m + r.N(-4, 4), c = m + r.N(-4, 4), x = 4 * m - a - b - c; if (x < 2 || x == m) return null;
                return T($"The mean of four numbers is {m}. Three of the numbers are {a}, {b} and {c}. What is the fourth number?", x, $"The sum of the four numbers is `4 xx {m} = {4 * m}`, and `{4 * m} - {a + b + c} = {x}`.", (m, "The four numbers needn't be equal. Start with their sum."), (4 * m, "That is the sum of all four numbers."), (Math.Abs(a + b + c - 3 * m) == x ? 1 : Math.Abs(3 * m - a - b - c), ""));
            });
            Add("outlier-effect", "An outlier changes the mean", 2, r =>
            {
                int a = r.N(40, 60), big = 10 * r.N(30, 50);
                return C($"Nine learners get between R{a - 10} and R{a + 10} pocket money. A tenth learner gets R{big}. Which one grows the MOST because of this learner?", "The mean", "The mean uses every value, so one very large value pulls it up.", ("The median", "The median looks only at the middle of the list."), ("The mode", "The mode is the value that is there most often."), ("They all grow equally", "The median and the mode don't look at how large the largest value is."));
            });
            Add("best-graph", "Choose a graph for the data", 1, r =>
            {
                var all = new[] { ("A pie chart", "what part of a family's money goes to food, rent, transport and other things"), ("A histogram", "how many learners are 140 to 149 cm, 150 to 159 cm and 160 to 169 cm tall"), ("A broken-line graph", "how the temperature changes from hour to hour"), ("A scatter plot", "whether learners who sleep longer also get better marks") }; int i = r.N(0, 3);
                return C($"Which graph shows best {all[i].Item2}?", all[i].Item1, $"{all[i].Item1} is made for this.", all.Where((_, k) => k != i).Select(x => (x.Item1, $"{x.Item1} is best for showing {x.Item2}.")).ToArray());
            });
            Add("correlation-in-picture", "Correlation in a scatter plot", 1, r =>
            {
                int kind = r.N(0, 1); var (one, two) = kind == 0 ? r.One(("rain", "maize harvest"), ("hours of practice", "goals")) : r.One(("age of a car", "price"), ("speed", "time of the trip")); var at = Enumerable.Range(1, 9).Select(i => ((double)i, Math.Min(6.3, Math.Max(0.4, (kind == 0 ? 0.55 * i + 0.5 : 5.8 - 0.55 * i) + (r.N(0, 10) - 5) * 0.12)))).ToArray();
                return C($"What does the scatter plot in the picture show about the {one} and the {two}?", kind == 0 ? "A positive correlation" : "A negative correlation", kind == 0 ? "The points rise: more of the one goes with more of the other." : "The points fall: more of the one goes with less of the other.", (kind == 0 ? "A negative correlation" : "A positive correlation", "Look at the points from left to right. Do they rise or fall?"), ("No correlation", "The points lie close to a straight line that is not horizontal."), ("An outlier", "No point lies far away from the others."))
                    .Look(f => f.Scatter(one, two, at));
            });
            Add("pie-angle", "An angle of a pie chart", 2, r =>
            {
                int p = 5 * r.N(3, 9); return T($"In a pie chart, {p}% of the learners walk to school. How large is the angle of this slice?", p * 18 / 5, $"`{p}/100 xx 360° = {p * 18 / 5}°`", (p, "A percentage is not the number of degrees. The whole circle has 360°."), (Num(p * 1.8), "The whole circle has 360°."), (360 - p * 18 / 5, "")).In("°");
            });
            Add("population", "Sample and population", 1, r =>
            {
                var (who, all, some) = r.One(("A clinic", "all the patients of the clinic", "the 50 patients"), ("A tuck shop", "all the customers of the tuck shop", "the 50 customers"), ("A taxi rank", "all the passengers of the taxi rank", "the 50 passengers"));
                return C($"{who} wants to know how long people wait. It asks {some.Substring(4)} out of {all}. What is the POPULATION here?", char.ToUpperInvariant(all[0]) + all.Substring(1), "The population is the whole group that you want to know something about.", (char.ToUpperInvariant(some[0]) + some.Substring(1) + " that were asked", "That is the sample."), ("The time that people wait", "That is what is measured."), ("Everybody in South Africa", $"The question is only about {all}."));
            });
            Add("fair-sample", "Choose a fair sample", 2, r =>
            {
                int n = r.One(40, 50, 60);
                return C($"Zinhle wants to know which sport the learners of the school like most. Which {n} learners are the fairest sample?", $"{n} learners from all grades, drawn by lot", "Every learner has the same chance to be chosen.", ($"{n} learners at a soccer practice", "These learners probably like soccer."), ($"{n} friends of Zinhle", "Friends often like the same things."), ($"The first {n} learners who want to answer", "Learners who don't like sport may not answer."));
            });
            Add("read-bars", "Read a bar graph", 1, r =>
            {
                int each = r.One(5, 10, 20); var v = r.Mix(1, 2, 3, 4, 5).Take(4).Select(x => x * each).ToArray(); int all = v.Sum(); if (v[0] <= v[1]) return null;
                return T("The bar graph in the picture shows how learners come to school. How many MORE learners walk than come by taxi?", v[0] - v[1], $"`{v[0]} - {v[1]} = {v[0] - v[1]}`", (v[0], "That is how many walk. How many MORE is that?"), (v[0] + v[1], "How many MORE means: subtract."), (v[0] / each - v[1] / each, "Read the numbers on the axis, and don't count the lines."))
                    .Look(f => f.Bars("learners", each, ("walk", v[0]), ("taxi", v[1]), ("bus", v[2]), ("bicycle", v[3])));
            });
        }

        static void ChanceTwo()
        {
            Of(Grade9Maths.Chance, "many-tries");
            Add("one-event", "Probability from counting", 1, r =>
            {
                int a = r.N(2, 6), b = r.N(2, 6), c = r.N(1, 5), n = a + b + c;
                return T($"A bag holds {a} red, {b} blue and {c} green beads. You take one without looking. What is the probability that it is red?", new Fraction(a, n), $"{a} of the {n} beads are red.", (new Fraction(a, b + c), "Count ALL the beads at the bottom, the red ones too."), (new Fraction(1, 3), "There are three colours, but not the same number of each."), (new Fraction(1, a), ""));
            });
            Add("not-event", "Probability that something does not happen", 2, r =>
            {
                int b = r.N(5, 12), a = r.N(1, b - 1); if (Gcd(a, b) > 1) return null;
                return T($"The probability that it rains tomorrow is `{a}/{b}`. What is the probability that it does NOT rain?", new Fraction(b - a, b), $"`1 - {a}/{b} = {b - a}/{b}`", (new Fraction(b, a), "A probability is never more than 1."), (new Fraction(-a, b), "A probability is never negative."), (new Fraction(1, b), "The two probabilities add up to 1."));
            });
            Add("relative-frequency", "Relative frequency", 1, r =>
            {
                int n = r.One(20, 40, 50), a = n / 2 + r.Signed(2, 7);
                return T($"Musa tosses a coin {n} times and gets heads {a} times. What is the RELATIVE FREQUENCY of heads?", new Fraction(a, n), $"Heads came {a} times in {n} tosses.", (new Fraction(1, 2), "That is the probability. The relative frequency is what really happened."), (new Fraction(n - a, n), "That is tails."), (new Fraction(a, n - a), "Divide by ALL the tosses."));
            });
            Add("expected-number", "How often to expect an event", 2, r =>
            {
                var (say, p) = r.One(("a 6", new Fraction(1, 6)), ("an even number", new Fraction(1, 2)), ("a number larger than 4", new Fraction(1, 3)), ("a number smaller than 5", new Fraction(2, 3))); int n = 30 * r.N(2, 10); int v = (int)(n * p.Top / p.Low);
                return T($"You roll a fair dice {n} times. About how often do you expect {say}?", v, $"The probability is `{p}`, and `{n} xx {p} = {v}`.", (n, "That is the number of all the rolls."), (v == n / 6 ? n / 2 : n / 6, "First write down the probability."), (n - v == v ? n / 4 : n - v, "That is how often it does NOT happen."));
            });
            Add("two-coins", "Two coins", 2, r =>
            {
                int kind = r.N(0, 2); var v = kind == 1 ? new Fraction(1, 2) : new Fraction(1, 4); string say = kind == 0 ? "two heads" : kind == 1 ? "one head and one tail" : "no head at all";
                return T($"You toss two coins. What is the probability of {say}?", v, "The four outcomes HH, HT, TH and TT are equally likely.", (new Fraction(1, 3), "HT and TH are two different outcomes. There are four, and not three."), (kind == 1 ? new Fraction(1, 4) : new Fraction(1, 2), "List all the outcomes: HH, HT, TH and TT."), (new Fraction(3, 4), ""));
            });
            Add("two-dice", "The sum of two dice", 3, r =>
            {
                int s = r.One(4, 5, 7, 9, 10), ways = Enumerable.Range(1, 6).Count(i => s - i >= 1 && s - i <= 6), pairs = Enumerable.Range(1, 6).Count(i => s - i >= i && s - i <= 6);
                return T($"You roll two dice and add the numbers. What is the probability that the sum is {s}?", new Fraction(ways, 36), $"{ways} of the 36 outcomes have the sum {s}.", (new Fraction(1, 11), "The sums 2 to 12 are not equally likely."), (new Fraction(pairs, 36), $"{(s == 7 ? "3 and 4" : "1 and " + (s - 1))} can come in two ways, because there are two dice.".Replace("1 and 8", "3 and 6").Replace("1 and 9", "4 and 6")), (new Fraction(ways, 12), "Two dice have `6 xx 6` outcomes."));
            });
            Add("count-outcomes", "Count all the combinations", 1, r =>
            {
                var (a, b) = r.Two(3, 6);
                return T($"A shop sells {a} kinds of bread and {b} kinds of filling. How many different sandwiches with one bread and one filling are possible?", a * b, $"Each of the {a} breads goes with each of the {b} fillings: `{a} xx {b} = {a * b}`.", (a + b, "Each bread can go with EACH filling, so multiply."), (a * b * 2, ""), (a * a, ""));
            });
            Add("two-draws", "Two draws with the bead put back", 2, r =>
            {
                int a = r.N(1, 4), b = r.N(2, 5), n = a + b; if (a == b) return null; var p = new Fraction(a, n);
                return T($"A bag holds {a} red and {b} white beads. You take a bead, put it back, and take a bead again. What is the probability that both are red?", p * p, $"`{p} xx {p} = {p * p}`", (p + p, "Multiply along the branches of the tree diagram. Don't add."), (p, "That is the probability for one draw."), (new Fraction(a, n) * new Fraction(Math.Max(1, a - 1), n - 1) == p * p ? new Fraction(1, 2) : new Fraction(a, n) * new Fraction(Math.Max(1, a - 1), n - 1), "The first bead is put back, so nothing changes for the second draw."));
            });
            Add("possible-probability", "Numbers that can be a probability", 1, r =>
            {
                int a = r.N(2, 8); return C("Which number can NOT be a probability?", M($"{a + 1}/{a}"), "A probability lies from 0 to 1.", (M("0"), "An event that is impossible has the probability 0."), (M($"0,0{a}"), "A probability can be very small."), (M($"{a * 10}%"), "A percentage from 0% to 100% is a probability."));
            });
        }

        static void ObjectsTwo()
        {
            Of(Grade9Maths.Objects, "nets-and-solids");
            Add("prism-volume", "Volume of a rectangular prism", 1, r =>
            {
                int a = r.N(4, 9), b = r.N(2, 6), h = r.N(2, 5);
                return T($"A box is {a} cm long, {b} cm wide and {h} cm high. Calculate its volume.", a * b * h, $"`{a} xx {b} xx {h} = {a * b * h}`", (2 * (a * b + a * h + b * h), "That is the surface area."), (a + b + h, "Multiply the three lengths."), (a * b, "That is only the base.")).In("cm³");
            });
            Add("prism-surface", "Surface area of a rectangular prism", 2, r =>
            {
                int a = r.N(4, 9), b = r.N(2, 6), h = r.N(2, 5), v = 2 * (a * b + a * h + b * h);
                return T($"A closed box is {a} cm long, {b} cm wide and {h} cm high. Calculate its surface area.", v, $"`2({a * b} + {a * h} + {b * h}) = {v}`", (v / 2, "Every face has a partner on the other side."), (a * b * h, "That is the volume."), (v - a * b, "The box is closed: count the lid.")).In("cm²");
            });
            Add("cube-surface", "From the volume of a cube to its surface", 3, r =>
            {
                int s = r.N(2, 6); return T($"The volume of a cube is {s * s * s} cm³. Calculate its surface area.", 6 * s * s, $"Each edge is {s} cm, because `{s}^3 = {s * s * s}`. The six faces have an area of `6 xx {s * s} = {6 * s * s}`.", (s * s, "That is ONE face."), (4 * s * s, "A cube has six faces."), (6 * s, "Square the edge to get the area of a face.")).In("cm²");
            });
            Add("cylinder-volume", "Volume of a cylinder in terms of π", 2, r =>
            {
                int q = r.N(2, 6), h = r.N(3, 10); if (h == 2) return null;
                return T($"A cylinder has a radius of {q} cm and a height of {h} cm. What is its volume, in terms of `pi`?", $"{q * q * h}pi", $"`pi xx {q}^2 xx {h} = {q * q * h}pi`", ($"{2 * q * h}pi", $"`{q}^2` is `{q} xx {q}`."), ($"{q * h}pi", "Square the radius."), ($"{4 * q * q * h}pi", "Use the radius, and not the diameter.")).In("cm³");
            });
            Add("litres", "Volume and capacity", 1, r =>
            {
                int half = r.N(3, 15); double m = half / 2.0;
                return T($"How many litres of water does a tank of {Num(m)} m³ hold?", m * 1000, "1 m³ holds 1 000 litres.", (m * 100, "1 m³ holds 1 000 litres, and not 100."), (m * 10000, ""), (m / 1000, "One litre is much smaller than a cubic metre. Multiply.")).In("litres");
            });
            Add("count-edges", "Faces, edges and vertices", 1, r =>
            {
                var (name, f, e, v) = r.One(("triangular prism", 5, 9, 6), ("square-based pyramid", 5, 8, 5), ("hexagonal prism", 8, 18, 12), ("rectangular prism", 6, 12, 8)); int what = f == v ? 1 : r.N(0, 2); int right = new[] { f, e, v }[what]; var (w1, w2) = what == 0 ? (e, v) : what == 1 ? (f, f == v ? e + 2 : v) : (f, e);
                return T($"How many {new[] { "FACES", "EDGES", "VERTICES" }[what]} does a {name} have?", right, $"A {name} has {f} faces, {e} edges and {v} vertices.", (w1, "Faces are flat sides, edges are lines, and vertices are corners."), (w2, "Faces are flat sides, edges are lines, and vertices are corners."), (right + 1, ""));
            });
            Add("euler", "The formula of Euler", 2, r =>
            {
                var (f, v) = r.One((5, 6), (7, 10), (8, 12), (7, 7), (8, 6), (10, 16)); int e = f + v - 2;
                return T($"A solid with flat faces has {f} faces and {v} vertices. How many edges does it have?", e, $"`F + V - E = 2`, so `E = {f} + {v} - 2 = {e}`.", (f + v, "The formula of Euler also has a 2."), (f + v + 2, "`E = F + V - 2`"), (f * v / 2, ""));
            });
            Add("solid-from-net", "Which solid belongs to a net", 1, r =>
            {
                var all = new[] { ("A cylinder", "two circles and one rectangle"), ("A triangular prism", "two triangles and three rectangles"), ("A square-based pyramid", "one square and four triangles"), ("A cube", "six equal squares") }; int i = r.N(0, 3);
                return C($"A net is made of {all[i].Item2}. Which solid do you get when you fold it?", all[i].Item1, $"The net of {all[i].Item1.ToLowerInvariant()} has {all[i].Item2}.", all.Where((_, k) => k != i).Select(x => (x.Item1, $"The net of {x.Item1.ToLowerInvariant()} has {x.Item2}.")).ToArray());
            });
            Add("tent-volume", "Volume of a triangular prism", 2, r =>
            {
                int b = r.N(2, 6), h = 2 * r.N(1, 3), l = r.N(3, 9);
                return T($"The front of a tent is a triangle with a base of {b} m and a height of {h} m. The tent is {l} m long. Calculate its volume.", b * h / 2 * l, $"The front has an area of `1/2 xx {b} xx {h} = {b * h / 2}` m², and `{b * h / 2} xx {l} = {b * h / 2 * l}`.", (b * h * l, "The front is a triangle: take half."), (b * h / 2, "That is only the area of the front."), (b * h / 2 + l, "Multiply the area of the front by the length.")).In("m³");
            });
            Add("height-from-volume", "The height from the volume", 3, r =>
            {
                int a = r.N(3, 9), b = r.N(2, 6), h = r.N(3, 12), v = a * b * h;
                return T($"The base of a tank is a rectangle of {a} m by {b} m. There are {v} m³ of water in the tank. How deep is the water?", h, $"`{v} -: ({a} xx {b}) = {h}`", (b * h, "Divide by BOTH lengths of the base."), (v - a * b, "Divide by the area of the base."), (new Fraction(v, a + b), "MULTIPLY the two lengths of the base first.")).In("m");
            });
            Add("double-the-edges", "Longer edges, larger volume", 3, r =>
            {
                int k = r.N(2, 4); string say = k == 2 ? "twice" : k + " times", what = r.One("a cube", "a box", "a brick");
                return C($"Every edge of {what} becomes {say} as long. What happens to its volume?", $"It becomes {k * k * k} times as large", $"The length, the width and the height grow: `{k} xx {k} xx {k} = {k * k * k}`.", ($"It becomes {(k == 2 ? "twice" : k + " times")} as large", "All THREE lengths grow."), ($"It becomes {k * k} times as large", "That is right for the surface area."), ($"It becomes {3 * k} times as large", "Multiply the three factors, and don't add them."));
            });
            Add("platonic", "Platonic solids", 1, r =>
            {
                var all = new[] { ("A tetrahedron", "4 equal triangles"), ("A cube", "6 equal squares"), ("An octahedron", "8 equal triangles"), ("A dodecahedron", "12 equal pentagons"), ("An icosahedron", "20 equal triangles") }; int i = r.N(0, 4);
                return C($"Which platonic solid has {all[i].Item2} as its faces?", all[i].Item1, $"{all[i].Item1} has {all[i].Item2}.", r.Mix(all.Where((_, k) => k != i).ToArray()).Take(3).Select(x => (x.Item1, $"{x.Item1} has {x.Item2}.")).ToArray());
            });
        }

        static void TransformationsTwo()
        {
            Of(Grade9Maths.Transformations, "move-the-shape");
            BankDraft At(string ask, int x, int y, string why, params (int x, int y, string help)[] wrong) => T(ask, P(x, y), why, wrong.Select(w => ((object)P(w.x, w.y), w.help)).ToArray()).As(Reply.Point(P(x, y)));
            (int, int) Far(Dice r) { int a = r.Signed(1, 9), b = r.Signed(1, 9); return (a, b); }
            Add("reflect-x-axis", "Reflect a point in the x-axis", 1, r =>
            {
                var (x, y) = Far(r); if (Math.Abs(x) == Math.Abs(y)) return null;
                return At($"Point A is `{P(x, y)}`. It is reflected in the `x`-axis. What are the coordinates of the image?", x, -y, "The `x`-value stays, and the `y`-value changes its sign.", (-x, y, "That is the reflection in the `y`-axis."), (-x, -y, "Only one of the numbers changes its sign."), (y, x, "That is the reflection in the line `y = x`."));
            });
            Add("reflect-y-axis", "Reflect a point in the y-axis", 1, r =>
            {
                var (x, y) = Far(r); if (Math.Abs(x) == Math.Abs(y)) return null;
                return At($"Point B is `{P(x, y)}`. It is reflected in the `y`-axis. What are the coordinates of the image?", -x, y, "The `y`-value stays, and the `x`-value changes its sign.", (x, -y, "That is the reflection in the `x`-axis."), (-x, -y, "Only one of the numbers changes its sign."), (y, x, "That is the reflection in the line `y = x`."));
            });
            Add("reflect-y-is-x", "Reflect a point in the line y = x", 2, r =>
            {
                var (x, y) = Far(r); if (Math.Abs(x) == Math.Abs(y)) return null;
                return At($"Point C is `{P(x, y)}`. It is reflected in the line `y = x`. What are the coordinates of the image?", y, x, "The two coordinates change places.", (-y, -x, "The signs stay with their numbers."), (-x, y, "That is the reflection in the `y`-axis."), (x, -y, "That is the reflection in the `x`-axis."));
            });
            Add("translate", "Translate a point", 1, r =>
            {
                var (x, y) = Far(r); int a = r.N(2, 7), b = r.N(2, 7); if (a == b) return null;
                return At($"Point D is `{P(x, y)}`. It moves {a} units to the left and {b} units up. What are the coordinates of the image?", x - a, y + b, $"Left: `{x} - {a}`. Up: `{y} + {b}`.", (x + a, y + b, "To the left, the `x`-value gets smaller."), (x + b, y - a, "Left and right change the `x`-value, and up and down the `y`-value."), (x - a, y - b, "Up, the `y`-value gets larger."));
            });
            Add("translation-rule", "Choose the rule of a translation", 2, r =>
            {
                var (x, y) = Far(r); int a = r.Signed(2, 8), b = r.Signed(2, 8); if (Math.Abs(a) == Math.Abs(b)) return null; string R(int p, int q) => M($"(x ; y) -> ({Sum((1, "x"), (p, ""))} ; {Sum((1, "y"), (q, ""))})");
                return C($"A translation moves `{P(x, y)}` to `{P(x + a, y + b)}`. Which rule does it have?", R(a, b), $"`x` changes by `{a}`, and `y` by `{b}`.", (R(-a, -b), "That rule goes back to where the point came from."), (R(b, a), "The first number belongs to `x`."), (R(x + a, y + b), "Those are the coordinates of the image, and not the changes."));
            });
            Add("translate-back", "Find the point before a translation", 3, r =>
            {
                var (x, y) = Far(r); int a = r.N(2, 6), b = r.N(2, 6); if (a == b) return null;
                return At($"The rule `(x ; y) -> (x + {a} ; y - {b})` moves point E to `{P(x + a, y - b)}`. What are the coordinates of E?", x, y, $"Go back: `{x + a} - {a} = {x}` and `{y - b} + {b} = {y}`.", (x + 2 * a, y - 2 * b, $"`{P(x + a, y - b)}` is the image. Go BACK."), (x, y - 2 * b, "The opposite of subtracting is adding."), (x + 2 * a, y, "The opposite of adding is subtracting."));
            });
            Add("name-the-rule", "What a rule does to a point", 2, r =>
            {
                var all = new[] { ("(x ; -y)", "A reflection in the `x`-axis"), ("(-x ; y)", "A reflection in the `y`-axis"), ("(y ; x)", "A reflection in the line `y = x`"), ("(x ; y - 1)", "A translation of 1 unit down") }; int i = r.N(0, 3);
                return C($"What does the rule `(x ; y) -> {all[i].Item1}` do?", all[i].Item2, $"Test it with the point `(3 ; 1)`.", all.Where((_, k) => k != i).Select(x => (x.Item2, $"That has the rule `(x ; y) -> {x.Item1}`.")).ToArray());
            });
            Add("scale-factor", "Scale factor", 1, r =>
            {
                int den = r.One(2, 4), a = den * r.N(1, 4), num = r.One(3, 5, 7), b = a / den * num; if (num % den == 0) return null;
                return T($"A photo is {a} cm wide. After an enlargement it is {b} cm wide. What is the scale factor?", Num((double)num / den), $"`{b} -: {a} = {Num((double)num / den)}`", (b - a, "A scale factor multiplies. Divide the new width by the old one."), (Num((double)den / num, 3), "Divide the NEW width by the old one."), (b + a, ""));
            });
            Add("enlarged-perimeter", "Perimeter of an enlargement", 2, r =>
            {
                int p = 2 * r.N(6, 15), k = r.N(2, 5); if (p == k * k) return null;
                return T($"The perimeter of a shape is {p} cm. The shape is enlarged with a scale factor of {k}. What is the perimeter of the image?", p * k, $"Every length is multiplied by {k}.", (p * k * k, "That would be right for an area."), (p + k, "A scale factor multiplies."), (p, "The perimeter grows with the sides.")).In("cm");
            });
            Add("enlarged-area", "Area of an enlarged shape", 3, r =>
            {
                int a = r.N(5, 15), k = r.N(3, 5);
                return T($"The area of a shape is {a} cm². The shape is enlarged with a scale factor of {k}. What is the area of the image?", a * k * k, $"The length and the width both grow: `{a} xx {k}^2 = {a * k * k}`.", (a * k, "That would be right for a perimeter. An area grows in two directions."), (a + k, "A scale factor multiplies."), (a * 2 * k, $"`{k}^2` is `{k} xx {k}`.")).In("cm²");
            });
            Add("quadrant", "Quadrants", 1, r =>
            {
                int x = r.N(1, 9), y = r.N(1, 9), q = r.N(1, 4); string at = P(q == 1 || q == 4 ? x : -x, q <= 2 ? y : -y); string[] n = { "First", "Second", "Third", "Fourth" };
                return C($"In which quadrant does the point `{at}` lie?", n[q - 1], "The quadrants are counted from the top right, against the clock.", Enumerable.Range(0, 4).Where(i => i != q - 1).Select(i => (n[i], "First look left or right, and then up or down. The quadrants are counted from the top right, against the clock.")).ToArray());
            });
        }
    }
}
