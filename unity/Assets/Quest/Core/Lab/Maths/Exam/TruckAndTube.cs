using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.CalculusExamParts;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Two orders for a farm co-op. A truck drives d km at a steady v km/h: its fuel costs v²/n rand for each hour, and the driver earns w rand an hour, so the trip costs
    /// C(v) = (d/n)v + dw/v, which is lowest where v = √(nw). Then a rectangular sheet with a perimeter of p cm is rolled into a tube: one side, x, goes around, and the other side,
    /// p/2 − x, is the height. Its volume is V(x) = (p/2·x² − x³)/(4π), which is largest where x = p/3. The scene shows the graph of the cost, or the sheet that rolls up.
    /// </summary>
    public class TruckAndTube : MathsProblem
    {
        const string InkC = "7C3AED", InkV = "1D4ED8", Here = "DC2626", Metal = "9DB4C8", Seam = "334155", InkX = "B45309", InkH = "047857"; const double Wide = 6.4, High = 4.2, Foot = 0.75;
        int d, n, w, best, p;                                                                                // the trip: d km, fuel v²/n rand an hour, the driver w rand an hour. The sheet: perimeter p cm
        double Cost(double v) => (double)d * v / n + (double)d * w / v; double Least => 2.0 * d * w / best; int Half => p / 2; double Side => p / 3.0;
        double V(double x) => x * x * (Half - x) / (4 * Math.PI); double Radius(double x) => x / (2 * Math.PI);
        string TextC => $"{new Fraction(d, n)}v + {d * w}/v"; string TextV => $"({Half}x^2 - x^3)/(4pi)";

        LabChoice job; LabSlider v, x; Plane pc; Curve cc; Outline tc; Spot sc; Shape sheet, seam, truck, cab; Sign nameX, nameH; bool rolled = true; double roll = 1; string key = "";
        Question time, proof, speed, lowest, radius, volume, side, largest;

        public override string Id => "exam-calculus-truck-and-tube";
        public override string Title => "A truck trip and a rolled tube";
        public override string Topic => MathsTopic.Calculus;
        public override string Aim => "Write a cost in terms of a speed, and a volume in terms of one side of a sheet. Then use the derivative to find the lowest cost and the largest volume.";
        public override string[] Problem => new[]
        {
            "A farm co-op near Tzaneen in Limpopo has two jobs this week.",
            $"JOB 1: A truck takes mangoes {d} km to a market. It drives at a steady speed of `v` km/h. For each hour of the trip, the fuel costs `v^2/{n}` rand and the driver earns R{w}.",
            $"JOB 2: A worker rolls a rectangular sheet of metal into a tube for a water filter. The perimeter of the sheet is {p} cm. The side of `x` cm goes around the tube, so the edges just meet, and the other side is the height `h` of the tube."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 10", "NSC November 2021 P1, question 11", "NSC November 2020 P1, question 9" };
        public override string Model => "The truck keeps one speed for the whole trip, and the cost of fuel for an hour depends only on that speed. The metal of the tube has no thickness, and the edges just meet.";
        public override string[] DataSheet => new[] { "time `=` distance `/` speed", "Circle: circumference `2pi r`. Cylinder: `V = pi r^2 h`" };

        static readonly (int n, int w, int v)[] Trips = { (32, 200, 80), (40, 160, 80), (50, 128, 80), (36, 225, 90), (45, 180, 90), (25, 324, 90), (40, 250, 100), (50, 200, 100), (60, 240, 120) };

        void Choose()
        {
            (n, w, best) = Trips[Random.Next(Trips.Length)];
            var far = Enumerable.Range(1, 40).Select(k => k * n).Where(t => t >= 300 && t <= 800 && t % 10 == 0).ToArray(); d = far[Random.Next(far.Length)];
            p = new[] { 60, 72, 84, 90, 96, 108, 120 }[Random.Next(7)];
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "CalculusFarm"; sheet = Scene.Shape(Metal); seam = Scene.Shape(Seam, 1, true); truck = Scene.Shape("F59E0B"); cab = Scene.Shape("1D4ED8");
            nameX = Scene.Label("`x`", 0, 0, 0, 0.2, InkX); nameH = Scene.Label("`h`", 0, 0, 0, 0.2, InkH); nameX.Pixels = nameH.Pixels = 16;
            double end = 2.2 * best, top = 2.2 * Least; pc = new Plane(Scene, 0, end, 0, top, Wide / end, High / top, new V3(-1.4, Foot, 0)) { NameX = "`v`", NameY = "`C`", TextY = _ => "" };
            cc = pc.Curve(InkC, u => u > 0.15 * best ? Cost(u) : double.NaN); cc.Pixels = 4; tc = pc.Line(Here); sc = pc.Spot(Here, 0, 0);

            job = Choice("job", "Which job?", new[] { "The truck", "The tube" }, () => Message = job.Index == 0 ? "Change the speed. A fast trip is short, but every hour uses more fuel." : "Change the side that goes around. The perimeter of the sheet stays the same.");
            v = Slider("v", "Speed of the truck, `v`", Math.Round(0.4 * best), 2 * best, 1, Math.Round(0.5 * best), "km/h"); v.Visible = () => job.Index == 0;
            x = Slider("x", "Side that goes around, `x`", 2, Half - 2, 1, Math.Round(0.25 * p), "cm"); x.Visible = () => job.Index == 1;
            Button("roll", "", () => rolled = !rolled, true).Text = () => rolled ? "Lay the sheet flat" : "Roll the sheet"; Ask();
            Formula = () => job.Index == 0 ? proof.Closed ? $"`C(v) = {TextC}`" : $"time `= {d}/v`" : volume.Closed ? $"`V(x) = {TextV}`" : "`V = pi r^2 h`";
            Read("Time of the trip", () => job.Index == 1 ? "–" : time.Closed ? $"{Text.Num(d / v.Value, 2)} h" : "?"); Read("Cost of the trip", () => job.Index == 1 ? "–" : speed.Closed ? "R" + Text.Num(Math.Round(Cost(v.Value), 2)) : "?");
            Read("Volume of the tube", () => job.Index == 0 ? "–" : side.Closed ? $"{Text.Num(V(x.Value), 1)} cm³" : "?");
            Message = "Change the speed of the truck. The graph shows the cost of the whole trip.";
        }

        protected override void Pose(double dt)
        {
            bool first = job.Index == 0; pc.Frame(first); cc.Visible = tc.Visible = sc.Visible = truck.Visible = cab.Visible = first; sheet.Visible = seam.Visible = nameX.Visible = nameH.Visible = !first;
            if (first)
            {
                double at = v.Value, y = Cost(at), m = (double)d / n - (double)d * w / (at * at); sc.To(at, y); double reach = 1.3 / Math.Sqrt(pc.UnitX * pc.UnitX + m * m * pc.UnitY * pc.UnitY); tc.To((at - reach, y - m * reach), (at + reach, y + m * reach));
                // A small truck stands below the graph, at the speed on the axis.
                var foot = pc.At(at, 0); truck.Boxes(new[] { (foot + new V3(-0.5, -0.62, -0.3), foot + new V3(0.2, -0.22, 0.3)) }); cab.Boxes(new[] { (foot + new V3(0.2, -0.62, -0.3), foot + new V3(0.5, -0.32, 0.3)) });
                Scene.Fit(-2.2, Wide - 1.2, 0.1, Foot + High, 64, 62, 14); return;
            }
            roll = dt == 0 ? rolled ? 1 : 0 : Ease(roll, rolled ? 1 : 0, 4, dt); if (roll > 0.997) roll = 1; if (roll < 0.003) roll = 0;
            double scale = 1.6 / Side, around = x.Value * scale, h = (Half - x.Value) * scale, bend = roll * 2 * Math.PI / around; string now = $"{x.Value} {roll:0.000}";
            V3 P(double s, double up) => bend < 1e-6 ? new V3(s, up, 0) : new V3(Math.Sin(s * bend) / bend, up, (1 - Math.Cos(s * bend)) / bend);
            if (now != key)
            {
                key = now; sheet.Sheet(48, 2, (a, b) => P((a - 0.5) * around, b * h));
                var lines = new List<IList<V3>> { Enumerable.Range(0, 49).Select(i => P((i / 48.0 - 0.5) * around, 0)).ToList(), Enumerable.Range(0, 49).Select(i => P((i / 48.0 - 0.5) * around, h)).ToList(), new[] { P(-around / 2, 0), P(-around / 2, h) }, new[] { P(around / 2, 0), P(around / 2, h) } };
                seam.Tubes(lines, 0.02, 6);
            }
            nameX.At = P(0, 0) + new V3(0, -0.1, 0); nameH.At = P(around / 2, h / 2) + new V3(0.15, 0, 0);
            double wide = roll > 0.5 ? around / Math.PI : around; Scene.Look(0, h / 2, 0.3 * roll * wide, 1.3 * Math.Max(h, wide) / Math.Tan(16 * Math.PI / 180) / 2 + 2, 24, 18);
        }

        Action Look(int which, double at, string say, bool flat = false) => () => { job.Index = which; if (which == 0) v.Value = Math.Round(Math.Max(v.Min, Math.Min(v.Max, at))); else x.Value = Math.Round(Math.Max(x.Min, Math.Min(x.Max, at))); rolled = !flat; Message = say; };

        void Ask()
        {
            string[] truckUses = { "job", "v" }, tubeUses = { "job", "x", "roll" }; string dn = $"{new Fraction(d, n)}";
            Questions.Add(time = new Question
            {
                Number = "1.1.1", Concept = "A time in terms of a speed", Marks = 1, Level = 1, Uses = truckUses, Ask = "Write down the time, in hours, that the trip takes, in terms of `v`.", Reply = Reply.Expression($"{d}/v"),
                Slips = { new Slip { Code = "upside-down", Typed = () => $"v/{d}", Help = "A faster truck needs LESS time. Time = distance ÷ speed." }, new Slip { Code = "times", Typed = () => $"{d}v", Help = "Time = distance ÷ speed, not distance × speed." } },
                Working = () => new[] { $"time `= {d}/v` hours" },
                Show = Look(0, 0.5 * best, "Move the speed. The reading shows how long the trip takes once you have answered.")
            });
            Questions.Add(proof = new Question
            {
                Number = "1.1.2", Concept = "A cost in terms of a speed", Marks = 3, Level = 3, Uses = truckUses, Ask = $"Show that the total cost of the trip, in rand, is `C(v) = {TextC}`. Tap the lines in the right order. Two of them do not belong.",
                Steps = new Steps
                {
                    Lines = new[] { $"Cost for one hour: `v^2/{n} + {w}`", $"Time of the trip: `{d}/v` hours", $"`C(v) = {d}/v * (v^2/{n} + {w})`", $"`C(v) = {TextC}`" },
                    Extra = new[] { $"`C(v) = {d}v * (v^2/{n} + {w})`", $"Cost for one hour: `v^2/{n} * {w}`" }, Rank = new[] { 0, 0, 2, 3 }
                },
                Why = "The cost for one hour times the number of hours gives the cost of the whole trip.",
                Working = () => new[] { $"For one hour: fuel `v^2/{n}` and the driver {w}, so `v^2/{n} + {w}` rand.", $"The trip takes `{d}/v` hours.", $"`C(v) = {d}/v (v^2/{n} + {w}) = {TextC}`" },
                Show = Look(0, 0.6 * best, "The cost of the trip = (cost for one hour) × (number of hours). Which of these two depends on `v`?")
            });
            Questions.Add(speed = new Question
            {
                Number = "1.1.3", Concept = "The speed for the lowest cost", Marks = 4, Level = 3, Unit = "km/h", Uses = truckUses, Ask = "Calculate the speed at which the trip costs the least.", Reply = Reply.Exact(best),
                Slips =
                {
                    new Slip { Code = "square-of-speed", Typed = () => $"{best * best}", Help = "That is `v^2`. One step is left." }, new Slip { Code = "negative-speed", Typed = () => $"-{best}", Help = "A speed here can't be negative." },
                    new Slip { Code = "cost-for-one-hour", Typed = () => "0", Help = "That gives the lowest cost for ONE hour. Use the cost of the whole trip, `C(v)`." }
                },
                Working = () => new[] { $"`C(v) = {dn}v + {d * w}v^(-1)`, so `C'(v) = {dn} - {d * w}/v^2`", $"`{dn} - {d * w}/v^2 = 0`, so `v^2 = {best * best}`", $"`v = {best}` km/h, because a speed is positive." },
                Show = Look(0, 0.5 * best, "Slow trips take long, and the driver earns more. Fast trips use more fuel. How steep is the graph where the cost is lowest?"),
                Prove = Look(0, best, "Here the tangent to the graph of `C` is level. Every other speed costs more.")
            });
            Questions.Add(lowest = new Question
            {
                Number = "1.1.4", Concept = "The lowest cost", Marks = 2, Level = 2, Unit = "R", Uses = truckUses, Ask = "Calculate the lowest cost of the trip.", Reply = Reply.Rounded(Least, 2),
                Follow = () => speed.Missed && speed.TypedValue > 0 ? Reply.Rounded(Cost(speed.TypedValue), 2) : null,
                Slips = { new Slip { Code = "cost-for-one-hour", Typed = () => Fixed((double)best * best / n + w, 2), Help = "That is the cost for ONE hour. How many hours does the trip take?" } },
                Working = () => new[] { $"`C({best}) = {dn}({best}) + {d * w}/{best} = R{Fixed(Least, 2)}`" },
                Show = Look(0, 0.7 * best, "Put your speed into `C(v)`."), Prove = Look(0, best, "The reading shows the cost at this speed.")
            });
            Questions.Add(radius = new Question
            {
                Number = "1.2.1", Concept = "A radius from a circumference", Marks = 1, Level = 2, Uses = tubeUses, Ask = "Write the radius `r` of the tube in terms of `x`.", Reply = Reply.Expression("r = x/(2pi)"),
                Slips = { new Slip { Code = "diameter", Typed = () => "x/pi", Help = "`x` goes AROUND the tube: it is the circumference `2pi r`, and not the diameter." }, new Slip { Code = "area", Typed = () => "sqrt(x/pi)", Help = "`x` is a length around the tube, not an area." } },
                Working = () => new[] { "`2pi r = x`", "`r = x/(2pi)`" },
                Show = Look(1, 0.3 * p, "Roll the sheet. The side `x` becomes the circle at the bottom of the tube. Which formula gives the length of a circle?")
            });
            Questions.Add(volume = new Question
            {
                Number = "1.2.2", Concept = "A volume in terms of one variable", Marks = 3, Level = 3, Uses = tubeUses, Ask = $"Show that the volume of the tube, in cm³, is `V(x) = {TextV}`. Tap the lines in the right order. Two of them do not belong.",
                Steps = new Steps
                {
                    Lines = new[] { $"`x + h = {Half}`, so `h = {Half} - x`", $"`V = pi r^2 h = pi (x/(2pi))^2 ({Half} - x)`", $"`V = x^2/(4pi) ({Half} - x)`", $"`V(x) = {TextV}`" },
                    Extra = new[] { $"`2x + h = {p}`, so `h = {p} - 2x`", "`V = 2pi r h`" }, Rank = new[] { 0, 1, 2, 3 }
                },
                Why = "Half of the perimeter is one long side and one short side. Then `h` and `r` are both in terms of `x`.",
                Working = () => new[] { $"`2x + 2h = {p}`, so `h = {Half} - x`", "`r = x/(2pi)`", $"`V = pi (x^2/(4pi^2))({Half} - x) = {TextV}`" },
                Show = Look(1, 0.3 * p, $"Lay the sheet flat. Its four sides together are {p} cm long. Two of them are `x`, and two are `h`.", true)
            });
            Questions.Add(side = new Question
            {
                Number = "1.2.3", Concept = "The value of x for the largest volume", Marks = 3, Level = 2, Unit = "cm", Uses = tubeUses, Ask = "Calculate the value of `x` for which the volume of the tube is as large as possible.", Reply = Reply.Exact(p / 3),
                Slips =
                {
                    new Slip { Code = "volume-is-zero", Typed = () => $"{Half}", Help = "Then `h = 0`, and the tube holds nothing. Which equation gives the largest volume?" },
                    new Slip { Code = "derivative-of-square", Typed = () => $"{p / 6}", Help = $"What is the derivative of `{Half}x^2`?" }, new Slip { Code = "zero-root", Typed = () => "0", Help = "`x = 0` also makes `V'(x) = 0`, but then there is no tube." }
                },
                Working = () => new[] { $"`V'(x) = ({p}x - 3x^2)/(4pi)`", $"`x({p} - 3x) = 0`", $"`x = 0` (no tube) or `x = {p / 3}` cm" },
                Show = Look(1, 0.2 * p, "A narrow tube is tall, and a wide tube is short. Move `x` and watch the volume."), Prove = Look(1, p / 3.0, "This tube holds the most. A little narrower or wider holds less.")
            });
            Questions.Add(largest = new Question
            {
                Number = "1.2.4", Concept = "The largest volume", Marks = 2, Level = 2, Unit = "cm³", Uses = tubeUses, Ask = "Calculate the largest volume of the tube. Round your answer to ONE decimal place.", Reply = Reply.Rounded(V(Side), 1),
                Follow = () => side.Missed && side.TypedValue > 0 && side.TypedValue < Half ? Reply.Rounded(V(side.TypedValue), 1) : null,
                Slips = { new Slip { Code = "forgot-four-pi", Typed = () => Fixed(V(Side) * 4 * Math.PI, 1), Help = "Divide by `4pi` too." } },
                Working = () => new[] { $"`V({p / 3}) = ({Half}({p / 3})^2 - ({p / 3})^3)/(4pi) = {Fixed(V(Side), 1)}` cm³" },
                Show = Look(1, 0.25 * p, "Put your `x` into `V(x)`."), Prove = Look(1, p / 3.0, "The reading shows the volume of this tube.")
            });
        }
    }
}
