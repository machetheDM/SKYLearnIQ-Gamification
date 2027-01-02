using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 2, measurement. A grain silo is a cylinder with a cone for a roof. The learner works out the volume of each part,
    /// the slant height and the area of the roof, the outside area to paint, what happens to the volume when every length is
    /// multiplied by k, and the radius of a sphere that holds as much as the roof. The radius, the height of the roof and the slant
    /// height are a Pythagorean triple. The board shows the silo from the side.
    /// </summary>
    public class GrainSilo10 : MathsProblem, IGrade10
    {
        static readonly (int r, int hr, int s)[] Roofs = { (4, 3, 5), (8, 6, 10), (12, 5, 13) };
        int r, hr, sl, h, k; Plane plane; Outline walls, roof, radius, height, slant, ball; Name nR, nH, nHr, nS; bool showSlant, showBall;
        Question slantQ;

        public override string Id => "exam-g10-measurement-grain-silo";
        public override string Title => "The grain silo";
        public override string Topic => "Measurement";
        public override string Aim => "Work out the volume and the outside area of a grain silo that is a cylinder with a cone on top, and see what scaling does to its volume.";
        double Cyl => Math.PI * r * r * h; double Cone => Math.PI * r * r * hr / 3; double Roof => Math.PI * r * sl; double Walls => 2 * Math.PI * r * h;
        double Ball => Math.Pow(3 * Cone / (4 * Math.PI), 1.0 / 3);
        public override string[] Problem => new[]
        {
            $"A farm near Bethlehem has a grain silo. The bottom part is a cylinder with a radius of {r} m and a height of {h} m.",
            $"The roof is a cone with the same radius. The top of the roof is {hr} m above the top of the walls.",
            "The farmer paints the outside of the walls and the roof, but not the floor."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P2 (a pyramid, a sphere and scaling)", "EC November 2019 Grade 10 P2 (volumes of a box and a can)", "Hudson Park HS November 2024 Grade 10 P2 (combined objects and scaling)" };
        public override string Model => "The walls and the roof are thin, and the silo is a perfect cylinder and cone.";
        public override string[] DataSheet => new[] { "Cylinder: `V = pi r^2 h`, curved area `= 2 pi r h`", "Cone: `V = 1/3 pi r^2 h`, curved area `= pi r s`", "Sphere: `V = 4/3 pi r^3`" };

        protected override void Build()
        {
            (r, hr, sl) = Roofs[Random.Next(Roofs.Length)]; h = 10 + Random.Next(16); k = 2 + Random.Next(2);
            Scene.Room = "CalculusFarm";
            plane = new Plane(Scene, -16, 16, -2, 34, 0.3, 0.3, new V3(0, 0.6, 0)) { Axes = false, Grid = false, Numbers = false, BoardAlpha = 0.97 };
            walls = plane.Polygon("475569", "CBD5E1", (0, 0)); walls.Alpha = 0.7; roof = plane.Polygon("991B1B", "FCA5A5", (0, 0)); roof.Alpha = 0.7; ball = plane.Polygon("1D4ED8", "BFDBFE", (0, 0)); ball.Alpha = 0.6;
            radius = plane.Line("B45309"); height = plane.Line("15803D"); slant = plane.Line("7C3AED"); foreach (var o in new[] { radius, height, slant }) o.Pixels = 4; height.Dashed = true;
            Name N(string c) { var n = plane.Name("", 0, 0, 0, c); n.Fixed = true; n.Pixels = 15; return n; }
            nR = N("B45309"); nH = N("334155"); nHr = N("15803D"); nS = N("7C3AED");
            Ask();
            Formula = () => $"`r = {r}` m, `h = {h}` m, roof `{hr}` m high" + (slantQ.Closed ? $", `s = {sl}` m" : "");
            Message = "The silo is a cylinder with a cone on top. Which lengths do you know?";
        }

        protected override void Pose(double dt)
        {
            double sc = 26.0 / (h + hr + (showBall ? 0 : 0)), R = r * sc * 0.9, H = h * sc * 0.9, T = hr * sc * 0.9, x0 = showBall ? -6 : 0;
            walls.To((x0 - R, 0), (x0 + R, 0), (x0 + R, H), (x0 - R, H)); walls.Closed = true; roof.To((x0 - R, H), (x0 + R, H), (x0, H + T)); roof.Closed = true;
            radius.To((x0, H), (x0 + R, H)); height.To((x0, H), (x0, H + T)); slant.To((x0 + R, H), (x0, H + T)); slant.Visible = showSlant;
            nR.To(x0 + R / 2, H - 1.4); nR.Text = $"{r} m"; nH.To(x0 + R + 2.2, H / 2); nH.Text = $"{h} m"; nHr.To(x0 - 1.8, H + T / 2); nHr.Text = $"{hr} m"; nS.To(x0 + R / 2 + 1.8, H + T / 2 + 1); nS.Text = slantQ.Closed ? $"{sl} m" : "`s`"; nS.Visible = showSlant;
            double br = Ball * sc * 0.9; ball.Points = Plane.Round(9, br + 1, br); ball.Closed = true; ball.Visible = showBall;
            double left = Math.Min(x0 - R - 2, -8), right = Math.Max(showBall ? 9 + br + 2 : x0 + R + 4, 8); plane.Window(left, right, -2, H + T + 2); plane.Fill(64, 62);
        }

        void Clear() { showSlant = showBall = false; }
        Action Look(string say, Action also = null) => () => { Clear(); also?.Invoke(); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "The volume of a cylinder", Marks = 2, Level = 1, Unit = "m³", Ask = "Calculate the volume of the cylinder. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Cyl, 2),
                Slips = { new Slip { Code = "radius-not-squared", Typed = () => Fixed(Math.PI * r * h, 2), Help = "The area of the floor is `pi r^2`. Square the radius." } },
                Working = () => new[] { $"`V = pi({r})^2({h}) = {Fixed(Cyl, 2)}` m³" }, Show = Look("The grey part is a cylinder. Its floor is a circle.")
            });
            Questions.Add(slantQ = new Question
            {
                Number = "1.2", Concept = "The slant height of a cone", Marks = 2, Level = 2, Unit = "m", Ask = "Calculate `s`, the slant height of the roof.", Reply = Reply.Exact(sl.ToString()),
                Slips = { new Slip { Code = "subtracted", Typed = () => Fixed(Math.Sqrt(r * r - hr * hr), 2), Help = "The slant height is the hypotenuse, so add the squares." } },
                Working = () => new[] { $"`s^2 = {r}^2 + {hr}^2 = {sl * sl}`", $"`s = {sl}` m" }, Show = Look("The radius, the height of the roof and the slant height make a right-angled triangle.", () => showSlant = true)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "The curved area of a cone", Marks = 2, Level = 2, Unit = "m²", Ask = "Calculate the area of the roof. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Roof, 2),
                Slips = { new Slip { Code = "height-for-slant", Typed = () => Fixed(Math.PI * r * hr, 2), Help = "The curved area uses the slant height `s`, not the height." }, new Slip { Code = "with-base", Typed = () => Fixed(Roof + Math.PI * r * r, 2), Help = "The roof has no floor: use only the curved area." } },
                Working = () => new[] { $"`A = pi({r})({sl}) = {Fixed(Roof, 2)}` m²" }, Show = Look("The roof is the curved part of the cone. It slopes along `s`.", () => showSlant = true)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "The volume of a cone", Marks = 2, Level = 2, Unit = "m³", Ask = "Calculate the volume of the space under the roof. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Cone, 2),
                Slips = { new Slip { Code = "no-third", Typed = () => Fixed(3 * Cone, 2), Help = "A cone holds a third of the cylinder with the same base and height." } },
                Working = () => new[] { $"`V = 1/3 pi({r})^2({hr}) = {Fixed(Cone, 2)}` m³" }, Show = Look("The red part is a cone with the same radius as the walls.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "The volume of a combined object", Marks = 1, Level = 1, Unit = "m³", Ask = "Calculate the volume of the whole silo. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Cyl + Cone, 2),
                Slips = { new Slip { Code = "cylinder-only", Typed = () => Fixed(Cyl, 2), Help = "Add the space under the roof too." } },
                Working = () => new[] { $"`{Fixed(Cyl, 2)} + {Fixed(Cone, 2)} = {Fixed(Cyl + Cone, 2)}` m³" }
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "The outside area of a combined object", Marks = 3, Level = 3, Unit = "m²", Ask = "Calculate the area that the farmer paints. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Walls + Roof, 2),
                Slips = { new Slip { Code = "floor-painted", Typed = () => Fixed(Walls + Roof + Math.PI * r * r, 2), Help = "The floor is not painted." }, new Slip { Code = "both-circles", Typed = () => Fixed(Walls + 2 * Math.PI * r * r, 2), Help = "The top of the cylinder is covered by the roof. Use the curved area of the cone." } },
                Working = () => new[] { $"Walls `= 2 pi({r})({h}) = {Fixed(Walls, 2)}`", $"Roof `= {Fixed(Roof, 2)}`", $"Total `= {Fixed(Walls + Roof, 2)}` m²" },
                Show = Look("Paint covers the grey walls and the red roof, but not the floor.", () => showSlant = true)
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "Scaling and volume", Marks = 2, Level = 2, Ask = $"The farmer builds a bigger silo of the same shape: every length is multiplied by {k}. How many times as much grain does it hold?", Reply = Reply.Exact((k * k * k).ToString()),
                Slips = { new Slip { Code = "squared", Typed = () => (k * k).ToString(), Help = "Volume has three lengths multiplied: `pi r^2 h`. Each one is multiplied by " + k + "." }, new Slip { Code = "same-factor", Typed = () => k.ToString(), Help = "Every length is multiplied, so the volume grows by more." } },
                Working = () => new[] { $"`V = pi ({k}r)^2 ({k}h) = {k * k * k} pi r^2 h`", $"It holds {k * k * k} times as much" }
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "The radius of a sphere from its volume", Marks = 3, Level = 3, Unit = "m", Ask = "A round water tank is a sphere that holds as much as the space under the roof. Calculate its radius. Round your answer to TWO decimal places.", Reply = Reply.Rounded(Ball, 2),
                Slips = { new Slip { Code = "no-cube-root", Typed = () => Fixed(3 * Cone / (4 * Math.PI), 2), Help = "That is `r^3`. Take the cube root." } },
                Working = () => new[] { $"`4/3 pi r^3 = {Fixed(Cone, 2)}`", $"`r^3 = {Fixed(3 * Cone / (4 * Math.PI), 2)}`", $"`r = {Fixed(Ball, 2)}` m" },
                Prove = Look("The blue sphere holds as much as the red roof.", () => showBall = true)
            });
            Clear();
        }
    }
}
