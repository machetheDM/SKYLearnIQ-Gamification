using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// The formal preparation of a standard solution: weigh oxalic acid crystals, dissolve, transfer with rinsing, and
    /// fill a 250 cm³ volumetric flask to its mark. Every loss and every extra drop changes the real concentration.
    /// </summary>
    public class StandardSolution : AcidsExperiment
    {
        const double M = 126, Dry = 90, Flask = 0.25;       // g·mol⁻¹ of (COOH)₂·2H₂O and of (COOH)₂, and dm³
        enum Stage { Weigh, Dissolve, Transfer, Fill, Mixed }

        double wanted, boatMass, zero, onBoat, stuck, inBeaker, held, inFlask, water, displayed, real;
        double nextWanted; int rinses;
        bool tared, boatRinsed, funnelIn, recorded;
        Stage stage;

        Prop balance, boat, pile, tub, spatula, beaker, heap, rod, flask, funnel, wash;
        Sign display;
        LabSlider squeeze; LabChoice view;
        Shape stream, card;
        (Shape, Shape) meniscus;
        double dropTimer;

        public override string Id => "standard-solution";
        public override string Title => "Prepare a standard solution of oxalic acid";
        public override Kind Kind => Kind.Formal;
        public override string Aim => "Make 250 cm³ of an oxalic acid solution with an exactly known concentration.";
        public override string[] Method => new[]
        {
            "Work out the mass of crystals you need for 250 cm³. Read the label on the jar carefully.",
            "Weigh the crystals and tip them into the beaker. Rinse the weighing boat.",
            "Dissolve the crystals in distilled water. Use less than 250 cm³.",
            "Pour the solution through the funnel into the volumetric flask. Rinse the beaker into the flask a few times.",
            "Add water until the bottom of the meniscus is on the mark. Go close and use drops at the end.",
            "Put in the stopper, mix, and record. Try again and compare."
        };
        public override (string, string)[] Variables => new[]
        {
            ("Independent", "Mass of oxalic acid crystals that reaches the flask"), ("Dependent", "Concentration of the solution"),
            ("Controlled", "Volume of the solution (250 cm³), temperature")
        };
        public override string[] Safety => new[] { "Oxalic acid is poisonous and irritates skin and eyes. Wear gloves and goggles.", "Wash your hands afterwards. Never eat or drink in the laboratory." };
        public override string Model => "The crystals dissolve faster than in real life. A real check of the concentration would take a titration, which is done for you at the end.";
        public override string[] DataSheet => new[] { "c = n / V", "n = m / M", "M(H) = 1 g·mol⁻¹", "M(C) = 12 g·mol⁻¹", "M(O) = 16 g·mol⁻¹", "1 dm³ = 1 000 cm³" };

        static readonly V3 WashRest = new V3(3.15, 0, 0.3), BeakerRest = new V3(0.2, 0, 0), SpatulaRest = new V3(-3.4, 0.05, -1.05), RodRest = new V3(-0.95, 0.05, -1.25), BoatAside = new V3(-0.75, 0, -0.75);
        V3 OnPan => balance.Anchor("Pan");
        V3 FunnelIn => flask.Anchor("Mouth");
        static readonly V3 FunnelAside = new V3(2.75, 0.38, -0.95), Upside = new V3(0, 0, 180);

        protected override void Build()
        {
            wanted = new[] { 0.08, 0.1, 0.12, 0.15 }[Random.Next(4)];
            nextWanted = Random.Next(2) == 0 ? 0.2 : 0.25;
            boatMass = Math.Round(2.2 + Random.NextDouble() * 0.6, 2);

            balance = Scene.Add("Balance", -1.6, 0, 0.1); balance.Tap = "zero";
            display = Scene.Display(balance, "Display", 0.19, "8CF5B0");
            boat = Scene.Add("WeighBoat"); pile = Scene.Add("CrystalPile");
            tub = Scene.Add("ChemicalTub", -3.35, 0, 0.45); Face(tub, 1.3, -10.9); tub.Tap = "scoop";
            Scene.Display(tub, "Label", 0.105).Text = "Oxalic acid\n(COOH)₂·2H₂O\ncrystals";
            spatula = Scene.Add("Spatula", SpatulaRest.X, SpatulaRest.Y, SpatulaRest.Z); spatula.Tap = "scoop";
            beaker = Scene.Add("Beaker"); heap = Scene.Add("CrystalPile"); beaker.Tap = "rinse";
            rod = Scene.Add("GlassRod"); rod.Tap = "dissolve";
            flask = Scene.Add("MeasuringFlask", 1.8); flask.Tap = "view";
            funnel = Scene.Add("Funnel"); funnel.Tap = "transfer";
            wash = Scene.Add("WashBottle"); wash.Tap = "squeeze";
            Scene.Display(wash, "Label", 0.1, "1E3A8A").Text = "Distilled\nwater";
            meniscus = Meniscus(flask, 0.06, "8FC1E3");
            stream = Scene.Shape("CFE4F3", 0.7);
            card = Scene.Shape("EDF3F7", 1, true).Panel(0.9, 0.9);

            LabButton Step(string id, string label, Action press, Func<bool> visible, bool main = false)
            { var b = Button(id, label, press, main); b.Visible = visible; b.Enabled = () => !Busy; return b; }
            Step("zero", "Zero the balance", () => { zero = boatMass + onBoat; tared = true; Message = "The balance reads zero with the boat on it. Now add crystals."; }, () => stage == Stage.Weigh && !tared, true);
            Step("scoop", "Add a full scoop (about 0,8 g)", () => Scoop(0.8 + Wobble(0.12)), () => stage == Stage.Weigh);
            Step("pinch", "Add a few crystals (about 0,05 g)", () => Scoop(0.05 + Wobble(0.025)), () => stage == Stage.Weigh);
            Step("less", "Take a few crystals out", () => Scoop(-Math.Min(onBoat, 0.06 + Wobble(0.03))), () => stage == Stage.Weigh && onBoat > 0);
            Step("tip", "Tip the crystals into the beaker", Tip, () => stage == Stage.Weigh && onBoat > 0);
            Step("rinse-boat", "Rinse the weighing boat into the beaker", RinseBoat, () => stage == Stage.Dissolve && !boatRinsed);
            Step("dissolve", "Add 100 cm³ of water and stir", Dissolve, () => stage == Stage.Dissolve, true);
            Step("transfer", "Pour through the funnel into the flask", () => { Decant(false); Then(() => { stage = Stage.Fill; Message = "Some solution always stays on the walls of the beaker."; }); }, () => stage == Stage.Transfer, true);
            var rinse = Step("rinse", "Rinse the beaker into the flask", () => { Squirt(20); Decant(true); Then(() => { rinses++; Message = rinses == 1 ? "The first rinse is in the flask." : $"{rinses} rinses are in the flask."; }); }, () => stage == Stage.Fill);
            rinse.Enabled = () => !Busy && funnelIn && inFlask + 20 < 232 && squeeze.Value == 0;
            squeeze = Slider("squeeze", "Water into the flask", 0, 10, 1, 0);
            squeeze.Format = v => v == 0 ? "None" : v <= 2 ? "Drops" : v <= 5 ? "Slow stream" : "Fast stream";
            squeeze.Visible = () => stage == Stage.Fill; squeeze.Enabled = () => inFlask < Brim;
            view = Choice("view", "View", new[] { "Bench", "Neck of the flask" }, Look); view.Visible = () => stage >= Stage.Fill;
            var mix = Step("mix", "Put in the stopper and mix", Shake, () => stage == Stage.Fill); mix.Enabled = () => !Busy && inFlask > 200 && squeeze.Value == 0;
            Step("again", "Start again with new crystals", Again, () => stage >= Stage.Fill);

            Read("Concentration to make", () => Num(wanted) + " mol·dm⁻³");
            Read("Balance", () => stage == Stage.Weigh ? Shown() : "empty");
            Table.Columns = new[] { new Column("Mass weighed", "g", 2), new Column("Beaker rinses", "", 0), new Column("Flask filled"), new Column("Real concentration", "mol·dm⁻³", 4) };
            Table.Needed = 1; Table.MaxRows = 5;
            Again(); Look();
            Message = $"Make 250 cm³ of a {Num(wanted)} mol·dm⁻³ solution. The crystals are (COOH)₂·2H₂O. First work out the mass you need.";
            Ask();
        }

        double Brim => flask.Model.Capacity - 0.4;
        double Weight => stage == Stage.Weigh ? boatMass + onBoat : 0;
        string Shown() { string s = Num(Math.Abs(Weight - zero) < 0.005 ? 0 : Weight - zero, 2); int c = s.IndexOf(','); return (c < 0 ? s + ",00" : s.PadRight(c + 3, '0')) + " g"; }

        void Again()
        {
            stage = Stage.Weigh; onBoat = stuck = inBeaker = held = inFlask = water = zero = 0; rinses = 0; tared = boatRinsed = recorded = false; funnelIn = true;
            squeeze.Set(0); view.Set(0);
            boat.At = OnPan; boat.Turn = V3.Zero; beaker.At = BeakerRest; beaker.Turn = V3.Zero; rod.At = RodRest; rod.Turn = new V3(0, 0, -90);
            wash.At = WashRest; funnel.At = FunnelIn; funnel.Turn = V3.Zero; flask.At = new V3(1.8, 0, 0); flask.Turn = V3.Zero;
            spatula.At = SpatulaRest; spatula.Turn = new V3(0, 0, -44); spatula["Load"].Visible = false; heap.Visible = false;
            Message = "A clean flask and an empty boat. The balance shows the mass of the boat.";
        }

        void Look()
        {
            if (view.Index == 1) { var m = flask.Anchor("Mark"); Scene.Look(m.X, m.Y, m.Z, 0.66, 0, 0); }
            else Scene.Look(-0.1, 1.25, 0, 11.2, 7, 11);
        }

        // ---- weighing
        void Scoop(double grams)
        {
            bool take = grams < 0;
            V3 up = new V3(0, 0, 0), jar = tub.Anchor("Mouth"), over = boat.Anchor("Middle") + new V3(0, 0.12, 0);
            void Change() { onBoat = Math.Max(0, onBoat + grams); if (onBoat < 0.004) onBoat = 0; }
            Carry(0.28, spatula, take ? over : jar, up, 0.3);
            Then(() => { spatula["Load"].Visible = true; double s = Math.Abs(grams) > 0.3 ? 1 : 0.4; spatula["Load"].Scale = new V3(s, s, s); if (take) Change(); });
            Carry(0.35, spatula, take ? jar : over, up, 0.35);
            Then(() => { spatula["Load"].Visible = false; if (!take) Change(); Message = tared ? "The balance shows the mass of the crystals." : "The balance still includes the mass of the boat."; });
            Carry(0.25, spatula, SpatulaRest, new V3(0, 0, -44), 0.2);
        }

        void Tip()
        {
            displayed = Math.Round(Weight - zero, 2);
            // Some crystals and dust always cling to the boat.
            stuck = Math.Min(onBoat * 0.5, 0.03 + onBoat * 0.012 + Random.NextDouble() * 0.02);
            Carry(0.6, boat, new V3(-0.32, 1.12, 0), V3.Zero, 0.3);
            Carry(0.4, boat, new V3(-0.3, 1.25, 0), new V3(0, 0, -72));
            Then(() => { inBeaker = onBoat - stuck; onBoat = stuck; stage = Stage.Dissolve; heap.Visible = true; Message = "Most of the crystals are in the beaker. A few still cling to the boat."; });
            Carry(0.6, boat, BoatAside, V3.Zero, 0.3);
        }

        // ---- dissolving
        void Squirt(double cm3)
        {
            // The jet comes from the bottle's bent tube, which points to the left.
            Carry(0.4, wash, new V3(0.82, 0.12, 0), V3.Zero, 0.6);
            double before = 0;
            Then(0.6, k => { if (before == 0 && k > 0) before = water; water = Math.Max(water, before + cm3 * k); Pour(stream, wash.Anchor("Tip"), new V3(beaker.At.X, beaker.Surface.Y, 0), 0.014, "CFE4F3"); });
            Carry(0.4, wash, WashRest, V3.Zero, 0.6);
        }

        void RinseBoat()
        {
            Carry(0.4, boat, new V3(-0.3, 1.2, 0), new V3(0, 0, -60), 0.3);
            Squirt(10);
            Then(() => { inBeaker += onBoat; onBoat = 0; boatRinsed = true; Message = "The last crystals are in the beaker too."; });
            Carry(0.4, boat, BoatAside, V3.Zero, 0.3);
        }

        void Dissolve()
        {
            Squirt(100);
            Carry(0.4, rod, new V3(0.32, 0.12, 0), new V3(0, 0, -12), 0.6);
            Then(2.6, k => { double a = k * 40; rod.At = new V3(0.2 + 0.14 * Math.Cos(a), 0.09, 0.14 * Math.Sin(a)); double s = Size(inBeaker) * (1 - k); heap["Crystals"].Scale = new V3(1.2 * s + 0.01, s + 0.01, 1.2 * s + 0.01); });
            Then(() => { heap.Visible = false; stage = Stage.Transfer; Message = "All the crystals have dissolved."; });
            Carry(0.4, rod, RodRest, new V3(0, 0, -90), 0.6);
        }

        // ---- transfer
        void Decant(bool rinse)
        {
            // The beaker turns about its lip, which stays above the funnel.
            V3 lip = FunnelIn + new V3(-0.12, 0.56, 0), edge = new V3(0.38, 0.97, 0);
            Carry(0.45, beaker, lip - edge, V3.Zero, 0.3);
            double before = 0, there = 0;
            Then(rinse ? 0.8 : 1.6, k =>
            {
                if (before == 0) { before = water; there = inFlask; }
                beaker.Turn = new V3(0, 0, -86 * Math.Min(1, 0.35 + k)); beaker.At = lip - edge.Turned(beaker.Turn);
                double left = before + (Film - before) * k; water = left; inFlask = there + before - left;
                if (k < 0.97) Pour(stream, lip, FunnelIn + new V3(0, 0.12, 0), 0.02, "CFE4F3");
            });
            Then(() =>
            {
                double part = before <= 0 ? 0 : (before - Film) / before;     // the share of the acid that leaves the beaker
                held += inBeaker * part; inBeaker *= 1 - part;
                beaker.Turn = V3.Zero; beaker.At = lip - edge;
            });
            Carry(0.4, beaker, BeakerRest, V3.Zero, 0.2);
        }
        const double Film = 3;      // cm³ that stays on the walls of the beaker

        // ---- filling up
        void Shake()
        {
            if (view.Index != 0) view.Set(0);
            Carry(0.5, wash, WashRest, V3.Zero, 0.4);
            if (funnelIn) { funnelIn = false; Carry(0.5, funnel, FunnelAside, Upside, 0.6); }
            Then(() => flask["Stopper"].Move = V3.Zero);
            Then(3, k => { double a = 115 * Math.Sin(k * Math.PI * 3); a = a < 0 ? 0 : a; flask.Turn = new V3(0, 0, a); flask.At = new V3(1.8, 0.75 * Math.Min(1, Math.Min(k, 1 - k) * 8), 0) + new V3(0, 0.6, 0) - new V3(0, 0.6, 0).Turned(flask.Turn); });
            Then(() =>
            {
                real = held / M / (inFlask / 1000); stage = Stage.Mixed;
                Message = $"The solution is ready. A titration shows that its real concentration is {Num(real, 4)} mol·dm⁻³. Record it.";
            });
        }

        static double Size(double grams) => Math.Pow(Math.Max(grams, 0) / 5, 1.0 / 3);

        protected override void Tick(double dt)
        {
            stream.Visible = false;
            StepMoves(dt);
            if (stage != Stage.Mixed && !(Busy && stage == Stage.Fill && flask["Stopper"].Move.Y == 0)) flask["Stopper"].Move = new V3(0.62, -flask.Model.Anchors["Mouth"].Y + 0.07, -0.5);

            double squeezed = stage == Stage.Fill && !Busy ? squeeze.Value : 0;
            if (squeezed > 0)
            {
                if (funnelIn && inFlask > 236) { funnelIn = false; Carry(0.5, funnel, FunnelAside, Upside, 0.6); }
                var over = FunnelIn + new V3(0.56, (funnelIn ? 0.5 : 0.12) - 1.34, 0);
                if ((wash.At - over).Length > 0.02) wash.At = V3.Lerp(wash.At, over, 1 - Math.Exp(-9 * dt));
                else
                {
                    if (squeezed <= 2) { dropTimer += dt * squeezed * 1.6; while (dropTimer >= 1) { dropTimer--; inFlask += 0.05; } }
                    else inFlask += 0.35 * (squeezed - 2) * (squeezed - 2) * dt;
                    var tip = wash.Anchor("Tip");
                    if (squeezed > 2 || dropTimer > 0.6) Pour(stream, squeezed > 2 ? tip : tip - V3.Up * (dropTimer - 0.6), squeezed > 2 ? new V3(tip.X, flask.Surface.Y, 0) : tip - V3.Up * (dropTimer - 0.55), squeezed > 2 ? 0.008 + squeezed * 0.0012 : 0.016, "CFE4F3");
                }
                if (inFlask >= Brim) { inFlask = Brim; squeeze.Set(0); Message = "The flask is full to the top. That is too much water."; }
            }

            pile.Visible = onBoat > 0.004; pile.At = boat.Anchor("Middle"); pile.Turn = boat.Turn;
            double s = Size(onBoat); pile["Crystals"].Scale = new V3(s, s, s);
            heap.At = beaker.Place(new V3(0, 0.04, 0));
            if (stage == Stage.Dissolve && !Busy) { s = Size(inBeaker); heap["Crystals"].Scale = new V3(1.2 * s, s, 1.2 * s); }
            beaker.Liquid.Volume = Math.Min(water, beaker.Model.Capacity); beaker.Liquid.Colour = "CBE2F1";
            flask.Liquid.Volume = inFlask;
            bool close = view.Index == 1;
            flask.Liquid.Colour = close ? "9CC9E8" : "CBE2F1"; card.Visible = close; card.At = flask.Place(new V3(0, flask.Model.Anchors["Mark"].Y, 0.14));
            double top = flask.Model.LevelFor(inFlask);
            SetMeniscus(meniscus, top, top > 0.93 && stage != Stage.Mixed);
            funnel.At = funnelIn ? FunnelIn : funnel.At;
            display.Text = stage == Stage.Weigh ? Shown() : "";
        }

        protected override Cell[] Measure()
        {
            if (stage != Stage.Mixed) { Message = "First finish the solution: fill to the mark, put in the stopper and mix."; return null; }
            if (recorded) { Message = "You have already recorded this solution. Start again to make another."; return null; }
            recorded = true;
            double off = inFlask - 250;
            Message = Math.Abs(real - wanted) < 0.015 * wanted ? "Your solution is very close to the concentration you wanted." : "The real concentration is not the one you wanted. Which step caused it? Try again.";
            return new Cell[] { displayed, (double)rinses, Math.Abs(off) < 0.25 ? "To the mark" : off > 0 ? "Above the mark" : "Below the mark", Math.Round(real, 4) };
        }

        double Weighed => Table.Rows.Count > 0 ? Table.Rows[Table.Rows.Count - 1][0].Number : Math.Round(wanted * Flask * M, 2);

        void Ask()
        {
            Questions.Add(new Question
            {
                Concept = "Standard solution", Marks = 1, Ask = "What is a standard solution?",
                Options = new[] { "A solution whose concentration is known exactly", "A solution with a concentration of 1 mol·dm⁻³", "A solution that can't dissolve any more solid" },
                Right = 0, Why = "The exact concentration matters, not its size. It can then be used to find other concentrations.",
                Slips = { new Slip { Option = 1, Code = "standard-means-one", Help = "Any concentration can be standard." }, new Slip { Option = 2, Code = "standard-saturated", Help = "That is a saturated solution." } }
            });
            Questions.Add(new Question
            {
                Concept = "Molar mass of a hydrate", Marks = 2, Unit = "g·mol⁻¹", Within = 0, WithinAmount = 0.5, Ask = "Calculate the molar mass of the crystals, (COOH)₂·2H₂O.",
                Answer = () => M,
                Slips =
                {
                    new Slip { Code = "forgot-crystal-water", Value = () => Dry, Help = "The crystals also contain water. Look at the whole formula." },
                    new Slip { Code = "one-water-only", Value = () => 108, Help = "How many water molecules are in the formula?" }
                },
                Working = () => new[] { "(COOH)₂: 2(12 + 16 + 16 + 1) = 90", "2H₂O: 2(18) = 36", "M = 90 + 36 = 126 g·mol⁻¹" }
            });
            Questions.Add(new Question
            {
                Concept = "Mass for a solution", Marks = 3, Unit = "g", Within = 0.01, Ask = $"Another class needs 500 cm³ of a {Num(nextWanted)} mol·dm⁻³ solution. What mass of the same crystals must they weigh?",
                Answer = () => nextWanted * 0.5 * M,
                Slips =
                {
                    new Slip { Code = "forgot-crystal-water", Value = () => nextWanted * 0.5 * Dry, Help = "You left out the water in the crystals." },
                    new Slip { Code = "cm3-not-dm3", Value = () => nextWanted * 500 * M, Help = "Change 500 cm³ to dm³ first." },
                    new Slip { Code = "no-volume", Value = () => nextWanted * M, Help = "That is the mass for 1 dm³. They need less." }
                },
                Working = () => new[] { "m = cVM", $"= ({Num(nextWanted)})(0,5)(126)", $"= {Num(nextWanted * 0.5 * M)} g" }
            });
            Questions.Add(new Question
            {
                Concept = "Concentration from the mass", Marks = 3, Unit = "mol·dm⁻³", Within = 0.012,
                Ask = "Use the mass in the last row of your table. Calculate the concentration if all of it had reached the flask and the volume was exactly 250 cm³.",
                Answer = () => Weighed / M / Flask,
                Slips =
                {
                    new Slip { Code = "forgot-crystal-water", Value = () => Weighed / Dry / Flask, Help = "Use the molar mass of the crystals with their water." },
                    new Slip { Code = "moles-not-c", Value = () => Weighed / M, Help = "That is the number of moles. Divide it by the volume in dm³." }
                },
                Working = () => new[] { $"n = m / M = {Num(Weighed)} ÷ 126 = {Num(Weighed / M, 4)} mol", $"c = n / V = {Num(Weighed / M, 4)} ÷ 0,25", $"= {Num(Weighed / M / Flask, 3)} mol·dm⁻³" }
            });
            Questions.Add(new Question
            {
                Concept = "Rinsing", Marks = 2, Ask = "A learner does not rinse the beaker. How does this change the solution in the flask?",
                Options = new[] { "Its concentration is too low, because some acid stays in the beaker", "Its concentration is too high, because less water is used", "Its concentration is correct, because the flask is still filled to the mark" },
                Right = 0, Why = "Fewer moles of acid reach the flask, but the volume is still 250 cm³. So c = n / V is smaller.",
                Slips = { new Slip { Option = 1, Code = "rinse-direction", Help = "The flask is still filled to the mark. What has changed: n or V?" }, new Slip { Option = 2, Code = "rinse-ignored", Help = "The volume is right. Is the number of moles right?" } }
            });
            Questions.Add(new Question
            {
                Concept = "Overfilling", Marks = 2, Ask = "The water goes above the mark. What must the learner do?",
                Options = new[] { "Throw the solution away and start again", "Take some solution out with a dropper until it is at the mark", "Add a few more crystals" },
                Right = 0, Why = "The solution is already too dilute. Taking some out also takes acid out, so the concentration stays too low.",
                Slips = { new Slip { Option = 1, Code = "overfill-remove", Help = "What else leaves the flask with the water?" }, new Slip { Option = 2, Code = "overfill-add", Help = "Then neither the mass nor the volume is known exactly." } }
            });
        }
    }
}
