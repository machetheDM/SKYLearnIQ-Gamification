using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>Flower beds in a row with paving slabs around them: table, rule, general term and which term.</summary>
    public class GardenPaving : Grade8Problem
    {
        int wide, n0, slabs; double price; LabSlider beds; Shape stone, fresh, soil; G8Shape flowers; string key = "";
        int T(int n) => (2 * (n * wide + n + 1)) + n + 1;    // two long rows, and one slab at the ends and between the beds
        public override string Id => "exam-g8-garden-paving"; public override string Title => "Slabs around the flower beds"; public override string Topic => Grade8Topic.Patterns;
        public override string Aim => "Complete a table for a pattern, find its rule, and use the rule backwards.";
        public override string Model => "All slabs are squares of the same size, and there are no gaps between them.";
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2025 P1, question 7.2", "KwaZulu-Natal, Grade 8 November 2023 P1, question 4.1", "Gauteng, Grade 8 November 2019, question 4", "Ekurhuleni North, Grade 8 November 2017, question 3.2" };
        public override string[] Problem => new[] { $"A gardener makes flower beds in a row at a school. Each bed is {wide} {(wide == 1 ? "slab" : "slabs")} long and 1 slab wide. Square slabs lie all around every bed, and one slab lies between two beds.", $"1 bed needs {T(1)} slabs, 2 beds need {T(2)} slabs and 3 beds need {T(3)} slabs." };
        protected override void Build()
        {
            Scene.Room = "AlgebraExamGarden"; wide = From(Random, 1, 4); n0 = From(Random, 12, 25); slabs = T(n0); price = Of(Random, 18.5, 22.5, 24, 27.5, 32); stone = Scene.Shape("CBD5E1"); fresh = Scene.Shape("F2B35B"); soil = Scene.Shape("6B3F1D"); flowers = new G8Shape(Scene, "E11D74");
            beds = Slider("n", "Number of beds", 1, 4, 1, 1); beds.Visible = () => !Sealed; Message = "Add beds, and look at the new slabs."; Read("Beds", () => $"{beds.Value}"); Ask();
        }
        protected override void Pose(double dt)
        {
            int n = (int)beds.Value; string now = $"{n}"; if (now != key)
            {
                key = now; double L = n * (wide + 1) + 1, x0 = -L / 2, z0 = -1.5; PatternsMesh a = new PatternsMesh(), b = new PatternsMesh(), d = new PatternsMesh(); int from = n == 1 ? 99999 : (n - 1) * (wide + 1) + 1;
                for (int i = 0; i < L; i++) for (int j = 0; j < 3; j++) { bool bed = j == 1 && i % (wide + 1) != 0; var at = new V3(x0 + i + 0.5, bed ? 0.06 : 0.08, z0 + j + 0.5); (bed ? d : i >= from ? b : a).Tile(at, bed ? new V3(1, 0.12, 1) : new V3(0.94, 0.16, 0.94), 0.05); }
                a.Into(stone); b.Into(fresh); d.Into(soil); flowers.Draw(now, m => { for (int i = 0; i < L; i++) if (i % (wide + 1) != 0) foreach (var (u, v) in new[] { (0.28, 0.3), (0.7, 0.35), (0.45, 0.72) }) m.Round(new V3(x0 + i + u, 0.12, z0 + 1 + v), 8, (0, 0), (0.05, 0.02), (0.16, 0.22), (0, 0.18)); return m; });
            }
            PatternsParts.Frame(Scene, new V3(0, 0, 0), Math.Max(8, n * (wide + 1) + 2), 4.2, 0, 52); Scene.LowPitch = 12; Scene.HighPitch = 90;
        }
        Action See(int n, string say) => () => { beds.Set(n); Message = say; };
        void Ask()
        {
            int d = T(2) - T(1), c = T(1) - d; string[] Near(int v) => new[] { v.ToString(), (v + 2).ToString(), (v - 1).ToString() };
            Add("1.1", new Question { Concept = "Complete a table", Marks = 2, Level = 1, Ask = "Complete the table.", Gaps = new Gaps { Heads = new[] { "Beds", "Slabs" }, Rows = new[] { $"1 | {T(1)}", $"2 | {T(2)}", "4 | [0]", "5 | [1]" }, All = new[] { new Gap(Near(T(4))) { Help = "How many slabs are new for each bed?" }, new Gap(Near(T(5))) { Help = "Add the same number again." } } }, Why = $"Each new bed needs {d} more slabs: {T(3)}, {T(4)}, {T(5)}.", Show = See(3, "The yellow slabs are new.") });
            Add("1.2", Pick("The rule in words", 1, 1, "Describe the pattern in words.", $"`{T(2)} - {T(1)} = {d}` and `{T(3)} - {T(2)} = {d}`, so the difference is constant.", See(2, "Count the yellow slabs."), $"Add {d} slabs for each new bed", ($"Add {d + 1} slabs for each new bed", "Subtract the number of slabs for 1 bed from the number for 2 beds."), ($"Multiply the number of slabs by 2 each time", $"`2 * {T(1)} = {2 * T(1)}`. Is that the number for 2 beds?"), ($"Multiply the number of beds by {T(1)}", $"Try it for 2 beds: `2 * {T(1)}`.")));
            var rule = Add("1.3", Typed("The general term", 3, 2, "Determine the rule for `T_n`, the number of slabs for `n` beds.", In("n", Exact.Poly("n", d, c)), new[] { $"The difference is {d}, so the rule starts with `{d}n`", $"`{d} * 1 = {d}`, and 1 bed needs {T(1)} slabs, so add {c}", $"`T_n = {Exact.Poly("n", d, c)}`" }, See(2, "Each bed brings the same number of slabs. Which slabs are left over at the end of the row?"),
                S("plus-the-difference", Exact.Poly("n", 1, d), "The difference must be multiplied by `n`."), S("plus-the-first-term", Exact.Poly("n", d, T(1)), $"Test your rule with `n = 1`. It must give {T(1)}."), S("times-the-first-term", Exact.Poly("n", T(1), 0), "That would be right if beds did not share slabs.")), See(4, $"{c} slabs at the end of the row belong to no new bed."));
            Add("1.4", Typed("Use the rule for a far term", 1, 2, $"How many slabs are needed for {n0 + 20} beds?", Num(T(n0 + 20), "slabs"), new[] { $"`{d}({n0 + 20}) + {c} = {T(n0 + 20)}`" }, null, S("added", (d + n0 + 20 + c).ToString(), $"`{d}n` means `{d} * n`.")));
            Questions.Last().Follow = () => { if (!rule.Missed) return null; try { double v = Expr.Read(rule.Typed.Split('=').Last()).At(_ => n0 + 20); return Expr.Real(v) ? Num(v) : null; } catch (MathError) { return null; } };
            Add("1.5", Typed("Which term", 3, 3, $"The gardener has {slabs} slabs and uses all of them. How many beds are there?", Num(n0, "beds"), new[] { $"`{Exact.Poly("n", d, c)} = {slabs}`", $"`{d}n = {slabs - c}`", $"`n = {n0}`" }, See(1, "The number of slabs is known. Which number in the rule is not?"), S("used-as-n", T(slabs).ToString(), $"{slabs} is the number of slabs, and not the number of beds."), S("did-not-subtract", Exact.Num(Math.Round(slabs / (double)d, 2)), $"First take away the {c} slabs at the end, and then divide.")));
            Add("1.6", Typed("Cost of the slabs", 1, 2, $"One slab costs {R(price)}. What do the {slabs} slabs cost?", Reply.Money(slabs * price), new[] { $"`{slabs} * {Exact.Num(price)} = {Exact.Num(slabs * price)}`, so {R(slabs * price)}" }, null));
            int over = From(Random, 1, d - 1), full = From(Random, 30, 60), have = T(full) + over;
            Add("1.7", Typed("Slabs that are left over", 3, 4, $"Another gardener has {have} slabs and makes as many beds as possible. How many slabs are left over?", Num(over, "slabs"), new[] { $"`{have} - {c} = {have - c}` slabs for the beds", $"`{have - c}/{d}` is {full}, and {over} {(over == 1 ? "slab is" : "slabs are")} left", $"Test: {full} beds need `{d}({full}) + {c} = {T(full)}`, and `{have} - {T(full)} = {over}`" }, See(2, "Which slabs do you need even before the first bed is complete? Take them away first."), S("forgot-the-end", (have % d).ToString(), $"The {c} slabs at the end of the row are needed too."), S("the-beds", full.ToString(), "That is the number of beds. How many slabs do they need?")));
        }
    }
}
