using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using R = Quest.Lab.EuclidReason;

namespace Quest.Lab
{
    /// <summary>
    /// The beam DE in a roof ABC must be level, so that it is parallel to BC. The learner moves E, tests the beam with a ball, and
    /// finds AD/DB = AE/EC. Lengths are in metres. The drawing has another scale for every roof, so that it fills the screen.
    /// </summary>
    public class ParallelLineRatio : MathsActivity
    {
        enum View { Roof, Proof, Areas, Middle }
        /// <summary>AD : DB is p : q. K and M are AB and AC in metres, divided by p + q. Base is BC.</summary>
        class Roof { public int P, Q; public double K, M, Base; public double AB => (P + Q) * K; public double AC => (P + Q) * M; }
        readonly Roof[] roofs = new Roof[3]; int now; View view; readonly HashSet<int> done = new HashSet<int>();
        LabSlider e; EuclidBoard board; EuclidPin A, B, C, D, E, H, K; EuclidBand ab, ac, bc, de, be, cd, h, k; EuclidPiece top, left, right; EuclidLength ad, db, ae, ec, hh, kk; EuclidMark m1, m2, m3, m4, p1, p2; EuclidAngle r1, r2;
        readonly Prop[] beams = new Prop[4]; Prop level; Shape ball; double along, speed, fall; bool rolling, stays; double metre = 1;
        (int ad, int db, int ae, int ec) given, test; bool parallel; int mx, mp, mq, ap, aq;

        public override string Id => "parallel-line-ratio";
        public override string Title => "The level beam";
        public override string Topic => MathsTopic.Euclid;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Put a beam into a roof so that it is parallel to the base, and find out how it divides the two sides.";
        public override string[] Method => new[]
        {
            "ABC is a roof on a level wall. Sipho nails one end of a beam at D. You choose the place E on the other side.",
            "The beam must be level: then `DE || BC`. In the first roof a spirit level helps you.",
            "Put the ball on the beam. It rolls off if the beam is not level.",
            "Compare `AD/DB` with `AE/EC` when the ball stays. Record it.",
            "The next two roofs have no spirit level. Work out AE first, and test it with the ball."
        };
        public override string Model => "The beams are lines in the measurements, without a thickness. The ball rolls without friction losses, and the drawing of each roof has its own scale.";
        public override string[] DataSheet => new[] { "`AD/DB` compares the two parts of the side AB.", "Area of a triangle: `1/2 * \"base\" * \"height\"`", "Two lines that are both level are parallel." };

