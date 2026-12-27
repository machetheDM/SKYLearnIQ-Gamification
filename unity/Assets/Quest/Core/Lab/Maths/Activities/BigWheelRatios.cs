using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Lab.Exact;
using static Quest.Lab.TrigonometryBoard;

namespace Quest.Lab
{
    /// <summary>
    /// A big wheel at a harbour. The arm to the red cabin is the arm of θ, and a lamp on it is the point (x ; y). The learner
    /// stops the wheel for photos, and the cabin draws the graphs of sin θ, cos θ and tan θ on a screen. 1 unit is 4 m; the axes are in metres.
    /// </summary>
    public class BigWheelRatios : MathsActivity
    {
        const double High = 5.5, Middle = -8.2, M = 0.25;                      // the axle is 22 m above the ground
        class Photo { public string Clue; public int Quadrant; }
        Photo[] photos; readonly List<int> kept = new List<int>(); int photo;
        Plane wheel, wave, steep; Curve line, steepLine; Outline legX, legY, arm, bar, arc, corner; Spot lamp, at; Name nameX, nameY, nameR, nameA; Prop ride; readonly Prop[] cabins = new Prop[12];
        LabSlider theta, r; LabChoice draws; Handle grip; bool turning, secret, mission = true;

        public override string Id => "unit-circle-wheel";
        public override string Title => "The big wheel";
        public override string Topic => MathsTopic.Trigonometry;
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Stop a big wheel for four photos, and see how `x`, `y` and `r` give `sin theta`, `cos theta` and `tan theta` in every quadrant.";
        public override string[] Method => new[]
        {
            "The red cabin starts on the right. `theta` is the angle through which its arm has turned to the left.",
            "The lamp on the arm is the point `(x ; y)`. It is `r` metres from the axle. `r` is always positive.",
            "Read the clue for the photo. Work out the signs of `x` and `y`, and turn the wheel to such a place. Then record it.",
            "Choose what the cabin draws: `sin theta`, `cos theta` or `tan theta`. Look at the height of the graph and the side of the triangle with the same colour."
        };
        public override string Model => "A real wheel carries heavy cabins and turns much more slowly. This one is like the large wheel at a harbour, but its measurements were chosen to give simple numbers: a radius of 20 m, with the axle 22 m above the ground.";
        public override string[] DataSheet => new[] { "`sin theta = y/r`, `cos theta = x/r` and `tan theta = y/x`", "`x^2 + y^2 = r^2`, and `r > 0`" };

        string F => new[] { "sin", "cos", "tan" }[draws.Index];
        double A => theta.Value; double Px => r.Value * Cos(A); double Py => r.Value * Sin(A);
        static string Two(double v) => double.IsNaN(v) ? "undefined" : Num(v, 2);

