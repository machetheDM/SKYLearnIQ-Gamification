using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Faraday's law: a bar magnet pushed into a coil. The needle follows the rate of change of flux linkage.</summary>
    public class Induction : ElectricityBase
    {
        const double CoilX = 0.5, Out = -2.6, Radius = 0.4, HalfMagnet = 0.7, HalfCoil = 0.5;     // units of 10 cm
        const double Slow = 5, FullScale = 1.0;                     // the picture runs 5 times slower than the real thing; volts at full scale
        const double Pole = 0.8e-4;                                 // Wb, the flux from one magnet's pole
        static readonly string[] Variable = { "Speed", "Number of turns", "Strength of magnet", "Pole" };

        double x = Out, target = Out, clock, runTime, emf, peak, needle;
        bool moving, done; string pole = "N"; double flip;
        List<(double t, double emf)> trace = new List<(double, double)>();
        (string way, string pole, double speed, int turns, int magnets) run;

        Prop cart, coil, galvanometer; Shape field, up, down; LabChoice change, turns, magnets, facing; LabSlider speed;
        readonly Flow lead1 = new Flow(), lead2 = new Flow();

        public override string Id => "electromagnetic-induction";
        public override string Title => "Make an emf with a magnet and a coil";
        public override string Topic => "Electrodynamics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out what changes the size and the direction of an induced emf.";
        public override string[] Method => new[]
        {
            "Push the magnet into the coil. Watch the galvanometer while it moves and after it stops.",
            "Pull the magnet out and compare.",
            "Choose one variable to change, and keep the others the same.",
            "Move the magnet and record the greatest emf. Repeat for at least three values.",
            "Do the same for another variable."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Choose one: speed, number of turns, strength of the magnet, or pole"), ("Dependent", "Greatest induced emf and its direction"),
            ("Controlled", "The other three, and the same coil and starting place")
        };
        public override string[] Safety => new[] { "Keep strong magnets away from phones, bank cards and pacemakers.", "Strong magnets can snap together and pinch your fingers." };
        public override string Model => "The motion is shown 5 times slower than in real life, so that you can follow the needle. The needle has no swing of its own. The cart moves at a steady speed, and the emf has a measuring error of up to 2%.";
        public override string[] DataSheet => new[] { "emf = −N ΔΦ / Δt", "Φ = BA cos θ", "1 V = 1 000 mV" };

        int Turns => 200 * (turns.Index + 1);
        int Magnets => magnets.Index + 1;

        protected override void Build()
        {
            Scene.Look(-0.3, 0.65, -0.1, 12, 4, 22);
            Scene.Add("MagnetTrack", CoilX - 0.9, 0, 0);
            coil = Scene.Add("InductionCoil", CoilX, 0, 0);
            cart = Scene.Add("MagnetCart", CoilX + x, 0, 0); cart.Tap = "move";
            galvanometer = Scene.Add("Galvanometer", 2.75, 0, 0.6);
            Scene.Display(galvanometer, "Label", 0.15, "FFFFFF").Text = "one mark = 100 mV";
            Prop g = galvanometer;
            var b = Wire(coil.Anchor("B"), new Post(g.Anchor("Plus"), V3.Up, new V3(-0.55, -0.04, 0)), Red, new V3(1.55, 0, -0.75));
            var a = Wire(new Post(g.Anchor("Minus"), V3.Up, new V3(0.55, -0.04, 0)), coil.Anchor("A"), Black, new V3(3.75, 0, -0.5), new V3(3.2, 0, -1.25), new V3(0.2, 0, -1.25));
            lead1.Set(b.Path); lead2.Set(a.Path);

            field = Scene.Shape("38BDF8", 0.55, true); field.Parent = cart; field.At = new V3(0, 0.85, 0);
            up = Around(1); down = Around(-1);

            var press = Button("move", "Move", Go, true); press.Enabled = () => !moving;
            press.Text = () => moving ? "The magnet is moving" : target == Out ? "Push the magnet in" : "Pull the magnet out";
            change = Choice("change", "Variable to change", Variable, () => { });
            speed = Slider("speed", "Speed of the magnet", 0.2, 1, 0.1, 0.6, "m·s⁻¹");
            turns = Choice("turns", "Turns on the coil", new[] { "200", "400", "600" }, Show); turns.Index = 1;
            magnets = Choice("magnets", "Bar magnets together", new[] { "One", "Two" }, Show);
            facing = Choice("facing", "Pole nearest the coil", new[] { "North", "South" }, () => { pole = facing.Index == 0 ? "N" : "S"; Show(); });
            LabControl[] each = { speed, turns, magnets, facing };
            for (int i = 0; i < 4; i++) { int n = i; each[i].Visible = () => change.Index == n; each[i].Enabled = () => !moving && (n == 0 || target == Out); }
            change.Enabled = () => !moving;

            Read("Galvanometer", () => Num(Math.Round(emf * 1000), 0) + " mV");
            Read("Greatest emf", () => trace.Count > 0 ? Num(peak * 1000, 0) + " mV" : "–");
            Table.Columns = new[] { new Column("Motion"), new Column("Pole"), new Column("Speed", "m·s⁻¹", 1), new Column("Turns", "", 0), new Column("Magnets", "", 0), new Column("Greatest emf", "mV", 0) };
            Table.Needed = 5; Table.MaxRows = 12;
            Message = "Push the magnet into the coil and watch the needle.";
            Show(); Ask();
        }

        void Show()
        {
            for (int i = 0; i < 3; i++) coil["Turns" + 200 * (i + 1)].Visible = turns.Index >= i;
            cart["Magnet2"].Visible = Magnets == 2;
            // Field lines leave the north end and curve round to the south end. There are twice as many for two magnets.
            var lines = new List<Shape>();
            foreach (double plane in Magnets == 1 ? new[] { 90.0, -90, 0, 180 } : new[] { 90.0, 45, 0, -45, -90, 180, 135, 225 })
                foreach (double start in new[] { 78.0, 118 })
                {
                    double c = Math.Cos(plane * Math.PI / 180), s = Math.Sin(plane * Math.PI / 180);
                    var path = Line(start).Select(p => new V3(p.x, p.y * s, p.y * c)).ToList();
                    lines.Add(new Shape().Tube(path, 0.011, 4));
                    int mid = path.Count / 2; var way = (path[mid + 1] - path[mid - 1]).Unit;
                    lines.Add(new Shape().Arrow(path[mid] - way * 0.09, path[mid] + way * 0.09, 0.022));
                }
            Join(field, lines.ToArray());
            done = false;
        }

        /// <summary>One field line of a bar magnet, starting near its north pole at an angle to the axis.</summary>
        static List<(double x, double y)> Line(double degrees)
        {
            const double q = 0.62; double a = degrees * Math.PI / 180, px = q + 0.12 * Math.Cos(a), py = 0.12 * Math.Sin(a);
            var o = new List<(double, double)> { (px, py) };
            for (int i = 0; i < 400; i++)
            {
                double r1 = Math.Pow((px - q) * (px - q) + py * py, 1.5), r2 = Math.Pow((px + q) * (px + q) + py * py, 1.5);
                double fx = (px - q) / r1 - (px + q) / r2, fy = py / r1 - py / r2, f = Math.Sqrt(fx * fx + fy * fy);
                px += fx / f * 0.03; py += fy / f * 0.03;
                if (i % 4 == 0) o.Add((px, py));
                if ((px + q) * (px + q) + py * py < 0.015) break;
            }
            return o;
        }

        /// <summary>An arrow round the front of the coil, to show the direction of the induced current.</summary>
        Shape Around(int way)
        {
            const double r = 0.66; var path = new List<V3>();
            V3 At(double deg) => new V3(CoilX, 0.85 + r * Math.Sin(deg * Math.PI / 180), -r * Math.Cos(deg * Math.PI / 180));
            for (int i = 0; i <= 10; i++) path.Add(At(way * (-48 + 8 * i)));
            var s = Scene.Shape(ChargeColour, 1, true);
            Join(s, new Shape().Tube(path, 0.035, 8), new Shape().Arrow(At(way * 28), At(way * 54), 0.036));
            s.Visible = false; return s;
        }

        void Go()
        {
            if (moving) return;
            target = target == Out ? 0 : Out; moving = true; done = false; runTime = 0; peak = 0; trace = new List<(double, double)>();
            run = (target == 0 ? "In" : "Out", pole, speed.Value, Turns, Magnets);
            Message = target == 0 ? "The magnet moves in." : "The magnet moves out.";
        }

        /// <summary>The flux through one turn, from two magnetic poles on the coil's axis, averaged over the length of the coil. In webers.</summary>
        double Flux(double at)
        {
            // The mean of u / √(u² + a²) over the coil has an exact form.
            double Mean(double u) => (Math.Sqrt((u + HalfCoil) * (u + HalfCoil) + Radius * Radius) - Math.Sqrt((u - HalfCoil) * (u - HalfCoil) + Radius * Radius)) / (2 * HalfCoil);
            return Pole * Magnets * (pole == "N" ? 1 : -1) * 0.5 * (Mean(at + HalfMagnet) - Mean(at - HalfMagnet));
        }

        protected override void Tick(double dt)
        {
            emf = 0; clock += dt;
            if (moving && dt > 0)
            {
                double real = dt / Slow, before = x, far = Math.Min(Math.Abs(x - Out), Math.Abs(x)), v = run.speed * 10 * Math.Min(1, 0.25 + far / 0.2);      // units per second, with a gentle start and stop
                x += Math.Sign(target - x) * Math.Min(v * real, Math.Abs(target - x));
                // Positive when the flux to the right through the coil increases. By Lenz's law the current then goes up the front of the coil and out at B.
                emf = run.turns * (Flux(x) - Flux(before)) / real;
                runTime += real; trace.Add((runTime, emf * 1000));
                if (Math.Abs(emf) > Math.Abs(peak)) peak = emf;
                if (Math.Abs(target - x) < 1e-9)
                {
                    moving = false; done = true; peak *= 1 + Wobble(0.02);
                    Message = "The magnet has stopped. Where is the needle now? Record the greatest emf.";
                }
            }
            cart.At = new V3(CoilX + x, 0, 0);
            flip = Ease(flip, pole == "N" ? 0 : 180, 7, dt == 0 ? 1 : dt);
            cart["Magnet"].Turn = cart["Magnet2"].Turn = field.Turn = new V3(0, flip, 0);
            needle = Ease(needle, Math.Max(-62, Math.Min(62, -60 * emf / FullScale)), 40, dt);
            galvanometer["Needle"].Turn = new V3(0, 0, needle);
            up.Visible = emf > 0.03; down.Visible = emf < -0.03;
            Scene.Dots.Clear(); Move(lead1, emf * 5, dt); Move(lead2, emf * 5, dt);
        }

        protected override Cell[] Measure()
        {
            if (moving) { Message = "Wait until the magnet stops."; return null; }
            if (!done) { Message = "Move the magnet first."; return null; }
            done = false;
            Message = change.Index == 0 ? "Recorded. Change the speed and move the magnet again." : "Recorded. Pull the magnet out, change one thing, and push it in again.";
            return new Cell[] { run.way, run.pole, run.speed, (double)run.turns, (double)run.magnets, Math.Round(peak * 1000) };
        }

        public override Graph Graph()
        {
            var rows = Table.Rows; var last = rows.LastOrDefault();
            bool Same(Cell[] q, int skip) => Enumerable.Range(2, 3).All(i => i == skip || q[i].Number == last[i].Number);
            int c = change.Index == 0 ? 2 : change.Index == 1 ? 3 : -1;
            if (c > 0 && last != null && !moving)
            {
                var p = rows.Where(q => Same(q, c)).Select(q => (q[c].Number, Math.Abs(q[5].Number))).ToList();
                if (p.Select(q => q.Item1).Distinct().Count() > 1)
                    return new Graph { Title = "Greatest emf against " + (c == 2 ? "speed" : "number of turns"), X = c == 2 ? "Speed (m·s⁻¹)" : "Number of turns", Y = "Greatest emf (mV)", MinX = 0, Series = { new Series { Points = p, Fit = true } } };
            }
            if (trace.Count < 2) return null;
            int step = Math.Max(1, trace.Count / 150);
            return new Graph { Title = "Induced emf against time", X = "Time (s)", Y = "emf (mV)", MinX = 0, MaxX = 2.7 / 10 / run.speed, Series = { new Series { Points = trace.Where((_, i) => i % step == 0 || i == trace.Count - 1).ToList(), Line = true } } };
        }

        void Ask()
        {
            int n = 100 * Random.Next(3, 7), flux = Random.Next(2, 7); double time = 0.05 * Random.Next(1, 5), change = flux * 1e-4;
            Questions.Add(new Question
            {
                Concept = "Flux must change", Marks = 1, Ask = "The magnet rests inside the coil. Why does the galvanometer show zero?",
                Options = new[] { "There is no magnetic flux through the coil", "The flux through the coil is not changing", "The emf is there, but the current is too small" }, Right = 1,
                Why = "The flux is large, but it is constant. An emf is induced only while the flux linkage changes."
            });
            Questions.Add(new Question
            {
                Concept = "Speed and emf", Marks = 2, Ask = "The magnet moves into the coil twice as fast. What happens to the greatest induced emf?",
                Options = new[] { "It stays the same, because the flux changes by the same amount", "It doubles, because the same change of flux takes half the time", "It becomes four times as large" }, Right = 1,
                Why = "emf = −NΔΦ/Δt. The change of flux is the same but the time is halved, so the emf doubles.",
                Slips = { new Slip { Option = 0, Code = "ignores-time", Help = "Faraday's law uses the rate of change. Look at your readings for different speeds." }, new Slip { Option = 2, Code = "squared", Help = "Look at the shape of the graph of emf against speed." } }
            });
            Questions.Add(new Question
            {
                Concept = "Faraday's law", Marks = 3, Unit = "V", Within = 0.02, Ask = $"The flux through each turn of a coil with {n} turns increases from 0 to {flux} × 10⁻⁴ Wb in {Num(time)} s. Calculate the size of the average induced emf.", Answer = () => n * change / time,
                Slips = { new Slip { Code = "forgot-turns", Value = () => change / time, Help = "That is the emf in one turn. The turns are in series." }, new Slip { Code = "multiplied-time", Value = () => n * change * time, Help = "Faraday's law divides by the time." } },
                Working = () => new[] { "emf = −N ΔΦ / Δt", $"= −({n})({flux} × 10⁻⁴) ÷ {Num(time)}", $"size = {Num(n * change / time, 3)} V" }
            });
            Questions.Add(new Question
            {
                Concept = "Direction of the induced current", Marks = 2, Ask = "You push a north pole into the coil. Which movement gives a current in the same direction?",
                Options = new[] { "Pulling the north pole out", "Pushing a south pole in", "Pulling a south pole out" }, Right = 2,
                Why = "Both the pole and the direction of motion are reversed, so the two changes cancel.",
                Slips = { new Slip { Option = 0, Code = "motion-ignored", Help = "Look at the needle when the magnet moves out." }, new Slip { Option = 1, Code = "pole-ignored", Help = "Test this with the other pole." } }
            });
            Questions.Add(new Question
            {
                Concept = "Lenz's law", Marks = 2, Ask = "A north pole moves towards the coil. Which pole does the near end of the coil become while the magnet moves?",
                Options = new[] { "North, so it pushes against the magnet", "South, so it pulls the magnet in", "Neither, because the coil is copper" }, Right = 0,
                Why = "The induced current opposes the change that causes it. You must do work to push the magnet in, and that energy becomes electrical energy.",
                Slips = { new Slip { Option = 1, Code = "helps-change", Help = "Then the magnet would speed up by itself and give free energy." }, new Slip { Option = 2, Code = "copper-not-magnetic", Help = "Copper is not magnetic, but a current in a coil makes a magnetic field." } }
            });
            Questions.Add(new Question
            {
                Concept = "Fair test", Marks = 2, Ask = "You want to find how the number of turns affects the emf. What must stay the same?",
                Options = new[] { "The speed and the strength of the magnet", "Only the greatest emf", "Nothing, because the galvanometer does not change" }, Right = 0,
                Why = "Speed and magnet strength also change the emf. Keep them constant, so that only the number of turns can cause a difference.",
                Slips = { new Slip { Option = 1, Code = "controlled-dependent", Help = "The emf is what you measure. It is the dependent variable." } }
            });
        }
    }
}
