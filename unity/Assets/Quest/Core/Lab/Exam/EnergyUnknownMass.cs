using System;
using static Quest.Text;
using static Quest.Lab.EnergyDraw;

namespace Quest.Lab
{
    /// <summary>
    /// A block of unknown mass slides over a rough floor and up a rough ramp, and stops for a moment at P. 1 unit is 1 m.
    /// s is the distance from X. In the last question the same run has no friction, with a second block of twice the mass.
    /// </summary>
    public class EnergyUnknownMass : ExamProblem
    {
        const double G = 9.8, YX = -1.15, Ramp = 5.9;           // m·s⁻², x of Y, length of the ramp in m
        double speed, level, floorRub, angle, rampRub, climb;   // m·s⁻¹, m, N, degrees, N, m
        double mass;                                            // kg, found from the numbers in the problem
        bool smooth;                                            // no friction, two blocks
        double Sin => Math.Sin(Rad(angle));
        double AtY2 => speed * speed - 2 * floorRub * level / mass;
        double Lost => floorRub * level + rampRub * climb;

        Prop block, heavy; EnergyRide ride; double atY; EnergyArrow velocity, velocity2, rub; EnergyChart chart; Sign pointP, name, name2, note; Shape markP;
        Question found;

        public override string Id => "exam-energy-unknown-mass";
        public override string Title => "Find the mass from a slide up a ramp";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override string Aim => "A block of unknown mass slides over a rough floor and up a ramp. Use energy to find its mass.";
        public override string[] Problem => new[]
        {
            $"A block of unknown mass M slides over a rough horizontal floor. It passes point X at a speed of {Num(speed)} m·s⁻¹ and reaches point Y, which is {Num(level)} m from X. A constant frictional force of {Num(floorRub)} N acts on it from X to Y.",
            $"At Y the block starts to move up a ramp at an angle of {Num(angle)}° to the horizontal. A constant frictional force of {Num(rampRub)} N acts on it on the ramp. It comes to rest for a moment at point P, {Num(climb)} m up the ramp from Y.",
            "Ignore the effects of air friction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 5", "NSC November 2016 P1, question 5" };
        public override string Model => "The block keeps its speed when it goes from the floor onto the ramp. The two frictional forces are constant.";
        public override string[] DataSheet => new[] { "W = FΔx cos θ", "W<sub>net</sub> = ΔE<sub>k</sub>", "E<sub>k</sub> = ½mv²", "E<sub>p</sub> = mgh", "W<sub>nc</sub> = ΔE<sub>k</sub> + ΔE<sub>p</sub>", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            double about = 3 + Random.Next(0, 4); speed = new[] { 6, 6.5 }[Random.Next(2)]; level = 2.5 + 0.5 * Random.Next(0, 2); angle = new[] { 25, 30 }[Random.Next(2)];
            floorRub = Math.Round(about * G * (0.13 + 0.05 * Random.NextDouble())); rampRub = Math.Max(2, Math.Round(floorRub * 0.72));
            climb = Math.Round((about * speed * speed / 2 - floorRub * level) / (about * G * Sin + rampRub), 2);
            mass = (floorRub * level + rampRub * climb) / (speed * speed / 2 - G * Sin * climb);
            Scene.Room = "EnergySite"; 
            var floor = Scene.Add("EnergyMat", YX - level - 1.2); floor["Mat"].Scale = new V3(level + 1.2, 1, 1.06);
            var wedge = Scene.Add("EnergyWedge", YX); wedge["Wedge"].Scale = new V3(Ramp * Math.Cos(Rad(angle)), Ramp * Sin, 1);
            block = Scene.Add("EnergyStone"); block.Tap = "play"; heavy = Scene.Add("EnergyStone"); heavy.Scale = 1.25; heavy["Stone"].Colour = "8A5A3B";
            name = Scene.Label("M", 0, 0, 0, 0.3); name2 = Scene.Label("2M", 0, 0, 0, 0.3);
            velocity = new EnergyArrow(Scene, "v", "047857", 0.045, 0.34); velocity2 = new EnergyArrow(Scene, "v", "047857", 0.045, 0.34); rub = new EnergyArrow(Scene, "f", "B91C1C", 0.045, 0.28);
            var front = new V3(0, 0, -0.85); var up = new V3(-Sin, Math.Cos(Rad(angle)), 0);
            Scene.Measure(On(0) + new V3(0, 0.03, -0.9), On(level) + new V3(0, 0.03, -0.9), Num(level) + " m", new V3(0, -0.32, -0.05), 0.3);
            Scene.Point("X", On(0).X, -0.32, -1, 0.38); Scene.Point("Y", YX, -0.32, -1, 0.38);
            Scene.Measure(On(level + 0.02) + front - up * 0.3, On(level + climb) + front - up * 0.3, Num(climb) + " m", new V3(0.05, -0.05, -0.03), 0.3);
            var p = On(level + climb) + front; markP = Scene.Shape("B45309", 1, true).Tube(new[] { p + up * 0.02, p - up * 0.45 }, 0.03, 5); pointP = Scene.Point("P", p.X - up.X * 0.75, p.Y - up.Y * 0.75, -0.9, 0.38);
            Scene.Label(Num(angle) + "°", YX + 0.72, -0.32, -1, 0.28);
            note = Scene.Label("No friction now", 0, 4.6, 0, 0.36, "B45309");
            chart = new EnergyChart(Scene, "Energy of the block", -3.6, 2.95, 0.6, 3.6, 1.45, mass * speed * speed / 2, 0, 0.27, ("kinetic", "047857"), ("potential", "1D4ED8"), ("total", "334155"));
            Ask();
            Timeline(1, 0.5); SetRun(false);
            ReadAfter(found, "Mass M", () => Num(mass) + " kg"); ReadAfter(found, "Speed", () => Num(ride.At(Now).v) + " m·s⁻¹");
            Message = "Press Play. The picture runs at half speed. Look at where the block slows down more quickly.";
        }

