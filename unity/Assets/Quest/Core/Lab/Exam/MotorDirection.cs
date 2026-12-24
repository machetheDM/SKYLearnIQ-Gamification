using System;
using System.Collections.Generic;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A DC motor that is held still until the learner has predicted which way it will turn.</summary>
    public class MotorDirection : ElectrodynamicsProblem
    {
        const double Turn = 1;                  // s for one rotation
        int north, plus;                        // at first: 1 when the north pole, or the battery's positive terminal, is on the left
        ElectrodynamicsMachine machine; ElectrodynamicsHand hand; Prop battery; Shape red, black; Sign[] signs; Sign part;
        LabChoice first, second, leads, magnets; bool near; int wired;
        Question direction, name, swap;

        public override string Id => "exam-dc-motor-direction";
        public override string Title => "Which way will the motor turn?";
        public override string Aim => "Follow the current from the battery, use the left-hand rule, and predict which way a DC motor turns. Then let it go.";
        public override string[] Problem => new[]
        {
            "Naledi builds a simple DC motor. A coil can turn between the poles of two magnets, and a battery is connected to the two brushes.",
            $"The north pole is on the {(north > 0 ? "left" : "right")}. The positive terminal of the battery is connected to the brush on the {(plus > 0 ? "left" : "right")}.",
            "At first the coil is flat (horizontal), and Naledi holds it still. There is a current in the coil.",
            FrontView
        };
        public override string[] PastPapers => new[] { "NSC November 2023 P1, question 9.1", "NSC May/June 2022 P1, question 9.1", "NSC November 2020 P1, question 9.1", "NSC May/June 2018 P1, question 10.1", "NSC May/June 2016 P1, question 10.1" };
        public override string Model => "The coil has one thick turn, and it turns at a constant speed. A real motor speeds up first. The yellow dots show conventional current, from the positive terminal to the negative terminal.";
        public override string[] DataSheet => new[] { "Left-hand rule for a motor: first finger = field (from N to S), second finger = current (from + to −), thumb = force on the wire" };

        int North => magnets != null && magnets.Index == 1 ? -north : north;
        int Plus => leads != null && leads.Index == 1 ? -plus : plus;
        /// <summary>1 when the motor turns clockwise. The force on the side that is on the left points up then.</summary>
        int Clockwise => Math.Sign(ElectrodynamicsDraw.Cross(new V3(0, 0, Plus), new V3(North, 0, 0)).Y);

        protected override void Build()
        {
            north = Random.Next(2) * 2 - 1; plus = Random.Next(2) * 2 - 1;
            machine = new ElectrodynamicsMachine(Scene, 1, false); machine.Coil.Tap = "play";
            battery = Scene.Add("Battery6V", 0, 0.16, -1.8); battery.Scale = 0.72;
            red = Scene.Shape("DC2626"); black = Scene.Shape("1F2937");
            signs = new[] { Scene.Label("+", 0, 1.22, -1.8, 0.34, "B91C1C"), Scene.Label("−", 0, 1.22, -1.8, 0.34, "0F172A") };
            part = Scene.Label("A", 0, 2.36, -1.3, 0.3, "9A3412");
            hand = new ElectrodynamicsHand(Scene, false, new V3(-0.3, 4.55, 0.5));
            first = Choice("first", "Left hand: point the first finger (field)", new[] { "To the right", "To the left" }, Tell);
            second = Choice("second", "Left hand: point the second finger (current)", new[] { "To the back", "To the front" }, Tell);
            Ask();
            Timeline(2 * Turn, 0.16);
            // The motor would answer the question, so it is held still until then.
            The("play").Enabled = () => direction.Closed; The("time").Enabled = () => direction.Closed;
            leads = Choice("leads", "Leads to the battery", new[] { "As at first", "Swapped" }); magnets = Choice("magnets", "Poles of the magnets", new[] { "As at first", "Swapped" });
            leads.Visible = magnets.Visible = () => swap.Closed;
            Far(); Message = "The coil is held still. Follow the yellow dots from the + of the battery to the LEFT side of the coil. Then set the left hand.";
        }

        void Far() { near = false; Scene.Look(0.1, 2.9, 0.3, 13.7, 24, 22); }
        void Near() { near = true; Scene.Look(0.15, 1.7, -0.7, 7.8, 24, 26); }
        void Tell() => Message = $"The thumb now points {(ThumbUp ? "up" : "down")}. That is the force on a wire with this field and this current.";
        V3 First => new V3(first.Index == 0 ? 1 : -1, 0, 0);
        V3 Second => new V3(0, 0, second.Index == 0 ? 1 : -1);
        bool ThumbUp => ElectrodynamicsDraw.Cross(Second, First).Y > 0;
        /// <summary>Sets the hand for the left side of the coil.</summary>
        void Fit() { Far(); first.Index = North > 0 ? 0 : 1; second.Index = Plus > 0 ? 0 : 1; }

        void Connect()
        {
            if (wired == Plus) return; wired = Plus;
            battery.Turn = new V3(0, Plus > 0 ? 0 : 180, 0);
            // The battery's inside, from the terminal on the right to the one on the left.
            V3 low = new V3(-0.27 * Plus, 0.4, 0), high = new V3(0.27 * Plus, 0.4, 0);
            if (Plus > 0) machine.Wire(red, black, battery, "Plus", "Minus", high, low); else machine.Wire(black, red, battery, "Minus", "Plus", high, low);
            signs[0].At = new V3(-0.42 * Plus, 1.3, -1.95); signs[1].At = new V3(0.42 * Plus, 1.3, -1.95);
        }

        protected override void Pose(double dt)
        {
            Connect(); bool free = direction.Closed; double t = free ? Now : 0;
            machine.North = North; machine.Angle = -Clockwise * 360 * t / Turn;
            // At the gaps in the split ring there is no current for a moment, and the coil's own motion carries it on.
            double c = Math.Cos(machine.Angle * Math.PI / 180); bool touching = Math.Abs(c) > 0.17; double current = touching ? Plus : 0;
            machine.Pose(dt, current, V3.Up * (free ? machine.Push(current) * 0.85 : 0), "Force", true, true, Playing ? 1.6 : 0.9);
            machine.Turning(free ? Clockwise : 0); machine.Names[0].Visible = !near;
            part.Visible = near || !name.Closed;
            hand.Thumb = V3.Up * (ThumbUp ? 1 : -1); hand.First = First; hand.Pose(dt);
        }

        void Ask()
        {
            Questions.Add(name = new Question
            {
                Number = "3.1", Concept = "Name the component", Marks = 1, Ask = "Write down the name of component A, the ring on the axle that is cut into two halves.",
                Options = new[] { "Split ring (commutator)", "Slip rings", "Armature", "Carbon brush" },
                Why = "A DC motor has a split ring, which is also called a commutator.",
                Slips = { new Slip { Option = 1, Code = "slip-for-split", Help = "Slip rings are two whole rings. Look at the gaps in this ring." } },
                Show = Freeze(() => 0, "Look closely at A. There is a gap between its two halves.", Near)
            });
            Questions.Add(new Question
            {
                Number = "3.2", Concept = "Energy in a motor", Marks = 2, Ask = "State the energy conversion that takes place while the motor turns.",
                Options = new[] { "Electrical energy to mechanical (kinetic) energy", "Mechanical (kinetic) energy to electrical energy", "Magnetic energy to electrical energy" },
                Why = "The battery supplies electrical energy to the coil, and the coil turns.",
                Slips = { new Slip { Option = 1, Code = "generator-for-motor", Help = "That is what a generator does. What does this machine receive, and what does it give?" } }
            });
            Questions.Add(direction = new Question
            {
                Number = "3.3", Concept = "Direction of rotation", Marks = 2, KeepOrder = true, Ask = "Naledi lets the coil go. In which direction does it turn, as seen from the front?",
                Options = new[] { "Clockwise", "Anticlockwise" }, Right = Clockwise > 0 ? 0 : 1,
                Why = $"The current flows {(plus > 0 ? "to the back" : "to the front")} in the left side of the coil, and the field points to the {(north > 0 ? "right" : "left")}. The left-hand rule gives a force that points {(Clockwise > 0 ? "up" : "down")} on the left side and {(Clockwise > 0 ? "down" : "up")} on the right side.",
                Show = Freeze(() => 0, "Look at the left side of the coil. Which way do the yellow dots go in it? Set the second finger that way, and the first finger from N to S. The thumb then shows the force on the left side.", Far),
                Prove = Run(() => 0, () => 2 * Turn, "The hand is set for the left side of the coil. The green arrows show the two forces, and the coil turns.", Fit)
            });
            Questions.Add(new Question
            {
                Number = "3.4", Concept = "Function of the commutator", Marks = 2, Ask = "What is the function of component A in this motor?",
                Options = new[] { "It reverses the current in the coil every half turn, so that the coil keeps turning in one direction", "It keeps the current in the coil in one direction, so that the coil keeps turning in one direction", "It makes the current in the coil larger, so that the coil turns faster", "It changes the direct current of the battery into a larger voltage" },
                Why = "After half a turn, the side that was on the left is on the right. Its force must now have the opposite direction, so its current must reverse.",
                Slips = { new Slip { Option = 1, Code = "coil-current-constant", Help = "Follow the copper side for one full turn. Does the current in it always have the same direction?" } },
                Show = () => { if (direction.Closed) Run(() => 0, () => 1.2 * Turn, "Follow the copper side. Look at the yellow arrow on it before and after the gaps pass the brushes.", Near)(); else Freeze(() => 0, "Each half of A is joined to one end of the coil. After half a turn, each half touches the other brush. Answer question 3.3 to set the coil free.", Near)(); },
                Prove = Run(() => 0, () => 1.2 * Turn, "The yellow arrow on the copper side reverses at each gap. The side on the left always has the same current and the same force.", Far)
            });
            Questions.Add(new Question
            {
                Number = "3.5", Concept = "Make the motor turn faster", Marks = 2, Ask = "Which TWO changes will make the coil turn faster? Choose both.",
                Options = new[] { "Use stronger magnets", "Use a battery with a higher emf", "Swap the leads to the battery", "Use a coil with a smaller area", "Replace the split ring with slip rings" }, Rights = new[] { 0, 1 },
                Why = "A stronger field or a larger current gives a larger force on each side of the coil. More turns or a larger area also give a larger turning effect.",
                Slips = { new Slip { Option = 2, Code = "swap-is-faster", Help = "Does a current in the other direction have a different size?" }, new Slip { Option = 3, Code = "small-coil", Help = "A smaller coil has less turning effect: the wires are shorter and closer to the axle." }, new Slip { Option = 4, Code = "slip-rings-in-motor", Help = "What would the motor do after half a turn if the current in the coil did not reverse?" } }
            });
            Questions.Add(swap = new Question
            {
                Number = "3.6", Concept = "Reverse the rotation", Marks = 2, Ask = "Which of these changes, made to the motor as it was at first, will reverse the direction of rotation? Choose every right change.",
                Options = new[] { "Swap the leads to the battery, and leave the magnets as they are", "Swap the two poles of the magnets, and leave the battery as it is", "Swap the leads to the battery and also swap the poles", "Replace the magnets with stronger ones" }, Rights = new[] { 0, 1 },
                Why = "The force reverses when the current reverses or when the field reverses. When both reverse, the force stays the same.",
                Slips = { new Slip { Option = 2, Code = "both-reverse", Help = "Use the left hand. Reverse the first finger AND the second finger. What happens to the thumb?" }, new Slip { Option = 3, Code = "strength-reverses", Help = "That changes the size of the force. Does it change its direction?" } },
                Show = () => { Far(); Message = "Use the left hand on the Scene tab. Change one finger and look at the thumb. Then change the other finger too."; },
                Prove = Run(() => 0, () => 2 * Turn, "The leads AND the poles are swapped, and the coil still turns the same way. On the Scene tab, change one of them back.", () => { leads.Index = 1; magnets.Index = 1; Fit(); })
            });
            Questions.Add(new Question
            {
                Number = "3.7", Concept = "Change the motor into an AC generator", Marks = 1, Ask = "Naledi takes the battery away, connects a lamp and turns the coil by hand. Which component must she replace so that the machine is an AC generator?",
                Options = new[] { "The split ring, with slip rings", "The magnets, with stronger magnets", "The coil, with a coil of more turns", "The brushes, with a second battery" },
                Why = "With slip rings, each end of the coil always stays connected to the same brush. The current in the lamp then changes direction every half turn."
            });
        }
    }
}
