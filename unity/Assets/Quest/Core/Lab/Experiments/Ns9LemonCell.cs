using System;
using System.Collections.Generic;
using System.Linq;
using static Quest.Text;

namespace Quest.Lab
{
    /// <summary>
    /// Grade 9, electric cells as energy systems: the lemon cell, which the papers use again and again (5.5 %, see
    /// docs/natural-sciences-grade-9-plan.md). The learner changes the two electrodes and the number of lemons, reads the voltmeter and
    /// finds what it takes to light an LED.
    /// </summary>
    public class Ns9LemonCell : ElectricityBase, IGrade9
    {
        public static readonly string[] Pairs = { "Zinc and copper", "Zinc and iron", "Copper and copper" };
        public static readonly double[] Each = { 0.9, 0.3, 0 };      // V, as learners measure it with a real lemon
        public const double Lights = 1.7;
        static readonly string[] LeftColour = { "9AA5B1", "9AA5B1", "C2703D" }, RightColour = { "C2703D", "5B6470", "C2703D" };
        static readonly string[] LeftName = { "Zn", "Zn", "Cu" }, RightName = { "Cu", "Fe", "Cu" };

        LabChoice pair; LabSlider count; readonly Prop[] lemons = new Prop[4]; readonly Shape[] lefts = new Shape[4], rights = new Shape[4], links = new Shape[3]; readonly Sign[] leftNames = new Sign[4], rightNames = new Sign[4];
        Dial meter; readonly Shape[] probes = new Shape[2], legs = new Shape[2]; Shape led, glow, foot; Sign ledName; Flow flow; double lit;

        public override string Id => "ns9-lemon-cell";
        public override string Title => "The lemon cell: light an LED";
        public override string Topic => "Electric cells as energy systems";
        public override string Subject => "Energy";
        public override Kind Kind => Kind.Informal;
        public override string Aim => "Make a cell from a lemon and two metals. Find out which metals work, and how many lemons light an LED.";
        public override string[] Method => new[]
        {
            "Start with one lemon, zinc and copper. Read the voltmeter and record it.",
            "Change only the metals. Record each pair.",
            "Go back to zinc and copper. Now change only the number of lemons, and record each time.",
            "Find the smallest number of lemons that lights the LED."
        };
        public override (string, string)[] Variables => new[] { ("Independent", "The two metals, or the number of lemons: change one at a time"), ("Dependent", "The potential difference, in volts"), ("Controlled", "The same kind of lemon, the same size of metal strips, and how deep they go in") };
        public override string[] Safety => new[] { "Don't eat the lemons afterwards: metal from the strips has dissolved in the juice.", "Take care with sharp strips of metal." };
        public override string Model => "Every lemon here gives the same reading. Real lemons differ a little, and the current is very small, so an LED glows only weakly and a torch bulb doesn't light at all.";
        public override string[] DataSheet => new[] { "Electrodes: two different metals", "Electrolyte: a liquid that conducts, such as lemon juice", "A red LED needs about 1,7 V" };

        public double Volts => Each[pair.Index] * count.Value; public bool Lit => Volts >= Lights;