        V3 On(double s) => s <= level ? new V3(YX - level + s, 0, 0) : new V3(YX + (s - level) * Math.Cos(Rad(angle)), (s - level) * Sin, 0);

        void SetRun(bool without)
        {
            smooth = without; Scene.Look(-0.55, 2.45, 0, 15.3, 7, without ? 24 : 8); double square = without ? speed * speed : AtY2;
            ride = new EnergyRide(On(0), speed).To(On(level), square); atY = ride.End;
            ride.To(On(level + (without ? speed * speed / (2 * G * Sin) : climb)), 0); SetEnd(ride.End);
        }
        Action With(bool without, Action then) => () => { if (smooth != without) SetRun(without); then(); };

        protected override void Pose(double dt)
        {
            var (_, s, v) = ride.At(Now); double tilt = angle * Math.Min(1, Math.Max(0, (s - level + 0.18) / 0.36));
            var turn = new V3(0, 0, tilt); V3 along = new V3(1, 0, 0).Turned(turn), up = V3.Up.Turned(turn); double corner = 0.05 * Math.Max(0, 1 - Math.Abs(s - level) / 0.3);
            block.At = On(s) + V3.Up * (0.012 + corner) + new V3(0, 0, smooth ? -0.48 : 0); block.Turn = turn;
            heavy.Visible = name2.Visible = note.Visible = smooth; heavy.At = On(s) + V3.Up * (0.012 + corner) + new V3(0, 0, 0.44); heavy.Turn = turn;
            name.At = block.Place(new V3(0, 0.22, -0.3)); name2.At = heavy.Place(new V3(0, 0.6, 0)); name.Text = found.Closed ? "M = " + Num(mass) + " kg" : "M"; name.Size = found.Closed ? 0.24 : 0.3;
            velocity.Show(block.Place(new V3(0, 0.62, 0)), along * (v * 0.24), v > 0.05); velocity2.Show(heavy.Place(new V3(0, 0.95, 0)), along * (v * 0.24), smooth && v > 0.05);
            rub.Text = "f = " + Num(Now < atY ? floorRub : rampRub) + " N"; rub.Show(block.Place(new V3(-0.32, 0.1, -0.28)), along * -0.75, !smooth && v > 0.05);
            double ek = mass * v * v / 2, ep = mass * G * On(s).Y; chart.Show(!smooth, found.Closed, ek, ep, ek + ep);
            markP.Visible = pointP.Visible = !smooth;
        }

