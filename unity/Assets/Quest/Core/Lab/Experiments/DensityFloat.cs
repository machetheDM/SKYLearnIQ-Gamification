using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;
using static Quest.Lab.Grade8Ink;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 8, density: measure the mass and the volume, calculate the density, and say whether it floats. Density, expansion and pressure are
    /// about 20 % of the marks of the June papers of 2023 to 2025 (see docs/natural-sciences-grade-8-plan.md).
    /// </summary>
    public class DensityFloat : Experiment, IGrade8
    {
        /// <summary>Density is in grams per cubic centimetre, rounded to one decimal place as in Grade 8 books.</summary>
        public static readonly (string name, double density, string colour)[] Objects = { ("Wood", 0.6, "B45309"), ("Ice", 0.9, "7DD3FC"), ("Plastic", 1.4, "A855F7"), ("Glass", 2.5, "2DD4BF"), ("Aluminium", 2.7, "94A3B8"), ("Iron", 7.9, "475569") };
        public static readonly (string name, double density, string colour)[] Liquids = { ("Water", 1.0, "60A5FA"), ("Salt water", 1.2, "38BDF8"), ("Paraffin", 0.8, "FCD34D") };
        public static readonly string[] Kinds = { "Measure", "Calculate and explain" };
        const double Before = 50, Floor = -2.9, PerMl = 0.045;

        AtpForcesBoard board; LabChoice kind, thing, liquid; LabSlider size; Grade8Trail trail; readonly Shape[] block = new Shape[3]; Shape water, tank; Sign title, scale, level, tankName, fact; double deep; bool dropped;
        int It => thing.Index; int In => kind.Index == 0 ? liquid.Index : 0; bool Measuring => kind.Index == 0; public double Volume => size.Value; public double Mass => Math.Round(Objects[It].density * Volume, 1); public bool Floats => Objects[It].density < Liquids[In].density;
        public Grade8Trail Trail => trail;

        public override string Id => "density-float";
        public override string Title => "Density: will it float or sink?";
        public override string Topic => "Particle model of matter";
        public override string Subject => "Physics";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Measure the mass and the volume of an object, calculate its density, and use it to predict whether the object floats.";
        public override string[] Method => new[]
        {
            "Read the mass of the object on the scale.", "Read the level of the water in the measuring cylinder. Then drop the object in and read it again.", "The difference between the two levels is the volume of the object.",
            "Density is mass divided by volume. Compare it with the density of the liquid in the tank.", "Record. Then change the size only, and look at the density."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The material of the object"), ("Dependent", "The density, and whether it floats"), ("Controlled", "The liquid and the size of the object") };
        public override string[] Safety => new[] { "Wipe up spilled water, so that nobody slips.", "Paraffin burns. Keep it away from flames, and never drink it." };
        public override string[] DataSheet => new[] { "density = mass ÷ volume", "1 mL = 1 cm³", "Density of water: 1 g/cm³", "Salt water: 1,2 g/cm³", "Paraffin: 0,8 g/cm³" };
        public override string Model => "A light object that floats is pushed under with a thin needle in the cylinder, so that its whole volume is measured. Real kinds of wood, plastic and glass differ: these are common values.";

        protected override void Build()
        {
            Scene.Room = ""; board = new AtpForcesBoard(Scene, new V3(0, 2.9, 0), 13.4, 7.6, 0.07); var pen = new Grade8Ink(Scene, board);
            title = board.Words("", 0, 3.3, 0.36); var ink = pen.New("334155", 0.04); var l = new List<(V3, V3)>();
            l.AddRange(Box(-6.1, -2.9, -3.9, -2.2)); l.AddRange(Box(-5.9, -2.2, -4.1, -2.05));                                       // the scale
            l.Add(Seg(-2.5, 2.3, -2.5, Floor)); l.Add(Seg(-2.5, Floor, -1.3, Floor)); l.Add(Seg(-1.3, Floor, -1.3, 2.3));            // the cylinder
            for (int ml = 0; ml <= 110; ml += 10) l.Add(Seg(-2.5, Floor + ml * PerMl, -2.5 + (ml % 50 == 0 ? 0.42 : 0.24), Floor + ml * PerMl));
            l.Add(Seg(0.6, 1.1, 0.6, Floor)); l.Add(Seg(0.6, Floor, 6.2, Floor)); l.Add(Seg(6.2, Floor, 6.2, 1.1)); Draw(ink, l, 0.07);
            foreach (int ml in new[] { 0, 50, 100 }) board.Words(ml.ToString(), -2.9, Floor + ml * PerMl, 0.27, "475569"); board.Words("mL", -2.9, 2.2, 0.27, "475569");
            scale = board.Words("", -5, -2.55, 0.34, "15803D"); level = board.Words("", -1.9, 2.65, 0.28, "1D4ED8"); tankName = board.Words("", 3.4, 1.5, 0.3, "475569"); fact = board.Words("", 3.4, 2.3, 0.44, "1D4ED8");
            water = pen.New("60A5FA", 0.02); tank = pen.New("60A5FA", 0.02); for (int i = 0; i < 3; i++) block[i] = pen.New("B45309", 0.03);
            kind = Choice("kind", "What to do", Kinds, () => { if (Measuring) Lift(); else New(); });
            thing = Choice("thing", "Object", Objects.Select(o => o.name).ToArray(), Lift); size = Slider("size", "Volume of the block", 20, 50, 10, 20, "cm³", Lift); liquid = Choice("liquid", "Liquid in the tank", Liquids.Select(x => $"{x.name}, {Num(x.density, 1)} g/cm³").ToArray(), Lift);
            foreach (LabControl c in new LabControl[] { thing, size, liquid }) c.Visible = () => Measuring;
            Button("drop", "Drop it in", () => { dropped = true; Message = $"The water rose from 50 mL to {Num(Before + Volume, 0)} mL. {Objects[It].name} {(Floats ? "floats in" : "sinks in")} {Liquids[In].name.ToLowerInvariant()}."; }, true).Visible = () => Measuring && !dropped;
            Button("lift", "Take it out", Lift).Visible = () => Measuring && dropped;
            trail = new Grade8Trail(this, Random, () => !Measuring, "Next object", New) { Ending = () => "Look at the tank." };
            Read("Mass", () => Num(Mass, 0) + " g"); Read("Water level", () => Num(dropped ? Before + Volume : Before, 0) + " mL");
            Table.Columns = new[] { new Column("Object"), new Column("Mass", "g", 0), new Column("Volume", "cm³", 0), new Column("Density", "g/cm³", 1), new Column("Liquid"), new Column("In the tank") }; Table.Needed = 3; Table.MaxRows = 10; Lift(); Ask();
        }

        void Lift() { dropped = false; deep = 0; Message = $"The scale shows the mass. Will {Objects[It].name.ToLowerInvariant()} float in {Liquids[In].name.ToLowerInvariant()}? Predict, then drop it in."; }

        int lastOne = -1;
        public void New() { int k; do k = Random.Next(Objects.Length); while (k == lastOne); Make(lastOne = k, 10 * Random.Next(2, 6)); }
        public void Make(int which, int volume)
        {
            thing.Index = which; size.Value = volume; dropped = false; deep = 0; trail.Clear(); var o = Objects[which]; string who = o.name.ToLowerInvariant(), m = Num(Mass, 0), v = volume.ToString(), d = Num(o.density, 1), end = (50 + volume).ToString(); bool f = o.density < 1;
            trail.Add($"The water rises from 50 mL to {end} mL. What is the volume of the block?", $"{end} − 50 = {v}, so the volume is {v} cm³.", v + " cm³", (end + " cm³", "That is the level at the end. It was 50 mL before the block went in."), ("50 cm³" == v + " cm³" ? "150 cm³" : "50 cm³", "Take the first level away from the second level."));
            var wrong = new List<(string, string)>(); void Add(double x, int places, string help) { string t = Num(Math.Round(x, places), places); if (t != d && wrong.All(w => !w.Item1.StartsWith(t + " "))) wrong.Add((t + " g/cm³", help)); }
            Add(volume / Mass, 1, "Divide the mass by the volume, not the volume by the mass."); Add(Mass * volume, 0, "Density is mass divided by volume: how many grams there are in 1 cm³."); if (wrong.Count < 2) Add(Mass - volume, 0, "Divide. Don't subtract.");
            trail.Add($"The mass is {m} g. What is the density?", $"{m} ÷ {v} = {d}, so the density is {d} g/cm³.", d + " g/cm³", wrong.ToArray());
            trail.AddOrder("The density of water is 1 g/cm³. What will the block do?", $"{d} is {(f ? "less" : "more")} than 1, so it {(f ? "floats" : "sinks")}.", new[] { "Float", "Sink" }, f ? 0 : 1, $"Compare {d} with 1. An object floats if its density is less than that of the liquid.").Then = () => dropped = true;
            trail.Add("Why?", $"its density is {(f ? "less" : "more")} than the density of water.", $"Its density is {(f ? "less" : "more")} than that of water", ($"It is {(f ? "light" : "heavy")}", "A huge log floats and a small nail sinks. The mass alone does not decide."), ($"It is {(f ? "large" : "small")}", "The size alone does not decide. Compare the densities."));
            trail.AddOrder("The block is cut in half. What happens to its density?", "half the mass in half the volume: the density stays the same.", new[] { "It halves", "It stays the same", "It doubles" }, 1, "Both the mass and the volume are halved. Divide them again.");
            trail.Start($"A block of {who}.");
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, 2.9, 0, phone ? 22 : 18.5, 0, 3); deep = Ease(deep, dropped ? 1 : 0, 3, dt); if (dropped && deep > 0.99) deep = 1; var o = Objects[It]; var q = Liquids[In];
            double side = 0.2 * Math.Sqrt(Volume), y0 = -2.03 + side / 2, top = Floor + PerMl * (Before + Volume * deep), surface = 0.2; title.Text = $"{o.name}, {Num(Volume, 0)} cm³"; if (!Measuring) title.Text = o.name;
            void Square(Shape s, double x, double y, double w, double h) { s.Colour = o.colour; s.Fill(new[] { new V3(x - w / 2, y - h / 2, 0), new V3(x - w / 2, y + h / 2, 0), new V3(x + w / 2, y + h / 2, 0), new V3(x + w / 2, y - h / 2, 0) }, new V3(0, 0, -1)); }
            void Pool(Shape s, string colour, double x0, double x1, double y1) { s.Colour = colour; s.Fill(new[] { new V3(x0, Floor + 0.03, 0), new V3(x0, y1, 0), new V3(x1, y1, 0), new V3(x1, Floor + 0.03, 0) }, new V3(0, 0, -1)); }
            scale.Text = Num(Mass, 0) + " g"; Square(block[0], -5, y0, side, side); Pool(water, "93C5FD", -2.47, -1.33, top);
            double w = Math.Min(0.9, side), h = Volume * PerMl * 1.14 / w; h = Math.Min(h, side * side / w); double rest = Floor + 0.05 + h / 2; if (o.density < 1) rest = Floor + PerMl * (Before + Volume) - h / 2 - 0.12; Square(block[1], -1.9, 1.6 + (rest - 1.6) * deep, w, h); block[1].Visible = deep > 0.02;
            Pool(tank, q.colour, 0.63, 6.17, surface); double stand = Floats ? surface + side * (0.5 - o.density / q.density) : Floor + 0.05 + side / 2; Square(block[2], 3.4, 1.0 + (stand - 1.0) * deep, side, side); block[2].Visible = deep > 0.02;
            level.Text = Num(Before + Volume * (dropped ? 1 : 0), 0) + " mL"; tankName.Text = $"{q.name}: {Num(q.density, 1)} g/cm³"; bool tell = deep > 0.9; fact.Text = tell ? (Floats ? "It floats" : "It sinks") : ""; fact.Visible = tell; fact.Colour = Floats ? "15803D" : "B45309"; tankName.Visible = !tell || true;
        }

        protected override Cell[] Measure()
        {
            if (!Measuring) { Message = "Choose Measure to record."; return null; }
            if (!dropped) { Message = "Drop the block in first, and read the new level."; return null; }
            if (Table.Rows.Any(r => r[0].Text == Objects[It].name && r[2].Number == Volume && r[4].Text == Liquids[In].name)) { Message = "You already have this row. Change the object, its size or the liquid."; return null; }
            deep = 1; Message = $"{Num(Mass, 0)} ÷ {Num(Volume, 0)} = {Num(Mass / Volume, 1)}. Recorded."; return new Cell[] { Objects[It].name, Mass, Volume, Mass / Volume, Liquids[In].name, Floats ? "Floats" : "Sinks" };
        }

        void Ask()
        {
            int v = 10 * Random.Next(3, 7), rho = Random.Next(2, 6), m = v * rho;
            Questions.Add(new Question { Concept = "Calculate density", Marks = 3, Unit = "g/cm³", Ask = $"A stone has a mass of {m} g. It raises the water level from 50 mL to {50 + v} mL. Calculate its density.", Answer = () => rho, Why = "Take the two levels away from each other first. Then divide the mass by the volume.", Working = () => new[] { $"Volume = {50 + v} − 50 = {v} cm³", "density = mass ÷ volume", $"density = {m} ÷ {v} = {rho} g/cm³" },
                Slips = { new Slip { Code = "level-for-volume", Help = "The volume is the difference between the two levels.", Value = () => (double)m / (50 + v) }, new Slip { Code = "inverted", Help = "Divide the mass by the volume.", Value = () => (double)v / m } } });
            Questions.Add(new Question
            {
                Concept = "Ice floats", Marks = 2, Ask = "Why does ice float on water?", Options = new[] { "Its particles are further apart than in water, so it is less dense", "Its particles are lighter than the particles of water", "Ice has no mass", "Solids always float on their own liquid" }, Why = "Ice and water have the same particles. In ice they stand a little further apart, so 1 cm³ has less mass.",
                Slips = { new Slip { Option = 1, Code = "particles-differ", Help = "Ice melts into water. Did the particles change?" }, new Slip { Option = 3, Code = "solids-float", Help = "Most solids sink in their own liquid. Solid candle wax sinks in melted wax. Water is the exception." } }
            });
            Questions.Add(new Question
            {
                Concept = "Three states", Marks = 2, Ask = "Why does a gas have a much lower density than a solid?", Options = new[] { "Its particles are far apart, so there are few of them in each cm³", "Its particles are much smaller", "Its particles have no mass", "It moves faster" }, Why = "Fewer particles in the same volume means less mass in that volume.",
                Slips = { new Slip { Option = 1, Code = "particle-size", Help = "The particles don't change when a liquid boils." }, new Slip { Option = 2, Code = "gas-no-mass", Help = "A full gas cylinder is heavier than an empty one." } }
            });
            Questions.Add(new Question
            {
                Concept = "Which one decides", Marks = 2, Ask = "What decides whether an object floats?", Options = new[] { "Its density compared with the density of the liquid", "Its mass only", "Its volume only", "How deep the water is" }, Why = "Look at your rows: a larger block of the same material does the same.",
                Slips = { new Slip { Option = 1, Code = "mass-decides", Help = "Compare a large block of wood with a small block of glass." } }
            });
        }
    }
}
