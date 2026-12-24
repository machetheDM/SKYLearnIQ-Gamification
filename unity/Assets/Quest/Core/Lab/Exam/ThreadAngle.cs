using System;
using static Quest.Text;
using static Quest.Lab.ElectrostaticsField;
using static Quest.Lab.ElectrostaticsText;

namespace Quest.Lab
{
    /// <summary>
    /// A charged sphere on a thread is attracted by a sphere on a stand. The distance between the spheres in the problem is
    /// drawn as 2,6 units, and the thread as 4,1 units.
    /// </summary>
    public class ThreadAngle : ExamProblem
    {
        const double Long = 4.1, First = 2.6, Top = 5.85, HookX = -0.9;
        double fixedQ, hungQ, mass, gap;        // nC, nC (negative), kg, m
        double Weight => mass * G;
        double ForceAt(double r) => K * fixedQ * -hungQ * 1e-18 / (r * r);
        double Force => ForceAt(gap);
        double Theta => Math.Atan(Force / Weight) * 180 / Math.PI;
        double Tension => Math.Sqrt(Force * Force + Weight * Weight);
        double Electrons => -hungQ * 1e-9 / E;

        ElectrostaticsBall r, y; Shape thread, upright, arc; Sign angleName; ElectrostaticsSpan between;
        ElectrostaticsArrow weight, tension, pull, across, upwards;
        LabSlider place; Question sign, body, force, angle, pullT, closer;
        double now, drawnArc = -1; bool parts;      // the distance between the spheres in m

