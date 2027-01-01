using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.Grade9Reason;

namespace Quest.Lab
{
    /// <summary>
    /// Three facts about a triangle, and the question whether they fix it. Two facts hold all the time, and one slider changes what is still free. When the third fact
    /// holds too, the learner keeps the triangle, and then looks for a different one. SSS, SAS, AAS and RHS give one triangle only. Two sides and an angle that is not
    /// between them give two, and three angles give as many as you like.
    /// </summary>
    public class TwinTriangles : MathsActivity
    {
        enum Facts { SSS, SAS, AAS, RHS, SSA, AAA }
        static readonly string[] Called = { "three sides", "two sides and the angle between them", "two angles and a side", "a right angle, the hypotenuse and a side", "two sides and an angle that is not between them", "three angles" };
        static readonly string[] Counts = { "I don't know yet", "one triangle only", "more than one triangle" };
        /// <summary>The triangle behind the three facts: c is AB, b is AC, a is BC, and the angles at A and B.</summary>
        readonly struct Three { public readonly double a, b, c, A, B; public Three(double a, double b, double c, double A, double B) { this.a = a; this.b = b; this.c = c; this.A = A; this.B = B; } }
        readonly Three[] of = new Three[6]; Facts[] order; int round; bool guest, kite, proved; Facts shown; readonly HashSet<int> done = new HashSet<int>(); readonly List<double> kept = new List<double>(); LabSlider ac, turn, ab; LabChoice count;
        EuclidBoard board; EuclidPin A, B, C, D; EuclidBand sideAB, sideAC, sideBC, kiteAD, kiteCD; EuclidLength[] lengths; EuclidAngle atA, atB, atC, atD; EuclidMark[] marks; Outline goal; readonly Outline[] old = new Outline[3]; int p1, p2, k5, x5, m5, n5;

        public override string Id => "twin-triangles";
        public override string Title => "Three facts about a triangle";
        public override string Topic => Grade9Maths.Shapes;
        public override int SchoolGrade => 9;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out which three facts fix a triangle, so that every triangle with these facts is congruent to it.";
        public override string[] Method => new[]
        {
            "You get three facts about a triangle ABC. Two of them always hold in the picture. Move the slider until the third one holds too.", "Press Keep this triangle. Then move the slider further: is there a DIFFERENT triangle with the same three facts?",
            "Choose what you found: one triangle only, or more than one. Then record it.", "Do all six rounds. Which facts fix the triangle?"
        };
        public override string Model => "The lengths in the picture are rounded to one decimal place. A triangle that is turned over or moved is not a different triangle.";
        public override string[] DataSheet => new[] { "Congruent triangles have the same shape AND the same size. We write `tri ABC == tri DEF`.", "SSS: three sides. SAS: two sides and the angle BETWEEN them. AAS: two angles and a side.", "RHS: a right angle, the hypotenuse, and one more side. The hypotenuse lies opposite the right angle." };

