using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, motion in one dimension: the long calculations of the November papers, step by step. About a quarter of Paper 1 is
    /// motion, and four of the six papers counted in docs/physical-sciences-grade-10-plan.md have two vehicles on one road or a car that
    /// must stop. Three problems: a car that starts from rest and catches a car that passes it, a driver who sees danger and stops,
    /// and two vehicles that leave a line together. The board works the problem in five steps with the learner's own numbers, one step
    /// at a time. The questions then take the help away: a worked solution with gaps, then numbers to type.
    /// </summary>
    public class MotionTwoVehicles : Experiment, IGrade10
    {
        public const int CatchUp = 0, Stop = 1, Ahead = 2;
        public static readonly string[] Problems = { "Catch up", "Stop in time", "Who is ahead?" };
        const double Run = 6;     // the run plays in 6 s, scaled to fit the road
        double va, ab, kmh, react, brake, gap, vc, ac, tc; double clock; int step; bool released;
        Prop carA, carB; readonly List<Prop> roads = new List<Prop>(); AtpForcesBoard board; readonly Sign[] lines = new Sign[10]; Sign title, tagA, tagB, danger;
        LabChoice problem, view;

        public override string Id => "motion-two-vehicles";
        public override string Title => "Two vehicles and a stop: the equations of motion step by step";
        public override string Topic => "Motion in one dimension";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Use the equations of motion for a car that catches another, a driver who must stop in time, and two vehicles that leave a line together, in five steps every time.";
        public override string[] Method => new[]
        {
            "Choose a problem. Let the vehicles go and watch the clock and the positions.",
            "Press Next step. The board works the problem with these numbers, one step at a time: the units and the positive direction, the motion of each part, then the answer.",
            "Try the other problems too. Each attempt has new numbers.",
            "Answer the questions. Help fades: first gaps to fill, then numbers to type."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The starting velocities and the accelerations"), ("Dependent", "The positions, the times and the distances"), ("Controlled", "Each vehicle keeps a constant velocity or a constant acceleration in each part of its motion") };
        public override string[] Safety => new[] { "Keep a following distance: a driver needs time to react before the brakes work.", "A wet or gravel road makes the braking distance longer." };
        public override string Model => "Each vehicle is a point that moves in a straight line with a constant acceleration in each part of its motion, as in the exam. Real cars take a moment to reach full braking.";
        public override string[] DataSheet => new[] { "v<sub>f</sub> = v<sub>i</sub> + aΔt", "Δx = v<sub>i</sub>Δt + ½aΔt²", "v<sub>f</sub>² = v<sub>i</sub>² + 2aΔx", "Δx = ½(v<sub>i</sub> + v<sub>f</sub>)Δt", "1 m·s⁻¹ = 3,6 km·h⁻¹" };

        // the answers, for the board, the readings and the tests
        public double CatchTime => 2 * va / ab;
        public double CatchPlace => va * CatchTime;
        public double V => kmh / 3.6;
        public double ReactDistance => V * react;
        public double BrakeDistance => V * V / (2 * brake);
        public double StopDistance => ReactDistance + BrakeDistance;
        public bool StopsInTime => StopDistance < gap;
        public double AheadA => vc * tc;
        public double AheadB => 0.5 * ac * tc * tc;
        public double Gap => Math.Abs(AheadA - AheadB);
        public int Problem => problem.Index;

        protected override void Build()
        {
            va = new[] { 10, 12, 15 }[Random.Next(3)]; ab = new[] { 2, 2.5, 3 }[Random.Next(3)];
            kmh = new[] { 54, 72, 90 }[Random.Next(3)]; react = new[] { 0.5, 0.6, 0.8 }[Random.Next(3)]; brake = new[] { 5, 6, 8 }[Random.Next(3)];
            gap = Math.Round(V * react + V * V / (2 * brake) + (Random.Next(2) == 0 ? -6 : 6));
            for (int i = 0; i < 200; i++)
            {   // the cars must be clearly apart, and each mistake must give a different number
                vc = new[] { 8, 10, 12 }[Random.Next(3)]; ac = new[] { 2, 3, 4 }[Random.Next(3)]; tc = new[] { 4, 5, 6, 7 }[Random.Next(4)];
                double g = Math.Abs(vc * tc - 0.5 * ac * tc * tc);
                if (g >= 2 && Math.Abs(Math.Abs(vc * tc - ac * tc * tc) - g) > 0.1 * g && Math.Abs(Math.Abs(vc - ac * tc) - g) > 0.1 * g) break;
            }

            Scene.Room = "Pass"; Scene.Look(8, 3.2, 0, 44, 0, 8);
            for (int i = 0; i < 3; i++) roads.Add(Scene.Add("AtpMotionRoad", -60 + 60 * i, 0, 0));
            carA = Scene.Add("AtpMotionBakkie", 0, 0, -2); carB = Scene.Add("AtpMotionBakkie", 0, 0, 2.5); carB["Body"].Colour = "2563EB"; carA["Body"].Colour = "DC2626";
            carA["Load"].Visible = carB["Load"].Visible = false;
            tagA = Scene.Label("A", 0, 3.2, -2, 1.2, "B91C1C"); tagB = Scene.Label("B", 0, 3.2, 2.5, 1.2, "1D4ED8");
            danger = Scene.Label("Danger ahead", 0, 2.2, 0, 1.0, "B45309");

            board = new AtpForcesBoard(Scene, new V3(15.5, 6, -1), 14, 10.4, 0.08);
            title = board.Words("Five steps", 0, 4.5, 0.7);
            for (int i = 0; i < lines.Length; i++) lines[i] = board.Words("", 0, 3.5 - 0.9 * i, i % 2 == 0 ? 0.52 : 0.5, i % 2 == 0 ? "1D4ED8" : "0F172A");

            view = Choice("view", "Look at", new[] { "The road", "The steps" }); view.Visible = () => Narrow;
            problem = Choice("problem", "Problem", Problems, () => { Reset(); Message = Invite(); });
            Button("go", "Let them go", () => { released = true; clock = 0; Message = Problem == Stop ? "The driver sees the danger, reacts, then brakes. Watch the distance." : "Both vehicles move. Watch the clock and the positions."; }, true).Visible = () => !released;
            Button("again", "Put them back", Reset).Visible = () => released;
            Button("step", "Next step", () => { step = Math.Min(5, step + 1); view.Index = 1; Message = Say(step); }).Visible = () => step < 5;
            Button("clear", "Hide the steps", () => { step = 0; Message = "The board is empty. Try the steps on paper, then press Next step to check each one."; }).Visible = () => step > 0;
            Read("Time", () => Num(Now, 1) + " s");
            Read("Position of A", () => Num(XA(Now), 1) + " m");
            Read("Position of B", () => Problem == Stop ? "-" : Num(XB(Now), 1) + " m");
            Table.Columns = new[] { new Column("Problem"), new Column("Time", "s", 1), new Column("Distance", "m", 1) }; Table.Needed = 0;
            Reset(); Message = Invite(); Ask();
        }

        string Invite() => Problem == CatchUp ? $"Car B waits at a robot. Car A passes it at a constant {Num(va)} m·s⁻¹, and at that moment B starts with an acceleration of {Num(ab)} m·s⁻². Let them go."
            : Problem == Stop ? $"Car A travels at {Num(kmh)} km·h⁻¹. The driver sees danger {Num(gap)} m ahead. The reaction time is {Num(react)} s, then the car brakes at {Num(brake)} m·s⁻². Let it go."
            : $"At the same line, car A moves at a constant {Num(vc)} m·s⁻¹ and car B starts from rest with an acceleration of {Num(ac)} m·s⁻². Let them go for {Num(tc)} s.";
        void Reset() { released = false; clock = 0; step = 0; if (view != null) view.Index = 0; }
        bool Narrow => Scene.ScreenWide > 0 && Scene.ScreenWide < 560;

        /// <summary>How long the real motion lasts, in seconds.</summary>
        double Span => Problem == CatchUp ? CatchTime : Problem == Stop ? react + V / brake : tc;
        double Now => released ? Math.Min(1, clock / Run) * Span : 0;
        public double XA(double t) => Problem == CatchUp ? va * t : Problem == Stop ? (t < react ? V * t : ReactDistance + V * (t - react) - 0.5 * brake * (t - react) * (t - react)) : vc * t;
        public double XB(double t) => Problem == CatchUp ? 0.5 * ab * t * t : Problem == Stop ? 0 : 0.5 * ac * t * t;

        /// <summary>The five steps for the problem that is chosen, with its numbers: each step is a rule and its working, on two lines.</summary>
        public (string rule, string work)[] Steps() => StepsFor(Problem);

        public (string rule, string work)[] StepsFor(int p)
        {
            if (p == CatchUp) return new[]
            {
                ("1. Positive: the way they move", "Both start where A passes B, at Δt = 0"),
                ("2. A, constant v: Δx = vΔt", $"Δx(A) = {Num(va)}Δt"),
                ("3. B, from rest: Δx = v(i)Δt + ½aΔt²", $"Δx(B) = 0 + ½({Num(ab)})Δt² = {Num(ab / 2, 2)}Δt²"),
                ("4. Same place: Δx(A) = Δx(B)", $"{Num(va)}Δt = {Num(ab / 2, 2)}Δt², Δt = {Num(CatchTime, 2)} s"),
                ("5. Where: Δx = vΔt", $"Δx = ({Num(va)})({Num(CatchTime, 2)}) = {Num(CatchPlace, 1)} m")
            };
            if (p == Stop) return new[]
            {
                ("1. Units: ÷ 3,6", $"{Num(kmh)} km·h⁻¹ ÷ 3,6 = {Num(V, 1)} m·s⁻¹"),
                ("2. Reaction time: constant v", $"Δx₁ = vΔt = ({Num(V, 1)})({Num(react)}) = {Num(ReactDistance, 1)} m"),
                ("3. Braking: v(f)² = v(i)² + 2aΔx", $"0 = ({Num(V, 1)})² + 2(−{Num(brake)})Δx₂"),
                ("4. Braking distance", $"Δx₂ = {Num(BrakeDistance, 2)} m"),
                ("5. Stopping distance = Δx₁ + Δx₂", $"{Num(StopDistance, 2)} m: it {(StopsInTime ? "stops before" : "does not stop before")} {Num(gap)} m")
            };
            return new[]
            {
                ("1. Positive: the way they move", "Both start at the line, at Δt = 0"),
                ("2. A, constant v: Δx = vΔt", $"Δx(A) = ({Num(vc)})({Num(tc)}) = {Num(AheadA, 1)} m"),
                ("3. B, from rest: Δx = ½aΔt²", $"Δx(B) = ½({Num(ac)})({Num(tc)})² = {Num(AheadB, 1)} m"),
                ("4. B's velocity: v(f) = v(i) + aΔt", $"v(f) = 0 + ({Num(ac)})({Num(tc)}) = {Num(ac * tc)} m·s⁻¹"),
                ("5. Compare the positions", $"{(AheadA > AheadB ? "A" : "B")} is ahead by {Num(Gap, 1)} m")
            };
        }

        string Say(int n) => n == 1 ? (Problem == Stop ? "Step 1: work in m·s⁻¹. Divide km·h⁻¹ by 3,6." : "Step 1: choose the positive direction and where the positions are measured from.")
            : n == 2 ? (Problem == Stop ? "Step 2: while the driver reacts, the car doesn't slow down yet. It moves at a constant velocity." : "Step 2: car A has a constant velocity, so a = 0 and Δx = vΔt.")
            : n == 3 ? (Problem == Stop ? "Step 3: the car stops, so v(f) = 0. The acceleration is against the motion, so it is negative." : "Step 3: car B starts from rest, so v(i) = 0.")
            : n == 4 ? (Problem == CatchUp ? "Step 4: at the moment B catches A, both have the same displacement. Set the two equal." : Problem == Stop ? "Step 4: solve for the braking distance." : "Step 4: B is faster than A at the end, even if it is still behind.")
            : Problem == Stop ? "Step 5: the stopping distance is the reaction distance plus the braking distance." : "Step 5: put the time back into one equation to find what is still unknown.";

        protected override void Tick(double dt)
        {
            double far = Problem == CatchUp ? CatchPlace : Problem == Stop ? Math.Max(StopDistance, gap) : Math.Max(AheadA, AheadB);
            double k = 26 / Math.Max(20, far);       // fit the whole motion on 26 units of road
            if (!Narrow) Scene.Look(1, 4.5, 0, 66, 0, 20); else if (view.Index == 0) Scene.Look(-7, 3, 0, 46, 0, 20); else Scene.Look(15.5, 6, 0, 30, 0, 0);
            if (released) clock = Math.Min(Run, clock + dt);
            double t = Now;
            carA.At = new V3(-20 + XA(t) * k, 0, -2); carB.At = new V3(-20 + XB(t) * k, 0, 2.5);
            carB.Visible = tagB.Visible = Problem != Stop; danger.Visible = Problem == Stop; danger.At = new V3(-20 + gap * k, 2.6, -2);
            tagA.At = carA.At + new V3(0, 3.6, 0); tagB.At = carB.At + new V3(0, 4.6, 0);
            var st = Steps(); for (int i = 0; i < lines.Length; i++) lines[i].Text = i / 2 < step ? (i % 2 == 0 ? st[i / 2].rule : st[i / 2].work) : "";
            title.Text = step == 0 ? "Five steps: press Next step" : "Five steps";
        }

        protected override Cell[] Measure()
        {
            if (!released || clock < Run) { Message = "Let them go, and wait until they stop."; return null; }
            if (Table.Rows.Any(r => r[0].Text == Problems[Problem])) { Message = "This problem is already in the table. Choose another one."; return null; }
            return Problem == CatchUp ? new Cell[] { Problems[Problem], Math.Round(CatchTime, 1), Math.Round(CatchPlace, 1) }
                : Problem == Stop ? new Cell[] { Problems[Problem], Math.Round(react + V / brake, 1), Math.Round(StopDistance, 1) }
                : new Cell[] { Problems[Problem], tc, Math.Round(Gap, 1) };
        }

        void Ask()
        {
            double t0 = CatchTime;
            Questions.Add(new Question
            {
                Concept = "When a car catches another", Marks = 3, KeepOrder = true,
                Ask = $"Car A passes car B at a constant {Num(va)} m·s⁻¹. At that moment B starts from rest with an acceleration of {Num(ab)} m·s⁻². Fill the gaps in the worked solution.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Step", "Work" },
                    Rows = new[] { "Car A | [0]", "Car B | [1]", "Same place | Δx(A) = Δx(B)", "Time | Δt = [2]" },
                    All = new[]
                    {
                        new Gap($"Δx = {Num(va)}Δt", $"Δx = {Num(va)}Δt + ½({Num(ab)})Δt²", $"Δx = ½({Num(va)})Δt²") { Help = "A doesn't speed up: a = 0." },
                        new Gap($"Δx = ½({Num(ab)})Δt²", $"Δx = {Num(ab)}Δt²", $"Δx = {Num(ab)}Δt") { Help = "B starts from rest, so v(i) = 0. Don't forget the ½." },
                        new Gap($"{Num(t0, 2)} s", $"{Num(va / ab, 2)} s", $"{Num(Math.Sqrt(va / ab), 2)} s") { Help = $"{Num(va)}Δt = {Num(ab / 2, 2)}Δt². Divide both sides by Δt." }
                    }
                },
                Why = "At the moment B catches A, both have moved the same distance from where A passed B in the same time."
            });
            double k1 = new[] { 36, 108, 126 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "km·h⁻¹ to m·s⁻¹", Marks = 2, Unit = "m·s⁻¹",
                Ask = $"A taxi travels at {Num(k1)} km·h⁻¹. Convert this to m·s⁻¹.",
                Answer = () => k1 / 3.6,
                Working = () => new[] { $"{Num(k1)} km·h⁻¹ = {Num(k1)} × 1 000 m ÷ 3 600 s", $"= {Num(k1 / 3.6, 1)} m·s⁻¹" },
                Why = "1 km = 1 000 m and 1 h = 3 600 s, so divide by 3,6.",
                Slips = { new Slip { Value = () => k1 * 3.6, Code = "times-3-6", Help = "A speed in m·s⁻¹ is a smaller number than in km·h⁻¹. Divide by 3,6." } }
            });
            Questions.Add(new Question
            {
                Concept = "Stopping distance", Marks = 5, Unit = "m", Within = 0.02,
                Ask = $"A car travels at {Num(kmh)} km·h⁻¹. The driver's reaction time is {Num(react)} s, then the car brakes with an acceleration of {Num(brake)} m·s⁻² against the motion. Calculate the stopping distance.",
                Answer = () => StopDistance,
                Working = () => StepsFor(Stop).Select(s => s.work).ToArray(),
                Why = "The stopping distance is the distance moved while the driver reacts, at a constant velocity, plus the braking distance.",
                Slips =
                {
                    new Slip { Value = () => BrakeDistance, Code = "no-reaction", Help = "The car moves before the brakes work. Add the distance during the reaction time." },
                    new Slip { Value = () => kmh * react + kmh * kmh / (2 * brake), Code = "km-per-h", Help = "Change km·h⁻¹ to m·s⁻¹ first." },
                    new Slip { Value = () => ReactDistance + V * V / brake, Code = "no-two", Help = "v(f)² = v(i)² + 2aΔx. Where did the 2 go?" }
                }
            });
            Questions.Add(new Question
            {
                Concept = "Who is ahead", Marks = 4, Unit = "m",
                Ask = $"At a line, car A moves at a constant {Num(vc)} m·s⁻¹, and car B starts from rest with an acceleration of {Num(ac)} m·s⁻². How far apart are they after {Num(tc)} s?",
                Answer = () => Gap,
                Working = () => StepsFor(Ahead).Take(3).Skip(1).Select(s => s.work).Append($"gap = {Num(Gap, 1)} m").ToArray(),
                Why = "Work out each car's displacement from the same line in the same time, then subtract.",
                Slips =
                {
                    new Slip { Value = () => Math.Abs(vc * tc - ac * tc * tc), Code = "no-half", Help = "Δx = v(i)Δt + ½aΔt². Keep the ½." },
                    new Slip { Value = () => Math.Abs(vc - ac * tc), Code = "velocities", Help = "That compares the velocities. The question asks about the positions." }
                }
            });
            Questions.Add(new Question
            {
                Concept = "A wet road", Marks = 2, Ask = "It rains, so the brakes can only slow the car with a smaller acceleration. What happens to the stopping distance, if the speed and the reaction time stay the same?",
                Options = new[] { "It increases", "It decreases", "It stays the same" },
                Why = "The reaction distance stays the same, but with a smaller acceleration the braking distance v²/2a is longer.",
                Slips = { new Slip { Option = 2, Code = "reaction-only", Help = "The reaction distance stays the same. What about the braking distance?" } }
            });
        }
    }
}
