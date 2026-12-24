using System;
using static Quest.Text;
using static Quest.Lab.ElectrostaticsField;
using static Quest.Lab.ElectrostaticsText;

namespace Quest.Lab
{
    /// <summary>
    /// Three spheres at the corners of a right-angled triangle, on a board seen from above. T is at the right angle, P is
    /// north of it and S is east of it. The longer of the two distances is drawn as 4,5 units.
    /// </summary>
    public class CornerCharges : ExamProblem
    {
        const double High = 0.85, Lift = 0.08; static readonly V3 Corner = new V3(-1.9, High, -1.9);
        const string OfP = "EA580C", OfS = "7C3AED";
        double p, t, north, east, net;          // µC (P positive, T negative), m, N
        int side;                               // 1 when S is positive
        double ByP => K * p * -t * 1e-12 / (north * north);
        double ByS => Math.Sqrt(net * net - ByP * ByP);
        double Size => ByS * east * east / (K * -t * 1e-12);        // µC
        double Electrons => Size * 1e-6 / E;

        ElectrostaticsBall ballP, ballT, ballS; ElectrostaticsArrow forceP, forceS, sum, given; ElectrostaticsSpan spanP, spanS; Shape sides;
        LabSlider tryS; Question first, charge;
        double trial; bool showParts;

