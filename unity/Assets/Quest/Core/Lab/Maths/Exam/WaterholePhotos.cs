using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.ProbabilityStage;

namespace Quest.Lab
{
    /// <summary>
    /// Photos of three waterholes lie on a table, one photo for each night. A frame goes round the photos of an event, so the photos are a Venn
    /// diagram that can be counted. Exclusive events lie next to each other. Independent events make straight blocks: one over the columns and one over the rows.
    /// In a set of events, 1 is the first event of the camera, 2 the second and 4 the third, added together.
    /// </summary>
    public class WaterholePhotos : MathsProblem
    {
        const int Most = 100; const string Night = "1F2937", White = "F8FAFC", Lit = "FACC15", Day = "FDE68A";
        static readonly string[] Inks = { "DC2626", "2563EB", "047857" }, Bands = { "DC2626", "2563EB", "16A34A" }, Pale = { "F87171", "7DB4FF", "4ADE9C" }, Paws = { "One", "Two", "Three" };
        static readonly string[] Marks = { "`L`: lions", "`Z`: zebras", "", "`E`: elephants", "`H`: hyenas", "", "`R`: rhinos", "`G`: giraffes", "`K`: kudus" };

        int lions, zebras, e, h;                                 // camera 1 in nights, camera 2 in tenths
        int wide, high, a, g, t, q, v, times, onlyK;             // camera 3: rhinos came on a of the columns and giraffes on g of the rows
        LabChoice camera; LabSlider guessZ, guessH, guessR, guessK; string formula; readonly bool[] lit = new bool[8];
        readonly Prop[] photos = new Prop[Most]; readonly Shape[] frames = new Shape[3]; readonly Sign[] names = new Sign[3], counts = new Sign[8];
        Question first, second, orNot, notBoth, rhinos, fill, kudus;

        public override string Id => "exam-probability-events";
        public override string Title => "Three waterholes at night";
        public override string Topic => MathsTopic.Probability;
        public override string Aim => "Use the rules for mutually exclusive and for independent events to find probabilities that are missing, with two and with three events.";
        int All3 => wide * high; int Both => a * g; int Rhinos => a * high; int Giraffes => g * wide; int Outside => (wide - a) * (high - g);
        public override string[] Problem => new[]
        {
            "Thandeka is a ranger in a game reserve near Hoedspruit. Three cameras watch three waterholes. She has one photo for each night. She chooses one photo of a camera at random.",
            $"Camera 1, 100 nights. `L`: lions came. `Z`: zebras came. `L` and `Z` are mutually exclusive events. `P(L) = {Num(lions / 100.0)}` and `P(L \"or\" Z) = {Num((lions + zebras) / 100.0)}`.",
            $"Camera 2, 100 nights. `E`: elephants came. `H`: hyenas came. `E` and `H` are independent events. `P(E) = {Num(e / 10.0)}` and `P(E \"or\" H) = {Num(1 - (10 - e) * (10 - h) / 100.0)}`.",
            $"Camera 3, {All3} nights. `R`: rhinos came. `G`: giraffes came. `K`: kudus came. `P(R \"and\" G \"and\" K) = {t}/{All3}`. Giraffes came on {Giraffes} nights. Giraffes and kudus came on {t + q} nights. Rhinos and giraffes, but no kudus, came on {Both - t} nights. Rhinos and kudus, but no giraffes, came on {Nights(v)}.",
            $"For camera 3, `R` and `G` are independent events, and `P(\"not \" (R \"or\" G)) = {times} * P(\"not \" (R \"or\" G \"or\" K))`."
        };
        static string Nights(int n) => n == 1 ? "1 night" : $"{n} nights";
        public override string[] PastPapers => new[]
        {
            "NSC May/June 2026 P1, question 10.2", "NSC May/June 2025 P1, question 10.1", "NSC May/June 2024 P1, question 11.1", "NSC May/June 2023 P1, question 10.2",
            "NSC May/June 2022 P1, question 10.2", "NSC November 2021 P1, question 12.1", "NSC November 2019 P1, question 11.1"
        };
        public override string Model => "Every night has the same chance to be chosen. The photos are sorted, not in the order of the nights. Animals at a real waterhole are almost never exactly independent.";
        public override string[] DataSheet => new[] { "`P(A \"or\" B) = P(A) + P(B) - P(A \"and\" B)`", "`P(A) = (n(A))/(n(S))`" };