        protected override void Build()
        {
            Scene.Room = "TrigonometryHarbour"; ride = Scene.Add("TrigonometryWheel", Middle, High, 0);
            for (int i = 0; i < 12; i++) { cabins[i] = Scene.Add("TrigonometryCabin"); cabins[i]["Body"].Colour = i == 0 ? "E11D48" : new[] { "93C5FD", "FDE68A", "A7F3D0" }[i % 3]; if (i == 0) cabins[i].Scale = 1.12; }
            wheel = new Plane(Scene, -24, 24, -21.5, 24, M, M, new V3(Middle, High, 0)) { Board = null, Grid = false, StepX = 20, StepY = 20 };
            wave = new Plane(Scene, 0, 360, -1.08, 1.18, 10.4 / 360, 5, new V3(0.35, High + 0.5, 0)) { StepX = 30, StepY = 0.5, TextX = v => $"{Num(v)}°", NameX = "`theta`", NameY = "`sin theta`", BoardAlpha = 1 };
            steep = new Plane(Scene, 0, 360, -3.2, 3.5, 10.4 / 360, 5.65 / 3.35, new V3(0.35, High + 0.5, 0)) { StepX = 30, StepY = 1, TextX = v => $"{Num(v)}°", NameX = "`theta`", NameY = "`tan theta`", BoardAlpha = 1 };
            arc = wheel.Line(Red); arc.Pixels = 2.5; corner = wheel.Line(Ink); corner.Pixels = 1.5; arm = wheel.Line(R); arm.Pixels = 3.5; legX = wheel.Line(X); legX.Pixels = 5; legY = wheel.Line(Y); legY.Pixels = 5;
            nameX = wheel.Name("`x`", 0, 0, 270, X); nameY = wheel.Name("`y`", 0, 0, 0, Y); nameR = wheel.Name("`r`", 0, 0, 120, R); nameA = wheel.Name("`theta`", 0, 0, 20, Red); lamp = wheel.Spot("F59E0B", 0, 0, "P", 60); lamp.Pixels = 6;
            line = wave.Curve(Y, v => Value(F, v)); line.Pixels = 4; steepLine = steep.Curve("7C3AED", Tan); steepLine.Pixels = 4; bar = wave.Line(Y); bar.Pixels = 5; at = wave.Spot(Red, 0, 0); at.Pixels = 6;

            theta = Slider("theta", "Angle `theta`", 0, 360, 5, 40, "°"); theta.Format = v => secret ? "?" : Num(v, 1) + "°";
            Button("run", "Let the wheel turn", () => turning = !turning).Text = () => turning ? "Stop the wheel" : "Let the wheel turn";
            r = Slider("r", "`r`: from the axle to the lamp", 5, 20, 1, 20, "m");
            draws = Choice("draw", "The screen shows", new[] { "`sin theta`", "`cos theta`", "`tan theta`" });
            Button("back", "Back to the photos", () => { Back(); Clue(); }, true).Visible = () => !mission;
            grip = wheel.Grip("cabin", "red cabin", 20, 0, (x, y) => { turning = false; if (x * x + y * y > 9) theta.Set(Math.Round(Turn(x, y) / 5) * 5); }, 0, "E11D48");
            Formula = () => secret ? $"`{F} theta = ?`" : $"`{F} theta = {(F == "cos" ? $"col({LightX} ; x)" : $"col({LightY} ; y)")}/{(F == "tan" ? $"col({LightX} ; x)" : $"col({LightR} ; r)")} = {(F == "cos" ? $"col({LightX} ; {Num(Px, 2)})" : $"col({LightY} ; {Num(Py, 2)})")}/{(F == "tan" ? $"col({LightX} ; {Num(Px, 2)})" : $"col({LightR} ; {Num(r.Value)})")}{(double.IsNaN(Value(F, A)) ? "` is undefined" : $" = {Num(Value(F, A), 2)}`")}";
            Read("The arm", () => secret ? "?" : $"`theta = {Num(A, 1)}°`, {Quadrant(A)}"); Read("Lamp P", () => $"`{Point(Px, Py)}`");
            Table.Columns = new[] { new Column("Clue"), new Column("`theta`", "°", 0), new Column("`sin theta`"), new Column("`cos theta`"), new Column("`tan theta`") }; Table.Needed = 4; Table.MaxRows = 4;
            photos = new[] { new[] { "`sin theta > 0` and `cos theta > 0`", "`sin theta > 0` and `tan theta > 0`" }, new[] { "`sin theta > 0` and `cos theta < 0`", "`sin theta > 0` and `tan theta < 0`" }, new[] { "`sin theta < 0` and `tan theta > 0`", "`cos theta < 0` and `tan theta > 0`" }, new[] { "`cos theta > 0` and `tan theta < 0`", "`sin theta < 0` and `cos theta > 0`" } }
                .Select((c, i) => new Photo { Quadrant = i, Clue = c[Random.Next(2)] }).OrderBy(_ => Random.Next()).ToArray();
            if (photos[0].Quadrant == 0) (photos[0], photos[2]) = (photos[2], photos[0]);         // the wheel starts in the first quadrant
            Clue(); Ask();
        }

