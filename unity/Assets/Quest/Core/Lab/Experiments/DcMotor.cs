using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>How a DC motor turns: the force on a current in a magnetic field, and the job of the split ring.</summary>
    public class DcMotor : SpinningCoil
    {
        static readonly double[] Tesla = { 0.05, 0.1, 0.15 }, Pace = { 1, 0.2, 0.04 };
        double turning;             // turns per second, positive anticlockwise
        int way = 1;                // −1 when the current is reversed
        Prop psu; Sign screen; LabSlider amps; LabChoice magnet, pace;
        Lead plus, minus; readonly Flow leads = new Flow(), leads2 = new Flow();

        public override string Id => "dc-motor";
        public override string Title => "How a DC motor turns";
        public override string Aim => "See why a coil that carries a current turns in a magnetic field, and why it keeps turning the same way.";
        public override string[] Method => new[]
        {
            "Raise the current. Look at the yellow arrows (current), the blue lines (field) and the green arrows (force).",
            "Slow the picture down. Follow the white side of the coil through one full turn.",
            "Watch the brushes and the split ring when the coil stands upright.",
            "Reverse the current. Then change the current and the magnets."
        };
        public override string[] Safety => new[] { "Keep fingers, hair and sleeves away from a turning motor.", "A motor that is stuck takes a large current and gets hot. Switch it off." };
        public override string Model => "This is a large demonstration motor. The current stays the same at every speed, which is simpler than in a real motor. The yellow dots show conventional current.";
        public override string[] DataSheet => new[] { "F = BIL for each wire", "Left hand: first finger = field, second finger = current, thumb = force", "Conventional current runs from + to −" };

        double Current => amps.Value * way;
        /// <summary>The force on one side of the coil, in newtons.</summary>
        double Force => Turns * Tesla[magnet.Index] * amps.Value * SideLength;

        protected override void Build()
        {
            Scene.Look(-0.5, 1.1, -0.5, 11.6, 22, 24);
            AddMachine(0.75, 0.4); SetSlipRings(false); Angle = 20;
            psu = Scene.Add("PowerSupply", -2.9, 0, -0.7); psu.Tap = "amps"; screen = Scene.Display(psu, "Display", 0.24, "7CFC9A");
            plus = new Lead { Shape = Scene.Shape(Red) }; minus = new Lead { Shape = Scene.Shape(Black) };

            amps = Slider("amps", "Current", 0, 3, 0.5, 0, "A", Tell);
            Button("reverse", "Reverse the current", () => { way = -way; Connect(); Tell(); });
            magnet = Choice("magnet", "Magnets", new[] { "Weak", "Medium", "Strong" }, () => { SetField(magnet.Index + 2); Tell(); }); magnet.Index = 1;
            pace = Choice("pace", "Picture speed", new[] { "Real", "Slow", "Very slow" });
            Coil.Tap = "reverse";
            Read("Turning speed", () => Num(Math.Abs(turning) * 60, 0) + " turns per minute");
            Read("Force on each side", () => Fix(Force, 1) + " N");
            Names[0].Text = Names[1].Text = "Force F";
            SetField(3); Connect(); Ask();
            Message = "Raise the current to start the motor.";
        }

        void Connect()
        {
            // Reversing the current swaps the two leads at the brushes.
            Post l = BrushPost(Left), r = BrushPost(Right); double edge = Coil.At.X;
            V3[] near(double x) => new[] { new V3(x, 0, -2.0), new V3(edge - 2.4, 0, -1.75), new V3(edge - 2.0, 0.195, -1.6) };
            V3[] round(double x) => new[] { new V3(x, 0, -2.75), new V3(edge + 1.6, 0, -2.75), new V3(edge + 2.35, 0, -2.4), new V3(edge + 2.35, 0, -1.6), new V3(edge + 1.95, 0.195, -1.45) };
            Lay(plus, Front(psu, "Plus"), way > 0 ? l : r, way > 0 ? near(-3.3) : round(-3.6));
            Lay(minus, Front(psu, "Minus"), way > 0 ? r : l, way > 0 ? round(-3.2) : near(-2.9));
            List<V3> Arm(Prop b) => Through(b, "Post", "Tip", new V3(-1.0, 0.25, 0), new V3(-1.0, Axle - 0.5, 0), new V3(-0.62, Axle, 0));
            leads.Set(plus.Path, Arm(way > 0 ? Left : Right)); leads2.Set(Back(Arm(way > 0 ? Right : Left)), Back(minus.Path));
        }

        void Tell()
        {
            if (amps.Value == 0) Message = "With no current there is no force on the coil. It slows down and stops.";
            else if (Drive == 0) Message = "The force is too small to beat the friction. Use a larger current or stronger magnets.";
            else Message = way > 0 ? "The magnets push the left side of the coil down and the right side up." : "The magnets push the left side of the coil up and the right side down.";
        }

        /// <summary>The steady turning speed. A little force is needed to beat the friction.</summary>
        double Drive => Math.Max(0, 1.15 * (Force - 0.3)) * way;

        protected override void Tick(double dt)
        {
            turning = Ease(turning, Drive, amps.Value == 0 ? 0.9 : 1.4, dt); if (Drive == 0 && Math.Abs(turning) < 0.02) turning = 0;
            Angle += 360 * turning * Pace[pace.Index] * dt;
            screen.Text = amps.Value == 0 ? "OFF" : Fix(amps.Value, 1) + " A"; psu["Knob"].Turn = new V3(0, 0, 135 - 90 * amps.Value);
            bool live = amps.Value > 0 && Touching;
            // Current enters the side on the left when it is not reversed. F = IL × B then pushes that side down.
            int left = way, inA = AOnLeft ? left : -left;
            double size = live ? 0.4 + 0.65 * Force / 4.5 : 0;
            var push = Cross(new V3(0, 0, inA), new V3(1, 0, 0)) * size;
            Scene.Dots.Clear();
            double run = live ? amps.Value * 0.9 : 0;
            Pose(live ? inA : 0, push.Y, dt, run); Move(leads, run, dt); Move(leads2, run, dt);
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Energy in a motor", Marks = 1, Ask = "Which energy change takes place in a motor?",
                Options = new[] { "Mechanical energy to electrical energy", "Electrical energy to mechanical energy", "Heat to mechanical energy" }, Right = 1, Why = "The current transfers electrical energy, and the turning coil has mechanical energy."
            });
            Questions.Add(new Question
            {
                Concept = "Split-ring commutator", Marks = 2, Ask = "What is the job of the split ring in a DC motor?",
                Options = new[] { "It makes the current larger", "It reverses the current in the coil every half turn", "It keeps the current in the coil in one direction" }, Right = 1,
                Why = "Each side of the coil changes from left to right every half turn. The current in it must also reverse, so that the coil keeps turning the same way.",
                Slips = { new Slip { Option = 0, Code = "ring-amplifies", Help = "Look at the current on the power supply. Does the ring change it?" }, new Slip { Option = 2, Code = "ring-keeps-direction", Help = "Slow the picture down. Follow the yellow arrow on the white side of the coil for a whole turn." } }
            });
            Questions.Add(new Question
            {
                Concept = "Position of the coil", Marks = 2, Ask = "In which position is the turning effect on the coil zero?",
                Options = new[] { "When the plane of the coil is parallel to the field", "When the plane of the coil is at right angles to the field", "It is never zero" }, Right = 1,
                Why = "The coil is then upright. The forces act in the plane of the coil and can't turn it, and the brushes are at the gaps. The moving coil carries on through this position.",
                Slips = { new Slip { Option = 0, Code = "parallel-zero", Help = "There the forces are furthest from the axle. Is that a small or a large turning effect?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Left-hand rule", Marks = 2, Ask = "An electrician reverses the current and also swaps the poles of the magnets. What happens to the direction of rotation?",
                Options = new[] { "It reverses", "It stays the same", "The motor stops" }, Right = 1,
                Why = "Reversing the current reverses the force. Reversing the field reverses it again, so the force is back to its first direction.",
                Slips = { new Slip { Option = 0, Code = "one-reversal", Help = "Use your left hand. Turn both the first finger and the second finger round." }, new Slip { Option = 2, Code = "cancel-to-zero", Help = "Both the current and the field are still there, so there is still a force." } }
            });
        }
    }
}
