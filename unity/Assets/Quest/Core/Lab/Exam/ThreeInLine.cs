using System;
using static Quest.Text;
using static Quest.Lab.ElectrostaticsField;
using static Quest.Lab.ElectrostaticsText;

namespace Quest.Lab
{
    /// <summary>
    /// A positive sphere X lies on a rough mat between two fixed negative spheres, Y and Z. The distance between Y and Z is
    /// drawn as 7 units.
    /// </summary>
    public class ThreeInLine : ExamProblem
    {
        const double Wide = 7, Go = 1.4, Hold = 4.4, Back = 5.8; const string OfY = "EA580C", OfZ = "7C3AED";
        double qx, qy, qz, left, right, given;  // µC (X positive, Y and Z negative), m from X to Y and to Z, N·C⁻¹ of X at Y
        double Left => Math.Sqrt(K * qx * 1e-6 / given);
        double ByY(double x, double y, double r) => K * Math.Abs(x * y) * 1e-12 / (r * r);
        double FromY => ByY(qx, qy, left);
        double FromZ => ByY(qx, qz, right);
        double Net => Math.Abs(FromZ - FromY);
        bool ToRight => FromZ > FromY;
        double Shared => (qx + qy) / 2;
        double Moved => Math.Abs(qx - Shared) * 1e-6 / E;

        ElectrostaticsBall x, y, z; ElectrostaticsArrow pullY, pullZ, net, rub; ElectrostaticsSpan spanY, spanZ; Shape mark;
        LabSlider place; Question distance, directions, sum, friction, share, count, force;
        double at, clock, seen; bool touched;   // X in m from Y