        public override string Id => "exam-corner-charges";
        public override string Title => "Three charges at a right angle";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override string Aim => "Two spheres pull or push a third one at right angles. Use the net force to find an unknown charge.";
        public override string[] Problem => new[]
        {
            $"Three small charged spheres, P, T and S, are fixed on insulated stands at the corners of a right-angled triangle, as seen from above in the scene. P is {Num(north)} m north of T, and S is {Num(east)} m east of T.",
            $"P carries a charge of {Charge(p, "µC")} and T carries a charge of {Charge(t, "µC")}. The charge on S is unknown. S was neutral before it was charged.",
            $"The net electrostatic force on T because of P and S has a magnitude of {Num(net)} N. The black arrow in the scene shows its direction."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2022 P1, question 7.1", "NSC November 2020 P1, question 7", "NSC November 2018 P1, question 7", "NSC November 2017 P1, question 7" };
        public override string Model => "The spheres are drawn larger than they are and act as point charges. The forces on P and S are not shown.";
        public override string[] DataSheet => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", "E = F/q", "n = Q/e", "k = 9,0 × 10⁹ N·m²·C⁻²", "e = 1,6 × 10⁻¹⁹ C", "1 µC = 10⁻⁶ C" };

        protected override void Build()
        {
            do
            {
                p = Random.Next(2, 7); t = -Random.Next(2, 6); double s = 0.5 * Random.Next(4, 17); north = 0.05 * Random.Next(3, 7); east = 0.05 * Random.Next(3, 9);
                double fs = K * s * -t * 1e-12 / (east * east); net = Round(Math.Sqrt(ByP * ByP + fs * fs), 3);
                if (fs / ByP < 0.45 || fs / ByP > 1.9) net = 0;
            } while (net == 0 || p == -t || north == east || north / east > 1.4 || north / east < 0.7);
            side = Random.Next(2) == 0 ? 1 : -1;
            Scene.Look(side > 0 ? 0.1 : -0.25, 0.5, 0.05, 15.6, 0, 60);
            Scene.Add("ElectrostaticsBoard");
            ballP = new ElectrostaticsBall(Scene, "P  " + Charge(p, "µC")) { Floor = Lift }; ballT = new ElectrostaticsBall(Scene, "T  " + Charge(t, "µC")) { Floor = Lift }; ballS = new ElectrostaticsBall(Scene, "S  ?") { Floor = Lift };
            sides = Scene.Shape("94A3B8"); double u = 4.5 / Math.Max(north, east); var atP = Corner + new V3(0, 0, north * u); var atS = Corner + new V3(east * u, 0, 0);
            ballP.Put(atP, 0.35, -side * 1.35); ballT.Put(Corner, 0.35, 0); ballS.Put(atS, 0); ballS.Name.At = atS + new V3(0.2, 0, 0.75); ballT.Name.At = Corner + new V3(0, 0, -0.72);
            var low = new V3(0, Lift + 0.02 - High, 0);
            sides.Set(new V3[0], new int[0]); Merge(sides, new[] { new Shape().Tube(new[] { atP + low, Corner + low }, 0.025, 5), new Shape().Tube(new[] { Corner + low, atS + low }, 0.025, 5) });
            // North and east, so that directions are clear when the scene is turned.
            foreach (var (name, way) in new[] { ("N", new V3(0, 0, 0.75)), ("E", new V3(0.75, 0, 0)) })
            { var middle = new V3(3.4, Lift + 0.06, 2.2); Scene.Shape("475569", 1, true).Arrow(middle, middle + way, 0.04); var at = middle + way * 1.45; Scene.Label(name, at.X, at.Y, at.Z, 0.36); }
            forceP = new ElectrostaticsArrow(Scene, "F by P", OfP); forceS = new ElectrostaticsArrow(Scene, "F by S", OfS); given = new ElectrostaticsArrow(Scene, "net F = " + Num(net) + " N", "0F172A", 0.075); sum = new ElectrostaticsArrow(Scene, "F by P and S", "0891B2", 0.045);
            spanP = new ElectrostaticsSpan(Scene, 0.36, "334155"); spanS = new ElectrostaticsSpan(Scene, 0.36, "334155");
            double aside = -side * 1.8; spanP.Set(atP + new V3(aside, low.Y, 0), Corner + new V3(aside, low.Y, 0), new V3(1, 0, 0), Num(north) + " m", new V3(0, 0, 0.55)); spanS.Set(Corner + new V3(0, low.Y, -1.25), atS + new V3(0, low.Y, -1.25), new V3(0, 0, 1), Num(east) + " m", new V3(0.7, 0, 0));
            Ask();
            tryS = Slider("try", "Try a charge on S", -10, 10, 0.5, 0, "µC", () => { trial = tryS.Value; showParts = true; Message = trial == 0 ? "S is neutral, so only P pulls T." : "The purple arrow is the force of S on T for this charge. Can you make the blue arrow the same as the black one?"; });
            tryS.Format = v => v == 0 ? "neutral" : v > 0 ? "positive" : "negative"; tryS.Enabled = () => first.Closed;
            ReadAfter(first, "Force of P on T", () => Num(ByP) + " N"); ReadAfter(charge, "Force of S on T", () => Num(ByS) + " N"); ReadAfter(charge, "Charge on S", () => Charge(side * Size, "µC"));
            Message = "Look at the triangle from above. The black arrow is the net force on T.";
        }

        protected override void Pose(double dt)
        {
            ballP.Charge((int)p); ballT.Charge((int)t); bool known = charge.Closed;
            double q = known && !showParts ? side * Size : trial; ballS.Charge(q == 0 ? 0 : Math.Sign(q) * Math.Max(1, (int)Math.Round(Math.Abs(q))));
            ballS.Name.Text = known && !showParts ? "S  " + Charge(side * Size, "µC") : q == 0 ? "S  ?" : q > 0 ? "S  + ?" : "S  − ?";
            // T is negative: a positive sphere pulls it, and a negative one pushes it away.
            double k = 2.6 / net, fs = K * q * -t * 1e-12 / (east * east), real = side * ByS; var from = Corner + new V3(0, 0.42, 0);
            var north1 = new V3(0, 0, ByP * k); var east1 = new V3(Math.Max(-3, Math.Min(3, fs * k)), 0, 0);
            bool parts = first.Closed && (showParts || known);
            var black = new V3(real * k, 0, ByP * k); given.Show(from, black, true, black * 0.5 + new V3(side * 0.6, 0, 0.5));      // past the tip, clear of S
            forceP.Show(from, north1, parts, new V3(-side * 0.7, 0, 0.1)); forceS.Show(from, east1, parts && q != 0, new V3(Math.Sign(q) * 0.55, 0, -0.42));
            sum.Show(from + new V3(0, 0.05, 0), north1 + east1, parts && !known && q != 0, (north1 + east1) * 0.5 + new V3(Math.Sign(q) * 0.75, 0, 0.25));
        }

        Action See(double at, string say, bool parts = false) => () => { trial = at; tryS.Value = at; showParts = parts; Message = say; };

        void Ask()
        {
            string a = Num(p) + " × 10⁻⁶", b = Num(-t) + " × 10⁻⁶", fp = Num(ByP), fs = Num(ByS), q = Num(Size);
            Questions.Add(ElectrostaticsWords.Coulomb("1.1", See(0, "P and S each exert a force on T. Coulomb's law gives the size of each force.")));
            Questions.Add(first = new Question
            {
                Number = "1.2", Concept = "Force of one charge", Marks = 3, Unit = "N", Ask = "Calculate the magnitude of the electrostatic force that P exerts on T.",
                Answer = () => ByP,
                Slips = { new Slip { Code = "r-not-squared", Value = () => ByP * north, Help = "The distance is squared in Coulomb's law." }, new Slip { Code = "wrong-distance", Value = () => K * p * -t * 1e-12 / (east * east), Help = "That is the distance between S and T. Which distance is between P and T?" } },
                Working = () => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", $"F = (9 × 10⁹)({a})({b})/({Num(north)})²", $"F = {fp} N" },
                Show = See(0, "Look only at P and T. Read their charges and the distance between them."),
                Prove = See(0, "The orange arrow is the force of P on T. P pulls T to the north. Read its size on the scene.", true)
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "Sign from the direction of the net force", Marks = 1, KeepOrder = true, Ask = "Is the charge on S positive or negative?",
                Options = new[] { "Positive", "Negative" }, Right = side > 0 ? 0 : 1,
                Why = side > 0 ? "The net force points north-east. P pulls T north, so S pulls T east. S attracts the negative T, so S is positive." : "The net force points north-west. P pulls T north, so S pushes T west. S repels the negative T, so S is negative.",
                Slips = { new Slip { Option = side > 0 ? 1 : 0, Code = "wrong-side-force", Help = "In which direction must S pull or push T? Remember that T is negative." } },
                Show = See(0, "P exerts a force to the north on T. Which force must S add, to get the black arrow?", true),
                Prove = () => { trial = side * Round(Size, 1); tryS.Value = trial; showParts = true; Message = side > 0 ? "A positive S pulls T to the east. Together with the pull of P this gives a force to the north-east." : "A negative S pushes T to the west. Together with the pull of P this gives a force to the north-west."; }
            });
            Questions.Add(charge = new Question
            {
                Number = "1.4", Concept = "Charge from a net force at a right angle", Marks = 5, Unit = "µC", Ask = "Calculate the magnitude of the charge on S. Give your answer in µC (1 µC = 10⁻⁶ C).",
                Answer = () => Size, Within = 0.03,
                Slips =
                {
                    new Slip { Code = "forces-subtracted", Value = () => (net - ByP) * east * east / (K * -t * 1e-12), Help = "The forces are at right angles. Use Pythagoras, not a subtraction." },
                    new Slip { Code = "net-force-for-one", Value = () => net * east * east / (K * -t * 1e-12), Help = "The net force comes from P and S together. First find the part that comes from S." },
                    new Slip { Code = "wrong-distance", Value = () => ByS * north * north / (K * -t * 1e-12), Help = "Use the distance between S and T." }
                },
                Working = () => new[] { "F<sub>net</sub>² = F<sub>P</sub>² + F<sub>S</sub>²", $"({Num(net)})² = ({fp})² + F<sub>S</sub>²", $"F<sub>S</sub> = {fs} N", $"{fs} = (9 × 10⁹)Q<sub>S</sub>({b})/({Num(east)})²", $"Q<sub>S</sub> = {q} × 10⁻⁶ C = {q} µC" },
                Show = See(0, "The black arrow is the longest side of a right-angled triangle. The force of P is one side. Which side is the force of S?", true),
                Prove = See(0, "The orange and purple arrows are the two sides, and the black arrow is the longest side. Read the charge on S.")
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Number of electrons", Marks = 3, Unit = "× 10¹³ electrons", Ask = "Calculate the number of electrons that were added to S or removed from S to give it this charge. Type only the number that goes before × 10¹³.",
                Answer = () => Electrons / 1e13, Within = 0.03,
                Slips = { new Slip { Code = "divided-upside-down", Value = () => 1e13 / Electrons, Help = "n = Q/e. The answer must be a very large number." } },
                Working = () => new[] { "n = Q/e", $"n = ({q} × 10⁻⁶)/(1,6 × 10⁻¹⁹)", $"n = {Num(Electrons / 1e13)} × 10¹³ electrons {(side > 0 ? "removed from" : "added to")} S" }
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Field from force", Marks = 3, Unit = "× 10⁶ N·C⁻¹", Ask = "Calculate the magnitude of the net electric field at the position of T because of P and S. Type only the number that goes before × 10⁶ N·C⁻¹.",
                Answer = () => net / (-t * 1e-6) / 1e6,
                Slips = { new Slip { Code = "force-times-charge", Value = () => net * -t, Help = "E = F/q: divide the force by the charge that feels it." }, new Slip { Code = "divided-by-other-charge", Value = () => net / p, Help = "Divide by the charge that feels the force. Which sphere is that?" } },
                Working = () => new[] { "E = F/q", $"E = {Num(net)}/({b})", $"E = {Num(net / -t)} × 10⁶ N·C⁻¹" },
                Show = See(0, "The black arrow is the net force on T. The field at that point is the force for each coulomb of charge.")
            });
        }
    }
}
