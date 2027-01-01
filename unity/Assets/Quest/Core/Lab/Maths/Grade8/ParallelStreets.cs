using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;
using Why = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>Two streets and a road across them. Three pairs of angles get a colour, and the second street can be tilted so that the streets are not parallel.</summary>
    public class ParallelStreets : Grade8Activity
    {
        static readonly string[] Kinds = { "Corresponding", "Alternate", "Co-interior" }; LabChoice pair; LabSlider turn, tilt; G8Figure f; readonly EuclidAngle[] one = new EuclidAngle[3]; EuclidAngle two; EuclidMark m1, m2; readonly HashSet<string> done = new HashSet<string>();
        public G8Figure Figure => f;
        public override string Id => "g8-parallel-streets";
        public override string Title => "A road across two streets";
        public override string Topic => Grade8Topic.Lines;
        public override string Aim => "Find the three rules for angles on parallel lines, and see what happens when the lines are not parallel.";
        public override string[] Method => new[] { "A road EF crosses two streets, AB and CD. Choose a pair of angles.", "Turn the road, and compare the two coloured angles. Record each of the three pairs while the streets are parallel.", "Then tilt the second street, so that the streets are not parallel. Record one more pair.", "Which rule do you see for each pair? Answer the questions." };
        public override string Model => "You can't see that two lines are parallel just by looking. In a drawing, arrows on the lines say so.";
        public override string[] DataSheet => new[] { "Corresponding angles lie in the same place at both streets.", "Alternate angles lie between the streets, on different sides of the road.", "Co-interior angles lie between the streets, on the same side of the road.", "`AB || CD` means: AB is parallel to CD." };
        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; f = new G8Figure(Scene, -6.2, 6.2, -4.4, 4.6); f.Pin("A", -5, 1.5).Pin("B", 5, 1.5).Pin("C", -5, -1.5).Pin("D", 5, -1.5).Pin("P", 0, 1.5).Pin("Q", 0, -1.5).Pin("E", 1, 3.6).Pin("F", -1, -3.6); f.Line("AB", 0.5); f.Line("CD", 0.5); f.Line("EF", 0.2, EuclidBoard.Grey);
            one[0] = f.Angle("EPB", EuclidBoard.Red, null); one[1] = f.Angle("APQ", EuclidBoard.Red, null); one[2] = f.Angle("BPQ", EuclidBoard.Red, null); two = f.Angle("PQD", EuclidBoard.Blue, null); foreach (var a in one.Append(two)) a.Reach = 28; m1 = f.Board.Parallel(f['A'], f['P']); m2 = f.Board.Parallel(f['C'], f['Q']);
            pair = Choice("pair", "Pair of angles", Kinds, () => Say()); turn = Slider("turn", "Turn the road", 50, 130, 1, 50 + 5 * From(Random, 2, 5), "°"); tilt = Slider("tilt", "Tilt street CD", -12, 12, 3, 0, "°", () => Message = tilt.Value == 0 ? "The streets are parallel again." : "Now the streets are not parallel. Does the rule still work?");
            Read("Red angle", () => $"{Exact.Num(One, 0)}°"); Read("Blue angle", () => $"{Exact.Num(Two, 0)}°"); Read("Streets", () => tilt.Value == 0 ? "parallel" : "not parallel"); Table.Columns = new[] { new Column("Pair"), new Column("Red", "°", 0), new Column("Blue", "°", 0), new Column("Streets") }; Table.Needed = 4; Message = "Turn the road, and watch the two coloured angles."; Ask();
        }
        double One => pair.Index == 1 || pair.Index == 0 ? turn.Value : 180 - turn.Value; double Two => turn.Value - tilt.Value; void Say() => Message = new[] { "These two angles lie in the same place: above the street, and on the right of the road.", "These two angles lie between the streets, on different sides of the road.", "These two angles lie between the streets, on the same side of the road. Add them." }[pair.Index];
        protected override Cell[] Measure()
        {
            string key = tilt.Value != 0 ? "tilted" : pair.Picked; if (tilt.Value != 0 && done.Count < 3) { Message = "First record the three pairs while the streets are parallel. Make the tilt 0°."; return null; } if (!done.Add(key)) { Message = tilt.Value != 0 ? "One pair is enough here." : "You recorded this pair already. Choose another pair."; return null; }
            Message = tilt.Value != 0 ? $"The streets are not parallel, and the rule doesn't work: {(pair.Index == 2 ? $"the sum is {One + Two}°" : $"{One}° is not {Two}°")}. So write `AB || CD` in your reason each time." : done.Count < 3 ? "Recorded. Now another pair." : "Three pairs are recorded. Now tilt street CD, and record one more."; return new Cell[] { pair.Picked, One, Two, tilt.Value == 0 ? "parallel" : "not parallel" };
        }
        protected override void Tick(double dt)
        {
            double t = turn.Value * Math.PI / 180, s = tilt.Value * Math.PI / 180, cot = Math.Cos(t) / Math.Sin(t), u = 3.9; f.Pin("P", 1.5 * cot, 1.5).Pin("Q", -1.5 * cot, -1.5).Pin("E", u * Math.Min(1, 1 / Math.Sin(t)) * Math.Cos(t), u * Math.Sin(t)).Pin("F", -u * Math.Cos(t), -u * Math.Sin(t)); double qx = -1.5 * cot; f.Pin("C", qx - 5 * Math.Cos(s), -1.5 - 5 * Math.Sin(s)).Pin("D", qx + 5 * Math.Cos(s), -1.5 + 5 * Math.Sin(s)).Pin("A", 1.5 * cot - 5, 1.5).Pin("B", 1.5 * cot + 5, 1.5);
            for (int i = 0; i < 3; i++) one[i].Visible = i == pair.Index; m1.Visible = m2.Visible = tilt.Value == 0; f.Update();
        }
        Action See(int p, double t, string h) => () => { tilt.Set(0); pair.Set(p); turn.Set(t); Message = h; };
        void Ask()
        {
            var lie = new[] { "in the same place at both streets", "between the streets, on different sides of the road", "between the streets, on the same side of the road" }; int w = From(Random, 0, 2); string Pairs(int i) => new[] { "Corresponding angles", "Alternate angles", "Co-interior angles" }[i];
            Questions.Add(Pick("Name the pair of angles", 1, 1, $"Two angles lie {lie[w]}. What is this pair called?", $"{Pairs(w)} lie {lie[w]}.", See(w, 65, "Look where the red and the blue angle lie."), Pairs(w), Enumerable.Range(0, 3).Where(i => i != w).Select(i => (Pairs(i), $"{Pairs(i)} lie {lie[i]}.")).ToArray()));
            int a = From(Random, 48, 82); bool alt = Random.Next(2) == 0; Questions.Add(Typed("Equal angles on parallel lines", 1, 1, $"`AB || CD`. Two {(alt ? "alternate" : "corresponding")} angles lie on these lines, and one of them is {a}°. How large is the other one?", Num(a, "degrees"), new[] { $"`{a}°` ({(alt ? Why.Alt("`AB || CD`") : Why.Corresp("`AB || CD`"))})" }, See(alt ? 1 : 0, 60, "Compare the red and the blue angle."), S("made-180", (180 - a).ToString(), "Only co-interior angles make 180° together.")));
            int x, k, c, d; do { x = From(Random, 15, 40); k = From(Random, 2, 3); c = 5 * From(Random, 1, 6); d = 180 - (k + 1) * x - c; } while (d < 5 || d > 60); Questions.Add(Typed("Equation from co-interior angles", 3, 3, $"`AB || CD`. Two co-interior angles are `{k}x + {c}°` and `x + {d}°`. Calculate `x`.", Num(x, "degrees"), new[] { $"`{k}x + {c}° + x + {d}° = 180°` ({Why.CoInt("`AB || CD`")})", $"`{k + 1}x = {180 - c - d}°`", $"`x = {x}°`" }, See(2, 70, "What do the two angles make together?"), S("made-equal", new Fraction(d - c, k - 1).ToString(), "Co-interior angles are not equal. Together they make 180°."), S("forgot-the-numbers", new Fraction(180, k + 1).ToString(), $"The {c}° and the {d}° are a part of the 180° too.")));
            int y, m, n; do { y = From(Random, 11, 35); m = From(Random, 3, 5); n = From(Random, 10, 50); } while ((m - 1) * y - n < 3 || m * y - 0 > 150 || (m - 1) * y - n > 60); int e = (m - 1) * y - n; Questions.Add(Typed("Equation from equal angles", 3, 3, $"`AB || CD`. Two alternate angles are `{m}y - {n}°` and `y + {e}°`. Calculate `y`.", Num(y, "degrees"), new[] { $"`{m}y - {n}° = y + {e}°` ({Why.Alt("`AB || CD`")})", $"`{m - 1}y = {e + n}°`", $"`y = {y}°`" }, See(1, 62, "How are alternate angles on parallel lines related?"), S("made-180", new Fraction(180 + n - e, m + 1).ToString(), "Alternate angles are equal. They don't have to make 180°."), S("sign", new Fraction(e - n, m - 1).ToString(), $"Add {n}° on both sides.")));
            int u = From(Random, 50, 80), v = Of(Random, 0, 0, 2, 3); bool yes = v == 0; Questions.Add(Pick("Are the lines parallel", 2, 3, $"A road crosses two lines. Two co-interior angles are {u}° and {180 - u + v}°. Are the lines parallel?", yes ? $"`{u}° + {180 - u}° = 180°`, so the lines are parallel ({Why.CoIntSupp})." : $"`{u}° + {180 - u + v}° = {180 + v}°`. For parallel lines the sum is 180°.", See(2, 65, "Co-interior angles on parallel lines make 180° together."), yes ? "Yes, because the angles make 180° together" : "No, because the angles don't make 180° together", (yes ? "No, because the angles are not equal" : "No, because the angles are not equal", "Co-interior angles don't have to be equal. Add them."), (yes ? "You can't know this without measuring the distance" : "Yes, because they look parallel", "Use the sum of the two angles.")));
            int g = From(Random, 105, 138); Questions.Add(Typed("Two steps with reasons", 2, 3, $"`AB || CD`, and a road crosses both. At street AB, the angle above the street on the left of the road is {g}°. Calculate the angle above street CD on the right of the road.", Num(180 - g, "degrees"), new[] { $"At AB, on the right: `180° - {g}° = {180 - g}°` ({Why.StraightLine})", $"At CD, on the right: `{180 - g}°` ({Why.Corresp("`AB || CD`")})" }, See(0, 180 - g, "First find the angle on the right of the road at AB."), S("one-step", g.ToString(), "That is the angle on the left. The question asks for the one on the right.")));
        }
    }
}
