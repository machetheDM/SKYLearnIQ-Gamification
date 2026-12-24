using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Two generators and two motors at work, which the learner opens. All four have the same core, so that the learner sees
    /// that a motor and a generator have the same parts. The axle lies along x, and the magnetic field points straight down.
    /// The coil's angle is 0 when it lies flat. It grows in the direction in which the top of the coil moves away from the viewer.
    /// </summary>
    public class MachinesAtWork : ElectricityBase
    {
        const double High = 2.3, Half = 0.92, Real = 50, Shown = 0.28;      // units of the axle and the coil; turns a second in the machine and in the picture
        const double Peak = 12, Lamp = 4;                                   // V, Ω
        const int Station = 0, Dynamo = 1, Drill = 2, Fan = 3;
        const int CoilPart = 0, Magnets = 1, Rings = 2, Brushes = 3;
        const string Volts = "1D4ED8", Amps = "C2410C";
        static readonly string[] Names = { "Power-station generator", "Old car's dynamo", "Cordless drill", "Cooling fan of a car" };
        static readonly V3 Field = new V3(0, -1, 0);

        Prop frame, cover, coil, shaft, split, slip, top, bottom, turbine, engine, drill, fan, battery; Bulb lamp;
        readonly Flow outside = new Flow(), inside = new Flow(); readonly Lead over = new Lead(), under = new Lead();
        Emitter steam, chips, air; Sign north, south, name, supply; AtpMotionScreen screen; Shape line; string lined = "";
        LabChoice machine, part, speed, zoom; LabButton open, take;
        bool opened, missing; double angle = 60, turning = 1, slide, beat; int wired = -1;

        public override string Id => "machines-at-work";
        public override string Title => "Generators and motors at work";
        public override string Topic => "Electrodynamics";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Open real machines, find the parts of generators and motors, and find out what each part does.";
        public override string[] Method => new[]
        {
            "Choose a machine and look at what it does. Ask yourself: what goes into the machine, and what comes out?",
            "Open the machine. Choose each part and read about it.",
            "Take the part out. What happens to the lamp, the drill or the fan? Put the part back.",
            "Look at the graph. Compare the potential difference and the current for each machine.",
            "Do this for all four machines. Which parts are the same, and which parts are different?"
        };
        public override string[] Safety => new[] { "Never open a machine that is connected to a supply. Take out the plug or the battery first.", "Keep hair, sleeves and fingers away from a machine that turns." };
        public override string Model => "Every machine here has one coil and permanent magnets, so that you can see how it works. Real machines have many coils on an iron core. In a power station and in the alternator of a modern car, an electromagnet turns inside coils that stand still, and diodes change the AC of the car's alternator to DC. Many motors, such as those in electric cars, have no brushes. The machines are not drawn to the same scale. They run in slow motion, and all the values are examples. A power station's generator really gives thousands of volts. The gears of the drill are not shown. " + DotsShow;
        public override string[] DataSheet => new[] { "I = V/R", $"Resistance of the lamp: {Num(Lamp)} Ω (taken as constant)", "Generators here: 50 turns per second at full speed", "Battery of the drill: 18 V", "Battery of the car: 12 V" };

        int What => machine.Index;
        bool Generator => What <= Dynamo;
        double Share => speed.Index == 0 ? 0.5 : 1;
        /// <summary>A generator without one of its parts gives nothing. In a motor without magnets there is still a current.</summary>
        bool Live => !missing || !Generator && part.Index == Magnets;
        double Volt(double turns) => What == Station ? (missing ? 0 : Peak * Share * Math.Sin(2 * Math.PI * turns)) : What == Dynamo ? (missing ? 0 : Peak * Share * Math.Abs(Math.Sin(2 * Math.PI * turns))) : (What == Drill ? 18 : 12) * Share;
        double Ampere(double turns) => Generator ? Volt(turns) / Lamp : Live ? (What == Drill ? 10 : 8) * Share : 0;

        protected override void Build()
        {
            Scene.Look(0, 3.75, 0, 16.4, 10, 7);
            frame = Scene.Add("AtpMotionCase", 0, High); cover = Scene.Add("AtpMotionCover", 0, High); cover.Tap = "open";
            shaft = Scene.Add("AtpMotionShaft", 0, High); coil = Scene.Add("AtpMotionCoil", 0, High); split = Scene.Add("AtpMotionSplit", 0, High); slip = Scene.Add("AtpMotionSlip", 0, High);
            top = Scene.Add("AtpMotionBrush", -1.9, High); bottom = Scene.Add("AtpMotionBrush", -1.9, High); bottom.Turn = new V3(180, 0, 0);
            turbine = Scene.Add("AtpMotionTurbine", 0, High); engine = Scene.Add("AtpMotionEngine", 0, High); drill = Scene.Add("AtpMotionDrill", 0, High); fan = Scene.Add("AtpMotionFan", 0, High);
            battery = Scene.Add("ElectrodynamicsBattery", -4.4, 0, 0); lamp = AddLamp(-4.4, 0); lamp.Prop.Scale = 1.7;
            over.Shape = Scene.Shape(Red); under.Shape = Scene.Shape(Black);
            north = Scene.Label("N", 0.95, High + 1.38, -1.15, 0.42, "FFFFFF"); south = Scene.Label("S", 0.95, High - 1.0, -1.3, 0.42, "FFFFFF"); north.Floats = south.Floats = false;
            name = Scene.Label("", 0.9, High + 2.12, -1.3, 0.3); line = Scene.Shape("F59E0B", 1, true); supply = Scene.Label("", -4.4, 1.85, -0.3, 0.32);
            steam = Scene.Emit(new Emitter { Colour = "FFFFFF", Size = 0.1, Grow = 0.3, Life = 1.1, Spread = 0.25, Wander = 0.35, Alpha = 0.45 });
            chips = Scene.Emit(new Emitter { Colour = "D9A25F", Size = 0.05, Life = 0.9, Spread = 0.08, Wander = 0.5, Gravity = 3.5 });
            air = Scene.Emit(new Emitter { Colour = "BAE6FD", Size = 0.07, Life = 0.9, Spread = 1.4, Wander = 0.1, Alpha = 0.55 });
            screen = new AtpMotionScreen(Scene, -0.7, 5.5, 4.65, 8.0, 0.9, Volts, Amps);

            machine = Choice("machine", "Machine", Names, () => { missing = false; turning = 1; wired = -1; Message = Work; });
            open = Button("open", "Open the machine", () => { opened = !opened; missing = false; if (opened) { zoom.Index = 1; Aim0(); Message = About; } else { zoom.Index = 0; Aim0(); Message = Work; } }, true); open.Text = () => opened ? "Close the machine" : "Open the machine";
            part = Choice("part", "Part", new[] { "Coil", "Magnets", "Rings", "Brushes" }, () => { missing = false; Message = About; }); part.Visible = () => opened;
            take = Button("take", "Take this part out", () => { missing = !missing; Message = missing ? Without : "The part is back. " + About; }); take.Text = () => missing ? "Put the part back" : "Take this part out"; take.Visible = () => opened;
            speed = Choice("speed", "Speed", new[] { "Half speed", "Full speed" }, () => Message = Generator ? "Compare the graph and the lamp at the two speeds." : "The controller of the motor changes the potential difference across it."); speed.Index = 1;
            zoom = Choice("zoom", "Look at", new[] { "Machine and graph", "The parts" }, Aim0);
            Read("p.d.", () => Num(Tidy(Volt(Turn)), 1) + " V"); Read("Current", () => (missing && !Generator && part.Index == Magnets ? "more than " : "") + Num(Tidy(Ampere(Turn)), 1) + " A");
            Message = Work; Ask();
        }
        static double Tidy(double v) => Math.Abs(v) < 0.05 ? 0 : v;
        void Aim0() { if (zoom.Index == 0) Scene.Look(0, 3.75, 0, 16.4, 10, 7); else Scene.Look(-1.5, 2.2, 0, 10.3, 16, 13); }
        double Turn => angle / 360;

        string Work => What == Station ? "Hot steam pushes the blades of the turbine. The turbine turns the axle of the machine, and the lamp shines." : What == Dynamo ? "The engine of the car turns the dynamo with a belt, and the lamp shines. Cars had dynamos until about the 1960s."
            : What == Drill ? "The battery is connected to the motor, and the drill makes a hole in the wood." : "The battery of the car is connected to the motor, and the fan blows air through the radiator.";
        string About => part.Index == CoilPart ? (Generator ? "The coil has many turns of copper wire. It turns, so the magnetic flux linkage changes and an emf is induced in it." : "The coil has many turns of copper wire. There is a current in it, so the magnetic field exerts forces on its two long sides. The forces turn it.")
            : part.Index == Magnets ? "The magnets make the magnetic field. It points from the north pole to the south pole, through the coil."
            : part.Index == Rings ? (What == Station ? "There are two whole slip rings. Each end of the coil is joined to its own ring, and the rings turn with the coil." : "This is one ring, cut into two halves: a split-ring commutator. Every half turn, the two halves change places at the brushes.")
            : "Two blocks of carbon. Springs press them against the rings. The rings turn, but the blocks stand still.";
        string Without => part.Index == CoilPart ? (Generator ? "The axle still turns, but there is no coil in which an emf can be induced. The lamp is off." : "The circuit is open and there is no coil for the magnetic field to push. The axle stops.")
            : part.Index == Magnets ? (Generator ? "The coil still turns, but there is no magnetic field. Its flux linkage stays zero, so no emf is induced." : "There is still a current in the coil, but there is no magnetic field to exert a force on it. The axle stops.")
            : part.Index == Rings ? "Now the ends of the coil touch nothing. Follow the circuit: where is it open?" : "Now there is a gap between the rings and the wires. What happens to the current?";

        protected override void Tick(double dt)
        {
            Scene.Dots.Clear();
            bool turns = Generator || !missing; turning = Ease(turning, turns ? 1 : 0, 3, dt); if (turning < 0.004) turning = 0;
            // The generator turns this way because of its engine. For the motor, the force on the side at the top must agree with it.
            angle = (angle + 360 * Shown * Share * turning * dt) % 720;
            var spin = new V3(angle % 360, 0, 0); coil.Turn = shaft.Turn = split.Turn = slip.Turn = spin;
            slide = Ease(slide, opened ? 1 : 0, 3.5, dt); cover.At = new V3(0, High - 4.5 * slide * slide, -7 * slide); cover.Visible = slide < 0.94;

            bool isDrill = What == Drill, whole = What == Station; int gone = missing ? part.Index : -1;
            string shell = new[] { "7C8DA3", "4B5563", "0F766E", "374151" }[What]; frame["Shell"].Colour = cover["Shell"].Colour = shell; frame["Feet"].Visible = !isDrill;
            turbine.Visible = What == Station; engine.Visible = What == Dynamo; drill.Visible = isDrill; fan.Visible = What == Fan; lamp.Prop.Visible = Generator; battery.Visible = What == Fan;
            coil.Visible = gone != CoilPart; frame["North"].Visible = frame["South"].Visible = gone != Magnets; slip.Visible = whole && gone != Rings; split.Visible = !whole && gone != Rings; top.Visible = bottom.Visible = gone != Brushes;
            north.Visible = south.Visible = opened && slide > 0.6 && gone != Magnets;
            turbine["Wheel"].Turn = spin; engine["Small"].Turn = spin; engine["Large"].Turn = new V3(angle * 0.55 / 1.05, 0, 0); drill["Chuck"].Turn = spin; fan["Blades"].Turn = spin;
            top.At = new V3(whole ? -1.72 : -1.9, High, 0); bottom.At = new V3(whole ? -2.16 : -1.9, High, 0);

            // The part that the learner looks at is brighter than the others.
            double glow = opened && !missing ? 0.3 + 0.2 * Math.Sin((beat += dt) * 4) : 0; int at = part.Index;
            coil["Coil"].Glow = at == CoilPart ? glow : 0; frame["North"].Glow = frame["South"].Glow = at == Magnets ? glow : 0; slip["Rings"].Glow = split["Rings"].Glow = at == Rings ? glow : 0; top["Carbon"].Colour = bottom["Carbon"].Colour = at == Brushes && glow > 0 ? Mix("2E3238", "F59E0B", glow * 1.6) : "2E3238";
            name.Visible = opened && slide > 0.8; name.Text = (missing ? "No " : "") + (at == CoilPart ? "coil" : at == Magnets ? "magnets" : at == Rings ? (whole ? "slip rings" : "split ring") : "brushes"); if (!missing) name.Text = char.ToUpper(name.Text[0]) + name.Text.Substring(1);
            // A line from the name to the part.
            line.Visible = name.Visible && !missing; string to = at + (whole ? "s" : "");
            if (lined != to)
            {
                lined = to; double x = at >= Rings ? -0.55 : 0.35; name.At = new V3(x, name.At.Y, name.At.Z); V3 from = new V3(x, High + 1.95, -2.1), end = at == CoilPart ? new V3(1.1, High + 0.1, -0.14) : at == Magnets ? new V3(0.2, High + 1.45, -1.15) : at == Rings ? new V3(whole ? -1.66 : -1.75, High + 0.28, -0.38) : new V3(-1.62, High + 0.62, -0.25);
                var way = (end - from).Unit; Join(line, new Shape().Tube(new[] { from, end - way * 0.2 }, 0.022, 6), new Shape().Arrow(end - way * 0.45, end, 0.045));
            }

            Wires();
            double v = Volt(Turn), i = Ampere(Turn); if (!Live) i = 0;
            lamp.Prop["Filament"].Glow = 0; Shine(lamp, Generator ? Math.Pow(Math.Abs(v) / Peak, 1.4) : 0);
            supply.Visible = !Generator; supply.Text = isDrill ? "18 V battery" : "12 V battery"; supply.At = isDrill ? new V3(1.5, -0.35, -1.0) : new V3(-4.4, 1.95, -0.3); if (isDrill) supply.Visible = false;
            Charge(i, dt);

            steam.At = turbine.Anchor("Jet"); steam.Speed = new V3(2.6, -0.1, 0); steam.Rate = What == Station ? 26 * Share : 0;
            chips.At = drill.Anchor("Hole"); chips.Speed = new V3(-0.7, 0.8, -0.5); chips.Rate = isDrill ? 22 * Share * turning : 0;
            air.At = fan.Anchor("Air"); air.Speed = new V3(3, 0, 0); air.Rate = What == Fan ? 36 * Share * turning : 0;
            screen.Show(zoom.Index == 0, What == Drill ? 18 : 12, Generator ? 3 : What == Drill ? 10 : 8, whole, t => Volt(t * Real / 1000 * Share), t => Ampere(t * Real / 1000 * Share), Turn / Real / Share * 1000 % 40);
        }

        /// <summary>The two wires, from the brushes to the lamp or the battery.</summary>
        void Wires()
        {
            if (wired == What) return; wired = What;
            V3 a = top.Anchor("Post"), b = bottom.Anchor("Post"); const double up = 3.78;
            if (What == Drill)
            {
                V3 p = drill.Anchor("Plus"), q = drill.Anchor("Minus");
                Path(over, a, new V3(a.X, up, 0), new V3(-3.1, up, 0), new V3(-3.1, up, -0.2), new V3(-3.1, 0.42, -0.2), new V3(p.X, 0.42, p.Z), p); Path(under, b, new V3(b.X, 0.88, 0), new V3(-2.95, 0.88, 0), new V3(-2.95, q.Y, q.Z), q);
            }
            else
            {
                V3 p = Generator ? lamp.Prop.Anchor("A") : battery.Anchor("Plus"), q = Generator ? lamp.Prop.Anchor("B") : battery.Anchor("Minus");
                Path(over, a, new V3(a.X, up, 0), new V3(p.X, up, p.Z), p);
                if (Generator) Path(under, b, new V3(b.X, 0.88, 0), new V3(q.X, 0.88, q.Z), q); else Path(under, b, new V3(b.X, 0.88, 0), new V3(-3.25, 0.88, 0), new V3(-3.25, 1.55, 0), new V3(q.X, 1.55, q.Z), q);
            }
        }
        static void Path(Lead lead, params V3[] points) { lead.Path = Bend(points, 0.2); lead.Shape.Tube(lead.Path, 0.04, 7); }

        /// <summary>Moves the dots. A positive current runs out of the machine at the top brush for a generator, and into it for a motor.</summary>
        void Charge(double i, double dt)
        {
            if (!Live || i == 0 && !Generator) return;
            // What the current does in the side of the coil that is white (A): the induced emf or the battery decides.
            double s = Math.Sin(angle * Math.PI / 180); V3 a = coil.Place(new V3(0, 0, -Half)) - coil.At, along = new V3(1, 0, 0);
            var velocity = new V3(0, -a.Z, a.Y);                                                                    // the top moves away from the viewer
            double inA = Generator ? Math.Sign(Cross(velocity, Field).X) * Math.Abs(i) : Math.Sign(s) * Math.Abs(i);
            double pace = 1.0 / (Generator ? 3 : 8);
            if (opened || slide > 0.3)
            {
                inside.Set(new[] { new V3(-1.55, 0, -0.17), new V3(-1.24, 0, -0.17), new V3(-1.12, 0, -0.14), new V3(-1.12, 0, -Half), new V3(1.12, 0, -Half), new V3(1.12, 0, Half), new V3(-1.12, 0, Half), new V3(-1.12, 0, 0.14), new V3(-1.24, 0, 0.17), new V3(-1.55, 0, 0.17) }.Select(coil.Place).ToList());
                if (coil.Visible) Move(inside, inA * pace * 1.3, dt, 0.45, 0.075);
            }
            var load = What == Drill ? new List<V3>() : Generator ? ThroughLamp(lamp.Prop) : new List<V3>();
            if (Generator) outside.Set(over.Path, load, Back(under.Path)); else outside.Set(Back(over.Path), Array.Empty<V3>());
            Move(outside, i * pace * 1.3, dt, 0.45, 0.075);
            if (!Generator) { back.Set(under.Path); Move(back, i * pace * 1.3, dt, 0.45, 0.075); }
        }
        readonly Flow back = new Flow();

        public override Graph Graph()
        {
            var g = new Graph { Title = Generator ? "Potential difference and current for the lamp" : "Potential difference and current for the motor", X = "Time (ms)", Y = "p.d. (V) and current (A)", MinX = 0 };
            List<(double, double)> P(Func<double, double> f) => Enumerable.Range(0, 81).Select(k => (k * 0.5, f(k * 0.5 * Real / 1000 * Share))).ToList();
            g.Series.Add(new Series { Line = true, Name = "Potential difference (V)", Colour = Volts, Points = P(Volt) }); g.Series.Add(new Series { Line = true, Name = "Current (A)", Colour = Amps, Points = P(Ampere) });
            return g;
        }

        Action See(int which, bool inside, int look, string say, bool gone = false) => () =>
        { machine.Index = which; opened = inside; part.Index = look; missing = gone; turning = 1; wired = -1; speed.Index = 1; zoom.Index = inside ? 1 : 0; Aim0(); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Energy conversion", Marks = 3, Ask = "Choose EVERY machine that converts mechanical energy to electrical energy.",
                Options = new[] { "The generator in a power station", "The dynamo of an old car", "The alternator of a modern car", "The motor of a cordless drill", "The motor of a washing machine" }, Rights = new[] { 0, 1, 2 },
                Why = "Generators convert mechanical energy to electrical energy. An alternator is an AC generator, and a dynamo is a DC generator. Motors convert electrical energy to mechanical energy.",
                Slips = { new Slip { Option = 3, Code = "motor-for-generator", Help = "What goes into a drill: the energy of a battery, or something that turns it?" }, new Slip { Option = 4, Code = "motor-for-generator", Help = "A washing machine gets electrical energy from the plug. What does its motor give?" } },
                Show = See(Station, false, CoilPart, "Follow the energy. What turns the axle, and what does the lamp get? Then look at the drill.")
            });
            Questions.Add(new Question
            {
                Concept = "Function of the brushes", Marks = 2, Ask = "What is the function of the carbon brushes in a generator or a motor?",
                Options = new[] { "They keep contact between the turning rings and the wires that stand still, so that there can be a current", "They clean the dust from the rings", "They make the magnetic field stronger", "They slow the coil down so that it doesn't turn too fast" },
                Why = "The brushes connect the turning coil to the outer circuit. Without them the wires would twist and break.",
                Slips =
                {
                    new Slip { Option = 1, Code = "name-brush", Help = "They are called brushes, but look at what they are joined to." }, new Slip { Option = 2, Code = "brush-for-magnet", Help = "The brushes are made of carbon. Which part makes the field?" },
                    new Slip { Option = 3, Code = "brush-as-brake", Help = "Take the brushes out. Does the axle of a generator turn faster, or does something else change?" }
                },
                Show = See(Station, true, Brushes, "The brushes are out. Compare the lamp and the current now, and when you put them back.", true)
            });
            Questions.Add(new Question
            {
                Concept = "Rings of a DC generator", Marks = 2, Ask = "A generator must give a current in ONE direction only in the outer circuit. How must its coil be connected to the brushes?",
                Options = new[] { "With a split-ring commutator", "With two slip rings", "With one whole ring that both ends of the coil touch", "With two wires and no rings" },
                Why = "Every half turn, the current in the coil changes direction. At that moment the halves of the split ring change brushes, so the current in the outer circuit keeps its direction.",
                Slips =
                {
                    new Slip { Option = 1, Code = "slip-for-split", Help = "Look at the graph of the machine with slip rings. Does its current keep one direction?" }, new Slip { Option = 2, Code = "short-circuit", Help = "One whole ring would join the two ends of the coil to each other." },
                    new Slip { Option = 3, Code = "no-rings", Help = "What would happen to the wires while the coil turns?" }
                },
                Show = See(Dynamo, false, Rings, "Look at the graph of the dynamo and open it. Then do the same for the power-station generator.")
            });
            Questions.Add(new Question
            {
                Concept = "Graphs of an AC circuit", Marks = 2, Ask = "An AC generator is connected to a resistor. Compare the graph of current against time with the graph of potential difference against time.",
                Options = new[] { "They are in step: both are zero at the same moments and have their maximum at the same moments", "The current is a maximum when the potential difference is zero", "The current stays constant while the potential difference changes", "The potential difference changes direction, but the current is always positive" },
                Why = "I = V/R at every moment, and R is constant. So the current follows the potential difference exactly.",
                Slips =
                {
                    new Slip { Option = 1, Code = "out-of-step", Help = "Use I = V/R. How large is the current when V is zero?" }, new Slip { Option = 2, Code = "constant-current", Help = "Use I = V/R. R stays the same, but V changes." },
                    new Slip { Option = 3, Code = "one-direction", Help = "Watch the dots in the wires of the power-station generator. Do they always move the same way?" }
                },
                Show = See(Station, false, CoilPart, "Watch the two dots on the graph. When does each one cross the time axis?")
            });
            Questions.Add(new Question
            {
                Concept = "Uses of generators and motors", Marks = 3, Ask = "Choose EVERY correct use.",
                Options = new[] { "An AC generator makes the electricity in a power station", "A DC generator charged the battery of an old car", "A motor turns the wheels of an electric car", "An AC generator turns the blades of a fan", "A motor makes the electricity for the lights of a bicycle" }, Rights = new[] { 0, 1, 2 },
                Why = "A generator is used where something turns and we need electricity. A motor is used where we have electricity and something must turn: fans, drills, pumps, washing machines and electric cars.",
                Slips = { new Slip { Option = 3, Code = "generator-for-motor", Help = "The fan needs electrical energy to turn. Which machine does that?" }, new Slip { Option = 4, Code = "motor-for-generator", Help = "The wheel of the bicycle turns, and the lights need electrical energy. Which machine does that?" } },
                Show = See(Fan, false, CoilPart, "What does this machine get, and what does it give? Look at all four machines in the same way.")
            });
        }
    }

    /// <summary>A small graph on a board: potential difference and current against time, for 40 ms.</summary>
    class AtpMotionScreen
    {
        readonly double x0, x1, y0, y1, z; readonly Shape board, axes, volts, amps, dotV, dotA; readonly Sign[] signs; readonly Sign max, low; string shown = "";
        public AtpMotionScreen(Scene scene, double x0, double x1, double y0, double y1, double z, string colourV, string colourA)
        {
            this.x0 = x0 + 0.85; this.x1 = x1 - 0.4; this.y0 = y0 + 0.75; this.y1 = y1 - 0.65; this.z = z;
            board = scene.Shape("FFFFFF", 1, true).Panel(x1 - x0, y1 - y0); board.At = new V3((x0 + x1) / 2, (y0 + y1) / 2, z + 0.1);
            axes = scene.Shape("475569", 1, true); volts = scene.Shape(colourV, 1, true); amps = scene.Shape(colourA, 1, true); dotV = scene.Shape(colourV, 1, true).Ball(0.12, 12); dotA = scene.Shape(colourA, 1, true).Ball(0.12, 12);
            Sign S(string text, double x, double y, string colour, double size = 0.32) { var s = scene.Label(text, x, y, z - 0.1, size, colour); s.Floats = false; return s; }
            max = S("", x0 + 0.42, 0, colourV); low = S("", x0 + 0.42, 0, colourA);
            signs = new[] { S("p.d. (V)", x0 + 1.9, y1 - 0.3, colourV), S("Current (A)", x0 + 4.1, y1 - 0.3, colourA), S("0", this.x0, y0 + 0.5, "334155", 0.28), S("20", (this.x0 + this.x1) / 2, y0 + 0.5, "334155", 0.28), S("40", this.x1, y0 + 0.5, "334155", 0.28), S("Time (ms)", (this.x0 + this.x1) / 2 + 1.4, y0 + 0.24, "334155", 0.3) };
        }
        public void Show(bool on, double most, double current, bool both, Func<double, double> v, Func<double, double> a, double now)
        {
            foreach (var s in new[] { board, axes, volts, amps, dotV, dotA }) s.Visible = on; foreach (var s in signs) s.Visible = on; max.Visible = low.Visible = on; if (!on) return;
            double bottom = both ? -most : 0; V3 At(double t, double q) => new V3(x0 + (x1 - x0) * t / 40, y0 + (y1 - y0) * (q - bottom * 1.08) / (most * 1.08 - bottom * 1.08), z);
            dotV.At = At(now, v(now)) + new V3(0, 0, -0.1); dotA.At = At(now, a(now)) + new V3(0, 0, -0.1);
            string key = $"{most}|{current}|{both}|{v(3):0.00}|{v(7):0.00}|{a(3):0.00}"; if (key == shown) return; shown = key;
            max.Text = Num(most); max.At = new V3(max.At.X, At(0, most).Y, max.At.Z); low.Text = Num(current); low.At = new V3(low.At.X, At(0, current).Y, low.At.Z);
            axes.Lines(new[] { (At(0, bottom * 1.05), At(0, most * 1.05)), (At(0, 0), At(41, 0)), (At(0, most), At(0, most) - new V3(0.12, 0, 0)), (At(0, current), At(0, current) - new V3(0.12, 0, 0)), (At(20, 0) - new V3(0, 0.08, 0), At(20, 0) + new V3(0, 0.08, 0)), (At(40, 0) - new V3(0, 0.08, 0), At(40, 0) + new V3(0, 0.08, 0)) }, 0.022);
            void Curve(Shape s, Func<double, double> f, double near) => s.Lines(Enumerable.Range(0, 80).Select(i => (At(i * 0.5, f(i * 0.5)) + new V3(0, 0, near), At((i + 1) * 0.5, f((i + 1) * 0.5)) + new V3(0, 0, near))), 0.045);
            Curve(volts, v, -0.02); Curve(amps, a, -0.05);
        }
    }
}
