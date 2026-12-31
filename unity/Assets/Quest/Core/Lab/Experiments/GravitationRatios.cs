using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, universal gravitation: reasoning with ratios. Gravitation is about 6 % of the written marks of Paper 1 in the November
    /// papers of 2022 to 2025. Beside the calculation, which the shelf's `exam-newton-gravitation` covers, the papers ask what happens to
    /// the force when the masses or the distance change, what g is on another planet, and what an object weighs high above the surface,
    /// often as multiple choice (see docs/physical-sciences-grade-11-plan.md). The board takes each in steps: the factor from the masses,
    /// the factor from the distance, then the new force, g or weight. The wrong choices are the slips the examiners report: a distance
    /// that is not squared, a height measured from the surface instead of the centre.
    /// </summary>
    public class GravitationRatios : Experiment, IGrade11
    {
        public const double G = 6.67e-11, Earth = 9.8;
        public static readonly string[] Kinds = { "Two bodies: masses and distance change", "Another planet: g and weight", "High above the surface" };
        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; }
        public class Problem { public int Kind; public int A, B, C, D; public double Start, End; public string Story, Unit; public List<Move> Steps = new List<Move>(); }

        Problem now; int done, wrong, solved;
        AtpForcesBoard board; Sign story, result; readonly Sign[] log = new Sign[4]; readonly Shape[] bodies = new Shape[2]; readonly Sign[] labels = new Sign[3]; LabChoice kind, pick;

        public override string Id => "gravitation-ratios";
        public override string Title => "Universal gravitation: what changes when masses and distances change";
        public override string Topic => "Universal gravitation";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use Newton's law of universal gravitation as a ratio: find what happens to the force, to g or to a weight when the masses, the distance or the planet change.";
        public override string[] Method => new[]
        {
            "Choose a kind of problem and read what changes.",
            "Find the factor from the masses: the force is directly proportional to each mass.",
            "Find the factor from the distance: the force is inversely proportional to the SQUARE of the distance between the centres.",
            "Multiply the old value by both factors."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The masses and the distance between the centres"), ("Dependent", "The gravitational force, g or the weight"), ("Controlled", "G, the universal gravitational constant") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is reasoning only." };
        public override string Model => "The bodies are spheres, so each acts as if all its mass were at its centre. g on Earth is taken as 9,8 m·s⁻².";
        public override string[] DataSheet => new[] { "F = Gm<sub>1</sub>m<sub>2</sub>/r²", "g = GM/r²", "w = mg", "G = 6,67 × 10⁻¹¹ N·m²·kg⁻²", "g = 9,8 m·s⁻² on Earth" };

        public Problem Now => now; public int Done => done; public bool Solved => done == now.Steps.Count;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            story = board.Words("", 0, 3.3, 0.27); result = board.Words("", 0, -0.35, 0.32, "047857");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 0, -0.95 - 0.5 * i, 0.27, "0F172A");
            for (int i = 0; i < 2; i++) bodies[i] = Scene.Shape(i == 0 ? "64748B" : "2563EB", 1, true);
            for (int i = 0; i < 3; i++) labels[i] = board.Words("", 0, 0, 0.28);
            kind = Choice("kind", "Kind of problem", Kinds, New);
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Check, true).Visible = () => !Solved;
            Button("new", "New problem", New, true).Visible = () => Solved;
            Read("Steps", () => $"{done} of {now.Steps.Count}"); Read("Solved", () => solved.ToString());
            Table.Columns = new[] { new Column("Kind"), new Column("Factor"), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            New(); Ask();
        }

        static int Gcd(int a, int b) { while (b != 0) { int t = a % b; a = b; b = t; } return Math.Abs(a); }
        /// <summary>A factor as a fraction in its lowest terms, such as "× 3/4" or "× 2".</summary>
        public static string Factor(int n, int d) { int g = Gcd(n, d); n /= g; d /= g; return d == 1 ? $"× {n}" : $"× {n}/{d}"; }

        public void New()
        {
            done = 0; wrong = 0; now = Make(kind.Index); pick.Options = now.Steps[0].Options; pick.Index = 0; Message = now.Story + " " + now.Steps[0].Ask;
        }

        void Add(Problem p, string ask, string line, string right, params (string text, string help)[] slips)
        {
            var all = new List<(string text, string help)> { (right, "") };
            foreach (var x in slips) if (all.Count < 4 && all.All(a => a.text != x.text)) all.Add(x);
            var order = Enumerable.Range(0, all.Count).OrderBy(_ => Random.Next()).ToList();
            p.Steps.Add(new Move { Ask = ask, Line = line, Options = order.Select(j => all[j].text).ToArray(), Right = order.IndexOf(0), Help = order.Select(j => all[j].help).ToArray() });
        }

        Problem Make(int k)
        {
            var p = new Problem { Kind = k };
            if (k == 0)
            {
                p.A = Random.Next(1, 4); p.B = Random.Next(2, 4); p.C = Random.Next(2, 4); if (Random.Next(3) == 0) { p.D = p.C; p.C = 1; } else p.D = 1;     // r becomes C/D times as large
                double f0 = 2 * Random.Next(2, 10); p.Start = f0; p.End = f0 * p.A * p.B * p.D * p.D / (p.C * p.C); p.Unit = "N";
                string r = p.C > 1 ? $"{p.C} times as large" : $"1/{p.D} of what it was";
                p.Story = $"Two bodies attract each other with a force of {Num(f0, 0)} N. " + (p.A == 1 ? $"One mass stays the same, the other becomes {p.B} times as large" : $"One mass becomes {p.A} times as large, the other {p.B} times") + $", and the distance between their centres becomes {r}.";
                int mass = p.A * p.B;
                Add(p, "By what factor do the masses change the force?", $"Masses: {Factor(mass, 1)}", Factor(mass, 1),
                    (Factor(p.A + p.B, 1) == Factor(mass, 1) ? Factor(mass + 1, 1) : Factor(p.A + p.B, 1), "F is proportional to the PRODUCT of the masses: multiply the factors."),
                    (Factor(mass * mass, 1), "F is directly proportional to each mass, not to its square."), (Factor(1, mass), "A larger mass gives a larger force."));
                Add(p, "By what factor does the distance change the force?", $"Distance: {Factor(p.D * p.D, p.C * p.C)}", Factor(p.D * p.D, p.C * p.C),
                    (Factor(p.D, p.C), "F is inversely proportional to the SQUARE of the distance."), (Factor(p.C * p.C, p.D * p.D), "A larger distance gives a smaller force."), (Factor(p.C, p.D), "A larger distance gives a smaller force, and the distance is squared."));
                Add(p, "What is the new force?", $"F = {Num(f0, 0)} N {Factor(mass * p.D * p.D, p.C * p.C)} = {Num(p.End, 2)} N", $"{Num(p.End, 2)} N",
                    ($"{Num(f0 * mass * p.D / p.C, 2)} N", "Square the distance factor."), ($"{Num(f0 * mass * p.C * p.C / (p.D * p.D), 2)} N", "A larger distance makes the force smaller."), ($"{Num(f0 * p.D * p.D / (p.C * p.C), 2)} N", "Include the factor from the masses too."));
            }
            else if (k == 1)
            {
                p.A = Random.Next(2, 9); p.C = Random.Next(2, 4); if (p.A == p.C * p.C) p.A++;
                int person = 10 * Random.Next(5, 9); double g = Earth * p.A / (p.C * p.C); p.Start = Earth; p.End = person * g; p.Unit = "N";
                p.Story = $"Planet X has {p.A} times the mass of the Earth and {p.C} times its radius. A learner has a mass of {person} kg.";
                Add(p, "By what factor does the mass of the planet change g?", $"Mass: {Factor(p.A, 1)}", Factor(p.A, 1),
                    (Factor(1, p.A), "g = GM/r²: a larger mass gives a larger g."), (Factor(p.A * p.A, 1), "g is directly proportional to M, not to M²."), (Factor(1, 1), "The planet's mass counts: g = GM/r²."));
                Add(p, "By what factor does the radius of the planet change g?", $"Radius: {Factor(1, p.C * p.C)}", Factor(1, p.C * p.C),
                    (Factor(1, p.C), "g is inversely proportional to the SQUARE of the radius."), (Factor(p.C * p.C, 1), "A larger radius puts the surface further from the centre: g is smaller."), (Factor(p.C, 1), "A larger radius gives a smaller g."));
                Add(p, "What is g on the surface of planet X?", $"g = 9,8 {Factor(p.A, p.C * p.C)} = {Num(g, 2)} m·s⁻²", $"{Num(g, 2)} m·s⁻²",
                    ($"{Num(Earth * p.A / p.C, 2)} m·s⁻²", "Square the radius factor."), ($"{Num(Earth * p.A * p.C * p.C, 2)} m·s⁻²", "A larger radius makes g smaller."), ($"{Num(Earth, 2)} m·s⁻²", "g is 9,8 m·s⁻² only on Earth."));
                Add(p, "What does the learner weigh on planet X?", $"w = mg = {person} × {Num(g, 2)} = {Num(p.End, 1)} N", $"{Num(p.End, 1)} N",
                    ($"{person} kg", "Mass stays the same everywhere. Weight is the force: w = mg."), ($"{Num(person * Earth, 1)} N", "That is the weight on Earth. Use g on planet X."), ($"{Num(person / g, 1)} N", "w = mg: multiply."));
            }
            else
            {
                p.A = Random.Next(1, 4); int w0 = 100 * Random.Next(5, 13); p.Start = w0; p.End = (double)w0 / ((p.A + 1) * (p.A + 1)); p.Unit = "N";
                string h = p.A == 1 ? "a height equal to the radius of the Earth" : $"a height of {p.A} Earth radii";
                p.Story = $"A satellite weighs {w0} N on the Earth's surface. It is lifted to {h} above the surface.";
                Add(p, "How far is the satellite from the Earth's CENTRE, in Earth radii?", $"r = R + h = {p.A + 1} R", $"{p.A + 1} R",
                    ($"{p.A} R", "That is the height above the surface. Measure r from the centre of the Earth: add the radius."), ($"{p.A + 2} R", "Add the radius once: r = R + h."), ($"{Num(p.A + 0.5, 1)} R", "r = R + h."));
                int r = p.A + 1;
                Add(p, "By what factor does the weight change?", $"Distance from the centre {r} times as large: {Factor(1, r * r)}", Factor(1, r * r),
                    (Factor(1, p.A * p.A), "Use the distance from the centre, R + h, not the height."), (Factor(1, r), "The force is inversely proportional to the SQUARE of the distance."), (Factor(r * r, 1), "Further away, the weight is smaller."));
                Add(p, "What does the satellite weigh there?", $"w = {w0} N {Factor(1, r * r)} = {Num(p.End, 1)} N", $"{Num(p.End, 1)} N",
                    ($"{Num((double)w0 / r, 1)} N", "Square the distance factor."), ($"{Num((double)w0 / (p.A * p.A), 1)} N", "Use R + h, the distance from the centre."), ("0 N", "Gravity doesn't stop at a height: it gets weaker."));
            }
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
                solved++; Message = "Solved. " + (wrong == 0 ? "Every step was right the first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { Kinds[now.Kind], now.Steps[now.Steps.Count - 1].Line.Split('=').Last().Trim(), wrong });
                return;
            }
            pick.Options = now.Steps[done].Options; pick.Index = 0; Message = "Right: " + now.Steps[done - 1].Line.TrimEnd('.') + ". " + now.Steps[done].Ask;     // the line just written, readable on a phone
        }

        void Disc(Shape s, V3 at, double r) { var pts = new List<V3> { V3.Zero }; var tri = new List<int>(); for (int i = 0; i < 28; i++) { double a = -2 * Math.PI * i / 28; pts.Add(new V3(Math.Cos(a) * r, Math.Sin(a) * r, 0)); tri.AddRange(new[] { 0, 1 + i, 1 + (i + 1) % 28 }); } s.Set(pts, tri); s.At = at; }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 3.0 : 2.9, 0, phone ? 23 : 20, 0, 3);
            story.Text = phone ? "" : now.Story.Length > 105 ? now.Story.Substring(0, now.Story.LastIndexOf(' ', 105)) + " …" : now.Story;
            var p = now;
            if (p.Kind == 0)
            {
                double r = Solved ? 3.0 * p.C / p.D : 3.0; r = Math.Min(r, 8.5);
                double m1 = 0.35 * Math.Sqrt(Solved ? p.A : 1), m2 = 0.35 * Math.Sqrt(Solved ? p.B : 1);
                Disc(bodies[0], board.At(-r / 2, 1.5, 0.06), m1); Disc(bodies[1], board.At(r / 2, 1.5, 0.06), m2);
                labels[0].At = board.At(-r / 2, 2.3, 0.05); labels[0].Text = Solved && p.A > 1 ? $"{p.A}m₁" : "m₁"; labels[1].At = board.At(r / 2, 2.3, 0.05); labels[1].Text = Solved ? $"{p.B}m₂" : "m₂";
                labels[2].At = board.At(0, 0.85, 0.05); labels[2].Text = Solved ? (p.C > 1 ? $"{p.C}r" : $"r/{p.D}") : "r";
            }
            else
            {
                double R = p.Kind == 1 && Solved ? Math.Min(1.4, 0.5 * p.C) : 0.9; Disc(bodies[0], board.At(-3.0, 1.2, 0.06), R);
                labels[0].At = board.At(-3.0, 1.2 - R - 0.3, 0.05); labels[0].Text = p.Kind == 1 ? (Solved ? $"Planet X: {p.A}M, {p.C}R" : "Planet X") : "Earth";
                if (p.Kind == 2) { double h = 0.9 * (p.A + 1); Disc(bodies[1], board.At(-3.0 + h, 1.2, 0.06), 0.12); labels[1].At = board.At(-3.0 + h, 1.6, 0.05); labels[1].Text = "satellite"; labels[2].At = board.At(-3.0 + h / 2, 0.85, 0.05); labels[2].Text = done >= 1 ? $"r = {p.A + 1}R" : "r = ?"; bodies[1].Visible = true; }
                else { bodies[1].Visible = false; labels[1].Text = labels[2].Text = ""; }
            }
            if (p.Kind != 2) bodies[1].Visible = p.Kind == 0;
            var lines = p.Steps.Take(done).Select(s => s.Line).ToList();
            for (int i = 0; i < log.Length; i++) log[i].Text = i < lines.Count ? lines[i] : "";
            result.Text = Solved ? "Answer: " + lines.Last().Split('=').Last().Trim() : "";
        }

        protected override Cell[] Measure() { Message = "Each problem that you solve is recorded by itself."; return null; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Doubling the distance", Marks = 2, Ask = "The distance between the centres of two bodies is doubled. What happens to the gravitational force between them?",
                Options = new[] { "It becomes a quarter of what it was", "It becomes half of what it was", "It doubles", "It stays the same" },
                Why = "F is inversely proportional to r²: 2² = 4, so F becomes F/4.",
                Slips = { new Slip { Option = 1, Code = "not-squared", Help = "Square the factor of the distance." }, new Slip { Option = 2, Code = "direct", Help = "Further apart, the force is weaker." }, new Slip { Option = 3, Code = "same", Help = "The force depends on the distance." } }
            });
            Questions.Add(new Question
            {
                Concept = "Mass and weight", Marks = 2, Ask = "An astronaut goes from the Earth to the Moon. Which statement is true?",
                Options = new[] { "Her mass stays the same, but her weight is smaller", "Her mass and her weight are both smaller", "Her weight stays the same, but her mass is smaller", "Her mass and her weight stay the same" },
                Why = "Mass is the amount of matter; weight is the gravitational force, w = mg, and g on the Moon is smaller.",
                Slips = { new Slip { Option = 1, Code = "mass-changes", Help = "Mass doesn't change from place to place." }, new Slip { Option = 2, Code = "reversed", Help = "Weight is the force, and it depends on g." }, new Slip { Option = 3, Code = "no-change", Help = "g on the Moon is about a sixth of g on Earth." } }
            });
            double m = Random.Next(2, 9) * 1e24, r = Random.Next(3, 8) * 1e6, gp = G * m / (r * r);
            Questions.Add(new Question
            {
                Concept = "g on a planet", Marks = 3, Unit = "m·s⁻²", Within = 0.02,
                Ask = $"A planet has a mass of {Num(m / 1e24, 0)} × 10²⁴ kg and a radius of {Num(r / 1e6, 0)} × 10⁶ m. Calculate the gravitational acceleration on its surface.",
                Answer = () => gp,
                Working = () => new[] { "g = GM/r²", $"g = 6,67 × 10⁻¹¹ × {Num(m / 1e24, 0)} × 10²⁴ / ({Num(r / 1e6, 0)} × 10⁶)²", $"g = {Num(gp, 2)} m·s⁻²" },
                Why = "Use the planet's mass and its radius, the distance from its centre to the surface.",
                Slips = { new Slip { Value = () => G * m / r, Code = "not-squared", Help = "Square the radius." }, new Slip { Value = () => G * m / (r * r) * 1e3, Code = "km", Help = "The radius is already in m." } }
            });
        }
    }
}
