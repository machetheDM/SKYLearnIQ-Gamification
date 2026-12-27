using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;
using static Quest.Lab.TrigonometryExam;

namespace Quest.Lab
{
    /// <summary>
    /// A film screen ABCD, which is an upright rectangle, with a projector at K and a chair at L on level ground. The cosine rule is proved in the triangle on the
    /// ground, and then lengths and angles are calculated in vertical, horizontal and sloping triangles. 1 unit is 2 m.
    /// </summary>
    public class ScreenInThePark : MathsProblem
    {
        const string Blue = "1D4ED8", Amber = "B45309", Green = "047857", Purple = "7C3AED", Slate = "475569"; const double Unit = 0.5;
        const int Whole = 0, Screen = 1, Upright = 2, Floor = 3, Chair = 4, Slope = 5;
        double ratio, ab, bc, ac, kc, atA, bl, cl; int atK, atC; bool letters, solved;                      // the angle KAC; the angles BKC and BCL; CL is the x of the last question
        LabChoice view; LabSlider walk; TrigonometrySolid solid; TrigonometrySolid.Face[] faces; Prop screen, projector, chair; Question proof, height, diagonal, ground, slope, place;

        public override string Id => "exam-trig-net-stage";
        public override string Title => "The film screen in the park";
        public override string Topic => MathsTopic.Trigonometry;
        public override string Aim => "Prove the cosine rule. Then calculate lengths and angles in vertical, horizontal and sloping triangles, with numbers.";
        public override string[] Problem => new[]
        {
            "A school in Polokwane shows a film in the park. The rectangle ABCD is the screen. It is vertical, and its lower side BC is on the ground. B, C, K and L lie in the same horizontal plane.",
            $"The area of the screen is {Num(ratio * ab * ab, 2)} m², and BC is {Num(ratio, 1)} times as long as AB.",
            $"The projector stands at K, so that `BK = BC` and `B hat(K) C = {atK}°`. A straight cable runs from K to A, and another one from K to C.",
            $"Kagiso sits at L. `B hat(C) L = {atC}°`, and the distance from B to L is {Fixed(bl, 1)} m."
        };
        public override string[] PastPapers => new[] { "NSC November 2025 P2, question 8", "NSC November 2024 P2, question 8", "NSC May/June 2023 P2, question 7", "NSC May/June 2022 P2, question 8" };
        public override string Model => "The ground is perfectly level, and the projector and the chair are single points on the ground. A real screen usually stands a little above the ground.";
        public override string[] DataSheet => new[] { "In any `tri ABC`: `a/(sin A) = b/(sin B) = c/(sin C)`", "`a^2 = b^2 + c^2 - 2bc cos A`", "`x = (-b +- sqrt(b^2 - 4ac))/(2a)`" };

        static double Arc(double cosine) => Math.Acos(cosine) * 180 / Math.PI;
        static double Root(double base1, double angle, double far) => base1 * Cos(angle) + Math.Sqrt(far * far - base1 * base1 * Sin(angle) * Sin(angle));
        static bool Tenths(double v) => Math.Abs(10 * v - Math.Round(10 * v)) < 1e-9;
        void Choose()
        {
            do
            {
                ab = Random.Next(6, 11) / 2.0; ratio = new[] { 1.4, 1.5, 1.6, 1.8 }[Random.Next(4)]; bc = Math.Round(ratio * ab, 6); atK = Random.Next(52, 69); atC = Random.Next(99, 118); bl = Random.Next(85, 125) / 10.0;
                ac = Math.Sqrt(ab * ab + bc * bc); kc = bc * Sin(2 * atK) / Sin(atK); atA = Arc(1 - kc * kc / (2 * ac * ac)); cl = bl > bc ? Root(bc, atC, bl) : 0;
            } while (!Tenths(bc) || !Tenths(ratio * ab * ab) || bc < 5 || bc > 8 || atK % 5 == 0 || atC % 5 == 0 || cl < 4 || cl > 7.5 || Math.Abs(2 * cl - Math.Round(2 * cl)) < 0.1 || Math.Abs(ab - ratio) < 0.01 || Tenths(ac));
        }