        void Ask()
        {
            Questions.Add(EnergyAsk.Conservative("5.1", "The gravitational force is conservative. Friction is not."));
            Questions.Add(new Question
            {
                Number = "5.2", Concept = "Signs of the work on the ramp", Marks = 3, Ask = "Think of the block as it moves up the ramp from Y to P. Choose every statement that is true.",
                Options = new[]
                {
                    "The gravitational force does negative work on the block", "Friction does negative work on the block", "The normal force does no work on the block",
                    "The net work done on the block is zero, because it stops at P", "The gravitational force does no work on the block"
                },
                Rights = new[] { 0, 1, 2 },
                Why = "The weight has a component down the ramp and friction acts down the ramp, both opposite to the displacement. The normal force is perpendicular to it. The net work is negative, because the kinetic energy decreases.",
                Slips =
                {
                    new Slip { Option = 3, Code = "zero-at-rest", Help = "Net work is equal to the CHANGE in kinetic energy. Was the kinetic energy zero at Y?" }, new Slip { Option = 4, Code = "weight-no-work", Help = "The block gets higher. What happens to its potential energy?" }
                },
                Show = With(false, Run(() => atY, () => End, "The displacement points up the ramp. Compare the direction of each force with it."))
            });
            Questions.Add(new Question
            {
                Number = "5.3", Concept = "Speed at Y in terms of M", Marks = 3, Ask = "Use ENERGY PRINCIPLES only. Which expression gives v<sub>Y</sub>², the square of the speed at point Y?",
                Options = new[]
                {
                    $"v<sub>Y</sub>² = {Num(speed * speed)} − {Num(2 * floorRub * level)}/M", $"v<sub>Y</sub>² = {Num(speed * speed)} − {Num(floorRub * level)}/M",
                    $"v<sub>Y</sub>² = {Num(speed * speed)} + {Num(2 * floorRub * level)}/M", $"v<sub>Y</sub>² = {Num(speed * speed)} − {Num(2 * floorRub * level)}M"
                },
                Why = $"W<sub>net</sub> = ΔE<sub>k</sub>: ({Num(floorRub)})({Num(level)}) cos 180° = ½M(v<sub>Y</sub>² − {Num(speed)}²). Multiply by 2 and divide by M.",
                Slips =
                {
                    new Slip { Option = 1, Code = "forgot-half", Help = "There is a ½ in the formula for kinetic energy. What must you do to remove it?" }, new Slip { Option = 2, Code = "sign-of-work", Help = "This says that the block is faster at Y than at X. Does friction do that?" },
                    new Slip { Option = 3, Code = "algebra-of-mass", Help = "To get v<sub>Y</sub>² alone, do you multiply or divide by M?" }
                },
                Show = With(false, Run(() => 0, () => atY, "The block moves from X to Y. Which force does work on it here? Is its work positive or negative?"))
            });
            Questions.Add(found = new Question
            {
                Number = "5.4", Concept = "Mass of the block", Marks = 5, Unit = "kg", Ask = "Use ENERGY PRINCIPLES only. Calculate the mass M of the block.",
                Answer = () => mass,
                Slips =
                {
                    new Slip { Code = "forgot-floor", Value = () => rampRub * climb / (speed * speed / 2 - G * Sin * climb), Help = "Use the speed at Y from question 5.3 for the start of the ramp, not the speed at X." },
                    new Slip { Code = "forgot-ramp-friction", Value = () => floorRub * level / (speed * speed / 2 - G * Sin * climb), Help = "Friction also does work on the ramp. Include it." },
                    new Slip { Code = "used-cos", Value = () => Lost / (speed * speed / 2 - G * Math.Cos(Rad(angle)) * climb), Help = "You need the height that the block gains. Is that Δx sin θ or Δx cos θ?" }
                },
                Working = () => new[]
                {
                    "From Y to P: W<sub>net</sub> = ΔE<sub>k</sub>", "W<sub>f</sub> + W<sub>w</sub> = ½Mv<sub>P</sub>² − ½Mv<sub>Y</sub>²",
                    $"({Num(rampRub)})({Num(climb)}) cos 180° + M(9,8)(sin {Num(angle)}°)({Num(climb)}) cos 180° = 0 − ½M({Num(speed * speed)} − {Num(2 * floorRub * level)}/M)", $"M = {Num(mass)} kg"
                },
                Show = With(false, Freeze(() => End, "The block is at rest at P. Which kind of energy does it have here, and what happened to the rest?")),
                Prove = With(false, Run(() => 0, () => End, "The bars now have numbers. Check them with your value of M."))
            });
            Questions.Add(new Question
            {
                Number = "5.5", Concept = "Work done by the non-conservative force", Marks = 3, Unit = "J", Ask = "Calculate the total work done by friction on the block from X to P.",
                Answer = () => -Lost,
                Slips =
                {
                    new Slip { Code = "sign-of-work", Value = () => Lost, Help = "Friction acts opposite to the displacement all the way. What is the sign of its work?" }, new Slip { Code = "ramp-only", Value = () => -rampRub * climb, Help = "That is for the ramp. Add the work from X to Y." },
                    new Slip { Code = "floor-only", Value = () => -floorRub * level, Help = "That is for the floor. Add the work from Y to P." }
                },
                Working = () => new[] { "W<sub>f</sub> = fΔx cos θ, for each part", $"= ({Num(floorRub)})({Num(level)}) cos 180° + ({Num(rampRub)})({Num(climb)}) cos 180°", $"= {Num(-Lost)} J", "This is equal to ΔE<sub>k</sub> + ΔE<sub>p</sub> from X to P." },
                Show = With(false, Run(() => 0, () => End, "Look at the red arrow and at the bar for the total. The frictional force is not the same in the two parts."))
            });
            Questions.Add(new Question
            {
                Number = "5.6", Concept = "No friction, a heavier block", Marks = 2, Ask = $"Suppose that the floor and the ramp are frictionless. A second block, with mass 2M, also passes X at {Num(speed)} m·s⁻¹. How does the height that it reaches compare with the height that the first block reaches? Choose the answer with the right reason.",
                Options = new[]
                {
                    "The same height: ½mv² = mgh, and the mass cancels", "Half the height: the weight that pulls it back is twice as large",
                    "Twice the height: it has twice the kinetic energy at X", "Four times the height: its kinetic energy is squared"
                },
                Why = "Mechanical energy is conserved. The heavier block has twice the kinetic energy, but it also needs twice the potential energy for each metre of height.",
                Slips =
                {
                    new Slip { Option = 1, Code = "weight-only", Help = "Its kinetic energy at X is also larger. Write down ½mv² = mgh." }, new Slip { Option = 2, Code = "energy-only", Help = "It also needs more energy for each metre of height. Write down ½mv² = mgh." },
                    new Slip { Option = 3, Code = "square-mass", Help = "In ½mv² only the speed is squared." }
                },
                Prove = With(true, Run(() => 0, () => End, "Both blocks slide without friction now. Watch how high they go."))
            });
        }
    }
}
