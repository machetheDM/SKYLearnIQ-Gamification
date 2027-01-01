using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A triangle on squared paper: coordinates, a translation that the learner draws, a reflection, a rotation and an enlargement.</summary>
    public class FlagMoves : Grade8Problem
    {
        (int x, int y)[] q; int r, s, k, w, h; Plane p; Outline old, mine, other; readonly LabSlider[] at = new LabSlider[6]; readonly Handle[] grips = new Handle[3]; LabChoice show; readonly Name[] names = new Name[3];
        public override string Id => "exam-g8-flag-moves"; public override string Title => "A triangle on squared paper"; public override string Topic => Grade8Topic.Moves;
        public override string Aim => "Translate, reflect, rotate and enlarge a figure on squared paper.";
        public override string Model => "Each square of the paper is 1 unit long and 1 unit wide.";
        public override string[] PastPapers => new[] { "Gauteng, Grade 8 November 2017, question 4.4", "Gauteng, Grade 8 November 2019, question 10.4", "Gauteng, Grade 8 November 2020, question 9.2 and 9.3" };
        public override string[] Problem => new[] { "Triangle PQR is drawn on squared paper, as the scene shows. The green triangle is for your own drawing." };
        static string Pt(int x, int y) => Exact.Point(x, y);
        protected override void Build()
        {
            w = From(Random, 2, 4); h = w == 2 ? From(Random, 3, 4) : 2; int x = From(Random, 1, 3), y = From(Random, 1, 2); q = new[] { (x, y), (x + w, y), (x, y + h) }; r = -From(Random, 5, 7); s = -From(Random, 4, 6); k = From(Random, 2, 3); Scene.Room = "FunctionsStudio"; p = new Plane(Scene, -7.6, 7.6, -7.6, 7.6, 0.33, 0.33, new V3(0, 2.6, 0)) { StepX = 2, StepY = 2 };
            old = p.Polygon(Blue, Blue); old.Alpha = 0.35; other = p.Polygon(Amber, Amber); other.Alpha = 0.3; mine = p.Polygon(Green, Green); mine.Alpha = 0.3; for (int i = 0; i < 3; i++) names[i] = p.Name("PQR"[i].ToString(), q[i].x, q[i].y, i == 2 ? 90 : 270); string[] n = { "P", "Q", "R" }; for (int i = 0; i < 3; i++) { int j = i; at[2 * i] = Slider(n[i].ToLower() + "x", $"{n[i]}′: `x`", -7, 7, 1, -2 - (i == 1 ? 2 : 0)); at[2 * i + 1] = Slider(n[i].ToLower() + "y", $"{n[i]}′: `y`", -7, 7, 1, i == 2 ? 5 : 3); grips[i] = p.Grip("g" + i, n[i] + "′", 0, 0, (a, b) => { at[2 * j].Set(a); at[2 * j + 1].Set(b); }, 1); }
            show = Choice("show", "Show", new[] { "my drawing", "a reflection", "a rotation" }); foreach (var v in at) v.Visible = () => show.Index == 0; Message = "Drag the three red grips to draw your own triangle."; Ask();
        }
        protected override void Pose(double dt) { old.Points = q.Select(c => ((double)c.x, (double)c.y)).ToArray(); bool draw = show.Index == 0; mine.Visible = draw; mine.Points = Enumerable.Range(0, 3).Select(i => (at[2 * i].Value, at[2 * i + 1].Value)).ToArray(); other.Visible = !draw && !Sealed; other.Points = q.Select(c => show.Index == 1 ? ((double)c.x, -(double)c.y) : (-(double)c.x, -(double)c.y)).ToArray(); for (int i = 0; i < 3; i++) { grips[i].Visible = draw; p.Put(grips[i], at[2 * i].Value, at[2 * i + 1].Value); } p.Fill(40, 30, 14); }
        Verdict Drawn() { int good = Enumerable.Range(0, 3).Count(i => at[2 * i].Value == q[i].x + r && at[2 * i + 1].Value == q[i].y + s); if (good == 3) return Verdict.Right(); int bad = Enumerable.Range(0, 3).First(i => at[2 * i].Value != q[i].x + r || at[2 * i + 1].Value != q[i].y + s); return Verdict.Wrong("plot", $"{good} of 3 corners are right. Count again for {"PQR"[bad]}: {-r} units to the left and {-s} units down.", good / 3.0); } Action See(int i, string t) => () => { show.Set(i); Message = t; };
        void Ask()
        {
            Add("1.1", Typed("Read coordinates", 1, 1, "Write down the coordinates of Q.", Reply.Point(q[1].x, q[1].y), new[] { $"`{Pt(q[1].x, q[1].y)}`" }, See(0, "Go along the `x`-axis first, and then up."), S("swapped", Pt(q[1].y, q[1].x), "Write `x` first, and then `y`.")));
            Add("1.2", new Question { Concept = "Draw a translation", Marks = 3, Level = 2, Ask = $"Translate triangle PQR {-r} units to the left and {-s} units down. Draw the image in the scene.", Uses = at.Select(v => v.Id).ToArray(), Check = Drawn, Solve = () => { show.Index = 0; for (int i = 0; i < 3; i++) { at[2 * i].Value = q[i].x + r; at[2 * i + 1].Value = q[i].y + s; } }, Why = $"The image has the corners {string.Join(", ", q.Select((c, i) => $"`{"PQR"[i]}′{Pt(c.x + r, c.y + s)}`"))}.", Show = See(0, "Move each corner on its own. Then look if the two triangles are equal.") }, () => { show.Set(0); for (int i = 0; i < 3; i++) { at[2 * i].Value = q[i].x + r; at[2 * i + 1].Value = q[i].y + s; } Message = "Each corner moves the same way, so the triangle keeps its size and shape."; });
            Add("1.3", Typed("Reflect a point", 2, 2, "Triangle PQR is reflected in the `x`-axis. Write down the coordinates of the image of R.", Reply.Point(q[2].x, -q[2].y), new[] { "`(x ; y) -> (x ; -y)`", $"`{Pt(q[2].x, -q[2].y)}`" }, See(1, "Fold the paper along the `x`-axis."), S("other-axis", Pt(-q[2].x, q[2].y), "That is the image in the `y`-axis."), S("both-signs", Pt(-q[2].x, -q[2].y), "Only one sign changes.")));
            Add("1.4", Pick("Describe a move", 2, 2, $"Another image of triangle PQR has its corner P at `{Pt(-q[0].x, -q[0].y)}`, Q at `{Pt(-q[1].x, -q[1].y)}` and R at `{Pt(-q[2].x, -q[2].y)}`. Which move is it?", "Both signs change for every corner.", See(2, "Compare the signs of the coordinates."), "A rotation of 180° around the origin", ("A reflection in the `x`-axis", "Then only the sign of `y` changes."), ("A reflection in the `y`-axis", "Then only the sign of `x` changes."), ("A translation", "Then the same numbers are added to every corner.")));
            int area = w * h; Add("1.5", Typed("Area of a triangle on squared paper", 2, 2, "Calculate the area of triangle PQR, in square units.", Num(area / 2.0, "square units"), new[] { $"`1/2 * {w} * {h} = {Exact.Num(area / 2.0)}`" }, See(0, "How long are PQ and PR?"), S("forgot-the-half", area.ToString(), "The triangle is half of a rectangle.")));
            Add("1.6", Typed("Enlarge a figure", 2, 3, $"Triangle PQR is enlarged with a scale factor of {k}. What is the area of the image?", Num(area * k * k / 2.0, "square units"), new[] { $"The sides are {k} times as long, so the area is `{k}^2 = {k * k}` times as large", $"`{k * k} * {Exact.Num(area / 2.0)} = {Exact.Num(area * k * k / 2.0)}`" }, See(0, "How long are the two short sides of the image?"), S("like-a-length", Exact.Num(area * k / 2.0), "The area grows in two directions.")));
        }
    }
}