        public override string Id => "exam-three-in-line";
        public override string Title => "Three charged spheres in a line";
        public override string Topic => "Electrostatics";
        public override string Subject => "Physics";
        public override string Aim => "Two charges pull a sphere in opposite directions, and friction keeps it at rest. Then two spheres share their charge.";
        public override string[] Problem => new[]
        {
            $"Three small identical metal spheres, Y, X and Z, are in a straight line on a horizontal, insulating mat. Their charges are {Charge(qy, "µC")}, {Charge(qx, "µC")} and {Charge(qz, "µC")}. Y and Z are fixed. X can move, but it stays at rest at point A.",
            $"The electric field that X alone makes at the position of Y has a magnitude of {Sci(given)} N·C⁻¹. The distance between the centres of X and Z is {Num(right)} m.",
            "Later, X is held at A while Y is moved until it touches X. Y is then put back in its first position."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P1, question 7", "NSC November 2021 P1, question 7.2", "NSC November 2014 P1, question 7" };
        public override string Model => "The spheres are drawn much larger than they are and act as point charges. The mat is rough enough to keep X at rest at A. When you move X yourself, a hand that you don't see holds it.";
        public override string[] DataSheet => new[] { "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", "E = kQ/r²", "n = Q/e", "k = 9,0 × 10⁹ N·m²·C⁻²", "e = 1,6 × 10⁻¹⁹ C", "1 µC = 10⁻⁶ C" };

        protected override void Build()
        {
            do
            {
                int a = Random.Next(2, 7), b = Random.Next(2, 9), c = Random.Next(2, 8); qx = a * 0.1; qy = -b * 0.1; qz = -c * 0.1; left = 0.01 * Random.Next(4, 9); right = 0.01 * Random.Next(4, 9);
                if ((a + b) % 2 != 0 || a == b) left = 0;       // the shared charge must be easy to write, and not zero
            } while (left == 0 || left == right || Net < 0.1 || Net > 1.2 || Math.Min(FromY, FromZ) / Math.Max(FromY, FromZ) < 0.25);
            given = Round(K * qx * 1e-6 / (left * left), 3); at = left;
            Scene.Look(0, 0.75, 0, 13.6, 4, 28);
            Scene.Add("ElectrostaticsMat");
            y = new ElectrostaticsBall(Scene, "", false); x = new ElectrostaticsBall(Scene, "", false); z = new ElectrostaticsBall(Scene, "", false);
            pullY = new ElectrostaticsArrow(Scene, "F by Y", OfY); pullZ = new ElectrostaticsArrow(Scene, "F by Z", OfZ); net = new ElectrostaticsArrow(Scene, "net F", "0F172A", 0.075); rub = new ElectrostaticsArrow(Scene, "friction", "B45309", 0.075);
            spanY = new ElectrostaticsSpan(Scene); spanZ = new ElectrostaticsSpan(Scene);
            double u = Wide / (left + right); var a0 = new V3(-Wide / 2 + left * u, 0.07, -0.62); mark = Scene.Shape("FACC15", 1, true).Ring(0.05, 0.11); mark.At = a0; Scene.Label("A", a0.X, a0.Y, a0.Z - 0.3, 0.32);
            Ask();
            double least = 1.1 / u, most = left + right - 1.1 / u;
            place = Slider("place", "Hold X at another place", least, most, (most - least) / 100, left, "", () => { at = place.Value; Message = Math.Abs(at - left) < 1e-9 ? "X is at A." : directions.Closed ? "You hold X at another place. Compare the forces of Y and Z. Which one is larger, and why?" : "You hold X at another place. Press the button to put it back at A."; });
            place.Format = v => Math.Abs(v - left) < 1e-9 ? "at A" : v < left ? "closer to Y" : "closer to Z"; place.Enabled = () => !Busy && !touched;
            var back = Button("back", "Put X at A, with the first charges", () => { First(); Message = "X is at A, and the spheres have their first charges."; });
            back.Enabled = () => !Busy && (touched || Math.Abs(at - left) > 1e-9);
            var touch = Button("touch", "Let Y touch X", () => { First(); clock = 1e-6; Message = "Y moves to X, touches it and goes back."; }); touch.Enabled = () => share.Closed && !Busy;
            ReadAfter(sum, "Force by Y", () => Busy ? "–" : touched ? force.Closed ? Num(ByY(Shared, Shared, left)) + " N" : "?" : Num(ByY(qx, qy, at)) + " N"); ReadAfter(sum, "Force by Z", () => Busy || touched ? "–" : Num(ByY(qx, qz, left + right - at)) + " N");
            ReadAfter(friction, "Friction on X", () => Busy || touched || Math.Abs(at - left) > 1e-9 ? "–" : Num(Net) + " N");
            Message = "X is at rest at A. Which spheres pull it, and in which directions?";
        }

        bool Busy => clock > 0 && clock < Back;
        void First() { clock = 0; touched = false; at = left; place.Value = left; }

        protected override void Pose(double dt)
        {
            if (Busy) { clock = Math.Min(Back, clock + dt); if (clock >= Back) touched = true; }
            double u = Wide / (left + right), level = 0.06 + x.Radius, near = !Busy ? 0 : clock < Go ? clock / Go : clock < Hold ? 1 : (Back - clock) / (Back - Hold); near = near * near * (3 - 2 * near);
            var atX = new V3(-Wide / 2 + at * u, level, 0); var home = new V3(-Wide / 2, level, 0); var atY = V3.Lerp(home, atX - new V3(2 * x.Radius, 0, 0), near); var atZ = new V3(Wide / 2, level, 0);
            double mixed = touched ? 1 : !Busy ? 0 : Math.Min(1, Math.Max(0, (clock - Go - 0.3) / 1.4)); bool still = !Busy, home1 = still && Math.Abs(at - left) < 1e-9;
            y.Put(atY, 0.95, -0.7 * near); x.Put(atX, 0.95, 0.6 * near); z.Put(atZ, 0.95);
            int Tenths(double q) => (int)Math.Round(q * 10); x.Charge(Tenths(qx + (Shared - qx) * mixed)); y.Charge(Tenths(qy + (Shared - qy) * mixed)); z.Charge(Tenths(qz));
            string now = share.Closed ? Charge(Shared, "µC") : "?"; y.Name.Text = "Y  " + (mixed >= 1 ? now : Charge(qy, "µC")); x.Name.Text = "X  " + (mixed >= 1 ? now : Charge(qx, "µC")); z.Name.Text = "Z  " + Charge(qz, "µC");

            spanY.Visible = spanZ.Visible = home1; double low = 0.12;
            spanY.Set(new V3(-Wide / 2, low, -1.35), new V3(atX.X, low, -1.35), V3.Up, distance.Closed ? Num(left) + " m" : "r = ?"); spanZ.Set(new V3(atX.X, low, -1.35), new V3(Wide / 2, low, -1.35), V3.Up, Num(right) + " m");

            double k = 1.75 / Math.Max(FromY, FromZ), fy = Math.Min(2.6, ByY(qx, qy, at) * k), fz = Math.Min(2.6, ByY(qx, qz, left + right - at) * k); bool forces = still && !touched && directions.Closed;
            pullY.Show(atX + new V3(-0.3, 0, -0.1), new V3(-fy, 0, 0), forces, new V3(-0.3, 0.36, 0)); pullZ.Show(atX + new V3(0.3, 0, -0.1), new V3(fz, 0, 0), forces, new V3(0.3, 0.36, 0));
            net.Show(atX + new V3(0, 1.65, 0), new V3(fz - fy, 0, 0), forces && sum.Closed, new V3(0, 0.42, 0));
            rub.Show(atX + new V3(0, -level + 0.1, -0.45), new V3(fy - fz, 0, 0), forces && home1 && friction.Closed, new V3((fy - fz) * 0.5 + Math.Sign(fy - fz) * 0.65, 0, 0));

            Scene.Dots.Clear(); seen += dt;
            if (count.Closed && Busy && clock > Go && clock < Hold) for (int i = 0; i < 9; i++)
            {
                // Electrons go from Y, which has too many, to X, which has too few.
                double t = (seen * 0.55 + i / 9.0) % 1; Scene.Dots.Add(new Dot { At = V3.Lerp(atY, atX, 0.5) + new V3((t - 0.5) * 1.5, 0.3 * Math.Sin(i * 2.4) * Math.Sin(Math.PI * t), -0.45), Size = 0.07, Alpha = 1, Colour = "1D4ED8", Bright = true });
            }
        }

        Action See(string say) => () => { First(); Message = say; };
        // The spheres show their new signs after the contact, so it is not played before question 1.5 is answered.
        Action Touch(string say) => () => { First(); if (share.Closed) clock = 1e-6; Message = share.Closed ? say : "Answer question 1.5 first. Then you can see the spheres touch here."; };

        void Ask()
        {
            string X = Num(qx) + " × 10⁻⁶", Y = Num(-qy) + " × 10⁻⁶", Z = Num(-qz) + " × 10⁻⁶", way = ToRight ? "right" : "left", other = ToRight ? "left" : "right";
            double before = Math.Abs(qx * qy), after = Shared * Shared; bool down = after < before;
            Questions.Add(distance = new Question
            {
                Number = "1.1", Concept = "Distance from the field", Marks = 3, Unit = "m", Ask = "Calculate the distance between the centres of X and Y.",
                Answer = () => Left,
                Slips = { new Slip { Code = "no-square-root", Value = () => Left * Left, Help = "This is r². Take the square root." }, new Slip { Code = "used-charge-of-y", Value = () => Math.Sqrt(K * -qy * 1e-6 / given), Help = "Which sphere makes this field?" } },
                Working = () => new[] { "E = kQ/r²", $"{Sci(given)} = (9 × 10⁹)({X})/r²", $"r = {Num(Left)} m" },
                Show = See("X makes the field that is given. Use the charge on X, and the distance r from X to Y."), Prove = See("Read the distance between Y and X in the scene.")
            });
            Questions.Add(directions = new Question
            {
                Number = "1.2", Concept = "Directions of the forces", Marks = 2, Ask = "What are the directions of the electrostatic forces that Y and Z exert on X?",
                Options = new[] { "Y pulls X to the left, and Z pulls X to the right", "Y pushes X to the right, and Z pushes X to the left", "Both forces are to the left", "Both forces are to the right" },
                Why = "X is positive, and Y and Z are both negative. Unlike charges attract, so each sphere pulls X towards itself.",
                Slips = { new Slip { Option = 1, Code = "like-charges-attract", Help = "Look at the signs. Do X and Y attract or repel each other?" }, new Slip { Option = 2, Code = "one-force-reversed", Help = "Look at X and Z again. They have different signs." }, new Slip { Option = 3, Code = "one-force-reversed", Help = "Look at X and Y again. They have different signs." } },
                Show = See("Look at the plus and minus signs. Think first about X and Y only, and then about X and Z only."), Prove = See("Each negative sphere pulls X towards itself.")
            });
            Questions.Add(sum = new Question
            {
                Number = "1.3", Concept = "Net force in a line", Marks = 5, Unit = "N", Ask = "Calculate the magnitude of the net electrostatic force on X at point A.",
                Answer = () => Net, Within = 0.03, WithinAmount = 0.006,
                Slips =
                {
                    new Slip { Code = "forces-added", Value = () => FromY + FromZ, Help = "The two forces have opposite directions. Give them different signs." },
                    new Slip { Code = "only-one-force", Value = () => FromY, Help = "That is the force by Y. Z also pulls X." }, new Slip { Code = "only-one-force", Value = () => FromZ, Help = "That is the force by Z. Y also pulls X." }
                },
                Working = () => new[]
                {
                    "F = kQ<sub>1</sub>Q<sub>2</sub>/r²", $"F<sub>Y on X</sub> = (9 × 10⁹)({X})({Y})/({Num(left)})² = {Num(FromY, 3)} N left", $"F<sub>Z on X</sub> = (9 × 10⁹)({X})({Z})/({Num(right)})² = {Num(FromZ, 3)} N right",
                    $"F<sub>net</sub> = {Num(Math.Max(FromY, FromZ), 3)} − {Num(Math.Min(FromY, FromZ), 3)} = {Num(Net)} N to the {way}"
                },
                Show = See("Calculate each force separately. The two arrows show the forces, and their lengths show which one is larger."), Prove = See("The black arrow is the difference between the orange arrow and the purple arrow.")
            });
            Questions.Add(friction = new Question
            {
                Number = "1.4", Concept = "Friction keeps it at rest", Marks = 2, Ask = "X stays at rest. What is the frictional force on X?",
                Options = new[] { $"{Num(Net)} N to the {other}", $"{Num(Net)} N to the {way}", "Zero, because X does not move", $"Larger than {Num(Net)} N, to the {other}" },
                Why = "X is at rest, so the net force of all the forces on it is zero. Friction must be as large as the net electrostatic force and have the opposite direction.",
                Slips =
                {
                    new Slip { Option = 1, Code = "friction-with-net-force", Help = "Two forces in the same direction can't cancel." }, new Slip { Option = 2, Code = "no-motion-no-friction", Help = "Without friction, what would the net electrostatic force do to X?" },
                    new Slip { Option = 3, Code = "larger-to-stop", Help = "Then the net force would not be zero, and X would start to move." }
                },
                Show = See("The electrostatic forces don't cancel, but X does not move. Which other horizontal force acts on it?"), Prove = See("The brown arrow is friction. It is as long as the black arrow and has the opposite direction.")
            });
            Questions.Add(share = new Question
            {
                Number = "1.5", Concept = "Charge after contact", Marks = 2, Unit = "µC", Ask = "Y touches X and is put back. Calculate the new charge on each of these two spheres. Give the sign as well.",
                Answer = () => Shared,
                Slips = { new Slip { Code = "sign-of-shared-charge", Value = () => -Shared, Help = "Check the sign. Which of the two charges was larger?" }, new Slip { Code = "signs-ignored", Value = () => (qx - qy) / 2, Help = "Add the charges with their signs." }, new Slip { Code = "not-divided", Value = () => qx + qy, Help = "This is the total charge. Two identical spheres share it." } },
                Working = () => new[] { "Q = (Q<sub>1</sub> + Q<sub>2</sub>)/2", $"Q = ({Charge(qx, "").Trim()} + ({Num(qy)}))/2", $"Q = {Charge(Shared, "µC")}" },
                Show = See("Count the signs on X and Y. Plus and minus charges cancel, and the spheres share what is left."), Prove = Touch("The two spheres have the same sign and the same number of signs when Y is back.")
            });
            Questions.Add(count = new Question
            {
                Number = "1.6", Concept = "Number of electrons that moved", Marks = 3, Unit = "× 10¹² electrons", Ask = "Calculate the number of electrons that moved from Y to X during the contact. Type only the number that goes before × 10¹².",
                Answer = () => Moved / 1e12,
                Slips = { new Slip { Code = "used-final-charge", Value = () => Math.Abs(Shared) * 1e-6 / E / 1e12, Help = "Use the change in the charge of one sphere, not its final charge." }, new Slip { Code = "all-of-the-charge", Value = () => -qy * 1e-6 / E / 1e12, Help = "Y did not lose all its charge. How much did its charge change?" } },
                Working = () => new[] { $"ΔQ of X = {Num(Shared)} − {Num(qx)} = {Num(Shared - qx)} µC", "n = ΔQ/e", $"n = ({Num(qx - Shared)} × 10⁻⁶)/(1,6 × 10⁻¹⁹)", $"n = {Num(Moved / 1e12)} × 10¹² electrons" },
                Show = Touch("The charge on X changes while the spheres touch. By how much does it change?"), Prove = Touch("The blue dots are electrons. They move from Y, which is negative, to X.")
            });
            Questions.Add(force = new Question
            {
                Number = "1.7", Concept = "Force after contact", Marks = 2, Ask = "Y is back in its first position. How does the magnitude of the force that X exerts on Y compare with its value before the contact?",
                Options = new[]
                {
                    down ? "It decreases, because the product of the two charges is smaller" : "It increases, because the product of the two charges is larger", down ? "It increases, because the spheres now repel each other" : "It decreases, because the spheres now repel each other",
                    "It remains the same, because the distance is the same", "It becomes zero, because the charges cancelled"
                },
                Why = $"The distance is the same. The product of the magnitudes was {Num(qx)} × {Num(-qy)}, and is now {Num(Math.Abs(Shared))} × {Num(Math.Abs(Shared))}. The force is attractive before and repulsive after.",
                Slips =
                {
                    new Slip { Option = 1, Code = "direction-for-magnitude", Help = "The direction changes, but the question is about the size of the force." }, new Slip { Option = 2, Code = "charge-ignored", Help = "The distance is the same. Are the charges the same?" },
                    new Slip { Option = 3, Code = "all-charge-cancelled", Help = "The two charges were not equal, so some charge is left." }
                },
                Show = Touch("Compare the number of signs on X and Y before and after the contact."), Prove = () => { First(); touched = true; clock = 0; Message = "Read the force by Y now. Put the first charges back to compare."; }
            });
        }
    }
}
