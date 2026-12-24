using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A hand-turned generator with slip rings or a split ring, and a graph of emf in step with the coil.</summary>
    public class Generator : SpinningCoil
    {
        const double Tesla = 0.1, FullScale = 2.5, Window = 4;
        double turned = 0;          // degrees since the coil stood upright, where the flux is greatest
        double speed, emf, time, page, needle; bool frozen;
        LabChoice rings; LabSlider hand;
        Prop crank, galvanometer; readonly Flow leads = new Flow(), leads2 = new Flow(); Lead a, b;
        // The graph sweeps like an oscilloscope: the last sweep stays in grey until the new one reaches it.
        List<(double t, double emf)> trace = new List<(double, double)>(), last = new List<(double, double)>();

        public override string Id => "ac-dc-generator";
        public override string Title => "AC and DC generators";
        public override string Aim => "See how a turning coil makes an emf, and how the rings decide whether the output is AC or DC.";
        public override string[] Method => new[]
        {
            "Turn the coil slowly with slip rings. The yellow arrows show the current. Watch the needle, the coil and the graph together.",
            "Freeze the picture when the coil is flat, and when it is upright. Compare the emf.",
            "Change to the split ring and compare the graph.",
            "Turn the coil faster and compare again."
        };
        public override string[] Safety => new[] { "Keep fingers, hair and sleeves away from the turning coil." };
        public override string Model => "This is a large demonstration generator. The field is the same everywhere between the poles, and the hand turns the coil at a steady speed. The yellow dots show conventional current.";
        public override string[] DataSheet => new[] { "emf = −N ΔΦ / Δt", "Φ = BA cos θ", "Right hand: first finger = field, thumb = motion, second finger = current" };

        bool Slips => rings.Index == 0;

        protected override void Build()
        {
            Scene.Look(-0.45, 1.25, -0.5, 11.8, 22, 24);
            AddMachine(0.75, 0.4); SetField(3); turned = 0; Angle = 90;
            crank = Scene.Add("Crank", 0.75, Axle, 2.42); crank.Tap = "freeze";
            galvanometer = Scene.Add("Galvanometer", -2.75, 0, -0.7); galvanometer.Turn = new V3(0, 8, 0);
            Scene.Display(galvanometer, "Label", 0.15, "FFFFFF").Text = "one mark = 0,25 V";
            a = new Lead { Shape = Scene.Shape(Black) }; b = new Lead { Shape = Scene.Shape(Red) };
            rings = Choice("rings", "Contacts on the axle", new[] { "Slip rings", "Split ring" }, () => { frozen = false; Connect(); trace.Clear(); last.Clear(); page = time; Message = Slips ? "Each end of the coil now has its own whole ring." : "Each end of the coil now has half of a split ring."; });
            hand = Slider("hand", "Turning speed", 0, 2, 0.25, 0.5, "turns per second", () => { if (frozen) frozen = false; Message = hand.Value == 0 ? "The coil is still." : "Watch the height and the spacing of the waves on the graph."; });
            hand.Format = v => Num(v) + " per second";
            var f = Button("freeze", "Freeze", () => { frozen = !frozen; Message = frozen ? $"The picture is frozen. The coil has turned {Num(Turned, 0)}°." : "The coil turns again."; }, true);
            f.Text = () => frozen ? "Carry on turning" : "Freeze the picture"; f.Enabled = () => hand.Value > 0;
            Read("emf", () => Fix(emf, 2) + " V");
            Read("Coil has turned", () => Num(Turned, 0) + "°");
            Names[0].Text = Names[1].Text = "Motion";
            Connect(); Ask();
            Message = "The white side of the coil helps you to follow it. The graph starts with the coil upright.";
        }

        double Turned => Math.Floor(turned % 360);

        void Connect()
        {
            SetSlipRings(Slips);
            Post plus = new Post(galvanometer.Anchor("Plus"), V3.Up, new V3(-0.5, -0.04, 0)), minus = new Post(galvanometer.Anchor("Minus"), V3.Up, new V3(0.5, -0.04, 0));
            Post l = BrushPost(Left), r = BrushPost(Right); double edge = Coil.At.X;
            Lay(a, l, minus, new V3(edge - 2.0, 0.195, l.At.Z), new V3(edge - 2.4, 0, l.At.Z));
            Lay(b, r, plus, new V3(edge + 1.95, 0.195, r.At.Z - 0.1), new V3(edge + 2.35, 0, r.At.Z - 0.2), new V3(edge + 2.35, 0, -2.4), new V3(edge + 1.6, 0, -2.75), new V3(-3.5, 0, -2.75), new V3(-3.9, 0, -1.9));
            // The current leaves the generator at the brush on the right when emf is positive, goes into the meter at + and returns to the left.
            List<V3> Arm(Prop p) => Through(p, "Post", "Tip", new V3(-1.0, 0.25, 0), new V3(-1.0, Axle - 0.5, 0), new V3(-0.62, Axle, 0));
            leads.Set(Back(Arm(Right)), b.Path); leads2.Set(Back(a.Path), Arm(Left));
        }

        protected override void Tick(double dt)
        {
            speed = frozen ? 0 : Ease(speed, hand.Value, 5, dt); if (hand.Value == 0 && speed < 0.01) speed = 0;
            double real = frozen ? 0 : dt;
            turned += 360 * speed * real; if (turned > 3600) turned -= 3600;
            Angle = 90 - turned;                    // the crank turns clockwise, seen from the front
            crank.Turn = new V3(0, 0, Angle % 360);
            double s = Math.Sin(turned * Math.PI / 180), top = Turns * Tesla * SideLength * Width * 2 * Math.PI * speed;
            // The coil's own emf changes sign every half turn. A split ring swaps the brushes at the same moment.
            double inside = top * s;
            if (!frozen) emf = Slips ? inside : Touching || speed == 0 ? Math.Abs(inside) : 0;
            if (real > 0 && speed > 0)
            {
                time += real; if (time - page > Window) { page += Window; last = trace; trace = new List<(double, double)>(); }
                if (trace.Count == 0 || time - page - trace[trace.Count - 1].t > 0.018) trace.Add((time - page, emf));
            }
            needle = Ease(needle, -60 * Math.Max(-1.03, Math.Min(1.03, emf / FullScale)), 30, dt);
            galvanometer["Needle"].Turn = new V3(0, 0, needle);

            // Side A moves with the coil. Right-hand rule: current ∝ v × B.
            double c = Math.Cos(Angle * Math.PI / 180), upA = frozen || speed > 0 ? c : 0;
            var current = Cross(new V3(0, upA, 0), new V3(1, 0, 0)).Z;
            double show = Math.Abs(emf) > 0.03 ? Math.Sign(current) : 0;
            Scene.Dots.Clear();
            Pose(show, frozen || speed > 0 ? 0.75 * c : 0, dt, frozen ? 0 : Math.Abs(emf) * 1.8);
            double run = frozen ? 0 : emf * 1.8; Move(leads, run, dt); Move(leads2, run, dt);
        }

        public override Graph Graph() => trace.Count < 2 ? null : new Graph
        {
            Title = "emf against time", X = "Time (s)", Y = "emf (V)", MinX = 0, MaxX = Window, MinY = -2.5, MaxY = 2.5,
            Series = { new Series { Colour = "94A3B8", Points = last.Where(p => p.t > time - page + 0.12).ToList(), Line = true }, new Series { Points = trace, Line = true }, new Series { Colour = "DC2626", Points = { trace[trace.Count - 1] } } }
        };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Energy in a generator", Marks = 1, Ask = "Which energy change takes place in a generator?",
                Options = new[] { "Mechanical energy to electrical energy", "Electrical energy to mechanical energy", "Chemical energy to electrical energy" }, Right = 0, Why = "Work is done to turn the coil, and the coil supplies electrical energy."
            });
            Questions.Add(new Question
            {
                Concept = "Greatest emf", Marks = 2, Ask = "When is the emf greatest?",
                Options = new[] { "When the plane of the coil is at right angles to the field, because the flux is greatest", "When the plane of the coil is parallel to the field, because the flux changes fastest", "The emf is the same in every position" }, Right = 1,
                Why = "emf depends on how fast the flux changes, not on how much flux there is. When the coil is flat, its sides cut straight across the field lines.",
                Slips = { new Slip { Option = 0, Code = "flux-not-change", Help = "Freeze the picture with the coil upright and read the emf." }, new Slip { Option = 2, Code = "constant-emf", Help = "Look at the shape of the graph." } }
            });
            Questions.Add(new Question
            {
                Concept = "Slip rings and split ring", Marks = 2, Ask = "How can an AC generator be changed into a DC generator?",
                Options = new[] { "Turn the coil in the opposite direction", "Use stronger magnets", "Replace the slip rings with a split-ring commutator" }, Right = 2,
                Why = "The split ring swaps the connections every half turn, so the current outside the coil always has the same direction.",
                Slips = { new Slip { Option = 0, Code = "direction-gives-dc", Help = "The emf would still change direction every half turn." }, new Slip { Option = 1, Code = "strength-gives-dc", Help = "That only changes the size of the emf." } }
            });
            Questions.Add(new Question
            {
                Concept = "Speed of rotation", Marks = 2, Ask = "An AC generator is turned twice as fast. How does its graph of emf against time change?",
                Options = new[] { "The peaks are twice as high, and there are as many waves each second as before", "The peaks have the same height, and there are twice as many waves each second", "The peaks are twice as high, and there are twice as many waves each second" }, Right = 2,
                Why = "Each turn takes half the time, so the frequency doubles. The flux also changes twice as fast, so the maximum emf doubles.",
                Slips = { new Slip { Option = 0, Code = "frequency-missed", Help = "Count the waves on the graph for two speeds." }, new Slip { Option = 1, Code = "amplitude-missed", Help = "Compare the height of the peaks for two speeds." } }
            });
        }
    }
}