        public override string Id => "exam-thread-angle";
        public override string Title => "A charged sphere pulls a thread aside";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override string Aim => "Three forces keep a charged sphere at rest at the end of a thread. Find the angle of the thread and its tension.";
        public override string[] Problem => new[]
        {
            $"A small sphere Y, with a mass of {Num(mass * 1000)} g, hangs from a beam on a light, inextensible, insulating thread. Y carries a charge of magnitude {Num(-hungQ)} nC.",
            $"Another sphere, R, with a charge of {Charge(fixedQ, "nC")}, is on an insulated stand. When R is brought closer, Y moves towards R and comes to rest at an angle θ with the vertical.",
            $"The centres of the spheres are then at the same height and {Num(gap * 100)} cm apart."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2025 P1, question 7.2", "NSC November 2019 P1, question 7.1", "NSC November 2015 P1, question 7" };
        public override string Model => "The spheres are drawn larger than they are and act as point charges. The stand of R changes its height by itself, so that the two spheres stay level. The arrow of the electrostatic force and its component are drawn to the same scale as the weight.";
        public override string[] DataSheet => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", "F<sub>g</sub> = mg", "n = Q/e", "k = 9,0 × 10⁹ N·m²·C⁻²", "g = 9,8 m·s⁻²", "e = 1,6 × 10⁻¹⁹ C", "1 nC = 10⁻⁹ C" };

        protected override void Build()
        {
            // Try values until the angle is one that can be seen and that is steady when R comes closer.
            do { fixedQ = Random.Next(6, 21); hungQ = -Random.Next(4, 13); mass = 0.0001 * Random.Next(3, 10); gap = 0.01 * Random.Next(3, 7); } while (Theta < 7 || Theta > 12.5 || fixedQ == -hungQ);
            now = gap;
            Scene.Look(0.55, 3.3, 0, 14.8, 6, 5);
            Scene.Add("ElectrostaticsFrame"); Scene.Add("ElectrostaticsHook", HookX, Top);
            r = new ElectrostaticsBall(Scene, "R  " + Charge(fixedQ, "nC")); y = new ElectrostaticsBall(Scene, "Y", false); y.Ball.Tap = r.Ball.Tap = "place";
            thread = Scene.Shape("334155").Tube(new[] { V3.Zero, new V3(0, -Long, 0) }, 0.018, 6); upright = Scene.Shape("64748B", 1, true).Tube(new[] { V3.Zero, new V3(0, -Long * 0.85, 0) }, 0.012, 5);
            thread.At = upright.At = new V3(HookX, Top, 0);
            arc = Scene.Shape("0F172A", 1, true); arc.At = thread.At; angleName = Scene.Label("θ", 0, 0, 0, 0.36);
            between = new ElectrostaticsSpan(Scene);
            weight = new ElectrostaticsArrow(Scene, "Fg", "B45309"); tension = new ElectrostaticsArrow(Scene, "T", "2563EB"); pull = new ElectrostaticsArrow(Scene, "FE", "047857");
            across = new ElectrostaticsArrow(Scene, "T sin θ", "60A5FA", 0.04, 0.3); upwards = new ElectrostaticsArrow(Scene, "T cos θ", "60A5FA", 0.04, 0.3);
            Ask();
            place = Slider("place", "Distance between the centres of R and Y", gap * 0.9, gap * 1.6, gap / 100, gap, "cm", () => { if (place.Value < gap * 0.999 && !closer.Closed) { place.Value = gap; Message = "Answer question 1.6 before you bring R closer than this."; } now = place.Value; parts = false; });
            place.Format = v => Num(v * 100, 1) + " cm";
            ReadAfter(force, "Electrostatic force", () => Sci(ForceAt(now)) + " N"); ReadAfter(angle, "Angle θ", () => Num(Turn, 2) + "°"); ReadAfter(pullT, "Tension", () => Sci(Math.Sqrt(Weight * Weight + ForceAt(now) * ForceAt(now))) + " N");
            Message = "Move R away from Y and back. Watch the thread.";
        }

        double Turn => Math.Atan(ForceAt(now) / Weight) * 180 / Math.PI;

        protected override void Pose(double dt)
        {
            double turn = Turn, a = turn * Math.PI / 180, all = Long + y.Radius; var hook = new V3(HookX, Top, 0);
            var atY = hook + new V3(Math.Sin(a), -Math.Cos(a), 0) * all; var atR = atY + new V3(now / gap * First, 0, 0);
            thread.Turn = new V3(0, 0, turn); y.Put(atY, -0.6, -0.45); y.Ball.Turn = thread.Turn; r.Put(atR, 0.85);
            r.Charge((int)Math.Round(fixedQ / 2)); if (sign.Closed) y.Charge((int)Math.Round(hungQ / 2)); else y.Charge(0);
            y.Name.Text = "Y  " + (sign.Closed ? Charge(hungQ, "nC") : Num(-hungQ) + " nC?");
            y.Name.At = atY + new V3(-1.05, -0.42, 0);

            if (Math.Abs(turn - drawnArc) > 0.05)
            {
                drawnArc = turn; var bend = new V3[9]; for (int i = 0; i < 9; i++) { double t = a * i / 8; bend[i] = new V3(Math.Sin(t), -Math.Cos(t), 0) * (Long * 0.62); }
                arc.Tube(bend, 0.02, 5);
            }
            angleName.At = hook + new V3(-0.32, -Long * 0.62 + 0.1, 0);
            between.Set(new V3(atY.X, 0.45, -0.65), new V3(atR.X, 0.45, -0.65), V3.Up, Num(now * 100, 1) + " cm");

            const double Scale = 1.9; bool on = body.Closed; double fe = Scale * Math.Tan(a);
            weight.Show(atY, new V3(0, -Scale, 0), on, new V3(0.42, -0.35, 0)); pull.Show(atY + new V3(0, 0, -0.42), new V3(fe + 0.36, 0, 0), on, new V3(0.32, 0.4, 0));
            tension.Show(atY, new V3(-Math.Sin(a), Math.Cos(a), 0) * (Scale / Math.Cos(a)), on, new V3(0.36, 0.25, 0));
            bool split = on && parts && pullT.Closed; across.Show(atY + new V3(0, Scale, -0.02), new V3(-fe, 0, 0), split, new V3(-0.7, 0.2, 0)); upwards.Show(atY + new V3(0, 0, -0.42), new V3(0, Scale, 0), split, new V3(0.75, -0.3, 0));
        }

        Action See(double at, string say, bool split = false) => () => { now = at; place.Value = at; parts = split; Message = say; };

        void Ask()
        {
            string a = Num(fixedQ) + " × 10⁻⁹", b = Num(-hungQ) + " × 10⁻⁹", d = Num(gap), f = Sci(Force), w = Sci(Weight);
            Questions.Add(sign = new Question
            {
                Number = "1.1", Concept = "Sign of the charge", Marks = 1, KeepOrder = true, Ask = "Is the charge on sphere Y positive or negative?",
                Options = new[] { "Positive", "Negative" }, Right = 1, Why = "Y moves towards R, so they attract each other. Unlike charges attract, and R is positive.",
                Slips = { new Slip { Option = 0, Code = "like-charges-attract", Help = "Did Y move towards R or away from R?" } },
                Show = See(gap, "The thin grey line is vertical. To which side does the thread hang?")
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Number of electrons", Marks = 3, Unit = "× 10¹⁰ electrons", Ask = "Y was neutral before it was charged. Calculate the number of electrons that were added to Y or removed from Y. Type only the number that goes before × 10¹⁰.",
                Answer = () => Electrons / 1e10,
                Slips = { new Slip { Code = "used-other-charge", Value = () => fixedQ * 1e-9 / E / 1e10, Help = "That is for the charge on R." }, new Slip { Code = "divided-upside-down", Value = () => 1e10 / Electrons, Help = "n = Q/e. The answer must be a very large number." } },
                Working = () => new[] { "n = Q/e", $"n = ({b})/(1,6 × 10⁻¹⁹)", $"n = {Num(Electrons / 1e10)} × 10¹⁰ electrons" }
            });
            Questions.Add(body = new Question
            {
                Number = "1.3", Concept = "Free-body diagram", Marks = 3, Ask = "Draw a labelled free-body diagram of sphere Y on paper. Then choose every statement that is true of your diagram.",
                Options = new[] { "The electrostatic force points horizontally towards R", "The weight points vertically down", "The tension points along the thread, towards the beam", "The tension points vertically up", "There is a force from Y towards the left that balances R" },
                Rights = new[] { 0, 1, 2 }, Why = "Three forces act on Y: weight, tension and the electrostatic force. Together they are zero, because Y is at rest.",
                Slips =
                {
                    new Slip { Option = 3, Code = "tension-vertical", Help = "A thread can only pull along itself. Is this thread vertical?" },
                    new Slip { Option = 4, Code = "invented-force", Help = "Every force needs an object that exerts it. Which object pulls Y to the left? Look at the thread." }
                },
                Show = See(gap, "Look at Y. Which objects pull it, and in which directions?"),
                Prove = See(gap, "These are the three forces on Y: weight Fg, tension T and the electrostatic force FE.")
            });
            Questions.Add(force = new Question
            {
                Number = "1.4", Concept = "Coulomb's law", Marks = 3, Unit = "× 10⁻⁴ N", Ask = "Calculate the magnitude of the electrostatic force that R exerts on Y. Type only the number that goes before × 10⁻⁴ N.",
                Answer = () => Force * 1e4,
                Slips = { new Slip { Code = "r-not-squared", Value = () => Force * gap * 1e4, Help = "The distance is squared in Coulomb's law." }, new Slip { Code = "cm-not-m", Value = () => Force, Help = "Change the distance to metres." } },
                Working = () => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", $"F = (9 × 10⁹)({a})({b})/({d})²", $"F = {Num(Force * 1e4)} × 10⁻⁴ N" },
                Show = See(gap, "Read both charges and the distance between the centres. Change nC to C, and cm to m."),
                Prove = See(gap, "Read the electrostatic force on the scene.")
            });
            Questions.Add(angle = new Question
            {
                Number = "1.5.1", Concept = "Angle of the thread", Marks = 4, Unit = "degrees", Ask = "Calculate the angle θ.",
                Answer = () => Theta, Within = 0.025,
                Slips =
                {
                    new Slip { Code = "tan-upside-down", Value = () => 90 - Theta, Help = "That is the angle with the horizontal. θ is the angle with the vertical." },
                    new Slip { Code = "calculator-in-radians", Value = () => Theta * Math.PI / 180, Help = "Set your calculator to degrees." }
                },
                Working = () => new[] { "Y is at rest: T sin θ = F<sub>E</sub> and T cos θ = mg", "tan θ = F<sub>E</sub>/mg", $"tan θ = ({f})/[({Sci(mass)})(9,8)]", $"θ = {Num(Theta)}°" },
                Show = See(gap, "Think of the tension as two parts. The vertical part balances the weight, and the horizontal part balances the electrostatic force."),
                Prove = See(gap, "Read the angle on the scene.")
            });
            Questions.Add(pullT = new Question
            {
                Number = "1.5.2", Concept = "Tension", Marks = 3, Unit = "× 10⁻³ N", Ask = "Calculate the magnitude of the tension in the thread. Type only the number that goes before × 10⁻³ N.",
                Answer = () => Tension * 1e3, Within = 0.01,
                Slips = { new Slip { Code = "forces-added", Value = () => (Force + Weight) * 1e3, Help = "The two forces are at right angles. Use Pythagoras or the angle." }, new Slip { Code = "component-upside-down", Value = () => Weight * Math.Cos(Theta * Math.PI / 180) * 1e3, Help = "The tension is the longest side of the triangle, so it is larger than the weight." } },
                Working = () => new[] { "T cos θ = mg", $"T cos {Num(Theta)}° = {w}", $"T = {Num(Tension * 1e3)} × 10⁻³ N", $"Or: T² = ({f})² + ({w})²" },
                Show = See(gap, "The electrostatic force and the weight are at right angles. The tension balances both of them."),
                Prove = See(gap, "The light blue arrows are the two parts of T. One is as long as Fg and the other as long as FE.", true)
            });
            Questions.Add(closer = new Question
            {
                Number = "1.6", Concept = "R comes closer", Marks = 2, Ask = "R is moved a little closer to Y. What happens to the angle θ and to the tension when Y is at rest again?",
                Options = new[] { "Both increase, because the electrostatic force is larger at a smaller distance", "θ increases and the tension stays the same, because the weight does not change", "θ increases and the tension decreases, because R now holds Y", "Both stay the same, because the charges do not change" },
                Why = "F is inversely proportional to r², so F<sub>E</sub> increases. The horizontal part of T must increase too, while the vertical part still equals the weight. So θ and T increase.",
                Slips =
                {
                    new Slip { Option = 1, Code = "tension-equals-weight", Help = "The tension balances the weight and the electrostatic force together." },
                    new Slip { Option = 2, Code = "horizontal-force-lifts", Help = "The electrostatic force is horizontal. Can it carry some of the weight?" },
                    new Slip { Option = 3, Code = "distance-ignored", Help = "Look at Coulomb's law. What else than the charges decides the force?" }
                },
                Show = See(gap * 1.55, "R is far away now. Move it back to its place with the slider. What happens to the thread? What would happen even closer?"),
                Prove = See(gap * 0.9, "R is closer. Read the angle and the tension, and compare them with your answers.")
            });
        }
    }
}
