using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, safety with electricity: wire a three-pin plug, then see what the fuse, the circuit breaker and the earth wire do when
    /// something goes wrong. All nine Term 3 and 4 papers ask for the wires and their jobs (see docs/natural-sciences-grade-9-plan.md).
    /// </summary>
    public class Ns9SafePlug : Experiment, IGrade9
    {
        public static readonly string[] Jobs = { "Wire the plug", "A kettle with a fault", "Too many appliances" };
        static readonly string[] WireColour = { "7C3F1D", "2563EB", "22A34A" };      // live, neutral, earth
        LabChoice job; Ns9Steps steps; readonly List<Shape> plug = new List<Shape>(), home = new List<Shape>(); readonly Shape[] wires = new Shape[3]; Shape stripe, pins, spark, kettleWire, earthWire, lever, load; readonly Sign[] pinNames = new Sign[3]; Sign status, panel; Prop kettle, person; double t; int solved; readonly HashSet<int> seen = new HashSet<int>();

        public override string Id => "ns9-safe-plug";
        public override string Title => "The three-pin plug, and what keeps you safe";
        public override string Topic => "Safety with electricity";
        public override string Subject => "Energy";
        public override Kind Kind => Kind.Demonstration;
        public override string Aim => "Put each wire of a three-pin plug in its place, and explain how the earth wire, the fuse and the circuit breaker protect you.";
        public override string[] Method => new[] { "Wire the plug: choose the right pin for each colour.", "Then look at a kettle with a fault, step by step.", "Then connect too many appliances to one plug point, and see what happens.", "Ask an adult to check any real plug before you use it." };
        public override string Model => "You look into the open plug from the back, with the cover off. Many South African plugs have no fuse of their own: the circuit breaker in the distribution board does that job. The parts are drawn larger than in real life.";
        public override string[] Safety => new[] { "Never open a plug that is in the wall socket. Pull it out first, by the plug and not by the cable.", "Never touch a switch or an appliance with wet hands.", "If someone gets a shock, switch off the main switch first. Don't touch the person." };
        public Ns9Steps Steps => steps; public int Solved => solved;

        protected override void Build()
        {
            Scene.Room = "";
            // the open plug: body, three pins and a cable that comes in from below
            Shape S(List<Shape> into, string c, params (V3, V3)[] b) { var s = Scene.Shape(c).Boxes(b); into.Add(s); return s; }
            S(plug, "1F2937", Ns9Draw.Box(0, 2.6, 0.25, 4.0, 3.9, 0.3)); S(plug, "F8FAFC", Ns9Draw.Box(0, 2.6, 0.08, 3.6, 3.5, 0.1)); S(plug, "1F2937", Ns9Draw.Box(0, 0.35, 0.1, 0.75, 1.0, 0.5)); S(plug, "94A3B8", Ns9Draw.Box(0, 1.15, -0.1, 1.5, 0.28, 0.25));
            pins = S(plug, "D4A72C", Ns9Draw.Box(0, 3.75, -0.1, 0.75, 0.65, 0.35), Ns9Draw.Box(-1.1, 2.35, -0.1, 0.6, 0.55, 0.35), Ns9Draw.Box(1.1, 2.35, -0.1, 0.6, 0.55, 0.35));
            for (int i = 0; i < 3; i++) { wires[i] = Scene.Shape(WireColour[i]); plug.Add(wires[i]); pinNames[i] = Scene.Label("", 0, 0, 0, 0.24); } stripe = Scene.Shape("FDE047"); plug.Add(stripe);
            // the house: distribution board on the left, kettle on a counter
            S(home, "E9EEF1", Ns9Draw.Box(0, 2.6, 1.3, 20, 13, 0.1)); S(home, "C08A5B", Ns9Draw.Box(0.9, 0.95, 0.3, 5.4, 0.18, 1.6)); S(home, "F1F5F9", Ns9Draw.Box(0.9, 0.35, 0.4, 5.2, 1.05, 1.3)); S(home, "F8FAFC", Ns9Draw.Box(-3.3, 2.9, 1.1, 1.7, 2.1, 0.3)); S(home, "334155", Ns9Draw.Box(-3.3, 2.9, 0.92, 0.5, 0.95, 0.1)); S(home, "FFFFFF", Ns9Draw.Box(3.0, 2.45, 1.15, 0.9, 1.0, 0.1));
            lever = S(home, "DC2626", Ns9Draw.Box(0, 0, 0, 0.3, 0.28, 0.2)); kettleWire = Scene.Shape("7C3F1D"); earthWire = Scene.Shape("22A34A"); home.Add(kettleWire); home.Add(earthWire); load = Scene.Shape("475569"); home.Add(load);
            kettle = Scene.Add("ElectrodynamicsKettle", 0.6, 1.04, 0.3); kettle.Scale = 0.62; person = Scene.Add("Learner", -1.5, 0, -0.55); person.Scale = 1.75; spark = Scene.Shape("FDE047", 1, true).Ball(0.13); status = Scene.Label("", 0.5, 4.6, 0, 0.27); panel = Scene.Label("Circuit breaker", -3.3, 4.2, 0.8, 0.22);
            job = Choice("job", "What to do", Jobs, Open);
            steps = new Ns9Steps(this, Random) { End = () => { solved++; seen.Add(job.Index); return steps.Went; } };
            Button("next", "Next", () => { job.Index = (job.Index + 1) % 3; Open(); }, true).Visible = () => steps.Finished;
            Open(); Ask();
        }

        public static readonly string[] Places = { "The right pin: live (L)", "The left pin: neutral (N)", "The top pin: earth (E)" };
        void Open()
        {
            t = 0; string[] places = Places; string Other(int w, int p) => p == w ? "" : w == 0 ? "Brown is live. Remember: bRown goes to the Right." : w == 1 ? "Blue is neutral. Remember: bLue goes to the Left." : "Green and yellow is the earth wire. It goes to the largest pin.";
            Ns9Move Wire(int w, string ask, string line) => Ns9Steps.Ordered(ask, line, places, w, p => Other(w, p));
            steps.Begin(job.Index == 0 ? new[]
            {
                Wire(0, "Where does the brown wire go?", "brown is live. It brings the current in, at a high voltage"),
                Wire(1, "Where does the blue wire go?", "blue is neutral. It takes the current back and completes the circuit"),
                Wire(2, "Where does the green and yellow wire go?", "green and yellow is the earth wire, for safety. It goes to the largest pin, at the top"),
                Ns9Steps.Move("Why is the cable held tight by a grip at the bottom of the plug?", "the grip stops the wires from being pulled loose", "So that the wires can't be pulled loose", ("So that the current can't flow back", "The current must flow back, through the blue wire."), ("To keep the plug warm", "Think of somebody who pulls at the cable."))
            } : job.Index == 1 ? new[]
            {
                Ns9Steps.Move("Inside this kettle the live wire has come loose. It touches the metal outside. What is the danger?", "the metal outside is now live, and a person who touches it can get a shock", "The metal outside is live: a person who touches it gets a shock", ("The water boils too fast", "The fault is not in the water. What does a person touch?"), ("There is no danger, because the kettle still looks the same", "You can't see electricity. That makes this fault so dangerous.")),
                Ns9Steps.Move("The earth wire is joined to the metal outside. Where does the current go?", "the current goes through the earth wire to the ground, because that path has a very small resistance", "Through the earth wire to the ground, because it has a very small resistance", ("Through the person, because people conduct best", "A person has far more resistance than a thick copper wire."), ("Nowhere, because the kettle is broken", "The live wire touches the metal, and the metal is joined to the earth.")),
                Ns9Steps.Move("This current is very large. What happens next?", "the circuit breaker trips, or the fuse melts, and the current stops", "The circuit breaker trips, or the fuse melts, and the current stops", ("The lights in the house become brighter", "The large current goes to the ground, not to the lights."), ("The electricity meter switches off the town", "Something in your own house reacts first. Look at the board on the wall."))
            } : new[]
            {
                Ns9Steps.Move("A kettle, a heater, an iron and a toaster are all plugged into one plug point with adaptors. They are connected in parallel. What happens to the current in the cable of the plug point?", "every appliance adds its own current, so the total current becomes very large", "It becomes very large, because the currents add up", ("It stays the same, because they share one plug", "Each appliance is one more path. Think of bulbs in parallel."), ("It becomes smaller, because there is more resistance", "That happens in series. These appliances are in parallel.")),
                Ns9Steps.Move("What can a very large current do to a cable?", "the cable gets so hot that its plastic can melt and start a fire", "The cable gets so hot that it can start a fire", ("It makes the cable longer", "Think of the thin wire in a heater when a current goes through it."), ("It cleans the cable", "A large current gives off heat.")),
                Ns9Steps.Move("What does the circuit breaker do?", "the circuit breaker is a switch that opens by itself when the current is too large. You can close it again", "It opens by itself when the current is too large", ("It makes more electricity", "It is a switch. When does it open?"), ("It changes the extra current into light", "It stops the current.")),
                Ns9Steps.Move("How is a fuse different from a circuit breaker?", "a fuse is a thin wire that melts, so it must be replaced", "A fuse has a thin wire that melts, so you must put in a new one", ("A fuse works only at night", "Both of them work all the time. What happens inside a fuse?"), ("A fuse lets a large current through", "Both of them stop a current that is too large."))
            }, Jobs[job.Index] + ".");
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; int j = job.Index, d = steps.Done; t += dt; bool open = j == 0;
            Scene.Look(0, phone ? 2.75 : 2.55, 0, open ? phone ? 13 : 12.4 : phone ? 15 : 14, open ? 0 : 0, 4); foreach (var s in plug) s.Visible = open; foreach (var s in home) s.Visible = !open; kettle.Visible = !open; person.Visible = j == 1; panel.Visible = !open; status.Visible = !open;
            string[] n = { "L  live", "N  neutral", "E  earth" }; V3[] at = { new V3(1.1, 2.9, -0.4), new V3(-1.1, 2.9, -0.4), new V3(0, 4.3, -0.4) };
            for (int i = 0; i < 3; i++) { pinNames[i].Visible = open; pinNames[i].Text = i < d ? n[i] : "?"; pinNames[i].At = at[i]; }
            if (open && (drawn != Math.Min(d, 3)))
            {
                drawn = Math.Min(d, 3); V3 start(int i) => new V3(i == 0 ? 0.18 : i == 1 ? -0.18 : 0, 0.95, -0.12);
                for (int i = 0; i < 3; i++)
                {
                    bool on = i < d; V3 a = start(i); var p = !on ? new[] { a, a + new V3(i == 0 ? 0.35 : i == 1 ? -0.35 : 0, 0.55, -0.15), a + new V3(i == 0 ? 0.55 : i == 1 ? -0.55 : 0, 0.85, -0.35) } : i == 2 ? new[] { a, new V3(0, 1.7, -0.3), new V3(-0.25, 2.5, -0.3), new V3(0, 3.5, -0.2) } : new[] { a, new V3(i == 0 ? 0.45 : -0.45, 1.5, -0.3), new V3(i == 0 ? 1.05 : -1.05, 1.75, -0.3), new V3(i == 0 ? 1.1 : -1.1, 2.15, -0.2) };
                    var curve = Smooth(p); wires[i].Tube(curve, 0.085, 10); if (i == 2) stripe.Tube(curve.Select(q => q + new V3(0, 0, -0.06)).ToList(), 0.035, 6);
                }
            }
            bool fault = j == 1, tripped = j == 1 ? d >= 3 : d >= 3; lever.At = new V3(-3.3, tripped ? 2.68 : 3.12, 0.84); lever.Colour = tripped ? "DC2626" : "16A34A"; panel.Text = tripped ? "Tripped: off" : "Circuit breaker: on";
            if (!open && laid != j)
            {
                laid = j; kettleWire.Tube(Smooth(new[] { new V3(-2.5, 2.4, 1.15), new V3(-1, 2.2, 1.15), new V3(2.2, 2.1, 1.1), new V3(3.0, 2.3, 1.0), new V3(2.6, 1.3, 0.6), new V3(1.3, 1.15, 0.3) }), 0.05, 8); earthWire.Tube(Smooth(new[] { new V3(1.2, 1.2, 0.25), new V3(3.6, 1.35, 0.3), new V3(4.0, 0.6, 0.3), new V3(4.0, -0.5, 0.3) }), 0.05, 8);
                load.Boxes(new[] { Ns9Draw.Box(1.75, 1.35, 0.2, 0.75, 0.6, 0.5), Ns9Draw.Box(2.75, 1.4, 0.2, 0.9, 0.7, 0.35), Ns9Draw.Box(-0.95, 1.3, 0.2, 0.9, 0.5, 0.5) });
            }
            load.Visible = j == 2; earthWire.Visible = j == 1 && d >= 1; bool flows = !open && !tripped; spark.Visible = fault && !tripped; spark.At = new V3(1.35, 1.5, -0.1); spark.Scale = V3.One * (0.8 + 0.4 * Math.Abs(Math.Sin(t * 9)));
            kettleWire.Colour = j == 2 && !tripped ? Mix("7C3F1D", "FF5A1F", Math.Min(1, d * 0.5)) : "7C3F1D"; status.Text = tripped ? "The current has stopped" : fault ? "The live wire touches the metal" : "Four appliances on one plug point"; status.Colour = tripped ? "15803D" : "B91C1C";
            Scene.Dots.Clear(); if (flows) { Dots(Smooth(new[] { new V3(-2.5, 2.4, 1.05), new V3(-1, 2.2, 1.05), new V3(2.2, 2.1, 1.0), new V3(3.0, 2.3, 0.9), new V3(2.6, 1.3, 0.5), new V3(1.3, 1.15, 0.2) }), j == 2 ? 2.4 : 1.2); if (fault && d >= 2) Dots(Smooth(new[] { new V3(1.2, 1.2, 0.17), new V3(3.6, 1.35, 0.22), new V3(4.0, 0.6, 0.22), new V3(4.0, -0.5, 0.22) }), 3); }
        }
        int drawn = -1, laid = -1;
        void Dots(List<V3> p, double speed) { const double gap = 0.4; double into = t * speed % gap, before = 0; for (int i = 1; i < p.Count; i++) { double l = (p[i] - p[i - 1]).Length; while (into <= before + l) { Scene.Dots.Add(new Dot { At = V3.Lerp(p[i - 1], p[i], (into - before) / l), Size = 0.07, Alpha = 1, Colour = "FACC15", Bright = true }); into += gap; } before += l; } }
        /// <summary>A smooth line through the points.</summary>
        static List<V3> Smooth(V3[] p)
        {
            var o = new List<V3>(); for (int i = 0; i + 1 < p.Length; i++) { V3 a = p[Math.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Math.Min(p.Length - 1, i + 2)]; for (int k = 0; k < 8; k++) { double t = k / 8.0; o.Add((b * 2 + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * (t * t) + (b * 3 - a - c * 3 + d) * (t * t * t)) * 0.5); } } o.Add(p[p.Length - 1]); return o;
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("The three wires", 6, "Complete the table of the wires in a three-pin plug.", "Brown is live, blue is neutral, green and yellow is earth.", new[] { "Wire", "Colour", "Job" }, new[] { "Live | [0] | [1]", "Neutral | [2] | [3]", "Earth | [4] | [5]" },
                Ns9Ask.Gap("bRown goes to the Right.", "brown", "blue", "green and yellow"), Ns9Ask.Gap("This wire has the high voltage.", "brings the current to the appliance", "takes the current back", "carries the current to the ground if there is a fault"), Ns9Ask.Gap("bLue goes to the Left.", "blue", "brown", "green and yellow"), Ns9Ask.Gap("It completes the circuit.", "takes the current back", "brings the current to the appliance", "melts when the current is too large"), Ns9Ask.Gap("Think of grass and the ground.", "green and yellow", "brown", "blue"), Ns9Ask.Gap("It is there for safety.", "carries the current to the ground if there is a fault", "takes the current back", "makes the current larger")));
            Questions.Add(Ns9Ask.Pick("Why an earth wire", 2, "Why does a kettle with a metal outside need an earth wire?", "One mark for the cause, the easy path to the ground, and one for the effect, no shock.", "If the metal becomes live, the current goes to the ground through the earth wire and not through a person", ("The kettle needs it to boil the water", "needed", "A lamp with a plastic cover works with two wires only."), ("It makes the electricity cheaper", "cheaper", "No current goes through the earth wire when everything is right."), ("It warns you with a light", "light", "You see nothing of it. It gives the current a path.")));
            Questions.Add(Ns9Ask.Pick("Fuse", 1, "What happens in a fuse when the current is too large?", "The thin wire gets hot and melts. That leaves a gap, and the current stops.", "A thin wire melts and breaks the circuit", ("A thick wire lets the extra current through", "thick", "Then the current would stay large."), ("The fuse stores the extra current", "store", "Current can't be stored.")));
            Questions.Add(Ns9Ask.Pick("Illegal connections", 2, "People sometimes connect their home to a power line with their own wires. What is the largest danger for the neighbours?", "Loose or bare wires are live and have no circuit breaker. Somebody can touch them and die.", "Bare wires can give a deadly shock, because no circuit breaker stops the current", ("The neighbours must pay more", "money", "That can happen, but what is dangerous?"), ("The wires make a noise", "noise", "Think of a child who touches a wire that lies on the ground."), ("There is less electricity in the air", "air", "Electricity is in the wires, and there it is dangerous.")));
        }
    }
}
