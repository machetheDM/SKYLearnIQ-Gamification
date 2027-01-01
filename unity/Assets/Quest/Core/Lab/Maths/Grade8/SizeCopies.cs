using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>A triangle and its copy. The copy can be made larger, turned, and stretched in one direction: congruent, similar or neither.</summary>
    public class SizeCopies : Grade8Activity
    {
        int a, b, c, at; double goal; const double U = 0.64; LabSlider factor, turn, stretch; G8Figure f; readonly HashSet<int> kept = new HashSet<int>(); double xr, yr;
        public G8Figure Figure => f;
        public override string Id => "g8-size-copies";
        public override string Title => "Same shape, same size?";
        public override string Topic => Grade8Topic.Shapes;
        public override string Aim => "See what stays the same in congruent figures and in similar figures.";
        public override string[] Method => new[] { "Triangle ABC is a drawing. Triangle DEF is its copy.", "Make the copy larger or smaller, turn it, or stretch it in one direction.", "Do the three tasks. Record the sides and the angle each time.", "Compare the sides and the angles, and then answer the questions." };
        public override string Model => "The lengths are in centimetres, and rounded off to one decimal.";
        public override string[] DataSheet => new[] { "Congruent (`==`): the same shape and the same size.", "Similar (`|||`): the same shape. All angles are equal, and all sides have the same ratio.", "The order of the letters shows which corners belong together." };
        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; (a, b, c) = Of(Random, (4, 3, 2), (5, 4, 3), (4, 4, 3), (5, 4, 2)); goal = Of(Random, 1.5, 2.0); xr = (c * c + a * a - b * b) / (2.0 * a); yr = Math.Sqrt(c * c - xr * xr); // BC = a, AC = b, AB = c, with B at the origin
            f = new G8Figure(Scene, -7.2, 7.2, -4, 4.2); foreach (char q in "ABCDEF") f.Pin(q.ToString(), 0, 0); foreach (string s in new[] { "AB", "BC", "CA" }) f.Line(s, 0, EuclidBoard.Blue); foreach (string s in new[] { "DE", "EF", "FD" }) f.Line(s, 0, EuclidBoard.Red); foreach (string s in new[] { "AB", "BC", "CA", "DE", "EF", "FD" }) { string n = s; f.Board.Length(f[s[0]], f[s[1]], () => Exact.Num(Math.Round(Len(n), 1)), s[0] < 'D' ? EuclidBoard.Blue : EuclidBoard.Red).Other = true; } foreach (string s in new[] { "ABC", "DEF" }) { string n = s; f.Angle(s, EuclidBoard.Purple, () => $"{Math.Round(f.Size(n))}°").Reach = 18; }
            factor = Slider("factor", "Size of the copy", 0.5, 2, 0.25, 1.25, "times"); turn = Slider("turn", "Turn the copy", 0, 345, 15, 0, "°"); stretch = Slider("stretch", "Stretch it upwards", 1, 2, 0.25, 1, "times"); Button("next", "Next task", () => { at++; Say(); }, true).Visible = () => kept.Contains(at) && at < 2;
            Read("`DE/AB`", () => Ratio2("DE", "AB")); Read("`EF/BC`", () => Ratio2("EF", "BC")); Read("`FD/CA`", () => Ratio2("FD", "CA")); Table.Columns = new[] { new Column("Triangles"), new Column("`DE/AB`", "", 2), new Column("`EF/BC`", "", 2), new Column("`hat(B)`", "°", 0), new Column("`hat(E)`", "°", 0) }; Table.Needed = 3; Say(); Ask();
        }
        double Len(string s) => EuclidBoard.Length(True(s[0]), True(s[1])); (double x, double y) True(char q) { int i = (q - 'A') % 3; var p = i == 0 ? (x: xr, y: yr) : i == 1 ? (x: 0.0, y: 0.0) : (x: a, y: 0.0); return q < 'D' ? p : (p.x * factor.Value, p.y * factor.Value * stretch.Value); } string Ratio2(string u, string v) => Exact.Num(Math.Round(Len(u) / Len(v), 2)); void Say() => Message = new[] { "Task 1: make a copy that is congruent to ABC, but turned.", $"Task 2: make a similar copy with `EF = {Exact.Num(a * goal)}` cm.", "Task 3: stretch the copy upwards. Is it still similar?" }[at];
        protected override Cell[] Measure()
        {
            if (kept.Contains(at)) { Message = "You recorded this already."; return null; } bool flat = stretch.Value == 1;
            if (at == 0 && !(flat && factor.Value == 1 && turn.Value != 0)) { Message = !flat ? "Don't stretch it in one direction here." : factor.Value != 1 ? "A congruent copy has the same size. The factor must be 1." : "Turn the copy. It stays congruent."; return null; } if (at == 1 && !(flat && factor.Value == goal)) { Message = !flat ? "Don't stretch it in one direction here." : $"`EF` must be {Exact.Num(a * goal)} cm, and `BC` is {a} cm. How many times as long is that?"; return null; } if (at == 2 && flat) { Message = "Stretch the copy upwards first."; return null; }
            kept.Add(at); Message = new[] { "Congruent: every side and every angle is the same, however you turn it. Go on.", $"Similar: the angles are the same, and each side is {Exact.Num(goal)} times as long. Go on.", "Not similar: the sides have different ratios, and the angles changed. Answer the questions." }[at]; return new Cell[] { at == 0 ? "`tri ABC == tri DEF`" : at == 1 ? "`tri ABC ||| tri DEF`" : "not similar", Len("DE") / Len("AB"), Len("EF") / Len("BC"), f.Size("ABC"), f.Size("DEF") };
        }
        protected override void Tick(double dt)
        {
            (double x, double y)[] tri = { (xr, yr), (0, 0), (a, 0) }; double mx = (xr + a) / 3, my = yr / 3; for (int i = 0; i < 3; i++) f.Pin("ABC"[i].ToString(), (tri[i].x - mx) * U - 4.7, (tri[i].y - my) * U); double t = turn.Value * Math.PI / 180, k = factor.Value * U, far = tri.Max(q => Math.Sqrt(Math.Pow((q.x - mx) * k, 2) + Math.Pow((q.y - my) * k * stretch.Value, 2))), z = Math.Min(1, 4.1 / far); // a copy that is too large for the board is drawn smaller, and its numbers stay true
            for (int i = 0; i < 3; i++) { double u = (tri[i].x - mx) * k * z, v = (tri[i].y - my) * k * stretch.Value * z; f.Pin("DEF"[i].ToString(), u * Math.Cos(t) - v * Math.Sin(t) + 2.2, u * Math.Sin(t) + v * Math.Cos(t)); } f.Update();
        }
        void Ask()
        {
            Action See(double k, double g, double s, string h) => () => { factor.Value = k; turn.Value = g; stretch.Value = s; Message = h; };
            int p = From(Random, 3, 7), q = p + From(Random, 2, 5), k2 = From(Random, 2, 4); Questions.Add(Typed("Missing side of similar triangles", 3, 2, $"`tri PQR ||| tri KLM`. `PQ = {p}` cm, `QR = {q}` cm and `KL = {p * k2}` cm. Calculate `LM`.", Num(q * k2, "cm"), new[] { $"PQ and KL belong together: `KL/PQ = {p * k2}/{p} = {k2}`", $"`LM = {k2} * QR = {k2} * {q}`", $"`= {q * k2}` cm" }, See(2, 0, 1, "Which sides belong together? By how much did they grow?"), S("added", (q + p * k2 - p).ToString(), $"KL is {p * k2 - p} cm longer than PQ, but similar figures grow by multiplying, and not by adding."), S("wrong-way", new Fraction(q, k2).ToString(), "KLM is the larger triangle.")));
            int u = From(Random, 2, 4), v = From(Random, 4, 9), w = From(Random, 3, 8); while (w == v) w++; Questions.Add(Typed("Side of the small triangle", 3, 3, $"`tri ABC ||| tri DEF`. `AB = {v * u}` cm, `DE = {v}` cm and `BC = {w * u}` cm. Calculate `EF`.", Num(w, "cm"), new[] { $"`AB/DE = {v * u}/{v} = {u}`", $"`EF = BC/{u} = {w * u}/{u}`", $"`= {w}` cm" }, See(0.5, 0, 1, "Which triangle is smaller?"), S("multiplied", (w * u * u).ToString(), "DEF is the smaller triangle, so divide."), S("subtracted", (w * u - (v * u - v)).ToString(), "Similar figures shrink by dividing, and not by subtracting.")));
            int m = From(Random, 35, 75), n = From(Random, 30, 70); while (n == m) n--; Questions.Add(Typed("Angles of similar triangles", 2, 2, $"`tri PQR ||| tri STU`. `hat(P) = {m}°` and `hat(Q) = {n}°`. Calculate `hat(U)`.", Num(180 - m - n, "degrees"), new[] { $"`hat(R) = 180° - {m}° - {n}° = {180 - m - n}°` ({Why.AngleSum})", $"`hat(U) = hat(R) = {180 - m - n}°`" }, See(1.5, 30, 1, "Which corner of PQR belongs to U?"), S("first-angle", m.ToString(), "`hat(P)` belongs to `hat(S)`. Look at the order of the letters."), S("second-angle", n.ToString(), "`hat(Q)` belongs to `hat(T)`. Look at the order of the letters.")));
            Questions.Add(Pick("Congruent or similar", 1, 1, "Two triangles have the same angles, but one is twice as large as the other. What are they?", "They have the same shape, but not the same size.", See(2, 0, 1, "Do they have the same size?"), "Similar, but not congruent", ("Congruent", "Congruent figures have the same size too."), ("Neither of the two", "The angles are the same, and all sides have the same ratio.")));
            int r = From(Random, 4, 9), s2 = From(Random, 4, 9); while (s2 == r) s2++; Questions.Add(Pick("Matching sides", 1, 2, $"`tri ABC == tri KLM`, `AB = {r}` cm and `BC = {s2}` cm. Which statement is right?", "The order of the letters shows that AB belongs to KL, and BC to LM.", See(1, 90, 1, "First letter with first letter, second with second."), $"`LM = {s2}` cm", ($"`KL = {s2}` cm", "KL belongs to AB, the first two letters."), ($"`KM = {r}` cm", "KM belongs to AC, the first and the last letter.")));
        }
    }
}