        protected override void Build()
        {
            Choose(); Scene.Room = "TrigonometrySchoolPark"; screen = Scene.Add("TrigonometryFilmScreen"); projector = Scene.Add("TrigonometryProjector"); chair = Scene.Add("TrigonometryCampChair");
            solid = new TrigonometrySolid(Scene, "ABCDKLE") { Hidden = "E", Yaw = -22, Pitch = 20 }; faces = new[] { solid.Add("ABCD", Blue, "vertical", 0.12), solid.Add("ABK", Blue, "vertical", 0.1), solid.Add("BCK", "D97706", "horizontal", 0.5), solid.Add("BCL", Green, "horizontal", 0.3), solid.Add("AKC", "9333EA", "sloping", 0.24) };
            string M(double v, int places) => $"`{Fixed(v, places)}` m"; string Own(double v) => $"`{Num(v, 2)}` m";
            solid.Join("AB", Red, () => height.Closed ? Own(ab) : "").Pixels = 3; solid.Join("CD", Ink); solid.Join("AD", Ink); var low = solid.Join("BC", Ink, () => letters ? "`k`" : height.Closed ? Own(bc) : ""); low.Tick = true; var near = solid.Join("BK", Ink, () => letters ? "`c`" : ""); near.Tick = true;
            solid.Join("CK", Ink, () => letters ? "`b`" : ground.Closed ? M(kc, 2) : ""); solid.Join("AC", Slate, () => diagonal.Closed ? M(ac, 2) : ""); solid.Join("AK", Slate, () => slope.Closed ? M(ac, 2) : ""); solid.Join("CL", Ink, () => view.Index == Chair ? M(Cl, solved ? 2 : 1) : ""); solid.Join("BL", Ink, () => view.Index == Chair ? M(solid.Length("BL") / Unit, 2) : "");
            var line = solid.Join("KE", Purple); line.Seen = () => Foot; var right = solid.Square("KEC", Purple); right.Seen = () => Foot; solid.Square("ABC", Blue); solid.Square("ABK", Blue);
            solid.Angle("BKC", Amber, () => letters ? "" : $"`{atK}°`"); solid.Angle("KBC", Amber, () => letters ? "`B`" : ground.Closed ? $"`{180 - 2 * atK}°`" : ""); solid.Angle("BCL", Green, () => letters ? "" : $"`{atC}°`"); solid.Angle("KAC", Purple, () => slope.Closed ? $"`{Fixed(atA, 2)}°`" : "");
            view = Choice("view", "Look", new[] { "At the whole scene", "Straight at the screen ABCD (vertical)", "Straight at `tri ABK` (vertical)", "Straight at `tri BCK` (on the ground)", "Straight at `tri BCL` (on the ground)", "Straight at `tri AKC` (sloping)" }, () => { letters = false; Message = About(); });
            walk = Slider("walk", "Distance from C to Kagiso", 2, 9, 0.5, 4, "m", () => { solved = false; if (view.Index == Chair) Message = About(); }); walk.Visible = () => view.Index == Whole || view.Index == Chair;
            Ask(); Formula = Strip; Message = About(); Place();
        }
        bool Foot => proof.Closed && letters && view.Index == Floor; double Cl => solved ? cl : walk.Value;

