using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, Paper 2, Euclidean geometry. A triangular steel frame ABC holds a shade net. A bar DE joins the midpoints of AB and
    /// AC, and a support EF is welded parallel to AB, with F on BC. The learner gives the reasons for DE ∥ BC, for F being the
    /// midpoint of BC and for BDEF being a parallelogram, then works out x, two angles and a perimeter.
    /// </summary>
    public class ShadeFrame10 : MathsProblem, IGrade10
    {
        int s1, x1, r1, t1, angB, angC, ab, ac; bool showF, showSmall; string sayDE = "", sayBC = "";
        EuclidBoard board; EuclidPin A, B, C, D, E, F; EuclidBand prop, small; EuclidAngle atE, atAED; EuclidLength lenDE, lenBC; EuclidMark[] arrowsDE, arrowsEF;
        Question xQ;

        public override string Id => "exam-g10-euclid-shade-frame";
        public override string Title => "The shade frame";
        public override string Topic => "Euclidean geometry";
        public override string Aim => "A triangular frame has a bar between two midpoints and a support parallel to one side. Give the reasons, then work out lengths and angles.";
        int BC => s1 * x1 + t1; int DE => 2 * x1 + r1;
        string DEx => Sum((2, "x"), (r1, "")); string BCx => Sum((s1, "x"), (t1, ""));
        public override string[] Problem => new[]
        {
            "A welder in Kimberley makes a triangular steel frame ABC for a shade net over a car park.",
            $"A bar DE joins D, the midpoint of AB, and E, the midpoint of AC. DE = `{DEx}` and BC = `{BCx}`, in centimetres.",
            $"A support EF is welded parallel to AB, with F on BC. `hat(B) = {angB}°` and `hat(C) = {angC}°`. AB = {ab} cm and AC = {ac} cm."
        };
        public override string[] PastPapers => new[] { "GP November 2022 Grade 10 P2 (the midpoint theorem)", "EC November 2019 Grade 10 P2 (the midpoint theorem and a parallelogram)", "NW November 2024 Grade 10 P2 (the midpoint theorem)" };
        public override string Model => "The bars are drawn as lines, without thickness.";
        public override string[] DataSheet => new[] { "Give a reason for each statement." };

        protected override void Build()
        {
            do { s1 = Random.Next(2) == 0 ? 1 : 3; x1 = 6 + Random.Next(10); r1 = Random.Next(13) - 4; t1 = 2 * (2 * x1 + r1) - s1 * x1; } while (DE < 12 || t1 == 2 * r1 || BC > 90);
            do { angB = 45 + Random.Next(26); angC = 40 + Random.Next(31); } while (180 - angB - angC < 40 || angB == angC);
            double sa = Math.Sin((180 - angB - angC) * Math.PI / 180); ab = 2 * (int)Math.Round(BC * Math.Sin(angC * Math.PI / 180) / sa / 2); ac = 2 * (int)Math.Round(BC * Math.Sin(angB * Math.PI / 180) / sa / 2);
            Scene.Room = "EuclidClassroom";
            board = new EuclidBoard(Scene, -6.1, 6.1, -5.3, 5.3) { Top = 62, Bottom = 58 };
            A = board.Pin("A", 0, 4); B = board.Pin("B", -5, -4); C = board.Pin("C", 5, -4);
            D = board.OnLine(A, B, "D", 50); D.Share = true; E = board.OnLine(A, C, "E", 50); E.Share = true; F = board.OnLine(B, C, "F", 50); F.Share = true;
            board.Band(EuclidBoard.Ink, B, A, C, B); board.Band(EuclidBoard.Red, D, E); prop = board.Band(EuclidBoard.Blue, E, F); small = board.Band(EuclidBoard.Green, E, F, C, E); small.Line.Pixels = 6;
            board.Angle(A, B, C, EuclidBoard.Green, () => $"{angB}°"); board.Angle(A, C, B, EuclidBoard.Purple, () => $"{angC}°"); atE = board.Angle(D, E, F, EuclidBoard.Amber, () => "?"); atAED = board.Angle(A, E, D, EuclidBoard.Pink, () => "?");
            lenDE = board.Length(D, E, () => sayDE, EuclidBoard.Red); lenBC = board.Length(B, C, () => sayBC, EuclidBoard.Ink); lenBC.Other = true;
            board.Equal(A, D); board.Equal(D, B); board.Equal(A, E, 2); board.Equal(E, C, 2); arrowsDE = new[] { board.Parallel(D, E), board.Parallel(B, C) }; arrowsEF = new[] { board.Parallel(E, F, 2, EuclidBoard.Blue), board.Parallel(B, A, 2, EuclidBoard.Blue) };
            Ask();
            Formula = () => xQ.Closed ? $"DE = {DE} cm and BC = {BC} cm" : $"DE = `{DEx}` and BC = `{BCx}`";
            Message = "D and E are midpoints. What does that tell you about DE and BC?";
        }

        protected override void Pose(double dt)
        {
            double rb = angB * Math.PI / 180, rc = angC * Math.PI / 180, ax = 10 * Math.Tan(rc) / (Math.Tan(rb) + Math.Tan(rc)), ay = ax * Math.Tan(rb), s = Math.Min(1, 8.6 / ay);
            B.To(-5 * s, -4.2); C.To(5 * s, -4.2); A.To((-5 + ax) * s, -4.2 + ay * s); D.Place(); E.Place(); F.Place();
            F.Visible = prop.Visible = showF; foreach (var m in arrowsEF) m.Visible = showF; small.Visible = showSmall; atE.Visible = showF; atAED.Visible = !showF;
            lenDE.Visible = sayDE != ""; lenBC.Visible = sayBC != ""; foreach (var m in arrowsDE) m.Visible = !showF;
            board.Update();
        }

        void Clear() { showF = showSmall = false; sayDE = sayBC = ""; }
        Action Look(string say, Action also = null) => () => { Clear(); also?.Invoke(); Message = say; };

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "The reason for a parallel line", Marks = 1, Level = 1, Ask = "Which reason proves that `DE || BC`?",
                Options = new[] { R.Midpt, R.ThroughMidpt, R.Corresp("DE ∥ BC"), R.ConverseParmParallel },
                Slips = { new Slip { Option = 1, Code = "converse-instead", Help = "That is the converse. It starts with a line that you already know is parallel." }, new Slip { Option = 2, Code = "assumed-parallel", Help = "That reason starts with DE ∥ BC, but that is what you must prove." } },
                Why = $"D and E are midpoints, so the reason is \"{R.Midpt}\".", Show = Look("Only the midpoints are given. The marks show the equal parts of AB and AC.")
            });
            Questions.Add(xQ = new Question
            {
                Number = "1.2", Concept = "The midpoint theorem with an unknown", Marks = 3, Level = 3, Ask = "Calculate the value of `x`.", Reply = Reply.Exact(x1.ToString()),
                Slips = { new Slip { Code = "bar-equals-base", Typed = () => Num((double)(t1 - r1) / (2 - s1)), Help = "DE is not as long as BC. What does the midpoint theorem say about its length?" } },
                Working = () => new[] { $"`DE = 1/2 BC` ({R.Midpt})", $"`2({DEx}) = {BCx}`", $"`x = {x1}`" },
                Show = Look("DE joins the midpoints, so how long is it compared with BC?", () => { sayDE = $"`{DEx}`"; sayBC = $"`{BCx}`"; }),
                Prove = Look($"With x = {x1}, DE = {DE} cm and BC = {BC} cm: DE is half of BC.", () => { sayDE = $"{DE} cm"; sayBC = $"{BC} cm"; })
            });
            Questions.Add(new Question
            {
                Number = "1.3", Concept = "The converse of the midpoint theorem", Marks = 1, Level = 2, Ask = "Which reason proves that F is the midpoint of BC?",
                Options = new[] { R.ThroughMidpt, R.Midpt, R.ParmDiags, R.Given },
                Slips = { new Slip { Option = 1, Code = "theorem-instead", Help = "The midpoint theorem starts with two midpoints. Here you know one midpoint, E, and a parallel line EF." }, new Slip { Option = 3, Code = "not-given", Help = "F is not given as a midpoint. Which theorem makes it one?" } },
                Why = $"EF goes through E, the midpoint of AC, and is parallel to AB: \"{R.ThroughMidpt}\".", Show = Look("EF starts at the midpoint E and is parallel to AB. Where does it meet BC?", () => showF = true)
            });
            Questions.Add(new Question
            {
                Number = "1.4", Concept = "Prove a parallelogram", Marks = 1, Level = 2, Ask = "Which reason proves that BDEF is a parallelogram?",
                Options = new[] { R.ConverseParmParallel, R.ParmSides, R.ConverseParmDiags, R.Midpt },
                Slips = { new Slip { Option = 1, Code = "property-not-test", Help = "That is a property of a parallelogram. You must prove that BDEF is one." }, new Slip { Option = 2, Code = "diagonals-unknown", Help = "You know nothing yet about the diagonals of BDEF." } },
                Why = $"`DE || BF` and `EF || DB`, so both pairs of opposite sides are parallel: \"{R.ConverseParmParallel}\".", Show = Look("Look at the two pairs of arrows on BDEF.", () => showF = true)
            });
            Questions.Add(new Question
            {
                Number = "1.5", Concept = "Opposite angles of a parallelogram", Marks = 2, Level = 3, Unit = "°", Ask = "Calculate `D hat(E) F`.", Reply = Reply.Exact(angB.ToString()),
                Slips = { new Slip { Code = "angle-C", Typed = () => angC.ToString(), Help = "`D hat(E) F` is opposite `hat(B)` in the parallelogram BDEF." }, new Slip { Code = "supplement", Typed = () => (180 - angB).ToString(), Help = "Opposite angles of a parallelogram are equal, not supplementary." } },
                Working = () => new[] { $"`D hat(E) F = hat(B) = {angB}°` ({R.ParmAngles})" }, Show = Look("Which angle of BDEF is opposite the orange one?", () => showF = true)
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Corresponding angles", Marks = 2, Level = 2, Unit = "°", Ask = "Calculate `A hat(E) D`.", Reply = Reply.Exact(angC.ToString()),
                Slips = { new Slip { Code = "angle-B", Typed = () => angB.ToString(), Help = "`A hat(E) D` and `hat(C)` are on the same side of AC: corresponding angles." } },
                Working = () => new[] { $"`A hat(E) D = hat(C) = {angC}°` ({R.Corresp("DE ∥ BC")})" }, Show = Look("DE is parallel to BC. Which angle at C matches the pink angle at E?")
            });
            Questions.Add(new Question
            {
                Number = "1.7", Concept = "A side of the parallelogram", Marks = 2, Level = 2, Unit = "cm", Ask = "Calculate the length of the support EF.", Reply = Reply.Exact((ab / 2).ToString()),
                Slips = { new Slip { Code = "not-halved", Typed = () => ab.ToString(), Help = "EF is opposite DB in the parallelogram BDEF, and DB is only half of AB." } },
                Working = () => new[] { $"`EF = DB` ({R.ParmSides})", $"`DB = 1/2 AB = {ab / 2}` cm" }, Show = Look("EF is a side of the parallelogram BDEF. Which side is opposite it?", () => showF = true)
            });
            Questions.Add(new Question
            {
                Number = "1.8", Concept = "The triangle of halves", Marks = 2, Level = 4, Unit = "cm", Ask = "Calculate the perimeter of `tri EFC`.", Reply = Reply.Exact(((ab + BC + ac) / 2).ToString()),
                Slips = { new Slip { Code = "whole-triangle", Typed = () => (ab + BC + ac).ToString(), Help = "Each side of `tri EFC` is half of a side of `tri ABC`." } },
                Working = () => new[] { $"`EF = 1/2 AB = {ab / 2}`, `FC = 1/2 BC = {BC / 2}`, `EC = 1/2 AC = {ac / 2}`", $"Perimeter `= {(ab + BC + ac) / 2}` cm" },
                Show = Look("Each side of the green triangle is half of a side of the frame.", () => { showF = showSmall = true; }), Prove = Look("The green triangle has sides half as long as the frame.", () => { showF = showSmall = true; })
            });
            Clear();
        }
    }
}
