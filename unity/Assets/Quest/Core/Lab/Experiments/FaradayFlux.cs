using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, electromagnetism: the flux and Faraday's law board. Electromagnetism is about 8 % of the written marks of Paper 1 in the
    /// November papers of 2022 to 2025, and half of those marks are one calculation: the flux through a coil, Φ = BA cos θ, before and
    /// after a change, and the induced emf, ε = −NΔΦ/Δt (see docs/physical-sciences-grade-11-plan.md). The shelf's `electromagnetic-induction`
    /// shows what changes an emf. This board takes the calculation one step at a time, with the slips the examiners report as wrong
    /// choices: an area left in cm², sin θ for cos θ, the angle with the plane taken for the angle with the normal, N left out.
    /// The coil is drawn edge-on, with its normal and the field lines at angle θ to it.
    /// </summary>
    public class FaradayFlux : Experiment, IGrade11
    {
        public static readonly string[] Kinds = { "The field changes", "The coil turns", "The coil leaves the field" };
        public class Move { public string Ask, Line; public string[] Options; public int Right; public string[] Help; public double Value; }
        public class Problem
        {
            public int Kind; public bool Round; public double Side, B1, B2, T1, T2, Dt, R; public int N;
            public double A, F1, F2, DF, Emf, I;
            public string Story; public List<Move> Steps = new List<Move>();
        }

        Problem now; int done, wrong, solved;
        AtpForcesBoard board; Sign story, result, coilName, normalName, angleName; readonly Sign[] log = new Sign[6]; Shape coil, normal; readonly AtpForcesVector[] field = new AtpForcesVector[3];
        LabChoice kind, pick;

        public override string Id => "faraday-flux";
        public override string Title => "Flux and Faraday's law, step by step";
        public override string Topic => "Electromagnetism";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Calculate the magnetic flux through a coil before and after a change, and the emf and current that the change induces.";
        public override string[] Method => new[]
        {
            "Choose what changes: the field, the angle of the coil, or how much of the coil is in the field.",
            "Find the area of the coil in m², then the flux Φ = BA cos θ before and after. θ is the angle between the field and the normal to the coil.",
            "Find the change in flux, then the emf from Faraday's law, and the current.",
            "Each step is a choice. A wrong choice tells you what went wrong."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "What changes: B, θ or the area in the field"), ("Dependent", "The induced emf and current"), ("Controlled", "The number of turns and the resistance of the coil") };
        public override string[] Safety => new[] { "Nothing to look out for: this activity is calculation only." };
        public override string Model => "The field is uniform over the coil, and the change happens at a steady rate, so the emf is the same throughout the time.";
        public override string[] DataSheet => new[] { "Φ = BA cos θ", "ε = −NΔΦ/Δt", "I = V/R", "1 cm² = 10⁻⁴ m²" };

        public Problem Now => now; public int Done => done; public bool Solved => done == now.Steps.Count;

        protected override void Build()
        {
            Scene.Room = ""; Scene.Look(0, 2.9, 0, 20, 0, 3);
            board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07);
            story = board.Words("", 0, 3.35, 0.27); result = board.Words("", 2.6, 2.6, 0.3, "047857");
            for (int i = 0; i < log.Length; i++) log[i] = board.Words("", 2.6, 1.95 - 0.5 * i, 0.25, "0F172A");
            coil = Scene.Shape("B45309", 1, true); normal = Scene.Shape("0F172A", 1, true);
            for (int i = 0; i < 3; i++) field[i] = new AtpForcesVector(Scene, "2563EB", 0.05);
            coilName = board.Words("coil, edge-on", -3.6, -0.9, 0.24, "B45309"); normalName = board.Words("normal", 0, 0, 0.24); angleName = board.Words("", 0, 0, 0.26, "1D4ED8");
            kind = Choice("kind", "What changes", Kinds, New);
            pick = Choice("pick", "Your choice", new[] { "" }); pick.Visible = () => !Solved;
            Button("check", "Check this step", Check, true).Visible = () => !Solved;
            Button("new", "New problem", New, true).Visible = () => Solved;
            Read("Steps", () => $"{done} of {now.Steps.Count}"); Read("Solved", () => solved.ToString());
            Table.Columns = new[] { new Column("What changes"), new Column("emf", "V", 3), new Column("Wrong choices", "", 0) }; Table.Needed = 0;
            New(); Ask();
        }

        static string Sci(double v)
        {
            if (v == 0) return "0";
            int e = (int)Math.Floor(Math.Log10(Math.Abs(v))); if (e >= -2 && e <= 3) return Num(v, e >= 1 ? 1 : e == 0 ? 2 : 3 - e);
            double m = v / Math.Pow(10, e); if (Math.Round(m, 2) >= 10) { m /= 10; e++; }
            const string sup = "⁰¹²³⁴⁵⁶⁷⁸⁹"; string p = string.Concat(Math.Abs(e).ToString().Select(ch => sup[ch - '0']));
            return $"{Num(m, 2)} × 10{(e < 0 ? "⁻" : "")}{p}";
        }

        public void New()
        {
            done = 0; wrong = 0; Problem p = null;
            for (int tries = 0; p == null && tries < 100; tries++) p = Make(kind.Index);
            now = p; pick.Options = p.Steps[0].Options; pick.Index = 0; Message = p.Story + " " + p.Steps[0].Ask;
        }

        Problem Make(int k)
        {
            double[] angles = { 0, 30, 60 };
            var p = new Problem { Kind = k, Round = Random.Next(2) == 0, Side = 2 * Random.Next(2, 8), N = 50 * Random.Next(1, 7), Dt = 0.05 * Random.Next(1, 9), R = Random.Next(2, 13) };
            double b = 0.05 * Random.Next(2, 9);
            if (k == 0) { p.B1 = b; p.B2 = b + 0.05 * Random.Next(2, 7) * (Random.Next(2) == 0 ? 1 : -1); p.T1 = p.T2 = angles[Random.Next(3)]; if (p.B2 <= 0) return null; }
            else if (k == 1) { p.B1 = p.B2 = b; p.T1 = Random.Next(2) == 0 ? 0 : 30; p.T2 = 90; }
            else { p.B1 = b; p.B2 = 0; p.T1 = p.T2 = angles[Random.Next(2)]; }
            double r = p.Side / 100; p.A = p.Round ? Math.PI * r * r : r * r;
            p.F1 = p.B1 * p.A * Math.Cos(p.T1 * Math.PI / 180); p.F2 = p.B2 * p.A * Math.Cos(p.T2 * Math.PI / 180); if (Math.Abs(p.F2) < 1e-12) p.F2 = 0;
            p.DF = p.F2 - p.F1; p.Emf = p.N * Math.Abs(p.DF) / p.Dt; p.I = p.Emf / p.R;
            if (p.Emf < 0.05 || p.Emf > 100) return null;
            string shape = p.Round ? $"a circular coil of radius {Num(p.Side, 0)} cm" : $"a square coil of side {Num(p.Side, 0)} cm";
            p.Story = k == 0 ? $"A field through {shape} with {p.N} turns changes from {Num(p.B1, 2)} T to {Num(p.B2, 2)} T in {Num(p.Dt, 2)} s. The field makes {Num(p.T1, 0)}° with the normal to the coil. The coil's resistance is {Num(p.R, 0)} Ω."
                : k == 1 ? $"{Cap(shape)} with {p.N} turns is in a field of {Num(p.B1, 2)} T, at {Num(p.T1, 0)}° to its normal. In {Num(p.Dt, 2)} s it turns until its plane is parallel to the field. The coil's resistance is {Num(p.R, 0)} Ω."
                : $"{Cap(shape)} with {p.N} turns is in a field of {Num(p.B1, 2)} T, at {Num(p.T1, 0)}° to its normal. It is pulled out of the field in {Num(p.Dt, 2)} s. The coil's resistance is {Num(p.R, 0)} Ω.";

            Move Step(string ask, string unit, double right, string line, params (double v, string help)[] slips)
            {
                var all = new List<(double v, string help)> { (right, "") };
                foreach (var s in slips) if (all.Count < 4 && !double.IsNaN(s.v) && all.All(a => Math.Abs(a.v - s.v) > 0.04 * Math.Max(Math.Abs(a.v), Math.Abs(s.v)) + 1e-12)) all.Add(s);
                if (all.Count < 3) return null;
                var order = Enumerable.Range(0, all.Count).OrderBy(_ => Random.Next()).ToList();
                return new Move { Ask = ask, Line = line, Value = right, Options = order.Select(j => Sci(all[j].v) + " " + unit).ToArray(), Right = order.IndexOf(0), Help = order.Select(j => all[j].help).ToArray() };
            }
            double r0 = p.Side / 100, s1 = Math.Sin(p.T1 * Math.PI / 180);
            var steps = new List<Move>
            {
                p.Round
                ? Step("What is the area of the coil in m²?", "m²", p.A, $"A = πr² = π × {Num(r0, 2)}² = {Sci(p.A)} m²",
                    (Math.PI * p.Side * p.Side, "Change cm into m before you square: 1 cm = 0,01 m."), (2 * Math.PI * r0, "2πr is the length of the circle. The area is πr²."), (Math.PI * 4 * r0 * r0, "The radius is given, not the diameter."))
                : Step("What is the area of the coil in m²?", "m²", p.A, $"A = l² = {Num(r0, 2)}² = {Sci(p.A)} m²",
                    (p.Side * p.Side, "Change cm into m before you square: 1 cm = 0,01 m."), (4 * r0, "4l is the distance round the square. The area is l²."), (r0 * r0 * 1e-2, "1 cm² = 10⁻⁴ m². Square the side in m.")),
                Step("What is the flux through the coil at the start?", "Wb", p.F1, $"Φ₁ = BA cos θ = {Num(p.B1, 2)} × {Sci(p.A)} × cos {Num(p.T1, 0)}° = {Sci(p.F1)} Wb",
                    (p.T1 == 0 ? p.B1 * p.A * 0.5 : p.B1 * p.A * s1, p.T1 == 0 ? "The field is along the normal, θ = 0°, so cos θ = 1: all of BA passes through." : "θ is the angle between the field and the NORMAL to the coil: use cos θ, not sin θ."),
                    (p.N * p.F1, "Flux is for one turn. N comes in only with the emf."), (p.B1 / p.A, "Φ = BA cos θ: multiply B by the area."))
            };
            if (k == 0) steps.Add(Step("What is the flux at the end?", "Wb", p.F2, $"Φ₂ = {Num(p.B2, 2)} × {Sci(p.A)} × cos {Num(p.T2, 0)}° = {Sci(p.F2)} Wb",
                (p.B2 * p.A * (p.T2 == 0 ? 0.5 : Math.Sin(p.T2 * Math.PI / 180)), "θ is the angle with the normal: use cos θ."), (p.F1, "The field has changed: use the new B."), (p.N * p.F2, "Flux is for one turn.")));
            if (k == 1) steps.Add(Step("What is the flux at the end, with the plane parallel to the field?", "Wb", 0, $"Φ₂ = BA cos 90° = 0 Wb",
                (p.B1 * p.A, "With the plane parallel to the field, the field is at 90° to the normal: cos 90° = 0. No field lines pass through."), (p.F1, "The coil has turned: the angle is now 90°."), (p.B1 * p.A * 0.5, "cos 90° = 0.")));
            if (k == 2) steps.Add(Step("What is the flux at the end, out of the field?", "Wb", 0, "Φ₂ = 0 Wb: no field passes through the coil",
                (p.F1, "Out of the field, B = 0 through the coil."), (p.F1 / 2, "The whole coil is out of the field."), (p.B1 * p.A, "Out of the field, B = 0 through the coil.")));
            steps.Add(Step("What is the size of the change in flux, ΔΦ?", "Wb", Math.Abs(p.DF), $"ΔΦ = Φ₂ − Φ₁ = {Sci(p.F2)} − {Sci(p.F1)} = {Sci(p.DF)} Wb",
                (Math.Abs(p.F2) + Math.Abs(p.F1), "ΔΦ is the difference: final take away initial."), (Math.Abs(p.F2 != 0 ? p.F2 : p.F1) * 2, "ΔΦ is final flux take away initial flux."), (Math.Abs(p.DF) * p.N, "Keep N for the emf.")));
            steps.Add(Step("What is the size of the induced emf?", "V", p.Emf, $"ε = NΔΦ/Δt = {p.N} × {Sci(Math.Abs(p.DF))} / {Num(p.Dt, 2)} = {Sci(p.Emf)} V",
                (Math.Abs(p.DF) / p.Dt, "Each of the N turns adds its own emf: multiply by N."), (p.N * Math.Abs(p.DF) * p.Dt, "Divide by the time: ε = −NΔΦ/Δt."), (p.N * Math.Abs(p.F2 == 0 ? p.F1 : p.F2) / p.Dt, "Use the change in flux, ΔΦ, not the flux itself.")));
            steps.Add(Step("What current flows in the coil?", "A", p.I, $"I = ε/R = {Sci(p.Emf)} / {Num(p.R, 0)} = {Sci(p.I)} A",
                (p.Emf * p.R, "I = V/R: divide by the resistance."), (Math.Abs(p.DF) / p.Dt / p.R, "Use the emf of the whole coil, with its N turns."), (p.R / p.Emf, "I = V/R: the emf over the resistance.")));
            if (steps.Any(s => s == null)) return null;
            p.Steps = steps; return p;
        }

        static string Cap(string t) => char.ToUpper(t[0]) + t.Substring(1);

        public string Help(int choice) => Solved ? "" : choice == now.Steps[done].Right ? "" : now.Steps[done].Help[choice];

        void Check()
        {
            var h = Help(pick.Index);
            if (h != "") { wrong++; Message = h; return; }
            done++;
            if (Solved)
            {
                solved++; Message = $"Solved: ε = {Sci(now.Emf)} V and I = {Sci(now.I)} A. " + (wrong == 0 ? "Every step was right the first time." : $"{wrong} wrong choice{(wrong == 1 ? "" : "s")} on the way.");
                if (Table.Rows.Count < Table.MaxRows) Table.Rows.Add(new Cell[] { Kinds[now.Kind], Math.Round(now.Emf, 3), wrong });
                return;
            }
            pick.Options = now.Steps[done].Options; pick.Index = 0; Message = "Right: " + now.Steps[done - 1].Line.TrimEnd('.') + ". " + now.Steps[done].Ask;     // the line just written, readable on a phone
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560;
            Scene.Look(0, phone ? 3.0 : 2.9, 0, phone ? 23 : 20, 0, 3);
            story.Text = phone ? "" : now.Story.Length > 100 ? now.Story.Substring(0, now.Story.LastIndexOf(' ', 100)) + " …" : now.Story;
            // the coil edge-on. The field keeps one direction, θ₁ from the first normal; a turning coil turns its normal away from it.
            bool after = done >= 3; double now1 = now.T1 * Math.PI / 180, cur = (after ? now.T2 : now.T1) * Math.PI / 180, b = after ? now.B2 : now.B1;
            var c = board.At(-3.6, 0.9, 0.06);
            var f = new V3(Math.Sin(now1), Math.Cos(now1), 0); var n = new V3(Math.Sin(now1 - cur), Math.Cos(now1 - cur), 0); var plane = new V3(n.Y, -n.X, 0);
            coil.At = c; coil.Tube(new[] { plane * -1.3, plane * 1.3 }, 0.09, 6);
            normal.At = c; normal.Arrow(V3.Zero, n * 1.8, 0.035); normalName.At = c + n * 2.1 + new V3(0, 0, -0.02);
            var side = new V3(-f.Y, f.X, 0);
            bool on = !(now.Kind == 2 && after) && b > 0;
            for (int i = 0; i < 3; i++) field[i].Show(c - f * 1.6 + side * ((i - 1) * 0.8 + 0.4) + new V3(0, 0, -0.02), f * 3.2, on);
            angleName.At = c + (n + f).Unit * 1.1 + new V3(0.45, 0, -0.03); angleName.Text = $"θ = {Num(after ? now.T2 : now.T1, 0)}°";
            coilName.Text = $"coil, edge-on: {now.N} turns";
            var lines = now.Steps.Take(done).Select(s => s.Line).ToList();
            for (int i = 0; i < log.Length; i++) log[i].Text = i < lines.Count ? lines[i] : "";
            result.Text = Solved ? $"ε = {Sci(now.Emf)} V,  I = {Sci(now.I)} A" : "";
        }

        protected override Cell[] Measure() { Message = "Each problem that you solve is recorded by itself."; return null; }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Faraday's law in words", Marks = 2, Ask = "Which statement is Faraday's law of electromagnetic induction?",
                Options = new[] { "The emf induced in a conductor is directly proportional to the rate of change of magnetic flux through the conductor", "The emf induced is directly proportional to the magnetic flux through the conductor", "The induced current opposes the change that causes it", "The magnetic flux is the product of the field and the area" },
                Why = "It is the RATE of change of flux that counts: no change, no emf.",
                Slips = { new Slip { Option = 1, Code = "flux-not-rate", Help = "A steady flux, however large, induces nothing." }, new Slip { Option = 2, Code = "lenz", Help = "That is Lenz's law." }, new Slip { Option = 3, Code = "flux-definition", Help = "That defines flux, Φ = BA cos θ." } }
            });
            Questions.Add(new Question
            {
                Concept = "Ways to increase the emf", Marks = 2, Ask = "Which change makes the induced emf larger?",
                Options = new[] { "Moving the magnet faster", "Using a coil with fewer turns", "Holding the magnet still inside the coil", "Using a weaker magnet" },
                Why = "A faster change of flux, more turns or a stronger magnet all give a larger emf.",
                Slips = { new Slip { Option = 1, Code = "fewer-turns", Help = "Each turn adds its own emf: more turns, more emf." }, new Slip { Option = 2, Code = "still", Help = "A still magnet doesn't change the flux: no emf." }, new Slip { Option = 3, Code = "weaker", Help = "A weaker magnet changes the flux less." } }
            });
            double side = 2 * Random.Next(3, 8), bfield = 0.1 * Random.Next(2, 6), area = side * side / 1e4;
            Questions.Add(new Question
            {
                Concept = "Flux at an angle", Marks = 3, Unit = "Wb", Within = 0.02,
                Ask = $"A square loop of side {Num(side, 0)} cm is in a field of {Num(bfield, 1)} T. The field makes an angle of 60° with the normal to the loop. Calculate the flux through the loop.",
                Answer = () => bfield * area * 0.5,
                Working = () => new[] { $"A = {Num(side / 100, 2)}² = {Sci(area)} m²", $"Φ = BA cos θ = {Num(bfield, 1)} × {Sci(area)} × cos 60°", $"Φ = {Sci(bfield * area * 0.5)} Wb" },
                Why = "θ is measured from the normal, so use cos θ.",
                Slips = { new Slip { Value = () => bfield * area * Math.Sqrt(3) / 2, Code = "sin", Help = "Use cos θ, with θ from the normal." }, new Slip { Value = () => bfield * side * side * 0.5, Code = "cm", Help = "Change the side into m first." } }
            });
            int turns = 50 * Random.Next(2, 6); double dphi = 0.002 * Random.Next(2, 6), tt = 0.1 * Random.Next(1, 5);
            Questions.Add(new Question
            {
                Concept = "Faraday's law", Marks = 3, Unit = "V", Within = 0.02,
                Ask = $"The flux through each turn of a coil with {turns} turns falls by {Sci(dphi)} Wb in {Num(tt, 1)} s. Calculate the size of the induced emf.",
                Answer = () => turns * dphi / tt,
                Working = () => new[] { $"ε = NΔΦ/Δt = {turns} × {Sci(dphi)} / {Num(tt, 1)}", $"ε = {Sci(turns * dphi / tt)} V" },
                Why = "The emf is N times the rate of change of flux.",
                Slips = { new Slip { Value = () => dphi / tt, Code = "no-n", Help = "Multiply by the number of turns." }, new Slip { Value = () => turns * dphi * tt, Code = "times-t", Help = "Divide by the time." } }
            });
            Questions.Add(new Question
            {
                Concept = "Lenz's law", Marks = 2, Ask = "A magnet's north pole is pushed into a coil. Why does the near end of the coil become a north pole?",
                Options = new[] { "The induced current makes a field that opposes the change in flux, so it pushes back on the magnet", "The magnet magnetises the coil, so it gets the same pole", "The induced current always flows clockwise", "A north pole always attracts a north pole" },
                Why = "Lenz's law: the induced current opposes the change that causes it, so it repels the approaching north pole.",
                Slips = { new Slip { Option = 1, Code = "magnetised", Help = "The pole comes from the induced current, and it opposes the change." }, new Slip { Option = 2, Code = "always-clockwise", Help = "The direction depends on the change: pulling the magnet out reverses it." }, new Slip { Option = 3, Code = "like-attract", Help = "Like poles repel." } }
            });
        }
    }
}
