using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, the atmosphere: the greenhouse effect and global warming. All nine Term 3 and 4 papers ask it, and a third of its marks are
    /// explanations (see docs/natural-sciences-grade-9-plan.md). The learner changes the amount of carbon dioxide, records the mean
    /// temperature and then tells the story link by link. Only 24 % of South African Grade 9 learners could name a sign of warming.
    /// </summary>
    public class Ns9Greenhouse : Experiment, IGrade9
    {
        public static readonly string[] Levels = { "No greenhouse gases", "The year 1750", "Today", "Twice as much as 1750" }; public static readonly double[] Ppm = { 0, 280, 425, 560 }, Warm = { -18, 13.8, 15.1, 16.8 };
        LabChoice level, mode; Ns9Steps steps; Prop house; Shape sun, halo, gas, oxygen, ice, sea, tube, red; Sign heat; double temperature = 13.8, t; int solved; readonly List<Ray> rays = new List<Ray>(); double due;
        class Ray { public V3 At, Go; public bool Hot; public int Bounced; }

        public override string Id => "ns9-greenhouse";
        public override string Title => "The greenhouse effect: too little, enough, too much";
        public override string Topic => "Atmosphere";
        public override string Subject => "Earth";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Find out what carbon dioxide does to the temperature of the Earth, and explain how, one link at a time.";
        public override string[] Method => new[] { "Choose how much carbon dioxide is in the air. Wait until the temperature is steady, and record it.", "Record at least three amounts. Watch the red heat rays.", "Choose Explain it, and build the explanation link by link.", "Say what people can do, and why it helps." };
        public override (string, string)[] Variables => new[] { ("Independent", "The amount of carbon dioxide in the air"), ("Dependent", "The mean temperature of the Earth"), ("Controlled", "The energy that comes from the Sun") };
        public override string Model => "Yellow is sunlight and red is heat from the ground. The temperatures are means for the whole Earth, as climate scientists estimate them. Here the temperature settles in seconds; the real Earth takes many years. Water vapour and methane are greenhouse gases too.";
        public override string[] DataSheet => new[] { "ppm means parts per million: 425 ppm is 425 of every million particles of air", "Greenhouse gases: carbon dioxide, methane, water vapour" };
        public Ns9Steps Steps => steps; public double Temperature => temperature;

        protected override void Build()
        {
            Scene.Room = "GridLand"; house = Scene.Add("GridHouse", -2.3, 0, 0.5); house.Scale = 1.1; sun = Scene.Shape("FDE047", 1, true).Ball(0.75, 24); sun.At = new V3(-4.6, 6.3, 2); halo = Scene.Shape("FEF08A", 0.35, true).Ball(1.05, 24); halo.At = sun.At;
            gas = Scene.Shape("475569"); oxygen = Scene.Shape("DC2626"); ice = Scene.Shape("F8FAFC"); ice.Spin(new[] { (1.25, 0.0), (1.05, 0.5), (0.6, 0.95), (0.25, 1.25), (0.0, 1.35) }, 9); ice.At = new V3(3.2, 0, 1.2); sea = Scene.Shape("60A5FA", 0.9).Boxes(new[] { Ns9Draw.Box(3.2, 0.02, 0.9, 3.6, 0.08, 2.6) });
            tube = Scene.Shape("E2E8F0", 1, true).Boxes(new[] { Ns9Draw.Box(0, 1.5, -0.6, 0.34, 3.0, 0.1) }); red = Scene.Shape("DC2626", 1, true); var bulb = Scene.Shape("DC2626", 1, true).Ball(0.3, 18); bulb.At = new V3(0, 0.1, -0.65); heat = Scene.Label("", 0, 3.35, -0.7, 0.3);
            mode = Choice("mode", "What to do", new[] { "Experiment", "Explain it" }, () => { if (mode.Index == 1) Open(); else Message = "Choose an amount, wait, and record the temperature."; }); level = Choice("level", "Carbon dioxide in the air", Levels, () => { Message = "Wait until the temperature is steady. Then record it."; }); level.Index = 1; level.Visible = () => mode.Index == 0;
            steps = new Ns9Steps(this, Random, "The next link") { Open = () => mode.Index == 1, End = () => { solved++; return "That is the whole explanation. " + steps.Went; } };
            Button("again", "Start again", Open).Visible = () => mode.Index == 1 && steps.Finished;
            Read("Carbon dioxide", () => Num(Ppm[level.Index]) + " ppm"); Read("Mean temperature", () => Fix(temperature) + " °C"); Table.Columns = new[] { new Column("When"), new Column("Carbon dioxide", "ppm", 0), new Column("Mean temperature", "°C", 1) }; Table.Needed = 3; Table.MaxRows = 8;
            Message = "Record the temperature for 1750. Then change the amount of carbon dioxide."; Ask();
        }
        static string Fix(double v) { string s = Num(v, 1); return s.Contains(",") ? s : s + ",0"; }

        void Open()
        {
            level.Index = 1; var more = Ns9Steps.Move("People burn coal, petrol and wood, and cut down forests. What does this do to the air?", "burning gives off carbon dioxide, and fewer trees take it in, so there is more of it in the air", "It adds more carbon dioxide", ("It uses up all the oxygen", "There is still more than enough oxygen. Which gas is added?"), ("It makes a hole in the ozone layer", "Other gases, called CFCs, did that. This is a different problem.")); more.Then = () => level.Index = 3;
            steps.Begin(new[]
            {
                Ns9Steps.Move("Sunlight reaches the Earth. What does most of it do?", "sunlight passes through the air and warms the ground and the sea", "It passes through the air and warms the ground", ("It is stopped by the carbon dioxide", "Carbon dioxide lets visible light through. Look at the yellow rays."), ("It turns into air", "Light is energy. It can't become air.")),
                Ns9Steps.Move("The warm ground gives energy back. In which form?", "the ground gives off heat: infrared rays, which we can't see", "As heat (infrared rays)", ("As visible light", "Then the ground would glow at night."), ("As sound", "Put your hand close to a warm wall. What do you feel?")),
                Ns9Steps.Move("What do the greenhouse gases do with this heat?", "greenhouse gases take in some of the heat and send part of it back down", "They take in some of it and send part of it back down", ("They let all of it out into space", "Then the Earth would be at −18 °C. Try it in the experiment."), ("They turn it into rain", "Look at the red rays. Some of them turn round.")),
                Ns9Steps.Move("Is the greenhouse effect good or bad?", "the natural greenhouse effect keeps the Earth warm enough for life", "Good, as long as it stays as it was: without it the Earth would be frozen", ("Always bad", "Without any greenhouse gases the mean temperature would be −18 °C."), ("It makes no difference", "Compare your readings for no gases and for 1750.")),
                more,
                Ns9Steps.Move("What happens when there is more carbon dioxide?", "more heat is sent back, so the mean temperature rises. That is global warming", "More heat is sent back, and the Earth gets warmer", ("The Sun gets hotter", "The Sun does the same as before. What changes is how much heat gets out."), ("The Earth gets colder", "Look at the thermometer.")),
                Ns9Steps.Move("Name a sign that the Earth is getting warmer.", "the ice at the poles and on mountains melts, and the level of the sea rises", "Ice melts, and the sea level rises", ("The Moon looks larger", "The Moon is not part of the Earth's climate."), ("There are more earthquakes every year", "Earthquakes come from the movement of plates, not from warm air.")),
                Ns9Steps.Move("What can people do to slow it down?", "using less coal and petrol and planting trees both mean less carbon dioxide in the air", "Burn less coal and petrol, and plant trees", ("Use fewer spray cans, to close the hole in the ozone layer", "That helps the ozone layer. It hardly changes the carbon dioxide."), ("Switch on more fans", "Fans use electricity, and most of ours comes from coal."))
            });
        }

        protected override Cell[] Measure()
        {
            if (mode.Index == 1) { Message = "Choose Experiment to record."; return null; } if (Math.Abs(temperature - Warm[level.Index]) > 0.06) { Message = "The temperature is still changing. Wait until it is steady."; return null; }
            Message = "Recorded. Now try another amount."; return new Cell[] { Levels[level.Index], Ppm[level.Index], Warm[level.Index] };
        }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(-0.2, phone ? 3.75 : 3.5, 0, phone ? 15.5 : 15, 0, 4); t += dt; double to = Warm[level.Index]; temperature = Ease(temperature, to, 1.4, dt); if (Math.Abs(temperature - to) < 0.05) temperature = to;
            int n = new[] { 0, 12, 18, 24 }[level.Index]; if (made != n) { made = n; var c = new List<(V3, V3)>(); var o = new List<(V3, V3)>(); var rnd = new Random(9); for (int i = 0; i < n; i++) { double x = -5.2 + 10.6 * ((i * 0.618) % 1), y = 4.0 + 0.9 * rnd.NextDouble(), z = rnd.NextDouble() - 0.4; c.Add(Ns9Draw.Box(x, y, z, 0.17, 0.17, 0.17)); o.Add(Ns9Draw.Box(x - 0.17, y, z, 0.17, 0.15, 0.15)); o.Add(Ns9Draw.Box(x + 0.17, y, z, 0.17, 0.15, 0.15)); } gas.Boxes(c); oxygen.Boxes(o); } gas.Visible = oxygen.Visible = n > 0;
            double high = 0.25 + 2.6 * (temperature + 20) / 42; red.Boxes(new[] { Ns9Draw.Box(0, high / 2, -0.68, 0.16, high, 0.04) }); heat.Text = Fix(temperature) + " °C"; double melt = Math.Max(0, Math.Min(1, (temperature + 18) / 36)); ice.Scale = new V3(1.25 - 0.65 * melt - (temperature > 14.5 ? 0.12 * (temperature - 14.5) : 0), 1.3 - 0.7 * melt - (temperature > 14.5 ? 0.14 * (temperature - 14.5) : 0), 1); sea.At = new V3(0, 0.05 * melt + (temperature > 14.5 ? 0.03 * (temperature - 14.5) : 0), 0);
            // rays: light comes down, heat goes up, and the gases send some of it back
            due += dt * 7; var random = Random; while (due > 1) { due--; double x = -4.3 + 9 * random.NextDouble(); rays.Add(new Ray { At = new V3(x - 1.6, 6.4, -0.9), Go = new V3(0.55, -2.2, 0) }); }
            double back = new[] { 0, 0.5, 0.62, 0.74 }[level.Index]; for (int i = rays.Count - 1; i >= 0; i--) { var r = rays[i]; double y = r.At.Y; r.At += r.Go * dt; if (!r.Hot && r.At.Y < 0.2) { r.Hot = true; r.Go = new V3((random.NextDouble() - 0.5) * 0.5, 1.5, 0); } else if (r.Hot && r.Go.Y > 0 && y < 4.4 && r.At.Y >= 4.4 && random.NextDouble() < back && r.Bounced < 3) { r.Go = new V3((random.NextDouble() - 0.5) * 0.7, -1.5, 0); r.Bounced++; } else if (r.Hot && r.Go.Y < 0 && r.At.Y < 0.2) r.Go = new V3((random.NextDouble() - 0.5) * 0.5, 1.5, 0); if (r.At.Y > 6.9 || Math.Abs(r.At.X) > 7) rays.RemoveAt(i); }
            Scene.Dots.Clear(); foreach (var r in rays) for (int k = 0; k < 3; k++) Scene.Dots.Add(new Dot { At = r.At - r.Go.Unit * (0.13 * k), Size = 0.065 - 0.012 * k, Alpha = 1 - 0.28 * k, Colour = r.Hot ? "EF4444" : "FACC15", Bright = true });
        }
        int made = -1;

        void Ask()
        {
            Questions.Add(Ns9Ask.Order("How the greenhouse effect works", 4, "Put the links of the greenhouse effect in the right order.", "Light in, ground warm, heat out, part of it sent back.", new[] { "Sunlight passes through the atmosphere.", "The ground takes in the light and becomes warm.", "The ground gives off heat.", "Greenhouse gases take in the heat and send part of it back to the ground." }, "The ozone layer lets in cold air."));
            Questions.Add(Ns9Ask.Pick("Writing a conclusion", 2, "Look at your table. Which conclusion fits it?", "Name both variables and say how one changes with the other.", "The more carbon dioxide there is in the air, the higher the mean temperature", ("The more carbon dioxide there is in the air, the lower the mean temperature", "inverse", "Compare the first and the last row of your table."), ("The temperature rose", "one-variable", "Name both variables: what was changed, and what was measured."), ("Carbon dioxide is a gas", "not-conclusion", "That is true, but it says nothing about your results.")));
            Questions.Add(Ns9Ask.Pick("No greenhouse gases", 2, "What would happen if there were no greenhouse gases at all? Give the reason too.", "All the heat would escape, so the mean temperature would be about −18 °C.", "The Earth would be frozen, because all the heat would escape into space", ("The Earth would be perfect, because nothing would warm it", "perfect", "Try it in the experiment. What is the temperature?"), ("Nothing would change, because the Sun still shines", "nothing", "The sunlight is the same. What happens to the heat?"), ("The Earth would be hotter, because more sunlight gets in", "hotter", "Carbon dioxide doesn't stop sunlight.")));
            Questions.Add(Ns9Ask.Many("Signs of global warming", 3, "Choose every sign that the Earth is getting warmer.", "Ice melts, the sea rises, and there are more extreme droughts, floods and heatwaves.", new[] { "Glaciers and the ice at the poles become smaller", "The level of the sea rises", "Heatwaves and droughts happen more often" }, ("Days become longer every year", "days", "The length of a day comes from the turning of the Earth."), ("The hole in the ozone layer makes the wind blow", "ozone", "The ozone layer is another problem.")));
        }
    }
}
