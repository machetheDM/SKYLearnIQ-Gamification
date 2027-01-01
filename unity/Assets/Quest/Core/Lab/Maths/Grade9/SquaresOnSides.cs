using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A triangle with a square on each side, drawn on one scale. In a right-angled triangle, the two small squares together have as many tiles as the large one.
    /// The learner sets the side of the unknown square until the tiles agree; then it fits the triangle exactly.
    /// </summary>
    public class SquaresOnSides : MathsActivity
    {
        static readonly (int a, int b, int c)[] Triples = { (3, 4, 5), (6, 8, 10), (5, 12, 13), (8, 6, 10), (4, 3, 5) };
        const string Blue = "2563EB", Green = "059669", Red = "DC2626"; class Tri { public int A, B, C; public char Ask; }        // A and B meet at the right angle, when there is one
        readonly Tri[] rounds = new Tri[4]; int round; bool guest; Tri shown; readonly HashSet<int> kept = new HashSet<int>(); LabSlider side; LabChoice kind; Plane plane; Outline triangle, corner; readonly Outline[] squares = new Outline[3]; readonly Outline[] lines = new Outline[72]; readonly Name[] names = new Name[3]; string drawn = "";
        (int a, int b, int c) q1, q2, q5, q6; int a3, b3; (int a, int b, int c) q4;

        public override string Id => "measure-shapes";
        public override string Title => "Squares on three sides";
        public override string Topic => Grade9Maths.Measurement;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Count tiles in the squares on the sides of a triangle, and use the theorem of Pythagoras to find a side.";
        public override string[] Method => new[]
        {
            "A square stands on each side of the triangle. Count its tiles: a side of 4 gives `4 * 4 = 16` tiles.", "In rounds 1 and 2 the triangle has a right angle, and one side is unknown. Change the side of its square until the numbers of tiles agree.",
            "Then the square fits the side of the triangle exactly. Record it.", "In rounds 3 and 4 you know all three sides. Use the tiles to decide if the triangle has a right angle."
        };
        public override string Model => "Lines on paper are never exactly as long as the numbers say. The theorem is true for exact lengths in a flat triangle.";
        public override string[] DataSheet => new[] { "The hypotenuse is the longest side. It lies opposite the right angle.", "Pythagoras: `a^2 + b^2 = c^2`, where `c` is the hypotenuse.", "If `a^2 + b^2 = c^2` in a triangle, then the angle opposite `c` is 90°.", "Area of a triangle: `1/2 * \"base\" * \"height\"`" };

        Tri Now => guest ? shown : rounds[round]; bool Done => kept.Contains(round); int True(Tri t) => t.Ask == 'a' ? t.A : t.Ask == 'b' ? t.B : t.C; bool Right(Tri t) => t.A * t.A + t.B * t.B == t.C * t.C; double Side(Tri t, char k) => t.Ask == k && (guest || !Done) ? guest ? True(t) : side.Value : k == 'a' ? t.A : k == 'b' ? t.B : t.C;
        protected override void Build()
        {
            Choose(); Scene.Room = "FunctionsWall"; plane = new Plane(Scene, -10, 10, -10, 10) { Axes = false, Grid = false, Numbers = false, NameX = "", NameY = "", BoardAlpha = 0.97 }; string[] ink = { Blue, Green, Red }, soft = { "93C5FD", "86EFAC", "FCA5A5" }; for (int i = 0; i < 3; i++) { squares[i] = plane.Polygon(ink[i], soft[i]); squares[i].Pixels = 3; names[i] = plane.Name("", 0, 0, 0, ink[i]); names[i].Pixels = 16; } for (int i = 0; i < lines.Length; i++) { lines[i] = plane.Line(ink[i * 3 / lines.Length]); lines[i].Pixels = 1; } triangle = plane.Polygon("0F172A", "F1F5F9"); triangle.Pixels = 4; corner = plane.Line("0F172A"); corner.Pixels = 2;
            side = Slider("side", "Side of the unknown square", 1, 16, 1, 1, "", Tell); side.Visible = () => !guest && !Done && round < 2; kind = Choice("kind", "The triangle has", new[] { "a right angle", "no right angle" }, Tell); kind.Visible = () => !guest && !Done && round > 1;
            Button("next", "Next round", () => { round = Math.Min(3, round + 1); Lay(); }, true).Visible = () => !guest && round < 3 && Done; Button("back", "Back to my round", Lay, true).Visible = () => guest;
            Read("Small squares together", () => guest && Now.Ask != 'c' && Now.Ask != '-' ? "?" : $"{Num(Sq('a') + Sq('b'))}"); Read("Large square", () => guest && Now.Ask == 'c' ? "?" : $"{Num(Sq('c'))}"); Formula = () => $"`col(7DB4FF ; {Say('a')}) + col(4ADE9C ; {Say('b')}) {(guest && Now.Ask != '-' || Math.Abs(Sq('a') + Sq('b') - Sq('c')) < 1e-9 ? "=" : "!=")} col(FCA5A5 ; {Say('c')})`"; Table.Columns = new[] { new Column("Sides"), new Column("Small squares", "", 0), new Column("Large square", "", 0), new Column("Right angle") }; Lay(); Ask();
        }
        double Sq(char k) { double s = Side(Now, k); return s * s; } string Say(char k) => guest && Now.Ask == k ? "?^2" : $"{Num(Side(Now, k))}^2";
        void Choose()
        {
            (int a, int b, int c) T() => Triples[Random.Next(Triples.Length)]; var one = T(); (int a, int b, int c) two; do two = T(); while (two.c == one.c); rounds[0] = new Tri { A = one.a, B = one.b, C = one.c, Ask = 'c' }; rounds[1] = new Tri { A = two.a, B = two.b, C = two.c, Ask = 'b' };
            int p, q, r; do { p = Random.Next(4, 8); q = Random.Next(p + 1, 10); r = (int)Math.Round(Math.Sqrt(p * p + q * q)) + (Random.Next(2) == 0 ? 0 : 1); } while (p * p + q * q == r * r || Math.Abs(p * p + q * q - r * r) > 14 || r <= q || r >= p + q); var three = new Tri { A = p, B = q, C = r, Ask = '-' }; (int a, int b, int c) good; do good = T(); while (good.c == two.c); var four = new Tri { A = good.a, B = good.b, C = good.c, Ask = '-' }; bool swap = Random.Next(2) == 0; rounds[2] = swap ? three : four; rounds[3] = swap ? four : three;
            var big = new[] { (9, 12, 15), (8, 15, 17), (12, 16, 20), (7, 24, 25), (20, 21, 29), (10, 24, 26) }; var mixed = big.OrderBy(_ => Random.Next()).ToArray(); (q1, q2) = (mixed[0], mixed[1]); do { a3 = Random.Next(4, 10); b3 = Random.Next(5, 12); } while (a3 == b3 || Math.Sqrt(a3 * a3 + b3 * b3) % 1 == 0); do { int u = Random.Next(5, 10), v = Random.Next(u + 1, 13), w = (int)Math.Round(Math.Sqrt(u * u + v * v)); q4 = (u, v, w); } while (q4.a * q4.a + q4.b * q4.b == q4.c * q4.c || q4.c <= q4.b); var steps = new[] { (5, 12, 13), (6, 8, 10), (3, 4, 5), (8, 15, 17) }; q5 = steps[Random.Next(3)]; q6 = steps[Random.Next(4)];
        }

        // ---- the rounds
        void Lay() { guest = false; side.Value = 1; kind.Index = 0; if (Done && round < 2) side.Value = True(rounds[round]); if (Done && round > 1) kind.Index = Right(rounds[round]) ? 0 : 1; Tell(); }
        void Tell()
        {
            if (guest) return; var t = rounds[round]; if (Done) { Message = round < 3 ? "This round is recorded. Press Next round." : "All four rounds are done. Go to the questions."; return; }
            if (round > 1) { Message = $"Round {round + 1}. The sides are {t.A}, {t.B} and {t.C}. Compare the tiles, and decide: is there a right angle opposite the longest side?"; return; } double off = Sq('a') + Sq('b') - Sq('c');
            Message = (round == 0 ? $"Round 1. The short sides are {t.A} and {t.B}. How long is the hypotenuse?" : $"Round 2. The hypotenuse is {t.C}, and one short side is {t.A}. How long is the other one?") + (off == 0 ? " The tiles agree, and the square fits. Record it." : $" The {(off > 0 ? "large square has too few tiles" : "small squares have too few tiles")}.");
        }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your round first."; return null; } if (Done) { Tell(); return null; } var t = rounds[round]; if (round < 2 && side.Value != True(t)) { Tell(); return null; }
            if (round > 1 && (kind.Index == 0) != Right(t)) { Message = Right(t) ? $"Count again: `{t.A}^2 + {t.B}^2 = {t.A * t.A + t.B * t.B}` and `{t.C}^2 = {t.C * t.C}`." : $"Almost, but not exactly: `{t.A}^2 + {t.B}^2 = {t.A * t.A + t.B * t.B}`, and `{t.C}^2 = {t.C * t.C}`."; return null; }
            kept.Add(round); Tell(); return new Cell[] { $"{t.A}, {t.B}, {t.C}", t.A * t.A + t.B * t.B, t.C * t.C, Right(t) ? "yes" : "no" };
        }

        // ---- the scene
        protected override void Tick(double dt)
        {
            var t = Now; plane.Fill(66, 62, 12); string key = $"{t.A} {t.B} {t.C} {Side(t, 'a')} {Side(t, 'b')} {Side(t, 'c')} {guest} {Done}"; if (key == drawn) return; drawn = key;
            // C is the corner between a and b; a goes to the right and b goes up
            double cos = (t.A * t.A + t.B * t.B - t.C * t.C) / (2.0 * t.A * t.B), sin = Math.Sqrt(1 - cos * cos); (double x, double y) P = (0, 0), B = (t.A, 0), A = (t.B * cos, t.B * sin); triangle.To(P, B, A); bool right = Right(t) && (t.Ask != '-' || Done); corner.Visible = right; double k = t.C * 0.07; corner.To((k, 0), (k, k), (0, k));
            var all = new List<(double x, double y)>(); int used = 0; void Square(int i, (double x, double y) from, (double x, double y) to, double s, double real, string name)
            {   // on the outside: to the right when you go from one corner to the other
                double l = Math.Sqrt((to.x - from.x) * (to.x - from.x) + (to.y - from.y) * (to.y - from.y)), ux = (to.x - from.x) / l, uy = (to.y - from.y) / l, vx = uy, vy = -ux; (double x, double y) At(double m, double n) => (from.x + ux * m + vx * n, from.y + uy * m + vy * n); squares[i].To(At(0, 0), At(s, 0), At(s, s), At(0, s)); foreach (var (m, n) in new[] { (0.0, 0.0), (real, 0), (real, real), (0, real) }) all.Add(At(m, n)); int first = i * lines.Length / 3; used = first; bool secret = name == "?";
                for (int j = 1; !secret && j < s && used + 1 < first + lines.Length / 3; j++) { lines[used].Visible = lines[used + 1].Visible = true; lines[used++].To(At(j, 0), At(j, s)); lines[used++].To(At(0, j), At(s, j)); } for (; used < first + lines.Length / 3; used++) lines[used].Visible = false; names[i].Text = name; var c = At(s / 2, s / 2); names[i].To(c.x, c.y);
            }
            string Name(char c, double s) => guest && t.Ask == c ? "?" : $"`{Num(s)}^2 = {Num(s * s)}`"; double sa = Side(t, 'a'), sb = Side(t, 'b'), sc = Side(t, 'c'); Square(0, P, B, sa, t.A, Name('a', sa)); Square(1, A, P, sb, t.B, Name('b', sb)); Square(2, B, A, sc, t.C, Name('c', sc)); for (int i = 0; i < 3; i++) { names[i].Side = 0; names[i].Visible = true; }
            double pad = t.C * 0.06; plane.Window(all.Min(p => p.x) - pad, all.Max(p => p.x) + pad, all.Min(p => p.y) - pad, all.Max(p => p.y) + pad);
        }

        // ---- the questions
        Action See(string say, int a, int b, int c, char ask) => () => { guest = true; shown = new Tri { A = a, B = b, C = c, Ask = ask }; Message = say; };
        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Find the hypotenuse", Marks = 2, Level = 1, Unit = "cm", Ask = $"The two short sides of a right-angled triangle are {q1.a} cm and {q1.b} cm long. Calculate the length of the hypotenuse.", Reply = Reply.Exact($"{q1.c}"), Slips = { new Slip { Code = "sides-added", Typed = () => $"{q1.a + q1.b}", Help = "Add the SQUARES of the sides, and not the sides." }, new Slip { Code = "root-left-out", Typed = () => $"{q1.c * q1.c}", Help = "That is the area of the large square. How long is its side?" } }, Working = () => new[] { $"`c^2 = {q1.a}^2 + {q1.b}^2 = {q1.a * q1.a + q1.b * q1.b}`", $"`c = sqrt({q1.c * q1.c}) = {q1.c}`" }, Show = See("The two small squares together have as many tiles as the large one.", 3, 4, 5, 'c')
            });
            Questions.Add(new Question
            {
                Concept = "Find a short side", Marks = 2, Level = 2, Unit = "cm", Ask = $"The hypotenuse of a right-angled triangle is {q2.c} cm long, and one other side is {q2.a} cm long. Calculate the length of the third side.", Reply = Reply.Exact($"{q2.b}"), Slips = { new Slip { Code = "added-for-short-side", Typed = () => Fixed(Math.Sqrt(q2.c * q2.c + q2.a * q2.a), 2), Help = "You calculated a hypotenuse. But the hypotenuse is given, so the third side must be shorter." }, new Slip { Code = "sides-subtracted", Typed = () => $"{q2.c - q2.a}", Help = "Subtract the SQUARES of the sides, and not the sides." } }, Working = () => new[] { $"`b^2 = {q2.c}^2 - {q2.a}^2 = {q2.b * q2.b}`", $"`b = {q2.b}`" }, Show = See("The large square and one small square are known. How many tiles must the other one have?", 3, 4, 5, 'b')
            });
            double h = Math.Sqrt(a3 * a3 + b3 * b3); Questions.Add(new Question
            {
                Concept = "Round a length", Marks = 2, Level = 2, Unit = "m", Ask = $"A rectangular garden is {a3} m wide and {b3} m long. Calculate the length of its diagonal, correct to TWO decimal places.", Reply = Reply.Rounded(h, 2), Slips = { new Slip { Code = "sides-added", Typed = () => $"{a3 + b3}", Help = "That is the way along two sides. The diagonal is shorter." }, new Slip { Code = "subtracted-for-hypotenuse", Typed = () => Fixed(Math.Sqrt(Math.Abs(a3 * a3 - b3 * b3)), 2), Help = "The diagonal is the hypotenuse, so add the squares." } }, Working = () => new[] { $"`d^2 = {a3}^2 + {b3}^2 = {a3 * a3 + b3 * b3}`", $"`d = sqrt({a3 * a3 + b3 * b3}) ~= {Fixed(h, 2)}`" }, Show = See("The diagonal cuts the rectangle into two right-angled triangles. Which side is it?", 6, 8, 10, 'c')
            });
            int small = q4.a * q4.a + q4.b * q4.b, large = q4.c * q4.c; Questions.Add(new Question
            {
                Concept = "Test for a right angle", Marks = 1, Level = 2, Ask = $"The sides of a triangle are {q4.a} cm, {q4.b} cm and {q4.c} cm long. Does the triangle have a right angle?", Options = new[] { $"No, because `{small} != {large}`", $"Yes, because `{small} ~= {large}`", $"Yes, because {q4.c} is the longest side", $"No, because `{q4.a} + {q4.b} != {q4.c}`" }, Why = $"`{q4.a}^2 + {q4.b}^2 = {small}`, but `{q4.c}^2 = {large}`. They must be exactly equal.",
                Slips = { new Slip { Option = 1, Code = "almost-equal", Help = "Almost equal is not equal. The angle is close to 90°, but not 90°." }, new Slip { Option = 2, Code = "longest-side-is-hypotenuse", Help = "Every triangle has a longest side. Compare the squares." }, new Slip { Option = 3, Code = "sides-added", Help = "Compare the SQUARES of the sides." } }, Show = See("Compare the tiles of the small squares with the tiles of the large square.", 4, 5, 6, '-')
            });
            Questions.Add(new Question
            {
                Concept = "Pythagoras in a story", Marks = 3, Level = 2, Unit = "m", Ask = $"A ladder leans against a wall. The wall is vertical. The foot of the ladder stands {q5.a} m from the wall, and the top of the ladder is {q5.b} m above the ground. How much further up the wall does a ladder of {q5.c + 1} m reach, if its foot stands at the same place? Give your answer correct to TWO decimal places.", Reply = Reply.Rounded(Math.Sqrt((q5.c + 1) * (q5.c + 1) - q5.a * q5.a) - q5.b, 2), Slips = { new Slip { Code = "difference-left-out", Typed = () => Fixed(Math.Sqrt((q5.c + 1) * (q5.c + 1) - q5.a * q5.a), 2), Help = "That is how high the longer ladder reaches. How much FURTHER is that?" }, new Slip { Code = "difference-of-ladders", Typed = () => "1,00", Help = "The longer ladder is 1 m longer. But the height does not grow by the same amount. Calculate the new height." } }, Working = () => new[] { $"`h^2 = {q5.c + 1}^2 - {q5.a}^2 = {(q5.c + 1) * (q5.c + 1) - q5.a * q5.a}`", $"`h ~= {Fixed(Math.Sqrt((q5.c + 1) * (q5.c + 1) - q5.a * q5.a), 2)}`", $"Further: `h - {q5.b} ~= {Fixed(Math.Sqrt((q5.c + 1) * (q5.c + 1) - q5.a * q5.a) - q5.b, 2)}` m" }, Show = See("The ladder is the hypotenuse. The ground and the wall are the two short sides.", q5.a, q5.b, q5.c, '-')
            });
            Questions.Add(new Question
            {
                Concept = "Height and area of an isosceles triangle", Marks = 4, Level = 3, Unit = "cm²", Ask = $"Two sides of an isosceles triangle are {q6.c} cm long, and the third side is {2 * q6.a} cm long. Calculate the area of the triangle.", Reply = Reply.Exact($"{q6.a * q6.b}"), Slips = { new Slip { Code = "side-for-height", Typed = () => $"{q6.a * q6.c}", Help = $"The sides of {q6.c} cm are sloping. First find the height." }, new Slip { Code = "half-left-out", Typed = () => $"{2 * q6.a * q6.b}", Help = "That is the area of a rectangle. The triangle is half of it." } }, Working = () => new[] { $"The height cuts the base in half: {q6.a} cm.", $"`h^2 = {q6.c}^2 - {q6.a}^2 = {q6.b * q6.b}`, so `h = {q6.b}`", $"`\"area\" = 1/2 * {2 * q6.a} * {q6.b} = {q6.a * q6.b}`" }, Show = See("The height cuts the triangle into two equal right-angled triangles. This is one of them.", q6.a, q6.b, q6.c, 'b')
            });
        }
    }
}
