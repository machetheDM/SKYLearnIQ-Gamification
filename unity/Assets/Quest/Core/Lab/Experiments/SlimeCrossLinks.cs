using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>Slime from PVA glue and borax. More borax means more cross-links between the chains, so the slime gets stiffer.</summary>
    public class SlimeCrossLinks : OrganicExperiment
    {
        const string Green = "69BE5A";
        const double DropHeight = 40;       // cm

        double borax, clock, stir, test, flowed, stretched, bounced, shownLinks;
        int testing;                        // 0 none, 1 flow, 2 stretch, 3 bounce
        bool mixed, recorded; readonly bool[] done = new bool[4];
        double grip;                        // cm between the pegs now
        bool snapped;

        LabSlider amount;
        Prop cup, stick, board, pegA, pegB, rule, lens, cylinder;
        Shape blob, strand, stump, links; readonly Shape[] chains = new Shape[5];
        Sign zoomText, mark;

        public override string Id => "slime";
        public override string Title => "Make slime by joining polymer chains";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out how the amount of borax changes the way that slime flows, stretches and bounces.";
        public override string[] Method => new[]
        {
            "Choose how much borax solution to add to 50 cm³ of PVA glue. Stir it in.",
            "Look at the chains under the magnifying glass.",
            "Do three tests: let the slime flow down the slope for 30 s, stretch it slowly until it breaks, and drop a ball of it from 40 cm.",
            "Record the results. Make a fresh batch with a different amount of borax.",
            "Test at least four amounts, from none to a lot."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Volume of borax solution"), ("Dependent", "Distance of flow, length of stretch, height of bounce"),
            ("Controlled", "Volume of glue, concentrations, slope, height of drop, temperature")
        };
        public override string[] Safety => new[] { "Borax harms the eyes, and it is poisonous if you swallow it. Wear goggles and gloves.", "Don't eat the slime. Wash your hands when you finish.", "Put old slime in the bin, not down the drain." };
        public override string Model => "The results follow a typical pattern, with a small spread. Your own slime will differ, because glues differ. The magnifying glass shows a drawing: real chains are far thinner, longer and more tangled.";
        public override string[] DataSheet => new[] { "PVA (polyvinyl alcohol) is a polymer with the repeating unit –CH₂–CH(OH)–", "Borax in water gives borate ions, B(OH)₄⁻. One borate ion can hold two chains together." };

        protected override void Build()
        {
            Scene.Look(0.05, 2.35, 0, 11.2, 0, 10);
            var glue = Scene.Add("GlueBottle", -3.35, 0, 0.35); Scene.Display(glue, "Label", 0.26, "FFFFFF").Text = "PVA";
            cylinder = Scene.Add("Cylinder", -2.55, 0, 0.6); cylinder.Scale = 0.7; cylinder.Liquid.Colour = "E8F1F5"; cylinder.Tap = "amount"; Scene.Label("Borax", -2.55, 1.62, 0.6, 0.16);
            cup = Scene.Add("MixCup", -2.75, 0, -0.75); cup.Tap = "stir"; cup.Liquid.Alpha = 0.96;
            stick = Scene.Add("StirStick");
            board = Scene.Add("SlimeBoard", 1.15, 0, 0); board.Tap = "flow";
            pegA = Scene.Add("SlimePeg"); pegB = Scene.Add("SlimePeg"); rule = Scene.Add("DropRule", 0.2, 0, 0.35); rule.Tap = "bounce";
            lens = Scene.Add("ZoomLens", 2.2, 3.6, 0.6);
            zoomText = Scene.Label("", 2.2, 5.3, 0.6, 0.16); mark = Scene.Label("", 0, 0, 0, 0.2);
            blob = Scene.Shape(Green).Ball(1, 24); strand = Scene.Shape(Green); stump = Scene.Shape(Green);
            for (int i = 0; i < 5; i++) { chains[i] = Scene.Shape("2563EB"); chains[i].Tube(Wave(i), 0.034, 6); }
            links = Scene.Shape("EA580C");

            amount = Slider("amount", "Borax solution", 0, 20, 1, 0, "cm³"); amount.Visible = () => !mixed; amount.Enabled = () => stir <= 0;
            var s = Button("stir", "Add the borax and stir", Stir, true); s.Visible = () => !mixed; s.Enabled = () => stir <= 0;
            void Test(string id, string label, int k) { var b = Button(id, label, () => Begin(k), true); b.Visible = () => mixed; b.Enabled = () => testing == 0 && !done[k]; }
            Test("flow", "Let it flow down the slope", 1); Test("stretch", "Stretch it slowly", 2); Test("bounce", "Drop a ball of it", 3);
            var f = Button("fresh", "Make a fresh batch", Fresh); f.Visible = () => mixed; f.Enabled = () => testing == 0;
            Read("Borax in 50 cm³ of glue", () => amount.Text);
            Read("Last test", () => testing == 1 ? $"{Num(Math.Min(30, test * 10), 0)} s on the slope" : testing == 2 ? $"{Num(grip, 0)} cm long" : last);
            Table.Columns = new[] { new Column("Borax", "cm³", 0), new Column("Flow in 30 s", "cm", 0), new Column("Stretch", "cm", 0), new Column("Bounce", "cm", 0) };
            Table.Needed = 4; Table.MaxRows = 8;
            Message = "Choose an amount of borax solution, and stir it into the glue.";
            Questions_();
        }
        string last = "None yet";

        void Stir()
        {
            stir = 2.4; borax = amount.Value; Message = "Stirring.";
            flowed = Math.Round(Math.Min(40, 40 * Math.Exp(-borax / 4.5) * (1 + Wobble(0.06))));
            stretched = borax < 0.5 ? 0 : Math.Round(36 * (borax / 5) * Math.Exp(1 - borax / 5) * (1 + Wobble(0.05)));
            bounced = Math.Round(Math.Max(0, 26 * (1 - Math.Exp(-Math.Max(0, borax - 2) / 5)) * (1 + Wobble(0.05))));
        }

        void Fresh() { mixed = recorded = false; borax = 0; done[1] = done[2] = done[3] = false; last = "None yet"; Message = "Fresh glue is in the cup. Change the amount of borax."; }

        void Begin(int k) { testing = k; test = 0; snapped = false; grip = 2; Message = k == 1 ? "The slime starts at 0 cm. It has 30 s to flow." : k == 2 ? "The pegs pull the slime slowly." : "The ball falls from 40 cm."; }

        void End()
        {
            Message = testing == 1 ? (flowed >= 40 ? "It ran right off the end of the slope." : $"It flowed {Num(flowed)} cm in 30 s.")
                : testing == 2 ? (stretched < 1 ? "It is too runny to hold. It just drips." : $"It broke when it was {Num(stretched)} cm long.") : bounced < 1 ? "It splats and does not bounce." : $"It bounced to {Num(bounced)} cm.";
            last = testing == 1 ? $"Flow {Num(flowed)} cm" : testing == 2 ? $"Stretch {Num(stretched)} cm" : $"Bounce {Num(bounced)} cm";
            done[testing] = true; if (done[1] && done[2] && done[3]) Message += " All three tests are done. Record them.";
            testing = 0;
        }

        // ---- the view of the chains
        static List<V3> Wave(int i)
        {
            var p = new List<V3>();
            double end = Reach(i); for (int k = 0; k <= 32; k++) { double x = -end + 2 * end * k / 32; p.Add(new V3(x, WaveY(i, x), 0)); }
            return p;
        }
        /// <summary>Half the length of a chain that stays inside the glass while it slides.</summary>
        static double Reach(int i) => Math.Sqrt(1.55 - Row(i) * Row(i)) - 0.2;
        static double WaveY(int i, double x) => 0.085 * Math.Sin(x * 5 + i * 1.9);
        static double Row(int i) => (i - 2) * 0.44;

        protected override void Tick(double dt)
        {
            clock += dt;
            if (stir > 0) { stir -= dt; if (stir <= 0) { mixed = true; Message = borax < 0.5 ? "There is no borax in it, so it is still glue. Test it." : "The mixture is ready. Test it in three ways."; } }
            cup.Liquid.Volume = 50 + (stir > 0 || mixed ? borax : 0); cup.Liquid.Colour = Green;
            bool stirring = stir > 0; double a = clock * 7;
            stick.At = cup.At + new V3(stirring ? 0.13 * Math.Cos(a) : 0.12, 0.08, stirring ? 0.13 * Math.Sin(a) : 0); stick.Turn = new V3(0, 0, -11);
            cylinder.Liquid.Volume = mixed || stirring ? 0 : amount.Value * 2.6;

            // Chains slide past each other until borax ties them together.
            shownLinks = Ease(shownLinks, mixed || (stirring && stir < 1.2) ? borax : 0, 2.5, dt);
            double loose = Math.Exp(-shownLinks / 3.5);
            for (int i = 0; i < 5; i++) { slide[i] = loose * 0.42 * Math.Sin(clock * (0.7 + 0.13 * i) + i * 2.1); chains[i].At = lens.At + new V3(slide[i] * 0.6, Row(i), 0); }
            int count = (int)Math.Round(Math.Min(20, shownLinks) * 1.4);
            Links(count, loose);
            zoomText.Text = mixed ? (borax < 0.5 ? "Chains slide freely" : borax < 4 ? "A few cross-links" : borax < 11 ? "Many cross-links" : "Very many cross-links") : "Chains in the glue";

            // Only the apparatus for the current test stands on the bench.
            if (testing > 0) station = testing;
            board.Visible = station == 1; pegA.Visible = pegB.Visible = station == 2; rule.Visible = station == 3;
            blob.Visible = strand.Visible = stump.Visible = mark.Visible = false;
            if (testing > 0) test += dt;
            bool show = mixed && (testing == station || done[station]);
            if (station == 1) Flow(show); else if (station == 2) Stretch(show); else Bounce(show);
        }
        readonly double[] slide = new double[5]; int station = 1, drawn = -1; double drawnClock;

        void Links(int count, double loose)
        {
            links.Visible = count > 0; if (count == 0) { drawn = 0; return; }
            // The links follow the chains, so draw them again a few times each second.
            if (count == drawn && clock - drawnClock < (loose < 0.05 ? 1 : 0.1)) return;
            drawn = count; drawnClock = clock;
            var points = new List<V3>(); var tri = new List<int>();
            for (int n = 0; n < count; n++)
            {
                int i = n % 4; double end = Math.Min(Reach(i), Reach(i + 1)) - 0.12, x = -end + 2 * end * ((n / 4 * 0.618 + 0.23 * i + 0.3) % 1);
                double low = Row(i) + WaveY(i, x - slide[i] * 0.6), high = Row(i + 1) + WaveY(i + 1, x - slide[i + 1] * 0.6);
                Bar(points, tri, new V3(x, low, -0.01), new V3(x, high, -0.01), 0.026); Bar(points, tri, new V3(x, (low + high) / 2 - 0.06, -0.01), new V3(x, (low + high) / 2 + 0.06, -0.01), 0.07);
            }
            links.At = lens.At; links.Set(points, tri);
        }

        static void Bar(List<V3> points, List<int> tri, V3 a, V3 b, double r)
        {
            int n = points.Count; const int sides = 8;
            for (int end = 0; end < 4; end++) for (int k = 0; k < sides; k++) { double t = 2 * Math.PI * k / sides, w = end == 0 || end == 3 ? 0 : r; points.Add((end < 2 ? a : b) + new V3(Math.Cos(t) * w, 0, Math.Sin(t) * w)); }
            for (int ring = 1; ring < 4; ring++) for (int k = 0; k < sides; k++) { int q = (k + 1) % sides, m = n + ring * sides; tri.AddRange(new[] { m + k - sides, m + k, m + q - sides, m + q - sides, m + k, m + q }); }
        }

        // ---- the three tests. 1 cm on the bench is 0,1 units.
        void Flow(bool show)
        {
            if (!show) return;
            double t = testing == 1 ? Math.Min(1, test / 3) : 1, d = flowed / 10 * Math.Sqrt(Smooth(t) * 0.4 + t * 0.6);
            if (testing == 1 && test > 3.2) End();
            var from = board.Anchor("Zero"); var to = board.Anchor("Forty"); var along = (to - from).Unit;
            double half = Math.Max(0.24, d / 2 + 0.1), thick = Math.Max(0.06, 0.24 / Math.Sqrt(half / 0.22));
            blob.Visible = true; blob.At = from + along * (d - half + 0.03) + new V3(0, 0.0, -0.02); blob.Turn = new V3(0, 0, -16); blob.Scale = new V3(half, thick, 0.32 - 0.02 * d);
            mark.Visible = true; mark.Text = Num(d * 10, 0) + " cm"; mark.At = from + along * d + new V3(0, 0.55, 0);
        }

        void Stretch(bool show)
        {
            var middle = new V3(1.1, 1.35, -0.2);
            if (testing == 2 && !snapped) { grip = Math.Max(2, 2 + test * 9); if (grip >= Math.Max(2, stretched)) { grip = Math.Max(2, stretched); snapped = true; test = 0; } }
            double wide = !show ? 0.4 : grip / 10;
            pegA.At = middle + new V3(-wide / 2, 0, 0); pegB.At = middle + new V3(wide / 2, 0, 0); pegA.Turn = new V3(0, 0, 25); pegB.Turn = new V3(0, 0, -25);
            if (!show) return;
            if (testing == 2 && snapped && test > 0.9) End();
            double back = snapped ? Smooth(test / 0.5) : 0, r = Math.Min(0.16, 0.2 / Math.Sqrt(Math.Max(0.4, wide) * 2.2)), sag = 0.10 * wide * Math.Exp(-borax / 8);
            if (testing != 2) back = 1;
            mark.Visible = true; mark.Text = stretched < 1 ? "Too runny" : Num(grip, 0) + " cm"; mark.At = middle + new V3(0, 0.6, 0);
            if (back <= 0) { strand.Visible = true; Rope(strand, Thread(pegA.At, pegB.At, sag), t => r * (1 + 1.1 * Math.Pow(2 * t - 1, 4))); return; }
            // After it breaks, both ends pull back and hang down.
            strand.Visible = stump.Visible = true; double keep = 0.5 - 0.32 * back, hang = 0.35 * back;
            Rope(strand, new[] { pegA.At, pegA.At + new V3(wide * keep * 0.5, -hang * 0.4, 0), pegA.At + new V3(wide * keep * 0.8, -hang, 0) }, t => r * (1.6 - 1.45 * t * t));
            Rope(stump, new[] { pegB.At, pegB.At + new V3(-wide * keep * 0.5, -hang * 0.4, 0), pegB.At + new V3(-wide * keep * 0.8, -hang, 0) }, t => r * (1.6 - 1.45 * t * t));
        }

        /// <summary>A round strand whose thickness changes along its length, with closed ends.</summary>
        static void Rope(Shape s, IList<V3> path, Func<double, double> radius)
        {
            var points = new List<V3>(); var tri = new List<int>(); const int sides = 10; int last = path.Count - 1;
            for (int i = -1; i <= last + 1; i++)
            {
                int j = Math.Min(last, Math.Max(0, i)); var d = (path[Math.Min(j + 1, last)] - path[Math.Max(j - 1, 0)]).Unit; var up = V3.Cross(d, new V3(0, 0, 1)).Unit; double r = i < 0 || i > last ? 0 : radius((double)j / last);
                for (int k = 0; k < sides; k++)
                {
                    double a = 2 * Math.PI * k / sides; points.Add(path[j] + up * (Math.Cos(a) * r) + new V3(0, 0, Math.Sin(a) * r)); if (i < 0) continue;
                    int q = (k + 1) % sides, n = (i + 1) * sides; tri.AddRange(new[] { n + k - sides, n + k, n + q - sides, n + q - sides, n + k, n + q });
                }
            }
            s.Set(points, tri);
        }

        static List<V3> Thread(V3 a, V3 b, double sag)
        { var p = new List<V3>(); for (int i = 0; i <= 14; i++) { double t = i / 14.0; p.Add(V3.Lerp(a, b, t) - V3.Up * (sag * 4 * t * (1 - t))); } return p; }

        void Bounce(bool show)
        {
            if (!show) return;
            // Slowed down four times, so that the height is easy to read.
            const double r = 0.24, slow = 4, g = 98 / (slow * slow); double fall = Math.Sqrt(2 * DropHeight / 10 / g), h = bounced / 10, up = Math.Sqrt(2 * h / g), t = testing == 3 ? test : 99, floor = rule.Anchor("Zero").Y - 0.1, y = 0;
            if (t < fall) y = DropHeight / 10 - g * t * t / 2; else if (t < fall + 2 * up) { double s = t - fall - up; y = h - g * s * s / 2; }
            else if (h > 0.3 && t < fall + 2 * up * 1.5) { double s = t - fall - 2 * up - up / 2; y = h / 4 - g * s * s / 2; }
            double flat = borax < 2.5 ? 0.3 : 0.55 + 0.4 * Clamp(borax / 16), hit = y < 0.12 ? 1 - y / 0.12 : 0, squash = 1 - (1 - flat) * hit;
            if (testing == 3 && t > fall + 2 * up * 1.5 + 0.4) End();
            blob.Visible = true; blob.Turn = V3.Zero; blob.Scale = new V3(r / Math.Sqrt(squash), r * squash, r / Math.Sqrt(squash)); blob.At = new V3(rule.At.X + 0.55, floor + y + r * squash, 0.1);
            bool top = testing == 0 || t > fall + up; mark.Visible = top; mark.Text = Num(bounced) + " cm"; mark.At = new V3(rule.At.X + 0.75, floor + h + 0.75, 0.1);
        }

        protected override Cell[] Measure()
        {
            if (!mixed) { Message = "Stir in the borax first."; return null; }
            if (testing > 0) { Message = "Wait until the test is finished."; return null; }
            if (!done[1] || !done[2] || !done[3]) { Message = "Do all three tests before you record."; return null; }
            if (recorded) { Message = "This batch is already in the table. Make a fresh batch."; return null; }
            recorded = true; Message = "Recorded. Make a fresh batch with a different amount of borax.";
            return new Cell[] { borax, flowed, stretched, bounced };
        }

        public override Graph Graph()
        {
            if (Table.Rows.Count == 0) return null;
            var g = new Graph { Title = "Three tests of the slime", X = "Volume of borax solution (cm³)", Y = "Distance (cm)", MinX = 0, MaxX = 20, MinY = 0, MaxY = 40 };
            var names = new[] { ("Flow in 30 s", "2563EB"), ("Stretch", "16A34A"), ("Bounce", "EA580C") };
            for (int i = 0; i < 3; i++)
            {
                var p = Table.Rows.OrderBy(r => r[0].Number).Select(r => (r[0].Number, r[i + 1].Number)).ToList();
                g.Series.Add(new Series { Name = names[i].Item1, Colour = names[i].Item2, Points = p }); g.Series.Add(new Series { Colour = names[i].Item2, Points = p, Line = true });
            }
            return g;
        }

        double Best(int column, double none) => Table.Rows.Count == 0 ? none : Table.Rows.OrderByDescending(r => r[column].Number).First()[0].Number;

        void Questions_()
        {
            Ask("Cross-links", 1, "What does borax do to the chains in the glue?", "Each borate ion holds on to two chains, so they can't slide past each other so easily.",
                "It joins neighbouring chains to each other", ("It cuts the chains into short pieces", "", ""), ("It makes each chain longer", "", ""));
            Questions.Add(new Question
            {
                Concept = "Reading results", Marks = 2, Unit = "cm³", Within = 0, WithinAmount = 0.05, Ask = "Which volume of borax solution in your table gave the slime that stretched the furthest?", Answer = () => Best(2, 5),
                Slips = { new Slip { Code = "read-flow", Value = () => { double f = Best(1, 0); return f == Best(2, 5) ? -1 : f; }, Help = "That one flowed the furthest. Look at the column for stretch." } },
                Working = () => new[] { Table.Rows.Count == 0 ? "The longest stretch is at about 5 cm³." : $"The longest stretch in your table is {Num(Table.Rows.Max(r => r[2].Number))} cm, with {Num(Best(2, 5))} cm³ of borax solution." }
            });
            Ask("Structure and properties", 2, "Slime with a lot of borax breaks after a short stretch. Which explanation fits best?", "To stretch, chains must uncoil and slide. Many cross-links hold them in place, so the slime snaps.",
                "Many cross-links stop the chains from sliding and uncoiling", ("The chains are shorter than before", "chain-length", "Borax does not change the length of a chain. What does it add?"), ("Borax takes the hydrogen bonds away", "bonds-removed", "Look under the magnifying glass. Are there more or fewer links between the chains?"));
            Ask("Polymers", 1, "What is a polymer?", "PVA, polyethene and DNA are all polymers: very large molecules made of repeating units.",
                "A large molecule made of many small units joined together", ("A mixture of many different small molecules", "", ""), ("Any liquid that is thick and sticky", "", ""));
            Ask("Using the idea", 2, "Rubber for car tyres is heated with sulphur, which makes cross-links. How does this change the rubber?", "Like slime with more borax, rubber with more cross-links is stiffer and keeps its shape.",
                "It becomes harder and keeps its shape better", ("It becomes softer and flows when it is warm", "links-direction", "Which slime kept its shape better: the one with few links or with many?"), ("It does not change, because sulphur is not a polymer", "links-ignored", "Borax is not a polymer either. Did it change the glue?"));
            Ask("Fair test", 1, "Why must the volume of glue be the same in every batch?", "Then only the amount of borax can cause the differences.",
                "So that only the borax changes the results", ("So that the slime has the right colour", "", ""), ("So that the borax dissolves faster", "", ""));
        }
    }
}