        void Clue() => Message = photo > 3 ? "You have all four photos. Answer the questions, or watch the graphs." : $"Photo {photo + 1} of 4: stop the wheel where {photos[photo].Clue}. Then record it.";
        void Back() { mission = true; secret = false; turning = false; theta.Set(40); r.Set(20); }

        protected override void Tick(double dt)
        {
            if (turning) { double v = theta.Value + dt * 24; theta.Value = v >= 360 ? v - 360 : v; }
            else if (!secret && Math.Abs(theta.Value / 5 - Math.Round(theta.Value / 5)) > 1e-9 && mission) theta.Value = Math.Round(theta.Value / 5) * 5;      // it comes to rest at a whole 5°
            See(Scene, Middle - 6.1, 11.3, High - 5.5, High + 6.45, 62, 58, 12);
            ride["Wheel"].Turn = new V3(0, 0, A); for (int i = 0; i < 12; i++) cabins[i].At = new V3(Middle + 5 * Cos(A + 30 * i), High + 5 * Sin(A + 30 * i), 0);
            wheel.Put(grip, 20 * Cos(A), 20 * Sin(A)); lamp.To(Px, Py); arm.To((0, 0), (20 * Cos(A), 20 * Sin(A))); legX.To((0, 0), (Px, 0)); legY.To((Px, 0), (Px, Py));
            bool two = Math.Abs(Px) > 0.5, tall = Math.Abs(Py) > 0.5; legX.Visible = nameX.Visible = two; legY.Visible = nameY.Visible = tall; corner.Visible = two && tall && r.Value > 6; double c = 1.4, sx = Px > 0 ? -c : c, sy = Py > 0 ? c : -c; corner.To((Px + sx, 0), (Px + sx, sy), (Px, sy));
            nameX.To(Px / 2, 0); nameX.Side = Py >= 0 ? 270 : 90; nameY.To(Px, Py / 2); nameY.Side = Px >= 0 ? 0 : 180; nameR.To(Px / 2, Py / 2); nameR.Side = A + (Px * Py >= 0 ? 90 : -90); lamp.Name.Side = A;
            double size = 3.2; arc.Points = A < 3 ? new (double, double)[0] : Plane.Round(0, 0, size, 0, Math.Min(A, 359.9)); nameA.To(size * Cos(A / 2), size * Sin(A / 2)); nameA.Side = A / 2; nameA.Visible = A >= 3;
            // The screen: one graph, up to the angle where the wheel stands now.
            bool tan = F == "tan"; wave.Show(!tan); steep.Show(tan); string ink = F == "sin" ? Y : F == "cos" ? X : "7C3AED"; wave.NameY = $"`{F} theta`"; line.Visible = bar.Visible = at.Visible = !tan; steepLine.Visible = tan;
            line.Colour = bar.Colour = ink; line.To = steepLine.To = Math.Max(0.5, secret ? 0.5 : A); line.Visible &= !secret; double v1 = tan ? 0 : Value(F, A); bar.To((A, 0), (A, v1)); bar.Visible &= Math.Abs(v1) > 0.02 && !secret; at.To(A, v1); at.Visible &= !secret;
        }

        protected override Cell[] Measure()
        {
            if (!mission) { Message = "Go back to the photos first."; return null; }
            if (photo > 3) { Message = "You have all four photos."; return null; }
            turning = false; theta.Value = Math.Round(theta.Value / 5) * 5; if (theta.Value == 360) theta.Value = 0;
            if (A % 90 == 0) { Message = "The arm lies on an axis, so x or y is 0. Turn the wheel a little."; return null; }
            int q = (int)(A / 90); if (q != photos[photo].Quadrant) { Message = $"Not here. In this place `x` is {(Px > 0 ? "positive" : "negative")} and `y` is {(Py > 0 ? "positive" : "negative")}. The clue is {photos[photo].Clue}."; return null; }
            var row = new Cell[] { photos[photo].Clue, A, Sin(A), Cos(A), Tan(A) }; photo++; Clue(); Message = "Click! " + Message; return row;
        }

