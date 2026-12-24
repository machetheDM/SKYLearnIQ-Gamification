using System;
using static Quest.Text;
using static Quest.Lab.ElectrostaticsField;
using static Quest.Lab.ElectrostaticsText;

namespace Quest.Lab
{
    /// <summary>
    /// A charged sphere that floats at rest below another one, because the electrostatic force balances its weight. The
    /// distance between the spheres is drawn as 2 units.
    /// </summary>
    public class FloatingSphere : ExamProblem
    {
        const double Apart = 2, HighM = 4.6, Slow = 0.12;           // the picture runs slower than the real motion
        double mass, small, gap, below;         // kg, nC on N, m between the centres, m from N to X
        double Weight => mass * G;
        double Big => Weight * gap * gap / (K * small * 1e-9);              // C on M
        double FromM => K * Big / ((gap + below) * (gap + below));          // N·C⁻¹ at X, up
        double FromN => K * small * 1e-9 / (below * below);                 // down

        ElectrostaticsBall m, n; Shape thread; Prop probe; Sign nameX; ElectrostaticsSpan between, under;
        ElectrostaticsArrow weight, pull, back, fieldM, fieldN, net;
        LabSlider place; LabChoice start; LabButton go;
        Question sign, body, size, pair, field, move;
        double x, r, v; bool free, probing;     // the test charge below N, the distance between the spheres, the speed of N away from M

        public override string Id => "exam-floating-sphere";
        public override string Title => "A sphere that floats below another";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override string Aim => "A small sphere hangs in the air without a thread. Find the force that holds it, and the field below it.";
        public override string[] Problem => new[]
        {
            "A charged sphere M hangs from a beam on a light, inextensible, insulating thread.",
            $"Another sphere, N, has a mass of {Num(mass * 1000, 3)} g and carries a charge of {Charge(small, "nC")}. N is stationary in the air, vertically below M. The distance between the centres of the spheres is {Num(gap)} m.",
            $"X is a point {Num(below)} m vertically below the centre of N."
        };
        public override string[] PastPapers => new[] { "NSC November 2022 P1, question 7", "NSC May/June 2016 P1, question 7" };
        public override string Model => "A real sphere can't float like this for long: the smallest push starts it moving. The spheres are drawn larger than they are. Their motion is shown much slower than it is.";
        public override string[] DataSheet => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", "E = kQ/r²", "F<sub>g</sub> = mg", "k = 9,0 × 10⁹ N·m²·C⁻²", "g = 9,8 m·s⁻²", "1 nC = 10⁻⁹ C", "1 µC = 10⁻⁶ C" };

        protected override void Build()
        {
            do { mass = 0.0005 * Random.Next(3, 9); small = 10 * Random.Next(5, 13); gap = 0.05 * Random.Next(4, 8); below = 0.05 * Random.Next(1, 4); }
            while (below >= gap * 0.65 || below < gap * 0.28 || Big > 4e-6 || Big < 0.8e-6 || Math.Abs(FromM / FromN - 1) < 0.3 || FromM > 3 * FromN || FromN > 3 * FromM);
            r = gap; x = below;
            Scene.Look(0.3, 3.05, 0, 14.8, 8, 4);
            Scene.Add("ElectrostaticsFrame"); Scene.Add("ElectrostaticsHook", 0, 5.85);
            m = new ElectrostaticsBall(Scene, "M", false); n = new ElectrostaticsBall(Scene, "N  " + Charge(small, "nC"), false);
            thread = Scene.Shape("334155").Tube(new[] { new V3(0, 5.85, 0), new V3(0, HighM + 0.36, 0) }, 0.02, 6);
            probe = Scene.Add("ElectrostaticsProbe"); probe.Turn = new V3(0, 0, -75); nameX = Scene.Label("X", 0, 0, 0, 0.4);
            between = new ElectrostaticsSpan(Scene, 0.36, "334155"); under = new ElectrostaticsSpan(Scene, 0.36, "64748B");
            weight = new ElectrostaticsArrow(Scene, "Fg", "B45309"); pull = new ElectrostaticsArrow(Scene, "FE", "047857"); back = new ElectrostaticsArrow(Scene, "FE", "047857");
            fieldM = new ElectrostaticsArrow(Scene, "E from M", "7C3AED"); fieldN = new ElectrostaticsArrow(Scene, "E from N", "EA580C"); net = new ElectrostaticsArrow(Scene, "net E", "0F172A", 0.075);
            Ask();
            place = Slider("place", "Test charge: distance below N", 0.28 * gap, 0.68 * gap, 0.002 * gap, below, "m", () => { x = place.Value; probing = true; Reset(gap); });
            place.Format = v => Num(v, 3) + " m"; place.Enabled = () => sign.Closed;
            start = Choice("start", "Hold N at", new[] { "The first distance", "A little closer", "A little farther" }, () => { probing = false; Reset(StartAt); Message = "Now let N go."; }); start.Enabled = () => move.Closed;
            go = Button("go", "Let N go", () => { if (free) { Reset(StartAt); return; } probing = false; free = true; Message = "Compare the green arrow with the brown one."; }, true);
            go.Enabled = () => move.Closed; go.Text = () => free ? "Put N back" : "Let N go";
            ReadAfter(size, "Charge on M", () => Num(-Big * 1e6) + " µC"); ReadAfter(field, "Net field at the test charge", () => { double e = K * Big / ((gap + x) * (gap + x)) - K * small * 1e-9 / (x * x); return Num(Math.Abs(e), 0) + " N·C⁻¹ " + (e > 0 ? "up" : "down"); });
            Message = "N hangs in the air, and no thread holds it. Which force does?";
        }