        protected override void Build()
        {
            int N(int from, int to) => Random.Next(from, to + 1);
            do { lions = N(21, 48); zebras = N(21, 48); } while (lions == zebras || lions + 2 * zebras == 100 || lions + zebras > 89 || lions == 40 || lions == 42 || lions % 10 == 0 && zebras % 10 == 0);
            do { e = Any(Random, new[] { 2, 3, 4, 6, 7, 8 }); h = Any(Random, new[] { 2, 3, 4, 6, 7, 8 }); } while (e == h || e == 4 && h == 8);
            do
            {
                (wide, high) = Any(Random, new[] { (8, 6), (8, 7), (9, 7), (10, 6), (9, 8), (10, 7), (10, 8) }); a = N(2, wide - 2); g = N(2, high - 2); times = N(2, 3);
                t = N(3, 9); q = N(1, 5); v = N(1, 3); onlyK = Outside - Outside / times;
            }
            while (Both < 6 || Both - t < 2 || Both - t == t || Giraffes - Both - q < 2 || Rhinos - Both - v < 3 || Outside % times != 0 || Outside < 8 || Outside > 24 || Rhinos == Giraffes || Rhinos == All3 / 2 && Giraffes * 3 == All3);

            Scene.Room = "ProbabilityExamLookout"; void Fresh() { Clear(); Message = Say(); }
            camera = Choice("camera", "Camera", new[] { "1", "2", "3" }, Fresh);
            guessZ = Slider("z", "Nights with zebras: your guess", 0, 100 - lions, 1, 10); guessH = Slider("h", "Your guess for `P(H)`", 0.1, 0.9, 0.1, 0.5);
            guessR = Slider("r", "Nights with rhinos: your guess", Both + v, All3 - Giraffes + Both, 1, Both + v); guessK = Slider("k", "Nights with only kudus: your guess", 0, Outside, 1, 0);
            guessZ.Visible = () => camera.Index == 0; guessH.Visible = () => camera.Index == 1; guessR.Visible = () => camera.Index == 2 && !fill.Closed; guessK.Visible = () => camera.Index == 2 && fill.Closed;
            for (int i = 0; i < Most; i++) photos[i] = Scene.Add("ProbabilityExamPhoto", 0, 0.02);
            for (int m = 0; m < 8; m++) { int me = m; Button("part" + m, "A part of the photos", () => lit[me] = !lit[me]).InScene = true; counts[m] = Scene.Label("", 0, 0.2, 0); counts[m].Pixels = 15; }
            for (int i = 0; i < 3; i++) { frames[i] = Scene.Shape(Bands[i], 1, true); names[i] = Scene.Label("", 0, 0.1, 0, 0.2, Inks[i]); names[i].Pixels = 15; }
            Ask(); Read("Camera", () => $"{camera.Index + 1}"); Read("Photos", () => $"{Columns * Rows}");
            Formula = () => formula ?? (camera.Index == 0 ? $"`P(col({Pale[0]} ; L)) = {Num(lions / 100.0)}`,  `P(L \"or\" Z) = {Num((lions + zebras) / 100.0)}`" : camera.Index == 1 ? $"`P(col({Pale[0]} ; E)) = {Num(e / 10.0)}`,  `P(E \"or\" H) = {Num(1 - (10 - e) * (10 - h) / 100.0)}`" : $"`n(S) = {All3}`,  `n(col({Pale[1]} ; G)) = {Giraffes}`");
            Message = Say();
        }
        string Say() => camera.Index == 0 ? "One photo is one night. The slider is your guess for the zebras. Can the two frames share a photo? Tap a photo to colour its part." : camera.Index == 1 ? "One photo is one night. The slider is your guess for `P(H)`. Which photos are in both frames? Tap a photo to colour its part."
            : fill.Closed ? "Now the kudus are in the picture. The slider is your guess for the nights with only kudus." : "The slider is your guess for the rhinos. The kudus are not in the picture yet.";

