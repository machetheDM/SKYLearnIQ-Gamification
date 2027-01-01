using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.G8;

namespace Quest.Lab
{
    /// <summary>A mine shaft as an upright number line: integers, their differences, and calculations with powers and roots.</summary>
    public class MineLift : Grade8Problem
    {
        int top, l1, l2, l3, speed, time; LabSlider lift; Plane plane; G8Shape cage, rock; Spot[] spots = new Spot[4]; double shown;
        public override string Id => "exam-g8-mine-lift"; public override string Title => "Down the mine shaft"; public override string Topic => Grade8Topic.Integers;
        public override string Aim => "Calculate with integers, powers and roots.";
        public override string Model => "The lift moves at the same speed all the way. Heights are measured from the ground, which is 0 m.";
        public override string[] PastPapers => new[] { "KwaZulu-Natal, Grade 8 November 2025 P1, question 3.2 and 6.1", "Gauteng, Grade 8 November 2018, question 2.1", "Ekurhuleni North, Grade 8 November 2017, question 2.2", "Gauteng, Grade 8 November 2017, question 1" };
        public override string[] Problem => new[] { $"The lift of a mine starts at the top of its tower, {top} m above the ground. The ground is 0 m. The three levels where people work are at `{l1}` m, `{l2}` m and `{l3}` m.", $"The lift moves at {speed} metres per second." };
        protected override void Build()
        {
            Scene.Room = "AnalyticalExamMine"; speed = Of(Random, 4, 5, 8, 10); top = speed * From(Random, 2, 4); while (top > 40) top -= speed; l1 = -speed * From(Random, 4, 8); l2 = l1 - speed * From(Random, 3, 7); l3 = l2 - speed * From(Random, 3, 8); time = (top - l2) / speed;
            double low = Math.Floor(l3 / 20.0) * 20 - 20; plane = new Plane(Scene, -60, 60, low, 60, 0.03, 0.03, new V3(0, 0, -3)); plane.StepY = -low > 150 ? 40 : 20; plane.NameX = ""; plane.NameY = "m"; plane.Numbers = true; plane.TextX = _ => ""; plane.StepX = 1000; rock = new G8Shape(Scene, "B08968"); cage = new G8Shape(Scene, "DC2626");
            string[] n = { $"top, {top} m", $"`{l1}` m", $"`{l2}` m", $"`{l3}` m" }; int[] y = { top, l1, l2, l3 }; for (int i = 0; i < 4; i++) spots[i] = plane.Spot(i == 0 ? Green : Blue, 25, y[i], n[i], 0);
            lift = Slider("y", "Height of the lift", l3, top, 1, top, "m"); lift.Visible = () => !Sealed; shown = top; Message = "Move the lift up and down."; Ask();
        }
        protected override void Pose(double dt)
        {
            plane.Fill(); shown = dt <= 0 ? lift.Value : Ease(shown, lift.Value, 7, dt); V3 P(double x, double y, double z) => plane.At(x, y) + new V3(0, 0, z);
            rock.Draw($"{plane.Y0}", m => { m.Box(P(-60, plane.Y0, -0.05), P(-30, 0, -0.02)); return m; }); cage.Draw($"{shown:0.0}", m => m.Box(P(-7, shown, -0.16), P(7, shown + 9, -0.1)));
        }
        Action See(Func<double> y, string say) => () => { lift.Set(y()); Message = say; };
        void Ask()
        {
            Add("1.1", new Question { Concept = "Order integers", Marks = 1, Level = 1, Ask = "Arrange the four heights from the lowest to the highest.", Options = new[] { $"`{Row(l3, l2, l1, top)}`", $"`{Row(l1, l2, l3, top)}`", $"`{Row(top, l1, l2, l3)}`" }, Right = 0, Why = $"`{l3}` is the deepest, so it is the smallest number.", Show = See(() => l3, "The lift is at the lowest level."), Slips = new List<Slip> { new Slip { Option = 1, Code = "ignored-the-sign", Help = "Of two negative numbers, the one further from 0 is the smaller one." }, new Slip { Option = 2, Code = "wrong-direction", Help = "Start with the lowest." } } });
            Add("1.2", Typed("Subtract a negative number", 2, 2, $"How far does the lift travel from the top of the tower to the level at `{l1}` m?", Num(top - l1, "m"), new[] { $"`{top} - ({l1})`", $"`= {top - l1}` m" }, See(() => l1, "First down to the ground, and then from the ground to the level."), S("subtracted", Math.Abs(top + l1).ToString(), "The two places are on different sides of the ground. Add the two distances.")), See(() => 0, $"{top} m to the ground, and then {-l1} m more."));
            Add("1.3", Typed("Integers and a rate", 3, 2, $"The lift starts at the top and goes down for {time} seconds. At what height is it then?", Num(l2, "m"), new[] { $"`{time} * {speed} = {time * speed}` m down", $"`{top} - {time * speed}`", $"`= {l2}` m" }, See(() => top, "How many metres does the lift go down?"), S("forgot-the-tower", (-time * speed).ToString(), $"The lift starts at {top} m, and not at 0."), S("sign", (-l2).ToString(), "The lift is below the ground. Which sign does its height have?")), See(() => l2, "The lift is at this level."));
            int a = From(Random, 2, 5), b = From(Random, 3, 7), c = From(Random, 2, 5), d = From(Random, 8, 13); int v1 = -b * (a - b - 1) - c * c;
            Add("1.4", Typed("Order of operations with integers", 3, 2, $"Calculate `-{b}({a} - {b + 1}) - {c}^2`.", Num(v1), new[] { $"`= -{b} * ({a - b - 1}) - {c * c}`", $"`= {-b * (a - b - 1)} - {c * c}`", $"`= {v1}`" }, () => Message = "Brackets and powers first. Then multiply. Subtract last.", S("sign", (b * (a - b - 1) - c * c).ToString(), "A negative number times a negative number is positive."), S("power-as-times", (-b * (a - b - 1) - 2 * c).ToString(), $"`{c}^2 = {c} * {c}`, and not `{c} * 2`.")));
            int e = Of(Random, 2, 3, 4, 5), f = From(Random, 2, 4), v2 = d + f * -e;
            Add("1.5", Typed("Roots and powers together", 3, 2, $"Calculate `sqrt({d * d}) + {f} * root(3 ; -{e * e * e})`.", Num(v2), new[] { $"`= {d} + {f} * (-{e})`", $"`= {d} - {f * e}`", $"`= {v2}`" }, () => Message = "Find both roots first.", S("cube-root-sign", (d + f * e).ToString(), $"`(-{e})^3 = -{e * e * e}`, so the cube root is negative."), S("left-to-right", ((d + f) * -e).ToString(), "Multiply before you add.")));
            int low1 = From(Random, 4, 9), up = From(Random, 2, low1 + 4); if (up == low1) up++;
            Add("1.6", Typed("Two integers from a product and a sum", 3, 4, $"The product of two integers is `{-low1 * up}`, and their sum is `{up - low1}`. What is the smaller integer?", Num(-low1), new[] { "The product is negative, so one integer is negative and the other one is positive", $"Try pairs with the product `{-low1 * up}`", $"`{-low1} * {up} = {-low1 * up}` and `{-low1} + {up} = {up - low1}`, so the smaller one is `{-low1}`" }, () => Message = "The signs of the two integers are different. Write down all the pairs.", S("the-larger", up.ToString(), "That is the larger one of the two."), S("signs-swapped", (-up).ToString(), $"`{-up} * {low1} = {-low1 * up}`, but what is the sum?"), S("without-the-sign", low1.ToString(), "Two positive integers can't have a negative product.")));
        }
    }
}