        protected override void Build()
        {
            Scene.Room = "EuclidBuildingSite"; for (int i = 0; i < 4; i++) beams[i] = Scene.Add("EuclidBeam"); level = Scene.Add("EuclidLevel"); ball = Scene.Shape("DC2626").Ball(0.27, 18); Choose();
            board = new EuclidBoard(Scene, -6.1, 6.1, -5.3, 5.2) { Top = 64, Bottom = 62 };
            e = Slider("e", "E on the side AC", 0.5, 8, 0.1, 1, "m", () => { stays = rolling = false; if (view == View.Roof && !done.Contains(now)) Message = Task; }); e.Format = v => "AE = " + Num(v, 1) + " m"; e.Visible = () => view == View.Roof;
            Button("ball", "Put the ball on the beam", Drop, true).Visible = () => view == View.Roof && !rolling && !stays;
            Button("next", "Next roof", () => { now++; Take(); }, true).Visible = () => view == View.Roof && done.Contains(now) && now < 2;
            Button("back", "Back to the roof", () => { view = View.Roof; Take(); }, true).Visible = () => view != View.Roof;

            A = board.Pin("A", 0, 4); B = board.Pin("B", -5, -4); C = board.Pin("C", 5, -4); D = board.OnLine(A, B, "D", 1); E = board.OnLine(A, C, "E", 1, EuclidBoard.Red); board.Slide(E, e); H = board.Pin("", 0, 0); K = board.Pin("", 0, 0);
            left = board.Piece("FCA5A5", D, B, E); right = board.Piece("93C5FD", D, E, C); top = board.Piece("FDE68A", A, D, E); foreach (var x in new[] { left, right, top }) { x.Alpha = 0.75; x.Thick = 0.004; }
            ab = board.Band(EuclidBoard.Ink, A, B); ac = board.Band(EuclidBoard.Ink, A, C); bc = board.Band(EuclidBoard.Ink, B, C); de = board.Band(EuclidBoard.Red, D, E); foreach (var x in new[] { ab, ac, bc }) x.Line.Pixels = 2.5;
            be = board.Band(EuclidBoard.Purple, B, E); cd = board.Band(EuclidBoard.Purple, C, D); h = board.Dashed(EuclidBoard.Green, E, H); k = board.Dashed(EuclidBoard.Amber, D, K); r1 = board.Angle(E, H, A, EuclidBoard.Green, () => ""); r2 = board.Angle(D, K, A, EuclidBoard.Amber, () => "");
            ad = board.Length(A, D, () => Metres(roofs[now].P * roofs[now].K), EuclidBoard.Blue); db = board.Length(D, B, () => Metres(roofs[now].Q * roofs[now].K), EuclidBoard.Blue); ae = board.Length(A, E, () => Metres(e.Value), EuclidBoard.Green); ec = board.Length(E, C, () => Metres(roofs[now].AC - e.Value), EuclidBoard.Green); ad.Other = db.Other = true;
            hh = board.Length(E, H, () => "`h`", EuclidBoard.Green); kk = board.Length(D, K, () => "`k`", EuclidBoard.Amber); p1 = board.Parallel(D, E); p2 = board.Parallel(B, C); m1 = board.Equal(A, D); m2 = board.Equal(D, B); m3 = board.Equal(A, E, 2); m4 = board.Equal(E, C, 2);

            Read("AD and DB", () => view == View.Roof ? $"{Num(roofs[now].P * roofs[now].K, 1)} and {Num(roofs[now].Q * roofs[now].K, 1)} m" : view == View.Middle ? "equal" : "any length"); Read("AE and EC", () => view == View.Roof ? $"{Num(e.Value, 1)} and {Num(roofs[now].AC - e.Value, 1)} m" : view == View.Middle ? "equal" : "any length");
            Formula = () => view == View.Roof ? $"`AD/DB = col({EuclidBoard.OnDarkBlue} ; {Num((double)roofs[now].P / roofs[now].Q, 2)})`, `AE/EC = col({EuclidBoard.OnDarkGreen} ; {(now == 0 || stays ? Num(e.Value / (roofs[now].AC - e.Value), 2) : "?")})`" : view == View.Middle ? "`AD = DB` and `AE = EC`" : view == View.Areas ? $"AD : DB = {ap} : {aq}" : "Prove: `AD/DB = AE/EC`";
            Table.Columns = new[] { new Column("AD", "m", 1), new Column("DB", "m", 1), new Column("AE", "m", 1), new Column("EC", "m", 1), new Column("`AD/DB`"), new Column("`AE/EC`") };
            Take(); Ask();
        }
        static string Metres(double v) => Num(v, 1) + " m";

        void Choose()
        {
            var some = new[] { (1, 1), (1, 2), (2, 3), (3, 2), (2, 1), (3, 1), (1, 3), (3, 4), (4, 3) }.OrderBy(_ => Random.Next()).ToArray(); if (some[0] == (1, 1)) (some[0], some[3]) = (some[3], some[0]);
            for (int i = 0; i < 3; i++) { Roof f; do { f = new Roof { P = some[i].Item1, Q = some[i].Item2, K = Random.Next(7, 40) / 10.0, M = Random.Next(7, 40) / 10.0, Base = 6 + Random.Next(40) / 10.0 }; } while (!Good(f)); roofs[i] = f; }
            (int, int) Pair() => new[] { (2, 3), (3, 4), (1, 2), (3, 2), (2, 5), (4, 3), (3, 5) }[Random.Next(7)];
            int s = 2 + Random.Next(3), t; do t = 2 + Random.Next(5); while (t == s); var (p, q) = Pair(); given = (p * s, q * s, p * t, q * t);
            (p, q) = Pair(); do t = 2 + Random.Next(4); while (t == 3); parallel = Random.Next(2) == 0; test = (p * 3, q * 3, p * t, q * t + (parallel ? 0 : 1)); (ap, aq) = Pair();
            mx = 3 + Random.Next(8); mp = 1 + Random.Next(6); mq = 2 * (mx + mp) - 3 * mx; if (mq == 0) { mp++; mq += 2; }
        }
        /// <summary>A roof that looks like a roof, with the apex above the wall and room for the beam.</summary>
        static bool Good(Roof f)
        {
            if (f.AB < 4.5 || f.AB > 9 || f.AC < 4.5 || f.AC > 9 || Math.Abs(f.AB - f.AC) < 0.8 || Math.Abs(f.AB - f.AC) > 2.6) return false;
            double x = (f.AB * f.AB - f.AC * f.AC + f.Base * f.Base) / (2 * f.Base), y = Math.Sqrt(f.AB * f.AB - x * x); return x > 0.22 * f.Base && x < 0.78 * f.Base && y > 0.55 * f.Base && y < 0.95 * f.Base;
        }
        double Aim2 => Math.Round(roofs[now].P * roofs[now].M, 1);
        string Task => done.Contains(now) ? "This beam is level. " + (now < 2 ? "Take the next roof." : "Go to the questions.") : now == 0 ? "Move E until the bubble stands between the two lines. Then test the beam with the ball." : $"D is nailed, and AC is {Num(roofs[now].AC, 1)} m long. Calculate AE, set it, and test the beam with the ball.";
        void Take()
        {
            var f = roofs[now]; e.Min = 0.4; e.Max = Math.Round(f.AC - 0.4, 1); e.Value = done.Contains(now) ? Aim2 : Math.Round(Aim2 < f.AC / 2 ? Math.Min(e.Max, Aim2 + 0.24 * f.AC) : Math.Max(0.4, Aim2 - 0.24 * f.AC), 1); stays = done.Contains(now); rolling = false; Message = done.Count == 3 ? "All three beams are level. Compare the last two columns of your table. Then go to the questions." : Task;
        }