        double StartAt => gap * (start.Index == 0 ? 1 : start.Index == 1 ? 0.88 : 1.12);
        void Reset(double at) { r = at; v = 0; free = false; }

        protected override void Pose(double dt)
        {
            double u = Apart / gap;
            if (free)
            {
                // N falls or rises: the force of M grows as 1/r².
                for (int i = 0; i < 20; i++) { double h = dt * Slow / 20; v += (G - G * gap * gap / (r * r)) * h; r += v * h; }
                double touch = 0.75 / u, bench = (HighM - 0.4) / u; if (r < touch) { r = touch; v = 0; } if (r > bench) { r = bench; v = 0; }
                if (start.Index == 0) { r = gap; v = 0; }
            }
            var atM = new V3(0, HighM, 0); var atN = new V3(0, HighM - r * u, 0);
            m.Put(atM, 0.05, -0.75); n.Put(atN, probing ? 0.28 : 0, -1.35); m.Name.Text = size.Closed ? "M  " + Num(-Big * 1e6) + " µC" : "M"; if (size.Closed) m.Name.At = atM + new V3(-1.5, 0.05, 0);
            m.Charge(sign.Closed ? -9 : 0); n.Charge(3);

            bool first = Math.Abs(r - gap) < 1e-6; double y = HighM - (gap + x) * u;
            between.Visible = !free && !probing; between.Set(new V3(1.7, atM.Y, 0), new V3(1.7, atN.Y, 0), new V3(1, 0, 0), first ? Num(gap) + " m" : r < gap ? "closer" : "farther", new V3(0.62, 0, 0));
            bool there = first && !free; under.Visible = there; under.Set(new V3(1.7, atN.Y, 0), new V3(1.7, y, 0), new V3(1, 0, 0), Num(x, 3) + " m", new V3(0.7, 0, 0));
            probe.Visible = nameX.Visible = there; probe.At = new V3(0, y, 0); nameX.At = probe.At + new V3(-0.42, -0.1, 0); nameX.Text = Math.Abs(x - below) < 1e-6 ? "X" : "";

            const double Scale = 1.15; bool forces = body.Closed && !probing; double pulls = Math.Min(2.2, Scale * gap * gap / (r * r));
            weight.Show(atN + new V3(0, 0, -0.4), new V3(0, -Scale, 0), forces, new V3(0.5, 0, 0)); pull.Show(atN + new V3(0.05, 0, -0.4), new V3(0, pulls, 0), forces, new V3(0.5, 0.05, 0));
            back.Show(atM + new V3(-0.2, 0, -0.4), new V3(0, -pulls, 0), forces && pair.Closed && !free && first, new V3(-0.5, 0.1, 0));
            bool e = probing && there && sign.Closed; double big = K * Big / ((gap + x) * (gap + x)), low = K * small * 1e-9 / (x * x), k = 1.35 / Math.Max(FromM, FromN);
            fieldM.Show(probe.At + new V3(-0.09, 0, -0.45), new V3(0, Math.Min(1.6, big * k), 0), e, new V3(-0.95, -0.15, 0)); fieldN.Show(probe.At + new V3(0.09, 0, -0.45), new V3(0, -Math.Min(1.6, low * k), 0), e, new V3(0.95, -0.1, 0));
            net.Show(probe.At + new V3(-2.75, 0, 0), new V3(0, Math.Max(-1.6, Math.Min(1.6, (big - low) * k)), 0), e && field.Closed, new V3(-0.65, 0, 0));
        }

