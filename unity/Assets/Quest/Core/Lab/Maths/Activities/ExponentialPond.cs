using System;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// Water plants spread over a farm dam, and later they are cleared. The learner sees three weeks, predicts a later week, and
    /// lets the time run. 1 unit along x is one week, and half a unit up is 100 m² of plants. The dam is full at 1 600 m².
    /// </summary>
    public class ExponentialPond : FunctionsActivity
    {
        const int Full = 16; const double High = 0.5;
        static readonly Fraction[] Bases = { new Fraction(1, 4), new Fraction(1, 3), new Fraction(1, 2), 2, 3, 4 };
        class Dam { public double A, Q; public Fraction B; public int Ask, End; public string Story; public double At(double t) => A * Math.Pow(B.Value, t) + Q; public double Said = double.NaN; public bool Kept, Ran; }

        Dam[] dams; int turn; double time = 2; bool running; Dam Now => dams[turn];
        LabChoice view; LabSlider flag, a, b, p, q; Plane plane; Curve path, own; Outline floor, post; readonly Spot[] weeks = new Spot[12]; Prop pond; Sign photo; Handle grip; Spot start; double last = 1; (double x, double y)? mark;

        public override string Id => "exponential-pond";
        public override string Title => "Weeds on the dam";
        public override string Aim => "Predict how fast water plants spread and disappear, and find out what `a`, `b` and `q` do in `y = a * b^(x - p) + q`.";
        public override string[] Method => new[]
        {
            "Look at the first three dots. By which number is the area multiplied each week?",
            "Drag the flag to your prediction. Then let the weeks run, and record.",
            "Do the same for all three dams. What is different in the third one?",
            "Make your own function, and look for the line that the graph never reaches. Then answer the questions."
        };
        public override string Model => "Real plants grow more slowly in winter and when the dam is almost full, and workers do not clear exactly the same part every week. The photo shows 16 large plants of 100 m² each.";
        public override string[] DataSheet => new[] { "`y = a * b^(x - p) + q`, with `b > 0` and `b != 1`, has the asymptote `y = q`.", "`b^0 = 1`, and `b^(-x) = (1/b)^x`." };

        double G(double x) => a.Value * Math.Pow(Bases[(int)b.Value].Value, x - p.Value) + q.Value;
        bool AtDam => view.Index == 0;
        static string Area(double y) => $"{Quest.Text.Num(Math.Round(y * 100, 1), 1)} m²";

        protected override void Build()
        {
            dams = new[]
            {
                One(new Dam { A = 0.5, B = 2, Ask = 4, End = 5 }, new Dam { A = 0.25, B = 2, Ask = 5, End = 6 }, new Dam { A = 2, B = new Fraction(3, 2), Ask = 4, End = 5 }),
                One(new Dam { A = 16, B = new Fraction(1, 2), Ask = 4, End = 9 }, new Dam { A = 16, B = new Fraction(3, 4), Ask = 4, End = 11 }, new Dam { A = 12, B = new Fraction(1, 2), Ask = 4, End = 9 }),
                One(new Dam { A = 12, B = new Fraction(1, 2), Q = 4, Ask = 10, End = 11 }, new Dam { A = 12, B = new Fraction(1, 2), Q = 3, Ask = 10, End = 11 }, new Dam { A = 8, B = new Fraction(1, 2), Q = 5, Ask = 10, End = 11 })
            };
            dams[0].Story = "Dam 1. Water hyacinth spreads over this dam near Brits. The dots show weeks 0, 1 and 2.";
            dams[1].Story = "Dam 2. Workers clear the same part of the plants every week.";
            dams[2].Story = "Dam 3. Workers clear plants here too, but a part of this dam is too deep for them.";

            Scene.Room = "FunctionsDam"; pond = Scene.Add("FunctionsPond"); pond.Scale = 1.5; pond.Turn = new V3(-68, 0, 0); photo = Scene.Label("Seen from a drone", 0, 0, 0); photo.Pixels = 13;
            plane = new Plane(Scene, -1, 11.6, -1, 17, 1, High) { BoardAlpha = 0.8, StepX = 1 };
            floor = plane.Line(LineQ); floor.Dashed = true; post = plane.Line(Wait); post.Pixels = 2; post.Dashed = true;
            path = plane.Curve(LineP, x => Now.At(x)); path.Pixels = 4.5; own = plane.Curve(LineP, G); own.Pixels = 4.5;
            for (int i = 0; i < weeks.Length; i++) { weeks[i] = plane.Spot(Night, 1000, 1000); weeks[i].Pixels = 5; }
            start = plane.Spot("B91C1C", 0, 0, "P", 30);

            view = Choice("view", "What do you want to do?", new[] { "Predict the dams", "Make my own function" });
            flag = Slider("flag", "Your prediction", 0, 16, 0.25, 8, "× 100 m²"); flag.Visible = () => AtDam && !Now.Ran;
            var go = Button("run", "Let the weeks run", () => { if (running) return; if (!Now.Ran) Now.Said = flag.Value; time = 2; running = true; Message = "Watch the photo and the graph."; }, true); go.Visible = () => AtDam && !Looking && !Now.Kept; go.Enabled = () => !running; go.Text = () => Now.Ran ? "Run it again" : "Let the weeks run";
            Button("next", "Next dam", () => { turn++; Resume(); }, true).Visible = () => AtDam && !Looking && Now.Kept && turn < 2;
            a = Slider("a", "`a`: stretches or turns it over", -4, 6, 1, 1, "", () => { if (a.Value == 0) a.Value = last > 0 ? -1 : 1; last = a.Value; }); b = Slider("b", "`b`: grows or shrinks", 0, 5, 1, 3); b.Format = v => Bases[(int)v].ToString();
            p = Slider("p", "`p`: moves it left or right", -4, 4, 1, 0); q = Slider("q", "`q`: moves the asymptote", -6, 6, 1, 0); foreach (var s in new[] { a, b, p, q }) s.Visible = () => !AtDam;
            BackButton("Back to my dams");
            grip = plane.Grip("flag", "flag of your prediction", 4, 8, (x, y) => flag.Set(y), 0.25, Wait);

            Formula = () => AtDam ? (Now.Kept || Now.Ran && !running ? $"`y = {Exponential(Now.A, Now.B, 0, Now.Q, true)}`" : "`y = ?`") : $"`y = {Exponential(a.Value, Bases[(int)b.Value], p.Value, q.Value, true)}`";
            Read("Week", () => AtDam ? Num(Math.Floor(time + 1e-9)) : "–"); Read("The plants cover", () => AtDam ? Area(Now.At(time)) : "–");
            Table.Columns = new[] { new Column("Dam", "", 0), new Column("Each week the changing part is multiplied by"), new Column("Your prediction", "100 m²"), new Column("It was", "100 m²") }; Table.Needed = 3; Table.MaxRows = 3;
            Ask(); Resume();
        }

        protected override void Clear() { running = false; mark = null; }
        protected override void Resume()
        {
            view.Index = 0; time = Now.Ran ? Now.End : 2; flag.Value = 8;
            Message = Now.Kept && turn == 2 ? "All three dams are recorded. Make your own function, or answer the questions." : $"{Now.Story} How much will be covered in week {Now.Ask}?";
        }
        void Set(double toA, int toB, double toP, double toQ) { view.Index = 1; a.Set(toA); b.Set(toB); p.Set(toP); q.Set(toQ); }

        protected override void Tick(double dt)
        {
            if (AtDam) plane.Window(-1, 11.6, -1, 17); else plane.Window(-6, 6, -7, 9); plane.Fill(70, 64);
            plane.NameX = AtDam ? "`x` (weeks)" : "`x`"; plane.NameY = AtDam ? "`y` (100 m²)" : "`y`"; plane.StepY = AtDam ? 2 : 1;
            if (running)
            {
                time += dt * (Now.End > 7 ? 1.9 : 1.1);
                if (time >= Now.End)
                {
                    time = Now.End; running = false; Now.Ran = true; double real = Now.At(Now.Ask), off = Math.Abs(real - Now.Said);
                    Message = Looking ? Message : off < Math.Max(0.3, real * 0.08) ? $"Very good. You said {Area(Now.Said)}, and in week {Now.Ask} it was {Area(real)}. Record it." : $"You said {Area(Now.Said)}, but in week {Now.Ask} it was {Area(real)}. {(turn == 2 ? "One part never goes away." : "Divide each week by the week before.")} Record it.";
                }
            }
            double y = Now.At(time); bool grows = Now.B.Value > 1; var at = grows ? new V3(2.05, 6.15, -0.5) : new V3(8.6, 6.0, -0.5);
            pond.Visible = AtDam; photo.Visible = AtDam && Scene.ScreenHigh > 450; pond.At = at; photo.At = at + new V3(0, -1.72, -0.3);
            for (int i = 0; i < Full; i++) { double part = Math.Max(0, Math.Min(1, y - i)); var pad = pond["Pad" + (i + 1)]; pad.Visible = part > 0.02; pad.Scale = V3.One * Math.Max(0.02, Math.Sqrt(part)); }
            path.Visible = AtDam && time > 2; path.From = 0; path.To = time; own.Visible = !AtDam;
            for (int i = 0; i < weeks.Length; i++) { if (AtDam && i <= Math.Max(2, time) + 1e-9 && Now.At(i) <= 17) weeks[i].To(i, Now.At(i)); else Away(weeks[i]); if (i == 0 && !AtDam && mark is (double, double) m) weeks[0].To(m.x, m.y); weeks[i].Colour = i == Now.Ask ? "B91C1C" : Night; }
            bool ask = AtDam && !Now.Kept; double said = Now.Ran || running ? Now.Said : flag.Value;
            grip.Visible = ask && !Looking; grip.Enabled = () => !Now.Ran && !running; plane.Put(grip, Now.Ask, double.IsNaN(said) ? 8 : said); post.Visible = grip.Visible; post.To((Now.Ask, 0), (Now.Ask, 17));
            floor.Visible = !AtDam || turn == 2 && Now.Ran && !running; double level = AtDam ? Now.Q : q.Value; floor.To((plane.X0, level), (plane.X1, level));
            if (!AtDam && Math.Abs(G(0)) < 9) { start.To(0, G(0)); start.Name.Text = $"`({0} ; {Num(G(0), 2)})`"; start.Name.Visible = true; } else { Away(start); start.Name.Visible = false; }
        }

        protected override Cell[] Measure()
        {
            if (Looking) { Message = "Go back to your dams first."; return null; }
            if (!AtDam) { Message = "Record belongs to the dams. Choose Predict the dams."; return null; }
            if (running || !Now.Ran) { Message = "Set your flag, and let the weeks run first."; return null; }
            if (Now.Kept) { Message = "This dam is recorded already."; return null; }
            Now.Kept = true; Message = turn < 2 ? "Recorded. Press Next dam." : "All three dams are done. The area comes nearer and nearer to the green line. This line is the asymptote.";
            return new Cell[] { turn + 1, $"`{Now.B}`", Now.Said, Now.At(Now.Ask) };
        }

        // ---- the questions
        void Ask()
        {
            int ga = 1, gb = 3, gq = 1; string g = ""; var seen = new System.Collections.Generic.HashSet<int>(); int B(int i) => (int)Bases[i].Value;
            // Each question gets its own function, because the graph that proves one answer would give the next one away.
            Action Graph() { int x = ga, y = gb, z = gq; return () => Set(x, y, 0, z); }
            void New() { do { ga = One(1, 2, 3, -1, -2); gb = One(3, 4); gq = Side() * One(2, 3, 4, 5); } while (ga + gq == 0 || Math.Abs(ga + gq) > 6 || !seen.Add(gq)); g = $"g(x) = {Exponential(ga, Bases[gb], 0, gq)}"; }
            New(); int aa = ga, ab = gb, aq = gq;
            Questions.Add(new Question
            {
                Concept = "Asymptote", Marks = 1, Level = 1, Ask = $"Write down the equation of the asymptote of `{g}`.", Uses = new[] { "q" },
                Reply = Hinted(Reply.Equation($"y = {aq}"), "an equation, such as y = 7"), Slips = { new Slip { Code = "vertical-line", Typed = () => $"x = {aq}", Help = "The asymptote of an exponential graph is horizontal." }, new Slip { Code = "sign-of-q", Typed = () => $"y = {-aq}", Help = "`q` keeps the sign that you see." } },
                Working = () => new[] { $"`{Exponential(aa, Bases[ab], 0, 0)}` comes near 0, but is never 0", $"`y = {aq}`" },
                Show = Look("This is another graph. Move `q`. What does the green line do?", () => Set(1, 3, 0, 1)), Prove = Look("The graph comes nearer and nearer to the green line on the left.", Graph())
            });
            New(); int ia = ga, ib = gb, iq = gq;
            Questions.Add(new Question
            {
                Concept = "y-intercept", Marks = 2, Level = 2, Ask = $"Calculate the coordinates of the `y`-intercept of `{g}`.",
                Reply = Reply.Point($"(0 ; {ia + iq})"), Slips = { new Slip { Code = "power-zero-is-zero", Typed = () => $"(0 ; {iq})", Help = "`b^0` is not 0. Which number is it?" }, new Slip { Code = "power-zero-is-b", Typed = () => $"(0 ; {ia * B(ib) + iq})", Help = "You used `b^0 = b`. What is `b^0`?" } },
                Working = () => new[] { $"`g(0) = {Exponential(ia, Bases[ib], 0, iq).Replace("^x", "^0")}`", $"`g(0) = {ia}{Plus(iq)} = {ia + iq}`", $"`(0 ; {ia + iq})`" },
                Prove = Look("The red point is the `y`-intercept.", Graph())
            });
            New(); int ra = ga, rb = gb, rq = gq;
            Questions.Add(new Question
            {
                Concept = "Range", Marks = 1, Level = 2, Ask = $"Write down the range of `{g}`.",
                Reply = Hinted(Reply.Interval(ra > 0 ? $"y > {rq}" : $"y < {rq}"), "such as y > 7"), Slips = { new Slip { Code = "other-side", Typed = () => ra > 0 ? $"y < {rq}" : $"y > {rq}", Help = "Look at the sign of `a`. Is the graph above or below its asymptote?" }, new Slip { Code = "asymptote-included", Typed = () => ra > 0 ? $"y >= {rq}" : $"y <= {rq}", Help = "Does the graph ever reach its asymptote?" } },
                Working = () => new[] { $"`{B(rb)}^x > 0` for all `x`, and `a = {ra}` is {(ra > 0 ? "positive" : "negative")}", ra > 0 ? $"`y > {rq}`" : $"`y < {rq}`" },
                Show = Look("Move `a` below 0 and back. On which side of the green line is the graph?", () => Set(2, 3, 0, 1)), Prove = Look(ra > 0 ? "The whole graph is above the green line." : "The whole graph is below the green line.", Graph())
            });
            int d = One(2, 3, 4), e = One(2, 3, 5);
            Questions.Add(new Question
            {
                Concept = "Which graphs decrease", Marks = 2, Level = 2, Ask = "Which of these functions always decrease from left to right? Choose all of them.",
                Options = new[] { $"`y = {d} * (1/3)^x`", $"`y = {e}^(-x)`", $"`y = -{d}^x + {e}`", $"`y = {e}^x - {d}`", $"`y = {d + 1}^(x - 2)`" }, Rights = new[] { 0, 1, 2 },
                Why = $"`y` falls when the base is between 0 and 1 and `a > 0`. `{e}^(-x)` is the same as `(1/{e})^x`. A minus sign in front turns a rising graph over.",
                Slips = { new Slip { Option = 3, Code = "minus-q-falls", Help = "Taking a number away moves the graph down, but it still rises." }, new Slip { Option = 4, Code = "minus-p-falls", Help = "The minus sign with `x - 2` moves the graph to the right. It still rises." } },
                Show = Look("Try a base smaller than 1. Then try a negative `a` with a base larger than 1.", () => Set(2, 3, 0, 0))
            });
            int ha = One(2, 3, 4), hb = One(1, 2, 3, 4), hq = -One(1, 2, 3), at = One(1, 2); Fraction hf = Bases[hb]; Fraction Pow(int n) => n == 1 ? hf : hf * hf;
            while (!(Pow(at) * ha).IsWhole || (Pow(at) * ha + hq).Value > 12) { ha = One(2, 3, 4); hb = One(1, 2, 3, 4); at = One(1, 2); hf = Bases[hb]; }
            Fraction hy = Pow(at) * ha + hq; string h = Exponential(ha, hf, 0, hq);
            Questions.Add(new Question
            {
                Concept = "Find the equation", Marks = 4, Level = 3, Ask = $"The graph of `h(x) = a * b^x + q` has the asymptote `y = {hq}`. It goes through `(0 ; {ha + hq})` and `({at} ; {hy})`. Determine the equation of `h`.",
                Reply = Reply.Equation($"y = {h}"), Slips = { new Slip { Code = "a-is-intercept", Typed = () => $"y = {Exponential(ha + hq == 0 ? 1 : ha + hq, hf, 0, hq)}", Help = "`a` is not the `y`-intercept itself. Substitute `(0 ; …)`, and don't forget `q`." }, new Slip { Code = "forgot-q", Typed = () => $"y = {Exponential(ha, hf, 0, 0)}", Help = "Your `a` and `b` are right. Where is the asymptote in your equation?" } },
                Working = () => new[] { $"`q = {hq}`", $"`{ha + hq} = a * b^0 {(hq < 0 ? "-" : "+")} {Math.Abs(hq)}`, so `a = {ha}`", $"`{hy} = {ha}b{(at == 1 ? "" : "^2")} {(hq < 0 ? "-" : "+")} {Math.Abs(hq)}`", at == 1 ? $"`b = {hf}`" : $"`b^2 = {Pow(2)}`, and `b > 0`, so `b = {hf}`", $"`y = {h}`" },
                Prove = Look("The graph with your equation goes through both points.", () => { Set(ha, hb, 0, hq); mark = (at, hy.Value); })
            });
            int kb = One(2, 3), kp = One(1, 2) * Side(), n = kb == 2 ? One(2, 3) : 2; int kq = (int)Math.Pow(kb, n), root = kp + n; string k = $"k(x) = {kb}^({Moved(kp)}) - {kq}";
            if (root == 0) { kp = 2; root = kp + n; k = $"k(x) = {kb}^({Moved(kp)}) - {kq}"; }
            Questions.Add(new Question
            {
                Concept = "x-intercept", Marks = 2, Level = 2, Ask = $"Solve for `x` if `{k}` and `k(x) = 0`.",
                Reply = Reply.Exact($"{root}"), Slips = { new Slip { Code = "sign-of-p", Typed = () => $"{n - kp}", Help = "The powers are right. Check the sign when you solve for `x`." }, new Slip { Code = "forgot-p", Typed = () => $"{n}", Help = $"That is the whole exponent, `{Moved(kp)}`. What is `x`?" } },
                Working = () => new[] { $"`{kb}^({Moved(kp)}) = {kq} = {kb}^{n}`", $"`{Moved(kp)} = {n}`", $"`x = {root}`" }
            });
            int full = One(9, 10, 12, 14);
            Questions.Add(new Question
            {
                Concept = "Doubling backwards", Marks = 2, Level = 3, Ask = $"Plants on another dam cover twice as much every week. The dam is full after {full} weeks. After how many weeks was a quarter of it covered?",
                Reply = Hinted(Reply.Exact($"{full - 2}"), "a number of weeks"), Slips = { new Slip { Code = "linear-thinking", Typed = () => $"{new Fraction(full, 4)}", Help = "The plants don't add the same area each week. Go back from the full dam, week by week." }, new Slip { Code = "half-not-quarter", Typed = () => $"{full - 1}", Help = "Then it was half full. When was it half of that?" } },
                Working = () => new[] { $"Full after {full} weeks, so half full after {full - 1} weeks", $"A quarter after {full - 2} weeks" },
                Show = Look("Think of a dam that is full today. How much was covered one week ago?", () => { view.Index = 1; Set(1, 3, 0, 0); })
            });
        }
    }
}