        static double Rad(double d) => d * Math.PI / 180; Facts Now => guest ? shown : order[round]; Three T => of[(int)Now]; bool Done => done.Contains(round); bool Many => Now == Facts.SSA || Now == Facts.AAA;
        void Choose()
        {
            T9 P<T9>(params T9[] all) => all[Random.Next(all.Length)]; double Side(double b, double c, double A) => Math.Sqrt(b * b + c * c - 2 * b * c * Math.Cos(Rad(A))); double AngleB(double a, double b, double c) => Math.Acos((a * a + c * c - b * b) / (2 * a * c)) * 180 / Math.PI;
            { var (c, b, a) = P((7, 5, 6), (8, 6, 5), (7, 6, 5), (8, 5, 6), (6, 5, 7)); double w = Math.Acos((b * b + c * c - a * a) / (2.0 * b * c)) * 180 / Math.PI; of[0] = new Three(a, b, c, w, AngleB(a, b, c)); } { double c = P(6, 7, 8), b = P(4, 5), w = P(40, 50, 60, 70), a = Side(b, c, w); of[1] = new Three(a, b, c, w, AngleB(a, b, c)); }
            { double c = P(6, 7, 8), w = P(50, 60, 65), v = P(45, 55, 70), u = 180 - w - v; of[2] = new Three(c * Math.Sin(Rad(w)) / Math.Sin(Rad(u)), c * Math.Sin(Rad(v)) / Math.Sin(Rad(u)), c, w, v); } { double c = P(4, 5, 6), a = c + P(2, 3), b = Math.Sqrt(a * a - c * c); of[3] = new Three(a, b, c, 90, AngleB(a, b, c)); }
            { double c = P(7, 8), w = P(35, 40), a = c - 2, b = c * Math.Cos(Rad(w)) + Math.Sqrt(a * a - Math.Pow(c * Math.Sin(Rad(w)), 2)); of[4] = new Three(a, b, c, w, AngleB(a, b, c)); } { double w = P(50, 60, 70), v = P(45, 55, 65), u = 180 - w - v; of[5] = new Three(6 * Math.Sin(Rad(w)) / Math.Sin(Rad(u)), 6 * Math.Sin(Rad(v)) / Math.Sin(Rad(u)), 6, w, v); }
            order = new[] { Facts.SSS }.Concat(new[] { Facts.SAS, Facts.AAS, Facts.RHS }.OrderBy(_ => Random.Next())).Concat(new[] { Facts.AAA, Facts.SSA }).ToArray(); do { p1 = Random.Next(35, 80); p2 = Random.Next(35, 80); } while (p1 == p2 || p1 + p2 == 90 || 180 - p1 - p2 == p1 || 180 - p1 - p2 == p2); k5 = Random.Next(2, 5); x5 = Random.Next(3, 9); m5 = Random.Next(1, 6); n5 = k5 * x5 - m5;
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "EuclidClassroom"; board = new EuclidBoard(Scene, -5.4, 5.4, -3.9, 4.1) { Top = 64, Bottom = 62 }; A = board.Pin("A", -4, -3); B = board.Pin("B", 4, -3); C = board.Pin("C", 0, 3); D = board.Pin("D", 0, 0); A.Side = 220; B.Side = 320; C.Side = 90; D.Side = 20; for (int i = 0; i < 3; i++) { old[i] = board.Plane.Polygon("B45309", i == 0 ? "FCD34D" : null); old[i].Pixels = 2; }
            goal = board.Plane.Line(EuclidBoard.Red); goal.Dashed = true; goal.Pixels = 3; sideAB = board.Band(EuclidBoard.Ink, A, B); sideAC = board.Band(EuclidBoard.Ink, A, C); sideBC = board.Band(EuclidBoard.Ink, B, C); kiteAD = board.Band(EuclidBoard.Ink, A, D); kiteCD = board.Band(EuclidBoard.Ink, C, D); marks = new[] { board.Equal(A, B), board.Equal(A, D), board.Equal(C, B, 2), board.Equal(C, D, 2) };
            string Cm(double v) => $"{Num(v, 1)} cm"; lengths = new[] { board.Length(A, B, () => Cm(Length(A, B)), EuclidBoard.Blue), board.Length(A, C, () => Cm(Length(A, C)), EuclidBoard.Blue), board.Length(B, C, () => Cm(Length(B, C)), EuclidBoard.Blue) }; lengths[0].Other = true; lengths[2].Other = true; atA = board.Angle(B, A, C, EuclidBoard.Blue); atB = board.Angle(A, B, C, EuclidBoard.Blue); atC = board.Angle(A, C, B, EuclidBoard.Blue); atD = board.Angle(A, D, C, EuclidBoard.Blue, () => ""); foreach (var g in new[] { atA, atB, atC, atD }) g.Reach = 26;
            turn = Slider("turn", "Open the angle at A", 20, 120, 1, 90, "°", Changed); ac = Slider("ac", "Length of AC", 1, 11, 0.1, 2, "cm", Changed); ab = Slider("ab", "Length of AB", 3, 8, 0.5, 4, "cm", Changed); turn.Visible = () => !guest && !Done && Now == Facts.SSS; ab.Visible = () => !guest && !Done && Now == Facts.AAA; ac.Visible = () => !guest && !Done && Now != Facts.SSS && Now != Facts.AAA;
            Button("keep", "Keep this triangle", Keep, true).Visible = () => !guest && !Done; count = Choice("count", "With these three facts there is", Counts, () => { }); count.Visible = () => !guest && !Done; Button("next", "Next three facts", () => { round = Math.Min(5, round + 1); Lay(); }, true).Visible = () => !guest && Done && round < 5; Button("back", "Back to my round", Lay, true).Visible = () => guest;
            Read("Facts that hold", () => guest ? "?" : Fits ? "3 of 3" : "2 of 3"); Read("Triangles you kept", () => guest ? "?" : $"{kept.Count}"); Formula = () => kite ? "`tri ABC` and `tri ADC`" : guest ? Now == Facts.SSA ? "`AB`, `BC` and `hat(A)`" : Called[(int)Now] : Told; Table.Columns = new[] { new Column("You know"), new Column("Triangles"), new Column("Case") }; Table.Needed = 6; Lay(); Ask();
        }
        static double Length(EuclidPin p, EuclidPin q) => EuclidBoard.Length(p.At, q.At) / p.Unit;
        string Told { get { var t = T; string S(string n, double v) => $"`{n} = {Num(v, 1)}` cm"; string W(string n, double v) => $"`hat({n}) = {Num(v, 0)}°`"; switch (Now) { case Facts.SSS: return $"{S("AB", t.c)}, {S("AC", t.b)}, {S("BC", t.a)}"; case Facts.SAS: return $"{S("AB", t.c)}, {W("A", t.A)}, {S("AC", t.b)}"; case Facts.AAS: return $"{W("A", t.A)}, {W("B", t.B)}, {S("AB", t.c)}"; case Facts.AAA: return $"{W("A", t.A)}, {W("B", t.B)}, {W("C", 180 - t.A - t.B)}"; default: return $"{S("AB", t.c)}, {S("BC", t.a)}, {W("A", t.A)}"; } } }

