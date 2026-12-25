using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// A tap fills a tank in the form of a cone. The volume against the depth is a cubic graph, and its gradient is the area of the water
    /// surface. The learner closes the tap at a mark. 1 m is Size in the scene. A second graph, of a dam, is used in the last questions.
    /// </summary>
    public class FillingCone : MathsActivity
    {
        const double Size = 0.85, Foot = 0.8, UX = 0.8, UV = 0.48; const int High = 6; const string Depth = "1D4ED8", Wide = "B45309", Rate = "E11D48", InkH = "7DB4FF", InkM = "F87171";
        int rim, scale; double flow, h, time, open, drain, eased; int[] marks; int round; bool running, free, dam, hide; readonly HashSet<int> stopped = new HashSet<int>();
        LabSlider level; Plane plane; Curve curve; Outline tangent, drop; Spot dot; Shape glass, water, face, frame, pipe, stream, ring, lineH, lineR; Sign nameH, nameR, nameMark; Emitter splash; double midX; string key = ""; int db, dc;

        public override string Id => "filling-cone";
        public override string Title => "Fill the cone tank";
        public override string Topic => MathsTopic.Calculus;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Fill a tank in the form of a cone, and close the tap in time. Find out what the rate of change `(dV)/(dh)` means in the tank.";
        public override string[] Method => new[]
        {
            "Open the tap. The same volume of water flows in every minute. Does the water rise at the same speed all the time?",
            "Close the tap when the water reaches the red mark.",
            "Record the depth, the volume, the area of the water surface and the gradient of the graph. Which two numbers are always equal?",
            "After you hit a mark, you can also set the depth with the slider."
        };
        public override string Model => "The tank is an exact cone, and its walls have no thickness. One second in the scene is about one minute. A real tap is not so strong.";
        public override string[] DataSheet => new[] { "Cone: `V = 1/3 pi r^2 h`", "Circle: `A = pi r^2`", "The rate of change of `V` with respect to `h` is `(dV)/(dh)`." };

        double K => (double)rim / High; double Volume(double d) => Math.PI * K * K * d * d * d / 3; double Slope(double d) => Math.PI * K * K * d * d; Fraction Ratio => new Fraction(rim, High);

        protected override void Build()
        {
            rim = 2 + Random.Next(3); flow = rim == 2 ? 2.5 : rim == 3 ? 5 : 8; scale = rim == 2 ? 3 : rim == 3 ? 6 : 12; marks = new[] { 2, 3 + Random.Next(2), 5 }; Scene.Room = "CalculusFarm"; db = 2 * (3 + Random.Next(3)); dc = 20 + 5 * Random.Next(5);
            plane = new Plane(Scene, 0, 6, 0, 10, UX, UV, new V3(1.6, 1.3, 0)) { StepX = 1, StepY = 2, BoardAlpha = 0.94 }; midX = -0.55 - rim * Size;
            curve = plane.Curve("2563EB", d => dam ? (dc + db * d - d * d) / scale : Volume(d) / scale); curve.Pixels = 4; tangent = plane.Line(Rate); tangent.Pixels = 3; drop = plane.Line("64748B"); drop.Dashed = true; drop.Pixels = 2; dot = plane.Spot(Rate, 0, 0);
            var foot = new V3(midX, Foot, 0); double top = High * Size, r = rim * Size; frame = Scene.Shape("64748B"); pipe = Scene.Shape("94A3B8"); glass = Scene.Shape("9CC9E3", 0.28); water = Scene.Shape("3B9BD9", 0.62); face = Scene.Shape("7DD3FC", 0.9, true); stream = Scene.Shape("BFE6FA", 0.9, true); ring = Scene.Shape("DC2626", 1, true); lineH = Scene.Shape(Depth, 1, true); lineR = Scene.Shape(Wide, 1, true);
            glass.Spin(new[] { (0.0, 0.0), (r, top) }, 40); glass.At = foot; water.At = foot;
            // The rim, four legs and a ring that holds the cone.
            IList<V3> Hoop(double q, double y) => Enumerable.Range(0, 41).Select(i => foot + new V3(q * Math.Cos(i * Math.PI / 20), y, q * Math.Sin(i * Math.PI / 20))).ToList();
            var bars = new List<IList<V3>> { Hoop(r, top), Hoop(r * 0.5, top * 0.5) }; for (int i = 0; i < 4; i++) { double a = Math.PI / 4 + i * Math.PI / 2, x = r * Math.Cos(a), z = r * Math.Sin(a); bars.Add(new[] { foot + new V3(x, top, z), new V3(foot.X + x * 1.02, 0, z * 1.02) }); }
            frame.Tubes(bars, 0.05, 8); double left = foot.X - r - 0.35, over = Foot + top + 0.55;
            pipe.Tubes(new[] { (IList<V3>)new[] { new V3(left, 0, 0.4), new V3(left, over, 0.4), new V3(left + 0.1, over + 0.1, 0.35), new V3(foot.X - 0.1, over + 0.1, 0.05), new V3(foot.X, over, 0), new V3(foot.X, over - 0.2, 0) } }, 0.09, 10);
            nameH = Scene.Label("", 0, 0, 0, 0.2, Depth); nameR = Scene.Label("", 0, 0, 0, 0.2, Wide); nameMark = Scene.Label("", 0, 0, 0, 0.2, "B91C1C"); foreach (var s in new[] { nameH, nameR, nameMark }) s.Pixels = 14;
            splash = Scene.Emit(new Emitter { Rate = 0, Life = 0.4, Speed = new V3(0, 1.1, 0), Wander = 0.8, Gravity = 7, Size = 0.05, Colour = "DFF3FD", Alpha = 0.9 });

            Button("tap", "", Tap, true).Text = () => running ? "Close the tap" : "Open the tap"; Controls[0].Visible = () => !free;
            Button("empty", "Let the water out", () => { running = false; drain = 1; Message = "The tank runs empty. Then try again."; }).Visible = () => !free && !running && h > 0;
            level = Slider("h", "Depth of the water, `h`", 0.5, 6, 0.5, 3, "m", () => { running = false; drain = 0; h = level.Value; }); level.Visible = () => !free && stopped.Count > 0 && !running;
            Button("next", "Next mark", () => { round++; Ready(); }).Visible = () => !free && round < 2 && stopped.Contains(round); Button("back", "Back to the tank", Ready).Visible = () => free;

            Formula = () => dam ? $"`V(t) = {dc} + {db}t - t^2`" : hide ? "`V = 1/3 pi r^2 h`" : h < 0.05 ? "`V = 1/3 pi r^2 h`" : $"`(dV)/(dh)` at `h = col({InkH} ; {Num(h, 2)})` is `col({InkM} ; {Num(Slope(h), 2)})`";
            Read("Depth", () => dam ? "–" : hide ? "?" : $"{Text.Num(h, 2)} m"); Read("Volume", () => dam ? "–" : hide ? "?" : $"{Text.Num(Volume(h), 1)} m³"); Read("Water surface", () => dam ? "–" : hide ? "?" : $"{Text.Num(Slope(h), 2)} m²"); Read("Time", () => free ? "–" : $"{Text.Num(time, 1)} min");
            Table.Columns = new[] { new Column("Depth `h`", "m", 2), new Column("Volume", "m³"), new Column("Area of the surface", "m²"), new Column("Gradient `(dV)/(dh)`") };
            Ready(); Ask();
        }

        void Ready()
        {
            free = dam = hide = running = false; drain = 0; h = 0; time = 0; scale = rim == 2 ? 3 : rim == 3 ? 6 : 12; plane.Window(0, 6, 0, 10); plane.StepX = 1;
            Message = stopped.Contains(round) ? "You hit this mark. Set any depth with the slider, and record." : $"Mark {round + 1} of 3. Open the tap, and close it when the water reaches {marks[round]} m. {(round == 0 ? "Be quick: the tank is narrow at the bottom." : "Will the water rise faster or slower than before?")}";
        }
        void Tap()
        {
            if (!running) { if (h >= High - 0.01) { Message = "The tank is full. Let the water out first."; return; } drain = 0; running = true; Message = "The tap is open. Watch the level and the graph."; return; }
            running = false; int m = marks[round]; if (stopped.Contains(round)) return;
            if (Math.Abs(h - m) <= 0.36) { h = m; stopped.Add(round); level.Value = m; Message = $"Well stopped, at {m} m! Record this depth."; } else Message = h < m ? $"Too early: the water is only {Text.Num(h, 1)} m deep. Open the tap again." : $"Too late: the water is {Text.Num(h, 1)} m deep. Let it out and try again.";
        }

        protected override void Tick(double dt)
        {
            if (running) { time += dt * 0.8; h = Math.Min(High, Math.Pow(h * h * h + 3 * flow * dt * 0.8 / (Math.PI * K * K), 1 / 3.0)); if (h >= High - 0.001) { running = false; h = High; Message = "The tank is full! Let the water out and try again."; } }
            if (drain > 0) { h = Math.Max(0, h - dt * 5); if (h <= 0) { drain = 0; time = 0; } }
            open = running ? 1 : 0; eased = dt == 0 ? h : Ease(eased, h, running ? 60 : 9, dt); double d = Math.Max(0, eased), r = K * d * Size, y = d * Size; var foot = new V3(midX, Foot, 0);
            foreach (var s in new[] { frame, pipe, glass }) s.Visible = !dam; water.Visible = face.Visible = !dam && d > 0.02; lineH.Visible = lineR.Visible = nameH.Visible = nameR.Visible = !dam && d > 0.6;
            string now = $"{d:0.0000}"; if (now != key && !dam)
            {
                key = now; water.Spin(new[] { (0.0, 0.0), (r * 0.995, y) }, 36); face.Ring(0, Math.Max(0.001, r * 0.99), 40); face.At = foot + new V3(0, y + 0.005, 0);
                lineH.Tube(new[] { foot + new V3(-r - 0.12, 0, 0), foot + new V3(-r - 0.12, y, 0) }, 0.028); lineR.Tube(new[] { foot + new V3(0, y + 0.03, 0), foot + new V3(r, y + 0.03, 0) }, 0.03);
            }
            nameH.Text = hide ? "`h`" : $"`h` = {Text.Num(h, 1)} m"; nameR.Text = hide ? "`r`" : $"`r` = {Text.Num(K * h, 2)} m"; nameH.At = foot + new V3(-r - 0.3, y * 0.4, -0.05); nameR.At = foot + new V3(r * 0.5, y + 0.36, -0.05);
            bool mark = !free && !dam; ring.Visible = nameMark.Visible = mark; if (mark) { double my = marks[round] * Size, mr = K * my + 0.03; string goal = $"{marks[round]}"; if (ring.Id != "mark" + goal) { ring.Id = "mark" + goal; ring.Tube(Enumerable.Range(0, 41).Select(i => foot + new V3(mr * Math.Cos(i * Math.PI / 20), my, mr * Math.Sin(i * Math.PI / 20))).ToList(), 0.035); } nameMark.Text = $"stop at {goal} m"; nameMark.At = foot + new V3(mr + 0.1, my - 0.35, -0.1); }
            stream.Visible = !dam && open > 0; if (stream.Visible) stream.Tube(new[] { foot + new V3(0, High * Size + 0.36, 0), foot + new V3(0, Math.Min(High * Size, y), 0) }, 0.055); splash.Rate = stream.Visible ? 40 : 0; splash.At = foot + new V3(0, y + 0.03, 0); splash.Floor = Foot + y;
            // The graph, and its tangent at this depth.
            double at = dam ? day : d, v = curve.F(at), m = dam ? (db - 2 * at) / scale : Slope(at) / scale, reach = (plane.X1 - plane.X0) * 0.16 / Math.Sqrt(1 + Math.Pow(m * UV / UX, 2)); dot.To(at, v); double from = Math.Max(0, at - reach), to = Math.Min(6, at + reach); if (chord && dam) tangent.To((0, curve.F(0)), (2, curve.F(2))); else tangent.To((from, v + m * (from - at)), (to, v + m * (to - at))); drop.To((at, 0), (at, v), (0, v));
            plane.NameX = dam ? "`t` (days)" : "`h` (m)"; plane.NameY = dam ? "`V` (million litres)" : "`V` (m³)"; int sc = scale; plane.Scaled(2, scale); plane.TextY = w => Text.Num(w * sc);
            if (dam) Scene.Fit(1.0, 6.8, 0.8, 6.4, 72, 66); else Scene.Fit(midX - rim * Size - 0.75, 6.9, -0.1, 7.0, 66, 58); Scene.Pitch = dam ? 0 : 9;
        }
        double day; bool chord;

        protected override Cell[] Measure()
        {
            if (free) { Message = "Go back to the tank first."; return null; }
            if (running || stopped.Count == 0) { Message = "Close the tap at the red mark first. Then record."; return null; }
            if (h < 0.4) { Message = "There is no water to measure."; return null; }
            double d = Math.Round(h, 2); if (Table.Rows.Any(x => Math.Abs(x[0].Number - d) < 0.005)) { Message = "This depth is in the table already."; return null; }
            Message = Table.Rows.Count == 0 ? "Recorded. Do this for other depths too." : "Recorded. Compare the last two numbers in each row."; return new Cell[] { d, Volume(d), Slope(d), Slope(d) };
        }

        Action Tank(double depth, string say, bool blind = true) => () => { Ready(); free = true; hide = blind; h = depth; Message = say; };
        Action Dam(double at, string say, bool average = false) => () => { free = dam = true; hide = running = false; drain = 0; scale = 10; day = at; chord = average; plane.Window(0, 6, 0, 10); Message = say; };

        void Ask()
        {
            string cone = Ratio.ToString();
            var third = Ratio * Ratio / 3; string volume = third.Low == 1 ? $"{third.Top}pi h^3" : $"({(third.Top == 1 ? "" : $"{third.Top}")}pi h^3)/{third.Low}", rate = (Ratio * Ratio).Low == 1 ? "pi h^2" : $"({((Ratio * Ratio).Top == 1 ? "" : $"{(Ratio * Ratio).Top}")}pi h^2)/{(Ratio * Ratio).Low}"; Question inH;
            Questions.Add(new Question
            {
                Concept = "The radius in terms of the depth", Marks = 2, Level = 2, Ask = $"The tank is {High} m deep, and its radius at the top is {rim} m. The water is `h` m deep, and its surface has a radius of `r` m. Write `r` in terms of `h`.",
                Reply = Reply.Expression($"{(Ratio.Top == 1 ? "" : $"{Ratio.Top}")}h/{Ratio.Low}"), Slips = { new Slip { Code = "ratio-upside-down", Typed = () => $"{Ratio.Low}h/{Ratio.Top}", Help = "Test it with a full tank: `h` is 6. What must `r` be then?" }, new Slip { Code = "radius-of-tank", Typed = () => $"h - {High - rim}", Help = "The water and the tank are similar cones. Use equal ratios, not equal differences." } },
                Working = () => new[] { "The water and the tank are similar cones (equal angles).", $"`r/h = {rim}/{High}`", $"`r = {(Ratio.Top == 1 ? "" : $"{Ratio.Top}")}h/{Ratio.Low}`" }, Show = Tank(4, "Compare the cone of water with the whole tank. They have the same form."), Prove = Tank(3, $"At a depth of 3 m the radius is {Text.Num(3 * K)} m.", false)
            });
            Questions.Add(inH = new Question
            {
                Concept = "The volume in terms of the depth", Marks = 2, Level = 2, Ask = "The volume of the water is `V = 1/3 pi r^2 h`. Write `V` in terms of `h` only.",
                Reply = Reply.Expression(volume), Slips = { new Slip { Code = "ratio-not-squared", Typed = () => { var f = Ratio / 3; return $"{f.Top}pi h^3/{f.Low}"; }, Help = $"`r^2` means that the number `{cone}` is squared too." }, new Slip { Code = "third-forgotten", Typed = () => rate.Replace("h^2", "h^3"), Help = "What happened to the `1/3`?" } },
                Working = () => new[] { $"`V = 1/3 pi ({(Ratio.Top == 1 ? "" : $"{Ratio.Top}")}h/{Ratio.Low})^2 h`", $"`V = {volume}`" }, Show = Tank(4, "Put your answer for r in the formula. Then only h is left.")
            });
            int deep = new[] { 2, 4, 5 }[Random.Next(3)]; var value = Ratio * Ratio * deep * deep; string answer = value.Low == 1 ? $"{(value.Top == 1 ? "" : $"{value.Top}")}pi" : $"{(value.Top == 1 ? "" : $"{value.Top}")}pi/{value.Low}"; var full = third * deep * deep * deep;
            Questions.Add(new Question
            {
                Concept = "Rate of change of the volume", Marks = 3, Level = 3, Ask = $"Calculate the rate of change of `V` with respect to `h` when the water is {deep} m deep. Leave your answer in terms of `pi`.",
                Reply = Reply.Exact(answer), Follow = () => FromOwn(inH, deep), Slips = { new Slip { Code = "volume-for-rate", Typed = () => $"{full.Top}pi/{full.Low}", Help = "That is the volume at this depth. The rate of change is the derivative." }, new Slip { Code = "divided-by-depth", Typed = () => { var f = third * deep * deep; return $"{f.Top}pi/{f.Low}"; }, Help = "You divided `V` by `h`. That is an average. Differentiate instead." } },
                Working = () => new[] { $"`V = {volume}`", $"`(dV)/(dh) = {rate}`", $"At `h = {deep}`: `(dV)/(dh) = {answer}` m³ for each metre" }, Show = Tank(deep, "The rate of change is the gradient of the tangent to the graph."), Prove = Tank(deep, $"The gradient here is {Text.Num(Slope(deep), 2)}. That is your answer as a decimal number.", false)
            });
            Questions.Add(new Question
            {
                Concept = "What the rate means in the tank", Marks = 1, Level = 2, Ask = "Look at your table. Which quantity in the tank is always equal to `(dV)/(dh)`?",
                Options = new[] { "The area of the water surface", "The volume of the water", "The depth of the water", "The area of the wall of the tank" }, Why = "A thin new layer of water has a volume of about (area of the surface) × (its thickness). So the volume for each metre of depth is that area. Then a wide surface rises slowly.",
                Slips = { new Slip { Option = 1, Code = "volume-for-rate", Help = "Compare the last two columns." } }, Show = Tank(5, "Think of one thin layer of water on top of the light blue surface.")
            });
            const int first = 2;
            Questions.Add(new Question
            {
                Concept = "Average rate", Marks = 2, Level = 1, Ask = $"After rain, a dam near Kimberley holds `V(t) = {dc} + {db}t - t^2` million litres after `t` days, for `0 <= t <= 6`. Calculate the AVERAGE rate at which `V` changes over the first {first} days.",
                Unit = "million litres per day", Reply = Reply.Exact(db - first), Slips = { new Slip { Code = "change-not-divided", Typed = () => $"{first * db - first * first}", Help = $"That is the change. Divide it by the {first} days." }, new Slip { Code = "derivative-at-end", Typed = () => $"{db - 2 * first}", Help = $"That is the rate at `t = {first}`, at one moment. An average uses the start and the end." } },
                Working = () => new[] { $"`(V({first}) - V(0))/({first} - 0)`", $"`= ({dc + db * first - first * first} - {dc})/{first} = {db - first}` million litres per day" }, Show = Dam(0, "This is the graph of the dam. An average rate is the gradient of a line through two points.", true)
            });
            int later = db / 2 == 5 ? 3 : db / 2 + 1; if (Random.Next(2) == 0) later = 1;
            Questions.Add(new Question
            {
                Concept = "Rate at one moment", Marks = 2, Level = 2, Unit = "million litres per day", Ask = $"At what rate does the volume of the dam change at the moment when `t = {later}`?",
                Reply = Reply.Exact(db - 2 * later), Slips = { new Slip { Code = "volume-for-rate", Typed = () => $"{dc + db * later - later * later}", Help = "That is the volume in the dam. You need `V'(t)`." }, new Slip { Code = "average-for-moment", Typed = () => $"{db - later}", Help = "That is the average rate from the start. At one moment you need `V'(t)`." } },
                Working = () => new[] { $"`V'(t) = {db} - 2t`", $"`V'({later}) = {db - 2 * later}` million litres per day" }, Show = Dam(later, "The red tangent shows the rate at this moment."), Prove = Dam(later, db > 2 * later ? "The tangent goes up: the dam is getting fuller." : "The tangent goes down: the dam loses water.")
            });
            Questions.Add(new Question
            {
                Concept = "When is the dam fullest", Marks = 2, Level = 2, Unit = "days", Ask = "After how many days does the dam hold the most water?",
                Reply = Reply.Exact(db / 2), Slips = { new Slip { Code = "zero-of-volume", Typed = () => $"{db}", Help = "Solve `V'(t) = 0`. The derivative of `t^2` is `2t`." } },
                Working = () => new[] { $"`V'(t) = {db} - 2t = 0`", $"`t = {db / 2}`" }, Show = Dam(0.5, "How steep is the graph on the day when the dam is fullest?"), Prove = Dam(db / 2, "At the highest point the tangent is level: the rate is 0.")
            });
            Questions.Add(new Question
            {
                Concept = "A negative rate", Marks = 1, Level = 1, Ask = $"`V'(6) = {db - 12}`. What does the minus sign mean?",
                Options = new[] { "On day 6 the volume of water in the dam is becoming less", "On day 6 there is less than nothing in the dam", "On day 6 the dam is less full than on day 0", "The calculation must be wrong, because a rate is positive" },
                Why = "A negative rate of change means that the quantity decreases at that moment.", Slips = { new Slip { Option = 1, Code = "rate-for-volume", Help = "`V'` is not the volume. It says how the volume changes." }, new Slip { Option = 2, Code = "compared-with-start", Help = "The derivative says what happens at that moment, and does not compare with the start." } }
            });
        }

        /// <summary>The rate that follows from the learner's own wrong formula for V.</summary>
        static Reply FromOwn(Question q, double deep)
        {
            if (!q.Closed || q.Got > 0) return null;
            try { string t = q.Typed; int i = t.LastIndexOf('='); var e = Expr.Read(i < 0 ? t : t.Substring(i + 1)); double g = (e.At(_ => deep + 1e-4) - e.At(_ => deep - 1e-4)) / 2e-4; return Expr.Real(g) && g != 0 ? Reply.Rounded(g, 2) : null; } catch (MathError) { return null; }
        }
    }
}
