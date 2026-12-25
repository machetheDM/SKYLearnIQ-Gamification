using System;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// People share the hire of a taxi to the beach, and the price for each is a hyperbola. The red rectangle between the
    /// asymptotes always has the same area: the hire. 1 unit is one person along x, and R100 along y.
    /// </summary>
    public class HyperbolaShare : FunctionsActivity
    {
        const int Most = 13;                                        // people in the taxi, with the driver's seat left out
        static readonly string[] Shirts = { "E11D48", "2563EB", "F59E0B", "7C3AED", "0D9488", "DB2777", "65A30D", "EA580C" };
        int hire, free, food;                                       // the trip: a in R100, p people who don't pay, q in R100
        LabChoice view, lines; LabSlider people, a, p, q; Plane plane; Curve graph; Outline across, upright, rising, falling, own; Region share, lunch; Spot corner; readonly Spot[] dots = new Spot[10]; readonly Prop[] all = new Prop[Most]; Prop taxi; Handle centre; Name owns, area;
        double[] given = new double[0]; double last = 4;            // the dots that a question shows, in place of the learner's own

        public override string Id => "hyperbola-share";
        public override string Title => "Share the taxi to the beach";
        public override string Aim => "Find out why the price for each person follows a hyperbola, and what `a`, `p` and `q` do in `y = a/(x - p) + q`.";
        public override string[] Method => new[]
        {
            "Let more people come along. Watch the red rectangle: it is the hire of the taxi, shared by those who pay.",
            "Record at least four different numbers of people.",
            "Look at the whole graph. Move the asymptotes and change `a` until the graph goes through all your dots.",
            "What do `p`, `q` and `a` mean in the story? Then answer the questions."
        };
        public override string Model => "Only whole numbers of people can go, so the trip is a row of dots. The curve between the dots, and the part on the left, belong to the function but not to the story.";
        public override string[] DataSheet => new[] { "`y = a/(x - p) + q` has the asymptotes `x = p` and `y = q`.", "Its axes of symmetry have the gradients `1` and `-1`, and go through `(p ; q)`." };

        double Each(int n) => (double)hire / (n - free) + food;
        double F(double x) => Math.Abs(x - p.Value) < 1e-9 ? double.NaN : a.Value / (x - p.Value) + q.Value;
        bool Trip => view.Index == 0;

        protected override void Build()
        {
            hire = One(6, 8, 12); free = One(1, 2); food = One(1, 2);
            Scene.Room = "FunctionsBeach"; taxi = Scene.Add("TaxiVan", -2.35, 0, 1.6); taxi.Scale = 0.36;
            for (int i = 0; i < Most; i++) { all[i] = Scene.Add("FunctionsPerson", i + 0.5, 0, -0.15 - 0.1 * (i % 2)); all[i]["Shirt"].Colour = i < free ? "94A3B8" : Shirts[i % Shirts.Length]; }
            plane = new Plane(Scene, -4, 13.4, -1, 9.6) { BoardAlpha = 0.72, NameX = "`x` (people)", NameY = "`y` (R100)" };
            share = plane.Region(LineA, _ => 0, 0, 1, 0.45); lunch = plane.Region(LineQ, _ => 0, 0, 1, 0.45); own = plane.Line("FFFFFF"); own.Pixels = 1.5;
            across = plane.Line(LineQ); across.Dashed = true; upright = plane.Line(LineP); upright.Dashed = true; rising = plane.Line("7C3AED"); falling = plane.Line("7C3AED"); rising.Dashed = falling.Dashed = true; rising.Pixels = falling.Pixels = 2;
            graph = plane.Curve(LineA, F); graph.Pixels = 4.5;
            for (int i = 0; i < dots.Length; i++) { dots[i] = plane.Spot(Night, 1000, 1000); dots[i].Pixels = 5.5; }
            corner = plane.Spot("B91C1C", 0, 0, "P", 45); corner.Pixels = 6.5;
            area = plane.Name("the hire", 0, 0, 90, LineA); area.Middle = true; owns = plane.Name("food", 0, 0, 90, LineQ); owns.Middle = true;

            view = Choice("view", "What do you want to see?", new[] { "The trip", "The whole graph" });
            people = Slider("people", "People in the taxi, `x`", free + 2, Most, 1, free + 2); people.Visible = () => Trip; people.Format = v => Num(v);
            a = Slider("a", "`a`: stretches the graph", -12, 12, 1, 4, "", () => { if (a.Value == 0) a.Value = last > 0 ? -1 : 1; last = a.Value; }); a.Visible = () => !Trip;
            p = Slider("p", "`p`: moves it left or right", -5, 6, 1, 0); p.Visible = () => !Trip;
            q = Slider("q", "`q`: moves it up or down", -4, 5, 1, 0); q.Visible = () => !Trip;
            lines = Choice("lines", "Lines", new[] { "Asymptotes", "Axes of symmetry too" }); lines.Visible = () => !Trip;
            BackButton("Back to my taxi");
            centre = plane.Grip("centre", "point where the asymptotes meet", 0, 0, (x, y) => { p.Set(x); q.Set(y); }, 1, LineP);

            Formula = () => Trip ? $"`{Quest.Text.Num(hire * 100)}/{Num(people.Value - free)} + {Num(food * 100)} = {Num(100 * Each((int)people.Value), 2)}`" : $"`y = {Hyperbola(a.Value, p.Value, q.Value, true)}`";
            Read("Hire of the taxi", () => Rand(hire * 100)); Read("Each one who pays gives", () => Rand(100 * Each((int)people.Value)));
            Table.Columns = new[] { new Column("People, `x`", "", 0), new Column("They pay", "", 0), new Column("Share of the hire", "R"), new Column("Each pays", "R") }; Table.Needed = 4; Table.MaxRows = 10;
            Ask(); Resume();
        }

        protected override void Clear() { given = new double[0]; lines.Index = 0; corner.Name.Visible = true; }
        protected override void Resume()
        {
            view.Index = 0; Set(4, 0, 0);
            Message = $"The taxi costs {Rand(hire * 100)} for the day. {(free == 1 ? "The person in grey is the driver and does" : "The two people in grey are the driver and a helper. They do")} not pay. Everyone else also pays {Rand(food * 100)} for food.";
        }
        void Set(double toA, double toP, double toQ) { a.Set(toA); p.Set(toP); q.Set(toQ); }

        bool fits;
        protected override void Tick(double dt)
        {
            bool story = !Looking || Trip || given.Length > 0; plane.NameX = story ? "`x` (people)" : "`x`"; plane.NameY = story ? "`y` (R100)" : "`y`";
            if (Trip) plane.Window(-4, 13.4, -1, 9.6); else plane.Window(-9, 13, -7, 9); plane.Fill(72, 64);
            int n = (int)people.Value; double y = Each(n);
            taxi.Visible = Trip; for (int i = 0; i < Most; i++) { double to = Trip && i < n ? 0.86 : 0; all[i].Scale = dt == 0 ? Math.Max(0.001, to) : Math.Max(0.001, Ease(all[i].Scale, to, 9, dt)); all[i].Visible = all[i].Scale > 0.02; }
            share.Visible = lunch.Visible = area.Visible = owns.Visible = own.Visible = corner.Visible = corner.Name.Visible = Trip;
            share.Top = _ => y; share.Under = _ => food; share.From = lunch.From = free; share.To = lunch.To = n; lunch.Top = _ => food;
            area.To((free + n) / 2.0, food + (y - food) / 2); owns.To((free + n) / 2.0, food - 0.36); area.Visible &= n > free + 2 && y - food > 0.9; owns.Visible &= n > free + 1 && food > 1;
            own.To(Enumerable.Range(0, 2 * (n - free) + 2).Select(k => { int i = free + k / 2; bool low = k % 4 == 0 || k % 4 == 3; return ((double)i, low ? 0.0 : y); }).ToArray());
            corner.To(n, y); corner.Name.Text = $"`({n} ; {Num(y, 2)})`";
            graph.Visible = across.Visible = upright.Visible = centre.Visible = !Trip; rising.Visible = falling.Visible = !Trip && lines.Index == 1;
            double P = p.Value, Q = q.Value; upright.To((P, plane.Y0), (P, plane.Y1)); across.To((plane.X0, Q), (plane.X1, Q)); plane.Put(centre, P, Q);
            (double, double)[] Sloping(int s) { double r = Math.Min(Math.Min(plane.X1 - P, P - plane.X0), Math.Min(plane.Y1 - Q, Q - plane.Y0)); return new[] { (P - r, Q - s * r), (P + r, Q + s * r) }; }
            rising.To(Sloping(1)); falling.To(Sloping(-1));
            var xs = Looking ? given : Table.Rows.Select(r => r[0].Number).ToArray(); int hit = 0;
            for (int i = 0; i < dots.Length; i++)
            {
                if (i >= xs.Length) { Away(dots[i]); continue; }
                double at = Each((int)xs[i]); dots[i].To(xs[i], at); bool on = !Trip && Math.Abs(F(xs[i]) - at) < 0.03; if (on) hit++; dots[i].Colour = on ? Good : Night;
            }
            bool now = !Trip && !Looking && xs.Length >= 4 && hit == xs.Length; if (now && !fits) Message = "Your graph goes through all your dots. Look at `p` and `q`: what are they in the story?"; fits = now;
        }

        protected override Cell[] Measure()
        {
            if (Looking) { Message = "Go back to your taxi first."; return null; }
            if (!Trip) { Message = "Look at the trip to record. There you can choose the number of people."; return null; }
            int n = (int)people.Value; if (Table.Rows.Any(r => (int)r[0].Number == n)) { Message = "You have this number of people already. Choose another one."; return null; }
            int rows = Table.Rows.Count + 1; Message = rows < 4 ? "Recorded. A dot now marks this price. Change the number of people." : "Now look at the whole graph. Can you make a hyperbola that goes through all your dots?";
            return new Cell[] { n, n - free, 100.0 * hire / (n - free), 100 * Each(n) };
        }

        // ---- the questions
        void Ask()
        {
            int gp, gq, ga;                                                         // g(x) = a/(x - p) + q with whole intercepts, not the learner's own taxi
            do { gp = One(1, 2, 3) * Side(); gq = One(1, 2, 3) * Side(); ga = One(2, 3, 4, 6, 8) * Side(); } while (ga % gq != 0 || gp - ga / gq == 0 || Math.Abs(gp - ga / gq) > 9 || gq == gp || Math.Abs(ga) == Math.Abs(gq) && gp == ga / gq);
            string g = $"`g(x) = {Hyperbola(ga, gp, gq)}`"; string Line(int s, int c) => $"y = {Straight(s, c)}"; int cut = gp - ga / gq, c1 = gq - gp;
            void Graph(int first = 0) { view.Index = 1; Set(ga, gp, gq); lines.Index = first; }
            void Blank() { view.Index = 1; Set(4, 0, 0); }

            Questions.Add(new Question
            {
                Concept = "Vertical asymptote", Marks = 1, Level = 1, Ask = $"Given: {g}. Write down the equation of the vertical asymptote of `g`.",
                Reply = Hinted(Reply.Equation($"x = {gp}"), "an equation, such as x = 5"), Slips = { new Slip { Code = "sign-of-p", Typed = () => $"x = {-gp}", Help = "Which `x` makes the bottom of the fraction 0?" }, new Slip { Code = "asymptotes-swapped", Typed = () => $"y = {gq}", Help = "That is the horizontal one. A vertical line has the form `x = …`" } },
                Working = () => new[] { $"`{Moved(gp)} = 0`, and we may not divide by 0", $"`x = {gp}`" },
                Show = Look("Move `p` in this example. Which part of the graph moves with it?", Blank), Prove = Look("The blue line is the vertical asymptote.", () => Graph())
            });
            Questions.Add(new Question
            {
                Concept = "Range", Marks = 1, Level = 1, Ask = $"Write down the range of {g}.",
                Reply = Hinted(Reply.Interval($"y != {gq}"), "such as y ≠ 5"), Slips = { new Slip { Code = "domain-for-range", Typed = () => $"y != {gp}", Help = "The range is about `y`-values. Which height does the graph never reach?" } },
                Working = () => new[] { $"The fraction is never 0, so `g(x)` is never `{gq}`.", $"`y elem RR`, `y != {gq}`" },
                Show = Look("Move `q` in this example. Which line does the graph never reach?", Blank), Prove = Look("The graph is on both sides of the green line, but never on it.", () => Graph())
            });
            Questions.Add(new Question
            {
                Concept = "x-intercept", Marks = 2, Level = 2, Ask = $"Calculate the coordinates of the `x`-intercept of {g}.",
                Reply = Reply.Point($"({cut} ; 0)"), Slips = { new Slip { Code = "sign-in-equation", Typed = () => $"({gp + ga / gq} ; 0)", Help = "Check the sign when you move `q` to the other side." } },
                Working = () => new[] { $"`0 = {Hyperbola(ga, gp, gq)}`", $"`{Hyperbola(ga, gp, 0)} = {-gq}`", $"`{Moved(gp)} = {ga}/({-gq}) = {-ga / gq}`", $"`x = {cut}`, so the point is `({cut} ; 0)`" },
                Prove = Look("The red graph cuts the `x`-axis there.", () => Graph())
            });
            Questions.Add(new Question
            {
                Concept = "Axis of symmetry", Marks = 2, Level = 2, Uses = new[] { "lines" }, Ask = $"Determine the equation of the axis of symmetry of {g} that has a positive gradient.",
                Reply = Reply.Equation(Line(1, c1)),
                Slips = { new Slip { Code = "other-axis", Typed = () => Line(-1, gq + gp), Help = "That is the other axis of symmetry. Its gradient is `-1`." }, new Slip { Code = "sign-of-p", Typed = () => Line(1, gq + gp), Help = "The gradient is right. Substitute the point where the asymptotes meet into `y = x + c`." }, new Slip { Code = "through-origin", Typed = () => "y = x", Help = "The axis goes through the point where the asymptotes meet. Is that the origin?" } },
                Working = () => new[] { "`y = x + c`", $"The asymptotes meet at `({gp} ; {gq})`: `{gq} = {gp} + c`", $"`c = {c1}`", $"`{Line(1, c1)}`" },
                Show = Look("This is another hyperbola with its axes of symmetry. Through which point do they always go?", () => { Set(4, 1, 1); view.Index = 1; lines.Index = 1; }), Prove = Look("The rising purple line is the axis. It goes through the point where the asymptotes meet.", () => Graph(1))
            });
            double[] some = new[] { free + 2, free + 3, free + 4, free + 6, free + 8 }.Select(v => (double)v).ToArray();
            Questions.Add(new Question
            {
                Concept = "Fit the graph", Marks = 2, Level = 3, Uses = new[] { "a", "p", "q" }, Ask = $"The dots are prices for your taxi: the hire is {Rand(hire * 100)}, {(free == 1 ? "1 person does" : free + " people do")} not pay, and food costs {Rand(food * 100)} each. Move the graph through all the dots. Press Show me first.",
                Check = () => a.Value == hire && p.Value == free && q.Value == food ? Verdict.Right() : p.Value == free && q.Value == food ? Verdict.Wrong("wrong-a", "The asymptotes are right. `a` is the hire in hundreds of rands.", 0.5) : a.Value == hire && p.Value == food && q.Value == free && free != food ? Verdict.Wrong("p-and-q-swapped", "You swapped `p` and `q`. The people who don't pay belong with `x`.", 0.5) : Verdict.Wrong("asymptotes", "With how many people would nobody pay? The price can't be below what amount? These two numbers give the asymptotes."),
                Solve = () => { view.Index = 1; Set(hire, free, food); }, Why = $"`y = {Hyperbola(hire, free, food)}`: the hire is `a`, the people who don't pay are `p`, and the food is `q`.",
                Show = Look("Drag the blue grip, or use the sliders, until every dot is green.", () => { Blank(); given = some; }), Prove = Look("Every dot lies on the graph.", () => { view.Index = 1; Set(hire, free, food); given = some; })
            });
            Questions.Add(new Question
            {
                Concept = "The price has a floor", Marks = 1, Level = 2, Ask = $"In your trip, everyone who pays also pays {Rand(food * 100)} for food. More and more people come. What happens to the price for each one?",
                Options = new[] { $"It comes closer and closer to {Rand(food * 100)}, but is always more", $"It becomes exactly {Rand(food * 100)} when enough people come", "It comes closer and closer to R0,00", "It falls by the same amount with each new person" },
                Why = "The share of the hire becomes very small, but never 0. That is why the graph has a horizontal asymptote.",
                Slips = { new Slip { Option = 1, Code = "reaches-asymptote", Help = "Can a share of the hire be exactly 0?" }, new Slip { Option = 2, Code = "asymptote-zero", Help = "Everyone still has to pay for food." }, new Slip { Option = 3, Code = "linear-thinking", Help = "Compare the first steps with the last ones in your table." } },
                Show = Look("Add people one by one. Compare how much the red part falls each time.", () => { view.Index = 0; people.Set(free + 2); })
            });

            int cost, extra, no, limit; do { cost = 100 * Random.Next(14, 27); extra = 10 * Random.Next(5, 12); no = One(1, 2, 3); limit = extra + 10 * Random.Next(12, 22); } while (cost % (limit - extra) == 0 || (double)cost / (limit - extra) < 6 || (double)cost / (limit - extra) > 14);
            int pay = (int)Math.Ceiling((double)cost / (limit - extra)), need = pay + no;
            Questions.Add(new Question
            {
                Concept = "How many people are needed", Marks = 3, Level = 3, Ask = $"A bigger bus costs {Rand(cost)} for the day. The price for each one who pays is `y = {cost}/(x - {no}) + {extra}` rand, if `x` people go. What is the smallest number of people, `x`, so that the price is not more than {Rand(limit)}?",
                Reply = Hinted(Reply.Exact($"{need}"), "a whole number"), Slips = { new Slip { Code = "rounded-down", Typed = () => $"{need - 1}", Help = "Test your number in the formula. Is the price low enough?" }, new Slip { Code = "forgot-p", Typed = () => $"{pay}", Help = $"You found the number who pay. {no} more {(no == 1 ? "goes" : "go")} along without paying." } },
                Working = () => new[] { $"`{cost}/(x - {no}) + {extra} <= {limit}`", $"`{cost}/(x - {no}) <= {limit - extra}`", $"`x - {no} >= {cost}/{limit - extra}`, and `{cost}/{limit - extra} ~= {Num((double)cost / (limit - extra), 2)}`", $"So at least {pay} must pay, and `x = {pay} + {no} = {need}`." }
            });
        }
    }
}