        // ---- the rounds
        /// <summary>The values of the slider that make the third fact true.</summary>
        double[] Right { get { var t = T; return Now == Facts.SSS ? new[] { t.A } : Now == Facts.SSA ? new[] { 2 * t.c * Math.Cos(Rad(t.A)) - t.b, t.b } : Now == Facts.AAA ? new double[0] : new[] { t.b }; } }
        LabSlider Free => Now == Facts.SSS ? turn : Now == Facts.AAA ? ab : ac; bool Fits => Now == Facts.AAA || Right.Any(v => Math.Abs(v - Free.Value) <= Free.Step / 2 + 1e-9);
        /// <summary>The slider has steps, so a triangle that is nearly right is drawn exactly right.</summary>
        double Value { get { double v = Free.Value; foreach (double r in Right) if (Math.Abs(r - v) <= Free.Step / 2 + 1e-9) return r; return v; } }
        void Lay() { guest = kite = proved = false; kept.Clear(); turn.Value = 110; ac.Value = Now == Facts.RHS ? 1.5 : 1; ab.Value = 4; count.Index = 0; if (Done) { foreach (double r in Now == Facts.AAA ? new[] { 4.0, 7 } : Right) kept.Add(r); Free.Value = kept[kept.Count - 1]; } Tell(); }
        void Changed() { if (!guest) Message = Fits ? "All three facts hold. Keep this triangle." : Help; }
        string Help => Now == Facts.AAS ? "The red line shows where the angle at B is right. Bring C to it." : Now == Facts.SSS ? "The red curve shows where BC has the right length. Open the angle at A until C lies on it." : Now == Facts.SAS ? "The red curve shows where AC has the right length. Bring C to it." : "The red curve shows where BC has the right length. Bring C to it.";
        void Tell() { Message = Done ? round < 5 ? "This round is recorded. Look at the next three facts." : "All six rounds are done. Which facts fix a triangle? Go to the questions." : $"Round {round + 1}. You know {Called[(int)Now]}. Move the slider."; }
        void Keep()
        {
            if (!Fits) { Message = "Only two of the three facts hold. " + Help; return; } double v = Value; if (kept.Any(k => Math.Abs(k - v) < 1e-9)) { Message = "You kept this triangle already. Is there a different one?"; return; } if (kept.Count == 3) { Message = "You have three different triangles already. Choose what you found."; return; }
            kept.Add(v); Message = kept.Count == 1 ? "Kept. Now move the slider from one end to the other. Do all three facts hold in another place too?" : "This is a different triangle with the same three facts.";
        }
        protected override Cell[] Measure()
        {
            if (guest) { Message = "Go back to your round first."; return null; } if (Done) { Tell(); return null; } if (kept.Count == 0) { Message = "Find a triangle with these three facts first, and keep it."; return null; } if (count.Index == 0) { Message = "Move the slider from one end to the other. Then choose: one triangle only, or more than one."; return null; }
            if (count.Index == 1 && Many) { Message = "Look again. Move the slider from one end to the other, and watch for the message that all three facts hold."; return null; } if (count.Index == 2 && kept.Count < 2) { Message = Many ? "Show it: keep two different triangles." : "You kept only one triangle. Try to find a second one. If you can't, what does that tell you?"; return null; }
            string name = Called[(int)Now], which = Many ? "no case" : Now.ToString(); string many = Many ? "more than one" : "one only"; done.Add(round); Tell(); if (!Many) Message = $"These three facts fix the triangle. This case is called {which}. " + Message; else Message = "These three facts do NOT fix the triangle. " + Message; return new Cell[] { char.ToUpperInvariant(name[0]) + name.Substring(1), many, which };
        }

