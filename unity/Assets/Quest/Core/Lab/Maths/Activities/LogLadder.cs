using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;

namespace Quest.Lab
{
    /// <summary>
    /// The ladder of a windpump on a Karoo farm is the y-axis. On rung y hangs the number b^y, so the rung of a number is its
    /// logarithm. The number plates that the learner hangs become points of y = log_b x, and the ladder is the asymptote.
    /// </summary>
    public class LogLadder : FunctionsActivity
    {
        // On the dark strip: the base is yellow, the rung (y) is green and the number (x) is blue.
        const int Low = -4, High = 5; const double Wide = 17;
        static readonly Fraction Half = new Fraction(1, 2), Third = new Fraction(1, 3);
        static readonly Fraction[] Bases = { 2, 3, 10, Half, Third };
        static readonly string[] Lights = { "Nothing", "At the lamp and below", "Above the lamp" };

        class Round { public Fraction B; public int[] Rungs; public int Hung; public bool Kept; public Fraction Number(int i) => Power(B, Rungs[i]); }
        Round[] rounds; int turn; double drawn; bool free; Fraction b = 2; double spin;
        Round Now => rounds[turn]; bool Task => !free && !Looking; bool Hanging => Task && Now.Hung < Now.Rungs.Length;
        LabSlider rung; LabChoice mode, bases, light, slope; Plane plane; Curve graph, lit; Outline bar, across, down; readonly Name[] plates = new Name[4]; readonly Spot[] dots = new Spot[4]; Spot here, from, to; Handle lamp; Prop ladder;

        public override string Id => "log-ladder";
        public override string Title => "The logarithm ladder";
        public override string Aim => "Hang number plates on the right rungs of a ladder, and find out what a logarithm is and what its graph looks like.";
        public override string[] Method => new[]
        {
            "The ground is rung 0, and the number 1 hangs there. On each rung up, the number is multiplied by the base. On each rung down, it is divided by the base.",
            "Move the lamp to the rung where your plate belongs, and hang the plate.",
            "When all the plates hang, look at the graph. Does it rise or fall? Record the base.",
            "Do this for three bases. Then move the lamp yourself, light up a part of the graph, and answer the questions."
        };
        public override string Model => "A real ladder has rungs only at whole numbers. The graph also has points between the rungs: `log_2 3` is about 1,58. The well is only 4 rungs deep here, but the graph goes down for ever.";
        public override string[] DataSheet => new[] { "`y = log_b x` means the same as `x = b^y`, for `x > 0`, `b > 0` and `b != 1`.", "`log x` without a base means `log_10 x`." };

        static Fraction Power(Fraction b, int n) { Fraction v = 1; for (int i = 0; i < Math.Abs(n); i++) v = v * b; return n < 0 ? new Fraction(1) / v : v; }
        static string Base(Fraction b) => b.IsWhole ? b.ToString() : $"({b})";
        static string Log(Fraction b, string x) => $"log_{Base(b)} {x}";
        double At(double x) => x <= 0 ? double.NaN : Math.Log(x) / Math.Log(b.Value);
        bool Rises => b.Value > 1; int Lamp => (int)rung.Value;