        void Drop() { rolling = true; along = 0.5; speed = fall = 0; if (e.Value == Aim2) { stays = true; rolling = false; Message = "The ball stays: the beam is level, so DE ∥ BC. Record it."; } else Message = "The ball rolls!"; }

        protected override Cell[] Measure()
        {
            if (view != View.Roof) { Message = "Go back to the roof first."; return null; }
            if (done.Contains(now)) { Message = Task; return null; }
            if (!stays) { Message = "Test the beam with the ball first. Record it when the ball stays."; return null; }
            done.Add(now); var f = roofs[now]; Message = now < 2 ? "Recorded. Compare the last two columns. Then press Next roof." : "All three beams are level. Compare the last two columns of your table. Then go to the questions.";
            return new Cell[] { f.P * f.K, f.Q * f.K, e.Value, f.AC - e.Value, (double)f.P / f.Q, e.Value / (f.AC - e.Value) };
        }

        protected override void Tick(double dt)
        {
            bool roof = view == View.Roof, proof = view == View.Proof, areas = view == View.Areas, middle = view == View.Middle; var f = roofs[now]; double c = roof ? f.AB : 8, b = roof ? f.AC : 7.2, a = roof ? f.Base : 9;
            double x = (c * c - b * b + a * a) / (2 * a), y = Math.Sqrt(c * c - x * x); metre = Math.Min(10.4 / a, 8.8 / y); double low = roof ? -4.25 : -4.4;
            B.To(-a * metre / 2, low); C.To(a * metre / 2, low); A.To(-a * metre / 2 + x * metre, low + y * metre); double share = roof ? (double)f.P / (f.P + f.Q) : middle ? 0.5 : areas ? (double)ap / (ap + aq) : 0.58; D.Along = share * c * metre;
            E.Slider = roof ? e : null; E.Unit = metre; if (!roof) E.Along = share * b * metre; D.Place(); E.Place(); H.To(EuclidBoard.Foot(E.At, A.At, B.At)); K.To(EuclidBoard.Foot(D.At, A.At, C.At)); H.Visible = K.Visible = false;
            var ends = new[] { (A, B), (A, C), (B, C), (D, E) }; for (int i = 0; i < 4; i++) { beams[i].Visible = roof || middle; board.Lay(beams[i], "Beam", ends[i].Item1, ends[i].Item2, -i * 0.01); }
            top.Visible = left.Visible = right.Visible = proof; if (areas) { top.Visible = true; }
            be.Visible = cd.Visible = h.Visible = k.Visible = hh.Visible = kk.Visible = r1.Visible = r2.Visible = proof; ad.Visible = db.Visible = ae.Visible = ec.Visible = roof; p1.Visible = p2.Visible = proof || areas; m1.Visible = m2.Visible = m3.Visible = m4.Visible = middle; de.Colour = roof && stays ? EuclidBoard.Green : EuclidBoard.Red;
            // the spirit level and the ball stand on the beam
            double slope = Math.Atan2(E.Y - D.Y, E.X - D.X), wide = EuclidBoard.Length(D.At, E.At); level.Visible = roof && (now == 0 || stays) && wide > 1.7; double at = stays || rolling ? 0.3 : 0.5, size = Math.Min(1, wide / 3.4); level.Scale = size;
            V3 On(double share2, double up) => new V3(D.X + (E.X - D.X) * share2 - Math.Sin(slope) * up, D.Y + (E.Y - D.Y) * share2 + Math.Cos(slope) * up, 0.12); level.At = On(at, 0.2) + new V3(0, 0, -0.06); level.Turn = new V3(0, 0, slope * 180 / Math.PI); level["Bubble"].Move = new V3(Math.Max(-0.3, Math.Min(0.3, slope * 2.2)), 0, 0);
            ball.Visible = roof && (rolling || stays); if (stays) along = 0.72;
            if (rolling)
            {
                if (along > 0 && along < 1) { speed -= 6 * Math.Sin(slope) * dt; along += speed * dt / Math.Max(0.5, wide); } else { fall += dt; along += speed * dt / Math.Max(0.5, wide); }
                if (fall > 1.1) { rolling = false; Message = E.Y < D.Y ? "The ball rolled off at E, so E is too low. DE is not parallel to BC." : "The ball rolled off at D, so E is too high. DE is not parallel to BC."; }
            }
            ball.At = On(along, 0.47) - V3.Up * (4.9 * fall * fall); ball.Turn = new V3(0, 0, -along * wide / 0.27 * 180 / Math.PI);
            board.Update();
        }

