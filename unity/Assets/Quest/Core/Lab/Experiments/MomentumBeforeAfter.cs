using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// One trainer for the main calculation of question 4: a velocity from conservation of momentum, asked in 7 of the 8 sittings
    /// from June 2023 to November 2026, forwards and backwards, and the impulse that goes with it (5 of 8;
    /// docs/exam-scenarios/momentum-subquestions.md). Two trolleys collide, stick, bounce or spring apart. The board fills the
    /// before-and-after table one step at a time: a positive direction, velocities with their signs, the momenta, the total that
    /// stays the same, and the unknown with its direction.
    /// </summary>
    public class MomentumBeforeAfter : Experiment
    {
        public const int StickAfter = 0, BounceAfter = 1, Explosion = 2, Before = 3, Impulse = 4;
        public static readonly string[] Unknowns = { "A velocity after: they stick", "A velocity after: they bounce", "A velocity after: a spring pushes them apart", "A velocity before: they stick", "The force during the collision (impulse)" };
        public static readonly string[] Steps =
        {
            "1. Choose a positive direction: right is +.",
            "2. Every velocity gets its sign: to the left is negative.",
            "3. p = mv for each trolley, and the total before.",
            "4. Isolated system: total p after = total p before.",
            "5. Solve for the unknown, and give its direction."
        };

        public class Story
        {
            public int Kind; public double M1, M2, U1, U2, V1, V2, Time = 0.1;      // kg, signed m·s⁻¹ (right is +), s
            public double PBefore => M1 * U1 + M2 * U2;
            public double PAfter => M1 * V1 + M2 * V2;
            public double Force => M2 * (V2 - U2) / Time;                        // on B; on A it is equal and opposite
            public bool Stuck => Kind == StickAfter || Kind == Before;
            public double KeBefore => 0.5 * (M1 * U1 * U1 + M2 * U2 * U2);
            public double KeAfter => 0.5 * (M1 * V1 * V1 + M2 * V2 * V2);
            /// <summary>The unknown, signed where it is a velocity.</summary>
            public double Answer => Kind == StickAfter ? V1 : Kind == BounceAfter || Kind == Explosion ? V1 : Kind == Before ? U1 : Math.Abs(Force);
        }

        Story now; int step; bool recorded, running, ran; double clock, k = 1, tc = 1.6;
        Prop a, b; Sign nameA, nameB; VectorArrow arrowA, arrowB; RatesEquilibriumBoard board; Sign card, sumLine, answerLine;
        readonly Sign[,] cells = new Sign[3, 5];
        LabChoice unknown;
        const double Deck = 0.35, Contact = 1.9;

        public override string Id => "momentum-before-after";
        public override string Title => "Before and after: momentum, forwards and backwards";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Fill the before-and-after table of a collision one step at a time, and use the same five steps for a velocity after, a velocity before, and the force during the collision.";
        public override string[] Method => new[]
        {
            "Choose what the question asks for. Read the story on the board, then run the collision.",
            "Press Next step. Say what goes in the table before each step: the sign of each velocity, each momentum, the total.",
            "The total momentum stays the same. Solve for the unknown, and give its direction.",
            "Record the answer, try new numbers, then answer the questions."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The masses and the velocities before"), ("Dependent", "The velocities after, and the force during the collision"), ("Controlled", "No friction: the system is isolated") };
        public override string Model => "The track has no friction, so the two trolleys are an isolated system. The scene moves the trolleys at a scaled speed, so that every collision fits on the track.";
        public override string[] DataSheet => new[] { "p = mv", "Σp<sub>before</sub> = Σp<sub>after</sub>", "F<sub>net</sub>Δt = Δp = mv<sub>f</sub> − mv<sub>i</sub>", "E<sub>k</sub> = ½mv²" };

        static double R(double v, int places = 2) => Math.Round(v, places);
        /// <summary>New numbers. Speeds are between 0,5 and 4 m·s⁻¹, and no collision makes kinetic energy.</summary>
        public Story Make(int kind)
        {
            var s = new Story { Kind = kind };
            for (int tries = 0; ; tries++)
            {
                s.M1 = new[] { 0.5, 1, 1.5, 2, 3 }[Random.Next(5)]; s.M2 = new[] { 0.5, 1, 1.5, 2, 4 }[Random.Next(5)];
                s.U1 = new[] { 1.5, 2, 2.5, 3, 4 }[Random.Next(5)]; s.U2 = Random.Next(3) == 0 ? 0 : -new[] { 0.5, 1, 1.5 }[Random.Next(3)];
                s.Time = new[] { 0.05, 0.1, 0.2 }[Random.Next(3)];
                if (kind == Explosion) { s.U1 = s.U2 = 0; s.V2 = new[] { 0.6, 0.8, 1, 1.2, 1.5 }[Random.Next(5)]; s.V1 = -s.M2 * s.V2 / s.M1; }
                else if (kind == StickAfter || kind == Before || kind == Impulse && Random.Next(2) == 0) { s.V1 = s.V2 = s.PBefore / (s.M1 + s.M2); if (kind == Impulse) s.Kind = Impulse; }
                else
                {
                    double e = new[] { 0.5, 0.8 }[Random.Next(2)], v1 = (s.PBefore - s.M2 * e * (s.U1 - s.U2)) / (s.M1 + s.M2);
                    s.V2 = R(v1 + e * (s.U1 - s.U2)); s.V1 = (s.PBefore - s.M2 * s.V2) / s.M1;
                }
                bool ok = Math.Abs(s.V1) >= 0.1 && Math.Abs(s.V1) <= 4 && Math.Abs(s.V2) <= 4 && (kind == Explosion || s.KeAfter <= s.KeBefore + 1e-9) && Math.Abs(s.V1 * 100 - Math.Round(s.V1 * 100)) < 1e-6;
                if (kind == Before) ok = ok && Math.Abs(s.V1 * 100 - Math.Round(s.V1 * 100)) < 1e-6;
                if (ok || tries > 400) return s;
            }
        }

        protected override void Build()
        {
            Scene.Look(0, 2.85, 0, 15.8, 5, 5);
            Scene.Add("TrolleyTrack");
            a = Scene.Add("Trolley", -2, Deck, 0, 0, "a"); b = Scene.Add("Trolley", 2, Deck, 0, 180, "b"); b["Body"].Colour = "DC2626"; a.Tap = b.Tap = "run";
            nameA = Scene.Label("", 0, 0, 0, 0.19, "1D4ED8"); nameB = Scene.Label("", 0, 0, 0, 0.19, "B91C1C");
            arrowA = new VectorArrow(Scene, "2563EB"); arrowB = new VectorArrow(Scene, "DC2626");
            Scene.Shape("0F172A", 1, true).Arrow(new V3(-4.3, 1.6, 0), new V3(-3.0, 1.6, 0), 0.04); Scene.Label("+", -2.8, 1.6, 0, 0.3);

            board = new RatesEquilibriumBoard(Scene, 0, 2.05, 1.3, 1.45, "", "").Table();
            card = board.Text("", 0, 2.0, 0.09, "0F172A"); card.Pixels = 10;
            string[] heads = { "m (kg)", "v before", "p before", "v after", "p after" };
            for (int j = 0; j < 5; j++) board.Text(heads[j], X(j), 1.48, 0.1, "1E3A8A");
            string[] rows = { "Trolley A", "Trolley B", "Total" };
            for (int i = 0; i < 3; i++) { board.Text(rows[i], -1.55, Y(i), 0.1, i == 2 ? "0F172A" : "334155"); for (int j = 0; j < 5; j++) cells[i, j] = board.Text("", X(j), Y(i), 0.12); }
            for (int i = 0; i < 4; i++) { var l = board.Line("CBD5E1"); l.Tube(new[] { new V3(-1.95, Y(i - 1) - 0.12, -0.092), new V3(1.95, Y(i - 1) - 0.12, -0.092) }, 0.006, 4); }
            sumLine = board.Text("", 0, 0.56, 0.09, "065F46"); sumLine.Pixels = 10;
            answerLine = board.Text("", 0, 0.34, 0.11, "065F46"); answerLine.Pixels = 11;

            unknown = Choice("unknown", "The question asks for", Unknowns, () => Fresh(Make(unknown.Index)));
            var run = Button("run", "Run the collision", () => { running = true; clock = 0; Message = "Watch the arrows: they are the velocities. Which way does each trolley move after?"; }, true);
            run.Enabled = () => !running; run.Text = () => running ? "Running…" : ran ? "Run it again" : "Run the collision";
            var next = Button("next", "Next step", Next); next.Enabled = () => step < Steps.Length; next.Text = () => step < Steps.Length ? $"Next step ({step + 1} of {Steps.Length})" : "The table is full";
            Button("fresh", "New numbers", () => Fresh(Make(unknown.Index)));
            Read("Step", () => step == 0 ? "not started" : Steps[step - 1]);
            Read("Answer", () => step < Steps.Length ? "fill the table first" : AnswerWords(now));
            Table.Columns = new[] { new Column("Asked for"), new Column("Answer"), new Column("Total momentum", "kg·m·s⁻¹", 2) };
            Table.MaxRows = 8; Table.Needed = 1;
            Fresh(Make(StickAfter));
            Ask();
        }

        static double X(int j) => -0.75 + 0.6 * j;
        static double Y(int i) => 1.26 - i * 0.22;

        public static string Way(double v) => v > 0 ? "to the right" : v < 0 ? "to the left" : "at rest";
        public static string Speed(double v) => v == 0 ? "at rest" : $"{Num(Math.Abs(v), 2)} m·s⁻¹ {Way(v)}";
        public static string AnswerWords(Story s) => s.Kind == Impulse ? $"F on B = {Num(Math.Abs(s.Force), 1)} N {Way(s.Force)}; on A {Num(Math.Abs(s.Force), 1)} N {Way(-s.Force)}" : s.Kind == Before ? $"A before: {Speed(s.U1)}" : $"A after: {Speed(s.V1)}";

        public static string StoryWords(Story s)
        {
            string ma = Num(s.M1, 1) + " kg", mb = Num(s.M2, 1) + " kg";
            switch (s.Kind)
            {
                case Explosion: return $"A ({ma}) and B ({mb}) are at rest, with a spring between them.\nThe spring is released: B moves off at {Speed(s.V2)}. Find the velocity of A.";
                case Before: return $"A ({ma}) hits B ({mb}), which moves at {Speed(s.U2)}.\nThey stick, and move together at {Speed(s.V1)}. Find the velocity of A before.";
                case BounceAfter: return $"A ({ma}): {Speed(s.U1)}. B ({mb}): {Speed(s.U2)}.\nAfter they collide, B moves at {Speed(s.V2)}. Find the velocity of A after.";
                case Impulse: return $"A ({ma}): {Speed(s.U1)}. B ({mb}): {Speed(s.U2)}.\nAfter {Num(s.Time, 2)} s of contact, B moves at {Speed(s.V2)}. Find the force on B, and on A.";
                default: return $"A ({ma}): {Speed(s.U1)}. B ({mb}): {Speed(s.U2)}.\nThey collide and stick together. Find their velocity after.";
            }
        }

        void Fresh(Story s)
        {
            now = s; step = 0; recorded = false; running = false; ran = false; clock = 0;
            if (unknown != null && unknown.Index != s.Kind) unknown.Index = s.Kind;
            double fast = new[] { s.U1, s.U2, s.V1, s.V2 }.Max(Math.Abs); k = 2.2 / tc / Math.Max(0.5, fast);
            card.Text = string.Join("\n", StoryWords(s).Split('\n').Select(l => Wrap(l, 54))); Draw(); Place(0);
            Message = "Read the story, then run the collision.";
        }

        void Next()
        {
            if (step >= Steps.Length) return;
            step++; Draw();
            Message = Steps[step - 1] + (step == Steps.Length ? " " + AnswerWords(now) + "." : "");
        }

        const string Given = "1D4ED8", Found = "047857", Open = "94A3B8";
        static string P(double v) => (v > 0 ? "+" : "") + Num(v, 2);
        void Draw()
        {
            var s = now; bool full = step >= 5;
            for (int i = 0; i < 2; i++)
            {
                double m = i == 0 ? s.M1 : s.M2, u = i == 0 ? s.U1 : s.U2, v = i == 0 ? s.V1 : s.V2;
                bool uUnknown = s.Kind == Before && i == 0, vUnknown = (s.Kind == StickAfter || s.Kind == BounceAfter || s.Kind == Explosion || s.Kind == Impulse) && (i == 0 || s.Kind == StickAfter);
                Set(i, 0, true, Num(m, 1), Given);
                Set(i, 1, true, uUnknown ? (full ? P(u) : "?") : step >= 2 ? P(u) : Num(Math.Abs(u), 2), uUnknown ? (full ? Found : Open) : Given);
                Set(i, 2, step >= 3 && (!uUnknown || full), P(m * u), Found);
                Set(i, 3, true, vUnknown ? (full ? P(v) : "?") : step >= 2 ? P(v) : Num(Math.Abs(v), 2), vUnknown ? (full ? Found : Open) : Given);
                Set(i, 4, step >= 3 && (!vUnknown || full), P(m * v), Found);
            }
            Set(2, 0, true, "", Given); Set(2, 1, false, "", Given); Set(2, 3, false, "", Given);
            Set(2, 2, step >= 3 && (s.Kind != Before || full) || step >= 4, P(s.PBefore), Found);
            Set(2, 4, step >= 4, P(s.PAfter), Found);
            sumLine.Text = Wrap(step >= 4 ? (s.Kind == Impulse ? $"Σp after = Σp before = {P(s.PBefore)}; Δp of B = {P(s.M2 * (s.V2 - s.U2))} kg·m·s⁻¹" : $"Σp after = Σp before = {P(s.PBefore)} kg·m·s⁻¹") : "", 70);
            answerLine.Text = full ? AnswerWords(s) : "";
        }

        void Set(int row, int col, bool on, string text, string colour) { var c = cells[row, col]; c.Text = on ? text : ""; c.Colour = colour; }

        /// <summary>Puts the trolleys where they are at a time of the run, and their velocity arrows.</summary>
        void Place(double t)
        {
            var s = now; bool after = t > tc; double dt = t - tc;
            double xa = s.Kind == Explosion ? -Contact / 2 + (after ? s.V1 * k * dt : 0) : -Contact / 2 + (after ? s.V1 : s.U1) * k * dt;
            double xb = s.Kind == Explosion ? Contact / 2 + (after ? s.V2 * k * dt : 0) : Contact / 2 + (after ? s.V2 : s.U2) * k * dt;
            if (after && s.Stuck) xb = xa + Contact;
            a.At = new V3(Clamp(xa), Deck, 0); b.At = new V3(Clamp(xb), Deck, 0);
            double va = after ? s.V1 : s.U1, vb = after ? s.V2 : s.U2;
            arrowA.Show(a.At + new V3(0, 1.0, 0), new V3(0.45 * va, 0, 0)); arrowB.Show(b.At + new V3(0, 1.0, 0), new V3(0.45 * vb, 0, 0));
            nameA.At = a.At + new V3(-0.25, 1.3, -0.3); nameB.At = b.At + new V3(0.25, 1.75, -0.3);
            nameA.Text = $"A {Num(s.M1, 1)} kg\n{Speed(va)}"; nameB.Text = $"B {Num(s.M2, 1)} kg\n{Speed(vb)}";
        }
        static string Wrap(string text, int width)
        {
            var lines = new List<string>(); var line = "";
            foreach (var w in text.Split(' ')) { if (line.Length + w.Length + 1 > width && line != "") { lines.Add(line); line = w; } else line = line == "" ? w : line + " " + w; }
            lines.Add(line); return string.Join("\n", lines);
        }
        static double Clamp(double x) => Math.Max(-4.1, Math.Min(4.0, x));

        protected override void Tick(double dt)
        {
            if (!running) return;
            clock += dt; Place(clock);
            if (clock > tc + 1.5) { running = false; ran = true; Message = "Now fill the table: press Next step."; }
        }

        protected override Cell[] Measure()
        {
            if (step < Steps.Length) { Message = "Fill the whole table first: press Next step."; return null; }
            if (recorded) { Message = "Already recorded. Try new numbers."; return null; }
            recorded = true;
            return new Cell[] { Unknowns[now.Kind], AnswerWords(now), Math.Round(now.PBefore, 2) };
        }

        /// <summary>New numbers until every slip is clearly different from the right answer.</summary>
        Story Apart(int kind, Func<Story, double>[] slips, Func<Story, bool> also = null)
        {
            Story s = Make(kind);
            for (int i = 0; i < 400 && !(slips.All(w => Math.Abs(w(s) - s.Answer) > 0.06 * Math.Max(0.5, Math.Abs(s.Answer))) && (also == null || also(s))); i++) s = Make(kind);
            return s;
        }

        void Ask()
        {
            // 1. The five steps on fixed numbers: 4 kg at 2 m·s⁻¹ right, 2 kg at 1 m·s⁻¹ left, they stick.
            var first = new Story { Kind = StickAfter, M1 = 4, M2 = 2, U1 = 2, U2 = -1, V1 = 1, V2 = 1 };
            Questions.Add(new Question
            {
                Concept = "The before-and-after table", Marks = 5, KeepOrder = true, Show = () => Fresh(first),
                Ask = "Trolley A (4 kg) moves at 2 m·s⁻¹ to the right and hits trolley B (2 kg), which moves at 1 m·s⁻¹ to the left. They stick together. Fill the gaps to find their velocity after the collision. Take right as positive.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[] { "Velocity of B before | [0]", "Momentum of B before | [1]", "Total momentum before | [2]", "Total momentum after | [3]", "Velocity after | [4]" },
                    All = new[]
                    {
                        new Gap("−1 m·s⁻¹", "+1 m·s⁻¹", "0 m·s⁻¹") { Help = "B moves to the left, and right is positive." },
                        new Gap("−2 kg·m·s⁻¹", "+2 kg·m·s⁻¹", "−0,5 kg·m·s⁻¹") { Help = "p = mv = (2)(−1)." },
                        new Gap("+6 kg·m·s⁻¹", "+10 kg·m·s⁻¹", "+8 kg·m·s⁻¹") { Help = "(4)(2) + (2)(−1): the momentum of B takes some away." },
                        new Gap("+6 kg·m·s⁻¹, the same as before", "0, because they stop", "+12 kg·m·s⁻¹, the sum of both") { Help = "The system is isolated: the total stays the same." },
                        new Gap("1 m·s⁻¹ to the right", "1 m·s⁻¹ to the left", "1,67 m·s⁻¹ to the right") { Help = "6 = (4 + 2)v, and the sign gives the direction." }
                    }
                },
                Why = "Σp before = (4)(2) + (2)(−1) = 6 kg·m·s⁻¹ = Σp after = (4 + 2)v, so v = 1 m·s⁻¹ to the right."
            });

            // 2. They stick: the velocity after.
            Func<Story, double>[] w2 = { s => (s.M1 * s.U1 - s.M2 * s.U2) / (s.M1 + s.M2), s => s.PBefore / s.M1, s => s.U1 + s.U2 };
            var s2 = Apart(StickAfter, w2, s => s.U2 < 0);
            Questions.Add(new Question
            {
                Concept = "Velocity after: they stick", Marks = 4, Unit = "m·s⁻¹", Within = 0.03, Show = () => Fresh(s2),
                Ask = $"Trolley A ({Num(s2.M1, 1)} kg) moves at {Speed(s2.U1)} and hits trolley B ({Num(s2.M2, 1)} kg), which moves at {Speed(s2.U2)}. They stick together. Calculate their velocity after the collision. Take right as positive: a velocity to the left is negative.",
                Answer = () => s2.V1,
                Slips =
                {
                    new Slip { Code = "sign-ignored", Value = () => w2[0](s2), Help = "B moves to the left: its velocity, and so its momentum, is negative." },
                    new Slip { Code = "one-mass-after", Value = () => w2[1](s2), Help = "After the collision both trolleys move together: use the total mass." },
                    new Slip { Code = "velocities-added", Value = () => w2[2](s2), Help = "Momentum is conserved, not velocity. Use p = mv for each trolley." }
                },
                Working = () => new[] { "Σp<sub>before</sub> = Σp<sub>after</sub>", $"({Num(s2.M1, 1)})({P(s2.U1)}) + ({Num(s2.M2, 1)})({P(s2.U2)}) = ({Num(s2.M1, 1)} + {Num(s2.M2, 1)})v", $"v = {P(s2.V1)} m·s⁻¹, so {Speed(s2.V1)}" }
            });

            // 3. They bounce: the velocity of A after.
            Func<Story, double>[] w3 = { s => (s.M1 * s.U1 - s.M2 * s.U2 - s.M2 * s.V2) / s.M1, s => (s.PBefore + s.M2 * s.V2) / s.M1, s => -s.V1 };
            var s3 = Apart(BounceAfter, w3);
            Questions.Add(new Question
            {
                Concept = "Velocity after: they bounce", Marks = 4, Unit = "m·s⁻¹", Within = 0.03, Show = () => Fresh(s3),
                Ask = $"Trolley A ({Num(s3.M1, 1)} kg) moves at {Speed(s3.U1)}; trolley B ({Num(s3.M2, 1)} kg) moves at {Speed(s3.U2)}. After they collide, B moves at {Speed(s3.V2)}. Calculate the velocity of A after the collision. Take right as positive.",
                Answer = () => s3.V1,
                Slips =
                {
                    new Slip { Code = "sign-ignored", Value = () => w3[0](s3), Help = "Give every velocity its sign before you multiply: to the left is negative." },
                    new Slip { Code = "added-after", Value = () => w3[1](s3), Help = "Move B's momentum after to the other side: subtract it." },
                    new Slip { Code = "direction-flipped", Value = () => w3[2](s3), Help = "The size is right. Look at the sign: which way does A move?" }
                },
                Working = () => new[] { $"Σp<sub>before</sub> = ({Num(s3.M1, 1)})({P(s3.U1)}) + ({Num(s3.M2, 1)})({P(s3.U2)}) = {P(s3.PBefore)} kg·m·s⁻¹", $"{P(s3.PBefore)} = ({Num(s3.M1, 1)})v<sub>A</sub> + ({Num(s3.M2, 1)})({P(s3.V2)})", $"v<sub>A</sub> = {P(s3.V1)} m·s⁻¹, so {Speed(s3.V1)}" }
            });
            bool inelastic = s3.KeAfter < s3.KeBefore - 1e-6;
            Questions.Add(new Question
            {
                Concept = "Elastic or inelastic", Marks = 3, Show = () => Fresh(s3),
                Ask = "Use the numbers of the last question. Is that collision elastic or inelastic? Compare the total kinetic energy before and after.",
                Options = new[] { "Inelastic: the total kinetic energy after is less than before", "Elastic: the total momentum is the same before and after", "Elastic: the total kinetic energy is the same before and after" }, Right = inelastic ? 0 : 2,
                Why = $"Σ E<sub>k</sub> before = {Num(s3.KeBefore, 2)} J and after = {Num(s3.KeAfter, 2)} J. Momentum is the same in every collision, so only kinetic energy can tell.",
                Slips = { new Slip { Option = 1, Code = "momentum-decides-elastic", Help = "Momentum is conserved in every collision of an isolated system. Elastic is about kinetic energy." } }
            });

            // 4. A spring pushes them apart.
            Func<Story, double>[] w4 = { s => s.M2 * s.V2 / s.M1, s => -s.M1 * s.V2 / s.M2 };
            var s4 = Apart(Explosion, w4);
            Questions.Add(new Question
            {
                Concept = "Velocity after: a spring pushes them apart", Marks = 4, Unit = "m·s⁻¹", Within = 0.03, Show = () => Fresh(s4),
                Ask = $"Trolleys A ({Num(s4.M1, 1)} kg) and B ({Num(s4.M2, 1)} kg) are at rest, with a compressed spring between them. When the spring is released, B moves at {Speed(s4.V2)}. Calculate the velocity of A. Take right as positive.",
                Answer = () => s4.V1,
                Slips =
                {
                    new Slip { Code = "explosion-sign", Value = () => w4[0](s4), Help = "The total was zero before, so A must move the other way: its velocity is negative." },
                    new Slip { Code = "masses-swapped", Value = () => w4[1](s4), Help = "The lighter trolley moves faster. Check which mass goes with which velocity." }
                },
                Working = () => new[] { "Σp<sub>before</sub> = 0", $"0 = ({Num(s4.M1, 1)})v<sub>A</sub> + ({Num(s4.M2, 1)})({P(s4.V2)})", $"v<sub>A</sub> = {P(s4.V1)} m·s⁻¹, so {Speed(s4.V1)}" }
            });

            // 5. Backwards: the velocity before.
            Func<Story, double>[] w5 = { s => (s.M1 + s.M2) * s.V1 / s.M1, s => ((s.M1 + s.M2) * s.V1 + s.M2 * s.U2) / s.M1, s => s.V1 };
            var s5 = Apart(Before, w5, s => s.U2 != 0);
            Questions.Add(new Question
            {
                Concept = "Backwards: a velocity before", Marks = 4, Unit = "m·s⁻¹", Within = 0.03, Show = () => Fresh(s5),
                Ask = $"Trolley A ({Num(s5.M1, 1)} kg) hits trolley B ({Num(s5.M2, 1)} kg), which moves at {Speed(s5.U2)}. They stick together and move at {Speed(s5.V1)}. Calculate the velocity of A just before the collision. Take right as positive.",
                Answer = () => s5.U1,
                Slips =
                {
                    new Slip { Code = "other-before-left-out", Value = () => w5[0](s5), Help = "B had momentum before the collision too. Put it on the before side." },
                    new Slip { Code = "sign-ignored", Value = () => w5[1](s5), Help = "B moves to the left before: its momentum is negative." },
                    new Slip { Code = "velocity-conserved", Value = () => w5[2](s5), Help = "The velocity changes in the collision. The total momentum stays the same." }
                },
                Working = () => new[] { "Σp<sub>before</sub> = Σp<sub>after</sub>", $"({Num(s5.M1, 1)})v<sub>A</sub> + ({Num(s5.M2, 1)})({P(s5.U2)}) = ({Num(s5.M1 + s5.M2, 1)})({P(s5.V1)})", $"v<sub>A</sub> = {P(s5.U1)} m·s⁻¹, so {Speed(s5.U1)}" }
            });

            // 6. Impulse: the force during the collision, and the third law.
            Func<Story, double>[] w6 = { s => Math.Abs(s.M2 * s.V2 / s.Time), s => Math.Abs(s.M2 * (s.V2 + s.U2) / s.Time), s => Math.Abs(s.M2 * (s.V2 - s.U2) * s.Time) };
            var s6 = Apart(Impulse, w6, s => s.U2 != 0);
            Questions.Add(new Question
            {
                Concept = "Impulse: the force on B", Marks = 4, Unit = "N", Within = 0.03, Show = () => Fresh(s6),
                Ask = $"Trolley A ({Num(s6.M1, 1)} kg) moves at {Speed(s6.U1)}; trolley B ({Num(s6.M2, 1)} kg) moves at {Speed(s6.U2)}. They are in contact for {Num(s6.Time, 2)} s, and afterwards B moves at {Speed(s6.V2)}. Calculate the magnitude of the average net force on B during the collision.",
                Answer = () => Math.Abs(s6.Force),
                Slips =
                {
                    new Slip { Code = "final-momentum-only", Value = () => w6[0](s6), Help = "Impulse is the CHANGE in momentum: final minus initial." },
                    new Slip { Code = "sign-ignored", Value = () => w6[1](s6), Help = "B moved to the left before: its initial velocity is negative, so Δv = v<sub>f</sub> − v<sub>i</sub> is larger." },
                    new Slip { Code = "times-not-divide", Value = () => w6[2](s6), Help = "F<sub>net</sub>Δt = Δp, so F = Δp ÷ Δt." }
                },
                Working = () => new[] { "F<sub>net</sub>Δt = m(v<sub>f</sub> − v<sub>i</sub>)", $"F<sub>net</sub>({Num(s6.Time, 2)}) = ({Num(s6.M2, 1)})({P(s6.V2)} − ({P(s6.U2)}))", $"F<sub>net</sub> = {Num(Math.Abs(s6.Force), 1)} N, {Way(s6.Force)}" }
            });
            Questions.Add(new Question
            {
                Concept = "Newton's third law in a collision", Marks = 2, Show = () => Fresh(s6),
                Ask = "During that collision, how does the force of B on A compare with the force of A on B?",
                Options = new[] { "The same size, in the opposite direction", "Larger, if A is heavier", "Larger, if A is faster", "The same size, in the same direction" }, Right = 0,
                Why = "Newton's third law: the two forces are a pair, equal in size and opposite in direction, whatever the masses and speeds. So the changes in momentum are equal and opposite too.",
                Slips = { new Slip { Option = 1, Code = "heavier-pushes-harder", Help = "The heavier trolley changes its velocity less, but the forces between them are a pair." }, new Slip { Option = 2, Code = "faster-pushes-harder", Help = "Speed decides the momentum, not which of the pair of forces is larger." } }
            });
        }

        // ---- for the tests
        public Story Now => now;
        public int StepNow => step;
        public string Cell(int row, int col) => cells[row, col].Text;
        public string AnswerLine => answerLine.Text;
        public bool Running => running;
        public double Ax => a.At.X; public double Bx => b.At.X;
    }
}