        protected override void Build()
        {
            int big = One(3, 4); rounds = new[]
            {
                new Round { B = 2, Rungs = new[] { big, 1, 0, One(-1, -2) } },
                new Round { B = 3, Rungs = new[] { 2, 0, One(-1, -2) } },
                new Round { B = Half, Rungs = new[] { One(1, 2), 0, One(-2, -3), -4 } }
            };
            Scene.Room = "FunctionsKaroo"; ladder = Scene.Add("FunctionsLadder"); ladder["Rails"].Scale = new V3(0.55, 1, 1); for (int k = Low; k <= High; k++) ladder["R" + k].Scale = new V3(0.55, 1, 1); ladder["Wheel"].Move = new V3(0, 5.95, 0); ladder["Wheel"].Scale = V3.One * 0.5;
            plane = new Plane(Scene, -1.4, Wide, -4.4, 5.4, 0.8, 1) { BoardAlpha = 0.84, StepX = 1, StepY = 1, NameX = "`x` (number)", NameY = "`y` (rung)" };
            bar = plane.Line(Wait); bar.Pixels = 9; graph = plane.Curve(LineP, x => At(x)); graph.Pixels = 4; lit = plane.Curve(Wait, x => At(x)); lit.Pixels = 7;
            across = plane.Line(LineQ); across.Dashed = true; across.Pixels = 2; down = plane.Line(LineP); down.Dashed = true; down.Pixels = 2;
            for (int i = 0; i < 4; i++) { plates[i] = plane.Name("", -1, 0, 180, Night); dots[i] = plane.Spot(Night, 1000, 1000); dots[i].Pixels = 5; }
            here = plane.Spot(LineQ, 1000, 1000); here.Pixels = 6; from = plane.Spot(Wait, 1000, 1000); to = plane.Spot(Wait, 1000, 1000); from.Pixels = to.Pixels = 6;

            mode = Choice("mode", "What do you want to do?", new[] { "Hang the plates", "Use the ladder myself" }, () => { free = mode.Index == 1; Resume(); }); mode.Visible = () => !Looking && Now.Kept && turn == 2;
            bases = Choice("base", "Base `b`", Bases.Select(v => $"`{v}`").ToArray(), () => { b = Bases[bases.Index]; drawn = 0; }); bases.Visible = () => free && !Looking;
            rung = Slider("rung", "Rung of the lamp, `y`", Low, High, 1, 5); rung.Changed = () => { if (Hanging) Message = Holding(); };
            Button("hang", "Hang the plate on this rung", Hang, true).Visible = () => Hanging;
            slope = Choice("slope", "From left to right, the graph…", new[] { "?", "rises", "falls" }); slope.Visible = () => Task && !Hanging && !Now.Kept;
            Button("next", "Next base", () => { turn++; Resume(); }, true).Visible = () => Task && Now.Kept && turn < 2;
            light = Choice("light", "Light up the graph", Lights); light.Visible = () => free && !Looking;
            BackButton("Back to my ladder");
            lamp = plane.Grip("lamp", "lamp on the ladder", 0, 5, (x, y) => rung.Set(Math.Round(y)), 1, Wait);

            Formula = () => { bool known = !Hanging || Now.Rungs.Take(Now.Hung).Contains(Lamp); string x = known ? $"col({InkP} ; {Power(b, Lamp)})" : "?", y = $"col({InkQ} ; {Lamp})", of = b.IsWhole ? $"col({InkB} ; {b})" : $"(col({InkB} ; {b}))"; return known ? $"`{of}^{y} = {x}`, so `log_{of} {x} = {y}`" : $"`{of}^{y} = ?`"; };
            Read("Base", () => $"`{b}`"); Read("The lit part of `x`", () => light.Index == 0 || !lit.Visible ? "–" : Looking ? "?" : $"`{Lit()}`");
            Table.Columns = new[] { new Column("Function"), new Column("Rises or falls"), new Column("`x`-intercept"), new Column("Rung 1"), new Column("Domain"), new Column("Asymptote") }; Table.Needed = 3; Table.MaxRows = 3;
            Ask(); Resume();
        }

        string Lit() { bool upTo = Rises == (light.Index == 1); string end = Power(b, Lamp).ToString(), equal = light.Index == 1 ? "=" : ""; return upTo ? $"0 < x <{equal} {end}" : $"x >{equal} {end}"; }
        string Holding() => $"Your plate is `{Now.Number(Now.Hung)}`. The base is `{b}`. On which rung does it belong?";

        void Hang()
        {
            if (!Hanging) return; int want = Now.Rungs[Now.Hung]; var number = Now.Number(Now.Hung);
            if (Lamp != want) { Message = $"On rung {Num(Lamp)} hangs `{Base(b)}^({Lamp}) = {Power(b, Lamp)}`. Your plate is `{number}`. " + (Math.Sign(Lamp) == -Math.Sign(want) && want != 0 && Math.Abs(Lamp) == Math.Abs(want) ? "The distance is right, but the direction is not." : Lamp < want ? "Go higher." : "Go lower."); return; }
            Now.Hung++; string found = $"Right: `{Base(b)}^({want}) = {number}`, so `{Log(b, number.IsWhole ? number.ToString() : $"({number})")} = {want}`.";
            Message = Hanging ? $"{found} Next plate: `{Now.Number(Now.Hung)}`." : $"{found} All the plates hang. This is the graph of `y = {Log(b, "x")}`. Does it rise or fall from left to right?"; if (!Hanging) drawn = 0;
        }