        // ---- the questions
        Action Look(View to, string say) => () => { view = to; stays = rolling = false; Message = say; };
        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Conjecture about the ratios", Marks = 1, Level = 1, Ask = "Look at your table. `DE || BC`. What is always true?",
                Options = new[] { "`AD/DB = AE/EC`", "`AD = AE` and `DB = EC`", "`AD/DB = DE/BC`", "`AD * AE = DB * EC`" }, Why = "A line parallel to one side of a triangle divides the other two sides in the same ratio.",
                Slips = { }
            });
            Questions.Add(new Question
            {
                Concept = "Proof: line parallel to one side of a triangle", Marks = 5, Level = 1, Ask = "In `tri ABC`, `DE || BC`. Prove that `AD/DB = AE/EC`. Fill the gaps.",
                Gaps = new Gaps
                {
                    Rows = new[]
                    {
                        $"Join BE and CD. Draw the heights `h` and `k`. | {R.Construction}", "`(\"area \" tri ADE)/(\"area \" tri DBE) = (1/2 AD * h)/(1/2 DB * h) =` [0] | same height `h`", "`(\"area \" tri ADE)/(\"area \" tri DEC) = (1/2 AE * k)/(1/2 EC * k) = AE/EC` | [1]",
                        "`tri DBE` and `tri DEC` both have the base [2]. | `DE || BC` (given)", "`:. \"area \" tri DBE = \"area \" tri DEC` | [3]", "`:. (\"area \" tri ADE)/(\"area \" tri DBE) = (\"area \" tri ADE)/(\"area \" tri DEC)` |", "`:. AD/DB =` [4] |"
                    },
                    All = new[]
                    {
                        new Gap("`AD/DB`", "`DB/AD`", "`AE/EC`") { Help = "Cancel ½ and h." }, new Gap(R.SameHeight, R.SameBase, R.Congruent) { Help = "Both triangles have a side on AC. Which line is the height of both?" }, new Gap("DE", "BC", "EC") { Help = "Which side belongs to both triangles?" },
                        new Gap(R.SameBase, R.SameHeight, R.Congruent) { Help = "The corners B and C are on a line parallel to DE. How far are they from DE?" }, new Gap("`AE/EC`", "`EC/AE`", "`DE/BC`") { Help = "Use the second line of the proof." }
                    }
                },
                Why = $"The reason in an exam is \"{R.PropLine}\", or \"{R.Prop("DE ∥ BC")}\".",
                Show = Look(View.Proof, "Compare the yellow triangle with the red one, and then with the blue one.")
            });
            Questions.Add(new Question
            {
                Concept = "Length from a ratio", Marks = 2, Level = 1, Unit = "units", Ask = $"In `tri ABC`, D is on AB, E is on AC and `DE || BC`. `AD = {given.ad}`, `DB = {given.db}` and `AE = {given.ae}`. Calculate EC.",
                Reply = Reply.Exact($"{given.ec}"), Slips = { new Slip { Code = "ratio-upside-down", Typed = () => new Fraction(given.ae * given.ad, given.db).ToString(), Help = "Keep the order: top part over bottom part, on both sides." }, new Slip { Code = "same-difference", Typed = () => $"{given.ae + given.db - given.ad}", Help = "The parts are in the same ratio. They don't have the same difference." } },
                Working = () => new[] { $"`AE/EC = AD/DB` ({R.PropLine})", $"`{given.ae}/EC = {given.ad}/{given.db}`", $"`EC = {given.ec}`" }
            });
            string left2 = $"{test.ad}/{test.db}", right2 = $"{test.ae}/{test.ec}";
            Questions.Add(new Question
            {
                Concept = "Converse: is the line parallel?", Marks = 2, Level = 2, Ask = $"D is on AB and E is on AC. `AD = {test.ad}`, `DB = {test.db}`, `AE = {test.ae}` and `EC = {test.ec}`. Is `DE || BC`?",
                Options = new[] { parallel ? $"Yes: `{left2} = {right2}` ({R.ConverseProp})" : $"No: `{left2} != {right2}`", parallel ? $"No: `{left2} != {right2}`" : $"Yes: `{left2} = {right2}` ({R.ConverseProp})", $"Yes, because D and E are on two sides of the triangle ({R.PropLine})", "No, because `AD != AE`" },
                Why = parallel ? $"Both ratios are `{new Fraction(test.ad, test.db)}`. The sides are divided in the same ratio, so the lines are parallel." : $"`{left2} = {Num((double)test.ad / test.db, 2)}` but `{right2} = {Num((double)test.ae / test.ec, 2)}`. The ratios are different, so the lines are not parallel.",
                Slips = { new Slip { Option = 1, Code = "ratios-not-compared", Help = "Write both ratios in their simplest form, or use a calculator." }, new Slip { Option = 2, Code = "assumed-parallel", Help = "You may use that reason only when you know already that the lines are parallel." } }
            });
            Questions.Add(new Question
            {
                Concept = "Midpoint theorem", Marks = 2, Level = 2, Ask = $"D is the midpoint of AB, and E is the midpoint of AC. `DE = {Sum((1, "x"), (mp, ""))}` and `BC = {Sum((3, "x"), (mq, ""))}`. Calculate `x`.",
                Reply = Reply.Exact($"{mx}"), Slips = { new Slip { Code = "sides-equal", Typed = () => new Fraction(mp - mq, 2).ToString(), Help = "DE is not as long as BC. What does the midpoint theorem say about its length?" } },
                Working = () => new[] { $"`BC = 2DE` ({R.Midpt})", $"`{Sum((3, "x"), (mq, ""))} = 2({Sum((1, "x"), (mp, ""))})`", $"`x = {mx}`" },
                Show = Look(View.Middle, "The marks show the equal parts. How long is DE when you compare it with BC?")
            });
            Questions.Add(new Question
            {
                Concept = "Areas with a midpoint", Marks = 1, Level = 1, Ask = "D is the midpoint of AB. Join CD. Why is the area of `tri ADC` equal to the area of `tri DBC`?",
                Options = new[] { R.EqualBases, R.SameBase, R.Midpt, R.PropLine }, Why = "AD and DB are equal bases on one line, and both triangles have the same height from C to AB.",
                Slips = { new Slip { Option = 1, Code = "same-base", Help = "The two triangles have the side DC in common, but their bases on AB are AD and DB: two equal bases, not one." }, new Slip { Option = 2, Code = "midpoint-theorem", Help = "The midpoint theorem is about a line through two midpoints. Here only D is a midpoint." } },
                Show = Look(View.Middle, "D is in the middle of AB. Imagine the line from C to D. What do the two triangles share?")
            });
            int whole = ap + aq; var ratio = new Fraction(ap * ap, whole * whole);
            Questions.Add(new Question
            {
                Concept = "Ratio of areas", Marks = 3, Level = 3, Ask = $"In `tri ABC`, `DE || BC` and AD : DB = {ap} : {aq}. Determine `(\"area \" tri ADE)/(\"area \" tri ABC)` as a fraction.",
                Reply = Reply.Exact(ratio), Slips = { new Slip { Code = "one-ratio-only", Typed = () => new Fraction(ap, whole).ToString(), Help = "That is the ratio of the sides. Both the base and the height become smaller." }, new Slip { Code = "used-db", Typed = () => new Fraction(ap * ap, aq * aq).ToString(), Help = "Compare AD with the whole side AB, not with DB." } },
                Working = () => new[] { $"`(\"area \" tri ADE)/(\"area \" tri ABE) = AD/AB = {ap}/{whole}` ({R.SameHeight})", $"`(\"area \" tri ABE)/(\"area \" tri ABC) = AE/AC = {ap}/{whole}` ({R.SameHeight}; {R.PropLine})", $"`(\"area \" tri ADE)/(\"area \" tri ABC) = {ap}/{whole} * {ap}/{whole} = {ratio}`" },
                Show = Look(View.Areas, "Draw BE on paper. Then compare the yellow triangle with ABE first.")
            });
        }
    }
}
