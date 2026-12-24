using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.MechanicsShapes;

namespace Quest.Lab
{
    /// <summary>
    /// Newton's cradle with five equal balls. Each ball is a pendulum; every contact is a collision between two neighbours
    /// that conserves momentum. Angles are in radians and positive to the right.
    /// </summary>
    public class NewtonsCradle : Experiment
    {
        const int N = 5;
        const double Mass = 0.26, L = 0.20, G = 9.8;        // kg, m, m·s⁻². A steel ball of radius 2 cm is about 0,26 kg.
        static readonly string[] Kinds = { "Perfectly elastic", "Real steel balls", "Putty on the balls" };
        static readonly string[] Short = { "Elastic", "Steel", "Putty" };      // for the narrow table on a phone
        static readonly string[] Colours = { "2563EB", "059669", "DB2777" };

        readonly double[] a = new double[N], w = new double[N];
        readonly List<(double, double)>[] traces = { null, null, null };
        double clock, sample, flash, flashX, height;
        double pBefore, pAfter, eBefore, eAfter;
        int swungOut, pulled, used;
        readonly Dictionary<Cell[], double> drops = new Dictionary<Cell[], double>();      // m, for each row
        bool swinging, struck, recorded;

        readonly Prop[] balls = new Prop[N];
        LabChoice kind, speed;
        LabSlider count, angle;
        Sign note;
        Question fall;

        public override string Id => "newtons-cradle";
        public override string Title => "Newton's cradle: how many balls swing out?";
        public override string Topic => "Momentum and impulse";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out why the same number of balls swing out as swing in, using momentum and kinetic energy.";
        public override string[] Method => new[]
        {
            "Choose how many balls to pull back, and how far.",
            "Let go, and count the balls that swing out on the other side.",
            "Record the total momentum (Σp) and total kinetic energy (ΣE<sub>k</sub>) just before and just after the first hit.",
            "Try other numbers of balls, then real steel balls and balls with putty."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Number of balls pulled back, and the kind of ball"), ("Dependent", "Number of balls that swing out, and the total kinetic energy after the hit"),
            ("Controlled", "Equal masses of 0,26 kg, equal threads of 20 cm")
        };
        public override string[] Safety => new[] { "Keep fingers out from between the balls. Steel balls can pinch.", "Don't let the balls swing at glass or faces." };
        public override string Model => "Balls hit their neighbours one after another. Perfectly elastic balls lose no energy at all, which no real ball can do. Sound and air resistance are not shown.";
        public override string[] DataSheet => new[] { "p = mv", "E<sub>k</sub> = ½mv²", "E<sub>p</sub> = mgh", "g = 9,8 m·s⁻²", "Mass of each ball: 0,26 kg" };

        double Restitution => kind.Index == 0 ? 1 : kind.Index == 1 ? 0.975 : 0;

        protected override void Build()
        {
            Scene.Look(0, 1.6, 0, 7.4, 12, 9);
            Scene.Add("CradleFrame");
            for (int i = 0; i < N; i++) { balls[i] = Scene.Add("CradleBall", -0.8 + 0.4 * i, 2.75, 0); balls[i].Tap = "go"; }
            note = Scene.Label("", 0, -0.18, -1.7, 0.16);

            var go = Button("go", "Let go", Go, true); go.Text = () => swinging ? "Stop the balls" : "Let go";
            kind = Choice("kind", "Kind of ball", Kinds, () => Message = kind.Index == 0 ? "These balls lose no energy when they hit." : kind.Index == 1 ? "Real steel balls lose a little energy in each hit." : "Soft putty between the balls makes them stick together.");
            count = Slider("count", "Balls to pull back", 1, 4, 1, 1);
            angle = Slider("angle", "Angle to pull back", 10, 40, 5, 30); angle.Format = v => Num(v) + "°";
            foreach (var c in new LabControl[] { kind, count, angle }) c.Visible = () => !swinging;
            speed = Choice("speed", "Time", new[] { "Slow motion", "Real time" });
            Read("Drop height", () => Fix(100 * L * (1 - Math.Cos(angle.Value * Math.PI / 180)), 1) + " cm");
            Read("Balls that swung out", () => struck ? swungOut.ToString() : "–");
            Read("Kinetic energy now", () => Fix(Kinetic(), 3) + " J");

            Table.Columns = new[] { new Column("Balls"), new Column("In", "", 0), new Column("Out", "", 0), new Column("Σp before", "kg·m·s⁻¹", 3), new Column("Σp after", "kg·m·s⁻¹", 3), new Column("ΣE<sub>k</sub> before", "J", 3), new Column("ΣE<sub>k</sub> after", "J", 3) };
            Table.Needed = 3; Table.MaxRows = 10;
            Message = "Pull back one ball and let go. Before you look: how many will swing out?";
            Ask();
        }