        // ---- the photos
        int Columns => camera.Index == 2 ? wide : 10;
        int Rows => camera.Index == 2 ? high : 10;
        /// <summary>Which events happened on the night of this photo, as far as the guesses go.</summary>
        int Events(int col, int row)
        {
            bool one, two, three = false;
            if (camera.Index == 0) { int i = col * 10 + row; one = i < lions; two = !one && i < lions + guessZ.Value; }
            else if (camera.Index == 1) { one = col < e; two = row < Math.Round(guessH.Value * 10); }
            else
            {
                int under = high - g, low = row - g, r = fill.Closed ? Rhinos : (int)guessR.Value; two = low < 0; one = two ? col < a : col * under + low < r - Both;
                // The photos with kudus lie round the corner where the two blocks meet, so that one frame goes round all of them.
                if (fill.Closed) three = two ? (col < a ? (a - 1 - col) * g + g - 1 - row < t : (col - a) * g + g - 1 - row < q) : col < a ? (a - 1 - col) * under + low < v : (col - a) * under + low < guessK.Value;
            }
            return (one ? 1 : 0) + (two ? 2 : 0) + (three ? 4 : 0);
        }
        V3 Place(double col, double row) => new V3(col - (Columns - 1) / 2.0, 0.02, (Rows - 1) / 2.0 - row);

        string drawn = "";
        protected override void Pose(double dt)
        {
            double u = Columns / 2.0, d = Rows / 2.0; Fit(Scene, Box(-u - 0.3, u + 0.3, 0, 0, -d - (camera.Index == 2 ? 1 : 0.2), d + 1), 0, 82, 62, 56, 4);
            string key = $"{camera.Index} {guessZ.Value} {guessH.Value} {guessR.Value} {guessK.Value} {fill.Closed} {kudus.Closed} {string.Concat(lit)}"; if (key == drawn) return; drawn = key;
            int w = Columns, n = Rows; var hold = new int[w, n]; for (int c = 0; c < w; c++) for (int r = 0; r < n; r++) hold[c, r] = Events(c, r);
            for (int i = 0; i < Most; i++)
            {
                var p = photos[i]; p.Visible = i < w * n; if (!p.Visible) continue;
                int m = hold[i / n, i % n]; p.At = Place(i / n, i % n); p.Tap = "part" + m; p["Paper"].Colour = lit[m] ? Lit : White; string back = lit[m] ? Day : Night; p["Photo"].Colour = back;
                for (int k = 0; k < 3; k++) p[Paws[k]].Colour = (m >> k & 1) == 0 ? back : lit[m] ? Inks[k] : Pale[k];
            }
            for (int k = 0; k < 3; k++) { Frame(frames[k], hold, k); names[k].Text = Marks[camera.Index * 3 + k]; names[k].Visible = names[k].Text != "" && (k < 2 || fill.Closed); }
            // The names stand above the photos on the left and on the right, so that they also fit on a phone. The colour says which frame is meant.
            names[0].At = new V3(-w / 2.0 + 1.6, 0.1, n / 2.0 + 0.6); names[1].At = new V3(w / 2.0 - 1.5, 0.1, n / 2.0 + 0.6); names[2].At = new V3(Place(a, 0).X, 0.1, -n / 2.0 - 0.6);
            for (int m = 0; m < 8; m++)
            {
                var at = (from c in Enumerable.Range(0, w) from r in Enumerable.Range(0, n) where hold[c, r] == m select Place(c, r)).ToArray(); bool known = m != 0 && m != 4 || kudus.Closed;
                counts[m].Visible = camera.Index == 2 && fill.Closed && known && at.Length > 0; if (!counts[m].Visible) continue;
                double x = at.Average(p => p.X), z = at.Average(p => p.Z); var best = at.OrderBy(p => (p.X - x) * (p.X - x) + (p.Z - z) * (p.Z - z)).First(); counts[m].At = new V3(best.X, 0.2, best.Z); counts[m].Text = $"{at.Length}";
            }
        }
        /// <summary>A flat band on the inside of the edge of an event. Each event has its own distance from the edge, so that all the bands can be seen.</summary>
        void Frame(Shape shape, int[,] hold, int k)
        {
            var at = new List<V3>(); var tri = new List<int>(); int w = hold.GetLength(0), n = hold.GetLength(1); double y = 0.075 + 0.012 * k, off = 0.11 * k, thick = 0.11; bool In(int c, int r) => c >= 0 && r >= 0 && c < w && r < n && (hold[c, r] >> k & 1) == 1;
            void Box(double x0, double x1, double z0, double z1) { int i = at.Count; at.AddRange(new[] { new V3(x0, y, z0), new V3(x1, y, z0), new V3(x1, y, z1), new V3(x0, y, z1) }); tri.AddRange(new[] { i, i + 3, i + 2, i, i + 2, i + 1 }); }
            for (int c = 0; c < w; c++) for (int r = 0; r < n; r++) if (In(c, r))
                    {
                        var p = Place(c, r); double e0 = 0.5 - off, e1 = e0 - thick; bool left = In(c - 1, r), right = In(c + 1, r), up = In(c, r - 1), down = In(c, r + 1);
                        double x0 = p.X - (left ? 0.5 : e0), x1 = p.X + (right ? 0.5 : e0), z0 = p.Z - (down ? 0.5 : e0), z1 = p.Z + (up ? 0.5 : e0);
                        if (!left) Box(p.X - e0, p.X - e1, z0, z1); if (!right) Box(p.X + e1, p.X + e0, z0, z1); if (!up) Box(x0, x1, p.Z + e1, p.Z + e0); if (!down) Box(x0, x1, p.Z - e0, p.Z - e1);
                        // The inner corners, where the edge turns round a photo that is not in the event.
                        foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) if ((i < 0 ? left : right) && (j < 0 ? up : down) && !In(c + i, r + j)) Box(i < 0 ? p.X - 0.5 : p.X + e1, i < 0 ? p.X - e1 : p.X + 0.5, j < 0 ? p.Z + e1 : p.Z - 0.5, j < 0 ? p.Z + 0.5 : p.Z - e1);
                    }
            shape.Set(at, tri); shape.Visible = tri.Count > 0;
        }