        Action See(string say, bool probe = false) => () => { start.Index = 0; x = below; place.Value = below; probing = probe; Reset(gap); Message = say; };

        void Ask()
        {
            string q = Num(small) + " × 10⁻⁹", d = Num(gap), w = Sci(Weight), big = Num(Big * 1e6) + " × 10⁻⁶", far = Num(gap + below); bool up = FromM > FromN;
            Questions.Add(ElectrostaticsWords.FieldAtPoint("1.1", See("The yellow ball at X is a small positive test charge. The field at X tells us the force on it.")));
            Questions.Add(sign = new Question
            {
                Number = "1.2", Concept = "Sign of the charge on M", Marks = 1, KeepOrder = true, Ask = "Is the charge on sphere M positive or negative?",
                Options = new[] { "Positive", "Negative" }, Right = 1, Why = "N does not fall, so a force pulls it up towards M. M attracts N. N is positive, so M is negative.",
                Slips = { new Slip { Option = 0, Code = "repels-upwards", Help = "In which direction would a positive M push the positive N?" } },
                Show = See("N does not fall, although gravity pulls it down. In which direction must M pull or push it?"), Prove = See("M is negative and N is positive, so they attract each other.")
            });
            Questions.Add(body = new Question
            {
                Number = "1.3", Concept = "Forces on N", Marks = 2, Ask = "Draw a free-body diagram of sphere N on paper. Which forces act on N?",
                Options = new[] { "The weight down and the electrostatic force of M up, with the same magnitude", "The weight down and the tension in the thread up, with the same magnitude", "The weight down, the electrostatic force up and the tension up", "The weight down and a larger electrostatic force up" },
                Why = "Only two forces act on N, and N is stationary, so they are equal in magnitude and opposite in direction. The thread pulls M, not N.",
                Slips =
                {
                    new Slip { Option = 1, Code = "tension-on-n", Help = "Is the thread tied to N?" }, new Slip { Option = 2, Code = "tension-on-n", Help = "Is the thread tied to N?" },
                    new Slip { Option = 3, Code = "larger-force-at-rest", Help = "N is stationary. What does that say about the net force?" }
                },
                Show = See("Look at N. What touches it? N is stationary."), Prove = See("The two arrows on N are equally long and opposite. The net force is zero.")
            });
            Questions.Add(size = new Question
            {
                Number = "1.4", Concept = "Unknown charge from equilibrium", Marks = 5, Unit = "µC", Ask = "Calculate the magnitude of the charge on M. Give your answer in µC (1 µC = 10⁻⁶ C).",
                Answer = () => Big * 1e6,
                Slips =
                {
                    new Slip { Code = "r-not-squared", Value = () => Big / gap * 1e6, Help = "The distance is squared in Coulomb's law." },
                    new Slip { Code = "gram-not-kilogram", Value = () => Big * 1e9, Help = "Change the mass to kilograms." },
                    new Slip { Code = "g-forgotten", Value = () => Big / G * 1e6, Help = "The force of gravity is mg, not m." }
                },
                Working = () => new[] { "N is stationary, so F<sub>E</sub> = mg", $"kQ<sub>M</sub>Q<sub>N</sub>/r² = mg", $"(9 × 10⁹)Q<sub>M</sub>({q})/({d})² = ({Sci(mass)})(9,8) = {w}", $"Q<sub>M</sub> = {big} C = {Num(Big * 1e6)} µC" },
                Show = See("The electrostatic force on N is as large as its weight. Read the mass, the charge on N and the distance."), Prove = See("Read the charge on M on the scene.")
            });
            Questions.Add(pair = new Question
            {
                Number = "1.5", Concept = "Newton's third law", Marks = 2, Ask = "How does the electrostatic force that N exerts on M compare with the force that M exerts on N?",
                Options = new[] { "It has the same magnitude and the opposite direction", "It is smaller, because the charge on N is smaller", "It is larger, because M hangs from the thread", "It has the same magnitude and the same direction" },
                Why = "The two forces are a Newton's third law pair. Both are kQ₁Q₂/r², with the same charges and the same distance.",
                Slips =
                {
                    new Slip { Option = 1, Code = "force-follows-charge", Help = "Both charges are in the formula for each of the two forces." }, new Slip { Option = 2, Code = "force-follows-charge", Help = "The thread does not change Coulomb's law." },
                    new Slip { Option = 3, Code = "third-law-direction", Help = "M pulls N up. In which direction does N pull M?" }
                },
                Show = See("M pulls N up. Think of N's pull on M: which charges and which distance do you need to calculate it?"), Prove = See("The green arrows are equally long. N pulls M down and M pulls N up.")
            });
            Questions.Add(field = new Question
            {
                Number = "1.6.1", Concept = "Net field below N", Marks = 4, Unit = "N·C⁻¹", Ask = "Calculate the magnitude of the net electric field at point X.",
                Answer = () => Math.Abs(FromM - FromN), Within = 0.03,
                Slips =
                {
                    new Slip { Code = "fields-added", Value = () => FromM + FromN, Help = "M pulls the test charge up and N pushes it down. The fields have opposite directions." },
                    new Slip { Code = "only-nearest-charge", Value = () => FromN, Help = "That is the field of N only. M also makes a field at X." },
                    new Slip { Code = "wrong-distance-to-m", Value = () => Math.Abs(K * Big / (gap * gap) - FromN), Help = "How far is X from M? Look at the scene." }
                },
                Working = () => new[] { "E = kQ/r²", $"E<sub>M</sub> = (9 × 10⁹)({big})/({far})² = {Num(FromM, 0)} N·C⁻¹ up", $"E<sub>N</sub> = (9 × 10⁹)({q})/({Num(below)})² = {Num(FromN, 0)} N·C⁻¹ down", $"E<sub>net</sub> = {Num(Math.Max(FromM, FromN), 0)} − {Num(Math.Min(FromM, FromN), 0)} = {Num(Math.Abs(FromM - FromN), 0)} N·C⁻¹" },
                Show = See("The test charge is at X. How far is it from N, and how far is it from M? In which direction does each sphere push or pull it?"), Prove = See("The black arrow is the net field: the long arrow minus the short one.", true)
            });
            Questions.Add(new Question
            {
                Number = "1.6.2", Concept = "Direction of the net field", Marks = 1, KeepOrder = true, Ask = "What is the direction of the net electric field at X?",
                Options = new[] { "Upwards", "Downwards" }, Right = up ? 0 : 1,
                Why = $"The field of M points towards M, because M is negative. The field of N points away from N. The field of {(up ? "M" : "N")} is the larger one at X.",
                Slips = { new Slip { Option = up ? 1 : 0, Code = "wrong-larger-field", Help = "Compare the two fields that you calculated." } },
                Prove = See("The black arrow shows the direction of the net field at X.", true)
            });
            Questions.Add(move = new Question
            {
                Number = "1.7", Concept = "Closer than the balance point", Marks = 2, Ask = "N is held a little closer to M and is then released. How does N move?",
                Options = new[] { "Upwards with an increasing acceleration", "Upwards with a constant acceleration", "Upwards with a decreasing acceleration", "It stays at rest at the new place" },
                Why = "Closer to M the electrostatic force is larger than the weight, so N moves up. While r decreases, the force increases, and so does the acceleration.",
                Slips =
                {
                    new Slip { Option = 1, Code = "constant-force", Help = "The weight is constant. Is the electrostatic force constant while N moves?" },
                    new Slip { Option = 2, Code = "force-falls-when-closer", Help = "What happens to the electrostatic force when r becomes smaller?" },
                    new Slip { Option = 3, Code = "balance-everywhere", Help = "The forces are equal at one distance only." }
                },
                Show = () => { start.Index = 1; probing = false; Reset(gap * 0.88); Message = "N is held closer to M. Compare the two forces on it now. What happens to each of them while N moves?"; },
                Prove = () => { start.Index = 1; probing = false; Reset(gap * 0.88); free = true; Message = "N speeds up towards M, and the green arrow grows all the time."; }
            });
        }
    }
}