        protected override void Build()
        {
            for (int i = 0; i < 4; i++)
            {
                lemons[i] = Scene.Add("AtpIonsLemons"); lemons[i]["Half"].Visible = false; lemons[i].Scale = 1.45; lefts[i] = Scene.Shape("9AA5B1").Boxes(new[] { Ns9Draw.Box(0, 0, 0, 0.16, 0.95, 0.05) }); rights[i] = Scene.Shape("C2703D").Boxes(new[] { Ns9Draw.Box(0, 0, 0, 0.16, 0.95, 0.05) });
                leftNames[i] = Scene.Label("", 0, 0, 0, 0.17); rightNames[i] = Scene.Label("", 0, 0, 0, 0.17); if (i < 3) links[i] = Scene.Shape(Green);
            }
            meter = Meter("V", -1.3, 1.9, () => Volts, 0.01); for (int i = 0; i < 2; i++) { probes[i] = Scene.Shape(Blue); legs[i] = Scene.Shape(i == 0 ? Red : Black); }
            foot = Scene.Shape("E5E7EB").Boxes(new[] { Ns9Draw.Box(0, 0.55, 0, 0.9, 1.1, 0.6) }); foot.At = new V3(1.9, 0, 1.5); led = Scene.Shape("7F1D1D", 0.9); led.Spin(new[] { (0.0, 0.0), (0.2, 0.0), (0.2, 0.28), (0.14, 0.42), (0.0, 0.48) }, 20); led.At = new V3(1.9, 1.4, 1.5); glow = Scene.Shape("FF5A4F", 0.3, true).Ball(0.55, 20); glow.At = new V3(1.9, 1.64, 1.5);
            var pins = Scene.Shape("94A3B8").Boxes(new[] { Ns9Draw.Box(1.8, 1.25, 1.5, 0.03, 0.3, 0.03), Ns9Draw.Box(2.0, 1.25, 1.5, 0.03, 0.3, 0.03) }); ledName = Scene.Label("LED", 1.9, 2.35, 1.5, 0.22);
            pair = Choice("pair", "The two metals", Pairs, Lay9); count = Slider("count", "Lemons in series", 1, 4, 1, 1, "", Lay9); count.Format = v => v == 1 ? "1 lemon" : Num(v) + " lemons";
            Read("Voltmeter", () => Fix(meter.Shown, 2) + " V"); Read("LED", () => Lit ? "on" : "off");
            Table.Columns = new[] { new Column("Metals"), new Column("Lemons", "", 0), new Column("Potential difference", "V"), new Column("LED") }; Table.Needed = 3; Table.MaxRows = 12;
            Message = "One lemon, zinc and copper. Read the voltmeter and record it."; Lay9(); Ask();
        }

        void Lay9()
        {
            int n = (int)count.Value, p = pair.Index; double gap = 1.6, x0 = -(n - 1) / 2.0 * gap; V3 Zn(int i) => new V3(x0 + gap * i - 0.33, 1.05, -0.75); V3 Cu(int i) => new V3(x0 + gap * i + 0.33, 1.05, -0.75);
            for (int i = 0; i < 4; i++)
            {
                bool on = i < n; lemons[i].Visible = lefts[i].Visible = rights[i].Visible = leftNames[i].Visible = rightNames[i].Visible = on; lemons[i].At = new V3(x0 + gap * i + 0.34, 0, -0.75);
                lefts[i].At = Zn(i) - new V3(0, 0.3, 0); rights[i].At = Cu(i) - new V3(0, 0.3, 0); lefts[i].Colour = LeftColour[p]; rights[i].Colour = RightColour[p]; leftNames[i].Text = LeftName[p]; rightNames[i].Text = RightName[p]; leftNames[i].At = Zn(i) + new V3(-0.02, 0.3, -0.1); rightNames[i].At = Cu(i) + new V3(0.02, 0.3, -0.1);
                if (i < 3) { links[i].Visible = i < n - 1; if (links[i].Visible) links[i].Cable(Cu(i), Zn(i + 1), 0.32, 0.03); }
            }
            V3 plus = Cu(n - 1), minus = Zn(0); var m = meter.Prop; probes[0].Cable(m.Anchor("Minus"), minus, 0.3, 0.026); probes[1].Cable(m.Anchor("Plus"), plus, 0.5, 0.026);
            // The LED: plus from the copper, and back to the zinc
            var outPath = Bend(new[] { plus, plus + new V3(0.25, 0.1, 0.3), new V3(Math.Max(plus.X + 0.3, 2.9), 0.05, 0.4), new V3(2.6, 0.05, 1.3), new V3(2.45, 1.1, 1.35), new V3(2.0, 1.15, 1.45) }, 0.2); var backPath = Bend(new[] { new V3(1.8, 1.15, 1.45), new V3(1.38, 1.1, 1.35), new V3(1.2, 0.05, 1.3), new V3(0.4, 0.05, 0.5), new V3(Math.Min(minus.X - 0.3, -0.8), 0.05, 0.3), minus + new V3(-0.25, 0.1, 0.2), minus }, 0.2);
            legs[0].Tube(outPath, 0.026); legs[1].Tube(backPath, 0.026); flow = new Flow().Set(outPath, new[] { new V3(2.0, 1.5, 1.5), new V3(1.8, 1.5, 1.5) }, backPath); ReadNow();
        }