        string Strip()
        {
            string C(string colour, string text) => $"col({colour} ; {text})"; const string red = "F87171", amber = "FBBF24", green = "4ADE9C"; string a = C(red, Num(ab, 2));
            switch (view.Index)
            {
                case Screen: return diagonal.Closed ? $"`AC = sqrt({a}^2 + {Num(bc, 2)}^2) = {Fixed(ac, 2)}` m" : $"`{C(red, "AB")} * BC = {Num(ratio * ab * ab, 2)}` m²";
                case Upright: return slope.Closed ? $"`AK = sqrt({a}^2 + {Num(bc, 2)}^2) = {Fixed(ac, 2)}` m" : "`BK = BC`";
                case Floor: return letters ? proof.Closed ? "`b^2 = c^2 + k^2 - 2ck cos B`" : "`KC = b`, `BK = c`, `BC = k`" : ground.Closed ? $"`(KC)/(sin {180 - 2 * atK}°) = {Num(bc, 2)}/(sin {C(amber, $"{atK}°")}) = {Fixed(bc / Sin(atK), 2)}`" : $"`BK = BC`, `{C(amber, $"B hat(K) C = {atK}°")}`";
                case Chair: return $"`{C(green, $"B hat(C) L = {atC}°")}`, `BL` must be `{Fixed(bl, 1)}` m";
                case Slope: return slope.Closed ? $"`K hat(A) C = {Fixed(atA, 2)}°`" : "Which three sides does it have?";
            }
            return $"`{C(red, "AB")} * BC = {Num(ratio * ab * ab, 2)}` m²";
        }
        string About() => new[]
        {
            "The screen is vertical. The amber and green triangles lie on the ground. The purple triangle is sloping. Look straight at each one.", "The screen is a vertical rectangle, so all its angles are 90°. AC divides it into two right-angled triangles.",
            "This triangle is vertical. AB makes an angle of 90° with every line on the ground through B, so `A hat(B) K = 90°`.", "You look down at the ground. This triangle is horizontal. The short marks show that `BK = BC`.",
            $"You look down at the ground. Move Kagiso with the slider. Can you make BL {Fixed(bl, 1)} m long? The slider moves in steps of half a metre, so you can come close, but not exact.", "This triangle is sloping. Its corners are the top of the screen, the projector and C. It shares one side with each of the other triangles."
        }[view.Index];
        Action Look(int to, string say, bool names = false, bool exact = false) => () => { view.Index = to; letters = names; solved = exact; if (to == Chair) walk.Value = exact ? Math.Round(2 * cl) / 2 : 4; Message = say; };

        void Place()
        {
            V3 On(V3 from, double far, double way) => from + new V3(far * Unit * Cos(way), 0, far * Unit * Sin(way)); V3 up = V3.Up * (ab * Unit), b = new V3(-bc * Unit / 2, 0, 0), c = b * -1;
            solid.At['B'] = b; solid.At['C'] = c; solid.At['A'] = b + up; solid.At['D'] = c + up; solid.At['K'] = On(b, bc, 2 * atK - 180); solid.At['L'] = On(c, Cl, 180 + atC); solid.At['E'] = new V3(solid.At['K'].X, 0, 0);
        }
        protected override void Pose(double dt)
        {
            // The things stand just behind their points, so that the learner sees the points and the angles.
            Place(); solid.Hidden = Foot ? "" : "E"; var face = view.Index == Whole ? null : faces[view.Index - 1]; solid.Update(face, Foot ? "E" : "");
            var at = solid.At; double wide = bc * Unit, high = ab * Unit; screen.At = at['B']; screen["Cloth"].Scale = new V3(wide, high, 1); screen["Left"].Scale = screen["Right"].Scale = new V3(1, high, 1); screen["Right"].Move = screen["FootRight"].Move = new V3(wide, 0, 0); screen.Visible = face == null || view.Index == Screen;
            V3 to = (at['B'] + at['C']) * 0.5; double Turned(V3 from) => Math.Atan2(to.X - from.X, to.Z - from.Z) * 180 / Math.PI; V3 Behind(V3 p, double by) => p + (p - to).Unit * by; projector.Scale = 0.8; projector.At = Behind(at['K'], 0.22); projector.Turn = new V3(0, Turned(at['K']), 0); chair.At = Behind(at['L'], 0.2); chair.Turn = new V3(0, Turned(at['L']), 0); projector.Visible = face == null; chair.Visible = face == null;
        }

        // ---- the learner's own wrong values, for the answers that follow from them
        static double Or(Question q, double right) => q.Missed && q.TypedValue > 0 ? q.TypedValue : right;
        static Reply Sensible(double v, double most) => v > 0 && v < most ? Reply.Rounded(v, 2) : null;
        double SlopeFrom(double ak, double c, double k) => Arc((ak * ak + c * c - k * k) / (2 * ak * c));

