using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 10, the midpoint theorem and its converse, and the quadrilaterals. A stepladder is a triangle ABC with the floor BC. The
    /// spreader bar DE holds the legs AB and AC together. The safety label says that the bar joins the midpoints of the two legs. The learner
    /// moves D and E until they are midpoints, and finds that the bar is then parallel to the floor and half as long as BC. Lengths are in
    /// centimetres, and the drawing has its own scale for each ladder.
    /// </summary>
    public class MidpointLadder : MathsActivity, IGrade10
    {
        enum View { Ladder, Given, Quad }
        class Ladder { public int AB, AC, BC; }
        Ladder[] ladders; int now; View view; string sayDE = "", sayBC = "", sayAB = "", sayAC = "";
        EuclidBoard board; EuclidPin A, B, C, D, E, F, K, L, M, N, P, Q, Rp, S; EuclidBand legs, floor, bar, df, quad, inner, diag; EuclidAngle atD, atB; EuclidLength lenDE, lenBC, lenAB, lenAC; EuclidMark[] halves, arrows, quadMarks;
        LabSlider d, e; readonly Prop[] sticks = new Prop[3];

        public override string Id => "midpoint-ladder";
        public override string Title => "The stepladder bar";
        public override string Topic => "Euclidean geometry";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out what is special about a line that joins the midpoints of two sides of a triangle, and use it to prove facts about quadrilaterals.";
        public override string[] Method => new[]
        {
            "A stepladder stands on the floor BC. Its legs are AB and AC, and the bar DE holds them together.",
            "The safety label says: the bar joins the midpoints of the two legs. Drag D and E, or use the sliders, until they are midpoints.",
            "Then record the ladder. Compare the bar DE with the floor BC, and the angle at D with the angle at B.",
            "Three ladders make the test. Then answer the questions, with the reasons that earn marks in an exam."
        };
        public override string Model => "The legs and the bar are straight lines without a thickness. A real bar is fixed with bolts a little way in from the edge of each leg.";
        public override string[] DataSheet => new[] { "The midpoint of a line divides it into two equal parts.", "Midpoint theorem: the line through the midpoints of two sides of a triangle is parallel to the third side and equal to half of it.", "Converse: the line through the midpoint of one side, parallel to a second side, bisects the third side." };

        static readonly (int ab, int ac, int bc)[] Sizes = { (160, 160, 120), (180, 150, 140), (200, 170, 160), (150, 150, 100), (190, 190, 130), (170, 140, 120), (210, 180, 150), (140, 130, 90) };

        protected override void Build()
        {
            Scene.Room = "EuclidClassroom"; for (int i = 0; i < 3; i++) sticks[i] = Scene.Add("EuclidStick");
            board = new EuclidBoard(Scene, -6.1, 6.1, -5.3, 5.3) { Top = 62, Bottom = 58 };
            ladders = Sizes.OrderBy(_ => Random.Next()).Take(3).Select(s => new Ladder { AB = s.ab, AC = s.ac, BC = s.bc }).ToArray();
            d = Slider("d", "Move D along AB", 0, 100, 5, 30, "%", Moved); d.Format = v => $"AD = {Num(v / 100 * Now.AB)} cm";
            e = Slider("e", "Move E along AC", 0, 100, 5, 70, "%", Moved); e.Format = v => $"AE = {Num(v / 100 * Now.AC)} cm";
            d.Visible = e.Visible = () => view == View.Ladder;
            Button("back", "Back to my ladders", () => { view = View.Ladder; Clue(); }, true).Visible = () => view != View.Ladder;

            A = board.Pin("A", 0, 4); B = board.Pin("B", -4, -4); C = board.Pin("C", 4, -4);
            D = board.OnLine(A, B, "D", 30); D.Share = true; E = board.OnLine(A, C, "E", 70); E.Share = true; board.Slide(D, d); board.Slide(E, e); F = board.OnLine(B, C, "F", 50); F.Share = true;
            legs = board.Band(EuclidBoard.Amber, B, A, C); floor = board.Band(EuclidBoard.Ink, B, C); bar = board.Band(EuclidBoard.Red, D, E); df = board.Dashed(EuclidBoard.Blue, D, F, E);
            atD = board.Angle(A, D, E, EuclidBoard.Green); atB = board.Angle(A, B, C, EuclidBoard.Green);
            lenDE = board.Length(D, E, () => view == View.Given ? sayDE : $"{Num(Span(D, E), 1)} cm", EuclidBoard.Red); lenBC = board.Length(B, C, () => view == View.Given ? sayBC : $"{Now.BC} cm", EuclidBoard.Ink); lenBC.Other = true;
            lenAB = board.Length(A, B, () => sayAB, EuclidBoard.Amber); lenAC = board.Length(A, C, () => sayAC, EuclidBoard.Amber);
            halves = new[] { board.Equal(A, D), board.Equal(D, B), board.Equal(A, E, 2), board.Equal(E, C, 2) }; arrows = new[] { board.Parallel(D, E), board.Parallel(B, C) };
            K = board.Pin("K", -4.6, 2.4); L = board.Pin("L", 3.2, 3.9); M = board.Pin("M", 5, -3.2); N = board.Pin("N", -3.8, -3.6);
            P = board.Pin("P", 0, 0, EuclidBoard.Red); Q = board.Pin("Q", 0, 0, EuclidBoard.Red); Rp = board.Pin("R", 0, 0, EuclidBoard.Red); S = board.Pin("S", 0, 0, EuclidBoard.Red);
            quad = board.Band(EuclidBoard.Ink, K, L, M, N, K); inner = board.Band(EuclidBoard.Red, P, Q, Rp, S, P); diag = board.Dashed(EuclidBoard.Blue, K, M);
            quadMarks = new[] { board.Parallel(P, Q, 1, EuclidBoard.Red), board.Parallel(S, Rp, 1, EuclidBoard.Red), board.Parallel(K, M, 1, EuclidBoard.Blue) };

            Formula = () => view == View.Quad ? "P, Q, R and S are midpoints" : view == View.Given ? (sayAB != "" ? $"`AB = {sayAB}` cm, `AC = {sayAC}` cm" : sayAC != "" ? $"D is a midpoint, `AC = {sayAC}` cm" : "D and E are midpoints") : $"`AB = {Now.AB}` cm, `AC = {Now.AC}` cm, `BC = {Now.BC}` cm";
            Read("AD ; DB", () => view == View.Ladder ? $"{Num(d.Value / 100 * Now.AB)} ; {Num((100 - d.Value) / 100 * Now.AB)}" : "?");
            Read("AE ; EC", () => view == View.Ladder ? $"{Num(e.Value / 100 * Now.AC)} ; {Num((100 - e.Value) / 100 * Now.AC)}" : "?");
            Read("Green angles", () => view == View.Ladder ? $"{Num(atD.Size, 0)}° ; {Num(atB.Size, 0)}°" : "?");
            Table.Columns = new[] { new Column("Ladder", "", 0), new Column("`AB`", "cm", 0), new Column("`AC`", "cm", 0), new Column("`BC`", "cm", 0), new Column("`DE`", "cm", 1), new Column("`A hat(D) E`", "°", 0), new Column("`A hat(B) C`", "°", 0) }; Table.Needed = 3; Table.MaxRows = 3;
            Clue(); Ask();
        }

        Ladder Now => ladders[Math.Min(now, 2)];
        /// <summary>A length on the board, in centimetres of the ladder.</summary>
        double Span(EuclidPin a, EuclidPin b) => EuclidBoard.Length(a.At, b.At) / Scale;
        double Scale => Math.Min(9.4 / Now.BC, 8.6 / Height(Now));
        static double Height(Ladder l) { double x = (l.AB * l.AB - l.AC * l.AC + l.BC * l.BC) / (2.0 * l.BC); return Math.Sqrt(l.AB * l.AB - x * x); }
        bool Middle => d.Value == 50 && e.Value == 50;
        void Moved() { if (view == View.Ladder && now <= 2) Clue(); }
        void Clue() => Message = now > 2 ? "All three ladders are recorded. Compare DE with BC, and the two green angles, in your table. Then answer the questions." : $"Ladder {now + 1} of 3: put the bar on the midpoints of the two legs, as the safety label says. Then record it.";

        protected override Cell[] Measure()
        {
            if (view != View.Ladder) { Message = "Go back to your ladders first."; return null; }
            if (now > 2) { Clue(); return null; }
            if (!Middle)
            {
                double ad = d.Value / 100 * Now.AB, ae = e.Value / 100 * Now.AC;
                Message = d.Value != 50 ? $"`AD = {Num(ad)}` cm but `DB = {Num(Now.AB - ad)}` cm. A midpoint cuts the leg into two equal parts." : $"`AE = {Num(ae)}` cm but `EC = {Num(Now.AC - ae)}` cm. A midpoint cuts the leg into two equal parts.";
                return null;
            }
            var row = new Cell[] { now + 1, Now.AB, Now.AC, Now.BC, Span(D, E), Math.Round(atD.Size), Math.Round(atB.Size) }; now++;
            if (now <= 2) { d.Value = 30 + 5 * Random.Next(3); e.Value = 60 + 5 * Random.Next(3); }
            Clue(); Message = "Recorded. " + Message; return row;
        }

        protected override void Tick(double dt)
        {
            bool tri = view != View.Quad, given = view == View.Given; var l = Now; double s = Scale, x = (l.AB * l.AB - l.AC * l.AC + l.BC * l.BC) / (2.0 * l.BC), h = Height(l), low = -h * s / 2 - 0.3;
            B.To(-l.BC * s / 2, low); C.To(l.BC * s / 2, low); A.To(-l.BC * s / 2 + x * s, low + h * s);
            if (given) { D.Along = E.Along = 50; } else if (view == View.Ladder) { D.Along = d.Value; E.Along = e.Value; }
            D.Slider = view == View.Ladder ? d : null; E.Slider = view == View.Ladder ? e : null; D.Place(); E.Place(); F.Place();
            foreach (var p in new[] { A, B, C, D, E }) p.Visible = tri; F.Visible = df.Visible = given && sayAB != "" && sayDE == "";
            legs.Visible = floor.Visible = bar.Visible = tri; atD.Visible = atB.Visible = view == View.Ladder; lenDE.Visible = tri && (view == View.Ladder || sayDE != ""); lenBC.Visible = tri && (view == View.Ladder || sayBC != ""); lenAB.Visible = lenAC.Visible = false;
            foreach (var m in halves) m.Visible = given || view == View.Ladder && Middle; halves[2].Visible = halves[3].Visible = halves[0].Visible && sayDE != "?"; foreach (var m in arrows) m.Visible = given && sayAB == "" || view == View.Ladder && Middle;
            for (int i = 0; i < 3; i++) sticks[i].Visible = tri; board.Lay(sticks[0], "Stick", A, B, -0.04); board.Lay(sticks[1], "Stick", A, C, -0.04); board.Lay(sticks[2], "Stick", D, E, 0.02);
            var corners = new[] { K, L, M, N }; var mids = new[] { P, Q, Rp, S }; for (int i = 0; i < 4; i++) { mids[i].To(EuclidBoard.Middle(corners[i].At, corners[(i + 1) % 4].At)); corners[i].Visible = mids[i].Visible = !tri; }
            quad.Visible = inner.Visible = diag.Visible = !tri; foreach (var m in quadMarks) m.Visible = !tri;
            board.Update();
        }

        // ---- the questions
        Action Look(View to, string say, string de = "", string bc = "", string ab = "", string ac = "") => () => { view = to; sayDE = de; sayBC = bc; sayAB = ab; sayAC = ac; Message = say; };

        void Ask()
        {
            // 1. the midpoint theorem with an unknown
            int s1 = Random.Next(2) == 0 ? 1 : 3, x1 = 3 + Random.Next(7), r1 = Random.Next(9) - 3, t1 = 2 * (2 * x1 + r1) - s1 * x1; string de1 = Sum((2, "x"), (r1, "")), bc1 = Sum((s1, "x"), (t1, ""));
            Questions.Add(new Question
            {
                Concept = "The midpoint theorem with an unknown", Marks = 3, Level = 2, Ask = $"In `tri ABC`, D and E are the midpoints of AB and AC. `DE = {de1}` and `BC = {bc1}`. Calculate `x`.", Reply = Reply.Exact(x1.ToString()),
                Slips = { new Slip { Code = "bar-equals-base", Typed = () => Num((double)(t1 - r1) / (2 - s1)), Help = "DE is not as long as BC. What does the midpoint theorem say about its length?" } },
                Working = () => new[] { $"`DE = 1/2 BC` ({R.Midpt})", $"`2({de1}) = {bc1}`", $"`x = {x1}`" },
                Show = Look(View.Given, "D and E are midpoints: the marks show the equal parts of each leg.", de1, bc1), Prove = Look(View.Given, $"With x = {x1}, DE = {2 * x1 + r1} and BC = {s1 * x1 + t1}: DE is half of BC.", $"{2 * x1 + r1}", $"{s1 * x1 + t1}")
            });

            // 2. the reason for DE ∥ BC
            Questions.Add(new Question
            {
                Concept = "The reason for a parallel line", Marks = 1, Level = 1, Ask = "D and E are the midpoints of AB and AC. Which reason proves that `DE || BC`?",
                Options = new[] { R.Midpt, R.ThroughMidpt, R.Corresp("DE ∥ BC"), R.PropLine },
                Slips = { new Slip { Option = 1, Code = "converse-instead", Help = "That is the converse. It starts with a line that you already know is parallel." }, new Slip { Option = 2, Code = "assumed-parallel", Help = "That reason starts with DE ∥ BC, but that is what you must prove." } },
                Why = $"You know two midpoints, so the reason is \"{R.Midpt}\". It gives `DE || BC` and `DE = 1/2 BC`.", Show = Look(View.Given, "Only the midpoints are given. Nothing says yet that DE is parallel to BC.", "", "")
            });

            // 3. the converse
            int ac3 = 2 * (40 + Random.Next(30)), bc3 = 2 * (30 + Random.Next(25)); while (bc3 == ac3) bc3 += 2;
            Questions.Add(new Question
            {
                Concept = "The converse of the midpoint theorem", Marks = 2, Level = 2, Unit = "cm", Ask = $"In `tri ABC`, D is the midpoint of AB, and `DE || BC` with E on AC. `AC = {ac3}` cm and `BC = {bc3}` cm. Calculate the length of DE.", Reply = Reply.Exact((bc3 / 2).ToString()),
                Slips = { new Slip { Code = "half-of-ac", Typed = () => (ac3 / 2).ToString(), Help = "Half of AC is the length of AE. DE is the line that is parallel to BC." }, new Slip { Code = "full-base", Typed = () => bc3.ToString(), Help = "DE is not as long as BC. First show that E is a midpoint too." } },
                Working = () => new[] { $"`AE = EC` ({R.ThroughMidpt})", $"`DE = 1/2 BC = {bc3 / 2}` cm ({R.Midpt})" },
                Show = Look(View.Given, "D is a midpoint, and DE is parallel to the floor. What does that tell you about E?", "?", $"{bc3} cm", "", $"{ac3}"), Prove = Look(View.Given, "E is the midpoint of AC, so DE is half of BC.", $"{bc3 / 2} cm", $"{bc3} cm", "", $"{ac3}")
            });

            // 4. the perimeter of the triangle of midpoints
            var t4 = Sizes[Random.Next(Sizes.Length)]; int per = (t4.ab + t4.ac + t4.bc) / 2;
            Questions.Add(new Question
            {
                Concept = "The triangle of midpoints", Marks = 2, Level = 2, Unit = "cm", Ask = $"In `tri ABC`, `AB = {t4.ab}` cm, `AC = {t4.ac}` cm and `BC = {t4.bc}` cm. D, E and F are the midpoints of AB, AC and BC. Calculate the perimeter of `tri DEF`.", Reply = Reply.Exact(per.ToString()),
                Slips = { new Slip { Code = "whole-perimeter", Typed = () => (2 * per).ToString(), Help = "That is the perimeter of `tri ABC`. Each side of `tri DEF` is half of one side of `tri ABC`." } },
                Working = () => new[] { $"`DE = 1/2 BC`, `DF = 1/2 AC` and `EF = 1/2 AB` ({R.Midpt})", $"Perimeter `= 1/2({t4.ab} + {t4.ac} + {t4.bc}) = {per}` cm" },
                Show = Look(View.Given, "The dashed blue lines DF and EF join midpoints too. Which side is each of them parallel to?", "", $"{t4.bc} cm", $"{t4.ab}", $"{t4.ac}")
            });

            // 5. the quadrilateral of midpoints is a parallelogram
            Questions.Add(new Question
            {
                Concept = "Proof: the midpoints of a quadrilateral", Marks = 3, Level = 3, Ask = "KLMN is a quadrilateral. P, Q, R and S are the midpoints of KL, LM, MN and NK. Prove that PQRS is a parallelogram. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[]
                    {
                        $"Draw the diagonal KM. In `tri KLM`: P and Q are the midpoints of KL and LM | {R.Given}", "`:. PQ || KM` and `PQ = 1/2 KM` | [0]", $"In `tri KNM`: S and R are the midpoints of KN and NM | {R.Given}", "`:. SR || KM` and `SR = 1/2 KM` | [1]",
                        $"`:. PQ || SR` and `PQ = SR` | {R.Proved}", "`:.` PQRS is a parallelogram | [2]"
                    },
                    All = new[]
                    {
                        new Gap(R.Midpt, R.ThroughMidpt, R.PropLine) { Help = "You know two midpoints of the sides of the triangle. Nothing is parallel yet." },
                        new Gap(R.Midpt, R.Given, R.ParmSides) { Help = "Only the midpoints are given. Which theorem gives a parallel line and half a length?" },
                        new Gap(R.ParmPair, R.ConverseParmSides, R.ParmSides) { Help = "You proved two things about the same pair of sides, PQ and SR." }
                    }
                },
                Why = $"The diagonal KM cuts KLMN into two triangles. The midpoint theorem in each triangle gives one pair of sides that are equal and parallel, so the reason is \"{R.ParmPair}\".",
                Show = Look(View.Quad, "The dashed diagonal KM makes two triangles: KLM above it and KNM below it."), Prove = Look(View.Quad, "PQ and SR are both parallel to KM and half as long as KM.")
            });

            // 6. angles of a parallelogram with an unknown
            int x6, p6, s6, r6, t6;
            do { p6 = 2 + Random.Next(3); s6 = 2 + Random.Next(3); x6 = 15 + Random.Next(21); r6 = 5 * (Random.Next(7) - 2); t6 = 180 - p6 * x6 - r6 - s6 * x6; }
            while (p6 == s6 || p6 * x6 + r6 < 30 || p6 * x6 + r6 > 150 || p6 * x6 + r6 == 90);
            string a6 = Sum((p6, "x"), (r6, "")), b6 = Sum((s6, "x"), (t6, ""));
            Questions.Add(new Question
            {
                Concept = "Angles of a parallelogram", Marks = 2, Level = 2, Ask = $"In parallelogram ABCD, `hat(A) = ({a6})°` and `hat(B) = ({b6})°`. Calculate `x`.", Reply = Reply.Exact(x6.ToString()),
                Slips = { new Slip { Code = "made-them-equal", Typed = () => Num((double)(t6 - r6) / (p6 - s6)), Help = "The angles A and B are next to each other, not opposite each other. What do they add up to?" } },
                Working = () => new[] { $"`hat(A) + hat(B) = 180°` ({R.CoInt("AD ∥ BC")})", $"`{a6} + {b6} = 180`", $"`x = {x6}`" }
            });

            // 7. the angles at the diagonals of a rhombus
            int y7; do y7 = 25 + Random.Next(41); while (y7 == 45);
            Questions.Add(new Question
            {
                Concept = "Angles in a rhombus", Marks = 2, Level = 2, Unit = "°", Ask = $"ABCD is a rhombus. Its diagonals AC and BD meet at O. `A hat(B) D = {y7}°`. Calculate `B hat(A) C`.", Reply = Reply.Exact((90 - y7).ToString()),
                Slips = { new Slip { Code = "angle-bad", Typed = () => (180 - 2 * y7).ToString(), Help = "That is the whole angle BAD. AC cuts it into two equal parts." }, new Slip { Code = "copied-the-angle", Typed = () => y7.ToString(), Help = "The angles at B and at A in `tri AOB` are not equal. What is the angle at O?" } },
                Working = () => new[] { $"`A hat(O) B = 90°` ({R.RhombusDiags})", $"`B hat(A) C = 180° - 90° - {y7}° = {90 - y7}°` ({R.AngleSum})" }
            });
        }
    }
}