        void Go()
        {
            if (swinging) { swinging = false; Array.Clear(w, 0, N); Message = "Change something and let go again."; return; }
            swinging = true; struck = recorded = false; clock = sample = 0; swungOut = 0; pulled = (int)count.Value; used = kind.Index;
            double t = angle.Value * Math.PI / 180;
            height = L * (1 - Math.Cos(t));
            for (int i = 0; i < N; i++) { a[i] = i < pulled ? -t : 0; w[i] = 0; }
            traces[used] = new List<(double, double)> { (0, Energy()) };
            Message = "Watch the first hit.";
        }

        double Kinetic() => w.Sum(x => 0.5 * Mass * x * x * L * L);
        double Energy() => Kinetic() + a.Sum(x => Mass * G * L * (1 - Math.Cos(x)));
        double Momentum() => w.Sum(x => Mass * x * L);

        void Advance(double dt)
        {
            for (int i = 0; i < N; i++) { w[i] -= G / L * Math.Sin(a[i]) * dt; a[i] += w[i] * dt; }
            double p = Momentum(), e = Kinetic(); bool hit = false;
            for (int pass = 0; pass < 80; pass++)
            {
                bool any = false;
                for (int i = 0; i + 1 < N; i++)
                {
                    if (a[i] < a[i + 1] - 1e-6) continue;
                    if (a[i] > a[i + 1]) { double mid = (a[i] + a[i + 1]) / 2; if (Math.Abs(mid) < 0.004) mid = 0; a[i] = a[i + 1] = mid; }
                    double into = w[i] - w[i + 1];
                    if (into <= 1e-7) continue;
                    double u = (w[i] + w[i + 1]) / 2, back = into / 2 * (used > 0 && into < 0.05 ? 0 : Restitution);
                    w[i] = u - back; w[i + 1] = u + back; any = true;
                    if (into > 0.5) { hit = true; flash = 1; flashX = -0.6 + 0.4 * i; }
                }
                if (!any) break;
            }
            // Putty holds the balls together once they have all met.
            if (used == 2 && struck) { double ma = a.Average(), mw = w.Average(); for (int i = 0; i < N; i++) { a[i] = ma; w[i] = mw; } }
            if (!hit || struck) return;
            struck = true;
            pBefore = p * (1 + Wobble(0.006)); eBefore = e * (1 + Wobble(0.006)); pAfter = Momentum() * (1 + Wobble(0.006)); eAfter = Kinetic() * (1 + Wobble(0.006));
            double fast = p / (Mass * L * pulled);
            swungOut = w.Count(x => x > fast * 0.4);
            if (used == 2) swungOut = w.Count(x => x > 0.01);
            Message = used == 2 ? "All the balls moved off together, more slowly. Record the result." : $"{pulled} in, {swungOut} out. Record the result.";
        }

        protected override void Tick(double dt)
        {
            if (swinging)
            {
                double pace = speed.Index == 0 ? 0.2 : 1, left = dt * pace;
                int n = Math.Max(1, (int)Math.Ceiling(left / 0.0005));
                for (int i = 0; i < n; i++) Advance(left / n);
                clock += left; sample += left;
                if (sample >= 0.05 && clock <= 8) { sample = 0; traces[used].Add((clock, Energy())); }
            }
            else
            {
                double t = -angle.Value * Math.PI / 180;
                for (int i = 0; i < N; i++) a[i] = Ease(a[i], i < count.Value ? t : 0, 8, dt);
                for (int i = 0; i + 1 < N; i++) if (a[i] > a[i + 1]) a[i] = a[i + 1];
            }
            for (int i = 0; i < N; i++) { balls[i].Turn = new V3(0, 0, a[i] * 180 / Math.PI); balls[i]["Putty"].Visible = (swinging ? used : kind.Index) == 2 && i < N - 1; }
            flash = Math.Max(0, flash - dt * 5);
            Scene.Dots.Clear();
            if (flash > 0) Scene.Dots.Add(new Dot { At = new V3(flashX, 0.75, -0.2), Size = 0.02 + 0.06 * flash, Alpha = flash, Colour = "FFF3B0", Bright = true });
            note.Text = swinging ? (speed.Index == 0 ? "Slow motion: time runs 5 times slower" : "Real time") : ""; note.Visible = swinging;
            Reask();
        }

        protected override Cell[] Measure()
        {
            if (!struck) { Message = swinging ? "Wait for the balls to hit." : "Let go of the balls first."; return null; }
            if (recorded) { Message = "This run is already in the table. Stop the balls and change something."; return null; }
            recorded = true;
            Message = Table.Rows.Count >= 2 ? "Recorded. Compare the columns before and after." : "Recorded. Stop the balls, change something and let go again.";
            var row = new Cell[] { Short[used], pulled, swungOut, pBefore, pAfter, eBefore, eAfter };
            drops[row] = height;
            return row;
        }

        public override Graph Graph()
        {
            if (traces.All(t => t == null)) return null;
            var g = new Graph { Title = "Total mechanical energy of the balls", X = "Time (s)", Y = "Energy (J)", MinX = 0, MinY = 0, MaxX = 8 };
            for (int i = 0; i < 3; i++) if (traces[i] != null) g.Series.Add(new Series { Name = Kinds[i], Colour = Colours[i], Line = true, Points = traces[i] });
            return g;
        }