        protected override void Tick(double dt)
        {
            var t = T; bool tri = !kite; atD.Visible = kite && proved; D.Visible = kiteAD.Visible = kiteCD.Visible = kite; foreach (var m in marks) m.Visible = kite; foreach (var l in lengths) l.Visible = tri; atA.Visible = tri; atC.Visible = tri; atB.Visible = true; goal.Visible = tri && !guest && Now != Facts.AAA; foreach (var g in old) g.Visible = false; A.Side = kite ? 90 : 220; B.Side = kite ? 180 : 320; C.Side = kite ? 270 : 90; atB.Text = kite && !proved ? () => "" : (Func<string>)null; atB.A = A; atB.C = C;
            if (kite) { A.Unit = 1; A.To(0, 3.2); B.To(-3.2, 1); D.To(3.2, 1); C.To(0, -3.3); atB.Visible = proved; atB.Text = () => ""; atC.Visible = atA.Visible = false; sideAC.Line.Dashed = true; board.Update(); return; }
            sideAC.Line.Dashed = false; (double x, double y) Corner(double v, out double c) { double angle = Now == Facts.SSS ? v : t.A; c = Now == Facts.AAA ? v : t.c; double b = Now == Facts.SSS ? t.b : Now == Facts.AAA ? t.b * v / t.c : v; return (b * Math.Cos(Rad(angle)), b * Math.Sin(Rad(angle))); }
            double low = Free.Min, high = Now == Facts.SSS || Now == Facts.AAA ? Free.Max : Math.Max(t.b * 1.2, 4), right = Now == Facts.AAA ? 8 : t.c, left = 0, up = 0; for (int i = 0; i <= 20; i++) { var p = Corner(low + (high - low) * i / 20, out _); left = Math.Min(left, p.x); right = Math.Max(right, p.x); up = Math.Max(up, p.y); } if (Now == Facts.SAS || Now == Facts.AAS || Now == Facts.RHS || Now == Facts.SSA) ac.Max = Math.Floor(high * 10) / 10;
            double k = Math.Min(8.4 / (right - left), 6 / up), ox = -(left + right) / 2 * k, oy = -2.9; A.Unit = B.Unit = C.Unit = k; (double x, double y) Put((double x, double y) p) => (ox + p.x * k, oy + p.y * k); var at = Corner(guest ? Now == Facts.SSS ? t.A : Now == Facts.AAA ? 7 : t.b : Value, out double now); A.To(Put((0, 0))); B.To(Put((now, 0))); C.To(Put(at));
            var show = guest ? Now == Facts.AAA ? new List<double> { 4 } : Now == Facts.SSA ? new List<double> { Right[0] } : new List<double>() : kept; for (int i = 0; i < old.Length && i < show.Count; i++) { var p = Corner(show[i], out double c); old[i].Visible = true; old[i].To(Put((0, 0)), Put((c, 0)), Put(p)); }
            bool fits = guest || Fits; string third = fits ? EuclidBoard.Green : EuclidBoard.Red; lengths[2].Visible = lengths[1].Visible = lengths[0].Visible = atA.Visible = atB.Visible = atC.Visible = false; lengths[0].Visible = Now != Facts.AAA; atA.Visible = Now != Facts.SSS; lengths[1].Visible = Now == Facts.SSS || Now == Facts.SAS; lengths[2].Visible = Now == Facts.SSS || Now == Facts.RHS || Now == Facts.SSA; atB.Visible = Now == Facts.AAS || Now == Facts.AAA; atC.Visible = Now == Facts.AAA;
            sideBC.Colour = Now == Facts.SAS || Now == Facts.AAA ? EuclidBoard.Ink : third; sideAC.Colour = Now == Facts.SAS ? third : EuclidBoard.Ink; if (goal.Visible) goal.To(Goal(t).Select(Put).ToArray()); board.Update();
        }
        /// <summary>Where C must lie for the third fact: a part of a circle around A or B, or a line from B.</summary>
        IEnumerable<(double x, double y)> Goal(Three t)
        {
            if (Now == Facts.AAS) { double far = t.a * 1.15; return new[] { (t.c, 0.0), (t.c - far * Math.Cos(Rad(t.B)), far * Math.Sin(Rad(t.B))) }; } double r = Now == Facts.SAS ? t.b : t.a, from = Now == Facts.SAS ? 0 : t.c; double Turn(double x, double y) => Math.Atan2(y, x - from); double a0, a1;
            if (Now == Facts.SSA) { a0 = Turn(Right[1] * Math.Cos(Rad(t.A)), Right[1] * Math.Sin(Rad(t.A))) - 0.25; a1 = Math.Min(Math.PI - 0.02, Turn(Right[0] * Math.Cos(Rad(t.A)), Right[0] * Math.Sin(Rad(t.A))) + 0.2); } else { double mid = Turn(t.b * Math.Cos(Rad(t.A)), t.b * Math.Sin(Rad(t.A))); a0 = mid - 0.3; a1 = mid + 0.3; } return Enumerable.Range(0, 31).Select(i => a0 + (a1 - a0) * i / 30).Select(w => (from + r * Math.Cos(w), r * Math.Sin(w)));
        }

