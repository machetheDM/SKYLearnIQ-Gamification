using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// An electric pump lifts water from a borehole at a constant speed. Above the ground 1 unit is 1 m. The borehole is drawn
    /// 7,2 units deep, whatever its real depth.
    /// </summary>
    public class EnergyBorehole : ExamProblem
    {
        const double G = 9.8, Deep = 7.2, Rising = 0.62, Bands = 5;     // m·s⁻², units, bands of water passing each second of the picture
        double depth, water, rate;                      // m, kg, kg·s⁻¹
        bool strong;                                    // the second pump, with twice the power
        double Work => water * G * depth;
        double Time => water / rate;
        double Power => Work / Time;
        double Lifted => Math.Min(water, Now * rate * (strong ? 2 : 1));

        Prop pump; readonly Shape[] bands = new Shape[(int)Bands]; Shape gauge; Sign level, note, slugName; EnergyArrow up, down; EnergyChart chart;
        double turn; Question free, zero, lift, power;

        public override string Id => "exam-energy-borehole";
        public override string Title => "An electric pump lifts water from a borehole";
        public override string Topic => "Work, energy and power";
        public override string Subject => "Physics";
        public override string Aim => "A pump lifts water from under the ground at a constant speed. Find the work done and the power of the pump.";
        public override string[] Problem => new[]
        {
            $"On a farm, an electric pump lifts water vertically from a source {Num(depth)} m below the ground. The water moves upwards at a constant speed.",
            $"The pump lifts {Num(rate)} kg of water each second. It takes {Num(water)} kg of water to fill the tank.",
            "Ignore ALL effects of friction, and the small height from the ground to the top of the tank."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 5", "NSC May/June 2021 P1, question 5", "NSC February/March 2017 P1, question 5" };
        public override string Model => "The borehole is drawn shorter than it is. A real pump must also work against friction in the pipe, and it loses energy as heat and sound.";
        public override string[] DataSheet => new[] { "W = FΔx cos θ", "W<sub>net</sub> = ΔE<sub>k</sub>", "W<sub>nc</sub> = ΔE<sub>k</sub> + ΔE<sub>p</sub>", "E<sub>p</sub> = mgh", "P = W/Δt", "P<sub>ave</sub> = Fv<sub>ave</sub>", "g = 9,8 m·s⁻²" };

        protected override void Build()
        {
            depth = 15 + 3 * Random.Next(0, 6); rate = new[] { 2, 2.5, 4 }[Random.Next(3)]; water = 200 + 100 * Random.Next(0, 4);
            Scene.Room = "EnergyFarm"; Scene.Look(0.35, -1.75, 0, 22.5, 5, 4);
            pump = Scene.Add("EnergyPump"); pump.Tap = "play"; Scene.Add("EnergyPipe");
            Scene.Shape("5AA9DD").Tube(new[] { new V3(0, -7.6, 0.5), new V3(0, 0.05, 0.5) }, 0.2, 16);
            for (int i = 0; i < bands.Length; i++) bands[i] = Scene.Shape(i == 0 ? "F59E0B" : "2F7FBC").Tube(new[] { new V3(0, -0.35, 0.5), new V3(0, 0.35, 0.5) }, i == 0 ? 0.225 : 0.21, 16);
            gauge = EnergyChart.Box(Scene.Shape("38BDF8", 1, true)); level = Scene.Label("", 3.4, 0, 0.7, 0.34);
            Scene.Shape("0F172A", 1, true).Tube(new[] { new V3(3.12, 1.25, 0.78), new V3(3.12, 3.2, 0.78), new V3(3.68, 3.2, 0.78), new V3(3.68, 1.25, 0.78), new V3(3.12, 1.25, 0.78) }, 0.03, 5);
            Scene.Measure(new V3(-1.5, 0, -0.2), new V3(-1.5, -Deep, -0.2), Num(depth) + " m", new V3(-0.1, 0, -0.1), 0.46);
            Scene.Label("water source", -4.6, -7.75, -0.2, 0.36, "1D4ED8"); Scene.Label("ground level", -4.6, 0.3, -0.2, 0.34, "475569");
            slugName = Scene.Label("a fixed mass\nof water", 0, 0, -0.1, 0.3, "92400E");
            up = new EnergyArrow(Scene, "F of the pump", "C2410C", 0.07, 0.34); down = new EnergyArrow(Scene, "w", "6D28D9", 0.07, 0.4);
            note = Scene.Label("twice the power", -0.2, 2.25, 0, 0.42, "B45309");
            chart = new EnergyChart(Scene, "Work done on the water", 2.3, -3.6, -0.55, 4.3, 1.35, Work, 1, 0.33, ("by F", "C2410C"), ("by w", "6D28D9"), ("net", "334155"));
            Ask();
            Timeline(Time, Time / 9, places: 0, known: () => power.Closed);
            Read("Water lifted", () => Num(Lifted, 0) + " kg");
            ReadAfter(lift, "Work done by the pump", () => Num(water * G * depth * Lifted / water, 0) + " J");
            ReadAfter(power, "Power", () => Num(Power * (strong ? 2 : 1)) + " W");
            Message = "Press Play. Follow the orange piece of water: does it speed up on its way to the ground?";
        }

        void SetPump(bool other) { strong = other; SetEnd(other ? Time / 2 : Time); }
        Action With(bool other, Action then) => () => { if (strong != other) SetPump(other); then(); };

        protected override void Pose(double dt)
        {
            // The bands move with the clock, so that they stop when it stops. Each band goes from the source to the pump.
            double phase = Now / Time * 9 * Rising / Bands * (strong ? 2 : 1) * 1.6 + 0.22, slug = 0;
            for (int i = 0; i < bands.Length; i++) { double p = phase + i / Bands; p -= Math.Floor(p); double y = -7.1 + p * 6.9; bands[i].At = new V3(0, y, 0); if (i == 0) slug = y; }
            slugName.Visible = !zero.Closed; slugName.At = new V3(1.55, slug, -0.1);
            up.Show(new V3(0, slug + 0.38, -0.05), new V3(0, 1.3, 0), free.Closed, new V3(-1.2, -0.35, 0)); down.Show(new V3(0, slug - 0.38, -0.05), new V3(0, -1.3, 0), free.Closed, new V3(-0.45, 0.4, 0));
            if (Playing) turn += dt * (strong ? 900 : 450); pump["Fan"].Turn = new V3(0, turn % 360, 0);
            double full = Lifted / water; gauge.At = new V3(3.4, 1.27, 0.8); gauge.Scale = new V3(0.5, Math.Max(0.01, 1.9 * full), 0.04);
            level.Text = Num(Lifted, 0) + " kg"; level.At = new V3(4.75, 1.4 + 1.9 * full, 0.7); note.Visible = strong;
            chart.Show(zero.Closed, lift.Closed, Work * full, -Work * full, 0);
        }

        void Ask()
        {
            Questions.Add(EnergyAsk.Power("6.1"));
            Questions.Add(free = new Question
            {
                Number = "6.2", Concept = "Forces on the moving water", Marks = 2, Ask = "On paper, draw a labelled free-body diagram for a fixed mass of water as it moves up the pipe at a constant speed. Then choose every force that is on your diagram.",
                Options = new[] { "The gravitational force (weight), downwards", "The force of the pump, upwards", "A frictional force, downwards", "An extra force of motion, upwards" },
                Rights = new[] { 0, 1 },
                Why = "Friction is ignored, so only two forces act. The speed is constant, so the net force is zero and the two arrows have the same length.",
                Slips = { new Slip { Option = 2, Code = "ignored-friction", Help = "Read the last line of the problem again." }, new Slip { Option = 3, Code = "force-of-motion", Help = "At a constant speed the net force is zero. Motion itself is not a force." } },
                Show = With(false, Run(() => 0, () => End * 0.55, "Follow the orange piece of water. What pulls it down, and what makes it go up?")),
                Prove = With(false, Run(() => 0, () => End * 0.55, "The two arrows have the same length all the way up."))
            });
            Questions.Add(zero = new Question
            {
                Number = "6.3", Concept = "Net work at a constant speed", Marks = 2, Ask = "Why is the net work done on the water zero while it moves up the pipe?",
                Options = new[]
                {
                    "The speed is constant, so the change in kinetic energy is zero", "The pump does no work when the speed is constant",
                    "The gravitational force does no work on water in a pipe", "The potential energy of the water does not change"
                },
                Why = "W<sub>net</sub> = ΔE<sub>k</sub> = 0. The pump does positive work and the gravitational force does the same amount of negative work.",
                Slips =
                {
                    new Slip { Option = 1, Code = "no-work-at-constant-speed", Help = "The pump exerts an upward force and the water moves upwards. Is that work?" }, new Slip { Option = 2, Code = "weight-no-work", Help = "The weight acts downwards and the water moves upwards. Is that work?" },
                    new Slip { Option = 3, Code = "potential-constant", Help = "The water gets higher. What happens to its potential energy?" }
                },
                Show = With(false, Run(() => 0, () => End * 0.55, "Watch the orange piece of water. Does it get faster, get slower, or keep the same speed?")),
                Prove = With(false, Run(() => 0, () => End, "The two bars for work grow by the same amount, in opposite directions."))
            });
            Questions.Add(lift = new Question
            {
                Number = "6.4", Concept = "Work done by the pump", Marks = 3, Unit = "J", Ask = $"Calculate the work done by the pump to lift {Num(water)} kg of water from the source to the ground.",
                Answer = () => Work,
                Slips =
                {
                    new Slip { Code = "forgot-g", Value = () => water * depth, Help = "The force that lifts the water is equal to its weight, mg." }, new Slip { Code = "one-second", Value = () => rate * G * depth, Help = "That is the work for the water of one second. Use the mass of all the water." },
                    new Slip { Code = "force-for-work", Value = () => water * G, Help = "That is the weight of the water. Multiply it by the distance that it moves." }
                },
                Working = () => new[] { "W<sub>nc</sub> = ΔE<sub>k</sub> + ΔE<sub>p</sub>", "W<sub>pump</sub> = 0 + mgΔh", $"= ({Num(water)})(9,8)({Num(depth)})", $"= {Num(Work)} J" },
                Show = With(false, Run(() => 0, () => End, "The pump lifts water until the tank is full. How much potential energy does each kilogram of water gain?")),
                Prove = With(false, Freeze(() => End, "All the water is lifted. Read the work done by the pump on the scene."))
            });
            Questions.Add(new Question
            {
                Number = "6.5", Concept = "Work done by the gravitational force", Marks = 1, Unit = "J", Ask = "Write down the work done by the gravitational force on the same water.",
                Answer = () => -Work,
                Slips = { new Slip { Code = "sign-of-work", Value = () => Work, Help = "The weight acts downwards and the displacement is upwards." } },
                Working = () => new[] { "W<sub>net</sub> = W<sub>pump</sub> + W<sub>w</sub> = 0", $"W<sub>w</sub> = {Num(-Work)} J" }
            });
            Questions.Add(power = new Question
            {
                Number = "6.6", Concept = "Average power of the pump", Marks = 4, Unit = "W", Ask = "Calculate the average power of the pump while it lifts this water. Ignore energy lost as heat and sound.",
                Answer = () => Power,
                Slips =
                {
                    new Slip { Code = "divided-by-rate", Value = () => Work / rate, Help = $"{Num(rate)} kg·s⁻¹ is not a time. How many seconds does it take to lift {Num(water)} kg?" }, new Slip { Code = "divided-by-mass", Value = () => Work / water, Help = "Power is work divided by time. First find the time." },
                    new Slip { Code = "multiplied-by-time", Value = () => Work * Time, Help = "Power is work divided by time." }
                },
                Working = () => new[] { "Δt = mass ÷ mass each second", $"= {Num(water)}/{Num(rate)} = {Num(Time)} s", "P = W/Δt", $"= {Num(Work)}/{Num(Time)}", $"= {Num(Power)} W" },
                Show = With(false, Freeze(() => End, $"The tank is full. {Num(rate)} kg went up in each second. How many seconds did it take? The clock is hidden for now.")),
                Prove = With(false, Freeze(() => End, "Read the time and the power on the Scene tab."))
            });
            Questions.Add(new Question
            {
                Number = "6.7", Concept = "A more powerful pump", Marks = 2, Ask = "Another pump has twice the power of this one. It lifts the same mass of water through the same height. How does it compare with the first pump?",
                Options = new[] { "It does the same work in half the time", "It does twice the work in the same time", "It does twice the work in half the time", "It does half the work in the same time" },
                Why = "The work mgΔh depends only on the mass and the height. P = W/Δt, so twice the power means half the time.",
                Slips =
                {
                    new Slip { Option = 1, Code = "work-for-power", Help = "The mass and the height are the same. Does the work change?" }, new Slip { Option = 2, Code = "work-for-power", Help = "The mass and the height are the same. Does the work change?" },
                    new Slip { Option = 3, Code = "inverse-power", Help = "Work out mgΔh for both pumps first." }
                },
                Show = With(false, Freeze(() => 0, "Write down the work done to fill the tank. Does it depend on which pump you use?")),
                Prove = With(true, Run(() => 0, () => End, "This pump has twice the power. Compare the time and the work with the first pump."))
            });
        }
    }
}