        void Clear() { for (int i = 0; i < 8; i++) lit[i] = false; formula = null; }
        Action Look(int which, string say, Func<int, bool> shade = null, string form = null, bool right = false) => () =>
        {
            camera.Index = which; Clear(); for (int i = 0; i < 8; i++) lit[i] = shade != null && shade(i); formula = form; Message = say; if (!right) return;
            if (which == 0) guessZ.Value = zebras; else if (which == 1) guessH.Value = h / 10.0; else { guessR.Value = Rhinos; if (kudus.Closed) guessK.Value = onlyK; }
        };

        // ---- the questions
        void Ask()
        {
            string D(double p) => Num(Math.Round(p, 4)); string pl = D(lions / 100.0), or1 = D((lions + zebras) / 100.0), pz = D(zebras / 100.0);
            Questions.Add(new Question
            {
                Number = "1.1.1", Concept = "The complement of an event", Marks = 1, Level = 1, Ask = "Look at camera 1. What is the probability that NO lions came on the night of the photo?", Reply = Reply.Exact(D(1 - lions / 100.0)),
                Slips = { new Slip { Code = "the-event-itself", Typed = () => pl, Help = "That is `P(L)`, the probability that lions came. The question asks for the other nights." } },
                Working = () => new[] { $"`P(\"not \" L) = 1 - P(L) = 1 - {pl} = {D(1 - lions / 100.0)}`" },
                Show = Look(0, "Every photo either has lions on it or not. What do the two probabilities add up to?")
            });
            Questions.Add(first = new Question
            {
                Number = "1.1.2", Concept = "P(B) for mutually exclusive events", Marks = 2, Level = 2, Uses = new[] { "camera", "z" }, Ask = "Look at camera 1. Calculate `P(Z)`.", Reply = Reply.Exact(pz),
                Slips = { new Slip { Code = "added", Typed = () => D((2 * lions + zebras) / 100.0), Help = "The nights with lions are already a part of `P(L \"or\" Z)`." }, new Slip { Code = "outside-both", Typed = () => D(1 - (lions + zebras) / 100.0), Help = "That is the probability that no lions and no zebras came." } },
                Working = () => new[] { "`P(L \"or\" Z) = P(L) + P(Z)`, because `P(L \"and\" Z) = 0`", $"`P(Z) = {or1} - {pl} = {pz}`" },
                Show = Look(0, "Mutually exclusive events never happen together, so no photo lies in both frames. How many photos must the two frames hold together?"), Prove = Look(0, $"{lions} photos with lions and {zebras} other photos with zebras: {lions + zebras} photos in the two frames.", null, $"`P(L \"or\" Z) = {pl} + {pz} = {or1}`", true)
            });

            double x = e / 10.0, y = h / 10.0; string pe = D(x), or2 = D(1 - (1 - x) * (1 - y)), ph = D(y);
            Questions.Add(new Question
            {
                Number = "1.2.1", Concept = "Independent is not mutually exclusive", Marks = 1, Level = 1, Ask = "Look at camera 2. Are the events `E` and `H` mutually exclusive? Choose the answer with the correct reason.",
                Options = new[] { "No, because `P(E \"and\" H) != 0`.", "Yes, because independent events are always mutually exclusive.", "Yes, because `E` does not change the probability of `H`.", "No, because `P(E \"or\" H) != 1`." },
                Why = "The events are independent, so `P(E \"and\" H) = P(E) * P(H)`. Neither of these probabilities is 0, so their product is not 0: some photos show elephants and hyenas.",
                Slips = { new Slip { Option = 1, Code = "independent-as-exclusive", Help = "\"Independent\" and \"mutually exclusive\" are two different ideas." }, new Slip { Option = 2, Code = "independence-as-reason", Help = "That is what \"independent\" means. When are events mutually exclusive?" }, new Slip { Option = 3, Code = "exhaustive-as-exclusive", Help = "That says only that on some nights neither of them came." } },
                Show = Look(1, "Mutually exclusive events can't happen on the same night. Look for photos with two kinds of paws."), Prove = Look(1, "The yellow photos show elephants and hyenas on the same night.", m => m == 3)
            });
            Questions.Add(second = new Question
            {
                Number = "1.2.2", Concept = "P(B) for independent events", Marks = 3, Level = 3, Uses = new[] { "camera", "h" }, Ask = "Calculate `P(H)`.", Reply = Reply.Exact(ph),
                Slips = { new Slip { Code = "exclusive-rule", Typed = () => D((1 - x) * y), Help = "You used the rule for mutually exclusive events. Here `P(E \"and\" H)` is not 0." }, new Slip { Code = "divided", Typed = () => $"{or2}/{pe}", Help = "`P(E \"and\" H) = P(E) * P(H)`, but the problem gives `P(E \"or\" H)`." } },
                Working = () => new[] { $"`P(E \"or\" H) = P(E) + P(H) - P(E \"and\" H)`, so `{or2} = {pe} + P(H) - {pe} * P(H)`", $"`{D(1 - (1 - x) * (1 - y) - x)} = {D(1 - x)} * P(H)`", $"`P(H) = {ph}`" },
                Show = Look(1, "The photos in both frames are in `P(E)` and in `P(H)`. The events are independent: how do you write `P(E \"and\" H)`?", m => m == 3), Prove = Look(1, $"{e} columns and {h} rows. {e * h} photos lie in both frames, so they may be counted only once.", m => m == 3, $"`{pe} + {ph} - {pe} * {ph} = {or2}`", true)
            });
            // The learner's own P(H), when it was wrong but can be a probability.
            double? Mine() => second.Missed && second.TypedValue is double p && p > 0 && p < 1 ? p : (double?)null; string Own(double p) => Num(p, 8);
            Questions.Add(orNot = new Question
            {
                Number = "1.2.3", Concept = "P(A or not B)", Marks = 2, Level = 3, Ask = "Calculate `P(E \"or not\" H)`.", Reply = Reply.Exact(D(1 - (1 - x) * y)),
                Slips =
                {
                    new Slip { Code = "or-as-and", Typed = () => D(x * (1 - y)), Help = "That is `P(E \"and not\" H)`. \"Or\" takes in more photos." }, new Slip { Code = "both-counted-twice", Typed = () => D(x + 1 - y), Help = "You counted the photos with elephants and without hyenas twice." },
                    new Slip { Code = "not-forgotten", Typed = () => or2, Help = "That is `P(E \"or\" H)`." }, new Slip { Code = "only-b", Typed = () => D((1 - x) * y), Help = "That is the only part that does not belong to the event." }
                },
                Follow = () => Mine() is double p ? Reply.Exact(Own(1 - (1 - x) * p), rounded: 2) : null,
                Working = () => new[] { $"`P(E \"or not\" H) = P(E) + P(\"not \" H) - P(E \"and not\" H) = {pe} + {D(1 - y)} - {pe} * {D(1 - y)}`", $"`= {D(1 - (1 - x) * y)}`, or `1 - P(\"only \" H) = 1 - {D((1 - x) * y)} = {D(1 - (1 - x) * y)}`" },
                Show = Look(1, "Tap every part with elephants, and every part without hyenas. How many parts stay dark?", null, null, true), Prove = Look(1, $"Only the {(10 - e) * h} photos with hyenas and without elephants stay dark.", m => m != 2, $"`P(E \"or not\" H) = 1 - {D((1 - x) * y)} = {D(1 - (1 - x) * y)}`", true)
            });
            Questions.Add(notBoth = new Question
            {
                Number = "1.2.4", Concept = "P(not A or not B)", Marks = 2, Level = 3, Ask = "Calculate `P(\"not \" E \"or not\" H)`.", Reply = Reply.Exact(D(1 - x * y)),
                Slips =
                {
                    new Slip { Code = "neither", Typed = () => D((1 - x) * (1 - y)), Help = "That is the probability that neither of them came. A night with only elephants is also in \"not `H`\"." }, new Slip { Code = "both", Typed = () => D(x * y), Help = "That is `P(E \"and\" H)`. Which photos are not in both frames?" },
                    new Slip { Code = "both-counted-twice", Typed = () => D(2 - x - y), Help = "You counted the nights without both of them twice." }
                },
                Follow = () => Mine() is double p ? Reply.Exact(Own(1 - x * p), rounded: 2) : null,
                Working = () => new[] { $"`P(\"not \" E \"or not\" H) = 1 - P(E \"and\" H) = 1 - {pe} * {ph}`", $"`= {D(1 - x * y)}`" },
                Show = Look(1, "Tap every part without elephants, and every part without hyenas. Which part is the only one that stays dark?", null, null, true), Prove = Look(1, $"Only the {e * h} photos with both animals stay dark.", m => m != 3, $"`P(\"not \" E \"or not\" H) = 1 - {D(x * y)} = {D(1 - x * y)}`", true)
            });

            int n = All3, s = Both - t, onlyG = Giraffes - Both - q, onlyR = Rhinos - Both - v, none = Outside / times, either = Rhinos + Giraffes - Both; string P(int k) => $"{k}/{n}";
            Questions.Add(rhinos = new Question
            {
                Number = "1.3.1", Concept = "Use independence to find a number", Marks = 3, Level = 3, Unit = "nights", Uses = new[] { "camera", "r" }, Ask = "Look at camera 3. On how many nights did rhinos come?", Reply = Reply.Exact($"{Rhinos}"),
                Slips = { new Slip { Code = "third-event-forgotten", Typed = () => new Fraction(s * n, Giraffes).ToString(), Help = "`R \"and\" G` has two parts: with kudus and without kudus." }, new Slip { Code = "both-only", Typed = () => $"{Both}", Help = "That is the number of nights with rhinos and giraffes. Now use that `R` and `G` are independent." }, new Slip { Code = "probability-for-number", Typed = () => new Fraction(Rhinos, n).ToString(), Help = "That is `P(R)`. The question asks for the number of nights." } },
                Working = () => new[] { $"`n(R \"and\" G) = {t} + {s} = {Both}`, and `P(R \"and\" G) = P(R) * P(G)`", $"`{P(Both)} = (n(R))/{n} * {P(Giraffes)}`", $"`n(R) = {Both} * {n}/{Giraffes} = {Rhinos}`" },
                Show = Look(2, "Independent means: rhinos came on the same part of the nights with giraffes as of all the nights. How many of the yellow photos show rhinos too?", m => (m & 2) > 0), Prove = Look(2, "The red frame is a straight block now. It holds the same part of the giraffe rows as of all the rows.", m => (m & 3) == 3, $"`P(R \"and\" G) = {P(Rhinos)} * {P(Giraffes)} = {P(Both)}`", true)
            });
            Gap Of(string help, int right, params int[] wrong) => new Gap(new[] { right }.Concat(wrong.Concat(Enumerable.Range(1, 9).Select(k => right + k)).Where(w => w > 0 && w != right).Distinct().Take(3)).Select(w => $"`{w}`").ToArray()) { Help = help };
            Questions.Add(fill = new Question
            {
                Number = "1.3.2", Concept = "Fill in a Venn diagram with three events", Marks = 3, Level = 2, Ask = "Complete the Venn diagram for camera 3.",
                Gaps = new Gaps
                {
                    Heads = new[] { "Part of the diagram", "Nights" }, Rows = new[] { $"`R`, `G` and `K` | `{t}`", $"`R` and `G`, not `K` | `{s}`", $"`R` and `K`, not `G` | `{v}`", "`G` and `K`, not `R` | [0]", "Only `G` | [1]", "Only `R` | [2]" },
                    All = new[] { Of("The number for giraffes and kudus includes the nights with rhinos.", q, t + q, t, s + q), Of("Take away every part that `G` shares with another event.", onlyG, Giraffes - s - t, Giraffes - t - q, Giraffes - s - t - t - q), Of("Take away every part that `R` shares with another event.", onlyR, Rhinos - Both, Rhinos - s - v, Rhinos - t - v) }
                },
                Why = $"`G` and `K`, not `R`: `{t + q} - {t} = {q}`. Only `G`: `{Giraffes} - {t} - {s} - {q} = {onlyG}`. Only `R`: `{Rhinos} - {t} - {s} - {v} = {onlyR}`.",
                Show = Look(2, $"The yellow photos are the {Giraffes} nights with giraffes. On paper, divide them into four parts: with and without rhinos, and with and without kudus.", m => (m & 2) > 0, null, true), Prove = Look(2, "The green frame shows the nights with kudus. The part with only kudus is still your guess.", null, $"`n(G) = {t} + {s} + {q} + {onlyG} = {Giraffes}`", true)
            });
            Questions.Add(kudus = new Question
            {
                Number = "1.3.3", Concept = "Only the third event", Marks = 3, Level = 4, Unit = "nights", Uses = new[] { "camera", "k" }, Ask = "On how many nights did only kudus come?", Reply = Reply.Exact($"{onlyK}"),
                Slips = { new Slip { Code = "all-outside", Typed = () => $"{Outside}", Help = "These are all the nights without rhinos and giraffes. On some of them, no kudus came." } },
                Follow = () => rhinos.Missed && rhinos.TypedValue is double r && r == Math.Floor(r) && r > Both && n - (r + Giraffes - Both) is double left && left > 0 && left % times == 0 ? Reply.Exact($"{(int)(left - left / times)}") : null,
                Working = () => new[] { $"`n(\"not \" (R \"or\" G)) = {n} - ({Rhinos} + {Giraffes} - {Both}) = {Outside}`", $"`{Outside} = {times} * n(\"none\")`, so `n(\"none\") = {none}`", $"Only `K`: `{Outside} - {none} = {onlyK}`" },
                Show = Look(2, "The yellow photos show no rhinos and no giraffes. Which two parts do they have? What does the last clue say about these parts?", m => (m & 3) == 0), Prove = Look(2, $"{Outside} photos lie outside the red and the blue frame. {onlyK} of them show kudus, and {none} show no animals.", m => m == 4, $"`{Outside} = {times} * {none}`,  `{Outside} - {none} = {onlyK}`", true)
            });
            if (none != onlyK) kudus.Slips.Add(new Slip { Code = "none-for-only", Typed = () => $"{none}", Help = "That is the number of nights on which none of the three came." });
        }
    }
}