        // ---- the questions
        Action See(string say, Facts facts) => () => { guest = true; kite = false; shown = facts; Message = say; }; Action Kite(string say, bool end = false) => () => { guest = kite = true; proved = end; Message = say; };
        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Facts that don't fix a triangle", Marks = 1, Level = 1, Ask = "You know three facts about a triangle. Which three facts do NOT fix its size?", Options = new[] { "The three angles", "The three sides", "Two sides and the angle between them", "Two angles and the side between them" }, Why = "Triangles with the same angles have the same shape. But one can be larger than the other.", Show = See("Both triangles have the same three angles.", Facts.AAA)
            });
            Questions.Add(new Question
            {
                Concept = "Name the case of congruence", Marks = 2, Level = 2, Ask = "Each line gives three facts about `tri ABC` and `tri DEF`. Choose the case that proves that they are congruent.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Facts", "Case" }, Rows = new[] { "`AB = DE`, `hat(B) = hat(E)`, `BC = EF` | [0]", "`hat(A) = hat(D)`, `hat(B) = hat(E)`, `AC = DF` | [1]", "`hat(C) = hat(F) = 90°`, `AB = DE`, `AC = DF` | [2]", "`AB = DE`, `BC = EF`, `AC = DF` | [3]" },
                    All = new[] { new Gap(R.SAS, R.SSS, R.AAS, R.RHS) { Help = "These are two sides and an angle. B lies between AB and BC." }, new Gap(R.AAS, R.SAS, R.SSS, R.RHS) { Help = "Count the angles and the sides." }, new Gap(R.RHS, R.SAS, R.AAS, R.SSS) { Help = "AB lies opposite the right angle. What is the name of that side?" }, new Gap(R.SSS, R.SAS, R.AAS, R.RHS) { Help = "Count the sides." } }
                },
                Why = "The order matters in SAS: the angle must lie BETWEEN the two sides.", Show = See("Two sides, and the angle between them.", Facts.SAS)
            });
            Questions.Add(new Question
            {
                Concept = "The order of the letters", Marks = 1, Level = 2, Ask = "In `tri ABC` and `tri PQR`, `hat(A) = hat(Q)`, `hat(B) = hat(R)` and `AB = QR`. Which line is right?", Options = new[] { "`tri ABC == tri QRP`", "`tri ABC == tri PQR`", "`tri ABC == tri RQP`", "`tri ABC == tri QPR`" }, Why = "A belongs to Q, B belongs to R, and so C belongs to P. The letters stand in the same order.", Slips = { new Slip { Option = 1, Code = "letters-in-wrong-order", Help = "This says that `hat(A) = hat(P)`. Is that given?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Proof with congruent triangles", Marks = 3, Level = 3, Ask = "ABCD is a kite with `AB = AD` and `CB = CD`. Prove that `hat(B) = hat(D)`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[] { $"In `tri ABC` and `tri ADC`: `AB = AD` and `CB = CD` | {R.Given}", "`AC = AC` | [0]", "`:. tri ABC == tri` [1] | [2]", "`:. hat(B) = hat(D)` | [3]" },
                    All = new[] { new Gap(R.Common, R.Given, R.ParmSides) { Help = "AC is a side of both triangles." }, new Gap("`ADC`", "`ACD`", "`DAC`") { Help = "A belongs to A, and C belongs to C. Keep the letters in the same order." }, new Gap(R.SSS, R.SAS, R.RHS) { Help = "Which three facts did you write down: sides or angles?" }, new Gap(R.Congruent, R.Isosceles, R.VertOpp) { Help = "What did you prove in the line above?" } }
                },
                Why = "First write three facts, then the case, and then what follows from it.", Show = Kite("AC cuts the kite into two triangles. Which sides are equal?"), Prove = Kite("The two triangles are congruent. So the angles at B and D are equal.", true)
            });
            Questions.Add(new Question
            {
                Concept = "An angle of a congruent triangle", Marks = 2, Level = 2, Unit = "°", Ask = $"`tri ABC == tri DEF`, `hat(A) = {p1}°` and `hat(B) = {p2}°`. Calculate `hat(F)`.", Reply = Reply.Exact($"{180 - p1 - p2}"), Slips = { new Slip { Code = "wrong-partner", Typed = () => $"{p1}", Help = "Look at the order of the letters. Which angle of ABC belongs to F?" }, new Slip { Code = "wrong-partner", Typed = () => $"{p2}", Help = "That angle belongs to E." } }, Working = () => new[] { $"`hat(C) = 180° - {p1}° - {p2}° = {180 - p1 - p2}°` ({R.Sum})", $"`hat(F) = hat(C) = {180 - p1 - p2}°` ({R.Congruent})" }, Show = See("F is the third letter of DEF. Which letter of ABC is the third?", Facts.AAS)
            });
            Questions.Add(new Question
            {
                Concept = "Equal sides and an equation", Marks = 2, Level = 2, Ask = $"`tri ABC == tri PQR`. `AB = {k5}x - {m5}`, `PQ = {n5}`, `BC = {n5 + 2}` and `PR = {n5 + 3}`. Solve for `x`.", Reply = Reply.Exact($"{x5}"), Slips = { new Slip { Code = "wrong-partner", Typed = () => new Fraction(n5 + 3 + m5, k5).ToString(), Help = "You used PR. Which side of PQR belongs to AB?" }, new Slip { Code = "wrong-partner", Typed = () => new Fraction(n5 + 2 + m5, k5).ToString(), Help = "BC is a side of the same triangle as AB." } }, Working = () => new[] { $"`AB = PQ` ({R.Congruent})", $"`{k5}x - {m5} = {n5}`", $"`{k5}x = {n5 + m5}`", $"`x = {x5}`" }
            });
            Questions.Add(new Question
            {
                Concept = "The angle must lie between the sides", Marks = 1, Level = 3, Ask = $"In `tri ABC` and `tri DEF`, `AB = DE`, `BC = EF` and `hat(A) = hat(D) = {Num(of[4].A, 0)}°`. Thabo writes: congruent, SAS. Is this right?", Options = new[] { "No. A does not lie between AB and BC, so the triangles can be different.", "Yes. Two sides and an angle are equal.", "No. You always need three sides.", "Yes, but the case is called RHS." }, Why = "AB and BC meet at B. For SAS you must know the angle at B.", Slips = { new Slip { Option = 1, Code = "angle-not-between", Help = "Press Show me. Both triangles have these three facts." } }, Show = See("Both triangles have the same AB, the same length of BC, and the same angle at A.", Facts.SSA)
            });
        }
    }
}