        protected override void Clear() { light.Index = 0; }
        protected override void Resume()
        {
            free = mode.Index == 1 && Now.Kept && turn == 2; light.Index = 0; slope.Index = 0;
            if (free) { b = Bases[bases.Index]; rung.Value = 2; drawn = Wide; Message = "Move the lamp, choose a base and light up a part of the graph. Which numbers `x` belong to the lit part?"; return; }
            b = Now.B; drawn = Hanging ? 0 : Wide; rung.Value = Hanging ? 5 : 0; Message = Now.Kept ? "All three bases are recorded. Use the ladder yourself, or answer the questions." : (turn == 2 ? "Now the base is smaller than 1. " : "") + Holding();
        }

        protected override void Tick(double dt)
        {
            plane.Fill(70, 64); spin = (spin + dt * 40) % 360; ladder["Wheel"].Turn = new V3(0, 0, spin); bool whole = !Hanging, roomy = Scene.ScreenHigh > 450;
            for (int k = Low; k <= High; k++) { ladder["R" + k].Glow = k == Lamp ? 0.9 : 0; }
            if (whole && drawn < Wide) drawn = Math.Min(Wide, drawn + dt * 8);
            graph.Visible = whole; graph.From = 0; graph.To = drawn;
            double end = Power(b, Lamp).Value; bool seen = end <= Wide;
            for (int i = 0; i < 4; i++)
            {
                bool any = Task && i < Now.Rungs.Length, hung = any && i < Now.Hung, held = any && i == Now.Hung; plates[i].Visible = hung || held; if (!plates[i].Visible) { Away(dots[i]); continue; }
                plates[i].Text = $"`{Now.Number(i)}`"; plates[i].Colour = held ? "B45309" : Night; plates[i].To(-1, held ? rung.Value : Now.Rungs[i]); plates[i].Pixels = held ? 18 : roomy ? 15 : 13;
                plates[i].Fixed = hung || !Now.Rungs.Take(Now.Hung).Contains(Lamp);        // level with its rung, unless another plate hangs there
                if (hung) dots[i].To(Now.Number(i).Value, Now.Rungs[i]); else Away(dots[i]);
            }
            bool point = seen && (whole || Now.Rungs.Take(Now.Hung).Contains(Lamp)); across.Visible = down.Visible = point && light.Index == 0 && Lamp != 0; if (point) { across.To((0, Lamp), (end, Lamp)); down.To((end, Lamp), (end, 0)); here.To(end, Lamp); } else Away(here);
            bool upTo = Rises == (light.Index == 1), on = light.Index > 0 && whole; lit.Visible = bar.Visible = on; double a = upTo ? 0 : end, z = upTo ? Math.Min(Wide, end) : Wide;
            if (on) { lit.From = a; lit.To = z; bar.To((Math.Min(a, Wide), 0), (z, 0)); if (upTo) { from.To(0, 0); from.Open = true; } else Away(from); if (seen) to.To(end, 0); else Away(to); to.Open = light.Index == 2; } else { Away(from); Away(to); }
            plane.Put(lamp, 0, rung.Value);
        }

        protected override Cell[] Measure()
        {
            if (Looking || free) { Message = "Go back to the plates first."; return null; }
            if (Now.Kept) { Message = "This base is recorded already."; return null; }
            if (Hanging) { Message = "First hang all the plates. " + Holding(); return null; }
            if (slope.Index == 0) { Message = "First choose: does the graph rise or fall from left to right?"; return null; }
            if (slope.Index == 1 != Rises) { Message = "Put your finger on the left end of the graph, near the ladder, and follow it to the right. Do you go up or down?"; return null; }
            Now.Kept = true; string rises = Rises ? "rises" : "falls"; slope.Index = 0;
            Message = turn < 2 ? $"Recorded. With base `{b}`, the graph {rises}. Go to the next base." : "All three bases are recorded. Compare them in the table: what is the same, and what is different? Now use the ladder yourself, or answer the questions.";
            return new Cell[] { $"`y = {Log(b, "x")}`", rises, "`(1 ; 0)`", $"`({b} ; 1)`", "`x > 0`", "`x = 0`" };
        }

        // ---- the questions
        Action Ladder(Fraction of, int at, string say, int lights = 0) => Look(say, () => { b = of; rung.Value = at; light.Index = lights; drawn = lights > 0 ? Wide : 0; });

