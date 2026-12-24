using System;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>A space probe on the surface of a planet, and at a height above it. The planet's radius is drawn as 2,2 units.</summary>
    public class NewtonGravitation : ExamProblem
    {
        const double Big = 6.67, Drawn = 2.2, Sky = 40, ArrowAtSurface = 2.7;    // Big × 10⁻¹¹ N·m²·kg⁻²; the sky keeps the ground out of view
        double mass, radiusX, planetX, given;               // kg, 10⁶ m, 10²⁴ kg, km
        double radiusY, planetY, weightY;                   // 10⁶ m, 10²⁴ kg, N
        static double Pull(double planet, double m, double r) => Big * planet * m / (r * r) * 10;     // N, with r in 10⁶ m and planet in 10²⁴ kg
        double Radius => Which == 1 ? radiusY : Which == 2 ? 2 * radiusX : radiusX;
        double Planet => Which == 1 ? planetY : Which == 2 ? 2 * planetX : planetX;
        int Which => planet.Index;
        double High => Which == 0 ? height.Value : 0;       // km
        double Force(double km) => Pull(Planet, mass, Radius + km / 1000);
        double Surface => Pull(planetX, mass, radiusX);

        LabSlider height; LabChoice planet; Prop ball, probe; VectorArrow onProbe, onPlanet; Sign probeName, planetName, planetLabel, sizeR, sizeH, sum; Shape lineR, lineH, ends; double seen, wide = 18, middle = 2.6, tall = 1; int coloured = -1; double drawnR = -1, drawnH = -1;
        Question weight, pair, lifted, twice, scaled, heavy;

        public override string Id => "exam-newton-gravitation";
        public override string Topic => "Newton's laws";
        public override string Subject => "Physics";
        public override string Title => "A probe above a planet";
        public override string Aim => "Use Newton's law of universal gravitation for a space probe on a planet, and high above it.";
        public override string[] Problem => new[]
        {
            $"A space probe of mass {Num(mass)} kg stands on the surface of planet X. The mass of planet X is {Num(planetX)} × 10²⁴ kg and its radius is {Num(radiusX)} × 10⁶ m.",
            $"The probe is later at rest for a moment at a height of {Num(given)} km ABOVE THE SURFACE of planet X.",
            $"The same probe then goes to planet Y, which has a radius of {Num(radiusY)} × 10⁶ m. On the surface of planet Y its weight is {Num(weightY)} N."
        };
        public override string[] PastPapers => new[] { "NSC May/June 2026 P1, question 1.1", "NSC May/June 2025 P1, question 1.2", "NSC May/June 2023 P1, question 1.4", "NSC November 2022 P1, question 1.2", "NSC May/June 2022 P1, question 1.4", "NSC May/June 2019 P1, question 2.2" };
        public override string Model => "The planets are perfect spheres that do not turn. The probe is drawn far too large. Its own size is not part of any distance.";
        public override string[] DataSheet => new[] { "F = Gm₁m₂/r²", "G = 6,67 × 10⁻¹¹ N·m²·kg⁻²", "w = mg", "1 km = 10³ m" };

        protected override void Build()
        {
            mass = 200 + 50 * Random.Next(0, 13); radiusX = 3.2 + 0.2 * Random.Next(0, 16); planetX = Math.Round((4.5 + 5 * Random.NextDouble()) * radiusX * radiusX / Big / 10, 2); given = 100 * Random.Next(9, 24);
            radiusX = Math.Round(radiusX, 1); radiusY = Math.Round(radiusX + (Random.Next(2) == 0 ? 1.1 : -0.9), 1); planetY = Math.Round((4 + 9 * Random.NextDouble()) * radiusY * radiusY / Big / 10, 2); weightY = Math.Round(Pull(planetY, mass, radiusY)); planetY = weightY * radiusY * radiusY / Big / mass / 10;
            Scene.Room = "NightSky"; ball = Scene.Add("NewtonPlanet", 0, Sky); probe = Scene.Add("NewtonSatellite", 0, Sky); probe.Scale = 0.5; probe.Tap = "height"; ball.Tap = "planet";
            onProbe = new VectorArrow(Scene, "A78BFA", 0.07); onPlanet = new VectorArrow(Scene, "FACC15", 0.07);
            lineR = Scene.Shape("93C5FD", 1, true); lineH = Scene.Shape("FDBA74", 1, true); ends = Scene.Shape("FFFFFF", 1, true); ends.Ball(0.11);
            probeName = Scene.Label("", 0, 0, 0, 0.5, "5B21B6"); planetName = Scene.Label("", 0, 0, 0, 0.5, "854D0E"); planetLabel = Scene.Label("", 0, 0, 0, 0.5, "0F172A"); sizeR = Scene.Label("", 0, 0, 0, 0.45, "1D4ED8"); sizeH = Scene.Label("", 0, 0, 0, 0.45, "9A3412"); sum = Scene.Label("r = R + h", 0, 0, 0, 0.5, "0F172A");
            Ask();
            height = Slider("height", "Height above the surface", 0, Math.Round(2 * radiusX, 1) * 1000, 100, 0, "km", () => Message = "The blue line is the radius R. The orange line is the height h. Which distance does the formula need?");
            height.Visible = () => Which == 0;
            planet = Choice("planet", "Planet", new[] { "X", "Y", "Z" }, () => Message = Which == 0 ? "This is planet X." : Which == 1 ? "This is planet Y. The probe stands on its surface." : "Planet Z has twice the mass and twice the radius of planet X."); planet.Visible = () => lifted.Closed;
            Message = "Move the probe away from the planet. The arrow shows the gravitational force on it.";
        }

        void Put(int which, double km, string say) { planet.Index = which; height.Value = km; Message = say; }
        bool Known => Which == 1 || (Which == 2 ? scaled.Closed && weight.Closed : weight.Closed && (High <= 0 || lifted.Closed && twice.Closed || lifted.Closed && Math.Abs(High - given) < 1));
        string Newtons => Num(Force(High), Force(High) < 100 ? 1 : 0) + " N";

        // An arrow in front of a planet looks as if it starts at the middle of it.
        V3 Front(double x, double y, double z) { double k = (wide + z) / wide; return new V3(middle + (x - middle) * k, Sky + y * k, z); }

        protected override void Pose(double dt)
        {
            double r = Which == 2 ? 2 * Drawn : Which == 1 ? Drawn * radiusY / radiusX : Drawn, to = High / 1000 / radiusX * Drawn;
            seen = dt == 0 || Math.Abs(seen - to) < 0.01 ? to : Ease(seen, to, 5, dt); double far = r + seen, z = -r - 0.4;
            wide = Which == 2 ? 23 : 18; middle = Which == 2 ? 0.8 : 2.6; Scene.Look(middle, Sky, 0, wide, 0, 0);
            ball.Scale = r; ball.Turn = new V3(0, tall += dt * 1.5, 8);
            if (coloured != Which) { coloured = Which; ball["Sea"].Colour = new[] { "B4633F", "3B6EA8", "7A6A9E" }[Which]; ball["Land"].Colour = new[] { "D08A5B", "7FB0D6", "A99BC9" }[Which]; }
            probe.At = new V3(far + 0.45, Sky, 0); probe.Turn = new V3(0, 0, -90);
            double length = ArrowAtSurface * Force(High) / Surface; bool show = Which == 0 || Which == 1 && heavy.Closed || Which == 2 && scaled.Closed;
            // Both arrows start at the body on which the force acts.
            onProbe.Show(Front(far + 0.45, 0.2, z), new V3(-length, 0, 0), show); onPlanet.Show(Front(0, -0.25, z), new V3(length, 0, 0), show && pair.Closed);
            probeName.Visible = show || Known; probeName.Text = "F on the probe" + (Known ? " = " + Newtons : ""); probeName.At = Front(Math.Min(6.1, Math.Max(far + 0.3, 2.6)), 1.35, z);
            planetName.Visible = onPlanet.Shape.Visible; planetName.Text = "F on the planet"; planetName.At = Front(0.2, -0.95, z);
            planetLabel.Text = "Planet " + "XYZ"[Which]; planetLabel.At = Front(0, r + 0.55, 0);
            if (Which == 1) { probeName.Text = "Weight = " + Num(weightY) + " N"; }
            double low = -r - 0.55;
            if (Math.Abs(drawnR - r) > 0.005) { drawnR = r; Measure(lineR, r); }
            if (Math.Abs(drawnH - seen) > 0.005) { drawnH = seen; if (seen > 0.15) Measure(lineH, seen); }
            lineR.At = Front(0, low, 0); lineH.At = Front(r, low, 0); lineH.Visible = sizeH.Visible = seen > 0.15; ends.At = Front(0, 0, z); ends.Scale = V3.One;
            sizeR.Text = Which == 2 ? "2R" : $"R = {Num(Radius)} × 10⁶ m"; sizeR.At = Front(Math.Min(r / 2, 1.1) - (Which == 2 ? 0 : 0.9), low - 0.55, 0);
            sizeH.Text = $"h = {Num(High)} km"; sizeH.At = Front(r + Math.Max(seen / 2, 1.2) + 0.3, low - 0.55, 0);
            sum.Visible = lifted.Closed && seen > 0.15; sum.At = Front(far / 2, low - 1.35, 0);
        }
        static void Measure(Shape s, double length) => s.Tube(new[] { new V3(0, 0.22, 0), new V3(0, -0.22, 0), V3.Zero, new V3(length, 0, 0), new V3(length, 0.22, 0), new V3(length, -0.22, 0) }, 0.045, 6);

        public override Graph Graph()
        {
            if (!twice.Closed || !weight.Closed || Which != 0) return null;
            var line = new Series { Line = true }; for (int i = 0; i <= 40; i++) { double km = height.Max * i / 40; line.Points.Add((radiusX + km / 1000, Force(km))); }
            var now = new Series { Colour = "0F172A" }; now.Points.Add((radiusX + High / 1000, Force(High)));
            return new Graph { Title = "Force on the probe against distance from the centre", X = "r (× 10⁶ m)", Y = "F (N)", MinX = 0, Series = { line, now } };
        }

        void Ask()
        {
            Questions.Add(new Question
            {
                Number = "1.1", Concept = "Newton's law of universal gravitation", Marks = 2, Ask = "Which statement is Newton's law of universal gravitation?",
                Options = new[]
                {
                    "Each particle attracts every other particle with a force that is directly proportional to the product of their masses and inversely proportional to the square of the distance between their centres",
                    "Each particle attracts every other particle with a force that is directly proportional to the product of their masses and inversely proportional to the distance between their centres",
                    "Each particle attracts every other particle with a force that is directly proportional to the sum of their masses and inversely proportional to the square of the distance between their centres",
                    "A larger particle attracts a smaller particle with a force that is directly proportional to the larger mass only"
                },
                Why = "Marks are given for: directly proportional to the PRODUCT of the masses, and inversely proportional to the SQUARE of the distance between their centres.",
                Slips =
                {
                    new Slip { Option = 1, Code = "forgot-square", Help = "Look at r in the formula on the data sheet." },
                    new Slip { Option = 2, Code = "sum-for-product", Help = "Look at m₁ and m₂ in the formula. Are they added?" },
                    new Slip { Option = 3, Code = "one-way-gravity", Help = "Both particles attract each other, and both masses are in the formula." }
                }
            });
            Questions.Add(weight = new Question
            {
                Number = "1.2", Concept = "Weight on a planet's surface", Marks = 4, Unit = "N", Ask = "Use the law of universal gravitation to calculate the weight of the probe on the surface of planet X.",
                Answer = () => Surface,
                Slips =
                {
                    new Slip { Code = "earth-g", Value = () => mass * 9.8, Help = "g is 9,8 m·s⁻² only near the Earth. Use the mass and the radius of planet X." },
                    new Slip { Code = "forgot-square", Value = () => Surface * radiusX * 1e6, Help = "Square the distance between the centres." }
                },
                Working = () => new[] { "F = Gm₁m₂/r²", $"F = (6,67 × 10⁻¹¹)({Num(planetX)} × 10²⁴)({Num(mass)})/({Num(radiusX)} × 10⁶)²", $"F = {Num(Surface)} N" },
                Show = () => Put(0, 0, "The probe stands on the surface. The blue line goes from its place to the centre of the planet."),
                Prove = () => Put(0, 0, "The weight is the force with which the planet attracts the probe. The distance is the radius of the planet.")
            });
            Questions.Add(pair = new Question
            {
                Number = "1.3", Concept = "Reaction force to a weight", Marks = 2, Ask = "Planet X exerts a gravitational force F on the probe. Which force is the reaction to it, by Newton's third law?",
                Options = new[] { "The gravitational force of the probe on planet X, equal to F in magnitude", "The gravitational force of the probe on planet X, much smaller than F", "The normal force of the surface on the probe", "There is no reaction force, because the probe does not move" },
                Why = "Planet on probe becomes probe on planet: the same kind of force, equal in magnitude and opposite in direction. The normal force also acts on the probe, so it can't be the reaction.",
                Slips =
                {
                    new Slip { Option = 1, Code = "unequal-pair", Help = "Swap m₁ and m₂ in the formula. Does F change?" },
                    new Slip { Option = 2, Code = "normal-is-reaction", Help = "The normal force acts on the probe, like F does. The two forces of a pair act on two different objects." },
                    new Slip { Option = 3, Code = "reaction-needs-motion", Help = "Every force belongs to a pair, also for objects at rest." }
                },
                Show = () => Put(0, given, "Move the probe away from the surface. The planet still pulls it, although nothing touches it. Name the two objects."),
                Prove = () => Put(0, 0, "The two arrows are equally long and act on two different objects. Move the probe: they stay equal.")
            });
            Questions.Add(lifted = new Question
            {
                Number = "1.4.1", Concept = "Gravitational force at a height", Marks = 3, Unit = "N", Ask = $"Calculate the gravitational force on the probe when it is {Num(given)} km above the surface of planet X.",
                Answer = () => Pull(planetX, mass, radiusX + given / 1000),
                Slips =
                {
                    new Slip { Code = "height-for-distance", Value = () => Pull(planetX, mass, given / 1000), Help = "r is the distance between the CENTRES, not the height above the surface." },
                    new Slip { Code = "same-as-surface", Value = () => Surface, Help = "The probe is now further from the centre of the planet." },
                    new Slip { Code = "forgot-square", Value = () => Surface * radiusX / (radiusX + given / 1000), Help = "The force is inversely proportional to the SQUARE of the distance." }
                },
                Working = () => new[]
                {
                    $"r = R + h = {Num(radiusX)} × 10⁶ + {Num(given / 1000)} × 10⁶ = {Num(radiusX + given / 1000)} × 10⁶ m", $"F = (6,67 × 10⁻¹¹)({Num(planetX)} × 10²⁴)({Num(mass)})/({Num(radiusX + given / 1000)} × 10⁶)²",
                    $"F = {Num(Pull(planetX, mass, radiusX + given / 1000))} N"
                },
                Show = () => Put(0, given, "The formula needs the distance between the two centres. Which lines together give this distance? Change km to m."),
                Prove = () => Put(0, given, "The distance r is the blue line and the orange line together.")
            });
            Questions.Add(twice = new Question
            {
                Number = "1.4.2", Concept = "Force and distance: the inverse square", Marks = 2, Ask = "The weight of the probe on the surface of planet X is W. At what height above the surface, in terms of the radius R, is the gravitational force on it ¼W?",
                Options = new[] { "R", "2R", "4R", "½R" },
                Why = "F ∝ 1/r². For a quarter of the force, r must be twice as large: r = 2R. The height above the surface is 2R − R = R.",
                Slips =
                {
                    new Slip { Option = 1, Code = "height-for-distance", Help = "2R is the distance from the centre. How high is this above the surface?" },
                    new Slip { Option = 2, Code = "forgot-square", Help = "The force depends on the square of the distance. By what factor must r change?" },
                    new Slip { Option = 3, Code = "inverse-wrong-way", Help = "At half a radius above the surface, r = 1½R. What is 1/(1½)²?" }
                },
                Show = () => Put(0, 0, "Move the probe up and watch the arrow for F. The formula has r², and r starts at the centre."),
                Prove = () => Put(0, Math.Round(radiusX * 1000), "Now h = R, so r = 2R. The arrow is a quarter as long as on the surface. The graph on the Scene tab shows the same.")
            });
            Questions.Add(scaled = new Question
            {
                Number = "1.5", Concept = "Weight on a planet with other mass and radius", Marks = 2, Ask = "Planet Z has TWICE the mass and TWICE the radius of planet X. The weight of the probe on planet X is W. What is its weight on the surface of planet Z?",
                Options = new[] { "½W", "W", "2W", "¼W" },
                Why = "The mass makes the force 2 times larger. The radius makes it 2² = 4 times smaller. 2 ÷ 4 = ½.",
                Slips =
                {
                    new Slip { Option = 1, Code = "forgot-square", Help = "The two factors do not cancel. Only the radius is squared." },
                    new Slip { Option = 2, Code = "left-out-radius", Help = "The mass doubles the force. What does the larger radius do?" },
                    new Slip { Option = 3, Code = "left-out-mass", Help = "The radius makes the force 4 times smaller. What does the larger mass do?" }
                },
                Show = () => Put(2, 0, "This is planet Z. Change m₁ and r in the formula one after the other. What does each change do to F?"),
                Prove = () => Put(2, 0, "The arrow is half as long as on planet X. Choose planet X to compare.")
            });
            Questions.Add(heavy = new Question
            {
                Number = "1.6", Concept = "Mass of a planet from a weight", Marks = 4, Unit = "× 10²⁴ kg", Ask = "Calculate the mass of planet Y. Give only the number that comes before × 10²⁴ kg.",
                Answer = () => planetY,
                Slips =
                {
                    new Slip { Code = "forgot-square", Value = () => planetY / radiusY / 1e6, Help = "Square the radius." },
                    new Slip { Code = "mass-for-weight", Value = () => planetY / weightY * mass, Help = "F in the formula is the weight in newtons, not the mass of the probe." }
                },
                Working = () => new[] { "F = Gm₁m₂/r²", $"{Num(weightY)} = (6,67 × 10⁻¹¹)m₁({Num(mass)})/({Num(radiusY)} × 10⁶)²", $"m₁ = {Num(planetY)} × 10²⁴ kg" },
                Show = () => Put(1, 0, "This is planet Y. You know the weight, the mass of the probe and the radius. Only one symbol in the formula is left."),
                Prove = () => Put(1, 0, "A planet with more mass, or with a smaller radius, gives a larger weight to the same probe.")
            });
        }
    }
}