        // The learner's first row, or a 30° pull when the table is empty.
        double Drop => Table.Rows.Count > 0 ? drops[Table.Rows[0]] : 0.0268;
        double Speed => Math.Sqrt(2 * G * Drop);
        void Reask() => fall.Ask = $"In {(Table.Rows.Count > 0 ? "your first row" : "one run")}, each ball dropped through a height of {Num(100 * Drop, 1)} cm. Calculate the speed of each ball just before the hit.";

        void Ask()
        {
            const double v = 0.8;
            Questions.Add(new Question
            {
                Concept = "Elastic collision", Marks = 1, Ask = "What is conserved in an elastic collision?",
                Options = new[] { "Only total momentum", "Only total kinetic energy", "Total momentum and total kinetic energy" }, Right = 2,
                Why = "In an elastic collision in an isolated system, both the total linear momentum and the total kinetic energy are conserved.",
                Slips = { new Slip { Option = 0, Code = "elastic-definition", Help = "That is true for every collision in an isolated system. An elastic one has something extra." }, new Slip { Option = 1, Code = "elastic-definition", Help = "Momentum is conserved in every collision in an isolated system." } }
            });
            Questions.Add(fall = new Question
            {
                Concept = "Conservation of mechanical energy", Marks = 3, Unit = "m·s⁻¹", Within = 0.03, Answer = () => Speed,
                Slips =
                {
                    new Slip { Code = "cm-not-m", Value = () => Speed * 10, Help = "Change the height to metres." },
                    new Slip { Code = "no-square-root", Value = () => Speed * Speed, Help = "You have v². Take the square root." },
                    new Slip { Code = "forgot-two", Value = () => Speed / Math.Sqrt(2), Help = "Look again at ½mv² = mgh. What happens to the ½?" }
                },
                Working = () => new[] { "½mv² = mgh", $"v = √(2 × 9,8 × {Num(Drop, 4)})", $"= {Num(Speed)} m·s⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "Kinetic energy test", Marks = 3, Unit = "J", Within = 0.03,
                Ask = "Two balls, each 0,26 kg, hit at 0,8 m·s⁻¹. A learner says one ball could leave at 1,6 m·s⁻¹, because momentum is then conserved. Calculate the kinetic energy of that one ball.",
                Answer = () => 0.5 * Mass * 4 * v * v,
                Slips =
                {
                    new Slip { Code = "energy-before", Value = () => Mass * v * v, Help = "That is the kinetic energy of the two balls before the hit. Now find it for one ball at 1,6 m·s⁻¹." },
                    new Slip { Code = "forgot-half", Value = () => Mass * 4 * v * v, Help = "Don't forget the ½ in E<sub>k</sub> = ½mv²." },
                    new Slip { Code = "speed-not-squared", Value = () => 0.5 * Mass * 2 * v, Help = "The speed must be squared." }
                },
                Working = () => new[] { "E<sub>k</sub> = ½mv²", "= ½(0,26)(1,6)²", $"= {Num(0.5 * Mass * 4 * v * v, 3)} J", $"Before the hit: 2 × ½(0,26)(0,8)² = {Num(Mass * v * v, 3)} J" }
            });
            Questions.Add(new Question
            {
                Concept = "Why two in gives two out", Marks = 2, Ask = "So why does one ball never leave at twice the speed when two balls swing in?",
                Options = new[] { "Momentum would not be conserved", "Kinetic energy would have to double, and nothing supplies it", "One ball is too light to move that fast" }, Right = 1,
                Why = "One ball at twice the speed has the same momentum but twice the kinetic energy. Only two balls at the same speed keep both the same.",
                Slips = { new Slip { Option = 0, Code = "momentum-check", Help = "Check it: 2 × m × v and m × 2v. Are they different?" }, new Slip { Option = 2, Code = "mass-limit", Help = "A light ball can move fast. Compare energies instead." } }
            });
            Questions.Add(new Question
            {
                Concept = "Middle ball", Marks = 1, Ask = "You pull back three of the five balls. What does the middle ball do at the hit?",
                Options = new[] { "It stops, because it is hit from both sides", "It keeps moving and swings out with the other two", "It bounces back to the left" }, Right = 1,
                Why = "Three balls must swing out. The middle ball is the third one, so it swings in and then swings out.",
                Slips = { new Slip { Option = 0, Code = "count-balls", Help = "How many balls must leave when three arrive?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Inelastic collision", Marks = 2, Ask = "With putty, all five balls move off together. Which statement about the hit is correct?",
                Options = new[] { "Momentum and kinetic energy are both conserved", "Momentum is lost, but kinetic energy is conserved", "Momentum is conserved, but some kinetic energy is lost" }, Right = 2,
                Why = "The hit is inelastic. Momentum is still conserved, but some kinetic energy changes to heat as the putty changes shape.",
                Slips = { new Slip { Option = 0, Code = "energy-for-momentum", Help = "Compare the kinetic energy before and after in a run with putty." }, new Slip { Option = 1, Code = "momentum-lost", Help = "Compare the momentum before and after in a run with putty." } }
            });
        }
    }
}