        void Ask()
        {
            int db = One(5, 6, 7), dy = One(2, 3, 4); while (dy == db) dy = One(2, 3, 4);
            Questions.Add(new Question
            {
                Concept = "Definition of a logarithm", Marks = 1, Level = 1, Ask = $"Which statement means the same as `log_{db} x = {dy}`?",
                Options = new[] { $"`x = {db}^{dy}`", $"`x = {dy}^{db}`", $"`{db} = x^{dy}`", $"`x = {db} * {dy}`" },
                Why = $"The logarithm is the exponent. The base {db} stays the base: `{db}^{dy} = x`.",
                Slips = { new Slip { Option = 1, Code = "base-and-exponent-swapped", Help = "Which number is the base? The small number next to the word log." }, new Slip { Option = 3, Code = "log-is-times", Help = "Each rung multiplies by the base again. That is a power." } },
                Show = Ladder(2, 3, "Here the base is 2, and the lamp is on rung 3. Read the formula. Where do the base and the rung stand?")
            });
            int eb = One(2, 3, 5), en = eb == 2 ? One(5, 6) : eb == 3 ? One(3, 4) : 3; long under = (long)Math.Pow(eb, en);
            Questions.Add(new Question
            {
                Concept = "Value of a logarithm", Marks = 1, Level = 1, Ask = $"Calculate `log_{eb} (1/{under})` without a calculator.",
                Reply = Reply.Exact($"-{en}"), Slips = { new Slip { Code = "log-of-fraction-sign", Typed = () => $"{en}", Help = $"That is the rung of {under}. On which side of the ground does the fraction `1/{under}` hang?" } },
                Working = () => new[] { $"`1/{under} = {eb}^(-{en})`", $"`log_{eb} (1/{under}) = -{en}`" },
                Show = Ladder(eb, -1, "The lamp hangs one rung below the ground. Which exponents belong to fractions?")
            });
            int gb = One(3, 4, 5, 6), gy = gb <= 4 ? One(2, 3) : 2; long gx = (long)Math.Pow(gb, gy);
            Questions.Add(new Question
            {
                Concept = "The base from a point", Marks = 2, Level = 2, Ask = $"The point `({gx} ; {gy})` lies on the graph of `y = log_b x`. Calculate the value of `b`.",
                Reply = Reply.Exact($"{gb}"), Slips = { new Slip { Code = "divided-by-exponent", Typed = () => $"{new Fraction(gx, gy)}", Help = $"You used `{gy}b = {gx}`. The {gy} is an exponent: write the equation as a power first." }, new Slip { Code = "base-and-exponent-swapped", Typed = () => $"{gy}^{gx}", Help = $"Write `y = log_b x` as `x = b^y`, and substitute." } },
                Working = () => new[] { $"`{gy} = log_b {gx}`", $"`b^{gy} = {gx}`", $"`b = {gb}`, because `b > 0`" }
            });
            var f = One(Third, new Fraction(1, 4), new Fraction(2, 5));
            Questions.Add(new Question
            {
                Concept = "Graph with a base between 0 and 1", Marks = 2, Level = 2, Ask = $"Sketch the graph of `y = {Log(f, "x")}` on paper. Then choose every statement that is true.",
                Options = new[] { "The graph is decreasing.", "The graph passes through `(1 ; 0)`.", "The range is `y elem RR`.", "The domain is `x elem RR`.", "The asymptote is `y = 0`." }, Rights = new[] { 0, 1, 2 },
                Why = $"The base is between 0 and 1, so the graph falls. `{Base(f)}^0 = 1` gives `(1 ; 0)`. The domain is `x > 0`, and the asymptote is the line `x = 0`.",
                Slips = { new Slip { Option = 3, Code = "log-domain", Help = "Is there a rung where the number 0 or a negative number hangs?" }, new Slip { Option = 4, Code = "log-asymptote", Help = "`y = 0` is the asymptote of `y = b^x`. Which line does the logarithm graph come near?" } },
                Show = Ladder(2, 0, $"This is a graph with base 2. What changes when the base is `{f}`?"), Prove = Ladder(f, 1, "The graph falls. The ladder is its asymptote.")
            });
            int ib = One(2, 3), ik = ib == 2 ? One(3, 4) : 2; long ix = (long)Math.Pow(ib, ik);
            Questions.Add(new Question
            {
                Concept = "Logarithm inequality", Marks = 3, Level = 3, Ask = $"Use the graph of `y = log_{ib} x` to solve `log_{ib} x <= {ik}`.",
                Reply = Reply.Interval($"0 < x <= {ix}"), Slips = { new Slip { Code = "log-domain-forgotten", Typed = () => $"x <= {ix}", Help = "The end is right. But does every one of these numbers have a logarithm? Look at the domain." }, new Slip { Code = "zero-included", Typed = () => $"0 <= x <= {ix}", Help = "Does the number 0 hang on any rung?" }, new Slip { Code = "divided-by-exponent", Typed = () => $"0 < x <= {ib * ik}", Help = $"The number on rung {ik} is `{ib}^{ik}`, not `{ib} * {ik}`." } },
                Working = () => new[] { $"`log_{ib} x = {ik}` gives `x = {ib}^{ik} = {ix}`", $"The graph is at or below `y = {ik}` to the left of `x = {ix}`", $"The domain is `x > 0`, so `0 < x <= {ix}`" },
                Show = Ladder(ib, 1, $"Here the part with `log_{ib} x <= 1` is lit. Look at both ends of the orange line. Then do the same for {ik}.", 1), Prove = Ladder(ib, ik, "The orange line shows the answer. It does not reach the ladder.", 1)
            });
            int pb = One(2, 3), pk = pb == 2 ? One(3, 4) : One(2, 3); bool under1 = Random.Next(2) == 0; long px = (long)Math.Pow(pb, pk); string value = under1 ? $"1/{px}" : $"{px}"; int edge = under1 ? -pk : pk;
            Questions.Add(new Question
            {
                Concept = "Exponential inequality", Marks = 2, Level = 2, Ask = $"For which rungs `x` of a ladder with base {pb} is the number larger than `{value}`? Solve `{pb}^x > {value}`.",
                Reply = Reply.Interval($"x > {edge}"), Slips = { new Slip { Code = "divided-by-base", Typed = () => $"x > {(under1 ? new Fraction(1, px * pb) : new Fraction(px, pb))}", Help = $"Don't divide by {pb}. Write `{value}` as a power of {pb}." }, new Slip { Code = "sign-of-exponent", Typed = () => $"x > {-edge}", Help = "Check the sign of the exponent." } },
                Working = () => new[] { $"`{value} = {pb}^({edge})`", $"`{pb}^x > {pb}^({edge})`", $"`x > {edge}`, because `{pb}^x` is an increasing function" }
            });
            int fk = One(1, 2, 3); long fx = (long)Math.Pow(2, fk);
            Questions.Add(new Question
            {
                Concept = "Logarithm inequality with a base between 0 and 1", Marks = 3, Level = 3, Ask = $"Solve `log_(1/2) x > -{fk}`. Think of the graph.",
                Reply = Reply.Interval($"0 < x < {fx}"), Slips = { new Slip { Code = "falling-graph", Typed = () => $"x > {fx}", Help = $"The number is right. But this graph falls: is it higher than `-{fk}` to the left or to the right of {fx}?" }, new Slip { Code = "log-domain-forgotten", Typed = () => $"x < {fx}", Help = "The end is right. Now look at the domain." } },
                Working = () => new[] { $"`log_(1/2) x = -{fk}` gives `x = (1/2)^(-{fk}) = {fx}`", "The base is between 0 and 1, so the graph falls", $"It is above `y = -{fk}` to the left of `x = {fx}`, and the domain is `x > 0`", $"`0 < x < {fx}`" },
                Show = Ladder(Half, 1, "Here the part with `log_(1/2) x > 1` is lit. This graph falls. On which side is it higher than the lamp?", 2), Prove = Ladder(Half, -fk, "The lit part is higher than the lamp. The orange line shows its `x`-values.", 2)
            });
            int q0 = One(2, 3), more = One(2, 3); long times = (long)Math.Pow(10, more);
            Questions.Add(new Question
            {
                Concept = "A logarithmic scale", Marks = 1, Level = 2, Ask = $"The magnitude of an earthquake is a logarithm with base 10. One earthquake has a magnitude of {q0}, and another one has {q0 + more}. How many times stronger does the ground shake in the second one?",
                Reply = Reply.Exact($"{times}"), Slips = { new Slip { Code = "log-scale-difference", Typed = () => $"{more}", Help = $"That is the number of rungs between them. What happens to the number on every rung?" }, new Slip { Code = "log-scale-times", Typed = () => $"{more * 10}", Help = "You added the tens. Every rung multiplies by 10." } },
                Working = () => new[] { $"`10^{q0 + more}/10^{q0} = 10^{more} = {times}`", "Every step on the scale means 10 times more shaking." },
                Show = Ladder(10, 1, "On a ladder with base 10, every rung up makes the number 10 times larger. Move the lamp.")
            });
        }
    }
}
