using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 11, Newton's laws: the long calculations of the papers, step by step. In the November papers of 2022 to 2025 about half
    /// of the Newton's laws marks are calculations, most of them with two joined bodies or a body on a slope (see
    /// docs/physical-sciences-grade-11-plan.md). Three systems: crate A on a rough table pulled by block B over a pulley, two crates on
    /// a rough floor joined by a rope and pulled by F, and a crate pulled up a rough slope. The board works the problem in five steps
    /// with the learner's own numbers, one step at a time. The questions then take the help away: a worked solution with a few gaps,
    /// then one with more gaps, then numbers to type.
    /// </summary>
    public class NewtonJoined : Experiment, IGrade11
    {
        const double G = 9.8, Mu = 0.2, Run = 1.4;
        public static readonly string[] Systems = { "Over a pulley", "Two crates on a floor", "Up a slope" };
        double ma, mb, f2, ms, alpha, fs, clock; int step; bool released;
        Prop tableCrate, block, table, pulley, front, back, floor, slopeCrate; NewtonSlope ramp; NewtonString cord, rope, link, pull;
        AtpForcesBoard board; readonly Sign[] lines = new Sign[10]; Sign title, muTag, tag;
        LabChoice system, view;

        public override string Id => "newton-joined-trainer";
        public override string Title => "Joined bodies and slopes: Newton's second law step by step";
        public override string Topic => "Newton's laws and friction";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find the acceleration and the tension when two bodies are joined, and when a crate is pulled up a slope, in the same five steps every time.";
        public override string[] Method => new[]
        {
            "Choose a system. Release it and watch the readings.",
            "Press Next step. The board works the problem with these numbers, one step at a time: the positive direction, Newton's second law for each body, then a, then T.",
            "Try the same with the other systems and new numbers.",
            "Answer the questions. Help fades: first a few gaps, then more, then no help."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The system and its masses, force and angle"), ("Dependent", "The acceleration and the tension"), ("Controlled", "μ = 0,2 on every rough surface; g = 9,8 m·s⁻²") };
        public override string[] Safety => new[] { "Keep feet away from a hanging mass: it can fall when the string slips or breaks.", "Stand clear of a crate that is pulled up a slope." };
        public override string Model => "The strings and ropes have no mass and don't stretch, and the pulley has no friction, as in the exam. Air resistance is left out.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma", "w = mg", "f<sub>k</sub> = μ<sub>k</sub>N", "g = 9,8 m·s⁻²", "μ<sub>k</sub> = 0,2 on every rough surface here" };

        public int Shown => step;
        public double A => system.Index == 0 ? (mb * G - Mu * ma * G) / (ma + mb) : system.Index == 1 ? (f2 - Mu * (ma + mb) * G) / (ma + mb) : (fs - ms * G * Sin(alpha) - Mu * ms * G * Cos(alpha)) / ms;
        public double T => system.Index == 0 ? mb * (G - A) : system.Index == 1 ? mb * A + Mu * mb * G : fs;
        static double Sin(double d) => Math.Sin(d * Math.PI / 180); static double Cos(double d) => Math.Cos(d * Math.PI / 180);

        protected override void Build()
        {
            for (int i = 0; i < 400; i++)
            {
                ma = 4 + Random.Next(0, 5); mb = 2 + Random.Next(0, 4); f2 = 10 * Random.Next(4, 9); ms = 5 + Random.Next(0, 4); alpha = new[] { 20, 25, 30 }[Random.Next(3)]; fs = 10 * Random.Next(5, 9);
                double a0 = (mb * G - Mu * ma * G) / (ma + mb), a1 = (f2 - Mu * (ma + mb) * G) / (ma + mb), a2 = (fs - ms * G * Sin(alpha) - Mu * ms * G * Cos(alpha)) / ms;
                if (a0 > 0.8 && a1 > 0.8 && a2 > 0.8 && a0 < 6 && a1 < 6 && a2 < 6) break;
            }
            Scene.Room = "NewtonHall"; Scene.Look(-1.9, 3.4, 0, 31, 0, 5);
            table = Scene.Add("NewtonTable", -4.6, 4.6); pulley = Scene.Add("NewtonPulley", -3.65, 4.7); tableCrate = Scene.Add("NewtonCrate"); block = Scene.Add("NewtonBlock"); cord = new NewtonString(Scene);
            floor = Scene.Add("NewtonFloor", -5, 0.12); front = Scene.Add("NewtonCrate"); back = Scene.Add("NewtonCrate"); link = new NewtonString(Scene); rope = new NewtonString(Scene);
            ramp = new NewtonSlope(Scene, new V3(-12.2, 0.4, 0)); slopeCrate = Scene.Add("NewtonCrate"); pull = new NewtonString(Scene);
            Scene.Display(tableCrate, "Face", 0.3, "3B2508").Text = $"A: {Num(ma)} kg"; Scene.Display(block, "Face", 0.26, "FFFFFF").Text = $"B: {Num(mb)} kg";
            Scene.Display(front, "Face", 0.3, "3B2508").Text = $"A: {Num(ma)} kg"; Scene.Display(back, "Face", 0.3, "3B2508").Text = $"B: {Num(mb)} kg"; Scene.Display(slopeCrate, "Face", 0.3, "3B2508").Text = $"{Num(ms)} kg";
            muTag = Scene.Label($"Rough surfaces: μ = {Num(Mu)}", -5.2, 7.6, 0, 0.5, "0F172A"); tag = Scene.Label("", 0, 0, 0, 0.42, "047857");

            board = new AtpForcesBoard(Scene, new V3(5.2, 3.6, -0.5), 7.2, 6.8, 0.06);
            title = board.Words("Five steps", 0, 3.0, 0.34);
            for (int i = 0; i < lines.Length; i++) lines[i] = board.Words("", 0, 2.45 - 0.56 * i, i % 2 == 0 ? 0.3 : 0.28, i % 2 == 0 ? "1D4ED8" : "0F172A");

            view = Choice("view", "Look at", new[] { "The system", "The steps" }); view.Visible = () => Narrow;
            system = Choice("system", "System", Systems, () => { Reset(); Message = Invite(); });
            Button("go", "Release", () => { released = true; clock = 0; Message = "It speeds up: a net force acts. Read the acceleration and the tension."; }, true).Visible = () => !released;
            Button("again", "Put it back", Reset).Visible = () => released;
            Button("step", "Next step", () => { step = Math.Min(5, step + 1); view.Index = 1; Message = Say(step); }).Visible = () => step < 5;
            Button("clear", "Hide the steps", () => { step = 0; Message = "The board is empty. Try the steps on paper, then press Next step to check each one."; }).Visible = () => step > 0;
            Read("Acceleration", () => released ? Num(A, 2) + " m·s⁻²" : "release first"); Read("Tension", () => released ? Num(T, 1) + " N" : "release first");
            Table.Columns = new[] { new Column("System"), new Column("a", "m·s⁻²", 2), new Column("T", "N", 1) }; Table.Needed = 0;
            Reset(); Message = Invite(); Ask();
        }

        string Invite() => system.Index == 0 ? "Block B hangs over the pulley and pulls crate A along the rough table. Release it." : system.Index == 1 ? $"A force of {Num(f2)} N pulls crate A, and a rope between them pulls crate B along the rough floor. Release it." : $"A rope parallel to the rough slope pulls the crate up with a force of {Num(fs)} N. Release it.";
        void Reset() { released = false; clock = 0; step = 0; if (view != null) view.Index = 0; }
        bool Narrow => Scene.ScreenWide > 0 && Scene.ScreenWide < 560;

        /// <summary>The five steps for the system that is chosen, with its numbers: each step is a rule and its working, on two lines.</summary>
        public (string rule, string work)[] Steps()
        {
            string a = Num(A, 2), t = Num(T, 1);
            if (system.Index == 0) return new[]
            {
                ("1. Positive:", "A to the right, B down"),
                ("2. A: T − f = m(A)·a", $"T − (0,2)({Num(ma)})(9,8) = {Num(ma)}a"),
                ("3. B: w − T = m(B)·a", $"({Num(mb)})(9,8) − T = {Num(mb)}a"),
                ("4. Add: T falls away", $"{Num(mb * G, 1)} − {Num(Mu * ma * G, 2)} = {Num(ma + mb)}a, a = {a} m·s⁻²"),
                ("5. a into step 3:", $"T = {Num(mb * G, 1)} − {Num(mb)}({a}) = {t} N")
            };
            if (system.Index == 1) return new[]
            {
                ("1. Positive:", "to the right, the way they move"),
                ("2. A: F − T − f(A) = m(A)·a", $"{Num(f2)} − T − {Num(Mu * ma * G, 2)} = {Num(ma)}a"),
                ("3. B: T − f(B) = m(B)·a", $"T − {Num(Mu * mb * G, 2)} = {Num(mb)}a"),
                ("4. Add: T falls away", $"{Num(f2)} − {Num(Mu * (ma + mb) * G, 2)} = {Num(ma + mb)}a, a = {a} m·s⁻²"),
                ("5. a into step 3:", $"T = {Num(Mu * mb * G, 2)} + {Num(mb)}({a}) = {t} N")
            };
            return new[]
            {
                ("1. Positive:", "up the slope"),
                ($"2. w∥ = mg sin α = {Num(ms * G * Sin(alpha), 2)} N", $"N = mg cos α = {Num(ms * G * Cos(alpha), 2)} N"),
                ("3. f = μN, down the slope", $"f = (0,2)({Num(ms * G * Cos(alpha), 2)}) = {Num(Mu * ms * G * Cos(alpha), 2)} N"),
                ("4. F − w∥ − f = ma", $"{Num(fs)} − {Num(ms * G * Sin(alpha), 2)} − {Num(Mu * ms * G * Cos(alpha), 2)} = {Num(ms)}a"),
                ("5. a =", $"{a} m·s⁻², up the slope")
            };
        }

        string Say(int n) => n == 1 ? "Step 1: choose the positive direction for each body, the way it moves." : n == 2 ? (system.Index == 2 ? "Step 2: split the weight into parts along and perpendicular to the slope." : "Step 2: Newton's second law for body A alone: the net force on A is its mass times a.")
            : n == 3 ? (system.Index == 2 ? "Step 3: friction from the normal force, which is not mg on a slope." : "Step 3: the same for body B. Both bodies have the same acceleration, and the same tension acts on each.")
            : n == 4 ? (system.Index == 2 ? "Step 4: the net force along the slope is ma." : "Step 4: add the two equations. T falls away, and only a is left.") : "Step 5: put a back into one equation to find what is still unknown.";

        protected override void Tick(double dt)
        {
            if (!Narrow) Scene.Look(-1.9, 3.4, 0, 31, 0, 5); else if (view.Index == 0) Scene.Look(-6.3, 3.4, 0, 27, 0, 5); else Scene.Look(5.2, 4.4, 0, 20, 0, 0);
            if (released) clock = Math.Min(Run, clock + dt);
            double moved = A * clock * clock / 2 * 4;      // 1 m is 4 units on the screen
            int k = system.Index;
            table.Visible = pulley.Visible = tableCrate.Visible = block.Visible = cord.Shape.Visible = k == 0;
            floor.Visible = front.Visible = back.Visible = link.Shape.Visible = rope.Shape.Visible = k == 1;
            ramp.Ramp.Visible = ramp.Strut.Visible = slopeCrate.Visible = pull.Shape.Visible = k == 2;
            ramp.Tilt(k == 2 ? alpha : 0, k == 2 ? "α = " + Num(alpha) + "°" : "");
            if (k == 0)
            {
                tableCrate.At = new V3(-7.4 + Math.Min(moved, 2.4), 4.6, 0); block.At = new V3(-3.15, 2.6 - Math.Min(moved, 2.4), 0);
                cord.Through(new[] { tableCrate.Anchor("Right") }.Concat(NewtonString.Round(new V3(-3.65, 4.7, 0), 0.5, 90, 0)).Append(block.Anchor("Top")).ToList());
                pulley["Wheel"].Turn = new V3(0, 0, -moved / 0.5 * 180 / Math.PI % 360);
            }
            else if (k == 1)
            {
                double s = Math.Min(moved, 3); back.At = new V3(-9.6 + s, 0.12, 0); front.At = new V3(-6.4 + s, 0.12, 0);
                link.Through(back.Anchor("Right"), front.Anchor("Left")); var r = front.Anchor("Right"); rope.Through(r, r + new V3(3, 0, 0));
                tag.Text = $"F = {Num(f2)} N"; tag.At = r + new V3(2.2, 0.5, -0.6);
            }
            else
            {
                slopeCrate.At = ramp.On(2.2 + Math.Min(moved, 3.5)); slopeCrate.Turn = new V3(0, 0, alpha);
                var r = slopeCrate.Anchor("Right"); pull.Through(r, r + NewtonProblem.Way(alpha) * 2.8); tag.Text = $"F = {Num(fs)} N"; tag.At = r + NewtonProblem.Way(alpha) * 2.2 + new V3(0, 0.6, -0.6);
            }
            tag.Visible = k != 0;
            var st = Steps(); for (int i = 0; i < lines.Length; i++) lines[i].Text = i / 2 < step ? (i % 2 == 0 ? st[i / 2].rule : st[i / 2].work) : "";
            title.Text = step == 0 ? "Five steps: press Next step" : "Five steps";
        }

        protected override Cell[] Measure()
        {
            if (!released) { Message = "Release it first."; return null; }
            if (Table.Rows.Any(r => r[0].Text == Systems[system.Index])) { Message = "This system is already in the table. Choose another one."; return null; }
            return new Cell[] { Systems[system.Index], Math.Round(A, 2), Math.Round(T, 1) };
        }

        void Ask()
        {
            double a0 = (mb * G - Mu * ma * G) / (ma + mb), t0 = mb * (G - a0);
            Questions.Add(new Question
            {
                Concept = "Newton's second law for two joined bodies", Marks = 3, KeepOrder = true,
                Ask = $"Crate A ({Num(ma)} kg) on a rough table is pulled by block B ({Num(mb)} kg) over a pulley. μ = 0,2. Fill the gaps in the worked solution.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[]
                    {
                        "Positive | A to the right, B down",
                        "Crate A | [0]",
                        "Block B | [1]",
                        "Add | m<sub>B</sub> g − μm<sub>A</sub> g = (m<sub>A</sub> + m<sub>B</sub>)a",
                        $"Acceleration | a = [2]"
                    },
                    All = new[]
                    {
                        new Gap("T − f = m<sub>A</sub>a", "T + f = m<sub>A</sub>a", "T = m<sub>A</sub>a") { Help = "Friction acts against the motion of A, so it is negative in the positive direction." },
                        new Gap("w − T = m<sub>B</sub>a", "T − w = m<sub>B</sub>a", "w = m<sub>B</sub>a") { Help = "B moves down, and down is positive for B. The string pulls B up." },
                        new Gap($"{Num(a0, 2)} m·s⁻²", $"{Num(mb * G / (ma + mb), 2)} m·s⁻²", $"{Num((mb * G - Mu * ma * G) / mb, 2)} m·s⁻²") { Help = "Divide by the mass of both bodies, and keep the friction." }
                    }
                },
                Why = "Each body gets its own equation. Adding them takes T away, because the string pulls A forward and B back with the same force."
            });
            double a1 = (f2 - Mu * (ma + mb) * G) / (ma + mb), t1 = mb * a1 + Mu * mb * G;
            Questions.Add(new Question
            {
                Concept = "Tension between two crates", Marks = 4, KeepOrder = true,
                Ask = $"A force of {Num(f2)} N pulls crate A ({Num(ma)} kg), and a rope pulls crate B ({Num(mb)} kg) behind it, along a rough floor. μ = 0,2. Fill the gaps.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[] { "Crate A | [0]", "Crate B | [1]", "Add, then a | a = [2]", "Tension | T = [3]" },
                    All = new[]
                    {
                        new Gap("F − T − f<sub>A</sub> = m<sub>A</sub>a", "F − f<sub>A</sub> = m<sub>A</sub>a", "F + T − f<sub>A</sub> = m<sub>A</sub>a") { Help = "The rope pulls A back, towards B." },
                        new Gap("T − f<sub>B</sub> = m<sub>B</sub>a", "T = m<sub>B</sub>a", "T + f<sub>B</sub> = m<sub>B</sub>a") { Help = "B also slides on the rough floor." },
                        new Gap($"{Num(a1, 2)} m·s⁻²", $"{Num(f2 / (ma + mb), 2)} m·s⁻²", $"{Num((f2 - Mu * ma * G) / ma, 2)} m·s⁻²") { Help = "The friction on both crates works against F, and both masses speed up." },
                        new Gap($"{Num(t1, 1)} N", $"{Num(mb * a1, 1)} N", $"{Num(f2 - ma * a1, 1)} N") { Help = "Use the equation of B: T is more than m<sub>B</sub>a, because the rope must also beat the friction on B." }
                    }
                },
                Why = "The rope pulls B forward and A back. Adding the equations gives a; the equation of B then gives T."
            });
            Question slope; double s = Sin(alpha), c = Cos(alpha), a2 = (fs - ms * G * s - Mu * ms * G * c) / ms;
            Questions.Add(slope = new Question
            {
                Concept = "Acceleration up a rough slope", Marks = 5, Unit = "m·s⁻²",
                Ask = $"A rope parallel to a rough slope at {Num(alpha)}° pulls a {Num(ms)} kg crate up the slope with a force of {Num(fs)} N. μ = 0,2. Calculate the acceleration of the crate.",
                Answer = () => a2,
                Working = () => new[] { $"N = mg cos α = ({Num(ms)})(9,8)cos {Num(alpha)}° = {Num(ms * G * c, 2)} N", $"f = μN = {Num(Mu * ms * G * c, 2)} N", $"F − mg sin α − f = ma: {Num(fs)} − {Num(ms * G * s, 2)} − {Num(Mu * ms * G * c, 2)} = {Num(ms)}a", $"a = {Num(a2, 2)} m·s⁻², up the slope" },
                Why = "On a slope only part of the weight acts along the surface, and the normal force, and so the friction, is less than on a level floor.",
                Slips =
                {
                    new Slip { Value = () => (fs - ms * G * s) / ms, Code = "missing-friction", Help = "The slope is rough: friction acts down the slope too." },
                    new Slip { Value = () => (fs - ms * G * c - Mu * ms * G * s) / ms, Code = "sin-cos-swap", Help = "The part of the weight along the slope is mg sin α." },
                    new Slip { Value = () => (fs - ms * G - Mu * ms * G * c) / ms, Code = "whole-weight", Help = "Only part of the weight acts down the slope." }
                }
            });
            // with a gentle slope, mg and mg cos α give nearly the same answer: that mistake only gets its own help where it shows
            if (Math.Abs(Mu * ms * G * (1 - c) / ms) > 0.06 * a2) slope.Slips.Add(new Slip { Value = () => (fs - ms * G * s - Mu * ms * G) / ms, Code = "normal-is-weight", Help = "On a slope N = mg cos α, not mg." });
            Questions.Add(new Question
            {
                Concept = "Tension in a hanging string", Marks = 3, Unit = "N",
                Ask = $"Use the system over the pulley in question 1. Calculate the tension in the string.",
                Answer = () => t0,
                Working = () => new[] { "B: w − T = m<sub>B</sub>a", $"T = m<sub>B</sub>(g − a) = ({Num(mb)})(9,8 − {Num(a0, 2)})", $"T = {Num(t0, 1)} N" },
                Why = "B speeds up downwards, so the string pulls it up with less than its weight.",
                Slips =
                {
                    new Slip { Value = () => mb * G, Code = "tension-is-weight", Help = "B accelerates down, so the net force on it is down: T is less than w." },
                    new Slip { Value = () => mb * (G + a0), Code = "sign-of-force", Help = "Down is positive for B, and the string pulls up." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "What a larger friction does", Marks = 2, Ask = "The table in question 1 is made rougher, so μ is larger. What happens to the tension in the string?",
                Options = new[] { "It increases", "It decreases", "It stays the same" },
                Why = "More friction gives a smaller acceleration. B then speeds up less, so the string must hold more of its weight: T = m<sub>B</sub>(g − a) increases.",
                Slips = { new Slip { Option = 1, Code = "less-motion-less-tension", Help = "Use T = m<sub>B</sub>(g − a). What happens to a?" }, new Slip { Option = 2, Code = "tension-fixed", Help = "T depends on a. Does a change?" } }
            });
        }
    }
}