        void Ask()
        {
            string area = Num(ratio * ab * ab, 2), rt = Num(ratio, 1), a = Num(ab, 2), b = Num(bc, 2), l = Fixed(bl, 1); int atB = 180 - 2 * atK;
            Questions.Add(proof = new Question
            {
                Number = "1.1", Concept = "Proof of the cosine rule", Marks = 5, Level = 1, Ask = "Look at `tri BCK` on the ground. Its angles are acute. Let `KC = b`, `BK = c` and `BC = k`. Prove that `b^2 = c^2 + k^2 - 2ck cos B`. Fill the gaps. The proof must work for every acute-angled triangle, so don't use `BK = BC`.",
                Gaps = new Gaps
                {
                    Rows = new[] { "Draw [0]. E lies on that side. | construction", "`KE^2 =` [1] | Pythagoras in `tri BKE`", "`EC =` [2] | E lies between B and C", "`b^2 = KE^2 + EC^2 =` [3] | Pythagoras in `tri CKE`", "`BE =` [4] | in `tri BKE`", "`:. b^2 = c^2 + k^2 - 2ck cos B` |" },
                    All = new[]
                    {
                        new Gap("`KE perp BC`", "`BE perp KC`", "`CE perp BK`") { Help = "At the end only `cos B` stands in the rule. The next line uses `KE` and `tri BKE`. From which corner does the height start?" }, new Gap("`c^2 - BE^2`", "`c^2 + BE^2`", "`b^2 - BE^2`") { Help = "The hypotenuse of `tri BKE` is BK. How long is BK in letters?" },
                        new Gap("`k - BE`", "`k + BE`", "`BE - k`") { Help = "BE and EC together make BC." }, new Gap("`c^2 - BE^2 + k^2 - 2k * BE + BE^2`", "`c^2 - BE^2 + k^2 - BE^2`", "`c^2 - BE^2 + k^2 + 2k * BE + BE^2`") { Help = "Multiply `(k - BE)(k - BE)` out. It has three terms." },
                        new Gap("`c cos B`", "`c sin B`", "`k cos B`") { Help = "BE lies next to `hat(B)`, and BK is the hypotenuse." }
                    }
                },
                Working = () => new[] { "Draw `KE perp BC`, with E on BC.", "`KE^2 = c^2 - BE^2`", "`b^2 = KE^2 + EC^2 = KE^2 + (k - BE)^2`", "`b^2 = c^2 - BE^2 + k^2 - 2k * BE + BE^2 = c^2 + k^2 - 2k * BE`", "`BE = c cos B`, so `b^2 = c^2 + k^2 - 2ck cos B`" },
                Why = "The cosine rule is the theorem of Pythagoras in two right-angled triangles that share the height KE.",
                Show = Look(Floor, "You look down at the triangle on the ground. Pythagoras needs a right angle. Which line would make two right-angled triangles, and leave `hat(B)` whole?", true), Prove = Look(Floor, "The purple line is KE. It stands at 90° to BC, and it divides BC into BE and EC.", true)
            });

            Questions.Add(height = new Question
            {
                Number = "1.2", Concept = "A side from an area and a ratio", Marks = 2, Level = 2, Unit = "m", Ask = "Calculate the length of AB, the height of the screen.", Reply = Reply.Exact(Num(ab, 2).Replace(",", ".")),
                Slips =
                {
                    new Slip { Code = "other-side", Typed = () => Fixed(bc, 2), Help = "That is the length of BC. The question asks for the height AB." }, new Slip { Code = "no-root", Typed = () => Fixed(ab * ab, 2), Help = "That is `AB^2`. One step is missing." },
                    new Slip { Code = "ratio-forgotten", Typed = () => Fixed(Math.Sqrt(ratio) * ab, 2), Help = "The screen is not a square. Write BC in terms of AB first." }, new Slip { Code = "ratio-not-divided", Typed = () => Fixed(ab * ratio * Math.Sqrt(ratio), 2), Help = $"`AB * BC = {area}` and BC is the longer side. Did you multiply where you must divide?" }
                },
                Working = () => new[] { $"`BC = {rt} * AB`, so `{area} = {rt} * AB * AB`", $"`AB^2 = {Num(ab * ab, 2)}`, so `AB = {a}` m" },
                Show = Look(Screen, $"This is the real shape of the screen. Let AB be `y`. How long is BC then? The area is {area} m²."), Prove = Look(Screen, $"The screen is {a} m high and {b} m wide. `{a} * {b} = {area}`.")
            });

            Questions.Add(diagonal = new Question
            {
                Number = "1.3", Concept = "Pythagoras in a vertical triangle", Marks = 2, Level = 1, Unit = "m", Ask = "Calculate the length of AC. Round your answer to TWO decimal places.", Reply = Reply.Rounded(ac, 2), Follow = () => { if (!height.Missed) return null; double v = height.TypedValue; return Sensible(Math.Sqrt(v * v * (1 + ratio * ratio)), 99); },
                Slips = { new Slip { Code = "no-root", Typed = () => Fixed(ac * ac, 2), Help = "That is `AC^2`. One step is missing." }, new Slip { Code = "sides-added", Typed = () => Fixed(ab + bc, 2), Help = "Add the squares of the sides, and then take the square root." }, new Slip { Code = "squares-subtracted", Typed = () => Fixed(Math.Sqrt(bc * bc - ab * ab), 2), Help = "AC lies opposite the angle of 90° at B, so it is the longest side of `tri ABC`." } },
                Working = () => new[] { $"`AC^2 = AB^2 + BC^2 = {a}^2 + {b}^2`", $"`AC = sqrt({Num(ab * ab + bc * bc, 2)}) = {Fixed(ac, 2)}` m" },
                Show = Look(Screen, "AC is a diagonal of the screen. Look at `tri ABC`. Where is its right angle?"), Prove = Look(Screen, "The other diagonal, BD, has the same length.")
            });

            Questions.Add(ground = new Question
            {
                Number = "1.4", Concept = "The sine rule on the ground", Marks = 3, Level = 2, Unit = "m", Ask = "Calculate the length of KC. Round your answer to TWO decimal places.", Reply = Reply.Rounded(kc, 2), Follow = () => height.Missed ? Sensible(ratio * height.TypedValue * Sin(atB) / Sin(atK), 99) : null,
                Slips =
                {
                    new Slip { Code = "rule-upside-down", Typed = () => Fixed(bc * Sin(atK) / Sin(atB), 2), Help = "Put each side above the sine of the angle opposite it. KC lies opposite `K hat(B) C`." }, new Slip { Code = "equilateral", Typed = () => Fixed(bc, 2), Help = $"Only BK and BC are equal, because the angle at K is {atK}° and not 60°. To find the angle at B, subtract both equal angles from 180°." },
                    new Slip { Code = "right-angle", Typed = () => Fixed(bc * Math.Sqrt(2), 2), Help = "`tri BCK` has no angle of 90°. It lies on the ground." }
                },
                Working = () => new[] { $"`BK = BC`, so `B hat(C) K = {atK}°` and `K hat(B) C = 180° - 2 * {atK}° = {atB}°`", $"`(KC)/(sin {atB}°) = {b}/(sin {atK}°)`", $"`KC = ({b} * sin {atB}°)/(sin {atK}°) = {Fixed(kc, 2)}` m" },
                Why = "The cosine rule in 1.1 gives the same length.",
                Show = Look(Floor, "You look down at the triangle on the ground. Two sides are equal. What does this say about two of the angles?"), Prove = Look(Floor, "KC lies opposite the angle at B. Both ratios in the formula are equal.")
            });

            double T2(double v) => Math.Round(v, 2, MidpointRounding.AwayFromZero); double cosA = 1 - kc * kc / (2 * ac * ac), atKA = (180 - atA) / 2; var near = from u in new[] { ac, T2(ac) } from w in new[] { ac, T2(ac) } from k in new[] { kc, T2(kc) } select SlopeFrom(u, w, k);
            Questions.Add(slope = new Question
            {
                Number = "1.5", Concept = "An angle in a sloping triangle", Marks = 4, Level = 3, Unit = "°", Ask = "Calculate the size of `K hat(A) C`, the angle between the cable KA and the diagonal AC. Round your answer to TWO decimal places.", Reply = Chained(atA, 2, near),
                Follow = () =>
                {
                    if (!height.Missed && !diagonal.Missed && !ground.Missed) return null; double h = Or(height, ab), ak = Math.Sqrt(h * h * (1 + ratio * ratio)), v = SlopeFrom(ak, Or(diagonal, ak), Or(ground, ratio * h * Sin(atB) / Sin(atK))); return Sensible(v, 180);
                },
                Slips =
                {
                    new Slip { Code = "angle-on-the-ground", Typed = () => Fixed(atB, 2), Help = "That is `K hat(B) C`, on the ground. A stands above B, so the angle at A is smaller." }, new Slip { Code = "other-angle", Typed = () => Fixed(atKA, 2), Help = "That is one of the angles at K and C. In the cosine rule, the side opposite the angle stands alone. Which side lies opposite the angle at A?" },
                    new Slip { Code = "cosine-only", Typed = () => Fixed(cosA, 2), Help = "That is `cos K hat(A) C`. Now find the angle." }, new Slip { Code = "sign-of-term", Typed = () => Fixed(180 - atA, 2), Help = "Check the signs when you make `cos K hat(A) C` the subject." }
                },
                Working = () => new[] { $"In `tri ABK`: `AK = sqrt({a}^2 + {b}^2) = {Fixed(ac, 2)}` m", "`KC^2 = AK^2 + AC^2 - 2 * AK * AC * cos K hat(A) C`", $"`cos K hat(A) C = ({Fixed(ac, 2)}^2 + {Fixed(ac, 2)}^2 - {Fixed(kc, 2)}^2)/(2 * {Fixed(ac, 2)} * {Fixed(ac, 2)}) = {Fixed(cosA, 4)}`", $"`K hat(A) C = {Fixed(atA, 2)}°`" },
                Why = "`AK = AC`, because `BK = BC` and AB is a side of both vertical triangles.",
                Show = Look(Slope, "You look straight at the sloping triangle. You know two of its sides. The third one, AK, belongs to a vertical triangle too: look at `tri ABK`."), Prove = Look(Slope, "Now you see the real size of the angle. In the whole scene it looks different, because you look at the triangle from one side.")
            });

            double p = -2 * bc * Cos(atC), q = bl * bl - bc * bc, other = bc * Cos(atC) - Math.Sqrt(bl * bl - bc * bc * Sin(atC) * Sin(atC));
            Questions.Add(place = new Question
            {
                Number = "1.6", Concept = "A quadratic equation from the cosine rule", Marks = 4, Level = 3, Unit = "m", Ask = $"Calculate how far Kagiso sits from C, if `B hat(C) L = {atC}°` and `BL = {l}` m. Round your answer to TWO decimal places.", Reply = Reply.Rounded(cl, 2),
                Follow = () => { if (!height.Missed) return null; double w = ratio * height.TypedValue; return w > 0 && w < bl ? Sensible(Root(w, atC, bl), 99) : null; },
                Slips =
                {
                    new Slip { Code = "negative-root", Typed = () => Fixed(other, 2), Help = "The equation has two roots. Can a distance be negative?" }, new Slip { Code = "sign-of-cosine", Typed = () => Fixed(-other, 2), Help = $"`cos {atC}°` is negative. What happens to the sign of the middle term?" },
                    new Slip { Code = "pythagoras", Typed = () => Fixed(Math.Sqrt(q), 2), Help = $"The theorem of Pythagoras needs an angle of 90°. Here the angle at C is {atC}°." }, new Slip { Code = "wrong-side-opposite", Typed = () => Fixed(Math.Sqrt(bc * bc + bl * bl - 2 * bc * bl * Cos(atC)), 2), Help = "You know the angle at C. The side opposite it is BL, and it stands alone in the cosine rule. Let `CL = x`." }
                },
                Working = () => new[] { $"Let `CL = x`: `{l}^2 = {b}^2 + x^2 - 2 * {b} * x * cos {atC}°`", $"`x^2 + {Fixed(p, 2)}x - {Fixed(q, 2)} = 0`", $"`x = (-{Fixed(p, 2)} +- sqrt({Fixed(p, 2)}^2 - 4(1)(-{Fixed(q, 2)})))/2`", $"`x = {Fixed(cl, 2)}` or `x = {Fixed(other, 2)}`. A distance is positive, so `CL = {Fixed(cl, 2)}` m" },
                Show = Look(Chair, $"You look down at `tri BCL`. Move Kagiso until BL is nearly {l} m. Then write an equation: let `CL = x`, and use the side opposite the angle that you know."), Prove = Look(Chair, $"Now CL is `{Fixed(cl, 2)}` m, and BL is `{l}` m, as it must be.", exact: true)
            });
        }
    }
}
