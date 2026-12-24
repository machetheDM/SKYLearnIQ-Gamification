using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A crate on a rough table, pulled by a mass hanger. It stays at rest until the hanging mass is large enough. 1 unit is 20 cm.</summary>
    public class NewtonSlipGraph : NewtonProblem
    {
        const double Metre = 5, Top = 4.6, Travel = 0.44, Wheel = 0.5, StartHook = 4.3, Hang = 0.65;
        static readonly V3 Axle = new V3(3.95, Top + 0.1, 0);
        double crate, still, sliding, limit, large, extra;      // kg, μs, μk, kg at which it slips, kg for Y, kg put in the crate
        bool loaded;

        double Carried => crate + (loaded ? extra : 0);
        double Limit(double m) => still * m;                    // the largest hanging mass that a crate of this mass can hold
        double Hung => hanging.Value;
        bool Slips => Hung > Limit(Carried) + 1e-6;
        double Acceleration(double hung) => hung > Limit(Carried) + 1e-6 ? (hung - sliding * Carried) * G / (hung + Carried) : 0;
        double Friction => Slips ? sliding * Carried * G : Hung * G;
        double Tension => Hung * (G - Acceleration(Hung));
        double Largest => Acceleration0(large);
        double Acceleration0(double hung) => hung > limit + 1e-6 ? (hung - sliding * crate) * G / (hung + crate) : 0;

        LabSlider hanging; Prop box, hanger, pulley, load; Shape pieces; NewtonString cord; Sign mass, name; double drawn = -1;
        Question diagram, coefficient, large2, more;

        public override string Id => "exam-newton-slip-graph";
        public override string Title => "How much mass makes the crate slip?";
        public override string Aim => "Add mass to a hanger until static friction can't hold the crate. Find the coefficient of static friction and an acceleration.";
        public override string[] Problem => new[]
        {
            $"In an experiment, a crate of mass {Num(crate)} kg lies at rest on a rough horizontal table. A light inextensible string joins it to a mass hanger. The string runs over a frictionless pulley.",
            "Learners put mass pieces on the hanger. They measure the acceleration of the crate for each hanging mass (the hanger and its pieces), and draw a graph of acceleration against hanging mass.",
            $"The crate stays at rest until the hanging mass is {Num(limit)} kg. It is then on the point of moving. With any larger mass it accelerates. For a hanging mass of {Num(large)} kg, the acceleration on the graph is Y.",
            $"The coefficient of kinetic friction between the crate and the table is {Num(sliding)}. Ignore air friction."
        };
        public override string[] PastPapers => new[] { "NSC November 2024 P1, question 2", "NSC May/June 2016 P1, question 2", "NSC November 2015 P1, question 2.1" };
        public override string Model => "The string has no mass, and the pulley turns without friction. The coefficients of friction are the same everywhere on the table. The motion is shown slower than real life.";
        public override string[] DataSheet => new[] { "F<sub>net</sub> = ma", "f<sub>s</sub><sup>max</sup> = μ<sub>s</sub>N", "f<sub>k</sub> = μ<sub>k</sub>N", "w = mg", "g = 9,8 m·s⁻²" };

        protected override void SetUp()
        {
            crate = new[] { 6, 8, 10 }[Random.Next(3)]; still = new[] { 0.4, 0.45, 0.5 }[Random.Next(3)]; sliding = Given(still - 0.1); limit = Given(still * crate); large = Math.Ceiling(limit) + 2 + Random.Next(0, 2); extra = 4;
            Scene.Room = "NewtonHall"; Camera(-0.35, 4.2, 20, 10, 7); ArrowScale = 0.022;
            Scene.Add("NewtonTable", 3, Top); pulley = Scene.Add("NewtonPulley", Axle.X, Axle.Y);
            box = Scene.Add("NewtonCrateBig"); hanger = Scene.Add("NewtonHanger"); hanger.Scale = Hang; hanger.Tap = "hanging"; cord = new NewtonString(Scene);
            load = Scene.Add("NewtonBlock"); Scene.Display(load, "Face", 0.4, "FFFFFF").Text = Num(extra) + " kg";
            name = Scene.Display(box, "Face", 0.5, "0F2A3F");
            pieces = Scene.Shape("C99A2E"); pieces.Parent = hanger; pieces.At = new V3(0, -3, 0);
            mass = Note("", 0, 0, -0.6, 0.42, "854D0E");

            Pull(new NewtonBody
            {
                Name = "Crate", Prop = box, Middle = new V3(0, 0.7, 0), Depth = 1.4, Closed = () => diagram.Closed && (!loaded || more.Closed), NetKnown = () => large2.Closed,
                Touches =
                {
                    new NewtonTouch { Name = "table", From = new V3(-0.95, -0.04, 0), To = new V3(0.95, -0.04, 0), Label = new V3(0, -0.45, 0) },
                    new NewtonTouch { Name = "string", From = new V3(1.12, 0.6, 0), To = new V3(1.12, 0.6, 0), Label = new V3(0.7, -0.45, 0), Leaves = () => new V3(1, 0, 0) }
                },
                Forces =
                {
                    NewtonTablePulley.Known(NewtonForce.Weight(() => Carried * G), 0, 0, () => coefficient.Closed), NewtonTablePulley.Known(NewtonForce.Normal(() => new V3(0, Carried * G, 0)), 0, 1.6, () => coefficient.Closed),
                    NewtonTablePulley.Known(NewtonForce.Tension(() => new V3(Tension, 0, 0)), 1.12, 0.6, () => coefficient.Closed && (!Slips || large2.Closed)), NewtonTablePulley.Known(NewtonForce.Friction("f", () => new V3(-Friction, 0, 0)), -0.95, 0.08, () => coefficient.Closed && (!Slips || large2.Closed))
                }
            });
            Ask();
            hanging = Slider("hanging", "Hanging mass", 0.5, Math.Max(large + 1, Math.Ceiling(still * (crate + extra)) + 1), 0.1, 1, "kg", () =>
            {
                Rewind();
                Message = Slips ? "The crate slips. Press Play." : "The crate stays at rest. Add more mass.";
            });
            Timeline(1, 0.4); Rewind();
            ReadAfter(large2, "Acceleration", () => Num(Acceleration(Hung)) + " m·s⁻²");
            Message = "Add hanging mass a little at a time. The crate does not move at first. Why not?";
        }

        void Rewind() { double a = Acceleration(Hung); SetEnd(a > 0 ? Math.Sqrt(2 * Travel / a) : 1); string say = Message; Freeze(() => 0, say)(); }
        /// <summary>Hangs a mass, with or without the extra block, at the start of the motion.</summary>
        void Hang0(double kilograms, bool with = false) { loaded = with; hanging.Value = Math.Round(kilograms, 1); Rewind(); }
        Action Hung0(double kilograms, string say, int body, bool with = false, bool run = false) => () =>
        {
            Hang0(kilograms, with); See(body);
            if (run) Run(() => 0, () => End, say)(); else Message = say;
        };

        protected override void Place(double dt)
        {
            double moved = Acceleration(Hung) * Now * Now / 2 * Metre;
            box.At = new V3(-2.3 + moved, Top, 0); hanger.At = new V3(Axle.X + Wheel, StartHook - moved, 0);
            name.Text = Num(crate) + (loaded && !SeesWhole ? " + " + Num(extra) : "") + " kg"; name.Size = loaded && !SeesWhole ? 0.4 : 0.5; load.Visible = loaded && SeesWhole; load.At = box.Place(new V3(0, 1.6, 0)); load.Turn = box.Turn;
            cord.Through(new[] { box.Anchor("Right") }.Concat(NewtonString.Round(Axle, Wheel, 90, 0)).Append(hanger.At).ToList());
            pulley["Wheel"].Turn = new V3(0, 0, -moved / Wheel * 180 / Math.PI % 360);
            if (drawn != Hung)
            {
                drawn = Hung; const double r = 0.78, thick = 0.24; var outline = new List<(double, double)> { (0, 0) };
                for (double m = 0; m < Hung - 1e-6; m++) { double y0 = m * thick, y1 = Math.Min(Hung, m + 1) * thick; outline.Add((r - 0.09, y0)); outline.Add((r, y0 + 0.03)); outline.Add((r, y1 - 0.02)); outline.Add((r - 0.09, y1)); }
                outline.Add((0, Hung * thick)); pieces.Spin(outline, 24);
            }
            mass.Text = Num(Hung) + " kg"; mass.At = hanger.At + new V3(0.15, -2.5, -0.9); mass.Visible = SeesWhole;
        }

        public override Graph Graph()
        {
            if (!coefficient.Closed || loaded) return null;
            double most = hanging.Max; var now = new Series { Colour = "0F172A" };
            if (!large2.Closed)
            {
                var hold = new Series { Line = true, Name = "Static friction: the crate is at rest", Colour = "DC2626" }; hold.Points.Add((0, 0)); hold.Points.Add((limit, limit * G));
                var slide = new Series { Line = true, Name = "Kinetic friction: the crate slides", Colour = "F59E0B" }; slide.Points.Add((limit, sliding * crate * G)); slide.Points.Add((most, sliding * crate * G));
                now.Points.Add((Hung, Friction));
                return new Graph { Title = "Friction on the crate against hanging mass", X = "Hanging mass (kg)", Y = "Friction (N)", MinX = 0, MaxX = most, Series = { hold, slide, now } };
            }
            var rest = new Series { Line = true, Name = "At rest", Colour = "DC2626" }; rest.Points.Add((0, 0)); rest.Points.Add((limit, 0));
            var line = new Series { Line = true, Name = "Slides" }; for (int i = 0; i <= 30; i++) { double m = limit + 1e-4 + (most - limit) * i / 30; line.Points.Add((m, Acceleration0(m))); }
            now.Points.Add((Hung, Acceleration0(Hung)));
            return new Graph { Title = "Acceleration of the crate against hanging mass", X = "Hanging mass (kg)", Y = "Acceleration (m·s⁻²)", MinX = 0, MaxX = most, Series = { rest, line, now } };
        }

        void Ask()
        {
            double small = Math.Floor(limit * 0.6);
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Define static friction", Marks = 2, Ask = "What does the term static frictional force mean?",
                Options = new[]
                {
                    "The force that opposes the tendency of motion of a stationary object relative to a surface", "The force that opposes the motion of a moving object relative to a surface",
                    "The perpendicular force exerted by a surface on an object in contact with it", "The force that keeps every stationary object at rest"
                },
                Why = "The key words are: opposes, tendency of motion, stationary object, and relative to (or parallel to) a surface.",
                Slips =
                {
                    new Slip { Option = 1, Code = "kinetic-for-static", Help = "That is kinetic friction. Static means that the object does not move over the surface." },
                    new Slip { Option = 2, Code = "normal-for-friction", Help = "That is the normal force. Friction acts parallel to the surface." },
                    new Slip { Option = 3, Code = "any-stationary-object", Help = "An object with no sideways push or pull also stays at rest. What does friction oppose?" }
                },
                Show = () => Hung0(small, "The string pulls the crate, but the crate does not move. Something opposes the pull. Where does it act?", 0)()
            });
            Questions.Add(new Question
            {
                Number = "1.2", Concept = "Net force on a body at rest", Marks = 1, Ask = $"The hanging mass is {Num(small)} kg, and the crate is at rest. What is the magnitude of the net force on the crate?",
                Options = new[] { "0 N", Num(small * G) + " N", Num(crate * G) + " N" },
                Why = "The crate stays at rest, so the net force on it is zero. Friction is as large as the tension.",
                Slips = { new Slip { Option = 1, Code = "tension-for-net-force", Help = "That is the pull of the string only. Friction acts too." }, new Slip { Option = 2, Code = "weight-for-net-force", Help = "That is the weight of the crate. The table balances it." } },
                Show = () => Hung0(small, "The velocity of the crate stays zero. What does Newton's first law say about the net force?", 0)()
            });
            Questions.Add(diagram = new Question
            {
                Number = "1.3", Concept = "Horizontal forces just before it moves", Marks = 2, Ask = $"Draw a labelled free-body diagram of all the HORIZONTAL forces on the crate just before it starts to move. Which description fits your diagram?",
                Options = new[]
                {
                    "Tension to the right and static friction to the left, with arrows of the same length", "Tension to the right and static friction to the left, with the longer arrow for tension",
                    "Only tension, to the right", "Static friction to the right and tension to the left, with arrows of the same length"
                },
                Why = "Just before it moves, the crate is still at rest. The two horizontal forces are equal in size and opposite in direction.",
                Slips =
                {
                    new Slip { Option = 1, Code = "net-force-at-rest", Help = "With a longer arrow there is a net force, and the crate would accelerate. Does it move yet?" },
                    new Slip { Option = 2, Code = "friction-left-out", Help = "Then what keeps the crate at rest?" },
                    new Slip { Option = 3, Code = "tension-direction", Help = "A string can only pull. Which way does the string lead from the crate?" }
                },
                Show = () => Hung0(limit, "The crate is pulled apart from the table and the string, just before it slips. Which forces act along the table?", 1)(),
                Prove = () => Hung0(limit, "The arrows for T and f are equally long. Change the hanging mass and watch friction change with it.", 1)()
            });
            Questions.Add(coefficient = new Question
            {
                Number = "1.4.1", Concept = "Coefficient of static friction", Marks = 4, WithinAmount = 0.005, Ask = "Calculate the coefficient of static friction (μ<sub>s</sub>) between the crate and the table.",
                Answer = () => limit / crate,
                Slips =
                {
                    new Slip { Code = "upside-down", Value = () => crate / limit, Help = "Friction divided by the normal force. You divided the other way round." },
                    new Slip { Code = "used-both-masses", Value = () => limit / (crate + limit), Help = "The table carries only the crate. The hanger does not press on the table." },
                    new Slip { Code = "used-mass-for-y", Value = () => large / crate, Help = "Use the hanging mass at which the crate is on the point of moving." }
                },
                Working = () => new[]
                {
                    $"For the hanging mass: T = mg = ({Num(limit)})(9,8) = {Num(limit * G)} N", $"For the crate: f<sub>s</sub><sup>max</sup> = T = {Num(limit * G)} N", "f<sub>s</sub><sup>max</sup> = μ<sub>s</sub>N",
                    $"{Num(limit * G)} = μ<sub>s</sub>({Num(crate)})(9,8)", $"μ<sub>s</sub> = {Num(limit / crate)}"
                },
                Show = () => Hung0(limit, "The crate is on the point of moving. Friction is now as large as it can be. How large is the pull of the string?", 0)(),
                Prove = () => Hung0(limit, "Divide the friction f by the normal force N. The graph on the Scene tab shows how friction grows up to this point, and then drops.", 1)()
            });
            Questions.Add(large2 = new Question
            {
                Number = "1.4.2", Concept = "Acceleration from the graph", Marks = 5, Unit = "m·s⁻²", WithinAmount = 0.03, Ask = $"Calculate the magnitude of the acceleration that Y stands for, when the hanging mass is {Num(large)} kg.",
                Answer = () => Largest,
                Slips =
                {
                    new Slip { Code = "used-static", Value = () => (large - still * crate) * G / (large + crate), Help = "The crate slides now. Which coefficient of friction must you use?" },
                    new Slip { Code = "tension-is-weight", Value = () => (large - sliding * crate) * G / crate, Help = "The hanger accelerates too, so the tension is smaller than its weight." },
                    new Slip { Code = "left-out-friction", Value = () => large * G / (large + crate), Help = "Kinetic friction acts on the crate." }
                },
                Working = () => new[]
                {
                    "For the crate, right is positive: T − μ<sub>k</sub>N = ma", $"T − ({Num(sliding)})({Num(crate)})(9,8) = {Num(crate)}a … (1)", "For the hanging mass, down is positive: mg − T = ma", $"({Num(large)})(9,8) − T = {Num(large)}a … (2)",
                    $"Add (1) and (2): {Num(large * G)} − {Num(sliding * crate * G)} = {Num(crate + large)}a", $"Y = a = {Num(Largest)} m·s⁻²"
                },
                Show = () => Hung0(large, "Now the crate slides. Which kind of friction acts on it? Does the hanger also accelerate?", 0, false, true)(),
                Prove = () => Hung0(large, "The net force on the crate, divided by its mass, gives Y. Find Y on the graph on the Scene tab.", 1)()
            });
            Questions.Add(more = new Question
            {
                Number = "1.5", Concept = "Friction and the normal force", Marks = 2, Ask = $"A {Num(extra)} kg block is now put in the crate, and the experiment is done again. What happens to the MAXIMUM static frictional force on the crate? Choose the answer with the right reason.",
                Options = new[] { "It increases: the normal force on the crate increases", "It remains the same: the surfaces did not change", "It decreases: the crate is harder to move", "It increases: the coefficient of static friction increases" },
                Why = "f<sub>s</sub><sup>max</sup> = μ<sub>s</sub>N. The coefficient stays the same, but the table must push up with a larger normal force.",
                Slips =
                {
                    new Slip { Option = 1, Code = "only-surfaces", Help = "The coefficient depends on the surfaces. The maximum friction depends on one more thing." },
                    new Slip { Option = 2, Code = "friction-harder", Help = "If it is harder to move, is the maximum friction smaller or larger?" },
                    new Slip { Option = 3, Code = "coefficient-changes", Help = "The coefficient depends only on the two surfaces. What else is in the equation?" }
                },
                Show = () => { Hung0(limit, "The block is in the crate, and the hanging mass has not changed. How hard must the table push up now?", 0, true)(); },
                Prove = () => Hung0(Math.Floor(still * (crate + extra) * 10 + 1e-6) / 10, "The crate now holds this larger mass before it slips. Compare the arrows for N and f with those of the empty crate.", 1, true)()
            });
            Questions.Add(new Question
            {
                Number = "1.6", Concept = "Kinetic and static friction", Marks = 1, KeepOrder = true, Ask = "How does the kinetic frictional force on the sliding crate compare with the maximum static frictional force on the same crate?",
                Options = new[] { "It is larger", "It is smaller", "It is equal" }, Right = 1,
                Why = "μ<sub>k</sub> is smaller than μ<sub>s</sub> and the normal force is the same. It is easier to keep the crate moving than to start it.",
                Slips = { new Slip { Option = 0, Code = "kinetic-larger", Help = "Compare the two coefficients." }, new Slip { Option = 2, Code = "kinetic-equal", Help = "Compare the two coefficients." } }
            });
        }
    }
}