        protected override Cell[] Measure() { Message = Lit ? "The LED is on. Recorded. Is this the smallest number of lemons that works?" : pair.Index == 2 ? "Recorded. Two strips of the same metal make no cell." : "Recorded. Change one thing and read it again."; return new Cell[] { pair.Picked, count.Value, meter.Shown, Lit ? "on" : "off" }; }

        protected override void Tick(double dt)
        {
            bool phone = Scene.ScreenWide > 0 && Scene.ScreenWide < 560; Scene.Look(0, phone ? 1.35 : 1.2, 0.2, phone ? 10.6 : 10.2, 0, 20); ReadMeters(dt);
            lit = Ease(lit, Lit ? Math.Min(1, 0.45 + (Volts - Lights) * 0.35) : 0, 6, dt); led.Colour = Mix("7F1D1D", "FF6B5E", lit); led.Bright = lit > 0.2; glow.Visible = lit > 0.05; glow.Alpha = Math.Round(0.4 * lit, 2); ledName.Text = Lit ? "LED: on" : "LED: off";
            Scene.Dots.Clear(); if (Lit) Move(flow, 0.5, dt, 0.35, 0.045);
        }

        void Ask()
        {
            Questions.Add(Ns9Ask.Table("Parts of a cell", 3, "Name each part of the lemon cell.", "Two different metals are the electrodes, and the juice between them is the electrolyte.", new[] { "In the lemon cell", "Name" }, new[] { "The zinc and the copper strips | [0]", "The lemon juice | [1]", "The instrument that measures the potential difference | [2]" },
                Ns9Ask.Gap("They are the two places where the current enters and leaves.", "electrodes", "electrolyte", "insulators"), Ns9Ask.Gap("It is the liquid that conducts.", "electrolyte", "electrodes", "insulator"), Ns9Ask.Gap("Potential difference is measured in volts.", "voltmeter", "ammeter", "thermometer")));
            Questions.Add(Ns9Ask.Pick("Energy in a cell", 1, "Which energy change takes place in a cell?", "The chemicals in the cell react, and their energy becomes electrical energy.", "Chemical energy to electrical energy", ("Electrical energy to chemical energy", "reversed", "That happens when a battery is being charged."), ("Heat energy to electrical energy", "heat", "The lemon is cold. Where does its energy come from?"), ("Light energy to electrical energy", "light", "That is a solar panel.")));
            int n = Random.Next(3, 7); double v = 0.8 + 0.1 * Random.Next(0, 3);
            Questions.Add(Ns9Ask.Number("Cells in series", 2, $"One fruit cell gives {Num(v)} V. What potential difference do {n} of these cells give when they are connected in series?", n * v, "V", new[] { "In series the potential differences add up.", $"{n} × {Num(v)} = {Num(n * v)} V" }, (v, "same", "That is true for cells in parallel. In series they add up."), (v / n, "divided", "Each cell adds its own potential difference.")));
            Questions.Add(Ns9Ask.Pick("Two strips of copper", 2, "Learners push two copper strips into a lemon. The voltmeter reads 0 V. Explain why.", "A cell needs two different metals. One gives away electrons more easily than the other, and that drives the current.", "A cell needs two different metals", ("Copper does not conduct electricity", "conductor", "Copper is one of the best conductors."), ("The lemon juice is used up", "juice", "The same lemon worked with zinc and copper."), ("The voltmeter must be in series", "meters-swapped", "A voltmeter is connected in parallel, as it is here.")));
            Questions.Add(Ns9Ask.Pick("A fair test", 2, "Learners want to know if the kind of metal changes the potential difference. What must they keep the same?", "Change only the metals. Everything else must stay the same, or you can't tell what caused the change.", "The lemon, the size of the strips and how deep they go in", ("The reading on the voltmeter", "dependent", "That is what they measure."), ("The metals", "independent", "That is what they change."), ("Nothing: they may change everything at the same time", "unfair", "Then they would not know what caused the change.")));
        }
    }
}
