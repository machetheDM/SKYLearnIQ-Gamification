using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, vectors in two dimensions: the resultant of forces by components. Vectors are about a tenth of the written marks of
    /// Paper 1 in the November papers of 2022 to 2025, and 70 % of those marks are one calculation: three or four forces on one point,
    /// split into components, added, and the resultant found by Pythagoras with its direction (see docs/physical-sciences-grade-11-plan.md).
    /// The board takes the steps one at a time with the slips the examiners report as wrong choices: sin for cos, a component without its
    /// sign, magnitudes added straight, an angle measured from the wrong axis. Each arrow is drawn to scale, with the components dashed.
    /// </summary>
    public class VectorResultant : Experiment, IGrade11
    {
        public class Force { public string Name; public double F, Deg; public V3 Way => new V3(Math.Cos(Deg * Math.PI / 180), Math.Sin(Deg * Math.PI / 180), 0); public double X => F * Way.X; public double Y => F * Way.Y; }
        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; }
        public class Problem { public Force[] Forces; public Force Angled; public double Rx, Ry, R, Theta; public string Words; public List<Move> Steps = new List<Move>(); }

        Problem now; int done, wrong, solved;
        AtpForcesBoard board; Sign result; readonly Sign[] log = new Sign[7]; readonly List<AtpForcesArrow> arrows = new List<AtpForcesArrow>(); AtpForcesArrow resultant, equilibrant; readonly AtpForcesVector[] parts = new AtpForcesVector[2];
        LabChoice pick; Sign compass;

        public override string Id => "vector-resultant";
        public override string Title => "The resultant of forces, by components";
        public override string Topic => "Vectors in two dimensions";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the resultant of three forces that act on one point: split the angled force into components, add the components with their signs, and find the size and direction of the resultant. Then find the equilibrant.";
        public override string[] Method => new[]
        {
            "Take east and north as positive. Split the force at an angle into an x-component and a y-component.",
            "Add all the x-components, with their signs, and all the y-components.",
            "Find the resultant with Pythagoras, and its direction with tan θ = Ry/Rx, measured from the x-axis.",
            "The equilibrant is the force that would balance them all: the same size as the resultant, in the opposite direction."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The forces and their directions"), ("Dependent", "The resultant and the equilibrant"), ("Controlled", "All the forces act on one point") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is calculation only. In the force-table practical, keep fingers clear when a string snaps." };
        public override string Model => "All the forces act on one point and lie in one flat plane. The arrows are to scale.";
        public override string[] DataSheet => new[] { "Fx = F cos θ, Fy = F sin θ (θ from the x-axis)", "R² = Rx² + Ry²", "tan θ = Ry/Rx" };

        public Problem Now => now; public int Done => done; public bool Solved => done == now.Steps.Count;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            result = board.Words("", 3.0, 3.2, 0.3, "047857");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 3.0, 2.6 - 0.48 * i, 0.24, "0F172A");
            for (int i = 0; i < 3; i++) arrows.Add(new AtpForcesArrow(Scene, "", "334155", "0F172A", 0.06, 0.26));
            resultant = new AtpForcesArrow(Scene, "R", "059669", "065F46", 0.08, 0.28); equilibrant = new AtpForcesArrow(Scene, "equilibrant", "DC2626", "991B1B", 0.06, 0.26);
            for (int i = 0; i < 2; i++) parts[i] = new AtpForcesVector(Scene, "F59E0B", 0.035);
            compass = board.Words("N ↑   E →", -5.5, 3.3, 0.26, "475569");
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Check, true).Visible = () => !Solved;
            Button("new", "New problem", New, true).Visible = () => Solved;
            Read("Steps", () => $"{done} of {now.Steps.Count}"); Read("Solved", () => solved.ToString());
            Table.Columns = new[] { new Column("Resultant", "N", 1), new Column("Direction"), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            New(); Ask();
        }

        static string Signed(double v) => (v >= 0 ? "+" : "−") + Num(Math.Abs(v), 1);
        static string Compass(double deg)
        {
            deg = (deg % 360 + 360) % 360; double a; string ns, ew;
            if (deg <= 90) { a = deg; ns = "north"; ew = "east"; } else if (deg <= 180) { a = 180 - deg; ns = "north"; ew = "west"; } else if (deg <= 270) { a = deg - 180; ns = "south"; ew = "west"; } else { a = 360 - deg; ns = "south"; ew = "east"; }
            return $"{Num(a, 1)}° {ns} of {ew}";
        }

        public void New()
        {
            done = 0; wrong = 0; Problem p = null;
            for (int tries = 0; p == null && tries < 200; tries++) p = Make();
            now = p; pick.Options = p.Steps[0].Options; pick.Index = 0; Message = "Three forces act on one point, as on the board. " + p.Steps[0].Ask;
        }

        Problem Make()
        {
            double[] angles = { 30, 37, 45, 53, 60 };
            var f1 = new Force { Name = "F₁", F = 5 * Random.Next(2, 13), Deg = Random.Next(2) == 0 ? 0 : 180 };
            var f2 = new Force { Name = "F₂", F = 5 * Random.Next(2, 13), Deg = Random.Next(2) == 0 ? 90 : 270 };
            double a = angles[Random.Next(angles.Length)]; int quarter = Random.Next(4);
            var f3 = new Force { Name = "F₃", F = 5 * Random.Next(2, 13), Deg = quarter * 90 + (quarter % 2 == 0 ? a : 90 - a) };
            var p = new Problem { Forces = new[] { f1, f2, f3 }, Angled = f3 };
            p.Rx = p.Forces.Sum(f => f.X); p.Ry = p.Forces.Sum(f => f.Y); p.R = Math.Sqrt(p.Rx * p.Rx + p.Ry * p.Ry);
            if (Math.Abs(p.Rx) < 2 || Math.Abs(p.Ry) < 2) return null;
            p.Theta = Math.Atan2(p.Ry, p.Rx) * 180 / Math.PI; p.Words = Compass(p.Theta);
            double ax = Math.Abs(f3.X), ay = Math.Abs(f3.Y), am = a;     // in every quarter, F₃ makes the angle a with the x-axis
            void Add(string ask, string line, string right, params (string text, string help)[] slips)
            {
                var all = new List<(string text, string help)> { (right, "") };
                foreach (var x in slips) if (all.Count < 4 && all.All(q => q.text != x.text)) all.Add(x);
                var order = Enumerable.Range(0, all.Count).OrderBy(_ => Random.Next()).ToList();
                p.Steps.Add(new Move { Ask = ask, Line = line, Options = order.Select(j => all[j].text).ToArray(), Right = order.IndexOf(0), Help = order.Select(j => all[j].help).ToArray() });
            }
            string N(double v) => Num(v, 1) + " N";
            Add($"F₃ = {Num(f3.F, 0)} N at {Num(am, 0)}° to the x-axis. What is the size of its x-component?", $"F₃x = {Num(f3.F, 0)} cos {Num(am, 0)}° = {Signed(f3.X)} N", N(ax),
                (N(ay), "The component along the axis that the angle is measured from uses cos θ."), (N(f3.F), "Only part of F₃ acts along x."), (N(f3.F * Math.Tan(am * Math.PI / 180)), "Use cos θ, not tan θ."));
            Add("What is the size of its y-component?", $"F₃y = {Num(f3.F, 0)} sin {Num(am, 0)}° = {Signed(f3.Y)} N", N(ay),
                (N(ax), "The component across the axis that the angle is measured from uses sin θ."), (N(f3.F), "Only part of F₃ acts along y."), (N(ax + ay), "Each component is a part of F₃: F sin θ."));
            Add("What is the sum of the x-components, Rx, with east positive?", $"Rx = {Signed(f1.X)} + {Signed(f3.X)} = {Signed(p.Rx)} N", Signed(p.Rx) + " N",
                (Signed(Math.Abs(f1.X) + Math.Abs(f3.X)) + " N", "Give each component its sign: east is positive, west is negative."), (Signed(-p.Rx) + " N", "East is positive: check the sign."), (Signed(f1.X + f3.F) + " N", "Use the x-component of F₃, not all of F₃."));
            Add("What is the sum of the y-components, Ry, with north positive?", $"Ry = {Signed(f2.Y)} + {Signed(f3.Y)} = {Signed(p.Ry)} N", Signed(p.Ry) + " N",
                (Signed(Math.Abs(f2.Y) + Math.Abs(f3.Y)) + " N", "Give each component its sign: north is positive, south is negative."), (Signed(-p.Ry) + " N", "North is positive: check the sign."), (Signed(f2.Y + f3.F) + " N", "Use the y-component of F₃, not all of F₃."));
            Add("What is the size of the resultant?", $"R = √(Rx² + Ry²) = √({Num(p.Rx, 1)}² + {Num(p.Ry, 1)}²) = {Num(p.R, 1)} N", N(p.R),
                (N(Math.Abs(p.Rx) + Math.Abs(p.Ry)), "Rx and Ry are at right angles: use Pythagoras, not a sum."), (N(Math.Abs(Math.Abs(p.Rx) - Math.Abs(p.Ry))), "Rx and Ry are at right angles: use Pythagoras."), (N(f1.F + f2.F + f3.F), "Forces in different directions don't simply add up."));
            double t = Math.Atan(Math.Abs(p.Ry / p.Rx)) * 180 / Math.PI, tWrong = 90 - t;
            string Dir(double from, bool flip) { var deg = Math.Atan2(Math.Sign(p.Ry) * Math.Sin(from * Math.PI / 180), Math.Sign(p.Rx) * Math.Cos(from * Math.PI / 180)) * 180 / Math.PI; return Compass(flip ? deg + 180 : deg); }
            Add("What is the direction of the resultant?", $"tan θ = {Num(Math.Abs(p.Ry), 1)}/{Num(Math.Abs(p.Rx), 1)}, θ = {Num(t, 1)}°: R is {p.Words}", p.Words,
                (Dir(tWrong, false), "tan θ = Ry/Rx gives the angle from the x-axis (east–west). You found the angle from the other axis."),
                (Dir(t, true), $"Look at the signs: Rx is {(p.Rx > 0 ? "east" : "west")} and Ry is {(p.Ry > 0 ? "north" : "south")}."),
                (Compass(t), p.Rx > 0 && p.Ry > 0 ? "Check the quarter from the signs of Rx and Ry." : $"Look at the signs: Rx is {(p.Rx > 0 ? "east" : "west")} and Ry is {(p.Ry > 0 ? "north" : "south")}."));
            Add("What is the equilibrant of the three forces?", $"Equilibrant: {Num(p.R, 1)} N, {Compass(p.Theta + 180)}", $"{N(p.R)}, {Compass(p.Theta + 180)}",
                ($"{N(p.R)}, {p.Words}", "The equilibrant balances the resultant, so it points the opposite way."), ($"0 N", "The forces aren't balanced: the resultant isn't zero."), ($"{N(p.R / 2)}, {Compass(p.Theta + 180)}", "The equilibrant is as large as the resultant."));
            return p;
        }

        public string Help(int choice) => Solved ? "" : choice == now.Steps[done].Right ? "" : now.Steps[done].Help[choice];

        void Check()
        {
            var h = Help(pick.Index);
            if (h != "") { wrong++; Message = h; return; }
            done++;
            if (Solved)
            {
                solved++; Message = $"Solved: R = {Num(now.R, 1)} N, {now.Words}. " + (wrong == 0 ? "Every step was right the first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { Math.Round(now.R, 1), now.Words, wrong });
                return;
            }
            pick.Options = now.Steps[done].Options; pick.Index = 0; Message = "Right: " + now.Steps[done - 1].Line.TrimEnd('.') + ". " + now.Steps[done].Ask;     // the line just written, readable on a phone
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 3.0 : 2.9, 0, phone ? 23 : 20, 0, 3);
            var o = board.At(-3.3, 0.6, 0.07); double big = Math.Max(now.Forces.Max(f => f.F), now.R), k = 2.6 / big;
            for (int i = 0; i < 3; i++)
            {
                var f = now.Forces[i]; arrows[i].Name.Text = $"{f.Name} = {Num(f.F, 0)} N";
                arrows[i].Show(o, f.Way * f.F * k, f.Way * 0.45 + new V3(Math.Abs(f.Way.Y) > 0.9 ? 0.9 : 0, Math.Abs(f.Way.X) > 0.9 ? 0.25 : 0, -0.02));
            }
            var a = now.Angled; bool comps = done >= 2;
            parts[0].Show(o + new V3(0, 0, -0.01), new V3(a.X, 0, 0) * k, comps); parts[1].Show(o + new V3(a.X * k, 0, -0.01), new V3(0, a.Y, 0) * k, comps);
            var r = new V3(now.Rx, now.Ry, 0);
            if (done >= 6) resultant.Show(o + new V3(0, 0, -0.02), r * k, r.Unit * 0.4 + new V3(0, 0.15, -0.02)); else resultant.Hide();
            if (Solved) equilibrant.Show(o + new V3(0, 0, -0.02), r * -k, r.Unit * -0.5 + new V3(0, -0.2, -0.02)); else equilibrant.Hide();
            var lines = now.Steps.Take(done).Select(s => s.Line).ToList();
            for (int i = 0; i < log.Length; i++) log[i].Text = i < lines.Count ? lines[i] : "";
            result.Text = done >= 6 ? $"R = {Num(now.R, 1)} N, {now.Words}" : "";
        }

        protected override Cell[] Measure() { Message = "Each problem that you solve is recorded by itself."; return null; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "A resultant in words", Marks = 2, Ask = "Which statement defines the resultant of a number of vectors?",
                Options = new[] { "The single vector that has the same effect as all the original vectors acting together", "The largest of the vectors", "The vector that balances all the other vectors", "The sum of the sizes of the vectors" },
                Why = "The resultant replaces all the vectors. The vector that balances them is the equilibrant.",
                Slips = { new Slip { Option = 1, Code = "largest", Help = "The resultant replaces ALL the vectors." }, new Slip { Option = 2, Code = "equilibrant", Help = "That is the equilibrant." }, new Slip { Option = 3, Code = "sizes", Help = "Directions matter: vectors add by components." } }
            });
            double f = 10 * Random.Next(2, 9), ang = new[] { 30.0, 45, 60 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "A component", Marks = 2, Unit = "N", Within = 0.02,
                Ask = $"A force of {Num(f, 0)} N acts at {Num(ang, 0)}° above the horizontal. Calculate its horizontal component.",
                Answer = () => f * Math.Cos(ang * Math.PI / 180),
                Working = () => new[] { $"Fx = F cos θ = {Num(f, 0)} × cos {Num(ang, 0)}°", $"Fx = {Num(f * Math.Cos(ang * Math.PI / 180), 1)} N" },
                Why = "The component along the axis that the angle is measured from is F cos θ.",
                Slips = ang == 45 ? new List<Slip> { new Slip { Value = () => f, Code = "whole-force", Help = "Only part of the force acts horizontally." } } : new List<Slip> { new Slip { Value = () => f * Math.Sin(ang * Math.PI / 180), Code = "sin", Help = "Use cos θ for the component along the axis that the angle is measured from." }, new Slip { Value = () => f, Code = "whole-force", Help = "Only part of the force acts horizontally." } }
            });
            double rx = 5 * Random.Next(2, 8), ry = 5 * Random.Next(2, 8);
            Questions.Add(new Question
            {
                Concept = "Resultant from components", Marks = 3, Unit = "N", Within = 0.02,
                Ask = $"The x-components of some forces add up to {Num(rx, 0)} N east, and the y-components to {Num(ry, 0)} N north. Calculate the size of the resultant.",
                Answer = () => Math.Sqrt(rx * rx + ry * ry),
                Working = () => new[] { "R² = Rx² + Ry²", $"R = √({Num(rx, 0)}² + {Num(ry, 0)}²) = {Num(Math.Sqrt(rx * rx + ry * ry), 1)} N" },
                Why = "Rx and Ry are at right angles, so use Pythagoras.",
                Slips = { new Slip { Value = () => rx + ry, Code = "added", Help = "Rx and Ry are at right angles: use Pythagoras." } }
            });
            Questions.Add(new Question
            {
                Concept = "Forces in equilibrium", Marks = 2, Ask = "Three forces act on a point, and the point stays at rest. What is true?",
                Options = new[] { "The resultant of the three forces is zero", "The three forces are equal in size", "The forces all act in the same direction", "There is no force on the point" },
                Why = "In equilibrium the forces add to zero: their head-to-tail diagram is a closed triangle.",
                Slips = { new Slip { Option = 1, Code = "equal", Help = "The forces can have different sizes and still balance." }, new Slip { Option = 2, Code = "same-direction", Help = "Forces in one direction can't balance." }, new Slip { Option = 3, Code = "no-force", Help = "Three forces act; their resultant is zero." } }
            });
        }
    }
}