        // ---- the questions
        Action Look(string say, double angle, double far = 20, int draw = 0, bool hide = false) => () => { mission = turning = false; secret = hide; theta.Value = angle; r.Value = far; draws.Index = draw; Message = say; };

        void Ask()
        {
            int less = 5 + Random.Next(6), special = new[] { 30, 45, 60 }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "The ratio does not depend on r", Marks = 1, Level = 1, Uses = new[] { "r" }, Ask = $"The lamp moves along the arm from `r = {less}` m to `r = {less * 2}` m, while `theta` stays {special}°. What happens to `sin theta`?",
                Options = new[] { "It stays the same", "It becomes twice as large", "It becomes half as large", "It grows, but not to twice its size" }, Why = "`y` and `r` both become twice as large, so `y/r` stays the same. The triangles are similar.",
                Slips = { new Slip { Option = 1, Code = "ratio-as-length", Help = "`y` becomes twice as large. What happens to `r`?" }, new Slip { Option = 2, Code = "ratio-as-length", Help = "`r` becomes twice as large. What happens to `y`?" } },
                Show = Look("Move the slider r. Look at y and r, and then at the fraction.", special, less), Prove = Look("y and r are twice as large, and the fraction has the same value.", special, less * 2)
            });
            var (cond, low) = new[] { ("`sin theta < 0` and `tan theta > 0`", 180), ("`cos theta < 0` and `tan theta < 0`", 90), ("`cos theta > 0` and `sin theta < 0`", 270) }[Random.Next(3)];
            Questions.Add(new Question
            {
                Concept = "Signs in the quadrants", Marks = 2, Level = 1, Ask = $"For which values of `theta` between 0° and 360° is {cond}?", Reply = Reply.Interval($"{low}° < theta < {low + 90}°").With("<", "≤", "θ", "°", "or", ">"),
                Slips = { new Slip { Code = "wrong-quadrant", Typed = () => $"{(low == 90 ? 270 : 90)}° < theta < {(low == 90 ? 360 : 180)}°", Help = "Check the signs of `x` and `y` in your quadrant. Remember that `r` is always positive." }, new Slip { Code = "one-condition", Typed = () => low == 180 ? "180° < theta < 360°" : low == 90 ? "90° < theta < 270°" : "180° < theta < 360°", Help = "One of the two conditions is right for all these angles. Now use the other one too." } },
                Working = () => low == 180 ? new[] { "`sin theta < 0`, so `y < 0`: third or fourth quadrant", "`tan theta = y/x > 0`, so `x < 0` too: third quadrant", "`180° < theta < 270°`" } : low == 90 ? new[] { "`cos theta < 0`, so `x < 0`: second or third quadrant", "`tan theta = y/x < 0`, so `y > 0`: second quadrant", "`90° < theta < 180°`" } : new[] { "`cos theta > 0`, so `x > 0`: first or fourth quadrant", "`sin theta < 0`, so `y < 0`: fourth quadrant", "`270° < theta < 360°`" },
                Show = Look("Turn the wheel. In which quadrants does the first condition hold?", 40), Prove = Look("Here both conditions hold. Look at the signs of x and y.", low + 45)
            });
            var triples = new[] { (3, 4, 5), (6, 8, 10), (9, 12, 15), (5, 12, 13), (8, 15, 17), (12, 16, 20) }; var (a, b, h) = triples[Random.Next(triples.Length)]; if (Random.Next(2) == 0) (a, b) = (b, a);
            int s1 = Random.Next(3), x = s1 < 2 ? -a : a, y = s1 > 0 ? -b : b; bool useCos = Random.Next(2) == 0; Fraction answer = new Fraction(useCos ? x : y, h); double angle = Turn(x, y);
            Questions.Add(new Question
            {
                Concept = "Ratio from a point", Marks = 3, Level = 2, Ask = $"The lamp stands at `P({x} ; {y})`, measured in metres from the axle. Determine `{(useCos ? "cos" : "sin")} theta` without a calculator.", Reply = Reply.Exact(answer).With("/", "−", "√"),
                Slips = { new Slip { Code = "swapped-ratio", Typed = () => new Fraction(useCos ? y : x, h).ToString(), Help = useCos ? "`cos theta` uses the side along the `x`-axis." : "`sin theta` uses the upright side `y`." }, new Slip { Code = "tan-for-ratio", Typed = () => new Fraction(useCos ? x : y, useCos ? y : x).ToString(), Help = "First calculate `r`, the distance from the axle to P." } },
                Working = () => new[] { "`r^2 = x^2 + y^2`", $"`r = sqrt({Sub(x)}^2 + {Sub(y)}^2) = {h}`", $"`{(useCos ? $"cos theta = x/r = {answer}" : $"sin theta = y/r = {answer}")}`" },
                Show = Look("P is on the arm. Which two sides of the triangle do you know?", angle, h, useCos ? 1 : 0, true), Prove = Look($"r is {h} m, and the fraction has the sign of {(useCos ? "x" : "y")}.", angle, h, useCos ? 1 : 0)
            });
            var (o, n, hyp) = new[] { (3, 4, 5), (4, 3, 5), (5, 12, 13), (12, 5, 13), (8, 15, 17), (15, 8, 17) }[Random.Next(6)]; bool below = Random.Next(2) == 0; Fraction sin = new Fraction(below ? -o : o, hyp), tanA = new Fraction(below ? o : -o, n); double turned = Turn(-n, below ? -o : o);
            Questions.Add(new Question
            {
                Concept = "One ratio from another", Marks = 3, Level = 2, Ask = $"`sin theta = {sin}` and `90° < theta < 270°`. Determine `tan theta` without a calculator.", Reply = Reply.Exact(tanA).With("/", "−", "√"),
                Slips = { new Slip { Code = "sign-of-x", Typed = () => (-tanA).ToString(), Help = "Between 90° and 270° the arm is on the left. What does that say about `x`?" }, new Slip { Code = "cos-for-tan", Typed = () => new Fraction(-n, hyp).ToString(), Help = "That is `cos theta`. Which two sides does `tan theta` use?" }, new Slip { Code = "tan-upside-down", Typed = () => (1 / tanA).ToString(), Help = "`tan theta` is `y` divided by `x`." } },
                Working = () => new[] { $"`y = {(below ? -o : o)}` and `r = {hyp}`", $"`x^2 = {hyp}^2 - {Sub(below ? -o : o)}^2 = {n * n}`", $"`x = -{n}`, because the arm is on the left", $"`tan theta = y/x = {tanA}`" },
                Show = Look("Draw this triangle on paper. Which side is missing, and what is its sign?", turned, hyp, 2, true), Prove = Look($"x is negative on this side of the wheel, and x = −{n}.", turned, hyp, 2)
            });
            int stop = new[] { 30, 150, 210, 330 }[Random.Next(4)], up = 22 + (int)Math.Round(20 * Sin(stop));
            Questions.Add(new Question
            {
                Concept = "Height of the cabin", Marks = 2, Level = 2, Unit = "m", Ask = $"The radius of the wheel is 20 m, and the axle is 22 m above the ground. How high above the ground does the red cabin hang from the wheel when `theta = {stop}°`? Don't use a calculator.", Reply = Reply.Exact(up).With("−", ","),
                Slips = { new Slip { Code = "forgot-axle", Typed = () => Num(up - 22), Help = "That is `y`, measured from the axle. The question is about the height above the ground." }, new Slip { Code = "sign-of-sin", Typed = () => Num(44 - up), Help = "Is the cabin above or below the axle at this angle?" } },
                Working = () => new[] { $"`y = r sin theta = 20 sin {stop}° = 20 * {Sub(new Fraction(Sin(stop) > 0 ? 1 : -1, 2))} = {up - 22}`", $"Height `= 22 {(up > 22 ? "+" : "-")} {Math.Abs(up - 22)} = {up}` m" },
                Show = Look("The axes go through the axle, not along the ground.", stop, 20, 0, true), Prove = Look($"The cabin is {Math.Abs(up - 22)} m {(up > 22 ? "above" : "below")} the axle.", stop)
            });
            var (u, v, w) = new[] { (3, 4, 5), (4, 3, 5), (5, 12, 13), (12, 5, 13), (8, 15, 17), (15, 8, 17) }[Random.Next(6)]; bool down = Random.Next(2) == 0; double sharp = Math.Atan((double)v / u) * 180 / Math.PI, size = down ? 180 + sharp : 180 - sharp;
            Questions.Add(new Question
            {
                Concept = "Angle from a point", Marks = 3, Level = 3, Unit = "°", Ask = $"The lamp stands at `P(-{u} ; {(down ? -v : v)})`. Calculate `theta`, for `0° < theta < 360°`. You may use a calculator. Round your answer to ONE decimal place.", Reply = Reply.Rounded(size, 1),
                Slips = { new Slip { Code = "calculator-angle", Typed = () => Fixed(down ? sharp : -sharp, 1), Help = "Your calculator gives an angle in the first or fourth quadrant. In which quadrant is P?" }, new Slip { Code = "wrong-quadrant", Typed = () => Fixed(360 - size, 1), Help = "The small angle is right. Now look where P is: above or below the `x`-axis?" }, new Slip { Code = "swapped-tan", Typed = () => Fixed(down ? 270 - sharp : 90 + sharp, 1), Help = "`tan` is `y` divided by `x`." } },
                Working = () => new[] { $"`tan theta = {(down ? -v : v)}/(-{u})`", $"The small angle with the `x`-axis is {Num(sharp, 1)}°.", $"P is in the {(down ? "third" : "second")} quadrant: `theta = 180° {(down ? "+" : "-")} {Num(sharp, 1)}° = {Fixed(size, 1)}°`" },
                Show = Look("How large is the small angle between the arm and the x-axis? In which quadrant is P?", size, w, 2, true), Prove = Look("The red arc shows the whole angle.", size, w, 2)
            });
            var (goal, right, mirror) = new[] { ("`cos theta = -1/2` and `tan theta > 0`", 240, 120), ("`sin theta = 1/2` and `cos theta < 0`", 150, 30), ("`sin theta = -1/2` and `cos theta > 0`", 330, 210), ("`cos theta = 1/2` and `sin theta < 0`", 300, 60) }[Random.Next(4)];
            Questions.Add(new Question
            {
                Concept = "Turn the wheel to a ratio", Marks = 2, Level = 3, Uses = new[] { "theta" }, Ask = $"Turn the wheel in the scene to the angle between 0° and 360° where {goal}. Then check your drawing.",
                Check = () => { double t = Math.Round(theta.Value, 1); return secret ? Verdict.Unread("Press Show me first. Then turn the wheel.") : t == right ? Verdict.Right() : t == mirror ? Verdict.Wrong("other-angle", "The first condition holds here. Check the second one: there are two places like this on the wheel.", 0.5) : Verdict.Wrong("angle", $"Not here. The radius is 20 m. How long must {(goal.StartsWith("`cos") ? "x" : "y")} be, and on which side?"); },
                Solve = Look("", right), Why = $"`{(goal.StartsWith("`cos") ? "x" : "y")} = {(goal.Contains("-1/2") ? "-10" : "10")}` and `r = 20`. Of the two places on the wheel, only `theta = {right}°` fits the second condition.",
                Show = Look("The radius is 20 m. How long is the side that you need?", 0), Prove = Look("Compare the side with the radius: it is half as long.", right, 20, goal.StartsWith("`cos") ? 1 : 0)
            });
        }
    }
}
