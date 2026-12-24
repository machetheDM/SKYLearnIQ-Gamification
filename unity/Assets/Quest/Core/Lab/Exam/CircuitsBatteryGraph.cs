using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>The graphs of the experiment on emf and internal resistance: V against I, and R against 1/I.</summary>
    public class CircuitsBatteryGraph : CircuitsProblem
    {
        // emf, r, fixed resistor
        static readonly double[][] Sets = { new[] { 9, 1, 5.0 }, new[] { 12, 1.2, 6 }, new[] { 6, 0.5, 3 }, new[] { 9, 0.8, 4 }, new[] { 12, 1, 5.0 }, new[] { 6, 0.8, 3 } };
        const double Low = 0.4, High = 1.2, Most = 25;           // A, A, Ω
        double emf, r, fixed_;
        CircuitsPart slide, a, v1, v2; LabSlider ohms; LabChoice graph;
        Question which, inner, emfQ, resistor, change, inverse;

        double V1(double i) => emf - i * r;

        public override string Id => "exam-circuit-battery-graph";
        public override string Title => "Two voltmeters, two graphs";
        public override string Aim => "Read the emf, the internal resistance and a resistance from the graphs of an experiment.";
        public override string[] Problem => new[]
        {
            "Learners do an experiment with a battery that has an unknown emf and internal resistance. They connect it to a resistor R₁, a rheostat (variable resistor) and an ammeter. Voltmeter V₁ is across the battery and voltmeter V₂ is across resistor R₁.",
            "They change the resistance of the rheostat and record the readings on all the meters. Then they draw two graphs of potential difference against current, X and Y. The graphs are on the Scene tab.",
            $"Graph X passes through the points ({Num(Low)} A; {Num(V1(Low))} V) and ({Num(High)} A; {Num(V1(High))} V). Graph Y passes through the origin and the point ({Num(High)} A; {Num(High * fixed_)} V)."
        };
        protected override string Try => "Move the slider of the rheostat. Watch the meters, the moving charge and the graphs.";
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 1.8", "NSC November 2018 P1, question 9", "NSC May/June 2017 P1, question 9.1", "NSC November 2014 P1, question 8.1" };
        public override string Model => "Red wires are at a high potential and blue wires at a low one. " + DotsShow + " The points of a real experiment lie close to the line, not exactly on it.";

        protected override void Build()
        {
            var x = Sets[Random.Next(Sets.Length)]; emf = x[0]; r = x[1]; fixed_ = x[2]; Pace = 1.1; Lift = 2.2 / emf;
            v1 = Voltmeter("V₁", -2.6, 1.55, 2.6, 1.55, -1); v1.At = 0.77;
            Battery("emf", "r", emf, r, -2.6, 0.6, 2.6, 0.6);
            a = Ammeter("A", 2.6, 0.6, 2.6, -1.4, -1); slide = Rheostat("rheostat", 8, 2.6, -1.4, 0.2, -1.4); Resistor("R₁", fixed_, 0.2, -1.4, -2.6, -1.4).At = 0.6;
            v2 = Voltmeter("V₂", 0.2, -0.65, -2.6, -0.65, 1);
            v2.At = 0.28; Wire(0.2, -0.65, 0.2, -1.4); Wire(-2.6, -1.4, -2.6, -0.65, -2.6, 0.6, -2.6, 1.55); Wire(2.6, 0.6, 2.6, 1.55);
            Assemble(0, 10.8);
            ohms = Slider("ohms", "Resistance of the rheostat", 0, Most, 0.5, 8, "Ω", () => { Change(); Message = "The dots on the graphs show the readings now."; }); slide.Prop.Tap = "ohms";
            graph = Choice("graph", "Graph", new[] { "V against I", "R against 1/I" });
            Ask();
            Message = "Move the slider of the rheostat. Watch the three meters and the graphs.";
        }
        protected override void Pose(double dt)
        {
            slide.Value = Math.Max(1e-3, ohms.Value); Net.Solve(); slide.Prop["Slider"].Move = new V3(-0.75 + 1.5 * ohms.Value / Most, 0, 0);
            base.Pose(dt);
        }
        Action With(double ohm, bool height, string say, int which = 0) => () => { See(say, height)(); ohms.Set(ohm); graph.Set(which); Message = say; };

        public override Graph Graph()
        {
            double i = Math.Abs(a.Amps), small = emf / (fixed_ + r + Most), big = emf / (fixed_ + r);
            if (graph.Index == 0)
            {
                Series x = new Series { Line = true, Name = "Graph X" + (which.Closed ? " (V₁)" : "") }, y = new Series { Line = true, Colour = "EA580C", Name = "Graph Y" + (which.Closed ? " (V₂)" : "") }, now = new Series { Colour = "0F172A" };
                double from = emfQ.Closed ? 0 : small; x.Points.Add((from, V1(from))); x.Points.Add((big, V1(big))); y.Points.Add((0, 0)); y.Points.Add((big, big * fixed_)); now.Points.Add((i, V1(i))); now.Points.Add((i, i * fixed_));
                return new Graph { Title = "Potential difference against current", X = "Current (A)", Y = "Potential difference (V)", MinX = 0, MaxX = 2, MinY = 0, MaxY = emf + 1, Series = { x, y, now } };
            }
            var line = new Series { Line = true, Colour = "7C3AED" }; line.Points.Add((0, -r)); line.Points.Add((1 / small, emf / small - r));
            var dot = new Series { Colour = "0F172A" }; dot.Points.Add((1 / i, emf / i - r)); var zero = new Series { Line = true, Colour = "94A3B8" }; zero.Points.Add((0, 0)); zero.Points.Add((1 / small, 0));
            return new Graph { Title = "External resistance against 1/current", X = "1/I (A⁻¹)", Y = "External resistance (Ω)", MinX = 0, MinY = -5, Series = { zero, line, dot } };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Controlled variable", Marks = 1, Ask = "Which factor must be kept constant during this experiment?",
                Options = new[] { "The temperature of the resistor and the battery", "The current in the circuit", "The resistance of the rheostat", "The reading on voltmeter V₁" },
                Why = "Resistance changes with temperature. Learners switch the circuit off between readings, so that nothing gets hot."
            });
            Questions.Add(which = new Question
            {
                Number = "1.2", Concept = "Match a graph to a voltmeter", Marks = 2, Ask = "Which voltmeter gave the readings for graph X?",
                Options = new[] { "V₁, because more volts are lost inside the battery when the current is larger", "V₂, because the potential difference across R₁ decreases when the current increases", "V₁, because the emf of the battery decreases when the current increases", "V₂, because the graph does not pass through the origin" },
                Why = "V₁ = emf − Ir, so it decreases as I increases. V₂ = IR₁ is directly proportional to I, so it gives graph Y.",
                Slips = { new Slip { Option = 1, Code = "falls-across-resistor", Help = "For a resistor V = IR. What happens to V when I increases?" }, new Slip { Option = 2, Code = "emf-changes", Help = "The voltmeter is right, but the emf is constant. What does change?" }, new Slip { Option = 3, Code = "origin", Help = "If there is no current in R, what is the potential difference across it?" } },
                Show = With(2, true, "The rheostat is set to a small resistance, so the current is large. Raise the resistance slowly and watch the heights at V₁ and V₂."),
                Prove = With(2, false, "Open the Scene tab. Move the slider, and compare the two dots on the graph with the readings of V₁ and V₂.")
            });
            Questions.Add(inner = new Question
            {
                Number = "1.3.1", Concept = "Internal resistance from the gradient", Marks = 3, Unit = "Ω", Within = 0.03, Ask = $"Use the gradient of graph X to determine the internal resistance of the battery. The points are ({Num(Low)} A; {Num(V1(Low))} V) and ({Num(High)} A; {Num(V1(High))} V).", Answer = () => r,
                Slips =
                {
                    new Slip { Code = "negative", Value = () => -r, Help = "The gradient is −r. A resistance is not negative." }, new Slip { Code = "upside-down", Value = () => 1 / r, Help = "Gradient is ΔV ÷ ΔI, not ΔI ÷ ΔV." }, new Slip { Code = "one-point", Value = () => V1(High) / High, Help = "Use the change in V and the change in I between two points. The line does not go through the origin." }
                },
                Working = () => new[] { "V<sub>ext</sub> = emf − Ir, so the gradient is −r", $"gradient = ΔV / ΔI = ({Num(V1(High))} − {Num(V1(Low))}) / ({Num(High)} − {Num(Low)})", $"= −{Num(r)}", $"r = {Num(r)} Ω" },
                Show = With(3, true, "Look at the drop inside the battery. How much larger does it get for each extra ampere?")
            });
            Questions.Add(emfQ = new Question
            {
                Number = "1.3.2", Concept = "Emf from the graph", Marks = 2, Unit = "V", Within = 0.01, Ask = "Determine the emf of the battery.", Answer = () => emf,
                Slips = { new Slip { Code = "read-a-point", Value = () => V1(Low), Help = "At that point a current flows, so some volts are lost. Go on to a current of zero." }, new Slip { Code = "wrong-way", Value = () => V1(Low) - Low * r, Help = "Add the lost volts to the voltmeter reading." } },
                Working = () => new[] { "The emf is where graph X cuts the potential difference axis (I = 0).", $"emf = V + Ir = {Num(V1(Low))} + ({Num(Low)})({Num(r)})", $"emf = {Num(emf)} V" },
                Show = With(Most, true, "The current is now as small as it can be. How far is V₁ below the red emf line? What if the current were zero?"),
                Prove = With(Most, false, "On the Scene tab, graph X now goes on to the axis. It cuts the axis at the emf.")
            });
            Questions.Add(resistor = new Question
            {
                Number = "1.4", Concept = "Resistance from a graph", Marks = 2, Unit = "Ω", Ask = $"Graph Y passes through the origin and the point ({Num(High)} A; {Num(High * fixed_)} V). Calculate the resistance of R₁.", Answer = () => fixed_,
                Slips = { new Slip { Code = "upside-down", Value = () => 1 / fixed_, Help = "Resistance is V ÷ I." }, new Slip { Code = "used-graph-x", Value = () => V1(High) / High, Help = "That point is on graph X. It gives the resistance of everything outside the battery." } },
                Working = () => new[] { "R₁ = V / I = gradient of graph Y", $"R₁ = {Num(High * fixed_)} / {Num(High)}", $"R₁ = {Num(fixed_)} Ω" }
            });
            Questions.Add(change = new Question
            {
                Number = "1.5", Concept = "Larger resistance outside", Marks = 2, Ask = "The resistance of the rheostat is increased. How do the readings on the ammeter and on V₁ change?",
                Options = new[] { "The ammeter reading decreases and V₁ increases", "The ammeter reading increases and V₁ decreases", "Both decrease", "The ammeter reading decreases and V₁ remains the same" },
                Why = "A larger total resistance gives a smaller current. Fewer volts are lost inside the battery, so V₁ = emf − Ir increases.",
                Slips = { new Slip { Option = 1, Code = "current-increases", Help = "The emf is constant. What does more resistance do to the current?" }, new Slip { Option = 2, Code = "both-decrease", Help = "The current does decrease. Now use V₁ = emf − Ir." }, new Slip { Option = 3, Code = "voltmeter-shows-emf", Help = "V₁ shows the emf only when there is no current." } },
                Show = With(4, false, "Move the slider of the rheostat yourself. Go slowly.")
            });
            Questions.Add(inverse = new Question
            {
                Number = "1.6", Concept = "Graph of R against 1/I", Marks = 3, Ask = "The learners also draw a graph of the total external resistance R (on the y-axis) against 1/I (on the x-axis). It is a straight line. Use R = emf × (1/I) − r and choose every statement that is true.",
                Options = new[] { "The gradient is equal to the emf", "The line cuts the y-axis at −r", "The gradient is equal to the internal resistance", "The line passes through the origin", "The gradient becomes smaller when 1/I increases" },
                Rights = new[] { 0, 1 },
                Why = "Compare R = emf × (1/I) − r with y = mx + c. The gradient m is the emf, and the y-intercept c is −r.",
                Slips = { new Slip { Option = 2, Code = "gradient-is-r", Help = "Compare the equation with y = mx + c. What is multiplied by 1/I?" }, new Slip { Option = 3, Code = "origin", Help = "That would be true only if the battery had no internal resistance." }, new Slip { Option = 4, Code = "not-straight", Help = "A straight line has one gradient everywhere." } },
                Show = With(10, false, "Open the Scene tab. The graph of R against 1/I is there. Move the slider and watch the dot.", 1),
                Prove = With(10, false, "On the Scene tab, look where the line cuts the y-axis: just below zero, at −r.", 1)
            });
        }
    }
}
